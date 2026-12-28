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
    /// Màn Khí Phường (tieu-the-gioi-2.md mục 8, mẫu 11): thẻ Chế đồ (món chế theo ô, lò theo khoáng, nguyên liệu, năm ô cống hiến chọn từ
    /// túi, mẫu JX2 có thể ra, điểm cống hiến, tỷ lệ thành trước và sau cống hiến đọc từ TlForgeOdds, tỷ lệ từng phẩm, Khai lò; đang chế
    /// thì hiện mẻ và Hủy), Chờ lấy (đồ chế xong mà túi đầy, Lấy) và Nâng cấp. Icon đồ JX2 qua ItemArt.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Đang chọn món cống hiến từ túi (ô "+" của hàng cống hiến)</summary>
        bool forgePick;
        /// <summary>Màu năm phẩm đồ trên thanh tỷ lệ: Thường, Tốt, Hiếm, Cực phẩm, Thần binh</summary>
        static readonly string[] ITEM_Q_COL = { "#d9cdb8", "#a8d37c", "#8cc8e6", "#f3c14c", "#e7a0d8" };

        void ManKhi(Game g, TlState t)
        {
            mTitle = "Khí Phường";
            var tb = ManTabs(("che", "nut_ren", "Chế đồ", null), ("lay", "nut_tui", "Chờ lấy", null), TheNang(g, "khi"));
            ManCanh("trong_khi_phuong");
            ManNhanCanh(null, t.Forge != null ? $"Đang chế {TL.ForgeSlotName(t.Forge.Slot)} · còn {Fmt.Num(t.Forge.Days)} ngày" : t.Made.Count > 0 ? $"{t.Made.Count} món chờ lấy" : "Lò đang trống");
            if (tb == "nang") { ManNangCap(g, t, "khi"); return; }
            if (tb == "lay") { KhiLay(g, t); return; }
            if (t.Lvl < TL.MINE_LVL) { B(Ten("Khí Phường"), 30, 18); B(Ld($"Khí Phường mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}."), 30, 68, 842); return; }
            if (t.Forge != null)
            {
                B(Ten($"Đang chế {TL.ForgeSlotName(t.Forge.Slot)} cấp {Fmt.Num(t.Forge.Lvl)}"), 30, 18);
                B(Ld($"{TL.FORGES[(int)t.Forge.Tier].Name} · còn {Fmt.Num(t.Forge.Days)} ngày. Xong thì món vào túi, túi đầy thì để ở thẻ Chờ lấy; hủy thì mất nguyên liệu và món cống hiến."), 30, 66, 842);
                B(MConfirm("huy_che", "nut_nho", "Hủy", "Bấm lần nữa: hủy, mất nguyên liệu", () => g.TlForgeCancel()), 752, 600);
                return;
            }
            if (forgeTier >= TL.FORGES.Length || TL.FORGES[forgeTier].MinLvl > t.Lvl) forgeTier = 0;
            double lv = g.C.Lvl; var fd = TL.FORGES[forgeTier]; var od = TL.Ore(fd.Ore);
            // Món chế: mỗi ô một ô vuông, hình là mẫu JX2 đầu tiên có thể ra
            B(H("Món chế"), 30, 18);
            var sr = B(Hang(12), 30, 54);
            foreach (var (k, n) in TL.FORGE_SLOTS)
            {
                var kk = k; var cs = g.TlForgeCandidates(k);
                var c = OChu(cs.Count > 0 ? ItemArt.Jx2IconOf(cs[0]) : TtgArt.Tex(k == "weapon" ? "nut_ren" : "nut_tui"), n, 112, 112, 60, forgeSlot == k);
                c.RegisterCallback<ClickEvent>(_ => MPick(() => forgeSlot = kk)); HangAdd(sr, c, 12);
            }
            B(X($"Cấp {Fmt.Num(lv)}, theo\ncấp nhân vật", CHU_X, true), 30 + TL.FORGE_SLOTS.Length * 124 + 10, 78, 200);
            // Lò theo khoáng
            B(H("Lò"), 30, 188);
            var lr = B(Hang(12), 30, 224);
            for (int i = 0; i < TL.FORGES.Length; i++)
            {
                var f = TL.FORGES[i]; int ii = i; bool open = f.MinLvl <= t.Lvl;
                var l = Loc("kh_" + f.Ore, open ? f.Name : TL.REALMS[TL.RealmIdx(f.MinLvl)].Name, forgeTier == i, () => { if (!open) MSay($"{f.Name} mở khi Lõi tới {TL.CoreName(f.MinLvl)}."); else MPick(() => forgeTier = ii); });
                if (!open) l.style.opacity = 0.5f; HangAdd(lr, l, 12);
            }
            // Nguyên liệu
            int oreN = TL.ForgeOreN(forgeTier, forgeSlot), hideN = TL.ForgeHideN(forgeTier, forgeSlot); double hides = t.Store[TL.GoodKey("linh_vu")] + t.Store[TL.GoodKey("loc_bi")];
            double iron = TL.ForgeIron(forgeTier, lv), ltN = TL.ForgeLt(forgeTier, lv);
            B(H("Nguyên liệu"), 30, 296);
            var nr = B(Hang(12), 30, 334);
            void Need(Texture2D tex, string name, double have, double need, bool count)
            {
                bool ok = have >= need; var c = O(tex, count ? $"{Fmt.Num(have)}/{Fmt.Num(need)}" : ok ? "đủ" : "thiếu", false, false, !ok);
                c.RegisterCallback<ClickEvent>(_ => MSay($"{name}: cần {Fmt.Num(need)}, đang có {Fmt.Num(Math.Floor(have))}.")); HangAdd(nr, c, 12);
            }
            Need(TtgArt.Tex("kh_" + od.Id), od.Name, t.Store[TL.OreKey(od.Id)], oreN, true);
            if (hideN > 0) Need(TtgArt.Tex("sv_loc_bi"), "Da lông", hides, hideN, true);
            Need(TtgArt.Tex("tinh_thiet"), "Tinh thiết", g.C.Iron, iron, false);
            Need(TtgArt.Tex("tien_nguyen_khi"), "Nguyên khí", t.Lt, ltN, false);
            // Năm ô cống hiến: chạm ô trống để chọn món trong túi, chạm ô có món để bỏ
            gifts.RemoveAll(id => g.C.Bag.Find(x => x != null && x.Id == id) == null);
            double pts = g.TlGiftPts(gifts);
            B(H("Cống hiến, vào lò là mất"), 372, 296);
            var gr = B(Hang(12), 372, 334);
            for (int i = 0; i < TL.FORGE_GIFTS; i++)
            {
                if (i < gifts.Count)
                {
                    var it = g.C.Bag.Find(x => x != null && x.Id == gifts[i]); var id = it.Id;
                    var c = O(ItemArt.Of(it, true), null, false, false, false, 88, 88, 64); c.style.borderTopColor = c.style.borderBottomColor = c.style.borderLeftColor = c.style.borderRightColor = Theme.QCol(it.Q);
                    c.RegisterCallback<ClickEvent>(_ => MPick(() => gifts.Remove(id))); HangAdd(gr, c, 12);
                }
                else
                {
                    var c = O(null, null, forgePick, !forgePick, false); c.Add(Chu("+", 36)); c.RegisterCallback<ClickEvent>(_ => MPick(() => forgePick = !forgePick)); HangAdd(gr, c, 12);
                }
            }
            if (forgePick)
            {
                B(H("Chọn món cống hiến, giá trị cao đứng trước"), 30, 452);
                var bag = g.C.Bag.FindAll(it => it != null && !gifts.Contains(it.Id)); bag.Sort((x, y) => TL.RefineValue(y).CompareTo(TL.RefineValue(x)));
                var box = MScroll("gift", 30, 490, 850, 96); var pr = Hang(12);
                for (int i = 0; i < bag.Count && i < 30; i++)
                {
                    var it = bag[i]; var id = it.Id;
                    var c = O(ItemArt.Of(it, true), Fmt.Num(TL.RefineValue(it)), false, false, false, 84, 84, 60); c.style.borderTopColor = c.style.borderBottomColor = c.style.borderLeftColor = c.style.borderRightColor = Theme.QCol(it.Q);
                    c.RegisterCallback<ClickEvent>(_ => MPick(() => { if (gifts.Count < TL.FORGE_GIFTS) gifts.Add(id); if (gifts.Count >= TL.FORGE_GIFTS) forgePick = false; })); HangAdd(pr, c, 12);
                }
                if (bag.Count == 0) pr.Add(X("Túi không còn trang bị."));
                box.Add(pr);
            }
            else
            {
                var cands = g.TlForgeCandidates(forgeSlot);
                B(H("Có thể ra"), 30, 452);
                var cr = B(Hang(10), 30, 490);
                for (int i = 0; i < cands.Count && i < 3; i++) { var tp = cands[i]; var c = O(ItemArt.Jx2IconOf(tp), null, false, false, false, 88, 88, 64); c.RegisterCallback<ClickEvent>(_ => MSay(tp.Name)); HangAdd(cr, c, 10); }
                if (cands.Count > 0) cr.Add(X(cands.Count > 3 ? $"{cands[0].Name} và {cands.Count - 1} mẫu khác" : cands[0].Name, CHU_X, true));
                else cr.Add(X("Món thường của game (chưa có mẫu JX2 hợp).", CHU_X, true));
                cr.style.width = 330;
                B(H("Điểm cống hiến"), 372, 452);
                B(Chu(Fmt.Num(pts), 32), 372, 490); B(X($"{gifts.Count}/{TL.FORGE_GIFTS} món, cộng vào tỷ lệ thành trước"), 460, 498);
            }
            // Tỷ lệ thành trước và sau cống hiến, tỷ lệ từng phẩm
            var (rate, qs) = g.TlForgeOdds(forgeTier, pts); var (rate0, _) = g.TlForgeOdds(forgeTier, 0);
            B(H("Tỷ lệ thành"), 30, 600); B(Chu($"{Fmt.Num(rate)}%", 32, XANH), 160, 593);
            B(X((pts > 0 ? $"trước là {Fmt.Num(rate0)}% · " : "") + $"{fd.Days} ngày xong"), 256, 602);
            var parts = new (double, string, string)[qs.Length];
            for (int k = 0; k < qs.Length; k++) parts[k] = (qs[k], ITEM_Q_COL[Math.Min(k, ITEM_Q_COL.Length - 1)], $"{Items.Q_NAME[k]} {Fmt.Num(Math.Round(qs[k] * 1000) / 10)}%");
            B(Phan(parts), 30, 648, 690);
            B(Chu("Mỗi 100 điểm cống hiến +1% tỷ lệ thành; đủ 100% thì dời phẩm chất lên, tối đa 50%. Đồ chế ra không khóa.", 19, CHU_LD, true), 30, 700, 690);
            var why = g.TlForgeWhy(forgeSlot, forgeTier, gifts);
            B(Nut("nut_ren", "Khai lò", () => MDo(() => { var r = g.TlForgeStart(forgeSlot, forgeTier, new List<double>(gifts)); if (r == null) { gifts.Clear(); forgePick = false; } return r; }, "Đã nhóm lò."), MSay, true, why), 752, 600);
        }

        /* ---------------- Chờ lấy (chưa có mẫu: nội dung bảng cũ) ---------------- */

        void KhiLay(Game g, TlState t)
        {
            B(Ten("Chờ lấy"), 30, 18);
            B(Ld("Đồ chế xong mà túi đầy thì nằm lại đây, lấy khi túi có chỗ."), 30, 66, 842);
            var grid = B(Luoi(842, 12), 30, 120);
            foreach (var it in t.Made)
            {
                var c = O(ItemArt.Of(it, true), null, false, false, false, 104, 104, 80); c.style.borderTopColor = c.style.borderBottomColor = c.style.borderLeftColor = c.style.borderRightColor = Theme.QCol(it.Q);
                var nm = Items.ItemName(it); c.RegisterCallback<ClickEvent>(_ => MSay(nm)); HangAdd(grid, c, 12);
            }
            if (t.Made.Count == 0) grid.Add(X("Chưa có đồ chờ lấy."));
            B(Nut("nut_tui", "Lấy", () => MDo(() => g.TlTakeMade(), "Đã cất vào túi đồ."), MSay, t.Made.Count > 0, t.Made.Count > 0 ? null : "Chưa có đồ chờ lấy."), 752, 600);
        }
    }
}
