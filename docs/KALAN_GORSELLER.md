# Web sürümü: kalan görseller (Antigravity için)

*30 Aralık 2026.* Web oyununda görsel dışında eksik iş kalmadı. Aşağıdaki dosyalar çizilip **tam bu yola, bu adla** kaydedilince oyunda kendiliğinden görünür. Çizilene kadar oyun kasabanın renginde bir yedek kart gösterir, hiçbir yer kırık görünmez.

Her görsel eklendikten sonra bir kez şu komutu çalıştır (oyun yeni görseli tanısın):

```
python scratch/make_image_manifest.py
```

**Ortak kurallar:** 1887 Anadolu kasabası, noir, gerçekçi resim. Görselin içine **yazı koyma** (tabela, etiket yok; model Türkçe harfleri bozuyor). Kadınlar başörtüsüz/peçesiz, 1880'ler şehir kıyafeti (ceket + uzun etek, dantel bluz, topuz saç). Neon, araba, elektrik ampulü, telefon yok.

- Portre: 3:4 dikey `.jpg`, belden yukarı, karakter ortada, önünde tezgâh/eşya yok
- Delil: kare `.jpg`, koyu zemin, tek nesne
- İç mekân / orman noktası: 1920x1080 `.jpg`, içinde kimse yok

## 1. Sisören (3 portre)

Mevcut portreler yanlış kişiyi gösteriyordu; yeni adlarla bekleniyor.

| Dosya | Kim |
|---|---|
| `wwwroot/images/towns/sisoren/npcler/npc_310_tiryaki_osman.jpg` | Tütün Tiryakisi Osman: yaşlıca erkek, tütüncüde oturan müdavim, elinde çubuk/tespih (şu anki görsel bir garson) |
| `wwwroot/images/towns/sisoren/npcler/npc_313_kucuk_ayse.jpg` | Küçük Ayşe: 9 yaşında kız çocuğu, sokak çocuğu, meraklı bakışlı |
| `wwwroot/images/towns/sisoren/npcler/npc_314_bekci_recep.jpg` | Gece Bekçisi Recep: 60 yaşında erkek, elinde fener ve sopa, pelerin |

İsteğe bağlı (karar ekranındaki "hapiste" kareleri de aynı kişileri göstermeli): `npcler/jail_npc_310.png`, `jail_npc_313.png`, `jail_npc_314.png` yukarıdaki kişilerle yeniden çizilebilir.

## 2. Yıkıkköy (17 görsel)

Ayrıntılı tarif: `docs/yikikkoy_gorsel_listesi.md` (her görselin karakter/eşya açıklaması orada).

**Şüpheli portreleri:** `wwwroot/images/towns/yikikkoy/npcler/`
- `npc_401.jpg` Mezarlık Bekçisi Kadir (62, erkek)
- `npc_405.jpg` Fenerci Bahri (49, erkek)
- `npc_407.jpg` Kayıkçı Gülizar (39, kadın)
- `npc_416.jpg` Aktar Şükrüye (67, kadın)

**Yan karakter portreleri:** aynı klasör
- `npc_501.jpg` Deli Dursun (60, eski bent ustası)
- `npc_502.jpg` Küçük Leyla (9, kız çocuğu)
- `npc_503.jpg` Bohçacı Zarife (44, kadın)
- `npc_504.jpg` Hancı Çırağı Yakup (16, erkek)
- `npc_505.jpg` Emekli Topçu Necip (71, erkek)
- `npc_506.jpg` Hamamcının Kızı Saliha (11, kız çocuğu)

**İç mekân:** `wwwroot/images/towns/yikikkoy/interiors/hizir_kayigi_interior.jpg` (Hızır Reis'in kırk yıllık katranlı kayığı)

**Deliller (Hızır'ın kayığı):** `wwwroot/images/towns/yikikkoy/deliller/`
- `4221.jpg` Kırık kürek palası, çatlağında kurumuş kan
- `4222.jpg` Kayıkçının defteri (15 isim)
- `4223.jpg` Islak halat, ucunda koyu leke
- `4224.jpg` Küf bağlamış deri altın kesesi, mühürlü
- `4225.jpg` Camı isli, fitili bitmiş kayık feneri
- `4226.jpg` Bez parçasına sarılı tek bir çocuk pabucu

## 3. Karaorman (3 orman noktası)

Ayrıntılı tarif: `docs/karaorman_gorsel_listesi.md`. Klasör: `wwwroot/images/towns/karaorman/noktalar/`
- `hizar.jpg` Terk edilmiş su çarklı kereste hızarı, çatısı yarı çökük
- `sifaci.jpg` Saçaklarından kuru ot sarkan alçak şifacı kulübesi
- `ulu_cam.jpg` Ormanın en yaşlı, devasa çamı; dibinde ezilmiş otlar

## Toplam

Sisören 3 (+3 isteğe bağlı), Yıkıkköy 17, Karaorman 3 = **23 zorunlu görsel**.
3D oyunun görsel eksiği yok: 3D'de her şey koddan üretiliyor.
