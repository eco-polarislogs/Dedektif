// OTOMATİK ÜRETİLDİ — elle düzenlemeyin. Kaynak: scratch/yikikkoy_story/*.json
// Üretmek için: python scratch/build_yikikkoy_story.py
window.YIKIKKOY_STORY = {
 "victim": "Tahsildar Nazif Bey",
 "victimShort": "Nazif Bey",
 "storyIntroText": "Kızıl bir ayın göle kan gibi aktığı bir gece... YIKIKKÖY, 1887.\n\nÜç yıl önce köyün tepesindeki bent bir gece yarısı yarıldı. Göl aşağı mahalleyi uyurken yuttu: yirmi üç cenaze kaldırıldı, altı çocuğun cesedi hiç bulunamadı. Köylüler yıllarca bendin tamiri için para vermişti. Bent hiç tamir edilmedi.\n\nO günden beri köyün yarısı terk edilmiş durumda. Çatısı çökmüş evler, kubbesi delik bir cami, kemerleri yıkılmış bir han... Geride kalanlar her gece göle bakıp ölülerini sayıyor.\n\nBendin parasını yıllarca toplayan Tahsildar Nazif Bey, taşkından sonra sahipsiz kalan evleri, tarlaları, hatta mezarlığı üç kuruşa üzerine geçiriyordu. Kızıl Ay gecesinin sabahında cesedi iskelenin ucunda, yüzü göle dönük halde bulundu.\n\n21 bina, 21 şüpheli. Bu köyde Nazif Bey'e ağlayan tek bir kişi yok. Ama içlerinden biri onu öldürdü. Yıkıntıların ve yasın arasında gerçeği bulmaya hazır mısın?",
 "envelopeText": "Göl kıyısındaki yarı terk edilmiş Yıkıkköy'de, Kızıl Ay gecesi Tahsildar Nazif Bey iskelenin ucunda ölü bulundu. Üç yıl önceki taşkının yası hâlâ dinmemiş bir köy; 21 bina, 21 şüpheli ve göle gömülmüş sırlar sizi bekliyor.",
 "suspects": [
  {
   "id": "mezarlik_bekcisi",
   "npcId": 401,
   "title": "Mezarlık Bekçisi Kulübesi",
   "tag": "MEZARLIK BEKÇİSİ",
   "icon": "fa-solid fa-skull",
   "box": [
    10.7,
    13.4,
    6.0,
    8.5
   ],
   "name": "Mezarlık Bekçisi Kadir",
   "age": 62,
   "gender": "male",
   "role": "Mezarlık Bekçisi",
   "details": "Yamaçtaki eğri mezar taşlarının başında, çatısı çökmek üzere olan taş kulübe.",
   "greeting": "Ölülerin arasında yaşarım evlat. Onlar en azından yalan söylemez.",
   "floodLoss": "Taşkında karısı Zehra ile iki torunu öldü. Torunlarının cesedi hiç bulunamadı.",
   "personality": "Yavaş konuşan, sabırlı, yorgun ve hüzünlü bir ihtiyar. Ölülere saygıyı her şeyin üstünde tutar.",
   "daily": "Sabah mezar taşlarını silerim, öğlen otları yolarım, akşam fenerimi yakıp mezarların arasında dolaşırım. Bu yaşta başka iş öğrenemem.",
   "secret": "Taşkında cesedi bulunamayan altı çocuk için gizlice boş mezarlar kazıp taş dikiyor.",
   "alibi": "Gece boyunca fenerimle mezarlıkta dolaştım, ölülerimin başındaydım.",
   "motive": "Nazif Bey mezarlığın alt yamacını tarla diye tapuya geçirecekti; karımın mezarı pulluk altında kalacaktı.",
   "nervous": "Toprak... toprak her şeyi örter evlat, değil mi?",
   "guiltyLine": "*Kazmanın sapını sıkar, gözleri yaşarır* Pulluk ölülerin üstünden geçecekti evlat... Bir adam buna nasıl seyirci kalır? Ben... ben o gece mezarların başından hiç ayrılmadım.",
   "weaponName": "mezarcı kazması",
   "weaponKeywords": [
    "kazma",
    "kazmasi",
    "mezarci"
   ],
   "wound": "Ensede sivri demir bir uçla açılmış derin delici yara; yaranın içinde mezar toprağı.",
   "relations": {
    "402": "Lütfi Hoca ile taşkından sonra yirmi üç cenazeyi beraber kaldırdık. Ondan daha iyi adam tanımam.",
    "421": "Muhtar İsmet mezarlığın tapusunu Nazif'e verdi. Ölülerimizi sattı, ben onu affetmem.",
    "501": "Deli Dursun mezarların arasında uyur, ben de ona ekmek bırakırım. Deli ama kötü değil.",
    "419": "Hacer her kızıl ay gecesi kızlarının boş mezarına kırmızı bir kilim serer. Yüreği yanık bir kadındır."
   },
   "rounds": [
    [
     [
      "Kaç yıldır bu mezarlığa bakıyorsun?",
      "Otuz bir yıl evlat. Babamdan devraldım bu kulübeyi. O zaman köy kalabalıktı, mezarlık küçüktü. Şimdi tam tersi."
     ],
     [
      "Cinayet gecesi mezarlıkta mıydın?",
      "Her gece buradayım. Kızıl ay doğunca köpekler uludu, ben de feneri yakıp mezarların arasında dolaştım. Gece yarısı yamaçtan iskeleye bir fener indiğini gördüm."
     ],
     [
      "Nazif Bey'i tanır mıydın?",
      "Tanırdım. Mezarlığın alt yamacını tarla diye tapuya geçirmek istiyordu. Bana «ölülerin toprağa ihtiyacı yok» dedi. Aynen böyle dedi evlat."
     ],
     [
      "Taşkında kimi kaybettin?",
      "Karım Zehra'yı ve iki torunumu. Zehra'yı şurada, servinin dibine gömdüm. Torunlarımı göl hiç geri vermedi."
     ]
    ],
    [
     [
      "Gece yarısı yamaçtan kim geçti?",
      "Bir fener gördüm, iskeleye doğru iniyordu. Sallanarak yürüyordu, aceleyle. İmam Hoca'nın feneri değildi, o yürürken feneri hiç sallamaz."
     ],
     [
      "Kazmanın sapındaki çamur nereden?",
      "Mezar kazarım evlat, sapım hep çamurludur. Ama o gece yeni ölü yoktu. Yani... o vakte kadar yoktu."
     ],
     [
      "Mezarlıkta yeni kazılmış bir çukur var, neden?",
      "Onu ben kazdım. Ama içine kimseyi gömmek için değil. Sorma evlat, bir ihtiyarın derdi işte."
     ],
     [
      "Muhtar İsmet hakkında ne düşünüyorsun?",
      "Mezarlığın tapusunu Nazif'e o verdi. Mühürü bastı, gözünü bile kırpmadı. Ölülerimizi bir kâğıt parçasıyla sattı."
     ]
    ],
    [
     [
      "Boş mezarlar kimin için?",
      "*Sesi kısılır* Taşkında altı çocuğun cesedi bulunamadı. İkisi benim torunumdu. Anneleri ağlayacak bir taş bulsun diye boş mezar kazıp taş diktim. Suç mu bu?"
     ],
     [
      "El arabanın tahtasındaki lekeler ne?",
      "Kıyıdan taş taşırım, mezar taşı için. Taş keskindir, elimi keser. Kan da olabilir, pas da. Bu yaşta ellerim hep yaralı."
     ],
     [
      "Defterine çizdiğin harita neyin?",
      "Mezarlığın haritası. Kim nerede yatıyor, hepsini çizdim. Nazif o haritayı istedi, tarla sınırını çizecekti. Vermedim."
     ],
     [
      "Feneri neden söndürüp sakladın?",
      "Söndürmedim, yağı bitti. Sakladım çünkü sabah jandarma her şeyi topluyordu. Fenerimi de alırlarsa gece ölülerime nasıl bakarım?"
     ]
    ],
    [
     [
      "Nazif Bey'i yamaca sen mi çağırdın?",
      "Hayır. O kendi geldi, akşamüstü, adamlarıyla. Kazıkları çaktılar, ipleri gerdiler. Karımın mezarının iki adım önünden ip geçti evlat."
     ],
     [
      "O gece neden mezarlıktan indin?",
      "İnmedim! Yamaçtan inen fener benim değildi. Ben servinin dibinde oturdum, sabaha kadar Zehra'yla konuştum. Deli Dursun gördü beni."
     ],
     [
      "Tapu kâğıdı neden senin kulübende?",
      "Nazif'in adamı kazıkların yanına bırakmıştı. Aldım, yakacaktım. Sonra yakamadım; yakmak da işe yaramazdı, devletin defterinde yazıyor."
     ],
     [
      "Ölülerin için birini öldürür müydün?",
      "*Uzun süre susar* Ölülerim için çok şey yaparım evlat. Ama onların yanına bir katil olarak yatmak istemem. Bunu iyi düşün."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Bu köyde Nazif'i sevmeyen tek kişi bulamazsın. Ama o fenerle yamaçtan inen eli bulursan katili de bulursun."
     ],
     [
      "Torunların için ne dilersin?",
      "Bir gün göl onları kıyıya getirse de yanlarına bir dua okusam. Başka bir şey istemem."
     ],
     [
      "Nazif Bey'in ölümüne üzüldün mü?",
      "Ölüye kötü söylenmez. Ama onu yıkayan olmadı, ağlayan olmadı. İnsan böyle mi ölür? Böyle yaşayınca böyle ölür."
     ],
     [
      "Son sözün nedir Kadir?",
      "Ölülere bekçilik ederim ben, diriye el kaldırmam. Kızıl ay kimi seçtiyse onu arayın, beni değil."
     ]
    ]
   ],
   "murderStory": "Mezarlık Bekçisi Kadir, Nazif Bey'in mezarlığın alt yamacını tarla diye tapuya geçireceğini öğrendiğinde karısının mezarının pulluk altında kalacağını düşündü. Kızıl Ay gecesi Nazif Bey'i «sınır taşlarını göstereceğim» diye yamaca çağırdı. Mezar taşlarının arasında, ölülerinin başında, kazmasının demir ucunu adamın ensesine indirdi. Cesedi önce kazdığı çukura gömmeye kalktı, sonra ölülerinin yanına bir katil yatırmaya gönlü razı olmadı. Gece yarısı bedeni el arabasıyla iskeleye taşıdı ve gölün kenarına bıraktı.",
   "clues": [
    [
     "Çamurlu Kazma",
     "Kulübenin arkasına yaslanmış, ucunda kurumuş kan ve saç teli olan mezarcı kazması.",
     true,
     true
    ],
    [
     "Mezarlık Haritası",
     "Bekçinin defterine çizilmiş, her mezarın yerini ve yeni açılan çukuru gösteren karalama.",
     true,
     false
    ],
    [
     "El Arabası Tahtası",
     "El arabasının tabanından kopmuş, üzerinde koyu lekeler olan tahta.",
     false,
     true
    ],
    [
     "Tarla Tapusu",
     "Nazif Bey'in mührüyle mezarlığın alt yamacını «tarla» diye gösteren tapu kâğıdı.",
     true,
     false
    ],
    [
     "Söndürülmüş Fener",
     "Fitili yeni yanmış, camında kurum ve çamur izi olan bekçi feneri.",
     true,
     false
    ],
    [
     "Çocuk İsimleri Yazılı Taş",
     "Kulübede yontulmayı bekleyen, üzerinde taşkında kaybolan altı çocuğun adı kazılı taş.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Kadir mezarlığı tapuya geçirmek isteyen Nazif Bey'e çok kızgındı amirim. Kazmasına ve yeni kazılmış çukura bakmak lazım.",
   "banter": [
    [
     "hizir",
     "Kadir taşkından sonra her ölüyü kendi elleriyle gömdü. Bu yamaçta onun eli değmemiş mezar yoktur."
    ],
    [
     "cetin",
     "Duygulu bir hikâye Reis. Ama toprak yeni kazılmış amirim, nedenini öğrenelim."
    ]
   ]
  },
  {
   "id": "cami",
   "npcId": 402,
   "title": "Yıkık Cami",
   "tag": "CAMİ",
   "icon": "fa-solid fa-mosque",
   "box": [
    20.0,
    9.3,
    10.0,
    19.5
   ],
   "name": "İmam Lütfi Hoca",
   "gender": "male",
   "age": 70,
   "role": "Köy İmamı",
   "details": "Kubbesi delinmiş, minaresinin şerefesi yıkılmış eski köy camisi.",
   "greeting": "Hoş geldin evladım. Bu delik kubbenin altında hâlâ ezan okunuyor, şükür.",
   "floodLoss": "Taşkın gecesi minareden bağırıp köyü uyandırdı; ama oğlu Yusuf komşuları kurtarmaya giderken boğuldu.",
   "personality": "Yaşlı, yumuşak sesli, merhametli ama inatçı. Yetimlerin hakkı söz konusu olunca sertleşir.",
   "daily": "Beş vakit ezan okurum, çocuklara Kur'an öğretirim, yetimlerin sandığına bakarım. Bir de kubbenin deliğinden giren yağmuru kovayla toplarım.",
   "secret": "Caminin yetim sandığındaki parayı Nazif el koymasın diye minareye sakladı.",
   "alibi": "Yatsıdan sonra mihrabın önünde oğlum Yusuf için Kur'an okudum.",
   "motive": "Nazif Bey yetimlerin sandığına el koyacaktı; taşkında anasız babasız kalan çocukların ekmeği o paraydı.",
   "nervous": "Allah affetsin... yani, Allah hepimizi affetsin evladım.",
   "guiltyLine": "*Tespihi elinden düşer* Yetimin hakkını yiyen bir adam... Allah'ım beni sınadı evladım. Ben... ben o gece minarenin dibinden hiç ayrılmadım, orası doğru.",
   "weaponName": "şerefe taşı",
   "weaponKeywords": [
    "taş",
    "seref",
    "minare"
   ],
   "wound": "Şakakta düzensiz kenarlı bir taşla oluşmuş çökme kırığı; yarada kireç tozu.",
   "relations": {
    "401": "Kadir kardeşimdir. Taşkından sonra yirmi üç cenazeyi beraber yıkadık, beraber gömdük.",
    "404": "Nuriye Hanım yetimlerin defterini tutar, okul masrafını sandıktan veririz. Çok çalışkan bir kızdır.",
    "403": "Saadet Hanım sandığa en çok bağış yapandır. Kocası Rıza Ağa taşkın gecesi bendin başında öldü, Allah rahmet eylesin.",
    "421": "Muhtar İsmet son zamanlarda Nazif'in gölgesi gibiydi. Üzülüyorum, eskiden iyi adamdı."
   },
   "rounds": [
    [
     [
      "Ne zamandır bu köyün imamısınız?",
      "Kırk iki yıldır evladım. Bu köyün yarısının kulağına ezanı ben okudum, yarısının cenaze namazını ben kıldırdım."
     ],
     [
      "Cinayet gecesi camide miydiniz?",
      "Yatsıdan sonra mihrabın önünde oğlum Yusuf için Kur'an okudum. Kubbenin deliğinden kızıl ay içeri bakıyordu, ürperdim."
     ],
     [
      "Nazif Bey camiye gelir miydi?",
      "Gelirdi ama namaza değil. Yetim sandığının defterini istiyordu. «Bu caminin malı artık devletin» dedi."
     ],
     [
      "Taşkın gecesini anlatır mısınız?",
      "Minareye çıktım, «bent yıkılıyor, kaçın!» diye bağırdım. Köyün yarısı uyandı, kurtuldu. Oğlum Yusuf komşunun çocuklarını almaya gitti, dönmedi."
     ]
    ],
    [
     [
      "Yetim sandığında ne kadar para vardı?",
      "Üç yılda toplanan bütün bağışlar. Taşkında anasız babasız kalan on dört çocuğun ekmeği, defteri, kışlık ayakkabısı o paradan çıkar."
     ],
     [
      "Sandığın kilidi neden kırık?",
      "Kırık mı? Ben... evet, kırık. Bunu size ilk kez söylüyorum. Biri zorlamış ama içinde para yoktu."
     ],
     [
      "Cübbende neden is lekesi var?",
      "Kandilleri ben yakarım, is olur. Ama o gece kandil yakmadım, kubbeden yağmur giriyordu. Minarenin merdiveni isli, oradan bulaşmış olmalı."
     ],
     [
      "Nazif Bey ile en son ne konuştunuz?",
      "Akşam namazından sonra kapıda durdu. «Yarın sandığı açarız hoca, ya defteri verirsin ya kapıyı kırarım» dedi. Sakalıma baktı ve güldü."
     ]
    ],
    [
     [
      "Sandığın parası nerede?",
      "*Derin bir nefes alır* Minarede. Merdiven boşluğuna sakladım. Nazif o parayı alacaktı evladım, yetimlerin hakkını yiyecekti. Ben de sakladım."
     ],
     [
      "Minarenin dibindeki kanlı taş ne?",
      "Şerefe yıkıldığından beri taşlar dibe saçılmış. Kan mı? Bilmiyorum evladım. Sabah orada bir kedi yaralı yatıyordu."
     ],
     [
      "Minareye o gece kim çıktı?",
      "Ben çıktım, sabah ezanı için. Ama merdivende ıslak ayak izleri vardı, benden önce biri çıkmış. Kim bilmiyorum."
     ],
     [
      "Oğlunuzun ölümünden kimi sorumlu tutuyorsunuz?",
      "Bendi tamir ettirmeyen eli. Köylü yıllarca bent parası verdi, o parayı Nazif topladı. Bent tamir edilmedi. Gerisini siz düşünün."
     ]
    ],
    [
     [
      "Nazif Bey'e karşı öfkeniz var mıydı?",
      "Öfke kalpte bir kor gibidir evladım. Üç yıldır o koru söndürmek için dua ediyorum. Söndürebildim mi bilmiyorum."
     ],
     [
      "Parayı saklamak hırsızlık değil mi?",
      "Yetimin malını yetime saklamak hırsızlık mı? Bir gün devlet sorarsa hesabını veririm. Kuruşu kuruşuna defterde yazılı."
     ],
     [
      "Gece yarısı minarenin dibinde ne yaptınız?",
      "Minarenin dibinde değil, mihrabın önündeydim. Ama gece yarısı dışarıdan bir kavga sesi duydum gibi geldi. Rüzgâr da olabilir."
     ],
     [
      "Muhtar İsmet ile Nazif arasında ne vardı?",
      "Bir şeyler pişiriyorlardı. Taşkından sonra boşalan evlerin listesini beraber yazdılar. Ölülerin evini satacaklardı evladım."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Ben kimseyi göstermem evladım, günaha girerim. Ama bu köyde taşkında kimseyi kaybetmemiş kimse yok. Herkesin yüreğinde bir yara var."
     ],
     [
      "Katil için dua eder misiniz?",
      "Ederim. Hem maktul için hem katil için. İkisi de bu köyün evladı. Biri öldü, biri her gece ölecek."
     ],
     [
      "Yusuf'u en son ne zaman gördünüz?",
      "Kapıda. «Baba, Gülsüm'ün çocukları evde» dedi ve koştu. Arkasından bağırdım, duymadı. O sesi her gece duyarım."
     ],
     [
      "Son sözünüz nedir Lütfi Hoca?",
      "Yetimin hakkını korudum, kimsenin canına kıymadım. Allah şahidimdir, katil bu mihrabın önünden geçmedi."
     ]
    ]
   ],
   "murderStory": "İmam Lütfi Hoca, Nazif Bey'in yetim sandığına el koyup taşkında anasız babasız kalan çocukları aç bırakacağını biliyordu. Kızıl Ay gecesi Nazif Bey sandığı almaya camiye geldiğinde Lütfi Hoca onu minarenin dibinde karşıladı. Tartışma büyüdü; Nazif Bey oğlu Yusuf için «zaten boğulacak adamdı» deyince yaşlı imam kendini kaybetti. Yıkık şerefeden düşmüş ağır bir taşı adamın şakağına vurdu. Cesedi sabaha karşı iskeleye taşıyıp göl kıyısına bıraktı, sonra sabah ezanını her zamankinden titrek bir sesle okudu.",
   "clues": [
    [
     "Kanlı Şerefe Taşı",
     "Minarenin dibinde, bir köşesinde kurumuş kan olan kırık şerefe taşı.",
     true,
     true
    ],
    [
     "Kırık Sandık Kilidi",
     "Mihrabın arkasındaki yetim sandığından sökülmüş, zorlanmış pirinç kilit.",
     true,
     false
    ],
    [
     "İsli Cübbe Parçası",
     "Minare merdiveninde takılı kalmış, isli ve yırtık cübbe kumaşı.",
     false,
     true
    ],
    [
     "Yetim Sandığı Defteri",
     "On dört yetimin adı ve her kuruşun nereye gittiği yazılı defter; son sayfada Nazif'in eliyle «el konulacak».",
     true,
     false
    ],
    [
     "Minareye Saklanmış Kese",
     "Minarenin merdiven boşluğuna sıkıştırılmış, içinde altın ve gümüş para olan deri kese.",
     true,
     false
    ],
    [
     "Yusuf'un Tespihi",
     "Mihrabın önünde bırakılmış, imamın taşkında ölen oğluna ait çam ağacından tespih.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Lütfi Hoca yetim sandığı için çok endişeliydi amirim. Sandıkta ne kaldığını sorun.",
   "banter": [
    [
     "hizir",
     "Bu kubbe Büyük Taşkın gecesi çatladı. Hoca o gece minareden bağırmasa köyün yarısı ölürdü."
    ],
    [
     "cetin",
     "Kahraman bir ihtiyar Reis. Ama minarenin dibindeki taşlara bakmamız lazım amirim."
    ]
   ]
  },
  {
   "id": "aga_konagi",
   "npcId": 403,
   "title": "Ağa Konağı",
   "tag": "AĞA KONAĞI",
   "icon": "fa-solid fa-landmark",
   "box": [
    37.5,
    19.0,
    14.3,
    15.5
   ],
   "name": "Saadet Hanım",
   "age": 58,
   "gender": "female",
   "role": "Ağanın Dul Karısı",
   "details": "Çatısı yer yer çökmüş, yalnızca birkaç penceresinde hâlâ lamba yanan iki katlı ahşap konak.",
   "greeting": "Kocam ölünce bu konak da benimle birlikte yaşlandı. Buyurun, ama çamurla girmeyin halıya.",
   "floodLoss": "Kocası Rıza Ağa taşkın gecesi bendin başındaydı; bendi kum torbalarıyla tutmaya çalışırken suya kapıldı.",
   "personality": "Mağrur, ölçülü konuşan, acısını kibrinin altına saklayan bir hanımefendi.",
   "daily": "Konağın kalan odalarını ben temizlerim artık, hizmetçi kalmadı. Akşamları kocamın mektuplarını okurum. Bir de köyün dul kadınlarına kışlık yollarım, kimse bilmez.",
   "secret": "Nazif'in elindeki borç senetlerini şömineye atıp yaktı; kocasının bent parasının nereye gittiğini yazdığı mektubu saklıyor.",
   "alibi": "Konakta lambaları kendim söndürdüm, yattım. Hizmetçim yok ki şahitlik etsin.",
   "motive": "Nazif Bey sahte senetlerle konağımı elimden alacaktı, beni kocamın borcuyla sokağa atacaktı.",
   "nervous": "Halıdaki leke şaraptır, şarap!",
   "guiltyLine": "*Mendilini parmaklarında büker* Kocamın evinde, kocamın halısının üstünde o adamın ayakkabıları... Neyse. Ben o gece hiç misafir kabul etmedim, söyledim size.",
   "weaponName": "gümüş şamdan",
   "weaponKeywords": [
    "şamdan",
    "samdan",
    "gumus"
   ],
   "wound": "Başın arkasında oval, metal kaideli bir cisimle oluşmuş darbe; yarada gümüş parlatıcısı.",
   "relations": {
    "419": "Hacer bana ipek bir şal dokudu. O şalı geçen hafta kaybettim, hâlâ bulamadım.",
    "414": "Nadide mektuplarımı okur, bilirim. Köyde sır tutan tek kişi o değil ama en meraklısı o.",
    "402": "Lütfi Hoca kocamın cenaze namazını kıldırdı; cesedi olmadan, boş tabuta. Ona minnettarım.",
    "421": "İsmet kocamın sofrasında büyüdü. Şimdi Nazif'in yanında duruyor. Ekmek böyle mi ödenir?"
   },
   "rounds": [
    [
     [
      "Bu konakta ne zamandır yaşıyorsunuz?",
      "Gelin geldiğimden beri, otuz sekiz yıl. Kocam Rıza bu konağı babasından aldı. Taşkından önce on iki odası doluydu, şimdi üç odada yaşıyorum."
     ],
     [
      "Cinayet gecesi konakta mıydınız?",
      "Elbette. Lambaları kendim söndürdüm. Saat ikiye doğru bahçe kapısının gıcırdadığını duydum, ama dışarı çıkmadım."
     ],
     [
      "Nazif Bey'le ne ilişkiniz vardı?",
      "Kocamın borç senetleri onun elindeymiş. Konağı satıp borcu ödememi istiyordu. Kibar bir dille konuştu ama tehditti."
     ],
     [
      "Kocanızı nasıl kaybettiniz?",
      "Taşkın gecesi bendin başındaydı. Köyün erkekleriyle kum torbası taşıdılar. Bent yarıldığında en öndeydi. Cesedini göl vermedi."
     ]
    ],
    [
     [
      "Bahçe kapısından kim geçti?",
      "Pencereden baktım. İri bir gölge iskeleye doğru gidiyordu, sırtında bir şey taşıyordu galiba. Çuval gibi, ağır bir şey."
     ],
     [
      "Gümüş şamdanınız nerede?",
      "Şamdan mı? Salondaydı... Yerinden oynamıştır herhalde, hizmetçi yok ki toplasın. Neden soruyorsunuz?"
     ],
     [
      "Kocanızın gerçekten borcu var mıydı?",
      "Kocam ömründe kimseye borçlanmadı. O senetlerin altındaki imza onun imzası değil, ben otuz sekiz yıl o imzayı gördüm."
     ],
     [
      "Hacer'in dokuduğu şal sizin mi?",
      "Benim. Geçen hafta kahverengi ipek bir şal. Bahçede kurusun diye asmıştım, sabah yoktu. Kim aldı bilmiyorum."
     ]
    ],
    [
     [
      "Senetler neden şöminede yanmış?",
      "O senetler sahteydi! Nazif bir gün masada unuttu, ben de ateşe attım. Yakmak suç mu? Öldürmek suç, yakmak değil."
     ],
     [
      "Halıdaki leke ne?",
      "Şarap. Kocamın eski şaraplarından birini açtım, yalnız içtim, döküldü. Bir dulun yalnız şarap içmesi de mi suç?"
     ],
     [
      "Arabacınız neden köyden kaçtı?",
      "Kaçmadı, ben gönderdim. Maaşını ödeyemiyordum. Bir pusula yazdım, «gece git, sabah kimseye görünme» dedim. Utancımdan."
     ],
     [
      "Kocanızın bent hakkında yazdığı bir şey var mı?",
      "*Sesi titrer* Var. Ölmeden bir ay önce kasabaya yazdığı mektubun kopyası. «Bent parası toplandı ama bent tamir edilmedi, para Nazif'te» diye yazmış. Kimse cevap vermedi."
     ]
    ],
    [
     [
      "Nazif'i o gece konağa davet ettiniz mi?",
      "Hayır! Bir hanımefendi gece yarısı bir erkeği evine çağırmaz. Kapım o gece kimseye açılmadı."
     ],
     [
      "Kocanızın mektubunu neden kimseye göstermediniz?",
      "Gösterdim! Muhtar İsmet'e gösterdim. «Hanımım bunu kimse okumasın» dedi ve mektubu elimden almak istedi. Vermedim."
     ],
     [
      "Nazif'in ölümünden sonra konak sizde mi kalacak?",
      "Kalacak. Bunu bana sebep diye mi söylüyorsunuz? Konağı kurtarmak için adam öldürecek olsam üç yıl beklemezdim."
     ],
     [
      "Şamdanın kaidesindeki leke ne?",
      "*Bir an susar* Bilmiyorum. Şamdanla mumları ben yakarım, ben söndürürüm. Lekeyi kimin bıraktığını ben bilemem."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "O gölgeyi bulun. Gölün yolunu iyi bilen, iri biriydi. Bu köyde gece iskeleye gözü kapalı inebilecek birkaç kişi var."
     ],
     [
      "Kocanız yaşasaydı ne yapardı?",
      "Nazif'i köye sokmazdı. Rıza öfkeliydi ama adildi. Bu köy onunla ayaktaydı, onunla birlikte yıkıldı."
     ],
     [
      "Hiç pişmanlığınız var mı?",
      "Taşkın gecesi Rıza'ya «gitme» demediğim için pişmanım. Başka hiçbir şey için değil."
     ],
     [
      "Son sözünüz nedir Saadet Hanım?",
      "Ben bir ağa dulu olabilirim ama elimi kana bulamam. Konağımın kapısını çalmadan önce iskeleye giden ayak izlerine bakın."
     ]
    ]
   ],
   "murderStory": "Saadet Hanım, Nazif Bey'in sahte senetlerle konağı elinden alacağını ve kocasının bent parasını cebine atan adamın şimdi onun evine de göz diktiğini anlamıştı. Kızıl Ay gecesi onu «senetleri konuşmak» için konağa davet etti, kocasının sakladığı en eski şarabı ikram etti. Nazif Bey senetleri masaya yayıp Rıza Ağa'nın ölümüyle alay edince Saadet Hanım ağır gümüş şamdanı kaldırıp başına indirdi. Senetleri şöminede yaktı, kanı halıdan silmek için bütün gece uğraştı. Cesedi eski arabacısına para vererek iskeleye taşıttı; arabacının o sabah köyden gitmesi de bu yüzdendi.",
   "clues": [
    [
     "Gümüş Şamdan",
     "Salondaki konsolun arkasına itilmiş, kaidesinde kan izi olan ağır gümüş şamdan.",
     true,
     true
    ],
    [
     "Arabacıya Yazılmış Pusula",
     "«Gece işin bitince köyden git, sabah kimseye görünme» yazan, imzasız bir not.",
     true,
     false
    ],
    [
     "Ovulmuş Halı Lekesi",
     "Salon halısında sabunla ovulmuş ama tamamen çıkmamış koyu leke.",
     false,
     true
    ],
    [
     "Şöminede Yarım Yanmış Senet",
     "Külün altında kalmış, Nazif Bey'in mührü ve Rıza Ağa'nın taklit imzası okunan senet parçası.",
     true,
     false
    ],
    [
     "Eski Şarap Şişesi",
     "Yarısı içilmiş, mantarı yeniden takılmış ve iki kadeh izi olan eski şarap şişesi.",
     true,
     false
    ],
    [
     "Rıza Ağa'nın Mektubu",
     "«Bent parası toplandı ama bent tamir edilmedi» diye yazan, cevapsız kalmış mektubun kopyası.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Saadet Hanım'ın konağı Nazif'in senetleriyle elinden gidecekti amirim. Şöminede neler yandığına bakın.",
   "banter": [
    [
     "hizir",
     "Rıza Ağa taşkın gecesi bendin başında en önde duruyordu. Saadet Hanım o günden beri siyah giyer."
    ],
    [
     "cetin",
     "Yas tutan bir dul Reis. Ama gümüş eşyalara dikkat edin amirim, bir şamdan eksik görünüyor."
    ]
   ]
  },
  {
   "id": "mektep",
   "npcId": 404,
   "title": "Mektep",
   "tag": "MEKTEP",
   "icon": "fa-solid fa-book-open",
   "box": [
    53.1,
    27.8,
    8.6,
    12.0
   ],
   "name": "Öğretmen Nuriye Hanım",
   "age": 34,
   "gender": "female",
   "role": "Köy Öğretmeni",
   "details": "Taşkından sonra çocukların çoğu gidince boşalan, kırık tahta sıralı köy okulu.",
   "greeting": "Sessiz olun lütfen, çocuklar harf yazıyor... Gerçi artık sadece yedi öğrencim kaldı.",
   "floodLoss": "Okulun otuz öğrencisinden dokuzu taşkında öldü. Yoklama defterinde adlarını hâlâ siliyor değil.",
   "personality": "Genç, düzenli, çocuklara çok düşkün, ürkek ama gerektiğinde cesur bir öğretmen.",
   "daily": "Sabah sekizde zili çalarım, yedi çocuğa harf, hesap, biraz da coğrafya öğretirim. Akşam defterleri okurum. Bazen yoklamada ölen çocukların adlarını da okurum, alışkanlık.",
   "secret": "Öğretmenlik diploması yok; okumayı ve yazmayı babasından öğrendi. Nazif bunu bilip okulu kapattıracaktı.",
   "alibi": "Okulda geç saate kadar lamba ışığında çocukların defterlerini okudum, sonra eve gittim.",
   "motive": "Nazif Bey diplomam olmadığını kasabaya yazıp okulu kapattıracak, bahçesini de satacaktı.",
   "nervous": "Mürekkep... her yerde mürekkep var, okuldayız!",
   "guiltyLine": "*Elleri titrer, defteri kapatır* Yedi çocuk... yedi çocuk sokakta kalacaktı. Lütfen başka bir şey sorun, ben o gece defter okuyordum, sadece defter.",
   "weaponName": "kalemtıraş",
   "weaponKeywords": [
    "kalemtıraş",
    "kalemtras",
    "kalem"
   ],
   "wound": "Mide içeriğinde afyon; boğazda ince, keskin bir ağızla açılmış kesik; yarada mürekkep.",
   "relations": {
    "502": "Leyla en zeki öğrencimdir. Ablası Fatma taşkında öldü, Leyla onun sırasına oturur.",
    "416": "Şükrüye Teyze bana uykusuzluk için ıhlamur ve haşhaş verir. Taşkından beri uyuyamıyorum.",
    "402": "Lütfi Hoca yetimlerin okul masrafını sandıktan verir. O olmasa okul çoktan kapanırdı.",
    "418": "Kevser'in kızı Elif benim yardımcımdı, küçüklere harf öğretirdi. Nazif onu şehre götürecekmiş."
   },
   "rounds": [
    [
     [
      "Kaç yıldır öğretmenlik yapıyorsunuz?",
      "On iki yıl. Babam da bu köyün öğretmeniydi. O ölünce okulu ben açık tuttum, kimse yerine gelmedi."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Okulda geç saate kadar lamba ışığında defter okudum. Sonra eve gittim, yağmur başlamıştı. Saat on ikiyi geçiyordu."
     ],
     [
      "Nazif Bey okula neden geldi?",
      "Okulun bahçesini satın alacaktı. «Yedi çocuk için okul mu olur» diye güldü. Çocukların önünde güldü."
     ],
     [
      "Taşkında okuldan kimi kaybettiniz?",
      "Dokuz öğrencimi. En küçüğü yedi yaşındaydı, adı Mehmet'ti. Yoklama defterinde adları hâlâ duruyor. Silemiyorum."
     ]
    ],
    [
     [
      "Çocuklar o gece bir şey gördü mü?",
      "Leyla iskelede kızıl bir ışık gördüğünü söyledi. Fener değil, daha alçaktaymış, bir lamba gibi. Çocuk ama yalan söylemez."
     ],
     [
      "Mürekkep neden yere dökülmüş?",
      "Ben dökmedim. Sabah geldiğimde mürekkep yerdeydi, kalemtıraşım da yoktu. Biri gece okula girmiş olmalı."
     ],
     [
      "Masadaki ıhlamur fincanı kimin?",
      "Benim. Şükrüye Teyze'nin otlarıyla ıhlamur yaparım, uyuyabilmek için. Taşkından beri gözüme uyku girmiyor."
     ],
     [
      "Çocukların oyun arabası neden çamurlu?",
      "Çocuklar her teneffüste göl kıyısına koşar, yasak olduğu halde. Ama o araba akşam sınıftaydı, sabah çamurluydu."
     ]
    ],
    [
     [
      "Nazif Bey'e mektup yazmışsınız, neden?",
      "Benim bir sırrımı biliyordu. Mektupta yalvardım, o kadar. «Okulu kapatmayın, ne isterseniz veririm» dedim. Yalvarmak suç değil."
     ],
     [
      "Sırrınız neydi?",
      "*Gözlerini indirir* Diplomam yok. Okumayı yazmayı babamdan öğrendim. Hiçbir okul bitirmedim. Nazif bunu kasabaya yazacaktı, okul kapanacaktı."
     ],
     [
      "Sıradaki koyu leke ne?",
      "Mürekkep. Çocuklar her gün döker. Kırmızı mürekkep de var, ben düzeltme yaparım onunla."
     ],
     [
      "Fincanın dibindeki tortu ne?",
      "Haşhaş. Şükrüye Teyze uyku için az bir şey verir. Ben tek başıma içtim, kimseye ikram etmedim."
     ]
    ],
    [
     [
      "Nazif'i gece okula çağırdınız mı?",
      "Hayır! Mektubu kapısına bıraktım, cevap gelmedi. Bir daha da yüzünü görmek istemedim."
     ],
     [
      "Kalemtıraşınız nerede?",
      "Bilmiyorum, kayboldu. Tahtanın altına düşmüş olabilir, orada bir çatlak var. Hep oraya bir şeyler düşer."
     ],
     [
      "Diploma meselesi için adam öldürür müydünüz?",
      "Ben çocukları korumak için her şeyi yaparım. Ama çocuklara yanlışı doğruyu öğreten biri katil olamaz. Olmamalı."
     ],
     [
      "Okul kapansa ne olurdu?",
      "Yedi çocuk tarlaya, ahıra, şehirde hizmetçiliğe giderdi. Ölen dokuzu için yaşayan yedisini okutmaya söz verdim kendime."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Bilmiyorum. Ama Leyla'nın gördüğü alçak kızıl ışığı arayın. İskelede lamba taşıyan birini."
     ],
     [
      "Çocuklar Nazif'in ölümünü duydu mu?",
      "Duydular. Biri sordu: «Öğretmenim, şimdi okul açık kalacak mı?» Ne diyeceğimi bilemedim."
     ],
     [
      "Ölen öğrencileriniz için ne yapıyorsunuz?",
      "Her kızıl ay gecesi adlarını kâğıt fenerlere yazıp göle bırakıyoruz. Bu sene Nazif yasaklamıştı ama yine bıraktık."
     ],
     [
      "Son sözünüz nedir Nuriye Hanım?",
      "Ben çocuklara harf öğretirim. Katili bulmak istiyorsanız harfleri değil, ayak izlerini okuyun."
     ]
    ]
   ],
   "murderStory": "Öğretmen Nuriye Hanım, Nazif Bey'in diploması olmadığını kasabaya yazıp okulu kapattıracağını ve yedi çocuğun okumadan kalacağını biliyordu. Kızıl Ay gecesi Nazif Bey'den «son bir kez konuşmak» istedi. Okulun karanlığında adama içine fazla haşhaş kattığı bir fincan ıhlamur verdi. Nazif Bey uyuşup sıraya yığıldığında kalemtıraşın keskin ağzıyla boğazını kesti; mürekkep hokkası devrildi, kanla karıştı. Cesedi gece yarısı çocukların oyun arabasıyla iskeleye kadar sürükledi.",
   "clues": [
    [
     "Kanlı Kalemtıraş",
     "Kara tahtanın altındaki çatlağa düşmüş, ağzında kurumuş kan olan kalemtıraş.",
     true,
     true
    ],
    [
     "Haşhaş Tortulu Fincan",
     "Dibinde acı kokulu kahverengi tortu kalmış ıhlamur fincanı.",
     true,
     false
    ],
    [
     "Mürekkep ve Kan Lekesi",
     "Tahta sıranın üzerinde mürekkeple karışmış koyu kırmızı leke.",
     false,
     true
    ],
    [
     "Yalvaran Mektup",
     "Nuriye Hanım'ın el yazısıyla «okulu kapatmayın, ne isterseniz veririm» yazan mektup.",
     true,
     false
    ],
    [
     "Çocuk Oyun Arabası",
     "Tekerleklerinde göl kıyısı çamuru olan küçük tahta oyun arabası.",
     true,
     false
    ],
    [
     "Eski Yoklama Defteri",
     "Taşkında ölen dokuz çocuğun adının hâlâ silinmediği okul yoklama defteri.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 3,
   "tip": "Nuriye Hanım Nazif Bey'e yalvaran bir mektup yazmış amirim. Okulda iz kalmıştır.",
   "banter": [
    [
     "hizir",
     "Bu okulda bir zamanlar otuz çocuk okurdu. Taşkından sonra yedi tane kaldı."
    ],
    [
     "cetin",
     "Boş sıralar çok şey anlatır amirim. Tahtanın altına bakalım."
    ]
   ]
  },
  {
   "id": "gol_feneri",
   "npcId": 405,
   "title": "Göl Feneri",
   "tag": "GÖL FENERİ",
   "icon": "fa-solid fa-tower-observation",
   "box": [
    64.0,
    9.7,
    5.2,
    22.7
   ],
   "name": "Fenerci Bahri",
   "age": 49,
   "gender": "male",
   "role": "Fener Bekçisi",
   "details": "Gölün kayalık burnunda yükselen, camları kırık eski taş fener kulesi.",
   "greeting": "Bu fener yirmi yıldır yanar amirim. Kızıl Ay gecesi de yandı... çoğu zaman.",
   "floodLoss": "Taşkın gecesi kardeşi Rıfat kayıkla insan kurtarmaya çıktı; fener yandığı halde dönüş yolunu bulamadı ve boğuldu.",
   "personality": "Az konuşan, içine kapanık, suçluluk duygusuyla yaşayan, içkiye düşkün bir adam.",
   "daily": "Akşam fitili değiştiririm, camları silerim, gece boyunca yağ eklerim. Gündüz uyurum. Bir de kardeşimin kayığını boyarım, kimse kullanmaz ama boyarım.",
   "secret": "O gece kapısına bırakılan bir kese para karşılığında feneri yarım saat söndürdü.",
   "alibi": "Fenerin başındaydım, yirmi yıldır olduğu gibi.",
   "motive": "Nazif Bey feneri masraf diye kapatacak, beni yirmi yıl sonra aç bırakacaktı.",
   "nervous": "Fener... fener yarım saat söndü, fitil bitti dedim ya!",
   "guiltyLine": "*Şişeye uzanır, sonra elini geri çeker* Karanlık... karanlık her şeyi örtüyor amirim. Fitil bitti dedim. Bitti işte.",
   "weaponName": "fener halatı",
   "weaponKeywords": [
    "halat",
    "ip",
    "fener ipi"
   ],
   "wound": "Boyunda kalın kenevir halata uyan yatay ip izi; deride kıl lifleri.",
   "relations": {
    "407": "Gülizar'ın kocası Selim, kardeşim Rıfat'la aynı gece öldü. İkimiz de aynı göle bakarız, konuşmayız.",
    "501": "Deli Dursun fenerin altında yüksek sesle sayı sayar. Kimse inanmaz ama her şeyi görür o.",
    "413": "Sabri'nin kahvehanesinde içerim. Bana veresiye rakı verir, bir tek o."
   },
   "rounds": [
    [
     [
      "Kaç yıldır fener bekçisisin?",
      "Yirmi yıl. Gölde mavna dolaşırken bu fener altın gibiydi. Şimdi gölde bir tek Hızır Reis'in kayığı var."
     ],
     [
      "Cinayet gecesi fener yanıyor muydu?",
      "Yanıyordu. Ama gece yarısından sonra yarım saat söndü. Fitil bitti dedim, öyle dedim."
     ],
     [
      "Fenerin tepesinden ne gördün?",
      "İskeleye doğru bir kayık süzüldü, kürek sesi yoktu. Kayıkhane tarafından geliyordu, sonra karanlıkta kayboldu."
     ],
     [
      "Taşkın gecesi neler oldu?",
      "Kardeşim Rıfat kayıkla insan toplamaya çıktı. Fener yanıyordu, en parlak haliyle yanıyordu. Yine de dönmedi. Ben hâlâ fitili kısık bıraktım mı diye düşünürüm."
     ]
    ],
    [
     [
      "Nazif Bey feneri neden kapatmak istiyordu?",
      "Göle artık mavna uğramıyor dedi, fener masraf dedi. Benim yirmi yıllık maaşımı kesecekti. Fenersiz göl, mezarsız ölü gibidir."
     ],
     [
      "Halatın ucu neden kesik?",
      "Fener kulesinin halatı eskidir, kopar... Kesik mi? Bıçakla mı kesilmiş, öyle mi diyorsunuz? Ben kesmedim."
     ],
     [
      "Seyir defterine o gece ne yazdın?",
      "Saat saat yazarım. O gecenin sayfasında... bir satırın üstünü çizdim. Yanlış yazmıştım."
     ],
     [
      "Kayalıkta kan var, nereden?",
      "Kayalara martılar ölü balık bırakır, kan da olur. Ama yağmurda silinmeyen kan... bilmiyorum amirim."
     ]
    ],
    [
     [
      "Feneri neden söndürdün?",
      "*Başını eğer* Tamam. Ben söndürdüm. Biri kapıya bir kese bıraktı, içinde para ve bir not: «Gece yarısı yarım saat karanlık.» Yirmi kuruş. Kim olduğunu görmedim."
     ],
     [
      "Kesedeki parayı ne yaptın?",
      "Sabri'ye rakı borcumu ödedim. Kalanı duruyor. Kirli para, harcayamıyorum."
     ],
     [
      "Kese kimin olabilir?",
      "Kaba bez, köyde herkeste var. Ama notun yazısı düzgündü, okumuş birinin yazısıydı."
     ],
     [
      "Karanlıkta iskelede ne oldu?",
      "Göremedim, karanlıktı. Sadece bir şeyin suya sürtünme sesi geldi. Sonra feneri yaktım, iskele boştu. Sabah ceset oradaydı."
     ]
    ],
    [
     [
      "Nazif'i fenere sen mi çağırdın?",
      "Hayır. O fenere hiç gelmedi, yüz basamak tırmanacak adam değildi. Benimle konuşmak için adamını yolladı."
     ],
     [
      "Yarım saatlik karanlık neyin içindi?",
      "Bilmiyorum diyorum! Belki biri gölden kaçak mal geçirecekti, öyle düşündüm. Cinayet olacağını bilsem yakardım, yemin ederim."
     ],
     [
      "Rakı içip feneri unuttuğun oluyor mu?",
      "*Öfkelenir* Yirmi yılda bir gece bile sönmedi. Bu gece hariç. Kardeşim öldüğü geceden beri bir gece bile."
     ],
     [
      "Halatın lifleri neden ceset boynunda?",
      "Bu köyde her kayıkçının, her ambarcının halatı aynıdır. Kenevir halat. Benim halatım değil o."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "O keseyi bırakan eli bulun. Karanlığı satın alan, karanlıkta ne yapacağını biliyordu."
     ],
     [
      "Kardeşin için ne yaptın?",
      "Her gece fenerin en üst basamağında oturup göle bakarım. Belki bir gün yanlış yöne döndüğünü anlarım."
     ],
     [
      "Fener kapansa ne yapacaktın?",
      "Bilmiyorum. Belki gölde kayık çekerdim. Belki de göl beni de alırdı. Fark etmezdi."
     ],
     [
      "Son sözün nedir Bahri?",
      "Karanlığı sattım amirim, canı satmadım. O keseyi bırakan elin sahibini bulun."
     ]
    ]
   ],
   "murderStory": "Fenerci Bahri, Nazif Bey'in feneri kapatıp onu aç bırakacağını öğrendiğinde fenerin tepesinde bütün gece düşündü; kardeşinin ölümünden sonra ona kalan tek şey bu ışıktı. Kızıl Ay gecesi Nazif Bey'i iskelede bekledi ve feneri kendi eliyle yarım saat söndürdü. Karanlıkta adamın boynuna fener halatını doladı ve sıktı. Sonra halatı kesip cesedi iskelenin ucuna bıraktı. Fener yeniden yandığında kesik halatın ucu hâlâ elindeydi; kapısına bırakılmış kese hikâyesini de sabah kendisi uydurdu.",
   "clues": [
    [
     "Kesik Fener Halatı",
     "Fener merdiveninde, ucu bıçakla kesilmiş ve kıl lifleri takılı kalın halat.",
     true,
     true
    ],
    [
     "Yarım Kalmış Fitil",
     "Bitmemiş olmasına rağmen söndürülmüş, ucu ıslatılmış fener fitili.",
     true,
     false
    ],
    [
     "Kayalıktaki Kan Damlası",
     "Fenerin dibindeki kayalarda yağmura rağmen silinmemiş kan damlaları.",
     false,
     true
    ],
    [
     "Para Kesesi ve Not",
     "Fenerin kapısına bırakılmış, içinde yirmi kuruş ve «yarım saat karanlık» yazan not olan bez kese.",
     true,
     false
    ],
    [
     "Fener Seyir Defteri",
     "O gecenin sayfasında «00:40 - 01:10 fener söndü» yazan ve üstü çizilmiş kayıt.",
     true,
     false
    ],
    [
     "Rıfat'ın Boyalı Küreği",
     "Fenerin dibinde her yıl yeniden boyanan, taşkında ölen kardeşe ait kürek.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 4,
   "tip": "Fener o gece yarım saat söndü amirim. Bahri'nin seyir defterine bakmamız lazım.",
   "banter": [
    [
     "hizir",
     "Bu fener gölde kaybolanların tek umududur. Rıfat'ı kurtaramadı ama beni çok kez eve döndürdü."
    ],
    [
     "cetin",
     "Ama o gece karanlık kaldı Reis. Karanlıktan faydalanan biri vardı."
    ]
   ]
  },
  {
   "id": "iskele_ambari",
   "npcId": 406,
   "title": "İskele Ambarı",
   "tag": "İSKELE AMBARI",
   "icon": "fa-solid fa-warehouse",
   "box": [
    81.8,
    29.2,
    8.3,
    10.6
   ],
   "name": "Ambarcı Hüsnü",
   "age": 45,
   "gender": "male",
   "role": "İskele Ambarcısı",
   "details": "Uzun ahşap iskelenin ucunda, tahtaları çürümüş tahıl ambarı.",
   "greeting": "Ambar boş amirim, buğday bile çürüdü. Ama ceset tam önümde bulundu, ondan kaçamam.",
   "floodLoss": "Taşkında annesi aşağı mahalledeki evinde kaldı. Hüsnü kayığa yetişemedi.",
   "personality": "İri yarı, kaba görünüşlü ama yufka yürekli; telaşlı ve çok konuşan bir adam.",
   "daily": "Sabah ambarı açarım, çuvalları sayarım, fareleri kovalarım. Eskiden günde on mavna yüklerdik. Şimdi ayda bir araba gelirse şükrederim.",
   "secret": "Ambardaki otuz çuval vergi buğdayını gizlice satıp parasını taşkından sonra aç kalan ailelere dağıttı.",
   "alibi": "Ambarı kilitleyip eve gittim, sabah ezanında gelip cesedi ben buldum.",
   "motive": "Eksik otuz çuval yüzünden Nazif Bey beni hapse attıracaktı.",
   "nervous": "Çuvallar... otuz çuval, sadece otuz çuval!",
   "guiltyLine": "*Terini siler, sesi yükselir* Ben bulduğumu söyledim! Sabah ezanında! Bir adam bir cesedi iki kere bulamaz ya, değil mi amirim?",
   "weaponName": "çuval kancası",
   "weaponKeywords": [
    "kanca",
    "cuval"
   ],
   "wound": "Göğüste kıvrık, sivri demir bir aletle açılmış delici yara; yarada buğday kabuğu.",
   "relations": {
    "421": "Ambarın öteki anahtarı Muhtar İsmet'te. Gece o anahtarla kim girdiyse kilidi kırmadan açtı.",
    "408": "Şaban'ın torunu aç kalmasın diye ona ayda bir çuval verdim. Kimseye söylemeyin.",
    "418": "Kevser'in fırınına un ben veririm, yarı fiyatına. O da köyün ekmeğini çıkarır."
   },
   "rounds": [
    [
     [
      "Bu ambarda kaç yıldır çalışıyorsun?",
      "On yedi yıl. Babam da hamaldı bu iskelede. Eskiden mavnalar sıra beklerdi, şimdi iskeleye martıdan başka uğrayan yok."
     ],
     [
      "Cesedi ilk kim buldu?",
      "Ben buldum. Sabah ezanında ambarı açmaya geldim, iskelenin ucunda yüzü göle dönük yatıyordu. Önce sarhoş sandım."
     ],
     [
      "Gece ambarın kapısı kilitli miydi?",
      "Kilitliydi... sanıyordum. Sabah asma kilit açık duruyordu ama kırılmamıştı. Anahtarı olan biri açmış."
     ],
     [
      "Taşkında kimi kaybettin?",
      "Annemi. Aşağı mahallede evi vardı, «ben evimden çıkmam» dedi hep. Kayığa koştum, yetişemedim. Ev gözümün önünde gitti."
     ]
    ],
    [
     [
      "Anahtar kimlerde var?",
      "Bende bir tane, Muhtar İsmet'te bir tane. Bir de Nazif Bey'de vardı, buğdayı sayarken muhtardan almıştı."
     ],
     [
      "Ceset nasıl yatıyordu?",
      "Yüzükoyun, kolları açık, göle bakar gibi. Topuklarında çamur vardı, sürüklenmiş gibi. Ceplerini kimse karıştırmasın diye jandarmayı bekledim."
     ],
     [
      "İskele tahtasındaki iz ne?",
      "Ambardan iskelenin ucuna kadar bir sürüklenme izi var. Ben görünce dondum kaldım. Çuval sürüklemem ben, sırtta taşırım."
     ],
     [
      "Defterdeki eksik çuvallar ne?",
      "Otuz çuval buğday eksik çıktı. Nazif bunu bana yıkacaktı, beni hapse attıracaktı."
     ]
    ],
    [
     [
      "Buğdayları sen mi sattın?",
      "*Sesini alçaltır* Sattım. Taşkından sonraki kış köy açtı amirim. Karşı kıyıdaki değirmenciye sattım, parayı aç ailelere dağıttım. Bir kuruşu cebime girmedi."
     ],
     [
      "Defter neden gölden çıktı?",
      "Ben attım. Korktum. Ama defter batmadı, sabah kıyıya vurmuş. Göl bile benim yalanımı istemedi."
     ],
     [
      "Kancanın yivlerinde kan var, neden?",
      "Dün akşam çuval kaldırırken elimi yardım. Bakın, avucumda yara var. Kendi kanım o."
     ],
     [
      "Satış makbuzu sende neden?",
      "Değirmenci verdi, saklayayım diye. Bir gün devlet sorarsa kime ne verdiğimi gösteririm. Kırk iki aileye, adı adına yazılı."
     ]
    ],
    [
     [
      "Gece Nazif ambara geldi mi?",
      "Gelmedi diye biliyorum. Akşam ambarın önünde durdu, «yarın sabah defteri sayacağız» dedi. Ben de gece uyuyamadım."
     ],
     [
      "Neden sabah ezanında ambardaydın?",
      "Her sabah ezanla açarım ambarı. On yedi yıldır. O sabah da öyle geldim, bunda tuhaf olan ne?"
     ],
     [
      "Nazif seni hapse attırsa ne olurdu?",
      "Üç çocuğum sokakta kalırdı. Ama aç bir köyün ahını almaktansa hapse girerim amirim. Pişman değilim."
     ],
     [
      "İlk bulan çoğu zaman ilk bilendir, ne dersin?",
      "Bulmasam başkası bulurdu! Cesedin başında bağıran adam katil olur mu? Katil kaçar, ben bağırdım."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Ambarın kilidini kırmadan açan birini arayın. Anahtarı olan ya da anahtarı ödünç alan biri."
     ],
     [
      "Aç ailelere yardım ettiğin biliniyor mu?",
      "Bilinmesin. Bir yardım bilinirse sadaka olur. Ben komşuluk ettim, o kadar."
     ],
     [
      "Annene son ne söyledin?",
      "«Ana, çık şu evden» dedim. «Babanın evini bırakmam» dedi. Haklıydı belki, ama ben yine de keşke zorla çıkarsaydım derim."
     ],
     [
      "Son sözün nedir Hüsnü?",
      "Buğday sattım, can almadım. Cesedin başında ilk ben vardım diye katil ben olmam."
     ]
    ]
   ],
   "murderStory": "Ambarcı Hüsnü, Nazif Bey'in eksik otuz çuval buğdayı fark ettiğini ve onu hapse attıracağını biliyordu; aç ailelere dağıttığı her çuvalın bedelini çocukları ödeyecekti. Kızıl Ay gecesi Nazif Bey defteri kontrol etmek için ambara geldiğinde Hüsnü onu çuvalların arasında karşıladı. Tartışma kavgaya döndü; Hüsnü çuval taşımakta kullandığı demir kancayı adamın göğsüne sapladı. Cesedi iskelenin ucuna sürükledi ve sabah onu kendisi bulmuş gibi bağırdı. Defteri göle attı ama defter batmadı.",
   "clues": [
    [
     "Kanlı Çuval Kancası",
     "Ambarın duvarına asılı, ucu yeni silinmiş ama yivlerinde kan kalmış demir kanca.",
     true,
     true
    ],
    [
     "Kırılmadan Açılmış Kilit",
     "Anahtarla açılmış, anahtar deliğinde yeni çizikler olan ambar kilidi.",
     true,
     false
    ],
    [
     "Islak Ambar Defteri",
     "Gölden çıkarılmış, sayfaları kabarmış; otuz çuval eksiği yazan buğday defteri.",
     true,
     false
    ],
    [
     "İskeledeki Sürüklenme İzi",
     "Ambardan iskelenin ucuna kadar uzanan sürüklenme ve kan izi.",
     false,
     true
    ],
    [
     "Karşı Kıyı Satış Makbuzu",
     "Otuz çuval buğdayın satıldığını ve parasının kırk iki aileye dağıtıldığını gösteren liste.",
     true,
     false
    ],
    [
     "Annesinin Yazması",
     "Ambarın kapısına çivilenmiş, taşkında kaybolan annesinden kalan solgun yazma.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Hüsnü cesedi ilk bulan kişi amirim. İlk bulan bazen ilk bilendir.",
   "banter": [
    [
     "hizir",
     "Bu iskeleden yıllarca buğday yüklenirdi. Şimdi sadece ölüler ve hatıralar çıkıyor."
    ],
    [
     "cetin",
     "Sürüklenme izlerine dikkat edin amirim. Ceset buraya kendi yürümedi."
    ]
   ]
  },
  {
   "id": "kayikhane",
   "npcId": 407,
   "title": "Kayıkhane",
   "tag": "KAYIKHANE",
   "icon": "fa-solid fa-sailboat",
   "box": [
    75.5,
    45.8,
    8.9,
    13.4
   ],
   "name": "Kayıkçı Gülizar",
   "age": 39,
   "gender": "female",
   "role": "Kayık Ustası",
   "details": "Çatısı göle çökmüş, iki kayığın yarı batık durduğu eski kayıkhane.",
   "greeting": "Kocamdan kalan kayıkları ben onarırım. Bu gölde kadın kayıkçı görmediniz, değil mi?",
   "floodLoss": "Kocası Selim taşkın gecesi on bir kişiyi kayıkla kurtardı, on ikincisi için döndüğünde boğuldu.",
   "personality": "Güçlü, dik başlı, az ve sert konuşan; yasını öfkeye çevirmiş bir kadın.",
   "daily": "Sabah kayıkların kalasını kontrol ederim, zift kaynatırım, delikleri yamarım. Akşamları göle açılıp ağ atarım. Kocamın öğrettiği her şeyi yapıyorum, bir tek ölmeyi öğretmedi.",
   "secret": "Kocasının ölümünden Nazif'i sorumlu tutuyor; o gece küçük sandalı kendisi kullandı ama nedenini söylemiyor.",
   "alibi": "Kayıkhanede kayıkları kontrol ettim.",
   "motive": "Kocamın ölümünden sorumluydu, kayıklarımı da rehin diye elimden alacaktı.",
   "nervous": "Göl... göl kocamı da böyle almıştı.",
   "guiltyLine": "*Küreği duvara dayar, sırtını döner* Göl alacağını alır amirim. Benim kocamı aldı. Bu sefer de... neyse. Sorunuzu sorun.",
   "weaponName": "meşe kürek",
   "weaponKeywords": [
    "kürek",
    "kurek",
    "mese"
   ],
   "wound": "Ensede geniş, yassı bir cisimle oluşmuş darbe; akciğerlerde göl suyu.",
   "relations": {
    "405": "Bahri'nin kardeşi Rıfat ile kocam aynı gece öldü. Bahri hâlâ kendini suçlar, ben de onu suçlamam.",
    "408": "Şaban kocamın çocukluk arkadaşıydı. Ağlarını ben yamarım, o bana balık bırakır.",
    "406": "Hüsnü taşkın gecesi kocamın kurtardığı insanları kıyıda karşıladı. İyi adamdır."
   },
   "rounds": [
    [
     [
      "Kayıkçılığı nereden öğrendiniz?",
      "Kocam Selim'den. On yedi yaşında evlendim, ilk iş kürek tutmayı öğretti. «Bu gölde kürek bilmeyen yaşamaz» derdi."
     ],
     [
      "Cinayet gecesi bir kayık eksik miydi?",
      "Sabah geldiğimde küçük sandal ıslaktı, küreklerin biri ters konmuştu. Ben küreği ters koymam."
     ],
     [
      "Nazif Bey'le aranızda ne vardı?",
      "Taşkından sonra kayıkları onarmak için borç aldım. Kayıkları ona rehin verdim. Rehin süresi o hafta doluyordu."
     ],
     [
      "Kocanız taşkında nasıl öldü?",
      "On bir kişiyi kayıkla kıyıya taşıdı. On ikincisi Gülsüm'ün küçük oğluydu. Döndü, bir daha çıkmadı. Çocuğu kurtardı ama kendisi gitti."
     ]
    ],
    [
     [
      "O gece gölde kimi gördünüz?",
      "Kayıkhanenin penceresinden fenerin söndüğünü gördüm. Karanlıkta bir kayık iskeleye yanaştı, sonra geri döndü."
     ],
     [
      "Ellerinizdeki kürek nasırları yeni mi?",
      "Ben kayıkçıyım, hep nasırlıdır. Ama bu sabahki... gece kayıkları kontrol ettim, o kadar."
     ],
     [
      "Islak sandal halatı kimin bağladığı?",
      "Benim düğümüm değil o. Kocam bana denizci düğümü öğretti, bu kara düğümü. Kayıktan anlamayan biri bağlamış."
     ],
     [
      "Rehin senedinde ne yazıyor?",
      "Üç kayık, bir sandal, bütün ağlar. Süre dolarsa hepsi Nazif'in. Kocamın kayıkları başkasının elinde çürüyecekti."
     ]
    ],
    [
     [
      "Kocanız gerçekten kaza mı geçirdi?",
      "Kocamı göl aldı, ama bendi yıkan göl değildi. Bent parası toplanmıştı, bent tamir edilmedi. O parayı kim yediyse kocamı o öldürdü."
     ],
     [
      "Sandal tabanındaki leke ne?",
      "Balık kanı. Ağ atarım, balık temizlerim. Kanı göl suyu siler ama kalasın arasına sızan kalır."
     ],
     [
      "Kürekteki saç kimin?",
      "*Küreği alır, bakar, yüzü sertleşir* Benim değil. Bu kürek kocamındı, ben kullanmam. Biri almış."
     ],
     [
      "Mendile Nazif'in adını neden yazdınız?",
      "Kocamın mendili. Cenazesi bulunamadı, mezarına bu mendili gömmek istedim. Adını yazdım ki kimi suçladığımı unutmayayım."
     ]
    ],
    [
     [
      "Gece sandalı siz mi kullandınız?",
      "Kullandım. Kızıl ay gecesi kocamın öldüğü yere kandil bırakırım her yıl. O gece de bıraktım. İskeleye yanaşmadım."
     ],
     [
      "Nazif'i kayıkhaneye çağırdınız mı?",
      "Neden çağırayım? Rehin süresi dolsun, kayıkları gelsin alsın istedim. Kendi eliyle alsın, ben vermeyecektim."
     ],
     [
      "İntikam istiyor muydunuz?",
      "İntikam değil, adalet istiyordum. Kasabaya yazdım, cevap gelmedi. Adalet gelmeyince insan ne ister, siz söyleyin."
     ],
     [
      "Ters konan kürek ne anlatıyor?",
      "Gece küreği kullanan kayıktan anlamıyordu, ya da çok acelesi vardı. Ben ikisi de değilim."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Fener söndüğünde gölde kayık süren biri vardı. Kayıktan anlamayan, kara düğümü atan biri."
     ],
     [
      "Kayıklar şimdi ne olacak?",
      "Kayıklar benimdir. Selim'in kayıkları başka ele geçmeyecek. Gerekirse hepsini kendi ellerimle göle batırırım."
     ],
     [
      "Kocanızı özlüyor musunuz?",
      "*Uzun süre susar* Her sabah kürek tuttuğumda elinin sıcaklığını hissederim. Özlemek az kalır."
     ],
     [
      "Son sözünüz nedir Gülizar?",
      "Göl kocamı aldı, kayıklarımı Nazif alacaktı. Ama ben canımı kimseye kaptırmam, can da almam."
     ]
    ]
   ],
   "murderStory": "Kayıkçı Gülizar, kocasının ölümüne yol açan bent parasını Nazif Bey'in cebine attığını yıllardır biliyordu. Kayıkların rehin süresinin dolduğu Kızıl Ay gecesi Nazif Bey'i «kayıkları teslim edeceğim» diye kayıkhaneye çağırdı. Adam yarı batık sandalın üzerine eğildiğinde Gülizar kocasının ağır meşe küreğini ensesine indirdi ve onu kocası gibi gölde boğdu. Cesedi sandala yükleyip fener söndüğü yarım saatte iskeleye bıraktı. Döndüğünde küreği ters koydu; yıllardır ilk kez hata yapmıştı.",
   "clues": [
    [
     "Kanlı Meşe Kürek",
     "Sapında kurumuş kan ve saç olan, ters konmuş ağır meşe kürek.",
     true,
     true
    ],
    [
     "Islak Sandal Halatı",
     "Gece kullanılmış, düğümü yeni atılmış ıslak bağlama halatı.",
     true,
     false
    ],
    [
     "Rehin Senedi",
     "Kayıkların Nazif Bey'e rehin verildiğini ve sürenin dolduğunu gösteren senet.",
     true,
     false
    ],
    [
     "Sandal Tabanındaki Leke",
     "Sandalın kalasları arasına sızmış, suyla seyrelmiş kan.",
     false,
     true
    ],
    [
     "Selim'in Mendili",
     "Kayıkhanenin rafında, köşesine «Nazif» adı karalanmış eski mendil.",
     true,
     false
    ],
    [
     "Göle Bırakılan Kandil",
     "Kızıl Ay gecesi Selim'in öldüğü yere bırakılan, kıyıya vurmuş sönmüş kandil.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Gülizar kocasının ölümünden Nazif Bey'i sorumlu tutuyordu amirim. Kayığa ve küreğe bakın.",
   "banter": [
    [
     "hizir",
     "Selim benim kayıkçı arkadaşımdı. On bir can kurtardı, kendini kurtaramadı."
    ],
    [
     "cetin",
     "Sandal ıslaksa gece biri kürek çekmiş demektir amirim."
    ]
   ]
  },
  {
   "id": "balikci_barakasi",
   "npcId": 408,
   "title": "Balıkçı Barakası",
   "tag": "BALIKÇI BARAKASI",
   "icon": "fa-solid fa-fish",
   "box": [
    89.0,
    49.5,
    8.9,
    15.3
   ],
   "name": "Balıkçı Şaban",
   "age": 66,
   "gender": "male",
   "role": "Balıkçı",
   "details": "Kazıklar üzerinde göle uzanan, ağları kurumaya asılmış eğri balıkçı barakası.",
   "greeting": "Ağlar boş geliyor evlat, göl küstü bize. Torunum aç uyumasın diye hâlâ kürek çekiyorum.",
   "floodLoss": "Taşkında oğlu Ramazan ile gelini Ayşe aşağı mahalledeki evlerinde boğuldu. Yedi yaşındaki torunu Ahmet'i bir tek o büyütüyor.",
   "personality": "Az konuşan, sert görünen ama torunundan söz edince yumuşayan, gölü bir insan gibi seven yaşlı balıkçı.",
   "daily": "Gün doğmadan ağ atarım, öğlen ağ yamarım, akşam torunum Ahmet'e balık kızartırım. Gerisi göle bakıp susmak.",
   "secret": "Gölden ağına takılan, taşkında ölenlere ait eşyaları gizlice sahiplerinin kapısına bırakıyor. O gece ağına takılan ipek şal parçasını da sakladı.",
   "alibi": "Gece yarısına kadar gölde ağ attım, sonra barakada ağ yamadım.",
   "motive": "Nazif Bey göle vergi koydu; ödeyemezsem ağlarımı yakıp barakamı yıkacaktı. Torunum aç kalacaktı.",
   "nervous": "Bıçağım... bıçağım kayboldu dedim ya evlat!",
   "guiltyLine": "*Ağın ipini parmaklarına dolar* Torunum Ahmet ekmek diye ağladı o akşam... Ne yapsaydım evlat? Ben gece gölden hiç çıkmadım, söyledim size.",
   "weaponName": "balık bıçağı",
   "weaponKeywords": [
    "bıçak",
    "bicak",
    "balık bıçağı"
   ],
   "wound": "Karında uzun, tek ağızlı bir bıçakla açılmış derin yara; yarada balık pulu.",
   "relations": {
    "407": "Gülizar'ın kocası Selim benim çırağımdı. Ağlarımı Gülizar yamar, ben de ona balık bırakırım.",
    "406": "Hüsnü ayda bir torunuma bir çuval un bırakır. Bilmiyorum sanıyor, ama biliyorum. Allah razı olsun.",
    "403": "Ağıma takılan şal parçası Saadet Hanım'ınkine benziyor. Ama o hanım gece göle iner mi bilmem.",
    "412": "Onbaşı Ferhat vergiyi toplamaya Nazif'le gelirdi. Utanır, gözüme bakamazdı."
   },
   "rounds": [
    [
     [
      "Kaç yıldır bu gölde balık tutuyorsun?",
      "Elli yıl evlat. Babam beni altı yaşında kayığa koydu. Bu göl bana ekmek verdi, sonra oğlumu aldı."
     ],
     [
      "Cinayet gecesi gölde miydin?",
      "Gece yarısına kadar ağ attım. Kızıl ay suya vurunca balık kaçar, bilirim, ama torunum aç diye yine de attım."
     ],
     [
      "Nazif Bey'i tanır mıydın?",
      "Kim tanımaz? Göle vergi koydu. «Göl devletin, balık devletin» dedi. Babamın babası da burada balık tuttu, kimseye vergi vermedi."
     ],
     [
      "Taşkında kimi kaybettin?",
      "Oğlum Ramazan'ı, gelinim Ayşe'yi. Torunum Ahmet benim yanımda uyuyordu, o yüzden yaşıyor. Her gece o yüzden şükrederim, her gece o yüzden ağlarım."
     ]
    ],
    [
     [
      "Ağına ne takıldı o gece?",
      "Balık değil, kumaş. İpek bir şal parçası, kahverengi. Pahalı bir şey, köyde öyle şalı bir iki kişi giyer."
     ],
     [
      "Balık bıçağın nerede?",
      "Kayboldu. Akşam barakanın kazığına saplamıştım, sabah yoktu. Ararken siz geldiniz."
     ],
     [
      "Gece gölde ne gördün?",
      "Fener yarım saat söndü. Karanlıkta iskeleye doğru bir kayık süzüldü, kürek sesi duymadım. Gülizar'ın kayıkhanesi tarafındandı."
     ],
     [
      "Vergiyi ödeyebilecek miydin?",
      "Ne ile evlat? Ağlar boş geliyor. Nazif Bey «ödeyemezsen ağlarını yakarım» dedi. Ağı yanan balıkçı ölmüş balıkçıdır."
     ]
    ],
    [
     [
      "Şal parçasını neden sakladın?",
      "Kimin olduğunu bilmeden kimseye veremem. Göl bana çok şey getirir evlat, taşkında ölenlerin eşyalarını da. Hepsini sahiplerine götürürüm."
     ],
     [
      "Ölülerin eşyalarını mı topluyorsun?",
      "*Sesi kısılır* Bir çocuk ayakkabısı, bir tarak, bir bakır tas... Gece kapılarına bırakırım. Anneler sabah bulur, ağlar. Ama bir şeyleri olur."
     ],
     [
      "Barakanın tahtasındaki çizme izleri kimin?",
      "Benim olabilir, başkasının da. Gece gölden döndüğümde ıslaktım. Ama izler iskeleye gidiyorsa, ben iskeleye gitmedim."
     ],
     [
      "Ağ ipliğindeki koyu leke ne?",
      "Balık kanı evlat. Her gün balık temizlerim. Bir de elimi kestim, kayıkta. Bakın, sargı hâlâ elimde."
     ]
    ],
    [
     [
      "Nazif Bey'le en son ne zaman konuştun?",
      "O akşam iskelede. Yalvardım, «bir ay daha ver» dedim. Güldü, ağımı tekmeyle göle itti. Torunum yanımdaydı, gördü."
     ],
     [
      "İskelede onu bekledin mi?",
      "Bekledim. Konuşmak için. Ama gelmedi. Ben de kayığıma binip ağ atmaya gittim. Bunu da size ilk ben söylüyorum."
     ],
     [
      "Bıçağını biri mi aldı?",
      "Biri aldı. Barakama gece kim gelir bilmem. Ama bıçağı bulursanız, sapında benim adımın baş harfi var. Ş harfi."
     ],
     [
      "Torunun o gece neredeydi?",
      "Barakada uyuyordu. Onu karışık işlere bulaştırmayın evlat. Yedi yaşında, annesini babasını gölde kaybetti."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Karanlıkta kürek sesi çıkarmadan kayık süren kişi bu gölü iyi bilir. Bu köyde öyle iki üç kişi var. Ben de onlardan biriyim, biliyorum."
     ],
     [
      "Nazif Bey'in ölümüne üzüldün mü?",
      "Göl onu kıyıya bıraktı, yutmadı. Göl bile istemedi onu evlat. Ben ne diyeyim?"
     ],
     [
      "Torunun için ne dilersin?",
      "Okusun. Nuriye öğretmenin yanında harf öğreniyor. Balıkçı olmasın, bu göl ona da bir gün ihanet eder."
     ],
     [
      "Son sözün nedir Şaban?",
      "Ben balık keserim, adam değil. Bıçağımı bulun, kimin elinde olduğunu da bulursunuz."
     ]
    ]
   ],
   "murderStory": "Balıkçı Şaban, Nazif Bey'in göle koyduğu vergiyle ağlarını yakacağını, torunu Ahmet'i aç bırakacağını biliyordu. Kızıl Ay gecesi iskelede onu bekledi. Nazif Bey ambar tarafından geldiğinde Şaban son bir kez yalvardı; adam güldü ve kurumaya asılmış ağları göle tekmeledi. Şaban kuşağındaki uzun balık bıçağını çekip adamın karnına sapladı. Cesedi iskelenin ucuna bıraktı, bıçağı barakanın kazıklarının arasına itti. Eve dönüp uyuyan torununun yanına uzandı ve sabaha kadar gözünü kırpmadı.",
   "clues": [
    [
     "Kazığa Saplanmış Balık Bıçağı",
     "Barakanın kazıkları arasına itilmiş, sapında Ş harfi kazılı, yosunla örtülmüş uzun balık bıçağı.",
     true,
     true
    ],
    [
     "Ağa Takılan Şal Parçası",
     "Balık ağına takılmış, kahverengi ipekten yırtık şal parçası.",
     true,
     false
    ],
    [
     "Kanlı Ağ İpliği",
     "Ağın bir köşesinde balık kanından koyu, kurumuş kırmızı leke.",
     false,
     true
    ],
    [
     "Göl Vergisi İhtarı",
     "Nazif Bey'in mührüyle «gölde avlanma vergisi ödenmezse ağlar yakılacaktır» yazan kâğıt.",
     true,
     false
    ],
    [
     "Islak Çizme İzleri",
     "Barakanın tahtasında iskeleye doğru giden, gece yarısı bırakılmış ıslak çizme izleri.",
     false,
     false
    ],
    [
     "Çocuk Ayakkabısı",
     "Barakanın rafında kurumaya bırakılmış, gölden çıkmış tek küçük çocuk ayakkabısı.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 3,
   "tip": "Şaban'ın balık bıçağı kaybolmuş amirim. Göl vergisi yüzünden Nazif Bey'e yalvardığını herkes görmüş.",
   "banter": [
    [
     "hizir",
     "Şaban Usta bu gölün en eski balıkçısıdır. Oğlunu taşkında kaybettiğinden beri kimseyle konuşmaz."
    ],
    [
     "cetin",
     "Barakanın kazıklarına bakın amirim. Suya yakın saklanan şey çabuk paslanır, ama iz bırakır."
    ]
   ]
  },
  {
   "id": "su_degirmeni",
   "npcId": 409,
   "title": "Su Değirmeni",
   "tag": "SU DEĞİRMENİ",
   "icon": "fa-solid fa-gear",
   "box": [
    81.3,
    67.6,
    14.0,
    24.0
   ],
   "name": "Değirmenci Fadime",
   "age": 44,
   "gender": "female",
   "role": "Değirmenci",
   "details": "Dere ağzında, çarkı yosun tutmuş, taş duvarı çatlamış eski su değirmeni.",
   "greeting": "Un tozundan gözüm yaşarır, ağladığımı sanmayın. Ne öğütecektiniz?",
   "floodLoss": "Taşkın gecesi kocası Ömer bent kapağını açmak için dereye koştu; kapak kilitliydi, Ömer suya kapıldı. Oğlu Murat o geceden beri konuşmuyor.",
   "personality": "Dobra, eli ağır, çalışkan bir kadın. Konuşurken un çuvallarını taşımayı bırakmaz. Oğlu için her şeyi göze alır.",
   "daily": "Sabah çarkı açarım, köylünün buğdayını öğütürüm, akşam taşı soğuturum. Oğlum Murat yanımda oturur, konuşmaz ama bana bakar.",
   "secret": "Bent kapağının taşkın gecesi Nazif'in emriyle kilitli tutulduğunu biliyor; kapağın kırık kilidini üç yıldır un çuvallarının altında saklıyor.",
   "alibi": "Değirmenin başındaydım. Gece yarısı çarkı durdurdum, oğlumun yanına yattım.",
   "motive": "Nazif Bey değirmenin su hakkını şehre satacaktı. Kocamı öldüren kilidin sahibi şimdi de bizi kurutacaktı.",
   "nervous": "Çark kendi döndü! Bent kapağını biri açmış, ben değil!",
   "guiltyLine": "*Un çuvalını yere bırakır, elleri titrer* O kilit... o kilidi kocamın tırnak izleriyle buldum ben. Bir adam bunu nasıl unutur? Ben o gece çarkı durdurdum, gerisini bilmiyorum.",
   "weaponName": "değirmen çarkı",
   "weaponKeywords": [
    "çark",
    "cark",
    "değirmen"
   ],
   "wound": "Gövdede çok sayıda ezik ve kaburga kırığı; akciğerlerde dere suyu ve un tozu.",
   "relations": {
    "406": "Hüsnü'nün getirdiği buğdayı öğütürüm. Ne kadar getirdiğini sormam, bilmek istemem.",
    "418": "Kevser'in fırınına un benden gider. İkimiz de dul kaldık, ikimiz de çocuk büyütüyoruz.",
    "421": "Muhtar İsmet bent kapağının anahtarını Nazif'e verdi. Ben bunu biliyorum, o da bildiğimi biliyor.",
    "501": "Dursun Usta bendi yapan ustaydı. Taşkından önce «bent yıkılacak» diye bağırdı, kimse dinlemedi. Şimdi deli diyorlar."
   },
   "rounds": [
    [
     [
      "Bu değirmeni ne zamandır işletiyorsunuz?",
      "Yirmi yıl kocamla, üç yıldır tek başıma. Ömer öldükten sonra çarkı kimse çeviremez sandılar. Çevirdim."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Değirmendeydim. Gece yarısı çarkı durdurdum, taşı soğuttum, oğlumun yanına yattım. Murat'ın uykusu kaçar, yanında olmam gerekir."
     ],
     [
      "Nazif Bey'i tanır mıydınız?",
      "Tanırdım. Değirmenin suyunu şehirdeki bir fabrikaya satacaktı. «Kadın başına değirmen mi olur» dedi."
     ],
     [
      "Taşkın gecesi ne oldu?",
      "Ömer bent kapağını açıp suyu dereye vermek için koştu. Kapak kilitliydi. Kilidi kıramadı, su onu aldı. Oğlum kıyıdan seyretti."
     ]
    ],
    [
     [
      "Bent kapağı neden kilitliydi?",
      "Nazif Bey kilitletmişti. Değirmenin suyu çok akıyor, «benim tarlama su gitmiyor» diye. O kilit bir köyü boğdu."
     ],
     [
      "Çarkta takılı düğme kimin?",
      "Gümüş bir düğme mi? Bilmem. Çark her şeyi tutar, dal, bez, ölü kuş. Bana gümüş düğme gösterin, ben söyleyeyim."
     ],
     [
      "Oğlunuz Murat bir şey gördü mü?",
      "Murat konuşmaz. Üç yıldır tek kelime etmedi. Ama o sabah eliyle bendi gösterdi, sonra ağladı."
     ],
     [
      "Gece çarkın sesi geldi mi?",
      "Gece yarısından sonra çark yeniden döndü. Ben durdurmuştum! Kalktım, baktım, bent kapağı açıktı. Kapattım, yattım."
     ]
    ],
    [
     [
      "Bent kapağının kırık kilidi sende mi?",
      "*Uzun süre susar* Bende. Un çuvallarının altında. Taşkından sonra kıyıda buldum. Kocamın tırnak izleri var üstünde."
     ],
     [
      "Değirmen taşındaki kan ne?",
      "Elimi taşa kaptırdım geçen hafta. Değirmenci elidir bu, bakın, parmağımın ucu yok. Kan olur."
     ],
     [
      "Levyeyi kim bıraktı bendin yanına?",
      "Ben bıraktım. Kapağı açmak için. Kilit yok artık, kapağı levyeyle kaldırırım. Ama o gece levyeyi kullanmadım."
     ],
     [
      "Su hakkı belgesi ne zaman geldi?",
      "Bir hafta önce. Mühürlü, imzalı. «Bir ay içinde suyu kesiyoruz» diyor. Bir ay sonra değirmen, iki ay sonra biz ölürüz."
     ]
    ],
    [
     [
      "Nazif Bey'i değirmene sen mi çağırdın?",
      "Hayır. Kendisi geldi, akşamüstü. Bendin üstünde durup ölçü aldı. Kocamın boğulduğu yerde ayakkabısını silkti."
     ],
     [
      "Kocanın ölümünden Nazif'i sorumlu tutuyor musun?",
      "Tutuyorum. Kilidi o taktırdı, anahtar ondaydı. Bunu kimse yazmadı, kimse sormadı. Siz soruyorsunuz, ilk kez."
     ],
     [
      "Çark birini öldürebilir mi?",
      "Çark her şeyi öğütür. Bunu çocuklara anlatırım, yaklaşmasınlar diye. Siz neden soruyorsunuz, ben anlıyorum."
     ],
     [
      "O gece çarkı kim açtı?",
      "Bilmiyorum. Uyandığımda çark dönüyordu. Değirmenin kapısı açıktı, çamurda iki kişinin ayak izi vardı."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Bu köyde Nazif'e kızmayan yok. Ama gece değirmene gelip çarkı bilen biri... o kişi suyu da bilir, gölü de."
     ],
     [
      "Oğlunuz için ne istersiniz?",
      "Bir gün bir kelime söylesin. Sadece bir kelime. «Anne» desin, yeter."
     ],
     [
      "Nazif Bey'in ölümü sizi rahatlattı mı?",
      "Rahat diye bir şey kalmadı bende. Ama kilidin sahibi gitti. Bunu inkâr etmem."
     ],
     [
      "Son sözünüz nedir Fadime?",
      "Ben un öğütürüm, insan değil. Ama o kilidi bir gün mahkemeye götüreceğim, ölü de olsa Nazif'in adını söyleteceğim."
     ]
    ]
   ],
   "murderStory": "Değirmenci Fadime, kocası Ömer'i boğan bent kapağının Nazif Bey'in emriyle kilitlendiğini üç yıldır biliyordu. Su hakkının satılacağını öğrendiği hafta Nazif Bey'i «suyun hesabını göstereceğim» diye gece değirmene çağırdı. Adam çarkın yanında eğilip bendin ağzına bakarken Fadime bent kapağını levyeyle açtı; çark hızlandı, Fadime adamı itti. Çark onu bir tur döndürüp dereye attı. Fadime cesedi dereden kayıkla iskeleye çekti; döndüğünde çarkı durdurdu ve oğlunun yanına uzandı. Murat'ın uyanık olduğunu bilmiyordu.",
   "clues": [
    [
     "Çarkta Sıkışmış Gümüş Düğme",
     "Değirmen çarkının kanadına takılı kalmış, kopuk gümüş ceket düğmesi.",
     true,
     true
    ],
    [
     "Değirmen Taşındaki Kan",
     "Öğütme taşının kenarına sıçramış, unla karışmış kan izi.",
     false,
     true
    ],
    [
     "Su Hakkı Belgesi",
     "Değirmenin suyunun şehirdeki bir fabrikaya satıldığını gösteren mühürlü kâğıt.",
     true,
     false
    ],
    [
     "Bent Kapağı Levyesi",
     "Bendin yanında unutulmuş, ucunda yeni çizikler olan demir levye.",
     true,
     false
    ],
    [
     "Kırık Bent Kilidi",
     "Un çuvallarının altına saklanmış, üzerinde tırnak izleri olan paslı büyük asma kilit.",
     false,
     false
    ],
    [
     "Murat'ın Çizdiği Resim",
     "Değirmenin duvarına kömürle çizilmiş; çark, kızıl bir ay ve iki insan.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 3,
   "tip": "Fadime'nin kocası bent kapağı kilitli olduğu için boğulmuş amirim. Değirmenin çarkına bakın.",
   "banter": [
    [
     "hizir",
     "Fadime Bacı taşkından sonra değirmeni tek başına çevirdi. Köy ekmeğini ona borçlu."
    ],
    [
     "cetin",
     "Çark iz bırakır Reis. Kanatlarına takılan her şey bir hikâye anlatır."
    ]
   ]
  },
  {
   "id": "han",
   "npcId": 410,
   "title": "Yıkık Han",
   "tag": "HAN",
   "icon": "fa-solid fa-bed",
   "box": [
    50.8,
    42.1,
    13.8,
    21.8
   ],
   "name": "Hancı Mahmut",
   "age": 52,
   "gender": "male",
   "role": "Hancı",
   "details": "Kemerlerinin yarısı yıkılmış, avlusunda yabani ot bitmiş iki katlı taş han.",
   "greeting": "Hoş geldiniz efendim. Odalarım çok ama yatak az; taşkından beri han değil, sığınak burası.",
   "floodLoss": "Taşkından sonra hana sığınan aileleri doyurmak için borçlandı. Karısı Şerife o kış onlara bakarken veremden öldü.",
   "personality": "Kibar, misafirperver, ama korkunca lafı dolandıran, sürekli ellerini önlüğüne silen bir adam.",
   "daily": "Sabah avluyu süpürürüm, kuyudan su çekerim, akşam kapıyı sürgülerim. Yakup'la beraber tamir edecek bir şey ararız, her gün bir yer çöker.",
   "secret": "Hanın arka odalarında evi yıkılan iki aileyi parasız barındırıyor. Nazif'in kira defterinde bu odalar «boş» yazıyor.",
   "alibi": "Handaydım, misafirlerimi bekledim, kapıyı gece yarısı sürgüledim.",
   "motive": "Nazif Bey hanın tapusunu borcuma karşılık alacaktı. Arka odadaki aileler sokakta kalacaktı.",
   "nervous": "Defterin sayfası... fare kemirdi, fare!",
   "guiltyLine": "*Önlüğünü sıkar* Arka odada iki küçük çocuk uyuyordu efendim... Onları kar altına atacaktı. Ben... ben sürgüyü sadece kapıya taktım, hepsi bu.",
   "weaponName": "demir kapı sürgüsü",
   "weaponKeywords": [
    "sürgü",
    "surgu",
    "demir"
   ],
   "wound": "Kafatasında uzun, silindirik demir bir cisimle oluşmuş çizgisel kırık; yarada pas.",
   "relations": {
    "504": "Yakup taşkın yetimidir. Kapıma geldiğinde on üç yaşındaydı. Çırağım değil, oğlum gibi.",
    "413": "Sabri'yle her akşam kahvehanede tavla oynarız. O gece Nazif hepimizin borcunu bağırdı, Sabri'nin yüzü kireç gibi oldu.",
    "420": "Cafer'in çocukları taşkından sonra iki ay hanımda kaldı. Annesiz büyüyorlar.",
    "421": "Muhtar İsmet han defterini her ay ister. Kimin kaldığını Nazif'e o söyler."
   },
   "rounds": [
    [
     [
      "Bu hanı ne zamandır işletiyorsunuz?",
      "Babamdan kaldı, otuz yıl. Eskiden kervanlar uğrardı, göl kıyısından buğday çıkardı. Şimdi kervan da yok, buğday da."
     ],
     [
      "Cinayet gecesi handa mıydınız?",
      "Handaydım. Kahvehaneden döndüm, kapıyı gece yarısı sürgüledim. Yakup avluda uyuyakalmıştı, onu içeri aldım."
     ],
     [
      "Nazif Bey handa mı kalıyordu?",
      "Üst katta en iyi odada. Parasını hiç ödemedi, «vergiden düşersin» derdi. Hangi vergiden, kimse bilmez."
     ],
     [
      "Taşkından sonra han nasıl oldu?",
      "Evleri yıkılan herkes buraya geldi. Kırk kişiyi doyurdum, bir kış boyu. Karım Şerife onlara baktı, o kış veremden öldü."
     ]
    ],
    [
     [
      "Nazif Bey o gece hana döndü mü?",
      "Döndüğünü duydum, merdivende ayak sesi. Sonra yeniden çıktı. Kapıyı kim açtı bilmiyorum, ben sürgülemiştim."
     ],
     [
      "Han defterinin sayfası neden yırtık?",
      "Fare kemirdi efendim, fare! Bu handa fareler kitaptan çok okuyor."
     ],
     [
      "Nazif Bey'in odasındaki sandık neden boş?",
      "Bilmem. Sabah kapısı açıktı. Benim anahtarım var ama ben girmedim. Kimin girdiğini Yakup'a da sorun."
     ],
     [
      "Avludaki kumla örtülü yer ne?",
      "Kuyu taşı kaydı, oraya kum döktüm, kimse düşmesin diye. Başka bir şey değil."
     ]
    ],
    [
     [
      "Arka odalarda kim kalıyor?",
      "*Sesini alçaltır* İki aile. Evleri taşkında yıkıldı, gidecek yerleri yok. Para almıyorum. Nazif bilse onları da beni de sokağa atardı."
     ],
     [
      "Borcun ne kadardı?",
      "Taşkın kışında aldığım un, odun, ilaç. Hepsi Nazif'ten, faiziyle. Üç yılda borcum hanın değerine çıktı. Hesap böyle tutulur bu köyde."
     ],
     [
      "Kapı sürgüsü neden yerinde değil?",
      "Sürgü... eski, gevşek, sık sık düşer. Sabah avluda buldum. Takmadım daha, demirciye götürecektim."
     ],
     [
      "Han arabası neden çamurlu?",
      "Arabayı kim kullandı bilmiyorum. Ben gece kullanmadım. Tekerlekleri çamur içindeydi, sabah gördüm."
     ]
    ],
    [
     [
      "Yakup o gece ne gördü?",
      "Yakup çocuk efendim. Gölge görür, ses duyar, korkar. Onu bu işe karıştırmayın, rica ederim."
     ],
     [
      "Nazif Bey hanı nasıl alacaktı?",
      "Muhtarla bir kâğıt hazırlamışlar. Borcumu ödeyemezsem han onun. Süre bu ayın sonuydu."
     ],
     [
      "Defterden yırtılan sayfada ne yazıyordu?",
      "*Yutkunur* O gecenin misafirleri. Arka odadakilerin adları. Nazif görmesin diye yırttım. Size doğrusunu söylüyorum."
     ],
     [
      "Gece yarısı avluda ne yaptınız?",
      "Sürgüyü kontrol ettim, hepsi bu. Bir de... kemerin altında bir ses duydum, çıkıp baktım, kimse yoktu."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Kimseyi göstermem efendim, han kapısı herkese açıktır. Ama o gece Nazif'i kahvehaneden kim izlediyse onu arayın."
     ],
     [
      "Karınız sağ olsaydı ne derdi?",
      "«Mahmut, ağzını tut, kapını aç» derdi. Hep öyle derdi. Ben de öyle yaşıyorum."
     ],
     [
      "Han sizde kalacak mı şimdi?",
      "Bilmiyorum. Borç yazılı. Nazif öldü ama kâğıdı yaşıyor. Mirasçısı gelir, alır herhalde."
     ],
     [
      "Son sözünüz nedir Mahmut?",
      "Ben kapı açarım efendim, kapatmam. Kırk kişiye kapı açtım. Bir canı alacak adam olsaydım o kış kimseyi doyurmazdım."
     ]
    ]
   ],
   "murderStory": "Hancı Mahmut, Nazif Bey'in hanı borcuna karşılık alacağını ve arka odalarda saklanan iki aileyi kışın ortasında sokağa atacağını biliyordu. Kızıl Ay gecesi Nazif Bey hana döndüğünde Mahmut onu yıkık kemerlerin altında bekledi. Adam arka odaların kapısını açmaya yeltendiğinde Mahmut avlu kapısının ağır demir sürgüsünü çekip başına indirdi. Kanı kumla örttü, Nazif'in sandığındaki borç kâğıtlarını aldı. Cesedi han arabasına yükleyip iskeleye götürdü. Döndüğünde defterin o geceki sayfasını yırttı; arka odadaki çocuklar hiçbir şey duymadan uyuyordu.",
   "clues": [
    [
     "Kanlı Kapı Sürgüsü",
     "Hanın avlu kapısından sökülmüş, bir ucu kanlı ağır demir sürgü.",
     true,
     true
    ],
    [
     "Boş Para Sandığı",
     "Nazif Bey'in odasında açık bırakılmış, kilidi anahtarla açılmış sandık.",
     true,
     false
    ],
    [
     "Yırtık Han Defteri",
     "O gecenin sayfası kenarından koparılmış misafir defteri.",
     true,
     false
    ],
    [
     "Avludaki Kan İzi",
     "Yıkık kemerin altındaki taşlarda, kumla örtülmeye çalışılmış kan.",
     false,
     true
    ],
    [
     "Çamurlu Han Arabası",
     "Tekerleklerinde göl kıyısı çamuru olan, tahtası yeni yıkanmış han arabası.",
     true,
     false
    ],
    [
     "Arka Odadaki Çocuk Çizimi",
     "Arka odanın duvarına çizilmiş, han ve «Mahmut amca» yazan çocuk resmi.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Mahmut'un hanı borca karşılık gidecekmiş amirim. Avlu kapısının sürgüsü yerinde değil.",
   "banter": [
    [
     "hizir",
     "Taşkın kışında bu han olmasa yarı köy donardı. Mahmut kapısını kimseye kapamadı."
    ],
    [
     "cetin",
     "İyi adamlar da korkunca hata yapar Reis. Defterin yırtık sayfası ne saklıyor, öğrenelim."
    ]
   ]
  },
  {
   "id": "hamam",
   "npcId": 411,
   "title": "Hamam",
   "tag": "HAMAM",
   "icon": "fa-solid fa-hot-tub-person",
   "box": [
    59.6,
    55.1,
    11.7,
    20.4
   ],
   "name": "Hamamcı Hayriye",
   "age": 47,
   "gender": "female",
   "role": "Hamamcı Kadın",
   "details": "Kubbesindeki fil gözü camların yarısı kırık, külhanı hâlâ tüten eski köy hamamı.",
   "greeting": "Kurnalar soğuk, külhan zor yanıyor. Ama bu köyün kadınlarının ağlayacak tek yeri burası, bilesiniz.",
   "floodLoss": "Büyük kızı Zeynep taşkın gecesi aşağı mahalledeki nişanlısının evindeydi. Cesedi dört gün sonra hamamın önündeki kıyıya vurdu.",
   "personality": "Sert sesli, şakacı, kadınları koruyan, ama kızının adı geçince susup başka yöne bakan bir kadın.",
   "daily": "Sabah külhanı yakarım, kurnaları ovarım, öğlen kadınlar gelir. Akşam kızım Saliha'yla taşları yıkarız. Kadınlar günü bu köyün tek bayramıdır.",
   "secret": "Kocasından dayak yiyen iki kadını geceleri hamamın soyunmalığında saklıyor. Nazif bunu öğrenip kocalarına söyleyecekti.",
   "alibi": "Külhanı yakıp sabah için su ısıttım. Saliha yanımdaydı.",
   "motive": "Nazif Bey hamamı alıp kadınlar gününü kaldıracaktı. Sakladığım kadınları da kocalarına teslim edecekti.",
   "nervous": "Göbek taşındaki kırmızılık kına, kına! Kadınlar kına yaktı!",
   "guiltyLine": "*Peştamalı parmaklarında büker* Kızımın cesedi bu kapının önüne vurdu... Burası benim mezarım da, kalem de. O adam buraya giremezdi! Ben külhandan hiç ayrılmadım.",
   "weaponName": "ıslak peştamal",
   "weaponKeywords": [
    "peştamal",
    "pestamal",
    "havlu",
    "boğma"
   ],
   "wound": "Ağız ve burunda pamuklu kumaş lifleri; kanda yüksek kömür dumanı, sıcakta boğulma.",
   "relations": {
    "506": "Saliha küçük kızım. Ablasının yerine yatıyor, ablasının tarağıyla taranıyor. Ona bir şey olursa ben yaşamam.",
    "416": "Şükrüye Bacı bana kına, sabun otu verir. Kadınların derdini o da bilir, ben de.",
    "419": "Hacer ikizlerini kaybetti, ben Zeynep'imi. İkimiz kızıl ay gecesi beraber ağlarız.",
    "412": "Onbaşı Ferhat dayak yiyen kadınları korumaz, «aile meselesi» der. Bu köyde kadını hamamdan başka koruyan yok."
   },
   "rounds": [
    [
     [
      "Ne zamandır bu hamamı işletiyorsunuz?",
      "Anamdan kaldı. Yirmi beş yıldır külhanı ben yakarım. Erkekler bu işi beceremez, kubbeyi soğuturlar."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Hamamdaydım. Külhanı yakıp sabah için su ısıttım. Saliha yanımda uyudu. Kızıl ay kubbenin camlarından kan gibi süzüldü."
     ],
     [
      "Nazif Bey hamama neden geldi?",
      "Ölçü almaya. Hamamı şehirden gelen birine satacakmış. «Kadınlar günü de neymiş, dere var» dedi."
     ],
     [
      "Taşkında kimi kaybettiniz?",
      "Zeynep'imi. On dokuz yaşındaydı, düğününe on gün vardı. Dört gün sonra göl onu tam bu kapının önüne bıraktı."
     ]
    ],
    [
     [
      "Gece hamamda kimse var mıydı?",
      "Ben, Saliha. Başkası yok. Gece hamam kapalıdır. Kapı sürgülüdür."
     ],
     [
      "Göbek taşındaki leke ne?",
      "Kına! Kadınlar o gün kına yaktı, gelin hamamı vardı. Kına taşa işler, çıkmaz."
     ],
     [
      "Peştamal neden külhanda yanmış?",
      "Eski peştamalları yakarım, külhan kumaşla da yanar. Odun pahalı, Nazif ormana yasak koydu."
     ],
     [
      "Sıcaklık kapısında neden dışarıdan çizik var?",
      "Kapı sıkışır, dışarıdan sürgü çekeriz ki buhar kaçmasın. Yıllardır öyle. Yeni çizik mi? Bilmem."
     ]
    ],
    [
     [
      "Soyunmalıkta kimler kalıyor?",
      "*Sesini alçaltır* İki kadın. Kocaları döver. Gece buraya gelirler, sabah giderler. Onbaşı «aile meselesi» der, ben de kapımı açarım."
     ],
     [
      "Nazif bu kadınları biliyor muydu?",
      "Biliyordu. «Kocalarına söylerim» dedi. Söyleseydi o kadınlardan biri ölürdü, inanın bana."
     ],
     [
      "Körük neden külhanın dışında?",
      "Külhanı çabuk ısıtmak için. O gece ateş zor yandı, körükle uğraştım. Ellerimdeki is ondan."
     ],
     [
      "Saliha o gece bir şey duydu mu?",
      "Saliha uyuyordu. Çocuktur, rüya görür. Onun söylediğine itibar etmeyin."
     ]
    ],
    [
     [
      "Nazif Bey'i o gece hamama çağırdınız mı?",
      "Çağırmadım. Bir erkeği gece kadınlar hamamına kim çağırır? Ama bu adam çağırılmadan da gelirdi."
     ],
     [
      "Kadınlar günü neden bu kadar önemli?",
      "Bu köyde kadın evden ancak hamama çıkar. Burada güler, ağlar, konuşur. Onu kaldırmak, kadınların sesini kesmek demek."
     ],
     [
      "Zeynep'in nişanlısı ne oldu?",
      "O da öldü, ailesiyle beraber. Aşağı mahallenin hepsi gitti. Düğün yerine iki cenaze kaldırdık."
     ],
     [
      "Gece neden körükle uğraştınız?",
      "Ateşi büyütmek için dedim ya. Sıcaklık sabaha sıcak olmalıydı. Neden bu kadar soruyorsunuz?"
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Erkeklerden birinden. Nazif'e en çok borcu olanlar erkekler. Kadınlar sadece ağlar, bu köyde."
     ],
     [
      "Kızınıza ne söylemek isterdiniz?",
      "*Gözleri dolar* «Düğün kınanı ben yaktım kızım, ellerin hâlâ kırmızı» derdim. Öyle gömdük onu."
     ],
     [
      "Hamam kapanırsa ne olur?",
      "Kadınlar susar. Susan kadın ya çıldırır ya göle yürür. Bu köyde ikisini de gördüm."
     ],
     [
      "Son sözünüz nedir Hayriye?",
      "Ben su ısıtırım, ölü yıkarım, kadın saklarım. Ama hamamımda kimseyi öldürmem. Burası benim kızımın kapısı."
     ]
    ]
   ],
   "murderStory": "Hamamcı Hayriye, Nazif Bey'in hamamı satıp kadınlar gününü kaldıracağını ve soyunmalıkta sakladığı iki kadını kocalarına teslim edeceğini öğrendi. Kızıl Ay gecesi Nazif Bey hamama ölçü almaya geldiğinde Hayriye onu sıcaklığa aldı. Adam göbek taşına oturup terlemeye başlayınca Hayriye dışarı çıkıp kapıyı sürgüledi, külhanı körükle harladı. Kapıyı açtığında adam yarı baygındı; ıslak peştamalı yüzüne bastırıp nefesini kesti. Cesedi gece yarısı kıyıdan kayıkla iskeleye çekti. Taşı sabaha kadar yıkadı, Saliha'ya «sen bir şey duymadın» dedi.",
   "clues": [
    [
     "Yarı Yanmış Peştamal",
     "Külhanın külleri arasında, bir ucu yanmamış ve ağız izi olan ıslak peştamal.",
     true,
     true
    ],
    [
     "Dışarıdan Sürgülenen Kapı",
     "Sıcaklık kapısının dış yüzündeki sürgüde yeni ve derin çizikler.",
     true,
     false
    ],
    [
     "Göbek Taşındaki Leke",
     "Mermer göbek taşının kenarında yıkanmaya çalışılmış kırmızı leke.",
     false,
     true
    ],
    [
     "İsli Körük",
     "Külhanın yanında, sapı ter ve is izli büyük körük.",
     true,
     false
    ],
    [
     "Hamam Satış İhtarı",
     "Nazif Bey'in mührüyle «hamam satılmıştır, kadınlar günü kaldırılmıştır» yazan kâğıt.",
     true,
     false
    ],
    [
     "Zeynep'in Kına Tası",
     "Soyunmalığın rafında duran, içinde kurumuş kına kalmış bakır tas.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Hayriye hamamı kaybetmek üzereydi amirim. Külhandaki yanık peştamale bir bakın.",
   "banter": [
    [
     "hizir",
     "Hayriye Bacı'nın kızı Zeynep'i bu kapının önünde ben buldum. Köyde o günü kimse unutmaz."
    ],
    [
     "cetin",
     "Sıcaklık kapısının dışında sürgü var amirim. İçeriden açılmayan bir kapı tehlikelidir."
    ]
   ]
  },
  {
   "id": "jandarma_karakolu",
   "npcId": 412,
   "title": "Jandarma Karakolu",
   "tag": "JANDARMA KARAKOLU",
   "icon": "fa-solid fa-shield-halved",
   "box": [
    44.5,
    38.9,
    8.3,
    10.6
   ],
   "name": "Onbaşı Ferhat",
   "age": 31,
   "gender": "male",
   "role": "Jandarma Onbaşısı",
   "details": "Bayrak direği eğilmiş, penceresine tahta çakılmış tek odalı taş karakol.",
   "greeting": "Bu köyde kanun benim amirim. Ama itiraf edeyim, kanun da yorgun.",
   "floodLoss": "Taşkın gecesi Nazif'in emriyle karakolda «ambarı koru» nöbetinde kaldı. Nişanlısı Emine aşağı mahallede boğuldu; o kurtarmaya bile gidemedi.",
   "personality": "Dik duran ama gözleri kaçan, kumar ve içkiyle acısını bastıran, sorulara asker gibi kısa cevap verip sonra dağılan genç onbaşı.",
   "daily": "Sabah bayrağı çekerim, köyü dolaşırım, akşam rapor yazarım. Geceleri kahvehanede kâğıt oynarım. Rapor yalan, kâğıt gerçek.",
   "secret": "Nazif'e büyük bir kumar borcu var; senet Nazif'teydi. Taşkın gecesi Nazif'in emriyle karakoldan çıkmadığını kimseye söylemedi.",
   "alibi": "Devriyeden dönüp rapor yazdım, uyudum.",
   "motive": "Nazif Bey kumar senedimle beni kölesi yaptı. Rütbemi söktürüp hapse attıracaktı.",
   "nervous": "Raporun saatini yanlış yazmışım, kazıdım o kadar!",
   "guiltyLine": "*Kalpağını çıkarır, saçını sıvazlar* O gece de karakoldaydım... Taşkın gecesi de karakoldaydım. Hep karakoldayım ben amirim. Emine boğulurken de, o adam ölürken de.",
   "weaponName": "süngü",
   "weaponKeywords": [
    "süngü",
    "sungu",
    "tüfek"
   ],
   "wound": "Göğüste üçgen kesitli, uzun bir süngüyle açılmış delici yara.",
   "relations": {
    "417": "Halim süngümü o akşam biledi. Her ay biler, olağan bir şey.",
    "413": "Sabri'nin kahvehanesinde oynarım. Nazif oyunu kurar, ben kaybederim. Sabri bilir.",
    "505": "Necip Çavuş beni hor görür, askerliğimi beğenmez. Plevne'yi anlatır, ben susarım.",
    "411": "Hayriye bana «korkak» der. Haklı olabilir."
   },
   "rounds": [
    [
     [
      "Ne zamandır bu köyde görevlisin?",
      "Dört yıl amirim. Taşkından bir yıl önce geldim. Burada evlenecektim, nişanlım buralıydı."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "Devriyeden dönüp rapor yazdım, uyudum. Karakol tek odadır, şahidim yok. Jandarmanın şahidi kendisidir."
     ],
     [
      "Nazif Bey'le ilişkin neydi?",
      "Resmî. Vergi toplarken yanında dururdum. Kanun öyle emrediyordu. Sevmezdim, ama emir emirdi."
     ],
     [
      "Taşkın gecesi neredeydin?",
      "*Uzun susar* Karakolda. Nazif «ambar yağmalanır, burada kal» dedi. Kaldım. Emine aşağı mahalledeydi."
     ]
    ],
    [
     [
      "Raporundaki saat neden kazınmış?",
      "Yanlış yazmıştım. Sildim, düzelteceğim. Rapor kâğıdı az, yenisini yazamam."
     ],
     [
      "Fişeklikte neden bir fişek eksik?",
      "Köpeğe sıktım. Kudurmuş bir köpek mezarlık yolunda dolaşıyordu. Deftere yazmayı unuttum."
     ],
     [
      "Süngün neden yıkanmış?",
      "Süngü yağlanır, temizlenir. Asker silahına bakar. Halim o akşam biledi, ben de sildim."
     ],
     [
      "Kahvehanede o akşam ne oldu?",
      "Nazif herkesin borcunu yüksek sesle okudu. Benimkini de. «Onbaşı'nın borcu bir yıllık maaşı» dedi, güldüler."
     ]
    ],
    [
     [
      "Kumar borcun ne kadardı?",
      "Çok. Ödeyemeyeceğim kadar. Senet ondaydı. «Ne dersem yaparsın onbaşı» derdi. Ben de yaptım."
     ],
     [
      "Sobada yanan kâğıt neydi?",
      "Eski raporlar. Kâğıt fazla olunca yakarım. Kumar mı yazıyordu? Bilmem, ben okumadım."
     ],
     [
      "Çizmendeki leke ne?",
      "Çamur. Köy çamur. Kızıl çamur, kan gibi görünür. Bu köyde toprak bile kanlı."
     ],
     [
      "Emine'yi kurtarabilir miydin?",
      "*Gözleri dolar* Karakoldan aşağı mahalleye beş dakika. Beş dakika amirim. Ben emir bekledim. Emir gelmedi, Emine de gelmedi."
     ]
    ],
    [
     [
      "Nazif'i o gece iskelede bekledin mi?",
      "Bekledim. Koruyayım diye. Kahvehaneden çıkınca «yalnız yürüme Nazif Bey» dedim. «Senden korunmak lazım» dedi."
     ],
     [
      "Senet şimdi nerede?",
      "Bilmiyorum. Yanında değilmiş. Belki biri aldı, belki göle düştü. Benim için fark etmez artık."
     ],
     [
      "Neden yardım etmedin taşkın gecesi?",
      "Çünkü korkaktım amirim. Bir emre saklandım. Bunu ilk kez yüksek sesle söylüyorum."
     ],
     [
      "Hayriye seni neden korkak diyor?",
      "Dayak yiyen kadınları korumadığım için. Kanun «aile meselesi» der. Ben de kanunun arkasına saklanırım. Hep saklanırım."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Resmî olarak kimseden. Gayriresmî... Nazif'in çok düşmanı vardı. Ama gece süngü şıkırtısı duyan biri varsa, o beni düşünür."
     ],
     [
      "Rütbeni kaybetmekten korkar mısın?",
      "Rütbe dediğiniz bir çizgi amirim. Emine'yi kaybettim. Çizgiden ne korkacağım?"
     ],
     [
      "Bu köyde kanun ne işe yarar?",
      "Hiçbir işe. Kanun Nazif'in cebindeydi. Şimdi kimin cebinde, onu da göreceğiz."
     ],
     [
      "Son sözün nedir Ferhat?",
      "Ben bir korkağım amirim, ama korkaklar adam öldürmez. Saklanır. Ben hep saklandım."
     ]
    ]
   ],
   "murderStory": "Onbaşı Ferhat, Nazif Bey'in elindeki kumar senediyle ömür boyu onun kölesi olacağını, sonunda rütbesini söktürüp hapse girmekle tehdit edildiğini biliyordu. Kahvehanede borcu herkesin önünde okunduğu Kızıl Ay gecesi Nazif Bey'i iskelede, «yalnız yürümeyin» diye bekledi. Adam senedi vermeyi reddedip Emine'nin adını alayla anınca Ferhat süngüsünü tüfeğine taktı ve adamın göğsüne sapladı. Senedi cesedin cebinden alıp karakolun sobasında yaktı. Raporun saat hanesini bıçakla kazıdı ve sabah ilk kez yıllardır kâğıt oynamadan uyudu.",
   "clues": [
    [
     "Yıkanmış Süngü",
     "Karakolun silah rafında, oluğunda kurumuş kan kalmış süngü.",
     true,
     true
    ],
    [
     "Eksik Fişekli Fişeklik",
     "Bir fişeği eksik, deftere işlenmemiş jandarma fişekliği.",
     true,
     false
    ],
    [
     "Saati Kazınmış Rapor",
     "O gecenin devriye raporunda saat hanesi bıçakla kazınmış kâğıt.",
     true,
     false
    ],
    [
     "Sobadaki Senet Külü",
     "Sobanın içinde, «kumar borcu» kelimeleri okunan yanık kâğıt.",
     false,
     false
    ],
    [
     "Kanlı Jandarma Çizmesi",
     "Karakolun arka odasında, burnunda kan sıçraması olan çizme.",
     false,
     true
    ],
    [
     "Emine'nin Nişan Yüzüğü",
     "Onbaşının boynunda ipe geçirilmiş taşsız gümüş yüzük; içinde «E.F.» kazılı.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 2,
   "tip": "Ferhat'ın kumar borcu Nazif'teymiş amirim. Raporundaki kazınmış saate bakın.",
   "banter": [
    [
     "hizir",
     "Ferhat taşkın gecesi karakoldan çıkmadı. Köy bunu ona hiç affetmedi, o da kendine."
    ],
    [
     "cetin",
     "Bir askerin silahı onun hafızasıdır amirim. Süngünün oluğuna bakmak lazım."
    ]
   ]
  },
  {
   "id": "kahvehane",
   "npcId": 413,
   "title": "Kahvehane",
   "tag": "KAHVEHANE",
   "icon": "fa-solid fa-mug-hot",
   "box": [
    32.0,
    34.5,
    11.5,
    15.5
   ],
   "name": "Kahveci Sabri",
   "age": 58,
   "gender": "male",
   "role": "Kahveci",
   "details": "Duvarında tebeşirle borç tahtası asılı, sandalyelerinin yarısı kırık köy kahvehanesi.",
   "greeting": "Bir acı kahve yapayım mı amirim? Bu köyde tatlısı kalmadı.",
   "floodLoss": "Karısı Hatice taşkında iki oğlunu kaybedince aklını yitirdi. Üç yıldır evde, pencereden göle bakıp oğullarını çağırıyor.",
   "personality": "Laf ebesi, şakacı, her şeyi duyan ama yorgun bir adam. Gülüşünün altında ağır bir keder taşır.",
   "daily": "Sabah ocağı yakarım, öğlen Hatice'ye çorba götürürüm, akşam köyün erkeklerine kahve pişiririm. Gece Hatice'nin kapısını kilitlerim, göle yürümesin diye.",
   "secret": "Ocağın arkasında fare zehri, arsenik saklıyor. Karısının göle yürüme ihtimalinden korktuğu geceler kendisi için de düşündüğü olmuş.",
   "alibi": "Kahvehaneyi gece yarısı kapattım, eve gidip Hatice'nin yanında oturdum.",
   "motive": "Nazif Bey kahvehanemi vergi borcuna karşılık alacaktı, beni herkesin önünde rezil etti.",
   "nervous": "O zehir fareler içindi! Fareler!",
   "guiltyLine": "*Cezveyi ocaktan alır, eli yanar, fark etmez* Hatice'nin ilacını o kahvehaneden kazanıyordum amirim... Ben sadece kahve pişirdim. Her akşam pişirdiğim kahveyi.",
   "weaponName": "arsenik",
   "weaponKeywords": [
    "arsenik",
    "zehir",
    "fare zehri",
    "kahve"
   ],
   "wound": "Mide içeriğinde yüksek doz arsenik; kahve telvesiyle karışık. Kusma ve kramp izleri.",
   "relations": {
    "410": "Mahmut'la her akşam tavla oynarız. Kaybeder ama hiç kızmaz. Köyün en sabırlı adamı.",
    "412": "Onbaşı burada kâğıt oynar, hep kaybeder. Nazif onu bir köpek gibi oynatırdı.",
    "505": "Necip Çavuş kahvehanenin süsüdür. Plevne'yi yüz kere anlattı, yüz kere dinledik.",
    "416": "Şükrüye Bacı Hatice'ye uyku ilacı verir. Parasını sonra alır, bazen hiç almaz."
   },
   "rounds": [
    [
     [
      "Bu kahvehaneyi ne zamandır işletiyorsun?",
      "Otuz yıl. Bu ocakta otuz yıldır ateş sönmedi. Taşkında bile söndürmedim, kurtulanlar burada ısındı."
     ],
     [
      "Cinayet gecesi kahvehanede ne oldu?",
      "Nazif geldi, borç tahtasının önünde durdu, herkesin borcunu yüksek sesle okudu. Benimkini en son okudu, «kahvehane benim artık» dedi."
     ],
     [
      "Kahvehaneyi saat kaçta kapattın?",
      "Gece yarısı. Herkes gittikten sonra. Ocağı külledim, kapıyı kilitledim, eve gittim."
     ],
     [
      "Taşkında kimi kaybettin?",
      "İki oğlumu, Kemal'le Hasan'ı. Karım Hatice'yi de kaybettim sayılır. Yaşıyor ama oğullarını hâlâ pencereden çağırıyor."
     ]
    ],
    [
     [
      "Nazif Bey o gece ne içti?",
      "Kahve, her zamanki gibi. Az şekerli. Sonra bir de rakı istedi, vermedim. «Vermezsen borcuna yazarım» dedi."
     ],
     [
      "Ocağın arkasındaki şişe ne?",
      "Fare zehri. Kahvehanede fare çok, unu kemiriyorlar. Şükrüye'den aldım."
     ],
     [
      "Kırık fincan neden çöplükte?",
      "Fincan kırılır amirim. Her gün bir tane kırılır. Kimin içtiği fincanı soruyorsanız bilmem."
     ],
     [
      "Nazif'ten sonra kim çıktı?",
      "Önce Nazif çıktı, sonra Onbaşı, sonra Mahmut. Necip Çavuş en son kalktı. Ben kapattım."
     ]
    ],
    [
     [
      "Bahçeye neden cezve gömdün?",
      "*Yüzü bozulur* Delindi. Delik cezveyi atmak yerine gömdüm. Babamın cezvesiydi, çöpe atamazdım."
     ],
     [
      "Nazif Bey'in tespihi neden sende?",
      "Masada unuttu. Saklıyordum, geri verecektim. Bir tanesi kırık, ben kırmadım."
     ],
     [
      "Hatice'yi neden geceleri kilitliyorsun?",
      "Göle yürümesin diye. İki kere kıyıda buldum onu, dizine kadar sudaydı, «oğullarım çağırıyor» diyordu."
     ],
     [
      "Arseniği kendin için mi aldın?",
      "*Uzun susar* Bazı geceler... Hatice ağlarken, düşündüm. Ama onu yalnız bırakamazdım. O yüzden ocağın arkasında duruyor."
     ]
    ],
    [
     [
      "Nazif seni neden rezil etti?",
      "Çünkü borcumu ödeyemedim. Hatice'nin ilacı, doktoru, kasabaya yolculuk... Hepsini Nazif'ten aldım. Faiziyle kahvehane gitti."
     ],
     [
      "Nazif'in son kahvesini kim pişirdi?",
      "Ben pişirdim. Her kahveyi ben pişiririm, ocak benim. Ama fincanı masaya kim götürdü? Yakup yardım ediyordu o akşam."
     ],
     [
      "Borç tahtasındaki adı kim sildi?",
      "Ben. Sabah. Ölünün borcu tahtada durmaz. Adet böyledir."
     ],
     [
      "Kahvehane kapanırsa ne yaparsın?",
      "Hatice'yle oturup göle bakarız. Başka ne yapacağız?"
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Kahvehanede o akşam herkes onu öldürmek istedi amirim, gözlerinden okudum. Ama biri cidden yaptı. Kim, ben söyleyemem."
     ],
     [
      "Hatice'ye ne söylemek isterdin?",
      "«Oğullarımız artık çağırmıyor, gel yat» derdim. Bir gün inanır belki."
     ],
     [
      "Nazif Bey'e üzüldün mü?",
      "Her müşteriye üzülürüm, borcunu ödemeyene bile. Ama gözyaşı dökmedim."
     ],
     [
      "Son sözün nedir Sabri?",
      "Ben kahve pişiririm, zehir değil. Zehir rafta duruyor, açın, bakın, eksik mi?"
     ]
    ]
   ],
   "murderStory": "Kahveci Sabri, Nazif Bey'in kahvehaneyi borcuna karşılık alacağını borç tahtasının önünde herkese ilan etmesini sindiremedi. Hatice'nin ilacını kazandığı tek yer elinden gidecekti. Kızıl Ay gecesi Nazif Bey'in son kahvesine ocağın arkasında sakladığı arsenikten bir tutam kattı. Adam kahvehaneden çıkıp iskeleye doğru yürürken midesi kasıldı ve iskelenin ucunda yere yığıldı. Sabri cezveyi bahçeye gömdü, fincanı kırıp çöplüğe attı, borç tahtasındaki adı sabah sildi. Eve dönüp Hatice'nin kapısını kilitledi ve ilk kez anahtarı kendi cebine değil, göle attı.",
   "clues": [
    [
     "Arsenik Şişesi",
     "Ocağın arkasına saklanmış, «fare zehri» etiketli, yarısı boş şişe.",
     true,
     true
    ],
    [
     "Nazif Bey'in Tespihi",
     "Kahvecinin çekmecesinde saklanan, kehribar tanelerinden biri kırık tespih.",
     true,
     false
    ],
    [
     "Kırık Kahve Fincanı",
     "Kahvehanenin arkasındaki çöplükte, dibinde tortu kalmış kırık fincan.",
     true,
     false
    ],
    [
     "Gömülmüş Cezve",
     "Kahvehane bahçesine yeni gömülmüş bakır cezve.",
     true,
     false
    ],
    [
     "Borç Tahtası",
     "Duvardaki tebeşir tahtada Nazif Bey'in adı silinmiş, altındaki borçlar duruyor.",
     false,
     false
    ],
    [
     "Hatice'nin İlaç Reçetesi",
     "Kasabadaki doktordan alınmış, «her gece iki kaşık» yazan buruşuk reçete.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Nazif Bey son kahvesini Sabri'nin ocağında içmiş amirim. Ocağın arkasına bakın.",
   "banter": [
    [
     "hizir",
     "Sabri'nin ocağı taşkında bile sönmedi. Kurtulanlar o ateşin başında ısındı."
    ],
    [
     "cetin",
     "Zehir sessiz silahtır amirim. Fincana, cezveye, kim neyi nereye götürdü, ona bakmalı."
    ]
   ]
  },
  {
   "id": "postane",
   "npcId": 414,
   "title": "Postane / Telgrafhane",
   "tag": "POSTANE / TELGRAFHANE",
   "icon": "fa-solid fa-envelope",
   "box": [
    17.7,
    31.5,
    9.4,
    13.9
   ],
   "name": "Posta Memuru Nadide",
   "age": 41,
   "gender": "female",
   "role": "Posta ve Telgraf Memuru",
   "details": "Telgraf direğinin teli kopmuş, rafları mektup dolu küçük postane.",
   "greeting": "Mektup mu getirdiniz, mektup mu soracaksınız? İkisi de buradan geçer, bilirim.",
   "floodLoss": "Taşkından iki gün önce şehre «bent çatlıyor, acil yardım» telgrafını o çekti. Cevap gelmedi. Annesi aşağı mahallede boğuldu.",
   "personality": "Meraklı, zeki, hızlı konuşan, herkesin sırrını bilen ama kendi sırrını kimseye söylemeyen bir kadın.",
   "daily": "Sabah posta arabasını karşılarım, mektupları ayırırım, telgraf çekerim. Akşam mektupları okurum... yani, adresleri okurum.",
   "secret": "Mektupları gizlice açıp okuyor. Taşkından önce çektiği telgrafın Nazif tarafından şehre hiç ulaştırılmadığını bir mektuptan öğrendi; kopyasını saklıyor.",
   "alibi": "Postanede gece geç saate kadar gelen mektupları ayırdım.",
   "motive": "Nazif Bey beni mektup açmakla suçlayıp görevden attıracak, yerime yeğenini koyacaktı.",
   "nervous": "Mühür mumu... o mumu ben dökmedim!",
   "guiltyLine": "*Mühür mumunu parmaklarında ezer* Annem o telgraf yüzünden öldü amirim. Benim çektiğim telgraf! Ben... ben o gece sadece mektup ayırdım, adresleri okudum.",
   "weaponName": "telgraf makinesi",
   "weaponKeywords": [
    "telgraf",
    "makine",
    "pirinç"
   ],
   "wound": "Şakakta köşeli, pirinç bir cisimle oluşmuş çökme kırığı; yarada pirinç talaşı.",
   "relations": {
    "403": "Saadet Hanım'ın kocasının yazdığı mektubun kopyası bende de var. Kimseye söylemedim, ona da.",
    "421": "Muhtar İsmet'in mektupları Nazif'inkilerle aynı mühürle gelir. Bu bir şey anlatır.",
    "402": "Lütfi Hoca'nın oğlu Yusuf bana şiir yazardı. Hoca bilmez. Mektupları hâlâ bende.",
    "503": "Bohçacı Zarife mektup taşır, dedikodu taşır. İkisini birbirinden ayırmak zor."
   },
   "rounds": [
    [
     [
      "Ne zamandır postanede çalışıyorsunuz?",
      "On iki yıl. Bu köyde okuma yazma bilen üç kadından biriyim. Biri Nuriye öğretmen, biri Saadet Hanım, biri ben."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Postanede gece geç saate kadar mektup ayırdım. Posta arabası ertesi sabah gidecekti."
     ],
     [
      "Nazif Bey postaneye gelir miydi?",
      "Her gün. Kendi mektuplarını kendi alırdı, kimse dokunmasın diye. Şehre telgraf çekerdi, hep şifreli."
     ],
     [
      "Taşkında kimi kaybettiniz?",
      "Annemi. Taşkından iki gün önce şehre «bent çatlıyor» telgrafı çektim. Cevap gelmedi. Annem aşağı mahalledeydi."
     ]
    ],
    [
     [
      "Telgraf neden cevapsız kaldı?",
      "Ben de yıllarca sordum. Sonra bir mektup okudum... yani, gördüm. Telgraf şehre hiç gitmemiş. Hat Nazif'in emriyle kesilmiş."
     ],
     [
      "Telgraf makinesi neden masadan düşmüş?",
      "Masanın ayağı kırık. Makine ağır. Sabah yerdeydi, ben kaldırdım. Köşesi ezilmiş."
     ],
     [
      "Yeniden mühürlenmiş zarf ne?",
      "Mühür bozulmuş geldi, ben yeniden mühürledim. Görevim bu."
     ],
     [
      "Nazif Bey o gece postaneye geldi mi?",
      "Gece mi? Postane gece kapalıdır. Ama... evet, biri kapıyı çaldı. Açmadım."
     ]
    ],
    [
     [
      "Mektupları açıp okuyor musunuz?",
      "*Kızarır* Bazılarını. Bu köyde herkesin sırrı bir mektupta. Ben okumazsam kim bilecek neler olduğunu?"
     ],
     [
      "Nazif'in sizi attıracağı mektubu okudunuz mu?",
      "Okudum. Şehre yazmış: «Posta memuru mektup açıyor, yerine yeğenim gelsin.» Yalan değildi, ama yeğeni okuma bilmez."
     ],
     [
      "Sahte telgraf kâğıdı ne?",
      "Numarası yok mu? Bazen hat bozulur, elle yazarım. Sahte değil, eksik."
     ],
     [
      "Telgrafın kopyası nerede?",
      "Bende. Annemin mezarına götürmedim, mezar yok, boş tabuta dua ettik. Kopyayı göğsümde taşıyorum."
     ]
    ],
    [
     [
      "Nazif'i postaneye sen mi çağırdın?",
      "Hayır. Ama ona bir not bıraktım: «Şehirden acil telgraf var.» Gelmesi için değil, korkması için."
     ],
     [
      "Posta arabasındaki leke ne?",
      "Arabacı tavuk taşır, kan olur. Ya da biri bir şey taşımış gece. Araba kapının önünde durur, herkes kullanabilir."
     ],
     [
      "Telgraf hattı neden şimdi kopuk?",
      "Fırtınada koptu dediler. Bence biri kesti. O gece şehre bir şey gitmesin istedi biri."
     ],
     [
      "Yusuf'un mektuplarını neden saklıyorsunuz?",
      "Çünkü bana yazılmış tek şiir onlar. Yusuf boğuldu, şiirler kaldı. Hocaya veremem, kalbi kırılır."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Muhtar İsmet'in mektupları Nazif'in mührüyle gelirdi. İkisi aynı kâseden yiyordu. Biri ötekini zehirledi mi bilmem."
     ],
     [
      "Annenizin ölümünden kimi sorumlu tutuyorsunuz?",
      "Hattı kesen eli. O eli de, kesmesini emreden ağzı da biliyorum. Ağız sustu artık."
     ],
     [
      "Görevden atılırsanız ne yaparsınız?",
      "Bilmem. Bu köyde kadın memur olmaz derler. Ben oldum. Bir de dul kalmadan yaşlanacağım galiba."
     ],
     [
      "Son sözünüz nedir Nadide?",
      "Ben harfleri taşırım amirim, ölümü değil. Ama mektuplar konuşur. Okumak isterseniz rafta hepsi var."
     ]
    ]
   ],
   "murderStory": "Posta Memuru Nadide, Nazif Bey'in kendisini görevden attıracağını okuduğu gece, taşkından önce çektiği telgrafın da onun emriyle yolda kesildiğini öğrendi. Annesi o telgraf cevapsız kaldığı için ölmüştü. Kızıl Ay gecesi Nazif Bey'e «şehirden acil telgraf var» diye not bıraktı. Adam postaneye gelip sahte telgrafı okumak için eğildiğinde Nadide ağır pirinç telgraf makinesini kaldırıp şakağına indirdi. Cesedi posta arabasına yükleyip iskeleye götürdü. Döndüğünde telgraf hattını kesti; o gece köyden şehre tek bir haber gitmesin istedi.",
   "clues": [
    [
     "Kanlı Telgraf Makinesi",
     "Masadan düşmüş, pirinç gövdesinin köşesi kanlı telgraf makinesi.",
     true,
     true
    ],
    [
     "Taze Mühür Mumu",
     "Yeniden mühürlenmiş, mumu henüz sertleşmemiş kırmızı mühürlü zarf.",
     true,
     false
    ],
    [
     "Açılmış Mektup",
     "Nazif Bey'in şehre yazdığı, Nadide'nin görevden alınmasını isteyen mektup.",
     true,
     false
    ],
    [
     "Sahte Telgraf Kâğıdı",
     "Şehirden gelmiş gibi yazılmış ama telgraf numarası olmayan kâğıt.",
     true,
     false
    ],
    [
     "Posta Arabasındaki Leke",
     "Posta arabasının tahta kasasında kurumuş kan izi.",
     false,
     true
    ],
    [
     "Cevapsız Telgrafın Kopyası",
     "Üç yıl önce yazılmış, «bent çatlıyor, acil yardım» diyen telgraf kopyası.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 2,
   "tip": "Nadide mektupları okuyormuş amirim. Telgraf makinesinin köşesine dikkat edin.",
   "banter": [
    [
     "hizir",
     "Taşkından önce Nadide'nin telgrafını ben de duydum. Cevap gelmeyince herkes umudu kesti."
    ],
    [
     "cetin",
     "Mektuplar insanları anlatır Reis. Kim kime ne yazmış, o rafta saklı."
    ]
   ]
  },
  {
   "id": "ahir",
   "npcId": 415,
   "title": "Ahır",
   "tag": "AHIR",
   "icon": "fa-solid fa-horse",
   "name": "Seyis Bilal",
   "age": 23,
   "gender": "male",
   "role": "Seyis",
   "details": "Çatısının yarısı çökmüş, samanlığı ıslak, içinde iki zayıf atın durduğu taş ahır.",
   "greeting": "Atlar yabancıdan ürker, yavaş yürüyün. Ben de ürkerim aslında.",
   "floodLoss": "Taşkında on yaşındaki kardeşi Ali ahırın çatısına tırmanmıştı; çatı çöktü. Bilal onu çekip çıkardığında nefes almıyordu.",
   "personality": "Çekingen, kekeleyen, atlara insanlardan çok güvenen genç bir seyis. Sırtındaki kırbaç izlerinden utanır.",
   "daily": "Sabah atları sularım, tımar ederim, samanı çeviririm. Akşam Ali'nin oyuncak atını cebime koyar, ahırda uyurum. Evim yok, ahır evim.",
   "secret": "Nazif'in yıllardır vermediği ücretini almak için samanlığa gizlice para biriktiriyor; Nazif'in atlarından birini satıp köyden kaçmayı planlıyordu.",
   "alibi": "Samanlıkta uyuyordum, atların yanında.",
   "motive": "Nazif Bey beni kırbaçladı, ücretimi vermedi. Atlarımı da satıp beni sokağa atacaktı.",
   "nervous": "Kırbaçtaki kan atın kanı, atın! Topal kısrak yaralandı!",
   "guiltyLine": "*Sırtını duvara yaslar, kekelemesi artar* O... o adam beni atların önünde dövdü amirim. Ali'nin ahırında. Ben... ben samanlıkta uyuyordum, uyuyordum dedim.",
   "weaponName": "deri kırbaç",
   "weaponKeywords": [
    "kırbaç",
    "kirbac",
    "kayış"
   ],
   "wound": "Boyunda örgü desenli ince bir kayışla oluşmuş boğma izi; deride at kılı.",
   "relations": {
    "504": "Yakup benim tek arkadaşım. İkimiz de taşkın yetimiyiz. Geceleri yıldız sayarız.",
    "417": "Halim Usta atların nalını parasız çakar. Bana «oğlum» der, benden başka kimse demez.",
    "403": "Saadet Hanım'ın arabacısı gitti, atları bana bıraktı. Para veremiyor ama ekmek veriyor.",
    "412": "Onbaşı Ferhat Nazif'in emriyle beni ahıra kilitledi bir kere. Üç gün."
   },
   "rounds": [
    [
     [
      "Ne zamandır seyislik yapıyorsun?",
      "On... on iki yaşımdan beri. Babam da seyisti. Nazif Bey babamı da çalıştırdı, ücretini de vermedi."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "Samanlıkta uyuyordum. Atların yanında. Kızıl ay doğunca kısrak huysuzlandı, kalkıp okşadım, yine yattım."
     ],
     [
      "Nazif Bey'in seyisi miydin?",
      "Evet. Dört yıl. Atlarını ben bakardım. Bana «hayvan» derdi, atlarına isim koymuştu."
     ],
     [
      "Taşkında kimi kaybettin?",
      "Kardeşim Ali'yi. Ahırın çatısına çıkmıştı, su yükselmesin diye. Çatı çöktü. Onu ben çıkardım, nefes almıyordu."
     ]
    ],
    [
     [
      "Kırbaçtaki kan kimin?",
      "Atın! Topal kısrak çite takıldı, bacağı kanadı. Kırbacı ona hiç vurmam, sardım sadece."
     ],
     [
      "Nazif'in eyeri neden çamurlu?",
      "Akşam atına bindi, iskeleye gitti, döndü. Çamur iskeleden. Ben silmedim daha."
     ],
     [
      "Gece atlar neden huysuzlandı?",
      "Biri ahıra girdi. Ayak sesi duydum, karanlıktı. Kalkınca gitmişti. Kokusunu atlar tanıdı, ben tanımadım."
     ],
     [
      "Kapıdaki kanlı el izi kimin?",
      "Bilmiyorum... Benim olabilir, kısrağı sardığımda elim kanlıydı. Ya da başkasının."
     ]
    ],
    [
     [
      "Samanlıktaki para kesesi kimin?",
      "*Yüzü kızarır* Benim. Dört yıllık ücretim. Nazif vermedi, ben... ben azar azar aldım. Çalmak değil, hakkımı almak."
     ],
     [
      "Köyden kaçmayı mı planlıyordun?",
      "Evet. Bir at alıp gidecektim. Kasabada seyis lazım diyorlar. Ali'nin mezarını bırakmak zor ama."
     ],
     [
      "Sırtındaki izler nereden?",
      "*Gömleğini düzeltir* Nazif'in kırbacından. Bir gece atı geç eyerledim. Bütün köy duydu, kimse gelmedi."
     ],
     [
      "Kırık nal nereden geldi?",
      "Yolda bulmuşlar mı? Nazif'in atının nalı. O akşam iskelede kopmuş olmalı. Halim Usta'ya götürecektim."
     ]
    ],
    [
     [
      "Nazif o gece ahıra geldi mi?",
      "Geldi. Gece yarısından önce. Atını istedi, «yarın şehre satıyorum hepsini» dedi. Seni de satarım dedi, güldü."
     ],
     [
      "Atları satsaydı sen ne olacaktın?",
      "Hiç. Evim yok, ailem yok. Ahır olmazsa ben de olmam. Ali'nin mezarının yanında yatardım."
     ],
     [
      "Kırbacı neden samanlığa attın?",
      "Görmek istemiyorum onu. Her baktığımda sırtım yanıyor. Saklamadım, attım."
     ],
     [
      "Ali'nin oyuncak atı neden cebinde?",
      "Onu ben oydum, tahtadan. Ali çatıya çıkarken cebindeydi. Hep yanımda taşırım."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Gece ahıra gelen adamdan. Kokusunu atlar tanıdı, kişnemediler. Yani tanıdık biri. Köyden biri."
     ],
     [
      "Kendini suçlu hissediyor musun?",
      "Ali için evet. Her gün. Nazif için... bilmem. Kimse onun için suçlu hissetmez bence."
     ],
     [
      "Şimdi ne yapacaksın?",
      "Atlara bakacağım. Kimse almazsa ben bakarım. Onlar da benim gibi, sahipsiz."
     ],
     [
      "Son sözün nedir Bilal?",
      "Ben kırbaç yedim amirim, kırbaç sallamadım. Atlarıma bile vurmam. Adama nasıl vurayım?"
     ]
    ]
   ],
   "murderStory": "Seyis Bilal, dört yıl boyunca ücretini alamadığı, atların önünde kırbaçlandığı Nazif Bey'in atları satıp kendisini de sokağa atacağını o akşam öğrendi. Kızıl Ay gecesi Nazif Bey atını almak için ahıra geldiğinde Bilal ona eyeri uzattı, adam arkasını dönünce deri kırbacı boğazına doladı ve bütün gücüyle sıktı. Atlar kişnemedi, onu tanıyorlardı. Cesedi Nazif'in kendi atına yükleyip iskeleye götürdü; dönüşte atın nalı koptu. Kırbacı samanlığa attı, kardeşi Ali'nin oyuncak atını avucunda sıkarak sabaha kadar ağladı.",
   "clues": [
    [
     "Kanlı Deri Kırbaç",
     "Samanlığa atılmış, ucunda ve sapında insan kanı olan deri kırbaç.",
     true,
     true
    ],
    [
     "Çamurlu Eyer",
     "Nazif Bey'in atına ait, iskele çamuru ve kan izi olan eyer.",
     true,
     false
    ],
    [
     "Samanlıktaki Para Kesesi",
     "Saman balyalarının arasına gömülmüş, içinde gümüş para olan kese.",
     true,
     false
    ],
    [
     "Ahır Kapısındaki Leke",
     "Ahırın tahta kapısında, el yüksekliğinde kanlı avuç izi.",
     false,
     true
    ],
    [
     "Kırık At Nalı",
     "Ahırdan iskeleye giden yolda bulunan, yeni kopmuş at nalı.",
     false,
     false
    ],
    [
     "Tahta Oyuncak At",
     "Seyisin cebinden düşmüş, elde oyulmuş küçük tahta at.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 2,
   "tip": "Bilal Nazif Bey'in seyisiymiş amirim, sırtında kırbaç izleri var. Samanlığa bakın.",
   "banter": [
    [
     "hizir",
     "Bilal kardeşini kendi elleriyle enkazdan çıkardı. O günden beri insanlardan çok atlarla konuşur."
    ],
    [
     "cetin",
     "Atlar sahibini tanır amirim. Gece ahıra kim girdiyse atlar onu biliyor."
    ]
   ],
   "box": [
    2.9,
    33.3,
    15.9,
    19.0
   ]
  },
  {
   "id": "aktar",
   "npcId": 416,
   "title": "Aktar",
   "tag": "AKTAR",
   "icon": "fa-solid fa-mortar-pestle",
   "name": "Aktar Şükrüye",
   "age": 67,
   "gender": "female",
   "role": "Aktar ve Şifacı",
   "details": "Tavanından kuru ot demetleri sarkan, rafları cam kavanoz dolu dar aktar dükkânı.",
   "greeting": "Gel evladım, yüzün solgun. Uykusuzluğa ıhlamur, kedere hiçbir ot yok ama.",
   "floodLoss": "Taşkından sonra köye yayılan ishal salgınında elinden on bir çocuk geçti; dokuzunu kurtardı, ikisini kurtaramadı. Biri kendi torunu Elif'ti.",
   "personality": "Bilge, ağır konuşan, otlarla ilgili her şeyi bilen, köylünün hem sevdiği hem korktuğu yaşlı şifacı.",
   "daily": "Sabah dağa çıkıp ot toplarım, öğlen kuruturum, akşam derdi olan kapımı çalar. Kimine ıhlamur, kimine dua, kimine sus derim.",
   "secret": "Satış defterine sonradan isim ekledi; kime zehirli ot verdiğini değiştirdi. Nuriye öğretmene ve Hatice'ye uyku için haşhaş veriyor.",
   "alibi": "Dükkânımda otları kuruttum, sonra yattım. Dükkânın arkasında yatarım.",
   "motive": "Nazif Bey beni cadılıkla suçlayıp dükkânımı yaktıracaktı. Salgında ölen çocukları bana yıkacaktı.",
   "nervous": "Defterime bakın, kime ne sattıysam yazdım!",
   "guiltyLine": "*Havanın tokmağını bırakır* Otlar şifadır evladım, ama her şifa bir zehirdir de. Ben ömrümde... ömrümde kimseye zarar vermedim. Defterime bakın.",
   "weaponName": "banotu",
   "weaponKeywords": [
    "banotu",
    "zehir",
    "ot",
    "tohum"
   ],
   "wound": "Kanda yüksek miktarda banotu zehri; göz bebekleri aşırı büyümüş, kalp durması.",
   "relations": {
    "404": "Nuriye öğretmen taşkından beri uyuyamıyor. Ona ıhlamurla biraz haşhaş veririm. Çok değil.",
    "413": "Sabri'nin karısı Hatice'ye de uyku ilacı veririm. Sabri parasını sonra öder, bazen ödemez.",
    "411": "Hayriye'ye kına, sabun otu veririm. Hamamda kadınlar benim otlarımla yıkanır.",
    "418": "Kevser'in küçük kızı salgında benim kucağımda yaşadı. Kevser bunu unutmaz."
   },
   "rounds": [
    [
     [
      "Ne zamandır şifacılık yapıyorsunuz?",
      "Kırk beş yıl evladım. Anam da şifacıydı. Bu köyde doktor yok, ben varım."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Dükkânımda. Otları kuruttum, kavanozları düzenledim. Dükkânın arkasında yatarım, kızıl ayı pencereden seyrettim."
     ],
     [
      "Nazif Bey dükkâna gelir miydi?",
      "Gelirdi. Mide ağrısı vardı, her akşam ilacını benden alırdı. Bir yandan ilacımı içer, bir yandan bana cadı derdi."
     ],
     [
      "Taşkından sonra neler yaşadınız?",
      "Salgın geldi. Su bozuldu, çocuklar ishalden kırıldı. On bir çocuk elimden geçti. Dokuzu yaşadı. Biri torunum Elif'ti, o yaşamadı."
     ]
    ],
    [
     [
      "Banotu kavanozu neden boş?",
      "Banotu diş ağrısına, öksürüğe birebirdir. Az verirsen şifa, çok verirsen ölüm. Kime ne verdim, defterde."
     ],
     [
      "Satış defterinde neden farklı mürekkep var?",
      "Mürekkep biter, başka hokka açarım. Eski defter, eski el."
     ],
     [
      "Nazif'in ilacını o gece kim hazırladı?",
      "Ben hazırladım. Her akşam olduğu gibi. Şişeyi kapıya koydum, adamı aldı, içti mi bilmem."
     ],
     [
      "Havandaki siyah toz ne?",
      "Ezilmiş tohum. Haşhaş olabilir, çörekotu olabilir, banotu olabilir. Hepsi siyah, hepsi tohum."
     ]
    ],
    [
     [
      "Satış defterine sonradan isim mi eklediniz?",
      "*Uzun susar* Ekledim. Kimseyi korumak için değil, kendimi korumak için. Nazif beni cadı diye ihbar edecekti, defter delil olacaktı."
     ],
     [
      "Cadılık ihbarı neydi?",
      "Salgında ölen çocukları bana yıkacaktı. «Kadın otla zehirledi» diyecekti. Bu köyde cadı yakılmaz artık, ama dükkân yakılır."
     ],
     [
      "Nuriye öğretmene ne veriyorsunuz?",
      "Uyusun diye haşhaş. Çok az. Taşkından beri gözü kapanmıyor, ölü çocukların yoklamasını alıyor rüyasında."
     ],
     [
      "Torununuzu neden kurtaramadınız?",
      "*Gözleri dolar* Su. Temiz su yoktu. Bent yıkılınca kuyular göl suyuyla doldu. Ben ot verdim, su veremedim."
     ]
    ],
    [
     [
      "Nazif'in ilacına bir şey katıldı mı?",
      "Benim elimden değil. Şişe gece kapıda durdu, kim geçtiyse dokunabilir. Kapım kilitsizdir, derdi olan her saat gelir."
     ],
     [
      "Nazif sizi gerçekten ihbar edecek miydi?",
      "Taslağını gördüm. Kendi eliyle yazmış: «Köyde büyücü bir kadın var.» Ben büyücüysem bu köy niye hâlâ ölüyor?"
     ],
     [
      "Gece dükkâna kim geldi?",
      "Gece yarısından sonra kapı çalındı. Açmadım, yaşlıyım. Sabah eşikte ıslak ayak izi vardı."
     ],
     [
      "Hangi otu kim aldı son hafta?",
      "Ihlamuru Nuriye, haşhaşı Sabri, kınayı Hayriye, banotunu... banotunu defterde yazıyor, oradan bakın."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Zehir kadın silahıdır derler. Yalan. Zehir korkağın silahıdır. Bu köyde korkak çok."
     ],
     [
      "Ölüme şifa var mı?",
      "Yok evladım. Ama yasın otu var: zaman. O da acı, o da yavaş."
     ],
     [
      "Torununuz için ne dilersiniz?",
      "Elif'in mezarına bir gül diktim. Açmıyor. Açsın isterim, bir kere."
     ],
     [
      "Son sözünüz nedir Şükrüye?",
      "Ben kırk beş yıl can kurtardım. Bir can aldıysam bilin ki on iki can vermişim önce. Ama almadım, defterime bakın."
     ]
    ]
   ],
   "murderStory": "Aktar Şükrüye, Nazif Bey'in salgında ölen çocukları ona yıkıp kendisini cadılıkla ihbar edeceğini, dükkânını yaktıracağını öğrendiğinde kırk beş yıl şifa dağıttığı ellerine ilk kez zehir aldı. Kızıl Ay gecesi Nazif Bey'in her akşam içtiği mide ilacına bol miktarda banotu tohumu kattı. Banotu adamın aklını aldı; Nazif Bey sendeleyerek iskeleye yürüdü, kızıl ayla konuşur gibi bağırdı ve iskelenin ucunda düşüp kaldı. Şükrüye boş kavanozu rafın arkasına itti, satış defterine başkalarının adını ekledi ve torunu Elif'in mezarına gidip sabaha kadar dua etti.",
   "clues": [
    [
     "Boş Banotu Kavanozu",
     "Rafın en arkasına itilmiş, dibinde birkaç tohum kalan cam kavanoz.",
     true,
     true
    ],
    [
     "İlaç Şişesi Tortusu",
     "Nazif Bey'in ilaç şişesinin dibinde siyah tohum kalıntısı.",
     true,
     false
    ],
    [
     "Aktar Satış Defteri",
     "Son sayfalarında farklı mürekkeple sonradan eklenmiş isimler olan defter.",
     true,
     false
    ],
    [
     "Havan ve Tokmak",
     "İçinde ezilmiş siyah tohum tozu kalmış pirinç havan.",
     true,
     false
    ],
    [
     "Cadılık İhbar Taslağı",
     "Nazif Bey'in eliyle yazılmış, «köyde büyücü bir kadın var» diye başlayan taslak.",
     false,
     false
    ],
    [
     "Elif'in Kurutulmuş Gülü",
     "Bir kitabın arasında saklanan, solmuş küçük gül ve yanında çocuk eliyle yazılmış «nine».",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 2,
   "tip": "Nazif Bey her akşam Şükrüye'den ilaç alırmış amirim. Kavanozlara bakmak lazım.",
   "banter": [
    [
     "hizir",
     "Salgında Şükrüye Nine üç gün uyumadı. Kurtardığı çocuklar şimdi onu cadı diye anıyor, ne vefasızlık."
    ],
    [
     "cetin",
     "Zehrin izi defterde de olur amirim. Mürekkep farkına dikkat."
    ]
   ],
   "box": [
    25.3,
    48.6,
    10.7,
    15.7
   ]
  },
  {
   "id": "demirci",
   "npcId": 417,
   "title": "Demirci Ocağı",
   "tag": "DEMİRCİ",
   "icon": "fa-solid fa-hammer",
   "name": "Demirci Halim",
   "age": 40,
   "gender": "male",
   "role": "Demirci",
   "details": "Çatısının yarısı kömür isinden kararmış, örsü kapının önüne çıkarılmış demirci ocağı.",
   "greeting": "Ocak yanıyor, demir sıcak. Uzak durun, kıvılcım sıçrar. Beş çocuğum var, ellerimi kaybedemem.",
   "floodLoss": "En büyük oğlu Musa taşkın gecesi bendin başında kum torbası taşıyordu. On dört yaşındaydı. Cesedi bulunamadı.",
   "personality": "İri yapılı, az konuşan, sözünü çekiçle vurur gibi söyleyen, ama çocuklarından bahsedince sesi kısılan bir adam.",
   "daily": "Gün doğarken ocağı yakarım, nal çakarım, saban demiri döverim. Akşam dört çocuğuma ekmek götürürüm. Musa'nın yerini kimse doldurmaz, ama işi bölüştük.",
   "secret": "Taşkından sonra yıkık bendin demir parçalarını gizlice söküp eritti ve sattı. Devletin malıydı, Nazif biliyordu.",
   "alibi": "Ocağın başındaydım, Onbaşı'nın süngüsünü biledim, sonra yattım.",
   "motive": "Nazif Bey kömür borcum yüzünden örsümü ve ocağımı haczettirecekti. Beş çocuğum aç kalacaktı.",
   "nervous": "Pas da kırmızıdır amirim, pas!",
   "guiltyLine": "*Çekiç sapını avucunda sıkar* Musa'm o bendin başında öldü... Bendin parasını yiyen adam bana borç senedi uzattı. Ben... ben o gece demir dövdüm, sesimi bütün köy duydu.",
   "weaponName": "demirci çekici",
   "weaponKeywords": [
    "çekiç",
    "cekic",
    "örs"
   ],
   "wound": "Kafatasında kare yüzlü ağır bir çekiçle oluşmuş çökme kırığı; yarada kömür isi.",
   "relations": {
    "412": "Onbaşı'nın süngüsünü o gece biledim. Her ay bilerim, deftere de yazarım.",
    "415": "Bilal'in atlarının nalını parasız çakarım. Musa'yla aynı yaşta olsaydı... neyse.",
    "501": "Dursun Usta bendi yaparken demirlerini ben döverdim. «Bu demir yetmez» dedi, Nazif dinlemedi.",
    "418": "Kevser'in fırınının kapısını ben yaptım. Para almadım, ekmek aldım."
   },
   "rounds": [
    [
     [
      "Ne zamandır demircilik yapıyorsun?",
      "Yirmi beş yıl. Babamın örsü bu. Köyün bütün nalı, bütün sabanı bu örsten çıktı."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "Ocaktaydım. Onbaşı'nın süngüsünü biledim, gece yarısına kadar saban demiri dövdüm. Çekiç sesimi duymayan yoktur."
     ],
     [
      "Nazif Bey'le aranda ne vardı?",
      "Kömür borcu. Kömürü ondan alırdım, faizle. Borç örsün değerini geçti. Haciz kâğıdı geldi."
     ],
     [
      "Taşkında kimi kaybettin?",
      "Musa'yı. En büyüğüm. On dört yaşındaydı, bendin başında kum torbası taşıyordu. Göl onu vermedi."
     ]
    ],
    [
     [
      "Süngü bileme kaydı ne zaman?",
      "O akşam. Onbaşı getirdi, biledim, aldı gitti. Deftere yazdım. Saat yazmam ama akşamdı."
     ],
     [
      "Ocağın külünde yanık sap ne?",
      "Kırık çekiç sapı. Çekiç sapı kırılır, yakarım. Odun pahalı."
     ],
     [
      "Önlüğündeki leke ne?",
      "Pas, kıvılcım, kömür. Demircinin önlüğü haritadır. Hangisi kan diyorsunuz?"
     ],
     [
      "Gece yarısından sonra ne yaptın?",
      "Yattım. Ocak soğurken uyurum. Ama bir saat sonra iskeleden bir bağırış duydum, kalkmadım."
     ]
    ],
    [
     [
      "Örsün altında ne saklıyorsun?",
      "*Yüzü gerilir* Eski çekiç başı. Sapı kırılınca altına koydum. Demir atılmaz."
     ],
     [
      "Bendin demirlerini sen mi söktün?",
      "*Uzun susar* Söktüm. Bent zaten yıkıktı. Demir orada paslanacaktı. Erittim, sattım, çocuklarıma ekmek aldım. Nazif biliyordu."
     ],
     [
      "Nazif bunu biliyor muydu?",
      "Biliyordu. «Devlet malını çaldın, seni hapse attırırım» dedi. Bent parasını yiyen adam bana hırsız dedi."
     ],
     [
      "Bendin demiri neden yetmedi?",
      "Çünkü ucuz demir aldı Nazif. Dursun Usta «bu demir bendi tutmaz» dedi. Ben de söyledim. Kimse dinlemedi."
     ]
    ],
    [
     [
      "Nazif'i o gece iskelede gördün mü?",
      "Gördüm. Kömür borcunu konuşmaya gittim. Parayı uzattım, yetmedi. «Örsünü yarın alırım» dedi."
     ],
     [
      "Ne kadar ödedin?",
      "Elimde ne varsa. Musa'nın kışlık parası da vardı içinde. Saydı, güldü."
     ],
     [
      "Çekiç neden sapsız?",
      "Dedim ya, kırıldı. O gece kırıldı. Demir döverken."
     ],
     [
      "Çocukların o gece neredeydi?",
      "Evde, karımla. Onları karıştırmayın. Musa'dan sonra karım dışarı çıkmaz, çocukları da çıkarmaz."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Bendin parasını yiyenleri sorun. Nazif yalnız değildi. Muhtar da yedi, başkaları da."
     ],
     [
      "Musa'ya ne söylemek isterdin?",
      "«Torbayı bırak, eve gel» derdim. O gece demedim. Ben de oradaydım, ben de torba taşıyordum."
     ],
     [
      "Örsünü kaybetseydin ne yapardın?",
      "Ellerim var. Ama ellerle ekmek çıkmaz bu köyde. Göçerdik. Musa'nın göle bakan yerini bırakıp gitmek... zor."
     ],
     [
      "Son sözün nedir Halim?",
      "Ben demir döverim amirim, kafa değil. Çekicimin sesini bütün köy duydu, sorun."
     ]
    ]
   ],
   "murderStory": "Demirci Halim, bendin parasını yiyen Nazif Bey'in kendisine kömür borcu yüzünden haciz kâğıdı uzatmasını, oğlu Musa'nın o bendin başında ölmüşken kaldıramadı. Kızıl Ay gecesi borcunu ödemek bahanesiyle iskeleye gitti ve elindeki son parayı, Musa'nın kışlık parasını da uzattı. Nazif Bey parayı sayıp gülünce Halim belinden ağır demirci çekicini çekip adamın başına indirdi. Sapı kırıldı. Çekiç başını örsün altına sakladı, sapı ocakta yaktı. Eve döndü, çocuklarının başında sabaha kadar oturdu.",
   "clues": [
    [
     "Örsün Altındaki Çekiç Başı",
     "Örsün kaidesinin altına saklanmış, yüzeyinde kan ve saç kalan çekiç başı.",
     true,
     true
    ],
    [
     "Yanmış Çekiç Sapı",
     "Ocağın küllerinde, kırık ucu hâlâ seçilebilen yanık sap parçası.",
     false,
     false
    ],
    [
     "Kömür Borcu Senedi",
     "Nazif Bey'in mührüyle kömür borcunu ve örsün haczini gösteren senet.",
     true,
     false
    ],
    [
     "Süngü Bileme Kaydı",
     "Demircinin defterinde «Onbaşı Ferhat - süngü bileme» yazan o geceki kayıt.",
     true,
     false
    ],
    [
     "Önlükteki Leke",
     "Demircinin deri önlüğünde, kıvılcım izlerinden farklı damla şeklinde kan.",
     false,
     true
    ],
    [
     "Erimiş Bent Demiri",
     "Ocağın arkasında, üzerinde hâlâ bent cıvatasının izi seçilen külçe demir.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 2,
   "tip": "Halim'in örsü haczedilecekmiş amirim. Örsün altına ve ocağın küllerine bakmak lazım.",
   "banter": [
    [
     "hizir",
     "Halim'in oğlu Musa taşkın gecesi bende kum torbası taşıyordu. Elinden tutamadım."
    ],
    [
     "cetin",
     "Ağır bir çekiç kare iz bırakır Reis. Otopsiyle karşılaştıralım."
    ]
   ],
   "box": [
    20.3,
    53.7,
    5.2,
    14.4
   ]
  },
  {
   "id": "firin",
   "npcId": 418,
   "title": "Fırın",
   "tag": "FIRIN",
   "icon": "fa-solid fa-bread-slice",
   "name": "Fırıncı Kevser",
   "age": 38,
   "gender": "female",
   "role": "Fırıncı",
   "details": "Taş fırınının ağzı hâlâ sıcak, kapısının yarısı kırık, rafları boşalmış köy fırını.",
   "greeting": "Ekmek sıcak, ama bu köyde parayla ekmek alan kalmadı. Siz alır mısınız?",
   "floodLoss": "Kocası İbrahim taşkın gecesi fırının hamurunu kurtarmaya döndü; fırının duvarı üstüne çöktü. İki kızıyla yalnız kaldı.",
   "personality": "Çalışkan, sert, kızları için aslan kesilen, ağlamayı unutmuş gibi davranan genç bir dul.",
   "daily": "Gece ikide hamur yoğururum, sabah fırını yakarım, gün ağarırken köyün ekmeği çıkar. Elif bana yardım eder, küçük Zehra uyur.",
   "secret": "Hüsnü'nün ambardan gizlice sattığı vergi buğdayından un alıyor; yarı fiyatına. Ekmeği bu yüzden hâlâ ucuz.",
   "alibi": "Gece ikide hamur yoğurmaya başladım, kızım Elif yanımdaydı.",
   "motive": "Nazif Bey on beş yaşındaki kızımı hizmetçi diye şehre götürecekti. Borcuma karşılık.",
   "nervous": "Kızımı karıştırmayın, o bir şey bilmiyor!",
   "guiltyLine": "*Hamur teknesine tutunur* Kızımı götürecekti... Şehirde «hizmetçi» diye ne yaptıklarını biliyor musunuz amirim? Ben... ben hamur yoğurdum, her gece yoğurduğum gibi.",
   "weaponName": "fırın küreği",
   "weaponKeywords": [
    "kürek",
    "kurek",
    "fırın"
   ],
   "wound": "Başta geniş, yassı tahta bir cisimle oluşmuş çok sayıda darbe; yarada un ve odun külü.",
   "relations": {
    "406": "Hüsnü bana yarı fiyatına un verir. Nereden geldiğini sormam. Çocuklar ekmek yiyor, o kadar.",
    "409": "Fadime'nin değirmeninde öğütülür unum. İkimiz de dulu, ikimiz de çocuk büyütüyoruz.",
    "404": "Elif'im Nuriye öğretmenin yardımcısıydı. Okuma biliyor, küçüklere harf öğretiyordu. Nazif onu götürecekti.",
    "416": "Şükrüye Nine küçük kızım Zehra'yı salgından kurtardı. Ömrüm boyunca ona borçluyum."
   },
   "rounds": [
    [
     [
      "Ne zamandır fırıncılık yapıyorsunuz?",
      "On yedi yaşında gelin geldiğimden beri. Fırın kocamındı. Taşkından sonra ben devraldım. Kadın fırıncı olmaz dediler, oldum."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Fırındaydım. Gece ikide hamur yoğurmaya başladım. Elif yanımdaydı, Zehra arkada uyuyordu."
     ],
     [
      "Nazif Bey'le aranızda ne vardı?",
      "Un borcu. Taşkından sonra unu ondan aldım, faizle. Şimdi borcuma karşılık kızımı istiyordu."
     ],
     [
      "Kocanızı nasıl kaybettiniz?",
      "Taşkın gecesi hamur teknesini kurtarmaya döndü. «Yarın köy ne yiyecek» dedi. Duvar üstüne çöktü. Hamur kurtuldu, İbrahim kurtulmadı."
     ]
    ],
    [
     [
      "Kızınızı neden götürecekti?",
      "«Şehirde bir konağa hizmetçi lazım» dedi. On beş yaşında. Borcu öyle kapatacakmış. O konakları herkes bilir."
     ],
     [
      "Fırının küllerinde yanan kürek ne?",
      "Eski kürek, çatlamıştı. Fırına attım. Odun pahalı, Nazif koruya yasak koydu."
     ],
     [
      "Hamur teknesindeki leke ne?",
      "Elimi kestim, ekmek bıçağıyla. Kan hamura karışmasın diye unla örttüm."
     ],
     [
      "Fırından iskeleye giden izler kimin?",
      "Benim. Sabah iskeleye ekmek götürürüm, Hüsnü'ye. İki farklı ayak izi mi? Elif de gelir bazen."
     ]
    ],
    [
     [
      "Unu nereden alıyorsunuz?",
      "*Yüzü kızarır* Hüsnü'den. Yarı fiyatına. Ambardaki buğdaydan olduğunu biliyorum. Çocuklar aç, ben sormuyorum."
     ],
     [
      "Elif'in yazdığı not ne?",
      "*Gözleri dolar* «Anne beni verme» yazmış. Gece yastığımın altına koymuş. Nereden bulduysanız geri verin."
     ],
     [
      "Nazif o gece fırına geldi mi?",
      "Geldi. «Yarın sabah kızı hazırla» dedi. Kapıda durdu, Elif'e baktı. O bakışı unutmam."
     ],
     [
      "Odun yasağı ne zaman konuldu?",
      "Geçen kış. Koruluk Nazif'in olmuş, tapuyla. Fırın odunsuz yanmaz. Gece gizlice odun keserim."
     ]
    ],
    [
     [
      "Nazif'i fırına siz mi çağırdınız?",
      "Hayır. Kendisi geldi dedim. Ama gece yarısı yine gelmesini ben istedim. «Kızımı konuşalım» dedim. Gelmedi... yani, bilmiyorum."
     ],
     [
      "Elif o gece ne yaptı?",
      "Elif uyuyordu. Hayır, yanımdaydı. Hamur yoğuruyorduk. Onu karıştırmayın, ne olur."
     ],
     [
      "Leyla neden Elif'in ağladığını söylüyor?",
      "Elif her gece ağlıyor amirim. Babası öldüğünden beri. Bir de götürüleceğini öğrendiğinden beri."
     ],
     [
      "Borcunuz ne kadardı?",
      "Fırının değeri kadar. Fırın da kızım da. İkisini de istiyordu."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Kızı olan herkesten. Nazif bu köyde benim kızımı ilk istemedi."
     ],
     [
      "Kızlarınız için ne dilersiniz?",
      "Okusunlar. Nuriye öğretmen gibi olsunlar. Kimse onları borç diye satamasın."
     ],
     [
      "Nazif öldü, kızınız kurtuldu mu?",
      "Kurtuldu. Bunu inkâr etmeyeceğim. Ama borç kâğıdı duruyor. Mirasçısı gelirse yine başlar."
     ],
     [
      "Son sözünüz nedir Kevser?",
      "Ben ekmek yaparım amirim. Bu köyün her ağzına benim ekmeğim girer. Kızım için her şeyi yaparım, ama ekmeğe kan karıştırmam."
     ]
    ]
   ],
   "murderStory": "Fırıncı Kevser, Nazif Bey'in on beş yaşındaki kızı Elif'i borcuna karşılık «hizmetçi» diye şehre götüreceğini duyduğu gece uyuyamadı. Elif'in yastığının altına bıraktığı «anne beni verme» notunu okuduktan sonra Nazif Bey'i gece yarısı «kızımı konuşalım» diye fırına çağırdı. Adam fırının sıcak ağzının önünde pazarlık ederken Kevser uzun fırın küreğini kaldırıp başına defalarca indirdi. Kanlı küreği fırına attı, teknedeki kanı unla örttü. Elif uyanmıştı; ikisi cesedi el arabasıyla iskeleye götürdü. Dönüşte gece ikide hamur yoğurmaya başladılar, hiç konuşmadan.",
   "clues": [
    [
     "Fırında Yanmış Kürek",
     "Fırının küllerinde, sapının demir halkası kalmış yanık kürek.",
     false,
     true
    ],
    [
     "Kanlı Hamur Teknesi",
     "Hamur teknesinin kenarında, unla örtülmüş kan izleri.",
     true,
     true
    ],
    [
     "Elif'in Notu",
     "Fırıncının kızının «anne beni verme» diye yazdığı küçük kâğıt.",
     true,
     false
    ],
    [
     "Odun Yasağı İhtarı",
     "Nazif Bey'in mührüyle korulukta odun kesmeyi yasaklayan kâğıt.",
     true,
     false
    ],
    [
     "Unlu Ayak İzleri",
     "Fırından iskeleye doğru giden, iki farklı boyda unlu ayak izi.",
     false,
     false
    ],
    [
     "Ambar Damgalı Un Çuvalı",
     "Fırının arka odasında, üzerinde iskele ambarının damgası olan boş un çuvalı.",
     true,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Nazif Bey Kevser'in kızını götürecekmiş amirim. Fırının küllerine ve hamur teknesine bakın.",
   "banter": [
    [
     "hizir",
     "Kevser'in kocası İbrahim hamur teknesini kurtarmaya döndü, duvar üstüne yıkıldı. Bu fırın onun mezarıdır."
    ],
    [
     "cetin",
     "İki farklı boyda ayak izi amirim. Biri yetişkin, biri genç. Dikkat edelim."
    ]
   ],
   "box": [
    12.0,
    57.9,
    8.4,
    16.2
   ]
  },
  {
   "id": "dokumahane",
   "npcId": 419,
   "title": "Dokumahane",
   "tag": "DOKUMAHANE",
   "icon": "fa-solid fa-shirt",
   "name": "Dokumacı Hacer",
   "age": 50,
   "gender": "female",
   "role": "Dokumacı",
   "details": "Duvarlarında yarım kilimler asılı, tezgâhlarının çoğu toz altında kalmış eski dokumahane.",
   "greeting": "Kırmızı yün iyi gelir, kan rengidir, sıcak tutar. Kızlarım kırmızıyı severdi.",
   "floodLoss": "On iki yaşındaki ikiz kızları Ayşe ile Fatma taşkın gecesi iskeleye oyun oynamaya gitmişti. İkisinin de cesedi bulunamadı.",
   "personality": "Sessiz, inatçı, gözleri hep bir uzak noktaya bakan; konuşurken elleri hiç durmayan bir dokumacı.",
   "daily": "Sabah tezgâha otururum, akşama kadar dokurum. Her kızıl ay gecesi kızlarımın boş mezarına kırmızı bir kilim sererim. Başka işim yok.",
   "secret": "Her kızıl ay gecesi iskeleye gidip kızlarının en son görüldüğü direğe kırmızı bir ip bağlıyor. O gece de iskeledeydi.",
   "alibi": "Tezgâhta kırmızı kilimi dokudum, sonra mezarlığa gittim.",
   "motive": "Nazif Bey kilimlerimi kendi adına şehirde sattı, parasını yedi. Tezgâhlarıma da el koyacaktı.",
   "nervous": "İpliğimi biri aldı... ben de arıyorum!",
   "guiltyLine": "*Mekiği tezgâha bırakır* Kızlarımın direğine... o adam o direğe yaslanmış gülüyordu amirim. Ben ipimi bağlamaya gittim sadece. Her kızıl ayda yaptığım gibi.",
   "weaponName": "kırmızı yün iplik",
   "weaponKeywords": [
    "iplik",
    "ip",
    "yün",
    "kırmızı ip"
   ],
   "wound": "Boyunda ince, kırmızı yün lifli boğma izi; tırnak altında kırmızı boya.",
   "relations": {
    "401": "Kadir Amca kızlarıma boş mezar kazdı. Taşlarına adlarını o kazıdı. Ona kilim dokudum.",
    "403": "Saadet Hanım'a ipek şal dokudum. Kaybolmuş diyor. Kimse kaybetmez benim şalımı.",
    "411": "Hayriye'yle kızıl ay gecesi beraber ağlarız. O Zeynep'ini, ben ikizlerimi.",
    "506": "Saliha beni iskelede gördü o gece. Çocuk, korkmuştur. Kırmızı ip taşıyordum."
   },
   "rounds": [
    [
     [
      "Ne zamandır dokumacılık yapıyorsunuz?",
      "Annemin dizinde öğrendim, sekiz yaşımda. Kırk iki yıldır dokuyorum. Kızlarıma da öğretiyordum."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Tezgâhta kırmızı kilimi bitirdim, sonra mezarlığa gittim. Kızlarımın boş mezarına serdim. Kızıl ay gecesi hep öyle yaparım."
     ],
     [
      "Nazif Bey'le ne işiniz vardı?",
      "Kilimlerimi şehre o götürürdü. «Satamadım» derdi, ama satardı. Kendi adıyla. Bir pazar defteri gördüm."
     ],
     [
      "Taşkında kimi kaybettiniz?",
      "İkizlerimi. Ayşe ile Fatma. On iki yaşındaydılar. O akşam iskeleye kurbağa yakalamaya gittiler. Göl ikisini de aldı, geri vermedi."
     ]
    ],
    [
     [
      "Kırmızı kilim ne için?",
      "Kızıl ay motifli. Kızlarım öldüğü gece de ay kızıldı. Her kızıl ayda bir kilim dokurum, mezarlarına sererim."
     ],
     [
      "Kırmızı yün çilen nerede?",
      "Tezgâh sandığında. Bir tanesi eksik. Biri aldı. Ben de arıyorum."
     ],
     [
      "Saadet Hanım'ın şalı ne oldu?",
      "Ben dokudum, ona verdim. Kaybolmuş diyor. Bahçede asılıydı. Bu köyde rüzgâr şal çalmaz, insan çalar."
     ],
     [
      "Gece iskeleye gittiniz mi?",
      "*Durur* Gittim. Mezarlıktan sonra. Kızlarımı son gördüğüm direğe kırmızı ip bağlarım. Her kızıl ay."
     ]
    ],
    [
     [
      "İskelede kimi gördünüz?",
      "Direğin dibinde... Nazif'i. Yalnızdı. Bana baktı, «hâlâ mı ip bağlıyorsun deli kadın» dedi. Döndüm, gittim."
     ],
     [
      "Mekikteki kan ne?",
      "Parmağımı mekiğe sıkıştırdım. Yaşlandım, gözüm iyi görmüyor. Kan kırmızıyla karışır, belli olmaz."
     ],
     [
      "Kilim satış defteri ne gösteriyor?",
      "Nazif'in benim kilimlerimi kendi adına sattığını. Yirmi kilim, üç yılda. Bana her seferinde iki gümüş verdi. Defterde on katı yazıyor."
     ],
     [
      "Tırnaklarındaki kırmızı boya ne?",
      "Yün boyası. Kök boya. Bu ellerle kırk iki yıl kırmızı boyadım, tırnaklarım hiç beyaz olmadı."
     ]
    ],
    [
     [
      "Nazif tezgâhlarınıza neden el koyacaktı?",
      "Borç. Yünü ondan aldım, faizle. Tezgâhlar gidince ben de giderim. Dokumazsam ne yaparım, kızlarımı mı düşünürüm bütün gün?"
     ],
     [
      "Kızlarınızın son gördüğü yer neresi?",
      "İskelenin üçüncü direği. Oradan atladılar suya, oyun oynarken. Taşkın geldiğinde oradaydılar."
     ],
     [
      "İpliğinizi kim almış olabilir?",
      "Kapım açık. Kim girse alır. Ama kırmızı ipliği bu köyde benden başka kim kullanır?"
     ],
     [
      "Nazif'in size son sözü neydi?",
      "«Deli kadın.» Herkes deli diyor bana. Belki doğru. Deli olmasam her gün tezgâha oturamazdım."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Direğin yanında ondan başka biri vardı. Gölgesini gördüm, iri bir gölge. Ama dönmedim, kızlarımın ipini bağlamaya gitmiştim."
     ],
     [
      "Kızlarınıza ne söylemek isterdiniz?",
      "«Kilimleriniz bitti, gelin serelim» derdim. Onlar kenar süsünü yapardı. Ayşe mavi isterdi, Fatma kırmızı."
     ],
     [
      "Kilimleri yine dokuyacak mısınız?",
      "Elim durursa ölürüm. Dokuyacağım. Ama artık satmayacağım. Hepsini mezarlara sereceğim."
     ],
     [
      "Son sözünüz nedir Hacer?",
      "Ben ip bağlarım amirim, boyun değil. Kızlarımın direğine ip bağladım, bu kadar."
     ]
    ]
   ],
   "murderStory": "Dokumacı Hacer, Nazif Bey'in yıllarca kilimlerini kendi adına satıp parasını yediğini, son anlaşmayla tezgâhlarına el koyacağını öğrendi. Kızıl Ay gecesi her yıl yaptığı gibi ikizlerinin kaybolduğu iskele direğine kırmızı ip bağlamaya gitti. Nazif Bey tam o direğe yaslanmış, «hâlâ mı ip bağlıyorsun deli kadın» diye güldü. Hacer elindeki kırmızı yün çileyi adamın boynuna doladı ve kızlarının adını sayarak sıktı. Cesedi direğin dibine bıraktı. Döndüğünde çileyi tezgâh sandığına sakladı ve sabaha kadar yarım kalan kızıl ay kilimini bitirdi.",
   "clues": [
    [
     "Kırmızı Yün Çilesi",
     "Tezgâh sandığına saklanmış, bir ucunda deri ve kan kalıntısı olan yün çile.",
     true,
     true
    ],
    [
     "Yarım Kalmış Kilim",
     "Kızıl ay motifli, son sırası aceleyle bitirilmiş kırmızı kilim.",
     true,
     false
    ],
    [
     "Kilim Satış Defteri",
     "Nazif Bey'in kilimleri kendi adına sattığını gösteren pazar defteri.",
     true,
     false
    ],
    [
     "Tezgâhtaki Kan Lekesi",
     "Dokuma tezgâhının mekiğinde kurumuş kan.",
     false,
     true
    ],
    [
     "Şal Sipariş Kaydı",
     "Saadet Hanım'ın kahverengi ipek şal siparişini gösteren kayıt.",
     true,
     false
    ],
    [
     "İkizlerin Tarağı",
     "Tezgâhın kenarında duran, iki küçük kemik tarak; birinde mavi, birinde kırmızı iplik.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "tip": "Hacer o gece iskeleye gitmiş amirim. Tezgâh sandığındaki kırmızı yüne bakın.",
   "banter": [
    [
     "hizir",
     "Hacer'in ikizlerini taşkından önceki akşam iskelede ben gördüm. Gülüşüyorlardı. Onları son gören benim."
    ],
    [
     "cetin",
     "Kırmızı lif otopside de çıkar Reis. Yün iz bırakır."
    ]
   ],
   "box": [
    1.3,
    63.0,
    10.9,
    20.4
   ]
  },
  {
   "id": "tabakhane",
   "npcId": 420,
   "title": "Tabakhane",
   "tag": "TABAKHANE",
   "icon": "fa-solid fa-scroll",
   "name": "Tabak Cafer",
   "age": 55,
   "gender": "male",
   "role": "Deri Tabakçısı",
   "details": "Kireç kuyularının keskin kokusunun sindiği, deri balyalarının çürüdüğü dere kıyısı tabakhanesi.",
   "greeting": "Burnunuzu kapatın, deri kokar. Ama ölü kokusundan iyidir, ikisini de bilirim.",
   "floodLoss": "Taşkında karısı Gülsüm öldü. İki küçük çocuğunu İmam'ın oğlu Yusuf kurtardı; Yusuf onları kıyıya çıkardıktan sonra boğuldu.",
   "personality": "Kaba konuşan, eli sert, ama İmam'ın adı geçince boynu bükülen, borcunu ödeyememenin ağırlığını taşıyan bir adam.",
   "daily": "Sabah derileri kireçe yatırırım, öğlen yüzerim, akşam dereye çalkalarım. Çocuklarım Hoca'nın yanında Kur'an okur. Yusuf'un yerine onlara o bakıyor.",
   "secret": "Vergi kaçırmak için derileri gizlice gölün karşı kıyısına satıyor. Yusuf'un ölümünden sonra Lütfi Hoca'ya her ay adını vermeden para bırakıyor.",
   "alibi": "Tabakhanede derileri kireçledim, gece yarısı kuyuların başındaydım.",
   "motive": "Nazif Bey tabakhaneyi kapatıp kireç kuyularını mühürleyecekti. Çocuklarım aç kalacaktı.",
   "nervous": "Keçi kanıydı o, keçi!",
   "guiltyLine": "*Bıçağını önlüğüne siler, bir daha siler* Yusuf benim çocuklarım için öldü amirim... O adam Yusuf'un ölümüne «iyi kurtuldu» dedi. Ben... ben gece derileri kireçledim, sadece.",
   "weaponName": "deri yüzme bıçağı",
   "weaponKeywords": [
    "bıçak",
    "bicak",
    "yüzme",
    "kireç"
   ],
   "wound": "Göğüste kıvrık ağızlı bir bıçakla açılmış yara; yarada sönmüş kireç.",
   "relations": {
    "402": "Lütfi Hoca'nın oğlu Yusuf benim çocuklarımı kurtardı, kendini kurtaramadı. Hocanın elini her gün öperim.",
    "410": "Mahmut taşkından sonra çocuklarıma iki ay hanında baktı. Bu köyde iyiliğin adı Mahmut'tur.",
    "408": "Şaban'ın ağına takılan derileri bana getirir. Gölden çıkan deri bozuktur ama yine de alırım.",
    "421": "Muhtar İsmet tabakhaneyi kapatma kâğıdını mühürledi. Bir de üstüne «halk sağlığı» yazdı. Gülmekten öldüm."
   },
   "rounds": [
    [
     [
      "Ne zamandır tabakçılık yapıyorsun?",
      "Otuz yıl. Bu koku bir kere sinince çıkmaz. Karım Gülsüm «kokuna alıştım» derdi. Tek o alıştı."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "Tabakhanede. Derileri kireçledim, gece yarısı kuyuların başındaydım. Deri beklemez, kireç beklemez."
     ],
     [
      "Nazif Bey'le aranda ne vardı?",
      "Tabakhaneyi kapatacaktı. «Kokusu konağıma geliyor» dedi. Kâğıdı da Muhtar mühürledi."
     ],
     [
      "Taşkında kimi kaybettin?",
      "Gülsüm'ü. Çocuklarımı Hoca'nın oğlu Yusuf kurtardı, sonra göl onu aldı. Ben tabakhanedeydim, yetişemedim."
     ]
    ],
    [
     [
      "Bıçağın neden bu kadar temiz?",
      "Tabak bıçağını temiz tutar. Kirli bıçak deriyi bozar. Neden soruyorsunuz?"
     ],
     [
      "Kireç kuyusundaki kumaş ne?",
      "Deri artığı, paçavra, ne olacak. Kuyuya her şey düşer. Kireç hepsini yer."
     ],
     [
      "Kireçli ayak izleri nereye gidiyor?",
      "İskeleye mi? Ben deri balyalarını iskeleden yüklerim. Her gün oraya giderim."
     ],
     [
      "İskelede bulunan balya ipi senin mi?",
      "Tabakhane düğümü, benim. Ama o ipten yüzlerce var. Kim alsa bağlar."
     ]
    ],
    [
     [
      "Derileri nereye satıyorsun?",
      "*Kısa güler* Karşı kıyıya. Gizlice. Vergi vermeden. Nazif her deriden pay alıyordu, ben de kaçırdım."
     ],
     [
      "Lütfi Hoca'ya para bırakan sen misin?",
      "*Susar, gözleri dolar* Kimse bilmesin. Yusuf'un kanını ödeyemem. Ama çocuklarım onun sayesinde yaşıyor."
     ],
     [
      "Nazif Yusuf hakkında ne dedi?",
      "«Hocanın oğlu kahraman olacağım derken boğuldu, iyi kurtuldu, borcu vardı» dedi. Kahvehanede, herkesin önünde."
     ],
     [
      "Önlüğündeki kan ne?",
      "Keçi kanı. Sabah bir keçi yüzdüm. Tabakhanede her gün kan olur."
     ]
    ],
    [
     [
      "Nazif tabakhaneye o gece geldi mi?",
      "Geldi. Kuyuları mühürlemeye. Gece yarısı. «Sabah mühür takacağım» dedi, kuyulara baktı."
     ],
     [
      "Kuyuların başında ne konuştunuz?",
      "Yalvardım. «Çocuklarım aç kalır» dedim. «Hocanın oğlu bakar» dedi, güldü. Yusuf'la alay etti."
     ],
     [
      "Mühür ihtarı ne zaman geldi?",
      "Bir hafta önce. Muhtarın mührü, Nazif'in imzası. «Halk sağlığı» diye. Bu köyde halk mı kaldı?"
     ],
     [
      "Ceketin neden kireç içinde?",
      "Kuyulara eğilince olur. Her gün olur. Bir tabakın ceketi beyazdır."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Yusuf'u seven herkesten. Nazif o akşam Yusuf'la alay etti. Kahvehanede herkes duydu."
     ],
     [
      "Çocukların için ne dilersin?",
      "Benim gibi kokmasınlar. Hoca'nın yanında okusunlar, Yusuf gibi adam olsunlar."
     ],
     [
      "Gülsüm'ü özlüyor musun?",
      "Her gün. Kokuma alışan tek insandı. Şimdi ben bile alışamıyorum."
     ],
     [
      "Son sözün nedir Cafer?",
      "Ben deri yüzerim amirim, insan değil. Ama Yusuf'la alay eden ağız bir gün susacaktı. Ben susturmadım."
     ]
    ]
   ],
   "murderStory": "Tabak Cafer, Nazif Bey'in tabakhaneyi kapatıp kireç kuyularını mühürleyeceğini biliyordu; ama asıl o akşam kahvehanede çocuklarını kurtaran Yusuf'la alay etmesini kaldıramadı. Kızıl Ay gecesi Nazif Bey kuyuları mühürlemeye geldiğinde Cafer yalvardı; adam «hocanın oğlu bakar» deyip güldü. Cafer deri yüzme bıçağını kıvrık ağzıyla adamın göğsüne sapladı. Ceketini kireç kuyusuna attı, cesedi deri balyası gibi iple bağlayıp sırtında iskeleye taşıdı. Bıçağı üç kere yıkadı. Ertesi sabah Lütfi Hoca'nın kapısına her zamankinden fazla para bıraktı.",
   "clues": [
    [
     "Deri Yüzme Bıçağı",
     "Fazlasıyla temizlenmiş ama sap deliğinde kan kalmış kıvrık ağızlı bıçak.",
     true,
     true
    ],
    [
     "Kireç Kuyusundaki Kumaş",
     "Kireç kuyusunun dibinde erimeye başlamış, iyi bir ceket kumaşı parçası.",
     true,
     false
    ],
    [
     "Deri Balyası İpi",
     "İskelede bulunan, tabakhanenin balya düğümüyle bağlanmış ip.",
     true,
     false
    ],
    [
     "Tabakhane Kapatma İhtarı",
     "Nazif Bey'in imzası ve Muhtar'ın mührüyle «tabakhane kapatılacaktır» yazan kâğıt.",
     true,
     false
    ],
    [
     "Kireçli Ayak İzleri",
     "Tabakhaneden çıkıp iskeleye giden, beyaz kireç izli çizme adımları.",
     false,
     true
    ],
    [
     "Adsız Para Zarfı",
     "Tabakhanenin rafında hazır bekleyen, üzerinde «Hoca'ya» yazan zarf.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 2,
   "tip": "Tabakhane kapatılacakmış amirim. Kireç kuyusuna ve bıçağın sapına bakın.",
   "banter": [
    [
     "hizir",
     "Cafer kaba adamdır ama Yusuf'un adı geçince ağlar. Çocuklarını Yusuf kurtardı."
    ],
    [
     "cetin",
     "Kireç her şeyi yer Reis, ama hepsini değil. Kuyunun dibine bakalım."
    ]
   ],
   "box": [
    36.5,
    59.3,
    10.4,
    15.9
   ]
  },
  {
   "id": "muhtarlik",
   "npcId": 421,
   "title": "Muhtarlık",
   "tag": "MUHTARLIK",
   "icon": "fa-solid fa-building-flag",
   "name": "Muhtar İsmet Bey",
   "age": 57,
   "gender": "male",
   "role": "Köy Muhtarı",
   "details": "Tabelası yamulmuş, penceresinin kepengi kapalı, içi defter ve mühür kokan küçük muhtarlık binası.",
   "greeting": "Muhtar İsmet. Köyün bütün defterleri bende, bütün dertleri de. Buyurun.",
   "floodLoss": "Taşkında tek kızı Sevda öldü. Bendin tamir parasının sahte makbuzlarını Nazif'le birlikte o mühürlemişti; kızını o bent öldürdü.",
   "personality": "Kibar, resmî konuşan, her şeyi bir kâğıda bağlayan; ama kızının adı geçince sesinin titremesini saklayamayan bir adam.",
   "daily": "Sabah defterleri açarım, köylünün derdini yazarım, öğlen mühür basarım. Akşam Sevda'nın mezarına giderim. Taşı yok, ben de yapamadım.",
   "secret": "Bent tamir parasını Nazif'le paylaştı, sahte tamir makbuzlarını kendi mührüyle onayladı. Taşkından sonra boşalan evlerin tapusunu da Nazif'e o geçirdi.",
   "alibi": "Muhtarlıkta defterleri düzenledim, gece yarısı eve gittim.",
   "motive": "Nazif Bey ortaklığımızı bozup sahte makbuzları şehre gösterecekti. Bendin suçunu bana yıkacaktı.",
   "nervous": "Tapu defteri... yerinde yoktu, bilmiyorum!",
   "guiltyLine": "*Mührü masaya bırakır, eli titrer* Sevda'm o bendin dibinde öldü amirim. Benim mührümle... benim mührüm. Ben o gece defter düzenledim, sadece defter.",
   "weaponName": "pirinç mühür kalıbı",
   "weaponKeywords": [
    "mühür",
    "muhur",
    "kalıp",
    "pirinç"
   ],
   "wound": "Şakakta küçük, yoğun bir pirinç cisimle oluşmuş çökme kırığı; yarada mühür mürekkebi.",
   "relations": {
    "401": "Kadir mezarlığın tapusu yüzünden benden nefret ediyor. Haklı. O kâğıda ben mühür bastım.",
    "403": "Saadet Hanım'ın kocası Rıza Ağa beni yetiştirdi. Onun konağına senet gönderen de ben oldum. Utanıyorum.",
    "406": "Ambarın öteki anahtarı bende. Ama o gece anahtarım yerindeydi, yemin ederim.",
    "414": "Nadide mektuplarımı okur, biliyorum. Ne bildiğini bilmiyorum, bu beni korkutuyor."
   },
   "rounds": [
    [
     [
      "Ne zamandır muhtarsınız?",
      "On iki yıl. Rıza Ağa beni muhtar yaptı, sağ olsun. Köy o zaman kalabalıktı, şimdi defterlerin yarısı ölü adı."
     ],
     [
      "Cinayet gecesi neredeydiniz?",
      "Muhtarlıkta defterleri düzenledim. Gece yarısı eve gittim. Yolda kimseyi görmedim, köy uyuyordu."
     ],
     [
      "Nazif Bey'le ilişkiniz neydi?",
      "Resmî. O vergi toplar, ben mühür basardım. Devletin işi. Arada... arada başka işler de oldu, sorarsanız söylerim."
     ],
     [
      "Taşkında kimi kaybettiniz?",
      "*Sesi titrer* Sevda'mı. Tek kızımı. On yedi yaşındaydı. Bendin altındaki tarlada yonca topluyordu."
     ]
    ],
    [
     [
      "Tapu defteri nerede?",
      "Yerinde yoktu! Sabah baktım, raf boştu. Kim aldı bilmiyorum. Muhtarlığın kapısı eski, kilidi zayıf."
     ],
     [
      "Ambar anahtarı sizde mi?",
      "Bende. Halkamda. Ucundaki çizikler eskidir. O gece kullanmadım."
     ],
     [
      "Paltonuzdaki kan ne?",
      "Burnum kanadı. Yaşlılık. Sabah fark ettim, yıkatacaktım."
     ],
     [
      "Nazif'le gizli bir anlaşmanız var mıydı?",
      "*Yutkunur* Var. Taşkından sonra boşalan evleri paylaşacaktık. Ölülerin evlerini. Kâğıdı var. Utanıyorum."
     ]
    ],
    [
     [
      "Bent parasına ne oldu?",
      "*Uzun susar* Toplandı. Yıllarca. Bent tamir edildi diye makbuz yazıldı. Ben mühürledim. Tamir edilmedi. Paranın yarısı Nazif'te, yarısı... bende."
     ],
     [
      "Kızınızı o bent mi öldürdü?",
      "Evet. Benim mührümle onaylanmış o çürük bent. Kendi kızımı kendi mührümle öldürdüm amirim. Bunu her gece düşünürüm."
     ],
     [
      "Nazif sizi tehdit ediyor muydu?",
      "Son hafta. Ortaklığımızdan çıktı, evleri tek başına alacaktı. «Konuşursan makbuzları şehre gösteririm, bendin suçu senin mührün» dedi."
     ],
     [
      "Döşeme altında ne saklıyorsunuz?",
      "Tapu defterini. Ben sakladım. Kimse bulmasın diye. Ölülerin evleri yazıyor içinde, benim imzamla."
     ]
    ],
    [
     [
      "Nazif'i o gece muhtarlığa çağırdınız mı?",
      "Çağırdım. Konuşmak için. Makbuzları geri vermesi için yalvardım. Güldü. «Sevda'n da senin mührünle öldü» dedi."
     ],
     [
      "Mühür kalıbınız neden kanlı?",
      "*Yüzü bembeyaz olur* Kanlı mı? Mürekkep. Mühür mürekkebi kırmızıdır, bilirsiniz."
     ],
     [
      "Saadet Hanım'a senetleri siz mi gönderdiniz?",
      "Nazif'in emriyle ben gönderdim. Rıza Ağa'nın konağına. Beni o adam yetiştirdi. Ne yüzle bakacağım ona?"
     ],
     [
      "Kadir'in mezarlığını neden tapuya geçirdiniz?",
      "Nazif istedi. Ben mühürledim. Her şeyi ben mühürledim amirim. Bu köyün bütün ölüm kâğıtlarında benim mührüm var."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Herkesten. Benden bile. Bu köyde Nazif'i öldürmek isteyen yüz kişiyse, yüz birincisi bendim."
     ],
     [
      "Sevda'ya ne söylemek isterdiniz?",
      "«Affet kızım» derdim. Ama affetmez. Ben affetmem çünkü."
     ],
     [
      "Şimdi ne yapacaksınız?",
      "Makbuzları teslim edeceğim. Şehre gideceğim. Hesabımı vereceğim. Belki geç, ama vereceğim."
     ],
     [
      "Son sözünüz nedir İsmet Bey?",
      "Ben bu köyü bir mühürle öldürdüm amirim, ama Nazif'i öldürmedim. O kadarına mührüm yetmez."
     ]
    ]
   ],
   "murderStory": "Muhtar İsmet Bey, yıllarca Nazif Bey'le bent tamir parasını paylaşmış, sahte makbuzları kendi mührüyle onaylamıştı. Taşkında tek kızı Sevda o çürük bendin altında öldüğünde bile susmuştu. Ama Nazif Bey son anda ortaklıktan çıkıp ölülerin evlerini tek başına almaya kalktı ve makbuzları şehre göstermekle tehdit etti. Kızıl Ay gecesi İsmet Bey onu muhtarlığa çağırıp yalvardı. Nazif Bey «Sevda'n da senin mührünle öldü» deyince İsmet Bey ağır pirinç mühür kalıbını adamın şakağına indirdi. Cesedi ambarın yedek anahtarıyla iskeleye geçirdi, tapu defterini döşeme altına sakladı ve sabaha kadar kızının mezarının başında oturdu.",
   "clues": [
    [
     "Pirinç Mühür Kalıbı",
     "Muhtarlık masasının çekmecesinde, kenarında kurumuş kan olan ağır mühür kalıbı.",
     true,
     true
    ],
    [
     "Döşeme Altındaki Tapu Defteri",
     "Muhtarlığın gevşek döşeme tahtasının altına saklanmış köy tapu defteri.",
     true,
     false
    ],
    [
     "Yedek Ambar Anahtarı",
     "Muhtarın anahtar halkasında, ucunda yeni çizikler olan ambar anahtarı.",
     true,
     false
    ],
    [
     "Sahte Bent Makbuzları",
     "«Bent tamir edilmiştir» yazan, muhtar mührüyle onaylanmış üç makbuz.",
     true,
     false
    ],
    [
     "Paltodaki Kan Sıçraması",
     "Muhtarın askıdaki paltosunun kolunda küçük kan damlaları.",
     false,
     true
    ],
    [
     "Sevda'nın Yonca Demeti",
     "Muhtarın masasında cam altında saklanan, kurumuş küçük yonca demeti.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 3,
   "tip": "Muhtar İsmet'in Nazif Bey'le gizli bir ortaklığı varmış amirim. Bendin makbuzlarına bakın.",
   "banter": [
    [
     "hizir",
     "İsmet'in kızı Sevda bendin altında yonca topluyordu. İsmet o günden beri kimsenin yüzüne bakamaz."
    ],
    [
     "cetin",
     "Mühür her kapıyı açar Reis. O mührün nereye basıldığını bulursak her şeyi buluruz."
    ]
   ],
   "box": [
    43.5,
    74.0,
    13.5,
    22.3
   ]
  },
  {
   "id": "hizir_kayigi",
   "npcId": 422,
   "title": "Hızır'ın Kayığı",
   "tag": "HIZIR'IN KAYIĞI",
   "icon": "fa-solid fa-sailboat",
   "name": "Kayıkçı Hızır Reis",
   "age": 65,
   "gender": "male",
   "role": "Kayıkçı (Rehber)",
   "details": "İskelenin dibine bağlı, kırk yıllık, karnı katranlı ahşap kayık. Kıç tarafında bir sandık ve yarı sönmüş bir fener.",
   "greeting": "Kayığıma hoş geldiniz beyler. Burada su sesi var, yalan sesi yok.",
   "floodLoss": "Taşkın gecesi kardeşinin iki oğlu göle gitti. 'On dört kişiyi kurtardım' der, kurtaramadıklarını hiç saymaz.",
   "personality": "Ağır konuşan, babacan, köyün hafızası gibi davranan yaşlı kayıkçı. Herkese yardım eder ama kimseyi kayığının kıç sandığına yaklaştırmaz.",
   "daily": "Sabah ağları toplarım, öğlen karşı kıyıya yolcu taşırım, akşam kayığı katranlarım. Gece de göle bakarım; göl bazen konuşur.",
   "secret": "Taşkın gecesi kayığa ilk aldığı kişi Nazif Bey'di. Nazif ona bir kese altın verip bent parasının sandığıyla birlikte karşıya geçirtti; Hızır döndüğünde aşağı mahalledeki altı çocuk suya gitmişti. Defterindeki on beşinci isim Nazif'tir.",
   "alibi": "Gece boyu iskeledeydim, kayığımın içinde. Kızıl ay doğunca ağları kontrol ettim, sonra fenerin altında uyuyakaldım.",
   "motive": "Nazif Bey üç yıl sonra kayığı ve iskeleyi de tapuya geçirmek istedi; Hızır karşı çıkınca 'Taşkın gecesi kimi önce aldığını köye anlatırım' diye tehdit etti.",
   "nervous": "Göl... göl her şeyi geri getirir derler. Ben de inanırdım.",
   "guiltyLine": "*Küreğin kırık sapını okşar* O gece önce onu aldım. Altını vardı... Ben döndüğümde çocuklar yoktu. Üç yıl sustum. O ise gülüyordu.",
   "weaponName": "kayık küreği",
   "weaponKeywords": [
    "kurek",
    "kureg",
    "pala",
    "kayik"
   ],
   "wound": "Şakakta geniş ve yassı bir darbe; yaranın içinde çam reçinesi ve göl yosunu. Ceset ölümden sonra sudan iskeleye taşınmış.",
   "murderStory": "Kayıkçı Hızır Reis, taşkın gecesi altı çocuğu bırakıp Nazif Bey'i ve bent parasının sandığını karşıya geçirmişti. Üç yıl bu yükü tek başına taşıdı. Kızıl Ay gecesi Nazif kayığı da tapuya geçireceğini, karşı çıkarsa o geceyi köye anlatacağını söyledi. Hızır onu 'tapuyu karşı kıyıda imzalarız' diye kayığa aldı; gölün ortasında küreğin palasıyla şakağına vurdu. Cesedi kayıkla iskelenin ucuna getirdi, yüzünü göle çevirip bıraktı. Sonra sizi karşı kıyıdan almaya gitti. Sizi karşıya ben getirdim... geri götürmeyeceğim.",
   "clues": [
    [
     "Kırık Kürek Palası",
     "Kayığın dibinde, ucu çatlamış kürek palası. Çatlağa kurumuş kan ve birkaç saç teli sıkışmış.",
     true,
     true
    ],
    [
     "Kayıkçının Defteri",
     "Taşkın gecesi kurtarılanların isimleri. On dört isim mürekkeple, on beşincisi kurşun kalemle yazılmış ve üstü karalanmış.",
     true,
     false
    ],
    [
     "Islak Halat",
     "Kıç babasına sarılı, ucunda koyu leke olan ıslak halat. Bir ağırlık sürüklenmiş gibi lifleri ezik.",
     false,
     true
    ],
    [
     "Altın Lira Kesesi",
     "Kıç sandığında, üç yıllık küf bağlamış deri kese. Ağzında Nazif Bey'in mührü.",
     true,
     false
    ],
    [
     "İsli Kayık Feneri",
     "Camı isli, fitili sonuna kadar yanmış fener. Kızıl Ay gecesi saatlerce yanık kalmış.",
     false,
     false
    ],
    [
     "Küçük Çocuk Pabucu",
     "Sandıkta bir bez parçasına sarılı tek bir çocuk pabucu. Taşkında kaybolan çocuklardan birine ait.",
     false,
     false
    ]
   ],
   "weapon": 0,
   "print": 1,
   "relations": {
    "405": "Fenerci Bahri gölün en iyi gözüdür. O gece fener sönüp yandıysa bir sebebi vardır, ama bana sormayın.",
    "407": "Gülizar benden kürek çekmeyi öğrendi. Taşkından sonra kayığını hiç suya indirmedi, korkuyor.",
    "406": "Hüsnü cesedi buldu, ama iskelenin ucuna kadar tek başına yürümezdi o korkak adam.",
    "421": "Muhtar İsmet ile Nazif bent parasını bölüştü. Bunu bilmeyen yok, söyleyen yok.",
    "501": "Deli Dursun geceleri iskelede dolaşır. Deli derler, ama gördüğünü unutmaz.",
    "502": "Küçük Leyla'ya her bayram bir balık getiririm. Gölün ona borcu var."
   },
   "rounds": [
    [
     [
      "Kaç yıldır bu gölde kürek çekiyorsun?",
      "Kırk yıl evlat. Babam da bu gölde boğuldu, ben de bu gölde yaşlandım. Kayığımın her tahtasını tanırım."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "İskeledeydim, kayığın içinde. Kızıl ay doğunca ağlara baktım, sonra fenerin altında uyuyakalmışım."
     ],
     [
      "Nazif Bey'i en son ne zaman gördün?",
      "Akşam ezanından önce iskelede dolaşıyordu. Bir şey ölçer gibiydi, adımlarını sayıyordu."
     ],
     [
      "Bizi neden karşı kıyıdan sen aldın?",
      "Bu gölde kayık çeken başka kim kaldı ki? Gülizar korkar, Şaban'ın kayığı çürük. Ben geldim."
     ]
    ],
    [
     [
      "Taşkın gecesini anlat.",
      "Bent gece yarısı yarıldı. Su aşağı mahalleye bir duvar gibi indi. On dört kişiyi kayığa aldım, sırtımda taşıdım. Gerisine yetişemedim."
     ],
     [
      "On dört kişinin adını biliyor musun?",
      "Hepsini defterime yazdım. Her gece okurum, uyumadan önce. Ölüleri değil, yaşayanları sayarım."
     ],
     [
      "Nazif Bey o gece neredeydi?",
      "*Küreği bırakır* Nazif'in evi yukarıdaydı, ona su değmedi. O gece... o gece onu görmedim."
     ],
     [
      "İskele kimin malı?",
      "Köyün malı. Kırk yıldır ben bakarım. Tapusu yok, tapusu olmaz da; suyun tapusu mu olur?"
     ]
    ],
    [
     [
      "Defterinde kaç isim var?",
      "*Duraksar* On dört dedim ya evlat. Göz yaşlandı, sayılar karışıyor bazen."
     ],
     [
      "Nazif Bey kayığını istiyor muydu?",
      "İstemediği şey mi vardı? Ölülerin evini aldı, mezarlığı aldı. Sıra kayığa da gelirdi elbet."
     ],
     [
      "Kürek palan neden kırık?",
      "Kayalara vurdum. Kırk yıllık kürek bu, bir gün kırılacaktı."
     ],
     [
      "Fenerin neden sabaha kadar yanık kaldı?",
      "Uyuyakaldım dedim ya. Yaşlı adamın feneri yanık kalır, gözü kapanır."
     ]
    ],
    [
     [
      "Taşkın gecesi kayığa ilk kimi aldın?",
      "*Uzun süre susar* İlk... Karanlıktı evlat. Kim elini uzattıysa onu aldım."
     ],
     [
      "Sandığında ne var?",
      "Ağ iğnesi, katran, eski bir yorgan. Bir yaşlının sandığında ne olur?"
     ],
     [
      "Ceset iskeleye nasıl gelmiş?",
      "Hüsnü öyle buldu. Ben uyuyordum. Göl getirdiyse göl getirmiştir."
     ],
     [
      "Nazif seni tehdit ediyor muydu?",
      "Nazif herkesi tehdit ederdi. Benim kaybedecek neyim var? Bir kayık, bir kürek."
     ]
    ],
    [
     [
      "On beşinci isim kimin?",
      "*Elleri titrer* Kurşun kalemle yazılmış bir isim yok evlat. Siz yorgunsunuz, ay kırmızı, insan gördüğüne inanır."
     ],
     [
      "Altı çocuk o gece neden kurtarılamadı?",
      "Çünkü ben... çünkü su hızlıydı. Bunu bir daha sorma bana."
     ],
     [
      "Bizi geri götürecek misin?",
      "Götürürüm elbet. Şafak sökünce. Önce siz işinizi bitirin."
     ],
     [
      "Göl yalan söylemez demiştin. Doğru mu?",
      "Doğru. Göl yalan söylemez. Ama gölün dili yok evlat, insanlar konuşur onun yerine."
     ]
    ]
   ],
   "tip": "Hızır Reis bizi buraya getiren adam amirim. Ama kayığına kimseyi yaklaştırmıyor. Defterine ve küreğine bakmak lazım.",
   "banter": [
    [
     "cetin",
     "Reis, kayığına girmemize izin verir misin? Usulen bakmamız gerek."
    ],
    [
     "hizir",
     "Bakın Çetin Bey, bakın. Kırk yıllık tahtadan başka bir şey bulamazsınız."
    ]
   ],
   "box": [
    90.5,
    39.5,
    6.5,
    8.0
   ]
  }
 ],
 "extras": [
  {
   "id": "sokak_deli_dursun",
   "numericId": 501,
   "buildingId": null,
   "mapPos": {
    "top": "24%",
    "left": "7%"
   },
   "name": "Deli Dursun",
   "age": 60,
   "gender": "male",
   "role": "Eski Bent Ustası",
   "greeting": "Kızıl ay geldi, göl aç kaldı! Hehehe... Ben söyledim, bent yıkılacak dedim. Kimse dinlemedi!",
   "background": "Bendi yapan ustaydı. Taşkından önce «bent yıkılacak» diye bağırdı, kimse dinlemedi. Taşkında karısını ve oğlunu kaybedince aklını yitirdi. Şimdi mezarlıkta uyuyor, her şeyi sayıyor.",
   "rounds": [
    [
     [
      "Sen kimsin Dursun?",
      "Usta Dursun! Bendi ben yaptım, taş taş, harç harç. Nazif ucuz demir getirdi, «bu tutmaz» dedim. Tutmadı. Hehe... tutmadı."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "Mezarların arasında. Kadir Amca ekmek bırakır, ben de ölülere masal anlatırım. Ölüler iyi dinler, diriler dinlemez."
     ],
     [
      "Göl neden can ister?",
      "Göl aç değil, göl kızgın! Yirmi üç can aldı, altısını hiç geri vermedi. Nazif'i aldı ama tükürdü. Göl bile istemedi onu!"
     ],
     [
      "Taşkında ne oldu?",
      "*Gülmesi kesilir* Karım Gülbahar, oğlum Selim... Ben bendin başındaydım, onlar evdeydi. Bent yarıldı, ben baktım, onlar gitti. Ben baktım sadece."
     ]
    ],
    [
     [
      "Gece ne gördün?",
      "Fener söndü! Ben saydım: yüz seksen nefes karanlık. Sonra yandı. Karanlıkta iskeleye bir şey gitti, ağır bir şey."
     ],
     [
      "Mezarlıkta ne oldu o gece?",
      "Biri yamaçtan fenerle indi. Feneri sallıyordu, sallaya sallaya. Kadir Amca sallamaz. Kadir Amca servinin dibinde oturuyordu, ben gördüm."
     ],
     [
      "Bent neden yıkıldı?",
      "Çünkü para gitti, demir gelmedi! Muhtar mühür bastı: «Tamir edildi.» Edilmedi! Ben gördüm, kâğıt yalan, bent doğru söyledi."
     ],
     [
      "Nazif'i son ne zaman gördün?",
      "Akşam. Bendin yıkığında durdu, aşağı baktı. Güldü. Ölülerin üstünde güldü. Ben taş attım, ıskaladım. Hehe."
     ]
    ],
    [
     [
      "Kızıl ışık ne idi?",
      "İskelede yanan kızıl ışık! Alçakta, yerde. Ayaklı lamba. Yürüyordu! Sonra söndü, göle girdi."
     ],
     [
      "Kimden korkuyorsun?",
      "Kâğıttan! Kâğıt öldürür. Bir mühür, bir imza, yirmi üç cenaze. Bıçak bir kişiyi öldürür, kâğıt köyü öldürür."
     ],
     [
      "Karını ve oğlunu özlüyor musun?",
      "*Susar, gözleri yaşarır* Selim on yaşındaydı. Taş taşırdı bana, bendin taşlarını. Kendi taşıdığı taşın altında kaldı."
     ],
     [
      "Neden herkes sana deli diyor?",
      "Çünkü doğruyu söyledim, geç söyledim. Erken söyleyene deli derler, geç söyleyene de. Ben ikisini de yaptım."
     ]
    ],
    [
     [
      "Muhtar İsmet'i tanır mısın?",
      "Mühürcü İsmet! Kızı Sevda bendin altında yonca topluyordu. Kendi mührü kendi kızını öldürdü. Şimdi geceleri ağlıyor, ben duyuyorum."
     ],
     [
      "Kadir Amca nasıl biri?",
      "Ölülerin babası! Boş mezar kazar, taş diker, adlarını yazar. Benim Selim'in taşını da o dikti. Altı boş, üstü dolu."
     ],
     [
      "O gece el arabası gördün mü?",
      "Gıcır gıcır! Gece yarısı iskele yolunda bir araba geçti. Tekerleği yağsızdı. Bu köyde kimin arabası yağsız? Herkesin!"
     ],
     [
      "Sana kim bakıyor?",
      "Kadir Amca ekmek bırakır, Hayriye Bacı çorba, Kevser ekmek. Bir de göl bakıyor bana, her gece."
     ]
    ],
    [
     [
      "Katil kim Dursun?",
      "Katil göl! Hayır, katil bent! Hayır, katil kâğıt! Hehe... Nazif'i öldüren el bu köyün eli. Hepimizin eli."
     ],
     [
      "Sana inanmalı mıyım?",
      "İnanma! Kimse inanmadı. Ama bent yıkıldı, değil mi? Ben söyledim, yıkıldı."
     ],
     [
      "Ne dilersin?",
      "Bendi yeniden yapsınlar. Bu kez doğru demirle. Selim'in taşlarıyla."
     ],
     [
      "Son sözün nedir Dursun?",
      "Göl her şeyi geri getirir, ama yanlış zamanda. Nazif'i getirdi. Bir gün Selim'i de getirir. Ben beklerim."
     ]
    ]
   ]
  },
  {
   "id": "sokak_leyla",
   "numericId": 502,
   "buildingId": null,
   "mapPos": {
    "top": "41%",
    "left": "73%"
   },
   "isChild": true,
   "name": "Küçük Leyla",
   "age": 9,
   "gender": "female",
   "role": "Okul Öğrencisi",
   "greeting": "Dedektif amca, ben iskelede kurbağa yakalıyordum... Anneme söyleme, gece çıkmam yasak.",
   "background": "Ablası Fatma taşkında öldü. Nuriye öğretmenin en zeki öğrencisi, ablasının sırasında oturuyor. Geceleri gizlice iskeleye gidip ablasını bekliyor.",
   "rounds": [
    [
     [
      "Adın ne küçük hanım?",
      "Leyla. Dokuz yaşındayım. Okula giderim, Nuriye öğretmen bana harf öğretiyor. Ablamın sırasında oturuyorum."
     ],
     [
      "Gece iskelede ne yapıyordun?",
      "Kurbağa yakalıyordum... Yalan. Ablamı bekliyordum. Ablam Fatma taşkında gitti. Göl her şeyi geri getiriyor, belki ablamı da getirir."
     ],
     [
      "Ablanı özlüyor musun?",
      "Çok. Saçımı o örerdi. Şimdi annem örüyor ama annem ağlıyor örerken. Ablam ağlamazdı, şarkı söylerdi."
     ],
     [
      "Okulu seviyor musun?",
      "Çok! Ama okulda dört çocuk kaldık. Öğretmen her sabah yoklama alıyor, ölü çocukların adını da okuyor, sonra susuyor."
     ]
    ],
    [
     [
      "Gece iskelede ne gördün?",
      "Kırmızı bir ışık. Yerde, alçaktaydı. Bir kayık geldi, sonra ışık söndü, kayık gitti."
     ],
     [
      "Kayıkta kim vardı?",
      "Göremedim, karanlıktı. Ama kürek sesi yoktu. Sanki kayık uçuyordu. Kürek sesi çıkarmadan kayık sürmeyi Gülizar teyze bilir, Şaban dede de bilir."
     ],
     [
      "Fener söndü mü?",
      "Söndü! Birden karanlık oldu, çok korktum. Ablamın adını söyledim, «Fatma» dedim. Sonra fener yandı."
     ],
     [
      "Başka kimi gördün?",
      "Hacer teyze iskelenin direğine kırmızı ip bağlıyordu. Her kızıl ayda bağlıyor. İkizleri orada gitti."
     ]
    ],
    [
     [
      "Nazif Bey'i tanır mıydın?",
      "Kötü adam. Okulun bahçesini alacaktı. «Dört çocuk için okul mu olur» dedi. Öğretmen ağladı, ben gördüm."
     ],
     [
      "Öğretmenin o gece neredeydi?",
      "Okulda lamba yanıyordu, çok geç saatte. Öğretmen hiç o kadar kalmaz. Defter okuyordu belki."
     ],
     [
      "Elif ablayı tanır mısın?",
      "Elif abla bize harf öğretir. O gece fırının arkasında ağlıyordu. «Annemi kurtarın» dedi. Ne demek bilmiyorum."
     ],
     [
      "Korkuyor musun?",
      "Biraz. Ama ablam derdi ki «korkunca şarkı söyle». Ben de şarkı söylüyorum, içimden."
     ]
    ],
    [
     [
      "İskelede başka ne vardı?",
      "Bir ses. Biri «hıh» dedi, düşer gibi. Sonra su sesi. Sonra hiçbir şey."
     ],
     [
      "Neden kimseye söylemedin?",
      "Çünkü gece çıkmam yasak. Annem bilirse çok kızar, sonra ağlar. Annemi ağlatmak istemiyorum."
     ],
     [
      "Şaban dedeyi tanır mısın?",
      "Torunu Ahmet benim arkadaşım. Şaban dede bize balık kızartır. Hep sessizdir ama bize güler."
     ],
     [
      "Hızır Reis'i sever misin?",
      "Çok! Kayığına bindirdi beni bir kere. «Ablan göl perisi oldu» dedi. Biliyorum yalan, ama güzel yalan."
     ]
    ],
    [
     [
      "Katili kim sence?",
      "Bilmiyorum... Ama kötü adamı herkes sevmiyordu. Öğretmen de sevmiyordu, annem de, ben de."
     ],
     [
      "Büyüyünce ne olacaksın?",
      "Öğretmen! Nuriye öğretmen gibi. Bütün çocukların adını okuyacağım ve hiçbiri ölmeyecek."
     ],
     [
      "Ablana ne söylemek isterdin?",
      "«Gel saçımı ör» derdim. Bir de «okulda birinci oldum» derdim. Oldum çünkü."
     ],
     [
      "Bana söyleyeceğin başka bir şey var mı?",
      "Kırmızı ışığı bulun. O ışığı tutan kişi her şeyi biliyor. Bir de annemi kızdırmayın, ne olur."
     ]
    ]
   ]
  },
  {
   "id": "sokak_bohcaci_zarife",
   "numericId": 503,
   "buildingId": null,
   "mapPos": {
    "top": "86%",
    "left": "25%"
   },
   "name": "Bohçacı Zarife",
   "age": 44,
   "gender": "female",
   "role": "Gezgin Bohçacı",
   "greeting": "İğne, iplik, ayna, tarak! Köyden köye dolaşırım amirim, her köyün sırrı bohçamda.",
   "background": "Göl çevresindeki köyleri dolaşan bohçacı kadın. Taşkından önce de köye gelirdi; aşağı mahallenin kadınlarının çoğunu tanırdı. Mektup ve haber taşır.",
   "rounds": [
    [
     [
      "Kimsiniz, ne iş yaparsınız?",
      "Bohçacı Zarife. Kumaş, iğne, ayna satarım. Bir de haber. Haber bedavadır, ama en çok o satar."
     ],
     [
      "Köye ne zaman geldiniz?",
      "Kızıl Ay gecesinden bir gün önce. Handa kalacaktım ama Mahmut «yer yok» dedi. Hanın yarısı boş, yer yok! Bir şey saklıyor o adam."
     ],
     [
      "Gece nerede uyudunuz?",
      "Yıkık evlerin birinde. Aşağı mahallede. Ölülerin evinde uyumak... alışılmaz ama bedava."
     ],
     [
      "Bu köyü taşkından önce bilir miydiniz?",
      "Bilirdim. Aşağı mahallede kırk kadına çeyiz sattım. Şimdi o kadınların yarısı mezarda, yarısının mezarı bile yok."
     ]
    ],
    [
     [
      "Kime ne sattınız?",
      "Muhtar'a kilit, Şükrüye Nine'ye cam kavanoz, Onbaşı'ya tütün, Hacer'e kırmızı boya. Saadet Hanım'a ayna, ama parasını vermedi daha."
     ],
     [
      "Gece ne duydunuz?",
      "Gece yarısı iskele yolundan bir el arabası geçti, tekerleği gıcırdıyordu. Bir de ağır bir şey sürüklendi gibi."
     ],
     [
      "Nazif Bey'i tanır mıydınız?",
      "Herkes tanır! Benden de geçiş parası aldı. «Köye girmenin vergisi» dedi. Kendi uydurması."
     ],
     [
      "Kimin mektubunu taşıdınız?",
      "Saadet Hanım'ın bir mektubunu şehre götürecektim. Vazgeçti, geri aldı. Ağlıyordu."
     ]
    ],
    [
     [
      "Köydeki dedikodular neler?",
      "Herkes Nazif'ten nefret ediyor, bu dedikodu değil. Dedikodu şu: Muhtar ile Nazif son hafta kavga etmiş, bağırışları sokaktan duyulmuş."
     ],
     [
      "Kimden şüpheleniyorsunuz?",
      "Bohçacı kimseyi suçlamaz, yoksa bir daha kapı açılmaz. Ama gece yarısı iskele yolundaki o arabayı bulun."
     ],
     [
      "Kırmızı boyayı Hacer ne için aldı?",
      "Kızıl ay kilimi için. Her yıl alır. İkizlerinin mezarına serer. Yüreğim yanar ona her gidişimde."
     ],
     [
      "Şükrüye Nine'ye neden kavanoz sattınız?",
      "Otlarını koymak için. Yeni kavanoz istedi, eskileri boşalmış. Hangi ot bilmem, ben cam satarım."
     ]
    ],
    [
     [
      "Taşkın gecesi neredeydiniz?",
      "Karşı kıyıda. Gölün üstünden gürültüyü duyduk, gök gürledi sandık. Sabah geldim, aşağı mahalle yoktu."
     ],
     [
      "Nadide'yle konuşur musunuz?",
      "Konuşurum, o mektup taşır, ben haber. İkimiz yarışırız. Ama o kâğıt okur, ben yüz okurum."
     ],
     [
      "Bu köyde kalacak mısınız?",
      "Hayır. Bu köyde herkes yasta, kimse ayna almıyor. Yaslı kadın aynaya bakmaz."
     ],
     [
      "Mahmut ne saklıyor sizce?",
      "İnsan saklıyor bence. Hanın arka odasından çocuk sesi geliyordu. Yer yok dediği yer orası."
     ]
    ],
    [
     [
      "Nazif'in ölümünü nasıl duydunuz?",
      "Sabah ezanında Hüsnü bağırdı. Herkes çıktı, kimse ağlamadı. Ben otuz yıldır cenaze görürüm, ilk kez kimse ağlamadı."
     ],
     [
      "Size göre bu köyün derdi ne?",
      "Yas. Bitmeyen yas. Bir köy yasını tutamazsa öfkeye döner. Öfke de bir gece birini öldürür."
     ],
     [
      "Bir dahaki gelişinizde ne getireceksiniz?",
      "Mavi iplik. Hacer'in ikizlerinden biri maviyi severmiş. Bu sefer mavi kilim dokusun."
     ],
     [
      "Son sözünüz nedir Zarife?",
      "Bu köyde herkesin bir bohçası var amirim, içi sır dolu. Birini açın, öbürleri kendiliğinden açılır."
     ]
    ]
   ]
  },
  {
   "id": "han_cirak_yakup",
   "numericId": 504,
   "buildingId": "han",
   "name": "Hancı Çırağı Yakup",
   "age": 16,
   "gender": "male",
   "role": "Han Çırağı",
   "greeting": "Usta beni mi çağırdı? Yoksa siz mi çağırdınız? Ben bir şey görmedim, yani...",
   "background": "Taşkında annesini ve babasını kaybetti, on üç yaşında hanın kapısına geldi. Hancı Mahmut onu oğlu gibi büyütüyor. Seyis Bilal'in tek arkadaşı.",
   "rounds": [
    [
     [
      "Kimsin, ne iş yaparsın?",
      "Yakup. Hanın çırağıyım. Avlu süpürürüm, su çekerim, misafirlere çay taşırım. Misafir de yok ya."
     ],
     [
      "Hana nasıl geldin?",
      "Taşkından sonra. Annem, babam gitti. Hiç kimsem kalmadı. Mahmut usta kapıyı açtı, «gel oğlum» dedi. O günden beri buradayım."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "Avluda uyuyakalmıştım. Usta beni içeri aldı. Sonra yine uyandım, bir ses vardı."
     ],
     [
      "Ustanı sever misin?",
      "Babam gibi. Bana hiç vurmadı. Nazif Bey bir kere bana tokat attı, usta onun önünde durdu."
     ]
    ],
    [
     [
      "O gece hana kim geldi?",
      "Nazif Bey geldi, gece yarısına doğru. Merdivenden çıktı, sonra indi. Avluda bir gölge gördüm, kimin bilmiyorum."
     ],
     [
      "Kahvehanede o akşam ne oldu?",
      "Ben kahvehanede Sabri amcaya yardım ediyordum. Fincanları taşıdım. Nazif Bey herkesin borcunu okudu, herkes sustu."
     ],
     [
      "Nazif Bey'in kahvesini kim götürdü?",
      "Ben götürdüm. Sabri amca pişirdi, ben taşıdım. Ama içine bir şey koymadım, yemin ederim!"
     ],
     [
      "Han defterini kim yırttı?",
      "Usta yırttı, sabah. «Kimseye söyleme» dedi. Ama siz soruyorsunuz... Arka odadakilerin adı yazıyordu."
     ]
    ],
    [
     [
      "Arka odada kim kalıyor?",
      "İki aile. Evleri taşkında yıkıldı. Usta para almıyor. Nazif Bey bilmiyordu, bilseydi çok kötü olurdu."
     ],
     [
      "Avludaki gölge kimindi?",
      "İri bir gölgeydi. Ustanın gölgesi gibiydi ama emin değilim. Karanlıktı, kızıl ay da bulutun arkasındaydı."
     ],
     [
      "Bilal'le arkadaş mısın?",
      "Tek arkadaşım. İkimiz de taşkın yetimiyiz. Geceleri ahırın çatısında yıldız sayarız. Bilal hep Ali'yi anlatır."
     ],
     [
      "Han arabasını kim kullandı?",
      "Bilmiyorum. Sabah çamurluydu. Ben akşam yıkamıştım, eminim."
     ]
    ],
    [
     [
      "Ustandan korkuyor musun?",
      "Hayır. Ustam için korkuyorum. Nazif Bey hanı alacaktı. Usta her gece hesap yapıyordu, uyumuyordu."
     ],
     [
      "Nazif Bey sana neden tokat attı?",
      "Çayını geç getirdim diye. Ama asıl, annemin adını söyledim diye. «Ölü adı anılmaz bu handa» dedi."
     ],
     [
      "Annene ne olmuştu?",
      "*Gözlerini kaçırır* Aşağı mahalledeydik. Annem beni pencereden dışarı itti, suyun üstüne. Kendisi çıkamadı."
     ],
     [
      "Gece bir ses mi duydun?",
      "Avlu kapısının sürgüsü çekildi. Demir sesi. Sonra biri öksürdü. Sonra tekerlek sesi."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Bilmiyorum. Ama ustam değil. Ustam kırk kişiyi doyurdu. Öyle biri adam öldürmez... değil mi?"
     ],
     [
      "Büyüyünce ne olacaksın?",
      "Hancı. Ustanın hanını tamir edeceğim. Kemerleri yeniden yapacağım. Kervanlar yine gelecek."
     ],
     [
      "Annene ne söylemek isterdin?",
      "«Beni ittiğin için sağ ol» derdim. Bir de «keşke itmeseydin, beraber kalsaydık» derdim. İkisini birden."
     ],
     [
      "Son sözün nedir Yakup?",
      "Ustamı koruyun ne olur. O iyi bir adam. Bu köyde iyi adam çok az kaldı."
     ]
    ]
   ]
  },
  {
   "id": "kahve_topcu_necip",
   "numericId": 505,
   "buildingId": "kahvehane",
   "name": "Emekli Topçu Necip",
   "age": 71,
   "gender": "male",
   "role": "Emekli Topçu Çavuşu",
   "greeting": "Plevne'de top atmış adamım ben evlat! Kızıl Ay gecesi de Plevne gecesine benziyordu.",
   "background": "Plevne'de savaşmış emekli çavuş. Kahvehanenin demirbaşı. Taşkında karısını kaybetti; gece uykusu kaçar, her sesi duyar.",
   "rounds": [
    [
     [
      "Kimsiniz çavuşum?",
      "Topçu Çavuşu Necip. Plevne'de Gazi Osman Paşa'nın yanında top attım. Şimdi kahvehanede tavla atıyorum. Zar da top gibi gürler."
     ],
     [
      "Cinayet gecesi kahvehanede miydiniz?",
      "En son ben kalktım. Herkes gitti, ben oturdum. Uykum yok evlat, savaştan beri yok."
     ],
     [
      "Taşkında kimi kaybettiniz?",
      "Hanımım Fatma'yı. Kırk yıllık hanımımı. Ben savaştan sağ döndüm, o evinde öldü. Kader ters işler."
     ],
     [
      "Nazif Bey'i tanır mıydınız?",
      "Tanırdım. Savaşta onun gibileri gördüm: cephede değil, cephanenin parasında. Askerin ekmeğini satanlar."
     ]
    ],
    [
     [
      "O akşam kahvehanede ne oldu?",
      "Nazif tahtanın önüne geçti, herkesin borcunu okudu. Sabri'yi, Onbaşı'yı, Mahmut'u rezil etti. Sonra Yusuf'la alay etti, Cafer kalkıp çıktı."
     ],
     [
      "Kahvehaneden kim önce çıktı?",
      "Önce Cafer, öfkeyle. Sonra Nazif. Sonra Onbaşı Ferhat, sonra Mahmut. Sabri en son kapattı, ben ondan önce çıktım."
     ],
     [
      "Onbaşı Ferhat hakkında ne düşünüyorsunuz?",
      "Kumarbaz. Askerde öyle adamı rütbeden atarlar. Ama kötü değil, korkak. Taşkın gecesi karakoldan çıkmadı, ömür boyu bunu taşıyacak."
     ],
     [
      "Gece ne duydunuz?",
      "Süngü takılırken çıkan şıkırtıyı duydum. Askerim, o sesi bilirim. Ama nereden geldi, bilmem. Kulaklarım eskisi gibi değil."
     ]
    ],
    [
     [
      "Nazif Yusuf hakkında ne dedi?",
      "«Hocanın oğlu kahraman olayım derken boğuldu, iyi kurtuldu» dedi. Kahvehane dondu. Cafer'in yüzü kireç gibi oldu."
     ],
     [
      "Sabri nasıl biri?",
      "İyi adam. Karısı Hatice taşkından beri aklını yitirdi. Sabri her gece kapısını kilitler, göle yürümesin diye."
     ],
     [
      "Sizce bu köyün derdi ne?",
      "Savaştan dönen askerin derdi gibi: herkes hayatta ama kimse yaşamıyor."
     ],
     [
      "Nazif'in borç defterinde siz var mıydınız?",
      "Vardım. Aylığımın yarısını o alırdı, «faiz» diye. Plevne'nin gazisi tahsildara faiz öder. Ne zaman!"
     ]
    ],
    [
     [
      "Gece dışarıda bir şey gördünüz mü?",
      "Eve yürürken fener söndü. Karanlıkta iskele tarafından ayak sesleri geldi. Ağır adımlar, yük taşır gibi."
     ],
     [
      "Plevne ile bu gece neden benziyor?",
      "O gece de gökyüzü kızıldı. Toplar yüzünden. Ertesi sabah ölüleri saydık. Burada da öyle oldu."
     ],
     [
      "Hanımınızı nasıl kaybettiniz?",
      "Ben kahvehanedeydim, o evde. Bent yarılınca koştum. Kapıya kadar su gelmişti. Fatma'm yatağında, uyurken. Uyurken gitti en azından."
     ],
     [
      "Hızır Reis'i tanır mısınız?",
      "Hızır sağlam adam. Taşkın gecesi on dört kişiyi kayığıyla çıkardı. Bir askerden daha cesur."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsunuz?",
      "Kahvehanede o akşam herkes onu öldürmek istedi evlat, gözlerinden okudum. Ama öldürmeyi istemek başka, yapmak başka. Yapan kişi gece uyuyamıyor şimdi."
     ],
     [
      "Bir askere göre adalet nedir?",
      "Herkesin ölüsüne eşit ağlanmasıdır. Bu köyde ölüler eşit, dirileri değil."
     ],
     [
      "Ne dilersiniz?",
      "Hanımımın yanına gitmeyi. Ama önce bu katili bulun. Ölmeden bir adalet görmek istiyorum."
     ],
     [
      "Son sözünüz nedir çavuşum?",
      "Savaşta düşman bellidir evlat. Burada düşman kâğıtta, mühürde, faizde. Nazif öldü, kâğıtlar yaşıyor. Asıl onları bulun."
     ]
    ]
   ]
  },
  {
   "id": "hamam_saliha",
   "numericId": 506,
   "buildingId": "hamam",
   "isChild": true,
   "name": "Hamamcının Kızı Saliha",
   "age": 11,
   "gender": "female",
   "role": "Hamam Yardımcısı",
   "greeting": "Annem burada değil dedektif amca... Ben kurnaları siliyorum.",
   "background": "Hamamcı Hayriye'nin küçük kızı. Ablası Zeynep taşkında öldü, cesedi hamamın önündeki kıyıya vurdu. Ablasının tarağını taşır.",
   "rounds": [
    [
     [
      "Adın ne?",
      "Saliha. On bir yaşındayım. Annemle hamamda çalışırım. Kurnaları silerim, taşları yıkarım."
     ],
     [
      "Ablanı tanır mıydın?",
      "Zeynep ablam. Düğünü olacaktı. Kına gecesinde ben de kına yaktım. Sonra taşkın oldu. Ablam kapımızın önüne geldi, ölü."
     ],
     [
      "Cinayet gecesi neredeydin?",
      "Hamamda. Annem külhanı yaktı, ben uyuyordum. Annemin yanında uyurum, tek uyuyamam."
     ],
     [
      "Hamamı sever misin?",
      "Severim. Kadınlar gelince gülüyorlar. Dışarıda kimse gülmüyor ama hamamda gülüyorlar."
     ]
    ],
    [
     [
      "Gece hamamda ne duydun?",
      "Gece bir adamın öksürdüğünü duydum, sıcaklıkta. Sonra kapı sesi. Sonra annemin körüğü."
     ],
     [
      "Annen o gece ne yaptı?",
      "Göbek taşını sabaha kadar yıkadı. Çok ağladı. Bana «sen bir şey duymadın» dedi. Ama ben duydum."
     ],
     [
      "Peştamal neden külhanda?",
      "Annem yaktı. Ama hepsi yanmadı, ben gördüm. Korktum, söylemedim."
     ],
     [
      "Dışarıda kimi gördün?",
      "Dokumacı Hacer teyze iskeleye gidiyordu, elinde kırmızı ip vardı. Her kızıl ayda gider."
     ]
    ],
    [
     [
      "Soyunmalıkta kimler kalıyor?",
      "İki teyze. Geceleri gelirler. Yüzlerinde morluk olur. Annem onlara çorba verir. Kimseye söylememem lazım."
     ],
     [
      "Nazif Bey hamama geldi mi?",
      "Akşam geldi. Her yeri ölçtü. «Kadınlar dereye gitsin» dedi. Annem ona su kovasını fırlatacaktı, tuttu kendini."
     ],
     [
      "Ablanın tarağı neden sende?",
      "Onun saçını tarardı. Şimdi benimkini tarıyorum. Annem «ablan gibi olmuşsun» diyor, sonra ağlıyor."
     ],
     [
      "Hacer teyzeyle konuştun mu?",
      "Hayır. Kırmızı ip taşıyordu, korktum. Ama Hacer teyze iyidir, bana bez bebek dokudu."
     ]
    ],
    [
     [
      "Annen kızgın mıydı o gece?",
      "Çok. Nazif Bey gittikten sonra kurnayı yumrukladı. Eli kanadı. Sonra «Zeynep'im» dedi, oturdu."
     ],
     [
      "Körük sesini ne zaman duydun?",
      "Gece yarısından sonra. Çok uzun sürdü. Hamam çok ısındı, terledim."
     ],
     [
      "Neden kimseye söylemedin?",
      "Annemi korumak için. Annem başka kimsesi kalmadı, sadece ben varım. Ben de sadece annem."
     ],
     [
      "Leyla'yı tanır mısın?",
      "Leyla benim arkadaşım. O da ablasını kaybetti. Biz ikimiz abla kulübüyüz. Ablası olmayanlar kulübü."
     ]
    ],
    [
     [
      "Kimden şüpheleniyorsun?",
      "Bilmiyorum... Annem değil! Annem iyi biri. Annem ölü yıkar, ağlar, ama kimseyi öldürmez."
     ],
     [
      "Büyüyünce ne olacaksın?",
      "Hamamcı. Annem gibi. Kadınlar gelsin, gülsünler. Kimse kapatamasın."
     ],
     [
      "Ablana ne söylemek isterdin?",
      "«Kınan hâlâ elinde mi» diye sorardım. Elleri kırmızıydı gömerken."
     ],
     [
      "Bana başka ne söyleyebilirsin?",
      "Annemi kızdırmayın ne olur. O çok yorgun. Ben de yorgunum ama ben çocuğum, geçer."
     ]
    ]
   ]
  }
 ]
};
