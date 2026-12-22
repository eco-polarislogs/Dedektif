using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DedektiflikRPG.Services.AI;

/// <summary>
/// Karaorman (kasaba #5, son dosya) hikâyesi. Şüpheli şeması Yıkıkköy'le aynıdır (YikikkoyStory ile okunur);
/// ek olarak her şüphelinin gece yarısı iddia ettiği yer (alibiNode) ve Ulu Çam'da bıraktığı iz (trace) tutulur.
/// Kaynak: scratch/karaorman_story/story.json -> python scratch/build_karaorman_story.py -> Data/karaorman_story.json
/// Sunucu açılışta bu dosyayı ortak veritabanına (Karaorman* tabloları) yazar ve oradan okur.
/// </summary>
public static class KaraormanStory
{
    public sealed record Extra(string AlibiNode, string Trace, int VouchFor);

    private static YikikkoyStory? _story;
    private static Dictionary<int, Extra> _extra = new();
    private static string _murderNode = "ulu_cam";
    public static bool LoadedFromDatabase { get; private set; }

    public static YikikkoyStory Story { get { Ensure(); return _story!; } }
    public static string MurderNode { get { Ensure(); return _murderNode; } }
    public static Extra? Of(int npcId) { Ensure(); return _extra.TryGetValue(npcId, out var e) ? e : null; }
    public static IEnumerable<int> SuspectIds { get { Ensure(); return _story!.Suspects.Select(s => s.NpcId); } }

    public static bool UseDatabase(System.Data.IDbConnection db)
    {
        var json = DedektiflikRPG.Data.TownStoryTables.LoadRootJson(db, "Karaorman");
        if (json == null) return false;
        try { Load(json); LoadedFromDatabase = true; return true; } catch { return false; }
    }

    private static readonly object _lock = new();
    private static void Ensure()
    {
        if (_story != null) return;
        lock (_lock)
        {
            if (_story != null) return;
            var path = DedektiflikRPG.Data.TownStoryTables.FindJson("karaorman_story.json")
                ?? throw new FileNotFoundException("Data/karaorman_story.json yok. 'python scratch/build_karaorman_story.py' çalıştırın.");
            Load(File.ReadAllText(path));
        }
    }

    private static void Load(string json)
    {
        var story = YikikkoyStory.FromJson(json);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        var extra = new Dictionary<int, Extra>();
        foreach (var s in root.GetProperty("suspects").EnumerateArray())
        {
            extra[s.GetProperty("npcId").GetInt32()] = new Extra(
                s.GetProperty("alibiNode").GetString() ?? "",
                s.GetProperty("trace").GetString() ?? "",
                s.TryGetProperty("vouchFor", out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0);
        }
        _murderNode = root.TryGetProperty("murderNode", out var m) ? m.GetString() ?? "ulu_cam" : "ulu_cam";
        _extra = extra;
        _story = story;
    }
}
