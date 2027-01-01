using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Dedektif3D.World
{
    public enum GroundKind { Mud, Cobble, Rock }

    /// <summary>Kasabanın zemin renkleri: dokuların ortalama rengine bölünerek uygulanır.</summary>
    public struct GroundPalette
    {
        public Color Grass, Mud, Cobble, Rock;
        /// <summary>Su birikintisi ve ıslak zemin miktarı (0-1).</summary>
        public float Wetness;
        /// <summary>Çim arasındaki çamur lekelerinin miktarı (0-1).</summary>
        public float MudSpread;
    }

    /// <summary>
    /// Kasaba arazisi: web haritalarındaki gibi kıvrımlı yollar, bina zeminleri ve eğimli yamaçlar.
    /// Önce yollar, zeminler ve lekeler tanımlanır, sonra <see cref="Build"/> ile tek bir mesh ve boyama haritası üretilir.
    /// Yerleşim tohumdan bağımsızdır: aynı tanım her oyunda aynı araziyi verir.
    /// </summary>
    public sealed class TownTerrain
    {
        public static TownTerrain Current { get; private set; }

        sealed class Stroke
        {
            public List<Vector3> Points;
            public float HalfWidth, Falloff;
            public GroundKind Kind;
            public bool Flatten;
        }

        struct Pad { public Vector3 Center; public float HalfX, HalfZ, Sin, Cos, Falloff; }
        struct Patch { public float X, Z, Radius, Strength; public GroundKind Kind; }

        readonly Rect _area, _paint;
        /// <summary>Mesh'in kapladığı alan (x, z).</summary>
        public Rect Area => _area;
        readonly float _cell;
        readonly int _nx, _nz;
        readonly Func<float, float, float> _base;
        readonly float[] _h;
        readonly List<Stroke> _strokes = new List<Stroke>();
        readonly List<Pad> _pads = new List<Pad>();
        readonly List<Patch> _patches = new List<Patch>();
        bool _built;
        Mesh _mesh;
        Texture2D _splat;
        Material _material;

        /// <param name="area">Mesh'in kapladığı alan (x, z).</param>
        /// <param name="paint">Boyama haritasının kapladığı alan; dışı düz çim ve eğimden gelen kayadır.</param>
        /// <param name="cell">Köşe aralığı (metre).</param>
        /// <param name="baseHeight">Yol ve zeminlerden önceki doğal yükseklik.</param>
        public TownTerrain(Rect area, Rect paint, float cell, Func<float, float, float> baseHeight)
        {
            _area = area; _paint = paint; _cell = cell; _base = baseHeight;
            _nx = Mathf.CeilToInt(area.width / cell) + 1;
            _nz = Mathf.CeilToInt(area.height / cell) + 1;
            _h = new float[_nx * _nz];
        }

        // =================================================================
        //  TANIM
        // =================================================================
        /// <summary>Kontrol noktalarından geçen yumuşak yol. Dönen noktalar yol boyunca sıklaştırılmış merkez çizgisidir.</summary>
        public List<Vector3> AddRoad(Vector3[] control, float width, GroundKind kind, bool flatten = true, float falloff = 3.5f)
        {
            var pts = Resample(control, 0.75f);
            _strokes.Add(new Stroke { Points = pts, HalfWidth = width / 2f, Kind = kind, Flatten = flatten, Falloff = falloff });
            return pts;
        }

        /// <summary>Bina zemini: dikdörtgeni verilen yüksekliğe düzler, kenarları araziye yumuşakça bağlar.</summary>
        public void AddPad(Vector3 center, float halfX, float halfZ, float yaw, float falloff = 4f)
        {
            float a = yaw * Mathf.Deg2Rad;
            _pads.Add(new Pad { Center = center, HalfX = halfX, HalfZ = halfZ, Sin = Mathf.Sin(a), Cos = Mathf.Cos(a), Falloff = falloff });
        }

        /// <summary>Yuvarlak boya lekesi: meydan parkesi, kapı önü çamuru...</summary>
        public void AddPatch(float x, float z, float radius, GroundKind kind, float strength = 1f)
        {
            _patches.Add(new Patch { X = x, Z = z, Radius = radius, Kind = kind, Strength = strength });
        }

        /// <summary>Verilen noktayı en yakın yola bağlayan patika (kapı önleri için).</summary>
        public void AddLink(Vector3 from, float width, GroundKind kind)
        {
            float best = float.MaxValue; Vector3 target = from;
            foreach (var s in _strokes)
                foreach (var p in s.Points)
                {
                    float dx = p.x - from.x, dz = p.z - from.z, d = dx * dx + dz * dz;
                    if (d < best) { best = d; target = p; }
                }
            if (best == float.MaxValue || best < 1f) return;
            var mid = Vector3.Lerp(from, target, 0.55f);
            _strokes.Add(new Stroke { Points = Resample(new[] { from, mid, target }, 0.75f), HalfWidth = width / 2f, Kind = kind, Flatten = true, Falloff = 2f });
        }

        static List<Vector3> Resample(Vector3[] c, float spacing)
        {
            var result = new List<Vector3>();
            if (c.Length == 1) { result.Add(c[0]); return result; }
            for (int i = 0; i < c.Length - 1; i++)
            {
                Vector3 p0 = c[Mathf.Max(0, i - 1)], p1 = c[i], p2 = c[i + 1], p3 = c[Mathf.Min(c.Length - 1, i + 2)];
                int steps = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(p1, p2) / spacing));
                for (int k = 0; k < steps; k++)
                {
                    float t = k / (float)steps, t2 = t * t, t3 = t2 * t;
                    result.Add(0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3));
                }
            }
            result.Add(c[c.Length - 1]);
            return result;
        }

        // =================================================================
        //  SORGU
        // =================================================================
        /// <summary>Dünya koordinatında zemin yüksekliği.</summary>
        public float Height(float x, float z)
        {
            if (!_built) return _base(x, z);
            float fx = (x - _area.xMin) / _cell, fz = (z - _area.yMin) / _cell;
            if (fx < 0f || fz < 0f || fx >= _nx - 1 || fz >= _nz - 1) return _base(x, z);
            int ix = (int)fx, iz = (int)fz;
            float tx = fx - ix, tz = fz - iz;
            int a = ix + iz * _nx;
            return Mathf.Lerp(Mathf.Lerp(_h[a], _h[a + 1], tx), Mathf.Lerp(_h[a + _nx], _h[a + _nx + 1], tx), tz);
        }

        /// <summary>Noktayı zemine oturtur.</summary>
        public Vector3 Snap(Vector3 p, float up = 0f) { p.y = Height(p.x, p.z) + up; return p; }

        /// <summary>En yakın yol / patika merkez çizgisinden uzaklık eksi yarı genişlik (yolun içinde negatif).</summary>
        public float RoadDistance(float x, float z)
        {
            float best = 1e9f;
            foreach (var s in _strokes)
            {
                var pts = s.Points;
                for (int i = 0; i + 1 < pts.Count; i++)
                {
                    float ax = pts[i].x, az = pts[i].z, bx = pts[i + 1].x - ax, bz = pts[i + 1].z - az;
                    float l2 = bx * bx + bz * bz;
                    float u = l2 > 1e-6f ? Mathf.Clamp01(((x - ax) * bx + (z - az) * bz) / l2) : 0f;
                    float dx = x - (ax + bx * u), dz = z - (az + bz * u);
                    float d = Mathf.Sqrt(dx * dx + dz * dz) - s.HalfWidth;
                    if (d < best) best = d;
                }
            }
            return best;
        }

        /// <summary>Zemin eğimi (derece).</summary>
        public float SlopeDegrees(float x, float z)
        {
            const float e = 1.2f;
            float dx = Height(x + e, z) - Height(x - e, z), dz = Height(x, z + e) - Height(x, z - e);
            return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz) / (2f * e)) * Mathf.Rad2Deg;
        }

        // =================================================================
        //  ÜRETİM
        // =================================================================
        public GameObject Build(Transform parent, GroundPalette palette)
        {
            ComputeHeights();
            _built = true;
            Current = this;
            BuildMesh();
            PaintSplat(palette);
            _material = MakeMaterial(palette);

            var go = new GameObject("Arazi");
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = _mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = _material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = true;
            go.AddComponent<MeshCollider>().sharedMesh = _mesh;
            go.AddComponent<Dedektif3D.Core.TerrainTag>();   // ayak izi bırakılabilir toprak
            return go;
        }

        /// <summary>Kasaba değişince mesh, doku ve malzemeyi bırakır.</summary>
        public void Release()
        {
            if (_mesh != null) UnityEngine.Object.Destroy(_mesh);
            if (_splat != null) UnityEngine.Object.Destroy(_splat);
            if (_material != null) UnityEngine.Object.Destroy(_material);
            if (Current == this) Current = null;
        }

        void ComputeHeights()
        {
            var weight = new float[_h.Length];
            var target = new float[_h.Length];
            for (int z = 0; z < _nz; z++)
                for (int x = 0; x < _nx; x++)
                    _h[x + z * _nx] = _base(_area.xMin + x * _cell, _area.yMin + z * _cell);

            // Yollar: merkez çizgisinin yüksekliğine çekilir
            foreach (var s in _strokes)
            {
                if (!s.Flatten) continue;
                float radius = s.HalfWidth + s.Falloff;
                int cells = Mathf.CeilToInt(radius / _cell);
                foreach (var p in s.Points)
                {
                    int cx = Mathf.RoundToInt((p.x - _area.xMin) / _cell), cz = Mathf.RoundToInt((p.z - _area.yMin) / _cell);
                    for (int z = Mathf.Max(0, cz - cells); z <= Mathf.Min(_nz - 1, cz + cells); z++)
                        for (int x = Mathf.Max(0, cx - cells); x <= Mathf.Min(_nx - 1, cx + cells); x++)
                        {
                            float wx = _area.xMin + x * _cell - p.x, wz = _area.yMin + z * _cell - p.z;
                            float d = Mathf.Sqrt(wx * wx + wz * wz);
                            float w = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(s.HalfWidth, radius, d));
                            int i = x + z * _nx;
                            if (w > weight[i]) { weight[i] = w; target[i] = p.y; }
                        }
                }
            }

            // Bina zeminleri yollardan üstündür: kapı önü her zaman düzdür
            foreach (var pad in _pads)
            {
                float reach = Mathf.Sqrt(pad.HalfX * pad.HalfX + pad.HalfZ * pad.HalfZ) + pad.Falloff;
                int cells = Mathf.CeilToInt(reach / _cell);
                int cx = Mathf.RoundToInt((pad.Center.x - _area.xMin) / _cell), cz = Mathf.RoundToInt((pad.Center.z - _area.yMin) / _cell);
                for (int z = Mathf.Max(0, cz - cells); z <= Mathf.Min(_nz - 1, cz + cells); z++)
                    for (int x = Mathf.Max(0, cx - cells); x <= Mathf.Min(_nx - 1, cx + cells); x++)
                    {
                        float wx = _area.xMin + x * _cell - pad.Center.x, wz = _area.yMin + z * _cell - pad.Center.z;
                        float lx = Mathf.Abs(wx * pad.Cos - wz * pad.Sin) - pad.HalfX;
                        float lz = Mathf.Abs(wx * pad.Sin + wz * pad.Cos) - pad.HalfZ;
                        float d = Mathf.Sqrt(Mathf.Max(lx, 0f) * Mathf.Max(lx, 0f) + Mathf.Max(lz, 0f) * Mathf.Max(lz, 0f));
                        float w = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(d / pad.Falloff));
                        int i = x + z * _nx;
                        if (w >= weight[i]) { weight[i] = w; target[i] = pad.Center.y; }
                    }
            }

            for (int i = 0; i < _h.Length; i++)
                if (weight[i] > 0f) _h[i] = Mathf.Lerp(_h[i], target[i], weight[i]);

            // Düzlenmemiş köşeleri hafifçe yumuşat: boya kenarlarında kırık gölge olmasın
            var copy = (float[])_h.Clone();
            for (int z = 1; z < _nz - 1; z++)
                for (int x = 1; x < _nx - 1; x++)
                {
                    int i = x + z * _nx;
                    if (weight[i] > 0.98f) continue;
                    _h[i] = (copy[i] * 2f + copy[i - 1] + copy[i + 1] + copy[i - _nx] + copy[i + _nx]) / 6f;
                }
        }

        void BuildMesh()
        {
            var verts = new Vector3[_h.Length];
            var normals = new Vector3[_h.Length];
            for (int z = 0; z < _nz; z++)
                for (int x = 0; x < _nx; x++)
                {
                    int i = x + z * _nx;
                    verts[i] = new Vector3(_area.xMin + x * _cell, _h[i], _area.yMin + z * _cell);
                    float l = _h[x > 0 ? i - 1 : i], r = _h[x < _nx - 1 ? i + 1 : i];
                    float d = _h[z > 0 ? i - _nx : i], u = _h[z < _nz - 1 ? i + _nx : i];
                    normals[i] = new Vector3(l - r, 2f * _cell, d - u).normalized;
                }
            var tris = new int[(_nx - 1) * (_nz - 1) * 6];
            int t = 0;
            for (int z = 0; z < _nz - 1; z++)
                for (int x = 0; x < _nx - 1; x++)
                {
                    int a = x + z * _nx, b = a + 1, c = a + _nx, d = c + 1;
                    tris[t++] = a; tris[t++] = c; tris[t++] = b;
                    tris[t++] = b; tris[t++] = c; tris[t++] = d;
                }
            _mesh = new Mesh { name = "KasabaArazisi", indexFormat = IndexFormat.UInt32 };
            _mesh.SetVertices(verts);
            _mesh.SetNormals(normals);
            _mesh.SetTriangles(tris, 0);
            _mesh.RecalculateBounds();
        }

        void PaintSplat(GroundPalette palette)
        {
            const int res = 1024;
            float tx = _paint.width / res, tz = _paint.height / res;
            var mud = new float[res * res];
            var cobble = new float[res * res];
            var rock = new float[res * res];
            var fbm = new float[res * res];
            var puddle = new float[res * res];

            for (int z = 0; z < res; z++)
                for (int x = 0; x < res; x++)
                {
                    float wx = _paint.xMin + (x + 0.5f) * tx, wz = _paint.yMin + (z + 0.5f) * tz;
                    fbm[x + z * res] = 0.58f * Mathf.PerlinNoise(wx * 0.09f + 13f, wz * 0.09f + 7f)
                                     + 0.3f * Mathf.PerlinNoise(wx * 0.27f + 3f, wz * 0.27f + 11f)
                                     + 0.12f * Mathf.PerlinNoise(wx * 0.9f + 29f, wz * 0.9f + 17f);
                    puddle[x + z * res] = Mathf.PerlinNoise(wx * 0.16f + 51f, wz * 0.16f + 29f);
                }

            // Çim arasındaki çamur lekeleri
            if (palette.MudSpread > 0f)
                for (int i = 0; i < mud.Length; i++)
                    mud[i] = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.62f - palette.MudSpread * 0.2f, 0.74f - palette.MudSpread * 0.2f, fbm[i]));

            void Stamp(float[] channel, float cx, float cz, float radius, float soft, float wobble, float strength)
            {
                float reach = radius + soft + wobble;
                int rx = Mathf.CeilToInt(reach / tx), rz = Mathf.CeilToInt(reach / tz);
                int px = Mathf.FloorToInt((cx - _paint.xMin) / tx), pz = Mathf.FloorToInt((cz - _paint.yMin) / tz);
                for (int z = Mathf.Max(0, pz - rz); z <= Mathf.Min(res - 1, pz + rz); z++)
                    for (int x = Mathf.Max(0, px - rx); x <= Mathf.Min(res - 1, px + rx); x++)
                    {
                        int i = x + z * res;
                        float wx = _paint.xMin + (x + 0.5f) * tx - cx, wz = _paint.yMin + (z + 0.5f) * tz - cz;
                        float d = Mathf.Sqrt(wx * wx + wz * wz);
                        float edge = radius + (fbm[i] - 0.5f) * wobble * 2f;
                        float v = (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(edge - soft, edge + soft, d))) * strength;
                        if (v > channel[i]) channel[i] = v;
                    }
            }

            foreach (var s in _strokes)
            {
                // Sık noktaların hepsini boyamak gereksiz: yol genişliğine göre seyrelt
                int step = Mathf.Max(1, Mathf.RoundToInt(s.HalfWidth * 0.5f));
                for (int k = 0; k < s.Points.Count; k += step)
                {
                    var p = s.Points[k];
                    if (s.Kind == GroundKind.Cobble)
                    {
                        Stamp(cobble, p.x, p.z, s.HalfWidth, 0.35f, 0.9f, 1f);
                        Stamp(mud, p.x, p.z, s.HalfWidth + 1.3f, 0.9f, 1.3f, 0.9f);
                    }
                    else if (s.Kind == GroundKind.Mud) Stamp(mud, p.x, p.z, s.HalfWidth, 0.8f, 1.5f, 1f);
                    else Stamp(rock, p.x, p.z, s.HalfWidth, 0.6f, 1.2f, 1f);
                }
            }
            foreach (var p in _patches)
            {
                float[] channel = p.Kind == GroundKind.Cobble ? cobble : p.Kind == GroundKind.Mud ? mud : rock;
                Stamp(channel, p.X, p.Z, p.Radius, 0.5f, Mathf.Min(3f, p.Radius * 0.28f), p.Strength);
                if (p.Kind == GroundKind.Cobble) Stamp(mud, p.X, p.Z, p.Radius + 1.5f, 1f, Mathf.Min(3f, p.Radius * 0.28f), 0.9f);
            }

            var px = new Color32[res * res];
            for (int z = 0; z < res; z++)
                for (int x = 0; x < res; x++)
                {
                    int i = x + z * res;
                    // Boyama alanının kenarında sıfıra in: dışarıdaki düz çimle ek yeri görünmesin
                    float fade = Mathf.Clamp01(Mathf.Min(Mathf.Min(x, res - 1 - x), Mathf.Min(z, res - 1 - z)) / 24f);
                    float m = mud[i] * fade, c = cobble[i] * fade, k = rock[i] * fade;
                    float puddleMask = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 0.7f, puddle[i]));
                    float wet = puddleMask * Mathf.Clamp01(m * 0.75f + c * 0.95f + 0.04f);
                    wet = Mathf.Clamp01(wet + (m * 0.22f + c * 0.32f)) * palette.Wetness;
                    px[i] = new Color32((byte)(m * 255f), (byte)(c * 255f), (byte)(k * 255f), (byte)(wet * 255f));
                }
            _splat = new Texture2D(res, res, TextureFormat.RGBA32, true, true) { name = "KasabaBoyaHaritası", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
            _splat.SetPixels32(px);
            _splat.Apply(true, true);
        }

        // Dokuların ortalama rengi (tools/pack_pbr.py): istenen renk = doku × çarpan
        static readonly Color AvgGrass = new Color(0.311f, 0.241f, 0.083f);
        static readonly Color AvgMud = new Color(0.313f, 0.186f, 0.108f);
        static readonly Color AvgCobble = new Color(0.479f, 0.442f, 0.364f);
        static readonly Color AvgRock = new Color(0.399f, 0.346f, 0.29f);

        static Color Ratio(Color want, Color avg) => new Color(want.r / avg.r, want.g / avg.g, want.b / avg.b, 1f);

        Material MakeMaterial(GroundPalette p)
        {
            var shader = Resources.Load<Shader>("Shaders/TownGround");
            if (shader == null || !shader.isSupported)
            {
                Debug.LogWarning("[Dedektif3D] TownGround gölgelendiricisi kullanılamıyor, düz çim malzemesine dönülüyor.");
                return new Material(MaterialLibrary.Grass);
            }
            var m = new Material(shader) { name = "M_KasabaZemini" };
            void Set(string prop, string file)
            {
                var tex = Resources.Load<Texture2D>("PBR/" + file);
                if (tex != null) m.SetTexture(prop, tex);
            }
            Set("_GrassD", "grass_d"); Set("_GrassN", "grass_n");
            Set("_MudD", "mud_d"); Set("_MudN", "mud_n");
            Set("_CobbleD", "cobble_d"); Set("_CobbleN", "cobble_n");
            Set("_RockD", "rockface_d"); Set("_RockN", "rockface_n");
            m.SetTexture("_Splat", _splat);
            m.SetColor("_GrassTint", Ratio(p.Grass, AvgGrass));
            m.SetColor("_MudTint", Ratio(p.Mud, AvgMud));
            m.SetColor("_CobbleTint", Ratio(p.Cobble, AvgCobble));
            m.SetColor("_RockTint", Ratio(p.Rock, AvgRock));
            m.SetVector("_PaintRect", new Vector4(_paint.xMin, _paint.yMin, 1f / _paint.width, 1f / _paint.height));
            return m;
        }

        // =================================================================
        //  KAYA
        // =================================================================
        static readonly Dictionary<int, Mesh> RockMeshes = new Dictionary<int, Mesh>();

        /// <summary>Düzensiz, kırık yüzlü kaya (yuvarlak küre yerine). Çarpışma kutusu isteğe bağlıdır.</summary>
        public static GameObject Rock(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, int variant, bool collider)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0f, variant * 47f, 0f);
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = RockMesh(variant % 5);
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            if (collider)
            {
                var b = go.AddComponent<BoxCollider>();
                b.center = Vector3.zero; b.size = Vector3.one * 0.8f;
            }
            return go;
        }

        static Mesh RockMesh(int variant)
        {
            if (RockMeshes.TryGetValue(variant, out var cached) && cached != null) return cached;
            float t = (1f + Mathf.Sqrt(5f)) / 2f;
            var v = new List<Vector3>
            {
                new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
                new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
                new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
            };
            var f = new List<int>
            {
                0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11, 1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
                3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9, 4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
            };
            // Bir kez bölüp gürültüyle iter: kırık taş silueti
            var mid = new Dictionary<long, int>();
            int Mid(int a, int b)
            {
                long key = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                if (mid.TryGetValue(key, out var i)) return i;
                v.Add((v[a] + v[b]) * 0.5f);
                mid[key] = v.Count - 1;
                return v.Count - 1;
            }
            var f2 = f;
            for (int level = 0; level < 3; level++)
            {
                var next = new List<int>();
                for (int i = 0; i < f2.Count; i += 3)
                {
                    int a = f2[i], b = f2[i + 1], c = f2[i + 2], ab = Mid(a, b), bc = Mid(b, c), ca = Mid(c, a);
                    next.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
                }
                f2 = next;
            }
            // Kırılma düzlemleri: taşın birkaç yüzü yarılmış gibi düzleşir (kenarlar keskin, yüzler düz ama gölge yumuşak)
            var planes = new List<(Vector3 n, float d)>();
            for (int k = 0; k < 9; k++)
            {
                float az = (k * 1.9f + variant * 2.3f) % (Mathf.PI * 2f), el = Mathf.Lerp(-0.35f, 0.75f, Mathf.PerlinNoise(k * 0.7f + variant, 4.2f));
                planes.Add((new Vector3(Mathf.Cos(az) * Mathf.Cos(el), Mathf.Sin(el), Mathf.Sin(az) * Mathf.Cos(el)).normalized,
                            0.3f + 0.1f * Mathf.PerlinNoise(variant * 1.3f + k, 7.7f)));
            }
            var positions = new Vector3[v.Count];
            for (int i = 0; i < v.Count; i++)
            {
                var n = v[i].normalized;
                // çok katlı gürültü: iri kütle + orta yumru + ince pürüz
                float big = Mathf.PerlinNoise(n.x * 1.5f + variant * 3.3f + 5f, n.z * 1.5f + n.y * 1.2f + variant * 1.7f);
                float midN = Mathf.PerlinNoise(n.x * 4f + variant + 11f, n.z * 4f + n.y * 3.5f + 3f);
                float fine = Mathf.PerlinNoise(n.x * 11f + 2f + variant, n.z * 11f + n.y * 9f + 17f);
                var p = n * (0.34f + big * 0.26f + midN * 0.09f + fine * 0.025f);
                foreach (var pl in planes)
                {
                    float over = Vector3.Dot(p, pl.n) - pl.d;
                    if (over > 0f) p -= pl.n * over * 0.97f;
                }
                p.y *= 0.8f;
                if (p.y < -0.16f) p.y = Mathf.Lerp(p.y, -0.16f, 0.8f);   // altı yassı: zemine oturur, havada durmaz
                positions[i] = p;
            }
            // Paylaşılan köşeler: yumuşak gölge (eskiden her üçgen düz renkliydi, kaya plastik ve köşeli duruyordu)
            var uv = new Vector2[positions.Length];
            for (int i = 0; i < positions.Length; i++)
            {
                var p = positions[i];
                uv[i] = new Vector2(p.x * 1.3f + p.z * 0.9f, p.y * 1.5f + (p.x - p.z) * 0.4f) * 1.4f;
            }
            var m = new Mesh { name = "Kaya_" + variant, vertices = positions, uv = uv, triangles = f2.ToArray() };
            m.RecalculateNormals();
            m.RecalculateBounds();
            m.RecalculateTangents();
            RockMeshes[variant] = m;
            return m;
        }
    }
}
