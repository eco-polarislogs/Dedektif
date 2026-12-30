# Karaorman'ın ortak kasaba ekranları için tema: yikikkoy.css'ten türetilir (Yıkıkköy de Sisören'den böyle üretilmişti).
# Seçicilerde yikikkoy -> karaorman, renkler kor kızılından Karaorman morunun tonuna çevrilir (parlaklık ve doygunluk korunur).
# Kullanım: python scratch/make_karaorman_town_css.py  -> wwwroot/css/towns/karaorman/karaorman_town.css
import colorsys, os, re

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "wwwroot"))
src = open(os.path.join(ROOT, "css", "towns", "yikikkoy", "yikikkoy.css"), encoding="utf-8").read()

TARGET_HUE = 268 / 360.0   # Karaorman moru (#a78bfa ailesi)


def shift(r, g, b):
    h, l, s = colorsys.rgb_to_hls(r / 255, g / 255, b / 255)
    if s < 0.12:            # gri, siyah, beyaz: dokunma
        return r, g, b
    # kor (kırmızı-turuncu, 0-45°) tonları mora; başka tonlar da mora yaklaşır
    h = TARGET_HUE + (h - 15 / 360.0) * 0.35
    s = min(1.0, s * 0.9)
    r2, g2, b2 = colorsys.hls_to_rgb(h % 1.0, l, s)
    return round(r2 * 255), round(g2 * 255), round(b2 * 255)


def hex_sub(m):
    v = m.group(1)
    if len(v) == 3:
        v = "".join(c * 2 for c in v)
    r, g, b = int(v[0:2], 16), int(v[2:4], 16), int(v[4:6], 16)
    return "#%02x%02x%02x" % shift(r, g, b)


def rgba_sub(m):
    r, g, b = int(m.group(1)), int(m.group(2)), int(m.group(3))
    r, g, b = shift(r, g, b)
    return f"rgba({r}, {g}, {b}, {m.group(4)})"


out = re.sub(r"#([0-9a-fA-F]{6}|[0-9a-fA-F]{3})\b", hex_sub, src)
out = re.sub(r"rgba\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*,\s*([0-9.]+)\s*\)", rgba_sub, out)
out = re.sub(r"rgb\(\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\)", lambda m: "rgb(%d, %d, %d)" % shift(int(m.group(1)), int(m.group(2)), int(m.group(3))), out)
out = out.replace("/images/towns/yikikkoy/yikikkoy_map_clean.jpg", "/images/towns/karaorman/karaorman_map.jpg")
out = out.replace("yikikkoy", "karaorman").replace("Yikikkoy", "Karaorman").replace("YIKIKKOY", "KARAORMAN").replace("Yıkıkköy", "Karaorman")
# yk- önekli gece HUD'u Karaorman'da kr-fog-hud olarak kullanılır
out = out.replace(".yk-", ".krt-")
header = "/* OTOMATİK ÜRETİLDİ: python scratch/make_karaorman_town_css.py (kaynak: css/towns/yikikkoy/yikikkoy.css). Elle düzenleme. */\n"
dst = os.path.join(ROOT, "css", "towns", "karaorman", "karaorman_town.css")
open(dst, "w", encoding="utf-8").write(header + out)
print("yazıldı:", dst, len(out))

# Karaorman'a özgü ekler: orman noktası iğneleri, patikalar, sis katmanı, Gece Çizelgesi düğmesi, zarf hatıraları
EXTRA = """
/* ---- Karaorman ekleri (üreteçte elle yazılı) ---- */
body.karaorman-theme { --accent: #7c4dcc; --accent-glow: rgba(124, 77, 204, 0.45); --gold: #b79af0; --primary: #3b1a72; }
#town-map-stage.karaorman-active .kr-trails { position: absolute; inset: 0; width: 100%; height: 100%; pointer-events: none; z-index: 40; }
.kr-trail { stroke: rgba(225, 210, 255, 0.55); stroke-width: 0.35; stroke-dasharray: 1.2 1; fill: none; filter: drop-shadow(0 0 1px #000); }
.kr-trail.walked { stroke: rgba(205, 180, 255, 0.95); stroke-dasharray: none; }
#town-map-stage.karaorman-active .kr-stage-fog { position: absolute; inset: 0; pointer-events: none; z-index: 45; transition: opacity 1.2s;
    background: radial-gradient(ellipse at 50% 50%, rgba(10, 5, 20, 0.05) 30%, rgba(8, 4, 16, 0.9) 100%); }
#town-map-stage.karaorman-active::before { mix-blend-mode: normal !important; }
.map-building[class*="building-karaorman-"] .kr-pin { position: absolute; left: 50%; top: 50%; transform: translate(-50%, -50%);
    width: 38px; height: 38px; border-radius: 50%; display: flex; align-items: center; justify-content: center;
    background: rgba(18, 10, 30, 0.85); border: 2px solid rgba(190, 160, 250, 0.8); color: #e9defc; font-size: 16px;
    box-shadow: 0 0 14px rgba(0, 0, 0, 0.85); pointer-events: none; }
.map-building[class*="building-karaorman-"]:not(.visited) .kr-pin { border-style: dashed; color: #b79af0; animation: krPinPulse 2.2s ease-in-out infinite; }
.map-building[class*="building-karaorman-"].visited .kr-pin { opacity: 0.8; }
.map-building[class*="building-karaorman-"].kr-current .kr-pin { border-color: #f1e7ff; box-shadow: 0 0 18px rgba(190, 150, 255, 0.95); opacity: 1; }
@keyframes krPinPulse { 0%, 100% { box-shadow: 0 0 8px rgba(160, 120, 240, 0.4); } 50% { box-shadow: 0 0 20px rgba(160, 120, 240, 0.95); } }
/* Ormanda etiketler hep görünür (bina silueti yok, iğne + ad) */
#town-map-stage.karaorman-active .map-building[class*="building-karaorman-"] .building-hover-tag { opacity: 1 !important; visibility: visible !important; top: -6px !important; font-size: 0.72rem !important; padding: 3px 10px !important; }
body.karaorman-theme #found-btn, body.karaorman-theme #town-map-screen #town-map-stage #found-btn { display: none !important; }
#kr-timeline-map-btn.kr-locked { filter: grayscale(0.7); opacity: 0.7; }
#kr-timeline-map-btn { background: linear-gradient(135deg, #3b1a72, #1c0b38) !important; border-color: #b79af0 !important; }
.karaorman-letter-card .kr-keepsakes { display: grid; grid-template-columns: repeat(4, 1fr); gap: 6px; margin: 10px 0; }
.karaorman-letter-card .kr-keep { display: flex; flex-direction: column; font-size: 0.68rem; line-height: 1.25; padding: 6px; border: 1px dashed rgba(90, 60, 140, 0.5); border-radius: 6px; }
.karaorman-letter-card .kr-keep b { font-size: 0.74rem; } .karaorman-letter-card .kr-keep em { opacity: 0.7; }
"""
open(dst, "a", encoding="utf-8").write(EXTRA)
