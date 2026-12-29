using Dedektif3D.Core;
using UnityEngine;

namespace Dedektif3D.World
{
    /// <summary>
    /// Odanın boyutu binaya ve hikâyeye göre: cami, han, hamam, konak, karakol, mektep geniş salonlar; dükkân, ev ve atölye orta;
    /// avcı / şifacı / bekçi kulübesi, balıkçı barakası, fener, kayıkhane küçük ve basık.
    /// Oda 10x8 düzeninde kurulur, sonra duvarlar yeni ölçüye çekilir ve her eşya kendi duvarıyla birlikte içeri taşınır
    /// (konum ölçeklenir, boyut değil; aynı konumdaki eşyalar — tezgâh ve üstündeki delil — birlikte kayar).
    /// Duvar boyu uzanan parçalar (raf, kiriş, lambri, tezgâh) duvar yönünde kısalır. Saklama yerleri ve deliller de taşınır.
    /// </summary>
    public static class InteriorFit
    {
        const float W = InteriorGenerator.W, D = InteriorGenerator.D;

        static readonly System.Collections.Generic.HashSet<string> Small = new System.Collections.Generic.HashSet<string>
            { "avci", "sifaci", "mezarlik_bekcisi", "balikci_barakasi", "gol_feneri", "kayikhane", "kayin" };
        static readonly System.Collections.Generic.HashSet<string> Large = new System.Collections.Generic.HashSet<string>
            { "cami", "han", "hamam", "aga_konagi", "jandarma_karakolu", "muhtar", "muhtarlik", "mektep", "sinema", "kahvehane",
              "dokumahane", "su_degirmeni", "iskele_ambari", "ahir", "tabakhane" };

        /// <summary>Genişlik ve derinlik çarpanı (1 = 10 x 8 m).</summary>
        public static Vector2 ScaleFor(BuildingDef d)
        {
            if (d.Style != BuildingStyle.Rural) return Vector2.one;          // Gizemli'nin özel dükkânları kendi ölçüsünde
            string k = d.Key ?? "";
            if (Small.Contains(k)) return new Vector2(0.7f, 0.75f);
            if (Large.Contains(k) || Large.Contains(RuralBuildings.Base(k) ?? "")) return Vector2.one;
            return new Vector2(0.84f, 0.86f);
        }

        static readonly string[] Containers = { "Ayrıntı", "Özel", "KasabaKatmanı", "Yaşanmışlık", "Atölye" };

        public static Vector2 Apply(Transform room, BuildingDef d)
        {
            var s = ScaleFor(d);
            if (s == Vector2.one) return s;
            var kids = new System.Collections.Generic.List<Transform>();
            foreach (Transform c in room) kids.Add(c);
            foreach (var c in kids) Fit(room, c, s);
            return s;
        }

        static bool IsContainer(Transform c)
        {
            if (c.localPosition.sqrMagnitude > 0.0001f || c.childCount == 0) return false;
            foreach (var n in Containers) if (c.name == n) return true;
            return c.GetComponent<Renderer>() == null && c.childCount > 3 && c.GetComponent<Light>() == null;
        }

        static void Fit(Transform room, Transform c, Vector2 s)
        {
            if (IsContainer(c))
            {
                var kids = new System.Collections.Generic.List<Transform>();
                foreach (Transform k in c) kids.Add(k);
                foreach (var k in kids) Fit(room, k, s);
                return;
            }
            string n = c.name;
            var p = c.localPosition;
            // Kabuk: zemin/tavan/duvarlar yeni ölçüde
            if (n == "Floor" || n == "Ceiling") { c.localScale = new Vector3(c.localScale.x * s.x, c.localScale.y, c.localScale.z * s.y); Retile(c, s); return; }
            if (n == "WallBack" || n == "TrimBack") { c.localPosition = new Vector3(p.x, p.y, p.z * s.y); c.localScale = new Vector3(c.localScale.x * s.x, c.localScale.y, c.localScale.z); return; }
            if (n == "WallLeft" || n == "WallRight" || n == "TrimL" || n == "TrimR") { c.localPosition = new Vector3(p.x * s.x, p.y, p.z); c.localScale = new Vector3(c.localScale.x, c.localScale.y, c.localScale.z * s.y); return; }
            if (n == "WallFrontL" || n == "WallFrontR")
            {
                float half = W * s.x / 2f, width = half - 0.8f;
                c.localPosition = new Vector3(Mathf.Sign(p.x) * (0.8f + width / 2f), p.y, p.z * s.y);
                c.localScale = new Vector3(width, c.localScale.y, c.localScale.z);
                return;
            }
            // Eşya: konum ölçeklenir; duvar boyu uzanan parçalar o yönde kısalır
            c.localPosition = new Vector3(p.x * s.x, p.y, p.z * s.y);
            var b = LocalBounds(room, c);
            if (b.size.x > 1.6f) Shrink(room, c, Vector3.right, s.x);
            if (b.size.z > 1.6f) Shrink(room, c, Vector3.forward, s.y);
        }

        /// <summary>Oda X (ya da Z) yönüyle hizalı yerel ekseni bulup o eksende küçültür (0/90/180° dönmüş gruplar).</summary>
        static void Shrink(Transform room, Transform c, Vector3 roomAxis, float k)
        {
            var worldAxis = room.TransformDirection(roomAxis);
            var ls = c.localScale;
            float ax = Mathf.Abs(Vector3.Dot(c.right, worldAxis)), ay = Mathf.Abs(Vector3.Dot(c.up, worldAxis)), az = Mathf.Abs(Vector3.Dot(c.forward, worldAxis));
            if (ax >= ay && ax >= az) ls.x *= k; else if (az >= ay) ls.z *= k; else ls.y *= k;
            c.localScale = ls;
        }

        static Bounds LocalBounds(Transform room, Transform c)
        {
            var rs = c.GetComponentsInChildren<Renderer>();
            var b = new Bounds(room.InverseTransformPoint(c.position), Vector3.zero);
            foreach (var r in rs)
            {
                var wb = r.bounds;
                b.Encapsulate(room.InverseTransformPoint(wb.min));
                b.Encapsulate(room.InverseTransformPoint(wb.max));
            }
            return b;
        }

        static void Retile(Transform c, Vector2 s)
        {
            var r = c.GetComponent<Renderer>();
            if (r == null) return;
            var mpb = new MaterialPropertyBlock();
            r.GetPropertyBlock(mpb);
            var st = mpb.GetVector("_BaseMap_ST");
            if (st == Vector4.zero) return;
            mpb.SetVector("_BaseMap_ST", new Vector4(st.x * s.x, st.y * s.y, st.z, st.w));
            r.SetPropertyBlock(mpb);
        }
    }
}
