# Web görsel listesi: wwwroot/images/towns altındaki bütün dosyalar -> wwwroot/js/image_manifest.js
# Web, olmayan bir görseli istemeden (404 gürültüsü) doğrudan kasabanın yedek kartına düşer.
# Yeni görsel eklendikçe yeniden çalıştır:  python scratch/make_image_manifest.py
import json, os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "wwwroot"))
files = []
for d, _, fs in os.walk(os.path.join(ROOT, "images", "towns")):
    for f in fs:
        if f.lower().endswith((".jpg", ".jpeg", ".png", ".webp", ".mp4")):
            files.append(os.path.relpath(os.path.join(d, f), ROOT).replace("\\", "/"))
files.sort()

js = """// Otomatik üretildi: python scratch/make_image_manifest.py (elle düzenleme)
// Kasaba görsellerinin listesi ve yardımcılar: window.imageExists(yol), window.resolveImg(yol, tür).
(function () {
    const list = %s;
    const set = new Set(list);
    const norm = p => (p || '').split('?')[0].replace(/^\\.?\\//, '');
    window.IMAGE_MANIFEST = set;
    /** Görsel gerçekten var mı? Liste dışındaki klasörler (images/towns dışı) için her zaman true. */
    window.imageExists = function (p) {
        const n = norm(p);
        if (!n.startsWith('images/towns/')) return true;
        return set.has(n);
    };
    const theme = p => p.includes('/karaorman/') ? ['#160a24', '#05020a', '#8a5bd0', '#cdb8f0'] : ['#2a0c06', '#0a0303', '#e0542a', '#e8b49a'];
    const svg = body => 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(body);
    /** Yedek kart: delil (büyüteç), portre (silüet), sahne (sis). */
    window.fallbackImg = function (p, kind) {
        const [a, b, c, t] = theme(p || '');
        const m = (p || '').match(/(\\d{3,4})/);
        const id = m ? m[1] : '';
        if (kind === 'portrait')
            return svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 300 400"><defs><radialGradient id="g" cx="50%%" cy="40%%" r="70%%"><stop offset="0" stop-color="${a}"/><stop offset="1" stop-color="${b}"/></radialGradient></defs><rect width="300" height="400" fill="url(#g)"/><circle cx="150" cy="150" r="58" fill="${c}" opacity="0.55"/><path d="M50 370 Q150 220 250 370 Z" fill="${c}" opacity="0.55"/><rect x="12" y="12" width="276" height="376" fill="none" stroke="${c}" stroke-width="3" stroke-dasharray="10 6"/></svg>`);
        if (kind === 'scene')
            return svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1600 900"><defs><linearGradient id="g" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="${b}"/><stop offset="1" stop-color="${a}"/></linearGradient></defs><rect width="1600" height="900" fill="url(#g)"/></svg>`);
        return svg(`<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 400"><defs><radialGradient id="g" cx="50%%" cy="45%%" r="65%%"><stop offset="0" stop-color="${a}"/><stop offset="1" stop-color="${b}"/></radialGradient></defs><rect width="400" height="400" fill="url(#g)"/><rect x="14" y="14" width="372" height="372" fill="none" stroke="${c}" stroke-width="3" stroke-dasharray="10 6"/><circle cx="185" cy="170" r="62" fill="none" stroke="${c}" stroke-width="14"/><line x1="230" y1="215" x2="292" y2="277" stroke="${c}" stroke-width="22" stroke-linecap="round"/><text x="200" y="340" text-anchor="middle" font-family="Georgia,serif" font-size="30" letter-spacing="4" fill="${t}">DELİL${id ? ' #' + id : ''}</text></svg>`);
    };
    /** Görsel varsa yolunu, yoksa yedek kartı döndürür. */
    window.resolveImg = function (p, kind) { return window.imageExists(p) ? p : window.fallbackImg(p, kind || 'clue'); };
})();
""" % json.dumps(files, ensure_ascii=False)
out = os.path.join(ROOT, "js", "image_manifest.js")
open(out, "w", encoding="utf-8").write(js)
print(len(files), "görsel ->", out)
