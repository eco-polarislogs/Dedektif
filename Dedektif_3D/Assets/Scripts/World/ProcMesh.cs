using System.Collections.Generic;
using UnityEngine;

namespace Dedektif3D.World
{
    /// <summary>
    /// Gerçek biçimli prosedürel mesh'ler: kapsül ve küre yerine. Askıda palto (omuz, yaka, kollar, etek),
    /// gömlek ve çarşaf (iple asılı, sarkık, dalgalı), but ve yarım karkas, çuval (ağzı bağlı, çökük), ot ve tütün demeti,
    /// balık (yüzgeç ve kuyruk), eyer, at hamudu (halka), mantar, şapka tepeleri (fötr, melon, kasket).
    /// Hepsi birim ölçülüdür (metre), paylaşılır ve önbelleğe alınır; çarpışma yoktur.
    /// </summary>
    public static class ProcMesh
    {
        static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        static Mesh Cached(string key, System.Func<Mesh> make)
        {
            if (Cache.TryGetValue(key, out var m) && m != null) return m;
            m = make(); m.name = "PM_" + key; Cache[key] = m; return m;
        }

        /// <summary>Paylaşılan mesh'i çarpışmasız yerleştirir.</summary>
        public static GameObject Place(string name, Transform parent, Vector3 pos, Vector3 euler, Vector3 scale, Mesh mesh, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(euler);
            go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        // =================================================================
        //  Yapı taşları
        // =================================================================
        sealed class Builder
        {
            public readonly List<Vector3> V = new List<Vector3>();
            public readonly List<Vector2> UV = new List<Vector2>();
            public readonly List<int> T = new List<int>();

            /// <summary>Kesit halkalarını birbirine diker. rings[i] aynı sayıda nokta içerir; closed = halka kapalı.</summary>
            public void Loft(List<Vector3[]> rings, bool closed, bool capStart = false, bool capEnd = false)
            {
                int n = rings[0].Length, cols = closed ? n + 1 : n;
                int b = V.Count;
                for (int r = 0; r < rings.Count; r++)
                    for (int i = 0; i < cols; i++)
                    {
                        V.Add(rings[r][i % n]);
                        UV.Add(new Vector2(i / (float)(cols - 1), r / (float)(rings.Count - 1)));
                    }
                for (int r = 0; r < rings.Count - 1; r++)
                    for (int i = 0; i < cols - 1; i++)
                    {
                        int a = b + r * cols + i, c = a + cols;
                        T.Add(a); T.Add(c); T.Add(a + 1);
                        T.Add(a + 1); T.Add(c); T.Add(c + 1);
                    }
                if (capStart) Cap(rings[0], true);
                if (capEnd) Cap(rings[rings.Count - 1], false);
            }

            public void Cap(Vector3[] ring, bool flip)
            {
                var c = Vector3.zero; foreach (var p in ring) c += p; c /= ring.Length;
                int ci = V.Count; V.Add(c); UV.Add(new Vector2(0.5f, 0.5f));
                int b = V.Count;
                foreach (var p in ring) { V.Add(p); UV.Add(new Vector2(0.5f, 0.5f)); }
                for (int i = 0; i < ring.Length; i++)
                {
                    int a = b + i, d = b + (i + 1) % ring.Length;
                    if (flip) { T.Add(ci); T.Add(d); T.Add(a); } else { T.Add(ci); T.Add(a); T.Add(d); }
                }
            }

            /// <summary>Izgara yüzey (iki yüzlü): f(u,v) noktası verir.</summary>
            public void Sheet(int nu, int nv, System.Func<float, float, Vector3> f, bool twoSided = true)
            {
                int b = V.Count;
                for (int j = 0; j <= nv; j++)
                    for (int i = 0; i <= nu; i++) { float u = i / (float)nu, v = j / (float)nv; V.Add(f(u, v)); UV.Add(new Vector2(u, v)); }
                for (int j = 0; j < nv; j++)
                    for (int i = 0; i < nu; i++)
                    {
                        int a = b + j * (nu + 1) + i, c = a + nu + 1;
                        T.Add(a); T.Add(c); T.Add(a + 1); T.Add(a + 1); T.Add(c); T.Add(c + 1);
                        if (twoSided) { T.Add(a); T.Add(a + 1); T.Add(c); T.Add(a + 1); T.Add(c + 1); T.Add(c); }
                    }
            }

            public void Add(Builder o, Matrix4x4 m)
            {
                int b = V.Count;
                foreach (var p in o.V) V.Add(m.MultiplyPoint3x4(p));
                UV.AddRange(o.UV);
                foreach (var t in o.T) T.Add(t + b);
            }

            public Mesh Build()
            {
                var m = new Mesh();
                if (V.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                // Sıfır alanlı üçgenleri at (yaprak ucu, kesit ucu): sıfır normal ışıkta NaN üretir, bloom ekranı beyaza boğar
                var tris = new List<int>(T.Count);
                for (int i = 0; i + 2 < T.Count; i += 3)
                {
                    var a = V[T[i]]; var b2 = V[T[i + 1]]; var c = V[T[i + 2]];
                    if (Vector3.Cross(b2 - a, c - a).sqrMagnitude > 1e-12f) { tris.Add(T[i]); tris.Add(T[i + 1]); tris.Add(T[i + 2]); }
                }
                m.SetVertices(V); m.SetUVs(0, UV); m.SetTriangles(tris, 0);
                m.RecalculateNormals(); SafeNormals(m); m.RecalculateTangents(); m.RecalculateBounds();
                return m;
            }
        }

        /// <summary>Sıfır ya da geçersiz normalleri yukarı vektörle değiştirir (NaN ışık / bloom patlamasını önler).</summary>
        public static void SafeNormals(Mesh m)
        {
            var n = m.normals;
            bool bad = false;
            for (int i = 0; i < n.Length; i++)
            {
                var v = n[i];
                if (float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z) || v.sqrMagnitude < 1e-8f) { n[i] = Vector3.up; bad = true; }
            }
            if (bad) m.normals = n;
        }

        static float Hash(int a, int b) { float s = Mathf.Sin(a * 12.9898f + b * 78.233f) * 43758.547f; return s - Mathf.Floor(s); }

        /// <summary>Elips halkası: genişlik w, derinlik d; back = arka yarının basıklığı (askıda duvara yaslanan giysi için).</summary>
        static Vector3[] Ellipse(Vector3 c, float w, float d, int n, float back = 1f, float frontOpen = 0f)
        {
            var r = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float a = i / (float)n * Mathf.PI * 2f;
                float x = Mathf.Sin(a) * w * 0.5f, z = -Mathf.Cos(a) * d * 0.5f;   // a=0 önde (-Z)
                if (z > 0) z *= back;
                if (frontOpen > 0f && Mathf.Abs(Mathf.Sin(a)) < frontOpen && z < 0) z *= 0.6f; // önde yaka açıklığı içe göçer
                r[i] = c + new Vector3(x, 0, z);
            }
            return r;
        }

        /// <summary>Profil döndürme: (yarıçap, yükseklik) noktaları Y ekseni etrafında. sx/sz: kesiti yassılaştırır.</summary>
        static Builder LatheB(Vector2[] profile, int seg, float sx = 1f, float sz = 1f, System.Func<int, int, float> jitter = null)
        {
            var b = new Builder();
            var rings = new List<Vector3[]>();
            for (int k = 0; k < profile.Length; k++)
            {
                var ring = new Vector3[seg];
                for (int i = 0; i < seg; i++)
                {
                    float a = i / (float)seg * Mathf.PI * 2f;
                    float r = profile[k].x * (jitter != null ? 1f + jitter(k, i) : 1f);
                    ring[i] = new Vector3(Mathf.Cos(a) * r * sx, profile[k].y, Mathf.Sin(a) * r * sz);
                }
                rings.Add(ring);
            }
            b.Loft(rings, true, profile[0].x > 0.001f, profile[profile.Length - 1].x > 0.001f);
            return b;
        }

        public static Mesh Lathe(string key, Vector2[] profile, int seg = 20, float sx = 1f, float sz = 1f)
            => Cached("lathe_" + key, () => LatheB(profile, seg, sx, sz).Build());

        // =================================================================
        //  Giysiler
        // =================================================================
        /// <summary>
        /// Askıda/çivide asılı palto, ceket ya da cüppe. Askı noktası (0,0,0); giysi aşağı (-Y) sarkar, ön yüzü -Z.
        /// length: boy (palto 1.05, ceket 0.75, cüppe 1.3). Omuz, yaka, açık ön, iki kol ve kollukla.
        /// </summary>
        public static Mesh Coat(float length = 1.05f, int variant = 0) => Cached($"coat_{length:0.00}_{variant}", () =>
        {
            var b = new Builder();
            const int n = 18;
            float sh = 0.44f + (variant % 3) * 0.02f;
            // gövde: omuzdan eteğe kesitler (askıda öne doğru hafif bombe, arkası duvara basık)
            var rings = new List<Vector3[]>();
            float[] ts = { 0f, 0.04f, 0.1f, 0.22f, 0.4f, 0.6f, 0.8f, 1f };
            foreach (var t in ts)
            {
                float y = -0.06f - t * length;
                float w = t < 0.1f ? Mathf.Lerp(0.18f, sh, t / 0.1f) : t < 0.45f ? Mathf.Lerp(sh, sh * 0.86f, (t - 0.1f) / 0.35f) : Mathf.Lerp(sh * 0.86f, sh * 1.12f, (t - 0.45f) / 0.55f);
                float d = t < 0.1f ? Mathf.Lerp(0.08f, 0.17f, t / 0.1f) : Mathf.Lerp(0.17f, 0.1f, t);
                var ring = Ellipse(new Vector3(0, y, 0), w, d, n, 0.45f, t > 0.15f ? 0.22f : 0f);
                // etek ucu dalgalı
                if (t > 0.95f) for (int i = 0; i < n; i++) ring[i].y += Mathf.Sin(i * 1.7f + variant) * 0.012f;
                rings.Add(ring);
            }
            b.Loft(rings, true, true, false);
            // yaka (devrik): omuz halkasının önünde iki üçgen klapa
            for (int s = -1; s <= 1; s += 2)
            {
                var lap = new Builder();
                lap.Sheet(3, 4, (u, v) => new Vector3(s * (0.02f + u * 0.11f * (1f - v * 0.7f)), -0.09f - v * 0.3f, -0.09f - u * 0.015f - (1f - v) * 0.01f));
                b.Add(lap, Matrix4x4.identity);
            }
            var collar = new List<Vector3[]> { Ellipse(new Vector3(0, -0.05f, 0.005f), 0.2f, 0.12f, n), Ellipse(new Vector3(0, -0.0f, 0.01f), 0.16f, 0.1f, n), Ellipse(new Vector3(0, -0.075f, 0.0f), 0.22f, 0.13f, n) };
            b.Loft(collar, true);
            // kollar: omuzdan sarkar, hafif öne ve içe; dirsekte bükük, kolluk geniş
            for (int s = -1; s <= 1; s += 2)
            {
                var arm = new List<Vector3[]>();
                float armLen = Mathf.Min(0.62f, length * 0.62f);
                for (int k = 0; k <= 6; k++)
                {
                    float t = k / 6f;
                    var c = new Vector3(s * (sh * 0.5f - 0.02f + Mathf.Sin(t * 1.4f) * 0.02f), -0.1f - t * armLen, -0.02f - Mathf.Sin(t * Mathf.PI) * 0.03f);
                    float r = Mathf.Lerp(0.07f, 0.055f, t) * (k == 6 ? 1.12f : 1f);
                    arm.Add(Ellipse(c, r * 2f, r * 1.6f, 10));
                }
                b.Loft(arm, true, false, true);
            }
            // düğmeler ve cep kapağı izleri (küçük yassı kutular yerine mesh içinde kabartı)
            for (int i = 0; i < 3; i++)
            {
                var btn = LatheB(new[] { new Vector2(0f, 0f), new Vector2(0.012f, 0.002f), new Vector2(0.012f, 0.006f), new Vector2(0f, 0.008f) }, 8);
                b.Add(btn, Matrix4x4.TRS(new Vector3(0.035f, -0.32f - i * 0.13f, -0.072f), Quaternion.Euler(-90, 0, 0), Vector3.one));
            }
            return b.Build();
        });

        /// <summary>İpte asılı gömlek: üst kenar ipte (y=0), kollar yanda, kumaş rüzgârla dalgalanır. Ön yüz -Z.</summary>
        public static Mesh Shirt(int variant = 0) => Cached("shirt_" + variant, () =>
        {
            var b = new Builder();
            float ph = variant * 1.3f;
            // gövde
            b.Sheet(8, 10, (u, v) =>
            {
                float x = (u - 0.5f) * 0.5f * (1f + v * 0.08f);
                float y = -v * 0.68f;
                float z = Mathf.Sin(u * 6f + v * 3f + ph) * 0.02f * v + Mathf.Sin(v * 5f + ph) * 0.015f;
                return new Vector3(x, y - Mathf.Abs(u - 0.5f) * 0.02f, z);
            });
            // kollar: omuzdan çapraz aşağı sarkan şeritler
            for (int s = -1; s <= 1; s += 2)
                b.Sheet(3, 6, (u, v) => new Vector3(s * (0.25f + v * 0.12f), -0.02f - v * 0.42f - u * 0.14f + v * 0.06f, Mathf.Sin(v * 4f + ph + s) * 0.02f));
            return b.Build();
        });

        /// <summary>İpte katlanıp asılı çarşaf/havlu: ipin iki yanında sarkan iki kanat, alt kenar dalgalı.</summary>
        public static Mesh Sheet(float width = 0.9f, float drop = 0.8f, int variant = 0) => Cached($"sheet_{width:0.0}_{drop:0.0}_{variant}", () =>
        {
            var b = new Builder();
            float ph = variant * 2.1f;
            b.Sheet(10, 8, (u, v) =>
            {
                float side = u < 0.5f ? -1f : 1f;
                float uu = u < 0.5f ? u * 2f : (u - 0.5f) * 2f;
                float x = (uu - 0.5f) * width;
                float y = -v * drop * (side < 0 ? 1f : 0.85f) + Mathf.Sin(uu * 7f + ph) * 0.02f * v;
                float z = side * (0.01f + v * 0.03f) + Mathf.Sin(uu * 5f + v * 2f + ph) * 0.02f * v;
                return new Vector3(x, y, z);
            });
            return b.Build();
        });

        /// <summary>İki direk arasında sarkan ip (katener). a, b yerel uçlar; sag: ortadaki sarkma (m).</summary>
        public static Mesh Rope(Vector3 a, Vector3 b, float sag, float radius = 0.008f)
        {
            var bl = new Builder();
            var rings = new List<Vector3[]>();
            const int seg = 16;
            for (int k = 0; k <= seg; k++)
            {
                float t = k / (float)seg;
                var p = Vector3.Lerp(a, b, t) + Vector3.down * (4f * sag * t * (1f - t));
                rings.Add(new[] { p + new Vector3(0, radius, 0), p + new Vector3(radius, 0, 0), p + new Vector3(0, -radius, 0), p + new Vector3(-radius, 0, radius * 0.2f) });
            }
            bl.Loft(rings, true);
            var m = bl.Build(); m.name = "PM_rope"; return m;
        }

        /// <summary>Katener üzerindeki nokta (çamaşırı ipe asarken).</summary>
        public static Vector3 RopePoint(Vector3 a, Vector3 b, float sag, float t) => Vector3.Lerp(a, b, t) + Vector3.down * (4f * sag * t * (1f - t));

        // =================================================================
        //  Yiyecek, yük ve ot
        // =================================================================
        /// <summary>Çengelde asılı yarım karkas: üstte but, ortada kaburga kafesi (iç yüz -Z, kaburga çizgileri), altta boyun. Çengel (0,0,0).</summary>
        public static Mesh Carcass(int variant = 0) => Cached("carcass_" + variant, () =>
        {
            var b = new Builder();
            const int n = 16;
            var rings = new List<Vector3[]>();
            // (y, genişlik, derinlik): bacak ucu, but, bel, kaburga, omuz, boyun
            Vector3[] prof = { new(-0.08f, 0.05f, 0.05f), new(-0.2f, 0.12f, 0.1f), new(-0.42f, 0.34f, 0.24f), new(-0.62f, 0.3f, 0.2f), new(-0.8f, 0.4f, 0.2f), new(-1.1f, 0.5f, 0.22f), new(-1.38f, 0.46f, 0.2f), new(-1.55f, 0.24f, 0.14f), new(-1.62f, 0.1f, 0.08f) };
            foreach (var p in prof)
            {
                var r = Ellipse(new Vector3(0, p.x, 0), p.y, p.z, n, 1f);
                // iç yüz (önde, -Z) yarım karkas: düz ve hafif çukur
                for (int i = 0; i < n; i++) if (r[i].z < 0) r[i].z = Mathf.Lerp(r[i].z, -0.01f, 0.85f);
                rings.Add(r);
            }
            b.Loft(rings, true, true, true);
            // kaburgalar: iç yüzde ince yatay çıkıntılar
            for (int i = 0; i < 8; i++)
            {
                var rib = LatheB(new[] { new Vector2(0f, -0.2f), new Vector2(0.008f, -0.19f), new Vector2(0.008f, 0.19f), new Vector2(0f, 0.2f) }, 6);
                b.Add(rib, Matrix4x4.TRS(new Vector3(0, -0.75f - i * 0.075f, -0.022f), Quaternion.Euler(0, 0, 90 + (i % 2 == 0 ? -4 : 4)), new Vector3(1f, 1f - i * 0.04f, 1f)));
            }
            return b.Build();
        });

        /// <summary>But / jambon: armut biçimli et, ucunda kemik. Asılı (ip ucu 0,0,0).</summary>
        public static Mesh Ham() => Cached("ham", () =>
        {
            var b = LatheB(new[] { new Vector2(0f, -0.62f), new Vector2(0.1f, -0.6f), new Vector2(0.15f, -0.5f), new Vector2(0.16f, -0.38f), new Vector2(0.12f, -0.22f), new Vector2(0.06f, -0.12f), new Vector2(0.035f, -0.08f) }, 16, 1f, 0.8f);
            var bone = LatheB(new[] { new Vector2(0f, -0.1f), new Vector2(0.03f, -0.1f), new Vector2(0.025f, -0.02f), new Vector2(0.035f, 0f), new Vector2(0f, 0.01f) }, 8);
            b.Add(bone, Matrix4x4.identity);
            return b.Build();
        });

        /// <summary>Sucuk dizisi: ipte asılı U biçimli sucuklar.</summary>
        public static Mesh Sausage() => Cached("sausage", () =>
        {
            var b = new Builder();
            for (int s = -1; s <= 1; s += 2)
            {
                var rings = new List<Vector3[]>();
                for (int k = 0; k <= 10; k++)
                {
                    float t = k / 10f;
                    var c = new Vector3(s * (0.02f + Mathf.Sin(t * Mathf.PI * 0.5f) * 0.05f), -t * 0.42f, 0);
                    float r = 0.022f * (k == 0 || k == 10 ? 0.6f : 1f);
                    rings.Add(Ellipse(c, r * 2f, r * 2f, 8));
                }
                b.Loft(rings, true, true, true);
            }
            return b.Build();
        });

        /// <summary>Çuval: ağzı iple büzülmüş, gövdesi oturduğu yerde çökmüş, kumaşı buruşuk. Taban (0,0,0).</summary>
        public static Mesh Sack(int variant = 0) => Cached("sack_" + variant, () =>
        {
            var prof = new[] { new Vector2(0f, 0f), new Vector2(0.26f, 0.01f), new Vector2(0.31f, 0.08f), new Vector2(0.3f, 0.3f), new Vector2(0.24f, 0.5f), new Vector2(0.12f, 0.6f), new Vector2(0.05f, 0.63f), new Vector2(0.09f, 0.72f), new Vector2(0.06f, 0.76f), new Vector2(0f, 0.75f) };
            var b = LatheB(prof, 18, 1f, 0.82f, (k, i) => (Hash(k + variant * 7, i) - 0.5f) * 0.12f + (k > 1 && k < 5 ? Mathf.Sin(i * 0.9f + variant) * 0.05f : 0f));
            return b.Build();
        });

        /// <summary>Kurutmalık ot demeti: baş aşağı asılı, bağlı sap ucu (0,0,0), aşağı açılan sap ve yapraklar.</summary>
        public static Mesh HerbBundle(int variant = 0) => Cached("herb_" + variant, () =>
        {
            var b = new Builder();
            int stems = 22;
            for (int i = 0; i < stems; i++)
            {
                float a = Hash(i, variant) * Mathf.PI * 2f, spread = 0.03f + Hash(i, variant + 3) * 0.07f;
                float len = 0.22f + Hash(i, variant + 5) * 0.14f;
                var dir = new Vector3(Mathf.Cos(a) * spread, -1f, Mathf.Sin(a) * spread).normalized;
                var p0 = new Vector3(Mathf.Cos(a) * 0.012f, -0.04f, Mathf.Sin(a) * 0.012f);
                var p1 = p0 + dir * len;
                var side = Vector3.Cross(dir, Vector3.forward).normalized * 0.004f;
                // sap: ince şerit
                b.Sheet(1, 3, (u, v) => Vector3.Lerp(p0, p1, v) + side * (u - 0.5f) * 2f + Vector3.down * 0f);
                // yapraklar: sap boyunca küçük mızrak biçimli kartlar
                for (int l = 0; l < 4; l++)
                {
                    float t = 0.3f + l * 0.18f;
                    var c = Vector3.Lerp(p0, p1, t);
                    var outv = new Vector3(Mathf.Cos(a + l * 1.9f), 0.15f, Mathf.Sin(a + l * 1.9f)).normalized;
                    b.Sheet(2, 2, (u, v) => c + outv * v * 0.045f + Vector3.down * v * 0.02f + Vector3.Cross(outv, Vector3.up).normalized * (u - 0.5f) * 0.018f * Mathf.Sin(v * Mathf.PI));
                }
            }
            // bağ
            var tie = LatheB(new[] { new Vector2(0f, -0.07f), new Vector2(0.022f, -0.07f), new Vector2(0.022f, -0.035f), new Vector2(0f, -0.035f) }, 10);
            b.Add(tie, Matrix4x4.identity);
            return b.Build();
        });

        /// <summary>Kuruyan tütün yaprakları dizisi: ipe dizilmiş, aşağı sarkan uzun damarlı yapraklar. İp boyu x yönünde (0..len).</summary>
        public static Mesh TobaccoString(float len, int variant = 0) => Cached($"tobacco_{len:0.0}_{variant}", () =>
        {
            var b = new Builder();
            int count = Mathf.RoundToInt(len / 0.07f);
            for (int i = 0; i < count; i++)
            {
                float x = (i + 0.5f) / count * len;
                float tw = (Hash(i, variant) - 0.5f) * 0.6f, l = 0.38f + Hash(i, variant + 1) * 0.16f, w = 0.1f + Hash(i, variant + 2) * 0.04f;
                b.Sheet(4, 6, (u, v) =>
                {
                    float half = (u - 0.5f) * w * Mathf.Sin(Mathf.Clamp01(v * 1.15f) * Mathf.PI) * (1f - v * 0.3f);
                    float curl = Mathf.Abs(u - 0.5f) * 0.05f + v * v * 0.04f;
                    var p = new Vector3(half, -v * l, curl);
                    return new Vector3(x, 0, 0) + Quaternion.Euler(0, tw * 60f, (Hash(i, 9) - 0.5f) * 10f) * p;
                });
            }
            return b.Build();
        });

        /// <summary>Balık: yassı, iğ biçimli gövde, kuyruk yüzgeci ve sırt yüzgeci. Ağız +Y (ağızdan asılı), boy 1 birim.</summary>
        public static Mesh Fish(int variant = 0) => Cached("fish_" + variant, () =>
        {
            var prof = new[] { new Vector2(0f, 0f), new Vector2(0.05f, 0.03f), new Vector2(0.1f, 0.12f), new Vector2(0.12f, 0.3f), new Vector2(0.1f, 0.5f), new Vector2(0.06f, 0.7f), new Vector2(0.025f, 0.82f), new Vector2(0f, 0.85f) };
            var b = LatheB(prof, 12, 0.42f, 1f);
            // y'yi ters çevir: ağız yukarı
            var flip = new Builder(); flip.Add(b, Matrix4x4.TRS(new Vector3(0, 0, 0), Quaternion.Euler(180, 0, 0), Vector3.one));
            flip.Sheet(3, 3, (u, v) => new Vector3(0, -0.82f - v * 0.18f, (u - 0.5f) * (0.04f + v * 0.22f)));       // kuyruk
            flip.Sheet(3, 2, (u, v) => new Vector3(0, -0.25f - u * 0.3f, -0.1f - v * 0.06f * Mathf.Sin(u * Mathf.PI))); // sırt yüzgeci
            return flip.Build();
        });

        /// <summary>Mantar: kubbe şapka, alt yüzde katmanlar, eğri sap. Taban (0,0,0), boy ~1.</summary>
        /// <summary>Ahşap kayık gövdesi: U kesitli, pruva ve kıç yükselen (sheer), iki yüzlü kabuk. Boy 4.2 m, z ekseni boyunca; taban y≈0.</summary>
        public static Mesh BoatHull() => Cached("boat_hull", () =>
        {
            var b = new Builder();
            const int n = 11, L = 15;
            var outer = new List<Vector3[]>();
            for (int i = 0; i < L; i++)
            {
                float u = i / (float)(L - 1), z = (u - 0.5f) * 4.2f;
                float taper = Mathf.Sin(Mathf.PI * Mathf.Lerp(0.03f, 0.97f, u));
                float w = 0.64f * Mathf.Pow(taper, 0.55f) + 0.015f;
                float depth = 0.46f * Mathf.Pow(taper, 0.3f) + 0.04f;
                float e = Mathf.Abs(u - 0.5f) * 2f;
                float sheer = 0.5f + 0.2f * e * e;          // pruva ve kıç kalkık
                var ring = new Vector3[n];
                for (int k = 0; k < n; k++)
                {
                    float a = Mathf.PI * k / (n - 1);
                    float s = Mathf.Sin(a);
                    ring[k] = new Vector3(Mathf.Cos(a) * w, sheer - Mathf.Pow(s, 0.7f) * depth, z);
                }
                outer.Add(ring);
            }
            b.Loft(outer, false);
            var back = new List<Vector3[]>();
            foreach (var r in outer) { var rr = (Vector3[])r.Clone(); System.Array.Reverse(rr); back.Add(rr); }
            b.Loft(back, false);   // iç yüz (açık teknenin içi de görünür)
            return b.Build();
        });

        /// <summary>Yapraksız, eğri, dallanan kuru ağaç (4 çeşit). Gövde tabanı (0,0,0), ~4.5 m.</summary>
        public static Mesh DeadTree(int v) => Cached("deadtree_" + (v & 3), () =>
        {
            var b = new Builder();
            var rnd = new System.Random((v & 3) * 977 + 13);
            float R() => (float)rnd.NextDouble();
            void Branch(Vector3 p, Vector3 dir, float len, float rad, int depth)
            {
                var d = dir.normalized;
                var pts = new Vector3[4]; var rr = new float[4];
                var wob = new Vector3(R() - 0.5f, R() * 0.25f - 0.1f, R() - 0.5f);
                for (int i = 0; i < 4; i++)
                {
                    float t = i / 3f;
                    pts[i] = p + d * len * t + wob * (0.35f * len * t * t) + new Vector3(R() - 0.5f, 0, R() - 0.5f) * 0.08f * len * t;
                    rr[i] = Mathf.Lerp(rad, rad * 0.42f, t);
                }
                Tube(b, pts, rr, 1f, depth == 0 ? 9 : depth == 1 ? 7 : 5, true);
                if (depth >= 3) return;
                int kids = depth == 0 ? 4 : depth == 1 ? 3 : 2;
                for (int k = 0; k < kids; k++)
                {
                    int idx = depth == 0 ? 2 + (k % 2) : 1 + rnd.Next(3);
                    var perp = Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
                    var side = Quaternion.AngleAxis(k * (360f / kids) + R() * 60f, d) * perp;
                    var nd = (d * (0.45f + R() * 0.3f) + side * (0.75f + R() * 0.3f)).normalized;
                    if (nd.y < -0.05f) nd.y = -0.05f;
                    Branch(pts[idx], nd, len * (0.48f + R() * 0.2f), rr[idx] * 0.72f, depth + 1);
                }
            }
            Branch(Vector3.zero, new Vector3(R() * 0.24f - 0.12f, 1f, R() * 0.24f - 0.12f), 2.7f, 0.2f, 0);
            for (int k = 0; k < 4; k++)   // yüzeyde kök
            {
                var d = Quaternion.Euler(0, k * 90f + R() * 40f, 0) * new Vector3(1f, 0f, 0f);
                Tube(b, new[] { Vector3.up * 0.25f, d * 0.35f + Vector3.up * 0.06f, d * 0.8f - Vector3.up * 0.06f }, new[] { 0.13f, 0.07f, 0.02f }, 1f, 6, true);
            }
            return b.Build();
        });

        public static Mesh Mushroom() => Cached("mushroom", () =>
        {
            var stem = LatheB(new[] { new Vector2(0f, 0f), new Vector2(0.16f, 0f), new Vector2(0.13f, 0.4f), new Vector2(0.12f, 0.62f), new Vector2(0f, 0.62f) }, 12);
            var cap = LatheB(new[] { new Vector2(0f, 0.56f), new Vector2(0.42f, 0.55f), new Vector2(0.48f, 0.62f), new Vector2(0.4f, 0.8f), new Vector2(0.2f, 0.94f), new Vector2(0f, 0.97f) }, 16);
            var b = new Builder(); b.Add(stem, Matrix4x4.identity); b.Add(cap, Matrix4x4.identity);
            return b.Build();
        });

        // =================================================================
        //  Hayvanlar
        // =================================================================
        public enum Beast { Horse, Cow, Dog, Cat }

        /// <summary>Yuvarlatılmış dikdörtgen kesit (fıçı gövde), XY düzleminde: w genişlik, h yükseklik; p köşelilik (2 = elips).</summary>
        static Vector3[] Barrel(Vector3 c, float w, float h, int n, float p = 2.6f)
        {
            var r = new Vector3[n];
            for (int i = 0; i < n; i++)
            {
                float a = i / (float)n * Mathf.PI * 2f;
                float ca = Mathf.Cos(a), sa = -Mathf.Sin(a);   // ters yön: +Z boyunca lofta dışa bakan yüzler
                float x = Mathf.Sign(ca) * Mathf.Pow(Mathf.Abs(ca), 2f / p) * w * 0.5f;
                float y = Mathf.Sign(sa) * Mathf.Pow(Mathf.Abs(sa), 2f / p) * h * 0.5f;
                if (y < 0) x *= 1f - (-y / (h * 0.5f)) * 0.18f;   // karın alta doğru daralır
                r[i] = c + new Vector3(x, y, 0);
            }
            return r;
        }

        /// <summary>Bir eksen boyunca halka dizisi (bacak, boyun, kuyruk, kafa): pts merkezler, rad yarıçaplar, sx yanal ölçek.</summary>
        /// <summary>Catmull-Rom ile ara nokta: kaba profil (4-8 halka) yumuşak eğriye döner, gövdede boğum / köşe kalmaz.</summary>
        static T[] Resample<T>(T[] p, int sub, System.Func<T, T, T, T, float, T> cr)
        {
            if (p.Length < 3 || sub < 2) return p;
            var o = new List<T>();
            for (int i = 0; i < p.Length - 1; i++)
            {
                T a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(p.Length - 1, i + 2)];
                for (int s = 0; s < sub; s++) o.Add(cr(a, b, c, d, s / (float)sub));
            }
            o.Add(p[p.Length - 1]);
            return o.ToArray();
        }
        static float CR(float a, float b, float c, float d, float t) => 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t);
        static Vector3 CR3(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t) => new Vector3(CR(a.x, b.x, c.x, d.x, t), CR(a.y, b.y, c.y, d.y, t), CR(a.z, b.z, c.z, d.z, t));
        static Vector4 CR4(Vector4 a, Vector4 b, Vector4 c, Vector4 d, float t) => new Vector4(CR(a.x, b.x, c.x, d.x, t), CR(a.y, b.y, c.y, d.y, t), Mathf.Max(0.001f, CR(a.z, b.z, c.z, d.z, t)), Mathf.Max(0.001f, CR(a.w, b.w, c.w, d.w, t)));

        static void Tube(Builder b, Vector3[] pts, float[] rad, float sx = 1f, int n = 10, bool capEnd = true)
        {
            // Yumuşak eğri: her aralığa 3 ara halka, çevrede daha çok nokta (köşeli "tahta oyuncak" görünümü gider)
            if (pts.Length >= 3)
            {
                var rr = Resample(rad, 3, (a, b2, c, d, t) => Mathf.Max(0.0005f, CR(a, b2, c, d, t)));
                pts = Resample(pts, 3, CR3); rad = rr;
                n = Mathf.Max(n, Mathf.RoundToInt(n * 1.6f));
            }
            var rings = new List<Vector3[]>();
            for (int k = 0; k < pts.Length; k++)
            {
                var dir = (k < pts.Length - 1 ? pts[k + 1] - pts[k] : pts[k] - pts[k - 1]).normalized;
                var side = Vector3.Cross(dir, Vector3.forward);
                if (side.sqrMagnitude < 0.01f) side = Vector3.Cross(dir, Vector3.up);
                if (Mathf.Abs(dir.y) < 0.7f) side = Vector3.Cross(Vector3.up, dir);
                side.Normalize();
                var up = Vector3.Cross(dir, side).normalized;
                var ring = new Vector3[n];
                // -sin: halka Lathe ile aynı yönde döner, yüzler dışa bakar (eskiden ters yüzlüydü: hayvanın içi görünüyordu)
                for (int i = 0; i < n; i++) { float a = i / (float)n * Mathf.PI * 2f; ring[i] = pts[k] + side * Mathf.Cos(a) * rad[k] * sx - up * Mathf.Sin(a) * rad[k]; }
                rings.Add(ring);
            }
            b.Loft(rings, true, false, capEnd);
        }

        /// <summary>Dört ayaklı gövde: fıçı gövde, boyun, eklemli bacaklar ve toynak, kuyruk (inekte meme ve gerdan). Kafa ayrı: BeastHead, NeckTop noktasına.</summary>
        public static Mesh BeastBody(Beast k, bool legs = false) => Cached("beast_body_" + k + (legs ? "_L" : ""), () =>
        {
            var b = new Builder();
            // (z, merkez y, genişlik, yükseklik)
            Vector4[] prof = k == Beast.Horse
                ? new[] { new Vector4(-0.92f, 1.26f, 0.16f, 0.26f), new Vector4(-0.82f, 1.27f, 0.42f, 0.56f), new Vector4(-0.58f, 1.24f, 0.52f, 0.64f), new Vector4(-0.2f, 1.15f, 0.5f, 0.62f), new Vector4(0.2f, 1.15f, 0.5f, 0.64f), new Vector4(0.55f, 1.2f, 0.46f, 0.68f), new Vector4(0.8f, 1.3f, 0.34f, 0.52f), new Vector4(0.9f, 1.4f, 0.2f, 0.3f) }
                : k == Beast.Cow
                ? new[] { new Vector4(-0.95f, 1.2f, 0.2f, 0.32f), new Vector4(-0.85f, 1.2f, 0.56f, 0.66f), new Vector4(-0.5f, 1.12f, 0.66f, 0.78f), new Vector4(0f, 1.05f, 0.7f, 0.84f), new Vector4(0.45f, 1.08f, 0.62f, 0.78f), new Vector4(0.75f, 1.12f, 0.46f, 0.68f), new Vector4(0.9f, 1.16f, 0.26f, 0.42f) }
                : k == Beast.Cat
                ? new[] { new Vector4(-0.22f, 0.24f, 0.06f, 0.07f), new Vector4(-0.18f, 0.25f, 0.12f, 0.13f), new Vector4(-0.04f, 0.24f, 0.13f, 0.14f), new Vector4(0.1f, 0.25f, 0.12f, 0.14f), new Vector4(0.18f, 0.27f, 0.1f, 0.12f), new Vector4(0.22f, 0.29f, 0.06f, 0.07f) }
                : new[] { new Vector4(-0.36f, 0.5f, 0.1f, 0.12f), new Vector4(-0.3f, 0.5f, 0.2f, 0.24f), new Vector4(-0.1f, 0.47f, 0.22f, 0.26f), new Vector4(0.12f, 0.49f, 0.24f, 0.32f), new Vector4(0.28f, 0.53f, 0.2f, 0.3f), new Vector4(0.35f, 0.57f, 0.12f, 0.18f) };
            var rings = new List<Vector3[]>();
            prof = Resample(prof, 4, CR4);
            foreach (var p in prof) { var r = Barrel(new Vector3(0, p.y, p.x), p.z, p.w, 30, 2.3f); rings.Add(r); }
            b.Loft(rings, true, true, true);
            var nt = NeckTop(k);
            if (k == Beast.Horse) Tube(b, new[] { new Vector3(0, 1.3f, 0.72f), new Vector3(0, 1.55f, 0.88f), nt }, new[] { 0.22f, 0.17f, 0.12f }, 0.7f, 12, false);
            else if (k == Beast.Cow) Tube(b, new[] { new Vector3(0, 1.15f, 0.78f), new Vector3(0, 1.2f, 0.98f), nt }, new[] { 0.3f, 0.22f, 0.15f }, 0.75f, 12, false);
            else if (k == Beast.Cat) Tube(b, new[] { new Vector3(0, 0.27f, 0.17f), new Vector3(0, 0.31f, 0.21f), nt }, new[] { 0.05f, 0.045f, 0.04f }, 0.9f, 10, false);
            else Tube(b, new[] { new Vector3(0, 0.55f, 0.28f), new Vector3(0, 0.66f, 0.36f), nt }, new[] { 0.1f, 0.08f, 0.06f }, 0.8f, 10, false);
            if (k == Beast.Cow) Tube(b, new[] { new Vector3(0, 0.95f, 0.85f), new Vector3(0, 0.82f, 0.95f), new Vector3(0, 0.88f, 1.05f) }, new[] { 0.05f, 0.08f, 0.04f }, 0.4f, 8);
            if (!legs)
            foreach (var x in new[] { -LegX(k), LegX(k) })
                foreach (var front in new[] { true, false })
                {
                    var leg = LegB(k, front);
                    b.Add(leg, Matrix4x4.Translate(HipPoint(k, front, x > 0)));
                }
            if (!legs) b.Add(TailB(k), Matrix4x4.Translate(TailBase(k)));
            if (k == Beast.Cow) b.Add(LatheB(new[] { new Vector2(0f, 0.12f), new Vector2(0.12f, 0.1f), new Vector2(0.14f, 0f), new Vector2(0.08f, -0.08f), new Vector2(0f, -0.1f) }, 12), Matrix4x4.Translate(new Vector3(0, 0.66f, -0.45f)));
            return b.Build();
        });

        static float Hip(Beast k) => k == Beast.Dog ? 0.42f : k == Beast.Cat ? 0.22f : k == Beast.Cow ? 0.95f : 1.0f;
        static float LegScale(Beast k) => k == Beast.Dog ? 0.42f : k == Beast.Cat ? 0.22f : 1f;
        public static float LegX(Beast k) => k == Beast.Dog ? 0.09f : k == Beast.Cat ? 0.05f : k == Beast.Cow ? 0.21f : 0.17f;
        /// <summary>Kalça / omuz eklemi (bacak parçasının dönme noktası).</summary>
        public static Vector3 HipPoint(Beast k, bool front, bool right)
        {
            float z = front ? (k == Beast.Dog ? 0.24f : k == Beast.Cat ? 0.13f : 0.55f) : (k == Beast.Dog ? -0.26f : k == Beast.Cat ? -0.15f : -0.6f);
            return new Vector3(right ? LegX(k) : -LegX(k), Hip(k) + (front ? 0f : 0.05f * LegScale(k)), z);
        }
        /// <summary>Kuyruk kökü (kuyruk parçasının dönme noktası).</summary>
        public static Vector3 TailBase(Beast k) => k == Beast.Horse ? new Vector3(0, 1.32f, -0.9f) : k == Beast.Cow ? new Vector3(0, 1.3f, -0.95f) : k == Beast.Cat ? new Vector3(0, 0.27f, -0.21f) : new Vector3(0, 0.55f, -0.34f);

        /// <summary>Tek bacak (kalça noktası 0,0,0): diz / hock, bilek, toynak ya da pati.</summary>
        public static Mesh BeastLeg(Beast k, bool front) => Cached($"beast_leg_{k}_{front}", () => LegB(k, front).Build());
        public static Mesh BeastTail(Beast k) => Cached("beast_tail_" + k, () => TailB(k).Build());

        static Builder LegB(Beast k, bool front)
        {
            var b = new Builder();
            float hip = Hip(k), s = LegScale(k);
            Vector3[] pts = front
                ? new[] { Vector3.zero, new Vector3(0, -hip * 0.45f, 0.02f * s), new Vector3(0, -hip * 0.84f, 0.03f * s), new Vector3(0, -hip + 0.03f * s, 0.06f * s) }
                : new[] { Vector3.zero, new Vector3(0, -hip * 0.45f, -0.12f * s), new Vector3(0, -hip * 0.62f, -0.16f * s), new Vector3(0, -hip * 0.88f, -0.1f * s), new Vector3(0, -hip - 0.05f * s + 0.03f * s, -0.06f * s) };
            float[] rad = front ? new[] { 0.13f * s, 0.07f * s, 0.055f * s, 0.065f * s } : new[] { 0.17f * s, 0.1f * s, 0.07f * s, 0.055f * s, 0.065f * s };
            if (k == Beast.Cow) for (int i = 0; i < rad.Length; i++) rad[i] *= 1.15f;
            if (k == Beast.Cat) for (int i = 0; i < rad.Length; i++) rad[i] *= 0.8f;
            Tube(b, pts, rad, 0.85f, 10);
            if (k == Beast.Horse || k == Beast.Cow)
                b.Add(LatheB(new[] { new Vector2(0.075f, 0f), new Vector2(0.07f, 0.07f), new Vector2(0.055f, 0.1f), new Vector2(0f, 0.1f) }, 10), Matrix4x4.Translate(pts[pts.Length - 1] - new Vector3(0, 0.03f, 0)));
            return b;
        }

        static Builder TailB(Beast k)
        {
            var b = new Builder();
            if (k == Beast.Horse) Tube(b, new[] { Vector3.zero, new Vector3(0, -0.2f, -0.12f), new Vector3(0, -0.62f, -0.16f), new Vector3(0, -0.87f, -0.12f) }, new[] { 0.05f, 0.08f, 0.09f, 0.05f }, 0.7f, 8);
            else if (k == Beast.Cow) Tube(b, new[] { Vector3.zero, new Vector3(0, -0.4f, -0.05f), new Vector3(0, -0.8f, -0.03f), new Vector3(0, -0.9f, -0.02f) }, new[] { 0.03f, 0.02f, 0.02f, 0.05f }, 1f, 6);
            else if (k == Beast.Cat) Tube(b, new[] { Vector3.zero, new Vector3(0, 0.08f, -0.1f), new Vector3(0, 0.2f, -0.14f), new Vector3(0, 0.3f, -0.1f), new Vector3(0, 0.33f, -0.07f) }, new[] { 0.02f, 0.018f, 0.017f, 0.015f, 0.01f }, 1f, 6);
            else Tube(b, new[] { Vector3.zero, new Vector3(0, 0.11f, -0.12f), new Vector3(0, 0.19f, -0.18f) }, new[] { 0.035f, 0.03f, 0.015f }, 1f, 6);
            return b;
        }

        /// <summary>Boynun kafaya bağlandığı ense noktası (kafa grubu buraya konur).</summary>
        public static Vector3 NeckTop(Beast k) => k == Beast.Horse ? new Vector3(0, 1.88f, 1.02f) : k == Beast.Cow ? new Vector3(0, 1.28f, 1.12f) : k == Beast.Cat ? new Vector3(0, 0.34f, 0.24f) : new Vector3(0, 0.76f, 0.42f);

        /// <summary>Kafa (enseden burna): at uzun ve aşağı eğik, inek geniş alınlı ve boynuzlu, köpek kısa namlulu; kulaklar dahil.</summary>
        public static Mesh BeastHead(Beast k) => Cached("beast_head_" + k, () =>
        {
            var b = new Builder();
            if (k == Beast.Horse)
            {
                Tube(b, new[] { new Vector3(0, 0f, 0f), new Vector3(0, -0.06f, 0.14f), new Vector3(0, -0.2f, 0.34f), new Vector3(0, -0.34f, 0.5f), new Vector3(0, -0.4f, 0.56f) }, new[] { 0.13f, 0.14f, 0.11f, 0.085f, 0.06f }, 0.75f, 12);
                foreach (var x in new[] { -0.06f, 0.06f })
                    Tube(b, new[] { new Vector3(x, 0.02f, 0.02f), new Vector3(x * 1.3f, 0.12f, 0f), new Vector3(x * 1.4f, 0.2f, -0.01f) }, new[] { 0.03f, 0.025f, 0.004f }, 0.6f, 6);
            }
            else if (k == Beast.Cow)
            {
                Tube(b, new[] { new Vector3(0, 0f, 0f), new Vector3(0, -0.04f, 0.12f), new Vector3(0, -0.16f, 0.28f), new Vector3(0, -0.24f, 0.38f), new Vector3(0, -0.27f, 0.42f) }, new[] { 0.15f, 0.16f, 0.13f, 0.12f, 0.09f }, 0.85f, 12);
                foreach (var sd in new[] { -1f, 1f })
                {
                    Tube(b, new[] { new Vector3(sd * 0.1f, 0.05f, 0.05f), new Vector3(sd * 0.22f, 0.08f, 0.04f), new Vector3(sd * 0.28f, 0.17f, 0.07f) }, new[] { 0.035f, 0.025f, 0.006f }, 1f, 6);
                    Tube(b, new[] { new Vector3(sd * 0.12f, 0f, 0.06f), new Vector3(sd * 0.24f, -0.02f, 0.05f), new Vector3(sd * 0.28f, -0.03f, 0.05f) }, new[] { 0.04f, 0.04f, 0.01f }, 0.4f, 6);
                }
            }
            else if (k == Beast.Cat)
            {
                // yuvarlak kafa, kısa burun, üçgen kulaklar
                Tube(b, new[] { new Vector3(0, 0f, -0.03f), new Vector3(0, 0.005f, 0.02f), new Vector3(0, -0.005f, 0.06f), new Vector3(0, -0.015f, 0.085f), new Vector3(0, -0.018f, 0.095f) }, new[] { 0.045f, 0.055f, 0.045f, 0.025f, 0.012f }, 1.05f, 10);
                foreach (var x in new[] { -0.03f, 0.03f })
                    Tube(b, new[] { new Vector3(x, 0.035f, 0.0f), new Vector3(x * 1.2f, 0.06f, -0.005f), new Vector3(x * 1.25f, 0.085f, -0.01f) }, new[] { 0.016f, 0.012f, 0.002f }, 0.45f, 6);
            }
            else
            {
                Tube(b, new[] { new Vector3(0, 0f, -0.02f), new Vector3(0, 0f, 0.08f), new Vector3(0, -0.03f, 0.16f), new Vector3(0, -0.05f, 0.24f), new Vector3(0, -0.05f, 0.27f) }, new[] { 0.09f, 0.1f, 0.06f, 0.045f, 0.03f }, 0.9f, 10);
                foreach (var x in new[] { -0.05f, 0.05f })
                    Tube(b, new[] { new Vector3(x, 0.05f, 0f), new Vector3(x * 1.4f, 0.13f, -0.02f), new Vector3(x * 1.5f, 0.17f, -0.03f) }, new[] { 0.025f, 0.02f, 0.003f }, 0.4f, 6);
            }
            return b.Build();
        });


        public enum BirdKind { Chicken, Rooster, Pigeon }

        /// <summary>Kuş gövdesi (gövde, kafa, gaga, ibik, kuyruk, kanat kıvrımı); bacaklar ayrı (BirdLeg). Taban (0,0,0), ön +Z.</summary>
        public static Mesh Bird(BirdKind k) => Cached("bird_" + k, () =>
        {
            var b = new Builder();
            bool pig = k == BirdKind.Pigeon;
            float s = pig ? 0.62f : 1f;
            // gövde: öne eğik damla
            var body = LatheB(new[] { new Vector2(0f, -0.13f), new Vector2(0.07f, -0.11f), new Vector2(0.11f, -0.04f), new Vector2(0.115f, 0.03f), new Vector2(0.09f, 0.09f), new Vector2(0.05f, 0.13f), new Vector2(0f, 0.15f) }, 14, 0.85f, 1f);
            b.Add(body, Matrix4x4.TRS(new Vector3(0, 0.2f * s + 0.05f, 0), Quaternion.Euler(pig ? 72 : 62, 0, 0), Vector3.one * s));
            // boyun ve kafa
            Tube(b, new[] { new Vector3(0, 0.27f * s + 0.03f, 0.09f * s), new Vector3(0, 0.33f * s + 0.03f, 0.12f * s), new Vector3(0, 0.38f * s + 0.03f, 0.13f * s) }, new[] { 0.045f * s, 0.04f * s, 0.03f * s }, 0.9f, 8, false);
            b.Add(LatheB(new[] { new Vector2(0f, -0.04f), new Vector2(0.03f, -0.03f), new Vector2(0.038f, 0f), new Vector2(0.03f, 0.03f), new Vector2(0f, 0.04f) }, 10), Matrix4x4.TRS(new Vector3(0, 0.4f * s + 0.03f, 0.14f * s), Quaternion.identity, Vector3.one * s));
            // gaga
            Tube(b, new[] { new Vector3(0, 0.395f * s + 0.03f, 0.17f * s), new Vector3(0, 0.385f * s + 0.03f, 0.2f * s) }, new[] { 0.012f * s, 0.002f * s }, 0.8f, 6);
            if (!pig)
            {
                // ibik ve gerdan
                for (int i = 0; i < 4; i++)
                    b.Sheet(2, 2, (u, v) => new Vector3(0, 0.43f + 0.03f + v * (0.035f + (i % 2) * 0.015f), 0.11f + i * 0.015f + u * 0.014f), true);
                b.Sheet(2, 2, (u, v) => new Vector3(0, 0.37f + 0.03f - v * 0.03f, 0.17f + u * 0.01f), true);
                // kuyruk yelpazesi (horozda uzun, kıvrık)
                float tl = k == BirdKind.Rooster ? 0.26f : 0.12f;
                for (int f = -2; f <= 2; f++)
                    b.Sheet(2, 4, (u, v) => new Vector3(f * 0.018f + (u - 0.5f) * 0.03f, 0.27f + v * tl * 0.8f + (k == BirdKind.Rooster ? -v * v * 0.08f : 0f), -0.1f - v * tl * (0.5f + Mathf.Abs(f) * 0.08f)), true);
            }
            else
                b.Sheet(3, 3, (u, v) => new Vector3((u - 0.5f) * 0.05f, 0.14f + 0.03f - v * 0.015f, -0.08f - v * 0.07f), true);
            // kanat kıvrımı: gövdenin iki yanında hafif kabarık levha
            for (int sd = -1; sd <= 1; sd += 2)
                b.Sheet(4, 3, (u, v) => new Vector3(sd * (0.075f + Mathf.Sin(v * Mathf.PI) * 0.012f) * s, (0.21f + (1f - u) * 0.07f - v * 0.03f) * s + 0.05f, (0.06f - u * 0.18f) * s), true);
            return b.Build();
        });

        /// <summary>Kuş bacağı (kalça 0,0,0): ince inik, üç parmak.</summary>
        public static Mesh BirdLeg(BirdKind k) => Cached("bird_leg_" + k, () =>
        {
            var b = new Builder();
            float h = k == BirdKind.Pigeon ? 0.06f : 0.12f;
            Tube(b, new[] { Vector3.zero, new Vector3(0, -h * 0.5f, -0.005f), new Vector3(0, -h, 0.005f) }, new[] { 0.009f, 0.006f, 0.005f }, 1f, 6);
            for (int t = -1; t <= 1; t++)
                Tube(b, new[] { new Vector3(0, -h, 0.005f), new Vector3(t * 0.012f, -h - 0.002f, 0.03f) }, new[] { 0.004f, 0.002f }, 1f, 4);
            return b.Build();
        });

        /// <summary>
        /// Cesedin üstüne serilmiş keten örtü: altındaki bedenin biçimini alır (baş, omuz, göğüs, kalça, bacaklar, yukarı bakan ayak uçları),
        /// kenarları yere değer, kumaş kırışıklıkları ve yan sarkmaları vardır. Ölçü 1.3 x 2.3 m; baş +Z, ayak -Z, taban y=0.
        /// Mesh'in dönme noktası ayak ucundadır (z = -1.15): örtü buradan katlanarak kaldırılır.
        /// </summary>
        public static Mesh DrapedSheet() => Cached("draped_sheet", () =>
        {
            var b = new Builder();
            float Body(float x, float z)
            {
                // z: -1.15 (ayak) .. +1.15 (baş) ; beden yükseklik alanı (sırtüstü yatan adam)
                float h = 0f;
                h = Mathf.Max(h, Blob(x, z, 0f, 0.86f, 0.13f, 0.14f, 0.3f));        // baş
                h = Mathf.Max(h, Blob(x, z, 0f, 0.42f, 0.3f, 0.34f, 0.34f));        // göğüs ve göğüste kavuşmuş kollar
                h = Mathf.Max(h, Blob(x, z, 0f, 0.02f, 0.25f, 0.28f, 0.27f));       // karın, kalça
                foreach (var sx in new[] { -0.1f, 0.1f })
                {
                    h = Mathf.Max(h, Blob(x, z, sx, -0.42f, 0.11f, 0.46f, 0.2f));   // bacaklar
                    h = Mathf.Max(h, Blob(x, z, sx * 1.3f, -0.95f, 0.07f, 0.08f, 0.28f)); // ayak uçları
                    h = Mathf.Max(h, Blob(x, z, sx * 2.6f, 0.3f, 0.09f, 0.32f, 0.22f)); // dirsekler
                }
                return h;
            }
            const int nx = 26, nz = 44;
            float W = 1.5f, L = 2.3f;
            float[,] hh = new float[nx + 1, nz + 1];
            for (int j = 0; j <= nz; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float x = (i / (float)nx - 0.5f) * W, z = (j / (float)nz - 0.5f) * L;
                    // örtü bedenin üstünde biraz gergin durur: komşu yükseklikleri yumuşat (kumaşın köprü kurması)
                    float m = 0f;
                    for (int dz = -2; dz <= 2; dz++) for (int dx = -2; dx <= 2; dx++) m = Mathf.Max(m, Body(x + dx * 0.035f, z + dz * 0.035f) - (Mathf.Abs(dx) + Mathf.Abs(dz)) * 0.012f);
                    float fold = Mathf.Sin(x * 23f + z * 3f) * 0.006f + Mathf.Sin(z * 17f - x * 6f) * 0.005f;
                    float edge = Mathf.Min(Mathf.Min(i, nx - i), Mathf.Min(j, nz - j)) / 3f;
                    hh[i, j] = Mathf.Max(0.008f, m + fold) * Mathf.Clamp01(edge) + 0.008f;
                }
            for (int layer = 0; layer < 2; layer++)
                b.Sheet(nx, nz, (u, v) =>
                {
                    int i = Mathf.RoundToInt(u * nx), j = Mathf.RoundToInt(v * nz);
                    float x = (u - 0.5f) * W, z = (v - 0.5f) * L;
                    return new Vector3(x, hh[i, j] - layer * 0.004f, z + 1.15f);   // dönme noktası ayak ucunda: z ötelenir
                }, false);
            return b.Build();
        });

        static float Blob(float x, float z, float cx, float cz, float rx, float rz, float h)
        {
            float dx = (x - cx) / rx, dz = (z - cz) / rz;
            float d = dx * dx + dz * dz;
            return d >= 1f ? 0f : h * Mathf.Sqrt(1f - d);
        }

        // =================================================================
        //  Raf ürünleri
        // =================================================================
        /// <summary>Eczane / aktar şişesi (taban 0,0,0, boy 1): 0 yuvarlak gövdeli, 1 dört köşe omuzlu, 2 uzun boyunlu, 3 basık merhem kabı.</summary>
        public static Mesh Bottle(int v) => Cached("bottle_" + (v & 3), () =>
        {
            Vector2[] p;
            switch (v & 3)
            {
                case 0: p = new[] { new Vector2(0f, 0f), new Vector2(0.3f, 0f), new Vector2(0.42f, 0.12f), new Vector2(0.45f, 0.35f), new Vector2(0.36f, 0.55f), new Vector2(0.14f, 0.66f), new Vector2(0.12f, 0.86f), new Vector2(0.16f, 0.9f), new Vector2(0.15f, 0.95f), new Vector2(0f, 0.95f) }; break;
                case 1: p = new[] { new Vector2(0f, 0f), new Vector2(0.38f, 0f), new Vector2(0.4f, 0.04f), new Vector2(0.4f, 0.62f), new Vector2(0.3f, 0.72f), new Vector2(0.12f, 0.76f), new Vector2(0.12f, 0.9f), new Vector2(0.15f, 0.93f), new Vector2(0f, 0.95f) }; break;
                case 2: p = new[] { new Vector2(0f, 0f), new Vector2(0.3f, 0f), new Vector2(0.33f, 0.08f), new Vector2(0.33f, 0.45f), new Vector2(0.22f, 0.55f), new Vector2(0.09f, 0.62f), new Vector2(0.08f, 0.94f), new Vector2(0.11f, 0.97f), new Vector2(0f, 1f) }; break;
                default: p = new[] { new Vector2(0f, 0f), new Vector2(0.48f, 0f), new Vector2(0.5f, 0.05f), new Vector2(0.5f, 0.42f), new Vector2(0.52f, 0.45f), new Vector2(0.52f, 0.55f), new Vector2(0f, 0.57f) }; break;
            }
            return LatheB(p, (v & 3) == 1 ? 4 : 14, (v & 3) == 1 ? 1.25f : 1f, (v & 3) == 1 ? 1.25f : 1f).Build();
        });

        /// <summary>Kavanoz: omuzlu cam gövde, geniş ağız (taban 0,0,0, boy 1).</summary>
        public static Mesh Jar(int v) => Cached("jar_" + (v & 1), () =>
            LatheB((v & 1) == 0
                ? new[] { new Vector2(0f, 0f), new Vector2(0.42f, 0f), new Vector2(0.46f, 0.06f), new Vector2(0.46f, 0.72f), new Vector2(0.38f, 0.82f), new Vector2(0.34f, 0.86f), new Vector2(0.36f, 0.9f), new Vector2(0f, 0.9f) }
                : new[] { new Vector2(0f, 0f), new Vector2(0.36f, 0f), new Vector2(0.48f, 0.3f), new Vector2(0.46f, 0.62f), new Vector2(0.3f, 0.82f), new Vector2(0.32f, 0.9f), new Vector2(0f, 0.9f) }, 16).Build());

        /// <summary>Çizme (sol / sağ aynı): konç, topuk, burun. Taban (0,0,0), burun +Z, boy ~0.3.</summary>
        public static Mesh Boot() => Cached("boot", () =>
        {
            var b = new Builder();
            Tube(b, new[] { new Vector3(0, 0.3f, -0.02f), new Vector3(0, 0.2f, -0.025f), new Vector3(0, 0.08f, -0.02f), new Vector3(0, 0.045f, 0.03f), new Vector3(0, 0.04f, 0.12f), new Vector3(0, 0.035f, 0.17f) },
                new[] { 0.048f, 0.044f, 0.046f, 0.045f, 0.04f, 0.028f }, 0.85f, 12);
            b.Add(LatheB(new[] { new Vector2(0f, 0f), new Vector2(0.035f, 0f), new Vector2(0.035f, 0.03f), new Vector2(0f, 0.03f) }, 8), Matrix4x4.Translate(new Vector3(0, 0, -0.03f)));
            return b.Build();
        });

        /// <summary>Ağzı açık, kenarı dışa kıvrılmış çuval (taban 0,0,0, boy ~0.62); içerik ayrı mesh (SackFill).</summary>
        public static Mesh OpenSack(int v) => Cached("opensack_" + (v & 3), () =>
            LatheB(new[] { new Vector2(0f, 0f), new Vector2(0.26f, 0.01f), new Vector2(0.31f, 0.08f), new Vector2(0.3f, 0.32f), new Vector2(0.27f, 0.5f), new Vector2(0.3f, 0.56f), new Vector2(0.34f, 0.58f), new Vector2(0.33f, 0.52f), new Vector2(0.3f, 0.5f) }, 18, 1f, 0.9f,
                (k, i) => (Hash(k + v * 5, i) - 0.5f) * 0.1f).Build());

        /// <summary>Çuvalın ağzındaki tümsek içerik (bulgur, fasulye, kahve, un): üstü hafif kubbeli, taneli.</summary>
        public static Mesh SackFill() => Cached("sackfill", () =>
            LatheB(new[] { new Vector2(0.29f, 0.47f), new Vector2(0.24f, 0.52f), new Vector2(0.14f, 0.555f), new Vector2(0f, 0.565f) }, 18, 1f, 0.9f, (k, i) => (Hash(k, i * 3) - 0.5f) * 0.06f).Build());

        // =================================================================
        //  Koşum ve şapka
        // =================================================================
        /// <summary>Halka (at hamudu, can simidi, kangal ip). R ana yarıçap, r boru yarıçapı.</summary>
        public static Mesh Torus(float R, float r, float sy = 1f) => Cached($"torus_{R:0.00}_{r:0.00}_{sy:0.0}", () =>
        {
            var b = new Builder();
            var rings = new List<Vector3[]>();
            const int seg = 24, sides = 10;
            for (int k = 0; k <= seg; k++)
            {
                float a = k / (float)seg * Mathf.PI * 2f;
                var c = new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R * sy, 0);
                var outv = new Vector3(Mathf.Cos(a), Mathf.Sin(a) * sy, 0).normalized;
                var ring = new Vector3[sides];
                for (int i = 0; i < sides; i++) { float t = i / (float)sides * Mathf.PI * 2f; ring[i] = c + outv * Mathf.Cos(t) * r + Vector3.forward * Mathf.Sin(t) * r; }
                rings.Add(ring);
            }
            b.Loft(rings, true);
            return b.Build();
        });

        /// <summary>Eyer: önde kaş, arkada kaşık, iki yanda sarkan üzengi kayışları. Oturak üstü (0,0,0) civarı, ön +Z.</summary>
        public static Mesh Saddle() => Cached("saddle", () =>
        {
            var b = new Builder();
            // oturak: eğer yüzeyi (önde ve arkada yükselir, yanlarda aşağı iner), kalınlık için iki kat
            for (int layer = 0; layer < 2; layer++)
            {
                float off = layer * -0.04f;
                b.Sheet(10, 10, (u, v) =>
                {
                    float x = (u - 0.5f) * 0.56f, z = (v - 0.5f) * 0.62f;
                    float y = (z * z) * 1.4f - (x * x) * 2.2f + (v > 0.85f ? (v - 0.85f) * 0.9f : 0f) + (v < 0.12f ? (0.12f - v) * 1.2f : 0f) + off;
                    return new Vector3(x, y, z);
                }, layer == 1);
            }
            // yan kanatlar (sarkan deri)
            for (int s = -1; s <= 1; s += 2)
                b.Sheet(3, 4, (u, v) => new Vector3(s * (0.27f + v * 0.04f), -0.12f - v * 0.3f, (u - 0.5f) * 0.42f));
            return b.Build();
        });

        /// <summary>Fötr şapka tepesi: yanları içe dönük, tepesi ortadan kırık, önde iki parmak çukuru. Taban (0,0,0), ön -Z.</summary>
        public static Mesh FedoraCrown() => Cached("fedora_crown", () =>
        {
            var b = new Builder();
            const int n = 24;
            var rings = new List<Vector3[]>();
            float[] hs = { 0f, 0.03f, 0.07f, 0.1f, 0.115f, 0.12f };
            float[] rs = { 0.105f, 0.104f, 0.1f, 0.092f, 0.075f, 0.0f };
            for (int k = 0; k < hs.Length; k++)
            {
                var ring = new Vector3[n];
                for (int i = 0; i < n; i++)
                {
                    float a = i / (float)n * Mathf.PI * 2f;
                    float x = Mathf.Sin(a), z = -Mathf.Cos(a);
                    float r = rs[k];
                    float y = hs[k];
                    // ortadan kırık tepe: tepe halkaları ön-arka çizgisinde içe göçer
                    if (k >= 3) y -= Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 0.5f + Mathf.PI * 0.5f)), 6f) * 0.0f + (1f - Mathf.Abs(x)) * (k == 5 ? 0.025f : 0.012f);
                    // önde parmak çukurları
                    if (k >= 2 && k <= 4 && z < -0.6f) r *= 1f - (1f - Mathf.Abs(Mathf.Abs(x) - 0.35f) * 3f) * 0.12f * (Mathf.Abs(x) < 0.7f ? 1f : 0f);
                    ring[i] = new Vector3(x * r * 1.08f, y, z * r * 1.18f);
                }
                rings.Add(ring);
            }
            b.Loft(rings, true, false, false);
            // tepe kapağı
            var top = rings[rings.Count - 2];
            b.Cap(top, false);
            return b.Build();
        });

        /// <summary>Şapka siperi: düz ya da kenarı kalkık (fötr: önde aşağı, arkada yukarı). İç yarıçap ri, dış ro.</summary>
        public static Mesh Brim(float ri, float ro, float snap = 0.02f) => Cached($"brim_{ri:0.000}_{ro:0.000}_{snap:0.000}", () =>
        {
            var b = new Builder();
            const int n = 28;
            for (int layer = 0; layer < 2; layer++)
                b.Sheet(n, 2, (u, v) =>
                {
                    float a = u * Mathf.PI * 2f;
                    float x = Mathf.Sin(a), z = -Mathf.Cos(a);
                    float r = Mathf.Lerp(ri, ro, v);
                    float y = v * v * (z > 0 ? snap : -snap * 0.7f) * (1f + Mathf.Abs(x) * 0.6f) + layer * 0.006f;
                    return new Vector3(x * r * 1.08f, y, z * r * 1.18f);
                }, false);
            // alt yüz için ikinci katman ters
            var m = b.Build();
            var tris = m.triangles; var t2 = new int[tris.Length * 2]; tris.CopyTo(t2, 0);
            for (int i = 0; i < tris.Length; i += 3) { t2[tris.Length + i] = tris[i]; t2[tris.Length + i + 1] = tris[i + 2]; t2[tris.Length + i + 2] = tris[i + 1]; }
            m.triangles = t2; m.RecalculateNormals(); SafeNormals(m); m.RecalculateTangents();
            return m;
        });

        /// <summary>Melon (bowler) tepesi: yuvarlak kubbe. Taban (0,0,0).</summary>
        public static Mesh BowlerCrown() => Cached("bowler_crown", () =>
        {
            var prof = new Vector2[9];
            for (int i = 0; i < 9; i++) { float a = i / 8f * Mathf.PI * 0.5f; prof[i] = new Vector2(Mathf.Cos(a) * 0.1f, Mathf.Sin(a) * 0.115f); }
            prof[8] = new Vector2(0f, 0.115f);
            return LatheB(prof, 24, 1.08f, 1.18f).Build();
        });

        /// <summary>Kasket: yumuşak, öne yatık tepe ve kısa siper. Taban (0,0,0), ön -Z.</summary>
        public static Mesh FlatCap() => Cached("flat_cap", () =>
        {
            var b = new Builder();
            b.Sheet(16, 10, (u, v) =>
            {
                float a = u * Mathf.PI * 2f;
                float x = Mathf.Sin(a), z = -Mathf.Cos(a);
                float r = 0.112f * (1f - v * v * 0.98f);
                float y = Mathf.Sin(v * Mathf.PI * 0.5f) * 0.07f - (z < 0 ? -z * v * 0.03f : 0f);
                return new Vector3(x * r * 1.1f, y, z * r * 1.25f - v * 0.03f);
            }, false);
            b.Sheet(8, 2, (u, v) =>
            {
                float a = (u - 0.5f) * Mathf.PI * 0.8f;
                float r = 0.11f + v * 0.06f;
                return new Vector3(Mathf.Sin(a) * r, -0.005f - v * 0.02f, -Mathf.Cos(a) * r * 1.2f);
            });
            return b.Build();
        });
    }
}
