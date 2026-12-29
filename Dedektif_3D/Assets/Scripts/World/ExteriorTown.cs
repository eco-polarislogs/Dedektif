using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Kırsal binaların dış cephesine kasabanın havası ve hikâyesi:
    ///   Gölgeşehir — sağanak: oluk ve iniş borusu, cephede ıslaklık izi, kapı önünde tahta iskele, su birikintisi.
    ///   Sisören    — dağ yamacı: taş subasman, pencere önünde saksı (sardunya), duvara dizili odun.
    ///   Yıkıkköy   — çöken köy, taşkın: çapraz tahtayla çakılı pencere, çatlak, duvar dibinde taşkın çizgisi, moloz, payanda.
    ///   Karaorman  — orman: çatıda yosun, kapı üstünde boynuz, kütük yığını, çamur.
    /// Binanın yerel koordinatı: ön cephe z = -s.z/2 (fz), kapı x=0, zemin kat pencereleri x=±(s.x/2-1.5), y=2.
    /// </summary>
    public static class ExteriorTown
    {
        static string TownId => GameData.Current != null ? GameData.Current.Id : "";
        static Material Dark => M.Wood(new Color(0.18f, 0.12f, 0.08f));
        static Material Raw => M.Wood(new Color(0.4f, 0.3f, 0.19f));
        static Material Iron => M.Get("castiron", new Color(0.06f, 0.07f, 0.06f), 0.45f, 0.75f);

        public static void Dress(Transform t, BuildingDef def, Vector3 s, string key, int variant)
        {
            string town = TownId;
            if (string.IsNullOrEmpty(town) || town == "gizemli") return;
            var g = Group("CepheKatmanı", t, Vector3.zero).transform;
            float fz = -s.z / 2f;
            var rnd = new System.Random(((def.Key ?? "") + variant).GetHashCode());
            float R() => (float)rnd.NextDouble();
            switch (town)
            {
                case "golge_sehir": Golge(g, s, fz, R); break;
                case "sisoren": Sisoren(g, s, fz, R); break;
                case "yikikkoy": Yikikkoy(g, s, fz, R, key); break;
                case "karaorman": Karaorman(g, s, fz, R); break;
            }
        }

        static void Golge(Transform g, Vector3 s, float fz, System.Func<float> R)
        {
            var zinc = M.Get("u_zinc", new Color(0.3f, 0.31f, 0.3f), 0.6f, 0.7f);
            Box("Oluk", g, new Vector3(0, s.y + 0.05f, fz - 0.35f), new Vector3(s.x + 0.6f, 0.12f, 0.14f), zinc, collider: false);
            float px = s.x / 2 + 0.15f;
            Cyl("İnişBorusu", g, new Vector3(px, s.y / 2, fz - 0.3f), new Vector3(0.1f, s.y / 2, 0.1f), zinc, collider: false);
            // Cephede yağmurun bıraktığı koyu ıslaklık şeridi (borunun altı ve saçak altı)
            var wet = M.Get("u_wetstreak", new Color(0.07f, 0.07f, 0.08f), 0.85f);
            Box("Islaklık", g, new Vector3(px - 0.35f, 0.9f, fz - 0.02f), new Vector3(0.5f, 1.8f, 0.01f), wet, collider: false);
            Box("SaçakIslaklığı", g, new Vector3(0, s.y - 0.25f, fz - 0.02f), new Vector3(s.x - 0.2f, 0.4f, 0.01f), wet, collider: false);
            // Çamurda batmasın diye kapı önüne tahta iskele
            for (int i = 0; i < 6; i++) Box("İskeleTahtası", g, new Vector3(-1.25f + i * 0.5f, 0.06f, fz - 2.2f), new Vector3(0.45f, 0.06f, 1.6f), Raw, new Vector3(0, R() * 4 - 2, 0), false);
            Splat(g, new Vector3(px + 0.2f, 0.03f, fz - 0.6f), 1.4f, new Color(0.05f, 0.06f, 0.07f), 1);
        }

        static void Sisoren(Transform g, Vector3 s, float fz, System.Func<float> R)
        {
            // Taş subasman
            Box("Subasman", g, new Vector3(0, 0.35f, fz - 0.04f), new Vector3(s.x + 0.08f, 0.7f, 0.1f), M.Get("stonewall_house", new Color(0.4f, 0.39f, 0.36f), 0.2f), collider: false);
            // Pencere önünde sardunya saksıları
            foreach (var x in new[] { -s.x / 2 + 1.5f, s.x / 2 - 1.5f })
            {
                Box("Saksılık", g, new Vector3(x, 1.32f, fz - 0.28f), new Vector3(1.0f, 0.2f, 0.25f), Dark, collider: false);
                for (int i = 0; i < 5; i++)
                {
                    var c = i % 2 == 0 ? new Color(0.65f, 0.08f, 0.1f) : new Color(0.75f, 0.3f, 0.35f);
                    Sphere("Sardunya", g, new Vector3(x - 0.4f + i * 0.2f, 1.5f + R() * 0.05f, fz - 0.28f), new Vector3(0.14f, 0.1f, 0.12f), M.Get("u_flower" + (i % 2), c, 0.3f));
                    Sphere("Yaprak", g, new Vector3(x - 0.4f + i * 0.2f, 1.45f, fz - 0.33f), new Vector3(0.16f, 0.08f, 0.1f), M.Get("u_leafg", new Color(0.15f, 0.3f, 0.12f), 0.2f));
                }
            }
            // Yan duvara dizili odun
            float sx = s.x / 2 + 0.35f;
            for (int r = 0; r < 4; r++)
                for (int i = 0; i < 6; i++)
                    Cyl("Odun", g, new Vector3(sx, 0.12f + r * 0.22f, fz + 0.5f + i * 0.24f), new Vector3(0.2f, 0.3f, 0.2f), M.Bark(new Color(0.34f, 0.25f, 0.16f)), new Vector3(0, 0, 90), false);
            Box("OdunÇatısı", g, new Vector3(sx, 1.05f, fz + 1.1f), new Vector3(0.8f, 0.05f, 1.7f), Dark, new Vector3(0, 0, -12), false);
        }

        static void Yikikkoy(Transform g, Vector3 s, float fz, System.Func<float> R, string key)
        {
            // Çapraz tahtayla çakılmış pencere (biri), çatlaklar, taşkın çizgisi, duvar dibinde moloz, eğik payanda
            float wx = (R() > 0.5f ? -1 : 1) * (s.x / 2 - 1.5f);
            foreach (var a in new[] { 35f, -35f })
                Box("ÇakılıTahta", g, new Vector3(wx, 2.0f, fz - 0.16f), new Vector3(1.3f, 0.14f, 0.04f), Raw, new Vector3(0, 0, a), false);
            var crack = M.Get("u_crack", new Color(0.05f, 0.04f, 0.035f), 0.1f);
            var p = new Vector3(-s.x / 4 + R() * s.x / 2, s.y - 0.4f, fz - 0.02f);
            for (int i = 0; i < 8; i++)
            {
                float len = 0.25f + R() * 0.3f, ang = -50f + R() * 100f;
                var dir = Quaternion.Euler(0, 0, ang) * Vector3.down;
                Box("Çatlak", g, p + dir * len / 2, new Vector3(0.03f, len, 0.01f), crack, new Vector3(0, 0, ang), false);
                p += dir * len;
            }
            // Taşkın: göl sularının bıraktığı koyu çizgi
            Box("TaşkınÇizgisi", g, new Vector3(0, 0.45f, fz - 0.015f), new Vector3(s.x, 0.9f, 0.01f), M.Get("u_floodline", new Color(0.12f, 0.1f, 0.08f), 0.4f), collider: false);
            Box("TaşkınKenarı", g, new Vector3(0, 0.9f, fz - 0.02f), new Vector3(s.x, 0.04f, 0.01f), M.Get("u_silt", new Color(0.32f, 0.28f, 0.22f), 0.2f), collider: false);
            var rubble = M.Get("stonewall_house", new Color(0.4f, 0.37f, 0.33f), 0.2f);
            for (int i = 0; i < 7; i++)
                Box("Moloz", g, new Vector3(s.x / 2 - 0.3f - R() * 1.6f, 0.1f, fz - 0.4f - R() * 0.8f), new Vector3(0.2f + R() * 0.3f, 0.15f + R() * 0.15f, 0.2f + R() * 0.25f), rubble, new Vector3(R() * 30, R() * 90, R() * 30), false);
            Box("Payanda", g, new Vector3(-s.x / 2 + 0.6f, 1.4f, fz - 0.9f), new Vector3(0.18f, 3.2f, 0.18f), Raw, new Vector3(-28, 0, 0), false);
        }

        static void Karaorman(Transform g, Vector3 s, float fz, System.Func<float> R)
        {
            // Çatı saçağında yosun, kapı üstünde boynuz, yanda kütük yığını, kapı önünde çamur
            var moss = M.Get("u_moss", new Color(0.12f, 0.2f, 0.09f), 0.1f, 0f, M.NoiseTexture);
            for (int i = 0; i < 6; i++)
                Box("Yosun", g, new Vector3(-s.x / 2 + 0.6f + i * (s.x - 1.2f) / 5f, s.y + 0.15f, fz - 0.42f), new Vector3(0.7f + R() * 0.4f, 0.08f, 0.35f), moss, new Vector3(-30, R() * 20 - 10, 0), false);
            var a = Group("Boynuz", g, new Vector3(0, 2.9f, fz - 0.12f)).transform;
            Box("Kalkan", a, Vector3.zero, new Vector3(0.35f, 0.45f, 0.05f), Dark, collider: false);
            foreach (var sgn in new[] { -1, 1 })
                for (int i = 0; i < 3; i++)
                    Cyl("Çatal", a, new Vector3(sgn * (0.18f + i * 0.14f), 0.18f + i * 0.1f, -0.05f), new Vector3(0.03f, 0.2f, 0.03f), M.Get("u_antler", new Color(0.62f, 0.55f, 0.42f), 0.3f), new Vector3(0, 0, -sgn * (40 + i * 15)), false);
            float sx = -s.x / 2 - 0.5f;
            for (int r = 0; r < 3; r++)
                for (int i = 0; i < 4 - r; i++)
                    Cyl("Kütük", g, new Vector3(sx, 0.25f + r * 0.42f, fz + 0.8f + i * 0.5f + r * 0.25f), new Vector3(0.45f, 0.9f, 0.45f), M.Bark(new Color(0.28f, 0.2f, 0.14f)), new Vector3(0, 0, 90), false);
            Splat(g, new Vector3(0, 0.03f, fz - 1.6f), 2.2f, new Color(0.12f, 0.08f, 0.05f), 2);
        }

        static void Splat(Transform g, Vector3 p, float size, Color c, int v)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(g, false);
            q.transform.localPosition = p; q.transform.localRotation = Quaternion.Euler(90, 0, 0); q.transform.localScale = Vector3.one * size;
            var r = q.GetComponent<MeshRenderer>(); r.sharedMaterial = M.Splatter(c, v, 0.8f);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }
}
