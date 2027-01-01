using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Level 2 — Gölgeşehir (golge_sehir_map.png): çam ormanı içinde, çapraz ve kıvrımlı parke caddeli çamurlu köy.
    /// Level 3 — Sisören (sisoren_map_v5.jpg): dik yamaca kurulmuş, kayalıklarla bölünmüş, patikası kıvrılarak tırmanan dağ kasabası.
    /// Bina konumları ve cephe yönleri haritalara bakılarak verilir; yollar ve yamaç gerçek arazi üzerindedir.
    /// </summary>
    public partial class TownGenerator
    {
        // =================================================================
        //  ORTAK
        // =================================================================
        /// <summary>Ev yanında istif odun: üç sıra kütük (çarpışma tek kutu, kütükler süs).</summary>
        void Woodpile(Transform parent, Vector3 pos, float yaw)
        {
            var g = Group("OdunYığını", parent, pos, yaw).transform;
            var log = M.Wood(new Color(0.34f, 0.25f, 0.16f));
            Box("OdunÇarpışma", g, new Vector3(0, 0.45f, 0), new Vector3(1.9f, 0.9f, 0.7f), log).GetComponent<Renderer>().enabled = false;
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < 6 - row; i++)
                    Cyl("Kütük", g, new Vector3(-0.8f + row * 0.15f + i * 0.31f, 0.16f + row * 0.27f, 0), new Vector3(0.28f, 0.34f, 0.28f), log, new Vector3(90, 0, 0), false);
        }

        void RuralBoundary(Transform t, float halfX, float zMin, float zMax)
        {
            void Wall(Vector3 c, Vector3 s)
            {
                var go = new GameObject("GörünmezDuvar"); go.transform.SetParent(t, false);
                go.transform.localPosition = c; go.AddComponent<BoxCollider>().size = s;
            }
            float cz = (zMin + zMax) / 2f, lz = zMax - zMin;
            Wall(new Vector3(-halfX, 30, cz), new Vector3(1, 90, lz));
            Wall(new Vector3(halfX, 30, cz), new Vector3(1, 90, lz));
            Wall(new Vector3(0, 30, zMax), new Vector3(halfX * 2, 90, 1));
            Wall(new Vector3(0, 30, zMin), new Vector3(halfX * 2, 90, 1));
        }

        /// <summary>Kırsal olay yeri: ceset örtüsü, delil numaraları, polis şeridi, yerde fenerler.</summary>
        void RuralCrimeScene(Transform t, Vector3 center, float yaw, string localHelper, string localHelperPortraitHint)
        {
            CrimeScene = center;
            var cs = Group("OlayYeri", t, center, yaw).transform;
            // Örtülü ceset: altında gerçek beden, biçimini alan keten örtü (incelemede kalkar)
            BuildShroud(cs);
            Box("KanLekesi", cs, new Vector3(0.45f, 0.005f, 0.6f), new Vector3(0.9f, 0.006f, 0.6f), M.Get("blood_wet", new Color(0.35f, 0.02f, 0.03f), 0.9f), new Vector3(0, 30, 0), false);
            var cards = new[] { new Vector3(-0.9f, 0, 0.4f), new Vector3(1.0f, 0, -0.3f), new Vector3(0.3f, 0, 1.6f) };
            for (int i = 0; i < 3; i++)
            {
                var card = Group("DelilKartı" + (i + 1), cs, cards[i], Random.Range(-30f, 30f)).transform;
                Prism("Kart", card, Vector3.zero, new Vector3(0.22f, 0.2f, 0.16f), M.Emissive("evidencecard", new Color(1f, 0.82f, 0.1f), 0.4f), 0);
                Text3D("No", card, new Vector3(0, 0.08f, -0.06f), (i + 1).ToString(), Color.black, 0.02f);
            }
            var c = new[] { new Vector3(-2.6f, 0, -2.8f), new Vector3(2.6f, 0, -2.8f), new Vector3(2.6f, 0, 2.8f), new Vector3(-2.6f, 0, 2.8f) };
            for (int i = 0; i < 4; i++) PropFactory.PoliceTapeLine(cs, c[i], c[(i + 1) % 4]);
            var block = new GameObject("OlayYeriEngeli"); block.transform.SetParent(cs, false); block.layer = NpcBarrierLayer;
            block.transform.localPosition = new Vector3(0, 0.6f, 0);
            block.AddComponent<BoxCollider>().size = new Vector3(5.2f, 1.2f, 5.6f);
            foreach (var p in new[] { new Vector3(-2.9f, 0, -3f), new Vector3(2.9f, 0, 3f) })
            {
                // Yere bırakılmış gaz feneri: demir taban ve kapak, isli cam, tel sap (parlayan kutu değil)
                var lan = Group("YerFeneri", cs, p).transform;
                var lanIron = M.Get("lantern_iron", new Color(0.07f, 0.065f, 0.06f), 0.45f, 0.6f);
                Cyl("Taban", lan, new Vector3(0, 0.03f, 0), new Vector3(0.2f, 0.03f, 0.2f), lanIron, null, false);
                Cyl("Cam", lan, new Vector3(0, 0.17f, 0), new Vector3(0.13f, 0.11f, 0.13f), M.Emissive("lantern_glass_dim", new Color(1f, 0.55f, 0.22f), 0.7f), null, false);
                for (int k = 0; k < 4; k++) Box("Tel", lan, Quaternion.Euler(0, k * 90f + 45f, 0) * new Vector3(0, 0.17f, 0.075f), new Vector3(0.012f, 0.24f, 0.012f), lanIron, null, false);
                Cyl("Kapak", lan, new Vector3(0, 0.31f, 0), new Vector3(0.17f, 0.03f, 0.17f), lanIron, null, false);
                Cyl("Baca", lan, new Vector3(0, 0.36f, 0), new Vector3(0.06f, 0.04f, 0.06f), lanIron, null, false);
                Box("Sap", lan, new Vector3(0, 0.43f, 0), new Vector3(0.14f, 0.012f, 0.012f), lanIron, null, false);
                var l = PointLight("FenerIşığı", cs, p + Vector3.up * 0.75f, new Color(1f, 0.66f, 0.36f), 3.2f, 10f);
                l.gameObject.AddComponent<LightFlicker>().Init(l, 0.08f);
            }
            // Yerel rehber (Bekçi Rıfat / Tüccar İlyas) olay yerinde beklemez: GameManager onu yol arkadaşı olarak kurar
            HelperPosition = center + Quaternion.Euler(0, yaw, 0) * new Vector3(-3.8f, 0, -2.6f);
        }

        void SetIntro(Vector3 crime, Vector3 farStart)
        {
            IntroPath.Clear(); IntroLook.Clear();
            IntroPath.Add(farStart); IntroLook.Add(crime + new Vector3(0, 0, 10));
            IntroPath.Add(Vector3.Lerp(farStart, crime, 0.45f) + Vector3.up * 14f); IntroLook.Add(crime);
            IntroPath.Add(crime + new Vector3(-6, 9, -10)); IntroLook.Add(crime);
            IntroPath.Add(crime + new Vector3(-5, 3.5f, -6)); IntroLook.Add(crime);
            var behind = PlayerSpawn - PlayerSpawnRotation * Vector3.forward * 4.2f + Vector3.up * 2.2f;
            IntroPath.Add(behind); IntroLook.Add(PlayerSpawn + Vector3.up * 1.6f + PlayerSpawnRotation * Vector3.forward * 3f);
        }

        /// <summary>Tabela yazısı boş isimsiz ev (Rural mimarisi).</summary>
        BuildingGenerator.BuildingInstance DecorHouse(Transform parent, Transform town, Vector3 pos, float yaw, int variant, bool woodpile = true)
        {
            var def = new BuildingDef { Key = "kasabali_evi", NpcId = 0, DisplayName = "", Style = BuildingStyle.Rural, Neon = new Color(1f, 0.72f, 0.42f) };
            def.Size = RuralBuildings.SizeFor(def.Key);
            var inst = RuralBuildings.Build(def, parent, pos, yaw, variant);
            DecorBuildings.Add(inst);
            // Silüet çeşidi: Gölgeşehir'de evlerin yarısı, Yıkıkköy'de hepsi cumbalı, çıkmalı Osmanlı evi (kabuk çarpışması kalır)
            string tid = Data != null ? Data.Id : "";
            if ((tid == "golge_sehir" && variant % 2 == 0) || tid == "yikikkoy")
            {
                HideShell(inst.Root);
                var sz = def.Size;
                TownProps.OttomanHouse(inst.Root, Vector3.zero, 0f, new Vector3(sz.x, Mathf.Max(sz.y, 5.8f + (variant % 3) * 0.5f), sz.z), true);
            }
            _occupied.Add(pos);
            if (woodpile) Woodpile(town, pos + Quaternion.Euler(0, yaw, 0) * new Vector3(def.Size.x / 2f + 1.1f, 0, 0.5f), yaw + 90f);
            return inst;
        }

        /// <summary>Kapı önünü yola bağlayan patika ve kapı önü çamuru.</summary>
        void LinkDoor(Vector3 pos, float yaw, Vector3 size, GroundKind kind = GroundKind.Mud)
        {
            var door = pos + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0, -size.z / 2f - 2.6f);
            Terrain.AddPatch(door.x, door.z, 3f, GroundKind.Mud, 0.9f);
            Terrain.AddLink(door, 2.6f, kind);
        }

        /// <summary>Düzgün sıra yerine kümeler halinde çam ormanı.</summary>
        void PineClusters(Transform parent, int clusters, System.Func<Vector3> center, System.Func<Vector3, bool> allowed, float minScale, float maxScale, float spread = 10f)
        {
            for (int c = 0; c < clusters; c++)
            {
                var o = center();
                int n = Random.Range(5, 12);
                for (int i = 0; i < n; i++)
                {
                    var p = o + new Vector3(Random.Range(-spread, spread), 0, Random.Range(-spread, spread));
                    if (!allowed(p) || !Free(p, 3.6f)) continue;
                    PropFactory.PineTree(parent, OnGround(p, -0.1f), Random.Range(minScale, maxScale));
                }
            }
        }

        // =================================================================
        //  LEVEL 2 — GÖLGEŞEHİR (golge_sehir_map.png)
        // =================================================================
        // Konumlar: x = (%u - 50) * 1.25, z = (50 - %v) * 1.25; cepheler haritadaki tabelaların baktığı yöne döner.
        static readonly float GolgeRoadFront = FacingYaw(-0.5f, -0.86f); // caddeye bakan kuzey sırası
        static readonly float GolgeSouthFront = FacingYaw(0.72f, -0.7f); // caddenin güneyi, haritada güneydoğuya bakar
        static readonly Dictionary<string, (Vector3 pos, float yaw)> GolgePlan = new Dictionary<string, (Vector3, float)>
        {
            { "oduncu",       (new Vector3(-41f, 0, 20f),   GolgeRoadFront) },
            { "manav",        (new Vector3(-23f, 0, 10f),   GolgeRoadFront) },
            { "bakkal",       (new Vector3(-5f, 0, -1f),    GolgeRoadFront) },
            { "hekim",        (new Vector3(10f, 0, -9f),    GolgeRoadFront) },
            { "muhtar",       (new Vector3(26f, 0, -15f),   GolgeRoadFront) },
            { "ayakkabici",   (new Vector3(42f, 0, -24f),   GolgeRoadFront) },
            { "demirci",      (new Vector3(-30f, 0, -17f),  GolgeSouthFront) },
            { "kasabali_evi", (new Vector3(0f, 0, -40f),    GolgeSouthFront) },
        };

        void BuildGolgeSehir(Transform town, TownData data)
        {
            var bed = Box("Zemin", town, new Vector3(0, -0.65f, 0), new Vector3(1400, 1, 1400), M.Get("grass_golge", new Color(0.09f, 0.12f, 0.09f), 0.15f, 0f, M.NoiseTexture));
            SetTiling(bed.GetComponent<Renderer>(), new Vector2(230, 230));
            Terrain = new TownTerrain(new Rect(-190f, -180f, 380f, 370f), new Rect(-85f, -72f, 170f, 150f), 2f, (x, z) => EdgeHills(x, z, 108f, 100f));

            // Çapraz ve kıvrımlı parke cadde (haritada sol üstten sağ alta)
            var main = Road(new[]
            {
                new Vector3(-72f, 0, 27f), new Vector3(-50f, 0, 14f), new Vector3(-32f, 0, 4f), new Vector3(-14f, 0, -8f),
                new Vector3(4f, 0, -18f), new Vector3(22f, 0, -30f), new Vector3(42f, 0, -39f), new Vector3(72f, 0, -50f)
            }, 7f, GroundKind.Cobble, 4f);

            // Çamurlu toprak yollar: kuzeydeki tarlalara, güneye ve batıya
            var dirtN = Road(new[] { new Vector3(-13f, 0, -6f), new Vector3(-13f, 0, 6f), new Vector3(-4f, 0, 16f), new Vector3(8f, 0, 26f), new Vector3(13f, 0, 38f), new Vector3(26f, 0, 49f), new Vector3(44f, 0, 60f) }, 4.2f, GroundKind.Mud);
            var dirtS = Road(new[] { new Vector3(-8f, 0, -13f), new Vector3(-14f, 0, -28f), new Vector3(-26f, 0, -42f), new Vector3(-34f, 0, -68f) }, 4.2f, GroundKind.Mud);
            var dirtW = Road(new[] { new Vector3(-34f, 0, 3f), new Vector3(-44f, 0, -10f), new Vector3(-49f, 0, -26f), new Vector3(-60f, 0, -44f) }, 3.8f, GroundKind.Mud);
            var dirtE = Road(new[] { new Vector3(13f, 0, 38f), new Vector3(28f, 0, 34f), new Vector3(46f, 0, 26f), new Vector3(62f, 0, 16f) }, 3.4f, GroundKind.Mud);
            Terrain.AddPatch(-48f, 4f, 7f, GroundKind.Mud, 0.9f); // olay yeri çamuru

            foreach (var def in data.Buildings)
            {
                def.Size = RuralBuildings.SizeFor(def.Key);
                if (GolgePlan.TryGetValue(def.Key, out var plan)) LinkDoor(plan.pos, plan.yaw, def.Size);
            }

            Track(Terrain.Build(town, new GroundPalette
            {
                Grass = new Color(0.15f, 0.195f, 0.125f),
                Mud = new Color(0.25f, 0.205f, 0.155f),
                Cobble = new Color(0.3f, 0.3f, 0.295f),
                Rock = new Color(0.22f, 0.22f, 0.21f),
                Wetness = 1f,
                MudSpread = 0.7f,
            }));

            var parent = Group("Binalar", town, Vector3.zero).transform;
            foreach (var def in data.Buildings)
            {
                var plan = GolgePlan.TryGetValue(def.Key, out var pl) ? pl : (pos: new Vector3((def.MapCenter.x - 50f) * 1.25f, 0, (50f - def.MapCenter.y) * 1.25f), yaw: 0f);
                def.Position = plan.pos;
                def.Yaw = plan.yaw;
                var inst = RuralBuildings.Build(def, parent, plan.pos, plan.yaw);
                if (def.Enterable) Buildings[def.NpcId] = inst; else DecorBuildings.Add(inst);
                _occupied.Add(plan.pos);
                if (def.Key != "manav" && def.Key != "demirci")
                    Woodpile(town, plan.pos + Quaternion.Euler(0, plan.yaw, 0) * new Vector3(def.Size.x / 2f + 1.1f, 0, 0.5f), plan.yaw + 90f);
            }

            // Haritadaki isimsiz evler: kümeler halinde, çoğu cadde gerisinde
            var houses = new[]
            {
                (21f, 27f, GolgeRoadFront), (38f, 22f, GolgeRoadFront), (52f, 12f, GolgeRoadFront), (-8f, 18f, GolgeRoadFront),
                (-55f, -1f, GolgeSouthFront), (-52f, -32f, GolgeSouthFront), (18f, -46f, GolgeSouthFront), (58f, -28f, GolgeRoadFront),
                (-24f, -33f, GolgeSouthFront), (32f, 6f, GolgeRoadFront), (-18f, 28f, GolgeRoadFront), (40f, -52f, GolgeSouthFront),
                (-32f, 27f, GolgeRoadFront), (2f, 31f, GolgeRoadFront), (48f, -7f, GolgeRoadFront), (-62f, 14f, GolgeRoadFront),
                (-42f, -46f, GolgeSouthFront), (8f, -58f, GolgeSouthFront), (28f, -58f, GolgeSouthFront), (22f, 16f, GolgeRoadFront),
                (58f, -8f, GolgeRoadFront), (-14f, -46f, GolgeSouthFront),
            };
            int variant = 1;
            foreach (var (x, z, yaw) in houses)
            {
                var p = new Vector3(x, 0, z);
                if (Free(p, 9f)) DecorHouse(parent, town, p, yaw + Random.Range(-10f, 10f), variant++);
            }

            // Tarlalar (kuzeydoğu ve güneybatı) ve çitler
            foreach (var f in new[] { (c: new Vector3(38f, 0, 42f), yaw: -18f), (c: new Vector3(-30f, 0, -56f), yaw: 12f), (c: new Vector3(62f, 0, 36f), yaw: -18f) })
            {
                var g = Group("Tarla", town, OnGround(f.c), f.yaw).transform;
                for (int r = 0; r < 9; r++)
                    Box("TarlaSırası", g, new Vector3(0, 0.08f, -7f + r * 1.7f), new Vector3(22f, 0.16f, 0.7f), M.Get("field", new Color(0.13f, 0.1f, 0.08f), 0.3f, 0f, M.NoiseTexture), collider: false);
                PropFactory.FencePost(g, new Vector3(0, 0, -8.5f), 0, 23f);
                PropFactory.FencePost(g, new Vector3(-11.5f, 0, 0), 90, 17f);
                PropFactory.FencePost(g, new Vector3(11.5f, 0, 0), 90, 17f);
                _occupied.Add(f.c);
            }
            foreach (var cart in new[] { (p: new Vector3(-18f, 0, -24f), yaw: 70f), (p: new Vector3(-14f, 0, 21f), yaw: 30f), (p: new Vector3(16f, 0, -34f), yaw: -60f) })
            {
                RuralBuildings.Cart(town, cart.p, cart.yaw);
                _occupied.Add(cart.p);
            }

            // Cadde fenerleri ve yürüyüş güzergahı
            var lamp = new Color(1f, 0.7f, 0.4f);
            LampsAlong(town, main, 13f, 4.6f, lamp);
            LampsAlong(town, dirtN, 22f, 3.2f, lamp);
            LampsAlong(town, dirtS, 24f, 3.2f, lamp);
            LampsAlong(town, dirtW, 26f, 3f, lamp);
            for (int i = 10; i < main.Count - 10; i += 14) WalkPoints.Add(main[i] + new Vector3(0, 0.05f, 1.6f));
            for (int i = main.Count - 11; i >= 10; i -= 14) WalkPoints.Add(main[i] + new Vector3(0, 0.05f, -1.6f));

            // Olay yeri: çam ormanı girişi (hikaye: "çam ormanı girişinde bir ceset bulundu")
            var crime = new Vector3(-48f, 0.05f, 4f);
            RuralCrimeScene(town, crime, 15f, data.LocalHelperName ?? "Bekçi Rıfat", null);
            _occupied.Add(crime);
            PlayerSpawn = new Vector3(-38f, 0.1f, 9.5f);
            PlayerSpawnRotation = Quaternion.LookRotation(crime - PlayerSpawn);

            // Yoğun çam ormanı: haritanın kuzeyi, kenarları ve caddenin arkası
            var forest = Group("ÇamOrmanı", town, Vector3.zero).transform;
            bool OutsideVillage(Vector3 p) => new Vector2(p.x / 66f, (p.z + 6f) / 44f).sqrMagnitude > 1f;
            PineClusters(forest, 22, () => new Vector3(Random.Range(-70f, 10f), 0, Random.Range(34f, 90f)), OutsideVillage, 1.5f, 2.9f);
            PineClusters(forest, 42, () =>
            {
                float a = Random.value * Mathf.PI * 2f;
                return new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * Random.Range(78f, 165f);
            }, OutsideVillage, 1.6f, 3f, 12f);
            PineClusters(forest, 8, () => new Vector3(Random.Range(-60f, 60f), 0, Random.Range(-62f, 20f)), p => Vector2.Distance(new Vector2(p.x, p.z), new Vector2(crime.x, crime.z)) > 9f, 1.1f, 1.9f, 6f);
            for (int i = 0; i < 16; i++)
            {
                var p = new Vector3(Random.Range(-55f, 55f), 0, Random.Range(-45f, 30f));
                if (!Free(p, 8f)) continue;
                PropFactory.Tree(forest, p, Random.Range(0.9f, 1.3f));
                _occupied.Add(p);
            }
            Mountains(town, new Color(0.13f, 0.16f, 0.15f), 240f, 290f, 40f, 70f);
            SpawnRuralWalkers(town, WalkPoints, 6);
            Effects.GroundFog(town, new Vector3(0, 1.1f, 0), new Vector3(120, 0.5f, 90), 90, 0.2f);
            Effects.GroundFog(town, new Vector3(-30f, 2f, 40f), new Vector3(110, 3f, 50), 40, 0.22f);
            RuralBoundary(town, 70f, -62f, 56f);
            SetIntro(crime, new Vector3(55f, 42f, -85f));
        }

        // =================================================================
        //  LEVEL 3 — SİSÖREN (sisoren_map_v5.jpg)
        // =================================================================
        static float SS(float a, float b, float v) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, v));

        /// <summary>Yamaç: güneyde düzlük, kuzeye doğru kayalıklarla ayrılmış üç basamak, arkada sarp dağ.</summary>
        static float SisorenHeight(float x, float z)
        {
            float warp = (Mathf.PerlinNoise(x * 0.033f + 7f, 3.1f) - 0.5f) * 11f + (Mathf.PerlinNoise(x * 0.11f, z * 0.11f + 4f) - 0.5f) * 3.5f;
            float q = z + warp;
            float y = 4f * SS(-32f, -15f, q);
            y += 5f * SS(-13f, -9f, q);
            y += 7f * SS(12.5f, 16f, q);
            y += 8f * SS(25.5f, 29f, q);
            y += 54f * SS(46f, 112f, q);
            // Yan kayalıklar: kasabayı iki yandan sıkıştırır (batı daha açık, ormanlı)
            y += 36f * SS(62f, 120f, x) * (0.5f + Mathf.PerlinNoise(z * 0.03f, 2f));
            y += 26f * SS(70f, 135f, -x) * (0.5f + Mathf.PerlinNoise(z * 0.03f, 9f));
            // Kaya pürüzü yalnız yamaçta: düzlük yürünebilir kalır
            float rough = SS(-20f, 0f, q);
            y += (Mathf.PerlinNoise(x * 0.085f + 31f, z * 0.085f + 2f) - 0.5f) * 3.2f * rough;
            y += (Mathf.PerlinNoise(x * 0.26f + 3f, z * 0.26f + 13f) - 0.5f) * 1.1f * rough;
            return y;
        }

        // x, y (zemin), z, cephe açısı: haritada binaların hepsi vadiye, güneye doğru bakar
        static readonly Dictionary<string, (Vector3 pos, float yaw)> SisorenPlan = new Dictionary<string, (Vector3, float)>
        {
            { "telgrafhane",    (new Vector3(6f, 24f, 37f),    8f) },
            { "kahvehane",      (new Vector3(23f, 24f, 36f),   -6f) },
            { "sinema",         (new Vector3(38f, 16f, 21f),   -14f) },
            { "bakkal",         (new Vector3(-8f, 9f, 5f),     16f) },
            { "sahaf",          (new Vector3(5f, 9f, 3f),      6f) },
            { "muhtarlik",      (new Vector3(20f, 9f, 2f),     -4f) },
            { "tutuncu",        (new Vector3(39f, 9f, -5f),    -12f) },
            { "ahir",           (new Vector3(-29f, 2.4f, -20f), 18f) },
            { "tupcu",          (new Vector3(20f, 0.8f, -31f), -6f) },
            { "hurdaci",        (new Vector3(44f, 0.5f, -36f), -16f) },
            { "kasabali_evi_1", (new Vector3(-47f, 0.5f, -36f), 22f) },
            { "kasabali_evi_2", (new Vector3(-7f, 0.2f, -45f), 10f) },
            { "kasabali_evi_3", (new Vector3(-24f, 9f, 8f),    20f) },
        };

        void BuildSisoren(Transform town, TownData data)
        {
            var bed = Box("Zemin", town, new Vector3(0, -0.65f, 0), new Vector3(1400, 1, 1400), M.Get("grass_sisoren", new Color(0.1f, 0.14f, 0.11f), 0.15f, 0f, M.NoiseTexture));
            SetTiling(bed.GetComponent<Renderer>(), new Vector2(230, 230));
            Terrain = new TownTerrain(new Rect(-170f, -120f, 340f, 300f), new Rect(-78f, -70f, 156f, 130f), 1.25f, SisorenHeight);

            // Bina zeminleri
            foreach (var def in data.Buildings)
            {
                def.Size = RuralBuildings.SizeFor(def.Key);
                if (!SisorenPlan.TryGetValue(def.Key, out var plan)) continue;
                Terrain.AddPad(plan.pos + Quaternion.Euler(0, plan.yaw, 0) * new Vector3(0, 0, -1.2f), def.Size.x / 2f + 2.2f, def.Size.z / 2f + 3f, plan.yaw, 5f);
            }
            // Olay yeri: muhtarlık önünde düzlük
            var crimeBase = new Vector3(11f, 9f, -9.5f);
            Terrain.AddPad(crimeBase, 8f, 6f, 0f, 4.5f);

            // Ana patika: düzlükten kıvrılarak orta basamağa, oradan üst basamaklara
            var climb = Road(new[]
            {
                new Vector3(-1f, 0.1f, -58f), new Vector3(0f, 0.3f, -44f), new Vector3(2f, 0.8f, -34f), new Vector3(3f, 2.2f, -25f),
                new Vector3(0f, 4.4f, -18f), new Vector3(-2f, 6.8f, -13f), new Vector3(-1f, 9f, -7.5f)
            }, 4.6f, GroundKind.Mud, 5f);
            var terrace = Road(new[] { new Vector3(-1f, 9f, -7.5f), new Vector3(10f, 9f, -3f), new Vector3(21f, 9f, -5f), new Vector3(30f, 9f, -7f) }, 4.8f, GroundKind.Mud, 4f);
            var upper = Road(new[]
            {
                new Vector3(30f, 9f, -7f), new Vector3(31f, 9.6f, 0f), new Vector3(31f, 11f, 7f), new Vector3(30.5f, 13.4f, 12.5f),
                new Vector3(29f, 16f, 18f), new Vector3(27f, 18.4f, 23f), new Vector3(23f, 21f, 27f), new Vector3(16f, 23.6f, 29.5f), new Vector3(10f, 24f, 29.5f)
            }, 4f, GroundKind.Mud, 4.5f);
            var summit = Road(new[] { new Vector3(10f, 24f, 29.5f), new Vector3(1f, 24f, 29.5f), new Vector3(-6f, 24f, 31f) }, 3.6f, GroundKind.Mud, 3.5f);
            var summitEast = Road(new[] { new Vector3(16f, 23.6f, 29.5f), new Vector3(24f, 24f, 29f), new Vector3(33f, 24f, 29f) }, 3.6f, GroundKind.Mud, 3.5f);
            var westMid = Road(new[] { new Vector3(-1f, 9f, -7.5f), new Vector3(-13f, 9f, -3f), new Vector3(-24f, 9f, 0f), new Vector3(-34f, 8.5f, 2f) }, 3.8f, GroundKind.Mud, 4f);
            var lowerW = Road(new[] { new Vector3(3f, 2.2f, -25f), new Vector3(-12f, 1.8f, -28f), new Vector3(-27f, 2.2f, -29f), new Vector3(-40f, 1f, -41f), new Vector3(-54f, 0.5f, -46f) }, 3.8f, GroundKind.Mud, 4f);
            var lowerE = Road(new[] { new Vector3(2f, 0.8f, -34f), new Vector3(14f, 0.7f, -39f), new Vector3(30f, 0.6f, -42f), new Vector3(46f, 0.4f, -44f), new Vector3(60f, 0.2f, -50f) }, 3.8f, GroundKind.Mud, 4f);
            var sinemaLink = Road(new[] { new Vector3(30.5f, 13.4f, 12.5f), new Vector3(35f, 15f, 13.5f), new Vector3(38f, 16f, 15f) }, 3.2f, GroundKind.Mud, 3f);

            foreach (var def in data.Buildings)
                if (SisorenPlan.TryGetValue(def.Key, out var plan) && def.Key != "sinema") LinkDoor(plan.pos, plan.yaw, def.Size);

            Track(Terrain.Build(town, new GroundPalette
            {
                Grass = new Color(0.16f, 0.22f, 0.16f),
                Mud = new Color(0.215f, 0.185f, 0.135f),
                Cobble = new Color(0.25f, 0.25f, 0.22f),
                Rock = new Color(0.17f, 0.2f, 0.17f),
                Wetness = 0.18f,
                MudSpread = 0f,
            }));

            // Binalar
            var parent = Group("Binalar", town, Vector3.zero).transform;
            foreach (var def in data.Buildings)
            {
                var plan = SisorenPlan.TryGetValue(def.Key, out var pl) ? pl : (pos: OnGround(new Vector3((def.MapCenter.x - 50f) * 1.3f, 0, (50f - def.MapCenter.y) * 1.15f)), yaw: 0f);
                def.Position = plan.pos;
                def.Yaw = plan.yaw;
                var inst = RuralBuildings.Build(def, parent, plan.pos, plan.yaw);
                if (def.Enterable) Buildings[def.NpcId] = inst; else DecorBuildings.Add(inst);
                _occupied.Add(plan.pos);
            }

            // Telgraf direkleri: zirveden yamaç boyunca aşağı
            var poles = new List<Vector3>();
            foreach (var q in new[] { new Vector2(-6f, 41f), new Vector2(4f, 43f), new Vector2(15f, 42f), new Vector2(29f, 41f), new Vector2(41f, 36f), new Vector2(50f, 25f), new Vector2(52f, 10f), new Vector2(54f, -6f) })
                poles.Add(OnGround(new Vector3(q.x, 0, q.y)));
            var wood = M.Wood(new Color(0.25f, 0.18f, 0.12f));
            for (int i = 0; i < poles.Count; i++)
            {
                var p = poles[i];
                Cyl("TelgrafDireği", town, p + Vector3.up * 3.5f, new Vector3(0.18f, 3.5f, 0.18f), wood);
                Box("Travers", town, p + Vector3.up * 6.6f, new Vector3(1.4f, 0.1f, 0.1f), wood, collider: false);
                if (i == 0) continue;
                foreach (var dx in new[] { -0.6f, 0.6f })
                {
                    var a = poles[i - 1] + new Vector3(dx, 6.65f, 0); var b = p + new Vector3(dx, 6.65f, 0);
                    var d = b - a;
                    var wire = Box("Tel", town, (a + b) / 2f - Vector3.up * 0.2f, new Vector3(0.02f, 0.02f, d.magnitude), Iron(), collider: false);
                    wire.transform.rotation = Quaternion.LookRotation(d.normalized);
                }
            }

            // Fenerler (haritadaki yeşilimsi lambalar)
            var lampCol = new Color(0.75f, 1f, 0.62f);
            LampsAlong(town, climb, 13f, 3.3f, lampCol);
            LampsAlong(town, terrace, 13f, 3.4f, lampCol);
            LampsAlong(town, upper, 11f, 3f, lampCol);
            LampsAlong(town, summitEast, 11f, 2.8f, lampCol);
            LampsAlong(town, westMid, 13f, 2.9f, lampCol);
            LampsAlong(town, lowerW, 16f, 2.9f, lampCol);
            LampsAlong(town, lowerE, 16f, 2.9f, lampCol);

            // Yürüyüş güzergahları: alt düzlük ve orta basamak (kapalı döngü)
            var lower = new List<Vector3>();
            for (int i = lowerW.Count - 8; i > 0; i -= 12) lower.Add(lowerW[i] + Vector3.up * 0.1f);
            for (int i = 0; i < lowerE.Count - 8; i += 12) lower.Add(lowerE[i] + Vector3.up * 0.1f);
            lower.Add(OnGround(new Vector3(30f, 0, -48f), 0.1f));
            lower.Add(OnGround(new Vector3(6f, 0, -50f), 0.1f));
            lower.Add(OnGround(new Vector3(-24f, 0, -48f), 0.1f));
            var middle = new List<Vector3>();
            foreach (var q in new[] { new Vector2(-24f, -2f), new Vector2(-10f, -4.5f), new Vector2(4f, -6f), new Vector2(26f, -9f), new Vector2(30f, -5f), new Vector2(14f, -1.5f), new Vector2(-8f, -1.5f) })
                middle.Add(OnGround(new Vector3(q.x, 0, q.y), 0.1f));
            WalkPoints.AddRange(lower);

            // Olay yeri: muhtarlık önü
            var crime = OnGround(crimeBase, 0.05f);
            RuralCrimeScene(town, crime, -10f, data.LocalHelperName ?? "Tüccar İlyas", null);
            _occupied.Add(crime);
            // Olay yerinin bulunduğu basamakta, orta sokakta doğar (eskiden alt yamaçta, yüzü 5 m'lik basamağa dönüktü)
            PlayerSpawn = OnGround(new Vector3(-2f, 0, -3f), 0.15f);
            var look = crime - PlayerSpawn; look.y = 0f;
            PlayerSpawnRotation = Quaternion.LookRotation(look);

            // Kayalıklar: basamak yüzlerinde gerçek taş kütleleri
            var rockMat = M.Get("cliff_rock_lit", new Color(0.19f, 0.2f, 0.18f), 0.14f, 0f, M.NoiseTexture);   // kapkara değil: yosunlu gri taş
            var rocks = Group("Kayalar", town, Vector3.zero).transform;
            int placed = 0;
            for (int i = 0; i < 1400 && placed < 240; i++)
            {
                var p = new Vector3(Random.Range(-75f, 75f), 0, Random.Range(-34f, 62f));
                float slope = Terrain.SlopeDegrees(p.x, p.z);
                if (slope < 26f || !Free(p, 2.6f)) continue;
                float s = Random.value < 0.18f ? Random.Range(2.6f, 4.4f) : Random.Range(0.7f, 2.2f);
                var r = TownTerrain.Rock("Kaya", rocks, OnGround(p, s * 0.1f), new Vector3(s * Random.Range(1f, 1.7f), s * Random.Range(0.7f, 1.1f), s * Random.Range(1f, 1.5f)), rockMat, placed, s > 3f);
                r.transform.localRotation = Quaternion.Euler(Random.Range(-14f, 14f), Random.Range(0f, 360f), Random.Range(-14f, 14f));
                placed++;
            }
            // Yamaç çitleri (haritada basamak kenarlarında)
            foreach (var f in new[] { (x: 18f, z: 25f, yaw: 8f, len: 12f), (x: -10f, z: -11f, yaw: -6f, len: 9f), (x: 22f, z: -14f, yaw: 4f, len: 14f), (x: -32f, z: -14f, yaw: 20f, len: 12f), (x: 12f, z: 13f, yaw: -8f, len: 10f) })
                if (Terrain.SlopeDegrees(f.x, f.z) < 42f) PropFactory.FencePost(town, OnGround(new Vector3(f.x, 0, f.z)), f.yaw, f.len);

            // İsimsiz evler: haritanın sağındaki ve solundaki yamaç kulübeleri
            int variant = 2;
            foreach (var h in new[] { (x: -32f, y: 9.2f, z: 20f, yaw: 22f), (x: 52f, y: 14f, z: 12f, yaw: -20f), (x: 56f, y: 3.5f, z: -19f, yaw: -22f), (x: -60f, y: 2f, z: -14f, yaw: 26f), (x: -14f, y: 15f, z: 20f, yaw: 12f) })
            {
                var p = new Vector3(h.x, h.y, h.z);
                if (!Free(p, 8f)) continue;
                DecorHouse(parent, town, OnGround(p), h.yaw, variant++);
            }

            // Çam ormanı: yamaçlar ve dağ
            var forest = Group("Yamaç", town, Vector3.zero).transform;
            bool Planted(Vector3 p) => Terrain.SlopeDegrees(p.x, p.z) < 44f;
            PineClusters(forest, 16, () => new Vector3(Random.Range(-78f, -36f), 0, Random.Range(-8f, 56f)), Planted, 1.3f, 2.5f, 9f);
            PineClusters(forest, 14, () => new Vector3(Random.Range(-40f, 56f), 0, Random.Range(44f, 80f)), Planted, 1.3f, 2.4f, 9f);
            PineClusters(forest, 8, () => new Vector3(Random.Range(52f, 80f), 0, Random.Range(-10f, 46f)), Planted, 1.3f, 2.2f, 8f);
            PineClusters(forest, 34, () =>
            {
                float a = Random.value * Mathf.PI * 2f;
                return new Vector3(Mathf.Sin(a) * Random.Range(84f, 160f), 0, Mathf.Cos(a) * Random.Range(70f, 150f));
            }, Planted, 1.6f, 3f, 12f);
            PineClusters(forest, 7, () => new Vector3(Random.Range(-74f, -44f), 0, Random.Range(-60f, -18f)), Planted, 1.2f, 2f, 7f);
            Mountains(town, new Color(0.15f, 0.19f, 0.18f), 200f, 260f, 70f, 120f);

            SpawnRuralWalkers(town, lower, 5);
            SpawnRuralWalkers(town, middle, 4);
            Effects.GroundFog(town, new Vector3(0, 2.5f, -28f), new Vector3(120, 4f, 44), 70, 0.2f);
            Effects.GroundFog(town, new Vector3(0, 12f, 6f), new Vector3(110, 4f, 34), 60, 0.2f);
            Effects.GroundFog(town, new Vector3(0, 29f, 42f), new Vector3(130, 6f, 34), 50, 0.26f);
            RuralBoundary(town, 70f, -64f, 50f);
            SetIntro(crime, new Vector3(-10f, 42f, -105f));
        }

        static Material Iron() => M.Get("iron", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.7f);

        void Mountains(Transform t, Color col, float rMin, float rMax, float hMin, float hMax)
        {
            var rock = M.Get("mountain_" + ColorUtility.ToHtmlStringRGB(col), col, 0.1f, 0f, M.NoiseTexture);
            for (int i = 0; i < 16; i++)
            {
                float a = (i / 16f) * Mathf.PI * 2f + Random.value * 0.2f;
                var p = new Vector3(Mathf.Sin(a), -1f, Mathf.Cos(a)) * Random.Range(rMin, rMax);
                float w = Random.Range(90f, 140f);
                HipRoof("Dağ", t, p, new Vector3(w, Random.Range(hMin, hMax), w * 0.8f), rock, Random.Range(0f, 0.3f), Random.Range(0, 360f), 0f);
            }
        }

        void SpawnRuralWalkers(Transform t, List<Vector3> route, int count)
        {
            if (route == null || route.Count < 2) return;
            var parent = Group("Kasabalılar", t, Vector3.zero).transform;
            for (int i = 0; i < count; i++) Townsfolk.CreateWalker(parent, route, i * route.Count / count);
        }
    }
}
