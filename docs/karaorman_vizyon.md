# Karaorman — Son Kasaba Vizyonu (onaylandı, 2026-12-15'te yapıldı)

> Uygulanan hâli: 10 orman noktası, 12 patika, 7 şüpheli (601-607), sis 16 adım, Çetin 9. adımda kaybolur, Gece Çizelgesi (2 doğrulama hakkı), 5 kartlık final. Kaynak: `scratch/karaorman_story/story.json` → `python scratch/build_karaorman_story.py`. Görseller: `docs/karaorman_gorsel_listesi.md`.

Tema: mor sis, çam ormanı, 1887. Son dosya: dedektifin kendisi de hikâyenin parçası.

## Temel fikir: bina yok, iz var
- Harita bir köy değil, **orman yolları ağı**: kesişen patikalar, açıklıklar, bir kömür ocağı, bir avcı kulübesi, bir kurumuş dere, bir kayın ağacı (üzerinde oyulmuş harfler).
- Oyuncu "binaya girmez", **bir noktadan ötekine yürür**. Her yürüyüş sisi biraz kalınlaştırır (Yıkıkköy'deki gece saatinin orman karşılığı).
- Haritanın büyük kısmı başta **görünmez**: bir iz (ayak izi, kırık dal, kan damlası) bulununca sıradaki patika açılır. Harita oyuncunun buldukça çizdiği bir krokidir.

## Kurban yok, kayıp var
- Dava bir cinayetle değil, **bir kaybolmayla** başlar: ormana giren oduncu kafilesinden biri dönmedi.
- Oyuncu önce "ölü mü, kaçtı mı, saklanıyor mu?" sorusunu cevaplar. Cinayet olduğu ortada değildir; yanlış sorudan başlayan dava.

## Farklı çözüm yolu: zaman çizelgesi
- Suçlama panosu yerine **gece çizelgesi**: 6 kişinin o gece hangi saatte hangi açıklıkta olduğunu yerleştirirsin (Golden Idol'ün boşluk doldurma mantığı).
- Çizelgede 3 doğru yerleştirme olunca oyun "doğru yoldasın" der (Obra Dinn'in üçlü onayı). Katil, çizelgede kimsenin olmadığı yerde kalan kişidir.
- Sorgu buton turları yine var ama az kişiyle (6-8). Kişi sayısı küçülür, derinlik artar. 34 bina kuralı bilinçli olarak kırılır: son kasaba "çok"la değil "derin"le akılda kalır.

## Unutulmaz final
- Çetin ilk kez ayrılır: "Ben derenin öbür yakasına bakarım amirim." Sisten dönmez.
- Son delil, önceki dört kasabadan birer nesnedir (çantada taşınan "hatıra"). Dört davanın kurbanları arasındaki ortak isim Karaorman'a çıkar: dört cinayetin parası bu ormandan geçmiştir.
- İki son: doğru çizelge Çetin'i sisten çıkarır; yanlış çizelge sis kapanır, dosya "faili meçhul" damgası alır.

## Teknik iskelet (Yıkıkköy altyapısından)
- KaraormanConfig/Engine: binalar yerine `nodes` (açıklıklar) + `edges` (patikalar, `unlockedBy: delilId`).
- Sis sayacı = Yıkıkköy NIGHT modülünün kopyası (adım sayısı).
- Sunucu: YikikkoyEndpoints kalıbı; katil 6-8 kişiden; ek uç: `/api/karaorman/timeline` (yerleştirmeyi doğrular, kaç doğru olduğunu söyler, hangisi olduğunu söylemez).
- Önceki kasabalardan taşınan hatıra: localStorage'daki ilerleme kaydına `keepsakes` alanı.
