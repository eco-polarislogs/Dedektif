using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using D_ = Dedektif3D.World.InteriorDressing;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Dükkân olmayan binaların kendine özgü iç mekânları (cami, ev, hamam, mektep, konak, değirmen, orman kulübeleri...).
    /// Bunlara tezgâh ve duvar boyu dükkân rafı konmaz. Oda yerel koordinatı InteriorDressing ile aynı:
    /// X -5..5, Z -4..4, Y 0..4.2; kapı -Z ortasında; NPC (0,0,2.8)'de durur; saklama yerleri (±3.1 ön duvar,
    /// yan duvarlarda Z=-1.9, zeminde (-2.3,-0.9) ve (2.4,-0.2)) boş bırakılır.
    /// </summary>
    public static class InteriorUnique
    {
        const float W = InteriorGenerator.W, D = InteriorGenerator.D, H = InteriorGenerator.H;

        static Material Dark => M.Wood(new Color(0.2f, 0.13f, 0.08f));
        static Material Mid => M.Wood(new Color(0.34f, 0.22f, 0.13f));
        static Material Raw => M.Wood(new Color(0.42f, 0.32f, 0.2f));
        static Material Iron => M.Get("castiron", new Color(0.06f, 0.07f, 0.06f), 0.45f, 0.75f);
        static Material Brass => M.Get("brass", new Color(0.75f, 0.6f, 0.25f), 0.8f, 0.9f);
        static Material Cloth(string k, Color c) => M.Get("u_cloth_" + k, c, 0.08f, 0f, k.StartsWith("pelt") || k == "rugpelt" ? ProceduralTextures.Fur : M.NoiseTexture);
        static Material Stone => M.Get("u_stone", new Color(0.45f, 0.44f, 0.41f), 0.25f, 0f, M.NoiseTexture);
        static Material Marble => M.Get("u_marble", new Color(0.78f, 0.76f, 0.72f), 0.7f);
        static Material Coal => M.Get("u_coal", new Color(0.035f, 0.035f, 0.04f), 0.35f, 0f, M.NoiseTexture);
        static Material Paper => M.Get("paper", new Color(0.9f, 0.86f, 0.74f), 0.05f);

        static readonly System.Collections.Generic.HashSet<string> Keys = new System.Collections.Generic.HashSet<string>
        {
            "cami", "mezarlik_bekcisi", "aga_konagi", "mektep", "hamam", "jandarma_karakolu", "gol_feneri", "su_degirmeni",
            "kayikhane", "balikci_barakasi", "iskele_ambari", "han", "giris", "kesim", "hizar", "komur", "avci", "sifaci", "kayin", "ahir",
        };

        static readonly System.Collections.Generic.HashSet<string> Workshops = new System.Collections.Generic.HashSet<string>
        {
            "demirci", "oduncu", "hurdaci", "tupcu", "telgrafhane", "muhtar", "muhtarlik", "sinema",
        };

        /// <summary>Atölye / ofis (arketip anahtarı): tezgâh ve şişe rafı yok; InteriorDressing'in kendi donanımı + arka duvar parçası.</summary>
        public static bool IsWorkshop(string baseKey) => baseKey != null && Workshops.Contains(baseKey);

        /// <summary>Atölye ve ofislerin arka duvarı (raf yerine işe uygun ana parça).</summary>
        public static void Workshop(Transform t, string baseKey, string rawKey)
        {
            var g = Group("Atölye", t, Vector3.zero).transform;
            float z = D / 2 - 0.3f;
            switch (baseKey)
            {
                case "demirci":
                    // Alet panosu: çekiç, maşa, nal sırası; önünde su teknesi
                    Box("Pano", g, new Vector3(1.6f, 2.0f, D / 2 - 0.05f), new Vector3(3.0f, 1.6f, 0.05f), Dark, collider: false);
                    for (int i = 0; i < 7; i++) Box("Alet", g, new Vector3(0.4f + i * 0.4f, 2.0f, D / 2 - 0.1f), new Vector3(0.04f, 0.9f - (i % 3) * 0.15f, 0.04f), Iron, new Vector3(0, 0, (i % 2) * 6 - 3), false);
                    Box("SuTeknesi", g, new Vector3(1.0f, 0.3f, 2.8f), new Vector3(1.4f, 0.6f, 0.6f), Raw);
                    Box("Su", g, new Vector3(1.0f, 0.56f, 2.8f), new Vector3(1.3f, 0.02f, 0.5f), M.Get("u_water", new Color(0.05f, 0.07f, 0.07f), 0.95f), collider: false);
                    for (int i = 0; i < 6; i++) Box("DemirÇubuk", g, new Vector3(3.4f, 0.05f + i * 0.04f, 3.2f), new Vector3(1.6f, 0.03f, 0.03f), Iron, new Vector3(0, i * 4, 0), false);
                    break;
                case "oduncu":
                    for (int r = 0; r < 3; r++)
                        for (int i = 0; i < 4 - r; i++)
                            Cyl("Kütük", g, new Vector3(-3.2f + i * 0.55f + r * 0.27f, 0.25f + r * 0.45f, z - 0.2f), new Vector3(0.48f, 1.0f, 0.48f), M.Bark(new Color(0.3f, 0.22f, 0.15f)), new Vector3(0, 0, 90));
                    var saw = Group("Tezgâh", g, new Vector3(1.8f, 0, 2.6f)).transform;
                    foreach (var x in new[] { -0.7f, 0.7f }) Box("Ayak", saw, new Vector3(x, 0.35f, 0), new Vector3(0.08f, 0.7f, 0.6f), Dark, new Vector3(0, 0, x * 12), false);
                    Cyl("Tomruk", saw, new Vector3(0, 0.82f, 0), new Vector3(0.36f, 1.0f, 0.36f), M.Bark(new Color(0.34f, 0.25f, 0.16f)), new Vector3(0, 0, 90));
                    break;
                case "hurdaci":
                    for (int i = 0; i < 5; i++) PropFactory.Crate(g, new Vector3(-3.6f + (i % 3) * 0.8f, (i / 3) * 0.7f, z - 0.2f), 0.7f);
                    Cyl("Teker", g, new Vector3(1.4f, 0.55f, z), new Vector3(1.1f, 0.05f, 1.1f), Raw, new Vector3(90, 0, 0), false);
                    for (int i = 0; i < 6; i++) Cyl("Hurda", g, new Vector3(2.6f + (i % 3) * 0.4f, 0.1f + (i / 3) * 0.2f, 2.8f), new Vector3(0.14f, 0.2f, 0.14f), M.Get("u_rust", new Color(0.35f, 0.2f, 0.12f), 0.3f, 0.4f), new Vector3(i * 30, 0, 90), false);
                    PropFactory.Barrel(g, new Vector3(3.8f, 0, 3.2f));
                    break;
                case "tupcu":
                    // Gazyağcı: sıra sıra gaz yağı varilleri ve teneke bidonlar
                    for (int i = 0; i < 6; i++) PropFactory.Barrel(g, new Vector3(-3.8f + i * 0.75f, 0, z - 0.15f));
                    for (int i = 0; i < 10; i++) Box("Teneke", g, new Vector3(1.4f + (i % 5) * 0.32f, 0.17f + (i / 5) * 0.34f, 3.4f), new Vector3(0.28f, 0.34f, 0.2f), M.Get("u_tin", new Color(0.45f, 0.42f, 0.3f), 0.5f, 0.6f), collider: false);
                    break;
                case "telgrafhane":
                    // Mektup gözleri: arka duvarda bölmeli posta dolabı
                    var pig = Group("MektupGözleri", g, new Vector3(1.4f, 0, D / 2 - 0.25f)).transform;
                    Box("Gövde", pig, new Vector3(0, 1.4f, 0), new Vector3(2.4f, 1.6f, 0.4f), Dark);
                    for (int r = 0; r < 5; r++)
                        for (int c = 0; c < 8; c++)
                        {
                            Box("Göz", pig, new Vector3(-1.05f + c * 0.3f, 0.75f + r * 0.3f, -0.18f), new Vector3(0.26f, 0.25f, 0.06f), M.Get("u_cubby", new Color(0.08f, 0.05f, 0.03f)), collider: false);
                            if ((r * 3 + c * 5) % 4 != 0) Box("Zarf", pig, new Vector3(-1.05f + c * 0.3f, 0.7f + r * 0.3f, -0.2f), new Vector3(0.2f, 0.12f, 0.02f), Paper, new Vector3(0, 0, (c * 7) % 10 - 5), false);
                        }
                    D_.Table(g, new Vector3(1.4f, 0, 2.4f), new Vector2(1.6f, 0.7f));
                    break;
                case "muhtar": case "muhtarlik":
                    D_.Table(g, new Vector3(0, 0, 2.2f), new Vector2(1.8f, 0.9f), 0f, 0.8f);
                    D_.Chair(g, new Vector3(0, 0, 2.9f), 180f);
                    Box("MühürKutusu", g, new Vector3(0.5f, 0.85f, 2.1f), new Vector3(0.15f, 0.08f, 0.12f), Brass, collider: false);
                    for (int i = 0; i < 4; i++) Box("Defter", g, new Vector3(-0.5f, 0.84f + i * 0.05f, 2.2f), new Vector3(0.32f, 0.045f, 0.24f), Cloth("reg" + i, new Color(0.25f + i * 0.04f, 0.13f, 0.08f)), new Vector3(0, i * 6, 0), false);
                    D_.Bookcase(g, new Vector3(-2.8f, 0, D / 2 - 0.25f), 180f, 2.2f, 5, 2.4f);
                    break;
                case "sinema":
                    // Hayal feneri gösterisi: arka duvarda gerili beyaz perde
                    Box("Perde", g, new Vector3(0, 2.2f, D / 2 - 0.08f), new Vector3(4.2f, 2.4f, 0.02f), M.Emissive("u_screen", new Color(0.85f, 0.8f, 0.68f), 0.35f), collider: false);
                    Box("PerdeÇerçeve", g, new Vector3(0, 2.2f, D / 2 - 0.05f), new Vector3(4.5f, 2.7f, 0.03f), Dark, collider: false);
                    foreach (var x in new[] { -2.6f, 2.6f }) Box("Kadife", g, new Vector3(x, 2.1f, D / 2 - 0.15f), new Vector3(0.6f, 3.2f, 0.08f), Cloth("velvet_c", new Color(0.4f, 0.05f, 0.07f)), collider: false);
                    break;
            }
        }

        /// <summary>Bu bina dükkân değil mi? (tezgâh ve raf kurulmaz). Kasabalı evleri de dahil.</summary>
        public static bool Handles(string key) => key != null && (key.StartsWith("kasabali_evi") || Keys.Contains(key));

        /// <summary>Duvar malzemesi: taş/sıva binalar ahşap görünmesin.</summary>
        public static Material WallFor(string key)
        {
            switch (key)
            {
                case "cami": return M.Plaster(new Color(0.6f, 0.56f, 0.48f));
                case "hamam": return M.Plaster(new Color(0.62f, 0.6f, 0.55f));
                case "aga_konagi": return M.Plaster(new Color(0.5f, 0.4f, 0.3f));
                case "mektep": case "jandarma_karakolu": return M.Plaster(new Color(0.42f, 0.4f, 0.34f));
                case "komur": return M.Brick(new Color(0.22f, 0.2f, 0.19f));
                case "giris": case "kesim": case "hizar": case "avci": case "sifaci": case "kayin": return LogWallMat;
                default: return null;
            }
        }

        /// <summary>Karaorman kulübe duvarı: yuvarlak gölgeli kütük sıraları ve sıva derzi.</summary>
        static Material LogWallMat => M.Get("cabin_logwall", new Color(0.5f, 0.4f, 0.31f), 0.12f, 0f, ProceduralTextures.LogWall);

        public static Material FloorFor(string key) => key == "hamam" ? RoomDetail.TileFloor(new Color(0.66f, 0.64f, 0.6f)) : null;

        public static void Furnish(Transform t, BuildingDef d)
        {
            string k = d.Key ?? "";
            var g = Group("Özel", t, Vector3.zero).transform;
            if (k.StartsWith("kasabali_evi")) { Ev(g); return; }
            switch (k)
            {
                case "cami": Cami(g); break;
                case "mezarlik_bekcisi": Bekci(g); break;
                case "aga_konagi": Konak(g); break;
                case "mektep": Mektep(g); break;
                case "hamam": Hamam(g); break;
                case "jandarma_karakolu": Jandarma(g); break;
                case "gol_feneri": Fener(g); break;
                case "su_degirmeni": Degirmen(g); break;
                case "kayikhane": case "balikci_barakasi": case "iskele_ambari": Kayik(g, k); break;
                case "han": Han(g); break;
                case "giris": Kamp(g); break;
                case "kesim": case "hizar": Hizar(g); break;
                case "komur": Komur(g); break;
                case "avci": Avci(g); break;
                case "sifaci": case "kayin": Sifaci(g); break;
                case "ahir": Ahir(g); break;
            }
            if (k == "giris" || k == "kesim" || k == "hizar" || k == "avci" || k == "sifaci" || k == "kayin" || k == "komur") Cabin(g, k);
        }

        /// <summary>
        /// Karaorman kulübesi ortak ayrıntıları (duvar diplerinde, çarpışmasız; ortası ve kapı önü boş kalır):
        /// tavan kirişleri, ay ışığı sızan pencere, odun yığını, kütüğe saplı balta, askıda palto, teneke rafı,
        /// yerde post, su kovası ve fıçı, kirişe asılı fener; ateşi olmayan kulübede demir soba.
        /// </summary>
        static void Cabin(Transform t, string k)
        {
            var bark = M.Bark(new Color(0.24f, 0.17f, 0.11f));
            // tavan kirişleri (yuvarlak kütük) ve mertekler
            for (int i = 0; i < 5; i++)
                Cyl("Kiriş", t, new Vector3(0, H - 0.18f, -3.2f + i * 1.6f), new Vector3(0.26f, W / 2f, 0.26f), bark, new Vector3(0, 0, 90f), false);
            for (int i = 0; i < 2; i++)
                Cyl("Mertek", t, new Vector3(-2.5f + i * 5f, H - 0.42f, 0), new Vector3(0.2f, D / 2f, 0.2f), bark, new Vector3(90f, 0, 0), false);

            // sol duvarda pencere: ay ışığı, dört göz, kepenk
            var win = Group("Pencere", t, new Vector3(-W / 2f + 0.06f, 1.9f, 1.4f), 90f).transform;
            Box("Kasa", win, Vector3.zero, new Vector3(1.1f, 0.95f, 0.08f), Dark, collider: false);
            Box("Cam", win, new Vector3(0, 0, 0.03f), new Vector3(0.95f, 0.8f, 0.01f), M.Emissive("cabin_moonglass", new Color(0.32f, 0.36f, 0.5f), 0.45f), collider: false);
            Box("Kayıt", win, new Vector3(0, 0, 0.045f), new Vector3(0.05f, 0.82f, 0.02f), Dark, collider: false);
            Box("Kayıt", win, new Vector3(0, 0, 0.045f), new Vector3(0.97f, 0.05f, 0.02f), Dark, collider: false);
            Box("Kepenk", win, new Vector3(-0.78f, 0, 0.06f), new Vector3(0.5f, 0.95f, 0.04f), Mid, new Vector3(0, -35f, 0), false);
            Box("Pervaz", win, new Vector3(0, -0.52f, 0.08f), new Vector3(1.2f, 0.06f, 0.16f), Dark, collider: false);
            var moon = PointLight("AyIşığı", win, new Vector3(0, 0, 0.8f), new Color(0.55f, 0.6f, 0.8f), 0.7f, 4.5f);

            // odun yığını: sol ön köşe
            var logs = Group("OdunYığını", t, new Vector3(-W / 2f + 0.45f, 0, -2.7f)).transform;
            for (int row = 0; row < 4; row++)
                for (int i = 0; i < 4 - row % 2; i++)
                    Cyl("Odun", logs, new Vector3(0, 0.1f + row * 0.17f, -0.5f + i * 0.2f + (row % 2) * 0.1f), new Vector3(0.17f, 0.32f, 0.17f), bark, new Vector3(0, 0, 90f), false);
            // kütüğe saplı balta
            var block = Group("BaltaKütüğü", t, new Vector3(-3.7f, 0, -3.1f)).transform;
            Cyl("Kütük", block, new Vector3(0, 0.25f, 0), new Vector3(0.5f, 0.25f, 0.5f), bark, null, false);
            Cyl("KesikYüz", block, new Vector3(0, 0.502f, 0), new Vector3(0.48f, 0.002f, 0.48f), M.Wood(new Color(0.55f, 0.42f, 0.28f)), null, false);
            var axe = Group("Balta", block, new Vector3(0.05f, 0.52f, 0), 20f).transform;
            axe.localRotation = Quaternion.Euler(0, 20f, 28f);
            Box("BaltaAğzı", axe, new Vector3(0, 0.02f, 0), new Vector3(0.16f, 0.12f, 0.025f), Iron, collider: false);
            Cyl("BaltaSapı", axe, new Vector3(0.05f, 0.38f, 0), new Vector3(0.035f, 0.36f, 0.035f), Raw, new Vector3(0, 0, -8f), false);

            // sağ duvarda askı tahtası ve paltolar
            var pegs = Group("Askı", t, new Vector3(W / 2f - 0.05f, 2.05f, -1.6f), -90f).transform;
            Box("Tahta", pegs, Vector3.zero, new Vector3(1.6f, 0.12f, 0.04f), Dark, collider: false);
            for (int i = 0; i < 3; i++)
            {
                Cyl("Çivi", pegs, new Vector3(-0.55f + i * 0.55f, 0, 0.08f), new Vector3(0.03f, 0.07f, 0.03f), Dark, new Vector3(90f, 0, 0), false);
                if (i != 1)
                    ProcMesh.Place("Palto", pegs, new Vector3(-0.55f + i * 0.55f, -0.04f, 0.14f), Vector3.zero, Vector3.one * 0.95f, ProcMesh.Coat(i == 0 ? 1.05f : 0.75f, i),
                        Cloth("coat" + i, i == 0 ? new Color(0.17f, 0.15f, 0.13f) : new Color(0.3f, 0.22f, 0.14f)));
            }
            // sağ duvarda teneke ve kavanoz rafı
            var shelf = Group("Raf", t, new Vector3(W / 2f - 0.2f, 1.55f, 1.2f), -90f).transform;
            Box("Tahta", shelf, Vector3.zero, new Vector3(1.6f, 0.04f, 0.3f), Raw, collider: false);
            foreach (var x in new[] { -0.7f, 0.7f }) Box("Kulak", shelf, new Vector3(x, -0.12f, 0.08f), new Vector3(0.04f, 0.22f, 0.04f), Dark, collider: false);
            for (int i = 0; i < 6; i++)
            {
                float x = -0.65f + i * 0.26f;
                if (i % 3 == 2) Cyl("Kavanoz", shelf, new Vector3(x, 0.1f, 0), new Vector3(0.11f, 0.08f, 0.11f), M.Get("jar_glass_dim", new Color(0.35f, 0.38f, 0.3f), 0.85f), collider: false);
                else Cyl("Teneke", shelf, new Vector3(x, 0.1f, 0), new Vector3(0.12f, 0.08f + (i % 2) * 0.03f, 0.12f), M.Get("detail_tin_" + (i % 3), Color.Lerp(new Color(0.35f, 0.33f, 0.28f), new Color(0.2f, 0.16f, 0.12f), (i % 3) / 2f), 0.5f, 0.6f), collider: false);
            }

            // yerde post (ortada, düz; çarpışmasız)
            var rug = Group("YerPostu", t, new Vector3(0.6f, 0.012f, 0.5f), 15f).transform;
            rug.localRotation = Quaternion.Euler(90f, 15f, 0);
            Box("Deri", rug, Vector3.zero, new Vector3(1.5f, 2.0f, 0.02f), Cloth("rugpelt", new Color(0.17f, 0.12f, 0.08f)), collider: false);
            foreach (var sx in new[] { -1f, 1f }) foreach (var sy in new[] { -0.7f, 0.7f })
                    Box("Bacak", rug, new Vector3(sx * 0.9f, sy, 0), new Vector3(0.45f, 0.2f, 0.02f), Cloth("rugpelt", new Color(0.17f, 0.12f, 0.08f)), new Vector3(0, 0, sx * sy * 25f), false);

            // su kovası ve fıçı: sağ ön köşe
            var bucket = M.Get("detail_bucket", new Color(0.24f, 0.23f, 0.21f), 0.4f, 0.5f);
            Cyl("Kova", t, new Vector3(4.4f, 0.17f, -3.3f), new Vector3(0.32f, 0.17f, 0.32f), Mid, null, false);
            Cyl("KovaÇemberi", t, new Vector3(4.4f, 0.28f, -3.3f), new Vector3(0.34f, 0.02f, 0.34f), bucket, null, false);
            Cyl("Su", t, new Vector3(4.4f, 0.3f, -3.3f), new Vector3(0.29f, 0.005f, 0.29f), M.Get("bucket_water", new Color(0.05f, 0.06f, 0.07f), 0.95f), null, false);
            Cyl("Fıçı", t, new Vector3(4.45f, 0.45f, -2.55f), new Vector3(0.6f, 0.45f, 0.6f), Mid, null, false);
            foreach (var y in new[] { 0.15f, 0.75f }) Cyl("FıçıÇemberi", t, new Vector3(4.45f, y, -2.55f), new Vector3(0.62f, 0.025f, 0.62f), Iron, null, false);

            // ateşi olmayan kulübe: demir soba ve tavana çıkan boru (sağ arka köşe yerine sol orta duvar dibi)
            if (k == "giris" || k == "kesim" || k == "hizar")
            {
                var st = Group("DemirSoba", t, new Vector3(-W / 2f + 0.65f, 0, -0.6f)).transform;
                Box("Gövde", st, new Vector3(0, 0.45f, 0), new Vector3(0.6f, 0.6f, 0.8f), Iron, collider: false);
                foreach (var x in new[] { -0.25f, 0.25f }) foreach (var z in new[] { -0.32f, 0.32f }) Box("Ayak", st, new Vector3(x, 0.07f, z), new Vector3(0.06f, 0.14f, 0.06f), Iron, collider: false);
                Box("AteşKapağı", st, new Vector3(0.305f, 0.45f, 0), new Vector3(0.01f, 0.22f, 0.3f), M.Emissive("stove_glow_dim", new Color(1f, 0.3f, 0.06f), 0.5f), collider: false);
                Cyl("Boru", st, new Vector3(0, 0.75f + (H - 0.95f) / 2f, 0.2f), new Vector3(0.14f, (H - 0.95f) / 2f, 0.14f), Iron, null, false);
                var sl = PointLight("SobaIşığı", st, new Vector3(0.6f, 0.4f, 0), new Color(1f, 0.45f, 0.18f), 0.6f, 2.6f);
                sl.gameObject.AddComponent<LightFlicker>().Init(sl, 0.2f);
            }
            // kirişe asılı fener (arka orta), sönük sıcak ışık
            var hang = Group("AsılıFener", t, new Vector3(1.8f, H - 0.3f, 2.4f)).transform;
            Box("Zincir", hang, new Vector3(0, -0.25f, 0), new Vector3(0.012f, 0.5f, 0.012f), Iron, collider: false);
            Cyl("FenerCamı", hang, new Vector3(0, -0.62f, 0), new Vector3(0.14f, 0.11f, 0.14f), M.Emissive("lantern_glass_dim", new Color(1f, 0.55f, 0.22f), 0.7f), null, false);
            Cyl("FenerKapağı", hang, new Vector3(0, -0.48f, 0), new Vector3(0.17f, 0.025f, 0.17f), Iron, null, false);
            Cyl("FenerTabanı", hang, new Vector3(0, -0.75f, 0), new Vector3(0.17f, 0.025f, 0.17f), Iron, null, false);
            PointLight("FenerIşığı", hang, new Vector3(0, -0.9f, 0), new Color(1f, 0.62f, 0.32f), 0.9f, 5f);
        }

        // ---------------------------------------------------------------- ortak parçalar
        static void Bed(Transform t, Vector3 p, float yaw, Color quilt)
        {
            var b = Group("Karyola", t, p, yaw).transform;
            Box("Çerçeve", b, new Vector3(0, 0.3f, 0), new Vector3(1.0f, 0.3f, 2.0f), Dark);
            Box("Şilte", b, new Vector3(0, 0.5f, 0), new Vector3(0.95f, 0.14f, 1.9f), Cloth("sheet", new Color(0.7f, 0.66f, 0.58f)), collider: false);
            Box("Yorgan", b, new Vector3(0, 0.6f, -0.2f), new Vector3(0.98f, 0.08f, 1.3f), Cloth("quilt" + ColorUtility.ToHtmlStringRGB(quilt), quilt), collider: false);
            Box("Yastık", b, new Vector3(0, 0.62f, 0.75f), new Vector3(0.7f, 0.12f, 0.3f), Cloth("pillow", new Color(0.8f, 0.77f, 0.7f)), collider: false);
            Box("BaşTahtası", b, new Vector3(0, 0.75f, 0.98f), new Vector3(1.0f, 0.9f, 0.06f), Dark, collider: false);
        }

        static void Leaning(Transform t, Vector3 p, string what, float lean)
        {
            var g = Group(what, t, p, 0f).transform;
            g.localRotation = Quaternion.Euler(lean, 0, 0);
            Cyl("Sap", g, new Vector3(0, 0.6f, 0), new Vector3(0.035f, 0.6f, 0.035f), Raw, collider: false);
            if (what == "Kürek") Box("Ağız", g, new Vector3(0, 0.08f, 0), new Vector3(0.22f, 0.28f, 0.02f), Iron, collider: false);
            else if (what == "Kazma") Box("Uç", g, new Vector3(0, 1.18f, 0), new Vector3(0.55f, 0.05f, 0.05f), Iron, new Vector3(0, 0, 8), false);
            else if (what == "Kürekçi") Box("Pala", g, new Vector3(0, 0.1f, 0), new Vector3(0.16f, 0.5f, 0.02f), Mid, collider: false);
            else if (what == "Tüfek") { Box("Kundak", g, new Vector3(0, 0.15f, 0), new Vector3(0.06f, 0.35f, 0.04f), Mid, collider: false); Cyl("Namlu", g, new Vector3(0, 0.75f, 0.01f), new Vector3(0.018f, 0.45f, 0.018f), Iron, collider: false); }
        }

        static void Lantern(Transform t, Vector3 p, float i = 1.1f) => D_.OilLamp(t, p, i);

        static void Rope(Transform t, Vector3 p)
        {
            for (int i = 0; i < 4; i++)
                Cyl("HalatKangal", t, p + new Vector3(0, 0.025f + i * 0.05f, 0), new Vector3(0.5f - i * 0.04f, 0.025f, 0.5f - i * 0.04f), Cloth("rope", new Color(0.5f, 0.42f, 0.28f)), collider: false);
        }

        static void Pelt(Transform t, Vector3 p, float yaw, Color c)
        {
            var g = Group("Post", t, p, yaw).transform;
            Box("Deri", g, Vector3.zero, new Vector3(0.9f, 1.2f, 0.02f), Cloth("pelt" + ColorUtility.ToHtmlStringRGB(c), c), collider: false);
            foreach (var s in new[] { -1, 1 }) Box("Bacak", g, new Vector3(s * 0.55f, 0.45f, 0), new Vector3(0.25f, 0.12f, 0.02f), Cloth("pelt" + ColorUtility.ToHtmlStringRGB(c), c), new Vector3(0, 0, s * 30), false);
        }

        // ---------------------------------------------------------------- binalar
        static void Ev(Transform t)
        {
            // Ev (InteriorDressing.Home şömine, kitaplık/karyola ve köşe masasını koyar): ortada sofra, arka duvarda büfe
            D_.Table(t, new Vector3(-0.9f, 0, 2.0f), new Vector2(1.6f, 0.9f));
            foreach (var p in new[] { new Vector3(-1.4f, 0, 1.35f), new Vector3(-0.4f, 0, 1.35f) }) D_.Chair(t, p, 0f);
            foreach (var p in new[] { new Vector3(-1.4f, 0, 2.65f), new Vector3(-0.4f, 0, 2.65f) }) D_.Chair(t, p, 180f);
            for (int i = 0; i < 4; i++) Cyl("Tabak", t, new Vector3(-1.4f + (i % 2) * 1.0f, 0.81f, 1.75f + (i / 2) * 0.5f), new Vector3(0.22f, 0.008f, 0.22f), M.Get("porcelain", new Color(0.85f, 0.82f, 0.75f), 0.6f), collider: false);
            Cyl("Sürahi", t, new Vector3(-0.9f, 0.92f, 2.0f), new Vector3(0.1f, 0.13f, 0.1f), M.Get("u_clay", new Color(0.55f, 0.3f, 0.18f), 0.2f), collider: false);
            var b = Group("Büfe", t, new Vector3(2.0f, 0, D / 2 - 0.3f)).transform;
            Box("Gövde", b, new Vector3(0, 0.5f, 0), new Vector3(1.8f, 1.0f, 0.5f), Dark);
            Box("Üst", b, new Vector3(0, 1.6f, 0.08f), new Vector3(1.7f, 1.2f, 0.32f), Dark, collider: false);
            for (int i = 0; i < 5; i++) Cyl("Tabak", b, new Vector3(-0.6f + i * 0.3f, 1.55f, -0.05f), new Vector3(0.22f, 0.008f, 0.22f), M.Get("porcelain", new Color(0.85f, 0.82f, 0.75f), 0.6f), new Vector3(80, 0, 0), false);
            Box("Örtü", b, new Vector3(0, 1.01f, -0.02f), new Vector3(1.6f, 0.01f, 0.46f), Cloth("lace", new Color(0.82f, 0.8f, 0.72f)), collider: false);
            Lantern(t, new Vector3(1.6f, 1.02f, D / 2 - 0.3f), 0.9f);
        }

        static void Cami(Transform t)
        {
            // Saf saf seccadeler, mihrap nişi, minber, kürsü, asma kandiller; tezgâh yok
            var rugA = Cloth("seccade_a", new Color(0.42f, 0.1f, 0.09f)); var rugB = Cloth("seccade_b", new Color(0.14f, 0.22f, 0.3f));
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 7; i++)
                {
                    var p = new Vector3(-3.6f + i * 1.2f, 0.006f, -2.6f + row * 1.5f);
                    if (Mathf.Abs(p.x - 2.4f) < 0.7f && Mathf.Abs(p.z + 0.2f) < 0.7f) continue;   // saklama yeri
                    Box("Seccade", t, p, new Vector3(0.95f, 0.012f, 1.3f), (i + row) % 2 == 0 ? rugA : rugB, collider: false);
                    Box("SeccadeKenar", t, p + new Vector3(0, -0.001f, 0), new Vector3(1.02f, 0.01f, 1.37f), Cloth("seccade_k", new Color(0.62f, 0.5f, 0.28f)), collider: false);
                }
            // Mihrap: arka duvarda sivri kemerli niş (yan yana dikmeler + kemer basamakları)
            var mih = Group("Mihrap", t, new Vector3(-1.4f, 0, D / 2 - 0.08f)).transform;
            var tile = M.Get("u_cini", new Color(0.18f, 0.38f, 0.45f), 0.6f, 0f, M.NoiseTexture);
            Box("NişZemin", mih, new Vector3(0, 1.3f, 0.02f), new Vector3(1.1f, 2.6f, 0.04f), tile, collider: false);
            for (int i = 0; i < 6; i++)
            {
                float w = 1.1f - i * 0.18f;
                Box("Kemer", mih, new Vector3(0, 2.6f + i * 0.09f, 0.01f), new Vector3(w, 0.1f, 0.05f), tile, collider: false);
            }
            Box("Çerçeve", mih, new Vector3(0, 1.6f, -0.02f), new Vector3(1.45f, 3.3f, 0.03f), Marble, collider: false);
            // Minber: sağda merdivenli kürsü
            var min = Group("Minber", t, new Vector3(1.6f, 0, D / 2 - 0.8f), 90f).transform;
            for (int s = 0; s < 6; s++) Box("Basamak", min, new Vector3(0, (s + 1) * 0.12f, -0.9f + s * 0.3f), new Vector3(0.8f, (s + 1) * 0.24f, 0.3f), Mid);
            Box("MinberGövde", min, new Vector3(0, 0.9f, 0.75f), new Vector3(0.8f, 1.8f, 0.5f), Mid);
            for (int s = 0; s < 6; s++) Cyl("Korkuluk", min, new Vector3(0.38f, 0.55f + s * 0.24f, -0.9f + s * 0.3f), new Vector3(0.03f, 0.3f, 0.03f), Dark, collider: false);
            Box("Köşk", min, new Vector3(0, 2.4f, 0.75f), new Vector3(0.8f, 1.2f, 0.5f), Dark, collider: false);
            Cyl("Külah", min, new Vector3(0, 3.25f, 0.75f), new Vector3(0.45f, 0.4f, 0.45f), Dark, collider: false);
            // Kürsü ve rahle üstünde kitap
            var rah = Group("Rahle", t, new Vector3(-3.6f, 0, 2.4f), 30f).transform;
            Box("Ayak", rah, new Vector3(0, 0.15f, 0), new Vector3(0.5f, 0.3f, 0.04f), Dark, new Vector3(0, 0, 0), false);
            Box("Kanat1", rah, new Vector3(0, 0.32f, -0.08f), new Vector3(0.5f, 0.02f, 0.25f), Dark, new Vector3(-20, 0, 0), false);
            Box("Kitap", rah, new Vector3(0, 0.36f, -0.08f), new Vector3(0.32f, 0.05f, 0.22f), Cloth("quran", new Color(0.12f, 0.25f, 0.14f)), new Vector3(-20, 0, 0), false);
            // Duvarda hat levhaları (koyu zemin üstü altın yazıyı andıran şeritler)
            foreach (var x in new[] { -4.2f, 3.6f })
            {
                var lev = Group("HatLevhası", t, new Vector3(x, 2.6f, D / 2 - 0.05f)).transform;
                Box("Zemin", lev, Vector3.zero, new Vector3(0.9f, 0.6f, 0.03f), M.Get("u_hat_zemin", new Color(0.08f, 0.12f, 0.1f), 0.4f), collider: false);
                for (int i = 0; i < 3; i++) Box("Hat", lev, new Vector3(-0.1f + i * 0.12f, -0.05f + i * 0.08f, -0.02f), new Vector3(0.5f - i * 0.1f, 0.03f, 0.01f), Brass, new Vector3(0, 0, 12 - i * 9), false);
            }
            // Kandilli halka avize: zincirle sarkan demir çember, üstünde yağ kandilleri
            var av = Group("Avize", t, new Vector3(0, H - 1.4f, 0.2f)).transform;
            foreach (var i in new[] { 0, 1, 2 }) Cyl("Zincir", av, new Vector3(Mathf.Cos(i * 2.094f) * 0.6f, 0.7f, Mathf.Sin(i * 2.094f) * 0.6f), new Vector3(0.012f, 0.7f, 0.012f), Iron, collider: false);
            var glow = M.Emissive("u_kandil", new Color(1f, 0.7f, 0.35f), 3f);
            for (int i = 0; i < 16; i++)
            {
                float a2 = i / 16f * Mathf.PI * 2f;
                Cyl("Çember", av, new Vector3(Mathf.Cos(a2) * 1.2f, 0, Mathf.Sin(a2) * 1.2f), new Vector3(0.05f, 0.25f, 0.05f), Iron, new Vector3(90, -a2 * Mathf.Rad2Deg, 0), false);
                if (i % 2 == 0)
                {
                    Cyl("Kandil", av, new Vector3(Mathf.Cos(a2) * 1.2f, 0.06f, Mathf.Sin(a2) * 1.2f), new Vector3(0.09f, 0.05f, 0.09f), M.Get("u_kandilglass", new Color(0.55f, 0.65f, 0.5f), 0.9f), collider: false);
                    Sphere("Alev", av, new Vector3(Mathf.Cos(a2) * 1.2f, 0.11f, Mathf.Sin(a2) * 1.2f), new Vector3(0.025f, 0.05f, 0.025f), glow);
                }
            }
            var al = PointLight("AvizeIşığı", av, new Vector3(0, 0.1f, 0), new Color(1f, 0.7f, 0.4f), 6f, 9f, true);
            al.gameObject.AddComponent<LightFlicker>().Init(al, 0.1f);
            // Renkli camlı kemerli pencereler (arka duvarın iki yanı)
            foreach (var x in new[] { -3.9f, 3.2f })
            {
                var w = Group("KemerliPencere", t, new Vector3(x, 0, D / 2 - 0.06f)).transform;
                var cs = new[] { new Color(0.15f, 0.3f, 0.6f), new Color(0.6f, 0.15f, 0.12f), new Color(0.2f, 0.5f, 0.25f), new Color(0.75f, 0.6f, 0.2f) };
                for (int r = 0; r < 4; r++) for (int c = 0; c < 2; c++)
                        Box("Cam", w, new Vector3(-0.17f + c * 0.34f, 2.0f + r * 0.32f, 0), new Vector3(0.32f, 0.3f, 0.02f), M.Emissive("u_stained" + ((r + c) % 4), cs[(r + c) % 4], 1.4f), collider: false);
                for (int i = 0; i < 5; i++) Box("Kemer", w, new Vector3(0, 3.35f + i * 0.06f, 0), new Vector3(0.7f - i * 0.13f, 0.08f, 0.03f), M.Emissive("u_stained3", cs[3], 1.4f), collider: false);
                Box("Çerçeve", w, new Vector3(0, 2.55f, 0.02f), new Vector3(0.8f, 1.9f, 0.02f), Iron, collider: false);
                var wl = new GameObject("PencereIşığı").AddComponent<Light>(); wl.transform.SetParent(w, false);
                wl.transform.localPosition = new Vector3(0, 2.6f, -0.2f); wl.transform.localRotation = Quaternion.Euler(150, 0, 0);
                wl.type = LightType.Spot; wl.spotAngle = 60f; wl.range = 7f; wl.intensity = 2.5f; wl.color = new Color(0.8f, 0.75f, 1f);
            }
        }

        static void Bekci(Transform t)
        {
            Bed(t, new Vector3(-4.2f, 0, 2.6f), 0f, new Color(0.3f, 0.28f, 0.22f));
            D_.Table(t, new Vector3(3.6f, 0, 2.4f), new Vector2(1.2f, 0.8f));
            D_.Chair(t, new Vector3(3.6f, 0, 1.7f), 0f);
            Lantern(t, new Vector3(3.9f, 0.81f, 2.5f));
            Box("Defter", t, new Vector3(3.4f, 0.82f, 2.35f), new Vector3(0.28f, 0.04f, 0.2f), Cloth("ledger", new Color(0.25f, 0.13f, 0.08f)), collider: false);
            // Arka duvara dayalı kürek, kazma; köşede tabut tahtaları
            Leaning(t, new Vector3(-1.9f, 0, D / 2 - 0.25f), "Kürek", -12f);
            Leaning(t, new Vector3(-1.4f, 0, D / 2 - 0.25f), "Kazma", -10f);
            for (int i = 0; i < 4; i++) Box("TabutTahtası", t, new Vector3(4.6f, 0.9f, -0.4f + i * 0.05f), new Vector3(0.04f, 1.8f, 0.35f), Raw, new Vector3(0, 0, -8), false);
            D_.Sack(t, new Vector3(1.6f, 0, 3.2f));
            Rope(t, new Vector3(-3.9f, 0, 0.6f));
        }

        static void Konak(Transform t)
        {
            // Sedir: arka ve yan duvar boyunca minderli divan, alçak pirinç sini sehpa, avize, portreler
            var cushion = Cloth("sedir", new Color(0.45f, 0.12f, 0.1f));
            Box("SedirArka", t, new Vector3(0, 0.22f, D / 2 - 0.45f), new Vector3(W - 1.2f, 0.44f, 0.8f), Dark);
            Box("MinderArka", t, new Vector3(0, 0.5f, D / 2 - 0.45f), new Vector3(W - 1.3f, 0.12f, 0.75f), cushion, collider: false);
            for (int i = 0; i < 7; i++) Box("Yastık", t, new Vector3(-3.6f + i * 1.2f, 0.85f, D / 2 - 0.12f), new Vector3(0.9f, 0.55f, 0.18f), cushion, new Vector3(-12, 0, 0), false);
            Box("SedirSol", t, new Vector3(-W / 2 + 0.45f, 0.22f, 1.4f), new Vector3(0.8f, 0.44f, 2.2f), Dark);
            Box("MinderSol", t, new Vector3(-W / 2 + 0.45f, 0.5f, 1.4f), new Vector3(0.75f, 0.12f, 2.1f), cushion, collider: false);
            var sini = Group("Sini", t, new Vector3(-0.8f, 0, 1.2f)).transform;
            Cyl("Kürsü", sini, new Vector3(0, 0.2f, 0), new Vector3(0.35f, 0.2f, 0.35f), Dark);
            Cyl("Tepsi", sini, new Vector3(0, 0.42f, 0), new Vector3(0.85f, 0.015f, 0.85f), Brass);
            for (int i = 0; i < 3; i++) Cyl("Fincan", sini, new Vector3(-0.2f + i * 0.2f, 0.46f, 0.1f), new Vector3(0.06f, 0.03f, 0.06f), M.Get("porcelain", new Color(0.85f, 0.82f, 0.75f), 0.6f), collider: false);
            D_.Kilim(t, new Vector3(-0.8f, 0.004f, 1.2f), new Vector2(3.4f, 2.2f), 7);
            foreach (var x in new[] { -3.2f, 3.2f })
            {
                var f = Group("Portre", t, new Vector3(x, 2.6f, D / 2 - 0.05f)).transform;
                Box("Çerçeve", f, Vector3.zero, new Vector3(0.8f, 1.0f, 0.05f), M.Get("u_gilt", new Color(0.55f, 0.42f, 0.18f), 0.6f, 0.7f), collider: false);
                Box("Tuval", f, new Vector3(0, 0, -0.03f), new Vector3(0.66f, 0.86f, 0.01f), M.Get("u_portre" + (x > 0 ? 1 : 0), x > 0 ? new Color(0.16f, 0.12f, 0.09f) : new Color(0.12f, 0.1f, 0.12f), 0.3f), collider: false);
            }
            D_.HangingLantern(t, new Vector3(-0.8f, H, 1.2f), 8f, true);
            D_.Bookcase(t, new Vector3(W / 2 - 0.08f, 0, 2.3f), -90f, 1.6f, 5, 2.2f);
        }

        static void Mektep(Transform t)
        {
            // Kara tahta, hoca kürsüsü, sıra sıra öğrenci sıraları
            Box("KaraTahta", t, new Vector3(-1.2f, 1.9f, D / 2 - 0.06f), new Vector3(2.8f, 1.3f, 0.04f), M.Get("u_kara", new Color(0.06f, 0.09f, 0.07f), 0.15f), collider: false);
            Box("TahtaÇerçeve", t, new Vector3(-1.2f, 1.9f, D / 2 - 0.04f), new Vector3(2.95f, 1.45f, 0.03f), Dark, collider: false);
            for (int i = 0; i < 4; i++) Box("Tebeşir", t, new Vector3(-2.2f + i * 0.5f, 2.1f - (i % 2) * 0.2f, D / 2 - 0.085f), new Vector3(0.35f, 0.015f, 0.005f), Paper, new Vector3(0, 0, (i * 23) % 15 - 7), false);
            D_.Table(t, new Vector3(2.2f, 0, 2.2f), new Vector2(1.3f, 0.7f), 0f, 0.82f);
            D_.Chair(t, new Vector3(2.2f, 0, 2.9f), 180f);
            Box("Kitaplar", t, new Vector3(2.5f, 0.88f, 2.2f), new Vector3(0.3f, 0.12f, 0.22f), Cloth("books", new Color(0.3f, 0.16f, 0.1f)), collider: false);
            for (int r = 0; r < 2; r++)
                for (int c = 0; c < 3; c++)
                {
                    var p = new Vector3(-3.4f + c * 2.0f, 0, 0.6f - r * 1.6f);
                    if (Vector3.Distance(p, new Vector3(-2.3f, 0, -0.9f)) < 0.8f) p.x += 0.9f;
                    var s = Group("Sıra", t, p).transform;
                    Box("Tabla", s, new Vector3(0, 0.7f, 0.15f), new Vector3(1.3f, 0.04f, 0.4f), Mid, new Vector3(-8, 0, 0));
                    Box("Oturak", s, new Vector3(0, 0.42f, -0.3f), new Vector3(1.3f, 0.04f, 0.3f), Mid, collider: false);
                    foreach (var sx in new[] { -0.6f, 0.6f }) Box("Yan", s, new Vector3(sx, 0.35f, -0.05f), new Vector3(0.05f, 0.7f, 0.8f), Dark, collider: false);
                }
            Box("Harita", t, new Vector3(W / 2 - 0.05f, 2.2f, 1.6f), new Vector3(0.02f, 1.0f, 1.4f), M.Get("u_harita", new Color(0.72f, 0.66f, 0.5f), 0.1f, 0f, M.NoiseTexture), collider: false);
        }

        static Material MarbleV => M.Get("clue_marble_hamam", new Color(0.8f, 0.78f, 0.74f), 0.72f, 0f, M.NoiseTexture);
        static Material Copper => M.Get("copper", new Color(0.62f, 0.32f, 0.18f), 0.7f, 0.8f);

        static void LightShaft(Transform t, Vector3 top, float len, Color c, float width)
        {
            var mat = Effects.TransparentMaterial(new Color(c.r, c.g, c.b, 0.08f), true);
            if (mat == null) return;
            foreach (var yaw in new[] { 0f, 90f })
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                Object.DestroyImmediate(q.GetComponent<Collider>());
                q.name = "IşıkSütunu"; q.transform.SetParent(t, false);
                q.transform.localPosition = top - Vector3.up * len / 2; q.transform.localRotation = Quaternion.Euler(0, yaw, 0);
                q.transform.localScale = new Vector3(width, len, 1f);
                var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        static void Hamam(Transform t)
        {
            // Sekizgen mermer göbek taşı ve basamağı, kurnalar (bakır tas, pirinç musluk), nalınlar, asılı peştamallar;
            // kubbedeki fil gözlerinden süzülen ışık sütunları ve buhar
            var gb = Group("GöbekTaşı", t, new Vector3(0, 0, 0.4f)).transform;
            Cyl("Basamak", gb, new Vector3(0, 0.08f, 0), new Vector3(3.1f, 0.08f, 3.1f), MarbleV);
            for (int i = 0; i < 8; i++)
                Box("Yüz", gb, new Vector3(0, 0.33f, 0), new Vector3(2.5f, 0.34f, 1.04f), MarbleV, new Vector3(0, i * 22.5f, 0), i == 0);
            Box("Kenar", gb, new Vector3(0, 0.505f, 0), new Vector3(2.4f, 0.02f, 2.4f), M.Get("clue_marble_vein", new Color(0.62f, 0.6f, 0.58f), 0.75f), new Vector3(0, 22.5f, 0), false);
            for (int i = 0; i < 3; i++)
            {
                var k = Group("Kurna", t, new Vector3(-3.2f + i * 3.2f, 0, D / 2 - 0.35f)).transform;
                Box("Gövde", k, new Vector3(0, 0.45f, 0), new Vector3(0.7f, 0.5f, 0.45f), MarbleV);
                Cyl("Hazne", k, new Vector3(0, 0.71f, -0.02f), new Vector3(0.5f, 0.02f, 0.34f), M.Get("u_water", new Color(0.05f, 0.07f, 0.07f), 0.95f), collider: false);
                Box("Ayna", k, new Vector3(0, 1.3f, 0.2f), new Vector3(0.9f, 1.1f, 0.05f), MarbleV, collider: false);
                Box("Musluk", k, new Vector3(0, 0.95f, 0.14f), new Vector3(0.06f, 0.06f, 0.15f), Brass, collider: false);
                Cyl("Tas", k, new Vector3(0.22f, 0.73f, -0.08f), new Vector3(0.2f, 0.035f, 0.2f), Copper, collider: false);
                foreach (var s2 in new[] { -0.08f, 0.08f }) Box("Nalın", k, new Vector3(s2, 0.05f, -0.55f), new Vector3(0.1f, 0.1f, 0.26f), Raw, collider: false);
            }
            for (int i = 0; i < 3; i++) Box("Peştamal", t, new Vector3(-W / 2 + 0.06f, 1.6f, 1.0f + i * 0.7f), new Vector3(0.03f, 0.8f, 0.5f), Cloth("pestamal" + i, i % 2 == 0 ? new Color(0.55f, 0.18f, 0.16f) : new Color(0.2f, 0.3f, 0.45f)), collider: false);
            var eye = M.Emissive("u_filgozu", new Color(0.95f, 0.95f, 0.9f), 2.5f);
            foreach (var p in new[] { new Vector3(-1.2f, H, -0.4f), new Vector3(1.2f, H, -0.4f), new Vector3(0, H, 1.4f), new Vector3(-1.2f, H, 2.2f), new Vector3(1.2f, H, 2.2f) })
            {
                Cyl("FilGözü", t, p - Vector3.up * 0.005f, new Vector3(0.28f, 0.01f, 0.28f), eye, collider: false);
                LightShaft(t, p, H - 0.1f, new Color(1f, 0.97f, 0.9f), 0.35f);
            }
            var sl = new GameObject("FilGözüIşığı").AddComponent<Light>();
            sl.transform.SetParent(t, false); sl.transform.localPosition = new Vector3(0, H - 0.1f, 0.6f); sl.transform.localRotation = Quaternion.Euler(90, 0, 0);
            sl.type = LightType.Spot; sl.spotAngle = 80f; sl.range = 7f; sl.intensity = 5f; sl.color = new Color(1f, 0.96f, 0.88f); sl.shadows = LightShadows.Soft;
            var steam = new GameObject("Buhar"); steam.transform.SetParent(t, false); steam.transform.localPosition = new Vector3(0, 1.2f, 0.4f);
            var ps = steam.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = true; main.startLifetime = 7f; main.startSpeed = 0.15f; main.startSize = new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
            main.startColor = new Color(1f, 1f, 1f, 0.12f); main.maxParticles = 60; main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var em = ps.emission; em.rateOverTime = 6f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(6f, 0.5f, 5f);
            var pr = steam.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = Effects.TransparentMaterial(new Color(1f, 1f, 1f, 0.25f), true);
            ps.Play();
            PointLight("Buhar", t, new Vector3(0, 2.5f, 0.4f), new Color(1f, 0.92f, 0.82f), 1.0f, 7f);
        }

        static void Jandarma(Transform t)
        {
            D_.Table(t, new Vector3(-1.5f, 0, 2.0f), new Vector2(1.6f, 0.8f));
            D_.Chair(t, new Vector3(-1.5f, 0, 2.7f), 180f);
            Lantern(t, new Vector3(-0.9f, 0.81f, 2.1f));
            for (int i = 0; i < 3; i++) Box("Evrak", t, new Vector3(-2.0f + i * 0.25f, 0.81f + i * 0.004f, 1.9f), new Vector3(0.22f, 0.004f, 0.3f), Paper, new Vector3(0, i * 9, 0), false);
            // Silah askısı
            for (int i = 0; i < 4; i++) Leaning(t, new Vector3(W / 2 - 0.25f, 0, 0.8f + i * 0.35f), "Tüfek", 8f);
            // Nezarethane parmaklığı (sağ arka köşe)
            for (int i = 0; i < 9; i++) Cyl("Parmaklık", t, new Vector3(1.6f + i * 0.3f, 1.3f, 2.2f), new Vector3(0.03f, 1.3f, 0.03f), Iron);
            Box("ParmaklıkÜst", t, new Vector3(2.8f, 2.6f, 2.2f), new Vector3(2.6f, 0.06f, 0.06f), Iron, collider: false);
            Box("Sedir", t, new Vector3(3.6f, 0.25f, 3.4f), new Vector3(1.6f, 0.5f, 0.6f), Raw);
        }

        static void Fener(Transform t)
        {
            // Fener bekçisi odası: büyük mercek fanusu, yağ bidonları, sarmal merdiven
            var f = Group("Fanus", t, new Vector3(-2.8f, 0, 2.4f)).transform;
            Cyl("Kaide", f, new Vector3(0, 0.4f, 0), new Vector3(0.7f, 0.4f, 0.7f), Iron);
            Cyl("Mercek", f, new Vector3(0, 1.2f, 0), new Vector3(0.6f, 0.4f, 0.6f), M.Get("u_lens", new Color(0.7f, 0.75f, 0.6f), 0.95f), collider: false);
            PointLight("FenerAlevi", f, new Vector3(0, 1.2f, 0), new Color(1f, 0.8f, 0.5f), 2.2f, 6f);
            for (int i = 0; i < 3; i++) PropFactory.Barrel(t, new Vector3(3.6f + (i % 2) * 0.6f, 0, 2.6f + i * 0.4f));
            for (int s = 0; s < 10; s++) Box("Basamak", t, new Vector3(0.9f + Mathf.Cos(s * 0.6f) * 0.38f, 0.2f + s * 0.25f, 3.0f + Mathf.Sin(s * 0.6f) * 0.38f), new Vector3(0.6f, 0.05f, 0.25f), Iron, new Vector3(0, -s * 34, 0), false);
            Cyl("MerdivenDireği", t, new Vector3(0.9f, 1.35f, 3.0f), new Vector3(0.1f, 1.35f, 0.1f), Iron, null, false);
            D_.Table(t, new Vector3(-3.8f, 0, 0.4f), new Vector2(0.8f, 1.2f));
            Lantern(t, new Vector3(-3.8f, 0.81f, 0.6f));
        }

        static void Degirmen(Transform t)
        {
            var m = Group("DeğirmenTaşı", t, new Vector3(-1.6f, 0, 1.8f)).transform;
            Box("Kasnak", m, new Vector3(0, 0.45f, 0), new Vector3(1.8f, 0.9f, 1.8f), Raw);
            Cyl("AltTaş", m, new Vector3(0, 0.95f, 0), new Vector3(1.4f, 0.12f, 1.4f), Stone);
            Cyl("ÜstTaş", m, new Vector3(0, 1.15f, 0), new Vector3(1.35f, 0.12f, 1.35f), Stone);
            Box("Ambar", m, new Vector3(0, 1.75f, 0), new Vector3(0.7f, 0.7f, 0.7f), Raw, new Vector3(0, 45, 0), false);
            Cyl("Mil", t, new Vector3(-1.6f, 3.0f, 1.8f), new Vector3(0.12f, 1.2f, 0.12f), Dark, collider: false);
            for (int i = 0; i < 8; i++) D_.Sack(t, new Vector3(2.6f + (i % 3) * 0.55f, (i / 3) * 0.55f, 2.6f + (i % 2) * 0.3f));
            Box("Un", t, new Vector3(-1.6f, 0.01f, 0.7f), new Vector3(1.6f, 0.01f, 0.6f), M.Get("u_flour", new Color(0.85f, 0.83f, 0.78f), 0.05f), collider: false);
        }

        static void Kayik(Transform t, string k)
        {
            // Kayıkhane / balıkçı barakası / iskele ambarı: ters kayık, ağlar, kürekler, sandıklar
            var b = Group("Kayık", t, new Vector3(-1.8f, 0, 2.2f), 10f).transform;
            Box("Omurga", b, new Vector3(0, 0.25f, 0), new Vector3(0.9f, 0.5f, 3.2f), Raw);
            foreach (var s in new[] { -1, 1 }) Box("Borda", b, new Vector3(s * 0.5f, 0.45f, 0), new Vector3(0.12f, 0.5f, 3.0f), Mid, new Vector3(0, 0, s * 18), false);
            Box("Pruva", b, new Vector3(0, 0.45f, 1.65f), new Vector3(0.3f, 0.7f, 0.3f), Mid, new Vector3(0, 45, 0), false);
            Leaning(t, new Vector3(1.0f, 0, D / 2 - 0.2f), "Kürekçi", -10f);
            Leaning(t, new Vector3(1.35f, 0, D / 2 - 0.2f), "Kürekçi", -14f);
            var net = Cloth("net", new Color(0.32f, 0.3f, 0.24f));
            Box("Ağ", t, new Vector3(3.4f, 2.4f, D / 2 - 0.06f), new Vector3(2.4f, 1.6f, 0.02f), net, collider: false);
            for (int i = 0; i < 4; i++) Cyl("Mantar", t, new Vector3(2.4f + i * 0.6f, 1.6f, D / 2 - 0.08f), new Vector3(0.08f, 0.04f, 0.08f), M.Get("u_cork", new Color(0.6f, 0.45f, 0.25f), 0.1f), new Vector3(90, 0, 0), false);
            Rope(t, new Vector3(-4.0f, 0, 0.5f));
            PropFactory.Crate(t, new Vector3(3.8f, 0, 1.6f), 0.7f);
            PropFactory.Barrel(t, new Vector3(4.4f, 0, 2.6f));
            if (k == "balikci_barakasi") for (int i = 0; i < 5; i++) ProcMesh.Place("Balık", t, new Vector3(-0.5f + i * 0.3f, 2.75f, D / 2 - 0.1f), new Vector3(0, 90 + i * 9f, 0), Vector3.one * (0.34f + (i % 3) * 0.05f), ProcMesh.Fish(i % 2), M.Get("u_fish", new Color(0.5f, 0.52f, 0.5f), 0.7f, 0.3f));
            Lantern(t, new Vector3(3.8f, 0.72f, 1.6f));
        }

        static void Han(Transform t)
        {
            foreach (var p in new[] { new Vector3(-3.3f, 0, 0.6f), new Vector3(3.4f, 0, 0.8f) })
            {
                D_.Table(t, p, new Vector2(1.4f, 0.8f));
                D_.Chair(t, p + new Vector3(0, 0, 0.7f), 180f); D_.Chair(t, p + new Vector3(0, 0, -0.7f), 0f);
                Cyl("Testi", t, p + new Vector3(0.3f, 0.92f, 0), new Vector3(0.12f, 0.14f, 0.12f), M.Get("u_clay", new Color(0.55f, 0.3f, 0.18f), 0.2f), collider: false);
            }
            D_.Fireplace(t, false, 2.4f);
            for (int i = 0; i < 4; i++) PropFactory.Barrel(t, new Vector3(2.2f + i * 0.7f, 0, D / 2 - 0.5f));
            Box("AnahtarPanosu", t, new Vector3(0, 2.4f, D / 2 - 0.05f), new Vector3(1.0f, 0.6f, 0.04f), Dark, collider: false);
            for (int i = 0; i < 6; i++) Cyl("Anahtar", t, new Vector3(-0.38f + i * 0.15f, 2.3f, D / 2 - 0.09f), new Vector3(0.02f, 0.06f, 0.02f), Brass, collider: false);
        }

        static void Kamp(Transform t)
        {
            // Kafile kampı: ranzalar, eyerler, sandıklar, harita serili masa
            foreach (var x in new[] { -4.3f, 4.3f })
            {
                var r = Group("Ranza", t, new Vector3(x, 0, 2.4f)).transform;
                foreach (var y in new[] { 0.35f, 1.5f })
                {
                    Box("Kat", r, new Vector3(0, y, 0), new Vector3(0.9f, 0.12f, 2.0f), Raw);
                    Box("Battaniye", r, new Vector3(0, y + 0.1f, -0.1f), new Vector3(0.86f, 0.08f, 1.6f), Cloth("blanket" + (x > 0 ? 1 : 0), x > 0 ? new Color(0.35f, 0.15f, 0.12f) : new Color(0.25f, 0.27f, 0.22f)), collider: false);
                }
                foreach (var sz in new[] { -0.95f, 0.95f }) Box("Direk", r, new Vector3(0.42f, 1.0f, sz), new Vector3(0.08f, 2.0f, 0.08f), Dark, collider: false);
            }
            D_.Table(t, new Vector3(-0.6f, 0, 1.4f), new Vector2(1.6f, 1.0f));
            Box("Harita", t, new Vector3(-0.6f, 0.81f, 1.4f), new Vector3(1.0f, 0.004f, 0.7f), M.Get("u_harita", new Color(0.72f, 0.66f, 0.5f), 0.1f, 0f, M.NoiseTexture), collider: false);
            Lantern(t, new Vector3(-0.1f, 0.81f, 1.6f));
            for (int i = 0; i < 2; i++)
            {
                var e = Group("Eyer", t, new Vector3(1.6f + i * 0.9f, 0, 3.4f)).transform;
                Box("Sehpa", e, new Vector3(0, 0.4f, 0), new Vector3(0.1f, 0.8f, 0.7f), Dark, collider: false);
                ProcMesh.Place("Eyer", e, new Vector3(0, 0.92f, 0), new Vector3(0, 90, 0), Vector3.one, ProcMesh.Saddle(), M.Get("u_leather", new Color(0.3f, 0.16f, 0.08f), 0.35f));
            }
            PropFactory.Crate(t, new Vector3(-3.0f, 0, 3.4f), 0.7f);
            PropFactory.Crate(t, new Vector3(-3.0f, 0.7f, 3.4f), 0.55f);
            Rope(t, new Vector3(3.9f, 0, 0.3f));
        }

        static void Hizar(Transform t)
        {
            // Hızar / kesim alanı barakası: tomruk, testere tezgâhı, talaş
            Cyl("Tomruk", t, new Vector3(-1.4f, 0.4f, 2.4f), new Vector3(0.7f, 1.8f, 0.7f), M.Bark(new Color(0.3f, 0.22f, 0.15f)), new Vector3(0, 0, 90));
            var b = Group("TestereTezgâhı", t, new Vector3(2.4f, 0, 2.5f)).transform;
            Box("Tabla", b, new Vector3(0, 0.85f, 0), new Vector3(2.4f, 0.1f, 0.7f), Raw);
            foreach (var x in new[] { -1f, 1f }) Box("Ayak", b, new Vector3(x, 0.4f, 0), new Vector3(0.12f, 0.8f, 0.6f), Dark, collider: false);
            Box("Testere", b, new Vector3(0, 1.3f, 0), new Vector3(2.0f, 0.18f, 0.01f), M.Get("detail_steel", new Color(0.55f, 0.56f, 0.58f), 0.75f, 0.9f), collider: false);
            for (int i = 0; i < 6; i++) Box("Talaş", t, new Vector3(1.2f + i * 0.4f, 0.005f, 1.8f + (i % 3) * 0.2f), new Vector3(0.6f, 0.01f, 0.4f), M.Get("u_sawdust", new Color(0.62f, 0.5f, 0.32f), 0.05f, 0f, M.NoiseTexture), new Vector3(0, i * 37, 0), false);
            for (int i = 0; i < 5; i++) Box("Kalas", t, new Vector3(-4.4f, 0.1f + i * 0.1f, 2.0f), new Vector3(0.3f, 0.08f, 2.4f), Raw);
            Leaning(t, new Vector3(-2.9f, 0, D / 2 - 0.2f), "Kazma", -10f);
        }

        static void Komur(Transform t)
        {
            // Kömür ocağı: kömür yığınları, çuvallar, el arabası, kürek; is kaplı loş oda
            for (int i = 0; i < 3; i++)
            {
                var p = new Vector3(-3.3f + i * 1.6f, 0, 2.6f);
                ProcMesh.Place("KömürYığını", t, p, new Vector3(0, i * 37f, 0), new Vector3(1.4f, 1.1f, 1.2f), ProcMesh.Lathe("yigin", new[] { new Vector2(0f, -0.05f), new Vector2(0.5f, -0.05f), new Vector2(0.46f, 0.12f), new Vector2(0.34f, 0.32f), new Vector2(0.18f, 0.45f), new Vector2(0f, 0.5f) }, 14), Coal);
                for (int j = 0; j < 8; j++) Box("Parça", t, p + new Vector3(((j * 37) % 10 - 5) * 0.1f, 0.42f + (j % 3) * 0.05f, ((j * 53) % 10 - 5) * 0.08f), new Vector3(0.14f, 0.09f, 0.11f), Coal, new Vector3(j * 41f, j * 67f, j * 23f), false);
            }
            for (int i = 0; i < 5; i++) D_.Sack(t, new Vector3(3.4f + (i % 2) * 0.55f, 0, 2.0f + (i / 2) * 0.6f), 0.9f);
            var cart = Group("ElArabası", t, new Vector3(1.4f, 0, 1.0f), 25f).transform;
            Box("Kasa", cart, new Vector3(0, 0.45f, 0), new Vector3(0.6f, 0.3f, 0.9f), Iron);
            Cyl("Teker", cart, new Vector3(0, 0.18f, 0.5f), new Vector3(0.36f, 0.04f, 0.36f), Iron, new Vector3(0, 0, 90), false);
            ProcMesh.Place("Yük", cart, new Vector3(0, 0.55f, 0), Vector3.zero, new Vector3(0.9f, 0.45f, 1.3f), ProcMesh.Lathe("yigin", new[] { new Vector2(0f, -0.05f), new Vector2(0.5f, -0.05f), new Vector2(0.46f, 0.12f), new Vector2(0.34f, 0.32f), new Vector2(0.18f, 0.45f), new Vector2(0f, 0.5f) }, 14), Coal);
            Leaning(t, new Vector3(-0.4f, 0, D / 2 - 0.2f), "Kürek", -12f);
            Box("İs", t, new Vector3(0, H - 0.5f, D / 2 - 0.03f), new Vector3(W, 1.0f, 0.01f), M.Get("soot", new Color(0.03f, 0.025f, 0.02f)), collider: false);
        }

        static void Avci(Transform t)
        {
            D_.Fireplace(t, true, 2.0f);
            Pelt(t, new Vector3(-1.6f, 2.4f, D / 2 - 0.05f), 0f, new Color(0.35f, 0.25f, 0.16f));
            Pelt(t, new Vector3(1.6f, 2.4f, D / 2 - 0.05f), 0f, new Color(0.45f, 0.4f, 0.35f));
            // Geyik boynuzu
            var a = Group("Boynuz", t, new Vector3(0, 3.1f, D / 2 - 0.08f)).transform;
            Box("Kalkan", a, Vector3.zero, new Vector3(0.3f, 0.4f, 0.04f), Dark, collider: false);
            foreach (var s in new[] { -1, 1 })
                for (int i = 0; i < 3; i++) Cyl("Çatal", a, new Vector3(s * (0.15f + i * 0.12f), 0.15f + i * 0.08f, -0.05f), new Vector3(0.025f, 0.18f, 0.025f), M.Get("u_antler", new Color(0.62f, 0.55f, 0.42f), 0.3f), new Vector3(0, 0, -s * (40 + i * 15)), false);
            for (int i = 0; i < 2; i++) Leaning(t, new Vector3(-4.6f, 0, 0.6f + i * 0.4f), "Tüfek", 8f);
            D_.Table(t, new Vector3(-3.4f, 0, 2.6f), new Vector2(1.2f, 0.8f));
            D_.Chair(t, new Vector3(-3.4f, 0, 1.9f), 0f);
            Lantern(t, new Vector3(-3.1f, 0.81f, 2.7f));
            for (int i = 0; i < 3; i++) Cyl("Kapan", t, new Vector3(-3.8f + i * 0.4f, 0.83f, 2.4f), new Vector3(0.18f, 0.01f, 0.18f), Iron, collider: false);
            Bed(t, new Vector3(-1.4f, 0, 3.0f), 90f, new Color(0.35f, 0.2f, 0.12f));
        }

        static void Sifaci(Transform t)
        {
            D_.HerbBunches(t, 3.2f, -4f, 4f, new Color(0.3f, 0.36f, 0.18f), "herb_dry");
            D_.HerbBunches(t, 2.0f, -4f, -1f, new Color(0.45f, 0.3f, 0.2f), "herb_red");
            D_.Table(t, new Vector3(-1.2f, 0, 2.0f), new Vector2(1.8f, 0.8f));
            for (int i = 0; i < 6; i++)
                Cyl("Kavanoz", t, new Vector3(-1.9f + i * 0.28f, 0.92f, 2.1f), new Vector3(0.12f, 0.1f, 0.12f), M.Get("jar_herb" + i, Color.HSVToRGB(0.1f + i * 0.09f, 0.45f, 0.4f), 0.85f), collider: false);
            var h = Group("Havan", t, new Vector3(-0.5f, 0.81f, 1.8f)).transform;
            Cyl("Gövde", h, new Vector3(0, 0.07f, 0), new Vector3(0.18f, 0.07f, 0.18f), Stone, collider: false);
            Cyl("Tokmak", h, new Vector3(0.03f, 0.16f, 0), new Vector3(0.03f, 0.1f, 0.03f), Raw, new Vector3(0, 0, 20), false);
            D_.Fireplace(t, true, 2.0f);
            Cyl("Kazan", t, new Vector3(3.9f, 0.35f, 2.0f), new Vector3(0.5f, 0.3f, 0.5f), Iron);
            Bed(t, new Vector3(-4.2f, 0, 2.7f), 0f, new Color(0.4f, 0.28f, 0.2f));
            Lantern(t, new Vector3(-1.6f, 0.81f, 1.8f));
        }

        static void Ahir(Transform t)
        {
            // Ahır: bölmeler, saman, yemlik, koşum takımı
            for (int i = 0; i < 3; i++)
            {
                float x = -3.2f + i * 3.2f;
                Box("Bölme", t, new Vector3(x + 1.5f, 0.7f, 2.4f), new Vector3(0.08f, 1.4f, 3.0f), Raw);
                Box("Yemlik", t, new Vector3(x, 0.6f, D / 2 - 0.3f), new Vector3(1.6f, 0.4f, 0.4f), Dark);
                D_.HayBale(t, new Vector3(x, 0, 1.6f), (i * 40) % 90);
            }
            for (int i = 0; i < 8; i++) Box("Saman", t, new Vector3(-3.5f + i * 1.0f, 0.005f, 0.6f + (i % 3) * 0.6f), new Vector3(1.1f, 0.01f, 0.8f), M.Get("hay", new Color(0.36f, 0.3f, 0.16f), 0.05f, 0f, M.NoiseTexture), new Vector3(0, i * 29, 0), false);
            var y = Group("Koşum", t, new Vector3(W / 2 - 0.05f, 2.0f, 1.0f), -90f).transform;
            ProcMesh.Place("Hamut", y, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.Torus(0.24f, 0.06f, 1.35f), M.Get("u_leather", new Color(0.3f, 0.16f, 0.08f), 0.35f));
            Lantern(t, new Vector3(0, 1.4f, D / 2 - 0.3f), 0.9f);
        }
    }
}
