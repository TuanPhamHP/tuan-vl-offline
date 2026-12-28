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
    /// Màn Kho (tieu-the-gioi-2.md mục 8, mẫu 3): thẻ Kho (lọc Tất cả, Dược, Đan, Khoáng, Sản vật; lưới ô; món đang chọn với Uống, Lấy,
    /// Luyện, Bán), Quầy hạt (mua hạt, tự mua hạt khi hết) và Nâng cấp. Giá bán, bản nguyên luyện hóa đọc từ TlSellGain, TlRefineStoreGain
    /// (đã tính cấp Kho). Lệnh giữ như bảng cũ: TlTakeOut, UseGoods, TlRefineStore, TlSell, TlBuySeed, TlSetAutoBuy.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Bộ lọc của thẻ Kho: tat, duoc, dan, khoang, sv</summary>
        string khoLoc = "tat";
        /// <summary>Nhóm lọc của một khóa kho</summary>
        static string KhoNhom(string key)
        {
            if (key.StartsWith("kh_")) return "khoang";
            if (key.StartsWith("sv_")) return "sv";
            var (id, _) = TL.Split(key); return TL.Crop(id) != null ? "duoc" : "dan";
        }

        void ManKho(Game g, TlState t)
        {
            mTitle = "Kho";
            var tb = ManTabs(("kho", "nut_tui", "Kho", null), ("hat", "hat_thanh_linh_thao", "Quầy hạt", null), TheNang(g, "kho"));
            ManCanh("trong_kho");
            var keys = t.Store.Keys(); keys.RemoveAll(k => k.StartsWith("hat_") || t.Store[k] < 1); keys.Sort(string.CompareOrdinal);
            double all = 0; foreach (var k in keys) all += t.Store[k];
            ManNhanCanh(null, $"{Fmt.Num(all)} món");
            if (tb == "nang") { ManNangCap(g, t, "kho"); return; }
            if (tb == "hat") { KhoHat(g, t); return; }
            var lr = B(Hang(14), 30, 22);
            foreach (var (id, icon, label) in new[] { ("tat", "nut_tui", "Tất cả"), ("duoc", "duoc_thanh_linh_thao", "Dược"), ("dan", "dan_huyet_khi_dan", "Đan"), ("khoang", "kh_tu_kim", "Khoáng"), ("sv", "sv_loc_nhung", "Sản vật") })
            {
                var k = id; HangAdd(lr, Loc(icon, label, khoLoc == id, () => MPick(() => khoLoc = k)), 14);
            }
            var shown = khoLoc == "tat" ? keys : keys.FindAll(k => KhoNhom(k) == khoLoc);
            if (selKey == null || t.Store[selKey] < 1 || !shown.Contains(selKey)) selKey = shown.Count > 0 ? shown[0] : null;
            var box = MScroll("kho", 30, 92, 850, 424); var grid = Luoi(842, 12);
            foreach (var k in shown)
            {
                var kk = k; var c = O(ArtOf(k), Fmt.Num(t.Store[k]), k == selKey, false, false, 94, 94, 70);
                c.RegisterCallback<ClickEvent>(_ => MPick(() => selKey = kk)); HangAdd(grid, c, 12);
            }
            for (int i = shown.Count; i < 32; i++) HangAdd(grid, O(null, null, false, false, false, 94, 94), 12);
            box.Add(grid);
            B(Hop(), 28, 530, 842, 212);
            if (selKey == null) { B(X(keys.Count == 0 ? "Kho còn trống: thu hoạch, hái thuốc, luyện đan rồi đồ sẽ về đây." : "Nhóm này chưa có món nào.", CHU_X, true), 52, 560, 780); return; }
            var key2 = selKey; double have = t.Store[key2], sell = g.TlSellGain(key2, have), rv = g.TlRefineStoreGain(key2, have);
            var (rid, q) = TL.Split(key2); var rd = TL.Recipe(rid);
            B(Pic(ArtOf(key2), 130, 116), 48, 550);
            var hr = B(Hang(16), 196, 540); hr.style.alignItems = Align.FlexEnd; HangAdd(hr, Chu(TL.ItemName(key2), 34), 16);
            string alt = rd?.Alt ?? TL.Crop(rid)?.Alt ?? (key2.StartsWith("kh_") ? TL.Ore(key2.Substring(3))?.Alt : null);
            string qn = q < 0 ? null : rd != null ? TL.QUALS[Math.Min(q, TL.QUALS.Length - 1)].Name : TL.Crop(rid) != null ? TL.GRADES[Math.Min(q, TL.GRADES.Length - 1)].Name : null;
            var sub = X(string.Join(" · ", Array.FindAll(new[] { alt, qn, $"có {Fmt.Num(have)}" }, s => s != null))); sub.style.marginBottom = 5; hr.Add(sub);
            var col = B(new VisualElement { pickingMode = PickingMode.Ignore }, 196, 588, 290);
            if (rd?.Use != null) col.Add(Chu(TL.UseLine(TL.BagId(rid, Math.Max(0, q))).Replace("Dùng: ", ""), 20, XANH, true));
            string lore = rd?.Lore ?? TL.Crop(rid)?.Lore ?? (key2.StartsWith("kh_") ? TL.Ore(key2.Substring(3))?.Lore : key2.StartsWith("sv_") ? TL.Good(key2.Substring(3))?.Lore : null);
            if (lore != null) col.Add(Chu(lore, 19, CHU_LD, true));
            col.Add(Chu((sell > 0 ? $"Bán hết {Fmt.Num(sell)} nguyên khí" : "Không bán được") + (rv > 0 ? $", luyện +{Fmt.Num(rv)} bản nguyên" : ""), 19, CHU_X, true));
            bool bag = rd?.Use != null && Array.IndexOf(TL.BAG_RECIPES, rid) >= 0;
            string noBag = bag ? null : "Món này không lấy ra túi được.";
            B(Nut("nut_uong", "Uống", () => MDo(() => { var r = g.TlTakeOut(key2, 1); if (r != null) return r; return g.UseGoods(TL.BagId(rid, q)) ? null : g.UseGoodsWhy(TL.BagId(rid, q)); }, "Đã dùng."), MSay, bag, noBag, null, true), 496, 616);
            B(Nut("nut_tui", "Lấy", () => MDo(() => g.TlTakeOut(key2, have), "Đã cất vào túi đồ."), MSay, false, noBag, null, true), 588, 616);
            B(Nut("nut_luyen", "Luyện", () => MDo(() => g.TlRefineStore(key2, have), $"Bản nguyên +{Fmt.Num(rv)}."), MSay, false, rv > 0 ? null : "Món này không luyện hóa được.", null, true), 680, 616);
            bool armed = mConfirm == "ban_" + key2;
            B(Nut("nut_ban", armed ? "Chắc?" : "Bán", () =>
            {
                if (!armed) { mConfirm = "ban_" + key2; MSay($"Bấm lần nữa: bán hết được {Fmt.Num(sell)} nguyên khí"); mRev = -1; }
                else MDo(() => g.TlSell(key2, have));
            }, MSay, armed, sell > 0 ? null : "Món này không bán được.", null, true), 772, 616);
        }

        /* ---------------- Quầy hạt (chưa có mẫu: nội dung bảng cũ) ---------------- */

        void KhoHat(Game g, TlState t)
        {
            B(Ten("Quầy hạt"), 30, 14); B(X("Mua hạt bằng nguyên khí, mỗi lần 5 hạt"), 220, 28);
            int i = 0;
            foreach (var cd in TL.CROPS)
            {
                if (cd.MinLvl > t.Lvl) continue; var key = TL.SeedKey(cd.Id); var cid = cd.Id;
                var box = B(Hop(), 28 + (i % 4) * 214, 74 + (i / 4) * 222, 202, 210); i++;
                box.Add(At(Hinh(key, 84, 84), 59, 8));
                var nm = Chu(cd.Name, 22); nm.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(nm, 0, 94, 196));
                var hv = X($"có {Fmt.Num(t.Store[key])} hạt"); hv.style.unityTextAlign = TextAnchor.MiddleCenter; box.Add(At(hv, 0, 124, 196));
                box.Add(At(Loc(null, $"Mua 5 · {Fmt.Num(cd.Seed * 5)}", false, () => MDo(() => g.TlBuySeed(cid, 5), $"Đã mua 5 hạt {cd.Name}."), null, 44), 22, 156));
            }
            B(X("Linh thú tự mua hạt khi hết (trồng lại theo lệnh của ô)", CHU_X, true), 30, 650, 560);
            B(Nut("hat_thanh_linh_thao", t.AutoBuy ? "Tự mua: bật" : "Tự mua: tắt", () => MDo(() => { g.TlSetAutoBuy(!t.AutoBuy); return null; }), MSay, t.AutoBuy), 752, 628);
        }
    }
}
