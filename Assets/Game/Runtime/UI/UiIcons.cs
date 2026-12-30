using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Icon nút kiểu tiên hiệp (chủ dự án 22/12/2026: thay nút chữ bằng icon cộng chữ nhỏ, hoặc chỉ icon). Tranh là ấn tròn 128 px vẽ tay
    /// (docs/thiet-ke/giao-dien/icon-code.md), cắt và ghép bằng Art/_Example/icon-code/cong-cu/xuat.py vào Resources/Ui/Icons/&lt;tên&gt;.png.
    /// Ấn phai_&lt;id phái&gt; dựng từ client bằng ghep-client.py cùng thư mục, nằm ngoài git; thiếu thì Get lùi về bai_su.
    /// Hai kiểu: Dress gắn ấn vào nút chữ có sẵn (ấn tròn chồng đầu trái một dải lụa bo tròn, chữ nhỏ), dùng trong Ui.Btn, nút của Hud,
    /// GearUi.BtnMain/Sub/Danger; Tile là nút chỉ có ấn và chữ nhỏ bên dưới, cho hàng nút cần gọn (Thủ khố, bán nhanh ở Túi đồ).
    /// Icon chọn theo chữ trên nút (For): luật theo thứ tự, khớp phần đầu chữ thường; luật bắt đầu bằng "=" là khớp cả chữ.
    /// </summary>
    public static class UiIcons
    {
        /// <summary>Icon khi chữ không khớp luật nào</summary>
        public const string FALLBACK = "dau";

        static readonly (string Key, string Icon)[] RULES =
        {
            // Nút của Nga Mi buff (Nga Mi mặc, Nga Mi buff): ấn phái Nga Mi
            ("nga mi", "phai_ngami"), ("phân giải nhanh", "phan_giai_nhanh"), ("bán nhanh", "ban_nhanh"), ("sửa, cường hóa", "ren"), ("phân giải", "phan_giai"),
            ("sửa", "sua"), ("cường hóa", "cuong_hoa"), ("mặc", "mac"), ("bán", "ban"), ("mua", "mua"), ("giao dịch", "giao_dich"),
            ("gửi hết", "gui_het"), ("gửi", "gui_tien"), ("rút hết", "rut_het"), ("rút", "rut_tien"),
            ("mở trang", "mo_trang"), ("mở hết", "mo_het"), ("mở", "mo"), ("dùng", "dung"), ("uống", "uong"), ("khảm", "kham"),
            ("mang", "mang"), ("cất", "cat"), ("trồng", "trong"), ("lấy đồ", "qua"), ("nhận thưởng", "qua"), ("nhận hết", "qua"),
            ("nhận", "nhan"), ("trả", "tra"), ("bỏ hết vào", "gui_het"), ("=bỏ hết", "gui_het"), ("bỏ vào", "gui_tien"), ("bỏ chọn", "bo_chon"), ("bỏ", "bo"), ("tháo", "bo"),
            ("đi tới", "di_toi"), ("tới nơi", "di_toi"), ("=đi", "di_toi"), ("thần hành", "than_hanh"), ("về thành", "ve_thanh"), ("vào", "vao"),
            ("hồi sinh", "hoi_sinh"), ("lưu", "luu"), ("chơi", "choi"), ("trò khác", "doi"), ("dừng", "dung_lai"), ("thoát", "thoat"),
            ("nộp", "nop"), ("đổi", "doi"), ("bái sư", "bai_su"), ("theo", "theo"), ("lên ngựa", "len_ngua"), ("xuống ngựa", "len_ngua"),
            ("luyện kỹ", "luyen_ky"), ("tọa thiền", "luyen_ky"), ("xếp", "xep_chieu"), ("gọi", "goi"), ("kể lại", "ke_lai"), ("đếm lại", "dem_lai"),
            ("tất cả", "tat_ca"), ("chọn hết", "chon_het"), ("chọn", "chon"), ("tạo", "tao_moi"), ("xóa", "xoa"), ("=nam", "nam"), ("=nữ", "nu"),
            ("ngẫu nhiên", "ngau_nhien"), ("đóng", "dong"), ("thôi", "dong"), ("xác nhận", "xac_nhan"), ("đồng ý", "xac_nhan"),
            ("bật", "xac_nhan"), ("tắt", "dung_lai"), ("đồng bộ", "dong_bo"), ("đăng nhập", "vao"), ("đăng xuất", "thoat"),
            ("bản đồ", "ban_do"), ("cài đặt", "cai_dat"), ("nhân vật", "nhan_vat"), ("nhiệm vụ", "nhiem_vu"), ("túi đồ", "tui"),
            ("võ công", "vo_cong"), ("ngự các", "ngu_cac"), ("phúc lợi", "phuc_loi"), ("lôi đài", "loi_dai"), ("=auto", "auto"), ("hiển thị", "hien_thi"),
            ("dữ liệu", "luu"), ("mật tịch", "mang"), ("tiềm năng", "tiem_nang"), ("thuộc tính", "chi_so"), ("chỉ số", "chi_so"),
            ("danh vọng", "danh_vong"), ("văn sức", "van_suc"), ("ngoại trang", "ngoai_trang"), ("chân võ", "chan_vo"),
            // Ấn mười phái dựng từ client, nằm ngoài git (ghep-client.py); máy chưa dựng thì Get lùi về bai_su
            ("thiếu lâm", "phai_thieulam"), ("võ đang", "phai_vodang"), ("nga mi", "phai_ngami"), ("cái bang", "phai_caibang"),
            ("đường môn", "phai_duongmon"), ("ngũ độc", "phai_ngudoc"), ("dương gia", "phai_duonggia"), ("côn lôn", "phai_conlon"),
            ("minh giáo", "phai_minhgiao"), ("thúy yên", "phai_thuyyen"), ("‹", "truoc"), ("›", "sau"), ("×2", "x2"), ("×", "dong"), ("+", "them"), ("−", "bot"),
            ("trở lại", "truoc"), ("rời khỏi", "thoat"), ("chế tạo", "ren"),
            // Nút của tấm hội thoại NPC chưa có luật (docs/thiet-ke/giao-dien/npc.md mục 3.6)
            ("nâng", "cuong_hoa"), ("tách", "phan_giai"), ("thử chế", "ren"), ("chế", "ren"), ("đưa", "nop"),
            // Luật "bản" rất rộng: nhãn nút nào bắt đầu bằng "Bảng…" cũng ra pho_ban, nên nút như vậy phải truyền ấn thẳng
            ("ta muốn báo danh", "bao_danh"), ("báo danh", "bao_danh"), ("bản", "pho_ban"), ("đầu thú", "pho_ban"), ("tàng kiếm", "pho_ban"),
            ("cửa hàng", "mua"), ("chiết xung xã", "mua"), ("chiến mã", "len_ngua"), ("gia nhập", "theo"), ("bổ sung đội", "goi"),
        };

        static readonly Dictionary<string, string> forCache = new Dictionary<string, string>();

        /// <summary>Icon cho chữ trên nút; không khớp luật nào thì FALLBACK</summary>
        public static string For(string text)
        {
            if (string.IsNullOrEmpty(text)) return FALLBACK;
            if (forCache.TryGetValue(text, out var hit)) return hit;
            string t = text.Trim().ToLowerInvariant(), r = null;
            foreach (var (k, ic) in RULES)
            {
                bool exact = k[0] == '=';
                if (exact ? t == k.Substring(1) : t.StartsWith(k, StringComparison.Ordinal)) { r = ic; break; }
            }
#if UNITY_EDITOR
            if (r == null) Debug.Log("[UiIcons] chưa có icon cho nút \"" + text + "\"");
#endif
            r ??= FALLBACK;
            forCache[text] = r;
            return r;
        }

#if UNITY_EDITOR
        static readonly HashSet<string> missLogged = new HashSet<string>();
#endif

        /// <summary>
        /// Tranh icon theo tên (null nếu chưa có tệp). Ấn mười phái dựng từ client nằm ngoài git (ghep-client.py): máy chưa dựng thì dùng
        /// ấn bái sư chung. Trong Editor, tên không có tệp được ghi log một lần, để bắt tên sai mà luật theo chữ (For) không bắt được.
        /// </summary>
        public static Texture2D Get(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            var t = ItemArt.UiPiece("Icons/" + name);
            if (t == null && name.StartsWith("phai_", StringComparison.Ordinal))
            {
#if UNITY_EDITOR
                if (missLogged.Add(name)) Debug.Log("[UiIcons] chưa dựng ấn phái \"" + name + "\", dùng bai_su (chạy Art/_Example/icon-code/cong-cu/ghep-client.py)");
#endif
                return ItemArt.UiPiece("Icons/bai_su");
            }
#if UNITY_EDITOR
            if (t == null && missLogged.Add(name)) Debug.Log("[UiIcons] chưa có tệp icon \"" + name + "\"");
#endif
            return t;
        }

        /// <summary>Ấn tròn cỡ size, không bắt chuột</summary>
        public static VisualElement Seal(string icon, float size)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore, name = "seal" };
            e.style.width = size; e.style.height = size; e.style.flexShrink = 0;
            var tex = Get(icon);
            if (tex != null) { e.style.backgroundImage = new StyleBackground(tex); e.style.unityBackgroundScaleMode = ScaleMode.ScaleToFit; }
            return e;
        }

        /// <summary>Phóng nhẹ ấn khi rê chuột qua nút (USS không có :hover trên style gán tay)</summary>
        static void Hover(Button b, VisualElement seal)
        {
            b.RegisterCallback<PointerEnterEvent>(_ => { if (b.enabledInHierarchy) seal.style.scale = new Scale(new Vector2(1.1f, 1.1f)); });
            b.RegisterCallback<PointerLeaveEvent>(_ => seal.style.scale = new Scale(Vector2.one));
        }

        /// <summary>
        /// Gắn ấn vào nút chữ: ấn tròn cỡ seal chồng đầu trái, nút thành dải lụa bo tròn (giữ màu nền, viền của nút vì màu nền mang nghĩa
        /// chọn, chính, phụ), chữ nhỏ đi 2 cỡ (tối thiểu 11). Nút chữ rỗng (nút tự dựng nội dung) để nguyên. Lề trái giữ đủ chỗ cho ấn kể cả
        /// khi nơi gọi đặt lại lề sau đó.
        /// </summary>
        public static Button Dress(Button b, string icon = null, float seal = 28)
        {
            if (b == null || string.IsNullOrEmpty(b.text)) return b;
            icon ??= For(b.text);
            // Chữ chỉ là ký hiệu (×, ‹, ›): bỏ chữ, chỉ còn ấn
            bool sym = true; foreach (char ch in b.text) if (char.IsLetterOrDigit(ch)) { sym = false; break; }
            if (sym)
            {
                b.tooltip = b.text; b.text = "";
                b.style.backgroundColor = Color.clear;
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
                b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
                b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
                var only = Seal(icon, seal); b.Add(only); Hover(b, only);
                return b;
            }
            // Chữ chuyển vào Label con: Button có phần tử con thì Yoga không đo chữ của chính nó nữa (nút co lại, chữ dựng dọc từng ký tự)
            float size = b.style.fontSize.keyword == StyleKeyword.Undefined ? b.style.fontSize.value.value : 14;
            var l = new Label(b.text) { name = "txt", pickingMode = PickingMode.Ignore };
            b.text = "";
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0;
            l.style.fontSize = Mathf.Max(11, size - 2); l.style.color = b.style.color; l.style.unityFontDefinition = b.style.unityFontDefinition;
            l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = b.style.whiteSpace; l.style.letterSpacing = b.style.letterSpacing;
            l.style.flexShrink = 1;
            b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            b.Add(l);
            var s = Seal(icon, seal);
            s.style.position = Position.Absolute; s.style.left = -seal * 0.18f; s.style.top = Length.Percent(50);
            s.style.translate = new Translate(0, Length.Percent(-50));
            b.Add(s); Hover(b, s);
            float need = seal * 0.82f + 4;
            b.style.paddingLeft = need; b.style.paddingRight = Mathf.Max(10, b.style.paddingRight.value.value);
            b.style.marginLeft = Mathf.Max(seal * 0.2f, b.style.marginLeft.value.value);
            b.style.minHeight = seal * 0.82f;
            b.style.borderTopLeftRadius = b.style.borderBottomLeftRadius = b.style.borderTopRightRadius = b.style.borderBottomRightRadius = 14;
            b.style.overflow = Overflow.Visible;
            // Nơi gọi có thể đặt lại lề, cỡ chữ, màu chữ của nút sau đó: giữ đủ chỗ cho ấn và chép cỡ, màu sang chữ
            int size0 = Mathf.RoundToInt(size);
            b.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (b.resolvedStyle.paddingLeft < need - 0.5f) b.style.paddingLeft = need;
                var c = b.resolvedStyle.color; if (l.resolvedStyle.color != c) l.style.color = c;
                int fs = Mathf.RoundToInt(b.resolvedStyle.fontSize);
                if (fs != size0 && fs > 0) { size0 = fs; l.style.fontSize = Mathf.Max(11, fs - 2); }
            });
            return b;
        }

        /// <summary>Đổi chữ của nút đã gắn ấn (nút bật, tắt): ấn đổi theo chữ mới</summary>
        public static void Retext(Button b, string text)
        {
            if (b == null) return;
            var l = b.Q<Label>("txt");
            if (l == null) { b.text = text; return; }
            if (l.text == text) return;
            l.text = text;
            var s = b.Q<VisualElement>("seal"); var tex = Get(For(text));
            if (s != null && tex != null) s.style.backgroundImage = new StyleBackground(tex);
        }

        /// <summary>Nút chỉ có ấn cỡ size và chữ nhỏ bên dưới (chữ rỗng thì chỉ ấn); tooltip là chữ đầy đủ</summary>
        public static Button Tile(string icon, string caption, Action fn, float size = 40, string tip = null)
        {
            var b = Ui.UseDisp(new Button(fn) { text = "", tooltip = tip ?? caption });
            b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center;
            b.style.backgroundColor = Color.clear;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.paddingLeft = b.style.paddingRight = 2; b.style.paddingTop = b.style.paddingBottom = 1;
            b.style.marginLeft = b.style.marginRight = 3; b.style.marginTop = b.style.marginBottom = 2;
            b.style.minWidth = size + 8;
            var s = Seal(icon, size); b.Add(s); Hover(b, s);
            if (!string.IsNullOrEmpty(caption))
            {
                var l = Ui.Lbl(caption, 11, "#f6ead0"); l.pickingMode = PickingMode.Ignore;
                l.style.unityTextAlign = TextAnchor.UpperCenter; l.style.whiteSpace = WhiteSpace.Normal; l.style.maxWidth = size + 34; l.style.marginTop = 1;
                b.Add(l);
            }
            return b;
        }
    }
}
