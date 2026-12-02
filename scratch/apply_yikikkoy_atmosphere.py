"""Kanlı ay ışığını ve ıslak kırmızı yansımaları köyün geri kalanını bozmadan kasabaya yayar:
- Ay diski, ufuk halesi ve göldeki büyük yansıma: derin kan kızılı.
- Köydeki ıslak çatılar, kırık kiremit sırtları, taş kubbeler, iskele, dere suyu ve ıslak parke taşları:
  aya bakan kenarlarda gerçekçi kırmızı ay ışığı yansımaları ve parıltılar.
- Genel atmosfer: orijinal renk dengesini bozmadan daha karanlık, sisli, terk edilmiş ve tekinsiz gece havası.
"""
import os
import numpy as np
from PIL import Image, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_DIR = os.path.join(ROOT, "wwwroot", "images", "towns", "yikikkoy")
SRC_BASE = os.path.join(OUT_DIR, "aday_1_base.png")
DST_ADAY = os.path.join(OUT_DIR, "aday_1.png")


def blur2d(a, radius):
    im = Image.fromarray((np.clip(a, 0.0, 1.0) * 255).astype(np.uint8), "L")
    return np.asarray(im.filter(ImageFilter.GaussianBlur(radius)), dtype=np.float32) / 255.0


def fbm_noise(h, w, seed=1887):
    rng = np.random.default_rng(seed)
    acc = np.zeros((h, w), dtype=np.float32)
    amp, tot = 0.55, 0.0
    for scale in (56, 28, 14, 7):
        gh, gw = max(4, h // scale), max(4, w // scale)
        grid = rng.random((gh, gw), dtype=np.float32)
        up = np.asarray(
            Image.fromarray((grid * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC),
            dtype=np.float32,
        ) / 255.0
        acc += up * amp
        tot += amp
        amp *= 0.55
    return np.clip(acc / tot, 0.0, 1.0)


def apply_blood_moon_village(src_path, dst_path):
    img = Image.open(src_path).convert("RGB")
    arr = np.asarray(img, dtype=np.float32) / 255.0
    h, w, _ = arr.shape

    r, g, b = arr[..., 0], arr[..., 1], arr[..., 2]
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    ys, xs = np.mgrid[0:h, 0:w].astype(np.float32)
    yn, xn = ys / h, xs / w

    mx, my = 0.795, 0.085
    vx_m = mx - xn
    vy_m = my - yn
    dist_m = np.hypot(vx_m * 1.4, vy_m) + 1e-5
    dir_x = (vx_m * 1.4) / dist_m
    dir_y = vy_m / dist_m

    # --- 1) Kanlı Ay + Göl Yansıması ---
    moon_zone = np.exp(-(((xn - 0.795) / 0.14) ** 2 + ((yn - 0.08) / 0.12) ** 2))
    refl_zone = np.exp(-(((xn - 0.805) / 0.11) ** 2 + ((yn - 0.28) / 0.17) ** 2))
    spatial_moon = np.clip(np.maximum(moon_zone, refl_zone * 0.92), 0.0, 1.0)

    warmth = np.clip((r - b) * 3.2, 0.0, 1.0)
    disc_mask = np.clip((r - 0.35) * 2.5, 0.0, 1.0) * np.exp(
        -(((xn - 0.795) / 0.065) ** 2 + ((yn - 0.075) / 0.095) ** 2)
    )
    moon_mask = np.clip(np.maximum(disc_mask * 1.2, spatial_moon * warmth * np.clip(lum * 3.0, 0.0, 1.0)), 0.0, 1.0)
    moon_mask = np.clip(moon_mask * 0.75 + blur2d(moon_mask, 2.5) * 0.25, 0.0, 1.0)

    crimson_moon = np.stack([
        np.clip(r * 1.15 + 0.04, 0.0, 1.0),
        np.clip(g * 0.48, 0.0, 1.0),
        np.clip(b * 0.38, 0.0, 1.0),
    ], axis=-1)
    out = arr * (1.0 - moon_mask[..., None]) + crimson_moon * moon_mask[..., None]

    # --- 2) Köydeki Gaz Lambası Pencerelerini Koru (köy içindeki sıcak küçük pencereler) ---
    lamp_mask = np.clip((r - b - 0.08) * 5.0, 0.0, 1.0) * (1.0 - spatial_moon)
    lamp_mask = np.clip(lamp_mask + blur2d(lamp_mask, 3.0) * 0.5, 0.0, 1.0)

    # --- 3) Kasabaya Yayılan Kanlı Ay Yansımaları (ıslak çatılar, dere, parke, saçaklar) ---
    l_fine = blur2d(lum, 1.4)
    l_med = blur2d(lum, 4.5)
    gy_f, gx_f = np.gradient(l_fine)
    gy_m, gx_m = np.gradient(l_med)

    # Ay yönüne bakan eğimler ve keskin ıslak sırtlar
    facing = np.clip(0.45 - (gx_f * dir_x + gy_f * dir_y) * 24.0 - (gx_m * dir_x + gy_m * dir_y) * 18.0, 0.0, 1.0)
    # Islak yüzey parıltısı: yerel çevresinden daha parlak olan sırt/parke/su pırıltıları
    ridge_glint = np.clip((lum - blur2d(lum, 9.0)) * 7.5, 0.0, 1.0)
    wet_surface = np.clip((lum - 0.13) / 0.22, 0.0, 1.0) ** 1.25

    # Sağ kıyı/dere ve çatı üstleri daha güçlü, derin sol/alt köşeler hafifçe sönümlenen yansıma alır
    reach = np.clip(0.42 + xn * 0.62 - yn * 0.08, 0.32, 1.0)
    # Dere suyundaki yansımaları biraz güçlendir (sağ alt dere bandı)
    stream_zone = np.exp(-(((xn - 0.80) / 0.15) ** 2 + ((yn - 0.72) / 0.24) ** 2))
    glint_mask = np.clip(
        (facing * 0.55 + ridge_glint * 0.65) * wet_surface * reach * 0.85
        + stream_zone * wet_surface * 0.50,
        0.0,
        0.92,
    )
    glint_mask *= (1.0 - moon_mask) * (1.0 - lamp_mask * 0.9)

    # Mevcut dokuyu ezmeden kırmızı-kan ay yansıması ekle (hem tint hem ince specular parlama)
    g_m = glint_mask[..., None]
    blood_tint = np.stack([
        np.clip(out[..., 0] * 1.62 + 0.14 * wet_surface, 0.0, 1.0),
        np.clip(out[..., 1] * 0.64 + 0.015 * wet_surface, 0.0, 1.0),
        np.clip(out[..., 2] * 0.52, 0.0, 1.0),
    ], axis=-1)
    out = out * (1.0 - g_m * 0.78) + blood_tint * (g_m * 0.78)

    # --- 4) Terkedilmiş ve Korkunç Gece Havası (tekinsiz gölgeler + hafif kanlı ufuk/kıyı sisi) ---
    # Gölge alanları biraz derinleştir (tekinsiz terk edilmişlik hissi)
    shadow_deep = np.clip((0.18 - lum) / 0.18, 0.0, 1.0)[..., None] * (1.0 - lamp_mask[..., None])
    out = out * (1.0 - shadow_deep * 0.26)

    mist1 = fbm_noise(h, w, seed=1887)
    mist2 = fbm_noise(h, w, seed=1905)
    # Dağ sırtı / göl üstünde alçak kan kızılı sis + sokaklarda çok ince tekinsiz duman
    horizon_mist = np.exp(-((yn - 0.22) / 0.14) ** 2) * np.clip((mist1 - 0.28) * 1.4, 0.0, 0.75) * 0.22
    creep_mist = np.exp(-((yn - 0.55) / 0.35) ** 2) * np.clip((mist2 - 0.42) * 1.5, 0.0, 0.65) * 0.10
    halo = np.exp(-(((xn - 0.795) / 0.24) ** 2 + ((yn - 0.085) / 0.18) ** 2))

    # Sis ufukta ve aya yaklaştıkça kan kızılı, köy içinde koyu dumanlı pus
    fog_a = np.clip(horizon_mist + creep_mist + halo * 0.14, 0.0, 0.36)[..., None]
    fog_red = np.array([0.52, 0.08, 0.05], np.float32)
    fog_dark = np.array([0.14, 0.13, 0.14], np.float32)
    fog_mix = np.clip(halo * 0.85 + horizon_mist * 2.2, 0.0, 1.0)[..., None]
    fog_col = fog_dark * (1.0 - fog_mix) + fog_red * fog_mix

    screen_fog = 1.0 - (1.0 - out) * (1.0 - fog_col * 0.70)
    out = out * (1.0 - fog_a) + (out * 0.35 + screen_fog * 0.65) * fog_a

    # Kenar karartması (korkunç noir vinyet — ayın sağ üst köşesi hariç)
    vx = (xn - 0.52) * 1.12
    vy = (yn - 0.48) * 1.12
    vig = np.clip(1.0 - (vx * vx + vy * vy) * 0.46, 0.56, 1.0)
    vig = np.maximum(vig, halo * 0.92)[..., None]
    out = np.clip(out * vig, 0.0, 1.0)

    Image.fromarray((out * 255).astype(np.uint8), "RGB").save(dst_path)
    print(f"Kanlı ay yansımaları kasabaya yayıldı -> {dst_path}")


if __name__ == "__main__":
    if not os.path.exists(SRC_BASE):
        Image.open(DST_ADAY).save(SRC_BASE)
    apply_blood_moon_village(SRC_BASE, DST_ADAY)
