using UnityEngine;

namespace Dedektif3D.World
{
    /// <summary>
    /// Yıkıkköy (401-421, rehber Hızır Reis) ve Karaorman (601-607) şüphelileri: web portreleri ayrıca çiziliyor;
    /// 3D'de hikâyedeki yaş, cinsiyet, meslek ve kişilik tarifinden giydirilir (docs/yikikkoy_gorsel_listesi.md ile aynı kişiler).
    /// 1887 taşrası: fes yok; erkeklerde kasket / bere / fötr, kadınlarda başörtüsü ve şal. Yıkıkköy taşkın yasında, renkler soluk ve koyu.
    /// </summary>
    public static partial class CharacterLooks
    {
        static void BuildStoryTowns()
        {
            // ---------------- YIKIKKÖY (Vaka #401) ----------------
            // Kadir: yorgun ihtiyar mezar bekçisi; çamurlu palto, bere, kır sakal, fener
            Add("npc_401", new CharLook { Age = 62, Body = "peasant", Top = H("#2e2a24"), Shirt = H("#6a6458"), Pants = H("#26221c"), Hair = "short", HairColor = Grey, Beard = "full",
                Coat = true, CoatColor = H("#3a342a"), Hat = Headwear.Kind.Beanie, HatColor = H("#1e1c1a"), Prop = "lantern", Height = 1.7f });
            // Lütfi Hoca: ak sakallı yaşlı imam; koyu cübbe, beyaz sarık, baston
            Add("npc_402", new CharLook { Age = 70, Body = "ranger", Top = H("#2a2a2e"), Shirt = H("#d8d4ca"), Pants = H("#24242a"), Hair = "short", HairColor = White, Beard = "full",
                Coat = true, CoatColor = H("#22242a"), Hat = Headwear.Kind.HeadWrap, HatColor = H("#dcd8cc"), Prop = "cane", Height = 1.68f });
            // Saadet Hanım: mağrur ağa dulu; siyah yas giysisi, koyu şal
            Add("npc_403", new CharLook { Female = true, Age = 58, Body = "ranger", Top = H("#141214"), Shirt = H("#1c1a1e"), Hair = "buns", HairColor = Salt, Skirt = true, SkirtColor = H("#121012"),
                Shawl = true, ShawlColor = H("#2a2228"), Hat = Headwear.Kind.Headscarf, HatColor = H("#18161a"), Height = 1.64f });
            // Nuriye Öğretmen: genç, düzenli; lacivert ceket, beyaz bluz, gözlük, kitap
            Add("npc_404", new CharLook { Female = true, Age = 34, Body = "ranger", Top = H("#1e2638"), Shirt = H("#e2ded4"), Hair = "buns", HairColor = H("#2a1c14"), Glasses = true,
                Skirt = true, SkirtColor = H("#1a1e2a"), Prop = "book", Height = 1.62f });
            // Fenerci Bahri: içine kapanık, içkiye düşkün; yağmurluk, kirli sakal, şişe
            Add("npc_405", new CharLook { Age = 49, Body = "ranger", Top = H("#3a3e3e"), Shirt = H("#3a3e3e"), Pants = H("#22262a"), Feet = "ranger", Hair = "short", HairColor = H("#2a2420"), Beard = "stubble",
                Coat = true, Trench = true, CoatColor = H("#3a3a2a"), Hat = Headwear.Kind.Beanie, HatColor = H("#262a2c"), Prop = "bottle", Height = 1.76f });
            // Ambarcı Hüsnü: iri yarı; sıvalı kollar, önlük, kasket, çuval
            Add("npc_406", new CharLook { Age = 45, Body = "peasant", Top = H("#4a3a2a"), Shirt = H("#8a7c66"), Sleeves = H("#8a7c66"), Pants = H("#2a261e"), Hair = "short", HairColor = H("#2a1e16"), Beard = "mustache",
                Apron = true, ApronColor = H("#5a4a34"), Hat = Headwear.Kind.FlatCap, HatColor = H("#2a2620"), Prop = "bag", Height = 1.86f });
            // Kayıkçı Gülizar: güçlü, dik başlı; katranlı önlük, başörtüsü, çekiç
            Add("npc_407", new CharLook { Female = true, Age = 39, Body = "peasant", Top = H("#3a2e26"), Shirt = H("#6a5a48"), Sleeves = H("#6a5a48"), Pants = H("#2a2420"), Feet = "ranger", Hair = "long", HairColor = H("#1a1410"),
                Apron = true, ApronColor = H("#2a2420"), Hat = Headwear.Kind.Headscarf, HatColor = H("#5a2a22"), Prop = "hammer", Height = 1.68f });
            // Balıkçı Şaban: sert yüzlü yaşlı balıkçı; muşamba palto, bere, ak sakal, pipo
            Add("npc_408", new CharLook { Age = 66, Body = "ranger", Top = H("#2a3030"), Shirt = H("#4a4e4a"), Pants = H("#22262a"), Feet = "ranger", Hair = "short", HairColor = White, Beard = "full",
                Coat = true, Trench = true, CoatColor = H("#3a3a26"), Hat = Headwear.Kind.Beanie, HatColor = H("#1c2224"), Prop = "pipe", Height = 1.72f });
            // Değirmenci Fadime: dobra; unlu önlük, sıvalı kollar, beyaz başörtüsü, un çuvalı
            Add("npc_409", new CharLook { Female = true, Age = 44, Body = "peasant", Top = H("#5a4e40"), Shirt = H("#b8ae9a"), Sleeves = H("#b8ae9a"), Hair = "buns", HairColor = H("#2a1e16"),
                Skirt = true, SkirtColor = H("#3a3028"), BibApron = true, ApronColor = H("#d6cfbe"), Hat = Headwear.Kind.Headscarf, HatColor = H("#d8d2c2"), Prop = "bag", Height = 1.66f });
            // Hancı Mahmut: kibar ama ürkek; yelek, temiz önlük, tepsi
            Add("npc_410", new CharLook { Age = 52, Body = "ranger", Top = H("#3a2e22"), Shirt = H("#d6d0c0"), Pants = H("#2a241e"), Hair = "parted", HairColor = Salt, Beard = "mustache",
                Apron = true, ApronColor = H("#c8c0ac"), Prop = "tray", Height = 1.72f });
            // Hamamcı Hayriye: sert sesli; kırmızı peştamal, sıvalı kollar, başörtüsü
            Add("npc_411", new CharLook { Female = true, Age = 47, Body = "peasant", Top = H("#5a3a3a"), Shirt = H("#c8bcae"), Sleeves = H("#c8bcae"), Hair = "buns", HairColor = H("#3a2418"),
                Skirt = true, SkirtColor = H("#3a2a2a"), Apron = true, ApronColor = H("#8a3a34"), Hat = Headwear.Kind.Headscarf, HatColor = H("#7a5a4a"), Height = 1.64f });
            // Onbaşı Ferhat: genç jandarma; lacivert üniforma, kep
            Add("npc_412", new CharLook { Age = 31, Body = "ranger", Legs = "ranger", Feet = "ranger", Top = H("#1e2434"), Shirt = H("#1e2434"), Pants = H("#1a1e2a"), Shoes = Black, Hair = "short", HairColor = H("#1a1410"),
                Beard = "mustache", Hat = Headwear.Kind.PoliceCap, HatColor = H("#161a26"), Height = 1.78f });
            // Kahveci Sabri: laf ebesi; beyaz gömlek, yelek, önlük, tepsi
            Add("npc_413", new CharLook { Age = 58, Body = "peasant", Top = H("#2e2620"), Shirt = H("#d8d2c4"), Sleeves = H("#d8d2c4"), Pants = H("#26221e"), Hair = "short", HairColor = Grey, Beard = "mustache",
                Apron = true, ApronColor = H("#bfb6a2"), Hat = Headwear.Kind.FlatCap, HatColor = H("#2a2420"), Prop = "tray", Height = 1.7f });
            // Posta memuru Nadide: meraklı, zeki; memur ceketi, beyaz yaka, kâğıt
            Add("npc_414", new CharLook { Female = true, Age = 41, Body = "ranger", Top = H("#2a2a32"), Shirt = H("#d8d4ca"), Hair = "buns", HairColor = H("#2a1a12"), Skirt = true, SkirtColor = H("#22222a"),
                Tie = true, TieColor = H("#3a1e1e"), Prop = "paper", Height = 1.63f });
            // Seyis Bilal: çekingen genç; eski ceket, çizme, değnek
            Add("npc_415", new CharLook { Age = 23, Body = "ranger", Feet = "ranger", Top = H("#4a3a26"), Shirt = H("#6a5a40"), Pants = H("#2e2a22"), Hair = "short", HairColor = H("#2a1c12"),
                Hat = Headwear.Kind.FlatCap, HatColor = H("#3a3024"), Prop = "crook", Height = 1.74f });
            // Aktar Şükrüye: bilge şifacı nine; yeşil şal, beyaz başörtüsü, şişe
            Add("npc_416", new CharLook { Female = true, Age = 67, Body = "ranger", Top = H("#2a3226"), Shirt = H("#4a4a3a"), Hair = "buns", HairColor = White, Skirt = true, SkirtColor = H("#2a2620"),
                Shawl = true, ShawlColor = H("#3a4430"), Hat = Headwear.Kind.Headscarf, HatColor = H("#d0cabc"), Prop = "bottle", Height = 1.56f });
            // Demirci Halim: iri yapılı; deri önlük, is lekeli, çekiç
            Add("npc_417", new CharLook { Age = 40, Body = "peasant", Top = H("#2a2624"), Shirt = H("#3a3634"), Sleeves = H("#2a2624"), Pants = H("#201e1c"), Hair = "short", HairColor = H("#161210"), Beard = "full",
                BibApron = true, ApronColor = H("#3a2618"), Prop = "hammer", Height = 1.88f });
            // Fırıncı Kevser: çalışkan, sert; unlu önlük, başörtüsü, tepsi
            Add("npc_418", new CharLook { Female = true, Age = 38, Body = "peasant", Top = H("#4a3a30"), Shirt = H("#c8bca8"), Sleeves = H("#c8bca8"), Hair = "buns", HairColor = H("#2a1a10"),
                Skirt = true, SkirtColor = H("#3a2e26"), BibApron = true, ApronColor = H("#e0d8c6"), Hat = Headwear.Kind.Headscarf, HatColor = H("#6a4a3a"), Prop = "tray", Height = 1.65f });
            // Dokumacı Hacer: sessiz, gözü uzakta; kırmızı yünlü şal, koyu entari
            Add("npc_419", new CharLook { Female = true, Age = 50, Body = "ranger", Top = H("#3a2228"), Shirt = H("#5a3a3a"), Hair = "long", HairColor = Salt, Skirt = true, SkirtColor = H("#2a1e22"),
                Shawl = true, ShawlColor = H("#7a1e1e"), Hat = Headwear.Kind.Headscarf, HatColor = H("#3a2a2a"), Height = 1.6f });
            // Tabak Cafer: kaba, eli sert; lekeli deri önlük, kasket, bıçak
            Add("npc_420", new CharLook { Age = 55, Body = "peasant", Top = H("#3a3024"), Shirt = H("#6a5a44"), Sleeves = H("#6a5a44"), Pants = H("#2a241c"), Hair = "short", HairColor = Salt, Beard = "stubble",
                BibApron = true, ApronColor = H("#4a2e1a"), Hat = Headwear.Kind.FlatCap, HatColor = H("#2a241e"), Prop = "cleaver", Height = 1.74f });
            // Muhtar İsmet Bey: resmî, kâğıtçı; koyu redingot, kravat, fötr, evrak
            Add("npc_421", new CharLook { Age = 57, Body = "ranger", Legs = "ranger", Top = H("#22222a"), Shirt = H("#dedad2"), Pants = H("#22222a"), Shoes = Black, Hair = "parted", HairColor = Grey, Beard = "mustache",
                Coat = true, CoatColor = H("#1c1c22"), Tie = true, TieColor = H("#141418"), Hat = Headwear.Kind.Fedora, HatColor = H("#1a1a1e"), Prop = "paper", Height = 1.74f });
            // Rehber Kayıkçı Hızır Reis: babacan yaşlı kayıkçı; ak sakal, yağmurluk, bere, kızıl atkı, fener
            Add("kayikci_hizir_helper", new CharLook { Age = 65, Body = "ranger", Feet = "ranger", Top = H("#2e3230"), Shirt = H("#5a564c"), Pants = H("#24262a"), Hair = "short", HairColor = White, Beard = "full",
                Coat = true, Trench = true, CoatColor = H("#3a3626"), Scarf = true, ScarfColor = H("#5a2a22"), Hat = Headwear.Kind.Beanie, HatColor = H("#22262a"), Prop = "lantern", Height = 1.75f });

            // ---------------- KARAORMAN (Vaka #501) ----------------
            // Rüstem Usta: iri yarı kafile reisi; kalın palto, atkı, çizme, kasket
            Add("npc_601", new CharLook { Age = 58, Body = "ranger", Feet = "ranger", Top = H("#3a2e22"), Shirt = H("#5a4a38"), Pants = H("#2a2420"), Hair = "short", HairColor = Salt, Beard = "full",
                Coat = true, CoatColor = H("#3a2c20"), Scarf = true, ScarfColor = H("#4a3a2a"), Hat = Headwear.Kind.FlatCap, HatColor = H("#2a221a"), Height = 1.88f });
            // Kömürcü Hatice: sivri dilli; isli önlük, sıvalı kollar, koyu başörtüsü
            Add("npc_602", new CharLook { Female = true, Age = 44, Body = "peasant", Top = H("#26221e"), Shirt = H("#4a443c"), Sleeves = H("#4a443c"), Hair = "long", HairColor = H("#161210"),
                Skirt = true, SkirtColor = H("#1e1c1a"), Apron = true, ApronColor = H("#1a1816"), Hat = Headwear.Kind.Headscarf, HatColor = H("#22201e"), Prop = "bag", Height = 1.66f });
            // Avcı Yusuf: dikkatli, sabırlı; avcı ceketi, bere, balta
            Add("npc_603", new CharLook { Age = 36, Body = "ranger", Feet = "ranger", Top = H("#3a3424"), Shirt = H("#4a4430"), Pants = H("#2a281e"), Hair = "short", HairColor = H("#2a1c12"), Beard = "stubble",
                Coat = true, CoatColor = H("#4a3a26"), Hat = Headwear.Kind.Beanie, HatColor = H("#2e2a1e"), Prop = "axe", Height = 1.8f });
            // Şifacı Gülbahar Nine: bilge; mor yünlü şal, ak saç, baston
            Add("npc_604", new CharLook { Female = true, Age = 71, Body = "ranger", Top = H("#2e2634"), Shirt = H("#3e3644"), Hair = "buns", HairColor = White, Skirt = true, SkirtColor = H("#221e26"),
                Shawl = true, ShawlColor = H("#4a3a5a"), Hat = Headwear.Kind.Headscarf, HatColor = H("#c8c2b8"), Prop = "cane", Height = 1.54f });
            // Hızarcı Ohannes Usta: titiz makineci; talaşlı önlük, gözlük, kasket
            Add("npc_605", new CharLook { Age = 50, Body = "ranger", Top = H("#2e2a26"), Shirt = H("#bfb6a4"), Pants = H("#26241e"), Hair = "parted", HairColor = Salt, Beard = "mustache", Glasses = true,
                Apron = true, ApronColor = H("#6a5a44"), Hat = Headwear.Kind.FlatCap, HatColor = H("#2a2620"), Prop = "hammer", Height = 1.72f });
            // Arabacı Selim: genç, hızlı konuşan; kısa ceket, kızıl atkı, kasket, değnek
            Add("npc_606", new CharLook { Age = 24, Body = "ranger", Feet = "ranger", Top = H("#3a2a22"), Shirt = H("#6a5444"), Pants = H("#2a2420"), Hair = "short", HairColor = H("#1e1610"),
                Scarf = true, ScarfColor = H("#6a3020"), Hat = Headwear.Kind.FlatCap, HatColor = H("#2a2018"), Prop = "crook", Height = 1.76f });
            // Melek Hanım (Tevfik'in karısı): şehirli koyu elbise, pelerin, küçük şapka, terzi makası
            Add("npc_607", new CharLook { Female = true, Age = 30, Body = "ranger", Top = H("#1e1a24"), Shirt = H("#d4ccc4"), Hair = "buns", HairColor = H("#2a1810"), Skirt = true, SkirtColor = H("#18161e"),
                Coat = true, CoatColor = H("#241e2a"), Hat = Headwear.Kind.Cloche, HatColor = H("#1a1620"), Prop = "scissors", Height = 1.62f });
        }
    }
}
