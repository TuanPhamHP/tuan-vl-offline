using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Túi đồ dựng đúng cửa sổ Hành trang của JX2 (chủ dự án 23/12/2026, Jx2Bag): lưới 5 × 6, hàng nút trên, tiền vàng, bạc, đồng; cột ba
    /// tab túi dọc bên phải (30 ô mỗi túi, chủ dự án chốt 29/12/2026). Sức chứa 120 ô, 150 khi đã dùng món mở rộng (Chars.BagCap);
    /// trang bị, dược phẩm, món hàng đều nằm trong ô như JX2. Cạnh cửa sổ là cột thẻ (Side): bấm một món thì hai thẻ so sánh (đang mặc | đồ
    /// mới) kèm nút Mặc, Bán, Phân giải; bình thuốc, món hàng thì thẻ có nút Uống, Dùng, Khảm. Ô Tách và Bày bán của JX2 thành hai ấn
    /// Phân giải hàng loạt và Bán hàng loạt (BulkBar): chạm để chọn nhiều món (phủ tối, dấu tích) rồi làm một lần. Màn hình đủ rộng thì
    /// bảng Nhân vật mở kèm bên trái (PanelHost.SyncSide).
    /// Máy tính (chủ dự án 25/12/2026): Túi đồ sát lề phải, Nhân vật sát lề trái, đè lên HUD; cửa sổ Hành trang phóng to cho cao gần bằng
    /// bảng Nhân vật (PairH, DeskK); không còn cột thẻ mở sẵn, bấm một món thì thẻ hiện thành modal bên trái túi
    /// (AsideCard) có nút đóng (x). Dạng tờ giữ cột thẻ như cũ.
    /// </summary>
    public sealed class BagPanel : GearPanelBase
    {
        public override string Id => "bag";
        public override string Title => "Túi đồ";
        public override Key? Hotkey => Key.B;
        public override string Companion => "char";
        public override bool CompanionFirst => true;
        /// <summary>Tờ: tab Nhân vật | Túi đồ | Nga Mi (NgaMiPanel)</summary>
        public override string[] SheetGroup => NgaMiPanel.GROUP;
        public override bool Themed => true;
        public override bool SheetFill => true;
        public override bool Dense => true;
        public override bool Bare => true;
        public override bool Edges => true;
        public override bool AsideLeft => true;
        /// <summary>Điện thoại: Hành trang sát mép phải, cột thẻ chi tiết bên trái (chủ dự án 26/12/2026), như máy tính (Edges, AsideLeft)</summary>
        public override bool SheetRight => true;
        public override float FrameH => PairH(Host);
        /// <summary>Hệ số phóng cửa sổ JX2 nhỏ nhất và lớn nhất trên máy tính</summary>
        public const float DESK_K = 1.3f, DESK_K_MAX = 2f;
        /// <summary>Hệ số phóng cửa sổ JX2: máy tính DeskK; dạng tờ (đơn vị tờ 0,8 px CSS) 1,25</summary>
        float K => Sheet ? 1.25f : DeskK(Host);
        static int DeskRows(PanelHost host) => Jx2Bag.Rows(host.RoomH - 2, DESK_K);
        /// <summary>Chiều cao chung của Túi đồ và Nhân vật trên máy tính (đơn vị panel): theo chiều cao màn, như khi Hành trang còn kéo thêm hàng ô; 0 khi ở tờ</summary>
        public static float PairH(PanelHost host) => host == null || host.Sheet ? 0 : Jx2Bag.Height(DeskRows(host)) * DESK_K + 2;
        /// <summary>
        /// Máy tính: Hành trang chỉ còn lưới 30 ô của túi đang chọn (chủ dự án chốt 29/12/2026, tab túi thay cửa sổ Mở rộng), nên phóng cửa sổ
        /// cho cao vừa PairH, trong khoảng DESK_K tới DESK_K_MAX; ô và chữ to hơn trên màn cao
        /// </summary>
        static float DeskK(PanelHost host) => host == null ? DESK_K : UnityEngine.Mathf.Clamp((PairH(host) - 2) / Jx2Bag.H, DESK_K, DESK_K_MAX);
        const float GAP = 6;
        /// <summary>Cột thẻ bên phải (chỉ dạng tờ): hiện khi đang xem một món hoặc đang chọn hàng loạt; máy tính dùng modal (AsideCard)</summary>
        float SideW => Sheet && (Viewing || bulk != 0) ? S_CARD + 16 : 0;
        /// <summary>Cột thẻ một cột cuộn (thẻ đồ mới trên, đang mặc dưới, nút ghim đáy) thay vì hai thẻ cạnh nhau</summary>
        bool Narrow => Sheet;
        public override float Width => Jx2Bag.W * K + SideW + (Sheet ? GAP * 3 : 0);
        public override UnityEngine.Vector2 SheetBox => new UnityEngine.Vector2(Width, Jx2Bag.H * K + 8);
        /// <summary>Đang xem thẻ của một món đồ, một bình thuốc hoặc một món hàng: cột thẻ hiện ra (dạng tờ)</summary>
        bool Viewing => sel != null || potSel != null || goodsSel != null;

        const float CMP_W = 476, CUR_W = 196, NEW_W = 250, S_CARD = 250, S_ACT = 36;

        /// <summary>Chỉ cho công cụ chụp (DevShot): tự chọn món đầu túi để soi cột thẻ đồ</summary>
        public static bool DevPickFirst;
        /// <summary>Chỉ cho công cụ chụp: vào chế độ chọn hàng loạt này (1 bán, 2 phân giải) và chọn sẵn sáu món đầu túi</summary>
        public static int DevBulk;
        /// <summary>Chỉ cho công cụ chụp: tự chọn món hàng này trong dải món hàng để soi thẻ và nút Dùng</summary>
        public static string DevGoods;
        Item sel;
        /// <summary>Dược phẩm đang xem thẻ ("hp3"); chọn món đồ thì bỏ chọn dược phẩm và ngược lại</summary>
        string potSel;
        /// <summary>Món hàng cửa hàng linh thạch đang xem thẻ (id trong Shops.HELD); mỗi lúc chỉ xem một trong ba loại</summary>
        string goodsSel;
        /// <summary>Số món định dùng một lần ở thẻ món hàng (UseRow); chọn món khác thì về 1</summary>
        int useN = 1;
        /// <summary>Chọn hàng loạt (chủ dự án 22/12/2026): 0 tắt, 1 bán nhanh, 2 phân giải nhanh; các món đang chọn</summary>
        int bulk;
        readonly HashSet<Item> picked = new HashSet<Item>();

        /* Dấu tam giác xanh (mạnh hơn đồ đang mặc) cần PowerWith, mỗi lần một lượt CalcStats. g.Rev đổi rất thường khi auto chạy,
           nên giữ kết quả theo từng món và chỉ tính lại khi thứ ảnh hưởng tới lực chiến đổi (cấp, phái, tiềm năng, võ công, đồ đang mặc). */
        readonly Dictionary<Item, bool> better = new Dictionary<Item, bool>();
        long betterSig;
        double powerNow;

        static long Sig(LacKiem.Sim.Char c)
        {
            unchecked
            {
                long h = (long)c.Lvl * 1000003 + (long)c.Rebirth * 7919 + (c.Sect?.GetHashCode() ?? 0);
                foreach (var kv in c.Attr) h = h * 31 + (long)kv.Value;
                if (c.Skills != null) foreach (var kv in c.Skills) h = h * 31 + kv.Key.GetHashCode() * 17 + (long)kv.Value;
                foreach (var k in Items.SLOTS)
                {
                    var it = c.Equip[k];
                    h = h * 31 + (it == null ? 0 : RuntimeHelpers.GetHashCode(it) * 13 + (long)it.Plus * 3 + (it.Dur > 0 ? 1 : 0));
                }
                return h;
            }
        }

        bool IsBetter(LacKiem.Sim.Char c, Item it)
        {
            if (better.TryGetValue(it, out var b)) return b;
            b = Chars.PowerWith(c, it) > powerNow; better[it] = b; return b;
        }

        void SyncBetter(LacKiem.Sim.Char c)
        {
            long s = Sig(c);
            if (s != betterSig || better.Count > c.Bag.Count + 16) { better.Clear(); betterSig = s; powerNow = Chars.CharPower(c); }
        }

        public override void OnOpen(Game g) { base.OnOpen(g); bulk = 0; picked.Clear(); }

        /* ---- Chọn hàng loạt: bán nhanh, phân giải nhanh ---- */

        /// <summary>
        /// Ô một món trong lưới: bình thường bấm là xem thẻ; đang chọn hàng loạt thì bấm là chọn hoặc bỏ chọn. Ô được chọn phủ lớp tối
        /// kèm ấn tích giữa ô (chủ dự án 23/12/2026); ô chưa chọn để nguyên.
        /// </summary>
        Button BagCell(Game g, Item it, float size)
        {
            var c = g.C; var x = it;
            if (bulk == 0)
            {
                var cell = GearUi.Cell(g, it, it == sel, IsBetter(c, it), () => { sel = sel == x ? null : x; potSel = null; goodsSel = null; Msg = null; Note = null; Host.Refresh(); }, size);
                // Máy tính: kéo trang bị thả vào hàng ô phím tắt dưới khung chat là gán (bấm ô là mặc, tháo)
                DragToBar(cell, OVatPham.EquipKey(it.Id));
                return cell;
            }
            var b = GearUi.Cell(g, it, false, IsBetter(c, it), () => { if (!picked.Remove(x)) picked.Add(x); Msg = null; Note = null; Host.Refresh(); }, size);
            if (picked.Contains(it))
            {
                var cloak = new VisualElement { pickingMode = PickingMode.Ignore }; cloak.style.position = Position.Absolute;
                cloak.style.left = cloak.style.top = cloak.style.right = cloak.style.bottom = 0;
                cloak.style.backgroundColor = new UnityEngine.Color(0, 0, 0, 0.62f); Radius(cloak, 3);
                cloak.style.alignItems = Align.Center; cloak.style.justifyContent = Justify.Center;
                cloak.Add(UiIcons.Seal("xac_nhan", size * 0.56f)); b.Add(cloak);
            }
            return b;
        }

        void Bulk(int mode) { bulk = mode; picked.Clear(); sel = null; potSel = null; goodsSel = null; Msg = null; Note = null; Host.Refresh(); }

        /// <summary>Các món đang chọn theo thứ tự trong túi (món đã rời túi thì bỏ)</summary>
        List<Item> Picked(LacKiem.Sim.Char c) { var r = new List<Item>(); foreach (var it in c.Bag) if (picked.Contains(it)) r.Add(it); return r; }

        /// <summary>Chọn hết trang bị trong hành trang, trừ món mạnh hơn đồ đang mặc (tam giác xanh) và món đã cường hóa</summary>
        void PickAll(Game g)
        {
            var c = g.C;
            foreach (var it in c.Bag) if (Items.PlusOf(it) <= 0 && !KimXa.Is(it) && !VanSuc.Is(it) && !ThoiTrang.Is(it) && !IsBetter(c, it)) picked.Add(it);
        }

        /// <summary>Bán hoặc phân giải mọi món đang chọn bằng lệnh Game.Sell, Game.Dismantle từng món</summary>
        void BulkGo(Game g)
        {
            int n = 0; double got = 0;
            foreach (var it in Picked(g.C))
            {
                double v = bulk == 1 ? Items.SellPrice(it) : Items.IronYield(it);
                if (bulk == 1 ? g.Sell(it) : g.Dismantle(it)) { n++; got += v; }
            }
            if (n == 0) Fail(bulk == 1 ? "Không bán được món nào." : "Không phân giải được món nào.");
            else Note = bulk == 1 ? $"Đã bán {Fmt.Num(n)} món, được {Fmt.Money(got)}." : $"Đã phân giải {Fmt.Num(n)} món, được {Fmt.Num(got)} tinh thiết.";
            picked.Clear(); bulk = 0; Host.Refresh();
        }

        /// <summary>Dòng tổng của chế độ chọn hàng loạt</summary>
        string BulkLine(Game g)
        {
            var list = Picked(g.C); double sum = 0; foreach (var it in list) sum += bulk == 1 ? Items.SellPrice(it) : Items.IronYield(it);
            return bulk == 1 ? $"Đã chọn {Fmt.Num(list.Count)} món, bán được {Fmt.Money(sum)}" : $"Đã chọn {Fmt.Num(list.Count)} món, phân giải được {Fmt.Num(sum)} tinh thiết";
        }

        /// <summary>Hàng ô icon lúc chọn hàng loạt: Chọn hết, Bỏ chọn, nút làm (Bán n món, Phân giải n món), Thôi</summary>
        VisualElement BulkBar(Game g, float size)
        {
            var c = g.C; var r = Row(true); r.style.alignItems = Align.FlexStart; r.style.justifyContent = Justify.FlexEnd;
            int n = Picked(c).Count;
            r.Add(UiIcons.Tile("chon_het", "Chọn hết", () => { PickAll(g); Host.Refresh(); }, size, "Chọn mọi trang bị, trừ món mạnh hơn đồ đang mặc (tam giác xanh) và món đã cường hóa"));
            r.Add(UiIcons.Tile("bo_chon", "Bỏ chọn", () => { picked.Clear(); Host.Refresh(); }, size));
            r.Add(GearUi.Disable(UiIcons.Tile(bulk == 1 ? "ban" : "phan_giai", (bulk == 1 ? "Bán " : "Phân giải ") + Fmt.Num(n) + " món", () => BulkGo(g), size, BulkLine(g)), n > 0));
            r.Add(UiIcons.Tile("dong", "Thôi", () => Bulk(0), size));
            return r;
        }

        void PickPot(string k, int t)
        {
            string id = k + t; potSel = potSel == id ? null : id; sel = null; goodsSel = null; obPick = false; obQuick = false; Msg = null; Note = null; Host.Refresh();
        }

        /// <summary>Chuột phải lên ô yếu quyết: khảm ngay vào cuốn đang mang như JX2 (điện thoại dùng nút Khảm trên thẻ)</summary>
        void JueRight(Game g, string id)
        {
            int j = Jx2Books.JueOfKey(id); if (j <= 0) return;
            string why = g.JueWhy(j);
            if (why != null || !g.JueInsert(j)) Fail(why ?? "Chưa khảm được lúc này.");
            else Note = $"Đã khảm {Jx2Books.Jue(j).Name}. Xem ở tab Mật tịch của bảng Võ công.";
            Host.Refresh();
        }

        void PickGoods(string id)
        {
            goodsSel = goodsSel == id ? null : id; useN = 1; sel = null; potSel = null; obPick = false; obQuick = false; Msg = null; Note = null; Host.Refresh();
        }

        /// <summary>
        /// Hàng chọn số dùng (chủ dự án 26/12/2026: "khi dùng nên cho chọn số dùng, và có nút tất cả"): hàng trên bớt, thêm 10 hay 1; hàng dưới
        /// Tất cả cạnh nút dùng gọi use(n). Có dưới hai món thì chỉ có nút dùng. Chữ trên nút không xuống dòng và nút không co dưới cỡ chữ: cầm dọc
        /// thẻ hẹp, sáu nút chung một hàng từng bị ép tới mức chữ dựng dọc từng ký tự (27/12/2026)
        /// </summary>
        VisualElement UseRow(double have, string label, System.Action<int> use)
        {
            int max = (int)System.Math.Max(1, System.Math.Floor(have)); useN = System.Math.Max(1, System.Math.Min(useN, max));
            var box = new VisualElement();
            Button Keep(Button b) { var t = b.Q<Label>("txt"); if (t != null) t.style.whiteSpace = WhiteSpace.NoWrap; b.style.whiteSpace = WhiteSpace.NoWrap; b.style.flexShrink = 0; return b; }
            var use1 = Keep(Btn(max >= 2 ? label + " " + Fmt.Num(useN) : label, Act(() => use(useN)), "#2d3a22", 14));
            if (max < 2) { box.Add(use1); return box; }
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.alignItems = Align.Center; row.style.justifyContent = Justify.Center; row.style.marginBottom = 2;
            Button Step(string t, int d) { var b = Keep(Btn(t, () => { useN = System.Math.Max(1, System.Math.Min(max, useN + d)); Msg = null; Note = null; Host.Refresh(); }, "#24201a", 13)); b.style.flexGrow = 1; return b; }
            row.Add(Step("−10", -10)); row.Add(Step("−", -1));
            var n = Lbl(Fmt.Num(useN), 15, Theme.TX1, true); n.style.minWidth = 44; n.style.flexShrink = 0; n.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; row.Add(n);
            row.Add(Step("+", 1)); row.Add(Step("+10", 10));
            box.Add(row);
            var row2 = new VisualElement(); row2.style.flexDirection = FlexDirection.Row; row2.style.alignItems = Align.Center;
            var all = Keep(Btn("Tất cả", () => { useN = max; Msg = null; Note = null; Host.Refresh(); }, "#3a3222", 13)); all.style.flexGrow = 1; row2.Add(all);
            use1.style.flexGrow = 2; row2.Add(use1);
            box.Add(row2);
            return box;
        }

        /// <summary>
        /// Thẻ của món hàng đang chọn. Món dùng được có hàng chọn số rồi nút "Dùng" gọi Game.UseGoods từng món tới đủ số hay tới khi không
        /// dùng được nữa; hai món đan ủy thác cộng 8 giờ mỗi viên vào quỹ thời gian ủy thác. Món khác chỉ có dòng công dụng trên thẻ.
        /// </summary>
        VisualElement GoodsCard(Game g, float w)
        {
            string id = goodsSel; Button use = null;
            // Linh thạch (Khảm): thẻ viên liệt kê trang bị linh khí khảm được (chuột phải để khảm của JX2); Tụ Linh Đỉnh: ba thẻ con Lượt, Bỏ vào đỉnh, Đổi chỉ định
            if (BatQuai.IsStone(id)) return GearUi.GoodsCard(g, id, w, BqStoneBox(g, id));
            if (id == BatQuai.DINH) return GearUi.GoodsCard(g, id, w, BqDinhBox(g));
            // Túi Linh thạch tự chọn: chọn vị trí, Âm Dương rồi thuộc tính, nút Lấy mở túi (Game.BqTcOpen)
            if (BatQuai.TcLv(id) > 0) return GearUi.GoodsCard(g, id, w, BqTcBox(g, id));
            // Túi Linh thạch tự chọn cấp 8: vị trí, linh khí 50–80, rồi mọi thuộc tính của cả bốn vị trí, nút Lấy (Game.BqTc8Open)
            if (id == BatQuai.TC8) return GearUi.GoodsCard(g, id, w, BqTc8Box(g));
            // Tu Luyện Châu: chọn phái, nhánh rồi nút Chuyển phái (Game.CpChange)
            if (id == ChuyenPhai.TLC) return GearUi.GoodsCard(g, id, w, CpBox(g));
            // Túi Uẩn Linh tự chọn: chọn nón, áo hay quần rồi uẩn linh, nút Lấy cất vào ngăn Uẩn Linh của Tủ áo (Game.TtUlTcOpen)
            if (ThoiTrang.UlTcLv(id) > 0) return GearUi.GoodsCard(g, id, w, UlTcBox(g, id));
            if (id == BatQuai.BAO_DIEN) return GearUi.GoodsCard(g, id, w, BqBookBox(g));
            // Túi: "Dùng" mở một túi, "Mở hết" khi có từ hai túi cùng loại; kết quả hiện ở màn mở túi (PouchOpen)
            if (Pouches.IsPouch(id))
            {
                void Open(bool all)
                {
                    string why = g.OpenPouchWhy(id); if (why != null) { Fail(why); Host.Refresh(); return; }
                    PouchOpen.Show(Body, g, id, all);
                }
                var one = Btn("Dùng", () => Open(false), "#2d3a22", 14);
                return g.PouchHave(id) >= 2 ? GearUi.GoodsCard(g, id, w, one, Btn("Mở hết", () => Open(true), "#3a3222", 14)) : GearUi.GoodsCard(g, id, w, one);
            }
            // Hạt giống: "Trồng" ở chỗ đang đứng (Game.Plant); kèm số cây còn trồng được hôm nay
            if (Plants.IsSeed(id))
            {
                var pd = Plants.OfSeed(id);
                var plant = Btn($"Trồng (còn {Fmt.Num(g.PlantLeft(pd.Id))}/{Fmt.Num(pd.DayCap)} hôm nay)", Act(() =>
                {
                    string why = g.PlantWhy(pd.Id);
                    if (why != null || !g.Plant(pd.Id)) { Fail(why ?? "Chưa trồng được lúc này."); return; }
                    Note = $"Đã gieo {ItemLooks.Goods(id).Name}. Đóng bảng để xem cây; chín thì lại gần và bấm Thu hoạch.";
                }), "#2d3a22", 14);
                return GearUi.GoodsCard(g, id, w, plant);
            }
            // Thương Hải Châu chưa giám định, Bột Trân Châu: mở bảng châu ở tab Giám định (đặt sẵn viên đó) hay Tôi Luyện
            if (ThuongHai.Look(id) != null)
                return GearUi.GoodsCard(g, id, w, Btn(id == ThuongHai.DUST ? "Tôi Luyện" : "Giám định", () => { PearlPanel.Want(id); Host.Open("pearl"); }, "#2d3a5a", 14));
            // Yếu quyết JX2: "Khảm" vào trang trống đầu tiên của cuốn đang mang (Game.JueInsert); chuột phải ở tab Mật tịch cũng khảm
            int jue = Jx2Books.JueOfKey(id);
            if (jue > 0)
                return GearUi.GoodsCard(g, id, w, Btn("Khảm", Act(() =>
                {
                    string why = g.JueWhy(jue);
                    if (why != null || !g.JueInsert(jue)) { Fail(why ?? "Chưa khảm được lúc này."); return; }
                    Note = $"Đã khảm {Jx2Books.Jue(jue).Name}. Xem ở tab Mật tịch của bảng Võ công.";
                }), "#5a3a18", 14));
            // Phối Phương Trang Sức Hào Hiệp (Game.HhCraft, docs/thiet-ke/the-luc-ba-phe.md mục 5): ghép Hào Hiệp Giới hay Bội ngay ở Túi đồ như server
            // (dùng phối phương mở giao diện ghép, không cần NPC)
            if (id == BaPhe.PHOI_PHUONG)
            {
                Button Craft(int k) => Btn("Ghép " + HaoHiep.OUT_NAME[k], Act(() =>
                {
                    string why = g.HhCraftWhy(k); var made = why == null ? g.HhCraft(k) : null;
                    if (made == null) { Fail(why ?? "Chưa ghép được lúc này."); return; }
                    Note = $"Đã ghép {Items.ItemName(made)}.";
                }), "#5a3a18", 14);
                return GearUi.GoodsCard(g, id, w, Craft(0), Craft(1));
            }
            // Tủ áo Thiên Biến Tiếu (docs/thiet-ke/thoi-trang.md mục 6): "Mở" bảng Tủ áo, không mất tủ
            if (id == ThoiTrang.BOX)
                return GearUi.GoodsCard(g, id, w, Btn("Mở", () => Host.Open(ThoiTrang.PANEL), "#2d3a22", 14));
            // Phiếu Đổi Ngoại Trang: "Mở" thẻ Phong Hoa của Tủ áo (docs/thiet-ke/thoi-trang.md mục 15.8)
            if (id == PhongHoa.PHIEU)
                return GearUi.GoodsCard(g, id, w, Btn("Mở", () => { TuAoPanel.Want = TuAoPanel.T_PH; Host.Open(ThoiTrang.PANEL); }, "#2d3a22", 14));
            // Vật liệu uẩn linh (Cổ Linh Ngọc, Khắc bản, Thiên Huyễn Khắc Bản, Tinh Hoa Uẩn Linh): "Mở" thẻ Uẩn Linh của Tủ áo ở tiệm dùng vật liệu đó
            if (ThoiTrang.IsUlMat(id))
                return GearUi.GoodsCard(g, id, w, Btn("Mở", () => { var sl = TuAoPanel.SecOf(id); TuAoPanel.Want = TuAoPanel.T_UL; TuAoPanel.WantSec = sl.Sec; TuAoPanel.WantLv = sl.Lv; Host.Open(ThoiTrang.PANEL); }, "#2d3a22", 14));
            // Nguyên liệu 1, 2, 3 của Sự kiện tháng (chủ dự án chốt 31/12/2026): chọn số rồi bán cho tiệm (Game.SellGoods, SuKienThang.MAT_SELL mỗi cái),
            // thay nút Dùng vốn chỉ báo mang tới Liên Chi; đổi bánh vẫn ở Liên Chi
            if (SuKienThang.IsMat(id))
                return GearUi.GoodsCard(g, id, w, UseRow(g.GoodsHave(id, false) + g.GoodsHave(id, true), "Bán", n =>
                {
                    double v = g.SellGoodsValue(id, n); string why = g.SellGoodsWhy(id, n);
                    if (why != null || !g.SellGoods(id, n)) { Fail(why ?? "Chưa bán được lúc này."); return; }
                    Note = $"Đã bán {Fmt.Num(n)} {ItemLooks.Goods(id).Name}, được {Fmt.Money(v)}.";
                }));
            // Khắc bản Linh Hoạt, Hoàn Mỹ (Văn Sức vòng E1): "Dùng" mở bảng Văn Sức ở thẻ Mở khắc bản, chọn sẵn khắc bản này để chọn bộ, hệ, từng dòng
            if (VanSuc.Choosable(VanSuc.PlateOf(id)))
                return GearUi.GoodsCard(g, id, w, Btn("Dùng", () => { VanSucPanel.Want(id); Host.Open(VanSuc.PANEL); }, "#2d3a22", 14));
            // Món thưởng boss thế giới, thức ăn Cổ Mẫu rơi từ Lan Hoa chưa có công dụng (Data/WorldBoss.GOODS, LanHoa.SELL): bán cho tiệm một món hay cả chồng (Game.SellGoods)
            if (WorldBoss.GOODS[id] != null || LanHoa.SELL[id] > 0 || LatVat.SELL[id] > 0)
            {
                double have = g.GoodsHave(id, false) + g.GoodsHave(id, true);
                Button Sell(double n, string label) => Btn(label, Act(() =>
                {
                    double v = g.SellGoodsValue(id, n); string why = g.SellGoodsWhy(id, n);
                    if (why != null || !g.SellGoods(id, n)) { Fail(why ?? "Chưa bán được lúc này."); return; }
                    Note = $"Đã bán, được {Fmt.Money(v)}.";
                }), "#3a3222", 14);
                return have >= 2 ? GearUi.GoodsCard(g, id, w, Sell(1, $"Bán ({Fmt.Money(g.SellGoodsValue(id, 1))})"), Sell(have, "Bán hết"))
                    : GearUi.GoodsCard(g, id, w, Sell(1, $"Bán ({Fmt.Money(g.SellGoodsValue(id, 1))})"));
            }
            // Hộp vũ khí cấp 76 chưa giám định (Game.Kf, noactivable_*.lua): ba mức trả bằng vật liệu, ba cách trả thay; mức kỹ, cao cấp có thể hỏng
            if (WeaponKf.Box(id) != null)
            {
                var kf = new VisualElement(); kf.style.flexDirection = FlexDirection.Row; kf.style.flexWrap = Wrap.Wrap;
                var cost = Lbl("Thường: " + Game.KfCostText(0, false) + ". Kỹ (hỏng 10%): " + Game.KfCostText(1, false) + ". Cao cấp (hỏng 15%): " + Game.KfCostText(2, false)
                    + ". Trả thay: " + Game.KfCostText(0, true) + ", " + Game.KfCostText(1, true) + ", " + Game.KfCostText(2, true) + ".", 11, "#cdbfa6");
                cost.style.whiteSpace = WhiteSpace.Normal; cost.style.width = Length.Percent(100); cost.style.marginBottom = 4; kf.Add(cost);
                for (int t = 0; t < 3; t++)
                    for (int a = 0; a < 2; a++)
                    {
                        int tier = t; bool alt = a == 1;
                        string label = alt ? Fmt.Num(WeaponKf.ALT_N[tier]) + (tier < 2 ? " Bàn Long" : " Tẩy Tủy") : tier == 0 ? "Thường" : tier == 1 ? "Kỹ" : "Cao cấp";
                        var b = Btn(label, Act(() =>
                        {
                            string why = g.KfWhy(id, tier, alt); if (why != null) { Fail(why); return; }
                            var wpn = g.Kf(id, tier, alt);
                            if (wpn == null) Fail("Vì kỹ xảo khai phong đã dùng không phù hợp dẫn đến vũ khí bị tổn hại.");
                            else Note = $"Kích hoạt thành công {Items.ItemName(wpn)}, {Fmt.Num(wpn.Affix?.Count ?? 0)} hiệu ứng.";
                        }), alt ? "#2d3a5a" : "#5a3a18", 13);
                        b.style.width = Length.Percent(31); b.style.marginTop = 3; kf.Add(b);
                    }
                return GearUi.GoodsCard(g, id, w, kf);
            }
            // Tẩy Tủy đơn (xisuidan.lua): chọn một tiềm năng tự phân (năm tiềm năng JX2 và Khí Hải, Ý Chí, Linh Thức, Thân Ảnh), trả 5 điểm đã cộng về điểm chưa cộng
            if (id == WeaponKf.TAY_TUY)
            {
                var tt = new VisualElement(); tt.style.flexDirection = FlexDirection.Row; tt.style.flexWrap = Wrap.Wrap;
                foreach (var k in Attrs.ATTR_IDS) if (Attrs.Allocatable(k))
                {
                    string key = k; var b = Btn(Attrs.ATTRS[k].Name, Act(() =>
                    {
                        string why = g.TayTuyWhy(key); if (why != null || !g.TayTuy(key)) { Fail(why ?? "Chưa dùng được lúc này."); return; }
                        Note = $"Đã trả lại điểm {Attrs.ATTRS[key].Name}, cộng lại ở bảng Nhân vật.";
                    }), "#2d3a22", 13);
                    b.style.width = Length.Percent(31); b.style.marginTop = 3; tt.Add(b);
                }
                return GearUi.GoodsCard(g, id, w, tt);
            }
            // Tẩy Tủy linh đơn (xisuilingdan.lua): chọn một tiềm năng tự phân (năm tiềm năng JX2 và Khí Hải, Ý Chí, Linh Thức, Thân Ảnh), trả toàn bộ điểm đã cộng về điểm chưa cộng
            if (id == MonPhoBan.TAY_TUY_LINH)
            {
                var tt = new VisualElement(); tt.style.flexDirection = FlexDirection.Row; tt.style.flexWrap = Wrap.Wrap;
                foreach (var k in Attrs.ATTR_IDS) if (Attrs.Allocatable(k))
                {
                    string key = k; var b = Btn(Attrs.ATTRS[k].Name, Act(() =>
                    {
                        string why = g.TayTuyLinhWhy(key); if (why != null || !g.TayTuyLinh(key)) { Fail(why ?? "Chưa dùng được lúc này."); return; }
                        Note = $"Đã khôi phục {Attrs.ATTRS[key].Name}, cộng lại ở bảng Nhân vật.";
                    }), "#2d3a22", 13);
                    b.style.width = Length.Percent(31); b.style.marginTop = 3; tt.Add(b);
                }
                return GearUi.GoodsCard(g, id, w, tt);
            }
            // Mảnh Thiên Cang (tiangangsuipian.lua): dùng một mảnh đổi kinh nghiệm, hay ghép 999 mảnh thành Thiên Cang Lệnh
            if (id == MonPhoBan.MANH_THIEN_CANG)
            {
                var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap;
                var bx = Btn("Đổi kinh nghiệm", Act(() => { var why = g.UseGoodsWhy(id); if (why != null || !g.UseGoods(id)) Fail(why ?? "Chưa dùng được lúc này."); }), "#2d3a22", 13);
                var bg = Btn($"Ghép {Fmt.Num(MonPhoBan.THIEN_CANG_GHEP)}", Act(() => { var why = g.GhepManhWhy(id); if (why != null || !g.GhepManh(id)) Fail(why ?? "Chưa ghép được."); }), "#5a3a18", 13);
                bx.style.width = Length.Percent(48); bg.style.width = Length.Percent(48); bx.style.marginTop = bg.style.marginTop = 3; row.Add(bx); row.Add(bg);
                return GearUi.GoodsCard(g, id, w, row);
            }
            // Lương Sơn Mật Bảo Rương (Game.HoangKim.cs, lsmibox.lua): "Mở N" mỗi rương tốn một Chìa khóa vàng Lương Sơn; "Đổi chìa khóa" lấy 100 rương
            // cộng 50 vàng đổi một chìa như Đại Sứ hoạt động của server (game chưa có NPC này)
            if (id == HoangKim.MBR)
            {
                double keys = g.GoodsHave(HoangKim.KEY, false) + g.GoodsHave(HoangKim.KEY, true), have = g.GoodsHave(id, false) + g.GoodsHave(id, true);
                var box = UseRow(System.Math.Max(1, System.Math.Min(have, keys)), "Mở", n =>
                {
                    int done = (int)g.UseGoodsN(id, n); string why = done < n ? g.UseGoodsWhy(id) : null;
                    if (done == 0) { Fail(why ?? "Chưa mở được lúc này."); return; }
                    Note = $"Đã mở {Fmt.Num(done)} {ItemLooks.Goods(id).Name}; vật phẩm nhận được ghi ở nhật ký." + (why != null ? " " + why : "");
                });
                var bk = Btn($"Đổi chìa khóa ({Fmt.Num(HoangKim.KEY_MBR)} rương, {Fmt.Num(HoangKim.KEY_VANG)} vàng)", Act(() =>
                {
                    string why = g.HkKeyWhy(); if (why != null || !g.HkKeyBuy()) { Fail(why ?? "Chưa đổi được lúc này."); return; }
                    Note = "Đã đổi 1 Chìa khóa vàng Lương Sơn.";
                }), "#5a3a18", 13);
                bk.style.marginTop = 3; box.Add(bk);
                return GearUi.GoodsCard(g, id, w, box);
            }
            // Túi Quà Võ Lâm (Game.TuiQua.cs): chọn số túi (tới TuiQua.OPEN_ALL mỗi lần) rồi mở; kết quả ghi ở dòng báo và nhật ký
            if (id == TuiQua.ID)
                return GearUi.GoodsCard(g, id, w, UseRow(System.Math.Min(g.TqHave(), TuiQua.OPEN_ALL), "Mở", n =>
                {
                    string why = g.TqOpenWhy(); string got = why == null ? g.TqOpen(n) : null;
                    if (got == null) { Fail(why ?? g.TqOpenWhy() ?? "Chưa mở được lúc này."); return; }
                    Note = got + $" Hôm nay đã nhận {Fmt.Num(g.TqToday())}/{Fmt.Num(g.TqLimit())} túi từ hoạt động.";
                }));
            // Ma Đao Thạch (item_knife_stone.lua): thẻ đá là giao diện mài, liệt kê vũ khí mài được bằng loại đá này, nút Mài gọi Game.Knife
            if (MonPhoBan.MdtLv(id) > 0) return GearUi.GoodsCard(g, id, w, KnifeBox(g, id));
            // Cổ Kim Thạch, Điểm Tinh Ngọc-Nhỏ (Game.MonDe.cs): thẻ đá liệt kê Văn Sức nâng thẳng được, nút Dùng gọi Game.VsAdvance
            if (MonDe.AdvanceTo(id) > 0) return GearUi.GoodsCard(g, id, w, VsAdvanceBox(g, id));
            // Võ Lâm Bảo Điển (Game.MonDe.cs): hai lựa chọn đổi mật tịch của wulinbaodian.lua, nút Đổi gọi Game.BdTrade
            if (id == MonDe.BAO_DIEN) return GearUi.GoodsCard(g, id, w, BaoDienBox(g));
            if (Shops.Usable(id))
            {
                // Món dùng một lần là xong (mở trang hành trang, mở cửa hàng đổi, gọi boss, ghép mảnh theo bộ) thì không chọn số
                bool once = id == Shops.BAG_EXT_ITEM || id == TrangBiBo.CO_LINH || id == TrangBiBo.KIM || id == TrangBiBo.MA_TINH || id == VanSuc.HUAN_CHUONG || id == ThaiNhatThap.HHLJ || id == MonPhoBan.MANH_THIEN_MON || MonPhoBan.KxSet(id) != null || LatVat.Once(id);

                double have = once ? 1 : g.GoodsHave(id, false) + g.GoodsHave(id, true);
                var row = UseRow(have, "Dùng", n =>
                {
                    // Game.UseGoodsN: Hộp Hên Xui, bánh Sự kiện tháng, túi đá quý gộp kết quả một dòng (SktLastText, GemLastText)
                    int done = (int)g.UseGoodsN(id, n); string why = done < n ? g.UseGoodsWhy(id) : null;
                    if (done == 0) { Fail(why ?? "Chưa dùng được lúc này."); return; }
                    string name = ItemLooks.Goods(id).Name, more = done < n ? $" Dừng ở {Fmt.Num(done)}/{Fmt.Num(n)}: {why ?? "không dùng được nữa."}" : "";
                    if (SuKienThang.IsGoods(id) && g.SktLastText != null) { Note = g.SktLastText + more; return; }
                    if (Gem.PouchLv(id) > 0 && g.GemLastText != null) { Note = g.GemLastText + more; return; }
                    // Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, chìa khóa: câu kết quả gộp của lõi (Game.NgoiSao.cs)
                    if (NgoiSao.IsGoods(id) && g.NsLastText != null) { Note = g.NsLastText + more; return; }
                    // Tam Thanh Hoàn, Lục Thần Hoàn: phút còn lại của các quỹ (Game.UyThac.cs)
                    if (UyThac.IsGoods(id)) { Note = g.UtNote(id, done) + more; return; }
                    // Thần Nông Đơn: nguyên khí vào ví Tiểu Thế Giới (Game.UseGoods)
                    if (id == SuGia.THAN_NONG) { Note = $"Đã dùng {Fmt.Num(done)} {name}, nhận {Fmt.Num(done * SuGia.THAN_NONG_NK)} nguyên khí Tiểu Thế Giới." + more; return; }
                    if (id == Shops.BAG_EXT_ITEM) { Note = $"Đã mở trang hành trang mở rộng thứ hai: hành trang có {Fmt.Num(Chars.BagCap(g.C))} ô."; Jx2Bag.Tab = 2; return; }
                    if (Jx2Books.Usable(id)) { Note = (id == Jx2Books.K_TU_CHAN ? $"Tu vi {Fmt.Num(g.C.TuVi)} / {Fmt.Num(g.TuViMax)}." : "Tọa thiền ở tab Mật tịch của bảng Võ công để hưởng Nhân sâm.") + more; return; }
                    // Chỉ hai viên đan ủy thác mới báo quỹ thời gian ủy thác (trước đây món nào cũng báo, chủ dự án thấy ở Hộp Hên Xui 26/12/2026)
                    if (id == Economy.PILL || id == Economy.PILL_DAI)
                    {
                        double left = g.OfflineLeft(out double dai);
                        Note = $"Đã dùng {Fmt.Num(done)} {name}. Thời gian ủy thác còn {Fmt.Dur(left)}" + (dai >= 1 ? $", trong đó Đại Bạch Câu Hoàn {Fmt.Dur(dai)}." : ".") + more;
                        return;
                    }
                    Note = $"Đã dùng {Fmt.Num(done)} {name}; vật phẩm nhận được ghi ở nhật ký." + more;
                });
                return GearUi.GoodsCard(g, id, w, row);
            }
            return GearUi.GoodsCard(g, id, w, use);
        }

        /// <summary>
        /// Phần mài vũ khí trên thẻ Ma Đao Thạch id (KnifeStone của engine; docs/thiet-ke/mon-pho-ban.md mục 2): vũ khí đang cầm rồi vũ khí trong
        /// hành trang có cấp cường hóa hợp loại đá này; mỗi vũ khí ghi lực công hiện có, cao nhất (chuỗi LOC_KNIFE_STONE_WEAPON_ATK của client)
        /// và thấp nhất có thể ra, số đá và vàng cần (LOC_KNIFE_STONNE_ITEM_COST, LOC_KNIFE_STONE_MONEY_COST), nút Mài
        /// </summary>
        VisualElement KnifeBox(Game g, string id)
        {
            var c = g.C; var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            var ws = new List<Item>(); var cur = c.Equip["weapon"]; if (cur != null) ws.Add(cur);
            foreach (var it in c.Bag) if (it.Slot == "weapon") ws.Add(it);
            string Sp(double a, double b) => Fmt.Num(a) + "-" + Fmt.Num(b);
            string Atk(Items.Jx2Stat s, bool noi, string sep) => $"ngoại công{sep} {Sp(s.PMin, s.PMax)}" + (noi ? $", nội công{sep} {Sp(s.MMin, s.MMax)}" : "");
            Label Small(string t, string col) { var l = Lbl(t, 11, col); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 2; return l; }
            double have = g.GoodsHave(id, false) + g.GoodsHave(id, true); string name = ItemLooks.Goods(id).Name; int shown = 0;
            foreach (var it in ws)
            {
                if (!MonPhoBan.KnifeCost(it.Plus, out string stone, out double n, out double vang) || stone != id || !Items.HasJx2Base(it)) continue;
                var rg = Game.KnifeRange(it); if (rg == null) continue;
                shown++; var x = it; var now = Items.Jx2Of(it); var lo = rg.Value.Lo; var hi = rg.Value.Hi; bool noi = now.MMax > 0 || hi.MMax > 0;
                double m = TrangBiBo.Money(vang); string why = g.KnifeWhy(it);
                var r = new VisualElement(); r.style.marginTop = 7; r.style.paddingTop = 6; r.style.borderTopWidth = 1; r.style.borderTopColor = Theme.Col(Theme.LINE);
                r.Add(GearUi.Lq(GearUi.NameOf(it) + (it == cur ? " (đang mặc)" : ""), it.Q, 12, true));
                var cap = Atk(now, noi, ""); r.Add(Small(char.ToUpperInvariant(cap[0]) + cap.Substring(1), GearUi.DIM));
                r.Add(Small("Lực công kích của vũ khí này có thể đạt đến trị số cao nhất là: " + Atk(hi, noi, ":"), GearUi.GOLD));
                r.Add(Small("Thấp nhất: " + Atk(lo, noi, ":"), GearUi.DIM));
                r.Add(Small($"Mài trang bị cần tiêu hao nguyên liệu: {Fmt.Num(n)} {name} (có {Fmt.Num(have)})", have >= n ? GearUi.TX : GearUi.RED));
                r.Add(Small("Mài trang bị cần tiêu hao vàng: " + Fmt.Money(m), c.Money >= m ? GearUi.TX : GearUi.RED));
                if (why != null && have >= n && c.Money >= m) r.Add(Small(why, GearUi.WARN));
                var b = GearUi.Disable(Btn("Mài", Act(() =>
                {
                    var b4 = Items.Jx2Of(x); string no = g.KnifeWhy(x);
                    if (no != null || !g.Knife(x)) { Fail(no ?? "Chưa mài được lúc này."); return; }
                    var af = Items.Jx2Of(x); bool ni = b4.MMax > 0 || af.MMax > 0;
                    Note = $"Đã mài {Items.ItemName(x)}: ngoại công {Sp(b4.PMin, b4.PMax)} thành {Sp(af.PMin, af.PMax)}" + (ni ? $", nội công {Sp(b4.MMin, b4.MMax)} thành {Sp(af.MMin, af.MMax)}." : ".");
                }), "#5a3a18", 13), why == null);
                b.style.marginTop = 4; r.Add(b);
                box.Add(r);
            }
            if (shown == 0)
            {
                int lv = MonPhoBan.MdtLv(id), p0 = System.Array.IndexOf(MonPhoBan.KNIFE_STONE, lv), p1 = System.Array.LastIndexOf(MonPhoBan.KNIFE_STONE, lv);
                box.Add(Small(Game.KNIFE_PUT + $" Không có vũ khí cường hóa +{Fmt.Num(p0)} tới +{Fmt.Num(p1)} để mài bằng {name}.", Theme.TX3));
            }
            return box;
        }

        /// <summary>
        /// Thẻ Cổ Kim Thạch, Điểm Tinh Ngọc-Nhỏ (giao diện cường hóa loại 203 mà armory_enhance.lua mở khi dùng đá): mọi Văn Sức đang mặc rồi trong
        /// hành trang còn dưới cấp đích, mỗi món một nút Dùng gọi Game.VsAdvance
        /// </summary>
        VisualElement VsAdvanceBox(Game g, string id)
        {
            var c = g.C; var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            int to = System.Math.Min(MonDe.AdvanceTo(id), VanSuc.PlusMax); string name = ItemLooks.Goods(id).Name;
            Label Small(string t, string col) { var l = Lbl(t, 11, col); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 2; return l; }
            var vs = new List<Item>(); var worn = new HashSet<Item>();
            foreach (var s in VanSuc.SLOTS) { var it = c.Equip[s]; if (it != null && VanSuc.Is(it)) { vs.Add(it); worn.Add(it); } }
            foreach (var it in c.Bag) if (VanSuc.Is(it)) vs.Add(it);
            int shown = 0;
            foreach (var it in vs)
            {
                if (it.Plus >= to) continue;
                shown++; var x = it; string why = g.VsAdvanceWhy(it, id);
                var r = new VisualElement(); r.style.marginTop = 7; r.style.paddingTop = 6; r.style.borderTopWidth = 1; r.style.borderTopColor = Theme.Col(Theme.LINE);
                r.Add(GearUi.Lq(GearUi.NameOf(it) + (worn.Contains(it) ? " (đang mặc)" : ""), it.Q, 12, true));
                r.Add(Small($"Cường hóa +{Fmt.Num(it.Plus)} lên thẳng +{Fmt.Num(to)}, chắc chắn thành công.", GearUi.GOLD));
                if (why != null) r.Add(Small(why, GearUi.WARN));
                var b = GearUi.Disable(Btn("Dùng", Act(() =>
                {
                    double was = x.Plus; string no = g.VsAdvanceWhy(x, id);
                    if (no != null || !g.VsAdvance(x, id)) { Fail(no ?? "Chưa dùng được lúc này."); return; }
                    Note = $"Đã dùng {name}: {Items.ItemName(x)} từ +{Fmt.Num(was)} lên +{Fmt.Num(x.Plus)}.";
                }), "#5a3a18", 13), why == null);
                b.style.marginTop = 4; r.Add(b);
                box.Add(r);
            }
            if (shown == 0) box.Add(Small($"Không có Văn Sức dưới +{Fmt.Num(to)} trên người hay trong hành trang để dùng {name}.", Theme.TX3));
            return box;
        }

        /// <summary>
        /// Thẻ Võ Lâm Bảo Điển: hai lựa chọn đổi của wulinbaodian.lua (5 Ngũ Hành Mật tịch lấy bản toàn tập, 1 cuốn sư môn sơ cấp của hệ phái lấy
        /// cuốn trung cấp), mỗi lựa chọn kèm cuốn sẽ nộp, cuốn sẽ nhận, lý do của Game.BdWhy và nút Đổi
        /// </summary>
        VisualElement BaoDienBox(Game g)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            Label Small(string t, string col) { var l = Lbl(t, 11, col); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 2; return l; }
            foreach (int kind in new[] { MonDe.BD_NGU_HANH, MonDe.BD_SU_MON })
            {
                int k = kind; var outD = g.BdOut(k); string why = g.BdWhy(k);
                var r = new VisualElement(); r.style.marginTop = 7; r.style.paddingTop = 6; r.style.borderTopWidth = 1; r.style.borderTopColor = Theme.Col(Theme.LINE);
                string title = k == MonDe.BD_NGU_HANH ? $"{Fmt.Num(MonDe.NGU_HANH_N)} Ngũ Hành Mật tịch đổi 1 Mật tịch ngũ hành toàn tập" : "Mật tịch sư môn sơ cấp đổi cuốn trung cấp";
                r.Add(GearUi.Lq(title, 3, 12, true));
                if (outD != null) r.Add(Small($"Nhận: {outD.Name}" + (k == MonDe.BD_NGU_HANH ? ", luyện chắc chắn tới tầng 10." : " của hệ phái mình."), GearUi.GOLD));
                if (k == MonDe.BD_SU_MON) r.Add(Small("Nộp một cuốn sơ cấp của hệ phái mình, cuốn Mật tịch hay Tâm Pháp đều được.", GearUi.DIM));
                if (why != null) r.Add(Small(why, GearUi.WARN));
                var b = GearUi.Disable(Btn("Đổi", Act(() =>
                {
                    string no = g.BdWhy(k); var got = no == null ? g.BdTrade(k) : null;
                    if (got == null) { Fail(no ?? "Chưa đổi được lúc này."); return; }
                    Note = $"Võ Lâm Bảo Điển: đã soạn thành {Jx2Books.Book(got.N)?.Name}, cuốn mới ở tab Mật tịch của bảng Võ công.";
                }), "#5a3a18", 13), why == null);
                b.style.marginTop = 4; r.Add(b);
                box.Add(r);
            }
            return box;
        }

        /* ---------- Bát Quái (Data/BatQuai.cs, Sim/Game.BatQuai.cs) ---------- */

        static Label BqSmall(string t, string col) { var l = Lbl(t, 11, col); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 2; return l; }
        static VisualElement BqRowBox() { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.flexWrap = Wrap.Wrap; r.style.marginTop = 3; return r; }
        /// <summary>Quẻ còn có thể thành của món it: ba hào đã khảm khớp Âm, Dương của quẻ, và số hào Dương lẻ khi giới hạn linh khí lẻ (tổng phải bằng giới hạn)</summary>
        static string BqReach(Item it)
        {
            var l = new List<string>(); int n = BatQuai.HaoN(it); bool odd = BatQuai.Yang(it.Lk ?? 0);
            for (int q = 0; q < 8; q++)
            {
                bool ok = true; int yang = 0;
                for (int k = 0; k < BatQuai.HAO; k++) { bool y = BatQuai.GuaYang(q, k); if (y) yang++; if (k < n && BatQuai.Yang(it.Hao[k].Lk) != y) ok = false; }
                if (ok && (yang % 2 == 1) == odd) l.Add(BatQuai.GuaText(q));
            }
            return string.Join(", ", l);
        }

        /// <summary>
        /// Phần thao tác trên thẻ Linh thạch (Khảm) id: nút Bỏ vào đỉnh, Bỏ hết (Game.BqPut, chỉ viên không khóa), rồi trang bị linh khí đang mặc và
        /// trong hành trang, mỗi món ghi linh khí hiện có, hào đã khảm, quẻ còn có thể thành và nút Khảm (Game.BqInsert, lý do đỏ khi sai vị trí, vượt
        /// linh khí, trùng thuộc tính)
        /// </summary>
        VisualElement BqStoneBox(Game g, string id)
        {
            var c = g.C; var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            var list = new List<Item>(); foreach (var s in BatQuai.PART_SLOT) if (BatQuai.Is(c.Equip[s])) list.Add(c.Equip[s]);
            foreach (var it in c.Bag) if (BatQuai.Is(it)) list.Add(it);
            var st = BatQuai.StoneOf(id); int shown = 0;
            // Bỏ viên ngược vào Tụ Linh Đỉnh (game thêm, chủ dự án 30/12/2026) [Đ]: viên không khóa, mỗi viên 1 lượt Linh thạch (Khảm) cùng cấp; viên khóa thì
            // nút mờ kèm lý do (Game.BqPut)
            var put = new VisualElement { name = STONE_PUT }; put.style.paddingBottom = 6; put.style.borderBottomWidth = 1; put.style.borderBottomColor = Theme.Col(Theme.LINE);
            var pr = Row(); string why1 = g.BqPutWhy(id, 1); double free = System.Math.Floor(g.GoodsHave(id, false));
            Button Put(string label, double n, string bg) => GearUi.Disable(Btn(label, Act(() =>
            {
                string no = g.BqPutWhy(id, n);
                if (no != null || !g.BqPut(id, n)) { Fail(no ?? "Chưa bỏ vào được lúc này."); return; }
                Note = g.BqLastText;
            }), bg, 12), g.BqPutWhy(id, n) == null);
            var p1 = Put("Bỏ vào đỉnh", 1, "#2d3a22"); p1.style.flexGrow = 1; p1.style.flexBasis = 0; pr.Add(p1);
            if (free >= 2) { var pa = Put("Bỏ hết", free, "#3a3222"); pa.style.flexGrow = 1; pa.style.flexBasis = 0; pr.Add(pa); }
            put.Add(pr);
            put.Add(BqSmall(why1 ?? $"Mỗi viên không khóa được 1 lượt Linh thạch (Khảm) cấp {st.Lv} trong Tụ Linh Đỉnh, viên mất.", why1 != null ? GearUi.WARN : GearUi.DIM));
            box.Add(put);
            foreach (var it in list)
            {
                if (BatQuai.PartOf(it.Slot) != st.Part) continue;
                shown++; var x = it; string why = g.BqInsertWhy(it, id);
                var r = new VisualElement(); r.style.marginTop = 7; r.style.paddingTop = 6; r.style.borderTopWidth = 1; r.style.borderTopColor = Theme.Col(Theme.LINE);
                r.Add(GearUi.Lq(GearUi.NameOf(it) + (c.Equip[it.Slot] == it ? " (đang mặc)" : ""), it.Q, 12, true));
                var hao = new List<string>(); if (it.Hao != null) foreach (var h in it.Hao) hao.Add((BatQuai.Yang(h.Lk) ? "Dương " : "Âm ") + Fmt.Num(h.Lk));
                r.Add(BqSmall($"Linh khí {Fmt.Num(BatQuai.LkSum(it))}/{Fmt.Num(it.Lk ?? 0)}; hào đã khảm: {(hao.Count > 0 ? string.Join(", ", hao) : "chưa có")}.", GearUi.DIM));
                // Đồ [Vô] không xét Âm Dương: đủ bốn viên, đầy linh khí thì vào được bộ [Vô] ở Thần Du Chân Nhân
                if (BatQuai.IsVo(it)) { if (BatQuai.HaoN(it) < BatQuai.HAO_VO) r.Add(BqSmall($"Trang bị [Vô]: đủ bốn viên, tổng linh khí {Fmt.Num(BatQuai.LK_VO)}, mặc đủ bốn món [Vô] thì tạo bộ [Vô] ở Thần Du Chân Nhân.", GearUi.DIM)); }
                else if (BatQuai.HaoN(it) < BatQuai.HAO) r.Add(BqSmall("Quẻ còn có thể thành: " + BqReach(it) + ".", GearUi.DIM));
                if (why != null) r.Add(BqSmall(why, GearUi.WARN));
                var b = GearUi.Disable(Btn("Khảm", Act(() =>
                {
                    string no = g.BqInsertWhy(x, id);
                    if (no != null || !g.BqInsert(x, id)) { Fail(no ?? "Chưa khảm được lúc này."); return; }
                    Note = g.BqLastText;
                }), "#5a3a18", 13), why == null);
                b.style.marginTop = 4; r.Add(b); box.Add(r);
            }
            if (shown == 0) box.Add(BqSmall($"Chưa có trang bị linh khí ở vị trí {BatQuai.PART_NAME[st.Part]} (phôi Thiên Địa Huyền Hoàng bán ở Ngự Các).", Theme.TX3));
            return box;
        }

        /* ---------- Thẻ Tụ Linh Đỉnh (jubaoping.lua; docs/thiet-ke/bat-quai.md mục 2.5) ---------- */

        /// <summary>Tên khối Tụ Linh Đỉnh trên thẻ món, khối Bỏ vào đỉnh trên thẻ Linh thạch (Khảm) (DevShot cuộn tới đây trước khi chụp)</summary>
        public const string DINH_BOX = "bq-dinh", STONE_PUT = "bq-put";
        /// <summary>
        /// Trạng thái giao diện của thẻ Tụ Linh Đỉnh, không vào save: thẻ con đang mở (0 Lượt, 1 Bỏ vào đỉnh, 2 Đổi chỉ định; -1 là tự chọn: đỉnh chưa
        /// có lượt mà túi có món bỏ vào được thì mở Bỏ vào đỉnh, không thì Lượt), và loại, cấp, vị trí đang chọn ở Đổi chỉ định
        /// </summary>
        static int bqTab = -1, bqPickLv = 1, bqPickPart = 0; static bool bqPickPf;
        /// <summary>Bề rộng một cột nút ấn trong các bảng của thẻ đỉnh (đơn vị panel)</summary>
        const float BQ_ACT = 38, BQ_LV = 46;
        static readonly string[] BQ_TABS = { "Lượt", "Bỏ vào đỉnh", "Đổi chỉ định" };

        /// <summary>Chỉ cho công cụ chụp: mở sẵn thẻ con tab của thẻ đỉnh (-1 tự chọn); thẻ Đổi chỉ định chọn sẵn Linh thạch (Khảm) cấp 3, Y phục</summary>
        public static void DevDinh(int tab)
        {
            bqTab = tab;
            if (tab == 2) { bqPickPf = false; bqPickLv = 3; bqPickPart = 1; }
        }

        /// <summary>
        /// Khối Tụ Linh Đỉnh trên thẻ món, ba thẻ con: Lượt (bảng lượt Linh thạch (Khảm), rồi lượt phối phương nếu có, một hàng một cấp với Lấy 1, Lấy hết,
        /// Nâng; Đổi Nguyệt Hoa khi đủ lượt cấp 5), Bỏ vào đỉnh (món nguồn đang có, Bỏ 1, Bỏ hết gọi Game.UseGoodsN như nút Dùng của món; không có
        /// thì dòng nhắc nguồn BatQuai.DINH_SRC_HINT), Đổi chỉ định (chọn loại, cấp, vị trí rồi mới hiện danh sách thuộc tính kèm số lượt tốn).
        /// Nút thao tác là ấn tiên hiệp cùng cỡ thẳng cột, chữ của cột ở hàng đầu bảng
        /// </summary>
        VisualElement BqDinhBox(Game g)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column; box.name = DINH_BOX;
            double luot = 0, src = 0;
            for (int lv = 1; lv <= 7; lv++) luot += g.BqLuot(lv) + g.BqPfLuot(lv);
            foreach (var id in BatQuai.DINH_SRC) src += g.GoodsHave(id, false) + g.GoodsHave(id, true);
            for (int lv = 1; lv <= 7; lv++) src += g.BqStoneCount(lv, false);
            int tab = bqTab >= 0 ? bqTab : luot <= 0 && src >= 1 ? 1 : 0;

            var tabs = Row(); tabs.style.marginBottom = 2; tabs.style.borderBottomWidth = 1; tabs.style.borderBottomColor = Theme.Col(Theme.LINE);
            for (int i = 0; i < BQ_TABS.Length; i++)
            {
                int i0 = i; string name = i == 1 && src >= 1 ? $"{BQ_TABS[i]} ({Fmt.Num(src)})" : BQ_TABS[i];
                var t = GearUi.Tab(name, tab == i, () => { bqTab = i0; Msg = null; Note = null; Host.Refresh(); });
                t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.marginRight = 0; t.style.paddingLeft = t.style.paddingRight = 2; t.style.whiteSpace = WhiteSpace.NoWrap;
                tabs.Add(t);
            }
            box.Add(tabs);
            if (tab == 1) BqPutTab(g, box);
            else if (tab == 2) BqPickTab(g, box);
            else BqLuotTab(g, box, luot);
            return box;
        }

        /// <summary>Thẻ con Lượt: bảng lượt Linh thạch (Khảm) (luôn có), bảng lượt phối phương khi đỉnh có lượt phối phương</summary>
        void BqLuotTab(Game g, VisualElement box, double luot)
        {
            box.Add(BqSec("Linh thạch (Khảm)", SumText(g.BqLuot)));
            bool any = false;
            for (int lv = 1; lv <= 7; lv++)
            {
                double n = g.BqLuot(lv); if (n <= 0) continue;
                if (!any) { box.Add(BqHead("Cấp", "Lượt", "Lấy 1", "Lấy hết", "Nâng")); any = true; }
                int l0 = lv; var r = BqTr(box.childCount);
                r.Add(BqTd("Cấp " + lv, BQ_LV, Theme.TX2)); r.Add(BqTd(Fmt.Num(n), 0, Theme.TX1, true));
                r.Add(BqIco(g, "rut_tien", "Lấy 1 Linh thạch (Khảm)", () => g.BqTakeWhy(l0, 1), () => g.BqTake(l0, 1) != null));
                double all = System.Math.Floor(n);
                r.Add(n >= 2 ? BqIco(g, "rut_het", $"Lấy hết {Fmt.Num(all)} Linh thạch (Khảm)", () => g.BqTakeWhy(l0, all), () => g.BqTake(l0, all) != null) : BqGap());
                r.Add(lv < BatQuai.UP_NEED.Length
                    ? BqIco(g, "cuong_hoa", $"Nâng: {Fmt.Num(BatQuai.UP_NEED[lv])} lượt ra 1 lượt cấp {lv + 1}", () => g.BqUpWhy(l0, 1), () => g.BqUp(l0, 1)) : BqGap());
                box.Add(r);
            }
            if (!any) box.Add(BqNote(luot > 0 ? "Chưa có lượt Linh thạch (Khảm)." : "Đỉnh chưa có lượt. Bỏ Linh Thạch Nguyên Thạch hay Linh thạch (Khảm) vào ở thẻ Bỏ vào đỉnh.", Theme.TX3));
            else box.Add(BqNote($"Nâng: {UpText(BatQuai.UP_NEED)} lượt cùng cấp ra 1 lượt cấp trên.", Theme.TX4));
            // Đổi 5 lượt cấp 5 lấy 1 Nguyệt Hoa (jubaoping.lua)
            if (g.BqLuot(BatQuai.NGUYET_HOA_LV) >= BatQuai.NGUYET_HOA_NEED)
            {
                var m = BqBtn(g, $"Đổi Nguyệt Hoa ({Fmt.Num(BatQuai.NGUYET_HOA_NEED)} lượt cấp {BatQuai.NGUYET_HOA_LV})", () => g.BqMoonWhy(1), () => g.BqMoon(1), "#3a2d5a");
                m.style.alignSelf = Align.FlexStart; m.style.marginTop = 4; box.Add(m);
            }
            // Phối phương (lượt task 2328–2334): lấy tấm ngẫu nhiên cùng cấp, nâng lên cấp trên
            bool pf = false;
            for (int lv = 1; lv <= 7; lv++)
            {
                double n = g.BqPfLuot(lv); if (n <= 0) continue;
                if (!pf) { box.Add(BqSec("Phối phương", SumText(g.BqPfLuot))); box.Add(BqHead("Cấp", "Lượt", "Lấy 1", "Lấy hết", "Nâng")); pf = true; }
                int l0 = lv; var r = BqTr(box.childCount);
                r.Add(BqTd("Cấp " + lv, BQ_LV, Theme.TX2)); r.Add(BqTd(Fmt.Num(n), 0, Theme.TX1, true));
                r.Add(BqIco(g, "rut_tien", "Lấy 1 tấm phối phương", () => g.BqPfTakeWhy(l0, 1), () => g.BqPfTake(l0, 1)));
                double all = System.Math.Floor(n);
                r.Add(n >= 2 ? BqIco(g, "rut_het", $"Lấy hết {Fmt.Num(all)} tấm phối phương", () => g.BqPfTakeWhy(l0, all), () => g.BqPfTake(l0, all)) : BqGap());
                r.Add(lv < BatQuai.PF_UP_NEED.Length
                    ? BqIco(g, "cuong_hoa", $"Nâng: {Fmt.Num(BatQuai.PF_UP_NEED[lv])} lượt ra 1 lượt cấp {lv + 1}", () => g.BqPfUpWhy(l0, 1), () => g.BqPfUp(l0, 1)) : BqGap());
                box.Add(r);
            }
            if (pf) box.Add(BqNote($"Lấy ra tấm ngẫu nhiên cùng cấp. Nâng: {UpText(BatQuai.PF_UP_NEED)} lượt ra 1 lượt cấp trên.", Theme.TX4));
        }

        /// <summary>
        /// Thẻ con Bỏ vào đỉnh: bảng Món nguồn (mỗi món đang có một hàng: ô món kèm số đang có, tên, lượt nhận được; Bỏ 1 và Bỏ hết gọi Game.UseGoodsN
        /// như nút Dùng của món), rồi bảng Linh thạch (Khảm) trong túi gom theo cấp (Bỏ 1, Bỏ hết gọi Game.BqPutLv; chỉ viên không khóa, viên khóa thì nút mờ
        /// kèm lý do). Không có gì để bỏ thì dòng nhắc nguồn theo dữ liệu (BatQuai.DINH_SRC_HINT)
        /// </summary>
        void BqPutTab(Game g, VisualElement box)
        {
            double nSrc = 0, nFree = 0, nLock = 0;
            foreach (var id in BatQuai.DINH_SRC) nSrc += g.GoodsHave(id, false) + g.GoodsHave(id, true);
            for (int lv = 1; lv <= 7; lv++) { nFree += g.BqStoneCount(lv, false); nLock += g.BqStoneCount(lv, true); }
            if (nSrc < 1 && nFree + nLock < 1)
            {
                box.Add(BqNote("Trong túi chưa có món bỏ vào đỉnh được.", Theme.TX2));
                box.Add(BqNote(BatQuai.DINH_SRC_HINT, Theme.TX3));
                return;
            }
            if (nSrc >= 1) BqSrcRows(g, box, nSrc);
            if (nFree + nLock >= 1) BqStoneRows(g, box, nFree);
        }
        /// <summary>Bảng Linh thạch (Khảm) trong túi theo cấp, cấp cao trước: số viên không khóa, số viên khóa (không bỏ được), Bỏ 1, Bỏ hết</summary>
        void BqStoneRows(Game g, VisualElement box, double nFree)
        {
            box.Add(BqSec("Linh thạch (Khảm)", $"{Fmt.Num(nFree)} viên không khóa"));
            box.Add(BqHead("Cấp", "Viên", "Bỏ 1", "Bỏ hết"));
            bool locked = false;
            for (int lv = 7; lv >= 1; lv--)
            {
                double free = g.BqStoneCount(lv, false), lk = g.BqStoneCount(lv, true); if (free + lk < 1) continue;
                int l0 = lv; var r = BqTr(box.childCount);
                r.Add(BqTd("Cấp " + lv, BQ_LV, Theme.TX2));
                var mid = new VisualElement { pickingMode = PickingMode.Ignore }; mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.flexBasis = 0; mid.style.flexDirection = FlexDirection.Row; mid.style.alignItems = Align.Center;
                mid.Add(Lbl(Fmt.Num(free), 12, free >= 1 ? Theme.TX1 : Theme.TX4, true));
                if (lk >= 1) { var kl = Lbl($"khóa {Fmt.Num(lk)}", 10, Theme.TX4); kl.style.whiteSpace = WhiteSpace.NoWrap; kl.style.marginLeft = 8; mid.Add(kl); locked = true; }
                r.Add(mid);
                r.Add(BqIco(g, "gui_tien", $"Bỏ 1 Linh thạch (Khảm) cấp {lv} vào đỉnh", () => g.BqPutLvWhy(l0, 1), () => g.BqPutLv(l0, 1)));
                double all = System.Math.Floor(free);
                r.Add(free >= 2 ? BqIco(g, "gui_het", $"Bỏ hết {Fmt.Num(all)} Linh thạch (Khảm) cấp {lv} vào đỉnh", () => g.BqPutLvWhy(l0, all), () => g.BqPutLv(l0, all)) : BqGap());
                box.Add(r);
            }
            if (locked) box.Add(BqNote(BatQuai.PUT_LOCKED, GearUi.WARN));
            box.Add(BqNote("Mỗi viên được 1 lượt cùng cấp, viên mất. Muốn chọn đúng viên thì bỏ ở thẻ của viên đó.", Theme.TX4));
        }
        /// <summary>Bảng Món nguồn: Linh Thạch Nguyên Thạch, Linh Thạch bao cấp 7, Túi Bảo Thạch, Vạn Bảo đồ đang có</summary>
        void BqSrcRows(Game g, VisualElement box, double nSrc)
        {
            box.Add(BqSec("Món nguồn", $"{Fmt.Num(nSrc)} món"));
            bool any = false;
            foreach (var id0 in BatQuai.DINH_SRC)
            {
                string id = id0; double have = g.GoodsHave(id, false) + g.GoodsHave(id, true); if (have < 1) continue;
                if (!any) { box.Add(BqHead("Món", null, "Bỏ 1", "Bỏ hết")); any = true; }
                var r = BqTr(box.childCount); r.style.paddingTop = r.style.paddingBottom = 3;
                var cell = GearUi.GoodsCell(g, id, false, null, 34); cell.style.marginRight = 6; cell.style.marginBottom = 0; cell.pickingMode = PickingMode.Ignore; r.Add(cell);
                var t = new VisualElement { pickingMode = PickingMode.Ignore }; t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0;
                var look = ItemLooks.Goods(id); t.Add(GearUi.Lq(look.Name, look.Quality, 11, true));
                t.Add(Lbl(BqGain(id), 10, Theme.TX3));
                r.Add(t);
                r.Add(BqIco(g, "gui_tien", "Bỏ 1 vào đỉnh", () => g.UseGoodsWhy(id), () => BqPut(g, id, 1)));
                r.Add(have >= 2 ? BqIco(g, "gui_het", $"Bỏ hết {Fmt.Num(have)} vào đỉnh", () => g.UseGoodsWhy(id), () => BqPut(g, id, have)) : BqGap());
                box.Add(r);
            }
        }
        /// <summary>Lượt món nguồn id cộng vào đỉnh, ghi dưới tên ở thẻ Bỏ vào đỉnh</summary>
        static string BqGain(string id)
        {
            int lv = Game.BqSourceLv(id);
            if (lv > 0) return $"+1 lượt cấp {lv}";
            return id == BatQuai.VAN_BAO_DO ? "+1 lượt phối phương cấp 4 tới 7" : "+1 lượt cấp 1 tới 7";
        }
        /// <summary>Bỏ n món nguồn id vào đỉnh (Game.UseGoodsN); dòng báo là câu kết quả của lõi, túi mở nhiều cái thì gộp số</summary>
        bool BqPut(Game g, string id, double n)
        {
            double done = g.UseGoodsN(id, n); if (done < 1) return false;
            Note = Game.BqSourceLv(id) > 0 || done < 2 ? g.BqLastText : $"Đã bỏ {Fmt.Num(done)} {ItemLooks.Goods(id).Name} vào Tụ Linh Đỉnh, lượt từng món ghi ở nhật ký.";
            return true;
        }

        /// <summary>Thẻ con Đổi chỉ định: chọn loại, cấp, vị trí; dòng lượt đang có của cấp đó; rồi danh sách thuộc tính kèm số lượt tốn và nút Đổi</summary>
        void BqPickTab(Game g, VisualElement box)
        {
            box.Add(BqSeg("Loại", new[] { "Linh thạch (Khảm)", "Phối phương" }, bqPickPf ? 1 : 0, i => bqPickPf = i == 1));
            int maxLv = bqPickPf ? BatQuai.PF_PICK_MAX : BatQuai.PICK_MAX; if (bqPickLv > maxLv) bqPickLv = maxLv;
            var lvs = new string[maxLv]; for (int i = 0; i < maxLv; i++) lvs[i] = (i + 1).ToString();
            box.Add(BqSeg("Cấp", lvs, bqPickLv - 1, i => bqPickLv = i + 1));
            box.Add(BqSeg("Vị trí", BatQuai.PART_NAME, bqPickPart, i => bqPickPart = i));
            int lv = bqPickLv, part = bqPickPart; bool pf = bqPickPf;
            double have = pf ? g.BqPfLuot(lv) : g.BqLuot(lv);
            box.Add(BqNote($"Đang có {Fmt.Num(have)} lượt {(pf ? "phối phương" : "Linh thạch (Khảm)")} cấp {lv}.", have > 0 ? Theme.TX1 : Theme.TX3));
            box.Add(BqHead("Thuộc tính", null, "Tốn", "Đổi"));
            int shown = 0;
            void Add(AttrRow ar, double cost, System.Func<string> why, System.Func<bool> act)
            {
                var r = BqTr(box.childCount); r.style.paddingTop = r.style.paddingBottom = 2;
                var t = Lbl(BatQuai.Text(ar, lv, null, !BatQuai.Alive(ar, lv)), 11, Theme.TX1); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0; r.Add(t);
                var c = BqTd($"{Fmt.Num(cost)} lượt", BQ_LV, cost <= have ? Theme.TX2 : Theme.TX4); c.style.unityTextAlign = UnityEngine.TextAnchor.MiddleRight; c.style.paddingRight = 4; r.Add(c);
                r.Add(BqIco(g, "doi", "Đổi", why, act)); box.Add(r); shown++;
            }
            if (pf)
                for (int k = 0; k < BatQuai.PF_PICK.GetLength(0); k++)
                {
                    if (BatQuai.PF_PICK[k, 1] != part) continue; double cost = BatQuai.PfPickCost(k, lv); if (!(cost > 0)) continue;
                    var ar = Jx2Attrs.Get(Js.Num(BatQuai.PF_PICK[k, 0])); if (ar == null) continue; int k0 = k;
                    Add(ar, cost, () => g.BqPfPickWhy(k0, lv), () => g.BqPfPick(k0, lv));
                }
            else
                foreach (var row in BatQuai.Pickable(part, lv))
                {
                    var rr = row; var ar = Jx2Attrs.Get(Js.Num(row.Id)); if (ar == null) continue;
                    Add(ar, BatQuai.PickCost(row, lv), () => g.BqPickWhy(lv, rr.Part, rr.Id), () => g.BqPick(lv, rr.Part, rr.Id));
                }
            if (shown == 0) box.Add(BqNote("Không có thuộc tính đổi được ở cấp, vị trí này.", Theme.TX3));
            box.Add(BqNote(pf ? "Bỏ nhiều lượt cùng cấp để lấy tấm phối phương tạo ra viên chọn thuộc tính và vị trí." : "Bỏ nhiều lượt cùng cấp để lấy Linh thạch (Khảm) chọn thuộc tính và vị trí.", Theme.TX4));
        }

        /// <summary>Vị trí, Âm (0) hay Dương (1) đang chọn ở thẻ Túi Linh thạch tự chọn (trạng thái giao diện, không vào save)</summary>
        static int bqTcPart = 0, bqTcYang = 0;
        /// <summary>
        /// Thẻ Túi Linh thạch tự chọn cấp n (chủ dự án chốt 31/12/2026): chọn vị trí và Âm Dương bằng hai hàng ô chọn như Đổi chỉ định, dòng số túi
        /// đang có, rồi mọi thuộc tính của ô đó có viên cấp n kèm khoảng linh khí và nút Lấy (mở một túi, Game.BqTcOpen). Thuộc tính không có viên
        /// đúng Âm Dương đã chọn thì nút mờ, lý do ở tooltip
        /// </summary>
        VisualElement BqTcBox(Game g, string bag)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            int lv = BatQuai.TcLv(bag);
            box.Add(BqSeg("Vị trí", BatQuai.PART_NAME, bqTcPart, i => bqTcPart = i));
            box.Add(BqSeg("Loại", new[] { "Âm (chẵn)", "Dương (lẻ)" }, bqTcYang, i => bqTcYang = i));
            int part = bqTcPart; bool yang = bqTcYang == 1;
            // Số túi đang có đã ở dòng "Đang có" của thẻ món; chỉ nhắc túi khóa mở trước
            if (g.GoodsHave(bag, true) > 0) box.Add(BqNote("Túi khóa mở trước, viên ra khóa.", Theme.TX3));
            box.Add(BqHead("Thuộc tính", null, "Linh khí", "Lấy"));
            int shown = 0;
            foreach (var row in BatQuai.TcRows(part, lv))
            {
                var rr = row; var ar = Jx2Attrs.Get(Js.Num(row.Id)); if (ar == null) continue;
                var r = BqTr(box.childCount); r.style.paddingTop = r.style.paddingBottom = 2;
                var t = Lbl(BatQuai.Text(ar, lv, null, !BatQuai.Alive(ar, lv)), 11, Theme.TX1); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0; r.Add(t);
                bool can = BatQuai.LkCan(row, lv, yang);
                var c = BqTd($"{Js.Num(row.LkMin[lv - 1])}–{Js.Num(row.LkMax[lv - 1])}", BQ_LV, can ? Theme.TX2 : Theme.TX4); c.style.unityTextAlign = UnityEngine.TextAnchor.MiddleRight; c.style.paddingRight = 4; r.Add(c);
                r.Add(BqIco(g, "rut_tien", $"Lấy 1 viên {(yang ? "Dương" : "Âm")} cấp {lv}", () => g.BqTcWhy(bag, rr.Part, rr.Id, yang), () => g.BqTcOpen(bag, rr.Part, rr.Id, yang)));
                box.Add(r); shown++;
            }
            if (shown == 0) box.Add(BqNote("Vị trí này không có Linh thạch (Khảm) cấp " + lv + ".", Theme.TX3));
            box.Add(BqNote("Linh khí của viên gieo trong khoảng ở cột Linh khí: Âm là số chẵn, Dương là số lẻ. Lấy xong khảm ở thẻ viên trong Túi đồ.", Theme.TX4));
            return box;
        }

        /// <summary>Vị trí, linh khí đang chọn ở thẻ Túi Linh thạch tự chọn cấp 8 (trạng thái giao diện, không vào save)</summary>
        static int bqTc8Part = 0; static double bqTc8Lk = 60;
        /// <summary>
        /// Thẻ Túi Linh thạch tự chọn cấp 8 (chủ dự án chốt 02/01/2027): hàng ô chọn vị trí, hàng chỉnh linh khí (−10, −1, +1, +10 trong 50–80, số
        /// chẵn là Âm, lẻ là Dương), rồi các thuộc tính đặt được ở vị trí đó (BatQuai.Tc8Ids) ở cấp 8 (trị số tối đa) kèm nút Lấy. Viên cấp 8 chỉ khảm
        /// vào đồ [Vô]
        /// </summary>
        VisualElement BqTc8Box(Game g)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            box.Add(BqSeg("Vị trí", BatQuai.PART_NAME, bqTc8Part, i => bqTc8Part = i));
            var lr = Row(); lr.style.marginTop = 5;
            var ll = Lbl("Linh khí", 11, Theme.TX3); ll.style.width = BQ_LV; ll.style.flexShrink = 0; lr.Add(ll);
            void Step(double d) { var b = Btn((d > 0 ? "+" : "−") + Fmt.Num(System.Math.Abs(d)), () => { bqTc8Lk = System.Math.Max(BatQuai.LK8_MIN, System.Math.Min(BatQuai.LK8_MAX, bqTc8Lk + d)); Msg = null; Note = null; Host.Refresh(); }, "#22303a", 12); b.style.marginTop = b.style.marginBottom = 0; lr.Add(b); }
            Step(-10); Step(-1);
            var v = Lbl($"{Fmt.Num(bqTc8Lk)} ({(BatQuai.Yang(bqTc8Lk) ? "Dương" : "Âm")})", 13, Theme.TX1, true); v.style.marginLeft = v.style.marginRight = 8; lr.Add(v);
            Step(1); Step(10);
            box.Add(lr);
            if (g.GoodsHave(BatQuai.TC8, true) > 0) box.Add(BqNote("Túi khóa mở trước, viên ra khóa.", Theme.TX3));
            box.Add(BqHead("Thuộc tính cấp 8", null, "Lấy"));
            int part = bqTc8Part; double lk = bqTc8Lk;
            foreach (var hid in BatQuai.Tc8Ids(part))
            {
                int id0 = hid; var ar = Jx2Attrs.Get(Js.Num(hid)); if (ar == null) continue;
                var r = BqTr(box.childCount); r.style.paddingTop = r.style.paddingBottom = 2;
                var t = Lbl(BatQuai.Text(ar, BatQuai.LV8, null, !BatQuai.Alive(ar, BatQuai.LV8)), 11, BatQuai.Row(hid, part) != null ? Theme.TX1 : Theme.TX2);
                t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.flexBasis = 0; r.Add(t);
                r.Add(BqIco(g, "rut_tien", $"Lấy 1 viên cấp 8 linh khí {Fmt.Num(lk)}", () => g.BqTc8Why(part, id0, lk), () => g.BqTc8Open(part, id0, lk)));
                box.Add(r);
            }
            box.Add(BqNote($"Dòng chữ sáng là dòng vốn có ở vị trí {BatQuai.PART_NAME[part]}, dòng mờ là dòng của vị trí khác, khảm được như nhau. Dòng chỉ có ở một vị trí (như Tốc độ xuất chiêu ở Mão) chỉ hiện ở đúng vị trí đó. Viên cấp 8 chỉ khảm vào trang bị [Vô] (linh khí {Fmt.Num(BatQuai.LK_VO)}, bốn lỗ).", Theme.TX4));
            return box;
        }

        /// <summary>Phái, nhánh đang chọn ở thẻ Tu Luyện Châu (trạng thái giao diện, không vào save); null là chưa chọn</summary>
        static string cpSect, cpBranch;
        /// <summary>
        /// Thẻ Tu Luyện Châu (chủ dự án chốt 02/01/2027): lời báo những gì sẽ mất, mỗi phái một dòng tên kèm các nhánh chuyển sang được (Game.CpTargets)
        /// thành ô chọn, rồi nút Chuyển phái cho lựa chọn đang chọn (Game.CpChange); lý do chưa được hiện ngay trên nút
        /// </summary>
        VisualElement CpBox(Game g)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column; var c = g.C;
            box.Add(BqNote($"Đang theo {Skills.SECTS[c.Sect]?.Name}" + (Skills.Branch(c.Sect, c.Branch) is BranchDef cb ? $", nhánh {cb.Name}" : "") + ". Chuyển phái thì tẩy toàn bộ tiềm năng, cởi mọi trang bị (trừ ngoại trang) về hành trang, bỏ võ công phái cũ và học sẵn võ công phái mới tới cấp cao nhất đủ điều kiện. Cấp chiêu trấn phái được giữ riêng cho từng phái; điểm sư môn, danh vọng giữ nguyên.", Theme.TX2));
            var ts = g.CpTargets(); string last = null; VisualElement row = null; var ac = Theme.Cur.Ac;
            foreach (var (sect, branch) in ts)
            {
                if (sect != last)
                {
                    last = sect; var h = Lbl(Skills.SECTS[sect].Name, 12, Theme.TX1, true); h.style.marginTop = 6; box.Add(h);
                    row = Row(true); box.Add(row);
                }
                string s0 = sect, b0 = branch; bool on = cpSect == sect && cpBranch == branch; var bd = Skills.Branch(sect, branch);
                var b = UseDisp(new Button(() => { cpSect = s0; cpBranch = b0; Msg = null; Note = null; Host.Refresh(); }) { text = bd != null ? $"{bd.Name} ({bd.Weapon})" : Skills.SECTS[sect].Name });
                b.style.height = 26; b.style.fontSize = 12; b.style.marginLeft = 0; b.style.marginRight = 4; b.style.marginTop = 3; b.style.marginBottom = 0;
                b.style.paddingLeft = b.style.paddingRight = 8; b.style.color = Theme.Col(on ? ac : Theme.TX2); GearUi.Bg(b, on ? ac : Theme.BG2, on ? 0.2f : 1);
                GearUi.Bd(b, Theme.Col(on ? ac : Theme.TX4, on ? 0.9f : 0.6f));
                row.Add(b);
            }
            bool picked = cpSect != null && ts.Exists(x => x.Sect == cpSect && x.Branch == cpBranch);
            string why = picked ? g.CpWhy(cpSect, cpBranch) : "Chọn phái, nhánh muốn chuyển sang.";
            string label = picked ? $"Chuyển sang {Skills.SECTS[cpSect].Name}" + (Skills.Branch(cpSect, cpBranch) is BranchDef pb ? $", nhánh {pb.Name}" : "") : "Chuyển phái";
            var go = GearUi.Disable(Btn(label, Act(() =>
            {
                string s1 = cpSect, b1 = cpBranch; string no = g.CpWhy(s1, b1);
                if (no != null || !g.CpChange(s1, b1)) { Fail(no ?? "Chưa chuyển được lúc này."); return; }
                cpSect = cpBranch = null; Note = g.CpLastText;
            }), "#5a3a18", 13), why == null);
            go.style.marginTop = 8; go.style.alignSelf = Align.FlexStart;
            if (why != null) box.Add(BqNote(why, picked ? GearUi.WARN : Theme.TX3));
            box.Add(go);
            return box;
        }

        /// <summary>Ô ngoại trang đang chọn ở thẻ Túi Uẩn Linh tự chọn (chỉ số trong ThoiTrang.SLOTS; trạng thái giao diện, không vào save)</summary>
        static int ulTcSlot = 0;
        /// <summary>
        /// Thẻ Túi Uẩn Linh tự chọn cấp n (chủ dự án chốt 02/01/2027): hàng ô chọn Nón, Áo, Quần như thẻ Túi Linh thạch tự chọn, rồi mọi uẩn linh
        /// cấp n có tác dụng của ô đó (nhóm và các dòng hiệu ứng theo thang của game) kèm nút Lấy; lấy xong uẩn linh nằm ở ngăn Uẩn Linh của Tủ áo
        /// </summary>
        VisualElement UlTcBox(Game g, string bag)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            int lv = ThoiTrang.UlTcLv(bag); var parts = new string[ThoiTrang.SLOTS.Length];
            for (int i = 0; i < parts.Length; i++) parts[i] = ThoiTrang.PartName(ThoiTrang.SLOTS[i]);
            box.Add(BqSeg("Ngoại trang", parts, ulTcSlot, i => ulTcSlot = i));
            box.Add(BqHead("Uẩn linh", null, "Lấy"));
            var rows = ThoiTrang.UlTcRows(lv, ThoiTrang.SLOTS[ulTcSlot]);
            foreach (var u in rows)
            {
                var uu = u; var r = BqTr(box.childCount); r.style.paddingTop = r.style.paddingBottom = 3;
                var col = new VisualElement(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.flexBasis = 0;
                col.Add(Lbl(ThoiTrang.UlShort(u), 12, Theme.TX1, true));
                var eff = Lbl(string.Join(", ", Jx2Attrs.Lines(ThoiTrang.UlEffect(u))), 11, Theme.TX2); eff.style.whiteSpace = WhiteSpace.Normal; col.Add(eff);
                r.Add(col);
                r.Add(BqIco(g, "rut_tien", $"Lấy {ThoiTrang.UlShort(u)} cấp {lv}", () => g.TtUlTcWhy(bag, uu.Idx),
                    () => { if (!g.TtUlTcOpen(bag, uu.Idx)) return false; Note = $"Đã nhận {ThoiTrang.UlShort(uu)} cấp {lv} ({ThoiTrang.PartName(uu.Slot)}), xem ở thẻ Uẩn Linh của Tủ áo."; return true; }));
                box.Add(r);
            }
            if (rows.Count == 0) box.Add(BqNote("Ô này chưa có uẩn linh cấp " + lv + " có tác dụng.", Theme.TX3));
            box.Add(BqNote("Uẩn linh vào ngăn Uẩn Linh của Tủ áo, gắn lên ngoại trang hay lưu phối phương ở đó.", Theme.TX4));
            return box;
        }

        /// <summary>Tiêu đề bảng trong thẻ đỉnh (GearUi.SecHead), chữ phụ dồn về mép phải</summary>
        static VisualElement BqSec(string t, string right)
        {
            var h = GearUi.SecHead(t, right); h.style.justifyContent = Justify.SpaceBetween; h.style.alignItems = Align.FlexEnd; return h;
        }
        /// <summary>Tổng lượt cấp 1 tới 7 của một loại (chữ bên phải tiêu đề bảng)</summary>
        static string SumText(System.Func<int, double> luot) { double s = 0; for (int lv = 1; lv <= 7; lv++) s += luot(lv); return Fmt.Num(s) + " lượt"; }
        /// <summary>Số lượt cần để nâng từng cấp, "3, 3, 5, 5"</summary>
        static string UpText(double[] need) { var l = new List<string>(); for (int i = 1; i < need.Length; i++) l.Add(Fmt.Num(need[i])); return string.Join(", ", l); }
        /// <summary>Dòng nhắc ngắn dưới bảng</summary>
        static Label BqNote(string t, string col) { var l = Lbl(t, 11, col); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 4; return l; }
        /// <summary>Ô chữ của bảng: bề rộng w (0 là giãn hết chỗ còn lại)</summary>
        static Label BqTd(string t, float w, string col, bool bold = false)
        {
            var l = Lbl(t, 12, col, bold); l.style.whiteSpace = WhiteSpace.NoWrap; l.style.unityTextAlign = UnityEngine.TextAnchor.MiddleLeft;
            if (w > 0) { l.style.width = w; l.style.flexShrink = 0; } else { l.style.flexGrow = 1; l.style.flexShrink = 1; l.style.flexBasis = 0; }
            return l;
        }
        /// <summary>Hàng đầu bảng: cột đầu (Cấp, Món, Thuộc tính), cột chữ giãn (null thì gộp vào cột đầu), rồi tên các cột nút ấn</summary>
        static VisualElement BqHead(string first, string mid, params string[] acts)
        {
            var r = Row(); r.style.marginTop = 2; r.style.paddingBottom = 2;
            if (mid != null) { r.Add(BqTd(first, BQ_LV, Theme.TX3)); r.Add(BqTd(mid, 0, Theme.TX3)); } else r.Add(BqTd(first, 0, Theme.TX3));
            foreach (var a in acts)
            {
                bool num = a == "Tốn" || a == "Linh khí";
                var l = BqTd(a, num ? BQ_LV : BQ_ACT, Theme.TX3); l.style.unityTextAlign = num ? UnityEngine.TextAnchor.MiddleRight : UnityEngine.TextAnchor.MiddleCenter;
                if (num) l.style.paddingRight = 4;
                r.Add(l);
            }
            foreach (var c in r.Children()) ((Label)c).style.fontSize = 10;
            return r;
        }
        /// <summary>Hàng bảng: cao đều, kẻ mảnh dưới, hàng xen kẽ nền nhạt</summary>
        static VisualElement BqTr(int i)
        {
            var r = Row(); r.style.minHeight = 34; r.style.borderBottomWidth = 1; r.style.borderBottomColor = Theme.Col(Theme.LINE, 0.8f);
            if (i % 2 == 0) r.style.backgroundColor = Theme.Col(Theme.BG2, 0.6f);
            return r;
        }
        /// <summary>Ô trống giữ thẳng cột khi hàng không có nút đó</summary>
        static VisualElement BqGap() { var e = GearUi.El(); e.style.width = BQ_ACT; e.style.flexShrink = 0; return e; }
        /// <summary>
        /// Nút ấn của bảng (UiIcons.Tile không chữ): cùng cỡ, thẳng cột, chữ đầy đủ ở tooltip và ở hàng đầu bảng; có lý do thì tắt và mờ, bấm thì
        /// gọi lệnh của Game, kết quả lên dòng báo
        /// </summary>
        Button BqIco(Game g, string icon, string tip, System.Func<string> why, System.Func<bool> act)
        {
            var b = UiIcons.Tile(icon, null, Act(() =>
            {
                string no = why(); if (no != null || !act()) { Fail(no ?? "Chưa làm được lúc này."); return; }
                Note ??= g.BqLastText;
            }), 28, tip);
            b.style.width = b.style.minWidth = BQ_ACT; b.style.flexShrink = 0; b.style.justifyContent = Justify.Center;
            b.style.marginLeft = b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
            if (why() != null) { b.SetEnabled(false); b.style.opacity = 0.3f; }
            return b;
        }
        /// <summary>Hàng chọn một trong các lựa chọn (loại, cấp, vị trí của Đổi chỉ định): nhãn trái, các ô liền nhau chia đều, ô đang chọn màu nhấn</summary>
        VisualElement BqSeg(string label, string[] opts, int sel, System.Action<int> pick)
        {
            var r = Row(); r.style.marginTop = 5;
            var l = Lbl(label, 11, Theme.TX3); l.style.width = BQ_LV; l.style.flexShrink = 0; r.Add(l);
            var ac = Theme.Cur.Ac;
            for (int i = 0; i < opts.Length; i++)
            {
                int i0 = i; bool on = i == sel;
                var b = UseDisp(new Button(() => { pick(i0); Msg = null; Note = null; Host.Refresh(); }) { text = opts[i] });
                b.style.flexGrow = 1; b.style.flexShrink = 1; b.style.flexBasis = 0; b.style.height = 26; b.style.fontSize = 12;
                b.style.marginLeft = i == 0 ? 0 : -1; b.style.marginRight = b.style.marginTop = b.style.marginBottom = 0;
                b.style.paddingLeft = b.style.paddingRight = 1; b.style.paddingTop = b.style.paddingBottom = 0;
                b.style.whiteSpace = WhiteSpace.NoWrap; b.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter;
                b.style.color = Theme.Col(on ? ac : Theme.TX2); GearUi.Bg(b, on ? ac : Theme.BG2, on ? 0.2f : 1);
                GearUi.Bd(b, Theme.Col(on ? ac : Theme.TX4, on ? 0.9f : 0.6f));
                float rl = i == 0 ? 4 : 0, rr = i == opts.Length - 1 ? 4 : 0;
                b.style.borderTopLeftRadius = b.style.borderBottomLeftRadius = rl; b.style.borderTopRightRadius = b.style.borderBottomRightRadius = rr;
                r.Add(b);
            }
            return r;
        }
        /// <summary>Nút lệnh Bát Quái có chữ (Đổi Nguyệt Hoa): tắt khi có lý do, bấm thì gọi lệnh, kết quả lên dòng báo</summary>
        Button BqBtn(Game g, string label, System.Func<string> why, System.Func<bool> act, string bg, int size = 12)
        {
            var b = GearUi.Disable(Btn(label, Act(() => { string no = why(); if (no != null || !act()) { Fail(no ?? "Chưa làm được lúc này."); return; } Note = g.BqLastText; }), bg, size), why() == null);
            b.style.marginLeft = 3; return b;
        }

        /// <summary>
        /// Bảng tra của Bát Quái Bảo Điển (baguagaodian.lua): 27 bộ hợp được, mỗi bộ quẻ cần ở bốn ô kèm chẵn lẻ của giới hạn linh khí món đó, khoảng
        /// linh khí, thuộc tính bộ ở cấp 1 và cấp 7; bộ đã đủ bốn món trong người ghi "đủ món"
        /// </summary>
        VisualElement BqBookBox(Game g)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column;
            box.Add(BqSmall("Bốn món Bát Quái đã kích hoạt đúng quái vị, giới hạn linh khí trong khoảng của bộ thì hợp thành bộ ở Công Dã. Quẻ lẻ cần giới hạn linh khí lẻ, quẻ chẵn cần giới hạn chẵn.", GearUi.DIM));
            foreach (var s in BatQuai.SUITS)
            {
                bool full = true; foreach (var it in g.BqSuitPick(s)) if (it == null) full = false;
                var r = new VisualElement(); r.style.marginTop = 6; r.style.paddingTop = 5; r.style.borderTopWidth = 1; r.style.borderTopColor = Theme.Col(Theme.LINE);
                r.Add(GearUi.Lq(s.Name + (full ? " (đủ món)" : ""), full ? 4 : 3, 12, true));
                var q = new List<string>(); for (int p = 0; p < 4; p++) q.Add($"{BatQuai.PART_NAME[p]} {BatQuai.GuaText(s.Gua[p])} ({(BatQuai.GuaOdd(s.Gua[p]) ? "lẻ" : "chẵn")})");
                r.Add(BqSmall(string.Join(", ", q) + $"; linh khí mỗi món {Fmt.Num(s.LkMin)} tới {Fmt.Num(s.LkMax)}.", GearUi.DIM));
                var at = new List<string>();
                foreach (var a in s.Attr) { var ar = Jx2Attrs.Get(Js.Num(a)); if (ar != null) at.Add($"{BatQuai.Text(ar, 1, null)} (cấp 1) tới {BatQuai.Text(ar, 7, null)} (cấp 7)"); }
                r.Add(BqSmall(string.Join("; ", at), Theme.TX2));
                box.Add(r);
            }
            return box;
        }

        /// <summary>Thẻ của dược phẩm đang chọn, nút Uống dùng đúng bình đó (Game.UsePot); chưa uống được thì báo lý do (Game.PotWhy)</summary>
        VisualElement PotCard(Game g, float w)
        {
            string k = potSel.Substring(0, 2); int t = potSel[2] - '0';
            var have = g.C.Pots[k]; bool any = have != null && t < have.Count && have[t] > 0;
            var drink = any ? Btn("Uống", Act(() => { var why = g.PotWhy(k, t); if (why != null || !g.UsePot(k, t)) Fail(why ?? "Chưa uống được lúc này."); }), "#2d3a22", 14) : null;
            // Bán cho tiệm (chủ dự án chốt 31/12/2026): nửa giá Dược sư mỗi bình, chọn số như nút Dùng; Cửu Chuyển không có giá Dược sư nên không bán.
            // Nút Uống, dòng giá, hàng chọn số xếp dọc trong một khối vì các nút của thẻ thuốc nằm chung một hàng ngang
            double price = Economy.PotSellPrice(k, t);
            if (!any || !(price > 0)) return GearUi.PotCard(g, k, t, w, drink);
            var acts = new VisualElement();
            if (drink != null) { drink.style.marginBottom = 6; acts.Add(drink); }
            var pl = Lbl($"Bán cho tiệm: {Fmt.Money(price)} một bình", 12, "#cdbfa6"); pl.style.marginBottom = 3; acts.Add(pl);
            acts.Add(UseRow(have[t], "Bán", n =>
            {
                string why = g.SellPotWhy(k, n, t); double v = why == null ? g.SellPot(k, n, t) : 0;
                if (!(v > 0)) { Fail(why ?? "Chưa bán được lúc này."); return; }
                Note = $"Đã bán {Fmt.Num(n)} {Economy.Pot(k, t).Name}, được {Fmt.Money(v)}.";
            }));
            return GearUi.PotCard(g, k, t, w, acts);
        }

        public override void Render(Game g)
        {
            var c = g.C; Theme.Use(c.Sect);
            if (sel != null && !c.Bag.Contains(sel)) sel = null;
            // Dùng hết viên cuối thì bỏ chọn món hàng đó
            if (goodsSel != null && g.GoodsHave(goodsSel, false) < 1 && g.GoodsHave(goodsSel, true) < 1 && !(g.C.Mats[goodsSel] >= 1)) goodsSel = null;
            if (DevPickFirst && sel == null && c.Bag.Count > 0) sel = c.Bag[0];
            if (DevGoods != null && sel == null && potSel == null) goodsSel = DevGoods;
            SyncBetter(c);
            picked.RemoveWhere(it => !c.Bag.Contains(it));
            if (DevBulk != 0 && bulk == 0) { bulk = DevBulk; for (int i = 0; i < 6 && i < c.Bag.Count; i++) picked.Add(c.Bag[i]); }

            var row = Row(); row.style.alignItems = Align.FlexStart;
            var slots = Jx2Bag.Slots(g);
            // Hàng nút trên của Hành trang JX2: Tự động sắp xếp, Xem trang bị; ô Tách và Bày bán (game không có tách chồng, bày bán) thành
            // Phân giải hàng loạt và Bán hàng loạt, vẽ bằng ấn tiên hiệp cho dễ nhận; bán được ở mọi nơi (Game.Sell). Nút Mở rộng hành trang
            // bỏ vì ba tab túi bên phải thay nó (chủ dự án chốt 29/12/2026). Khóa, Đổi mật mã chưa có nên không đặt
            var tools = new[]
            {
                new Jx2Bag.Tool { Art = "btn_sort", X = 12, Tip = "Tự động sắp xếp", Fn = Act(g.SortBag), On = true },
                new Jx2Bag.Tool { Art = "btn_status", X = 42, Tip = "Xem trang bị", Fn = () => Host.Open("char"), On = true },
                new Jx2Bag.Tool { Icon = "phan_giai_nhanh", X = 72, Tip = "Phân giải hàng loạt: chạm các món để chọn rồi phân giải một lần", Fn = () => Bulk(bulk == 2 ? 0 : 2), On = c.Bag.Count > 0 },
                new Jx2Bag.Tool { Icon = "ban_nhanh", X = 102, Tip = "Bán hàng loạt: chạm các món để chọn rồi bán một lần", Fn = () => Bulk(bulk == 1 ? 0 : 1), On = c.Bag.Count > 0 },
            };
            var main = Jx2Bag.Main(g, K, slots, (s, size) => SlotCell(g, s, size), tools, Host.Close, Host.Refresh);
            row.Add(main.Root);
            // Cột thẻ chi tiết nằm bên trái Hành trang (chủ dự án 26/12/2026)
            if (SideW > 0) { var side = Side(g, SideW, Jx2Bag.H * K); side.style.marginLeft = 0; side.style.marginRight = GAP; row.Insert(0, side); }
            Body.Add(row);
            if (!Sheet && Aside != null) AsideCard(g);
        }

        void Unsel() { sel = null; potSel = null; goodsSel = null; Msg = null; Note = null; Host.Refresh(); }

        /// <summary>
        /// Vùng cuộn của thẻ chi tiết (cột thẻ dạng tờ, modal máy tính) giữ chỗ cuộn khi bảng dựng lại theo g.Rev (Ui.Keep); thứ đang xem là
        /// món, bình hay món hàng đang chọn, chọn món khác thì thẻ về đầu
        /// </summary>
        const string CARD_AREA = "bag.card";
        string CardKey => sel != null ? "i" + Js.Num(sel.Id) : potSel != null ? "p" + potSel : goodsSel != null ? "g" + goodsSel : "";

        /// <summary>
        /// Máy tính: thẻ dạng modal bên trái cửa sổ Hành trang, ngang hàng nút trên của túi, có nút đóng (x): trang bị thì hai thẻ so sánh
        /// (đang mặc, đồ mới kèm nút Mặc, Bán, Phân giải), bình thuốc, món hàng thì thẻ kèm nút Uống, Dùng, Khảm…; đang chọn hàng loạt thì
        /// khung chọn hàng loạt. Dòng báo của thao tác nằm cuối khung; không còn khung nào thì báo bằng lời nhắc giữa màn
        /// </summary>
        void AsideCard(Game g)
        {
            VisualElement box = null; float top = 34 * K, maxH = FrameH - top - 60;
            if (bulk != 0)
            {
                box = GearUi.Modal(bulk == 1 ? "Bán hàng loạt" : "Phân giải hàng loạt", () => Bulk(0), S_CARD + 40);
                var bl = Lbl(BulkLine(g), 13, Theme.TX2); bl.style.whiteSpace = WhiteSpace.Normal; box.Add(bl);
                var bar = BulkBar(g, 36); bar.style.justifyContent = Justify.FlexStart; bar.style.marginTop = 6; box.Add(bar);
                var tip = Lbl("Chạm các trang bị trong hành trang để chọn hoặc bỏ chọn; món đã chọn phủ tối và có dấu tích. Chọn hết bỏ qua món mạnh hơn đồ đang mặc (tam giác xanh) và món đã cường hóa.", 12, Theme.TX3);
                tip.style.whiteSpace = WhiteSpace.Normal; tip.style.marginTop = 8; box.Add(tip);
            }
            else if (sel != null)
            {
                box = GearUi.Modal("So với đồ đang mặc", Unsel, CMP_W + 20);
                var sc = Ui.Keep(GearUi.ScrollMax(maxH), CARD_AREA, CardKey); box.Add(sc); Detail(g, sc, sel);
                // Máy tính: gán trang bị vào hàng ô phím tắt dưới khung chat; bấm ô là mặc vào hay tháo ra (chủ dự án chốt 29/12/2026)
                if (!Quality.Touch && bulk == 0) sc.Add(ObBindRow(g, OVatPham.EquipKey(sel.Id)));
            }
            else if (potSel != null || goodsSel != null)
            {
                box = GearUi.Modal(potSel != null ? "Dược phẩm" : "Vật phẩm", Unsel, S_CARD + 20);
                var sc = Ui.Keep(GearUi.ScrollMax(maxH), CARD_AREA, CardKey); box.Add(sc);
                sc.Add(potSel != null ? PotCard(g, S_CARD) : GoodsCard(g, S_CARD));
                // Máy tính: gán món vào hàng ô phím tắt vật phẩm dưới khung chat
                string obKey = potSel != null ? OVatPham.PotKey(potSel.Substring(0, 2), potSel[2] - '0') : goodsSel;
                if (!Quality.Touch && OVatPham.Bindable(obKey)) sc.Add(ObBindRow(g, obKey));
            }
            string m = Msg ?? Note;
            if (box == null)
            {
                if (!string.IsNullOrEmpty(m)) { App?.Hud?.Toast(m); Msg = null; Note = null; }
                return;
            }
            if (!string.IsNullOrEmpty(m))
            {
                var ml = Lbl(m, 13, Msg != null ? Theme.NG : Theme.OK); ml.style.whiteSpace = WhiteSpace.Normal; ml.style.marginTop = 6; ml.style.flexShrink = 0; box.Add(ml);
            }
            box.style.marginTop = top; Aside.Add(box);
        }

        /// <summary>Ô của một Slot hành trang: trang bị (chọn để xem thẻ, hoặc chọn hàng loạt), dược phẩm, món hàng (chuột phải lên yếu quyết là khảm)</summary>
        VisualElement SlotCell(Game g, Jx2Bag.Slot s, float size)
        {
            if (s.It != null) return BagCell(g, s.It, size);
            if (s.PotK != null)
            {
                string k = s.PotK; int t = s.PotT;
                var pc = GearUi.PotCell(g, k, t, potSel == k + t, () => { if (bulk == 0) PickPot(k, t); }, size);
                if (bulk != 0) pc.style.opacity = 0.5f;
                else DragToBar(pc, OVatPham.PotKey(k, t));
                return pc;
            }
            string id = s.Goods;
            var gc = GearUi.GoodsCell(g, id, goodsSel == id, () => { if (bulk == 0) PickGoods(id); }, size);
            if (bulk != 0) gc.style.opacity = 0.5f;
            else
            {
                if (Jx2Books.JueOfKey(id) > 0) gc.RegisterCallback<PointerUpEvent>(ev => { if (ev.button == 1) JueRight(g, id); });
                // Mọi món đều kéo được: món không gán được thì thả xuống hàng ô sẽ báo lý do (Game.ObBindWhy), trước đây kéo mà không có gì xảy ra
                DragToBar(gc, id);
            }
            return gc;
        }

        /// <summary>Ô bình thuốc, món hàng, trang bị: bấm xuống rồi kéo thả lên hàng ô phím tắt dưới khung chat là gán (HudItemBar.cs, chỉ máy tính)</summary>
        void DragToBar(VisualElement cell, string key)
        {
            if (Quality.Touch) return;
            cell.RegisterCallback<PointerDownEvent>(ev => { if (ev.button == 0) App?.Hud?.ItemDragArm(key); }, TrickleDown.TrickleDown);
        }

        /// <summary>Đang mở hàng chọn ô của nút "Gán phím tắt" trên thẻ món; với bình sinh lực, nội lực: đang gán thuốc nhanh thay cho đúng bình này</summary>
        bool obPick, obQuick;

        /// <summary>
        /// Nút "Gán phím tắt" dưới thẻ dược phẩm, món dùng được (chỉ máy tính, hud.md mục 8): bấm thì hiện 8 ô theo phím 3 tới 0, chọn ô là gán
        /// (Game.ObSet; ô đang có món khác thì thay), ô đang giữ món này tô đậm, bấm lại là gỡ (Game.ObClear). Bình sinh lực, nội lực có thêm lựa chọn
        /// gán thuốc nhanh (tự chọn bình như ô 1, ô 2 mặc định), để gán lại thuốc nhanh đã gỡ
        /// </summary>
        VisualElement ObBindRow(Game g, string key)
        {
            var box = new VisualElement(); box.style.marginTop = 6; box.style.flexShrink = 0;
            string quickKey = OVatPham.IsPot(key, out var pk, out _) && (pk == "hp" || pk == "mp") ? (pk == "hp" ? OVatPham.QUICK_HP : OVatPham.QUICK_MP) : null;
            if (quickKey == null) obQuick = false;
            int at0 = g.ObSlotOf(key);
            box.Add(Btn(at0 >= 0 ? "Gán phím tắt (đang ở phím " + OVatPham.KEYS[at0] + ")" : "Gán phím tắt", () => { obPick = !obPick; Msg = null; Note = null; Host.Refresh(); }, "#2d3a5a", 14));
            if (!obPick) return box;
            if (quickKey != null)
            {
                var mode = new VisualElement(); mode.style.flexDirection = FlexDirection.Row; mode.style.justifyContent = Justify.SpaceBetween; mode.style.marginTop = 3;
                foreach (var (label, on) in new[] { ("Đúng bình này", false), (OVatPham.Name(quickKey), true) })
                {
                    bool v = on; var mb = Btn(label, () => { obQuick = v; Msg = null; Note = null; Host.Refresh(); }, obQuick == v ? "#5a3a18" : "#24201a", 13);
                    mb.style.width = Length.Percent(49); mb.style.marginLeft = mb.style.marginRight = 0; mode.Add(mb);
                }
                box.Add(mode);
                if (obQuick) key = quickKey;
            }
            int at = g.ObSlotOf(key); string name = g.ObName(key);
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.SpaceBetween; row.style.marginTop = 2;
            for (int i = 0; i < OVatPham.N; i++)
            {
                int s = i; string cur = g.ObKey(i);
                var b = Btn(OVatPham.KEYS[i], Act(() =>
                {
                    if (s == at) { g.ObClear(s); Note = "Đã gỡ " + name + " khỏi phím " + OVatPham.KEYS[s] + "."; return; }
                    string why = g.ObSetWhy(s, key); if (why != null || !g.ObSet(s, key)) { Fail(why ?? "Chưa gán được lúc này."); return; }
                    Note = "Đã gán " + name + " vào phím " + OVatPham.KEYS[s] + (cur != "" ? ", thay " + g.ObName(cur) + "." : "."); obPick = false;
                }), s == at ? "#5a3a18" : cur != "" ? "#3a3222" : "#24201a", 14);
                b.style.width = Length.Percent(23); b.style.marginLeft = b.style.marginRight = 0; b.style.marginTop = 3;
                row.Add(b);
            }
            box.Add(row);
            var tip = Lbl((obQuick ? "Thuốc nhanh tự chọn bình hợp lượng đang thiếu như nút thuốc cũ. " : "") + (OVatPham.IsEquip(key, out _) ? "Bấm ô trang bị là mặc vào, thay món cùng chỗ; đang mặc thì tháo ra. " : "") + "Chọn ô để gán, ô tô đậm đang giữ món này và bấm lại là gỡ. Ô sẫm vừa đã có món khác. Cũng kéo được món từ hành trang thả vào hàng ô dưới khung chat; chuột phải lên ô là gỡ.", 11, Theme.TX3);
            tip.style.whiteSpace = WhiteSpace.Normal; tip.style.marginTop = 4; box.Add(tip);
            return box;
        }

        /// <summary>
        /// Cột thẻ cạnh cửa sổ Hành trang, nền tối viền ngọc cho hợp khung JX2: chọn hàng loạt thì dòng tổng và các nút Chọn hết, Bỏ chọn,
        /// Bán/Phân giải, Thôi; xem một món thì thẻ so sánh (máy tính hai thẻ cạnh nhau, dạng tờ một cột cuộn, nút ghim đáy); chưa chọn gì
        /// thì lời dặn và nút Lấy đồ (thử). Dòng báo ở đáy cột.
        /// </summary>
        VisualElement Side(Game g, float w, float h)
        {
            var c = g.C;
            var col = new VisualElement(); col.style.width = w; col.style.height = h; col.style.flexShrink = 0; col.style.marginLeft = GAP;
            col.style.backgroundColor = new UnityEngine.Color(0.04f, 0.08f, 0.09f, 1);
            col.style.borderLeftWidth = col.style.borderRightWidth = col.style.borderTopWidth = col.style.borderBottomWidth = 1;
            col.style.borderLeftColor = col.style.borderRightColor = col.style.borderTopColor = col.style.borderBottomColor = C("#3f6e6a");
            Radius(col, 4); col.style.paddingLeft = col.style.paddingRight = 8; col.style.paddingTop = col.style.paddingBottom = 8;
            float cw = w - 18;
            if (bulk != 0)
            {
                var head = Lbl(bulk == 1 ? "Bán hàng loạt" : "Phân giải hàng loạt", 16, bulk == 1 ? Theme.BON : Theme.NG, true); col.Add(head);
                var bl = Lbl(BulkLine(g), 13, Theme.TX2); bl.style.whiteSpace = WhiteSpace.Normal; bl.style.marginTop = 4; col.Add(bl);
                var bar = BulkBar(g, Sheet ? 30 : 36); bar.style.justifyContent = Justify.FlexStart; bar.style.marginTop = 6; col.Add(bar);
                string t = "Chạm các trang bị trong hành trang để chọn hoặc bỏ chọn; món đã chọn phủ tối và có dấu tích. Chọn hết bỏ qua món mạnh hơn đồ đang mặc (tam giác xanh) và món đã cường hóa.";
                var tip = Lbl(t, 12, Theme.TX3); tip.style.whiteSpace = WhiteSpace.Normal; tip.style.marginTop = 8; col.Add(tip);
            }
            else if (sel != null)
            {
                if (Narrow)
                {
                    var rsc = Ui.Keep(Scroll(), CARD_AREA, CardKey); rsc.verticalScroller.style.width = 6; rsc.style.flexGrow = 1; rsc.style.flexShrink = 1; rsc.style.minHeight = 0;
                    col.Add(rsc); SheetDetail(g, col, rsc, sel, cw);
                }
                else { var sc = Ui.Keep(GearUi.ScrollMax(h - 40), CARD_AREA, CardKey); sc.style.flexGrow = 1; col.Add(sc); Detail(g, sc, sel); }
            }
            else if (potSel != null || goodsSel != null)
            {
                var sc = Ui.Keep(Scroll(), CARD_AREA, CardKey); sc.verticalScroller.style.width = 6; sc.style.flexGrow = 1; sc.style.flexShrink = 1; sc.style.minHeight = 0; col.Add(sc);
                GearUi.ArtScale = Narrow ? 0.6f : 1f;
                try { sc.Add(potSel != null ? PotCard(g, cw) : GoodsCard(g, cw)); } finally { GearUi.ArtScale = 1; }
            }
            else
            {
                Hint(col, c.Bag.Count == 0 ? "Hành trang chưa có trang bị. Đánh quái để nhặt đồ." : "Chọn một món trong hành trang để xem thẻ đồ và so với món cùng ô đang mặc.");
                // Nút có chữ cho hai chế độ chọn hàng loạt (cùng việc với hai ấn ở hàng nút trên của Hành trang) và nút lấy đồ thử
                var tools = Row(true); tools.style.marginTop = 8; tools.style.alignItems = Align.FlexStart;
                if (c.Bag.Count > 0)
                {
                    tools.Add(UiIcons.Tile("ban_nhanh", "Bán hàng loạt", () => Bulk(1), 34, "Chạm các món để chọn rồi bán một lần"));
                    tools.Add(UiIcons.Tile("phan_giai_nhanh", "Phân giải hàng loạt", () => Bulk(2), 34, "Chạm các món để chọn rồi phân giải một lần"));
                }
                tools.Add(UiIcons.Tile("qua", "Lấy đồ (thử)", () => { g.TestKit(); g.TestPouches(); }, 34));
                col.Add(tools);
            }
            if (!string.IsNullOrEmpty(Msg) || !string.IsNullOrEmpty(Note))
            {
                var m = Lbl(Msg ?? Note, 13, Msg != null ? Theme.NG : Theme.OK); m.style.whiteSpace = WhiteSpace.Normal; m.style.marginTop = 6; m.style.flexShrink = 0;
                col.Add(m);
            }
            return col;
        }

        /// <summary>Thẻ "Đồ mới" (chênh lệch so với đồ đang mặc) rồi thẻ "Đang mặc" thu gọn, cuộn chung; nút to ghim ở đáy cột</summary>
        void SheetDetail(Game g, VisualElement col, ScrollView sc, Item it, float cw)
        {
            var c = g.C;
            // Nga Mi buff: món chỉ Nga Mi mặc được thì thẻ so với món Nga Mi đang mặc, lực chiến của Nga Mi, điều kiện mặc theo Nga Mi (GearUi.Who)
            var nm = NmOnly(g, it) ? g.NmChar : null; var who = nm ?? c;
            var cur = who.Equip[Items.EquipSlot(who.Equip, it)];
            double power = nm != null ? Chars.PowerWith(nm, it) - Chars.CharPower(nm) : Chars.PowerWith(c, it) - powerNow;
            GearUi.ArtScale = 0.5f; GearUi.Who = nm;
            try
            {
                sc.Add(GearUi.Card(g, it, cur != null ? "Đồ mới" : "Ô đang trống", false, true, cur, power, cw));
                if (cur != null) { var gap = GearUi.El(); gap.style.height = 8; sc.Add(gap); sc.Add(GearUi.Card(g, cur, nm != null ? "Nga Mi đang mặc" : "Đang mặc", true, false, null, null, cw)); }
            }
            finally { GearUi.ArtScale = 1; GearUi.Who = null; }
            // Kim Xà, Văn Sức không phân giải: không ghi số tinh thiết
            if (Items.CanDismantle(it)) { var info = Lbl($"Phân giải được {Fmt.Num(Items.IronYield(it))} tinh thiết.", 12, Theme.TX4); info.style.marginTop = 6; sc.Add(info); }

            var acts = Row(); acts.style.flexShrink = 0; acts.style.marginTop = 6;
            void Add(Button b) { b.style.height = S_ACT; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.fontSize = 13; acts.Add(b); }
            // Nga Mi buff (docs/thiet-ke/buff-nga-mi.md): món chỉ Nga Mi mặc được thì nút Mặc thành Nga Mi mặc; cả hai mặc được thì nút Mặc cho Nga
            // Mi nằm hàng riêng phía trên, để hàng nút không quá bốn nút mà chữ bị bẻ dọc
            bool nmOk = g.NmCanEquip(it), mainOk = Chars.EquipWhy(c, it) == null; VisualElement nmRow = null;
            // Chữ dài hơn các nút khác nên nút rộng hơn, để không bẻ thành ba dòng
            if (nmOk && !mainOk) { var wb = GearUi.BtnMain("Nga Mi mặc", Act(() => NmWear(g, it))); Add(wb); wb.style.flexGrow = 1.4f; }
            else Add(GearUi.BtnMain(cur != null ? "Mặc thay" : "Mặc", Act(() =>
            {
                g.Equip(it);
                if (c.Bag.Contains(it)) Fail(Chars.EquipWhy(c, it) is string ew && ew.StartsWith("Không thể đeo") ? ew : "Không mặc được món này. " + (Chars.EquipWhy(c, it) ?? "")); else { sel = null; Note = "Đã mặc " + Items.ItemName(it) + "."; }
            })));
            if (nmOk && mainOk)
            {
                nmRow = Row(); nmRow.style.flexShrink = 0; nmRow.style.marginTop = 6;
                var nb = GearUi.BtnSub("Mặc cho Nga Mi", Act(() => NmWear(g, it))); nb.style.height = S_ACT; nb.style.flexGrow = 1; nb.style.fontSize = 13; nmRow.Add(nb);
            }
            // Ngoại trang không bán (docs/thiet-ke/thoi-trang.md mục 2): món vĩnh viễn thì thu vào Tủ áo
            if (ThoiTrang.Is(it)) { if (g.TtStoreWhy(it) == null) Add(GearUi.BtnSub("Thu vào tủ áo", Act(() => { if (g.TtStore(it)) { sel = null; Note = "Đã thu vào Tủ áo Thiên Biến Tiếu."; } else Fail(g.TtStoreWhy(it) ?? "Chưa thu được."); }))); }
            else Add(GearUi.BtnSub("Bán", Act(() =>
                {
                    double p = Items.SellPrice(it);
                    if (g.Sell(it)) { sel = null; Note = $"Đã bán, được {Fmt.Money(p)}."; } else Fail("Không bán được món này.");
                })));
            // Kim Xà không phân giải (Items.CanDismantle)
            if (Items.CanDismantle(it)) Add(GearUi.BtnDanger("Phân giải", Act(() =>
            {
                double n = Items.IronYield(it);
                if (g.Dismantle(it)) { sel = null; Note = $"Phân giải xong, được {Fmt.Num(n)} tinh thiết."; } else Fail("Không phân giải được món này.");
            })));
            if (nmRow != null) col.Add(nmRow);
            col.Add(acts);
        }

        /// <summary>Món này chỉ Nga Mi mặc được (nhân vật chính thì không): thẻ đồ so với đồ, lực chiến của Nga Mi</summary>
        static bool NmOnly(Game g, Item it) => g.NmCanEquip(it) && Chars.EquipWhy(g.C, it) != null;
        /// <summary>Mặc món cho Nga Mi (Game.NmEquip): món đang mặc ở ô đó của Nga Mi về Túi đồ</summary>
        void NmWear(Game g, Item it)
        {
            var w = g.NmEquip(it);
            if (w != null) Fail(w); else { sel = null; Note = "Nga Mi " + g.NmChar.Name + " đã mặc " + Items.ItemName(it) + "."; }
        }

        static void Hint(VisualElement col, string t)
        {
            var box = GearUi.El(); GearUi.Bg(box, Theme.BG1, 0.8f); GearUi.Bd(box, Theme.Col(Theme.LINE)); Radius(box, 3);
            box.style.height = 220; box.style.justifyContent = Justify.Center; box.style.paddingLeft = box.style.paddingRight = 24;
            var l = Lbl(t, 13, Theme.TX3); l.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; box.Add(l);
            col.Add(box);
        }

        /// <summary>Hai thẻ cạnh nhau: trái "Đang mặc" thu gọn, mũi tên, phải "Đồ mới" đầy đủ kèm nút</summary>
        void Detail(Game g, VisualElement col, Item it)
        {
            var c = g.C;
            // Nga Mi buff: món chỉ Nga Mi mặc được thì so với món Nga Mi đang mặc, lực chiến, điều kiện mặc theo Nga Mi (GearUi.Who)
            var nm = NmOnly(g, it) ? g.NmChar : null; var who = nm ?? c;
            var cur = who.Equip[Items.EquipSlot(who.Equip, it)];
            var row = GearUi.Cols(); row.style.justifyContent = Justify.Center;
            GearUi.Who = nm;
            try { DetailCards(g, col, it, c, nm, cur, row); } finally { GearUi.Who = null; }
        }
        void DetailCards(Game g, VisualElement col, Item it, LacKiem.Sim.Char c, LacKiem.Sim.Char nm, Item cur, VisualElement row)
        {
            if (cur != null) row.Add(GearUi.Card(g, cur, nm != null ? "Nga Mi đang mặc" : "Đang mặc", true, false, null, null, CUR_W));
            else
            {
                var e = GearUi.El(); e.style.width = CUR_W; e.style.height = 160; GearUi.Bg(e, Theme.BG1, 0.8f); GearUi.Bd(e, Theme.Col(Theme.LINE)); Radius(e, 3);
                e.style.justifyContent = Justify.Center;
                var h = GearUi.Cap("Đang mặc", Theme.TX3, 10); h.style.marginBottom = 6; e.Add(h);
                var l = Lbl("Ô " + Items.SLOT_NAME[it.Slot].ToLowerInvariant() + " đang trống", 12, Theme.TX4); l.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; e.Add(l);
                row.Add(e);
            }

            var mid = GearUi.El(); mid.style.width = 26; mid.style.alignItems = Align.Center; mid.style.marginTop = 120;
            var arrow = GearUi.Tri(2, 16, Theme.Col(Theme.TX3)); arrow.style.marginBottom = 4; mid.Add(arrow); var sv = Lbl("so với", 9, Theme.TX4); sv.style.unityTextAlign = UnityEngine.TextAnchor.MiddleCenter; mid.Add(sv);
            row.Add(mid);

            var acts = new List<VisualElement>();
            // Nga Mi buff: món chỉ Nga Mi mặc được thì nút Mặc thành Nga Mi mặc; cả hai mặc được thì thêm nút của Nga Mi. Thẻ hẹp nên chữ ngắn
            bool nmOk = g.NmCanEquip(it), mainOk = Chars.EquipWhy(c, it) == null;
            if (nmOk && !mainOk) acts.Add(GearUi.BtnMain("Nga Mi mặc", Act(() => NmWear(g, it))));
            else acts.Add(GearUi.BtnMain(cur != null ? "Mặc thay" : "Mặc", Act(() =>
            {
                g.Equip(it);
                if (c.Bag.Contains(it)) Fail(Chars.EquipWhy(c, it) is string ew && ew.StartsWith("Không thể đeo") ? ew : "Không mặc được món này. " + (Chars.EquipWhy(c, it) ?? "")); else { sel = null; Note = "Đã mặc " + Items.ItemName(it) + "."; }
            })));
            if (nmOk && mainOk) acts.Add(GearUi.BtnSub("Nga Mi mặc", Act(() => NmWear(g, it))));
            // Ngoại trang không bán: món vĩnh viễn thì thu vào Tủ áo
            if (ThoiTrang.Is(it)) { if (g.TtStoreWhy(it) == null) acts.Add(GearUi.BtnSub("Thu vào tủ áo", Act(() => { if (g.TtStore(it)) { sel = null; Note = "Đã thu vào Tủ áo Thiên Biến Tiếu."; } else Fail(g.TtStoreWhy(it) ?? "Chưa thu được."); }))); }
            else acts.Add(GearUi.BtnSub("Bán", Act(() =>
                {
                    double p = Items.SellPrice(it);
                    if (g.Sell(it)) { sel = null; Note = $"Đã bán, được {Fmt.Money(p)}."; } else Fail("Không bán được món này.");
                })));
            // Kim Xà không phân giải (Items.CanDismantle)
            if (Items.CanDismantle(it)) acts.Add(GearUi.BtnDanger("Phân giải", Act(() =>
            {
                double n = Items.IronYield(it);
                if (g.Dismantle(it)) { sel = null; Note = $"Phân giải xong, được {Fmt.Num(n)} tinh thiết."; } else Fail("Không phân giải được món này.");
            })));
            double power = nm != null ? Chars.PowerWith(nm, it) - Chars.CharPower(nm) : Chars.PowerWith(c, it) - powerNow;
            row.Add(GearUi.Card(g, it, cur != null ? "Đồ mới" : "Ô đang trống", false, true, cur, power, NEW_W, acts.ToArray()));
            // Card cho mọi nút rộng bằng nhau; nút Nga Mi mặc chữ dài hơn nên rộng hơn (đặt sau Card để đè)
            if (nm != null && acts.Count > 0) acts[0].style.flexGrow = 1.6f;
            col.Add(row);

            if (!Items.CanDismantle(it)) return;
            var info = Lbl($"Phân giải được {Fmt.Num(Items.IronYield(it))} tinh thiết.", 11, Theme.TX4);
            info.style.marginTop = 6; info.style.unityTextAlign = UnityEngine.TextAnchor.MiddleRight; col.Add(info);
        }
    }
}
