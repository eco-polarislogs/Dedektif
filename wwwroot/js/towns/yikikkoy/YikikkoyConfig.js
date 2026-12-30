/**
 * YIKIKKÖY KONFİGÜRASYON MODÜLÜ (v2.0)
 * Göl kıyısında yarı terk edilmiş köy — 1887 — Kızıl Ay
 * 21 isimli bina = 21 şüpheli (Gizemli 5, Gölgeşehir 8, Sisören 13, Yıkıkköy 21)
 * NPC: 401-422 (422 = rehber Kayıkçı Hızır Reis, o da katil olabilir) | Yan karakterler: 501-506 | Delil ID: npcId*10 + 1..6 (bina başına 6 delil)
 * Otopsi sayacı: 6 bina + 6 delil | Çanta: 10 delil
 *
 * Hikâye verisi (konuşmalar, sırlar, deliller, ilişkiler) YikikkoyStoryData.js'ten gelir.
 * O dosya scratch/build_yikikkoy_story.py ile üretilir; sunucudaki yerel yapay zekâ da
 * aynı veriyi Data/yikikkoy_story.json'dan okur.
 *
 * GÖRSELLER: liste docs/yikikkoy_gorsel_listesi.md. Eksik görsel olursa motor yedek kart gösterir.
 */

(function buildYikikkoyConfig() {
    const IMG = 'images/towns/yikikkoy';
    const STORY = window.YIKIKKOY_STORY;
    if (!STORY) {
        console.error('Yıkıkköy hikâye verisi (YikikkoyStoryData.js) yüklenmedi.');
        return;
    }

    // Her tur 4 buton; 5 tur = 5 soru hakkı. app.js / getQuestions bu kategori sırasını kullanır.
    const ROUND_CATEGORIES = ['tanisma', 'derinlesme', 'yuzlestirme', 'baski', 'son'];

    const toQuestions = rounds => rounds.flatMap((round, r) =>
        round.map(([q, a]) => ({ q, a, difficulty: r + 1, category: ROUND_CATEGORIES[r], round: r })));

    // Bina içi yan karakter balon konumları
    const INTERIOR_LAYOUTS = {
        han: { primary: { top: '58%', left: '64%' }, han_cirak_yakup: { top: '60%', left: '30%' } },
        kahvehane: { primary: { top: '56%', left: '66%' }, kahve_topcu_necip: { top: '58%', left: '28%' } },
        hamam: { primary: { top: '56%', left: '62%' }, hamam_saliha: { top: '62%', left: '32%' } }
    };

    // 6 delil yuvası (iç mekân görseli üzerinde %)
    const clueSlots = [
        { top: '62%', left: '20%' }, { top: '72%', left: '46%' }, { top: '60%', left: '74%' },
        { top: '40%', left: '34%' }, { top: '44%', left: '84%' }, { top: '30%', left: '58%' }
    ];
    // Not: alt %22'lik şerit yardımcı diyalog çubuğunun altında kalır, oraya delil koyma.

    const buildings = STORY.suspects.map(s => {
        const interior = `${IMG}/interiors/${s.id}_interior.jpg`;
        // Rehber Hızır Reis (422) için ayrı portre çizilmez; mevcut rehber görseli kullanılır
        const portraitPath = s.npcId === 422 ? `${IMG}/npcler/kayikci_hizir_helper.png` : `${IMG}/npcler/npc_${s.npcId}.jpg`;
        // Çizimi olmayan portre istenmesin (404): görsel listesine bakılır, yoksa kor renkli silüet kart
        const portrait = window.resolveImg ? window.resolveImg(portraitPath, 'portrait') : portraitPath;
        const questions = toQuestions(s.rounds);
        // Hazır butonlarda da ince bir ele veriş: bu kişi katilse baskı turunun ilk cevabı ve son turun
        // son cevabı, karakterin gerginlik cümlesiyle biter (app.js question.guiltyResponse'u okur).
        if (s.nervous) {
            [questions.find(q => q.round === 3), questions.filter(q => q.round === 4).pop()].forEach(q => {
                if (q) q.guiltyResponse = { [s.npcId]: `${q.a} *Bir an duraksar* ${s.nervous}` };
            });
        }
        return {
            id: s.id,
            npcId: s.npcId,
            title: s.title,
            hoverTag: s.tag,
            icon: s.icon,
            hasSign: true,
            interiorImg: interior,
            details: s.details,
            style: { left: `${s.box[0]}%`, top: `${s.box[1]}%`, width: `${s.box[2]}%`, height: `${s.box[3]}%` },
            tip: s.tip,
            banter: s.banter,
            weaponClueId: s.npcId * 10 + s.weapon + 1,
            printClueId: s.npcId * 10 + s.print + 1,
            npc: {
                id: s.npcId,
                name: s.name,
                gender: s.gender,
                age: s.age,
                building: s.title,
                role: s.role,
                portrait: portrait,
                img: portrait,
                bg: interior,
                talkBg: portrait,
                greeting: s.greeting,
                secret: s.secret,
                questions: questions.slice(0, 4),
                murderStory: s.murderStory
            },
            hotspots: s.clues.map(([name, desc, fp, blood], i) => ({
                id: s.npcId * 10 + i + 1,
                name, desc,
                img: window.resolveImg ? window.resolveImg(`${IMG}/deliller/${s.npcId * 10 + i + 1}.jpg`, 'clue') : `${IMG}/deliller/${s.npcId * 10 + i + 1}.jpg`,
                top: clueSlots[i].top, left: clueSlots[i].left,
                relatedNPCId: s.npcId,
                fingerprintSpot: fp ? { xRatio: 0.45 + (i % 3) * 0.08, yRatio: 0.4 + (i % 2) * 0.15, angle: 0 } : null,
                bloodSpot: blood ? { xRatio: 0.55, yRatio: 0.5, angle: 0 } : null
            })),
            _questions: questions
        };
    });

    const fallbackQuestions = {};
    buildings.forEach(b => { fallbackQuestions[b.npcId] = b._questions; delete b._questions; });

    const extraNpcs = STORY.extras.map(e => {
        const portrait = window.resolveImg ? window.resolveImg(`${IMG}/npcler/npc_${e.numericId}.jpg`, 'portrait') : `${IMG}/npcler/npc_${e.numericId}.jpg`;
        const bg = e.buildingId ? `${IMG}/interiors/${e.buildingId}_interior.jpg` : `${IMG}/yikikkoy_map_clean.jpg`;
        return {
            id: e.id, numericId: e.numericId, buildingId: e.buildingId, mapPos: e.mapPos,
            name: e.name, age: e.age, gender: e.gender, role: e.role,
            isExtra: true, isChild: !!e.isChild, canBeGuilty: false,
            portrait, bg, talkBg: portrait,
            greeting: e.greeting,
            questions: toQuestions(e.rounds)
        };
    });

    window.YIKIKKOY_INTERIOR_LAYOUTS = INTERIOR_LAYOUTS;

    window.YIKIKKOY_CONFIG = {
        townId: 'yikikkoy',
        townName: 'Yıkıkköy',
        mapImage: `${IMG}/yikikkoy_map_clean.jpg`,
        victimName: STORY.victim,
        requiredBuildings: 6,
        requiredLabs: 6,
        maxBagSize: 10,
        roundCategories: ROUND_CATEGORIES,
        npcRange: [401, 422],
        extraRange: [501, 599],
        clueRange: [4000, 4999],

        storyIntroText: STORY.storyIntroText,
        envelopeText: STORY.envelopeText,

        assistants: {
            primary: { name: 'Yardımcı Dedektif Çetin', portrait: 'images/dedektif_helper.png', subtitle: 'Olay Yeri & Adli Analiz Uzmanı' },
            guide: {
                key: 'hizir',
                name: 'KAYIKÇI HIZIR REİS',
                shortName: 'HIZIR REİS',
                portrait: `${IMG}/npcler/kayikci_hizir_helper.png`
            },
            introDialogue: [
                { speaker: 'Çetin', text: 'Gölün karşı kıyısına vardık amirim. Şu aya bakın... Kan gibi kırmızı. Köylüler buna Kızıl Ay diyormuş.' },
                { speaker: 'Hızır', text: 'Hoş geldiniz beyler. Sizi karşıdan ben getirdim, ben de götürürüm. Kayıkçı Hızır Reis derler bana, kırk yıldır bu gölde kürek çekerim.' },
                { speaker: 'Çetin', text: 'Reis, köy neden bu halde? Yarısı yıkık, yarısı boş.' },
                { speaker: 'Hızır', text: 'Üç yıl önce bent yarıldı Çetin Bey. Göl aşağı mahalleyi bir gecede yuttu. Yirmi üç cenaze kaldırdık, altı çocuğu göl hiç geri vermedi. O gece ben on dört kişiyi kayığa aldım... gerisine yetişemedim.' },
                { speaker: 'Çetin', text: 'Ya Nazif Bey? Cesedi kim buldu?' },
                { speaker: 'Hızır', text: 'Ambarcı Hüsnü buldu, iskelenin ucunda. Nazif Bey yıllarca bendin parasını topladı ama bent hiç tamir edilmedi. Taşkından sonra da ölülerin evlerini, tarlalarını, mezarlığı bile üstüne geçirdi. Bu köyde ona ağlayan tek kişi yok.' },
                { speaker: 'Çetin', text: 'Amirim, yirmi bir bina, yirmi bir şüpheli. Herkesin yüreğinde bir yara var. Ama içlerinden biri bu yarayı kanla kapatmaya kalkmış.' },
                { speaker: 'Hızır', text: 'Göl yalan söylemez Çetin Bey, her şeyi er geç kıyıya getirir. Haydi, binaları gezin. Ben iskelede beklerim.' }
            ]
        },

        buildings,
        extraNpcs,
        fallbackQuestions
    };
})();
