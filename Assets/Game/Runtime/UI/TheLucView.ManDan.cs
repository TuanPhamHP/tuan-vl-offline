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
    /// Màn Đan phòng (tieu-the-gioi-2.md mục 8, mẫu 1; điểm lệch 10 của kế hoạch: theo mẫu): bốn thẻ nhóm đan Tu vi, Sinh lực, Thể chất,
    /// Ngộ đạo và thẻ Nâng cấp. Hồi Khí Đan, Trúc Cơ Đan ở thẻ Tu vi; kho đan vẫn ở màn Kho. Chọn đan, bậc chủ dược, dẫn dược, hỏa hầu,
    /// học đan phương, khai lò, hủy mẻ giữ lệnh và điều kiện như bảng cũ. Thẻ Nâng cấp tạm là nâng lò (luật lò hiện tại) đặt trong khuôn
    /// Nâng cấp, chờ luật cấp tòa.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Màu bốn phẩm đan trên thanh tỷ lệ (Hạ, Trung, Thượng, Cực) theo mẫu</summary>
        static readonly string[] QUAL_COL = { "#d9cdb8", "#a8d37c", "#8cc8e6", "#f3c14c" };

        void ManDan(Game g, TlState t)
        {
            mTitle = "Đan phòng";
            var tb = ManTabs(("tuvi", "dan_tu_vi_dan", "Tu vi", null), ("sinh", "dan_huyet_khi_dan", "Sinh lực", null), ("the", "dan_kim_cot_dan", "Thể chất", null),
                ("ngo", "dan_tieu_ngo_dao_dan", "Ngộ đạo", null), ("nang", "nut_nang", "Nâng cấp", null));
            ManCanh("trong_dan_phong");
            if (t.Brew != null) ManNhanCanh("dan_" + t.Brew.Recipe, $"Lò {Fmt.Num(t.Furnace)} · còn {Fmt.Num(t.Brew.Days)} ngày");
            else ManNhanCanh("nut_lo", $"Lò {Fmt.Num(t.Furnace)} · đang trống");
            if (tb == "nang") { DanNang(g, t); return; }
            DanLuyen(g, t, tb);
        }

        void DanLuyen(Game g, TlState t, string grp)
        {
            // Đan đang chọn không thuộc nhóm đang mở thì lấy đan đã học đầu tiên của nhóm, chưa học đan nào thì đan đầu của nhóm
            var list = Array.FindAll(TL.RECIPES, r => GroupOf(r) == grp);
            if (TL.Recipe(recipe) is not TlRecipeDef cur || GroupOf(cur) != grp)
                recipe = (Array.Find(list, r => t.Recipes.Contains(r.Id) && r.MinLvl <= t.Lvl) ?? list[0]).Id;
            for (int i = 0; i < list.Length && i < 4; i++)
            {
                var r = list[i]; var rid = r.Id; bool open = r.MinLvl <= t.Lvl, learned = t.Recipes.Contains(rid); float x = 28 + i * 214;
                var card = B(Hop(recipe == rid), x, 22, 202, 186); card.pickingMode = PickingMode.Position; if (!open) card.style.opacity = 0.5f;
                card.Add(At(Hinh("dan_" + rid, 100, 84), 51, 8));
                var nm = Chu(r.Name, 22, learned ? CHU : CHU_LD); nm.style.unityTextAlign = TextAnchor.MiddleCenter; card.Add(At(nm, 0, 92, 196));
                if (!open) card.Add(DanCardLine($"Mở ở {TL.CoreName(r.MinLvl)}"));
                else if (!learned) card.Add(DanCardLine($"Học: {Fmt.Num(r.Buy)} nguyên khí"));
                else if (r.Use == "stat") card.Add(At(Thanh(t.Pill[r.Stat] / TL.PILL_CAP, "#e46a4e", $"{TL.Pct(t.Pill[r.Stat])} / {TL.Pct(TL.PILL_CAP)}"), 16, 136, 164));
                else if (r.Use == "pts") card.Add(At(Thanh(t.Ngo / TL.NGO_MAX, "#a98be0", $"{Fmt.Num(t.Ngo)} / {Fmt.Num(TL.NGO_MAX)} điểm"), 16, 136, 164));
                else card.Add(DanCardLine($"Kho có {Fmt.Num(DanCount(g, rid))} viên"));
                card.RegisterCallback<ClickEvent>(_ =>
                {
                    if (!open) { MSay($"{r.Name} mở khi Lõi tới {TL.CoreName(r.MinLvl)}."); return; }
                    if (recipe != rid) MPick(() => { recipe = rid; mConfirm = null; });
                });
            }
            var rd = TL.Recipe(recipe); var mc = TL.Crop(rd.Main.Crop); bool rOpen = rd.MinLvl <= t.Lvl, rLearned = t.Recipes.Contains(rd.Id);
            // Tên, tên gốc, lời dẫn, công dụng với nhân vật
            var col = B(new VisualElement { pickingMode = PickingMode.Ignore }, 30, 218, 842);
            var hr = Hang(16); hr.style.alignItems = Align.FlexEnd; HangAdd(hr, Ten(rd.Name), 16); if (rd.Alt != null) { var al = X(rd.Alt); al.style.marginBottom = 6; hr.Add(al); }
            col.Add(hr);
            if (rd.Lore != null) col.Add(Ld(rd.Lore));
            var use = TL.RecipeUse(rd); if (use != null) col.Add(Chu(use.Replace("Dùng cho nhân vật: ", ""), 20, XANH, true));
            // Nguyên liệu: chủ dược theo bậc đang chọn (chạm để đổi bậc), nguyên liệu phụ; dẫn dược (chạm để chọn, chạm lại để bỏ); lửa
            if (grade < 0 || grade >= TL.GRADES.Length) grade = 0;
            float x0 = 30; B(H("Nguyên liệu"), x0, 362);
            var ing = B(Hang(12), x0, 398);
            double mh = g.TlCount(TL.HerbKey(mc.Id, grade));
            var mcell = O(TtgArt.Tex("duoc_" + mc.Id), $"{Fmt.Num(mh)}/{rd.Main.N}", false, false, mh < rd.Main.N);
            var gtag = Chu(new[] { "I", "II", "III", "IV" }[grade], 18, "#ffffff"); Ui.Abs(gtag, 4, 2); gtag.style.backgroundColor = C(GO_DAM); Ui.Radius(gtag, 8);
            gtag.style.paddingLeft = gtag.style.paddingRight = 6; mcell.Add(gtag);
            mcell.RegisterCallback<ClickEvent>(_ => MPick(() =>
            {
                grade = (grade + 1) % TL.GRADES.Length;
                MSay($"Chủ dược {mc.Name} bậc {TL.GRADES[grade].Name}: kho có {Fmt.Num(g.TlCount(TL.HerbKey(mc.Id, grade)))}, cần {rd.Main.N}.");
            }));
            HangAdd(ing, mcell);
            foreach (var o in rd.Others)
            {
                var oc = TL.Crop(o.Crop); double hv = 0; for (int k = 0; k < TL.GRADES.Length; k++) hv += g.TlCount(TL.HerbKey(oc.Id, k));
                var cell = O(TtgArt.Tex("duoc_" + oc.Id), $"{Fmt.Num(hv)}/{o.N}", false, false, hv < o.N); var on = oc.Name; var nn = o.N;
                cell.RegisterCallback<ClickEvent>(_ => MSay($"{on}: kho có {Fmt.Num(hv)}, cần {nn} (bậc nào cũng được, lấy bậc thấp trước)."));
                HangAdd(ing, cell);
            }
            x0 += (1 + rd.Others.Length) * 100 + 24;
            B(H("Dẫn dược"), x0, 362);
            var ex = B(Hang(12), x0, 398); int nEx = 0;
            foreach (var gd in TL.GOODS)
            {
                if (gd.Rate <= 0 && gd.Pts <= 0) continue; var gid = gd.Id; double n = g.TlCount(TL.GoodKey(gid)); nEx++;
                var cell = O(TtgArt.Tex("sv_" + gid), Fmt.Num(n), extra == gid, n < 1 && extra != gid);
                cell.RegisterCallback<ClickEvent>(_ =>
                {
                    if (extra == gid) { MPick(() => extra = null); return; }
                    MPick(() => extra = gid);
                    MSay($"{gd.Name} làm dẫn dược: " + (gd.Rate > 0 ? $"+{Fmt.Num(gd.Rate)}% tỷ lệ thành, " : "") + $"+{Fmt.Num(gd.Pts)} điểm phẩm." + (n < 1 ? " Kho đang hết." : ""));
                });
                HangAdd(ex, cell);
            }
            x0 += nEx * 100 + 24;
            B(H("Lửa"), x0, 362);
            var fr = B(Hang(12), x0, 398); var fl = new List<string>();
            foreach (var f in TL.FIRES)
            {
                var fid = f.Id; HangAdd(fr, Loc(null, f.Name, fire == fid, () => MPick(() => fire = fid)));
                fl.Add($"{f.Name.Split(' ')[0]} {(f.Rate >= 0 ? "+" : "−")}{Fmt.Num(Math.Abs(f.Rate))}% thành" + (f.Pts > 0 ? $", +{Fmt.Num(f.Pts)} phẩm" : ""));
            }
            B(Chu(string.Join("; ", fl), 20, CHU_X, true), x0, 456, 872 - x0);
            // Tỷ lệ thành và tỷ lệ từng phẩm
            var (rate, qs) = g.TlOdds(recipe, grade, fire, extra);
            B(H("Tỷ lệ thành"), 30, 504); B(Chu(rd.Rare > 0 ? TL.Pct(rate / 100) : $"{Fmt.Num(rate)}%", 32, XANH), 160, 497);
            if (rd.Rare > 0) B(X($"chỉ thành khi đạt Cực phẩm, rồi còn {TL.Pct(rd.Rare)} nữa"), 280, 506);
            var parts = new (double, string, string)[qs.Length];
            for (int k = 0; k < qs.Length; k++) parts[k] = (qs[k], QUAL_COL[Math.Min(k, QUAL_COL.Length - 1)], $"{TL.QUALS[k].Name.Split(' ')[0]} {Math.Round(qs[k] * 100)}%");
            B(Phan(parts), 30, 546, 836);
            // Đáy: linh thú phụ luyện hay mẻ đang luyện; Học đan, Khai lò (hay Hủy mẻ)
            int days = rd.Days;
            if (t.Brew != null)
            {
                var bd = TL.Recipe(t.Brew.Recipe);
                B(Hinh("dan_" + bd.Id, 90, 90), 30, 626);
                B(X($"Đang luyện {bd.Name}"), 132, 626);
                B(X($"{TL.Fire(t.Brew.Fire).Name}" + (t.Brew.Extra != null ? $", dẫn dược {TL.Good(t.Brew.Extra).Name}" : "") + $" · còn {Fmt.Num(t.Brew.Days)} ngày"), 132, 660);
                B(Chu("Kết quả đã định lúc khai lò. Hủy mẻ thì mất nguyên liệu.", 19, CHU_LD), 132, 694);
                B(MConfirm("huy_me", "nut_nho", "Hủy mẻ", "Bấm lần nữa: hủy mẻ, mất nguyên liệu", () => g.TlBrewCancel()), 500, 614);
            }
            else
            {
                TlDisciple helper = null; foreach (var d in t.Disciples) if (d.Job == "phu" && (helper == null || d.Wit > helper.Wit)) helper = d;
                if (helper != null) { B(Hinh(helper.Loyal <= 0 ? $"linhthu_{helper.Kind ?? TL.KindOf(helper.Id)}_luoi" : $"linhthu_{helper.Kind ?? TL.KindOf(helper.Id)}", 90, 90), 30, 622); B(X($"{helper.Name} phụ luyện, +{Fmt.Num(g.TlHelpBonus())}% thành"), 132, 626); }
                else { B(Hinh("do_phu", 80, 80), 34, 628); B(X("Chưa có linh thú phụ luyện"), 132, 626); }
                B(X($"{Fmt.Num(days)} ngày, ra {rd.Out} viên"), 132, 660);
                B(Chu($"Nghề luyện đan cấp {Fmt.Num(t.Craft)} · {Fmt.Num(t.CraftExp)}/{Fmt.Num(TL.EXP_NEED * t.Craft)}", 19, CHU_LD), 132, 694);
            }
            string learnWhy = !rOpen ? $"{rd.Name} mở khi Lõi tới {TL.CoreName(rd.MinLvl)}." : rLearned ? $"Đã học đan phương {rd.Name}." : null;
            B(Nut("nut_ngo", "Học đan", () => MDo(() => g.TlBuyRecipe(rd.Id), $"Đã học đan phương {rd.Name}."), MSay, false, learnWhy), 626, 614);
            var why = g.TlBrewWhy(recipe, grade, fire, extra);
            B(Nut("nut_lo", "Khai lò", () => MDo(() => g.TlBrewStart(recipe, grade, fire, extra), "Đã khai lò."), MSay, true, why), 752, 614);
        }

        /// <summary>Dòng chữ nhỏ ở đáy thẻ đan (thay thanh tiến độ): chưa mở, chưa học, số viên trong kho</summary>
        static Label DanCardLine(string text) { var l = Chu(text, 19, CHU_X); l.style.unityTextAlign = TextAnchor.MiddleCenter; return At(l, 0, 138, 196); }

        /// <summary>Số viên một đan phương trong kho, mọi phẩm</summary>
        static double DanCount(Game g, string rid) { double n = 0; for (int q = 0; q < TL.QUALS.Length; q++) n += g.TlCount(TL.PillKey(rid, q)); return n; }

        /* ---------------- Nâng cấp (khuôn mẫu 4; tạm là nâng lò theo luật hiện tại) ---------------- */

        void DanNang(Game g, TlState t)
        {
            int cur = (int)t.Furnace; bool max = cur >= TL.FURNACES.Length; var nf = max ? null : TL.FURNACES[cur]; var cf = TL.FURNACES[Math.Max(0, cur - 1)];
            B(Ten("Nâng cấp Đan phòng"), 30, 20);
            B(Ld($"Lò đang ở cấp {cur}, tỷ lệ thành khai lò +{Fmt.Num(cf.Bonus)}%. Lò cấp cao hơn cho tỷ lệ thành cao hơn."), 30, 68, 842);
            for (int i = 0; i < TL.FURNACES.Length && i < 3; i++)
            {
                var f = TL.FURNACES[i]; bool here = f.Lvl == cur, next = f.Lvl == cur + 1;
                var box = B(Hop(next), 30 + i * 284, 116, 268, 226);
                var ic = At(Hinh("nut_lo", 150, 130), 59, 14); if (f.Lvl > cur + 1 || f.Locked) ic.style.opacity = 0.35f; box.Add(ic);
                var l1 = Chu($"Lò cấp {f.Lvl} · +{Fmt.Num(f.Bonus)}%", 24); l1.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(l1, 0, 146, 262));
                var l2 = X(here ? "Đang dùng" : next ? "Cấp kế" : f.Lvl < cur ? "Đã qua" : "Chưa mở"); l2.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(l2, 0, 182, 262));
            }
            B(H("Được gì"), 30, 362);
            var gb = B(Hop(), 28, 400, 842, 112);
            if (max) gb.Add(At(X("Lò đã cấp cao nhất."), 24, 38));
            else
            {
                var row = Hang(10); row.Add(X($"Tỷ lệ thành khai lò   +{Fmt.Num(cf.Bonus)}%")); row.Add(X($"›  +{Fmt.Num(nf.Bonus)}%", XANH)); gb.Add(At(row, 24, 38));
            }
            string why = max ? "Lò đã cấp cao nhất." : nf.Locked ? $"Lò cấp {nf.Lvl} chưa mở." : t.Lt < nf.Price ? $"Cần {Fmt.Num(nf.Price)} nguyên khí." : null;
            if (!max)
            {
                B(H("Cần"), 30, 532);
                bool ok = t.Lt >= nf.Price;
                B(O(TtgArt.Tex("tien_nguyen_khi"), ok ? "đủ" : "thiếu", false, false, !ok), 30, 570);
                B(X($"{Fmt.Num(nf.Price)} nguyên khí"), 134, 600);
            }
            B(Nut("nut_nang", "Nâng cấp", () => MDo(() => g.TlUpgradeFurnace(), "Đã nâng lò."), MSay, true, why), 740, 600);
        }
    }
}
