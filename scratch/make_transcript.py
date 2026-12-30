# README görseli: aynı sorulara masum ve katilin verdiği gerçek yapay zekâ cevapları, eski bir sorgu tutanağı gibi.
# Kullanım: python scratch/make_transcript.py <girdi.txt> <çıktı.png>
# Girdi satırları: "Q|soru", "M|masumun cevabı", "K|katilin cevabı" (aitest programının çıktısı)
import random, re, sys
from PIL import Image, ImageDraw, ImageFilter, ImageFont

src, out = sys.argv[1], sys.argv[2]
rows, cur = [], {}
for line in open(src, encoding="utf-8"):
    line = line.rstrip("\n")
    if "|" not in line:
        continue
    k, v = line.split("|", 1)
    if k == "Q":
        cur = {"Q": v}; rows.append(cur)
    elif k in ("M", "K"):
        cur[k] = v

F = "C:/Windows/Fonts/"
def f(n, s): return ImageFont.truetype(F + n, s)
mono, monob, monoi = f("cour.ttf", 21), f("courbd.ttf", 22), f("couri.ttf", 20)
head, headb = f("georgiai.ttf", 26), f("georgiab.ttf", 40)

W, colw, pad = 1600, 700, 70
paper = (226, 214, 186)


def wrap(text, font, width, d):
    words, lines, line = text.split(), [], ""
    for w in words:
        t = (line + " " + w).strip()
        if d.textlength(t, font=font) > width and line:
            lines.append(line); line = w
        else:
            line = t
    if line: lines.append(line)
    return lines


def segments(text):
    # *eylem* parçaları italik ve soluk, konuşma düz
    parts = re.split(r"(\*[^*]+\*)", text)
    return [(p.strip("*"), p.startswith("*")) for p in parts if p.strip()]


tmp = Image.new("RGB", (10, 10)); dd = ImageDraw.Draw(tmp)


def block_lines(text):
    out = []
    for seg, act in segments(text):
        for l in wrap(seg, monoi if act else mono, colw - 20, dd):
            out.append((l, act))
    return out


heights = []
for r in rows:
    q = wrap("— " + r["Q"], monob, W - 2 * pad, dd)
    m, k = block_lines(r.get("M", "")), block_lines(r.get("K", ""))
    heights.append(len(q) * 30 + max(len(m), len(k)) * 27 + 46)
H = 250 + sum(heights) + 90
im = Image.new("RGB", (W, H), paper)
# kâğıt dokusu: lekeler, kenar kararması
rnd = random.Random(7)
noise = Image.effect_noise((W, H), 18).convert("L")
im = Image.composite(im, Image.new("RGB", (W, H), (205, 190, 158)), noise.point(lambda v: 255 - v // 3))
d = ImageDraw.Draw(im)
d.text((pad, 52), "ZAPTİYE DAİRESİ · İFADE TUTANAĞI", font=headb, fill=(52, 34, 24))
d.text((pad, 106), "Aynı sorular, iki şüpheli. Biri masum, biri katil. Cevapları oyunun kendi yerel yapay zekâsı yazdı.", font=head, fill=(80, 60, 44))
d.line([(pad, 160), (W - pad, 160)], fill=(120, 40, 30), width=3)
d.text((pad, 180), "MASUM · Eczacı Selma", font=monob, fill=(30, 70, 50))
d.text((pad + colw + 60, 180), "KATİL · Kasap Hasan", font=monob, fill=(130, 30, 24))
y = 236
for r, h in zip(rows, heights):
    for l in wrap("— " + r["Q"], monob, W - 2 * pad, dd):
        d.text((pad, y), l, font=monob, fill=(20, 18, 16)); y += 30
    y += 6
    for col, key in ((pad + 20, "M"), (pad + colw + 80, "K")):
        yy = y
        for l, act in block_lines(r.get(key, "")):
            d.text((col, yy), l, font=monoi if act else mono, fill=(110, 92, 72) if act else (34, 28, 24)); yy += 27
    y += h - len(wrap("— " + r["Q"], monob, W - 2 * pad, dd)) * 30 - 6
    d.line([(pad, y - 18), (W - pad, y - 18)], fill=(170, 150, 120), width=1)
# kırmızı mühür
st = Image.new("RGBA", (300, 120), (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
sd.rounded_rectangle([4, 4, 296, 116], radius=14, outline=(150, 30, 24, 190), width=6)
sd.text((34, 30), "GİZLİDİR", font=f("georgiab.ttf", 46), fill=(150, 30, 24, 190))
st = st.rotate(9, expand=True)
im.paste(st, (W - 380, 30), st)
# kenar kararması
vig = Image.new("L", (W, H), 0); vd = ImageDraw.Draw(vig)
vd.rectangle([30, 30, W - 30, H - 30], fill=255); vig = vig.filter(ImageFilter.GaussianBlur(60))
im = Image.composite(im, Image.new("RGB", (W, H), (150, 128, 96)), vig)
im.save(out)
print(out, im.size)
