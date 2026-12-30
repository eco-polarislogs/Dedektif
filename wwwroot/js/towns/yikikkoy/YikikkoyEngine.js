/**
 * YIKIKKÖY MOTORU (v1.0)
 * Göl kıyısındaki yarı terk edilmiş köy — Sisören mimarisiyle uyumlu tam kasaba motoru:
 * NPC/delil kaydı, bina girişleri, iç mekân, yan karakterler, rehber (Kayıkçı Hızır Reis),
 * görev zarfı, daktilo hikâye girişi ve otopsi sayacı.
 */

// Delil fotoğrafı henüz çizilmediyse (çanta, inceleme, adli tıp pencereleri) kırık resim
// ikonu yerine kızıl bir delil kartı göster; dört yön küçük resimlerinden olmayanları gizle.
(function installYikikkoyEvidenceFallback() {
    const card = (id) => 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(
        `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 400 400">` +
        `<defs><radialGradient id="g" cx="50%" cy="45%" r="65%"><stop offset="0" stop-color="#2a0c06"/><stop offset="1" stop-color="#0a0303"/></radialGradient></defs>` +
        `<rect width="400" height="400" fill="url(#g)"/>` +
        `<rect x="14" y="14" width="372" height="372" fill="none" stroke="#b3361b" stroke-width="3" stroke-dasharray="10 6"/>` +
        `<circle cx="185" cy="170" r="62" fill="none" stroke="#e0542a" stroke-width="14"/>` +
        `<line x1="230" y1="215" x2="292" y2="277" stroke="#e0542a" stroke-width="22" stroke-linecap="round"/>` +
        `<text x="200" y="340" text-anchor="middle" font-family="Georgia,serif" font-size="30" letter-spacing="4" fill="#e8b49a">DELİL${id ? ' #' + id : ''}</text>` +
        `</svg>`);
    document.addEventListener('error', (e) => {
        const t = e.target;
        if (!t || t.tagName !== 'IMG') return;
        const src = t.getAttribute('src') || '';
        if (!src.includes('towns/yikikkoy/deliller/')) return;
        if (t.classList.contains('clue-thumbnail')) { t.style.display = 'none'; return; }
        const m = src.match(/deliller\/(\d+)/);
        t.src = card(m ? m[1] : '');
    }, true);
})();

window.YikikkoyEngine = {
    hasShownIntro: false,
    introDialogCompleted: false,
    hasShownDualIntro: false,
    dualDialogStep: 0,
    visitedYikikkoyBuildings: new Set(),
    _dataRegistered: false,

    cfg: function () { return window.YIKIKKOY_CONFIG; },

    guideInfo: function () {
        const g = this.cfg().assistants.guide;
        return { speaker: 'hizir', speakerName: g.name, avatar: g.portrait, theme: 'hizir-speaking' };
    },

    cetinInfo: function () {
        return { speaker: 'cetin', speakerName: 'YARDIMCI DEDEKTİF ÇETİN', avatar: 'images/dedektif_helper.png', theme: 'cetin-speaking' };
    },

    isMainSuspect: function (id) {
        const r = this.cfg().npcRange;
        return id >= r[0] && id <= r[1];
    },

    init: function () {
        if (!this.cfg()) return;
        console.log('🌕 Yıkıkköy Motoru v1.0 Başlatıldı.');
        this.registerData();
        this.setupMapObserver();
        this.createGuideWidget();
        this.createEnvelopeModal();
    },

    // =============================
    // 1. NPC & DELİL VERİ KAYDI
    // =============================
    registerData: function () {
        if (this._dataRegistered || !this.cfg()) return;
        window.NPC_DATA = window.NPC_DATA || {};
        window.SCENE_OBJECTS = window.SCENE_OBJECTS || {};
        const cfg = this.cfg();

        cfg.buildings.forEach(bld => {
            window.NPC_DATA[bld.npcId] = bld.npc;
            window.SCENE_OBJECTS[bld.npcId] = bld.hotspots;
        });

        cfg.extraNpcs.forEach(extra => {
            const bld = extra.buildingId ? cfg.buildings.find(b => b.id === extra.buildingId) : null;
            window.NPC_DATA[extra.numericId] = {
                id: extra.numericId,
                name: extra.name,
                gender: extra.gender,
                building: bld ? bld.title : 'Sokak',
                role: extra.role,
                portrait: extra.portrait,
                img: extra.portrait,
                bg: extra.bg,
                talkBg: extra.talkBg,
                greeting: extra.greeting,
                questions: extra.questions,
                isExtra: true,
                isChild: extra.isChild,
                canBeGuilty: false,
                age: extra.age,
                extraId: extra.id
            };
        });

        if (!window.yikikkoyTalkedExtraNpcs) window.yikikkoyTalkedExtraNpcs = new Set();
        this._dataRegistered = true;
    },

    // Soru havuzu (app.js'teki konuşma ekranı bu fonksiyonu kullanır)
    getQuestions: function (npcId, askedCount) {
        this.registerData();
        const cfg = this.cfg();
        // Her NPC'nin 5 turu var, her turda 4 hazır soru butonu (şüpheliler ve yan karakterler aynı düzende)
        const pool = npcId >= cfg.extraRange[0]
            ? ((window.NPC_DATA[npcId] || {}).questions || [])
            : (cfg.fallbackQuestions[npcId] || []);
        const round = Math.min(askedCount, 4);
        let list = pool.filter(q => q.round === round);
        if (list.length < 4) list = [...list, ...pool.filter(q => q.round > round), ...pool.filter(q => q.round < round)];
        return list.slice(0, 4);
    },

    // =============================
    // 2. DURUM SIFIRLAMA
    // =============================
    resetState: function () {
        this.hasShownIntro = false;
        this.introDialogCompleted = false;
        this.hasShownDualIntro = false;
        this.dualDialogStep = 0;
        this.visitedYikikkoyBuildings.clear();
        if (window.yikikkoyTalkedExtraNpcs) window.yikikkoyTalkedExtraNpcs.clear();
        this.resetNight();
        document.body.classList.remove('yikikkoy-theme');
        const w = document.getElementById('hizir-quick-tip-btn');
        if (w) w.style.display = 'none';
        this.clearMap();
        if (typeof window.checkAutopsyConditions === 'function') window.checkAutopsyConditions();
    },

    // =============================
    // 3. KAYIKÇI HIZIR REİS WIDGET'I
    // =============================
    createGuideWidget: function () {
        let widget = document.getElementById('hizir-quick-tip-btn');
        if (widget) widget.remove();
        const g = this.cfg().assistants.guide;

        widget = document.createElement('div');
        widget.id = 'hizir-quick-tip-btn';
        widget.className = 'helper-detective-widget yikikkoy-hizir-widget';
        widget.title = 'Kayıkçı Hızır Reis\'ten İpucu Al';
        widget.innerHTML = `
            <img src="${g.portrait}" class="helper-detective-img" alt="Kayıkçı Hızır Reis" onerror="this.outerHTML='<div class=&quot;yikikkoy-helper-fallback&quot;><i class=&quot;fa-solid fa-sailboat&quot;></i></div>'">
            <div class="helper-detective-badge">${g.shortName}</div>
        `;
        widget.addEventListener('click', (e) => {
            e.stopPropagation();
            this.triggerGuideTip();
        });
        document.body.appendChild(widget);
    },

    triggerGuideTip: function () {
        if (window.currentActiveTown !== 'yikikkoy') return;
        const bld = this.cfg().buildings.find(b => b.npcId === window.activeNpcId);
        let msg = bld ? bld.tip : 'Göl yalan söylemez amirim, her şeyi er geç iskeleye getirir. Şüphelilerin anlattıklarını birbiriyle karşılaştırın.';
        // Rehber katilse ipuçları sessizce yanlış kişiyi gösterir
        if (this.isGuideGuilty() && bld) {
            if (bld.npcId === this.GUIDE_ID) {
                msg = 'Kayığımda kırk yıllık tahtadan başka bir şey yok Dedektif Bey. Vaktinizi burada harcamayın.';
            } else {
                const sc = this.guideScapegoat();
                if (sc && sc.npcId !== bld.npcId) msg = `Benden duymuş olmayın Dedektif Bey, ama o gece ${sc.npc.name} iskelenin oralarındaydı. ${sc.title} tarafına bakın derim.`;
            }
        }
        if (typeof window.showCinematicHelper === 'function') {
            window.showCinematicHelper(msg, false, 'hizir_tip', false, this.guideInfo());
        }
    },

    // =============================
    // 4. HARİTA GÖZLEMCİSİ
    // =============================
    setupMapObserver: function () {
        const screen = document.getElementById('town-map-screen');
        if (!screen) return;
        const observer = new MutationObserver(() => {
            if (screen.classList.contains('hidden')) return;
            if (window.currentActiveTown === 'yikikkoy') {
                document.body.classList.remove('theme-golge', 'theme-gizemli', 'golge-sehir-theme', 'sisoren-theme');
                document.body.classList.add('yikikkoy-theme');
                if (!screen.classList.contains('yikikkoy-active')) this.applyState();
                else this.applyNight(document.getElementById('town-map-stage'));
                this.updateAutopsyUI();
            } else if (screen.classList.contains('yikikkoy-active')) {
                this.clearMap();
            }
        });
        observer.observe(screen, { attributes: true, attributeFilter: ['class'] });
    },

    // =============================
    // 5. HARİTA YÜKLEME
    // =============================
    loadMap: function () {
        window.currentActiveTown = 'yikikkoy';
        document.body.classList.remove('theme-golge', 'theme-gizemli', 'golge-sehir-theme', 'sisoren-theme');
        document.body.classList.add('yikikkoy-theme');
        this.registerData();

        window.isAutopsyReady = false;
        window.isAutopsyTimerStarted = false;

        const stage = document.getElementById('town-map-stage');
        const screen = document.getElementById('town-map-screen');
        if (!stage || !screen) return;
        document.getElementById('world-map-screen')?.classList.add('hidden');
        document.getElementById('story-intro-screen')?.classList.add('hidden');
        screen.classList.remove('hidden');

        this.applyState();
        if (typeof window.checkAutopsyConditions === 'function') window.checkAutopsyConditions();

        if (typeof window.playLoopSound === 'function') {
            const music = document.getElementById('bg-music');
            const rain = document.getElementById('rain-sound');
            if (music) window.playLoopSound(music, 0.3);
            if (rain) window.playLoopSound(rain, 0.45);
        }

        if (!this.hasShownDualIntro) {
            this.hasShownDualIntro = true;
            this.dualDialogStep = 0;
            setTimeout(() => this.playIntroDialogue(), 500);
        }
    },

    playIntroDialogue: function () {
        const dialogs = this.cfg().assistants.introDialogue;
        const show = (index) => {
            const cur = dialogs[index];
            const info = cur.speaker === 'Çetin' ? this.cetinInfo() : this.guideInfo();
            if (typeof window.showCinematicHelper === 'function') {
                window.showCinematicHelper(cur.text, false, `yikikkoy_intro_${index}`, false, info);
            }
            const prevBtn = document.getElementById('cinematic-prev-btn');
            if (prevBtn) prevBtn.style.display = index > 0 ? 'inline-block' : 'none';
        };
        const finish = () => {
            this.introDialogCompleted = true;
            window.introDialogCompleted = true;
            window.customHelperSkipClick = null;
            window.customHelperPrevClick = null;
        };
        const next = () => {
            if (this.dualDialogStep < dialogs.length) {
                show(this.dualDialogStep);
                this.dualDialogStep++;
            } else {
                finish();
            }
        };
        next();

        window.customHelperSkipClick = () => {
            if (window.isHelperTyping) {
                window.isHelperTyping = false;
                if (window.cinematicTypewriterTimeout) clearTimeout(window.cinematicTypewriterTimeout);
                const textEl = document.getElementById('cinematic-helper-text');
                if (textEl && window.currentHelperMessageText) {
                    textEl.textContent = window.currentHelperMessageText;
                    textEl.classList.add('typing-done');
                }
            } else if (this.dualDialogStep < dialogs.length) {
                next();
            } else {
                finish();
            }
            return true;
        };
        window.customHelperPrevClick = () => {
            if (this.dualDialogStep > 1) {
                this.dualDialogStep -= 2;
                next();
            }
            return true;
        };
    },

    // =============================
    // 6. DURUMU UYGULA (binalar, sokak karakterleri)
    // =============================
    applyState: function () {
        this.registerData();
        if (typeof window.syncAudioState === 'function') window.syncAudioState();

        const screen = document.getElementById('town-map-screen');
        const stage = document.getElementById('town-map-stage');
        if (!screen || !stage) return;

        screen.classList.remove('golge-sehir-active', 'sisoren-active');
        stage.classList.remove('golge-sehir-active', 'sisoren-active');
        screen.classList.add('yikikkoy-active');
        stage.classList.add('yikikkoy-active');

        // Diğer kasabaların binalarını temizle / gizle
        stage.querySelectorAll('[class*="building-golge-"], [class*="building-sisoren-"]').forEach(el => el.remove());
        document.querySelectorAll('.sisoren-street-npc').forEach(el => el.remove());
        stage.querySelectorAll('.map-building:not([class*="building-yikikkoy-"])').forEach(el => { el.style.display = 'none'; });
        ['bekci-quick-tip-btn', 'tuccar-quick-tip-btn'].forEach(id => {
            const el = document.getElementById(id);
            if (el) el.style.display = 'none';
        });

        const guide = document.getElementById('hizir-quick-tip-btn');
        if (guide) { guide.classList.remove('hidden'); guide.style.display = 'flex'; }

        const foundBtn = document.getElementById('found-btn');
        if (foundBtn) {
            foundBtn.classList.remove('hidden');
            foundBtn.style.display = 'flex';
            foundBtn.style.visibility = 'visible';
            foundBtn.style.pointerEvents = 'auto';
        }

        stage.querySelectorAll('[class*="building-yikikkoy-"]').forEach(el => el.remove());
        this.cfg().buildings.forEach(bld => {
            const div = document.createElement('div');
            div.className = `map-building building-yikikkoy-${bld.id}`;
            div.setAttribute('data-npc-id', bld.npcId);
            div.setAttribute('data-building-id', bld.id);
            div.title = bld.title;
            Object.assign(div.style, bld.style);

            const tag = document.createElement('div');
            tag.className = 'building-hover-tag';
            tag.innerHTML = `<i class="${bld.icon}"></i> ${bld.hoverTag}`;
            div.appendChild(tag);

            if (this.isVisited(bld.npcId)) {
                div.classList.add('visited');
                tag.innerHTML = `<i class="fa-solid fa-lock"></i> ${bld.hoverTag} — İNCELENDİ`;
            }

            div.onclick = (e) => {
                e.preventDefault();
                e.stopPropagation();
                this.enterBuilding(bld, div);
            };
            stage.appendChild(div);
        });

        // Sokak karakterleri
        document.querySelectorAll('.yikikkoy-street-npc').forEach(el => el.remove());
        this.cfg().extraNpcs.filter(e => !e.buildingId && e.mapPos).forEach(extra => {
            const marker = document.createElement('div');
            marker.className = 'yikikkoy-street-npc clue-hotspot';
            marker.title = `${extra.name} ile Konuş`;
            marker.style.top = extra.mapPos.top;
            marker.style.left = extra.mapPos.left;
            marker.innerHTML = `
                <span class="yikikkoy-npc-bubble"><i class="fa-solid fa-comment-dots"></i></span>
                <span class="yikikkoy-npc-tag">${extra.name}</span>
            `;
            marker.onclick = (e) => {
                e.preventDefault();
                e.stopPropagation();
                this.openExtraNpcTalk(extra);
            };
            stage.appendChild(marker);
        });

        this.applyNight(stage);
    },

    isVisited: function (npcId) {
        return this.visitedYikikkoyBuildings.has(npcId) || (window.visitedBuildings && window.visitedBuildings.has(npcId));
    },

    // =============================
    // 7. GÖREV ZARFI (Sisören çözüldükten sonra açılan dosya)
    // =============================
    createEnvelopeModal: function () {
        let modal = document.getElementById('yikikkoy-success-modal');
        if (modal) modal.remove();

        modal = document.createElement('div');
        modal.id = 'yikikkoy-success-modal';
        modal.className = 'envelope-modal-backdrop hidden';
        modal.innerHTML = `
            <div class="envelope-scene yikikkoy-envelope-scene">
                <div class="envelope-wrapper" id="yikikkoy-envelope-wrapper">
                    <div class="envelope-base">
                        <div class="envelope-top-flap" id="yikikkoy-envelope-top-flap"></div>
                        <div class="envelope-pocket"></div>
                        <div class="envelope-letter-card yikikkoy-letter-card" id="yikikkoy-envelope-letter-card">
                            <div class="envelope-stamp-badge"><i class="fa-solid fa-ribbon"></i> EMNİYET MÜDÜRLÜĞÜ GİZLİ VAKA DOSYASI</div>
                            <h2 class="letter-title">TEBRİKLER DEDEKTİF!</h2>
                            <div class="letter-subtitle">VAKA #301 (SİSÖREN) BAŞARIYLA ÇÖZÜLDÜ</div>
                            <div class="letter-divider"></div>
                            <p class="letter-body">
                                Sisören'in sisli dağlarındaki cinayeti aydınlattınız.<br><br>
                                <strong class="yikikkoy-letter-strong"><i class="fa-solid fa-moon"></i> YENİ GÖREV DOSYASI #401: YIKIKKÖY CİNAYETİ</strong><br>
                                ${this.cfg().envelopeText}
                            </p>
                            <button id="yikikkoy-envelope-accept-btn" class="letter-accept-btn yikikkoy-accept-btn">
                                GÖREVİ KABUL ET VE YIKIKKÖY'E GİT <i class="fa-solid fa-arrow-right"></i>
                            </button>
                        </div>
                    </div>
                    <div class="wax-seal yikikkoy-wax-seal" id="yikikkoy-envelope-wax-seal" title="Mührü Kır ve Zarfı Aç">
                        <i class="fa-solid fa-stamp"></i>
                        <span>AÇ</span>
                    </div>
                </div>
                <div class="envelope-prompt-text" id="yikikkoy-envelope-prompt-text">
                    <i class="fa-solid fa-hand-pointer"></i> Kızıl mührün üzerine tıklayarak görev zarfını açın!
                </div>
            </div>
        `;
        document.body.appendChild(modal);

        const seal = document.getElementById('yikikkoy-envelope-wax-seal');
        const flap = document.getElementById('yikikkoy-envelope-top-flap');
        const card = document.getElementById('yikikkoy-envelope-letter-card');
        const prompt = document.getElementById('yikikkoy-envelope-prompt-text');

        const openEnvelope = () => {
            if (seal) seal.classList.add('broken');
            if (flap) flap.classList.add('opened');
            if (prompt) prompt.style.display = 'none';
            const creak = document.getElementById('door-creak'); if (typeof window.playSound === 'function' && creak) window.playSound(creak, 0.4);
            setTimeout(() => { if (card) card.classList.add('slid-out'); }, 600);
        };
        seal?.addEventListener('click', openEnvelope);
        document.getElementById('yikikkoy-envelope-wrapper')?.addEventListener('click', () => {
            if (!flap?.classList.contains('opened')) openEnvelope();
        });
        document.getElementById('yikikkoy-envelope-accept-btn')?.addEventListener('click', (e) => {
            e.stopPropagation();
            modal.classList.add('hidden');
            this.showStoryIntro();
        });
    },

    showSuccessModalBeforeStory: function () {
        window.currentActiveTown = 'yikikkoy';
        document.body.classList.add('yikikkoy-theme');
        this.registerData();

        let modal = document.getElementById('yikikkoy-success-modal');
        if (!modal) {
            this.createEnvelopeModal();
            modal = document.getElementById('yikikkoy-success-modal');
        }
        document.getElementById('yikikkoy-envelope-wax-seal')?.classList.remove('broken');
        document.getElementById('yikikkoy-envelope-top-flap')?.classList.remove('opened');
        document.getElementById('yikikkoy-envelope-letter-card')?.classList.remove('slid-out');
        const prompt = document.getElementById('yikikkoy-envelope-prompt-text');
        if (prompt) prompt.style.display = 'block';

        modal.classList.remove('hidden');
        setTimeout(() => {
            const s = document.getElementById('yikikkoy-envelope-wax-seal');
            if (s && !s.classList.contains('broken')) s.click();
        }, 1000);
    },

    // =============================
    // 8. DAKTİLO HİKÂYE GİRİŞİ
    // =============================
    showStoryIntro: function () {
        window.currentActiveTown = 'yikikkoy';
        document.body.classList.remove('theme-golge', 'theme-gizemli', 'golge-sehir-theme', 'sisoren-theme');
        document.body.classList.add('yikikkoy-theme');
        this.registerData();

        // Yeni dava: önceki Yıkıkköy davasından kalan çanta, bina, lab, sorgu ve otopsi durumu silinir
        if (typeof window.startFreshTownCase === 'function') window.startFreshTownCase('yikikkoy');
        this.hasShownDualIntro = false;
        this.introDialogCompleted = false;
        this.dualDialogStep = 0;
        this.visitedYikikkoyBuildings.clear();
        if (window.yikikkoyTalkedExtraNpcs) window.yikikkoyTalkedExtraNpcs.clear();
        this.resetNight();
        window.submittedForensicCountYikikkoy = 0;
        window.isAutopsyReadyYikikkoy = false;
        window.isAutopsyTimerStartedYikikkoy = false;
        window.isAutopsyReady = false;
        window.isAutopsyTimerStarted = false;

        // Her yeni Yıkıkköy oturumunda 401-422 arası rastgele yeni katil (422 = rehber Hızır Reis)
        fetch('/api/yikikkoy/reset', { method: 'POST' })
            .then(res => res.json())
            .then(data => {
                if (data && data.guiltyNpcId) {
                    window.guiltyNpcId = data.guiltyNpcId;
                    const k = ((window.YIKIKKOY_STORY && window.YIKIKKOY_STORY.suspects) || []).find(n => n.npcId === data.guiltyNpcId);
                    console.log('🎲 Yıkıkköy Rastgele Yeni Katil Belirlendi:', data.guiltyNpcId, k ? k.name : '');
                    // app.js'in kendi (let) değişkeni de güncellenmeli; yoksa önceki kasabanın katil numarası kalır
                    if (typeof guiltyNpcId !== 'undefined') guiltyNpcId = data.guiltyNpcId;
                    if (window.townStates && window.townStates.yikikkoy) window.townStates.yikikkoy.guiltyNpcId = data.guiltyNpcId;
                }
            })
            .catch(err => console.error('Yıkıkköy sıfırlama hatası:', err));

        const world = document.getElementById('world-map-screen');
        const story = document.getElementById('story-intro-screen');
        const textEl = document.getElementById('typewriter-text');
        const continueBtn = document.getElementById('story-continue-btn');
        const skipBtn = document.getElementById('skip-story-btn');
        const cursor = document.querySelector('.story-cursor');
        const badge = document.querySelector('.story-badge');

        if (badge) badge.innerHTML = '<i class="fa-solid fa-moon"></i> VAKA DOSYASI #401 — YIKIKKÖY';
        if (!story || !textEl) { this.loadMap(); return; }

        if (world) world.classList.add('hidden');
        story.classList.remove('hidden');
        document.getElementById('cinematic-helper-box')?.classList.add('hidden');

        textEl.textContent = '';
        if (cursor) cursor.style.display = 'inline-block';
        if (skipBtn) skipBtn.classList.remove('hidden');
        if (continueBtn) continueBtn.classList.add('hidden');

        const fullText = this.cfg().storyIntroText;
        let i = 0;
        if (window.yikikkoyTypewriterTimer) clearTimeout(window.yikikkoyTypewriterTimer);
        const tw = document.getElementById('typewriter-sound'); if (typeof window.playLoopSound === 'function' && tw) window.playLoopSound(tw, 0.4);

        const finish = () => {
            if (window.yikikkoyTypewriterTimer) clearTimeout(window.yikikkoyTypewriterTimer);
            const tws = document.getElementById('typewriter-sound'); if (typeof window.stopSound === 'function' && tws) window.stopSound(tws);
            textEl.textContent = fullText;
            if (cursor) cursor.style.display = 'none';
            if (skipBtn) skipBtn.classList.add('hidden');
            if (continueBtn) {
                continueBtn.classList.remove('hidden');
                continueBtn.innerHTML = '<i class="fa-solid fa-moon"></i> SORUŞTURMAYI BAŞLAT';
            }
        };
        this.finishTypewriter = finish;
        const typeChar = () => {
            if (i < fullText.length) {
                textEl.textContent += fullText.charAt(i++);
                window.yikikkoyTypewriterTimer = setTimeout(typeChar, 30);
            } else {
                finish();
            }
        };
        typeChar();
    },

    // =============================
    // 9. BİNA GİRİŞİ
    // =============================
    enterBuilding: function (bld, div) {
        if (!this.isVisited(bld.npcId) && this.nightBlocksEntry(bld)) return;
        if (this.isVisited(bld.npcId)) {
            if (typeof window.showCinematicHelper === 'function') {
                window.showCinematicHelper(`Amirim, ${bld.title} binasını zaten inceledik. Başka bir binaya bakalım!`, false, `yikikkoy_visited_${bld.id}`);
            }
            return;
        }
        this.registerData();
        const npc = window.NPC_DATA[bld.npcId];
        if (!npc) return;

        this.visitedYikikkoyBuildings.add(bld.npcId);
        if (window.visitedBuildings) window.visitedBuildings.add(bld.npcId);
        div.classList.add('visited');
        const tag = div.querySelector('.building-hover-tag');
        if (tag) tag.innerHTML = `<i class="fa-solid fa-lock"></i> ${bld.hoverTag} — İNCELENDİ`;

        window.activeNpcId = bld.npcId;
        const extras = this.cfg().extraNpcs.filter(e => e.buildingId === bld.id);
        this.openInteriorScreen(bld, npc, extras);
        this.playBuildingBanter(bld);

        if (typeof window.checkAutopsyConditions === 'function') setTimeout(() => window.checkAutopsyConditions(), 500);
    },

    onBuildingClick: function (bld) {
        const div = document.querySelector(`.building-yikikkoy-${bld.id}`) || document.createElement('div');
        this.enterBuilding(bld, div);
    },

    playBuildingBanter: function (bld) {
        if (typeof window.showCinematicHelper !== 'function' || !bld.banter) return;
        this.banterList = bld.banter;
        this.banterStep = 0;
        this.advanceBanter();
    },

    advanceBanter: function () {
        if (!this.banterList || this.banterStep >= this.banterList.length) return;
        const [speaker, text] = this.banterList[this.banterStep];
        const info = speaker === 'hizir' ? this.guideInfo() : this.cetinInfo();
        window.showCinematicHelper(text, false, `yikikkoy_banter_${this.banterStep}`, false, info);
        this.banterStep++;
    },

    // =============================
    // 10. İÇ MEKÂN EKRANI
    // =============================
    openInteriorScreen: function (bld, npc, extras) {
        const mapScreen = document.getElementById('town-map-screen');
        const interior = document.getElementById('interior-screen');
        const canvas = document.getElementById('interior-stage-canvas');
        const talkBtn = document.getElementById('talk-npc-btn');
        const talkName = document.getElementById('talk-npc-name');
        const hotspots = document.getElementById('hotspots-container');
        if (!interior) return;

        if (mapScreen) mapScreen.classList.add('hidden');
        interior.classList.remove('hidden');
        interior.setAttribute('data-npc-id', bld.npcId);

        this.clearInteriorMarkers();
        interior.style.backgroundImage = 'none';
        interior.style.backgroundColor = '#0a0303';
        if (canvas) {
            // İç mekân çizimi henüz yoksa haritanın kendisini göster
            const probe = new Image();
            probe.onerror = () => {
                if (interior.getAttribute('data-npc-id') == String(bld.npcId)) {
                    canvas.style.backgroundImage = `linear-gradient(rgba(10,3,3,0.55), rgba(10,3,3,0.75)), url('${this.cfg().mapImage}')`;
                }
            };
            probe.src = bld.interiorImg;
            canvas.style.backgroundImage = `url('${bld.interiorImg}')`;
            canvas.style.setProperty('background-size', 'cover', 'important');
            canvas.style.backgroundPosition = 'center center';
            canvas.style.backgroundRepeat = 'no-repeat';
            canvas.style.backgroundColor = '#0a0303';
        }

        if (talkName) talkName.innerText = `${npc.name} ile Konuş`;
        if (talkBtn) {
            talkBtn.style.opacity = '1';
            talkBtn.style.cursor = 'pointer';
            talkBtn.onclick = () => { if (typeof window.openNpcTalk === 'function') window.openNpcTalk(bld.npcId); };
        }
        if (hotspots) hotspots.innerHTML = '';

        this.renderInteriorOccupants(extras, bld);
        this.renderClueHotspots(bld);

        const creak = document.getElementById('door-creak');
        const close = document.getElementById('door-close');
        if (typeof window.playSound === 'function' && creak) {
            window.playSound(creak, 0.7);
            setTimeout(() => { if (close) window.playSound(close, 0.5); }, 600);
        }

        setTimeout(() => {
            if (typeof window.showCinematicHelper !== 'function') return;
            const extraMsg = extras.length > 0 ? `\n\n👥 Burada ayrıca konuşabileceğiniz kişiler var: ${extras.map(e => e.name).join(', ')}` : '';
            window.showCinematicHelper(
                `Amirim, ${bld.title} içine girdik. ${npc.name} ile konuşabilir, etraftaki delilleri inceleyebilirsiniz.${extraMsg}`,
                false, `yikikkoy_enter_${bld.id}`, false, this.cetinInfo()
            );
        }, 1800);
    },

    clearInteriorMarkers: function () {
        document.querySelectorAll('.yikikkoy-interior-npc-marker, .yikikkoy-clue-hotspot').forEach(el => el.remove());
    },

    renderClueHotspots: function (bld) {
        const canvas = document.getElementById('interior-stage-canvas');
        if (!canvas) return;
        canvas.querySelectorAll('.clue-hotspot').forEach(el => el.remove());

        bld.hotspots.forEach(clue => {
            const spot = document.createElement('div');
            spot.className = 'yikikkoy-clue-hotspot clue-hotspot hidden-clue';
            spot.title = clue.name;
            spot.style.top = clue.top;
            spot.style.left = clue.left;

            const img = document.createElement('img');
            img.src = clue.img;
            img.alt = clue.name;
            img.className = 'yikikkoy-clue-img';
            img.onerror = () => {
                const icon = document.createElement('i');
                icon.className = 'fa-solid fa-magnifying-glass yikikkoy-clue-icon';
                img.replaceWith(icon);
            };
            const label = document.createElement('span');
            label.className = 'yikikkoy-clue-label';
            label.textContent = clue.name;
            spot.appendChild(img);
            spot.appendChild(label);

            spot.addEventListener('click', (e) => {
                e.stopPropagation();
                if (typeof window.openBuildingClueModal === 'function') window.openBuildingClueModal(clue, bld.npcId);
                else if (typeof window.openClueInspect === 'function') window.openClueInspect(clue, bld.npcId);
            });
            canvas.appendChild(spot);
        });
    },

    getInteriorPos: function (extra, bldId, idx) {
        const layout = window.YIKIKKOY_INTERIOR_LAYOUTS && window.YIKIKKOY_INTERIOR_LAYOUTS[bldId];
        if (layout && layout[extra.id]) return layout[extra.id];
        return { top: `${55 + idx * 6}%`, left: `${30 + idx * 20}%` };
    },

    renderInteriorOccupants: function (extras, bld) {
        const canvas = document.getElementById('interior-stage-canvas');
        if (!canvas || !extras.length) return;
        extras.forEach((extra, idx) => {
            const pos = this.getInteriorPos(extra, bld.id, idx);
            const marker = document.createElement('div');
            marker.className = 'yikikkoy-interior-npc-marker';
            marker.style.top = pos.top;
            marker.style.left = pos.left;
            marker.title = `${extra.name} ile Konuş`;
            marker.innerHTML = `
                <span class="yikikkoy-npc-bubble"><i class="fa-solid fa-comment-dots"></i></span>
                <span class="yikikkoy-npc-tag">${extra.name}</span>
            `;
            marker.onclick = (e) => {
                e.stopPropagation();
                this.openExtraNpcTalk(extra);
            };
            canvas.appendChild(marker);
        });
    },

    openExtraNpcTalk: function (extra) {
        this.registerData();
        if (!window.yikikkoyTalkedExtraNpcs) window.yikikkoyTalkedExtraNpcs = new Set();
        window.yikikkoyTalkedExtraNpcs.add(extra.numericId);
        window.activeNpcId = extra.numericId;
        if (typeof window.openNpcTalk === 'function') window.openNpcTalk(extra.numericId);
    },

    // =============================
    // 11. HARİTAYI TEMİZLE
    // =============================
    clearMap: function () {
        document.body.classList.remove('yikikkoy-theme');
        const screen = document.getElementById('town-map-screen');
        const stage = document.getElementById('town-map-stage');
        this.clearInteriorMarkers();
        document.querySelectorAll('.yikikkoy-street-npc, .yk-night-hud, .yk-ledger-spot').forEach(el => el.remove());
        if (screen) screen.classList.remove('yikikkoy-active');
        if (stage) {
            stage.classList.remove('yikikkoy-active');
            stage.querySelectorAll('[class*="building-yikikkoy-"]').forEach(el => el.remove());
            if (window.currentActiveTown === 'gizemli') {
                stage.querySelectorAll('.map-building:not([class*="building-golge-"]):not([class*="building-sisoren-"]):not([class*="building-yikikkoy-"])')
                    .forEach(el => { el.style.display = ''; });
            }
        }
        const guide = document.getElementById('hizir-quick-tip-btn');
        if (guide) guide.style.display = 'none';
    },

    // =============================
    // 12. BULDUM (SUÇLAMA) EKRANI KARTLARI
    // =============================
    renderFoundCards: function (grid, ctx) {
        // Kart yapısı diğer kasabalarla (Gizemli, Gölgeşehir, Sisören) birebir aynıdır:
        // polaroid kart, fotoğraf, isim, rol, soru sayısı, Notlar, Suçlu / Masum.
        this.registerData();
        grid.classList.remove('desk-photos-grid', 'golge-sehir-grid', 'sisoren-grid');
        grid.classList.add('yikikkoy-grid');
        const accent = '#c2410c';
        const photo = (id, npc) => `
            <div class="found-npc-photo-wrap">
                <img src="${npc.portrait}" alt="${npc.name}" class="found-npc-img" data-npc-id="${id}" title="Konuşma geçmişini görüntüle"
                     onerror="this.outerHTML='<div class=&quot;yikikkoy-photo-fallback&quot; data-npc-id=&quot;${id}&quot; title=&quot;Konuşma geçmişini görüntüle&quot;><i class=&quot;fa-solid fa-user-secret&quot;></i><span>ŞÜPHELİ #${id - 400}</span></div>'">
            </div>`;

        // Ana şüpheliler (21)
        this.cfg().buildings.forEach(b => {
            const id = b.npcId;
            const npc = window.NPC_DATA[id];
            if (!npc) return;
            const asked = ctx.askedQuestionCount[id] || 0;
            const talked = ctx.dialogHistory[id] && ctx.dialogHistory[id].length > 0;
            const innocent = ctx.isInnocent(id);
            const card = document.createElement('div');
            card.className = `found-npc-card yikikkoy-card ${innocent ? 'innocent-marked' : ''}`;
            card.innerHTML = `
                ${innocent ? '<div class="innocent-stamp">MASUM</div>' : ''}
                ${photo(id, npc)}
                <div class="found-npc-name">${npc.name}</div>
                <div class="found-npc-role">${npc.building} (${npc.role || npc.building})</div>
                ${talked ? `<div style="font-size:0.8rem; color:${accent}; font-weight:bold; margin-bottom:6px;"><i class="fa-solid fa-comment-check"></i> ${asked} Soru Soruldu</div>` : '<div style="font-size:0.8rem; color:#888; margin-bottom:6px;">Henüz konuşulmadı</div>'}
                <div class="found-npc-actions">
                    <button class="btn btn-outline" style="width:100%; margin-bottom:6px;" onclick="window.showNpcHistory(${id})"><i class="fa-solid fa-comments"></i> Notlar</button>
                </div>
                <div class="found-npc-actions" style="display:flex; gap:6px; width:100%;">
                    ${innocent
                        ? '<button class="btn btn-success" style="width:100%; pointer-events:none;" disabled><i class="fa-solid fa-shield-check"></i> MASUM İLAN EDİLDİ</button>'
                        : `<button class="btn btn-danger" style="flex:1;" onclick="if(typeof window.playJudgeGavelTripleStrike==='function')window.playJudgeGavelTripleStrike(); window.accuseNpc(${id});"><i class="fa-solid fa-handcuffs"></i> Suçlu</button>
                           <button class="btn btn-success" style="flex:1;" onclick="window.innocentNpc(${id})"><i class="fa-solid fa-shield-halved"></i> Masum</button>`}
                </div>`;
            grid.appendChild(card);
        });

        // Konuşulan yan karakterler (Sisören'deki "Yan Şüpheliler" bölümüyle aynı)
        const talkedExtras = window.yikikkoyTalkedExtraNpcs ? [...window.yikikkoyTalkedExtraNpcs] : [];
        if (talkedExtras.length > 0) {
            const separator = document.createElement('div');
            separator.style.cssText = 'grid-column: 1 / -1; text-align: center; padding: 12px; border-top: 1px solid rgba(234, 88, 12, 0.35); margin-top: 10px;';
            separator.innerHTML = '<span style="color: #fdba74; font-size: 0.85rem; font-weight: 700; letter-spacing: 1px;"><i class="fa-solid fa-users"></i> KONUŞULAN KÖYLÜLER (Yan Şüpheliler)</span>';
            grid.appendChild(separator);

            talkedExtras.forEach(id => {
                const npc = window.NPC_DATA[id];
                if (!npc) return;
                const asked = ctx.askedQuestionCount[id] || 0;
                const talked = ctx.dialogHistory[id] && ctx.dialogHistory[id].length > 0;
                const innocent = ctx.isInnocent(id);
                const card = document.createElement('div');
                card.className = `found-npc-card yikikkoy-card yikikkoy-extra-card ${innocent ? 'innocent-marked' : ''}`;
                card.innerHTML = `
                    ${innocent ? '<div class="innocent-stamp">MASUM</div>' : ''}
                    <div class="found-npc-photo-wrap" data-npc-id="${id}" title="${npc.name}">
                        <img src="${npc.portrait}" class="found-npc-photo" alt="${npc.name}" onerror="this.onerror=null; this.src='images/dedektif.png';">
                    </div>
                    <div class="found-npc-name" style="font-size: 0.8rem;">${npc.name}</div>
                    <div class="found-npc-role">${npc.building || 'Sokak'} (${npc.role || 'Köylü'})</div>
                    ${talked ? `<div style="font-size:0.75rem; color:${accent}; font-weight:bold; margin-bottom:6px;"><i class="fa-solid fa-comment-check"></i> ${asked} Soru</div>` : ''}
                    <div class="found-npc-actions" style="display:flex; gap:6px; width:100%;">
                        ${innocent
                            ? '<button class="btn btn-success" style="width:100%; pointer-events:none; font-size:0.75rem;" disabled><i class="fa-solid fa-shield-check"></i> MASUM</button>'
                            : `<button class="btn btn-danger" style="flex:1; font-size:0.75rem;" onclick="window.accuseNpc(${id})"><i class="fa-solid fa-handcuffs"></i> Suçla</button>
                               <button class="btn btn-success" style="flex:1; font-size:0.75rem;" onclick="window.innocentNpc(${id})"><i class="fa-solid fa-shield-halved"></i> Masum</button>`}
                    </div>`;
                grid.appendChild(card);
            });
        }

        // Fotoğrafa (ya da yer tutucuya) tıklayınca konuşma geçmişi — diğer kasabalardaki gibi.
        // Izgara tüm kasabalarda ortak olduğundan dinleyici bir kez bağlanır ve yalnızca Yıkıkköy'de çalışır.
        if (!grid.dataset.yikikkoyHistoryBound) {
            grid.dataset.yikikkoyHistoryBound = '1';
            grid.addEventListener('click', e => {
                if (window.currentActiveTown !== 'yikikkoy') return;
                const t = e.target.closest('.found-npc-img, .yikikkoy-photo-fallback');
                if (t && grid.contains(t)) window.showNpcHistory(parseInt(t.getAttribute('data-npc-id')));
            });
        }
    },

    // =============================
    // 13. OTOPSİ GÖSTERGESİ
    // =============================
    // 11.5 REHBER DE ŞÜPHELİ: Kayıkçı Hızır Reis (422) katil olabilir
    // =============================
    GUIDE_ID: 422,
    isGuideGuilty: function () { return Number(window.guiltyNpcId) === this.GUIDE_ID; },
    guideScapegoat: function () {
        if (!this._scapegoat) {
            const pool = [421, 406, 413, 410]; // Muhtar, Ambarcı, Kahveci, Hancı: iskeleye yakın, motifi güçlü
            this._scapegoat = pool[Math.floor(Math.random() * pool.length)];
        }
        return this.cfg().buildings.find(b => b.npcId === this._scapegoat);
    },

    // =============================
    // 12. KIZIL AY GECESİ: ay alçalır, göl yükselir, göl bir delil geri getirir
    // Saat = girilen bina sayısı (her bina gecenin bir saati). Durum bina sayısından türetilir;
    // app.js'in kasaba başına sakladığı visitedBuildings kaydıyla birlikte taşınır.
    // =============================
    NIGHT: {
        moonSetAt: 12,          // 12. binadan sonra ay batar: yeni binaya girilemez, suçlama açılır
        ledgerAt: 4,            // 4. binadan sonra göl, Nazif'in borç defterinin sayfalarını iskeleye vurur
        ledgerClueId: 4999,
        ledgerPos: { top: '41%', left: '87%' },
        floods: [               // kıyıdaki binalar sırayla su altında kalır (girilmemiş olanlar kapanır)
            { at: 5, ids: ['iskele_ambari', 'balikci_barakasi'] },
            { at: 8, ids: ['kayikhane', 'su_degirmeni'] },
            { at: 10, ids: ['gol_feneri'] }
        ]
    },

    resetNight: function () {
        this.nightAnnounced = 0;
        this.ledgerNames = null;
        this._scapegoat = null;
        this.moonSetHandled = false;
        document.querySelectorAll('.yk-night-hud, .yk-ledger-spot').forEach(el => el.remove());
    },

    floodedIds: function (count) {
        if (count === undefined) count = this.visitedCount();
        const ids = new Set();
        this.NIGHT.floods.forEach(f => { if (count >= f.at) f.ids.forEach(id => ids.add(id)); });
        return ids;
    },

    isFlooded: function (bld) {
        return !this.isVisited(bld.npcId) && this.floodedIds().has(bld.id);
    },

    isMoonDown: function () { return this.visitedCount() >= this.NIGHT.moonSetAt; },

    nightBlocksEntry: function (bld) {
        const say = (t, key) => {
            if (typeof window.showCinematicHelper === 'function') window.showCinematicHelper(t, false, key, false, this.guideInfo());
        };
        if (this.isMoonDown()) {
            if (this.isGuideGuilty()) {
                if (typeof window.showCinematicHelper === 'function') window.showCinematicHelper('Amirim, Hızır Reis ortada yok! Kayığı da iskelede değil. Bizi buraya getiren adam şafakla kaçıyor. Ya şimdi suçlarız ya hiç!', false, 'yikikkoy_moon_block_hizir', false, this.cetinInfo());
                return true;
            }
            say('Ay battı Dedektif Bey. Bu karanlıkta kapı açan olmaz. Elinizdekiyle karar verin; şafak sökmeden katil gölü geçer.', 'yikikkoy_moon_block');
            return true;
        }
        if (this.isFlooded(bld)) {
            say(`${bld.title} su altında kaldı. Göl içindekileri aldı, geri vermez. ${bld.npc.name} iskelede titriyor; onu suçlama panosunda bulursunuz.`, `yikikkoy_flood_${bld.id}`);
            return true;
        }
        return false;
    },

    // Kurbanın borç defterinden üç isim: biri katil, ikisi rastgele. Bir davada bir kez seçilir.
    getLedgerNames: function () {
        if (this.ledgerNames) return this.ledgerNames;
        const r = this.cfg().npcRange;
        const g = Number(window.guiltyNpcId) || 0;
        const pool = [];
        for (let id = r[0]; id <= r[1]; id++) if (id !== g) pool.push(id);
        const picks = [];
        while (picks.length < 2 && pool.length) picks.push(pool.splice(Math.floor(Math.random() * pool.length), 1)[0]);
        if (g >= r[0] && g <= r[1]) picks.splice(Math.floor(Math.random() * 3), 0, g);
        this.ledgerNames = picks.map(id => (window.NPC_DATA[id] || {}).name || `#${id}`);
        return this.ledgerNames;
    },

    ledgerClue: function () {
        const n = this.getLedgerNames();
        return {
            id: this.NIGHT.ledgerClueId,
            name: 'Islak Borç Defteri Sayfaları',
            desc: `Göl, kurbanın cebinden eksik çıkan borç defterinin üç yaprağını iskeleye vurdu. Mürekkep dağılmış; okunabilen tek satır: "Kızıl Ay gecesi tahsil edilecek: ${n.join(', ')}." Üç isimden biri o gece borcunu kanla kapattı.`,
            img: window.resolveImg ? window.resolveImg(`images/towns/yikikkoy/deliller/${this.NIGHT.ledgerClueId}.jpg`, 'clue') : `images/towns/yikikkoy/deliller/${this.NIGHT.ledgerClueId}.jpg`,
            relatedNPCId: 0,
            town: 'yikikkoy',
            fingerprintSpot: null,
            bloodSpot: null
        };
    },

    applyNight: function (stage) {
        if (window.currentActiveTown !== 'yikikkoy') return;
        const N = this.NIGHT;
        const count = this.visitedCount();
        const flooded = this.floodedIds(count);

        // Su altındaki binalar
        this.cfg().buildings.forEach(bld => {
            const el = stage.querySelector(`.building-yikikkoy-${bld.id}`);
            if (!el) return;
            const isFlood = flooded.has(bld.id) && !this.isVisited(bld.npcId);
            el.classList.toggle('yk-flooded', isFlood);
            if (isFlood) {
                const tag = el.querySelector('.building-hover-tag');
                if (tag) tag.innerHTML = `<i class="fa-solid fa-water"></i> ${bld.hoverTag} — SULAR ALTINDA`;
            }
        });

        // Ay / saat göstergesi
        let hud = document.querySelector('.yk-night-hud');
        if (!hud) {
            hud = document.createElement('div');
            hud.className = 'yk-night-hud';
            stage.appendChild(hud);
        }
        const left = Math.max(0, N.moonSetAt - count);
        const pct = Math.min(100, Math.round(count / N.moonSetAt * 100));
        hud.classList.toggle('yk-moon-down', left === 0);
        hud.innerHTML = `
            <div class="yk-moon" style="--yk-moon-drop:${pct}%"><span></span></div>
            <div class="yk-night-text">
                <strong>${left === 0 ? 'AY BATTI' : 'KIZIL AY'}</strong>
                <small>${left === 0 ? 'Şafak sökmeden suçlayın' : `Batmasına ${left} bina`}${flooded.size ? ` · ${flooded.size} bina sular altında` : ''}</small>
            </div>`;
        hud.title = 'Her girilen bina gecenin bir saatidir. Ay battığında yeni binaya girilemez.';

        // Gölün geri getirdiği delil
        document.querySelectorAll('.yk-ledger-spot').forEach(el => el.remove());
        if (count >= N.ledgerAt) {
            const clue = this.ledgerClue();
            const inBag = (window.currentBag || []).some(b => b.id === clue.id);
            const spot = document.createElement('div');
            spot.className = 'yk-ledger-spot clue-hotspot' + (inBag ? ' yk-taken' : '');
            spot.style.top = N.ledgerPos.top;
            spot.style.left = N.ledgerPos.left;
            spot.title = clue.name;
            spot.innerHTML = '<i class="fa-solid fa-scroll"></i><span>Göl bir şey getirdi</span>';
            spot.onclick = (e) => {
                e.preventDefault(); e.stopPropagation();
                if (typeof window.openBuildingClueModal === 'function') window.openBuildingClueModal(clue, 0);
            };
            stage.appendChild(spot);
        }

        this.announceNight(count);
    },

    // Yeni bir gece eşiği geçildiyse rehber bir kez haber verir (geçilen en yüksek eşik)
    announceNight: function (count) {
        const N = this.NIGHT;
        const title = id => (this.cfg().buildings.find(b => b.id === id) || {}).title;
        const steps = [
            { at: N.ledgerAt, text: 'Dedektif Bey, iskeleye bakın! Göl kıyıya bir şey vurdu... Islak kâğıtlar. Göl yalan söylemez demiştim.' },
            ...N.floods.map(f => ({
                at: f.at,
                text: `Su yükseliyor! ${f.ids.map(title).filter(Boolean).join(' ve ')} göle gömülüyor. Girmediğimiz yere artık giremeyiz.`
            })),
            { at: N.moonSetAt, text: 'Ay battı... Kayığım iskelede yok Dedektif Bey! Katil şafakla karşı kıyıya geçecek. Şimdi suçlayın, yoksa hiç.' }
        ].filter(st => count >= st.at).sort((a, b) => a.at - b.at);
        const last = steps[steps.length - 1];
        if (!last || last.at <= (this.nightAnnounced || 0)) return;
        this.nightAnnounced = last.at;
        setTimeout(() => {
            if (window.currentActiveTown !== 'yikikkoy') return;
            const hizirGone = last.at === N.moonSetAt && this.isGuideGuilty();
            const text = hizirGone ? 'Amirim! Hızır Reis kayboldu, kayığı da yok! Kızıl Ay battı... Bizi bu köye getiren adam şafakla gölü geçecek. Hemen karar verin!' : last.text;
            if (typeof window.showCinematicHelper === 'function') window.showCinematicHelper(text, false, `yikikkoy_night_${last.at}`, false, hizirGone ? this.cetinInfo() : this.guideInfo());
            if (last.at === N.moonSetAt && !this.moonSetHandled) {
                this.moonSetHandled = true;
                setTimeout(() => document.getElementById('found-btn')?.click(), 2600);
            }
        }, 900);
    },

    visitedCount: function () {
        const r = this.cfg().npcRange;
        const set = new Set(this.visitedYikikkoyBuildings);
        if (window.visitedBuildings) window.visitedBuildings.forEach(id => { if (id >= r[0] && id <= r[1]) set.add(id); });
        return set.size;
    },

    updateAutopsyUI: function () {
        if (window.currentActiveTown !== 'yikikkoy') return;
        const reqB = this.cfg().requiredBuildings;
        const reqL = this.cfg().requiredLabs;
        const labs = window.submittedForensicCountYikikkoy || 0;
        const container = document.getElementById('autopsy-timer-container');
        if (!container) return;
        if (window.isAutopsyReadyYikikkoy) {
            container.classList.remove('hidden', 'pending', 'active-timer');
            container.classList.add('ready');
            container.innerHTML = '<i class="fa-solid fa-file-signature"></i> ✓ OTOPSİ RAPORU HAZIR! (TIKLA)';
            return;
        }
        if (window.isAutopsyTimerStartedYikikkoy) return;
        container.classList.remove('hidden', 'ready', 'active-timer');
        container.classList.add('pending');
        container.innerHTML = `<i class="fa-solid fa-clock-rotate-left"></i> OTOPSİ: BİNA ${this.visitedCount()}/${reqB} | LAB ${labs}/${reqL}`;
    }
};

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', () => window.YikikkoyEngine.init());
} else {
    window.YikikkoyEngine.init();
}
