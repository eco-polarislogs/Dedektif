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
                    // İç mekân ve simülasyonun kendi delil fotoğrafı
                    foreach (var inst in town.Interiors.Values.Take(2))
                        Render(cam, inst.Root.position + new Vector3(0, 1.7f, -3.6f), inst.Root.position + new Vector3(0, 1.2f, 2.5f), reg.Id + "_ic_" + inst.Def.Key);
                    foreach (var c in GameData.Clues.Where(x => x.Id % 10 <= 3 && x.Id < 4040 || x.Node != null).Take(8))
                    {
                        var snap = Dedektif3D.World.ClueSnapshot.Get(c);
                        if (snap != null) File.WriteAllBytes(Path.Combine(OutDir, reg.Id + "_delil_" + c.Id + ".png"), snap.EncodeToPNG());
                        Log($"{reg.Id} delil {c.Id} {c.Name}: foto {(snap != null ? "var" : "YOK")}");
                    }
                    Log($"{reg.Id}: {town.Buildings.Count} bina, {town.Interiors.Count} oda, {GameData.Npcs.Count} şüpheli, {GameData.Clues.Count} delil");
                    gm.BackToSplash(); yield return new WaitForSeconds(2.5f);
                }
            }
            if (Mode.Contains("materials")) Log("materials saved: " + DedektifBuild.SnapshotMaterials());
            Log("DONE");
            EditorApplication.Exit(0);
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
