using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using DedektiflikRPG.Controllers;
using DedektiflikRPG.Core.Interfaces;
using DedektiflikRPG.Data;
using DedektiflikRPG.Models;
using DedektiflikRPG.Services;
using DedektiflikRPG.Services.AI;
using DedektiflikRPG.Services.Forensic;
using DedektiflikRPG.UI;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DedektiflikRPG;

class Program
{
    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var config = LoadConfiguration();
        var isPostgres = config.DatabaseProvider?.Equals("PostgreSQL", StringComparison.OrdinalIgnoreCase) == true;
        var connectionString = isPostgres && !string.IsNullOrEmpty(config.PostgresConnectionString)
            ? config.PostgresConnectionString
            : config.ConnectionString;

        var geminiApiKey = config.GeminiApiKey;
        var geminiModel = config.GeminiModel;

        if (string.IsNullOrEmpty(geminiApiKey))
            geminiApiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "";

        // Veritabanı kontrolü ve Seed (PostgreSQL veya SQLite)
        var repository = new DatabaseRepository(connectionString, config.DatabaseProvider);
        bool dbConnected = await repository.TestConnectionAsync();

        if (dbConnected)
        {
            await repository.SeedDataAsync();
            // Yıkıkköy / Karaorman: JSON hikâyesi ortak veritabanına yazılır, sunucu oradan okur
            await repository.EnsureStoryTownTablesAsync();
            try
            {
                await repository.EnsureHelperTablesAsync();
                await repository.SeedHelperMessagesAsync();
                await repository.EnsureGolgeSehirTablesAsync();
                await repository.EnsureSisorenTablesAsync();
                
                using var db = repository.CreateConnection();
                var count = await Dapper.SqlMapper.ExecuteScalarAsync<int>(db, "SELECT COUNT(*) FROM NPCDialogues");
                Console.WriteLine($"  🧠 Yerel AI Veritabanında {count:N0} adet senaryo ve diyalog aktif!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ⚠️ Yardımcı tablo oluşturma hatası: {ex.Message}");
            }
        }

        // Eğer console modunda çalıştırılmak istenirse
        if (args.Contains("--console"))
        {
            if (!dbConnected)
            {
                Console.WriteLine("Hata: Veritabanı bağlantısı kurulamadı. Konsol modu başlatılamıyor.");
                return;
            }
            var aiService = new AntigravityAiService(geminiApiKey, geminiModel);
            var dialogManager = new DialogManager(repository, aiService);
            var consoleUI = new ConsoleUI(repository, dialogManager);
            await consoleUI.RunAsync();
            return;
        }

        // Web Modu (Katmanlı Mimari ve DI Servisleri)
        var builder = WebApplication.CreateBuilder(args);

        // Dependency Injection Servis Kayıtları
        // Ortak (statik) veri kaynağı: tüm oyuncular tarafından yalnızca OKUNUR
        builder.Services.AddSingleton(repository);
        builder.Services.AddSingleton<IAIService>(sp => new LocalAiEngine(repository, geminiApiKey, geminiModel));

        // Oyuncuya özel durum: her tarayıcı kendi oturum kimliğiyle (X-Session-Id) tamamen bağımsız oynar
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSingleton<PlayerSessionStore>();
        builder.Services.AddScoped<PlayerSession>(sp =>
        {
            var ctx = sp.GetRequiredService<Microsoft.AspNetCore.Http.IHttpContextAccessor>().HttpContext;
            string? sid = ctx?.Request.Headers["X-Session-Id"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(sid)) sid = ctx?.Request.Query["sid"].FirstOrDefault();
            return sp.GetRequiredService<PlayerSessionStore>().GetOrCreate(sid);
        });
        builder.Services.AddScoped<IGameRepository>(sp => new SessionGameRepository(sp.GetRequiredService<DatabaseRepository>(), sp.GetRequiredService<PlayerSession>()));
        builder.Services.AddScoped<IForensicService>(sp => sp.GetRequiredService<PlayerSession>().Forensic);

        // CORS — Geliştirme ortamında yalnızca localhost'a izin ver
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("GameCors", policy =>
            {
                policy.WithOrigins("http://localhost:5000", "http://127.0.0.1:5000")
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        // JSON Serialization — Türkçe karakter desteği (ş, ç, ğ, ü, ö, ı, İ escape edilmez)
        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        });

        var app = builder.Build();

        // Statik Dosyaları Sun
        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.UseCors("GameCors");

        // Türkçe karakter güvencesi: Tüm JSON yanıtlarına UTF-8 charset zorla
        app.Use(async (context, next) =>
        {
            context.Response.OnStarting(() =>
            {
                var ct = context.Response.ContentType;
                if (ct != null && ct.Contains("application/json") && !ct.Contains("charset"))
                {
                    context.Response.ContentType = ct + "; charset=utf-8";
                }
                return Task.CompletedTask;
            });
            await next();
        });

        // Katmanlı API Endpoints Haritalaması
        app.MapUnifiedEndpoints();
        app.MapGameEndpoints();
        GameEndpoints.MapSisorenEndpoints(app);
        app.MapYikikkoyEndpoints();
        app.MapKaraormanEndpoints();
        // Medya stüdyosu yalnız geliştirici makinesinde: sunucuda program başlatır ve ücretli API çağırır.
        // Herkese açık yayında (PORT veya DEDEKTIF_PUBLIC=1) hiç bağlanmaz.
        if (!IsPublicDeployment()) app.MapStudioEndpoints();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n  🌍 Akıllı Dedektiflik RPG Web Sunucusu Başlatıldı! (Katmanlı Mimari v4.0)");
        Console.WriteLine("  👉 Tarayıcıda Açın: http://localhost:5000 \n");
        Console.ResetColor();

        // DEDEKTIF_URL verilmezse her zamanki gibi 5000 portunda çalışır
        // Bulut barındırıcılar (Render, Railway, Fly, Azure) portu PORT ile verir: tüm arayüzlerde dinle.
        var port = Environment.GetEnvironmentVariable("PORT");
        var url = Environment.GetEnvironmentVariable("DEDEKTIF_URL")
                  ?? (string.IsNullOrWhiteSpace(port) ? "http://localhost:5000" : $"http://0.0.0.0:{port}");
        await app.RunAsync(url);
    }

    static bool IsPublicDeployment() =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("PORT")) ||
        Environment.GetEnvironmentVariable("DEDEKTIF_PUBLIC") == "1";

    private static AppConfig LoadConfiguration()
    {
        var configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(configPath)) configPath = "appsettings.json";

        if (File.Exists(configPath))
        {
            try
            {
                var json = File.ReadAllText(configPath);
                var config = JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return ApplyEnvironment(config ?? new AppConfig());
            }
            catch { }
        }
        // Ayar dosyası yoksa (ör. Docker / bulut) kurulum gerektirmeyen SQLite ile başla
        return ApplyEnvironment(new AppConfig { DatabaseProvider = "SQLite" });
    }

    /// <summary>Ortam değişkenleri ayar dosyasını ezer: şifre ve anahtarlar dosyaya yazılmadan verilebilir.</summary>
    private static AppConfig ApplyEnvironment(AppConfig c)
    {
        string? Env(string k) { var v = Environment.GetEnvironmentVariable(k); return string.IsNullOrWhiteSpace(v) ? null : v; }
        c.DatabaseProvider = Env("DEDEKTIF_DB_PROVIDER") ?? c.DatabaseProvider;
        if (Env("DEDEKTIF_PG_CONNECTION") is { } pg) c.PostgresConnectionString = pg;
        if (Env("DEDEKTIF_SQLITE_CONNECTION") is { } sq) c.ConnectionString = sq;
        c.GeminiApiKey = Env("GEMINI_API_KEY") ?? c.GeminiApiKey;
        c.GeminiModel = Env("GEMINI_MODEL") ?? c.GeminiModel;
        // Örnek dosyadaki yer tutucu anahtar gerçek anahtar sayılmaz (boşuna istek ve 401 beklemesi olmasın)
        if (c.GeminiApiKey.StartsWith("YOUR_", StringComparison.OrdinalIgnoreCase)) c.GeminiApiKey = "";
        return c;
    }
}

public class ClueActionRequest
{
    public string Status { get; set; } = string.Empty;
}

public class InterrogationRequest
{
    public int NpcId { get; set; }
    public string Question { get; set; } = string.Empty;
    public int? GuiltyNpcId { get; set; }
}

public class AccuseRequest
{
    public int NpcId { get; set; }
    public int? GuiltyNpcId { get; set; }
}

public class AppConfig
{
    public string DatabaseProvider { get; set; } = "PostgreSQL";
    public string PostgresConnectionString { get; set; } = "Host=localhost;Port=5432;Database=dedektiflik_rpg;Username=postgres;Password=postgres";
    public string ConnectionString { get; set; } = "Data Source=Data/dedektiflik.db";
    public string GeminiApiKey { get; set; } = "";
    public string GeminiModel { get; set; } = "gemini-2.0-flash";
}

public class SessionStartRequest
{
    public int GuiltyNpcId { get; set; }
}

public class SessionEndRequest
{
    public int SessionId { get; set; }
    public string Result { get; set; } = string.Empty;
    public int? AccusedNpcId { get; set; }
    public int TotalQuestions { get; set; }
    public int CluesCollected { get; set; }
}

public class ActionLogRequest
{
    public int SessionId { get; set; }
    public string ActionType { get; set; } = string.Empty;
    public int? TargetId { get; set; }
    public string? Details { get; set; }
}

public class AnalyzeCluesRequest
{
    public List<int>? ClueIds { get; set; }
}

public class GameStateSaveRequest
{
    public int SessionId { get; set; }
    public string StateData { get; set; } = string.Empty;
}

public class DialogLogRequest
{
    public int NpcId { get; set; }
    public string PlayerQuestion { get; set; } = string.Empty;
    public string NpcResponse { get; set; } = string.Empty;
    public int Difficulty { get; set; }
    public string Category { get; set; } = string.Empty;
}

public class ForensicSubmitRequest
{
    public int ClueId { get; set; }
    public string ClueName { get; set; } = string.Empty;
    public string FindingText { get; set; } = string.Empty;
}
