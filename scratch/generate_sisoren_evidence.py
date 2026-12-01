"""Sisören'in eksik/sorunlu delil fotoğrafları.

2104 (tartım fişi) ve 2105 (yüzük): küçük bir ışın izleyici ile masa üstünde gerçek açılardan çizilir.
2015, 2032, 2085: mevcut fotoğraftaki suçlayıcı yazı silinir, yerine olay örgüsüne uygun tarafsız yazı işlenir.

Çalıştırma: python scratch/generate_sisoren_evidence.py [hepsi|2104|2105|yazi] [boyut]
"""
import io
import os
import random
import subprocess
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
from scipy import ndimage as ndi

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
OUT = os.path.join(ROOT, 'wwwroot', 'images', 'towns', 'sisoren', 'deliller')
PBR = os.path.join(ROOT, 'Dedektif_3D', 'Assets', 'Resources', 'PBR')
ORIGINAL_COMMIT = 'a5eb496'
F = 'C:/Windows/Fonts/'


def norm(v):
    return v / (np.linalg.norm(v, axis=-1, keepdims=True) + 1e-9)


def sstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


class Tex:
    """Tekrarlayan doku: dünya koordinatından çift doğrusal örnekleme."""

    def __init__(self, path, tint=(1, 1, 1)):
        self.a = np.asarray(Image.open(path).convert('RGB'), np.float32) / 255 * np.array(tint, np.float32)
        self.h, self.w = self.a.shape[:2]

    def sample(self, u, v):
        x, y = (u % 1) * (self.w - 1), (v % 1) * (self.h - 1)
        x0, y0 = x.astype(np.int32), y.astype(np.int32)
        x1, y1 = (x0 + 1) % self.w, (y0 + 1) % self.h
        tx, ty = (x - x0)[..., None], (y - y0)[..., None]
        return (self.a[y0, x0] * (1 - tx) + self.a[y0, x1] * tx) * (1 - ty) + (self.a[y1, x0] * (1 - tx) + self.a[y1, x1] * tx) * ty


def rot_y(a):
    c, s = np.cos(a), np.sin(a)
    return np.array([[c, 0, s], [0, 1, 0], [-s, 0, c]], np.float32)


def rot_x(a):
    c, s = np.cos(a), np.sin(a)
    return np.array([[1, 0, 0], [0, c, -s], [0, s, c]], np.float32)


def smin(a, b, k):
    h = np.clip(0.5 + 0.5 * (b - a) / k, 0, 1)
    return b * (1 - h) + a * h - k * h * (1 - h)


def text_mask(text, size=512):
    m = Image.new('L', (size, size), 0)
    d = ImageDraw.Draw(m)
    fnt = ImageFont.truetype(F + 'georgiab.ttf', int(size * 0.42))
    w = d.textlength(text, font=fnt)
    d.text(((size - w) / 2, size * 0.24), text, font=fnt, fill=255)
    return np.asarray(m.filter(ImageFilter.GaussianBlur(size * 0.006)), np.float32) / 255


RING_MASK = text_mask('H.E')


def sdf_ring(p):
    """Baş harfli gümüş yüzük: masada yatar, bir yanı ezilmiş."""
    q = p - np.array([0, 0.205, 0], np.float32)
    # Eritilmeye gitmiş: halka hafif ovalleşmiş ve bükülmüş
    x = q[..., 0] * (1 + 0.035 * np.sign(q[..., 0]) * q[..., 2])
    y = q[..., 1] + 0.018 * np.sin(q[..., 0] * 3.1 + 0.7) + 0.02 * q[..., 2]
    z = q[..., 2] * 1.05
    rad = np.sqrt(x * x + z * z)
    band = np.sqrt((rad - 0.64) ** 2 + (y * 0.62) ** 2) - 0.085
    # Mühür yüzü: kameraya bakan yanda, düz silindir
    cx, cy, cz = x, y, z + 0.74
    r2 = np.sqrt(cx * cx + cy * cy)
    d = np.stack([r2 - 0.29, np.abs(cz) - 0.06], -1)
    head = np.minimum(np.maximum(d[..., 0], d[..., 1]), 0) + np.linalg.norm(np.maximum(d, 0), axis=-1) - 0.035
    # Kazınmış harfler: mühür yüzünün dışına doğru oyuk
    u = np.clip((cx / 0.56 + 0.5) * 511, 0, 511).astype(np.int32)
    v = np.clip(((-cy) / 0.56 + 0.5) * 511, 0, 511).astype(np.int32)
    carve = RING_MASK[v, u] * sstep(0.015, -0.03, cz + 0.05) * (r2 < 0.29)
    head = head + carve * 0.03
    out = smin(band, head, 0.07)
    # Ezik ve çentikler
    out += 0.008 * np.sin(q[..., 0] * 13 + 1.3) * np.sin(q[..., 2] * 11)
    return out


def sdf_weight(p):
    """Kantar ağırlığı: dökme gövde ve topuz."""
    q = p - np.array([1.38, 0, 0.92], np.float32)
    r = np.sqrt(q[..., 0] ** 2 + q[..., 2] ** 2)
    d = np.stack([r - 0.42, np.abs(q[..., 1] - 0.27) - 0.27], -1)
    body = np.minimum(np.maximum(d[..., 0], d[..., 1]), 0) + np.linalg.norm(np.maximum(d, 0), axis=-1) - 0.03
    neck = np.sqrt(r * r + 0) - 0.11
    neck = np.maximum(neck, np.abs(q[..., 1] - 0.66) - 0.14)
    knob = np.sqrt(r * r + (q[..., 1] - 0.82) ** 2) - 0.16
    return smin(smin(body, neck, 0.06), knob, 0.05)


def env(r, lamp):
    """Karanlık oda: üstte sıcak lamba, yanda soğuk pencere şeridi, alttan bakır yansıması."""
    up = np.clip(r[..., 1], -1, 1)
    base = np.array([0.018, 0.016, 0.015], np.float32) + np.clip(up, 0, 1)[..., None] * np.array([0.05, 0.04, 0.032], np.float32)
    d = np.clip(np.sum(r * lamp, -1), 0, 1)
    warm = (d ** 34 * 7.5 + d ** 8 * 0.65)[..., None] * np.array([1.0, 0.8, 0.52], np.float32)
    win_d = norm(np.array([-0.85, 0.42, -0.2], np.float32))
    wd = np.clip(np.sum(r * win_d, -1), 0, 1)
    cool = (wd ** 22 * 1.5)[..., None] * np.array([0.55, 0.68, 0.85], np.float32)
    low = (np.clip(-up, 0, 1) ** 2)[..., None] * np.array([0.1, 0.055, 0.03], np.float32)
    front = (np.clip(-r[..., 2] * 0.8 + r[..., 1] * 0.5, 0, 1) ** 3)[..., None] * np.array([0.95, 0.82, 0.66], np.float32)
    return base + warm + cool + low + front


def paper_tex(lines, seed, back=False):
    """Masada yatan fiş: gerçek metinli kâğıt."""
    W, H = 900, 1260
    src = Image.open(os.path.join(OUT, 'sisoren_old_paper_bg.png')).convert('RGB').crop((110, 100, 700, 860)).resize((W, H))
    a = np.asarray(src, np.float32)
    a = np.clip(a * 1.28 + 10, 0, 255)
    img = Image.fromarray(a.astype(np.uint8))
    m = Image.new('L', (W, H), 0)
    d = ImageDraw.Draw(m)
    y = 80
    rng = random.Random(seed)
    for kind, text in lines:
        if kind == 'title':
            fnt = ImageFont.truetype(F + 'timesbd.ttf', 58)
        elif kind == 'sub':
            fnt = ImageFont.truetype(F + 'times.ttf', 46)
        elif kind == 'type':
            fnt = ImageFont.truetype(F + 'courbd.ttf', 56)
        elif kind == 'gap':
            y += int(text)
            continue
        else:
            fnt = ImageFont.truetype(F + 'segoepr.ttf', 66)
        x = 70 if kind in ('type', 'hand') else (W - d.textlength(text, font=fnt)) / 2
        d.text((x, y + rng.uniform(-2, 2)), text, font=fnt, fill=rng.randint(225, 255))
        y += int(fnt.size * 1.38)
    if not back:
        d.line([(70, 236), (W - 70, 236)], fill=220, width=4)
    ink = np.asarray(m.filter(ImageFilter.GaussianBlur(0.8)), np.float32)[..., None] / 255
    a = np.asarray(img, np.float32)
    a = a * (1 - ink * 0.95) + np.array([38, 26, 22], np.float32) * ink * 0.95
    # Pas rengi leke
    stain = Image.new('L', (W, H), 0)
    sd = ImageDraw.Draw(stain)
    for _ in range(6):
        cx, cy, r = rng.randint(610, 860), rng.randint(780, 1190), rng.randint(5, 20)
        sd.ellipse([cx - r, cy - r * 1.3, cx + r * 1.6, cy + r], fill=rng.randint(150, 230))
    st = np.asarray(stain.filter(ImageFilter.GaussianBlur(5)), np.float32) / 255
    nr = np.random.default_rng(seed)
    noise = ndi.gaussian_filter(nr.normal(0, 1, st.shape), 7)
    noise = noise / (noise.std() + 1e-5)
    st = np.clip(st * 1.8 + noise * st * 1.1 - 0.35, 0, 1)[..., None]
    a = a * (1 - st * 0.62) + np.array([78, 34, 20], np.float32) * st * 0.62
    return a / 255


def render(kind, yaw, elev, dist, size, ssaa, seed, paper=None, focus_shift=0.0):
    dof = 0.26 if kind == 'ring' else 0.9
    """Tek kare. kind: 'ring' veya 'receipt'."""
    N = int(size * ssaa)
    target = np.array([0, 0.16, 0] if kind == 'ring' else [0.1, 0.05, 0.05], np.float32)
    cam = target + np.array([np.sin(yaw) * np.cos(elev), np.sin(elev), -np.cos(yaw) * np.cos(elev)], np.float32) * dist
    fw = norm(target - cam)
    rt = norm(np.cross(np.array([0, 1, 0], np.float32), fw))
    upv = np.cross(fw, rt)
    fov = np.tan(np.radians(15.5))
    jj, ii = np.mgrid[0:N, 0:N].astype(np.float32)
    px = (ii + 0.5) / N * 2 - 1
    py = 1 - (jj + 0.5) / N * 2
    rd = norm(fw + (px[..., None] * rt + py[..., None] * upv) * fov)

    lamp = norm(np.array([0.42, 1.0, 0.25], np.float32))
    col = np.zeros((N, N, 3), np.float32)
    depth = np.full((N, N), 1e6, np.float32)

    # --- Masa düzlemi (y = 0) ---
    t_plane = -cam[1] / np.minimum(rd[..., 1], -1e-4)
    hit_plane = rd[..., 1] < -1e-3
    pw = cam + rd * t_plane[..., None]
    wood = Tex(os.path.join(PBR, 'wood_d.png'), (0.27, 0.22, 0.18))
    rock = Tex(os.path.join(PBR, 'rubble_d.png'), (0.3, 0.27, 0.25))
    u, v = pw[..., 0] * 0.16 + 0.3, pw[..., 2] * 0.42 + 0.4
    tcol = wood.sample(u, v)
    grime = rock.sample(pw[..., 0] * 0.31 + 0.1, pw[..., 2] * 0.31 + 0.6)
    tcol = tcol * (0.55 + 1.3 * grime.mean(-1, keepdims=True))
    centre = np.array([0.15, 0, 0.1], np.float32)
    r2 = np.sum((pw - centre) ** 2, -1)
    pool = (np.exp(-r2 / 2.1) * 1.55 + 0.035)[..., None] * np.array([1.0, 0.78, 0.52], np.float32)

    if paper is not None:
        # Fiş: masada, hafif dönük
        a = np.radians(-14)
        c, s = np.cos(a), np.sin(a)
        lx = (pw[..., 0] + 0.28) * c - (pw[..., 2] + 0.05) * s
        lz = (pw[..., 0] + 0.28) * s + (pw[..., 2] + 0.05) * c
        hw, hh = 1.0, 1.4
        ph, pwid = paper.shape[:2]
        pu = np.clip((lx / hw + 1) * 0.5 * (pwid - 1), 0, pwid - 1).astype(np.int32)
        pv = np.clip((1 - lz / hh) * 0.5 * (ph - 1), 0, ph - 1).astype(np.int32)
        jag = 0.012 * np.sin(lx * 37) + 0.008 * np.sin(lx * 91 + 2)
        inside = (np.abs(lx) < hw) & (lz > -hh + jag) & (lz < hh + jag * 0.5)
        pc = paper[pv, pu]
        # Kağıdın gölgesi masaya
        sdx = np.maximum(np.abs(lx - 0.012) - hw, 0)
        sdz = np.maximum(np.abs(lz + 0.012) - hh, 0)
        drop = np.exp(-np.sqrt(sdx ** 2 + sdz ** 2) / 0.035)
        tcol = tcol * (1 - 0.72 * drop[..., None] * (~inside)[..., None])
        tcol = np.where(inside[..., None], pc * 0.86, tcol)

    plane_col = tcol * pool
    col = np.where(hit_plane[..., None], plane_col, col)
    depth = np.where(hit_plane, t_plane, depth)

    # --- Nesne: sphere tracing ---
    sdf = (lambda p: sdf_ring(p)) if kind == 'ring' else (lambda p: sdf_weight(p))
    center = np.array([0, 0.22, 0], np.float32) if kind == 'ring' else np.array([1.38, 0.45, 0.92], np.float32)
    radius = 1.25 if kind == 'ring' else 0.95
    oc = cam - center
    b = np.sum(oc * rd, -1)
    disc = b * b - (np.sum(oc * oc) - radius * radius)
    active = disc > 0
    idx = np.nonzero(active.ravel())[0]
    t = np.maximum(-b - np.sqrt(np.maximum(disc, 0)), 0).ravel()[idx]
    rays = rd.reshape(-1, 3)[idx]
    alive = np.ones(idx.shape[0], bool)
    hit = np.zeros(idx.shape[0], bool)
    maxt = t + 2 * radius
    for _ in range(90):
        if not alive.any():
            break
        p = cam + rays[alive] * t[alive][..., None]
        d = sdf(p)
        t[alive] += d * 0.82
        close = d < 0.0011
        far = t[alive] > maxt[alive]
        ia = np.nonzero(alive)[0]
        hit[ia[close]] = True
        alive[ia[close | far]] = False

    hidx = idx[hit]
    if hidx.size:
        P = cam + rays[hit] * t[hit][..., None]
        e = 0.0016
        ex, ey, ez = np.array([e, 0, 0], np.float32), np.array([0, e, 0], np.float32), np.array([0, 0, e], np.float32)
        n = norm(np.stack([sdf(P + ex) - sdf(P - ex), sdf(P + ey) - sdf(P - ey), sdf(P + ez) - sdf(P - ez)], -1))
        V = -rays[hit]
        R = norm(2 * np.sum(n * V, -1, keepdims=True) * n - V)
        # Kısa örnekle AO (oyuk ve kazıma koyulaşır)
        ao = np.ones(P.shape[0], np.float32)
        for k, w in ((0.012, 0.42), (0.035, 0.3), (0.09, 0.2), (0.2, 0.1)):
            ao -= np.clip((k - sdf(P + n * k)) / k, 0, 1) * w
        ao = np.clip(ao, 0.12, 1)[..., None]
        # Kararma: girintide ve gürültüde
        tn = 0.5 + 0.3 * np.sin(P[..., 0] * 7 + 1.1) * np.sin(P[..., 2] * 6 + P[..., 1] * 5) + 0.2 * np.sin(P[..., 0] * 17 + P[..., 2] * 13)
        tarnish = np.clip(tn * 0.5 + (1 - ao[..., 0]) * 1.1, 0, 1)[..., None]
        if kind == 'ring':
            f0 = np.array([0.92, 0.9, 0.86], np.float32) * (1 - tarnish * 0.55)
        else:
            f0 = np.array([0.62, 0.46, 0.26], np.float32) * (1 - tarnish * 0.6)
        cosv = np.clip(np.sum(n * V, -1, keepdims=True), 0, 1)
        F = f0 + (1 - f0) * (1 - cosv) ** 5
        # İki pürüz seviyesi: keskin + yayvan yansıma
        rough = norm(R + n * 0.5)
        spec = env(R, lamp) * 0.62 + env(rough, lamp) * 0.5
        diff = np.clip(np.sum(n * lamp, -1, keepdims=True), 0, 1) * np.array([1.0, 0.8, 0.55], np.float32) * tarnish * 0.22
        c = (spec * F + diff) * ao
        flat = col.reshape(-1, 3)
        flat[hidx] = c
        dep = depth.ravel()
        dep[hidx] = t[hit]

    # Düzlemde gölge: nesneye doğru kısa yürüyüş
    if True:
        mask = hit_plane & (depth == t_plane) & (r2 < 16)
        Pp = pw[mask] + np.array([0, 0.002, 0], np.float32)
        tt = np.full(Pp.shape[0], 0.012, np.float32)
        res = np.ones(Pp.shape[0], np.float32)
        for _ in range(26):
            d = sdf(Pp + lamp * tt[..., None])
            res = np.minimum(res, np.clip(9 * d / tt, 0, 1))
            tt += np.clip(d, 0.018, 0.16)
        contact = np.clip(sdf(Pp + np.array([0, 0.015, 0], np.float32)) / 0.2, 0, 1)
        shade = (0.2 + 0.8 * res * res) * (0.45 + 0.55 * contact)
        out = col[mask] * shade[..., None]
        col[mask] = out

    # Masa kenarının ötesi: kapkaranlık atölye
    far_fade = sstep(5.0, 11.0, np.sqrt(np.sum(pw * pw, -1)))[..., None]
    col = col * (1 - far_fade) + np.array([0.012, 0.01, 0.009], np.float32) * far_fade

    # Alan derinliği: odak nesnede
    focus = dist + focus_shift
    coc = np.clip(np.abs(depth - focus) / (focus * dof), 0, 1)
    levels = [col]
    for sig in (2.2, 5.5, 12):
        levels.append(np.stack([ndi.gaussian_filter(col[..., k], sig * N / 1024) for k in range(3)], -1))
    f = coc * 3
    i0 = np.clip(f.astype(np.int32), 0, 2)
    fr = (f - i0)[..., None]
    stack = np.stack(levels, 0)
    rows, cols_ = np.indices((N, N))
    col = stack[i0, rows, cols_] * (1 - fr) + stack[i0 + 1, rows, cols_] * fr

    # Sinema tonu
    col = col * 1.25
    col = col / (1 + col * 0.42)
    col = np.clip(col, 0, 1) ** (1 / 2.2)
    col = np.clip((col - 0.03) * 1.12, 0, 1)
    vign = 1 - 0.62 * np.clip((px * px + py * py) * 0.62, 0, 1)
    col = col * vign[..., None]
    rng = np.random.default_rng(seed)
    grain = ndi.gaussian_filter(rng.normal(0, 1, (N, N)), 0.7)[..., None] * 0.016
    col = np.clip(col + grain, 0, 1)
    img = Image.fromarray((col * 255).astype(np.uint8)).resize((size, size), Image.LANCZOS)
    return img


def wires(img, seed, n, blur, alpha=1.0, region=None):
    """Bakır tel yığını: boyanmış, ışık almış kıvrımlar."""
    W, H = img.size
    S = 2
    rng = random.Random(seed)
    layer = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    for _ in range(n):
        x0, y0, x1, y1 = region or (0, 0, W, H)
        cx, cy = rng.uniform(x0, x1) * S, rng.uniform(y0, y1) * S
        ang = rng.uniform(0, 6.28)
        pts = []
        r = rng.uniform(80, 210) * S
        turn = rng.uniform(0.035, 0.06) * rng.choice((-1, 1))
        wob1, wob2, ph1, ph2 = rng.uniform(0.03, 0.07), rng.uniform(0.09, 0.16), rng.uniform(0, 6), rng.uniform(0, 6)
        drift = rng.uniform(-0.5, 0.5) * S
        for k in range(rng.randint(110, 190)):
            a = ang + k * turn
            rr = r * (1 + 0.22 * np.sin(k * wob1 + ph1) + 0.08 * np.sin(k * wob2 + ph2))
            pts.append((cx + np.cos(a) * rr + k * drift, cy + np.sin(a) * rr * 0.36 + 0.14 * r * np.sin(k * wob1 * 0.7 + ph2)))
        w = rng.randint(2, 4) * S
        base = rng.choice([(150, 78, 36), (168, 92, 44), (120, 60, 30), (96, 74, 52)])
        d.line(pts, fill=(18, 10, 6, 235), width=w + 3 * S, joint='curve')
        d.line(pts, fill=base + (255,), width=w, joint='curve')
        hi = [(x - w * 0.18, y - w * 0.28) for x, y in pts]
        d.line(hi, fill=(238, 186, 130, 210), width=max(1, w // 3), joint='curve')
    layer = layer.resize((W, H), Image.LANCZOS)
    if blur:
        layer = layer.filter(ImageFilter.GaussianBlur(blur))
    if alpha < 1:
        a = layer.getchannel('A').point(lambda v: int(v * alpha))
        layer.putalpha(a)
    out = img.convert('RGBA')
    out.alpha_composite(layer)
    return out.convert('RGB')


def save(img, name):
    path = os.path.join(OUT, name)
    img.save(path, quality=90, optimize=True, progressive=True)
    print(name, img.size, os.path.getsize(path) // 1024, 'KB', flush=True)


def make_2105(size, ssaa):
    views = [('2105.jpg', -0.26, 0.46, 5.0), ('2105_left.jpg', -0.85, 0.54, 5.0), ('2105_right.jpg', 0.42, 0.4, 5.0), ('2105_back.jpg', 2.75, 0.62, 5.0)]
    for i, (name, yaw, elev, dist) in enumerate(views):
        img = render('ring', yaw, elev, dist, size, ssaa, 2105 + i, focus_shift=-0.55 if abs(yaw) < 1.2 else 0.0)
        # Telleri yüzüğün önüne ve arkasına değil, alt ve üst kenarlara yay: yüzük net kalsın
        s = size / 1024
        img = wires(img, 2105 + i, 6, 4.5 * s, 1.0, (0, 10 * s, size, 120 * s))
        img = wires(img, 2205 + i, 5, 5.0 * s, 1.0, (0, 930 * s, size, 1030 * s))
        save(img, name)


def make_2104(size, ssaa):
    front = paper_tex([
        ('title', 'SİSÖREN HURDA & KANTAR'), ('sub', 'KANTAR TARTIM MAKBUZU'), ('gap', 44),
        ('type', 'MAKBUZ NO: #8921'), ('type', 'SAAT: 02:18 (GECE)'), ('type', 'MALZEME: 420 KG'), ('type', 'RAY VE ÇELİK HURDA'), ('type', 'TARTAN: Z.'),
    ], 2104)
    back = paper_tex([
        ('gap', 170), ('hand', 'Pres sabaha kadar'), ('hand', 'çalıştı.'), ('gap', 26), ('hand', 'Halil Efendi\'nin'), ('hand', 'payı ayrıldı.'),
    ], 2114, back=True)
    views = [('2104.jpg', -0.1, 1.08, 6.7, front), ('2104_left.jpg', -0.62, 0.96, 7.0, front), ('2104_right.jpg', 0.5, 0.98, 7.0, front), ('2104_back.jpg', -0.06, 1.14, 6.6, back)]
    for i, (name, yaw, elev, dist, paper) in enumerate(views):
        save(render('receipt', yaw, elev, dist, size, ssaa, 2104 + i, paper=paper), name)


# ---------------------------------------------------------------------
#  Mevcut fotoğraflarda yazı değiştirme
# ---------------------------------------------------------------------
def poly_mask(size, poly, feather):
    m = Image.new('L', size, 0)
    ImageDraw.Draw(m).polygon(poly, fill=255)
    return m.filter(ImageFilter.GaussianBlur(feather))


def erase_text(img, poly, kernel, feather=5, sigma=None):
    """Yazıyı geri okunamayacak biçimde siler.

    Mürekkep önce çevresinden onarılır; sonra bölgenin harf ölçeğindeki bütün
    ayrıntısı atılır (kabartı ve gölge izi de gider) ve yerine başka bir kâğıdın
    temiz dokusu konur. Büyük lekeler ve ışık geçişi yerinde kalır.
    """
    import cv2
    a = np.asarray(img, np.uint8)
    h, w = a.shape[:2]
    sigma = sigma or kernel * 0.5
    g = a[..., 1].astype(np.float32)
    paper = ndi.gaussian_filter(ndi.grey_closing(g, size=(kernel, kernel)), kernel * 0.18)
    hard = np.asarray(poly_mask(img.size, poly, 0), np.float32) > 128
    ink = ((paper - g) > 10) & hard
    mask = ndi.binary_dilation(ink, iterations=max(4, kernel // 5)) & hard
    fixed = cv2.inpaint(a[..., ::-1].copy(), mask.astype(np.uint8) * 255, 13, cv2.INPAINT_TELEA)[..., ::-1].astype(np.float32)
    lum = fixed.mean(-1)
    wgt = (lum > np.percentile(lum[hard], 30) * 0.86).astype(np.float32)
    wgt = ndi.gaussian_filter(ndi.binary_erosion(wgt > 0.5, iterations=3).astype(np.float32), 1.5) + 1e-3
    den = ndi.gaussian_filter(wgt, sigma)
    low = np.stack([ndi.gaussian_filter(fixed[..., k] * wgt, sigma) / den for k in range(3)], -1)
    # Temiz kâğıt dokusu: yazısız arka plan görselinin yüksek frekansı
    tex = Image.open(os.path.join(OUT, 'sisoren_old_paper_bg.png')).convert('L').crop((130, 150, 640, 660)).resize((w, h), Image.BICUBIC)
    t = np.asarray(tex, np.float32)
    t = t - ndi.gaussian_filter(t, sigma)
    t = np.clip(t, -26, 26) * 0.55
    m = np.asarray(poly_mask(img.size, poly, feather * 2.4), np.float32)[..., None] / 255
    out = a.astype(np.float32) * (1 - m) + (low + t[..., None]) * m
    return Image.fromarray(np.clip(out, 0, 255).astype(np.uint8))


def more_scribble(img, box, seed, passes=5):
    """Karalanmış imzayı büsbütün okunmaz yapar: kalemle gidip gelen sürekli çizgiler."""
    rng = random.Random(seed)
    S = 3
    W, H = img.size
    layer = Image.new('RGBA', (W * S, H * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    x0, y0, x1, y1 = box
    for i in range(passes):
        pts = []
        amp = rng.uniform(26, 44)
        freq = rng.uniform(60, 92)
        ph = rng.uniform(0, 6)
        off = rng.uniform(-12, 12)
        wob = rng.uniform(5, 9)
        for k in range(1500):
            t = k / 1499
            x = x0 + (x1 - x0) * t + 9 * np.sin(t * freq * 2.3 + ph)
            y = y1 + (y0 - y1) * t + off + amp * np.sin(t * freq + ph) * (0.72 + 0.28 * np.sin(t * wob + ph))
            pts.append((x * S, y * S))
        d.line(pts, fill=(14, 14, 20, 225), width=rng.randint(4, 7) * S // 2 + S, joint='curve')
    layer = layer.resize((W, H), Image.LANCZOS).filter(ImageFilter.GaussianBlur(0.7))
    out = img.convert('RGBA')
    out.alpha_composite(layer)
    return out.convert('RGB')


def persp_coeffs(src, dst):
    A, B = [], []
    for (x, y), (u, v) in zip(dst, src):
        A.append([x, y, 1, 0, 0, 0, -u * x, -u * y])
        A.append([0, 0, 0, x, y, 1, -v * x, -v * y])
        B += [u, v]
    return np.linalg.solve(np.array(A, np.float64), np.array(B, np.float64))


def write_on_quad(img, quad, lines, fontfile, color, strength=0.92, line_h=1.0, blur=0.7):
    """Metni düz bir tuvale yazıp kâğıdın perspektifine oturtur."""
    W, H = 1000, 700
    m = Image.new('L', (W, H), 0)
    d = ImageDraw.Draw(m)
    rng = random.Random(len(lines))
    size = int(H / (len(lines) * 1.2) * line_h)
    fnt = ImageFont.truetype(F + fontfile, size)
    while max(d.textlength(t, font=fnt) for t in lines) > W * 0.96:
        size -= 4
        fnt = ImageFont.truetype(F + fontfile, size)
    step = H / len(lines)
    for i, t in enumerate(lines):
        d.text((rng.uniform(0, 26), i * step + (step - size * 1.2) / 2 + rng.uniform(-5, 5)), t, font=fnt, fill=rng.randint(225, 255))
    co = persp_coeffs([(0, 0), (W, 0), (W, H), (0, H)], quad)
    warped = m.transform(img.size, Image.PERSPECTIVE, tuple(co), Image.BICUBIC).filter(ImageFilter.GaussianBlur(blur))
    a = np.asarray(img, np.float32)
    k = np.asarray(warped, np.float32)[..., None] / 255 * strength
    c = np.array(color, np.float32)
    return Image.fromarray(np.clip(a * (1 - k) + (c * 0.8 + a * c / 255 * 0.2) * k, 0, 255).astype(np.uint8))


def view_warp(img, dx, dy, zoom):
    """Aynı sahneye hafif farklı açı: yazı okunur kalsın diye aynalama yok."""
    W, H = img.size
    m = 0.05 * W
    src = [(0, 0), (W, 0), (W, H), (0, H)]
    dst = [(m * zoom + dx * m, m * zoom + dy * m * 0.6), (W - m * zoom + dx * m, m * zoom - dy * m * 0.6),
           (W - m * zoom - dx * m, H - m * zoom + dy * m * 0.6), (m * zoom - dx * m, H - m * zoom - dy * m * 0.6)]
    co = persp_coeffs(dst, src)
    return img.transform(img.size, Image.PERSPECTIVE, tuple(co), Image.BICUBIC)


def angles_from(img, id_):
    save(img, f'{id_}.jpg')
    save(view_warp(img, 0.0, 0.0, 1.5), f'{id_}_back.jpg')
    save(view_warp(img, -0.7, 0.5, 1.2), f'{id_}_left.jpg')
    save(view_warp(img, 0.7, -0.5, 1.2), f'{id_}_right.jpg')


def scale_poly(pts, k=1.6):
    return [(x * k, y * k) for x, y in pts]


def fix_written():
    # Özgün fotoğraflar sunulan klasörde tutulmaz (eski yazıları taşırlar): git geçmişinden okunur
    def base(id_):
        rel = f'wwwroot/images/towns/sisoren/deliller/{id_}.jpg'
        data = subprocess.check_output(['git', 'show', f'{ORIGINAL_COMMIT}:{rel}'])
        return Image.open(io.BytesIO(data)).convert('RGB')

    # 2015: "son uyarı" yazısı -> telgrafhane karalaması (altındaki karalanmış imza kalır)
    img = base('2015')
    img = erase_text(img, scale_poly([(112, 168), (398, 100), (516, 362), (222, 474)]), 45)
    img = more_scribble(img, (300, 648, 815, 806), 2015)
    img = write_on_quad(img, scale_poly([(150, 190), (394, 136), (476, 346), (226, 428)]),
                        ['TELLERDEN GEÇEN', 'HER HABER YAZILIR.', 'KOPYALAR ELİMDE.', 'AKŞAM UĞRARSAN', 'KONUŞURUZ.'], 'segoeprb.ttf', (24, 22, 24), 0.93)
    angles_from(img, '2015')

    # 2032: "ne yaptığını biliyorum" -> seans notu
    img = base('2032')
    img = erase_text(img, scale_poly([(196, 226), (486, 298), (462, 432), (174, 356)]), 33)
    img = write_on_quad(img, scale_poly([(236, 272), (440, 326), (424, 392), (218, 336)]),
                        ['Son seans', 'gece 02:00'], 'segoeprb.ttf', (70, 6, 8), 0.99)
    angles_from(img, '2032')

    # 2085: "sonun geldi" -> köy odası notu
    img = base('2085')
    img = erase_text(img, [(580, 562), (748, 584), (746, 724), (562, 720), (560, 652), (580, 630)], 29, 2)
    img = write_on_quad(img, [(582, 586), (742, 606), (738, 700), (570, 684)],
                        ['KÖY ODASI', 'CUMA'], 'segoeprb.ttf', (22, 18, 16), 0.94)
    angles_from(img, '2085')


if __name__ == '__main__':
    what = sys.argv[1] if len(sys.argv) > 1 else 'hepsi'
    size = int(sys.argv[2]) if len(sys.argv) > 2 else 1024
    ssaa = float(sys.argv[3]) if len(sys.argv) > 3 else 1.5
    if what in ('hepsi', 'yazi'):
        fix_written()
    if what in ('hepsi', '2105'):
        make_2105(size, ssaa)
    if what in ('hepsi', '2104'):
        make_2104(size, ssaa)
