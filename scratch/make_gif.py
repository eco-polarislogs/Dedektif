# README için altyazılı, geçişli kısa GIF: oyun karelerinden "nasıl oynanır" filmi.
# Kullanım: python scratch/make_gif.py <çıktı.gif> <genişlik> "<kare1.png>|<altyazı1>" "<kare2.png>|<altyazı2>" ...
import sys
from PIL import Image, ImageDraw, ImageFont

out, width = sys.argv[1], int(sys.argv[2])
items = [a.split("|", 1) for a in sys.argv[3:]]
F = "C:/Windows/Fonts/"
try:
    font = ImageFont.truetype(F + "georgiai.ttf", max(14, width // 40))
    font_b = ImageFont.truetype(F + "georgiab.ttf", max(12, width // 52))
except OSError:
    font = font_b = ImageFont.load_default()


def frame(path, caption, step):
    im = Image.open(path).convert("RGB")
    h = int(im.height * width / im.width)
    im = im.resize((width, h), Image.LANCZOS)
    bar = int(h * 0.15)
    ov = Image.new("RGBA", (width, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(ov)
    for y in range(bar):
        a = int(210 * (y / bar))
        d.line([(0, h - bar + y), (width, h - bar + y)], fill=(6, 6, 8, a))
    im = Image.alpha_composite(im.convert("RGBA"), ov)
    d = ImageDraw.Draw(im)
    d.text((18, h - bar * 0.62), f"{step:02d}", font=font_b, fill=(200, 160, 80))
    d.text((18 + width // 22, h - bar * 0.66), caption, font=font, fill=(236, 228, 210))
    return im.convert("RGB")


frames, durations = [], []
base = [frame(p, c, i + 1) for i, (p, c) in enumerate(items)]
size = base[0].size
base = [b.resize(size) for b in base]
for i, b in enumerate(base):
    frames.append(b); durations.append(2300)
    nxt = base[(i + 1) % len(base)]
    for k in range(1, 3):
        frames.append(Image.blend(b, nxt, k / 3)); durations.append(90)
pal = [f.quantize(colors=128, method=Image.Quantize.MEDIANCUT, dither=Image.Dither.NONE) for f in frames]
pal[0].save(out, save_all=True, append_images=pal[1:], duration=durations, loop=0, optimize=True, disposal=1)
print(out, len(frames), "kare")
