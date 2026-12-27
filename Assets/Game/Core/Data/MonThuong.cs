// Món lẻ của bảng thưởng mà trước đây game chưa có (docs/thiet-ke/mon-chua-co.md mục 4, 5, lô Hoàng Kim A làm ngày 27/12/2026): Tiểu Bạch Câu
// Hoàn, Tiểu Truyền Công Đơn, Truyền Công Đơn, Võ Lâm Báo Mới, Sư Môn Lệnh Kỳ, Quân Công Bài, Bao Tinh Thạch Thiên Thạch, Mảnh Bạch Kim. Tên,
// lời dẫn của settings/item/other.txt server (bỏ mã màu), công dụng theo script dùng của từng món; icon client ở ô atlas 545 tới 551 và 554
// (gen_goods.py MON_FIRST_CELL). Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn nằm ở Data/KinhMach.cs (ô 552, 553). Luật chạy ở Sim/Game.MonThuong.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class MonThuong
    {
        /* ---------- Khóa món hàng (c.Mats) ---------- */
        public const string TIEU_BACH_CAU = "tieu_bach_cau_hoan", TIEU_TRUYEN_CONG = "tieu_truyen_cong_don", TRUYEN_CONG = "truyen_cong_don",
            VO_LAM_BAO_MOI = "vo_lam_bao_moi", SU_MON_LENH_KY = "su_mon_lenh_ky", QUAN_CONG_BAI = "quan_cong_bai", BAO_TTTT = "bao_tinh_thach_thien_thach",
            MANH_BACH_KIM = "manh_bach_kim";

        /* ---------- Công dụng (script dùng của server) ---------- */
        /// <summary>Tiểu Bạch Câu Hoàn 2/1/30307: 20 phút ủy thác Bạch Câu Hoàn (settings/item/item_use_add.ini tItemInfo4, loại thưởng 5)</summary>
        public const double TIEU_BACH_CAU_S = 20 * 60;
        /// <summary>Tiểu Truyền Công Đơn 2/1/30312, Truyền Công Đơn 2/1/30313: 100.000 và 300.000 kinh nghiệm JX2 (item_use_add.ini tItemInfo9, 7), quy đổi bằng WorldBoss.Xp</summary>
        public const double TIEU_TRUYEN_CONG_XP = 100000, TRUYEN_CONG_XP = 300000;
        /// <summary>Võ Lâm Báo Mới 2/1/30314: 1 danh vọng (item_use_add.ini tItemInfo1, loại thưởng 3)</summary>
        public const double BAO_MOI_FAME = 1;
        /// <summary>
        /// Sư Môn Lệnh Kỳ 2/1/1017 (item/item_billing/shimenlingqi.lua): đã bái sư, mỗi ngày dùng một lần; việc sư môn trả trong ngày đó được điểm
        /// cống hiến gấp 3 (task/tasklink/factiontasklink_temp.lua dòng 587 tới 598). Sư Môn Lệnh Thư (gấp 2) game chưa có nên không có bước đổi lên
        /// </summary>
        public const double LENH_KY_MUL = 3;
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) đã dùng Sư Môn Lệnh Kỳ (task 85 LAST_USE_DATE của server)</summary>
        public const string K_LENH_KY_DAY = "sm_lenh_ky_ngay";
        /// <summary>Quân Công Bài 2/1/9997 (item/item_billing/junjipai.lua): cộng 1.000 điểm tích lũy chiến trường (task 707), là c.MeritSpend của game</summary>
        public const double QUAN_CONG_BAI_PTS = 1000;
        /// <summary>Bao Tinh Thạch Thiên Thạch 2/1/1051 (item/item_billing/dabaoyuntiejingshi.lua): đổi ra 100 Thiên Thạch Tinh Thạch khóa (AddItem cờ 5 như Bao Thiên Thạch)</summary>
        public const double BAO_TTTT_N = 100;
        /// <summary>
        /// Giá bán cho tiệm (Đồng) [Đ: cột Giá của server là 0]. Mảnh Bạch Kim chưa có công dụng: hai công thức của server (đổi trang bị Hạo Nguyệt,
        /// nâng Bạch Kim Viêm Đế ở NPC rương báu, online_activites/treasure_box/npc_treasuer_chests.lua) đều bị chú thích khỏi hội thoại, và game
        /// chưa có trang bị Hạo Nguyệt, Viêm Đế; giá theo mức nguyên liệu boss của WorldBoss.SELL
        /// </summary>
        public static readonly JsMap<double> SELL = new JsMap<double> { [MANH_BACH_KIM] = 200 };

        /// <summary>Món của nhóm này</summary>
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Có nút Dùng ở Túi đồ (Mảnh Bạch Kim thì không)</summary>
        public static bool Usable(string id) => IsGoods(id) && id != MANH_BACH_KIM;

        /// <summary>Ô atlas jx2goods của món đầu (gen_goods.py MON_FIRST_CELL): bảy món đầu ở ô 545 tới 551, Mảnh Bạch Kim ở ô 554</summary>
        public const int CELL = 545;
        /// <summary>Tên, lời dẫn của other.txt server (dòng 1667, 1672 tới 1674, 849, 945, 881, 1706)</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [TIEU_BACH_CAU] = new GoodsLook { Name = "Tiểu Bạch Câu Hoàn", Kind = "Dược phẩm", Desc = "Đơn dược thần kỳ, khi nghỉ ngơi vẫn có thể tiếp tục tu luyện. Ủy thác 20 phút và nhận được kinh nghiệm.", Art = "jx2goods:545", Quality = 2 },
            [TIEU_TRUYEN_CONG] = new GoodsLook { Name = "Tiểu Truyền Công Đơn", Kind = "Dược phẩm", Desc = "Sử dụng có thể nhận được 10 vạn điểm kinh nghiệm.", Art = "jx2goods:546", Quality = 2 },
            [TRUYEN_CONG] = new GoodsLook { Name = "Truyền Công Đơn", Kind = "Dược phẩm", Desc = "Dùng sẽ nhận được 300.000 EXP.", Art = "jx2goods:547", Quality = 2 },
            [VO_LAM_BAO_MOI] = new GoodsLook { Name = "Võ Lâm Báo Mới", Kind = "Thần bí", Desc = "Sử dụng có thể nhận được 1 điểm danh vọng.", Art = "jx2goods:548", Quality = 2 },
            [SU_MON_LENH_KY] = new GoodsLook { Name = "Sư Môn Lệnh Kỳ", Kind = "Thần bí", Desc = "Hoàn thành nhiệm vụ tuần hoàn và nhiệm vụ đặc biệt hôm nay sẽ được gấp 3 lần độ cống hiến.", Art = "jx2goods:549", Quality = 3 },
            [QUAN_CONG_BAI] = new GoodsLook { Name = "Quân Công Bài", Kind = "Thần bí", Desc = "Sau khi sử dụng trực tiếp nhận được 1000 điểm tích lũy chiến trường.", Art = "jx2goods:550", Quality = 3 },
            [BAO_TTTT] = new GoodsLook { Name = "Bao Tinh Thạch Thiên Thạch", Kind = "Thần bí", Desc = "Tinh thạch Thiên Thạch lớn, chứa 100 Thiên Thạch Tinh Thạch.", Art = "jx2goods:551", Quality = 3 },
            [MANH_BACH_KIM] = new GoodsLook { Name = "Mảnh Bạch Kim", Kind = "Nguyên liệu", Desc = "Mảnh ghép của trang bị Bạch Kim, dùng để đả tạo trang bị Bạch Kim thần bí.", Art = "jx2goods:554", Quality = 3 },
        };

        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải món của nhóm này</summary>
        public static string UseLine(string id)
        {
            switch (id)
            {
                case TIEU_BACH_CAU: return "Dùng: cộng " + Js.Grp(TIEU_BACH_CAU_S / 60) + " phút treo máy lúc rời game, như Bạch Câu Hoàn.";
                case TIEU_TRUYEN_CONG: case TRUYEN_CONG: return "Dùng: nhận kinh nghiệm ngay, lượng theo cấp hiện tại.";
                case VO_LAM_BAO_MOI: return "Dùng: nhận " + Js.Grp(BAO_MOI_FAME) + " danh vọng.";
                case SU_MON_LENH_KY: return "Dùng (đã bái sư, mỗi ngày một lần): việc sư môn trả trong ngày được điểm sư môn gấp " + Js.Grp(LENH_KY_MUL) + ".";
                case QUAN_CONG_BAI: return "Dùng: cộng " + Js.Grp(QUAN_CONG_BAI_PTS) + " điểm tích lũy chiến trường.";
                case BAO_TTTT: return "Dùng: mở ra " + Js.Grp(BAO_TTTT_N) + " Thiên Thạch Tinh Thạch (khóa).";
                case MANH_BACH_KIM: return "Chưa có công dụng: công thức đả tạo trang bị Bạch Kim chưa mở. Cất lại hoặc bán cho tiệm.";
            }
            return null;
        }
    }
}
