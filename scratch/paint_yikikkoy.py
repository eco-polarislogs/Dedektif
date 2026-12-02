"""Yıkıkköy kasaba haritası — koddan boyanan noir illüstrasyon (web masaüstü, 1920x1080).

Göl kenarında terk edilmiş köy, turuncu ay ve göldeki yansıması, 21 isimli yıkık bina + isimsiz harabeler.
Çıktılar (wwwroot/images/towns/yikikkoy/):
  yikikkoy_map.jpg        tabelalı harita
  yikikkoy_map_clean.jpg  tabelasız (HTML etiketleri için)
  yikikkoy_buildings.json bina tabela konumları (% olarak, config hotspot'ları için)
Çalıştırma: python scratch/paint_yikikkoy.py
"""
import json
import math
import os
import random

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "wwwroot", "images", "towns", "yikikkoy")
W0, H0 = 1920, 1080
S = 2
W, H = W0 * S, H0 * S
rng = random.Random(1887)
np_rng = np.random.default_rng(1887)

# ------------------------------------------------------------------ kamera
C = np.array([-17.0, 36.0, -44.0])
T = C + np.array([0.13, -0.2867, 1.0]) * 100
UP = np.array([0.0, 1.0, 0.0])


def norm(v):
    return v / np.linalg.norm(v)


F = norm(T - C)
R = norm(np.cross(UP, F))
U = np.cross(F, R)
FPX = W * 0.62  # odak (piksel)

MOON_DIR = norm(np.array([0.55, 0.085, 1.0]))
LIGHT = norm(np.array([0.55, 0.55, 1.0]))  # ay ışığı geliş yönü (yüzeylere doğru değil, kaynağa doğru)
MOON_TINT = np.array([1.0, 0.58, 0.32])
AMBIENT = np.array([0.29, 0.33, 0.36])
FOG = np.array([0.16, 0.17, 0.175])


def project(p):
    d = np.asarray(p, float) - C
    zc = d @ F
    if zc < 0.5:
        zc = 0.5
    return (W / 2 + FPX * (d @ R) / zc, H / 2 - FPX * (d @ U) / zc, zc)


def proj2(p):
    x, y, _ = project(p)
    return (x, y)


def fogc(col, dist):
    f = 1 - math.exp(-max(0.0, dist - 70) / 420.0)
    return np.clip(np.asarray(col) * (1 - f) + FOG * f, 0, 1)


def rgb(c, a=255):
    c = np.clip(c, 0, 1)
    return (int(c[0] * 255), int(c[1] * 255), int(c[2] * 255), a)


# ------------------------------------------------------------------ gürültü
_TAB = np_rng.random((256, 256)).astype(np.float32)


def vnoise(x, y):
    xi = np.floor(x).astype(np.int64)
    yi = np.floor(y).astype(np.int64)
    xf = x - xi
    yf = y - yi
    xf = xf * xf * (3 - 2 * xf)
    yf = yf * yf * (3 - 2 * yf)
    x0, y0 = xi & 255, yi & 255
    x1, y1 = (xi + 1) & 255, (yi + 1) & 255
    a = _TAB[y0, x0] * (1 - xf) + _TAB[y0, x1] * xf
    b = _TAB[y1, x0] * (1 - xf) + _TAB[y1, x1] * xf
    return a * (1 - yf) + b * yf


def fbm(x, y, octaves=5):
    s, amp, tot = 0.0, 0.5, 0.0
    for i in range(octaves):
        s = s + vnoise(x * (2 ** i) + i * 17.3, y * (2 ** i) - i * 9.1) * amp
        tot += amp
        amp *= 0.5
    return s / tot


# ------------------------------------------------------------------ dünya
STREAM = [(-2, 150), (2, 112), (10, 84), (16, 70), (24, 61), (36, 56)]
ROADS = [
    [(-22, -20), (-19, 10), (-16, 28), (-14, 46), (-12, 66), (-12, 76)],
    [(-16, 28), (-4, 32), (12, 34), (30, 35)],
    [(-14, 46), (-30, 50), (-50, 54), (-66, 50)],
    [(-19, 10), (-34, 16), (-56, 22)],
    [(-12, 66), (-26, 68), (-44, 76), (-66, 74)],
    [(12, 34), (20, 50), (26, 68), (30, 84)],
    [(-19, 10), (-6, 12), (8, 14)],
]


def shore_x(z):
    return 31 + 6 * np.sin(z / 13.0) + 3 * np.sin(z / 5.3 + 1.0) - np.maximum(0, z - 100) * 0.12


def seg_dist(px, pz, pts):
    best = np.full(np.shape(px), 1e9, dtype=np.float64)
    for (ax, az), (bx, bz) in zip(pts[:-1], pts[1:]):
        dx, dz = bx - ax, bz - az
        L2 = dx * dx + dz * dz
        t = np.clip(((px - ax) * dx + (pz - az) * dz) / L2, 0, 1)
        d = np.hypot(px - (ax + t * dx), pz - (az + t * dz))
        best = np.minimum(best, d)
    return best


def is_water(x, z):
    return (x > shore_x(z)) | (seg_dist(np.asarray(x, float), np.asarray(z, float), STREAM) < 2.2)


# ------------------------------------------------------------------ zemin + gökyüzü + göl (piksel bazlı)
def paint_ground():
    ys, xs = np.mgrid[0:H, 0:W].astype(np.float64)
    a = (xs - W / 2) / FPX
    b = -(ys - H / 2) / FPX
    dx = F[0] + R[0] * a + U[0] * b
    dy = F[1] + R[1] * a + U[1] * b
    dz = F[2] + R[2] * a + U[2] * b
    ln = np.sqrt(dx * dx + dy * dy + dz * dz)
    dx, dy, dz = dx / ln, dy / ln, dz / ln
    img = np.zeros((H, W, 3), np.float64)

    # gökyüzü
    sky = dy >= -0.0005
    el = np.clip(dy, 0, 1)
    mx, my, _ = project(C + MOON_DIR * 5000)
    md = np.hypot(xs - mx, ys - my) / S
    base = np.stack([0.05 + 0.10 * (1 - el * 3).clip(0, 1), 0.07 + 0.08 * (1 - el * 3).clip(0, 1),
                     0.09 + 0.07 * (1 - el * 3).clip(0, 1)], -1)
    cl = fbm(xs / (260 * S) + 3, ys / (90 * S), 6)
    cl2 = fbm(xs / (520 * S), ys / (160 * S) + 7, 5)
    clouds = np.clip((cl * 0.6 + cl2 * 0.6 - 0.5) * 2.2, 0, 1)
    glow = np.exp(-md / 190.0)[..., None] * np.array([0.95, 0.45, 0.18]) * 0.6
    halo = np.exp(-md / 50.0)[..., None] * np.array([1.0, 0.6, 0.3]) * 0.35
    skyc = base + glow + halo
    # ayın önünden geçen bulut kenarları turuncu yanar
    rim = clouds * np.exp(-md / 330.0)
    skyc = skyc * (1 - clouds[..., None] * 0.55) + rim[..., None] * np.array([0.55, 0.25, 0.10])
    disc = np.clip((56.0 - md) / 2.0, 0, 1)
    craters = fbm(xs / (14 * S), ys / (14 * S), 3)
    moonc = np.array([1.0, 0.70, 0.42])[None, None, :] * (0.78 + 0.34 * craters[..., None])
    skyc = skyc * (1 - disc[..., None] * (1 - clouds[..., None] * 0.6)) + moonc * disc[..., None] * (1 - clouds[..., None] * 0.6)
    img[sky] = skyc[sky]

    # zemin
    g = ~sky
    t = -C[1] / np.where(g, dy, -1)
    wx = C[0] + t * dx
    wz = C[2] + t * dz
    dist = t
    water = g & is_water(wx, wz)
    land = g & ~water

    n1 = fbm(wx / 9.0, wz / 9.0, 5)
    n2 = fbm(wx / 2.2 + 50, wz / 2.2, 4)
    n3 = fbm(wx / 30.0 - 20, wz / 30.0, 4)
    grass = np.array([0.15, 0.16, 0.10])
    mud = np.array([0.21, 0.16, 0.11])
    ash = np.array([0.12, 0.11, 0.10])
    mixm = np.clip((n1 - 0.45) * 3, 0, 1)[..., None]
    landc = grass * (1 - mixm) + mud * mixm
    burnt = np.clip((n3 - 0.55) * 4, 0, 1)[..., None]
    landc = landc * (1 - burnt) + ash * burnt
    landc = landc * (0.72 + 0.55 * n2[..., None])
    rd = np.full(wx.shape, 1e9)
    for r in ROADS:
        rd = np.minimum(rd, seg_dist(wx, wz, r))
    road = np.clip((2.6 - rd) / 1.2, 0, 1) * (0.75 + 0.25 * n2)
    roadc = np.array([0.28, 0.23, 0.18]) * (0.75 + 0.5 * fbm(wx * 1.3, wz * 1.3, 3))[..., None]
    landc = landc * (1 - road[..., None]) + roadc * road[..., None]
    # su birikintileri: ay ışığını yakalar
    puddle = np.clip((fbm(wx / 3.5 + 9, wz / 3.5, 4) - 0.66) * 9, 0, 1) * np.clip(road + 0.25, 0, 1)
    landc = landc * (1 - puddle[..., None] * 0.6) + np.array([0.42, 0.24, 0.12]) * puddle[..., None] * 0.6
    # kıyı ıslaklığı
    sx = shore_x(wz)
    wet = np.clip(1 - (sx - wx) / 4.0, 0, 1)
    landc = landc * (1 - wet[..., None] * 0.45)
    # uzak kara: koyu ölü orman örtüsü
    forest = np.array([0.045, 0.055, 0.05]) * (0.5 + 1.0 * fbm(wx / 3.0, wz / 3.0, 4))[..., None]
    ff = np.clip((dist - 120) / 160, 0, 1)[..., None] * np.clip((sx - wx) / 25.0, 0, 1)[..., None]
    landc = landc * (1 - ff) + forest * ff
    # ay ışığı yönlü toprak tonu
    landc = landc * (0.85 + 0.3 * MOON_TINT[None, None, :] * 0.4)

    # göl
    deep = np.array([0.035, 0.06, 0.07])
    far = np.array([0.11, 0.115, 0.12])
    hz = np.clip(1 - (ys - H * 0.0) / H, 0, 1)
    fz = np.clip((dist - 60) / 600, 0, 1)[..., None]
    waterc = deep * (1 - fz) + far * fz
    rip = fbm(wx / 6.0, wz / 0.9, 4)
    waterc = waterc * (0.8 + 0.4 * rip[..., None])
    # ay yansıması: ayın altında aşağı doğru genişleyen kırık turuncu sütun
    horizon_y = H / 2 - FPX * (F[1] / math.sqrt(F[0] ** 2 + F[2] ** 2)) if False else my
    below = np.clip((ys - my) / S, 0, None)
    width = 18 + below * 0.26
    colmask = np.exp(-((xs - mx) / S / width) ** 2)
    streak = np.clip((fbm(wx / 2.5 + 3, wz / 0.35, 3) - 0.40) * 3.0, 0, 1)
    refl = colmask * (0.25 + 1.2 * streak) * np.exp(-below / 900.0)
    sheen = np.exp(-np.abs(xs - mx) / S / 420.0) * 0.18 * rip
    waterc = waterc + (refl[..., None] * np.array([1.0, 0.52, 0.22]) * 0.85) + sheen[..., None] * np.array([0.6, 0.3, 0.12])
    waterc = waterc + np.array([0.10, 0.08, 0.07]) * np.clip((dist - 250) / 500, 0, 1)[..., None]
    img[land] = landc[land]
    img[water] = waterc[water]

    # mesafe sisi (zemin)
    fogf = np.where(g, 1 - np.exp(-np.maximum(0, dist - 70) / 420.0), 0)
    fogf = np.where(land, fogf * 0.45, fogf)[..., None]
    img = img * (1 - fogf) + FOG * fogf
    return img, (mx, my), water


# ------------------------------------------------------------------ uzak tepeler (ufuk siluetleri)
def paint_hills(draw):
    # ufuk çizgisi y
    pts_far = []
    hx = []
    for i in range(0, W + 8, 8):
        a = (i - W / 2) / FPX
        # ufuk: dy=0 olan b
        b = -(F[1] + R[1] * a) / U[1]
        y = H / 2 - b * FPX
        hx.append((i, y))
    # karşı kıyı / sol taraf dağlar
    for layer, (amp, base, col, sc) in enumerate([
        (150, 30, (0.075, 0.09, 0.10), 380.0),
        (95, 6, (0.055, 0.07, 0.075), 230.0),
    ]):
        poly = []
        for i, y in hx:
            land_side = 1.0 if i < W * 0.58 else max(0.0, 1 - (i - W * 0.58) / (W * 0.25)) * 0.65 + 0.12
            h = (fbm(np.array([i / sc + layer * 11.0]), np.array([layer * 3.0]), 5)[0] - 0.3) * amp * S * land_side + base * S * land_side
            poly.append((i, y - max(h, 0)))
        draw.polygon(poly + [(W, hx[-1][1] + 2), (0, hx[0][1] + 2)], fill=rgb(np.array(col)))
        # sırttaki ölü orman
        for (i, y) in poly[::2]:
            if rng.random() < 0.7:
                th = rng.uniform(5, 13) * S
                draw.line([(i, y + 2), (i, y - th)], fill=rgb(np.array(col) * 0.75), width=S)
                draw.line([(i, y - th * 0.6), (i - th * 0.3, y - th * 0.9)], fill=rgb(np.array(col) * 0.75), width=1)
                draw.line([(i, y - th * 0.5), (i + th * 0.3, y - th * 0.8)], fill=rgb(np.array(col) * 0.75), width=1)


# ------------------------------------------------------------------ geometri yardımcıları
def shade(base, n):
    d = max(0.0, float(np.dot(n, LIGHT)))
    back = max(0.0, float(np.dot(n, -LIGHT)))
    col = np.asarray(base) * (AMBIENT * 1.35 + MOON_TINT * d * 1.25) + np.array([0.02, 0.03, 0.035]) * back
    return col


def facing(pts, n):
    c = np.mean(pts, axis=0)
    return np.dot(n, C - c) > 0


class Canvas:
    def __init__(self):
        self.img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        self.d = ImageDraw.Draw(self.img)
        self.shadow = Image.new("L", (W, H), 0)
        self.sd = ImageDraw.Draw(self.shadow)
        self.glow = Image.new("RGB", (W, H), (0, 0, 0))
        self.gd = ImageDraw.Draw(self.glow)

    def poly(self, pts3, col, dist=None, outline=None):
        p2 = [proj2(p) for p in pts3]
        if dist is None:
            dist = np.linalg.norm(np.mean(pts3, axis=0) - C)
        c = fogc(col, dist)
        self.d.polygon(p2, fill=rgb(c), outline=rgb(fogc(outline, dist)) if outline is not None else None)

    def line3(self, a, b, col, w=1, dist=None):
        if dist is None:
            dist = np.linalg.norm((np.asarray(a) + np.asarray(b)) / 2 - C)
        self.d.line([proj2(a), proj2(b)], fill=rgb(fogc(col, dist)), width=max(1, int(w * S)))


def quad_pt(A, B, D, u, v):
    return A + (B - A) * u + (D - A) * v


# ------------------------------------------------------------------ binalar
WOOD = np.array([0.25, 0.185, 0.13])
WOOD_DARK = np.array([0.20, 0.15, 0.11])
STONE = np.array([0.27, 0.255, 0.235])
PLASTER = np.array([0.31, 0.28, 0.24])
ROOF = np.array([0.20, 0.17, 0.15])
ROOF_RED = np.array([0.32, 0.17, 0.12])
HOLE = np.array([0.025, 0.02, 0.02])


class Building:
    def __init__(self, name, x, z, w, d, h, yaw=0.0, mat="wood", roof="gable", decay=0.5, lit=False,
                 kind="house", sign_h=None, ruin=False, chimney=False):
        self.name, self.x, self.z, self.w, self.d, self.h = name, x, z, w, d, h
        self.yaw, self.mat, self.roof, self.decay, self.lit = math.radians(yaw), mat, roof, decay, lit
        self.kind, self.ruin, self.chimney = kind, ruin, chimney
        self.sign_h = sign_h
        self.r = random.Random(hash(name) & 0xFFFF if name else rng.random())

    def wp(self, lx, y, lz):
        c, s = math.cos(self.yaw), math.sin(self.yaw)
        return np.array([self.x + lx * c - lz * s, y, self.z + lx * s + lz * c])

    def depth(self):
        return np.linalg.norm(np.array([self.x, 0, self.z]) - C)

    def top(self):
        rh = 0 if self.ruin else min(self.w, self.d) * 0.45
        extra = {"mosque": 9, "lighthouse": 0, "bath": 3}.get(self.kind, 0)
        return self.wp(0, self.h + rh + extra + 1.2, 0)

    def footprint(self):
        w, d = self.w / 2, self.d / 2
        return [self.wp(-w, 0, -d), self.wp(w, 0, -d), self.wp(w, 0, d), self.wp(-w, 0, d)]

    # ---- duvar
    def wall(self, cv, A, B, h, n, base, top_heights=None):
        D = A + np.array([0, h, 0])
        Cc = B + np.array([0, h, 0])
        if top_heights is None:
            pts = [A, B, Cc, D]
        else:
            pts = [A, B]
            k = len(top_heights)
            for i, th in enumerate(top_heights[::-1]):
                u = 1 - i / (k - 1)
                pts.append(A + (B - A) * u + np.array([0, th, 0]))
        col = shade(base, n)
        dist = np.linalg.norm(np.mean(pts, axis=0) - C)
        cv.poly(pts, col, dist)
        r = self.r
        L = np.linalg.norm(B - A)
        # doku
        if self.mat == "wood":
            for v in np.arange(0.45, h, 0.45):
                cv.line3(A + np.array([0, v, 0]), B + np.array([0, v, 0]), col * 0.62, 0.6, dist)
            for i in range(int(L * 1.2)):
                u = r.random()
                v0 = r.uniform(0, h * 0.7)
                cv.line3(quad_pt(A, B, D, u, v0 / h), quad_pt(A, B, D, u, min(1, (v0 + r.uniform(0.5, 2)) / h)), col * 1.25, 0.5, dist)
        else:
            rows = int(h / 0.55)
            for j in range(1, rows):
                v = j / rows
                cv.line3(quad_pt(A, B, D, 0, v), quad_pt(A, B, D, 1, v), col * 0.7, 0.5, dist)
                off = (j % 2) * 0.5
                for k in range(int(L / 1.1) + 1):
                    u = (k + off) * 1.1 / L
                    if u < 1:
                        cv.line3(quad_pt(A, B, D, u, v), quad_pt(A, B, D, u, v - 1 / rows), col * 0.7, 0.5, dist)
            # sıva dökülmesi
            for _ in range(int(L / 2)):
                u, v = r.random(), r.uniform(0.1, 0.8)
                du, dv = r.uniform(0.04, 0.12), r.uniform(0.05, 0.15)
                cv.poly([quad_pt(A, B, D, u, v), quad_pt(A, B, D, u + du, v), quad_pt(A, B, D, u + du, v + dv),
                         quad_pt(A, B, D, u, v + dv)], col * 0.6, dist)
        # yıpranma: alt kısımda nem/yosun bandı, yukarıdan akan kir izleri
        for k in range(8):
            v0, v1 = k / 8 * 0.28, (k + 1) / 8 * 0.28
            cv.poly([quad_pt(A, B, D, 0, v0), quad_pt(A, B, D, 1, v0), quad_pt(A, B, D, 1, v1), quad_pt(A, B, D, 0, v1)],
                    col * (0.55 + 0.45 * k / 8) * np.array([0.85, 1.0, 0.85]), dist)
        top_v = (min(top_heights) / h) if top_heights is not None else 1.0
        for _ in range(int(L * 1.5)):
            u = r.random()
            ln = r.uniform(0.15, 0.6)
            v0 = top_v - 0.02
            cv.line3(quad_pt(A, B, D, u, v0), quad_pt(A, B, D, u + r.uniform(-0.01, 0.01), max(0.05, v0 - ln)),
                     col * r.uniform(0.5, 0.72), r.uniform(0.6, 1.4), dist)
        # pencere ve kapılar
        nwin = max(1, int(L / 2.6))
        storeys = 2 if h > 6.5 else 1
        for s_ in range(storeys):
            for i in range(nwin):
                u0 = (i + 0.32) / nwin
                u1 = (i + 0.68) / nwin
                vb = (s_ * h / storeys + 1.2) / h
                vt = vb + 1.1 / h
                if top_heights is not None and vt * h > min(top_heights) - 0.2:
                    continue
                q = [quad_pt(A, B, D, u0, vb), quad_pt(A, B, D, u1, vb), quad_pt(A, B, D, u1, vt), quad_pt(A, B, D, u0, vt)]
                lit = self.lit and s_ == 0 and i == nwin // 2
                if lit:
                    cv.poly(q, np.array([1.0, 0.62, 0.25]), 0)
                    p2 = [proj2(p) for p in q]
                    cx = sum(p[0] for p in p2) / 4
                    cy = sum(p[1] for p in p2) / 4
                    rad = 60 * S * 30 / max(30, dist)
                    cv.gd.ellipse([cx - rad, cy - rad, cx + rad, cy + rad], fill=(150, 70, 20))
                else:
                    cv.poly(q, HOLE, dist)
                    roll = r.random()
                    if roll < 0.45:  # çakılmış tahta
                        cv.line3(q[0], q[2], WOOD * 0.9, 1.0, dist)
                        cv.line3(q[1], q[3], WOOD * 0.8, 1.0, dist)
                    elif roll < 0.7:  # kırık panjur sarkıyor
                        cv.line3(q[1], q[1] + (q[2] - q[1]) * 0.9 + (B - A) / L * 0.3 - np.array([0, 0.3, 0]), WOOD_DARK, 1.6, dist)
                # pencere çerçevesi
                cv.d.line([proj2(p) for p in q + [q[0]]], fill=rgb(fogc(col * 0.45, dist)), width=max(1, S))
        if r.random() < 0.6 and L > 4:
            u = r.uniform(0.15, 0.7)
            du = 1.1 / L
            q = [quad_pt(A, B, D, u, 0), quad_pt(A, B, D, u + du, 0), quad_pt(A, B, D, u + du, 2.0 / h), quad_pt(A, B, D, u, 2.0 / h)]
            cv.poly(q, HOLE * 1.5, dist)
            if r.random() < 0.5:  # yamuk kapı kanadı
                cv.poly([q[1], q[1] + (B - A) / L * 0.9 + n * 0.3, q[2] + (B - A) / L * 0.9 + n * 0.3 - np.array([0, 0.2, 0]), q[2]], WOOD_DARK * 0.9, dist)
        # duvar yarıkları
        for _ in range(int(self.decay * 3)):
            u, v = r.uniform(0.1, 0.9), r.uniform(0.3, 0.9)
            p = quad_pt(A, B, D, u, v)
            for _k in range(3):
                q2 = p + (B - A) / L * r.uniform(-0.4, 0.4) - np.array([0, r.uniform(0.3, 0.8), 0])
                cv.line3(p, q2, col * 0.35, 0.7, dist)
                p = q2

    # ---- çatı
    def roof_planes(self, cv):
        w, d, h = self.w / 2, self.d / 2, self.h
        o = 0.45
        ridge_along_x = self.w >= self.d
        if not ridge_along_x:
            w, d = d, w
        rh = d * 0.9
        sag = self.decay * 0.9

        def P(lx, y, lz):
            return self.wp(lx, y, lz) if ridge_along_x else self.wp(lz, y, -lx)

        base = ROOF_RED if self.mat == "stone" and self.r.random() < 0.5 else ROOF
        planes = []
        for side in (-1, 1):
            e0 = P(-w - o, h - 0.25, side * (d + o))
            e1 = P(w + o, h - 0.25, side * (d + o))
            r0 = P(-w - o * 0.6, h + rh, 0)
            r1 = P(w + o * 0.6, h + rh, 0)
            rm = P(0, h + rh - sag, 0)
            em = P(0, h - 0.25 - sag * 0.3, side * (d + o))
            planes.append([e0, em, rm, r0])
            planes.append([em, e1, r1, rm])
        # derinliğe göre sırala (uzaktan yakına)
        planes.sort(key=lambda q: -np.linalg.norm(np.mean(q, axis=0) - C))
        for q in planes:
            n = norm(np.cross(q[1] - q[0], q[3] - q[0]))
            if n[1] < 0:
                n = -n
            col = shade(base, n)
            dist = np.linalg.norm(np.mean(q, axis=0) - C)
            cv.poly(q, col, dist)
            # kiremit sıraları
            for k in range(1, 7):
                v = k / 7
                cv.line3(q[0] + (q[3] - q[0]) * v, q[1] + (q[2] - q[1]) * v, col * 0.6, 0.6, dist)
            # çökük delikler, görünen mertekler
            if self.decay > 0.35 and self.r.random() < self.decay:
                u0, u1 = sorted([self.r.uniform(0.05, 0.6), self.r.uniform(0.4, 0.95)])
                v0, v1 = sorted([self.r.uniform(0.1, 0.5), self.r.uniform(0.5, 0.95)])
                jag = []
                steps = 7
                for i in range(steps + 1):
                    u = u0 + (u1 - u0) * i / steps
                    jag.append((u, v0 + self.r.uniform(-0.06, 0.06)))
                for i in range(steps + 1):
                    u = u1 - (u1 - u0) * i / steps
                    jag.append((u, v1 + self.r.uniform(-0.06, 0.06)))

                def qp(u, v):
                    a = q[0] + (q[1] - q[0]) * u
                    b = q[3] + (q[2] - q[3]) * u
                    return a + (b - a) * v

                cv.poly([qp(u, v) for u, v in jag], HOLE, dist)
                nr = 4
                for i in range(nr):
                    u = u0 + (u1 - u0) * (i + 0.5) / nr
                    cv.line3(qp(u, v0 - 0.05), qp(u, v1 + 0.05), WOOD * 0.9, 1.1, dist)
        return P, w, d, rh

    def gables(self, cv, P, w, d, rh):
        for side in (-1, 1):
            tri = [P(side * w, self.h, -d), P(side * w, self.h, d), P(side * w, self.h + rh, 0)]
            n = norm(P(side, 0, 0) - P(0, 0, 0))
            n[1] = 0
            n = norm(n)
            if facing(tri, n):
                col = shade(WOOD if self.mat == "wood" else PLASTER, n)
                cv.poly(tri, col)
                cv.line3(tri[0], tri[2], col * 0.5, 0.7)

    def draw(self, cv):
        w, d, h = self.w / 2, self.d / 2, self.h
        fp = self.footprint()
        # gölge
        sh = []
        off = -np.array([LIGHT[0], 0, LIGHT[2]]) / max(0.2, LIGHT[1]) * h * 0.55
        for p in fp:
            sh.append(proj2(p))
            sh.append(proj2(p + off))
        hull = convex_hull(sh)
        cv.sd.polygon(hull, fill=150)
        if self.kind == "lighthouse":
            return self.draw_lighthouse(cv)
        if self.kind == "pier":
            return
        corners = fp
        walls = []
        normals = [np.array([0, 0, -1.0]), np.array([1.0, 0, 0]), np.array([0, 0, 1.0]), np.array([-1.0, 0, 0])]
        c, s = math.cos(self.yaw), math.sin(self.yaw)
        for i in range(4):
            A, B = corners[i], corners[(i + 1) % 4]
            n = normals[i]
            n = np.array([n[0] * c - n[2] * s, 0, n[0] * s + n[2] * c])
            if facing([A, B], n):
                walls.append((A, B, n))
        walls.sort(key=lambda t: -np.linalg.norm((t[0] + t[1]) / 2 - C))
        base = {"wood": WOOD, "stone": STONE, "plaster": PLASTER}[self.mat]
        for A, B, n in walls:
            tops = None
            if self.ruin:
                tops = [h * self.r.uniform(0.35, 1.0) for _ in range(9)]
                tops[0] = h * self.r.uniform(0.7, 1.0)
                tops[-1] = h * self.r.uniform(0.7, 1.0)
            self.wall(cv, A, B, h, n, base, tops)
        if self.kind == "konak":  # cumba ve kat kuşağı
            for A, B, n in walls:
                cv.line3(A + np.array([0, h * 0.5, 0]) + n * 0.1, B + np.array([0, h * 0.5, 0]) + n * 0.1, WOOD_DARK, 2.2)
                L = np.linalg.norm(B - A)
                if L > 9:
                    m0 = A + (B - A) * 0.38 + np.array([0, h * 0.52, 0])
                    m1 = A + (B - A) * 0.62 + np.array([0, h * 0.52, 0])
                    box = [m0 + n * 1.2, m1 + n * 1.2, m1 + n * 1.2 + np.array([0, h * 0.4, 0]), m0 + n * 1.2 + np.array([0, h * 0.4, 0])]
                    cv.poly([m0, m0 + n * 1.2, box[3], m0 + np.array([0, h * 0.4, 0])], shade(WOOD_DARK, norm(B - A)))
                    cv.poly(box, shade(WOOD, n))
                    for k in range(3):
                        u = (k + 0.5) / 3
                        a = box[0] + (box[1] - box[0]) * (u - 0.1) + np.array([0, 0.8, 0])
                        b = box[0] + (box[1] - box[0]) * (u + 0.1) + np.array([0, 2.2, 0])
                        cv.poly([a, np.array([b[0], a[1], b[2]]), b, np.array([a[0], b[1], a[2]])], HOLE)
                    cv.line3(box[0], box[0] - n * 1.2 - np.array([0, 1.2, 0]), WOOD_DARK, 1.6)
                    cv.line3(box[1], box[1] - n * 1.2 - np.array([0, 1.2, 0]), WOOD_DARK, 1.6)
        if not self.ruin and self.roof == "gable":
            P, ww, dd, rh = self.roof_planes(cv)
            self.gables(cv, P, ww, dd, rh)
            if self.chimney:
                cx = self.wp(w * 0.5, 0, 0)
                hh = h + rh * 0.6
                tl = 2.2 if self.decay < 0.6 else 0.8
                self.box(cv, cx[0], cx[2], 0.8, 0.8, hh, hh + tl, STONE)
        elif not self.ruin and self.roof == "flat":
            q = [self.wp(-w - 0.3, h, -d - 0.3), self.wp(w + 0.3, h, -d - 0.3), self.wp(w + 0.3, h, d + 0.3), self.wp(-w - 0.3, h, d + 0.3)]
            cv.poly(q, shade(ROOF, np.array([0, 1.0, 0])))
        if self.ruin:  # içi görünen boşluk ve moloz
            for _ in range(5):
                p = self.wp(self.r.uniform(-w, w), 0, self.r.uniform(-d, d))
                self.rubble(cv, p)
            # çökmüş kiriş
            a = self.wp(-w, h * 0.8, self.r.uniform(-d, d))
            b = self.wp(w * 0.3, 0.2, self.r.uniform(-d, d))
            cv.line3(a, b, WOOD_DARK * 0.8, 2.5)
        elif self.decay >= 0.7:  # yıkılmaya yüz tutmuş: dibinde düşmüş moloz ve kiremit
            for _ in range(int(self.decay * 4)):
                side = self.r.choice((-1, 1))
                p = self.wp(self.r.uniform(-w, w), 0, side * (d + self.r.uniform(0.6, 1.6)))
                self.rubble(cv, p)
        extra = getattr(self, "extra", None)
        if extra:
            extra(self, cv)

    def box(self, cv, x, z, bw, bd, y0, y1, mat, yaw=0.0):
        c, s = math.cos(yaw), math.sin(yaw)

        def P(lx, y, lz):
            return np.array([x + lx * c - lz * s, y, z + lx * s + lz * c])
        hw, hd = bw / 2, bd / 2
        cs = [P(-hw, 0, -hd), P(hw, 0, -hd), P(hw, 0, hd), P(-hw, 0, hd)]
        ns = [np.array([0, 0, -1.0]), np.array([1.0, 0, 0]), np.array([0, 0, 1.0]), np.array([-1.0, 0, 0])]
        faces = []
        for i in range(4):
            A, B = cs[i], cs[(i + 1) % 4]
            n = ns[i]
            n = np.array([n[0] * c - n[2] * s, 0, n[0] * s + n[2] * c])
            q = [A + [0, y0, 0], B + [0, y0, 0], B + [0, y1, 0], A + [0, y1, 0]]
            if facing(q, n):
                faces.append((q, n))
        faces.sort(key=lambda t: -np.linalg.norm(np.mean(t[0], axis=0) - C))
        for q, n in faces:
            cv.poly(q, shade(mat, n))
        cv.poly([p + [0, y1, 0] for p in cs], shade(mat, np.array([0, 1.0, 0])))

    def rubble(self, cv, p):
        r = self.r
        for _ in range(4):
            q = p + np.array([r.uniform(-1, 1), 0, r.uniform(-1, 1)])
            sz = r.uniform(0.3, 0.8)
            pts = [q + np.array([math.cos(a) * sz, abs(math.sin(a * 2)) * sz * 0.5, math.sin(a) * sz]) for a in np.linspace(0, 6.28, 6)]
            cv.poly(pts, shade(STONE * r.uniform(0.6, 1.0), np.array([0, 1.0, 0])))

    def draw_lighthouse(self, cv):
        base = np.array([self.x, 0, self.z])
        hgt = self.h
        segs = 10
        for i in range(segs):
            y0, y1 = hgt * i / segs, hgt * (i + 1) / segs
            r0, r1 = 2.6 - 1.0 * i / segs, 2.6 - 1.0 * (i + 1) / segs
            # silindiri dörtgenlerle yaklaşık çiz
            left = []
            for k in range(13):
                a = math.pi * k / 12
                dvec = R * math.cos(a) * 1 + (-F * np.array([1, 0, 1])) * math.sin(a)
                dvec = norm(np.array([dvec[0], 0, dvec[2]]))
                left.append(dvec)
            for k in range(12):
                d0, d1 = left[k], left[k + 1]
                q = [base + d0 * r0 + [0, y0, 0], base + d1 * r0 + [0, y0, 0], base + d1 * r1 + [0, y1, 0], base + d0 * r1 + [0, y1, 0]]
                n = norm(d0 + d1)
                band = 0.85 if (i % 3 == 1) else 1.0
                col = shade(np.array([0.42, 0.39, 0.35]) * band, n)
                if i > 6 and k in (3, 4, 8):
                    col = HOLE * 2
                cv.poly(q, col)
        # kırık fener odası
        top = base + [0, hgt, 0]
        for k in range(6):
            a = k / 6 * math.tau
            p = top + np.array([math.cos(a) * 1.6, 0, math.sin(a) * 1.6])
            hh = 2.2 if k % 3 else 0.9
            cv.line3(p, p + [0, hh, 0], np.array([0.12, 0.10, 0.09]), 1.6)
        cv.line3(top + [-1.8, 2.2, 0], top + [1.2, 2.4, 0.5], np.array([0.12, 0.10, 0.09]), 1.4)
        cv.line3(top + [-1.9, 0, -1.9], top + [1.9, 0, 1.9], np.array([0.15, 0.12, 0.1]), 2.4)


def convex_hull(points):
    pts = sorted(set((round(x, 1), round(y, 1)) for x, y in points))
    if len(pts) < 3:
        return pts

    def cross(o, a, b):
        return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])
    lower, upper = [], []
    for p in pts:
        while len(lower) >= 2 and cross(lower[-2], lower[-1], p) <= 0:
            lower.pop()
        lower.append(p)
    for p in reversed(pts):
        while len(upper) >= 2 and cross(upper[-2], upper[-1], p) <= 0:
            upper.pop()
        upper.append(p)
    return lower[:-1] + upper[:-1]


# ------------------------------------------------------------------ özel ekler
def mosque_extra(b, cv):
    # kubbe
    cx = np.array([b.x, b.h, b.z])
    rad = b.w * 0.38
    pts = []
    for a in np.linspace(0, math.pi, 25):
        dvec = R * math.cos(a) + U * math.sin(a) * 0.0
        p = cx + norm(np.array([dvec[0], 0, dvec[2]])) * rad * math.cos(0) * math.cos(a) * 0 + R * rad * math.cos(a) + np.array([0, rad * 0.95 * math.sin(a), 0])
        pts.append(p)
    pts += [cx + R * -rad, cx + R * rad]
    p2 = [proj2(p) for p in pts[:-2]]
    dist = np.linalg.norm(cx - C)
    cv.d.polygon(p2, fill=rgb(fogc(shade(np.array([0.30, 0.30, 0.31]), norm(-F + LIGHT)), dist)))
    # kubbede çatlak
    a = proj2(cx + np.array([0, rad * 0.95, 0]))
    bb = proj2(cx + R * rad * 0.5 + np.array([0, rad * 0.3, 0]))
    cv.d.line([a, ((a[0] + bb[0]) / 2 + 6, (a[1] + bb[1]) / 2), bb], fill=rgb(HOLE), width=2 * S)
    cv.d.line([a, (a[0], a[1] - 9 * S)], fill=rgb(fogc(np.array([0.35, 0.28, 0.12]), dist)), width=2 * S)
    # yarım minare
    mx, mz = b.x + b.w / 2 + 1.6, b.z - b.d / 2 + 1.2
    mh = 15.0
    b.box(cv, mx, mz, 1.6, 1.6, 0, mh, np.array([0.40, 0.38, 0.35]))
    b.box(cv, mx, mz, 2.4, 2.4, mh * 0.62, mh * 0.66, np.array([0.36, 0.34, 0.31]))
    # kırık tepe: sivri parçalar
    top = np.array([mx, mh, mz])
    for dx, dy in ((-0.6, 1.2), (0.1, 2.0), (0.6, 0.8)):
        cv.poly([top + [-0.8, 0, 0], top + [dx, dy, 0], top + [0.8, 0, 0]], shade(np.array([0.38, 0.36, 0.33]), -F))
    # düşmüş külah parçaları
    for k in range(4):
        p = np.array([mx + 3 + k * 0.9, 0.2, mz - 1 + (k % 2)])
        b.rubble(cv, p)


def bath_extra(b, cv):
    cx = np.array([b.x, b.h, b.z])
    rad = min(b.w, b.d) * 0.4
    pts = [cx + R * rad * math.cos(a) + np.array([0, rad * 0.7 * math.sin(a), 0]) for a in np.linspace(0, math.pi, 21)]
    dist = np.linalg.norm(cx - C)
    cv.d.polygon([proj2(p) for p in pts], fill=rgb(fogc(shade(np.array([0.33, 0.32, 0.31]), norm(-F + LIGHT)), dist)))
    # çöken kubbe yarığı
    hole = [cx + R * rad * 0.1 + [0, rad * 0.55, 0], cx + R * rad * 0.55 + [0, rad * 0.42, 0], cx + R * rad * 0.45 + [0, rad * 0.2, 0], cx + R * rad * 0.05 + [0, rad * 0.3, 0]]
    cv.d.polygon([proj2(p) for p in hole], fill=rgb(HOLE))
    for k in range(5):  # kubbe ışık gözleri
        a = 0.4 + k * 0.55
        p = cx + R * rad * 0.8 * math.cos(a) + np.array([0, rad * 0.6 * math.sin(a), 0])
        x, y = proj2(p)
        cv.d.ellipse([x - 3 * S, y - 2 * S, x + 3 * S, y + 2 * S], fill=rgb(HOLE * 3))


def mill_extra(b, cv):
    # su çarkı: bina ile dere arasında
    c0 = b.wp(b.w / 2 + 0.8, 2.6, 0)
    rad = 3.0
    ax = norm(b.wp(1, 0, 0) - b.wp(0, 0, 0))
    up = np.array([0, 1.0, 0])
    tang = norm(np.cross(ax, up))
    rim = [c0 + up * rad * math.cos(a) + tang * rad * math.sin(a) for a in np.linspace(0, math.tau, 33)]
    dist = np.linalg.norm(c0 - C)
    col = fogc(WOOD_DARK * 0.9, dist)
    cv.d.line([proj2(p) for p in rim], fill=rgb(col), width=3 * S)
    rim2 = [p * 0.0 + c0 + (p - c0) * 0.8 for p in rim]
    cv.d.line([proj2(p) for p in rim2], fill=rgb(col), width=S)
    for k in range(0, 32, 4):
        if k in (8, 12):
            continue  # kırık kanatlar
        cv.d.line([proj2(c0), proj2(rim[k])], fill=rgb(col), width=2 * S)
        cv.d.line([proj2(rim[k]), proj2(rim[k] + ax * 1.0)], fill=rgb(col), width=2 * S)
    # sarkan kırık kanat
    cv.line3(rim[10], rim[10] + np.array([0.3, -1.9, 0.2]), WOOD_DARK, 1.6)


def tannery_extra(b, cv):
    for k in range(4):
        p = b.wp(-b.w / 2 + 1 + k * 2.2, 0, b.d / 2 + 3.5)
        cv.line3(p + [-0.8, 0, 0], p + [-0.8, 2.6, 0], WOOD_DARK, 1.2)
        cv.line3(p + [0.8, 0, 0], p + [0.8, 2.6, 0], WOOD_DARK, 1.2)
        cv.line3(p + [-0.9, 2.5, 0], p + [0.9, 2.5, 0], WOOD_DARK, 1.2)
        if k != 2:
            cv.poly([p + [-0.6, 2.4, 0], p + [0.6, 2.4, 0], p + [0.5, 1.0, 0.1], p + [-0.5, 1.2, 0.1]], shade(np.array([0.35, 0.25, 0.17]), -F))


def gendarme_extra(b, cv):
    p = b.wp(-b.w / 2 - 1.5, 0, -b.d / 2 - 1.5)
    cv.line3(p, p + [0.4, 7.0, 0], np.array([0.15, 0.13, 0.11]), 1.5)
    top = p + [0.4, 7.0, 0]
    cv.line3(top, top + [1.8, -2.4, 0.3], np.array([0.15, 0.13, 0.11]), 1.3)  # kırık sırık
    cv.poly([top + [0.1, -0.2, 0], top + [1.8, -0.9, 0.1], top + [1.6, -2.2, 0.1], top + [0.2, -1.6, 0]], np.array([0.38, 0.12, 0.09]))


def post_extra(b, cv):
    pts = [b.wp(b.w / 2 + 2, 0, 0), b.wp(b.w / 2 + 12, 0, 6), b.wp(b.w / 2 + 22, 0, 14)]
    tops = []
    for i, p in enumerate(pts):
        lean = np.array([0.8 * i, 0, 0.3 * i])
        tp = p + [0, 7.5, 0] + lean
        cv.line3(p, tp, np.array([0.13, 0.11, 0.09]), 1.4)
        cv.line3(tp + [-1, -0.3, 0], tp + [1, 0.2, 0], np.array([0.13, 0.11, 0.09]), 1.2)
        tops.append(tp)
    for a, c in zip(tops[:-1], tops[1:]):
        mid = (a + c) / 2 - [0, 1.6, 0]
        cv.d.line([proj2(a), proj2(mid), proj2(c)], fill=rgb(fogc(np.array([0.09, 0.08, 0.07]), 80)), width=1)
    # kopuk tel sarkıyor
    cv.d.line([proj2(tops[-1]), proj2(tops[-1] + [2, -6, 1])], fill=rgb(np.array([0.09, 0.08, 0.07])), width=1)


def kahve_extra(b, cv):
    # çökmüş sundurma
    A = b.wp(-b.w / 2, 2.8, -b.d / 2)
    B = b.wp(b.w / 2, 2.8, -b.d / 2)
    n = norm(b.wp(0, 0, -1) - b.wp(0, 0, 0))
    q = [A, B, B + n * 2.6 - [0, 2.3, 0], A + n * 2.6 - [0, 0.9, 0]]
    cv.poly(q, shade(np.array([0.24, 0.20, 0.16]), norm(n + [0, 1.4, 0])))
    for k in range(1, 6):
        u = k / 6
        cv.line3(A + (B - A) * u, q[3] + (q[2] - q[3]) * u, np.array([0.12, 0.1, 0.08]), 0.7)
    cv.line3(A + n * 2.6 - [0, 2.8, 0], A + n * 2.6 - [0, 0.9, 0], WOOD_DARK, 1.4)
    # devrik masa/sandalye
    for k in range(3):
        p = b.wp(-b.w / 2 + 1.5 + k * 2.2, 0, -b.d / 2 - 4)
        cv.line3(p, p + [0.6, 0.8, 0.2], WOOD_DARK, 1.2)
        cv.line3(p + [0.8, 0, 0], p + [0.2, 0.8, 0.3], WOOD_DARK, 1.2)


def han_extra(b, cv):
    # avlu kanatları (U plan)
    for side in (-1, 1):
        x = b.wp(side * (b.w / 2 - 2), 0, -b.d / 2 - 4)
        wing = Building("", x[0], x[2], 4, 8, b.h * 0.8, math.degrees(b.yaw), b.mat, "gable", 0.8, ruin=(side == 1))
        wing.draw(cv)
    # avlu kapısı kemeri (yıkık)
    g = b.wp(0, 0, -b.d / 2 - 8)
    cv.line3(g + [-1.6, 0, 0], g + [-1.6, 4, 0], STONE * 0.8, 3)
    cv.line3(g + [1.6, 0, 0], g + [1.6, 2.2, 0], STONE * 0.8, 3)
    # kuyu
    w0 = b.wp(0, 0, -b.d / 2 - 4)
    b.box(cv, w0[0], w0[2], 1.4, 1.4, 0, 0.9, STONE)


def pier_draw(cv):
    # çürük iskele: kıyıdan göle uzanır, ortasında kopuk açıklık
    start = np.array([shore_x(np.array([34.0]))[0] - 2, 0, 34.0])
    end = np.array([58.0, 0, 30.0])
    dirv = norm(end - start)
    side = norm(np.cross(dirv, np.array([0, 1.0, 0])))
    L = np.linalg.norm(end - start)
    n = int(L / 0.7)
    for i in range(n):
        u = i / n
        if 0.42 < u < 0.52:
            continue
        p = start + dirv * L * u + [0, 0.9, 0]
        sag = 0.3 * math.sin(u * 7)
        a = p - side * 1.4 + [0, -sag * 0.3, 0]
        b = p + side * 1.4 + [0, sag * 0.2, 0]
        q = [a, b, b + dirv * 0.55, a + dirv * 0.55]
        cv.poly(q, shade(WOOD * (0.8 + 0.3 * ((i * 7) % 3) / 3), np.array([0, 1.0, 0])))
    for i in range(0, n, 5):
        p = start + dirv * L * i / n
        for s_ in (-1, 1):
            q = p + side * 1.4 * s_
            cv.line3(q - [0, 1.6, 0], q + [0, 1.2, 0], WOOD_DARK * 0.8, 1.6)
    # batık kayık
    bp = start + dirv * L * 0.47 + side * 3.5
    hull = [bp + dirv * -2.5 + [0, 0.2, 0], bp + dirv * 2.5 + [0, 0.5, 0], bp + dirv * 1.8 + side * 0.9, bp + dirv * -1.8 + side * 0.9 + [0, -0.1, 0]]
    cv.poly(hull, shade(WOOD_DARK, np.array([0, 1.0, 0])))
    return start, end


def graves(cv, x0, z0):
    r = random.Random(7)
    for i in range(26):
        x = x0 + r.uniform(-9, 9)
        z = z0 + r.uniform(-7, 9)
        tilt = r.uniform(-0.6, 0.6)
        h = r.uniform(0.9, 1.6)
        p = np.array([x, 0, z])
        q = [p + [-0.35, 0, 0], p + [0.35, 0, 0], p + [0.35 + tilt, h, 0], p + [-0.35 + tilt, h, 0]]
        cv.poly(q, shade(np.array([0.45, 0.43, 0.40]) * r.uniform(0.6, 1.0), -F))
        if r.random() < 0.4:  # sarıklı mezar taşı başlığı
            t = q[2] * 0.5 + q[3] * 0.5
            x2, y2 = proj2(t)
            cv.d.ellipse([x2 - 3 * S, y2 - 3 * S, x2 + 3 * S, y2 + 1 * S], fill=rgb(fogc(np.array([0.4, 0.38, 0.35]), 120)))


def dead_tree(cv, base, height, seed):
    r = random.Random(seed)
    bx, by, z = project(base)
    tx, ty, _ = project(base + [0, height, 0])
    px_h = by - ty
    dist = np.linalg.norm(base - C)
    col = rgb(fogc(np.array([0.055, 0.045, 0.04]), dist))

    def branch(x, y, ang, ln, wdt, depth):
        x2 = x + math.cos(ang) * ln
        y2 = y - math.sin(ang) * ln
        cv.d.line([(x, y), (x2, y2)], fill=col, width=max(1, int(wdt)))
        if depth == 0 or ln < 3:
            return
        for _ in range(r.choice((2, 2, 3))):
            branch(x2, y2, ang + r.uniform(-0.75, 0.75), ln * r.uniform(0.55, 0.75), wdt * 0.62, depth - 1)
    branch(bx, by, math.pi / 2 + r.uniform(-0.15, 0.15), px_h * 0.45, max(2, px_h * 0.06), 5)


def pine(cv, base, height, seed):
    """Koyu çam silueti; aya bakan kenarı turuncu ışık alır."""
    r = random.Random(seed)
    dist = np.linalg.norm(base - C)
    bx, by, _ = project(base)
    tx, ty, _ = project(base + [0, height, 0])
    ph = by - ty
    if ph < 2:
        return
    # katmanlı hava perspektifi: uzak sıralar sise karışır, yakınlar siyaha yakın
    f = min(1.0, max(0.0, (dist - 110) / 260.0)) ** 0.8
    mist = np.array([0.17, 0.155, 0.15])
    dark = rgb(np.array([0.02, 0.028, 0.025]) * r.uniform(0.8, 1.2) * (1 - f) + mist * f)
    rim = rgb(np.array([0.50, 0.24, 0.10]) * (1 - f * 0.7) + mist * f * 0.7)
    tiers = 5
    cv.d.line([(bx, by), (bx, ty + ph * 0.3)], fill=dark, width=max(1, int(ph * 0.04)))
    for i in range(tiers):
        f = i / tiers
        yb = by - ph * (0.15 + f * 0.78)
        yt = yb - ph * 0.32
        hw = ph * 0.30 * (1 - f * 0.8) * r.uniform(0.85, 1.1)
        jag = [(bx - hw, yb), (bx - hw * 0.5, yb - ph * 0.04), (bx, yt), (bx + hw * 0.5, yb - ph * 0.05), (bx + hw, yb)]
        cv.d.polygon(jag, fill=dark)
        cv.d.line([(bx, yt), (bx + hw * 0.5, yb - ph * 0.05), (bx + hw, yb)], fill=rim, width=max(1, int(S * 0.8)))


def crow(cv, x, y, s=1.0):
    k = 5 * S * s
    cv.d.line([(x - k, y - k * 0.4), (x, y), (x + k, y - k * 0.5)], fill=(8, 7, 7, 255), width=max(1, int(1.5 * S * s)))


# ------------------------------------------------------------------ yerleşim
NAMED = [
    # name, x, z, w, d, h, yaw, mat, decay, kind, lit, chimney
    ("AĞA KONAĞI", -32, 72, 15, 10, 9.5, 8, "plaster", 0.7, "konak", True, True),
    ("MUHTARLIK", -6, 54, 9, 7, 6, -6, "stone", 0.5, "house", False, True),
    ("JANDARMA KARAKOLU", -46, 40, 10, 7, 5.5, 4, "stone", 0.6, "gendarme", False, False),
    ("CAMİ", -10, 86, 11, 11, 6.5, 0, "stone", 0.3, "mosque", False, False),
    ("MEKTEP", -52, 62, 11, 6, 5, -10, "wood", 0.8, "house", False, False),
    ("HAN", -30, 28, 16, 8, 6, 3, "stone", 0.7, "han", False, True),
    ("KAHVEHANE", 2, 30, 8, 6, 4.5, -4, "wood", 0.6, "kahve", True, True),
    ("FIRIN", -12, 14, 6, 5, 4, 10, "stone", 0.5, "house", False, True),
    ("DEMİRCİ", -38, 8, 7, 6, 4, -8, "stone", 0.9, "house", False, True),
    ("SU DEĞİRMENİ", 4, 70, 7, 6, 6, 30, "wood", 0.7, "mill", False, False),
    ("BALIKÇI BARAKASI", 22, 20, 6, 5, 3.5, -15, "wood", 0.8, "house", False, False),
    ("KAYIKHANE", 21, 47, 8, 6, 4, 20, "wood", 0.9, "house", False, False),
    ("İSKELE AMBARI", 50, 31, 6, 5, 3.5, -8, "wood", 0.8, "house", False, False),
    ("GÖL FENERİ", 34, 92, 4, 4, 17, 0, "stone", 0.5, "lighthouse", False, False),
    ("TABAKHANE", -62, 24, 9, 6, 4, 6, "wood", 0.8, "tannery", False, False),
    ("AKTAR", -22, 46, 6, 5, 4.5, -3, "wood", 0.5, "house", False, False),
    ("HAMAM", -48, 86, 10, 8, 4.5, 0, "stone", 0.6, "bath", False, False),
    ("DOKUMAHANE", -66, 46, 9, 6, 4.5, 12, "wood", 0.9, "house", False, False),
    ("POSTANE", 8, 10, 7, 5, 4.5, -12, "plaster", 0.6, "post", False, False),
    ("MEZARLIK BEKÇİSİ", -74, 68, 5, 4, 3.5, 15, "wood", 0.5, "house", True, True),
    ("AHIR", -2, 4, 11, 7, 5, 5, "wood", 1.0, "house", False, False),
]
EXTRAS = {"mosque": mosque_extra, "bath": bath_extra, "mill": mill_extra, "tannery": tannery_extra,
          "gendarme": gendarme_extra, "post": post_extra, "kahve": kahve_extra, "han": han_extra}


def build_world():
    objs = []
    for (name, x, z, w, d, h, yaw, mat, decay, kind, lit, chim) in NAMED:
        roof = "flat" if kind in ("mosque", "bath") else "gable"
        b = Building(name, x, z, w, d, h, yaw, mat, roof, decay, lit, kind, chimney=chim)
        if kind in EXTRAS:
            b.extra = EXTRAS[kind]
        if name == "DEMİRCİ" or name == "AHIR":
            b.decay = 1.0
        objs.append(b)
    # isimsiz harabeler
    taken = [(b.x, b.z, max(b.w, b.d) * 0.75 + 3) for b in objs] + [(-66, 85, 11), (40, 33, 8)]
    tries = 0
    count = 0
    while count < 46 and tries < 4000:
        tries += 1
        x = rng.uniform(-110, 26)
        z = rng.uniform(-2, 125)
        if is_water(np.array([x]), np.array([z]))[0] or x > shore_x(np.array([z]))[0] - 5:
            continue
        rd = min(seg_dist(np.array([x]), np.array([z]), r)[0] for r in ROADS)
        if rd < 4.5:
            continue
        w = rng.uniform(4, 7.5)
        d = rng.uniform(3.5, 6)
        if any(math.hypot(x - tx, z - tz) < tr + max(w, d) * 0.7 for tx, tz, tr in taken):
            continue
        ruin = rng.random() < 0.5
        b = Building("", x, z, w, d, rng.uniform(3, 4.8), rng.uniform(-25, 25), rng.choice(["wood", "wood", "stone"]),
                     "gable", rng.uniform(0.6, 1.0), lit=False, ruin=ruin, chimney=rng.random() < 0.3)
        b.r = random.Random(count * 31 + 5)
        objs.append(b)
        taken.append((x, z, max(w, d) * 0.7 + 2))
        count += 1
    trees = []
    for i in range(260):
        x = rng.uniform(-150, 30)
        z = rng.uniform(-5, 230)
        if x > shore_x(np.array([z]))[0] - 2:
            continue
        if any(math.hypot(x - tx, z - tz) < tr for tx, tz, tr in taken):
            continue
        trees.append((x, z, rng.uniform(6, 11), i))
    # köyün arkasında ve solunda yoğun çam ormanı (sol üstteki boşluğu doldurur)
    pines = []
    for i in range(900):
        x = rng.uniform(-190, 20)
        z = rng.uniform(95, 260)
        if x > shore_x(np.array([z]))[0] - 3:
            continue
        if any(math.hypot(x - tx, z - tz) < tr + 2 for tx, tz, tr in taken):
            continue
        pines.append((x, z, rng.uniform(9, 17), 5000 + i))
    for i in range(160):  # sol kenar boyunca
        x = rng.uniform(-170, -95)
        z = rng.uniform(10, 110)
        if any(math.hypot(x - tx, z - tz) < tr + 2 for tx, tz, tr in taken):
            continue
        pines.append((x, z, rng.uniform(8, 14), 7000 + i))
    return objs, trees, pines


# ------------------------------------------------------------------ çizim akışı
def main():
    os.makedirs(OUT, exist_ok=True)
    print("zemin...")
    ground, (mx, my), water = paint_ground()
    base = Image.fromarray((np.clip(ground, 0, 1) * 255).astype(np.uint8), "RGB").convert("RGBA")
    hd = ImageDraw.Draw(base)
    paint_hills(hd)

    cv = Canvas()
    objs, trees, pines = build_world()
    items = [(b.depth(), "b", b) for b in objs]
    items += [(np.linalg.norm(np.array([x, 0, z]) - C), "t", (x, z, h, s)) for x, z, h, s in trees]
    items += [(np.linalg.norm(np.array([x, 0, z]) - C), "p", (x, z, h, s)) for x, z, h, s in pines]
    items.append((np.linalg.norm(np.array([46, 0, 32]) - C) + 8, "pier", None))
    items.append((np.linalg.norm(np.array([-66, 0, 85]) - C) + 6, "graves", None))
    items.sort(key=lambda t: -t[0])
    print("binalar...", len(objs), "ağaç", len(trees))
    for _, kind, o in items:
        if kind == "b":
            o.draw(cv)
        elif kind == "t":
            x, z, h, s = o
            dead_tree(cv, np.array([x, 0, z]), h, s)
        elif kind == "p":
            x, z, h, s = o
            pine(cv, np.array([x, 0, z]), h, s)
        elif kind == "pier":
            pier_draw(cv)
        else:
            graves(cv, -66, 85)

    # gölgeleri zemine uygula, sonra nesne katmanı
    shadow = cv.shadow.filter(ImageFilter.GaussianBlur(6 * S))
    dark = Image.new("RGBA", (W, H), (5, 8, 10, 255))
    base = Image.composite(dark, base, shadow.point(lambda v: int(v * 0.55)))
    base.alpha_composite(cv.img)

    arr = np.asarray(base.convert("RGB")).astype(np.float64) / 255.0
    # pencere ve ay parlaması
    glow = np.asarray(cv.glow.filter(ImageFilter.GaussianBlur(14 * S))).astype(np.float64) / 255.0
    arr = arr + glow * 0.9
    bright = np.clip(arr - 0.55, 0, 1)
    bloom = np.asarray(Image.fromarray((bright * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(22 * S))).astype(np.float64) / 255.0
    arr = arr + bloom * 0.8

    ys, xs = np.mgrid[0:H, 0:W].astype(np.float64)
    # alçak sis: göl üstü ve kıyıda yerde sürünen
    mist = fbm(xs / (420 * S), ys / (60 * S) + 4, 5)
    band = np.exp(-((ys / H - 0.30) / 0.14) ** 2)
    mist_a = np.clip((mist - 0.45) * 1.8, 0, 1) * band * 0.30
    mist_col = np.array([0.30, 0.27, 0.25]) + 0.25 * np.exp(-np.hypot(xs - mx, ys - my) / (700 * S))[..., None] * np.array([0.6, 0.3, 0.1])
    arr = arr * (1 - mist_a[..., None]) + mist_col * mist_a[..., None]

    # renk derecelendirme: gölgeler camgöbeği, ışıklar turuncu
    lum = arr.mean(-1, keepdims=True)
    arr = arr + (1 - lum) * np.array([-0.012, 0.004, 0.012]) + lum * np.array([0.03, 0.0, -0.03])
    arr = np.clip(arr, 0, 1) ** 1.05
    # vinyet
    vx = (xs / W - 0.5) * 1.15
    vy = (ys / H - 0.5)
    vig = np.clip(1 - (vx * vx + vy * vy) * 0.95, 0.45, 1)[..., None]
    arr = arr * vig

    img = Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGB")
    # yağmur
    rain = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    rd_ = ImageDraw.Draw(rain)
    for _ in range(2600):
        x = rng.uniform(-100, W)
        y = rng.uniform(-100, H)
        L = rng.uniform(18, 42) * S
        rd_.line([(x, y), (x + L * 0.18, y + L)], fill=(190, 190, 200, rng.randint(14, 34)), width=1)
    img = img.convert("RGBA")
    img.alpha_composite(rain)
    # kargalar
    cd = ImageDraw.Draw(img)
    cv2 = Canvas()
    cv2.d = cd
    for _ in range(14):
        crow(cv2, mx + rng.uniform(-420, 260) * S, my + rng.uniform(-130, 160) * S, rng.uniform(0.6, 1.2))

    img = img.convert("RGB").resize((W0, H0), Image.LANCZOS)
    # film greni
    g = np_rng.normal(0, 7, (H0, W0, 1))
    a = np.asarray(img).astype(np.float64) + g
    img = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
    img = img.filter(ImageFilter.UnsharpMask(radius=1.2, percent=60, threshold=2))
    img.save(os.path.join(OUT, "yikikkoy_map_clean.jpg"), quality=92)

    # tabelalar
    labels = []
    for b in objs:
        if not b.name:
            continue
        x, y, _ = project(b.top())
        labels.append([b.name, x / S, y / S, b])
    labeled = draw_labels(img.copy(), labels)
    labeled.save(os.path.join(OUT, "yikikkoy_map.jpg"), quality=92)
    meta = [{"name": n, "left": round(x / W0 * 100, 1), "top": round(y / H0 * 100, 1)} for n, x, y, _ in labels]
    with open(os.path.join(OUT, "yikikkoy_buildings.json"), "w", encoding="utf-8") as f:
        json.dump(meta, f, ensure_ascii=False, indent=1)
    print("bitti:", OUT)


def draw_labels(img, labels):
    d = ImageDraw.Draw(img, "RGBA")
    font = ImageFont.truetype("C:/Windows/Fonts/georgiab.ttf", 15)
    placed = []
    for name, x, y, b in sorted(labels, key=lambda t: t[2]):
        tw = d.textlength(name, font=font)
        bw, bh = tw + 18, 24
        bx, by = x - bw / 2, y - bh - 6
        # çakışmayı önle
        for _ in range(12):
            hit = [p for p in placed if not (bx + bw < p[0] or bx > p[2] or by + bh < p[1] or by > p[3])]
            if not hit:
                break
            by = min(p[1] for p in hit) - bh - 4
        bx = max(6, min(W0 - bw - 6, bx))
        by = max(6, by)
        placed.append((bx, by, bx + bw, by + bh))
        # direk
        d.line([(x, by + bh), (x, y + 4)], fill=(40, 30, 22, 230), width=2)
        # yıpranmış tahta
        tilt = (hash(name) % 5 - 2) * 0.6
        poly = [(bx, by + tilt), (bx + bw, by - tilt), (bx + bw, by + bh - tilt), (bx, by + bh + tilt)]
        d.polygon(poly, fill=(118, 92, 62, 240), outline=(35, 26, 18, 255))
        d.line([(bx + 3, by + bh / 2 + tilt * 0.5), (bx + bw - 3, by + bh / 2 - tilt * 0.5)], fill=(95, 72, 48, 160), width=1)
        for k in range(3):
            sx = bx + 6 + (hash(name + str(k)) % int(max(1, bw - 12)))
            d.line([(sx, by + 3), (sx + 5, by + bh - 4)], fill=(80, 60, 40, 120), width=1)
        tx = bx + bw / 2
        d.text((tx, by + bh / 2 + 1), name, font=font, fill=(32, 22, 14, 255), anchor="mm")
        d.text((tx - 0.6, by + bh / 2), name, font=font, fill=(222, 196, 150, 70), anchor="mm")
    # başlık kartuşu
    tf = ImageFont.truetype("C:/Windows/Fonts/georgiab.ttf", 30)
    sf = ImageFont.truetype("C:/Windows/Fonts/georgiai.ttf", 14)
    d.rectangle([24, 22, 300, 92], fill=(26, 20, 16, 215), outline=(150, 112, 70, 255), width=2)
    d.rectangle([30, 28, 294, 86], outline=(90, 66, 42, 255), width=1)
    d.text((162, 50), "YIKIKKÖY", font=tf, fill=(226, 170, 104), anchor="mm")
    d.text((162, 76), "Göl kıyısındaki terk edilmiş köy — 1887", font=sf, fill=(180, 160, 130), anchor="mm")
    return img


if __name__ == "__main__":
    main()
