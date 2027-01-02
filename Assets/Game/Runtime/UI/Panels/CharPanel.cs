using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Nhân vật (p_char của panels.ts, giao-dien/trang-bi.md mục 2): lực chiến ở trên, 6 ô trang bị hai cột quanh khung chân dung
    /// (trái: vũ khí, nón, áo; phải: giày, ngọc bội, nhẫn), dưới là phái, cấp, loại vũ khí dùng được, kinh nghiệm, tổng chỉ số từ đồ.
    /// Máy tính (chủ dự án 25/12/2026): sát lề trái, cao bằng Túi đồ; hai tab Trang bị và Tin tức (ba loại điểm, hành trình); hai nút
    /// Thuộc tính, Tiềm năng trên khung chân dung bật bảng bên phải (Aside); bấm ô trang bị thì thẻ đồ modal ở cùng chỗ, kèm nút Tháo ra.
    /// Màn hình rộng thì Túi đồ mở kèm bên phải (PanelHost). Dạng tờ (điện thoại, chủ dự án 26/12/2026: "dọc hay ngang thì hình nhân vật
    /// + items cũng phải lớn và là phần hiển thị chủ đạo"): chân dung 3D và mười ô trang bị to là khối chính; các phần còn lại (Tiềm năng,
    /// Chỉ số, Danh vọng, Văn Sức, Ngoại trang) là tab mở ở khu còn lại, màn ngang bên phải chân dung, màn dọc dưới chân dung (RenderSheet).
    /// </summary>
    public sealed partial class CharPanel : GearPanelBase
    {
        public override string Id => "char";
        public override string Title => "Nhân vật";
        public override Key? Hotkey => Key.F3; // như VL2; C là phím tắt chiêu
        public override float Width => 540;
        public override string Companion => "bag";
        /// <summary>Tờ: tab Nhân vật | Túi đồ | Nga Mi (NgaMiPanel)</summary>
        public override string[] SheetGroup => NgaMiPanel.GROUP;
        public override bool Themed => true;
        public override bool SheetFill => true;
        public override bool Dense => true;
        public override Vector2 SheetBox => Tall ? new Vector2(0, S_TH) : new Vector2(S_W, S_H);
        /// <summary>Máy tính (chủ dự án 25/12/2026): sát lề trái, đè lên HUD, cao bằng Túi đồ (BagPanel.PairH)</summary>
        public override bool Edges => true;
        public override float FrameH => BagPanel.PairH(Host);

        /// <summary>Ô trang bị của bảng máy tính và khoảng dành cho tên ô bên dưới: bốn hàng 4 × (60 + 18) − 8 = 304, bản ba hàng cũ là 3 × (68 + 24) − 8 = 268</summary>
        const float SLOT = 60, ROW_GAP = 18;
        /// <summary>
        /// Dạng tờ (đơn vị tờ, 0,8 px CSS): màn ngang cỡ cửa sổ S_W × S_H, khối nhân vật bên trái rộng S_HERO; màn dọc cao S_TH, khối nhân
        /// vật chiếm cả bề ngang ở trên. Ô trang bị S_SLOT (màn dọc S_SLOT_T), tên ô cao S_SLOT_LBL dưới ô; chiều cao một dòng chỉ số, nút
        /// hành động của thẻ đồ, bề rộng thẻ đồ ở khu tab
        /// </summary>
        const float S_W = 980, S_H = 540, S_HERO = 450, S_TH = 1060, S_SLOT = 60, S_SLOT_T = 72, S_SLOT_LBL = 14, S_LINE = 14, S_ACT = 34, S_CARD = 380;
        /// <summary>Tab đang mở ở khu còn lại của tờ: "attr" Tiềm năng, "stat" Chỉ số, "pts" Danh vọng, "vs" Văn Sức, "tt" Ngoại trang</summary>
        string stab = "attr";
        /// <summary>Loại điểm đang mở bảng bậc: "fame", "sumon", "merit"; null là không mở</summary>
        string ptSel;
        static readonly string[] PT_IDS = { "fame", "sumon", "merit" };
        /// <summary>Ba danh vọng phe Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai (Game.DanhVong.cs), hàng sau ba loại điểm</summary>
        static readonly string[] DV_IDS = { "dv0", "dv1", "dv2" };
        const string PT_GOLD = "#e8c56a", PT_NAME = "#f0d9a0", SIDE_TONG = "#d8432f", SIDE_LIEU = "#3d6fd1";
        /// <summary>
        /// Sáu ô JX2 (22/12/2026) cộng ba ô Kim Xà (docs/thiet-ke/kim-xa.md): cột trái vũ khí, mão, áo, hạ y, giày; cột phải hai ô trang sức,
        /// áo choàng, huy chương và ô thú cưỡi (MountUi.SLOT)
        /// </summary>
        static readonly string[] LEFT = { "weapon", "helm", "armor", "pants", "foot" }, RIGHT = { "ring", "pendant", "cape", "badge", MountUi.SLOT };

        string sel;
        /// <summary>Chỉ để chụp soi (DevShot "char+"): mở bảng là chọn sẵn ô thú cưỡi</summary>
        public static bool DevMount;
        /// <summary>Chỉ để chụp soi (DevShot "char_kx+"): mở bảng là chọn sẵn ô này nếu đang mặc món</summary>
        public static string DevSlot;
        /// <summary>Chỉ để chụp soi (DevShot "char_tab_&lt;tab&gt;"): mở bảng là mở sẵn tab này ở khu còn lại của tờ</summary>
        public static string DevTab;
        /// <summary>Chân dung 3D (WorldView dựng một lần); null khi không có HeroKit thì vẽ bóng người</summary>
        Portrait3D Pv => App != null && App.View != null ? App.View.Portrait : null;

        public override void OnOpen(Game g) { base.OnOpen(g); App?.View?.NmPortraitBuilt?.Show(false); Pv?.Show(true); }
        public override void OnClose() => Pv?.Show(false);
        public override void Frame(Game g) => Pv?.Draw(g, Time.unscaledDeltaTime);

        public override void Render(Game g)
        {
            var c = g.C; var s = g.Player.St; var sd = Skills.SECTS[c.Sect]; Theme.Use(c.Sect); var tone = Theme.Cur;
            if (DevMount && g.CurMount != null) sel = MountUi.SLOT;
            if (DevSlot != null && g.C.Equip[DevSlot] != null) sel = DevSlot;
            if (DevTab != null) { stab = DevTab; DevTab = null; }
            if (sel != null && (sel == MountUi.SLOT ? g.CurMount == null : c.Equip[sel] == null)) sel = null;
            if (Sheet) { RenderSheet(g); return; }
            var col = GearUi.El();

            /* ---- Hai tab: Trang bị, Tin tức (danh vọng, sư môn, công trạng, hành trình) ---- */
            var tabs = Row(); tabs.style.marginBottom = 6;
            tabs.Add(GearUi.Tab("Trang bị", tab == 0, () => { tab = 0; Host.Refresh(); }));
            tabs.Add(GearUi.Tab("Tin tức", tab == 1, () => { tab = 1; Host.Refresh(); }));
            // Nga Mi buff: bảng riêng NgaMiPanel, mở thay bảng này (Túi đồ vẫn kèm bên phải)
            if (g.NmShown) tabs.Add(GearUi.Tab("Nga Mi", false, () => Host.Open("ngami")));
            col.Add(tabs);
            if (tab == 1) News(g, col); else Gear(g, col, sd, tone);
            Body.Add(col);
            // Dòng báo nằm trong thẻ nổi khi thẻ đang mở (Tháo ra, cộng tiềm năng), không thì cuối bảng
            if (Aside == null || !AsideCard(g, sd)) AddMsg();
        }

        /// <summary>Tab đang xem của bảng máy tính: 0 Trang bị, 1 Tin tức</summary>
        int tab;
        /// <summary>Bảng bật bên cạnh (nút trên khung chân dung): "stat" Thuộc tính, "attr" Tiềm năng; null là đóng</summary>
        string fly;

        /// <summary>
        /// Tab Trang bị: lực chiến, 10 ô quanh chân dung (trên chân dung hai nút Thuộc tính, Tiềm năng bật bảng bên cạnh), Văn Sức, phái,
        /// cấp, kinh nghiệm, trùng sinh, tổng chỉ số từ đồ
        /// </summary>
        void Gear(Game g, VisualElement scroll, SectDef sd, Theme.Tone tone)
        {
            var c = g.C;
            /* ---- Lực chiến ---- */
            var pw = GearUi.El(); pw.style.alignItems = Align.Center; pw.style.marginBottom = 6;
            var pn = Lbl(Fmt.Num(g.Power()), 32, Theme.TX1, true); pn.style.unityTextAlign = TextAnchor.MiddleCenter; pw.Add(pn);
            pw.Add(GearUi.Cap("Lực chiến", Theme.TX3, 11, 3));
            scroll.Add(pw);

            /* ---- 10 ô quanh chân dung: cột trái năm ô (quần ngay dưới áo), cột phải năm ô ---- */
            var mid = Row(); mid.style.alignItems = Align.FlexStart; mid.style.justifyContent = Justify.SpaceBetween;
            mid.Add(SlotCol(g, LEFT));
            var pf = Portrait(c, sd, tone);
            // Hai nút bật bảng bên cạnh ở góc trên phải khung chân dung (như nút Thuộc tính của bảng nhân vật JX2), rồi nút mở bảng Kinh mạch
            // (chủ dự án 31/12/2026 không thấy bảng này: trước đó chỉ mở được ở Nhạc Bất Quần, Hoa Sơn)
            var fb = GearUi.El(); Abs(fb, null, 48, 4, null); fb.style.alignItems = Align.Center;
            fb.Add(FlyBtn("chi_so", "Thuộc tính", "stat"));
            fb.Add(FlyBtn("tiem_nang", c.AttrPts > 0 ? $"Tiềm năng ({Fmt.Num(c.AttrPts)})" : "Tiềm năng", "attr"));
            fb.Add(KmBtn(40));
            fb.Add(DhBtn(40));
            pf.Add(fb);
            mid.Add(pf);
            mid.Add(SlotCol(g, RIGHT));
            scroll.Add(mid);
            /* ---- Văn Sức: hàng năm ô và điểm công, thủ năm hệ (docs/thiet-ke/van-suc.md mục 6) ---- */
            var vsb = VsBlock(g, VsMode.Desk); vsb.style.marginTop = 6; scroll.Add(vsb);
            /* ---- Ngoại trang: ba ô nón, áo, quần và nút Hiển thị ngoại trang (docs/thiet-ke/thoi-trang.md mục 11) ---- */
            var ttb = TtBlock(g, VsMode.Desk); ttb.style.marginTop = 6; scroll.Add(ttb);
            /* ---- Bộ đồ đang mặc (sư môn, chiến trường…): bộ nào, mấy món, bật mấy dòng ---- */
            var sb = SuitBlock(g, true); if (sb != null) { sb.style.marginTop = 6; scroll.Add(sb); }

            /* ---- Phái, cấp, vũ khí dùng được ---- */
            var info = Row(true); info.style.justifyContent = Justify.SpaceBetween; info.style.marginTop = 8;
            info.Add(Lbl($"{sd?.Name ?? c.Sect} · cấp {Fmt.Num(c.Lvl)}" + (c.Lvl >= World.LEVEL_MAX ? " (tối đa)" : ""), 14, Theme.TX1, true));
            info.Add(Lbl("Vũ khí dùng được: " + WeaponTypes(c), 12, Theme.TX3));
            scroll.Add(info);

            /* ---- Kinh nghiệm, trùng sinh ---- */
            double need = World.XpNeed(c.Lvl, c.Rebirth);
            var xr = Row(); xr.style.marginTop = 6;
            var xl = Lbl("Kinh nghiệm", 11, Theme.TX3); xl.style.width = 78; xr.Add(xl);
            xr.Add(GearUi.Bar(c.Lvl >= World.LEVEL_MAX ? 1 : (float)(need > 0 ? c.Xp / need : 0), Theme.Col(tone.Ac2), 5));
            var xv = Lbl(c.Lvl >= World.LEVEL_MAX ? "  đã đầy" : $"  {Fmt.Short(c.Xp)} / {Fmt.Short(need)}", 11, Theme.TX2); xv.style.flexShrink = 0; xr.Add(xv);
            scroll.Add(xr);
            var rb = Lbl($"Trùng sinh {Fmt.Num(c.Rebirth)} lần", 11, Theme.TX3); rb.style.marginTop = 2;
            // Nút Thương Hải Châu (btnLeftPearl của JX2) cạnh dòng trùng sinh
            var rr = Row(); rr.style.justifyContent = Justify.SpaceBetween; rr.style.alignItems = Align.Center; rr.Add(rb); var rbt = Row(); rbt.style.alignItems = Align.Center; rbt.Add(DungLuyenPanel.OpenBtn(Host, 26)); rbt.Add(PearlPanel.OpenBtn(Host, 30, true)); rr.Add(rbt); scroll.Add(rr);

            /* ---- Tổng chỉ số JX2 từ đồ: sát thương vũ khí, ngoại phòng, nội phòng ---- */
            var eq = FromGear(c);
            var boxes = Row(); boxes.style.marginTop = 8; boxes.style.alignItems = Align.Stretch;
            boxes.Add(StatBox("Ngoại công vũ khí", Range(eq.PMin, eq.PMax))); boxes.Add(StatBox("Ngoại phòng từ đồ", Fmt.Num(eq.PDef))); boxes.Add(StatBox("Nội phòng từ đồ", Fmt.Num(eq.MDef)));
            scroll.Add(boxes);
        }

        /// <summary>Tab Tin tức: ba loại điểm (danh vọng, sư môn, công trạng; chạm một hàng thì mở bảng bậc ngay dưới), rồi hành trình</summary>
        void News(Game g, VisualElement scroll)
        {
            /* ---- Ba loại điểm (docs/thiet-ke/giao-dien/diem-va-tui.md mục 7.1) ---- */
            scroll.Add(GearUi.SecHead("Danh vọng, sư môn, công trạng"));
            var pts = GearUi.El(); pts.style.marginTop = 4;
            foreach (var id in PT_IDS) pts.Add(PointRow(g, id, false));
            foreach (var id in DV_IDS) pts.Add(PointRow(g, id, false));
            scroll.Add(pts);
            if (ptSel != null) scroll.Add(TierTable(g, ptSel, false));
            /* ---- Tinh lực (Data/TinhLuc.cs): vé vào phó bản, mỗi 10 phút hồi 1 điểm ---- */
            double tlMax = g.TinhLucMax, tlNext = g.TinhLucNext;
            scroll.Add(GearUi.SecHead("Tinh Lực", tlMax > 0 ? Fmt.Num(g.TinhLucNow) + " / " + Fmt.Num(tlMax) : "chưa có"));
            scroll.Add(UiB.Note(tlMax <= 0 ? "Cấp " + Fmt.Num(TinhLuc.LVL_MIN) + " trở lên mới có Tinh Lực, dùng làm vé vào phó bản."
                : "Mỗi 10 phút hồi phục 1 điểm Tinh Lực, kể cả lúc rời game" + (tlNext > 0 ? $"; điểm kế sau {Fmt.Dur(tlNext)}" : "; đang đầy") + ". Vạn Kiếm Trũng tốn 15, Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung tốn 20 mỗi lượt.", 12));
            /* ---- Hành trình ---- */
            scroll.Add(GearUi.SecHead("Hành trình"));
            var hg = Grid2();
            Journey(g, hg, 49);
            scroll.Add(hg);
        }

        /// <summary>Nút bật, tắt bảng bên cạnh: ấn tiên hiệp kèm chữ nhỏ, sáng nền khi bảng đó đang mở</summary>
        Button FlyBtn(string icon, string caption, string id)
        {
            var b = UiIcons.Tile(icon, caption, () => { fly = fly == id ? null : id; sel = null; Msg = null; Note = null; Host.Refresh(); }, 40);
            b.style.marginBottom = 6; Radius(b, 4);
            if (fly == id) { GearUi.Bg(b, Theme.BG3, 0.95f); GearUi.Bd(b, Theme.Col(Theme.Cur.Ac, 0.8f)); }
            else GearUi.Bg(b, Theme.BG0, 0.7f);
            return b;
        }

        /// <summary>Nút mở bảng Kinh mạch (KinhMachPanel) ở bảng Nhân vật, ấn luyen_ky như ấn "Bảng Kinh mạch" ở Nhạc Bất Quần</summary>
        Button KmBtn(float size)
        {
            var b = UiIcons.Tile("luyen_ky", "Kinh mạch", () => { Msg = null; Note = null; Host.Open("kinhmach"); }, size);
            b.style.marginBottom = 6; Radius(b, 4); GearUi.Bg(b, Theme.BG0, 0.7f);
            return b;
        }

        /// <summary>Nút mở bảng Danh hiệu (DanhHieuPanel, docs/thiet-ke/giao-dien/danh-hieu.md mục 4), ấn danh_hieu, dưới nút Kinh mạch</summary>
        Button DhBtn(float size)
        {
            var b = UiIcons.Tile("danh_hieu", "Danh hiệu", () => { Msg = null; Note = null; Host.Open(DanhHieuPanel.ID); }, size);
            b.style.marginBottom = 6; Radius(b, 4); GearUi.Bg(b, Theme.BG0, 0.7f);
            return b;
        }

        static string WeaponTypes(LacKiem.Sim.Char c)
        {
            var wt = ""; var ts = Chars.WeaponTypesOf(c);
            for (int i = 0; i < ts.Count; i++) { var w = Equipment.WEAPON_TYPES[ts[i]]; wt += (i > 0 ? ", " : "") + (w != null ? w.Name.ToLowerInvariant() : ts[i]); }
            return wt;
        }

        /// <summary>
        /// Lớp nổi bên phải bảng (máy tính): bấm ô trang bị thì thẻ đồ dạng modal có nút đóng (x) và nút Tháo ra; bấm ô thú cưỡi thì thẻ
        /// ngựa; không thì bảng Thuộc tính hay Tiềm năng nếu đang bật (nút trên khung chân dung). true là dòng báo đã nằm trong thẻ
        /// </summary>
        bool AsideCard(Game g, SectDef sd)
        {
            var c = g.C; float maxH = FrameH > 0 ? FrameH - 70 : 600;
            void Unsel() { sel = null; Msg = null; Note = null; Host.Refresh(); }
            VisualElement box;
            if (sel == MountUi.SLOT) { box = GearUi.Modal(MountUi.NAME, Unsel, 320); box.Add(MountCard(g, 300)); }
            else if (sel != null)
            {
                var it = c.Equip[sel]; var k = sel;
                box = GearUi.Modal("Đang mặc", Unsel, 290);
                box.Add(GearUi.Card(g, it, "Đang mặc", false, false, null, null, 270, GearUi.BtnDanger("Tháo ra", Act(() => Unequip(g, k)))));
            }
            else if (fly == "stat")
            {
                box = GearUi.Modal("Thuộc tính", () => { fly = null; Host.Refresh(); }, 320);
                var sc = GearUi.ScrollMax(maxH); box.Add(sc); KeepY(sc, "fly:stat");
                var sg = GearUi.El(); sg.style.flexDirection = FlexDirection.Row; sg.style.flexWrap = Wrap.Wrap;
                StatList(g, sg, 100); sc.Add(sg);
                sc.Add(GearUi.SecHead("Từ trang bị"));
                var eq = FromGear(c);
                sc.Add(Line("Ngoại công vũ khí", Range(eq.PMin, eq.PMax))); sc.Add(Line("Nội công vũ khí", Range(eq.MMin, eq.MMax)));
                sc.Add(Line("Ngoại phòng từ đồ", Fmt.Num(eq.PDef))); sc.Add(Line("Nội phòng từ đồ", Fmt.Num(eq.MDef)));
                sc.Add(Line("Vũ khí dùng được", WeaponTypes(c)));
            }
            else if (fly == "attr")
            {
                box = GearUi.Modal("Tiềm năng", () => { fly = null; Host.Refresh(); }, 340);
                var sc = GearUi.ScrollMax(maxH); box.Add(sc);
                var ah = GearUi.SecHead(c.AttrPts > 0 ? $"{Fmt.Num(c.AttrPts)} điểm chưa cộng" : "Đã cộng hết điểm", null);
                if (CanResetAttrs(g)) { var sp = GearUi.El(); sp.style.flexGrow = 1; ah.Add(sp); ah.Add(ResetBtn(g)); }
                sc.Add(ah); sc.Add(PotNote(g));
                // Chín tiềm năng nhận điểm tự phân (Attrs.Allocatable: năm tiềm năng JX2, Khí Hải, Ý Chí, Linh Thức, Thân Ảnh); dưới mỗi tiềm năng là lời giải thích theo nhánh
                foreach (var k in Attrs.ATTR_IDS)
                    if (Attrs.Allocatable(k)) { var cell = AttrCell(g, k, sd != null ? Skills.AttrRole(c.Sect, c.Branch, k) : 0); cell.style.width = Length.Percent(100); sc.Add(cell); }
                if (c.Lvl < Attrs.FREE_RESET_LVL && g.Testing == null) sc.Add(Lbl(RESET_NOTE, 11, Theme.TX3));
            }
            else return false;
            bool msg = !string.IsNullOrEmpty(Msg ?? Note);
            if (msg)
            {
                var ml = Lbl(Msg ?? Note, 13, Msg != null ? Theme.NG : Theme.OK); ml.style.whiteSpace = WhiteSpace.Normal; ml.style.marginTop = 6; box.Add(ml);
            }
            box.style.marginTop = 40; Aside.Add(box);
            return msg;
        }

        /// <summary>Chỉ số đang mở bảng thành phần (tab Chỉ số, khung Thuộc tính), giữ qua các lần vẽ lại</summary>
        readonly HashSet<string> statOpen = new HashSet<string>();

        /// <summary>
        /// Một dòng chỉ số: tên, id bảng thành phần (Chars.Breakdown; null là không mở được), các số của chỉ số (n: kèm tăng sức đang chạy), cách
        /// in, số là phần trăm hay điểm (cách in phần của tăng sức)
        /// </summary>
        sealed class StatDef { public string Name, Id; public System.Func<Stats, bool, double[]> Num; public System.Func<double[], string> Show; public bool Pct; }

        /// <summary>
        /// Các dòng chỉ số; pct là bề rộng mỗi dòng (49 cho hai cột, 100 cho một cột). Chạm một dòng là mở hay đóng bảng thành phần ngay dưới
        /// hàng của nó, rộng hết khung (chủ dự án 30/12/2026): từng nguồn kèm số nó góp, phần trăm nhân vào, ghi chú trần, phần của tăng sức
        /// đang chạy, rồi Tổng
        /// </summary>
        void StatList(Game g, VisualElement sg, float pct)
        {
            // Chỉ số đang có, gồm cả buff đang chạy (Liên Hoa, Tu La…), tính như lúc đánh
            var c = g.C; var now = g.StNow(g.Player);
            var tr = statOpen.Count > 0 ? Chars.Breakdown(c) : null;
            double Miss(Stats x, bool n) => System.Math.Min(Attrs.CAPS.Dodge, MobMiss(c.Lvl, x) + (n ? g.MissBuff(g.Player) : 0));
            StatDef D(string name, string id, System.Func<Stats, bool, double[]> num, System.Func<double[], string> show, bool isPct = false) =>
                new StatDef { Name = name, Id = id, Num = num, Show = show, Pct = isPct };
            string P1(double[] v) => GearUi.Pct(v[0]);
            string Pp(double[] v) => "+" + GearUi.Pct(v[0]);
            string N1(double[] v) => Fmt.Num(v[0]);
            var defs = new[]
            {
                D("Ngoại công", "patk", (x, n) => new[] { x.PatkMin, x.PatkMax }, v => Range(v[0], v[1])),
                D("Nội công", "matk", (x, n) => new[] { x.MatkMin, x.MatkMax }, v => Range(v[0], v[1])),
                D("Ngoại phòng", "pdef", (x, n) => new[] { x.Pdef }, N1), D("Nội phòng", "mdef", (x, n) => new[] { x.Mdef }, N1),
                D("Sinh lực", "hp", (x, n) => new[] { x.HpMax }, N1), D("Nội lực", "mp", (x, n) => new[] { x.MpMax }, N1),
                D("Chí mạng", "crit", (x, n) => new[] { x.Crit }, P1, true), D("Sát thương chí mạng", "critD", (x, n) => new[] { x.CritD }, P1, true),
                D("Né quái cùng cấp", "dodge", (x, n) => new[] { Miss(x, n) }, P1, true), D("Chính xác", "acc", (x, n) => new[] { x.AccR }, N1),
                // Tốc đánh chỉ rút ngắn đòn thường, tốc xuất chiêu rút ngắn chiêu có hồi chiêu (Game.CastDur)
                D("Tốc đánh", "haste", (x, n) => new[] { x.Haste }, Pp, true), D("Tốc xuất chiêu", "burst", (x, n) => new[] { x.Burst }, Pp, true),
                D("Tốc chạy", "speed", (x, n) => new[] { x.Speed / 4.3 - 1 }, Pp, true),
                D("Giảm hồi chiêu", "cdr", (x, n) => new[] { x.Cdr }, P1, true), D("Kháng khống chế", "ccRes", (x, n) => new[] { x.CcRes }, P1, true),
                D("Kháng ngũ hành", "res", (x, n) => new[] { x.Res != null ? x.Res["kim"] : 0 }, P1, true),
                // Hiệu quả thương dược (dòng đồ) kéo dài thời gian thuốc; hồi phục nội lực nhận được từ Khí Hải (chủ dự án chốt 29/12/2026)
                D("Kéo dài thời gian thương dược", "potDur", (x, n) => new[] { x.PotDur }, Pp, true), D("Hồi phục nội lực nhận được", "mpHealIn", (x, n) => new[] { x.MpHealIn }, Pp, true),
                // Bốn tiềm năng tự phân mới (docs/thiet-ke/tiem-nang.md mục 9): Ý Chí giảm độc, rút ngắn hiệu ứng xấu; Linh Thức tăng hiệu ứng; Thân Ảnh giảm chí mạng nhận
                D("Giảm sát thương độc", "dotRed", (x, n) => new[] { x.DotRed }, P1, true), D("Rút ngắn hiệu ứng xấu", "ccDur", (x, n) => new[] { x.CcDur }, P1, true),
                D("Tỉ lệ gây hiệu ứng", "effHit", (x, n) => new[] { x.EffHit }, Pp, true), D("Kéo dài hiệu ứng gây ra", "effDur", (x, n) => new[] { x.EffDur }, Pp, true),
                D("Xuyên kháng ngũ hành", "resPen", (x, n) => new[] { x.ResPen }, P1, true), D("Giảm sát thương chí mạng nhận", "critDRes", (x, n) => new[] { x.CritDRes }, P1, true),
                D("Lên tầng 2 và 3", "tier", (x, n) => new[] { x.Tier2, x.Tier3 }, v => $"{GearUi.Pct(v[0])}, {GearUi.Pct(v[1])}", true),
                D("Rơi đồ thêm", "drop", (x, n) => new[] { x.Drop }, Pp, true), D("Hút máu", "leech", (x, n) => new[] { x.Leech }, P1, true),
                D("Hồi nội lực", "mpRegen", (x, n) => new[] { x.MpRegen }, v => Js.Fixed(v[0], 1).Replace('.', ',') + "/giây"),
                D("Tiền", null, (x, n) => new[] { c.Money }, v => Fmt.Money(v[0])),
            };
            // Hai cột: bảng của dòng nào đang mở nằm ngay dưới hàng chứa nó, để hàng hai cột không lệch
            int per = pct < 60 ? 2 : 1;
            for (int i = 0; i < defs.Length; i += per)
            {
                for (int k = i; k < i + per && k < defs.Length; k++) sg.Add(StatHead(defs[k], now, pct));
                for (int k = i; k < i + per && k < defs.Length; k++) if (tr != null && defs[k].Id != null && statOpen.Contains(defs[k].Id)) sg.Add(StatBody(defs[k], tr, now));
            }
        }

        /// <summary>Hàng chỉ số: tam giác mở, đóng (sang phải là đang đóng, xuống là đang mở), tên, số; dòng đang mở sáng nền</summary>
        VisualElement StatHead(StatDef d, Stats now, float pct)
        {
            var r = Pair(d.Name, d.Show(d.Num(now, true))); r.style.width = Length.Percent(pct);
            if (d.Id == null) return r;
            bool open = statOpen.Contains(d.Id);
            var tri = GearUi.Tri(open ? 1 : 2, 7, Theme.Col(open ? Theme.TX1 : Theme.TX4)); tri.style.marginRight = 4; tri.style.alignSelf = Align.Center;
            r.Insert(0, tri); r[1].style.flexGrow = 1;
            if (open) r.style.backgroundColor = Theme.Col(Theme.BG2, 0.7f);
            r.pickingMode = PickingMode.Position; var id = d.Id;
            r.AddManipulator(new Clickable(() => { if (!statOpen.Remove(id)) statOpen.Add(id); Host.Refresh(); }));
            return r;
        }

        /// <summary>Bảng thành phần của một chỉ số (Chars.Breakdown): dòng nguồn, nhóm "Nhân thêm phần trăm", ghi chú, tổng phụ, phần của tăng sức đang chạy, Tổng</summary>
        VisualElement StatBody(StatDef d, StatTrace tr, Stats now)
        {
            var box = GearUi.El(); box.style.width = Length.Percent(100); box.style.marginTop = 1; box.style.marginBottom = 6;
            GearUi.Bg(box, Theme.BG0, 0.7f); GearUi.Bd(box, Theme.Col(Theme.LINE, 0.6f)); Radius(box, 3);
            box.style.paddingLeft = box.style.paddingRight = 8; box.style.paddingTop = box.style.paddingBottom = 4;
            bool mul = false, any = false;
            if (tr.Rows.TryGetValue(d.Id, out var lines))
                foreach (var l in lines)
                {
                    if (l.Unit == StatLine.NOTE)
                    {
                        var n = Lbl(l.Label, 10, Theme.TX4); n.style.whiteSpace = WhiteSpace.Normal; n.style.unityFontStyleAndWeight = FontStyle.Italic; n.style.marginTop = 2; box.Add(n);
                        continue;
                    }
                    any = true;
                    if (l.Unit == StatLine.SUB) { box.Add(BreakSep()); box.Add(BreakLine(l.Label, BreakVal(l), Theme.TX2, Theme.TX1)); continue; }
                    if (l.Unit == StatLine.MUL && !mul) { mul = true; var h = Lbl("Nhân thêm phần trăm", 10, Theme.TX4); h.style.marginTop = 3; box.Add(h); }
                    box.Add(BreakLine(l.Label, BreakVal(l), Theme.TX3, Theme.TX1));
                }
            if (!any) box.Add(BreakLine("Chưa có nguồn nào", "", Theme.TX4, Theme.TX4));
            // Phần của tăng sức đang chạy: chênh giữa chỉ số kèm tăng sức (số trên hàng) và chỉ số gốc của lượt tính thành phần
            var b = d.Num(now, true); string buff = BreakDiff(d.Num(tr.Stats, false), b, d.Pct);
            if (buff != null) box.Add(BreakLine("Tăng sức đang chạy", buff, Theme.TX3, Theme.OK));
            box.Add(BreakSep());
            box.Add(BreakLine("Tổng", d.Show(b), Theme.TX1, Theme.TX1));
            return box;
        }

        /// <summary>Một dòng của bảng thành phần: nhãn xuống dòng được, số in đậm bên phải</summary>
        static VisualElement BreakLine(string k, string v, string kc, string vc)
        {
            var r = Row(); r.style.flexShrink = 0; r.style.justifyContent = Justify.SpaceBetween; r.style.alignItems = Align.FlexStart; r.style.minHeight = S_LINE + 2;
            var kl = Lbl(k, 11, kc); kl.style.flexShrink = 1; kl.style.whiteSpace = WhiteSpace.Normal; r.Add(kl);
            var vl = Lbl(v, 11, vc, true); vl.style.flexShrink = 0; vl.style.marginLeft = 8; vl.style.whiteSpace = WhiteSpace.NoWrap; r.Add(vl);
            return r;
        }
        static VisualElement BreakSep() { var e = GearUi.El(); e.style.height = 1; e.style.marginTop = e.style.marginBottom = 3; e.style.backgroundColor = Theme.Col(Theme.LINE, 0.8f); return e; }
        static string Sg(double v) => v < 0 ? "−" : "+";
        /// <summary>Số điểm: nguyên thì in nguyên, lẻ thì một chữ số sau dấu phẩy</summary>
        static string Nm(double v) => System.Math.Abs(v - System.Math.Round(v)) < 1e-6 ? Fmt.Num(v) : Js.Fixed(v, 1).Replace('.', ',');
        static string BreakVal(StatLine l)
        {
            switch (l.Unit)
            {
                case StatLine.PCT: return double.IsNaN(l.V2) ? Sg(l.V) + GearUi.Pct(System.Math.Abs(l.V)) : GearUi.Pct(l.V) + ", " + GearUi.Pct(l.V2);
                case StatLine.MUL: return Sg(l.V) + GearUi.Pct(System.Math.Abs(l.V));
                case StatLine.SUB: return Nm(l.V);
                default: return double.IsNaN(l.V2) ? Sg(l.V) + Nm(System.Math.Abs(l.V)) : Nm(l.V) + " – " + Nm(l.V2);
            }
        }
        /// <summary>Chênh giữa số kèm tăng sức b và số gốc a; không chênh thì null</summary>
        static string BreakDiff(double[] a, double[] b, bool pct)
        {
            bool any = false; for (int i = 0; i < a.Length; i++) if (System.Math.Abs(b[i] - a[i]) > 1e-6) any = true;
            if (!any) return null;
            var parts = new List<string>();
            for (int i = 0; i < a.Length; i++) { double v = b[i] - a[i]; parts.Add(Sg(v) + (pct ? GearUi.Pct(System.Math.Abs(v)) : Nm(System.Math.Abs(v)))); }
            return string.Join(pct ? ", " : " – ", parts);
        }

        /// <summary>
        /// Giữ vị trí cuộn theo khóa (tab đang mở, khung Thuộc tính), để chạm mở, đóng dòng chỉ số không đẩy ô cuộn về đầu khi bảng vẽ lại;
        /// dùng chung cơ chế giữ chỗ cuộn của mọi bảng (Ui.Keep, khóa "char.…", mở lại bảng thì về đầu)
        /// </summary>
        static void KeepY(ScrollView sc, string key) => Ui.Keep(sc, "char." + key);

        /// <summary>Hành trình: thời gian chơi, quái, boss, trọng thương</summary>
        static void Journey(Game g, VisualElement hg, float pct)
        {
            var c = g.C;
            void P(string k, string v) { var r = Pair(k, v); r.style.width = Length.Percent(pct); hg.Add(r); }
            P("Đã chơi", Fmt.Dur(c.Stat.Time)); P("Trong đó auto", Fmt.Dur(c.Stat.BotTime));
            P("Quái đã hạ", Fmt.Num(c.Stat.Kills)); P("Boss đã hạ", Fmt.Num(c.Stat.Bosses));
            P("Trọng thương", Fmt.Num(c.Stat.Deaths));
            if (g.SectTaskOpen) P("Việc sư môn đã xong", Fmt.Num(g.Sumon.Done));
        }

        /* =================== Dạng tờ (điện thoại) =================== */

        /// <summary>
        /// Chân dung 3D và mười ô trang bị to là khối chính (HeroBlock: lực chiến, phái, cấp ở đầu; năm ô mỗi bên chân dung; kinh nghiệm ở
        /// đáy). Khu còn lại (màn ngang bên phải, màn dọc bên dưới) là hàng tab Tiềm năng, Chỉ số, Danh vọng, Văn Sức, Ngoại trang và phần của
        /// tab đang mở, cuộn riêng trong khu đó. Chạm một ô trang bị (cả ô Văn Sức, ngoại trang trong tab) thì thẻ đồ thay phần của tab, nút
        /// Tháo ra, Đóng thẻ ghim ở đáy; chạm một tab thì đóng thẻ
        /// </summary>
        void RenderSheet(Game g)
        {
            var c = g.C; var sd = Skills.SECTS[c.Sect]; var tone = Theme.Cur;
            bool tall = Tall;
            var root = Row(); root.style.flexGrow = 1; root.style.flexShrink = 1; root.style.minHeight = 0; root.style.alignItems = Align.Stretch;
            if (tall) root.style.flexDirection = FlexDirection.Column;
            root.Add(HeroBlock(g, sd, tone, tall));
            var side = GearUi.El(); side.style.flexGrow = 1; side.style.flexShrink = 1; side.style.minWidth = 0; side.style.minHeight = 0;
            if (tall) side.style.marginTop = 6; else side.style.marginLeft = 10;
            side.Add(TabBar(g));
            var area = GearUi.El(); area.style.flexGrow = 1; area.style.flexShrink = 1; area.style.minHeight = 0; area.style.marginTop = 4;
            GearUi.Bg(area, Theme.BG1, 0.9f); GearUi.Bd(area, Theme.Col(Theme.LINE)); Radius(area, 3);
            area.style.paddingLeft = area.style.paddingRight = 6; area.style.paddingTop = area.style.paddingBottom = 5;
            side.Add(area);
            root.Add(side);
            if (sel == MountUi.SLOT)
            {
                var sc = Ui.Keep(Scroll(), "char.card", "mount"); sc.verticalScroller.style.width = 5; sc.style.flexGrow = 1;
                GearUi.ArtScale = 0.45f;
                try { var card = MountCard(g, S_CARD, false); card.style.alignSelf = Align.Center; sc.Add(card); }
                finally { GearUi.ArtScale = 1; }
                area.Add(sc);
                // Nút ghim ở đáy như thẻ đồ của tờ gọn
                var acts = Row(); acts.style.flexShrink = 0; acts.style.marginTop = 5;
                foreach (var b in MountActs(g)) { b.style.height = S_ACT; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.fontSize = 13; acts.Add(b); }
                area.Add(acts);
            }
            else if (sel != null)
            {
                var it = c.Equip[sel]; var k = sel;
                // Thẻ đồ đang mặc giữ chỗ cuộn khi bảng dựng lại theo g.Rev; chạm ô khác thì về đầu
                var sc = Ui.Keep(Scroll(), "char.card", k + "|" + (it != null ? LacKiem.Core.Js.Num(it.Id) : "")); sc.verticalScroller.style.width = 5; sc.style.flexGrow = 1;
                GearUi.ArtScale = 0.4f;
                try { var card = GearUi.Card(g, it, "Đang mặc", false, false, null, null, S_CARD); card.style.alignSelf = Align.Center; sc.Add(card); }
                finally { GearUi.ArtScale = 1; }
                area.Add(sc);
                var acts = Row(); acts.style.flexShrink = 0; acts.style.marginTop = 5;
                var off = GearUi.BtnDanger("Tháo ra", Act(() => Unequip(g, k)));
                var shut = GearUi.BtnSub("Đóng thẻ", () => { sel = null; Msg = null; Note = null; Host.Refresh(); });
                foreach (var b in new[] { off, shut }) { b.style.height = S_ACT; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.fontSize = 13; acts.Add(b); }
                area.Add(acts);
            }
            else
            {
                var sc = Scroll(); sc.verticalScroller.style.width = 5; sc.style.flexGrow = 1;
                TabBody(g, sd, sc); KeepY(sc, "tab:" + stab);
                area.Add(sc);
            }
            Body.Add(root);
            AddMsg();
        }

        /// <summary>
        /// Năm tab của khu còn lại: ấn icon kèm chữ nhỏ (nut-kiem-hiep), tab đang mở sáng nền viền màu nhấn; Tiềm năng ghi số điểm chưa cộng. Hàng tab
        /// có thêm ô Kinh mạch mở bảng Kinh mạch (KmBtn), ô Danh hiệu mở bảng Danh hiệu (DhBtn)
        /// </summary>
        static readonly (string Id, string Icon, string Name)[] S_TABS =
        {
            ("attr", "tiem_nang", "Tiềm năng"), ("stat", "chi_so", "Chỉ số"), ("pts", "danh_vong", "Danh vọng"), ("vs", "van_suc", "Văn Sức"), ("tt", "ngoai_trang", "Ngoại trang"),
        };

        VisualElement TabBar(Game g)
        {
            var c = g.C;
            var bar = Row(); bar.style.flexShrink = 0; bar.style.justifyContent = Justify.SpaceBetween;
            foreach (var (id, icon, name) in S_TABS)
            {
                string key = id; bool on = stab == id && sel == null;
                string cap = id == "attr" && c.AttrPts > 0 ? $"{name} ({Fmt.Num(c.AttrPts)})" : name;
                var b = UiIcons.Tile(icon, cap, () => { stab = key; sel = null; ptSel = null; Msg = null; Note = null; Host.Refresh(); }, 26);
                b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.marginLeft = b.style.marginRight = 2; b.style.paddingTop = b.style.paddingBottom = 3; Radius(b, 4);
                if (on) { GearUi.Bg(b, Theme.BG3, 0.95f); GearUi.Bd(b, Theme.Col(Theme.Cur.Ac, 0.8f)); } else GearUi.Bg(b, Theme.BG0, 0.7f);
                bar.Add(b);
            }
            // Ô cuối mở bảng Kinh mạch (không phải tab của khu này)
            var km = KmBtn(26); km.style.flexGrow = 1; km.style.flexBasis = 0; km.style.marginLeft = km.style.marginRight = 2; km.style.marginBottom = 0; km.style.paddingTop = km.style.paddingBottom = 3;
            bar.Add(km);
            // Ô thứ bảy mở bảng Danh hiệu (danh-hieu.md mục 4)
            var dh = DhBtn(26); dh.style.flexGrow = 1; dh.style.flexBasis = 0; dh.style.marginLeft = dh.style.marginRight = 2; dh.style.marginBottom = 0; dh.style.paddingTop = dh.style.paddingBottom = 3;
            bar.Add(dh);
            return bar;
        }

        /// <summary>Phần của tab đang mở, vào ô cuộn sc của khu còn lại</summary>
        void TabBody(Game g, SectDef sd, VisualElement sc)
        {
            var c = g.C;
            switch (stab)
            {
                case "stat":
                {
                    // Bộ đồ đang mặc, rồi chỉ số hai cột, phần từ trang bị
                    var sb = SuitBlock(g, false); if (sb != null) { sb.style.marginBottom = 6; sc.Add(sb); }
                    var sg = Grid2(); StatList(g, sg, 49); sc.Add(sg);
                    sc.Add(GearUi.SecHead("Từ trang bị"));
                    var eq = FromGear(c); var tg = Grid2();
                    foreach (var (k, v) in new[] { ("Ngoại công vũ khí", Range(eq.PMin, eq.PMax)), ("Nội công vũ khí", Range(eq.MMin, eq.MMax)), ("Ngoại phòng từ đồ", Fmt.Num(eq.PDef)), ("Nội phòng từ đồ", Fmt.Num(eq.MDef)) })
                        tg.Add(Pair(k, v));
                    sc.Add(tg);
                    var wl = Lbl("Vũ khí dùng được: " + WeaponTypes(c), 12, Theme.TX3); wl.style.whiteSpace = WhiteSpace.Normal; wl.style.marginTop = 4; sc.Add(wl);
                    break;
                }
                case "pts": News(g, sc); break;
                case "vs":
                {
                    sc.Add(VsBlock(g, VsMode.Wide));
                    var nt = Lbl("Chạm một ô đang mặc để xem thẻ đồ, tháo ra. Văn Sức mở từ cấp " + Fmt.Num(VanSuc.REQ_LVL) + ", nhận khắc bản ở Bách Hiểu Sinh (Đại Lý phủ).", 11, Theme.TX3);
                    nt.style.whiteSpace = WhiteSpace.Normal; nt.style.marginTop = 6; sc.Add(nt);
                    break;
                }
                case "tt":
                {
                    sc.Add(TtBlock(g, VsMode.Wide));
                    var nt = Lbl("Ngoại trang, trang sức đeo hông chỉ đổi hình, không có thuộc tính; mua, lưu, mặc thử ở Tủ áo Thiên Biến Tiếu.", 11, Theme.TX3);
                    nt.style.whiteSpace = WhiteSpace.Normal; nt.style.marginTop = 6; sc.Add(nt);
                    break;
                }
                default:
                {
                    // Tiềm năng: số điểm chưa cộng, nút Tẩy điểm, mỗi tiềm năng một ô có lời giải thích theo nhánh (như bảng bật bên cạnh của máy tính)
                    var ah = GearUi.SecHead(c.AttrPts > 0 ? $"{Fmt.Num(c.AttrPts)} điểm chưa cộng" : "Đã cộng hết điểm", null);
                    if (CanResetAttrs(g)) { var sp = GearUi.El(); sp.style.flexGrow = 1; ah.Add(sp); ah.Add(ResetBtn(g)); }
                    sc.Add(ah); sc.Add(PotNote(g));
                    foreach (var k in Attrs.ATTR_IDS)
                        if (Attrs.Allocatable(k)) { var cell = AttrCell(g, k, sd != null ? Skills.AttrRole(c.Sect, c.Branch, k) : 0); cell.style.width = Length.Percent(100); sc.Add(cell); }
                    if (c.Lvl < Attrs.FREE_RESET_LVL && g.Testing == null) sc.Add(Lbl(RESET_NOTE, 11, Theme.TX3));
                    break;
                }
            }
        }

        /// <summary>
        /// Khối nhân vật của tờ: đầu khối là lực chiến (số lớn màu nhấn), phái, cấp, trùng sinh, nút Thương Hải Châu; giữa là chân dung 3D
        /// to giữa hai cột năm ô (trái vũ khí, nón, áo, quần, giày; phải hai ô trang sức, áo choàng, huy chương, thú cưỡi), tên ô dưới mỗi ô;
        /// đáy là thanh kinh nghiệm. Màn ngang rộng S_HERO, màn dọc lấy cả bề ngang
        /// </summary>
        VisualElement HeroBlock(Game g, SectDef sd, Theme.Tone tone, bool tall)
        {
            var c = g.C; float sl = tall ? S_SLOT_T : S_SLOT;
            var blk = GearUi.El(); blk.style.flexShrink = 0;
            if (!tall) blk.style.width = S_HERO;

            var top = Row(); top.style.flexShrink = 0; top.style.alignItems = Align.Center; top.style.marginBottom = 5;
            var pw = Row(); pw.style.alignItems = Align.Center; pw.style.flexShrink = 0; pw.style.paddingLeft = 8; pw.style.paddingRight = 10; pw.style.height = 32;
            GearUi.Bg(pw, Theme.BG2); GearUi.Bd(pw, Theme.Col(tone.Ac, 0.45f)); Radius(pw, 3);
            var pc = GearUi.Cap("Lực chiến", Theme.TX3, 10, 2); pc.style.marginRight = 8; pw.Add(pc);
            pw.Add(Lbl(Fmt.Num(g.Power()), 20, tone.Ac, true));
            top.Add(pw);
            var lv = GearUi.El(); lv.style.flexGrow = 1; lv.style.flexShrink = 1; lv.style.minWidth = 0; lv.style.marginLeft = 8;
            var ln = Lbl($"{sd?.Name ?? c.Sect} · cấp {Fmt.Num(c.Lvl)}" + (c.Lvl >= World.LEVEL_MAX ? " (tối đa)" : ""), 13, Theme.TX1, true); ln.style.whiteSpace = WhiteSpace.NoWrap; lv.Add(ln);
            lv.Add(Lbl($"Trùng sinh {Fmt.Num(c.Rebirth)} lần", 10, Theme.TX3));
            top.Add(lv);
            top.Add(DungLuyenPanel.OpenBtn(Host, 22));
            top.Add(PearlPanel.OpenBtn(Host, 22, false));
            blk.Add(top);

            var mid = Row(); mid.style.flexShrink = 0; mid.style.alignItems = Align.Stretch;
            mid.Add(HeroCol(g, LEFT, sl));
            var pf = Portrait(c, sd, tone);
            pf.style.height = LEFT.Length * (sl + S_SLOT_LBL + 4) - 4; pf.style.marginLeft = pf.style.marginRight = 8;
            mid.Add(pf);
            mid.Add(HeroCol(g, RIGHT, sl));
            blk.Add(mid);

            double need = World.XpNeed(c.Lvl, c.Rebirth);
            var xr = Row(); xr.style.flexShrink = 0; xr.style.marginTop = 4; xr.style.alignItems = Align.Center;
            var xl = Lbl("Kinh nghiệm", 11, Theme.TX3); xl.style.flexShrink = 0; xl.style.marginRight = 6; xr.Add(xl);
            xr.Add(GearUi.Bar(c.Lvl >= World.LEVEL_MAX ? 1 : (float)(need > 0 ? c.Xp / need : 0), Theme.Col(tone.Ac2), 5));
            var xv = Lbl(c.Lvl >= World.LEVEL_MAX ? "đã đầy" : $"{Fmt.Short(c.Xp)} / {Fmt.Short(need)}", 11, Theme.TX2); xv.style.flexShrink = 0; xv.style.marginLeft = 6; xr.Add(xv);
            blk.Add(xr);
            return blk;
        }

        /// <summary>Một cột năm ô trang bị của khối nhân vật, tên ô nhỏ dưới mỗi ô; ô thú cưỡi dùng ô của MountUi</summary>
        VisualElement HeroCol(Game g, string[] keys, float sl)
        {
            var col = GearUi.El(); col.style.width = sl; col.style.flexShrink = 0; col.style.alignItems = Align.Center;
            foreach (var k in keys)
            {
                bool mount = k == MountUi.SLOT; var it = mount ? null : g.C.Equip[k]; var key = k;
                col.Add(mount ? MountCell(g, sl) : GearUi.SlotCell(g, k, it, sel == k, () => { if (it == null) return; sel = sel == key ? null : key; Msg = null; Note = null; Host.Refresh(); }, sl));
                bool has = mount ? g.CurMount != null : it != null;
                var l = Lbl(mount ? MountUi.NAME : Items.SLOT_NAME[k], 10, has ? Theme.TX2 : Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter;
                l.style.height = S_SLOT_LBL; l.style.marginBottom = 4; l.style.whiteSpace = WhiteSpace.NoWrap; l.style.overflow = Overflow.Hidden; l.style.width = sl + 8;
                col.Add(l);
            }
            return col;
        }

        /// <summary>Một dòng thuộc tính sát nhau: tên mờ bên trái, số đậm bên phải</summary>
        static VisualElement Line(string k, string v, string kc = Theme.TX3, string vc = Theme.TX1)
        {
            var r = Row(); r.style.height = S_LINE; r.style.flexShrink = 0; r.style.justifyContent = Justify.SpaceBetween;
            var kl = Lbl(k, 11, kc); kl.style.flexShrink = 1; kl.style.whiteSpace = WhiteSpace.NoWrap; kl.style.overflow = Overflow.Hidden; r.Add(kl);
            var vl = Lbl(v, 11, vc, true); vl.style.flexShrink = 0; vl.style.marginLeft = 4; vl.style.whiteSpace = WhiteSpace.NoWrap; r.Add(vl);
            return r;
        }

        /// <summary>Số liệu của một loại điểm để vẽ hàng và bảng bậc</summary>
        struct PointInfo
        {
            public string Label, Tier, Num, Sub, SubCol, Bar, Art, Badge, BadgeCol;
            /// <summary>Chưa có (chưa nhập môn, chưa chọn phe): hàng vẽ mờ</summary>
            public bool Off;
        }

        static PointInfo PointOf(Game g, string id)
        {
            var c = g.C; var p = new PointInfo { SubCol = Theme.TX3 };
            if (id == "fame")
            {
                int t = Points.FameTier(c.Fame); bool top = t >= Points.FAME_TIERS.Length - 1;
                p.Label = "Danh vọng"; p.Art = "danh_vong"; p.Bar = PT_GOLD; p.Tier = Points.FAME_TIERS[t].Name; p.Num = Fmt.Num(c.Fame);
                p.Sub = top ? "bậc cao nhất" : "bậc sau: " + Fmt.Num(Points.FAME_TIERS[t + 1].At);
            }
            else if (id.StartsWith("dv"))
            {
                // Danh vọng phe (docs/thiet-ke/danh-vong.md mục 4): chưa mở thì mờ
                int f = id[2] - '0'; var fa = DanhVong.FACTIONS[f]; bool open = g.DvOpen(f); double v = g.DvPoints(f), nx = DanhVong.NextTier(v);
                p.Label = "Danh vọng " + fa.Name; p.Art = "danh_vong"; p.Bar = PT_GOLD; p.Off = !open;
                p.Tier = open ? DanhVong.TierName(v) : "Chưa mở"; p.Num = open ? Fmt.Num(v) : "—";
                if (open) p.Sub = double.IsNaN(nx) ? "mức cao nhất" : "mức sau: " + Fmt.Num(nx);
            }
            else if (id == "sumon")
            {
                string title = Points.SumonTitle(c.Sect, g.Sumon.Pts);
                p.Label = "Sư môn"; p.Art = "su_mon"; p.Bar = Theme.Cur.Ac; p.Off = title == null;
                p.Tier = title ?? "Chưa nhập môn"; p.Num = p.Off ? "—" : Fmt.Num(g.Sumon.Pts);
                if (!p.Off) { p.Sub = "tiêu được " + Fmt.Num(g.Sumon.Spend); p.SubCol = Theme.OK; }
            }
            else
            {
                bool side = !string.IsNullOrEmpty(c.Side); int t = side && Points.RANK_MARKS != null ? Points.TierAt(Points.RANK_MARKS, c.Merit) : 0;
                p.Label = "Công trạng"; p.Art = side ? Points.RankArt(c.Side, t) : "cong_trang"; p.Off = !side;
                p.Bar = c.Side == Points.SIDE_TONG ? SIDE_TONG : c.Side == Points.SIDE_LIEU ? SIDE_LIEU : Theme.TX4;
                p.Tier = side ? Points.RANKS[t] : "Chưa chọn phe"; p.Num = side ? Fmt.Num(c.Merit) : "—";
                if (side) { p.Sub = "tích lũy " + Fmt.Num(c.MeritSpend); p.SubCol = Theme.OK; p.Badge = Points.SideName(c.Side); p.BadgeCol = p.Bar; }
            }
            return p;
        }

        static Image PointIcon(string art, float size)
        {
            var im = new Image { image = ItemArt.Get(art, true), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore };
            im.style.width = im.style.height = size; im.style.flexShrink = 0;
            return im;
        }

        /// <summary>
        /// Một hàng điểm: vạch màu bên trái, icon, nhãn và tên bậc, số lớn bên phải kèm dòng phụ. Bản gọn (tờ điện thoại) một dòng:
        /// icon, tên bậc, số. Chạm thì mở hoặc đóng bảng bậc của loại điểm đó.
        /// </summary>
        VisualElement PointRow(Game g, string id, bool compact)
        {
            var p = PointOf(g, id); bool on = ptSel == id; string key = id;
            var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.alignItems = Align.Center; r.style.flexShrink = 0;
            r.style.height = compact ? 24 : 46; r.style.marginBottom = compact ? 2 : 4; r.style.paddingRight = compact ? 3 : 8;
            GearUi.Bg(r, on ? Theme.BG3 : Theme.BG2); GearUi.Bd(r, on ? Theme.Col(PT_GOLD, 0.8f) : Theme.Col(Theme.LINE)); Radius(r, 3);
            r.style.borderLeftWidth = 3; r.style.borderLeftColor = Theme.Col(p.Bar, p.Off ? 0.4f : 1);
            if (p.Off) r.style.opacity = 0.6f;
            r.RegisterCallback<ClickEvent>(_ => { ptSel = ptSel == key ? null : key; Host.Refresh(); });
            var ic = PointIcon(p.Art, compact ? 18 : 34); ic.style.marginLeft = compact ? 3 : 6; ic.style.marginRight = compact ? 4 : 8; r.Add(ic);
            if (compact)
            {
                var tn = Lbl(p.Tier, 11, PT_NAME, true); tn.style.flexGrow = 1; tn.style.flexShrink = 1; tn.style.minWidth = 0; tn.style.whiteSpace = WhiteSpace.NoWrap; tn.style.overflow = Overflow.Hidden; tn.pickingMode = PickingMode.Ignore; r.Add(tn);
                var nv = Lbl(p.Num, 12, Theme.TX1, true); nv.style.flexShrink = 0; nv.style.marginLeft = 3; nv.pickingMode = PickingMode.Ignore; r.Add(nv);
                return r;
            }
            var mid = GearUi.El(); mid.style.flexGrow = 1; mid.style.flexShrink = 1; mid.style.minWidth = 0;
            var head = Row(); head.pickingMode = PickingMode.Ignore;
            head.Add(GearUi.Cap(p.Label, Theme.TX3, 10, 1.5f));
            if (p.Badge != null)
            {
                var bd = Lbl(p.Badge, 10, "#ffffff", true); bd.style.marginLeft = 6; bd.style.paddingLeft = bd.style.paddingRight = 5; bd.style.backgroundColor = Theme.Col(p.BadgeCol); Radius(bd, 2); head.Add(bd);
            }
            mid.Add(head);
            var name = Lbl(p.Tier, 14, PT_NAME, true); name.style.whiteSpace = WhiteSpace.NoWrap; name.style.overflow = Overflow.Hidden; name.pickingMode = PickingMode.Ignore; mid.Add(name);
            r.Add(mid);
            var right = GearUi.El(); right.style.flexShrink = 0; right.style.alignItems = Align.FlexEnd;
            var num = Lbl(p.Num, 19, Theme.TX1, true); num.pickingMode = PickingMode.Ignore; right.Add(num);
            if (p.Sub != null) { var sb = Lbl(p.Sub, 10, p.SubCol); sb.pickingMode = PickingMode.Ignore; right.Add(sb); }
            r.Add(right);
            return r;
        }

        /// <summary>
        /// Bảng bậc của một loại điểm: bậc đang có viền vàng, bậc đã qua chữ sáng, bậc chưa tới chữ mờ; bảng quân hàm có quân hiệu từng bậc.
        /// Mốc quân hàm chưa đặt (Points.RANK_MARKS) thì cột mốc để trống.
        /// </summary>
        static VisualElement TierTable(Game g, string id, bool compact)
        {
            var c = g.C; var box = GearUi.El(); box.style.marginBottom = compact ? 2 : 6;
            int n, cur; System.Func<int, string> name, at, art = _ => null; string note = null;
            if (id == "fame") { n = Points.FAME_TIERS.Length; cur = Points.FameTier(c.Fame); name = i => Points.FAME_TIERS[i].Name; at = i => Fmt.Num(Points.FAME_TIERS[i].At); }
            else if (id.StartsWith("dv"))
            {
                int f = id[2] - '0'; var fa = DanhVong.FACTIONS[f]; bool open = g.DvOpen(f);
                n = DanhVong.TIERS.Length; cur = open ? g.DvTier(f) : -1; name = i => DanhVong.TIER_NAMES[i]; at = i => Fmt.Num(DanhVong.TIERS[i]);
                note = open ? "Danh vọng " + fa.Name + " " + Fmt.Num(g.DvPoints(f)) + ", tối đa " + Fmt.Num(DanhVong.CAP) + "." : "Chưa mở: xong chuỗi nhiệm vụ dẫn nhập ở " + fa.NpcName + " (Đại Lý phủ), từ cấp " + Fmt.Num(DanhVong.LVL) + ".";
            }
            else if (id == "sumon")
            {
                var row = Points.SUMON_TITLES[c.Sect];
                if (row == null) { box.Add(Lbl("Chưa nhập môn.", compact ? 11 : 12, Theme.TX3)); return box; }
                n = row.Length; cur = Points.TierAt(Points.SUMON_MARKS, g.Sumon.Pts); name = i => row[i]; at = i => Fmt.Num(Points.SUMON_MARKS[i]);
                note = "Tiêu được " + Fmt.Num(g.Sumon.Spend);
            }
            else
            {
                bool side = !string.IsNullOrEmpty(c.Side); string sd = side ? c.Side : Points.SIDE_TONG;
                n = Points.RANKS.Length; cur = side ? (Points.RANK_MARKS != null ? Points.TierAt(Points.RANK_MARKS, c.Merit) : 0) : -1;
                name = i => Points.RANKS[i]; at = i => Points.RANK_MARKS != null ? Fmt.Num(Points.RANK_MARKS[i]) : "";
                art = i => Points.RankArt(sd, i); note = side ? "Điểm tích lũy chiến trường " + Fmt.Num(c.MeritSpend) : "Chưa chọn phe.";
            }
            if (note != null) { var nl = Lbl(note, compact ? 10 : 11, Theme.TX3); nl.style.marginBottom = 2; box.Add(nl); }
            for (int i = 0; i < n; i++)
            {
                bool now = i == cur, past = i < cur; string col = now ? PT_NAME : past ? Theme.TX2 : Theme.TX4;
                var r = Row(); r.style.flexShrink = 0; r.style.alignItems = Align.Center; r.style.height = compact ? 18 : 24; r.style.paddingLeft = r.style.paddingRight = compact ? 3 : 6; r.style.marginBottom = 1;
                if (now) { GearUi.Bd(r, Theme.Col(PT_GOLD)); Radius(r, 2); GearUi.Bg(r, Theme.BG3); }
                string a = art(i);
                if (a != null) { var im = PointIcon(a, compact ? 15 : 20); im.style.marginRight = 4; if (!now && !past) im.style.opacity = 0.5f; r.Add(im); }
                var nm = Lbl(name(i), compact ? 11 : 13, col, now); nm.style.flexGrow = 1; nm.style.flexShrink = 1; nm.style.minWidth = 0; nm.style.whiteSpace = WhiteSpace.NoWrap; nm.style.overflow = Overflow.Hidden; r.Add(nm);
                var av = Lbl(at(i), compact ? 10 : 12, col); av.style.flexShrink = 0; av.style.marginLeft = 4; r.Add(av);
                box.Add(r);
            }
            return box;
        }

        /// <summary>
        /// Mô tả một tiềm năng: vai với nhánh (chính, phụ), tác dụng riêng của nhánh trước (Skills.AttrNote: phần cộng vào công, tâm pháp,
        /// các chiêu theo tiềm năng này), rồi tác dụng chung và tên thuộc tính JX2
        /// </summary>
        internal static string AttrText(Char c, string k, bool sect)
        {
            var d = Attrs.ATTRS[k]; int role = sect ? Skills.AttrRole(c.Sect, c.Branch, k) : 0;
            string note = sect ? Skills.AttrNote(c.Sect, c.Branch, k) : "";
            return d.Name + ": " + (role == 2 ? "tiềm năng chính của hệ. " : role == 1 ? "tiềm năng phụ của hệ. " : "") + (note.Length > 0 ? note + " " : "")
                + d.Desc + "." + (string.IsNullOrEmpty(d.Old) ? "" : $" Trong JX2 gọi là {d.Old}.");
        }

        /// <summary>
        /// Dòng dưới đầu mục Tiềm năng: nguồn điểm thưởng vĩnh viễn (Lõi, Ngộ Đạo Đan của Tiểu Thế Giới, Tiên Thiên Thái Dịch Hỗn Nguyên Công; giữ khi
        /// tẩy điểm, trùng sinh, bái sư) và trần tự phân mỗi tiềm năng theo số lần trùng sinh
        /// </summary>
        static Label PotNote(Game g)
        {
            var c = g.C; var tl = c.TheLuc; double loi = tl?.Pts ?? 0, ngo = tl?.Ngo ?? 0, td = g.TdPts();
            string bonus = $"Điểm thưởng vĩnh viễn {Fmt.Num(g.BonusPts())}: Lõi {Fmt.Num(loi)}, Ngộ Đạo Đan {Fmt.Num(ngo)}, Thái Dịch {Fmt.Num(td)} ({Fmt.Num(g.TdN)}/{Fmt.Num(ThaiDich.MAX)} lần).";
            // Luật trùng sinh vô hạn (02/01/2027): thưởng mỗi lần trùng sinh và phần cộng thêm mỗi cấp
            string ts = c.Rebirth > 0 ? $" Trùng sinh {Fmt.Num(c.Rebirth)} lần: thưởng {Fmt.Num(Attrs.RebirthPts(c.Rebirth))} điểm, mỗi cấp thêm {Fmt.Num(Attrs.PotAt(2, c.Rebirth) - Attrs.PotAt(2, 0))} điểm." : "";
            var l = Lbl(bonus + ts + $" Mỗi tiềm năng tự phân tối đa {Fmt.Num(Attrs.AllocCap(c.Rebirth))} điểm.", 11, Theme.TX3);
            l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 4; return l;
        }
        /// <summary>Lời nhắc dưới danh sách tiềm năng khi còn dưới cấp tẩy điểm miễn phí</summary>
        static readonly string RESET_NOTE = $"Dưới cấp {Fmt.Num(Attrs.FREE_RESET_LVL)} tẩy điểm miễn phí, cộng lại thoải mái.";
        /// <summary>Hiện nút "Tẩy điểm": dưới cấp Attrs.FREE_RESET_LVL, đã cộng ít nhất một điểm (lõi trả lý do từ chối qua ResetAttrsWhy)</summary>
        static bool CanResetAttrs(Game g) => g.ResetAttrsWhy() == null;
        Button ResetBtn(Game g)
        {
            var b = GearUi.BtnMini("Tẩy điểm", Act(() => { if (!g.ResetAttrs()) Fail(g.ResetAttrsWhy() ?? "Không tẩy điểm được."); }), true);
            b.style.whiteSpace = WhiteSpace.NoWrap; return b;
        }

        VisualElement SlotCol(Game g, string[] keys)
        {
            var col = GearUi.El(); col.style.width = SLOT + 4; col.style.alignItems = Align.Center; col.style.flexShrink = 0;
            foreach (var k in keys)
            {
                if (k == MountUi.SLOT)
                {
                    col.Add(MountCell(g, SLOT));
                    var ml = Lbl(MountUi.NAME, 11, g.CurMount != null ? Theme.TX2 : Theme.TX4); ml.style.unityTextAlign = TextAnchor.MiddleCenter; ml.style.marginTop = 1; ml.style.marginBottom = 3; ml.style.height = ROW_GAP - 4;
                    col.Add(ml);
                    continue;
                }
                var it = g.C.Equip[k]; var key = k;
                col.Add(GearUi.SlotCell(g, k, it, sel == k, () => { if (it == null) return; sel = sel == key ? null : key; Msg = null; Note = null; Host.Refresh(); }, SLOT));
                var l = Lbl(Items.SLOT_NAME[k], 11, it != null ? Theme.TX2 : Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.marginTop = 1; l.style.marginBottom = 3; l.style.height = ROW_GAP - 4;
                col.Add(l);
            }
            return col;
        }

        /// <summary>
        /// Khung chân dung: chính nhân vật 3D (Portrait3D vẽ vào RenderTexture) trên quầng màu nhấn theo --aura, vòng sáng dưới chân,
        /// tên và phái ở trên. Kéo ngang trong khung để xoay; thả ra giữ nguyên góc, mở lại bảng thì về góc 3/4.
        /// Không có HeroKit thì vẽ bóng dáng người bằng Painter2D như cũ.
        /// </summary>
        VisualElement Portrait(LacKiem.Sim.Char c, SectDef sd, Theme.Tone tone, bool dense = false)
        {
            var f = GearUi.El(); f.style.flexGrow = 1; f.style.flexShrink = 1; f.style.marginLeft = f.style.marginRight = 10;
            f.style.height = LEFT.Length * (SLOT + ROW_GAP) - 8; GearUi.Bg(f, Theme.BG1, 0.9f); GearUi.Bd(f, Theme.Col(Theme.LINE)); Radius(f, 3);
            f.style.overflow = Overflow.Hidden;

            var glow = new Image { image = ItemArt.Glow, scaleMode = ScaleMode.StretchToFill, tintColor = Theme.Col(tone.Ac2, 0.12f + tone.Aura * 0.45f), pickingMode = PickingMode.Ignore };
            Abs(glow); glow.style.left = glow.style.right = Length.Percent(8); glow.style.top = Length.Percent(12); glow.style.bottom = Length.Percent(6);
            f.Add(glow);

            var pv = Pv;
            var fig = GearUi.El(); Abs(fig, 0, 0, 0, 0); fig.pickingMode = PickingMode.Ignore;
            Color body = Theme.Col(tone.Acd, 0.95f), line = Theme.Col(tone.Ac, 0.4f), ground = Theme.Col(tone.Ac, 0.3f);
            if (pv != null) fig.generateVisualContent += ctx => DrawGround(ctx.painter2D, fig.contentRect, ground);
            else fig.generateVisualContent += ctx => DrawFigure(ctx.painter2D, fig.contentRect, body, line, ground);
            fig.RegisterCallback<GeometryChangedEvent>(_ => fig.MarkDirtyRepaint());
            f.Add(fig);
            if (pv != null)
            {
                // Ảnh từ máy quay chân dung, giữ tỉ lệ; bấm xuống thì Portrait3D tự theo con trỏ tới khi thả
                var img = new Image { image = pv.Rt, scaleMode = ScaleMode.ScaleToFit };
                Abs(img, 0, 0, 0, 0);
                img.RegisterCallback<PointerDownEvent>(e => { if (e.button == 0) { pv.Grab(); e.StopPropagation(); } });
                f.Add(img);
            }

            var nm = Lbl(c.Name, dense ? 12 : 15, Theme.TX1, true); nm.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(nm, 4, dense ? 4 : 8, 4, null); f.Add(nm);
            var sn = Lbl(sd?.Name ?? c.Sect, dense ? 10 : 11, tone.Ac); sn.style.unityTextAlign = TextAnchor.MiddleCenter; Abs(sn, 4, dense ? 19 : 28, 4, null); f.Add(sn);
            return f;
        }

        /// <summary>Vòng sáng dưới chân nhân vật 3D (chân ở khoảng 94% chiều cao khung của Portrait3D)</summary>
        internal static void DrawGround(Painter2D p, Rect r, Color ground)
        {
            float w = r.width, h = r.height; if (w < 10 || h < 10) return;
            p.strokeColor = ground; p.lineWidth = 1.5f;
            Poly(p, Ellipse(w / 2, 0.935f * h, Mathf.Min(w * 0.36f, 0.3f * h), 0.05f * h, 40)); p.Stroke();
        }

        /// <summary>Bóng dáng người đứng: đầu tròn, vai, tay, hai chân; vòng sáng dưới chân</summary>
        internal static void DrawFigure(Painter2D p, Rect r, Color fill, Color line, Color ground)
        {
            float w = r.width, h = r.height; if (w < 10 || h < 10) return;
            float u = h / 100f, cx = w / 2;
            // Vòng sáng dưới chân
            p.strokeColor = ground; p.lineWidth = 1.5f;
            Poly(p, Ellipse(cx, 86 * u, Mathf.Min(w * 0.36f, 30 * u), 5 * u, 40)); p.Stroke();
            // Thân
            var bodyPts = new[]
            {
                new Vector2(cx - 5 * u, 41 * u), new Vector2(cx + 5 * u, 41 * u), new Vector2(cx + 15 * u, 46 * u), new Vector2(cx + 18 * u, 64 * u),
                new Vector2(cx + 13 * u, 66 * u), new Vector2(cx + 11 * u, 53 * u), new Vector2(cx + 10 * u, 68 * u), new Vector2(cx + 9 * u, 85 * u),
                new Vector2(cx + 2.5f * u, 85 * u), new Vector2(cx, 70 * u), new Vector2(cx - 2.5f * u, 85 * u), new Vector2(cx - 9 * u, 85 * u),
                new Vector2(cx - 10 * u, 68 * u), new Vector2(cx - 11 * u, 53 * u), new Vector2(cx - 13 * u, 66 * u), new Vector2(cx - 18 * u, 64 * u),
                new Vector2(cx - 15 * u, 46 * u),
            };
            p.fillColor = fill; p.strokeColor = line; p.lineWidth = 1.2f;
            Poly(p, bodyPts); p.Fill(); Poly(p, bodyPts); p.Stroke();
            // Đầu
            var head = Ellipse(cx, 31 * u, 9.5f * u, 9.5f * u, 32);
            Poly(p, head); p.Fill(); Poly(p, head); p.Stroke();
        }

        static Vector2[] Ellipse(float cx, float cy, float rx, float ry, int n)
        {
            var pts = new Vector2[n];
            for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; pts[i] = new Vector2(cx + Mathf.Cos(a) * rx, cy + Mathf.Sin(a) * ry); }
            return pts;
        }

        static void Poly(Painter2D p, Vector2[] pts)
        {
            p.BeginPath(); p.MoveTo(pts[0]);
            for (int i = 1; i < pts.Length; i++) p.LineTo(pts[i]);
            p.ClosePath();
        }

        /// <summary>Khoảng min–max của chỉ số JX2 (ngoại công, nội công)</summary>
        static string Range(double lo, double hi) => hi > lo ? $"{Fmt.Num(lo)} – {Fmt.Num(hi)}" : Fmt.Num(hi);
        /// <summary>Tỉ lệ né đòn của quái thường cùng cấp (quái trúng theo chính xác / (chính xác + né), kẹp Jx2Combat.HIT_MIN–100%; chiêu UseAR = 0 không tính)</summary>
        static double MobMiss(double lvl, Stats s)
        {
            double acc = Jx2Combat.MobAt(lvl).Acc, dg = System.Math.Max(0, s.DodgeR);
            return 1 - System.Math.Max(Jx2Combat.HIT_MIN, System.Math.Min(1, acc + dg > 0 ? acc / (acc + dg) : 1));
        }
        /// <summary>Tổng chỉ số JX2 của các món đang mặc và còn hiệu lực (đã tính cường hóa)</summary>
        static Items.Jx2Stat FromGear(LacKiem.Sim.Char c)
        {
            var r = new Items.Jx2Stat();
            foreach (var k in Items.SLOTS)
            {
                var it = c.Equip[k]; if (!Chars.IsActive(c, it)) continue;
                var j = Items.Jx2Of(it); r.PMin += j.PMin; r.PMax += j.PMax; r.MMin += j.MMin; r.MMax += j.MMax; r.PDef += j.PDef; r.MDef += j.MDef;
            }
            return r;
        }
        static VisualElement StatBox(string k, double v) => StatBox(k, Fmt.Num(v));
        static VisualElement StatBox(string k, string v)
        {
            var b = GearUi.El(); b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.marginRight = 6;
            GearUi.Bg(b, Theme.BG2); GearUi.Bd(b, Theme.Col(Theme.LINE)); Radius(b, 2);
            b.style.paddingLeft = b.style.paddingRight = 8; b.style.paddingTop = b.style.paddingBottom = 5;
            b.Add(Lbl(k, 11, Theme.TX3)); b.Add(Lbl(v, 18, Theme.TX1, true));
            return b;
        }

        /// <summary>Lưới hai cột: con rộng 49%, xuống dòng</summary>
        static VisualElement Grid2()
        {
            var r = Row(true); r.style.alignItems = Align.FlexStart; r.style.justifyContent = Justify.SpaceBetween; return r;
        }

        static VisualElement Pair(string k, string v)
        {
            var r = Row(); r.style.width = Length.Percent(49); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            r.style.borderBottomWidth = 1; r.style.borderBottomColor = Theme.Col(Theme.LINE, 0.5f); r.style.paddingBottom = 1;
            var kl = Lbl(k, 12, Theme.TX3); kl.style.flexShrink = 1; r.Add(kl);
            var vl = Lbl(v, 12, Theme.TX1, true); vl.style.flexShrink = 0; vl.style.marginLeft = 4; r.Add(vl);
            return r;
        }

        /* ---------- Ô thú cưỡi (Core/Sim/Game.Mount.cs) ---------- */

        /// <summary>Ô thú cưỡi: có ngựa thì chạm để mở thẻ ngựa (lên, xuống, đổi ngựa); chưa có thì báo cách nhận</summary>
        Button MountCell(Game g, float size) => MountUi.Cell(g, sel == MountUi.SLOT, () =>
        {
            Msg = null; Note = null;
            if (g.CurMount == null) { sel = null; Note = Mounts.LadderOf(g.C.Sect) != null ? "Chưa có thú cưỡi. Chiến mã Dương Môn mua ở Sứ giả môn phái." : "Chưa có thú cưỡi. Ngựa bán ở Ngự Các, mục Bách Thú."; }
            else sel = sel == MountUi.SLOT ? null : MountUi.SLOT;
            Host.Refresh();
        }, size);

        /// <summary>Nút Lên ngựa hoặc Xuống ngựa và Đóng thẻ của thẻ ngựa</summary>
        Button[] MountActs(Game g)
        {
            // Lên ngựa mất vài giây đứng yên (thanh tiến độ "Thú cưỡi" giữa màn hình), bấm lại thì thôi; xuống ngựa tức thì (Game.Mount.cs)
            var toggle = g.Mounting ? GearUi.BtnSub("Thôi lên ngựa", Act(() => g.StopMount()))
                : g.Riding ? GearUi.BtnSub("Xuống ngựa", Act(() => { var w = g.DismountWhy(); if (w != null || !g.Dismount()) Fail(w ?? "Không xuống ngựa được."); }))
                : GearUi.BtnMain("Lên ngựa", Act(() => { var w = g.MountUpWhy(); if (w != null || !g.MountUp()) Fail(w ?? "Không lên ngựa được."); }));
            var shut = GearUi.BtnSub("Đóng thẻ", () => { sel = null; Msg = null; Note = null; Host.Refresh(); });
            // Mảnh Thú Cưỡi (Game.MountUpgrade): con ở ô có bản Đẹp trong bảng horse_upgrade thì hiện nút nâng, chưa đủ điều kiện thì báo lý do
            var up = string.IsNullOrEmpty(g.C.Mount) ? null : Mounts.Get(Mounts.UPGRADE[g.C.Mount]);

            if (up != null)
            {
                var upBtn = GearUi.BtnSub($"Nâng lên {up.Name} ({Fmt.Num(Mounts.UPGRADE_COST)} mảnh)", Act(() =>
                {
                    var w = g.MountUpgradeWhy(g.C.Mount); if (w != null || !g.MountUpgrade(g.C.Mount)) { Fail(w ?? "Chưa nâng được."); return; }
                    Note = "Đã nâng lên " + up.Name + ".";
                }));
                return new[] { toggle, upBtn, shut };
            }
            return new[] { toggle, shut };
        }


        /// <summary>Thẻ ngựa của ô thú cưỡi (acts: kèm nút trong thẻ); chạm ngựa khác trong thẻ thì đổi</summary>
        VisualElement MountCard(Game g, float width, bool acts = true)
        {
            return MountUi.Card(g, g.CurMount, width, id => { Msg = null; Note = null; if (!g.UseMount(id)) { if (id != g.C.Mount) Fail(g.MountWhy(id) ?? "Không đổi được."); } else Note = "Đổi sang " + Mounts.Get(id).Name + "."; Host.Refresh(); },
                acts ? MountActs(g) : null);
        }

        /* ---------- Văn Sức (docs/thiet-ke/van-suc.md mục 6) ---------- */

        /// <summary>Kiểu khối Văn Sức: Desk bảng máy tính, Col cột thuộc tính của tờ ngang (hẹp), Wide hàng riêng của tờ dọc</summary>
        enum VsMode { Desk, Col, Wide }
        /// <summary>Tên ngắn năm ô (JX2: Văn Sức-Quán, Y, Trang, hai ô Giới Chỉ) cho ô trống nhỏ và tên dưới ô</summary>
        static readonly string[] VS_SHORT = { "Quán", "Y", "Trang", "Giới Chỉ", "Giới Chỉ" };
        /// <summary>Màu nhãn năm hệ (Theme), điểm công đỏ và điểm thủ xanh như bảng F3 của JX2 (VNG)</summary>
        static readonly string[] VS_ELE_COL = { Theme.KIM, Theme.MOC, Theme.THUY, Theme.HOA, Theme.THO };
        const string VS_ATK = "#ff7a70", VS_DEF = "#6fb4ff";

        /// <summary>
        /// Khối Văn Sức: đầu khối (số món đang mặc, bộ đang bật, chú thích công đỏ thủ xanh), hàng năm ô (chạm ô đang mặc thì mở thẻ đồ kèm
        /// Tháo ra như ô trang bị; ô trống thì nhắc nguồn nhận), hàng điểm công, thủ năm hệ đọc từ Stats.EleAtk, EleDef (null là 0)
        /// </summary>
        /// <summary>
        /// Khối bộ đồ đang mặc (docs/thiet-ke/trang-bi-su-mon-chien-truong.md): mỗi bộ JX2 (Jx2Attrs.SuitOf) một dòng tên bộ, số món đang có hiệu lực
        /// trên số ô và số dòng thưởng đã bật (Jx2Attrs.SuitOn, như thẻ đồ); không mặc bộ nào thì null
        /// </summary>
        VisualElement SuitBlock(Game g, bool desk)
        {
            var c = g.C; var cnt = new Dictionary<SuitDef, int>(); var order = new List<SuitDef>();
            foreach (var kv in c.Equip)
            {
                var it = kv.Value; if (it?.T == null || !Chars.IsActive(c, it)) continue;
                var d = Jx2Attrs.SuitOf(Jx2Items.Get(it.T)); if (d == null) continue;
                if (!cnt.ContainsKey(d)) { cnt[d] = 0; order.Add(d); }
                cnt[d]++;
            }
            if (order.Count == 0) return null;
            int fs = desk ? 12 : 11;
            var blk = GearUi.El(); blk.style.flexShrink = 0;
            GearUi.Bg(blk, Theme.BG1, 0.9f); GearUi.Bd(blk, Theme.Col(Theme.LINE)); Radius(blk, 3);
            blk.style.paddingLeft = blk.style.paddingRight = desk ? 8 : 6; blk.style.paddingTop = blk.style.paddingBottom = desk ? 6 : 4;
            blk.Add(Lbl("Bộ đồ", fs + 1, Theme.Cur.Ac, true));
            foreach (var d in order)
            {
                int on = Jx2Attrs.SuitOn(d, cnt[d]);
                var l = Lbl($"{d.Name} ({Fmt.Num(cnt[d])}/{Fmt.Num(d.Slots)}): bật {Fmt.Num(on)}/{Fmt.Num(d.Lines.Count)} dòng thưởng", fs, on > 0 ? Theme.SETC : Theme.TX3);
                l.style.whiteSpace = WhiteSpace.Normal; blk.Add(l);
            }
            return blk;
        }

        VisualElement VsBlock(Game g, VsMode mode)
        {
            var c = g.C; var st = g.Player.St; bool desk = mode == VsMode.Desk, col = mode == VsMode.Col;
            float cell = desk ? 50 : col ? 28 : 40; int fs = desk ? 12 : col ? 10 : 11;
            var blk = GearUi.El(); blk.style.flexShrink = 0;
            if (!col)
            {
                GearUi.Bg(blk, Theme.BG1, 0.9f); GearUi.Bd(blk, Theme.Col(Theme.LINE)); Radius(blk, 3);
                blk.style.paddingLeft = blk.style.paddingRight = desk ? 8 : 6; blk.style.paddingTop = blk.style.paddingBottom = desk ? 6 : 4;
            }
            else blk.style.marginBottom = 2;

            // Số món đang mặc và bộ đang bật (đủ năm ô cùng một mã bộ khác 0, như Chars.VanSucStats)
            int n = 0; double suit = -1;
            foreach (var k in VanSuc.SLOTS) { var p = VanSuc.Piece(c.Equip[k]?.T); if (p == null) continue; n++; suit = n == 1 ? p.Suit : suit == p.Suit ? suit : 0; }
            var sd = n >= VanSuc.SuitNeed && suit > 0 ? VanSuc.Suit(suit) : null;
            var hd = Row(); hd.style.flexShrink = 0; hd.style.marginBottom = desk ? 5 : 3;
            hd.Add(Lbl("Văn Sức", fs + 1, Theme.Cur.Ac, true));
            string info = n == 0 && !Chars.EquipLvlOk(c, VanSuc.REQ_LVL) ? $"mở từ cấp {Fmt.Num(VanSuc.REQ_LVL)}" : $"{n}/{VanSuc.SLOTS.Length}" + (sd != null ? " · bộ " + sd.Name : "");
            var il = Lbl(info, fs - 1, sd != null ? Theme.SETC : Theme.TX3); il.style.marginLeft = 5; il.style.flexGrow = 1; il.style.flexShrink = 1; il.style.minWidth = 0;
            il.style.whiteSpace = WhiteSpace.NoWrap; il.style.overflow = Overflow.Hidden; hd.Add(il);
            var la = Lbl("công", fs - 1, VS_ATK); la.style.flexShrink = 0; hd.Add(la);
            var ld = Lbl("thủ", fs - 1, VS_DEF); ld.style.flexShrink = 0; ld.style.marginLeft = 4; hd.Add(ld);
            blk.Add(hd);

            // Hàng năm ô, cột đều nhau; tên ngắn dưới ô ở bảng máy tính
            var cells = Row(); cells.style.flexShrink = 0; cells.style.justifyContent = Justify.SpaceBetween; cells.style.alignItems = Align.FlexStart;
            for (int i = 0; i < VanSuc.SLOTS.Length; i++)
            {
                var k = VanSuc.SLOTS[i]; var it = c.Equip[k];
                var w = GearUi.El(); w.style.alignItems = Align.Center; w.style.flexShrink = 0; w.style.width = desk ? cell + 14 : cell;
                w.Add(GearUi.SlotCell(g, k, it, sel == k, () =>
                {
                    Msg = null; Note = null;
                    if (it == null) Note = !Chars.EquipLvlOk(c, VanSuc.REQ_LVL) ? $"Văn Sức mở từ cấp {Fmt.Num(VanSuc.REQ_LVL)}." : "Ô Văn Sức còn trống: nhận khắc bản ở Bách Hiểu Sinh (Đại Lý phủ), mở trong hành trang rồi mặc vào.";
                    else sel = sel == k ? null : k;
                    Host.Refresh();
                }, cell, VS_SHORT[i], desk ? 10 : col ? 7 : 9));
                if (desk) { var l = Lbl(VS_SHORT[i], 10, it != null ? Theme.TX2 : Theme.TX4); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.marginTop = 1; w.Add(l); }
                cells.Add(w);
            }
            blk.Add(cells);

            // Điểm công (đỏ), thủ (xanh) năm hệ; máy tính một ô mỗi hệ ghi ngang, tờ thì cột dưới mỗi ô ghi đứng
            var er = Row(); er.style.flexShrink = 0; er.style.marginTop = desk ? 6 : 3; er.style.justifyContent = Justify.SpaceBetween; er.style.alignItems = Align.Stretch;
            for (int i = 0; i < Attrs.ELEMS.Length; i++)
            {
                double atk = st?.EleAtk != null && i < st.EleAtk.Length ? st.EleAtk[i] : 0, def = st?.EleDef != null && i < st.EleDef.Length ? st.EleDef[i] : 0;
                var b = GearUi.El(); b.style.flexShrink = 0; GearUi.Bg(b, Theme.BG2, 0.9f); GearUi.Bd(b, Theme.Col(Theme.LINE)); Radius(b, 2);
                var nm = Lbl(Attrs.ELEM_NAME[Attrs.ELEMS[i]], fs - 1, VS_ELE_COL[i], true); nm.style.whiteSpace = WhiteSpace.NoWrap;
                var a = Lbl(Fmt.Num(atk), fs, VS_ATK, true); var d = Lbl(Fmt.Num(def), fs, VS_DEF, true);
                foreach (var x in new[] { nm, a, d }) { x.style.unityTextAlign = TextAnchor.MiddleCenter; x.style.flexShrink = 0; }
                if (desk)
                {
                    b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.marginLeft = i > 0 ? 4 : 0;
                    b.style.paddingLeft = b.style.paddingRight = 5; b.style.height = 22;
                    nm.style.flexGrow = 1; nm.style.unityTextAlign = TextAnchor.MiddleLeft; a.style.marginRight = 5;
                }
                else { b.style.width = cell; b.style.paddingTop = b.style.paddingBottom = 1; b.style.alignItems = Align.Center; }
                b.Add(nm); b.Add(a); b.Add(d);
                er.Add(b);
            }
            blk.Add(er);
            return blk;
        }

        void Unequip(Game g, string k)
        {
            var c = g.C; var it = c.Equip[k]; if (it == null) return;
            g.Unequip(k);
            if (c.Equip[k] != null) Fail(Chars.BagFull(c) ? "Túi đầy, không tháo được." : "Không tháo được món này.");
            else { if (sel == k) sel = null; Note = "Đã tháo " + Items.ItemName(it) + "."; }
        }

        /// <summary>Một ô tiềm năng: tên (tiềm năng chính của nhánh màu nhấn, phụ viền nhạt), giá trị, +1 +5 Hết; dòng mô tả nhỏ bên dưới</summary>
        /// <summary>
        /// Nhãn tiềm năng cộng thêm từ đồ, bộ đồ (Stats.Pot trừ điểm tự phân), xanh khi cộng, đỏ khi trừ; null khi không có. Điểm tự phân
        /// vẫn in riêng để nút +1, +5 rõ là cộng vào đâu
        /// </summary>
        static VisualElement PotBonusLbl(Game g, string k, int size)
        {
            var pot = g.Player?.St?.Pot; int i = System.Array.IndexOf(Attrs.ATTR_IDS, k);
            if (pot == null || i < 0 || i >= pot.Length) return null;
            double bn = System.Math.Round(pot[i] - g.C.Attr[k]); if (bn == 0) return null;
            var l = Lbl((bn > 0 ? "+" : "") + Fmt.Num(bn), size, bn > 0 ? Theme.OK : Theme.NG, true); l.style.flexShrink = 0;
            return l;
        }

        VisualElement AttrCell(Game g, string k, int role)
        {
            bool main = role == 2;
            var c = g.C; var d = Attrs.ATTRS[k]; double pts = c.AttrPts;
            var cell = GearUi.El(); cell.style.width = Length.Percent(49); cell.style.marginBottom = 6;
            GearUi.Bg(cell, role > 0 ? Theme.BG2 : Theme.BG1, 0.9f); GearUi.Bd(cell, Theme.Col(role > 0 ? Theme.Cur.Ac : Theme.LINE, main ? 0.45f : role == 1 ? 0.3f : 1)); Radius(cell, 2);
            cell.style.paddingLeft = cell.style.paddingRight = 6; cell.style.paddingTop = cell.style.paddingBottom = 4;
            var r = Row();
            var nl = Lbl(d.Name, 13, main ? Theme.Cur.Ac : Theme.TX1, true); nl.style.flexGrow = 1; nl.style.flexShrink = 1; r.Add(nl);
            var v = Lbl(Fmt.Num(c.Attr[k]), 14, Theme.TX1, true); v.style.marginRight = 4; r.Add(v);
            var bl = PotBonusLbl(g, k, 12); if (bl != null) { bl.style.marginRight = 4; r.Add(bl); }
            r.Add(GearUi.BtnMini("+1", Act(() => g.AddAttr(k, 1)), pts >= 1));
            r.Add(GearUi.BtnMini("+5", Act(() => g.AddAttr(k, 5)), pts >= 5));
            r.Add(GearUi.BtnMini("Hết", Act(() => g.AddAttr(k, g.C.AttrPts)), pts >= 1));
            cell.Add(r);
            var ds = Lbl(AttrText(c, k, Skills.SECTS[c.Sect] != null), 10, Theme.TX4); ds.style.marginTop = 1;
            cell.Add(ds);
            return cell;
        }
    }
}
