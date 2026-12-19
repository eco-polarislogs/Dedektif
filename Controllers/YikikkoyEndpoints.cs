using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DedektiflikRPG.Services;
using DedektiflikRPG.Services.AI;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace DedektiflikRPG.Controllers;

/// <summary>
/// Yıkıkköy (kasaba #4) sunucu tarafı: katil seçimi, serbest sorgu, suçlama, adli tıp ve otopsi.
/// Veritabanına dokunmaz; tüm durum oyuncunun PlayerSession'ında tutulur.
/// Şüpheli verisi Data/yikikkoy_story.json'dan (YikikkoyStory) okunur; serbest sorgu YikikkoyAiEngine ile yanıtlanır.
/// </summary>
public static class YikikkoyEndpoints
{
    private static YikikkoyStory Story => YikikkoyStory.Instance;
    private static string Victim => Story.Victim;

    private static YikikkoySuspect? Find(int id) => Story.Suspect(id);
    private static string NameOf(int id) => Story.NameOf(id);
    private static int Guilty(PlayerSession s) => s.GetGuiltyId(PlayerSession.TownYikikkoy);
    public static bool IsYikikkoyClue(int clueId) => clueId >= 4000 && clueId < 5000;
    /// <summary>Gölün 4. binadan sonra iskeleye vurduğu borç defteri (istemci: YikikkoyEngine.NIGHT.ledgerClueId).</summary>
    public const int LedgerClueId = 4999;

    public static void MapYikikkoyEndpoints(this WebApplication app)
    {
        // Yeni dava: 401-422 arası rastgele katil (422 = rehber Hızır Reis), bulgular sıfırlanır
        app.MapPost("/api/yikikkoy/reset", (PlayerSession session) =>
        {
            int previous = session.GetGuiltyId(PlayerSession.TownYikikkoy);
            int guilty;
            do guilty = Random.Shared.Next(401, 423); while (guilty == previous);
            session.ResetTown(PlayerSession.TownYikikkoy);
            session.SetGuiltyId(PlayerSession.TownYikikkoy, guilty);
            lock (session.YikikkoyFindings) session.YikikkoyFindings.Clear();
            return Results.Ok(new { success = true, message = "Yıkıkköy sıfırlandı.", guiltyNpcId = guilty });
        });

        // Serbest sorgu: önce API anahtarlı genel yapay zekâ (Gemini), olmazsa kendi yerel motorumuz
        app.MapPost("/api/yikikkoy/interrogate", async (InterrogationRequest request, PlayerSession session, DedektiflikRPG.Core.Interfaces.IAIService ai) =>
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Question))
                return Results.BadRequest("Geçersiz sorgu.");
            var (reply, source) = await YikikkoyAiEngine.AnswerHybridAsync(session, ai, request.NpcId, Guilty(session), request.Question);
            return Results.Ok(new { success = true, dialogue = reply.Text, emotion = reply.Emotion, trustChange = 0, stressIncrease = reply.Stress, npcId = request.NpcId, town = "yikikkoy", source });
        });

        app.MapPost("/api/yikikkoy/accuse", (AccuseRequest request, PlayerSession session) =>
        {
            if (request == null || request.NpcId <= 0) return Results.BadRequest("Geçersiz suçlama.");
            int guilty = Guilty(session);
            string guiltyName = NameOf(guilty);
            if (Find(request.NpcId) == null)
                return Results.Ok(new { success = false, message = "Bu kişi suçlanamayacak bir köylüdür ve masumdur!", accusedName = NameOf(request.NpcId), guiltyNpcName = guiltyName, guiltyNpcId = guilty });
            bool ok = request.NpcId == guilty;
            return Results.Ok(new
            {
                success = ok,
                message = ok ? $"Tebrikler! Kızıl Ay gecesinin katili {guiltyName} idi." : $"{NameOf(request.NpcId)} masum çıktı! Yıkıkköy'ün gerçek katili {guiltyName} idi.",
                accusedName = NameOf(request.NpcId),
                guiltyNpcName = guiltyName,
                guiltyNpcId = guilty
            });
        });
    }

    // --------------------------------------------------------------- adli tıp
    public static void SubmitFinding(PlayerSession session, int clueId, string clueName, string findingText)
    {
        if (string.IsNullOrWhiteSpace(findingText)) return;
        int guilty = Guilty(session);
        var g = Find(guilty);
        bool ownerIsGuilty = clueId / 10 == guilty;
        bool isPrint = findingText.Contains("PARMAK İZİ", StringComparison.OrdinalIgnoreCase);
        bool isBlood = findingText.Contains("KAN LEKESİ", StringComparison.OrdinalIgnoreCase);
        bool key = g != null && (clueId == g.WeaponClueId || clueId == g.PrintClueId);
        string code = $"NUMUNE #{clueId} ({clueName})";

        string entry;
        if (isPrint)
            entry = ownerIsGuilty && key
                ? $"[🔬 DAKTİLOGRAFİK İNCELEME - {code}]: Yüzeydeki parmak izi, cesedin yakasında bulunan izle %99 EŞLEŞTİ. (Faille doğrudan temas doğrulanmıştır)."
                : $"[🔬 DAKTİLOGRAFİK İNCELEME - {code}]: İzler sahibinin günlük kullanımıyla uyumludur. (Cinayet anına ait temas saptanmamıştır).";
        else if (isBlood)
            entry = ownerIsGuilty
                ? $"[🧬 SEROLOJİK ANALİZ - {code}]: Lekedeki kan, kurban {Victim}'in kan grubuyla TAM EŞLEŞTİ. (Cinayetle bağlantı kesinleşmiştir)."
                : $"[🧬 SEROLOJİK ANALİZ - {code}]: Leke kurbana ait DEĞİLDİR (hayvan kanı, boya ya da iş kaynaklı - cinayetle ilişkisi saptanmamıştır).";
        else
            entry = $"[🔬 ADLİ LAB İNCELEMESİ - {code}]: {findingText}";

        lock (session.YikikkoyFindings)
            if (!session.YikikkoyFindings.Contains(entry)) session.YikikkoyFindings.Add(entry);
    }

    public static string ClueDetail(PlayerSession session, int clueId)
    {
        var g = Find(Guilty(session));
        if (clueId == LedgerClueId)
            return "Kurbanın kayıp borç defterinden kopmuş yapraklar. Göl üç ismi bırakmış; birinin alibisi çürük. Üç ismin binalarındaki delilleri ve otopsideki yara tarifini karşılaştırın.";
        bool owner = clueId / 10 == g?.NpcId;
        if (g != null && clueId == g.WeaponClueId)
            return "Bu nesnenin üzerinde temizlenmeye çalışılmış izler var. Otopsideki yara tarifiyle şaşırtıcı biçimde örtüşüyor.";
        if (owner)
            return "Sahibi bu nesne hakkında bir şeyler saklıyor gibi. Diğer delillerle birlikte düşünülmeli.";
        return "İlk bakışta sıradan görünüyor; sahibinin anlattıklarıyla çelişen bir ayrıntı yok.";
    }

    public static string AutopsyReport(PlayerSession session)
    {
        var g = Find(Guilty(session)) ?? Story.Suspects[0];
        List<string> findings;
        lock (session.YikikkoyFindings) findings = session.YikikkoyFindings.ToList();

        string html = $@"
        <div class='autopsy-dossier'>
            <div class='autopsy-paper-header'>
                <div class='autopsy-official-seal'><i class='fa-solid fa-scale-balanced'></i> YIKIKKÖY ADLİ TIP HEYETİ — ÖLÜM MUAYENESİ</div>
                <div class='autopsy-dossier-no'>RESMİ OTOPSİ PROTOKOL DOSYASI #401-Y (1887)</div>
            </div>
            <div class='autopsy-meta-grid'>
                <div class='autopsy-meta-item'><strong>KURBAN:</strong> {Victim} (54, Erkek)</div>
                <div class='autopsy-meta-item'><strong>TAHMİNİ ÖLÜM SAATİ:</strong> 00:30 - 02:00 (Kızıl Ay gecesi)</div>
                <div class='autopsy-meta-item'><strong>BULUNDUĞU YER:</strong> İskelenin ucu, yüzü göle dönük</div>
                <div class='autopsy-meta-item'><strong>GİZLİLİK:</strong> <span class='autopsy-alert-tag'>🚨 ÇOK GİZLİ</span></div>
            </div>
            <div class='autopsy-divider-line'></div>
            <div class='autopsy-sec-title'><i class='fa-solid fa-microscope'></i> OTOPSİ BULGULARI</div>
            <div class='autopsy-main-finding'>
                <div class='autopsy-bullet'><span class='bullet-tag'>[ÖLÜM SEBEBİ]</span> {g.Wound}</div>
                <div class='autopsy-bullet'><span class='bullet-tag'>[NAKİL İZİ]</span> Ceset ölümden sonra iskeleye taşınmış; topuklarda sürüklenme ve çamur izi var. Kurban iskelede öldürülmemiş olabilir.</div>
                <div class='autopsy-bullet'><span class='bullet-tag'>[CEP İÇERİĞİ]</span> Mülk listesi ve borç defteri eksik; para kesesi boş. Fail, kurbanın üzerindeki kâğıtlarla ilgileniyordu.</div>
            </div>";

        if (findings.Count > 0)
        {
            html += @"<div class='autopsy-divider-line'></div>
            <div class='autopsy-sec-title'><i class='fa-solid fa-vial-circle-check'></i> DEDEKTİF ADLİ LAB EŞLEŞTİRME RAPORLARI</div>
            <div class='autopsy-findings-list'>";
            foreach (var f in findings)
            {
                bool noMatch = f.Contains("DEĞİLDİR") || f.Contains("saptanmamıştır");
                bool blood = f.Contains("SEROLOJİK");
                string cls = noMatch ? "badge-nomatch" : (blood ? "badge-match-blood" : "badge-match-written");
                string icon = noMatch ? "<i class='fa-solid fa-triangle-exclamation'></i>" : (blood ? "<i class='fa-solid fa-droplet'></i>" : "<i class='fa-solid fa-circle-check'></i>");
                html += $"<div class='autopsy-finding-card {cls}'><div class='finding-header'>{icon} {f}</div></div>";
            }
            html += "</div>";
        }
        else
        {
            html += @"<div class='autopsy-divider-line'></div>
            <p style='color:#a08070; font-style:italic;'>Henüz adli tıbba delil gönderilmedi. Binalardaki nesneleri UV ışığı ve toz fırçasıyla inceleyip 'ADLİ TIBBA GÖNDER' butonunu kullanın.</p>";
        }
        return html + "</div>";
    }
}
