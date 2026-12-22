using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Dapper;
using DedektiflikRPG.Models;

namespace DedektiflikRPG.Data;

/// <summary>
/// JSON hikâye dosyasından üretilen kasabaları (Yıkıkköy, Karaorman) diğer kasabalarla AYNI veritabanına yazar.
/// Tablolar: {Prefix}NPCs, {Prefix}Clues, {Prefix}Meta. Her açılışta JSON'dan yeniden doldurulur (JSON = düzenlenen kaynak,
/// veritabanı = oyunun çalışırken okuduğu yer). Sunucu hikâyeyi bu tablolardan geri okur; veritabanı yoksa JSON'a düşer.
/// </summary>
public static class TownStoryTables
{
    public static string? FindJson(string fileName)
    {
        string[] candidates =
        {
            Path.Combine(Directory.GetCurrentDirectory(), "Data", fileName),
            Path.Combine(AppContext.BaseDirectory, "Data", fileName)
        };
        return candidates.FirstOrDefault(File.Exists);
    }

    /// <summary>JSON'daki şüpheli/yan karakter/delil kayıtlarını tablolara yazar. Dönen değer: yazılan kişi sayısı.</summary>
    public static async Task<int> SeedAsync(IDbConnection db, string prefix, string jsonFile)
    {
        var path = FindJson(jsonFile);
        if (path == null) return 0;
        using var doc = JsonDocument.Parse(await File.ReadAllTextAsync(path));
        var root = doc.RootElement;

        await db.ExecuteAsync($@"
            CREATE TABLE IF NOT EXISTS {prefix}NPCs (
                NPCId INTEGER PRIMARY KEY, Name TEXT NOT NULL, Role TEXT, BuildingName TEXT, Gender TEXT, Age INTEGER,
                IsSuspect INTEGER NOT NULL, SecretInfo TEXT, StoryJson TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS {prefix}Clues (
                ClueId INTEGER PRIMARY KEY, RelatedNPCId INTEGER, Title TEXT NOT NULL, Description TEXT,
                HasFingerprint INTEGER, HasBlood INTEGER, IsWeapon INTEGER);
            CREATE TABLE IF NOT EXISTS {prefix}Meta (MetaKey TEXT PRIMARY KEY, MetaValue TEXT);");

        if (db.State != ConnectionState.Open) db.Open();
        using var tx = db.BeginTransaction();
        await db.ExecuteAsync($"DELETE FROM {prefix}NPCs; DELETE FROM {prefix}Clues; DELETE FROM {prefix}Meta;", transaction: tx);

        foreach (var p in root.EnumerateObject().Where(p => p.Value.ValueKind == JsonValueKind.String))
            await db.ExecuteAsync($"INSERT INTO {prefix}Meta (MetaKey, MetaValue) VALUES (@K, @V)", new { K = p.Name, V = p.Value.GetString() }, tx);

        int people = 0;
        foreach (var s in root.GetProperty("suspects").EnumerateArray())
        {
            int id = s.GetProperty("npcId").GetInt32();
            await db.ExecuteAsync($@"INSERT INTO {prefix}NPCs (NPCId, Name, Role, BuildingName, Gender, Age, IsSuspect, SecretInfo, StoryJson)
                VALUES (@Id, @Name, @Role, @Building, @Gender, @Age, 1, @Secret, @Json)", new
            {
                Id = id, Name = Str(s, "name"), Role = Str(s, "role"), Building = Str(s, "title"), Gender = Str(s, "gender"),
                Age = s.TryGetProperty("age", out var a) ? a.GetInt32() : 0, Secret = Str(s, "secret"), Json = s.GetRawText()
            }, tx);
            int weapon = s.TryGetProperty("weapon", out var w) ? w.GetInt32() : -1;
            int i = 0;
            foreach (var c in s.GetProperty("clues").EnumerateArray())
            {
                await db.ExecuteAsync($@"INSERT INTO {prefix}Clues (ClueId, RelatedNPCId, Title, Description, HasFingerprint, HasBlood, IsWeapon)
                    VALUES (@Cid, @Id, @T, @D, @F, @B, @W)", new
                {
                    Cid = id * 10 + i + 1, Id = id, T = c[0].GetString(), D = c[1].GetString(),
                    F = c[2].GetBoolean() ? 1 : 0, B = c[3].GetBoolean() ? 1 : 0, W = i == weapon ? 1 : 0
                }, tx);
                i++;
            }
            people++;
        }
        foreach (var e in root.GetProperty("extras").EnumerateArray())
        {
            await db.ExecuteAsync($@"INSERT INTO {prefix}NPCs (NPCId, Name, Role, BuildingName, Gender, Age, IsSuspect, SecretInfo, StoryJson)
                VALUES (@Id, @Name, @Role, @Building, @Gender, @Age, 0, @Secret, @Json)", new
            {
                Id = e.GetProperty("numericId").GetInt32(), Name = Str(e, "name"), Role = Str(e, "role"), Building = Str(e, "buildingId"),
                Gender = Str(e, "gender"), Age = e.TryGetProperty("age", out var a) ? a.GetInt32() : 0, Secret = Str(e, "background"), Json = e.GetRawText()
            }, tx);
            people++;
        }
        tx.Commit();
        return people;
    }

    /// <summary>Tablolardan hikâye kök belgesini (JSON dosyasıyla aynı biçimde) yeniden kurar. Tablo yoksa null.</summary>
    public static string? LoadRootJson(IDbConnection db, string prefix)
    {
        try
        {
            // Sütunlar konumla okunur: PostgreSQL adları küçük harfe çevirir, SQLite tam sayıyı long döndürür.
            static object?[] Cols(object row) => ((IDictionary<string, object?>)row).Values.ToArray();
            var meta = db.Query($"SELECT MetaKey, MetaValue FROM {prefix}Meta").Select(r => Cols(r)).ToList();
            var rows = db.Query($"SELECT NPCId, IsSuspect, StoryJson FROM {prefix}NPCs ORDER BY NPCId").Select(r => Cols(r))
                .Select(c => (Suspect: Convert.ToInt32(c[1]) == 1, Json: Convert.ToString(c[2]) ?? "{}")).ToList();
            if (rows.Count == 0) return null;
            var root = new Dictionary<string, object?>();
            foreach (var m in meta) root[Convert.ToString(m[0]) ?? ""] = Convert.ToString(m[1]);
            root["suspects"] = rows.Where(r => r.Suspect).Select(r => JsonDocument.Parse(r.Json).RootElement).ToList();
            root["extras"] = rows.Where(r => !r.Suspect).Select(r => JsonDocument.Parse(r.Json).RootElement).ToList();
            return JsonSerializer.Serialize(root);
        }
        catch { return null; }
    }

    public static IEnumerable<NPC> Npcs(IDbConnection db, string prefix) =>
        db.Query<NPC>($"SELECT NPCId, Name, Role, BuildingName, SecretInfo FROM {prefix}NPCs WHERE IsSuspect = 1 ORDER BY NPCId");

    public static IEnumerable<Clue> Clues(IDbConnection db, string prefix) =>
        db.Query<Clue>($"SELECT ClueId, RelatedNPCId, Title, Description FROM {prefix}Clues ORDER BY ClueId");

    private static string Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
}
