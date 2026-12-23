using System;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Hộp chọn bản lưu của đồng bộ save (SaveSync): hai thẻ cạnh nhau, bản trong máy này và bản trên server (nhân vật, cấp, tiền, giờ
    /// lưu, máy), mỗi thẻ một nút. UIDocument riêng nằm trên HUD như NewCharScreen, nên hiện được cả lúc chưa vào game; chọn xong thì
    /// tự hủy rồi gọi việc tương ứng. Không có nút đóng: phải chọn một bản thì đồng bộ mới chạy tiếp.
    /// </summary>
    public sealed class SyncDialog : MonoBehaviour
    {
        string title, msg; string[] local, remote; Action keepLocal, takeRemote;
        PanelSettings ps;

        public static void Show(Transform parent, string title, string msg, string[] local, string[] remote, Action keepLocal, Action takeRemote)
        {
            var go = new GameObject("SyncDialog"); go.SetActive(false); go.transform.SetParent(parent, false);
            var d = go.AddComponent<SyncDialog>();
            d.title = title; d.msg = msg; d.local = local; d.remote = remote; d.keepLocal = keepLocal; d.takeRemote = takeRemote;
            go.SetActive(true);
        }

        void Awake()
        {
            ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.name = "lk-dongbo";
            ps.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1600, 900);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.sortingOrder = 60;
        }

        void Start()
        {
            var go = new GameObject("UIDocument"); go.SetActive(false); go.transform.SetParent(transform, false);
            var doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps;
            go.SetActive(true);
            Build(doc.rootVisualElement);
        }

        void OnDestroy() { if (ps != null) Destroy(ps); }

        void Pick(Action a) { Destroy(gameObject); a?.Invoke(); }

        void Build(VisualElement root)
        {
            UseBody(root);
            root.style.color = C(Theme.TX1); root.style.fontSize = 16;
            root.style.position = Position.Absolute; root.style.left = 0; root.style.top = 0; root.style.right = 0; root.style.bottom = 0;
            root.style.backgroundColor = C(Theme.BG0, 0.82f);
            root.style.alignItems = Align.Center; root.style.justifyContent = Justify.Center;
            root.pickingMode = PickingMode.Position;

            var card = Box(24, Theme.BG2, 1);
            card.pickingMode = PickingMode.Position;
            card.style.width = Length.Percent(92); card.style.maxWidth = 760;
            root.Add(card);

            var t = Lbl(title, 26, "#e8c46a", true); t.style.unityTextAlign = TextAnchor.MiddleCenter; t.style.whiteSpace = WhiteSpace.Normal;
            card.Add(t);
            var m = Lbl(msg, 15, Theme.TX2); m.style.whiteSpace = WhiteSpace.Normal; m.style.unityTextAlign = TextAnchor.MiddleCenter;
            m.style.marginTop = 8; m.style.marginBottom = 16;
            card.Add(m);

            var row = Row(); row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.alignItems = Align.Stretch;
            row.Add(Side("Bản trong máy này", local, "Giữ bản máy này", "luu", () => Pick(keepLocal)));
            row.Add(Side("Bản trên server", remote, "Lấy bản trên server", "nhan", () => Pick(takeRemote)));
            card.Add(row);
        }

        static VisualElement Side(string head, string[] lines, string btn, string icon, Action fn)
        {
            var c = Box(16, Theme.BG1, 1);
            c.style.width = 300; c.style.flexGrow = 1; c.style.maxWidth = 340; c.style.marginLeft = c.style.marginRight = 8; c.style.marginBottom = 10;
            Border(c, "#3f6e6a", 1); Radius(c, 4);
            var h = Lbl(head, 13, "#5fd8c8", true); h.style.marginBottom = 6; c.Add(h);
            for (int i = 0; i < lines.Length; i++)
            {
                var l = Lbl(lines[i], i == 0 ? 18 : 14, i == 0 ? Theme.TX1 : Theme.TX2, i == 0); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 2;
                c.Add(l);
            }
            var sp = new VisualElement(); sp.style.flexGrow = 1; sp.style.minHeight = 10; c.Add(sp);
            var b = Btn(btn, fn, "#2d3a22", 15); b.style.marginTop = 6; UiIcons.Dress(b, icon); c.Add(b);
            return c;
        }
    }
}
