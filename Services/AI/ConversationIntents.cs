using System;
using System.Collections.Generic;
using System.Linq;
using DedektiflikRPG.Models;

namespace DedektiflikRPG.Services.AI;

/// <summary>
/// Üç yerel motorun (LocalAiEngine, YikikkoyAiEngine, KaraormanAiEngine) ortak "konuşma niyeti" katmanı.
/// Soru motora gitmeden önce sohbet niyetleri ayrılır: hal hatır, teşekkür / övgü, özür, vedalaşma, hava ve konu dışı,
/// hakaret, ve "sence katil kim?" diye şüphe sormak. Böylece "çok yardımcı oldun" selam sanılmaz, "hava nasıl?"
/// bir önceki konunun devamı sanılmaz, "kim öldürmüş olabilir?" sorusuna mazeret anlatılmaz.
/// Cevaplar kişinin mesleğine, kasabanın havasına ve katil olup olmamasına göre değişir; aynı cümle üst üste tekrar etmez.
/// Web (sunucu) ve 3D oyun aynı dosyayı kullanır (Dedektif_3D/Tools/sync_ai.py kopyalar).
/// </summary>
public static class ConversationIntents
{
    public enum Kind { None, Greeting, HowAreYou, Thanks, Apology, Goodbye, Weather, Insult, AskSuspicion }

    /// <summary>Sunucu ya da oyun kişi adlarını bilir; verilmezse motorlar kendi tablolarını kullanır.</summary>
    public static Func<int, string?>? NameOf;

    static bool Has(string padded, params string[] keys)
    {
        foreach (var k in keys) if (padded.Contains(k)) return true;
        return false;
    }

    /// <summary>ascii: TurkishTextEngine.NormalizeToAscii ile küçük harf ve aksansız hâle getirilmiş soru.</summary>
    public static Kind Detect(string ascii)
    {
        string s = " " + System.Text.RegularExpressions.Regex.Replace(ascii ?? "", @"[^a-z0-9 ]", " ") + " ";
        s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ");
        int words = s.Trim().Length == 0 ? 0 : s.Trim().Split(' ').Length;
        // Doğrudan suçlama motorun kendi işi
        if (Has(s, "katil sensin", " sen oldurdun", "sen mi oldurdun", "itiraf et", " katilsin", " suclusun", "oldurdun mu", "sen yaptin", "katil sen"))
            return Kind.None;
        if (Has(s, "kim oldurmus", "kim oldurdu", "katil kim", "kim katil", "sence kim", "kimden suphelen", "suphelendigin", "kimden suphe", "kim yapmis", "kim yapti",
                "kim olabilir", "katil olabilir", "sence katil", "kimi supheli", "kim yapmis olabilir", "kimin isi", "supheli kim", "sence hangisi"))
            return Kind.AskSuspicion;
        if (Has(s, " aptal", " salak", "gerizekali", " ahmak", " budala", " pislik", " serefsiz", " alcak ", " kopek ", " hayvan "))
            return Kind.Insult;
        bool crime = Has(s, " gece", "nerede", " delil", "cinayet", " kurban", " saat", "olduruldu", " ceset", " silah", " borc", " para ");
        if (Has(s, "tesekkur", " sag ol", " sagol", " sagolun", "sag olun", "eyvallah", "yardimci oldun", "yardimci oldunuz", " aferin", " helal", "iyi is ",
                "harikasin", "cok iyisin", "iyi bir insan", "minnettar", "eline saglik", "cok yardimci", "bravo", "tebrik", " sagolasin", "allah razi"))
            return Kind.Thanks;
        if (Has(s, " ozur", "kusura bakma", " affet", " affedersin", "pardon"))
            return Kind.Apology;
        if (Has(s, "hosca kal", "gorusuruz", "allaha ismarladik", "kendine iyi bak", "gorusmek uzere", "simdilik bu kadar", "ben gidiyorum", " hadi bana eyvallah"))
            return Kind.Goodbye;
        if (Has(s, "nasilsin", "naber", "ne haber", "ne var ne yok", "nasil gidiyor", "iyi misin", "keyfin nasil", "nasilsiniz", "ne yapiyorsun bugun", "ne alemdesin", "isler nasil"))
            return Kind.HowAreYou;
        if (!crime && Has(s, " hava ", "havalar", " yagmur", " sis ", " soguk", " sicak ", " ruzgar", " futbol", " yemek", " ne yedin", " sarki", " siir", "saka yap", "fikra"))
            return Kind.Weather;
        if (words <= 3 && Has(s, "merhaba", " selam", "gunaydin", "iyi aksamlar", "iyi gunler", "hayirli", "kolay gelsin", "selamun", "slm "))
            return Kind.Greeting;
        return Kind.None;
    }

    static string Work(string role)
    {
        string r = (role ?? "").ToLowerInvariant();
        (string k, string w)[] map =
        {
            ("kasap", "et tezgâhı"), ("eczac", "ilaç dolapları"), ("hekim", "hastalar"), ("odun", "balta ve kütükler"), ("manav", "meyve kasaları"),
            ("demirci", "ocak ve örs"), ("bakkal", "dükkânın hesabı"), ("muhtar", "köyün dertleri"), ("telgraf", "telgraf hattı"), ("kahve", "ocak ve demlik"),
            ("terzi", "makas ve iğne"), ("komiser", "karakolun evrakı"), ("kundura", "çizme tamiri"), ("ayakkab", "çizme tamiri"), ("çoban", "sürü"), ("coban", "sürü"),
            ("sahaf", "eski kitaplar"), ("tütün", "tütün yaprakları"), ("tutun", "tütün yaprakları"), ("gazya", "gaz yağı tenekeleri"), ("hurda", "hurda yığını"),
            ("imam", "cami ve cemaat"), ("öğretmen", "mektebin çocukları"), ("ogretmen", "mektebin çocukları"), ("hancı", "hanın müşterileri"), ("hanci", "hanın müşterileri"),
            ("kayık", "kayık ve ağlar"), ("kayik", "kayık ve ağlar"), ("balık", "ağlar"), ("balik", "ağlar"), ("değirmen", "değirmen taşı"), ("degirmen", "değirmen taşı"),
            ("fırın", "fırın ve hamur"), ("firin", "fırın ve hamur"), ("dokum", "dokuma tezgâhı"), ("aktar", "kurutulmuş otlar"), ("kömür", "kömür ocağı"), ("komur", "kömür ocağı"),
            ("avcı", "tuzaklar"), ("avci", "tuzaklar"), ("arabac", "arabalar ve atlar"), ("kafile", "kafilenin yükü"), ("şifac", "şifalı otlar"), ("sifac", "şifalı otlar"),
            ("hızar", "hızar"), ("hizar", "hızar"), ("bekçi", "nöbet"), ("bekci", "nöbet"), ("jandarma", "devriye"), ("onbaşı", "devriye"), ("hamam", "hamamın kurnaları"),
            ("tabak", "deri tabaklama"), ("ambar", "ambarın hesabı"), ("seyis", "atlar"), ("posta", "posta torbaları"),
        };
        foreach (var (k, w) in map) if (r.Contains(k)) return w;
        return "işim gücüm";
    }

    static string WeatherLine(string town)
    {
        switch (town)
        {
            case "golge_sehir": return "Bu yağmur dinmeyecek amirim, sokaklar çamur deryası; gece gaz lambası bile zor yanıyor.";
            case "sisoren": return "Sis yine yamaçtan indi amirim, iki adım ötesi görünmüyor. Dağın havası böyledir, insanı da içine kapatır.";
            case "yikikkoy": return "Göl rüzgârı kemiklere işliyor amirim. Bir de şu kızıl ay... Köyde kimse ona uzun uzun bakmaz, uğursuzdur.";
            case "karaorman": return "Ormanın sisi gece daha da koyulaşıyor; çamların arası zifiri olur, yolunu kaybeden geri dönemez.";
            default: return "Çisenti eksik olmuyor amirim, kasabanın üstünde mavi bir soğuk var.";
        }
    }

    static string Pick(string[] lines, string seed, int turn, string? last)
    {
        int h = 0; foreach (var c in seed ?? "") h = h * 31 + c;
        int start = Math.Abs(h + turn * 7) % lines.Length;
        for (int i = 0; i < lines.Length; i++)
        {
            var l = lines[(start + i) % lines.Length];
            if (last == null || !string.Equals(l, last, StringComparison.Ordinal)) return l;
        }
        return lines[start];
    }

    /// <summary>Sohbet niyetinin cevabı. Emotion ve baskı artışı ile döner. AskSuspicion ve None için null.</summary>
    public static (string Text, string Emotion, int Stress)? Answer(Kind k, string name, string role, bool guilty, int stress, string town, IList<DialogLog>? history)
    {
        if (k == Kind.None || k == Kind.AskSuspicion) return null;
        string w = Work(role);
        string? last = history?.FirstOrDefault()?.NPCResponse;
        int turn = history?.Count ?? 0;
        bool shaky = guilty && stress >= 35;
        string[] lines;
        string emo = "Sakin"; int st = 0;
        switch (k)
        {
            case Kind.Greeting:
                lines = guilty
                    ? new[] { $"*Kapıya bir göz atar* Hoş geldiniz amirim... Yine mi siz? Buyurun.", $"Merhaba amirim. {char.ToUpper(w[0]) + w.Substring(1)} başındaydım, ne soracaksanız çabuk sorun." }
                    : new[] { $"Hoş geldiniz amirim. {char.ToUpper(w[0]) + w.Substring(1)} başındaydım, buyurun dinliyorum.", "Aleykümselam amirim, gelin oturun şöyle. Ne sormak istersiniz?", "Merhaba Dedektif Bey. Bu karanlık işte size nasıl yardım edebilirim?" };
                break;
            case Kind.HowAreYou:
                lines = shaky
                    ? new[] { "*Bir an duraksar* İyiyim... iyiyim amirim. Neden sordunuz ki?", $"Uykusuzum biraz, o kadar. {char.ToUpper(w[0]) + w.Substring(1)} yorar insanı. *Gözlerini kaçırır*" }
                    : guilty
                        ? new[] { "Ne olsun amirim, ayaktayız. Kasabada bir ölü varken keyif mi kalır?", $"İyiyim, sağ olun. {char.ToUpper(w[0]) + w.Substring(1)} derken gün geçiyor işte. Siz ne soracaktınız?" }
                        : new[] { $"Nasıl olalım amirim, {w} derken gün bitiyor. Bu cinayetten sonra kimsenin uykusu düzgün değil.",
                                  "Şükür ayaktayız. Ama kasabada bir ölü varken 'iyiyim' demek dilime ağır geliyor.",
                                  "İyiyim amirim, sorduğunuz için sağ olun. Siz nasılsınız? Bu soruşturma sizi de yormuştur." };
                emo = shaky ? "Tedirgin" : "Sakin"; st = shaky ? 3 : 0;
                break;
            case Kind.Thanks:
                lines = guilty
                    ? new[] { "*Rahatlamış gibi gülümser* Estağfurullah amirim... Ben bildiğim her şeyi anlattım zaten.", "Ne demek, ne demek. *Biraz fazla hızlı konuşur* Başka bir şey lazım olursa buradayım amirim.", "*Omuzları gevşer* Sağ olun. Umarım asıl suçluyu çabuk bulursunuz." }
                    : new[] { "Ne demek amirim, vazifemiz. Katil bulunsun da kasaba rahat bir nefes alsın.", "Estağfurullah. Elimden geleni yaptım, gerisi sizin ferasetinize kalmış.", "Sağ olun amirim. Ama asıl teşekkürü katili yakaladığınızda ben size edeceğim.", "*Hafifçe gülümser* İyi ki geldiniz amirim. Bu kasabada dinlenmek bile iyi geliyor insana." };
                emo = guilty ? "Rahatlamış" : "Memnun";
                break;
            case Kind.Apology:
                lines = guilty
                    ? new[] { "*Kaşlarını kaldırır* Özür mü? Yok amirim, gönül koymadım... Koymadım.", "Önemli değil. Siz işinizi yapıyorsunuz, ben de... ben de işimi." }
                    : new[] { "Önemli değil amirim, işiniz zor, anlıyorum.", "Estağfurullah, kırılmadım. Bu kadar ölüm kalım işinde sert konuşmak olur." };
                break;
            case Kind.Goodbye:
                lines = guilty
                    ? new[] { "Güle güle amirim. *Arkanızdan uzun uzun bakar*", "Allah'a emanet. *Kapı kapanınca derin bir nefes verir*" }
                    : new[] { "Allah'a emanet amirim. Bir şey hatırlarsam haber veririm.", "Güle güle Dedektif Bey. Kendinize dikkat edin, gece sokaklar tekin değil." };
                break;
            case Kind.Weather:
                string wl = WeatherLine(town);
                lines = guilty
                    ? new[] { $"Hava mı? *Şaşırır, sonra toparlanır* {wl}", $"*Pencereye bakar* {wl} Neden soruyorsunuz, o geceyle ilgisi mi var?" }
                    : new[] { wl, $"{wl} Ama siz buraya havayı konuşmaya gelmediniz herhalde amirim.", $"*Gülümser* {wl} Neyse, başka ne sormak istersiniz?" };
                break;
            case Kind.Insult:
                lines = guilty
                    ? new[] { "*Yumruklarını sıkar* Laflarınıza dikkat edin amirim! Bağırınca masumlar suçlu olmaz!", "*Yüzü kızarır* Hakaret etmeye hakkınız yok! Sorunuz neyse sorun, gerisini dinlemem." }
                    : new[] { "Bana hakaret etmeye hakkınız yok amirim! Ben kimseye kötülük yapmadım.", "*Sertçe bakar* Kibar olun Dedektif Bey. Size yardım etmeye çalışıyorum." };
                emo = "Öfkeli"; st = 5;
                break;
            default: return null;
        }
        return (Pick(lines, name + k, turn, last), emo, st);
    }

    /// <summary>"Sence katil kim?" sorusunda kimin işaret edileceği: masum yarı yarıya gerçek katili, katil hep başkasını gösterir.</summary>
    public static int SuspicionTarget(int self, int guiltyId, IList<int> others, int turn)
    {
        var pool = others.Where(o => o != self).ToList();
        if (pool.Count == 0) return guiltyId;
        if (self != guiltyId && guiltyId != self && pool.Contains(guiltyId) && (turn + self) % 2 == 0) return guiltyId;
        var candidates = pool.Where(o => o != guiltyId || self != guiltyId).Where(o => o != (self == guiltyId ? self : -1)).ToList();
        if (self == guiltyId) candidates = pool.Where(o => o != guiltyId).ToList();
        return candidates.Count == 0 ? pool[0] : candidates[Math.Abs(self * 7 + turn * 3) % candidates.Count];
    }
}
