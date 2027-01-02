// Chuyển môn phái bằng Tu Luyện Châu (chủ dự án chốt 02/01/2027, docs/thiet-ke/chuyen-phai.md): đổi ở Sứ giả môn phái, dùng trong Túi đồ để
// sang phái hay nhánh khác. Luật chuyển theo hệ Phụ Tu của server KSG (ksgvn/functions/phutu_functions.lua): xóa võ công phái cũ, học sẵn võ
// công phái mới, cấp chiêu trấn phái lưu riêng từng chiêu, tẩy tiềm năng; tốn vật phẩm thay vì miễn phí. Lệnh ở Sim/Game.ChuyenPhai.cs
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class ChuyenPhai
    {
        /// <summary>Tu Luyện Châu (2/1/50017 của server KSG, món đổi phái của hệ Phụ Tu): tên, icon theo server, luôn khóa như server (không giao dịch)</summary>
        public const string TLC = "tu_luyen_chau";
        /// <summary>Số lần trùng sinh tối thiểu để chuyển phái</summary>
        public const double REBIRTH_MIN = 1;
        /// <summary>Vật đổi một Tu Luyện Châu ở Sứ giả môn phái: 3 Thiên Môn Kim Lệnh, 3 Thiên Cang Lệnh, 3 Hoàng Kim Đại Hồng Bao (đầy), 3 Nữ Oa Tinh Thạch</summary>
        public static readonly (string Id, double N)[] COST =
        {
            (TrangBiBo.KIM, 3), (TrangBiBo.CANG, 3), (TrangBiBo.HB_DAY, 3), ("nu_oa_tinh_thach", 3),
        };
        /// <summary>Khóa c.Mats lưu cấp chiêu trấn phái theo id chiêu khi rời phái (task 5040 của server), quay lại phái thì lấy lại</summary>
        public const string K_TRAN = "cp_tran_";

        /// <summary>
        /// Tên, icon theo server (icon Nguyên Thạch trung cấp 中级原石 như server mượn, ô LatVat.CELL + 23); lời dẫn tạm do agent code viết, chờ agent
        /// thiết kế (giao-dien/duoc-pham-cua-hang.md mục Chưa chốt)
        /// </summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [TLC] = new GoodsLook { Name = "Tu Luyện Châu", Kind = "Thần bí", Desc = "Hạt châu giúp người đã trùng sinh bỏ võ công cũ, chuyển sang môn phái khác.", Art = "jx2goods:" + (LatVat.CELL + 23), Quality = 4 },
        };

        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine); null khi không phải Tu Luyện Châu</summary>
        public static string UseLine(string id) => id != TLC ? null
            : "Dùng: chuyển sang phái hay nhánh khác (đã trùng sinh ít nhất một lần). Tẩy toàn bộ tiềm năng, cởi mọi trang bị về hành trang, bỏ võ công phái cũ, học sẵn võ công phái mới.";
    }
}
