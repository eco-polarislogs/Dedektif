using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Kasabanın havasına ve hikâyesine göre iç mekân: duvar/zemin malzemesi, duvar üstü eşyalar, tavan, zemin izleri
    /// ve pencereden giren ışığın rengi. Böylece her kasabanın odaları birbirinden ayrılır:
    ///   Gölgeşehir — sağanak, soğuk, koyu ıslak ahşap; kapı önünde su birikintisi, ıslak şemsiye, gazete.
    ///   Sisören    — dağ yamacı; badanalı sıva, ahşap lambri, bakır kaplar, yün, kurutulmuş otlar.
    ///   Yıkıkköy   — çöken köy, Kızıl Ay; kabaran sıva, çatlaklar, su lekesi, damlayan tavan altında kova, kızıl ay ışığı.
    ///   Karaorman  — orman kulübeleri; koyu kütük duvar, çamurlu ayak izleri, çam dalları, post.
    /// Saklama yerleri (ön duvar ±3.1, yan duvarlarda Z=-1.9, zeminde (-2.3,-0.9) ve (2.4,-0.2)) ve pencere (sol duvar Z≈-0.1) boş bırakılır.
    /// </summary>
    public static class InteriorTown
    {
        const float W = InteriorGenerator.W, D = InteriorGenerator.D, H = InteriorGenerator.H;

        static string TownId => GameData.Current != null ? GameData.Current.Id : "";

        static Material Dark => M.Wood(new Color(0.2f, 0.13f, 0.08f));
        static Material Mid => M.Wood(new Color(0.34f, 0.22f, 0.13f));
        static Material Copper => M.Get("copper", new Color(0.62f, 0.32f, 0.18f), 0.7f, 0.8f);
        static Material Paper => M.Get("paper", new Color(0.9f, 0.86f, 0.74f), 0.05f);
        static Material Iron => M.Get("castiron", new Color(0.06f, 0.07f, 0.06f), 0.45f, 0.75f);

        /// <summary>Kırsal oda duvarı: kasabaya göre (binaya özel duvar varsa o önce gelir).</summary>
        public static Material WallFor()
        {
            switch (TownId)
            {
                case "golge_sehir": return M.Get("siding_golge", new Color(0.2f, 0.15f, 0.11f), 0.3f);
                case "sisoren": return M.Get("whitewash_sis", new Color(0.5f, 0.48f, 0.42f), 0.08f);
                case "yikikkoy": return M.Plaster(new Color(0.5f, 0.42f, 0.36f));
                case "karaorman": return M.Get("siding_kara", new Color(0.17f, 0.12f, 0.08f), 0.2f);
                default: return null;
            }
        }

        public static Material FloorFor()
        {
            switch (TownId)
            {
                case "yikikkoy": return M.Get("stonewall_house", new Color(0.36f, 0.33f, 0.3f), 0.2f);   // kaba taş döşeme
                case "karaorman": return M.Get("floor_rough", new Color(0.28f, 0.2f, 0.13f), 0.15f, 0f, M.WoodTexture);
                default: return null;
            }
        }

        static bool Plastered => TownId == "sisoren" || TownId == "yikikkoy";

        /// <summary>Oda kurulduktan sonra kasabaya ve hikâyeye özgü katman.</summary>
        public static void Dress(Transform t, BuildingDef d)
        {
            string town = TownId;
            if (string.IsNullOrEmpty(town) || town == "gizemli") return;
            var g = Group("KasabaKatmanı", t, Vector3.zero).transform;
            int seed = Mathf.Abs((d.Key ?? "").GetHashCode());
            var rnd = new System.Random(seed);
            float R() => (float)rnd.NextDouble();

            // Sıvalı duvarlarda ahşap lambri ve tavan bordürü
            if (Plastered)
            {
                foreach (var s in new[] { -1, 1 })
                {
                    Box("Lambri", g, new Vector3(s * (W / 2 - 0.03f), 0.5f, 0.8f), new Vector3(0.04f, 1.0f, D - 1.6f), Dark, collider: false);
                    Box("LambriKapak", g, new Vector3(s * (W / 2 - 0.06f), 1.02f, 0.8f), new Vector3(0.08f, 0.05f, D - 1.6f), Mid, collider: false);
                }
                Box("LambriArka", g, new Vector3(0, 0.5f, D / 2 - 0.03f), new Vector3(W, 1.0f, 0.04f), Dark, collider: false);
            }
            // Duvarın üst kısmında, yan duvarlarda uzun tahta raf ve üstünde kasabaya göre eşyalar (Z 1.2–3.6, Y 3.0)
            foreach (var s in new[] { -1, 1 })
            {
                float x = s * (W / 2 - 0.16f);
                float z0 = s < 0 ? 1.2f : 2.9f, z1 = 3.6f;
                Box("ÜstRaf", g, new Vector3(x, 3.0f, (z0 + z1) / 2), new Vector3(0.3f, 0.04f, z1 - z0), Mid, collider: false);
                for (float z = z0 + 0.15f; z < z1 - 0.1f; z += 0.32f + R() * 0.2f)
                    ShelfItem(g, new Vector3(x, 3.02f, z), town, rnd);
            }

            switch (town)
            {
                case "golge_sehir": Golge(g, rnd); break;
                case "sisoren": Sisoren(g, rnd); break;
                case "yikikkoy": Yikikkoy(g, rnd); break;
                case "karaorman": Karaorman(g, rnd); break;
            }
        }

        static void ShelfItem(Transform g, Vector3 p, string town, System.Random rnd)
        {
            int k = rnd.Next(5);
            switch (town == "sisoren" ? k : town == "karaorman" ? (k + 2) % 5 : k)
            {
                case 0: Cyl("BakırTencere", g, p + Vector3.up * 0.09f, new Vector3(0.22f, 0.09f, 0.22f), Copper, collider: false); break;
                case 1: Cyl("Testi", g, p + Vector3.up * 0.13f, new Vector3(0.13f, 0.13f, 0.13f), M.Get("u_clay", new Color(0.55f, 0.3f, 0.18f), 0.2f), collider: false); break;
                case 2: Box("Kutu", g, p + Vector3.up * 0.08f, new Vector3(0.22f, 0.16f, 0.18f), Dark, collider: false); break;
                case 3: Cyl("Kavanoz", g, p + Vector3.up * 0.1f, new Vector3(0.1f, 0.1f, 0.1f), M.Get("jar_glass", new Color(0.45f, 0.5f, 0.42f), 0.9f), collider: false); break;
                default: Box("Kitaplar", g, p + Vector3.up * 0.1f, new Vector3(0.16f, 0.2f, 0.3f), M.Get("u_cloth_books", new Color(0.3f, 0.16f, 0.1f), 0.1f), collider: false); break;
            }
        }

        static GameObject Decal(Transform g, Vector3 p, float size, Color c, int v, float yaw = 0f)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(g, false);
            q.transform.localPosition = p;
            q.transform.localRotation = Quaternion.Euler(90, yaw, 0);
            q.transform.localScale = Vector3.one * size;
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = M.Splatter(c, v, 0.2f);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return q;
        }

        static void WallCrack(Transform g, Vector3 start, float sideX, System.Random rnd)
        {
            // Duvarda zikzak çatlak (ince koyu parçalar)
            var mat = M.Get("u_crack", new Color(0.05f, 0.04f, 0.035f), 0.1f);
            var p = start;
            for (int i = 0; i < 7; i++)
            {
                float len = 0.18f + (float)rnd.NextDouble() * 0.2f, ang = -60f + (float)rnd.NextDouble() * 120f;
                var dir = Quaternion.Euler(ang, 0, 0) * Vector3.down;
                Box("Çatlak", g, p + dir * len / 2, new Vector3(0.012f, len, 0.02f), mat, new Vector3(ang, 0, 0), false).transform.localPosition = new Vector3(sideX, (p + dir * len / 2).y, (p + dir * len / 2).z);
                p += dir * len;
            }
        }

        static void Golge(Transform g, System.Random rnd)
        {
            // Sağanak: kapı önünde ıslak iz ve birikinti, ıslak şemsiye, masada gazete; pencereden soğuk mavi ışık
            Decal(g, new Vector3(0.2f, 0.006f, -3.2f), 1.1f, new Color(0.05f, 0.06f, 0.07f), 1);
            for (int i = 0; i < 4; i++) Decal(g, new Vector3(-0.2f + i * 0.18f, 0.007f, -2.6f + i * 0.45f), 0.22f, new Color(0.08f, 0.07f, 0.06f), i + 2, i * 20);
            var u = Group("IslakŞemsiye", g, new Vector3(1.3f, 0, -3.6f)).transform;
            Cyl("Gövde", u, new Vector3(0, 0.45f, 0), new Vector3(0.12f, 0.4f, 0.12f), M.Get("umbrella", new Color(0.05f, 0.05f, 0.06f), 0.85f), new Vector3(6, 0, 0), false);
            Cyl("Sap", u, new Vector3(0, 0.95f, 0.03f), new Vector3(0.015f, 0.1f, 0.015f), Mid, collider: false);
            PointLight("YağmurIşığı", g, new Vector3(-W / 2 + 0.6f, 2.2f, -0.1f), new Color(0.55f, 0.65f, 0.85f), 0.9f, 5f);
        }

        static void Sisoren(Transform g, System.Random rnd)
        {
            // Dağ evi: duvarda asılı bakır kaplar ve çan, tavandan kurutulmuş ot, yün yolluk; pencereden yeşilimsi gün ışığı
            for (int i = 0; i < 3; i++)
                Cyl("AsılıBakır", g, new Vector3(-W / 2 + 0.08f, 2.5f, 1.5f + i * 0.5f), new Vector3(0.28f - i * 0.04f, 0.02f, 0.28f - i * 0.04f), Copper, new Vector3(0, 0, 90), false);
            for (int i = 0; i < 6; i++)
            {
                float x = -3.6f + i * 1.4f;
                Cyl("İp", g, new Vector3(x, H - 0.4f, -1.2f), new Vector3(0.008f, 0.18f, 0.008f), Iron, collider: false);
                ProcMesh.Place("OtDemeti", g, new Vector3(x, H - 0.58f, -1.2f), new Vector3(0, i * 53f, 0), Vector3.one * 1.2f, ProcMesh.HerbBundle(i % 4), M.Get("herb_sis", new Color(0.32f, 0.36f, 0.2f), 0.05f));
            }
            Box("Yolluk", g, new Vector3(0, 0.006f, -2.6f), new Vector3(1.0f, 0.01f, 1.8f), M.Get("kilimw_sis", new Color(0.2f, 0.26f, 0.2f), 0.04f, 0f, ProceduralTextures.Weave), collider: false);
            PointLight("DağIşığı", g, new Vector3(-W / 2 + 0.6f, 2.2f, -0.1f), new Color(0.75f, 0.9f, 0.78f), 1.1f, 5.5f);
        }

        static void Yikikkoy(Transform g, System.Random rnd)
        {
            // Çöken köy: duvar dibinde su lekesi, çatlaklar, dökülmüş sıva parçaları, damlayan tavanın altında kova,
            // tavandan sarkan kopuk kiriş; pencereden kızıl ay ışığı (hikâye: Kızıl Ay gecesi, göl taşıyor)
            var damp = M.Get("u_damp", new Color(0.18f, 0.14f, 0.12f), 0.35f);
            foreach (var s in new[] { -1, 1 }) Box("SuLekesi", g, new Vector3(s * (W / 2 - 0.05f), 0.25f, 1.2f), new Vector3(0.02f, 0.5f, D - 3f), damp, collider: false);
            WallCrack(g, new Vector3(0, 3.6f, 2.2f), -W / 2 + 0.06f, rnd);
            WallCrack(g, new Vector3(0, 3.4f, 3.0f), W / 2 - 0.06f, rnd);
            var plaster = M.Get("u_plaster_chunk", new Color(0.55f, 0.5f, 0.45f), 0.1f);
            for (int i = 0; i < 9; i++)
            {
                float x = (i % 2 == 0 ? -1 : 1) * (W / 2 - 0.35f - (float)rnd.NextDouble() * 0.4f), z = 0.6f + (float)rnd.NextDouble() * 2.8f;
                Box("SıvaParçası", g, new Vector3(x, 0.02f, z), new Vector3(0.12f + (float)rnd.NextDouble() * 0.15f, 0.03f, 0.1f + (float)rnd.NextDouble() * 0.12f), plaster, new Vector3(0, (float)rnd.NextDouble() * 90f, (float)rnd.NextDouble() * 10f), false);
            }
            var b = Group("Kova", g, new Vector3(3.4f, 0, 0.9f)).transform;
            Cyl("Gövde", b, new Vector3(0, 0.18f, 0), new Vector3(0.3f, 0.18f, 0.3f), M.Get("u_tin", new Color(0.45f, 0.42f, 0.3f), 0.5f, 0.6f));
            Cyl("Su", b, new Vector3(0, 0.3f, 0), new Vector3(0.27f, 0.005f, 0.27f), M.Get("u_water", new Color(0.05f, 0.07f, 0.07f), 0.95f), collider: false);
            Decal(g, new Vector3(3.4f, 0.006f, 0.9f), 0.9f, new Color(0.06f, 0.06f, 0.06f), 3);
            Box("KopukKiriş", g, new Vector3(-1.8f, H - 0.7f, -1.4f), new Vector3(0.2f, 0.2f, 2.2f), Dark, new Vector3(18, 12, 0), false);
            PointLight("KızılAy", g, new Vector3(-W / 2 + 0.6f, 2.4f, -0.1f), new Color(0.95f, 0.35f, 0.25f), 1.1f, 5.5f);
        }

        static void Karaorman(Transform g, System.Random rnd)
        {
            // Orman kulübesi: kapıdan içeri çamurlu ayak izleri, köşelerde çam dalı, duvarda post, tavanda kuruyan mantar dizisi; soğuk mor-mavi ışık
            var mud = new Color(0.13f, 0.09f, 0.05f);
            for (int i = 0; i < 7; i++)
                Decal(g, new Vector3((i % 2 == 0 ? -0.15f : 0.15f) + Mathf.Sin(i * 0.7f) * 0.3f, 0.007f, -3.4f + i * 0.5f), 0.2f, mud, i, i * 13);
            Decal(g, new Vector3(0, 0.006f, -3.5f), 0.9f, mud, 2);
            var pine = M.Get("needles_dark", new Color(0.08f, 0.14f, 0.09f), 0.12f, 0f, ProceduralTextures.Needles);
            foreach (var p in new[] { new Vector3(-4.5f, 0.3f, 3.6f), new Vector3(4.5f, 0.3f, 3.6f) })
                for (int i = 0; i < 3; i++) NatureMeshes.Place("ÇamDalı", g, p + new Vector3(0, i * 0.08f, -i * 0.12f), new Vector3(0.7f, 0.35f, 0.7f), NatureMeshes.PineCanopy(i % 4), pine, i * 70f).transform.localRotation = Quaternion.Euler(80, i * 40f, 0);
            Box("Post", g, new Vector3(W / 2 - 0.05f, 2.4f, 3.2f), new Vector3(0.02f, 1.0f, 0.8f), M.Get("u_cloth_pelt", new Color(0.33f, 0.24f, 0.16f), 0.08f, 0f, M.NoiseTexture), collider: false);
            for (int i = 0; i < 7; i++) ProcMesh.Place("KuruMantar", g, new Vector3(-2.4f + i * 0.35f, H - 0.56f - Mathf.Sin(i * 0.45f) * 0.15f, 3.2f), new Vector3(180, i * 40f, 8), Vector3.one * 0.11f, ProcMesh.Mushroom(), M.Get("u_mushroom", new Color(0.42f, 0.32f, 0.22f), 0.1f));
            Box("Kordon", g, new Vector3(0, H - 0.55f, 3.2f), new Vector3(2.6f, 0.01f, 0.01f), Iron, collider: false);
            PointLight("OrmanIşığı", g, new Vector3(-W / 2 + 0.6f, 2.2f, -0.1f), new Color(0.6f, 0.62f, 0.85f), 0.8f, 5f);
        }
    }
}
