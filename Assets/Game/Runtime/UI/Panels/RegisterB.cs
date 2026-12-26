using System;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    public static partial class PanelRegistry
    {
        // Nhóm B: Võ công, Bản đồ, Nhiệm vụ, Cài đặt
        static partial void RegisterB(PanelHost h)
        {
            h.Add(new SkillsPanel());
            h.Add(new BarPanel());
            h.Add(new MapPanel());
            h.Add(new QuestsPanel());
            h.Add(new SettingsPanel());
            h.Add(new FolkPanel());
            // Mật Tịch đợt MT4: Hành Cước Thương Nhân, quầy yếu quyết của hệ phái mới
            h.Add(new HanhCuocPanel()); h.Add(new YqShopPanel());
            // Mật tịch vòng M3: Nhà Sưu Tầm Mật Tịch, nâng Chân Quyển ở tiệm danh vọng
            h.Add(new MatTichPanel());
            // Chân Võ Mật Tịch: Trác Thiên Hành ở Tương Dương, khối Chân Võ ở tab Mật tịch (Data/ChanVo.cs)
            h.Add(new ChanVoPanel());
            // Giang hồ 100 bot: danh sách người đang online (mở từ nút nhanh dưới ô chat)
            h.Add(new GiangHoPanel());
            // Sạp hàng của người chơi ảo (mở từ nút ngữ cảnh khi đứng gần sạp, hoặc từ bảng Giang hồ)
            h.Add(new StallPanel());
            // Chợ: đơn thu mua của mọi sạp bot, chỗ để dành cho đấu giá (icon Chợ trên HUD)
            h.Add(new MarketPanel());
            // Sạp của người chơi, giao dịch khi người chơi ảo hỏi mua (vòng 5)
            h.Add(new MyStallPanel()); h.Add(new TradePanel());
            // PK: chế độ, cừu nhân, người quanh đây (vòng 6)
            h.Add(new PkPanel());
            // Thời trang: Tủ áo Thiên Biến Tiếu (mở từ món tủ áo trong hành trang, khối Ngoại trang ở bảng Nhân vật)
            h.Add(new TuAoPanel());
            // Hảo hữu, cừu nhân, gần đây; xếp hạng (vòng 8)
            h.Add(new FriendsPanel()); h.Add(new RankPanel());
            // Tổ Đội: đội của tôi, mời người, lập nhanh (docs/thiet-ke/giao-dien/to-doi.md mục 4); mở từ tab Tổ đội của bảng theo dõi, chip Lập đội
            h.Add(new PartyPanel());
            // Cửa sổ chat lớn: chạm khung chat trên HUD là mở (chủ dự án 23/12/2026)
            h.Add(new ChatPanel());
        }
    }

    /// <summary>
    /// Bộ dựng nhỏ dùng chung cho các bảng nhóm B. PanelSettings dùng theme rỗng nên Toggle, Slider, DropdownField
    /// của UI Toolkit không có hình; ở đây dựng công tắc, nút tăng giảm, chọn vòng bằng Button thường.
    /// </summary>
    static class UiB
    {
        public const string Dim = "#a89c88", Good = "#9ff0c4", Bad = "#ff9c86", Gold = "#ffcf3d";

        /// <summary>Chữ phụ màu nhạt</summary>
        public static Label Note(string t, int size = 13, string col = Dim) => Lbl(t, size, col);

        /// <summary>Khung một mục (thẻ chiêu, thẻ nhiệm vụ)</summary>
        public static VisualElement Card()
        {
            var b = Box(8, "#1c1510", 0.9f); b.style.marginBottom = 6; Border(b, "#c9a24a", 0.25f);
            return b;
        }

        /// <summary>Bật tắt nút, nút tắt thì mờ đi (theme rỗng không tự đổi hình)</summary>
        public static Button On(Button b, bool on) { b.SetEnabled(on); b.style.opacity = on ? 1f : 0.45f; return b; }

        /// <summary>Hàng tab; tab đang chọn nền sáng hơn</summary>
        public static VisualElement Tabs(string[] names, int cur, Action<int> pick)
        {
            var r = Row(true); r.style.marginBottom = 6;
            for (int i = 0; i < names.Length; i++) { int k = i; r.Add(Btn(names[i], () => pick(k), i == cur ? "#6a4a22" : "#24201a", 13)); }
            return r;
        }

        /// <summary>Hàng tùy chọn: nhãn và chú thích bên trái, điều khiển bên phải</summary>
        static VisualElement OptRow(string label, string hint, out VisualElement right)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 3;
            r.style.borderBottomWidth = 1; r.style.borderBottomColor = C("#c9a24a", 0.12f); r.style.paddingBottom = 2;
            var left = new VisualElement { pickingMode = PickingMode.Ignore }; left.style.flexShrink = 1; left.style.flexGrow = 1;
            left.Add(Lbl(label, 14, "#f6ead0"));
            if (!string.IsNullOrEmpty(hint)) left.Add(Note(hint, 12));
            r.Add(left);
            right = Row(); right.style.flexShrink = 0; r.Add(right);
            return r;
        }

        /// <summary>Công tắc bật, tắt</summary>
        public static VisualElement Switch(string label, string hint, Func<bool> get, Action<bool> set)
        {
            var r = OptRow(label, hint, out var right);
            Button b = null;
            void Paint() { bool v = get(); UiIcons.Retext(b, v ? "Bật" : "Tắt"); b.style.backgroundColor = C(v ? "#2f6a3a" : "#3a2a1a", 0.95f); }
            b = Btn("", () => { set(!get()); Paint(); }, "#3a2a1a", 13); b.style.minWidth = 64;
            Paint(); UiIcons.Dress(b); right.Add(b);
            return r;
        }

        /// <summary>Nút tăng giảm quanh một giá trị; step nhận -1 hoặc +1, show trả chữ hiện giá trị</summary>
        public static VisualElement Stepper(string label, string hint, Func<string> show, Action<int> step)
        {
            var r = OptRow(label, hint, out var right);
            var val = Lbl(show(), 14, "#ffe6a8"); val.style.minWidth = 150; val.style.unityTextAlign = TextAnchor.MiddleCenter;
            right.Add(Btn("‹", () => { step(-1); val.text = show(); }, "#24201a", 14));
            right.Add(val);
            right.Add(Btn("›", () => { step(1); val.text = show(); }, "#24201a", 14));
            return r;
        }

        /// <summary>Thanh trượt dạng nấc cho số thực: kẹp trong [a, b], bước st</summary>
        public static VisualElement Range(string label, string hint, Func<double> get, Action<double> set, double a, double b, double st, Func<double, string> fmt) =>
            Stepper(label, hint, () => fmt(get()), d =>
            {
                double v = Math.Round((get() + d * st) / st) * st;
                set(Math.Max(a, Math.Min(b, Math.Round(v, 4))));
            });

        /// <summary>Chọn một trong danh sách (vòng tròn)</summary>
        public static VisualElement Choice<T>(string label, string hint, (T v, string t)[] opts, Func<T> get, Action<T> set) =>
            Stepper(label, hint, () => { int i = Find(opts, get()); return i >= 0 ? opts[i].t : opts[0].t; }, d =>
            {
                int i = Find(opts, get()); i = ((i < 0 ? 0 : i) + d + opts.Length) % opts.Length; set(opts[i].v);
            });

        static int Find<T>(( T v, string t)[] opts, T x)
        {
            for (int i = 0; i < opts.Length; i++) if (Equals(opts[i].v, x)) return i;
            return -1;
        }

        /// <summary>Phần trăm kiểu Việt: 0,6 → "60%"</summary>
        public static string Pct(double v)
        {
            double p = v * 100; return (Math.Abs(p - Math.Round(p)) < 1e-6 ? Math.Round(p).ToString("0") : p.ToString("0.0")).Replace('.', ',') + "%";
        }

        /// <summary>Giữ vị trí cuộn khi dựng lại bảng</summary>
        public static void Restore(ScrollView s, Vector2 off)
        {
            if (off.sqrMagnitude < 0.01f) return;
            s.schedule.Execute(() => s.scrollOffset = off);
        }
    }
}
