"""Karaorman hikâye verisini tek kaynaktan üretir.

Kaynak : scratch/karaorman_story/story.json
Çıktı  : Data/karaorman_story.json                          (sunucu: ortak veritabanına yazılır, yerel yapay zekâ, çizelge)
         wwwroot/js/towns/karaorman/KaraormanStoryData.js   (istemci: window.KARAORMAN_STORY)
         docs/karaorman_gorsel_listesi.md                   (çizilecek görseller)
Kullanım: python scratch/build_karaorman_story.py
"""
import json
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "scratch" / "karaorman_story" / "story.json"
OUT_JSON = ROOT / "Data" / "karaorman_story.json"
OUT_JS = ROOT / "wwwroot" / "js" / "towns" / "karaorman" / "KaraormanStoryData.js"
OUT_DOC = ROOT / "docs" / "karaorman_gorsel_listesi.md"
IMG = "wwwroot/images/towns/karaorman"


def fail(msg):
    print("HATA:", msg)
    sys.exit(1)


def main():
    d = json.loads(SRC.read_text(encoding="utf-8"))
    nodes = {n["id"]: n for n in d["nodes"]}
    clue_ids = {c[0] for n in d["nodes"] for c in n["clues"]}
    for a, b, key in d["edges"]:
        if a not in nodes or b not in nodes:
            fail(f"tanımsız yol {a}-{b}")
        if key is not None and key not in clue_ids:
            fail(f"yol {a}-{b} tanımsız delille açılıyor: {key}")
    if d["murderNode"] not in nodes or d["bodyNode"] not in nodes:
        fail("cinayet/ceset noktası tanımsız")
    ids = [s["npcId"] for s in d["suspects"]]
    if ids != list(range(601, 601 + len(ids))):
        fail(f"şüpheli kimlikleri 601'den sıralı değil: {ids}")
    for s in d["suspects"]:
        tag = f'{s["npcId"]} {s["name"]}'
        if s["id"] not in nodes or s["alibiNode"] not in nodes:
            fail(f"{tag}: nokta tanımsız")
        if len(s["rounds"]) != 5 or any(len(r) != 4 for r in s["rounds"]):
            fail(f"{tag}: 5 tur x 4 soru olmalı")
        if len(s["clues"]) != 3:
            fail(f"{tag}: 3 delil olmalı")
        for k in ("secret", "alibi", "motive", "nervous", "guiltyLine", "weaponName", "wound", "murderStory", "trace", "relations"):
            if not s.get(k):
                fail(f"{tag}: '{k}' eksik")
        if s["vouchFor"] and s["vouchFor"] not in ids:
            fail(f"{tag}: tanıklık ettiği kişi tanımsız")

    OUT_JSON.write_text(json.dumps(d, ensure_ascii=False, indent=1), encoding="utf-8")
    OUT_JS.parent.mkdir(parents=True, exist_ok=True)
    OUT_JS.write_text(
        "// OTOMATİK ÜRETİLDİ — elle düzenlemeyin. Kaynak: scratch/karaorman_story/story.json\n"
        "// Üretmek için: python scratch/build_karaorman_story.py\n"
        "window.KARAORMAN_STORY = " + json.dumps(d, ensure_ascii=False, indent=1) + ";\n", encoding="utf-8")

    L = ["# Karaorman — çizilecek görseller", "",
         "Oyun bu dosya adlarını arar; görsel bu yola bu adla kaydedilince kendiliğinden görünür. Görsel yokken oyun mor sisli bir yedek sahne çizer.",
         "Bu liste `python scratch/build_karaorman_story.py` ile üretilir.", "",
         "**Ortak stil:** 1887 kışı, çam ormanı, mor sis, gece; koyu noir resim. Görselin içine yazı koyma.",
         "- Orman noktası: 1920x1080 .jpg, kişi olmadan", "- Portre: 3:4 .jpg, belden yukarı, 1887 kıyafeti", "- Delil: kare .jpg, koyu zemin, tek nesne", "",
         "## Orman noktaları", ""]
    for n in d["nodes"]:
        L.append(f"- `{IMG}/noktalar/{n['id']}.jpg` — {n['title']}: {n['desc']}")
        for c in n["clues"]:
            L.append(f"  - Delil {c[0]}: `{IMG}/deliller/{c[0]}.jpg` — {c[1]}")
    L += ["", "## Şüpheliler", ""]
    for s in d["suspects"]:
        L.append(f"- `{IMG}/npcler/npc_{s['npcId']}.jpg` — {s['name']}, {s['role']}, {s['age']} yaşında. {s['personality']}")
        for i, c in enumerate(s["clues"]):
            cid = s["npcId"] * 10 + i + 1
            L.append(f"  - Delil {cid}: `{IMG}/deliller/{cid}.jpg` — {c[0]}: {c[1]}")
    OUT_DOC.write_text("\n".join(L) + "\n", encoding="utf-8")
    print(f"ok: {len(nodes)} nokta, {len(d['edges'])} yol, {len(ids)} şüpheli")


if __name__ == "__main__":
    main()
