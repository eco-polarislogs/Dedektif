/**
 * KARAORMAN MOTORU — Kasaba #5, son dosya (1887, mor sisli çam ormanı)
 *
 * Diğer kasabalardan farkı:
 *  - Bina yok: orman bir patika ağıdır (kroki). Bir noktadaki iz bulununca yeni patika açılır.
 *  - Kurban yok, kayıp var: Kâtip Tevfik'in cesedi ancak Sis Bataklığı'nda bulunur; dava o zaman cinayete döner.
 *  - Her yürüyüş sisi kalınlaştırır. 9. adımda Çetin sise girer ve kaybolur; 16. adımda sis kapanır.
 *  - Suçlama panosu yok: dava "Gece Çizelgesi" ile kapanır. Herkes gece yarısı bulunduğu yere yerleştirilir;
 *    katil Ulu Çam'a konan kişidir. Çizelge iki kez doğrulanabilir (kaç kişinin doğru yerde olduğu söylenir).
 *  - Final: Kara Defter, dört eski davanın aynı ortaklığa bağlandığını ve zarfları Tevfik'in yazdığını gösterir.
 *
 * Veri: KaraormanStoryData.js (scratch/build_karaorman_story.py). Sunucu: /api/karaorman/*.
 * Görseller: docs/karaorman_gorsel_listesi.md; yoksa motor mor sisli yedek sahneler çizer.
 */
(function installKaraormanImageFallback() {
    const card = (label) => 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(
        `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 400"><defs><radialGradient id="g" cx="50%" cy="40%" r="70%">` +
        `<stop offset="0" stop-color="#2a1640"/><stop offset="1" stop-color="#07040c"/></radialGradient></defs>` +
        `<rect width="400" height="400" fill="url(#g)"/><rect x="14" y="14" width="372" height="372" fill="none" stroke="#8b5cf6" stroke-width="3" stroke-dasharray="10 6"/>` +
        `<path d="M200 70 L250 170 L225 170 L270 250 L240 250 L285 320 L115 320 L160 250 L130 250 L175 170 L150 170 Z" fill="#3b2163"/>` +
        `<text x="200" y="365" text-anchor="middle" font-family="Georgia,serif" font-size="26" letter-spacing="4" fill="#d8c8f5">${label}</text></svg>`);
    document.addEventListener('error', (e) => {
        const t = e.target;
        if (!t || t.tagName !== 'IMG') return;
        const src = t.getAttribute('src') || '';
        if (!src.includes('towns/karaorman/')) return;
        if (t.classList.contains('clue-thumbnail') || t.classList.contains('kr-bg-img')) { t.style.display = 'none'; return; }
        const m = src.match(/deliller\/(\d+)/);
        t.src = card(m ? 'DELİL #' + m[1] : 'KARAORMAN');
    }, true);
})();

window.KaraormanEngine = {
    IMG: 'images/towns/karaorman',
    FOG_LIMIT: 16,
    CETIN_GONE_AT: 9,
    st: null,

    S: function () { return window.KARAORMAN_STORY; },
    node: function (id) { return this.S().nodes.find(n => n.id === id); },
    suspectAt: function (nodeId) { return this.S().suspects.filter(s => s.id === nodeId); },
    guilty: function () { return Number(window.guiltyNpcId) || 0; },

    fresh: function () {
        const start = this.S().nodes.find(n => n.start).id;
        return { current: start, visited: new Set([start]), moves: 0, picked: new Set(), bodyFound: false, bodyText: '',
                 cetinGone: false, fogClosed: false, checksLeft: 2, placements: {}, finished: false };
    },

    init: function () {
        if (!this.S()) { console.error('Karaorman hikâye verisi yüklenmedi.'); return; }
        this.st = this.fresh();
        this.registerData();
        this.buildDom();
    },

    // ---------------------------------------------------------------- veri kaydı (konuşma ekranı NPC_DATA'yı okur)
    registerData: function () {
        window.NPC_DATA = window.NPC_DATA || {};
        const CATS = ['tanisma', 'derinlesme', 'yuzlestirme', 'baski', 'son'];
        this.questions = {};
        this.S().suspects.forEach(s => {
            const qs = s.rounds.flatMap((round, r) => round.map(([q, a]) => ({ q, a, difficulty: r + 1, category: CATS[r], round: r })));
            // Tanıklık: yanında olduğunu söylediği kişi katilse cevabı değişir (app.js guiltyResponse'u okur)
            if (s.vouchFor) {
                const vq = qs.find(q => q.round === 2);
                const other = this.S().suspects.find(x => x.npcId === s.vouchFor);
                if (vq && other) vq.guiltyResponse = { [other.npcId]: `*Bir an susar, sonra sesini alçaltır* Doğrusunu söyleyeyim... ${other.name.split(' ').slice(-2).join(' ')} gece yarısına doğru kalktı. Bir saat kadar yoktu. Döndüğünde soluk soluğaydı.` };
            }
            // Katilse baskı turunda ince bir ele veriş
            const q4 = qs.find(q => q.round === 3);
            if (q4) q4.guiltyResponse = Object.assign(q4.guiltyResponse || {}, { [s.npcId]: `${q4.a} *Bir an duraksar* ${s.nervous}` });
            this.questions[s.npcId] = qs;
            const portrait = window.resolveImg ? window.resolveImg(`${this.IMG}/npcler/npc_${s.npcId}.jpg`, 'portrait') : `${this.IMG}/npcler/npc_${s.npcId}.jpg`;
            window.NPC_DATA[s.npcId] = {
                id: s.npcId, name: s.name, gender: s.gender, age: s.age, role: s.role, building: s.title,
                portrait, img: portrait, bg: window.resolveImg ? window.resolveImg(`${this.IMG}/noktalar/${s.id}.jpg`, 'scene') : `${this.IMG}/noktalar/${s.id}.jpg`, talkBg: portrait,
                greeting: s.greeting, secret: s.secret, questions: qs.slice(0, 4), murderStory: s.murderStory
            };
        });
    },

    getQuestions: function (npcId, askedCount) {
        const pool = this.questions[npcId] || [];
        const round = Math.min(askedCount, 4);
        let list = pool.filter(q => q.round === round);
        if (list.length < 4) list = [...list, ...pool.filter(q => q.round !== round)];
        return list.slice(0, 4);
    },

    // ---------------------------------------------------------------- giriş: zarf + daktilo
    open: function () {
        window.currentActiveTown = 'karaorman';
        if (typeof window.startFreshTownCase === 'function') window.startFreshTownCase('karaorman');
        document.body.classList.remove('golge-sehir-theme', 'sisoren-theme', 'yikikkoy-theme');
        document.body.classList.add('karaorman-theme');
        this.st = this.fresh();
        // Orman haritası (öbür kasabalar gibi resimli harita): görsel + noktaların görüntüdeki yerleri. Yoksa eski şema kalır.
        if (!this.mapPos && (!window.imageExists || window.imageExists(`${this.IMG}/karaorman_map.jpg`)))
            fetch(`${this.IMG}/karaorman_map.json`).then(r => r.ok ? r.json() : null).then(j => { if (j) { this.mapPos = j; if (this.st) this.render(); } }).catch(() => {});
        fetch('/api/karaorman/reset', { method: 'POST' }).then(r => r.json()).then(d => {
            if (d && d.guiltyNpcId) {
                window.guiltyNpcId = d.guiltyNpcId;
                const k = ((window.KARAORMAN_STORY && window.KARAORMAN_STORY.suspects) || []).find(n => n.npcId === d.guiltyNpcId);
                console.log('🎲 Karaorman Rastgele Yeni Katil Belirlendi:', d.guiltyNpcId, k ? k.name : '');
                if (typeof guiltyNpcId !== 'undefined') guiltyNpcId = d.guiltyNpcId; // app.js'in kendi değişkeni
                if (window.townStates && window.townStates.karaorman) window.townStates.karaorman.guiltyNpcId = d.guiltyNpcId;
            }
        }).catch(e => console.error('Karaorman sıfırlama hatası:', e));
        document.getElementById('world-map-screen')?.classList.add('hidden');
        this.showIntro();
    },

    showIntro: function () {
        const S = this.S();
        const el = document.getElementById('kr-intro');
        el.classList.remove('hidden');
        el.innerHTML = `
            <div class="kr-envelope">
                <div class="kr-env-stamp">T.</div>
                <div class="kr-env-label">BEŞİNCİ ZARF</div>
                <pre class="kr-env-text">${S.envelopeText}</pre>
                <div class="kr-keepsakes">${S.keepsakes.map(k => `<div class="kr-keep"><i class="fa-solid fa-stamp"></i><b>${k.town}</b><span>${k.item}</span><em>Mühür: ${k.stamp}</em></div>`).join('')}</div>
                <button class="btn kr-btn" id="kr-env-next"><i class="fa-solid fa-book-open"></i> Dosyayı Aç</button>
            </div>`;
        document.getElementById('kr-env-next').onclick = () => this.typeStory();
    },

    typeStory: function () {
        const el = document.getElementById('kr-intro');
        el.innerHTML = `<div class="kr-story"><div class="kr-story-badge"><i class="fa-solid fa-tree"></i> VAKA DOSYASI #601 — KARAORMAN — SON DOSYA</div>
            <div class="kr-story-text" id="kr-story-text"></div>
            <button class="btn kr-btn hidden" id="kr-story-go"><i class="fa-solid fa-person-hiking"></i> Sise Gir</button>
            <button class="btn btn-outline kr-skip" id="kr-story-skip">Atla</button></div>`;
        const text = this.S().storyIntroText, out = document.getElementById('kr-story-text');
        let i = 0;
        const done = () => { clearInterval(this._tw); out.textContent = text; document.getElementById('kr-story-go').classList.remove('hidden'); };
        this._tw = setInterval(() => { out.textContent = text.slice(0, ++i); if (i >= text.length) done(); }, 22);
        document.getElementById('kr-story-skip').onclick = done;
        document.getElementById('kr-story-go').onclick = () => { el.classList.add('hidden'); this.enterForest(); };
    },

    enterForest: function () {
        document.getElementById('kr-screen').classList.remove('hidden');
        this.render();
        this.openScene(this.st.current);
        setTimeout(() => this.say('cetin', 'Amirim, kampa vardık. Tevfik\'in yatağı şurada, boş. Orman bizi izlerle götürecek: bir iz bulmadan yeni patika görünmüyor. Sis de her adımda kalınlaşıyor, dikkatli yürüyelim.'), 600);
    },

    // ---------------------------------------------------------------- konuşmacılar
    say: function (who, text, key) {
        if (typeof window.showCinematicHelper !== 'function') return;
        // Gecikmeli mesajlar ormandan çıkıldıktan sonra başka kasabada görünmesin (dönüş mesajı hariç)
        if (window.currentActiveTown !== 'karaorman' && key !== 'world_map_karaorman_solved') return;
        const st = this.st;
        if (who === 'cetin' && st.cetinGone) who = 'ic';
        const info = who === 'ic'
            ? { speaker: 'ic', speakerName: 'İÇ SES — DEDEKTİF', avatar: 'images/dedektif_helper.png', theme: 'karaorman-inner' }
            : { speaker: 'cetin', speakerName: 'YARDIMCI DEDEKTİF ÇETİN', avatar: 'images/dedektif_helper.png', theme: 'cetin-speaking' };
        window.showCinematicHelper(text, false, key || ('kr_' + Date.now()), false, info);
    },

    // ---------------------------------------------------------------- kroki
    edgeOpen: function ([, , key]) { return key === null || this.st.picked.has(key); },
    neighbours: function (id) {
        return this.S().edges.filter(e => (e[0] === id || e[1] === id) && this.edgeOpen(e)).map(e => e[0] === id ? e[1] : e[0]);
    },
    known: function () {
        const k = new Set(this.st.visited);
        this.st.visited.forEach(v => this.neighbours(v).forEach(n => k.add(n)));
        return k;
    },

    render: function () {
        const st = this.st, S = this.S(), known = this.known(), reach = new Set(this.neighbours(st.current));
        const map = document.getElementById('kr-map');
        // Alt %22'lik şerit konuşma kutusunun altında kalır: kroki üst bölgeye sıkıştırılır
        const P = this.mapPos;
        const Y = y => (12 + y * 0.66).toFixed(1);
        const NX = n => P && P[n.id] ? P[n.id][0] : n.x;
        const NY = n => P && P[n.id] ? P[n.id][1] : Y(n.y);
        map.classList.toggle('kr-has-map', !!P);
        map.style.backgroundImage = P ? `linear-gradient(rgba(12, 6, 22, 0.25), rgba(12, 6, 22, 0.45)), url('${this.IMG}/karaorman_map.jpg')` : '';
        const lines = S.edges.filter(e => this.edgeOpen(e) && known.has(e[0]) && known.has(e[1])).map(([a, b]) => {
            const A = this.node(a), B = this.node(b);
            const walked = st.visited.has(a) && st.visited.has(b);
            return `<line x1="${NX(A)}" y1="${NY(A)}" x2="${NX(B)}" y2="${NY(B)}" class="kr-path ${walked ? 'walked' : ''}"/>`;
        }).join('');
        map.innerHTML = `<svg class="kr-svg" viewBox="0 0 100 100" preserveAspectRatio="none">${lines}</svg>` +
            S.nodes.filter(n => known.has(n.id)).map(n => {
                const cls = n.id === st.current ? 'current' : st.visited.has(n.id) ? 'visited' : reach.has(n.id) ? 'reachable' : 'far';
                return `<button class="kr-node ${cls}" style="left:${NX(n)}%;top:${NY(n)}%" data-node="${n.id}" title="${n.title}">
                    <i class="${n.icon}"></i><span>${st.visited.has(n.id) ? n.title : '???'}</span></button>`;
            }).join('');
        map.querySelectorAll('.kr-node').forEach(b => b.onclick = () => this.moveTo(b.dataset.node));

        const fog = Math.min(1, st.moves / this.FOG_LIMIT);
        document.getElementById('kr-fog').style.opacity = (0.15 + fog * 0.75).toFixed(2);
        const left = Math.max(0, this.FOG_LIMIT - st.moves);
        document.getElementById('kr-hud').innerHTML = `
            <div class="kr-hud-item"><i class="fa-solid fa-smog"></i> <b>${st.fogClosed ? 'SİS KAPANDI' : 'SİS'}</b><small>${st.fogClosed ? 'Çizelgeyi doldurun' : `Kapanmasına ${left} adım`}</small></div>
            <div class="kr-hud-item ${st.cetinGone ? 'kr-lost' : ''}"><i class="fa-solid fa-user"></i> <b>ÇETİN</b><small>${st.cetinGone ? 'Sisin içinde kayboldu' : 'Yanınızda'}</small></div>
            <div class="kr-hud-item"><i class="fa-solid fa-skull"></i> <b>TEVFİK</b><small>${st.bodyFound ? 'Ölü bulundu' : 'Kayıp'}</small></div>`;
        const tl = document.getElementById('kr-timeline-btn');
        tl.disabled = !st.bodyFound;
        tl.title = st.bodyFound ? 'Gece yarısı kim neredeydi?' : 'Önce Tevfik bulunmalı';
    },

    moveTo: function (id) {
        const st = this.st;
        if (st.finished) return;
        if (id === st.current) { this.openScene(id); return; }
        if (st.fogClosed) { this.say('ic', 'Sis kapandı. Bir adım daha atarsam ben de kaybolurum. Elimdekilerle çizelgeyi doldurmalıyım.'); this.openTimeline(); return; }
        if (!this.neighbours(st.current).includes(id)) {
            this.say('cetin', 'Oraya buradan patika yok amirim. Önce bulunduğumuz yerin yakınlarına bakalım.', 'kr_noway');
            return;
        }
        st.moves++; st.current = id; st.visited.add(id);
        this.render();
        this.openScene(id);
        this.afterMove();
    },

    afterMove: function () {
        const st = this.st;
        if (st.moves === this.CETIN_GONE_AT && !st.cetinGone) {
            this.say('cetin', 'Amirim, derenin öbür yakasında bir fener ışığı gördüm. Ben bakıp geliyorum, siz izi bırakmayın! ...Amirim?');
            setTimeout(() => { st.cetinGone = true; this.render(); this.say('ic', 'Çetin sise girdi ve dönmedi. Sesimi duymuyor. Bundan sonra yalnızım. Ya katili bulacağım ya da bu orman ikimizi de yutacak.'); }, 5200);
        }
        if (st.moves >= this.FOG_LIMIT && !st.fogClosed) {
            st.fogClosed = true; this.render();
            setTimeout(() => {
                this.say('ic', 'Sis kapandı. Ağaçları bile göremiyorum. Elimdekilerle gece yarısını yeniden kurmalıyım.');
                if (st.bodyFound) this.openTimeline();
            }, 900);
        } else if (st.moves === this.FOG_LIMIT - 3) {
            setTimeout(() => this.say('ic', 'Sis dizlerime çıktı. Üç adım daha atabilirim, sonra yol kaybolur.'), 700);
        }
    },

    // ---------------------------------------------------------------- sahne (orman noktası)
    clueText: function (c) {
        const [id, name, desc] = c;
        const S = this.S(), g = this.guilty();
        const dyn = S.dynamicClues[String(id)];
        if (dyn) {
            const hit = dyn.guilty ? dyn.guilty === g : (dyn.pair || []).includes(g);
            return hit ? dyn.ifGuilty : dyn.innocent;
        }
        if (id === 6992) {
            const k = S.suspects.find(s => s.npcId === g);
            return `Çamın dibindeki ezilmiş otların arasında: ${k ? k.trace : 'silinmiş izler'}. Biri burada uzun süre durmuş, sonra bataklığa doğru inmiş.`;
        }
        return desc;
    },

    clueObj: function (id, name, desc, owner) {
        return { id, name, desc, img: window.resolveImg ? window.resolveImg(`${this.IMG}/deliller/${id}.jpg`, 'clue') : `${this.IMG}/deliller/${id}.jpg`, relatedNPCId: owner || 0, town: 'karaorman', fingerprintSpot: null, bloodSpot: null };
    },

    openScene: function (id) {
        const n = this.node(id), st = this.st;
        const people = this.suspectAt(id);
        const clues = [
            ...n.clues.map(c => this.clueObj(c[0], c[1], this.clueText(c), 0)),
            ...people.flatMap(s => s.clues.map((c, i) => this.clueObj(s.npcId * 10 + i + 1, c[0], c[1], s.npcId)))
        ];
        const el = document.getElementById('kr-scene');
        el.innerHTML = `
            <div class="kr-scene-bg"><img class="kr-bg-img" src="${window.resolveImg ? window.resolveImg(`${this.IMG}/noktalar/${id}.jpg`, 'scene') : `${this.IMG}/noktalar/${id}.jpg`}" alt=""></div>
            <div class="kr-scene-body">
                <div class="kr-scene-title"><i class="${n.icon}"></i> ${n.title}</div>
                <p class="kr-scene-desc">${n.desc}</p>
                ${people.map(s => `
                    <div class="kr-person">
                        <img src="${window.resolveImg ? window.resolveImg(`${this.IMG}/npcler/npc_${s.npcId}.jpg`, 'portrait') : `${this.IMG}/npcler/npc_${s.npcId}.jpg`}" alt="" onerror="this.outerHTML='<div class=&quot;kr-face&quot;><i class=&quot;fa-solid fa-user-secret&quot;></i></div>'">
                        <div><b>${s.name}</b><small>${s.role}</small><em>"${s.greeting}"</em></div>
                        <button class="btn kr-btn" data-talk="${s.npcId}"><i class="fa-solid fa-comments"></i> Konuş</button>
                    </div>`).join('')}
                <div class="kr-clues">${clues.map(c => `
                    <button class="kr-clue ${st.picked.has(c.id) ? 'seen' : ''}" data-clue="${c.id}">
                        <i class="fa-solid ${st.picked.has(c.id) ? 'fa-check' : 'fa-magnifying-glass'}"></i> ${st.picked.has(c.id) ? c.name : 'İncelenmemiş iz'}
                    </button>`).join('')}</div>
            </div>`;
        el.querySelectorAll('[data-talk]').forEach(b => b.onclick = () => window.openNpcTalk && window.openNpcTalk(Number(b.dataset.talk)));
        el.querySelectorAll('[data-clue]').forEach(b => b.onclick = () => {
            const c = clues.find(x => x.id === Number(b.dataset.clue));
            this.inspect(c);
        });
    },

    inspect: function (c) {
        const st = this.st, first = !st.picked.has(c.id);
        st.picked.add(c.id);
        if (typeof window.openBuildingClueModal === 'function') window.openBuildingClueModal(c, c.relatedNPCId);
        this.openScene(st.current);
        this.render();
        if (!first) return;
        const opened = this.S().edges.filter(e => e[2] === c.id);
        if (opened.length) {
            const to = opened.map(e => this.node(e[0] === st.current ? e[1] : e[0]));
            setTimeout(() => this.say('cetin', `Amirim, bu iz bir yere gidiyor! Krokide yeni bir patika belirdi.`, 'kr_path_' + c.id), 900);
        }
        if (c.id === 6981) this.findBody();
        if (c.id === 6921) setTimeout(() => this.say('cetin', 'Osman Bey... Ekrem Bey... Halil... Amirim, bunlar bizim kurbanlarımız! Bu sayfa nasıl bir kömür ocağına düştü?'), 900);
        if (c.id === 6991) setTimeout(() => this.say('ic', 'Zarfları o yazmış. Dört kasabaya beni gönderen Tevfik\'miş. Ve beşinci zarfı, ölmeden önce yazmış... Beni buraya kendi katilini bulmam için çağırmış.'), 900);
    },

    findBody: function () {
        const st = this.st;
        st.bodyFound = true;
        this.render();
        fetch('/api/karaorman/body').then(r => r.json()).then(d => {
            st.bodyText = d.text || '';
            setTimeout(() => this.say('cetin', `Bu artık bir kayıp dosyası değil amirim. ${st.bodyText}`), 1200);
        }).catch(() => {});
        setTimeout(() => this.say('ic', 'Gece Çizelgesi açıldı. Kim gece yarısı neredeydi? Biri yalan söylüyor ve o yalan Ulu Çam\'da bitiyor.'), 9000);
    },

    // ---------------------------------------------------------------- gece çizelgesi
    openTimeline: function () {
        const st = this.st, S = this.S();
        if (!st.bodyFound) { this.say('cetin', 'Önce Tevfik\'i bulmalıyız amirim. Ceset olmadan cinayet olmaz.'); return; }
        const places = S.nodes.filter(n => st.visited.has(n.id));
        document.getElementById('cinematic-helper-box')?.classList.add('hidden'); // konuşma kutusu çizelgenin önüne geçmesin
        const el = document.getElementById('kr-timeline');
        el.classList.remove('hidden');
        el.innerHTML = `
            <div class="kr-tl-box">
                <button class="kr-tl-close" id="kr-tl-close"><i class="fa-solid fa-xmark"></i></button>
                <h2><i class="fa-solid fa-clock"></i> GECE ÇİZELGESİ — GECE YARISI</h2>
                <p class="kr-tl-sub">Herkesi gece yarısı bulunduğu yere yerleştirin. Tevfik ${this.node(S.murderNode) && st.visited.has(S.murderNode) ? 'Ulu Çam\'da' : 'bir yerde'} öldürüldü. Oraya kimi koyarsanız, onu suçlamış olursunuz.</p>
                ${st.bodyText ? `<div class="kr-tl-autopsy"><i class="fa-solid fa-file-medical"></i> ${st.bodyText}</div>` : ''}
                <div class="kr-tl-rows">${S.suspects.map(s => `
                    <label class="kr-tl-row"><span><b>${s.name}</b><small>${s.role}</small></span>
                        <select data-npc="${s.npcId}"><option value="">— nerede? —</option>${places.map(p => `<option value="${p.id}" ${st.placements[s.npcId] === p.id ? 'selected' : ''}>${p.title}</option>`).join('')}</select>
                    </label>`).join('')}</div>
                <div class="kr-tl-result" id="kr-tl-result"></div>
                <div class="kr-tl-actions">
                    <button class="btn btn-outline" id="kr-tl-check" ${st.checksLeft ? '' : 'disabled'}><i class="fa-solid fa-scale-balanced"></i> Çizelgeyi Doğrula (${st.checksLeft} hak)</button>
                    <button class="btn btn-danger" id="kr-tl-final"><i class="fa-solid fa-gavel"></i> Dosyayı Kapat</button>
                </div>
            </div>`;
        el.querySelectorAll('select').forEach(s => s.onchange = () => { st.placements[s.dataset.npc] = s.value; });
        document.getElementById('kr-tl-close').onclick = () => el.classList.add('hidden');
        document.getElementById('kr-tl-check').onclick = () => this.checkTimeline(false);
        document.getElementById('kr-tl-final').onclick = () => {
            const missing = S.suspects.filter(s => !st.placements[s.npcId]).length;
            if (missing) { document.getElementById('kr-tl-result').textContent = `${missing} kişi henüz yerleştirilmedi.`; return; }
            this.checkTimeline(true);
        };
    },

    checkTimeline: function (final) {
        const st = this.st;
        if (!final && st.checksLeft <= 0) return;
        fetch('/api/karaorman/timeline', {
            method: 'POST', headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ Placements: Object.fromEntries(Object.entries(st.placements).map(([k, v]) => [String(k), v])), Final: final })
        }).then(r => r.json()).then(d => {
            if (!final) {
                st.checksLeft--;
                document.getElementById('kr-tl-result').innerHTML = `<i class="fa-solid fa-feather"></i> ${d.total} kişiden <b>${d.correct}</b> tanesi doğru yerde. Hangileri olduğunu orman söylemez.`;
                const btn = document.getElementById('kr-tl-check');
                btn.innerHTML = `<i class="fa-solid fa-scale-balanced"></i> Çizelgeyi Doğrula (${st.checksLeft} hak)`;
                btn.disabled = st.checksLeft <= 0;
                return;
            }
            document.getElementById('kr-timeline').classList.add('hidden');
            this.finale(d);
        }).catch(() => { document.getElementById('kr-tl-result').textContent = 'Sunucuya ulaşılamadı.'; });
    },

    // ---------------------------------------------------------------- final
    finale: function (d) {
        const st = this.st, S = this.S();
        st.finished = true;
        if (typeof window.playJudgeGavelTripleStrike === 'function') window.playJudgeGavelTripleStrike();
        const ok = !!d.solved;
        const cards = ok ? [
            { icon: 'fa-gavel', title: 'ÇİZELGE DOĞRU', body: `Gece yarısı Ulu Çam'da tek bir kişi vardı: <b>${d.guiltyName}</b>.<br><br><i>"${d.guiltyLine}"</i>` },
            { icon: 'fa-book-skull', title: 'O GECENİN HİKÂYESİ', body: d.murderStory },
            { icon: 'fa-book', title: 'KARA DEFTER', body: `Defterde dört isim, dört mühür: ${S.keepsakes.map(k => `<b>${k.victim}</b> (${k.town})`).join(', ')}. Hepsi Karaorman Kereste Ortaklığı adına toplanmış paralar. Son sayfada beş zarfın taslağı, hepsi Tevfik'in el yazısıyla.<br><br>Dört kasabaya sizi o göndermişti. Her birinde bir ortağın günahı açığa çıktı. Beşinci zarfı ölmeden önce yazdı: <i>"Gelmezsem beni sis aldı demektir. O zaman da gelin."</i>` },
            { icon: 'fa-person-walking', title: 'SİS AÇILIYOR', body: st.cetinGone
                ? 'Şafak söküyor. Sisin içinden bir fener ışığı yaklaşıyor. Çamurlu, titreyen, ama sağ: Çetin.<br><br><i>"Amirim... bütün gece bir fenerin peşinden yürüdüm. Sonunda anladım, fener bendim; beni geri getiren sizin sesinizdi."</i>'
                : 'Şafak söküyor. Çetin omzunuza dokunuyor: <i>"Bitti mi amirim?"</i><br><br>Bitti.' },
            { icon: 'fa-flag-checkered', title: 'BEŞ KASABA. BEŞ DOSYA.', body: 'Gizemli Kasaba. Gölgeşehir. Sisören. Yıkıkköy. Karaorman.<br><br>Ortaklık dağıldı. Ulu Çam yerinde duruyor. Bir kâtibin mürekkebi, beş kasabanın susturduğu her şeyi yazdı.<br><br><b>DAVA KAPANDI.</b>' }
        ] : [
            { icon: 'fa-skull-crossbones', title: 'ÇİZELGE YANLIŞ', body: `Ulu Çam'ın dibinde gece yarısı bulunan kişi sizin gösterdiğiniz değildi. Gerçek katil: <b>${d.guiltyName}</b>. (${d.total} kişiden ${d.correct}'i doğru yerdeydi.)` },
            { icon: 'fa-book-skull', title: 'O GECENİN HİKÂYESİ', body: d.murderStory },
            { icon: 'fa-smog', title: 'FAİLİ MEÇHUL', body: (st.cetinGone ? 'Çetin sisin içinden dönmedi. ' : '') + 'Kafile şafakla yola çıktı; katil onlarla birlikte gitti. Dosyanın kapağına kırmızı bir damga basıldı: <b>FAİLİ MEÇHUL</b>.<br><br>Ama orman bekler. Sis her gece yeniden iner.' }
        ];
        document.getElementById('cinematic-helper-box')?.classList.add('hidden');
        const el = document.getElementById('kr-finale');
        el.classList.remove('hidden');
        el.classList.toggle('kr-fail', !ok);
        let i = 0;
        const show = () => {
            const c = cards[i], last = i === cards.length - 1;
            el.innerHTML = `<div class="kr-final-card">
                <i class="fa-solid ${c.icon} kr-final-icon"></i><h2>${c.title}</h2><div class="kr-final-body">${c.body}</div>
                <div class="kr-final-actions">${last
                    ? (ok ? '<button class="btn kr-btn" id="kr-final-exit"><i class="fa-solid fa-map"></i> Bölge Haritasına Dön</button>'
                          : '<button class="btn kr-btn" id="kr-final-retry"><i class="fa-solid fa-rotate-right"></i> Sise Yeniden Gir</button><button class="btn btn-outline" id="kr-final-exit">Haritaya Dön</button>')
                    : '<button class="btn kr-btn" id="kr-final-next">Devam <i class="fa-solid fa-arrow-right"></i></button>'}</div></div>`;
            document.getElementById('kr-final-next')?.addEventListener('click', () => { i++; show(); });
            document.getElementById('kr-final-exit')?.addEventListener('click', () => this.exit());
            document.getElementById('kr-final-retry')?.addEventListener('click', () => { el.classList.add('hidden'); this.open(); document.getElementById('kr-screen').classList.add('hidden'); });
        };
        show();
        if (ok && typeof window.markTownSolved === 'function') window.markTownSolved('karaorman');
    },

    exit: function () {
        ['kr-screen', 'kr-finale', 'kr-timeline', 'kr-intro'].forEach(id => document.getElementById(id)?.classList.add('hidden'));
        document.body.classList.remove('karaorman-theme');
        window.currentActiveTown = 'gizemli';
        document.getElementById('world-map-screen')?.classList.remove('hidden');
        if (typeof window.applyTownProgression === 'function') window.applyTownProgression();
        if (window.karaormanSolved) setTimeout(() => this.say('cetin', 'Beş dosya da kapandı amirim. Artık gerçekten eve dönebiliriz.', 'world_map_karaorman_solved'), 800);
    },

    // ---------------------------------------------------------------- DOM
    buildDom: function () {
        if (document.getElementById('kr-screen')) return;
        const wrap = document.createElement('div');
        wrap.innerHTML = `
            <div id="kr-intro" class="kr-overlay hidden"></div>
            <div id="kr-screen" class="kr-screen hidden">
                <div id="kr-map" class="kr-map"></div>
                <div id="kr-fog" class="kr-fog"></div>
                <div id="kr-hud" class="kr-hud"></div>
                <div id="kr-scene" class="kr-scene"></div>
                <div class="kr-toolbar">
                    <button class="btn kr-btn" id="kr-timeline-btn" disabled><i class="fa-solid fa-clock"></i> Gece Çizelgesi</button>
                    <button class="btn btn-outline" id="kr-bag-btn"><i class="fa-solid fa-briefcase"></i> Çanta</button>
                    <button class="btn btn-outline" id="kr-exit-btn"><i class="fa-solid fa-map"></i> Bölge Haritası</button>
                </div>
            </div>
            <div id="kr-timeline" class="kr-overlay hidden"></div>
            <div id="kr-finale" class="kr-overlay hidden"></div>`;
        while (wrap.firstElementChild) document.body.appendChild(wrap.firstElementChild);
        document.getElementById('kr-timeline-btn').onclick = () => this.openTimeline();
        document.getElementById('kr-bag-btn').onclick = () => document.getElementById('open-bag-btn')?.click();
        document.getElementById('kr-exit-btn').onclick = () => {
            if (confirm('Ormandan çıkarsanız bu soruşturma kapanır; döndüğünüzde yeni bir gece başlar. Çıkılsın mı?')) this.exit();
        };
    }
};

if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', () => window.KaraormanEngine.init());
else window.KaraormanEngine.init();
