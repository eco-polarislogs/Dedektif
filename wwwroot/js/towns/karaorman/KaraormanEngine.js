/**
 * KARAORMAN MOTORU — Kasaba #5, son dosya (1887, mor sisli çam ormanı)
 *
 * Görünüm ve akış öbür kasabalarla ORTAK: mühürlü görev zarfı, daktilo hikâye girişi (story-intro-screen),
 * resimli kasaba haritası (town-map-screen) üzerinde bina etiketi gibi duran orman noktaları, ortak iç mekân ekranı
 * (interior-screen) ile delil arama ve "Konuş", ortak sorgu, çanta ve laboratuvar. Tema: css/towns/karaorman/karaorman_town.css.
 *
 * Karaorman'ın kendi kuralları korunur:
 *  - Orman bir patika ağıdır: bir noktadaki iz bulununca yeni patika (ve yeni nokta) haritada belirir.
 *  - Kurban yok, kayıp var: Kâtip Tevfik'in cesedi ancak Sis Bataklığı'nda bulunur; dava o zaman cinayete döner.
 *  - Her yeni noktaya yürüyüş sisi kalınlaştırır. 9. adımda Çetin sise girer ve kaybolur; 16. adımda sis kapanır.
 *  - BULDUM yerine "Gece Çizelgesi": herkes gece yarısı bulunduğu yere yerleştirilir; katil Ulu Çam'a konan kişidir.
 *    Çizelge iki kez doğrulanabilir. Final: Kara Defter, dört eski davanın aynı ortaklığa bağlandığını gösterir.
 *
 * Veri: KaraormanStoryData.js (scratch/build_karaorman_story.py). Sunucu: /api/karaorman/*.
 * Harita: images/towns/karaorman/karaorman_map.jpg + karaorman_map.json (noktaların görüntüdeki yerleri, 3D oyundan çekildi).
 */
(function installKaraormanImageFallback() {
    document.addEventListener('error', (e) => {
        const t = e.target;
        if (!t || t.tagName !== 'IMG') return;
        const src = t.getAttribute('src') || '';
        if (!src.includes('towns/karaorman/')) return;
        if (t.classList.contains('clue-thumbnail')) { t.style.display = 'none'; return; }
        if (window.fallbackImg) t.src = window.fallbackImg(src, src.includes('/npcler/') ? 'portrait' : src.includes('/noktalar/') ? 'scene' : 'clue');
    }, true);
})();

window.KaraormanEngine = {
    IMG: 'images/towns/karaorman',
    FOG_LIMIT: 16,
    CETIN_GONE_AT: 9,
    PLACE_ID_BASE: 690,          // şüphelisi olmayan orman noktalarının "bina" numarası (690 + sıra)
    st: null,
    mapPos: null,

    S: function () { return window.KARAORMAN_STORY; },
    node: function (id) { return this.S().nodes.find(n => n.id === id); },
    suspectAt: function (nodeId) { return this.S().suspects.filter(s => s.id === nodeId); },
    guilty: function () { return Number(window.guiltyNpcId) || 0; },
    img: function (rel, kind) { const p = `${this.IMG}/${rel}`; return window.resolveImg ? window.resolveImg(p, kind) : p; },
    /** Noktanın ortak ekranlardaki numarası: şüphelisi varsa onun numarası, yoksa 690 + sıra. */
    placeId: function (nodeId) {
        const s = this.suspectAt(nodeId)[0];
        return s ? s.npcId : this.PLACE_ID_BASE + this.S().nodes.findIndex(n => n.id === nodeId);
    },

    fresh: function () {
        const start = this.S().nodes.find(n => n.start).id;
        return { current: start, visited: new Set([start]), moves: 0, picked: new Set(), bodyFound: false, bodyText: '',
                 cetinGone: false, fogClosed: false, checksLeft: 2, placements: {}, finished: false, introDone: false };
    },

    init: function () {
        if (!this.S()) { console.error('Karaorman hikâye verisi yüklenmedi.'); return; }
        this.st = this.fresh();
        this.registerData();
        this.buildDom();
    },

    // ---------------------------------------------------------------- veri kaydı (sorgu ekranı NPC_DATA'yı, çıkış uyarısı SCENE_OBJECTS'i okur)
    registerData: function () {
        window.NPC_DATA = window.NPC_DATA || {};
        window.SCENE_OBJECTS = window.SCENE_OBJECTS || {};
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
            const portrait = this.img(`npcler/npc_${s.npcId}.jpg`, 'portrait');
            window.NPC_DATA[s.npcId] = {
                id: s.npcId, name: s.name, gender: s.gender, age: s.age, role: s.role, building: s.title,
                portrait, img: portrait, bg: this.img(`noktalar/${s.id}.jpg`, 'scene'), talkBg: portrait,
                greeting: s.greeting, secret: s.secret, questions: qs.slice(0, 4), murderStory: s.murderStory
            };
        });
        this.S().nodes.forEach(n => { window.SCENE_OBJECTS[this.placeId(n.id)] = this.cluesAt(n.id); });
    },

    getQuestions: function (npcId, askedCount) {
        const pool = this.questions[npcId] || [];
        const round = Math.min(askedCount, 4);
        let list = pool.filter(q => q.round === round);
        if (list.length < 4) list = [...list, ...pool.filter(q => q.round !== round)];
        return list.slice(0, 4);
    },

    // ---------------------------------------------------------------- 1. giriş: mühürlü zarf (öbür kasabalardaki gibi)
    open: function () {
        window.currentActiveTown = 'karaorman';
        if (typeof window.startFreshTownCase === 'function') window.startFreshTownCase('karaorman');
        document.body.classList.remove('theme-golge', 'theme-gizemli', 'golge-sehir-theme', 'sisoren-theme', 'yikikkoy-theme');
        document.body.classList.add('karaorman-theme');
        this.st = this.fresh();
        this.registerData();
        if (!this.mapPos) fetch(`${this.IMG}/karaorman_map.json`).then(r => r.ok ? r.json() : null).then(j => { if (j) { this.mapPos = j; if (this.isOnMap()) this.applyState(); } }).catch(() => {});
        fetch('/api/karaorman/reset', { method: 'POST' }).then(r => r.json()).then(d => {
            if (d && d.guiltyNpcId) {
                window.guiltyNpcId = d.guiltyNpcId;
                const k = (this.S().suspects || []).find(n => n.npcId === d.guiltyNpcId);
                console.log('🎲 Karaorman Rastgele Yeni Katil Belirlendi:', d.guiltyNpcId, k ? k.name : '');
                if (typeof guiltyNpcId !== 'undefined') guiltyNpcId = d.guiltyNpcId; // app.js'in kendi değişkeni
                if (window.townStates && window.townStates.karaorman) window.townStates.karaorman.guiltyNpcId = d.guiltyNpcId;
            }
        }).catch(e => console.error('Karaorman sıfırlama hatası:', e));
        document.getElementById('world-map-screen')?.classList.add('hidden');
        this.showEnvelope();
    },

    createEnvelopeModal: function () {
        document.getElementById('karaorman-success-modal')?.remove();
        const S = this.S();
        const modal = document.createElement('div');
        modal.id = 'karaorman-success-modal';
        modal.className = 'envelope-modal-backdrop hidden';
        modal.innerHTML = `
            <div class="envelope-scene karaorman-envelope-scene">
                <div class="envelope-wrapper" id="karaorman-envelope-wrapper">
                    <div class="envelope-base">
                        <div class="envelope-top-flap" id="karaorman-envelope-top-flap"></div>
                        <div class="envelope-pocket"></div>
                        <div class="envelope-letter-card karaorman-letter-card" id="karaorman-envelope-letter-card">
                            <div class="envelope-stamp-badge"><i class="fa-solid fa-ribbon"></i> BEŞİNCİ ZARF — GÖNDEREN: "T."</div>
                            <h2 class="letter-title">DÖRT DOSYA KAPANDI</h2>
                            <div class="letter-subtitle">VAKA #601 — KARAORMAN — SON DOSYA</div>
                            <div class="letter-divider"></div>
                            <p class="letter-body" style="white-space:pre-line">${S.envelopeText}</p>
                            <div class="kr-keepsakes">${(S.keepsakes || []).map(k => `<div class="kr-keep"><i class="fa-solid fa-stamp"></i><b>${k.town}</b><span>${k.item}</span></div>`).join('')}</div>
                            <button id="karaorman-envelope-accept-btn" class="letter-accept-btn karaorman-accept-btn">
                                ZARFI CEBİNE KOY VE KARAORMAN'A GİT <i class="fa-solid fa-arrow-right"></i>
                            </button>
                        </div>
                    </div>
                    <div class="wax-seal karaorman-wax-seal" id="karaorman-envelope-wax-seal" title="Mührü Kır ve Zarfı Aç">
                        <i class="fa-solid fa-stamp"></i>
                        <span>AÇ</span>
                    </div>
                </div>
                <div class="envelope-prompt-text" id="karaorman-envelope-prompt-text">
                    <i class="fa-solid fa-hand-pointer"></i> Mor mührün üzerine tıklayarak zarfı açın!
                </div>
            </div>`;
        document.body.appendChild(modal);
        const seal = document.getElementById('karaorman-envelope-wax-seal');
        const flap = document.getElementById('karaorman-envelope-top-flap');
        const card = document.getElementById('karaorman-envelope-letter-card');
        const prompt = document.getElementById('karaorman-envelope-prompt-text');
        const openEnvelope = () => {
            seal?.classList.add('broken'); flap?.classList.add('opened');
            if (prompt) prompt.style.display = 'none';
            const creak = document.getElementById('door-creak'); if (typeof window.playSound === 'function' && creak) window.playSound(creak, 0.4);
            setTimeout(() => card?.classList.add('slid-out'), 600);
        };
        seal?.addEventListener('click', openEnvelope);
        document.getElementById('karaorman-envelope-wrapper')?.addEventListener('click', () => { if (!flap?.classList.contains('opened')) openEnvelope(); });
        document.getElementById('karaorman-envelope-accept-btn')?.addEventListener('click', (e) => {
            e.stopPropagation();
            modal.classList.add('hidden');
            this.showStoryIntro();
        });
    },

    showEnvelope: function () {
        this.createEnvelopeModal();
        const modal = document.getElementById('karaorman-success-modal');
        modal.classList.remove('hidden');
        setTimeout(() => { const s = document.getElementById('karaorman-envelope-wax-seal'); if (s && !s.classList.contains('broken')) s.click(); }, 1000);
    },

    // ---------------------------------------------------------------- 2. daktilo hikâye girişi (ortak ekran)
    showStoryIntro: function () {
        window.currentActiveTown = 'karaorman';
        document.body.classList.add('karaorman-theme');
        const world = document.getElementById('world-map-screen');
        const story = document.getElementById('story-intro-screen');
        const textEl = document.getElementById('typewriter-text');
        const continueBtn = document.getElementById('story-continue-btn');
        const skipBtn = document.getElementById('skip-story-btn');
        const cursor = document.querySelector('.story-cursor');
        const badge = document.querySelector('.story-badge');
        if (badge) badge.innerHTML = '<i class="fa-solid fa-tree"></i> VAKA DOSYASI #601 — KARAORMAN — SON DOSYA';
        if (!story || !textEl) { this.loadMap(); return; }
        world?.classList.add('hidden');
        story.classList.remove('hidden');
        document.getElementById('cinematic-helper-box')?.classList.add('hidden');
        textEl.textContent = '';
        if (cursor) cursor.style.display = 'inline-block';
        skipBtn?.classList.remove('hidden');
        continueBtn?.classList.add('hidden');
        const fullText = this.S().storyIntroText;
        let i = 0;
        if (window.karaormanTypewriterTimer) clearTimeout(window.karaormanTypewriterTimer);
        const tw = document.getElementById('typewriter-sound'); if (typeof window.playLoopSound === 'function' && tw) window.playLoopSound(tw, 0.4);
        const finish = () => {
            if (window.karaormanTypewriterTimer) clearTimeout(window.karaormanTypewriterTimer);
            const tws = document.getElementById('typewriter-sound'); if (typeof window.stopSound === 'function' && tws) window.stopSound(tws);
            textEl.textContent = fullText;
            if (cursor) cursor.style.display = 'none';
            skipBtn?.classList.add('hidden');
            if (continueBtn) { continueBtn.classList.remove('hidden'); continueBtn.innerHTML = '<i class="fa-solid fa-person-hiking"></i> SİSE GİR'; }
        };
        this.finishTypewriter = finish;
        const typeChar = () => {
            if (i < fullText.length) { textEl.textContent += fullText.charAt(i++); window.karaormanTypewriterTimer = setTimeout(typeChar, 28); }
            else finish();
        };
        typeChar();
    },

    // ---------------------------------------------------------------- 3. orman haritası (ortak kasaba haritası)
    loadMap: function () {
        window.currentActiveTown = 'karaorman';
        document.body.classList.add('karaorman-theme');
        this.registerData();
        window.isAutopsyReady = false; window.isAutopsyTimerStarted = false;
        const screen = document.getElementById('town-map-screen');
        if (!screen) return;
        ['world-map-screen', 'story-intro-screen'].forEach(id => document.getElementById(id)?.classList.add('hidden'));
        screen.classList.remove('hidden');
        this.applyState();
        if (typeof window.playLoopSound === 'function') {
            const music = document.getElementById('bg-music'); if (music) window.playLoopSound(music, 0.3);
        }
        if (!this.st.introDone) {
            this.st.introDone = true;
            let seen = false; try { seen = localStorage.getItem('kr_guide_seen') === '1'; } catch (e) {}
            if (!seen) setTimeout(() => this.showGuide(), 400);
            setTimeout(() => this.say('cetin', 'Amirim, Kara Çam yoluna vardık; kafile kampı şurada. Tevfik\'in yatağı boş. Orman bizi izlerle götürecek: bir iz bulmadan yeni patika görünmüyor. Sis de her adımda kalınlaşıyor, dikkatli yürüyelim.', 'kr_intro'), 600);
        }
    },

    showGuide: function () {
        document.getElementById('cinematic-helper-box')?.classList.add('hidden');
        const el = document.getElementById('kr-guide');
        const steps = [
            ['fa-person-hiking', 'Noktaya yürü', 'Haritada yalnızca bulunduğunuz yerin patikaları görünür. Bir noktaya tıklayın, içeri girin.'],
            ['fa-magnifying-glass', 'İz bul, patika aç', '“Delilleri İncele” ile izleri bulun. Bazı izler ormanda yeni bir patika açar; Çetin haber verir.'],
            ['fa-comments', 'Konuş', 'Noktalarda kafile üyeleri var. Gece yarısı nerede olduklarını ve kimi gördüklerini sorun.'],
            ['fa-smog', 'Sise dikkat', `Yeni bir yere her yürüyüş sisi kalınlaştırır. ${this.CETIN_GONE_AT}. adımda Çetin kaybolur, ${this.FOG_LIMIT}. adımda sis kapanır.`],
            ['fa-skull', 'Tevfik\'i bul', 'Ceset Sis Bataklığı\'nda. Bulununca dava cinayete döner ve Gece Çizelgesi açılır.'],
            ['fa-clock', 'Gece Çizelgesi', 'Herkesi gece yarısı bulunduğu yere koyun. Ulu Çam\'a koyduğunuz kişi suçladığınız kişidir. İki kez doğrulayabilirsiniz.']
        ];
        el.innerHTML = `<div class="kr-guide-card">
            <div class="kr-guide-badge"><i class="fa-solid fa-tree"></i> KARAORMAN — NASIL OYNANIR?</div>
            <p class="kr-guide-lead">Burada bina yok, kurban da yok: bir kayıp var. Orman sizi izlerle götürür.</p>
            <div class="kr-guide-steps">${steps.map(([i, t, d], k) => `<div class="kr-guide-step"><span class="kr-guide-no">${k + 1}</span><i class="fa-solid ${i}"></i><div><b>${t}</b><small>${d}</small></div></div>`).join('')}</div>
            <p class="kr-guide-tip"><i class="fa-solid fa-lightbulb"></i> Çizelgede yalnızca gördüğünüz yerler çıkar. Ulu Çam'ı görmeden katili oraya koyamazsınız.</p>
            <button class="btn kr-btn" id="kr-guide-ok"><i class="fa-solid fa-person-hiking"></i> Anladım, Sise Gir</button></div>`;
        el.classList.remove('hidden');
        document.getElementById('kr-guide-ok').onclick = () => { el.classList.add('hidden'); try { localStorage.setItem('kr_guide_seen', '1'); } catch (e) {} };
    },

    isOnMap: function () {
        const s = document.getElementById('town-map-screen');
        return window.currentActiveTown === 'karaorman' && s && !s.classList.contains('hidden');
    },

    edgeOpen: function ([, , key]) { return key === null || this.st.picked.has(key); },
    neighbours: function (id) {
        return this.S().edges.filter(e => (e[0] === id || e[1] === id) && this.edgeOpen(e)).map(e => e[0] === id ? e[1] : e[0]);
    },
    /** Haritada görünen noktalar: yürünenler ve onlardan açık bir patikayla ulaşılanlar. */
    known: function () {
        const k = new Set(this.st.visited);
        this.st.visited.forEach(v => this.neighbours(v).forEach(n => k.add(n)));
        return k;
    },
    pos: function (n) {
        const P = this.mapPos;
        // üst şerit (sis göstergesi) ile etiket çakışmasın: en üst nokta %18'in altına inmez
        return P && P[n.id] ? { x: P[n.id][0], y: Math.max(18, P[n.id][1]) } : { x: n.x, y: Math.max(18, 12 + n.y * 0.66) };
    },

    applyState: function () {
        if (window.currentActiveTown !== 'karaorman') return;
        if (typeof window.syncAudioState === 'function') window.syncAudioState();
        const screen = document.getElementById('town-map-screen');
        const stage = document.getElementById('town-map-stage');
        if (!screen || !stage) return;
        screen.classList.remove('golge-sehir-active', 'sisoren-active', 'yikikkoy-active');
        stage.classList.remove('golge-sehir-active', 'sisoren-active', 'yikikkoy-active');
        screen.classList.add('karaorman-active');
        stage.classList.add('karaorman-active');
        stage.querySelectorAll('[class*="building-golge-"], [class*="building-sisoren-"], [class*="building-yikikkoy-"]').forEach(el => el.remove());
        document.querySelectorAll('.sisoren-street-npc, .yikikkoy-street-npc, .yk-night-hud, .yk-ledger-spot').forEach(el => el.remove());
        stage.querySelectorAll('.map-building:not([class*="building-karaorman-"])').forEach(el => { el.style.display = 'none'; });
        ['bekci-quick-tip-btn', 'tuccar-quick-tip-btn', 'hizir-quick-tip-btn'].forEach(id => { const el = document.getElementById(id); if (el) el.style.display = 'none'; });
        document.getElementById('autopsy-timer-container')?.classList.add('hidden');

        // BULDUM yerine Gece Çizelgesi (aynı görünüm, aynı yer)
        const foundBtn = document.getElementById('found-btn');
        if (foundBtn) foundBtn.style.display = 'none';
        let tl = document.getElementById('kr-timeline-map-btn');
        if (!tl && foundBtn) {
            tl = foundBtn.cloneNode(false);
            tl.id = 'kr-timeline-map-btn';
            tl.removeAttribute('onclick');
            foundBtn.parentNode.insertBefore(tl, foundBtn.nextSibling);
            tl.addEventListener('click', (e) => { e.preventDefault(); e.stopPropagation(); this.openTimeline(); });
        }
        if (tl) {
            tl.style.display = 'flex'; tl.style.visibility = 'visible'; tl.style.pointerEvents = 'auto';
            tl.classList.remove('hidden');
            tl.classList.toggle('kr-locked', !this.st.bodyFound);
            tl.innerHTML = `<i class="fa-solid fa-clock"></i> GECE ÇİZELGESİ`;
            tl.title = this.st.bodyFound ? 'Gece yarısı kim neredeydi?' : 'Önce Tevfik bulunmalı';
        }

        // Noktalar: bina etiketi gibi; görünmeyen noktalar haritada yok
        stage.querySelectorAll('[class*="building-karaorman-"], .kr-trails').forEach(el => el.remove());
        const st = this.st, known = this.known();
        const reach = new Set();
        st.visited.forEach(v => this.neighbours(v).forEach(n => reach.add(n)));
        const S = this.S();
        // Patikalar (yürünen dolu, açık ama yürünmemiş kesik)
        const trails = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
        trails.setAttribute('class', 'kr-trails');
        trails.setAttribute('viewBox', '0 0 100 100');
        trails.setAttribute('preserveAspectRatio', 'none');
        trails.innerHTML = S.edges.filter(e => this.edgeOpen(e) && known.has(e[0]) && known.has(e[1])).map(([a, b]) => {
            const A = this.pos(this.node(a)), B = this.pos(this.node(b));
            return `<line x1="${A.x}" y1="${A.y}" x2="${B.x}" y2="${B.y}" class="kr-trail ${st.visited.has(a) && st.visited.has(b) ? 'walked' : ''}"/>`;
        }).join('');
        stage.appendChild(trails);
        S.nodes.filter(n => known.has(n.id)).forEach(n => {
            const p = this.pos(n), w = 9, h = 12;
            const div = document.createElement('div');
            div.className = `map-building building-karaorman-${n.id}`;
            div.setAttribute('data-npc-id', this.placeId(n.id));
            div.setAttribute('data-building-id', n.id);
            Object.assign(div.style, { left: `${p.x - w / 2}%`, top: `${p.y - h / 2}%`, width: `${w}%`, height: `${h}%` });
            const seen = st.visited.has(n.id);
            if (seen) div.classList.add('visited');
            if (n.id === st.current) div.classList.add('kr-current');
            const tag = document.createElement('div');
            tag.className = 'building-hover-tag';
            const all = this.cluesAt(n.id), got = all.filter(c => st.picked.has(c.id)).length;
            tag.innerHTML = seen ? `<i class="${n.icon}"></i> ${n.title.toLocaleUpperCase('tr-TR')}${n.id === st.current ? ' — BURADASINIZ' : ''} <em class="kr-tag-count ${got === all.length ? 'done' : ''}">${got}/${all.length} iz</em>`
                                 : `<i class="fa-solid fa-person-hiking"></i> ??? — PATİKA AÇIK`;
            div.appendChild(tag);
            const pin = document.createElement('div');
            pin.className = 'kr-pin';
            pin.innerHTML = `<i class="${seen ? n.icon : 'fa-solid fa-question'}"></i>`;
            div.appendChild(pin);
            div.title = seen ? n.title : 'Bilinmeyen nokta';
            div.onclick = (e) => { e.preventDefault(); e.stopPropagation(); this.enterNode(n.id); };
            stage.appendChild(div);
        });

        // Sis göstergesi (Yıkıkköy'ün ay göstergesiyle aynı yer ve biçim)
        let hud = document.querySelector('.krt-night-hud');
        if (!hud) { hud = document.createElement('div'); hud.className = 'krt-night-hud'; stage.appendChild(hud); }
        const left = Math.max(0, this.FOG_LIMIT - st.moves);
        const pct = Math.min(100, Math.round(st.moves / this.FOG_LIMIT * 100));
        hud.classList.toggle('krt-moon-down', st.fogClosed);
        hud.innerHTML = `
            <div class="krt-moon" style="--krt-moon-drop:${pct}%"><span></span></div>
            <div class="krt-night-text">
                <strong>${st.fogClosed ? 'SİS KAPANDI' : 'MOR SİS'}</strong>
                <small>${st.fogClosed ? 'Gece Çizelgesini doldurun' : `Kapanmasına ${left} adım`} · Çetin ${st.cetinGone ? 'kayıp' : 'yanınızda'} · Tevfik ${st.bodyFound ? 'ölü bulundu' : 'kayıp'}</small>
            </div>`;
        hud.title = 'Yeni bir noktaya her yürüyüş sisi kalınlaştırır. Sis kapanınca yeni yere gidilemez.';
        const help = document.createElement('button');
        help.className = 'kr-help-btn'; help.title = 'Nasıl oynanır?'; help.innerHTML = '<i class="fa-solid fa-circle-question"></i>';
        help.onclick = (e) => { e.stopPropagation(); this.showGuide(); };
        hud.appendChild(help);
        let fog = stage.querySelector('.kr-stage-fog');
        if (!fog) { fog = document.createElement('div'); fog.className = 'kr-stage-fog'; stage.appendChild(fog); }
        fog.style.opacity = (0.35 + Math.min(1, st.moves / this.FOG_LIMIT) * 0.6).toFixed(2);
    },

    // ---------------------------------------------------------------- 4. noktaya yürü ve gir (ortak iç mekân ekranı)
    enterNode: function (id) {
        const st = this.st;
        if (st.finished) return;
        const known = this.known();
        if (!known.has(id)) { this.say('cetin', 'Oraya giden bir patika görmüyorum amirim. Önce bir iz bulmalıyız.', 'kr_noway'); return; }
        const isNew = !st.visited.has(id);
        if (isNew && st.fogClosed) { this.say('ic', 'Sis kapandı. Bir adım daha atarsam ben de kaybolurum. Elimdekilerle çizelgeyi doldurmalıyım.', 'kr_fogclosed'); this.openTimeline(); return; }
        if (id !== st.current) st.moves++;
        st.current = id; st.visited.add(id);
        this.openInterior(id);
        this.afterMove();
    },

    afterMove: function () {
        const st = this.st;
        if (st.moves === this.CETIN_GONE_AT && !st.cetinGone) {
            setTimeout(() => this.say('cetin', 'Amirim, derenin öbür yakasında bir fener ışığı gördüm. Ben bakıp geliyorum, siz izi bırakmayın! ...Amirim?', 'kr_cetin_go'), 2600);
            setTimeout(() => { st.cetinGone = true; this.say('ic', 'Çetin sise girdi ve dönmedi. Sesimi duymuyor. Bundan sonra yalnızım. Ya katili bulacağım ya da bu orman ikimizi de yutacak.', 'kr_cetin_gone'); }, 7800);
        }
        if (st.moves >= this.FOG_LIMIT && !st.fogClosed) {
            st.fogClosed = true;
            setTimeout(() => this.say('ic', 'Sis kapandı. Ağaçları bile göremiyorum. Elimdekilerle gece yarısını yeniden kurmalıyım.', 'kr_fog_close'), 2600);
        } else if (st.moves === this.FOG_LIMIT - 3) {
            setTimeout(() => this.say('ic', 'Sis dizlerime çıktı. Üç adım daha atabilirim, sonra yol kaybolur.', 'kr_fog_warn'), 2600);
        }
    },

    clueText: function (c) {
        const [id, , desc] = c;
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

    // 6 delil yuvası (iç mekân görseli üzerinde %; alt %22'lik şerit konuşma kutusunda kalır)
    SLOTS: [{ top: '62%', left: '20%' }, { top: '70%', left: '46%' }, { top: '60%', left: '74%' }, { top: '40%', left: '34%' }, { top: '44%', left: '84%' }, { top: '30%', left: '58%' }, { top: '52%', left: '10%' }, { top: '34%', left: '12%' }],

    cluesAt: function (nodeId) {
        const n = this.node(nodeId);
        const obj = (id, name, desc, owner) => ({ id, name, desc, img: this.img(`deliller/${id}.jpg`, 'clue'), relatedNPCId: owner || 0, town: 'karaorman', fingerprintSpot: null, bloodSpot: null });
        const list = [
            ...n.clues.map(c => obj(c[0], c[1], this.st ? this.clueText(c) : c[2], 0)),
            ...this.suspectAt(nodeId).flatMap(s => s.clues.map((c, i) => obj(s.npcId * 10 + i + 1, c[0], c[1], s.npcId)))
        ];
        return list.map((c, i) => Object.assign(c, this.SLOTS[i % this.SLOTS.length]));
    },

    openInterior: function (nodeId) {
        const n = this.node(nodeId);
        const people = this.suspectAt(nodeId);
        const pid = this.placeId(nodeId);
        const mapScreen = document.getElementById('town-map-screen');
        const interior = document.getElementById('interior-screen');
        const canvas = document.getElementById('interior-stage-canvas');
        const talkBtn = document.getElementById('talk-npc-btn');
        const talkName = document.getElementById('talk-npc-name');
        const hotspots = document.getElementById('hotspots-container');
        if (!interior) return;
        const go = () => {
            mapScreen?.classList.add('hidden');
            interior.classList.remove('hidden');
            interior.setAttribute('data-npc-id', pid);
            window.activeNpcId = people[0] ? people[0].npcId : pid;
            this.clearInteriorMarkers();
            interior.style.backgroundImage = 'none';
            interior.style.backgroundColor = '#07040c';
            document.getElementById('interior-side-left')?.style.setProperty('display', 'none');
            document.getElementById('interior-side-right')?.style.setProperty('display', 'none');
            if (canvas) {
                canvas.style.backgroundImage = `url('${this.img(`noktalar/${nodeId}.jpg`, 'scene')}')`;
                canvas.style.setProperty('background-size', 'cover', 'important');
                canvas.style.backgroundPosition = 'center center';
                canvas.style.backgroundRepeat = 'no-repeat';
                canvas.style.backgroundColor = '#07040c';
            }
            if (talkBtn) {
                talkBtn.style.display = people.length ? '' : 'none';
                if (people.length) {
                    if (talkName) talkName.innerText = `${people[0].name} ile Konuş`;
                    talkBtn.style.opacity = '1'; talkBtn.style.cursor = 'pointer';
                    talkBtn.onclick = () => { window.activeNpcId = people[0].npcId; if (typeof window.openNpcTalk === 'function') window.openNpcTalk(people[0].npcId); };
                }
            }
            if (hotspots) hotspots.innerHTML = '';
            // Aynı noktadaki ikinci kişi: iç mekân konuşma balonu
            people.slice(1).forEach((s, i) => {
                const m = document.createElement('div');
                m.className = 'karaorman-interior-npc-marker';
                m.style.top = `${56 + i * 6}%`; m.style.left = `${30 + i * 18}%`;
                m.title = `${s.name} ile Konuş`;
                m.innerHTML = `<span class="karaorman-npc-bubble"><i class="fa-solid fa-comment-dots"></i></span><span class="karaorman-npc-tag">${s.name}</span>`;
                m.onclick = (e) => { e.stopPropagation(); window.activeNpcId = s.npcId; window.openNpcTalk && window.openNpcTalk(s.npcId); };
                canvas?.appendChild(m);
            });
            this.renderClueHotspots(nodeId);
            const creak = document.getElementById('door-creak'); if (typeof window.playSound === 'function' && creak) window.playSound(creak, 0.4);
            setTimeout(() => {
                const who = people.length ? ` ${people.map(p => p.name).join(' ve ')} burada.` : '';
                this.say('cetin', `${n.title}. ${n.desc}${who}`, `kr_enter_${nodeId}`);
            }, 900);
        };
        if (typeof window.triggerTransition === 'function') window.triggerTransition(go); else go();
    },

    clearInteriorMarkers: function () {
        document.querySelectorAll('.karaorman-interior-npc-marker, .karaorman-clue-hotspot').forEach(el => el.remove());
        const talkBtn = document.getElementById('talk-npc-btn'); if (talkBtn) talkBtn.style.display = '';
    },

    renderClueHotspots: function (nodeId) {
        const canvas = document.getElementById('interior-stage-canvas');
        if (!canvas) return;
        canvas.querySelectorAll('.clue-hotspot').forEach(el => el.remove());
        const inBag = new Set((window.currentBag || []).map(b => b.id));
        this.cluesAt(nodeId).forEach(clue => {
            if (inBag.has(clue.id)) return;
            const spot = document.createElement('div');
            spot.className = 'karaorman-clue-hotspot clue-hotspot hidden-clue';
            spot.title = clue.name;
            spot.style.top = clue.top; spot.style.left = clue.left;
            const img = document.createElement('img');
            img.src = clue.img; img.alt = clue.name; img.className = 'karaorman-clue-img';
            const label = document.createElement('span');
            label.className = 'karaorman-clue-label';
            label.textContent = this.st.picked.has(clue.id) ? clue.name : 'İncelenmemiş iz';
            spot.appendChild(img); spot.appendChild(label);
            spot.addEventListener('click', (e) => { e.stopPropagation(); this.inspect(clue); label.textContent = clue.name; });
            canvas.appendChild(spot);
        });
    },

    inspect: function (c) {
        const st = this.st, first = !st.picked.has(c.id);
        st.picked.add(c.id);
        if (typeof window.openBuildingClueModal === 'function') window.openBuildingClueModal(c, c.relatedNPCId || this.placeId(st.current));
        if (!first) return;
        if (this.S().edges.some(e => e[2] === c.id))
            setTimeout(() => this.say('cetin', 'Amirim, bu iz bir yere gidiyor! Haritada yeni bir patika belirdi.', 'kr_path_' + c.id), 900);
        if (c.id === 6981) this.findBody();
        if (c.id === 6921) setTimeout(() => this.say('cetin', 'Osman Bey... Ekrem Bey... Halil... Amirim, bunlar bizim kurbanlarımız! Bu sayfa nasıl bir kömür ocağına düştü?', 'kr_6921'), 900);
        if (c.id === 6991) setTimeout(() => this.say('ic', 'Zarfları o yazmış. Dört kasabaya beni gönderen Tevfik\'miş. Ve beşinci zarfı, ölmeden önce yazmış... Beni buraya kendi katilini bulmam için çağırmış.', 'kr_6991'), 900);
    },

    findBody: function () {
        const st = this.st;
        st.bodyFound = true;
        fetch('/api/karaorman/body').then(r => r.json()).then(d => {
            st.bodyText = d.text || '';
            setTimeout(() => this.say('cetin', `Bu artık bir kayıp dosyası değil amirim. ${st.bodyText}`, 'kr_body'), 1200);
        }).catch(() => {});
        setTimeout(() => this.say('ic', 'Gece Çizelgesi açıldı. Kim gece yarısı neredeydi? Biri yalan söylüyor ve o yalan Ulu Çam\'da bitiyor.', 'kr_tl_open'), 9000);
    },

    // ---------------------------------------------------------------- konuşmacılar
    say: function (who, text, key) {
        if (typeof window.showCinematicHelper !== 'function') return;
        if (window.currentActiveTown !== 'karaorman' && key !== 'world_map_karaorman_solved') return;
        if (who === 'cetin' && this.st && this.st.cetinGone) who = 'ic';
        const info = who === 'ic'
            ? { speaker: 'ic', speakerName: 'İÇ SES — DEDEKTİF', avatar: 'images/dedektif_helper.png', theme: 'karaorman-inner' }
            : { speaker: 'cetin', speakerName: 'YARDIMCI DEDEKTİF ÇETİN', avatar: 'images/dedektif_helper.png', theme: 'cetin-speaking' };
        window.showCinematicHelper(text, false, key || ('kr_' + Date.now()), false, info);
    },

    // ---------------------------------------------------------------- 5. gece çizelgesi (BULDUM yerine)
    openTimeline: function () {
        const st = this.st, S = this.S();
        if (!st.bodyFound) { this.say('cetin', 'Önce Tevfik\'i bulmalıyız amirim. Ceset olmadan cinayet olmaz. Bataklık tarafında kargalar dönüyor.', 'kr_tl_locked'); return; }
        const places = S.nodes.filter(n => st.visited.has(n.id));
        document.getElementById('cinematic-helper-box')?.classList.add('hidden');
        const el = document.getElementById('kr-timeline');
        el.classList.remove('hidden');
        const talked = (id) => { try { return typeof dialogHistory !== 'undefined' && dialogHistory[id] && dialogHistory[id].length > 0; } catch (e) { return false; } };
        const draw = () => {
            const atTree = S.suspects.filter(s => st.placements[s.npcId] === S.murderNode).length;
            el.innerHTML = `
            <div class="kr-tl-box kr-board">
                <button class="kr-tl-close" id="kr-tl-close"><i class="fa-solid fa-xmark"></i></button>
                <h2><i class="fa-solid fa-clock"></i> GECE ÇİZELGESİ — GECE YARISI</h2>
                <p class="kr-tl-sub">Herkesi gece yarısı bulunduğu yere koyun. Tevfik ${st.visited.has(S.murderNode) ? '<b>Ulu Çam</b>\'da' : 'bir yerde'} öldürüldü: oraya koyduğunuz kişi, suçladığınız kişidir.</p>
                ${st.bodyText ? `<div class="kr-tl-autopsy"><i class="fa-solid fa-file-medical"></i> ${st.bodyText}</div>` : ''}
                ${atTree > 1 ? '<div class="kr-tl-warn"><i class="fa-solid fa-triangle-exclamation"></i> Ulu Çam\'da birden fazla kişi var. Gece yarısı orada yalnızca katil vardı.</div>' : ''}
                <div class="kr-board-grid">${S.suspects.map(s => {
                    const cur = st.placements[s.npcId];
                    const said = talked(s.npcId) ? `<div class="kr-said"><i class="fa-solid fa-quote-left"></i> ${s.alibi}</div>` : '<div class="kr-said kr-said-none">Henüz konuşulmadı</div>';
                    return `<div class="kr-suspect ${cur ? 'placed' : ''} ${cur === S.murderNode ? 'accused' : ''}">
                        <div class="kr-suspect-head"><img src="${this.img(`npcler/npc_${s.npcId}.jpg`, 'portrait')}" alt=""><div><b>${s.name}</b><small>${s.role}</small></div></div>
                        ${said}
                        <div class="kr-chips">${places.map(p => `<button class="kr-chip ${cur === p.id ? 'on' : ''} ${p.id === S.murderNode ? 'tree' : ''}" data-npc="${s.npcId}" data-place="${p.id}"><i class="${p.icon}"></i> ${p.title}</button>`).join('')}</div>
                    </div>`;
                }).join('')}</div>
                <div class="kr-tl-result" id="kr-tl-result">${this._tlMsg || ''}</div>
                <div class="kr-tl-actions">
                    <span class="kr-tl-count">${S.suspects.filter(s => st.placements[s.npcId]).length}/${S.suspects.length} kişi yerleştirildi</span>
                    <button class="btn btn-outline" id="kr-tl-check" ${st.checksLeft ? '' : 'disabled'}><i class="fa-solid fa-scale-balanced"></i> Çizelgeyi Doğrula (${st.checksLeft} hak)</button>
                    <button class="btn btn-danger" id="kr-tl-final"><i class="fa-solid fa-gavel"></i> Dosyayı Kapat</button>
                </div>
            </div>`;
            el.querySelectorAll('.kr-chip').forEach(b => b.onclick = () => {
                const id = b.dataset.npc;
                st.placements[id] = st.placements[id] === b.dataset.place ? '' : b.dataset.place;
                this._tlMsg = ''; draw();
            });
            document.getElementById('kr-tl-close').onclick = () => el.classList.add('hidden');
            document.getElementById('kr-tl-check').onclick = () => this.checkTimeline(false);
            document.getElementById('kr-tl-final').onclick = () => {
                const missing = S.suspects.filter(s => !st.placements[s.npcId]).length;
                if (missing) { document.getElementById('kr-tl-result').textContent = `${missing} kişi henüz yerleştirilmedi.`; return; }
                if (!window.__krNoConfirm && !confirm('Dosya kapanacak; çizelge son kez değerlendirilir. Emin misiniz?')) return;
                this.checkTimeline(true);
            };
        };
        this._tlMsg = '';
        this._tlDraw = draw;
        draw();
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
                this._tlMsg = `<i class="fa-solid fa-feather"></i> ${d.total} kişiden <b>${d.correct}</b> tanesi doğru yerde. Hangileri olduğunu orman söylemez.`;
                if (this._tlDraw) this._tlDraw();
                return;
            }
            document.getElementById('kr-timeline').classList.add('hidden');
            this.finale(d);
        }).catch(() => { document.getElementById('kr-tl-result').textContent = 'Sunucuya ulaşılamadı.'; });
    },

    // ---------------------------------------------------------------- 6. final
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
            document.getElementById('kr-final-retry')?.addEventListener('click', () => { el.classList.add('hidden'); this.clearMap(); this.open(); });
        };
        show();
        if (ok && typeof window.markTownSolved === 'function') window.markTownSolved('karaorman');
    },

    clearMap: function () {
        const screen = document.getElementById('town-map-screen');
        const stage = document.getElementById('town-map-stage');
        this.clearInteriorMarkers();
        document.querySelectorAll('.krt-night-hud, .kr-trails, .kr-stage-fog').forEach(el => el.remove());
        screen?.classList.remove('karaorman-active');
        if (stage) { stage.classList.remove('karaorman-active'); stage.querySelectorAll('[class*="building-karaorman-"]').forEach(el => el.remove()); }
        document.getElementById('kr-timeline-map-btn')?.remove();
        const fb = document.getElementById('found-btn'); if (fb) fb.style.display = '';
    },

    exit: function () {
        ['kr-finale', 'kr-timeline'].forEach(id => document.getElementById(id)?.classList.add('hidden'));
        ['town-map-screen', 'interior-screen'].forEach(id => document.getElementById(id)?.classList.add('hidden'));
        this.clearMap();
        document.body.classList.remove('karaorman-theme');
        window.currentActiveTown = 'gizemli';
        document.getElementById('world-map-screen')?.classList.remove('hidden');
        if (typeof window.applyTownProgression === 'function') window.applyTownProgression();
        if (window.karaormanSolved) setTimeout(() => this.say('cetin', 'Beş dosya da kapandı amirim. Artık gerçekten eve dönebiliriz.', 'world_map_karaorman_solved'), 800);
    },

    // ---------------------------------------------------------------- DOM: yalnızca çizelge ve final pencereleri (gerisi ortak ekranlar)
    buildDom: function () {
        if (document.getElementById('kr-timeline')) return;
        const wrap = document.createElement('div');
        wrap.innerHTML = `<div id="kr-guide" class="kr-overlay hidden"></div><div id="kr-timeline" class="kr-overlay hidden"></div><div id="kr-finale" class="kr-overlay hidden"></div>`;
        while (wrap.firstElementChild) document.body.appendChild(wrap.firstElementChild);
        // Ormanda kapı kilitlenmez: "Haritaya Dön" uyarısız haritaya döner (noktaya yeniden girilebilir)
        document.getElementById('leave-building-btn')?.addEventListener('click', (e) => {
            if (window.currentActiveTown !== 'karaorman') return;
            e.stopImmediatePropagation();
            document.getElementById('exit-confirm-btn')?.click();
        }, true);
    }
};

if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', () => window.KaraormanEngine.init());
else window.KaraormanEngine.init();
