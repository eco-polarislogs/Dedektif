using Dedektif3D.Core;
using UnityEngine;
using static Dedektif3D.World.Shapes;
using M = Dedektif3D.World.MaterialLibrary;

namespace Dedektif3D.World
{
    /// <summary>
    /// Olay yerindeki ceset: sırtüstü yatan gerçek bir insan figürü ve üstüne serilmiş, onun biçimini alan keten örtü.
    /// İncelemede örtü baş tarafından ayaklara doğru katlanarak kalkar, yüz görünür; birkaç saniye sonra saygıyla geri iner.
    /// </summary>
    public partial class TownGenerator
    {
        void BuildShroud(Transform cs)
        {
            var root = Group("Maktul", cs, Vector3.zero).transform;
            // Beden: kasabalı kıyafetinde, sırtüstü (baş +Z), animasyon ilk karede donar
            var body = PropFactory.BuildPerson("Maktul", root, new Vector3(0, 0.13f, -0.95f), new Color(0.16f, 0.14f, 0.13f), new Color(0.5f, 0.45f, 0.38f), false, new Color(0.12f, 0.11f, 0.1f), null);
            body.Root.localRotation = Quaternion.Euler(-90f, 180f, 0f);
            body.Human?.UseIdle("idle_arms");   // kollar göğüste kavuşmuş, sonra poz donar
            body.Root.gameObject.AddComponent<FreezePose>();
            // Örtü: dönme noktası ayak ucunda
            var linen = M.Get("shroud_linen", new Color(0.7f, 0.68f, 0.62f), 0.12f, 0f, ProceduralTextures.Weave);
            var pivot = Group("ÖrtüMenteşesi", root, new Vector3(0, 0, -1.15f)).transform;
            ProcMesh.Place("CesetÖrtüsü", pivot, Vector3.zero, Vector3.zero, Vector3.one, ProcMesh.DrapedSheet(), linen);
            // Örtüye sızan kan lekesi (göğüs hizası)
            Box("ÖrtüLekesi", pivot, new Vector3(0.08f, 0.235f, 1.62f), new Vector3(0.22f, 0.004f, 0.18f), M.Get("blood_dry", new Color(0.28f, 0.03f, 0.03f), 0.4f), new Vector3(0, 20, 0), false);
            Box("Ayakkabı", root, new Vector3(0.32f, 0.06f, -1.42f), new Vector3(0.11f, 0.09f, 0.26f), M.Get("shoe", new Color(0.08f, 0.06f, 0.05f), 0.6f), new Vector3(0, 35, 80), false);
            var rev = root.gameObject.AddComponent<CorpseReveal>();
            rev.pivot = pivot;
            rev.body = body.Root.gameObject;
            CorpseReveal.Current = rev;
        }
    }

    /// <summary>Bedenin animasyonunu ilk karelerden sonra dondurur (ceset nefes almasın).</summary>
    public class FreezePose : MonoBehaviour
    {
        int _frames;
        void Update()
        {
            if (++_frames < 40) return;
            foreach (var a in GetComponentsInChildren<Animator>()) a.enabled = false;
            foreach (var b in GetComponentsInChildren<MonoBehaviour>()) if (b != this && b.GetType().Name.Contains("Animator")) b.enabled = false;
            enabled = false;
        }
    }

    /// <summary>Örtüyü kaldırma / örtme sineması.</summary>
    public class CorpseReveal : MonoBehaviour
    {
        public static CorpseReveal Current;
        public Transform pivot;
        /// <summary>Örtü kapalıyken gizli (baş ve eller kumaştan taşmasın); örtü kalkarken görünür.</summary>
        public GameObject body;
        float _t, _target, _hold;

        public void Reveal(float holdSeconds = 7f) { _target = 1f; _hold = holdSeconds; }

        void Update()
        {
            if (pivot == null) return;
            if (_target > 0.5f && _t >= 0.999f) { _hold -= Time.deltaTime; if (_hold <= 0f) _target = 0f; }
            _t = Mathf.MoveTowards(_t, _target, Time.deltaTime / (_target > 0.5f ? 1.6f : 2.2f));
            float e = _t * _t * (3f - 2f * _t);
            if (body != null)
            {
                var fp = body.GetComponent<FreezePose>();
                bool frozen = fp == null || !fp.enabled;   // önce poz donsun, sonra gizlensin
                bool show = _t > 0.04f || !frozen;
                if (body.activeSelf != show) body.SetActive(show);
            }
            // Baş ucundan tutulup ayaklara doğru katlanır (ayak ucundaki menteşe etrafında)
            pivot.localRotation = Quaternion.Euler(-e * 158f, 0f, 0f);
            pivot.localPosition = new Vector3(0, e * 0.05f, -1.15f);
        }

        void OnDestroy() { if (Current == this) Current = null; }
    }
}
