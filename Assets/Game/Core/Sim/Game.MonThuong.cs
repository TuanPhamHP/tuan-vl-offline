// Món lẻ của bảng thưởng (Data/MonThuong.cs; docs/thiet-ke/mon-chua-co.md): quỹ ủy thác Bạch Câu, kinh nghiệm, danh vọng, Sư Môn Lệnh Kỳ nhân
// điểm sư môn trong ngày, điểm tích lũy chiến trường, Thiên Thạch Tinh Thạch. Mảnh Bạch Kim chỉ cất và bán (Game.SellGoods).
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Hôm nay đã dùng Sư Môn Lệnh Kỳ (ngày theo GMT+7 của đồng hồ game)</summary>
        public bool SmLenhKyToday => C.Mats != null && C.Mats[MonThuong.K_LENH_KY_DAY] == Economy.DayOf(C.Epoch);
        /// <summary>Hệ số điểm sư môn của việc trả hôm nay: 3 khi đã dùng Sư Môn Lệnh Kỳ trong ngày, còn lại 1</summary>
        public double SmLenhKyMul => SmLenhKyToday ? MonThuong.LENH_KY_MUL : 1;

        /// <summary>Vì sao chưa dùng được món id của nhóm này; null là dùng được (UseGoodsWhy gọi khi MonThuong.IsGoods)</summary>
        string MtgWhy(string id)
        {
            var c = C; var look = ItemLooks.Goods(id);
            if (id == MonThuong.MANH_BACH_KIM) return look.Name + " chưa có công dụng: công thức đả tạo trang bị Bạch Kim chưa mở. Cất lại hoặc bán cho tiệm.";
            if (GoodsAll(id) < 1) return "Không có " + look.Name + " trong hành trang.";
            switch (id)
            {
                case MonThuong.TIEU_TRUYEN_CONG: case MonThuong.TRUYEN_CONG:
                    return c.Lvl >= World.LEVEL_MAX && c.Xp >= World.XpNeed(c.Lvl, c.Rebirth) - 1 ? "Kinh nghiệm đã đầy." : null;
                // shimenlingqi.lua: chưa bái sư thì không dùng; đã dùng trong ngày thì mai quay lại
                case MonThuong.SU_MON_LENH_KY:
                    if (c.Sect == "tanthu") return "Bằng hữu chưa bái sư, không thể sử dụng Sư Môn Lệnh Kỳ!";
                    return SmLenhKyToday ? "Hôm nay bạn đã sử dụng 1 Sư Môn Lệnh Kỳ, ngày mai hãy quay lại!" : null;
            }
            return null;
        }

        /// <summary>Dùng một món của nhóm này: trừ một viên (khóa trước), trao công dụng; false khi chưa dùng được (lý do ở UseGoodsWhy)</summary>
        bool MtgUse(string id)
        {
            if (MtgWhy(id) != null) return false;
            var c = C; var m = c.Mats; string name = ItemLooks.Goods(id).Name;
            TakeGoods(id, 1);
            switch (id)
            {
                case MonThuong.TIEU_BACH_CAU:
                    m[Economy.OFFLINE_S] = Math.Max(0, m[Economy.OFFLINE_S]) + MonThuong.TIEU_BACH_CAU_S;
                    Log($"Đã dùng {name}: cộng {Js.Grp(MonThuong.TIEU_BACH_CAU_S / 60)} phút ủy thác.", "good"); break;
                case MonThuong.TIEU_TRUYEN_CONG: case MonThuong.TRUYEN_CONG:
                {
                    double xp = WorldBoss.Xp(id == MonThuong.TRUYEN_CONG ? MonThuong.TRUYEN_CONG_XP : MonThuong.TIEU_TRUYEN_CONG_XP, c.Lvl, c.Rebirth);
                    GainXp(xp); Log($"Dùng {name}: nhận {Js.Grp(xp)} kinh nghiệm.", "good"); break;
                }
                case MonThuong.VO_LAM_BAO_MOI:
                    GainFame(MonThuong.BAO_MOI_FAME); Log($"Dùng {name}: nhận {Js.Grp(MonThuong.BAO_MOI_FAME)} danh vọng.", "good"); break;
                case MonThuong.SU_MON_LENH_KY:
                    m[MonThuong.K_LENH_KY_DAY] = Economy.DayOf(c.Epoch);
                    Log($"Bạn đã sử dụng {name}, hôm nay nhận được độ cống hiến sư môn gấp {Js.Grp(MonThuong.LENH_KY_MUL)} lần!", "good"); break;
                case MonThuong.QUAN_CONG_BAI:
                    c.MeritSpend += MonThuong.QUAN_CONG_BAI_PTS;
                    Log($"Bạn sử dụng {name}, điểm tích lũy chiến trường tăng {Js.Grp(MonThuong.QUAN_CONG_BAI_PTS)} điểm.", "good"); break;
                case MonThuong.BAO_TTTT:
                {
                    var k = Shops.MatKey(TrangBiBoCt.TTTT, true); m[k] = Math.Max(0, m[k]) + MonThuong.BAO_TTTT_N;
                    Log($"Mở {name}: nhận {Js.Grp(MonThuong.BAO_TTTT_N)} {ItemLooks.Goods(TrangBiBoCt.TTTT)?.Name}.", "good"); break;
                }
            }
            Rev++; return true;
        }
    }
}
