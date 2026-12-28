// Sinh bởi Tools/Jx2Gen/gen_mob_xp.py từ settings/npcs.txt của server JX2; đừng sửa tay (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 7).
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class XpJx2Mob
    {
        /// <summary>Đường thẳng kinh nghiệm theo cấp A + B × cấp: bình phương nhỏ nhất trên 101 mẫu quái thường cấp 60 tới 99 của game</summary>
        public const double A = -410.6314, B = 19.6358;
        /// <summary>Mẫu quái thường từ cấp 68 (khóa MobDef.Id): cấp mẫu, "Trị kinh nghiệm 1"</summary>
        public static readonly Dictionary<string, double[]> MOB = new Dictionary<string, double[]>
        {
            ["jxm_27"] = new double[] { 68, 752 }, // Kim Giáp
            ["jxm_39"] = new double[] { 92, 1830 }, // Cá sấu2
            ["jxm_90"] = new double[] { 68, 1080 }, // Hữu hộ pháp
            ["jxm_91"] = new double[] { 68, 1100 }, // Hắc bào sứ giả1
            ["jxm_94"] = new double[] { 69, 1165 }, // Nam đệ tử1
            ["jxm_95"] = new double[] { 69, 1200 }, // Nam đệ tử2
            ["jxm_100"] = new double[] { 75, 909 }, // Oa Khấu1
            ["jxm_154"] = new double[] { 99, 1700 }, // Phi Thiên3
            ["jxm_157"] = new double[] { 96, 1500 }, // Yêu Hồ3
            ["jxm_164"] = new double[] { 69, 797 }, // Thạch Nhân1
            ["jxm_170"] = new double[] { 70, 849 }, // Hỏa kỳ lân1
            ["jxm_178"] = new double[] { 68, 752 }, // ác Quỷ
            ["jxm_187"] = new double[] { 96, 2152 }, // Thiên Binh1
            ["jxm_191"] = new double[] { 69, 797 }, // Tiên Nữ1
            ["jxm_339"] = new double[] { 88, 1330 }, // Nữ Kiếm tiên
            ["jxm_340"] = new double[] { 86, 1240 }, // Nữ Địch tiên
            ["jxm_341"] = new double[] { 78, 949 }, // Nữ Tiêu tiên
            ["jxm_342"] = new double[] { 82, 1000 }, // Nữ Tỳ Bà tiên
            ["jxm_343"] = new double[] { 85, 1100 }, // Nữ cầm tiên
            ["jxm_344"] = new double[] { 84, 1060 }, // Nữ tản tiên
            ["jxm_358"] = new double[] { 80, 1860 }, // Thương tượng
            ["jxm_359"] = new double[] { 80, 1598 }, // Kiếm tượng
            ["jxm_360"] = new double[] { 75, 1555 }, // Cung tượng
            ["jxm_361"] = new double[] { 76, 1400 }, // Đồng tượng
            ["jxm_712"] = new double[] { 80, 1000 }, // Xi Hỏa cao thủ
            ["jxm_1111"] = new double[] { 68, 752 }, // ác là
            ["jxm_1129"] = new double[] { 85, 1200 }, // Ma Ni Tăng
            ["jxm_1130"] = new double[] { 85, 1200 }, // Đà La Ni Tăng
            ["jxm_1420"] = new double[] { 69, 930 }, // Tây Bắc Yên Hán
            ["jxm_1423"] = new double[] { 70, 1165 }, // Nhất Phẩm Đường ám Sáy Sứ
            ["jxm_1424"] = new double[] { 90, 1200 }, // Kẻ đào mộ
            ["jxm_1425"] = new double[] { 75, 1500 }, // Tây Hạ Võ Sĩ
            ["jxm_1426"] = new double[] { 75, 1666 }, // Tây Hạ Dũng Sĩ
            ["jxm_1427"] = new double[] { 85, 1723 }, // Dược Nhân
            ["jxm_1429"] = new double[] { 90, 1777 }, // Sa Mạc Hành Nhân
            ["jxm_1430"] = new double[] { 93, 1999 }, // Đọat Bảo Nhân
            ["jxm_1477"] = new double[] { 88, 1400 }, // Binh sĩ Hồi Phong trại
            ["jxm_1535"] = new double[] { 90, 1500 }, // Nam hồ yêu
            ["jxm_1536"] = new double[] { 94, 1666 }, // Nữ hồ yêu
            ["jxm_2214"] = new double[] { 85, 1100 }, // Lam Kỳ Thích Khách
            ["jxm_2215"] = new double[] { 85, 1100 }, // Thích Khách Hoàng Kỳ
            ["jxm_2216"] = new double[] { 85, 1100 }, // Thích Khách Hồng Kỳ
            ["jxm_2217"] = new double[] { 85, 1100 }, // Thích Khách Bạch Kỳ
            ["jxm_2218"] = new double[] { 85, 1100 }, // Thích Khách Hắc Kỳ
            ["jxm_2259"] = new double[] { 95, 1400 }, // Ninh Nguyệt Tiên Tử
            ["jxm_2260"] = new double[] { 95, 1400 }, // Ninh Nguyệt Sứ
            ["jxm_2261"] = new double[] { 95, 1400 }, // Thiên Âm Thích Khách
            ["jxm_2262"] = new double[] { 95, 1400 }, // Thạch Tinh
            ["jxm_2263"] = new double[] { 95, 1400 }, // Hồ Tinh
            ["jxm_2435"] = new double[] { 85, 1100 }, // Dã nhân
            ["jxm_2436"] = new double[] { 85, 1100 }, // Nguyệt Đàn Giáo Chúng
            ["jxm_2437"] = new double[] { 85, 1100 }, // Nguyệt Đàn Thuật Sĩ
            ["jxm_2438"] = new double[] { 85, 1100 }, // Thương Ưng
            ["jxm_2439"] = new double[] { 85, 1100 }, // Mao ngưu cao nguyên
            ["jxm_2440"] = new double[] { 85, 1100 }, // Bộ tộc phản loạn
            ["jxm_2441"] = new double[] { 85, 1100 }, // Tinh Đàn Giáo Chúng
            ["jxm_2442"] = new double[] { 85, 1100 }, // Tinh Đàn Thuật Sĩ
            ["jxm_2443"] = new double[] { 85, 1100 }, // Vệ Thú Phản Quân
            ["jxm_2444"] = new double[] { 85, 1100 }, // Vệ Thú Thủ Lĩnh
            ["jxm_2445"] = new double[] { 85, 1100 }, // Chất Tử Phản Quân
            ["jxm_2446"] = new double[] { 85, 1100 }, // Chất Tử Tướng Lĩnh
            ["jxm_2447"] = new double[] { 85, 1100 }, // Thần Đàn Giáo Chúng
            ["jxm_2448"] = new double[] { 85, 1100 }, // Thần Đàn Thuật Sĩ
            ["jxm_2449"] = new double[] { 85, 1100 }, // Bạch Linh Tự Tăng Nhân
            ["jxm_2450"] = new double[] { 85, 1100 }, // Hoàng Tộc Phản Quân
            ["jxm_2451"] = new double[] { 85, 1100 }, // Hoàng Tộc Tướng Lĩnh
            ["jxm_2452"] = new double[] { 85, 1100 }, // Trường Mao Tượng
            ["jxm_2502"] = new double[] { 85, 1100 }, // Nhật đàn hộ pháp
            ["jxm_2503"] = new double[] { 85, 1100 }, // Nguyệt Đàn Hộ Pháp
            ["jxm_2504"] = new double[] { 85, 1100 }, // Tinh Đàn Hộ Pháp
            ["jxm_2505"] = new double[] { 85, 1100 }, // Thần Đàn Hộ Pháp
            ["jxm_2506"] = new double[] { 85, 1100 }, // Lưu Vong ác Đồ
            ["jxm_2507"] = new double[] { 85, 1100 }, // Giang Hồ Tiêu Tiểu
            ["jxm_2508"] = new double[] { 85, 1100 }, // Nhai Thượng Sơn Tặc
            ["jxm_2509"] = new double[] { 85, 1100 }, // Hoa Tông Môn Nhân
            ["jxm_3075"] = new double[] { 85, 1100 }, // Giang Hồ Hỗn Hỗn
            ["jxm_3076"] = new double[] { 95, 1723 }, // Thục Sơn Vượn to
            ["jxm_3077"] = new double[] { 90, 1400 }, // Sát thủ Thiên Âm Giáo
            ["jxm_3078"] = new double[] { 90, 1400 }, // Thiên Âm Giáo Mật thám
        };
    }
}
