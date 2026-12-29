# looks.json'u specs.json'dan yeniden yazar; her kıyafetin doku adlarını ekler (FBX ton düğümü dokuyu koparıyor, Unity kendisi bağlar).
# Kullanım: python make_looks.py specs.json <mpfb data/clothes> <Resources/Humans/Characters>
import json, os, sys, glob
specs = json.load(open(sys.argv[1], encoding="utf-8"))
cdir, out = sys.argv[2], sys.argv[3]
def tex(name):
    d, n = "", ""
    for f in glob.glob(os.path.join(cdir, name, "*.mhmat")):
        for line in open(f, encoding="utf-8", errors="ignore"):
            p = line.split()
            if len(p) >= 2 and p[0] == "diffuseTexture": d = os.path.splitext(os.path.basename(p[1]))[0]
            if len(p) >= 2 and p[0] == "normalmapTexture": n = os.path.splitext(os.path.basename(p[1]))[0]
    return d, n
looks, miss = {}, 0
for sp in specs:
    ds, ns = zip(*[tex(c) for c in sp["clothes"]]) if sp["clothes"] else ((), ())
    miss += sum(1 for x in ds if not x)
    looks[sp["key"]] = {"tint": sp.get("tint"), "clothes": sp["clothes"], "tex": list(ds), "nrm": list(ns),
                        "hair": sp.get("hair"), "female": sp["female"], "years": sp.get("years")}
json.dump(looks, open(os.path.join(out, "looks.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=0)
print(len(looks), "kişi, dokusu bulunmayan kıyafet:", miss)
