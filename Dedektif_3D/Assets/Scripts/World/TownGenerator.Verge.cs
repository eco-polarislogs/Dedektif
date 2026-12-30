using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Kasaba zemininin küçük ayrıntısı: çıplak, tek renk toprak yerine
    ///   - duvar diplerinde ot ve yabani bitki şeridi (kapı önü boş kalır),
    ///   - yol ve patika kenarında ot öbekleri (yürünen şerit çerçevelenir),
    ///   - açık alanda seyrek ot, çakıl ve taş.
    /// Hepsi gölgesiz, birleştirilmiş mesh (ForestFloor.Batch) — kare hızına yük az. Karaorman'ın kendi orman zemini var.
    /// </summary>
    public partial class TownGenerator
    {
        void BuildVerge(Transform town, string id)
        {
            if (Terrain == null || id == "karaorman") return;
            var rnd = new System.Random(id.GetHashCode() ^ 0x5eed);
            float R() => (float)rnd.NextDouble();
            float Rr(float a, float b) => a + (b - a) * R();

            Color grassC = id == "sisoren" ? new Color(0.2f, 0.27f, 0.13f) : id == "yikikkoy" ? new Color(0.27f, 0.24f, 0.14f) : new Color(0.17f, 0.19f, 0.11f);
            var grass = M.Get("verge_grass_" + id, grassC, 0.12f);
            var dry = M.Get("verge_dry_" + id, Color.Lerp(grassC, new Color(0.36f, 0.3f, 0.18f), 0.6f), 0.1f);
            var weed = M.Get("verge_weed_" + id, grassC * 0.8f, 0.15f);
            var pebble = M.Get("verge_pebble", new Color(0.36f, 0.34f, 0.31f), 0.18f, 0f, M.NoiseTexture);
            var pebbleMesh = ProcMesh.Lathe("verge_pebble", new[] { new Vector2(0f, 0.55f), new Vector2(0.6f, 0.45f), new Vector2(1f, 0.15f), new Vector2(0.9f, -0.1f), new Vector2(0f, -0.15f) }, 9, 1f, 0.75f);
            var small = new ForestFloor.Batch();

            var area = Terrain.Area;
            bool Walkable(Vector3 p) => Terrain.SlopeDegrees(p.x, p.z) < 32f;
            bool NearCrime(Vector3 p) => (new Vector2(p.x - CrimeScene.x, p.z - CrimeScene.z)).magnitude < 7f;

            // 1) Duvar dipleri: her binanın çevresinde, kapı önü hariç
            void Around(BuildingGenerator.BuildingInstance b)
            {
                if (b?.Root == null) return;
                var rs = b.Root.GetComponentsInChildren<MeshRenderer>();
                if (rs.Length == 0) return;
                // binanın yerel kutusu (dönük binada dünya sınırı şişer, yerel ölç)
                Vector3 mn = Vector3.one * 1e9f, mx = -Vector3.one * 1e9f;
                foreach (var r in rs)
                {
                    if (r.name.Contains("Işık") || r.name.Contains("Duman")) continue;
                    var bb = r.bounds;
                    foreach (var c in new[] { bb.min, bb.max, new Vector3(bb.min.x, 0, bb.max.z), new Vector3(bb.max.x, 0, bb.min.z) })
                    { var l = b.Root.InverseTransformPoint(c); mn = Vector3.Min(mn, l); mx = Vector3.Max(mx, l); }
                }
                float hx = Mathf.Min((mx.x - mn.x) / 2f, 9f), hz = Mathf.Min((mx.z - mn.z) / 2f, 9f);
                var cen = new Vector3((mx.x + mn.x) / 2f, 0, (mx.z + mn.z) / 2f);
                float per = 4f * (hx + hz);
                int count = Mathf.Clamp(Mathf.RoundToInt(per * 1.6f), 10, 70);
                for (int i = 0; i < count; i++)
                {
                    float u = R() * per, lx, lz;
                    if (u < 2 * hx) { lx = -hx + u; lz = -hz; }
                    else if (u < 2 * hx + 2 * hz) { lx = hx; lz = -hz + (u - 2 * hx); }
                    else if (u < 4 * hx + 2 * hz) { lx = hx - (u - 2 * hx - 2 * hz); lz = hz; }
                    else { lx = -hx; lz = hz - (u - 4 * hx - 2 * hz); }
                    if (lz < -hz + 0.1f && Mathf.Abs(lx) < 1.6f) continue;   // kapı önü
                    var off = new Vector3(Mathf.Sign(lx) * (Mathf.Abs(lx) >= hx - 0.01f ? 0.25f : 0f), 0, Mathf.Sign(lz) * (Mathf.Abs(lz) >= hz - 0.01f ? 0.25f : 0f));
                    var p = b.Root.TransformPoint(cen + new Vector3(lx, 0, lz) + off + new Vector3(Rr(-0.15f, 0.15f), 0, Rr(-0.15f, 0.15f)));
                    if (!area.Contains(new Vector2(p.x, p.z)) || NearCrime(p)) continue;
                    float k = R();
                    if (k < 0.6f) small.Add(ForestFloor.GrassTuft(rnd.Next(4)), k < 0.2f ? dry : grass, OnGround(p, -0.02f), Rr(0, 360), Vector3.one * Rr(0.55f, 1.05f));
                    else if (k < 0.85f) small.Add(ForestFloor.Fern(rnd.Next(4)), weed, OnGround(p, -0.03f), Rr(0, 360), Vector3.one * Rr(0.3f, 0.55f));
                    else small.Add(pebbleMesh, pebble, OnGround(p, -0.02f), Rr(0, 360), Vector3.one * Rr(0.06f, 0.14f));
                }
            }
            foreach (var b in Buildings.Values) Around(b);
            foreach (var b in DecorBuildings) Around(b);

            // 2) Yol kenarı ve açık alan
            for (int i = 0, placed = 0; i < 9000 && placed < 1500; i++)
            {
                var p = new Vector3(Rr(area.xMin, area.xMax), 0, Rr(area.yMin, area.yMax));
                float rd = Terrain.RoadDistance(p.x, p.z);
                if (rd < 0.35f || NearCrime(p) || !Walkable(p)) continue;
                // yol kenarında sık (0.35-2.5 m), uzakta seyrek
                float keep = rd < 2.5f ? 0.9f : rd < 8f ? 0.35f : 0.18f;
                if (R() > keep) continue;
                if (!Free(p, 1.2f)) continue;
                float k = R();
                if (k < 0.72f) small.Add(ForestFloor.GrassTuft(rnd.Next(4)), R() < 0.25f ? dry : grass, OnGround(p, -0.02f), Rr(0, 360), Vector3.one * Rr(0.6f, 1.25f));
                else if (k < 0.82f) small.Add(ForestFloor.Fern(rnd.Next(4)), weed, OnGround(p, -0.03f), Rr(0, 360), Vector3.one * Rr(0.35f, 0.7f));
                else
                {
                    // çakıl öbeği
                    int n = 2 + rnd.Next(4);
                    for (int j = 0; j < n; j++)
                        small.Add(pebbleMesh, pebble, OnGround(p + new Vector3(Rr(-0.4f, 0.4f), 0, Rr(-0.4f, 0.4f)), -0.02f), Rr(0, 360), Vector3.one * Rr(0.05f, 0.16f));
                }
                placed++;
            }
            var g = Group("ZeminAyrıntısı", town, Vector3.zero).transform;
            small.Build(g, "Kenar", false);
        }
    }
}
