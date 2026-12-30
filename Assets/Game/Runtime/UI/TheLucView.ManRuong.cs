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
    /// Màn Linh điền (tieu-the-gioi-2.md mục 7, mục 8, mẫu 7): thẻ Cả ruộng (đếm ô theo trạng thái, 10 luống mỗi luống 6 ô, luống đang chọn,
    /// linh thú trồng trọt, Bón hết, Thu hết), Một ô (nội dung bảng ô ruộng cũ đặt vào khuôn mới), Nâng cấp (chờ luật cấp tòa). Ô thứ i của
    /// t.Plots nằm ở luống i ÷ 6; chỉ hiện luống khóa kế tiếp, luống xa hơn không hiện. Tranh bên trái (ô chia theo luống, cây, kéo hạt gieo)
    /// dựng ở TheLucView.ManRuongVe.cs.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Luống đang chọn ở thẻ Cả ruộng (−1 là tự chọn luống có ô chín, ô sâu đầu tiên)</summary>
        int selLuong = -1;
        const int LUONG = 6, LUONG_MAX = 10;
        /// <summary>Màu ô nhỏ trong thẻ luống: trống, chín, đang lớn, sâu, chưa mở (mẫu 7)</summary>
        const string O_TRONG = GIAY, O_CHIN = CHON, O_LON = "#8fc95f", O_SAU = "#e5533c", O_KHOA = "#cbbd9d";

        void ManRuong(Game g, TlState t)
        {
            mTitle = "Linh điền";
            var tb = ManTabs(("ca", "o_ruong", "Cả ruộng", null), ("mot", "cay_huyet_sam_2", "Một ô", t.Plots.Count == 0 ? "Chưa có ô ruộng." : null), TheNang(g, "ruong"));
            if (tb == "nang") { ManNangCap(g, t, "ruong"); return; }
            if (tb == "mot") RuongMot(g, t); else RuongCa(g, t);
            // Tranh dựng sau bảng (luống, ô đang chọn đã tính xong): ô ruộng chia theo luống, cây, kéo hạt (TheLucView.ManRuongVe.cs); nhãn đáy đặt cuối để nằm trên lưới ô
            RuongCanh(g, t, tb);
            int ri = TL.RealmIdx(t.Lvl); var nx = ri + 1 < TL.REALMS.Length ? TL.REALMS[ri + 1] : null;
            ManNhanCanh(null, $"{t.Plots.Count} ô đã mở" + (nx != null && nx.Plots > t.Plots.Count ? $", cảnh {nx.Name} thêm {nx.Plots - t.Plots.Count} ô" : ""));
        }

        /// <summary>Tranh của một ô: trống là o_ruong, mới gieo là mầm, đang lớn _1, chín _2</summary>
        static string PlotArt(TlPlot p)
        {
            var c = TL.Crop(p.Crop); if (c == null || p.State == "empty") return "o_ruong";
            if (p.State == "ripe") return $"cay_{c.Id}_2";
            return p.Age < c.Ripe / 3.0 ? "cay_mam" : $"cay_{c.Id}_1";
        }
        /// <summary>Chữ trạng thái ngắn của một ô: Chín, Có sâu, còn n ngày, Trống</summary>
        static string PlotShort(TlPlot p)
        {
            var c = TL.Crop(p.Crop);
            return p.State == "ripe" ? "Chín" : p.State == "sick" ? "Có sâu" : c != null && p.State == "grow" ? $"{Fmt.Num(Math.Max(0, c.Ripe - p.Age))} ngày" : "Trống";
        }

        void RuongCa(Game g, TlState t)
        {
            int ripe = 0, grow = 0, sick = 0, empty = 0;
            foreach (var p in t.Plots) { if (p.State == "ripe") ripe++; else if (p.State == "sick") sick++; else if (p.State == "grow") grow++; else empty++; }
            var cr = B(Hang(12), 30, 18);
            HangAdd(cr, Loc("duoc_huyet_sam", $"Chín {ripe}", false, null, CHON)); HangAdd(cr, Loc("cay_mam", $"Đang lớn {grow}", false, null, "#a8d37c"));
            HangAdd(cr, Loc("sau_benh", $"Có sâu {sick}", false, null, "#ef9a86")); HangAdd(cr, Loc("o_ruong", $"Trống {empty}", false, null, "#e6d3ab"));
            int open = (t.Plots.Count + LUONG - 1) / LUONG, shown = Math.Min(LUONG_MAX, open + (t.Plots.Count % LUONG == 0 ? 1 : 0));
            if (shown < 1) shown = 1;
            // Luống đang chọn: theo ô đang chọn, không thì luống đầu có ô chín hay sâu, không thì luống 1
            if (selLuong < 0 || selLuong >= open)
            {
                int si = t.Plots.FindIndex(p => p.Id == selPlot); if (si < 0) si = t.Plots.FindIndex(p => p.State == "sick"); if (si < 0) si = t.Plots.FindIndex(p => p.State == "ripe");
                selLuong = Math.Max(0, si) / LUONG;
            }
            for (int i = 0; i < shown; i++)
            {
                int li = i; bool lOpen = i < open; var box = B(Hop(i == selLuong && lOpen), 28 + (i % 5) * 170, 84 + (i / 5) * 176, 160, 166); box.pickingMode = PickingMode.Position;
                if (!lOpen) box.style.opacity = 0.6f;
                var ln = Chu($"Luống {i + 1}", 21, CHU_H); ln.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(ln, 0, 4, 154));
                string art = "o_ruong"; int rp = 0; string crop = null;
                for (int u = 0; u < LUONG; u++) { int k = i * LUONG + u; if (k >= t.Plots.Count) break; var p = t.Plots[k]; if (p.Crop != null && crop == null) crop = p.Crop; if (p.State == "ripe") rp++; }
                if (crop != null) art = $"cay_{crop}_{(rp > 0 ? 2 : 1)}";
                var ic = At(Hinh(art, 80, 76), 37, 34); if (!lOpen) ic.style.opacity = 0.5f; box.Add(ic);
                var dots = At(new VisualElement { pickingMode = PickingMode.Ignore }, 31, 114, 96); dots.style.flexDirection = FlexDirection.Row; dots.style.flexWrap = Wrap.Wrap; box.Add(dots);
                for (int u = 0; u < LUONG; u++)
                {
                    int k = i * LUONG + u; var p = k < t.Plots.Count ? t.Plots[k] : null;
                    var d = new VisualElement { pickingMode = PickingMode.Ignore }; d.style.width = 26; d.style.height = 16; d.style.marginRight = u % 3 < 2 ? 7 : 0; d.style.marginBottom = 5;
                    d.style.backgroundColor = C(p == null ? O_KHOA : p.State == "ripe" ? O_CHIN : p.State == "sick" ? O_SAU : p.State == "grow" ? O_LON : O_TRONG);
                    Ui.Border(d, VIEN, 1, 2); Ui.Radius(d, 5); dots.Add(d);
                }
                box.RegisterCallback<ClickEvent>(_ => { if (!lOpen) { MSay(RuongKhoaWhy(t)); return; } if (selLuong != li) MPick(() => selLuong = li); });
            }
            // Luống đang chọn: 6 ô, chạm ô đã mở thì sang thẻ Một ô
            B(Hop(), 28, 440, 840, 150);
            string cn = null; for (int u = 0; u < LUONG; u++) { int k = selLuong * LUONG + u; if (k < t.Plots.Count && TL.Crop(t.Plots[k].Crop) is TlCropDef cd) { cn = cn == null || cn == cd.Name ? cd.Name : "nhiều loại cây"; } }
            B(Chu($"Luống {selLuong + 1}" + (cn != null ? $" · {cn}" : ""), 21, CHU_H), 44, 446);
            for (int u = 0; u < LUONG; u++)
            {
                int k = selLuong * LUONG + u; var p = k < t.Plots.Count ? t.Plots[k] : null;
                var o = O(null, null, false, false, p?.State == "sick", 126, 102); o.style.justifyContent = Justify.FlexStart; o.style.paddingTop = 4;
                if (p == null) { o.style.backgroundColor = C("#cfdcb4"); Ui.Border(o, "#9db57c", 1, 3); }
                else if (p.State == "ripe") { o.style.backgroundColor = C(NEN_CHON); Ui.Border(o, "#d19a2c", 1, 3); }
                else if (p.State == "sick") o.style.backgroundColor = C(NEN_THIEU);
                else o.style.backgroundColor = C(GIAY);
                var pi = Hinh(p != null ? PlotArt(p) : "o_ruong", 64, 64); if (p == null) pi.style.opacity = 0.5f; o.Add(pi);
                var lb = Chu(p != null ? PlotShort(p) : "Chưa mở", 19); lb.style.unityTextAlign = TextAnchor.MiddleCenter; o.Add(lb);
                if (p != null) { var id = p.Id; o.RegisterCallback<ClickEvent>(_ => MPick(() => { selPlot = id; mTab = "mot"; })); }
                else o.RegisterCallback<ClickEvent>(_ => MSay(RuongKhoaWhy(t)));
                B(o, 44 + u * 136, 478);
            }
            // Linh thú trồng trọt và luống mỗi con chăm
            B(Hop(), 28, 604, 576, 142);
            var farm = new List<(TlDisciple d, List<int> ls)>();
            for (int i = 0; i < t.Plots.Count; i++)
            {
                var d = g.TlFarmerOf(i); if (d == null) continue; int li = i / LUONG;
                var e = farm.Find(x => x.d == d); if (e.d == null) { e = (d, new List<int>()); farm.Add(e); }
                if (!e.ls.Contains(li)) e.ls.Add(li);
            }
            if (farm.Count == 0) B(X("Chưa có linh thú trồng trọt. Giao việc Trồng trọt ở Tổ Linh Thú; ô không ai chăm vẫn lớn.", CHU_X, true), 48, 624, 540);
            for (int i = 0; i < farm.Count && i < 3; i++)
            {
                var (d, ls) = farm[i];
                B(Hinh($"linhthu_{d.Kind ?? TL.KindOf(d.Id)}", 62, 84), 36 + i * 190, 632);
                string r = ls.Count == 1 ? $"{ls[0] + 1}" : ls[ls.Count - 1] - ls[0] == ls.Count - 1 ? $"{ls[0] + 1} đến {ls[ls.Count - 1] + 1}" : string.Join(", ", ls.ConvertAll(x => (x + 1).ToString()));
                B(Chu($"{d.Name}\nluống\n{r}", 21, CHU_X, true), 100 + i * 190, 620, 126);
            }
            if (farm.Count > 3) B(X($"+{farm.Count - 3}"), 560, 700);
            double fert = g.TlCount(TL.GoodKey(TL.FERT)); int canFert = 0;
            foreach (var p in t.Plots) if ((p.State == "grow" || p.State == "ripe") && p.Fert <= 0) canFert++;
            B(Nut("sv_linh_phi", "Bón hết", () => RuongBonHet(g), MSay, false, canFert == 0 ? "Không có ô nào cần bón." : fert < 1 ? "Kho hết Linh Phì." : null), 626, 612);
            B(Nut("nut_thu", "Thu hết", () => { int n = g.TlHarvestAll(); MSay(n > 0 ? $"Đã thu {n} ô." : "Chưa có ô nào chín."); mRev = -1; }, MSay, ripe > 0, ripe > 0 ? null : "Chưa có ô nào chín."), 752, 612);
        }

        /// <summary>Lý do luống chưa mở: cảnh kế có thêm ô thì nói cảnh đó</summary>
        static string RuongKhoaWhy(TlState t)
        {
            int ri = TL.RealmIdx(t.Lvl);
            for (int k = ri + 1; k < TL.REALMS.Length; k++) if (TL.REALMS[k].Plots > t.Plots.Count) return $"Luống này mở khi Lõi tới cảnh {TL.REALMS[k].Name}.";
            return "Luống này chưa mở.";
        }

        /// <summary>Bón hết: bón Linh Phì lần lượt từng ô đang lớn, đã chín chưa bón (như chạm Bón từng ô), tới khi hết Linh Phì</summary>
        void RuongBonHet(Game g)
        {
            var t = g.TL; int n = 0; string why = null;
            foreach (var p in t.Plots)
            {
                if (!(p.State == "grow" || p.State == "ripe") || p.Fert > 0) continue;
                why = g.TlFertilize(p.Id); if (why != null) break; n++;
            }
            MSay(n > 0 ? $"Đã bón {n} ô: {TL.FERT_DAYS} ngày tới cây lớn gấp đôi." : why ?? "Không có ô nào cần bón."); mRev = -1;
        }

        /* ---------------- Một ô (chưa có mẫu: nội dung bảng ô ruộng cũ) ---------------- */

        void RuongMot(Game g, TlState t)
        {
            var p = t.Plots.Find(x => x.Id == selPlot) ?? t.Plots[0]; selPlot = p.Id;
            int idx = t.Plots.IndexOf(p); var c = TL.Crop(p.Crop); var id = p.Id; selLuong = idx / LUONG;
            B(Hop(p.State == "ripe", p.State == "sick"), 28, 12, 116, 116); B(Hinh(PlotArt(p), 96, 96), 38, 22);
            var hr = B(Hang(14), 160, 10); hr.style.alignItems = Align.FlexEnd;
            HangAdd(hr, Chu(c == null ? $"Ô {idx + 1} · trống" : c.Name, 34), 14);
            if (c != null) { var l = X($"Ô {idx + 1}" + (c.Alt != null ? $" · {c.Alt}" : "")); l.style.marginBottom = 4; hr.Add(l); }
            if (c == null) B(X("Chạm một hạt để xem, bấm Gieo hạt để gieo ô này; hết hạt thì mua bằng nguyên khí.", CHU_X, true), 160, 58, 700);
            else
            {
                int gr = TL.GradeOf(p.Age, c.Ripe);
                string st = p.State == "ripe" ? "Đã chín" : p.State == "sick" ? $"Sâu bệnh {Fmt.Num(p.Sick)}/{TL.PEST_DIE} ngày" : $"Còn {Fmt.Num(Math.Max(0, c.Ripe - p.Age))} ngày";
                var r1 = B(Hang(10), 160, 58); HangAdd(r1, X(st, p.State == "sick" ? DO : XANH), 10); HangAdd(r1, X("· " + TL.GRADES[gr].Name), 10);
                if (p.Fert > 0) HangAdd(r1, X($"· Linh Phì còn {Fmt.Num(p.Fert)} ngày", XANH), 10);
                if (p.Stolen) HangAdd(r1, X("· đã bị trộm một nửa", DO), 10);
                if (gr + 1 < TL.GRADES.Length) B(X($"{Fmt.Num(Math.Max(0, Math.Ceiling(TL.GRADES[gr + 1].From * c.Ripe - p.Age)))} ngày nữa lên {TL.GRADES[gr + 1].Name}"), 160, 90);
            }
            // Gieo hay gieo lại: chạm hạt chỉ chọn để đọc, bấm nút mới làm (chủ dự án 25/12/2026); giữ hạt rồi kéo qua các ô trống trên tranh
            // thì gieo từng ô (chủ dự án 30/12/2026, TheLucView.ManRuongVe.cs). Ô hạt dùng tranh túi hạt hat_<cây>
            if (sowPlot != id || TL.Crop(sowSel) == null) { sowPlot = id; sowSel = p.OrderCrop ?? p.Crop ?? TL.CROPS[0].Id; }
            B(H(p.State == "empty" ? "Gieo" : "Gieo lại"), 30, 142);
            B(Chu("Giữ hạt rồi kéo qua các ô trống trên tranh để gieo", 19, CHU_LD), 150, 147);
            var sr = B(Hang(10), 30, 178);
            foreach (var cd in TL.CROPS)
            {
                var cid = cd.Id; bool open = cd.MinLvl <= t.Lvl; double seeds = g.TlCount(TL.SeedKey(cid));
                var cell = O(TtgArt.Tex("hat_" + cid), open ? Fmt.Num(seeds) : null, sowSel == cid, !open, false, 80, 80, 58);
                KeoDat(cell, g, cid, () => MPick(() => sowSel = cid)); HangAdd(sr, cell, 14);
            }
            var sc = TL.Crop(sowSel); bool sOpen = sc.MinLvl <= t.Lvl; double sN = g.TlCount(TL.SeedKey(sc.Id));
            string sLock = sOpen ? null : $"{sc.Name} mở khi Lõi tới {TL.CoreName(sc.MinLvl)}.";
            var sh = B(Hang(10), 30, 272); sh.style.alignItems = Align.FlexEnd; HangAdd(sh, Chu(sc.Name, 24), 10); if (sc.Alt != null) sh.Add(X(sc.Alt));
            var si = B(new VisualElement { pickingMode = PickingMode.Ignore }, 30, 306, 640);
            si.Add(Chu($"Chín sau {Fmt.Num(sc.Ripe)} ngày, mỗi lần thu được {Fmt.Num(sc.Yield)} cây. " +
                (sLock ?? (sN >= 1 ? $"Còn {Fmt.Num(sN)} hạt trong kho." : $"Hết hạt, gieo thì mua một hạt giá {Fmt.Num(sc.Seed)} nguyên khí.")), 20, sLock != null ? DO : CHU_X, true));
            if (p.State != "empty" && TL.Crop(p.OrderCrop) is TlCropDef oc) si.Add(Chu($"Linh thú đang hẹn gieo lại {oc.Name}.", 19, CHU_LD));
            if (p.State == "empty")
                B(Loc("nut_gieo", "Gieo hạt", true, () => { if (sLock != null) MSay(sLock); else MDo(() => g.TlSow(id, sc.Id), $"Đã gieo {sc.Name}."); }), 700, 284);
            else
            {
                string ow = sLock ?? (p.OrderCrop == sc.Id ? $"Đã hẹn gieo lại {sc.Name}." : null);
                B(Loc("nut_gieo", "Gieo lại", ow == null, () => { if (ow != null) MSay(ow); else MDo(() => g.TlSetOrder(id, sc.Id, (int)p.OrderGrade), $"Linh thú sẽ gieo lại {sc.Name}."); }), 700, 284);
            }
            // Bậc chờ: chạm ô chỉ chọn để đọc, bấm Hẹn thu mới đặt lệnh (chủ dự án 25/12/2026)
            if (gradePlot != id || gradeSel < 0 || gradeSel >= TL.GRADES.Length) { gradePlot = id; gradeSel = (int)p.OrderGrade; }
            B(H("Đợi tới bậc"), 30, 392);
            var gr2 = B(Hang(10), 30, 428); string ord = p.OrderCrop ?? p.Crop ?? "thanh_linh_thao";
            for (int k = 0; k < TL.GRADES.Length; k++)
            {
                int kk = k; var cell = O(TtgArt.Tex("duoc_" + ord), new[] { "I", "II", "III", "IV" }[k], gradeSel == k, false, false, 80, 80, 58);
                cell.RegisterCallback<ClickEvent>(_ => MPick(() => gradeSel = kk)); HangAdd(gr2, cell, 14);
            }
            var gd = TL.GRADES[gradeSel]; var oc2 = TL.Crop(ord);
            B(Chu(gd.Name, 24), 420, 422);
            if (oc2 != null) B(Chu(gradeSel == 0 ? $"Thu ngay khi {oc2.Name} chín, sau {Fmt.Num(oc2.Ripe)} ngày, bán giá gốc."
                : $"Thu khi {oc2.Name} đủ {Fmt.Num(Math.Ceiling(gd.From * oc2.Ripe))} ngày tuổi, bán giá gấp {gd.PriceK.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',')} lần bậc Thường.", 20, CHU_X, true), 420, 456, 260);
            B(Chu($"Đang hẹn thu ở bậc {TL.GRADES[(int)p.OrderGrade].Name}.", 19, CHU_LD), 30, 518);
            string gw = gradeSel == (int)p.OrderGrade ? $"Đã hẹn thu ở bậc {gd.Name}." : null;
            B(Loc("nut_thu", "Hẹn thu", gw == null, () => { if (gw != null) MSay(gw); else MDo(() => g.TlSetOrder(id, p.OrderCrop, gradeSel), $"Thu khi đạt {gd.Name}."); }), 700, 432);
            // Người trồng ô này, tự bón
            var farmer = g.TlFarmerOf(idx);
            B(Hop(), 28, 556, 580, 80);
            B(Hinh(farmer != null ? $"linhthu_{farmer.Kind ?? TL.KindOf(farmer.Id)}" : "do_trong", 56, 68), 40, 562);
            B(X(farmer != null ? $"{farmer.Name} trồng ô này" : "Chưa có linh thú trồng ô này"), 110, 562);
            B(Chu(p.OrderFert ? "Linh thú tự bón Linh Phì cho ô này" : "Linh thú không tự bón ô này", 19, CHU_LD), 110, 596);
            B(Loc("nut_bon", p.OrderFert ? "Tự bón: bật" : "Tự bón: tắt", p.OrderFert, () => MDo(() => g.TlSetOrderFert(id, !p.OrderFert))), 626, 572);
            // Nút ô: Nhổ, Chữa, Bón, Thu
            int ripeN = 0; foreach (var x in t.Plots) if (x.State == "ripe") ripeN++;
            double fert = g.TlCount(TL.GoodKey(TL.FERT));
            float bx = 500;
            if (p.State == "sick") { B(Nut("nut_hoa", "Chữa", () => MDo(() => g.TlCure(id)), MSay, true), bx, 646); bx -= 126; }
            if (p.State == "grow" || p.State == "sick") B(MConfirm("nho" + id, "nut_nho", "Nhổ", "Bấm lần nữa: nhổ cây, không nhận gì", () => g.TlHarvest(id, true)), bx, 646);
            B(Nut("nut_bon", $"Bón ({Fmt.Num(fert)})", () => MDo(() => g.TlFertilize(id), $"Đã bón: {TL.FERT_DAYS} ngày tới cây lớn gấp đôi."), MSay, false,
                (p.State == "grow" || p.State == "ripe") && p.Fert <= 0 ? null : "Ô này chưa bón được."), 626, 646);
            B(Nut("nut_thu", "Thu", () => MDo(() => g.TlHarvest(id)), MSay, p.State == "ripe", p.State == "ripe" ? null : "Chưa chín."), 752, 646);
        }
    }
}
