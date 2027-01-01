using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Karaorman'ın hikâyedeki yerleri, web haritasındaki tariflerle:
    ///   Kafile Kampı — ateşin yanında boş yatak;  Kömür Ocağı — toprakla örtülü, tüten yığın, isli kapı, çuvallar;
    ///   Avcı Kulübesi — gerili kurt postları, demir kapanlar;  Şifacı Nine — saçaktan sarkan kuru otlar, bostan;
    ///   Harfli Kayın — ormanın ortasında tek başına beyaz kabuklu kayın, kabuğunda oyulmuş harfler;
    ///   Terk Edilmiş Hızar — talaş yığını, tahta istifi, kopmuş kayış.
    /// Her kulübede yağmur fıçısı, balta saplı kütük ve kapı feneri.
    /// </summary>
    public partial class TownGenerator
    {
        void KaraDetail(Transform town, TownData data)
        {
            var root = Group("OrmanAyrıntısı", town, Vector3.zero).transform;
            var rnd = new System.Random(5501);
            float R() => (float)rnd.NextDouble();
            float Rr(float a, float b) => a + (b - a) * R();
            var wood = M.Wood(new Color(0.24f, 0.18f, 0.13f));
            var darkWood = M.Wood(new Color(0.13f, 0.1f, 0.08f));
            var iron = M.Get("kara_iron", new Color(0.07f, 0.065f, 0.06f), 0.45f, 0.7f);
            var steel = M.Get("steel", new Color(0.55f, 0.55f, 0.58f), 0.75f, 0.9f);

            foreach (var def in data.Buildings)
            {
                if (def.Size == Vector3.zero) continue;
                var s = def.Size; float fz = -s.z / 2f;
                var g = Group("KulübeÇevresi_" + def.Key, root, def.Position, def.Yaw).transform;
                float side = (def.Key.GetHashCode() & 1) == 0 ? 1f : -1f;

                // Yağmur fıçısı: saçak köşesinde, çemberli, içi kara su
                var bp = new Vector3(side * (s.x / 2f + 0.45f), 0, fz + 0.5f);
                Cyl("YağmurFıçısı", g, bp + Vector3.up * 0.45f, new Vector3(0.62f, 0.45f, 0.62f), wood);
                foreach (var y in new[] { 0.15f, 0.75f }) Cyl("Çember", g, bp + Vector3.up * y, new Vector3(0.65f, 0.025f, 0.65f), iron, null, false);
                Cyl("FıçıSuyu", g, bp + Vector3.up * 0.86f, new Vector3(0.56f, 0.01f, 0.56f), ForestFloor.BogWaterMat, null, false);

                // Kütük ve saplanmış balta
                var cp = new Vector3(-side * (s.x / 2f + 1.3f), 0, fz - 1.4f);
                Cyl("KesmeKütüğü", g, cp + Vector3.up * 0.32f, new Vector3(0.7f, 0.32f, 0.7f), ForestFloor.BarkMat);
                Cyl("KütükYüzü", g, cp + Vector3.up * 0.645f, new Vector3(0.66f, 0.01f, 0.66f), ForestFloor.CutWoodMat, null, false);
                var axe = Group("Balta", g, cp + Vector3.up * 0.66f, Rr(0, 360)).transform;
                axe.localRotation *= Quaternion.Euler(0, 0, 24f);
                Box("Ağız", axe, new Vector3(0, 0.02f, 0), new Vector3(0.2f, 0.12f, 0.025f), steel, null, false);
                Box("Sap", axe, new Vector3(0.05f, 0.38f, 0), new Vector3(0.04f, 0.7f, 0.04f), M.Wood(new Color(0.45f, 0.32f, 0.18f)), null, false);
                for (int k = 0; k < 5; k++)   // yarılmış odunlar
                {
                    var op = cp + new Vector3(Rr(-0.8f, 0.8f), 0.06f, Rr(-0.8f, 0.8f));
                    Box("YarmaOdun", g, op, new Vector3(0.11f, 0.1f, 0.42f), ForestFloor.CutWoodMat, new Vector3(0, Rr(0, 180), Rr(-10, 10)), false);
                }

                // Kapı feneri: sundurma direğinde asılı, kısık
                var lp = new Vector3(side * 1.1f, 2.05f, fz - 0.35f);
                Box("FenerKolu", g, lp + new Vector3(0, 0.22f, 0.15f), new Vector3(0.03f, 0.03f, 0.35f), iron, null, false);
                var lan = Group("KapıFeneri", g, lp).transform;
                Box("Kafes", lan, Vector3.zero, new Vector3(0.17f, 0.24f, 0.17f), iron, null, false);
                Box("Cam", lan, Vector3.zero, new Vector3(0.13f, 0.19f, 0.13f), M.Emissive("kara_door_lantern", new Color(1f, 0.55f, 0.25f), 0.9f), null, false);
                var l = PointLight("KapıIşığı", lan, Vector3.zero, new Color(1f, 0.52f, 0.26f), 1.6f, 7f);
                l.gameObject.AddComponent<LightFlicker>().Init(l, 0.2f);

                switch (def.Key)
                {
                    case "avci": Hunter(g, s, fz, side, wood, iron); break;
                    case "sifaci": Healer(g, s, fz); break;
                    case "komur": Collier(town, g, s, fz); break;
                    case "hizar": Sawmill(g, s, fz, wood); break;
                }
            }

            if (NodePositions.TryGetValue("kayin", out var kn)) LetteredBeech(root, kn);
            if (NodePositions.TryGetValue("giris", out var camp)) Bedroll(root, OnGround(camp + new Vector3(3.3f, 0, -0.6f)), 70f);
        }

        /// <summary>Avcı: iki gerili kurt postu (sırık çerçeve), yerde iki demir kapan.</summary>
        void Hunter(Transform g, Vector3 s, float fz, float side, Material wood, Material iron)
        {
            var pelt = M.Get("wolf_pelt", new Color(0.38f, 0.35f, 0.31f), 0.1f, 0f, ProceduralTextures.Fur);
            for (int k = 0; k < 2; k++)
            {
                var c = new Vector3(-side * (s.x / 2f + 1.4f + k * 1.7f), 0, fz + 2.2f);
                var f = Group("PostÇerçevesi", g, c, -side * 15f + k * 10f).transform;
                foreach (var x in new[] { -0.75f, 0.75f }) Cyl("Sırık", f, new Vector3(x, 0.95f, 0), new Vector3(0.06f, 0.95f, 0.06f), wood, new Vector3(0, 0, x * 4f), false);
                foreach (var y in new[] { 0.35f, 1.75f }) Cyl("Çapraz", f, new Vector3(0, y, 0), new Vector3(0.05f, 0.78f, 0.05f), wood, new Vector3(0, 0, 90f), false);
                // post: gövde, dört bacak ucu ve kuyruk (gerilmiş deri silueti)
                Box("Post", f, new Vector3(0, 1.05f, 0.02f), new Vector3(0.9f, 1.1f, 0.02f), pelt, null, false);
                foreach (var (x, y) in new[] { (-0.55f, 1.5f), (0.55f, 1.5f), (-0.5f, 0.55f), (0.5f, 0.55f) })
                    Box("Bacak", f, new Vector3(x, y, 0.02f), new Vector3(0.28f, 0.12f, 0.018f), pelt, new Vector3(0, 0, x * y * 30f), false);
                Box("Kuyruk", f, new Vector3(0, 0.36f, 0.02f), new Vector3(0.12f, 0.42f, 0.018f), pelt, null, false);
                foreach (var (x, y) in new[] { (-0.72f, 1.62f), (0.72f, 1.62f), (-0.72f, 0.42f), (0.72f, 0.42f) })
                    Box("Bağ", f, new Vector3(x * 0.85f, y, 0.02f), new Vector3(0.2f, 0.015f, 0.015f), M.Get("yk_rope", new Color(0.42f, 0.36f, 0.24f), 0.1f), new Vector3(0, 0, x > 0 ? 20f : -20f), false);
            }
            for (int k = 0; k < 2; k++)
            {
                var tp = new Vector3(side * (1.5f + k * 1.2f), 0.03f, fz - 2.6f - k * 0.5f);
                var trap = Group("Kapan", g, tp, k * 50f).transform;
                Cyl("Çene", trap, Vector3.zero, new Vector3(0.38f, 0.012f, 0.38f), iron, null, false);
                Cyl("Tabla", trap, new Vector3(0, 0.02f, 0), new Vector3(0.12f, 0.01f, 0.12f), iron, null, false);
                Box("Zincir", trap, new Vector3(0.35f, 0, 0), new Vector3(0.45f, 0.015f, 0.02f), iron, null, false);
            }
        }

        /// <summary>Şifacı nine: saçaktan sarkan kuru ot demetleri ve çitli küçük bostan.</summary>
        void Healer(Transform g, Vector3 s, float fz)
        {
            var herbs = new[] { M.Get("herb_dry_a", new Color(0.36f, 0.33f, 0.18f), 0.1f), M.Get("herb_dry_b", new Color(0.26f, 0.3f, 0.16f), 0.1f), M.Get("herb_dry_c", new Color(0.42f, 0.24f, 0.2f), 0.1f) };
            var twine = M.Get("yk_rope", new Color(0.42f, 0.36f, 0.24f), 0.1f);
            int n = Mathf.RoundToInt(s.x / 0.42f);
            for (int k = 0; k < n; k++)
            {
                float x = -s.x / 2f + 0.3f + k * (s.x - 0.6f) / Mathf.Max(1, n - 1);
                if (Mathf.Abs(x) < 0.8f) continue;   // kapı önü boş
                float drop = 0.18f + (k % 3) * 0.08f;
                Box("Sicim", g, new Vector3(x, s.y - 0.08f - drop / 2f, fz - 0.55f), new Vector3(0.01f, drop, 0.01f), twine, null, false);
                ProcMesh.Place("OtDemeti", g, new Vector3(x, s.y - 0.1f - drop, fz - 0.55f), new Vector3(180f, k * 40f, 0), Vector3.one * (0.9f + (k % 2) * 0.25f), ProcMesh.HerbBundle(k % 3), herbs[k % 3]);
            }
            // bostan: kabarmış toprak sıraları, küçük yeşillik, alçak çit
            var bed = Group("Bostan", g, new Vector3(s.x / 2f + 2.4f, 0, fz + 1.2f)).transform;
            var soil = M.Get("garden_soil", new Color(0.16f, 0.11f, 0.08f), 0.2f, 0f, M.NoiseTexture);
            var leaf = M.Get("garden_leaf", new Color(0.14f, 0.24f, 0.1f), 0.2f);
            for (int r = 0; r < 3; r++)
            {
                Box("Sıra", bed, new Vector3(0, 0.07f, -0.9f + r * 0.9f), new Vector3(2.2f, 0.14f, 0.5f), soil, null, false);
                for (int k = 0; k < 6; k++)
                    ProcMesh.Place("Fide", bed, new Vector3(-0.9f + k * 0.36f, 0.12f, -0.9f + r * 0.9f), new Vector3(0, k * 60f, 0), Vector3.one * 0.32f, ForestFloor.Fern(k % 4), leaf);
            }
            PropFactory.FencePost(bed, new Vector3(0, 0, -1.6f), 90f, 3f);
        }

        /// <summary>Kömür ocağı: toprakla örtülü kubbe yığın, tüten delikler, yanında çuvallar; kulübe kapısında is.</summary>
        void Collier(Transform town, Transform g, Vector3 s, float fz)
        {
            var mound = Group("KömürYığını", g, new Vector3(0, 0, fz - 6.5f)).transform;
            var earth = M.Get("kiln_earth", new Color(0.12f, 0.1f, 0.08f), 0.15f, 0f, M.NoiseTexture);
            var sod = M.Get("kiln_sod", new Color(0.1f, 0.12f, 0.07f), 0.1f, 0f, M.NoiseTexture);
            Sphere("Yığın", mound, new Vector3(0, 0.1f, 0), new Vector3(4.8f, 2.6f, 4.8f), earth, true);
            for (int k = 0; k < 9; k++)   // üstüne serilmiş çimen kesekleri
            {
                var d = Quaternion.Euler(0, k * 40f, 0) * Vector3.forward;
                Box("Kesek", mound, d * 1.7f + Vector3.up * 0.75f, new Vector3(0.7f, 0.12f, 0.5f), sod, new Vector3(-32f, k * 40f, 0), false);
            }
            for (int k = 0; k < 3; k++)
            {
                var d = Quaternion.Euler(0, 30f + k * 120f, 0) * Vector3.forward;
                var hole = mound.TransformPoint(d * 1.2f + Vector3.up * 1.15f);
                Effects.ChimneySmoke(town, hole);
                Sphere("TütenDelik", mound, d * 1.2f + Vector3.up * 1.18f, new Vector3(0.22f, 0.06f, 0.22f), M.Emissive("kiln_glow", new Color(0.9f, 0.3f, 0.06f), 0.9f));
            }
            var sack = M.Get("coal_sack", new Color(0.2f, 0.18f, 0.15f), 0.08f, 0f, M.NoiseTexture);
            for (int k = 0; k < 4; k++)
                ProcMesh.Place("KömürÇuvalı", g, new Vector3(-s.x / 2f - 0.6f - (k % 2) * 0.55f, 0, fz - 0.8f - (k / 2) * 0.6f), new Vector3(0, k * 50f, 0), new Vector3(0.9f, 0.85f, 0.9f), ProcMesh.Sack(k % 3), sack);
            // kapının üstünde is lekesi
            Box("İs", g, new Vector3(0, 2.6f, fz - 0.03f), new Vector3(1.6f, 1.0f, 0.01f), M.Get("soot", new Color(0.03f, 0.028f, 0.025f), 0.05f), null, false);
        }

        /// <summary>Hızar: talaş yığınları, tahta istifi, yerde kopmuş kayış.</summary>
        void Sawmill(Transform g, Vector3 s, float fz, Material wood)
        {
            var dust = M.Get("sawdust", new Color(0.55f, 0.43f, 0.28f), 0.05f, 0f, M.NoiseTexture);
            for (int k = 0; k < 3; k++)
                Sphere("Talaş", g, new Vector3(s.x / 2f + 1.2f + k * 0.9f, 0f, fz - 1.5f - k * 0.7f), new Vector3(1.4f - k * 0.3f, 0.5f - k * 0.1f, 1.2f - k * 0.2f), dust);
            var plank = M.Wood(new Color(0.42f, 0.32f, 0.2f));
            for (int r = 0; r < 5; r++)
                for (int k = 0; k < 4; k++)
                    Box("Tahta", g, new Vector3(-s.x / 2f - 1.6f + k * 0.3f, 0.2f + r * 0.08f, fz + 0.5f), new Vector3(0.27f, 0.06f, 3.2f), plank, new Vector3(0, r % 2 == 0 ? 0 : 3f, 0), false);
            foreach (var x in new[] { -0.2f, 0.9f }) Box("Takoz", g, new Vector3(-s.x / 2f - 1.15f, 0.08f, fz + 0.5f + x * 1.2f), new Vector3(1.4f, 0.16f, 0.16f), wood, null, false);
            Box("KopukKayış", g, new Vector3(s.x / 2f + 0.6f, 0.03f, fz - 3.2f), new Vector3(0.14f, 0.02f, 2.6f), M.Get("belt_leather", new Color(0.18f, 0.1f, 0.06f), 0.35f), new Vector3(0, 35f, 0), false);
        }

        /// <summary>Harfli Kayın: beyaz, kara benekli kabuk, seyrek sarı yaprak; kabuğa oyulmuş harfler.</summary>
        void LetteredBeech(Transform root, Vector3 node)
        {
            var p = OnGround(node + new Vector3(-2.6f, 0, 2.2f));
            var g = Group("HarfliKayın", root, p, 25f).transform;
            var bark = M.Get("beech_bark", new Color(0.78f, 0.76f, 0.7f), 0.12f, 0f, M.NoiseTexture);
            ProcMesh.Place("Gövde", g, Vector3.zero, Vector3.zero, new Vector3(1.6f, 1.9f, 1.6f), ProcMesh.DeadTree(1), bark);
            var leaf = M.Foliage(new Color(0.42f, 0.34f, 0.1f));
            var rnd = new System.Random(77);
            for (int k = 0; k < 9; k++)
            {
                float a = k * 40f * Mathf.Deg2Rad, r = 1.2f + (float)rnd.NextDouble() * 1.8f;
                var cp = new Vector3(Mathf.Cos(a) * r, 5.2f + (float)rnd.NextDouble() * 2.2f, Mathf.Sin(a) * r);
                NatureMeshes.Place("Yaprak", g, cp, Vector3.one * (1.3f + (float)rnd.NextDouble() * 0.9f), NatureMeshes.LeafCanopy(k % 3), leaf, k * 50f);
            }
            var col = g.gameObject.AddComponent<CapsuleCollider>(); col.center = new Vector3(0, 2f, 0); col.radius = 0.4f; col.height = 4f;
            // oyulmuş harfler: düğümden bakınca görünen yüzde, koyu
            var toNode = node - p; toNode.y = 0; toNode.Normalize();
            var lp = g.InverseTransformDirection(toNode) * 0.36f + Vector3.up * 1.55f;
            var txt = Text3D("OyulmuşHarfler", g, lp, "H + Z\n1871", new Color(0.18f, 0.14f, 0.1f), 0.028f);
            txt.transform.localRotation = Quaternion.LookRotation(-g.InverseTransformDirection(toNode));
            _occupied.Add(p);
        }

        /// <summary>Kamp ateşinin yanında boş yatak: serili keçe, rulo battaniye, devrik tas.</summary>
        void Bedroll(Transform root, Vector3 pos, float yaw)
        {
            var g = Group("BoşYatak", root, pos, yaw).transform;
            Box("Keçe", g, new Vector3(0, 0.03f, 0), new Vector3(0.9f, 0.04f, 2f), M.Get("felt_mat", new Color(0.3f, 0.24f, 0.18f), 0.05f, 0f, M.NoiseTexture), null, false);
            Cyl("RuloBattaniye", g, new Vector3(0, 0.14f, 0.85f), new Vector3(0.22f, 0.42f, 0.22f), M.Get("wool_blanket", new Color(0.35f, 0.12f, 0.1f), 0.05f, 0f, M.NoiseTexture), new Vector3(0, 0, 90f), false);
            Box("AçıkBattaniye", g, new Vector3(0.1f, 0.06f, -0.25f), new Vector3(0.85f, 0.03f, 1.1f), M.Get("wool_blanket2", new Color(0.24f, 0.2f, 0.15f), 0.05f, 0f, M.NoiseTexture), new Vector3(0, 8f, 3f), false);
            Cyl("DevrikTas", g, new Vector3(0.7f, 0.06f, -0.6f), new Vector3(0.16f, 0.06f, 0.16f), M.Get("tin_cup", new Color(0.35f, 0.34f, 0.32f), 0.55f, 0.7f), new Vector3(80f, 0, 0), false);
        }
    }
}
