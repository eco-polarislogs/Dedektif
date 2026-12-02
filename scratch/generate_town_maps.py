"""Yıkıkköy / Karaorman kasaba haritası üretici (web masaüstü görünümü, 16:9).

Anahtar sırası: GEMINI_API_KEY ortam değişkeni, yoksa appsettings.json içindeki GeminiApiKey.
Anahtar hiçbir zaman ekrana yazdırılmaz.

Kullanım:
    python scratch/generate_town_maps.py yikikkoy [adet]

Görselde tabelalar BOŞ üretilir; Türkçe isimler sonra label_town_map.py ile basılır
(görsel modelleri Türkçe karakterleri bozuyor).
Çıktı: wwwroot/images/towns/<kasaba>/aday_<n>.png
"""
import base64
import json
import os
import sys
import urllib.error
import urllib.request

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

STYLE = (
    "Highly detailed dark noir digital painting, isometric three-quarter bird's-eye view of a whole village "
    "like a video game town map, 1880s Ottoman Anatolian countryside, no modern objects, no cars, no electric lights, "
    "no neon, wooden and stone buildings, each important building has a BLANK weathered wooden signboard with no text, "
    "cinematic lighting, rain-soaked, painterly game art, 16:9 widescreen composition, no text, no letters, no watermark"
)

TOWNS = {
    "yikikkoy": {
        "folder": "yikikkoy",
        "prompt": (
            "An abandoned, half-ruined lakeside village at night called a ghost village. A large still black lake fills the "
            "right and lower-right side, a huge low ORANGE full moon hangs over the lake and its long orange reflection "
            "shimmers across the water. Twenty-one distinct important buildings, all decaying and close to collapse: a "
            "crumbling two-storey Ottoman mansion (konak) with sagging wooden bay windows, a village headman's office, a "
            "small gendarmerie outpost with a broken flagpole, a small mosque whose minaret has broken in half, a boarded "
            "village school, a caravan inn (han) with a courtyard, a coffeehouse with a collapsed awning, a bakery with a "
            "cold stone oven, a blacksmith forge with a fallen chimney, a water mill with a broken wheel on a stream into "
            "the lake, a fisherman's shack on stilts, a boathouse with a sunken rowboat, a storehouse at the end of a "
            "rotten wooden pier, a small stone lighthouse tower on the lake shore, a tannery with drying racks, a herbalist "
            "shop, a domed bathhouse with a cracked dome, a weaving house, a post and telegraph office with leaning wooden "
            "poles, a graveyard keeper's hut beside an old cemetery with tilted gravestones, a barn with a caved-in roof. "
            "Around them many more nameless collapsed houses, roofless walls, charred beams from an old fire, overgrown "
            "gardens, broken fences, dead leafless trees, crows on rooftops, muddy paths and an old cobblestone lane winding "
            "between the ruins. Only two or three windows glow faintly with an oil lamp, hinting someone is still there. "
            "Low mist creeping over the water, light drizzle, ember orange and deep teal colour palette, eerie detective "
            "mystery atmosphere, a crime has happened here."
        ),
    },
}

MODELS = [
    ("content", "gemini-3-pro-image"),
    ("content", "nano-banana-pro-preview"),
    ("content", "gemini-3.1-flash-image"),
    ("content", "gemini-nano-banana-2.1"),
    ("content", "gemini-3.1-flash-lite-image"),
    ("content", "gemini-2.5-flash-image"),
]


def api_key():
    k = os.environ.get("GEMINI_API_KEY", "").strip()
    if k:
        return k
    with open(os.path.join(ROOT, "appsettings.json"), encoding="utf-8-sig") as f:
        data = json.load(f)

    def find(d):
        if isinstance(d, dict):
            for key, v in d.items():
                if key == "GeminiApiKey" and isinstance(v, str):
                    return v
                r = find(v)
                if r:
                    return r
        return None

    return (find(data) or "").strip()


def post(url, key, payload):
    req = urllib.request.Request(
        url,
        data=json.dumps(payload).encode("utf-8"),
        headers={"Content-Type": "application/json", "x-goog-api-key": key},
    )
    with urllib.request.urlopen(req, timeout=180) as r:
        return json.loads(r.read().decode("utf-8"))


def generate(prompt, key, count):
    base = "https://generativelanguage.googleapis.com/v1beta/models/"
    for kind, model in MODELS:
        try:
            if kind == "predict":
                res = post(base + model + ":predict", key, {
                    "instances": [{"prompt": prompt}],
                    "parameters": {"sampleCount": count, "aspectRatio": "16:9"},
                })
                imgs = [p["bytesBase64Encoded"] for p in res.get("predictions", []) if "bytesBase64Encoded" in p]
            else:
                imgs = []
                for _ in range(count):
                    res = post(base + model + ":generateContent", key, {
                        "contents": [{"parts": [{"text": prompt}]}],
                        "generationConfig": {"responseModalities": ["IMAGE"], "imageConfig": {"aspectRatio": "16:9"}},
                    })
                    for c in res.get("candidates", []):
                        for p in c.get("content", {}).get("parts", []):
                            if "inlineData" in p:
                                imgs.append(p["inlineData"]["data"])
            if imgs:
                print(f"Model: {model} -> {len(imgs)} görsel")
                return imgs
            print(f"{model}: görsel dönmedi")
        except urllib.error.HTTPError as e:
            body = e.read().decode("utf-8", "replace").replace(key, "<anahtar>")
            print(f"{model}: HTTP {e.code} {body[:200]}")
            if e.code in (401, 403) and "API key" in body:
                sys.exit("Anahtar geçersiz. Yeni anahtarı appsettings.json > GeminiApiKey alanına yaz.")
    sys.exit("Hiçbir model görsel üretemedi.")


def main():
    town = sys.argv[1] if len(sys.argv) > 1 else "yikikkoy"
    count = int(sys.argv[2]) if len(sys.argv) > 2 else 4
    cfg = TOWNS[town]
    key = api_key()
    if not key:
        sys.exit("Anahtar bulunamadı.")
    out_dir = os.path.join(ROOT, "wwwroot", "images", "towns", cfg["folder"])
    os.makedirs(out_dir, exist_ok=True)
    for i, b64 in enumerate(generate(cfg["prompt"] + " " + STYLE, key, count), 1):
        path = os.path.join(out_dir, f"aday_{i}.png")
        with open(path, "wb") as f:
            f.write(base64.b64decode(b64))
        print("Kaydedildi:", path)


if __name__ == "__main__":
    main()
