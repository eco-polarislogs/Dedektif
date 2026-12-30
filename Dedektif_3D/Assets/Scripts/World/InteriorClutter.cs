using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Odanın boş kalan yerlerini yaşanmışlıkla doldurur: köşede sandık/varil/çuval, süpürge ve kova, sepet, tabure, odun,
    /// duvarda tablo/ayna/takvim/ilan panosu/askı/küçük raf. Önce yer gerçekten boş mu diye bakar (çarpıştırıcı sorgusu),
    /// kapı yolu, NPC'nin durduğu yer, pencere ve saklama yerleri (gizli delil) hiç kapatılmaz. Kasabaya ve binaya göre eşya seçer.
    /// </summary>
    public static class InteriorClutter
    {
        const float W = InteriorGenerator.W, D = InteriorGenerator.D, H = InteriorGenerator.H;

        static Material Dark => M.Wood(new Color(0.2f, 0.13f, 0.08f));
        static Material Mid => M.Wood(new Color(0.34f, 0.22f, 0.13f));
        static Material Raw => M.Wood(new Color(0.42f, 0.32f, 0.2f));
        static Material Iron => M.Get("castiron", new Color(0.06f, 0.07f, 0.06f), 0.45f, 0.75f);
        static Material Brass => M.Get("brass", new Color(0.75f, 0.6f, 0.25f), 0.8f, 0.9f);
        static Material Paper => M.Get("paper", new Color(0.9f, 0.86f, 0.74f), 0.05f);
        static Material Wicker => M.Get("u_wicker", new Color(0.5f, 0.38f, 0.22f), 0.1f, 0f, ProceduralTextures.Weave);
        static Material Burlap => M.Get("burlap", new Color(0.55f, 0.45f, 0.3f), 0.05f, 0f, M.NoiseTexture);

        static readonly Vector2[] Keep =
        {
            new Vector2(0f, 2.8f),       // NPC
            new Vector2(-2.3f, -0.9f), new Vector2(2.4f, -0.2f),   // zemindeki saklama yerleri
            new Vector2(-3.1f, -3.8f), new Vector2(3.1f, -3.8f),   // ön duvardaki saklama yerleri
            new Vector2(-4.7f, -1.9f), new Vector2(4.7f, -1.9f),   // yan duvarlardaki saklama yerleri (tablo arkası vb.)
        };

        static bool Reserved(Vector2 p, float r)
        {
            if (Mathf.Abs(p.x) < 1.3f && p.y < -1.2f) return true;          // kapı yolu ve giriş
            foreach (var k in Keep) if ((k - p).sqrMagnitude < (r + 0.75f) * (r + 0.75f)) return true;
            return false;
        }

        static bool Free(Transform room, Vector3 local, Vector3 half, float yaw)
        {
            Physics.SyncTransforms();
            var c = room.TransformPoint(local + Vector3.up * (half.y + 0.03f));
            var hits = Physics.OverlapBox(c, half, room.rotation * Quaternion.Euler(0, yaw, 0), ~0, QueryTriggerInteraction.Collide);
            foreach (var h in hits)
            {
                if (!h.transform.IsChildOf(room)) continue;
                string n = h.name;
                if (n == "Floor" || n == "Ceiling" || n.StartsWith("Wall") || n.StartsWith("Trim")) continue;
                return false;
            }
            return true;
        }

        public static void Dress(Transform room, BuildingDef d)
        {
            string town = GameData.Current != null ? GameData.Current.Id : "";
            string key = RuralBuildings.Base(d.Key) ?? d.Key ?? "";
            var g = Group("Yaşanmışlık", room, Vector3.zero).transform;
            var rnd = new System.Random(((d.Key ?? "") + town).GetHashCode());

            // ------------------------------------------------ zemin: duvar diplerinde aday noktalar
            var spots = new List<(Vector3 p, float yaw)>();
            foreach (var z in new[] { -3.2f, -2.4f, -0.6f, 0.4f, 1.3f, 2.3f, 3.3f })
            {
                spots.Add((new Vector3(-W / 2 + 0.5f, 0, z), 90f));
                spots.Add((new Vector3(W / 2 - 0.5f, 0, z), -90f));
            }
            foreach (var x in new[] { -4.2f, -3.2f, -1.9f, 1.9f, 3.2f, 4.2f }) spots.Add((new Vector3(x, 0, D / 2 - 0.5f), 180f));
            foreach (var x in new[] { -4.3f, -2.2f, 2.2f, 4.3f }) spots.Add((new Vector3(x, 0, -D / 2 + 0.5f), 0f));
            Shuffle(spots, rnd);
            int placed = 0, max = 5 + rnd.Next(3);
            foreach (var (p, yaw) in spots)
            {
                if (placed >= max) break;
                if (Reserved(new Vector2(p.x, p.z), 0.4f)) continue;
                if (!Free(room, p, new Vector3(0.4f, 0.5f, 0.4f), yaw)) continue;
                FloorItem(g, p, yaw, PickFloor(town, key, rnd), rnd);
                placed++;
            }

            // ------------------------------------------------ orta boşluk: odanın iki yanında oturma / çalışma köşesi
            foreach (var (p, yaw) in new[] { (new Vector3(-3.4f, 0, 0.7f), 90f), (new Vector3(3.4f, 0, -1.1f), -90f), (new Vector3(-3.3f, 0, -2.6f), 90f) })
            {
                if (Reserved(new Vector2(p.x, p.z), 0.6f)) continue;
                if (!Free(room, p, new Vector3(0.75f, 0.5f, 0.75f), yaw)) continue;
                CenterPiece(g, p, yaw, key, town, rnd);
            }

            // ------------------------------------------------ duvar: yan ve ön duvarda göz hizası
            var wall = new List<(Vector3 p, float yaw)>();
            foreach (var z in new[] { -3.1f, -0.1f, 1.0f, 2.2f, 3.2f })
            {
                if (z > -1.2f && z < 1.0f) { wall.Add((new Vector3(W / 2 - 0.04f, 1.75f, z), -90f)); continue; }   // sol duvarda pencere var
                wall.Add((new Vector3(-W / 2 + 0.04f, 1.75f, z), 90f));
                wall.Add((new Vector3(W / 2 - 0.04f, 1.75f, z), -90f));
            }
            foreach (var x in new[] { -1.9f, 1.9f }) wall.Add((new Vector3(x, 1.75f, -D / 2 + 0.04f), 0f));
            Shuffle(wall, rnd);
            int wplaced = 0, wmax = 3 + rnd.Next(3);
            foreach (var (p, yaw) in wall)
            {
                if (wplaced >= wmax) break;
                if (Reserved(new Vector2(p.x, p.z), 0.3f)) continue;
                var inward = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
                if (!Free(room, p - Vector3.up * 0.45f + inward * 0.12f, new Vector3(0.45f, 0.45f, 0.1f), yaw)) continue;
                WallItem(g, p, yaw, PickWall(town, key, rnd), rnd);
                wplaced++;
            }
        }

        static void Shuffle<T>(List<T> l, System.Random r) { for (int i = l.Count - 1; i > 0; i--) { int j = r.Next(i + 1); (l[i], l[j]) = (l[j], l[i]); } }

        // ------------------------------------------------ seçim
        static string PickFloor(string town, string key, System.Random r)
        {
            var pool = new List<string> { "sandık", "varil", "çuval", "süpürge", "sepet", "tabure", "testi" };
            switch (key)
            {
                case "demirci": case "komur": pool.AddRange(new[] { "odun", "demirler", "kova" }); break;
                case "oduncu": case "hizar": case "kesim": pool.AddRange(new[] { "odun", "odun", "kalas" }); break;
                case "bakkal": case "manav": case "tutuncu": case "firin": pool.AddRange(new[] { "çuval", "çuval", "sepet", "sandık" }); break;
                case "kahvehane": case "han": pool.AddRange(new[] { "tabure", "tabure", "varil" }); break;
                case "muhtar": case "muhtarlik": case "telgrafhane": case "sahaf": pool.AddRange(new[] { "evrak", "evrak", "sandalye" }); break;
            }
            if (key.StartsWith("kasabali_evi")) pool.AddRange(new[] { "sandalye", "sepet", "odun", "beşik" });
            if (town == "golge_sehir") pool.AddRange(new[] { "şemsiyelik", "kova" });
            if (town == "sisoren") pool.AddRange(new[] { "yünsepeti", "odun" });
            if (town == "yikikkoy") pool.AddRange(new[] { "kova", "moloz", "kalas" });
            if (town == "karaorman") pool.AddRange(new[] { "odun", "odun", "kapan" });
            return pool[r.Next(pool.Count)];
        }

        static string PickWall(string town, string key, System.Random r)
        {
            var pool = new List<string> { "tablo", "tablo", "ayna", "takvim", "askı", "rafçık" };
            if (key == "muhtar" || key == "muhtarlik" || key == "telgrafhane" || key == "jandarma_karakolu") pool.AddRange(new[] { "pano", "pano", "takvim" });
            if (key.StartsWith("kasabali_evi")) pool.AddRange(new[] { "tablo", "ayna", "rafçık" });
            if (town == "karaorman") pool.AddRange(new[] { "askı", "post" });
            if (town == "yikikkoy") pool.AddRange(new[] { "çerçevekırık" });
            return pool[r.Next(pool.Count)];
        }

        // ------------------------------------------------ zemin eşyaları
        static void FloorItem(Transform g, Vector3 p, float yaw, string what, System.Random r)
        {
            float R() => (float)r.NextDouble();
            var t = Group("Eşya_" + what, g, p, yaw + (R() - 0.5f) * 30f).transform;
            switch (what)
            {
                case "sandık":
                    Box("Gövde", t, new Vector3(0, 0.25f, 0), new Vector3(0.8f, 0.5f, 0.5f), Dark);
                    Box("Kapak", t, new Vector3(0, 0.52f, 0), new Vector3(0.82f, 0.05f, 0.52f), Mid, collider: false);
                    foreach (var x in new[] { -0.3f, 0.3f }) Box("Kuşak", t, new Vector3(x, 0.27f, 0), new Vector3(0.05f, 0.52f, 0.52f), Iron, collider: false);
                    if (R() > 0.5f) Box("Örtü", t, new Vector3(0.1f, 0.555f, 0), new Vector3(0.5f, 0.01f, 0.4f), M.Get("u_cloth_drape", new Color(0.35f, 0.25f, 0.2f), 0.05f, 0f, ProceduralTextures.Weave), new Vector3(0, 12, 0), false);
                    break;
                case "varil": PropFactory.Barrel(t, Vector3.zero); break;
                case "çuval":
                    for (int i = 0; i < 3; i++)
                    {
                        var sk = ProcMesh.Place("Çuval", t, new Vector3((i - 1) * 0.34f, i == 1 ? 0.42f : 0f, (i % 2) * 0.1f), new Vector3(i == 1 ? 70 : 0, i * 50f, i == 1 ? 8 : 0), Vector3.one * 0.85f, ProcMesh.Sack(i), Burlap);
                        if (i != 1) { var c = sk.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.33f, 0); c.size = new Vector3(0.5f, 0.66f, 0.42f); }
                    }
                    break;
                case "süpürge":
                    var b = Group("Süpürge", t, new Vector3(-0.15f, 0, 0.15f)).transform; b.localRotation = Quaternion.Euler(-10, 0, 8);
                    Cyl("Sap", b, new Vector3(0, 0.75f, 0), new Vector3(0.03f, 0.6f, 0.03f), Raw, collider: false);
                    Cyl("Çalı", b, new Vector3(0, 0.15f, 0), new Vector3(0.18f, 0.16f, 0.12f), M.Get("u_broom", new Color(0.55f, 0.45f, 0.25f), 0.05f, 0f, M.NoiseTexture), collider: false);
                    Bucket(t, new Vector3(0.2f, 0, 0));
                    break;
                case "kova": Bucket(t, Vector3.zero); break;
                case "sepet":
                    Cyl("Sepet", t, new Vector3(0, 0.18f, 0), new Vector3(0.45f, 0.18f, 0.45f), Wicker);
                    var fill = R() > 0.5f ? M.Get("u_potato", new Color(0.45f, 0.35f, 0.2f), 0.2f) : M.Get("u_onion", new Color(0.6f, 0.45f, 0.25f), 0.4f);
                    for (int i = 0; i < 7; i++) Sphere("İçi", t, new Vector3(Mathf.Cos(i) * 0.1f, 0.35f, Mathf.Sin(i) * 0.1f), Vector3.one * 0.1f, fill);
                    break;
                case "yünsepeti":
                    Cyl("Sepet", t, new Vector3(0, 0.16f, 0), new Vector3(0.42f, 0.16f, 0.42f), Wicker);
                    for (int i = 0; i < 4; i++) Sphere("Yumak", t, new Vector3(Mathf.Cos(i * 1.6f) * 0.09f, 0.32f, Mathf.Sin(i * 1.6f) * 0.09f), Vector3.one * 0.13f, M.Get("u_yarn" + i, Color.HSVToRGB(0.02f + i * 0.2f, 0.5f, 0.4f), 0.05f, 0f, ProceduralTextures.Weave));
                    break;
                case "tabure":
                    Cyl("Oturak", t, new Vector3(0, 0.45f, 0), new Vector3(0.36f, 0.03f, 0.36f), Mid);
                    for (int i = 0; i < 3; i++) { float a = i * 2.094f; Cyl("Ayak", t, new Vector3(Mathf.Cos(a) * 0.12f, 0.22f, Mathf.Sin(a) * 0.12f), new Vector3(0.03f, 0.22f, 0.03f), Dark, new Vector3(Mathf.Sin(a) * 6, 0, -Mathf.Cos(a) * 6), false); }
                    break;
                case "sandalye": InteriorDressing.Chair(t, Vector3.zero, 0f); break;
                case "testi":
                    var clay = M.Get("u_clay", new Color(0.55f, 0.3f, 0.18f), 0.2f);
                    Sphere("Gövde", t, new Vector3(0, 0.25f, 0), new Vector3(0.36f, 0.42f, 0.36f), clay, true);
                    Cyl("Boyun", t, new Vector3(0, 0.5f, 0), new Vector3(0.12f, 0.08f, 0.12f), clay, collider: false);
                    Sphere("Küçük", t, new Vector3(0.28f, 0.14f, 0.05f), new Vector3(0.2f, 0.26f, 0.2f), clay);
                    break;
                case "odun":
                    for (int row = 0; row < 3; row++) for (int i = 0; i < 4 - row; i++)
                            Cyl("Odun", t, new Vector3(-0.27f + i * 0.18f + row * 0.09f, 0.08f + row * 0.15f, 0), new Vector3(0.15f, 0.3f, 0.15f), M.Bark(new Color(0.32f, 0.23f, 0.15f)), new Vector3(90, 0, 0), row == 0 && i == 0);
                    break;
                case "kalas":
                    for (int i = 0; i < 4; i++) Box("Kalas", t, new Vector3(-0.1f + i * 0.07f, 0.9f, 0.05f), new Vector3(0.05f, 1.8f, 0.2f), Raw, new Vector3(-8, 0, 0), i == 0);
                    break;
                case "demirler":
                    PropFactory.Barrel(t, Vector3.zero);
                    for (int i = 0; i < 5; i++) Cyl("Çubuk", t, new Vector3(-0.05f + i * 0.03f, 0.9f, 0), new Vector3(0.025f, 0.45f, 0.025f), Iron, new Vector3((i - 2) * 4, 0, (i - 2) * 3), false);
                    break;
                case "evrak":
                    for (int i = 0; i < 6; i++) Box("Deste", t, new Vector3(0, 0.05f + i * 0.08f, 0), new Vector3(0.45f - (i % 2) * 0.05f, 0.08f, 0.32f), i % 2 == 0 ? Paper : M.Get("u_folder", new Color(0.35f, 0.28f, 0.2f), 0.1f), new Vector3(0, (i * 7) % 15 - 7, 0), i == 0);
                    Box("İp", t, new Vector3(0, 0.3f, 0), new Vector3(0.02f, 0.5f, 0.33f), M.Get("u_twine", new Color(0.55f, 0.45f, 0.3f), 0.05f), collider: false);
                    break;
                case "şemsiyelik":
                    Cyl("Kap", t, new Vector3(0, 0.3f, 0), new Vector3(0.24f, 0.3f, 0.24f), M.Get("u_ceramic", new Color(0.2f, 0.25f, 0.3f), 0.7f));
                    for (int i = 0; i < 2; i++) Cyl("Şemsiye", t, new Vector3(-0.04f + i * 0.08f, 0.6f, 0), new Vector3(0.05f, 0.42f, 0.05f), M.Get("umbrella", new Color(0.05f, 0.05f, 0.06f), 0.85f), new Vector3(0, 0, (i - 0.5f) * 10), false);
                    break;
                case "moloz":
                    for (int i = 0; i < 6; i++) Box("Moloz", t, new Vector3((R() - 0.5f) * 0.6f, 0.06f, (R() - 0.5f) * 0.4f), new Vector3(0.12f + R() * 0.15f, 0.1f, 0.12f + R() * 0.12f), M.Get("stonewall_house", new Color(0.4f, 0.37f, 0.33f), 0.2f), new Vector3(R() * 30, R() * 90, R() * 30), i == 0);
                    Box("Kiriş", t, new Vector3(0, 0.12f, 0), new Vector3(0.14f, 0.14f, 1.0f), Dark, new Vector3(6, 30, 0), false);
                    break;
                case "kapan":
                    Cyl("Kapan", t, new Vector3(0, 0.02f, 0), new Vector3(0.4f, 0.02f, 0.4f), Iron);
                    for (int i = 0; i < 10; i++) { float a = i * 0.628f; Box("Diş", t, new Vector3(Mathf.Cos(a) * 0.19f, 0.06f, Mathf.Sin(a) * 0.19f), new Vector3(0.02f, 0.07f, 0.02f), Iron, null, false); }
                    Box("Zincir", t, new Vector3(0.3f, 0.01f, 0), new Vector3(0.25f, 0.015f, 0.02f), Iron, null, false);
                    break;
                case "beşik":
                    Box("Beşik", t, new Vector3(0, 0.35f, 0), new Vector3(0.5f, 0.3f, 0.85f), Mid);
                    foreach (var z in new[] { -0.4f, 0.4f }) Cyl("Ayak", t, new Vector3(0, 0.15f, z), new Vector3(0.55f, 0.04f, 0.55f), Dark, new Vector3(90, 90, 0), false);
                    Box("Yorgan", t, new Vector3(0, 0.51f, 0.05f), new Vector3(0.44f, 0.04f, 0.6f), M.Get("u_cloth_quilt", new Color(0.55f, 0.35f, 0.3f), 0.05f, 0f, ProceduralTextures.Weave), collider: false);
                    break;
            }
        }

        /// <summary>Oda ortasının yanlarında yaşayan bir köşe: dükkânda müşteri sırası ve varil-masa, evde berjer ve sehpa,
        /// ofiste yazı masası, atölyede alet tezgâhı, kahvede tavla masası.</summary>
        static void CenterPiece(Transform g, Vector3 p, float yaw, string key, string town, System.Random r)
        {
            float R() => (float)r.NextDouble();
            var t = Group("Köşe", g, p, yaw).transform;
            bool home = key.StartsWith("kasabali_evi") || key == "aga_konagi" || key == "mezarlik_bekcisi" || key == "sifaci";
            bool office = key == "muhtar" || key == "muhtarlik" || key == "telgrafhane" || key == "sahaf" || key == "hekim" || key == "jandarma_karakolu" || key == "mektep";
            bool work = key == "demirci" || key == "oduncu" || key == "hurdaci" || key == "tupcu" || key == "ayakkabici" || key == "hizar" || key == "kesim" || key == "komur" || key == "kayikhane";
            bool cafe = key == "kahvehane" || key == "han";
            var cloth = M.Get("u_cloth_table", new Color(0.55f, 0.5f, 0.42f), 0.05f, 0f, ProceduralTextures.Weave);
            if (home)
            {
                var arm = Group("Berjer", t, Vector3.zero).transform;
                var fab = M.Get("u_armchair_" + town, town == "sisoren" ? new Color(0.25f, 0.32f, 0.25f) : new Color(0.38f, 0.18f, 0.14f), 0.15f, 0f, ProceduralTextures.Weave);
                Box("Oturak", arm, new Vector3(0, 0.38f, 0), new Vector3(0.75f, 0.22f, 0.7f), fab);
                Box("Arkalık", arm, new Vector3(0, 0.8f, -0.3f), new Vector3(0.75f, 0.7f, 0.14f), fab, collider: false);
                foreach (var s in new[] { -1, 1 }) Box("Kolçak", arm, new Vector3(s * 0.36f, 0.58f, 0), new Vector3(0.1f, 0.2f, 0.66f), fab, collider: false);
                foreach (var s in new[] { -1, 1 }) foreach (var z in new[] { -0.28f, 0.28f }) Cyl("Ayak", arm, new Vector3(s * 0.32f, 0.12f, z), new Vector3(0.05f, 0.12f, 0.05f), Dark, collider: false);
                InteriorDressing.Table(t, new Vector3(0.75f, 0, 0.1f), new Vector2(0.5f, 0.5f), 0f, 0.62f);
                Box("Örtü", t, new Vector3(0.75f, 0.65f, 0.1f), new Vector3(0.56f, 0.01f, 0.56f), cloth, collider: false);
                InteriorDressing.OilLamp(t, new Vector3(0.75f, 0.66f, 0.1f), 0.9f);
                Box("Kitap", t, new Vector3(0.6f, 0.67f, -0.05f), new Vector3(0.15f, 0.04f, 0.2f), M.Get("u_cloth_books", new Color(0.3f, 0.16f, 0.1f), 0.1f), new Vector3(0, 20, 0), false);
                Box("Kilimcik", t, new Vector3(0.3f, 0.005f, 0.4f), new Vector3(1.4f, 0.008f, 0.9f), M.Get("kilimw_small", new Color(0.3f, 0.1f, 0.08f), 0.04f, 0f, ProceduralTextures.Weave), collider: false);
            }
            else if (office)
            {
                InteriorDressing.Table(t, Vector3.zero, new Vector2(1.2f, 0.7f), 0f, 0.78f);
                InteriorDressing.Chair(t, new Vector3(0, 0, -0.6f), 0f);
                for (int i = 0; i < 3; i++) Box("Evrak", t, new Vector3(-0.3f + i * 0.2f, 0.81f + i * 0.004f, 0.05f), new Vector3(0.21f, 0.004f, 0.29f), Paper, new Vector3(0, (i - 1) * 12, 0), false);
                Cyl("Hokka", t, new Vector3(0.35f, 0.83f, 0.15f), new Vector3(0.06f, 0.04f, 0.06f), M.Get("u_inkwell", new Color(0.05f, 0.05f, 0.08f), 0.9f), collider: false);
                Box("Kalem", t, new Vector3(0.3f, 0.81f, 0.05f), new Vector3(0.01f, 0.01f, 0.16f), Dark, new Vector3(0, 30, 0), false);
                InteriorDressing.OilLamp(t, new Vector3(-0.45f, 0.81f, 0.2f), 1f);
            }
            else if (work)
            {
                var bench = Group("Tezgâh", t, Vector3.zero).transform;
                Box("Tabla", bench, new Vector3(0, 0.85f, 0), new Vector3(1.4f, 0.08f, 0.6f), Raw);
                foreach (var x in new[] { -0.6f, 0.6f }) foreach (var z in new[] { -0.24f, 0.24f }) Box("Ayak", bench, new Vector3(x, 0.42f, z), new Vector3(0.08f, 0.84f, 0.08f), Dark, collider: false);
                Box("AltRaf", bench, new Vector3(0, 0.2f, 0), new Vector3(1.3f, 0.04f, 0.5f), Raw, collider: false);
                Box("Mengene", bench, new Vector3(0.6f, 0.95f, -0.25f), new Vector3(0.14f, 0.12f, 0.14f), Iron, collider: false);
                for (int i = 0; i < 4; i++) Box("Alet", bench, new Vector3(-0.4f + i * 0.2f, 0.9f, 0.05f), new Vector3(0.04f, 0.02f, 0.3f), i % 2 == 0 ? Iron : Raw, new Vector3(0, (i - 1.5f) * 15, 0), false);
                for (int i = 0; i < 5; i++) Box("Talaş", bench, new Vector3((R() - 0.5f) * 1.2f, 0.004f, (R() - 0.5f) * 0.8f), new Vector3(0.3f, 0.006f, 0.2f), M.Get("u_sawdust", new Color(0.62f, 0.5f, 0.32f), 0.05f, 0f, M.NoiseTexture), new Vector3(0, R() * 90, 0), false);
                InteriorDressing.OilLamp(t, new Vector3(-0.55f, 0.89f, 0.15f), 1f);
            }
            else if (cafe)
            {
                InteriorDressing.Table(t, Vector3.zero, new Vector2(0.8f, 0.8f), 0f, 0.7f);
                for (int i = 0; i < 4; i++) FloorItem(t, Quaternion.Euler(0, i * 90, 0) * new Vector3(0, 0, 0.65f), i * 90f, "tabure", r);
                Box("Tavla", t, new Vector3(0, 0.73f, 0), new Vector3(0.45f, 0.04f, 0.3f), M.Wood(new Color(0.5f, 0.32f, 0.16f)), collider: false);
                for (int i = 0; i < 2; i++) Cyl("Bardak", t, new Vector3(0.28f, 0.76f, -0.2f + i * 0.4f), new Vector3(0.05f, 0.05f, 0.05f), M.Get("tea", new Color(0.55f, 0.14f, 0.05f), 0.9f), collider: false);
            }
            else
            {
                // Dükkân: müşteri sırası ve varilin üstünde tartı / mal
                var b = Group("Sıra", t, new Vector3(0, 0, -0.2f)).transform;
                Box("Oturak", b, new Vector3(0, 0.45f, 0), new Vector3(1.4f, 0.06f, 0.35f), Mid);
                foreach (var x in new[] { -0.6f, 0.6f }) Box("Ayak", b, new Vector3(x, 0.22f, 0), new Vector3(0.06f, 0.44f, 0.3f), Dark, collider: false);
                Box("Arkalık", b, new Vector3(0, 0.8f, -0.16f), new Vector3(1.4f, 0.3f, 0.04f), Mid, collider: false);
                PropFactory.Barrel(t, new Vector3(0.1f, 0, 0.6f));
                var top = new Vector3(0.1f, 0.98f, 0.6f);
                if (R() > 0.5f) for (int i = 0; i < 5; i++) Sphere("Mal", t, top + new Vector3((i % 3 - 1) * 0.1f, 0.05f, (i / 3) * 0.1f), Vector3.one * 0.1f, M.Get("u_produce" + (i % 2), i % 2 == 0 ? new Color(0.55f, 0.12f, 0.08f) : new Color(0.6f, 0.45f, 0.15f), 0.4f));
                else { Box("Tartı", t, top + new Vector3(0, 0.02f, 0), new Vector3(0.3f, 0.04f, 0.2f), Brass, null, false); Cyl("Kefe", t, top + new Vector3(0.08f, 0.06f, 0), new Vector3(0.16f, 0.01f, 0.16f), Brass, null, false); }
            }
        }

        static void Bucket(Transform t, Vector3 p)
        {
            var b = Group("Kova", t, p).transform;
            Cyl("Gövde", b, new Vector3(0, 0.17f, 0), new Vector3(0.3f, 0.17f, 0.3f), M.Wood(new Color(0.4f, 0.3f, 0.2f)));
            foreach (var y in new[] { 0.07f, 0.28f }) Cyl("Çember", b, new Vector3(0, y, 0), new Vector3(0.31f, 0.012f, 0.31f), Iron, collider: false);
            Box("Kulp", b, new Vector3(0, 0.4f, 0), new Vector3(0.3f, 0.015f, 0.015f), Iron, collider: false);
        }

        // ------------------------------------------------ duvar eşyaları (yerel +Z odaya bakar)
        static void WallItem(Transform g, Vector3 p, float yaw, string what, System.Random r)
        {
            float R() => (float)r.NextDouble();
            var t = Group("Duvar_" + what, g, p, yaw).transform;
            switch (what)
            {
                case "tablo":
                case "çerçevekırık":
                {
                    float w = 0.5f + R() * 0.3f, h = 0.4f + R() * 0.3f;
                    var frame = R() > 0.5f ? M.Get("u_gilt", new Color(0.55f, 0.42f, 0.18f), 0.6f, 0.7f) : Dark;
                    Box("Çerçeve", t, new Vector3(0, 0, 0.03f), new Vector3(w, h, 0.04f), frame, what == "çerçevekırık" ? new Vector3(0, 0, 9) : (Vector3?)null, false);
                    // Tuval: koyu yağlı boya manzara / portre (üst gökyüzü, alt toprak bandı, ortada figür lekesi)
                    var sky = Color.HSVToRGB(0.08f + R() * 0.5f, 0.25f, 0.28f + R() * 0.15f);
                    Box("Gök", t, new Vector3(0, h * 0.12f, 0.052f), new Vector3(w * 0.84f, h * 0.6f, 0.004f), M.Get("u_canvas_" + ColorUtility.ToHtmlStringRGB(sky), sky, 0.3f, 0f, M.NoiseTexture), what == "çerçevekırık" ? new Vector3(0, 0, 9) : (Vector3?)null, false);
                    Box("Toprak", t, new Vector3(0, -h * 0.28f, 0.052f), new Vector3(w * 0.84f, h * 0.24f, 0.004f), M.Get("u_canvas_ground", new Color(0.18f, 0.15f, 0.1f), 0.3f, 0f, M.NoiseTexture), what == "çerçevekırık" ? new Vector3(0, 0, 9) : (Vector3?)null, false);
                    Sphere("Figür", t, new Vector3((R() - 0.5f) * w * 0.4f, -h * 0.05f, 0.056f), new Vector3(w * 0.14f, h * 0.36f, 0.004f), M.Get("u_canvas_fig", new Color(0.12f, 0.1f, 0.08f), 0.3f));
                    if (what == "çerçevekırık") Box("CamÇatlağı", t, new Vector3(0.05f, 0.02f, 0.06f), new Vector3(0.004f, h * 0.7f, 0.002f), M.Get("crack", Color.white, 0.9f), new Vector3(0, 0, 30), false);
                    break;
                }
                case "ayna":
                    Box("Çerçeve", t, new Vector3(0, 0, 0.03f), new Vector3(0.45f, 0.65f, 0.04f), Dark, null, false);
                    Box("Ayna", t, new Vector3(0, 0, 0.052f), new Vector3(0.38f, 0.58f, 0.004f), M.Get("clue_mirror", new Color(0.55f, 0.58f, 0.6f), 0.97f, 1f), null, false);
                    Box("Lekeler", t, new Vector3(0.1f, -0.2f, 0.055f), new Vector3(0.12f, 0.1f, 0.002f), M.Get("u_mirrorrot", new Color(0.3f, 0.28f, 0.22f), 0.4f), null, false);
                    break;
                case "takvim":
                    Box("Arka", t, new Vector3(0, 0, 0.02f), new Vector3(0.3f, 0.42f, 0.01f), M.Get("u_card", new Color(0.55f, 0.15f, 0.12f), 0.2f), null, false);
                    Box("Resim", t, new Vector3(0, 0.1f, 0.027f), new Vector3(0.24f, 0.14f, 0.002f), M.Get("clue_engraving", new Color(0.22f, 0.18f, 0.14f), 0.1f, 0f, M.NoiseTexture), null, false);
                    for (int i = 0; i < 4; i++) Box("Yaprak", t, new Vector3(0, -0.1f, 0.028f + i * 0.002f), new Vector3(0.24f, 0.18f, 0.002f), Paper, new Vector3(0, 0, i * 1.5f), false);
                    for (int i = 0; i < 5; i++) Box("Gün", t, new Vector3(-0.08f + i * 0.04f, -0.08f, 0.0372f), new Vector3(0.02f, 0.012f, 0.001f), M.Get("clue_ink", new Color(0.08f, 0.07f, 0.09f), 0.2f), null, false);
                    break;
                case "pano":
                    Box("Mantar", t, new Vector3(0, 0, 0.025f), new Vector3(0.8f, 0.55f, 0.03f), M.Get("cork", new Color(0.62f, 0.46f, 0.3f), 0.1f, 0f, M.NoiseTexture), null, false);
                    Box("Çerçeve", t, new Vector3(0, 0, 0.02f), new Vector3(0.86f, 0.61f, 0.025f), Dark, null, false);
                    for (int i = 0; i < 5; i++)
                    {
                        var pp = new Vector3(-0.28f + (i % 3) * 0.26f, 0.1f - (i / 3) * 0.24f, 0.043f);
                        Box("İlan", t, pp, new Vector3(0.18f, 0.2f, 0.002f), Paper, new Vector3(0, 0, (R() - 0.5f) * 10), false);
                        Sphere("Raptiye", t, pp + new Vector3(0, 0.08f, 0.004f), Vector3.one * 0.015f, M.Get("u_pin", new Color(0.6f, 0.1f, 0.08f), 0.5f));
                    }
                    break;
                case "askı":
                    Box("Tahta", t, new Vector3(0, 0, 0.02f), new Vector3(0.8f, 0.1f, 0.03f), Dark, null, false);
                    for (int i = 0; i < 4; i++) Cyl("Çivi", t, new Vector3(-0.3f + i * 0.2f, 0, 0.07f), new Vector3(0.02f, 0.05f, 0.02f), Brass, new Vector3(80, 0, 0), false);
                    // Çivide palto, yanında iki gözlü heybe, en uçta çiviye asılı şapka
                    ProcMesh.Place("Palto", t, new Vector3(-0.3f, 0f, 0.11f), new Vector3(0, 180, 0), Vector3.one * 0.95f, ProcMesh.Coat(0.95f, 3), M.Get("u_coat", new Color(0.16f, 0.15f, 0.15f), 0.1f, 0f, ProceduralTextures.Weave));
                    var leather = M.Get("u_leather", new Color(0.3f, 0.16f, 0.08f), 0.35f);
                    Box("HeybeKayışı", t, new Vector3(0.1f, -0.06f, 0.08f), new Vector3(0.05f, 0.14f, 0.012f), leather, null, false);
                    foreach (var sx in new[] { -0.09f, 0.09f })
                        ProcMesh.Place("HeybeGözü", t, new Vector3(0.1f + sx, -0.46f, 0.1f), new Vector3(0, 0, 180), new Vector3(0.6f, 0.42f, 0.32f), ProcMesh.Sack(3), leather);
                    var hatM = M.Get("u_hat", new Color(0.1f, 0.09f, 0.08f), 0.2f);
                    ProcMesh.Place("ŞapkaKenar", t, new Vector3(0.3f, -0.08f, 0.15f), new Vector3(-80, 0, 0), Vector3.one, ProcMesh.Brim(0.1f, 0.16f, 0.015f), hatM);
                    ProcMesh.Place("ŞapkaTepe", t, new Vector3(0.3f, -0.08f, 0.15f), new Vector3(-80, 0, 0), Vector3.one, ProcMesh.BowlerCrown(), hatM);
                    break;
                case "rafçık":
                    Box("Raf", t, new Vector3(0, -0.2f, 0.12f), new Vector3(0.7f, 0.03f, 0.22f), Mid, null, false);
                    foreach (var x in new[] { -0.3f, 0.3f }) Prism("Dirsek", t, new Vector3(x, -0.3f, 0.08f), new Vector3(0.03f, 0.18f, 0.15f), Dark, 90f);
                    for (int i = 0; i < 4; i++)
                    {
                        float x = -0.25f + i * 0.17f;
                        if (i % 2 == 0) Cyl("Kavanoz", t, new Vector3(x, -0.08f, 0.12f), new Vector3(0.1f, 0.09f, 0.1f), M.Get("jar_glass", new Color(0.45f, 0.5f, 0.42f), 0.9f), collider: false);
                        else Cyl("Tabak", t, new Vector3(x, -0.04f, 0.05f), new Vector3(0.18f, 0.008f, 0.18f), M.Get("porcelain", new Color(0.85f, 0.82f, 0.75f), 0.6f), new Vector3(80, 0, 0), false);
                    }
                    break;
                case "post":
                    Box("Post", t, new Vector3(0, -0.1f, 0.02f), new Vector3(0.7f, 0.9f, 0.02f), M.Get("u_cloth_pelt", new Color(0.33f, 0.24f, 0.16f), 0.08f, 0f, M.NoiseTexture), null, false);
                    break;
            }
        }
    }
}
