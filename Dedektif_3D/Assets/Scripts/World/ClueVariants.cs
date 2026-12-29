using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Delil modellerinin ada göre çeşitleri. Aynı türdeki deliller (kâğıt, kumaş, saat/yüzük, kutu, iz, kese, çizme,
    /// tahta, defter, şişe) artık birbirinin kopyası değil: "Arazi Belgesi" mühürlü katlı resmî evrak, "Notlu Afiş" büyük afiş,
    /// "Cep Saati" kadranlı köstekli saat, "Çalıntı Çelik Kasa" çelik kasa, "Çamurlu Ayak İzi" çamurda gerçek ayak izi...
    /// Sıfatlar da modele işler: yanık / yırtık / ıslak / kanlı / çamurlu / kırık.
    /// </summary>
    public static partial class ClueModels
    {
        static readonly System.Globalization.CultureInfo Tr = new System.Globalization.CultureInfo("tr-TR");
        static string L(string s) => (s ?? "").ToLower(Tr);
        static bool Has(string n, params string[] k) { foreach (var x in k) if (n.Contains(x)) return true; return false; }

        static Material Gold => M.Get("clue_gold", new Color(0.8f, 0.6f, 0.22f), 0.85f, 0.95f, M.NoiseTexture);
        static Material Ivory => M.Get("clue_ivory", new Color(0.86f, 0.82f, 0.7f), 0.5f);
        static Material Char => M.Get("clue_char", new Color(0.05f, 0.04f, 0.035f), 0.15f, 0f, M.NoiseTexture);
        static Material Purple => M.Get("clue_purplestamp", new Color(0.33f, 0.14f, 0.36f), 0.2f);
        static Material Bark => M.Bark(new Color(0.3f, 0.22f, 0.15f));

        static Color NamedColor(string n, Color fallback)
        {
            if (Has(n, "kırmızı", "kızıl", "peştamal")) return new Color(0.5f, 0.1f, 0.09f);
            if (Has(n, "siyah", "kara ", "cübbe")) return new Color(0.11f, 0.11f, 0.13f);
            if (Has(n, "yeşil")) return new Color(0.16f, 0.32f, 0.18f);
            if (Has(n, "beyaz", "kasap", "un ")) return new Color(0.78f, 0.75f, 0.68f);
            if (Has(n, "mavi", "lacivert")) return new Color(0.14f, 0.2f, 0.38f);
            if (Has(n, "sarı")) return new Color(0.66f, 0.54f, 0.2f);
            if (Has(n, "deri")) return new Color(0.3f, 0.17f, 0.09f);
            if (Has(n, "çuval", "un ")) return new Color(0.52f, 0.44f, 0.3f);
            return fallback;
        }

        static void Lines(Transform g, float x, float z, float w, float step, int n, float y, int seed, Material ink = null)
        {
            ink = ink ?? Ink;
            for (int i = 0; i < n; i++)
            {
                float lw = w * (0.65f + ((seed * 7 + i * 13) % 10) / 28f);
                Box("Satır", g, new Vector3(x - (w - lw) / 2, y, z - i * step), new Vector3(lw, 0.0004f, step * 0.16f), ink, null, false);
            }
        }

        /// <summary>Kanlı / lekeli / çamurlu / yanık sıfatları: üst yüzeye uygun iz.</summary>
        static void Marks(Transform g, string n, Vector3 top, float size, int seed)
        {
            if (Has(n, "yanık", "yanmış", "isli"))
                for (int i = 0; i < 3; i++) SplatQuad("Yanık", g, M.Splatter(new Color(0.05f, 0.035f, 0.025f), seed + i, 0.1f)).transform.localPosition = top + new Vector3((i - 1) * size * 0.4f, 0.0007f * (i + 1), size * 0.35f);
            if (Has(n, "çamur"))
                SplatQuad("Çamur", g, M.Splatter(new Color(0.16f, 0.11f, 0.06f), seed + 5, 0.4f)).transform.localPosition = top + new Vector3(size * 0.2f, 0.0012f, -size * 0.15f);
            if (Has(n, "lekeli", "lekesi") && !Has(n, "kan"))
                SplatQuad("Leke", g, M.Splatter(new Color(0.25f, 0.18f, 0.1f), seed + 7, 0.3f)).transform.localPosition = top + new Vector3(-size * 0.2f, 0.0014f, size * 0.1f);
            foreach (Transform c in g)
                if (c.name == "Yanık" || c.name == "Çamur" || c.name == "Leke") { c.localRotation = Quaternion.Euler(90, (seed * 37) % 360, 0); c.localScale = Vector3.one * size * (c.name == "Yanık" ? 0.45f : 0.6f); }
        }

        // ================================================================== KÂĞIT
        static void BuildSheetV(Transform t, string name, int seed)
        {
            string n = L(name);
            if (Has(n, "afiş")) { Poster(t, n, seed); return; }
            if (Has(n, "bilet", "koçan")) { Tickets(t, seed); return; }
            if (Has(n, "rulo", "panorama")) { Scroll(t, n, seed); return; }
            if (Has(n, "harita", "çizelge", "kroki")) { Map(t, n, seed); return; }
            if (Has(n, "resim", "çizim")) { Drawing(t, seed); return; }
            if (Has(n, "makbuz", "fiş", "koçanı")) { Receipt(t, n, seed); return; }
            if (Has(n, "karalama")) { Crumpled(t, seed); return; }
            bool official = Has(n, "tapu", "senet", "sened", "vasiyet", "belge", "evrak", "ihtar", "izin", "karar", "rapor", "dilekçe", "rehin");
            bool torn = Has(n, "yırtık", "kopuk", "parçalanmış", "yarım");
            bool wet = Has(n, "ıslak");
            var paper = wet ? M.Get("wet_paper", new Color(0.55f, 0.5f, 0.42f), 0.55f, 0f, M.NoiseTexture) : official ? M.Get("clue_deed", new Color(0.8f, 0.74f, 0.58f), 0.08f, 0f, M.NoiseTexture) : OldPaper;
            var g = Group("Kâğıt", t, new Vector3(0, 0.001f, 0), (seed * 23) % 40 - 20).transform;
            float w = official ? 0.22f : 0.18f, h = official ? 0.3f : 0.24f;
            if (official)
            {
                // Üç kat katlanıp açılmış resmî evrak: kat yerleri hafif kalkık, başlıkta tuğra benzeri amblem, mor mühür, imza
                for (int i = 0; i < 3; i++)
                    Box("Kat", g, new Vector3(0, 0.002f + (i == 1 ? 0 : 0.002f), h / 3 - i * h / 3), new Vector3(w, 0.002f, h / 3), paper, new Vector3(i == 0 ? -4 : i == 2 ? 4 : 0, 0, 0));
                Cyl("Amblem", g, new Vector3(0, 0.0058f, h / 3 + 0.02f), new Vector3(0.04f, 0.0004f, 0.03f), Gold, null, false);
                for (int i = 0; i < 3; i++) Box("Tuğra", g, new Vector3(-0.01f + i * 0.01f, 0.0062f, h / 3 + 0.02f), new Vector3(0.003f, 0.0004f, 0.03f), Ink, new Vector3(0, 20 - i * 20, 0), false);
                Lines(g, 0, h / 3 - 0.025f, w * 0.75f, 0.013f, 5, 0.0055f, seed);
                Lines(g, 0, 0.03f, w * 0.75f, 0.013f, 5, 0.0035f, seed + 3);
                Cyl("Mühür", g, new Vector3(w * 0.25f, 0.0058f, -h / 3 + 0.0f), new Vector3(0.045f, 0.0004f, 0.045f), Purple, null, false);
                Cyl("MühürİçHalka", g, new Vector3(w * 0.25f, 0.0061f, -h / 3), new Vector3(0.032f, 0.0004f, 0.032f), paper, null, false);
                Cyl("MühürGöbek", g, new Vector3(w * 0.25f, 0.0064f, -h / 3), new Vector3(0.022f, 0.0004f, 0.022f), Purple, null, false);
                Box("İmza", g, new Vector3(-w * 0.2f, 0.0058f, -h / 3 - 0.01f), new Vector3(0.06f, 0.0004f, 0.005f), Ink, new Vector3(0, 15, 0), false);
                if (Has(n, "vasiyet", "senet")) { Cyl("MumMühür", g, new Vector3(0, 0.0075f, -h / 2 + 0.02f), new Vector3(0.03f, 0.003f, 0.03f), Wax); Box("Kurdele", g, new Vector3(0, 0.0062f, -h / 2 + 0.005f), new Vector3(0.012f, 0.0006f, 0.06f), Red("ribbon", new Color(0.5f, 0.06f, 0.08f)), null, false); }
                if (Has(n, "sahte")) Box("Kazıntı", g, new Vector3(0.03f, 0.0057f, 0.04f), new Vector3(0.05f, 0.0004f, 0.012f), M.Get("clue_scrape", new Color(0.92f, 0.88f, 0.76f), 0.05f), null, false);
            }
            else
            {
                Box("Orta", g, new Vector3(0, 0.002f, 0), new Vector3(w, 0.002f, h * 0.8f), paper);
                Box("KıvrıkÜst", g, new Vector3(0, 0.005f, h * 0.45f), new Vector3(w, 0.002f, h * 0.12f), paper, new Vector3(-12, 0, 0));
                bool recipe = Has(n, "reçete");
                if (recipe)
                {
                    Box("Başlık", g, new Vector3(0, 0.0034f, h * 0.32f), new Vector3(w * 0.7f, 0.0004f, 0.012f), M.Get("clue_greenink", new Color(0.1f, 0.25f, 0.15f), 0.2f), null, false);
                    Box("Çerçeve", g, new Vector3(0, 0.0032f, 0), new Vector3(w * 0.92f, 0.0003f, h * 0.72f), M.Get("clue_greenink", new Color(0.1f, 0.25f, 0.15f), 0.2f), null, false);
                    Box("İç", g, new Vector3(0, 0.0034f, 0), new Vector3(w * 0.88f, 0.0003f, h * 0.68f), paper, null, false);
                }
                bool list = Has(n, "liste", "sayfa", "defter");
                Lines(g, 0, h * 0.25f, w * 0.78f, list ? 0.014f : 0.018f, list ? 12 : 8, 0.0036f, seed);
                if (list) Box("Kenar", g, new Vector3(-w * 0.36f, 0.0037f, 0), new Vector3(0.001f, 0.0004f, h * 0.75f), Red("colline", new Color(0.5f, 0.1f, 0.1f)), null, false);
                Box("İmza", g, new Vector3(w * 0.2f, 0.0036f, -h * 0.32f), new Vector3(0.05f, 0.0004f, 0.005f), Ink, new Vector3(0, 12, 0), false);
            }
            if (torn)
            {
                // Yırtık kenar: alt köşede koparılmış parça ayrı duruyor, kenar dişli
                for (int i = 0; i < 6; i++) Box("Diş", g, new Vector3(-w / 2 + i * w / 6 + 0.01f, 0.0032f, -h * 0.4f - (i % 2) * 0.006f), new Vector3(w / 7, 0.002f, 0.012f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), new Vector3(0, (i % 2) * 30 - 15, 0), false);
                var piece = Group("KopukParça", g, new Vector3(w * 0.3f, 0.0015f, -h * 0.62f), 25f).transform;
                Box("Parça", piece, Vector3.zero, new Vector3(w * 0.45f, 0.002f, h * 0.16f), paper);
                Lines(piece, 0, 0.02f, w * 0.35f, 0.014f, 3, 0.0014f, seed + 9);
            }
            if (wet) SplatQuad("MürekkepAkıntısı", g, M.Splatter(new Color(0.12f, 0.14f, 0.24f), seed, 0.5f)).transform.localPosition = new Vector3(-0.03f, 0.0068f, 0.02f);
            foreach (Transform c in g) if (c.name == "MürekkepAkıntısı") { c.localRotation = Quaternion.Euler(90, 0, 0); c.localScale = Vector3.one * 0.12f; }
            Marks(g, n, new Vector3(0, 0.006f, 0), w, seed);
        }

        static void Poster(Transform t, string n, int seed)
        {
            // Hayal feneri / tiyatro afişi: büyük kâğıt, kalın başlık bloğu, resim çerçevesi, kenarda el yazısı not
            var g = Group("Afiş", t, new Vector3(0, 0.001f, 0), (seed * 13) % 30 - 15).transform;
            var paper = M.Get("clue_poster", new Color(0.82f, 0.74f, 0.55f), 0.06f, 0f, M.NoiseTexture);
            Box("Kâğıt", g, new Vector3(0, 0.002f, 0), new Vector3(0.3f, 0.002f, 0.42f), paper);
            var red = Red("poster_red", new Color(0.55f, 0.1f, 0.08f));
            Box("Çerçeve", g, new Vector3(0, 0.0032f, 0), new Vector3(0.28f, 0.0003f, 0.4f), red, null, false);
            Box("İç", g, new Vector3(0, 0.0034f, 0), new Vector3(0.26f, 0.0003f, 0.38f), paper, null, false);
            Box("Başlık", g, new Vector3(0, 0.0037f, 0.15f), new Vector3(0.22f, 0.0004f, 0.045f), red, null, false);
            Box("Resim", g, new Vector3(0, 0.0037f, 0.03f), new Vector3(0.18f, 0.0004f, 0.13f), M.Get("clue_engraving", new Color(0.22f, 0.18f, 0.14f), 0.1f, 0f, M.NoiseTexture), null, false);
            Lines(g, 0, -0.07f, 0.2f, 0.018f, 4, 0.0037f, seed);
            if (Has(n, "not")) for (int i = 0; i < 3; i++) Box("ElYazısı", g, new Vector3(0.09f, 0.0039f, -0.15f + i * 0.012f), new Vector3(0.07f, 0.0004f, 0.003f), M.Get("clue_pencil", new Color(0.25f, 0.25f, 0.28f), 0.3f), new Vector3(0, 35, 0), false);
            Prism("KıvrıkKöşe", g, new Vector3(0.13f, 0.006f, -0.19f), new Vector3(0.05f, 0.003f, 0.05f), paper, 45f);
        }

        static void Tickets(Transform t, int seed)
        {
            // Bilet koçanı: deste halinde numaralı biletler, birkaçı koparılmış ve dağılmış
            var g = Group("Biletler", t, new Vector3(0, 0.001f, 0), 15f).transform;
            var tick = M.Get("clue_ticket", new Color(0.78f, 0.62f, 0.4f), 0.1f, 0f, M.NoiseTexture);
            var red = Red("ticketprint", new Color(0.5f, 0.12f, 0.1f));
            for (int i = 0; i < 8; i++) Box("Deste", g, new Vector3(0, 0.0015f + i * 0.0012f, 0), new Vector3(0.1f, 0.0012f, 0.055f), tick);
            Box("Baskı", g, new Vector3(0, 0.0115f, 0.008f), new Vector3(0.07f, 0.0003f, 0.012f), red, null, false);
            Box("Numara", g, new Vector3(0.03f, 0.0115f, -0.015f), new Vector3(0.025f, 0.0003f, 0.006f), Ink, null, false);
            for (int i = 0; i < 9; i++) Box("Delik", g, new Vector3(-0.04f, 0.0116f, -0.024f + i * 0.006f), new Vector3(0.002f, 0.0003f, 0.002f), Ink, null, false);
            for (int i = 0; i < 3; i++)
            {
                var b = Group("Kopuk", g, new Vector3(0.08f + i * 0.035f, 0, -0.03f + i * 0.045f), 30f + i * 40f).transform;
                Box("Bilet", b, new Vector3(0, 0.0012f, 0), new Vector3(0.07f, 0.0012f, 0.05f), tick);
                Box("Baskı", b, new Vector3(0, 0.0021f, 0.01f), new Vector3(0.05f, 0.0003f, 0.01f), red, null, false);
            }
        }

        static void Scroll(Transform t, string n, int seed)
        {
            // Rulo: sarılı kâğıt, ucu biraz açılmış; panorama ise boyalı şerit; "kesilmiş" ise uç kesik
            var g = Group("Rulo", t, new Vector3(0, 0.022f, 0), 20f).transform;
            var paper = M.Get("clue_poster", new Color(0.82f, 0.74f, 0.55f), 0.06f, 0f, M.NoiseTexture);
            Cyl("Sarım", g, Vector3.zero, new Vector3(0.04f, 0.13f, 0.04f), paper, new Vector3(0, 0, 90));
            Cyl("Uç1", g, new Vector3(-0.131f, 0, 0), new Vector3(0.03f, 0.002f, 0.03f), M.Get("clue_scrollend", new Color(0.6f, 0.52f, 0.36f), 0.1f), new Vector3(0, 0, 90), false);
            var open = Group("Açılan", g, new Vector3(0, -0.02f, -0.1f)).transform;
            Box("Şerit", open, Vector3.zero, new Vector3(0.24f, 0.002f, 0.16f), paper);
            if (Has(n, "panorama"))
                for (int i = 0; i < 5; i++) Box("Boya", open, new Vector3(-0.09f + i * 0.045f, 0.0013f, 0), new Vector3(0.04f, 0.0004f, 0.12f), M.Get("clue_paint" + i, Color.HSVToRGB(0.05f + i * 0.13f, 0.45f, 0.45f), 0.2f), null, false);
            else Lines(open, 0, 0.05f, 0.18f, 0.016f, 6, 0.0013f, seed);
            if (Has(n, "kesil", "kesik")) Box("Kesik", open, new Vector3(0.12f, 0.0014f, -0.04f), new Vector3(0.004f, 0.0004f, 0.1f), Ink, new Vector3(0, 8, 0), false);
        }

        static void Map(Transform t, string n, int seed)
        {
            var g = Group("Harita", t, new Vector3(0, 0.001f, 0), (seed * 11) % 30 - 15).transform;
            var paper = M.Get("clue_mappaper", new Color(0.76f, 0.68f, 0.5f), 0.06f, 0f, M.NoiseTexture);
            Box("Kâğıt", g, new Vector3(0, 0.002f, 0), new Vector3(0.3f, 0.002f, 0.24f), paper);
            var water = M.Get("clue_mapwater", new Color(0.25f, 0.33f, 0.42f), 0.2f);
            var p = new Vector3(-0.14f, 0.0034f, 0.09f);
            for (int i = 0; i < 7; i++) { float a = Mathf.Sin(i * 0.9f) * 35f; Box("Dere", g, p, new Vector3(0.045f, 0.0004f, 0.006f), water, new Vector3(0, a, 0), false); p += Quaternion.Euler(0, a, 0) * new Vector3(0.042f, 0, 0) + new Vector3(0, 0, -0.022f); }
            for (int i = 0; i < 9; i++) Box("Yol", g, new Vector3(-0.12f + i * 0.028f, 0.0035f, -0.05f + Mathf.Sin(i) * 0.02f), new Vector3(0.016f, 0.0004f, 0.003f), Ink, new Vector3(0, i * 9, 0), false);
            for (int i = 0; i < 6; i++) Prism("Ağaç", g, new Vector3(0.06f + (i % 3) * 0.02f, 0.0038f, 0.06f + (i / 3) * 0.02f), new Vector3(0.012f, 0.0006f, 0.012f), M.Get("clue_mapgreen", new Color(0.22f, 0.3f, 0.18f), 0.2f), 0f);
            var x = Red("xmark", new Color(0.55f, 0.06f, 0.05f));
            foreach (var a in new[] { 45f, -45f }) Box("Çarpı", g, new Vector3(0.08f, 0.0039f, -0.06f), new Vector3(0.03f, 0.0004f, 0.005f), x, new Vector3(0, a, 0), false);
            var rose = Group("Pusula", g, new Vector3(-0.11f, 0.0038f, -0.08f)).transform;
            for (int i = 0; i < 4; i++) Prism("Yön", rose, Vector3.zero, new Vector3(0.006f, 0.0004f, 0.03f), Ink, i * 90f);
            Box("KatYeri", g, new Vector3(0, 0.0036f, 0), new Vector3(0.002f, 0.0004f, 0.24f), M.Get("clue_fold", new Color(0.62f, 0.55f, 0.4f), 0.05f), null, false);
            Marks(g, n, new Vector3(0, 0.004f, 0), 0.24f, seed);
        }

        static void Drawing(Transform t, int seed)
        {
            // Çocuk çizimi: kurşun kalem ve boya kalemiyle ev, güneş, çöp adamlar
            var g = Group("Çizim", t, new Vector3(0, 0.001f, 0), (seed * 17) % 30 - 15).transform;
            Box("Kâğıt", g, new Vector3(0, 0.002f, 0), new Vector3(0.21f, 0.002f, 0.16f), Paper);
            var c1 = M.Get("clue_crayon_r", new Color(0.65f, 0.15f, 0.1f), 0.2f); var c2 = M.Get("clue_crayon_b", new Color(0.15f, 0.25f, 0.55f), 0.2f);
            var c3 = M.Get("clue_crayon_y", new Color(0.8f, 0.65f, 0.15f), 0.2f); var c4 = M.Get("clue_crayon_g", new Color(0.2f, 0.45f, 0.18f), 0.2f);
            foreach (var (x, z, w, d, a, m) in new[] { (-0.04f, -0.01f, 0.06f, 0.004f, 0f, c1), (-0.04f, -0.04f, 0.06f, 0.004f, 0f, c1), (-0.07f, -0.025f, 0.004f, 0.03f, 0f, c1), (-0.01f, -0.025f, 0.004f, 0.03f, 0f, c1),
                                                      (-0.055f, 0.015f, 0.04f, 0.004f, 35f, c1), (-0.025f, 0.015f, 0.04f, 0.004f, -35f, c1), (0.06f, -0.06f, 0.15f, 0.004f, 0f, c4) })
                Box("Çizgi", g, new Vector3(x, 0.0034f, z), new Vector3(w, 0.0004f, d), m, new Vector3(0, a, 0), false);
            Cyl("Güneş", g, new Vector3(0.07f, 0.0034f, 0.05f), new Vector3(0.03f, 0.0004f, 0.03f), c3, null, false);
            for (int i = 0; i < 3; i++)
            {
                float x = 0.02f + i * 0.03f;
                Cyl("Baş", g, new Vector3(x, 0.0035f, -0.005f), new Vector3(0.01f, 0.0004f, 0.01f), c2, null, false);
                Box("Gövde", g, new Vector3(x, 0.0035f, -0.025f), new Vector3(0.002f, 0.0004f, 0.025f), c2, null, false);
            }
        }

        static void Receipt(Transform t, string n, int seed)
        {
            // Makbuz / fiş: küçük, sütunlu, üstü koçandan yırtılmış; tutarın altı çizili
            var g = Group("Makbuz", t, new Vector3(0, 0.001f, 0), (seed * 19) % 40 - 20).transform;
            var paper = M.Get("clue_receipt", new Color(0.84f, 0.8f, 0.68f), 0.06f, 0f, M.NoiseTexture);
            Box("Kâğıt", g, new Vector3(0, 0.0015f, 0), new Vector3(0.1f, 0.0015f, 0.15f), paper);
            for (int i = 0; i < 8; i++) Box("YırtıkÜst", g, new Vector3(-0.044f + i * 0.0126f, 0.0016f, 0.077f), new Vector3(0.008f, 0.0015f, 0.006f), paper, new Vector3(0, 45, 0), false);
            Box("Başlık", g, new Vector3(0, 0.0026f, 0.055f), new Vector3(0.07f, 0.0003f, 0.008f), Ink, null, false);
            for (int i = 0; i < 6; i++)
            {
                Box("Kalem", g, new Vector3(-0.015f, 0.0026f, 0.035f - i * 0.013f), new Vector3(0.05f, 0.0003f, 0.002f), Ink, null, false);
                Box("Tutar", g, new Vector3(0.032f, 0.0026f, 0.035f - i * 0.013f), new Vector3(0.016f, 0.0003f, 0.002f), Ink, null, false);
            }
            Box("Sütun", g, new Vector3(0.02f, 0.0026f, 0.005f), new Vector3(0.0008f, 0.0003f, 0.085f), Red("colline", new Color(0.5f, 0.1f, 0.1f)), null, false);
            Box("AltÇizgi", g, new Vector3(0.032f, 0.0027f, -0.05f), new Vector3(0.024f, 0.0003f, 0.0015f), Ink, null, false);
            Cyl("Damga", g, new Vector3(-0.02f, 0.0027f, -0.055f), new Vector3(0.028f, 0.0003f, 0.028f), Purple, null, false);
            Marks(g, n, new Vector3(0, 0.003f, 0), 0.12f, seed);
        }

        static void Crumpled(Transform t, int seed)
        {
            // Buruşturulup atılmış karalama: top hâlinde kâğıt + yarısı açılmış bir yaprak
            var g = Group("Karalama", t, Vector3.zero).transform;
            for (int i = 0; i < 7; i++)
            {
                var r = Random.state; Random.InitState(seed * 31 + i);
                Box("Buruşuk", g, new Vector3(-0.05f + Random.value * 0.02f, 0.025f + Random.value * 0.012f, Random.value * 0.02f), new Vector3(0.04f, 0.035f, 0.035f), Paper, new Vector3(Random.value * 90, Random.value * 90, Random.value * 90), i == 0);
                Random.state = r;
            }
            var s = Group("Yaprak", g, new Vector3(0.06f, 0.002f, 0), 20f).transform;
            Box("Kâğıt", s, Vector3.zero, new Vector3(0.14f, 0.002f, 0.18f), Paper, new Vector3(0, 0, 3));
            for (int i = 0; i < 9; i++) Box("Karalama", s, new Vector3(-0.02f + (i % 3) * 0.02f, 0.0014f, 0.06f - i * 0.014f), new Vector3(0.05f + (i % 2) * 0.03f, 0.0004f, 0.003f), Ink, new Vector3(0, (i * 23) % 40 - 20, 0), false);
            Cyl("Daire", s, new Vector3(0.03f, 0.0014f, -0.05f), new Vector3(0.04f, 0.0003f, 0.03f), Ink, null, false);
            Cyl("DaireİçI", s, new Vector3(0.03f, 0.0016f, -0.05f), new Vector3(0.036f, 0.0003f, 0.026f), Paper, null, false);
        }

        // ================================================================== DEFTER
        static void BuildLedgerV(Transform t, string name, int seed)
        {
            string n = L(name);
            Color[] covers = { new Color(0.18f, 0.1f, 0.07f), new Color(0.1f, 0.14f, 0.1f), new Color(0.24f, 0.08f, 0.07f), new Color(0.1f, 0.1f, 0.16f), new Color(0.07f, 0.07f, 0.07f) };
            var cc = Has(n, "kara") ? covers[4] : covers[Mathf.Abs(seed) % covers.Length];
            var cover = M.Get("ledger_cover_" + ColorUtility.ToHtmlStringRGB(cc), cc, 0.3f, 0f, M.NoiseTexture);
            bool closed = Has(n, "roman", "kalın", "kitap") && !Has(n, "oyulmuş");
            if (closed || Has(n, "albüm") == false && (seed % 3 == 0) && !Has(n, "oyulmuş", "silinmiş", "yırtık"))
            {
                // Kapalı, kalın ciltli kitap/defter: köşeleri pirinç, sırtında kabartma bantlar, sayfa kesiti
                var g = Group("KapalıDefter", t, Vector3.zero, (seed * 13) % 40 - 20).transform;
                float th = closed ? 0.045f : 0.03f;
                Box("AltKapak", g, new Vector3(0, 0.002f, 0), new Vector3(0.2f, 0.004f, 0.27f), cover);
                Box("Sayfalar", g, new Vector3(0.004f, 0.004f + th / 2, 0), new Vector3(0.19f, th, 0.26f), M.Get("clue_pageedge", new Color(0.82f, 0.76f, 0.6f), 0.1f, 0f, M.NoiseTexture));
                Box("ÜstKapak", g, new Vector3(0, 0.006f + th, 0), new Vector3(0.2f, 0.004f, 0.27f), cover);
                Box("Sırt", g, new Vector3(-0.1f, 0.004f + th / 2, 0), new Vector3(0.012f, th + 0.008f, 0.27f), cover);
                for (int i = 0; i < 4; i++) Box("SırtBant", g, new Vector3(-0.106f, 0.004f + th / 2, -0.09f + i * 0.06f), new Vector3(0.002f, th + 0.01f, 0.01f), Gold, null, false);
                foreach (var cx in new[] { -1, 1 }) foreach (var cz in new[] { -1, 1 })
                        Prism("Köşe", g, new Vector3(cx * 0.088f, 0.0085f + th, cz * 0.123f), new Vector3(0.025f, 0.002f, 0.025f), Brass, cx * cz > 0 ? 45f : -45f);
                Box("Etiket", g, new Vector3(0.01f, 0.0085f + th, 0.04f), new Vector3(0.09f, 0.0005f, 0.05f), OldPaper, null, false);
                Lines(g, 0.01f, 0.055f, 0.07f, 0.012f, 3, 0.0091f + th, seed);
                Marks(g, n, new Vector3(0, 0.009f + th, 0), 0.2f, seed);
                return;
            }
            BuildLedger(t, seed);
            var root = t.Find("Defter");
            if (root == null) return;
            foreach (var r in root.GetComponentsInChildren<Renderer>()) if (r.name == "Kapak" || r.name == "Sırt") r.sharedMaterial = cover;
            if (Has(n, "albüm"))
                foreach (var s in new[] { -1, 1 }) for (int i = 0; i < 2; i++)
                        Box("Fotoğraf", root, new Vector3(s * 0.082f, 0.02f, 0.05f - i * 0.1f), new Vector3(0.1f, 0.0008f, 0.07f), M.Get("clue_photo", new Color(0.35f, 0.3f, 0.24f), 0.5f, 0f, M.NoiseTexture), new Vector3(0, s * 3, 0), false);
            if (Has(n, "oyulmuş"))
            {
                Box("Oyuk", root, new Vector3(0.082f, 0.0195f, 0), new Vector3(0.1f, 0.0012f, 0.15f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), null, false);
                Box("Saklanan", root, new Vector3(0.082f, 0.02f, 0), new Vector3(0.06f, 0.004f, 0.09f), Brass, null, false);
            }
            if (Has(n, "silinmiş", "asit")) SplatQuad("AsitLekesi", root, M.Splatter(new Color(0.55f, 0.48f, 0.2f), seed, 0.3f)).transform.localPosition = new Vector3(-0.08f, 0.0195f, 0.02f);
            if (Has(n, "yırtık", "kopuk")) for (int i = 0; i < 5; i++) Box("KopukSayfa", root, new Vector3(0.005f, 0.019f, -0.1f + i * 0.045f), new Vector3(0.008f, 0.004f, 0.025f), OldPaper, new Vector3(0, 0, 70), false);
            foreach (Transform c in root) if (c.name == "AsitLekesi") { c.localRotation = Quaternion.Euler(90, 0, 0); c.localScale = Vector3.one * 0.12f; }
            Marks(root, n, new Vector3(0, 0.02f, 0), 0.2f, seed);
        }

        // ================================================================== ŞİŞE
        static void BuildBottleV(Transform t, string name, int seed)
        {
            string n = L(name);
            var g = Group("Şişe", t, Vector3.zero).transform;
            if (Has(n, "zehir", "zehri", "arsenik", "fare"))
            {
                // Zehir şişesi: kobalt mavisi, altıgen kaburgalı, kırmızı bantlı etiket, cam tıpa
                var glass = M.Get("bottle_poison", new Color(0.08f, 0.12f, 0.35f), 0.92f, 0.1f);
                for (int i = 0; i < 6; i++) Box("Yüz", g, Quaternion.Euler(0, i * 60, 0) * new Vector3(0, 0.05f, 0.022f), new Vector3(0.026f, 0.1f, 0.006f), glass, new Vector3(0, i * 60, 0), i == 0);
                Cyl("Dolgu", g, new Vector3(0, 0.05f, 0), new Vector3(0.04f, 0.05f, 0.04f), glass, null, false);
                Cyl("Boyun", g, new Vector3(0, 0.11f, 0), new Vector3(0.016f, 0.012f, 0.016f), glass, null, false);
                Sphere("Tıpa", g, new Vector3(0, 0.128f, 0), new Vector3(0.022f, 0.016f, 0.022f), glass);
                Box("Etiket", g, new Vector3(0, 0.05f, -0.024f), new Vector3(0.026f, 0.05f, 0.002f), OldPaper, null, false);
                Box("ZehirBandı", g, new Vector3(0, 0.065f, -0.0252f), new Vector3(0.026f, 0.008f, 0.001f), Red("poisonband", new Color(0.6f, 0.06f, 0.05f)), null, false);
                Cyl("Kafatası", g, new Vector3(0, 0.045f, -0.0255f), new Vector3(0.012f, 0.001f, 0.012f), Ink, new Vector3(90, 0, 0), false);
                return;
            }
            if (Has(n, "kavanoz", "numune", "banotu", "tortu", "toz"))
            {
                // Numune kavanozu: geniş ağızlı cam, metal kapak, içinde toz/tortu, ip bağlı etiket
                var glass = M.Get("clue_jarglass", new Color(0.55f, 0.6f, 0.55f), 0.95f, 0.05f);
                Cyl("Cam", g, new Vector3(0, 0.045f, 0), new Vector3(0.07f, 0.045f, 0.07f), glass);
                Cyl("İçerik", g, new Vector3(0, 0.02f, 0), new Vector3(0.064f, 0.018f, 0.064f), M.Get("clue_powder" + (Has(n, "körük") ? "k" : "h"), Has(n, "körük", "kömür") ? new Color(0.08f, 0.08f, 0.08f) : new Color(0.45f, 0.4f, 0.25f), 0.1f, 0f, M.NoiseTexture), null, false);
                Cyl("Kapak", g, new Vector3(0, 0.094f, 0), new Vector3(0.074f, 0.008f, 0.074f), Has(n, "boş") ? Iron : Brass);
                Box("Etiket", g, new Vector3(0, 0.05f, -0.036f), new Vector3(0.04f, 0.025f, 0.002f), OldPaper, null, false);
                Box("EtiketYazı", g, new Vector3(0, 0.052f, -0.0372f), new Vector3(0.028f, 0.003f, 0.0005f), Ink, null, false);
                return;
            }
            bool wine = Has(n, "şarap");
            bool med = Has(n, "ilaç", "şurup", "reçete");
            bool clear = Has(n, "boş", "cam şişe");
            var col = wine ? new Color(0.06f, 0.14f, 0.07f) : med ? new Color(0.28f, 0.14f, 0.05f) : clear ? new Color(0.2f, 0.27f, 0.23f) : (seed % 2 == 0 ? new Color(0.3f, 0.16f, 0.06f) : new Color(0.14f, 0.26f, 0.16f));
            var gl = M.Get("bottle_" + ColorUtility.ToHtmlStringRGB(col), col, 0.94f, 0.1f);
            float hgt = wine ? 0.1f : med ? 0.05f : 0.065f, rad = wine ? 0.055f : med ? 0.045f : 0.06f;
            Cyl("Gövde", g, new Vector3(0, hgt, 0), new Vector3(rad, hgt, rad), gl);
            Sphere("Omuz", g, new Vector3(0, hgt * 2, 0), new Vector3(rad, rad * 0.55f, rad), gl);
            Cyl("Boyun", g, new Vector3(0, hgt * 2 + (wine ? 0.05f : 0.03f), 0), new Vector3(rad * 0.38f, wine ? 0.04f : 0.022f, rad * 0.38f), gl);
            Cyl("Ağız", g, new Vector3(0, hgt * 2 + (wine ? 0.09f : 0.052f), 0), new Vector3(rad * 0.45f, 0.004f, rad * 0.45f), gl, null, false);
            if (!clear) Cyl("Mantar", g, new Vector3(0, hgt * 2 + (wine ? 0.097f : 0.06f), 0), new Vector3(rad * 0.36f, 0.01f, rad * 0.36f), M.Get("cork", new Color(0.62f, 0.46f, 0.3f), 0.1f, 0f, M.NoiseTexture));
            if (!clear)
            {
                Cyl("Etiket", g, new Vector3(0, hgt, 0), new Vector3(rad * 1.02f, hgt * 0.45f, rad * 1.02f), med ? Paper : OldPaper, null, false);
                Box("Yazı", g, new Vector3(0, hgt * 1.08f, -rad * 0.515f), new Vector3(rad * 0.5f, 0.004f, 0.001f), Ink, null, false);
                Box("Yazı2", g, new Vector3(0, hgt * 0.9f, -rad * 0.515f), new Vector3(rad * 0.36f, 0.003f, 0.001f), Ink, null, false);
            }
            if (med) Cyl("Tortu", g, new Vector3(0, 0.008f, 0), new Vector3(rad * 0.9f, 0.006f, rad * 0.9f), M.Get("clue_residue", new Color(0.35f, 0.3f, 0.2f), 0.3f), null, false);
            if (Has(n, "tortu")) Cyl("Tortu", g, new Vector3(0, 0.008f, 0), new Vector3(rad * 0.9f, 0.006f, rad * 0.9f), M.Get("clue_residue", new Color(0.35f, 0.3f, 0.2f), 0.3f), null, false);
        }

        // ================================================================== KUMAŞ
        static void BuildClothV(Transform t, string name, int seed)
        {
            string n = L(name);
            if (Has(n, "eldiven")) { Glove(t, n, seed); return; }
            if (Has(n, "önlü")) { Apron(t, n, seed); return; }
            if (Has(n, "kasket")) { Cap(t, n, seed); return; }
            if (Has(n, "çuval")) { SackBag(t, n, seed); return; }
            if (Has(n, "eyer", "eğer")) { SaddleCloth(t, n, seed); return; }
            if (Has(n, "yatak", "yatağ")) { Bedding(t, seed); return; }
            if (Has(n, "ceset", "cesed")) { Shroud(t, seed); return; }
            if (Has(n, "yazma", "eşarp", "=şal", "şal ", "şal", "mendil", "peştamal", "kilim")) { Kerchief(t, n, seed); return; }
            if (Has(n, "ceket", "palto", "cübbe", "gömlek", "astar")) { Garment(t, n, seed); return; }
            // Genel kumaş parçası: renk adından, kenarı yırtık, sıfatlar işlenir
            BuildCloth(t, name, seed);
            var root = t.Find("Kumaş");
            var col = NamedColor(n, new Color(0.42f, 0.38f, 0.32f));
            if (root != null) foreach (var r in root.GetComponentsInChildren<Renderer>()) if (r.name != "Is") r.sharedMaterial = Cloth(col);
            if (root != null) Marks(root, n, new Vector3(0, 0.03f, 0), 0.2f, seed);
        }

        static void Glove(Transform t, string n, int seed)
        {
            var mat = Has(n, "yün") ? Cloth(new Color(0.35f, 0.3f, 0.25f)) : M.Get("clue_gloveleather" + (Has(n, "ağır", "iş") ? "w" : "f"), Has(n, "ağır", "iş") ? new Color(0.42f, 0.3f, 0.18f) : new Color(0.16f, 0.1f, 0.07f), 0.35f, 0f, M.NoiseTexture);
            var g = Group("Eldiven", t, new Vector3(0, 0.012f, 0), (seed * 29) % 60 - 30).transform;
            Box("Avuç", g, new Vector3(0, 0, 0), new Vector3(0.09f, 0.022f, 0.1f), mat);
            Box("Bilek", g, new Vector3(0, 0, -0.08f), new Vector3(0.1f, 0.026f, 0.07f), mat);
            for (int i = 0; i < 4; i++)
                Capsule("Parmak", g, new Vector3(-0.033f + i * 0.022f, 0, 0.075f + (i == 1 || i == 2 ? 0.01f : 0f)), new Vector3(0.02f, 0.035f + (i == 1 || i == 2 ? 0.006f : 0f), 0.018f), mat).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Capsule("BaşParmak", g, new Vector3(0.06f, 0, 0.01f), new Vector3(0.022f, 0.03f, 0.02f), mat).transform.localRotation = Quaternion.Euler(90, -40, 0);
            Box("Dikiş", g, new Vector3(0, 0.0115f, 0.01f), new Vector3(0.0015f, 0.0004f, 0.09f), Ink, null, false);
            Marks(g, n, new Vector3(0, 0.013f, 0), 0.1f, seed);
        }

        static void Apron(Transform t, string n, int seed)
        {
            var col = Has(n, "deri") ? new Color(0.3f, 0.17f, 0.09f) : NamedColor(n, new Color(0.62f, 0.58f, 0.5f));
            var mat = Has(n, "deri") ? M.Get("clue_apronleather", col, 0.35f, 0f, M.NoiseTexture) : Cloth(col);
            var g = Group("Önlük", t, new Vector3(0, 0.004f, 0), (seed * 31) % 40 - 20).transform;
            Box("Etek", g, new Vector3(0, 0, -0.04f), new Vector3(0.26f, 0.006f, 0.2f), mat);
            Box("Göğüs", g, new Vector3(0, 0.002f, 0.12f), new Vector3(0.14f, 0.006f, 0.14f), mat);
            Box("Cep", g, new Vector3(0.04f, 0.005f, -0.05f), new Vector3(0.08f, 0.003f, 0.06f), mat, null, false);
            foreach (var s in new[] { -1, 1 })
            {
                Box("Bağ", g, new Vector3(s * 0.17f, 0.001f, 0.03f), new Vector3(0.1f, 0.003f, 0.012f), mat, new Vector3(0, s * 20, 0), false);
                Box("Askı", g, new Vector3(s * 0.06f, 0.004f, 0.22f), new Vector3(0.012f, 0.003f, 0.08f), mat, new Vector3(0, s * 15, 0), false);
            }
            Marks(g, n, new Vector3(0, 0.005f, 0), 0.22f, seed);
        }

        static void Cap(Transform t, string n, int seed)
        {
            var mat = Cloth(NamedColor(n, new Color(0.2f, 0.18f, 0.16f)));
            var g = Group("Kasket", t, new Vector3(0, 0.0f, 0), (seed * 19) % 60).transform;
            Sphere("Tepe", g, new Vector3(0, 0.03f, -0.01f), new Vector3(0.18f, 0.06f, 0.19f), mat, true);
            Cyl("Bant", g, new Vector3(0, 0.012f, -0.01f), new Vector3(0.16f, 0.012f, 0.17f), mat);
            Box("Siper", g, new Vector3(0, 0.006f, 0.085f), new Vector3(0.12f, 0.006f, 0.06f), mat, new Vector3(8, 0, 0), false);
            Cyl("Düğme", g, new Vector3(0, 0.06f, -0.01f), new Vector3(0.014f, 0.004f, 0.014f), mat, null, false);
            if (Has(n, "yanık")) Marks(g, n, new Vector3(0, 0.062f, -0.01f), 0.16f, seed);
        }

        static void SackBag(Transform t, string n, int seed)
        {
            var mat = M.Get("burlap", new Color(0.55f, 0.45f, 0.3f), 0.05f, 0f, M.NoiseTexture);
            var g = Group("Çuval", t, Vector3.zero, (seed * 21) % 60).transform;
            Capsule("Gövde", g, new Vector3(0, 0.08f, 0), new Vector3(0.2f, 0.1f, 0.24f), mat, true).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Cyl("Boğaz", g, new Vector3(0, 0.08f, 0.17f), new Vector3(0.05f, 0.03f, 0.05f), mat, new Vector3(90, 0, 0), false);
            Cyl("Bağ", g, new Vector3(0, 0.08f, 0.15f), new Vector3(0.055f, 0.006f, 0.055f), Rope, new Vector3(90, 0, 0), false);
            Box("Damga", g, new Vector3(0, 0.17f, -0.01f), new Vector3(0.09f, 0.002f, 0.07f), Has(n, "un") ? Red("flourstamp", new Color(0.45f, 0.12f, 0.1f)) : Ink, null, false);
            if (Has(n, "un")) SplatQuad("Un", g, M.Splatter(new Color(0.86f, 0.84f, 0.8f), seed, 0.1f)).transform.localPosition = new Vector3(0.12f, 0.002f, 0.05f);
            foreach (Transform c in g) if (c.name == "Un") { c.localRotation = Quaternion.Euler(90, 0, 0); c.localScale = Vector3.one * 0.18f; }
        }

        static void SaddleCloth(Transform t, string n, int seed)
        {
            var g = Group("EyerÖrtüsü", t, new Vector3(0, 0.004f, 0), (seed * 23) % 40).transform;
            var a = Cloth(new Color(0.42f, 0.1f, 0.08f)); var b = Cloth(new Color(0.15f, 0.15f, 0.2f));
            for (int i = 0; i < 7; i++) Box("Şerit", g, new Vector3(0, 0, -0.15f + i * 0.05f), new Vector3(0.36f, 0.008f, 0.05f), i % 2 == 0 ? a : b);
            for (int i = 0; i < 12; i++) Box("Saçak", g, new Vector3(-0.17f + i * 0.031f, -0.001f, -0.19f), new Vector3(0.006f, 0.004f, 0.04f), Rope, null, false);
            if (Has(n, "köpük")) for (int i = 0; i < 3; i++) SplatQuad("Köpük", g, M.Splatter(new Color(0.85f, 0.83f, 0.78f), seed + i, 0.6f)).transform.localPosition = new Vector3(-0.08f + i * 0.08f, 0.006f, 0.02f);
            foreach (Transform c in g) if (c.name == "Köpük") { c.localRotation = Quaternion.Euler(90, 0, 0); c.localScale = Vector3.one * 0.1f; }
            Marks(g, n, new Vector3(0, 0.006f, 0), 0.3f, seed);
        }

        static void Bedding(Transform t, int seed)
        {
            var g = Group("Yatak", t, Vector3.zero, 10f).transform;
            Box("Şilte", g, new Vector3(0, 0.04f, 0), new Vector3(0.7f, 0.08f, 1.6f), Cloth(new Color(0.55f, 0.5f, 0.42f)));
            Box("Battaniye", g, new Vector3(0, 0.09f, -0.25f), new Vector3(0.72f, 0.03f, 0.9f), Cloth(new Color(0.3f, 0.2f, 0.15f)), new Vector3(0, 4, 2));
            Box("Kıvrık", g, new Vector3(0.1f, 0.11f, 0.22f), new Vector3(0.5f, 0.05f, 0.18f), Cloth(new Color(0.3f, 0.2f, 0.15f)), new Vector3(0, 20, 0), false);
            Box("Yastık", g, new Vector3(0, 0.1f, 0.65f), new Vector3(0.5f, 0.06f, 0.22f), Cloth(new Color(0.72f, 0.68f, 0.6f)));
        }

        static void Shroud(Transform t, int seed)
        {
            // Örtülü ceset: kaba bezin altında yatan bedenin hatları
            var g = Group("Örtü", t, Vector3.zero, 0f).transform;
            var mat = Cloth(new Color(0.45f, 0.42f, 0.36f));
            Capsule("Gövde", g, new Vector3(0, 0.12f, 0), new Vector3(0.42f, 0.5f, 0.24f), mat).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Sphere("Baş", g, new Vector3(0, 0.1f, 0.62f), new Vector3(0.2f, 0.16f, 0.24f), mat);
            Capsule("Bacaklar", g, new Vector3(0, 0.08f, -0.55f), new Vector3(0.36f, 0.4f, 0.15f), mat).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Box("Kenar", g, new Vector3(0, 0.005f, 0), new Vector3(0.75f, 0.01f, 1.95f), mat, null, false);
            Box("Çizme", g, new Vector3(0.08f, 0.06f, -0.98f), new Vector3(0.08f, 0.1f, 0.1f), Leather, null, false);
        }

        static void Kerchief(Transform t, string n, int seed)
        {
            bool small = Has(n, "mendil");
            var col = Has(n, "peştamal") ? new Color(0.5f, 0.12f, 0.1f) : NamedColor(n, Has(n, "yazma") ? new Color(0.18f, 0.32f, 0.2f) : new Color(0.55f, 0.5f, 0.42f));
            var mat = Cloth(col);
            var edge = Cloth(new Color(col.r * 0.5f + 0.3f, col.g * 0.5f + 0.25f, col.b * 0.5f + 0.12f));
            float s = small ? 0.16f : 0.3f;
            var g = Group("Yazma", t, new Vector3(0, 0.003f, 0), (seed * 17) % 90).transform;
            Box("Kumaş", g, Vector3.zero, new Vector3(s, 0.004f, s), mat);
            foreach (var (x, z, w, d) in new[] { (0f, s / 2 - 0.01f, s, 0.015f), (0f, -s / 2 + 0.01f, s, 0.015f), (s / 2 - 0.01f, 0f, 0.015f, s), (-s / 2 + 0.01f, 0f, 0.015f, s) })
                Box("Kenar", g, new Vector3(x, 0.0025f, z), new Vector3(w, 0.0008f, d), edge, null, false);
            if (Has(n, "peştamal")) for (int i = 0; i < 6; i++) Box("Çizgi", g, new Vector3(-s / 2 + 0.03f + i * s / 6, 0.0026f, 0), new Vector3(0.01f, 0.0008f, s * 0.95f), edge, null, false);
            else for (int i = 0; i < 9; i++) Cyl("Desen", g, new Vector3(((i % 3) - 1) * s * 0.25f, 0.0026f, ((i / 3) - 1) * s * 0.25f), new Vector3(s * 0.07f, 0.0006f, s * 0.07f), edge, null, false);
            Prism("KatlıUç", g, new Vector3(s * 0.3f, 0.006f, s * 0.3f), new Vector3(s * 0.35f, 0.004f, s * 0.35f), mat, 45f);
            if (small) for (int i = 0; i < 2; i++) Box("İşleme", g, new Vector3(-s * 0.3f + i * 0.015f, 0.0028f, -s * 0.3f), new Vector3(0.008f, 0.0006f, 0.014f), Red("embroid", new Color(0.55f, 0.1f, 0.15f)), null, false);
            if (Has(n, "yırtık")) Box("Yırtık", g, new Vector3(s * 0.45f, 0.0026f, -s * 0.2f), new Vector3(0.06f, 0.0008f, 0.02f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), new Vector3(0, 30, 0), false);
            Marks(g, n, new Vector3(0, 0.004f, 0), s, seed);
        }

        static void Garment(Transform t, string n, int seed)
        {
            var mat = Cloth(NamedColor(n, new Color(0.16f, 0.15f, 0.15f)));
            var lining = Cloth(Has(n, "astar") ? new Color(0.45f, 0.12f, 0.12f) : new Color(0.3f, 0.26f, 0.22f));
            var g = Group("Giysi", t, new Vector3(0, 0.006f, 0), (seed * 13) % 50 - 25).transform;
            Box("Gövde", g, Vector3.zero, new Vector3(0.24f, 0.012f, 0.3f), mat);
            Box("SolKol", g, new Vector3(-0.1f, 0.012f, 0.02f), new Vector3(0.06f, 0.012f, 0.26f), mat, new Vector3(0, -8, 0));
            Box("SağKol", g, new Vector3(0.1f, 0.012f, 0.02f), new Vector3(0.06f, 0.012f, 0.26f), mat, new Vector3(0, 8, 0));
            Prism("Yaka", g, new Vector3(0, 0.01f, 0.14f), new Vector3(0.12f, 0.01f, 0.05f), mat, 180f);
            for (int i = 0; i < 4; i++) Cyl("Düğme", g, new Vector3(0.015f, 0.008f, 0.09f - i * 0.055f), new Vector3(0.014f, 0.002f, 0.014f), Has(n, "palto") ? Brass : Ink, null, false);
            if (Has(n, "astar", "parça")) { var p = Group("Kopuk", g, new Vector3(0.2f, -0.002f, -0.12f), 30f).transform; Box("Astar", p, Vector3.zero, new Vector3(0.09f, 0.004f, 0.07f), lining); }
            Marks(g, n, new Vector3(0, 0.008f, 0), 0.22f, seed);
        }

        // ================================================================== SAAT / YÜZÜK / ZİNCİR / ROZET
        static void BuildBadgeV(Transform t, string name, int seed)
        {
            string n = L(name);
            if (Has(n, "saat")) { Watch(t, n); return; }
            if (Has(n, "yüzük", "yüzüğ")) { Ring(t, n); return; }
            if (Has(n, "zincir", "kolye", "künye")) { Chain(t, n, seed); return; }
            if (Has(n, "mücevher")) { Jewels(t, seed); return; }
            // Rozet / madalya: yıldızlı kalkan, iğne
            var g = Group("Rozet", t, new Vector3(0, 0.002f, 0), 15f).transform;
            var mat = Has(n, "polis", "zaptiye", "jandarma") ? Silver : Brass;
            Prism("Kalkan", g, new Vector3(0, 0.002f, -0.012f), new Vector3(0.06f, 0.004f, 0.04f), mat, 180f);
            Box("KalkanÜst", g, new Vector3(0, 0.002f, 0.015f), new Vector3(0.06f, 0.004f, 0.035f), mat);
            for (int i = 0; i < 5; i++) Prism("Yıldız", g, new Vector3(0, 0.0045f, 0.005f), new Vector3(0.012f, 0.002f, 0.028f), Gold, i * 72f);
            Cyl("Göbek", g, new Vector3(0, 0.0055f, 0.005f), new Vector3(0.012f, 0.001f, 0.012f), Red("badge_enamel", new Color(0.5f, 0.06f, 0.06f)), null, false);
            Box("İğne", g, new Vector3(0, -0.0005f, 0.0f), new Vector3(0.05f, 0.001f, 0.002f), Steel, null, false);
            Box("Yazı", g, new Vector3(0, 0.0042f, -0.025f), new Vector3(0.03f, 0.0004f, 0.004f), Ink, null, false);
        }

        static void Watch(Transform t, string n)
        {
            // Köstekli cep saati: kalın kasa, kurma kolu, halka, cam altında kadran ve akrep/yelkovan; köstek zinciri kıvrılmış
            var g = Group("CepSaati", t, new Vector3(0, 0.007f, 0), 20f).transform;
            var mat = Has(n, "gümüş") ? Silver : Gold;
            Cyl("Kasa", g, Vector3.zero, new Vector3(0.05f, 0.007f, 0.05f), mat);
            Cyl("Kadran", g, new Vector3(0, 0.0072f, 0), new Vector3(0.042f, 0.0004f, 0.042f), M.Get("clue_dial", new Color(0.9f, 0.87f, 0.78f), 0.6f), null, false);
            for (int i = 0; i < 12; i++) Box("Rakam", g, new Vector3(Mathf.Sin(i * 30 * Mathf.Deg2Rad) * 0.017f, 0.0078f, Mathf.Cos(i * 30 * Mathf.Deg2Rad) * 0.017f), new Vector3(0.0015f, 0.0003f, 0.004f), Ink, new Vector3(0, i * 30, 0), false);
            float hh = Has(n, "kazınmış", "durmuş") ? 75f : 130f;
            Box("Akrep", g, Quaternion.Euler(0, hh, 0) * new Vector3(0, 0.008f, 0.006f), new Vector3(0.0018f, 0.0003f, 0.012f), Ink, new Vector3(0, hh, 0), false);
            Box("Yelkovan", g, Quaternion.Euler(0, 300, 0) * new Vector3(0, 0.0082f, 0.008f), new Vector3(0.0012f, 0.0003f, 0.017f), Ink, new Vector3(0, 300, 0), false);
            Sphere("Cam", g, new Vector3(0, 0.0075f, 0), new Vector3(0.044f, 0.003f, 0.044f), M.Get("lens", new Color(0.7f, 0.75f, 0.78f), 0.95f));
            Cyl("KurmaKolu", g, new Vector3(0, 0, 0.03f), new Vector3(0.008f, 0.004f, 0.008f), mat, new Vector3(90, 0, 0), false);
            for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI * 2; Cyl("Halka", g, new Vector3(Mathf.Cos(a) * 0.008f, 0, 0.042f + Mathf.Sin(a) * 0.008f), new Vector3(0.003f, 0.002f, 0.003f), mat, null, false); }
            for (int i = 0; i < 26; i++)
            {
                float a = i * 0.32f, r = 0.018f + i * 0.0016f;
                Cyl("Köstek", g, new Vector3(0.04f + Mathf.Cos(a) * r, -0.005f, 0.06f + Mathf.Sin(a) * r), new Vector3(0.009f, 0.0025f, 0.006f), mat, new Vector3(i % 2 == 0 ? 0 : 90, -a * Mathf.Rad2Deg, 0), false);
            }
            if (Has(n, "ayna", "ruj"))
            {
                var m = Group("ElAynası", t, new Vector3(-0.08f, 0.004f, -0.04f), -30f).transform;
                Cyl("Çerçeve", m, Vector3.zero, new Vector3(0.09f, 0.004f, 0.09f), Brass);
                Cyl("Ayna", m, new Vector3(0, 0.0042f, 0), new Vector3(0.08f, 0.0004f, 0.08f), M.Get("clue_mirror", new Color(0.75f, 0.78f, 0.8f), 0.98f, 1f), null, false);
                Box("Ruj", m, new Vector3(0.01f, 0.0048f, 0.0f), new Vector3(0.04f, 0.0004f, 0.006f), Red("lipstick", new Color(0.6f, 0.05f, 0.1f)), new Vector3(0, 30, 0), false);
                Box("Sap", m, new Vector3(0, 0, -0.07f), new Vector3(0.016f, 0.006f, 0.06f), Brass);
            }
        }

        static void Ring(Transform t, string n)
        {
            var g = Group("Yüzük", t, new Vector3(0, 0.003f, 0)).transform;
            var mat = Has(n, "gümüş") ? Silver : Gold;
            for (int i = 0; i < 16; i++) { float a = i / 16f * Mathf.PI * 2; Cyl("Halka", g, new Vector3(Mathf.Cos(a) * 0.011f, 0, Mathf.Sin(a) * 0.011f), new Vector3(0.0045f, 0.003f, 0.0045f), mat, null, i == 0); }
            Box("Yuva", g, new Vector3(0, 0.003f, 0.012f), new Vector3(0.008f, 0.004f, 0.008f), mat, null, false);
            Sphere("Taş", g, new Vector3(0, 0.006f, 0.012f), Vector3.one * 0.008f, Has(n, "nişan") ? M.Get("clue_diamond", new Color(0.85f, 0.88f, 0.9f), 0.98f) : Red("ruby", new Color(0.5f, 0.02f, 0.05f)));
            if (Has(n, "harf", "baş")) Box("Kazıma", g, new Vector3(0, 0.0032f, -0.011f), new Vector3(0.004f, 0.0004f, 0.002f), Ink, null, false);
        }

        static void Chain(Transform t, string n, int seed)
        {
            var g = Group("Zincir", t, new Vector3(0, 0.002f, 0), (seed * 41) % 360).transform;
            var mat = Has(n, "gümüş") ? Silver : Gold;
            int links = Has(n, "kopuk") ? 22 : 34;
            for (int i = 0; i < links; i++)
            {
                float a = i * 0.2f, r = 0.05f + Mathf.Sin(i * 0.4f) * 0.01f;
                Cyl("Halka", g, new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r), new Vector3(0.012f, 0.0028f, 0.008f), mat, new Vector3(i % 2 == 0 ? 0 : 90, -a * Mathf.Rad2Deg, 0), i == 0);
            }
            if (Has(n, "kolye")) { Cyl("Madalyon", g, new Vector3(0.05f, 0.002f, -0.01f), new Vector3(0.03f, 0.003f, 0.035f), mat); Sphere("Taş", g, new Vector3(0.05f, 0.005f, -0.01f), Vector3.one * 0.01f, M.Get("clue_emerald", new Color(0.1f, 0.4f, 0.22f), 0.95f)); }
            if (Has(n, "künye")) { Box("Künye", g, new Vector3(0.05f, 0.002f, -0.01f), new Vector3(0.03f, 0.002f, 0.045f), Steel); Lines(g, 0.05f, 0.002f, 0.02f, 0.008f, 3, 0.0032f, seed); }
            if (Has(n, "kopuk")) Box("KopukUç", g, new Vector3(0.08f, 0.001f, 0.05f), new Vector3(0.006f, 0.0015f, 0.004f), mat, new Vector3(0, 40, 0), false);
        }

        static void Jewels(Transform t, int seed)
        {
            var g = Group("Mücevher", t, new Vector3(0, 0.003f, 0), 10f).transform;
            Cyl("Broş", g, Vector3.zero, new Vector3(0.05f, 0.004f, 0.04f), Gold);
            Color[] cs = { new Color(0.5f, 0.02f, 0.05f), new Color(0.1f, 0.4f, 0.22f), new Color(0.1f, 0.15f, 0.5f), new Color(0.85f, 0.88f, 0.9f) };
            for (int i = 0; i < 7; i++)
            {
                float a = i / 6f * Mathf.PI * 2;
                Sphere("Taş", g, i == 6 ? new Vector3(0, 0.005f, 0) : new Vector3(Mathf.Cos(a) * 0.016f, 0.004f, Mathf.Sin(a) * 0.012f), Vector3.one * (i == 6 ? 0.012f : 0.006f), M.Get("clue_gem" + (i % 4), cs[i % 4], 0.97f));
            }
            Ring(Group("İkinci", t, new Vector3(0.06f, 0, 0.02f)).transform, "yüzük");
            for (int i = 0; i < 5; i++) Cyl("Küpe", t, new Vector3(-0.05f + (i % 2) * 0.01f, 0.003f, 0.03f + i * 0.004f), new Vector3(0.006f, 0.002f, 0.006f), Gold, null, false);
        }

        // ================================================================== KUTU / KASA
        static void BuildBoxV(Transform t, string name, int seed)
        {
            string n = L(name);
            if (Has(n, "çelik kasa", "demir kasa", "kasa ") && !Has(n, "meyve") || n.EndsWith("kasa") && !Has(n, "meyve")) { Safe(t, n); return; }
            if (Has(n, "tabaka")) { CigCase(t, n, seed); return; }
            if (Has(n, "körük")) { Bellows(t); return; }
            if (Has(n, "makine")) { TelegraphKey(t, n); return; }
            if (Has(n, "tekne")) { Trough(t, n, seed); return; }
            if (Has(n, "meyve")) { FruitCrate(t); return; }
            if (Has(n, "çekmece")) { Drawer(t, n); return; }
            if (Has(n, "kutu") && !Has(n, "sandık")) { SmallBox(t, n, seed); return; }
            BuildBox(t);
            var root = t.Find("Sandık");
            if (root != null)
            {
                // Sandığa kubbeli kapak ve kulp
                Cyl("KubbeKapak", root, new Vector3(0, 0.118f, 0), new Vector3(0.14f, 0.113f, 0.14f), Wood, new Vector3(0, 0, 90), false).transform.localScale = new Vector3(0.12f, 0.113f, 0.12f);
                foreach (var x in new[] { -0.115f, 0.115f }) Box("Kulp", root, new Vector3(x, 0.07f, 0), new Vector3(0.006f, 0.02f, 0.05f), Iron, null, false);
                if (Has(n, "boş", "açık")) Box("İçBoşluk", root, new Vector3(0, 0.1f, 0), new Vector3(0.2f, 0.002f, 0.12f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), null, false);
                Marks(root, n, new Vector3(0, 0.12f, 0), 0.2f, seed);
            }
        }

        static void Safe(Transform t, string n)
        {
            // Döküm çelik kasa: koyu yeşil gövde, altın çerçeve, şifre kadranı, pirinç kol, menteşe; "çalıntı/açılmış" ise kapı aralık
            var g = Group("ÇelikKasa", t, Vector3.zero, 10f).transform;
            var body = M.Get("clue_safe", new Color(0.08f, 0.13f, 0.1f), 0.55f, 0.7f, M.NoiseTexture);
            Box("Gövde", g, new Vector3(0, 0.13f, 0), new Vector3(0.24f, 0.26f, 0.22f), body);
            Box("Kaide", g, new Vector3(0, 0.01f, 0), new Vector3(0.26f, 0.02f, 0.24f), Iron);
            bool open = Has(n, "çalıntı", "açılmış", "boş", "kırık");
            var door = Group("Kapı", g, new Vector3(-0.1f, 0.13f, -0.112f), open ? -35f : 0f).transform;
            Box("Kapak", door, new Vector3(0.1f, 0, -0.005f), new Vector3(0.2f, 0.22f, 0.012f), body);
            Box("Çerçeve", door, new Vector3(0.1f, 0, -0.012f), new Vector3(0.19f, 0.21f, 0.002f), Gold, null, false);
            Box("Panel", door, new Vector3(0.1f, 0, -0.013f), new Vector3(0.18f, 0.2f, 0.002f), body, null, false);
            Cyl("Kadran", door, new Vector3(0.1f, 0.03f, -0.018f), new Vector3(0.05f, 0.006f, 0.05f), Silver, new Vector3(90, 0, 0), false);
            for (int i = 0; i < 12; i++) Box("Çentik", door, new Vector3(0.1f + Mathf.Sin(i * 0.52f) * 0.021f, 0.03f + Mathf.Cos(i * 0.52f) * 0.021f, -0.022f), new Vector3(0.002f, 0.002f, 0.001f), Ink, null, false);
            Box("Kol", door, new Vector3(0.1f, -0.045f, -0.022f), new Vector3(0.05f, 0.008f, 0.008f), Brass, null, false);
            foreach (var y in new[] { -0.07f, 0.07f }) Cyl("Menteşe", door, new Vector3(0, y, -0.008f), new Vector3(0.012f, 0.018f, 0.012f), Iron, null, false);
            if (open) Box("İç", g, new Vector3(0, 0.13f, -0.1f), new Vector3(0.2f, 0.22f, 0.004f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), null, false);
            Box("Yazı", g, new Vector3(0, 0.235f, -0.112f), new Vector3(0.12f, 0.012f, 0.001f), Gold, null, false);
        }

        static void CigCase(Transform t, string n, int seed)
        {
            var g = Group("Tabaka", t, new Vector3(0, 0.004f, 0), 20f).transform;
            Box("Alt", g, Vector3.zero, new Vector3(0.09f, 0.008f, 0.07f), Silver);
            var lid = Group("Kapak", g, new Vector3(0, 0.004f, 0.035f)).transform; lid.localRotation = Quaternion.Euler(-110, 0, 0);
            Box("KapakYüz", lid, new Vector3(0, 0, -0.035f), new Vector3(0.09f, 0.004f, 0.07f), Silver);
            for (int i = 0; i < 6; i++) Box("Gravür", lid, new Vector3(0, 0.0025f, -0.06f + i * 0.01f), new Vector3(0.07f, 0.0004f, 0.002f), M.Get("clue_engrave", new Color(0.4f, 0.4f, 0.42f), 0.6f, 0.9f), new Vector3(0, (i % 2) * 20 - 10, 0), false);
            for (int i = 0; i < 6; i++) Cyl("Sigara", g, new Vector3(-0.035f + i * 0.014f, 0.007f, 0), new Vector3(0.012f, 0.03f, 0.012f), Paper, new Vector3(90, 0, 0), false);
            Marks(g, n, new Vector3(0, 0.0045f, 0), 0.08f, seed);
        }

        static void Bellows(Transform t)
        {
            var g = Group("Körük", t, new Vector3(0, 0.02f, 0), 15f).transform;
            Prism("ÜstTahta", g, new Vector3(0, 0.04f, 0), new Vector3(0.2f, 0.01f, 0.3f), Wood, 0f);
            Prism("AltTahta", g, new Vector3(0, 0, 0), new Vector3(0.2f, 0.01f, 0.3f), Wood, 0f);
            for (int i = 0; i < 3; i++) Box("Deri", g, new Vector3(0, 0.02f, -0.06f + i * 0.04f), new Vector3(0.19f - i * 0.04f, 0.03f, 0.04f), Leather, null, false);
            Cyl("Burun", g, new Vector3(0, 0.02f, 0.2f), new Vector3(0.02f, 0.05f, 0.02f), Brass, new Vector3(90, 0, 0), false);
            foreach (var s in new[] { -1, 1 }) Box("Sap", g, new Vector3(s * 0.04f, 0.02f + s * 0.025f, -0.19f), new Vector3(0.03f, 0.01f, 0.1f), Wood, null, false);
            SplatQuad("İs", g, M.Splatter(new Color(0.04f, 0.04f, 0.04f), 3, 0.1f)).transform.localPosition = new Vector3(0, 0.046f, 0.05f);
            foreach (Transform c in g) if (c.name == "İs") { c.localRotation = Quaternion.Euler(90, 0, 0); c.localScale = Vector3.one * 0.14f; }
        }

        static void TelegraphKey(Transform t, string n)
        {
            var g = Group("TelgrafMakinesi", t, Vector3.zero, 10f).transform;
            Box("Taban", g, new Vector3(0, 0.012f, 0), new Vector3(0.28f, 0.024f, 0.18f), DarkWood);
            Box("Kol", g, new Vector3(0, 0.05f, 0), new Vector3(0.16f, 0.01f, 0.025f), Brass, new Vector3(0, 0, 5), false);
            Cyl("Topuz", g, new Vector3(0.08f, 0.065f, 0), new Vector3(0.03f, 0.012f, 0.03f), M.Get("blackknob", new Color(0.03f, 0.03f, 0.03f), 0.7f), null, false);
            foreach (var x in new[] { -0.09f, -0.05f }) Cyl("Bobin", g, new Vector3(x, 0.05f, 0.05f), new Vector3(0.03f, 0.025f, 0.03f), M.Get("copper", new Color(0.62f, 0.32f, 0.18f), 0.7f, 0.8f), null, false);
            for (int i = 0; i < 3; i++) Cyl("Vida", g, new Vector3(0.1f, 0.03f, -0.06f + i * 0.04f), new Vector3(0.012f, 0.008f, 0.012f), Brass, null, false);
            var tape = Group("Şerit", g, new Vector3(0.05f, 0.025f, -0.12f), 10f).transform;
            Box("Kağıt", tape, Vector3.zero, new Vector3(0.24f, 0.001f, 0.02f), Paper);
            for (int i = 0; i < 14; i++) Box("Mors", tape, new Vector3(-0.1f + i * 0.015f, 0.0008f, 0), new Vector3(i % 3 == 0 ? 0.01f : 0.003f, 0.0004f, 0.004f), Ink, null, false);
        }

        static void Trough(Transform t, string n, int seed)
        {
            var g = Group("Tekne", t, Vector3.zero, 10f).transform;
            Box("Taban", g, new Vector3(0, 0.015f, 0), new Vector3(0.36f, 0.03f, 0.2f), Wood);
            foreach (var s in new[] { -1, 1 })
            {
                Box("Yan", g, new Vector3(0, 0.06f, s * 0.11f), new Vector3(0.4f, 0.1f, 0.02f), Wood, new Vector3(s * 15, 0, 0));
                Box("Uç", g, new Vector3(s * 0.2f, 0.06f, 0), new Vector3(0.02f, 0.1f, 0.22f), Wood, new Vector3(0, 0, -s * 15));
            }
            Sphere("Hamur", g, new Vector3(0.03f, 0.045f, 0), new Vector3(0.2f, 0.05f, 0.14f), M.Get("clue_dough", new Color(0.86f, 0.8f, 0.66f), 0.3f, 0f, M.NoiseTexture));
            SplatQuad("Un", g, M.Splatter(new Color(0.88f, 0.86f, 0.82f), seed, 0.1f)).transform.localPosition = new Vector3(-0.1f, 0.032f, 0.02f);
            foreach (Transform c in g) if (c.name == "Un") { c.localRotation = Quaternion.Euler(90, 0, 0); c.localScale = Vector3.one * 0.12f; }
        }

        static void FruitCrate(Transform t)
        {
            var g = Group("MeyveKasası", t, Vector3.zero, 10f).transform;
            for (int i = 0; i < 3; i++) foreach (var s in new[] { -1, 1 }) Box("Çıta", g, new Vector3(0, 0.02f + i * 0.04f, s * 0.11f), new Vector3(0.34f, 0.025f, 0.012f), Wood);
            foreach (var s in new[] { -1, 1 }) Box("Baş", g, new Vector3(s * 0.17f, 0.06f, 0), new Vector3(0.015f, 0.12f, 0.23f), Wood);
            Box("Taban", g, new Vector3(0, 0.005f, 0), new Vector3(0.34f, 0.01f, 0.22f), Wood);
            var skin = M.Get("apple_skin", new Color(0.55f, 0.08f, 0.06f), 0.55f, 0f, M.NoiseTexture);
            for (int i = 0; i < 8; i++) Sphere("Elma", g, new Vector3(-0.12f + (i % 4) * 0.08f, 0.055f + (i / 4) * 0.02f, -0.05f + (i / 4) * 0.08f), new Vector3(0.07f, 0.065f, 0.07f), skin);
            Box("Damga", g, new Vector3(0.0f, 0.07f, -0.117f), new Vector3(0.08f, 0.02f, 0.001f), Ink, null, false);
        }

        static void Drawer(Transform t, string n)
        {
            var g = Group("Çekmece", t, Vector3.zero, 10f).transform;
            Box("Taban", g, new Vector3(0, 0.005f, 0), new Vector3(0.3f, 0.01f, 0.24f), Wood);
            foreach (var s in new[] { -1, 1 }) Box("Yan", g, new Vector3(s * 0.145f, 0.04f, 0), new Vector3(0.01f, 0.08f, 0.24f), Wood);
            Box("Arka", g, new Vector3(0, 0.04f, 0.115f), new Vector3(0.3f, 0.08f, 0.01f), Wood);
            Box("Ön", g, new Vector3(0, 0.045f, -0.125f), new Vector3(0.32f, 0.09f, 0.015f), DarkWood);
            Sphere("Topuz", g, new Vector3(0, 0.05f, -0.14f), Vector3.one * 0.018f, Brass);
            Box("ÇiftDip", g, new Vector3(0, 0.02f, 0), new Vector3(0.27f, 0.004f, 0.21f), DarkWood, new Vector3(0, 0, 6), false);
            for (int i = 0; i < 2; i++) Box("Belge", g, new Vector3(-0.04f + i * 0.06f, 0.012f, 0), new Vector3(0.1f, 0.002f, 0.14f), OldPaper, new Vector3(0, i * 12, 0), false);
        }

        static void SmallBox(Transform t, string n, int seed)
        {
            var g = Group("Kutu", t, Vector3.zero, 20f).transform;
            var mat = M.Get("clue_lacquer", new Color(0.25f, 0.08f, 0.06f), 0.6f);
            Box("Gövde", g, new Vector3(0, 0.025f, 0), new Vector3(0.14f, 0.05f, 0.1f), mat);
            var lid = Group("Kapak", g, new Vector3(0, 0.05f, 0.05f)).transform; lid.localRotation = Quaternion.Euler(-60, 0, 0);
            Box("KapakYüz", lid, new Vector3(0, 0.006f, -0.05f), new Vector3(0.145f, 0.012f, 0.105f), mat);
            Box("Sedef", lid, new Vector3(0, 0.013f, -0.05f), new Vector3(0.08f, 0.001f, 0.05f), M.Get("clue_nacre", new Color(0.82f, 0.82f, 0.78f), 0.9f), null, false);
            Box("İçKadife", g, new Vector3(0, 0.048f, 0), new Vector3(0.13f, 0.002f, 0.09f), Red("velvet", new Color(0.35f, 0.05f, 0.08f)), null, false);
            Marks(g, n, new Vector3(0, 0.051f, 0), 0.12f, seed);
        }

        // ================================================================== İZ
        static void BuildPrintV(Transform t, string name, int seed, bool blood)
        {
            string n = L(name);
            if (Has(n, "parmak")) { Fingerprint(t, blood || Has(n, "kanlı"), seed); return; }
            if (Has(n, "araba", "teker")) { Tracks(t, seed, true); return; }
            if (Has(n, "sürüklen")) { Tracks(t, seed, false); return; }
            if (Has(n, "kasa izi")) { BoxDents(t, seed); return; }
            if (Has(n, "kan izi", "kan izleri")) { BloodTrail(t, seed); return; }
            Footprints(t, n, seed, blood || Has(n, "kanlı"));
        }

        static void MudPatch(Transform g, Vector2 size, int seed, Color c)
        {
            Box("Zemin", g, new Vector3(0, 0.004f, 0), new Vector3(size.x, 0.008f, size.y), M.Get("clue_mudpatch_" + ColorUtility.ToHtmlStringRGB(c), c, 0.45f, 0f, M.NoiseTexture));
            for (int i = 0; i < 4; i++)
            {
                var q = SplatQuad("Kenar", g, M.Splatter(c * 1.1f, seed + i, 0.45f));
                q.transform.localPosition = new Vector3((i % 2 == 0 ? -1 : 1) * size.x * 0.45f, 0.0085f, (i < 2 ? -1 : 1) * size.y * 0.4f);
                q.transform.localRotation = Quaternion.Euler(90, i * 70, 0); q.transform.localScale = Vector3.one * size.x * 0.5f;
            }
        }

        static void SolePrint(Transform g, Vector3 p, float yaw, float len, Material m, bool child)
        {
            var s = Group("Taban", g, p, yaw).transform;
            float w = child ? 0.06f : 0.085f;
            Box("Ön", s, new Vector3(0, 0, len * 0.18f), new Vector3(w, 0.002f, len * 0.5f), m, null, false);
            Cyl("Burun", s, new Vector3(0, 0, len * 0.42f), new Vector3(w, 0.002f, w * 1.1f), m, null, false);
            Box("Bel", s, new Vector3(0, 0, -len * 0.14f), new Vector3(w * 0.6f, 0.002f, len * 0.16f), m, null, false);
            Box("Topuk", s, new Vector3(0, 0, -len * 0.33f), new Vector3(w * 0.85f, 0.002f, len * 0.24f), m, null, false);
            if (!child) for (int i = 0; i < 5; i++) Cyl("Çivi", s, new Vector3((i % 2 - 0.5f) * w * 0.5f, 0.0012f, -len * 0.4f + i * 0.02f), new Vector3(0.008f, 0.0006f, 0.008f), M.Get("clue_nailmark", new Color(0.03f, 0.025f, 0.02f), 0.2f), null, false);
        }

        static void Footprints(Transform t, string n, int seed, bool blood)
        {
            // Çamurda (ya da unlu / kireçli zeminde) ayak izleri: sağ-sol adım dizisi, çivili taban
            bool flour = Has(n, "unlu", "kireç");
            var c = flour ? new Color(0.8f, 0.78f, 0.72f) : new Color(0.22f, 0.15f, 0.09f);
            var g = Group("AyakİziAlanı", t, Vector3.zero, (seed * 7) % 40 - 20).transform;
            MudPatch(g, new Vector2(0.42f, 0.7f), seed, c);
            var press = blood ? Blood : M.Get("clue_footpress_" + (flour ? "f" : "m"), flour ? new Color(0.5f, 0.46f, 0.38f) : new Color(0.08f, 0.055f, 0.035f), 0.6f);
            bool child = Has(n, "çocuk");
            float len = child ? 0.17f : 0.28f;
            for (int i = 0; i < 3; i++) SolePrint(g, new Vector3((i % 2 == 0 ? -0.08f : 0.08f), 0.0092f, -0.22f + i * 0.24f), (i % 2 == 0 ? -6f : 6f), len, press, child);
            if (Has(n, "ıslak")) { var q = SplatQuad("Su", g, M.Splatter(new Color(0.05f, 0.06f, 0.07f), seed, 0.95f)); q.transform.localPosition = new Vector3(0, 0.0095f, 0.1f); q.transform.localRotation = Quaternion.Euler(90, 0, 0); q.transform.localScale = Vector3.one * 0.25f; }
        }

        static void Fingerprint(Transform t, bool blood, int seed)
        {
            // Parmak izi: kartona alınmış iz, sarmal çizgiler; kanlıysa koyu kırmızı
            var g = Group("ParmakİziKartı", t, new Vector3(0, 0.001f, 0), (seed * 11) % 30 - 15).transform;
            Box("Kart", g, new Vector3(0, 0.002f, 0), new Vector3(0.16f, 0.003f, 0.11f), Paper);
            Lines(g, -0.02f, 0.042f, 0.09f, 0.01f, 2, 0.0036f, seed);
            var ink = blood ? Blood : Ink;
            foreach (var x in new[] { -0.035f, 0.035f })
                for (int r = 0; r < 7; r++)
                {
                    float rx = 0.006f + r * 0.0042f, rz = 0.009f + r * 0.0052f;
                    for (int k = 0; k < 14; k++)
                    {
                        if ((r + k) % 5 == 0) continue;
                        float a = k / 14f * Mathf.PI * 2f;
                        Box("Sırt", g, new Vector3(x + Mathf.Cos(a) * rx, 0.0037f, -0.012f + Mathf.Sin(a) * rz), new Vector3(0.0035f, 0.0004f, 0.0012f), ink, new Vector3(0, -a * Mathf.Rad2Deg + 90, 0), false);
                    }
                }
        }

        static void Tracks(Transform t, int seed, bool wheels)
        {
            // Araba izi: çamurda iki paralel tekerlek oluğu ve at nalı izleri / Sürüklenme: tek geniş sürtünme izi ve çizikler
            var g = Group(wheels ? "ArabaİziAlanı" : "SürüklenmeAlanı", t, Vector3.zero, (seed * 5) % 30 - 15).transform;
            MudPatch(g, new Vector2(0.5f, 0.8f), seed, new Color(0.22f, 0.15f, 0.09f));
            var groove = M.Get("clue_groove", new Color(0.07f, 0.05f, 0.03f), 0.65f);
            if (wheels)
            {
                foreach (var x in new[] { -0.16f, 0.16f }) Box("Oluk", g, new Vector3(x, 0.0092f, 0), new Vector3(0.045f, 0.002f, 0.78f), groove, null, false);
                for (int i = 0; i < 4; i++) { var h = Group("Nal", g, new Vector3((i % 2 - 0.5f) * 0.07f, 0.0094f, -0.3f + i * 0.18f)).transform; for (int k = 0; k < 7; k++) { float a = (k / 6f - 0.5f) * 220f * Mathf.Deg2Rad; Box("Nalİzi", h, new Vector3(Mathf.Sin(a) * 0.035f, 0, Mathf.Cos(a) * 0.035f), new Vector3(0.012f, 0.0012f, 0.008f), groove, new Vector3(0, a * Mathf.Rad2Deg, 0), false); } }
            }
            else
            {
                Box("Sürtünme", g, new Vector3(0, 0.0092f, 0), new Vector3(0.22f, 0.002f, 0.78f), groove, null, false);
                for (int i = 0; i < 5; i++) Box("Çizik", g, new Vector3(-0.08f + i * 0.04f, 0.0095f, 0.02f * (i % 2)), new Vector3(0.006f, 0.0012f, 0.7f), M.Get("clue_scratch", new Color(0.3f, 0.22f, 0.14f), 0.3f), new Vector3(0, (i - 2) * 1.5f, 0), false);
            }
        }

        static void BoxDents(Transform t, int seed)
        {
            // Kasa izi: tahta zeminde ağır bir kasanın bıraktığı dört köşe çukuru ve toz çerçevesi
            var g = Group("KasaİziAlanı", t, Vector3.zero, 8f).transform;
            Box("Döşeme", g, new Vector3(0, 0.005f, 0), new Vector3(0.5f, 0.01f, 0.42f), M.Floorboards);
            var dust = M.Get("clue_dust", new Color(0.55f, 0.5f, 0.42f), 0.05f, 0f, M.NoiseTexture);
            foreach (var (x, z, w, d) in new[] { (0f, 0.15f, 0.36f, 0.025f), (0f, -0.15f, 0.36f, 0.025f), (0.17f, 0f, 0.025f, 0.3f), (-0.17f, 0f, 0.025f, 0.3f) })
                Box("TozÇerçeve", g, new Vector3(x, 0.0105f, z), new Vector3(w, 0.001f, d), dust, null, false);
            foreach (var x in new[] { -0.15f, 0.15f }) foreach (var z in new[] { -0.13f, 0.13f })
                    Box("Çukur", g, new Vector3(x, 0.0106f, z), new Vector3(0.035f, 0.001f, 0.035f), M.Get("clue_dent", new Color(0.12f, 0.08f, 0.05f), 0.3f), null, false);
            Box("SürtmeÇizgisi", g, new Vector3(0.05f, 0.0107f, -0.2f), new Vector3(0.008f, 0.001f, 0.12f), M.Get("clue_scratch", new Color(0.3f, 0.22f, 0.14f), 0.3f), new Vector3(0, 12, 0), false);
        }

        static void BloodTrail(Transform t, int seed)
        {
            var g = Group("KanİziAlanı", t, Vector3.zero, (seed * 3) % 40).transform;
            for (int i = 0; i < 6; i++)
            {
                var q = SplatQuad("Damla", g, M.Splatter(BloodTint, seed + i, 0.55f));
                q.transform.localPosition = new Vector3(Mathf.Sin(i * 0.8f) * 0.06f, 0.002f + i * 0.0002f, -0.3f + i * 0.12f);
                q.transform.localRotation = Quaternion.Euler(90, i * 50, 0); q.transform.localScale = Vector3.one * (0.06f + (i % 3) * 0.03f);
            }
        }

        // ================================================================== KESE / PARA / TÜTÜN
        static void BuildPurseV(Transform t, string name, int seed)
        {
            string n = L(name);
            var g = Group("Kese", t, Vector3.zero, (seed * 13) % 60).transform;
            if (Has(n, "fişeklik"))
            {
                for (int i = 0; i < 6; i++)
                {
                    Box("Göz", g, new Vector3(-0.1f + i * 0.04f, 0.02f, 0), new Vector3(0.035f, 0.04f, 0.03f), Leather);
                    if (i != 2 && i != 4) Cyl("Fişek", g, new Vector3(-0.1f + i * 0.04f, 0.05f, 0), new Vector3(0.012f, 0.015f, 0.012f), Brass, null, false);
                }
                Box("Kemer", g, new Vector3(0, 0.02f, 0.025f), new Vector3(0.3f, 0.03f, 0.006f), Leather);
                return;
            }
            bool tobacco = Has(n, "tütün");
            bool coinsOnly = Has(n, "sikke") && !Has(n, "kese");
            if (!coinsOnly)
            {
                // Deri / işlemeli büzgülü kese: yassı gövde, büzgü, ip bağ
                var mat = tobacco && Has(n, "işlemeli") ? Cloth(new Color(0.3f, 0.12f, 0.1f)) : Leather;
                Sphere("Gövde", g, new Vector3(0, 0.028f, 0), new Vector3(0.11f, 0.055f, 0.1f), mat, true);
                Cyl("Boğaz", g, new Vector3(0, 0.05f, 0.045f), new Vector3(0.04f, 0.012f, 0.04f), mat, new Vector3(70, 0, 0), false);
                Cyl("Büzgü", g, new Vector3(0, 0.052f, 0.05f), new Vector3(0.044f, 0.004f, 0.044f), Rope, new Vector3(70, 0, 0), false);
                Box("BağUcu", g, new Vector3(0.03f, 0.03f, 0.08f), new Vector3(0.004f, 0.003f, 0.06f), Rope, new Vector3(10, 30, 0), false);
                if (tobacco && Has(n, "işlemeli")) for (int i = 0; i < 5; i++) Sphere("İşleme", g, new Vector3(-0.03f + i * 0.015f, 0.05f, -0.02f), new Vector3(0.008f, 0.003f, 0.008f), Gold);
            }
            if (tobacco)
                for (int i = 0; i < 14; i++)
                    Box("Tütün", g, new Vector3(0.08f + (i % 4) * 0.012f, 0.002f, -0.03f + (i / 4) * 0.015f), new Vector3(0.018f, 0.002f, 0.004f), M.Get("clue_tobacco", new Color(0.35f, 0.2f, 0.08f), 0.1f), new Vector3(0, i * 37, 0), false);
            else
            {
                bool gold = Has(n, "altın", "rüşvet"), foreign = Has(n, "yabancı", "gümüş");
                int count = coinsOnly ? 7 : 6;
                for (int i = 0; i < count; i++)
                {
                    bool stack = i < 4;
                    var p = stack ? new Vector3(0.085f, 0.002f + i * 0.0035f, -0.02f) : new Vector3(0.06f + (i - 4) * 0.03f, 0.002f, 0.03f + (i % 2) * 0.01f);
                    Cyl("Sikke", g, p, new Vector3(0.026f, 0.0017f, 0.026f), gold ? Gold : foreign ? Silver : (i % 2 == 0 ? Silver : Brass), stack ? null : (Vector3?)new Vector3(4, 0, 6), i == 0);
                }
                if (foreign) { Cyl("YabancıSikke", g, new Vector3(0.0f, 0.003f, -0.05f), new Vector3(0.036f, 0.0025f, 0.036f), Silver); Sphere("Profil", g, new Vector3(0.0f, 0.0045f, -0.05f), new Vector3(0.014f, 0.001f, 0.018f), M.Get("clue_silverdark", new Color(0.5f, 0.5f, 0.52f), 0.7f, 0.9f)); }
            }
            if (Has(n, "saçma")) for (int i = 0; i < 12; i++) Sphere("Saçma", g, new Vector3(0.07f + (i % 4) * 0.008f, 0.003f, -0.02f + (i / 4) * 0.008f), Vector3.one * 0.006f, M.Get("clue_lead", new Color(0.3f, 0.3f, 0.32f), 0.5f, 0.8f));
        }

        // ================================================================== ÇİZME
        static void BuildBootV(Transform t, string name, int seed)
        {
            string n = L(name);
            if (Has(n, "kalıb", "kalıp")) { ShoeLast(t); return; }
            bool child = Has(n, "çocuk");
            bool tall = Has(n, "çizme") && !child;
            var leather = Has(n, "jandarma", "siyah") ? M.Get("clue_bootblack", new Color(0.05f, 0.045f, 0.045f), 0.55f, 0f, M.NoiseTexture) : M.Get("clue_bootbrown", new Color(0.26f, 0.15f, 0.08f), 0.4f, 0f, M.NoiseTexture);
            float s = child ? 0.65f : 1f;
            var g = Group("Çizme", t, Vector3.zero, -25f).transform;
            g.localScale = Vector3.one * s;
            Box("Taban", g, new Vector3(0, 0.008f, 0.02f), new Vector3(0.095f, 0.016f, 0.27f), DarkWood);
            Box("Topuk", g, new Vector3(0, 0.022f, -0.09f), new Vector3(0.08f, 0.03f, 0.07f), DarkWood);
            Sphere("Burun", g, new Vector3(0, 0.035f, 0.11f), new Vector3(0.092f, 0.055f, 0.08f), leather);
            Box("Saya", g, new Vector3(0, 0.045f, 0.04f), new Vector3(0.09f, 0.06f, 0.12f), leather);
            Box("Dil", g, new Vector3(0, 0.08f, 0.04f), new Vector3(0.05f, 0.02f, 0.08f), leather, new Vector3(-25, 0, 0), false);
            float shaft = tall ? 0.16f : 0.06f;
            Cyl("Konç", g, new Vector3(0, 0.07f + shaft, -0.05f), new Vector3(0.088f, shaft, 0.095f), leather);
            Cyl("KonçAğzı", g, new Vector3(0, 0.07f + shaft * 2, -0.05f), new Vector3(0.092f, 0.006f, 0.099f), leather, null, false);
            Cyl("KonçİçI", g, new Vector3(0, 0.072f + shaft * 2, -0.05f), new Vector3(0.078f, 0.004f, 0.085f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), null, false);
            if (!tall) for (int i = 0; i < 4; i++) Box("Bağcık", g, new Vector3(0, 0.08f + i * 0.004f, 0.08f - i * 0.022f), new Vector3(0.06f, 0.003f, 0.004f), M.Get("clue_lace", new Color(0.15f, 0.12f, 0.1f), 0.1f), null, false);
            if (Has(n, "çamur", "ıslak") || !child) SplatQuad("Çamur", g, M.Splatter(new Color(0.16f, 0.11f, 0.06f), seed, 0.5f)).transform.localPosition = new Vector3(0.048f, 0.03f, 0.08f);
            foreach (Transform c in g) if (c.name == "Çamur") { c.localRotation = Quaternion.Euler(0, -90, 0); c.localScale = Vector3.one * 0.09f; }
        }

        static void ShoeLast(Transform t)
        {
            var g = Group("AyakkabıKalıbı", t, Vector3.zero, -20f).transform;
            var wood = M.Wood(new Color(0.55f, 0.4f, 0.24f));
            Sphere("Burun", g, new Vector3(0, 0.035f, 0.08f), new Vector3(0.085f, 0.06f, 0.12f), wood, true);
            Capsule("Gövde", g, new Vector3(0, 0.045f, -0.02f), new Vector3(0.085f, 0.1f, 0.08f), wood).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Box("Topuk", g, new Vector3(0, 0.05f, -0.1f), new Vector3(0.075f, 0.09f, 0.05f), wood);
            Cyl("Delik", g, new Vector3(0, 0.096f, -0.06f), new Vector3(0.014f, 0.002f, 0.014f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), null, false);
            Box("Numara", g, new Vector3(0.043f, 0.05f, -0.03f), new Vector3(0.001f, 0.01f, 0.025f), Ink, null, false);
        }

        // ================================================================== KİLİT
        static void BuildPadlock(Transform t, string name)
        {
            string n = L(name);
            bool broken = Has(n, "kırık", "kırılmadan", "açılmış", "sökülmüş");
            var g = Group("AsmaKilit", t, new Vector3(0, 0.01f, 0), 25f).transform;
            var body = Has(n, "pirinç") ? Brass : M.Get("clue_lockiron", new Color(0.2f, 0.19f, 0.18f), 0.5f, 0.85f, M.NoiseTexture);
            float big = Has(n, "ağır", "bent", "sandık") ? 1.3f : 1f;
            g.localScale = Vector3.one * big;
            Box("Gövde", g, new Vector3(0, 0, 0), new Vector3(0.06f, 0.02f, 0.07f), body);
            Cyl("AltYuvarlak", g, new Vector3(0, 0, -0.035f), new Vector3(0.06f, 0.01f, 0.03f), body, null, false);
            Box("AnahtarDeliği", g, new Vector3(0, 0.0105f, -0.025f), new Vector3(0.005f, 0.001f, 0.014f), Ink, null, false);
            Cyl("DelikÜst", g, new Vector3(0, 0.0105f, -0.017f), new Vector3(0.009f, 0.001f, 0.009f), Ink, null, false);
            var shackle = Group("Halka", g, new Vector3(0, 0, broken ? 0.05f : 0.035f), broken ? 25f : 0f).transform;
            for (int i = 0; i <= 10; i++)
            {
                float a = i / 10f * Mathf.PI;
                Cyl("Kanca", shackle, new Vector3(Mathf.Cos(a) * 0.022f, 0, Mathf.Sin(a) * 0.03f), new Vector3(0.009f, 0.006f, 0.009f), Steel, null, i == 0);
            }
            if (broken) Box("Kırık", g, new Vector3(0.03f, 0, 0.06f), new Vector3(0.008f, 0.008f, 0.02f), Steel, new Vector3(0, 40, 0), false);
            Lines(g, 0, 0.02f, 0.03f, 0.006f, 2, 0.0105f, 3, M.Get("clue_engrave", new Color(0.4f, 0.4f, 0.42f), 0.6f, 0.9f));
        }

        // ================================================================== TAŞ / OKEY / YAZILI
        static void BuildStoneV(Transform t, string name, int seed)
        {
            string n = L(name);
            if (Has(n, "okey"))
            {
                // Okey taşı: fildişi tonlu bakalit taş, rakam ve küçük ay noktası; işaretliyse kenarda tırnak izi
                var g = Group("OkeyTaşı", t, new Vector3(0, 0.0f, 0), 15f).transform;
                Box("Taş", g, new Vector3(0, 0.019f, 0), new Vector3(0.026f, 0.038f, 0.012f), Ivory);
                var c = Red("okey_red", new Color(0.65f, 0.08f, 0.06f));
                Box("Rakam", g, new Vector3(0, 0.026f, -0.0062f), new Vector3(0.012f, 0.014f, 0.0006f), c, null, false);
                Cyl("Nokta", g, new Vector3(0, 0.012f, -0.0062f), new Vector3(0.006f, 0.0006f, 0.006f), c, new Vector3(90, 0, 0), false);
                if (Has(n, "işaret")) Box("Çentik", g, new Vector3(0.0125f, 0.034f, 0), new Vector3(0.002f, 0.004f, 0.006f), Ink, null, false);
                for (int i = 0; i < 3; i++) Box("Istaka", g, new Vector3(0.05f + i * 0.004f, 0.006f, 0.0f), new Vector3(0.002f, 0.012f, 0.1f), Wood, null, false);
                return;
            }
            BuildStone(t, seed);
            var root = t.Find("Taş");
            if (root == null) return;
            if (Has(n, "yazılı", "isimleri"))
                for (int i = 0; i < 5; i++) Box("Kazıma", root, new Vector3(-0.04f + i * 0.02f, 0.101f, 0.0f), new Vector3(0.012f, 0.002f, 0.004f), Ink, new Vector3(0, i * 25, 0), false);
        }

        // ================================================================== TAHTA / KÜTÜK / OYUNCAK / BASTON
        static void BuildPlankV(Transform t, string name, int seed)
        {
            string n = L(name);
            if (Has(n, "kütüğ", "kütük")) { Log(t, n); return; }
            if (Has(n, "oyuncak at", "tahta at") || n.EndsWith(" at")) { ToyHorse(t); return; }
            if (Has(n, "oyun araba", "oyuncak araba")) { ToyCart(t); return; }
            if (Has(n, "baston")) { Cane(t, n); return; }
            if (Has(n, "kabuk", "harf", "oyulmuş")) { BarkPiece(t, n, seed); return; }
            if (Has(n, "levha", "tahtası")) { SignBoard(t, n, seed); return; }
            BuildPlank(t);
        }

        static void Log(Transform t, string n)
        {
            var g = Group("Kütük", t, new Vector3(0, 0.07f, 0), 20f).transform;
            Cyl("Gövde", g, Vector3.zero, new Vector3(0.14f, 0.2f, 0.14f), Bark, new Vector3(0, 0, 90));
            Cyl("KesikYüz", g, new Vector3(0.201f, 0, 0), new Vector3(0.13f, 0.002f, 0.13f), M.Get("clue_endgrain", new Color(0.62f, 0.48f, 0.3f), 0.15f, 0f, M.NoiseTexture), new Vector3(0, 0, 90), false);
            for (int i = 1; i < 5; i++) Cyl("Halka", g, new Vector3(0.2025f, 0, 0), new Vector3(0.13f - i * 0.024f, 0.0008f, 0.13f - i * 0.024f), M.Get("clue_ring" + (i % 2), i % 2 == 0 ? new Color(0.5f, 0.36f, 0.22f) : new Color(0.6f, 0.46f, 0.28f), 0.15f), new Vector3(0, 0, 90), false);
            if (Has(n, "yontul")) for (int i = 0; i < 4; i++) Box("Yontu", g, new Vector3(-0.1f + i * 0.05f, 0.065f, 0.01f), new Vector3(0.04f, 0.004f, 0.05f), M.Get("clue_endgrain", new Color(0.62f, 0.48f, 0.3f), 0.15f, 0f, M.NoiseTexture), new Vector3(0, 0, 20), false);
        }

        static void ToyHorse(Transform t)
        {
            var g = Group("OyuncakAt", t, Vector3.zero, 30f).transform;
            var w = M.Wood(new Color(0.55f, 0.38f, 0.22f));
            var paint = Red("toy_paint", new Color(0.55f, 0.12f, 0.08f));
            Capsule("Gövde", g, new Vector3(0, 0.09f, 0), new Vector3(0.06f, 0.08f, 0.06f), w).transform.localRotation = Quaternion.Euler(90, 0, 0);
            Box("Boyun", g, new Vector3(0, 0.13f, 0.07f), new Vector3(0.035f, 0.08f, 0.04f), w, new Vector3(-30, 0, 0));
            Box("Baş", g, new Vector3(0, 0.17f, 0.1f), new Vector3(0.035f, 0.035f, 0.07f), w);
            foreach (var x in new[] { -0.02f, 0.02f }) foreach (var z in new[] { -0.05f, 0.05f }) Cyl("Bacak", g, new Vector3(x, 0.03f, z), new Vector3(0.016f, 0.03f, 0.016f), w, null, false);
            Box("Eyer", g, new Vector3(0, 0.125f, 0), new Vector3(0.062f, 0.01f, 0.05f), paint, null, false);
            Box("Yele", g, new Vector3(0, 0.17f, 0.06f), new Vector3(0.01f, 0.05f, 0.03f), Ink, new Vector3(-30, 0, 0), false);
            Box("Kaide", g, new Vector3(0, 0.004f, 0), new Vector3(0.06f, 0.008f, 0.16f), w);
        }

        static void ToyCart(Transform t)
        {
            var g = Group("OyuncakAraba", t, Vector3.zero, 20f).transform;
            var w = M.Wood(new Color(0.55f, 0.38f, 0.22f));
            Box("Kasa", g, new Vector3(0, 0.05f, 0), new Vector3(0.1f, 0.04f, 0.16f), w);
            foreach (var x in new[] { -0.055f, 0.055f }) foreach (var z in new[] { -0.05f, 0.05f }) Cyl("Teker", g, new Vector3(x, 0.025f, z), new Vector3(0.05f, 0.006f, 0.05f), DarkWood, new Vector3(0, 0, 90), false);
            Box("Ok", g, new Vector3(0, 0.03f, 0.13f), new Vector3(0.008f, 0.008f, 0.1f), w, null, false);
            Box("Boya", g, new Vector3(0, 0.071f, 0), new Vector3(0.09f, 0.002f, 0.15f), Red("toy_paint", new Color(0.55f, 0.12f, 0.08f)), null, false);
        }

        static void Cane(Transform t, string n)
        {
            var g = Group("Baston", t, new Vector3(0, 0.015f, 0), 25f).transform;
            var w = Has(n, "meşe") ? M.Wood(new Color(0.32f, 0.2f, 0.11f)) : DarkWood;
            Cyl("Gövde", g, new Vector3(0, 0, 0), new Vector3(0.024f, 0.42f, 0.024f), w, new Vector3(90, 0, 0));
            for (int i = 0; i <= 8; i++) { float a = i / 8f * Mathf.PI; Cyl("Sap", g, new Vector3(Mathf.Sin(a) * 0.045f, 0, 0.42f + (1 - Mathf.Cos(a)) * 0.04f), new Vector3(0.026f, 0.012f, 0.026f), w, new Vector3(90, 0, 0), false); }
            Cyl("Yüksük", g, new Vector3(0, 0, -0.42f), new Vector3(0.027f, 0.015f, 0.027f), Brass, new Vector3(90, 0, 0), false);
            Cyl("Bilezik", g, new Vector3(0, 0, 0.4f), new Vector3(0.028f, 0.008f, 0.028f), Brass, new Vector3(90, 0, 0), false);
        }

        static void BarkPiece(Transform t, string n, int seed)
        {
            var g = Group("Kabuk", t, new Vector3(0, 0.01f, 0), (seed * 9) % 40).transform;
            for (int i = 0; i < 5; i++) Box("Parça", g, new Vector3(0, Mathf.Sin(i / 4f * Mathf.PI) * 0.025f, -0.1f + i * 0.05f), new Vector3(0.16f, 0.012f, 0.052f), Bark, new Vector3((i - 2) * 12f, 0, 0));
            var inner = M.Get("clue_innerbark", new Color(0.62f, 0.5f, 0.32f), 0.15f, 0f, M.NoiseTexture);
            if (Has(n, "harf", "oyulmuş"))
                for (int i = 0; i < 4; i++) { Box("HarfD", g, new Vector3(-0.05f + i * 0.035f, 0.036f, 0.0f), new Vector3(0.006f, 0.004f, 0.04f), inner, null, false); Box("HarfY", g, new Vector3(-0.042f + i * 0.035f, 0.036f, 0.015f), new Vector3(0.018f, 0.004f, 0.006f), inner, null, false); }
        }

        static void SignBoard(Transform t, string n, int seed)
        {
            var g = Group("Levha", t, new Vector3(0, 0.012f, 0), (seed * 7) % 30).transform;
            Box("Tahta", g, Vector3.zero, new Vector3(0.36f, 0.022f, 0.12f), M.Wood(new Color(0.4f, 0.28f, 0.16f)));
            Box("Boya", g, new Vector3(0, 0.0115f, 0), new Vector3(0.33f, 0.001f, 0.1f), M.Get("clue_signpaint", new Color(0.16f, 0.22f, 0.18f), 0.3f), null, false);
            for (int i = 0; i < 6; i++) Box("Harf", g, new Vector3(-0.12f + i * 0.048f, 0.0122f, 0), new Vector3(0.026f, 0.001f, 0.05f), M.Get("clue_signletter", new Color(0.78f, 0.68f, 0.42f), 0.3f), null, false);
            foreach (var x in new[] { -0.165f, 0.165f }) Cyl("Çivi", g, new Vector3(x, 0.013f, 0), new Vector3(0.008f, 0.004f, 0.008f), Rust, null, false);
            if (Has(n, "eğelenmiş", "silinmiş", "kazınmış")) Box("Kazıntı", g, new Vector3(0.03f, 0.0125f, 0), new Vector3(0.12f, 0.001f, 0.06f), M.Get("clue_rawwood", new Color(0.6f, 0.46f, 0.28f), 0.15f, 0f, M.NoiseTexture), null, false);
        }
    }
}
