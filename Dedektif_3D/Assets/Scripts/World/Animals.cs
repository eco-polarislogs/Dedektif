using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Canlı hayvanlar: at, inek, köpek, kedi, tavuk, horoz, güvercin. Her biri eklemli (bacak, kuyruk, kafa ayrı döner) kurulur,
    /// AnimalLife ile yaşar: dolaşır, otlar / gagalar / su içer, uyur, sesini çıkarır; köpek dedektife koşar, kedi sürtünür,
    /// tavuk kaçar, güvercin havalanır. Konumlar dünya koordinatıdır (kasaba kökü sıfırda), zemine oturur.
    /// </summary>
    public static class Animals
    {
        static Vector3 Ground(Vector3 p) { if (TownTerrain.Current != null) p.y = TownTerrain.Current.Height(p.x, p.z); return p; }

        static AnimalLife Quadruped(Transform parent, Vector3 pos, float yaw, ProcMesh.Beast k, Material coat, AnimalLife.Kind kind, string name)
        {
            var g = Group(name, parent, pos, yaw).transform;
            var bodyPivot = Group("Gövde", g, Vector3.zero).transform;   // yürürken hafifçe iner kalkar
            ProcMesh.Place("GövdeMesh", bodyPivot, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BeastBody(k, true), coat);
            var legs = new List<Transform>();
            foreach (var front in new[] { true, false })
                foreach (var right in new[] { false, true })
                {
                    var hip = Group(front ? "ÖnBacak" : "ArkaBacak", bodyPivot, ProcMesh.HipPoint(k, front, right)).transform;
                    ProcMesh.Place("Bacak", hip, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BeastLeg(k, front), coat);
                    legs.Add(hip);
                }
            var tail = Group("Kuyruk", bodyPivot, ProcMesh.TailBase(k)).transform;
            ProcMesh.Place("KuyrukMesh", tail, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BeastTail(k), coat);
            var head = Group("Baş", bodyPivot, ProcMesh.NeckTop(k)).transform;
            ProcMesh.Place("Kafa", head, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BeastHead(k), coat);
            var life = g.gameObject.AddComponent<AnimalLife>();
            life.kind = kind; life.body = bodyPivot; life.head = head; life.tail = tail; life.legs = legs.ToArray();
            return life;
        }

        public static AnimalLife Horse(Transform parent, Vector3 pos, float yaw, Color color, bool tethered = true)
        {
            var coat = M.Get("animal_" + ColorUtility.ToHtmlStringRGB(color), color, 0.12f, 0f, ProceduralTextures.Fur);
            var a = Quadruped(parent, pos, yaw, ProcMesh.Beast.Horse, coat, AnimalLife.Kind.Horse, "At");
            var hair = M.Get("mane", new Color(0.05f, 0.04f, 0.03f), 0.25f);
            var leather = M.Get("harness", new Color(0.08f, 0.05f, 0.03f), 0.55f);
            var nt = ProcMesh.NeckTop(ProcMesh.Beast.Horse);
            for (int i = 0; i < 7; i++)
            {
                float t = i / 6f;
                var p = Vector3.Lerp(new Vector3(0, 1.5f, 0.74f), nt + new Vector3(0, 0.05f, -0.06f), t);
                Box("Yele", a.body, p + new Vector3(i % 2 == 0 ? 0.015f : -0.015f, 0.06f, -0.02f), new Vector3(0.04f, 0.16f, 0.13f), hair, new Vector3(36 - t * 20f, 0, i % 2 == 0 ? 6 : -6), false);
            }
            Box("Perçem", a.head, new Vector3(0, 0.08f, 0.06f), new Vector3(0.05f, 0.1f, 0.12f), hair, new Vector3(30, 0, 0), false);
            Box("BurunKayışı", a.head, new Vector3(0, -0.33f, 0.47f), new Vector3(0.16f, 0.025f, 0.15f), leather, new Vector3(40, 0, 0), false);
            foreach (var x in new[] { -0.085f, 0.085f })
                Box("YanakKayışı", a.head, new Vector3(x, -0.16f, 0.24f), new Vector3(0.012f, 0.03f, 0.38f), leather, new Vector3(40, 0, 0), false);
            ProcMesh.Place("KuyrukKılı", a.tail, new Vector3(0, -0.05f, -0.04f), new Vector3(0, 0, 180), new Vector3(1.4f, 1.9f, 1.4f), ProcMesh.HerbBundle(2), hair);
            ProcMesh.Place("Kolan", a.body, new Vector3(0, 1.15f, 0.25f), new Vector3(90, 0, 0), Vector3.one, ProcMesh.Torus(0.33f, 0.02f, 1.02f), leather);
            var col = a.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.15f, 0); col.size = new Vector3(0.6f, 0.75f, 1.9f);
            a.tethered = tethered; a.speed = 1.1f;
            return a;
        }

        public static AnimalLife Cow(Transform parent, Vector3 pos, float yaw, Color color)
        {
            // Açık renk istenen inek porselen gibi bembeyaz görünmesin: 1887 köy ineği yerli kır / kızıl kahve
            if (color.grayscale > 0.55f) color = new Color(0.62f, 0.52f, 0.4f);
            var coat = M.Get("animal_" + ColorUtility.ToHtmlStringRGB(color), color, 0.12f, 0f, ProceduralTextures.Fur);
            var a = Quadruped(parent, pos, yaw, ProcMesh.Beast.Cow, coat, AnimalLife.Kind.Cow, "İnek");
            var col = a.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 1.05f, 0); col.size = new Vector3(0.75f, 0.9f, 1.9f);
            a.tethered = true; a.speed = 0.6f;
            return a;
        }

        public static AnimalLife Dog(Transform parent, Vector3 pos, Color color)
        {
            var coat = M.Get("dog_" + ColorUtility.ToHtmlStringRGB(color), color, 0.12f, 0f, ProceduralTextures.Fur);
            var a = Quadruped(parent, Ground(pos), Random.Range(0f, 360f), ProcMesh.Beast.Dog, coat, AnimalLife.Kind.Dog, "Köpek");
            Box("BurunUcu", a.head, new Vector3(0, -0.045f, 0.27f), new Vector3(0.035f, 0.03f, 0.02f), M.Get("dog_dark", new Color(0.04f, 0.035f, 0.03f), 0.5f), null, false);
            a.speed = 3.2f; a.roam = 9f;
            return a;
        }

        public static AnimalLife Cat(Transform parent, Vector3 pos, Color color)
        {
            var coat = M.Get("cat_" + ColorUtility.ToHtmlStringRGB(color), color, 0.12f, 0f, ProceduralTextures.Fur);
            var a = Quadruped(parent, Ground(pos), Random.Range(0f, 360f), ProcMesh.Beast.Cat, coat, AnimalLife.Kind.Cat, "Kedi");
            var eye = M.Emissive("cat_eye", new Color(0.7f, 0.85f, 0.25f), 0.9f);
            foreach (var x in new[] { -0.018f, 0.018f }) Box("Göz", a.head, new Vector3(x, 0.012f, 0.05f), new Vector3(0.012f, 0.008f, 0.004f), eye, null, false);
            a.speed = 1.6f; a.roam = 5f;
            return a;
        }

        public static AnimalLife Bird(Transform parent, Vector3 pos, ProcMesh.BirdKind k)
        {
            var g = Group(k == ProcMesh.BirdKind.Pigeon ? "Güvercin" : k == ProcMesh.BirdKind.Rooster ? "Horoz" : "Tavuk", parent, Ground(pos), Random.Range(0f, 360f)).transform;
            Color c = k == ProcMesh.BirdKind.Pigeon ? new Color(0.42f, 0.44f, 0.5f) : k == ProcMesh.BirdKind.Rooster ? new Color(0.45f, 0.2f, 0.08f) : (Random.value > 0.5f ? new Color(0.62f, 0.45f, 0.26f) : new Color(0.82f, 0.78f, 0.7f));
            var feather = M.Get("feather_" + ColorUtility.ToHtmlStringRGB(c), c, 0.12f, 0f, ProceduralTextures.Fur);
            var body = Group("Gövde", g, Vector3.zero).transform;
            float legH = k == ProcMesh.BirdKind.Pigeon ? 0.06f : 0.12f;
            ProcMesh.Place("KuşMesh", body, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.Bird(k), feather);
            var legs = new List<Transform>();
            var legMat = M.Get("bird_leg", new Color(0.75f, 0.58f, 0.2f), 0.3f);
            foreach (var x in new[] { -0.03f, 0.03f })
            {
                var hip = Group("Bacak", body, new Vector3(x * (k == ProcMesh.BirdKind.Pigeon ? 0.62f : 1f), legH, 0)).transform;
                ProcMesh.Place("BacakMesh", hip, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.BirdLeg(k), legMat);
                legs.Add(hip);
            }
            if (k != ProcMesh.BirdKind.Pigeon)
            {
                var comb = M.Get("comb_red", new Color(0.6f, 0.06f, 0.04f), 0.4f);
                Box("İbik", body, new Vector3(0, 0.47f, 0.15f), new Vector3(0.008f, 0.04f, 0.05f), comb, null, false);
            }
            var life = g.gameObject.AddComponent<AnimalLife>();
            life.kind = k == ProcMesh.BirdKind.Pigeon ? AnimalLife.Kind.Pigeon : k == ProcMesh.BirdKind.Rooster ? AnimalLife.Kind.Rooster : AnimalLife.Kind.Chicken;
            life.body = body; life.head = body; life.legs = legs.ToArray();
            life.speed = k == ProcMesh.BirdKind.Pigeon ? 0.7f : 0.9f; life.roam = k == ProcMesh.BirdKind.Pigeon ? 4f : 3f;
            return life;
        }

        /// <summary>Kasabaya hayvanları yerleştirir: sokak köpekleri ve kedileri, meydanda güvercin sürüsü, bir evin önünde tavuklar ve
        /// onları besleyen biri, at arabalarının yanında su yalağı. walk: sokak noktaları.</summary>
        public static void Populate(Transform town, List<Vector3> walk, string townId)
        {
            if (walk == null || walk.Count < 4) return;
            var g = Group("Hayvanlar", town, Vector3.zero).transform;
            var rnd = new System.Random(townId.GetHashCode());
            Vector3 P(int i, float off) { var p = walk[Mathf.Abs(i) % walk.Count]; return p + new Vector3((float)(rnd.NextDouble() - 0.5) * off, 0, (float)(rnd.NextDouble() - 0.5) * off); }
            Color[] dogs = { new Color(0.32f, 0.22f, 0.13f), new Color(0.12f, 0.1f, 0.09f), new Color(0.62f, 0.52f, 0.38f) };
            Color[] cats = { new Color(0.12f, 0.11f, 0.1f), new Color(0.55f, 0.34f, 0.14f), new Color(0.45f, 0.44f, 0.42f), new Color(0.8f, 0.77f, 0.7f) };
            if (townId == "karaorman")
            {
                // Ormanda kafilenin köpeği ve atları; sokak hayvanı yok
                Dog(g, P(3, 4f), dogs[1]).roam = 12f;
                return;
            }
            int nd = townId == "yikikkoy" ? 3 : 2;
            for (int i = 0; i < nd; i++) Dog(g, P(i * 7 + 2, 6f), dogs[i % dogs.Length]);
            for (int i = 0; i < 3; i++) Cat(g, P(i * 11 + 5, 4f), cats[(i + townId.Length) % cats.Length]);
            // Meydanda güvercinler
            var sq = P(walk.Count / 2, 2f);
            for (int i = 0; i < 7; i++) Bird(g, sq + new Vector3((float)(rnd.NextDouble() - 0.5) * 3f, 0, (float)(rnd.NextDouble() - 0.5) * 3f), ProcMesh.BirdKind.Pigeon);
            // Tavuklar ve horoz, yanlarında yem serpen kadın
            var coop = P(walk.Count / 3 + 4, 3f) + new Vector3(3.5f, 0, 2f);
            for (int i = 0; i < 5; i++) Bird(g, coop + new Vector3((float)(rnd.NextDouble() - 0.5) * 2.4f, 0, (float)(rnd.NextDouble() - 0.5) * 2.4f), i == 0 ? ProcMesh.BirdKind.Rooster : ProcMesh.BirdKind.Chicken);
            var feeder = PropFactory.BuildPerson("Kasabalı", g, Ground(coop + new Vector3(-0.9f, 0, -0.6f)), new Color(0.35f, 0.22f, 0.18f), new Color(0.6f, 0.55f, 0.45f), true, null, FaceLibrary.NextTownsfolkFace());
            feeder.Root.rotation = Quaternion.LookRotation(coop - feeder.Root.position);
            feeder.Root.gameObject.AddComponent<FeederLoop>().rig = feeder;
            var grain = M.Get("grain", new Color(0.72f, 0.6f, 0.3f), 0.2f);
            for (int i = 0; i < 20; i++) Box("Yem", g, Ground(coop + new Vector3((float)(rnd.NextDouble() - 0.5) * 1.6f, 0.01f, (float)(rnd.NextDouble() - 0.5) * 1.6f)), new Vector3(0.012f, 0.006f, 0.01f), grain, null, false);
        }
    }

    /// <summary>Yem serpen kişi: birkaç saniyede bir eğilip serpme hareketi.</summary>
    public class FeederLoop : MonoBehaviour
    {
        public PropFactory.PersonRig rig;
        float _t;
        void Update()
        {
            _t -= Time.deltaTime;
            if (_t > 0f) return;
            _t = Random.Range(4f, 7f);
            rig?.Human?.Gesture(Random.value > 0.5f ? "interact" : "pickup");
        }
    }

    /// <summary>Hayvanın yaşamı: durum makinesi (bekle, dolaş, otla / gagala, uyu, oyuncuya git, kaç, uç), yürüme adımları, kuyruk ve kafa, sesler.</summary>
    public class AnimalLife : MonoBehaviour
    {
        public enum Kind { Horse, Cow, Dog, Cat, Chicken, Rooster, Pigeon }
        enum State { Idle, Walk, Graze, Rest, Approach, Flee, Fly }

        public Kind kind;
        public Transform body, head, tail;
        public Transform[] legs;
        public float speed = 1f, roam = 5f;
        public bool tethered;

        State _state = State.Idle;
        float _timer, _phase, _seed, _wag, _soundCd, _metCd, _flyH;
        Vector3 _home, _target;
        AudioSource _audio;
        Quaternion _headRest;

        void Start()
        {
            _home = transform.position; _seed = Random.value * 100f;
            _timer = Random.Range(0.5f, 4f);
            _audio = gameObject.AddComponent<AudioSource>();
            _audio.spatialBlend = 1f; _audio.rolloffMode = AudioRolloffMode.Linear; _audio.minDistance = 2f;
            _audio.maxDistance = kind == Kind.Horse || kind == Kind.Cow || kind == Kind.Dog || kind == Kind.Rooster ? 32f : 14f;
            _audio.volume = 0.8f; _audio.playOnAwake = false;
            if (head != null) _headRest = head.localRotation;
            _soundCd = Random.Range(3f, 20f);
        }

        Transform Player => GameManager.Instance != null && GameManager.Instance.Player != null ? GameManager.Instance.Player.transform : null;
        bool PlayerOutside => GameManager.Instance != null && !GameManager.Instance.InsideBuilding;

        void Say(string clip, float vol = 0.8f)
        {
            if (_audio == null || AudioManager.Instance == null || AudioManager.Instance.Muted) return;
            _audio.pitch = Random.Range(0.9f, 1.12f) * (kind == Kind.Cat ? 1.1f : 1f);
            _audio.PlayOneShot(AnimalSounds.Get(clip), vol);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            _timer -= dt; _soundCd -= dt; _metCd -= dt;
            var pl = Player;
            float pd = pl != null && PlayerOutside ? Vector3.Distance(Flat(pl.position), Flat(transform.position)) : 999f;
            if (pd > 70f && _state != State.Fly) { Animate(0f, dt); return; }   // uzakta: yalnızca nefes

            // Oyuncuya tepki
            switch (kind)
            {
                case Kind.Dog:
                    if (pd < 15f && _metCd <= 0f && _state != State.Approach) { _state = State.Approach; _timer = 9f; _metCd = 45f; Say("bark", 0.9f); }
                    break;
                case Kind.Cat:
                    if (pd < 4.5f && _metCd <= 0f && _state != State.Approach) { _state = State.Approach; _timer = 7f; _metCd = 30f; Say("meow"); }
                    break;
                case Kind.Chicken: case Kind.Rooster:
                    if (pd < 2.4f && _state != State.Flee) { _state = State.Flee; _timer = 1.6f; _target = transform.position + (transform.position - pl.position).normalized * 3f; Say("cluck", 0.9f); }
                    break;
                case Kind.Pigeon:
                    if (pd < 3.2f && _state != State.Fly) { _state = State.Fly; _timer = Random.Range(3.5f, 5.5f); _target = _home + new Vector3(Random.Range(-6f, 6f), 0, Random.Range(-6f, 6f)); Say("flap", 0.9f); }
                    break;
            }

            float move = 0f;
            switch (_state)
            {
                case State.Idle:
                    if (_timer <= 0f) NextState();
                    break;
                case State.Walk:
                    move = MoveTo(_target, speed * (kind == Kind.Dog ? 0.45f : 1f), dt);
                    if (move <= 0f || _timer <= 0f) NextState();
                    break;
                case State.Graze:
                case State.Rest:
                    if (_timer <= 0f) NextState();
                    break;
                case State.Approach:
                    if (pl == null || _timer <= 0f || pd > 25f) { NextState(); break; }
                    float stop = kind == Kind.Cat ? 0.45f : 1.4f;
                    var tp = pl.position + (kind == Kind.Cat ? (Quaternion.Euler(0, Time.time * 60f, 0) * Vector3.forward * 0.4f) : Vector3.zero);
                    if (pd > stop) move = MoveTo(tp, speed * (kind == Kind.Dog ? 1f : 0.7f), dt);
                    else { Face(pl.position, dt); if (kind == Kind.Cat && _soundCd <= 0f) { Say("purr", 0.6f); _soundCd = 6f; } if (kind == Kind.Dog && _soundCd <= 0f) { Say("whine", 0.5f); _soundCd = 8f; } }
                    _wag = kind == Kind.Dog ? 1f : 0.4f;
                    break;
                case State.Flee:
                    move = MoveTo(_target, speed * 2.6f, dt);
                    if (_timer <= 0f) NextState();
                    break;
                case State.Fly:
                    _flyH = Mathf.MoveTowards(_flyH, _timer > 1.2f ? 3.5f : 0f, dt * 3f);
                    move = MoveTo(_target, 5f, dt, true);
                    if (_timer <= 0f && _flyH <= 0.01f) { _home = transform.position; NextState(); }
                    break;
            }

            // Kendiliğinden ses
            if (_soundCd <= 0f && _state != State.Approach)
            {
                _soundCd = Random.Range(12f, 35f);
                switch (kind)
                {
                    case Kind.Horse: Say(Random.value > 0.5f ? "neigh" : "snort", 0.7f); break;
                    case Kind.Cow: Say("moo", 0.7f); break;
                    case Kind.Dog: if (Random.value > 0.6f) Say("bark", 0.6f); break;
                    case Kind.Cat: if (Random.value > 0.7f) Say("meow", 0.5f); break;
                    case Kind.Chicken: Say("cluck", 0.6f); break;
                    case Kind.Rooster: Say(Random.value > 0.6f ? "crow" : "cluck", 0.8f); break;
                    case Kind.Pigeon: Say("coo", 0.5f); break;
                }
            }
            Animate(move, dt);
        }

        void NextState()
        {
            float r = Random.value;
            bool small = kind == Kind.Chicken || kind == Kind.Rooster || kind == Kind.Pigeon;
            if (tethered)
            {
                _state = r < 0.55f ? State.Graze : State.Idle; _timer = Random.Range(3f, 8f);
                return;
            }
            if (r < 0.35f) { _state = State.Idle; _timer = Random.Range(1.5f, 4f); }
            else if (r < (small ? 0.75f : 0.6f)) { _state = State.Graze; _timer = Random.Range(small ? 1f : 2.5f, small ? 3f : 6f); }
            else if (r < 0.7f && (kind == Kind.Cat || kind == Kind.Dog)) { _state = State.Rest; _timer = Random.Range(8f, 20f); }
            else
            {
                _state = State.Walk; _timer = Random.Range(4f, 9f);
                var d = Random.insideUnitCircle * roam;
                _target = _home + new Vector3(d.x, 0, d.y);
            }
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        void Face(Vector3 p, float dt)
        {
            var dir = Flat(p - transform.position);
            if (dir.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), dt * 5f);
        }

        /// <summary>Hedefe yürür; önü kapalıysa yeni hedef seçer. Dönen değer: bu karedeki hız (0 = vardı).</summary>
        float MoveTo(Vector3 target, float spd, float dt, bool flying = false)
        {
            var to = Flat(target - transform.position);
            if (to.magnitude < 0.25f) return 0f;
            var dir = to.normalized;
            if (!flying && Physics.SphereCast(transform.position + Vector3.up * 0.35f, 0.18f, dir, out var hit, 0.6f) && hit.collider.GetComponentInParent<AnimalLife>() != this)
            {
                var d = Random.insideUnitCircle * roam; _target = _home + new Vector3(d.x, 0, d.y);
                return 0f;
            }
            Face(transform.position + dir, dt);
            var p = transform.position + transform.forward * spd * dt;
            if (TownTerrain.Current != null) p.y = TownTerrain.Current.Height(p.x, p.z) + (flying ? _flyH : 0f);
            transform.position = p;
            return spd;
        }

        void Animate(float spd, float dt)
        {
            bool bird = kind == Kind.Chicken || kind == Kind.Rooster || kind == Kind.Pigeon;
            float stepRate = bird ? 9f : kind == Kind.Cat ? 7f : kind == Kind.Dog ? 6f : 3.2f;
            _phase += dt * stepRate * Mathf.Clamp(spd / Mathf.Max(0.3f, speed * 0.6f), 0f, 2.2f);
            float amp = spd > 0.01f ? (bird ? 28f : 24f) : 0f;
            if (legs != null)
                for (int i = 0; i < legs.Length; i++)
                {
                    if (legs[i] == null) continue;
                    // dörtlüde çapraz bacaklar birlikte (yürüyüş), kuşta sıra ile
                    float off = legs.Length == 4 ? (i == 0 || i == 3 ? 0f : Mathf.PI) : i * Mathf.PI;
                    legs[i].localRotation = Quaternion.Euler(Mathf.Sin(_phase + off) * amp, 0, 0);
                }
            if (body != null)
            {
                float bob = spd > 0.01f ? Mathf.Abs(Mathf.Sin(_phase)) * (bird ? 0.02f : 0.03f) : Mathf.Sin(Time.time * 1.3f + _seed) * 0.006f;   // yürürken iner kalkar, dururken nefes
                float lie = _state == State.Rest ? -(kind == Kind.Cat ? 0.12f : 0.25f) : 0f;
                body.localPosition = Vector3.Lerp(body.localPosition, new Vector3(0, bob + lie, 0), dt * 6f);
                if (bird && spd > 0.01f) body.localRotation = Quaternion.Euler(Mathf.Sin(_phase * 2f) * 6f, 0, 0);
            }
            if (head != null && head != body)
            {
                float down = _state == State.Graze ? (kind == Kind.Horse || kind == Kind.Cow ? 55f : 40f) : 0f;
                var look = Quaternion.Euler(down + Mathf.Sin(Time.time * 0.5f + _seed) * 6f, Mathf.Sin(Time.time * 0.35f + _seed) * 18f, 0);
                head.localRotation = Quaternion.Slerp(head.localRotation, _headRest * look, dt * 3f);
            }
            else if (bird && body != null && _state == State.Graze)
                body.localRotation = Quaternion.Euler(Mathf.Max(0, Mathf.Sin(Time.time * 8f + _seed)) * 35f, 0, 0);   // gagalama
            if (tail != null)
            {
                _wag = Mathf.MoveTowards(_wag, 0f, dt * 0.3f);
                float sw = kind == Kind.Dog ? Mathf.Sin(Time.time * (6f + _wag * 10f)) * (12f + _wag * 30f)
                         : kind == Kind.Cat ? Mathf.Sin(Time.time * 1.5f + _seed) * 15f
                         : Mathf.Sin(Time.time * 2.2f + _seed) * 10f;   // at ve inek sinek kovar
                tail.localRotation = Quaternion.Euler(0, sw, 0);
            }
        }
    }
}
