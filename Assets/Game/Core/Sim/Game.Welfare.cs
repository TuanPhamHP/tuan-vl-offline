// Phúc Lợi, mục Quà Online (dữ liệu ở Data/Welfare.cs, thiết kế ở docs/thiet-ke/phuc-loi.md): Runtime cộng số giây game đang mở và đang
// chạy vào bộ đếm trong ngày (AddOnline), người chơi bấm nhận quà từng mốc (ClaimOnline). Trạng thái nằm ở bốn khóa của c.Mats nên không
// đổi cấu trúc Char. Sim và auto không gọi các lệnh này, nên kết quả sim không đổi.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Qua ngày (GMT+7 theo đồng hồ của nhân vật) thì số giây online và các mốc đã nhận về 0; true là vừa đổi ngày</summary>
        bool WelfareDay()
        {
            var c = C; if (c.Mats == null) c.Mats = new JsMap<double>();
            var m = c.Mats; double day = Economy.DayOf(c.Epoch);
            if (m[Welfare.K_DAY] == day) return false;
            m[Welfare.K_DAY] = day; m[Welfare.K_ONLINE] = 0; m[Welfare.K_CLAIMED] = 0; if (m[Welfare.K_AT] != 0) m[Welfare.K_AT] = 0;
            return true;
        }

        /// <summary>
        /// Cộng dt giây thật game đang mở vào thời gian online của hôm nay. Runtime gọi mỗi khung hình; thời gian chạy bù lúc vắng mặt
        /// không được cộng. dt không dương hoặc không phải số thì bỏ qua. Nhận được số lớn (công cụ chụp ảnh giả số phút), tổng kẹp ở
        /// một ngày. Chỉ tăng Rev khi qua ngày hoặc có mốc vừa mở, để bảng không dựng lại mỗi khung.
        /// </summary>
        public void AddOnline(double dt)
        {
            if (!(dt > 0) || double.IsInfinity(dt)) return;
            // Tu vi Mật Tịch cũng chỉ tích khi đang mở game (Game.Book.cs)
            TuViOnline(dt);
            bool turned = WelfareDay(); var m = C.Mats;
            double a = Math.Max(0, m[Welfare.K_ONLINE]); if (double.IsNaN(a)) a = 0;
            double b = Math.Min(Welfare.ONLINE_MAX, a + dt); m[Welfare.K_ONLINE] = b;
            // Việc Năng động "online trong ngày" đếm theo phút đã online
            NdTo(NangDong.ONLINE, b / 60);
            // Túi Quà Võ Lâm (Game.TuiQua.cs): xét hết hạn khi mở game, qua ngày; online đủ 60 phút trong ngày thì nhận 5 túi
            TqTick();
            if (a < TuiQua.ONLINE_MIN * 60 && b >= TuiQua.ONLINE_MIN * 60) TqGive(TuiQua.ONLINE_N, "Online " + Js.Grp(TuiQua.ONLINE_MIN) + " phút");
            // Sự kiện tháng (Game.SuKienThang.cs): xét sang tháng như Túi Quà; online 60 phút trong ngày nhận Hộp Quà Sự Kiện
            SktTick();
            // Võ Lâm Bảo Hạp (Game.NgoiSao.cs): online đủ 3 phút nhận 1 hộp, tối đa 100 hộp mỗi ngày
            BhOnline(dt);
            if (a < TuiQua.ONLINE_MIN * 60 && b >= TuiQua.ONLINE_MIN * 60) SktGive(SuKienThang.SRC_ONLINE, "Online " + Js.Grp(TuiQua.ONLINE_MIN) + " phút");
            // Thần Tài Bảo Rương (Game.ThanTai.cs): mỗi giờ online trong ngày một Mộc Rương
            TtbOnline();
            bool opened = false;
            foreach (var gift in Welfare.ONLINE) { double need = gift.Minutes * 60; if (a < need && b >= need) opened = true; }
            if (turned || opened) Rev++;
        }

        /// <summary>Số giây đã online hôm nay (đã qua ngày mà chưa cộng lần nào thì là 0)</summary>
        public double OnlineToday()
        {
            var m = C.Mats; if (m == null || m[Welfare.K_DAY] != Economy.DayOf(C.Epoch)) return 0;
            double s = m[Welfare.K_ONLINE]; return s > 0 ? s : 0;
        }

        /// <summary>Trạng thái mốc i của Quà Online: Welfare.LOCKED, READY hoặc CLAIMED; chỉ số lạ trả LOCKED</summary>
        public int WelfareState(int i)
        {
            if (i < 0 || i >= Welfare.ONLINE.Length) return Welfare.LOCKED;
            var m = C.Mats; bool today = m != null && m[Welfare.K_DAY] == Economy.DayOf(C.Epoch);
            if (today && (((long)m[Welfare.K_CLAIMED] >> i) & 1) == 1) return Welfare.CLAIMED;
            return OnlineToday() >= Welfare.ONLINE[i].Minutes * 60 ? Welfare.READY : Welfare.LOCKED;
        }

        /// <summary>Số quà đang chờ nhận (chấm đỏ trên icon Phúc Lợi)</summary>
        public int WelfareReady()
        {
            int n = 0; for (int i = 0; i < Welfare.ONLINE.Length; i++) if (WelfareState(i) == Welfare.READY) n++;
            return n;
        }

        /// <summary>Kinh nghiệm mốc i sẽ cho nếu nhận lúc này (theo cấp hiện tại; cấp tối đa thì 0)</summary>
        public double OnlineXp(int i) => Welfare.OnlineXp(i, C.Lvl);

        /// <summary>Nhận quà mốc i: mỗi mốc một lần mỗi ngày, chỉ khi đã đủ giờ. true là đã cộng thưởng, ghi một dòng nhật ký và tăng Rev</summary>
        public bool ClaimOnline(int i)
        {
            WelfareDay();
            if (WelfareState(i) != Welfare.READY) return false;
            var c = C; var gift = Welfare.ONLINE[i]; double xp = OnlineXp(i);
            c.Mats[Welfare.K_CLAIMED] = (long)c.Mats[Welfare.K_CLAIMED] | (1L << i);
            // Giờ nhận: phút trong ngày theo đồng hồ GMT+7 của nhân vật, cộng 1 để 0 nghĩa là chưa ghi
            long minute = (long)Math.Floor((c.Epoch + Economy.TZ_OFFSET_H * 3600e3) % 86400e3 / 60e3); if (minute < 0) minute += 1440;
            long mask = (1L << Welfare.AT_BITS) - 1; int sh = i * Welfare.AT_BITS;
            c.Mats[Welfare.K_AT] = ((long)c.Mats[Welfare.K_AT] & ~(mask << sh)) | (((minute + 1) & mask) << sh);
            c.LsK += gift.LsK; c.LsT += gift.LsT;
            string what = "";
            if (xp > 0) what += Js.Grp(xp) + " kinh nghiệm, ";
            what += Js.Grp(gift.LsK) + " linh thạch khóa";
            if (gift.LsT > 0) what += ", " + Js.Grp(gift.LsT) + " linh thạch";
            // Hạt giống tặng kèm vào hành trang, bản khóa như linh thạch khóa
            if (gift.Seed != null && gift.SeedN > 0) { string sk = Shops.MatKey(gift.Seed, true); c.Mats[sk] = c.Mats[sk] + gift.SeedN; what += ", " + Js.Grp(gift.SeedN) + " hạt " + ItemLooks.Goods(gift.Seed).Name; }
            // Hộp nguyên liệu sự kiện (chủ dự án 27/12/2026)
            if (gift.Boxes > 0 && SktGiveN(gift.Boxes, null) > 0) what += ", " + Js.Num(gift.Boxes) + " " + SuKienThang.LOOKS[SuKienThang.HOP].Name;
            Log("Quà Online " + Js.Grp(gift.Minutes) + " phút: nhận " + what + ".", "good");
            if (xp > 0) GainXp(xp);
            Rev++; return true;
        }

        /// <summary>Giờ đã nhận mốc i hôm nay, tính bằng phút trong ngày theo GMT+7 (0 tới 1439); chưa nhận, hoặc save cũ chưa ghi giờ, thì −1</summary>
        public int OnlineClaimedAt(int i)
        {
            if (WelfareState(i) != Welfare.CLAIMED) return -1;
            long v = ((long)C.Mats[Welfare.K_AT] >> (i * Welfare.AT_BITS)) & ((1L << Welfare.AT_BITS) - 1);
            return v >= 1 && v <= 1440 ? (int)v - 1 : -1;
        }

        /// <summary>Nhận mọi mốc đang chờ (nút "Nhận hết"), theo thứ tự mốc; trả số mốc vừa nhận. Mỗi mốc vẫn ghi một dòng nhật ký như nhận lẻ</summary>
        public int ClaimOnlineAll()
        {
            int n = 0; for (int i = 0; i < Welfare.ONLINE.Length; i++) if (ClaimOnline(i)) n++;
            return n;
        }
    }
}
