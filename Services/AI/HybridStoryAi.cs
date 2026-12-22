using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DedektiflikRPG.Core.Interfaces;
using DedektiflikRPG.Models;

namespace DedektiflikRPG.Services.AI;

/// <summary>
/// JSON hikâyeli kasabaların (Yıkıkköy, Karaorman) serbest sorgusu: önce API anahtarlı genel yapay zekâ (Gemini),
/// anahtar yoksa / kota dolduysa / hata verirse kendi yerel motorumuz. Diğer kasabalardaki LocalAiEngine ile aynı düzen.
/// </summary>
public static class HybridStoryAi
{
    public sealed record Person(
        string Town, string Victim, string Name, string Role, int Age, string Gender,
        string Personality, string Background, string Secret, string Alibi, string Motive,
        IEnumerable<string> Relations, bool IsGuilty, string GuiltyTruth, int Stress, bool IsChild = false);

    public static string BuildPrompt(Person p, IEnumerable<DialogLog> history)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Sen 1887 Osmanlı Anadolusunda geçen noir bir dedektiflik oyununda sorgulanan bir karaktersin. Dedektif sana soru soruyor.");
        sb.AppendLine($"KASABA: {p.Town}. KURBAN: {p.Victim}.");
        sb.AppendLine($"SEN: {p.Name}, {p.Role}, {p.Age} yaşında {(p.Gender == "female" ? "kadın" : "erkek")}{(p.IsChild ? " (çocuk: kısa, çocukça cümleler kur)" : "")}.");
        sb.AppendLine($"KİŞİLİK: {p.Personality}");
        if (!string.IsNullOrWhiteSpace(p.Background)) sb.AppendLine($"GEÇMİŞ: {p.Background}");
        if (!string.IsNullOrWhiteSpace(p.Alibi)) sb.AppendLine($"O GECE ANLATTIĞIN: {p.Alibi}");
        if (!string.IsNullOrWhiteSpace(p.Motive)) sb.AppendLine($"KURBANLA ARANDAKİ MESELE: {p.Motive}");
        if (!string.IsNullOrWhiteSpace(p.Secret)) sb.AppendLine($"SAKLADIĞIN SIR (kolay söyleme, baskı artınca parça parça açılabilir): {p.Secret}");
        var rel = p.Relations.Where(r => !string.IsNullOrWhiteSpace(r)).Take(8).ToList();
        if (rel.Count > 0) sb.AppendLine("DİĞERLERİ HAKKINDA DÜŞÜNDÜKLERİN:\n- " + string.Join("\n- ", rel));
        sb.AppendLine(p.IsGuilty
            ? $"GERÇEK (yalnızca sen biliyorsun): KATİL SENSİN. {p.GuiltyTruth} Asla açıkça 'öldürdüm' deme; kıvır, başkasını işaret et, ayrıntıda tökezle. Baskı ({p.Stress}/100) 60'ı geçtiyse sesin titresin ve küçük çelişkilere düş."
            : "GERÇEK: Katil sen değilsin. Kendini savun; sırrını korumak için yalan söyleyebilirsin ama cinayeti üstlenme.");
        sb.AppendLine($"BASKI SEVİYEN: {p.Stress}/100.");
        var h = history.Take(3).Reverse().ToList();
        if (h.Count > 0)
            sb.AppendLine("SON KONUŞMA:\n" + string.Join("\n", h.Select(x => $"[Dedektif]: {x.PlayerQuestion}\n[{p.Name}]: {x.NPCResponse}")));
        sb.AppendLine("KURALLAR: Yalnızca birinci ağızdan konuş, en çok 3 cümle. Dönem dışı şey (telefon, elektrik, araba) anma. Yazım hatalı/devrik soruları da anla. Konu dışı soruya karakterine uygun kısa cevap ver. Dedektife 'amirim' ya da 'Dedektif Bey' de.");
        return sb.ToString();
    }

    public static int StressFromEmotion(string? emotion, bool guilty)
    {
        var e = (emotion ?? "").ToLowerInvariant();
        int s = e.Contains("panik") ? 20 : e.Contains("kork") || e.Contains("tedirgin") ? 12 : e.Contains("sinir") || e.Contains("öfke") || e.Contains("saldır") ? 10 : 3;
        return guilty ? s + 5 : s;
    }

    /// <summary>Gemini'yi dener; olmazsa null döner ve çağıran yerel motoru kullanır.</summary>
    public static async Task<AIInteractionResponse?> TryGeminiAsync(IAIService ai, Person p, IEnumerable<DialogLog> history, string question)
    {
        if (ai is not LocalAiEngine local || local.Gemini == null || AntigravityAiService.IsPaused) return null;
        try
        {
            var r = await local.Gemini.GetStoryResponseAsync(BuildPrompt(p, history), question);
            if (r == null) return null;
            r.Source = "gemini";
            r.StressIncrease = StressFromEmotion(r.Emotion, p.IsGuilty);
            return r;
        }
        catch { return null; }
    }
}
