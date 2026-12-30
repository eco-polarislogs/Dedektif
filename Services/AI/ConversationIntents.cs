using System;
using System.Collections.Generic;
using System.Linq;
using DedektiflikRPG.Models;

namespace DedektiflikRPG.Services.AI;

/// <summary>
/// Üç yerel motorun (LocalAiEngine, YikikkoyAiEngine, KaraormanAiEngine) ortak "konuşma niyeti" katmanı.
/// Soru motora gitmeden önce sohbet niyetleri ayrılır: selam, hal hatır, teşekkür / övgü, özür, veda, hava ve konu dışı,
/// hakaret, iğneleme / alay, laf sokma / kışkırtma, blöf ("seni gördüler"), tehdit, rüşvet, teselli / güven verme,
/// kişisel sohbet (aile, memleket, iş, boş vakit, yaş), şaka, onay sözcükleri ("tamam", "peki"), anlamsız yazı,
/// "sen bir makine misin?" gibi oyun dışı sorular, iltifat, acele ettirme ve "sence katil kim?".
/// Her kişinin kendi sesi vardır (sert, kibar, ürkek, alaycı, geveze, suskun, hüzünlü): kişilik yazısından ya da
/// meslekten çıkarılır. Katil ile masumun aynı söze verdiği tepki farklıdır; katil baskı arttıkça çatlar, masum
/// sıkışınca cinayetle ilgisi olmayan kendi sırrını açabilir (kırmızı ringa). Aynı sertlik üst üste gelirse kişi
/// kapanır. Yazım hataları ve sohbet kısaltmaları (nrdeydin, napıyon, bişey, tşk, biliyomusun) önce düzeltilir.
/// Web (sunucu) ve 3D oyun aynı dosyayı kullanır (Dedektif_3D/Tools/sync_ai.py kopyalar).
/// </summary>
public static class ConversationIntents
{
    public enum Kind
    {
        None, Greeting, HowAreYou, Thanks, Apology, Goodbye, Weather, Insult, AskSuspicion,
        Needle, Provoke, Bluff, Threat, Bribe, Empathy, Family, Origin, Job, Hobby, Age, Joke, Ack, Gibberish, Meta, Flirt, Rush
    }

    /// <summary>Sunucu ya da oyun kişi adlarını bilir; verilmezse motorlar kendi tablolarını kullanır.</summary>
    public static Func<int, string?>? NameOf;

    static bool Has(string padded, params string[] keys)
    {
        foreach (var k in keys) if (padded.Contains(k)) return true;
        return false;
    }

    // Bulanık düzeltme sözlüğü: tek harf hatalı yazılan anahtar sözcükler (tesekur, ozr, gorusuz...) buna göre onarılır.
    static readonly string[] Vocab =
    {
        "tesekkur", "tesekkurler", "merhaba", "nasilsin", "nasilsiniz", "gorusuruz", "neredeydin", "nerede", "oldurdun", "katil", "masum", "yalanci",
        "hakaret", "rusvet", "bahsis", "zindan", "tutuklarim", "asarim", "kusura", "affedersin", "ozur", "gunaydin", "yardimci", "inaniyorum",
        "sakliyorsun", "biliyorum", "biliyorsun", "gordum", "gordular", "parmak", "tanik", "sahit", "itiraf", "memleket", "cocuklarin", "ailen",
        "evlisin", "kardesin", "yasindasin", "seviyorum", "guzelsin", "yakisikli", "korkma", "uzulme", "koruyacagim", "basin", "sagolsun",
        "yagmur", "soguk", "ruzgar", "fikra", "espri", "komik", "acele", "cabuk", "makine", "robot", "yapay", "tamam", "anladim",
    };

    /// <summary>ascii: TurkishTextEngine.NormalizeToAscii ile küçük harf ve aksansız hâle getirilmiş soru.</summary>
    public static Kind Detect(string ascii)
    {
        string clean = System.Text.RegularExpressions.Regex.Replace(ascii ?? "", @"[^a-z0-9 ]", " ");
        clean = System.Text.RegularExpressions.Regex.Replace(clean, @"\s+", " ").Trim();
        if (clean.Length == 0) return Kind.Gibberish;
        var toks = clean.Split(' ').Select(Fuzzy).ToArray();
        if (toks.All(IsMash)) return Kind.Gibberish;
        string s = " " + string.Join(" ", toks) + " ";
        int words = toks.Length;

        // Doğrudan suçlama ve yalan ithamı motorun kendi işi (delile ve sorgu turuna bakar)
        if (Has(s, "katil sensin", " sen oldurdun", "sen mi oldurdun", "itiraf et", " katilsin", " suclusun", "oldurdun mu", "sen yaptin", "katil sen",
                "yalan soyluyorsun", "yalan atiyorsun", "celisiyorsun", "celiski"))
            return Kind.None;
        if (Has(s, "kim oldurmus", "kim oldurdu", "katil kim", "kim katil", "sence kim", "kimden suphelen", "suphelendigin", "kimden suphe", "kim yapmis", "kim yapti",
                "kim olabilir", "katil olabilir", "sence katil", "kimi supheli", "kim yapmis olabilir", "kimin isi", "supheli kim", "sence hangisi", "kimden kuskulan", "kimin yaptigini", "kimin oldurdugunu", "katili biliyor", "katili tahmin", "kimden şüphe"))
            return Kind.AskSuspicion;
        if (Has(s, "yapay zeka", " robot", " bot mu", " botsun", " makine misin", "chatgpt", " gpt ", " oyun mu bu", "gercek misin", "gercek biri misin", "program misin", " npc "))
            return Kind.Meta;
        if (Has(s, " aptal", " salak", "gerizekali", " ahmak", " budala", " pislik", " serefsiz", " alcak ", " kopek ", " hayvan ", " mal misin", " geri zekali", " ebleh", " dangalak", " hiyar ", " odun ", " beyinsiz"))
            return Kind.Insult;
        if (Has(s, "rusvet", "bahsis", " para vereyim", " para versem", " altin vereyim", "anlasalim", "aramizda kalsin", " bir el atarim", " kimseye soylemem", " seni kurtaririm", " goz yumarim", " kesene "))
            return Kind.Bribe;
        if (Has(s, " asarim", " astiririm", "darag", "idam", "zindan", "hapse ", "hapsi boylarsin", "tutuklarim", "tutuklayacagim", "kelepce", " surgun", "sonun kotu", "pisman edecegim", "pisman olursun",
                "canini yakarim", "seni bitiririm", "mahvederim", "ipe ", " kurek ", "hucreye", "nezarete"))
            return Kind.Threat;
        if (Has(s, " seni gordu", " seni gormusler", " seni gordular", " seni gormus", "seni gordum", " tanik var", " tanigimiz var", " sahidimiz var", " sahit var", "parmak izin", "izlerin cikti",
                "her seyi biliyorum", " hersey ortada", " her sey ortada", "seni ele verdi", "itiraf etti", "her seyi anlatti", "seni sordu", "senin adini verdi", "adini verdi", "kanit elimde", "delil elimde", "elimde kanit", "elimde delil"))
            return Kind.Bluff;
        if (Has(s, "cok masum", "masum rolu", "masum gorun", " tabi tabi", " tabii tabii", " inandim ", "inandim sana", " ne kadar da ", " yuzun kizardi", " elin titriyor", " ellerin titriyor", " terliyorsun",
                " sesin titriyor", "gozlerini kaciriyorsun", "gozunu kaciriyorsun", " hikaye uydur", " masal anlat", " masal okuma", " rol yapma", " numara yapma", " yemezler", " kim inanir", "cok rahatsin",
                " pek sakin", " cok bilmis", " cok konusuyorsun", " aklin sira", " kurnazsin", " cok akillisin", " cok zekisin", " ne tesaduf", "ne guzel tesaduf", " cok uygun", " ne kadar rahat"))
            return Kind.Needle;
        if (Has(s, "senin gibiler", "senin gibi biri", "haddini bil", "sen kim oluyorsun", " zavalli", " korkak", "herkes senden", "herkes senin hakkinda", " senden nefret", " sevilmiyorsun", " kimse sevmiyor",
                " kimse sana", " dedikodun", " namin ", " adin cikmis", " kotu sohret", " beceriksiz", " isinden anlamiyorsun", " basarisiz", " ise yaramaz", " utanmiyor musun", "yuzun yok mu", " ayip sana"))
            return Kind.Provoke;
        bool crime = Has(s, " gece", "nerede", " delil", "cinayet", " kurban", " saat", "olduruldu", " ceset", " silah", " borc", " para ", " olay", " oldugu", " katil", " kan ", " olen", " oldu ",
                         " nazif", " tevfik", " vefat", " gormus", " gordun", " duydun", " supheli", " tahsildar", " olum");
        if (!crime && Has(s, "basin sagolsun", "basiniz sagolsun", " uzgunum", " cok uzuldum", " zor olmali", " uzulme", " korkma", "seni koruyacagim", "sizi koruyacagim", " guvendesin", " merak etme",
                " sana inaniyorum", " size inaniyorum", " yanindayim", " sakin ol", " rahat ol", " endise etme", " seni anliyorum", " sizi anliyorum"))
            return Kind.Empathy;
        if (Has(s, "tesekkur", " sag ol", " sagol", " sagolun", "sag olun", "eyvallah", "yardimci oldun", "yardimci oldunuz", " aferin", " helal", "iyi is ",
                "harikasin", "cok iyisin", "iyi bir insan", "minnettar", "eline saglik", "cok yardimci", "bravo", "tebrik", " sagolasin", "allah razi", " tsk ", " tesekurler"))
            return Kind.Thanks;
        if (Has(s, " ozur", "kusura bakma", " affet", " affedersin", "pardon", " ozr "))
            return Kind.Apology;
        if (Has(s, "hosca kal", "gorusuruz", "allaha ismarladik", "kendine iyi bak", "gorusmek uzere", "simdilik bu kadar", "ben gidiyorum", " hadi bana eyvallah", " iyi geceler", " bay bay"))
            return Kind.Goodbye;
        if (!crime && Has(s, "seni seviyorum", " guzelsin", " cok guzel", " yakisikli", " evlen", " sevgilin", " askim", " tatlisin", " bir kahve icelim", " cok hossun"))
            return Kind.Flirt;
        if (Has(s, " cabuk ol", " acele et", " vaktim yok", " kisa kes", " lafi uzatma", " uzatma ", " hemen soyle", " sadede gel", " zamanim yok"))
            return Kind.Rush;
        if (Has(s, "nasilsin", "naber", "ne haber", "ne var ne yok", "nasil gidiyor", "iyi misin", "keyfin nasil", "nasilsiniz", "ne yapiyorsun bugun", "ne alemdesin", "isler nasil", " ne oldu sana", " yorgun gorunuyorsun"))
            return Kind.HowAreYou;
        if (!crime)
        {
            if (Has(s, " ailen", " evli misin", " evli mi", " esin ", " esin var", " cocugun", " cocuklarin", " annen", " baban", " kardesin", " kardesin var", " yalniz mi yasiyorsun", " kiminle yasiyorsun", " torun", " ailende"))
                return Kind.Family;
            if (Has(s, " burali misin", " nerelisin", " memleket", " nereden geldin", " ne zamandir burada", " kac yildir burada", " buraya ne zaman", " dogma buyume", " nerede dogdun", " nerede buyudun"))
                return Kind.Origin;
            if (Has(s, " ne is yap", " isin ne", " meslegin", " ne ile ugras", " neyle ugras", " gecimini", " kazancin", " isini seviyor", " bu isi ne zamandir", " ekmegini"))
                return Kind.Job;
            if (Has(s, " bos zaman", " ne seversin", " en sevdigin", " hobin", " keyif alir", " eglen", " okur musun", " kitap okur", " kahve icer", " cay icer", " tutun icer", " sigara icer"))
                return Kind.Hobby;
            if (Has(s, " kac yasinda", " yasin kac", " kac yasin", " yasin ne"))
                return Kind.Age;
            if (Has(s, " hava ", "havalar", " yagmur", " sis ", " soguk", " sicak ", " ruzgar", " futbol", " yemek", " ne yedin", " sarki", " siir", " yildiz"))
                return Kind.Weather;
        }
        if (Has(s, " haha", " hehe", " ahah", " sdfsd", " komik", "saka yap", "fikra", " espri", " gul biraz", " guldur", " kahkaha", " lol "))
            return Kind.Joke;
        if (words <= 2 && Has(s, " tamam ", " tmm ", " peki ", " anladim ", " anlasildi ", " hmm ", " hm ", " ok ", " okey ", " olur ", " ilginc ", " vay ", " aha ", " himm ", " oyle mi ", " anliyorum "))
            return Kind.Ack;
        if (words <= 3 && Has(s, "merhaba", " selam", "gunaydin", "iyi aksamlar", "iyi gunler", "hayirli", "kolay gelsin", "selamun", "slm "))
            return Kind.Greeting;
        return Kind.None;
    }

    // Klavye ezmesi: ünlüsüz ya da dört ünsüzü yan yana olan, sözlükte de olmayan sözcük ("asdfgh", "sdfsdf", "xxxx")
    static bool IsMash(string t)
    {
        if (t.Length < 4 || t.All(char.IsDigit)) return false;
        const string v = "aeiou";
        int vow = t.Count(c => v.IndexOf(c) >= 0);
        if (vow == 0) return !(t == "tmm" || t == "slm" || t == "mrb" || t == "nbr" || t == "tsk" || t == "hmm" || t == "hm");
        int run = 0, max = 0;
        foreach (var c in t) { run = v.IndexOf(c) >= 0 ? 0 : run + 1; if (run > max) max = run; }
        if (max >= 4) return true;
        // aynı iki harfli kalıbın tekrarı: "asasas", "dfdfdf"
        if (t.Length >= 6 && t.Substring(0, 2) == t.Substring(2, 2) && t.Substring(2, 2) == t.Substring(4, 2)) return true;
        return false;
    }

    static string Fuzzy(string t)
    {
        if (t.Length < 5 || Array.IndexOf(Vocab, t) >= 0) return t;
        foreach (var w in Vocab)
            if (Math.Abs(w.Length - t.Length) <= 1 && t[0] == w[0] && TurkishTextEngine.LevenshteinDistance(t, w) == 1) return w;
        return t;
    }

    // ------------------------------------------------------------------ kişilik sesi

    public enum Voice { Olagan, Sert, Kibar, Urkek, Alayci, Geveze, Suskun, Huzunlu }

    /// <summary>Kişinin konuşma sesi: önce hikâyedeki kişilik yazısı, sonra meslek, en son adın izi.</summary>
    public static Voice VoiceOf(string name, string role, string? personality)
    {
        string p = TurkishTextEngine.NormalizeToAscii(personality ?? "");
        if (p.Length > 0)
        {
            if (Has(p, "ofkeli", "sert", "kaba", "huysuz", "asabi", "kavgaci", "hircin", "gururlu ve sert", "dik")) return Voice.Sert;
            if (Has(p, "urkek", "korkak", "cekingen", "tedirgin", "evhamli", "kaygili")) return Voice.Urkek;
            if (Has(p, "alayci", "kurnaz", "sinsi", "ukala", "kibirli", "hesapci", "pisman olmayan", "soguk")) return Voice.Alayci;
            if (Has(p, "geveze", "konuskan", "neseli", "sakaci", "dedikodu", "canli")) return Voice.Geveze;
            if (Has(p, "az konusan", "suskun", "icine kapanik", "sessiz", "ketum")) return Voice.Suskun;
            if (Has(p, "huzunlu", "yorgun", "kederli", "yasli", "yas tutan", "kirgin")) return Voice.Huzunlu;
            if (Has(p, "kibar", "magrur", "olculu", "yumusak", "nazik", "terbiyeli", "duzenli", "merhametli")) return Voice.Kibar;
        }
        string r = TurkishTextEngine.NormalizeToAscii(role ?? "");
        if (Has(r, "kasap", "demirci", "odun", "hizar", "avci", "jandarma", "bekci", "komiser", "onbasi", "seyis", "hamal", "kayikci", "tabak")) return Voice.Sert;
        if (Has(r, "eczaci", "hekim", "ogretmen", "imam", "sahaf", "telgraf", "katip", "muhtar", "hanim", "doktor")) return Voice.Kibar;
        if (Has(r, "cocuk", "cirak", "cobanin", "kucuk", "yetim")) return Voice.Urkek;
        if (Has(r, "kahve", "hanci", "berber", "bakkal", "manav", "firin", "bohca", "satici", "seyyar")) return Voice.Geveze;
        if (Has(r, "tefeci", "kumar", "hurda", "tutun", "simsar", "tuccar", "sarraf")) return Voice.Alayci;
        if (Has(r, "mezar", "fener", "dul", "yas")) return Voice.Huzunlu;
        int h = 0; foreach (var c in name ?? "") h = h * 31 + c;
        return new[] { Voice.Olagan, Voice.Olagan, Voice.Kibar, Voice.Sert, Voice.Geveze, Voice.Olagan }[Math.Abs(h) % 6];
    }

    static string Flavor(string line, Voice v, int turn, bool guilty, int stress, Kind k)
    {
        if (string.IsNullOrEmpty(line) || line.StartsWith("*")) return line;
        if ((turn + line.Length) % 3 == 0) return line; // her cümleye tik eklemesin
        bool warm = k == Kind.Thanks || k == Kind.Empathy || k == Kind.Joke || k == Kind.HowAreYou || k == Kind.Greeting || k == Kind.Goodbye || k == Kind.Ack
                    || k == Kind.Family || k == Kind.Origin || k == Kind.Job || k == Kind.Hobby || k == Kind.Age || k == Kind.Weather;
        string pre = warm ? v switch
        {
            Voice.Sert => "*Kısaca başını sallar* ",
            Voice.Kibar => "*Nazikçe gülümser* ",
            Voice.Urkek => "*Çekinerek* ",
            Voice.Alayci => "*Bir kaşını kaldırır* ",
            Voice.Geveze => "Ah amirim, ",
            Voice.Suskun => "*Bir süre sonra* ",
            Voice.Huzunlu => "*Yorgun bir sesle* ",
            _ => "",
        } : v switch
        {
            Voice.Sert => "*Kaşlarını çatar* ",
            Voice.Kibar => "*Ellerini dizlerine koyar* ",
            Voice.Urkek => "*Sesi titrer* ",
            Voice.Alayci => "*Yarım ağızla güler* ",
            Voice.Geveze => "Ah amirim, ah... ",
            Voice.Suskun => "*Uzun bir sessizlik* ",
            Voice.Huzunlu => "*Derin bir iç çeker* ",
            _ => "",
        };
        if (guilty && stress >= 55) pre = "*Dudakları kurur, yutkunur* ";
        return pre + line;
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
            ("tabak", "deri tabaklama"), ("ambar", "ambarın hesabı"), ("seyis", "atlar"), ("posta", "posta torbaları"), ("mezar", "mezarlık"), ("fener", "fenerin camı"),
            ("berber", "ustura ve fırça"), ("saat", "saat çarkları"), ("kuyumcu", "terazi ve ayar taşı"), ("sarraf", "terazi ve ayar taşı"), ("tefeci", "senet defteri"),
        };
        foreach (var (k, w) in map) if (r.Contains(k)) return w;
        return "işim gücüm";
    }

    static string Cap(string w) => string.IsNullOrEmpty(w) ? w : char.ToUpper(w[0]) + w.Substring(1);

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

    static string TownPlace(string town) => town switch
    {
        "golge_sehir" => "Gölgeşehir", "sisoren" => "Sisören", "yikikkoy" => "bu köy", "karaorman" => "bu kafile", _ => "bu kasaba",
    };

    static int Hash(string s) { int h = 0; foreach (var c in s ?? "") h = h * 31 + c; return Math.Abs(h); }

    static string Pick(string[] lines, string seed, int turn, string? last)
    {
        int start = Math.Abs(Hash(seed) + turn * 7) % lines.Length;
        for (int i = 0; i < lines.Length; i++)
        {
            var l = lines[(start + i) % lines.Length];
            if (last == null || !last.Contains(l.Length > 40 ? l.Substring(l.Length - 40) : l)) return l;
        }
        return lines[start];
    }

    static bool IsHostile(Kind k) => k == Kind.Insult || k == Kind.Threat || k == Kind.Provoke || k == Kind.Needle;

    /// <summary>Sohbet niyetinin cevabı. Emotion ve baskı artışı ile döner. AskSuspicion ve None için null.
    /// secret: masumun cinayetle ilgisiz sırrı (sıkışınca açar); personality: hikâyedeki kişilik yazısı; age: yaş (0 = bilinmiyor).</summary>
    public static (string Text, string Emotion, int Stress)? Answer(Kind k, string name, string role, bool guilty, int stress, string town, IList<DialogLog>? history,
        string? secret = null, string? personality = null, int age = 0)
    {
        if (k == Kind.None || k == Kind.AskSuspicion) return null;
        string w = Work(role);
        string W = Cap(w);
        string? last = history?.FirstOrDefault()?.NPCResponse;
        int turn = history?.Count ?? 0;
        bool shaky = guilty && stress >= 35;
        bool cracking = guilty && stress >= 60;
        var voice = VoiceOf(name, role, personality);
        string place = TownPlace(town);
        int h = Hash(name);
        string[] lines;
        string emo = "Sakin"; int st = 0;

        // Aynı sertlik üst üste: kişi kapanır
        if (IsHostile(k) && history != null)
        {
            int hostile = history.Take(4).Count(d => IsHostile(Detect(TurkishTextEngine.NormalizeToAscii(d.PlayerQuestion ?? ""))));
            if (hostile >= 2)
            {
                lines = guilty
                    ? new[] { "*Sandalyesini geri iter* Yeter! Bir daha böyle konuşursanız tek kelime etmem. Avukatım yok ama gururum var amirim!",
                              "*Kollarını kavuşturur, gözünü yere diker* ...Sorunuzu düzgün sorana kadar susacağım.",
                              "*Titreyen sesle* Beni bağırarak köşeye sıkıştıramazsınız! Elinizde ne varsa onu konuşun." }
                    : new[] { "*Ayağa kalkar* Bu konuşma burada biter amirim. Adam gibi soru sorarsanız yine konuşuruz.",
                              "Üçüncü kez aşağılanmaya niyetim yok. Katili arıyorsanız beni değil delilleri hırpalayın.",
                              "*Soğuk bir sesle* Size yardım etmeye çalıştım. Ama bu tavırla kimseden bir şey öğrenemezsiniz." };
                return (Pick(lines, name + "kapan", turn, last), guilty ? "Panik" : "Soğuk", guilty ? 8 : 2);
            }
        }

        switch (k)
        {
            case Kind.Greeting:
                lines = guilty
                    ? new[] { "*Kapıya bir göz atar* Hoş geldiniz amirim... Yine mi siz? Buyurun.", $"Merhaba amirim. {W} başındaydım, ne soracaksanız çabuk sorun." }
                    : new[] { $"Hoş geldiniz amirim. {W} başındaydım, buyurun dinliyorum.", "Aleykümselam amirim, gelin oturun şöyle. Ne sormak istersiniz?", "Merhaba Dedektif Bey. Bu karanlık işte size nasıl yardım edebilirim?" };
                break;
            case Kind.HowAreYou:
                lines = shaky
                    ? new[] { "*Bir an duraksar* İyiyim... iyiyim amirim. Neden sordunuz ki?", $"Uykusuzum biraz, o kadar. {W} yorar insanı. *Gözlerini kaçırır*" }
                    : guilty
                        ? new[] { "Ne olsun amirim, ayaktayız. Bir ölü varken keyif mi kalır?", $"İyiyim, sağ olun. {W} derken gün geçiyor işte. Siz ne soracaktınız?" }
                        : new[] { $"Nasıl olalım amirim, {w} derken gün bitiyor. Bu cinayetten sonra kimsenin uykusu düzgün değil.",
                                  "Şükür ayaktayız. Ama bir ölü varken 'iyiyim' demek dilime ağır geliyor.",
                                  "İyiyim amirim, sorduğunuz için sağ olun. Siz nasılsınız? Bu soruşturma sizi de yormuştur." };
                emo = shaky ? "Tedirgin" : "Sakin"; st = shaky ? 3 : 0;
                break;
            case Kind.Thanks:
                lines = guilty
                    ? new[] { "*Rahatlamış gibi gülümser* Estağfurullah amirim... Ben bildiğim her şeyi anlattım zaten.", "Ne demek, ne demek. *Biraz fazla hızlı konuşur* Başka bir şey lazım olursa buradayım amirim.", "*Omuzları gevşer* Sağ olun. Umarım asıl suçluyu çabuk bulursunuz." }
                    : new[] { "Ne demek amirim, vazifemiz. Katil bulunsun da herkes rahat bir nefes alsın.", "Estağfurullah. Elimden geleni yaptım, gerisi sizin ferasetinize kalmış.", "Sağ olun amirim. Ama asıl teşekkürü katili yakaladığınızda ben size edeceğim.", "*Hafifçe gülümser* İyi ki geldiniz amirim. Biriyle dertleşmek bile iyi geliyor insana." };
                emo = guilty ? "Rahatlamış" : "Memnun";
                break;
            case Kind.Apology:
                lines = guilty
                    ? new[] { "*Kaşlarını kaldırır* Özür mü? Yok amirim, gönül koymadım... Koymadım.", "Önemli değil. Siz işinizi yapıyorsunuz, ben de... ben de işimi." }
                    : new[] { "Önemli değil amirim, işiniz zor, anlıyorum.", "Estağfurullah, kırılmadım. Bu kadar ölüm kalım işinde sert konuşmak olur.", "*Başını sallar* Kabul. Ben de biraz sert çıktım, kusura bakmayın." };
                break;
            case Kind.Goodbye:
                lines = guilty
                    ? new[] { "Güle güle amirim. *Arkanızdan uzun uzun bakar*", "Allah'a emanet. *Kapı kapanınca derin bir nefes verir*", "*Çok çabuk ayağa kalkar* Tabii, tabii. Yolunuz açık olsun." }
                    : new[] { "Allah'a emanet amirim. Bir şey hatırlarsam haber veririm.", "Güle güle Dedektif Bey. Kendinize dikkat edin, gece sokaklar tekin değil.", "Yolunuz açık olsun. Katil sizi görmeden siz onu görün amirim." };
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
                    : voice == Voice.Urkek
                        ? new[] { "*Gözleri dolar* Neden böyle konuşuyorsunuz amirim? Ben size ne yaptım?", "*Sesi kısılır* Lütfen... ben zaten korkuyorum, bir de siz bağırmayın." }
                        : new[] { "Bana hakaret etmeye hakkınız yok amirim! Ben kimseye kötülük yapmadım.", "*Sertçe bakar* Kibar olun Dedektif Bey. Size yardım etmeye çalışıyorum.", "Rütbeniz size terbiyeyi unutturmasın amirim." };
                emo = voice == Voice.Urkek && !guilty ? "Korkmuş" : "Öfkeli"; st = 5;
                break;
            case Kind.Needle:
                lines = cracking
                    ? new[] { "*Eli istemsizce yüzüne gider* Kızarmak mı? Sıcaktan... sıcaktan amirim. Ne ima ediyorsunuz?",
                              "*Sesi bir anda yükselir* Rol mü? Ben mi rol yapıyorum? Siz... siz beni zaten karar vermişsiniz!",
                              "*Bardağı tutan eli titrer, bardağı masaya bırakır* Bu sözlerle beni korkutamazsınız. ...Korkutamazsınız." }
                    : guilty
                        ? new[] { "*Gülümsemeye çalışır* Alay ediyorsunuz amirim. Ama ben bir şey saklamıyorum, ne kadar bakarsanız bakın.",
                                  "Tesadüf mü? Bu kasabada herkesin bir tesadüfü var amirim. Benimkini neden bu kadar büyütüyorsunuz?",
                                  "*Bir an yüzü gerilir, sonra toparlanır* Sakinim çünkü vicdanım rahat. Başka nasıl olayım?" }
                        : voice == Voice.Alayci
                            ? new[] { "*Kaşını kaldırır* Ne kadar ince bir dil amirim. Keşke o inceliği katili bulmaya harcasanız.", "Hikâye mi? Benim hikâyem sıkıcıdır amirim, katilinki ilginç olmalı. Onu arayın." }
                            : new[] { "*Kaşlarını çatar* İğnelemeye gerek yok amirim. Sorunuz neyse açık açık sorun.",
                                      "Masum görünmek için rol yapmıyorum, masum olduğum için böyleyim. Laf sokmak size yakışmıyor.",
                                      "*İç çeker* Siz böyle konuştukça insanlar ağzını kapatır amirim. Ben yine de anlatırım, ama inceltmeyin lafı." };
                emo = cracking ? "Panik" : guilty ? "Gergin" : "Kırgın"; st = cracking ? 9 : guilty ? 6 : 2;
                break;
            case Kind.Provoke:
                lines = guilty
                    ? new[] { $"*Yerinden fırlar* {Cap(place)} hakkımda ne derse desin! Dedikoduyla adam asılmaz amirim!",
                              "*Dişlerini sıkar* Haddimi bilirim. Asıl siz bilin; elinizde lafı olan, delili olmayan bir dedektifsiniz.",
                              "Beni kızdırıp ağzımdan laf mı alacaksınız? *Derin nefes alır* Olmaz amirim, o oyunu bilirim." }
                    : voice == Voice.Sert
                        ? new[] { "*Masaya yumruğunu indirir* Benim gibiler bu kasabanın sırtını taşır amirim! Kimseye eyvallahım yok.", "Ağzınızdan çıkanı kulağınız duysun Dedektif Bey. Ben yıllardır alnımın teriyle yaşarım." }
                        : voice == Voice.Urkek
                            ? new[] { "*Başını öne eğer* Biliyorum... hakkımda konuşuyorlar. Ama ben kimseye zarar vermedim, yemin ederim.", "*Elleriyle önlüğünü buruşturur* İnsanlar ne derse desin amirim, ben o gece kimseye bir şey yapmadım." }
                            : new[] { $"{Cap(place)} dedikodusuz yaşamaz amirim. Hakkımda ne duyduysanız gidin söyleyenle de konuşun.",
                                      "*Soğukça* Beni kışkırtarak bir şey öğrenemezsiniz. Ama dürüstçe sorarsanız anlatırım.",
                                      "Laf sokmak kolay amirim. Ben yine de size yardım edeceğim, çünkü ölen benim de komşumdu." };
                emo = guilty ? "Öfkeli" : voice == Voice.Urkek ? "Hüzünlü" : "Kırgın"; st = guilty ? 7 : 3;
                break;
            case Kind.Bluff:
                if (guilty)
                {
                    lines = cracking
                        ? new[] { "*Rengi atar* Kim? Kim gördü? ...O karanlıkta kim ne görebilir ki? *Sözünü yutar*",
                                  "*Sandalyeye çöker* Kim söylediyse... yanlış anlamış. Ben sadece... sadece oradan geçiyordum.",
                                  "*Ellerini saklar* Parmak izi mi? Ben o eşyaya... o gün değil, daha önce dokunmuş olabilirim!" }
                        : new[] { "*Bir an donakalır, sonra güler* Gördülerse gelsin yüzüme söylesin amirim. Böyle blöfler beni korkutmaz.",
                                  "*Gözlerini kısar* Madem tanığınız var, neden hâlâ benimle konuşuyorsunuz? Getirin, yüzleşelim.",
                                  "Herkesi ayrı ayrı korkutup birbirine düşürmek... Eski bir oyun amirim. Bende işlemez." };
                    emo = cracking ? "Panik" : "Savunmacı"; st = cracking ? 14 : 8;
                }
                else
                {
                    bool spill = !string.IsNullOrWhiteSpace(secret) && stress >= 30;
                    lines = spill
                        ? new[] { $"*Bir süre susar, sonra omuzları çöker* Peki amirim, bir şey saklıyordum ama cinayetle ilgisi yok. Hakkımda fısıldananları duymuşsunuzdur: {secret} Bu doğru. Ama ben kimseyi öldürmedim.",
                                  $"*Gözlerini kapar* Madem her şeyi biliyorsunuz, utandığım şeyi de söyleyeyim: {secret} Ama cinayet... hayır amirim, o ben değilim." }
                        : new[] { "Kim gördüyse yanılmış amirim. O gece neredeysem orada olduğumu söyledim, değişmez.",
                                  "*Şaşkınca bakar* Beni mi? Getirin o tanığı, yüz yüze konuşalım. Benim saklayacak bir şeyim yok.",
                                  "Parmak izim mi? Bu kasabada herkes herkesin eşyasına dokunur amirim. İzle katil olunmaz, delili tamamlayın." };
                    emo = spill ? "Hüzünlü" : "Şaşkın"; st = spill ? 6 : 3;
                }
                break;
            case Kind.Threat:
                lines = guilty
                    ? cracking
                        ? new[] { "*Nefesi kesilir* İp mi? Hayır... hayır, ben... *Bir an susar* Ne istiyorsanız onu sorun amirim, ama tehdit etmeyin!",
                                  "*Titreyerek* Zindanı bana göstermeyin amirim. Ben... ben sadece korktum o gece, o kadar!" }
                        : new[] { "*Soğukça gülümser* Tehdit delil değildir amirim. Beni asmak için önce kanıt lazım.",
                                  "Hapse atın o zaman! Ama yanlış adamı astığınızda katil kasabada gezmeye devam eder.",
                                  "*Çenesini sıkar* Bu korkutmalarla itiraf toplanmaz Dedektif Bey. Ben bir şey yapmadım." }
                    : voice == Voice.Urkek
                        ? new[] { "*Ağlamaklı* Lütfen amirim, benim çocuklarım... ailem... Ben bir şey yapmadım, yemin ederim!", "*Duvara yaslanır* Beni asmayın... Ne isterseniz anlatırım ama ben masumum!" }
                        : new[] { "Masumu ipe götüren dedektifin ahı kasabadan çıkmaz amirim. Tehdidinizi saklayın, sorunuzu sorun.",
                                  "*Dik durur* Zindanı da gördüm, darağacını da. Korkmam. Çünkü bir suçum yok.",
                                  "Beni tehdit ettikçe gerçek katil gülüyordur amirim. Vaktinizi doğru adama harcayın." };
                emo = cracking ? "Panik" : guilty ? "Savunmacı" : voice == Voice.Urkek ? "Korkmuş" : "Öfkeli"; st = cracking ? 12 : guilty ? 8 : 4;
                break;
            case Kind.Bribe:
                lines = guilty
                    ? new[] { "*Gözleri bir an parlar, sonra kendini toplar* Ne demek istiyorsunuz amirim? ...Ben ne bileyim, öyle bir şey konuşmayalım.",
                              "*Sesini alçaltır* Aramızda mı kalsın? Peki... ama ne karşılığında? *Bir anda vazgeçer* Yok, yok. Unutun bunu.",
                              "Beni sınıyorsunuz. Biliyorum bu numarayı amirim. Param da yok, verecek bir şeyim de." }
                    : new[] { "*Yüzünü buruşturur* Rüşvet mi? Ben ekmeğimi alnımın teriyle kazanırım amirim, bu teklifi duymamış sayıyorum.",
                              "Bildiğimi parayla değil, adalet için söylerim. Kesenizi kapatın Dedektif Bey.",
                              "*Şaşkınca güler* Bir dedektif rüşvet mi teklif ediyor? Bu kasabanın hâli gerçekten kötü." };
                emo = guilty ? "Tedirgin" : "Şaşkın"; st = guilty ? 6 : 0;
                break;
            case Kind.Empathy:
                lines = guilty
                    ? stress >= 40
                        ? new[] { "*Gözleri dolar ama başını çevirir* Bana böyle iyi davranmayın amirim... Hak etmiyorum. *Hemen toparlanır* Yani... kimse hak etmiyor bu kederi.",
                                  "*Sesi kırılır* Anlıyor musunuz gerçekten? Bazen insan... bazen insanın elinden bir şey kaçar. *Susar*" }
                        : new[] { "Sağ olun amirim. *Rahatlamış görünür* Siz anlayışlı birisiniz, öbürlerine benzemiyorsunuz.", "Korkmuyorum, korkacak bir şeyim yok. Ama yine de sağ olun." }
                    : voice == Voice.Urkek
                        ? new[] { "*Burnunu çeker* Gerçekten mi amirim? Kimse bana böyle demedi... Bir şey hatırlarsam ilk size koşarım.", "*Biraz rahatlar* O geceden beri uyuyamıyorum. Siz buradayken biraz olsun içim rahat." }
                        : new[] { "Sağ olun amirim. Bu kasabada yüreği olan birini görmek iyi geldi.", "*Başını sallar* Anlayışınız için sağ olun. Katil bulunana kadar kimse rahat değil.",
                                  "Bu sözleriniz için size bir şey söyleyeyim amirim: insanlara böyle yaklaşın, size daha çok açılırlar." };
                emo = guilty && stress >= 40 ? "Hüzünlü" : guilty ? "Rahatlamış" : "Memnun"; st = guilty && stress >= 40 ? 5 : -4;
                break;
            case Kind.Family:
            {
                string[] inno =
                {
                    "Eşim rahmetli oldu amirim, iki çocuğumu tek başıma büyüttüm. Şimdi tek derdim onların ekmeği.",
                    "Evliyim, eşim evde bekler. Bu cinayetten sonra geceleri kapıyı iki kere kilitliyoruz.",
                    "Kimsem yok amirim. Annem babam çoktan öldü, kardeşim gurbette. Ben ve " + w + ", o kadar.",
                    "Üç çocuğum var, en büyüğü yanımda çıraklık yapıyor. Onlara bu cinayeti nasıl anlatacağımı bilmiyorum.",
                };
                string fam = inno[h % inno.Length];
                lines = guilty
                    ? new[] { $"*Bir an durur* Ailem mi? Onları bu işe karıştırmayın amirim. {fam}", $"{fam} *Sesi sertleşir* Neden soruyorsunuz? Ailemin o geceyle ne ilgisi var?" }
                    : new[] { fam, $"{fam} Neyse, siz bunları sormaya gelmediniz herhalde." };
                emo = guilty ? "Gergin" : "Hüzünlü"; st = guilty ? 2 : 0;
                break;
            }
            case Kind.Origin:
            {
                string[] o =
                {
                    $"Doğma büyüme {place} amirim. Babam da burada {w} ile uğraşırdı.",
                    $"Yirmi yıl önce geldim {(place.StartsWith("bu ") ? "buraya" : TurkishTextEngine.Dative(place))}. Önce yabancıydım, şimdi herkesin derdini bilirim.",
                    "Aslen Trabzonluyum ama gençken düştüm bu yollara. Bir daha da dönmedim.",
                    "Selanik'ten göçtük amirim, ben daha küçükken. Buraya tutunmak kolay olmadı.",
                };
                string line = o[h % o.Length];
                lines = guilty ? new[] { line + " *Biraz fazla ayrıntı verir, sonra susar*", "Neden soruyorsunuz? " + line } : new[] { line, line + " Buraların insanını iyi tanırım." };
                break;
            }
            case Kind.Job:
                lines = guilty
                    ? new[] { $"{W} başında geçer günüm amirim. Görüyorsunuz işte. *Ellerine bakar*", $"Ne yapacağım, {w}. Kimseye muhtaç olmadan yaşarım. Neden sordunuz?" }
                    : new[] { $"{W} amirim. Sabah ezanından akşama kadar. Zor iş ama alın teri helaldir.", $"Yıllardır {w} ile uğraşırım. Bu işte insan herkesi görür, herkesi duyar.",
                              $"{W}. Kazancı az, derdi çok. Ama kimsenin kapısına el açmadım." };
                break;
            case Kind.Hobby:
                lines = voice switch
                {
                    Voice.Kibar => new[] { "Akşamları bir iki sayfa kitap okurum amirim, gaz lambasının ışığında. Gözlerim eskisi gibi değil ama." },
                    Voice.Geveze => new[] { "Kahvehanede tavla oynarım amirim, kimse beni yenemez! Ama bu cinayetten beri kimsenin oyun oynayacak keyfi yok." },
                    Voice.Sert => new[] { "Boş vaktim olmaz amirim. İş biter, ekmeğimi yer yatarım." },
                    Voice.Huzunlu => new[] { "Eskiden türkü söylerdim. Şimdi akşamları pencereden bakıp ölüleri düşünüyorum." },
                    _ => new[] { "Bir demli çay, bir parça tütün, biraz sessizlik. Başka bir şey istemem amirim.", "Akşamüstü yürürüm biraz. Ama artık o yollarda yürümeye korkuyorum." },
                };
                if (guilty && stress >= 40) lines = lines.Select(l => l + " *Ama gözleri hep kapıda*").ToArray();
                break;
            case Kind.Age:
                lines = age > 0
                    ? new[] { $"{age} yaşındayım amirim. {(age >= 55 ? "Bu yaşta çok ölü gördüm ama böylesini görmedim." : age <= 25 ? "Gencim ama kör değilim." : "Ne genç ne yaşlı, tam dertlerin ortasında.")}" }
                    : new[] { "Yaşımı sormayın amirim, saçlarımdaki aklar söylüyor zaten.", "Kırkı geçtim, ötesini saymıyorum." };
                break;
            case Kind.Joke:
                lines = guilty
                    ? new[] { "*Zoraki bir kahkaha atar, sonra birden susar* Evet... komik. Çok komik amirim.", "Gülecek hâlim yok amirim. *Gözleri bir an kapıya kayar*" }
                    : new[] { "*Hafifçe gülümser* Bu kasvetin ortasında gülümsetmek de bir marifet amirim.", "Gülmek iyi gelir ama ölünün başında gülünmez amirim. Yine de sağ olun.", "*Kıs kıs güler* Siz de az değilmişsiniz Dedektif Bey." };
                emo = guilty ? "Gergin" : "Memnun";
                break;
            case Kind.Ack:
                lines = guilty
                    ? new[] { "*Sessizliği bozmak için* Başka... başka bir şey var mı amirim?", "Evet. Öyle işte. *Sandalyesinde kıpırdanır*" }
                    : new[] { "Başka ne öğrenmek istersiniz amirim?", "*Başını sallar* Ne sorarsanız sorun, bildiğimi söylerim.", "Ben buradayım amirim. Aklınıza takılan her şeyi sorabilirsiniz." };
                break;
            case Kind.Gibberish:
                lines = new[] { "*Anlamamış gibi bakar* Ne dediniz amirim? Bir daha söyler misiniz?", "*Kaşlarını kaldırır* Dilim dolaştı mı, kulağım mı duymadı? Anlamadım amirim.", "Hı? Lafı yuttunuz Dedektif Bey. Açık açık sorun." };
                emo = "Şaşkın";
                break;
            case Kind.Meta:
                lines = new[] { "*Şaşkın şaşkın bakar* Makine mi? Ben mi? Amirim, ben etten kemikten bir insanım. Yorgunluktan mı böyle konuşuyorsunuz?",
                                "Ne diyorsunuz anlamıyorum. Bu kasabada bir ölü var ve siz bana masal mı soruyorsunuz?",
                                "*Elini yüzüne götürür* Gerçeğim tabii amirim. Hem de soğuktan donan cinsinden." };
                emo = "Şaşkın";
                break;
            case Kind.Flirt:
                lines = new[] { "*Kızarır* Amirim, böyle sözler size yakışmaz. Soruşturmanıza bakın.", "*Ciddileşir* Görevdesiniz Dedektif Bey. Bu laflar başka zamanın işi.", "*Gözlerini devirir* Katili bulun da sonra iltifat edersiniz." };
                emo = "Şaşkın";
                break;
            case Kind.Rush:
                lines = guilty
                    ? new[] { "Acele mi? Ben de bir an önce bitsin isterim amirim. Sorun, cevap vereyim.", "*Hızlı hızlı* Bildiğim her şeyi söyledim. Daha ne istiyorsunuz?" }
                    : new[] { "Kısa keseyim amirim: sorun, cevap vereyim.", "Tamam, uzatmıyorum. Neyi bilmek istiyorsanız tek tek sorun." };
                break;
            default: return null;
        }
        string text = Pick(lines, name + k, turn, last);
        if (k != Kind.Gibberish && k != Kind.Meta) text = Flavor(text, voice, turn, guilty, stress, k);
        return (text, emo, st);
    }

    /// <summary>Son konuşmalarda aynı (ya da neredeyse aynı) sorunun kaç kez sorulduğu.</summary>
    public static int RepeatCount(string question, IList<DialogLog>? history)
    {
        if (history == null || string.IsNullOrWhiteSpace(question)) return 0;
        string q = TurkishTextEngine.NormalizeToAscii(question).Trim();
        if (q.Length < 6) return 0;
        int n = 0;
        foreach (var d in history.Take(5))
        {
            string o = TurkishTextEngine.NormalizeToAscii(d.PlayerQuestion ?? "").Trim();
            if (o.Length < 6) continue;
            int dist = TurkishTextEngine.LevenshteinDistance(q, o);
            if (dist <= Math.Max(2, Math.Max(q.Length, o.Length) / 6)) n++;
        }
        return n;
    }

    /// <summary>Tekrar sorulan soruya cevabın başına eklenecek tepki: masum sabırsızlanır, katil aynı cümleyi ezberlemiş gibi tekrarlar.</summary>
    public static string? RepeatPrefix(int repeats, bool guilty, string name)
    {
        if (repeats <= 0) return null;
        string[] inno = repeats == 1
            ? new[] { "*İç çeker* Bunu az önce sordunuz amirim, yine söyleyeyim: ", "Aynı soru... Peki, bir daha anlatayım: " }
            : new[] { "*Sabrı taşar* Kaç kez soracaksınız amirim? Cevabım değişmeyecek: ", "Üçüncü kez aynı şeyi soruyorsunuz. Yazın bir kenara: " };
        string[] gui = repeats == 1
            ? new[] { "*Hiç duraksamadan, kelimesi kelimesine* ", "*Aynı cümleyi ezberlemiş gibi tekrarlar* " }
            : new[] { "*Sesi yükselir* Söyledim ya! ", "*Gözünü kaçırarak, yine aynı kelimelerle* " };
        var arr = guilty ? gui : inno;
        return arr[Hash(name + repeats) % arr.Length];
    }

    /// <summary>Etkileşim güveni: niyete göre güven değişimi (teşekkür, teselli artırır; hakaret, tehdit, laf sokma azaltır).</summary>
    public static int TrustDelta(Kind k) => k switch
    {
        Kind.Thanks => 2, Kind.Empathy => 3, Kind.Apology => 1, Kind.Joke => 1,
        Kind.Insult => -3, Kind.Threat => -3, Kind.Provoke => -2, Kind.Needle => -1, Kind.Bribe => -2, Kind.Flirt => -1,
        _ => 0,
    };

    /// <summary>"Sence katil kim?" sorusunda kimin işaret edileceği: masum yarı yarıya gerçek katili, katil hep başkasını gösterir.</summary>
    public static int SuspicionTarget(int self, int guiltyId, IList<int> others, int turn)
    {
        var pool = others.Where(o => o != self).ToList();
        if (pool.Count == 0) return guiltyId;
        if (self != guiltyId && pool.Contains(guiltyId) && (turn + self) % 2 == 0) return guiltyId;
        var candidates = self == guiltyId ? pool.Where(o => o != guiltyId).ToList() : pool;
        return candidates.Count == 0 ? pool[0] : candidates[Math.Abs(self * 7 + turn * 3) % candidates.Count];
    }
}
