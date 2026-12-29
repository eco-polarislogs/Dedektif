using System;
using System.Collections.Generic;
using System.Linq;
using Dedektif3D.Core;
using DedektiflikRPG.Models;
using DedektiflikRPG.Services;
using DedektiflikRPG.Services.AI;
using UnityEngine;

namespace Dedektif3D.AI
{
    /// <summary>
    /// Kendi yerel yapay zekâmız oyunun içinde: sunucudaki motorun aynısı (AI/Server, Tools/sync_ai.py ile kopyalanır).
    /// Sunucu yokken (paket oyun) serbest sorular buraya gelir; selam, hal hatır, övgü, suçlama, alakasız konu,
    /// takip soruları ("neden peki?", "kanıtla") ve konuşma geçmişi web oyunundakiyle aynı anlaşılır.
    /// Gizemli / Gölgeşehir / Sisören → LocalAiEngine; Yıkıkköy → YikikkoyAiEngine; Karaorman → KaraormanAiEngine.
    /// </summary>
    public static class LocalAi
    {
        public struct Result { public string Text, Emotion; public int Stress; }

        static readonly LocalAiEngine Engine = new LocalAiEngine();
        static LocalAi() { ConversationIntents.NameOf = id => GameData.Npc(id)?.Name; }
        static PlayerSession _session = new PlayerSession();
        static string _town;

        /// <summary>Yeni dava / kasaba: konuşma geçmişi ve baskı sıfırlanır.</summary>
        public static void Reset() { _session = new PlayerSession(); _town = null; }

        public static Result Answer(string town, NpcDef n, int guiltyId, string question, IEnumerable<ClueDef> bag)
        {
            if (_town != town) { _session = new PlayerSession(); _town = town; }
            try
            {
                if (town == "yikikkoy")
                {
                    var r = YikikkoyAiEngine.Answer(_session, n.Id, guiltyId, question);
                    return new Result { Text = r.Text, Emotion = r.Emotion, Stress = r.Stress };
                }
                if (town == "karaorman")
                {
                    var (r, _) = KaraormanAiEngine.AnswerHybridAsync(_session, null, n.Id, guiltyId, question).GetAwaiter().GetResult();
                    return new Result { Text = r.Text, Emotion = r.Emotion, Stress = r.Stress };
                }
                var npc = new NPC { NPCId = n.Id, Name = n.Name ?? "", Role = n.Role ?? "", SecretInfo = n.Secret ?? "", IsGuilty = n.Id == guiltyId, BuildingName = n.Building ?? "" };
                var clues = (bag ?? Enumerable.Empty<ClueDef>()).Select(c => new Clue { ClueId = c.Id, Title = c.Name, Description = c.Description ?? "", RelatedNPCId = c.BuildingNpcId, Status = "KeptInBag" }).ToList();
                var history = _session.RecentDialogs(n.Id, 3);
                var resp = Engine.GenerateResponseAsync(npc, guiltyId, question, clues, history).GetAwaiter().GetResult();
                _session.AddDialog(new DialogLog { NPCId = n.Id, PlayerQuestion = question, NPCResponse = resp.Dialogue, DetectedEmotion = resp.Emotion, TrustChange = resp.TrustChange, CreatedAt = DateTime.UtcNow });
                return new Result { Text = resp.Dialogue, Emotion = resp.Emotion, Stress = resp.StressIncrease };
            }
            catch (Exception e)
            {
                Debug.LogWarning("[YerelYZ] " + e.Message);
                return new Result { Text = null, Stress = 3 };
            }
        }
    }
}
