# -*- coding: utf-8 -*-
"""Yıkıkköy ve Karaorman hikâyelerini 3D simülasyonun okuduğu biçime çevirir.

Kaynak (tek kaynak, elle düzenlenir): Data/yikikkoy_story.json, Data/karaorman_story.json
Çıktı (üretilir, elle düzenlenmez):
  Dedektif_3D/Assets/Resources/Web/yikikkoy_data.json
  Dedektif_3D/Assets/Resources/Web/karaorman_data.json
  Dedektif_3D/Assets/Resources/Web/dialogue.json  (401-422 ve 601-607 kayıtları yenilenir)

Çalıştırma: python scratch/build_3d_towns.py
"""
import json
import os

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WEB = os.path.join(ROOT, "Dedektif_3D", "Assets", "Resources", "Web")
CATS = ["tanisma", "derinlesme", "yuzlestirme", "baski", "son"]
# Oda içinde altı delil sehpası (web iç mekân görselindeki left%, top%)
SLOTS = [(18, 72), (40, 82), (62, 72), (84, 82), (28, 52), (72, 52), (50, 60), (12, 50)]


def load(name):
    with open(os.path.join(ROOT, "Data", name), encoding="utf-8") as f:
        return json.load(f)


def short(name):
    return " ".join(name.split(" ")[-2:])


def questions(s, suspects):
    out = []
    for r, rnd in enumerate(s["rounds"]):
        for i, qa in enumerate(rnd):
            q = {"npcId": s["npcId"], "q": qa[0], "a": qa[1], "category": CATS[r], "difficulty": r + 1,
                 "relatedClues": [], "guilty": [], "gIds": [], "gTexts": []}
            if len(qa) > 2 and qa[2]:
                q["gIds"].append(s["npcId"]); q["gTexts"].append(qa[2])
            out.append(q)
    nervous = s.get("nervous")
    if nervous:
        # Web ile aynı: katilse baskı turunun ilk cevabı ve son turun son cevabı gerginlik cümlesiyle biter
        for q in [next((x for x in out if x["category"] == "baski"), None), [x for x in out if x["category"] == "son"][-1]]:
            if q and s["npcId"] not in q["gIds"]:
                q["gIds"].append(s["npcId"]); q["gTexts"].append(f'{q["a"]} *Bir an duraksar* {nervous}')
    vouch = s.get("vouchFor")
    if vouch:
        other = next((x for x in suspects if x["npcId"] == vouch), None)
        vq = next((x for x in out if x["category"] == "yuzlestirme"), None)
        if other and vq:
            vq["gIds"].append(vouch)
            vq["gTexts"].append(f"*Bir an susar, sonra sesini alçaltır* Doğrusunu söyleyeyim... {short(other['name'])} gece yarısına doğru kalktı. Bir saat kadar yoktu. Döndüğünde soluk soluğaydı.")
    return out


def clues(s, img_dir, extra=None):
    out = []
    items = list(s["clues"])
    for i, c in enumerate(items):
        cid = s["npcId"] * 10 + i + 1
        left, top = SLOTS[i % len(SLOTS)]
        out.append({
            "id": cid, "npcId": s["npcId"], "name": c[0], "desc": c[1],
            "img": f"{img_dir}/{cid}.jpg" if img_dir else "",
            "hidden": False, "blood": bool(c[2]), "print": bool(c[3]),
            "bx": 0.42 + (i % 3) * 0.08, "by": 0.38 + (i % 2) * 0.1, "px": 0.6, "py": 0.66,
            "left": left, "top": top,
        })
    for j, (cid, name, desc, blood, prt) in enumerate(extra or []):
        left, top = SLOTS[(len(items) + j) % len(SLOTS)]
        out.append({"id": cid, "npcId": s["npcId"], "name": name, "desc": desc, "img": "", "hidden": False,
                    "blood": bool(blood), "print": bool(prt), "bx": 0.5, "by": 0.45, "px": 0.6, "py": 0.66,
                    "left": left, "top": top})
    return out


def dialogue(s, suspects):
    rel = s.get("relations") or {}
    others = [v for k, v in rel.items() if k.isdigit() and any(x["npcId"] == int(k) for x in suspects)]
    nervous = s.get("nervous") or ""
    return {
        "id": s["npcId"],
        "autopsy": s.get("wound") or "",
        "alibi": [s.get("alibi") or "", f'{s.get("alibi") or ""} *Gözlerini kaçırır* {nervous}'.strip()],
        "grudge": [s.get("motive") or "", s.get("guiltyLine") or s.get("motive") or ""],
        "suspect": [others[0] if others else "", (others[1] if len(others) > 1 else (others[0] if others else ""))],
        "heard": [s.get("daily") or "", nervous],
        "secret": [s.get("secret") or "", f'*Sesi titrer* {s.get("secret") or ""} {nervous}'.strip()],
        "qa": [],
    }


def npc(s, portrait, building):
    return {"id": s["npcId"], "name": s["name"], "building": building, "role": s["role"],
            "female": s.get("gender") == "female", "greeting": s.get("greeting", ""), "secret": s.get("secret", ""),
            "murderStory": s.get("murderStory", ""), "portrait": portrait, "tip": s.get("tip", ""), "age": s.get("age", 40),
            "alibiNode": s.get("alibiNode", ""), "trace": s.get("trace", ""), "guiltyLine": s.get("guiltyLine", ""), "wound": s.get("wound", "")}


def build_yikikkoy():
    d = load("yikikkoy_story.json")
    img = "images/towns/yikikkoy"
    # Hızır Reis (422) 3D'de rehberdir, yol arkadaşı olarak yürür: şüpheli listesine girmez
    sus = [s for s in d["suspects"] if s["npcId"] != 422]
    data = {
        "townId": "yikikkoy", "townName": "Yıkıkköy", "victim": d["victim"], "story": d["storyIntroText"],
        "map": f"{img}/yikikkoy_map.jpg", "reqBuildings": 6, "reqLabs": 6,
        "buildings": [], "npcs": [], "clues": [], "questions": [],
        "intro": [
            {"key": "Çetin", "value": "Yıkıkköy... Göl kıpkırmızı amirim. Ay suya kan gibi akıyor. Burada üç yıl önce bent yıkılmış, yirmi üç kişi ölmüş."},
            {"key": "Hızır", "value": "Hoş geldiniz beyler. Kayıkçı Hızır derler bana. Nazif Bey'i iskelenin ucunda ben buldum. Köyü de, gölü de avucumun içi gibi bilirim."},
            {"key": "Çetin", "value": "Reis bizimle gelecek amirim. Yirmi bir bina, yirmi bir şüpheli. Ay batmadan katili bulmalıyız."},
        ],
    }
    for s in sus:
        bx, by, bw, bh = s["box"]
        data["buildings"].append({"key": s["id"], "npcId": s["npcId"], "title": s["title"], "tag": s["tag"], "details": s["details"],
                                  "left": bx, "top": by, "width": bw, "height": bh, "interior": f"{img}/interiors/{s['id']}_interior.jpg"})
        data["npcs"].append(npc(s, f"{img}/npcler/npc_{s['npcId']}.jpg", s["title"]))
        data["clues"] += clues(s, f"{img}/deliller")
        data["questions"] += questions(s, sus)
    return data, [dialogue(s, sus) for s in sus]


def build_karaorman():
    d = load("karaorman_story.json")
    nodes = {n["id"]: n for n in d["nodes"]}
    sus = d["suspects"]
    data = {
        "townId": "karaorman", "townName": "Karaorman", "victim": d["victim"], "story": d["storyIntroText"],
        "map": "", "reqBuildings": 4, "reqLabs": 4,
        "buildings": [], "npcs": [], "clues": [], "questions": [], "intro": [
            {"key": "Çetin", "value": "Karaorman... Sis mor amirim, hiç böylesini görmedim. Kafile Kara Çam yolunda konaklamış; kâtip Tevfik dün geceden beri kayıp."},
            {"key": "Çetin", "value": "Yedi kişi, yedi konak yeri. Ormanın derinliklerine inen patikalar var; bataklık tarafında karga sürüsü dönüyor."},
            {"key": "Çetin", "value": "Zarfı gönderen 'T.' imzalı biriydi. Tevfik mi acaba? Önce kampları gezelim, sonra bataklığa bakalım."},
        ],
        # 3D'de girilmeyen orman noktaları (dekor): x/y yüzde
        "nodes": [{"key": n["id"], "title": n["title"], "left": n["x"], "top": n["y"], "desc": n.get("desc", "")} for n in d["nodes"]],
        "bodyNode": d.get("bodyNode"), "murderNode": d.get("murderNode"),
    }
    for s in sus:
        n = nodes[s["id"]]
        data["buildings"].append({"key": s["id"], "npcId": s["npcId"], "title": n["title"], "tag": n["title"].upper().replace("İ", "İ"),
                                  "details": n.get("desc", ""), "left": n["x"] - 4, "top": n["y"] - 4, "width": 8, "height": 8, "interior": ""})
        data["npcs"].append(npc(s, f"images/towns/karaorman/npcler/npc_{s['npcId']}.jpg", n["title"]))
        node_clues = [tuple(c) for c in n.get("clues", [])]
        data["clues"] += clues(s, "", node_clues)
        data["questions"] += questions(s, sus)
    # Kimsenin kulübesi olmayan noktaların delilleri açık havada durur (dere, bataklık, Ulu Çam: Kara Defter)
    owned = {s["id"] for s in sus}
    for n in d["nodes"]:
        if n["id"] in owned:
            continue
        for j, c in enumerate(n.get("clues", [])):
            data["clues"].append({"id": c[0], "npcId": 0, "node": n["id"], "name": c[1], "desc": c[2], "img": "",
                                  "hidden": False, "blood": bool(c[3]), "print": bool(c[4]), "bx": 0.5, "by": 0.45,
                                  "px": 0.6, "py": 0.66, "left": 0, "top": 0})
    data["dynamic"] = [{"id": int(k), "innocent": v["innocent"], "ifGuilty": v["ifGuilty"],
                        "guilty": ([v["guilty"]] if v.get("guilty") else list(v.get("pair", [])))} for k, v in d["dynamicClues"].items()]
    data["keepsakes"] = [f'{k["victim"]} ({k["town"]}): {k["item"]}' for k in d["keepsakes"]]
    return data, [dialogue(s, sus) for s in sus]


def save(path, obj):
    with open(path, "w", encoding="utf-8") as f:
        json.dump(obj, f, ensure_ascii=False, indent=1)


def main():
    y, yd = build_yikikkoy()
    k, kd = build_karaorman()
    save(os.path.join(WEB, "yikikkoy_data.json"), y)
    save(os.path.join(WEB, "karaorman_data.json"), k)
    dpath = os.path.join(WEB, "dialogue.json")
    with open(dpath, encoding="utf-8") as f:
        dl = json.load(f)
    keep = [n for n in dl["npcs"] if not (400 <= n["id"] < 700)]
    dl["npcs"] = keep + yd + kd
    save(dpath, dl)
    print(f"Yıkıkköy: {len(y['buildings'])} bina, {len(y['clues'])} delil, {len(y['questions'])} soru")
    print(f"Karaorman: {len(k['buildings'])} kamp, {len(k['clues'])} delil, {len(k['questions'])} soru")


if __name__ == "__main__":
    main()
