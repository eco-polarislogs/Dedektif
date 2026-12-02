"""Yıkıkköy için GEÇİCİ görseller üretir (gerçek çizimler gelene kadar).

- interiors/{bina}_interior.jpg : haritadaki binanın kırpılmış, büyütülmüş, kızıl tonlu görüntüsü
- npcler/npc_{id}.jpg           : siluet portre + isim plakası (21 şüpheli + yan karakterler)
- npcler/kayikci_hizir_helper.png : rehber siluet (şeffaf PNG)
- deliller/{id}.jpg             : eski kâğıt delil kartı (105 delil)

Gerçek çizim aynı dosya adıyla kaydedilince oyun onu kullanır. Var olan dosyaların üzerine
yazmaz; yeniden üretmek için --force verin.

Kullanım:  python scratch/make_yikikkoy_placeholders.py [--force]
"""
import json
import os
import re
import subprocess
import sys

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageEnhance

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TOWN = os.path.join(ROOT, 'wwwroot', 'images', 'towns', 'yikikkoy')
MAP = os.path.join(TOWN, 'aday_1.png')
CONFIG_JS = os.path.join(ROOT, 'wwwroot', 'js', 'towns', 'yikikkoy', 'YikikkoyConfig.js')
FORCE = '--force' in sys.argv

EMBER = (234, 88, 12)
BLOOD = (185, 28, 28)
CREAM = (253, 227, 211)


def font(size, bold=True, italic=False):
    names = (['georgiab.ttf', 'timesbd.ttf'] if bold else ['georgiai.ttf' if italic else 'georgia.ttf', 'times.ttf'])
    for n in names:
        p = os.path.join('C:/Windows/Fonts', n)
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def load_config():
    """Config'i node ile çalıştırıp JSON olarak al (tek doğruluk kaynağı JS dosyası)."""
    js = (
        "global.window={};" + open(CONFIG_JS, encoding='utf-8').read() +
        ";const c=window.YIKIKKOY_CONFIG;console.log(JSON.stringify({buildings:c.buildings.map(b=>({id:b.id,npcId:b.npcId,title:b.title,"
        "style:b.style,npc:{name:b.npc.name,role:b.npc.role,gender:b.npc.gender},hotspots:b.hotspots.map(h=>({id:h.id,name:h.name}))})),"
        "extras:c.extraNpcs.map(e=>({numericId:e.numericId,name:e.name,role:e.role,gender:e.gender,isChild:e.isChild}))}))"
    )
    out = subprocess.run(['node', '-'], input=js, capture_output=True, text=True, encoding='utf-8', check=True).stdout
    return json.loads(out)


def save(img, path, **kw):
    if os.path.exists(path) and not FORCE:
        return False
    os.makedirs(os.path.dirname(path), exist_ok=True)
    img.save(path, **kw)
    return True


def vignette(img, strength=0.75):
    w, h = img.size
    mask = Image.new('L', (w, h), 0)
    d = ImageDraw.Draw(mask)
    d.ellipse([-w * 0.15, -h * 0.2, w * 1.15, h * 1.2], fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(min(w, h) // 6))
    dark = Image.new('RGB', (w, h), (8, 3, 2))
    return Image.composite(img, Image.blend(img, dark, strength), mask)


def red_grade(img, amount=0.22):
    r, g, b = img.split()
    r = r.point(lambda v: min(255, int(v * (1 + amount))))
    g = g.point(lambda v: int(v * (1 - amount * 0.35)))
    b = b.point(lambda v: int(v * (1 - amount * 0.5)))
    return Image.merge('RGB', (r, g, b))


# --------------------------------------------------------------------- iç mekân
def make_interior(mapimg, bld, path):
    W, H = mapimg.size
    st = {k: float(v.rstrip('%')) for k, v in bld['style'].items()}
    x0, y0 = st['left'] / 100 * W, st['top'] / 100 * H
    x1, y1 = x0 + st['width'] / 100 * W, y0 + st['height'] / 100 * H
    pad = 0.35
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    bw, bh = (x1 - x0) * (1 + pad * 2), (y1 - y0) * (1 + pad * 2)
    # 16:9 kırpma
    if bw / bh < 16 / 9:
        bw = bh * 16 / 9
    else:
        bh = bw * 9 / 16
    box = [max(0, cx - bw / 2), max(0, cy - bh / 2), min(W, cx + bw / 2), min(H, cy + bh / 2)]
    crop = mapimg.crop([int(v) for v in box])

    out = crop.resize((1920, 1080), Image.LANCZOS)
    bg = out.filter(ImageFilter.GaussianBlur(18))
    bg = ImageEnhance.Brightness(bg).enhance(0.45)
    sharp = ImageEnhance.Contrast(out).enhance(1.08)
    # kenarları yumuşak geçişli keskin orta bölüm
    mask = Image.new('L', (1920, 1080), 0)
    ImageDraw.Draw(mask).rounded_rectangle([160, 70, 1760, 1010], 80, fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(70))
    img = Image.composite(sharp, bg, mask)
    img = red_grade(img, 0.18)
    img = vignette(img, 0.7)

    d = ImageDraw.Draw(img)
    f = font(30, bold=False, italic=True)
    note = f"{bld['title']} — iç mekân çizimi hazırlanıyor"
    tw = d.textlength(note, font=f)
    d.text((1920 - tw - 40, 1080 - 58), note, font=f, fill=(250, 190, 160), stroke_width=2, stroke_fill=(10, 3, 2))
    save(img, path, quality=88)


# --------------------------------------------------------------------- portre
def make_portrait(name, role, gender, child, path):
    W, H = 600, 800
    img = Image.new('RGB', (W, H), (14, 5, 4))
    d = ImageDraw.Draw(img)
    for y in range(H):  # kızıl ay ışığı gradyanı
        t = y / H
        d.line([(0, y), (W, y)], fill=(int(40 - 26 * t), int(10 - 6 * t), int(8 - 5 * t)))
    moon = Image.new('L', (W, H), 0)
    ImageDraw.Draw(moon).ellipse([W * 0.55, -H * 0.05, W * 1.15, H * 0.4], fill=150)
    moon = moon.filter(ImageFilter.GaussianBlur(60))
    img = Image.composite(Image.new('RGB', (W, H), (200, 45, 25)), img, moon)

    sil = Image.new('L', (W, H), 0)
    s = ImageDraw.Draw(sil)
    k = 0.8 if child else 1.0
    cx, top = W / 2, H * (0.30 if not child else 0.38)
    hr = 95 * k
    # omuzlar
    s.rounded_rectangle([cx - 210 * k, top + hr * 1.7, cx + 210 * k, H + 40], int(120 * k), fill=255)
    s.rectangle([cx - 45 * k, top + hr * 0.9, cx + 45 * k, top + hr * 2.0], fill=255)  # boyun
    s.ellipse([cx - hr * 0.82, top - hr, cx + hr * 0.82, top + hr * 1.05], fill=255)  # baş
    if gender == 'female':
        # başörtüsü / yemeni: başı saran yuvarlak örtü, omuzlara dökülen uçlar
        s.ellipse([cx - hr * 1.05, top - hr * 1.15, cx + hr * 1.05, top + hr * 1.2], fill=255)
        s.polygon([(cx - hr * 1.0, top + hr * 0.2), (cx + hr * 1.0, top + hr * 0.2),
                   (cx + hr * 1.45, top + hr * 2.3), (cx - hr * 1.45, top + hr * 2.3)], fill=255)
    elif not child:
        # fes
        s.polygon([(cx - hr * 0.62, top - hr * 0.72), (cx + hr * 0.62, top - hr * 0.72),
                   (cx + hr * 0.5, top - hr * 1.55), (cx - hr * 0.5, top - hr * 1.55)], fill=255)
    rim = sil.filter(ImageFilter.GaussianBlur(9))
    glow = Image.new('RGB', (W, H), EMBER)
    img = Image.composite(glow, img, rim.point(lambda v: int(v * 0.55)))
    img = Image.composite(Image.new('RGB', (W, H), (6, 2, 2)), img, sil)
    # yüz: koyu ama seçilebilir oval + ay tarafından gelen ince ışık
    face = Image.new('L', (W, H), 0)
    ImageDraw.Draw(face).ellipse([cx - hr * 0.62, top - hr * 0.62, cx + hr * 0.62, top + hr * 0.92], fill=255)
    face = face.filter(ImageFilter.GaussianBlur(6))
    img = Image.composite(Image.new('RGB', (W, H), (46, 20, 15)), img, face)
    lit = Image.new('L', (W, H), 0)
    ImageDraw.Draw(lit).ellipse([cx + hr * 0.25, top - hr * 0.5, cx + hr * 0.62, top + hr * 0.8], fill=120)
    lit = lit.filter(ImageFilter.GaussianBlur(14))
    img = Image.composite(Image.new('RGB', (W, H), (150, 55, 30)), img, lit)

    # isim plakası
    d = ImageDraw.Draw(img)
    d.rectangle([0, H - 150, W, H], fill=(10, 3, 2))
    d.line([(30, H - 150), (W - 30, H - 150)], fill=BLOOD, width=3)
    fn = font(40 if len(name) < 22 else 32)
    fr = font(26, bold=False, italic=True)
    for txt, f, y, col in [(name, fn, H - 125, (253, 186, 116)), (role, fr, H - 70, CREAM)]:
        tw = d.textlength(txt, font=f)
        d.text(((W - tw) / 2, y), txt, font=f, fill=col)
    img = vignette(img, 0.5)
    save(img, path, quality=90)


# --------------------------------------------------------------------- rehber
def make_helper(path):
    W, H = 420, 520
    img = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    sil = Image.new('L', (W, H), 0)
    s = ImageDraw.Draw(sil)
    cx = W / 2 - 20
    s.ellipse([cx - 46, 78, cx + 46, 180], fill=255)                      # baş
    s.polygon([(cx - 58, 100), (cx + 58, 100), (cx + 44, 58), (cx - 50, 62)], fill=255)  # kasket
    s.rectangle([cx - 62, 96, cx + 62, 106], fill=255)                   # siper
    s.polygon([(cx - 34, 150), (cx + 34, 150), (cx + 22, 215), (cx - 22, 215)], fill=255)  # sakal
    s.polygon([(cx - 30, 190), (cx + 30, 190), (cx + 118, 235), (cx + 104, H),
               (cx - 104, H), (cx - 118, 235)], fill=255)               # omuz + kaban
    s.polygon([(cx + 112, 30), (cx + 128, 30), (cx + 168, H - 120), (cx + 150, H - 120)], fill=255)  # kürek sapı
    s.ellipse([cx + 128, H - 190, cx + 196, H - 20], fill=255)           # kürek palası
    s.ellipse([cx + 96, 250, cx + 146, 300], fill=255)                   # kürek tutan el
    rim = sil.filter(ImageFilter.GaussianBlur(10)).point(lambda v: int(v * 0.8))
    glow = Image.new('RGBA', (W, H), EMBER + (255,))
    img = Image.composite(glow, img, rim)
    body = Image.new('RGBA', (W, H), (12, 4, 3, 255))
    img = Image.composite(body, img, sil)
    save(img, path)


# --------------------------------------------------------------------- delil
def make_clue(cid, name, building, path):
    S = 800
    img = Image.new('RGB', (S, S), (58, 40, 28))
    d = ImageDraw.Draw(img)
    for y in range(S):  # eski kâğıt
        t = y / S
        d.line([(0, y), (S, y)], fill=(int(176 - 40 * t), int(150 - 42 * t), int(112 - 36 * t)))
    noise = Image.effect_noise((S, S), 40).convert('L').filter(ImageFilter.GaussianBlur(1.2))
    img = Image.composite(Image.new('RGB', (S, S), (70, 45, 30)), img, noise.point(lambda v: int(v * 0.35)))
    d = ImageDraw.Draw(img)
    d.rectangle([28, 28, S - 28, S - 28], outline=(90, 40, 24), width=4)
    d.rectangle([40, 40, S - 40, S - 40], outline=(120, 70, 40), width=1)

    d.text((70, 70), f'DELİL No. {cid}', font=font(34), fill=(110, 30, 18))
    d.text((70, 118), building.upper(), font=font(24, bold=False, italic=True), fill=(80, 45, 30))

    # başlığı satırlara böl
    f = font(64)
    words, lines, cur = name.split(), [], ''
    for w in words:
        test = (cur + ' ' + w).strip()
        if d.textlength(test, font=f) > S - 160 and cur:
            lines.append(cur)
            cur = w
        else:
            cur = test
    lines.append(cur)
    y = S / 2 - len(lines) * 40
    for ln in lines:
        tw = d.textlength(ln, font=f)
        d.text(((S - tw) / 2, y), ln, font=f, fill=(40, 16, 10))
        y += 84

    # kızıl mühür
    st = Image.new('L', (S, S), 0)
    sd = ImageDraw.Draw(st)
    sd.ellipse([S - 250, S - 250, S - 70, S - 70], outline=255, width=10)
    sd.text((S - 222, S - 182), 'YIKIKKÖY', font=font(26), fill=255)
    sd.text((S - 196, S - 145), '1887', font=font(30), fill=255)
    st = st.rotate(-14, center=(S - 160, S - 160)).filter(ImageFilter.GaussianBlur(0.8))
    img = Image.composite(Image.new('RGB', (S, S), (150, 28, 20)), img, st.point(lambda v: int(v * 0.75)))
    note = 'Delil fotoğrafı hazırlanıyor'
    d = ImageDraw.Draw(img)
    d.text((70, S - 100), note, font=font(22, bold=False, italic=True), fill=(90, 55, 35))
    img = vignette(img, 0.35)
    save(img, path, quality=88)


def main():
    cfg = load_config()
    mapimg = Image.open(MAP).convert('RGB')
    n = {'interior': 0, 'portrait': 0, 'clue': 0}
    for b in cfg['buildings']:
        p = os.path.join(TOWN, 'interiors', f"{b['id']}_interior.jpg")
        if not os.path.exists(p) or FORCE:
            make_interior(mapimg, b, p)
            n['interior'] += 1
        p = os.path.join(TOWN, 'npcler', f"npc_{b['npcId']}.jpg")
        if not os.path.exists(p) or FORCE:
            make_portrait(b['npc']['name'], b['npc']['role'], b['npc']['gender'], False, p)
            n['portrait'] += 1
        for h in b['hotspots']:
            p = os.path.join(TOWN, 'deliller', f"{h['id']}.jpg")
            if not os.path.exists(p) or FORCE:
                make_clue(h['id'], h['name'], b['title'], p)
                n['clue'] += 1
    for e in cfg['extras']:
        p = os.path.join(TOWN, 'npcler', f"npc_{e['numericId']}.jpg")
        if not os.path.exists(p) or FORCE:
            make_portrait(e['name'], e['role'], e['gender'], e.get('isChild'), p)
            n['portrait'] += 1
    make_helper(os.path.join(TOWN, 'npcler', 'kayikci_hizir_helper.png'))
    clean = os.path.join(TOWN, 'yikikkoy_map_clean.jpg')
    print('üretildi:', n, '| temiz harita var mı:', os.path.exists(clean))


if __name__ == '__main__':
    main()
