using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Màn Linh súc viên (tieu-the-gioi-2.md mục 8, mẫu 8): thẻ Chuồng (các con đang nuôi và chỗ trống, con đang chọn, sản vật đang rơi,
    /// Nhặt, Bán con, máng ăn, Đổ đầy, mua con non ở chỗ trống) và thẻ Máng (máng, khẩu phần, con đói, Linh Phì). Lệnh giữ như bảng cũ:
    /// TlCollect, TlFillTrough, TlBuyBeast, TlSellBeast.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Tranh một con nuôi: con non khung 1, đã lớn khung 0</summary>
        static string BeastArt(TlBeast b) { var bd = TL.Beast(b.Kind); return $"thu_{b.Kind}_{(bd != null && b.Age < bd.Grow ? 1 : 0)}"; }

        void ManSuc(Game g, TlState t)
        {
            mTitle = "Linh súc viên";
            var tb = ManTabs(("chuong", "thu_bach_loc_0", "Chuồng", null), ("mang", "mang_1", "Máng", null), TheNang(g, "suc"));
            ManCanh("trong_linh_suc_vien");
            double goods = t.Dung; foreach (var b in t.Beasts) goods += b.Ready;
            // Hai con đầu đứng trong cảnh, có bóng
            for (int i = 0; i < t.Beasts.Count && i < 2; i++)
            {
                float cx = i == 0 ? 205 : 436, w = i == 0 ? 150 : 190, h = i == 0 ? 160 : 220, y = i == 0 ? 395 : 345;
                var sh = P(new VisualElement { pickingMode = PickingMode.Ignore }, cx - w * 0.33f, y + h - 12, w * 0.66f, 24); Ui.Radius(sh, w * 0.33f); sh.style.backgroundColor = C("#3a2418", 0.3f);
                P(Hinh(BeastArt(t.Beasts[i]), w, h), cx - w / 2, y);
            }
            ManNhanCanh(null, $"{t.Beasts.Count} con, {Fmt.Num(goods)} món chờ nhặt");
            if (tb == "nang") { ManNangCap(g, t, "suc"); return; }
            if (tb == "mang") { SucMang(g, t); return; }
            SucChuong(g, t, goods);
        }

        void SucChuong(Game g, TlState t, double goods)
        {
            var lv = TL.Realm(t.Lvl); int slots = Math.Max(lv.Beasts, t.Beasts.Count), cells = slots + 0;
            bool two = cells > 8; float cw = two ? 80 : 94, ch = two ? 96 : 112, img = two ? 58 : 72;
            if (selBeast != -2 && t.Beasts.Find(x => x.Id == selBeast) == null) selBeast = t.Beasts.Count > 0 ? t.Beasts[0].Id : -2;
            var row = B(Luoi(842, 12), 30, 22);
            for (int i = 0; i < slots; i++)
            {
                if (i < t.Beasts.Count)
                {
                    var b = t.Beasts[i]; var bd = TL.Beast(b.Kind); bool young = b.Age < bd.Grow; var id = b.Id;
                    var o = O(null, null, selBeast == id, false, b.Hungry > 0, cw, ch); o.style.justifyContent = Justify.FlexStart; o.style.paddingTop = 6;
                    o.Add(Hinh(BeastArt(b), img, img * 0.94f));
                    var bar = Thanh(young ? b.Age / bd.Grow : b.Ready / TL.READY_MAX, young ? "#ef9a50" : "#8cc460", null, 14); bar.style.width = cw - 22; bar.style.marginTop = 3; Ui.Border(bar, VIEN, 1, 2); o.Add(bar);
                    o.RegisterCallback<ClickEvent>(_ => MPick(() => selBeast = id));
                    HangAdd(row, o, 12);
                }
                else
                {
                    var o = O(null, null, selBeast == -2, true, false, cw, ch); var pl = Chu("+", 40); o.Add(pl);
                    o.style.opacity = selBeast == -2 ? 1 : 0.6f;
                    o.RegisterCallback<ClickEvent>(_ => MPick(() => selBeast = -2));
                    HangAdd(row, o, 12);
                }
            }
            float y0 = two ? 236 : 158, bh = two ? 200 : 242;
            var box = B(Hop(), 28, y0, 842, bh);
            var sb = t.Beasts.Find(x => x.Id == selBeast);
            if (sb != null)
            {
                var bd = TL.Beast(sb.Kind); bool young = sb.Age < bd.Grow; float k = bh / 242f;
                box.Add(At(Hinh(BeastArt(sb), 190 * k, 206 * k), 20, 18 * k));
                box.Add(At(Ten(bd.Name), 234, 10));
                box.Add(At(X(young ? $"Còn non · {Fmt.Num(sb.Age)} ngày tuổi, {Fmt.Num(bd.Grow - sb.Age)} ngày nữa lớn" : $"Đã lớn · {Fmt.Num(sb.Age)} ngày tuổi"), 234, 60));
                if (sb.Hungry > 0) box.Add(At(X($"Đói {Fmt.Num(sb.Hungry)} ngày, đói quá {TL.HUNGER_LEAVE} ngày là bỏ chuồng", DO), 234, 60 + 36 * k));
                else
                {
                    box.Add(At(X(young ? "Đang lớn" : "Sản vật chờ"), 234, 60 + 44 * k));
                    box.Add(At(Thanh(young ? sb.Age / bd.Grow : sb.Ready / TL.READY_MAX, young ? "#ef9a50" : "#8cc460", young ? $"{Fmt.Num(sb.Age)}/{bd.Grow} ngày" : $"{Fmt.Num(sb.Ready)}/{TL.READY_MAX}"), 354, 62 + 44 * k, 450));
                }
                box.Add(At(X("Cho ra"), 234, bh - 84));
                var cr = Hang(12); HangAdd(cr, O(TtgArt.Tex("sv_" + bd.Good), null, false, false, false, 70, 70, 52)); if (bd.Hide != null) HangAdd(cr, O(TtgArt.Tex("sv_" + bd.Hide), null, false, false, false, 70, 70, 52));
                box.Add(At(cr, 334, bh - 96));
                box.Add(At(X($"Mỗi {bd.Every} ngày ăn no ra một {TL.Good(bd.Good)?.Name}", CHU_LD, true), 520, bh - 84, 300));
            }
            else
            {
                box.Add(At(Chu("Mua con non", 30), 24, 10));
                int i = 0;
                foreach (var bd in TL.BEASTS)
                {
                    var kk = bd.Id; var why = g.TlBuyBeastWhy(kk); float x = 24 + i * 404; i++;
                    box.Add(At(Hinh($"thu_{bd.Id}_1", 110, 110), x, 56));
                    box.Add(At(Chu(bd.Name, 26), x + 120, 56)); box.Add(At(X($"{Fmt.Num(bd.Price)} nguyên khí"), x + 120, 92));
                    box.Add(At(X($"Lớn sau {bd.Grow} ngày", CHU_LD), x + 120, 124));
                    box.Add(At(Loc("nut_tui", "Mua", why == null, () => { if (why != null) MSay(why); else MDo(() => g.TlBuyBeast(kk), $"Đã mua {bd.Name}."); }, null, 44), x + 250, 140));
                }
            }
            // Sản vật đang rơi trong chuồng: gộp theo loại, cộng Linh Phì
            float y1 = y0 + bh + 24;
            B(H("Đang rơi trong chuồng"), 30, y1);
            var gr = B(Hang(12), 30, y1 + 38); var sum = new Dictionary<string, double>();
            foreach (var b in t.Beasts) { if (b.Ready <= 0) continue; var gd = TL.Beast(b.Kind).Good; sum.TryGetValue(gd, out double v); sum[gd] = v + b.Ready; }
            foreach (var kv in sum) HangAdd(gr, O(TtgArt.Tex("sv_" + kv.Key), Fmt.Num(kv.Value)));
            if (t.Dung >= 1) HangAdd(gr, O(TtgArt.Tex("sv_linh_phi"), Fmt.Num(Math.Floor(t.Dung))));
            if (gr.childCount == 0) gr.Add(X("Chưa có gì rơi."));
            B(Nut("sv_ke_noan", "Nhặt", () => MDo(() => g.TlCollect(), "Đã nhặt về kho."), MSay, goods > 0, goods > 0 ? null : "Chưa có gì để nhặt."), 626, y1 + 22);
            if (sb != null) B(MConfirm("ban" + sb.Id, "nut_ban", "Bán con", $"Bấm lần nữa: bán {TL.Beast(sb.Kind).Name} được {Fmt.Num(g.TlBeastPrice(sb))} nguyên khí", () => g.TlSellBeast(sb.Id)), 752, y1 + 22);
            // Máng ăn
            if (!two) SucMangDong(g, t, 586);
        }

        /// <summary>Dòng máng ăn: tranh máng, thanh còn đủ mấy ngày, khẩu phần mỗi ngày, Đổ đầy</summary>
        void SucMangDong(Game g, TlState t, float y)
        {
            double eat = g.TlEatPerDay(); int days = eat > 0 ? (int)Math.Floor(t.Trough / eat) : 99;
            B(H("Máng ăn"), 30, y);
            B(Hinh(t.Trough > 0 ? "mang_1" : "mang_0", 130, 100), 30, y + 36);
            B(Thanh(t.Trough / TL.TROUGH_MAX, t.Trough < eat ? O_SAU : CHON, eat > 0 ? $"Còn đủ {days} ngày" : $"{Fmt.Num(t.Trough)}/{Fmt.Num(TL.TROUGH_MAX)} khẩu phần"), 180, y + 54, 400);
            B(X($"{Fmt.Num(t.Trough)}/{Fmt.Num(TL.TROUGH_MAX)} khẩu phần, mỗi ngày ăn {Fmt.Num(eat)}", t.Trough < eat ? DO : CHU_X), 180, y + 92);
            B(Nut("mang_1", "Đổ đầy", () => MDo(() => g.TlFillTrough(), "Đã đổ máng."), MSay, t.Trough < TL.TROUGH_MAX, t.Trough >= TL.TROUGH_MAX ? "Máng đã đầy." : null), 752, y + 24);
        }

        /* ---------------- Máng (chưa có mẫu riêng) ---------------- */

        void SucMang(Game g, TlState t)
        {
            B(Ten("Máng ăn"), 30, 18);
            B(Ld($"Linh súc ăn {TL.Crop(TL.FOOD)?.Name} trong máng, máng chứa tối đa {Fmt.Num(TL.TROUGH_MAX)} khẩu phần. Đổ đầy lấy {TL.Crop(TL.FOOD)?.Name} trong kho, bậc thấp trước. Linh thú chăn nuôi tự đổ máng, nhặt sản vật về kho."), 30, 66, 842);
            SucMangDong(g, t, 170);
            B(H("Từng con"), 30, 330);
            var box = MScroll("mang", 30, 368, 850, 260); var grid = Luoi(840, 12);
            foreach (var b in t.Beasts)
            {
                var bd = TL.Beast(b.Kind);
                var c = Hop(false, b.Hungry > 0); c.style.width = 412; c.style.height = 80;
                c.Add(At(Hinh(BeastArt(b), 64, 64), 8, 8)); c.Add(At(Chu(bd.Name, 23), 84, 4));
                c.Add(At(X(b.Hungry > 0 ? $"Đói {Fmt.Num(b.Hungry)} ngày" : $"Ăn {bd.Eat} khẩu phần mỗi ngày", b.Hungry > 0 ? DO : CHU_X), 84, 38));
                HangAdd(grid, c, 12);
            }
            if (t.Beasts.Count == 0) grid.Add(X("Chưa nuôi con nào."));
            box.Add(grid);
            B(X($"Linh Phì chờ nhặt: {Fmt.Num(Math.Floor(t.Dung))}/{TL.DUNG_MAX}"), 30, 650);
            double goods = t.Dung; foreach (var b in t.Beasts) goods += b.Ready;
            B(Nut("sv_ke_noan", "Nhặt", () => MDo(() => g.TlCollect(), "Đã nhặt về kho."), MSay, false, goods > 0 ? null : "Chưa có gì để nhặt."), 626, 628);
        }
    }
}
