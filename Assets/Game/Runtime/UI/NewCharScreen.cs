using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Màn tạo nhân vật khi chưa có save (docs/thiet-ke/giao-dien/nhan-vat.md mục 5): đặt tên, chọn Nam hoặc Nữ rồi vào game.
    /// Bản chức năng, bố cục theo phong cách D5 làm sau. UIDocument riêng nằm trên HUD; App chưa dựng Game cho tới khi bấm Vào giang hồ.
    /// Có nút Tên ngẫu nhiên vì bàn phím ảo của bản web trên điện thoại có thể không mở.
    /// </summary>
    public sealed class NewCharScreen : MonoBehaviour
    {
        const int NAME_MIN = 2, NAME_MAX = 16;
        static readonly string[] HO = { "Lâm", "Tiêu", "Lý", "Triệu", "Tô", "Đoàn", "Hàn", "Liễu", "Tần", "Vân", "Mộ Dung", "Âu Dương" };
        static readonly string[] TEN_NAM = { "Phong", "Kiếm", "Minh", "Thiên", "Vũ", "Hạo", "Trần", "Khiêm", "Lăng", "Tử Kỳ" };
        static readonly string[] TEN_NU = { "Nguyệt", "Tuyết", "Thanh Y", "Linh", "Yên", "Lan", "Vân Thường", "Uyển", "Băng", "Tố Tâm" };

        Action<string, string> done;
        UIDocument doc; PanelSettings ps; FontAsset font;
        TextField nameF; Label err; Button nam, nu;
        string gender = "nam";

        /// <summary>Hiện màn tạo nhân vật; done(tên, "nam" | "nu") chạy một lần rồi màn tự hủy</summary>
        public static NewCharScreen Show(Transform parent, Action<string, string> done)
        {
            var go = new GameObject("NewCharScreen"); go.SetActive(false); go.transform.SetParent(parent, false);
            var s = go.AddComponent<NewCharScreen>(); s.done = done;
            go.SetActive(true);
            return s;
        }

        void Awake()
        {
            ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.name = "lk-taonv";
            ps.themeStyleSheet = ScriptableObject.CreateInstance<ThemeStyleSheet>();
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1600, 900);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.sortingOrder = 50;
            var go = new GameObject("UIDocument"); go.SetActive(false); go.transform.SetParent(transform, false);
            doc = go.AddComponent<UIDocument>(); doc.panelSettings = ps;
            go.SetActive(true);
            Build(doc.rootVisualElement);
        }

        void OnDestroy()
        {
            if (ps != null) Destroy(ps);
            if (font != null) Destroy(font);
        }

        void Build(VisualElement root)
        {
            var reg = Resources.Load<Font>("NotoSans-Regular");
            if (reg != null) { font = FontAsset.CreateFontAsset(reg); root.style.unityFontDefinition = FontDefinition.FromSDFFont(font); }
            root.style.color = C(Theme.TX1); root.style.fontSize = 18;
            root.style.position = Position.Absolute; root.style.left = 0; root.style.top = 0; root.style.right = 0; root.style.bottom = 0;
            root.style.backgroundColor = C(Theme.BG0, 0.97f);
            root.style.alignItems = Align.Center; root.style.justifyContent = Justify.Center;

            var card = Box(28, Theme.BG2, 0.96f);
            card.pickingMode = PickingMode.Position;
            card.style.width = Length.Percent(92); card.style.maxWidth = 620;
            root.Add(card);

            var title = Lbl("Lạc Hà Kiếm Ký", 40, "#e8c46a", true); title.style.unityTextAlign = TextAnchor.MiddleCenter;
            card.Add(title);
            var sub = Lbl("Tạo nhân vật", 20, Theme.TX2); sub.style.unityTextAlign = TextAnchor.MiddleCenter; sub.style.marginBottom = 22;
            card.Add(sub);

            card.Add(Lbl("Tên nhân vật", 17, Theme.TX3));
            var row = Row(); row.style.marginTop = 6;
            nameF = new TextField { maxLength = NAME_MAX };
            nameF.textEdition.placeholder = "Ví dụ: Lâm Phong";
            nameF.textEdition.hidePlaceholderOnFocus = true;
            nameF.textSelection.cursorColor = C("#e8c46a"); nameF.textSelection.selectionColor = C("#c9a24a", 0.45f);
            nameF.style.flexGrow = 1; nameF.style.marginLeft = nameF.style.marginRight = 0; nameF.style.fontSize = 22;
            var input = nameF.Q(className: TextField.inputUssClassName);
            if (input != null)
            {
                input.style.backgroundColor = C(Theme.BG1); input.style.color = C(Theme.TX1);
                input.style.paddingLeft = input.style.paddingRight = 12; input.style.paddingTop = input.style.paddingBottom = 9;
                input.style.minHeight = 52; Radius(input, 6); Border(input, "#c9a24a", 0.7f);
            }
            nameF.RegisterValueChangedCallback(_ => err.text = "");
            nameF.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) Submit(); });
            row.Add(nameF);
            var rnd = Btn("Ngẫu nhiên", RandomName, "#3a2a1a", 17); rnd.style.minHeight = 52; rnd.style.marginLeft = 8;
            row.Add(rnd);
            card.Add(row);

            var gl = Lbl("Giới tính", 17, Theme.TX3); gl.style.marginTop = 20;
            card.Add(gl);
            var grow = Row(); grow.style.marginTop = 6;
            nam = Btn("Nam", () => Pick("nam"), Theme.BG1, 20); nu = Btn("Nữ", () => Pick("nu"), Theme.BG1, 20);
            foreach (var b in new[] { nam, nu }) { b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.minHeight = 52; grow.Add(b); }
            card.Add(grow);
            Pick("nam");

            var note = Lbl("Nhân vật mới là Tân Thủ. Tới cấp 10 nhận nhiệm vụ Chọn đường để bái sư.", 16, Theme.LORE);
            note.style.marginTop = 20;
            card.Add(note);
            err = Lbl("", 16, Theme.NG); err.style.marginTop = 8;
            card.Add(err);

            var go = Btn("Vào giang hồ", Submit, "#7a5a1e", 22); go.style.marginTop = 14; go.style.minHeight = 58;
            Border(go, "#e8c46a", 0.95f, 2);
            card.Add(go);

            // Máy tính: con trỏ vào ô tên ngay. Màn cảm ứng không tự mở bàn phím, người chơi chạm vào ô
            if (!Quality.Touch) root.schedule.Execute(() => nameF.Focus());
        }

        void Pick(string g)
        {
            gender = g;
            foreach (var (b, id) in new[] { (nam, "nam"), (nu, "nu") })
            {
                bool on = id == g;
                b.style.backgroundColor = C(on ? "#7a5a1e" : Theme.BG1, 0.95f);
                b.style.color = C(on ? "#fff2cc" : Theme.TX3);
                Border(b, on ? "#e8c46a" : "#c9a24a", on ? 0.95f : 0.4f, on ? 2 : 1);
            }
        }

        void RandomName()
        {
            var ten = gender == "nu" ? TEN_NU : TEN_NAM;
            nameF.value = HO[UnityEngine.Random.Range(0, HO.Length)] + " " + ten[UnityEngine.Random.Range(0, ten.Length)];
        }

        /// <summary>Gộp khoảng trắng; tên hợp lệ có NAME_MIN đến NAME_MAX ký tự</summary>
        void Submit()
        {
            if (done == null) return;
            var name = Regex.Replace(nameF.value ?? "", @"\s+", " ").Trim();
            if (name.Length < NAME_MIN) { err.text = $"Tên cần ít nhất {NAME_MIN} chữ. Bấm Ngẫu nhiên nếu chưa nghĩ ra."; return; }
            if (name.Length > NAME_MAX) name = name.Substring(0, NAME_MAX).Trim();
            var cb = done; done = null;
            Destroy(gameObject);
            cb(name, gender);
        }
    }
}
