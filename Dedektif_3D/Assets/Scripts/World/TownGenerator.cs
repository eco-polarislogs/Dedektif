using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// "Gizemli Kasaba"yı web haritasına göre Runtime'da inşa eder (town_map_generated.png):
    /// sisli parke kavşak, çevresinde Eczane / Kasap / Terzi / Muhtarlık / Karakol, kuzeye çıkan parke yol ve çiftlikler,
    /// iki yandan kıvrılan toprak yollar, kümelenmiş evler ve yön tabelaları. Yerleşim harita koordinatlarından gelir.
    /// Meydan merkezi (0,0,0), +Z haritanın kuzeyi; haritada %1 yaklaşık 1 metredir.
    /// </summary>
    public partial class TownGenerator : MonoBehaviour
    {
        /// <summary>Olay yeri şeridinin görünmez engeli: kasabalıları durdurur, dedektif (Ignore Raycast katmanı) geçer.</summary>
        public const int NpcBarrierLayer = 12;

        public readonly Dictionary<int, BuildingGenerator.BuildingInstance> Buildings = new Dictionary<int, BuildingGenerator.BuildingInstance>();
        public readonly List<BuildingGenerator.BuildingInstance> DecorBuildings = new List<BuildingGenerator.BuildingInstance>();
        public readonly Dictionary<int, InteriorGenerator.InteriorInstance> Interiors = new Dictionary<int, InteriorGenerator.InteriorInstance>();
        /// <summary>Açık havadaki deliller (Karaorman orman noktaları, Yıkıkköy'de gölün vurduğu defter).</summary>
        public readonly Dictionary<int, GameObject> OutdoorClues = new Dictionary<int, GameObject>();
        /// <summary>Karaorman: orman noktalarının dünya konumu ve başlığı (sis adımı ve gece çizelgesi için).</summary>
        public readonly Dictionary<string, Vector3> NodePositions = new Dictionary<string, Vector3>();
        /// <summary>Yıkıkköy gölü: taşkın eşiklerinde yükselir.</summary>
        public Transform Lake { get; private set; }

        public Vector3 PlayerSpawn { get; private set; }
        public Quaternion PlayerSpawnRotation { get; private set; }
        public Vector3 HelperPosition { get; private set; }
        public Vector3 CrimeScene { get; private set; }

        /// <summary>"Kasabaya İniş" sinematiği: kuzeyden meydana süzülen kamera yolu (konum, bakış hedefi).</summary>
        public readonly List<Vector3> IntroPath = new List<Vector3>();
        public readonly List<Vector3> IntroLook = new List<Vector3>();
        /// <summary>Splash/Bölge haritası/Hikaye sırasında arkada yavaşça dönen kamera için merkez.</summary>
        public Vector3 IdleOrbitCenter => new Vector3(0, 3, 0);

        /// <summary>Kasabalıların yürüdüğü güzergah noktaları.</summary>
        public readonly List<Vector3> WalkPoints = new List<Vector3>();

        static readonly Vector3 InteriorOrigin = new Vector3(0, -300f, 0); // İç mekanlar yerin altında, kasabadan görünmez

        readonly List<Vector3> _occupied = new List<Vector3>();
        readonly List<GameObject> _generated = new List<GameObject>();
        public TownData Data { get; private set; }

        /// <summary>Bu kasabanın arazisi (yükseklik sorguları için).</summary>
        public TownTerrain Terrain { get; private set; }

        /// <summary>Bu kasabaya ait üretilmiş objeyi kaydet (kasaba değişince silinir).</summary>
        public void Track(GameObject go) { if (go != null) _generated.Add(go); }

        /// <summary>Önceki kasabayı tamamen kaldırır (Level değişiminde).</summary>
        public void Clear()
        {
            foreach (var go in _generated) if (go != null) Destroy(go);
            _generated.Clear();
            Buildings.Clear(); DecorBuildings.Clear(); Interiors.Clear(); OutdoorClues.Clear(); NodePositions.Clear(); Lake = null;
            IntroPath.Clear(); IntroLook.Clear(); WalkPoints.Clear(); _occupied.Clear();
            Terrain?.Release();
            Terrain = null;
        }

        public void Generate(TownData data)
        {
            Clear();
            Data = data;
            SignMaker.Off = data.Id == "karaorman";   // ormanda tabela yok: kulübe, kamp ve hızar
            Random.InitState(data.Seed);
            var world = transform;
            var town = Group("Kasaba", world, Vector3.zero).transform;
            Track(town.gameObject);
            if (data.Id != "gizemli")
            {
                if (data.Id == "golge_sehir") BuildGolgeSehir(town, data);
                else if (data.Id == "yikikkoy") BuildYikikkoy(town, data);
                else if (data.Id == "karaorman") BuildKaraorman(town, data);
                else BuildSisoren(town, data);
                if (data.Id == "golge_sehir" || data.Id == "sisoren") BuildCemetery(town, data);
                PopulateLife(town, data);
                BuildInteriors(world, data);
                return;
            }

            BuildGizemliGround(town);
            BuildBuildings(town);
            BuildCrimeScene(town);
            BuildHouses(town);
            BuildFarmsAndLandmarks(town);
            BuildStreetFurniture(town);
            BuildNature(town);
            BuildBoundary(town);
            SpawnWalkers(town);
            BuildCemetery(town, data);
            PopulateLife(town, data);
            Effects.GroundFog(town, new Vector3(0, 1.1f, -2f), new Vector3(52, 0.5f, 42), 80, 0.26f);
            Effects.GroundFog(town, new Vector3(0, 1.1f, 6f), new Vector3(120, 0.5f, 110), 60, 0.16f);

            BuildInteriors(world, data);

            PlayerSpawn = new Vector3(-1.5f, 0.1f, -16f);
            PlayerSpawnRotation = Quaternion.LookRotation(CrimeScene - PlayerSpawn);
            BuildIntroPath();
        }

        void BuildInteriors(Transform world, TownData data)
        {
            var interiors = Group("İçMekanlar", world, InteriorOrigin).transform;
            Track(interiors.gameObject);
            int i = 0;
            foreach (var def in data.Buildings)
            {
                if (!def.Enterable) continue;
                Interiors[def.NpcId] = InteriorGenerator.Build(def, interiors, new Vector3((i - 2) * 30f, 0, 0));
                i++;
            }
        }

        bool Free(Vector3 p, float r)
        {
            foreach (var o in _occupied) if ((new Vector2(o.x - p.x, o.z - p.z)).magnitude < r) return false;
            return true;
        }

        /// <summary>Zemin yüksekliği (arazi kurulmadan önce 0).</summary>
        float G(float x, float z) => Terrain != null ? Terrain.Height(x, z) : 0f;

        /// <summary>Noktayı zemine oturtur.</summary>
        Vector3 OnGround(Vector3 p, float up = 0f) { p.y = G(p.x, p.z) + up; return p; }

        /// <summary>Ön cephe (yerel -Z) verilen yöne bakacak açı. Harita yönleriyle: (0,-1) güney, (1,-1) güneydoğu.</summary>
        static float FacingYaw(float dirX, float dirZ) => Mathf.Atan2(-dirX, -dirZ) * Mathf.Rad2Deg;

        /// <summary>Yolu araziye ekler ve üstüne ev kurulmasın diye işaretler.</summary>
        List<Vector3> Road(Vector3[] control, float width, GroundKind kind, float falloff = 3.5f)
        {
            var pts = Terrain.AddRoad(control, width, kind, true, falloff);
            for (int i = 0; i < pts.Count; i += 4) _occupied.Add(pts[i]);
            return pts;
        }

        /// <summary>Yol boyunca, sırayla iki yana fener dikmek için.</summary>
        void LampsAlong(Transform parent, List<Vector3> road, float every, float offset, Color color)
        {
            float next = every * 0.5f, walked = 0f;
            bool left = false;
            for (int i = 1; i < road.Count - 1; i++)
            {
                walked += Vector3.Distance(road[i - 1], road[i]);
                if (walked < next) continue;
                next += every;
                var dir = road[i + 1] - road[i - 1]; dir.y = 0f;
                if (dir.sqrMagnitude < 0.001f) continue;
                var side = Vector3.Cross(Vector3.up, dir.normalized) * (left ? -offset : offset);
                left = !left;
                var p = road[i] + side;
                if (!Free(p, 2.2f)) continue;
                PropFactory.StreetLamp(parent, OnGround(p), color);
                _occupied.Add(p);
            }
        }

        // =================================================================
        //  ZEMİN VE YOLLAR (town_map_generated.png)
        // =================================================================
        /// <summary>Haritadaki dış tepeler: kasaba içi düzdür, sınırın ötesinde arazi yumuşakça yükselir.</summary>
        static float EdgeHills(float x, float z, float rx, float rz, float cz = 0f)
        {
            float dz = z - cz;
            float r = Mathf.Sqrt(x * x / (rx * rx) + dz * dz / (rz * rz));
            float k = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f, 1.9f, r));
            return k * (4f + Mathf.PerlinNoise(x * 0.018f + 9f, z * 0.018f + 4f) * 18f);
        }

        // Harita konumları: x = %u - 50, z = 50 - %v (town_map_generated.png)
        static readonly Dictionary<string, (Vector3 pos, float yaw)> GizemliPlan = new Dictionary<string, (Vector3, float)>
        {
            { "eczane",    (new Vector3(-26f, 0, 2f),    FacingYaw(0.82f, -0.57f)) },
            { "kasap",     (new Vector3(-12f, 0, 14f),   FacingYaw(0.55f, -0.83f)) },
            { "terzi",     (new Vector3(12f, 0, 14f),    FacingYaw(-0.5f, -0.86f)) },
            { "muhtarlik", (new Vector3(26f, 0, 9f),     FacingYaw(-0.62f, -0.78f)) },
            { "karakol",   (new Vector3(28f, 0, -10f),   FacingYaw(-0.9f, -0.42f)) },
            // Haritanın altındaki iki bina: cepheleri güneye inen parke yola bakar
            { "kahvehane", (new Vector3(-12.5f, 0, -24f), FacingYaw(1f, 0f)) },
            { "bakkal",    (new Vector3(12.5f, 0, -25f),  FacingYaw(-1f, 0f)) },
        };

        List<Vector3> _gizemliLeft, _gizemliRight;

        void BuildGizemliGround(Transform t)
        {
            var g = Box("Zemin", t, new Vector3(0, -0.65f, 0), new Vector3(1400, 1, 1400), M.Get("grass_dark", new Color(0.09f, 0.12f, 0.1f), 0.15f, 0f, M.NoiseTexture));
            SetTiling(g.GetComponent<Renderer>(), new Vector2(230, 230));

            Terrain = new TownTerrain(new Rect(-190f, -190f, 380f, 400f), new Rect(-85f, -75f, 170f, 170f), 2f, (x, z) => EdgeHills(x, z, 112f, 118f, 8f));

            // Sisli kavşak: düzensiz parke yüzey (daire değil)
            Terrain.AddPatch(-1f, -3f, 15.5f, GroundKind.Cobble);
            Terrain.AddPatch(-12f, 1f, 10f, GroundKind.Cobble);
            Terrain.AddPatch(12f, 0f, 11f, GroundKind.Cobble);
            Terrain.AddPatch(20f, -7f, 7.5f, GroundKind.Cobble);
            Terrain.AddPatch(-3f, 7f, 7f, GroundKind.Cobble);
            Terrain.AddPatch(7f, 6f, 6f, GroundKind.Cobble);

            // Parke yollar
            var north = Road(new[] { new Vector3(0, 0, 8), new Vector3(1.5f, 0, 24), new Vector3(-0.5f, 0, 38), new Vector3(2f, 0, 56), new Vector3(0, 0, 86) }, 6.5f, GroundKind.Cobble);
            var south = Road(new[] { new Vector3(0, 0, -14), new Vector3(-0.5f, 0, -30), new Vector3(1f, 0, -46), new Vector3(0, 0, -74) }, 6.5f, GroundKind.Cobble);
            var southWest = Road(new[] { new Vector3(-12f, 0, -10), new Vector3(-23f, 0, -19), new Vector3(-30f, 0, -32), new Vector3(-29f, 0, -50), new Vector3(-34f, 0, -74) }, 5.5f, GroundKind.Cobble);
            var southEast = Road(new[] { new Vector3(18f, 0, -13), new Vector3(30f, 0, -24), new Vector3(42f, 0, -36), new Vector3(46f, 0, -56), new Vector3(52f, 0, -74) }, 5.5f, GroundKind.Cobble);

            // İki yandan kıvrılan toprak yollar (haritadaki büyük S kıvrımları)
            _gizemliLeft = Road(new[]
            {
                new Vector3(-20f, 0, -14), new Vector3(-30f, 0, -11), new Vector3(-41f, 0, -6), new Vector3(-46f, 0, 7),
                new Vector3(-38f, 0, 21), new Vector3(-26f, 0, 33), new Vector3(-13f, 0, 42), new Vector3(-1f, 0, 47)
            }, 4.6f, GroundKind.Mud);
            _gizemliRight = Road(new[]
            {
                new Vector3(1f, 0, 50), new Vector3(14f, 0, 45), new Vector3(28f, 0, 36), new Vector3(43f, 0, 20),
                new Vector3(47f, 0, 2), new Vector3(43f, 0, -11), new Vector3(33f, 0, -20)
            }, 4.6f, GroundKind.Mud);
            Road(new[] { new Vector3(-46f, 0, 7), new Vector3(-58f, 0, 8), new Vector3(-74f, 0, 3) }, 3.4f, GroundKind.Mud);
            Road(new[] { new Vector3(47f, 0, 2), new Vector3(60f, 0, 6), new Vector3(74f, 0, 3) }, 3.4f, GroundKind.Mud);
            Road(new[] { new Vector3(-26f, 0, 33), new Vector3(-36f, 0, 42), new Vector3(-50f, 0, 58) }, 3.2f, GroundKind.Mud);
            Road(new[] { new Vector3(28f, 0, 36), new Vector3(38f, 0, 48), new Vector3(46f, 0, 62) }, 3.2f, GroundKind.Mud);

            // Dükkân kapılarını parkeye bağla
            foreach (var def in GameData.Buildings)
            {
                if (!GizemliPlan.TryGetValue(def.Key, out var plan)) continue;
                var door = plan.pos + Quaternion.Euler(0, plan.yaw, 0) * new Vector3(0, 0, -def.Size.z / 2f - 2.2f);
                Terrain.AddLink(door, 3.4f, GroundKind.Cobble);
            }

            var ground = Terrain.Build(t, new GroundPalette
            {
                Grass = new Color(0.1f, 0.135f, 0.125f),
                Mud = new Color(0.17f, 0.15f, 0.14f),
                Cobble = new Color(0.25f, 0.26f, 0.285f),
                Rock = new Color(0.22f, 0.23f, 0.25f),
                Wetness = 0.85f,
                MudSpread = 0.45f,
            });
            Track(ground);

            var roads = Group("YolKenarı", t, Vector3.zero).transform;
            var lamp = new Color(1f, 0.72f, 0.42f);
            LampsAlong(roads, north, 15f, 4.4f, lamp);
            LampsAlong(roads, south, 15f, 4.4f, lamp);
            LampsAlong(roads, southWest, 18f, 3.9f, lamp);
            LampsAlong(roads, southEast, 18f, 3.9f, lamp);
            LampsAlong(roads, _gizemliLeft, 26f, 3.4f, lamp);
            LampsAlong(roads, _gizemliRight, 26f, 3.4f, lamp);

            // Yön tabelaları (haritadaki gibi yol ağızlarında)
            TownProps.Signpost(roads, new Vector3(-5.5f, 0, 58f), 0, "GÖLGEŞEHİR", "SİSÖREN");
            TownProps.Signpost(roads, new Vector3(5.5f, 0, 70f), 0, "SİSÖREN", "YIKIKKÖY");
            TownProps.Signpost(roads, new Vector3(-27f, 0, -40f), 180, "DARSOKAK", "MEYDAN");
            TownProps.Signpost(roads, new Vector3(49f, 0, -42f), 180, "KARAORMAN", "MEYDAN");
            TownProps.Signpost(roads, new Vector3(-50f, 0, 11f), 90, "GÖLGEŞEHİR");
            TownProps.Signpost(roads, new Vector3(52f, 0, 8f), -90, "YIKIKKÖY");
            TownProps.Signpost(roads, new Vector3(-5f, 0, -44f), 180, "GİZEMLİ KASABA", "MEYDAN");

            // Kasabalılar için kapalı güzergah: batı toprak yolu, kuzey, doğu toprak yolu, kavşağın güneyi
            for (int i = 0; i < _gizemliLeft.Count; i += 8) WalkPoints.Add(_gizemliLeft[i] + Vector3.up * 0.05f);
            for (int i = 0; i < _gizemliRight.Count; i += 8) WalkPoints.Add(_gizemliRight[i] + Vector3.up * 0.05f);
            WalkPoints.Add(new Vector3(20f, 0.05f, -17f));
            WalkPoints.Add(new Vector3(4f, 0.05f, -17.5f));
            WalkPoints.Add(new Vector3(-10f, 0.05f, -15f));
        }

        // =================================================================
        //  BİNALAR (harita konumlarında)
        // =================================================================
        void BuildBuildings(Transform t)
        {
            var parent = Group("Dükkânlar", t, Vector3.zero).transform;
            foreach (var def in GameData.Buildings)
            {
                float yaw = 0f;
                if (GizemliPlan.TryGetValue(def.Key, out var plan)) { def.Position = plan.pos; def.Yaw = yaw = plan.yaw; }
                var inst = BuildingGenerator.Build(def, parent, def.Position, yaw);
                if (def.Enterable) Buildings[def.NpcId] = inst; else DecorBuildings.Add(inst);
                _occupied.Add(def.Position);
            }
        }

        /// <summary>Kavşak çevresinde fenerler, banklar ve küçük ayrıntılar (saat kulesi haritada yok, meydan sisli ve boştur).</summary>
        void BuildStreetFurniture(Transform t)
        {
            var parent = Group("Meydan", t, Vector3.zero).transform;
            var lamp = new Color(1f, 0.72f, 0.42f);
            foreach (var p in new[]
            {
                new Vector3(-17f, 0, 7.5f), new Vector3(-5.5f, 0, 9.5f), new Vector3(5.5f, 0, 9.5f), new Vector3(19f, 0, 4.5f),
                new Vector3(19.5f, 0, -13f), new Vector3(-16.5f, 0, -8.5f), new Vector3(-6.5f, 0, -13f), new Vector3(7f, 0, -14f),
            })
            {
                if (!Free(p, 2f)) continue;
                PropFactory.StreetLamp(parent, p, lamp);
                _occupied.Add(p);
            }
            PropFactory.Bench(parent, new Vector3(-17.5f, 0, -3f), 90f);
            PropFactory.Bench(parent, new Vector3(5f, 0, 7f), 180f);
            _occupied.Add(new Vector3(-17.5f, 0, -3f)); _occupied.Add(new Vector3(5f, 0, 7f));
        }

        // =================================================================
        //  OLAY YERİ: ceset örtüsü, delil numaraları, ZAPTİYE şeridi, memurlar, kalabalık
        // =================================================================
        void BuildCrimeScene(Transform t)
        {
            CrimeScene = new Vector3(4.5f, 0.07f, -8f);
            var cs = Group("OlayYeri", t, CrimeScene, -25f).transform;
            _occupied.Add(CrimeScene);
            var chalk = M.Unlit("chalk", new Color(0.92f, 0.92f, 0.9f));
            // Kurbanın üzerindeki gri örtü
            var sheet = M.Get("sheet", new Color(0.28f, 0.3f, 0.32f), 0.45f);
            Box("CesetÖrtüsü", cs, new Vector3(0, 0.12f, 0), new Vector3(0.75f, 0.24f, 1.85f), sheet, collider: false);
            Sphere("ÖrtüBaş", cs, new Vector3(0, 0.16f, 0.95f), new Vector3(0.38f, 0.26f, 0.36f), sheet);
            Sphere("ÖrtüAyak", cs, new Vector3(0, 0.12f, -0.95f), new Vector3(0.55f, 0.2f, 0.3f), sheet);
            Box("ÖrtüKenar", cs, new Vector3(0, 0.02f, 0), new Vector3(1.15f, 0.03f, 2.3f), sheet, collider: false);
            Box("Ayakkabı", cs, new Vector3(0.18f, 0.08f, -1.25f), new Vector3(0.12f, 0.1f, 0.26f), M.Get("shoe", new Color(0.08f, 0.06f, 0.05f), 0.6f), collider: false);
            Box("KanLekesi", cs, new Vector3(0.45f, 0.005f, 0.6f), new Vector3(0.9f, 0.006f, 0.6f), M.Get("blood_wet", new Color(0.35f, 0.02f, 0.03f), 0.9f), new Vector3(0, 30, 0), false);
            // Tebeşir çerçeve
            var outline = new[] { new Vector3(-0.7f, 0, -1.4f), new Vector3(0.7f, 0, -1.4f), new Vector3(0.75f, 0, 1.3f), new Vector3(-0.75f, 0, 1.3f), new Vector3(-0.7f, 0, -1.4f) };
            for (int i = 0; i < outline.Length - 1; i++)
            {
                var a = outline[i]; var b = outline[i + 1]; var d = b - a;
                Box("Tebeşir", cs, (a + b) / 2 + Vector3.up * 0.004f, new Vector3(0.05f, 0.005f, d.magnitude), chalk, new Vector3(0, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0), false);
            }
            // Delil numara kartları 1-2-3 (sarı)
            var cardPos = new[] { new Vector3(-0.9f, 0, 0.4f), new Vector3(1.0f, 0, -0.3f), new Vector3(0.3f, 0, 1.6f) };
            for (int i = 0; i < 3; i++)
            {
                var card = Group("DelilKartı" + (i + 1), cs, cardPos[i], Random.Range(-30f, 30f)).transform;
                Prism("Kart", card, Vector3.zero, new Vector3(0.22f, 0.2f, 0.16f), M.Emissive("evidencecard", new Color(1f, 0.82f, 0.1f), 0.4f), 0);
                Text3D("No", card, new Vector3(0, 0.08f, -0.06f), (i + 1).ToString(), Color.black, 0.02f);
            }
            // POLİS GİRİLMEZ şeridi
            var c = new[] { new Vector3(-3f, 0, -3.2f), new Vector3(3f, 0, -3.2f), new Vector3(3f, 0, 3.2f), new Vector3(-3f, 0, 3.2f) };
            for (int i = 0; i < 4; i++)
            {
                PropFactory.PoliceTapeLine(cs, c[i], c[(i + 1) % 4]);
                var mid = (c[i] + c[(i + 1) % 4]) / 2 + Vector3.up * 0.9f;
                var d = c[(i + 1) % 4] - c[i];
                float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - 90f;
                Text3D("ŞeritYazı", cs, mid + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0, -0.02f), "ZAPTİYE - GİRİLMEZ   ZAPTİYE - GİRİLMEZ", new Color(0.05f, 0.05f, 0.05f), 0.007f, yaw);
                Text3D("ŞeritYazıArka", cs, mid + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0, 0.02f), "ZAPTİYE - GİRİLMEZ   ZAPTİYE - GİRİLMEZ", new Color(0.05f, 0.05f, 0.05f), 0.007f, yaw + 180f);
            }
            // Görünmez engel: yalnızca kasabalılar ve NPC'ler olay yerine giremez — dedektif şeridin altından geçip inceleyebilir
            var block = new GameObject("OlayYeriEngeli"); block.transform.SetParent(cs, false); block.layer = NpcBarrierLayer;
            block.transform.localPosition = new Vector3(0, 0.6f, 0);
            block.AddComponent<BoxCollider>().size = new Vector3(6f, 1.2f, 6.4f);

            // Polis memurları + olay yeri inceleme uzmanı (fenerle)
            var officerA = PropFactory.BuildPerson("PolisMemuru", cs, new Vector3(-3.6f, 0, -1.5f), new Color(0.1f, 0.12f, 0.18f), new Color(0.75f, 0.65f, 0.2f), false, new Color(0.1f, 0.12f, 0.18f), FaceLibrary.NextTownsfolkFace());
            PoliceCap(officerA); officerA.Root.localRotation = Quaternion.Euler(0, 80, 0);
            var officerB = PropFactory.BuildPerson("PolisMemuru2", cs, new Vector3(-3.4f, 0, 1.2f), new Color(0.1f, 0.12f, 0.18f), new Color(0.75f, 0.65f, 0.2f), false, new Color(0.1f, 0.12f, 0.18f), FaceLibrary.NextTownsfolkFace());
            PoliceCap(officerB); officerB.Root.localRotation = Quaternion.Euler(0, 110, 0);
            officerB.ArmR.localRotation = Quaternion.Euler(-70, 0, 0);
            var csi = PropFactory.BuildPerson("OlayYeriUzmanı", cs, new Vector3(1.0f, -0.45f, 0.9f), new Color(0.12f, 0.12f, 0.14f), new Color(0.2f, 0.2f, 0.25f), false, null, FaceLibrary.NextTownsfolkFace(), "kneel");
            if (csi.HasModel) csi.Root.localPosition = new Vector3(1.0f, 0f, 0.9f);
            csi.Root.localRotation = Quaternion.Euler(0, -120, 0);
            csi.LegL.localRotation = Quaternion.Euler(-90, 0, 0); csi.LegR.localRotation = Quaternion.Euler(-30, 0, 0);
            if (!csi.HasModel) csi.Body.localRotation = Quaternion.Euler(20, 0, 0);
            csi.ArmR.localRotation = Quaternion.Euler(-70, 0, 0);
            Cyl("Fener", csi.HandR, new Vector3(0, -0.04f, 0.05f), new Vector3(0.06f, 0.1f, 0.06f), M.Metal, null, false);
            var fl = new GameObject("FenerIşığı"); fl.transform.SetParent(csi.HandR, false);
            fl.transform.localPosition = new Vector3(0, -0.14f, 0.1f);
            fl.transform.rotation = Quaternion.LookRotation(cs.position - fl.transform.position + Vector3.down * 0.5f);
            var spot = fl.AddComponent<Light>(); spot.type = LightType.Spot; spot.color = new Color(0.9f, 0.95f, 1f); spot.intensity = 8f; spot.range = 6f; spot.spotAngle = 35f;
            csi.Root.gameObject.AddComponent<FlashlightSweep>().arm = csi.ArmR;

            // Çakarlı polis aracı ve taksi (town_bg)
            TownProps.PoliceCar(t, CrimeScene + new Vector3(-6.5f, -0.07f, -2.5f), 60f, true);
            TownProps.Taxi(t, new Vector3(11.5f, 0.05f, -14.5f), -20f);
            _occupied.Add(CrimeScene + new Vector3(-6.5f, 0, -2.5f));

            // Şeridin arkasında şemsiyeli meraklı kalabalık (olay yerinin doğu tarafında, kavşağı kapatmayacak mesafede)
            var crowd = new[] { new Vector3(10.2f, 0.04f, -4.2f), new Vector3(11.0f, 0.04f, -6.5f), new Vector3(10.5f, 0.04f, -9.2f), new Vector3(11.4f, 0.04f, -11.2f) };
            foreach (var p in crowd)
            {
                var person = Townsfolk.CreateStanding(t, p, Random.value > 0.4f);
                var look = CrimeScene - p; look.y = 0;
                person.transform.rotation = Quaternion.LookRotation(look);
            }
            HelperPosition = CrimeScene + new Vector3(-4.2f, -0.07f, -6.2f);
        }

        static void PoliceCap(PropFactory.PersonRig rig)
        {
            // Memur zaptiye kepi (fes kaldırıldı)
            Headwear.PoliceCap(rig.Head);
        }

        // =================================================================
        //  EVLER: haritadaki kümeler (x, z). Cepheler haritadaki gibi güneye dönük.
        // =================================================================
        static readonly Vector2[] GizemliHouses =
        {
            // Kuzeybatı kümesi
            new Vector2(-44f, 33f), new Vector2(-34f, 36f), new Vector2(-50f, 22f), new Vector2(-55f, 12f), new Vector2(-33f, 14f), new Vector2(-24f, 24f),
            // Kuzeydoğu kümesi
            new Vector2(36f, 26f), new Vector2(48f, 28f), new Vector2(23f, 26f), new Vector2(35f, 13f), new Vector2(54f, 16f),
            // Güneybatı kümesi
            new Vector2(-37f, -18f), new Vector2(-42f, -29f), new Vector2(-52f, -18f), new Vector2(-48f, -41f), new Vector2(-19f, -41f), new Vector2(-38f, -48f),
            // Güneydoğu kümesi
            new Vector2(20f, -38f), new Vector2(33f, -44f), new Vector2(47f, -22f), new Vector2(56f, -33f), new Vector2(14f, -52f), new Vector2(36f, -56f),
            // Kavşağa bakan ikinci sıra
            new Vector2(-40f, 2f), new Vector2(37f, -2f), new Vector2(-20f, 33f), new Vector2(18f, 34f),
            // Küme aralarını dolduran evler (harita burada sıktır)
            new Vector2(-58f, 28f), new Vector2(-30f, 46f), new Vector2(-44f, 48f), new Vector2(58f, 34f), new Vector2(44f, 42f), new Vector2(62f, 2f),
            new Vector2(-62f, -4f), new Vector2(-60f, -30f), new Vector2(-30f, -55f), new Vector2(-14f, -56f), new Vector2(20f, -58f), new Vector2(52f, -50f),
            new Vector2(62f, -14f), new Vector2(-24f, -28f), new Vector2(30f, -34f), new Vector2(8f, -42f),
        };

        void BuildHouses(Transform t)
        {
            var parent = Group("Evler", t, Vector3.zero).transform;
            int i = 0;
            foreach (var h in GizemliHouses)
            {
                var pos = new Vector3(h.x, 0, h.y);
                if (!Free(pos, 6.2f)) continue;
                var size = new Vector3(Random.Range(5f, 7.5f), Random.Range(4.4f, 6.6f), Random.Range(5f, 6.8f));
                float yaw = FacingYaw(h.x < 0f ? 0.55f : -0.55f, -0.85f) + Random.Range(-12f, 12f);
                if (i++ % 3 == 1) TownProps.OttomanHouse(parent, pos, yaw, size, true);
                else TownProps.TimberHouse(parent, pos, yaw, size, true);
                _occupied.Add(pos);
                if (Random.value > 0.55f)
                {
                    var fwd = Quaternion.Euler(0, yaw, 0) * Vector3.back;
                    PropFactory.FencePost(parent, pos + fwd * (size.z / 2 + 1.6f), yaw, size.x + 1.5f);
                }
            }
        }

        // =================================================================
        //  ÇİFTLİKLER VE TARLALAR (haritanın kuzeyi), uzakta cami silueti
        // =================================================================
        void BuildFarmsAndLandmarks(Transform t)
        {
            var parent = Group("Çevre", t, Vector3.zero).transform;
            TownProps.Barn(parent, new Vector3(-15f, 0, 52f), 160f);
            TownProps.Barn(parent, new Vector3(20f, 0, 56f), -165f);
            foreach (var p in new[] { new Vector3(-15f, 0, 52f), new Vector3(-8f, 0, 54f), new Vector3(20f, 0, 56f), new Vector3(26f, 0, 58f) }) _occupied.Add(p);

            // Sürülmüş tarlalar ve taş/ahşap çitler
            foreach (var f in new[] { (c: new Vector3(-30f, 0, 68f), yaw: 8f), (c: new Vector3(32f, 0, 72f), yaw: -10f) })
            {
                var g = Group("Tarla", parent, f.c, f.yaw).transform;
                for (int r = 0; r < 8; r++)
                    Box("TarlaSırası", g, new Vector3(0, 0.07f, -6f + r * 1.7f), new Vector3(20f, 0.14f, 0.6f), M.Get("field", new Color(0.13f, 0.1f, 0.08f), 0.3f, 0f, M.NoiseTexture), collider: false);
                PropFactory.FencePost(g, new Vector3(0, 0, -8f), 0, 22f);
                PropFactory.FencePost(g, new Vector3(-11f, 0, 0), 90, 16f);
                PropFactory.FencePost(g, new Vector3(11f, 0, 0), 90, 16f);
                _occupied.Add(f.c);
            }

            // Cami: haritanın dışında, ufukta (açılış görselindeki silüet)
            TownProps.Mosque(parent, new Vector3(74f, G(74f, 84f), 84f), -140f);
        }

        // =================================================================
        //  DOĞA: kasaba içi tek tük ağaçlar, dışta çam ormanı, sisli dağlar
        // =================================================================
        void BuildNature(Transform t)
        {
            var parent = Group("Doğa", t, Vector3.zero).transform;
            for (int i = 0; i < 26; i++)
            {
                float a = Random.value * Mathf.PI * 2f;
                var p = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * Random.Range(24f, 62f);
                if (!Free(p, 5f)) continue;
                if (Random.value > 0.45f) PropFactory.Tree(parent, p, Random.Range(0.9f, 1.3f));
                else PropFactory.PineTree(parent, p, Random.Range(1.1f, 1.6f));
                _occupied.Add(p);
            }
            // Dış çam ormanı: kümeler halinde, haritanın kenarlarını doldurur
            for (int cluster = 0; cluster < 46; cluster++)
            {
                float a = Random.value * Mathf.PI * 2f;
                var c = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * Random.Range(78f, 165f);
                int n = Random.Range(5, 12);
                for (int i = 0; i < n; i++)
                {
                    var p = c + new Vector3(Random.Range(-11f, 11f), 0, Random.Range(-11f, 11f));
                    if (!Free(p, 4f)) continue;
                    PropFactory.PineTree(parent, OnGround(p), Random.Range(1.6f, 2.8f));
                }
            }
            // Sisli dağlar (piramit kırma çatı mesh'i ile)
            var rock = M.Get("mountain", new Color(0.16f, 0.18f, 0.22f), 0.1f, 0f, M.NoiseTexture);
            var snow = M.Get("mountain_snow", new Color(0.55f, 0.58f, 0.64f), 0.2f);
            for (int i = 0; i < 16; i++)
            {
                float a = (i / 16f) * Mathf.PI * 2f + Random.value * 0.2f;
                var p = new Vector3(Mathf.Sin(a), -1f, Mathf.Cos(a)) * Random.Range(230f, 280f);
                float h = Random.Range(45f, 85f) * (p.z > 0 ? 1.25f : 0.9f);
                var w = Random.Range(90f, 140f);
                HipRoof("Dağ", parent, p, new Vector3(w, h, w * 0.8f), rock, Random.Range(0f, 0.3f), Random.Range(0, 360f), 0f);
                HipRoof("DağKarı", parent, p + Vector3.up * h * 0.72f, new Vector3(w * 0.28f, h * 0.28f, w * 0.8f * 0.28f), snow, 0f, Random.Range(0, 360f), 0f);
            }
        }

        void BuildBoundary(Transform t)
        {
            var parent = Group("Sınır", t, Vector3.zero).transform;
            void Wall(Vector3 c, Vector3 s)
            {
                var go = new GameObject("GörünmezDuvar"); go.transform.SetParent(parent, false);
                go.transform.localPosition = c; go.AddComponent<BoxCollider>().size = s;
            }
            Wall(new Vector3(-78, 5, 10), new Vector3(1, 10, 200));
            Wall(new Vector3(78, 5, 10), new Vector3(1, 10, 200));
            Wall(new Vector3(0, 5, 96), new Vector3(160, 10, 1));
            Wall(new Vector3(0, 5, -68f), new Vector3(160, 10, 1));
        }

        /// <summary>Kavşak kenarı + kuzey/güney yolu + toprak yollar boyunca dolaşan şemsiyeli kasabalılar.</summary>
        void SpawnWalkers(Transform t)
        {
            var parent = Group("Kasabalılar", t, Vector3.zero).transform;
            var plazaLoop = new List<Vector3>();
            for (int i = 0; i < 12; i++)
            {
                float a = i / 12f * Mathf.PI * 2f;
                plazaLoop.Add(new Vector3(Mathf.Sin(a) * 13.5f, 0.1f, Mathf.Cos(a) * 10.5f - 2f));
            }
            var northSouth = new List<Vector3> { new Vector3(-2, 0.1f, 70), new Vector3(-2, 0.1f, 40), new Vector3(-2, 0.1f, 18), new Vector3(-12, 0.1f, 6), new Vector3(-10, 0.1f, -10), new Vector3(-2, 0.1f, -20), new Vector3(-2, 0.1f, -50), new Vector3(2, 0.1f, -50), new Vector3(2, 0.1f, -20), new Vector3(12, 0.1f, 2), new Vector3(2, 0.1f, 18), new Vector3(2, 0.1f, 70) };
            for (int i = 0; i < 6; i++) Townsfolk.CreateWalker(parent, plazaLoop, i * 2);
            for (int i = 0; i < 4; i++) Townsfolk.CreateWalker(parent, northSouth, i * 3);
            if (WalkPoints.Count > 4) for (int i = 0; i < 5; i++) Townsfolk.CreateWalker(parent, WalkPoints, i * WalkPoints.Count / 5);
        }

        // =================================================================
        //  KASABAYA İNİŞ: kuzeyden kavşağa sinematik kamera yolu
        // =================================================================
        void BuildIntroPath()
        {
            IntroPath.Clear(); IntroLook.Clear();
            IntroPath.Add(new Vector3(-20, 55, 120)); IntroLook.Add(new Vector3(0, 0, 40));
            IntroPath.Add(new Vector3(-6, 38, 85));   IntroLook.Add(new Vector3(0, 0, 10));
            IntroPath.Add(new Vector3(4, 22, 48));    IntroLook.Add(new Vector3(0, 2, 0));
            IntroPath.Add(new Vector3(-8, 10, 18));   IntroLook.Add(CrimeScene);
            IntroPath.Add(new Vector3(-6, 4.5f, -6)); IntroLook.Add(CrimeScene);
            var behind = PlayerSpawn - PlayerSpawnRotation * Vector3.forward * 4.2f + Vector3.up * 2.2f;
            IntroPath.Add(behind); IntroLook.Add(PlayerSpawn + Vector3.up * 1.6f + PlayerSpawnRotation * Vector3.forward * 3f);
        }
    }

    /// <summary>Olay yeri uzmanının fenerini yavaşça sağa sola gezdirmesi.</summary>
    public class FlashlightSweep : MonoBehaviour
    {
        public Transform arm;
        void Update() { if (arm != null) arm.localRotation = Quaternion.Euler(-70 + Mathf.Sin(Time.time * 0.7f) * 10f, Mathf.Sin(Time.time * 0.5f) * 25f, 0); }
    }
}
