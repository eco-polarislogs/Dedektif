using System.Collections.Generic;
using Dedektif3D.Gameplay;
using Dedektif3D.World;
using UnityEngine;

namespace Dedektif3D.Core
{
    /// <summary>
    /// "DÃ¶rdÃ¼ncÃ¼ boyut": zamanÄ±n dÃ¼nyada iz bÄ±rakmasÄ±. GÃ¼n/gece dÃ¶ngÃ¼sÃ¼nÃ¼n (DayNightCycle) Ã¼stÃ¼nde Ã§alÄ±ÅŸÄ±r.
    ///   1) IslaklÄ±k birikir ve kurur: yaÄŸmur sÃ¼rdÃ¼kÃ§e zemin koyulaÅŸÄ±p parlar, yaÄŸmur dinince yavaÅŸÃ§a kurur (TownGround global deÄŸerleri).
    ///   2) RÃ¼zgÃ¢r: esintiler dalga dalga gelir, yaÄŸmurla sertleÅŸir; Ã§am tepeleri, yapraklar, kuru aÄŸaÃ§lar, Ã§amaÅŸÄ±r, asÄ±lÄ± levha,
    ///      fener, aÄŸ ve ot demetleri sallanÄ±r (yalnÄ±zca kameraya yakÄ±n olanlar, tek dÃ¶ngÃ¼de).
    ///   3) Evlerin kendi saati: her pencerenin akÅŸam yanma ve gece yatma saati ayrÄ±; gece ilerledikÃ§e kasaba Ä±ÅŸÄ±k Ä±ÅŸÄ±k sÃ¶ner,
    ///      ÅŸafakta erken kalkanlarÄ±n penceresi yanar.
    ///   4) Ayak izi: dedektif ve yardÄ±mcÄ±sÄ± Ã§amurda iz bÄ±rakÄ±r; Ä±slak zeminde iz koyu, zamanla silinir.
    ///   5) Nefes buharÄ±: gece soÄŸuÄŸunda dedektifin aÄŸzÄ±ndan buhar.
    /// </summary>
    public class WorldTime : MonoBehaviour
    {
        public static WorldTime Instance { get; private set; }
        public static WorldTime Create(GameObject host) { var w = host.AddComponent<WorldTime>(); Instance = w; return w; }

        /// <summary>0 kuru â€¦ 1 sÄ±rÄ±lsÄ±klam (yaÄŸmurun zaman iÃ§indeki birikimi).</summary>
        public float Soak { get; private set; }
        /// <summary>AnlÄ±k rÃ¼zgÃ¢r gÃ¼cÃ¼ (0 â€¦ ~1.6).</summary>
        public float Wind { get; private set; }

        static readonly int DryId = Shader.PropertyToID("_DedektifDry"), SoakId = Shader.PropertyToID("_DedektifSoak");

        // ---------------- RÃ¼zgÃ¢r ----------------
        struct Sway { public Transform T; public Quaternion Base; public float Amp, Freq, Phase, Lean; }
        readonly List<Sway> _sway = new List<Sway>();
        float _windBase = 0.6f;
        Vector3 _windDir = new Vector3(1f, 0f, 0.35f).normalized;

        // ---------------- Pencereler ----------------
        struct Win { public Renderer R; public Material Lit; public float On, Bed, Wake; public bool State; }
        readonly List<Win> _windows = new List<Win>();
        float _winTimer;

        // ---------------- Ayak izi ----------------
        class Print { public Transform T; public Material M; public float Born; }
        readonly List<Print> _prints = new List<Print>();
        readonly Queue<Print> _pool = new Queue<Print>();
        readonly Dictionary<Transform, (Vector3 last, bool left)> _walkers = new Dictionary<Transform, (Vector3, bool)>();
        const float PrintLife = 75f, Stride = 0.78f;
        Mesh _printMesh; Texture2D _printTex;

        // ---------------- Fener hÃ¼zmeleri (sahte hacimsel Ä±ÅŸÄ±k) ----------------
        readonly List<GameObject> _cones = new List<GameObject>();
        Material _coneMat; Mesh _coneMesh;
        Color _coneBase = new Color(1f, 0.7f, 0.42f, 0f);

        // ---------------- SÃ¼rÃ¼klenen sis ----------------
        ParticleSystem _mist; float _mistAmount;

        // ---------------- Nefes ----------------
        ParticleSystem _breath; float _breathTimer = 2f;

        public void Rescan(Transform townRoot)
        {
            var town = GameData.Current;
            Soak = town != null ? Mathf.Clamp01(town.RainMax * 0.85f) : 0.3f;
            string id = town != null ? town.Id : "";
            _windBase = id == "karaorman" ? 0.85f : id == "sisoren" ? 0.8f : id == "yikikkoy" ? 0.75f : id == "golge_sehir" ? 0.7f : 0.5f;
            _windDir = Quaternion.Euler(0, (id.GetHashCode() & 255) * 1.4f, 0) * Vector3.forward;
            CollectSway(townRoot);
            _mistAmount = id == "sisoren" ? 1f : id == "karaorman" ? 0.8f : id == "yikikkoy" ? 0.55f : id == "golge_sehir" ? 0.3f : 0.25f;
            CollectWindows(townRoot);
            BuildCones(townRoot);
            Debug.Log($"[Zaman] {id}: hÃ¼zme={_cones.Count} sallanan={_sway.Count} pencere={_windows.Count} Ä±slaklÄ±k={Soak:0.00}");
            foreach (var p in _prints) { p.T.gameObject.SetActive(false); _pool.Enqueue(p); }
            _prints.Clear(); _walkers.Clear();
        }

        static bool InInterior(Transform t)
        {
            for (var p = t; p != null; p = p.parent)
                if (p.gameObject.layer == InteriorGenerator.InteriorLayer) return true;
            return false;
        }

        void CollectSway(Transform root)
        {
            _sway.Clear();
            if (root == null) return;
            var rnd = new System.Random(root.name.GetHashCode());
            float R() => (float)rnd.NextDouble();
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name;
                float amp, freq, lean;
                if (n == "Tac") { amp = 1.3f; freq = 0.7f; lean = 0.9f; }                                   // Ã§am tepesi
                else if (n.StartsWith("Canopy")) { amp = 2.2f; freq = 1.0f; lean = 0.8f; }                  // yaprak kÃ¼mesi
                else if (n == "GÃ¶vde" && t.parent != null && t.parent.name == "KuruAÄŸaÃ§") { amp = 0.8f; freq = 0.55f; lean = 0.5f; }
                else if (n == "Ã‡amaÅŸÄ±r" || n == "KurumaAÄŸÄ±" || n == "Post") { amp = 5f; freq = 1.5f; lean = 2.5f; }
                else if (n == "AsÄ±lÄ±Levha" || n == "Ä°skeleFeneri" || n == "KapÄ±Feneri" || n == "OtDemeti") { amp = 6f; freq = 1.9f; lean = 1.5f; }
                else continue;
                if (InInterior(t)) continue;
                _sway.Add(new Sway { T = t, Base = t.localRotation, Amp = amp * (0.8f + R() * 0.4f), Freq = freq * (0.85f + R() * 0.3f), Phase = R() * 20f, Lean = lean });
            }
        }

        /// <summary>DÄ±ÅŸ fenerlerin altÄ±na aÅŸaÄŸÄ± doÄŸru geniÅŸleyip sÃ¶nen saydam Ä±ÅŸÄ±k konisi: sisli gecede lamba hÃ¼zmesi.</summary>
        void BuildCones(Transform root)
        {
            foreach (var c in _cones) if (c != null) Destroy(c);
            _cones.Clear();
            if (root == null) return;
            if (_coneMesh == null) _coneMesh = ConeMesh();
            if (_coneMat == null)
            {
                _coneMat = Effects.TransparentMaterial(new Color(1f, 0.7f, 0.42f, 0f));
                if (_coneMat != null) { _coneMat.SetTexture("_BaseMap", ConeTexture()); _coneMat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One); }
            }
            if (_coneMat == null) return;
            var used = new List<Vector3>();
            foreach (var l in root.GetComponentsInChildren<Light>(true))
            {
                if (l.type != LightType.Point || InInterior(l.transform) || l.range < 6f) continue;
                string n = l.name;
                if (n.Contains("Delil") || n.Contains("AteÅŸ") || n.Contains("Ocak") || n.Contains("Fener") && n.Contains("Kule")) continue;
                var p = l.transform.position;
                float groundY;
                if (TownTerrain.Current != null) groundY = TownTerrain.Current.Height(p.x, p.z);   // direÄŸin kendisine Ã§arpmasÄ±n
                else if (Physics.Raycast(p + Vector3.down * 0.3f, Vector3.down, out var hit, 9f, ~(1 << 2), QueryTriggerInteraction.Ignore)) groundY = hit.point.y;
                else continue;
                float len = p.y - groundY;
                if (len < 1.6f || len > 8f) continue;
                bool near = false; foreach (var u in used) if ((u - p).sqrMagnitude < 2.2f) { near = true; break; }
                if (near) continue;
                used.Add(p);
                var go = new GameObject("FenerHÃ¼zmesi");
                go.transform.SetParent(l.transform.parent, true);
                go.transform.position = p + Vector3.down * 0.15f;
                go.transform.localScale = new Vector3(len * 0.62f, len, len * 0.62f);
                // iÃ§ iÃ§e Ã¼Ã§ koni: merkez yoÄŸun, kenar sÃ¶nÃ¼k â€” keskin Ã¼Ã§gen silÃ¼eti yerine yumuÅŸak hÃ¼zme
                foreach (var k in new[] { 0.42f, 0.7f, 1f })
                {
                    var layer = new GameObject("Katman");
                    layer.transform.SetParent(go.transform, false);
                    layer.transform.localScale = new Vector3(k, 1f, k);
                    layer.AddComponent<MeshFilter>().sharedMesh = _coneMesh;
                    var r = layer.AddComponent<MeshRenderer>();
                    r.sharedMaterial = _coneMat;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
                }
                _cones.Add(go);
                var c = l.color; _coneBase = new Color(Mathf.Lerp(c.r, 1f, 0.3f), Mathf.Lerp(c.g, 0.75f, 0.3f), Mathf.Lerp(c.b, 0.5f, 0.3f), 0f);
                if (_cones.Count >= 90) break;
            }
        }

        /// <summary>Birim koni: tepe (0,0,0) yarÄ±Ã§ap 0.08, taban y=-1 yarÄ±Ã§ap 1; uÃ§larÄ± aÃ§Ä±k, iki yÃ¼zlÃ¼.</summary>
        static Mesh ConeMesh()
        {
            const int n = 20, rings = 6;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int side = 0; side < 2; side++)
            {
                int b = v.Count;
                for (int r = 0; r < rings; r++)
                {
                    float k = r / (float)(rings - 1), rad = Mathf.Lerp(0.08f, 1f, k);
                    for (int i = 0; i <= n; i++)
                    {
                        float a = i / (float)n * Mathf.PI * 2f;
                        v.Add(new Vector3(Mathf.Cos(a) * rad, -k, Mathf.Sin(a) * rad)); uv.Add(new Vector2(i / (float)n, k));
                    }
                }
                for (int r = 0; r < rings - 1; r++)
                    for (int i = 0; i < n; i++)
                    {
                        int a = b + r * (n + 1) + i, c = a + n + 1;
                        if (side == 0) { tri.Add(a); tri.Add(a + 1); tri.Add(c); tri.Add(a + 1); tri.Add(c + 1); tri.Add(c); }
                        else { tri.Add(a); tri.Add(c); tri.Add(a + 1); tri.Add(a + 1); tri.Add(c); tri.Add(c + 1); }
                    }
            }
            var m = new Mesh { name = "FenerHÃ¼zmesi" };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        /// <summary>HÃ¼zme dokusu: tepeden aÅŸaÄŸÄ± sÃ¶nen, yanlarda hafif dalgalÄ± (toz/sis) alfa.</summary>
        static Texture2D ConeTexture()
        {
            const int W = 64, H = 64;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "HÃ¼zmeDokusu" };
            var px = new Color[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float k = y / (H - 1f);                       // 0 tepe, 1 taban
                    float fall = Mathf.Pow(1f - k, 1.6f) * Mathf.SmoothStep(0f, 0.12f, k) + 0.06f * (1f - k);
                    float streak = 0.75f + 0.25f * Mathf.PerlinNoise(x * 0.35f, k * 2f);
                    px[y * W + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(fall * streak));
                }
            t.SetPixels(px); t.Apply(true);
            return t;
        }

        void CollectWindows(Transform root)
        {
            _windows.Clear();
            if (root == null) return;
            var lits = new HashSet<Material>();
            foreach (var k in new[] { "warm_window", "warm_window_1", "warm_window_2" }) { var m = MaterialLibrary.Cached(k); if (m != null) lits.Add(m); }
            if (lits.Count == 0) return;
            var rnd = new System.Random(root.name.GetHashCode() ^ 77);
            float R() => (float)rnd.NextDouble();
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var m = r.sharedMaterial;
                if (m == null || !lits.Contains(m) || InInterior(r.transform)) continue;
                // AkÅŸam 17:00-19:00 arasÄ± yanar; yatma 21:30-02:30 (kimi hiÃ§ yatmaz: meyhane, bekÃ§i); ÅŸafakta kimi 05:00-06:30 kalkar
                float bed = R() < 0.12f ? 99f : 21.5f + R() * 5f;
                _windows.Add(new Win { R = r, Lit = m, On = 17f + R() * 2f, Bed = bed, Wake = R() < 0.45f ? 5f + R() * 1.5f : -1f, State = true });
            }
            _winTimer = 0f;
        }

        static bool WindowLit(in Win w, float h)
        {
            if (h >= 7.5f && h < w.On) return true;                         // gÃ¼ndÃ¼z: cam zaten sÃ¶nÃ¼k (DayNightCycle), malzemeye dokunma
            if (w.Wake > 0f && h >= w.Wake && h < w.Wake + 1.3f) return true; // ÅŸafakta erken kalkan
            if (w.Bed >= 99f) return h >= w.On || h < 7.5f;                  // hiÃ§ yatmayan (han, bekÃ§i)
            if (w.Bed < 24f) return h >= w.On && h < w.Bed;
            return h >= w.On || h < w.Bed - 24f;                             // gece yarÄ±sÄ±ndan sonra yatan
        }

        void Update()
        {
            var dn = DayNightCycle.Instance;
            var gm = GameManager.Instance;
            if (dn == null || gm == null || GameData.Current == null) return;
            float dt = Time.deltaTime;

            // 1) IslaklÄ±k: yaÄŸmur altÄ±nda ~50 sn'de Ä±slanÄ±r, dinince ~4 dk'da kurur
            float rain = dn.RainLevel;
            float target = Mathf.Clamp01(rain * 1.05f);
            Soak = Soak < target ? Mathf.MoveTowards(Soak, target, dt / 50f) : Mathf.MoveTowards(Soak, target, dt / 240f);
            Shader.SetGlobalFloat(DryId, Mathf.Clamp01(1f - Soak * 1.6f) * 0.75f);
            Shader.SetGlobalFloat(SoakId, Mathf.Clamp01(Soak - 0.55f) * 0.9f);

            // 2) RÃ¼zgÃ¢r: yavaÅŸ dalga + kÄ±sa esinti + yaÄŸmur katkÄ±sÄ±
            float t = Time.time;
            float gust = Mathf.PerlinNoise(t * 0.11f, 1.3f) * 0.7f + Mathf.Pow(Mathf.PerlinNoise(t * 0.45f, 7.7f), 3f) * 0.9f;
            Wind = _windBase * (0.45f + gust) * (1f + rain * 0.5f);
            var cam = Camera.main;
            if (cam != null && !gm.InsideBuilding)
            {
                var cp = cam.transform.position;
                for (int i = 0; i < _sway.Count; i++)
                {
                    var s = _sway[i];
                    if (s.T == null) continue;
                    if ((s.T.position - cp).sqrMagnitude > 4900f) continue;   // 70 m Ã¶tesi hareketsiz
                    float a = Mathf.Sin(t * s.Freq + s.Phase) * s.Amp * Wind + Mathf.Sin(t * s.Freq * 2.3f + s.Phase * 1.7f) * s.Amp * 0.25f * Wind;
                    var axis = Vector3.Cross(Vector3.up, _windDir);
                    var local = s.T.parent != null ? s.T.parent.InverseTransformDirection(axis) : axis;
                    s.T.localRotation = Quaternion.AngleAxis(a + s.Lean * Wind, local) * s.Base;
                }
            }

            // 2b) Fener hÃ¼zmeleri: lamba yanÄ±nca ve sis koyulaÅŸtÄ±kÃ§a gÃ¶rÃ¼nÃ¼r; iÃ§ mekÃ¢nda gizli
            if (_coneMat != null)
            {
                float fogK = Mathf.Clamp01(RenderSettings.fogDensity / 0.03f);
                float a = gm.InsideBuilding ? 0f : dn.LampFactor * Mathf.Lerp(0.055f, 0.1f, fogK) * (1f + rain * 0.25f);
                _coneMat.SetColor("_BaseColor", new Color(_coneBase.r, _coneBase.g, _coneBase.b, a));
            }

            // 2c) Sis bulutlarÄ±: kamerayÄ± Ã§evreleyen alanda, rÃ¼zgÃ¢r yÃ¶nÃ¼nde sÃ¼rÃ¼klenir; renk anlÄ±k sis rengi
            if (cam != null)
            {
                var mist = Mist();
                if (mist != null)
                {
                    bool show = !gm.InsideBuilding && gm.Phase == GamePhase.Playing && _mistAmount > 0f;
                    var em = mist.emission; em.rateOverTimeMultiplier = show ? 7f * _mistAmount : 0f;
                    var cp2 = cam.transform.position;
                    float gy = TownTerrain.Current != null ? TownTerrain.Current.Height(cp2.x, cp2.z) : cp2.y - 1.6f;
                    mist.transform.position = new Vector3(cp2.x, gy + 1.2f, cp2.z) - _windDir * 22f;
                    var vel = mist.velocityOverLifetime;
                    var v = _windDir * (0.6f + Wind * 1.4f);
                    vel.x = new ParticleSystem.MinMaxCurve(v.x * 0.8f, v.x * 1.2f); vel.z = new ParticleSystem.MinMaxCurve(v.z * 0.8f, v.z * 1.2f); vel.y = new ParticleSystem.MinMaxCurve(-0.02f, 0.05f);
                    var main = mist.main;
                    var fc = RenderSettings.fogColor;
                    main.startColor = new Color(Mathf.Lerp(fc.r, 0.8f, 0.35f), Mathf.Lerp(fc.g, 0.82f, 0.35f), Mathf.Lerp(fc.b, 0.85f, 0.35f), 0.07f * _mistAmount + 0.02f);
                }
            }

            // 3) Pencereler (2 sn'de bir)
            _winTimer -= dt;
            if (_winTimer <= 0f)
            {
                _winTimer = 2f;
                float h = dn.Hour;
                var glass = MaterialLibrary.Glass;
                for (int i = 0; i < _windows.Count; i++)
                {
                    var w = _windows[i];
                    if (w.R == null) continue;
                    bool on = WindowLit(w, h);
                    if (on == w.State) continue;
                    w.State = on; w.R.sharedMaterial = on ? w.Lit : glass;
                    _windows[i] = w;
                }
            }

            // 4) Ayak izleri
            if (!gm.InsideBuilding && gm.Phase == GamePhase.Playing)
            {
                if (gm.Player != null) Step(gm.Player.transform, 1f);
                foreach (var c in HelperCompanion.All) if (c != null && c.gameObject.activeInHierarchy) Step(c.transform, 0.92f);
            }
            for (int i = _prints.Count - 1; i >= 0; i--)
            {
                var p = _prints[i];
                float age = Time.time - p.Born;
                if (age > PrintLife) { p.T.gameObject.SetActive(false); _pool.Enqueue(p); _prints.RemoveAt(i); continue; }
                // yaÄŸmur altÄ±nda izler daha Ã§abuk silinir
                float fade = 1f - Mathf.Clamp01(age / (PrintLife * Mathf.Lerp(1f, 0.55f, rain)));
                var col = p.M.GetColor("_BaseColor"); col.a = fade * Mathf.Lerp(0.22f, 0.5f, Soak); p.M.SetColor("_BaseColor", col);
            }

            // 5) Nefes buharÄ±: gece, dÄ±ÅŸarÄ±da, 3-4 sn'de bir
            if (gm.Player != null && !gm.InsideBuilding && dn.IsNight && gm.Phase == GamePhase.Playing)
            {
                _breathTimer -= dt;
                if (_breathTimer <= 0f)
                {
                    _breathTimer = 3.2f + Random.value * 1.2f;
                    var pt = gm.Player.transform;
                    var b = Breath();
                    if (b != null)
                    {
                        b.transform.position = pt.position + Vector3.up * 1.66f + pt.forward * 0.18f;
                        b.transform.rotation = Quaternion.LookRotation(pt.forward + Vector3.up * 0.2f);
                        b.Emit(10);
                    }
                }
            }
        }

        void Step(Transform who, float scale)
        {
            var pos = who.position;
            if (!_walkers.TryGetValue(who, out var st)) { _walkers[who] = (pos, false); return; }
            var d = pos - st.last; d.y = 0;
            if (d.sqrMagnitude < Stride * Stride) return;
            if (d.sqrMagnitude > 9f) { _walkers[who] = (pos, st.left); return; }   // Ä±ÅŸÄ±nlanma: iz bÄ±rakma
            var dir = d.normalized;
            bool left = !st.left;
            _walkers[who] = (pos, left);
            var side = Vector3.Cross(Vector3.up, dir) * (left ? -0.11f : 0.11f);
            if (!Physics.Raycast(pos + side + Vector3.up * 0.6f, Vector3.down, out var hit, 1.6f, ~(1 << 2), QueryTriggerInteraction.Ignore)) return;
            if (hit.normal.y < 0.8f || hit.collider.GetComponent<TerrainTag>() == null) return;   // yalnÄ±zca toprak zeminde
            var p = _pool.Count > 0 ? _pool.Dequeue() : NewPrint();
            p.T.gameObject.SetActive(true);
            p.T.position = hit.point + hit.normal * 0.012f;
            p.T.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(dir, hit.normal), hit.normal) * Quaternion.Euler(90f, 0, 0);
            p.T.localScale = new Vector3(left ? -0.13f : 0.13f, 0.3f, 1f) * scale;
            p.Born = Time.time;
            _prints.Add(p);
            if (_prints.Count > 140) { var o = _prints[0]; o.T.gameObject.SetActive(false); _pool.Enqueue(o); _prints.RemoveAt(0); }
        }

        Print NewPrint()
        {
            if (_printMesh == null)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                _printMesh = q.GetComponent<MeshFilter>().sharedMesh; Destroy(q);
                _printTex = BootSole();
            }
            var go = new GameObject("AyakIzi");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = _printMesh;
            var r = go.AddComponent<MeshRenderer>();
            var m = Effects.TransparentMaterial(new Color(0.06f, 0.045f, 0.035f, 0.4f));
            if (m != null) m.SetTexture("_BaseMap", _printTex);
            r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return new Print { T = go.transform, M = m };
        }

        /// <summary>Ã‡izme tabanÄ±: topuk + taban, kenarlarÄ± yumuÅŸak, iÃ§i hafif Ã§ivi desenli (64Ã—128).</summary>
        static Texture2D BootSole()
        {
            const int W = 64, H = 128;
            var t = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "AyakIziDokusu" };
            var px = new Color[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float u = (x + 0.5f) / W * 2f - 1f, v = (y + 0.5f) / H;
                    float a;
                    if (v < 0.3f) { float cy = (v - 0.16f) / 0.15f; a = 1f - Mathf.Clamp01((u * u / 0.55f + cy * cy - 0.75f) * 4f); }   // topuk
                    else if (v < 0.42f) a = 0f;                                                                                        // bel boÅŸluÄŸu
                    else { float w = Mathf.Lerp(0.62f, 0.9f, Mathf.Sin(Mathf.Clamp01((v - 0.42f) / 0.5f) * Mathf.PI * 0.8f)); float cy = (v - 0.72f) / 0.28f; a = 1f - Mathf.Clamp01((u * u / (w * w) + cy * cy - 0.8f) * 4f); }
                    float stud = (Mathf.Repeat(x, 9f) < 2f && Mathf.Repeat(y, 11f) < 2f) ? 0.55f : 1f;
                    px[y * W + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(a) * stud);
                }
            t.SetPixels(px); t.Apply(true);
            return t;
        }

        ParticleSystem Mist()
        {
            if (_mist != null) return _mist;
            var go = new GameObject("SÃ¼rÃ¼klenenSis");
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(18f, 30f);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(7f, 14f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            main.maxParticles = 160;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 0f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(60f, 2.5f, 60f);
            var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            var rot = ps.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-0.05f, 0.05f);
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.3f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Effects.TransparentMaterial(new Color(1f, 1f, 1f, 1f), true);
            r.maxParticleSize = 0.8f;   // kameranın içinden geçen bulut ekranı bembeyaz kaplamasın
            r.sortingFudge = 20f;
            _mist = ps;
            return ps;
        }

        ParticleSystem Breath()
        {
            if (_breath != null) return _breath;
            var go = new GameObject("NefesBuharÄ±");
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = false; main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.16f);
            main.startColor = new Color(0.85f, 0.87f, 0.9f, 0.16f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 60;
            var em = ps.emission; em.rateOverTime = 0;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 14f; sh.radius = 0.02f;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 0.6f, 1, 2.6f));
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = Effects.TransparentMaterial(new Color(0.9f, 0.92f, 0.95f, 0.5f), true);
            _breath = ps;
            return ps;
        }

        void OnDestroy() { if (Instance == this) Instance = null; }
    }

    /// <summary>Ayak izi bÄ±rakÄ±labilen toprak zemin (TownTerrain mesh'ine eklenir).</summary>
    public class TerrainTag : MonoBehaviour { }
}
