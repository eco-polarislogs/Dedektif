using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Level 4 — Yıkıkköy (yikikkoy_map.jpg, aday_1): kuzeydoğusu gölle kaplı, evleri çökmek üzere terk edilmiş köy;
    ///   Kızıl Ay gölde kan gibi akar. Kıyı binaları (iskele ambarı, kayıkhane, balıkçı barakası) iskelelerle suya uzanır.
    /// Level 5 — Karaorman (docs/karaorman_vizyon.md): bina yok, çam ormanında patikalarla bağlı on nokta;
    ///   yedi şüphelinin kampı/kulübesi girilebilir, ceset Sis Bataklığı'nda, Ulu Çam ormanın kuzeyinde.
    /// </summary>
    public partial class TownGenerator
    {
        // =================================================================
        //  LEVEL 4 — YIKIKKÖY
        // =================================================================
        // Göl kıyısı: s > 0 su. Kıyı çizgisi haritada kuzeybatıdan güneydoğuya iner.
        static readonly Vector2 ShoreP = new Vector2(38f, 8f), ShoreN = new Vector2(0.81f, 0.59f);
        static float ShoreDist(float x, float z) => (x - ShoreP.x) * ShoreN.x + (z - ShoreP.y) * ShoreN.y;
        const float LakeLevel = -1.05f;

        static float YikikHeight(float x, float z)
        {
            float y = (Mathf.PerlinNoise(x * 0.04f + 7f, z * 0.04f + 3f) - 0.5f) * 0.9f;
            // Köyün ardındaki çıplak tepeler (kuzey ve batı)
            y += 16f * SS(58f, 120f, z) * (0.6f + Mathf.PerlinNoise(x * 0.02f, 4f));
            y += 12f * SS(66f, 130f, -x) * (0.6f + Mathf.PerlinNoise(z * 0.02f, 8f));
            y += 6f * SS(52f, 110f, -z);
            // Göl yatağı
            float s = ShoreDist(x, z);
            y -= 3.4f * SS(-1.5f, 10f, s);
            return y;
        }

        static readonly float ShoreFront = FacingYaw(-0.81f, -0.59f);   // kıyı binaları köye, güneybatıya bakar

        static readonly Dictionary<string, (Vector3 pos, float yaw)> YikikPlan = new Dictionary<string, (Vector3, float)>
        {
            { "mezarlik_bekcisi",  (new Vector3(-56f, 0, 44f),  8f) },
            { "cami",              (new Vector3(-36f, 0, 45f),  0f) },
            { "aga_konagi",        (new Vector3(-5f, 0, 37f),   -4f) },
            { "mektep",            (new Vector3(11f, 0, 26f),   -8f) },
            { "gol_feneri",        (new Vector3(23f, 0, 34f),   ShoreFront) },
            { "iskele_ambari",     (new Vector3(36f, 0, 11f),   ShoreFront) },
            { "kayikhane",         (new Vector3(44f, 0, -6f),   ShoreFront) },
            { "balikci_barakasi",  (new Vector3(53f, 0, -21f),  ShoreFront) },
            { "su_degirmeni",      (new Vector3(52f, 0, -40f),  FacingYaw(-1f, 0.25f)) },
            { "han",               (new Vector3(14f, 0, -3f),   180f) },
            { "hamam",             (new Vector3(26f, 0, -19f),  FacingYaw(-0.6f, 0.8f)) },
            { "jandarma_karakolu", (new Vector3(-2f, 0, 12f),   0f) },
            { "kahvehane",         (new Vector3(-20f, 0, 13f),  0f) },
            { "postane",           (new Vector3(-40f, 0, 17f),  4f) },
            { "ahir",              (new Vector3(-60f, 0, 13f),  8f) },
            { "aktar",             (new Vector3(-27f, 0, -6f),  180f) },
            { "demirci",           (new Vector3(-43f, 0, -11f), 176f) },
            { "firin",             (new Vector3(-55f, 0, -22f), 160f) },
            { "dokumahane",        (new Vector3(-67f, 0, -34f), 150f) },
            { "tabakhane",         (new Vector3(-12f, 0, -22f), -90f) },
            { "muhtarlik",         (new Vector3(2f, 0, -46f),   180f) },
        };

        void BuildYikikkoy(Transform town, TownData data)
        {
            var bed = Box("Zemin", town, new Vector3(0, -3.9f, 0), new Vector3(1400, 1, 1400), M.Get("ground_yikik", new Color(0.12f, 0.1f, 0.09f), 0.1f, 0f, M.NoiseTexture));
            SetTiling(bed.GetComponent<Renderer>(), new Vector2(230, 230));
            Terrain = new TownTerrain(new Rect(-170f, -130f, 340f, 290f), new Rect(-80f, -66f, 160f, 124f), 1.25f, YikikHeight);

            foreach (var def in data.Buildings)
            {
                def.Size = RuralBuildings.SizeFor(def.Key);
                if (!YikikPlan.TryGetValue(def.Key, out var plan)) continue;
                Terrain.AddPad(plan.pos + Quaternion.Euler(0, plan.yaw, 0) * new Vector3(0, 0, -1.2f), def.Size.x / 2f + 2.2f, def.Size.z / 2f + 3f, plan.yaw, 4f);
            }
            var crimeBase = new Vector3(27f, 0f, 14f);
            Terrain.AddPad(crimeBase, 6f, 6f, ShoreFront, 4f);

            // Yollar: köyü doğu-batı kesen kırık parke cadde, kuzeye camiye ve konağa, güneye muhtarlığa, doğuda kıyı yolu
            var main = Road(new[] { new Vector3(-68f, 0, 3f), new Vector3(-48f, 0, 4f), new Vector3(-30f, 0, 4.5f), new Vector3(-12f, 0, 4.5f), new Vector3(4f, 0, 4.5f), new Vector3(20f, 0, 5f), new Vector3(30f, 0, 2f) }, 4.6f, GroundKind.Cobble, 4f);
            var north = Road(new[] { new Vector3(-11f, 0, 4.5f), new Vector3(-12f, 0, 19f), new Vector3(-16f, 0, 28f), new Vector3(-26f, 0, 35.5f), new Vector3(-46f, 0, 37f), new Vector3(-62f, 0, 35f) }, 3.8f, GroundKind.Mud, 4f);
            var light = Road(new[] { new Vector3(20f, 0, 5f), new Vector3(21f, 0, 15f), new Vector3(20f, 0, 24f), new Vector3(18f, 0, 29f) }, 3.2f, GroundKind.Mud, 3.5f);
            var south = Road(new[] { new Vector3(2f, 0, 4.5f), new Vector3(0f, 0, -10f), new Vector3(-2f, 0, -24f), new Vector3(0f, 0, -34f), new Vector3(2f, 0, -38f) }, 4f, GroundKind.Mud, 4f);
            var southWest = Road(new[] { new Vector3(-30f, 0, 4.5f), new Vector3(-36f, 0, -2f), new Vector3(-46f, 0, -4.5f), new Vector3(-56f, 0, -12f), new Vector3(-63f, 0, -24f), new Vector3(-70f, 0, -29f) }, 3.6f, GroundKind.Mud, 4f);
            var shore = Road(new[] { new Vector3(30f, 0, 2f), new Vector3(35f, 0, -11f), new Vector3(41f, 0, -25f), new Vector3(44f, 0, -34f), new Vector3(42f, 0, -46f) }, 3.6f, GroundKind.Mud, 4f);
            foreach (var def in data.Buildings)
                if (YikikPlan.TryGetValue(def.Key, out var plan)) LinkDoor(plan.pos, plan.yaw, def.Size);

            Track(Terrain.Build(town, new GroundPalette
            {
                Grass = new Color(0.15f, 0.15f, 0.12f),
                Mud = new Color(0.2f, 0.16f, 0.13f),
                Cobble = new Color(0.24f, 0.22f, 0.21f),
                Rock = new Color(0.17f, 0.15f, 0.14f),
                Wetness = 0.45f,
                MudSpread = 0.35f,
            }));

            // Binalar + harabeye dönmüş hâlleri
            var parent = Group("Binalar", town, Vector3.zero).transform;
            var rubbleMat = M.Get("rubble_yikik", new Color(0.24f, 0.21f, 0.19f), 0.1f, 0f, M.NoiseTexture);
            var rubble = Group("Moloz", town, Vector3.zero).transform;
            int ri = 0;
            foreach (var def in data.Buildings)
            {
                var plan = YikikPlan.TryGetValue(def.Key, out var pl) ? pl : (pos: new Vector3((def.MapCenter.x - 50f) * 1.5f, 0, (50f - def.MapCenter.y) * 1.3f), yaw: 0f);
                var pos = OnGround(plan.pos);
                def.Position = pos; def.Yaw = plan.yaw;
                var inst = RuralBuildings.Build(def, parent, pos, plan.yaw);
                if (def.Enterable) Buildings[def.NpcId] = inst; else DecorBuildings.Add(inst);
                _occupied.Add(pos);
                if (def.Key == "cami") { HideShell(inst.Root); VillageMosque(inst.Root, def.Size); }
                else if (def.Key == "aga_konagi") { HideShell(inst.Root); TownProps.OttomanHouse(inst.Root, Vector3.zero, 0f, new Vector3(def.Size.x, Mathf.Max(def.Size.y, 6.4f), def.Size.z), true, 0f); }
                // Çökmüş duvar dibi: binanın yanlarında ve arkasında taş, kiremit ve kırık kalas
                var rot = Quaternion.Euler(0, plan.yaw, 0);
                for (int k = 0; k < 7; k++)
                {
                    float side = k % 2 == 0 ? -1f : 1f;
                    var off = rot * new Vector3(side * (def.Size.x / 2f + Random.Range(0.3f, 1.4f)), 0, Random.Range(-def.Size.z / 2f, def.Size.z / 2f + 0.8f));
                    float sc = Random.Range(0.35f, 0.9f);
                    var r = TownTerrain.Rock("Moloz", rubble, OnGround(pos + off, sc * 0.15f), new Vector3(sc * 1.3f, sc * 0.6f, sc), rubbleMat, ri++, false);
                    r.transform.localRotation = Quaternion.Euler(Random.Range(-20f, 20f), Random.Range(0f, 360f), Random.Range(-20f, 20f));
                }
                var plank = Box("KırıkKalas", rubble, OnGround(pos + rot * new Vector3(def.Size.x / 2f + 0.6f, 0, -def.Size.z / 2f + 0.5f), 0.6f), new Vector3(0.18f, 0.06f, 2.4f), M.Wood(new Color(0.26f, 0.2f, 0.15f)), null, false);
                plank.transform.localRotation = Quaternion.Euler(Random.Range(20f, 40f), plan.yaw + Random.Range(-30f, 30f), Random.Range(-10f, 10f));
                if (def.Key == "kahvehane" || def.Key == "han" || def.Key == "firin" || def.Key == "demirci") Effects.ChimneySmoke(town, pos + rot * new Vector3(def.Size.x * 0.3f, def.Size.y + 1.4f, def.Size.z * 0.2f));
            }
            YikikLandmarks(town, data);

            // Göl, iskeleler ve Kızıl Ay'ın sudaki yansıması
            BuildLake(town);

            // Gölün vuracağı borç defteri: iskele başında, 4. binaya dek gizli
            var ledger = data.Clues.Find(c => c.Id == 4999);
            if (ledger != null)
            {
                ledger.RoomPos = OnGround(new Vector3(31.5f, 0, 18f));
                var go = InteriorGenerator.ClueCard(town, ledger);
                OutdoorClues[ledger.Id] = go;
                go.SetActive(false);
            }

            // Olay yeri: iskelenin ağzı (Nazif Bey iskelenin ucunda bulundu, buraya çekildi)
            var crime = OnGround(crimeBase, 0.05f);
            RuralCrimeScene(town, crime, ShoreFront, data.LocalHelperName ?? "Kayıkçı Hızır Reis", null);
            _occupied.Add(crime);
            PlayerSpawn = OnGround(new Vector3(1f, 0, -14f), 0.15f);
            var look = crime - PlayerSpawn; look.y = 0f;
            PlayerSpawnRotation = Quaternion.LookRotation(look);

            // Fenerler: seyrek, kızıl ve titrek — köyün yarısı ışıksız
            var lampCol = new Color(1f, 0.6f, 0.38f);
            LampsAlong(town, main, 19f, 3.3f, lampCol);
            LampsAlong(town, north, 22f, 2.9f, lampCol);
            LampsAlong(town, south, 22f, 3f, lampCol);
            LampsAlong(town, shore, 18f, 2.8f, lampCol);

            // İsimsiz evler: yarısı çatısız harabe
            int variant = 3;
            foreach (var h in new[] { (x: -30f, z: 26f, yaw: 6f), (x: 2f, z: 24f, yaw: -6f), (x: -48f, z: 28f, yaw: 12f), (x: -18f, z: -36f, yaw: 170f), (x: 18f, z: -34f, yaw: 160f), (x: -36f, z: -30f, yaw: 175f), (x: -64f, z: -8f, yaw: 100f), (x: 30f, z: 22f, yaw: -20f) })
            {
                var p = OnGround(new Vector3(h.x, 0, h.z));
                if (!Free(p, 8f)) continue;
                if (variant % 2 == 1) DecorHouse(parent, town, p, h.yaw, variant, false); else RuinShell(town, p, h.yaw, variant);
                variant++;
            }
            foreach (var h in new[] { (x: -8f, z: -58f), (x: 22f, z: -52f), (x: -44f, z: -48f), (x: -70f, z: 26f), (x: 40f, z: -52f), (x: -26f, z: 50f), (x: 0f, z: 50f), (x: -72f, z: -48f) })
            {
                var p = OnGround(new Vector3(h.x, 0, h.z));
                if (Free(p, 7f)) RuinShell(town, p, Random.Range(0f, 360f), variant++);
            }

            // Kurumuş, yaprağı dökülmüş ağaçlar ve köyün ardında kara çam ormanı
            var dead = Group("KuruAğaçlar", town, Vector3.zero).transform;
            for (int i = 0, placed = 0; i < 300 && placed < 34; i++)
            {
                var p = new Vector3(Random.Range(-75f, 50f), 0, Random.Range(-58f, 52f));
                if (ShoreDist(p.x, p.z) > -2f || !Free(p, 5f)) continue;
                DeadTree(dead, OnGround(p), Random.Range(0.8f, 1.5f), placed);
                _occupied.Add(p); placed++;
            }
            var forest = Group("Orman", town, Vector3.zero).transform;
            bool Dry(Vector3 p) => ShoreDist(p.x, p.z) < -4f;
            PineClusters(forest, 18, () => new Vector3(Random.Range(-90f, 10f), 0, Random.Range(56f, 100f)), Dry, 1.4f, 2.6f, 10f);
            PineClusters(forest, 14, () => new Vector3(Random.Range(-110f, -74f), 0, Random.Range(-60f, 60f)), Dry, 1.4f, 2.6f, 10f);
            PineClusters(forest, 10, () => new Vector3(Random.Range(-90f, 40f), 0, Random.Range(-100f, -64f)), Dry, 1.3f, 2.4f, 10f);
            Mountains(town, new Color(0.12f, 0.1f, 0.1f), 210f, 270f, 60f, 110f);

            // Çitler (eğri, yarısı yıkık)
            foreach (var f in new[] { (x: -50f, z: 42f, yaw: 90f, len: 12f), (x: -62f, z: 40f, yaw: 0f, len: 8f), (x: -64f, z: 18f, yaw: 90f, len: 8f), (x: 8f, z: -30f, yaw: 0f, len: 9f) })
                PropFactory.FencePost(town, OnGround(new Vector3(f.x, 0, f.z)), f.yaw, f.len);

            var walk = new List<Vector3>();
            for (int i = 4; i < main.Count - 4; i += 10) walk.Add(main[i] + Vector3.up * 0.1f);
            for (int i = south.Count - 4; i > 0; i -= 12) walk.Add(south[i] + Vector3.up * 0.1f);
            WalkPoints.AddRange(walk);
            SpawnRuralWalkers(town, walk, 3);   // köyde kalan bir avuç insan

            Effects.GroundFog(town, new Vector3(30f, 0.2f, 10f), new Vector3(60, 2.5f, 90), 60, 0.18f);   // göl sisi
            Effects.GroundFog(town, new Vector3(-20f, 1.2f, 0f), new Vector3(110, 3f, 90), 50, 0.12f);
            RuralBoundary(town, 74f, -60f, 54f);
            ShoreWall(town);
            YikikDetail(town, data);
            SetIntro(crime, new Vector3(70f, 30f, -100f));
        }

        /// <summary>Gölün kendisi: koyu, parlak su; kıyıya üç çürük iskele; Kızıl Ay'ın suya düşen kan kırmızısı şeridi.</summary>
        void BuildLake(Transform town)
        {
            float yaw = Mathf.Atan2(ShoreN.y * -1f, ShoreN.x) * Mathf.Rad2Deg; // yerel X kıyıya dik
            var center = new Vector3(ShoreP.x + ShoreN.x * 120f, LakeLevel, ShoreP.y + ShoreN.y * 120f);
            var water = MaterialLibrary.WaterSurface("lake_yikik", new Color(0.018f, 0.02f, 0.026f), new Color(0.05f, 0.055f, 0.06f), new Color(0.2f, 0.12f, 0.12f), 0.55f)
                        ?? M.Get("lake_yikik", new Color(0.05f, 0.035f, 0.04f), 0.96f, 0.35f);
            var lake = Box("Göl", town, center, new Vector3(240f, 0.1f, 520f), water, null, false);
            lake.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            Lake = lake.transform;

            // Ay yansıması: kıyıdan uzağa doğru genişleyen kırmızı parıltı
            var streak = M.Emissive("moon_streak_soft", new Color(0.85f, 0.14f, 0.07f), 0.55f);   // sönük, kesintisiz şerit (eskiden parlak tireler)
            var dir = new Vector3(ShoreN.x, 0, ShoreN.y);
            var start = new Vector3(ShoreP.x, LakeLevel + 0.06f, ShoreP.y) + dir * 14f + new Vector3(-ShoreN.y, 0, ShoreN.x) * 10f;
            for (int i = 0; i < 26; i++)
            {
                var p = start + dir * (i * 7f) + new Vector3(-ShoreN.y, 0, ShoreN.x) * Random.Range(-1.5f, 1.5f);
                var seg = Box("AyYansıması", town, p, new Vector3(0.5f + i * 0.22f, 0.01f, Random.Range(7.5f, 9.5f)), streak, null, false);
                seg.transform.localRotation = Quaternion.LookRotation(new Vector3(-ShoreN.y, 0, ShoreN.x));
                seg.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }

            // İskeleler (biri olay yerinden suya uzanır: Nazif Bey'in bulunduğu iskele)
            var wood = M.Wood(new Color(0.22f, 0.17f, 0.13f));
            foreach (var (from, len) in new[] { (new Vector2(30f, 17f), 18f), (new Vector2(47f, -1f), 13f), (new Vector2(57f, -15f), 11f) })
            {
                var g = Group("İskele", town, new Vector3(from.x, 0, from.y), 0f).transform;
                g.localRotation = Quaternion.LookRotation(dir);
                for (float d = 0; d < len; d += 0.55f)
                {
                    if (Random.value < 0.07f) continue; // eksik tahta
                    Box("Tahta", g, new Vector3(Random.Range(-0.05f, 0.05f), LakeLevel + 0.75f, d), new Vector3(2.2f, 0.07f, 0.45f), wood, new Vector3(0, Random.Range(-3f, 3f), Random.Range(-2f, 2f)), false);
                }
                for (float d = 0; d < len; d += 2.6f)
                    foreach (var sx in new[] { -1f, 1f })
                        Cyl("Kazık", g, new Vector3(sx, LakeLevel - 0.3f, d), new Vector3(0.16f, 1.3f, 0.16f), wood, null, false);
            }
            // Karaya çekilmiş ve batık kayıklar
            foreach (var (p, r) in new[] { (new Vector3(41f, 0, 2f), 30f), (new Vector3(50f, 0, -12f), 70f), (new Vector3(33f, 0, 6f), 120f) })
                Rowboat(town, OnGround(p, 0.15f), r);
        }

        void Rowboat(Transform parent, Vector3 pos, float yaw)
        {
            // Karaya çekilmiş kayık: yan yatmış ya da ters çevrilmiş (kışlık), gerçek gövdeli
            int v = Mathf.Abs(Mathf.RoundToInt(pos.x * 7f + pos.z * 3f)) % 3;
            var g = Group("Kayık", parent, pos, yaw).transform;
            var inner = Group("Gövde", g, Vector3.zero).transform;
            var hull = v == 1 ? M.Get("yk_boat_paint", new Color(0.18f, 0.24f, 0.26f), 0.2f, 0f, M.WoodTexture) : M.Get("yk_boat_hull", new Color(0.24f, 0.18f, 0.13f), 0.18f, 0f, M.WoodTexture);
            BoatParts(inner, hull);
            if (v == 2) { inner.localRotation = Quaternion.Euler(0, 0, 180f); inner.localPosition = new Vector3(0, 0.62f, 0); }   // ters çevrilmiş
            else { inner.localRotation = Quaternion.Euler(0, 0, v == 0 ? 14f : -10f); inner.localPosition = new Vector3(0, -0.05f, 0); }
            var box = g.gameObject.AddComponent<BoxCollider>(); box.center = new Vector3(0, 0.35f, 0); box.size = new Vector3(1.3f, 0.7f, 4.2f);
        }

        /// <summary>Göle yürünmesin: kıyı boyunca görünmez duvar.</summary>
        void ShoreWall(Transform town)
        {
            var go = new GameObject("KıyıDuvarı"); go.transform.SetParent(town, false);
            var c = ShoreP + ShoreN * 2.2f;
            go.transform.localPosition = new Vector3(c.x, 20f, c.y);
            go.transform.localRotation = Quaternion.LookRotation(new Vector3(ShoreN.y, 0, -ShoreN.x));
            go.AddComponent<BoxCollider>().size = new Vector3(1f, 60f, 300f);
        }

        /// <summary>Haritadaki seçilir yapılar: göl feneri kulesi, cami minaresi (yıkık), değirmen çarkı, hamam kubbesi, mezarlık.</summary>
        void YikikLandmarks(Transform town, TownData data)
        {
            var stone = M.Get("stone_yikik", new Color(0.32f, 0.3f, 0.29f), 0.1f, 0f, M.NoiseTexture);
            var dark = M.Get("stone_yikik_dark", new Color(0.2f, 0.19f, 0.18f), 0.1f, 0f, M.NoiseTexture);
            BuildingDef D(string key) => data.Buildings.Find(b => b.Key == key);

            var fener = D("gol_feneri");
            if (fener != null)
            {
                var p = fener.Position + Quaternion.Euler(0, fener.Yaw, 0) * new Vector3(fener.Size.x / 2f + 2.6f, 0, 1.5f);
                p = OnGround(p);
                Cyl("FenerKulesi", town, p + Vector3.up * 7f, new Vector3(2.6f, 7f, 2.6f), stone);
                // Fener odası: isli kızıl cam, demir dikmeler, balkon korkuluğu; içinde sönük alev (bembeyaz silindir değil)
                var iron = M.Get("lighthouse_iron", new Color(0.06f, 0.055f, 0.05f), 0.4f, 0.6f);
                Cyl("FenerBalkonu", town, p + Vector3.up * 14.05f, new Vector3(3.3f, 0.08f, 3.3f), stone, null, false);
                Cyl("FenerCamı", town, p + Vector3.up * 14.8f, new Vector3(1.8f, 0.7f, 1.8f), M.Emissive("lighthouse_glass", new Color(0.95f, 0.36f, 0.16f), 0.75f), null, false);
                for (int k = 0; k < 8; k++)
                {
                    var d = Quaternion.Euler(0, k * 45f, 0) * Vector3.forward;
                    Box("CamDikmesi", town, p + Vector3.up * 14.8f + d * 0.92f, new Vector3(0.06f, 1.4f, 0.06f), iron, null, false);
                    Box("Korkuluk", town, p + Vector3.up * 14.55f + d * 1.6f, new Vector3(0.04f, 0.9f, 0.04f), iron, null, false);
                }
                Cyl("KorkulukHalkası", town, p + Vector3.up * 15f, new Vector3(3.25f, 0.025f, 3.25f), iron, null, false);
                Cyl("FenerŞapka", town, p + Vector3.up * 15.7f, new Vector3(2.2f, 0.35f, 2.2f), dark, null, false);
                Cyl("FenerTepesi", town, p + Vector3.up * 16.15f, new Vector3(0.5f, 0.25f, 0.5f), dark, null, false);
                var l = PointLight("FenerIşığı", town, p + Vector3.up * 15.4f, new Color(1f, 0.46f, 0.24f), 4f, 38f);
                l.gameObject.AddComponent<LightFlicker>().Init(l, 0.15f);
                _occupied.Add(p);
            }
            var cami = D("cami");
            if (cami != null)
            {
                var p = OnGround(cami.Position + Quaternion.Euler(0, cami.Yaw, 0) * new Vector3(cami.Size.x / 2f + 2f, 0, 1f));
                Cyl("Minare", town, p + Vector3.up * 5.5f, new Vector3(1.4f, 5.5f, 1.4f), stone);
                Cyl("MinareKırığı", town, p + Vector3.up * 11.4f, new Vector3(1.2f, 0.4f, 1.2f), dark, new Vector3(14f, 0, 8f), false); // yıkılmış külah
                _occupied.Add(p);
            }
            var hamam = D("hamam");
            if (hamam != null) Sphere("HamamKubbesi", town, hamam.Position + Vector3.up * (hamam.Size.y + 0.4f), new Vector3(4.2f, 2.4f, 4.2f), stone);
            var mill = D("su_degirmeni");
            if (mill != null)
            {
                var rot = Quaternion.Euler(0, mill.Yaw, 0);
                var p = mill.Position + rot * new Vector3(mill.Size.x / 2f + 0.6f, 2.4f, 0.5f);
                var wheel = Group("DeğirmenÇarkı", town, p, mill.Yaw + 90f).transform;
                var w = M.Wood(new Color(0.23f, 0.18f, 0.13f));
                Cyl("Çember", wheel, Vector3.zero, new Vector3(4.6f, 0.25f, 4.6f), w, new Vector3(0, 0, 90f), false);
                for (int i = 0; i < 8; i++)
                    Box("Kanat", wheel, Vector3.zero, new Vector3(0.12f, 4.6f, 0.5f), w, new Vector3(i * 22.5f, 0, 0), false);
                Box("Ark", town, OnGround(p + rot * new Vector3(0.6f, 0, -6f), 0.1f), new Vector3(1.4f, 0.3f, 12f), M.Get("lake_yikik", new Color(0.05f, 0.035f, 0.04f), 0.96f, 0.35f), new Vector3(0, mill.Yaw, 0), false);
            }
            var mezar = D("mezarlik_bekcisi");
            if (mezar != null)
            {
                // Eğri mezar taşları; bekçinin gizlice kazdığı altı küçük taş ayrı bir sırada
                var g = Group("Mezarlık", town, mezar.Position, mezar.Yaw).transform;
                for (int i = 0; i < 26; i++)
                {
                    var lp = new Vector3(-9f + (i % 7) * 2.2f + Random.Range(-0.3f, 0.3f), 0, -6f - (i / 7) * 2.4f);
                    if (Mathf.Abs(lp.x) < 2.2f && lp.z > -8.5f) continue;
                    var wp = g.TransformPoint(lp);
                    var t = Box("MezarTaşı", town, OnGround(wp, 0.45f), new Vector3(0.5f, 0.9f, 0.12f), i % 3 == 0 ? dark : stone, null, false);
                    t.transform.localRotation = Quaternion.Euler(Random.Range(-14f, 14f), mezar.Yaw + Random.Range(-10f, 10f), Random.Range(-12f, 12f));
                }
                for (int i = 0; i < 6; i++)
                {
                    var wp = g.TransformPoint(new Vector3(6f + i * 0.9f, 0, 4.5f));
                    Box("ÇocukMezarı", town, OnGround(wp, 0.25f), new Vector3(0.32f, 0.5f, 0.1f), stone, new Vector3(0, mezar.Yaw, 0), false);
                    Box("TazeToprak", town, OnGround(wp + Vector3.forward * 0.6f, 0.05f), new Vector3(0.6f, 0.12f, 1f), M.Get("mud_fresh", new Color(0.18f, 0.12f, 0.08f), 0.3f), new Vector3(0, mezar.Yaw, 0), false);
                }
            }
        }

        /// <summary>Çatısı çökmüş, üç duvarı kalmış taş ev.</summary>
        void RuinShell(Transform town, Vector3 pos, float yaw, int seed)
        {
            var g = Group("Harabe", town, pos, yaw).transform;
            var mat = seed % 3 == 0 ? M.Get("ruin_plank", new Color(0.22f, 0.18f, 0.15f), 0.15f, 0f, M.WoodTexture) : M.Get("ruin_stone", new Color(0.27f, 0.25f, 0.23f), 0.08f, 0f, M.NoiseTexture);
            float w = 5f + seed % 3, d = 4.5f + seed % 2, h = 2.2f + (seed % 4) * 0.4f;
            Box("ArkaDuvar", g, new Vector3(0, h / 2f, d / 2f), new Vector3(w, h, 0.4f), mat);
            Box("SolDuvar", g, new Vector3(-w / 2f, h * 0.4f, 0), new Vector3(0.4f, h * 0.8f, d), mat);
            Box("SağDuvarKırığı", g, new Vector3(w / 2f, h * 0.25f, d * 0.2f), new Vector3(0.4f, h * 0.5f, d * 0.6f), mat);
            var beam = Box("DüşmüşKiriş", g, new Vector3(0.4f, h * 0.5f, 0), new Vector3(0.22f, 0.22f, w * 0.9f), M.Wood(new Color(0.2f, 0.15f, 0.11f)), null, false);
            beam.transform.localRotation = Quaternion.Euler(28f, 80f, 0f);
            var rock = M.Get("rubble_yikik", new Color(0.24f, 0.21f, 0.19f), 0.1f, 0f, M.NoiseTexture);
            for (int i = 0; i < 5; i++)
                TownTerrain.Rock("Moloz", g, new Vector3(Random.Range(-w / 2f, w / 2f), 0.1f, Random.Range(-d / 2f, d / 2f)), Vector3.one * Random.Range(0.4f, 0.9f), rock, seed * 7 + i, false);
            _occupied.Add(pos);
        }

        /// <summary>Yapraksız, eğri kuru ağaç (haritadaki kara siluetler).</summary>
        void DeadTree(Transform parent, Vector3 pos, float scale, int seed)
        {
            // Dallanan, eğri kuru ağaç (ProcMesh.DeadTree); gövdeye çarpışma kapsülü
            var g = Group("KuruAğaç", parent, pos, Random.Range(0f, 360f)).transform;
            var bark = M.Bark(new Color(0.13f, 0.11f, 0.1f));
            ProcMesh.Place("Gövde", g, Vector3.zero, new Vector3(Random.Range(-4f, 4f), 0, Random.Range(-4f, 4f)), Vector3.one * scale, ProcMesh.DeadTree(seed), bark);
            var col = g.gameObject.AddComponent<CapsuleCollider>(); col.center = new Vector3(0, 1.5f * scale, 0); col.radius = 0.25f * scale; col.height = 3f * scale;
        }

        // =================================================================
        //  LEVEL 5 — KARAORMAN
        // =================================================================
        static readonly (string a, string b)[] ForestEdges =
        {
            ("giris", "kesim"), ("giris", "komur"), ("kesim", "dere"), ("kesim", "hizar"), ("komur", "avci"), ("avci", "kayin"),
            ("dere", "kayin"), ("dere", "bataklik"), ("kayin", "sifaci"), ("kayin", "ulu_cam"), ("hizar", "bataklik"), ("sifaci", "ulu_cam"),
        };

        static float KaraHeight(float x, float z)
        {
            float y = (Mathf.PerlinNoise(x * 0.025f + 11f, z * 0.025f + 5f) - 0.5f) * 5f;
            y += (Mathf.PerlinNoise(x * 0.08f, z * 0.08f + 40f) - 0.5f) * 1.2f;
            y += 18f * SS(60f, 120f, Mathf.Abs(z - 5f)) + 18f * SS(80f, 140f, Mathf.Abs(x));
            // Sis Bataklığı çukuru
            float db = new Vector2(x - 57f, z + 10f).magnitude;
            y -= 1.6f * (1f - SS(6f, 18f, db));
            return y;
        }

        static Vector3 NodePos(ForestNode n) => new Vector3((n.MapPos.x - 50f) * 1.5f, 0f, (50f - n.MapPos.y) * 1.3f);

        void BuildKaraorman(Transform town, TownData data)
        {
            var bed = Box("Zemin", town, new Vector3(0, -2.2f, 0), new Vector3(1400, 1, 1400), M.Get("ground_kara", new Color(0.07f, 0.07f, 0.08f), 0.1f, 0f, M.NoiseTexture));
            SetTiling(bed.GetComponent<Renderer>(), new Vector2(230, 230));
            Terrain = new TownTerrain(new Rect(-170f, -130f, 340f, 280f), new Rect(-86f, -62f, 172f, 128f), 1.25f, KaraHeight);

            var nodes = new Dictionary<string, Vector3>();
            foreach (var n in data.Nodes) nodes[n.Key] = NodePos(n);
            foreach (var kv in nodes) NodePositions[kv.Key] = kv.Value;

            // Şüphelinin kulübesi patikalardan uzak yöne, açıklığın kenarına kurulur
            var placement = new Dictionary<string, (Vector3 pos, float yaw)>();
            foreach (var def in data.Buildings)
            {
                def.Size = RuralBuildings.SizeFor(def.Key);
                if (!nodes.TryGetValue(def.Key, out var c)) continue;
                var dirs = new List<Vector3>();
                foreach (var e in ForestEdges)
                {
                    string other = e.a == def.Key ? e.b : e.b == def.Key ? e.a : null;
                    if (other != null && nodes.TryGetValue(other, out var o)) { var d = o - c; d.y = 0; dirs.Add(d.normalized); }
                }
                Vector3 best = Vector3.forward; float bestScore = -9f;
                for (int i = 0; i < 16; i++)
                {
                    var cand = Quaternion.Euler(0, i * 22.5f, 0) * Vector3.forward;
                    float score = 2f;
                    foreach (var d in dirs) score = Mathf.Min(score, 1f - Vector3.Dot(cand, d));
                    if (score > bestScore) { bestScore = score; best = cand; }
                }
                var pos = c + best * 7.5f;
                float yaw = FacingYaw(-best.x, -best.z);
                placement[def.Key] = (pos, yaw);
                Terrain.AddPad(pos + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 0, -1.2f), def.Size.x / 2f + 2.2f, def.Size.z / 2f + 3f, yaw, 4f);
            }
            foreach (var kv in nodes)
            {
                Terrain.AddPatch(kv.Value.x, kv.Value.z, 6.5f, GroundKind.Mud, 0.8f);
                // Açıklık: ağaç dikilmez
                for (int i = 0; i < 8; i++) _occupied.Add(kv.Value + Quaternion.Euler(0, i * 45f, 0) * Vector3.forward * 4f);
                _occupied.Add(kv.Value);
            }

            // Patikalar: biraz kıvrılarak noktaları bağlar
            var trails = new List<List<Vector3>>();
            foreach (var e in ForestEdges)
            {
                if (!nodes.TryGetValue(e.a, out var a) || !nodes.TryGetValue(e.b, out var b)) continue;
                var side = Vector3.Cross(Vector3.up, (b - a).normalized);
                var m1 = Vector3.Lerp(a, b, 0.33f) + side * Random.Range(-5f, 5f);
                var m2 = Vector3.Lerp(a, b, 0.66f) + side * Random.Range(-5f, 5f);
                trails.Add(Road(new[] { a, m1, m2, b }, 2.8f, GroundKind.Mud, 3f));
            }
            foreach (var def in data.Buildings)
                if (placement.TryGetValue(def.Key, out var pl)) LinkDoor(pl.pos, pl.yaw, def.Size);

            Track(Terrain.Build(town, new GroundPalette
            {
                Grass = new Color(0.115f, 0.1f, 0.075f),   // çam iğnesi ve çürümüş yaprak örtüsü
                Mud = new Color(0.22f, 0.17f, 0.13f),       // yürünmüş patika: örtüden açık, çiğnenmiş toprak
                Cobble = new Color(0.2f, 0.19f, 0.2f),
                Rock = new Color(0.14f, 0.13f, 0.15f),
                Wetness = 0.3f,
                MudSpread = 0.15f,
            }));

            var parent = Group("Kulübeler", town, Vector3.zero).transform;
            foreach (var def in data.Buildings)
            {
                var pl = placement.TryGetValue(def.Key, out var p) ? p : (pos: Vector3.zero, yaw: 0f);
                var pos = OnGround(pl.pos);
                def.Position = pos; def.Yaw = pl.yaw;
                var inst = RuralBuildings.Build(def, parent, pos, pl.yaw);
                if (def.Enterable) Buildings[def.NpcId] = inst; else DecorBuildings.Add(inst);
                _occupied.Add(pos);
            }

            // Her açıklıkta kamp ateşi ya da fener
            foreach (var def in data.Buildings)
                if (nodes.TryGetValue(def.Key, out var c)) Campfire(town, OnGround(c + new Vector3(1.6f, 0, -1.2f)));
            if (nodes.TryGetValue("giris", out var camp))
                foreach (var (o, r) in new[] { (new Vector3(-5f, 0, 2f), 20f), (new Vector3(4f, 0, 4f), -30f), (new Vector3(-3f, 0, -5f), 75f), (new Vector3(5f, 0, -4f), 110f) })
                    LogCart(town, OnGround(camp + o), r);
            if (nodes.TryGetValue("dere", out var creek)) DryCreek(town, creek);
            if (nodes.TryGetValue("ulu_cam", out var ulu)) GreatPine(town, OnGround(ulu));
            if (nodes.TryGetValue("hizar", out var saw))
            {
                // Terk edilmiş hızar: kayışlı büyük çark
                var g = Group("HızarÇarkı", town, OnGround(saw + new Vector3(-3f, 0, -3f)), 30f).transform;
                var w = M.Wood(new Color(0.2f, 0.15f, 0.11f));
                Cyl("Çark", g, new Vector3(0, 1.6f, 0), new Vector3(2.8f, 0.2f, 2.8f), w, new Vector3(0, 0, 90f), false);
                Box("Tezgâh", g, new Vector3(0, 0.5f, 2.2f), new Vector3(1.2f, 1f, 4f), w);
                Box("Testere", g, new Vector3(0, 1.05f, 2.2f), new Vector3(0.02f, 0.6f, 0.9f), Iron(), null, false);
            }

            // Açık havadaki deliller: noktanın çevresine dizilir
            int oi = 0;
            foreach (var c in data.Clues)
            {
                if (c.Node == null || !nodes.TryGetValue(c.Node, out var np)) continue;
                var off = Quaternion.Euler(0, 40f + oi * 75f, 0) * Vector3.forward * (c.Node == "ulu_cam" ? 4.6f : 3.4f);
                c.RoomPos = OnGround(np + off);
                OutdoorClues[c.Id] = InteriorGenerator.ClueCard(town, c);
                oi++;
            }

            // Ceset: Sis Bataklığı
            var crime = nodes.TryGetValue(data.BodyNode ?? "bataklik", out var bog) ? OnGround(bog, 0.05f) : OnGround(new Vector3(57f, 0, -10f), 0.05f);
            RuralCrimeScene(town, crime, -20f, "Çetin", null);
            _occupied.Add(crime);
            var deadParent = Group("BataklıkAğaçları", town, Vector3.zero).transform;
            for (int i = 0; i < 12; i++)
            {
                var p = crime + Quaternion.Euler(0, i * 30f + Random.Range(-10f, 10f), 0) * Vector3.forward * Random.Range(7f, 15f);
                if (Free(p, 2.5f)) DeadTree(deadParent, OnGround(p, -0.2f), Random.Range(0.8f, 1.3f), i);
            }

            var spawnNode = nodes.TryGetValue("giris", out var g0) ? g0 : Vector3.zero;
            PlayerSpawn = OnGround(spawnNode + new Vector3(2f, 0, 3f), 0.15f);
            var firstTrail = nodes.TryGetValue("kesim", out var ks) ? ks : crime;
            var look = firstTrail - PlayerSpawn; look.y = 0f;
            PlayerSpawnRotation = Quaternion.LookRotation(look);
            HelperPosition = PlayerSpawn + PlayerSpawnRotation * new Vector3(-2.5f, 0, -1.5f);

            // Orman: her yer çam; patikalar ve açıklıklar boş
            var forest = Group("Karaorman", town, Vector3.zero).transform;
            bool Ok(Vector3 p) => true;
            PineClusters(forest, 70, () => new Vector3(Random.Range(-84f, 84f), 0, Random.Range(-60f, 64f)), Ok, 1.5f, 3.2f, 11f);
            PineClusters(forest, 40, () =>
            {
                float a = Random.value * Mathf.PI * 2f;
                return new Vector3(Mathf.Sin(a) * Random.Range(90f, 160f), 0, Mathf.Cos(a) * Random.Range(72f, 140f));
            }, Ok, 1.8f, 3.4f, 13f);
            Mountains(town, new Color(0.1f, 0.09f, 0.12f), 200f, 260f, 60f, 100f);

            var rockMat = M.Get("rock_kara", new Color(0.14f, 0.13f, 0.15f), 0.1f, 0f, M.NoiseTexture);
            for (int i = 0, placed = 0; i < 400 && placed < 60; i++)
            {
                var p = new Vector3(Random.Range(-80f, 80f), 0, Random.Range(-58f, 60f));
                if (!Free(p, 3f)) continue;
                float s = Random.Range(0.6f, 2f);
                TownTerrain.Rock("Kaya", forest, OnGround(p, s * 0.1f), new Vector3(s * 1.4f, s * 0.8f, s * 1.2f), rockMat, placed, s > 1.4f);
                placed++;
            }

            var walk = new List<Vector3>();
            foreach (var t in trails) if (t.Count > 4) walk.Add(t[t.Count / 2] + Vector3.up * 0.1f);
            WalkPoints.AddRange(walk);
            ForestDressing(forest, nodes, trails, crime);

            // Mor sis: yerde sürünen, bataklıkta en yoğun
            Effects.GroundFog(town, new Vector3(0, 1f, 0), new Vector3(170, 2.5f, 125), 120, 0.2f);
            Effects.GroundFog(town, crime + Vector3.up * 0.6f, new Vector3(36, 2f, 36), 60, 0.3f);
            RuralBoundary(town, 86f, -62f, 66f);
            KaraDetail(town, data);
            SetIntro(crime, new Vector3(-90f, 38f, -100f));
        }

        void Campfire(Transform parent, Vector3 pos)
        {
            var g = Group("KampAteşi", parent, pos).transform;
            var log = M.Wood(new Color(0.14f, 0.1f, 0.08f));
            for (int i = 0; i < 4; i++) Cyl("Odun", g, new Vector3(0, 0.12f, 0), new Vector3(0.12f, 0.45f, 0.12f), log, new Vector3(90f, i * 45f, 0), false);
            for (int i = 0; i < 8; i++) TownTerrain.Rock("Taş", g, Quaternion.Euler(0, i * 45f, 0) * Vector3.forward * 0.75f, Vector3.one * 0.3f, M.Get("rock_kara", new Color(0.14f, 0.13f, 0.15f), 0.1f, 0f, M.NoiseTexture), i, false);
            ProcMesh.Place("KorYatağı", g, new Vector3(0, 0.05f, 0), Vector3.zero, new Vector3(0.42f, 1f, 0.42f), ForestFloor.Pool(1), ForestFloor.CoalsMat);
            ProcMesh.Place("Kül", g, new Vector3(0, 0.035f, 0), new Vector3(0, 40f, 0), new Vector3(0.62f, 1f, 0.62f), ForestFloor.Pool(2), M.Get("ash", new Color(0.12f, 0.11f, 0.1f), 0.05f));
            for (int i = 0; i < 4; i++)
            {
                var f = ProcMesh.Place("Alev", g, new Vector3(Mathf.Cos(i * 1.7f) * 0.1f, 0.08f, Mathf.Sin(i * 1.7f) * 0.1f), new Vector3(0, i * 70f, 0),
                                       Vector3.one * (i == 0 ? 1.1f : 0.65f + i * 0.08f), ForestFloor.Flame(i), ForestFloor.FlameMat);
                f.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                f.AddComponent<FlameFlicker>();
            }
            var l = PointLight("AteşIşığı", g, new Vector3(0, 0.8f, 0), new Color(1f, 0.52f, 0.22f), 4f, 11f);
            l.gameObject.AddComponent<LightFlicker>().Init(l, 0.25f);
            Effects.ChimneySmoke(g, new Vector3(0, 0.7f, 0), 0.4f, 0.1f);
            _occupied.Add(pos);
        }

        void LogCart(Transform parent, Vector3 pos, float yaw)
        {
            var g = Group("KeresteArabası", parent, pos, yaw).transform;
            var w = M.Wood(new Color(0.25f, 0.19f, 0.13f));
            Box("Kasa", g, new Vector3(0, 0.9f, 0), new Vector3(1.6f, 0.15f, 3.6f), w);
            foreach (var x in new[] { -0.9f, 0.9f }) foreach (var z in new[] { -1.1f, 1.1f })
                    Cyl("Teker", g, new Vector3(x, 0.55f, z), new Vector3(1.1f, 0.06f, 1.1f), w, new Vector3(0, 0, 90f), false);
            for (int i = 0; i < 5; i++)
                Cyl("Tomruk", g, new Vector3(-0.6f + i * 0.3f, 1.2f + (i % 2) * 0.25f, 0), new Vector3(0.3f, 1.7f, 0.3f), M.Wood(new Color(0.33f, 0.24f, 0.16f)), new Vector3(90f, 0, 0), false);
            Box("Ok", g, new Vector3(0, 0.8f, 2.6f), new Vector3(0.1f, 0.1f, 1.8f), w, null, false);
            _occupied.Add(pos);
        }

        void DryCreek(Transform parent, Vector3 c)
        {
            var rock = M.Get("rock_creek", new Color(0.3f, 0.28f, 0.27f), 0.12f, 0f, M.NoiseTexture);
            for (int i = -8; i <= 8; i++)
            {
                var p = c + new Vector3(i * 2.2f, 0, Mathf.Sin(i * 0.6f) * 2.5f);
                if (Mathf.Abs(i) <= 1) continue;   // patika geçidi
                TownTerrain.Rock("DereTaşı", parent, OnGround(p, 0.05f), new Vector3(Random.Range(0.4f, 1f), 0.35f, Random.Range(0.4f, 1f)), rock, i + 20, false);
            }
            var w = M.Wood(new Color(0.24f, 0.18f, 0.13f));
            var bridge = Group("Köprücük", parent, OnGround(c, 0.25f), 90f).transform;
            for (int i = 0; i < 7; i++) Box("Tahta", bridge, new Vector3(0, 0, -1.5f + i * 0.5f), new Vector3(2f, 0.06f, 0.42f), w, null, false);
        }

        /// <summary>Ulu Çam: ormanın en yaşlı ağacı; kabukta kafa yüksekliğinde kan, dibinde ezilmiş otlar ve devrilmiş fener.</summary>
        void GreatPine(Transform parent, Vector3 pos)
        {
            var g = Group("UluÇam", parent, pos).transform;
            var bark = M.Get("ulu_bark", new Color(0.2f, 0.14f, 0.1f), 0.06f, 0f, M.WoodTexture);
            ProcMesh.Place("Gövde", g, Vector3.zero, Vector3.zero, Vector3.one, ForestFloor.GreatTrunk(), bark);
            var col = g.gameObject.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0.1f, 10f, -0.1f); col.radius = 1.45f; col.height = 20f;
            var needles = M.PineNeedles(new Color(0.13f, 0.24f, 0.16f));
            int ti = 0;
            foreach (var tip in ForestFloor.GreatBranchTips())
                NatureMeshes.Place("DalTacı", g, tip + Vector3.down * 0.9f, new Vector3(3.6f, 2.4f, 3.6f), NatureMeshes.PineCanopy(ti++), needles, ti * 47f);
            NatureMeshes.Place("Tepe", g, new Vector3(0.3f, 14.5f, -0.1f), new Vector3(6.5f, 9f, 6.5f), NatureMeshes.PineCanopy(3), needles);
            Box("KanlıKabuk", g, new Vector3(0.1f, 1.65f, -1.4f), new Vector3(0.5f, 0.35f, 0.1f), M.Get("blood_dry", new Color(0.3f, 0.03f, 0.03f), 0.4f), null, false);
            Box("DevrikFener", g, new Vector3(2.3f, 0.15f, -2.4f), new Vector3(0.25f, 0.35f, 0.25f), M.Get("lantern_off", new Color(0.15f, 0.13f, 0.1f), 0.5f, 0.6f), new Vector3(0, 0, 85f), false);
            _occupied.Add(pos);
        }

        /// <summary>
        /// Orman zemini: eğrelti ve ot (patika kenarı sık), kesik kütükler (kesim alanında yoğun), devrik ağaçlar, tomruk yığını,
        /// mantar öbekleri, bataklıkta koyu göletler ile saz-kamış, patika ortalarında direğe asılı sönük fenerler.
        /// Küçük parçalar malzeme ve hücre başına birleştirilir (tek tek obje değil).
        /// </summary>
        void ForestDressing(Transform forest, Dictionary<string, Vector3> nodes, List<List<Vector3>> trails, Vector3 crime)
        {
            var rnd = new System.Random(5150);
            float R() => (float)rnd.NextDouble();
            float Rr(float a, float b) => a + (b - a) * R();
            var trailPts = new List<Vector3>();
            foreach (var t in trails) for (int i = 0; i < t.Count; i += 2) trailPts.Add(t[i]);
            float TrailDist(Vector3 p)
            {
                float best = 1e9f;
                foreach (var q in trailPts) { float dx = q.x - p.x, dz = q.z - p.z, d = dx * dx + dz * dz; if (d < best) best = d; }
                return Mathf.Sqrt(best);
            }
            float NodeDist(Vector3 p)
            {
                float best = 1e9f;
                foreach (var q in nodes.Values) { float d = (new Vector2(q.x - p.x, q.z - p.z)).magnitude; if (d < best) best = d; }
                return best;
            }
            Vector3 Rand() => new Vector3(Rr(-84f, 84f), 0, Rr(-60f, 64f));
            var small = new ForestFloor.Batch();   // gölgesiz: eğrelti, ot, saz, mantar
            var solid = new ForestFloor.Batch();   // gölgeli: kütük, devrik ağaç
            float bogR(Vector3 p) => new Vector2(p.x - crime.x, p.z - crime.z).magnitude;

            // eğrelti: patikadan ve açıklıktan uzakta, öbek öbek
            for (int i = 0, placed = 0; i < 4000 && placed < 650; i++)
            {
                var c = Rand();
                if (TrailDist(c) < 2.6f || NodeDist(c) < 6f || bogR(c) < 9f || !Free(c, 1.4f)) continue;
                int n = 1 + rnd.Next(4);
                for (int k = 0; k < n && placed < 650; k++)
                {
                    var p = c + new Vector3(Rr(-1.6f, 1.6f), 0, Rr(-1.6f, 1.6f));
                    if (TrailDist(p) < 2.2f) continue;
                    small.Add(ForestFloor.Fern(rnd.Next(4)), R() < 0.22f ? ForestFloor.FernDryMat : ForestFloor.FernMat, OnGround(p, -0.04f), Rr(0, 360), Vector3.one * Rr(0.7f, 1.45f));
                    placed++;
                }
            }
            // ot öbekleri: yarısı patika kenarı boyunca (yürünen şeridi çerçeveler), yarısı ormanın içinde
            for (int i = 0, placed = 0; i < 6000 && placed < 1400; i++)
            {
                Vector3 p;
                if (placed % 2 == 0 && trailPts.Count > 0)
                {
                    var q = trailPts[rnd.Next(trailPts.Count)];
                    float a = R() * Mathf.PI * 2f, d = Rr(1.5f, 3.4f);
                    p = q + new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d);
                    if (TrailDist(p) < 1.45f) continue;
                }
                else { p = Rand(); if (TrailDist(p) < 1.6f) continue; }
                if (NodeDist(p) < 3.5f) continue;
                small.Add(ForestFloor.GrassTuft(rnd.Next(4)), ForestFloor.GrassMat, OnGround(p, -0.02f), Rr(0, 360), Vector3.one * Rr(0.7f, 1.4f));
                placed++;
            }

            // kesik kütükler: ormanda seyrek, kesim alanında sık
            var stumpPos = new List<Vector3>();
            void Stump(Vector3 p, float s)
            {
                int v = rnd.Next(4);
                var g = OnGround(p, -0.04f); float yaw = Rr(0, 360);
                solid.Add(ForestFloor.Stump(v), R() < 0.5f ? ForestFloor.MossyBarkMat : ForestFloor.BarkMat, g, yaw, Vector3.one * s);
                solid.Add(ForestFloor.StumpTop(v), ForestFloor.CutWoodMat, g, yaw, Vector3.one * s);
                stumpPos.Add(g); _occupied.Add(g);
            }
            for (int i = 0, placed = 0; i < 600 && placed < 40; i++)
            {
                var p = Rand();
                if (TrailDist(p) < 3f || NodeDist(p) < 6f || !Free(p, 2f)) continue;
                Stump(p, Rr(0.8f, 1.5f)); placed++;
            }
            if (nodes.TryGetValue("kesim", out var cut))
                for (int i = 0, placed = 0; i < 300 && placed < 22; i++)
                {
                    float a = R() * Mathf.PI * 2f, d = Rr(5f, 15f);
                    var p = cut + new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d);
                    if (TrailDist(p) < 2.4f || !Free(p, 1.8f)) continue;
                    Stump(p, Rr(1f, 1.7f)); placed++;
                }

            // devrik ağaçlar (çarpışmalı)
            void Log(Vector3 p, float yaw, float len, float s, Material mat)
            {
                int v = rnd.Next(4);
                var g = OnGround(p, -0.05f);
                solid.Add(ForestFloor.FallenLog(v, len), mat, g, yaw, Vector3.one * s);
                var cgo = new GameObject("DevrikAğaçÇarpışma");
                cgo.transform.SetParent(forest, false);
                cgo.transform.localPosition = g + Vector3.up * 0.3f * s;
                cgo.transform.localRotation = Quaternion.Euler(0, yaw, 0);
                cgo.AddComponent<BoxCollider>().size = new Vector3(len * s, 0.6f * s, 0.7f * s);
                _occupied.Add(g); _occupied.Add(g + Quaternion.Euler(0, yaw, 0) * Vector3.right * len * 0.35f); _occupied.Add(g - Quaternion.Euler(0, yaw, 0) * Vector3.right * len * 0.35f);
                // mantar öbeği kütüğün dibinde
                int m = rnd.Next(3, 7);
                for (int k = 0; k < m; k++)
                {
                    var mp = g + Quaternion.Euler(0, yaw, 0) * new Vector3(Rr(-len * 0.4f, len * 0.4f) * s, 0, (R() < 0.5f ? -1f : 1f) * Rr(0.35f, 0.55f) * s);
                    small.Add(ProcMesh.Mushroom(), ForestFloor.MushroomMat, OnGround(mp, -0.01f), Rr(0, 360), Vector3.one * Rr(0.06f, 0.13f));
                }
            }
            for (int i = 0, placed = 0; i < 800 && placed < 30; i++)
            {
                var p = Rand();
                if (TrailDist(p) < 4.5f || NodeDist(p) < 8f || !Free(p, 3.5f)) continue;
                float yaw = Rr(0, 180);
                // gövdenin iki ucu da patikadan uzak olmalı
                var axis = Quaternion.Euler(0, yaw, 0) * Vector3.right;
                if (TrailDist(p + axis * 4f) < 3f || TrailDist(p - axis * 4f) < 3f) continue;
                Log(p, yaw, Rr(5f, 9f), Rr(0.9f, 1.3f), R() < 0.6f ? ForestFloor.MossyBarkMat : ForestFloor.BarkMat);
                placed++;
            }
            // kesim alanında tomruk yığını (3-2-1)
            if (nodes.TryGetValue("kesim", out var cut2))
            {
                Vector3 pile = cut2;
                for (int i = 0; i < 40; i++)
                {
                    float a = R() * Mathf.PI * 2f;
                    var p = cut2 + new Vector3(Mathf.Cos(a) * 9f, 0, Mathf.Sin(a) * 9f);
                    if (TrailDist(p) > 4f && Free(p, 3f)) { pile = p; break; }
                }
                if (pile != cut2)
                {
                    var g = OnGround(pile);
                    float yaw = Rr(0, 180);
                    var rot = Quaternion.Euler(0, yaw, 0);
                    var w = M.Bark(new Color(0.26f, 0.19f, 0.13f));
                    var ends = M.Wood(new Color(0.58f, 0.45f, 0.3f));
                    int row = 0;
                    foreach (int count in new[] { 3, 2, 1 })
                    {
                        for (int k = 0; k < count; k++)
                        {
                            var lp = g + rot * new Vector3(0, 0.3f + row * 0.52f, (k - (count - 1) / 2f) * 0.6f);
                            var log = Cyl("Tomruk", forest, lp, new Vector3(0.58f, 2.6f, 0.58f), w, new Vector3(0, yaw, 90f), false);
                            Cyl("TomrukUcu", log.transform, new Vector3(0, 1.001f, 0), new Vector3(0.96f, 0.002f, 0.96f), ends, null, false);
                            Cyl("TomrukUcu", log.transform, new Vector3(0, -1.001f, 0), new Vector3(0.96f, 0.002f, 0.96f), ends, null, false);
                        }
                        row++;
                    }
                    var pc = new GameObject("TomrukYığınıÇarpışma");
                    pc.transform.SetParent(forest, false); pc.transform.localPosition = g + Vector3.up * 0.8f; pc.transform.localRotation = rot;
                    pc.AddComponent<BoxCollider>().size = new Vector3(5.2f, 1.6f, 1.9f);
                    _occupied.Add(g);
                }
            }

            // bataklık: koyu göletler, kenarlarında saz ve kamış; cesedin yanı açık kalır
            var water = ForestFloor.BogWaterMat;
            for (int i = 0, placed = 0; i < 200 && placed < 13; i++)
            {
                float a = R() * Mathf.PI * 2f, d = Rr(4f, 17f);
                var p = crime + new Vector3(Mathf.Cos(a) * d, 0, Mathf.Sin(a) * d);
                if (TrailDist(p) < 2.4f) continue;
                float s = Rr(1.2f, 3.2f);
                var pg = ProcMesh.Place("BataklıkGöleti", forest, OnGround(p, 0.03f), new Vector3(0, Rr(0, 360), 0), new Vector3(s, 1f, s * Rr(0.6f, 1f)), ForestFloor.Pool(rnd.Next(4)), water);
                pg.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                int reeds = rnd.Next(3, 7);
                for (int k = 0; k < reeds; k++)
                {
                    float ra = R() * Mathf.PI * 2f;
                    var rp = p + new Vector3(Mathf.Cos(ra) * s * 0.85f, 0, Mathf.Sin(ra) * s * 0.7f);
                    if (TrailDist(rp) < 1.8f) continue;
                    int v = rnd.Next(4);
                    var gp = OnGround(rp, -0.05f); float yaw = Rr(0, 360); var sc = Vector3.one * Rr(0.8f, 1.3f);
                    small.Add(ForestFloor.Reeds(v), ForestFloor.ReedMat, gp, yaw, sc);
                    if (R() < 0.5f) small.Add(ForestFloor.CattailHeads(v), ForestFloor.CattailMat, gp, yaw, sc);
                }
                placed++;
            }

            // patika ortalarında direğe asılı sönük kafile fenerleri (yol gösterir, ortalığı aydınlatmaz)
            var post = M.Wood(new Color(0.22f, 0.16f, 0.11f));
            var glass = M.Emissive("trail_lantern", new Color(1f, 0.62f, 0.3f), 1.2f);
            var iron = M.Get("iron", new Color(0.08f, 0.08f, 0.09f), 0.5f, 0.7f);
            foreach (var t in trails)
            {
                if (t.Count < 8) continue;
                int mi = t.Count / 2;
                var a = t[mi]; var b2 = t[Mathf.Min(t.Count - 1, mi + 2)];
                var dir = b2 - a; dir.y = 0; if (dir.sqrMagnitude < 0.001f) continue; dir.Normalize();
                var side = Vector3.Cross(Vector3.up, dir) * 1.9f;
                var pp = OnGround(a + side);
                var g = Group("PatikaFeneri", forest, pp, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg).transform;
                Box("Direk", g, new Vector3(0, 1f, 0), new Vector3(0.12f, 2f, 0.12f), post);
                Box("Kol", g, new Vector3(-0.3f, 1.9f, 0), new Vector3(0.6f, 0.06f, 0.06f), post, null, false);
                Box("Fener", g, new Vector3(-0.55f, 1.62f, 0), new Vector3(0.16f, 0.24f, 0.16f), glass, null, false);
                Box("FenerKapak", g, new Vector3(-0.55f, 1.77f, 0), new Vector3(0.2f, 0.04f, 0.2f), iron, null, false);
                Box("FenerTaban", g, new Vector3(-0.55f, 1.49f, 0), new Vector3(0.2f, 0.03f, 0.2f), iron, null, false);
            }

            int cells = small.Build(forest, "OrmanZemini", false) + solid.Build(forest, "OrmanKütükleri", true);
            Debug.Log($"[KARAORMAN] orman zemini: {cells} birleşik parça, {stumpPos.Count} kütük");
        }
    }
}
