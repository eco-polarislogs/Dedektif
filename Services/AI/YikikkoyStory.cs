using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DedektiflikRPG.Services.AI;

/// <summary>
/// Yıkıkköy hikâye verisi (Data/yikikkoy_story.json). İstemcideki YikikkoyStoryData.js ile aynı kaynaktan
/// üretilir: python scratch/build_yikikkoy_story.py
/// </summary>
public sealed class YikikkoyStory
{
    public string Victim { get; init; } = "Tahsildar Nazif Bey";
    public string VictimShort { get; init; } = "Nazif Bey";
    public List<YikikkoySuspect> Suspects { get; init; } = new();
    public List<YikikkoyExtra> Extras { get; init; } = new();

    private static readonly Lazy<YikikkoyStory> _instance = new(Load);
    private static YikikkoyStory? _fromDatabase;
    /// <summary>Veritabanından yüklendiyse o, yoksa Data/yikikkoy_story.json.</summary>
    public static YikikkoyStory Instance => _fromDatabase ?? _instance.Value;
    public static bool LoadedFromDatabase => _fromDatabase != null;

    /// <summary>Ortak veritabanındaki Yikikkoy* tablolarından hikâyeyi kurar (Program başlangıcında çağrılır).</summary>
    public static bool UseDatabase(System.Data.IDbConnection db)
    {
        var json = DedektiflikRPG.Data.TownStoryTables.LoadRootJson(db, "Yikikkoy");
        if (json == null) return false;
        try { _fromDatabase = Parse(json); return _fromDatabase.Suspects.Count > 0; }
        catch { _fromDatabase = null; return false; }
    }

    public YikikkoySuspect? Suspect(int id) => Suspects.FirstOrDefault(s => s.NpcId == id);
    public YikikkoyExtra? Extra(int id) => Extras.FirstOrDefault(e => e.NumericId == id);

    public string NameOf(int id) => Suspect(id)?.Name ?? Extra(id)?.Name ?? "Bilinmeyen Kişi";

    private static YikikkoyStory Load()
    {
        string[] candidates =
        {
            Path.Combine(Directory.GetCurrentDirectory(), "Data", "yikikkoy_story.json"),
            Path.Combine(AppContext.BaseDirectory, "Data", "yikikkoy_story.json")
        };
        string? path = candidates.FirstOrDefault(File.Exists);
        if (path == null)
            throw new FileNotFoundException("Data/yikikkoy_story.json bulunamadı. 'python scratch/build_yikikkoy_story.py' çalıştırın.");

        return Parse(File.ReadAllText(path));
    }

    /// <summary>Aynı şemadaki başka bir kasabanın (Karaorman) hikâyesini okur.</summary>
    public static YikikkoyStory FromJson(string json) => Parse(json);

    private static YikikkoyStory Parse(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        return new YikikkoyStory
        {
            Victim = Str(root, "victim"),
            VictimShort = Str(root, "victimShort"),
            Suspects = root.GetProperty("suspects").EnumerateArray().Select(ParseSuspect).ToList(),
            Extras = root.GetProperty("extras").EnumerateArray().Select(ParseExtra).ToList()
        };
    }

    private static YikikkoySuspect ParseSuspect(JsonElement e)
    {
        var clues = e.GetProperty("clues").EnumerateArray()
            .Select(c => new YikikkoyClue(c[0].GetString() ?? "", c[1].GetString() ?? "", c[2].GetBoolean(), c[3].GetBoolean()))
            .ToList();
        return new YikikkoySuspect
        {
            NpcId = e.GetProperty("npcId").GetInt32(),
            Key = Str(e, "id"),
            Title = Str(e, "title"),
            Name = Str(e, "name"),
            Age = e.GetProperty("age").GetInt32(),
            Gender = Str(e, "gender"),
            Role = Str(e, "role"),
            Greeting = Str(e, "greeting"),
            FloodLoss = Str(e, "floodLoss"),
            Personality = Str(e, "personality"),
            Daily = Str(e, "daily"),
            Secret = Str(e, "secret"),
            Alibi = Str(e, "alibi"),
            Motive = Str(e, "motive"),
            Nervous = Str(e, "nervous"),
            GuiltyLine = Str(e, "guiltyLine"),
            WeaponName = Str(e, "weaponName"),
            WeaponKeywords = e.GetProperty("weaponKeywords").EnumerateArray().Select(x => x.GetString() ?? "").ToList(),
            Wound = Str(e, "wound"),
            MurderStory = Str(e, "murderStory"),
            Relations = e.GetProperty("relations").EnumerateObject().ToDictionary(p => int.Parse(p.Name), p => p.Value.GetString() ?? ""),
            Rounds = ParseRounds(e),
            Clues = clues,
            WeaponIndex = e.GetProperty("weapon").GetInt32(),
            PrintIndex = e.GetProperty("print").GetInt32()
        };
    }

    private static YikikkoyExtra ParseExtra(JsonElement e) => new()
    {
        NumericId = e.GetProperty("numericId").GetInt32(),
        Name = Str(e, "name"),
        Age = e.GetProperty("age").GetInt32(),
        Gender = Str(e, "gender"),
        Role = Str(e, "role"),
        Greeting = Str(e, "greeting"),
        Background = Str(e, "background"),
        BuildingKey = e.TryGetProperty("buildingId", out var b) && b.ValueKind == JsonValueKind.String ? b.GetString() : null,
        IsChild = e.TryGetProperty("isChild", out var c) && c.ValueKind == JsonValueKind.True,
        Rounds = ParseRounds(e)
    };

    private static List<(string Q, string A)> ParseRounds(JsonElement e) =>
        e.GetProperty("rounds").EnumerateArray()
            .SelectMany(r => r.EnumerateArray().Select(qa => (qa[0].GetString() ?? "", qa[1].GetString() ?? "")))
            .ToList();

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}

public sealed record YikikkoyClue(string Name, string Description, bool Fingerprint, bool Blood);

public sealed class YikikkoySuspect
{
    public int NpcId { get; init; }
    public string Key { get; init; } = "";
    public string Title { get; init; } = "";
    public string Name { get; init; } = "";
    public int Age { get; init; }
    public string Gender { get; init; } = "";
    public string Role { get; init; } = "";
    public string Greeting { get; init; } = "";
    public string FloodLoss { get; init; } = "";
    public string Personality { get; init; } = "";
    public string Daily { get; init; } = "";
    public string Secret { get; init; } = "";
    public string Alibi { get; init; } = "";
    public string Motive { get; init; } = "";
    public string Nervous { get; init; } = "";
    public string GuiltyLine { get; init; } = "";
    public string WeaponName { get; init; } = "";
    public List<string> WeaponKeywords { get; init; } = new();
    public string Wound { get; init; } = "";
    public string MurderStory { get; init; } = "";
    public Dictionary<int, string> Relations { get; init; } = new();
    public List<(string Q, string A)> Rounds { get; init; } = new();
    public List<YikikkoyClue> Clues { get; init; } = new();
    public int WeaponIndex { get; init; }
    public int PrintIndex { get; init; }

    public int WeaponClueId => NpcId * 10 + WeaponIndex + 1;
    public int PrintClueId => NpcId * 10 + PrintIndex + 1;
}

public sealed class YikikkoyExtra
{
    public int NumericId { get; init; }
    public string Name { get; init; } = "";
    public int Age { get; init; }
    public string Gender { get; init; } = "";
    public string Role { get; init; } = "";
    public string Greeting { get; init; } = "";
    public string Background { get; init; } = "";
    public string? BuildingKey { get; init; }
    public bool IsChild { get; init; }
    public List<(string Q, string A)> Rounds { get; init; } = new();
}
