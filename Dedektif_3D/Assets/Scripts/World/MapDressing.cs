using System.Collections.Generic;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Web haritalarındaki ayrıntılar: kuru taş duvar, ahşap çit, ambar silosu, direkli fener, kafes telgraf kulesi ve teller,
    /// tarla sıraları, hurda yığını, çamaşır ipi, köpek, saman, kütük ve taş yığınları, çamur birikintisi, kaya bantları.
    /// Bütün konumlar dünya koordinatıdır (kasaba kökü sıfırdadır) ve araziye oturur.
    /// </summary>
    public static class MapDressing
    {
        static Material Iron => M.Get("iron", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.7f);
        static float H(float x, float z) => TownTerrain.Current != null ? TownTerrain.Current.Height(x, z) : 0f;
        static Vector3 On(Vector3 p, float up = 0f) { p.y = H(p.x, p.z) + up; return p; }

        /// <summary>İki nokta arasına kiriş/tel gibi uzanan kutu.</summary>
        public static GameObject Beam(string name, Transform parent, Vector3 a, Vector3 b, float w, float h, Material mat, bool collider = false)
        {
            var d = b - a;
            var go = Box(name, parent, (a + b) / 2f, new Vector3(w, h, d.magnitude), mat, null, collider);
            if (d.sqrMagnitude > 1e-5f) go.transform.rotation = Quaternion.LookRotation(d.normalized);
            return go;
        }

        // ------------------------------------------------------------------ duvar ve çit
        /// <summary>Kuru taş duvar: çarpışmalı alt gövde, üstünde düzensiz taşlar.</summary>
        public static void StoneWall(Transform parent, IList<Vector3> pts, float height = 0.95f, float width = 0.75f)
        {
            var g = Group("TaşDuvar", parent, Vector3.zero).transform;
            var mat = M.Get("drystone", new Color(0.21f, 0.22f, 0.21f), 0.12f, 0f, M.NoiseTexture);
            var mat2 = M.Get("drystone2", new Color(0.27f, 0.27f, 0.25f), 0.12f, 0f, M.NoiseTexture);
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                var a = pts[i]; var b = pts[i + 1];
                float len = Vector3.Distance(new Vector3(a.x, 0, a.z), new Vector3(b.x, 0, b.z));
                int steps = Mathf.Max(1, Mathf.RoundToInt(len / 2.4f));
                for (int s = 0; s < steps; s++)
                {
                    var p = On(Vector3.Lerp(a, b, s / (float)steps));
                    var q = On(Vector3.Lerp(a, b, (s + 1) / (float)steps));
                    Beam("Gövde", g, p + Vector3.up * height * 0.42f, q + Vector3.up * height * 0.42f, width, height * 0.84f, mat, true);
                    int n = Mathf.RoundToInt(Vector3.Distance(p, q) / 0.62f);
                    for (int k = 0; k < n; k++)
                    {
                        var c = Vector3.Lerp(p, q, (k + Random.value) / n);
                        float sz = Random.Range(0.3f, 0.56f);
                        Box("Taş", g, c + new Vector3(Random.Range(-0.14f, 0.14f), height * Random.Range(0.72f, 1.02f), Random.Range(-0.14f, 0.14f)),
                            new Vector3(sz * Random.Range(1f, 1.6f), sz * Random.Range(0.55f, 0.85f), sz), Random.value > 0.5f ? mat : mat2,
                            new Vector3(Random.Range(-14f, 14f), Random.Range(0f, 180f), Random.Range(-14f, 14f)), false);
                    }
                }
            }
        }

        /// <summary>Direkli iki kuşaklı ahşap çit; arazinin eğimini izler.</summary>
        public static void RailFence(Transform parent, IList<Vector3> pts, float height = 1.15f, float gap = 2.3f, bool solid = true)
        {
            var g = Group("Çit", parent, Vector3.zero).transform;
            var wood = M.Wood(new Color(0.2f, 0.15f, 0.1f));
            var wood2 = M.Wood(new Color(0.26f, 0.2f, 0.14f));
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                float len = Vector3.Distance(new Vector3(pts[i].x, 0, pts[i].z), new Vector3(pts[i + 1].x, 0, pts[i + 1].z));
                int n = Mathf.Max(1, Mathf.RoundToInt(len / gap));
                for (int k = 0; k < n; k++)
                {
                    var a = On(Vector3.Lerp(pts[i], pts[i + 1], k / (float)n));
                    var b = On(Vector3.Lerp(pts[i], pts[i + 1], (k + 1) / (float)n));
                    Box("Direk", g, a + Vector3.up * height * 0.5f, new Vector3(0.14f, height, 0.14f), wood, new Vector3(Random.Range(-4f, 4f), Random.Range(0f, 90f), Random.Range(-4f, 4f)), false);
                    Beam("KuşakÜst", g, a + Vector3.up * height * 0.84f, b + Vector3.up * height * (0.84f + Random.Range(-0.03f, 0.03f)), 0.07f, 0.1f, wood2, solid);
                    Beam("KuşakAlt", g, a + Vector3.up * height * 0.46f, b + Vector3.up * height * (0.46f + Random.Range(-0.05f, 0.05f)), 0.07f, 0.1f, wood2);
                }
                if (i + 2 == pts.Count) Box("Direk", g, On(pts[i + 1]) + Vector3.up * height * 0.5f, new Vector3(0.14f, height, 0.14f), wood, null, false);
            }
        }

        // ------------------------------------------------------------------ çatı
        /// <summary>Beşik çatının üstüne ahşap padavra sıraları: kuşbakışı haritadaki çizgili çatı dokusu.</summary>
        public static void ShingleRows(Transform t, Vector3 baseCenter, float width, float depth, float height, Color col, int rows = 7)
        {
            float half = depth / 2f;
            float L = Mathf.Sqrt(half * half + height * height);
            float ang = Mathf.Atan2(height, half) * Mathf.Rad2Deg;
            float sin = height / L, cos = half / L;
            var a = M.Get("shingle_" + ColorUtility.ToHtmlStringRGB(col), col * 0.78f, 0.22f, 0f, M.WoodTexture);
            var b = M.Get("shingle_" + ColorUtility.ToHtmlStringRGB(col) + "b", col * 1.2f, 0.22f, 0f, M.WoodTexture);
            foreach (var side in new[] { -1f, 1f })
                for (int i = 0; i < rows; i++)
                {
                    float k = (i + 0.5f) / rows;
                    var n = new Vector3(0, cos, side * sin) * 0.045f;
                    var p = baseCenter + new Vector3(0, height * k, side * half * (1f - k)) + n;
                    Box("Padavra", t, p, new Vector3(width + Random.Range(-0.05f, 0.05f), 0.055f, L / rows * 0.92f), i % 2 == 0 ? a : b, new Vector3(side * ang, 0, 0), false);
                }
        }

        // ------------------------------------------------------------------ çiftlik
        public static void Silo(Transform parent, Vector3 pos, float height = 8.5f, float radius = 2.6f)
        {
            var g = Group("Silo", parent, On(pos)).transform;
            var mat = M.Get("silo_dark", new Color(0.27f, 0.29f, 0.3f), 0.35f, 0.3f);
            Cyl("Gövde", g, new Vector3(0, height / 2f, 0), new Vector3(radius, height / 2f, radius), mat);
            Sphere("Kubbe", g, new Vector3(0, height, 0), new Vector3(radius, radius * 0.7f, radius), mat);
            for (int i = 0; i < 5; i++) Cyl("Çember", g, new Vector3(0, 1f + i * (height - 1.6f) / 4f, 0), new Vector3(radius + 0.05f, 0.05f, radius + 0.05f), Iron, null, false);
        }

        public static void Shed(Transform parent, Vector3 pos, float yaw, Vector3 size, bool lit = false)
        {
            var g = Group("Sundurma", parent, On(pos), yaw).transform;
            var wall = M.Wood(new Color(0.16f, 0.13f, 0.1f));
            var roofCol = new Color(0.16f, 0.16f, 0.17f);
            Box("Gövde", g, new Vector3(0, size.y / 2f, 0), size, wall, null, true, 0.5f);
            Box("Temel", g, new Vector3(0, -0.8f, 0), new Vector3(size.x + 0.2f, 2f, size.z + 0.2f), wall, null, false);
            float h = size.x * 0.32f;
            Prism("Çatı", g, new Vector3(0, size.y, 0), new Vector3(size.z + 0.5f, h, size.x + 0.5f), M.RoofTiles(roofCol), 90f, 0.7f);
            ShingleRows(g, new Vector3(0, size.y, 0), size.x + 0.5f, size.z + 0.5f, h, roofCol, 4);
            Box("Kapı", g, new Vector3(0, size.y * 0.42f, -size.z / 2f - 0.03f), new Vector3(size.x * 0.34f, size.y * 0.84f, 0.05f), M.Get("barn_dark", new Color(0.06f, 0.05f, 0.045f)), null, false);
            if (lit) Box("Cam", g, new Vector3(size.x * 0.33f, size.y * 0.6f, -size.z / 2f - 0.03f), new Vector3(0.55f, 0.6f, 0.04f), M.WarmWindow, null, false);
        }

        /// <summary>Sürülmüş tarla: toprak sırtları ve aralarında filiz sıraları.</summary>
        public static void Field(Transform parent, Vector3 center, float yaw, float width, float depth, float spacing, Color plant)
        {
            var g = Group("Tarla", parent, On(center), yaw).transform;
            var dirt = M.Get("field_ridge", new Color(0.1f, 0.082f, 0.065f), 0.3f, 0f, M.NoiseTexture);
            var green = M.Get("field_plant_" + ColorUtility.ToHtmlStringRGB(plant), plant, 0.1f, 0f, M.NoiseTexture);
            int n = Mathf.RoundToInt(depth / spacing);
            for (int i = 0; i <= n; i++)
            {
                float z = -depth / 2f + i * spacing;
                Box("Sırt", g, new Vector3(0, 0.1f, z), new Vector3(width, 0.2f, spacing * 0.5f), dirt, null, false);
                Box("Filiz", g, new Vector3(0, 0.27f, z), new Vector3(width - 0.4f, 0.16f, spacing * 0.2f), green, null, false);
            }
        }

        // ------------------------------------------------------------------ ışık
        /// <summary>Ahşap direkten sarkan gaz feneri (Gölgeşehir ve Sisören haritalarındaki sokak lambası).</summary>
        public static void LanternPost(Transform parent, Vector3 pos, float yaw, Color glow, float intensity = 7f, float range = 12f)
        {
            var g = Group("DirekFeneri", parent, On(pos), yaw).transform;
            var wood = M.Wood(new Color(0.17f, 0.12f, 0.08f));
            Box("Direk", g, new Vector3(0, 1.95f, 0), new Vector3(0.17f, 3.9f, 0.17f), wood);
            Box("Kol", g, new Vector3(0, 3.55f, -0.42f), new Vector3(0.09f, 0.09f, 0.95f), wood, null, false);
            Beam("Payanda", g, new Vector3(0, 3.0f, -0.05f), new Vector3(0, 3.55f, -0.65f), 0.06f, 0.06f, wood);
            Box("Halka", g, new Vector3(0, 3.35f, -0.82f), new Vector3(0.03f, 0.32f, 0.03f), Iron, null, false);
            string key = glow.g > glow.r * 1.05f ? "lantern_green" : "lantern_rural";
            Box("Fener", g, new Vector3(0, 3.02f, -0.82f), new Vector3(0.23f, 0.34f, 0.23f), M.Emissive(key, glow, 3.4f), null, false);
            Prism("FenerŞapka", g, new Vector3(0, 3.2f, -0.82f), new Vector3(0.3f, 0.14f, 0.3f), Iron);
            var l = PointLight("FenerIşığı", g, new Vector3(0, 2.9f, -0.82f), glow, intensity, range);
            g.gameObject.AddComponent<LightFlicker>().Init(l, 0.08f);
        }

        // ------------------------------------------------------------------ telgraf
        /// <summary>Kafes telgraf kulesi: dört ayak, kuşaklar, çaprazlar, tepede ikaz lambası.</summary>
        public static Vector3 LatticeTower(Transform parent, Vector3 pos, float height = 14f, float baseW = 2.3f)
        {
            var g = Group("TelgrafKulesi", parent, On(pos, -0.2f)).transform;
            var iron = M.Get("tower_iron", new Color(0.09f, 0.09f, 0.1f), 0.4f, 0.6f);
            float topW = baseW * 0.16f;
            Vector3 P(int c, float y)
            {
                float w = Mathf.Lerp(baseW, topW, y / height) / 2f;
                return new Vector3(c == 0 || c == 3 ? -w : w, y, c < 2 ? -w : w);
            }
            for (int c = 0; c < 4; c++) Beam("Ayak", g, P(c, 0), P(c, height), 0.13f, 0.13f, iron, c == 0);
            int bands = Mathf.RoundToInt(height / 1.7f);
            for (int i = 1; i <= bands; i++)
            {
                float y0 = height * (i - 1) / bands, y1 = height * i / bands;
                for (int c = 0; c < 4; c++)
                {
                    Beam("Kuşak", g, P(c, y1), P((c + 1) % 4, y1), 0.06f, 0.06f, iron);
                    Beam("Çapraz", g, P(c, y0), P((c + 1) % 4, y1), 0.045f, 0.045f, iron);
                }
            }
            Box("Kol", g, new Vector3(0, height - 0.5f, 0), new Vector3(2.6f, 0.08f, 0.08f), iron, null, false);
            Sphere("İkaz", g, new Vector3(0, height + 0.15f, 0), Vector3.one * 0.3f, M.Emissive("beacon_red", new Color(1f, 0.1f, 0.1f), 4f));
            PointLight("İkazIşığı", g, new Vector3(0, height + 0.15f, 0), new Color(1f, 0.15f, 0.1f), 2f, 8f).gameObject.AddComponent<Blinker>();
            return g.position + Vector3.up * (height - 0.5f);
        }

        /// <summary>Ahşap telgraf direği; tel bağlanacak üst nokta döner.</summary>
        public static Vector3 WoodPole(Transform parent, Vector3 pos, float height = 7.2f, float tilt = 0f)
        {
            var g = Group("TelgrafDireği", parent, On(pos, -0.2f), Random.Range(-15f, 15f)).transform;
            var wood = M.Wood(new Color(0.18f, 0.13f, 0.09f));
            Cyl("Direk", g, new Vector3(0, height / 2f, 0), new Vector3(0.2f, height / 2f, 0.2f), wood, new Vector3(0, 0, tilt));
            foreach (var y in new[] { height - 0.35f, height - 1f })
            {
                Box("Travers", g, new Vector3(0, y, 0), new Vector3(1.7f, 0.1f, 0.1f), wood, null, false);
                foreach (var x in new[] { -0.75f, 0.75f }) Cyl("Yalıtkan", g, new Vector3(x, y + 0.1f, 0), new Vector3(0.09f, 0.08f, 0.09f), M.Get("porcelain", new Color(0.5f, 0.5f, 0.46f), 0.7f), null, false);
            }
            return g.position + Vector3.up * (height - 0.35f);
        }

        /// <summary>İki nokta arasında sarkan tel.</summary>
        public static void Wire(Transform parent, Vector3 a, Vector3 b, float sag = 0.8f, int segments = 7)
        {
            var mat = M.Get("wire", new Color(0.03f, 0.03f, 0.035f), 0.3f);
            Vector3 Q(float t) => Vector3.Lerp(a, b, t) + Vector3.down * sag * 4f * t * (1f - t);
            for (int i = 0; i < segments; i++) Beam("Tel", parent, Q(i / (float)segments), Q((i + 1) / (float)segments), 0.03f, 0.03f, mat);
        }

        // ------------------------------------------------------------------ hayat
        public static void Dog(Transform parent, Vector3 pos, float yaw, Color coat)
        {
            var g = Group("Köpek", parent, On(pos), yaw).transform;
            var mat = M.Get("dog_" + ColorUtility.ToHtmlStringRGB(coat), coat, 0.2f);
            var dark = M.Get("dog_dark", new Color(0.04f, 0.035f, 0.03f), 0.2f);
            // Sokak köpeği: ince gövde, derin göğüs, eklemli bacaklar, kalkık kuyruk; kafa ayrı (koklar, başını çevirir)
            ProcMesh.Place("Gövde", g, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BeastBody(ProcMesh.Beast.Dog), mat);
            var head = Group("Baş", g, ProcMesh.NeckTop(ProcMesh.Beast.Dog)).transform;
            ProcMesh.Place("Kafa", head, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BeastHead(ProcMesh.Beast.Dog), mat);
            Box("BurunUcu", head, new Vector3(0, -0.045f, 0.27f), new Vector3(0.035f, 0.03f, 0.02f), dark, null, false);
            g.gameObject.AddComponent<AnimalIdle>().head = head;
        }

        public static void HayBale(Transform parent, Vector3 pos, float yaw, float scale = 1f)
        {
            var mat = M.Get("hay", new Color(0.36f, 0.3f, 0.16f), 0.1f, 0f, M.NoiseTexture);
            var g = Group("Saman", parent, On(pos), yaw).transform;
            Cyl("Balya", g, new Vector3(0, 0.62f * scale, 0), new Vector3(1.25f * scale, 0.7f * scale, 1.25f * scale), mat, new Vector3(0, 0, 90));
        }

        public static void Haystack(Transform parent, Vector3 pos, float scale = 1f)
        {
            var mat = M.Get("hay", new Color(0.36f, 0.3f, 0.16f), 0.1f, 0f, M.NoiseTexture);
            var g = Group("Tınaz", parent, On(pos), Random.Range(0f, 360f)).transform;
            var st = ProcMesh.Place("Tınaz", g, Vector3.zero, Vector3.zero, Vector3.one * scale, ProcMesh.Lathe("tinaz", new[] { new Vector2(0f, 0f), new Vector2(1.5f, 0f), new Vector2(1.6f, 0.6f), new Vector2(1.45f, 1.3f), new Vector2(1.0f, 2.0f), new Vector2(0.4f, 2.5f), new Vector2(0.08f, 2.75f), new Vector2(0f, 2.8f) }, 18), mat);
            Cyl("TınazSırığı", g, new Vector3(0, 2.9f * scale, 0), new Vector3(0.06f, 0.4f, 0.06f) * scale, M.Wood(new Color(0.3f, 0.22f, 0.13f)), null, false);
            var stc = st.AddComponent<CapsuleCollider>(); stc.radius = 1.5f; stc.height = 2.8f; stc.center = new Vector3(0, 1.4f, 0);
        }

        public static void LogPile(Transform parent, Vector3 pos, float yaw, int rows = 3, int width = 5, float len = 2.8f)
        {
            var g = Group("KütükYığını", parent, On(pos), yaw).transform;
            var bark = M.Bark(new Color(0.2f, 0.15f, 0.1f));
            Box("Çarpışma", g, new Vector3(0, rows * 0.2f, 0), new Vector3(len, rows * 0.4f, width * 0.42f), bark).GetComponent<Renderer>().enabled = false;
            for (int r = 0; r < rows; r++)
                for (int i = 0; i < width - r; i++)
                    Cyl("Kütük", g, new Vector3(Random.Range(-0.1f, 0.1f), 0.22f + r * 0.37f, (i - (width - r - 1) / 2f) * 0.42f), new Vector3(0.42f, len / 2f, 0.42f), bark, new Vector3(0, 0, 90), false);
        }

        public static void RockPile(Transform parent, Vector3 pos, int count, float size)
        {
            var mat = M.Get("field_rock", new Color(0.22f, 0.23f, 0.22f), 0.14f, 0f, M.NoiseTexture);
            for (int i = 0; i < count; i++)
            {
                float s = size * Random.Range(0.5f, 1.15f);
                var p = pos + new Vector3(Random.Range(-size, size) * 1.4f, 0, Random.Range(-size, size) * 1.2f);
                var r = TownTerrain.Rock("Taş", parent, On(p, s * 0.18f), new Vector3(s * 1.3f, s * 0.8f, s), mat, i, s > 1.2f);
                r.transform.localRotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f));
            }
        }

        /// <summary>Çamur birikintisi: birbirine binen düzensiz su tabakaları.</summary>
        public static void MudPuddle(Transform parent, Vector3 pos, float size)
        {
            var water = M.PuddleWater;
            int n = Random.Range(2, 5);
            for (int i = 0; i < n; i++)
            {
                var p = pos + new Vector3(Random.Range(-size, size) * 0.55f, 0, Random.Range(-size, size) * 0.38f);
                float s = size * Random.Range(0.55f, 1.05f);
                Cyl("Su", parent, On(p, 0.05f), new Vector3(s, 0.004f, s * Random.Range(0.45f, 0.75f)), water, new Vector3(0, Random.Range(0f, 180f), 0), false);
            }
        }

        /// <summary>Çamaşır ipi ve üzerinde sallanan giysiler.</summary>
        public static void Laundry(Transform parent, Vector3 a, Vector3 b, float height = 2.1f)
        {
            var g = Group("Çamaşır", parent, Vector3.zero).transform;
            var wood = M.Wood(new Color(0.2f, 0.15f, 0.1f));
            a = On(a); b = On(b);
            Box("Direk", g, a + Vector3.up * height / 2f, new Vector3(0.1f, height, 0.1f), wood, null, false);
            Box("Direk", g, b + Vector3.up * height / 2f, new Vector3(0.1f, height, 0.1f), wood, null, false);
            Wire(g, a + Vector3.up * height, b + Vector3.up * height, 0.14f, 5);
            var cloth = new[] { new Color(0.45f, 0.43f, 0.38f), new Color(0.3f, 0.32f, 0.36f), new Color(0.4f, 0.26f, 0.22f), new Color(0.5f, 0.48f, 0.42f) };
            int n = Mathf.Max(2, Mathf.RoundToInt(Vector3.Distance(a, b) / 0.9f));
            for (int i = 1; i < n; i++)
            {
                var p = Vector3.Lerp(a, b, i / (float)n) + Vector3.up * (height - 0.42f);
                float yaw = Mathf.Atan2((b - a).x, (b - a).z) * Mathf.Rad2Deg + 90f;
                Box("Giysi", g, p, new Vector3(0.62f, Random.Range(0.55f, 0.85f), 0.03f), M.Get("laundry_map" + i % 4, cloth[i % 4], 0.1f), new Vector3(0, yaw, Random.Range(-3f, 3f)), false);
            }
        }

        /// <summary>Hurda yığını: çember ve tekerlekler, paslı saçlar, kırık fıçılar, tenekeler. Ortası çarpışmalı.</summary>
        public static void JunkPile(Transform parent, Vector3 center, float radius, int count)
        {
            var g = Group("HurdaYığını", parent, On(center)).transform;
            var rust = M.Get("rust", new Color(0.3f, 0.17f, 0.1f), 0.28f, 0.5f);
            var rust2 = M.Get("rust2", new Color(0.2f, 0.15f, 0.12f), 0.3f, 0.6f);
            var wood = M.Wood(new Color(0.22f, 0.15f, 0.1f));
            var block = new GameObject("YığınEngeli"); block.transform.SetParent(g, false); block.transform.localPosition = new Vector3(0, 0.6f, 0);
            block.AddComponent<SphereCollider>().radius = radius * 0.6f;
            for (int i = 0; i < count; i++)
            {
                float a = Random.value * Mathf.PI * 2f, r = Mathf.Sqrt(Random.value) * radius;
                float y = Mathf.Max(0.08f, (1f - r / radius) * 1.15f + Random.Range(-0.1f, 0.2f));
                var p = new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r * 0.8f);
                var e = new Vector3(Random.Range(-55f, 55f), Random.Range(0f, 360f), Random.Range(-55f, 55f));
                switch (i % 5)
                {
                    case 0:
                    {
                        // Tahta tekerlek: jant ve ispitler
                        var w = Group("Tekerlek", g, p).transform;
                        w.localRotation = Quaternion.Euler(e);
                        float d = Random.Range(0.8f, 1.25f);
                        Cyl("Jant", w, Vector3.zero, new Vector3(d, 0.04f, d), rust2, null, false);
                        Cyl("Göbek", w, Vector3.up * 0.05f, new Vector3(d * 0.86f, 0.03f, d * 0.86f), wood, null, false);
                        break;
                    }
                    case 1:
                        Box("Saç", g, p, new Vector3(Random.Range(0.5f, 1.4f), 0.05f, Random.Range(0.4f, 1f)), rust, e, false);
                        break;
                    case 2:
                        Cyl("Fıçı", g, p, new Vector3(0.5f, 0.42f, 0.5f), rust2, e, false);
                        break;
                    case 3:
                        Box("Kutu", g, p, new Vector3(Random.Range(0.3f, 0.8f), Random.Range(0.25f, 0.55f), Random.Range(0.3f, 0.7f)), Random.value > 0.5f ? rust : wood, e, false);
                        break;
                    default:
                        Box("Demir", g, p, new Vector3(0.09f, 0.09f, Random.Range(0.9f, 1.9f)), rust2, e, false);
                        break;
                }
            }
        }

        /// <summary>Üstü branda örtülü yük arabası ve atı (Gölgeşehir haritasının kuzeyinde).</summary>
        public static void CoveredWagon(Transform parent, Vector3 pos, float yaw)
        {
            RuralBuildings.Cart(parent, On(pos), yaw);
            var g = Group("Branda", parent, On(pos), yaw).transform;
            var canvas = M.Get("wagon_canvas", new Color(0.22f, 0.22f, 0.2f), 0.15f, 0f, M.NoiseTexture);
            for (int i = 0; i < 4; i++)
                Cyl("Kemer", g, new Vector3(0, 1.25f, -0.9f + i * 0.6f), new Vector3(1.5f, 0.32f, 1.5f), canvas, new Vector3(90, 0, 0), false);
            Box("Örtü", g, new Vector3(0, 1.55f, 0), new Vector3(1.2f, 0.18f, 2.4f), canvas, null, false);
        }

        /// <summary>Basamaklar: iki nokta arasında kaba taş merdiven (yalnız görünüş; altındaki yol yürünür).</summary>
        public static void Steps(Transform parent, Vector3 a, Vector3 b, float width)
        {
            var g = Group("Merdiven", parent, Vector3.zero).transform;
            var stone = M.Get("stair_stone", new Color(0.24f, 0.24f, 0.22f), 0.15f, 0f, M.NoiseTexture);
            a = On(a); b = On(b);
            int n = Mathf.Max(2, Mathf.RoundToInt(Mathf.Abs(b.y - a.y) / 0.34f));
            float yaw = Mathf.Atan2((b - a).x, (b - a).z) * Mathf.Rad2Deg;
            for (int i = 0; i < n; i++)
            {
                var p = On(Vector3.Lerp(a, b, (i + 0.5f) / n), 0.04f);
                Box("Basamak", g, p, new Vector3(width + Random.Range(-0.15f, 0.15f), 0.2f, Vector3.Distance(a, b) / n * 1.05f), stone, new Vector3(0, yaw + Random.Range(-2f, 2f), 0), false);
            }
        }

        /// <summary>Kaya bandı: yol üzerinde olmayan yamaç şeridine büyük yosunlu kaya kütleleri.</summary>
        public static int CliffBand(Transform parent, IList<Vector3> pts, Material mat, float minSize, float maxSize, float spacing, System.Func<Vector3, bool> allowed)
        {
            int placed = 0;
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                float len = Vector3.Distance(pts[i], pts[i + 1]);
                int n = Mathf.Max(1, Mathf.RoundToInt(len / spacing));
                for (int k = 0; k < n; k++)
                {
                    var p = Vector3.Lerp(pts[i], pts[i + 1], (k + Random.value) / n) + new Vector3(Random.Range(-1.6f, 1.6f), 0, Random.Range(-1.6f, 1.6f));
                    if (allowed != null && !allowed(p)) continue;
                    float s = Random.Range(minSize, maxSize);
                    var r = TownTerrain.Rock("Kaya", parent, On(p, s * 0.05f), new Vector3(s * Random.Range(1.1f, 1.8f), s * Random.Range(0.75f, 1.2f), s * Random.Range(0.8f, 1.3f)), mat, i * 7 + k, s > 3f);
                    r.transform.localRotation = Quaternion.Euler(Random.Range(-16f, 16f), Random.Range(0f, 360f), Random.Range(-16f, 16f));
                    placed++;
                }
            }
            return placed;
        }

        /// <summary>Yuvarlak yapraklı çalı (web haritalarındaki koyu çalılar).</summary>
        public static void Bush(Transform parent, Vector3 pos, float scale = 1f)
        {
            var g = Group("Çalı", parent, On(pos), Random.Range(0f, 360f)).transform;
            int v = NatureMeshes.VariantOf(pos);
            var inner = M.Foliage(new Color(0.06f, 0.1f, 0.06f));
            var outer = M.FoliageCards(new Color(0.11f, 0.17f, 0.09f));
            var size = new Vector3(2.5f, 2f, 2.5f) * scale;
            NatureMeshes.Place("ÇalıIç", g, new Vector3(0, 0.75f * scale, 0), size * 0.78f, NatureMeshes.LeafCanopy(v), inner, 0f);
            NatureMeshes.Place("Çalı", g, new Vector3(0, 0.8f * scale, 0), size, NatureMeshes.LeafCards(v), outer, 40f);
        }

        /// <summary>Asılı yuvarlak levha (kahvehane, bakkal ve muhtarlık önündeki küçük tabelalar).</summary>
        public static void HangingPlate(Transform parent, Vector3 pos, float yaw, Color plate, float height = 3.2f)
        {
            var g = Group("AsılıLevha", parent, On(pos), yaw).transform;
            var iron2 = M.Get("castiron", new Color(0.06f, 0.07f, 0.06f), 0.45f, 0.75f);
            Cyl("Direk", g, new Vector3(0, height / 2f, 0), new Vector3(0.1f, height / 2f, 0.1f), iron2);
            Box("Kol", g, new Vector3(0.45f, height - 0.1f, 0), new Vector3(0.95f, 0.05f, 0.05f), iron2, null, false);
            Box("Levha", g, new Vector3(0.62f, height - 0.65f, 0), new Vector3(0.82f, 0.82f, 0.06f), M.Emissive("hangplate_" + ColorUtility.ToHtmlStringRGB(plate), plate, 0.6f), null, false);
            Cyl("Süs", g, new Vector3(0.62f, height - 0.65f, -0.04f), new Vector3(0.48f, 0.01f, 0.48f), M.Get("sign_dark", new Color(0.09f, 0.07f, 0.05f), 0.3f), new Vector3(90, 0, 0), false);
        }
    }
}
