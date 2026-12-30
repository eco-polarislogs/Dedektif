using System.Collections.Generic;
using Dedektif3D.Core;
using Dedektif3D.Gameplay;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// İç mekânların yan karakterleri: binaya göre oturan ve ayakta duran insanlar (kahvehanede tavla oynayan, çay içen amcalar;
    /// bakkalda, fırında, aktarda sıra bekleyen müşteri; handa yolcu; mektepte çocuklar; muhtarlıkta, karakolda bekleyen kasabalı;
    /// evde aile). Her biriyle [E] ile kısa konuşulur: selam, kasabanın havası, dedikodu; arada gerçek katile dair belirsiz bir iz.
    /// Yerleşim odanın kenarlarındaki boşluğa yapılır, mobilyaya çarpan yer atlanır; şüpheli ve kapı önü boş kalır.
    /// </summary>
    public static class InteriorPatrons
    {
        static readonly string[] MaleNames = { "Rıza", "Nuri", "Hilmi", "Sabri", "Kâzım", "Ziya", "Cemal", "Recep", "Halil", "Şükrü", "Tevfik", "Lütfü", "Bekir", "Nazım", "Ömer", "Faik" };
        static readonly string[] FemaleNames = { "Hatice", "Şerife", "Naciye", "Emine", "Zehra", "Saadet", "Fatma", "Hayriye", "Cemile", "Münevver", "Nimet", "Seher" };

        /// <summary>Kasaba başına en çok yan karakter (21 binalı Yıkıkköy yükleme süresini şişirmesin).</summary>
        public const int MaxPerTown = 34;
        static int _count;
        public static void ResetTown() => _count = 0;

        static List<Vector3> _avoid = new List<Vector3>();

        const string SeeThrough = "GörüşŞeffafEngel";

        /// <summary>Oda katmanı atandıktan sonra çağrılır: yan karakter ve masa engelleri katman 2'ye (Ignore Raycast) alınır.</summary>
        public static void FixLayers(Transform root)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == SeeThrough) t.gameObject.layer = 2;
        }

        public static void Populate(Transform root, BuildingDef def, Vector2 fit, List<Vector3> avoid = null)
        {
            _avoid = avoid ?? new List<Vector3>();
            if (def == null || _count >= MaxPerTown) return;
            if (System.Environment.GetEnvironmentVariable("DEDEKTIF_NOPATRONS") == "1") return;   // test: yan karakterler kapalı
            string key = RuralBuildings.Base(def.Key ?? "");
            string town = GameData.Current != null ? GameData.Current.Id : "";
            if (town == "karaorman") return;   // ormanda kafile dışında kimse yok
            float hw = InteriorGenerator.W * fit.x * 0.5f, hd = InteriorGenerator.D * fit.y * 0.5f;
            int seed = Mathf.Abs((def.Key ?? "").GetHashCode());
            Physics.SyncTransforms();

            switch (key)
            {
                case "kahvehane":
                    // İki masa: birinde tavla, ötekinde çay ve gazete; masalarda ikişer amca
                    var centers = new List<Vector3>();
                    foreach (var z in new[] { -0.3f, 0.6f, -1.2f, 1.2f })
                        foreach (var x in new[] { -(hw - 1.7f), hw - 1.7f, -1.6f, 1.6f })
                            centers.Add(new Vector3(x, 0, z * fit.y));
                    int tables = 0;
                    foreach (var c in centers)
                    {
                        if (tables >= 2) break;
                        if (Blocked(root, c, 0.95f)) continue;
                        int t = tables++;
                        Table(root, c, t == 0);
                        for (int s = -1; s <= 1; s += 2)
                            Patron(root, def, c + new Vector3(s * 0.62f, 0, 0), s > 0 ? -90f : 90f, "sit", false, seed + t * 3 + s, true);
                    }
                    Patron(root, def, new Vector3(0.6f, 0, -hd + 2.2f), 20f, null, false, seed + 9, false);  // ayakta, kapı yanında sohbet eden
                    break;
                case "han":
                    Table(root, new Vector3(-(hw - 1.8f), 0, 0.2f), false);
                    Patron(root, def, new Vector3(-(hw - 1.8f) - 0.62f, 0, 0.2f), 90f, "sit", false, seed + 1, true);
                    Patron(root, def, new Vector3(-(hw - 1.8f) + 0.62f, 0, 0.2f), -90f, "sit", true, seed + 2, true);
                    Patron(root, def, new Vector3(hw - 1.4f, 0, -0.6f), -120f, "idle_arms", false, seed + 3, false);
                    break;
                case "mektep":
                    for (int i = 0; i < 4; i++)
                    {
                        var p = new Vector3(-1.8f + (i % 2) * 3.6f, 0, -0.8f + (i / 2) * 1.3f);
                        if (Blocked(root, p, 0.5f)) continue;
                        Box("Sıra", root, p + new Vector3(0, 0.36f, 0.42f), new Vector3(0.8f, 0.05f, 0.4f), M.Wood(new Color(0.35f, 0.24f, 0.14f)), null, false);
                        var kid = Patron(root, def, p, 0f, "sit", (i % 2) == 1, seed + i, true, child: true);
                    }
                    break;
                case "cami":
                    Patron(root, def, new Vector3(-1.2f, 0, 0.4f), 0f, "sit", false, seed + 1, false);
                    Patron(root, def, new Vector3(1.4f, 0, -0.2f), 10f, null, false, seed + 2, false);
                    break;
                case "muhtar": case "muhtarlik": case "karakol": case "jandarma_karakolu": case "postane": case "telgrafhane": case "hekim":
                {
                    // Gizemli'nin şehir binalarında (dar oda, masaya dizili deliller) bank sahnesi delillerin seçimini bozuyordu
                    if (def.Style != BuildingStyle.Rural) break;
                    // Duvar dibinde bank, sırasını bekleyen kasabalılar
                    var b = new Vector3(-(hw - 0.55f), 0, -0.4f);
                    if (!Blocked(root, b, 0.6f))
                    {
                        PropFactory.Bench(root, b, 90f);
                        Patron(root, def, b + new Vector3(0.1f, 0, -0.45f), 90f, "sit", false, seed + 1, false);
                        Patron(root, def, b + new Vector3(0.1f, 0, 0.45f), 90f, "sit", true, seed + 2, false);
                    }
                    break;
                }
                default:
                    if (key.Contains("evi") || key == "aga_konagi")
                    {
                        // Evde aile: masada oturan eş ya da yaşlı, köşede oynayan çocuk
                        Patron(root, def, new Vector3(hw - 1.6f, 0, 0.6f), -90f, "sit", (seed & 1) == 0, seed + 1, false);
                        if ((seed & 2) == 0) Patron(root, def, new Vector3(-(hw - 1.5f), 0, -0.5f), 60f, null, (seed & 4) == 0, seed + 2, false, child: true);
                    }
                    else
                    {
                        // Dükkân: tezgâha dönük bir iki müşteri; boş yer bulunana kadar odanın birçok noktası denenir
                        int n = 2;
                        int placed = 0;
                        var cand = new List<Vector3>();
                        foreach (var z in new[] { 0.6f, 0.1f, -0.6f, 1.0f, -1.2f })
                            foreach (var x in new[] { -1.0f, 1.0f, -1.7f, 1.7f, -(hw - 1.2f), hw - 1.2f, -2.4f, 2.4f })
                                cand.Add(new Vector3(x, 0, z * fit.y));
                        foreach (var p in cand)
                        {
                            if (placed >= n) break;
                            if (Blocked(root, p, 0.32f)) continue;
                            var face = new Vector3(0, 0, 2.6f * fit.y) - p;   // tezgâha / dükkâncıya dönük
                            float yaw = Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg + (placed == 0 ? 8f : -12f);
                            if (Patron(root, def, p, yaw, placed == 1 ? "idle_arms" : null, (seed + placed) % 3 == 0, seed + placed * 7, false) != null) placed++;
                        }
                    }
                    break;
            }
        }

        static bool Blocked(Transform root, Vector3 local, float r)
        {
            var w = root.TransformPoint(local);
            foreach (var a in _avoid)
            {
                var d = new Vector2(a.x - w.x, a.z - w.z);
                if (d.sqrMagnitude < (r + 1.0f) * (r + 1.0f)) return true;   // delil / saklama yeri / şüpheli: en az 1 m boşluk
            }
            return Physics.CheckCapsule(w + Vector3.up * (r + 0.05f), w + Vector3.up * 1.4f, r);
        }

        static void Table(Transform root, Vector3 c, bool tavla)
        {
            var wood = M.Wood(new Color(0.3f, 0.2f, 0.12f));
            Cyl("Masa", root, c + Vector3.up * 0.72f, new Vector3(0.75f, 0.025f, 0.75f), wood, null, false);
            var eng = new GameObject(SeeThrough); eng.transform.SetParent(root, false); eng.transform.localPosition = c + Vector3.up * 0.4f;
            eng.AddComponent<BoxCollider>().size = new Vector3(1.9f, 0.8f, 0.8f);
            Cyl("MasaAyağı", root, c + Vector3.up * 0.36f, new Vector3(0.08f, 0.36f, 0.08f), wood, null, false);
            for (int s = -1; s <= 1; s += 2)
            {
                Box("Tabure", root, c + new Vector3(s * 0.62f, 0.44f, 0), new Vector3(0.36f, 0.04f, 0.36f), wood, null, false);
                foreach (var dx in new[] { -0.14f, 0.14f })
                    foreach (var dz in new[] { -0.14f, 0.14f })
                        Box("TabureAyağı", root, c + new Vector3(s * 0.62f + dx, 0.21f, dz), new Vector3(0.035f, 0.42f, 0.035f), wood, null, false);
            }
            var tea = M.Get("tea_glass", new Color(0.55f, 0.18f, 0.06f), 0.92f);
            foreach (var dx in new[] { -0.22f, 0.22f })
            {
                Cyl("Çay", root, c + new Vector3(dx, 0.785f, 0.18f), new Vector3(0.05f, 0.04f, 0.05f), tea, null, false);
                Cyl("Tabak", root, c + new Vector3(dx, 0.75f, 0.18f), new Vector3(0.09f, 0.004f, 0.09f), M.Get("porcelain", new Color(0.86f, 0.84f, 0.8f), 0.6f), null, false);
            }
            if (tavla)
            {
                // Açık tavla: iki yarım, üçgen haneler, pullar
                var board = M.Wood(new Color(0.42f, 0.28f, 0.15f));
                for (int h = -1; h <= 1; h += 2)
                {
                    Box("TavlaYarısı", root, c + new Vector3(h * 0.13f, 0.745f, -0.05f), new Vector3(0.25f, 0.02f, 0.38f), board, null, false);
                    for (int k = 0; k < 6; k++)
                        Box("Hane", root, c + new Vector3(h * 0.13f + (k - 2.5f) * 0.038f, 0.756f, -0.15f), new Vector3(0.022f, 0.002f, 0.16f), M.Get(k % 2 == 0 ? "tavla_dark" : "tavla_light", k % 2 == 0 ? new Color(0.15f, 0.08f, 0.05f) : new Color(0.7f, 0.6f, 0.42f)), null, false);
                }
                for (int k = 0; k < 8; k++)
                    Cyl("Pul", root, c + new Vector3(-0.2f + (k % 4) * 0.045f + (k / 4) * 0.26f, 0.762f, 0.04f + (k % 2) * 0.05f), new Vector3(0.034f, 0.006f, 0.034f), M.Get(k < 4 ? "pul_white" : "pul_black", k < 4 ? new Color(0.82f, 0.78f, 0.7f) : new Color(0.06f, 0.05f, 0.05f), 0.5f), null, false);
                Box("Zar", root, c + new Vector3(0.02f, 0.765f, 0.12f), Vector3.one * 0.015f, M.Get("dice", new Color(0.9f, 0.88f, 0.84f), 0.4f), new Vector3(0, 30, 0), false);
            }
            else
                Box("Gazete", root, c + new Vector3(0.05f, 0.745f, -0.1f), new Vector3(0.3f, 0.004f, 0.4f), M.Get("newspaper", new Color(0.72f, 0.68f, 0.6f), 0.1f), new Vector3(0, 12, 0), false);
        }

        static PropFactory.PersonRig Patron(Transform root, BuildingDef def, Vector3 local, float yaw, string pose, bool female, int seed, bool seated, bool child = false)
        {
            if (_count >= MaxPerTown || (!seated && Blocked(root, local, 0.3f))) return null;
            _count++;
            string face = FaceLibrary.NextTownsfolkFace();
            var info = FaceLibrary.Info(face);
            if (info != null) female = info.Female;
            var coat = info != null ? FaceLibrary.Readable(info.Coat, 0.1f, 0.4f) : new Color(0.22f, 0.19f, 0.16f);
            var rig = PropFactory.BuildPerson("Müşteri", root, local, coat, new Color(0.2f, 0.18f, 0.15f), female, null, face, pose);
            rig.Root.localRotation = Quaternion.Euler(0, yaw, 0);
            if (child || (info != null && info.Child)) rig.Root.localScale = Vector3.one * 0.74f;
            else
            {
                // Herkes farklı: boy ve omuz farkı
                float h = 0.93f + (Mathf.Abs(seed * 37) % 15) * 0.01f, w = 0.94f + (Mathf.Abs(seed * 53) % 13) * 0.01f;
                rig.Root.localScale = new Vector3(w, h, w);
            }
            if (!seated) { var idle = rig.Root.gameObject.AddComponent<IdleSway>(); idle.rig = rig; }
            var talk = rig.Root.gameObject.AddComponent<PatronInteractable>();
            talk.rig = rig;
            string[] names = female ? FemaleNames : MaleNames;
            string first = names[Mathf.Abs(seed * 31 + (face ?? "").GetHashCode()) % names.Length];
            bool old = Mathf.Abs(seed) % 3 == 0;
            talk.displayName = child ? first : female ? (old ? first + " Teyze" : first + " Hanım") : (old ? first + " Amca" : first + " Efendi");
            talk.placeKey = RuralBuildings.Base(def.Key ?? "");
            talk.seed = seed;
            talk.child = child;
            talk.offset = Vector3.up * (seated ? 1.1f : 1.4f);
            talk.radius = 2.1f;
            // Engel: dedektif içinden geçmesin, ama fareyle arama ve kamera ışınları geçsin (katman 2, FixLayers)
            var eng = new GameObject(SeeThrough); eng.transform.SetParent(rig.Root, false);
            var col = eng.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, seated ? 0.7f : 0.9f, 0); col.height = seated ? 1.3f : 1.8f; col.radius = 0.28f;
            return rig;
        }
    }
}

namespace Dedektif3D.Gameplay
{
    using Dedektif3D.Core;
    using Dedektif3D.World;

    /// <summary>Dükkân ve evdeki yan karakter: [E] ile kısa söz (selam, dedikodu, kasabanın havası, arada belirsiz bir iz).</summary>
    public class PatronInteractable : Interactable
    {
        [System.NonSerialized] public PropFactory.PersonRig rig;
        public string displayName = "Kasabalı";
        public string placeKey = "";
        public int seed;
        public bool child;
        int _talks;

        public override string Prompt => $"{displayName} ile Konuş";
        public override float FocusPenalty => 1.5f;
        public override Color GlowColor => PersonGlow;
        public override string HoverTitle => displayName;
        public override string HoverAction => "Sol tık: konuş";
        public override Bounds HoverBounds => new Bounds(transform.position + Vector3.up * 0.9f, new Vector3(0.8f, 1.8f, 0.8f));
        public override void CollectGlowRenderers(List<Renderer> into) { if (rig != null) AddMeshRenderers(rig.Root, into); }

        public override void Interact()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.ShowHelper(Line(gm), displayName);
            _talks++;
            if (rig?.Human != null) rig.Human.Gesture(_talks % 2 == 0 ? "yes" : "interact");
        }

        string Line(GameManager gm)
        {
            string town = GameData.Current != null ? GameData.Current.Id : "";
            var npcs = GameData.Npcs;
            NpcDef Pick(int salt) => npcs.Count == 0 ? null : npcs[Mathf.Abs(seed * 13 + salt * 7 + _talks * 3) % npcs.Count];
            // Üçüncü konuşmada dedikodu, arada gerçek katile dair belirsiz bir iz (üçte bir), çoğu zaman yanlış kişiye işaret eden söylenti
            if (_talks % 3 == 1 && npcs.Count > 0)
            {
                var guilty = GameData.Npc(gm.GuiltyId);
                bool truth = Mathf.Abs(seed + _talks) % 3 == 0 && guilty != null;
                var who = truth ? guilty : Pick(5);
                if (who != null && who.Id == gm.GuiltyId && !truth) who = Pick(11);
                if (who != null)
                {
                    string[] g = child
                        ? new[] { $"Ben gördüm! O gece {who.Name} koşa koşa geçti, elinde bir şey vardı. Annem kimseye söyleme dedi...", $"{who.Name} bana kızdı, 'gece sokağa çıkma' dedi. Kendisi çıkıyordu ama!" }
                        : new[] { $"Benden duymuş olmayın ama o gece {who.Name} çok geç saatte sokaktaydı. Yağmurda ne işi var insanın?",
                                  $"{who.Name} son günlerde kimseyle konuşmuyor. Dertli mi, korkulu mu, bilemedim.",
                                  $"Kurbanla {who.Name} arasında eski bir hesap vardı derler. Doğrusunu Allah bilir.",
                                  $"{who.Name} bu sabah erkenden bir şeyler yaktı, dumanı buraya kadar geldi." };
                    return g[Mathf.Abs(seed + _talks) % g.Length];
                }
            }
            string weather = town == "golge_sehir" ? "Bu yağmur insanın içine işliyor, üç gündür dinmedi." : town == "sisoren" ? "Sis yine yamaçtan indi, iki adım ötesi görünmüyor." : town == "yikikkoy" ? "Göl rüzgârı kemiklere işliyor. Şu kızıl aya bakmayın, uğursuzdur." : "Çisenti eksik olmuyor bu kasabada.";
            string[] lines;
            switch (placeKey)
            {
                case "kahvehane":
                    lines = new[] { "*Pulu sertçe vurur* Şeş beş! Hoş geldin Dedektif Bey, bir çay söyleyelim mi?", $"*Bardağı karıştırır* {weather} Kahveden başka sığınak mı kaldı?", "Bu masada otuz yıldır tavla oynarız. Kim kimin borçlusu, hepsini bu masa bilir.", "*Gazeteyi indirir* İstanbul'dan haber yok, ama burada bir ölü var. Ondan başka konu mu konuşulur?" };
                    break;
                case "mektep":
                    lines = new[] { "Hocamız bugün erken bıraktı, herkes korkuyor.", "Siz polis misiniz? Benim babam da büyüyünce dedektif ol der!", "*Defterini saklar* Ödevimi yaptım, gerçekten!" };
                    break;
                case "han":
                    lines = new[] { "Yoldan geçiyordum, bu kasabada bir gece kalacaktım. Şimdi kimse bırakmıyor.", "Hancı fazla soru sormayın dedi. Siz de sormayın bari.", "Kervan yolu kapandı, sis yüzünden. Burada mahsur kaldık." };
                    break;
                case "cami":
                    lines = new[] { "*Tespihini çeker* Allah ölenin ruhunu şad etsin.", "Cemaat azaldı, herkes evine kapandı.", "Kim yaptıysa vicdanı onu rahat bırakmaz evlat." };
                    break;
                default:
                    lines = child
                        ? new[] { "*Utanarak saklanır* ...", "Top oynayacaktık, annem içeri çağırdı.", "Siz kötü adamı yakalayacak mısınız?" }
                        : new[] { "Selamün aleyküm Dedektif Bey. Kolay gelsin.", $"{weather}", "Sıramı bekliyorum, sonra hemen eve. Akşam olmadan sokakta kalmak istemem.", "Bu kasabada herkes herkesi tanır. Ama o geceden beri kimse kimseye güvenmiyor.", "*Sesini alçaltır* Sorarsanız kimse bir şey görmemiştir. Ama herkesin bir bildiği vardır." };
                    break;
            }
            return lines[Mathf.Abs(seed * 3 + _talks) % lines.Length];
        }
    }
}
