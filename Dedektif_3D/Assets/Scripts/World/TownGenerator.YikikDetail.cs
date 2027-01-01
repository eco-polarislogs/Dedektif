using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Yıkıkköy'ün balıkçı köyü ve taşkın kimliği (web hikâyesi: göl taşıyor, köy çöküyor, Kızıl Ay):
    ///   - kıyı boyunca sazlık ve hasır kamış, sürüklenmiş kütükler,
    ///   - iskelelerde bağlı, suda hafif yalpalayan kayıklar ve iskele ucunda titrek fener,
    ///   - kıyı yolunda ağ kurutma sehpaları, balık kurutma ipleri, sepet tuzaklar, halat kangalları,
    ///   - kıyı binalarının önünde kum torbası setleri (taşkın savunması),
    ///   - alçak sokaklarda göl suyunun bıraktığı birikintiler ve çamur lekeleri.
    /// Küçük parçalar birleştirilmiş mesh (ForestFloor.Batch); gölge yalnızca büyük parçalarda.
    /// </summary>
    public partial class TownGenerator
    {
        static readonly (Vector2 from, float len)[] YikikPiers = { (new Vector2(30f, 17f), 18f), (new Vector2(47f, -1f), 13f), (new Vector2(57f, -15f), 11f) };
        static Vector3 ShoreDir => new Vector3(ShoreN.x, 0, ShoreN.y);
        static Vector3 ShoreTan => new Vector3(-ShoreN.y, 0, ShoreN.x);

        void YikikDetail(Transform town, TownData data)
        {
            var rnd = new System.Random(4401);
            float R() => (float)rnd.NextDouble();
            float Rr(float a, float b) => a + (b - a) * R();
            var root = Group("KöyAyrıntısı", town, Vector3.zero).transform;
            var small = new ForestFloor.Batch();    // gölgesiz: saz, ot, balık, halat
            var solid = new ForestFloor.Batch();    // gölgeli: kütük, tuzak, kum torbası
            var crime = CrimeScene;
            bool NearPier(Vector3 p, float r)
            {
                foreach (var (from, len) in YikikPiers)
                {
                    var a = new Vector3(from.x, 0, from.y); var d = ShoreDir;
                    float u = Mathf.Clamp(Vector3.Dot(new Vector3(p.x, 0, p.z) - a, d), -2f, len);
                    if ((new Vector3(p.x, 0, p.z) - (a + d * u)).magnitude < r) return true;
                }
                return false;
            }
            bool NearCrime(Vector3 p, float r) => (new Vector2(p.x - crime.x, p.z - crime.z)).magnitude < r;

            // ---------------- 1) Sazlık: kıyı çizgisinin iki yanında öbek öbek ----------------
            var reedMat = ForestFloor.ReedMat;
            var reedDry = M.Get("yk_reed_dry", new Color(0.34f, 0.28f, 0.17f), 0.1f);
            var cattail = ForestFloor.CattailMat;
            for (int i = 0, placed = 0; i < 2600 && placed < 420; i++)
            {
                float t = Rr(-95f, 80f), s = Rr(-2.5f, 5.5f);
                var c = new Vector3(ShoreP.x, 0, ShoreP.y) + ShoreTan * t + ShoreDir * s;
                if (NearPier(c, 3f) || NearCrime(c, 8f)) continue;
                if (c.z > 60f || c.z < -75f) continue;
                int n = 1 + rnd.Next(3);
                for (int k = 0; k < n; k++)
                {
                    var p = c + new Vector3(Rr(-1.2f, 1.2f), 0, Rr(-1.2f, 1.2f));
                    float y = Mathf.Max(G(p.x, p.z), LakeLevel - 0.35f);
                    p.y = y - 0.05f;
                    small.Add(ForestFloor.Reeds(rnd.Next(4)), R() < 0.3f ? reedDry : reedMat, p, Rr(0, 360), new Vector3(Rr(0.9f, 1.4f), Rr(0.8f, 1.35f), Rr(0.9f, 1.4f)));
                    if (R() < 0.22f) small.Add(ForestFloor.CattailHeads(rnd.Next(4)), cattail, p, Rr(0, 360), Vector3.one * Rr(0.8f, 1.1f));
                    placed++;
                }
            }

            // ---------------- 2) Sürüklenmiş kütükler ve dallar ----------------
            var drift = M.Get("yk_driftwood", new Color(0.36f, 0.33f, 0.29f), 0.12f, 0f, M.WoodTexture);
            for (int i = 0, placed = 0; i < 200 && placed < 14; i++)
            {
                float t = Rr(-80f, 70f), s = Rr(-3.5f, 0.5f);
                var p = new Vector3(ShoreP.x, 0, ShoreP.y) + ShoreTan * t + ShoreDir * s;
                if (NearPier(p, 3f) || NearCrime(p, 7f) || p.z > 55f || p.z < -70f) continue;
                p.y = Mathf.Max(G(p.x, p.z), LakeLevel - 0.1f) + 0.05f;
                solid.Add(ForestFloor.FallenLog(rnd.Next(4), Rr(2f, 4.5f)), drift, p, Rr(0, 360), Vector3.one * Rr(0.5f, 0.8f));
                placed++;
            }

            // ---------------- 3) Kayıklar: iskelelere bağlı, suda yalpalayan ----------------
            var hull = M.Get("yk_boat_hull", new Color(0.24f, 0.18f, 0.13f), 0.18f, 0f, M.WoodTexture);
            var hullPaint = M.Get("yk_boat_paint", new Color(0.18f, 0.24f, 0.26f), 0.2f, 0f, M.WoodTexture);
            int bi = 0;
            foreach (var (from, len) in YikikPiers)
            {
                var a = new Vector3(from.x, 0, from.y);
                for (int k = 0; k < 2; k++)
                {
                    float along = len * (0.45f + k * 0.42f);
                    float side = (k == 0 ? 1f : -1f) * 2.2f;
                    var p = a + ShoreDir * along + ShoreTan * side;
                    p.y = LakeLevel - 0.18f;
                    var yaw = Quaternion.LookRotation(ShoreDir).eulerAngles.y + Rr(-12f, 12f);
                    var b = FloatingBoat(root, p, yaw, bi++ % 3 == 0 ? hullPaint : hull);
                    // bağlama halatı: kayığın burnundan iskele kazığına
                    var bow = b.TransformPoint(new Vector3(0, 0.6f, 1.9f));
                    var post = a + ShoreDir * along + ShoreTan * Mathf.Sign(side) * 1.05f + Vector3.up * (LakeLevel + 0.9f);
                    ProcMesh.Place("BağlamaHalatı", root, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.Rope(bow, post, 0.25f, 0.015f), M.Get("yk_rope", new Color(0.42f, 0.36f, 0.24f), 0.1f));
                }
                // iskele ucunda titrek fener (göle doğru tek ışık)
                var end = a + ShoreDir * (len - 0.5f) + ShoreTan * 0.9f;
                end.y = LakeLevel + 0.78f;
                Cyl("FenerDireği", root, end + Vector3.up * 0.8f, new Vector3(0.08f, 0.8f, 0.08f), M.Wood(new Color(0.2f, 0.15f, 0.11f)), null, false);
                var lan = Group("İskeleFeneri", root, end + Vector3.up * 1.55f).transform;
                Box("Çerçeve", lan, Vector3.zero, new Vector3(0.2f, 0.28f, 0.2f), M.Get("yk_lantern_iron", new Color(0.05f, 0.05f, 0.05f), 0.4f, 0.6f), null, false);
                Box("Cam", lan, Vector3.zero, new Vector3(0.16f, 0.22f, 0.16f), M.Emissive("yk_lantern_glass", new Color(1f, 0.52f, 0.24f), 1.1f), null, false);
                var l = PointLight("İskeleIşığı", lan, Vector3.zero, new Color(1f, 0.5f, 0.26f), 2.2f, 9f);
                l.gameObject.AddComponent<LightFlicker>().Init(l, 0.25f);
            }

            // ---------------- 4) Kıyı yolu: ağ sehpaları, balık ipleri, tuzaklar, halat ----------------
            var pole = M.Wood(new Color(0.25f, 0.19f, 0.14f));
            var net = M.Get("yk_net", new Color(0.13f, 0.12f, 0.1f), 0.05f);
            var netFloat = M.Get("yk_netfloat", new Color(0.55f, 0.42f, 0.22f), 0.2f);
            var fishMat = M.Get("yk_fish_dry", new Color(0.48f, 0.43f, 0.36f), 0.45f, 0.2f);
            var wicker = M.Get("yk_wicker", new Color(0.42f, 0.32f, 0.18f), 0.08f, 0f, M.WoodTexture);
            var rope = M.Get("yk_rope", new Color(0.42f, 0.36f, 0.24f), 0.1f);
            var shoreSpots = new[] { (t: -14f, s: -6.5f), (t: -2f, s: -7.5f), (t: 12f, s: -7f), (t: 26f, s: -8f), (t: 38f, s: -6.5f), (t: -30f, s: -7f) };
            int si = 0;
            foreach (var (t0, s0) in shoreSpots)
            {
                var c = new Vector3(ShoreP.x, 0, ShoreP.y) + ShoreTan * t0 + ShoreDir * s0;
                if (NearCrime(c, 9f) || !Free(c, 3.5f)) continue;
                var along = ShoreTan;
                if (si % 2 == 0)
                {
                    // ağ kurutma sehpası: iki direk, üstte sırık, sarkan ağ ve mantar şamandıralar
                    var a = OnGround(c - along * 1.6f); var b = OnGround(c + along * 1.6f);
                    foreach (var q in new[] { a, b }) Cyl("AğDireği", root, q + Vector3.up * 1.1f, new Vector3(0.09f, 1.1f, 0.09f), pole, new Vector3(Rr(-4, 4), 0, Rr(-4, 4)), false);
                    var top = (a + b) / 2f + Vector3.up * 2.15f;
                    var bar = Cyl("AğSırığı", root, top, new Vector3(0.06f, 1.8f, 0.06f), pole, null, false);
                    bar.transform.rotation = Quaternion.FromToRotation(Vector3.up, (b - a).normalized);
                    var yaw = Quaternion.LookRotation(Vector3.Cross(Vector3.up, along)).eulerAngles.y;
                    ProcMesh.Place("KurumaAğı", root, top - Vector3.up * 0.02f, new Vector3(0, yaw, 0), new Vector3(3.6f, 1.9f, 1f), ProcMesh.Sheet(0.9f, 0.8f, si), net);
                    for (int k = 0; k < 7; k++)
                        small.Add(ProcMesh.Lathe("yk_float", new[] { new Vector2(0f, -0.04f), new Vector2(0.05f, -0.03f), new Vector2(0.055f, 0f), new Vector2(0.05f, 0.03f), new Vector2(0f, 0.04f) }, 8), netFloat,
                                  top + along * (-1.5f + k * 0.5f) - Vector3.up * Rr(1.2f, 1.45f), 0, Vector3.one);
                }
                else
                {
                    // balık kurutma ipi: iki direk arası halat, tuzlanmış balıklar baş aşağı
                    var a = OnGround(c - along * 2f); var b = OnGround(c + along * 2f);
                    foreach (var q in new[] { a, b }) Cyl("İpDireği", root, q + Vector3.up * 0.95f, new Vector3(0.07f, 0.95f, 0.07f), pole, null, false);
                    var ra = a + Vector3.up * 1.85f; var rb = b + Vector3.up * 1.85f;
                    ProcMesh.Place("Balıkİpi", root, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.Rope(ra, rb, 0.18f, 0.01f), rope);
                    for (int k = 1; k < 12; k++)
                    {
                        float u = k / 12f;
                        var hp = Vector3.Lerp(ra, rb, u) - Vector3.up * (0.18f * 4f * u * (1f - u));
                        small.Add(ProcMesh.Fish(k % 3), fishMat, Matrix4x4.TRS(hp - Vector3.up * 0.02f, Quaternion.Euler(180f, Rr(0, 360), Rr(-8, 8)), Vector3.one * Rr(0.28f, 0.38f)));
                    }
                }
                // yanında sepet tuzaklar ve halat kangalı
                for (int k = 0; k < 3; k++)
                {
                    var p = OnGround(c + ShoreDir * 1.4f + along * (k * 0.75f - 0.75f));
                    var trap = Cyl("SepetTuzak", root, p + new Vector3(0, 0.28f, 0), new Vector3(0.5f, 0.28f, 0.5f), wicker, new Vector3(90f, Rr(0, 360), 0), false);
                    trap.transform.rotation = Quaternion.Euler(0, Rr(0, 360), 90f);
                }
                var coil = OnGround(c - ShoreDir * 1.2f);
                for (int k = 0; k < 4; k++) Cyl("HalatKangalı", root, coil + Vector3.up * (0.03f + k * 0.045f), new Vector3(0.55f - k * 0.04f, 0.022f, 0.55f - k * 0.04f), rope, null, false);
                _occupied.Add(c);
                si++;
            }

            // ---------------- 5) Kum torbası setleri: kıyıdaki binaların önü ----------------
            var sackMat = M.Get("yk_sandbag", new Color(0.44f, 0.38f, 0.28f), 0.08f, 0f, M.NoiseTexture);
            foreach (var key in new[] { "iskele_ambari", "kayikhane", "balikci_barakasi", "hamam", "han" })
            {
                var def = data.Buildings.Find(b => b.Key == key);
                if (def == null) continue;
                var rot = Quaternion.Euler(0, def.Yaw, 0);
                float w = def.Size.x * 0.5f;
                // binanın göle bakan arka yüzünde ve kapı iki yanında iki sıra torba
                foreach (var (lz, skipDoor) in new[] { (def.Size.z / 2f + 0.9f, false), (-def.Size.z / 2f - 0.7f, true) })
                    for (int row = 0; row < 2; row++)
                        for (float x = -w; x <= w; x += 0.62f)
                        {
                            if (skipDoor && Mathf.Abs(x) < 1.5f) continue;
                            var lp = new Vector3(x + (row % 2) * 0.31f, 0, lz);
                            var wp = def.Position + rot * lp;
                            wp.y = G(wp.x, wp.z) + 0.16f + row * 0.26f;
                            solid.Add(ProcMesh.Sack(rnd.Next(3)), sackMat, Matrix4x4.TRS(wp, rot * Quaternion.Euler(0, 90f + Rr(-8, 8), 90f), new Vector3(0.62f, 0.5f, 0.62f)));
                        }
            }

            // ---------------- 6) Taşkın birikintileri: göle yakın alçak sokaklar ----------------
            var puddle = M.WaterSurface("yk_flood2", new Color(0.03f, 0.028f, 0.03f), new Color(0.09f, 0.075f, 0.07f), new Color(0.28f, 0.12f, 0.1f), 0.12f)
                         ?? M.Get("yk_flood", new Color(0.05f, 0.04f, 0.04f), 0.95f, 0.2f);
            var silt = M.Get("yk_silt", new Color(0.2f, 0.16f, 0.12f), 0.35f, 0f, M.NoiseTexture);
            for (int i = 0, placed = 0; i < 900 && placed < 26; i++)
            {
                var p = new Vector3(Rr(-60f, 50f), 0, Rr(-45f, 30f));
                float sd = ShoreDist(p.x, p.z);
                if (sd > -3f || sd < -45f) continue;
                if (R() > Mathf.InverseLerp(-45f, -3f, sd)) continue;   // kıyıya yakın daha sık
                if (NearCrime(p, 6f) || !Free(p, 3f) || Terrain.SlopeDegrees(p.x, p.z) > 6f) continue;
                if (Terrain.RoadDistance(p.x, p.z) > 2.5f && R() < 0.6f) continue;   // çoğu yolda ve yol kenarında
                float size = Rr(0.9f, 2.6f);
                var g = OnGround(p, 0.025f);
                var go = ProcMesh.Place("TaşkınBirikintisi", root, g, new Vector3(0, Rr(0, 360), 0), new Vector3(size, 1f, size * Rr(0.6f, 1f)), ForestFloor.Pool(rnd.Next(4)), puddle);
                go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                // kenarında ıslak çamur halkası
                var rim = ProcMesh.Place("Balçık", root, g - Vector3.up * 0.01f, new Vector3(0, Rr(0, 360), 0), new Vector3(size * 1.35f, 1f, size * 1.2f), ForestFloor.Pool(rnd.Next(4)), silt);
                rim.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                placed++;
            }

            small.Build(root, "KıyıKüçük", false);
            solid.Build(root, "KıyıEşya", true);
        }

        /// <summary>Kırsal kabuğun görünüşünü gizler (çarpışma, kapı, ışık, durum yazısı, levha ve kapı numarası kalır): bina başka bir silüetle yeniden giydirilir.</summary>
        static void HideShell(Transform t)
        {
            foreach (var r in t.GetComponentsInChildren<Renderer>(true))
            {
                if (r.GetComponent<TextMesh>() != null) continue;
                bool keep = false;
                for (var p = r.transform; p != null && p != t; p = p.parent)
                    if (p.name == "Levha" || p.name == "KapıNumarası") { keep = true; break; }
                if (!keep) r.enabled = false;
            }
        }

        /// <summary>
        /// Köy camisi (1887, taşkından yorgun): tek katlı kesme taş harim, kasnak üstünde kurşun kubbe ve alem,
        /// önde üç açıklıklı revak (son cemaat yeri), sivri kemerli iki sıra pencere, yanda küçük şadırvan. Kapı x=0'da kalır.
        /// </summary>
        void VillageMosque(Transform t, Vector3 s)
        {
            var g = Group("KöyCamisi", t, Vector3.zero).transform;
            var stone = M.Get("mosque_cut_stone", new Color(0.44f, 0.41f, 0.37f), 0.15f, 0f, M.BrickTexture);
            var dark = M.Get("stone_yikik_dark", new Color(0.2f, 0.19f, 0.18f), 0.1f, 0f, M.NoiseTexture);
            var lead = M.Get("mosque_lead_old", new Color(0.28f, 0.3f, 0.32f), 0.45f, 0.5f);
            var brass = M.Get("brass", new Color(0.75f, 0.6f, 0.25f), 0.8f, 0.9f);
            var wood = M.Wood(new Color(0.22f, 0.15f, 0.1f));
            var iron = M.Get("lighthouse_iron", new Color(0.06f, 0.055f, 0.05f), 0.4f, 0.6f);
            var glass = M.Get("mosque_glass_dark", new Color(0.04f, 0.045f, 0.05f), 0.85f);
            var warm = M.WarmWindow;
            float fz = -s.z / 2f, H = 5.4f;
            Box("Harim", g, new Vector3(0, H / 2f, 0), new Vector3(s.x, H, s.z), stone, collider: false, texTiling: 0.35f);
            Box("Kaide", g, new Vector3(0, 0.25f, 0), new Vector3(s.x + 0.25f, 0.5f, s.z + 0.25f), dark, collider: false);
            Box("Korniş", g, new Vector3(0, H + 0.1f, 0), new Vector3(s.x + 0.35f, 0.22f, s.z + 0.35f), dark, collider: false);
            Box("Dam", g, new Vector3(0, H + 0.25f, 0), new Vector3(s.x + 0.1f, 0.12f, s.z + 0.1f), lead, collider: false);
            float D = Mathf.Min(s.x, s.z) * 0.74f;
            Cyl("Kasnak", g, new Vector3(0, H + 0.75f, 0), new Vector3(D, 0.55f, D), stone, null, false);
            for (int i = 0; i < 8; i++)
            {
                var d = Quaternion.Euler(0, i * 45f + 22.5f, 0) * Vector3.forward;
                Box("KasnakPenceresi", g, new Vector3(0, H + 0.8f, 0) + d * (D * 0.5f + 0.01f), new Vector3(0.35f, 0.5f, 0.04f), i % 3 == 0 ? warm : glass, new Vector3(0, i * 45f + 22.5f, 0), false);
            }
            Sphere("Kubbe", g, new Vector3(0, H + 1.3f, 0), new Vector3(D * 0.98f, D * 0.78f, D * 0.98f), lead);
            float top = H + 1.3f + D * 0.39f;
            Cyl("AlemKaidesi", g, new Vector3(0, top + 0.1f, 0), new Vector3(0.18f, 0.12f, 0.18f), brass, null, false);
            Cyl("Alem", g, new Vector3(0, top + 0.45f, 0), new Vector3(0.05f, 0.3f, 0.05f), brass, null, false);
            Sphere("AlemTopu", g, new Vector3(0, top + 0.8f, 0), new Vector3(0.16f, 0.16f, 0.16f), brass);

            // Sivri kemerli pencere: koyu cam, taş söve, kemer alınlığı; alt sırada demir parmaklık
            void ArchWindow(Vector3 c, float yRot, float w, float h, bool grille, bool lit)
            {
                var wg = Group("KemerliPencere", g, c, yRot).transform;
                Box("Söve", wg, new Vector3(0, 0, 0.02f), new Vector3(w + 0.22f, h + 0.18f, 0.06f), dark, collider: false);
                Box("Cam", wg, new Vector3(0, 0, -0.02f), new Vector3(w, h, 0.03f), lit ? warm : glass, collider: false);
                Prism("KemerSöve", wg, new Vector3(0, h / 2f + 0.05f, 0.02f), new Vector3(w + 0.22f, w * 0.75f, 0.06f), dark);
                Prism("KemerCam", wg, new Vector3(0, h / 2f + 0.05f, -0.02f), new Vector3(w, w * 0.6f, 0.03f), lit ? warm : glass);
                if (grille)
                    for (int k = 0; k < 4; k++)
                        Box("Parmaklık", wg, new Vector3(-w / 2f + w * (k + 0.5f) / 4f, 0, -0.06f), new Vector3(0.025f, h, 0.025f), iron, collider: false);
            }
            int perSide = Mathf.Max(1, Mathf.RoundToInt((s.x / 2f - 1.6f) / 1.6f));
            for (int i = 0; i < perSide; i++)
            {
                float x = 1.6f + i * 1.6f;
                foreach (var sx in new[] { -1f, 1f })
                {
                    ArchWindow(new Vector3(sx * x, 1.7f, fz - 0.04f), 0f, 0.7f, 1.2f, true, i == 0 && sx > 0);
                    ArchWindow(new Vector3(sx * x, 3.9f, fz - 0.04f), 0f, 0.5f, 0.75f, false, false);
                }
            }
            foreach (var sx in new[] { -1f, 1f })
                for (int i = 0; i < 3; i++)
                {
                    float z = -s.z / 2f + s.z * (i + 0.5f) / 3f;
                    ArchWindow(new Vector3(sx * (s.x / 2f + 0.04f), 1.7f, z), sx * -90f, 0.7f, 1.2f, true, i == 1 && sx < 0);
                    ArchWindow(new Vector3(sx * (s.x / 2f + 0.04f), 3.9f, z), sx * -90f, 0.5f, 0.75f, false, false);
                }

            // Taç kapı: sivri kemer, iki kanat
            Box("TaçKapıSöve", g, new Vector3(0, 1.45f, fz - 0.06f), new Vector3(1.9f, 2.9f, 0.12f), dark, collider: false);
            Prism("TaçKapıKemeri", g, new Vector3(0, 2.9f, fz - 0.06f), new Vector3(1.9f, 1.0f, 0.12f), dark);
            foreach (var sx in new[] { -1f, 1f }) Box("KapıKanadı", g, new Vector3(sx * 0.36f, 1.25f, fz - 0.13f), new Vector3(0.7f, 2.4f, 0.06f), wood, collider: false);

            // Son cemaat yeri: taş döşeme, dört sütun, kemerli açıklıklar, kurşun kaplı sundurma
            float pz = fz - 1.35f, pw = Mathf.Min(s.x + 0.2f, 8f);
            Box("RevakDöşemesi", g, new Vector3(0, 0.12f, pz), new Vector3(pw, 0.24f, 2.7f), dark, collider: false);
            float[] cols = { -pw / 2f + 0.3f, -1.15f, 1.15f, pw / 2f - 0.3f };
            foreach (var x in cols)
            {
                Cyl("Sütun", g, new Vector3(x, 1.6f, pz - 1.1f), new Vector3(0.32f, 1.4f, 0.32f), stone);
                Box("SütunBaşlığı", g, new Vector3(x, 3.05f, pz - 1.1f), new Vector3(0.45f, 0.18f, 0.45f), dark, collider: false);
                Box("SütunKaidesi", g, new Vector3(x, 0.32f, pz - 1.1f), new Vector3(0.45f, 0.18f, 0.45f), dark, collider: false);
            }
            for (int i = 0; i < 3; i++)
            {
                float a = cols[i], b = cols[i + 1];
                Prism("RevakKemeri", g, new Vector3((a + b) / 2f, 3.1f, pz - 1.1f), new Vector3(b - a - 0.4f, 0.55f, 0.3f), stone);
            }
            Box("RevakAlınlığı", g, new Vector3(0, 3.55f, pz - 1.1f), new Vector3(pw, 0.35f, 0.32f), stone, collider: false);
            var roof = Box("RevakÇatısı", g, new Vector3(0, 3.95f, pz - 0.1f), new Vector3(pw + 0.3f, 0.12f, 2.9f), lead, collider: false);
            roof.transform.localRotation = Quaternion.Euler(-8f, 0, 0);

            // Şadırvan: taş hazne, lüle, sekiz dikmeli küçük kubbe
            var sp = new Vector3(s.x / 2f + 2.4f, 0, fz - 3.2f);
            var sg = Group("Şadırvan", g, sp).transform;
            Cyl("Hazne", sg, new Vector3(0, 0.4f, 0), new Vector3(1.5f, 0.4f, 1.5f), stone);
            var water = M.WaterSurface("sadirvan", new Color(0.03f, 0.035f, 0.04f), new Color(0.08f, 0.09f, 0.09f), new Color(0.25f, 0.15f, 0.12f), 0.6f) ?? glass;
            Cyl("Su", sg, new Vector3(0, 0.81f, 0), new Vector3(1.32f, 0.01f, 1.32f), water, null, false);
            Cyl("Lüle", sg, new Vector3(0, 1.0f, 0), new Vector3(0.35f, 0.25f, 0.35f), dark, null, false);
            for (int i = 0; i < 8; i++)
            {
                var d = Quaternion.Euler(0, i * 45f, 0) * Vector3.forward * 0.95f;
                Cyl("Dikme", sg, d + Vector3.up * 1.35f, new Vector3(0.07f, 0.95f, 0.07f), wood, null, false);
            }
            Cyl("Saçak", sg, new Vector3(0, 2.32f, 0), new Vector3(2.5f, 0.06f, 2.5f), wood, null, false);
            Sphere("ŞadırvanKubbesi", sg, new Vector3(0, 2.35f, 0), new Vector3(2.2f, 1.2f, 2.2f), lead);
            _occupied.Add(t.TransformPoint(sp));
        }

        /// <summary>Suda yüzen kayık: gövde, oturaklar, kürekler; BoatBob ile hafif yalpa.</summary>
        Transform FloatingBoat(Transform parent, Vector3 pos, float yaw, Material hull)
        {
            var g = Group("BağlıKayık", parent, pos, yaw).transform;
            BoatParts(g, hull);
            g.gameObject.AddComponent<BoatBob>();
            return g;
        }

        static void BoatParts(Transform g, Material hull)
        {
            ProcMesh.Place("Gövde", g, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BoatHull(), hull);
            var plank = M.Wood(new Color(0.3f, 0.23f, 0.16f));
            foreach (var z in new[] { -0.9f, 0.1f, 1.05f })
                Box("Oturak", g, new Vector3(0, 0.36f, z), new Vector3(1.05f, 0.05f, 0.26f), plank, null, false);
            Box("TabanTahtası", g, new Vector3(0, 0.08f, 0), new Vector3(0.45f, 0.03f, 3.2f), plank, null, false);
            foreach (var sx in new[] { -1f, 1f })
            {
                var oar = Group("Kürek", g, new Vector3(sx * 0.38f, 0.42f, -0.2f), sx * 8f).transform;
                Box("Sap", oar, Vector3.zero, new Vector3(0.045f, 0.045f, 2.3f), plank, null, false);
                Box("Pala", oar, new Vector3(0, 0, 1.2f), new Vector3(0.16f, 0.02f, 0.5f), plank, null, false);
            }
        }
    }

    /// <summary>Bağlı kayığın suda yavaş yalpası (yalnızca kendi dönüşü, fizik yok).</summary>
    public class BoatBob : MonoBehaviour
    {
        Vector3 _p; Quaternion _r; float _ph;
        void Start() { _p = transform.localPosition; _r = transform.localRotation; _ph = Random.value * 10f; }
        void Update()
        {
            float t = Time.time * 0.8f + _ph;
            transform.localPosition = _p + Vector3.up * Mathf.Sin(t * 1.3f) * 0.035f;
            transform.localRotation = _r * Quaternion.Euler(Mathf.Sin(t) * 1.6f, 0, Mathf.Sin(t * 0.7f + 1f) * 3.2f);
        }
    }
}
