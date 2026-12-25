// Tinh lực (精力) theo engine JX2 KEnergySystem và settings/energy_system.txt (research/tinh-luc/tinh_luc.md; chủ dự án chốt 25/12/2026):
// vé vào phó bản (Vạn Kiếm Trũng 15, Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung 20 mỗi người). Trần theo cấp, tự hồi 1 điểm mỗi 10 phút giờ
// thật kể cả lúc rời game (engine bù theo mốc giờ lúc vào), Tinh Lực Hoàn và Tiểu Tinh Lực Hoàn ở Ngự Các. Không phải "thể lực" (Data/TheLuc.cs)
// hay tiềm năng Nội công. Luật chạy ở Sim/Game.TinhLuc.cs.
using System;

namespace LacKiem.Data
{
    public static class TinhLuc
    {
        /// <summary>Khóa c.Mats: tinh lực đang có (16 bit cao của task 3140) và mốc giờ thật (ms UTC, c.Epoch) của lần hồi gần nhất (task 3141; 0 là chưa từng có trần)</summary>
        public const string K_POINTS = "tl_diem", K_AT = "tl_luc";
        /// <summary>Hồi 1 điểm mỗi 600 giây giờ thật (10.800 khung; client: "Mỗi 10 phút hồi phục 1 điểm Tinh Lực")</summary>
        public const double REGEN_MS = 600000;
        /// <summary>
        /// Trần theo cấp (energy_system.txt): 2 × cấp − 80, tối đa MAX; đã trùng sinh tính như cấp 100. Server bắt đầu từ cấp 80 (cấp 1-79 trần 0);
        /// chủ dự án chốt cho cấp 70 đã có tinh lực để vào Vạn Kiếm Trũng bản Thường từ cấp mở cửa (cấp 70 trần 60) [Đ]; cấp 101-125 của game
        /// kẹp ở MAX như người đã chuyển sinh của server
        /// </summary>
        public const double LVL_MIN = 70, MAX = 120;
        public static double Cap(double lvl, double rebirth) => rebirth > 0 ? MAX : lvl < LVL_MIN ? 0 : Math.Min(MAX, Math.Max(0, 2 * lvl - 80));

        /// <summary>
        /// Tinh Lực Hoàn 2,1,30555 (+100) và Tiểu Tinh Lực Hoàn 2,1,30556 (+20), Ngự Các 100 và 20 xu (ib.txt dòng 48, 49); kẹp trần, phần vượt mất;
        /// đang đầy hay chưa có trần thì không dùng được (vfs_item_drug.lua)
        /// </summary>
        public const string HOAN = "tinh_luc_hoan", TIEU_HOAN = "tieu_tinh_luc_hoan";
        public static double Gain(string id) => id == HOAN ? 100 : id == TIEU_HOAN ? 20 : 0;
    }
}
