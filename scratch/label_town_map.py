"""Yıkıkköy haritasına 21 bina tabelasını ve başlık kartuşunu basar, koordinat JSON'unu yazar.

Çıktılar (wwwroot/images/towns/yikikkoy/):
  yikikkoy_map_clean.jpg  1920x1080 temiz noir harita
  yikikkoy_map.jpg        21 yıpranmış ahşap tabelalı harita
  yikikkoy_buildings.json 21 binanın % (left, top) konumları

Kullanım:
    python scratch/label_town_map.py [kaynak_gorsel]
"""
import json
import os
import sys
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT_DIR = os.path.join(ROOT, "wwwroot", "images", "towns", "yikikkoy")
DEFAULT_SRC = os.path.join(OUT_DIR, "yikikkoy_map_clean.jpg")
W0, H0 = 1920, 1080

# (bina adı, bina merkezi left%, bina merkezi top%, tabela merkez left%, tabela merkez top%)
BUILDINGS = [
    ("MEZARLIK BEKÇİSİ",      13.5, 16.5, 13.0, 10.8),
    ("CAMİ",                  25.0, 20.5, 24.0, 10.6),
    ("AĞA KONAĞI",            44.5, 25.5, 44.5, 15.6),
    ("MEKTEP",                57.5, 33.5, 57.5, 25.4),
    ("GÖL FENERİ",            67.2, 20.5, 67.2,  8.0),
    ("İSKELE AMBARI",         85.5, 34.0, 85.5, 26.8),
    ("KAYIKHANE",             80.5, 52.5, 80.5, 45.0),
    ("BALIKÇI BARAKASI",      93.8, 55.5, 92.4, 47.0),
    ("SU DEĞİRMENİ",          89.0, 76.0, 89.0, 67.2),
    ("HAMAM",                 65.5, 63.0, 65.5, 53.6),
    ("HAN",                   58.5, 49.0, 58.5, 38.6),
    ("JANDARMA KARAKOLU",     48.0, 44.0, 48.0, 36.8),
    ("KAHVEHANE",             37.2, 41.0, 37.2, 31.2),
    ("POSTANE / TELGRAFHANE", 22.0, 36.5, 22.0, 30.6),
    ("AHIR",                  10.5, 40.5, 10.5, 31.6),
    ("AKTAR",                 30.2, 56.5, 30.2, 48.0),
    ("DEMİRCİ",               23.5, 61.5, 23.5, 52.0),
    ("FIRIN",                 17.0, 66.0, 16.2, 56.8),
    ("DOKUMAHANE",             7.5, 73.0,  7.8, 61.2),
    ("TABAKHANE",             41.5, 66.5, 41.5, 58.0),
    ("MUHTARLIK",             50.5, 83.5, 50.5, 72.6),
]


def load_font(name, size):
    for p in (f"C:/Windows/Fonts/{name}", "/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf"):
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def draw_signboard(img, name, bx_pct, by_pct, lx_pct, ly_pct, font):
    bx, by = bx_pct / 100.0 * W0, by_pct / 100.0 * H0
    lx, ly = lx_pct / 100.0 * W0, ly_pct / 100.0 * H0

    tmp = ImageDraw.Draw(img)
    tw = tmp.textlength(name, font=font)
    pw, ph = tw + 22, 27
    x0, y0 = lx - pw / 2.0, ly - ph / 2.0
    x1, y1 = x0 + pw, y0 + ph

    # Ekran kenarlarından taşma kontrolü
    dx = max(10 - x0, 0) + min(W0 - 10 - x1, 0)
    dy = max(10 - y0, 0) + min(H0 - 10 - y1, 0)
    x0, x1 = x0 + dx, x1 + dx
    y0, y1 = y0 + dy, y1 + dy
    cx, cy = (x0 + x1) / 2.0, (y0 + y1) / 2.0

    # Gölge katmanı (haritaya otursun)
    shadow = Image.new("RGBA", img.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(shadow)
    sd.line([(cx, y1 - 2), (bx, by - 12)], fill=(6, 9, 10, 200), width=4)
    sd.rounded_rectangle([x0 - 3, y0 - 2, x1 + 4, y1 + 5], radius=4, fill=(4, 7, 8, 205))
    shadow = shadow.filter(ImageFilter.GaussianBlur(3.5))
    img.alpha_composite(shadow)

    # Tabela katmanı (Sisören/noir koyu yıpranmış meşe ve soluk pirinç çerçeve)
    board = Image.new("RGBA", img.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(board)
    # Ahşap destek çubuğu
    d.line([(cx, y1 - 1), (bx, by - 12)], fill=(38, 32, 25, 220), width=2)

    tilt = ((sum(ord(c) for c in name) % 5) - 2) * 0.45
    poly = [
        (x0, y0 + tilt),
        (x1, y0 - tilt),
        (x1, y1 - tilt),
        (x0, y1 + tilt),
    ]
    d.polygon(poly, fill=(26, 28, 27, 232), outline=(122, 96, 64, 240))
    # İç ince çerçeve ve ahşap damar çizgisi
    inner = [
        (x0 + 2.5, y0 + 2.5 + tilt),
        (x1 - 2.5, y0 + 2.5 - tilt),
        (x1 - 2.5, y1 - 2.5 - tilt),
        (x0 + 2.5, y1 - 2.5 + tilt),
    ]
    d.polygon(inner, outline=(66, 56, 42, 165))
    d.line([(x0 + 6, cy + tilt * 0.4), (x1 - 6, cy - tilt * 0.4)], fill=(45, 42, 36, 120), width=1)

    # Çiviler
    for nx, ny in [(x0 + 5, y0 + 5 + tilt), (x1 - 5, y0 + 5 - tilt), (x0 + 5, y1 - 5 + tilt), (x1 - 5, y1 - 5 - tilt)]:
        d.ellipse([nx - 1.3, ny - 1.3, nx + 1.3, ny + 1.3], fill=(90, 74, 52, 220))

    # Yazı (hafif sıcak fildişi — okunaklı ama atmosferi bozmaz)
    d.text((cx + 1, cy + 1), name, font=font, fill=(8, 8, 8, 220), anchor="mm")
    d.text((cx, cy), name, font=font, fill=(224, 206, 174, 245), anchor="mm")
    img.alpha_composite(board)


def draw_cartouche(img):
    tf = load_font("georgiab.ttf", 26)
    sf = load_font("georgiai.ttf", 13)
    ov = Image.new("RGBA", img.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(ov)
    d.rounded_rectangle([20, 18, 284, 82], radius=4, fill=(14, 18, 20, 215), outline=(146, 102, 58, 245), width=2)
    d.rounded_rectangle([25, 23, 279, 77], radius=2, outline=(74, 56, 38, 200), width=1)
    d.text((152, 42), "YIKIKKÖY", font=tf, fill=(230, 168, 102, 250), anchor="mm")
    d.text((152, 65), "Göl kıyısındaki terk edilmiş köy — 1887", font=sf, fill=(176, 166, 146, 235), anchor="mm")
    img.alpha_composite(ov)


def main():
    src = sys.argv[1] if len(sys.argv) > 1 else DEFAULT_SRC
    if not os.path.exists(src):
        sys.exit(f"Kaynak görsel bulunamadı: {src}")
    os.makedirs(OUT_DIR, exist_ok=True)

    clean = Image.open(src).convert("RGB")
    if clean.size != (W0, H0):
        clean = clean.resize((W0, H0), Image.LANCZOS)

    clean_path = os.path.join(OUT_DIR, "yikikkoy_map_clean.jpg")
    clean.save(clean_path, quality=94)

    labeled = clean.convert("RGBA")
    font = load_font("georgiab.ttf", 14)
    for name, bx, by, lx, ly in BUILDINGS:
        draw_signboard(labeled, name, bx, by, lx, ly, font)
    draw_cartouche(labeled)

    map_path = os.path.join(OUT_DIR, "yikikkoy_map.jpg")
    labeled.convert("RGB").save(map_path, quality=94)

    meta = [{"name": name, "left": round(bx, 1), "top": round(by, 1)} for name, bx, by, _, _ in BUILDINGS]
    json_path = os.path.join(OUT_DIR, "yikikkoy_buildings.json")
    with open(json_path, "w", encoding="utf-8") as f:
        json.dump(meta, f, ensure_ascii=False, indent=1)

    print(f"Kaydedildi: {clean_path}, {map_path}, {json_path} ({len(meta)} bina)")


if __name__ == "__main__":
    main()
