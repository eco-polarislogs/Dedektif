// OTOMATİK ÜRETİLDİ — elle düzenlemeyin. Kaynak: scratch/karaorman_story/story.json
// Üretmek için: python scratch/build_karaorman_story.py
window.KARAORMAN_STORY = {
 "victim": "Kâtip Tevfik",
 "victimShort": "Tevfik",
 "envelopeText": "Dedektif Bey,\n\nDört kasabayı tek tek aydınlattınız. Hiçbirinde zarfı kimin gönderdiğini sormadınız.\n\nKaraorman'a gelin. Kereste kafilesi Kara Çam yolunda konaklıyor. Aradığınız defter bende. Yarın gece Ulu Çam'ın dibinde size teslim edeceğim.\n\nGelmezsem beni sis aldı demektir. O zaman da gelin.\n\n— T.",
 "storyIntroText": "KARAORMAN — 1887 kışı.\n\nKereste kafilesi Kara Çam yolunda konaklamıştı. Yedi kişi, dört araba, bir de defterini kimseye göstermeyen kâtip: Tevfik.\n\nDün gece sis indi. Mor, ağır, kemiklere işleyen bir sis. Sabah olduğunda Tevfik'in yatağı boştu.\n\nKimse bir ses duymadığını söylüyor. Kimse uyumadığını da söylemiyor.\n\nBu bir cinayet dosyası değil Dedektif Bey. Henüz değil. Bir adam kayıp. Ve orman, izleri sırayla gösterir: birini bulmadan ötekine giden yolu açmaz.\n\nSis her adımda biraz daha kalınlaşacak. Çetin yanınızda. Şimdilik.",
 "murderNode": "ulu_cam",
 "bodyNode": "bataklik",
 "nodes": [
  {
   "id": "giris",
   "title": "Kafile Kampı",
   "icon": "fa-solid fa-campground",
   "x": 12,
   "y": 80,
   "start": true,
   "desc": "Dört kereste arabası halka olmuş. Ortada sönmeye yüz tutmuş bir ateş, ateşin yanında boş bir yatak.",
   "clues": [
    [
     6901,
     "Tevfik'in Boş Yatağı",
     "Battaniye düzgünce katlanmış. Yastığın altında yarım bir not: 'Gece yarısı. Ulu Çam. Yalnız gel.' Kime yazıldığı belli değil.",
     false,
     false
    ]
   ]
  },
  {
   "id": "kesim",
   "title": "Kesim Alanı",
   "icon": "fa-solid fa-tree",
   "x": 30,
   "y": 64,
   "desc": "Kütüklerin arasında devrilmiş dev çamlar. Toprak araba tekerlerinden yarılmış.",
   "clues": [
    [
     6911,
     "Taze Araba İzi",
     "Kampın tersine, doğuya giden taze tekerlek izleri. Gece bir araba yola çıkmış. İz, eski hızara doğru gidiyor.",
     false,
     false
    ]
   ]
  },
  {
   "id": "komur",
   "title": "Kömür Ocağı",
   "icon": "fa-solid fa-fire",
   "x": 20,
   "y": 40,
   "desc": "Toprakla örtülü kömür yığını tüter. Ocağın dibinde bir kulübe, kapısında is.",
   "clues": [
    [
     6921,
     "Yarı Yanmış Sayfa",
     "Külün içinden çekilmiş, kenarları kömürleşmiş bir defter yaprağı. Okunabilen satırlar: '...Osman Bey, 40 lira... Ekrem Bey, 65 lira... Halil...' Bu isimleri bir yerden hatırlıyorsunuz.",
     true,
     false
    ]
   ]
  },
  {
   "id": "avci",
   "title": "Avcı Kulübesi",
   "icon": "fa-solid fa-paw",
   "x": 44,
   "y": 30,
   "desc": "Duvarda kurt postları, kapının üstünde geyik boynuzu. İçeride söndürülmüş bir mangal.",
   "clues": [
    [
     6931,
     "Çam İğnelerinde Kan",
     "Kulübenin arkasında, çam iğnelerinin üstünde taze kan damlaları. Damlalar kuzeydoğuya, Harfli Kayın'a doğru gidiyor.",
     false,
     true
    ]
   ]
  },
  {
   "id": "dere",
   "title": "Kurumuş Dere",
   "icon": "fa-solid fa-water",
   "x": 50,
   "y": 56,
   "desc": "Taşlı, kuru bir yatak. Sisin en yoğun çöktüğü yer; burada ses yankılanmıyor.",
   "clues": [
    [
     6941,
     "Sürüklenme İzi",
     "Kuru dere yatağında iki paralel çizgi: biri bir ağırlığı topuklarından sürüklemiş. İz doğuya, bataklığa iniyor.",
     false,
     true
    ]
   ]
  },
  {
   "id": "kayin",
   "title": "Harfli Kayın",
   "icon": "fa-solid fa-heart",
   "x": 63,
   "y": 42,
   "desc": "Ormanın ortasında tek başına beyaz kabuklu bir kayın. Kabuğuna yıllar önce harfler oyulmuş.",
   "clues": [
    [
     6951,
     "Oyulmuş Harfler",
     "Kabukta eski bir 'T + M'. Altında taze oyulmuş bir ok ve tek kelime: 'ÇAM'. Ok, kuzeydeki Ulu Çam'ı gösteriyor.",
     false,
     false
    ]
   ]
  },
  {
   "id": "hizar",
   "title": "Terk Edilmiş Hızar",
   "icon": "fa-solid fa-gear",
   "x": 72,
   "y": 72,
   "desc": "Su çarkıyla dönen eski kereste hızarı. Çatısı yarı çökük, kayışı hâlâ yerinde.",
   "clues": [
    [
     6961,
     "Hızar Kayışı",
     "",
     false,
     false
    ]
   ]
  },
  {
   "id": "sifaci",
   "title": "Şifacı Ninenin Kulübesi",
   "icon": "fa-solid fa-mortar-pestle",
   "x": 82,
   "y": 28,
   "desc": "Saçaklarından kuru otlar sarkan alçak bir kulübe. İçeride bakır cezve, ocakta kül.",
   "clues": [
    [
     6971,
     "Ocaktaki Fincanlar",
     "",
     false,
     false
    ]
   ]
  },
  {
   "id": "bataklik",
   "title": "Sis Bataklığı",
   "icon": "fa-solid fa-skull",
   "x": 88,
   "y": 58,
   "desc": "Çamurun üstünde sis halı gibi duruyor. Sazların arasında bir el görünüyor.",
   "clues": [
    [
     6981,
     "Tevfik'in Cesedi",
     "Kâtip Tevfik, yüzüstü çamurda. Ceketinin iç cebi yırtılmış; içinden bir şey alınmış. Bu artık bir kayıp dosyası değil.",
     false,
     true
    ]
   ]
  },
  {
   "id": "ulu_cam",
   "title": "Ulu Çam",
   "icon": "fa-solid fa-tree-city",
   "x": 58,
   "y": 12,
   "desc": "Ormanın en yaşlı ağacı. Gövdesi beş kişinin kucaklayamayacağı kadar kalın. Dibinde ezilmiş otlar, kabukta kan.",
   "clues": [
    [
     6991,
     "Kara Defter",
     "Çamın kovuğuna sıkıştırılmış, muşamba sarılı bir defter. İçinde dört isim ve dört mühür: Osman Bey, Ekrem Bey, Halil Efendi, Nazif Bey. Hepsi 'Karaorman Kereste Ortaklığı' adına para toplamış. Son sayfada dört zarfın taslağı var; el yazısı Tevfik'in. Size o mektupları gönderen oydu.",
     true,
     false
    ],
    [
     6992,
     "Çamın Dibindeki İz",
     "",
     false,
     false
    ],
    [
     6993,
     "Kanlı Kabuk",
     "Gövdenin beline yakın kabukta bir kafa yüksekliğinde kan ve saç. Tevfik burada öldürülmüş, sonra sürüklenmiş.",
     false,
     true
    ]
   ]
  }
 ],
 "edges": [
  [
   "giris",
   "kesim",
   null
  ],
  [
   "giris",
   "komur",
   null
  ],
  [
   "kesim",
   "dere",
   null
  ],
  [
   "kesim",
   "hizar",
   6911
  ],
  [
   "komur",
   "avci",
   null
  ],
  [
   "avci",
   "kayin",
   6931
  ],
  [
   "dere",
   "kayin",
   null
  ],
  [
   "dere",
   "bataklik",
   6941
  ],
  [
   "kayin",
   "sifaci",
   null
  ],
  [
   "kayin",
   "ulu_cam",
   6951
  ],
  [
   "hizar",
   "bataklik",
   null
  ],
  [
   "sifaci",
   "ulu_cam",
   null
  ]
 ],
 "dynamicClues": {
  "6961": {
   "innocent": "Kayış gece boyu dönmüş; yağı hâlâ ılık, altında taze talaş birikmiş. Hızar gece yarısı çalışıyormuş.",
   "guilty": 605,
   "ifGuilty": "Kayış soğuk, üstünde çiy var. Talaş akşamdan kalma, ıslak. Bu çark gece yarısı dönmüyordu."
  },
  "6971": {
   "innocent": "Ocakta iki fincan, ikisi de dibine kadar içilmiş. Gece yarısı burada iki kişi oturmuş.",
   "pair": [
    604,
    607
   ],
   "ifGuilty": "Ocakta iki fincan var ama biri hiç içilmemiş, kaymağı donmuş. Gece yarısı burada bir kişi oturmuş, öteki gelmemiş."
  }
 },
 "keepsakes": [
  {
   "town": "Gizemli Kasaba",
   "victim": "Osman Bey",
   "item": "Osman Bey'in kasasındaki makbuz",
   "stamp": "Karaorman Kereste Ortaklığı"
  },
  {
   "town": "Gölgeşehir",
   "victim": "Ekrem Bey",
   "item": "Ekrem Bey'in çelik kasasındaki senet",
   "stamp": "Karaorman Kereste Ortaklığı"
  },
  {
   "town": "Sisören",
   "victim": "Halil Efendi",
   "item": "Halil Efendi'nin maden defterindeki kereste borcu",
   "stamp": "Karaorman Kereste Ortaklığı"
  },
  {
   "town": "Yıkıkköy",
   "victim": "Nazif Bey",
   "item": "Nazif Bey'in kayıp borç defterinin ıslak sayfası",
   "stamp": "Karaorman Kereste Ortaklığı"
  }
 ],
 "suspects": [
  {
   "id": "giris",
   "npcId": 601,
   "title": "Kafile Kampı",
   "name": "Kafile Reisi Rüstem Usta",
   "age": 58,
   "gender": "male",
   "role": "Kereste Kafilesinin Reisi",
   "alibiNode": "giris",
   "vouchFor": 606,
   "trace": "çivili kereste çizmesinin derin izleri",
   "greeting": "Kafilenin reisi benim Dedektif Bey. Dört araba, yedi can. Biri eksik.",
   "floodLoss": "Otuz yıldır bu ormandan kereste indirir. Ortaklığın bütün yükünü onun arabaları taşıdı.",
   "personality": "İri yarı, kısa konuşan, emir vermeye alışık. Kafileyi bir aile gibi korur ama kendi hesabını kimseye göstermez.",
   "daily": "Sabah arabaları yüklerim, öğlen yol açarım, akşam nöbetleri bölerim. Kafilede kimin ne yaptığını ben bilirim.",
   "secret": "Ortaklığın kayıtlarında yüklerin yarısını eksik gösterip farkı kendi cebine koyuyordu. Tevfik bunu defterine yazmıştı.",
   "alibi": "Gece yarısı kampın başındaydım. Arabaların arasında nöbet tuttum, Selim de yanımdaydı.",
   "motive": "Tevfik'in defteri onun otuz yıllık hırsızlığını belgeliyordu; ortaklık öğrenirse hem işi hem arabaları giderdi.",
   "nervous": "Kafilede herkesin bir yükü var Dedektif Bey. Benimki daha ağır, o kadar.",
   "guiltyLine": "*Nasırlı ellerini açar* Otuz yıl... Otuz yıl o ormandan ekmek çıkardım. Bir kâtibin mürekkebi beni silecekti. Çamın dibinde konuşmak istedim, o defteri vermedi.",
   "weaponName": "kereste kancası",
   "weaponKeywords": [
    "kanca",
    "kancasi",
    "kereste"
   ],
   "wound": "Ensede yarım ay biçiminde, derin bir demir kanca yarası.",
   "murderStory": "Rüstem Usta, Tevfik'in defterine otuz yıllık hırsızlığını yazdığını biliyordu. Yastığın altındaki notu okudu, gece yarısı Selim'i nöbette bırakıp Ulu Çam'a gitti. Tevfik defteri vermeyince kereste kancasını ensesine indirdi. Cesedi kuru dereden bataklığa sürükledi, iç cebi yırtıp aradığını bulamadı. Defter çamın kovuğundaydı; Tevfik onu sizin için saklamıştı.",
   "clues": [
    [
     "Kereste Kancası",
     "Arabanın yan tahtasına asılı, ucu yeni silinmiş demir kanca. Sapındaki deride koyu bir leke.",
     true,
     true
    ],
    [
     "Yük Defteri",
     "Rüstem'in kendi tuttuğu yük defteri. Rakamlar Tevfik'in tuttuğu kayıtlarla tutmuyor; her yükte yarım araba eksik.",
     true,
     false
    ],
    [
     "Çamurlu Çizme",
     "Arabanın altına itilmiş, çivili tabanlı çizme. Çamuru kampın kuru toprağına benzemiyor.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "606": "Selim benim yanımda büyüdü. Gece yarısı nöbette yanımdaydı.",
    "607": "Melek Hanım kocasını aramaya kalktı. Ormanda kadın başına ne arar?",
    "602": "Hatice'nin kömürü iyidir ama dili zehirdir.",
    "605": "Ohannes'in hızarı olmasa kereste yolda çürür."
   },
   "rounds": [
    [
     [
      "Kafilede kaç kişisiniz?",
      "Yedi kişiydik, Tevfik'le sekiz. Dört araba, sekiz at. Şimdi yediyiz."
     ],
     [
      "Tevfik'i en son ne zaman gördün?",
      "Akşam yemeğinde. Az yedi, defterine bir şeyler yazdı. Sonra yatağına çekildi."
     ],
     [
      "Tevfik nasıl biriydi?",
      "Sessiz adamdı. Kalemi kılıçtan keskindi. Kafilenin her kuruşunu o yazardı."
     ],
     [
      "Sis ne zaman indi?",
      "Yatsıdan sonra. Önce yerden yükseldi, sonra mor oldu. Otuz yılda böylesini görmedim."
     ]
    ],
    [
     [
      "Gece yarısı neredeydin?",
      "Kampın başında, arabaların arasında nöbetteydim. Selim de yanımdaydı."
     ],
     [
      "Tevfik'in notunu gördün mü?",
      "Ne notu? Yastığın altına bakmak benim işim değil Dedektif Bey."
     ],
     [
      "Ortaklık kimin?",
      "Ortaklık büyük beylerindir. Ben yük taşırım, hesabı Tevfik tutar... tutardı."
     ],
     [
      "Kafilede düşmanı var mıydı?",
      "Kâtibi kimse sevmez. Herkesin borcunu yazar. Ama düşman... bilmem."
     ]
    ],
    [
     [
      "Selim gece yarısı yanında mıydı?",
      "Yanımdaydı. Ateşin başında oturduk, sabaha kadar gözümü ayırmadım."
     ],
     [
      "Yük defterin neden Tevfik'inkini tutmuyor?",
      "Yolda kereste çürür, kırılır, çalınır. Tevfik masa başında yazardı, ben yolda taşırım."
     ],
     [
      "Kancan neden yeni silinmiş?",
      "Kereste kancasını her akşam silerim. Pas tutar yoksa."
     ],
     [
      "Çizmen neden çamurlu?",
      "Ormandayız Dedektif Bey. Çamursuz çizme mi olur?"
     ]
    ],
    [
     [
      "Defterde senin adın var mı?",
      "*Duraksar* Herkesin adı vardır o defterde. Kafilede kim yük taşıdıysa."
     ],
     [
      "Gece kamptan ayrılan oldu mu?",
      "Bir araba izi var dediler. Ben duymadım. Sis sesi yutuyordu."
     ],
     [
      "Tevfik'in ceketinden ne alındı?",
      "Bilmiyorum. Parası yoktu ki alınsın. Bir defteri vardı, bir de inadı."
     ],
     [
      "Ortaklığa ne kadar borçlusun?",
      "Ben kimseye borçlu değilim. Ortaklık bana borçlu, otuz yıllık emeğimi."
     ]
    ],
    [
     [
      "Ulu Çam'a hiç gittin mi?",
      "O ağaca kimse gitmez. Eski kafileler oraya ölülerini gömerdi derler."
     ],
     [
      "Kafilede biri yalan söylüyor. Kim?",
      "Herkes bir parça söylüyor. Ben de. Ama ben adam öldürmem."
     ],
     [
      "Defter bulunursa ne olur?",
      "Bulunursa... ortaklık kapanır. Herkes ekmeğinden olur. Bunu da düşünün."
     ],
     [
      "Son sözün ne?",
      "Kafileyi buradan sağ çıkarmak istiyorum. Siz de katilinizi bulun. Sis kalkmadan."
     ]
    ]
   ]
  },
  {
   "id": "komur",
   "npcId": 602,
   "title": "Kömür Ocağı",
   "name": "Kömürcü Hatice",
   "age": 44,
   "gender": "female",
   "role": "Kömürcü",
   "alibiNode": "komur",
   "vouchFor": 603,
   "trace": "is ve kömür tozu bulaşmış avuç izleri",
   "greeting": "Ellerime bakmayın, kömür çıkmaz. Yüzüme bakın, yalan da çıkmaz.",
   "floodLoss": "Kocası ocak çöktüğünde kömürün altında kaldı. O günden beri ocağı tek başına yakar.",
   "personality": "Sivri dilli, inatçı, korkusuz. Kafileye kömür satar, kimseden iyilik beklemez.",
   "daily": "Ocağı yakarım, yığını toprakla örterim, üç gün beklerim. Kömür sabır ister, ben de sabırlıyım.",
   "secret": "Kocasının ölümünden sonra ortaklık ocağın tapusunu borç karşılığı almıştı. Tevfik'in defterinden o sayfayı koparıp ocağında yakmaya çalıştı.",
   "alibi": "Gece yarısı ocağın başındaydım. Kömür gece bekçisiz bırakılmaz. Avcı Yusuf da ısınmaya geldi.",
   "motive": "Ortaklık, ocağın tapusunu kocasının ölümünden sonra borç diye elinden almıştı; tek kanıt Tevfik'in defteriydi.",
   "nervous": "Kömür yanar Dedektif Bey, kâğıt da yanar. Ama bazı şeyler yanmaz.",
   "guiltyLine": "*Kara ellerini dizlerine bastırır* O defter kocamın mezar taşıydı. Ocağımı borç diye yazmışlardı. Çamın dibinde istedim, vermedi. Kürekle vurdum... bir kere.",
   "weaponName": "kömür küreği",
   "weaponKeywords": [
    "kurek",
    "komur",
    "kuregi"
   ],
   "wound": "Şakakta geniş, yassı bir darbe; yarada kömür tozu ve is.",
   "murderStory": "Kömürcü Hatice, ocağının tapusunun borç diye Tevfik'in defterine geçtiğini biliyordu. Avcı Yusuf ısınıp gittikten sonra gece yarısı Ulu Çam'a çıktı. Tevfik defteri vermeyince kömür küreğiyle şakağına vurdu. Defterden bir sayfa koparıp ocağında yaktı ama defterin kendisini bulamadı. Cesedi dereden bataklığa sürükledi; elleri o gece iki kez karardı.",
   "clues": [
    [
     "Kömür Küreği",
     "Ocağın yanında, ağzı yeni yıkanmış kürek. Sapın ucunda ocağa benzemeyen koyu bir leke.",
     true,
     true
    ],
    [
     "Tapu Senedi",
     "Kulübede saklanmış eski bir tapu: ocak, Hatice'nin kocası adına. Üstünde ortaklığın 'borca mahsuben' mührü.",
     true,
     false
    ],
    [
     "Islak Önlük",
     "Kapı arkasında asılı, gece yıkanmış ve hâlâ ıslak deri önlük.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "603": "Yusuf gece yarısı ocağıma ısınmaya geldi. Sabaha karşı gitti.",
    "601": "Rüstem kafileyi korur, kendini daha çok korur.",
    "604": "Gülbahar Nine kocamın yarasını sardıydı. Ona borcum var.",
    "607": "Melek kocasını seviyordu. Bu ormanda seven kişi az."
   },
   "rounds": [
    [
     [
      "Ne zamandır burada kömür yakıyorsun?",
      "On iki yıl. Kocamla başladık. Ocak çöktü, kocam altında kaldı. Ben devam ettim."
     ],
     [
      "Tevfik buraya gelir miydi?",
      "Ayda bir gelir, kafilenin kömür hesabını yazardı. Az konuşurdu."
     ],
     [
      "Kafileyle aran nasıl?",
      "Kömürümü alırlar, parasını geç verirler. Aramız bu kadar."
     ],
     [
      "Sis gecesi bir şey duydun mu?",
      "Sis sesi yutar. Ama gece yarısından sonra dere tarafında bir ağırlık sürüklendi gibi geldi."
     ]
    ],
    [
     [
      "Gece yarısı neredeydin?",
      "Ocağın başında. Kömür gece bekçisiz bırakılmaz. Yusuf da ısınmaya geldi."
     ],
     [
      "Ocak kimin malı?",
      "Benim. Kâğıtta başkasının olabilir ama ocak benim."
     ],
     [
      "Tevfik'in defterini bilir misin?",
      "Herkes bilir. Kafilede herkesin günahı o defterdeydi."
     ],
     [
      "Külün içinde neden kâğıt var?",
      "Ocağa ne atarsan yanar. Çıra niyetine attığım kâğıtlardır."
     ]
    ],
    [
     [
      "Yusuf gece yarısı yanında mıydı?",
      "Yanımdaydı. Ellerini ocağa uzattı, bir şey konuşmadık. Sabaha karşı gitti."
     ],
     [
      "Tapu neden saklanmış?",
      "Kocamın adı yazıyor üstünde. Saklarım tabii. Başka neyim kaldı?"
     ],
     [
      "Küreğin neden yeni yıkanmış?",
      "Kömürcü küreğini yıkar mı sanıyorsunuz? Yıkar. Is tutar yoksa."
     ],
     [
      "Önlüğün neden ıslak?",
      "Gece yıkadım. Kafile kokusu sinmişti."
     ]
    ],
    [
     [
      "Yanmış sayfada kimlerin adı var?",
      "*Gözlerini kaçırır* Okuyamadım. Yazı bilmem ki Dedektif Bey."
     ],
     [
      "Ortaklık senden ne aldı?",
      "Ocağı. Kocam öldü, borç dediler, ocağı yazdılar. Kocamın borcu yoktu."
     ],
     [
      "Tevfik bunu biliyor muydu?",
      "Biliyordu. Yazan oydu. Ama bir gün bana 'Bu yanlış' dedi. Sonra bir daha konuşmadı."
     ],
     [
      "Gece ocaktan ayrıldın mı?",
      "Bir kere. Su almaya. Kuyu iki yüz adım."
     ]
    ],
    [
     [
      "Ulu Çam'a gittin mi?",
      "O ağacın dibinde kocamın babası yatar. Gitmem. Gidemem."
     ],
     [
      "Sence katil kim?",
      "Defterden en çok kim korkuyorsa o. Ben korkmam, kaybedecek bir şeyim kalmadı."
     ],
     [
      "Defter bulunsa ne olur?",
      "Ocağım geri gelir belki. Ama kocam gelmez."
     ],
     [
      "Son sözün ne?",
      "Ellerim kara ama vicdanım değil. Gerçek katilin elleri temizdir, bakın."
     ]
    ]
   ]
  },
  {
   "id": "avci",
   "npcId": 603,
   "title": "Avcı Kulübesi",
   "name": "Avcı Yusuf",
   "age": 36,
   "gender": "male",
   "role": "Avcı",
   "alibiNode": "komur",
   "vouchFor": 602,
   "trace": "tek sıra, ayak ucuyla basılmış yumuşak çarık izleri ve bir saçma tanesi",
   "greeting": "Ormanda her ayak izini okurum. Sizinkini de okudum, şehirden geliyorsunuz.",
   "floodLoss": "Ormanda doğdu, ormanda büyüdü. Kafileye av eti satar, yol gösterir.",
   "personality": "Az konuşan, dikkatli, sabırlı. Şehirlilere güvenmez ama yalan söylemeyi de sevmez.",
   "daily": "Şafakta tuzaklara bakarım, öğlen et kurutırım, akşam kafileye yol gösteririm.",
   "secret": "Ortaklığın koruluğunda izinsiz avlanıyordu; Tevfik bunu öğrenmiş ve susması için ondan para almıyor, iyilik istiyordu: Ulu Çam'a giden yolu ona göstermesini.",
   "alibi": "Gece yarısı Hatice'nin ocağında ısınıyordum. Sis kemiklerime işlemişti.",
   "motive": "Tevfik'in defterinde izinsiz avları yazılıydı; ortaklık bunu öğrenirse ormandan sürülürdü.",
   "nervous": "Av kaçarsa iz kalır. Avcı kaçarsa... o da iz bırakır.",
   "guiltyLine": "*Tüfeğini duvara yaslar* Ulu Çam'ın yolunu ona ben gösterdim. Defteri bana verecekti, adımı silecekti. Vermedi. Dipçikle... sis her şeyi yuttu sandım.",
   "weaponName": "tüfek dipçiği",
   "weaponKeywords": [
    "tufek",
    "dipcik",
    "dipcigi",
    "sacma"
   ],
   "wound": "Alında, ceviz dipçik biçiminde ezik ve kırık bir darbe.",
   "murderStory": "Avcı Yusuf, Tevfik'e Ulu Çam'ın yolunu gösteren kişiydi. Defterden adının silinmesini istiyordu. Hatice'nin ocağında ısındıktan sonra gece yarısı çama çıktı. Tevfik reddedince tüfeğinin dipçiğiyle alnına vurdu. Kan izini çam iğnelerine damlata damlata kulübesine döndü, cesedi ise dereden bataklığa taşıdı. Ormanı herkesten iyi tanıyordu; sisi tanımıyordu.",
   "clues": [
    [
     "Tüfek Dipçiği",
     "Duvara yaslı eski çakmaklı tüfek. Ceviz dipçiğin köşesi çatlak, çatlağın içinde kurumuş kan.",
     true,
     true
    ],
    [
     "İzin Kâğıdı",
     "Ortaklığın av izni. Süresi iki yıl önce dolmuş; üstüne Tevfik'in eliyle 'yenilenmedi' yazılmış.",
     true,
     false
    ],
    [
     "Saçma Kesesi",
     "Deri kese. İçindeki saçma tanelerinden biri eksik, kesenin ağzı aceleyle bağlanmış.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "602": "Hatice'nin ocağında ısındım. Ateşi iyi yakar.",
    "607": "Melek Hanım'ı kayına kadar ben götürdüm. Ağlıyordu.",
    "604": "Nine ormanın kalbini bilir. Ben izini bilirim.",
    "601": "Rüstem'in kancası her yükte bir parça kereste eksiltir."
   },
   "rounds": [
    [
     [
      "Ne zamandır avcısın?",
      "Babamdan kaldı. Bu ormanda her ağacın gölgesini bilirim."
     ],
     [
      "Tevfik'i tanır mıydın?",
      "Az. Yol sorardı. Bir kere Ulu Çam'ın yolunu sordu, gösterdim."
     ],
     [
      "Kulübenin arkasındaki kan ne?",
      "Tavşan kesmişimdir. Avcının kapısında kan olur."
     ],
     [
      "Sis gecesi ne gördün?",
      "Sis gecesi avcı bile kör olur. Ama mor sis... babam da anlatırdı, kötü haber getirir derdi."
     ]
    ],
    [
     [
      "Gece yarısı neredeydin?",
      "Hatice'nin ocağında. Isınmaya gittim, sis kemiğe işliyordu."
     ],
     [
      "Tevfik Ulu Çam'a neden gitmek istedi?",
      "Söylemedi. 'Birine bir şey teslim edeceğim' dedi."
     ],
     [
      "İznin neden yenilenmedi?",
      "Ortaklık para istedi. Avcının parası olmaz, eti olur."
     ],
     [
      "Kafilede kime güvenirsin?",
      "Kimseye. Ormana güvenirim, o da her zaman değil."
     ]
    ],
    [
     [
      "Hatice gece yarısı ocakta mıydı?",
      "Ocağın başındaydı. Küreğiyle közü çeviriyordu. Ben kalkana kadar oradaydı."
     ],
     [
      "Tüfeğinin dipçiği neden çatlak?",
      "Kayaya çarptı. Eski tüfektir, babamdan."
     ],
     [
      "Saçma kesende neden bir tane eksik?",
      "Avcının saçması sayılmaz Dedektif Bey."
     ],
     [
      "Kan izi neden kayına doğru gidiyor?",
      "*Susar* Yaralı bir hayvan oraya kaçmış olabilir."
     ]
    ],
    [
     [
      "Tevfik'in defterinde senin adın var mı?",
      "Herkesin var. Benimki avlarımla. Ormanın sahibi kim ki avımı yazsın?"
     ],
     [
      "Ulu Çam'ın yolunu başka kim bilir?",
      "Nine bilir. Rüstem bilir. Ben bilirim. Gerisi kaybolur."
     ],
     [
      "Ocaktan ne zaman ayrıldın?",
      "Sabaha karşı. Sis biraz açılınca."
     ],
     [
      "Melek'i neden kayına götürdün?",
      "Kocasının izini sordu. Oraya giden iz vardı, götürdüm."
     ]
    ],
    [
     [
      "Sence Tevfik nerede öldü?",
      "Bataklıkta bulundu ama orada ölmedi. Topukları sürüklenmiş. Ben izi okurum."
     ],
     [
      "Katil kim olabilir?",
      "Ormanı bilmeyen biri değil. Ama ormanı bilen herkes de katil değil."
     ],
     [
      "Defter bulunursa ne olur?",
      "Ormandan sürülürüm belki. Ama yaşarım. Tevfik yaşamıyor."
     ],
     [
      "Son sözün ne?",
      "İz yalan söylemez Dedektif Bey. İnsan söyler. İzlere bakın."
     ]
    ]
   ]
  },
  {
   "id": "sifaci",
   "npcId": 604,
   "title": "Şifacı Ninenin Kulübesi",
   "name": "Şifacı Gülbahar Nine",
   "age": 71,
   "gender": "female",
   "role": "Şifacı",
   "alibiNode": "sifaci",
   "vouchFor": 607,
   "trace": "dağılmış kuru adaçayı ve ardıç yaprakları, yanında bir baston ucu izi",
   "greeting": "Gel evladım, otur. Sis ciğere işler, sana ıhlamur kaynatayım.",
   "floodLoss": "Elli yıldır ormanda yaşar. Kafileler gelir geçer, o kalır. Herkesin yarasını sarmıştır.",
   "personality": "Yumuşak sesli, bilge, sabırlı. Ama ormanı korumak için her şeyi yapabilir.",
   "daily": "Sabah ot toplarım, öğlen kuruturum, akşam derde deva ararım. Gece de ormanı dinlerim.",
   "secret": "Ortaklık Ulu Çam'ı ve çevresindeki koruyu kesmek için Tevfik'e imza bekliyordu. Nine, Tevfik'e kesim kararını yakmasını yalvarmıştı.",
   "alibi": "Gece yarısı kulübemdeydim. Melek kızım derman için geldi, sabaha kadar oturduk.",
   "motive": "Ortaklık Ulu Çam'ı kesecekti; kararın imzası Tevfik'in defterindeydi. Nine için o ağaç atalarının mezarıydı.",
   "nervous": "Ağaçlar her şeyi görür evladım. Ama konuşmazlar. Ben de konuşmam.",
   "guiltyLine": "*Bastonunu iki eliyle tutar* O çamı kesecekti. Benim ninemin ninesi dibinde yatar. Ona dokunma dedim, güldü. Baston elimdeydi. Ağaç gördü, ağaç susacak.",
   "weaponName": "meşe baston",
   "weaponKeywords": [
    "baston",
    "mese",
    "sopa"
   ],
   "wound": "Ensede yuvarlak, ağır bir darbe; yarada meşe kabuğu kırıntıları.",
   "murderStory": "Şifacı Gülbahar Nine, ortaklığın Ulu Çam'ı kesmek için Tevfik'in imzasını beklediğini öğrenmişti. Melek'e uyku getiren bir ıhlamur içirdi, o dalınca gece yarısı bastonuyla çama yürüdü. Tevfik kesim kararını yakmayınca meşe bastonunu ensesine indirdi. Yaşına rağmen cesedi sürüklemeyi bildi; ormanda elli yıl odun taşımıştı. Melek uyandığında nine ocağın başındaydı.",
   "clues": [
    [
     "Meşe Baston",
     "Kapı yanında, ucu demir halkalı meşe baston. Halkanın içinde kurumuş kan ve bir tutam saç.",
     true,
     true
    ],
    [
     "Kesim Kararı Taslağı",
     "Ninenin sandığında, ortaklığın Ulu Çam korusunu kesme kararı. Altında boş bir imza yeri: 'Kâtip T.'",
     true,
     false
    ],
    [
     "Uyku Otu Kesesi",
     "Rafta ağzı açık bir kese; haşhaş kabuğu ve kediotu. Yarısı yeni kullanılmış.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "607": "Melek kızım derman için geldi, sabaha kadar yanımdaydı.",
    "602": "Hatice'nin kocasının yarasını ben sardım, kurtaramadım.",
    "603": "Yusuf ormanın oğludur. Ama sabırsızdır.",
    "605": "Ohannes Usta ağaç keser ama saygıyla keser."
   },
   "rounds": [
    [
     [
      "Ne zamandır bu ormandasın?",
      "Elli yıl evladım. Kocamı burada gömdüm, kızımı burada büyüttüm."
     ],
     [
      "Tevfik'i tanır mıydın?",
      "Tanırdım. Öksürüğüne şurup verirdim. İyi çocuktu, kötü insanlarla çalışırdı."
     ],
     [
      "Ulu Çam senin için ne demek?",
      "Atalarımın mezarı. O çam benden yaşlı, ninemden yaşlı. O kesilirse orman ölür."
     ],
     [
      "Mor sis ne demek?",
      "Ormanın yası. Biri haksız yere öldüğünde iner, derler."
     ]
    ],
    [
     [
      "Gece yarısı neredeydin?",
      "Kulübemde. Melek kızım derman için geldi, sabaha kadar oturduk."
     ],
     [
      "Melek ne için geldi?",
      "Kocası için korkuyordu. Uyuyamıyordu. Ihlamur kaynattım."
     ],
     [
      "Ortaklık ormanda ne yapmak istiyordu?",
      "Kesmek. Her şeyi kesmek. Ulu Çam'ı da."
     ],
     [
      "Tevfik bu kesimi biliyor muydu?",
      "Kararı o yazacaktı. Ona yalvardım. 'Bakarız nine' dedi."
     ]
    ],
    [
     [
      "Melek gece yarısı yanında mıydı?",
      "Yanımdaydı. Ocağın başında, iki fincan ıhlamur içtik."
     ],
     [
      "Kesim kararı sandığında ne arıyor?",
      "Tevfik bana gösterdi, okuyayım diye. Geri vermedim. Yakacaktım, yakamadım."
     ],
     [
      "Bastonun neden kanlı?",
      "Yolda düştüm evladım, dizimi kanattım. Yaşlıyım."
     ],
     [
      "Uyku otunu kime verdin?",
      "Uyuyamayanlara. Bu kafilede herkes uyuyamıyor."
     ]
    ],
    [
     [
      "Melek'e uyku otu verdin mi?",
      "*Duraksar* Ihlamura biraz kattım. Kız çok ağlıyordu. Dinlensin istedim."
     ],
     [
      "Ulu Çam'ın yolunu kim bilir?",
      "Ben bilirim. Yusuf bilir. Bir de çamın kendisi bilir."
     ],
     [
      "Tevfik o gece seni görmeye geldi mi?",
      "Gelmedi. Bekledim. Gelmedi."
     ],
     [
      "Kesim olursa ne olur?",
      "Ben ölürüm evladım. Ağaçla beraber."
     ]
    ],
    [
     [
      "Sence katil kim?",
      "Ormanı sevmeyen biri. Ama ormanı fazla seven de korkunçtur."
     ],
     [
      "Defter bulunursa ne olur?",
      "Ortaklık biter. Çam yaşar. Ben de huzurla ölürüm."
     ],
     [
      "Ulu Çam'ın dibinde ne var?",
      "Ölüler. Kökler. Bir de sırlar. Ama çam sır tutmaz, kovuğunda saklar."
     ],
     [
      "Son sözün ne?",
      "Ağaçlar susar evladım. Ama sis konuşur. Dinle onu."
     ]
    ]
   ]
  },
  {
   "id": "hizar",
   "npcId": 605,
   "title": "Terk Edilmiş Hızar",
   "name": "Hızarcı Ohannes Usta",
   "age": 50,
   "gender": "male",
   "role": "Hızarcı",
   "alibiNode": "hizar",
   "vouchFor": 0,
   "trace": "kalın talaş tozu ve hızar yağının kara lekeleri",
   "greeting": "Barev... yani merhaba Dedektif Bey. Hızar gürültülüdür, yüksek sesle konuşun.",
   "floodLoss": "Kafilenin kerestesini eski hızarda biçer. Su çarkını kendi elleriyle onardı.",
   "personality": "Titiz, işine aşık, şakacı ama içine kapanık. Makinelerle insanlardan iyi anlaşır.",
   "daily": "Sabah çarkı yağlarım, öğlen kütük biçerim, gece de çarkın sesini dinlerim. Durursa uyanırım.",
   "secret": "Hızarı ortaklıktan kiralamış gibi görünüyordu ama aslında satın almıştı; Tevfik'in defterinde senet yoktu ve ortaklık hızara el koyacaktı. Ohannes, Tevfik'ten senedi defterine yazmasını istemişti.",
   "alibi": "Gece yarısı hızardaydım. Son yükü biçiyordum, çark sabaha kadar döndü.",
   "motive": "Ortaklık hızara el koyacaktı; Ohannes'in tek kanıtı Tevfik'in yazmadığı bir senetti.",
   "nervous": "Çark durursa ben uyanırım. Ama o gece... uyuyakalmışım herhalde.",
   "guiltyLine": "*Yağlı ellerini önlüğüne siler* Yirmi yıllık birikimim o hızardaydı. 'Senedini yazmam' dedi. Çamın dibinde son kez istedim. Elimdeki demir... ben makineyle konuşurum, insanla değil.",
   "weaponName": "hızar anahtarı",
   "weaponKeywords": [
    "anahtar",
    "hizar",
    "demir"
   ],
   "wound": "Şakakta kenarı dişli, ağır demir bir darbe; yarada yağ ve talaş.",
   "murderStory": "Hızarcı Ohannes Usta, yirmi yıllık birikimiyle aldığı hızarın senedinin Tevfik'in defterinde olmadığını biliyordu. O gece çarkı durdurdu, kayışı gevşetti ve gece yarısı Ulu Çam'a çıktı. Tevfik senedi yazmayı reddedince hızar anahtarını şakağına indirdi. Cesedi bataklığa taşıyıp hızara döndü, çarkı yeniden çalıştırdı. Ama kayış soğumuştu; makine yalan söylemez.",
   "clues": [
    [
     "Hızar Anahtarı",
     "Tezgâhın altına itilmiş, dişli ağzı olan ağır demir anahtar. Dişlerin arasında yağa karışmış kan.",
     true,
     true
    ],
    [
     "Satış Senedi",
     "Ohannes'in yastığının altında, hızarın satışını gösteren ama ortaklık mührü taşımayan senet.",
     true,
     false
    ],
    [
     "Yağlı Bez",
     "Çarkın yanında, kana benzer koyu lekeli, katlanmış yağlı bez.",
     false,
     true
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "601": "Rüstem Usta yükü getirir, ben biçerim. İyi ortağız, dışarıdan bakınca.",
    "606": "Selim akşam son yükü getirdi, sonra kampa döndü.",
    "604": "Nine bana dizlerim için merhem verir.",
    "602": "Hatice'nin kömürüyle çarkın demirini döverim."
   },
   "rounds": [
    [
     [
      "Ne zamandır bu hızardasın?",
      "Yirmi yıl. Su çarkını ben onardım. Bu makine benim çocuğum gibi."
     ],
     [
      "Tevfik'i tanır mıydın?",
      "Tanırdım. Biçtiğim her kalası sayardı. Hiç yanılmazdı."
     ],
     [
      "Hızar kimin?",
      "Benim. Ya da... ortaklığın. Kâğıda göre değişir."
     ],
     [
      "Sis gecesi ne yaptın?",
      "Son yükü biçtim. Çark sabaha kadar döndü."
     ]
    ],
    [
     [
      "Gece yarısı neredeydin?",
      "Hızardaydım. Son yükü biçiyordum, çarkın başından ayrılmadım."
     ],
     [
      "Seni gören oldu mu?",
      "Çark gördü. Başka kimse yoktu. Selim akşam yükü bıraktı, gitti."
     ],
     [
      "Senedin neden mühürsüz?",
      "Ortaklık mühürlemedi. Tevfik 'yazarım' dedi, yazmadı."
     ],
     [
      "Tevfik'le tartıştın mı?",
      "Tartışmadım. Rica ettim. Çok rica ettim."
     ]
    ],
    [
     [
      "Kayış neden soğuk?",
      "*Kayışa dokunur* Soğuk mu? Sabah çiyi düşer, ondandır."
     ],
     [
      "Yağlı bezdeki leke ne?",
      "Hızar yağı. Kızıl renkli olur, kandan ayırt edemezsiniz."
     ],
     [
      "Anahtar neden tezgâhın altında?",
      "Düşmüştür. Hızarda her şey düşer."
     ],
     [
      "Selim yükü ne zaman getirdi?",
      "Yatsıdan sonra. Sonra kampa döndü."
     ]
    ],
    [
     [
      "Ortaklık hızarı alırsa ne olur?",
      "Yirmi yıl gider. Ben giderim. Başka hızar yok bu dağda."
     ],
     [
      "Tevfik senedi neden yazmadı?",
      "Bilmem. Belki korkuyordu. Belki benden başka birine borçluydu."
     ],
     [
      "Ulu Çam'ı bilir misin?",
      "Bilirim. Kesilecekse ben biçecektim. Biçmezdim ama."
     ],
     [
      "Kampa geldin mi o gece?",
      "Gelmedim. Hızar beni bırakmaz."
     ]
    ],
    [
     [
      "Sence katil kim?",
      "Defterden korkan biri. Bu kafilede korkmayan yok."
     ],
     [
      "Defter bulunursa ne olur?",
      "Senedim yazılmış mı, öğrenirim. Yazılmışsa ağlarım, yazılmamışsa da."
     ],
     [
      "Makineler yalan söyler mi?",
      "Asla. Makine yalan söylemez Dedektif Bey. İnsan söyler."
     ],
     [
      "Son sözün ne?",
      "Çarkın sesini dinleyin. O gece dönüp dönmediğini o söyler."
     ]
    ]
   ]
  },
  {
   "id": "kesim",
   "npcId": 606,
   "title": "Kesim Alanı",
   "name": "Arabacı Selim",
   "age": 24,
   "gender": "male",
   "role": "Arabacı",
   "alibiNode": "giris",
   "vouchFor": 601,
   "trace": "at nalı izleri ve kopmuş bir kırbaç ucu",
   "greeting": "Atlarım huysuz bu gece Dedektif Bey. Sis kokusu onları korkutuyor.",
   "floodLoss": "Rüstem Usta'nın yanında yetişti. Kafilenin en genci, atların sorumlusu.",
   "personality": "Hızlı konuşan, saf görünen ama kurnaz. Rüstem'e bağlı, kimseye kafa tutmaz.",
   "daily": "Atları sularım, arabaları yüklerim, gerekirse geceleri yük taşırım.",
   "secret": "Kafilenin yüklerinden kereste çalıp köylere satıyordu; Tevfik onu yakalamış ve 'son kez' diye uyarmıştı.",
   "alibi": "Gece yarısı kamptaydım, Rüstem Usta'yla nöbet tuttuk. Akşam hızara son yükü götürüp döndüm.",
   "motive": "Tevfik onun kereste hırsızlığını defterine yazmış ve ortaklığa bildireceğini söylemişti.",
   "nervous": "Atlar ürküyor Dedektif Bey. Ben de biraz.",
   "guiltyLine": "*Kırbacını dizine dolar* Son kez dedi... Ortaklığa yazacaktı. Zindan demek, annem demek. Kırbacı boynuna doladım, sadece korkutacaktım. Çam... çam beni gördü.",
   "weaponName": "arabacı kırbacı",
   "weaponKeywords": [
    "kirbac",
    "kirbaci",
    "kayis",
    "ip"
   ],
   "wound": "Boyunda ince, derin bir boğulma izi; deride örgülü kayış deseni.",
   "murderStory": "Arabacı Selim, Tevfik'in kereste hırsızlığını ortaklığa yazacağını biliyordu. Rüstem nöbette dalınca gece yarısı Ulu Çam'a koştu. Tevfik geri adım atmayınca kırbacını boynuna doladı; sadece korkutmak istemişti. Cesedi at sırtında dereye, oradan bataklığa sürükledi. Sabah Rüstem uyandığında Selim ateşin başındaydı ve atlar köpük içindeydi.",
   "clues": [
    [
     "Kırbaç",
     "Arabanın oturağında, örgülü kayışı yer yer gerilip incelmiş kırbaç. Kayışta tek bir saç teli.",
     true,
     true
    ],
    [
     "Gizli Satış Pusulası",
     "Selim'in heybesinde, köylere satılmış keresteyi gösteren karalama bir pusula.",
     true,
     false
    ],
    [
     "Köpüklü Eğer Örtüsü",
     "Atlardan birinin örtüsü; gece dörtnala koşmuş gibi ter ve köpük içinde.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "601": "Rüstem Usta gece yarısı benimle nöbetteydi, ateşin başında.",
    "605": "Ohannes Usta'ya akşam son yükü götürdüm.",
    "607": "Melek Hanım'ı kampa ben getirdim, köyden.",
    "603": "Yusuf ormanda yol bilir, ben arabada."
   },
   "rounds": [
    [
     [
      "Kafilede ne iş yaparsın?",
      "Arabacıyım. Atlar, tekerlekler, yükler. Rüstem Usta ne derse."
     ],
     [
      "Tevfik'i en son ne zaman gördün?",
      "Akşam yemeğinde. Defterine eğilmişti. Bana baktı, bir şey demedi."
     ],
     [
      "Kesim alanındaki araba izi ne?",
      "Akşam hızara son yükü götürdüm. İz ondandır."
     ],
     [
      "Sis gecesi atlar ne yaptı?",
      "Ürktüler. Atlar sisten anlar. Bir şeyler oluyordu."
     ]
    ],
    [
     [
      "Gece yarısı neredeydin?",
      "Kamptaydım, Rüstem Usta'yla nöbetteydik."
     ],
     [
      "Hızara ne zaman gittin, ne zaman döndün?",
      "Yatsıdan sonra gittim, gece yarısından önce döndüm."
     ],
     [
      "Tevfik seni uyarmış mıydı?",
      "Uyarmak mı? Neden uyarsın? Ben arabacıyım."
     ],
     [
      "Melek'i neden kampa getirdin?",
      "Köyde kocasını sordu. Getirdim. Ne bileyim böyle olacağını."
     ]
    ],
    [
     [
      "Rüstem gece yarısı yanında mıydı?",
      "Yanımdaydı. Ateşin karşısında oturuyordu, gözünü dikmişti."
     ],
     [
      "Heybendeki pusula ne?",
      "*Kızarır* O... eski bir hesap. Annem için birkaç kalas sattım. Bir kere."
     ],
     [
      "Atın neden köpük içinde?",
      "Sis gecesi atlar terler. Korkudan."
     ],
     [
      "Kırbacın neden gerilmiş?",
      "Kırbaç kullanılır Dedektif Bey. Gerilir."
     ]
    ],
    [
     [
      "Defterde senin adın var mı?",
      "Varsa da küçük bir şeydir. Rüstem Usta'nınki kadar değil."
     ],
     [
      "Rüstem'in yükleri neden eksik?",
      "Bunu bana değil ona sorun. Ben taşırım, saymam."
     ],
     [
      "Gece kamptan ayrıldın mı?",
      "Hayır. Yani... atlara bakmak için bir kere arabaların arkasına gittim."
     ],
     [
      "Ulu Çam'ı bilir misin?",
      "Duydum. Gitmedim. Orada ölüler yatarmış."
     ]
    ],
    [
     [
      "Sence katil kim?",
      "Ben kimseyi suçlamam. Rüstem Usta 'sus' dedi, susuyorum."
     ],
     [
      "Neden sus dedi?",
      "Kafileyi koruyor. Herkesi koruyor. Kendini de."
     ],
     [
      "Defter bulunursa ne olur?",
      "Zindan olur birileri için. Belki benim için de. Annem ne yapar?"
     ],
     [
      "Son sözün ne?",
      "Ben gencim Dedektif Bey. Hata yaptım, ama adam öldürmedim."
     ]
    ]
   ]
  },
  {
   "id": "kayin",
   "npcId": 607,
   "title": "Harfli Kayın",
   "name": "Melek Hanım",
   "age": 30,
   "gender": "female",
   "role": "Tevfik'in Karısı",
   "alibiNode": "sifaci",
   "vouchFor": 604,
   "trace": "küçük, keskin topuklu kadın ayakkabısı izleri ve yeşil bir yazma parçası",
   "greeting": "Kocamı buldunuz mu? Söyleyin... Ne olursa olsun söyleyin.",
   "floodLoss": "Tevfik'le on yıl önce bu kayının altında nişanlandılar. Köyden kocasını aramaya geldi.",
   "personality": "Kırılgan görünen ama içi demirden bir kadın. Kocasını sever, ama ondan çok şey saklandığını bilir.",
   "daily": "Köyde dikiş dikerim. Tevfik ayda bir gelirdi. Bu sefer gelmedi, ben geldim.",
   "secret": "Tevfik'in defteri yüzünden hayatlarının tehlikede olduğunu biliyordu ve ondan defteri yakmasını istemişti. Tevfik reddedince evden ayrılmakla tehdit etmişti.",
   "alibi": "Gece yarısı Gülbahar Nine'nin kulübesindeydim. Derman içtim, sabaha kadar oturduk.",
   "motive": "Defter yüzünden hayatlarının mahvolacağından korkuyordu; Tevfik defteri yakmayı reddetmiş, yolu gözü kapalı ölüme yürümüştü.",
   "nervous": "On yıl önce bu kayının altında söz verdik. Ölüm ayırana dek.",
   "guiltyLine": "*Yazmasını avuçlarında sıkar* O defter bizi öldürecekti. Yak dedim, yakmadı. Çamın dibinde son kez yalvardım. Makasım elimdeydi... Ölüm ayırana dek dedik. Ayırdı.",
   "weaponName": "terzi makası",
   "weaponKeywords": [
    "makas",
    "makasi",
    "terzi"
   ],
   "wound": "Boynun yanında iki uçlu, derin bir delici yara.",
   "murderStory": "Melek Hanım, defterin kocasını öldüreceğinden korkuyordu. Ninenin ıhlamurunu içmiş gibi yaptı, nine dalınca gece yarısı kayından geçip Ulu Çam'a çıktı. Tevfik defteri yakmayı son kez reddedince terzi makasını boynuna sapladı. Cesedi tek başına dereye, oradan bataklığa sürüklemek bütün gecesini aldı. Sabah ninenin kapısını çaldığında ağlıyordu; gözyaşları gerçekti.",
   "clues": [
    [
     "Terzi Makası",
     "Melek'in bohçasında, yeni yıkanmış uzun terzi makası. Vida yuvasında kurumuş kan.",
     true,
     true
    ],
    [
     "Tevfik'in Mektubu",
     "Melek'in koynunda saklanan mektup: 'Defteri yakamam Melek. Beş kasabanın hesabı bu. Bitince eve döneceğim.'",
     true,
     false
    ],
    [
     "Yırtık Yeşil Yazma",
     "Melek'in yazması; ucu yırtık, bir parçası eksik.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "604": "Gülbahar Nine bana derman verdi, sabaha kadar yanındaydım.",
    "606": "Selim beni köyden getirdi. İyi çocuk ama yalan söyler.",
    "601": "Rüstem kocamdan korkuyordu. Herkes korkuyordu.",
    "603": "Yusuf beni bu kayına getirdi. Burayı ondan önce ben biliyordum."
   },
   "rounds": [
    [
     [
      "Tevfik'le ne zamandır evlisiniz?",
      "On yıl. Bu kayının altında söz verdik. Harfleri o oydu."
     ],
     [
      "Buraya neden geldin?",
      "Ayda bir eve gelirdi. Bu ay gelmedi. Bir şey olduğunu biliyordum."
     ],
     [
      "Tevfik'in düşmanı var mıydı?",
      "Defteri vardı. Defteri olanın düşmanı çok olur."
     ],
     [
      "Kayına taze bir ok oyulmuş. Sen mi?",
      "Hayır. O Tevfik'in eli. Bana bir işaret bırakmış, Ulu Çam'ı göstermiş."
     ]
    ],
    [
     [
      "Gece yarısı neredeydin?",
      "Gülbahar Nine'nin kulübesindeydim. Derman içtim, sabaha kadar oturduk."
     ],
     [
      "Nine sana ne içirdi?",
      "Ihlamur. Biraz acıydı. Sonrasını pek hatırlamıyorum, uyuklamışım."
     ],
     [
      "Tevfik'ten defteri yakmasını istedin mi?",
      "İstedim. Yalvardım. 'Beş kasabanın hesabı' dedi, yakmadı."
     ],
     [
      "Beş kasaba ne demek?",
      "Bilmiyorum. Sadece bunu söyledi. Ve zarflardan bahsetti."
     ]
    ],
    [
     [
      "Nine gece yarısı kulübede miydi?",
      "Ocağın başındaydı. Fincanları doldurdu, karşımda oturdu."
     ],
     [
      "Makasın neden bohçanda?",
      "Terziyim. Makassız nereye giderim?"
     ],
     [
      "Yazman neden yırtık?",
      "Kayına çıkarken dala takıldı."
     ],
     [
      "Mektupta 'bitince' ne demek?",
      "Bir şeyi bitirecekti. Zarfları gönderiyordu birine. Bir dedektife."
     ]
    ],
    [
     [
      "Zarfları kime gönderiyordu?",
      "*Size uzun uzun bakar* Size mi? Siz misiniz o dedektif?"
     ],
     [
      "Tevfik neden bataklıkta bulundu?",
      "Bilmiyorum. Orası onun hiç gitmediği yer."
     ],
     [
      "Ninenin kulübesinden ayrıldın mı?",
      "Hayır. Yani... uyuklamışım, bilmiyorum."
     ],
     [
      "Defteri kim istiyordu?",
      "Herkes. Ama en çok o defterde adı olanlar."
     ]
    ],
    [
     [
      "Sence katil kim?",
      "Defteri isteyen ama bulamayan. Hâlâ arıyor olmalı."
     ],
     [
      "Defter bulunursa ne olur?",
      "Tevfik'in ölümü boşa gitmemiş olur. Belki."
     ],
     [
      "Tevfik seni seviyor muydu?",
      "Beni defterinden çok sevdiğini söylerdi. Söylerdi."
     ],
     [
      "Son sözün ne?",
      "Onu bulun. Katilini bulun. Sonra... sonra beni eve götürün."
     ]
    ]
   ]
  }
 ],
 "extras": []
};
