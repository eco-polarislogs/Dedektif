using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Dedektif3D.Core
{
    /// <summary>
    /// Web'deki son iki kasabanın kendine özgü kuralları (YikikkoyEngine NIGHT, KaraormanEngine) 3D'ye uyarlanmış hâli.
    ///
    /// YIKIKKÖY — Kızıl Ay gecesi: incelenen her bina gecenin bir saatidir.
    ///   4. binadan sonra göl, kurbanın borç defterinin sayfalarını iskeleye vurur (katil + iki rastgele isim).
    ///   5 / 8 / 10. binadan sonra kıyı binaları sular altında kalır (girilmemişse kapanır), göl yükselir.
    ///   12. binadan sonra ay batar: kapı açan olmaz, suçlama panosu açılır.
    ///
    /// KARAORMAN — sis ve Gece Çizelgesi: bir orman noktasından ötekine her yürüyüş bir adımdır.
    ///   Sis her adımda kalınlaşır; 9. adımda Çetin bir fenerin peşinden sise girer ve dönmez; 16. adımda sis kapanır.
    ///   Ceset Sis Bataklığı'nda bulununca Gece Çizelgesi açılır: herkes gece yarısı bulunduğu yere yerleştirilir,
    ///   iki doğrulama hakkı vardır; Ulu Çam'a konan kişi suçlanmış olur. Final: 5 kart (Kara Defter dahil).
    /// </summary>
    public partial class GameManager
    {
        bool IsYikik => GameData.Current != null && GameData.Current.Id == "yikikkoy";
        bool IsKara => GameData.Current != null && GameData.Current.Id == "karaorman";

        // ------------------------------------------------------------------ Yıkıkköy
        const int MoonSetAt = 12, LedgerAt = 4, LedgerClueId = 4999;
        static readonly (int at, string[] keys)[] Floods =
        {
            (5, new[] { "iskele_ambari", "balikci_barakasi" }),
            (8, new[] { "kayikhane", "su_degirmeni" }),
            (10, new[] { "gol_feneri" }),
        };
        int _nightAnnounced;
        bool _moonHandled;
        float _lakeBaseY = float.NaN;

        // ------------------------------------------------------------------ Karaorman
        public const int FogLimit = 16, CetinGoneAt = 9;
        public int ForestSteps { get; private set; }
        public bool CetinGone { get; private set; }
        public bool FogClosed { get; private set; }
        public bool BodyFound { get; private set; }
        public int ChecksLeft { get; private set; } = 2;
        public readonly HashSet<string> VisitedNodes = new HashSet<string>();
        public readonly Dictionary<int, string> Placements = new Dictionary<int, string>();
        string _lastNode;
        GameObject _cetin;

        void ResetStoryState()
        {
            _nightAnnounced = 0; _moonHandled = false;
            ForestSteps = 0; CetinGone = FogClosed = BodyFound = false; ChecksLeft = 2;
            VisitedNodes.Clear(); Placements.Clear(); _lastNode = null;
            DayNightCycle.StoryFogBoost = 1f;
            if (_cetin != null) _cetin.SetActive(true);
            UI.KaraormanTimeline.Close();
            ApplyStoryClueTexts();
            if (IsYikik) _nightAnnounced = NightStageReached(VisitedCount);   // kayıttan dönüşte eski duyurular tekrarlanmaz
            ApplyNight(false);
            if (IsKara && !Application.isBatchMode && PlayerPrefs.GetInt("kr_guide_seen", 0) == 0)
                Delay(2.5f, () => { if (IsKara && !_caseClosed) ShowKaraormanGuide(); });
        }

        /// <summary>Karaorman ilk girişte "Nasıl oynanır?" kartı (web'deki rehber kartının aynısı). Bir kez gösterilir.</summary>
        public void ShowKaraormanGuide()
        {
            var cards = new List<FinaleCard>
            {
                new FinaleCard { Title = "KARAORMAN — NASIL OYNANIR?", Body =
                    "Burada bina yok, kurban da yok: bir kayıp var. Orman sizi izlerle götürür.\n\n" +
                    "1. Noktaya yürü — Ormanda yalnızca bulunduğunuz yerin patikaları açıktır. Yürüyün, kulübelere girin.\n\n" +
                    "2. İz bul, patika aç — Delilleri inceleyin. Bazı izler yeni bir patika açar; Çetin haber verir.\n\n" +
                    "3. Konuş — Kafile üyelerine gece yarısı nerede olduklarını ve kimi gördüklerini sorun.\n\n" +
                    $"4. Sise dikkat — Yeni bir yere her yürüyüş sisi kalınlaştırır. {CetinGoneAt}. adımda Çetin kaybolur, {FogLimit}. adımda sis kapanır.\n\n" +
                    "5. Tevfik'in izini sür — Zarfları yazan kâtip bu ormanda kayboldu. Onu ancak izleri takip ederek bulabilirsiniz.\n\n" +
                    "6. Gece Çizelgesi [F] — Zamanı gelince açılır. Herkesi gece yarısı bulunduğu yere koyarsınız; iki kez doğrulayabilirsiniz.\n\n" +
                    "İpucu: Çizelgede yalnızca kendi gözünüzle gördüğünüz yerler çıkar. Ormanı iyi dolaşın." }
            };
            UI.KaraormanTimeline.ShowCards(cards, () => { PlayerPrefs.SetInt("kr_guide_seen", 1); PlayerPrefs.Save(); }, "Anladım, Sise Gir");
        }

        /// <summary>Katile göre değişen delil metinleri: Yıkıkköy borç defteri, Karaorman hızar kayışı / fincanlar / Ulu Çam'daki iz.</summary>
        void ApplyStoryClueTexts()
        {
            var t = GameData.Current;
            if (t == null) return;
            if (IsYikik)
            {
                var ledger = GameData.Clue(LedgerClueId);
                if (ledger == null) return;
                var rnd = new System.Random(GuiltyId * 7919 + _caseToken);
                var pool = GameData.Npcs.Where(n => n.Id != GuiltyId).OrderBy(_ => rnd.Next()).Take(2).Select(n => n.Name).ToList();
                var killer = GameData.Npc(GuiltyId);
                if (killer != null) pool.Insert(rnd.Next(3), killer.Name);
                ledger.Description = $"Göl, kurbanın cebinden eksik çıkan borç defterinin üç yaprağını iskeleye vurdu. Mürekkep dağılmış; okunabilen tek satır: \"Kızıl Ay gecesi tahsil edilecek: {string.Join(", ", pool)}.\" Üç isimden biri o gece borcunu kanla kapattı.";
                return;
            }
            if (!IsKara) return;
            foreach (var d in t.Dynamic)
            {
                var c = GameData.Clue(d.Id);
                if (c != null) c.Description = d.Guilty.Contains(GuiltyId) ? d.IfGuilty : d.Innocent;
            }
            var trace = GameData.Clue(6992);
            var k = GameData.Npc(GuiltyId);
            if (trace != null)
                trace.Description = $"Çamın dibindeki ezilmiş otların arasında: {(k != null && !string.IsNullOrEmpty(k.Trace) ? k.Trace : "silinmiş izler")}. Biri burada uzun süre durmuş, sonra bataklığa doğru inmiş.";
        }

        string StoryStatus
        {
            get
            {
                if (IsYikik)
                {
                    int left = Mathf.Max(0, MoonSetAt - VisitedCount);
                    int flooded = FloodedKeys(VisitedCount).Count;
                    return (left == 0 ? "  •  AY BATTI" : $"  •  KIZIL AY: batmasına {left} bina") + (flooded > 0 ? $" ({flooded} bina sular altında)" : "");
                }
                if (IsKara)
                    return (FogClosed ? "  •  SİS KAPANDI" : $"  •  SİS: {FogLimit - ForestSteps} adım") + (CetinGone ? "  •  ÇETİN KAYIP" : "");
                return "";
            }
        }

        // =================================================================
        //  YIKIKKÖY
        // =================================================================
        static HashSet<string> FloodedKeys(int count)
        {
            var set = new HashSet<string>();
            foreach (var f in Floods) if (count >= f.at) foreach (var k in f.keys) set.Add(k);
            return set;
        }

        static int NightStageReached(int count)
        {
            int best = 0;
            foreach (var at in new[] { LedgerAt, 5, 8, 10, MoonSetAt }) if (count >= at) best = at;
            return best;
        }

        bool IsFlooded(BuildingDef def) => IsYikik && !IsVisited(def.NpcId) && FloodedKeys(VisitedCount).Contains(def.Key);

        void ApplyNight(bool announce)
        {
            if (!IsYikik || Town == null) return;
            int count = VisitedCount;
            var flooded = FloodedKeys(count);
            foreach (var def in GameData.Buildings)
                if (flooded.Contains(def.Key) && !IsVisited(def.NpcId) && Town.Buildings.TryGetValue(def.NpcId, out var b) && b.StatusLabel != null)
                    b.StatusLabel.text = "SULAR ALTINDA";
            if (Town.Lake != null)
            {
                if (float.IsNaN(_lakeBaseY) || Town.Lake.parent == null) _lakeBaseY = Town.Lake.localPosition.y;
                int stages = Floods.Count(f => count >= f.at);
                var p = Town.Lake.localPosition; p.y = _lakeBaseY + stages * 0.22f; Town.Lake.localPosition = p;
            }
            if (Town.OutdoorClues.TryGetValue(LedgerClueId, out var ledger))
            {
                var rc = GetClue(LedgerClueId);
                ledger.SetActive(count >= LedgerAt && (rc == null || !rc.InBag));
            }
            if (!announce) return;

            int stage = NightStageReached(count);
            if (stage <= _nightAnnounced) return;
            _nightAnnounced = stage;
            string text;
            if (stage == MoonSetAt) text = "Ay battı... Kayığım iskelede yok Dedektif Bey! Katil şafakla karşı kıyıya geçecek. Şimdi suçlayın, yoksa hiç.";
            else if (stage == LedgerAt) text = "Dedektif Bey, iskeleye bakın! Göl kıyıya bir şey vurdu... Islak kâğıtlar. Göl yalan söylemez demiştim.";
            else
            {
                var names = Floods.First(f => f.at == stage).keys.Select(k => GameData.Buildings.Find(b => b.Key == k)?.WebName).Where(n => n != null);
                text = $"Su yükseliyor! {string.Join(" ve ", names)} göle gömülüyor. Girmediğimiz yere artık giremeyiz.";
            }
            Delay(1.2f, () => { if (IsYikik) ShowHelper(text, GameData.Current.LocalHelperName); });
            if (stage == MoonSetAt && !_moonHandled)
            {
                _moonHandled = true;
                // Son girilen bina da incelenebilsin: pano, dedektif binadan çıktıktan sonra açılır
                StartCoroutine(MoonSetBoard());
            }
        }

        System.Collections.IEnumerator MoonSetBoard()
        {
            yield return new WaitForSeconds(4f);
            while (IsYikik && InsideBuilding && Phase == GamePhase.Playing && !_caseClosed) yield return new WaitForSeconds(0.5f);
            yield return new WaitForSeconds(1.5f);
            if (IsYikik && Phase == GamePhase.Playing && !_caseClosed) OpenAccuse();
        }

        bool StoryBlocksEntry(BuildingDef def)
        {
            if (IsYikik)
            {
                if (VisitedCount >= MoonSetAt)
                {
                    ShowHelper("Ay battı Dedektif Bey. Bu karanlıkta kapı açan olmaz. Elinizdekiyle karar verin; şafak sökmeden katil gölü geçer.", GameData.Current.LocalHelperName);
                    return true;
                }
                if (IsFlooded(def))
                {
                    var npc = GameData.Npc(def.NpcId);
                    ShowHelper($"{def.WebName} su altında kaldı. Göl içindekileri aldı, geri vermez. {npc?.Name} iskelede titriyor; onu suçlama panosunda bulursunuz.", GameData.Current.LocalHelperName);
                    return true;
                }
            }
            if (IsKara && FogClosed)
            {
                UI.Monologue("Sis kapandı. Bir adım daha atarsam ben de kaybolurum. Elimdekilerle çizelgeyi doldurmalıyım.");
                if (BodyFound) UI.KaraormanTimeline.Open(this);
                return true;
            }
            return false;
        }

        // =================================================================
        //  KARAORMAN
        // =================================================================
        void TickForest()
        {
            if (!IsKara || InsideBuilding || Town == null || Player == null || _caseClosed) return;
            var me = Player.transform.position;
            string near = null; float best = 7.5f * 7.5f;
            foreach (var kv in Town.NodePositions)
            {
                var d = kv.Value - me; d.y = 0;
                if (d.sqrMagnitude < best) { best = d.sqrMagnitude; near = kv.Key; }
            }
            if (near == null || near == _lastNode) return;
            bool first = VisitedNodes.Add(near);
            if (_lastNode != null) { ForestSteps++; AfterForestStep(); }
            _lastNode = near;
            var node = GameData.Current.Nodes.Find(n => n.Key == near);
            if (node != null && first)
            {
                UI.Toast(node.Title.ToUpper(new System.Globalization.CultureInfo("tr-TR")));
                if (!string.IsNullOrEmpty(node.Desc)) Delay(0.8f, () => UI.Monologue(node.Desc, 7f));
            }
            MarkDirty();
        }

        void AfterForestStep()
        {
            DayNightCycle.StoryFogBoost = 1f + 1.6f * Mathf.Clamp01(ForestSteps / (float)FogLimit);
            if (ForestSteps == CetinGoneAt && !CetinGone)
            {
                ShowHelper("Amirim, derenin öbür yakasında bir fener ışığı gördüm. Ben bakıp geliyorum, siz izi bırakmayın! ...Amirim?", "Çetin");
                Delay(5.2f, () =>
                {
                    if (!IsKara) return;
                    CetinGone = true;
                    if (_cetin != null) _cetin.SetActive(false);
                    UI.Monologue("Çetin sise girdi ve dönmedi. Sesimi duymuyor. Bundan sonra yalnızım. Ya katili bulacağım ya da bu orman ikimizi de yutacak.", 9f);
                });
            }
            if (ForestSteps >= FogLimit && !FogClosed)
            {
                FogClosed = true;
                Delay(0.9f, () =>
                {
                    if (!IsKara) return;
                    UI.Monologue("Sis kapandı. Ağaçları bile göremiyorum. Elimdekilerle gece yarısını yeniden kurmalıyım.", 8f);
                    if (BodyFound) UI.KaraormanTimeline.Open(this);
                });
            }
            else if (ForestSteps == FogLimit - 3)
                Delay(0.7f, () => { if (IsKara) UI.Monologue("Sis dizlerime çıktı. Üç adım daha atabilirim, sonra yol kaybolur.", 6f); });
        }

        void OnStoryCorpse()
        {
            if (!IsKara || BodyFound) return;
            BodyFound = true;
            var k = GameData.Npc(GuiltyId);
            string body = $"Ölüm sebebi: {k?.Wound} Topuklarda sürüklenme izi: kâtip bataklıkta değil, başka bir yerde öldürülüp buraya taşınmış. Ölüm saati: gece yarısı civarı. Ceketin iç cebi yırtılmış; katil bir şey aramış ama bulamamış olabilir.";
            Delay(1.2f, () =>
            {
                if (!IsKara) return;
                if (CetinGone) UI.Monologue("Bu artık bir kayıp dosyası değil. " + body, 12f);
                else ShowHelper("Bu artık bir kayıp dosyası değil amirim. " + body, "Çetin");
            });
            Delay(9f, () => { if (IsKara) UI.Monologue("Gece Çizelgesi açıldı [F]. Kim gece yarısı neredeydi? Biri yalan söylüyor ve o yalan Ulu Çam'da bitiyor.", 9f); });
            MarkDirty();
        }

        /// <summary>Karaorman'da "BULDUM!" suçlama panosu yerine Gece Çizelgesi'ni açar.</summary>
        bool StoryAccuseOverride()
        {
            if (!IsKara) return false;
            if (!BodyFound) { ShowHelper("Henüz erken amirim. Önce Tevfik'in izini sürmeliyiz. Bataklık tarafında kargalar dönüyor...", CetinGone ? null : "Çetin"); return true; }
            UI.KaraormanTimeline.Open(this);
            return true;
        }

        public string NodeTitle(string key) => GameData.Current.Nodes.Find(n => n.Key == key)?.Title ?? key;

        /// <summary>Çizelgede seçilebilecek yerler: dedektifin gördüğü noktalar (haritadaki sırayla).</summary>
        public List<string> TimelinePlaces() => GameData.Current.Nodes.Select(n => n.Key).Where(VisitedNodes.Contains).ToList();

        string Truth(NpcDef n) => n.Id == GuiltyId ? GameData.Current.MurderNode : n.AlibiNode;

        int CorrectPlacements() => GameData.Npcs.Count(n => Placements.TryGetValue(n.Id, out var p) && p == Truth(n));

        /// <summary>Doğrulama: kaç kişinin doğru yerde olduğunu söyler, hangileri olduğunu söylemez. -1 = hak kalmadı.</summary>
        public int CheckTimeline()
        {
            if (ChecksLeft <= 0) return -1;
            ChecksLeft--;
            MarkDirty();
            return CorrectPlacements();
        }

        public struct FinaleCard { public string Title, Body; }

        /// <summary>Dosyayı kapat: final kartları ve kimin suçlanacağı.</summary>
        public List<FinaleCard> SealTimeline(out bool solved, out int accusedId)
        {
            string murder = GameData.Current.MurderNode;
            bool killerAtTree = Placements.TryGetValue(GuiltyId, out var gp) && gp == murder;
            var innocentAtTree = GameData.Npcs.Where(n => n.Id != GuiltyId && Placements.TryGetValue(n.Id, out var p) && p == murder).Select(n => n.Id).ToList();
            solved = killerAtTree && innocentAtTree.Count == 0;
            accusedId = solved ? GuiltyId : innocentAtTree.Count > 0 ? innocentAtTree[0] : GameData.Npcs.First(n => n.Id != GuiltyId).Id;
            var k = GameData.Npc(GuiltyId);
            int correct = CorrectPlacements(), total = GameData.Npcs.Count;
            var t = GameData.Current;
            var cards = new List<FinaleCard>();
            if (solved)
            {
                cards.Add(new FinaleCard { Title = "ÇİZELGE DOĞRU", Body = $"Gece yarısı Ulu Çam'da tek bir kişi vardı: {k.Name}.\n\n\"{k.GuiltyLine}\"" });
                cards.Add(new FinaleCard { Title = "O GECENİN HİKÂYESİ", Body = k.MurderStory });
                cards.Add(new FinaleCard { Title = "KARA DEFTER", Body = "Defterde dört isim, dört mühür:\n" + string.Join("\n", t.Keepsakes.Select(x => "•  " + x)) +
                    "\n\nHepsi Karaorman Kereste Ortaklığı adına toplanmış paralar. Son sayfada beş zarfın taslağı, hepsi Tevfik'in el yazısıyla. Dört kasabaya sizi o göndermişti; her birinde bir ortağın günahı açığa çıktı. Beşinci zarfı ölmeden önce yazdı: \"Gelmezsem beni sis aldı demektir. O zaman da gelin.\"" });
                cards.Add(new FinaleCard { Title = "SİS AÇILIYOR", Body = CetinGone
                    ? "Şafak söküyor. Sisin içinden bir fener ışığı yaklaşıyor. Çamurlu, titreyen, ama sağ: Çetin.\n\n\"Amirim... bütün gece bir fenerin peşinden yürüdüm. Sonunda anladım, fener bendim; beni geri getiren sizin sesinizdi.\""
                    : "Şafak söküyor. Çetin omzunuza dokunuyor: \"Bitti mi amirim?\"\n\nBitti." });
                cards.Add(new FinaleCard { Title = "BEŞ KASABA. BEŞ DOSYA.", Body = "Gizemli Kasaba. Gölgeşehir. Sisören. Yıkıkköy. Karaorman.\n\nOrtaklık dağıldı. Ulu Çam yerinde duruyor. Bir kâtibin mürekkebi, beş kasabanın susturduğu her şeyi yazdı.\n\nDAVA KAPANDI." });
                if (CetinGone && _cetin != null) _cetin.SetActive(true);
            }
            else
            {
                cards.Add(new FinaleCard { Title = "ÇİZELGE YANLIŞ", Body = $"Ulu Çam'ın dibinde gece yarısı bulunan kişi sizin gösterdiğiniz değildi. Gerçek katil: {k.Name}. ({total} kişiden {correct}'i doğru yerdeydi.)" });
                cards.Add(new FinaleCard { Title = "O GECENİN HİKÂYESİ", Body = k.MurderStory });
                cards.Add(new FinaleCard { Title = "FAİLİ MEÇHUL", Body = (CetinGone ? "Çetin sisin içinden dönmedi. " : "") + "Kafile şafakla yola çıktı; katil onlarla birlikte gitti. Dosyanın kapağına kırmızı bir damga basıldı: FAİLİ MEÇHUL.\n\nAma orman bekler. Sis her gece yeniden iner." });
            }
            return cards;
        }

        /// <summary>
        /// Çözülen her davanın kapanışı (Karaorman hariç: onun kendi finali var). Beş kasabayı tek hikâyeye bağlar:
        /// her kurbanın eşyasından "Karaorman Kereste Ortaklığı" mührü çıkar ve "T." imzalı zarf bir sonraki kasabayı gösterir.
        /// </summary>
        List<FinaleCard> EpilogueCards(NpcDef killer)
        {
            string k = killer != null ? killer.Name : "Katil";
            var cards = new List<FinaleCard>();
            void Add(string title, string body) => cards.Add(new FinaleCard { Title = title, Body = body });
            switch (GameData.TownId)
            {
                case "gizemli":
                    Add("ŞAFAK — GİZEMLİ KASABA", $"Yağmur sabaha karşı dindi. {k} karakolun nemli hücresinde, duvara bakıp tek kelime etmeden oturuyor.\n\nKasaba sabah pazarını yine kurdu; ama kimse Osman Bey'in kepenkleri inik dükkânının önünden geçerken başını kaldırmadı.\n\nÇetin şapkasındaki suyu silkeledi: \"İlk dosyamız amirim. Kapandı mı sizce, yoksa asıl şimdi mi açıldı?\"");
                    Add("KASADAKİ MAKBUZ", "Osman Bey'in kasasının dibinde, mühürlü bir makbuz buldunuz:\n\n\"Karaorman Kereste Ortaklığı — hisse bedeli alınmıştır.\"\n\nAltında dört imza yeri var. Biri Osman Bey'in; üçü boş. Makbuzu dosyaya iliştirdiniz. İçinizin neden ürperdiğini bilmiyorsunuz.");
                    Add("İMZASIZ ZARF", "Karakola döndüğünüzde masanızda bir zarf vardı. Pul yok, mühür yok. İçinde tek satır:\n\n\"Gölgeşehir'de Ekrem Bey'e bakın. Kasası Osman'ınkinden ağırdır. — T.\"\n\nÇetin zarfı lambaya tuttu: \"T. kim amirim? Bu adam cinayetten önce mi yazmış bunu?\"");
                    break;
                case "golge_sehir":
                    Add("ŞAFAK — GÖLGEŞEHİR", $"Fenerler birer birer söndü. {k} zincire vurulup şehrin dışına götürülürken sokaklarda kimse ses etmedi.\n\nBekçi Rıfat son fenerini üfleyip size döndü: \"Kırk yıldır bu taşlarda adalet bekledim Amirim. Bu sabah ilk defa geldiğini gördüm.\"");
                    Add("ÇELİK KASADAKİ SENET", "Ekrem Bey'in çelik kasasında bir senet: \"Karaorman Kereste Ortaklığı'ndaki payımın karşılığıdır.\"\n\nMührü Osman Bey'in makbuzuyla yan yana koydunuz. İki damga birbirinin aynısı. İki kasaba, iki ölü, tek mühür.");
                    Add("İKİNCİ ZARF", "Han odanızın kapı aralığından içeri itilmiş:\n\n\"Sisören'e gidin. Halil Efendi madenden kömür indirdiğini söyler; ormandan kereste indirir. Sis çok şey saklar. — T.\"\n\nÇetin bu kez gülmedi: \"Amirim, biri bizi bir yere doğru yürütüyor.\"");
                    break;
                case "sisoren":
                    Add("ŞAFAK — SİSÖREN", $"Sis bir saatliğine kalktı. Dağ ilk defa bütün çıplaklığıyla göründü. {k} jandarmalarla patikadan inerken kasabalılar pencerelerinden baktı.\n\nTüccar İlyas yanınızda durdu: \"Bu dağda sis kalkınca insanlar birbirinin yüzüne bakar Amirim. Bugün bakabiliyorlar.\"");
                    Add("MADEN DEFTERİNDEKİ BORÇ", "Halil Efendi'nin maden defterinde, kömür hesaplarının arasına sıkıştırılmış tek satır:\n\n\"Karaorman'a kereste borcu — ödenmedi.\"\n\nAynı mühür. Üç kasaba, üç ölü, tek ortaklık. Dosyaları üst üste koyduğunuzda masa daralıyor.");
                    Add("ÜÇÜNCÜ ZARF", "\"Yıkıkköy'de üç yıl önce bent yıkıldı, yirmi üç kişi öldü. Tamir parası Nazif'in cebine gitti. Kızıl Ay doğmadan yetişin. — T.\"\n\nÇetin zarfı katlayıp cebine koydu: \"Bu sefer cevabını ben bulacağım amirim. T. kim, öğreneceğim.\"");
                    break;
                case "yikikkoy":
                    Add("ŞAFAK — YIKIKKÖY", $"Ay battı, göl duruldu. {k} kayıkla karşı kıyıdaki karakola götürüldü.\n\nHızır Reis küreği bıraktı: \"Göl altı çocuğu hiç geri vermedi beyler. Ama bu gece bir gerçeği verdi.\"\n\nKöylüler mezarlıkta, Kadir Bekçi'nin gizlice diktiği altı küçük taşın başında toplandı. İlk defa birlikte ağladılar.");
                    Add("ISLAK SAYFA", "Nazif Bey'in borç defterinden gölün geri getirdiği son yaprak kurudu. Dağılmış mürekkebin altından bir mühür belirdi:\n\n\"Karaorman Kereste Ortaklığı.\"\n\nBendin tamir parası da ormana gitmiş. Dört kasaba, dört ölü. Hepsi aynı defterin sayfaları.");
                    Add("SON ZARF", "\"Dedektif Bey,\n\nDört kasabayı tek tek aydınlattınız. Hiçbirinde zarfı kimin gönderdiğini sormadınız.\n\nKaraorman'a gelin. Kereste kafilesi Kara Çam yolunda konaklıyor. Aradığınız defter bende. Yarın gece Ulu Çam'ın dibinde size teslim edeceğim.\n\nGelmezsem beni sis aldı demektir. O zaman da gelin.\n\n— T.\"");
                    break;
            }
            return cards;
        }

        /// <summary>Final kartları bitince: hâkim tokmağı, hapis sahnesi ve sonuç ekranı (çözüldüyse dava kapanır).</summary>
        public void FinishKaraorman(int accusedId) => Accuse(accusedId);
    }
}
