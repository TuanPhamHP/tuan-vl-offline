// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_hoangkim.py
// Boss Hoàng Kim (docs/thiet-ke/boss-hoang-kim.md): ba chỗ ra của Boss Đại Hoàng Kim Lương Sơn (lsb_npc_table.lua LSB_GOLD_BOSS_LOCATION,
// ô 32 đơn vị thế giới đổi ra ô sim, kéo về ô đi được gần nhất) và các bảng thưởng đọc thẳng từ Lua của server (lsb_award_table.lua,
// online_activites/treasure_box/item/*.lua). Dòng không có Item, Xp, Money, Sub là món game chưa có: rút trúng thì chỉ ghi tên.
namespace LacKiem.Data
{
    public static class HoangKimGen
    {
        /// <summary>Map của ba chỗ ra theo thứ tự server (Long Môn trấn, Bắc Phụng Tường, Nam Phụng Tường)</summary>
        public static readonly string[] MAP = { "jx507", "jx504", "jx501" };
        /// <summary>Chỗ ra (ô sim) mỗi map hai số x, y; jx507 Long Môn trấn lưới 306, server (1658,3350); jx504 Bắc Phụng Tường lưới 285, server (1450,3114); jx501 Nam Phụng Tường lưới 296, server (1495,2959)</summary>
        public static readonly double[] POS = { 145.5, 186.5, 184.5, 182.5, 152.5, 110.5 };
        /// <summary>Tọa độ hiện trên bản đồ trong tin hệ thống (LSB_GOLD_BOSS_XY)</summary>
        public static readonly int[] XY = { 207, 209, 181, 194, 186, 184 };

        /// <summary>Bảo rương (LSB_AWARD_A_TB, box_a.lua): sinh lực boss qua mỗi mốc 80, 60, 40, 20% rải 40 rương</summary>
        public static readonly HkRow[] A =
        {
            new HkRow { Name = "Ngũ Hành Huyền Thạch", W = 10, Item = new DunCard { Name = "Ngũ Hành Huyền Thạch", G = 2, D = 1, P = 30302, N = 1, W = 10 } },
            new HkRow { Name = "Mảnh Tinh Ngấn", W = 8, Item = new DunCard { Name = "Mảnh Tinh Ngấn", G = 2, D = 1, P = 30299, N = 1, W = 8 } },
            new HkRow { Name = "Tiểu Nhân sâm quả", W = 5, Item = new DunCard { Name = "Tiểu Nhân sâm quả", G = 2, D = 0, P = 552, N = 1, W = 5, Id = "tieu_nhan_sam" } },
            new HkRow { Name = "Võ lâm báo mới", W = 5, Item = new DunCard { Name = "Võ lâm báo mới", G = 2, D = 1, P = 30314, N = 1, W = 5, Id = "vo_lam_bao_moi" } },
            new HkRow { Name = "Thánh Vật Sư Môn", W = 5, Item = new DunCard { Name = "Thánh Vật Sư Môn", G = 2, D = 1, P = 30311, N = 1, W = 5, Id = "thanh_vat_su_mon" } },
            new HkRow { Name = "Tiểu truyền công đơn", W = 5, Item = new DunCard { Name = "Tiểu truyền công đơn", G = 2, D = 1, P = 30312, N = 1, W = 5, Id = "tieu_truyen_cong_don" } },
            new HkRow { Name = "Truyền Công Đơn", W = 6, Item = new DunCard { Name = "Truyền Công Đơn", G = 2, D = 1, P = 30313, N = 1, W = 6, Id = "truyen_cong_don" } },
            new HkRow { Name = "Mảnh Tu Chân Yếu Quyết", W = 5, Item = new DunCard { Name = "Mảnh Tu Chân Yếu Quyết", G = 2, D = 1, P = 30315, N = 1, W = 5, Id = "manh_tu_chan_yeu_quyet" } },
            new HkRow { Name = "Sư môn lệnh kỳ", W = 5, Item = new DunCard { Name = "Sư môn lệnh kỳ", G = 2, D = 1, P = 1017, N = 1, W = 5, Bind = true, Id = "su_mon_lenh_ky" } },
            new HkRow { Name = "Quân Công bài", W = 5, Item = new DunCard { Name = "Quân Công bài", G = 2, D = 1, P = 9997, N = 1, W = 5, Bind = true, Id = "quan_cong_bai" } },
            new HkRow { Name = "Bồi Nguyên Đơn", W = 5, Item = new DunCard { Name = "Bồi Nguyên Đơn", G = 2, D = 1, P = 30351, N = 1, W = 5, Id = "boi_nguyen_don" } },
            new HkRow { Name = "Quân Công Chương", W = 1, Item = new DunCard { Name = "Quân Công Chương", G = 2, D = 1, P = 9999, N = 1, W = 1, Bind = true, Id = "quan_cong_chuong" } },
            new HkRow { Name = "Tiểu Bạch Câu hoàn", W = 5, Item = new DunCard { Name = "Tiểu Bạch Câu hoàn", G = 2, D = 1, P = 30307, N = 1, W = 5, Id = "tieu_bach_cau_hoan" } },
            new HkRow { Name = "Tiểu Tam Thanh Hoàn", W = 5, Item = new DunCard { Name = "Tiểu Tam Thanh Hoàn", G = 2, D = 1, P = 30308, N = 1, W = 5, Id = "tieu_tam_thanh_hoan" } },
            new HkRow { Name = "Tiểu Lục Thần Hoàn", W = 5, Item = new DunCard { Name = "Tiểu Lục Thần Hoàn", G = 2, D = 1, P = 30309, N = 1, W = 5, Id = "tieu_luc_than_hoan" } },
            new HkRow { Name = "Linh thạch cấp 1", W = 10, Item = new DunCard { Name = "Linh thạch cấp 1", G = 2, D = 1, P = 30413, N = 1, W = 10, Id = "nguyen_thach_1" } },
            new HkRow { Name = "Linh thạch cấp 2", W = 5, Item = new DunCard { Name = "Linh thạch cấp 2", G = 2, D = 1, P = 30414, N = 1, W = 5, Id = "nguyen_thach_2" } },
            new HkRow { Name = "Linh thạch cấp 3", W = 5, Item = new DunCard { Name = "Linh thạch cấp 3", G = 2, D = 1, P = 30415, N = 1, W = 5, Id = "nguyen_thach_3" } },
        };
        /// <summary>Đại Bảo Rương (LSB_AWARD_B_TB, box_b.lua): boss gục rải 40 rương</summary>
        public static readonly HkRow[] B =
        {
            new HkRow { Name = "Ngũ hành bảo rương", W = 6, Item = new DunCard { Name = "Ngũ hành bảo rương", G = 2, D = 1, P = 30320, N = 1, W = 6 } },
            new HkRow { Name = "Thiên Ngoại Lưu TInh", W = 5, Item = new DunCard { Name = "Thiên Ngoại Lưu TInh", G = 2, D = 1, P = 30321, N = 1, W = 5 } },
            new HkRow { Name = "Bạch Câu Hoàn", W = 5, Item = new DunCard { Name = "Bạch Câu Hoàn", G = 2, D = 1, P = 270, N = 1, W = 5, Bind = true, Id = "bach_cau_hoan" } },
            new HkRow { Name = "Tam Thanh hoàn", W = 5, Item = new DunCard { Name = "Tam Thanh hoàn", G = 2, D = 1, P = 1097, N = 1, W = 5, Bind = true, Id = "tam_thanh_hoan" } },
            new HkRow { Name = "Lục Thần hoàn", W = 5, Item = new DunCard { Name = "Lục Thần hoàn", G = 2, D = 1, P = 1064, N = 1, W = 5, Bind = true, Id = "luc_than_hoan" } },
            new HkRow { Name = "Thần Nông Đơn", W = 5, Item = new DunCard { Name = "Thần Nông Đơn", G = 2, D = 1, P = 343, N = 1, W = 5, Bind = true, Id = "than_nong_don" } },
            new HkRow { Name = "Đại Nhân sâm", W = 5, Item = new DunCard { Name = "Đại Nhân sâm", G = 2, D = 0, P = 553, N = 1, W = 5, Bind = true, Id = "dai_nhan_sam" } },
            new HkRow { Name = "Tiêu Kiếp tán", W = 5, Item = new DunCard { Name = "Tiêu Kiếp tán", G = 2, D = 0, P = 141, N = 1, W = 5, Id = "tieu_kiep_tan" } },
            new HkRow { Name = "Tứ Linh Quy Nguyên Đơn", W = 5, Item = new DunCard { Name = "Tứ Linh Quy Nguyên Đơn", G = 2, D = 1, P = 30352, N = 1, W = 5, Id = "tu_linh_quy_nguyen_don" } },
            new HkRow { Name = "Thần hành bí phổ", W = 5, Item = new DunCard { Name = "Thần hành bí phổ", G = 0, D = 200, P = 39, N = 1, W = 5, Bind = true } },
            new HkRow { Name = "Tử Quang Mật Bỏa", W = 1, Item = new DunCard { Name = "Tử Quang Mật Bỏa", G = 2, D = 0, P = 761, N = 1, W = 1 } },
            new HkRow { Name = "Tử Quang Lệnh", W = 1, Item = new DunCard { Name = "Tử Quang Lệnh", G = 2, D = 0, P = 763, N = 1, W = 1 } },
            new HkRow { Name = "Quân Công Đại", W = 1, Item = new DunCard { Name = "Quân Công Đại", G = 2, D = 1, P = 9998, N = 1, W = 1, Bind = true, Id = "quan_cong_dai" } },
            new HkRow { Name = "Thiên Thạch Tinh Thạch", W = 1, Item = new DunCard { Name = "Thiên Thạch Tinh Thạch", G = 2, D = 1, P = 1009, N = 1, W = 1, Bind = true, Id = "thien_thach_tinh_thach" } },
            new HkRow { Name = "Tiền", W = 8, Money = 30000 },
            new HkRow { Name = "Tiền", W = 8, Money = 60000 },
            new HkRow { Name = "Tiền", W = 8, Money = 90000 },
            new HkRow { Name = "Linh thạch cấp 3", W = 5, Item = new DunCard { Name = "Linh thạch cấp 3", G = 2, D = 1, P = 30415, N = 1, W = 5, Id = "nguyen_thach_3" } },
            new HkRow { Name = "Linh thạch cấp 4", W = 5, Item = new DunCard { Name = "Linh thạch cấp 4", G = 2, D = 1, P = 30416, N = 1, W = 5, Id = "nguyen_thach_4" } },
            new HkRow { Name = "Linh thạch cấp 5", W = 5, Item = new DunCard { Name = "Linh thạch cấp 5", G = 2, D = 1, P = 30417, N = 1, W = 5, Id = "nguyen_thach_5" } },
            new HkRow { Name = "xingke", W = 4, Sub = "xingke" },
            new HkRow { Name = "tianyi", W = 2, Sub = "tianyi" },
        };
        /// <summary>Thưởng hạ boss (LSB_AWARD_C_TB, gld_boos_death.lua): đội ra đòn cuối, 3 lượt</summary>
        public static readonly HkRow[] C =
        {
            new HkRow { Name = "Thiên Cang Lệnh", W = 5, Item = new DunCard { Name = "Thiên Cang Lệnh", G = 2, D = 95, P = 204, N = 1, W = 5, Id = "thien_cang_lenh" }, News = true },
            new HkRow { Name = "Mảnh Bạch Kim", W = 10, Item = new DunCard { Name = "Mảnh Bạch Kim", G = 2, D = 1, P = 30346, N = 1, W = 10, Id = "manh_bach_kim" } },
            new HkRow { Name = "Tử Quang Mật Bỏa", W = 20, Item = new DunCard { Name = "Tử Quang Mật Bỏa", G = 2, D = 0, P = 761, N = 1, W = 20 } },
            new HkRow { Name = "Tử Quang Lệnh", W = 20, Item = new DunCard { Name = "Tử Quang Lệnh", G = 2, D = 0, P = 763, N = 1, W = 20 } },
            new HkRow { Name = "xingke", W = 30, Sub = "xingke" },
            new HkRow { Name = "tianyi", W = 10, Sub = "tianyi" },
            new HkRow { Name = "xuanyuan", W = 5, Sub = "xuanyuan" },
        };
        /// <summary>Tinh Khắc (LSB_XINGKE_AWARD_TB)</summary>
        public static readonly HkRow[] XINGKE =
        {
            new HkRow { Name = "Tinh Khắc-Lôi Âm Nang Thủ", W = 6, Item = new DunCard { Name = "Tinh Khắc-Lôi Âm Nang Thủ", G = 0, D = 0, P = 8874, N = 1, W = 6, Tpl = "0_8874" } },
            new HkRow { Name = "Tinh Khắc-Quy Lân Hộ Thủ", W = 6, Item = new DunCard { Name = "Tinh Khắc-Quy Lân Hộ Thủ", G = 0, D = 0, P = 8875, N = 1, W = 6, Tpl = "0_8875" } },
            new HkRow { Name = "Tinh Khắc-Âm Dương Xuyên ảnh", W = 6, Item = new DunCard { Name = "Tinh Khắc-Âm Dương Xuyên ảnh", G = 0, D = 1, P = 8879, N = 1, W = 6, Tpl = "1_8879" } },
            new HkRow { Name = "Tinh Khắc-Âm Dương Xuyên ảnh", W = 6, Item = new DunCard { Name = "Tinh Khắc-Âm Dương Xuyên ảnh", G = 0, D = 1, P = 8879, N = 1, W = 6, Tpl = "1_8879" } },
            new HkRow { Name = "Tinh Khắc-Từ Hàn Âm Kiếm", W = 6, Item = new DunCard { Name = "Tinh Khắc-Từ Hàn Âm Kiếm", G = 0, D = 2, P = 8884, N = 1, W = 6, Tpl = "2_8884" } },
            new HkRow { Name = "Tinh Khắc-Thuần Phong Kiếm", W = 6, Item = new DunCard { Name = "Tinh Khắc-Thuần Phong Kiếm", G = 0, D = 2, P = 8885, N = 1, W = 6, Tpl = "2_8885" } },
            new HkRow { Name = "Tinh Khắc-Lưu Ly Giới Đao", W = 6, Item = new DunCard { Name = "Tinh Khắc-Lưu Ly Giới Đao", G = 0, D = 3, P = 8892, N = 1, W = 6, Tpl = "3_8892" } },
            new HkRow { Name = "Tinh Khắc-Truy Mệnh Cung", W = 6, Item = new DunCard { Name = "Tinh Khắc-Truy Mệnh Cung", G = 0, D = 4, P = 8897, N = 1, W = 6, Tpl = "4_8897" } },
            new HkRow { Name = "Tinh Khắc-Trấn Ngạo Côn", W = 6, Item = new DunCard { Name = "Tinh Khắc-Trấn Ngạo Côn", G = 0, D = 5, P = 8900, N = 1, W = 6, Tpl = "5_8900" } },
            new HkRow { Name = "Tinh Khắc-Phá Quân Trận Thương", W = 6, Item = new DunCard { Name = "Tinh Khắc-Phá Quân Trận Thương", G = 0, D = 6, P = 8903, N = 1, W = 6, Tpl = "6_8903" } },
            new HkRow { Name = "Tinh Khắc-Thiệp Cốt Huyết Đao", W = 6, Item = new DunCard { Name = "Tinh Khắc-Thiệp Cốt Huyết Đao", G = 0, D = 7, P = 8906, N = 1, W = 6, Tpl = "7_8906" } },
            new HkRow { Name = "Tinh Khắc-Kinh Lôi Thiền Trượng", W = 6, Item = new DunCard { Name = "Tinh Khắc-Kinh Lôi Thiền Trượng", G = 0, D = 8, P = 8909, N = 1, W = 6, Tpl = "8_8909" } },
            new HkRow { Name = "Tinh Khắc-Tinh Đẩu Chuyển Bút", W = 6, Item = new DunCard { Name = "Tinh Khắc-Tinh Đẩu Chuyển Bút", G = 0, D = 9, P = 8913, N = 1, W = 6, Tpl = "9_8913" } },
            new HkRow { Name = "Tinh Khắc-Cửu Hoàn Bối Cầm", W = 6, Item = new DunCard { Name = "Tinh Khắc-Cửu Hoàn Bối Cầm", G = 0, D = 10, P = 8918, N = 1, W = 6, Tpl = "10_8918" } },
            new HkRow { Name = "Tinh Khắc-Luyện Hồn Huyết Trảo", W = 6, Item = new DunCard { Name = "Tinh Khắc-Luyện Hồn Huyết Trảo", G = 0, D = 11, P = 8922, N = 1, W = 6, Tpl = "11_8922" } },
            new HkRow { Name = "Tinh Khắc-Huyền Thạch Kim Ngọc", W = 2, Item = new DunCard { Name = "Tinh Khắc-Huyền Thạch Kim Ngọc", G = 0, D = 102, P = 3121, N = 1, W = 2, Tpl = "102_3121" } },
            new HkRow { Name = "Tinh Khắc-Phỉ Thúy Ngọc Đới", W = 2, Item = new DunCard { Name = "Tinh Khắc-Phỉ Thúy Ngọc Đới", G = 0, D = 102, P = 3124, N = 1, W = 2, Tpl = "102_3124" } },
            new HkRow { Name = "Tinh Khắc- Nguyệt Hoa Thủy Bối", W = 2, Item = new DunCard { Name = "Tinh Khắc- Nguyệt Hoa Thủy Bối", G = 0, D = 102, P = 3127, N = 1, W = 2, Tpl = "102_3127" } },
            new HkRow { Name = "Tinh Khắc-Cửu Ưu Hỏa Giới", W = 2, Item = new DunCard { Name = "Tinh Khắc-Cửu Ưu Hỏa Giới", G = 0, D = 102, P = 3130, N = 1, W = 2, Tpl = "102_3130" } },
            new HkRow { Name = "Tinh Khắc-Ngưng Ngọc Thổ Hoàn", W = 2, Item = new DunCard { Name = "Tinh Khắc-Ngưng Ngọc Thổ Hoàn", G = 0, D = 102, P = 3133, N = 1, W = 2, Tpl = "102_3133" } },
        };
        /// <summary>Thiên Nghĩa (LSB_TIANYI_AWARD_TB)</summary>
        public static readonly HkRow[] TIANYI =
        {
            new HkRow { Name = "Thiên Nghĩa-Lôi Âm Nang Thủ", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Lôi Âm Nang Thủ", G = 0, D = 0, P = 8876, N = 1, W = 6, Tpl = "0_8876" } },
            new HkRow { Name = "Thiên Nghĩa-Quy Lân Hộ Thủ", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Quy Lân Hộ Thủ", G = 0, D = 0, P = 8877, N = 1, W = 6, Tpl = "0_8877" } },
            new HkRow { Name = "Thiên Nghĩa-Âm Dương Xuyên ảnh", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Âm Dương Xuyên ảnh", G = 0, D = 1, P = 8880, N = 1, W = 6, Tpl = "1_8880" } },
            new HkRow { Name = "Thiên Nghĩa-Âm Dương Xuyên ảnh", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Âm Dương Xuyên ảnh", G = 0, D = 1, P = 8880, N = 1, W = 6, Tpl = "1_8880" } },
            new HkRow { Name = "Thiên Nghĩa-Từ Hàn Âm Kiếm", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Từ Hàn Âm Kiếm", G = 0, D = 2, P = 8887, N = 1, W = 6, Tpl = "2_8887" } },
            new HkRow { Name = "Thiên Nghĩa-Thuần Phong Kiếm", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Thuần Phong Kiếm", G = 0, D = 2, P = 8888, N = 1, W = 6, Tpl = "2_8888" } },
            new HkRow { Name = "Thiên Nghĩa-Lưu Ly Giới Đao", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Lưu Ly Giới Đao", G = 0, D = 3, P = 8894, N = 1, W = 6, Tpl = "3_8894" } },
            new HkRow { Name = "Thiên Nghĩa-Truy Mệnh Cung", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Truy Mệnh Cung", G = 0, D = 4, P = 8898, N = 1, W = 6, Tpl = "4_8898" } },
            new HkRow { Name = "Thiên Nghĩa-Trấn Ngạo Côn", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Trấn Ngạo Côn", G = 0, D = 5, P = 8901, N = 1, W = 6, Tpl = "5_8901" } },
            new HkRow { Name = "Thiên Nghĩa-Phá Quân Trận Thương", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Phá Quân Trận Thương", G = 0, D = 6, P = 8904, N = 1, W = 6, Tpl = "6_8904" } },
            new HkRow { Name = "Thiên Nghĩa-Thiệp Cốt Huyết Đao", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Thiệp Cốt Huyết Đao", G = 0, D = 7, P = 8907, N = 1, W = 6, Tpl = "7_8907" } },
            new HkRow { Name = "Thiên Nghĩa-Kinh Lôi Thiền Trượng", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Kinh Lôi Thiền Trượng", G = 0, D = 8, P = 8910, N = 1, W = 6, Tpl = "8_8910" } },
            new HkRow { Name = "Thiên Nghĩa-Tinh Đẩu Chuyển Bút", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Tinh Đẩu Chuyển Bút", G = 0, D = 9, P = 8915, N = 1, W = 6, Tpl = "9_8915" } },
            new HkRow { Name = "Thiên Nghĩa-Cửu Hoàn Bối Cầm", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Cửu Hoàn Bối Cầm", G = 0, D = 10, P = 8919, N = 1, W = 6, Tpl = "10_8919" } },
            new HkRow { Name = "Thiên Nghĩa-Luyện Hồn Huyết Trảo", W = 6, Item = new DunCard { Name = "Thiên Nghĩa-Luyện Hồn Huyết Trảo", G = 0, D = 11, P = 8924, N = 1, W = 6, Tpl = "11_8924" } },
            new HkRow { Name = "Thiên Nghĩa- Huyền Thạch Kim Ngọc", W = 2, Item = new DunCard { Name = "Thiên Nghĩa- Huyền Thạch Kim Ngọc", G = 0, D = 102, P = 3122, N = 1, W = 2, Tpl = "102_3122" } },
            new HkRow { Name = "Thiên Nghĩa- Phỉ Thúy Ngọc Đới", W = 2, Item = new DunCard { Name = "Thiên Nghĩa- Phỉ Thúy Ngọc Đới", G = 0, D = 102, P = 3125, N = 1, W = 2, Tpl = "102_3125" } },
            new HkRow { Name = "Thiên Nghĩa- Nguyệt Hoa Thủy Bối", W = 2, Item = new DunCard { Name = "Thiên Nghĩa- Nguyệt Hoa Thủy Bối", G = 0, D = 102, P = 3128, N = 1, W = 2, Tpl = "102_3128" } },
            new HkRow { Name = "Thiên Nghĩa- Cửu Ưu Hỏa Giới", W = 2, Item = new DunCard { Name = "Thiên Nghĩa- Cửu Ưu Hỏa Giới", G = 0, D = 102, P = 3131, N = 1, W = 2, Tpl = "102_3131" } },
            new HkRow { Name = "Thiên Nghĩa- Ngưng Ngọc Thổ Hoàn", W = 2, Item = new DunCard { Name = "Thiên Nghĩa- Ngưng Ngọc Thổ Hoàn", G = 0, D = 102, P = 3134, N = 1, W = 2, Tpl = "102_3134" } },
        };
        /// <summary>Hiên Viên (LSB_XUANYUAN_AWARD_TB), mọi món báo toàn server</summary>
        public static readonly HkRow[] XUANYUAN =
        {
            new HkRow { Name = "Hiên Viên Toái Vũ Đao", W = 1, Item = new DunCard { Name = "Hiên Viên Toái Vũ Đao", G = 0, D = 3, P = 8801, N = 1, W = 1, Tpl = "3_8801" }, News = true },
            new HkRow { Name = "Hiên Viên Toái Vũ Côn", W = 1, Item = new DunCard { Name = "Hiên Viên Toái Vũ Côn", G = 0, D = 5, P = 8802, N = 1, W = 1, Tpl = "5_8802" }, News = true },
            new HkRow { Name = "Hiên Viên Cửu Như Trượng", W = 1, Item = new DunCard { Name = "Hiên Viên Cửu Như Trượng", G = 0, D = 8, P = 8803, N = 1, W = 1, Tpl = "8_8803" }, News = true },
            new HkRow { Name = "Hiên Viên Hạo Nhiên Thủ", W = 1, Item = new DunCard { Name = "Hiên Viên Hạo Nhiên Thủ", G = 0, D = 0, P = 8804, N = 1, W = 1, Tpl = "0_8804" }, News = true },
            new HkRow { Name = "Hiên Viên châm vô hình", W = 1, Item = new DunCard { Name = "Hiên Viên châm vô hình", G = 0, D = 1, P = 8805, N = 1, W = 1, Tpl = "1_8805" }, News = true },
            new HkRow { Name = "Hiên Viên Tử Tinh Kiếm", W = 1, Item = new DunCard { Name = "Hiên Viên Tử Tinh Kiếm", G = 0, D = 2, P = 8806, N = 1, W = 1, Tpl = "2_8806" }, News = true },
            new HkRow { Name = "Hiên Viên Phụng Hoàng Cầm", W = 1, Item = new DunCard { Name = "Hiên Viên Phụng Hoàng Cầm", G = 0, D = 10, P = 8807, N = 1, W = 1, Tpl = "10_8807" }, News = true },
            new HkRow { Name = "Hiên Viên Ngũ Nhạc Thủ", W = 1, Item = new DunCard { Name = "Hiên Viên Ngũ Nhạc Thủ", G = 0, D = 0, P = 8808, N = 1, W = 1, Tpl = "0_8808" }, News = true },
            new HkRow { Name = "Hiên Viên Phá Thiên Côn", W = 1, Item = new DunCard { Name = "Hiên Viên Phá Thiên Côn", G = 0, D = 5, P = 8809, N = 1, W = 1, Tpl = "5_8809" }, News = true },
            new HkRow { Name = "Hiên Viên Hồng Quân Kiếm", W = 1, Item = new DunCard { Name = "Hiên Viên Hồng Quân Kiếm", G = 0, D = 2, P = 8810, N = 1, W = 1, Tpl = "2_8810" }, News = true },
            new HkRow { Name = "Hiên Viên Sinh Tử Bút", W = 1, Item = new DunCard { Name = "Hiên Viên Sinh Tử Bút", G = 0, D = 9, P = 8811, N = 1, W = 1, Tpl = "9_8811" }, News = true },
            new HkRow { Name = "Hiên Viên Phá Quân Thương", W = 1, Item = new DunCard { Name = "Hiên Viên Phá Quân Thương", G = 0, D = 6, P = 8812, N = 1, W = 1, Tpl = "6_8812" }, News = true },
            new HkRow { Name = "Hiên Viên Khai Thiên Cung", W = 1, Item = new DunCard { Name = "Hiên Viên Khai Thiên Cung", G = 0, D = 4, P = 8813, N = 1, W = 1, Tpl = "4_8813" }, News = true },
            new HkRow { Name = "Hiên Viên Âm Dương Nhẫn", W = 1, Item = new DunCard { Name = "Hiên Viên Âm Dương Nhẫn", G = 0, D = 7, P = 8814, N = 1, W = 1, Tpl = "7_8814" }, News = true },
            new HkRow { Name = "Hiên Viên U Minh Trảo", W = 2, Item = new DunCard { Name = "Hiên Viên U Minh Trảo", G = 0, D = 11, P = 8815, N = 1, W = 2, Tpl = "11_8815" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8801, N = 1, W = 3, Tpl = "102_8801" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8802, N = 1, W = 3, Tpl = "102_8802" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8803, N = 1, W = 3, Tpl = "102_8803" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8804, N = 1, W = 3, Tpl = "102_8804" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8805, N = 1, W = 3, Tpl = "102_8805" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8806, N = 1, W = 3, Tpl = "102_8806" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8807, N = 1, W = 3, Tpl = "102_8807" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8808, N = 1, W = 3, Tpl = "102_8808" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8809, N = 1, W = 3, Tpl = "102_8809" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8810, N = 1, W = 3, Tpl = "102_8810" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8811, N = 1, W = 3, Tpl = "102_8811" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8812, N = 1, W = 3, Tpl = "102_8812" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8813, N = 1, W = 3, Tpl = "102_8813" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8814, N = 1, W = 3, Tpl = "102_8814" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8815, N = 1, W = 3, Tpl = "102_8815" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8816, N = 1, W = 3, Tpl = "102_8816" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8817, N = 1, W = 3, Tpl = "102_8817" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8818, N = 1, W = 3, Tpl = "102_8818" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8819, N = 1, W = 3, Tpl = "102_8819" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8820, N = 1, W = 3, Tpl = "102_8820" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8821, N = 1, W = 3, Tpl = "102_8821" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8822, N = 1, W = 3, Tpl = "102_8822" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8823, N = 1, W = 3, Tpl = "102_8823" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8824, N = 1, W = 3, Tpl = "102_8824" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8825, N = 1, W = 3, Tpl = "102_8825" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8826, N = 1, W = 3, Tpl = "102_8826" }, News = true },
            new HkRow { Name = "Hiên Viên Chiến", W = 3, Item = new DunCard { Name = "Hiên Viên Chiến", G = 0, D = 102, P = 8827, N = 1, W = 3, Tpl = "102_8827" }, News = true },
            new HkRow { Name = "Hiên Viên Đấu", W = 3, Item = new DunCard { Name = "Hiên Viên Đấu", G = 0, D = 102, P = 8828, N = 1, W = 3, Tpl = "102_8828" }, News = true },
        };
        /// <summary>Lương Sơn Mật Bảo Rương (LSB_LSMBX_AWARD_TB, lsmibox.lua), RandRange 100.000</summary>
        public static readonly HkRow[] MBR =
        {
            new HkRow { Name = "Mảnh Thiên Cang", W = 30000, Item = new DunCard { Name = "Mảnh Thiên Cang", G = 2, D = 1, P = 30390, N = 1, W = 30000, Id = "manh_thien_cang" } },
            new HkRow { Name = "Mảnh Thiên Cang", W = 5000, Item = new DunCard { Name = "Mảnh Thiên Cang", G = 2, D = 1, P = 30390, N = 2, W = 5000, Id = "manh_thien_cang" } },
            new HkRow { Name = "Mảnh Thiên Cang", W = 4000, Item = new DunCard { Name = "Mảnh Thiên Cang", G = 2, D = 1, P = 30390, N = 3, W = 4000, Id = "manh_thien_cang" } },
            new HkRow { Name = "Mảnh Thiên Cang", W = 3000, Item = new DunCard { Name = "Mảnh Thiên Cang", G = 2, D = 1, P = 30390, N = 6, W = 3000, Id = "manh_thien_cang" } },
            new HkRow { Name = "Mảnh Thiên Cang", W = 2000, Item = new DunCard { Name = "Mảnh Thiên Cang", G = 2, D = 1, P = 30390, N = 12, W = 2000, Id = "manh_thien_cang" } },
            new HkRow { Name = "Mảnh Thiên Cang", W = 1000, Item = new DunCard { Name = "Mảnh Thiên Cang", G = 2, D = 1, P = 30390, N = 60, W = 1000, Id = "manh_thien_cang" }, News = true },
            new HkRow { Name = "Hắc Ngọc Đoạn Tục Cao", W = 3000, Item = new DunCard { Name = "Hắc Ngọc Đoạn Tục Cao", G = 1, D = 0, P = 6, N = 1, W = 3000, Pot = "hp:3" } },
            new HkRow { Name = "Sinh Sinh Hóa Tán", W = 3000, Item = new DunCard { Name = "Sinh Sinh Hóa Tán", G = 1, D = 0, P = 16, N = 1, W = 3000, Pot = "hp:3,mp:3" } },
            new HkRow { Name = "Vạn Vật Quy Nguyên Đơn", W = 3000, Item = new DunCard { Name = "Vạn Vật Quy Nguyên Đơn", G = 1, D = 0, P = 11, N = 1, W = 3000, Pot = "mp:3" } },
            new HkRow { Name = "Cửu chuyển hồi hồn đơn", W = 1000, Item = new DunCard { Name = "Cửu chuyển hồi hồn đơn", G = 1, D = 0, P = 32, N = 1, W = 1000, Pot = "hp:5,mp:5" } },
            new HkRow { Name = "Mảnh Thiên thạch", W = 3000, Item = new DunCard { Name = "Mảnh Thiên thạch", G = 2, D = 2, P = 7, N = 1, W = 3000, Id = "manh_thien_thach" } },
            new HkRow { Name = "Tu Chân Yếu Quyết", W = 3000, Item = new DunCard { Name = "Tu Chân Yếu Quyết", G = 2, D = 0, P = 554, N = 1, W = 3000, Hours = 720, Id = "tu_chan_yeu_quyet" } },
            new HkRow { Name = "Cây Bát Nhã nhỏ", W = 4000, Item = new DunCard { Name = "Cây Bát Nhã nhỏ", G = 2, D = 0, P = 504, N = 1, W = 4000, Hours = 720, Id = "hat_bo_de_binh_dan" } },
            new HkRow { Name = "Cây Bát Nhã", W = 1000, Item = new DunCard { Name = "Cây Bát Nhã", G = 2, D = 0, P = 398, N = 1, W = 1000, Hours = 720, Id = "hat_bo_de_vang" } },
            new HkRow { Name = "Túi hạt giống", W = 1000, Item = new DunCard { Name = "Túi hạt giống", G = 2, D = 1, P = 30087, N = 1, W = 1000 } },
            new HkRow { Name = "Quân Công Chương", W = 1000, Item = new DunCard { Name = "Quân Công Chương", G = 2, D = 1, P = 9999, N = 1, W = 1000, Hours = 720, Id = "quan_cong_chuong" } },
            new HkRow { Name = "Quân Công Đại", W = 1000, Item = new DunCard { Name = "Quân Công Đại", G = 2, D = 1, P = 9998, N = 1, W = 1000, Hours = 720, Id = "quan_cong_dai" } },
            new HkRow { Name = "Thiên Thạch Tinh Thạch", W = 900, Item = new DunCard { Name = "Thiên Thạch Tinh Thạch", G = 2, D = 1, P = 1009, N = 1, W = 900, Id = "thien_thach_tinh_thach" } },
            new HkRow { Name = "Quân Công Huy Hoàng", W = 90, Item = new DunCard { Name = "Quân Công Huy Hoàng", G = 2, D = 1, P = 9977, N = 1, W = 90, Hours = 720, Id = "quan_cong_huy_hoang" }, News = true },
            new HkRow { Name = "Định Hồn Thiên Thạch Thần Thạch", W = 3, Item = new DunCard { Name = "Định Hồn Thiên Thạch Thần Thạch", G = 2, D = 1, P = 1067, N = 1, W = 3, Hours = 720, Id = "dinh_hon_tttt" }, News = true },
            new HkRow { Name = "Thiên Thạch linh thạch", W = 3, Item = new DunCard { Name = "Thiên Thạch linh thạch", G = 2, D = 1, P = 1068, N = 1, W = 3, Hours = 720, Id = "thien_thach_linh_thach" }, News = true },
            new HkRow { Name = "Thiên Cang Lệnh", W = 3, Item = new DunCard { Name = "Thiên Cang Lệnh", G = 2, D = 95, P = 204, N = 1, W = 3, Id = "thien_cang_lenh" }, News = true },
            new HkRow { Name = "Đại Định Hồn", W = 1, Item = new DunCard { Name = "Đại Định Hồn", G = 2, D = 1, P = 1113, N = 1, W = 1, Hours = 720, Id = "dai_dinh_hon" }, News = true },
            new HkRow { Name = "Tiền", W = 10000, Money = 90000 },
            new HkRow { Name = "Tiền", W = 10000, Money = 180000 },
            new HkRow { Name = "Tiền", W = 5000, Money = 270000 },
            new HkRow { Name = "Tiền", W = 3000, Money = 360000 },
            new HkRow { Name = "Tiền", W = 2000, Money = 900000 },
        };
        /// <summary>Tàng Rương (VET_TREASUER_BOX_AWARD, treasure_box.lua), 10.000</summary>
        public static readonly HkRow[] TANG =
        {
            new HkRow { Name = "Kinh nghiệm", W = 5050, Xp = 5000000 },
            new HkRow { Name = "Tiền", W = 1000, Money = 450000 },
            new HkRow { Name = "Kim Rương", W = 3000, Item = new DunCard { Name = "Kim Rương", G = 2, D = 1, P = 30342, N = 1, W = 3000, Id = "kim_ruong" } },
            new HkRow { Name = "Bạch Kim Rương", W = 900, Item = new DunCard { Name = "Bạch Kim Rương", G = 2, D = 1, P = 30343, N = 1, W = 900, Id = "bach_kim_ruong" } },
            new HkRow { Name = "Thần Tài Bảo Rương", W = 50, Item = new DunCard { Name = "Thần Tài Bảo Rương", G = 2, D = 1, P = 30344, N = 1, W = 50, Id = "than_tai_bao_ruong" } },
        };
        /// <summary>Kim Rương (VET_GOLD_BOX_AWARD, gold_box.lua), 10.000</summary>
        public static readonly HkRow[] KIM =
        {
            new HkRow { Name = "Kinh nghiệm", W = 2000, Xp = 5000000 },
            new HkRow { Name = "Tiền", W = 1000, Money = 680000 },
            new HkRow { Name = "Đại Bạch Câu hoàn", W = 900, Item = new DunCard { Name = "Đại Bạch Câu hoàn", G = 2, D = 1, P = 1007, N = 1, W = 900, Hours = 168, Id = "dai_bach_cau_hoan" } },
            new HkRow { Name = "Cường Tam Thanh hoàn", W = 900, Item = new DunCard { Name = "Cường Tam Thanh hoàn", G = 2, D = 1, P = 1098, N = 1, W = 900, Hours = 168, Id = "cuong_tam_thanh_hoan" } },
            new HkRow { Name = "Cường Lục Thần hoàn", W = 900, Item = new DunCard { Name = "Cường Lục Thần hoàn", G = 2, D = 1, P = 1065, N = 1, W = 900, Hours = 168, Id = "cuong_luc_than_hoan" } },
            new HkRow { Name = "Đại Tụ Linh Hoàn", W = 400, Item = new DunCard { Name = "Đại Tụ Linh Hoàn", G = 2, D = 1, P = 30459, N = 1, W = 400, Hours = 168, Id = "dai_tu_linh_hoan" } },
            new HkRow { Name = "Bạch Câu Tiên đơn", W = 700, Item = new DunCard { Name = "Bạch Câu Tiên đơn", G = 2, D = 1, P = 1008, N = 1, W = 700, Hours = 168, Id = "bach_cau_tien_don" } },
            new HkRow { Name = "Tam Thanh Tiên đơn", W = 700, Item = new DunCard { Name = "Tam Thanh Tiên đơn", G = 2, D = 1, P = 1099, N = 1, W = 700, Hours = 168, Id = "tam_thanh_tien_don" } },
            new HkRow { Name = "Lục Thần Tiên đơn", W = 700, Item = new DunCard { Name = "Lục Thần Tiên đơn", G = 2, D = 1, P = 1066, N = 1, W = 700, Hours = 168, Id = "luc_than_tien_don" } },
            new HkRow { Name = "Tụ Linh Tiên Đơn", W = 300, Item = new DunCard { Name = "Tụ Linh Tiên Đơn", G = 2, D = 1, P = 30460, N = 1, W = 300, Hours = 168, Id = "tu_linh_tien_don" } },
            new HkRow { Name = "Quân Công Chương", W = 600, Item = new DunCard { Name = "Quân Công Chương", G = 2, D = 1, P = 9999, N = 1, W = 600, Hours = 168, Id = "quan_cong_chuong" } },
            new HkRow { Name = "Quân Công Đại", W = 170, Item = new DunCard { Name = "Quân Công Đại", G = 2, D = 1, P = 9998, N = 1, W = 170, Hours = 168, Id = "quan_cong_dai" } },
            new HkRow { Name = "Quân Công Huy Hoàng", W = 69, Item = new DunCard { Name = "Quân Công Huy Hoàng", G = 2, D = 1, P = 9977, N = 1, W = 69, Hours = 168, Id = "quan_cong_huy_hoang" } },
            new HkRow { Name = "Sách kỹ năng thú nuôi cấp 1 (ngẫu nhiên 15 loại)", W = 622 },
            new HkRow { Name = "Bạch Kim Rương", W = 39, Item = new DunCard { Name = "Bạch Kim Rương", G = 2, D = 1, P = 30343, N = 1, W = 39, Id = "bach_kim_ruong" } },
        };
        /// <summary>Bạch Kim Rương (VET_PLATINA_BOX_AWARD, platina_box.lua), 10.000</summary>
        public static readonly HkRow[] BACH_KIM =
        {
            new HkRow { Name = "Kinh nghiệm", W = 2600, Xp = 10000000 },
            new HkRow { Name = "Tiền", W = 1000, Money = 790000 },
            new HkRow { Name = "Quân Công Chương", W = 2600, Item = new DunCard { Name = "Quân Công Chương", G = 2, D = 1, P = 9999, N = 1, W = 2600, Hours = 168, Id = "quan_cong_chuong" } },
            new HkRow { Name = "Quân Công Đại", W = 1000, Item = new DunCard { Name = "Quân Công Đại", G = 2, D = 1, P = 9998, N = 1, W = 1000, Hours = 168, Id = "quan_cong_dai" } },
            new HkRow { Name = "Quân Công Huy Hoàng", W = 500, Item = new DunCard { Name = "Quân Công Huy Hoàng", G = 2, D = 1, P = 9977, N = 1, W = 500, Hours = 168, Id = "quan_cong_huy_hoang" } },
            new HkRow { Name = "Túi Thiên Thạch Tinh Thạch", W = 100, Item = new DunCard { Name = "Túi Thiên Thạch Tinh Thạch", G = 2, D = 1, P = 3356, N = 1, W = 100, Hours = 168, Id = "tui_tttt" } },
            new HkRow { Name = "Thiên Thạch linh thạch", W = 100, Item = new DunCard { Name = "Thiên Thạch linh thạch", G = 2, D = 1, P = 1068, N = 1, W = 100, Hours = 168, Id = "thien_thach_linh_thach" } },
            new HkRow { Name = "Định Hồn Thiên Thạch Thần Thạch", W = 100, Item = new DunCard { Name = "Định Hồn Thiên Thạch Thần Thạch", G = 2, D = 1, P = 1067, N = 1, W = 100, Hours = 168, Id = "dinh_hon_tttt" } },
            new HkRow { Name = "Đại Định Hồn", W = 100, Item = new DunCard { Name = "Đại Định Hồn", G = 2, D = 1, P = 1113, N = 1, W = 100, Hours = 168, Id = "dai_dinh_hon" } },
            new HkRow { Name = "Sách kỹ năng thú nuôi cấp 1 (ngẫu nhiên 15 loại)", W = 1200 },
            new HkRow { Name = "Sách kỹ năng thú nuôi cấp 2 (ngẫu nhiên 15 loại)", W = 600 },
            new HkRow { Name = "Thần Tài Bảo Rương", W = 100, Item = new DunCard { Name = "Thần Tài Bảo Rương", G = 2, D = 1, P = 30344, N = 1, W = 100, Id = "than_tai_bao_ruong" } },
        };
        /// <summary>Thần Tài Bảo Rương (VET_MAMMON_BOX_AWARD, mammon_box.lua), 10.000</summary>
        public static readonly HkRow[] THAN_TAI =
        {
            new HkRow { Name = "Kinh nghiệm", W = 1500, Xp = 50000000 },
            new HkRow { Name = "Kinh nghiệm", W = 1500, Xp = 100000000 },
            new HkRow { Name = "Kinh nghiệm", W = 500, Xp = 200000000 },
            new HkRow { Name = "Túi Thiên Thạch Tinh Thạch", W = 1000, Item = new DunCard { Name = "Túi Thiên Thạch Tinh Thạch", G = 2, D = 1, P = 3356, N = 1, W = 1000, Hours = 168, Id = "tui_tttt" } },
            new HkRow { Name = "Thiên Thạch linh thạch", W = 1000, Item = new DunCard { Name = "Thiên Thạch linh thạch", G = 2, D = 1, P = 1068, N = 1, W = 1000, Hours = 168, Id = "thien_thach_linh_thach" } },
            new HkRow { Name = "Định Hồn Thiên Thạch Thần Thạch", W = 1000, Item = new DunCard { Name = "Định Hồn Thiên Thạch Thần Thạch", G = 2, D = 1, P = 1067, N = 1, W = 1000, Hours = 168, Id = "dinh_hon_tttt" } },
            new HkRow { Name = "Đại Định Hồn", W = 1000, Item = new DunCard { Name = "Đại Định Hồn", G = 2, D = 1, P = 1113, N = 1, W = 1000, Hours = 168, Id = "dai_dinh_hon" } },
            new HkRow { Name = "Bao tinh thạch Thiên Thạch", W = 250, Item = new DunCard { Name = "Bao tinh thạch Thiên Thạch", G = 2, D = 1, P = 1051, N = 1, W = 250, Hours = 168, Id = "bao_tinh_thach_thien_thach" } },
            new HkRow { Name = "Sách kỹ năng thú nuôi cấp 1 (ngẫu nhiên 15 loại)", W = 1000 },
            new HkRow { Name = "Sách kỹ năng thú nuôi cấp 2 (ngẫu nhiên 15 loại)", W = 1000 },
            new HkRow { Name = "Sách kỹ năng thú nuôi cấp 3 (ngẫu nhiên 15 loại)", W = 200 },
            new HkRow { Name = "Sách kỹ năng thú nuôi cấp 4 (ngẫu nhiên 15 loại)", W = 50 },
        };
        /// <summary>Nhóm con của dòng kiểu 31 (gọi hàm LSB_XingKe_Award, LSB_TianYi_Award, LSB_XuanYuan_Award)</summary>
        public static HkRow[] Sub(string k) => k == "xingke" ? XINGKE : k == "tianyi" ? TIANYI : k == "xuanyuan" ? XUANYUAN : null;
    }
}
