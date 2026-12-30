# README kasaba afişi: bir oyun karesini 1600x340'a kırpar, solu karartır, vaka dosyası yazısını basar.
# Kullanım: python scratch/make_banner.py <kare.jpg> <çıktı.jpg> "<#401>" "<Başlık>" "<alıntı>" "<alt satır>" <renk hex> [dikey odak 0..1]
import sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter

src, out, num, title, quote, sub, color = sys.argv[1:8]
focus = float(sys.argv[8]) if len(sys.argv) > 8 else 0.5
W, H = 1600, 340
im = Image.open(src).convert("RGB")
scale = W / im.width
im = im.resize((W, int(im.height * scale)), Image.LANCZOS)
top = int(max(0, min(im.height - H, im.height * focus - H / 2)))
im = im.crop((0, top, W, top + H))

# soldan sağa koyulaşma: yazının arkası okunur kalsın
shade = Image.new("L", (W, H))
sd = ImageDraw.Draw(shade)
for x in range(W):
    a = max(0.0, 1.0 - x / (W * 0.62)) ** 1.4
    sd.line([(x, 0), (x, H)], fill=int(225 * a))
im = Image.composite(Image.new("RGB", (W, H), (8, 8, 10)), im, shade)

F = "C:/Windows/Fonts/"
def font(name, size):
    try: return ImageFont.truetype(F + name, size)
    except OSError: return ImageFont.load_default()
d = ImageDraw.Draw(im)
c = tuple(int(color.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
d.rectangle([56, 74, 61, 266], fill=c)
d.text((90, 66), "VAKA DOSYASI  " + num, font=font("georgiab.ttf", 22), fill=c, spacing=6)
d.text((88, 96), title, font=font("georgiab.ttf", 66), fill=(238, 226, 196))
d.text((90, 190), quote, font=font("georgiai.ttf", 25), fill=(222, 214, 200))
d.text((90, 240), sub, font=font("georgiab.ttf", 17), fill=(196, 190, 178))
im.save(out, quality=90)
print(out)
