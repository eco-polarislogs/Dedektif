using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using DedektiflikRPG.Core.Interfaces;
using DedektiflikRPG.Models;

namespace DedektiflikRPG.Services.AI;

/// <summary>
/// Karaorman serbest sorgusu. Önce Gemini (API anahtarı varsa), olmazsa bu yerel Türkçe motor:
/// suçlama → başka şüpheliden söz → gece yarısı/mazeret → silah → defter/Tevfik → çam/sis → hazır cevaplara benzerlik.
/// Tanıklıklar katile göre değişir: bir şüpheli, yanında olduğunu söylediği kişi katilse "bir saat yoktu" der.
/// </summary>
public static class KaraormanAiEngine
{
    private static readonly CultureInfo Tr = new("tr-TR");
    private static YikikkoyStory Story => KaraormanStory.Story;

    public static async Task<(YikikkoyAiEngine.Reply Reply, string Source)> AnswerHybridAsync(PlayerSession session, IAIService ai, int npcId, int guiltyId, string question)
    {
        var me = Story.Suspect(npcId);
        var history = session.RecentDialogs(npcId, 3);
        int stress = session.GetYikikkoyStress(npcId);
        if (me != null)
        {
            bool guilty = npcId == guiltyId;
            var ex = KaraormanStory.Of(npcId);
            var relations = me.Relations.Select(r => $"{Story.NameOf(r.Key)}: {Vouch(r.Key, r.Value, guiltyId, ex)}");
            var person = new HybridStoryAi.Person(
                "Karaorman (mor sisli çam ormanı, kereste kafilesinin konakladığı yer)", Story.Victim,
                me.Name, me.Role, me.Age, me.Gender, me.Personality, $"{me.FloodLoss} {me.Daily}", me.Secret, me.Alibi, me.Motive,
                relations, guilty,
                guilty ? $"Gece yarısı aslında Ulu Çam'daydın. Silahın: {me.WeaponName}. Yara: {me.Wound} Olan: {me.MurderStory}" : "", stress);
            var g = await HybridStoryAi.TryGeminiAsync(ai, person, history, question);
            if (g != null)
            {
                Log(session, npcId, question, g.Dialogue, g.Emotion, g.StressIncrease);
                return (new YikikkoyAiEngine.Reply(g.Dialogue, g.Emotion, g.StressIncrease), "gemini");
            }
        }
        var reply = Local(npcId, guiltyId, question ?? "", stress, history);
        if (history.FirstOrDefault()?.NPCResponse == reply.Text)
            reply = reply with { Text = "*Bir an susar* Bunu az önce söyledim. " + reply.Text };
        Log(session, npcId, question ?? "", reply.Text, reply.Emotion, reply.Stress);
        return (reply, "local");
    }

    private static void Log(PlayerSession session, int npcId, string q, string a, string emotion, int stress)
    {
        session.AddYikikkoyStress(npcId, stress);
        session.AddDialog(new DialogLog { NPCId = npcId, PlayerQuestion = q, NPCResponse = a, DetectedEmotion = emotion, CreatedAt = DateTime.UtcNow });
    }

    /// <summary>Tanık olduğu kişi katilse ilişki cümlesi değişir (hem yerel motor hem Gemini talimatı için).</summary>
    private static string Vouch(int otherId, string text, int guiltyId, KaraormanStory.Extra? me) =>
        me != null && me.VouchFor == otherId && otherId == guiltyId
            ? $"{FirstName(otherId)} gece yarısına doğru kalktı, bir saat kadar ortalıkta yoktu. Döndüğünde soluk soluğaydı. (Bunu ilk başta saklarsın, sıkıştırılınca söylersin.)"
            : text;

    private static YikikkoyAiEngine.Reply Local(int npcId, int guiltyId, string question, int stress, List<DialogLog> history)
    {
        var me = Story.Suspect(npcId);
        if (me == null) return new("*Omuz silker* Ben kafileden değilim Dedektif Bey.", "Sakin", 0);
        bool guilty = npcId == guiltyId;
        var ex = KaraormanStory.Of(npcId);
        string raw = question.Trim().ToLower(Tr);
        string ascii = TurkishTextEngine.NormalizeToAscii(raw);
        var tokens = Tokens(ascii);
        if (tokens.Count == 0) return new("*Sisin içinden size bakar* Soracaksanız sorun.", "Sakin", 0);

        // Sohbet niyeti (ortak katman): selam, hal hatır, teşekkür/övgü, özür, veda, hava, hakaret, "sence katil kim?"
        var talkKind = ConversationIntents.Detect(ascii);
        var talk = ConversationIntents.Answer(talkKind, me.Name, me.Role, guilty, stress, "karaorman", history, me.Secret, me.Personality, me.Age);
        if (talk != null) return new(talk.Value.Text, talk.Value.Emotion, talk.Value.Stress);
        if (talkKind == ConversationIntents.Kind.AskSuspicion) return YikikkoyAiEngine.Suspicion(Story, me, guiltyId, history.Count);

        // 1) Suçlama
        if (Has(ascii, "katil sensin", "sen oldurdun", "sen mi oldurdun", "itiraf", "sen yaptin", "katilsin", "suclusun", "oldurdun mu"))
        {
            if (guilty)
                return stress >= 55 ? new(me.GuiltyLine, "Panik", 30)
                    : new($"*Yüzü bembeyaz olur* Ben mi? {me.Nervous} Hayır... hayır Dedektif Bey.", "Panik", 25);
            return stress >= 35
                ? new($"*Derin bir nefes alır* Size bir şey söyleyeyim, ama katil olduğumu değil: {Closest(me.Rounds.Skip(12).ToList(), me.Secret)}", "Hüzünlü", 10)
                : new($"Beni mi? Bu kafilede herkesin defterde bir sayfası vardı. Ben {me.Alibi.TrimEnd('.').ToLower(Tr)}. Gidin izlere bakın.", "Öfkeli", 10);
        }

        // 2) Başka bir şüpheliden söz
        int other = Mentioned(ascii, npcId);
        if (other > 0)
        {
            if (me.Relations.TryGetValue(other, out var rel))
            {
                string said = Vouch(other, rel, guiltyId, ex);
                bool cracked = said != rel;
                if (cracked && stress < 30)
                    return new($"{rel} *Gözlerini kaçırır*", "Tedirgin", 8);
                return new(cracked ? $"*Sesini alçaltır* Peki... doğrusunu söyleyeyim. {said.Split(" (")[0]}" : rel, cracked ? "Korkmuş" : "Sakin", cracked ? 12 : 2);
            }
            return new($"{Story.NameOf(other)} mi? Az tanırım. Kafilede herkes kendi yükünü taşır.", "Sakin", 1);
        }

        // 3) Gece yarısı / mazeret
        if (Has(ascii, "gece yarisi", "neredeydin", "nerdeydin", "o gece", "mazeret", "sahit", "kim gordu", "yalniz miydin", "kiminle"))
            return guilty
                ? new($"{me.Alibi} *Bir an duraksar* Sis vardı... kimse kimseyi tam görmedi.", "Gergin", 15)
                : new(me.Alibi, "Sakin", 3);

        // 4) Silah
        if (me.WeaponKeywords.Any(k => ascii.Contains(k)) || Has(ascii, "silah", "kan", "leke"))
        {
            var prepared = me.Rounds.Skip(8).Take(4).Select(r => r.A).FirstOrDefault(a => me.WeaponKeywords.Any(k => TurkishTextEngine.NormalizeToAscii(a.ToLower(Tr)).Contains(k)));
            return new(prepared ?? Closest(me.Rounds, raw), guilty ? "Gergin" : "Sakin", guilty ? 15 : 4);
        }

        // 5) Defter / Tevfik / zarf
        if (Has(ascii, "defter", "tevfik", "katip", "zarf", "mektup", "ortaklik"))
            return new(Closest(me.Rounds, "defter tevfik " + raw), guilty ? "Tedirgin" : "Sakin", guilty ? 8 : 2);

        // 6) Ulu Çam / sis / orman
        if (Has(ascii, "ulu cam", "cam", "sis", "orman", "bataklik"))
            return new(Closest(me.Rounds, "çam sis " + raw), "Tedirgin", guilty ? 6 : 2);

        // 7) Hazır cevaplara benzerlik
        var best = me.Rounds.Select(r => (r.A, Score: Tokens(TurkishTextEngine.NormalizeToAscii((r.Q + " " + r.A).ToLower(Tr))).Count(tokens.Contains)))
            .OrderByDescending(x => x.Score).First();
        if (best.Score >= 2) return new(best.A, "Sakin", 2);

        return new(guilty
            ? "*Ateşe bakar* Bu soruların hepsi aynı yere çıkıyor, değil mi Dedektif Bey? Ben yorgunum."
            : $"{me.Daily.Split('.').First()}. Başka ne bilmek istiyorsunuz?", guilty ? "Tedirgin" : "Sakin", guilty ? 5 : 0);
    }

    private static string FirstName(int id)
    {
        var n = Story.NameOf(id).Split(' ');
        return n.Length > 1 ? n[^1] == "Usta" || n[^1] == "Nine" || n[^1] == "Hanım" ? n[^2] + " " + n[^1] : n[^1] : n[0];
    }

    private static int Mentioned(string ascii, int self)
    {
        foreach (var s in Story.Suspects)
        {
            if (s.NpcId == self) continue;
            var parts = TurkishTextEngine.NormalizeToAscii(s.Name.ToLower(Tr)).Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(p => p.Length > 3 && p is not ("usta" or "nine" or "hanim" or "reisi" or "kafile"));
            if (parts.Any(p => ascii.Contains(p))) return s.NpcId;
        }
        return 0;
    }

    private static bool Has(string ascii, params string[] keys) => keys.Any(ascii.Contains);

    private static List<string> Tokens(string ascii) =>
        ascii.Split(new[] { ' ', ',', '.', '?', '!', ':', ';', '\'' }, StringSplitOptions.RemoveEmptyEntries)
             .Where(t => t.Length > 2 && t is not ("bir" or "ben" or "sen" or "icin" or "gibi" or "ama" or "neden" or "nasil"))
             .Select(t => t.Length > 5 ? t[..5] : t).ToList();

    private static string Closest(List<(string Q, string A)> qa, string text)
    {
        var t = Tokens(TurkishTextEngine.NormalizeToAscii(text.ToLower(Tr)));
        return qa.OrderByDescending(x => Tokens(TurkishTextEngine.NormalizeToAscii((x.Q + " " + x.A).ToLower(Tr))).Count(t.Contains))
                 .Select(x => x.A).FirstOrDefault() ?? text;
    }
}
