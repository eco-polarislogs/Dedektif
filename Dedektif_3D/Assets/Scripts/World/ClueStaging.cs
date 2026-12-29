using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using Kind = Dedektif3D.World.ClueModels.Kind;

namespace Dedektif3D.World
{
    /// <summary>
    /// Delilleri odanın gerçek eşyalarına yerleştirir: oda kurulduktan sonra yüzeyler taranır
    /// (tezgâh, masa, raf, sandık üstü, zemin), her delil türüne göre mantıklı bir yer seçilir.
    /// Kâğıt, defter, şişe, anahtar mobilya üstüne; kazma, kürek, çizme, halat duvar/mobilya dibine, yere;
    /// bıçak ve aletler tezgâha ya da yere. Girişin yürüme yolu boş kalır, delil sehpası kurulmaz.
    /// </summary>
    public static class ClueStaging
    {
        enum Where { Surface, Floor, Either }

        static Where PlaceFor(Kind k)
        {
            switch (k)
            {
                case Kind.Pick: case Kind.Shovel: case Kind.Boot: case Kind.Stone: case Kind.Plank:
                case Kind.Print: case Kind.Box: case Kind.Rope: case Kind.Bone: case Kind.Stain:
                    return Where.Floor;
                case Kind.Blade: case Kind.Hammer: case Kind.Hook: case Kind.Cloth: case Kind.Whip: case Kind.Lantern: case Kind.Gun: case Kind.Bar:
                    return Where.Either;
                default:
                    return Where.Surface;
            }
        }

        internal struct Spot { public Vector3 Pos; public bool Floor; public float Clear; }

        /// <summary>Odanın yüzey haritası; aynı odadaki deliller arasında paylaşılır.</summary>
        public class RoomScan
        {
            internal readonly List<Spot> Surfaces = new List<Spot>();
            internal readonly List<Spot> Floors = new List<Spot>();
            internal readonly List<Vector3> Used = new List<Vector3>();
        }

        const float W = InteriorGenerator.W, D = InteriorGenerator.D;

        public static RoomScan Scan(Transform room, Transform exclude)
        {
            Physics.SyncTransforms();
            var scan = new RoomScan();
            const float step = 0.2f;
            for (float x = -W / 2 + 0.35f; x <= W / 2 - 0.35f; x += step)
                for (float z = -D / 2 + 0.35f; z <= D / 2 - 0.35f; z += step)
                {
                    var local = new Vector3(x, 0, z);
                    if (InEntrance(local)) continue;
                    if (!TopAt(room, exclude, local, out float h, out bool blocked)) continue;
                    if (blocked) continue;
                    // Yüzey düz ve yeterince geniş mi? Dört komşu aynı yükseklikte olmalı.
                    float clear = Clearance(room, exclude, local, h);
                    if (clear < 0.1f) continue;
                    var p = new Vector3(x, h, z);
                    if (h < 0.06f)
                    {
                        // Zemin: yalnızca duvar ya da eşya dibi (odanın ortası boş kalsın)
                        if (NearSomething(room, exclude, local)) scan.Floors.Add(new Spot { Pos = p, Floor = true, Clear = clear });
                    }
                    else if (h > 0.45f && h < 1.75f)
                        scan.Surfaces.Add(new Spot { Pos = p, Floor = false, Clear = clear });
                }
            return scan;
        }

        /// <summary>Kapıdan içeri yürünen şerit ve kapı önü.</summary>
        static bool InEntrance(Vector3 l) => (Mathf.Abs(l.x) < 1.5f && l.z < -1.2f) || l.z < -D / 2 + 0.5f && Mathf.Abs(l.x) < 2.2f;

        static bool TopAt(Transform room, Transform exclude, Vector3 local, out float h, out bool blocked)
        {
            h = 0; blocked = false;
            var from = room.TransformPoint(local + Vector3.up * 2.4f);
            var hits = Physics.RaycastAll(from, Vector3.down, 2.6f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.NegativeInfinity; RaycastHit top = default; bool any = false;
            foreach (var hit in hits)
            {
                var t = hit.collider.transform;
                if (!t.IsChildOf(room)) continue;
                if (exclude != null && t.IsChildOf(exclude)) { blocked = true; continue; }
                if (hit.point.y > best) { best = hit.point.y; top = hit; any = true; }
            }
            if (!any) return false;
            if (top.normal.y < 0.95f) { blocked = true; return true; }
            h = room.InverseTransformPoint(top.point).y;
            // Üst yüzeyin 0.3 m üstünde başka bir şey (raf, tavan kirişi) olmasın
            if (Physics.Raycast(top.point + Vector3.up * 0.02f, Vector3.up, out var over, 0.3f, ~0, QueryTriggerInteraction.Ignore) && over.collider.transform.IsChildOf(room)) blocked = true;
            return true;
        }

        static float Clearance(Transform room, Transform exclude, Vector3 local, float h)
        {
            float r = 0.08f;
            foreach (var rr in new[] { 0.08f, 0.14f, 0.22f })
            {
                bool ok = true;
                foreach (var d in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back })
                {
                    if (!TopAt(room, exclude, local + d * rr, out float hh, out bool b) || b || Mathf.Abs(hh - h) > 0.012f) { ok = false; break; }
                }
                if (!ok) break;
                r = rr;
            }
            return r;
        }

        static bool NearSomething(Transform room, Transform exclude, Vector3 local)
        {
            if (Mathf.Abs(local.x) > W / 2 - 0.75f || local.z > D / 2 - 0.75f) return true; // duvar dibi
            foreach (var d in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back })
                if (TopAt(room, exclude, local + d * 0.45f, out float hh, out bool b) && (b || hh > 0.25f)) return true;
            return false;
        }

        /// <summary>Delili seçilen yere koyar; dönen nesne etkileşim kökü (Clue_id).</summary>
        public static GameObject Place(Transform room, RoomScan scan, ClueDef clue)
        {
            var kind = ClueModels.KindFor(clue.Name);
            var where = PlaceFor(kind);
            // "Tezgâhtaki / masadaki leke" gibi adlar yüzeyi kendisi söyler
            string ln = clue.Name.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            if (ln.Contains("tezgâh") || ln.Contains("tezgah") || ln.Contains("masa")) where = Where.Surface;
            var g = Group("Clue_" + clue.Id, room, Vector3.zero);
            var prop = ClueModels.Build(clue, g.transform, Vector3.zero);
            var b = ClueModels.Bounds(prop);
            float span = Mathf.Max(b.size.x, b.size.z);
            float need = Mathf.Clamp(span * 0.5f, 0.08f, 0.22f);

            Spot? pick = Choose(scan, clue, where, need, span);
            Vector3 pos;
            if (pick.HasValue) pos = pick.Value.Pos;
            else
            {
                // Hiç uygun yer yoksa: web konumunun en yakın duvar dibi
                var hint = clue.RoomPos;
                pos = new Vector3(Mathf.Clamp(hint.x, -W / 2 + 0.6f, W / 2 - 0.6f), 0, Mathf.Clamp(hint.z, -D / 2 + 1.6f, D / 2 - 0.6f));
                if (Mathf.Abs(pos.x) < 1.5f) pos.x = pos.x < 0 ? -W / 2 + 0.6f : W / 2 - 0.6f;
            }
            scan.Used.Add(pos);
            g.transform.localPosition = pos + Vector3.up * 0.002f;
            // Doğal duruş: elle bırakılmış gibi hafif açılı; uzun aletler duvara/kenara paralel yatar
            float yaw = (clue.Id * 47) % 360;
            if (span > 0.5f) yaw = Mathf.Abs(pos.x) > Mathf.Abs(pos.z) * 1.2f ? 0f + (clue.Id % 2) * 180f + (clue.Id % 7 - 3) * 3f : 90f + (clue.Id % 7 - 3) * 3f;
            prop.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            return g;
        }

        static Spot? Choose(RoomScan scan, ClueDef clue, Where where, float need, float span)
        {
            var hint = clue.RoomPos;
            Spot? best = null; float bestScore = float.MaxValue;
            void Consider(List<Spot> list, float bias)
            {
                foreach (var s in list)
                {
                    if (s.Clear + 0.001f < need) continue;
                    if (!s.Floor && span > 0.7f) continue; // uzun alet raf/masa üstüne sığmaz
                    bool clash = false;
                    foreach (var u in scan.Used) if ((new Vector2(u.x - s.Pos.x, u.z - s.Pos.z)).sqrMagnitude < 0.55f * 0.55f) { clash = true; break; }
                    if (clash) continue;
                    float dHint = new Vector2(s.Pos.x - hint.x, s.Pos.z - hint.z).magnitude;
                    // Kapıdan uzak, odanın içlerinde olsun; göz hizasındaki raflar (1.2-1.6 m) biraz daha az tercih
                    float score = dHint + bias - s.Pos.z * 0.25f + (s.Pos.y > 1.2f ? 0.6f : 0f);
                    // Aynı yüzeye (aynı yükseklikte, 1.5 m içinde) ikinci delil konmasın; deliller raf, sandık, duvar dibine dağılsın
                    foreach (var u in scan.Used) if (Mathf.Abs(u.y - s.Pos.y) < 0.04f && (new Vector2(u.x - s.Pos.x, u.z - s.Pos.z)).magnitude < 1.5f) score += 1.2f;
                    score += ((clue.Id * 31 + (int)(s.Pos.x * 10) * 7 + (int)(s.Pos.z * 10) * 3) % 10) * 0.03f;
                    if (score < bestScore) { bestScore = score; best = s; }
                }
            }
            switch (where)
            {
                case Where.Surface: Consider(scan.Surfaces, 0f); if (best == null) Consider(scan.Floors, 1.5f); break;
                case Where.Floor: Consider(scan.Floors, 0f); if (best == null) Consider(scan.Surfaces, 1.5f); break;
                default: Consider(scan.Surfaces, 0.2f); Consider(scan.Floors, 0f); break;
            }
            return best;
        }
    }
}
