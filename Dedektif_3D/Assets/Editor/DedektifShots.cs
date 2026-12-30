#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using Dedektif3D.Core;
using Dedektif3D.Gameplay;
using Dedektif3D.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>GEÇİCİ doğrulama aracı: batch modda oyunu oynatıp kareler alır (DEDEKTIF_MODE = towns, map, materials birleşimi).</summary>
public static class DedektifShots
{
    static string OutDir => System.Environment.GetEnvironmentVariable("DEDEKTIF_SHOTS") ?? Path.GetFullPath("Temp/shots");
    static string Mode => System.Environment.GetEnvironmentVariable("DEDEKTIF_MODE") ?? "towns";

    public static void Run()
    {
        Directory.CreateDirectory(OutDir);
        EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity");
        EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredPlayMode) new GameObject("ShotRunner").AddComponent<ShotRunner>(); };
        EditorApplication.isPlaying = true;
    }

    public class ShotRunner : MonoBehaviour
    {
        IEnumerator Start()
        {
            float t0 = Time.realtimeSinceStartup;
            while (GameManager.Instance == null && Time.realtimeSinceStartup - t0 < 60f) yield return null;
            var gm = GameManager.Instance;
            yield return new WaitForSeconds(1f);
            var cam = Camera.main;
            if (Mode.Contains("map"))
            {
                var map = WorldMapDiorama.Instance;
                gm.StartFromSplash(); yield return new WaitForSeconds(6.5f);
                RenderCurrent(cam, "map_overview");
                map.Select(map.Sites.Find(x => x.Region.Id == "gizemli")); yield return new WaitForSeconds(2.6f);
                RenderCurrent(cam, "map_gizemli");
                gm.BackToSplash(); yield return new WaitForSeconds(2.5f);
            }
            if (Mode.Contains("aerial"))
            {
                // Web haritalarıyla aynı kuşbakışı açı: uzun lens, kuzeye bakış (harita üstü = +Z)
                gm.UnlockAllForTesting = true;
                foreach (var reg in GameData.Regions.Where(r => r.Level > 0))
                {
                    gm.StartFromSplash(); yield return new WaitForSeconds(2f);
                    gm.SelectRegion(reg); yield return new WaitForSeconds(3f);
                    gm.FinishStory(); yield return new WaitForSeconds(2f);
                    gm.SkipDescent(); yield return new WaitForSeconds(2.5f);
                    gm.Player.SetVisible(false);
                    DayNightCycle.Instance.ResetDay(21.5f); yield return new WaitForSeconds(0.8f);
                    var look = reg.Id == "sisoren" ? new Vector3(0, 8, 2) : reg.Id == "golge_sehir" ? new Vector3(0, 0, -6) : new Vector3(0, 0, 4);
                    float span = reg.Id == "sisoren" ? 118f : reg.Id == "golge_sehir" ? 112f : 112f;
                    float oldFov = cam.fieldOfView;
                    float oldFar = cam.farClipPlane;
                    cam.fieldOfView = 30f; cam.farClipPlane = 2000f;
                    // Sokak seviyesine ayarlı sis yüksekten her şeyi yutar: kare alınırken kısılır (haritalardaki gibi sis yerde kalır)
                    float oldDensity = RenderSettings.fogDensity;
                    RenderSettings.fogDensity = oldDensity * 0.1f;
                    Render(cam, look + new Vector3(0, span * 1.05f, -span * 1.0f), look, reg.Id + "_kusbakisi", 1600, 900);
                    // Afiş karesi: daha yakın, haritadaki gibi binalar ön planda
                    var heroLook = reg.Id == "sisoren" ? new Vector3(8, 10, 2) : reg.Id == "golge_sehir" ? new Vector3(0, 0, -6) : new Vector3(0, 0, 2);
                    float heroSpan = reg.Id == "sisoren" ? 84f : reg.Id == "golge_sehir" ? 78f : 72f;
                    Render(cam, heroLook + new Vector3(0, heroSpan * 1.02f, -heroSpan), heroLook, reg.Id + "_afis", 1920, 1080);
                    cam.fieldOfView = 42f;
                    Render(cam, look + new Vector3(-span * 0.22f, span * 0.3f, -span * 0.42f), look, reg.Id + "_alcak", 1600, 900);
                    RenderSettings.fogDensity = oldDensity;
                    cam.fieldOfView = oldFov; cam.farClipPlane = oldFar;
                    gm.BackToSplash(); yield return new WaitForSeconds(2.5f);
                }
            }
            if (Mode.Contains("towns"))
            {
                gm.UnlockAllForTesting = true;
                string only = System.Environment.GetEnvironmentVariable("DEDEKTIF_TOWNS");
                foreach (var reg in GameData.Regions.Where(r => r.Level > 0 && (string.IsNullOrEmpty(only) || only.Contains(r.Id))))
                {
                    gm.StartFromSplash(); yield return new WaitForSeconds(2f);
                    gm.SelectRegion(reg); yield return new WaitForSeconds(3f);
                    gm.FinishStory(); yield return new WaitForSeconds(2f);
                    gm.SkipDescent(); yield return new WaitForSeconds(2.5f);
                    var town = gm.Town; var cs = town.CrimeScene;
                    gm.Player.SetVisible(false);
                    foreach (var hour in new[] { 21.5f, 12.5f })
                    {
                        DayNightCycle.Instance.ResetDay(hour); yield return new WaitForSeconds(0.6f);
                        string tag = reg.Id + (hour > 20 ? "_gece" : "_gun");
                        Render(cam, cs + new Vector3(-14f, 14f, -26f), cs + new Vector3(0, 1f, 4f), tag + "_1genel");
                        var sp = town.PlayerSpawn; var f = town.PlayerSpawnRotation * Vector3.forward;
                        Render(cam, sp - f * 1.5f + Vector3.up * 1.7f, sp + f * 12f + Vector3.up * 1.4f, tag + "_2sokak");
                        int bi = 0;
                        foreach (var b in town.Buildings.Values.Take(3))
                        {
                            var fwd = -b.Root.forward;   // ön cephe yerel -Z
                            var door = b.Root.position;
                            Render(cam, door + fwd * 11f + Vector3.up * 2.2f + b.Root.right * 2.5f, door + Vector3.up * 3.6f, tag + "_3bina" + bi);
                            bi++;
                        }
                    }
                    if (Mode.Contains("webexport") && (reg.Id == "yikikkoy" || reg.Id == "karaorman"))
                        yield return WebExport(cam, gm, town, reg.Id);
                    if (Mode.Contains("orman") && town.NodePositions.Count > 0)
                    {
                        // Karaorman: her noktada göz hizasından patikaya doğru (gece ve alacakaranlık) + alçak kuşbakışı
                        var keys = town.NodePositions.Keys.ToList();
                        foreach (var hour in new[] { 22f, 18f })
                        {
                            DayNightCycle.Instance.ResetDay(hour); yield return new WaitForSeconds(0.6f);
                            foreach (var k in keys)
                            {
                                var p0 = town.NodePositions[k];
                                var other = keys.Where(o => o != k).OrderBy(o => (town.NodePositions[o] - p0).sqrMagnitude).First();
                                var dir = town.NodePositions[other] - p0; dir.y = 0; dir.Normalize();
                                var eye = p0 - dir * 3f; eye.y = town.Terrain != null ? town.Terrain.Height(eye.x, eye.z) + 1.7f : 1.7f;
                                var at = p0 + dir * 14f; at.y = eye.y - 0.3f;
                                Render(cam, eye, at, $"orman_{hour:00}_{k}");
                            }
                        }
                        Render(cam, new Vector3(-40f, 34f, -70f), new Vector3(10f, 0f, 5f), "orman_18_genel", 1600, 900);
                    }
                    if (Mode.Contains("cevre"))
                    {
                        // Gökyüzü, göl suyu ve mezarlık: gece ve gündüz
                        var cem = GameObject.Find("Mezarlık");
                        Log($"cevre {reg.Id}: mezarlık={(cem != null ? cem.transform.position.ToString() : "YOK")} göl={(town.Lake != null)} gök={RenderSettings.skybox?.shader?.name}");
                        foreach (var hour in new[] { 22f, 17.8f, 11f })
                        {
                            DayNightCycle.Instance.ResetDay(hour); yield return new WaitForSeconds(0.6f);
                            string tag = $"{reg.Id}_{hour:00}";
                            var sp = town.PlayerSpawn; var f = town.PlayerSpawnRotation * Vector3.forward;
                            Render(cam, sp + Vector3.up * 1.6f, sp + f * 30f + Vector3.up * 14f, tag + "_gokyuzu");
                            if (cem != null)
                            {
                                var c = cem.transform;
                                Render(cam, c.position - c.forward * 16f + Vector3.up * 3.2f + c.right * 3f, c.position + Vector3.up * 0.8f, tag + "_mezarlik");
                                Render(cam, c.position - c.forward * 5.5f + Vector3.up * 1.6f, c.position + c.forward * 2f + Vector3.up * 0.7f, tag + "_mezarlik_ic");
                            }
                            if (town.Lake != null)
                            {
                                var lp = town.Lake.position;
                                foreach (var sgn in new[] { -1f, 1f })
                                {
                                    var shore = new Vector3(lp.x, 0, lp.z) + town.Lake.right * 113f * sgn;
                                    var dir = (new Vector3(lp.x, 0, lp.z) - shore).normalized;
                                    Render(cam, shore + Vector3.up * 3f, shore + dir * 60f + Vector3.up * 1f, tag + "_gol" + (sgn < 0 ? "A" : "B"));
                                }
                            }
                        }
                    }
                    if (Mode.Contains("yz"))
                    {
                        // Yerel yapay zekâ: her kasabada iki kişiye selam, hal hatır, övgü, suçlama, takip ve konu dışı sorular
                        string[] qs = { "Merhaba", "Nasılsın, naber?", "Çok yardımcı oldun, teşekkür ederim", "Katil sensin, itiraf et!",
                                        "O gece neredeydin?", "Neden peki?", "Kanıtla o zaman", "Hava bugün nasıl sence?", "Kurbanı kim öldürmüş olabilir?" };
                        Dedektif3D.AI.LocalAi.Reset();
                        foreach (var n in GameData.Npcs.Take(2))
                            foreach (var q in qs)
                            {
                                var r = Dedektif3D.AI.LocalAi.Answer(reg.Id, n, gm.GuiltyId, q, System.Linq.Enumerable.Empty<ClueDef>());
                                Log($"yz {reg.Id} {n.Name}{(n.Id == gm.GuiltyId ? " (KATİL)" : "")} | S: {q} | C: {r.Text} [{r.Emotion}, +{r.Stress}]");
                            }
                    }
                    if (Mode.Contains("studyo"))
                    {
                        // Aynı ışıkta yan yana: solgun görünenler ile normal görünenler (oda ışığı mı, model mi?)
                        var keys = new[] { "npc_204", "npc_105_talk", "npc_212", "selma", "gunes", "npc_607" };
                        var root = new GameObject("Studyo").transform; root.position = cs + new Vector3(0, 0, -8f);
                        for (int k = 0; k < keys.Length; k++)
                        {
                            var slot = new GameObject(keys[k]).transform; slot.SetParent(root, false); slot.localPosition = new Vector3((k - 2.5f) * 0.9f, 0, 0);
                            if (Physics.Raycast(slot.position + Vector3.up * 30f, Vector3.down, out var hit, 60f)) slot.position = hit.point;
                            slot.rotation = Quaternion.Euler(0, 180, 0);
                            var ha = Dedektif3D.World.HumanLibrary.Spawn(slot, keys[k], true, false, null);
                            Log($"studyo {keys[k]}: {(ha != null ? ha.name : "YOK")}");
                        }
                        yield return new WaitForSeconds(0.5f);
                        Render(cam, root.position + new Vector3(0, 1.5f, -4.2f), root.position + Vector3.up * 1.2f, $"{reg.Id}_studyo", 1600, 700);
                        Object.Destroy(root.gameObject);
                    }
                    if (Mode.Contains("insan"))
                    {
                        // Üretilmiş (MPFB) insanlar: her NPC'ye önden, göğüs hizasından bak
                        int ni = 0;
                        foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None).Take(10))
                        {
                            var t = npc.transform; var p = t.position;
                            Render(cam, p + t.forward * 2.4f + Vector3.up * 1.6f, p + Vector3.up * 1.25f, $"{reg.Id}_insan{ni}", 960, 720);
                            var an = npc.GetComponentInChildren<Animator>();
                            var hb = an != null && an.isHuman ? an.GetBoneTransform(HumanBodyBones.Head) : null;
                            if (hb != null)
                            {
                                var face = hb.position + Vector3.up * 0.08f; var fw = t.forward; fw.y = 0; fw.Normalize();
                                Render(cam, face + fw * 0.75f + Vector3.up * 0.03f, face, $"{reg.Id}_yuz{ni}_{npc.name.Replace("NPC_", "")}", 480, 480);
                            }
                            ni++;
                            var smr = npc.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                            Log($"{reg.Id} insan {npc.name}: smr={smr.Length} anim={(npc.GetComponentInChildren<Animator>()?.runtimeAnimatorController != null)}");
                            if (System.Environment.GetEnvironmentVariable("DEDEKTIF_MATDUMP") == "1")
                                foreach (var r in smr) foreach (var m in r.sharedMaterials)
                                    if (m != null) Log($"   mat {npc.name} r={r.name} m={m.name} sh={m.shader.name} bc={(m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString() : "-")} tex={(m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") ? m.GetTexture("_BaseMap").name : "-")} em={(m.HasProperty("_EmissionColor") ? m.GetColor("_EmissionColor").ToString() : "-")}/{m.IsKeywordEnabled("_EMISSION")} surf={(m.HasProperty("_Surface") ? m.GetFloat("_Surface") : -1)} q={m.renderQueue} kw={string.Join(",", m.shaderKeywords)}");
                        }
                    }
                    if (Mode.Contains("yerlesim"))
                    {
                        // Delil yerleşimi: her delile odanın içinden, insan gözü hizasından bakılır
                        foreach (var inst in town.Interiors.Values.Where(i => i.ClueObjects.Count > 0).Take(4))
                            foreach (var kv in inst.ClueObjects)
                            {
                                var p = kv.Value.transform.position;
                                var local = inst.Root.InverseTransformPoint(p);
                                var toCenter = (inst.Root.position + inst.Root.forward * -0.5f - p); toCenter.y = 0;
                                var eye = p + toCenter.normalized * 1.5f; eye.y = inst.Root.position.y + 1.65f;
                                var cd = GameData.Clue(kv.Key);
                                Render(cam, eye, p + Vector3.up * 0.05f, $"{reg.Id}_yer_{inst.Def.Key}_{kv.Key}", 960, 640);
                                Log($"{reg.Id} yer {inst.Def.Key} {kv.Key} {cd.Name}: tür={Dedektif3D.World.ClueModels.KindFor(cd.Name)} yerel=({local.x:0.0},{local.y:0.00},{local.z:0.0}) gizli={cd.Hidden}");
                            }
                    }
                    if (Mode.Contains("karaharita") && reg.Id == "karaorman")
                    {
                        // Web Karaorman haritası: öbür kasabalar gibi dörtte üç açılı orman görüntüsü + noktaların görüntüdeki yerleri (JSON)
                        gm.Player.SetVisible(false);
                        var hiddenComp = Dedektif3D.Gameplay.HelperCompanion.All.Where(h => h != null).Select(h => h.gameObject).ToList();
                        foreach (var h in hiddenComp) h.SetActive(false);
                        DayNightCycle.Instance.ResetDay(18.6f); yield return new WaitForSeconds(1f);
                        float fogWas = RenderSettings.fogDensity; RenderSettings.fogDensity = fogWas * 0.22f;
                        var nodes = town.NodePositions;
                        var c = Vector3.zero; foreach (var v in nodes.Values) c += v; c /= nodes.Count;
                        const int W = 1920, H = 1080;   // web ortak kasaba haritası: tam ekran 16:9
                        float oldFov = cam.fieldOfView, oldAspect = cam.aspect, oldFar = cam.farClipPlane;
                        cam.fieldOfView = 36f; cam.aspect = W / (float)H; cam.farClipPlane = 2500f;
                        var tpc = cam.GetComponent<ThirdPersonCamera>(); var dir = cam.GetComponent<CinematicDirector>(); var fx = cam.GetComponent<CameraFx>();
                        if (tpc) tpc.enabled = false; if (dir) dir.enabled = false; if (fx) fx.enabled = false;
                        var look = Quaternion.Euler(58f, 0f, 0f);
                        float dist = 80f;
                        for (; dist < 600f; dist += 4f)
                        {
                            cam.transform.SetPositionAndRotation(c - look * Vector3.forward * dist, look);
                            bool ok = true;
                            foreach (var v in nodes.Values)
                            {
                                var vp = cam.WorldToViewportPoint(v + Vector3.up * 1.5f);
                                // noktalar web'in kullandığı bölgeye sığsın: yatayda %6-94, dikeyde üstten %12-76 (alt şerit konuşma kutusu)
                                if (vp.x < 0.08f || vp.x > 0.92f || vp.y < 0.27f || vp.y > 0.9f) { ok = false; break; }
                            }
                            if (ok) break;
                        }
                        // ortala: noktaların görüntüdeki kutusunu dikey bölgenin ortasına kaydır
                        var json = new System.Text.StringBuilder("{");
                        bool first = true;
                        foreach (var kv in nodes)
                        {
                            var vp = cam.WorldToViewportPoint(kv.Value + Vector3.up * 1.5f);
                            var inv = System.Globalization.CultureInfo.InvariantCulture;
                            json.Append(first ? "" : ",").Append("\"").Append(kv.Key).Append("\":[")
                                .Append((vp.x * 100f).ToString("0.0", inv)).Append(",").Append(((1f - vp.y) * 100f).ToString("0.0", inv)).Append("]");
                            first = false;
                        }
                        json.Append("}");
                        string dirOut = Path.GetFullPath(Path.Combine("..", "wwwroot", "images", "towns", "karaorman"));
                        Directory.CreateDirectory(dirOut);
                        var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
                        cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                        var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
                        File.WriteAllBytes(Path.Combine(dirOut, "karaorman_map.jpg"), tex.EncodeToJPG(90));
                        File.WriteAllBytes(Path.Combine(OutDir, "karaorman_map.jpg"), tex.EncodeToJPG(90));
                        RenderTexture.active = null; cam.targetTexture = null; rt.Release();
                        File.WriteAllText(Path.Combine(dirOut, "karaorman_map.json"), json.ToString());
                        Log($"karaharita: uzaklık={dist} {json}");
                        cam.fieldOfView = oldFov; cam.aspect = oldAspect; cam.farClipPlane = oldFar; cam.ResetAspect();
                        if (tpc) tpc.enabled = true; if (dir) dir.enabled = true; if (fx) fx.enabled = true;
                        RenderSettings.fogDensity = fogWas;
                        foreach (var h in hiddenComp) h.SetActive(true);
                    }
                    if (Mode.Contains("vitrin"))
                    {
                        // README vitrini: geniş sinematik, dörtte üç kuşbakışı ve sokak seviyesi; sis kısılır, 1920x1080
                        gm.Player.SetVisible(false);
                        var center = Vector3.zero;
                        var csW = town.CrimeScene;
                        if (town.NodePositions.Count > 0) { center = Vector3.zero; foreach (var v in town.NodePositions.Values) center += v; center /= town.NodePositions.Count; }
                        else foreach (var b in town.Buildings.Values) center += b.Root.position / Mathf.Max(1, town.Buildings.Count);
                        foreach (var hour in new[] { 19.2f, 21.5f })
                        {
                            DayNightCycle.Instance.ResetDay(hour); yield return new WaitForSeconds(0.8f);
                            float fog = RenderSettings.fogDensity; RenderSettings.fogDensity = fog * (reg.Id == "karaorman" ? 0.6f : 0.45f);
                            var away = csW - center; away.y = 0; if (away.sqrMagnitude < 1f) away = Vector3.back; away.Normalize();
                            string tag = $"{reg.Id}_vitrin_{(hour > 20 ? "gece" : "aksam")}";
                            if (reg.Id == "karaorman")
                            {
                                var nodes = town.NodePositions.Values.ToList();
                                for (int k = 0; k < Mathf.Min(3, nodes.Count); k++)
                                {
                                    var n0 = nodes[k]; var n1 = nodes[(k + 1) % nodes.Count];
                                    var d = (n1 - n0); d.y = 0; d.Normalize();
                                    var eye = n0 - d * 9f + Vector3.up * 2.4f;
                                    if (Physics.Raycast(eye + Vector3.up * 50f, Vector3.down, out var hh, 100f)) eye.y = hh.point.y + 2.2f;
                                    var from0 = n0 + Vector3.up * 2f;
                                    if (Physics.Linecast(from0, eye, out var blk)) eye = blk.point + (from0 - eye).normalized * 0.6f;   // kütük / kulübe içine girmesin
                                    RenderTo(cam, eye, n0 + d * 6f + Vector3.up * 1.2f, Path.Combine(OutDir, $"{tag}_{k}.jpg"), 1920, 1080, 50f);
                                }
                            }
                            else
                            {
                                var wideEye = csW + away * 24f + Vector3.up * 9f;
                                RenderTo(cam, wideEye, Vector3.Lerp(csW, center, 0.55f) + Vector3.up * 2.5f, Path.Combine(OutDir, $"{tag}_genis.jpg"), 1920, 1080, 52f);
                                var side = Vector3.Cross(Vector3.up, away);
                                RenderTo(cam, center + side * 55f - away * 35f + Vector3.up * 42f, center + Vector3.up * 2f, Path.Combine(OutDir, $"{tag}_kus.jpg"), 1920, 1080, 42f);
                                var sp = town.PlayerSpawn; var f = town.PlayerSpawnRotation * Vector3.forward;
                                RenderTo(cam, sp - f * 2f + Vector3.up * 1.65f, sp + f * 14f + Vector3.up * 2.2f, Path.Combine(OutDir, $"{tag}_sokak.jpg"), 1920, 1080, 55f);
                                if (town.Lake != null)
                                {
                                    var lp = town.Lake.position; lp.y = 0;
                                    var toV = (center - lp); toV.y = 0; toV.Normalize();
                                    var shore = center - toV * 38f;
                                    RenderTo(cam, shore + Vector3.up * 6f, center + Vector3.up * 6f, Path.Combine(OutDir, $"{tag}_golden.jpg"), 1920, 1080, 55f);
                                }
                            }
                            RenderSettings.fogDensity = fog;
                        }
                    }
                    if (Mode.Contains("denetim"))
                    {
                        DayNightCycle.Instance.ResetDay(13f); yield return new WaitForSeconds(1.5f);
                        gm.Player.SetVisible(true);
                        var finds = DedektifAudit.Run(reg.Id, OutDir);
                        int fi = 0;
                        foreach (var f in finds.Take(14))
                        {
                            var look = f.Pos;
                            var eye = look + new Vector3(1.7f, 0.9f, -1.7f);
                            RenderTo(cam, eye, look, Path.Combine(OutDir, $"{reg.Id}_denetim_{fi++:00}_{f.Kind}.jpg"), 900, 640, 50f);
                        }
                    }
                    if (Mode.Contains("detay"))
                    {
                        // Her binanın önü (kulübe çevresi, cephe eşyası) ve Yıkıkköy kıyısı
                        gm.Player.SetVisible(false);
                        DayNightCycle.Instance.ResetDay(16.5f); yield return new WaitForSeconds(1f);
                        float fogD = RenderSettings.fogDensity; RenderSettings.fogDensity = fogD * 0.5f;
                        int bi = 0;
                        foreach (var b in town.Buildings.Values.Concat(town.DecorBuildings).Take(12))
                        {
                            var broot = b.Root; var bf = -broot.forward;
                            var beye = broot.position + bf * 10f + broot.right * 4f + Vector3.up * 3.2f;
                            RenderTo(cam, beye, broot.position + Vector3.up * 1.4f, Path.Combine(OutDir, $"{reg.Id}_detay_{bi++:00}_{b.Def.Key}.jpg"), 1280, 800, 55f);
                        }
                        if (reg.Id == "yikikkoy")
                        {
                            var sp0 = new Vector3(38f, 0, 8f); var sn = new Vector3(0.81f, 0, 0.59f); var st = new Vector3(-0.59f, 0, 0.81f);
                            for (int k = 0; k < 4; k++)
                            {
                                var ke = sp0 + st * (-30f + k * 18f) - sn * 9f; ke.y = 3f;
                                RenderTo(cam, ke, ke + sn * 12f + st * 6f - Vector3.up * 2.2f, Path.Combine(OutDir, $"{reg.Id}_kiyi_{k}.jpg"), 1280, 800, 55f);
                            }
                        }
                        RenderSettings.fogDensity = fogD;
                    }
                    if (Mode.Contains("canli"))
                    {
                        DayNightCycle.Instance.ResetDay(16f); yield return new WaitForSeconds(2.5f);
                        // Hayvanlar: her türden birer yakın çekim
                        var seen = new System.Collections.Generic.HashSet<Dedektif3D.World.AnimalLife.Kind>();
                        foreach (var an in Object.FindObjectsByType<Dedektif3D.World.AnimalLife>(FindObjectsSortMode.None))
                        {
                            if (!seen.Add(an.kind)) continue;
                            var at = an.transform; float size = an.kind == Dedektif3D.World.AnimalLife.Kind.Horse || an.kind == Dedektif3D.World.AnimalLife.Kind.Cow ? 3.6f : an.kind == Dedektif3D.World.AnimalLife.Kind.Dog ? 1.6f : 0.9f;
                            Render(cam, at.position + at.right * size + at.forward * size * 0.6f + Vector3.up * size * 0.45f, at.position + Vector3.up * size * 0.2f, $"{reg.Id}_hayvan_{an.kind}", 960, 640);
                        }
                        Log($"canli {reg.Id}: hayvan türleri={string.Join(",", seen)} yan karakter={Object.FindObjectsByType<Dedektif3D.Gameplay.PatronInteractable>(FindObjectsSortMode.None).Length}");
                        // Ceset: örtülü ve örtü kalkmış
                        var cs2 = town.CrimeScene;
                        Render(cam, cs2 + new Vector3(2.2f, 1.4f, -1.6f), cs2 + Vector3.up * 0.15f, $"{reg.Id}_ceset_ortulu", 1280, 800);
                        Dedektif3D.World.CorpseReveal.Current?.Reveal(30f);
                        yield return new WaitForSeconds(2.2f);
                        Render(cam, cs2 + new Vector3(1.6f, 1.2f, -1.2f), cs2 + Vector3.up * 0.15f, $"{reg.Id}_ceset_acik", 1280, 800);
                    }
                    if (Mode.Contains("kadro"))
                    {
                        // Dedektif ve Çetin: önden boy, yandan siluet (rütbe farkı okunuyor mu?)
                        gm.Player.SetVisible(true);
                        DayNightCycle.Instance.ResetDay(16.5f); yield return new WaitForSeconds(1.2f);
                        var pt = gm.Player.transform;
                        var f2 = pt.forward; f2.y = 0; f2.Normalize();
                        Render(cam, pt.position + f2 * 4.2f + Vector3.up * 1.4f + Vector3.Cross(Vector3.up, f2) * 1.2f, pt.position + Vector3.up * 1.0f, reg.Id + "_kadro_on", 1280, 900);
                        Render(cam, pt.position + Vector3.Cross(Vector3.up, f2) * 4.5f + Vector3.up * 1.3f, pt.position + Vector3.up * 1.0f, reg.Id + "_kadro_yan", 1280, 900);
                        var comp = Dedektif3D.Gameplay.HelperCompanion.All.FirstOrDefault(h => h != null);
                        if (comp != null)
                        {
                            var ct = comp.transform; var cf = ct.forward; cf.y = 0; cf.Normalize();
                            Render(cam, ct.position + cf * 2.6f + Vector3.up * 1.55f, ct.position + Vector3.up * 1.45f, reg.Id + "_kadro_cetin_yakin", 900, 900);
                        }
                        var pf = pt.position + f2 * 2.2f + Vector3.up * 1.6f;
                        Render(cam, pf, pt.position + Vector3.up * 1.55f, reg.Id + "_kadro_dedektif_yakin", 900, 900);
                        gm.Player.SetVisible(false);
                    }
                    // İç mekân ve simülasyonun kendi delil fotoğrafı
                    foreach (var inst in town.Interiors.Values)
                        Render(cam, inst.Spawn.position + new Vector3(0, 1.7f, -1.0f), inst.Spawn.position + new Vector3(0, 1.2f, 5.0f), reg.Id + "_ic_" + inst.Def.Key);
                    foreach (var c in (System.Environment.GetEnvironmentVariable("DEDEKTIF_ALLCLUES") == "1" ? GameData.Clues : GameData.Clues.Where(x => x.Id % 10 <= 3 && x.Id < 4040 || x.Node != null).Take(8)))
                    {
                        var snap = Dedektif3D.World.ClueSnapshot.Get(c);
                        if (snap != null) File.WriteAllBytes(Path.Combine(OutDir, reg.Id + "_delil_" + c.Id + ".png"), snap.EncodeToPNG());
                        Log($"{reg.Id} delil {c.Id} {c.Name}: tür={ClueModels.KindFor(c.Name)} kan={c.HasBlood} foto {(snap != null ? "var" : "YOK")}");
                    }
                    // 3D inceleme masası: normal, UV ve toz ışığında birer kare
                    var insp = ClueInspector.Ensure(); insp.Standalone = true;
                    foreach (var c in GameData.Clues.Where(x => x.HasBlood || x.HasPrint).Take(2))
                    {
                        insp.Open(c);
                        foreach (var mode in new[] { ClueInspector.LightMode.Normal, ClueInspector.LightMode.UV, ClueInspector.LightMode.Dust })
                        {
                            insp.SetMode(mode, mode == ClueInspector.LightMode.UV && c.HasBlood, mode == ClueInspector.LightMode.Dust && c.HasPrint);
                            insp.Orbit(new Vector2(25f, 0f));
                            yield return null; yield return null;
                            insp.RenderNow(); // batch modunda WaitForEndOfFrame hiç dönmez
                            var prev = RenderTexture.active; RenderTexture.active = insp.Texture;
                            var tex = new Texture2D(insp.Texture.width, insp.Texture.height, TextureFormat.RGB24, false);
                            tex.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0); tex.Apply(); RenderTexture.active = prev;
                            File.WriteAllBytes(Path.Combine(OutDir, $"{reg.Id}_inceleme_{c.Id}_{mode}.png"), tex.EncodeToPNG());
                        }
                        Log($"{reg.Id} inceleme {c.Id} {c.Name}: model={ClueModels.KindFor(c.Name)}, gözlem={insp.Observations.Count}, kan noktası={insp.BloodPoint}");
                        insp.Close();
                    }
                    insp.Standalone = false;
                    Log($"{reg.Id}: {town.Buildings.Count} bina, {town.Interiors.Count} oda, {GameData.Npcs.Count} şüpheli, {GameData.Clues.Count} delil");
                    gm.BackToSplash(); yield return new WaitForSeconds(2.5f);
                }
            }
            if (Mode.Contains("sound")) Log("sesler: " + AudioManager.DebugClipStats());
            if (Mode.Contains("story"))
            {
                gm.UnlockAllForTesting = true;
                // ---- Yıkıkköy: Kızıl Ay gecesi ----
                var yr = GameData.Regions.Find(r => r.Id == "yikikkoy");
                gm.StartFromSplash(); yield return new WaitForSeconds(2f);
                gm.SelectRegion(yr); yield return new WaitForSeconds(3f);
                gm.FinishStory(); yield return new WaitForSeconds(2f);
                gm.SkipDescent(); yield return new WaitForSeconds(2.5f);
                var shore = new[] { "iskele_ambari", "balikci_barakasi", "kayikhane", "su_degirmeni", "gol_feneri" };
                var inland = GameData.Buildings.Where(b => b.Enterable && !shore.Contains(b.Key)).Take(12).ToList();
                for (int i = 0; i < inland.Count; i++)
                {
                    gm.EnterBuilding(inland[i]); yield return new WaitForSeconds(1.6f);
                    gm.ConfirmExitBuilding(); yield return new WaitForSeconds(1.8f);
                    int v = gm.VisitedCount;
                    if (v == 4)
                    {
                        bool ledger = gm.Town.OutdoorClues.TryGetValue(4999, out var lg) && lg.activeSelf;
                        var killer = GameData.Npc(gm.GuiltyId);
                        Log($"YIKIKKÖY 4 bina: göl defteri görünür={ledger}, metinde katil var={GameData.Clue(4999).Description.Contains(killer.Name)}");
                    }
                    if (v == 5 || v == 8 || v == 10)
                    {
                        var flooded = GameData.Buildings.Where(b => shore.Contains(b.Key) && gm.Town.Buildings.TryGetValue(b.NpcId, out var bi) && bi.StatusLabel != null && bi.StatusLabel.text == "SULAR ALTINDA").Select(b => b.Key);
                        Log($"YIKIKKÖY {v} bina: sular altında [{string.Join(",", flooded)}], göl y={gm.Town.Lake.localPosition.y:0.00}");
                    }
                }
                Log($"YIKIKKÖY 12 bina: durum='{gm.AutopsyStatus}'");
                yield return new WaitForSeconds(5f);
                Render(cam, gm.Player.transform.position + Vector3.up * 2f - gm.Player.transform.forward * 3f, gm.Player.transform.position + gm.Player.transform.forward * 6f, "hikaye_yikikkoy_aybatti");
                RenderCurrent(cam, "hikaye_yikikkoy_suclama");
                gm.BackToSplash(); yield return new WaitForSeconds(3f);

                // ---- Karaorman: sis, Çetin, ceset, Gece Çizelgesi ----
                var kr = GameData.Regions.Find(r => r.Id == "karaorman");
                gm.StartFromSplash(); yield return new WaitForSeconds(2f);
                gm.SelectRegion(kr); yield return new WaitForSeconds(3f);
                gm.FinishStory(); yield return new WaitForSeconds(2f);
                gm.SkipDescent(); yield return new WaitForSeconds(2.5f);
                var route = new[] { "giris", "kesim", "dere", "kayin", "avci", "komur", "giris", "kesim", "hizar", "bataklik", "dere", "kayin", "sifaci", "ulu_cam", "kayin", "dere", "bataklik" };
                foreach (var node in route)
                {
                    if (!gm.Town.NodePositions.TryGetValue(node, out var np)) { Log("KARAORMAN nokta yok: " + node); continue; }
                    gm.Player.Teleport(np + new Vector3(0.5f, 0.3f, 0.5f), Quaternion.identity);
                    yield return new WaitForSeconds(0.5f);
                    if (gm.ForestSteps == 9) { yield return new WaitForSeconds(6f); Log($"KARAORMAN 9 adım: Çetin kayıp={gm.CetinGone}, sis={DayNightCycle.StoryFogBoost:0.00}"); }
                    if (node == "bataklik" && !gm.BodyFound)
                    {
                        gm.InspectCorpse(gm.Town.CrimeScene); yield return new WaitForSeconds(1.5f);
                        Log($"KARAORMAN ceset bulundu={gm.BodyFound}");
                    }
                }
                Log($"KARAORMAN {gm.ForestSteps} adım: sis kapandı={gm.FogClosed}, görülen nokta={gm.VisitedNodes.Count}, durum='{gm.AutopsyStatus}'");
                foreach (var n in GameData.Npcs) gm.Placements[n.Id] = n.Id == gm.GuiltyId ? GameData.Current.MurderNode : n.AlibiNode;
                Log($"KARAORMAN doğrulama: {gm.CheckTimeline()}/{GameData.Npcs.Count} doğru, kalan hak={gm.ChecksLeft}");
                gm.OpenAccuse(); yield return new WaitForSeconds(1f);
                RenderCurrent(cam, "hikaye_karaorman_cizelge");
                var cards = gm.SealTimeline(out bool solved, out int accused);
                Log($"KARAORMAN çizelge çözüldü={solved}, suçlanan={accused}, katil={gm.GuiltyId}, kart={cards.Count} [{string.Join(" | ", cards.Select(c => c.Title))}]");
                gm.UI.KaraormanTimeline.Close();
                var wrongTree = GameData.Npcs.First(n => n.Id != gm.GuiltyId);
                gm.Placements[wrongTree.Id] = GameData.Current.MurderNode;
                gm.SealTimeline(out bool solved2, out _);
                Log($"KARAORMAN masum da Ulu Çam'daysa çözüldü={solved2} (beklenen False)");
                gm.BackToSplash(); yield return new WaitForSeconds(3f);
            }
            if (Mode.Contains("materials")) Log("materials saved: " + DedektifBuild.SnapshotMaterials());
            Log("DONE");
            EditorApplication.Exit(0);
        }

        /// <summary>
        /// Web'de çizimi olmayan Yıkıkköy / Karaorman görsellerini 3D oyundan üretir: delil fotoğrafı, şüpheli portresi,
        /// iç mekân ve orman noktası. Var olan (Antigravity) görselin üstüne asla yazmaz; DEDEKTIF_WEBOUT verilirse oraya yazar.
        /// </summary>
        IEnumerator WebExport(Camera cam, GameManager gm, Dedektif3D.World.TownGenerator town, string id)
        {
            string webRoot = System.Environment.GetEnvironmentVariable("DEDEKTIF_WEBOUT") ?? Path.GetFullPath(Path.Combine("..", "wwwroot", "images", "towns"));
            string root = Path.Combine(webRoot, id);
            string real = Path.GetFullPath(Path.Combine("..", "wwwroot", "images", "towns", id));
            foreach (var sub in new[] { "deliller", "npcler", "interiors", "noktalar" }) Directory.CreateDirectory(Path.Combine(root, sub));
            bool Missing(string rel) => !File.Exists(Path.Combine(real, rel)) && !File.Exists(Path.Combine(real, Path.ChangeExtension(rel, ".png")));
            int made = 0;

            // ---- Deliller: stüdyo fotoğrafı (ClueSnapshot) ----
            foreach (var c in GameData.Clues)
            {
                string rel = Path.Combine("deliller", c.Id + ".jpg");
                if (!Missing(rel)) continue;
                var snap = Dedektif3D.World.ClueSnapshot.Get(c);
                if (snap == null) { Log($"web {id} delil {c.Id} YOK"); continue; }
                File.WriteAllBytes(Path.Combine(root, rel), snap.EncodeToJPG(90));
                made++;
                if (made % 10 == 0) yield return null;
            }
            Log($"web {id}: delil {made}");

            // ---- Orman noktaları (Karaorman): gece, sisli patika, bir sonraki noktaya bakış ----
            if (town.NodePositions.Count > 0)
            {
                DayNightCycle.Instance.ResetDay(22.5f); yield return new WaitForSeconds(0.6f);
                gm.Player.SetVisible(false);
                var nodes = town.NodePositions.ToList();
                foreach (var kv in nodes)
                {
                    string rel = Path.Combine("noktalar", kv.Key + ".jpg");
                    if (!Missing(rel)) continue;
                    var p = kv.Value;
                    var next = nodes.Where(o => o.Key != kv.Key).OrderBy(o => (o.Value - p).sqrMagnitude).Select(o => o.Value).FirstOrDefault();
                    var baseDir = next - p; baseDir.y = 0; if (baseDir.sqrMagnitude < 1f) baseDir = Vector3.forward; baseDir.Normalize();
                    // 8 yön dene: kamera noktanın 5 m gerisinde, göz hizasında; önü en açık ve noktaya bakan yönü seç
                    Vector3 bestEye = Vector3.zero, bestLook = Vector3.zero; float bestScore = -1f;
                    for (int k = 0; k < 8; k++)
                    {
                        var dir = Quaternion.Euler(0, k * 45f, 0) * baseDir;
                        var eye = p - dir * 5f;
                        eye.y = (Physics.Raycast(eye + Vector3.up * 60f, Vector3.down, out var hit, 120f) ? hit.point.y : p.y) + 1.75f;
                        var look = p + dir * 4f + Vector3.up * 1.2f;
                        float score = 0f;
                        if (!Physics.Linecast(eye, look)) score += 10f;
                        if (!Physics.SphereCast(eye, 0.6f, (look - eye).normalized, out _, 9f)) score += 5f;
                        if (!Physics.CheckSphere(eye, 0.5f)) score += 3f;
                        score -= k == 0 ? 0f : 0.5f;   // eşitlikte bir sonraki noktaya bakan yön
                        if (score > bestScore) { bestScore = score; bestEye = eye; bestLook = look; }
                    }
                    RenderTo(cam, bestEye, bestLook, Path.Combine(root, rel), 1600, 900, 55f);
                    made++;
                    yield return null;
                }
            }

            // ---- İç mekânlar: odaya girilir, oyuncu gizlenir, kapıdan odanın içine bakılır ----
            foreach (var inst in town.Interiors.Values.ToList())
            {
                string rel = Path.Combine("interiors", inst.Def.Key + "_interior.jpg");
                if (!Missing(rel)) continue;
                gm.EnterBuilding(inst.Def); yield return new WaitForSeconds(2.2f);
                gm.UI.DebugCloseModal();
                gm.Player.SetVisible(false);
                var r = inst.Root;
                var fit = Dedektif3D.World.InteriorFit.ScaleFor(inst.Def);
                var hidden = Dedektif3D.Gameplay.HelperCompanion.All.Where(h => h != null && h.gameObject.activeSelf).Select(h => h.gameObject).ToList();
                foreach (var h in hidden) h.SetActive(false);
                RenderTo(cam, r.TransformPoint(new Vector3(0.4f * fit.x, 1.7f, -3.3f * fit.y)), r.TransformPoint(new Vector3(-0.2f, 1.2f, 2.6f * fit.y)), Path.Combine(root, rel), 1600, 900, 64f);
                foreach (var h in hidden) h.SetActive(true);
                made++;
                gm.ConfirmExitBuilding(); yield return new WaitForSeconds(1.4f);
            }

            // ---- Portreler: kişi uzaktaki karanlık stüdyoya taşınır (tezgâh, direk, duvar kadraja girmez), çekilir, yerine konur ----
            var studio = new GameObject("PortreStüdyosu").transform;
            studio.position = new Vector3(6000f, 400f, 6000f);
            var wallMat = Dedektif3D.World.MaterialLibrary.Get("studio_wall", new Color(0.09f, 0.085f, 0.08f), 0.05f, 0f, Dedektif3D.World.MaterialLibrary.NoiseTexture);
            Dedektif3D.World.Shapes.Box("Fon", studio, new Vector3(0, 2f, 1.6f), new Vector3(8f, 6f, 0.2f), wallMat, null, false, 0.4f);
            Dedektif3D.World.Shapes.Box("Zemin", studio, new Vector3(0, -0.05f, 0), new Vector3(8f, 0.1f, 8f), wallMat, null, false, 0.4f);
            Light SL(Vector3 local, Color c, float i, float range)
            {
                var go = new GameObject("StüdyoIşığı"); go.transform.SetParent(studio, false); go.transform.localPosition = local;
                var l = go.AddComponent<Light>(); l.type = LightType.Point; l.color = c; l.intensity = i; l.range = range; l.shadows = LightShadows.Soft;
                return l;
            }
            SL(new Vector3(-0.9f, 2.1f, -1.2f), new Color(1f, 0.8f, 0.58f), 2.2f, 5f);   // gaz lambası tonu ana ışık
            SL(new Vector3(1.3f, 1.5f, -1.4f), new Color(0.45f, 0.55f, 0.75f), 0.6f, 5f);  // soğuk dolgu
            SL(new Vector3(0.4f, 2.4f, 0.9f), new Color(0.9f, 0.85f, 0.8f), 1.2f, 3f);     // saç ışığı
            var fogWas = RenderSettings.fog; RenderSettings.fog = false;
            foreach (var npc in Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None))
            {
                string rel = Path.Combine("npcler", "npc_" + npc.npcId + ".jpg");
                if (npc.npcId <= 0 || !Missing(rel)) continue;
                var t = npc.transform;
                var oldParent = t.parent; var oldPos = t.position; var oldRot = t.rotation;
                t.SetParent(null, true);
                t.SetPositionAndRotation(studio.position, Quaternion.Euler(0, 180f, 0));   // yüzü -Z, kameraya
                yield return null; yield return null;
                Vector3 face;
                if (npc.rig != null && npc.rig.Head != null && npc.rig.Head.position.y > studio.position.y + 0.8f) face = npc.rig.Head.position + Vector3.up * 0.02f;
                else
                {
                    float top = studio.position.y + 1.7f;
                    foreach (var rr in npc.GetComponentsInChildren<Renderer>()) if (rr.enabled && !(rr is ParticleSystemRenderer)) top = Mathf.Max(top, rr.bounds.max.y);
                    face = new Vector3(studio.position.x, Mathf.Min(top, studio.position.y + 2.1f) - 0.14f, studio.position.z);
                }
                RenderTo(cam, face + new Vector3(0.1f, -0.03f, -1.3f), face - Vector3.up * 0.22f, Path.Combine(root, rel), 768, 1024, 30f);
                t.SetParent(oldParent, true); t.SetPositionAndRotation(oldPos, oldRot);
                made++;
            }
            RenderSettings.fog = fogWas;
            Object.Destroy(studio.gameObject);
            Log($"web {id}: toplam {made} görsel -> {root}");
        }

        static void RenderTo(Camera cam, Vector3 pos, Vector3 look, string path, int w, int h, float fov = 0f)
        {
            var tpc = cam.GetComponent<ThirdPersonCamera>(); var dir = cam.GetComponent<CinematicDirector>(); var fx = cam.GetComponent<CameraFx>();
            if (tpc) tpc.enabled = false; if (dir) dir.enabled = false; if (fx) fx.enabled = false;
            float oldFov = cam.fieldOfView; if (fov > 0f) cam.fieldOfView = fov;
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToJPG(90));
            RenderTexture.active = null; cam.targetTexture = null; rt.Release();
            cam.fieldOfView = oldFov;
            if (tpc) tpc.enabled = true; if (dir) dir.enabled = true; if (fx) fx.enabled = true;
        }

        static void Log(string s)
        {
            Debug.Log("[SHOTS] " + s);
            for (int i = 0; i < 5; i++)
            {
                try { File.AppendAllText(Path.Combine(OutDir, "log.txt"), s + "\n"); return; }
                catch (IOException) { System.Threading.Thread.Sleep(200); }
            }
        }

        static void RenderCurrent(Camera cam, string name, int w = 1600, int h = 900)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            File.WriteAllBytes(Path.Combine(OutDir, name + ".jpg"), tex.EncodeToJPG(90));
            RenderTexture.active = null; cam.targetTexture = null; rt.Release();
        }

        static void Render(Camera cam, Vector3 pos, Vector3 look, string name, int w = 1280, int h = 720)
        {
            var tpc = cam.GetComponent<ThirdPersonCamera>(); var dir = cam.GetComponent<CinematicDirector>(); var fx = cam.GetComponent<CameraFx>();
            if (tpc) tpc.enabled = false; if (dir) dir.enabled = false; if (fx) fx.enabled = false;
            cam.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(look - pos));
            RenderCurrent(cam, name, w, h);
            if (tpc) tpc.enabled = true; if (dir) dir.enabled = true; if (fx) fx.enabled = true;
        }
    }
}
#endif
