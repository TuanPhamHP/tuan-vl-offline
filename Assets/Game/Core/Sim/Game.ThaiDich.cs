// Tiên Thiên Thái Dịch Hỗn Nguyên Công ở Trưởng lão Võ Lâm, Biện Kinh (Data/ThaiDich.cs; docs/thiet-ke/tiem-nang.md mục 6), theo
// jiuzhuan_head.lua của server: từ cấp 99, mỗi tuần một lần, nộp kinh nghiệm quy đổi và (từ lần thứ hai) 1 Thái Dịch Hỗn Nguyên Phổ, mỗi lần +5
// điểm tiềm năng, tối đa 100 lần (chủ dự án chốt 29/12/2026, server 10). Điểm này là điểm thưởng vĩnh viễn: PotTotal cộng vào nên tẩy điểm, trùng
// sinh, bái sư vẫn giữ. Đổi 1.000 Thái Dịch Hỗn Nguyên Công Đồ lấy 1 phổ (taiyihunyuangongtujian.lua), mở hộp, rương Thái Dịch Đồ. Không dùng RNG.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số lần đã luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công</summary>
        public double TdN => Math.Max(0, Math.Floor(C.Mats[ThaiDich.K_N]));
        /// <summary>Điểm tiềm năng Thái Dịch đã cộng cho nhân vật (mỗi lần ThaiDich.PTS điểm): tẩy điểm, trùng sinh, bái sư trả lại đúng số này</summary>
        public double TdPts() => Math.Min(ThaiDich.MAX, TdN) * ThaiDich.PTS;
        /// <summary>Số tuần (NangDong.WeekOf, đếm từ thứ Hai như GetWeekSequence(1, 0) của server) theo đồng hồ giờ thật của nhân vật</summary>
        double TdWeek() => NangDong.WeekOf(Economy.DayOf(C.Epoch));
        /// <summary>Tuần này đã luyện chưa</summary>
        public bool TdWeekDone() => C.Mats[ThaiDich.K_WEEK] == TdWeek() + 1;
        /// <summary>Lần luyện kế tiếp có cần nộp phổ không (từ lần thứ hai)</summary>
        public bool TdNeedPho() => TdN >= ThaiDich.FREE_N;
        /// <summary>Kinh nghiệm phải nộp ở cấp hiện tại (ThaiDich.Xp)</summary>
        public double TdXp() => ThaiDich.Xp(C.Lvl);

        /// <summary>Vì sao chưa luyện được (thứ tự xét như confirm_xiulian: cấp, số lần, kinh nghiệm, tuần, phổ); null là luyện được. near: phải đứng cạnh trưởng lão</summary>
        public string TdWhy(bool near = true)
        {
            if (near && !Near(ThaiDich.ROLE)) return $"Phải đứng gần {ThaiDich.NPC_NAME} ở Biện Kinh.";
            if (Testing != null) return "Đang thử võ công.";
            if (C.Lvl < ThaiDich.LVL) return ThaiDich.SAY_LOW;
            if (TdN >= ThaiDich.MAX) return string.Format(ThaiDich.WHY_FULL, Js.Grp(ThaiDich.MAX));
            double xp = TdXp(); if (C.Xp < xp) return string.Format(ThaiDich.WHY_XP, Js.Grp(xp));
            if (TdWeekDone()) return ThaiDich.WHY_WEEK;
            if (TdNeedPho() && GoodsAll(ThaiDich.PHO) < 1) return ThaiDich.WHY_PHO;
            return null;
        }

        /// <summary>Luyện một lần: trừ kinh nghiệm, (từ lần thứ hai) một phổ, ghi tuần, +ThaiDich.PTS điểm tiềm năng chưa cộng, báo toàn server</summary>
        public bool TdLuyen()
        {
            var why = TdWhy(); if (why != null) { Log(why, "bad"); return false; }
            var c = C; bool first = !TdNeedPho();
            if (!first) TakeGoods(ThaiDich.PHO, 1);
            c.Xp = Math.Max(0, c.Xp - TdXp());
            c.Mats[ThaiDich.K_N] = TdN + 1; c.Mats[ThaiDich.K_WEEK] = TdWeek() + 1;
            c.AttrPts += ThaiDich.PTS;
            if (first) Log(ThaiDich.SAY_FIRST, "info");
            Log(ThaiDich.SAY_OK + $" Đã luyện {Js.Grp(TdN)}/{Js.Grp(ThaiDich.MAX)} lần.", "good");
            Log(string.Format(ThaiDich.NEWS, c.Name), "ht");
            Refresh(); Rev++; return true;
        }

        /// <summary>Vì sao chưa đổi được 1.000 Thái Dịch Hỗn Nguyên Công Đồ lấy 1 phổ; null là đổi được</summary>
        public string TdDoiWhy() => GoodsAll(ThaiDich.DO) < ThaiDich.DOI_N ? ThaiDich.WHY_DOI : null;
        /// <summary>
        /// Đổi 1.000 tấm đồ lấy 1 Thái Dịch Hỗn Nguyên Phổ (dùng tấm đồ ở Túi đồ, hay nút ở Trưởng lão Võ Lâm): tấm khóa trừ trước, có tấm khóa nào
        /// thì phổ cũng khóa [Đ]
        /// </summary>
        public bool TdDoi()
        {
            var why = TdDoiWhy(); if (why != null) { Log(why, "bad"); return false; }
            bool locked = GoodsHave(ThaiDich.DO, true) >= 1;
            TakeGoods(ThaiDich.DO, ThaiDich.DOI_N); TdGive(ThaiDich.PHO, 1, locked);
            Log($"Dùng {Js.Grp(ThaiDich.DOI_N)} {ThaiDich.LOOKS[ThaiDich.DO].Name} đổi 1 {ThaiDich.LOOKS[ThaiDich.PHO].Name}.", "good");
            Rev++; return true;
        }
        void TdGive(string id, double n, bool locked) { var k = Shops.MatKey(id, locked); C.Mats[k] = Math.Max(0, C.Mats[k]) + n; }

        /* ---------------- Túi đồ ---------------- */

        /// <summary>Vì sao chưa dùng được món Thái Dịch ở Túi đồ; null là được</summary>
        string TdUseWhy(string id)
        {
            if (GoodsAll(id) < 1) return $"Không có {ThaiDich.LOOKS[id].Name} trong hành trang.";
            if (id == ThaiDich.DO) return TdDoiWhy();
            if (id == ThaiDich.PHO) return $"Nộp ở {ThaiDich.NPC_NAME} (Biện Kinh) khi luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công.";
            return null;
        }
        /// <summary>Dùng một món: tấm đồ đổi phổ; hộp, rương mở ra tấm đồ cùng trạng thái khóa (hộp mua ở Ngự Các khóa thì tấm đồ cũng khóa)</summary>
        bool TdUse(string id)
        {
            if (TdUseWhy(id) != null) return false;
            if (id == ThaiDich.DO) return TdDoi();
            double n = ThaiDich.BoxOf(id); if (!(n > 0)) return false;
            bool locked = GoodsHave(id, true) >= 1;
            TakeGoods(id, 1); TdGive(ThaiDich.DO, n, locked);
            Log($"Bạn nhận được {Js.Grp(n)} {ThaiDich.LOOKS[ThaiDich.DO].Name}.", "good");
            Rev++; return true;
        }
    }
}
