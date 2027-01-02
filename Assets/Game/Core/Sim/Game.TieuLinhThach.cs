// Phúc Lợi, mục Tiêu Linh Thạch (docs/thiet-ke/phuc-loi.md mục 8, dữ liệu ở Data/TieuLinhThach.cs; chủ dự án chốt 29/12/2026): chỉ linh
// thạch thường tiêu ở Ngự Các mới được đếm (như bộ đếm vfs_main_callback của server), một lần tiêu cộng vào bộ đếm ngày và bộ đếm tháng.
// Đủ mốc thì người chơi bấm nhận; mốc tháng 20.000 và 50.000 chọn một thú cưỡi hiếm vĩnh viễn, có đủ cả nhóm thì ra Mảnh Thú Cưỡi. Qua
// ngày, qua tháng thì quà đã đạt mà chưa nhận tự vào hành trang (thú chưa chọn thì lấy con đầu tiên chưa có) rồi bộ đếm về 0. Trạng thái
// ở Char.Tlt (save bản 29). Auto không bấm nhận; auto gần như không tiêu linh thạch thường nên mốc sim không đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Bộ đếm của nhân vật, dựng khi thiếu (save cũ dị dạng)</summary>
        SpendState TltS => C.Tlt ??= new SpendState();

        /// <summary>Đã mở mục Tiêu Linh Thạch (từ TieuLinhThach.OPEN_LVL)</summary>
        public bool TltOpen => C.Lvl >= TieuLinhThach.OPEN_LVL;

        /// <summary>Tháng hiện tại theo GMT+7 của đồng hồ nhân vật (năm × 12 + tháng)</summary>
        double TltMonthNow => MonthOf(C.Epoch);

        /// <summary>
        /// Qua ngày thì quà ngày đã đạt mà chưa nhận tự vào hành trang, rồi bộ đếm ngày và các mốc ngày về 0; qua tháng thì cũng vậy với mốc
        /// tháng. Tick gọi khi ngày đổi; lệnh tiêu, nhận gọi trước khi đọc bộ đếm. Bộ đếm chưa từng đặt (ngày 0) thì chỉ đặt ngày, tháng
        /// </summary>
        void TltRoll()
        {
            var t = TltS; double day = Economy.DayOf(C.Epoch), mo = TltMonthNow;
            if (t.Day != day)
            {
                if (t.Day != 0) TltAuto(false);
                // Chỉ tăng Rev khi bảng có gì đổi, để nhịp qua ngày của sim không thêm lượt dựng lại
                if (t.DaySpent != 0 || t.DayClaim != 0) Rev++;
                t.Day = day; t.DaySpent = 0; t.DayClaim = 0;
            }
            if (t.Month != mo)
            {
                if (t.Month != 0) TltAuto(true);
                if (t.MonthSpent != 0 || t.MonthClaim != 0) Rev++;
                t.Month = mo; t.MonthSpent = 0; t.MonthClaim = 0;
            }
        }

        /// <summary>Trao mọi mốc đã đạt mà chưa nhận của kỳ vừa qua theo số đã ghi (chưa đưa về 0), kèm một dòng nhật ký mỗi mốc</summary>
        void TltAuto(bool month)
        {
            var t = TltS; var gs = TieuLinhThach.Of(month); double spent = month ? t.MonthSpent : t.DaySpent, bits = month ? t.MonthClaim : t.DayClaim;
            for (int i = 0; i < gs.Length; i++)
                if (spent >= gs[i].At && (((long)bits >> i) & 1) == 0) TltGive(month, i, TltFirstFree(gs[i].Mounts), true);
        }

        /// <summary>
        /// Đếm linh thạch thường vừa tiêu ở Ngự Các (BuyGoods gọi sau khi trừ). Dưới cấp mở, Thử võ công hay số không dương thì bỏ qua.
        /// Vượt mốc nào thì ghi một dòng nhật ký nhắc vào Phúc Lợi nhận quà
        /// </summary>
        void TltSpend(double n)
        {
            if (!(n > 0) || double.IsInfinity(n) || !TltOpen || Testing != null) return;
            TltRoll(); var t = TltS;
            double d0 = t.DaySpent, m0 = t.MonthSpent; t.DaySpent = d0 + n; t.MonthSpent = m0 + n;
            foreach (var gf in TieuLinhThach.DAY)
                if (d0 < gf.At && t.DaySpent >= gf.At) Log($"Hôm nay đã tiêu đủ {Js.Grp(gf.At)} linh thạch, vào Phúc Lợi nhận quà Tiêu Linh Thạch.", "good");
            foreach (var gf in TieuLinhThach.MONTH)
                if (m0 < gf.At && t.MonthSpent >= gf.At) Log($"Tháng này đã tiêu đủ {Js.Grp(gf.At)} linh thạch, vào Phúc Lợi nhận quà Tiêu Linh Thạch.", "good");
            Rev++;
        }

        /// <summary>Chỉ cho test và công cụ chụp: đếm n linh thạch như vừa tiêu ở Ngự Các</summary>
        public void TltTestSpend(double n) => TltSpend(n);

        /// <summary>Số linh thạch đã tiêu hôm nay (month false) hay tháng này; đã qua kỳ mà chưa đếm lần nào thì 0</summary>
        public double TltSpent(bool month)
        {
            var t = C.Tlt; if (t == null) return 0;
            return month ? (t.Month == TltMonthNow ? Math.Max(0, t.MonthSpent) : 0) : (t.Day == Economy.DayOf(C.Epoch) ? Math.Max(0, t.DaySpent) : 0);
        }

        /// <summary>Trạng thái mốc i (TieuLinhThach.LOCKED, READY, CLAIMED) của tab ngày hay tháng; chưa mở mục thì LOCKED</summary>
        public int TltState(bool month, int i)
        {
            var gs = TieuLinhThach.Of(month); if (i < 0 || i >= gs.Length) return TieuLinhThach.LOCKED;
            var t = C.Tlt;
            bool now = t != null && (month ? t.Month == TltMonthNow : t.Day == Economy.DayOf(C.Epoch));
            if (now && (((long)(month ? t.MonthClaim : t.DayClaim) >> i) & 1) == 1) return TieuLinhThach.CLAIMED;
            return TltOpen && TltSpent(month) >= gs[i].At ? TieuLinhThach.READY : TieuLinhThach.LOCKED;
        }

        /// <summary>Số mốc chờ nhận của một tab</summary>
        public int TltReadyOf(bool month)
        {
            if (!TltOpen) return 0; int n = 0; var gs = TieuLinhThach.Of(month);
            for (int i = 0; i < gs.Length; i++) if (TltState(month, i) == TieuLinhThach.READY) n++;
            return n;
        }

        /// <summary>Số mốc chờ nhận ở cả hai tab (chấm đỏ của icon Phúc Lợi và của tab)</summary>
        public int TltReady() => TltReadyOf(false) + TltReadyOf(true);

        /// <summary>Kinh nghiệm mốc này cho nếu nhận lúc này: hệ số nhân cấp, không dưới mức tối thiểu, nhân Welfare.XpLvlMul và XpK của mốc; cấp tối đa thì 0</summary>
        public double TltXp(TltGift gift) => C.Lvl >= World.LEVEL_MAX || !(gift.XpPerLvl > 0) ? 0 : Math.Max(gift.XpMin, gift.XpPerLvl * C.Lvl) * Welfare.XpLvlMul(C.Lvl) * gift.XpK;

        /// <summary>Đã có con này vĩnh viễn (bản có hạn của ngựa trùng sinh, Mã Bài không tính là có)</summary>
        public bool TltHasMount(string id) => HasMount(id) && MountExpire(id) == null;

        /// <summary>Con đầu tiên của nhóm chưa có vĩnh viễn; null khi nhóm trống hay đã có đủ (mốc đó ra Mảnh Thú Cưỡi)</summary>
        public string TltFirstFree(string[] group)
        {
            if (group == null) return null;
            foreach (var id in group) if (Mounts.Get(id) != null && !TltHasMount(id)) return id;
            return null;
        }

        /// <summary>
        /// Vì sao chưa nhận được mốc i với con thú chọn mount; null là nhận được. Mốc thú: có đủ cả nhóm thì không cần chọn (ra Mảnh Thú
        /// Cưỡi), không thì phải chọn một con trong nhóm mà chưa có vĩnh viễn
        /// </summary>
        public string TltClaimWhy(bool month, int i, string mount)
        {
            if (!TltOpen) return "Tiêu Linh Thạch mở từ cấp " + Js.Grp(TieuLinhThach.OPEN_LVL) + ".";
            int st = TltState(month, i);
            if (st == TieuLinhThach.CLAIMED) return "Đã nhận quà mốc này.";
            if (st != TieuLinhThach.READY) return "Chưa tiêu đủ linh thạch.";
            var gift = TieuLinhThach.Of(month)[i];
            if (gift.Mounts == null || TltFirstFree(gift.Mounts) == null) return null;
            if (mount == null) return "Chọn một thú cưỡi trước.";
            if (Array.IndexOf(gift.Mounts, mount) < 0 || Mounts.Get(mount) == null) return "Thú cưỡi này không thuộc nhóm " + gift.Group + ".";
            if (TltHasMount(mount)) return "Đã có " + Mounts.Get(mount).Name + ".";
            return null;
        }

        /// <summary>Nhận thưởng mốc i (một lần mỗi ngày hay mỗi tháng); mount là con thú chọn ở mốc thú. true là đã trao, ghi nhật ký, tăng Rev</summary>
        public bool TltClaim(bool month, int i, string mount = null)
        {
            TltRoll();
            if (TltClaimWhy(month, i, mount) != null) return false;
            TltGive(month, i, mount, false);
            return true;
        }

        /// <summary>Nhận mọi mốc chờ của một tab, bỏ qua mốc còn phải chọn thú; trả số mốc đã nhận</summary>
        public int TltClaimAll(bool month)
        {
            TltRoll(); int n = 0; var gs = TieuLinhThach.Of(month);
            for (int i = 0; i < gs.Length; i++) if (TltClaimWhy(month, i, null) == null && TltClaim(month, i)) n++;
            return n;
        }

        /// <summary>
        /// Trao thưởng mốc i và đánh dấu đã nhận: kinh nghiệm qua GainXp, linh thạch khóa, món hàng bản khóa vào hành trang, thú cưỡi vĩnh viễn
        /// (đang có bản có hạn thì bỏ hạn) hoặc Mảnh Thú Cưỡi bản khóa khi đã đủ nhóm, Hộp Hên Xui không khóa. auto là trao lúc làm mới kỳ
        /// </summary>
        void TltGive(bool month, int i, string mount, bool auto)
        {
            var c = C; var t = TltS; var gift = TieuLinhThach.Of(month)[i];
            if (c.Mats == null) c.Mats = new JsMap<double>();
            if (month) t.MonthClaim = (long)t.MonthClaim | (1L << i); else t.DayClaim = (long)t.DayClaim | (1L << i);
            var got = new List<string>(); double xp = TltXp(gift);
            if (gift.Mounts != null)
            {
                string pick = TltFirstFree(gift.Mounts) == null ? null : mount;
                if (pick != null && !TltHasMount(pick))
                {
                    if (!HasMount(pick)) GainMount(pick, false);
                    else { var tag = MountTagOf(pick); if (tag != null) { tag.Exp = null; CleanTag(pick); } }
                    got.Add("thú cưỡi " + Mounts.Get(pick).Name + " (vĩnh viễn)");
                }
                else { AddLocked(LatVat.MANH_NGUA, TieuLinhThach.SHARDS); got.Add(Js.Grp(TieuLinhThach.SHARDS) + " " + ItemLooks.Goods(LatVat.MANH_NGUA).Name + " (khóa)"); }
            }
            if (gift.Goods != null)
                foreach (var (id, n) in gift.Goods) { AddLocked(id, n); got.Add(Js.Grp(n) + " " + ItemLooks.Goods(id).Name + (TheLuc.BagSplit(id).recipe != null ? "" : " (khóa)")); }
            // Hộp Hên Xui của Sự kiện tháng (không khóa, không nhân BOX_MUL; chủ dự án 01/01/2027)
            if (gift.Boxes > 0 && SktGiveN(gift.Boxes, null) > 0) got.Add(Js.Grp(gift.Boxes) + " " + SuKienThang.LOOKS[SuKienThang.HOP].Name);
            // Điểm Phong Hoa của Tủ áo
            if (gift.Ph > 0) { c.Mats[TrangSuc.K_PTS] = Math.Max(0, c.Mats[TrangSuc.K_PTS]) + gift.Ph; got.Add(Js.Grp(gift.Ph) + " điểm Phong Hoa"); }
            if (gift.Iron > 0) { c.Iron += gift.Iron; got.Add(Js.Grp(gift.Iron) + " tinh thiết"); }
            if (xp > 0) got.Insert(0, Js.Grp(xp) + " kinh nghiệm");
            if (gift.LsK > 0) { c.LsK += gift.LsK; got.Insert(xp > 0 ? 1 : 0, Js.Grp(gift.LsK) + " linh thạch khóa"); }
            string kind = month ? "tháng" : "mỗi ngày";
            Log(auto ? $"Làm mới Tiêu Linh Thạch {kind}: quà mốc {Js.Grp(gift.At)} chưa nhận đã tự vào hành trang, gồm {string.Join(", ", got)}."
                     : $"Tiêu Linh Thạch {kind}, mốc {Js.Grp(gift.At)}: nhận {string.Join(", ", got)}.", "good");
            if (xp > 0) GainXp(xp);
            Rev++;

            // Đan Tiểu Thế Giới trong túi (Ngộ Đạo Đan) chỉ có một khóa TheLuc.BagId, không có bản khóa riêng; đan trong túi vốn không bán cho
            // tiệm, không lên sạp, chợ được, nên trao đúng khóa đó để Túi đồ thấy và dùng được [Đ]
            void AddLocked(string id, double n) { string k = TheLuc.BagSplit(id).recipe != null ? id : Shops.MatKey(id, true); c.Mats[k] = c.Mats[k] + n; }
        }

        /// <summary>Số giây tới lần làm mới kế tiếp: 00:00 hôm sau (month false) hay 00:00 ngày 1 tháng sau, theo GMT+7 trên đồng hồ nhân vật</summary>
        public double TltResetIn(bool month)
        {
            double tz = Economy.TZ_OFFSET_H * 3600e3, now = C.Epoch, next;
            if (!month) next = (Economy.DayOf(now) + 1) * 86400e3 - tz;
            else
            {
                var d = DateTime.UnixEpoch.AddMilliseconds(now + tz); var first = new DateTime(d.Year, d.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1);
                next = (first - DateTime.UnixEpoch).TotalMilliseconds - tz;
            }
            return Math.Max(0, (next - now) / 1000);
        }
    }
}
