using System.Collections.Generic;
using Dedektif3D.Core;
using UnityEngine;

namespace Dedektif3D.UI
{
    /// <summary>
    /// Karaorman "Gece Çizelgesi" (web: KaraormanEngine.openTimeline) ve 5 kartlık final.
    /// Her şüpheli gece yarısı bulunduğu yere yerleştirilir (yalnızca görülmüş orman noktaları seçilebilir),
    /// "Doğrula" kaç kişinin doğru yerde olduğunu söyler (2 hak), "Dosyayı Kapat" Ulu Çam'a konanı suçlar.
    /// </summary>
    public class KaraormanTimelineUI : MonoBehaviour
    {
        GameManager _gm;
        bool _open;
        string _result = "";
        List<GameManager.FinaleCard> _cards;
        int _card, _accused;
        Vector2 _scroll;
        GUIStyle _title, _text, _small, _btn, _row;
        Texture2D _white;

        static readonly Color Violet = new Color(0.58f, 0.44f, 0.82f), Ink = new Color(0.9f, 0.87f, 0.95f), Panel = new Color(0.06f, 0.05f, 0.09f, 0.96f);

        public bool IsOpen => _open || _cards != null;
        System.Action _onCardsDone;
        string _lastLabel;

        /// <summary>Yalnızca kart dizisi (diğer kasabaların epilogu, Karaorman rehberi); son kartta <paramref name="done"/> çağrılır.</summary>
        public void ShowCards(List<GameManager.FinaleCard> cards, System.Action done, string lastLabel = null)
        {
            _gm = GameManager.Instance; _cards = cards; _card = 0; _open = false; _onCardsDone = done; _lastLabel = lastLabel;
            GameUI.ExternalModal = true;
            AudioManager.Instance?.Sting(0.6f);
        }

        public void Open(GameManager gm)
        {
            _gm = gm; _open = true; _result = ""; _cards = null;
            GameUI.ExternalModal = true;
            AudioManager.Instance?.TypeClick();
        }

        public void Close()
        {
            _open = false; _cards = null;
            GameUI.ExternalModal = false;
        }

        /// <summary>Test / atla: kart dizisini sonuna kadar geçer ve kapanışı çağırır.</summary>
        public void SkipCards()
        {
            if (_cards == null) return;
            var done = _onCardsDone; _onCardsDone = null;
            Close();
            done?.Invoke();
        }

        /// <summary>Esc: çizelgeyi kapatır; final kartları gösteriliyorsa dokunmaz.</summary>
        public void CloseTimelineOnly() { if (_cards == null) Close(); }

        void Styles()
        {
            if (_title != null) return;
            _white = Texture2D.whiteTexture;
            _title = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            _title.normal.textColor = Violet;
            _text = new GUIStyle(GUI.skin.label) { fontSize = 21, wordWrap = true, richText = false };
            _text.normal.textColor = Ink;
            _small = new GUIStyle(_text) { fontSize = 17 };
            _small.normal.textColor = new Color(0.72f, 0.68f, 0.8f);
            _btn = new GUIStyle(GUI.skin.button) { fontSize = 20, fontStyle = FontStyle.Bold };
            _row = new GUIStyle(_text) { fontSize = 20, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        }

        void Fill(Rect r, Color c) { var p = GUI.color; GUI.color = c; GUI.DrawTexture(r, _white); GUI.color = p; }

        void OnGUI()
        {
            if (!IsOpen || _gm == null) return;
            Styles();
            GUI.depth = -50;
            float scale = Screen.height / 1080f;
            var m = GUI.matrix;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float vw = Screen.width / scale, vh = 1080f;
            Fill(new Rect(0, 0, vw, vh), new Color(0.02f, 0.01f, 0.04f, 0.78f));
            if (_cards != null) DrawCard(vw, vh); else DrawTimeline(vw, vh);
            GUI.matrix = m;
        }

        void DrawTimeline(float vw, float vh)
        {
            var box = new Rect(vw / 2 - 560, 70, 1120, vh - 140);
            Fill(box, Panel);
            Fill(new Rect(box.x, box.y, box.width, 4), Violet);
            GUI.Label(new Rect(box.x, box.y + 18, box.width, 46), "GECE ÇİZELGESİ — GECE YARISI", _title);
            var places = _gm.TimelinePlaces();
            bool atTree = places.Contains(GameData.Current.MurderNode);
            GUI.Label(new Rect(box.x + 40, box.y + 72, box.width - 80, 60),
                $"Herkesi gece yarısı bulunduğu yere yerleştirin. Tevfik {(atTree ? "Ulu Çam'da" : "bir yerde")} öldürüldü. Oraya kimi koyarsanız, onu suçlamış olursunuz. Yalnızca kendi gözünüzle gördüğünüz yerler seçilebilir.", _small);
            if (GUI.Button(new Rect(box.xMax - 56, box.y + 14, 40, 40), "✕", _btn)) { Close(); return; }

            float y = box.y + 140;
            var npcs = GameData.Npcs;
            for (int i = 0; i < npcs.Count; i++)
            {
                var n = npcs[i];
                var row = new Rect(box.x + 40, y, box.width - 80, 64);
                Fill(row, new Color(1, 1, 1, i % 2 == 0 ? 0.04f : 0.02f));
                GUI.Label(new Rect(row.x + 16, row.y + 4, 520, 32), n.Name, _row);
                var rt = _gm.GetNpc(n.Id);
                string said = rt != null && rt.Asked > 0 && !string.IsNullOrEmpty(n.AlibiNode) ? $"  •  İfadesi: \"{_gm.NodeTitle(n.AlibiNode)}\"" : "  •  henüz konuşulmadı";
                GUI.Label(new Rect(row.x + 16, row.y + 34, 540, 26), n.Role + said, _small);
                _gm.Placements.TryGetValue(n.Id, out var cur);
                int idx = cur != null ? places.IndexOf(cur) : -1;
                string label = idx >= 0 ? _gm.NodeTitle(places[idx]) : "— nerede? —";
                var sel = new Rect(row.xMax - 470, row.y + 10, 460, 44);
                if (GUI.Button(new Rect(sel.x, sel.y, 52, 44), "◀", _btn) && places.Count > 0) { _gm.Placements[n.Id] = places[(idx - 1 + places.Count + (idx < 0 ? 1 : 0)) % places.Count]; _result = ""; }
                GUI.Label(new Rect(sel.x + 60, sel.y, sel.width - 120, 44), label, new GUIStyle(_row) { alignment = TextAnchor.MiddleCenter, normal = { textColor = idx >= 0 && places[idx] == GameData.Current.MurderNode ? new Color(1f, 0.45f, 0.4f) : Ink } });
                if (GUI.Button(new Rect(sel.xMax - 52, sel.y, 52, 44), "▶", _btn) && places.Count > 0) { _gm.Placements[n.Id] = places[(idx + 1) % places.Count]; _result = ""; }
                y += 70;
            }

            int placed = 0, atMurder = 0;
            foreach (var n in npcs) if (_gm.Placements.TryGetValue(n.Id, out var pl) && pl != null) { placed++; if (pl == GameData.Current.MurderNode) atMurder++; }
            string info = _result;
            if (string.IsNullOrEmpty(info) && atMurder > 1) info = "Ulu Çam'da birden fazla kişi var. Gece yarısı orada yalnızca katil vardı.";
            GUI.Label(new Rect(box.x + 40, box.yMax - 150, box.width - 80, 60), info, _text);
            GUI.Label(new Rect(box.x + 40, box.yMax - 108, 400, 26), $"{placed}/{npcs.Count} kişi yerleştirildi", _small);
            var b1 = new Rect(box.x + 40, box.yMax - 80, 500, 56);
            var b2 = new Rect(box.xMax - 540, box.yMax - 80, 500, 56);
            GUI.enabled = _gm.ChecksLeft > 0;
            if (GUI.Button(b1, $"Çizelgeyi Doğrula ({_gm.ChecksLeft} hak)", _btn))
            {
                int c = _gm.CheckTimeline();
                if (c >= 0) _result = $"{npcs.Count} kişiden {c} tanesi doğru yerde. Hangileri olduğunu orman söylemez.";
                AudioManager.Instance?.Ding();
            }
            GUI.enabled = true;
            if (GUI.Button(b2, "Dosyayı Kapat", _btn))
            {
                int missing = npcs.FindAll(n => !_gm.Placements.ContainsKey(n.Id)).Count;
                if (missing > 0) { _result = $"{missing} kişi henüz yerleştirilmedi."; return; }
                _cards = _gm.SealTimeline(out _, out _accused);
                _card = 0; _open = false;
                AudioManager.Instance?.GavelTriple();
            }
        }

        void DrawCard(float vw, float vh)
        {
            var c = _cards[_card];
            bool last = _card == _cards.Count - 1;
            var box = new Rect(vw / 2 - 480, vh / 2 - 330, 960, 660);
            Fill(box, Panel);
            Fill(new Rect(box.x, box.y, box.width, 4), Violet);
            GUI.Label(new Rect(box.x + 40, box.y + 40, box.width - 80, 60), c.Title, _title);
            _scroll = GUI.BeginScrollView(new Rect(box.x + 60, box.y + 130, box.width - 120, box.height - 240), _scroll, new Rect(0, 0, box.width - 150, _text.CalcHeight(new GUIContent(c.Body), box.width - 150) + 10));
            GUI.Label(new Rect(0, 0, box.width - 150, 2000), c.Body, _text);
            GUI.EndScrollView();
            GUI.Label(new Rect(box.x + 40, box.yMax - 92, 200, 30), $"{_card + 1} / {_cards.Count}", _small);
            if (GUI.Button(new Rect(box.xMax - 360, box.yMax - 90, 320, 58), last ? (_lastLabel ?? (_onCardsDone != null ? "Dosyayı Kapat" : "Dosyayı Mühürle")) : "Devam  ▶", _btn))
            {
                AudioManager.Instance?.TypeClick();
                _scroll = Vector2.zero;
                if (!last) { _card++; return; }
                int accused = _accused;
                var done = _onCardsDone;
                _onCardsDone = null;
                Close();
                if (done != null) done(); else _gm.FinishKaraorman(accused);
            }
        }
    }
}
