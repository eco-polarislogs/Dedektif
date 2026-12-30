using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// 1887 tabelaları. Kural: yalnızca girilebilen dükkânın tabelası olur ve her dükkânınki kendine özgüdür
    /// (alın panosu, kemerli pano, duvara boyalı yazı ya da duvardan dik çıkan asma tabela + zanaat simgesi).
    /// Resmî yapılarda kapı yanında küçük levha, evlerde köşede emaye sokak numarası; girilemeyen binalarda yazı yok.
    /// Yazı panoya sığdırılır (FitText), boya parlamaz; fener ışığı kısıktır.
    /// </summary>
    public static class SignMaker
    {
        public enum Kind { None, Shop, Plaque, HouseNumber }

        /// <summary>Karaorman gibi tabelasız yerlerde kapatılır.</summary>
        public static bool Off;

        static readonly string[] Shops =
        {
            "bakkal", "eczane", "kahvehane", "kasap", "terzi", "oduncu", "manav", "demirci", "ayakkabici", "kundura", "hekim", "tutuncu", "sahaf",
            "aktar", "firin", "han", "hamam", "tupcu", "gazyagci", "hurdaci", "dokumahane", "tabakhane", "sinema", "berber", "saatci", "iskele_ambari",
        };
        static readonly string[] Official = { "muhtar", "muhtarlik", "karakol", "jandarma_karakolu", "mektep", "postane", "telgrafhane" };

        public static Kind KindFor(BuildingDef def)
        {
            if (Off || def == null) return Kind.None;
            string k = def.Key ?? "";
            bool home = k.Contains("evi") || k.StartsWith("ev_") || k.Contains("konag") || k.Contains("kulube") || k == "kasabali";
            if (home) return Kind.HouseNumber;
            if (!def.Enterable) return Kind.None;
            foreach (var o in Official) if (k == o) return Kind.Plaque;
            foreach (var s in Shops) if (k == s || k.StartsWith(s)) return Kind.Shop;
            return Kind.None;
        }

        static int H(string s) { int h = 17; foreach (var c in s ?? "") h = h * 31 + c; return Mathf.Abs(h); }

        // Tabela renkleri: koyu zemin + soluk boya (yeşil/altın, bordo/krem, siyah/altın, lacivert/krem, ahşap/koyu)
        static readonly (Color board, Color paint)[] Palettes =
        {
            (new Color(0.07f, 0.16f, 0.11f), new Color(0.6f, 0.48f, 0.24f)),
            (new Color(0.28f, 0.07f, 0.06f), new Color(0.58f, 0.53f, 0.42f)),
            (new Color(0.05f, 0.05f, 0.05f), new Color(0.56f, 0.44f, 0.22f)),
            (new Color(0.07f, 0.1f, 0.2f), new Color(0.57f, 0.54f, 0.45f)),
            (new Color(0.42f, 0.3f, 0.17f), new Color(0.12f, 0.08f, 0.05f)),
        };

        /// <summary>Dükkân tabelası. pos: cephe önünde tabela merkezi; facadeWidth: ön cephe genişliği.</summary>
        public static void Shop(Transform t, Vector3 pos, string text, float facadeWidth, string key)
        {
            if (string.IsNullOrEmpty(text)) return;
            int h = H(key);
            var pal = Palettes[h % Palettes.Length];
            var board = M.Get("signboard_" + h % Palettes.Length, pal.board, 0.3f, 0f, M.WoodTexture);
            var frame = M.Wood(new Color(0.16f, 0.1f, 0.06f));
            var iron = M.Get("iron", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.7f);
            string label = text.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            int style = (h / 7) % 4;
            float w = Mathf.Clamp(0.55f + label.Length * 0.22f, 1.6f, facadeWidth - 0.8f);
            var g = Group("Tabela", t, pos).transform;
            switch (style)
            {
                case 0: // alın panosu: profilli çerçeve, iki küçük kuğu boynu fener
                    Box("Pano", g, Vector3.zero, new Vector3(w, 0.62f, 0.06f), board, null, false);
                    Box("ÇerçeveÜst", g, new Vector3(0, 0.34f, -0.01f), new Vector3(w + 0.12f, 0.07f, 0.09f), frame, null, false);
                    Box("ÇerçeveAlt", g, new Vector3(0, -0.34f, -0.01f), new Vector3(w + 0.12f, 0.07f, 0.09f), frame, null, false);
                    Box("İçÇizgi", g, new Vector3(0, 0, -0.032f), new Vector3(w - 0.12f, 0.5f, 0.004f), M.Get("signline_" + h % Palettes.Length, pal.paint * 0.6f, 0.2f), null, false);
                    Box("İçZemin", g, new Vector3(0, 0, -0.034f), new Vector3(w - 0.16f, 0.46f, 0.004f), board, null, false);
                    SignText("Yazı", g, new Vector3(0, 0, -0.04f), label, pal.paint, w - 0.34f, 0.3f);
                    foreach (var x in new[] { -w * 0.32f, w * 0.32f }) GooseLamp(g, new Vector3(x, 0.4f, 0f), iron);
                    break;
                case 1: // kemerli pano, yaldızlı harf
                    Box("Pano", g, new Vector3(0, -0.05f, 0), new Vector3(w, 0.55f, 0.06f), board, null, false);
                    Cyl("Kemer", g, new Vector3(0, 0.22f, 0), new Vector3(w, 0.03f, 0.4f), board, new Vector3(90, 0, 0), false);
                    Box("Kenar", g, new Vector3(0, -0.35f, -0.01f), new Vector3(w + 0.1f, 0.06f, 0.08f), frame, null, false);
                    SignText("Yazı", g, new Vector3(0, -0.04f, -0.04f), label, new Color(0.58f, 0.45f, 0.2f), w - 0.3f, 0.3f);
                    GooseLamp(g, new Vector3(0, 0.55f, 0f), iron);
                    break;
                case 2: // duvara doğrudan boyanmış, solmuş yazı ve çerçeve çizgisi
                {
                    var faded = M.Get("wallpaint_faded", new Color(0.5f, 0.47f, 0.4f), 0.05f);
                    Box("BoyaÇizgiÜst", g, new Vector3(0, 0.3f, 0.01f), new Vector3(w, 0.025f, 0.004f), faded, null, false);
                    Box("BoyaÇizgiAlt", g, new Vector3(0, -0.3f, 0.01f), new Vector3(w, 0.025f, 0.004f), faded, null, false);
                    SignText("Yazı", g, new Vector3(0, 0, 0.005f), label, new Color(0.48f, 0.45f, 0.38f), w - 0.2f, 0.36f, 0f, FontStyle.Normal);
                    break;
                }
                default: // duvardan dik çıkan asma tabela (iki yüzü yazılı), dövme demir kol
                {
                    float bw = Mathf.Clamp(0.45f + label.Length * 0.09f, 0.9f, 1.5f);
                    var arm = Group("AsmaKol", g, new Vector3(facadeWidth * 0.5f - 0.35f - pos.x, 0.35f, 0f), 0f).transform;
                    Box("Kol", arm, new Vector3(0, 0.3f, -0.5f), new Vector3(0.04f, 0.04f, 1.0f), iron, null, false);
                    Box("Payanda", arm, new Vector3(0, 0.05f, -0.25f), new Vector3(0.03f, 0.03f, 0.62f), iron, new Vector3(-40, 0, 0), false);
                    var sign = Group("AsmaTabela", arm, new Vector3(0, -0.1f, -0.6f), 90f).transform;
                    foreach (var z in new[] { -0.32f, 0.32f })
                        Cyl("Zincir", sign, new Vector3(z, 0.32f, 0), new Vector3(0.012f, 0.09f, 0.012f), iron, null, false);
                    Box("Pano", sign, Vector3.zero, new Vector3(bw, 0.5f, 0.05f), board, null, false);
                    Box("Kenar", sign, new Vector3(0, 0, 0), new Vector3(bw + 0.06f, 0.56f, 0.035f), frame, null, false);
                    SignText("Yazı", sign, new Vector3(0, 0, -0.03f), label, pal.paint, bw - 0.14f, 0.24f);
                    SignText("YazıArka", sign, new Vector3(0, 0, 0.03f), label, pal.paint, bw - 0.14f, 0.24f, 180f);
                    Emblem(sign, new Vector3(0, 0.5f, 0), key);
                    break;
                }
            }
            if (style != 3) Emblem(g, new Vector3(w * 0.5f + 0.35f, -0.1f, -0.12f), key);
        }

        /// <summary>Kuğu boynu duvar feneri: kısık, sıcak; tabelayı yukarıdan aydınlatır.</summary>
        static void GooseLamp(Transform g, Vector3 at, Material iron)
        {
            var l = Group("KuğuFener", g, at).transform;
            Box("Boyun", l, new Vector3(0, 0.06f, -0.14f), new Vector3(0.025f, 0.025f, 0.28f), iron, new Vector3(-20, 0, 0), false);
            Prism("Siper", l, new Vector3(0, 0.1f, -0.3f), new Vector3(0.16f, 0.06f, 0.12f), iron);
            Box("Alev", l, new Vector3(0, 0.05f, -0.3f), new Vector3(0.06f, 0.05f, 0.06f), M.Emissive("goose_flame", new Color(1f, 0.66f, 0.32f), 1.1f), null, false);
            var light = PointLight("TabelaIşığı", l, new Vector3(0, -0.1f, -0.45f), new Color(1f, 0.7f, 0.42f), 0.7f, 2.6f);
            l.gameObject.AddComponent<LightFlicker>().Init(light, 0.08f);
        }

        /// <summary>Zanaat simgesi (boyalı ahşap ya da dövme demir, parlamaz).</summary>
        public static void Emblem(Transform g, Vector3 at, string key)
        {
            var e = Group("Simge", g, at).transform;
            var iron = M.Get("iron", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.7f);
            var brass = M.Get("brass_dull", new Color(0.5f, 0.38f, 0.16f), 0.55f, 0.8f);
            switch (key)
            {
                case "kasap":
                    ProcMesh.Place("But", e, new Vector3(0, 0.2f, 0), new Vector3(0, 0, 180), Vector3.one * 0.7f, ProcMesh.Ham(), M.Get("sign_meat_paint", new Color(0.38f, 0.1f, 0.08f), 0.35f));
                    break;
                case "terzi":
                    for (int s = -1; s <= 1; s += 2)
                    {
                        Box("MakasAğzı", e, new Vector3(s * 0.04f, 0.05f, 0), new Vector3(0.025f, 0.3f, 0.01f), brass, new Vector3(0, 0, s * 18f), false);
                        ProcMesh.Place("MakasHalkası", e, new Vector3(s * 0.07f, -0.14f, 0), Vector3.zero, Vector3.one, ProcMesh.Torus(0.045f, 0.01f), brass);
                    }
                    break;
                case "eczane":
                    ProcMesh.Place("Havan", e, new Vector3(0, -0.1f, 0), Vector3.zero, Vector3.one * 0.9f,
                        ProcMesh.Lathe("havan", new[] { new Vector2(0f, 0f), new Vector2(0.1f, 0f), new Vector2(0.12f, 0.05f), new Vector2(0.14f, 0.16f), new Vector2(0.12f, 0.17f), new Vector2(0.1f, 0.06f), new Vector2(0f, 0.05f) }), brass);
                    Cyl("Tokmak", e, new Vector3(0.05f, 0.08f, 0), new Vector3(0.025f, 0.12f, 0.025f), brass, new Vector3(0, 0, -25), false);
                    break;
                case "kahvehane":
                    ProcMesh.Place("Cezve", e, new Vector3(0, -0.12f, 0), Vector3.zero, Vector3.one * 1.4f,
                        ProcMesh.Lathe("cezve", new[] { new Vector2(0f, 0f), new Vector2(0.06f, 0f), new Vector2(0.065f, 0.05f), new Vector2(0.045f, 0.11f), new Vector2(0.055f, 0.14f), new Vector2(0f, 0.14f) }), M.Get("copper", new Color(0.55f, 0.28f, 0.14f), 0.6f, 0.8f));
                    Box("Sap", e, new Vector3(0.14f, 0.02f, 0), new Vector3(0.18f, 0.02f, 0.02f), iron, new Vector3(0, 0, 20), false);
                    break;
                case "demirci":
                    ProcMesh.Place("Nal", e, Vector3.zero, Vector3.zero, new Vector3(1f, 1.2f, 1f), ProcMesh.Torus(0.11f, 0.022f), iron);
                    break;
                case "firin":
                    ProcMesh.Place("Somun", e, new Vector3(0, -0.05f, 0), new Vector3(0, 0, 90), new Vector3(1f, 1f, 0.7f),
                        ProcMesh.Lathe("somun", new[] { new Vector2(0f, -0.16f), new Vector2(0.06f, -0.15f), new Vector2(0.09f, -0.05f), new Vector2(0.09f, 0.05f), new Vector2(0.06f, 0.15f), new Vector2(0f, 0.16f) }), M.Get("crust", new Color(0.55f, 0.33f, 0.14f), 0.35f));
                    break;
                case "aktar":
                    ProcMesh.Place("OtDemeti", e, new Vector3(0, 0.15f, 0), Vector3.zero, Vector3.one * 1.3f, ProcMesh.HerbBundle(1), M.Get("herb_dry", new Color(0.34f, 0.32f, 0.16f), 0.05f));
                    break;
                case "bakkal":
                case "manav":
                    ProcMesh.Place("Çuval", e, new Vector3(0, -0.25f, 0), Vector3.zero, Vector3.one * 0.55f, ProcMesh.Sack(2), M.Get("burlap", new Color(0.55f, 0.45f, 0.3f), 0.05f, 0f, M.NoiseTexture));
                    break;
                case "ayakkabici":
                case "kundura":
                    Box("Konç", e, new Vector3(0, 0.08f, 0), new Vector3(0.09f, 0.3f, 0.16f), M.Get("leather", new Color(0.3f, 0.15f, 0.08f), 0.6f), null, false);
                    Box("Ayak", e, new Vector3(0, -0.07f, -0.1f), new Vector3(0.09f, 0.1f, 0.3f), M.Get("leather", new Color(0.3f, 0.15f, 0.08f), 0.6f), null, false);
                    break;
                case "berber":
                case "saatci":
                    ProcMesh.Place("Halka", e, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.Torus(0.12f, 0.015f), brass);
                    break;
                default:
                    Object.Destroy(e.gameObject);
                    break;
            }
        }

        /// <summary>Resmî yapı: kapı yanında küçük pirinç çerçeveli levha.</summary>
        public static void Plaque(Transform t, Vector3 pos, string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            var g = Group("Levha", t, pos).transform;
            Box("Çerçeve", g, Vector3.zero, new Vector3(1.0f, 0.46f, 0.04f), M.Get("brass_dull", new Color(0.5f, 0.38f, 0.16f), 0.55f, 0.8f), null, false);
            Box("Zemin", g, new Vector3(0, 0, -0.022f), new Vector3(0.9f, 0.36f, 0.005f), M.Get("plaque_black", new Color(0.04f, 0.04f, 0.045f), 0.5f), null, false);
            SignText("Yazı", g, new Vector3(0, 0, -0.027f), text.ToUpper(new System.Globalization.CultureInfo("tr-TR")), new Color(0.55f, 0.45f, 0.24f), 0.8f, 0.16f);
        }

        /// <summary>Ev köşesinde mavi emaye sokak levhası: "No 12" (1880'lerde İstanbul'da ve taşrada yaygınlaşan numaralandırma).</summary>
        public static void HouseNumber(Transform t, Vector3 pos, string key)
        {
            int no = 1 + H(key) % 48;
            var g = Group("KapıNumarası", t, pos).transform;
            Box("Emaye", g, Vector3.zero, new Vector3(0.3f, 0.2f, 0.015f), M.Get("enamel_blue", new Color(0.06f, 0.12f, 0.3f), 0.75f), null, false);
            Box("Kenar", g, new Vector3(0, 0, 0.004f), new Vector3(0.33f, 0.23f, 0.01f), M.Get("enamel_white", new Color(0.62f, 0.62f, 0.6f), 0.7f), null, false);
            SignText("No", g, new Vector3(0, 0, -0.01f), "No " + no, new Color(0.6f, 0.6f, 0.58f), 0.24f, 0.1f);
        }
    }
}
