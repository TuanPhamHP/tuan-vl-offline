// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_dun_cards.py tnt (bảng trích research/thai-nhat-thap/tnt_rewards.tsv).
// Thưởng Thái Nhất Tháp: kinh nghiệm qua ải, Rương Đồng, Rương Bạc, lá miễn phí, lá trả phí của Kim Rương, nhóm con Linh Đồ và đá quý.
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class ThaiNhatThapCardsGen
    {
        /// <summary>Kinh nghiệm JX2 qua ải 1 tới 6 (chỉ số 0 trống), bản Thường và bản Anh Hùng (TYT_EXP_AWARD)</summary>
        public static readonly double[] XP_NORMAL = { 0, 2000000, 2200000, 3000000, 3300000, 3600000, 4000000 }, XP_HERO = { 0, 6000000, 7000000, 9000000, 9000000, 10000000, 12000000 };
        /// <summary>Bảng theo khóa nhóm thưởng của server và nhóm con</summary>
        public static readonly Dictionary<string, DunCard[]> TABLES = new Dictionary<string, DunCard[]>
        {
            ["TY_tong1"] = new[]
            {
                new DunCard { Name = "Mảnh Tu Chân Yếu Quyết", G = 2, D = 1, P = 30315, N = 1, W = 300000, Bind = true, Id = "manh_tu_chan_yeu_quyet" },
                new DunCard { Name = "Thiết Tinh cấp 1", G = 2, D = 1, P = 30533, N = 1, W = 300000, Bind = true, Id = "thiet_tinh_cap_1" },
                new DunCard { Name = "Thiết Tinh cấp 2", G = 2, D = 1, P = 30534, N = 1, W = 150000, Bind = true, Id = "thiet_tinh_cap_2" },
                new DunCard { Name = "Thiết Tinh cấp 3", G = 2, D = 1, P = 30535, N = 1, W = 100000, Bind = true, Id = "thiet_tinh_cap_3" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 150000, Id = "huan_chuong_anh_hung" },
            },
            ["TY_tong2"] = new[]
            {
                new DunCard { Name = "Tứ Linh Quy Nguyên Đơn", G = 2, D = 1, P = 30352, N = 1, W = 50000, Bind = true, Id = "tu_linh_quy_nguyen_don" },
                new DunCard { Name = "Bồi Nguyên Đơn", G = 2, D = 1, P = 30351, N = 1, W = 50000, Bind = true, Id = "boi_nguyen_don" },
                new DunCard { Name = "Mảnh Tu Chân Yếu Quyết", G = 2, D = 1, P = 30315, N = 1, W = 100000, Bind = true, Id = "manh_tu_chan_yeu_quyet" },
                new DunCard { Name = "Thiết Tinh cấp 1", G = 2, D = 1, P = 30533, N = 1, W = 200000, Bind = true, Id = "thiet_tinh_cap_1" },
                new DunCard { Name = "Thiết Tinh cấp 2", G = 2, D = 1, P = 30534, N = 1, W = 150000, Bind = true, Id = "thiet_tinh_cap_2" },
                new DunCard { Name = "Thiết Tinh cấp 3", G = 2, D = 1, P = 30535, N = 1, W = 140000, Bind = true, Id = "thiet_tinh_cap_3" },
                new DunCard { Name = "Viêm Linh Ti", G = 2, D = 1, P = 30671, N = 5, W = 40000, Id = "viem_linh_ti" },
                new DunCard { Name = "Da Ma Lang", G = 2, D = 1, P = 30672, N = 5, W = 30000, Id = "da_ma_lang" },
                new DunCard { Name = "Da Địa Long", G = 2, D = 1, P = 30673, N = 5, W = 30000, Id = "da_dia_long" },
                new DunCard { Name = "Huyền Viêm Thiết", G = 2, D = 1, P = 30670, N = 5, W = 10000, Id = "huyen_viem_thiet" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 200000, Id = "huan_chuong_anh_hung" },
            },
            ["TY_tong3"] = new[]
            {
                new DunCard { Name = "Tứ Linh Quy Nguyên Đơn", G = 2, D = 1, P = 30352, N = 1, W = 50000, Bind = true, Id = "tu_linh_quy_nguyen_don" },
                new DunCard { Name = "Bồi Nguyên Đơn", G = 2, D = 1, P = 30351, N = 1, W = 50000, Bind = true, Id = "boi_nguyen_don" },
                new DunCard { Name = "Mảnh Tu Chân Yếu Quyết", G = 2, D = 1, P = 30315, N = 1, W = 100000, Bind = true, Id = "manh_tu_chan_yeu_quyet" },
                new DunCard { Name = "Thiết Tinh cấp 1", G = 2, D = 1, P = 30533, N = 1, W = 200000, Bind = true, Id = "thiet_tinh_cap_1" },
                new DunCard { Name = "Thiết Tinh cấp 2", G = 2, D = 1, P = 30534, N = 1, W = 150000, Bind = true, Id = "thiet_tinh_cap_2" },
                new DunCard { Name = "Thiết Tinh cấp 3", G = 2, D = 1, P = 30535, N = 1, W = 140000, Bind = true, Id = "thiet_tinh_cap_3" },
                new DunCard { Name = "Viêm Linh Ti", G = 2, D = 1, P = 30671, N = 5, W = 50000, Id = "viem_linh_ti" },
                new DunCard { Name = "Da Ma Lang", G = 2, D = 1, P = 30672, N = 5, W = 20000, Id = "da_ma_lang" },
                new DunCard { Name = "Da Địa Long", G = 2, D = 1, P = 30673, N = 5, W = 20000, Id = "da_dia_long" },
                new DunCard { Name = "Huyền Viêm Thiết", G = 2, D = 1, P = 30670, N = 5, W = 10000, Id = "huyen_viem_thiet" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 210000, Id = "huan_chuong_anh_hung" },
            },
            ["TY_yin"] = new[]
            {
                new DunCard { Name = "Bạch Câu Hoàn", G = 2, D = 1, P = 270, N = 1, W = 50000, Hours = 168, Id = "bach_cau_hoan" },
                new DunCard { Name = "Đại Bạch Câu hoàn", G = 2, D = 1, P = 1007, N = 1, W = 50000, Hours = 168, Id = "dai_bach_cau_hoan" },
                new DunCard { Name = "Bạch Câu Tiên đơn", G = 2, D = 1, P = 1008, N = 1, W = 60000, Hours = 168, Id = "bach_cau_tien_don" },
                new DunCard { Name = "Đại Nhân sâm", G = 2, D = 0, P = 553, N = 1, W = 50000, Hours = 168, Id = "dai_nhan_sam" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 200000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 70000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 4, W = 8000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 10, W = 2000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 1, W = 50000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 2, W = 50000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Viêm Linh Ti", G = 2, D = 1, P = 30671, N = 50, W = 100000, Id = "viem_linh_ti" },
                new DunCard { Name = "Da Ma Lang", G = 2, D = 1, P = 30672, N = 50, W = 100000, Id = "da_ma_lang" },
                new DunCard { Name = "Da Địa Long", G = 2, D = 1, P = 30673, N = 50, W = 100000, Id = "da_dia_long" },
                new DunCard { Name = "Huyền Viêm Thiết", G = 2, D = 1, P = 30670, N = 30, W = 70000, Id = "huyen_viem_thiet" },
                new DunCard { Name = "Nón Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_tou" },
                new DunCard { Name = "áo Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_yi" },
                new DunCard { Name = "Quần Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_ku" },
                new DunCard { Name = "Linh Đồ Giới (ngẫu nhiên)", G = 0, D = 102, P = 30221, N = 1, W = 5000, Global = true, Tpl = "102_30221" },
                new DunCard { Name = "Linh Đồ Giới (ngẫu nhiên)", G = 0, D = 102, P = 30222, N = 1, W = 5000, Global = true, Tpl = "102_30222" },
            },
            ["TY_free1"] = new[]
            {
                new DunCard { Name = "Tu Chân Yếu Quyết", G = 2, D = 0, P = 554, N = 1, W = 50000, Hours = 168, Bind = true, Id = "tu_chan_yeu_quyet" },
                new DunCard { Name = "Thiên Lý Truyền Âm Phù Chỉ", G = 2, D = 1, P = 3508, N = 1, W = 30000, Bind = true, Id = "thien_ly_truyen_am" },
                new DunCard { Name = "Tứ Linh Quy Nguyên Đơn", G = 2, D = 1, P = 30352, N = 1, W = 40000, Hours = 168, Bind = true, Id = "tu_linh_quy_nguyen_don" },
                new DunCard { Name = "Bồi Nguyên Đơn", G = 2, D = 1, P = 30351, N = 1, W = 40000, Hours = 168, Bind = true, Id = "boi_nguyen_don" },
                new DunCard { Name = "Băng Tinh Thạch", G = 2, D = 1, P = 30554, N = 1, W = 40000, Bind = true, Id = "bang_tinh_thach" },
                new DunCard { Name = "Bạch Câu Hoàn", G = 2, D = 1, P = 270, N = 1, W = 40000, Hours = 168, Bind = true, Id = "bach_cau_hoan" },
                new DunCard { Name = "Tẩy Tâm Thạch Khoáng", G = 2, D = 1, P = 30536, N = 1, W = 50000, Id = "khoang_tay_tam_thach" },
                new DunCard { Name = "Luyện Lô Thiết Khoáng", G = 2, D = 1, P = 30537, N = 1, W = 60000, Id = "khoang_luyen_lo_thiet" },
                new DunCard { Name = "Huyền Viêm Thiết", G = 2, D = 1, P = 30670, N = 5, W = 40000, Id = "huyen_viem_thiet" },
                new DunCard { Name = "Thiết Tinh cấp 1", G = 2, D = 1, P = 30533, N = 1, W = 80000, Bind = true, Id = "thiet_tinh_cap_1" },
                new DunCard { Name = "Thiết Tinh cấp 2", G = 2, D = 1, P = 30534, N = 1, W = 80000, Bind = true, Id = "thiet_tinh_cap_2" },
                new DunCard { Name = "Thiết Tinh cấp 3", G = 2, D = 1, P = 30535, N = 1, W = 100000, Bind = true, Id = "thiet_tinh_cap_3" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 130000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 20000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 4, W = 8000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 10, W = 2000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Viêm Linh Ti", G = 2, D = 1, P = 30671, N = 5, W = 60000, Id = "viem_linh_ti" },
                new DunCard { Name = "Da Ma Lang", G = 2, D = 1, P = 30672, N = 5, W = 50000, Id = "da_ma_lang" },
                new DunCard { Name = "Da Địa Long", G = 2, D = 1, P = 30673, N = 5, W = 50000, Id = "da_dia_long" },
                new DunCard { Name = "Nhóm đầu Linh Đồ (Ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_tou" },
                new DunCard { Name = "Nhóm áo Linh Đồ (Ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_yi" },
                new DunCard { Name = "Nhóm Quần Linh Đồ (tương ứng)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_ku" },
            },
            ["TY_IB1"] = new[]
            {
                new DunCard { Name = "Bạch Câu Hoàn", G = 2, D = 1, P = 270, N = 1, W = 50000, Hours = 168, Id = "bach_cau_hoan" },
                new DunCard { Name = "Đại Bạch Câu hoàn", G = 2, D = 1, P = 1007, N = 1, W = 50000, Hours = 168, Id = "dai_bach_cau_hoan" },
                new DunCard { Name = "Bạch Câu Tiên đơn", G = 2, D = 1, P = 1008, N = 1, W = 60000, Hours = 168, Id = "bach_cau_tien_don" },
                new DunCard { Name = "Đại Nhân sâm", G = 2, D = 0, P = 553, N = 1, W = 50000, Hours = 168, Id = "dai_nhan_sam" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 200000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 70000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 4, W = 8000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 10, W = 2000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 1, W = 50000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 2, W = 50000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Viêm Linh Ti", G = 2, D = 1, P = 30671, N = 50, W = 100000, Id = "viem_linh_ti" },
                new DunCard { Name = "Da Ma Lang", G = 2, D = 1, P = 30672, N = 50, W = 100000, Id = "da_ma_lang" },
                new DunCard { Name = "Da Địa Long", G = 2, D = 1, P = 30673, N = 50, W = 100000, Id = "da_dia_long" },
                new DunCard { Name = "Huyền Viêm Thiết", G = 2, D = 1, P = 30670, N = 30, W = 70000, Id = "huyen_viem_thiet" },
                new DunCard { Name = "Nón Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_tou" },
                new DunCard { Name = "áo Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_yi" },
                new DunCard { Name = "Quần Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_ku" },
                new DunCard { Name = "Linh Đồ Giới (ngẫu nhiên)", G = 0, D = 102, P = 30221, N = 1, W = 5000, Global = true, Tpl = "102_30221" },
                new DunCard { Name = "Linh Đồ Giới (ngẫu nhiên)", G = 0, D = 102, P = 30222, N = 1, W = 5000, Global = true, Tpl = "102_30222" },
            },
            ["TY_free2"] = new[]
            {
                new DunCard { Name = "Tu Chân Yếu Quyết", G = 2, D = 0, P = 554, N = 1, W = 50000, Hours = 168, Bind = true, Id = "tu_chan_yeu_quyet" },
                new DunCard { Name = "Thiên Lý Truyền Âm Phù Chỉ", G = 2, D = 1, P = 3508, N = 1, W = 30000, Bind = true, Id = "thien_ly_truyen_am" },
                new DunCard { Name = "Tứ Linh Quy Nguyên Đơn", G = 2, D = 1, P = 30352, N = 1, W = 40000, Hours = 168, Bind = true, Id = "tu_linh_quy_nguyen_don" },
                new DunCard { Name = "Bồi Nguyên Đơn", G = 2, D = 1, P = 30351, N = 1, W = 40000, Hours = 168, Bind = true, Id = "boi_nguyen_don" },
                new DunCard { Name = "Băng Tinh Thạch", G = 2, D = 1, P = 30554, N = 1, W = 40000, Bind = true, Id = "bang_tinh_thach" },
                new DunCard { Name = "Bạch Câu Hoàn", G = 2, D = 1, P = 270, N = 1, W = 40000, Hours = 168, Bind = true, Id = "bach_cau_hoan" },
                new DunCard { Name = "Tẩy Tâm Thạch Khoáng", G = 2, D = 1, P = 30536, N = 1, W = 50000, Id = "khoang_tay_tam_thach" },
                new DunCard { Name = "Luyện Lô Thiết Khoáng", G = 2, D = 1, P = 30537, N = 1, W = 60000, Id = "khoang_luyen_lo_thiet" },
                new DunCard { Name = "Huyền Viêm Thiết", G = 2, D = 1, P = 30670, N = 10, W = 40000, Id = "huyen_viem_thiet" },
                new DunCard { Name = "Thiết Tinh cấp 1", G = 2, D = 1, P = 30533, N = 1, W = 80000, Bind = true, Id = "thiet_tinh_cap_1" },
                new DunCard { Name = "Thiết Tinh cấp 2", G = 2, D = 1, P = 30534, N = 1, W = 80000, Bind = true, Id = "thiet_tinh_cap_2" },
                new DunCard { Name = "Thiết Tinh cấp 3", G = 2, D = 1, P = 30535, N = 1, W = 100000, Bind = true, Id = "thiet_tinh_cap_3" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 130000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 20000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 4, W = 8000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 10, W = 2000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Viêm Linh Ti", G = 2, D = 1, P = 30671, N = 5, W = 60000, Id = "viem_linh_ti" },
                new DunCard { Name = "Da Ma Lang", G = 2, D = 1, P = 30672, N = 5, W = 50000, Id = "da_ma_lang" },
                new DunCard { Name = "Da Địa Long", G = 2, D = 1, P = 30673, N = 5, W = 50000, Id = "da_dia_long" },
                new DunCard { Name = "Nhóm Nón Linh Đồ (tương ứng)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_tou" },
                new DunCard { Name = "Nhóm áo Linh Đồ (tương ứng)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_yi" },
                new DunCard { Name = "Nhóm Quần Linh Đồ (tương ứng)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_ku" },
            },
            ["TY_IB2"] = new[]
            {
                new DunCard { Name = "Bạch Câu Hoàn", G = 2, D = 1, P = 270, N = 1, W = 50000, Hours = 168, Id = "bach_cau_hoan" },
                new DunCard { Name = "Đại Bạch Câu hoàn", G = 2, D = 1, P = 1007, N = 1, W = 50000, Hours = 168, Id = "dai_bach_cau_hoan" },
                new DunCard { Name = "Bạch Câu Tiên đơn", G = 2, D = 1, P = 1008, N = 1, W = 60000, Hours = 168, Id = "bach_cau_tien_don" },
                new DunCard { Name = "Đại Nhân sâm", G = 2, D = 0, P = 553, N = 1, W = 50000, Hours = 168, Id = "dai_nhan_sam" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 200000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 70000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 4, W = 8000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 10, W = 2000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 1, W = 50000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 2, W = 50000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Viêm Linh Ti", G = 2, D = 1, P = 30671, N = 50, W = 100000, Id = "viem_linh_ti" },
                new DunCard { Name = "Da Ma Lang", G = 2, D = 1, P = 30672, N = 50, W = 100000, Id = "da_ma_lang" },
                new DunCard { Name = "Da Địa Long", G = 2, D = 1, P = 30673, N = 50, W = 100000, Id = "da_dia_long" },
                new DunCard { Name = "Huyền Viêm Thiết", G = 2, D = 1, P = 30670, N = 30, W = 70000, Id = "huyen_viem_thiet" },
                new DunCard { Name = "Nón Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_tou" },
                new DunCard { Name = "áo Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_yi" },
                new DunCard { Name = "Quần Linh Đồ (Thể hình ngẫu nhiên)", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "lingtu_ku" },
                new DunCard { Name = "Linh Đồ Giới (ngẫu nhiên)", G = 0, D = 102, P = 30221, N = 1, W = 5000, Global = true, Tpl = "102_30221" },
                new DunCard { Name = "Linh Đồ Giới (ngẫu nhiên)", G = 0, D = 102, P = 30222, N = 1, W = 5000, Global = true, Tpl = "102_30222" },
            },
            ["YXTY_tong1"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 800000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 200000, Sub = "gem_lv1_normal" },
            },
            ["YXTY_tong2"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 650000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 300000, Sub = "gem_lv1_normal" },
                new DunCard { Name = "Đá quý cấp 2", G = 0, D = 0, P = 0, N = 1, W = 50000, Sub = "gem_lv2_normal" },
            },
            ["YXTY_tong3"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 550000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 400000, Sub = "gem_lv1_normal" },
                new DunCard { Name = "Đá quý cấp 2", G = 0, D = 0, P = 0, N = 1, W = 40000, Sub = "gem_lv2_normal" },
                new DunCard { Name = "Đá quý cấp 3", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "gem_lv3_normal" },
            },
            ["YXTY_yin"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 250000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 100000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 3, W = 50000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 1, W = 150000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Lưu Li Kim", G = 2, D = 1, P = 30684, N = 1, W = 20000, Id = "luu_li_kim" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 329000, Sub = "gem_lv1_normal" },
                new DunCard { Name = "Đá quý cấp 2", G = 0, D = 0, P = 0, N = 1, W = 80000, Sub = "gem_lv2_normal" },
                new DunCard { Name = "Đá quý cấp 3", G = 0, D = 0, P = 0, N = 1, W = 20000, Sub = "gem_lv3_normal" },
                new DunCard { Name = "Đá quý cấp 4", G = 0, D = 0, P = 0, N = 1, W = 1000, Global = true, Sub = "gem_lv4_normal" },
            },
            ["YXTY_jin1_free"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 350000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 100000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 3, W = 40000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 4, W = 10000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 400000, Sub = "gem_lv1_normal" },
                new DunCard { Name = "Đá quý cấp 2", G = 0, D = 0, P = 0, N = 1, W = 100000, Sub = "gem_lv2_normal" },
            },
            ["YXTY_jin1_IB"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 230000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 100000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 3, W = 50000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 1, W = 150000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Lưu Li Kim", G = 2, D = 1, P = 30684, N = 1, W = 20000, Id = "luu_li_kim" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 349000, Sub = "gem_lv1_normal" },
                new DunCard { Name = "Đá quý cấp 2", G = 0, D = 0, P = 0, N = 1, W = 80000, Sub = "gem_lv2_normal" },
                new DunCard { Name = "Đá quý cấp 3", G = 0, D = 0, P = 0, N = 1, W = 15000, Sub = "gem_lv3_normal" },
                new DunCard { Name = "Đá quý cấp 4", G = 0, D = 0, P = 0, N = 1, W = 5000, Global = true, Sub = "gem_lv4_normal" },
                new DunCard { Name = "Đá quý cấp 5", G = 0, D = 0, P = 0, N = 1, W = 1000, Global = true, Sub = "gem_lv5_normal" },
            },
            ["YXTY_jin2_free"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 350000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 100000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 3, W = 50000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 400000, Sub = "gem_lv1_normal" },
                new DunCard { Name = "Đá quý cấp 2", G = 0, D = 0, P = 0, N = 1, W = 90000, Sub = "gem_lv2_normal" },
                new DunCard { Name = "Đá quý cấp 3", G = 0, D = 0, P = 0, N = 1, W = 10000, Sub = "gem_lv3_normal" },
            },
            ["YXTY_jin2_IB"] = new[]
            {
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 1, W = 180000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 2, W = 100000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Huân chương anh hùng", G = 2, D = 1, P = 30499, N = 3, W = 50000, Id = "huan_chuong_anh_hung" },
                new DunCard { Name = "Thái Nhất Lệnh", G = 2, D = 1, P = 30687, N = 1, W = 250000, Global = true, Id = "thai_nhat_lenh" },
                new DunCard { Name = "Lưu Li Kim", G = 2, D = 1, P = 30684, N = 1, W = 20000, Id = "luu_li_kim" },
                new DunCard { Name = "Đá quý cấp 1", G = 0, D = 0, P = 0, N = 1, W = 299000, Sub = "gem_lv1_normal" },
                new DunCard { Name = "Đá quý cấp 2", G = 0, D = 0, P = 0, N = 1, W = 80000, Sub = "gem_lv2_normal" },
                new DunCard { Name = "Đá quý cấp 3", G = 0, D = 0, P = 0, N = 1, W = 15000, Sub = "gem_lv3_normal" },
                new DunCard { Name = "Đá quý cấp 4", G = 0, D = 0, P = 0, N = 1, W = 5000, Global = true, Sub = "gem_lv4_normal" },
                new DunCard { Name = "Đá quý cấp 5", G = 0, D = 0, P = 0, N = 1, W = 1000, Global = true, Sub = "gem_lv5_normal" },
            },
            ["gem_lv1_normal"] = new[]
            {
                new DunCard { Name = "HuyếtTríchThạch Lv1", G = 2, D = 22, P = 101, N = 1, W = 250000, Id = "dq_1_1" },
                new DunCard { Name = "NguyệtBạchThạch Lv1", G = 2, D = 22, P = 201, N = 1, W = 250000, Id = "dq_2_1" },
                new DunCard { Name = "Hổ Phách Thạch Cấp 1", G = 2, D = 22, P = 301, N = 1, W = 250000, Id = "dq_3_1" },
                new DunCard { Name = "Hắc Diệu Thạch Cấp 1", G = 2, D = 22, P = 401, N = 1, W = 250000, Id = "dq_4_1" },
            },
            ["gem_lv2_normal"] = new[]
            {
                new DunCard { Name = "HuyếtTríchThạch Lv2", G = 2, D = 22, P = 102, N = 1, W = 250000, Id = "dq_1_2" },
                new DunCard { Name = "NguyệtBạchThạch Lv2", G = 2, D = 22, P = 202, N = 1, W = 250000, Id = "dq_2_2" },
                new DunCard { Name = "Hổ Phách Thạch Cấp 2", G = 2, D = 22, P = 302, N = 1, W = 250000, Id = "dq_3_2" },
                new DunCard { Name = "Hắc Diệu Thạch Cấp 2", G = 2, D = 22, P = 402, N = 1, W = 250000, Id = "dq_4_2" },
            },
            ["gem_lv3_normal"] = new[]
            {
                new DunCard { Name = "HuyếtTríchThạch Lv3", G = 2, D = 22, P = 103, N = 1, W = 250000, Id = "dq_1_3" },
                new DunCard { Name = "NguyệtBạchThạch Lv3", G = 2, D = 22, P = 203, N = 1, W = 250000, Id = "dq_2_3" },
                new DunCard { Name = "Hổ Phách Thạch Cấp 3", G = 2, D = 22, P = 303, N = 1, W = 250000, Id = "dq_3_3" },
                new DunCard { Name = "Hắc Diệu Thạch Cấp 3", G = 2, D = 22, P = 403, N = 1, W = 250000, Id = "dq_4_3" },
            },
            ["gem_lv4_normal"] = new[]
            {
                new DunCard { Name = "HuyếtTríchThạch Lv4", G = 2, D = 22, P = 104, N = 1, W = 250000, Id = "dq_1_4" },
                new DunCard { Name = "NguyệtBạchThạch Lv4", G = 2, D = 22, P = 204, N = 1, W = 250000, Id = "dq_2_4" },
                new DunCard { Name = "Hổ Phách Thạch Cấp 4", G = 2, D = 22, P = 304, N = 1, W = 250000, Id = "dq_3_4" },
                new DunCard { Name = "Hắc Diệu Thạch Cấp 4", G = 2, D = 22, P = 404, N = 1, W = 250000, Id = "dq_4_4" },
            },
            ["gem_lv5_normal"] = new[]
            {
                new DunCard { Name = "HuyếtTríchThạch Lv5", G = 2, D = 22, P = 105, N = 1, W = 250000, Id = "dq_1_5" },
                new DunCard { Name = "NguyệtBạchThạch Lv5", G = 2, D = 22, P = 205, N = 1, W = 250000, Id = "dq_2_5" },
                new DunCard { Name = "Hổ Phách Thạch Cấp 5", G = 2, D = 22, P = 305, N = 1, W = 250000, Id = "dq_3_5" },
                new DunCard { Name = "Hắc Diệu Thạch Cấp 5", G = 2, D = 22, P = 405, N = 1, W = 250000, Id = "dq_4_5" },
            },
            ["lingtu_tou"] = new[]
            {
                new DunCard { Name = "Linh Đồ Mão", G = 0, D = 103, P = 30235, N = 1, W = 250000, Tpl = "103_30235" },
                new DunCard { Name = "Linh Đồ Mão", G = 0, D = 103, P = 30236, N = 1, W = 250000, Tpl = "103_30235" },
                new DunCard { Name = "Linh Đồ Mão", G = 0, D = 103, P = 30237, N = 1, W = 250000, Tpl = "103_30237" },
                new DunCard { Name = "Linh Đồ Mão", G = 0, D = 103, P = 30238, N = 1, W = 250000, Tpl = "103_30237" },
            },
            ["lingtu_yi"] = new[]
            {
                new DunCard { Name = "Linh Đồ Y", G = 0, D = 100, P = 30235, N = 1, W = 250000, Tpl = "100_30235" },
                new DunCard { Name = "Linh Đồ Y", G = 0, D = 100, P = 30236, N = 1, W = 250000, Tpl = "100_30235" },
                new DunCard { Name = "Linh Đồ Y", G = 0, D = 100, P = 30237, N = 1, W = 250000, Tpl = "100_30237" },
                new DunCard { Name = "Linh Đồ Y", G = 0, D = 100, P = 30238, N = 1, W = 250000, Tpl = "100_30237" },
            },
            ["lingtu_ku"] = new[]
            {
                new DunCard { Name = "Linh Đồ Trang (thương)", G = 0, D = 101, P = 30235, N = 1, W = 83333, Tpl = "101_30235" },
                new DunCard { Name = "Linh Đồ Trang (thương)", G = 0, D = 101, P = 30236, N = 1, W = 83333, Tpl = "101_30235" },
                new DunCard { Name = "Linh Đồ Trang (thương)", G = 0, D = 101, P = 30237, N = 1, W = 83333, Tpl = "101_30237" },
                new DunCard { Name = "Linh Đồ Trang (thương)", G = 0, D = 101, P = 30238, N = 1, W = 83333, Tpl = "101_30237" },
                new DunCard { Name = "Linh Đồ Trang (ngoại)", G = 0, D = 101, P = 30239, N = 1, W = 83333, Tpl = "101_30239" },
                new DunCard { Name = "Linh Đồ Trang (ngoại)", G = 0, D = 101, P = 30240, N = 1, W = 83333, Tpl = "101_30239" },
                new DunCard { Name = "Linh Đồ Trang (ngoại)", G = 0, D = 101, P = 30241, N = 1, W = 83333, Tpl = "101_30241" },
                new DunCard { Name = "Linh Đồ Trang (ngoại)", G = 0, D = 101, P = 30242, N = 1, W = 83333, Tpl = "101_30241" },
                new DunCard { Name = "Linh Đồ Trang (nội)", G = 0, D = 101, P = 30243, N = 1, W = 83334, Tpl = "101_30243" },
                new DunCard { Name = "Linh Đồ Trang (nội)", G = 0, D = 101, P = 30244, N = 1, W = 83334, Tpl = "101_30243" },
                new DunCard { Name = "Linh Đồ Trang (nội)", G = 0, D = 101, P = 30245, N = 1, W = 83334, Tpl = "101_30245" },
                new DunCard { Name = "Linh Đồ Trang (nội)", G = 0, D = 101, P = 30246, N = 1, W = 83334, Tpl = "101_30245" },
            },
        };
    }
}
