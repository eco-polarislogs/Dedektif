using System.Collections.Generic;
using System.Linq;
using DedektiflikRPG.Core.Interfaces;
using DedektiflikRPG.Services;
using DedektiflikRPG.Services.AI;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace DedektiflikRPG.Controllers;

/// <summary>
/// Karaorman (kasaba #5, son dosya). Suçlama panosu yok: dava "Gece Çizelgesi" ile kapanır.
/// Oyuncu her şüpheliyi gece yarısı bulunduğu orman noktasına yerleştirir; katil, Ulu Çam'a konan kişidir.
/// Durum oyuncunun PlayerSession'ında; hikâye ortak veritabanındaki Karaorman* tablolarından okunur.
/// </summary>
public static class KaraormanEndpoints
{
    public sealed record TimelineRequest(Dictionary<string, string>? Placements, bool Final);

    private static int Guilty(PlayerSession s) => s.GetGuiltyId(PlayerSession.TownKaraorman);

    public static void MapKaraormanEndpoints(this WebApplication app)
    {
        app.MapPost("/api/karaorman/reset", (PlayerSession session) =>
        {
            int previous = session.GetGuiltyId(PlayerSession.TownKaraorman);
            var ids = KaraormanStory.SuspectIds.ToList();
            int guilty;
            do guilty = ids[System.Random.Shared.Next(ids.Count)]; while (guilty == previous && ids.Count > 1);
            session.ResetTown(PlayerSession.TownKaraorman);
            session.SetGuiltyId(PlayerSession.TownKaraorman, guilty);
            return Results.Ok(new { success = true, guiltyNpcId = guilty, fromDatabase = KaraormanStory.LoadedFromDatabase });
        });

        // Serbest sorgu: önce API anahtarlı genel yapay zekâ (Gemini), olmazsa yerel motor
        app.MapPost("/api/karaorman/interrogate", async (InterrogationRequest request, PlayerSession session, IAIService ai) =>
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Question)) return Results.BadRequest("Geçersiz sorgu.");
            var (reply, source) = await KaraormanAiEngine.AnswerHybridAsync(session, ai, request.NpcId, Guilty(session), request.Question);
            return Results.Ok(new { success = true, dialogue = reply.Text, emotion = reply.Emotion, trustChange = 0, stressIncrease = reply.Stress, npcId = request.NpcId, town = "karaorman", source });
        });

        // Ceset bulununca yapılan muayene (yara, katilin silahına göre)
        app.MapGet("/api/karaorman/body", (PlayerSession session) =>
        {
            var g = KaraormanStory.Story.Suspect(Guilty(session));
            return Results.Ok(new
            {
                success = true,
                wound = g?.Wound ?? "",
                text = $"Ölüm sebebi: {g?.Wound} Topuklarda sürüklenme izi: kâtip bataklıkta değil, başka bir yerde öldürülüp buraya taşınmış. Ölüm saati: gece yarısı civarı. Ceketin iç cebi yırtılmış; katil bir şey aramış ama bulamamış olabilir."
            });
        });

        // Gece çizelgesi: kaç yerleştirme doğru? Final=true ise dosya kapanır.
        app.MapPost("/api/karaorman/timeline", (TimelineRequest request, PlayerSession session) =>
        {
            int guilty = Guilty(session);
            string murder = KaraormanStory.MurderNode;
            var placed = request?.Placements ?? new();
            int correct = 0, total = 0;
            foreach (var id in KaraormanStory.SuspectIds)
            {
                total++;
                string truth = id == guilty ? murder : KaraormanStory.Of(id)?.AlibiNode ?? "";
                if (placed.TryGetValue(id.ToString(), out var node) && node == truth) correct++;
            }
            if (request is not { Final: true })
                return Results.Ok(new { success = true, correct, total });

            bool killerAtTree = placed.TryGetValue(guilty.ToString(), out var gNode) && gNode == murder;
            bool innocentAtTree = placed.Any(p => p.Value == murder && p.Key != guilty.ToString());
            bool solved = killerAtTree && !innocentAtTree;
            var g = KaraormanStory.Story.Suspect(guilty);
            return Results.Ok(new
            {
                success = true, solved, correct, total,
                guiltyNpcId = guilty, guiltyName = g?.Name ?? "", murderStory = g?.MurderStory ?? "", guiltyLine = g?.GuiltyLine ?? ""
            });
        });
    }
}
