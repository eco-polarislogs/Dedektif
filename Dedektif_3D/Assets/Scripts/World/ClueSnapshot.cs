using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Web görseli henüz çizilmemiş deliller (Yıkıkköy'ün eksikleri, Karaorman'ın hepsi) için simülasyonun kendi delil fotoğrafı:
    /// delilin 3D objesi (adından türetilen şekil) koyu keçe üstünde, numara kartıyla, tepe lambası altında bir kez çekilir
    /// ve önbelleğe alınır. Web görseli eklenince WebTextures onu bulur, bu fotoğraf kullanılmaz.
    /// </summary>
    public static class ClueSnapshot
    {
        const int Size = 512;
        const int Layer = 31;
        static readonly Vector3 Studio = new Vector3(0f, -600f, 0f);
        static readonly Dictionary<int, Texture2D> Cache = new Dictionary<int, Texture2D>();

        static readonly List<ClueDef> Pending = new List<ClueDef>();

        public static Texture2D Get(ClueDef c)
        {
            if (c == null) return null;
            if (Cache.TryGetValue(c.Id, out var t)) return t;
            // Arayüz çizimi (OnGUI) render döngüsünün içinde: orada Camera.Render iç içe render hatası verir.
            // Sıraya al, karenin sonunda (LateUpdate) çek; kart bir sonraki karede fotoğrafı gösterir.
            if (Event.current != null)
            {
                if (!Pending.Exists(p => p.Id == c.Id)) Pending.Add(c);
                SnapshotRunner.Ensure();
                return null;
            }
            t = Render(c);
            Cache[c.Id] = t;
            return t;
        }

        internal static void FlushPending()
        {
            if (Pending.Count == 0) return;
            var list = new List<ClueDef>(Pending); Pending.Clear();
            foreach (var c in list) if (!Cache.ContainsKey(c.Id)) Cache[c.Id] = Render(c);
        }

        sealed class SnapshotRunner : MonoBehaviour
        {
            static SnapshotRunner _inst;
            public static void Ensure()
            {
                if (_inst != null) return;
                var go = new GameObject("DelilFotoğrafçısı") { hideFlags = HideFlags.HideAndDontSave };
                _inst = go.AddComponent<SnapshotRunner>();
            }
            void LateUpdate() => FlushPending();
        }

        static Texture2D Render(ClueDef c)
        {
            var root = new GameObject("DelilStüdyosu");
            root.transform.position = Studio;
            RenderTexture rt = null;
            try
            {
                var r = root.transform;
                // Keçe zemin ve kenarda cetvel: polis fotoğrafı
                Box("Keçe", r, new Vector3(0, -0.01f, 0), new Vector3(1.4f, 0.02f, 1.4f), M.Get("snap_felt", new Color(0.07f, 0.07f, 0.075f), 0.05f), null, false);
                var ruler = M.Get("snap_ruler", new Color(0.82f, 0.78f, 0.64f), 0.1f);
                Box("Cetvel", r, new Vector3(0, 0.003f, -0.33f), new Vector3(0.5f, 0.004f, 0.04f), ruler, null, false);
                for (int i = 0; i <= 10; i++)
                    Box("Çentik", r, new Vector3(-0.24f + i * 0.048f, 0.006f, -0.325f), new Vector3(0.004f, 0.002f, i % 5 == 0 ? 0.03f : 0.016f), M.Get("snap_ink", new Color(0.05f, 0.05f, 0.05f)), null, false);
                var card = Group("NumaraKartı", r, new Vector3(0.28f, 0, -0.22f), -18f).transform;
                Prism("Kart", card, Vector3.zero, new Vector3(0.11f, 0.09f, 0.08f), M.Emissive("evidencecard", new Color(1f, 0.82f, 0.1f), 0.4f), 0);
                Text3D("No", card, new Vector3(0, 0.035f, -0.03f), (c.Id % 100).ToString(), Color.black, 0.01f);

                var prop = ClueModels.Build(c, r, Vector3.zero);
                prop.transform.localRotation = Quaternion.Euler(0, (c.Id * 37) % 60 - 30, 0);
                // Objeyi kadraja sığdır
                var bounds = new Bounds(prop.transform.position, Vector3.zero);
                foreach (var rend in prop.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(rend.bounds);
                float ext = Mathf.Max(bounds.extents.x, bounds.extents.z, bounds.extents.y * 0.8f, 0.01f);
                float scale = Mathf.Clamp(0.22f / ext, 0.2f, 6f);
                prop.transform.localScale = Vector3.one * scale;
                InteriorGenerator.SetLayerRecursive(root, Layer);

                var lightGo = new GameObject("TepeLambası");
                lightGo.transform.SetParent(r, false);
                lightGo.transform.localPosition = new Vector3(-0.35f, 1.4f, -0.5f);
                lightGo.transform.LookAt(Studio);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Spot; light.spotAngle = 60f; light.range = 4f; light.intensity = 6f;
                light.color = new Color(1f, 0.93f, 0.82f); light.shadows = LightShadows.Soft;

                var camGo = new GameObject("DelilKamerası");
                camGo.transform.SetParent(r, false);
                camGo.transform.localPosition = new Vector3(0, 0.82f, -0.48f);
                camGo.transform.LookAt(Studio + new Vector3(0, 0.02f, 0));
                var cam = camGo.AddComponent<Camera>();
                cam.cullingMask = 1 << Layer;
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.04f, 0.04f, 0.045f);
                cam.fieldOfView = 42f; cam.nearClipPlane = 0.05f; cam.farClipPlane = 6f;
                cam.enabled = false;
                rt = RenderTexture.GetTemporary(Size, Size, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt;
                bool fog = RenderSettings.fog;
                RenderSettings.fog = false;
                cam.Render();
                RenderSettings.fog = fog;

                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(Size, Size, TextureFormat.RGB24, false) { name = "DelilFoto_" + c.Id };
                tex.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                cam.targetTexture = null;
                return tex;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[ClueSnapshot] Delil {c.Id} fotoğrafı çekilemedi: {e.Message}");
                return null;
            }
            finally
            {
                if (rt != null) RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(root);
            }
        }
    }
}
