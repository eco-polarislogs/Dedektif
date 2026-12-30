using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Sürpriz anlar (sinematik canlılık): karanlıkta bakıp kaçan siluet (Karaorman, Yıkıkköy gecesi), arkadan seslenip koşarak gelen
    /// kasabalı, birden çakan yakın yıldırım (fırtınalı kasaba), uzaktan çocuk sesleri, baykuş. Yalnızca dışarıdayken ve oynanış
    /// sırasında, uzun aralıklarla; aynı olay üst üste gelmez.
    /// </summary>
    public class AmbientEvents : MonoBehaviour
    {
        public string townId;
        float _next, _kidsNext, _owlNext;
        int _last = -1;
        GameObject _actor;
        AudioSource _src;

        public static void Attach(Transform town, string id)
        {
            var go = new GameObject("SürprizAnlar");
            go.transform.SetParent(town, false);
            var a = go.AddComponent<AmbientEvents>();
            a.townId = id;
        }

        void Start()
        {
            _next = Time.time + Random.Range(70f, 110f);
            _kidsNext = Time.time + Random.Range(25f, 50f);
            _owlNext = Time.time + Random.Range(30f, 60f);
            _src = gameObject.AddComponent<AudioSource>();
            _src.spatialBlend = 1f; _src.minDistance = 4f; _src.maxDistance = 60f; _src.rolloffMode = AudioRolloffMode.Linear; _src.playOnAwake = false;
        }

        bool Ready(out Transform player)
        {
            player = null;
            var gm = GameManager.Instance;
            if (gm == null || gm.Player == null || gm.InsideBuilding || gm.Phase != GamePhase.Playing) return false;
            player = gm.Player.transform;
            return true;
        }

        void Play(string clip, Vector3 at, float vol)
        {
            if (AudioManager.Instance == null || AudioManager.Instance.Muted) return;
            transform.position = at;
            _src.pitch = Random.Range(0.92f, 1.08f);
            _src.PlayOneShot(AnimalSounds.Get(clip), vol);
        }

        void Update()
        {
            if (!Ready(out var p)) return;
            bool night = DayNightCycle.Instance != null && (DayNightCycle.Instance.Hour > 19.5f || DayNightCycle.Instance.Hour < 5.5f);
            bool forest = townId == "karaorman";
            // Uzaktan çocuk sesleri (kasabalarda, gündüz ve akşamüstü)
            if (!forest && Time.time > _kidsNext)
            {
                _kidsNext = Time.time + Random.Range(55f, 110f);
                if (!night) Play("kids", p.position + Quaternion.Euler(0, Random.Range(0, 360f), 0) * Vector3.forward * Random.Range(18f, 30f), 0.55f);
            }
            // Baykuş (orman ve gece)
            if ((forest || night) && Time.time > _owlNext)
            {
                _owlNext = Time.time + Random.Range(40f, 80f);
                Play("owl", p.position + Quaternion.Euler(0, Random.Range(0, 360f), 0) * Vector3.forward * 22f + Vector3.up * 8f, 0.5f);
            }
            if (_actor != null || Time.time < _next) return;
            _next = Time.time + Random.Range(140f, 240f);

            int pick;
            if (forest || (townId == "yikikkoy" && night)) pick = 0;
            else if (GameData.Current != null && GameData.Current.Thunder && Random.value < 0.4f) pick = 2;
            else pick = 1;
            if (pick == _last && pick != 0) pick = pick == 1 ? (GameData.Current != null && GameData.Current.Thunder ? 2 : 1) : 1;
            _last = pick;
            switch (pick)
            {
                case 0: Watcher(p); break;
                case 1: Caller(p); break;
                case 2: FindObjectOfType<LightningController>()?.Strike(); break;
            }
        }

        // ------------------------------------------------------------------ karanlıktan bakan
        void Watcher(Transform p)
        {
            var fwd = p.forward; fwd.y = 0; fwd.Normalize();
            var side = Vector3.Cross(Vector3.up, fwd) * (Random.value > 0.5f ? 1f : -1f);
            var pos = p.position + fwd * Random.Range(16f, 22f) + side * Random.Range(5f, 9f);
            if (TownTerrain.Current != null) pos.y = TownTerrain.Current.Height(pos.x, pos.z);
            var rig = PropFactory.BuildPerson("Gölge", transform.parent, transform.parent.InverseTransformPoint(pos), new Color(0.04f, 0.04f, 0.045f), new Color(0.03f, 0.03f, 0.03f), false, new Color(0.03f, 0.03f, 0.03f), null);
            rig.Root.rotation = Quaternion.LookRotation(new Vector3(p.position.x - pos.x, 0, p.position.z - pos.z));
            // Siluet: bütün malzemeler zifiri, yalnızca iki soluk göz pırıltısı
            var dark = M.Get("silhouette", new Color(0.015f, 0.015f, 0.018f), 0.05f);
            foreach (var r in rig.Root.GetComponentsInChildren<Renderer>()) { var mats = r.sharedMaterials; for (int i = 0; i < mats.Length; i++) mats[i] = dark; r.sharedMaterials = mats; }
            var eye = M.Emissive("watcher_eye", new Color(0.9f, 0.82f, 0.6f), 1.4f);
            var head = rig.Head != null ? rig.Head : rig.Root;
            foreach (var x in new[] { -0.033f, 0.033f }) Box("Göz", head, new Vector3(x, 0.02f, 0.11f), new Vector3(0.012f, 0.006f, 0.004f), eye, null, false);
            _actor = rig.Root.gameObject;
            var w = _actor.AddComponent<WatcherFlee>();
            w.player = p; w.events = this;
        }

        public void TwigSnap(Vector3 at) => Play("twig", at, 0.9f);

        // ------------------------------------------------------------------ seslenip gelen kasabalı
        void Caller(Transform p)
        {
            var back = -p.forward; back.y = 0; back.Normalize();
            var pos = p.position + back * 16f + Vector3.Cross(Vector3.up, back) * Random.Range(-4f, 4f);
            if (TownTerrain.Current != null) pos.y = TownTerrain.Current.Height(pos.x, pos.z);
            if (Physics.Linecast(pos + Vector3.up * 1.2f, p.position + Vector3.up * 1.2f)) { _next = Time.time + 30f; return; }
            string face = FaceLibrary.NextTownsfolkFace();
            var info = FaceLibrary.Info(face);
            bool female = info != null && info.Female;
            var rig = PropFactory.BuildPerson("Kasabalı", transform.parent, transform.parent.InverseTransformPoint(pos), info != null ? FaceLibrary.Readable(info.Coat, 0.1f, 0.4f) : new Color(0.25f, 0.2f, 0.16f), new Color(0.2f, 0.18f, 0.15f), female, null, face);
            _actor = rig.Root.gameObject;
            Play("call", pos + Vector3.up * 1.6f, 0.9f);
            var c = _actor.AddComponent<CallerRun>();
            c.player = p; c.rig = rig; c.female = female;
        }
    }

    /// <summary>Karanlıkta duran siluet: bakılınca ya da birkaç saniye sonra döner, ormana koşar, kaybolur.</summary>
    public class WatcherFlee : MonoBehaviour
    {
        public Transform player; public AmbientEvents events;
        float _t; bool _run;
        void Update()
        {
            if (player == null) { Destroy(gameObject); return; }
            _t += Time.deltaTime;
            var to = transform.position - player.position; to.y = 0;
            bool seen = Vector3.Angle(player.forward, -(-to)) < 14f || Vector3.Angle(Camera.main != null ? Camera.main.transform.forward : player.forward, to) < 12f;
            if (!_run && (seen && _t > 0.8f || _t > 6f)) { _run = true; events?.TwigSnap(transform.position); transform.rotation = Quaternion.LookRotation(to.normalized); }
            if (_run)
            {
                var p = transform.position + transform.forward * 5.5f * Time.deltaTime;
                if (TownTerrain.Current != null) p.y = TownTerrain.Current.Height(p.x, p.z);
                transform.position = p;
                if (_t > 9f || to.magnitude > 40f) Destroy(gameObject);
            }
        }
    }

    /// <summary>Arkadan seslenip koşarak gelen kasabalı: yanına gelir, bir söz söyler, uzaklaşır ve kaybolur.</summary>
    public class CallerRun : MonoBehaviour
    {
        public Transform player; public PropFactory.PersonRig rig; public bool female;
        float _t; int _stage;
        void Update()
        {
            if (player == null) { Destroy(gameObject); return; }
            _t += Time.deltaTime;
            var to = player.position - transform.position; to.y = 0;
            if (_stage == 0)
            {
                transform.rotation = Quaternion.LookRotation(to.normalized);
                if (to.magnitude > 1.8f)
                {
                    var p = transform.position + to.normalized * 3.2f * Time.deltaTime;
                    if (TownTerrain.Current != null) p.y = TownTerrain.Current.Height(p.x, p.z);
                    transform.position = p;
                }
                if (to.magnitude <= 1.8f || _t > 12f)
                {
                    _stage = 1; _t = 0f;
                    var gm = GameManager.Instance;
                    var npcs = GameData.Npcs;
                    string who = npcs.Count > 0 ? npcs[Random.Range(0, npcs.Count)].Name : "biri";
                    string[] lines =
                    {
                        $"*Nefes nefese* Dedektif Bey! Durun, durun... Size söylemem lazım: dün gece {who}'i mezarlık yolunda gördüm. Elinde fener yoktu!",
                        $"Dedektif Bey! Bekleyin! *Soluklanır* {who} bu sabah benden ödünç kürek istedi. Ne yapacaksa... Neyse, ben söyledim.",
                        $"*Arkasına bakarak* Sizi arıyordum. Kimseye söylemeyin ama {who} ile kurban kavga ederken duydum. Ne dediklerini anlamadım.",
                        "Dedektif Bey! Çocuğum dün gece pencereden bir adam görmüş, yüzü yokmuş diyor. Ben inanmadım ama... siz bilirsiniz.",
                    };
                    gm?.ShowHelper(lines[Random.Range(0, lines.Length)], female ? "Kasabalı Kadın" : "Kasabalı");
                    rig?.Human?.Gesture("interact");
                }
            }
            else if (_stage == 1 && _t > 7f) { _stage = 2; _t = 0f; transform.rotation = Quaternion.LookRotation(-to.normalized); }
            else if (_stage == 2)
            {
                var p = transform.position + transform.forward * 1.4f * Time.deltaTime;
                if (TownTerrain.Current != null) p.y = TownTerrain.Current.Height(p.x, p.z);
                transform.position = p;
                if (_t > 14f) Destroy(gameObject);
            }
        }
    }
}
