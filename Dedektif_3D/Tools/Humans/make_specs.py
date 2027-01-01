# Kasaba verisindeki her NPC için MPFB karakter tarifi üretir (rol → yaş, beden, kıyafet, saç, ten).
# Kullanım: python make_specs.py ../../Assets/Resources/Web specs.json
import json, glob, os, sys, hashlib

web, out = sys.argv[1], sys.argv[2]


def h(s, n):
    return int(hashlib.md5(s.encode("utf-8")).hexdigest(), 16) % n


def has(t, *ks):
    return any(k in t for k in ks)


def age_val(years):  # MPFB: 0.5 = 25 yaş, 1.0 = 90 yaş
    return 0.5 + (years - 25) / 65 * 0.5 if years >= 25 else 0.1875 + (years - 11) / 14 * 0.3125


WORK = ("oduncu", "demirci", "kömürcü", "hızar", "arabacı", "balıkçı", "kayık", "değirmen", "ambarcı", "seyis", "tabak", "fırın",
        "hurdacı", "çiftçi", "çoban", "kereste", "avcı", "bekçi", "kasap", "kundura", "hamal", "manav", "dokuma", "kahveci", "gazyağı")
GENTRY = ("muhtar", "hekim", "öğretmen", "telgraf", "sahaf", "büyüğü", "ağa", "komiser", "eczane", "eczacı", "posta", "reis", "hancı",
          "tütüncü", "bakkal", "terzi", "imam", "hayal")
UNIFORM = ("jandarma", "zaptiye", "onbaşı")
OLD = ("emekli", "yaşlı", "büyüğü", "dul", "dede", "nine", "imam", "bekçisi", "muhtar")

MALE_WORK = [["elvs_male_shirt_untucked_bd1", "toigo_wool_pants", "elvs_male_flat_cap1"], ["mindfront_knitted_sweater_01", "toigo_wool_pants", "elvs_male_flat_cap1"],
             ["mindfront_knitted_sweater_02", "toigo_wool_pants"], ["elvs_male_shirt_untucked_bd1", "toigo_wool_pants"],
             ["mindfront_knitted_sweater_01", "toigo_wool_pants", "elvs_male_flat_cap1"]]
MALE_GENT = [["elvs_male_shirt_tie_tucked1", "toigo_wool_pants", "culturalibre_cl_bowler_hat"], ["toigo_male_suit_tie_and_jacket", "culturalibre_cl_bowler_hat"],
             ["toigo_male_double-breasted_suit", "fedora01"], ["toigo_suit_with_jacket_and_bowtie", "elvs_tophat1"], ["male_elegantsuit01"]]
# Kadınlar: 1880'ler şehirli giyimi; başörtüsü/peçe yok, uzun etek, kollu üst (kısa etek, askılı, dekolte yok)
FEMALE_WORK = [["punkduck_lace_up_blouse", "mindfront_f_dress_09"], ["mindfront_f_dress_07", "mindfront_cardigan_long_open_front"],
               ["mindfront_f_dress_05", "mindfront_cardigan_long_open_front"], ["punkduck_lace_up_blouse", "mindfront_f_dress_09"],
               ["mindfront_f_dress_07", "janexx_old_female_sweater"]]
FEMALE_GENT = [["toigo_female_suit", "mindfront_f_dress_09"], ["punkduck_lace_up_blouse", "mindfront_f_dress_09"],
               ["toigo_female_suit", "mindfront_f_dress_09"], ["mindfront_f_dress_07", "mindfront_cardigan_long_open_front"]]
# Yünlü, toprak tonları: 1800'ler kasabası (doku üstüne çarpan)
TINTS_WORK = [(0.42, 0.33, 0.24), (0.33, 0.3, 0.26), (0.38, 0.27, 0.2), (0.3, 0.33, 0.3), (0.45, 0.38, 0.3)]
TINTS_GENT = [(0.2, 0.2, 0.22), (0.25, 0.2, 0.17), (0.18, 0.2, 0.24), (0.28, 0.26, 0.24)]
TINTS_FEM = [(0.45, 0.2, 0.18), (0.3, 0.32, 0.4), (0.4, 0.36, 0.28), (0.28, 0.36, 0.3), (0.5, 0.42, 0.34), (0.35, 0.22, 0.3)]


def skin_for(female, years, key):
    g = "female" if female else "male"
    band = "young" if years < 33 else "middleage" if years < 58 else "old"
    opts = [f"{band}_caucasian_{g}"]
    if band == "old":
        opts.append("onlytheghosts_old_eurasian_" + g if female else "jartur69_old_slavic_male_with_genitals_and_beard")
        if not female:
            opts.append("onlytheghosts_old_eurasian_male")
    elif band == "middleage":
        opts.append("onlytheghosts_middle_aged_eurasian_female" if female else "jartur69_middleage_slavic_male_with_genitals_and_beard")
        if not female:
            opts.append("middleage_caucasian_male")
    else:
        opts.append("onlytheghosts_young_eurasian_female" if female else "young_caucasian_male2")
    return opts[h(key + "s", len(opts))]


def spec(key, female, role, label):
    r = role.lower()
    years = 30 + h(key + "y", 20)
    if has(r, *OLD):
        years = 58 + h(key + "o", 18)
    if has(r, "genç", "çırak", "oğlu", "kızı"):
        years = 20 + h(key, 6)
    work = has(r, *WORK)
    uniform = has(r, *UNIFORM)
    gent = has(r, *GENTRY) and not work
    muscle = 0.72 if (work and not female) else 0.5
    weight = 0.45 + h(key + "w", 30) / 100
    height = 0.42 + h(key + "h", 30) / 100
    if female:
        pool = FEMALE_GENT if gent else FEMALE_WORK
        clothes = list(pool[h(key + "c", len(pool))])
        if "dul" in r:
            clothes = ["toigo_female_suit", "mindfront_f_dress_09"]
        # Dönem topuzları (mor perçemli / küt modern saçlar çıkarıldı)
        hair = ["elvs_50s_updo", "elvs_braid_bun"][h(key + "r", 2)] if years < 55 else ["rehmanpolanski_hair_bun_brown", "elvs_braid_bun"][h(key + "r", 2)]
        tint = TINTS_FEM[h(key + "t", len(TINTS_FEM))]
    else:
        pool = MALE_GENT if (gent or uniform) else MALE_WORK
        clothes = list(pool[h(key + "c", len(pool))])
        if uniform:
            clothes = ["toigo_male_double-breasted_suit", "mindfront_patrol_cap"]
        if "imam" in r:
            clothes = ["toigo_male_double-breasted_suit", "mindfront_knitted_hat_01"]
        hair = ["short02", "short03", "short04", "short01", "elvs_grump_hair"][h(key + "r", 5)]
        # Kabarık saç (grump, short03) şapkanın içinden taşıyor: şapkalılara kısa saç
        if hair in ("elvs_grump_hair", "short03") and any(w in c for c in clothes for w in ("hat", "cap", "bowler", "fedora")):
            hair = "short01"
        tint = (TINTS_GENT if (gent or uniform) else TINTS_WORK)[h(key + "t", 5 if not (gent or uniform) else 4)]
        if uniform:
            tint = (0.17, 0.2, 0.28)
    clothes.append(("culturalibre_male_boots" if work else ["toigo_ankle_boots_male", "shoes01"][h(key + "a", 2)]) if not female else "toigo_ankle_boots_female")
    return {
        "key": key, "label": label, "role": role, "female": female, "age": round(age_val(years), 3), "years": years,
        "muscle": muscle, "weight": round(weight, 2), "height": round(height, 2),
        "race": {"caucasian": 0.75, "asian": 0.15, "african": 0.1},
        "skin": skin_for(female, years, key), "eyebrows": "eyebrow%03d" % (1 + h(key + "e", 12)),
        "hair": hair, "clothes": clothes, "tint": tint,
    }


def portrait_key(p):
    s = p.replace("\\", "/").split("/")[-1].rsplit(".", 1)[0]
    if s.startswith("npc_1") and not s.endswith("_talk"):
        s += "_talk"
    return s


specs = []
for f in sorted(glob.glob(os.path.join(web, "*_data.json"))):
    d = json.load(open(f, encoding="utf-8-sig"))
    for n in d["npcs"]:
        specs.append(spec(portrait_key(n.get("portrait") or str(n["id"])), bool(n.get("female")), n.get("role") or "", n.get("name") or ""))
# Dedektif: koyu kruvaze takım ve fötr
det = spec("dedektif", False, "komiser", "Dedektif")
# Baş dedektif (oyuncu): kruvaze takımın üstüne uzun yün palto, gerçek fötr, bot; koyu kömür tonu. Rütbesi paltodan ve fötrden okunur.
det.update(clothes=["elvs_male_shirt_tie_tucked1", "toigo_wool_pants", "punkduck_winter_coat", "fedora01", "toigo_ankle_boots_male"], tint=(0.15, 0.14, 0.14), age=age_val(38), muscle=0.6, height=0.62, hair="short01")
specs.append(det)
# Yardımcı dedektif Çetin: paltosuz, kahverengi tüvit takım ve kravat, melon şapka (1880'lerin sivil polis yardımcısı); daha açık, toprak tonu
cetin = spec("dedektif_helper", False, "komiser yardımcısı", "Yardımcı Dedektif Çetin")
cetin.update(clothes=["toigo_male_suit_tie_and_jacket", "culturalibre_cl_bowler_hat", "shoes01"], tint=(0.24, 0.19, 0.14), age=age_val(32), muscle=0.55, height=0.55, hair="short01")
specs.append(cetin)
# Kasabalılar için genel havuz (adlandırılmamış kişiler; dosya adı cinsiyet/çocuk bilgisini taşır)
pool = [(False, "çiftçi"), (False, "hamal"), (False, "bakkal"), (False, "yaşlı oduncu"), (False, "tütüncü"),
        (True, "dokumacı"), (True, "ev hanımı ağa"), (True, "yaşlı nine"), (True, "manav"),
        # 2026-12-30: herkes birbirine benzemesin — yaş, beden ve iş çeşidi
        (False, "genç çırak"), (False, "yaşlı dede emekli"), (False, "demirci"), (False, "hekim"), (False, "arabacı"), (False, "kahveci"),
        (False, "seyis"), (False, "telgraf memuru"), (False, "sahaf yaşlı"),
        (True, "genç kızı"), (True, "dul"), (True, "fırıncı"), (True, "öğretmen"), (True, "yaşlı nine dede"), (True, "çamaşırcı")]
for i, (fem, role) in enumerate(pool):
    sp = spec(("kadin_kasabali_%d" if fem else "erkek_kasabali_%d") % (i + 1), fem, role, "Kasabalı")
    # beden çeşitliliği: kilo ve boy uçlara da yayılsın
    sp["weight"] = round(0.3 + (h(sp["key"] + "W", 100) / 100) * 0.55, 2)
    sp["height"] = round(0.3 + (h(sp["key"] + "H", 100) / 100) * 0.55, 2)
    specs.append(sp)
json.dump(specs, open(out, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
print(len(specs), "karakter")
