// Tam Thanh Hoàn, Lục Thần Hoàn (Data/UyThac.cs; docs/thiet-ke/mon-chua-co.md lô 3): dùng viên nạp phút vào quỹ c.Mats; thời gian rời mạng có thật
// (Runtime gọi UtOffline lúc nạp save và khi chạy bù khoảng game không chạy, cùng chỗ với sát khí) tiêu quỹ, đổi ra điểm cống hiến sư môn hay danh
// vọng. Server bắt ra NPC đổi thời gian ủy thác đã tích lấy điểm (offline_exchange_talk_main); game đổi luôn lúc tính thời gian vắng mặt, quỹ Tiên
// Đơn trước rồi Cường, thường để được nhiều điểm nhất [Đ]. Chạm trần của cấp thì thôi tiêu quỹ, phút còn lại giữ cho lần sau như server
// (ActualTime = min(GainLimit × phút mỗi điểm, CalcTime)). Sim, auto không gọi.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Phút còn lại trong quỹ loại tier (0 thường, 1 Cường, 2 Tiên Đơn) của họ fam (0 Tam Thanh, 1 Lục Thần)</summary>
        public double UtMin(int fam, int tier) => C.Mats == null ? 0 : Math.Max(0, C.Mats[UyThac.Keys(fam)[tier]]) / 60;
        /// <summary>Tổng phút còn lại của họ fam</summary>
        public double UtMinAll(int fam) => UtMin(fam, 0) + UtMin(fam, 1) + UtMin(fam, 2);

        /// <summary>Vì sao chưa dùng được viên id (UseGoodsWhy gọi); null là dùng được</summary>
        string UtWhy(string id)
        {
            var nm = UyThac.LOOKS[id].Name;
            if (GoodsAll(id) < 1) return $"Không có {nm} trong hành trang.";
            if (Testing != null) return "Đang thử võ công.";
            if (UyThac.Fam(id) == 1 && C.Fame < UyThac.LT_FAME_MIN) return $"Danh vọng của bạn không đủ {Js.Grp(UyThac.LT_FAME_MIN)}, không thể sử dụng {nm}!";
            return null;
        }
        /// <summary>Dùng một viên: trừ viên (khóa trước), nạp phút vào quỹ của loại đó</summary>
        bool UtUse(string id)
        {
            if (UtWhy(id) != null) return false;
            int f = UyThac.Fam(id), t = UyThac.Tier(id); double min = UyThac.Minutes(id);
            TakeGoods(id, 1);
            var k = UyThac.Keys(f)[t]; C.Mats[k] = Math.Max(0, C.Mats[k]) + min * 60;
            Log($"Dùng {UyThac.LOOKS[id].Name}: nhận {Js.Grp(min)} phút {UyThac.POOL_NAME[f][t]}, rời game thì thời gian vắng mặt đổi ra "
                + (f == 0 ? "điểm cống hiến sư môn." : "danh vọng."), "good");
            Rev++; return true;
        }
        /// <summary>Câu báo sau khi dùng ở Túi đồ: phút còn lại theo loại của họ món id</summary>
        public string UtNote(string id, double done)
        {
            int f = UyThac.Fam(id); if (f < 0) return null;
            string s = $"Đã dùng {Js.Grp(done)} {UyThac.LOOKS[id].Name}. Quỹ ủy thác {(f == 0 ? "Tam Thanh" : "Lục Thần")} còn";
            bool any = false;
            for (int t = 2; t >= 0; t--)
            {
                double m = Math.Floor(UtMin(f, t)); if (m <= 0) continue;
                s += (any ? "," : "") + $" {UyThac.POOL_NAME[f][t]} {Js.Grp(m)} phút"; any = true;
            }
            return s + (any ? "." : " 0 phút.");
        }

        /// <summary>
        /// Rời mạng sec giây (Runtime gọi lúc nạp save với thời gian từ lần ghi trước, và khi chạy bù khoảng game không chạy): mỗi họ tiêu tối đa sec
        /// giây của các quỹ, Tiên Đơn trước, đổi ra điểm theo tỷ lệ, không vượt trần của cấp; Tam Thanh chỉ đổi khi đã vào môn phái. Trả tổng điểm đã nhận
        /// </summary>
        public double UtOffline(double sec)
        {
            if (!(sec > 0) || Testing != null || C.Mats == null) return 0;
            double got = 0;
            for (int f = 0; f < 2; f++)
            {
                if (f == 0 && C.Sect == "tanthu") continue;
                var keys = UyThac.Keys(f); var rates = UyThac.Rates(f); var m = C.Mats;
                if (!(m[keys[0]] > 0) && !(m[keys[1]] > 0) && !(m[keys[2]] > 0)) continue;
                string duK = f == 0 ? UyThac.K_TT_DU : UyThac.K_LT_DU;
                double cur = f == 0 ? Sumon.Pts : C.Fame, cap = f == 0 ? UyThac.SumonCap(C.Lvl) : UyThac.FameCap(C.Lvl);
                double du = Math.Max(0, m[duK]), room = cap - cur - du, left = sec, used = 0;
                if (!(room > 0)) { Log($"Ủy thác rời mạng: {(f == 0 ? "điểm cống hiến sư môn" : "danh vọng")} đã đạt giới hạn của cấp, {UyThac.POOL_NAME[f][0]} chưa đổi được.", "info"); continue; }
                for (int t = 2; t >= 0 && left > 0 && room > 0; t--)
                {
                    double pool = m[keys[t]]; if (!(pool > 0)) continue;
                    double r = rates[t] / 60, use = Math.Min(left, pool);
                    if (!double.IsPositiveInfinity(room)) use = Math.Min(use, room / r);
                    double rest = pool - use; m[keys[t]] = rest > 1e-6 ? rest : 0;
                    left -= use; used += use; du += use * r; room -= use * r;
                }
                // Phần lẻ dưới một điểm giữ lại; sai số số thực sát số nguyên thì làm tròn lên
                double whole = Math.Floor(du + 1e-9); m[duK] = Math.Max(0, du - whole);
                if (whole > 0)
                {
                    if (f == 0) GainSumon(whole); else GainFame(whole);
                    got += whole;
                }
                if (used > 0)
                    Log($"Ủy thác rời mạng {Js.Grp(Math.Round(used / 60))} phút: nhận {Js.Grp(whole)} {(f == 0 ? "điểm cống hiến sư môn" : "danh vọng")}, quỹ còn {Js.Grp(Math.Floor(UtMinAll(f)))} phút"
                        + (room <= 1e-9 ? " (đã chạm giới hạn của cấp)." : "."), "good");
            }
            if (got > 0) Rev++;
            return got;
        }
    }
}
