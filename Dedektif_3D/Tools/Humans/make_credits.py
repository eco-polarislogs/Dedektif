# Kullanılan MakeHuman varlıklarının yazar / lisans listesi (CC-BY olanlar için atıf zorunlu).
# Kullanım: python make_credits.py specs.json MPFB_DATA_DIR OUT.txt
import json, os, sys

specs, data, out = sys.argv[1], sys.argv[2], sys.argv[3]
used = set()
for s in json.load(open(specs, encoding="utf-8")):
    used.update(("clothes", c) for c in s["clothes"])
    used.add(("skins", s["skin"]))
    used.add(("eyebrows", s["eyebrows"]))
    if s.get("hair"):
        used.add(("hair", s["hair"]))
used.update({("eyes", "low-poly"), ("eyelashes", "eyelashes01"), ("teeth", "teeth_base"), ("tongue", "tongue01")})

rows = []
for sub, name in sorted(used):
    folder = os.path.join(data, sub, name)
    meta = {"author": "?", "license": "?"}
    if os.path.isdir(folder):
        for f in os.listdir(folder):
            if f.endswith((".mhclo", ".mhmat")):
                for line in open(os.path.join(folder, f), encoding="utf-8", errors="ignore"):
                    k = line.strip().lstrip("#").strip().split(" ", 1)
                    if len(k) == 2 and k[0].lower() in ("author", "license"):
                        meta[k[0].lower()] = k[1].strip()
    if meta["license"] == "?":
        # Dosyada bilgi yoksa paketin lisansı: elvs_* = Elvaerwyn (CC-BY paketleri), diğerleri MakeHuman sistem paketi (CC0)
        meta = {"author": "Elvaerwyn", "license": "CC-BY"} if name.startswith("elvs_") else {"author": "MakeHuman Team", "license": "CC0"}
    rows.append((sub, name, meta["author"], meta["license"]))

with open(out, "w", encoding="utf-8") as f:
    f.write("İnsan modelleri: MakeHuman / MPFB (makehumancommunity.org) ile üretildi. Taban model ve sistem varlıkları CC0.\n")
    f.write("Aşağıdaki varlıklar kullanıldı; CC-BY olanlar yazarına atıf yapılarak kullanılmaktadır.\n\n")
    for sub, name, a, l in rows:
        f.write(f"{sub}/{name} — {a} — {l}\n")
print(len(rows), "varlık;", sum(1 for r in rows if "BY" in r[3].upper()), "CC-BY")
