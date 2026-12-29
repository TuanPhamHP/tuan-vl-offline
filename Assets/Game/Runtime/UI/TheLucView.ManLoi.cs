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
    /// Màn Điện Lõi (tieu-the-gioi-2.md mục 8, mẫu 5 và 6): năm thẻ Nâng Lõi, Luyện hóa, Tiềm năng, Thần thông, Khai ngộ. Nâng Lõi và Tiềm
    /// năng theo mẫu; ba thẻ còn lại chưa có mẫu riêng nên đặt nội dung bảng cũ vào khuôn mới. Lệnh và điều kiện giữ như bảng cũ.
    /// </summary>
    public sealed partial class TheLucView
    {
        void ManLoi(Game g, TlState t)
        {
            mTitle = "Điện Lõi";
            var tb = ManTabs(("nang", "nut_nang", "Nâng Lõi", null), ("luyen", "nut_luyen", "Luyện hóa", null), ("tiem", "the_tiem_nang", "Tiềm năng", null),
                ("than", "kn_gac_15", "Thần thông", null), ("ngo", "nut_ngo", "Khai ngộ", null));
            int ri = TL.RealmIdx(t.Lvl);
            if (tb == "tiem") ManCanh("trong_tiem_nang");
            else
            {
                ManCanh("trong_dien_loi");
                P(Hinh($"loi_{ri + 1:00}", 360, 365), 150, 235);
                ManNhanCanh(null, $"{TL.Realm(t.Lvl).Name} · cảnh {ri + 1} trên {TL.REALMS.Length}");
            }
            switch (tb)
            {
                case "luyen": LoiLuyen(g, t); break;
                case "tiem": LoiTiem(g, t); break;
                case "than": LoiThan(g, t); break;
                case "ngo": LoiNgo(g, t); break;
                default: LoiNang(g, t); break;
            }
        }

        /* ---------------- Nâng Lõi (mẫu 5) ---------------- */

        void LoiNang(Game g, TlState t)
        {
            double n = t.Lvl; int ri = TL.RealmIdx(n);
            if (n >= TL.CORE_MAX)
            {
                B(Ten("Lõi thế giới đã tới cấp cao nhất"), 30, 18); B(Ld(TL.REALM_LORE[ri]), 30, 64, 842);
                return;
            }
            B(Ten($"Lõi cấp {Fmt.Num(n)} lên {Fmt.Num(n + 1)}"), 30, 18);
            B(Ld(TL.REALM_LORE[ri]), 30, 64, 842);
            double bn = TL.CoreBn(n), nk = TL.CoreNk(n);
            B(Hinh("tien_ban_nguyen", 54, 54), 30, 144); B(X("Bản nguyên"), 96, 142);
            B(Thanh(t.Uy / bn, "#a98be0", $"{Fmt.Num(Math.Floor(t.Uy))} / {Fmt.Num(bn)}"), 96, 174, 770);
            B(Hinh("tien_nguyen_khi", 54, 54), 30, 222); B(X("Nguyên khí"), 96, 220);
            B(Thanh(t.Lt / nk, "#8cc460", $"{Fmt.Num(Math.Floor(t.Lt))} / {Fmt.Num(nk)}"), 96, 252, 770);
            // Cảnh kế: vật phẩm mốc của cảnh đó (đủ thì chữ xanh, thiếu thì hộp viền đỏ) và những thứ mở thêm
            if (ri + 1 < TL.REALMS.Length)
            {
                var nx = TL.REALMS[ri + 1]; var cur = TL.REALMS[ri]; int last = (ri + 1) * TL.REALM_SIZE, first = last + 1;
                B(H($"Lên cảnh {nx.Name} khi Lõi đạt cấp {last}"), 30, 310);
                for (int i = 0; i < nx.Mile.Length && i < 3; i++)
                {
                    var m = nx.Mile[i]; double have = g.TlMileHave(m); bool ok = have >= m.N;
                    var box = B(Hop(false, !ok), 30 + i * 284, 350, 268, 96);
                    box.Add(At(Pic(MileTex(g, m), 66, 66), 10, 12));
                    box.Add(At(X(MileShort(m)), 88, 12, 172)); box.Add(At(X($"{Fmt.Num(have)} / {Fmt.Num(m.N)}", ok ? XANH : DO), 88, 46));
                }
                B(H("Cảnh mới mở thêm"), 30, 470);
                var r = B(Luoi(842), 30, 508);
                if (nx.Plots > cur.Plots) HangAdd(r, Loc("o_ruong", $"{nx.Plots} ô ruộng"));
                if (nx.Disciples > cur.Disciples) HangAdd(r, Loc("linhthu_gau", $"{nx.Disciples} linh thú"));
                if (nx.Beasts > cur.Beasts) HangAdd(r, Loc("thu_linh_ke_0", $"{nx.Beasts} chỗ nuôi"));
                foreach (var rd in TL.RECIPES) if (rd.MinLvl == first) HangAdd(r, Loc("dan_" + rd.Id, rd.Name));
                foreach (var o in TL.ORES) if (o.MinLvl == first) HangAdd(r, Loc("kh_" + o.Id, o.Name));
                HangAdd(r, Loc("nut_ngo", "1 lượt Khai ngộ"));
            }
            var gear = mileGear.Count > 0 ? mileGear : null; var why = g.TlCoreUpWhy(gear); double lack = bn - t.Uy;
            if (why == null) B(X("Đủ điều kiện nâng Lõi.", XANH), 30, 652);
            else if (lack > 0) B(X($"Thiếu {Fmt.Num(Math.Ceiling(lack))} bản nguyên\nLuyện hóa thêm đồ để đủ", CHU_X, true), 30, 640, 560);
            else B(X(why, CHU_X, true), 30, 640, 560);
            B(Nut("nut_luyen", "Luyện", () => MPick(() => mTab = "luyen"), MSay, lack > 0), 626, 614);
            B(Nut("nut_nang", "Nâng", () => MDo(() => { var r = g.TlCoreUp(mileGear.Count > 0 ? new List<double>(mileGear) : null); if (r == null) mileGear.Clear(); return r; }, "Lõi thế giới đã lên cấp."),
                MSay, why == null, why), 752, 614);
        }

        /// <summary>Tên ngắn của một dòng vật phẩm mốc (không kèm số): Tinh thiết, Vô Ngấn Thủy, Đồ Hiếm cấp từ 30</summary>
        static string MileShort(TlMile m) => m.Kind switch
        {
            "iron" => "Tinh thiết",
            "lsk" => "Linh thạch khóa",
            "mat" => ItemLooks.Goods(m.Id)?.Name ?? m.Id,
            "gear" => $"Đồ {Items.Q_NAME[Math.Min(Items.Q_NAME.Length - 1, m.Q)]}" + (m.MinLvl > 0 ? $" cấp {Fmt.Num(m.MinLvl)}" : ""),
            _ => "",
        };

        /// <summary>Hình của một dòng vật phẩm mốc: tinh thiết của gói TTG, linh thạch khóa, icon món hàng, món đồ đủ điều kiện đầu tiên trong túi</summary>
        static Texture2D MileTex(Game g, TlMile m)
        {
            switch (m.Kind)
            {
                case "iron": return TtgArt.Tex("tinh_thiet");
                case "lsk": return ItemArt.LinhThachKhoa;
                case "mat": return ItemArt.Get(ItemLooks.Goods(m.Id)?.Art, true);
                case "gear": { var it = g.C.Bag.Find(x => x != null && x.Q >= m.Q && x.Lvl >= m.MinLvl); return it != null ? ItemArt.Of(it, true) : null; }
            }
            return null;
        }

        /* ---------------- Luyện hóa (chưa có mẫu: nội dung bảng cũ) ---------------- */

        void LoiLuyen(Game g, TlState t)
        {
            var bag = g.C.Bag.FindAll(it => it != null); bag.Sort((x, y) => TL.RefineValue(y).CompareTo(TL.RefineValue(x)));
            double gain = 0; foreach (var it in bag) if (it.Q <= 2) gain += TL.RefineValue(it);
            double need = t.Lvl < TL.CORE_MAX ? TL.CoreBn(t.Lvl) : t.Uy;
            B(Ten("Luyện hóa"), 30, 18); B(X("Đồ trong túi tan thành bản nguyên"), 200, 30);
            B(Hinh("tien_ban_nguyen", 54, 54), 30, 80); B(X("Bản nguyên"), 96, 78);
            var bar = B(Thanh(need > 0 ? (t.Uy + gain) / need : 1, CHON, null), 96, 110, 770);
            var f = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(f, 0, 0, null, 0); f.style.width = Length.Percent(Mathf.Clamp01(need > 0 ? (float)(t.Uy / need) : 1) * 100);
            f.style.backgroundColor = C("#a98be0"); bar.Insert(1, f);
            var bl = bar.Q<Label>(); if (bl == null) { bl = Chu("", 18); Ui.Abs(bl, 0, 0, 0, 0); bl.style.unityTextAlign = TextAnchor.MiddleCenter; bar.Add(bl); }
            bl.text = $"{Fmt.Num(Math.Floor(t.Uy))} (+{Fmt.Num(gain)}) / {Fmt.Num(need)}";
            B(X("Phần vàng là số sẽ nhận khi luyện hết đồ Thường, Tốt, Hiếm trong túi."), 96, 144);
            var box = MScroll("luyen", 30, 188, 850, 396); var grid = Luoi(840);
            for (int i = 0; i < bag.Count && i < 40; i++)
            {
                var it = bag[i]; double id = it.Id, v = TL.RefineValue(it), nk = TL.RefineNk(it);
                var cell = O(ItemArt.Of(it, true), "+" + Fmt.Num(v), mConfirm == "lh_" + id);
                cell.style.borderTopColor = cell.style.borderBottomColor = cell.style.borderLeftColor = cell.style.borderRightColor = mConfirm == "lh_" + id ? C(VIEN) : Theme.QCol(it.Q);
                cell.RegisterCallback<ClickEvent>(_ =>
                {
                    if (it.Q >= 3 && mConfirm != "lh_" + id) { mConfirm = "lh_" + id; MSay($"Chạm lần nữa để luyện hóa {Items.ItemName(it)} ({Items.Q_NAME[(int)it.Q]}), được thêm {Fmt.Num(nk)} nguyên khí."); mRev = -1; return; }
                    MDo(() => g.TlRefine(id), $"Bản nguyên +{Fmt.Num(v)}" + (nk > 0 ? $", nguyên khí +{Fmt.Num(nk)}." : "."));
                });
                HangAdd(grid, cell);
            }
            if (bag.Count == 0) grid.Add(X("Túi không có trang bị."));
            box.Add(grid);
            B(X($"Mỗi món: cấp × hệ số phẩm (Thường {Fmt.Num(TL.REFINE_Q[0])}, Tốt {Fmt.Num(TL.REFINE_Q[1])}, Hiếm {Fmt.Num(TL.REFINE_Q[2])}, Cực phẩm {Fmt.Num(TL.REFINE_Q[3])}, Thần binh {Fmt.Num(TL.REFINE_Q[4])}) × (1 + 0,1 × cường hóa). Từ Cực phẩm hỏi lại một lần.", CHU_X, true), 30, 600, 470);
            for (int q = 0; q <= 2; q++)
            {
                int qq = q; double cnt = 0, sum = 0; foreach (var it in bag) if (it.Q <= q) { cnt++; sum += TL.RefineValue(it); }
                B(MConfirm("lh_q" + q, "nut_luyen", "Tới " + Items.Q_NAME[q], $"Bấm lần nữa: luyện hóa {Fmt.Num(cnt)} món (+{Fmt.Num(sum)} bản nguyên)",
                    () => { var (n2, _) = g.TlRefineBag(qq); return n2 > 0 ? null : "Không có món nào."; }, q == 2, cnt > 0 ? null : $"Túi không có đồ từ {Items.Q_NAME[q]} trở xuống."), 500 + q * 126, 614);
            }
        }

        /* ---------------- Tiềm năng (mẫu 6) ---------------- */

        readonly Dictionary<string, double> tiemAdd2 = new Dictionary<string, double>();
        void LoiTiem(Game g, TlState t)
        {
            var c = g.C; double pts = c.AttrPts, used = 0; foreach (var v in tiemAdd2.Values) used += v;
            double left = pts - used;
            ManNhanCanh(null, left > 0 ? $"Còn {Fmt.Num(left)} điểm chưa cộng" : "Đã cộng hết điểm");
            B(Hinh("the_tiem_nang", 92, 84), 28, 18); B(Ten("Tiềm năng"), 136, 16);
            B(X($"{Fmt.Num(t.Pts)} điểm từ cấp Lõi · {Fmt.Num(t.Ngo)} từ Ngộ Đạo Đan"), 136, 62);
            int i = 0;
            foreach (var k in Attrs.ATTR_IDS)
            {
                var d = Attrs.ATTRS[k]; if (d == null || !Attrs.Allocatable(k)) continue; var key = k; tiemAdd2.TryGetValue(k, out double add);
                // Chín tiềm năng tự phân (29/12/2026) xếp năm hàng hai cột: hàng thấp lại để không đè dòng chú thích ở đáy
                var box = B(Hop(add > 0), 28 + (i % 2) * 426, 122 + (i / 2) * 98, 414, 88); i++;
                box.Add(At(Chu(d.Name, 27), 20, 12)); box.Add(At(X($"hiện có: {Fmt.Num(c.Attr[k])}"), 20, 52));
                void Add(double n) => MPick(() =>
                {
                    tiemAdd2.TryGetValue(key, out double a); double rest = pts - used;
                    double v = Math.Max(0, Math.Min(a + n, a + rest)); if (v <= 0) tiemAdd2.Remove(key); else tiemAdd2[key] = v;
                });
                box.Add(At(Pm("−", () => Add(-1), () => Add(-5)), 190, 17));
                var vl = Chu(add > 0 ? "+" + Fmt.Num(add) : "0", 30, add > 0 ? XANH : CHU); vl.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(vl, 254, 24, 72));
                box.Add(At(Pm("+", () => Add(1), () => Add(5)), 330, 17));
            }
            B(X("Cộng thẳng vào tiềm năng của nhân vật. Giữ nút + hay − để đổi 5 điểm.", CHU_X, true), 30, 630, 500);
            B(Loc(null, "Đặt lại", false, () => MPick(() => tiemAdd2.Clear()), null, 62), 548, 640);
            B(Loc(null, used > 0 ? $"Xác nhận {Fmt.Num(used)} điểm" : "Xác nhận", used > 0, () =>
            {
                if (used <= 0) { MSay("Chưa cộng điểm nào."); return; }
                MPick(() => { foreach (var kv in tiemAdd2) g.AddAttr(kv.Key, kv.Value); tiemAdd2.Clear(); MSay("Đã cộng tiềm năng."); });
            }, null, 62), 680, 640);
        }

        /* ---------------- Thần thông (chưa có mẫu: nội dung bảng cũ) ---------------- */

        string thanSel2;
        void LoiThan(Game g, TlState t)
        {
            B(Ten("Thần thông"), 30, 16); B(X($"Đang vận {t.Slots.Count}/{TL.THAN_SLOTS} ô, chạm ô đang vận để thôi"), 240, 30);
            var sr = B(Hang(10), 30, 74);
            for (int i = 0; i < TL.THAN_SLOTS; i++)
            {
                if (i < t.Slots.Count) { var d = TL.Than(t.Slots[i]); var id = d.Id; HangAdd(sr, Loc("tt_" + d.Id, d.Name, true, () => MDo(() => g.TlSlot(id, false), $"Thôi vận {d.Name}.")), 10); }
                else HangAdd(sr, Loc(null, "Ô trống"), 10);
            }
            var box = MScroll("than", 30, 142, 850, 430); var grid = Luoi(840, 12);
            foreach (var d in TL.THAN)
            {
                double lv = t.Than[d.Id], mn = t.Manh[d.Id]; bool has = lv >= 1, on = t.Slots.Contains(d.Id); int cost = TL.ThanCost(lv); bool up = has && lv < TL.THAN_MAX && mn >= cost;
                var card = Hop(thanSel2 == d.Id || on); card.pickingMode = PickingMode.Position; card.style.width = 412; card.style.height = 92;
                if (up) Ui.Border(card, "#4d9a2a", 1, 4);
                var ic = At(Hinh("tt_" + d.Id, 66, 66), 10, 10); if (!has) ic.style.opacity = 0.35f; card.Add(ic);
                card.Add(At(Chu(d.Name + (has ? " " + Fmt.Num(lv) : ""), 23, has ? CHU : CHU_LD), 88, 4));
                card.Add(At(Chu(has ? $"{d.Desc} +{TL.Pct(d.Per * lv)}" : "Chưa khai ngộ", 19, CHU_X), 88, 36, 316));
                if (has) card.Add(At(Chu(lv >= TL.THAN_MAX ? "cấp tối đa" : $"mảnh {Fmt.Num(mn)}/{cost}", 19, up ? XANH : CHU_LD), 88, 60));
                var id = d.Id; card.RegisterCallback<ClickEvent>(_ => MPick(() => thanSel2 = thanSel2 == id ? null : id));
                HangAdd(grid, card, 12);
            }
            box.Add(grid);
            if (thanSel2 != null && TL.Than(thanSel2) is TlThanDef sd)
            {
                double lv = t.Than[sd.Id];
                B(Chu(sd.Name + (lv >= 1 ? $" · cấp {Fmt.Num(lv)}" : ""), 26), 30, 590); B(Chu(sd.Lore, 20, CHU_LD, true), 30, 626, 570);
                if (lv >= 1)
                {
                    bool on = t.Slots.Contains(sd.Id);
                    B(Nut("nut_ngo", on ? "Thôi vận" : "Vận", () => MDo(() => g.TlSlot(sd.Id, !on)), MSay, !on), 626, 614);
                    var uw = g.TlThanUpWhy(sd.Id);
                    B(Nut("nut_nang", "Lên cấp", () => MDo(() => g.TlThanUp(sd.Id), $"{sd.Name} lên cấp."), MSay, uw == null, uw), 752, 614);
                }
                else B(Nut("nut_ngo", "Khai ngộ", () => MPick(() => mTab = "ngo"), MSay, true), 752, 614);
            }
            else B(X("Chạm một thần thông để xem lời dẫn, vận hay lên cấp.", CHU_X, true), 30, 600, 570);
        }

        /* ---------------- Khai ngộ (chưa có mẫu: nội dung bảng cũ) ---------------- */

        void LoiNgo(Game g, TlState t)
        {
            B(Ten("Khai ngộ"), 30, 18);
            B(Ld("Mỗi lượt Khai ngộ lĩnh hội một thần thông mới hay nhận một mảnh của thần thông đã có. Mỗi lần Lõi lên cảnh hay luyện hóa một món Thần binh được thêm một lượt."), 30, 66, 842);
            B(H("Lượt miễn phí"), 30, 150);
            B(Chu(Fmt.Num(t.Rolls), 48, t.Rolls >= 1 ? XANH : CHU_LD), 30, 186);
            B(X($"Hết lượt thì đổi {Fmt.Num(g.TlRollPrice())} bản nguyên lấy một lượt, mỗi lượt sau trong ngày gấp đôi.", CHU_X, true), 200, 196, 660);
            B(H("Đã lĩnh hội"), 30, 280);
            var grid = B(Luoi(842, 12), 30, 318);
            foreach (var d in TL.THAN)
            {
                double lv = t.Than[d.Id]; var id = d.Id;
                var cell = O(TtgArt.Tex("tt_" + d.Id), lv >= 1 ? Fmt.Num(lv) : null, false, lv < 1);
                cell.RegisterCallback<ClickEvent>(_ => MPick(() => { thanSel2 = id; mTab = "than"; }));
                HangAdd(grid, cell, 12);
            }
            if (t.Rolls < 1) B(Nut("tien_ban_nguyen", "Đổi", () => MDo(() => g.TlBuyRoll(), "Được 1 lượt Khai ngộ."), MSay, false, g.TlBuyRollWhy()), 626, 614);
            B(Nut("nut_ngo", "Khai ngộ", () => MDo(() =>
            {
                var r = g.TlKhaiNgo(out var got, out bool learned); if (r != null) return r;
                var d = TL.Than(got); thanSel2 = got; MSay(learned ? $"Lĩnh hội {d.Name}!" : $"Được 1 mảnh {d.Name}."); return null;
            }), MSay, t.Rolls >= 1, g.TlKhaiNgoWhy()), 752, 614);
        }
    }
}
