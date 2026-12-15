"""Yıkıkköy'ün yazılı, çizili, taş/tahta ve mühürlü 40 delil görselini (800x800 .jpg) üretir.

Her delil hikâyesine uygun özgün kâğıt/malzeme türüne (resmî parşömen, çizgili defter, telgraf kâğıdı,
unlu/kaba kese kâğıdı, buruşuk reçete, suya batmış sayfa, mezar taşı, kara tahta, sıva/taş duvar, açık kitap)
ve hikâyedeki fiziksel hasara (köşesi kopuk defter, bıçakla kazınmış yarık, yanmış kül kenarı, kırık mühür,
karalanmış satır) göre birebir şekillendirilir. Metinler %100 Türkçe ve 1887 dönemiyle uyumludur.

Çalıştırma: python scratch/generate_yikikkoy_docs.py [id1 id2 ...]
"""
import math
import os
import random
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "wwwroot", "images", "towns", "yikikkoy", "deliller")
PBR = os.path.join(ROOT, "Dedektif_3D", "Assets", "Resources", "PBR")
FONTS = "C:/Windows/Fonts"
SIZE = 800

_FONT_CACHE = {}


def font(name, size):
    key = (name, size)
    if key not in _FONT_CACHE:
        for cand in (name, "georgiab.ttf", "georgia.ttf", "times.ttf"):
            p = os.path.join(FONTS, cand)
            if os.path.exists(p):
                _FONT_CACHE[key] = ImageFont.truetype(p, size)
                break
        else:
            _FONT_CACHE[key] = ImageFont.load_default()
    return _FONT_CACHE[key]


def fbm(shape, scale, seed, octaves=4):
    h, w = shape
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), np.float32)
    amp, tot = 0.55, 0.0
    for i in range(octaves):
        s = max(2, scale // (1 << i))
        gh, gw = max(3, h // s), max(3, w // s)
        g = rng.random((gh, gw), np.float32)
        up = np.asarray(
            Image.fromarray((g * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC),
            np.float32,
        ) / 255.0
        acc += up * amp
        tot += amp
        amp *= 0.55
    return acc / max(tot, 1e-6)


def load_tex(filename, size=SIZE, bright=0.42, tint=(1.0, 0.96, 0.92), crop_seed=0):
    p = os.path.join(PBR, filename)
    im = Image.open(p).convert("RGB")
    if crop_seed:
        rng = random.Random(crop_seed)
        if rng.random() < 0.5:
            im = im.transpose(Image.FLIP_LEFT_RIGHT)
        if rng.random() < 0.5:
            im = im.transpose(Image.FLIP_TOP_BOTTOM)
    im = im.resize((size, size), Image.LANCZOS)
    arr = np.asarray(im, np.float32) * bright * np.array(tint, np.float32)
    yy, xx = np.mgrid[0:size, 0:size]
    v = 1.0 - 0.60 * (((xx - size / 2) / (size * 0.62)) ** 2 + ((yy - size / 2) / (size * 0.62)) ** 2)
    arr = np.clip(arr * np.clip(v, 0.22, 1.05)[..., None], 0, 255).astype(np.uint8)
    return Image.fromarray(arr)


def surface_bg(surface, seed):
    if surface == "ash":
        base = load_tex("mud_d.png", SIZE, bright=0.22, tint=(0.62, 0.60, 0.60), crop_seed=seed)
        n = fbm((SIZE, SIZE), 40, seed + 3, 4)
        a = np.asarray(base, np.float32) * (0.75 + 0.45 * n[..., None])
        return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
    if surface == "plank":
        return load_tex("floor_d.png", SIZE, bright=0.35, tint=(0.95, 0.88, 0.80), crop_seed=seed)
    if surface == "stone":
        return load_tex("rubble_d.png", SIZE, bright=0.36, tint=(0.88, 0.90, 0.92), crop_seed=seed)
    return load_tex("wood_d.png", SIZE, bright=0.32, tint=(1.04, 0.90, 0.80), crop_seed=seed)


def make_paper(pw, ph, seed, kind="parchment"):
    """Her belge için prosedürel, özgün doku ve renkte kâğıt üretir (asla tek görseli tekrarlamaz)."""
    rng = np.random.default_rng(seed)
    n_big = fbm((ph, pw), 140, seed + 1, 4)
    n_med = fbm((ph, pw), 45, seed + 2, 3)
    n_fib = fbm((ph, pw), 8, seed + 3, 2)
    yy, xx = np.mgrid[0:ph, 0:pw].astype(np.float32)

    palettes = {
        "parchment": np.array([196, 173, 134], np.float32),   # resmî 1887 parşömeni
        "cream":     np.array([218, 204, 174], np.float32),   # mektup / iyi kâğıt
        "scrap":     np.array([186, 166, 132], np.float32),   # kaba kese/pusula kâğıdı
        "flour":     np.array([224, 214, 192], np.float32),   # un tozlu fırıncı kâğıdı
        "telegraph": np.array([188, 198, 172], np.float32),   # eski telgraf formu (soluk adaçayı)
        "ledger":    np.array([204, 189, 154], np.float32),   # defter sayfası
        "wet":       np.array([162, 160, 142], np.float32),   # gölden çıkmış ıslak defter
        "burnt":     np.array([182, 156, 118], np.float32),   # yarı yanık kâğıt
        "receipt":   np.array([206, 192, 160], np.float32),   # makbuz kâğıdı
    }
    base = palettes.get(kind, palettes["parchment"]).copy()
    # Tohumla hafif ton farkı (hiçbir iki belge aynı renkte olmasın)
    base *= np.array([rng.uniform(0.95, 1.04), rng.uniform(0.95, 1.04), rng.uniform(0.93, 1.05)], np.float32)

    # Kâğıt damarı ve leke varyasyonu
    tone = 0.84 + 0.24 * n_big + 0.10 * n_med + 0.05 * n_fib
    arr = base[None, None, :] * tone[..., None]

    # Yatay parşömen/laid paper ince lif çizgileri
    if kind in ("parchment", "cream", "receipt"):
        laid = 1.0 + 0.025 * np.sin(yy * 0.9)
        arr *= laid[..., None]

    # Kenar eskimesi / sararması
    edge_d = np.minimum(np.minimum(xx, pw - 1 - xx), np.minimum(yy, ph - 1 - yy)) / min(pw, ph)
    edge_age = np.clip(1.0 - edge_d * 9.0, 0.0, 1.0)
    arr *= (1.0 - edge_age[..., None] * 0.22)

    # Rastgele rutubet / çay / leke izleri
    stains = np.clip((fbm((ph, pw), 70, seed + 17, 4) - 0.64) * 3.2, 0.0, 0.35)
    arr = arr * (1.0 - stains[..., None]) + np.array([105, 72, 42], np.float32) * stains[..., None]

    # Kat izi (mektup ve buruşuk reçete)
    if kind in ("cream", "scrap", "telegraph"):
        for fy in (ph * 0.34, ph * 0.67):
            crease = np.exp(-((yy - fy) / 3.5) ** 2) * 0.14
            sign = np.where(yy < fy, 1.0, -1.0)
            arr *= (1.0 + sign * crease)[..., None]

    if kind == "wet":
        # Kabarmış su dalgası halkaları ve koyu kenar çizgileri
        w = fbm((ph, pw), 38, seed + 31, 4)
        ring = np.exp(-((w - 0.50) / 0.055) ** 2) * 0.42
        arr *= (0.86 - ring[..., None]) * np.array([0.84, 0.90, 0.92], np.float32)

    if kind == "flour":
        # Un tozu serpintisi
        flour = np.clip((fbm((ph, pw), 18, seed + 41, 3) - 0.58) * 2.5, 0.0, 0.55)
        arr = arr * (1.0 - flour[..., None]) + np.array([242, 238, 228], np.float32) * flour[..., None]

    paper = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))

    # Defter çizgileri veya resmi çerçeve
    if kind in ("ledger", "wet"):
        def draw_lines(d):
            for ly in range(108, ph - 30, 34):
                d.line([(24, ly), (pw - 24, ly)], fill=95, width=1)
            d.line([(56, 94), (56, ph - 26)], fill=150, width=2)
        paper = apply_ink(paper, ink_layer((pw, ph), draw_lines, 0.4), (118, 56, 48), 0.58, seed)
    elif kind == "parchment":
        def border(d):
            d.rectangle([18, 18, pw - 19, ph - 19], outline=180, width=2)
            d.rectangle([24, 24, pw - 25, ph - 25], outline=130, width=1)
        paper = apply_ink(paper, ink_layer((pw, ph), border, 0.4), (105, 76, 46), 0.55, seed)

    return paper


def torn_mask(pw, ph, seed, rough=9, cut_corner=False, cut_bottom=False, slit=None):
    """Gerçek yırtık kenar, kopmuş köşe (4103) veya bıçakla kazınmış delik (4123) üretir."""
    m = np.full((ph, pw), 255, np.uint8)
    n1 = fbm((ph, pw), 26, seed + 5, 3)
    n2 = fbm((ph, pw), 8, seed + 9, 2)
    noise = (n1 * 0.65 + n2 * 0.35) - 0.5

    for x in range(pw):
        t = int(np.clip(4 + noise[0, x] * rough * 2, 0, ph // 5))
        b = int(np.clip(ph - 4 + noise[-1, x] * rough * 2, ph * 4 // 5, ph))
        m[:t, x] = 0
        m[b:, x] = 0
    for y in range(ph):
        l = int(np.clip(4 + noise[y, 0] * rough * 2, 0, pw // 5))
        r = int(np.clip(pw - 4 + noise[y, -1] * rough * 2, pw * 4 // 5, pw))
        m[y, :l] = 0
        m[y, r:] = 0

    yy, xx = np.mgrid[0:ph, 0:pw].astype(np.float32)
    if cut_corner:
        # Sağ alt köşe çaprazlama tamamen kopmuş! (4103 Yırtık Han Defteri)
        diag = (xx / pw) * 0.92 + (yy / ph) * 0.85 + (n1 - 0.5) * 0.22
        m[diag > 1.24] = 0

    if cut_bottom:
        # Alt kısım yırtılıp koparılmış (kısa kopuk pusula / mektup)
        cut_line = ph * 0.80 + (n1[ph // 2, :] - 0.5) * 65
        for x in range(pw):
            m[int(cut_line[x]):, x] = 0

    if slit:
        # Bıçakla kazınmış gerçek yarık/delik (4123 Saati Kazınmış Rapor)
        sx0, sy0, sx1, sy1 = slit
        cx, cy = (sx0 + sx1) / 2.0, (sy0 + sy1) / 2.0
        rx, ry = (sx1 - sx0) / 2.0, (sy1 - sy0) / 2.0
        dist = ((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2 + (n2 - 0.5) * 0.45
        m[dist < 0.88] = 0

    return Image.fromarray(m)


def ink_layer(size, fn, blur=0.4):
    m = Image.new("L", size, 0)
    fn(ImageDraw.Draw(m))
    return m.filter(ImageFilter.GaussianBlur(blur)) if blur > 0 else m


def apply_ink(img, mask, color, strength=0.92, seed=1):
    a = np.asarray(img, np.float32)
    m = np.asarray(mask, np.float32) / 255.0
    speck = fbm(m.shape, 48, seed, 2)
    m = np.clip(m * (0.82 + 0.24 * speck) * strength, 0.0, 1.0)
    c = np.array(color, np.float32)
    out = a * (1.0 - m[..., None]) + (c * 0.72 + (a * c / 255.0) * 0.28) * m[..., None]
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8))


def wrap(draw, text, fnt, width):
    words, lines, cur = text.split(), [], ""
    for w in words:
        t = (cur + " " + w).strip()
        if draw.textlength(t, font=fnt) > width and cur:
            lines.append(cur)
            cur = w
        else:
            cur = t
    if cur:
        lines.append(cur)
    return lines


def draw_stamp(paper, text, xy, angle=-9, color=(148, 22, 18), seed=1):
    fnt = font("georgiab.ttf", 20)
    tw = int(ImageDraw.Draw(paper).textlength(text, font=fnt))
    sw, sh = tw + 28, 46
    st = Image.new("L", (sw, sh), 0)
    d = ImageDraw.Draw(st)
    d.rectangle([2, 2, sw - 3, sh - 3], outline=255, width=3)
    d.text((sw // 2, sh // 2), text, font=fnt, fill=255, anchor="mm")
    st = st.rotate(angle, expand=True, resample=Image.BICUBIC)
    full = Image.new("L", paper.size, 0)
    px = max(14, min(paper.width - st.width - 14, xy[0]))
    py = max(14, min(paper.height - st.height - 14, xy[1]))
    full.paste(st, (px, py))
    holes = (fbm((paper.height, paper.width), 30, seed + 19, 2) > 0.30).astype(np.float32)
    full = Image.fromarray((np.asarray(full, np.float32) * holes).astype(np.uint8))
    return apply_ink(paper, full, color, 0.88, seed)


def draw_wax_seal(canvas, cx, cy, r=28, broken=False):
    # Gerçekçi 3 boyutlu balmumu mühür (parlaklık ve gölge ile)
    n = fbm((r * 2 + 12, r * 2 + 12), 14, cx + cy, 3)
    seal = Image.new("RGBA", (r * 2 + 12, r * 2 + 12), (0, 0, 0, 0))
    yy, xx = np.mgrid[0:seal.height, 0:seal.width].astype(np.float32)
    dx, dy = xx - (r + 6), yy - (r + 6)
    ang = np.arctan2(dy, dx)
    rad = np.hypot(dx, dy)
    edge = r * (0.94 + 0.08 * np.sin(ang * 7.0) + 0.06 * (n - 0.5))
    inside = rad < edge
    # Çatlak (broken)
    if broken:
        crack = np.abs(dy - dx * 0.25 - 2 * np.sin(dx * 0.3)) < 3.2
        inside = inside & (~crack)
    # 3D bombeli ışıklandırma (sol üstten ışık)
    rim = np.exp(-((rad - r * 0.72) / (r * 0.14)) ** 2) * 0.45
    light = 0.75 + 0.38 * (-dx - dy) / (r * 2.0) + rim
    arr = np.zeros((seal.height, seal.width, 4), np.uint8)
    arr[inside, 0] = np.clip(146 * light[inside], 40, 210).astype(np.uint8)
    arr[inside, 1] = np.clip(22 * light[inside], 6, 65).astype(np.uint8)
    arr[inside, 2] = np.clip(18 * light[inside], 6, 55).astype(np.uint8)
    arr[inside, 3] = 250
    seal = Image.fromarray(arr, "RGBA")
    sh = Image.new("L", (SIZE, SIZE), 0)
    sh.paste(seal.split()[3], (cx - r - 3, cy - r))
    sh = sh.filter(ImageFilter.GaussianBlur(5))
    out = Image.composite(Image.new("RGB", (SIZE, SIZE), (6, 2, 2)), canvas, sh.point(lambda v: int(v * 0.7)))
    out.paste(seal, (cx - r - 6, cy - r - 6), seal)
    return out


def place_sheet(bg, sheet, mask, angle=0.0, offset=(0, 0)):
    rgba = sheet.convert("RGBA")
    rgba.putalpha(mask)
    if abs(angle) > 0.1:
        rgba = rgba.rotate(angle, expand=True, resample=Image.BICUBIC)
    ox = (SIZE - rgba.width) // 2 + offset[0]
    oy = (SIZE - rgba.height) // 2 + offset[1]
    sh = Image.new("L", (SIZE, SIZE), 0)
    sh.paste(rgba.split()[3], (ox + 12, oy + 16))
    sh = sh.filter(ImageFilter.GaussianBlur(14))
    out = Image.composite(Image.new("RGB", (SIZE, SIZE), (5, 2, 2)), bg, sh.point(lambda v: int(v * 0.80)))
    out.paste(rgba, (ox, oy), rgba)
    return out


def render_paper_doc(doc_id, spec):
    pw, ph = spec.get("size", (590, 660))
    kind = spec.get("kind", "parchment")
    paper = make_paper(pw, ph, doc_id, kind=kind)

    x0, x1 = 42, pw - 42
    w = x1 - x0
    y = 42
    d0 = ImageDraw.Draw(paper)
    slit_rect = None

    for item in spec["blocks"]:
        t = item[0]
        if t == "H":
            f = font("georgiab.ttf", item[2] if len(item) > 2 else 26)
            for ln in wrap(d0, item[1], f, w):
                yy = y
                tw = d0.textlength(ln, font=f)
                paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0 + (w - tw) / 2, yy), ln, font=f, fill=255)), (38, 22, 14), 0.96, doc_id)
                y += f.size + 8
        elif t == "S":
            f = font("georgiai.ttf", 19)
            yy = y
            tw = d0.textlength(item[1], font=f)
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0 + (w - tw) / 2, yy), item[1], font=f, fill=255)), (108, 34, 24), 0.90, doc_id)
            y += 28
        elif t == "R":
            yy = y + 4
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.line([(x0, yy), (x1, yy)], fill=255, width=2)), (95, 36, 26), 0.8, doc_id)
            y += 18
        elif t == "G":
            y += item[1]
        elif t == "T":
            f = font("georgia.ttf", item[2] if len(item) > 2 else 21)
            for ln in wrap(d0, item[1], f, w):
                yy = y
                paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0, yy), ln, font=f, fill=245)), (34, 22, 16), 0.95, doc_id)
                y += f.size + 9
        elif t == "B":
            f = font("georgiab.ttf", item[2] if len(item) > 2 else 21)
            for ln in wrap(d0, item[1], f, w):
                yy = y
                paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0, yy), ln, font=f, fill=250)), (30, 18, 12), 0.96, doc_id)
                y += f.size + 9
        elif t in ("HW", "RED"):
            f = font("segoepr.ttf", item[2] if len(item) > 2 else 22)
            col = (142, 22, 18) if t == "RED" else (26, 24, 42)
            for ln in wrap(d0, item[1], f, w):
                yy = y
                paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0 + 6, yy), ln, font=f, fill=245)), col, 0.95, doc_id)
                y += f.size + 11
        elif t == "FORGED":
            # Sahte titrek imza görünümü (yazılı spoiler yerine)
            f = font("segoescb.ttf", 26)
            yy = y
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0 + 18, yy), item[1], font=f, fill=250)), (48, 28, 24), 0.92, doc_id)
            y += 38
        elif t == "ROW":
            f = font("segoepr.ttf", 20)
            left_s, right_s = item[1], item[2]
            hot = len(item) > 3 and item[3]
            col = (142, 24, 20) if hot else (28, 24, 36)
            yy = y
            tw = d0.textlength(right_s, font=f)
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: (d.text((x0 + 16, yy), left_s, font=f, fill=245), d.text((x1 - tw, yy), right_s, font=f, fill=245))), col, 0.95, doc_id)
            y += 34
        elif t == "SCRIBBLE":
            # Üstü yoğun kalem darbesiyle çizilip karalanmış satır (4055)
            f = font("segoeprb.ttf", 21)
            yy = y
            tw = d0.textlength(item[1], font=f)
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0 + 16, yy), item[1], font=f, fill=240)), (36, 28, 24), 0.92, doc_id)
            def cross(d):
                for pass_i in range(5):
                    pts = [(x0 + 10 + k * 24, yy + 14 + math.sin(k * 1.9 + pass_i) * 7) for k in range(int(tw / 22) + 2)]
                    d.line(pts, fill=245, width=3)
            paper = apply_ink(paper, ink_layer((pw, ph), cross, 0.5), (18, 16, 20), 0.88, doc_id + 1)
            y += 38
        elif t == "SCRATCH":
            # Gerçek delik/yarık alanı koordinatını işaretle (4123)
            f = font("georgiab.ttf", 21)
            yy = y
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.text((x0, yy), "DEVRİYE SAATİ:", font=f, fill=245)), (30, 18, 12), 0.95, doc_id)
            slit_rect = (x0 + 195, yy - 2, x0 + 390, yy + 32)
            # Delik etrafına lifli kazıma izi
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: d.rounded_rectangle([slit_rect[0] - 8, slit_rect[1] - 6, slit_rect[2] + 8, slit_rect[3] + 6], 8, fill=220), 2.5), (138, 114, 84), 0.75, doc_id)
            y += 42
        elif t == "STRIP":
            # Eski telgraf kâğıdı üstüne yapıştırılmış telgraf şeridi (4144, 4146)
            f = font("courbd.ttf", 19)
            yy = y
            tw = int(d0.textlength(item[1], font=f)) + 32
            sh_strip = make_paper(min(tw, w + 10), 36, doc_id + yy, kind="cream")
            sh_strip = apply_ink(sh_strip, ink_layer(sh_strip.size, lambda d: d.text((14, 8), item[1], font=f, fill=255)), (24, 20, 18), 0.96, doc_id)
            paper.paste(sh_strip, (x0, yy))
            y += 46
        elif t == "MAP":
            yy = y
            def sk(d):
                d.line([(x0 + 18, yy + 235), (x0 + 175, yy + 178), (x1 - 16, yy + 188)], fill=225, width=3)
                d.rectangle([x0 + 36, yy + 28, x0 + 114, yy + 88], outline=245, width=3)
                d.polygon([(x0 + 28, yy + 28), (x0 + 75, yy + 4), (x0 + 122, yy + 28)], outline=245, width=3)
                for gx, gy in [(200, 44), (262, 54), (324, 42), (390, 60), (214, 116), (282, 122), (348, 114)]:
                    d.rectangle([x0 + gx, yy + gy, x0 + gx + 20, yy + gy + 34], outline=235, width=2)
                    d.line([(x0 + gx + 10, yy + gy + 6), (x0 + gx + 10, yy + gy + 24)], fill=235, width=2)
                cx, cy = x0 + 412, yy + 132
                d.ellipse([cx - 24, cy - 17, cx + 24, cy + 17], outline=255, width=3)
                d.line([(cx - 14, cy - 10), (cx + 14, cy + 10)], fill=255, width=3)
                d.line([(cx + 14, cy - 10), (cx - 14, cy + 10)], fill=255, width=3)
            paper = apply_ink(paper, ink_layer((pw, ph), sk, 0.7), (42, 30, 22), 0.92, doc_id)
            f_lbl = font("segoepr.ttf", 16)
            paper = apply_ink(paper, ink_layer((pw, ph), lambda d: (
                d.text((x0 + 36, yy + 94), "Kulübe", font=f_lbl, fill=245),
                d.text((x0 + 354, yy + 158), "YENİ ÇUKUR!", font=f_lbl, fill=255),
                d.text((x0 + 184, yy + 196), "Alt Göl Yamacı (Tarla?)", font=f_lbl, fill=245),
            )), (140, 26, 22), 0.95, doc_id)
            y += 260
        elif t == "TEARS":
            def tears(d):
                for tx, ty, tr in [(150, 310, 24), (410, 390, 32), (270, 460, 19)]:
                    d.ellipse([tx - tr, ty - tr, tx + tr, ty + tr], outline=190, width=3)
            paper = apply_ink(paper, ink_layer((pw, ph), tears, 2.4), (96, 78, 60), 0.44, doc_id)

    if spec.get("stamp"):
        sy = spec.get("stamp_y", ph - 110)
        paper = draw_stamp(paper, spec["stamp"], (pw - 260, sy), angle=spec.get("stamp_ang", -9), seed=doc_id)
    if spec.get("blood"):
        def bl(d):
            for bx, by, br in spec["blood"]:
                d.ellipse([bx - br, by - br, bx + br, by + br], fill=235)
        paper = apply_ink(paper, ink_layer((pw, ph), bl, 2.5), (102, 12, 10), 0.85, doc_id)
    if spec.get("soot"):
        n = fbm((ph, pw), 30, doc_id + 9, 3)
        a = np.asarray(paper, np.float32) * (1.0 - np.clip((n - 0.44) * 1.15, 0, 0.56))[..., None]
        paper = Image.fromarray(a.astype(np.uint8))

    mask = torn_mask(
        pw, ph, doc_id,
        rough=spec.get("rough", 9),
        cut_corner=spec.get("cut_corner", False),
        cut_bottom=spec.get("cut_bottom", False),
        slit=slit_rect,
    )
    if kind == "burnt":
        a = np.asarray(paper, np.float32)
        n = fbm((ph, pw), 15, doc_id + 5, 4)
        yy, xx = np.mgrid[0:ph, 0:pw]
        edge = (xx / pw) * 0.46 + (yy / ph) * 0.64 + (n - 0.5) * 0.36
        char = np.clip((edge - 0.72) / 0.11, 0, 1)
        burn = np.clip((edge - 0.84) / 0.03, 0, 1)
        a = a * (1.0 - char[..., None] * 0.93)
        glow = np.clip(1.0 - np.abs(edge - 0.80) / 0.014, 0, 1)
        a[..., 0] = np.clip(a[..., 0] + glow * 85, 0, 255)
        a[..., 1] = np.clip(a[..., 1] + glow * 26, 0, 255)
        paper = Image.fromarray(a.astype(np.uint8))
        mask = Image.fromarray(np.minimum(np.asarray(mask), ((1.0 - burn) * 255).astype(np.uint8)))

    bg = surface_bg(spec.get("surface", "wood"), doc_id)
    out = place_sheet(bg, paper, mask, angle=spec.get("angle", -2.2), offset=spec.get("offset", (0, 0)))
    if spec.get("wax"):
        out = draw_wax_seal(out, spec["wax"][0], spec["wax"][1], r=26, broken=spec.get("wax_broken", False))
    return out


# ---------------- ÖZEL SAHNELİ DELİLLER ----------------
def render_stone_4016():
    # Açık gri kireçtaşı levha (oymalar net görünsün)
    bg = surface_bg("wood", 4016)
    sw, sh = 550, 640
    n1 = fbm((sh, sw), 90, 4016, 4)
    n2 = fbm((sh, sw), 14, 4017, 3)
    arr = np.zeros((sh, sw, 3), np.float32)
    base = np.array([154, 154, 148], np.float32)
    arr[:] = base * (0.78 + 0.32 * n1 + 0.10 * n2)[..., None]
    stone = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))
    mask = torn_mask(sw, sh, 4016, rough=14)

    names = ["YUSUF  (7)", "FATMA  (10)", "ZEYNEP  (13)", "AHMET  (6)", "ELİF  (8)"]
    f_title = font("georgiab.ttf", 24)
    f_name = font("georgiab.ttf", 28)
    f_sub = font("georgiai.ttf", 19)

    def draw_carving(d, dy=0):
        d.rectangle([28, 28 + dy, sw - 28, sh - 28 + dy], outline=220, width=3)
        d.text((sw // 2, 74 + dy), "TAŞKIN KAYIPLARI — 1884", font=f_title, fill=245, anchor="mm")
        d.line([(70, 104 + dy), (sw - 70, 104 + dy)], fill=230, width=2)
        yy = 160 + dy
        for nm in names:
            d.text((sw // 2, yy), nm, font=f_name, fill=250, anchor="mm")
            yy += 72
        d.text((sw // 2, yy), "HAS...", font=f_name, fill=200, anchor="mm")
        d.text((sw // 2, sh - 60 + dy), "Kızıl Ay Gecesi — Bekçi Kadir", font=f_sub, fill=210, anchor="mm")

    stone = apply_ink(stone, ink_layer((sw, sh), lambda d: draw_carving(d, 2), 0.7), (220, 220, 215), 0.55, 4016)
    stone = apply_ink(stone, ink_layer((sw, sh), lambda d: draw_carving(d, 0), 0.6), (26, 26, 28), 0.92, 4016)
    return place_sheet(bg, stone, mask, angle=-1.5)


def render_coin_note_4054():
    # Kumaş kese dokusu + gümüş sikkeler + not kâğıdı
    bg = surface_bg("plank", 4054)
    # Kaba bez kese dokusu
    bw, bh = 250, 270
    burlap = np.zeros((bh, bw, 3), np.float32)
    yy, xx = np.mgrid[0:bh, 0:bw].astype(np.float32)
    weave = 0.88 + 0.12 * (np.sin(xx * 1.4) * np.sin(yy * 1.4))
    shade = 0.75 + 0.35 * np.exp(-(((xx - bw * 0.45) / 85) ** 2 + ((yy - bh * 0.58) / 90) ** 2))
    folds = 1.0 - 0.25 * np.exp(-((xx - bw * 0.50 + np.sin(yy * 0.08) * 14) / 9) ** 2)
    burlap[:] = np.array([128, 108, 78], np.float32) * (weave * shade * folds)[..., None]
    pouch_im = Image.fromarray(np.clip(burlap, 0, 255).astype(np.uint8))
    pmask = Image.new("L", (bw, bh), 0)
    ImageDraw.Draw(pmask).polygon([(75, 22), (175, 22), (160, 72), (225, 190), (178, 255), (68, 252), (24, 182), (90, 72)], fill=255)
    # Kese bağı ipi
    pouch_im = apply_ink(pouch_im, ink_layer((bw, bh), lambda d: d.line([(76, 72), (174, 72)], fill=240, width=10), 0.8), (64, 42, 24), 0.92, 4054)
    out = place_sheet(bg, pouch_im, pmask, angle=-10, offset=(-195, -155))

    # Not kâğıdı
    pw, ph = 460, 320
    note = make_paper(pw, ph, 4054, kind="scrap")
    f1 = font("segoeprb.ttf", 29)
    f2 = font("segoepr.ttf", 21)
    note = apply_ink(note, ink_layer((pw, ph), lambda d: (
        d.text((pw // 2, 105), "Yarım saat karanlık.", font=f1, fill=255, anchor="mm"),
        d.text((pw // 2, 175), "00:40 — 01:10", font=f2, fill=240, anchor="mm"),
        d.text((pw // 2, 232), "Fener yanmayacak.", font=f2, fill=240, anchor="mm"),
    )), (28, 22, 34), 0.95, 4054)
    out = place_sheet(out, note, torn_mask(pw, ph, 4054, rough=10, cut_bottom=True), angle=-3.5, offset=(65, 110))

    # 3D gümüş kuruş sikkeler
    for cx, cy, lbl in [(310, 280, "10 KR"), (378, 238, "10 KR")]:
        c_im = Image.new("RGBA", (80, 80), (0, 0, 0, 0))
        cy2, cx2 = np.mgrid[0:80, 0:80].astype(np.float32)
        dx, dy = cx2 - 40, cy2 - 40
        r = np.hypot(dx, dy)
        inside = r <= 34
        light = 0.82 + 0.28 * (-dx - dy) / 50.0
        c_arr = np.zeros((80, 80, 4), np.uint8)
        c_arr[inside, 0] = np.clip(182 * light[inside], 80, 235).astype(np.uint8)
        c_arr[inside, 1] = np.clip(174 * light[inside], 75, 225).astype(np.uint8)
        c_arr[inside, 2] = np.clip(154 * light[inside], 65, 200).astype(np.uint8)
        c_arr[inside, 3] = 255
        c_im = Image.fromarray(c_arr, "RGBA")
        dc = ImageDraw.Draw(c_im)
        dc.ellipse([8, 8, 72, 72], outline=(98, 92, 78, 220), width=2)
        dc.text((40, 40), lbl, font=font("georgiab.ttf", 14), fill=(48, 42, 34, 240), anchor="mm")
        out.paste(c_im, (cx - 40, cy - 40), c_im)
    return out


def sketchy_line(d, pts, width=5, seed=1, jitter=2.8):
    rng = random.Random(seed)
    for pass_i in range(3):
        jpts = [(x + rng.uniform(-jitter, jitter), y + rng.uniform(-jitter, jitter)) for x, y in pts]
        d.line(jpts, fill=rng.randint(185, 255), width=max(2, width - pass_i))


def sketchy_circle(d, cx, cy, r, width=5, seed=1, steps=28):
    pts = [(cx + math.cos(i / steps * math.pi * 2) * r, cy + math.sin(i / steps * math.pi * 2) * r) for i in range(steps + 1)]
    sketchy_line(d, pts, width=width, seed=seed, jitter=3.2)


def render_charcoal_wall(doc_id):
    fname = "stone_d.png" if doc_id == 4096 else "plasterold_d.png"
    wall = load_tex(fname, SIZE, bright=0.64, tint=(0.94, 0.92, 0.90), crop_seed=doc_id)
    yy, xx = np.mgrid[0:SIZE, 0:SIZE]
    moon_wash = np.exp(-(((xx - 650) / 360) ** 2 + ((yy - 140) / 300) ** 2)) * 0.25
    a = np.asarray(wall, np.float32)
    a[..., 0] = np.clip(a[..., 0] + moon_wash * 90, 0, 255)
    wall = Image.fromarray(a.astype(np.uint8))

    if doc_id == 4096:
        def draw_moon(d):
            for rr in range(18, 60, 10):
                sketchy_circle(d, 585, 160, rr, width=10, seed=4096 + rr)
        wall = apply_ink(wall, ink_layer((SIZE, SIZE), draw_moon, 2.2), (148, 22, 16), 0.78, doc_id)

        def draw_4096(d):
            cx, cy = 225, 430
            sketchy_circle(d, cx, cy, 112, width=7, seed=4096)
            for k in range(8):
                ang = k * math.pi / 4
                sketchy_line(d, [(cx, cy), (cx + math.cos(ang) * 120, cy + math.sin(ang) * 120)], width=5, seed=4096 + k)
            sketchy_line(d, [(80, 610), (310, 585), (560, 625), (740, 605)], width=5, seed=4097)
            for idx, (px, phh) in enumerate([(440, 125), (535, 145)]):
                sketchy_circle(d, px, 502 - phh, 21, width=5, seed=4100 + idx)
                sketchy_line(d, [(px, 524 - phh), (px, 545)], width=6, seed=4102 + idx)
                sketchy_line(d, [(px - 32, 545 - phh // 2), (px + 32, 535 - phh // 2)], width=5, seed=4104 + idx)
                sketchy_line(d, [(px - 22, 600), (px, 545), (px + 22, 600)], width=5, seed=4106 + idx)
        wall = apply_ink(wall, ink_layer((SIZE, SIZE), draw_4096, 1.5), (16, 14, 14), 0.94, doc_id)
    else:
        def draw_4106(d):
            sketchy_line(d, [(165, 290), (595, 290), (595, 560), (165, 560), (165, 290)], width=7, seed=4106)
            sketchy_line(d, [(140, 290), (380, 155), (620, 290)], width=7, seed=4107)
            sketchy_line(d, [(330, 560), (330, 460), (380, 425), (430, 460), (430, 560)], width=6, seed=4108)
            for wx in (215, 490):
                sketchy_line(d, [(wx, 355), (wx + 65, 355), (wx + 65, 420), (wx, 420), (wx, 355)], width=5, seed=4109 + wx)
            d.text((400, 645), "MAHMUT AMCA", font=font("segoeprb.ttf", 44), fill=255, anchor="mm")
        wall = apply_ink(wall, ink_layer((SIZE, SIZE), draw_4106, 1.5), (18, 16, 16), 0.94, doc_id)
    return wall


def render_chalkboard_4135():
    bg = surface_bg("stone", 4135)
    bw, bh = 620, 650
    board = Image.new("RGB", (bw, bh), (20, 24, 24))
    n = fbm((bh, bw), 24, 4135, 4)
    arr = np.asarray(board, np.float32) + (n[..., None] - 0.5) * 20
    board = Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8))
    # Ahşap çerçeve PBR wood dokusundan
    frame = load_tex("wood_d.png", 660, bright=0.65, crop_seed=4135).crop((20, 5, 20 + bw, 5 + bh))
    inner_mask = Image.new("L", (bw, bh), 0)
    ImageDraw.Draw(inner_mask).rectangle([20, 20, bw - 21, bh - 21], fill=255)
    board = Image.composite(board, frame, inner_mask)

    f_h = font("georgiab.ttf", 25)
    f_c = font("segoepr.ttf", 24)
    board = apply_ink(board, ink_layer((bw, bh), lambda d: (
        d.text((bw // 2, 62), "KAHVEHANE BORÇ TAHTASI", font=f_h, fill=245, anchor="mm"),
        d.line([(48, 88), (bw - 48, 88)], fill=215, width=2),
    ), 0.6), (235, 232, 222), 0.92, 4135)

    # Silinmiş Nazif Bey satırı
    smear = ink_layer((bw, bh), lambda d: (
        d.text((70, 118), "Tahsildar Nazif Bey — 4.800 Kuruş", font=f_c, fill=95),
        d.ellipse([58, 112, bw - 60, 160], fill=145),
    ), 6.0)
    board = apply_ink(board, smear, (210, 210, 202), 0.36, 4135)

    rows = [
        ("Tabak Cafer", "420 Kuruş"),
        ("Fenerci Bahri", "195 Kuruş"),
        ("Onbaşı Ferhat", "680 Kuruş"),
        ("Ambarcı Hüsnü", "140 Kuruş"),
        ("Hancı Mahmut", "260 Kuruş"),
        ("Demirci Halim", "310 Kuruş"),
    ]
    d0 = ImageDraw.Draw(board)
    yy = 195
    for name, val in rows:
        y_row = yy
        tw = d0.textlength(val, font=f_c)
        board = apply_ink(board, ink_layer((bw, bh), lambda d: (
            d.text((64, y_row), name, font=f_c, fill=240),
            d.text((bw - 64 - tw, y_row), val, font=f_c, fill=240),
        ), 0.5), (232, 228, 218), 0.90, 4135 + yy)
        yy += 62
    return place_sheet(bg, board, Image.new("L", (bw, bh), 255), angle=-1.2)


def render_envelope_4206():
    bg = surface_bg("plank", 4206)
    ew, eh = 620, 410
    env = make_paper(ew, eh, 4206, kind="scrap")
    d = ImageDraw.Draw(env)
    d.polygon([(0, 0), (ew // 2, int(eh * 0.56)), (ew, 0)], outline=(120, 92, 62), width=3)
    d.line([(0, eh), (int(ew * 0.36), int(eh * 0.44))], fill=(120, 92, 62), width=2)
    d.line([(ew, eh), (int(ew * 0.64), int(eh * 0.44))], fill=(120, 92, 62), width=2)
    f = font("segoeprb.ttf", 46)
    env = apply_ink(env, ink_layer((ew, eh), lambda d2: d2.text((ew // 2, int(eh * 0.72)), "HOCA'YA", font=f, fill=255, anchor="mm")), (28, 22, 34), 0.96, 4206)
    out = place_sheet(bg, env, torn_mask(ew, eh, 4206, rough=5), angle=-3.0)
    return draw_wax_seal(out, SIZE // 2, int(SIZE * 0.44), r=32, broken=False)


def render_receipts_4214():
    out = surface_bg("wood", 4214)
    dates = [("1884 Güz", "1.400 Kuruş", -7.5, (-55, -52)),
             ("1885 Bahar", "1.650 Kuruş", 2.0, (12, -4)),
             ("1886 Yaz", "2.100 Kuruş", 6.5, (55, 56))]
    for idx, (dt, amt, ang, off) in enumerate(dates):
        pw, ph = 490, 310
        p = make_paper(pw, ph, 4214 + idx * 17, kind="receipt")
        fh, ft = font("georgiab.ttf", 21), font("georgia.ttf", 19)
        p = apply_ink(p, ink_layer((pw, ph), lambda d: (
            d.text((pw // 2, 44), "YIKIKKÖY MUHTARLIK MAKBUZU", font=fh, fill=255, anchor="mm"),
            d.line([(36, 68), (pw - 36, 68)], fill=230, width=2),
            d.text((40, 88), f"Dönem: {dt}   |   Tutar: {amt}", font=ft, fill=245),
            d.text((40, 128), "İşlem: Göl Bendi Tamir Edilmiştir", font=ft, fill=255),
            d.text((40, 168), "Onay: Muhtar İsmet Bey", font=ft, fill=245),
        )), (32, 20, 14), 0.96, 4214 + idx)
        p = draw_stamp(p, "BENT TAMİR EDİLMİŞTİR", (115, 205), angle=-6, seed=4214 + idx)
        out = place_sheet(out, p, torn_mask(pw, ph, 4214 + idx, rough=7), angle=ang, offset=off)
    return out


def render_pressed_rose_4166():
    # Koyu deri kapaklı açık eski botanik kitabı + organik kurutulmuş gül + çocuk el yazısı "Nine"
    bg = surface_bg("wood", 4166)
    cw, ch = 680, 620
    cover = Image.new("RGB", (cw, ch), (38, 22, 16))
    bw, bh = 630, 570
    page = make_paper(bw, bh, 4166, kind="cream")

    # Kitap sol sayfası basılı botanik metin + orta cilt gölgesi
    yy, xx = np.mgrid[0:bh, 0:bw].astype(np.float32)
    gutter = np.exp(-((xx - bw / 2) / 18.0) ** 2) * 0.45
    pa = np.asarray(page, np.float32) * (1.0 - gutter[..., None])
    page = Image.fromarray(pa.astype(np.uint8))

    f_book = font("georgia.ttf", 17)
    book_lines = [
        "YAYLA VE GÖL BİTKİLERİ",
        "Bahar sonu göl kıyısında yetişen",
        "yaban gülleri kökleriyle birlikte",
        "gölgede kurutulup saklanır.",
        "Hekimler ve aktarlar bu kuru",
        "yaprakları şifa demlemekte ve",
        "merhem yapımında kullanırdı.",
    ]
    page = apply_ink(page, ink_layer((bw, bh), lambda d: (
        [d.text((42, 72 + i * 32), ln, font=f_book, fill=200) for i, ln in enumerate(book_lines)],
        d.text((445, 455), "Nine", font=font("segoeprb.ttf", 40), fill=255),
    )), (42, 28, 22), 0.92, 4166)

    # Kapağın üstüne açık sayfayı oturt
    cover.paste(page, ((cw - bw) // 2, (ch - bh) // 2))
    out = place_sheet(bg, cover, Image.new("L", (cw, ch), 255), angle=-2.0)

    # Kurutulmuş gül: yaprak ve sap + organik çok katmanlı buruşuk gül taç yaprakları (multiply/blend)
    gx, gy = 505, 290
    rose = Image.new("RGBA", (240, 300), (0, 0, 0, 0))
    dr = ImageDraw.Draw(rose)
    # Kuru eğri sap ve yapraklar
    dr.line([(125, 110), (118, 175), (96, 255)], fill=(58, 66, 36, 240), width=6)
    dr.polygon([(112, 185), (62, 162), (76, 198), (108, 202)], fill=(64, 72, 40, 230))
    dr.polygon([(115, 210), (158, 196), (148, 225), (110, 222)], fill=(56, 64, 34, 230))
    # Düzensiz kurutulmuş gül yaprakları
    rng = random.Random(4166)
    for layer, (rad, col) in enumerate([
        (52, (74, 18, 22, 235)),
        (42, (94, 24, 26, 235)),
        (32, (112, 30, 32, 235)),
        (20, (80, 18, 20, 245)),
    ]):
        pts = []
        for k in range(18):
            a = k / 18.0 * math.pi * 2
            rr = rad * rng.uniform(0.80, 1.15)
            pts.append((126 + math.cos(a) * rr, 95 + math.sin(a) * rr))
        dr.polygon(pts, fill=col)
    # Taç yaprak dokusuna kâğıt buruşukluğu ver
    n = fbm((300, 240), 18, 4166, 3)
    ra = np.asarray(rose, np.float32)
    ra[..., :3] *= (0.72 + 0.45 * n[..., None])
    rose = Image.fromarray(np.clip(ra, 0, 255).astype(np.uint8), "RGBA")
    out.paste(rose, (gx - 126, gy - 95), rose)
    return out


# ---------------- 39 BELGE / ÇİZİM TANIMLARI ----------------
SPECS = {
    4012: {"size": (590, 660), "kind": "ledger", "surface": "wood", "angle": -2.0, "blocks": [
        ("H", "MEZARLIK KROKİSİ", 24), ("S", "Bekçi Kadir — 1887"), ("R",), ("MAP",),
        ("HW", "Alt yamacın taşlarına dokunulmasın.", 20),
    ]},
    4014: {"size": (610, 680), "kind": "parchment", "surface": "wood", "angle": 1.8, "stamp": "NAZİF BEY MÜHRÜ", "wax": (575, 595), "blocks": [
        ("H", "KAZA TAPU SENEDİ", 26), ("S", "Yıkıkköy Alt Yamacı — 1887"), ("R",),
        ("B", "Parsel: Mezarlık Alt Yamacı (No. 42)"),
        ("B", "Cinsi: TARLA (Ekilebilir Arazi)"),
        ("B", "Yeni Malik: Tahsildar Nazif Bey"), ("G", 12),
        ("T", "İşbu yamaç arazisi vergi borcuna karşılık Nazif Bey mülkiyetine devredilmiştir."),
        ("G", 18), ("RED", "Mezarlığın altı tarla olamaz!"),
    ]},
    4024: {"size": (620, 680), "kind": "ledger", "surface": "plank", "angle": -1.5, "stamp": "EL KONULACAK", "blocks": [
        ("H", "YETİM SANDIĞI DEFTERİ", 24), ("S", "Yıkıkköy Camii — 1884–1887"), ("R",),
        ("ROW", "1. Yusuf'un payı", "240 Kuruş"),
        ("ROW", "2. Fatma ve Leyla", "310 Kuruş"),
        ("ROW", "3. Zeynep çeyiz", "180 Kuruş"),
        ("ROW", "Toplam (14 Yetim)", "4.200 Kuruş"), ("G", 14),
        ("RED", "Son Sayfa: Sandık mevcuduna"),
        ("RED", "el konulacaktır. — Nazif"),
    ]},
    4032: {"size": (520, 350), "kind": "scrap", "surface": "wood", "angle": -4.0, "cut_bottom": True, "blocks": [
        ("G", 12),
        ("HW", "Gece işin bitince köyden git,", 25),
        ("HW", "sabah kimseye görünme.", 25), ("G", 18),
        ("RED", "Parasını sandığın yanına bıraktım.", 21),
    ]},
    4034: {"size": (590, 640), "kind": "burnt", "surface": "ash", "angle": 2.5, "stamp": "GEÇERSİZ", "stamp_y": 380, "blocks": [
        ("H", "BORÇ SENEDİ", 26), ("S", "1885 — Ağa Konağı"), ("R",),
        ("B", "Borçlu: Rıza Ağa"), ("B", "Alacaklı: Tahsildar Nazif Bey"),
        ("B", "Meblağ: 18.000 Kuruş"), ("G", 10),
        ("T", "Ödenmediği takdirde konak ve koruluk devredilir."), ("G", 14),
        ("FORGED", "İmza: Rıza Ağa"),
    ]},
    4036: {"size": (600, 670), "kind": "cream", "surface": "wood", "angle": -1.8, "blocks": [
        ("H", "RIZA AĞA'NIN MEKTUBU", 24), ("S", "Suret — 1884 Güz"), ("R",),
        ("HW", "Kaza Kaymakamlığına,"), ("G", 6),
        ("HW", "Köylüden bent tamiri için akçe toplandı,"),
        ("HW", "lakin tek taş konmadı. Tahsildar"),
        ("HW", "paranın hesabını vermiyor."),
        ("HW", "Bu kış bent yarılırsa köy sulara gider."), ("G", 14),
        ("RED", "[Cevapsız kalmış — Rıza Ağa]"),
    ]},
    4044: {"size": (580, 620), "kind": "cream", "surface": "plank", "angle": 2.0, "blocks": [
        ("H", "MEKTUP", 24), ("S", "Mektep — 1887"), ("R",),
        ("HW", "Nazif Bey,"), ("G", 8),
        ("HW", "Kalan beş çocuğun gidecek başka"),
        ("HW", "yeri yok. Ne olur mektebi kapatmayın,"),
        ("HW", "ne isterseniz veririm."), ("G", 12),
        ("HW", "— Öğretmen Nuriye"), ("TEARS",),
    ]},
    4046: {"size": (620, 680), "kind": "ledger", "surface": "plank", "angle": -1.4, "blocks": [
        ("H", "MEKTEP YOKLAMA DEFTERİ", 23), ("S", "1884 Taşkını Öncesi"), ("R",),
        ("ROW", "Fatma (sıra 1)", "YOK"),
        ("ROW", "Yusuf (sıra 2)", "YOK"),
        ("ROW", "Zeynep (sıra 3)", "YOK"),
        ("ROW", "Ahmet & Hasan", "YOK"),
        ("ROW", "Elif (sıra 6)", "YOK"), ("G", 12),
        ("RED", "Dokuz isim hâlâ silinmedi..."),
    ]},
    4055: {"size": (610, 670), "kind": "ledger", "surface": "stone", "angle": 1.6, "blocks": [
        ("H", "FENER SEYİR DEFTERİ", 24), ("S", "Göl Feneri — Kızıl Ay Gecesi"), ("R",),
        ("B", "Nöbetçi: Fenerci Bahri"), ("G", 8),
        ("ROW", "22:00  Fener yakıldı", "Tamam"),
        ("SCRIBBLE", "00:40 - 01:10  FENER SÖNDÜ"),
        ("ROW", "01:15  Tekrar yakıldı", "Sisli"), ("G", 14),
        ("RED", "Üstü çizilip karalanmış."),
    ]},
    4063: {"size": (610, 670), "kind": "wet", "surface": "plank", "angle": -2.4, "blocks": [
        ("H", "İSKELE AMBAR DEFTERİ", 24), ("S", "Gölden Çıkarılmış Islak Sayfa"), ("R",),
        ("ROW", "Gelen Buğday", "120 Çuval"),
        ("ROW", "Kayıtlı Stok", "90 Çuval"),
        ("ROW", "AÇIK / EKSİK:", "30 ÇUVAL", True), ("G", 16),
        ("RED", "Sayfalar göl suyundan kabarmış."),
    ]},
    4065: {"size": (600, 670), "kind": "receipt", "surface": "plank", "angle": 1.5, "stamp": "TESLİM EDİLDİ", "blocks": [
        ("H", "KARŞI KIYI SATIŞ MAKBUZU", 23), ("S", "Ambarcı Hüsnü — Gizli Liste"), ("R",),
        ("B", "Satılan: 30 Çuval Buğday"), ("B", "Tutar: 1.800 Kuruş"), ("G", 8),
        ("HW", "Para karşı kıyıdaki 42 taşkınzede"),
        ("HW", "aileye tek tek dağıtılmıştır."),
        ("RED", "Nazif Bey bunu öğrendi!"),
    ]},
    4073: {"size": (600, 660), "kind": "parchment", "surface": "wood", "angle": -1.8, "stamp": "VADESİ DOLMUŞTUR", "blocks": [
        ("H", "REHİN SENEDİ", 28), ("S", "Yıkıkköy Kayıkhanesi — 1887"), ("R",),
        ("B", "Rehin Veren: Kayıkçı Gülizar"),
        ("B", "Alacaklı: Tahsildar Nazif Bey"), ("G", 10),
        ("T", "Kayıkhanedeki iki sandal ve tüm kürekler borca karşılık rehin edilmiştir. Vadesinde ödenmezse kayıklar teslim alınacaktır."),
    ]},
    4084: {"size": (600, 650), "kind": "parchment", "surface": "plank", "angle": 1.4, "stamp": "NAZİF BEY MÜHRÜ", "blocks": [
        ("H", "GÖL VERGİSİ İHTARI", 25), ("S", "Resmî Tebligat — 1887"), ("R",),
        ("B", "Muhatap: Balıkçı Şaban"), ("G", 10),
        ("T", "Göl avlanma vergisi üç gün içinde ödenmediği takdirde kıyıdaki bütün balık ağlarına el konacak ve yakılacaktır."), ("G", 16),
        ("RED", "İmza: Tahsildar Nazif Bey"),
    ]},
    4093: {"size": (610, 680), "kind": "parchment", "surface": "stone", "angle": -1.5, "wax": (560, 595), "blocks": [
        ("H", "SU HAKKI DEVİR BELGESİ", 24), ("S", "Dere ve Değirmen Suyu — 1887"), ("R",),
        ("B", "Mevki: Yıkıkköy Dere Ağzı"),
        ("B", "Eski Hak: Değirmenci Fadime"),
        ("B", "Yeni Hak: Şehir Fabrikası"), ("G", 10),
        ("T", "Değirmene gelen dere suyunun tamamı ücret karşılığı devredilmiştir. Çarkın suyu kesilecektir."),
    ]},
    4103: {"size": (600, 660), "kind": "ledger", "surface": "stone", "angle": 2.2, "rough": 16, "cut_corner": True, "blocks": [
        ("H", "HAN MİSAFİR DEFTERİ", 24), ("S", "Kızıl Ay Gecesi"), ("R",),
        ("ROW", "Oda 1: Seyyar tüccar", "Gelmedi"),
        ("ROW", "Oda 2: Nazif Bey", "Gece çıktı", True),
        ("ROW", "Oda 3: Boş", "—"), ("G", 16),
        ("HW", "Gece yarısı avlu kapısı açıldı..."),
    ]},
    4115: {"size": (600, 650), "kind": "parchment", "surface": "stone", "angle": -2.0, "stamp": "SATILMIŞTIR", "blocks": [
        ("H", "HAMAM SATIŞ İHTARI", 25), ("S", "Yıkıkköy — 1887"), ("R",),
        ("B", "Muhatap: Hamamcı Hayriye"), ("G", 10),
        ("T", "Borç sebebiyle hamam binası satılmıştır. Bu haftadan itibaren kadınlar günü kaldırılmıştır, bina boşaltılacaktır."), ("G", 16),
        ("RED", "İmza: Tahsildar Nazif Bey"),
    ]},
    4123: {"size": (610, 670), "kind": "parchment", "surface": "wood", "angle": 1.2, "blocks": [
        ("H", "JANDARMA DEVRİYE RAPORU", 23), ("S", "Yıkıkköy Karakolu — 1887"), ("R",),
        ("B", "Görevli: Onbaşı Ferhat"), ("G", 8),
        ("SCRATCH",), ("G", 8),
        ("T", "Güzergâh: Meydan — Cami — İskele Yolu."),
        ("T", "Karakol önü sakin görülmüş olup vukuat kaydedilmemiştir."), ("G", 14),
        ("B", "Kayıt Memuru: Onbaşı Ferhat"),
    ]},
    4124: {"size": (580, 610), "kind": "burnt", "surface": "ash", "angle": -3.0, "soot": True, "blocks": [
        ("H", "KUMAR BORCU SENEDİ", 24), ("S", "Sobadan Çıkarılan Yanık Parça"), ("R",),
        ("B", "Borçlu: Onbaşı Ferhat"),
        ("B", "Alacaklı: Nazif Bey"),
        ("RED", "KUMAR BORCU: 1.200 KURUŞ", 24), ("G", 10),
        ("T", "Ödenmezse vilayete bildirilecektir."),
    ]},
    4136: {"size": (510, 560), "kind": "cream", "surface": "wood", "angle": 3.5, "blood": [(415, 460, 12)], "blocks": [
        ("H", "HEKİM REÇETESİ", 24), ("S", "Kasaba Tabibi — 1887"), ("R",),
        ("B", "Hasta: Hatice (Sabri'nin eşi)"), ("G", 10),
        ("HW", "1. Dinlendirici şurup", 22),
        ("HW", "2. Her gece iki kaşık.", 24), ("G", 12),
        ("RED", "Aşırı doz tehlikelidir!"),
    ]},
    4143: {"size": (600, 660), "kind": "cream", "surface": "wood", "angle": -2.5, "wax": (118, 145), "wax_broken": True, "blocks": [
        ("H", "VİLAYET POSTA MÜDÜRLÜĞÜNE", 22), ("S", "Mühür Açılmış Mektup"), ("R",),
        ("T", "Yıkıkköy posta ve telgraf memuru Nadide Hanım görevini kötüye kullanmakta, gelen telgrafları gizlemektedir."),
        ("T", "Derhal görevden alınmasını arz ederim."), ("G", 18),
        ("RED", "İmza: Tahsildar Nazif Bey"),
    ]},
    4144: {"size": (600, 620), "kind": "telegraph", "surface": "wood", "angle": 1.6, "blocks": [
        ("H", "TELGRAFNAME", 26), ("S", "Sıra No: [BOŞ]  |  Tarih: Dün Gece"), ("R",),
        ("B", "ÇIKIŞ: ŞEHİR MERKEZİ (MÜHÜRSÜZ)"), ("G", 10),
        ("STRIP", "YIKIKKOY TAHSILDARINA ACIL EMIR DUR"),
        ("STRIP", "GECE YARISI ISKELEDE BEKLEYIN DUR"), ("G", 14),
        ("RED", "Telgraf kayıt numarası yok!"),
    ]},
    4146: {"size": (600, 620), "kind": "telegraph", "surface": "wood", "angle": -1.8, "stamp": "CEVAPSIZ KALDI", "stamp_y": 460, "blocks": [
        ("H", "TELGRAF SURETİ — 1884", 25), ("S", "Üç Yıl Önceki Taşkın Gecesi"), ("R",),
        ("B", "ALICI: VİLAYET MERKEZİ"), ("G", 10),
        ("STRIP", "GOL BENDI CATLIYOR DUR"),
        ("STRIP", "ACIL YARDIM VE TAHLIYE GEREKIR DUR"), ("G", 14),
        ("RED", "Telgraf hattı zamanında kesilmiş..."),
    ]},
    4163: {"size": (610, 670), "kind": "ledger", "surface": "wood", "angle": 1.5, "blocks": [
        ("H", "AKTAR SATIŞ DEFTERİ", 24), ("S", "Aktar Şükrüye — 1887"), ("R",),
        ("ROW", "Ihlamur & Papatya", "12 Kuruş"),
        ("ROW", "Adaçayı kökü", "18 Kuruş"),
        ("ROW", "Kuru zakkum yaprağı", "40 Kuruş"), ("G", 14),
        ("RED", "[Farklı koyu mürekkeple eklenmiş]:"),
        ("RED", "Banotu tohumu — Gece teslim"),
    ]},
    4165: {"size": (580, 630), "kind": "scrap", "surface": "wood", "angle": -2.4, "blocks": [
        ("H", "İHBAR TASLAĞI", 24), ("S", "Nazif Bey'in El Yazısı"), ("R",),
        ("HW", "Makam-ı Aliyeye,"), ("G", 6),
        ("HW", "Köyde büyücü bir kadın var."),
        ("HW", "Halka zehirli otlar dağıtıp"),
        ("HW", "fitne çıkarıyor. Derhal sürgün"),
        ("HW", "edilmesini arz ederim."),
    ]},
    4173: {"size": (600, 650), "kind": "parchment", "surface": "ash", "angle": 2.0, "soot": True, "stamp": "HACİZ KARARI", "blocks": [
        ("H", "KÖMÜR BORCU SENEDİ", 25), ("S", "Demirci Ocağı — 1887"), ("R",),
        ("B", "Borçlu: Demirci Halim"),
        ("B", "Borç: 950 Kuruş (Kömür bedeli)"), ("G", 10),
        ("T", "Borç ödenmediğinden dükkândaki örs ve körük haczedilecektir."),
    ]},
    4174: {"size": (590, 640), "kind": "ledger", "surface": "ash", "angle": -1.5, "soot": True, "blocks": [
        ("H", "DEMİRCİ İŞ DEFTERİ", 24), ("S", "Kızıl Ay Gecesi Kayıtları"), ("R",),
        ("ROW", "At nalı tamiri", "15 Kuruş"),
        ("ROW", "Sabancı pulluğu", "30 Kuruş"),
        ("ROW", "Onbaşı Ferhat - Süngü bileme", "5 Kuruş", True), ("G", 16),
        ("RED", "Gece geç saatte işlenmiş."),
    ]},
    4183: {"size": (490, 340), "kind": "flour", "surface": "wood", "angle": -4.5, "cut_bottom": True, "blocks": [
        ("G", 20),
        ("RED", "Anne beni verme...", 34), ("G", 12),
        ("HW", "Korkuyorum anne, ne olur...", 24),
        ("HW", "— Elif", 22),
    ]},
    4184: {"size": (600, 640), "kind": "parchment", "surface": "plank", "angle": 1.8, "stamp": "NAZİF BEY MÜHRÜ", "blocks": [
        ("H", "ODUN YASAĞI İHTARI", 25), ("S", "Yıkıkköy Koruluğu — 1887"), ("R",),
        ("B", "Muhatap: Fırıncı Kevser"), ("G", 10),
        ("T", "Korulukta odun kesmek kesinlikle yasaktır. Fırın ocağını yakmaya devam edenler cezalandırılacaktır."),
    ]},
    4193: {"size": (610, 670), "kind": "ledger", "surface": "plank", "angle": -1.6, "blocks": [
        ("H", "KİLİM SATIŞ DEFTERİ", 24), ("S", "Dokumahane — 1887 Pazar Kaydı"), ("R",),
        ("ROW", "Yün kilim (3 adet)", "900 Kuruş"),
        ("ROW", "Kızıl ay motifli", "550 Kuruş"), ("G", 12),
        ("RED", "Satıcı hanesi silinmiş:"),
        ("RED", "«Tahsildar Nazif adına satıldı»"),
    ]},
    4195: {"size": (540, 410), "kind": "receipt", "surface": "wood", "angle": 3.0, "blocks": [
        ("H", "ŞAL SİPARİŞ KAYDI", 22), ("R",),
        ("B", "Müşteri: Saadet Hanım (Konak)"),
        ("B", "Ürün: Kahverengi İpek Şal"), ("G", 10),
        ("HW", "Kızıl Ay akşamı teslim edildi."),
    ]},
    4204: {"size": (600, 650), "kind": "parchment", "surface": "stone", "angle": -2.0, "stamp": "MUHTAR MÜHRÜ", "blocks": [
        ("H", "TABAKHANE KAPATMA İHTARI", 23), ("S", "Resmî Tebligat — 1887"), ("R",),
        ("B", "Muhatap: Tabak Cafer"), ("G", 10),
        ("T", "Dereyi kirlettiği gerekçesiyle tabakhane kapatılacaktır. Kireç kuyuları üç gün içinde örtülecektir."), ("G", 14),
        ("RED", "İmza: Nazif Bey / Muhtar İsmet"),
    ]},
    4212: {"size": (620, 680), "kind": "ledger", "surface": "plank", "angle": 1.6, "blocks": [
        ("H", "KÖY TAPU KÜTÜĞÜ", 25), ("S", "Döşeme Altından Çıkan Defter"), ("R",),
        ("ROW", "İskele Arka Parsel", "Nazif Bey", True),
        ("ROW", "Koruluk & Dere Ağzı", "Nazif Bey", True),
        ("ROW", "Ölülerin Hanesi (14 ev)", "Nazif Bey", True), ("G", 14),
        ("RED", "Taşkında ölenlerin tüm malları devredilmiş!"),
    ]},
}


def generate_one(doc_id):
    if doc_id == 4016:
        return render_stone_4016()
    if doc_id == 4054:
        return render_coin_note_4054()
    if doc_id in (4096, 4106):
        return render_charcoal_wall(doc_id)
    if doc_id == 4135:
        return render_chalkboard_4135()
    if doc_id == 4166:
        return render_pressed_rose_4166()
    if doc_id == 4206:
        return render_envelope_4206()
    if doc_id == 4214:
        return render_receipts_4214()
    if doc_id in SPECS:
        return render_paper_doc(doc_id, SPECS[doc_id])
    return None


ALL_IDS = sorted([4016, 4054, 4096, 4106, 4135, 4166, 4206, 4214] + list(SPECS.keys()))


def main():
    os.makedirs(OUT, exist_ok=True)
    only = {int(x) for x in sys.argv[1:]} if len(sys.argv) > 1 else None
    count = 0
    for doc_id in ALL_IDS:
        if only and doc_id not in only:
            continue
        img = generate_one(doc_id)
        if img is None:
            continue
        path = os.path.join(OUT, f"{doc_id}.jpg")
        img.save(path, quality=92, optimize=True)
        count += 1
        print(f"OK {doc_id}.jpg ({os.path.getsize(path) // 1024} KB)")
    print(f"Toplam üretilen Türkçe belge/çizim delil görseli: {count}")


if __name__ == "__main__":
    main()
