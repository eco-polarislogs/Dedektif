"""Sisören'in 21 okunabilir belgesi: web görselleri (doc_XXXX.jpg) ve 3D metinleri (documents.json) tek kaynaktan üretilir.

Kural: katil her oyunda rastgele seçilir. Bu yüzden belgeler itiraf, cinayet planı veya suçluyu ele veren ifade içermez;
yalnızca o kişinin Halil Efendi ile arasındaki meseleyi gösterir. Metinde "tehdit", "maktul", "kurban", "katil", "cinayet",
"öldür", "ölüm", "intikam", "şantaj" geçemez (üretim bu kelimeleri bulursa durur).

Çalıştırma: python scratch/generate_realistic_docs.py
"""
import json
import math
import os
import random
import re
import sys

import numpy as np
from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
OUT = os.path.join(ROOT, 'wwwroot', 'images', 'towns', 'sisoren', 'deliller')
PAPER = os.path.join(OUT, 'sisoren_old_paper_bg.png')
WOOD = os.path.join(ROOT, 'Dedektif_3D', 'Assets', 'Resources', 'PBR', 'wood_d.png')
DOCS_JSON = os.path.join(ROOT, 'Dedektif_3D', 'Assets', 'Resources', 'Web', 'documents.json')
F = 'C:/Windows/Fonts/'
FORBIDDEN = re.compile(r'tehdit|maktul|kurban|katil|cinayet|öldür|\bölüm|intikam|şantaj|susturma|kanla', re.I)

T, S, R, TY, TB, HW, HB, RED, L, ST, STRIP, ROW, GAP, BODY, SK = 'title', 'sub', 'rule', 'type', 'typeb', 'hand', 'handb', 'red', 'label', 'stamp', 'strip', 'row', 'gap', 'body', 'sketch'

DOCS = {
    2011: ('telegraph', [
        (T, 'POSTA VE TELGRAF NEZARETİ'), (S, 'SİSÖREN TELGRAF MERKEZİ — ŞİFRELİ ŞERİT'), (R,),
        (TB, 'KOD NO: #TEL-882-SIS  |  TARİH: 24 EKİM 1887'), (TY, 'ALICI: HALİL EFENDİ (Maden İşletmecisi)'), (GAP, 16),
        (STRIP, '--. . -.-. .   -.-- .- .-. .. ... ..   --. --- .-.. -.. .'),
        (STRIP, 'DEFTER MADEN YOLUNDAKI ESKI VAGONDA STOP'),
        (STRIP, 'GECE YARISI GOLDE BULUSMA STOP'),
        (STRIP, 'TELLER SABAHA KADAR KAPALI KALACAK STOP'), (GAP, 22),
        (L, '[Kalemle düşülmüş not]:'), (HW, 'Bu şerit çöp kovasından çıktı. Gönderen hanesi boş.'), (HW, "Hat o gece 23.40'ta kesilmiş, kayda geçmedi."),
        (ST, 'GİZLİ KAYIT'),
    ]),
    2015: ('paper', [
        (T, 'KARALAMA KÂĞIDI'), (R,), (GAP, 12),
        (HB, 'Halil Efendi,'), (HW, 'Telgraf tellerinden geçen her haber bir yere yazılır.'),
        (HW, 'Madendeki gece sevkiyatlarının ve madenci'), (HW, 'ailelerinin maaş hesabının kopyaları elimde.'),
        (HW, 'Vilayete gidecek dosya hazır.'), (GAP, 10), (HW, 'Bu akşam telgrafhaneye uğrarsan konuşuruz.'), (HW, 'Yarın sabah posta çıkıyor.'),
        (GAP, 24), (L, '[Gönderen adı usturayla kazınmış]'),
    ]),
    2023: ('ledger', [
        (T, 'SİSÖREN KAHVEHANESİ VERESİYE'), (S, '1887 Güz Dönemi Hesapları'), (R,),
        (ROW, 'Çoban Durmuş', '120 Kuruş (Ödendi)'), (ROW, 'Gazyağcı Şevket', '310 Kuruş'), (ROW, 'Hurdacı Zehra', '480 Kuruş'),
        (ROW, 'Madenci Halil Efendi', '65.000 Kuruş', True), (ROW, 'Hayalî Nejat', '250 Kuruş'), (ROW, 'Sahaf Hikmet', '85 Kuruş'), (GAP, 24),
        (L, '[Deftere sıkıştırılmış not]:'), (HW, 'Halil Efendi kahvehaneyi ipotek ettirmek istiyor.'), (HW, 'Senedin vadesi cuma günü doluyor.'), (HW, 'Ocağın altındaki gevşek tahta onarılacak.'),
        (ST, 'HACİZ BEKLİYOR'),
    ]),
    2032: ('paper', [
        (T, 'SİSÖREN HAYAL FENERİ SALONU'), (S, '"GECENİN GÖLGELERİ" (1887) — AFİŞ ARKA YÜZÜ'), (R,), (GAP, 10),
        (L, '[Mor mürekkeple yazılmış]:'), (HW, 'Nejat, makine odasındaki sandıklar sayıldı.'), (HW, 'Halil Efendi yarın hesabı görmeye gelecek.'), (HW, 'Deftere her şey işlendi.'), (GAP, 22),
        (L, '[Başka bir el yazısıyla]:'), (RED, "Son gösteri gece 02:00'de."), (RED, 'Perde kapanınca konuşuruz.'),
    ]),
    2033: ('ticket', [
        (T, 'SİSÖREN HAYAL FENERİ'), (S, 'GİRİŞ BİLETİ'), (R,),
        (TB, 'GÖSTERİ: Gece Yarısı Özel Gösterisi (01:30)'), (TY, 'SALON: Balkon / Arka Sıra No: 13'), (GAP, 12),
        (L, '[Yırtık kenarda kurşun kalemle]:'), (HW, "Saat 02:00'de makine dairesine gel."), (HW, 'Kimseye görünme.'),
    ]),
    2042: ('ledger', [
        (T, 'SİSÖREN DAĞ BAKKALI'), (S, 'VERESİYE SAYFASI #412'), (R,), (TB, 'Müşteri: Madenci Halil Efendi'),
        (ROW, '10 Çuval Un, 5 Kilo Çay', '450 Lira (Ödenmedi)'), (ROW, 'Dükkân İpotek Senedi', '40.000 Lira', True), (GAP, 20),
        (L, "[Sayfa kenarına, Halil Efendi'nin yazısıyla]:"), (HW, 'Cemile Hanım, bu hafta kapanmazsa dükkânın senedi'), (HW, 'bana geçer. Kayıtlarım tamdır.'), (GAP, 18),
        (L, "[Kırmızı kalemle, Cemile'nin yazısı]:"), (RED, 'Dükkânımı kolay kolay bırakmam.'), (RED, 'Kiler kapısı onarılacak, fare ilacı bitti.'),
    ]),
    2045: ('paper', [
        (T, 'SİSÖREN KADILIĞI TASDİKLİ SENET'), (S, 'REHİN VE MÜLKİYET DEVRİ'), (R,), (GAP, 8),
        (TB, 'Borçlu: Bakkal Cemile Hanım'), (TB, 'Alacaklı: Madenci Halil Efendi'), (TB, 'Tutar: 40.000 Lira'), (GAP, 12),
        (BODY, "Şart: Vadesinde ödenmediğinde Sisören Dağ Bakkalı'nın tüm tapu hakları Halil Efendi'ye devrolunur."),
        (ST, 'VADESİ DOLMUŞTUR'),
    ]),
    2051: ('paper', [
        (T, 'BÜYÜK OSMANLI TARİHİ — CİLT IV'), (S, 'OYULMUŞ SAYFALAR ARASINDAN ÇIKAN KROKİ'), (R,),
        (TB, 'SİSÖREN ESKİ MADEN GALERİSİ'), (SK, 190), (TY, 'Kuzey Galerisi (Kilitli)'), (TY, 'Maden Çıkışı (Sisli Patika)'), (GAP, 16),
        (L, "[Sahaf Hikmet'in el yazısı]:"), (HW, 'Halil Efendi bu krokiyi almak için üç kez geldi.'), (HW, 'Atalarımın emanetidir, satılık değildir.'),
    ]),
    2052: ('page', [
        (T, 'SARARMIŞ KİTAP KENARI'), (R,), (GAP, 6),
        (RED, "Kardeşim, H. Efendi'nin gözü doymuyor."), (RED, 'Dün gece dükkânı gözetledi.'), (RED, '12. sayfa, 4. satır.'), (RED, "Saat 02:00'de maden girişi kilitli olacak."), (RED, '— H.'),
    ]),
    2055: ('paper', [
        (T, 'VERASET VE İNTİKAL VASİYETNAMESİ'), (S, '(MÜSVEDDE)'), (R,), (GAP, 8),
        (TB, 'Miras Bırakan: Halil Efendi'), (TB, 'Lehdar: Sahaf Hikmet'), (TY, 'Konu: Nadir el yazmaları ve krokiler'), (GAP, 22),
        (L, '[Kenar notu]:'), (HW, 'İmza elden geçirilmiş gibi. Mürekkep kurumadan'), (HW, 'üstüne parmak izi bulaşmış.'),
        (ST, 'TASDİK EDİLMEMİŞTİR'),
    ]),
    2061: ('ledger', [
        (T, 'SİSÖREN KÖYÜ MUHTARLIĞI'), (S, 'NÜFUS VE ARAZİ KÜTÜK DEFTERİ #12'), (R,),
        (TY, 'Hane: 29  |  Sayfa: 184  |  Cilt: IV'), (TB, 'Kişi Adı: Halil Efendi (Maden Müteahhidi)'), (GAP, 12),
        (L, '[BU SATIR ASİTLE SİLİNMİŞ]'), (TY, 'Miras Payı: 840 Dönüm Yayla Arazisi'), (TY, '-> Meliha Hanım mülkiyetine tescil edilmiştir.'), (GAP, 22),
        (L, '[Kurşun kalemle, kim yazdığı belli değil]:'), (HW, 'Bu sayfa müfettişe gösterilecek.'),
    ]),
    2063: ('paper', [
        (T, 'DEFTERHANE NEZARETİ'), (S, 'YAYLA VE ORMAN MÜLKİYET SENEDİ'), (R,), (GAP, 8),
        (TB, 'Parsel: Sisören Çamtepe Mevkii No: 712'), (TB, 'Hak Sahibi: Meliha Hanım (Muhtar)'), (TY, 'Önceki Malik: Köy Tüzel Kişiliği'), (TY, '/ Halil Efendi Hissesi'),
        (ST, 'DEVİR TARİHİ OKUNMUYOR'),
    ]),
    2065: ('paper', [
        (T, 'VİLAYET MÜFETTİŞLİĞİ'), (S, 'ÖN İNCELEME BİLDİRİSİ'), (R,), (TB, 'Sisören Köyü Muhtarlığına,'), (GAP, 6),
        (BODY, "Köy sakinlerinden Halil Efendi'nin başvurusu üzerine, köy meralarının devri ve zimmet iddiaları hakkında idari inceleme başlatılmıştır. Müfettiş heyeti yarın sabah intikal edecektir."), (GAP, 22),
        (L, '[Kenara yazılmış not]:'), (HW, 'Evraklar sabaha kadar hazır olmalı.'),
    ]),
    2072: ('thin', [
        (T, 'İNCE TÜTÜN SARMA KÂĞIDI'), (S, '(İÇİNE YAZILMIŞ NOT)'), (R,), (GAP, 8),
        (HW, 'Nermin Hanım, limandan gelen Virginia tütünleri'), (HW, 'dağ deposunda. Halil Efendi depoyu sordu,'), (HW, '20.000 Lira istiyor.'), (HW, 'Sisli gecelerde yük taşımayalım.'), (GAP, 6), (HW, '— Dağ Kuryesi'),
    ]),
    2085: ('paper', [
        (T, 'DİREĞE TUTTURULMUŞ NOT'), (R,), (GAP, 12),
        (HB, 'Halil Efendi!'), (HW, 'Sürümün su içtiği dereye maden suyu akıyor,'), (HW, 'dedik, dinlemedin.'), (HW, 'Dün gece üç gebe koyunum telef oldu.'), (HW, 'Zararımı köy odasında konuşacağız.'), (GAP, 14), (HB, '— Çoban Durmuş'),
    ]),
    2093: ('ledger', [
        (T, "ŞEVKET'İN GAZYAĞI DÜKKÂNI"), (S, 'TESLİMAT JURNALİ'), (R,), (TB, 'Tarih: 24 Ekim Gece  |  Yük katırı: No. 4'),
        (ROW, '23:45  Madenci Halil Efendi Konutu', '1 Varil Gazyağı', True), (GAP, 26),
        (L, '[Not]:'), (HW, 'Teslim pusulasında alıcı imzası yok.'), (HW, 'Aynı satır sonradan başka mürekkeple yazılmış.'),
    ]),
    2104: ('receipt', [
        (T, 'SİSÖREN HURDA & KANTAR'), (S, 'KANTAR TARTIM MAKBUZU'), (R,),
        (TB, 'MAKBUZ NO: #8921'), (TB, 'SAAT: 02:18 (GECE)'), (TY, 'MALZEME: 420 KG RAY VE ÇELİK HURDA'), (TY, 'TARTAN: Z.'), (GAP, 20),
        (L, '[Arka yüzünde kurşun kalemle]:'), (HW, 'Pres sabaha kadar çalıştı.'), (HW, "Halil Efendi'nin payı ayrıldı."),
    ]),
    2111: ('torn', [
        (T, 'ESKİ YIRTIK MEKTUP PARÇASI'), (R,), (GAP, 14),
        (HB, 'Zeynep Hanım,'), (HW, 'Yıllar önce olan o meselenin aslını'), (HW, 'ikimiz de biliyoruz.'), (HW, 'Bu sırrın bir bedeli var.'), (HW, 'Bu gece son bileziği de pencerenin'), (HW, 'pervazına bırakırsın.'), (GAP, 14), (HB, 'Halil'),
    ]),
    2121: ('paper', [
        (T, "HATİCE NİNE'NİN ESKİ DAĞ ALBÜMÜ"), (R,), (TY, '1861 yılına ait sararmış bir fotoğrafın arkasında:'), (GAP, 14),
        (HW, 'Sisören Dağları bizim yurdumuzdur.'), (HW, 'Bu topraklar ecnebi şirketlere satılmaz.'), (GAP, 24),
        (L, "[Hatice Nine'nin notu]:"), (RED, 'Topraklarımızı kimseye vermeyiz oğul.'),
    ]),
    2125: ('burnt', [
        (T, 'ARAZİ DEVİR VE FERAGAT SENEDİ'), (S, 'SİSÖREN DAĞ KÖYÜ TOPLU SATIŞ PROTOKOLÜ'), (R,),
        (TY, 'Satıcı: Madenci Halil Efendi'), (TY, '(Yetkisiz Köy Temsilcisi)'), (TY, 'Alıcı: Doğu Madencilik ve Taşocağı Şirketi'), (TY, 'Devredilen: Sisören Yaylası ve 40 Köy Parseli'), (GAP, 12),
        (L, '[Şöminede kısmen yanmış bölüm]'), (TY, 'Köylüler evlerinden tahliye edilecek...'), (GAP, 12),
        (L, "[Hatice Nine'nin el yazısı]:"), (HW, 'Bu kâğıdı ateşe attım ama Halil vazgeçmedi.'), (HW, 'Topraklarımızı kimseye vermeyiz oğul.'),
    ]),
    2132: ('paper', [
        (T, 'GİZLİ BÖLMEDEKİ KÂĞITLAR'), (R,), (TY, 'Sahte nüfus tezkeresi ve el yazısı defter:'), (TY, 'Tezkerede yazan ad: Hasan Çelik'), (TB, 'Gerçek Adı: Halil Efendi (Eski Maden Sabıkalısı)'), (GAP, 16),
        (L, '[Defterden]:'), (HW, 'Yamaç evleri dürbünle izlendi.'), (HW, 'Emine Hanım yalnız yaşıyor.'), (GAP, 16),
        (L, "[Emine Hanım'ın günlüğünden]:"), (RED, 'Köprü yolunu artık kullanmıyorum.'), (RED, 'Kapımın önünde ayak izleri var.'),
    ]),
}

# Web sürümü sonraki bir dönemde geçer: aynı belgelerin web karşılıkları
WEB = [
    ('POSTA VE TELGRAF NEZARETİ', 'T.C. POSTA VE TELGRAF İDARESİ'), ('DEFTERHANE NEZARETİ', 'T.C. TAPU VE KADASTRO'),
    ('VİLAYET MÜFETTİŞLİĞİ', 'VALİLİK MÜFETTİŞLİĞİ'), ('KADILIĞI', 'NOTERLİĞİ'), ('HAYAL FENERİ SALONU', 'SİNEMASI'), ('HAYAL FENERİ', 'SİNEMASI'),
    ('Hayalî Nejat', 'Sinemacı Nejat'), ('GÖSTERİ:', 'FİLM:'), ('Özel Gösterisi', 'Özel Seansı'), ('Son gösteri', 'Son seans'), ('Gazyağcı Şevket', 'Tüpçü Şevket'),
    ('GAZYAĞI DÜKKÂNI', 'TÜP DEPOSU'), ('1 Varil Gazyağı', '1 Tüp'), ('Yük katırı: No. 4', 'Kamyonet: No. 4'), ('nüfus tezkeresi', 'nüfus cüzdanı'), ('Tezkerede', 'Cüzdanda'),
    ('1887', '1952'), ('1861', '1921'),
]


def web_text(s):
    for a, b in WEB:
        s = s.replace(a, b)
    return s


def font(name, size):
    return ImageFont.truetype(F + name, size)


def fbm(shape, scale, seed, octaves=4):
    rng = np.random.default_rng(seed)
    h, w = shape
    out = np.zeros(shape, np.float32)
    amp, total = 1.0, 0.0
    for o in range(octaves):
        s = max(2, int(scale * 2 ** o))
        grid = rng.random((s + 2, int(s * w / h) + 2)).astype(np.float32)
        im = Image.fromarray((grid * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)
        out += np.asarray(im, np.float32) / 255 * amp
        total += amp
        amp *= 0.5
    return out / total


def wood_bg(w, h, seed):
    try:
        wood = Image.open(WOOD).convert('RGB').resize((max(w, h),) * 2)
        wood = wood.crop((0, 0, w, h))
    except OSError:
        wood = Image.new('RGB', (w, h), (60, 42, 28))
    a = np.asarray(wood, np.float32) * 0.26
    yy, xx = np.mgrid[0:h, 0:w]
    v = 1 - 0.55 * (((xx - w / 2) / (w / 2)) ** 2 + ((yy - h / 2) / (h / 2)) ** 2)
    return Image.fromarray(np.clip(a * v[..., None], 0, 255).astype(np.uint8))


def base_paper(kind, seed):
    random.seed(seed)
    W, H = 896, 1200
    paper = Image.open(PAPER).convert('RGB').resize((W, H))
    if seed % 2:
        paper = paper.transpose(Image.FLIP_LEFT_RIGHT)
    yy, xx = np.mgrid[0:H, 0:W]
    lift = 1.32 + 0.16 * np.exp(-(((xx - W / 2) / (W * 0.4)) ** 2 + ((yy - H * 0.42) / (H * 0.42)) ** 2))
    paper = Image.fromarray(np.clip(np.asarray(paper, np.float32) * lift[..., None] + 6, 0, 255).astype(np.uint8))
    if kind in ('paper', 'telegraph', 'ledger', 'page'):
        return paper, (100, 92, 796, 1110)
    if kind == 'burnt':
        a = np.asarray(paper, np.float32)
        n = fbm((H, W), 3, seed, 5)
        yy, xx = np.mgrid[0:H, 0:W]
        edge = (xx / W) * 0.55 + (yy / H) * 0.65 + (n - 0.5) * 0.55
        burn = np.clip((edge - 0.93) / 0.03, 0, 1)
        char = np.clip((edge - 0.86) / 0.07, 0, 1)
        a = a * (1 - char[..., None] * 0.92)
        glow = np.clip(1 - np.abs(edge - 0.885) / 0.012, 0, 1)
        a[..., 0] += glow * 90
        a[..., 1] += glow * 34
        desk = np.asarray(wood_bg(W, H, seed), np.float32)
        a = a * (1 - burn[..., None]) + desk * burn[..., None]
        return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)), (100, 92, 760, 900)
    # Küçük kâğıtlar: koyu masa üstünde
    sizes = {'ticket': (790, 640), 'thin': (800, 760), 'receipt': (740, 1010), 'torn': (780, 960)}
    pw, ph = sizes[kind]
    desk = wood_bg(W, H, seed)
    crop = paper.crop((90, 90, 90 + pw, 90 + ph))
    if kind == 'thin':
        crop = Image.fromarray(np.clip(np.asarray(crop, np.float32) * np.array([1.05, 0.96, 0.8]) + 18, 0, 255).astype(np.uint8))
    mask = Image.new('L', (pw, ph), 255)
    if kind in ('torn', 'ticket', 'receipt'):
        n = fbm((ph, pw), 8, seed, 3)
        m = np.full((ph, pw), 255, np.uint8)
        if kind == 'torn':
            cut = (ph * 0.86 + (n[int(ph * 0.5)] - 0.5) * 120).astype(int)
            for x in range(pw):
                m[cut[x]:, x] = 0
        if kind == 'ticket':
            for y in range(0, ph, 26):
                ImageDraw.Draw(Image.fromarray(m))
            yy, xx = np.mgrid[0:ph, 0:pw]
            m[((xx - pw) ** 2 + (((yy % 34) - 17) ** 2)) < 100] = 0
            cut = (pw * 0.97 + (n[:, int(pw * 0.5)] - 0.5) * 34).astype(int)
            for y in range(ph):
                m[y, cut[y]:] = 0
        if kind == 'receipt':
            cut = (ph * 0.97 + (n[int(ph * 0.5)] - 0.5) * 40).astype(int)
            for x in range(pw):
                m[cut[x]:, x] = 0
        mask = Image.fromarray(m)
    ang = {'ticket': -3, 'thin': 2, 'receipt': 1.5, 'torn': -2}[kind]
    layer = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    ox, oy = (W - pw) // 2, (H - ph) // 2
    layer.paste(crop, (ox, oy), mask)
    shadow = Image.new('L', (W, H), 0)
    shadow.paste(mask, (ox + 14, oy + 18))
    shadow = shadow.filter(ImageFilter.GaussianBlur(18))
    canvas = Image.composite(Image.new('RGB', (W, H), (0, 0, 0)), desk, shadow.point(lambda v: int(v * 0.75)))
    canvas.paste(layer, (0, 0), layer)
    box = (ox + 44, oy + 40, ox + pw - 48, oy + ph - 30)
    canvas._doc_angle = ang
    return canvas, box


def ink_layer(size, draw_fn, blur=0.45):
    m = Image.new('L', size, 0)
    draw_fn(ImageDraw.Draw(m), m)
    if blur:
        m = m.filter(ImageFilter.GaussianBlur(blur))
    return m


def apply_ink(img, mask, color, strength=0.92, seed=1):
    """Mürekkep kâğıda işler: üstüne boya gibi değil, kâğıdı koyulaştırarak."""
    a = np.asarray(img, np.float32)
    m = np.asarray(mask, np.float32) / 255
    speck = fbm(m.shape, 90, seed, 2)
    m = m * (0.8 + 0.28 * speck) * strength
    c = np.array(color, np.float32)
    out = a * (1 - m[..., None]) + (c * 0.72 + (a * c / 255) * 0.28) * m[..., None]
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8))


def wrap(draw, text, fnt, width):
    words, lines, cur = text.split(), [], ''
    for w in words:
        t = (cur + ' ' + w).strip()
        if draw.textlength(t, font=fnt) > width and cur:
            lines.append(cur)
            cur = w
        else:
            cur = t
    if cur:
        lines.append(cur)
    return lines


def typewriter(draw, xy, text, fnt, seed):
    rng = random.Random(seed)
    x, y = xy
    for c in text:
        v = rng.randint(225, 255)
        draw.text((x + rng.uniform(-0.3, 0.3), y + rng.uniform(-0.5, 0.5)), c, font=fnt, fill=v)
        x += draw.textlength(c, font=fnt)


def hand_line(size, text, x, y, fnt, ang, seed):
    """El yazısı satırı: hafif eğik, kelime aralıkları düzensiz."""
    m = Image.new('L', size, 0)
    d = ImageDraw.Draw(m)
    rng = random.Random(seed)
    cx = x
    for w in text.split(' '):
        d.text((cx, y + rng.uniform(-1.6, 1.6)), w, font=fnt, fill=rng.randint(215, 255))
        cx += d.textlength(w + ' ', font=fnt) + rng.uniform(-1, 3)
    return m.rotate(ang, center=(x, y + 20), resample=Image.BICUBIC)


def render(doc_id, kind, blocks, fix=lambda s: s):
    seed = doc_id
    rng = random.Random(seed)
    img, (x0, y0, x1, y1) = base_paper(kind, seed)
    angle = getattr(img, '_doc_angle', 0)
    W, H = img.size
    width = x1 - x0
    y = y0
    is_page = kind == 'page'
    hand_font, hand_bold = ('segoepr.ttf', 'segoeprb.ttf') if seed % 3 else ('Inkfree.ttf', 'Inkfree.ttf')

    if kind == 'ledger':
        def lines(d, m):
            for ly in range(y0 + 150, y1, 56):
                d.line([(x0 - 24, ly), (x1 + 24, ly)], fill=70, width=1)
            d.line([(x0 - 8, y0 + 130), (x0 - 8, y1)], fill=110, width=2)
        img = apply_ink(img, ink_layer(img.size, lines, 0.6), (120, 70, 60), 0.65, seed)
    if is_page:
        # Sayfanın basılı metni: içinde hiçbir ipucu olmayan sıradan bir tarih anlatısı
        body = ('Dağ kazalarında maden işletmeleri, vergi ve nakliye düzeni bakımından uzun süre kayda geçmemiştir. '
                'Kışın kapanan yollar yüzünden köyler erzakını güz bitmeden depolar, telgraf hattı ise ancak yaz aylarında onarılabilirdi. ') * 5

        def printed(d, m):
            fnt = font('times.ttf', 26)
            py = y0 + 470
            for ln in wrap(d, body, fnt, width - 40):
                if py > y1 - 30:
                    break
                d.text((x0 + 10, py), ln, font=fnt, fill=205)
                py += 36
        img = apply_ink(img, ink_layer(img.size, printed, 0.4), (35, 26, 20), 0.82, seed)

    stamp_text = None
    for b in blocks:
        tag = b[0]
        if tag == R:
            yy = y + 4
            img = apply_ink(img, ink_layer(img.size, lambda d, m: d.line([(x0 - 8, yy), (x1 + 8, yy + rng.randint(-2, 2))], fill=255, width=2), 0.6), (110, 40, 28), 0.8, seed)
            y += 22
        elif tag == GAP:
            y += b[1]
        elif tag == T:
            size = 50
            fnt = font('timesbd.ttf', size)
            t = fix(b[1])
            while img and ImageDraw.Draw(img).textlength(t, font=fnt) > width and size > 24:
                size -= 2
                fnt = font('timesbd.ttf', size)
            tw = ImageDraw.Draw(img).textlength(t, font=fnt)
            img = apply_ink(img, ink_layer(img.size, lambda d, m: d.text((x0 + (width - tw) / 2, y), t, font=fnt, fill=255)), (42, 26, 16), 0.95, seed)
            y += size + 14
        elif tag == S:
            size = 32
            fnt = font('times.ttf', size)
            t = fix(b[1])
            while ImageDraw.Draw(img).textlength(t, font=fnt) > width and size > 18:
                size -= 1
                fnt = font('times.ttf', size)
            tw = ImageDraw.Draw(img).textlength(t, font=fnt)
            img = apply_ink(img, ink_layer(img.size, lambda d, m: d.text((x0 + (width - tw) / 2, y), t, font=fnt, fill=255)), (110, 40, 28), 0.9, seed)
            y += size + 10
        elif tag in (TY, TB):
            fnt = font('courbd.ttf' if tag == TB else 'cour.ttf', 31)
            d0 = ImageDraw.Draw(img)
            for ln in wrap(d0, fix(b[1]), fnt, width):
                yy = y
                img = apply_ink(img, ink_layer(img.size, lambda d, m: typewriter(d, (x0, yy), ln, fnt, seed + yy)), (40, 28, 20), 0.95, seed)
                y += 46
        elif tag == BODY:
            fnt = font('times.ttf', 36)
            d0 = ImageDraw.Draw(img)
            for ln in wrap(d0, fix(b[1]), fnt, width):
                yy = y
                img = apply_ink(img, ink_layer(img.size, lambda d, m: d.text((x0, yy), ln, font=fnt, fill=245)), (40, 28, 20), 0.95, seed)
                y += 50
        elif tag == L:
            fnt = font('timesbd.ttf', 30)
            t, yy = fix(b[1]), y
            img = apply_ink(img, ink_layer(img.size, lambda d, m: d.text((x0, yy), t, font=fnt, fill=250)), (120, 34, 24), 0.92, seed)
            y += 48
        elif tag in (HW, HB, RED):
            fnt = font(hand_bold if tag == HB else hand_font, 37)
            d0 = ImageDraw.Draw(img)
            color = (150, 26, 22) if tag == RED else (30, 26, 40)
            for ln in wrap(d0, fix(b[1]), fnt, width):
                ang = rng.uniform(-0.9, 0.7)
                img = apply_ink(img, hand_line(img.size, ln, x0 + rng.randint(0, 10), y, fnt, ang, seed + y), color, 0.96, seed)
                y += 58
        elif tag == ROW:
            fnt = font('segoepr.ttf', 31)
            left, right = fix(b[1]), fix(b[2])
            hot = len(b) > 3
            col = (150, 26, 22) if hot else (30, 26, 40)
            yy = y
            tw = ImageDraw.Draw(img).textlength(right, font=fnt)

            def draw_row(d, m):
                d.text((x0, yy), left, font=fnt, fill=250)
                d.text((x1 - tw, yy), right, font=fnt, fill=250)
            img = apply_ink(img, ink_layer(img.size, draw_row), col, 0.96, seed)
            y += 56
        elif tag == STRIP:
            # Yapıştırılmış telgraf şeridi
            fnt = font('courbd.ttf', 25)
            t, yy = fix(b[1]), y
            tw = ImageDraw.Draw(img).textlength(t, font=fnt)
            sw = min(int(tw) + 40, width + 40)
            strip = Image.new('RGB', (sw, 44), (226, 208, 150))
            strip = Image.fromarray(np.clip(np.asarray(strip, np.float32) * (0.9 + 0.2 * fbm((44, sw), 12, seed + yy, 3))[..., None], 0, 255).astype(np.uint8))
            ImageDraw.Draw(strip).text((20, 9), t, font=fnt, fill=(24, 20, 16))
            strip = strip.rotate(rng.uniform(-0.8, 0.8), expand=True, fillcolor=(0, 0, 0))
            mask = strip.convert('L').point(lambda v: 255 if v > 8 else 0)
            sh = Image.new('L', img.size, 0)
            sh.paste(mask, (x0 - 12 + 4, yy + 5))
            img = Image.composite(Image.new('RGB', img.size, (20, 14, 8)), img, sh.filter(ImageFilter.GaussianBlur(4)).point(lambda v: int(v * 0.5)))
            img.paste(strip, (x0 - 12, yy), mask)
            y += 60
        elif tag == SK:
            # Elle çizilmiş maden krokisi (sadece galeriler)
            h = b[1]
            yy = y

            def sketch(d, m):
                pts = [(x0 + 30, yy + h - 30), (x0 + 150, yy + h - 70), (x0 + 270, yy + 70), (x0 + 430, yy + 40), (x0 + 600, yy + 90)]
                d.line(pts, fill=250, width=4, joint='curve')
                d.line([(x0 + 270, yy + 70), (x0 + 330, yy + h - 40), (x0 + 520, yy + h - 26)], fill=240, width=3, joint='curve')
                d.rectangle([x0 + 590, yy + 74, x0 + 626, yy + 110], outline=250, width=3)
                d.line([(x0 + 590, yy + 74), (x0 + 626, yy + 110)], fill=250, width=3)
                d.line([(x0 + 626, yy + 74), (x0 + 590, yy + 110)], fill=250, width=3)
                d.ellipse([x0 + 16, yy + h - 44, x0 + 44, yy + h - 16], outline=250, width=3)
            img = apply_ink(img, ink_layer(img.size, sketch, 0.8), (70, 40, 26), 0.9, seed)
            y += h + 8
        elif tag == ST:
            stamp_text = fix(b[1])

    if stamp_text:
        fnt = font('timesbd.ttf', 40)
        d0 = ImageDraw.Draw(img)
        tw = int(d0.textlength(stamp_text, font=fnt))
        st = Image.new('L', (tw + 60, 90), 0)
        ds = ImageDraw.Draw(st)
        ds.rectangle([3, 3, tw + 56, 86], outline=255, width=5)
        ds.text((30, 18), stamp_text, font=fnt, fill=255)
        st = st.rotate(rng.uniform(-12, -6), expand=True, resample=Image.BICUBIC)
        full = Image.new('L', img.size, 0)
        sx = min(max(x0, x1 - st.width), W - st.width - 20)
        full.paste(st, (sx, min(y + 18, H - st.height - 40)))
        holes = (fbm((H, W), 120, seed + 5, 2) > 0.42).astype(np.float32)
        full = Image.fromarray((np.asarray(full, np.float32) * holes).astype(np.uint8))
        img = apply_ink(img, full, (170, 30, 26), 0.8, seed)

    if kind == 'receipt':
        # Pas rengi leke
        def stain(d, m):
            for _ in range(7):
                cx, cy = rng.randint(x0 + 340, x1 - 20), rng.randint(y0 + 50, y0 + 230)
                r = rng.randint(4, 15)
                d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=rng.randint(170, 240))
        img = apply_ink(img, ink_layer(img.size, stain, 1.4), (92, 18, 14), 0.85, seed)
    if angle:
        desk = Image.new('RGB', img.size, (10, 8, 6))
        img = img.rotate(angle, resample=Image.BICUBIC, fillcolor=(10, 8, 6))
    # Eski kâğıt hissi: kenarlar koyulaşır, hafif ışık düşüşü
    a = np.asarray(img, np.float32)
    yy, xx = np.mgrid[0:H, 0:W]
    v = 1 - 0.22 * (((xx - W / 2) / (W / 2)) ** 2 + ((yy - H / 2) / (H / 2)) ** 2)
    return Image.fromarray(np.clip(a * v[..., None], 0, 255).astype(np.uint8))


def plain_text(blocks):
    lines = []
    for b in blocks:
        if b[0] in (R, GAP, SK):
            continue
        if b[0] == ROW:
            lines.append(f'{b[1]}: {b[2]}')
        elif b[0] == ST:
            lines.append(f'[{b[1]}]')
        else:
            lines.append(b[1])
    # Satıra bölünmüş el yazısını 3D okuyucu için olduğu gibi bırak
    return '\n'.join(lines)


def main():
    for doc_id, (kind, blocks) in DOCS.items():
        all_text = ' '.join(str(x) for b in blocks for x in b[1:] if isinstance(x, str))
        hit = FORBIDDEN.search(all_text + ' ' + web_text(all_text))
        if hit:
            sys.exit(f'{doc_id}: yasak ifade "{hit.group(0)}"')

    for old in os.listdir(OUT):
        if re.fullmatch(r'doc_\d+\.(png|jpg)', old):
            os.remove(os.path.join(OUT, old))
    only = {int(x) for x in sys.argv[1:]} if len(sys.argv) > 1 else None
    for doc_id, (kind, blocks) in DOCS.items():
        if only and doc_id not in only:
            continue
        img = render(doc_id, kind, blocks, web_text)
        path = os.path.join(OUT, f'doc_{doc_id}.jpg')
        img.save(path, quality=88, optimize=True, progressive=True)
        print(os.path.basename(path), img.size, os.path.getsize(path) // 1024, 'KB')

    # 3D metinleri
    raw = open(DOCS_JSON, encoding='utf-8').read()
    data = json.loads(raw.lstrip('\ufeff'))
    known = {d['id']: d for d in data['docs']}
    for doc_id, (kind, blocks) in DOCS.items():
        text = plain_text(blocks)
        if doc_id in known:
            known[doc_id]['text'] = text
        else:
            data['docs'].append({'id': doc_id, 'text': text})
    json.dump(data, open(DOCS_JSON, 'w', encoding='utf-8', newline='\n'), ensure_ascii=False, indent=1)
    open(DOCS_JSON, 'a', encoding='utf-8').close()
    print('documents.json guncellendi:', sum(1 for d in data['docs'] if d['id'] >= 2000), 'Sisoren belgesi')


if __name__ == '__main__':
    main()
