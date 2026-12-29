using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Delillerin gerçek boyutlu, ayrıntılı 3D modelleri (hepsi koddan). Delilin adından türü seçilir:
    /// kanca, kazma, kürek, bıçak, çekiç, fener, şamdan, şişe, mektup (mum mühürlü), defter (açık sayfa, kurdele),
    /// kâğıt / tapu / harita, halat, çizme, kumaş, anahtar, kese ve sikke, gözlük, düğme, makara, taş, tahta, mühür, sandık, ot demeti, tarak, kemik, iz kalıbı.
    /// Ölçüler metre: oda sehpasında, delil fotoğrafında ve 3D inceleme masasında aynı model kullanılır.
    /// Model merkezi tabanın ortasıdır (y = 0 masanın yüzeyi).
    /// </summary>
    public static partial class ClueModels
    {
        static Material Steel => M.Get("clue_steel", new Color(0.62f, 0.63f, 0.66f), 0.78f, 0.9f, M.NoiseTexture);
        static Material Rust => M.Get("clue_rust", new Color(0.34f, 0.19f, 0.11f), 0.22f, 0.55f, M.NoiseTexture);
        static Material Iron => M.Get("clue_iron", new Color(0.16f, 0.16f, 0.17f), 0.45f, 0.85f, M.NoiseTexture);
        static Material Brass => M.Get("clue_brass", new Color(0.72f, 0.55f, 0.24f), 0.7f, 0.95f, M.NoiseTexture);
        static Material Silver => M.Get("clue_silver", new Color(0.78f, 0.78f, 0.8f), 0.85f, 0.95f, M.NoiseTexture);
        static Material Wood => M.Wood(new Color(0.42f, 0.29f, 0.17f));
        static Material DarkWood => M.Wood(new Color(0.22f, 0.15f, 0.1f));
        static Material Leather => M.Get("clue_leather", new Color(0.24f, 0.14f, 0.08f), 0.32f, 0f, M.NoiseTexture);
        static Material Paper => M.Get("clue_paper", new Color(0.86f, 0.8f, 0.66f), 0.08f, 0f, M.NoiseTexture);
        static Material OldPaper => M.Get("clue_oldpaper", new Color(0.72f, 0.64f, 0.48f), 0.06f, 0f, M.NoiseTexture);
        static Material Ink => M.Get("clue_ink", new Color(0.08f, 0.07f, 0.09f), 0.2f);
        static Material Wax => M.Get("clue_wax", new Color(0.55f, 0.05f, 0.05f), 0.55f);
        static Material Cloth(Color c) => M.Get("clue_cloth_" + ColorUtility.ToHtmlStringRGB(c), c, 0.05f, 0f, ProceduralTextures.Weave);
        static Material Rope => M.Get("clue_rope", new Color(0.6f, 0.5f, 0.32f), 0.05f, 0f, ProceduralTextures.Weave);
        static Material Glass => M.Get("clue_glass", new Color(0.32f, 0.42f, 0.36f), 0.95f, 0.1f);
        static Material Stone => M.Get("clue_stone", new Color(0.42f, 0.4f, 0.37f), 0.12f, 0f, M.NoiseTexture);
        static Material Mud => M.Get("clue_mud", new Color(0.2f, 0.14f, 0.09f), 0.35f, 0f, M.NoiseTexture);
        static Material Blood => M.Get("clue_blood_dry", new Color(0.26f, 0.02f, 0.02f), 0.5f);
        static Material Bone => M.Get("clue_bone", new Color(0.82f, 0.78f, 0.68f), 0.2f, 0f, M.NoiseTexture);
        static Material Herb => M.Get("clue_herb", new Color(0.3f, 0.36f, 0.18f), 0.1f, 0f, M.NoiseTexture);
        static Material Red(string k, Color c) => M.Get("clue_c_" + k, c, 0.2f);

        public enum Kind { Blade, Hook, Pick, Shovel, Hammer, Lantern, Candlestick, Bottle, Letter, Ledger, Sheet, Rope, Boot, Cloth, Key, Purse, Glasses, Button, Spool, Stone, Plank, Seal, Box, Herbs, Comb, Bone, Print, Whip, Cup, Badge, Gun, Bar, Beads, Smoke, Fruit, Stain, Shard }

        // Kelime kökü → tür. Kök kelimenin başına bakar (mektup/mektubu, bıçak/bıçağı); '=' ile başlayan tam kelimedir.
        // Sıra önemli: aynı kelimeye uyan ilk kayıt kazanır (fişeklik silahtan, kamçı bıçaktan önce).
        static readonly (string stem, Kind kind)[] Stems =
        {
            ("=fişeklik", Kind.Purse), ("kırbaç", Kind.Whip), ("kamçı", Kind.Whip),
            ("tüfe", Kind.Gun), ("altıpatlar", Kind.Gun), ("tabanca", Kind.Gun), ("revolver", Kind.Gun), ("kovan", Kind.Gun), ("fişek", Kind.Gun), ("dipçi", Kind.Gun),
            ("kanca", Kind.Hook), ("kazma", Kind.Pick), ("kürek", Kind.Shovel), ("küreğ", Kind.Shovel),
            ("çekiç", Kind.Hammer), ("çekic", Kind.Hammer), ("tokmak", Kind.Hammer), ("havan", Kind.Hammer), ("=örs", Kind.Hammer), ("örsün", Kind.Hammer),
            ("levye", Kind.Bar), ("sürgü", Kind.Bar), ("=demir", Kind.Bar), ("=demiri", Kind.Bar), ("çivi", Kind.Bar), ("vana", Kind.Bar), ("=nal", Kind.Bar), ("=nalı", Kind.Bar),
            ("bıçak", Kind.Blade), ("bıçağ", Kind.Blade), ("satır", Kind.Blade), ("neşter", Kind.Blade), ("makas", Kind.Blade), ("süngü", Kind.Blade), ("keski", Kind.Blade),
            ("balta", Kind.Blade), ("kalemtıraş", Kind.Blade), ("testere", Kind.Blade), ("=kama", Kind.Blade), ("kesici", Kind.Blade), ("=alet", Kind.Blade), ("=aleti", Kind.Blade),
            ("fener", Kind.Lantern), ("lamba", Kind.Lantern), ("kandil", Kind.Lantern), ("fitil", Kind.Lantern),
            ("şamdan", Kind.Candlestick), ("=mum", Kind.Candlestick), ("=mumu", Kind.Candlestick),
            ("şişe", Kind.Bottle), ("zehir", Kind.Bottle), ("zehri", Kind.Bottle), ("şurup", Kind.Bottle), ("kavanoz", Kind.Bottle), ("flakon", Kind.Bottle), ("arsenik", Kind.Bottle),
            ("banotu", Kind.Bottle), ("numune", Kind.Bottle), ("tortu", Kind.Bottle), ("sıvı", Kind.Bottle), ("=ilaç", Kind.Bottle),
            ("fincan", Kind.Cup), ("bardak", Kind.Cup), ("kadeh", Kind.Cup), ("=kase", Kind.Cup), ("=kasesi", Kind.Cup), ("=tas", Kind.Cup), ("=tası", Kind.Cup), ("cezve", Kind.Cup),
            ("mektu", Kind.Letter), ("zarf", Kind.Letter), ("telgraf", Kind.Letter), ("pusula", Kind.Letter), ("=not", Kind.Letter), ("=notu", Kind.Letter), ("=notları", Kind.Letter),
            ("ihtar", Kind.Letter), ("ihbar", Kind.Letter), ("mesaj", Kind.Letter),
            ("defter", Kind.Ledger), ("kitap", Kind.Ledger), ("=kayıt", Kind.Ledger), ("kayd", Kind.Ledger), ("ansiklopedi", Kind.Ledger), ("albüm", Kind.Ledger), ("sicil", Kind.Ledger),
            ("roman", Kind.Ledger), ("dosya", Kind.Ledger), ("=kütük", Kind.Ledger),
            ("tapu", Kind.Sheet), ("senet", Kind.Sheet), ("sened", Kind.Sheet), ("makbuz", Kind.Sheet), ("harita", Kind.Sheet), ("liste", Kind.Sheet), ("sayfa", Kind.Sheet),
            ("reçete", Kind.Sheet), ("belge", Kind.Sheet), ("kâğıt", Kind.Sheet), ("kağıt", Kind.Sheet), ("kâğıd", Kind.Sheet), ("kağıd", Kind.Sheet), ("çizelge", Kind.Sheet),
            ("dilekçe", Kind.Sheet), ("=fiş", Kind.Sheet), ("=fişi", Kind.Sheet), ("vasiyet", Kind.Sheet), ("evrak", Kind.Sheet), ("rapor", Kind.Sheet), ("taslak", Kind.Sheet),
            ("taslağ", Kind.Sheet), ("afiş", Kind.Sheet), ("bilet", Kind.Sheet), ("koçan", Kind.Sheet), ("rulo", Kind.Sheet), ("resim", Kind.Sheet), ("çizim", Kind.Sheet), ("karalama", Kind.Sheet),
            ("halat", Kind.Rope), ("=ip", Kind.Rope), ("=ipi", Kind.Rope), ("urgan", Kind.Rope), ("kayış", Kind.Rope),
            ("iplik", Kind.Spool), ("ipliğ", Kind.Spool), ("=yün", Kind.Spool), ("yumak", Kind.Spool), ("yumağ", Kind.Spool), ("çile", Kind.Spool), ("makara", Kind.Spool),
            ("çizme", Kind.Boot), ("ayakkab", Kind.Boot), ("pabuç", Kind.Boot), ("nalın", Kind.Boot),
            ("kumaş", Kind.Cloth), ("mendil", Kind.Cloth), ("eşarp", Kind.Cloth), ("=şal", Kind.Cloth), ("peştamal", Kind.Cloth), ("önlü", Kind.Cloth), ("cübbe", Kind.Cloth),
            ("gömlek", Kind.Cloth), ("ceket", Kind.Cloth), ("palto", Kind.Cloth), ("atkı", Kind.Cloth), ("battaniye", Kind.Cloth), ("çuval", Kind.Cloth), ("eldiven", Kind.Cloth),
            ("örtü", Kind.Cloth), ("yazma", Kind.Cloth), ("astar", Kind.Cloth), ("=bez", Kind.Cloth), ("kasket", Kind.Cloth), ("kilim", Kind.Cloth), ("yatağ", Kind.Cloth), ("yatak", Kind.Cloth),
            ("eyer", Kind.Cloth), ("ceset", Kind.Cloth), ("cesed", Kind.Cloth),
            ("anahtar", Kind.Key), ("kilit", Kind.Key), ("kilid", Kind.Key),
            ("kese", Kind.Purse), ("=para", Kind.Purse), ("sikke", Kind.Purse), ("mecidiye", Kind.Purse), ("tütün", Kind.Purse),
            ("gözlü", Kind.Glasses), ("dürbün", Kind.Glasses),
            ("düğme", Kind.Button), ("=toka", Kind.Button), ("=tokası", Kind.Button),
            ("mühür", Kind.Seal), ("mühr", Kind.Seal), ("damga", Kind.Seal),
            ("rozet", Kind.Badge), ("madalya", Kind.Badge), ("yüzük", Kind.Badge), ("yüzüğ", Kind.Badge), ("kolye", Kind.Badge), ("=saat", Kind.Badge), ("=saati", Kind.Badge),
            ("künye", Kind.Badge), ("mücevher", Kind.Badge), ("zincir", Kind.Badge),
            ("sandık", Kind.Box), ("sandığ", Kind.Box), ("kutu", Kind.Box), ("=kasa", Kind.Box), ("=kasası", Kind.Box), ("çekmece", Kind.Box), ("tekne", Kind.Box),
            ("makine", Kind.Box), ("tabaka", Kind.Box), ("körük", Kind.Box),
            ("tespih", Kind.Beads),
            ("pipo", Kind.Smoke), ("puro", Kind.Smoke), ("izmarit", Kind.Smoke),
            ("=cam", Kind.Shard), ("elma", Kind.Fruit), ("armut", Kind.Fruit),
            ("=ot", Kind.Herbs), ("=otu", Kind.Herbs), ("yaprak", Kind.Herbs), ("yaprağ", Kind.Herbs), ("çiçek", Kind.Herbs), ("bitki", Kind.Herbs), ("=kök", Kind.Herbs), ("=kökü", Kind.Herbs),
            ("demet", Kind.Herbs), ("=gül", Kind.Herbs), ("=gülü", Kind.Herbs), ("mantar", Kind.Herbs), ("yonca", Kind.Herbs),
            ("tarak", Kind.Comb), ("tarağ", Kind.Comb),
            ("kemik", Kind.Bone),
            ("=iz", Kind.Print), ("=izi", Kind.Print), ("=izleri", Kind.Print),
            ("leke", Kind.Stain), ("=kan", Kind.Stain), ("damla", Kind.Stain), ("sıçrama", Kind.Stain),
            ("=taş", Kind.Stone), ("=taşı", Kind.Stone), ("kaya", Kind.Stone), ("tuğla", Kind.Stone),
            ("tahta", Kind.Plank), ("kalas", Kind.Plank), ("=dal", Kind.Plank), ("sopa", Kind.Plank), ("kütüğ", Kind.Plank), ("kabuk", Kind.Plank), ("baston", Kind.Plank),
            ("oyuncak", Kind.Plank), ("levha", Kind.Plank), ("araba", Kind.Plank), ("harf", Kind.Plank),
        };

        // Baş isim olamayan kelimeler ("Kumaş Parçası", "Çekiç Başı", "Sürgülenen Kapı"); asıl tür önceki kelimededir.
        static readonly string[] NotHead = { "parça", "kopya", "=başı", "=sapı", "=ve", "kalıb", "kapı" };

        static bool Match(string word, string stem) => stem[0] == '=' ? word == stem.Substring(1) : word.StartsWith(stem, System.StringComparison.Ordinal);

        static bool WordKind(string w, out Kind k)
        {
            foreach (var (stem, kind) in Stems) if (Match(w, stem)) { k = kind; return true; }
            k = Kind.Sheet; return false;
        }

        /// <summary>
        /// Delil adından model türü. Türkçede asıl nesne son kelimedir (Kasap Önlüğü, Meyve Kasası),
        /// bu yüzden kelimelere sondan başa bakılır. "Anahtarındaki Leke" gibi adlarda leke taşınabilir bir eşyanın üstündeyse o eşya seçilir.
        /// </summary>
        public static Kind KindFor(string name)
        {
            var words = (name ?? "").ToLower(new System.Globalization.CultureInfo("tr-TR")).Split(new[] { ' ', '-', ',', '.' }, System.StringSplitOptions.RemoveEmptyEntries);
            // "Para Kesesi ve Not": "ve"den önceki nesne asıldır
            int ve = System.Array.IndexOf(words, "ve");
            if (ve > 0)
                for (int i = 0; i < ve; i++)
                    if (WordKind(words[i], out _)) return KindFor(string.Join(" ", words, 0, ve));
            for (int i = words.Length - 1; i >= 0; i--)
            {
                var w = words[i];
                bool skip = false;
                foreach (var nh in NotHead) if (Match(w, nh)) { skip = true; break; }
                if (skip || !WordKind(w, out var k)) continue;
                if (k == Kind.Stain && i > 0)
                {
                    int j = i - 1;
                    if (j > 0 && words[j] == "kan") j--;
                    var prev = words[j];
                    if ((prev.EndsWith("daki") || prev.EndsWith("deki") || prev.EndsWith("taki") || prev.EndsWith("teki")) && WordKind(prev, out var pk)
                        && (pk == Kind.Key || pk == Kind.Blade || pk == Kind.Hammer || pk == Kind.Cloth || pk == Kind.Bar)) return pk;
                }
                return k;
            }
            return Kind.Sheet;
        }

        /// <summary>Delilin modeli. Kanlıysa uygun yerine kurumuş kan bulaşığı eklenir (çıplak gözle görülen kısım).</summary>
        public static GameObject Build(ClueDef c, Transform parent, Vector3 localPos)
        {
            var g = Group("Delil_" + c.Id, parent, localPos);
            var t = g.transform;
            var kind = KindFor(c.Name);
            int seed = c.Id;
            switch (kind)
            {
                case Kind.Blade: BuildBlade(t, c.Name); break;
                case Kind.Hook: BuildHook(t); break;
                case Kind.Pick: BuildPick(t); break;
                case Kind.Shovel: BuildShovel(t); break;
                case Kind.Hammer: BuildHammer(t); break;
                case Kind.Lantern: BuildLantern(t); break;
                case Kind.Candlestick: BuildCandlestick(t); break;
                case Kind.Bottle: BuildBottleV(t, c.Name, seed); break;
                case Kind.Cup: BuildCup(t); break;
                case Kind.Letter: BuildLetter(t); break;
                case Kind.Ledger: BuildLedgerV(t, c.Name, seed); break;
                case Kind.Sheet: BuildSheetV(t, c.Name, seed); break;
                case Kind.Rope: BuildRope(t); break;
                case Kind.Spool: BuildSpool(t, c.Name); break;
                case Kind.Boot: BuildBootV(t, c.Name, seed); break;
                case Kind.Cloth: BuildClothV(t, c.Name, seed); break;
                case Kind.Key: if (L(c.Name).Contains("kilit") || L(c.Name).Contains("kilid")) BuildPadlock(t, c.Name); else BuildKey(t); break;
                case Kind.Purse: BuildPurseV(t, c.Name, seed); break;
                case Kind.Glasses: BuildGlasses(t); break;
                case Kind.Button: BuildButton(t); break;
                case Kind.Seal: BuildSeal(t); break;
                case Kind.Badge: BuildBadgeV(t, c.Name, seed); break;
                case Kind.Box: BuildBoxV(t, c.Name, seed); break;
                case Kind.Herbs: BuildHerbs(t); break;
                case Kind.Comb: BuildComb(t); break;
                case Kind.Bone: BuildBone(t); break;
                case Kind.Print: BuildPrintV(t, c.Name, seed, c.HasBlood); break;
                case Kind.Whip: BuildWhip(t); break;
                case Kind.Stone: BuildStoneV(t, c.Name, seed); break;
                case Kind.Gun: BuildGun(t, c.Name); break;
                case Kind.Bar: BuildBar(t, c.Name); break;
                case Kind.Beads: BuildBeads(t, seed); break;
                case Kind.Smoke: BuildSmoke(t, c.Name); break;
                case Kind.Fruit: BuildFruit(t, seed); break;
                case Kind.Stain: BuildStain(t, c.Name, seed); break;
                case Kind.Shard: BuildShard(t, seed); break;
                default: BuildPlankV(t, c.Name, seed); break;
            }
            if (c.HasBlood && kind != Kind.Print && kind != Kind.Stain)
            {
                // Kurumuş kan: modelin GERÇEK yüzeyine (ışın atarak bulunan) yapışık sıçrama çıkartmaları; havada disk yok
                SplatterOnSurface(t, g, seed);
            }
            return g;
        }

        static Color BloodTint => new Color(0.24f, 0.025f, 0.02f);

        static GameObject SplatQuad(string name, Transform parent, Material mat)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(parent, false);
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return q;
        }

        /// <summary>
        /// Modelin kendi örgüsüne geçici çarpıştırıcılar ekleyip yukarıdan ışın atar; isabet noktalarına yüzey normaline
        /// yaslanmış küçük sıçrama dörtgenleri koyar. Yalnız bu geçici çarpıştırıcılar sorgulanır (sahnedeki başka nesneye çarpmaz).
        /// </summary>
        static void SplatterOnSurface(Transform t, GameObject g, int seed)
        {
            var temp = new System.Collections.Generic.List<MeshCollider>();
            foreach (var mf in g.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null || mf.GetComponent<Collider>() != null) continue;
                var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; temp.Add(mc);
            }
            var b = Bounds(g);
            var rnd = new System.Random(seed);
            float R() => (float)rnd.NextDouble();
            float span = Mathf.Max(0.02f, Mathf.Min(b.extents.x, b.extents.z));
            int placed = 0;
            for (int i = 0; i < 12 && placed < 3; i++)
            {
                var o = b.center + new Vector3((R() - 0.5f) * b.extents.x * 1.2f, b.extents.y + 0.2f, (R() - 0.5f) * b.extents.z * 1.2f);
                var ray = new Ray(o, Vector3.down);
                RaycastHit best = default; float bd = float.MaxValue;
                foreach (var mc in temp) if (mc.Raycast(ray, out var h, 3f) && h.distance < bd) { bd = h.distance; best = h; }
                if (bd == float.MaxValue || Vector3.Dot(best.normal, Vector3.up) < 0.3f) continue;
                float size = Mathf.Clamp(span * (placed == 0 ? 0.9f : 0.45f) * (0.8f + R() * 0.4f), 0.015f, 0.09f);
                var q = SplatQuad(placed == 0 ? "KanLekesi" : "KanDamlası", t, M.Splatter(BloodTint, seed + placed, 0.5f));
                q.transform.position = best.point + best.normal * 0.0012f;
                q.transform.rotation = Quaternion.LookRotation(-best.normal) * Quaternion.Euler(0, 0, R() * 360f);
                q.transform.localScale = Vector3.one * size / Mathf.Max(1e-4f, t.lossyScale.x);
                placed++;
            }
            foreach (var mc in temp) Object.DestroyImmediate(mc);
        }

        public static Bounds Bounds(GameObject g)
        {
            var rs = g.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return new Bounds(g.transform.position, Vector3.one * 0.1f);
            var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }

        // ------------------------------------------------------------------ aletler
        static void Handle(Transform t, Vector3 pos, float len, float r, Vector3 euler, Material mat = null)
        {
            Cyl("Sap", t, pos, new Vector3(r, len / 2f, r), mat ?? Wood, euler);
        }

        static void BuildBlade(Transform t, string name)
        {
            string n = name.ToLowerInvariant();
            bool cleaver = n.Contains("satır") || n.Contains("balta");
            bool scissors = n.Contains("makas");
            var g = Group("Bıçak", t, new Vector3(0, 0.012f, 0), 18f).transform;
            if (scissors)
            {
                foreach (var s in new[] { -1f, 1f })
                {
                    var arm = Group("Kol", g, Vector3.zero, s * 9f).transform;
                    Box("Ağız", arm, new Vector3(0, 0.004f, 0.07f), new Vector3(0.012f, 0.004f, 0.13f), Steel);
                    Cyl("Halka", arm, new Vector3(s * 0.025f, 0.004f, -0.05f), new Vector3(0.04f, 0.003f, 0.035f), Iron);
                }
                Cyl("Pim", g, new Vector3(0, 0.009f, 0.005f), new Vector3(0.008f, 0.004f, 0.008f), Brass);
                return;
            }
            float bladeLen = cleaver ? 0.2f : 0.18f, bladeW = cleaver ? 0.09f : 0.028f;
            Box("Ağız", g, new Vector3(0, 0, 0.1f + bladeLen / 2f - 0.02f), new Vector3(bladeW, 0.006f, bladeLen), Steel);
            Box("Sırt", g, new Vector3(bladeW / 2f - 0.003f, 0.002f, 0.1f + bladeLen / 2f - 0.02f), new Vector3(0.006f, 0.009f, bladeLen), Iron);
            if (!cleaver) Prism("Uç", g, new Vector3(0, 0, 0.1f + bladeLen - 0.02f + 0.015f), new Vector3(bladeW, 0.006f, 0.03f), Steel);
            Box("Balçak", g, new Vector3(0, 0, 0.075f), new Vector3(bladeW + 0.014f, 0.014f, 0.01f), Brass);
            Box("Sap", g, new Vector3(0, 0, 0f), new Vector3(0.026f, 0.02f, 0.13f), Wood);
            foreach (var z in new[] { -0.035f, 0.02f }) Cyl("Perçin", g, new Vector3(0, 0.011f, z), new Vector3(0.006f, 0.0015f, 0.006f), Brass);
            Box("Pas", g, new Vector3(-bladeW * 0.2f, 0.0032f, 0.16f), new Vector3(bladeW * 0.5f, 0.0008f, 0.05f), Rust, null, false);
        }

        static void BuildHook(Transform t)
        {
            var g = Group("Kanca", t, new Vector3(0, 0.02f, 0), -20f).transform;
            Handle(g, new Vector3(0, 0, -0.12f), 0.16f, 0.034f, new Vector3(90, 0, 0));
            Cyl("Bilezik", g, new Vector3(0, 0, -0.035f), new Vector3(0.04f, 0.012f, 0.04f), Iron, new Vector3(90, 0, 0));
            Cyl("Gövde", g, new Vector3(0, 0, 0.03f), new Vector3(0.014f, 0.065f, 0.014f), Iron, new Vector3(90, 0, 0));
            // Yay biçimli kanca ucu: kısa çubuklardan kavis
            for (int i = 0; i < 9; i++)
            {
                float a = i / 8f * Mathf.PI * 1.15f;
                var seg = Cyl("Kavis", g, new Vector3(-0.045f + Mathf.Cos(a) * 0.045f, 0, 0.1f + Mathf.Sin(a) * 0.045f), new Vector3(0.012f - i * 0.0007f, 0.012f, 0.012f - i * 0.0007f), Iron, new Vector3(90, 0, 0), false);
                seg.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 90);
            }
        }

        static void BuildPick(Transform t)
        {
            var g = Group("Kazma", t, new Vector3(0, 0.025f, 0), 25f).transform;
            Handle(g, new Vector3(0, 0, -0.05f), 0.5f, 0.032f, new Vector3(90, 0, 0));
            Box("Göz", g, new Vector3(0, 0, 0.19f), new Vector3(0.05f, 0.05f, 0.05f), Iron);
            Box("Uç", g, new Vector3(0.12f, 0, 0.19f), new Vector3(0.2f, 0.026f, 0.03f), Iron, new Vector3(0, 0, 0));
            Prism("SivriUç", g, new Vector3(0.235f, 0, 0.19f), new Vector3(0.03f, 0.026f, 0.03f), Iron, 90f);
            Box("Keski", g, new Vector3(-0.1f, 0, 0.19f), new Vector3(0.16f, 0.012f, 0.05f), Iron);
            Box("Toprak", g, new Vector3(0.14f, 0.014f, 0.19f), new Vector3(0.09f, 0.004f, 0.026f), Mud, null, false);
        }

        static void BuildShovel(Transform t)
        {
            var g = Group("Kürek", t, new Vector3(0, 0.02f, 0), 15f).transform;
            Handle(g, new Vector3(0, 0, -0.15f), 0.55f, 0.03f, new Vector3(90, 0, 0));
            Box("Tutamak", g, new Vector3(0, 0, -0.43f), new Vector3(0.12f, 0.025f, 0.025f), Wood);
            Box("Ağız", g, new Vector3(0, -0.006f, 0.24f), new Vector3(0.2f, 0.008f, 0.26f), Iron, new Vector3(-6, 0, 0));
            Box("Toprak", g, new Vector3(0.02f, 0.003f, 0.27f), new Vector3(0.12f, 0.006f, 0.12f), Mud, null, false);
        }

        static void BuildHammer(Transform t)
        {
            var g = Group("Çekiç", t, new Vector3(0, 0.02f, 0), -15f).transform;
            Handle(g, new Vector3(0, 0, -0.06f), 0.3f, 0.026f, new Vector3(90, 0, 0));
            Box("Baş", g, new Vector3(0, 0.005f, 0.1f), new Vector3(0.13f, 0.042f, 0.042f), Iron);
            Cyl("Yüz", g, new Vector3(0.07f, 0.005f, 0.1f), new Vector3(0.046f, 0.006f, 0.046f), Steel, new Vector3(0, 0, 90));
        }

        static void BuildWhip(Transform t)
        {
            var g = Group("Kırbaç", t, new Vector3(0, 0.012f, 0)).transform;
            Handle(g, new Vector3(-0.12f, 0, -0.08f), 0.22f, 0.024f, new Vector3(90, 60, 0), Leather);
            for (int i = 0; i < 18; i++)
            {
                float a = i * 0.42f;
                var seg = Cyl("Örgü", g, new Vector3(Mathf.Cos(a) * (0.04f + i * 0.006f), 0, Mathf.Sin(a) * (0.04f + i * 0.006f)), new Vector3(0.011f - i * 0.0004f, 0.018f, 0.011f - i * 0.0004f), Leather, null, false);
                seg.transform.localRotation = Quaternion.Euler(90, -a * Mathf.Rad2Deg, 0);
            }
        }

        // ------------------------------------------------------------------ ışık / kap
        static void BuildLantern(Transform t)
        {
            var g = Group("Fener", t, Vector3.zero, 12f).transform;
            Cyl("Taban", g, new Vector3(0, 0.012f, 0), new Vector3(0.11f, 0.012f, 0.11f), Iron);
            Cyl("Hazne", g, new Vector3(0, 0.035f, 0), new Vector3(0.08f, 0.012f, 0.08f), Brass);
            Cyl("Cam", g, new Vector3(0, 0.1f, 0), new Vector3(0.085f, 0.055f, 0.085f), Glass);
            for (int i = 0; i < 4; i++)
                Box("Tel", g, Quaternion.Euler(0, i * 90 + 45, 0) * new Vector3(0, 0.1f, 0.047f), new Vector3(0.006f, 0.12f, 0.006f), Iron, null, false);
            Cyl("Kurum", g, new Vector3(0, 0.13f, 0), new Vector3(0.05f, 0.02f, 0.05f), M.Get("soot", new Color(0.05f, 0.05f, 0.05f), 0.1f), null, false);
            Cyl("Kapak", g, new Vector3(0, 0.168f, 0), new Vector3(0.1f, 0.014f, 0.1f), Iron);
            Cyl("Baca", g, new Vector3(0, 0.19f, 0), new Vector3(0.04f, 0.02f, 0.04f), Iron);
            Cyl("Kulp", g, new Vector3(0, 0.225f, 0), new Vector3(0.07f, 0.004f, 0.07f), Iron, new Vector3(90, 0, 0), false);
        }

        static void BuildCandlestick(Transform t)
        {
            var g = Group("Şamdan", t, Vector3.zero).transform;
            Cyl("Ayak", g, new Vector3(0, 0.01f, 0), new Vector3(0.11f, 0.01f, 0.11f), Silver);
            Sphere("Boğum", g, new Vector3(0, 0.04f, 0), new Vector3(0.05f, 0.035f, 0.05f), Silver);
            Cyl("Gövde", g, new Vector3(0, 0.12f, 0), new Vector3(0.026f, 0.08f, 0.026f), Silver);
            Sphere("Boğum2", g, new Vector3(0, 0.2f, 0), new Vector3(0.045f, 0.025f, 0.045f), Silver);
            Cyl("Tabla", g, new Vector3(0, 0.218f, 0), new Vector3(0.07f, 0.006f, 0.07f), Silver);
            Cyl("Mum", g, new Vector3(0, 0.25f, 0), new Vector3(0.022f, 0.03f, 0.022f), M.Get("candle", new Color(0.9f, 0.86f, 0.74f), 0.3f));
            Cyl("Fitil", g, new Vector3(0, 0.283f, 0), new Vector3(0.003f, 0.006f, 0.003f), Ink, null, false);
            Box("Ezik", g, new Vector3(0.05f, 0.012f, 0.02f), new Vector3(0.03f, 0.006f, 0.02f), Iron, null, false);   // darbe izi
        }

        static void BuildBottle(Transform t, int seed)
        {
            var g = Group("Şişe", t, Vector3.zero).transform;
            bool brown = seed % 2 == 0;
            var glass = M.Get(brown ? "bottle_brown" : "bottle_green", brown ? new Color(0.3f, 0.16f, 0.06f) : new Color(0.14f, 0.26f, 0.16f), 0.92f, 0.1f);
            Cyl("Gövde", g, new Vector3(0, 0.055f, 0), new Vector3(0.06f, 0.055f, 0.06f), glass);
            Sphere("Omuz", g, new Vector3(0, 0.11f, 0), new Vector3(0.06f, 0.03f, 0.06f), glass);
            Cyl("Boyun", g, new Vector3(0, 0.14f, 0), new Vector3(0.022f, 0.025f, 0.022f), glass);
            Cyl("Mantar", g, new Vector3(0, 0.172f, 0), new Vector3(0.02f, 0.012f, 0.02f), M.Get("cork", new Color(0.62f, 0.46f, 0.3f), 0.1f, 0f, M.NoiseTexture));
            Cyl("Etiket", g, new Vector3(0, 0.055f, 0), new Vector3(0.0612f, 0.025f, 0.0612f), OldPaper, null, false);
            Box("Yazı", g, new Vector3(0, 0.06f, -0.0312f), new Vector3(0.03f, 0.004f, 0.001f), Ink, null, false);
            Box("Yazı2", g, new Vector3(0, 0.05f, -0.0312f), new Vector3(0.022f, 0.003f, 0.001f), Ink, null, false);
        }

        static void BuildCup(Transform t)
        {
            // Kahve fincanı: ince belli porselen, altın yaldız şerit, kenarda kuruyan telve izi, tabakta kaşık
            var g = Group("Fincan", t, Vector3.zero).transform;
            var por = M.Get("clue_porcelain", new Color(0.86f, 0.83f, 0.76f), 0.8f);
            var gilt = M.Get("clue_gilt", new Color(0.72f, 0.55f, 0.2f), 0.75f, 0.9f);
            var cobalt = M.Get("clue_cobalt", new Color(0.12f, 0.2f, 0.45f), 0.7f);
            Cyl("Tabak", g, new Vector3(0.0f, 0.003f, 0), new Vector3(0.12f, 0.003f, 0.12f), por);
            Cyl("TabakKenar", g, new Vector3(0.0f, 0.0062f, 0), new Vector3(0.118f, 0.0004f, 0.118f), gilt, null, false);
            Cyl("TabakGöbek", g, new Vector3(0.0f, 0.0064f, 0), new Vector3(0.07f, 0.0004f, 0.07f), por, null, false);
            Cyl("Dip", g, new Vector3(0, 0.014f, 0), new Vector3(0.042f, 0.008f, 0.042f), por);
            Cyl("Gövde", g, new Vector3(0, 0.036f, 0), new Vector3(0.056f, 0.016f, 0.056f), por, null, false);
            Cyl("Desen", g, new Vector3(0, 0.036f, 0), new Vector3(0.0565f, 0.006f, 0.0565f), cobalt, null, false);
            Cyl("Yaldız", g, new Vector3(0, 0.051f, 0), new Vector3(0.0575f, 0.0012f, 0.0575f), gilt, null, false);
            Cyl("Telve", g, new Vector3(0, 0.049f, 0), new Vector3(0.05f, 0.0008f, 0.05f), M.Get("coffee", new Color(0.12f, 0.07f, 0.04f), 0.6f), null, false);
            for (int i = 0; i < 5; i++)
                Cyl("Kulp", g, new Vector3(0.033f + Mathf.Sin(i / 4f * Mathf.PI) * 0.014f, 0.024f + i * 0.0055f, 0), new Vector3(0.006f, 0.004f, 0.006f), por, new Vector3(90, 0, 0), false);
            var sp = Group("Kaşık", g, new Vector3(-0.055f, 0.007f, 0.02f), 70f).transform;
            Box("Sap", sp, new Vector3(0, 0, 0.02f), new Vector3(0.005f, 0.002f, 0.05f), gilt, null, false);
            Sphere("Ağız", sp, new Vector3(0, 0.001f, -0.008f), new Vector3(0.012f, 0.003f, 0.016f), gilt);
        }

        // ------------------------------------------------------------------ kâğıt
        static void BuildLetter(Transform t)
        {
            var g = Group("Mektup", t, new Vector3(0, 0.002f, 0), -8f).transform;
            Box("Zarf", g, new Vector3(0, 0.002f, 0), new Vector3(0.2f, 0.004f, 0.12f), OldPaper);
            Prism("Kapak", g, new Vector3(0, 0.0045f, 0.02f), new Vector3(0.2f, 0.002f, 0.08f), Paper, 180f);
            Cyl("Mühür", g, new Vector3(0, 0.007f, -0.005f), new Vector3(0.032f, 0.003f, 0.032f), Wax);
            Cyl("MühürBaskı", g, new Vector3(0, 0.0095f, -0.005f), new Vector3(0.02f, 0.001f, 0.02f), Red("waxd", new Color(0.4f, 0.03f, 0.03f)), null, false);
            var sheet = Group("Kâğıt", t, new Vector3(0.06f, 0.001f, 0.1f), 14f).transform;
            Box("Yaprak", sheet, Vector3.zero, new Vector3(0.18f, 0.002f, 0.24f), Paper);
            for (int i = 0; i < 9; i++)
                Box("Satır", sheet, new Vector3(-0.01f + (i % 3) * 0.004f, 0.0013f, 0.09f - i * 0.022f), new Vector3(0.13f - (i % 4) * 0.015f, 0.0005f, 0.003f), Ink, null, false);
            Box("İmza", sheet, new Vector3(0.04f, 0.0013f, -0.1f), new Vector3(0.05f, 0.0005f, 0.006f), Ink, new Vector3(0, 12, 0), false);
        }

        static void BuildLedger(Transform t, int seed)
        {
            var g = Group("Defter", t, Vector3.zero, -10f).transform;
            var cover = M.Get("ledger_cover", new Color(0.18f, 0.1f, 0.07f), 0.3f, 0f, M.NoiseTexture);
            Box("Kapak", g, new Vector3(0, 0.003f, 0), new Vector3(0.34f, 0.006f, 0.24f), cover);
            foreach (var s in new[] { -1f, 1f })
            {
                var page = Group("Sayfa", g, new Vector3(s * 0.082f, 0.007f, 0), s * -3f).transform;
                Box("Kâğıt", page, new Vector3(0, 0.006f, 0), new Vector3(0.16f, 0.012f, 0.22f), OldPaper);
                for (int i = 0; i < 12; i++)
                    Box("Satır", page, new Vector3(-0.005f, 0.0125f, 0.09f - i * 0.016f), new Vector3(0.12f - ((seed + i) % 4) * 0.018f, 0.0005f, 0.0025f), Ink, null, false);
                Box("Sütun", page, new Vector3(0.05f, 0.0125f, 0), new Vector3(0.001f, 0.0005f, 0.2f), Red("colline", new Color(0.5f, 0.1f, 0.1f)), null, false);
            }
            Box("Sırt", g, new Vector3(0, 0.012f, 0), new Vector3(0.01f, 0.02f, 0.235f), cover);
            Box("Kurdele", g, new Vector3(0.03f, 0.0145f, -0.08f), new Vector3(0.006f, 0.001f, 0.12f), Red("ribbon", new Color(0.5f, 0.06f, 0.08f)), new Vector3(0, 8, 0), false);
        }

        static void BuildSheet(Transform t, string name, int seed)
        {
            string n = name.ToLowerInvariant();
            bool map = n.Contains("harita") || n.Contains("çizelge");
            bool wet = n.Contains("ıslak");
            var g = Group("Kâğıt", t, new Vector3(0, 0.001f, 0), (seed * 23) % 40 - 20).transform;
            var paper = wet ? M.Get("wet_paper", new Color(0.55f, 0.5f, 0.42f), 0.55f, 0f, M.NoiseTexture) : OldPaper;
            // Hafif kıvrık kenarlı yaprak: üç parça
            Box("Orta", g, new Vector3(0, 0.002f, 0), new Vector3(0.21f, 0.002f, 0.2f), paper);
            Box("KıvrıkUst", g, new Vector3(0, 0.006f, 0.12f), new Vector3(0.21f, 0.002f, 0.05f), paper, new Vector3(-14, 0, 0));
            Box("KıvrıkAlt", g, new Vector3(0, 0.004f, -0.115f), new Vector3(0.21f, 0.002f, 0.04f), paper, new Vector3(9, 0, 0));
            if (map)
            {
                for (int i = 0; i < 7; i++)
                    Box("Çizgi", g, new Vector3(-0.07f + i * 0.022f, 0.0035f, (i % 3 - 1) * 0.03f), new Vector3(0.002f, 0.0005f, 0.12f), Ink, new Vector3(0, i * 17 - 40, 0), false);
                Cyl("Çarpı", g, new Vector3(0.05f, 0.0035f, -0.03f), new Vector3(0.018f, 0.0005f, 0.018f), Red("xmark", new Color(0.55f, 0.06f, 0.05f)), null, false);
            }
            else
            {
                for (int i = 0; i < 10; i++)
                    Box("Satır", g, new Vector3(-0.005f, 0.0035f, 0.08f - i * 0.018f), new Vector3(0.16f - (i % 3) * 0.02f, 0.0005f, 0.0028f), Ink, null, false);
                Cyl("Mühür", g, new Vector3(0.06f, 0.0035f, -0.075f), new Vector3(0.036f, 0.0006f, 0.036f), Red("stamp", new Color(0.45f, 0.1f, 0.25f)), null, false);
            }
            if (wet) Cyl("MürekkepAkıntısı", g, new Vector3(-0.03f, 0.0036f, 0.02f), new Vector3(0.08f, 0.0005f, 0.05f), M.Get("inkrun", new Color(0.12f, 0.14f, 0.24f), 0.4f), null, false);
        }

        // ------------------------------------------------------------------ dokuma / ip
        static void BuildRope(Transform t)
        {
            var g = Group("Halat", t, new Vector3(0, 0.014f, 0)).transform;
            for (int ring = 0; ring < 3; ring++)
                for (int i = 0; i < 20; i++)
                {
                    float a = i / 20f * Mathf.PI * 2f, r = 0.07f + ring * 0.012f;
                    var seg = Cyl("Tur", g, new Vector3(Mathf.Cos(a) * r, ring * 0.016f, Mathf.Sin(a) * r), new Vector3(0.016f, 0.012f, 0.016f), Rope, null, false);
                    seg.transform.localRotation = Quaternion.Euler(90, -a * Mathf.Rad2Deg, 0);
                }
            Box("Uç", g, new Vector3(0.12f, 0, -0.04f), new Vector3(0.016f, 0.014f, 0.1f), Rope, new Vector3(0, 30, 0));
            Box("Kopuk", g, new Vector3(0.15f, 0, -0.085f), new Vector3(0.02f, 0.01f, 0.012f), M.Get("frayed", new Color(0.7f, 0.62f, 0.44f), 0.05f), null, false);
        }

        static void BuildSpool(Transform t, string name)
        {
            bool red = name.ToLowerInvariant().Contains("kırmızı");
            var g = Group("Makara", t, Vector3.zero).transform;
            Cyl("Alt", g, new Vector3(0, 0.005f, 0), new Vector3(0.06f, 0.005f, 0.06f), Wood);
            Cyl("İplik", g, new Vector3(0, 0.035f, 0), new Vector3(0.05f, 0.025f, 0.05f), Cloth(red ? new Color(0.6f, 0.08f, 0.08f) : new Color(0.55f, 0.5f, 0.42f)));
            Cyl("Üst", g, new Vector3(0, 0.065f, 0), new Vector3(0.06f, 0.005f, 0.06f), Wood);
            Box("SarkanUç", g, new Vector3(0.05f, 0.002f, 0.04f), new Vector3(0.003f, 0.002f, 0.1f), Cloth(red ? new Color(0.6f, 0.08f, 0.08f) : new Color(0.55f, 0.5f, 0.42f)), new Vector3(0, 40, 0), false);
        }

        static void BuildCloth(Transform t, string name, int seed)
        {
            string n = name.ToLowerInvariant();
            Color col = n.Contains("kırmızı") || n.Contains("peştamal") ? new Color(0.48f, 0.1f, 0.1f)
                : n.Contains("siyah") || n.Contains("cübbe") ? new Color(0.12f, 0.12f, 0.14f)
                : n.Contains("çuval") ? new Color(0.5f, 0.42f, 0.28f)
                : new Color(0.42f, 0.38f, 0.32f);
            var mat = Cloth(col);
            var g = Group("Kumaş", t, Vector3.zero, (seed * 31) % 50).transform;
            Box("Kat1", g, new Vector3(0, 0.006f, 0), new Vector3(0.24f, 0.012f, 0.18f), mat);
            Box("Kat2", g, new Vector3(0.01f, 0.018f, -0.01f), new Vector3(0.22f, 0.012f, 0.15f), mat, new Vector3(0, 6, 2));
            Box("Kıvrım", g, new Vector3(-0.09f, 0.022f, 0.02f), new Vector3(0.06f, 0.02f, 0.16f), mat, new Vector3(0, 0, 25));
            Box("YırtıkKenar", g, new Vector3(0.12f, 0.02f, 0.05f), new Vector3(0.03f, 0.006f, 0.04f), mat, new Vector3(0, 35, -12), false);
            if (n.Contains("isli") || n.Contains("yanık")) Cyl("Is", g, new Vector3(0.04f, 0.025f, -0.02f), new Vector3(0.08f, 0.001f, 0.06f), M.Get("soot", new Color(0.05f, 0.05f, 0.05f), 0.1f), null, false);
        }

        static void BuildBoot(Transform t)
        {
            var g = Group("Çizme", t, Vector3.zero, -25f).transform;
            Box("Taban", g, new Vector3(0, 0.012f, 0.03f), new Vector3(0.1f, 0.024f, 0.28f), DarkWood);
            Box("Ön", g, new Vector3(0, 0.05f, 0.1f), new Vector3(0.095f, 0.06f, 0.14f), Leather);
            Cyl("Konç", g, new Vector3(0, 0.17f, -0.06f), new Vector3(0.1f, 0.13f, 0.1f), Leather);
            Box("Topuk", g, new Vector3(0, 0.02f, -0.09f), new Vector3(0.09f, 0.04f, 0.06f), DarkWood);
            for (int i = 0; i < 6; i++) Cyl("Çivi", g, new Vector3((i % 2 - 0.5f) * 0.05f, 0.0005f, -0.05f + i * 0.04f), new Vector3(0.008f, 0.001f, 0.008f), Iron, null, false);
            Box("Çamur", g, new Vector3(0.01f, 0.03f, 0.15f), new Vector3(0.1f, 0.012f, 0.06f), Mud, null, false);
        }

        // ------------------------------------------------------------------ küçük eşya
        static void BuildKey(Transform t)
        {
            // 1880'ler çubuk anahtar: oymalı halka (gerçek delikli), boğum bilezikleri, yuvarlak gövde, basamaklı diş; eskimiş pirinç/demir
            var g = Group("Anahtar", t, new Vector3(0, 0.006f, 0), 30f).transform;
            var metal = M.Get("clue_keymetal", new Color(0.42f, 0.36f, 0.24f), 0.55f, 0.85f);
            var dark = M.Get("clue_keydark", new Color(0.16f, 0.13f, 0.09f), 0.4f, 0.8f);
            for (int i = 0; i < 14; i++)
            {
                float a = i / 14f * Mathf.PI * 2f, r = 0.026f;
                Cyl("Halka", g, new Vector3(Mathf.Cos(a) * r, 0, -0.07f + Mathf.Sin(a) * r * 1.15f), new Vector3(0.012f, 0.0035f, 0.012f), metal, null, i == 0);
            }
            foreach (var z in new[] { -0.038f, -0.03f, 0.055f }) Cyl("Bilezik", g, new Vector3(0, 0, z), new Vector3(0.011f, 0.003f, 0.011f), metal, new Vector3(90, 0, 0), false);
            Cyl("Gövde", g, new Vector3(0, 0, 0.012f), new Vector3(0.007f, 0.05f, 0.007f), metal, new Vector3(90, 0, 0));
            Cyl("Uç", g, new Vector3(0, 0, 0.066f), new Vector3(0.006f, 0.01f, 0.006f), metal, new Vector3(90, 0, 0), false);
            Box("Diş", g, new Vector3(0.013f, 0, 0.058f), new Vector3(0.018f, 0.004f, 0.022f), metal, null, false);
            Box("Oyuk1", g, new Vector3(0.02f, 0.0005f, 0.054f), new Vector3(0.006f, 0.0046f, 0.004f), dark, null, false);
            Box("Oyuk2", g, new Vector3(0.016f, 0.0005f, 0.063f), new Vector3(0.006f, 0.0046f, 0.004f), dark, null, false);
        }

        static void BuildPurse(Transform t)
        {
            var g = Group("Kese", t, Vector3.zero).transform;
            Sphere("Kese", g, new Vector3(0, 0.035f, 0), new Vector3(0.1f, 0.07f, 0.09f), Leather, true);
            Cyl("Büzgü", g, new Vector3(0, 0.07f, 0), new Vector3(0.035f, 0.01f, 0.035f), Leather);
            Box("Bağ", g, new Vector3(0.03f, 0.073f, 0.01f), new Vector3(0.06f, 0.003f, 0.004f), Rope, new Vector3(0, 30, 0), false);
            for (int i = 0; i < 5; i++)
                Cyl("Sikke", g, new Vector3(0.08f + (i % 3) * 0.028f, 0.003f + (i / 3) * 0.003f, -0.03f + (i % 2) * 0.026f), new Vector3(0.026f, 0.002f, 0.026f), i % 2 == 0 ? Silver : Brass);
        }

        static void BuildGlasses(Transform t)
        {
            var g = Group("Gözlük", t, new Vector3(0, 0.012f, 0), 10f).transform;
            var glass = M.Get("lens", new Color(0.7f, 0.75f, 0.78f), 0.95f);
            foreach (var s in new[] { -1f, 1f })
            {
                Cyl("Çerçeve", g, new Vector3(s * 0.033f, 0, 0), new Vector3(0.046f, 0.003f, 0.04f), Brass, new Vector3(90, 0, 0));
                Cyl("Cam", g, new Vector3(s * 0.033f, 0, -0.001f), new Vector3(0.04f, 0.002f, 0.034f), glass, new Vector3(90, 0, 0), false);
                Box("Sap", g, new Vector3(s * 0.058f, 0, 0.055f), new Vector3(0.002f, 0.003f, 0.11f), Brass, null, false);
            }
            Box("Köprü", g, new Vector3(0, 0.006f, 0), new Vector3(0.022f, 0.003f, 0.003f), Brass, null, false);
            Box("Çatlak", g, new Vector3(0.03f, 0, -0.003f), new Vector3(0.03f, 0.0008f, 0.0005f), M.Get("crack", Color.white, 0.9f), new Vector3(0, 0, 40), false);
        }

        static void BuildButton(Transform t)
        {
            var g = Group("Düğme", t, Vector3.zero).transform;
            Cyl("Düğme", g, new Vector3(0, 0.004f, 0), new Vector3(0.028f, 0.004f, 0.028f), Brass);
            for (int i = 0; i < 4; i++) Cyl("Delik", g, new Vector3((i % 2 - 0.5f) * 0.008f, 0.0085f, (i / 2 - 0.5f) * 0.008f), new Vector3(0.003f, 0.0006f, 0.003f), Ink, null, false);
            Box("Kopuk İplik", g, new Vector3(0.012f, 0.009f, 0.006f), new Vector3(0.018f, 0.001f, 0.001f), Cloth(new Color(0.2f, 0.18f, 0.16f)), new Vector3(0, 30, 0), false);
        }

        static void BuildSeal(Transform t)
        {
            var g = Group("Mühür", t, Vector3.zero).transform;
            Cyl("Kalıp", g, new Vector3(0, 0.008f, 0), new Vector3(0.04f, 0.008f, 0.04f), Brass);
            Cyl("Boyun", g, new Vector3(0, 0.03f, 0), new Vector3(0.016f, 0.016f, 0.016f), Brass);
            Sphere("Topuz", g, new Vector3(0, 0.06f, 0), new Vector3(0.034f, 0.04f, 0.034f), DarkWood);
            Box("Baskı", g, new Vector3(0.06f, 0.001f, 0), new Vector3(0.06f, 0.001f, 0.06f), Paper, null, false);
            Cyl("İz", g, new Vector3(0.06f, 0.0022f, 0), new Vector3(0.036f, 0.0005f, 0.036f), Red("sealink", new Color(0.4f, 0.08f, 0.2f)), null, false);
        }

        static void BuildBadge(Transform t, string name)
        {
            var g = Group("Rozet", t, Vector3.zero).transform;
            bool ring = name.ToLowerInvariant().Contains("yüzük");
            if (ring) { Cyl("Yüzük", g, new Vector3(0, 0.004f, 0), new Vector3(0.024f, 0.004f, 0.024f), M.Get("gold", new Color(0.85f, 0.65f, 0.2f), 0.85f, 0.95f)); Sphere("Taş", g, new Vector3(0, 0.01f, 0.012f), Vector3.one * 0.008f, Red("ruby", new Color(0.5f, 0.02f, 0.05f))); return; }
            Cyl("Madalyon", g, new Vector3(0, 0.003f, 0), new Vector3(0.05f, 0.003f, 0.05f), Brass);
            Cyl("Kabartma", g, new Vector3(0, 0.0065f, 0), new Vector3(0.03f, 0.001f, 0.03f), Silver, null, false);
            Box("Zincir", g, new Vector3(0, 0.002f, 0.06f), new Vector3(0.004f, 0.002f, 0.07f), Brass, new Vector3(0, 20, 0), false);
        }

        static void BuildBox(Transform t)
        {
            var g = Group("Sandık", t, Vector3.zero, 15f).transform;
            Box("Gövde", g, new Vector3(0, 0.05f, 0), new Vector3(0.22f, 0.1f, 0.14f), DarkWood);
            Box("Kapak", g, new Vector3(0, 0.108f, 0), new Vector3(0.226f, 0.018f, 0.146f), Wood);
            foreach (var x in new[] { -0.08f, 0.08f }) Box("Kuşak", g, new Vector3(x, 0.06f, 0), new Vector3(0.014f, 0.122f, 0.15f), Iron);
            Box("Kilit", g, new Vector3(0, 0.08f, -0.074f), new Vector3(0.03f, 0.036f, 0.008f), Brass);
            Box("KırıkKilit", g, new Vector3(0.025f, 0.004f, -0.1f), new Vector3(0.02f, 0.008f, 0.014f), Brass, new Vector3(0, 40, 0), false);
        }

        static void BuildHerbs(Transform t)
        {
            var g = Group("Ot", t, new Vector3(0, 0.01f, 0), 20f).transform;
            for (int i = 0; i < 11; i++)
            {
                var stem = Cyl("Sap", g, new Vector3(0, 0, 0.02f + i * 0.004f), new Vector3(0.004f, 0.09f, 0.004f), Herb, null, false);
                stem.transform.localRotation = Quaternion.Euler(90, (i - 5) * 4f, 0);
                Sphere("Yaprak", g, Quaternion.Euler(0, (i - 5) * 4f, 0) * new Vector3(0.0f, 0.005f, 0.1f + (i % 3) * 0.012f), new Vector3(0.024f, 0.006f, 0.014f), Herb);
            }
            Cyl("Bağ", g, new Vector3(0, 0, -0.03f), new Vector3(0.026f, 0.008f, 0.026f), Rope, new Vector3(90, 0, 0), false);
        }

        static void BuildComb(Transform t)
        {
            var g = Group("Tarak", t, new Vector3(0, 0.003f, 0), 12f).transform;
            var horn = M.Get("horn", new Color(0.32f, 0.22f, 0.14f), 0.55f);
            Box("Sırt", g, new Vector3(0, 0, 0.02f), new Vector3(0.13f, 0.006f, 0.022f), horn);
            for (int i = 0; i < 22; i++) Box("Diş", g, new Vector3(-0.06f + i * 0.0057f, 0, -0.008f), new Vector3(0.0025f, 0.004f, 0.034f), horn, null, false);
        }

        static void BuildBone(Transform t)
        {
            var g = Group("Kemik", t, new Vector3(0, 0.012f, 0), 30f).transform;
            Cyl("Gövde", g, Vector3.zero, new Vector3(0.022f, 0.07f, 0.022f), Bone, new Vector3(90, 0, 0));
            foreach (var z in new[] { -0.075f, 0.075f }) foreach (var x in new[] { -0.012f, 0.012f })
                    Sphere("Uç", g, new Vector3(x, 0, z), Vector3.one * 0.026f, Bone);
        }

        static void BuildPrint(Transform t)
        {
            var g = Group("İzKalıbı", t, Vector3.zero, 10f).transform;
            Box("Alçı", g, new Vector3(0, 0.01f, 0), new Vector3(0.14f, 0.02f, 0.3f), M.Get("plaster_cast", new Color(0.82f, 0.8f, 0.74f), 0.1f, 0f, M.NoiseTexture));
            Box("Taban", g, new Vector3(0, 0.0205f, 0.03f), new Vector3(0.08f, 0.002f, 0.2f), Mud, null, false);
            Box("Topuk", g, new Vector3(0, 0.0205f, -0.1f), new Vector3(0.07f, 0.002f, 0.06f), Mud, null, false);
            for (int i = 0; i < 5; i++) Cyl("Çivi", g, new Vector3((i % 2 - 0.5f) * 0.03f, 0.022f, -0.06f + i * 0.04f), new Vector3(0.008f, 0.0005f, 0.008f), Ink, null, false);
        }

        static void BuildStone(Transform t, int seed)
        {
            var g = Group("Taş", t, Vector3.zero).transform;
            var r = TownTerrain.Rock("Taş", g, new Vector3(0, 0.05f, 0), new Vector3(0.16f, 0.1f, 0.13f), Stone, seed, true);
            r.transform.localRotation = Quaternion.Euler(8, seed * 37 % 360, 5);
            Box("Kırık Yüz", g, new Vector3(0.05f, 0.08f, 0), new Vector3(0.06f, 0.002f, 0.05f), M.Get("stone_fresh", new Color(0.6f, 0.58f, 0.54f), 0.15f, 0f, M.NoiseTexture), new Vector3(0, 0, -25), false);
        }

        // ------------------------------------------------------------------ yeni türler
        static void BuildGun(Transform t, string name)
        {
            string n = name.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            if (n.Contains("kovan"))
            {
                // Boş pirinç kovan: yere düşmüş, yatık
                var k = Group("Kovan", t, new Vector3(0, 0.006f, 0), 25f).transform;
                Cyl("Gövde", k, Vector3.zero, new Vector3(0.012f, 0.022f, 0.012f), Brass, new Vector3(90, 0, 0), false);
                Cyl("Tabla", k, new Vector3(0, 0, -0.022f), new Vector3(0.014f, 0.002f, 0.014f), Brass, new Vector3(90, 0, 0), false);
                Cyl("Kapsül", k, new Vector3(0, 0, -0.0245f), new Vector3(0.005f, 0.0008f, 0.005f), Iron, new Vector3(90, 0, 0), false);
                Cyl("İsAğız", k, new Vector3(0, 0, 0.022f), new Vector3(0.0105f, 0.0006f, 0.0105f), Ink, new Vector3(90, 0, 0), false);
                return;
            }
            if (n.Contains("altıpatlar") || n.Contains("tabanca") || n.Contains("revolver"))
            {
                // Altıpatlar: yan yatmış; kabza, gövde, tambur, namlu, tetik korkuluğu
                var r = Group("Altıpatlar", t, new Vector3(0, 0.018f, 0), 15f).transform;
                Box("Gövde", r, new Vector3(0, 0, 0.0f), new Vector3(0.03f, 0.028f, 0.07f), Iron);
                Cyl("Tambur", r, new Vector3(0, 0, 0.01f), new Vector3(0.042f, 0.022f, 0.042f), Iron, new Vector3(90, 0, 0), false);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI / 3f;
                    Cyl("Yiv", r, new Vector3(Mathf.Cos(a) * 0.017f, Mathf.Sin(a) * 0.017f, 0.033f), new Vector3(0.007f, 0.0008f, 0.007f), Ink, new Vector3(90, 0, 0), false);
                }
                Cyl("Namlu", r, new Vector3(0, 0.006f, 0.1f), new Vector3(0.014f, 0.065f, 0.014f), Steel, new Vector3(90, 0, 0), false);
                Box("Arpacık", r, new Vector3(0, 0.015f, 0.16f), new Vector3(0.003f, 0.006f, 0.006f), Steel, null, false);
                Box("Kabza", r, new Vector3(0, -0.035f, -0.045f), new Vector3(0.026f, 0.075f, 0.032f), DarkWood, new Vector3(-22, 0, 0), false);
                Box("Kabza Pirinci", r, new Vector3(0, -0.071f, -0.062f), new Vector3(0.028f, 0.008f, 0.034f), Brass, new Vector3(-22, 0, 0), false);
                Box("Horoz", r, new Vector3(0, 0.022f, -0.04f), new Vector3(0.008f, 0.02f, 0.012f), Steel, new Vector3(30, 0, 0), false);
                Box("Korkuluk", r, new Vector3(0, -0.026f, -0.005f), new Vector3(0.006f, 0.004f, 0.04f), Brass, null, false);
                Box("Tetik", r, new Vector3(0, -0.02f, -0.012f), new Vector3(0.004f, 0.016f, 0.004f), Steel, new Vector3(15, 0, 0), false);
                return;
            }
            // Avcı tüfeği (ya da yalnız dipçiği): ceviz dipçik, kundak, mekanizma, uzun namlu
            bool stockOnly = n.Contains("dipçi");
            var g = Group("Tüfek", t, new Vector3(0, 0.025f, 0), 0f).transform;
            var walnut = M.Wood(new Color(0.3f, 0.17f, 0.09f));
            Box("Dipçik", g, new Vector3(0, -0.006f, -0.36f), new Vector3(0.04f, 0.075f, 0.24f), walnut, new Vector3(-6, 0, 0));
            Box("Dipçik Plakası", g, new Vector3(0, -0.013f, -0.482f), new Vector3(0.042f, 0.085f, 0.006f), Iron, new Vector3(-6, 0, 0), false);
            Box("Bilek", g, new Vector3(0, 0.004f, -0.21f), new Vector3(0.034f, 0.04f, 0.1f), walnut, null, false);
            if (stockOnly)
            {
                Box("Kırık Uç", g, new Vector3(0, 0.004f, -0.155f), new Vector3(0.036f, 0.044f, 0.012f), M.Wood(new Color(0.55f, 0.4f, 0.24f)), new Vector3(0, 14, 0), false);
                return;
            }
            Box("Mekanizma", g, new Vector3(0, 0.008f, -0.12f), new Vector3(0.032f, 0.036f, 0.09f), Iron);
            Box("Horoz", g, new Vector3(0, 0.032f, -0.15f), new Vector3(0.008f, 0.018f, 0.012f), Steel, new Vector3(25, 0, 0), false);
            Box("Kundak", g, new Vector3(0, -0.004f, 0.08f), new Vector3(0.034f, 0.026f, 0.3f), walnut, null, false);
            Cyl("Namlu", g, new Vector3(0, 0.014f, 0.17f), new Vector3(0.016f, 0.3f, 0.016f), Iron, new Vector3(90, 0, 0), false);
            Cyl("Harbi", g, new Vector3(0, -0.012f, 0.12f), new Vector3(0.005f, 0.22f, 0.005f), Steel, new Vector3(90, 0, 0), false);
            foreach (var z in new[] { 0.02f, 0.2f }) Box("Bilezik", g, new Vector3(0, 0.004f, z), new Vector3(0.038f, 0.034f, 0.01f), Brass, null, false);
            Box("Korkuluk", g, new Vector3(0, -0.02f, -0.12f), new Vector3(0.006f, 0.004f, 0.06f), Iron, null, false);
            Box("Kayış", g, new Vector3(0.022f, -0.03f, -0.05f), new Vector3(0.003f, 0.004f, 0.42f), Leather, null, false);
        }

        static void BuildBar(Transform t, string name)
        {
            string n = name.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            if (n.Contains("çivi"))
            {
                // Dövme nalbant çivileri: kare kesitli, sivri, başlıklı
                var c = Group("Çiviler", t, new Vector3(0, 0.004f, 0), 0f).transform;
                for (int i = 0; i < 3; i++)
                {
                    var one = Group("Çivi", c, new Vector3((i - 1) * 0.022f, 0, (i % 2) * 0.012f), i * 37f).transform;
                    Box("Şaft", one, Vector3.zero, new Vector3(0.004f, 0.004f, 0.05f), Iron, null, false);
                    Box("Baş", one, new Vector3(0, 0, -0.026f), new Vector3(0.009f, 0.006f, 0.006f), Iron, null, false);
                }
                return;
            }
            if (n.Contains("nal"))
            {
                // At nalı: bükülmüş demir yay, çivi delikleri
                var h = Group("Nal", t, new Vector3(0, 0.005f, 0), 20f).transform;
                for (int i = 0; i <= 10; i++)
                {
                    float a = Mathf.Lerp(-150f, 150f, i / 10f) * Mathf.Deg2Rad;
                    if (n.Contains("kırık") && i == 7) continue;
                    var p = new Vector3(Mathf.Sin(a) * 0.055f, 0, Mathf.Cos(a) * 0.06f);
                    Box("Yay", h, p, new Vector3(0.022f, 0.008f, 0.018f), Rust, new Vector3(0, a * Mathf.Rad2Deg, 0), false);
                    if (i % 2 == 1) Box("Delik", h, p + Vector3.up * 0.0042f, new Vector3(0.004f, 0.0005f, 0.006f), Ink, new Vector3(0, a * Mathf.Rad2Deg, 0), false);
                }
                return;
            }
            if (n.Contains("vana"))
            {
                // Demir vana: el çarkı, mil, flanş; çark eğik (zorlanmış)
                var v = Group("Vana", t, Vector3.zero, 0f).transform;
                Cyl("Flanş", v, new Vector3(0, 0.012f, 0), new Vector3(0.09f, 0.012f, 0.09f), Iron);
                Cyl("Gövde", v, new Vector3(0, 0.05f, 0), new Vector3(0.05f, 0.03f, 0.05f), Iron, null, false);
                Cyl("Mil", v, new Vector3(0, 0.11f, 0), new Vector3(0.008f, 0.04f, 0.008f), Steel, null, false);
                var wheel = Group("Çark", v, new Vector3(0, 0.15f, 0), 0f).transform;
                wheel.localRotation = Quaternion.Euler(9, 0, 4);
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f;
                    Box("Çember", wheel, Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 0.055f), new Vector3(0.03f, 0.008f, 0.008f), Rust, new Vector3(0, a, 0), false);
                }
                for (int i = 0; i < 3; i++) Box("Kol", wheel, Vector3.zero, new Vector3(0.11f, 0.006f, 0.006f), Rust, new Vector3(0, i * 60f, 0), false);
                Box("Kesik İz", v, new Vector3(0.025f, 0.05f, 0), new Vector3(0.002f, 0.022f, 0.03f), Steel, null, false);
                return;
            }
            if (n.Contains("sürgü"))
            {
                // Kapı sürgüsü: delikli plaka, iki kulak, sürgü demiri
                var s = Group("Sürgü", t, new Vector3(0, 0.006f, 0), 10f).transform;
                Box("Plaka", s, Vector3.zero, new Vector3(0.06f, 0.006f, 0.2f), Iron);
                foreach (var z in new[] { -0.06f, 0.06f }) Box("Kulak", s, new Vector3(0, 0.014f, z), new Vector3(0.03f, 0.022f, 0.016f), Iron, null, false);
                Cyl("Demir", s, new Vector3(0, 0.02f, 0.03f), new Vector3(0.012f, 0.13f, 0.012f), Rust, new Vector3(90, 0, 0), false);
                Box("Tutamak", s, new Vector3(0.016f, 0.02f, 0.0f), new Vector3(0.026f, 0.008f, 0.008f), Rust, null, false);
                for (int i = 0; i < 4; i++) Cyl("Vida", s, new Vector3((i % 2 - 0.5f) * 0.04f, 0.0035f, (i / 2 - 0.5f) * 0.17f), new Vector3(0.008f, 0.001f, 0.008f), Rust, null, false);
                return;
            }
            // Levye ya da bent demiri: uzun dövme demir, bir ucu yassı çatallı, bir ucu kıvrık
            bool melted = n.Contains("erimiş");
            var b = Group("Demir", t, new Vector3(0, 0.014f, 0), 0f).transform;
            Cyl("Gövde", b, Vector3.zero, new Vector3(0.022f, 0.3f, 0.022f), melted ? Iron : Rust, new Vector3(90, 0, 0));
            Box("Yassı Uç", b, new Vector3(0, -0.004f, 0.315f), new Vector3(0.032f, 0.008f, 0.05f), Iron, new Vector3(8, 0, 0), false);
            Box("Kıvrık Uç", b, new Vector3(0, 0.025f, -0.31f), new Vector3(0.02f, 0.06f, 0.02f), Rust, new Vector3(-35, 0, 0), false);
            if (melted)
                for (int i = 0; i < 4; i++) Sphere("Erimiş Damla", b, new Vector3((i % 2) * 0.012f, -0.006f, -0.05f + i * 0.04f), new Vector3(0.03f, 0.014f, 0.026f), M.Get("slag", new Color(0.18f, 0.14f, 0.12f), 0.6f, 0.6f));
        }

        static void BuildBeads(Transform t, int seed)
        {
            // Tespih: 33 tane, imame ve püskül; yüzeye gelişigüzel bırakılmış oval halka
            var g = Group("Tespih", t, new Vector3(0, 0.006f, 0), seed * 19 % 360).transform;
            var bead = M.Get(seed % 2 == 0 ? "bead_amber" : "bead_oltu", seed % 2 == 0 ? new Color(0.55f, 0.27f, 0.06f) : new Color(0.08f, 0.07f, 0.06f), 0.85f, 0f);
            for (int i = 0; i < 33; i++)
            {
                float a = i / 33f * Mathf.PI * 2f;
                float wob = Mathf.Sin(a * 3f + seed) * 0.008f;
                Sphere("Tane", g, new Vector3(Mathf.Cos(a) * (0.05f + wob), 0, Mathf.Sin(a) * (0.075f + wob)), Vector3.one * 0.011f, bead);
            }
            Cyl("İmame", g, new Vector3(0, 0, -0.094f), new Vector3(0.007f, 0.016f, 0.007f), bead, new Vector3(90, 0, 0), false);
            for (int i = 0; i < 6; i++)
                Box("Püskül", g, new Vector3((i - 2.5f) * 0.003f, 0, -0.125f), new Vector3(0.0015f, 0.0015f, 0.04f), Cloth(new Color(0.35f, 0.08f, 0.06f)), new Vector3(0, (i - 2.5f) * 4f, 0), false);
        }

        static void BuildSmoke(Transform t, string name)
        {
            string n = name.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            if (n.Contains("pipo"))
            {
                // Pipo: kök ağacından lüle, kavisli sap, ağızlık; içi boşaltılmış, külü yanında
                var p = Group("Pipo", t, new Vector3(0, 0.0f, 0), 30f).transform;
                var briar = M.Wood(new Color(0.32f, 0.16f, 0.08f));
                Cyl("Lüle", p, new Vector3(0, 0.028f, 0.0f), new Vector3(0.036f, 0.028f, 0.036f), briar);
                Cyl("Hazne", p, new Vector3(0, 0.0565f, 0.0f), new Vector3(0.026f, 0.0006f, 0.026f), Ink, null, false);
                Cyl("Sap", p, new Vector3(0, 0.016f, -0.06f), new Vector3(0.009f, 0.045f, 0.009f), briar, new Vector3(80, 0, 0), false);
                Cyl("Ağızlık", p, new Vector3(0, 0.024f, -0.118f), new Vector3(0.008f, 0.018f, 0.006f), Ink, new Vector3(80, 0, 0), false);
                for (int i = 0; i < 5; i++) Sphere("Kül", p, new Vector3(0.05f + i * 0.006f, 0.002f, 0.01f - i * 0.004f), new Vector3(0.012f, 0.004f, 0.01f), M.Get("ash", new Color(0.4f, 0.39f, 0.37f), 0.05f));
                return;
            }
            // Puro / izmarit: tütün yaprağı sarılı, kemer bandı, yanık ucu ve kül
            bool butt = n.Contains("izmarit");
            float half = butt ? 0.025f : 0.065f;
            var c = Group("Puro", t, new Vector3(0, 0.009f, 0), 40f).transform;
            var leaf = M.Get("cigar_leaf", new Color(0.36f, 0.2f, 0.1f), 0.15f, 0f, M.NoiseTexture);
            Cyl("Gövde", c, Vector3.zero, new Vector3(0.017f, half, 0.017f), leaf, new Vector3(90, 0, 0), false);
            Cyl("Bant", c, new Vector3(0, 0, -half * 0.6f), new Vector3(0.0175f, 0.006f, 0.0175f), Red("cigar_band", new Color(0.55f, 0.08f, 0.06f)), new Vector3(90, 0, 0), false);
            Cyl("Yanık Uç", c, new Vector3(0, 0, half), new Vector3(0.0172f, 0.004f, 0.0172f), Ink, new Vector3(90, 0, 0), false);
            Sphere("Kül", c, new Vector3(0.004f, -0.006f, half + 0.03f), new Vector3(0.022f, 0.006f, 0.03f), M.Get("ash", new Color(0.4f, 0.39f, 0.37f), 0.05f));
        }

        static void BuildFruit(Transform t, int seed)
        {
            // Elma: hafif basık, sapı ve yaprağı var; bir yanı ısırılmış
            var g = Group("Elma", t, new Vector3(0, 0.036f, 0), seed * 29 % 360).transform;
            var skin = M.Get("apple_skin", new Color(0.55f, 0.08f, 0.06f), 0.55f, 0f, M.NoiseTexture);
            Sphere("Gövde", g, Vector3.zero, new Vector3(0.075f, 0.068f, 0.075f), skin, true);
            Sphere("Isırık", g, new Vector3(0.033f, 0.004f, 0.0f), new Vector3(0.026f, 0.034f, 0.03f), M.Get("apple_flesh", new Color(0.86f, 0.78f, 0.55f), 0.2f));
            Cyl("Sap", g, new Vector3(0, 0.038f, 0), new Vector3(0.0025f, 0.01f, 0.0025f), DarkWood, new Vector3(12, 0, 0), false);
            Sphere("Yaprak", g, new Vector3(0.008f, 0.042f, 0.008f), new Vector3(0.022f, 0.003f, 0.011f), Herb);
        }

        static void BuildStain(Transform t, string name, int seed)
        {
            // Leke / kan izi: zemine ya da tezgâha yayılmış düzensiz birikinti ve sıçrama damlaları
            string n = name.ToLower(new System.Globalization.CultureInfo("tr-TR"));
            bool ink = n.Contains("mürekkep");
            bool blood = n.Contains("kan") || !ink;
            var mat = blood ? Blood : Ink;
            var g = Group("Leke", t, new Vector3(0, 0.0012f, 0), seed * 41 % 360).transform;
            var rnd = new System.Random(seed);
            float R() => (float)rnd.NextDouble();
            // Düz disk yerine zemine yatık, alfa kesimli sıçrama çıkartmaları: bir birikinti, iki yan sıçrama
            var tint = blood ? BloodTint : new Color(0.04f, 0.05f, 0.09f);
            void Splat(string nm, Vector3 p, float size, int v, Color c)
            {
                var q = SplatQuad(nm, g, M.Splatter(c, v, blood ? 0.55f : 0.7f));
                q.transform.localPosition = p;
                q.transform.localRotation = Quaternion.Euler(90, R() * 360f, 0);
                q.transform.localScale = Vector3.one * size;
            }
            Splat("Birikinti", Vector3.zero, 0.42f + R() * 0.12f, seed, tint);
            Splat("Sıçrama", new Vector3((R() - 0.5f) * 0.3f, 0.0004f, (R() - 0.5f) * 0.24f), 0.16f + R() * 0.08f, seed + 1, tint);
            Splat("Sıçrama", new Vector3((R() - 0.5f) * 0.34f, 0.0006f, (R() - 0.5f) * 0.26f), 0.1f + R() * 0.06f, seed + 2, tint);
            if (ink) Splat("Kan", new Vector3(0.06f, 0.0008f, 0.03f), 0.14f, seed + 3, BloodTint);
            if (n.Contains("ovulmuş") || n.Contains("silin")) Box("Ovma İzi", g, new Vector3(0, 0.0004f, 0), new Vector3(0.34f, 0.0012f, 0.06f), M.Get("stain_rubbed", new Color(0.32f, 0.12f, 0.1f), 0.2f), new Vector3(0, 25, 0), false);
        }

        static void BuildShard(Transform t, int seed)
        {
            // Kırık cam: keskin kenarlı, farklı büyüklükte birkaç parça; biri hafif kalkık
            var g = Group("Cam Kırıkları", t, new Vector3(0, 0.002f, 0), seed * 13 % 360).transform;
            var glass = M.Get("clue_glass_clear", new Color(0.72f, 0.8f, 0.78f), 0.97f, 0.05f);
            var rnd = new System.Random(seed);
            for (int i = 0; i < 6; i++)
            {
                float sx = 0.02f + (float)rnd.NextDouble() * 0.045f, sz = 0.015f + (float)rnd.NextDouble() * 0.035f;
                var pos = new Vector3(((float)rnd.NextDouble() - 0.5f) * 0.14f, 0.001f, ((float)rnd.NextDouble() - 0.5f) * 0.1f);
                Prism("Parça", g, pos, new Vector3(sx, 0.002f, sz), glass, (float)rnd.NextDouble() * 360f);
            }
            Box("Kalkık Parça", g, new Vector3(0.03f, 0.008f, 0.02f), new Vector3(0.04f, 0.002f, 0.028f), glass, new Vector3(14, 35, 0), false);
        }

        static void BuildPlank(Transform t)
        {
            var g = Group("Tahta", t, new Vector3(0, 0.015f, 0), 20f).transform;
            Box("Kalas", g, Vector3.zero, new Vector3(0.09f, 0.025f, 0.36f), Wood);
            Prism("KırıkUç", g, new Vector3(0, 0, 0.19f), new Vector3(0.09f, 0.025f, 0.04f), Wood, 0f);
            for (int i = 0; i < 2; i++) Cyl("Çivi", g, new Vector3(0, 0.014f, -0.14f + i * 0.02f), new Vector3(0.006f, 0.008f, 0.006f), Rust);
            Box("Leke", g, new Vector3(0.01f, 0.0128f, 0.05f), new Vector3(0.05f, 0.0008f, 0.09f), M.Get("stain_dark", new Color(0.12f, 0.06f, 0.04f), 0.3f), null, false);
        }
    }
}
