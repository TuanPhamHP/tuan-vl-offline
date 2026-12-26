// Dung Luyện (Data/DungLuyen.cs; docs/thiet-ke/dung-luyen.md mục 3): dung luyện một vị trí (gói inject của client), luyện nhanh mọi vị trí
// (InjectAll), tăng bậc (limitBreak). Không thất bại, không tốn tiền; kinh nghiệm thừa khi chạm cấp tối đa của bậc bị mất, món thừa giữ lại;
// món khóa dùng trước. Nguồn tạm: mỗi lần vượt xong phó bản hằng ngày rút một lần nhóm thưởng miễn phí Ly Đảo (RNG riêng)
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Vì sao chưa mở được Dung Luyện; null là mở được: đã vào phái, trùng sinh và cấp theo DungLuyen.OPEN_*</summary>
        public string DlOpenWhy()
        {
            var c = C;
            if (c.Sect == "tanthu") return "Cần gia nhập môn phái mới mở được Dung Luyện.";
            if (c.Rebirth < DungLuyen.OPEN_REBIRTH || c.Lvl < DungLuyen.OPEN_LVL)
                return $"Cần trùng sinh {Js.Num(DungLuyen.OPEN_REBIRTH)} lần và cấp {Js.Num(DungLuyen.OPEN_LVL)} mới mở được Dung Luyện.";
            return null;
        }
        public bool DlOpen => DlOpenWhy() == null;
        public int DlLvl(int p) => DungLuyen.Lvl(C, p);
        public int DlRank(int p) => DungLuyen.Rank(C, p);
        public double DlXp(int p) => DungLuyen.Xp(C, p);
        /// <summary>Cấp tối đa của bậc hiện tại ở vị trí p</summary>
        public int DlCap(int p) => DungLuyen.CapOf(p, DlRank(p));
        /// <summary>Kinh nghiệm còn thiếu tới cấp tối đa của bậc</summary>
        public double DlNeed(int p) => DungLuyen.NeedTo(p, DlLvl(p), DlXp(p), DlCap(p));
        double DlHave(string id) => GoodsHave(id, true) + GoodsHave(id, false);
        /// <summary>Số món id cần dùng ở vị trí p: min(số có, ⌈thiếu / kinh nghiệm mỗi món⌉)</summary>
        public double DlUseN(int p, string id)
        {
            double xp = 0; foreach (var (fid, x) in DungLuyen.PARTS[p].Feed[DlRank(p)]) if (fid == id) xp = x;
            if (xp <= 0) return 0;
            return Math.Min(Math.Floor(DlHave(id)), Math.Ceiling(DlNeed(p) / xp));
        }

        /// <summary>Vì sao chưa dung luyện được vị trí p bằng món id; null là được</summary>
        public string DlFeedWhy(int p, string id)
        {
            var w = DlOpenWhy(); if (w != null) return w;
            if (p < 0 || p >= DungLuyen.PARTS.Length) return "Chưa chọn vị trí.";
            if (DlLvl(p) >= DlCap(p)) return DlRank(p) >= DungLuyen.MAX_RANK ? "Vị trí này đã đạt cấp tối đa." : "Cần tăng bậc mới có thể tiếp tục dung luyện.";
            bool ok = false; foreach (var (fid, _) in DungLuyen.PARTS[p].Feed[DlRank(p)]) ok |= fid == id;
            if (!ok) return "Đạo cụ dung luyện đã chọn bị lỗi.";
            if (DlHave(id) < 1) return $"Không có {ItemLooks.Goods(id)?.Name ?? id}.";
            return null;
        }
        /// <summary>Dung luyện vị trí p bằng món id: dùng DlUseN món (khóa trước), cộng kinh nghiệm, tự lên cấp tới cấp tối đa của bậc</summary>
        public bool DlFeed(int p, string id)
        {
            if (DlFeedWhy(p, id) != null) return false;
            double n = DlUseN(p, id); if (n <= 0) return false;
            double xp = 0; foreach (var (fid, x) in DungLuyen.PARTS[p].Feed[DlRank(p)]) if (fid == id) xp = x;
            int l0 = DlLvl(p);
            TakeGoods(id, n); DlAddXp(p, n * xp);
            Log($"Dung luyện {DungLuyen.PARTS[p].Name}: dùng {Js.Num(n)} {ItemLooks.Goods(id)?.Name}" + (DlLvl(p) > l0 ? $", lên cấp {Js.Num(DlLvl(p))}." : "."), "good");
            Refresh(); Rev++; return true;
        }
        /// <summary>Cộng kinh nghiệm vào vị trí p: lên cấp mỗi khi đầy thanh, dừng ở cấp tối đa của bậc và bỏ phần dư</summary>
        void DlAddXp(int p, double add)
        {
            var m = C.Mats; int l = DlLvl(p), cap = DlCap(p); double xp = DlXp(p) + add;
            while (l < cap && xp >= DungLuyen.ExpOf(p, l + 1)) { xp -= DungLuyen.ExpOf(p, l + 1); l++; }
            if (l >= cap) xp = 0;
            m[DungLuyen.LvlKey(p)] = l; m[DungLuyen.XpKey(p)] = xp;
        }

        /// <summary>Luyện nhanh: mỗi vị trí chưa chạm cấp tối đa của bậc lấy nguyên liệu trong túi theo thứ tự 1, 5, 10 kinh nghiệm (món khóa trước) tới khi đủ. Trả số món đã dùng</summary>
        public double DlFeedAll()
        {
            if (DlOpenWhy() != null) return 0;
            double used = 0; var parts = new List<string>();
            var plan = DlFeedAllPlan();
            for (int p = 0; p < DungLuyen.PARTS.Length; p++)
            {
                int l0 = DlLvl(p); double pu = 0;
                foreach (var (pp, fid, n, x) in plan) { if (pp != p) continue; TakeGoods(fid, n); DlAddXp(p, n * x); pu += n; }
                if (pu > 0) { used += pu; parts.Add($"{DungLuyen.PARTS[p].Name} {Js.Num(pu)} món" + (DlLvl(p) > l0 ? $" (cấp {Js.Num(DlLvl(p))})" : "")); }
            }
            if (used > 0) { Log("Luyện nhanh: " + string.Join(", ", parts) + ".", "good"); Refresh(); Rev++; }
            return used;
        }
        /// <summary>
        /// Món luyện nhanh sẽ dùng (bảng xác nhận lần hai của client): mỗi vị trí chưa chạm trần bậc, theo thứ tự 1, 5, 10 kinh nghiệm, đủ tới cấp tối
        /// đa của bậc. Mỗi dòng: vị trí, món, số, kinh nghiệm mỗi cái. Không đổi state
        /// </summary>
        public List<(int Part, string Id, double N, double Xp)> DlFeedAllPlan()
        {
            var r = new List<(int, string, double, double)>(); if (DlOpenWhy() != null) return r;
            for (int p = 0; p < DungLuyen.PARTS.Length; p++)
            {
                if (DlLvl(p) >= DlCap(p)) continue;
                double need = DlNeed(p);
                foreach (var (fid, x) in DungLuyen.PARTS[p].Feed[DlRank(p)])
                {
                    if (need <= 0) break;
                    double n = Math.Min(Math.Floor(DlHave(fid)), Math.Ceiling(need / x)); if (n <= 0) continue;
                    r.Add((p, fid, n, x)); need -= n * x;
                }
            }
            return r;
        }
        /// <summary>Vì sao luyện nhanh không dùng được món nào; null là có ít nhất một vị trí nhận được nguyên liệu</summary>
        public string DlFeedAllWhy()
        {
            var w = DlOpenWhy(); if (w != null) return w;
            bool open = false;
            for (int p = 0; p < DungLuyen.PARTS.Length; p++)
            {
                if (DlLvl(p) >= DlCap(p)) continue; open = true;
                foreach (var (fid, _) in DungLuyen.PARTS[p].Feed[DlRank(p)]) if (DlHave(fid) >= 1) return null;
            }
            return open ? "Trong túi không có nguyên liệu dung luyện." : "Tất cả vị trí đều cần tăng bậc.";
        }

        /// <summary>Vì sao chưa tăng bậc vị trí p; null là được: đã đạt cấp tối đa của bậc, còn bậc, đủ ba vật liệu</summary>
        public string DlRankUpWhy(int p)
        {
            var w = DlOpenWhy(); if (w != null) return w;
            if (p < 0 || p >= DungLuyen.PARTS.Length) return "Chưa chọn vị trí.";
            if (DlRank(p) >= DungLuyen.MAX_RANK) return "Vị trí này đã đạt bậc tối đa.";
            if (DlLvl(p) < DlCap(p)) return $"Cần đạt cấp {Js.Num(DlCap(p))} mới tăng bậc được.";
            foreach (var (id, n) in DungLuyen.PARTS[p].Up[DlRank(p)])
                if (DlHave(id) < n) return $"Thiếu {Js.Num(n - DlHave(id))} {ItemLooks.Goods(id)?.Name ?? id}.";
            return null;
        }
        /// <summary>Tăng bậc vị trí p: trừ ba vật liệu (khóa trước), mở 10 cấp tiếp theo; luôn thành công</summary>
        public bool DlRankUp(int p)
        {
            if (DlRankUpWhy(p) != null) return false;
            foreach (var (id, n) in DungLuyen.PARTS[p].Up[DlRank(p)]) TakeGoods(id, n);
            C.Mats[DungLuyen.RankKey(p)] = DlRank(p) + 1;
            Log($"Tăng bậc {DungLuyen.PARTS[p].Name} lên bậc {Js.Num(DlRank(p))}: dung luyện tiếp tới cấp {Js.Num(DlCap(p))}.", "good");
            Rev++; return true;
        }

        /* ---------- Nguồn tạm: thưởng miễn phí Ly Đảo khi vượt phó bản hằng ngày ---------- */
        Rng dlRng;
        /// <summary>RNG riêng của Dung Luyện (rút thưởng Ly Đảo), để không lệch chuỗi ngẫu nhiên chiến đấu</summary>
        Rng DlRng => dlRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2f9b41d3);
        /// <summary>
        /// Một lần rút nhóm "Thưởng miễn phí Ly Đảo (Thường)" (award 384 LD_free của client, trọng số trên 1.000.000) khi vượt xong phó bản hằng
        /// ngày, chỉ khi đã mở Dung Luyện. Món ngoài hệ Dung Luyện của nhóm (Tu Chân Yếu Quyết, túi đá quý, mảnh thú cưỡi…) không cho ở đây
        /// </summary>
        public void DlDungeonDraw(string from)
        {
            if (DlOpenWhy() != null || Testing != null) return;
            double r = DlRng.Next() * 1000000, acc = 0;
            foreach (var (id, n, w) in DungLuyen.LD_FREE)
            {
                acc += w; if (r >= acc) continue;
                var k = Shops.MatKey(id, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
                Log($"{from}: thưởng Ly Đảo {Js.Num(n)} {ItemLooks.Goods(id)?.Name}.", "good"); Rev++;
                return;
            }
        }
    }
}
