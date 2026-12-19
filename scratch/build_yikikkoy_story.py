"""Yıkıkköy hikâye verisini tek kaynaktan üretir.

Kaynak : scratch/yikikkoy_story/p1.json, p2.json, p3.json (21 köylü) + p5.json (rehber Hızır Reis, 422) + p4.json (köy metinleri, yan karakterler)
Çıktı  : Data/yikikkoy_story.json                          (sunucu: yerel yapay zekâ, otopsi, suçlama)
         wwwroot/js/towns/yikikkoy/YikikkoyStoryData.js     (istemci: window.YIKIKKOY_STORY)

Bina kutuları (box) haritaya göre ölçülmüş olduğundan mevcut YikikkoyConfig.js'ten okunur.
Kullanım: python scratch/build_yikikkoy_story.py
"""
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
SRC = ROOT / "scratch" / "yikikkoy_story"
OUT_JSON = ROOT / "Data" / "yikikkoy_story.json"
OUT_JS = ROOT / "wwwroot" / "js" / "towns" / "yikikkoy" / "YikikkoyStoryData.js"
BOXES = ROOT / "scratch" / "yikikkoy_story" / "boxes.json"
OUT_DOC = ROOT / "docs" / "yikikkoy_gorsel_listesi.md"
IMG = "wwwroot/images/towns/yikikkoy"


def load_boxes():
    if BOXES.exists():
        return json.loads(BOXES.read_text(encoding="utf-8"))
    cfg = (ROOT / "wwwroot/js/towns/yikikkoy/YikikkoyConfig.js").read_text(encoding="utf-8")
    boxes = {m.group(1): [float(x) for x in m.group(2).split(",")]
             for m in re.finditer(r"id: '([a-z_]+)', npcId: \d+.*?box: \[([^\]]+)\]", cfg, re.S)}
    BOXES.write_text(json.dumps(boxes, ensure_ascii=False, indent=1), encoding="utf-8")
    return boxes


def fail(msg):
    print("HATA:", msg)
    sys.exit(1)


def write_image_list(suspects, extras):
    """Antigravity'nin sırayla çizeceği görsellerin listesi (bina iç mekânı, NPC portresi, deliller)."""
    sex = {"male": "erkek", "female": "kadın"}
    L = ["# Yıkıkköy — çizilecek görseller", "",
         "Oyun bu dosya adlarını arar. Görsel bu yola bu adla kaydedilince oyunda kendiliğinden görünür; kod değişikliği gerekmez.",
         "Bu liste `python scratch/build_yikikkoy_story.py` ile hikâye dosyasından üretilir.", "",
         "**Ortak stil:** 1887 Anadolu göl köyü, taşkından sonra yarısı yıkılmış ve terk edilmiş, gece, gölün üstünde kızıl ay, koyu noir resim; haritadaki (yikikkoy_map_clean.jpg) çizim tarzıyla aynı. Görselin içine yazı/tabela koyma.", "",
         "- İç mekân: 1920x1080, .jpg — kişi olmadan, yalnızca mekân",
         "- Portre: dikey 3:4 (ör. 600x800), .jpg, belden yukarı, 1887 köylü kıyafeti (erkeklerde fes/kasket/sarık, kadınlarda yemeni/başörtüsü), yaşına uygun yüz",
         "- Delil: kare (ör. 800x800), .jpg, koyu zemin üstünde tek nesne", "",
         "## Rehber", "",
         f"- `{IMG}/npcler/kayikci_hizir_helper.png` — Kayıkçı Hızır Reis: 65 yaşında, beyaz sakallı yaşlı kayıkçı, elinde kürek, ayakta tam boy, **şeffaf arka planlı PNG**", ""]
    for i, s in enumerate(suspects, 1):
        L += [f"## {i}. {s['title']} — {s['name']} ({s['role']})", "",
              f"- İç mekân: `{IMG}/interiors/{s['id']}_interior.jpg` — {s['details']}",
              (f"- Portre: gerekmez, rehber görseli `{IMG}/npcler/kayikci_hizir_helper.png` kullanılır" if s['npcId'] == 422 else
               f"- Portre: `{IMG}/npcler/npc_{s['npcId']}.jpg` — {s['name']}, {s['role']}, {s['age']} yaşında {sex[s['gender']]}. {s['personality']}")]
        for j, (name, desc, _fp, _blood) in enumerate(s["clues"], 1):
            cid = s["npcId"] * 10 + j
            L.append(f"- Delil {cid}: `{IMG}/deliller/{cid}.jpg` — {name}: {desc}")
        L.append("")
    L += ["## Yan karakterler (portre)", ""]
    for e in extras:
        kid = " (çocuk)" if e.get("isChild") else ""
        L.append(f"- `{IMG}/npcler/npc_{e['numericId']}.jpg` — {e['name']}, {e['role']}, {e['age']} yaşında {sex[e['gender']]}{kid}. {e['background']}")
    L.append("")
    L += ["## Gölün getirdiği delil (4. binadan sonra iskelede belirir)", "",
          f"- Delil 4999: `{IMG}/deliller/4999.jpg` — Islak Borç Defteri Sayfaları: iskele tahtası üstünde, gölden çıkmış, mürekkebi dağılmış üç kâğıt yaprağı; okunabilir isim çizme.", ""]
    OUT_DOC.write_text("\n".join(L), encoding="utf-8")


def main():
    suspects = []
    for name in ("p1.json", "p2.json", "p3.json", "p5.json"):
        suspects += json.loads((SRC / name).read_text(encoding="utf-8"))
    town = json.loads((SRC / "p4.json").read_text(encoding="utf-8"))
    boxes = load_boxes()

    ids = [s["npcId"] for s in suspects]
    if ids != list(range(401, 423)):
        fail(f"şüpheli kimlikleri 401-422 sırasında değil: {ids}")

    allowed = set(ids) | {e["numericId"] for e in town["extras"]}
    for s in suspects:
        tag = f'{s["npcId"]} {s["name"]}'
        s["box"] = boxes.get(s["id"]) or fail(f"{tag}: haritada kutu yok ({s['id']})")
        if len(s["rounds"]) != 5 or any(len(r) != 4 for r in s["rounds"]):
            fail(f"{tag}: 5 tur x 4 soru olmalı")
        if len(s["clues"]) != 6:
            fail(f"{tag}: 6 delil olmalı")
        w, p = s["clues"][s["weapon"]], s["clues"][s["print"]]
        if not p[2]:
            fail(f"{tag}: parmak izi delilinde parmak izi yok")
        if not (w[2] or w[3]):
            fail(f"{tag}: cinayet aletinde iz yok")
        for k in ("age", "gender", "floodLoss", "secret", "alibi", "motive", "daily", "personality",
                  "nervous", "guiltyLine", "weaponName", "weaponKeywords", "wound", "murderStory", "relations"):
            if not s.get(k):
                fail(f"{tag}: '{k}' eksik")
        for rid in s["relations"]:
            if int(rid) not in allowed:
                fail(f"{tag}: ilişki kimliği tanımsız {rid}")
    for e in town["extras"]:
        if len(e["rounds"]) != 5 or any(len(r) != 4 for r in e["rounds"]):
            fail(f'{e["numericId"]} {e["name"]}: 5 tur x 4 soru olmalı')

    data = {
        "victim": town["victim"],
        "victimShort": town["victimShort"],
        "storyIntroText": town["storyIntroText"],
        "envelopeText": town["envelopeText"],
        "suspects": suspects,
        "extras": town["extras"],
    }
    OUT_JSON.write_text(json.dumps(data, ensure_ascii=False, indent=1), encoding="utf-8")
    OUT_JS.write_text(
        "// OTOMATİK ÜRETİLDİ — elle düzenlemeyin. Kaynak: scratch/yikikkoy_story/*.json\n"
        "// Üretmek için: python scratch/build_yikikkoy_story.py\n"
        "window.YIKIKKOY_STORY = " + json.dumps(data, ensure_ascii=False, indent=1) + ";\n",
        encoding="utf-8")
    write_image_list(suspects, town["extras"])
    women = sum(1 for s in suspects if s["gender"] == "female")
    qa = sum(len(r) for s in suspects for r in s["rounds"]) + sum(len(r) for e in town["extras"] for r in e["rounds"])
    print(f"ok: {len(suspects)} şüpheli ({women} kadın), {len(town['extras'])} yan karakter, {qa} hazır soru-cevap")


if __name__ == "__main__":
    main()
