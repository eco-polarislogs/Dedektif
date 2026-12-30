using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DedektiflikRPG.Models;

namespace DedektiflikRPG.Services.AI;

/// <summary>
/// Yıkıkköy için yerel (çevrimdışı) Türkçe sorgu motoru. Gemini gerektirmez.
/// Sırasıyla: suçlama → başka bir köylüden söz etme → delil/silah → takip sorusu → hazır soru-cevaplara
/// anlamsal benzerlik → niyet (mazeret, taşkın, sebep, sır, meslek, görüş...) → karakterine uygun yönlendirme.
/// Her NPC kendi hikâyesiyle (Data/yikikkoy_story.json) konuşur; katil olan kişi baskı arttıkça çözülür.
/// </summary>
public static class YikikkoyAiEngine
{
    public sealed record Reply(string Text, string Emotion, int Stress);

    private static readonly CultureInfo Tr = new("tr-TR");

    // İsimlerden ayıklanacak unvanlar (soru içinde kişiyi ilk adından tanımak için)
    private static readonly HashSet<string> Titles = new()
    {
        "mezarlik", "bekcisi", "imam", "hoca", "hanim", "ogretmen", "fenerci", "ambarci", "kayikci", "balikci",
        "degirmenci", "hanci", "hamamci", "onbasi", "kahveci", "posta", "memuru", "seyis", "aktar", "demirci",
        "firinci", "dokumaci", "tabak", "muhtar", "bey", "deli", "kucuk", "bohcaci", "ciragi", "emekli", "topcu",
        "hamamcinin", "kizi", "reis"
    };

    // Meslek / lakapla anılma (ör. "imam ne yapıyordu?")
    private static readonly Dictionary<string, int> RoleWords = new()
    {
        ["bekci"] = 401, ["mezarlik"] = 401, ["imam"] = 402, ["hoca"] = 402, ["ogretmen"] = 404, ["fenerci"] = 405,
        ["ambarci"] = 406, ["balikci"] = 408, ["degirmenci"] = 409, ["hanci"] = 410, ["hamamci"] = 411,
        ["onbasi"] = 412, ["jandarma"] = 412, ["kahveci"] = 413, ["postaci"] = 414, ["memure"] = 414, ["seyis"] = 415,
        ["aktar"] = 416, ["sifaci"] = 416, ["demirci"] = 417, ["firinci"] = 418, ["dokumaci"] = 419, ["tabak"] = 420,
        ["muhtar"] = 421, ["hizir"] = 422, ["reis"] = 422, ["deli"] = 501, ["bohcaci"] = 503, ["cirak"] = 504, ["topcu"] = 505, ["cavus"] = 505
    };

    private static readonly HashSet<string> StopWords = new()
    {
        "mi", "mu", "ne", "bu", "su", "o", "ve", "de", "da", "bir", "sen", "siz", "ben", "biz", "icin", "ile", "gibi",
        "var", "yok", "mı", "musun", "misin", "misiniz", "musunuz", "mıydın", "miydin", "miydiniz", "muydun",
        "sana", "size", "bana", "seni", "sizi", "beni", "neler", "nedir", "peki", "ama", "ki", "cok", "daha"
    };

    // ------------------------------------------------------------------ giriş
    /// <summary>Önce Gemini (API anahtarı varsa), olmazsa yerel motor. Her iki yol da baskıyı ve konuşmayı oturuma yazar.</summary>
    public static async System.Threading.Tasks.Task<(Reply Reply, string Source)> AnswerHybridAsync(
        PlayerSession session, DedektiflikRPG.Core.Interfaces.IAIService ai, int npcId, int guiltyId, string question)
    {
        var story = YikikkoyStory.Instance;
        var history = session.RecentDialogs(npcId, 3);
        int stress = session.GetYikikkoyStress(npcId);
        HybridStoryAi.Person? person = null;
        var me = story.Suspect(npcId);
        if (me != null)
        {
            bool guilty = me.NpcId == guiltyId;
            person = new HybridStoryAi.Person("Yıkıkköy (taşkından sonra yarı terk edilmiş göl köyü, Kızıl Ay gecesi)", story.Victim,
                me.Name, me.Role, me.Age, me.Gender, me.Personality, $"{me.FloodLoss} {me.Daily}", me.Secret, me.Alibi, me.Motive,
                me.Relations.Select(r => $"{story.NameOf(r.Key)}: {r.Value}"), guilty,
                guilty ? $"Silahın: {me.WeaponName}. Yara: {me.Wound} Olan: {me.MurderStory}" : "", stress);
        }
        else if (story.Extra(npcId) is { } ex)
        {
            person = new HybridStoryAi.Person("Yıkıkköy", story.Victim, ex.Name, ex.Role, ex.Age, ex.Gender, "", ex.Background,
                "", "", "", Array.Empty<string>(), false, "", 0, ex.IsChild);
        }

        if (person != null)
        {
            var g = await HybridStoryAi.TryGeminiAsync(ai, person, history, question);
            if (g != null)
            {
                session.AddYikikkoyStress(npcId, g.StressIncrease);
                session.AddDialog(new DialogLog { NPCId = npcId, PlayerQuestion = question ?? "", NPCResponse = g.Dialogue, DetectedEmotion = g.Emotion, CreatedAt = DateTime.UtcNow });
                return (new Reply(g.Dialogue, g.Emotion, g.StressIncrease), "gemini");
            }
        }
        return (Answer(session, npcId, guiltyId, question ?? ""), "local");
    }

    public static Reply Answer(PlayerSession session, int npcId, int guiltyId, string question)
    {
        var story = YikikkoyStory.Instance;
        string raw = (question ?? "").Trim().ToLower(Tr);
        string ascii = TurkishTextEngine.NormalizeToAscii(raw);
        var tokens = Tokens(ascii);
        var history = session.RecentDialogs(npcId, 3);
        int stress = session.GetYikikkoyStress(npcId);

        Reply reply;
        var me = story.Suspect(npcId);
        // Sohbet niyeti (ortak katman): hal hatır, teşekkür/övgü, özür, veda, hava, hakaret, "sence katil kim?"
        var talkKind = ConversationIntents.Detect(ascii);
        var ex0 = me == null ? story.Extra(npcId) : null;
        var talk = me != null && talkKind != ConversationIntents.Kind.Greeting
            ? ConversationIntents.Answer(talkKind, me.Name, me.Role, npcId == guiltyId, stress, "yikikkoy", history, me.Secret, me.Personality, me.Age)
            : ex0 != null && talkKind != ConversationIntents.Kind.Greeting && talkKind != ConversationIntents.Kind.AskSuspicion
                ? ConversationIntents.Answer(talkKind, ex0.Name, ex0.Role, false, stress, "yikikkoy", history, null, ex0.IsChild ? "ürkek" : null, ex0.Age) : null;
        if (talk != null)
            reply = new Reply(talk.Value.Text, talk.Value.Emotion, talk.Value.Stress);
        else if (me != null && talkKind == ConversationIntents.Kind.AskSuspicion)
            reply = Suspicion(story, me, guiltyId, history.Count);
        else if (me != null)
            reply = SuspectAnswer(story, me, guiltyId, raw, ascii, tokens, history, stress);
        else
        {
            var extra = story.Extra(npcId);
            reply = extra != null
                ? ExtraAnswer(story, extra, guiltyId, raw, ascii, tokens, history)
                : new Reply("*Omuz silker* Ben bu köyden değilim amirim.", "Sakin", 0);
        }

        // Aynı cevabı üst üste vermesin; aynı soru tekrar sorulduysa masum sabırsızlanır, katil ezber cümlesini tekrarlar
        var rep = ConversationIntents.RepeatPrefix(ConversationIntents.RepeatCount(question ?? "", history), npcId == guiltyId, me?.Name ?? story.NameOf(npcId));
        if (rep != null) reply = reply with { Text = rep + reply.Text, Stress = reply.Stress + (npcId == guiltyId ? 3 : 1) };
        else if (history.FirstOrDefault()?.NPCResponse == reply.Text)
            reply = reply with { Text = "*Bir an susar* Bunu az önce söyledim amirim. " + reply.Text };

        session.AddYikikkoyStress(npcId, reply.Stress);
        session.AddDialog(new DialogLog { NPCId = npcId, PlayerQuestion = question ?? "", NPCResponse = reply.Text, DetectedEmotion = reply.Emotion, CreatedAt = DateTime.UtcNow });
        return reply;
    }

    /// <summary>"Sence katil kim?": masum yarı yarıya gerçek katili sezer, katil hep başkasını gösterir; kişinin o adam hakkındaki sözü eklenir.</summary>
    internal static Reply Suspicion(YikikkoyStory story, YikikkoySuspect me, int guiltyId, int turn)
    {
        var others = story.Suspects.Where(s => s.NpcId != me.NpcId).Select(s => s.NpcId).ToList();
        int target = ConversationIntents.SuspicionTarget(me.NpcId, guiltyId, others, turn);
        string name = story.NameOf(target);
        string rel = me.Relations.TryGetValue(target, out var l) ? " " + l : "";
        bool guilty = me.NpcId == guiltyId;
        string text = guilty
            ? $"*Sesini alçaltır* Ben olsam {name} ile konuşurdum amirim.{rel}"
            : $"*Bir süre susar* Bana sorarsanız amirim, {name} üzerinde durun.{rel}";
        return new Reply(text, guilty ? "Savunmacı" : "Ciddi", guilty ? 4 : 2);
    }

    // ------------------------------------------------------------------ şüpheliler
    private static Reply SuspectAnswer(YikikkoyStory story, YikikkoySuspect me, int guiltyId, string raw, string ascii,
        List<string> tokens, List<DialogLog> history, int stress)
    {
        bool guilty = me.NpcId == guiltyId;
        var killer = story.Suspect(guiltyId);
        bool witness = !guilty && killer != null && ((me.NpcId * 17) + guiltyId) % 5 < 2;
        string victim = story.VictimShort;

        if (tokens.Count == 0)
            return new Reply("*Sessizce yüzünüzü süzer* Bir şey soracaksanız sorun amirim.", "Sakin", 0);

        // 1) Doğrudan suçlama / itiraf baskısı
        if (Has(raw, ascii, "katil sensin", "sen oldurdun", "sen mi oldurdun", "itiraf et", "itiraf", "sen yaptin", "senin isin", "katilsin", "oldurdun mu", "suclusun"))
        {
            if (guilty)
                return stress >= 55
                    ? new Reply(me.GuiltyLine, "Panik", 30)
                    : new Reply($"*Yüzü kireç gibi olur* Ben mi? {me.Nervous} Hayır amirim, ben... ben öyle biri değilim.", "Panik", 25);
            return stress >= 35
                ? new Reply($"*Derin bir nefes alır* Peki, size bir şey itiraf edeyim ama katil olduğumu değil: {Confession(me)} Ama {victim}'e el kaldırmadım.", "Hüzünlü", 10)
                : new Reply($"*Öfkeyle doğrulur* Beni mi suçluyorsunuz? Bu köyde herkes {victim}'den nefret ederdi amirim! Ben {me.Alibi.TrimEnd('.').ToLower(Tr)}. Gidin delillere bakın.", "Öfkeli", 10);
        }

        // 2) Başka bir köylüden söz ediliyor mu?
        int other = MentionedPerson(story, ascii, me.NpcId);
        if (other > 0) return AboutPerson(story, me, other, guiltyId, guilty, witness);

        // 3) Kendi delilleri / cinayet aleti
        var clue = MentionedClue(me, ascii);
        bool weaponWords = me.WeaponKeywords.Any(k => ascii.Contains(TurkishTextEngine.NormalizeToAscii(k)));
        if (clue != null || weaponWords)
        {
            bool isWeapon = weaponWords || (clue != null && me.Clues.IndexOf(clue) == me.WeaponIndex);
            if (guilty && isWeapon)
                return new Reply($"*Gözleri bir an o yöne kayar* {me.Nervous} Ben... onu en son ne zaman gördüğümü hatırlamıyorum.", "Panik", 30);
            var prepared = BestPrepared(me.Rounds, tokens, 0.34, clue != null ? Tokens(TurkishTextEngine.NormalizeToAscii(clue.Name.ToLower(Tr))) : null);
            if (prepared != null) return new Reply(prepared, guilty ? "Gergin" : "Tedirgin", guilty ? 15 : 6);
            string desc = clue != null ? $"«{clue.Name}» {TurkishTextEngine.Q(clue.Name).Split(' ').Last()}? " : "";
            return guilty
                ? new Reply($"{desc}Her evde böyle şeyler olur amirim. Neden bunu bana soruyorsunuz? *Sesi titrer*", "Gergin", 18)
                : new Reply($"{desc}O benim işimin bir parçası amirim. İsterseniz alın, inceleyin; saklayacak bir şeyim yok.", "Sakin", 4);
        }

        // 4) Takip soruları (son konuşmaya bağlı)
        var follow = FollowUp(me, raw, ascii, history, guilty, witness, killer);
        if (follow != null) return follow;

        // 5) Hazır 20 soru-cevaptan en benzeri
        var best = BestPrepared(me.Rounds, tokens, 0.5, null);
        if (best != null) return new Reply(best, guilty ? "Tedirgin" : "Sakin", guilty ? 8 : 3);

        // 6) Niyetler
        if (Has(raw, ascii, "merhaba", "selam", "gunaydin", "iyi aksamlar", "kolay gelsin", "nasilsin", "nasilsiniz"))
            return new Reply(me.Greeting, "Sakin", 0);

        if (Has(raw, ascii, "nerede", "neredeydin", "neredeydiniz", "o gece", "cinayet gecesi", "saat kac", "ne yapiyordun", "ne yapiyordunuz", "mazeret", "kiminleydin", "gece yarisi"))
        {
            if (guilty) return new Reply($"{me.Alibi} *Gözlerini kaçırır* Kimse görmedi ama... bu köyde gece herkes yalnızdır.", "Gergin", 15);
            string seen = witness ? $" Bir de... gece yarısına doğru {killer!.Title} tarafında bir ışığın yanıp söndüğünü gördüm. Kime aitti bilmem." : "";
            return new Reply(me.Alibi + seen, "Sakin", 4);
        }

        if (Has(raw, ascii, "taskin", "sel", "bent", "kaybettin", "kaybettiniz", "kimi kaybettin", "olen", "yas", "aileni", "ailen", "cocugun", "cocuklarin", "esin", "kocan", "karin"))
            return new Reply(PreparedContaining(me.Rounds, "taşkın", "kaybet") ?? Closest(me.Rounds, me.FloodLoss), "Hüzünlü", 2);

        if (Has(raw, ascii, "neden", "sebep", "borc", "dusman", "kizgin", "nefret", "aranizda", "araniz", "tehdit", "ne istiyordu", "derdi"))
            return guilty
                ? new Reply($"{victim}'i sevmezdim, herkes bilir. {me.Motive} Ama sevmemek öldürmek değildir, değil mi amirim?", "Gergin", 14)
                : new Reply($"{me.Motive} Kızgındım, inkâr etmem. Ama {victim}'in düşmanı bütün köydü amirim.", "Sakin", 5);

        if (Has(raw, ascii, "nazif", "kurban", "tahsildar", "olen adam", "maktul"))
            return new Reply(PreparedContaining(me.Rounds, "Nazif") ?? $"{TurkishTextEngine.Q(victim)}? {me.Motive}", guilty ? "Tedirgin" : "Sakin", guilty ? 8 : 3);

        if (Has(raw, ascii, "sir", "sakliyorsun", "sakliyorsunuz", "gizli", "yalan", "dogruyu soyle", "sakladigin", "itiraf edecegin"))
            return stress >= 40 || !guilty
                ? new Reply($"*Uzun süre susar* Peki... {Confession(me)}", "Hüzünlü", guilty ? 15 : 8)
                : new Reply("Saklayacak bir şeyim yok amirim. Bu köyde herkesin bir yarası var, benimki de herkesinki kadar.", "Gergin", 12);

        if (Has(raw, ascii, "kac yasinda", "yasin", "yasiniz"))
            return new Reply($"{me.Age} yaşındayım amirim. Bu köyde yaşlanmak kolay, yaşamak zor.", "Sakin", 0);

        if (Has(raw, ascii, "ne is", "meslek", "kimsin", "kimsiniz", "gunun", "ne yaparsin", "ne yaparsiniz", "isin ne", "calisiyorsun", "hayatin"))
            return new Reply(me.Daily, "Sakin", 0);

        if (Has(raw, ascii, "kimden suphe", "katil kim", "sence kim", "sizce kim", "kim oldurdu", "suphelen", "kim yapti", "kim yapmis"))
        {
            if (guilty)
            {
                var scape = Scapegoat(story, me);
                return new Reply($"Bence {TurkishTextEngine.Dative(scape.Name)} bakın. O gece {scape.Title} tarafında dolaşıyordu, tuhaftı.", "Tedirgin", 12);
            }
            if (witness) return new Reply($"Kimseyi suçlamam ama... {killer!.Title} tarafından gelen sesleri araştırın amirim. O gece orada bir şeyler oldu.", "Ciddi", 5);
            return new Reply(PreparedContaining(me.Rounds, "şüphe") ?? "Bu köyde herkesin bir sebebi vardı amirim. Ben kimseyi göstermem, günaha girerim.", "Sakin", 3);
        }

        if (Has(raw, ascii, "korkuyor", "uzgun", "pisman", "aglad", "hissediyor", "mutlu"))
            return new Reply(guilty ? "*Ellerine bakar* Korkuyorum amirim. Ama katilden değil... kendimden." : "Üzgünüm amirim, ama Nazif için değil. Bu köy için. Ölülerimiz için.", guilty ? "Gergin" : "Hüzünlü", guilty ? 12 : 2);

        if (Has(raw, ascii, "arkadas", "kimi seversin", "kime guven", "yakin", "iliski"))
        {
            var rel = me.Relations.First();
            return new Reply(rel.Value, "Sakin", 2);
        }

        if (Has(raw, ascii, "kizil ay", "ay", "fener", "isik"))
            return new Reply(PreparedContaining(me.Rounds, "fener", "ay", "gördün") ?? "Kızıl ay doğunca köpekler uludu, fener bir ara söndü. Köyde herkes bunu konuşuyor amirim.", "Tedirgin", 3);

        if (Has(raw, ascii, "dogrula", "tanik", "sahit", "kim gordu", "goren var", "kanitla", "ispat", "kim bilir", "biri gordu"))
            return guilty
                ? new Reply("*Yutkunur* Doğrulayan... kimse yok amirim. O saatte kim uyanık olur ki? Ama yalan söylemiyorum.", "Gergin", 16)
                : new Reply(witness
                    ? $"Kimse yemin etmez belki ama ben biliyorum nerede olduğumu. Siz asıl {killer!.Title} tarafında o saatte uyanık olanı arayın."
                    : "Bu köyde gece herkes kendi yasıyla yalnızdır amirim, şahidim yok. Ama delillerime bakın; beni yalanlayan bir şey bulamazsınız.", "Sakin", 4);

        if (Has(raw, ascii, "hava", "soguk", "yagmur", "ruzgar", "cay", "kahve", "yemek", "ac misin"))
            return new Reply(guilty
                ? "*Dalgın dalgın göle bakar* Hava mı? Bu köyde üç yıldır kimse ısınamadı amirim. Ama siz buraya havadan söz etmeye gelmediniz, değil mi?"
                : $"*Hafifçe gülümser, sonra yüzü düşer* Taşkından beri göl hep soğuk amirim. {me.Daily.Split('.').First()}. Hayat böyle geçiyor işte.", guilty ? "Tedirgin" : "Sakin", guilty ? 5 : 0);

        // 7) Karakterine uygun yönlendirme
        return new Reply($"*{(guilty ? "Sesi titrer" : "Omuz silker")}* Ne demek istediğinizi tam anlamadım amirim. O geceyi, {victim}'i ya da bulduğunuz delilleri sorun, bildiğimi anlatırım.", guilty ? "Tedirgin" : "Sakin", guilty ? 6 : 0);
    }

    private static Reply AboutPerson(YikikkoyStory story, YikikkoySuspect me, int other, int guiltyId, bool guilty, bool witness)
    {
        string name = story.NameOf(other);
        if (me.Relations.TryGetValue(other, out var line))
        {
            string extra = !guilty && witness && other == guiltyId ? " Ama o gece onu yerinde göremedim, bunu da söyleyeyim." : "";
            return new Reply(line + extra, "Sakin", 3);
        }
        if (guilty)
            return new Reply($"{TurkishTextEngine.Q(name)}? *Hızla atılır* Ondan şüphelenmekte haklısınız amirim, o gece çok tuhaftı.", "Tedirgin", 10);
        if (witness && other == guiltyId)
            return new Reply($"{name}... *Sesini alçaltır* O gece onu yerinde göremedim. Bundan fazlasını söylemem, günahını almam.", "Ciddi", 5);
        var o = story.Suspect(other);
        string about = o != null ? $"{o.Title} onun yeridir. Taşkın onu da yaktı, herkesi yaktığı gibi." : "Bu köyde herkes birbirini tanır ama kimse kimsenin içini bilmez.";
        return new Reply($"{TurkishTextEngine.Q(name)}? Çok konuşmayız amirim. {about}", "Sakin", 2);
    }

    private static Reply? FollowUp(YikikkoySuspect me, string raw, string ascii, List<DialogLog> history, bool guilty, bool witness, YikikkoySuspect? killer)
    {
        var last = history.FirstOrDefault();
        if (last == null || ascii.Split(' ').Length > 6) return null;
        string lastQ = TurkishTextEngine.NormalizeToAscii(last.PlayerQuestion.ToLower(Tr));

        if (Has(raw, ascii, "kanitla", "ispatla", "sahidin", "kim gordu", "goren var", "nasil inanayim", "emin misin", "yalan soyluyorsun"))
            return guilty
                ? new Reply("*Yutkunur* Şahidim... şahidim yok amirim. Ama yalan söylemiyorum. Neden bana inanmıyorsunuz?", "Gergin", 18)
                : new Reply(witness ? $"Şahidim kızıl ay amirim. Ama gidin {killer!.Title} tarafına sorun; o gece uyanık olan biri varsa oradadır." : "Şahidim yok, bu köyde gece kimse kimseyi görmez. Ama delillerime bakın, beni yalanlayan bir şey bulamazsınız.", "Sakin", 5);

        if (Has(raw, ascii, "neden", "niye", "nicin", "sebebi ne"))
        {
            if (lastQ.Contains("nere") || lastQ.Contains("gece"))
                return new Reply(guilty ? "Neden mi? *Durur* Uyuyamadım amirim. Bu köyde kimse uyuyamıyor." : $"Çünkü her gece öyle yaparım amirim. {me.Daily.Split('.').First()}.", guilty ? "Tedirgin" : "Sakin", guilty ? 10 : 2);
            return new Reply(me.Motive, guilty ? "Gergin" : "Sakin", guilty ? 10 : 3);
        }

        if (Has(raw, ascii, "sonra", "sonra ne oldu", "devam et", "anlat", "baska"))
            return new Reply(guilty ? "Sonrası... sonrası yok amirim. Yattım. *Ellerini ovuşturur*" : (PreparedContaining(me.Rounds, "gece") ?? "Sonra sabah oldu, Hüsnü bağırdı, hepimiz iskeleye koştuk."), guilty ? "Tedirgin" : "Sakin", guilty ? 8 : 2);

        return null;
    }

    // ------------------------------------------------------------------ yan karakterler
    private static Reply ExtraAnswer(YikikkoyStory story, YikikkoyExtra me, int guiltyId, string raw, string ascii,
        List<string> tokens, List<DialogLog> history)
    {
        var killer = story.Suspect(guiltyId);
        bool knows = killer != null && (me.NumericId + guiltyId) % 2 == 0;
        string sir = me.IsChild ? "amca" : "amirim";

        int other = MentionedPerson(story, ascii, me.NumericId);
        if (other > 0)
        {
            var prepared = BestPrepared(me.Rounds, tokens, 0.34, Tokens(TurkishTextEngine.NormalizeToAscii(story.NameOf(other).ToLower(Tr))));
            if (prepared != null) return new Reply(prepared, "Sakin", 2);
            if (knows && other == guiltyId)
                return new Reply($"{TurkishTextEngine.Q(story.NameOf(other))}? *Etrafına bakınır* O gece onu iskele yolunda gördüm sanki {sir}. Ama karanlıktı.", "Tedirgin", 4);
            return new Reply($"{TurkishTextEngine.Q(story.NameOf(other))}? Tanırım {sir}, bu köyde herkes birbirini tanır. Ama içini bilmem.", "Sakin", 1);
        }

        var best = BestPrepared(me.Rounds, tokens, 0.5, null);
        if (best != null) return new Reply(best, "Sakin", 1);

        if (Has(raw, ascii, "ne gordun", "ne duydun", "o gece", "kimden suphe", "katil kim", "sence kim", "gece yarisi", "nerede"))
        {
            string hint = knows
                ? $"O gece {killer!.Title} tarafında geç saate kadar bir ışık yandı {sir}. Sonra söndü, iskeleye doğru biri yürüdü."
                : "O gece iskele yolundan gıcırdayan bir şey geçti, kimin olduğunu göremedim.";
            return new Reply($"*Etrafına bakınır* Ben kimseyi suçlamam {sir}... Ama size bir şey söyleyeyim: {hint}", "Tedirgin", 4);
        }

        if (Has(raw, ascii, "kimsin", "adin", "ne is", "taskin", "ailen", "kaybettin"))
            return new Reply(Has(raw, ascii, "taskin", "ailen", "kaybettin") ? Closest(me.Rounds, me.Background) : me.Rounds[0].A, "Sakin", 1);

        if (Has(raw, ascii, "merhaba", "selam", "nasilsin"))
            return new Reply(me.Greeting, "Sakin", 0);

        return new Reply($"Bunu bilmiyorum {sir}. Ama o geceyi sorarsanız, gördüğümü anlatırım.", "Sakin", 0);
    }

    // ------------------------------------------------------------------ yardımcılar
    private static List<string> Tokens(string ascii) =>
        ascii.Split(new[] { ' ', '.', ',', '?', '!', ';', ':', '-', '\'', '"', '«', '»', '’', '/', '(', ')' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(t => !StopWords.Contains(t))
            .Select(TurkishTextEngine.Stem)
            .Select(t => t.Length > 5 ? t[..5] : t)
            .Where(t => t.Length >= 2)
            .Distinct()
            .ToList();

    /// <summary>
    /// Katı niyet eşleştirme: çok kelimeli ifade cümlede aynen geçmeli, tek kelime ise bir kelimenin başında
    /// (Türkçe ekleri tolere ederek) bulunmalı. Harf hatası toleransı yoktur; yanlış niyet tetiklemesini önler.
    /// </summary>
    private static bool Has(string raw, string ascii, params string[] concepts)
    {
        string text = " " + string.Join(' ', ascii.Split(WordSplit, StringSplitOptions.RemoveEmptyEntries)) + " ";
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var c in concepts)
        {
            string n = TurkishTextEngine.NormalizeToAscii(c.ToLower(Tr)).Trim();
            if (n.Length == 0) continue;
            if (n.Contains(' ')) { if (text.Contains(" " + n)) return true; }
            else if (n.Length <= 3 ? words.Contains(n) : words.Any(w => w.StartsWith(n))) return true;
        }
        return false;
    }

    private static readonly char[] WordSplit = { ' ', '.', ',', '?', '!', ';', ':', '-', '\'', '"', '’', '/', '(', ')' };

    /// <summary>Hazır soru-cevaplar içinde soruya en çok benzeyeni döndürür (kök örtüşmesi).</summary>
    private static string? BestPrepared(List<(string Q, string A)> qa, List<string> tokens, double threshold, List<string>? mustHave)
    {
        if (tokens.Count == 0) return null;
        string? best = null;
        double bestScore = 0;
        foreach (var (q, a) in qa)
        {
            var qt = Tokens(TurkishTextEngine.NormalizeToAscii(q.ToLower(Tr)));
            if (qt.Count == 0) continue;
            if (mustHave != null && mustHave.Count > 0 && !mustHave.Any(m => qt.Contains(m) || Tokens(TurkishTextEngine.NormalizeToAscii(a.ToLower(Tr))).Contains(m)))
                continue;
            int common = tokens.Count(t => qt.Contains(t));
            double score = common / (double)Math.Max(qt.Count, Math.Min(tokens.Count, 4));
            if (mustHave != null) score += 0.2;
            if (common >= (mustHave != null ? 1 : 2) && score > bestScore) { bestScore = score; best = a; }
        }
        return bestScore >= threshold ? best : null;
    }

    private static string? PreparedContaining(List<(string Q, string A)> qa, params string[] words) =>
        qa.Where(x => words.Any(w => x.Q.Contains(w, StringComparison.OrdinalIgnoreCase))).Select(x => x.A).FirstOrDefault();

    private static int MentionedPerson(YikikkoyStory story, string ascii, int selfId)
    {
        var words = ascii.Split(new[] { ' ', '.', ',', '?', '!', '\'', '’', '"' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (var (id, key) in PersonKeys(story))
        {
            if (id == selfId) continue;
            if (words.Any(w => w == key || (w.StartsWith(key) && w.Length <= key.Length + 4))) return id;
        }
        foreach (var w in words)
            foreach (var (role, id) in RoleWords)
                if (id != selfId && (w == role || (w.StartsWith(role) && w.Length <= role.Length + 4))) return id;
        return 0;
    }

    private static List<(int Id, string Key)>? _keys;
    private static List<(int Id, string Key)> PersonKeys(YikikkoyStory story) => _keys ??=
        story.Suspects.Select(s => (s.NpcId, s.Name))
            .Concat(story.Extras.Select(e => (e.NumericId, e.Name)))
            .Select(p => (p.Item1, TurkishTextEngine.NormalizeToAscii(p.Item2.ToLower(Tr)).Split(' ').FirstOrDefault(w => !Titles.Contains(w)) ?? ""))
            .Where(p => p.Item2.Length >= 3)
            .ToList();

    private static YikikkoyClue? MentionedClue(YikikkoySuspect me, string ascii)
    {
        var q = Tokens(ascii);
        return me.Clues
            .Select(c => (c, hit: Tokens(TurkishTextEngine.NormalizeToAscii(c.Name.ToLower(Tr))).Count(t => t.Length >= 4 && q.Contains(t))))
            .Where(x => x.hit > 0)
            .OrderByDescending(x => x.hit)
            .Select(x => x.c)
            .FirstOrDefault();
    }

    private static YikikkoySuspect Scapegoat(YikikkoyStory story, YikikkoySuspect me)
    {
        var s = story.Suspects[(me.NpcId * 7) % story.Suspects.Count];
        return s.NpcId == me.NpcId ? story.Suspects[(me.NpcId * 7 + 1) % story.Suspects.Count] : s;
    }

    /// <summary>Sırrını kendi ağzından anlatan hazır cevap (3. ve 4. turlar arasında, sır metnine en yakın olan).</summary>
    private static string Confession(YikikkoySuspect me) => Closest(me.Rounds.Skip(8).Take(8).ToList(), me.Secret);

    /// <summary>Verilen metne kelime olarak en çok benzeyen hazır cevap (birinci şahıs anlatım için).</summary>
    private static string Closest(List<(string Q, string A)> qa, string text)
    {
        var t = Tokens(TurkishTextEngine.NormalizeToAscii(text.ToLower(Tr)));
        return qa.OrderByDescending(x => Tokens(TurkishTextEngine.NormalizeToAscii((x.Q + " " + x.A).ToLower(Tr))).Count(t.Contains))
                 .Select(x => x.A).FirstOrDefault() ?? text;
    }
}
