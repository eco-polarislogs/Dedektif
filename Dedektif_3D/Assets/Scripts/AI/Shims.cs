// Sunucudan kopyalanan yapay zekâ motorunun (AI/Server) Unity'de derlenmesi için gereken küçük uyum katmanı.
// Gemini ve veritabanı oyunda yok: Gemini hep "duraklatılmış", veritabanı havuzu boş döner; motor kendi yerel zekâsıyla cevaplar.
#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DedektiflikRPG.Models;

namespace System.Runtime.CompilerServices
{
    /// <summary>C# 9 'init' ve record için (Unity'nin .NET Standard profilinde yok).</summary>
    internal static class IsExternalInit { }
}

namespace Dedektif3D.AI.Json
{
    public enum JsonValueKind { Undefined, Object, Array, String, Number, True, False, Null }

    public readonly struct JsonProperty
    {
        public string Name { get; }
        public JsonElement Value { get; }
        public JsonProperty(string name, JsonElement value) { Name = name; Value = value; }
    }

    /// <summary>System.Text.Json.JsonElement'in motorun kullandığı kadarı.</summary>
    public readonly struct JsonElement
    {
        readonly object? _v;
        readonly bool _set;
        internal JsonElement(object? v) { _v = v; _set = true; }

        public JsonValueKind ValueKind => !_set ? JsonValueKind.Undefined : _v switch
        {
            null => JsonValueKind.Null,
            Dictionary<string, object?> => JsonValueKind.Object,
            List<object?> => JsonValueKind.Array,
            string => JsonValueKind.String,
            bool b => b ? JsonValueKind.True : JsonValueKind.False,
            _ => JsonValueKind.Number
        };

        public JsonElement GetProperty(string name)
        {
            if (TryGetProperty(name, out var e)) return e;
            throw new KeyNotFoundException(name);
        }

        public bool TryGetProperty(string name, out JsonElement value)
        {
            if (_v is Dictionary<string, object?> d && d.TryGetValue(name, out var o)) { value = new JsonElement(o); return true; }
            value = default; return false;
        }

        public JsonElement this[int i] => _v is List<object?> l ? new JsonElement(l[i]) : throw new InvalidOperationException("dizi değil");
        public int GetArrayLength() => _v is List<object?> l ? l.Count : 0;
        public IEnumerable<JsonElement> EnumerateArray() => _v is List<object?> l ? l.Select(x => new JsonElement(x)) : Enumerable.Empty<JsonElement>();
        public IEnumerable<JsonProperty> EnumerateObject() => _v is Dictionary<string, object?> d ? d.Select(kv => new JsonProperty(kv.Key, new JsonElement(kv.Value))) : Enumerable.Empty<JsonProperty>();
        public string? GetString() => _v as string;
        public int GetInt32() => Convert.ToInt32(_v, CultureInfo.InvariantCulture);
        public double GetDouble() => Convert.ToDouble(_v, CultureInfo.InvariantCulture);
        public bool GetBoolean() => _v is bool b && b;
        public override string ToString() => _v?.ToString() ?? "";
        internal object? Raw => _v;
    }

    public sealed class JsonDocument : IDisposable
    {
        public JsonElement RootElement { get; }
        JsonDocument(object? root) { RootElement = new JsonElement(root); }
        public static JsonDocument Parse(string json) => new JsonDocument(new Parser(json).Value());
        public void Dispose() { }
    }

    public static class JsonSerializer
    {
        /// <summary>Yalnız düz nesne → Dictionary&lt;string,string&gt; (veritabanı havuzunun suçlu cevapları).</summary>
        public static T? Deserialize<T>(string json) where T : class
        {
            var root = JsonDocument.Parse(json).RootElement;
            if (typeof(T) == typeof(Dictionary<string, string>))
                return root.EnumerateObject().ToDictionary(p => p.Name, p => p.Value.ToString()) as T;
            return null;
        }
    }

    sealed class Parser
    {
        readonly string s; int i;
        public Parser(string s) { this.s = s; }
        void Ws() { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }
        public object? Value()
        {
            Ws();
            if (i >= s.Length) return null;
            char c = s[i];
            if (c == '{') return Obj();
            if (c == '[') return Arr();
            if (c == '"') return Str();
            if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "true", 0, 4) == 0) { i += 4; return true; }
            if (s.Length - i >= 5 && string.CompareOrdinal(s, i, "false", 0, 5) == 0) { i += 5; return false; }
            if (s.Length - i >= 4 && string.CompareOrdinal(s, i, "null", 0, 4) == 0) { i += 4; return null; }
            int st = i;
            while (i < s.Length && "+-.0123456789eE".IndexOf(s[i]) >= 0) i++;
            return double.Parse(s.Substring(st, i - st), CultureInfo.InvariantCulture);
        }
        Dictionary<string, object?> Obj()
        {
            var d = new Dictionary<string, object?>(); i++;
            while (true)
            {
                Ws(); if (s[i] == '}') { i++; return d; }
                var k = Str(); Ws(); i++; // ':'
                d[k] = Value(); Ws();
                if (s[i] == ',') { i++; continue; }
                i++; return d;
            }
        }
        List<object?> Arr()
        {
            var l = new List<object?>(); i++;
            while (true)
            {
                Ws(); if (s[i] == ']') { i++; return l; }
                l.Add(Value()); Ws();
                if (s[i] == ',') { i++; continue; }
                i++; return l;
            }
        }
        string Str()
        {
            var sb = new StringBuilder(); i++;
            while (s[i] != '"')
            {
                char c = s[i++];
                if (c != '\\') { sb.Append(c); continue; }
                char e = s[i++];
                switch (e)
                {
                    case 'n': sb.Append('\n'); break;
                    case 't': sb.Append('\t'); break;
                    case 'r': sb.Append('\r'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u': sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber)); i += 4; break;
                    default: sb.Append(e); break;
                }
            }
            i++;
            return sb.ToString();
        }
    }
}

namespace DedektiflikRPG.Data
{
    /// <summary>Oyunda veritabanı yok: yerel yapay zekâ havuzu boş, motor kendi zekâsıyla cevaplar.</summary>
    public class DatabaseRepository
    {
        public Task<IEnumerable<NPCDialogue>> GetLocalAIPoolAsync(int npcId) => Task.FromResult<IEnumerable<NPCDialogue>>(Array.Empty<NPCDialogue>());
    }

    /// <summary>Hikâye JSON'ları oyunda StreamingAssets/AI içinde.</summary>
    public static class TownStoryTables
    {
        public static string? FindJson(string name)
        {
            var p = System.IO.Path.Combine(UnityEngine.Application.streamingAssetsPath, "AI", name);
            return System.IO.File.Exists(p) ? p : null;
        }
        public static string? LoadRootJson(System.Data.IDbConnection db, string prefix) => null;
    }
}

namespace DedektiflikRPG.Services.AI
{
    /// <summary>Gemini oyunda yok: hep duraklatılmış sayılır, motor yerel cevaba geçer.</summary>
    public class AntigravityAiService
    {
        public AntigravityAiService(string key, string model) { }
        public static bool IsPaused => true;
        public static bool IsFailure(AIInteractionResponse? r) => true;
        public Task<AIInteractionResponse> GetNPCResponseAsync(NPC npc, string q, List<Clue> clues, bool guilty, List<DialogLog> history) => Task.FromResult(new AIInteractionResponse());
        public Task<AIInteractionResponse?> GetStoryResponseAsync(string prompt, string q) => Task.FromResult<AIInteractionResponse?>(null);
    }
}

namespace DedektiflikRPG.Services
{
    /// <summary>Sunucudaki oturumun motorun kullandığı kadarı: konuşma geçmişi ve kişi başı baskı.</summary>
    public class PlayerSession
    {
        readonly List<DialogLog> _dialogs = new List<DialogLog>();
        readonly Dictionary<int, int> _stress = new Dictionary<int, int>();
        public static string TownOfNpc(int npcId) => npcId >= 600 && npcId < 700 ? "karaorman" : npcId >= 400 ? "yikikkoy" : npcId >= 200 ? "sisoren" : npcId >= 100 ? "golge_sehir" : "gizemli";
        public void AddDialog(DialogLog log) => _dialogs.Add(log);
        public List<DialogLog> RecentDialogs(int npcId, int count) => _dialogs.Where(d => d.NPCId == npcId).Reverse().Take(count).ToList();
        public int GetYikikkoyStress(int npcId) => _stress.TryGetValue(npcId, out var v) ? v : 0;
        public void AddYikikkoyStress(int npcId, int amount) => _stress[npcId] = Math.Max(0, Math.Min(100, GetYikikkoyStress(npcId) + amount));
    }
}
