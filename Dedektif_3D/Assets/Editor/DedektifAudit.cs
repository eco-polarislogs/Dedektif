using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Dedektif3D.World;
using UnityEngine;

/// <summary>
/// Görsel mantık denetimi (DedektifShots "denetim" modu): bir kasabada
///   - insanlar: boy (1.0–2.05 m dışı) ve ayak-zemin aralığı (havada / gömülü),
///   - hayvanlar: türüne göre boy aralığı ve ayak-zemin aralığı,
///   - küçük nesneler: altında ne zemin ne başka bir nesne ne de yanında duvar olan "havada asılı" parçalar.
/// Sonuç denetim_{kasaba}.txt'ye yazılır; en kötü örnekler çekilmek üzere döner.
/// </summary>
public static class DedektifAudit
{
    public struct Finding { public string Kind, Name; public Vector3 Pos; public float Score; public string Note; }

    static readonly string[] HangOk =
    {
        "Asılı", "Sicim", "Halat", "İp", "Kanca", "Avize", "Lamba", "Fener", "Çamaşır", "Ot", "Demet", "Karkas", "Sucuk", "Pastırma", "Jambon",
        "Balık", "Tabela", "Levha", "Pencere", "Perde", "Kablo", "Tel", "Bayrak", "Saat", "Tablo", "Çerçeve", "Harita", "Duman", "Işık", "Sis",
        "Hüzme", "Katman", "Yaprak", "Tac", "Canopy", "Dal", "Çatı", "Saçak", "Kiriş", "Konsol", "Cumba", "Korniş", "Kubbe", "Alem", "Kasnak",
        "Oluk", "Baca", "Kol", "Şapka", "Kemer", "Söve", "Cam", "Pervaz", "Kapı", "Yazı", "Numara", "Tepelik", "Balkon", "Korkuluk", "Dikme",
        "Sundurma", "Revak", "Alınlık", "Şerefe", "Külah", "Minare", "Kule", "Kuş", "Güvercin", "Yağmur", "Kıvılcım", "Alev", "Kor", "Kömür",
        "Zerre", "Toz", "Post", "Bağ", "Kafes", "Zincir", "Kürek", "Sap", "Pala", "Ağ", "Şamandıra", "Bant", "Çit", "Direk", "Sırık", "Çapraz",
        "Nal", "Testere", "Balta", "Ağız", "Boynuz", "Çatal", "Kalkan", "Yosun", "Islaklık", "Çatlak", "Taşkın", "Leke", "Splat", "Is", "Kepenk",
        "Tente", "Awning", "Sign", "Neon", "Glass", "Window", "Roof", "Lamp", "Wire", "Chimney", "Smoke", "Canopy", "Label", "DurumYazısı",
        "Vitrin", "Kepçe", "Askı", "Kilim", "Halı", "Pano", "Afiş", "İlan", "Kağıt", "Raf", "Dolap", "Tezgâh", "Masa", "Ayna", "Ocak", "Fırın"
    };

    static bool Ignored(Transform t)
    {
        for (var p = t; p != null; p = p.parent)
        {
            string n = p.name;
            foreach (var h in HangOk) if (n.Contains(h)) return true;
            if (p.GetComponent<HumanAnimator>() != null || p.GetComponent<AnimalLife>() != null) return true;
        }
        return false;
    }

    static float GroundBelow(Vector3 p, Transform self, out bool hitSomething)
    {
        hitSomething = false;
        float best = float.NegativeInfinity;
        foreach (var h in Physics.RaycastAll(p + Vector3.up * 0.9f, Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore))
        {
            if (self != null && h.transform.IsChildOf(self)) continue;
            if (h.point.y > p.y + 0.5f) continue;
            if (h.point.y > best) { best = h.point.y; hitSomething = true; }
        }
        if (TownTerrain.Current != null && p.y > -100f)
        {
            float g = TownTerrain.Current.Height(p.x, p.z);
            if (!hitSomething || g > best) { best = Mathf.Max(best, g); hitSomething = true; }
        }
        return best;
    }

    public static List<Finding> Run(string townId, string outDir)
    {
        var res = new List<Finding>();
        var sb = new StringBuilder();

        // ---- İnsanlar ----
        int humans = 0;
        foreach (var ha in Object.FindObjectsByType<HumanAnimator>(FindObjectsSortMode.None))
        {
            if (!ha.gameObject.activeInHierarchy) continue;
            var rs = ha.GetComponentsInChildren<SkinnedMeshRenderer>();
            if (rs.Length == 0) continue;
            humans++;
            // Deri-örgülü mesh sınırları batchmode'da güvenilmez: kemiklerden ölç (baş tepesi ~ baş kemiği + 0,13, taban ~ ayak bileği - 0,07).
            var anim = ha.GetComponentInChildren<Animator>();
            if (anim == null || !anim.isHuman) continue;
            var head = anim.GetBoneTransform(HumanBodyBones.Head);
            var lf = anim.GetBoneTransform(HumanBodyBones.LeftFoot); var rf = anim.GetBoneTransform(HumanBodyBones.RightFoot);
            if (head == null || lf == null || rf == null) continue;
            float sole = Mathf.Min(lf.position.y, rf.position.y) - 0.07f;
            float h = head.position.y + 0.13f - sole;
            var low = lf.position.y < rf.position.y ? lf.position : rf.position;
            var foot = new Vector3(low.x, sole, low.z);
            var b = new Bounds(new Vector3(head.position.x, (head.position.y + sole) / 2f, head.position.z), new Vector3(0.5f, h, 0.5f));
            float g = GroundBelow(foot, ha.transform, out bool any);
            float gap = any ? sole - g : 0f;
            bool seated = Vector3.Distance(anim.GetBoneTransform(HumanBodyBones.Hips).position, lf.position) < 0.75f;
            string note = null;
            if (!seated && (h < 0.9f || h > 2.05f)) note = $"boy {h:0.00} m";
            if (!seated && Mathf.Abs(gap) > 0.14f) note = (note != null ? note + ", " : "") + (gap > 0 ? $"havada {gap:0.00} m" : $"gömülü {-gap:0.00} m");
            if (note != null) res.Add(new Finding { Kind = "insan", Name = Path(ha.transform), Pos = b.center, Score = 2f + Mathf.Abs(gap) + Mathf.Abs(h - 1.75f), Note = note });
        }

        // ---- Hayvanlar ----
        int animals = 0;
        foreach (var an in Object.FindObjectsByType<AnimalLife>(FindObjectsSortMode.None))
        {
            if (!an.gameObject.activeInHierarchy) continue;
            var rs = an.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) continue;
            animals++;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            var (lo, hi) = an.kind switch
            {
                AnimalLife.Kind.Horse => (1.35f, 2.3f), AnimalLife.Kind.Cow => (1.1f, 1.9f), AnimalLife.Kind.Dog => (0.4f, 0.95f),
                AnimalLife.Kind.Cat => (0.18f, 0.65f), AnimalLife.Kind.Chicken => (0.25f, 0.6f), AnimalLife.Kind.Rooster => (0.3f, 0.7f), _ => (0.12f, 0.4f)
            };
            float g = GroundBelow(new Vector3(b.center.x, b.min.y, b.center.z), an.transform, out bool any);
            float gap = any ? b.min.y - g : 0f;
            string note = null;
            if (b.size.y < lo || b.size.y > hi) note = $"{an.kind} boyu {b.size.y:0.00} m (beklenen {lo:0.0}-{hi:0.0})";
            if (an.kind != AnimalLife.Kind.Pigeon && Mathf.Abs(gap) > 0.12f) note = (note != null ? note + ", " : "") + (gap > 0 ? $"havada {gap:0.00}" : $"gömülü {-gap:0.00}");
            if (note != null) res.Add(new Finding { Kind = "hayvan", Name = Path(an.transform), Pos = b.center, Score = 2f + Mathf.Abs(gap), Note = note });
        }

        // ---- Havada duran küçük nesneler ----
        var all = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.gameObject.activeInHierarchy && r.GetComponent<TextMesh>() == null).ToArray();
        var boxes = all.Select(r => r.bounds).ToArray();
        int checkedN = 0;
        for (int i = 0; i < all.Length; i++)
        {
            var r = all[i]; var b = boxes[i];
            if (b.size.x > 1.6f || b.size.z > 1.6f || b.size.y > 2.2f || b.size.magnitude < 0.05f) continue;
            if (b.center.y < -900f) continue;   // delil stüdyosu vb.
            if (Ignored(r.transform)) continue;
            checkedN++;
            var bottom = new Vector3(b.center.x, b.min.y, b.center.z);
            float g = GroundBelow(bottom, r.transform, out bool any);
            float gap = any ? b.min.y - g : 9f;
            if (gap < 0.1f) continue;
            // başka bir renderer üstüne oturuyor mu (raf tahtası, masa, sandık — çoğunun çarpışması yok)
            bool rests = false;
            for (int j = 0; j < all.Length && !rests; j++)
            {
                if (j == i) continue;
                var o = boxes[j];
                bool onTop = o.max.y >= b.min.y - 0.07f && o.max.y <= b.min.y + 0.06f;
                bool inside = o.min.y <= b.min.y + 0.02f && o.max.y >= b.min.y;   // nesnenin tabanı ötekinin içinde (gömülü / yaslanmış)
                if (!onTop && !inside) continue;
                if (b.center.x < o.min.x - 0.02f || b.center.x > o.max.x + 0.02f || b.center.z < o.min.z - 0.02f || b.center.z > o.max.z + 0.02f) continue;
                rests = true;
            }
            if (rests) continue;
            // duvara asılı mı
            bool wall = false;
            foreach (var d in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
                if (Physics.Raycast(b.center, d, Mathf.Max(b.extents.x, b.extents.z) + 0.12f, ~0, QueryTriggerInteraction.Ignore)) { wall = true; break; }
            if (wall) continue;
            res.Add(new Finding { Kind = "havada", Name = Path(r.transform), Pos = b.center, Score = gap, Note = $"altı boş {gap:0.00} m, boyut {b.size.x:0.0}x{b.size.y:0.0}x{b.size.z:0.0}" });
        }

        res.Sort((a, c) => c.Score.CompareTo(a.Score));
        sb.AppendLine($"{townId}: insan={humans} hayvan={animals} nesne={checkedN} bulgu={res.Count} (insan {res.Count(f => f.Kind == "insan")}, hayvan {res.Count(f => f.Kind == "hayvan")}, havada {res.Count(f => f.Kind == "havada")})");
        foreach (var f in res.Take(150)) sb.AppendLine($"  [{f.Kind}] {f.Note} @ {f.Pos.x:0.0},{f.Pos.y:0.0},{f.Pos.z:0.0}  {f.Name}");
        File.WriteAllText(System.IO.Path.Combine(outDir, $"denetim_{townId}.txt"), sb.ToString());
        Debug.Log("[DENETIM] " + sb.ToString().Split('\n')[0]);
        return res;
    }

    static string Path(Transform t)
    {
        var parts = new List<string>();
        for (var p = t; p != null && parts.Count < 6; p = p.parent) parts.Add(p.name);
        parts.Reverse();
        return string.Join("/", parts);
    }
}
