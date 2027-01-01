using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Danh hiệu (docs/thiet-ke/giao-dien/danh-hieu.md mục 4; Data/DanhHieu.cs, Sim/Game.DanhHieu.cs): đầu bảng là số danh hiệu đã có và dải
    /// "Cộng dồn khi không đeo"; bên trái danh sách có ba tab Tất cả, Đã có, Chưa có (xếp đang đeo, đã có từ cấp cao, chưa có từ gần đạt); bên phải
    /// chi tiết danh hiệu đang chọn: tên trên nền khung cỡ lớn, lời dẫn, cách kiếm với tiến độ và thước năm mốc, hai khối Khi đeo, Khi không đeo
    /// (số cấp đang có và cấp kế), câu ngắn và ấn ở đáy. Cầm dọc thì danh sách ở trên, chi tiết ở dưới, cuộn chung. Mở từ bảng Nhân vật. Danh hiệu
    /// đang chọn, tab là state của giao diện; vẽ lại khi g.Rev đổi vẫn giữ chỗ cuộn (Ui.Keep). Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed class DanhHieuPanel : GamePanel
    {
        public const string ID = "danhhieu";
        public override string Id => ID;
        public override string Title => "Danh hiệu";
        public override bool InMenu => false;
        public override bool Themed => true;
        public override bool SheetFill => true;
        public override float Width => 1000;

        /// <summary>Mở bảng chọn sẵn danh hiệu này (thông báo nhận mới, lên cấp); dùng một lần</summary>
        public static int Want;
        static int sel; static string filter = "tat";
        const string ROW_BG = "#0d191d", ROW_BD = "#1f3036", ROW_ON = "#1c2415", GOLD = "#e8c46a", ACT_BG = "#0c1f16", ACT_BD = "#3f9a62";

        public override void OnOpen(Game g) { if (Want > 0) { sel = Want; filter = "tat"; Want = 0; } }

        /// <summary>
        /// DevShot ("danhhieu*"): dựng sẵn danh hiệu, bộ đếm rồi mở bảng. "danhhieu" ba danh hiệu đã có (Hành Tẩu Giang Hồ cấp 2 đang đeo, Thần Kê Diệu
        /// Toán cấp 3, Thánh Treo Máy cấp 1) như mẫu của agent thiết kế; "danhhieu_max" cả năm cấp 5; "danhhieu_chua" chưa có gì, chọn Phá Gia Chi Bảo;
        /// "danhhieu_hud" như "danhhieu" (DevShot không mở bảng, soi khung trên đầu và thông báo). Chỉ để chụp, không lưu
        /// </summary>
        public static void DevSeed(Game g, string tag)
        {
            var c = g.C; foreach (var d in DanhHieu.ALL) c.Mats.Delete(d.Key);
            c.Mats[DanhHieu.K_DEO] = 0; c.Mats[DanhHieu.K_THE] = 0; c.Mats[DanhHieu.K_FAIL] = 64; filter = "tat"; sel = DanhHieu.HANH_TAU;
            c.Stat.Deaths = 412; c.Stat.Kills = 418200; c.Stat.BotTime = 212 * 3600;
            if (tag == "danhhieu_chua") { c.Stat.Deaths = 64; c.Stat.Kills = 31200; c.Stat.BotTime = 40 * 3600; sel = DanhHieu.PHA_GIA; }
            else if (tag == "danhhieu_max")
            {
                foreach (var d in DanhHieu.ALL) c.Mats[d.Key] = DanhHieu.MAX_LV;
                c.Stat.Deaths = 3000; c.Stat.Kills = 1e6; c.Stat.BotTime = 1200 * 3600; c.Mats[DanhHieu.K_THE] = 15; c.Mats[DanhHieu.K_FAIL] = 2000; c.Mats[DanhHieu.K_DEO] = DanhHieu.HANH_TAU;
            }
            else { c.Mats[DanhHieu.Of(DanhHieu.HANH_TAU).Key] = 2; c.Mats[DanhHieu.Of(DanhHieu.THAN_KE).Key] = 3; c.Mats[DanhHieu.Of(DanhHieu.TREO_MAY).Key] = 1; c.Mats[DanhHieu.K_DEO] = DanhHieu.HANH_TAU; }
            g.Refresh(); g.Rev++;
        }

        public override void Render(Game g)
        {
            var c = g.C; bool sheet = Sheet, tall = sheet && Tall;
            int fs = sheet ? 13 : 14, fsS = sheet ? 11 : 12;
            float rowFs = tall ? 17 : sheet ? 15 : 16, bigFs = tall ? 30 : sheet ? 24 : 30;
            var list = Sorted(c);
            if (DanhHieu.Of(sel) == null) sel = list[0].Id;
            var d = DanhHieu.Of(sel);

            var root = GearUi.El(); root.style.flexGrow = 1; root.style.minHeight = 0;
            root.Add(Head(c, fs, fsS));
            ScrollView all = null; VisualElement inner;
            if (tall) { all = Keep(new ScrollView(ScrollViewMode.Vertical), ID + ".all"); all.style.flexGrow = 1; root.Add(all); inner = all.contentContainer; }
            else { inner = Row(); inner.style.alignItems = Align.Stretch; inner.style.flexGrow = 1; inner.style.minHeight = 0; root.Add(inner); }

            /* ----- Danh sách ----- */
            // Trong vùng cuộn, khối cao hơn chỗ hiện thì bị co lại và chữ đè nhau: mọi khối con của vùng cuộn đặt không co (flexShrink 0)
            var left = GearUi.El(); left.style.flexShrink = 0;
            if (tall) left.style.marginBottom = 10; else { left.style.width = sheet ? 380 : 420; left.style.marginRight = 12; }
            left.Add(Tabs(c, fs));
            VisualElement rows;
            if (tall) rows = left;
            else
            {
                var sc = Keep(new ScrollView(ScrollViewMode.Vertical), ID + ".list"); sc.style.flexGrow = 1;
                if (!sheet) sc.style.maxHeight = 560;
                left.Add(sc); rows = sc.contentContainer;
            }
            int shown = 0;
            foreach (var x in list)
            {
                bool has = DanhHieu.Has(c, x);
                if (filter == "co" && !has || filter == "chua" && has) continue;
                rows.Add(RowEl(g, x, rowFs, fs, fsS)); shown++;
            }
            if (shown == 0) { var l = Lbl(filter == "co" ? "Chưa có danh hiệu nào." : "Đã có đủ mọi danh hiệu.", fs, Theme.TX3); l.style.marginTop = 8; rows.Add(l); }
            inner.Add(left);

            /* ----- Chi tiết ----- */
            var right = GearUi.El(); right.style.flexGrow = 1; right.style.flexShrink = tall ? 0 : 1; right.style.minWidth = 0;
            right.style.backgroundColor = Theme.Col(Theme.BG1, 0.85f); GearUi.Bd(right, Theme.Col(ROW_BD)); Radius(right, 3);
            right.style.paddingLeft = right.style.paddingRight = tall ? 12 : 16; right.style.paddingTop = 10; right.style.paddingBottom = 10;
            if (tall) right.Add(Detail(g, d, bigFs, fs, fsS));
            else { var sc = Keep(new ScrollView(ScrollViewMode.Vertical), ID + ".detail", d.Id.ToString()); sc.style.flexGrow = 1; sc.Add(Detail(g, d, bigFs, fs, fsS)); right.Add(sc); }
            inner.Add(right);
            Body.Add(root);
        }

        /// <summary>Xếp: đang đeo, đã có từ cấp cao xuống, chưa có từ gần đạt xuống; cùng hạng theo id</summary>
        static List<DhDef> Sorted(LacKiem.Sim.Char c)
        {
            var w = DanhHieu.Worn(c); var l = new List<DhDef>(DanhHieu.ALL);
            int Grp(DhDef d) => d == w ? 0 : DanhHieu.Has(c, d) ? 1 : 2;
            double Sub(DhDef d) => DanhHieu.Has(c, d) ? -DanhHieu.Lv(c, d) : -Math.Min(1, DanhHieu.Progress(c, d) / d.Need[0]);
            l.Sort((a, b) => { int ga = Grp(a), gb = Grp(b); if (ga != gb) return ga.CompareTo(gb); int s = Sub(a).CompareTo(Sub(b)); return s != 0 ? s : a.Id.CompareTo(b.Id); });
            return l;
        }

        /// <summary>Đầu bảng: số đã có, dải cộng dồn các dòng khi không đeo đang có tác dụng</summary>
        VisualElement Head(LacKiem.Sim.Char c, int fs, int fsS)
        {
            var box = Row(true); box.style.alignItems = Align.Center; box.style.flexShrink = 0; box.style.marginBottom = 8; box.style.paddingBottom = 6;
            box.style.borderBottomWidth = 1; box.style.borderBottomColor = Theme.Col(ROW_BD);
            box.Add(Sp(Lbl($"Đã có <color={GOLD}>{DanhHieu.Count(c)}/{DanhHieu.ALL.Length}</color>", fs + 1, Theme.TX3, true), 18));
            box.Add(Sp(Lbl("Cộng dồn khi không đeo", fs, Theme.TX3), 14));
            var w = DanhHieu.Worn(c); bool any = false;
            foreach (var d in DanhHieu.ALL)
            {
                int lv = DanhHieu.Lv(c, d); if (lv <= 0 || d == w) continue; any = true;
                box.Add(Sp(Lbl($"{d.Stat} <color={Theme.OK}>+{DanhHieu.Val(d, false, lv)}</color>", fs, Theme.TX1, true), 14));
            }
            if (!any) box.Add(Lbl("Chưa có gì để cộng.", fs, Theme.TX3));
            return box;
        }
        static Label Sp(Label l, float right) { l.style.marginRight = right; return l; }

        /// <summary>Ba tab Tất cả, Đã có, Chưa có kèm số đếm</summary>
        VisualElement Tabs(LacKiem.Sim.Char c, int fs)
        {
            int have = DanhHieu.Count(c), total = DanhHieu.ALL.Length;
            var bar = Row(); bar.style.flexShrink = 0; bar.style.marginBottom = 6; bar.style.borderBottomWidth = 2; bar.style.borderBottomColor = Theme.Col(ROW_BD);
            void Add(string id, string name, int n)
            {
                bool on = filter == id;
                var b = new Button(() => { filter = id; Host.Refresh(); }) { text = "" };
                b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.marginLeft = b.style.marginRight = 0; b.style.paddingTop = b.style.paddingBottom = 6;
                b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = 0; b.style.borderBottomWidth = 2; b.style.marginBottom = -2;
                b.style.borderBottomColor = on ? Theme.Col(GOLD) : new Color(0, 0, 0, 0);
                b.style.backgroundColor = on ? Theme.Col(ROW_ON, 0.9f) : new Color(0, 0, 0, 0);
                b.Add(Lbl($"{name} {n}", fs + 1, on ? GOLD : Theme.TX2, true)); b.style.alignItems = Align.Center;
                bar.Add(b);
            }
            Add("tat", "Tất cả", total); Add("co", "Đã có", have); Add("chua", "Chưa có", total - have);
            return bar;
        }

        static string Status(LacKiem.Sim.Char c, DhDef d, out string col)
        {
            if (DanhHieu.Worn(c) == d) { col = Theme.OK; return "Đang đeo"; }
            if (DanhHieu.Has(c, d)) { col = Theme.TX2; return "Đã có"; }
            col = Theme.TX3; return "Chưa có";
        }
        /// <summary>Tiến độ tới cấp kế: "Cấp 3: 412 / 700" (kèm đơn vị khi unit), hay "Đã tối đa"; k là phần thanh tiến độ</summary>
        static string Next(LacKiem.Sim.Char c, DhDef d, bool unit, out float k)
        {
            int lv = DanhHieu.Lv(c, d); double now = DanhHieu.Progress(c, d);
            if (lv >= DanhHieu.MAX_LV) { k = 1; return "Đã tối đa"; }
            double need = d.Need[lv]; k = Mathf.Clamp01((float)(now / need));
            return $"Cấp {lv + 1}: {Fmt.Num(Math.Min(now, need))} / {Fmt.Num(need)}" + (unit ? " " + d.Unit : "");
        }

        /// <summary>Một hàng danh sách: tên trên nền khung, trạng thái, cấp, thanh tiến độ và mốc kế</summary>
        Button RowEl(Game g, DhDef d, float rowFs, int fs, int fsS)
        {
            var c = g.C; int lv = DanhHieu.Lv(c, d); bool on = d.Id == sel; int id = d.Id;
            var b = new Button(() => { sel = id; Host.Refresh(); }) { text = "" };
            b.style.flexDirection = FlexDirection.Row; b.style.alignItems = Align.Center; b.style.marginLeft = b.style.marginRight = 0; b.style.marginBottom = 4; b.style.flexShrink = 0;
            b.style.paddingLeft = 8; b.style.paddingRight = 10; b.style.paddingTop = b.style.paddingBottom = 6; Radius(b, 2);
            b.style.backgroundColor = Theme.Col(on ? ROW_ON : ROW_BG, on ? 0.95f : 0.8f);
            GearUi.Bd(b, Theme.Col(on ? GOLD : ROW_BD, on ? 0.9f : 1));
            if (on) b.style.borderLeftWidth = 3;
            var fr = new DhKhung().Set(d.Id, lv, rowFs); fr.style.marginRight = 10; b.Add(fr);
            var info = GearUi.El(); info.style.flexGrow = 1; info.style.minWidth = 0;
            var top = Row(); top.style.justifyContent = Justify.SpaceBetween;
            top.Add(Lbl(Status(c, d, out var sc), fs, sc, true));
            if (lv > 0) top.Add(Lbl($"Cấp {lv}/{DanhHieu.MAX_LV}", fs, Theme.TX1, true));
            info.Add(top);
            var nx = Next(c, d, false, out float k);
            // GearUi.Bar giãn theo trục chính (flexGrow 1, dùng trong hàng ngang); trong cột thì phải tắt, không thì thanh phình theo chiều cao hàng
            var bar = GearUi.Bar(k, Theme.Col(GOLD), 5); bar.style.flexGrow = 0; bar.style.marginTop = 5; bar.style.marginBottom = 5; info.Add(bar);
            info.Add(Lbl(nx, fsS + 1, Theme.TX3, true));
            b.Add(info);
            return b;
        }

        /// <summary>Chi tiết danh hiệu d (danh-hieu.md mục 4, năm phần)</summary>
        VisualElement Detail(Game g, DhDef d, float bigFs, int fs, int fsS)
        {
            var c = g.C; int lv = DanhHieu.Lv(c, d); bool has = lv > 0, worn = DanhHieu.Worn(c) == d;
            var box = GearUi.El(); box.style.flexShrink = 0;

            // 1. Tên trên nền khung cỡ lớn, trạng thái, cấp
            var top = Row(true); top.style.alignItems = Align.Center;
            var fr = new DhKhung().Set(d.Id, lv, bigFs); fr.style.marginRight = 16; top.Add(fr);
            var st = GearUi.El();
            st.Add(Lbl(Status(c, d, out var scol), fs + 2, scol, true));
            if (has) st.Add(Lbl($"Cấp {lv}/{DanhHieu.MAX_LV}", fs + 14, Theme.TX1, true));
            top.Add(st); box.Add(top);

            // 2. Lời dẫn
            var lore = Lbl(d.Desc, fs + 2, GOLD); lore.style.whiteSpace = WhiteSpace.Normal; lore.style.marginTop = 6; lore.style.marginBottom = 8;
            box.Add(lore);
            box.Add(Line());

            // 3. Cách kiếm, tiến độ, thước năm mốc
            var how = Row(true); how.style.justifyContent = Justify.SpaceBetween; how.style.alignItems = Align.FlexEnd; how.style.marginTop = 8;
            var hl = GearUi.El(); hl.Add(Lbl("Cách kiếm", fs, Theme.TX3)); var ht = Lbl(d.How, fs + 2, Theme.TX1, true); ht.style.whiteSpace = WhiteSpace.Normal; hl.Add(ht);
            how.Add(hl); how.Add(Lbl(Next(c, d, true, out _), fs + 1, GOLD, true));
            box.Add(how);
            if (d.Id == DanhHieu.PHA_GIA)
            {
                double inBag = g.GoodsHave(DanhHieu.THE, true) + g.GoodsHave(DanhHieu.THE, false);
                if (inBag > 0) box.Add(Lbl($"Trong hành trang còn {Fmt.Num(inBag)} {ItemLooks.Goods(DanhHieu.THE).Name}, dùng ở Túi đồ.", fsS + 1, Theme.TX2));
            }
            box.Add(Ruler(d, lv, fs));

            // 4. Hai khối Khi đeo, Khi không đeo
            var two = Row(); two.style.marginTop = 10; two.style.alignItems = Align.Stretch;
            two.Add(Effect(d, true, lv, has && worn, has, fs));
            var sp = GearUi.El(); sp.style.width = 10; two.Add(sp);
            two.Add(Effect(d, false, lv, has && !worn, has, fs));
            box.Add(two);

            // 5. Đáy: câu ngắn và một ấn
            var foot = Row(); foot.style.alignItems = Align.Center; foot.style.justifyContent = Justify.SpaceBetween; foot.style.marginTop = 12; foot.style.paddingTop = 8;
            foot.style.borderTopWidth = 1; foot.style.borderTopColor = Theme.Col(ROW_BD);
            string say; Button act; int id = d.Id;
            if (worn) { say = "Tháo ra thì dòng khi không đeo có tác dụng."; act = Seal("Tháo", "bo", () => { g.DhOff(); Host.Refresh(); }, true); }
            else if (has) { say = "Đeo cái này thì danh hiệu đang đeo về dòng khi không đeo."; act = Seal("Đeo", "mac", () => { g.DhWear(id); Host.Refresh(); }, true); }
            else if (d.Id == DanhHieu.PHA_GIA) { say = "Nhà còn thì danh hiệu chưa có."; act = Seal("Tới Ngự Các", "ngu_cac", () => { ShopPanel.Only = null; ShopPanel.Want = DanhHieu.THE; Host.Open("shop-linh"); }, true); }
            else { say = "Chưa đủ mốc. Cứ từ từ, rồi sẽ tới."; act = Seal("Đeo", "mac", null, false); }
            var sl = Lbl(say, fs + 1, Theme.TX2); sl.style.whiteSpace = WhiteSpace.Normal; sl.style.flexShrink = 1; sl.style.marginRight = 10;
            foot.Add(sl); foot.Add(act);
            box.Add(foot);
            return box;
        }

        static VisualElement Line() { var l = GearUi.El(); l.style.height = 1; l.style.backgroundColor = Theme.Col(ROW_BD); return l; }

        /// <summary>Thước năm mốc: vòng số cấp, mốc bên dưới; vòng đã đạt mang màu chữ của cấp đó, đoạn nối tới cấp đang có màu vàng</summary>
        static VisualElement Ruler(DhDef d, int lv, int fs)
        {
            const float R = 26; int n = DanhHieu.MAX_LV;
            var box = GearUi.El(); box.style.marginTop = 10; box.style.marginBottom = 2;
            var line = GearUi.El(); line.style.position = Position.Absolute; line.style.top = R / 2 - 1; line.style.height = 2;
            line.style.left = Length.Percent(50f / n); line.style.width = Length.Percent(100f - 100f / n); line.style.backgroundColor = Theme.Col(Theme.LINE);
            box.Add(line);
            if (lv >= 2)
            {
                var gl = GearUi.El(); gl.style.position = Position.Absolute; gl.style.top = R / 2 - 1; gl.style.height = 2;
                gl.style.left = Length.Percent(50f / n); gl.style.width = Length.Percent((100f - 100f / n) * (lv - 1) / (n - 1)); gl.style.backgroundColor = Theme.Col(GOLD);
                box.Add(gl);
            }
            var row = Row();
            for (int i = 0; i < n; i++)
            {
                bool got = i < lv; string col = got ? DanhHieuUi.Col(i + 1) : Theme.TX3;
                var cell = GearUi.El(); cell.style.flexGrow = 1; cell.style.flexBasis = 0; cell.style.alignItems = Align.Center;
                var ring = GearUi.El(); ring.style.width = ring.style.height = R; Radius(ring, R / 2); ring.style.alignItems = Align.Center; ring.style.justifyContent = Justify.Center;
                ring.style.backgroundColor = Theme.Col(Theme.BG0); GearUi.Bd(ring, Theme.Col(col), 2);
                ring.Add(Lbl((i + 1).ToString(), fs, got ? col : Theme.TX3, true));
                cell.Add(ring);
                var v = Lbl(Fmt.Num(d.Need[i]), fs + 1, got ? Theme.TX1 : Theme.TX3, true); v.style.marginTop = 3; cell.Add(v);
                row.Add(cell);
            }
            box.Add(row);
            return box;
        }

        /// <summary>Khối một dòng tác dụng: số của cấp đang có (chưa có thì cấp 1), dòng cấp kế, nhãn đang có tác dụng hay đang nghỉ</summary>
        static VisualElement Effect(DhDef d, bool wear, int lv, bool active, bool has, int fs)
        {
            var b = GearUi.El(); b.style.flexGrow = 1; b.style.flexBasis = 0; b.style.paddingLeft = b.style.paddingRight = 12; b.style.paddingTop = b.style.paddingBottom = 8; Radius(b, 2);
            b.style.backgroundColor = Theme.Col(active ? ACT_BG : ROW_BG, 0.9f); GearUi.Bd(b, Theme.Col(active ? ACT_BD : ROW_BD), active ? 2 : 1);
            var top = Row(); top.style.justifyContent = Justify.SpaceBetween;
            top.Add(Lbl(wear ? "Khi đeo" : "Khi không đeo", fs + 1, Theme.TX2, true));
            top.Add(Lbl(!has ? "Chưa có" : active ? "Đang có tác dụng" : "Đang nghỉ", fs, active ? Theme.OK : Theme.TX3, true));
            b.Add(top);
            int show = Math.Max(1, lv);
            var v = Lbl(DanhHieu.Line(d, wear, show), fs + 5, has ? Theme.TX1 : Theme.TX2, true); v.style.whiteSpace = WhiteSpace.Normal; v.style.marginTop = 4; b.Add(v);
            if (lv >= DanhHieu.MAX_LV) b.Add(Lbl("Đã tối đa", fs + 1, GOLD, true));
            else if (has)
            {
                b.Add(Lbl($"Cấp {lv + 1}: <color={Theme.BON}>{DanhHieu.Val(d, wear, lv + 1)}</color>", fs + 1, Theme.TX3, true));
            }
            return b;
        }

        /// <summary>Ấn kiểu kiếm hiệp: ấn icon và chữ nhỏ bên dưới; ok false thì mờ, không bấm được</summary>
        static Button Seal(string text, string icon, Action fn, bool ok)
        {
            var b = new Button(fn ?? (() => { })) { text = "" }; b.style.backgroundColor = Color.clear;
            b.style.borderLeftWidth = b.style.borderRightWidth = b.style.borderTopWidth = b.style.borderBottomWidth = 0;
            b.style.minWidth = 70; b.style.flexDirection = FlexDirection.Column; b.style.alignItems = Align.Center; b.style.flexShrink = 0;
            b.style.paddingLeft = b.style.paddingRight = 2; b.style.opacity = ok ? 1 : 0.45f; b.SetEnabled(ok);
            var s = UiIcons.Seal(icon, 44); s.pickingMode = PickingMode.Ignore; b.Add(s);
            var l = Lbl(text, 13, "#f6ead0", true); l.pickingMode = PickingMode.Ignore; b.Add(l);
            return b;
        }
    }
}
