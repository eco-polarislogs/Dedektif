using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using UnityEngine.Rendering;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Adli laboratuvarın 3D inceleme masası (Sherlock Holmes: Chapter One / L.A. Noire tarzı):
    ///  • Delilin ayrıntılı modeli (ClueModels) koyu keçe üstünde, üç ışıkla (ana ışık, kontur, dolgu) canlı çizilir; fareyle döner, tekerlekle yaklaşır.
    ///  • UV lambası: odanın ışığı kısılır, mor ışık yanar; kan izi luminol gibi mavi-beyaz parlar.
    ///  • Tozlama: parmak izi yüzeyde beyaz tozla belirir.
    ///  • Gözlem noktaları: delilin tarifindeki ayrıntılar modelin üstünde birer nokta; büyüteçle bakınca dedektifin gözlemi açılır ve deftere yazılır.
    /// İz ve gözlem noktaları, kameradan modele atılan ışınlarla modelin gerçek yüzeyine yerleştirilir.
    /// </summary>
    public class ClueInspector : MonoBehaviour
    {
        public static ClueInspector Instance { get; private set; }
        public const int Layer = 31;
        const int Size = 1024;
        static readonly Vector3 Studio = new Vector3(0f, -800f, 0f);

        public enum LightMode { Normal, UV, Dust }

        public class Observation { public Vector3 World; public string Text; public bool Seen; }

        public RenderTexture Texture { get; private set; }
        public ClueDef Def { get; private set; }
        public bool IsOpen => Def != null;
        public readonly List<Observation> Observations = new List<Observation>();
        public Vector3 BloodPoint { get; private set; }
        public Vector3 PrintPoint { get; private set; }

        GameObject _root, _model, _bloodMark, _printMark;
        Camera _cam;
        Light _key, _rim, _fill, _uv;
        float _yaw = -35f, _pitch = 38f, _dist = 0.8f, _minDist = 0.3f, _maxDist = 1.6f;
        Vector3 _pivot;
        float _size = 0.2f;
        LightMode _mode;

        public static ClueInspector Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("DelilİncelemeMasası");
            DontDestroyOnLoad(go);
            return Instance = go.AddComponent<ClueInspector>();
        }

        void BuildStudio()
        {
            if (_root != null) return;
            _root = new GameObject("Stüdyo");
            _root.transform.SetParent(transform, false);
            _root.transform.position = Studio;
            var r = _root.transform;
            var felt = M.Get("inspect_felt", new Color(0.09f, 0.11f, 0.1f), 0.06f, 0f, ProceduralTextures.Weave);
            var table = Box("Keçe", r, new Vector3(0, -0.01f, 0), new Vector3(3f, 0.02f, 3f), felt, null, false);
            SetTiling(table.GetComponent<Renderer>(), new Vector2(18, 18));
            Box("Masa", r, new Vector3(0, -0.07f, 0), new Vector3(4f, 0.1f, 4f), M.Wood(new Color(0.2f, 0.13f, 0.08f)), null, false);
            // Cetvel ve delil numarası: polis fotoğrafı ölçeği
            var ruler = M.Get("snap_ruler", new Color(0.82f, 0.78f, 0.64f), 0.1f);
            Box("Cetvel", r, new Vector3(0, 0.002f, -0.42f), new Vector3(0.6f, 0.004f, 0.045f), ruler, null, false);
            for (int i = 0; i <= 30; i++)
                Box("Çentik", r, new Vector3(-0.29f + i * 0.02f, 0.0045f, -0.41f), new Vector3(0.002f, 0.001f, i % 5 == 0 ? 0.03f : 0.014f), M.Get("snap_ink", new Color(0.05f, 0.05f, 0.05f)), null, false);

            _key = MakeLight("AnaIşık", LightType.Spot, new Vector3(-0.7f, 1.3f, -0.8f), new Color(1f, 0.93f, 0.82f), 7f, true);
            _rim = MakeLight("Kontur", LightType.Spot, new Vector3(0.8f, 0.9f, 0.9f), new Color(0.75f, 0.82f, 1f), 4f, false);
            _fill = MakeLight("Dolgu", LightType.Point, new Vector3(0.6f, 0.5f, -0.9f), new Color(1f, 0.85f, 0.7f), 0.6f, false);
            _uv = MakeLight("UVLambası", LightType.Spot, new Vector3(0f, 0.9f, -0.6f), new Color(0.45f, 0.2f, 1f), 0f, false);

            var camGo = new GameObject("İncelemeKamerası");
            camGo.transform.SetParent(r, false);
            _cam = camGo.AddComponent<Camera>();
            _cam.cullingMask = 1 << Layer;
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = new Color(0.03f, 0.03f, 0.035f);
            _cam.fieldOfView = 32f; _cam.nearClipPlane = 0.02f; _cam.farClipPlane = 8f;
            _cam.enabled = false;
            Texture = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32) { name = "DelilİncelemeRT", antiAliasing = 4 };
            _cam.targetTexture = Texture;
            InteriorGenerator.SetLayerRecursive(_root, Layer);
            RenderPipelineManager.beginCameraRendering += BeginCam;
            RenderPipelineManager.endCameraRendering += EndCam;
        }

        Light MakeLight(string name, LightType type, Vector3 local, Color c, float intensity, bool shadows)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root.transform, false);
            go.transform.localPosition = local;
            go.transform.LookAt(Studio);
            var l = go.AddComponent<Light>();
            l.type = type; l.color = c; l.intensity = intensity; l.range = 5f; l.spotAngle = 55f;
            l.shadows = shadows ? LightShadows.Soft : LightShadows.None;
            l.cullingMask = 1 << Layer;
            return l;
        }

        // Kasabanın sisi inceleme masasına girmesin
        bool _fogWas;
        void BeginCam(ScriptableRenderContext ctx, Camera c) { if (c != _cam) return; _fogWas = RenderSettings.fog; RenderSettings.fog = false; }
        void EndCam(ScriptableRenderContext ctx, Camera c) { if (c != _cam) return; RenderSettings.fog = _fogWas; }

        void OnDestroy()
        {
            RenderPipelineManager.beginCameraRendering -= BeginCam;
            RenderPipelineManager.endCameraRendering -= EndCam;
            if (Texture != null) Texture.Release();
        }

        public void Open(ClueDef def)
        {
            BuildStudio();
            if (_model != null) DestroyImmediate(_model);
            Def = def;
            _model = ClueModels.Build(def, _root.transform, Vector3.zero);
            InteriorGenerator.SetLayerRecursive(_model, Layer);
            var b = ClueModels.Bounds(_model);
            _pivot = b.center;
            _size = Mathf.Max(b.extents.x, b.extents.z, b.extents.y, 0.03f);
            _minDist = _size * 1.6f; _maxDist = _size * 7f;
            _dist = _size * 3.6f;
            _yaw = -30f + (def.Id * 17 % 40); _pitch = 42f;
            _cam.enabled = true;
            Place();
            Physics.SyncTransforms();

            // İz noktaları: web verisindeki (0-1) konumlar modelin üst izdüşümünden yüzeye
            BloodPoint = Surface(def.BloodSpot, b);
            PrintPoint = Surface(def.PrintSpot, b);
            _bloodMark = Mark(BloodPoint, true);
            _printMark = Mark(PrintPoint, false);

            // Gözlem noktaları: tarifin cümleleri
            Observations.Clear();
            var spots = new[] { new Vector2(0.3f, 0.35f), new Vector2(0.7f, 0.62f), new Vector2(0.52f, 0.18f) };
            int i = 0;
            foreach (var sentence in Sentences(def.Description))
            {
                if (i >= spots.Length) break;
                Observations.Add(new Observation { World = Surface(spots[i], b), Text = sentence });
                i++;
            }
            SetMode(LightMode.Normal, false, false);
        }

        public void Close()
        {
            Def = null;
            if (_cam != null) _cam.enabled = false;
            if (_model != null) Destroy(_model);
            if (_bloodMark != null) Destroy(_bloodMark);
            if (_printMark != null) Destroy(_printMark);
            Observations.Clear();
        }

        static IEnumerable<string> Sentences(string text)
        {
            if (string.IsNullOrEmpty(text)) yield break;
            foreach (var part in text.Split(new[] { ". ", "; ", ": " }, System.StringSplitOptions.RemoveEmptyEntries))
            {
                var s = part.Trim().TrimEnd('.');
                if (s.Length < 12) continue;
                yield return s + ".";
            }
        }

        Vector3 Surface(Vector2 spot, Bounds b)
        {
            var top = new Vector3(Mathf.Lerp(b.min.x, b.max.x, Mathf.Clamp(spot.x, 0.15f, 0.85f)), b.max.y + 0.5f, Mathf.Lerp(b.max.z, b.min.z, Mathf.Clamp(spot.y, 0.15f, 0.85f)));
            if (Physics.Raycast(top, Vector3.down, out var hit, 2f, 1 << Layer) && hit.collider.transform.IsChildOf(_model.transform)) return hit.point;
            // Işın kaçtıysa modelin en yakın yüzeyi: merkezden yukarı
            return Physics.Raycast(new Vector3(b.center.x, b.max.y + 0.5f, b.center.z), Vector3.down, out hit, 2f, 1 << Layer) ? hit.point : b.center;
        }

        GameObject Mark(Vector3 at, bool blood)
        {
            var tex = Resources.Load<Texture2D>(blood ? "Web/real_blood_stain" : "Web/real_fingerprint");
            var mat = Effects.TransparentMaterial(blood ? new Color(0.55f, 0.85f, 1f, 0.95f) : new Color(0.95f, 0.95f, 0.92f, 0.9f));
            if (mat != null && tex != null) { mat.SetTexture("_BaseMap", tex); mat.mainTexture = tex; }
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(q.GetComponent<Collider>());
            q.name = blood ? "LuminolParıltısı" : "ParmakİziTozu";
            q.transform.SetParent(_root.transform, true);
            q.transform.position = at + Vector3.up * 0.0025f;
            q.transform.rotation = Quaternion.Euler(90f, Def.Id * 29 % 360, 0f);
            float s = Mathf.Clamp(_size * (blood ? 0.55f : 0.35f), 0.02f, 0.09f);
            q.transform.localScale = new Vector3(s, s, 1f);
            if (mat != null) q.GetComponent<Renderer>().sharedMaterial = mat;
            q.layer = Layer;
            q.SetActive(false);
            return q;
        }

        /// <summary>Işık düzeni ve görünür izler (UV'de kan, tozlamada parmak izi; bulunmuşsa).</summary>
        public void SetMode(LightMode mode, bool showBlood, bool showPrint)
        {
            _mode = mode;
            if (_key == null) return;
            bool uv = mode == LightMode.UV;
            _key.intensity = uv ? 0.25f : 7f;
            _rim.intensity = uv ? 0.3f : 4f;
            _fill.intensity = uv ? 0f : 0.6f;
            _uv.intensity = uv ? 9f : 0f;
            _cam.backgroundColor = uv ? new Color(0.02f, 0.0f, 0.05f) : new Color(0.03f, 0.03f, 0.035f);
            if (_bloodMark != null) _bloodMark.SetActive(showBlood);
            if (_printMark != null) _printMark.SetActive(showPrint);
        }

        public void Orbit(Vector2 delta)
        {
            _yaw += delta.x * 0.4f;
            _pitch = Mathf.Clamp(_pitch - delta.y * 0.3f, 8f, 85f);
        }

        /// <summary>Kamerayı hemen render-texture'a çizer (test ve anlık görüntü için).</summary>
        public void RenderNow() { if (_cam != null && Texture != null) { Place(); _cam.Render(); } }

        /// <summary>Laboratuvar penceresi olmadan açık kalsın (test kareleri için).</summary>
        public bool Standalone;

        public void Zoom(float scroll) => _dist = Mathf.Clamp(_dist * (1f + scroll * 0.08f), _minDist, _maxDist);

        void Place()
        {
            if (_cam == null) return;
            var rot = Quaternion.Euler(_pitch, _yaw, 0f);
            _cam.transform.position = _pivot + rot * new Vector3(0, 0, -_dist);
            _cam.transform.LookAt(_pivot);
            if (_uv != null) { _uv.transform.position = _cam.transform.position + Vector3.up * 0.2f; _uv.transform.LookAt(_pivot); }
        }

        void LateUpdate() { if (IsOpen) Place(); }


        /// <summary>Görüntüdeki (0-1, sol üst köşe başlangıç) noktanın modeldeki karşılığı.</summary>
        public bool Pick(Vector2 uvTopLeft, out Vector3 hit)
        {
            hit = default;
            if (_cam == null || _model == null) return false;
            var ray = _cam.ViewportPointToRay(new Vector3(uvTopLeft.x, 1f - uvTopLeft.y, 0f));
            if (Physics.Raycast(ray, out var h, 10f, 1 << Layer) && h.collider.transform.IsChildOf(_model.transform)) { hit = h.point; return true; }
            return false;
        }

        /// <summary>Dünya noktasının görüntüdeki yeri (0-1, sol üst köşe başlangıç); arkadaysa false.</summary>
        public bool ToImage(Vector3 world, out Vector2 uvTopLeft)
        {
            uvTopLeft = default;
            if (_cam == null) return false;
            var v = _cam.WorldToViewportPoint(world);
            uvTopLeft = new Vector2(v.x, 1f - v.y);
            if (v.z <= 0f) return false;
            // Model kendi gövdesiyle noktayı örtüyorsa gösterme
            var dir = world - _cam.transform.position;
            if (Physics.Raycast(_cam.transform.position, dir.normalized, out var h, dir.magnitude - 0.004f, 1 << Layer) && h.collider.transform.IsChildOf(_model.transform)) return false;
            return true;
        }

        /// <summary>İmlecin iz noktasına modelin boyutuna göre yakınlığı (0 = tam üstünde, 1+ = uzak).</summary>
        public float SpotCloseness(bool blood, Vector2 uvTopLeft)
        {
            if (!Pick(uvTopLeft, out var p)) return 99f;
            return Vector3.Distance(p, blood ? BloodPoint : PrintPoint) / Mathf.Max(0.012f, _size * 0.35f);
        }
    }
}
