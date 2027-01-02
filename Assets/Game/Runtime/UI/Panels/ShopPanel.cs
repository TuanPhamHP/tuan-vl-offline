using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Cửa hàng linh thạch (chủ dự án 19/12/2026, bố cục theo màn cửa hàng của game kiếm hiệp trên điện thoại, hình theo
    /// docs/thiet-ke/giao-dien/vat-pham-linh-thach.md mục 5): hai quầy Ngự Các (linh thạch thường) và Ngự Các khóa (linh thạch khóa,
    /// món mua ra bị khóa), hàng theo Ngự Các của JX2 (Data/Shops.cs). Từ trái sang: cột tab quầy, cột chi tiết của món đang chọn (tranh lớn, bảng tên, các dòng "nhãn: giá trị",
    /// lời dẫn, dòng ghi chú), lưới 2 × 2 ô hàng (tên, tranh, nút giảm tăng số lượng, đơn giá, thành tiền), cột lật trang; đáy là số
    /// dư, tổng tiền và nút "Giao dịch" mua cả giỏ một lượt. Màn dọc xếp đứng: tab, lưới, chi tiết, đáy.
    /// Chỉ mua và cất (Game.BuyGoods): món mua về nằm trong c.Mats và hiện ở Túi đồ, riêng ngựa vào ô thú cưỡi (mỗi con mua một lần).
    /// Bảng không dựng lại theo g.Rev (auto chạy làm Rev đổi liên tục, cú chạm vào nút số lượng sẽ rơi); Frame tự so số dư và số
    /// món đang có rồi mới dựng lại.
    /// </summary>
    public sealed class ShopPanel : GearPanelBase
    {
        public override string Id => "shop-linh";
        public override string Title => Only != null ? Shops.Of(Only)?.Name ?? "Ngự Các" : "Ngự Các";
        /// <summary>
        /// Quầy của NPC đang mở (ShopDef.Npc, ví dụ Chiết Xung Xã của Lưu Thi Anh): bảng NPC đặt trước khi mở, bảng chỉ hiện quầy này; null là
        /// hai quầy Ngự Các (icon trên HUD, phím tắt). Đóng bảng thì về null
        /// </summary>
        public static string Only;
        public override Key? Hotkey => Key.L;
        public override float Width => 960;
        public override bool Themed => true;
        public override bool SheetFill => true;
        public override bool Dense => true;
        public override bool RenderOnRev => false;
        /// <summary>Dạng tờ là cửa sổ gọn giữa màn; màn dọc thì rộng theo màn, cao vừa ba khối xếp đứng</summary>
        public override Vector2 SheetBox => Tall ? new Vector2(0, S_TH) : new Vector2(S_W, S_H);

        /// <summary>Cỡ khung tờ (đơn vị tờ) khi màn ngang và chiều cao khi màn dọc; H là chiều cao thân bảng ở khung máy tính trước khi nhân K_DESK</summary>
        const float S_W = 790, S_H = 414, S_TH = 800, H = 360;
        /// <summary>Khung máy tính dùng cùng bố cục, mọi số đo và cỡ chữ nhân hệ số này</summary>
        const float K_DESK = 1.25f;
        /// <summary>Số ô hàng mỗi trang (lưới 2 × 2)</summary>
        const int PER = 4, COLS = 2;

        /// <summary>Chỉ cho công cụ chụp (DevShot): mở sẵn quầy này (0 Ngự Các, 1 Ngự Các khóa) và đặt sẵn vài số lượng để soi dòng tổng</summary>
        public static int DevTab = -1;
        public static bool DevCart;
        /// <summary>Chỉ cho DevShot: mở sẵn trang cuối của quầy (soi ô ngựa mục Bách Thú)</summary>
        public static bool DevLast;
        /// <summary>Chỉ để chụp soi (DevShot "shop_kx"): mở bảng ở mục này của quầy, chọn sẵn món DevPick</summary>
        public static string DevGrp, DevPick;
        /// <summary>Lần mở tới vào quầy, mục và trang có món này, chọn sẵn nó (bảng Chiến Đấu: nút Mua Tiêu Kiếp Tán); dùng một lần rồi về null</summary>
        public static string Want;

        int tab;
        /// <summary>Mục của Ngự Các đang chọn theo quầy (Shops.NGU_CAC_TABS); trang, món đang chọn tính trong mục đó</summary>
        readonly string[] grp = new string[Shops.ALL.Length];
        readonly int[] page = new int[Shops.ALL.Length];
        readonly string[] sel = new string[Shops.ALL.Length];
        /// <summary>Số lượng đang đặt ở từng ô, theo quầy rồi theo id món</summary>
        readonly Dictionary<string, int>[] qty = NewQty();
        /// <summary>Khóa c.Mats của từng món theo quầy (phần tự do, phần khóa), dựng một lần để Frame so không cấp phát</summary>
        static string[][] freeKeys, lockKeys;
        double sig = double.NaN;
        float k = 1;
        /// <summary>Mục Mua lại (Game.Buyback): số lượng đặt bán theo id món, phần trăm giá lúc dựng, dòng đồng hồ đổi giá (Frame đổi chữ mỗi giây)</summary>
        readonly Dictionary<string, int> sellQty = new Dictionary<string, int>();
        double sellPct = -1; Label sellClock;

        static Dictionary<string, int>[] NewQty()
        {
            var r = new Dictionary<string, int>[Shops.ALL.Length];
            for (int i = 0; i < r.Length; i++) r[i] = new Dictionary<string, int>();
            return r;
        }

        float U(float x) => x * k;
        int F(float x) => Mathf.RoundToInt(x * k);

        public override void OnOpen(Game g)
        {
            base.OnOpen(g);
            foreach (var q in qty) q.Clear();
            sellQty.Clear();
            if (DevTab >= 0 && DevTab < Shops.ALL.Length) tab = DevTab;
            if (DevLast) { grp[tab] = "Bách Thú"; page[tab] = 0; sel[tab] = null; }
            if (DevGrp != null) { grp[tab] = DevGrp; page[tab] = 0; sel[tab] = DevPick; }
            if (Want != null)
            {
                for (int i = 0; i < Shops.ALL.Length; i++)
                {
                    var ws = Shops.ALL[i]; if (!Shows(ws) || Shops.Good(ws, Want) == null) continue;
                    tab = i; grp[i] = Shops.TabOf(ws, Want); var wv = View(ws); page[i] = Mathf.Max(0, wv.FindIndex(x => x.Id == Want)) / PER; sel[i] = Want;
                    break;
                }
                Want = null;
            }
            if (DevCart) { var s = Shops.ALL[tab]; for (int i = 0; i < s.Goods.Length && i < 2; i++) if (s.Goods[i].Price != null) qty[tab][s.Goods[i].Id] = i + 2; }
        }

        public override void OnClose() { base.OnClose(); Only = null; }

        /// <summary>Quầy hiện ở tab: quầy NPC đang mở (Only), hoặc mọi quầy không thuộc NPC</summary>
        static bool Shows(ShopDef s) => Only != null ? s.Id == Only : s.Npc == null;
        /// <summary>Món chưa mở bán vì danh vọng Chiết Xung Xã chưa tới mốc (ShopGood.Fame)</summary>
        static bool FameLocked(Game g, ShopGood d) => VanSuc.FameLocked(g.CxxFame, d);

        /// <summary>Dấu của những thứ bảng đang hiện: số dư hai loại linh thạch, số món đang có, phái (màu nhấn)</summary>
        static double Sig(Game g)
        {
            var c = g.C;
            if (freeKeys == null)
            {
                freeKeys = new string[Shops.ALL.Length][]; lockKeys = new string[Shops.ALL.Length][];
                for (int i = 0; i < Shops.ALL.Length; i++)
                {
                    var gs = Shops.ALL[i].Goods; freeKeys[i] = new string[gs.Length]; lockKeys[i] = new string[gs.Length];
                    for (int j = 0; j < gs.Length; j++) { freeKeys[i][j] = Shops.MatKey(gs[j].Id, false); lockKeys[i][j] = Shops.MatKey(gs[j].Id, true); }
                }
            }
            double s = c.LsK * 31 + c.LsT * 17 + (c.Sect != null ? c.Sect.GetHashCode() : 0);
            if (c.Mats != null) s += c.Mats[Economy.OFFLINE_S] * 7 + c.Mats[Economy.OFFLINE_DAI_S] * 13;
            if (c.Mats != null)
                for (int i = 0; i < freeKeys.Length; i++)
                    for (int j = 0; j < freeKeys[i].Length; j++) s += c.Mats[freeKeys[i][j]] * (j + 3) + c.Mats[lockKeys[i][j]] * (j + 101);
            return s;
        }

        public override void Frame(Game g)
        {
            double now = Sig(g);
            // NaN khác chính nó: không so thêm thì một số dư hỏng sẽ làm bảng dựng lại mỗi khung
            if (now != sig && !(double.IsNaN(now) && double.IsNaN(sig))) { Host.Refresh(); return; }
            // Mục Mua lại: sang khung giá mới thì dựng lại (giá từng món đổi); trong khung chỉ đổi chữ đồng hồ
            if (sellClock != null && SellOn(Shops.ALL[tab]))
            {
                if (g.BuybackPct != sellPct) { Host.Refresh(); return; }
                string t = SellClockText(g); if (sellClock.text != t) sellClock.text = t;
            }
        }

        int Qty(string id) => qty[tab].TryGetValue(id, out int n) ? n : 0;

        /// <summary>Các dòng của giỏ ở quầy đang mở, theo thứ tự bày; total là tổng tiền</summary>
        List<KeyValuePair<string, double>> Cart(ShopDef shop, out double total)
        {
            var r = new List<KeyValuePair<string, double>>(); total = 0;
            foreach (var d in shop.Goods)
            {
                int n = Qty(d.Id); if (n <= 0 || d.Price == null) continue;
                r.Add(new KeyValuePair<string, double>(d.Id, n)); total += n * d.Price.Value;
            }
            return r;
        }

        void Pick(string id) { sel[tab] = id; Msg = null; Note = null; Host.Refresh(); }

        /// <summary>Số lượng tối đa đặt được cho một món: ngựa một con (đã có thì 0), món chưa tới mốc danh vọng 0, món khác Shops.BUY_MAX</summary>
        static int MaxOf(Game g, ShopGood d) => FameLocked(g, d) ? 0 : Mounts.Get(d.Id) == null ? (int)Shops.BUY_MAX : g.HasMount(d.Id) ? 0 : 1;

        /// <summary>
        /// Ô số lượng gõ được bằng bàn phím (chủ dự án 02/01/2027), thay số đứng giữa hai nút giảm, tăng: chạm để gõ (điện thoại hiện bàn phím
        /// số), Enter hay chạm ra ngoài thì nhận (isDelayed, nên gõ dở không dựng lại bảng), bỏ ký tự không phải số, kẹp 0..max rồi gọi set
        /// </summary>
        VisualElement NumField(int n, int max, System.Action<int> set)
        {
            var f = new TextField { value = n.ToString(), isDelayed = true, maxLength = 6 };
            f.keyboardType = TouchScreenKeyboardType.NumberPad;
            f.style.flexGrow = 1; f.style.flexShrink = 1; f.style.minWidth = U(28);
            f.style.marginLeft = f.style.marginRight = U(3); f.style.marginTop = f.style.marginBottom = 0;
            // Ô chữ mặc định của UI Toolkit trong suốt trên nền tối: nền, viền, chữ theo token như ô đặt tên Nga Mi
            var input = f.Q(className: TextField.inputUssClassName);
            if (input != null)
            {
                GearUi.Bg(input, Theme.BG2, 1); GearUi.Bd(input, Theme.Col(Theme.LINE)); Radius(input, 2);
                input.style.color = Theme.Col(n > 0 ? Theme.TX1 : Theme.TX4); input.style.fontSize = F(13); input.style.unityFontStyleAndWeight = FontStyle.Bold;
                input.style.unityTextAlign = TextAnchor.MiddleCenter; input.style.height = U(24); input.style.paddingLeft = input.style.paddingRight = 2;
                input.style.paddingTop = input.style.paddingBottom = 0;
            }
            f.RegisterValueChangedCallback(e =>
            {
                var b = new System.Text.StringBuilder(); foreach (var ch in e.newValue ?? "") if (ch >= '0' && ch <= '9') b.Append(ch);
                int v = b.Length == 0 ? 0 : long.TryParse(b.ToString(), out long x) ? (int)System.Math.Min(x, max) : max;
                set(Mathf.Clamp(v, 0, max));
            });
            return f;
        }

        void Bump(Game g, ShopGood d, int by)
        {
            int n = Mathf.Clamp(Qty(d.Id) + by, 0, MaxOf(g, d));
            if (n > 0) qty[tab][d.Id] = n; else qty[tab].Remove(d.Id);
            sel[tab] = d.Id; Msg = null; Note = null; Host.Refresh();
        }

        void Turn(int by, int pages)
        {
            int p = Mathf.Clamp(page[tab] + by, 0, pages - 1); if (p == page[tab]) return;
            // Món đầu trang mới do Render chọn (mục Mua lại không có danh sách ShopGood của View)
            page[tab] = p; sel[tab] = null; Msg = null; Note = null; Host.Refresh();
        }

        /// <summary>Các mục của quầy đang có hàng, theo thứ tự Shops.TabsOf (mục Ngự Các, hay mục riêng của quầy NPC)</summary>
        static List<string> Groups(ShopDef shop)
        {
            var r = new List<string>();
            foreach (var t in Shops.TabsOf(shop)) foreach (var d in shop.Goods) if (Shops.TabOf(shop, d.Id) == t) { r.Add(t); break; }
            // Mục Mua lại ở cuối hàng mục của quầy Ngự Các (linh thạch); quầy khóa, quầy NPC không có
            if (shop.Id == Shops.NGU_CAC) r.Add(Shops.BUYBACK_TAB);
            return r;
        }
        /// <summary>Đang xem mục Mua lại của quầy Ngự Các</summary>
        bool SellOn(ShopDef shop) => shop.Id == Shops.NGU_CAC && grp[tab] == Shops.BUYBACK_TAB;

        /// <summary>Hàng của mục đang chọn ở quầy đang mở, theo thứ tự bày; mục không còn hàng thì về mục đầu</summary>
        List<ShopGood> View(ShopDef shop)
        {
            var gs = Groups(shop); if (gs.Count == 0) return new List<ShopGood>(shop.Goods);
            if (grp[tab] == null || !gs.Contains(grp[tab])) grp[tab] = gs[0];
            var r = new List<ShopGood>(); foreach (var d in shop.Goods) if (Shops.TabOf(shop, d.Id) == grp[tab]) r.Add(d);
            return r;
        }

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect); sig = Sig(g);
            bool sheet = Sheet, tall = sheet && Tall; k = sheet ? 1 : K_DESK;
            tab = Mathf.Clamp(tab, 0, Shops.ALL.Length - 1);
            // Quầy NPC chỉ hiện khi mở từ NPC đó; mở bằng icon, phím tắt thì về quầy Ngự Các đầu tiên
            if (!Shows(Shops.ALL[tab])) tab = Mathf.Max(0, System.Array.FindIndex(Shops.ALL, Shows));
            var shop = Shops.ALL[tab]; var view = View(shop); sellClock = null;
            if (SellOn(shop)) { RenderSell(g, shop, sheet, tall); return; }
            int pages = Mathf.Max(1, (view.Count + PER - 1) / PER); page[tab] = Mathf.Clamp(page[tab], 0, pages - 1);
            if (!view.Exists(x => x.Id == sel[tab])) sel[tab] = view[page[tab] * PER].Id;

            var root = GearUi.El(); root.style.flexDirection = FlexDirection.Column; root.style.alignItems = Align.Stretch;
            if (sheet) { root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; } else root.style.height = U(H);
            if (tall)
            {
                root.Add(TabBar(shop, true));
                root.Add(GridArea(g, shop, view, pages, true));
                root.Add(Detail(g, shop, true));
            }
            else
            {
                var main = GearUi.El(); main.style.flexDirection = FlexDirection.Row; main.style.alignItems = Align.Stretch;
                main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.minHeight = 0;
                main.Add(TabBar(shop, false));
                main.Add(Detail(g, shop, false));
                main.Add(GridArea(g, shop, view, pages, false));
                root.Add(main);
            }
            root.Add(Bottom(g, shop, tall));
            Body.Add(root);
        }

        /* =================== Tab quầy =================== */

        /// <summary>Tab hai quầy: cột đứng bên trái (màn ngang, khung máy tính) hoặc hàng ngang trên cùng (màn dọc); kèm một dòng nói quầy nhận tiền gì</summary>
        VisualElement TabBar(ShopDef shop, bool row)
        {
            var box = GearUi.El(); box.style.flexShrink = 0;
            if (row) { box.style.flexDirection = FlexDirection.Row; box.style.alignItems = Align.Center; box.style.marginBottom = U(6); }
            else { box.style.width = U(92); box.style.marginRight = U(8); }
            var ac = Theme.Cur.Ac;
            for (int i = 0; i < Shops.ALL.Length; i++)
            {
                if (!Shows(Shops.ALL[i])) continue;
                int ti = i; bool on = i == tab;
                var b = new Button(() => { if (tab == ti) return; tab = ti; Msg = null; Note = null; Host.Refresh(); }) { text = Shops.ALL[i].Name };
                b.style.fontSize = F(12); b.style.color = Theme.Col(on ? ac : Theme.TX3);
                UseDisp(b);
                b.style.backgroundColor = on ? Theme.Col(ac, 0.14f) : Theme.Col(Theme.BG2, 0.7f);
                b.style.height = U(34); b.style.paddingLeft = b.style.paddingRight = U(4); b.style.paddingTop = b.style.paddingBottom = 0;
                b.style.marginLeft = b.style.marginTop = 0; b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.NoWrap;
                GearUi.Bd(b, Theme.Col(on ? ac : Theme.LINE, on ? 0.45f : 1)); Radius(b, 3);
                if (row) { b.style.width = U(104); b.style.marginRight = U(4); b.style.marginBottom = 0; b.style.borderBottomWidth = 2; b.style.borderBottomColor = on ? Theme.Col(ac) : Theme.Col(Theme.LINE); }
                else { b.style.marginRight = 0; b.style.marginBottom = U(4); b.style.borderLeftWidth = 3; b.style.borderLeftColor = on ? Theme.Col(ac) : Theme.Col(Theme.LINE); }
                box.Add(b);
            }
            var cap = Lbl(SellOn(shop) ? "Ngự Các mua lại món không khóa, trả bằng linh thạch." : shop.Locks ? "Trả bằng linh thạch khóa. Món mua ra bị khóa." : "Trả bằng linh thạch.", F(10), Theme.TX4);
            if (row) { cap.style.flexGrow = 1; cap.style.flexShrink = 1; cap.style.marginLeft = U(4); } else cap.style.marginTop = U(4);
            box.Add(cap);
            return box;
        }

        /* =================== Lưới ô hàng và lật trang =================== */

        /// <summary>Hàng tab mục của Ngự Các (Lạc Viên, Bảo Đường, Cửu Huyền…) trên lưới hàng; chỉ mục đang có hàng</summary>
        VisualElement GroupBar(ShopDef shop)
        {
            var bar = Row(true); bar.style.flexShrink = 0; bar.style.marginBottom = U(6);
            var ac = Theme.Cur.Ac;
            foreach (var t in Groups(shop))
            {
                string gt = t; bool on = grp[tab] == t;
                var b = new Button(() => { if (grp[tab] == gt) return; grp[tab] = gt; page[tab] = 0; sel[tab] = null; Msg = null; Note = null; Host.Refresh(); }) { text = t };
                b.style.fontSize = F(11); b.style.color = Theme.Col(on ? ac : Theme.TX3);
                UseDisp(b);
                b.style.backgroundColor = on ? Theme.Col(ac, 0.14f) : Theme.Col(Theme.BG2, 0.7f);
                b.style.height = U(24); b.style.paddingLeft = b.style.paddingRight = U(8); b.style.paddingTop = b.style.paddingBottom = 0;
                b.style.marginLeft = b.style.marginTop = 0; b.style.marginRight = U(4); b.style.marginBottom = U(2);
                b.style.unityTextAlign = TextAnchor.MiddleCenter; b.style.whiteSpace = WhiteSpace.NoWrap;
                GearUi.Bd(b, Theme.Col(on ? ac : Theme.LINE, on ? 0.45f : 1)); Radius(b, 3);
                b.style.borderBottomWidth = 2; b.style.borderBottomColor = on ? Theme.Col(ac) : Theme.Col(Theme.LINE);
                bar.Add(b);
            }
            return bar;
        }

        VisualElement GridArea(Game g, ShopDef shop, List<ShopGood> view, int pages, bool tall)
        {
            var col = GearUi.El(); col.style.flexDirection = FlexDirection.Column; col.style.alignItems = Align.Stretch; col.style.minHeight = 0;
            if (tall) { col.style.height = U(334); col.style.flexShrink = 0; } else { col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.flexBasis = 0; col.style.minWidth = 0; }
            col.Add(GroupBar(shop));
            var area = GearUi.El(); area.style.flexDirection = FlexDirection.Row; area.style.alignItems = Align.Stretch; area.style.minHeight = 0;
            area.style.flexGrow = 1; area.style.flexShrink = 1; area.style.flexBasis = 0; area.style.minWidth = 0;
            var grid = GearUi.El(); grid.style.flexGrow = 1; grid.style.flexShrink = 1; grid.style.flexBasis = 0; grid.style.minWidth = 0; grid.style.minHeight = 0;
            int from = page[tab] * PER;
            for (int r = 0; r < PER / COLS; r++)
            {
                var row = GearUi.El(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Stretch;
                row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.flexBasis = 0; row.style.minHeight = 0;
                if (r > 0) row.style.marginTop = U(6);
                for (int x = 0; x < COLS; x++)
                {
                    int i = from + r * COLS + x;
                    var t = i < view.Count ? Tile(g, shop, view[i]) : Blank();
                    if (x > 0) t.style.marginLeft = U(6);
                    row.Add(t);
                }
                grid.Add(row);
            }
            area.Add(grid);
            area.Add(Pager(pages));
            col.Add(area);
            return col;
        }

        /// <summary>Chỗ trống giữ cỡ ô ở trang cuối</summary>
        VisualElement Blank()
        {
            var t = GearUi.El(); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0; t.style.minWidth = 0;
            GearUi.Bg(t, Theme.BG1, 0.35f); GearUi.Bd(t, Theme.Col(Theme.LINE, 0.5f)); Radius(t, 3);
            return t;
        }

        /// <summary>Một ô hàng: tên (màu phẩm chất), tranh có dấu khóa, nút giảm tăng số lượng, đơn giá, thành tiền; món chưa có giá hiện mờ với nhãn "Chưa bán"</summary>
        VisualElement Tile(Game g, ShopDef shop, ShopGood d)
        {
            var look = ItemLooks.Goods(d.Id); bool on = sel[tab] == d.Id, sold = d.Price != null; int q = look.Quality, n = Qty(d.Id);
            string id = d.Id;
            var t = GearUi.El(); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0; t.style.minWidth = 0; t.style.overflow = Overflow.Hidden;
            GearUi.Bg(t, on ? Theme.BG3 : Theme.BG1, 0.92f); GearUi.Bd(t, on ? Theme.Col(Theme.Cur.Ac) : Theme.Col(Theme.LINE), 1); Radius(t, 3);

            // Tên: chạm để xem chi tiết
            var head = new Button(() => Pick(id)) { text = look.Name };
            head.style.fontSize = F(11); head.style.color = Theme.QCol(q, sold ? 1 : 0.6f);
            UseDisp(head);
            head.style.height = U(22); head.style.flexShrink = 0; head.style.backgroundColor = Theme.QCol(q, 0.10f);
            head.style.marginLeft = head.style.marginRight = head.style.marginTop = head.style.marginBottom = 0;
            head.style.paddingLeft = head.style.paddingRight = U(4); head.style.paddingTop = head.style.paddingBottom = 0;
            head.style.borderLeftWidth = head.style.borderRightWidth = head.style.borderTopWidth = 0;
            head.style.borderBottomWidth = 1; head.style.borderBottomColor = Theme.QCol(q, 0.4f);
            head.style.unityTextAlign = TextAnchor.MiddleCenter; head.style.whiteSpace = WhiteSpace.NoWrap;
            head.style.overflow = Overflow.Hidden; head.style.textOverflow = TextOverflow.Ellipsis;
            t.Add(head);

            var body = Row(); body.style.flexGrow = 1; body.style.flexShrink = 1; body.style.minHeight = 0;
            body.style.paddingLeft = body.style.paddingRight = U(6); body.style.paddingTop = body.style.paddingBottom = U(4);
            body.Add(ArtCell(shop, d, look, U(72), true));

            var right = GearUi.El(); right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.flexBasis = 0; right.style.minWidth = 0; right.style.marginLeft = U(6);
            if (!sold || FameLocked(g, d))
            {
                // Chưa bán, hoặc chưa tới mốc danh vọng của tiệm danh vọng (lý do đủ ở cột chi tiết)
                var tag = Lbl(sold ? "Danh vọng " + Fmt.Num(d.Fame) : "Chưa bán", F(11), sold ? Theme.NG : Theme.TX3, true); tag.style.unityTextAlign = TextAnchor.MiddleCenter;
                tag.style.paddingTop = tag.style.paddingBottom = U(3); GearUi.Bg(tag, Theme.BG2); GearUi.Bd(tag, Theme.Col(Theme.TX4, 0.6f)); Radius(tag, 2);
                right.Add(tag);
            }
            else
            {
                // [−] n [+]
                var step = Row(); step.style.justifyContent = Justify.SpaceBetween; step.style.marginBottom = U(4);
                step.Add(StepBtn(false, n > 0, () => Bump(g, d, -1)));
                // Ô số gõ được bằng bàn phím (chủ dự án 02/01/2027)
                step.Add(NumField(n, MaxOf(g, d), v => Bump(g, d, v - Qty(d.Id))));
                step.Add(StepBtn(true, n < MaxOf(g, d), () => Bump(g, d, 1)));
                right.Add(step);
                double bal = g.ShopBalance(shop.Id);
                right.Add(PriceRow("Giá", shop, d.Price.Value, d.Price.Value > bal ? Theme.NG : Theme.BON));
                right.Add(PriceRow("Tổng", shop, n * d.Price.Value, n > 0 ? Theme.TX1 : Theme.TX4));
            }
            body.Add(right);
            t.Add(body);
            return t;
        }

        /// <summary>Ô tranh của món (chạm để xem chi tiết): viền màu phẩm chất, tranh 128 px, ổ khóa nhỏ ở góc dưới trái khi quầy khóa món mua ra</summary>
        Button ArtCell(ShopDef shop, ShopGood d, GoodsLook look, float size, bool small)
        {
            string id = d.Id; int q = look.Quality; string qh = Theme.QHex(q);
            var b = new Button(() => Pick(id)) { text = "" };
            b.style.width = b.style.height = size; b.style.flexShrink = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.backgroundColor = Theme.Mix(Theme.BG2, qh, 0.12f); GearUi.Bd(b, Theme.QCol(q, 0.75f)); Radius(b, 3);
            var tex = ItemArt.Goods(id, small) ?? ItemArt.Goods(id, !small);
            if (tex != null) { var im = Img(tex, size * 0.05f); if (d.Price == null) im.tintColor = new Color(1, 1, 1, 0.45f); b.Add(im); }
            else { var l = Lbl(look.Kind, F(9), qh); l.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(l, 2, 2, 2, 2); b.Add(l); }
            if (shop.Locks) b.Add(GearUi.Padlock(Mathf.Max(U(13), size * 0.2f)));
            return b;
        }

        static Image Img(Texture2D tex, float inset)
        {
            var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            Abs(im, inset, inset, inset, inset);
            return im;
        }

        /// <summary>Nút giảm, tăng số lượng: dấu vẽ bằng hai thanh (font có thể thiếu ký tự trừ), nút tắt thì mờ</summary>
        Button StepBtn(bool plus, bool on, System.Action fn)
        {
            var b = new Button(fn) { text = "" };
            b.style.width = U(30); b.style.height = U(28); b.style.flexShrink = 0;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.backgroundColor = Theme.Col(Theme.BG3); GearUi.Bd(b, Theme.Col(on ? Theme.Cur.Ac : Theme.LINE, on ? 0.55f : 1)); Radius(b, 3);
            b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            var col = Theme.Col(on ? Theme.Cur.Ac : Theme.TX4); float len = U(11), w = Mathf.Max(2, U(2));
            var h = GearUi.El(); h.style.width = len; h.style.height = w; h.style.backgroundColor = col; b.Add(h);
            if (plus) { var v = GearUi.El(); v.style.position = Position.Absolute; v.style.width = w; v.style.height = len; v.style.backgroundColor = col; b.Add(v); }
            b.SetEnabled(on); if (!on) b.style.opacity = 0.5f;
            return b;
        }

        /// <summary>Icon tiền của quầy (linh_thach_s hoặc linh_thach_khoa_s); chưa có tranh thì một chấm tròn màu</summary>
        VisualElement Coin(ShopDef shop, float size)
        {
            var tex = ItemArt.Coin(shop.Cur);
            if (tex != null)
            {
                var im = new Image { image = tex, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
                im.style.width = im.style.height = size; im.style.flexShrink = 0;
                return im;
            }
            var e = GearUi.El(); e.style.width = e.style.height = size * 0.7f; e.style.flexShrink = 0; Radius(e, size * 0.35f);
            e.style.backgroundColor = Theme.Col(shop.Locks ? "#7fc8d8" : "#9ff0ff");
            return e;
        }

        /// <summary>Dòng "nhãn [icon tiền] số" trong ô hàng</summary>
        VisualElement PriceRow(string label, ShopDef shop, double v, string col)
        {
            var r = Row(); r.style.marginBottom = U(1);
            var l = Lbl(label, F(10), Theme.TX3); l.style.flexGrow = 1; l.style.whiteSpace = WhiteSpace.NoWrap; r.Add(l);
            var coin = Coin(shop, U(14)); coin.style.marginRight = U(2); r.Add(coin);
            var n = Lbl(Amt(shop, v), F(11), col, true); n.style.whiteSpace = WhiteSpace.NoWrap; r.Add(n);
            return r;
        }
        /// <summary>Số tiền theo tiền của quầy: quầy trả bằng tiền (chiến mã Dương Môn) in Vàng, Bạc, Đồng; quầy linh thạch in số</summary>
        static string Amt(ShopDef shop, double v) => shop.Cur == "money" ? Economy.Money(v) : Fmt.Num(v);
        static string AmtName(ShopDef shop, double v) => shop.Cur == "money" ? Economy.Money(v) : Fmt.Num(v) + " " + shop.CurName;

        /// <summary>Cột lật trang ở mép phải lưới: mũi tên lên, "1/3", mũi tên xuống</summary>
        VisualElement Pager(int pages)
        {
            var col = GearUi.El(); col.style.width = U(30); col.style.flexShrink = 0; col.style.marginLeft = U(6);
            col.style.alignItems = Align.Center; col.style.justifyContent = Justify.Center;
            int p = page[tab];
            col.Add(PageBtn("up", p > 0, () => Turn(-1, pages)));
            var l = Lbl($"{p + 1}/{pages}", F(11), Theme.TX2, true); l.style.marginTop = l.style.marginBottom = U(6); l.style.whiteSpace = WhiteSpace.NoWrap; col.Add(l);
            col.Add(PageBtn("down", p < pages - 1, () => Turn(1, pages)));
            return col;
        }

        Button PageBtn(string kind, bool on, System.Action fn)
        {
            var b = new Button(fn) { text = "" };
            b.style.width = U(30); b.style.height = U(40);
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            b.style.paddingLeft = b.style.paddingRight = b.style.paddingTop = b.style.paddingBottom = 0;
            b.style.backgroundColor = Theme.Col(Theme.BG2); GearUi.Bd(b, Theme.Col(on ? Theme.Cur.Ac : Theme.LINE, on ? 0.5f : 1)); Radius(b, 3);
            var ic = new HudIcon(kind); Abs(ic, 0, U(5), 0, U(5)); var c = Theme.Col(on ? Theme.Cur.Ac : Theme.TX4); ic.Paint(c, c);
            b.Add(ic);
            b.SetEnabled(on); if (!on) b.style.opacity = 0.45f;
            return b;
        }

        /* =================== Cột chi tiết =================== */

        /// <summary>
        /// Dòng công dụng màu (Shops.UseLine): món dùng được màu xanh, món của hệ thống Mật Tịch màu lam, món chờ hệ thống màu vàng.
        /// Hai món đan ủy thác ghi thêm cách dùng và quỹ thời gian đang có.
        /// </summary>
        static string UseNote(Game g, ShopGood d, out string col)
        {
            string line = Shops.UseLine(d.Id, true);
            // Món Văn Sức (khắc bản, nguyên liệu cường hóa): công dụng đã đủ trong dòng, không nói quỹ ủy thác
            if (VanSuc.IsGoods(d.Id)) { col = Theme.OK; return line + (Shops.Usable(d.Id) ? " Mua xong mở Túi đồ bấm Dùng." : ""); }
            if (Shops.Usable(d.Id))
            {
                double left = g.OfflineLeft(out double dai); col = Theme.OK;
                return line + " Mua xong mở Túi đồ bấm Dùng, dùng nhiều viên thì cộng dồn. Thời gian ủy thác đang có: "
                    + (left >= 1 ? Fmt.Dur(left) : "chưa có") + (dai >= 1 ? $", trong đó Đại Bạch Câu Hoàn {Fmt.Dur(dai)}." : ".");
            }
            col = d.Id == "loi_luan_hoi" ? Theme.OK : d.MatTich ? Theme.AFF : Theme.BON;
            return line;
        }

        /// <summary>
        /// Chi tiết món đang chọn: tranh lớn trong khung có quầng màu phẩm chất, bảng tên kèm nhãn phẩm chất (món "Thần binh màu" không
        /// hiện nhãn), các dòng Loại, Giá, Đang có, Khóa, lời dẫn in nghiêng, dòng ghi chú màu. Màn dọc: tranh bên trái, chữ bên phải.
        /// </summary>
        VisualElement Detail(Game g, ShopDef shop, bool tall)
        {
            var d = Shops.Good(shop, sel[tab]); var look = ItemLooks.Goods(d.Id); int q = look.Quality; string qh = Theme.QHex(q); var tone = Theme.Cur;
            var box = GearUi.El(); box.style.flexShrink = 0; box.style.minHeight = 0;
            GearUi.Bg(box, Theme.BG0, 0.97f); GearUi.Bd(box, Theme.QCol(q, 0.5f)); Radius(box, 3);
            box.style.paddingLeft = box.style.paddingRight = U(7); box.style.paddingTop = box.style.paddingBottom = U(6);
            if (tall) { box.style.flexDirection = FlexDirection.Row; box.style.flexGrow = 1; box.style.flexShrink = 1; box.style.flexBasis = 0; box.style.marginTop = U(6); }
            else { box.style.width = U(214); box.style.marginRight = U(8); }

            // Tranh lớn
            var art = GearUi.El(); art.style.flexShrink = 0; GearUi.Bg(art, Theme.BG1); art.style.overflow = Overflow.Hidden; Radius(art, 2);
            GearUi.Bd(art, Theme.QCol(q, 0.35f));
            if (tall) { art.style.width = art.style.height = U(116); art.style.marginRight = U(8); } else art.style.height = U(104);
            var tex = ItemArt.Goods(d.Id, false) ?? ItemArt.Goods(d.Id, true);
            if (tex != null)
            {
                var glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = Theme.QCol(q, 0.32f + tone.Aura * 0.2f), pickingMode = PickingMode.Ignore };
                Abs(glow, 0, 0, 0, 0); art.Add(glow);
                art.Add(Img(tex, U(5)));
            }
            GearUi.Corners(art, Theme.Col(tone.Ac, 0.85f), U(9), 2, 2);
            if (shop.Locks) art.Add(GearUi.Padlock(U(16)));
            box.Add(art);

            // Chữ chi tiết dài cuộn được, giữ chỗ cuộn khi bảng dựng lại (mua xong, đổi số lượng; Ui.Keep); chọn món khác thì về đầu
            var sc = Ui.Keep(Scroll(), "shop-linh.card", shop.Id + "|" + d.Id); sc.verticalScroller.style.width = 5; sc.style.minHeight = 0; sc.style.flexBasis = 0;
            if (!tall) sc.style.marginTop = U(5);

            // Bảng tên
            var plate = GearUi.El(); plate.style.paddingTop = plate.style.paddingBottom = U(4); plate.style.marginBottom = U(5);
            plate.style.borderTopWidth = plate.style.borderBottomWidth = 1; plate.style.borderTopColor = plate.style.borderBottomColor = Theme.QCol(q, 0.55f);
            plate.style.backgroundColor = Theme.QCol(q, 0.07f);
            var nm = Lbl(look.Name.ToUpperInvariant(), F(13), qh, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; nm.style.letterSpacing = 0.5f; plate.Add(nm);
            if (!look.NoGrade) { var qn = GearUi.Cap(Items.Q_NAME[Mathf.Clamp(q, 0, Items.Q_NAME.Length - 1)], qh, F(9), 2.5f); qn.style.marginTop = U(1); plate.Add(qn); }
            sc.Add(plate);

            // Các dòng "nhãn: giá trị"
            if (look.Kind != look.Name) sc.Add(Line("Loại", look.Kind));
            string tabName = Shops.TabOf(shop, d.Id); if (tabName != "") sc.Add(Line("Mục", tabName));
            // Tiệm danh vọng: mốc mở bán (tên mức danh vọng Chiết Xung Xã của server) và danh vọng đang có
            if (d.Fame > 0)
            {
                string tier = VanSuc.FameName(d.Fame); bool lack = FameLocked(g, d);
                sc.Add(Line("Mở bán", "Danh vọng " + Fmt.Num(d.Fame) + (tier != null ? " (" + tier + ")" : "") + (lack ? ", đang có " + Fmt.Num(System.Math.Floor(g.CxxFame)) : ""), lack ? Theme.NG : Theme.OK));
            }
            // Món nộp thêm mỗi món (Thái Nhất quyển, phụ liệu, điểm Phong Hoa của tiệm Chiết Xung Xã) và số đang có
            if (d.Cost != null)
                foreach (var (cid, cn) in d.Cost)
                {
                    double ch = g.GoodsHave(cid, true) + g.GoodsHave(cid, false);
                    sc.Add(Line("Nộp", Fmt.Num(cn) + " " + VanSuc.CostName(cid) + ", đang có " + Fmt.Num(ch), ch < cn ? Theme.NG : Theme.TX1));
                }
            var pr = Row(); pr.style.marginBottom = U(2);
            var pk = Lbl("Giá", F(11), Theme.TX3); pk.style.width = U(54); pk.style.flexShrink = 0; pr.Add(pk);
            if (d.Price != null)
            {
                var coin = Coin(shop, U(15)); coin.style.marginRight = U(3); pr.Add(coin);
                pr.Add(Lbl(AmtName(shop, d.Price.Value), F(11), Theme.BON, true));
            }
            else pr.Add(Lbl("Chưa bán", F(11), Theme.TX3, true));
            sc.Add(pr);
            // Mục Mua lại: giá Ngự Các mua lại một món lúc này
            if (SellOn(shop)) { double pct = g.BuybackPct; sc.Add(Line("Mua lại", $"{Fmt.Num(Shops.BuybackUnit(d.Id, pct))} linh thạch một món ({Fmt.Num(pct)}% giá)", Theme.OK)); }
            var horse = Mounts.Get(d.Id);
            if (horse != null)
            {
                bool have = g.HasMount(d.Id); sc.Add(Line("Đang có", have ? "Đã có" : "Chưa có", have ? Theme.TX1 : Theme.TX4));
                sc.Add(Line("Tốc chạy", "+" + GearUi.Pct(Mounts.SpeedOf(horse))));
                string ride = Mounts.UseWhy(horse, g.C.Sect, g.C.Lvl); if (ride != null) sc.Add(Line("Cưỡi", ride, Theme.NG));
            }
            else
            {
                double free = g.GoodsHave(d.Id, false), locked = g.GoodsHave(d.Id, true);
                sc.Add(Line("Đang có", Fmt.Num(free + locked), free + locked > 0 ? Theme.TX1 : Theme.TX4));
                sc.Add(Line("Khóa", Fmt.Num(locked), locked > 0 ? Theme.QHex(0) : Theme.TX4));
            }

            // Lời dẫn, ghi chú công dụng
            if (!string.IsNullOrEmpty(look.Desc))
            {
                var lore = Lbl(look.Desc, F(11), Theme.LORE); lore.style.marginTop = U(4); sc.Add(lore);
            }
            var note = Lbl(UseNote(g, d, out string ncol), F(11), ncol); note.style.marginTop = U(5); sc.Add(note);
            if (shop.Locks && horse == null) { var lk = Lbl(shop.Id == Shops.NGU_CAC_KHOA ? "Mua ở Ngự Các khóa thì món bị khóa." : "Mua ở " + shop.Name + " thì món bị khóa.", F(10), Theme.QHex(0)); lk.style.marginTop = U(3); sc.Add(lk); }
            box.Add(sc);
            return box;
        }

        VisualElement Line(string key, string v, string vcol = Theme.TX1)
        {
            var r = Row(); r.style.marginBottom = U(2); r.style.alignItems = Align.FlexStart;
            var kl = Lbl(key, F(11), Theme.TX3); kl.style.width = U(54); kl.style.flexShrink = 0; r.Add(kl);
            var vl = Lbl(v, F(11), vcol, true); vl.style.flexGrow = 1; vl.style.flexShrink = 1; vl.style.flexBasis = 0; r.Add(vl);
            return r;
        }

        /* =================== Đáy: số dư, tổng tiền, nút Giao dịch =================== */

        VisualElement Bottom(Game g, ShopDef shop, bool tall)
        {
            double bal = g.ShopBalance(shop.Id); var lines = Cart(shop, out double total);
            bool any = lines.Count > 0, shortOf = total > bal;
            // Lý do khác của lệnh mua (quầy NPC: đứng xa chủ quầy, chưa tới mốc danh vọng); thiếu tiền báo riêng ở dưới
            string why = any && !shortOf ? g.BuyGoodsWhy(shop.Id, lines) : null;
            // Lý do nút đang tắt, hoặc kết quả lần mua vừa rồi
            string msg, mcol;
            if (!string.IsNullOrEmpty(Msg)) { msg = Msg; mcol = Theme.NG; }
            else if (shortOf) { msg = $"Thiếu {AmtName(shop, total - bal)}."; mcol = Theme.NG; }
            else if (why != null) { msg = why; mcol = Theme.NG; }
            else if (!string.IsNullOrEmpty(Note)) { msg = Note; mcol = Theme.OK; }
            else if (!any) { msg = "Bấm dấu cộng ở món muốn mua để đặt số lượng."; mcol = Theme.TX4; }
            else { msg = ""; mcol = Theme.TX4; }

            var box = GearUi.El(); box.style.flexShrink = 0; box.style.marginTop = U(5); box.style.paddingTop = U(4);
            box.style.borderTopWidth = 1; box.style.borderTopColor = Theme.Col(Theme.LINE);
            var ml = Lbl(msg, F(11), mcol);
            if (tall) { ml.style.marginBottom = U(4); ml.style.minHeight = U(14); box.Add(ml); }

            var row = Row(); row.style.height = U(34);
            var c1 = Coin(shop, U(18)); c1.style.marginRight = U(4); row.Add(c1);
            var bl = Lbl("Số dư  ", F(11), Theme.TX3); bl.style.whiteSpace = WhiteSpace.NoWrap; bl.style.marginRight = U(5); row.Add(bl);
            var bv = Lbl(Fmt.Num(bal), F(13), shop.Locks ? "#7fc8d8" : "#9ff0ff", true); bv.style.whiteSpace = WhiteSpace.NoWrap; row.Add(bv);
            if (tall) { var fill = GearUi.El(); fill.style.flexGrow = 1; row.Add(fill); }
            else { ml.style.flexGrow = 1; ml.style.flexShrink = 1; ml.style.flexBasis = 0; ml.style.marginLeft = U(12); ml.style.marginRight = U(8); row.Add(ml); }
            var tl = Lbl("Tổng  ", F(11), Theme.TX3); tl.style.whiteSpace = WhiteSpace.NoWrap; row.Add(tl);
            var c2 = Coin(shop, U(18)); c2.style.marginRight = U(4); row.Add(c2);
            var tv = Lbl(Fmt.Num(total), F(14), shortOf ? Theme.NG : any ? Theme.BON : Theme.TX4, true); tv.style.whiteSpace = WhiteSpace.NoWrap; tv.style.marginRight = U(10); row.Add(tv);
            var buy = GearUi.BtnMain("Giao dịch", Act(() => Buy(g, shop)), F(13));
            buy.style.height = U(32); buy.style.minWidth = U(104); buy.style.marginRight = 0; buy.style.marginTop = buy.style.marginBottom = 0; buy.style.paddingTop = buy.style.paddingBottom = 0;
            GearUi.Disable(buy, any && !shortOf && why == null);
            row.Add(buy);
            box.Add(row);
            return box;
        }

        /// <summary>Mua cả giỏ của quầy đang mở một lượt; không đủ điều kiện thì không mua dòng nào và báo lý do</summary>
        void Buy(Game g, ShopDef shop)
        {
            var lines = Cart(shop, out double total);
            string why = g.BuyGoodsWhy(shop.Id, lines);
            if (why != null) { Fail(why); return; }
            if (!g.BuyGoods(shop.Id, lines)) { Fail("Chưa mua được lúc này."); return; }
            double n = 0; foreach (var ln in lines) n += ln.Value;
            qty[tab].Clear();
            Note = $"Đã mua {Fmt.Num(n)} món, hết {AmtName(shop, total)}." + (shop.Locks ? " Món mua ra bị khóa." : "");
        }

        /* =================== Mục Mua lại (Game.Buyback, Shops.BUYBACK_*) =================== */

        /// <summary>
        /// Mục Mua lại: lưới các món Ngự Các không khóa đang có trong hành trang (Game.BuybackList), mỗi ô đặt số lượng bán; cột chi tiết như mục
        /// mua kèm dòng giá mua lại; đáy bảng ghi phần trăm giá đang mua lại, đồng hồ tới lần đổi giá, tổng linh thạch nhận và nút Bán
        /// </summary>
        void RenderSell(Game g, ShopDef shop, bool sheet, bool tall)
        {
            var ids = g.BuybackList(); sellPct = g.BuybackPct;
            foreach (var id in new List<string>(sellQty.Keys)) { int mx = (int)g.GoodsHave(id, false); if (!ids.Contains(id) || mx <= 0) sellQty.Remove(id); else if (sellQty[id] > mx) sellQty[id] = mx; }
            int pages = Mathf.Max(1, (ids.Count + PER - 1) / PER); page[tab] = Mathf.Clamp(page[tab], 0, pages - 1);
            if (ids.Count > 0 && !ids.Contains(sel[tab])) sel[tab] = ids[Mathf.Min(ids.Count - 1, page[tab] * PER)];

            var root = GearUi.El(); root.style.flexDirection = FlexDirection.Column; root.style.alignItems = Align.Stretch;
            if (sheet) { root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; } else root.style.height = U(H);
            var detail = ids.Count > 0 ? Detail(g, shop, tall) : SellEmpty(tall);
            if (tall)
            {
                root.Add(TabBar(shop, true));
                root.Add(SellGrid(g, shop, ids, pages, true));
                root.Add(detail);
            }
            else
            {
                var main = GearUi.El(); main.style.flexDirection = FlexDirection.Row; main.style.alignItems = Align.Stretch;
                main.style.flexGrow = 1; main.style.flexShrink = 1; main.style.minHeight = 0;
                main.Add(TabBar(shop, false)); main.Add(detail); main.Add(SellGrid(g, shop, ids, pages, false));
                root.Add(main);
            }
            root.Add(SellBottom(g, shop, tall));
            Body.Add(root);
        }

        /// <summary>Cột chi tiết khi hành trang không có món nào bán được</summary>
        VisualElement SellEmpty(bool tall)
        {
            var box = GearUi.El(); box.style.flexShrink = 0; GearUi.Bg(box, Theme.BG0, 0.97f); GearUi.Bd(box, Theme.Col(Theme.LINE)); Radius(box, 3);
            box.style.paddingLeft = box.style.paddingRight = U(8); box.style.paddingTop = box.style.paddingBottom = U(8); box.style.justifyContent = Justify.Center;
            if (tall) { box.style.flexGrow = 1; box.style.flexShrink = 1; box.style.flexBasis = 0; box.style.marginTop = U(6); } else { box.style.width = U(214); box.style.marginRight = U(8); }
            var l = Lbl("Hành trang chưa có món Ngự Các nào không khóa để bán. Món mua ở Ngự Các khóa, món khóa nhận từ thưởng thì Ngự Các không mua lại.", F(11), Theme.TX3);
            l.style.whiteSpace = WhiteSpace.Normal; box.Add(l);
            return box;
        }

        /// <summary>Lưới ô bán của mục Mua lại: hàng mục, lưới 2 × 2, cột lật trang</summary>
        VisualElement SellGrid(Game g, ShopDef shop, List<string> ids, int pages, bool tall)
        {
            var col = GearUi.El(); col.style.flexDirection = FlexDirection.Column; col.style.alignItems = Align.Stretch; col.style.minHeight = 0;
            if (tall) { col.style.height = U(334); col.style.flexShrink = 0; } else { col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.flexBasis = 0; col.style.minWidth = 0; }
            col.Add(GroupBar(shop));
            var area = GearUi.El(); area.style.flexDirection = FlexDirection.Row; area.style.alignItems = Align.Stretch; area.style.minHeight = 0;
            area.style.flexGrow = 1; area.style.flexShrink = 1; area.style.flexBasis = 0; area.style.minWidth = 0;
            var grid = GearUi.El(); grid.style.flexGrow = 1; grid.style.flexShrink = 1; grid.style.flexBasis = 0; grid.style.minWidth = 0; grid.style.minHeight = 0;
            int from = page[tab] * PER;
            for (int r = 0; r < PER / COLS; r++)
            {
                var row = GearUi.El(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Stretch;
                row.style.flexGrow = 1; row.style.flexShrink = 1; row.style.flexBasis = 0; row.style.minHeight = 0;
                if (r > 0) row.style.marginTop = U(6);
                for (int x = 0; x < COLS; x++)
                {
                    int i = from + r * COLS + x;
                    var t = i < ids.Count ? SellTile(g, shop, ids[i]) : Blank();
                    if (x > 0) t.style.marginLeft = U(6);
                    row.Add(t);
                }
                grid.Add(row);
            }
            area.Add(grid); area.Add(Pager(pages)); col.Add(area);
            return col;
        }

        /// <summary>Một ô bán: tên màu phẩm chất, tranh, nút giảm tăng số lượng (tối đa số không khóa đang có), giá mua lại một món, thành tiền, số đang có</summary>
        VisualElement SellTile(Game g, ShopDef shop, string id)
        {
            var look = ItemLooks.Goods(id); var d = Shops.Good(shop, id); bool on = sel[tab] == id; int q = look.Quality;
            int n = sellQty.TryGetValue(id, out int v) ? v : 0, have = (int)g.GoodsHave(id, false); double unit = Shops.BuybackUnit(id, sellPct);
            var t = GearUi.El(); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0; t.style.minWidth = 0; t.style.overflow = Overflow.Hidden;
            GearUi.Bg(t, on ? Theme.BG3 : Theme.BG1, 0.92f); GearUi.Bd(t, on ? Theme.Col(Theme.Cur.Ac) : Theme.Col(Theme.LINE), 1); Radius(t, 3);
            var head = new Button(() => Pick(id)) { text = look.Name };
            head.style.fontSize = F(11); head.style.color = Theme.QCol(q, 1); UseDisp(head);
            head.style.height = U(22); head.style.flexShrink = 0; head.style.backgroundColor = Theme.QCol(q, 0.10f);
            head.style.marginLeft = head.style.marginRight = head.style.marginTop = head.style.marginBottom = 0;
            head.style.paddingLeft = head.style.paddingRight = U(4); head.style.paddingTop = head.style.paddingBottom = 0;
            head.style.borderLeftWidth = head.style.borderRightWidth = head.style.borderTopWidth = 0;
            head.style.borderBottomWidth = 1; head.style.borderBottomColor = Theme.QCol(q, 0.4f);
            head.style.unityTextAlign = TextAnchor.MiddleCenter; head.style.whiteSpace = WhiteSpace.NoWrap;
            head.style.overflow = Overflow.Hidden; head.style.textOverflow = TextOverflow.Ellipsis;
            t.Add(head);
            var body = Row(); body.style.flexGrow = 1; body.style.flexShrink = 1; body.style.minHeight = 0;
            body.style.paddingLeft = body.style.paddingRight = U(6); body.style.paddingTop = body.style.paddingBottom = U(4);
            body.Add(ArtCell(shop, d, look, U(72), true));
            var right = GearUi.El(); right.style.flexGrow = 1; right.style.flexShrink = 1; right.style.flexBasis = 0; right.style.minWidth = 0; right.style.marginLeft = U(6);
            var step = Row(); step.style.justifyContent = Justify.SpaceBetween; step.style.marginBottom = U(4);
            step.Add(StepBtn(false, n > 0, () => SellBump(g, id, -1)));
            step.Add(NumField(n, have, x => SellBump(g, id, x - (sellQty.TryGetValue(id, out int cv) ? cv : 0))));
            step.Add(StepBtn(true, n < have, () => SellBump(g, id, 1)));
            right.Add(step);
            right.Add(PriceRow("Mua lại", shop, unit, Theme.OK));
            right.Add(PriceRow("Nhận", shop, n * unit, n > 0 ? Theme.TX1 : Theme.TX4));
            var hv = Lbl("Có " + Fmt.Num(have), F(10), Theme.TX3); hv.style.whiteSpace = WhiteSpace.NoWrap; right.Add(hv);
            body.Add(right);
            t.Add(body);
            return t;
        }

        void SellBump(Game g, string id, int by)
        {
            int cur = sellQty.TryGetValue(id, out int v) ? v : 0, n = Mathf.Clamp(cur + by, 0, (int)g.GoodsHave(id, false));
            if (n > 0) sellQty[id] = n; else sellQty.Remove(id);
            sel[tab] = id; Msg = null; Note = null; Host.Refresh();
        }

        static string SellClockText(Game g) => $"Ngự Các đang mua lại {Fmt.Num(g.BuybackPct)}% giá linh thạch, {Fmt.Dur(g.BuybackLeft)} nữa đổi giá.";

        /// <summary>Đáy mục Mua lại: phần trăm giá và đồng hồ đổi giá (hay lời báo), số dư linh thạch, tổng linh thạch nhận, nút Bán</summary>
        VisualElement SellBottom(Game g, ShopDef shop, bool tall)
        {
            double total = 0, cnt = 0; foreach (var kv in sellQty) { total += kv.Value * Shops.BuybackUnit(kv.Key, sellPct); cnt += kv.Value; }
            var box = GearUi.El(); box.style.flexShrink = 0; box.style.marginTop = U(5); box.style.paddingTop = U(4);
            box.style.borderTopWidth = 1; box.style.borderTopColor = Theme.Col(Theme.LINE);
            bool msg = !string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note);
            var ml = Lbl(!string.IsNullOrEmpty(Msg) ? Msg : !string.IsNullOrEmpty(Note) ? Note : SellClockText(g), F(11), !string.IsNullOrEmpty(Msg) ? Theme.NG : !string.IsNullOrEmpty(Note) ? Theme.OK : Theme.BON);
            ml.style.whiteSpace = WhiteSpace.Normal; if (!msg) sellClock = ml;
            if (tall) { ml.style.marginBottom = U(4); ml.style.minHeight = U(14); box.Add(ml); }
            var row = Row(); row.style.height = U(34);
            var c1 = Coin(shop, U(18)); c1.style.marginRight = U(4); row.Add(c1);
            var bl = Lbl("Số dư  ", F(11), Theme.TX3); bl.style.whiteSpace = WhiteSpace.NoWrap; bl.style.marginRight = U(5); row.Add(bl);
            var bv = Lbl(Fmt.Num(g.ShopBalance(shop.Id)), F(13), "#9ff0ff", true); bv.style.whiteSpace = WhiteSpace.NoWrap; row.Add(bv);
            if (tall) { var fill = GearUi.El(); fill.style.flexGrow = 1; row.Add(fill); }
            else { ml.style.flexGrow = 1; ml.style.flexShrink = 1; ml.style.flexBasis = 0; ml.style.marginLeft = U(12); ml.style.marginRight = U(8); row.Add(ml); }
            var tl = Lbl("Nhận  ", F(11), Theme.TX3); tl.style.whiteSpace = WhiteSpace.NoWrap; row.Add(tl);
            var c2 = Coin(shop, U(18)); c2.style.marginRight = U(4); row.Add(c2);
            var tv = Lbl(Fmt.Num(total), F(14), cnt > 0 ? Theme.OK : Theme.TX4, true); tv.style.whiteSpace = WhiteSpace.NoWrap; tv.style.marginRight = U(10); row.Add(tv);
            var sell = GearUi.BtnMain("Bán", Act(() => SellAll(g)), F(13));
            sell.style.height = U(32); sell.style.minWidth = U(104); sell.style.marginRight = 0; sell.style.marginTop = sell.style.marginBottom = 0; sell.style.paddingTop = sell.style.paddingBottom = 0;
            GearUi.Disable(sell, cnt > 0);
            row.Add(sell);
            box.Add(row);
            return box;
        }

        /// <summary>Bán mọi dòng đã đặt ở giá mua lại lúc bấm (Game.Buyback); dòng nào không bán được thì báo lý do, các dòng khác vẫn bán</summary>
        void SellAll(Game g)
        {
            double got = 0, n = 0; string why = null;
            foreach (var kv in new List<KeyValuePair<string, int>>(sellQty))
            {
                var w = g.BuybackWhy(kv.Key, kv.Value); if (w != null) { why ??= w; continue; }
                double v = g.Buyback(kv.Key, kv.Value); if (v > 0) { got += v; n += kv.Value; }
            }
            sellQty.Clear();
            if (n <= 0) { Fail(why ?? "Chưa bán được lúc này."); return; }
            Note = $"Đã bán {Fmt.Num(n)} món, được {Fmt.Num(got)} linh thạch." + (why != null ? " Có món chưa bán được: " + why : "");
        }
    }
}
