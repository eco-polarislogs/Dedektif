# Dedektif 3D — Oyuncu Gözüyle Değerlendirme ve İyileştirme Planı

*30 Aralık 2026. Kaynak: paketlenmiş oyunun otomatik turu (açılıştan beş kasabaya, odalar, delil, sorgu, pano), editördeki çevre ve kadro çekimleri, kullanıcı notları.*

## 1. Oynanış turu: ne gördüm

| Adım | İyi | Kötü / hata |
|---|---|---|
| Açılış ve vaka haritası | Masadaki 3D maket, sinematik kamera, kilitli dosyalar | — |
| Kasabaya iniş | Yağmur, sis, gaz lambaları, yeni bulutlu gök | **Ekranı kaplayan beyaz parlama (hata)**: yeni şekillerdeki sıfır alanlı üçgenler NaN ışık üretti, bloom büyüttü. Düzeltildi. |
| Olay yeri | Şerit, kalabalık, Çetin'in yönlendirmesi | Ceset "taş yığını" gibi duruyor; örtü iki küreden ibaret; ceset başında sinematik an yok |
| Sokaklar | Dükkân tabelaları artık boyalı pano | Kasabalılar birbirine çok benziyor; hayvanlar duruyor, ses yok; sürpriz olay yok |
| İç mekânlar | Raflar, karkaslar, ot demetleri, kapı ve saklama yerleri | **Odalarda şüpheli dışında kimse yok** (web'de kahvehanede oturan amcalar var); raf ürünleri kutu gibi |
| Delil | Fareyle arama, parlama, inceleme masası | Kart üzerindeki delil fotoğrafı düz (2D) görünüyor |
| Sorgu | Yerel yapay zekâ: niyet, ses, tekrar farkındalığı | — |
| Karar | Vaka panosu | Karar anı sinematik değil (web'deki dedektif videosu gibi bir an yok) |

## 2. Plan (öncelik sırasıyla)

### A. Hatalar (hemen)
1. **Beyaz ekran parlaması.** Sıfır alanlı üçgenler atılır, geçersiz normaller onarılır, kamerada `stopNaN` açılır. ✅
2. Paket turunu her büyük değişiklikten sonra çalıştır: beyaz ekran, eksik kare, istisna.

### B. Yaşayan iç mekânlar
1. Her girilebilen binaya mesleğine göre **oturan ve ayakta duran yan karakterler**: kahvehanede tavla ve okey oynayan, çay içen amcalar, bakkalda müşteri, fırında sıra bekleyen, hanında yolcu, camide cemaat, mektepte çocuklar.
2. Yaklaşınca kendiliğinden **tek cümlelik sözler** (selam, dedikodu, kasabanın havası). Soru sorulursa yerel yapay zekâ cevaplar.
3. Oturma, çay yudumlama, gazete okuma ve kâğıt oynama hareketleri.

### C. Herkes farklı
1. Her kasabalıya tohumla **boy, kilo, omuz, yaş ve duruş** farkı, kıyafet tonu, şapka ya da başı açık, sakal, bıyık, gözlük, baston ve sepet.
2. MPFB genel havuzunu 9'dan 24 kişiye çıkar (farklı yaş, cinsiyet, beden, kıyafet).

### D. Canlı hayvanlar
1. Köpek, kedi, tavuk, güvercin ve at için **davranış**: dolaşma, yere eğilip yeme ve su içme, uyuma, ürküp kaçma; köpek dedektife koşar ve kuyruk sallar, kedi bacağa sürtünür.
2. Hayvan sesleri: havlama, miyavlama, gıdaklama, kanat, kişneme (sentez).
3. Birileri tavukları besler, at arabası durakta su içer.

### E. Sinematik anlar
1. **Ceset başında:** beyaz örtü (gerçek kumaş, kişinin biçimini alır). İncelemede kamera çömelir, dedektifin eli örtüyü kaldırır, yüz görünür.
2. **Karar anı:** pano karartılır, dedektif yağmurda sigarasını yakar gibi tek kare (web arka plan videosundaki gibi), sonra isim söylenir.
3. **Sürprizler:** Karaorman'da karanlıkta bir göz parlaması ve kaçan siluet; uzaktan seslenip yaklaşan biri; koşan köpek; birden çakan yıldırım ve gök gürültüsü; sokakta top oynayan, çember çeviren çocuklar ve uzaktan çocuk sesleri.

### F. Delil ve raflar (görsel zenginlik)
1. Delil kartında düz fotoğraf yerine **dönen 3D model** (ışıklı inceleme masası), toz ve UV katmanları canlı.
2. Raflarda gerçek biçimli ürünler: etiketli ilaç şişeleri, kavanozlar, ayakkabı ve çizme, ağzı açık ve içi dolu çuval (bulgur, fasulye, kahve), tartı, kalıp sabun, tütün balyası.

### G. README
1. Oynanış GIF'i, sorgu tutanağı (masum ve katilin aynı sorulara gerçek cevapları), kurulum için 3 adım, kasaba vitrini. ✅ (kısmen)

## 3. Ölçüt
Her adımdan sonra editör kareleri ve paket turu: beyaz ekran yok, istisna yok, her odada en az bir canlı kişi, her kasabada en az üç hareketli hayvan.
