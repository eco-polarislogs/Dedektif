using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Kasaba mezarlığı: alçak kesme taş duvar, demir kapı, selviler, baş ve ayak şahideli eski mezarlar,
    /// eğilmiş ve kırılmış taşlar, yosunlu lahitler, taze kazılmış bir mezar ve küreği, bir kuzgun, yerde sis.
    /// Kasabanın boş, düz bir kenarına kendiliğinden yerleşir (binaları, yolları ve yürüyüş güzergâhlarını kapatmaz).
    /// 1887: haç, elektrik, modern mermer yok; taşlar kasabanın tonuyla eskitilir.
    /// </summary>
    public partial class TownGenerator
    {
        void BuildCemetery(Transform town, TownData data)
        {
            if (Terrain == null) return;
            var area = Terrain.Area;
            const float halfW = 9f, halfD = 7f;
            Vector3 best = Vector3.zero; float bestScore = float.MaxValue; bool found = false;
            foreach (float clear in new[] { 17f, 14f })
            {
            if (found) break;
            for (float r = 34f; r <= 78f; r += 6f)
                for (int ai = 0; ai < 24; ai++)
                {
                    float a = ai / 24f * Mathf.PI * 2f + r * 0.05f;
                    var p = new Vector3(Mathf.Sin(a) * r, 0, Mathf.Cos(a) * r);
                    if (p.x - 16f < area.xMin || p.x + 16f > area.xMax || p.z - 16f < area.yMin || p.z + 16f > area.yMax) continue;
                    if (data.Id == "gizemli" && (Mathf.Abs(p.x) > 66f || p.z < -56f || p.z > 86f)) continue;
                    if (!Free(p, clear)) continue;
                    bool nearWalk = false;
                    foreach (var w in WalkPoints) if (new Vector2(w.x - p.x, w.z - p.z).sqrMagnitude < 13f * 13f) { nearWalk = true; break; }
                    if (nearWalk) continue;
                    if (new Vector2(CrimeScene.x - p.x, CrimeScene.z - p.z).sqrMagnitude < 25f * 25f) continue;
                    float h0 = G(p.x, p.z), hMin = h0, hMax = h0;
                    for (int c = 0; c < 4; c++)
                    {
                        float h = G(p.x + (c % 2 == 0 ? -halfW : halfW), p.z + (c < 2 ? -halfD : halfD));
                        hMin = Mathf.Min(hMin, h); hMax = Mathf.Max(hMax, h);
                    }
                    if (hMax - hMin > 1.6f) continue;
                    float score = r + (hMax - hMin) * 12f;
                    if (score < bestScore) { bestScore = score; best = p; found = true; }
                }
            }
            if (!found) return;
            // Kapı kasabaya (merkeze) baksın
            float yaw = FacingYaw(-best.x, -best.z);
            ClearNature(town, best, yaw, 12.5f, 10.5f);
            Cemetery(town, OnGround(best), yaw, data);
            _occupied.Add(best);
            _occupied.Add(best + Quaternion.Euler(0, yaw, 0) * new Vector3(-6f, 0, 0));
            _occupied.Add(best + Quaternion.Euler(0, yaw, 0) * new Vector3(6f, 0, 0));
        }

        /// <summary>Mezarlık alanına (ve kenar payına) önceden düşmüş ağaç, kaya ve çalıları kaldırır.</summary>
        void ClearNature(Transform town, Vector3 center, float yaw, float halfX, float halfZ)
        {
            var inv = Quaternion.Euler(0, -yaw, 0);
            var kill = new List<GameObject>();
            foreach (var t in town.GetComponentsInChildren<Transform>(true))
            {
                string n = t.name;
                if (n != "Pine" && n != "Tree" && n != "Kaya" && n != "Rock" && n != "Çalı" && n != "Bush" && n != "Kütük") continue;
                var l = inv * (t.position - center);
                if (Mathf.Abs(l.x) < halfX && Mathf.Abs(l.z) < halfZ) kill.Add(t.gameObject);
            }
            foreach (var go in kill) Destroy(go);
        }

        void Cemetery(Transform town, Vector3 center, float yaw, TownData data)
        {
            var g = Group("Mezarlık", town, center, yaw).transform;
            var rot = Quaternion.Euler(0, yaw, 0);
            Vector3 W(float x, float z, float up = 0f) { var wp = center + rot * new Vector3(x, 0, z); return new Vector3(x, G(wp.x, wp.z) - center.y + up, z); }

            // Kasabanın tonu: Gölgeşehir sarı-isli, Sisören yeşil-yosunlu, Gizemli mavi-gri
            Color tone = data.Id == "golge_sehir" ? new Color(0.46f, 0.43f, 0.36f) : data.Id == "sisoren" ? new Color(0.42f, 0.46f, 0.4f) : new Color(0.43f, 0.45f, 0.48f);
            var wall = M.Get("stonewall_cemetery_" + data.Id, tone * 0.92f, 0.12f);
            var stone = M.Get("stone_grave_" + data.Id, tone, 0.16f, 0f, M.NoiseTexture);
            var old = M.Get("stone_grave_old_" + data.Id, tone * 0.68f + new Color(0.02f, 0.05f, 0.02f), 0.1f, 0f, M.NoiseTexture);
            var moss = M.Get("moss_" + data.Id, new Color(0.13f, 0.2f, 0.1f), 0.05f, 0f, M.NoiseTexture);
            var iron = M.Get("iron", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.7f);
            var rust = M.Get("iron_rust", new Color(0.22f, 0.12f, 0.07f), 0.25f, 0.4f);
            var dirt = M.Get("mud_fresh", new Color(0.18f, 0.12f, 0.08f), 0.3f);
            var wood = M.Wood(new Color(0.32f, 0.22f, 0.13f));
            var bark = M.Bark(new Color(0.2f, 0.15f, 0.11f));
            var needles = M.PineNeedles(new Color(0.08f, 0.17f, 0.11f));
            var dryFlower = M.Get("dry_flower", new Color(0.32f, 0.16f, 0.12f), 0.05f);
            var black = M.Get("raven", new Color(0.02f, 0.02f, 0.025f), 0.55f);

            // ---- Duvar: önde kapı boşluğu, köşelerde ve kapıda taş babalar ----
            const float hw = 9f, hd = 7f, wh = 0.95f;
            void WallRun(Vector3 a, Vector3 b)
            {
                var d = b - a; float len = d.magnitude; int n = Mathf.Max(1, Mathf.CeilToInt(len / 2.2f));
                for (int i = 0; i < n; i++)
                {
                    float t0 = (i + 0.5f) / n;
                    var c = Vector3.Lerp(a, b, t0);
                    var lp = W(c.x, c.z, wh * 0.5f - 0.05f);
                    float y = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                    float hJit = (i * 37 % 5) * 0.03f;
                    Box("Duvar", g, lp + Vector3.up * hJit * 0.5f, new Vector3(0.5f, wh + hJit, len / n + 0.05f), wall, new Vector3(0, y, 0), true, 0.6f);
                    if (i % 2 == 0) Box("Harpuşta", g, lp + Vector3.up * (wh * 0.5f + hJit + 0.05f), new Vector3(0.62f, 0.1f, len / n + 0.06f), old, new Vector3(0, y, 0), false);
                }
            }
            WallRun(new Vector3(-hw, 0, hd), new Vector3(hw, 0, hd));
            WallRun(new Vector3(-hw, 0, -hd), new Vector3(-hw, 0, hd));
            WallRun(new Vector3(hw, 0, -hd), new Vector3(hw, 0, hd));
            WallRun(new Vector3(-hw, 0, -hd), new Vector3(-1.6f, 0, -hd));
            WallRun(new Vector3(1.6f, 0, -hd), new Vector3(hw, 0, -hd));
            foreach (var cx in new[] { -hw, hw })
                foreach (var cz in new[] { -hd, hd })
                    Box("Baba", g, W(cx, cz, 0.6f), new Vector3(0.75f, 1.2f, 0.75f), wall, null, true);
            foreach (var gx in new[] { -1.6f, 1.6f })
            {
                Box("KapıBabası", g, W(gx, -hd, 0.9f), new Vector3(0.7f, 1.8f, 0.7f), wall, null, true);
                Sphere("KapıTopuzu", g, W(gx, -hd, 1.95f), Vector3.one * 0.42f, old, false);
            }
            // Demir kapı: bir kanadı yarı açık, paslı
            for (int side = -1; side <= 1; side += 2)
            {
                var leaf = Group("KapıKanadı", g, W(side * 1.25f, -hd, 0f), side < 0 ? -12f : 58f).transform;
                for (int b = 0; b < 7; b++)
                    Cyl("Parmaklık", leaf, new Vector3(-side * b * 0.17f, 0.75f, 0), new Vector3(0.035f, 0.72f, 0.035f), b % 3 == 0 ? rust : iron, null, false);
                Box("Kuşak", leaf, new Vector3(-side * 0.51f, 1.25f, 0), new Vector3(1.12f, 0.05f, 0.04f), iron, null, false);
                Box("Kuşak", leaf, new Vector3(-side * 0.51f, 0.3f, 0), new Vector3(1.12f, 0.05f, 0.04f), rust, null, false);
            }

            // ---- Selviler: duvar boyunca, uzun ve koyu ----
            var cypress = new List<Vector3> { new(-7.6f, 0, 5.8f), new(-3f, 0, 6f), new(4.2f, 0, 5.9f), new(7.8f, 0, 3f), new(-7.8f, 0, -2f), new(8.0f, 0, -5.9f), new(-4.5f, 0, -8.6f), new(5.2f, 0, -8.8f) };
            for (int i = 0; i < cypress.Count; i++)
            {
                var c = cypress[i];
                float s = 0.85f + (i * 23 % 7) * 0.06f;
                var tr = Group("Selvi", g, W(c.x, c.z), i * 47f).transform;
                tr.localScale = Vector3.one * s;
                Cyl("Gövde", tr, new Vector3(0, 0.9f, 0), new Vector3(0.28f, 0.9f, 0.28f), bark, null, true);
                NatureMeshes.Place("SelviTacı", tr, new Vector3(0, 0.6f, 0), new Vector3(1.55f, 8.6f, 1.55f), NatureMeshes.PineCanopy((i * 3) % 4), needles, i * 31f);
            }

            // ---- Mezarlar: üç sıra, her biri baş ve ayak şahidesiyle; bazıları eğik, kırık, yosunlu ----
            int idx = 0;
            for (int row = 0; row < 3; row++)
                for (int col = 0; col < 6; col++)
                {
                    idx++;
                    float x = -6.2f + col * 2.45f + ((row * 7 + col * 3) % 5 - 2) * 0.12f;
                    float z = 3.4f - row * 3.3f;
                    if (row == 2 && (col == 2 || col == 3 || col == 5)) continue; // kapıdan giden yol ve taze mezarın yeri
                    int kind = (row * 11 + col * 7 + data.Seed) % 7;
                    float tiltX = ((idx * 13) % 9 - 4) * 2.6f, tiltZ = ((idx * 29) % 7 - 3) * 2.8f;
                    var grave = Group("Mezar", g, W(x, z), ((idx * 17) % 9 - 4) * 1.5f).transform;
                    var mat = idx % 3 == 0 ? old : stone;
                    // toprak tümseği ya da taş sanduka
                    if (kind == 5 || kind == 6)
                    {
                        Box("Sanduka", grave, new Vector3(0, 0.22f, -0.95f), new Vector3(0.85f, 0.44f, 1.9f), mat, null, true);
                        Box("SandukaKapak", grave, new Vector3(0, 0.47f, -0.95f), new Vector3(0.95f, 0.08f, 2.0f), old, null, false);
                        Box("Yosun", grave, new Vector3(0.18f, 0.52f, -1.4f), new Vector3(0.5f, 0.02f, 0.7f), moss, null, false);
                    }
                    else
                        Box("Tümsek", grave, new Vector3(0, 0.08f, -0.95f), new Vector3(0.8f, 0.2f, 1.8f), idx % 2 == 0 ? moss : dirt, new Vector3(0, 0, 0), false);
                    // baş şahidesi
                    var head = Group("BaşŞahidesi", grave, new Vector3(0, 0, 0), 0).transform;
                    head.localRotation = Quaternion.Euler(tiltX, 0, tiltZ);
                    float hh = 1.05f + (idx * 7 % 5) * 0.12f;
                    switch (kind % 5)
                    {
                        case 0: // yuvarlak başlı ince stel
                            Box("Stel", head, new Vector3(0, hh * 0.5f, 0), new Vector3(0.36f, hh, 0.11f), mat, null, true);
                            Cyl("Kemer", head, new Vector3(0, hh, 0), new Vector3(0.36f, 0.055f, 0.36f), mat, new Vector3(90, 0, 0), false);
                            break;
                        case 1: // sivri kemerli stel
                            Box("Stel", head, new Vector3(0, hh * 0.5f, 0), new Vector3(0.42f, hh, 0.12f), mat, null, true);
                            Prism("Sivri", head, new Vector3(0, hh + 0.12f, 0), new Vector3(0.42f, 0.25f, 0.12f), mat);
                            break;
                        case 2: // sekizgen sütun, üstü top
                            Cyl("Sütun", head, new Vector3(0, hh * 0.5f, 0), new Vector3(0.24f, hh * 0.5f, 0.24f), mat, null, true);
                            Sphere("Topuz", head, new Vector3(0, hh + 0.06f, 0), Vector3.one * 0.3f, mat, false);
                            Cyl("Bilezik", head, new Vector3(0, hh - 0.12f, 0), new Vector3(0.29f, 0.03f, 0.29f), old, null, false);
                            break;
                        case 3: // kırık taş: yarısı yerde
                            Box("KırıkStel", head, new Vector3(0, hh * 0.27f, 0), new Vector3(0.38f, hh * 0.55f, 0.12f), mat, null, true);
                            Box("DüşenParça", grave, new Vector3(0.35f, 0.08f, -0.5f), new Vector3(0.38f, 0.12f, hh * 0.45f), mat, new Vector3(0, 28, 0), false);
                            break;
                        default: // geniş, kalın baş taşı, yazı yüzü çerçeveli
                            Box("Taş", head, new Vector3(0, hh * 0.45f, 0), new Vector3(0.55f, hh * 0.9f, 0.16f), mat, null, true);
                            Box("Çerçeve", head, new Vector3(0, hh * 0.5f, -0.085f), new Vector3(0.42f, hh * 0.62f, 0.02f), old, null, false);
                            Box("Başlık", head, new Vector3(0, hh * 0.92f, 0), new Vector3(0.62f, 0.08f, 0.2f), old, null, false);
                            break;
                    }
                    // yazı izleri (kazınmış satırlar)
                    for (int l = 0; l < 3; l++)
                        Box("Satır", head, new Vector3(0, hh * (0.62f - l * 0.11f), -0.07f), new Vector3(0.22f - l * 0.03f, 0.018f, 0.01f), old, null, false);
                    // ayak şahidesi
                    var foot = Box("AyakŞahidesi", grave, new Vector3(0, 0.3f, -1.9f), new Vector3(0.3f, 0.6f, 0.09f), mat, new Vector3(-tiltX * 0.6f, 0, tiltZ), false);
                    // kurumuş çiçek
                    if (idx % 4 == 1)
                        for (int f = 0; f < 3; f++)
                            Cyl("KuruÇiçek", grave, new Vector3(-0.15f + f * 0.14f, 0.2f, -0.35f), new Vector3(0.02f, 0.18f, 0.02f), dryFlower, new Vector3(f * 14 - 14, 0, f * 9), false);
                }

            // ---- Taze kazılmış mezar: yanında toprak yığını, saplanmış kürek, fener ----
            var fresh = Group("TazeMezar", g, W(6.05f, -4.15f), -4f).transform;
            Box("Çukur", fresh, new Vector3(0, 0.015f, 0), new Vector3(0.95f, 0.03f, 2.0f), M.Get("pit_dark", new Color(0.035f, 0.025f, 0.02f), 0.1f), null, false);
            Box("ToprakYığını", fresh, new Vector3(1.05f, 0.25f, 0), new Vector3(0.9f, 0.5f, 1.8f), dirt, new Vector3(0, 0, 18), true);
            Sphere("Topak", fresh, new Vector3(0.9f, 0.48f, 0.4f), new Vector3(0.6f, 0.35f, 0.7f), dirt, false);
            var shovel = Group("Kürek", fresh, new Vector3(1.2f, 0.45f, -0.5f), 20f).transform;
            shovel.localRotation = Quaternion.Euler(12, 20, -18);
            Cyl("Sap", shovel, new Vector3(0, 0.55f, 0), new Vector3(0.04f, 0.55f, 0.04f), wood, null, false);
            Box("Ağız", shovel, new Vector3(0, -0.08f, 0), new Vector3(0.24f, 0.3f, 0.03f), rust, null, false);
            var lantern = Group("Fener", fresh, new Vector3(-0.8f, 0, -1.2f), 0).transform;
            Box("Taban", lantern, new Vector3(0, 0.03f, 0), new Vector3(0.18f, 0.06f, 0.18f), iron, null, false);
            Box("Cam", lantern, new Vector3(0, 0.17f, 0), new Vector3(0.14f, 0.22f, 0.14f), M.Emissive("lantern_glow_dim", new Color(1f, 0.62f, 0.28f), 1.6f), null, false);
            Prism("Kapak", lantern, new Vector3(0, 0.32f, 0), new Vector3(0.2f, 0.09f, 0.2f), iron);

            // ---- Kuzgun: bir şahidenin üstünde ----
            var raven = Group("Kuzgun", g, W(-hw, hd, 1.2f), 140f).transform;
            Sphere("Gövde", raven, new Vector3(0, 0.1f, 0), new Vector3(0.16f, 0.15f, 0.3f), black, false);
            Sphere("Baş", raven, new Vector3(0, 0.22f, 0.15f), Vector3.one * 0.11f, black, false);
            Prism("Gaga", raven, new Vector3(0, 0.215f, 0.24f), new Vector3(0.03f, 0.04f, 0.09f), M.Get("beak", new Color(0.05f, 0.05f, 0.05f), 0.6f), 0);
            Box("Kuyruk", raven, new Vector3(0, 0.07f, -0.2f), new Vector3(0.1f, 0.02f, 0.16f), black, new Vector3(20, 0, 0), false);

            // ---- Tabela (eski yazı: kasabanın adıyla), yerde sis ----
            Box("KapıKirişi", g, W(0, -hd, 1.86f), new Vector3(3.9f, 0.16f, 0.3f), wall, null, false);
            Box("Kitabe", g, W(0, -hd, 2.15f), new Vector3(2.4f, 0.42f, 0.1f), old, null, false);
            Text3D("MezarlıkYazısı", g, W(0, -hd - 0.07f, 2.15f), "KABRİSTAN", new Color(0.36f, 0.33f, 0.27f), 0.026f);
            Effects.GroundFog(g, new Vector3(0, 0.6f, 0), new Vector3(18, 0.4f, 14), 26, data.Id == "sisoren" ? 0.18f : 0.24f);
        }
    }
}
