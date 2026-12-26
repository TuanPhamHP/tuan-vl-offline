// Trang sức đeo hông (docs/thiet-ke/thoi-trang.md mục 15, vòng T9): ngăn trang sức của Tủ áo mua bằng điểm Phong Hoa ba hạn, lấy ra, thu vào,
// quà tân thủ 100 điểm. Luật ở Data/TrangSuc.cs, bảng ở TrangSucData.cs. Sim không mở tủ áo, không mặc trang sức nên mốc không đổi.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        public double TsPoints => Math.Max(0, C.Mats?[TrangSuc.K_PTS] ?? 0);
        public bool TsOwned(int idx) => C.Mats != null && C.Mats[TrangSuc.KeyOrn(idx)] >= 1;

        /// <summary>Vì sao chưa mua được trang sức idx ở hạn mode (0 1 Tuần, 1 1 Tháng, 2 Vĩnh cửu); null là được</summary>
        public string TsBuyWhy(int idx, int mode)
        {
            var c = C; var x = TrangSuc.Orn(idx, ThoiTrang.BodyOf(c));
            if (x == null || mode < 0 || mode > 2) return "Ngăn trang sức không có món này.";
            double p = x.Sell[mode]; if (!(p > 0)) return "Món này không bán ở hạn " + ThoiTrang.SELL_NAME[mode] + ".";
            if (mode == 2 && TsOwned(idx)) return "Đã có món này trong ngăn trang sức.";
            if (TsPoints < p) return "Không đủ điểm Phong Hoa (cần " + Js.Num(p) + ").";
            if (Chars.BagFull(c)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Mua trang sức idx: trừ điểm Phong Hoa, nhận món đúng dáng vào túi (7, 30 ngày; Vĩnh cửu nhận bản 30 ngày và lưu vào ngăn như ngoại trang)</summary>
        public Item TsBuy(int idx, int mode)
        {
            if (TsBuyWhy(idx, mode) != null) return null;
            var c = C; var x = TrangSuc.Orn(idx, ThoiTrang.BodyOf(c)); double p = x.Sell[mode];
            c.Mats[TrangSuc.K_PTS] = TsPoints - p;
            double days = mode == 2 ? ThoiTrang.POP_DAYS : ThoiTrang.SELL_DAYS[mode];
            var it = TtGive(x.T, c.Epoch + days * ThoiTrang.DAY_MS, false);
            if (mode == 2) c.Mats[TrangSuc.KeyOrn(idx)] = 1;
            Log("Mua trang sức: " + Items.ItemName(it) + " (" + ThoiTrang.SELL_NAME[mode] + (mode == 2 ? ", đã lưu vào ngăn trang sức" : "") + "), hết " + Js.Num(p) + " điểm Phong Hoa.", "good");
            Rev++; return it;
        }
        public double TsPopCost(int idx) { var x = TrangSuc.Orn(idx, ThoiTrang.BodyOf(C)); return x == null ? 0 : TrangBiBo.Money(x.Pop); }
        public string TsPopWhy(int idx)
        {
            var c = C; if (TrangSuc.Orn(idx, ThoiTrang.BodyOf(c)) == null || !TsOwned(idx)) return "Ngăn trang sức chưa có món này.";
            if (Chars.BagFull(c)) return "Hành trang đã đầy.";
            if (c.Money < TsPopCost(idx)) return "Không đủ tiền (cần " + Economy.Money(TsPopCost(idx)) + ").";
            return null;
        }
        /// <summary>Lấy trang sức idx ra khỏi ngăn: trả PopPrice vàng, nhận bản hạn 30 ngày, khóa (như ngoại trang)</summary>
        public Item TsPop(int idx)
        {
            if (TsPopWhy(idx) != null) return null;
            var c = C; var x = TrangSuc.Orn(idx, ThoiTrang.BodyOf(c)); double k = TsPopCost(idx);
            c.Money -= k;
            var it = TtGive(x.T, c.Epoch + ThoiTrang.POP_DAYS * ThoiTrang.DAY_MS, false);
            Log("Lấy trang sức ra khỏi tủ: " + Items.ItemName(it) + " (hạn " + Js.Num(ThoiTrang.POP_DAYS) + " ngày), hết " + Economy.Money(k) + ".", "good");
            return it;
        }
        public string TsStoreWhy(Item it)
        {
            var c = C; if (it == null || !c.Bag.Contains(it) || !TrangSuc.IsSlot(it.Slot)) return "Chỉ thu được trang sức trong hành trang.";
            if (it.Exp != null) return "Vật phẩm này không phải là vật phẩm vĩnh cửu, không thể lưu trữ.";
            var x = TrangSuc.OrnOfT(it.T); if (x == null) return "Ngăn trang sức không thu món này.";
            if (TsOwned(x.Idx)) return "Đã thu thập món này rồi.";
            return null;
        }
        public bool TsStore(Item it)
        {
            if (TsStoreWhy(it) != null) return false;
            var c = C; var x = TrangSuc.OrnOfT(it.T);
            c.Bag.Remove(it); c.Mats[TrangSuc.KeyOrn(x.Idx)] = 1;
            Log("Thu vào ngăn trang sức: " + Items.ItemName(it) + ".", "good"); Rev++; return true;
        }
        /// <summary>Quà tân thủ 100 điểm Phong Hoa (newplayer_head.lua), một lần; gọi từ TtLogin nên sim, test không nhận</summary>
        void TsLogin()
        {
            var c = C; if (c.Mats[TrangSuc.K_QUA] >= 1) return;
            c.Mats[TrangSuc.K_QUA] = 1; c.Mats[TrangSuc.K_PTS] = TsPoints + TrangSuc.QUA_TAN_THU;
            Log("Quà tân thủ: " + Js.Num(TrangSuc.QUA_TAN_THU) + " điểm Phong Hoa, dùng ở ngăn Trang sức của Tủ áo.", "good");
        }
    }
}
