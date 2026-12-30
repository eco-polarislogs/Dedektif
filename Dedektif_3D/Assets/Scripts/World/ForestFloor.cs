using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Karaorman orman zemini ve doğa parçaları: eğrelti, ot öbeği, kesik kütük, devrik ağaç, mantar, saz ve kamış,
    /// bataklık göleti, yaşlı Ulu Çam gövdesi, kamp ateşi alevi. Hepsi gerçek biçimli prosedürel mesh'tir (oval/kapsül yok).
    /// Binlerce küçük parça tek tek obje olmasın diye <see cref="Batch"/> ile malzeme ve 32 m'lik hücre başına birleştirilir.
    /// </summary>
    public static class ForestFloor
    {
        static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        static Mesh Cached(string key, System.Func<Mesh> make)
        {
            if (Cache.TryGetValue(key, out var m) && m != null) return m;
            m = make(); m.name = "FF_" + key; Cache[key] = m; return m;
        }

        // ------------------------------------------------------------- küçük mesh kurucu
        sealed class B
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<int> T = new List<int>();
            public readonly List<Vector2> UV = new List<Vector2>();

            /// <summary>İki yüzlü üçgen (yaprak, ot): arka yüz ayrı köşelerle, normaller birbirini silmez.</summary>
            public void Tri2(Vector3 a, Vector3 b, Vector3 c)
            {
                int i = V.Count;
                V.Add(a); V.Add(b); V.Add(c); UV.Add(Vector2.zero); UV.Add(Vector2.right); UV.Add(Vector2.up);
                T.Add(i); T.Add(i + 1); T.Add(i + 2);
                i = V.Count;
                V.Add(a); V.Add(c); V.Add(b); UV.Add(Vector2.zero); UV.Add(Vector2.up); UV.Add(Vector2.right);
                T.Add(i); T.Add(i + 1); T.Add(i + 2);
            }

            public void Quad2(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { Tri2(a, b, c); Tri2(a, c, d); }

            /// <summary>Halka dizisi (gövde, dal, kök): kapalı tüp, isteğe bağlı uç kapakları.</summary>
            public void Tube(IList<Vector3> pts, IList<float> rad, int n, System.Func<int, int, float> jitter = null, bool capStart = false, bool capEnd = true)
            {
                int b0 = V.Count;
                for (int k = 0; k < pts.Count; k++)
                {
                    var dir = (k < pts.Count - 1 ? pts[k + 1] - pts[k] : pts[k] - pts[k - 1]).normalized;
                    var side = Vector3.Cross(dir, Mathf.Abs(dir.y) > 0.95f ? Vector3.forward : Vector3.up).normalized;
                    var up = Vector3.Cross(side, dir).normalized;
                    for (int i = 0; i <= n; i++)
                    {
                        float a = i / (float)n * Mathf.PI * 2f;
                        float r = rad[k] * (jitter != null ? 1f + jitter(k, i % n) : 1f);
                        V.Add(pts[k] + (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * r);
                        UV.Add(new Vector2(i / (float)n * 2f, k / (float)(pts.Count - 1) * 4f));
                    }
                }
                int cols = n + 1;
                for (int k = 0; k < pts.Count - 1; k++)
                    for (int i = 0; i < n; i++)
                    {
                        int a = b0 + k * cols + i, c = a + cols;
                        T.Add(a); T.Add(c); T.Add(a + 1);          // dışa bakan yüz (Unity: normal = (b-a)×(c-a))
                        T.Add(a + 1); T.Add(c); T.Add(c + 1);
                    }
                if (capEnd) Cap(b0 + (pts.Count - 1) * cols, n, pts[pts.Count - 1], false);
                if (capStart) Cap(b0, n, pts[0], true);
            }

            void Cap(int ring, int n, Vector3 center, bool flip)
            {
                int c = V.Count; V.Add(center); UV.Add(new Vector2(0.5f, 0.5f));
                for (int i = 0; i < n; i++)
                {
                    if (flip) { T.Add(c); T.Add(ring + i); T.Add(ring + i + 1); }
                    else { T.Add(c); T.Add(ring + i + 1); T.Add(ring + i); }
                }
            }

            public Mesh Build()
            {
                var m = new Mesh { indexFormat = V.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                m.SetVertices(V); m.SetUVs(0, UV); m.SetTriangles(T, 0);
                m.RecalculateNormals(); m.RecalculateBounds();
                ProcMesh.SafeNormals(m);
                return m;
            }
        }

        static float H(int a, int b, int v) { uint h = (uint)(a * 73856093 ^ b * 19349663 ^ v * 83492791); h ^= h >> 13; h *= 0x5bd1e995; h ^= h >> 15; return (h & 0xffff) / 65535f; }

        // ------------------------------------------------------------- mesh'ler (birim ölçü, taban y=0)
        /// <summary>Eğrelti: kökten dışa kavisle sarkan 7-9 yaprak; her yaprakta iki yana dizilmiş yaprakçıklar.</summary>
        public static Mesh Fern(int v) => Cached("fern_" + (v & 3), () =>
        {
            var b = new B();
            int fronds = 7 + (v & 3) % 3;
            for (int f = 0; f < fronds; f++)
            {
                float yaw = f / (float)fronds * Mathf.PI * 2f + H(f, 1, v) * 0.6f;
                var dir = new Vector3(Mathf.Cos(yaw), 0, Mathf.Sin(yaw));
                var side = new Vector3(-dir.z, 0, dir.x);
                float len = 0.75f + H(f, 2, v) * 0.35f, rise = 0.55f + H(f, 3, v) * 0.2f;
                const int S = 5;
                Vector3 P(float t) => dir * (len * t) + Vector3.up * (rise * Mathf.Sin(t * Mathf.PI * 0.85f) - 0.25f * t * t);
                for (int s = 0; s < S; s++)
                {
                    float t0 = s / (float)S, t1 = (s + 1) / (float)S;
                    var a = P(t0); var c = P(t1);
                    float w = 0.16f * Mathf.Sin((t0 + 0.08f) * Mathf.PI) * (1f - t0 * 0.35f);
                    var droop = Vector3.down * w * 0.35f;
                    // iki yana yaprakçık (dış ucu biraz aşağı)
                    b.Tri2(a, c, (a + c) * 0.5f + side * w + droop);
                    b.Tri2(a, (a + c) * 0.5f - side * w + droop, c);
                }
            }
            return b.Build();
        });

        /// <summary>Ot öbeği: tabanda toplanan, dışa eğilen ince sivri yapraklar.</summary>
        public static Mesh GrassTuft(int v) => Cached("grass_" + (v & 3), () =>
        {
            var b = new B();
            int blades = 9 + (v & 3) * 2;
            for (int i = 0; i < blades; i++)
            {
                float yaw = H(i, 1, v) * Mathf.PI * 2f, lean = 0.12f + H(i, 2, v) * 0.3f, hgt = 0.28f + H(i, 3, v) * 0.32f;
                var dir = new Vector3(Mathf.Cos(yaw), 0, Mathf.Sin(yaw));
                var side = new Vector3(-dir.z, 0, dir.x) * 0.018f;
                var root = dir * 0.04f;
                var mid = root + dir * lean * 0.45f + Vector3.up * hgt * 0.6f;
                var tip = root + dir * lean + Vector3.up * hgt;
                b.Quad2(root - side, root + side, mid + side * 0.7f, mid - side * 0.7f);
                b.Tri2(mid - side * 0.7f, mid + side * 0.7f, tip);
            }
            return b.Build();
        });

        /// <summary>Kesik kütük: kökleri yayılmış gövde, testere ile düz kesilmiş tepe (tepe ayrı malzemede: <see cref="StumpTop"/>).</summary>
        public static Mesh Stump(int v) => Cached("stump_" + (v & 3), () =>
        {
            var b = new B();
            float h = 0.45f + H(1, 1, v) * 0.35f;
            b.Tube(new[] { new Vector3(0, -0.05f, 0), new Vector3(0, 0.12f, 0), new Vector3(0, h * 0.6f, 0), new Vector3(0, h, 0) },
                   new[] { 0.42f, 0.33f, 0.29f, 0.28f }, 14, (k, i) => (k == 0 ? 0.25f : 0.06f) * Mathf.Sin(i * 1.9f + v), false, false);
            for (int r = 0; r < 5; r++)
            {
                float a = r / 5f * Mathf.PI * 2f + H(r, 4, v);
                var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                b.Tube(new[] { d * 0.18f + Vector3.up * 0.18f, d * 0.45f + Vector3.up * 0.06f, d * 0.75f + Vector3.down * 0.04f },
                       new[] { 0.11f, 0.07f, 0.03f }, 6);
            }
            return b.Build();
        });

        /// <summary>Kütüğün düz kesik yüzü (yaş halkaları dokusu için ayrı malzeme).</summary>
        public static Mesh StumpTop(int v) => Cached("stumptop_" + (v & 3), () =>
        {
            var b = new B();
            float h = 0.45f + H(1, 1, v) * 0.35f;
            int c = b.V.Count; b.V.Add(new Vector3(0, h + 0.003f, 0)); b.UV.Add(new Vector2(0.5f, 0.5f));
            const int n = 14;
            for (int i = 0; i <= n; i++)
            {
                float a = i / (float)n * Mathf.PI * 2f;
                float r = 0.28f * (1f + 0.06f * Mathf.Sin((i % n) * 1.9f + v));
                b.V.Add(new Vector3(Mathf.Cos(a) * r, h + 0.003f, Mathf.Sin(a) * r)); b.UV.Add(new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f));
            }
            for (int i = 0; i < n; i++) { b.T.Add(c); b.T.Add(c + i + 2); b.T.Add(c + i + 1); }
            return b.Build();
        });

        /// <summary>Devrik ağaç: hafif eğri gövde, kırık kök ucu, kopmuş dal kütükleri. Boy x ekseni boyunca, 1 birim = 1 m.</summary>
        public static Mesh FallenLog(int v, float len) => Cached($"log_{v & 3}_{len:0}", () =>
        {
            var b = new B();
            var pts = new List<Vector3>(); var rad = new List<float>();
            const int S = 8;
            float r0 = 0.28f + H(1, 2, v) * 0.12f;
            for (int k = 0; k <= S; k++)
            {
                float t = k / (float)S;
                pts.Add(new Vector3(-len / 2f + t * len, r0 * 0.85f, Mathf.Sin(t * 2.6f + v) * 0.25f));
                rad.Add(r0 * (1f - t * 0.45f));
            }
            b.Tube(pts, rad, 12, (k, i) => (k == 0 ? 0.18f : 0.05f) * Mathf.Sin(i * 2.3f + k * 0.7f + v), true, true);
            for (int s = 0; s < 4; s++)
            {
                float t = 0.25f + s * 0.18f;
                var p = new Vector3(-len / 2f + t * len, r0 * 0.85f, Mathf.Sin(t * 2.6f + v) * 0.25f);
                float a = H(s, 5, v) * Mathf.PI * 2f;
                var d = new Vector3(0.25f, Mathf.Cos(a), Mathf.Sin(a)).normalized;
                b.Tube(new[] { p, p + d * (0.35f + H(s, 6, v) * 0.4f) }, new[] { r0 * 0.28f, r0 * 0.12f }, 6);
            }
            return b.Build();
        });

        /// <summary>Saz ve kamış öbeği: uzun ince yapraklar, birkaç kamışın ucunda kahverengi topuz (<see cref="CattailHeads"/>).</summary>
        public static Mesh Reeds(int v) => Cached("reeds_" + (v & 3), () =>
        {
            var b = new B();
            int n = 14 + (v & 3) * 3;
            for (int i = 0; i < n; i++)
            {
                var root = new Vector3(H(i, 1, v) - 0.5f, 0, H(i, 2, v) - 0.5f) * 0.7f;
                float hgt = 0.9f + H(i, 3, v) * 0.9f, yaw = H(i, 4, v) * Mathf.PI * 2f;
                var bend = new Vector3(Mathf.Cos(yaw), 0, Mathf.Sin(yaw)) * (0.1f + H(i, 5, v) * 0.35f);
                var side = new Vector3(-Mathf.Sin(yaw), 0, Mathf.Cos(yaw)) * 0.014f;
                var mid = root + bend * 0.3f + Vector3.up * hgt * 0.55f;
                var tip = root + bend + Vector3.up * hgt;
                b.Quad2(root - side, root + side, mid + side * 0.8f, mid - side * 0.8f);
                b.Tri2(mid - side * 0.8f, mid + side * 0.8f, tip);
            }
            return b.Build();
        });

        public static Mesh CattailHeads(int v) => Cached("cattail_" + (v & 3), () =>
        {
            var b = new B();
            for (int i = 0; i < 4; i++)
            {
                var root = new Vector3(H(i, 7, v) - 0.5f, 0, H(i, 8, v) - 0.5f) * 0.5f;
                float hgt = 1.4f + H(i, 9, v) * 0.5f;
                b.Tube(new[] { root, root + Vector3.up * hgt }, new[] { 0.008f, 0.006f }, 4, null, false, false);
                b.Tube(new[] { root + Vector3.up * (hgt - 0.05f), root + Vector3.up * (hgt + 0.08f), root + Vector3.up * (hgt + 0.2f), root + Vector3.up * (hgt + 0.26f) },
                       new[] { 0.012f, 0.03f, 0.03f, 0.006f }, 8, null, true, true);
            }
            return b.Build();
        });

        /// <summary>Bataklık göleti: kenarı düzensiz, ortası çukur yassı su yüzeyi (birim yarıçap).</summary>
        public static Mesh Pool(int v) => Cached("pool_" + (v & 3), () =>
        {
            var b = new B();
            const int n = 20;
            b.V.Add(Vector3.zero); b.UV.Add(new Vector2(0.5f, 0.5f));
            for (int i = 0; i <= n; i++)
            {
                float a = i / (float)n * Mathf.PI * 2f;
                float r = 0.8f + 0.2f * Mathf.Sin(a * 3f + v) + 0.1f * Mathf.Sin(a * 7f + v * 2f);
                b.V.Add(new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r)); b.UV.Add(new Vector2(0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f));
            }
            for (int i = 0; i < n; i++) { b.T.Add(0); b.T.Add(i + 2); b.T.Add(i + 1); }
            return b.Build();
        });

        /// <summary>Alev dili: alttan geniş, üstte kıvrılarak incelen yassı koni.</summary>
        public static Mesh Flame(int v) => Cached("flame_" + (v & 3), () =>
        {
            var b = new B();
            var pts = new List<Vector3>(); var rad = new List<float>();
            for (int k = 0; k <= 6; k++)
            {
                float t = k / 6f;
                pts.Add(new Vector3(Mathf.Sin(t * 3f + v) * 0.04f * t, t * 0.5f, 0));
                rad.Add(0.12f * Mathf.Sin((1f - t) * Mathf.PI * 0.5f + 0.15f) * (1f - t * 0.6f));
            }
            b.Tube(pts, rad, 8, null, true, true);
            return b.Build();
        });

        /// <summary>
        /// Ulu Çam gövdesi: tabanda kök payandalarıyla genişleyen, yukarı doğru incelen, kabuğu boyuna oluklu yaşlı gövde;
        /// eğri kalın dallar ve yere dalan kökler. Kafa yüksekliğinde yarıçap ≈1.35 m (kanlı kabuk orada).
        /// </summary>
        public static Mesh GreatTrunk() => Cached("great_trunk", () =>
        {
            var b = new B();
            float[] ys = { -0.3f, 0.2f, 0.7f, 1.6f, 3f, 6f, 10f, 14f, 18f, 21f };
            float[] rs = { 2.5f, 1.95f, 1.55f, 1.36f, 1.28f, 1.12f, 0.92f, 0.7f, 0.45f, 0.2f };
            var pts = new List<Vector3>(); var rad = new List<float>();
            for (int k = 0; k < ys.Length; k++) { pts.Add(new Vector3(Mathf.Sin(ys[k] * 0.18f) * 0.35f, ys[k], Mathf.Cos(ys[k] * 0.13f) * 0.2f - 0.2f)); rad.Add(rs[k]); }
            // kabuk olukları + tabanda payanda kökler (5 lob)
            b.Tube(pts, rad, 40, (k, i) =>
            {
                float a = i / 40f * Mathf.PI * 2f;
                float groove = 0.045f * Mathf.Sin(a * 17f + k * 0.9f) + 0.025f * Mathf.Sin(a * 31f + k * 2.1f);
                float buttress = k <= 2 ? (0.28f - k * 0.09f) * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a * 5f + 0.4f)), 3f) : 0f;
                return groove + buttress;
            }, false, true);
            // kalın eğri dallar
            for (int d = 0; d < 7; d++)
            {
                float y = 7.5f + d * 1.8f, a = d * 2.39996f + 0.4f;
                var dir = new Vector3(Mathf.Cos(a), 0.12f + (d % 3) * 0.08f, Mathf.Sin(a)).normalized;
                float rTr = Mathf.Lerp(1.0f, 0.4f, (y - 6f) / 13f);
                var p0 = new Vector3(Mathf.Sin(y * 0.18f) * 0.35f, y, Mathf.Cos(y * 0.13f) * 0.2f - 0.2f) + dir * rTr * 0.6f;
                float L = 5.5f - d * 0.45f;
                b.Tube(new[] { p0, p0 + dir * L * 0.4f + Vector3.up * 0.2f, p0 + dir * L * 0.75f + Vector3.up * 0.1f, p0 + dir * L + Vector3.down * 0.25f },
                       new[] { 0.34f - d * 0.03f, 0.25f - d * 0.02f, 0.16f, 0.07f }, 8);
            }
            // yere dalan yüzeysel kökler
            for (int r = 0; r < 7; r++)
            {
                float a = r / 7f * Mathf.PI * 2f + 0.3f;
                var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                b.Tube(new[] { d * 1.6f + Vector3.up * 0.5f, d * 2.8f + Vector3.up * 0.18f, d * 4.2f + Vector3.up * 0.02f, d * 5.4f + Vector3.down * 0.2f },
                       new[] { 0.42f, 0.3f, 0.18f, 0.05f }, 9);
            }
            return b.Build();
        });

        /// <summary>Ulu Çam dallarının uç noktaları (iğne tacı buraya oturur).</summary>
        public static IEnumerable<Vector3> GreatBranchTips()
        {
            for (int d = 0; d < 7; d++)
            {
                float y = 7.5f + d * 1.8f, a = d * 2.39996f + 0.4f;
                var dir = new Vector3(Mathf.Cos(a), 0.12f + (d % 3) * 0.08f, Mathf.Sin(a)).normalized;
                float rTr = Mathf.Lerp(1.0f, 0.4f, (y - 6f) / 13f);
                var p0 = new Vector3(Mathf.Sin(y * 0.18f) * 0.35f, y, Mathf.Cos(y * 0.13f) * 0.2f - 0.2f) + dir * rTr * 0.6f;
                yield return p0 + dir * (5.5f - d * 0.45f) * 0.85f;
            }
        }

        // ------------------------------------------------------------- birleştirme
        /// <summary>Aynı malzemedeki parçaları 32 m'lik hücreler halinde birleştirir (görüş dışı hücreler çizilmez).</summary>
        public sealed class Batch
        {
            readonly Dictionary<(Material, int, int), List<CombineInstance>> _parts = new Dictionary<(Material, int, int), List<CombineInstance>>();
            readonly Dictionary<(Material, int, int), int> _verts = new Dictionary<(Material, int, int), int>();
            const float Cell = 32f;

            public void Add(Mesh mesh, Material mat, Vector3 pos, float yaw, Vector3 scale)
            {
                if (mesh == null || mat == null) return;
                var key = (mat, Mathf.FloorToInt(pos.x / Cell), Mathf.FloorToInt(pos.z / Cell));
                if (!_parts.TryGetValue(key, out var list)) { list = new List<CombineInstance>(); _parts[key] = list; _verts[key] = 0; }
                list.Add(new CombineInstance { mesh = mesh, transform = Matrix4x4.TRS(pos, Quaternion.Euler(0, yaw, 0), scale) });
                _verts[key] += mesh.vertexCount;
            }

            public void Add(Mesh mesh, Material mat, Matrix4x4 m)
            {
                if (mesh == null || mat == null) return;
                var p = m.GetColumn(3);
                var key = (mat, Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.z / Cell));
                if (!_parts.TryGetValue(key, out var list)) { list = new List<CombineInstance>(); _parts[key] = list; _verts[key] = 0; }
                list.Add(new CombineInstance { mesh = mesh, transform = m });
                _verts[key] += mesh.vertexCount;
            }

            public int Build(Transform parent, string name, bool shadows)
            {
                int n = 0;
                foreach (var kv in _parts)
                {
                    var mesh = new Mesh { name = name + "_" + n, indexFormat = _verts[kv.Key] > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                    mesh.CombineMeshes(kv.Value.ToArray(), true, true);
                    mesh.RecalculateBounds();
                    var go = new GameObject(name);
                    go.transform.SetParent(parent, false);
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var r = go.AddComponent<MeshRenderer>();
                    r.sharedMaterial = kv.Key.Item1;
                    r.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
                    n++;
                }
                _parts.Clear(); _verts.Clear();
                return n;
            }
        }

        // ------------------------------------------------------------- malzemeler
        public static Material FernMat => M.Get("ff_fern", new Color(0.12f, 0.2f, 0.11f), 0.15f);
        public static Material FernDryMat => M.Get("ff_fern_dry", new Color(0.24f, 0.17f, 0.09f), 0.1f);
        public static Material GrassMat => M.Get("ff_grass", new Color(0.17f, 0.2f, 0.11f), 0.1f);
        public static Material BarkMat => M.Bark(new Color(0.2f, 0.15f, 0.11f));
        public static Material MossyBarkMat => M.Get("ff_mossbark", new Color(0.13f, 0.16f, 0.1f), 0.08f, 0f, M.NoiseTexture);
        public static Material CutWoodMat => M.Wood(new Color(0.55f, 0.42f, 0.28f));
        public static Material ReedMat => M.Get("ff_reed", new Color(0.26f, 0.25f, 0.14f), 0.12f);
        public static Material CattailMat => M.Get("ff_cattail", new Color(0.22f, 0.13f, 0.07f), 0.1f);
        public static Material MushroomMat => M.Get("ff_mushroom", new Color(0.55f, 0.47f, 0.36f), 0.25f);
        public static Material BogWaterMat => M.WaterSurface("bog_kara", new Color(0.012f, 0.012f, 0.016f), new Color(0.04f, 0.045f, 0.035f), new Color(0.16f, 0.12f, 0.2f), 0.2f)
                                              ?? M.Get("bog_kara", new Color(0.03f, 0.03f, 0.035f), 0.92f, 0.2f);
        public static Material CoalsMat => M.Emissive("campfire_coals", new Color(0.9f, 0.22f, 0.04f), 0.8f);
        public static Material FlameMat => M.Emissive("campfire_flame", new Color(1f, 0.36f, 0.07f), 0.85f);
    }

    /// <summary>Kamp ateşi alevleri: yavaşça titreyip boy değiştirir (ölçek, ışık LightFlicker'da).</summary>
    public class FlameFlicker : MonoBehaviour
    {
        Vector3 _base; float _seed;
        void Start() { _base = transform.localScale; _seed = Random.value * 50f; }
        void Update()
        {
            float t = Time.time * 7f + _seed;
            float s = 0.8f + 0.25f * Mathf.PerlinNoise(t, _seed) + 0.1f * Mathf.Sin(t * 1.7f);
            transform.localScale = new Vector3(_base.x * (1.05f - (s - 0.9f) * 0.5f), _base.y * s, _base.z * (1.05f - (s - 0.9f) * 0.5f));
        }
    }
}
