# README açılış afişi: beş kasabanın karesi eğik şeritler halinde, ortada DEDEKTİF başlığı.
# Kullanım: python scratch/make_hero.py <çıktı.jpg> <kare1> <kare2> <kare3> <kare4> <kare5>
import sys
from PIL import Image, ImageDraw, ImageFilter, ImageFont

out, files = sys.argv[1], sys.argv[2:7]
names = ["GİZEMLİ KASABA", "GÖLGEŞEHİR", "SİSÖREN", "YIKIKKÖY", "KARAORMAN"]
colors = [(86, 170, 240), (236, 176, 60), (70, 210, 140), (232, 80, 56), (170, 120, 230)]
W, H = 1600, 640
n = len(files)
canvas = Image.new("RGB", (W, H), (8, 8, 10))
slant = 70
for i, f in enumerate(files):
    im = Image.open(f).convert("RGB")
    sw = W // n + slant * 2
    s = max(sw / im.width, H / im.height)
    im = im.resize((int(im.width * s), int(im.height * s)), Image.LANCZOS)
    im = im.crop(((im.width - sw) // 2, (im.height - H) // 2, (im.width - sw) // 2 + sw, (im.height - H) // 2 + H))
    x0 = i * W // n - slant
    mask = Image.new("L", (sw, H), 0)
    d = ImageDraw.Draw(mask)
    left = 0 if i == 0 else slant
    right = sw if i == n - 1 else sw - slant
    d.polygon([(left + slant // 2, 0), (right + slant // 2, 0), (right - slant // 2, H), (left - slant // 2, H)], fill=255)
    canvas.paste(im, (x0, 0), mask)
    # şerit arası ince renkli çizgi
    if i > 0:
        dd = ImageDraw.Draw(canvas)
        xs = i * W // n
        dd.line([(xs + slant // 2, 0), (xs - slant // 2, H)], fill=colors[i], width=2)

# başlık arkası koyulaşma (ortada yumuşak elips)
shade = Image.new("L", (W, H), 0)
sd = ImageDraw.Draw(shade)
sd.ellipse([W * 0.12, H * 0.08, W * 0.88, H * 0.72], fill=190)
shade = shade.filter(ImageFilter.GaussianBlur(90))
canvas = Image.composite(Image.new("RGB", (W, H), (6, 6, 8)), canvas, shade)
# alt kenar koyulaşma (kasaba adları okunsun)
bot = Image.new("L", (W, H), 0)
bd = ImageDraw.Draw(bot)
for y in range(H):
    bd.line([(0, y), (W, y)], fill=int(max(0, (y - H * 0.72) / (H * 0.28)) * 210))
canvas = Image.composite(Image.new("RGB", (W, H), (6, 6, 8)), canvas, bot)

F = "C:/Windows/Fonts/"
def font(nm, sz): return ImageFont.truetype(F + nm, sz)
d = ImageDraw.Draw(canvas)
title = "D E D E K T İ F"
ft = font("georgiab.ttf", 118)
tw = d.textlength(title, font=ft)
d.text(((W - tw) / 2 + 3, 133), title, font=ft, fill=(0, 0, 0))
d.text(((W - tw) / 2, 130), title, font=ft, fill=(238, 226, 196))
sub = "K A R A N L I K   K A S A B A N I N   S I R R I"
fs = font("georgiab.ttf", 24)
d.text(((W - d.textlength(sub, font=fs)) / 2, 282), sub, font=fs, fill=(110, 190, 220))
tag = "Beş kasaba. Beş ceset. Herkesin sakladığı bir sır."
fi = font("georgiai.ttf", 30)
d.text(((W - d.textlength(tag, font=fi)) / 2, 330), tag, font=fi, fill=(226, 218, 204))
fn = font("georgiab.ttf", 20)
for i, nm in enumerate(names[:n]):
    cx = (i + 0.5) * W / n
    d.text((cx - d.textlength(nm, font=fn) / 2, H - 52), nm, font=fn, fill=colors[i])
canvas.save(out, quality=90)
print(out)
