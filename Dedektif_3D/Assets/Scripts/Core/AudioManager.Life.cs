using UnityEngine;

namespace Dedektif3D.Core
{
    /// <summary>
    /// Yaşayan ses dünyası (hepsi koddan sentez):
    ///  • Şüpheli konuşurken metnin altında kişiye özgü mırıltı sesi (kadın / erkek, yaşa göre perde, sesli harf formantları).
    ///  • İç mekânın ses tonu: kahvehane / handa uğultu ve fincan şıngırtısı, demirhanede ocak çıtırtısı ve örs, kıyı binalarında su şapırtısı,
    ///    diğer odalarda boğuk oda sesi ve duvar saatinin tıkırtısı.
    ///  • Dış mekân: Yıkıkköy'de göl kıyısına vuran su ve çürük tahta gıcırtısı, Karaorman'da baykuş ve çatırdayan dal,
    ///    diğer kasabalarda uzaktan köpek havlaması.
    /// </summary>
    public partial class AudioManager
    {
        AudioSource _bed, _voice;
        AudioClip _voiceM, _voiceF, _walla, _roomTone, _fire, _water, _clank, _clink, _bark, _owl, _splash, _twig;
        string _roomKind, _townId;
        float _bedVol, _nextAccent, _voiceUntil;

        void EnsureLife()
        {
            if (_bed != null) return;
            _bed = Src(true, 0f);
            _voice = Src(true, 0f);
        }

        // =================================================================
        //  KONUŞMA MIRILTISI
        // =================================================================
        /// <summary>Şüphelinin cevabı yazılırken arkada kendi sesiyle mırıldanması (yaklaşık metnin okunma süresi kadar).</summary>
        public void Murmur(bool female, int age, int seed, float seconds, int stress = 0)
        {
            EnsureLife();
            if (female && _voiceF == null) _voiceF = MakeBabble("ses_kadin", 9f, 205f, 11);
            if (!female && _voiceM == null) _voiceM = MakeBabble("ses_erkek", 9f, 112f, 7);
            _voice.clip = female ? _voiceF : _voiceM;
            // Kişiye özgü perde: yaşlılar daha pes, gençler daha tiz; her şüphelinin sesi biraz farklı
            float ageK = Mathf.InverseLerp(20f, 75f, age <= 0 ? 40 : age);
            // Gerginlik arttıkça ses tizleşir ve hızlanır (stres 100'de yaklaşık %12)
            _voice.pitch = Mathf.Lerp(1.1f, 0.88f, ageK) * (0.94f + (seed * 37 % 13) / 100f) * (1f + Mathf.Clamp(stress, 0, 100) * 0.0012f);
            _voice.time = Random.Range(0f, _voice.clip.length * 0.7f);
            _voice.volume = Muted ? 0f : 0.32f * GameSettings.Effects;
            if (!_voice.isPlaying) _voice.Play();
            _voiceUntil = Time.time + Mathf.Clamp(seconds, 0.6f, 9f);
        }

        // =================================================================
        //  ORTAM SESİ
        // =================================================================
        /// <summary>İçeri girince odanın ses tonu; null = dışarı çıkıldı (kasabanın ortam sesine döner).</summary>
        public void SetRoom(string archetype, string rawKey)
        {
            EnsureLife();
            _roomKind = archetype == null ? null : Classify(archetype, rawKey);
            ApplyBed();
            ApplyReverb();
            _nextAccent = Time.time + Random.Range(2f, 6f);
        }

        static string Classify(string arch, string raw)
        {
            raw = raw ?? "";
            if (raw == "iskele_ambari" || raw == "kayikhane" || raw == "balikci_barakasi" || raw == "su_degirmeni" || raw == "gol_feneri" || raw == "hamam") return "water";
            if (arch == "demirci" || raw == "komur") return "forge";
            if (arch == "kahvehane" || raw == "han") return "crowd";
            return "room";
        }

        void SetTownBed(TownData t)
        {
            EnsureLife();
            _townId = t != null ? t.Id : null;
            ApplyBed();
        }

        void ApplyBed()
        {
            AudioClip clip; float vol;
            switch (_roomKind)
            {
                case "water": clip = _water ?? (_water = MakeWater(10f)); vol = 0.32f; break;
                case "forge": clip = _fire ?? (_fire = MakeFire(7f)); vol = 0.34f; break;
                case "crowd": clip = _walla ?? (_walla = MakeWalla(12f)); vol = 0.2f; break;
                case "room": clip = _roomTone ?? (_roomTone = MakeRoomTone(8f)); vol = 0.22f; break;
                default:
                    if (_townId == "yikikkoy") { clip = _water ?? (_water = MakeWater(10f)); vol = 0.2f; }
                    else { clip = null; vol = 0f; }
                    break;
            }
            _bedVol = vol;
            if (clip == null) { _bed.Stop(); return; }
            if (_bed.clip != clip) { _bed.clip = clip; _bed.time = Random.Range(0f, clip.length * 0.8f); }
            if (!_bed.isPlaying) _bed.Play();
        }

        void TickLife()
        {
            if (_bed == null) return;
            float amb = Muted ? 0f : GameSettings.Ambience;
            _bed.volume = Mathf.MoveTowards(_bed.volume, _bedVol * amb, Time.unscaledDeltaTime * 0.6f);
            if (_voice.isPlaying)
            {
                if (Time.time > _voiceUntil) _voice.volume = Mathf.MoveTowards(_voice.volume, 0f, Time.unscaledDeltaTime * 2.5f);
                if (_voice.volume <= 0.001f && Time.time > _voiceUntil) _voice.Stop();
            }
            var gm = GameManager.Instance;
            if (Muted || gm == null || gm.Phase != GamePhase.Playing || Time.time < _nextAccent) return;
            _nextAccent = Time.time + Random.Range(6f, 16f);
            float v = 0.45f * amb;
            switch (_roomKind)
            {
                case "forge": _sfx.PlayOneShot(_clank ?? (_clank = MakeClank()), v); break;
                case "crowd": _sfx.PlayOneShot(_clink ?? (_clink = MakeClink()), v * 0.7f); break;
                case "water": if (Random.value < 0.5f) _sfx.PlayOneShot(_splash ?? (_splash = MakeSplash()), v * 0.5f); break;
                case "room": break;
                default:
                    if (_townId == "karaorman")
                    {
                        if (Random.value < 0.55f) _sfx.PlayOneShot(_owl ?? (_owl = MakeOwl()), v * 0.55f);
                        else _sfx.PlayOneShot(_twig ?? (_twig = MakeTwig()), v * 0.6f);
                        _nextAccent = Time.time + Random.Range(9f, 20f);
                    }
                    else if (_townId == "yikikkoy")
                    {
                        if (Random.value < 0.5f) _sfx.PlayOneShot(_creak, v * 0.35f);
                        else _sfx.PlayOneShot(_splash ?? (_splash = MakeSplash()), v * 0.5f);
                    }
                    else if (Random.value < 0.35f)
                    {
                        _sfx.PlayOneShot(_bark ?? (_bark = MakeBark()), v * 0.25f);   // uzak köpek
                        _nextAccent = Time.time + Random.Range(18f, 40f);
                    }
                    break;
            }
        }

        // =================================================================
        //  SENTEZ
        // =================================================================
        struct Reso
        {
            float b1, b2, a0, y1, y2;
            public Reso(float freq, float bw)
            {
                float r = Mathf.Exp(-Mathf.PI * bw / Rate);
                b1 = 2f * r * Mathf.Cos(2f * Mathf.PI * freq / Rate); b2 = -r * r; a0 = 1f - r; y1 = y2 = 0f;
            }
            public void Set(float freq, float bw)
            {
                float r = Mathf.Exp(-Mathf.PI * bw / Rate);
                b1 = 2f * r * Mathf.Cos(2f * Mathf.PI * freq / Rate); b2 = -r * r; a0 = 1f - r;
            }
            public float Run(float x) { float y = a0 * x + b1 * y1 + b2 * y2; y2 = y1; y1 = y; return y; }
        }

        static readonly Vector2[] Vowels = { new Vector2(730, 1090), new Vector2(530, 1840), new Vector2(300, 2250), new Vector2(570, 840), new Vector2(320, 900), new Vector2(450, 1500) };

        /// <summary>Anlaşılmayan ama insan sesine benzeyen konuşma: hece hece sesli harf formantları, ünsüz patlamaları, kelime araları, cümle tonlaması.</summary>
        static AudioClip MakeBabble(string name, float seconds, float f0, int seed)
        {
            var rnd = new System.Random(seed);
            float R() => (float)rnd.NextDouble();
            int n = (int)(Rate * seconds);
            var d = new float[n];
            var f1 = new Reso(500, 90); var f2 = new Reso(1500, 140); var f3 = new Reso(2600, 220);
            float phase = 0f, noiseLp = 0f;
            int i = 0;
            while (i < n)
            {
                int syllables = 2 + rnd.Next(4);
                float phraseRise = R() < 0.3f ? 1.12f : 0.94f;   // soru gibi yükselen ya da düşen tonlama
                for (int s = 0; s < syllables && i < n; s++)
                {
                    var v = Vowels[rnd.Next(Vowels.Length)];
                    float k = v.x * (f0 > 160f ? 1.15f : 1f), m = v.y * (f0 > 160f ? 1.12f : 1f);
                    f1.Set(k, 90f); f2.Set(m, 140f);
                    int len = (int)(Rate * (0.09f + R() * 0.12f));
                    int cons = R() < 0.65f ? (int)(Rate * (0.012f + R() * 0.02f)) : 0;
                    float pitch = f0 * (0.92f + R() * 0.16f) * Mathf.Lerp(1f, phraseRise, s / (float)Mathf.Max(1, syllables - 1));
                    for (int j = 0; j < len && i < n; j++, i++)
                    {
                        float t = j / (float)len;
                        float env = Mathf.Min(1f, j / (Rate * 0.015f)) * Mathf.Min(1f, (len - j) / (Rate * 0.03f));
                        float x;
                        if (j < cons)
                        {
                            float w = (float)(rnd.NextDouble() * 2 - 1);
                            noiseLp += (w - noiseLp) * 0.5f;
                            x = (w - noiseLp) * 0.5f;
                            env *= 0.7f;
                        }
                        else
                        {
                            phase += pitch * (1f + 0.04f * Mathf.Sin(t * 9f)) / Rate;
                            if (phase > 1f) phase -= 1f;
                            float glottal = Mathf.Exp(-phase * 6f) - 0.17f;   // ses telleri darbesi
                            x = f1.Run(glottal) * 1.0f + f2.Run(glottal) * 0.6f + f3.Run(glottal) * 0.22f;
                        }
                        d[i] = x * env;
                    }
                }
                int gap = (int)(Rate * (R() < 0.25f ? 0.32f + R() * 0.3f : 0.05f + R() * 0.1f));
                i += gap;
            }
            Normalize(d, 0.6f);
            return LoopClip(name, d, Rate);
        }

        /// <summary>Kahvehane uğultusu: birkaç uzak konuşmanın boğuk karışımı.</summary>
        static AudioClip MakeWalla(float seconds)
        {
            int n = (int)(Rate * seconds);
            var mix = new float[n];
            var pitches = new[] { 105f, 128f, 150f, 196f, 225f };
            for (int v = 0; v < pitches.Length; v++)
            {
                var clip = MakeBabble("w" + v, seconds + 2f, pitches[v], 100 + v * 17);
                var tmp = new float[clip.samples]; clip.GetData(tmp, 0);
                int off = (v * 9973) % Mathf.Max(1, tmp.Length);
                for (int i = 0; i < n; i++) mix[i] += tmp[(i + off) % tmp.Length] * (0.5f + 0.1f * v);
                Object.Destroy(clip);
            }
            float lp = 0f;
            for (int i = 0; i < n; i++) { lp += (mix[i] - lp) * 0.18f; mix[i] = lp; }
            Normalize(mix, 0.5f);
            return LoopClipFromData("walla", mix);
        }

        static AudioClip MakeRoomTone(float seconds)
        {
            int n = (int)(Rate * seconds);
            var d = new float[n];
            var rnd = new System.Random(5);
            float brown = 0f;
            for (int i = 0; i < n; i++)
            {
                brown = Mathf.Clamp(brown + (float)(rnd.NextDouble() * 2 - 1) * 0.02f, -1f, 1f) * 0.998f;
                d[i] = brown * 0.25f;
            }
            // Duvar saati: saniyede bir tik-tak
            for (int s = 0; s < (int)seconds; s++)
            {
                int start = s * Rate + Rate / 3;
                float f = s % 2 == 0 ? 2600f : 2100f;
                for (int j = 0; j < Rate / 60 && start + j < n; j++)
                    d[start + j] += Mathf.Sin(2f * Mathf.PI * f * j / Rate) * Mathf.Exp(-j / (Rate * 0.002f)) * 0.35f;
            }
            Normalize(d, 0.5f);
            return LoopClipFromData("oda", d);
        }

        static AudioClip MakeFire(float seconds)
        {
            int n = (int)(Rate * seconds);
            var d = new float[n];
            var rnd = new System.Random(9);
            float lp = 0f, brown = 0f;
            for (int i = 0; i < n; i++)
            {
                float w = (float)(rnd.NextDouble() * 2 - 1);
                brown = Mathf.Clamp(brown + w * 0.03f, -1f, 1f) * 0.997f;
                lp += (w - lp) * 0.08f;
                d[i] = brown * 0.5f + lp * 0.25f;
                if (rnd.NextDouble() < 0.0009)   // çıtırtı
                {
                    float amp = 0.4f + (float)rnd.NextDouble() * 0.6f;
                    for (int j = 0; j < 220 && i + j < n; j++) d[i + j] += (float)(rnd.NextDouble() * 2 - 1) * amp * Mathf.Exp(-j / 40f);
                }
            }
            Normalize(d, 0.55f);
            return LoopClipFromData("ocak", d);
        }

        static AudioClip MakeWater(float seconds)
        {
            int n = (int)(Rate * seconds);
            var d = new float[n];
            var rnd = new System.Random(21);
            var bp = new Reso(420f, 300f); var bp2 = new Reso(900f, 500f);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float w = (float)(rnd.NextDouble() * 2 - 1);
                // Kıyıya vuran dalga: yavaş kabarıp çekilen genlik
                float wave = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 0.32f * t + Mathf.Sin(t * 0.7f)), 2.2f);
                float lap = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(2f * Mathf.PI * 0.55f * t + 1.3f), 6f);
                d[i] = bp.Run(w) * (0.25f + wave * 0.9f) + bp2.Run(w) * lap * 0.5f;
            }
            Normalize(d, 0.55f);
            return LoopClipFromData("su", d);
        }

        static AudioClip OneShot(string name, float[] d) { var c = AudioClip.Create(name, d.Length, 1, Rate, false); c.SetData(d, 0); return c; }

        static AudioClip MakeClank()
        {
            int n = Rate; var d = new float[n];
            var partials = new[] { 523f, 1307f, 2093f, 3150f };
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate, x = 0f;
                for (int p = 0; p < partials.Length; p++) x += Mathf.Sin(2f * Mathf.PI * partials[p] * t) * Mathf.Exp(-t * (4f + p * 3f)) / (p + 1);
                d[i] = x;
            }
            Normalize(d, 0.6f);
            return OneShot("örs", d);
        }

        static AudioClip MakeClink()
        {
            int n = Rate / 3; var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] = (Mathf.Sin(2f * Mathf.PI * 3400f * t) + 0.6f * Mathf.Sin(2f * Mathf.PI * 5200f * t)) * Mathf.Exp(-t * 18f);
                if (i > Rate / 14) d[i] += Mathf.Sin(2f * Mathf.PI * 3700f * t) * Mathf.Exp(-(t - 0.07f) * 25f) * 0.5f;
            }
            Normalize(d, 0.45f);
            return OneShot("fincan", d);
        }

        static AudioClip MakeBark()
        {
            int n = (int)(Rate * 1.2f); var d = new float[n];
            var rnd = new System.Random(3);
            var f1 = new Reso(650f, 160f); var f2 = new Reso(1400f, 260f);
            float phase = 0f;
            foreach (var start in new[] { 0f, 0.38f })
            {
                int s0 = (int)(start * Rate), len = (int)(Rate * 0.16f);
                for (int j = 0; j < len && s0 + j < n; j++)
                {
                    float t = j / (float)len;
                    phase += Mathf.Lerp(420f, 260f, t) / Rate; if (phase > 1f) phase -= 1f;
                    float src = (Mathf.Exp(-phase * 5f) - 0.2f) + (float)(rnd.NextDouble() * 2 - 1) * 0.3f;
                    d[s0 + j] = (f1.Run(src) + f2.Run(src) * 0.5f) * Mathf.Sin(Mathf.PI * t);
                }
            }
            float lp = 0f; for (int i = 0; i < n; i++) { lp += (d[i] - lp) * 0.3f; d[i] = lp; }   // uzaktan
            Normalize(d, 0.5f);
            return OneShot("köpek", d);
        }

        static AudioClip MakeOwl()
        {
            int n = (int)(Rate * 1.6f); var d = new float[n];
            foreach (var (start, len, f) in new[] { (0f, 0.22f, 395f), (0.42f, 0.6f, 380f) })
            {
                int s0 = (int)(start * Rate), l = (int)(len * Rate);
                for (int j = 0; j < l && s0 + j < n; j++)
                {
                    float t = j / (float)l;
                    float env = Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.6f));
                    d[s0 + j] += Mathf.Sin(2f * Mathf.PI * f * (1f - 0.06f * t) * j / Rate) * env;
                }
            }
            Normalize(d, 0.45f);
            return OneShot("baykuş", d);
        }

        static AudioClip MakeTwig()
        {
            int n = Rate / 4; var d = new float[n]; var rnd = new System.Random(8);
            for (int i = 0; i < n; i++) d[i] = (float)(rnd.NextDouble() * 2 - 1) * Mathf.Exp(-i / (Rate * 0.012f)) + (i > Rate / 20 ? (float)(rnd.NextDouble() * 2 - 1) * Mathf.Exp(-(i - Rate / 20) / (Rate * 0.008f)) * 0.6f : 0f);
            Normalize(d, 0.5f);
            return OneShot("dal", d);
        }

        static AudioClip MakeSplash()
        {
            int n = (int)(Rate * 0.9f); var d = new float[n]; var rnd = new System.Random(4);
            var bp = new Reso(700f, 600f);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] = bp.Run((float)(rnd.NextDouble() * 2 - 1)) * Mathf.Exp(-t * 5f) * Mathf.Min(1f, t * 40f);
            }
            Normalize(d, 0.5f);
            return OneShot("şıpırtı", d);
        }

        // =================================================================
        //  LABORATUVAR SESLERİ + YANKI
        // =================================================================
        AudioSource _tool;
        AudioClip _uvHum, _brush, _paper, _lensClick;
        AudioReverbFilter _voiceReverb, _bedReverb;

        /// <summary>Laboratuvar aracı: 1 = UV lambası uğultusu, 2 = tozlama fırçası, 3 = büyüteç; 0 = sustur.</summary>
        public void ToolSound(int kind)
        {
            if (_tool == null) _tool = Src(true, 0f);
            _tool.Stop();
            if (Muted || kind == 0) return;
            if (kind == 3) { _sfx.PlayOneShot(_lensClick ?? (_lensClick = MakeLensClick()), 0.5f * GameSettings.Effects); return; }
            _tool.clip = kind == 1 ? (_uvHum ?? (_uvHum = MakeUvHum(4f))) : (_brush ?? (_brush = MakeBrush(4f)));
            _tool.volume = (kind == 1 ? 0.16f : 0.22f) * GameSettings.Effects;
            _tool.Play();
        }

        public void PaperRustle() { if (!Muted) _sfx.PlayOneShot(_paper ?? (_paper = MakePaper()), 0.45f * GameSettings.Effects); }

        /// <summary>İç mekânda konuşma ve oda sesi yankılanır (taş yapılarda daha uzun); dışarıda kuru.</summary>
        void ApplyReverb()
        {
            if (_voice == null) return;
            if (_voiceReverb == null) { _voiceReverb = _voice.gameObject.AddComponent<AudioReverbFilter>(); }
            bool stone = _roomKind == "water" || _roomKind == "forge";
            _voiceReverb.enabled = _roomKind != null;
            _voiceReverb.reverbPreset = stone ? AudioReverbPreset.Stoneroom : AudioReverbPreset.Livingroom;
        }

        static AudioClip MakeUvHum(float seconds)
        {
            int n = (int)(Rate * seconds); var d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                d[i] = Mathf.Sin(2f * Mathf.PI * 100f * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 200f * t) * 0.25f + Mathf.Sin(2f * Mathf.PI * 300f * t) * 0.12f + Mathf.Sin(2f * Mathf.PI * 4100f * t) * 0.02f;
            }
            Normalize(d, 0.4f);
            return LoopClip("uv", d, Rate);
        }

        static AudioClip MakeBrush(float seconds)
        {
            int n = (int)(Rate * seconds); var d = new float[n]; var rnd = new System.Random(13);
            float hp = 0f, prev = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Rate;
                float w = (float)(rnd.NextDouble() * 2 - 1);
                hp = 0.9f * (hp + w - prev); prev = w;
                float stroke = Mathf.Pow(Mathf.Abs(Mathf.Sin(Mathf.PI * 1.6f * t)), 1.5f);
                d[i] = hp * stroke;
            }
            Normalize(d, 0.45f);
            return LoopClip("fırça", d, Rate);
        }

        static AudioClip MakePaper()
        {
            int n = (int)(Rate * 0.7f); var d = new float[n]; var rnd = new System.Random(17);
            var bp = new Reso(2500f, 2200f);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n;
                float crackle = rnd.NextDouble() < 0.02 ? 3f : 1f;
                d[i] = bp.Run((float)(rnd.NextDouble() * 2 - 1)) * crackle * Mathf.Sin(Mathf.PI * t) * (0.6f + 0.4f * Mathf.Sin(t * 40f));
            }
            Normalize(d, 0.5f);
            return OneShot("kâğıt", d);
        }

        static AudioClip MakeLensClick()
        {
            int n = Rate / 8; var d = new float[n];
            for (int i = 0; i < n; i++) { float t = i / (float)Rate; d[i] = Mathf.Sin(2f * Mathf.PI * 1800f * t) * Mathf.Exp(-t * 90f) + Mathf.Sin(2f * Mathf.PI * 900f * t) * Mathf.Exp(-t * 60f) * 0.5f; }
            Normalize(d, 0.4f);
            return OneShot("mercek", d);
        }

        /// <summary>Test için: sentezlenen her sesin uzunluğu ve ortalama gücü (sessiz ses = 0).</summary>
        public static string DebugClipStats()
        {
            var sb = new System.Text.StringBuilder();
            void One(string name, AudioClip c)
            {
                var d = new float[c.samples]; c.GetData(d, 0);
                double sum = 0; foreach (var x in d) sum += x * x;
                sb.Append($"{name}: {c.length:0.0}s rms={System.Math.Sqrt(sum / Mathf.Max(1, d.Length)):0.000}; ");
                Object.Destroy(c);
            }
            One("kadın", MakeBabble("t1", 9f, 205f, 11)); One("erkek", MakeBabble("t2", 9f, 112f, 7)); One("uğultu", MakeWalla(12f));
            One("oda", MakeRoomTone(8f)); One("ocak", MakeFire(7f)); One("su", MakeWater(10f)); One("örs", MakeClank()); One("fincan", MakeClink());
            One("köpek", MakeBark()); One("baykuş", MakeOwl()); One("dal", MakeTwig()); One("şıpırtı", MakeSplash());
            return sb.ToString();
        }

        static void Normalize(float[] d, float peak)
        {
            float m = 0.0001f;
            foreach (var x in d) m = Mathf.Max(m, Mathf.Abs(x));
            float k = peak / m;
            for (int i = 0; i < d.Length; i++) d[i] *= k;
        }

        static AudioClip LoopClipFromData(string name, float[] d) => LoopClip(name, d, Rate);
    }
}
