using System;
using System.Collections.Generic;
using System.Globalization;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Bảng Tụ Bảo Trai (docs/thiet-ke/tu-bao-trai.md mục 6; Data/TuBaoTrai.cs, Sim/Game.TuBaoTrai.cs), thay cửa sổ JbzBox của client (client không có
    /// tranh khung riêng nên dùng khung bảng theo token): kỳ, lượt tích lũy, Huyền Thạch và Thiên Kiêu Lệnh đang có, ba nút quay (Huyền Thạch, 1 lượt
    /// và 10 lượt Thiên Kiêu Lệnh), lưới 30 món có thể ra theo bảng đang xem (món không ra ở bảng đó mờ đi; món vừa ra viền vàng kèm số lần), danh
    /// sách tám mốc với trạng thái Chưa đạt, Nhận, Đã nhận. Mở từ hội thoại Chủ thương hội. Chỉ đọc state, bấm là gọi lệnh của Game
    /// </summary>
    public sealed class TuBaoTraiPanel : GamePanel
    {
        public const string ID = "tubaotrai";
        public override string Id => ID;
        public override string Title => TuBaoTrai.NAME;
        public override bool InMenu => false;
        public override bool Themed => true;
        public override float Width => 960;

        /// <summary>Mở từ dòng "Nhận thưởng tích lũy": màn dọc đặt khối mốc lên trước lưới món</summary>
        public static bool ToMilestones;
        static bool mileFirst;
        /// <summary>Bảng đang xem trên lưới: true Thiên Kiêu Lệnh, false Huyền Thạch</summary>
        static bool viewIb = true;
        /// <summary>Dòng kết quả (câu quay, lý do, tỉ lệ của ô vừa chạm) và giọng đỏ</summary>
        static string say; static bool sayBad;

        const string GOLD = "#e8c46a", ROW_BG = "#0d191d", ROW_BD = "#1f3036";

        public override void OnOpen(Game g) { say = null; sayBad = false; mileFirst = ToMilestones; ToMilestones = false; }

        public override void Render(Game g)
        {
            var c = g.C; bool sheet = Sheet, tall = Tall;
            float cell = !sheet ? 50 : tall ? 44 : 36; int fs = sheet ? 13 : 14, fsS = sheet ? 11 : 12;

            // Kỳ, lượt, vật quay đang có
            var head = Row(true); head.style.alignItems = Align.Center; head.style.marginBottom = 4;
            head.Add(Chip($"Kỳ {TuBaoTrai.PeriodName(g.TbtPeriodNow)}", GOLD, fs));
            head.Add(Chip($"Lượt tích lũy {Fmt.Num(g.TbtCount())}/{Fmt.Num(TuBaoTrai.MAX)}", Theme.TX1, fs));
            double htK = g.GoodsHave(TuBaoTrai.HUYEN_THACH, true), htF = g.GoodsHave(TuBaoTrai.HUYEN_THACH, false);
            double tkK = c.Mats[Shops.LOCK + ThuongHai.TKL], tkF = c.Mats[ThuongHai.TKL];
            head.Add(Chip($"Huyền Thạch {Fmt.Num(htK + htF)}" + (htF > 0 ? $" (khóa {Fmt.Num(htK)})" : ""), Theme.TX1, fs, ItemArt.Goods(TuBaoTrai.HUYEN_THACH, true)));
            head.Add(Chip($"Thiên Kiêu Lệnh {Fmt.Num(tkK + tkF)} (khóa {Fmt.Num(tkK)}, thường {Fmt.Num(tkF)})", Theme.TX1, fs, ItemArt.Goods(ThuongHai.TKL, true)));
            Body.Add(head);
            var dv = g.DvOpen(TuBaoTrai.DV)
                ? $"Danh vọng {DanhVong.FACTIONS[TuBaoTrai.DV].Name}: {Fmt.Num(g.DvPoints(TuBaoTrai.DV))} ({DanhVong.TierName(g.DvPoints(TuBaoTrai.DV))}). Mỗi lượt quay cộng {Fmt.Num(TuBaoTrai.FAME_FREE)} (Huyền Thạch), {Fmt.Num(TuBaoTrai.FAME_IB)} (Thiên Kiêu Lệnh)."
                : TuBaoTrai.SAY_DV_LOCKED;
            Body.Add(Wrap(Lbl(dv, fsS, g.DvOpen(TuBaoTrai.DV) ? Theme.TX3 : Theme.LORE)));

            // Đứng xa Chủ thương hội
            if (!g.NearThuongHoi())
            {
                var n = g.ThuongHoiNear(); var r = Row(true); r.style.alignItems = Align.Center; r.style.marginTop = 4;
                r.Add(Lbl("Đang đứng xa Chủ thương hội, lại gần mới quay được.", fs, Theme.NG));
                if (n != null) { string id = n.Id; r.Add(GearUi.BtnSub("Tới nơi", () => { Host.Close(); App.GoNpcAt(id); }, fsS)); }
                Body.Add(r);
            }

            // Ba nút quay
            var btns = Row(true); btns.style.marginTop = 6; btns.style.alignItems = Align.Center;
            btns.Add(SpinBtn(g, false, 1, $"Quay bằng Huyền Thạch ({Fmt.Num(TuBaoTrai.COST_FREE)} viên)", fs));
            btns.Add(SpinBtn(g, true, 1, $"Quay 1 lượt ({Fmt.Num(TuBaoTrai.COST_IB)} Thiên Kiêu Lệnh)", fs));
            btns.Add(SpinBtn(g, true, TuBaoTrai.MULTI, $"Quay {TuBaoTrai.MULTI} lượt ({Fmt.Num(TuBaoTrai.COST_IB * TuBaoTrai.MULTI)} Thiên Kiêu Lệnh)", fs));
            Body.Add(btns);
            Body.Add(Wrap(Lbl("Huyền Thạch quay bảng miễn phí, món ra khóa, không tính lượt. Thiên Kiêu Lệnh tính lượt tích lũy, lệnh khóa dùng trước và món ra cũng khóa.", fsS, Theme.TX3)));
            if (!string.IsNullOrEmpty(say)) { var l = Wrap(Lbl(say, fs, sayBad ? Theme.NG : Theme.OK)); if (sayBad) UseBold(l); l.style.marginTop = 4; Body.Add(l); }

            // Lưới món và mốc: hai cột ở máy tính, màn ngang; màn dọc một cột
            var grid = GridBlock(g, cell, fs, fsS); var mile = MileBlock(g, fs, fsS);
            var two = GearUi.El(); two.style.flexDirection = tall ? FlexDirection.Column : FlexDirection.Row; two.style.alignItems = Align.FlexStart; two.style.marginTop = 8;
            if (tall) { if (mileFirst) { two.Add(mile); two.Add(grid); } else { two.Add(grid); two.Add(mile); } mile.style.marginTop = mileFirst ? 0 : 10; if (mileFirst) grid.style.marginTop = 10; }
            else
            {
                grid.style.flexGrow = 1; grid.style.flexShrink = 1; grid.style.flexBasis = 0; grid.style.minWidth = 0; grid.style.marginRight = sheet ? 8 : 14;
                mile.style.width = sheet ? 250 : 330; mile.style.flexShrink = 0;
                two.Add(grid); two.Add(mile);
            }
            Body.Add(two);
        }

        static Label Wrap(Label l) { l.style.whiteSpace = WhiteSpace.Normal; return l; }

        /// <summary>Nhãn ô nhỏ nền tối (kỳ, lượt, số vật quay), có icon thì đặt bên trái</summary>
        static VisualElement Chip(string text, string col, int fs, Texture2D icon = null)
        {
            var r = Row(); r.style.alignItems = Align.Center; r.style.marginRight = 6; r.style.marginBottom = 4; r.style.paddingLeft = r.style.paddingRight = 8; r.style.paddingTop = r.style.paddingBottom = 3;
            r.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(r, Theme.Col(ROW_BD)); Radius(r, 2);
            if (icon != null) { var im = new Image { image = icon, scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; im.style.width = im.style.height = fs + 8; im.style.marginRight = 4; r.Add(im); }
            r.Add(Lbl(text, fs, col, true));
            return r;
        }

        /// <summary>Nút quay: bấm là quay; chưa quay được thì nút mờ, bấm báo lý do ở dòng kết quả</summary>
        Button SpinBtn(Game g, bool ib, int n, string text, int fs)
        {
            string why = g.TbtSpinWhy(ib);
            var b = GearUi.BtnMain(text, () =>
            {
                int done = g.TbtSpin(ib, n);
                if (done > 0) { say = g.TbtLastText; sayBad = false; viewIb = ib; } else { say = g.TbtSpinWhy(ib) ?? TuBaoTrai.SAY_MAX; sayBad = true; }
                Host.Refresh();
            }, fs);
            b.style.opacity = why == null ? 1f : 0.5f;
            return b;
        }

        /* ---------- Lưới món ---------- */

        /// <summary>Tên hiện của một dòng: tên món của game (món thay thế hiện đúng món sẽ nhận), bình thuốc giữ tên server</summary>
        static string RowName(TbtAward a) => a.Id != null ? ItemLooks.Goods(a.Id)?.Name ?? a.Name : a.Name;
        static Texture2D RowIcon(TbtAward a)
        {
            if (a.Id != null) return ItemArt.Goods(a.Id, true);
            var kv = a.Pot.Split(',')[0].Split(':'); return ItemArt.Pot(kv[0], int.Parse(kv[1]), true);
        }
        /// <summary>Phẩm chất của dòng bình thuốc theo cấp bình (Economy.PotQ)</summary>
        static int PotQ(TbtAward a) { var kv = a.Pot.Split(',')[0].Split(':'); return Economy.PotQ(kv[0], int.Parse(kv[1])); }
        static string Pct(double p) => (p * 100).ToString(p < 0.001 ? "0.###" : "0.##", CultureInfo.InvariantCulture).Replace('.', ',') + "%";

        VisualElement GridBlock(Game g, float s, int fs, int fsS)
        {
            var box = GearUi.El(); box.style.backgroundColor = Theme.Col("#0a1418"); GearUi.Bd(box, Theme.Col("#22343b")); Radius(box, 2);
            box.style.paddingLeft = box.style.paddingRight = 10; box.style.paddingTop = 8; box.style.paddingBottom = 6;
            var h = Row(true); h.style.alignItems = Align.Center; h.style.marginBottom = 4;
            h.Add(Lbl("Món có thể ra", fs + 1, GOLD, true));
            var tabs = Row(); tabs.style.marginLeft = 10;
            tabs.Add(GearUi.Tab("Bảng Thiên Kiêu Lệnh", viewIb, () => { viewIb = true; Host.Refresh(); }));
            tabs.Add(GearUi.Tab("Bảng Huyền Thạch", !viewIb, () => { viewIb = false; Host.Refresh(); }));
            h.Add(tabs); box.Add(h);

            var t = g.TbtTable; double sum = 0; foreach (var a in t) sum += a.W(viewIb);
            var won = new Dictionary<int, int>(); foreach (var r in g.TbtLastRows) won[r] = won.TryGetValue(r, out var k) ? k + 1 : 1;
            var cells = Row(true); cells.style.alignItems = Align.FlexStart;
            for (int i = 0; i < t.Length; i++)
            {
                var a = t[i]; int q = a.Id != null ? ItemLooks.Goods(a.Id)?.Quality ?? 1 : PotQ(a); bool hit = won.TryGetValue(i, out int times);
                double w = a.W(viewIb); bool can = w > 0;
                var ce = GiftUi.MakeCell(RowIcon(a), null, a.N > 1 ? GiftUi.Short(a.N) : "", RowName(a), hit ? Theme.BON : Theme.QHex(q), hit ? Theme.Col(Theme.BON, 0.55f) : (Color?)null, hit ? 2 : q >= 3 ? 2 : 1, s, fsS, fsS, 1);
                ce.Cap.style.display = DisplayStyle.None; ce.Root.style.marginBottom = 6; ce.Root.style.opacity = can ? 1f : 0.3f;
                ce.Frame.style.backgroundColor = Theme.Mix("#0d171b", hit ? Theme.BON : Theme.QHex(q), hit ? 0.3f : 0.15f);
                if (hit)
                {
                    var badge = Lbl("×" + times, fsS, "#1a1206", true); Abs(badge, -2, -2); badge.style.paddingLeft = badge.style.paddingRight = 3;
                    badge.style.backgroundColor = Theme.Col(Theme.BON); Radius(badge, 2); ce.Frame.Add(badge);
                }
                // Chạm ô (điện thoại không có tooltip): dòng kết quả hiện tên, số lượng, khóa và tỉ lệ ở bảng đang xem
                string info = $"{RowName(a)} ×{Fmt.Num(a.N)}{(a.Bind(viewIb) ? " (khóa)" : "")}: " + (can ? $"tỉ lệ {Pct(w / sum)} ở bảng {(viewIb ? "Thiên Kiêu Lệnh" : "Huyền Thạch")}" : $"không ra ở bảng {(viewIb ? "Thiên Kiêu Lệnh" : "Huyền Thạch")}")
                    + (can && a.Timing(viewIb) > 0 ? $", chỉ ra sau {Fmt.Num(a.Timing(viewIb))} lượt kể từ lần một món hiếm ra" : "")
                    + (can && a.Limit(viewIb) > 0 ? $", tối đa {Fmt.Num(a.Limit(viewIb))} lần mỗi kỳ (đã ra {Fmt.Num(g.TbtLimitN(viewIb, i))})" : "") + ".";
                var f = ce.Frame; f.pickingMode = PickingMode.Position; f.tooltip = info;
                f.AddManipulator(new Clickable(() => { say = info; sayBad = false; Host.Refresh(); }));
                cells.Add(ce.Root);
            }
            box.Add(cells);
            box.Add(Wrap(Lbl("Viền vàng là món vừa ra ở lần quay gần nhất. Ô mờ là món không ra ở bảng đang xem. Chạm ô để xem tỉ lệ.", fsS, Theme.TX4)));
            return box;
        }

        /* ---------- Mốc tích lũy ---------- */

        VisualElement MileBlock(Game g, int fs, int fsS)
        {
            var box = GearUi.El(); box.style.backgroundColor = Theme.Col("#0a1418"); GearUi.Bd(box, Theme.Col("#22343b")); Radius(box, 2);
            box.style.paddingLeft = box.style.paddingRight = 10; box.style.paddingTop = 8; box.style.paddingBottom = 6;
            box.Add(Lbl("Thưởng tích lũy", fs + 1, GOLD, true));
            box.Add(Wrap(Lbl(TuBaoTrai.SAY_ACCUM + ". " + string.Format(TuBaoTrai.SAY_SPIN_NUM, Fmt.Num(g.TbtCount())) + ".", fsS, Theme.TX3)));
            double n = g.TbtCount();
            for (int i = 0; i < TuBaoTrai.MILESTONES.Length; i++)
            {
                var ms = TuBaoTrai.MILESTONES[i]; int k = i;
                var r = Row(); r.style.alignItems = Align.Center; r.style.paddingTop = r.style.paddingBottom = 4; r.style.borderTopWidth = 1; r.style.borderTopColor = Theme.Col(ROW_BD);
                var ic = new Image { image = MileIcon(ms), scaleMode = ScaleMode.ScaleToFit, pickingMode = PickingMode.Ignore }; ic.style.width = ic.style.height = fs + 18; ic.style.marginRight = 6; ic.style.flexShrink = 0; r.Add(ic);
                var col = GearUi.El(); col.style.flexGrow = 1; col.style.flexShrink = 1; col.style.minWidth = 0;
                col.Add(Lbl($"{Fmt.Num(ms.At)} lượt", fs, n >= ms.At ? GOLD : Theme.TX2, true));
                col.Add(Wrap(Lbl(ms.Name, fsS, Theme.TX3)));
                r.Add(col);
                if (g.TbtClaimed(i)) r.Add(Lbl("Đã nhận", fs, Theme.OK, true));
                else if (n >= ms.At)
                {
                    string why = g.TbtClaimWhy(i);
                    var b = GearUi.BtnMain("Nhận", () => { if (g.TbtClaim(k)) { say = $"Nhận thưởng mốc {Fmt.Num(ms.At)} lượt: {ms.Name}."; sayBad = false; } else { say = g.TbtClaimWhy(k); sayBad = true; } Host.Refresh(); }, fs);
                    b.style.flexShrink = 0; b.style.opacity = why == null ? 1f : 0.5f; r.Add(b);
                }
                else r.Add(Lbl("Chưa đạt", fs, Theme.TX4));
                box.Add(r);
            }
            return box;
        }

        static Texture2D MileIcon(TbtMilestone ms)
        {
            if (ms.Id != null) return ItemArt.Goods(ms.Id, true);
            if (ms.Pearl > 0) return ItemArt.Goods(ThuongHai.Unid(ms.Pearl, false), true);
            return ItemArt.Goods(KimXa.BAG, true);
        }
    }
}
