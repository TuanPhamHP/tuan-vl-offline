// Thẻ Phong Hoa của Tủ áo (docs/thiet-ke/thoi-trang.md mục 15.8; nghiên cứu research/mon-pho-ban/nhom-b-he-khac.md mục 2; chủ dự án chốt
// 27/12/2026): Phiếu Đổi Ngoại Trang 2/1/31233 là món hàng, cùng điểm Phong Hoa (task 3407, c.Mats[TrangSuc.K_PTS]) đổi hàng của Tiệm Phong Hoa
// 3071 và phần trả phiếu của Tiệm Trang Sức Phong Hoa 3128 theo equip_shop_exchange (CostItem phiếu, CostTaskValue điểm). Không có NPC Đại Sứ
// Phong Hoa (server tắt NPC, "chuyển vào hộp"), ngăn Trang sức bán bằng điểm giữ nguyên nên hai đường mua song song. Bảng hàng, túi sinh ở
// PhongHoaGen.cs (Tools/Jx2Gen/gen_phonghoa.py); tệp này là luật.
using System;
using System.Collections.Generic;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    public static partial class PhongHoa
    {
        /// <summary>Phiếu Đổi Ngoại Trang 2/1/31233 (other.txt dòng 2624): chồng 9999, không vứt, không giao dịch; icon ô CELL của atlas món hàng</summary>
        public const string PHIEU = "phieu_doi_ngoai_trang";
        /// <summary>Ô atlas jx2goods của phiếu (gen_goods.py PH_FIRST_CELL, khối ô cố định 360 tới 369)</summary>
        public const int CELL = 360;
        public static bool IsGoods(string id) => id == PHIEU;
        /// <summary>Dòng công dụng trên thẻ món (câu agent code tự viết, chờ agent thiết kế viết lại: thoi-trang.md mục 14)</summary>
        public static string UseLine(string id) => id == PHIEU ? "Đổi ở thẻ Phong Hoa của Tủ áo, mỗi lần kèm điểm Phong Hoa: ngoại trang, túi ngoại trang, Xe Tuần Lộc, trang sức đeo hông." : null;

        /// <summary>Thẻ món hàng: tên, lời dẫn của other.txt server; icon 普通外装兑换券a0</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [PHIEU] = new GoodsLook { Name = "Phiếu Đổi Ngoại Trang", Kind = "Thần bí", Desc = "Dùng để đổi ngoại trang, thu thập đủ số lượng nhất định có thể tìm Đại Sứ Phong Hoa đổi ngoại trang.", Art = "jx2goods:" + CELL, Quality = 3 },
        };

        /// <summary>
        /// Loại hàng: ngoại trang (món 0,108/109/110), trang sức đeo hông (0,119/120/121), thú cưỡi (0,105), túi ngoại trang mở ngay khi đổi theo
        /// BOXES (như hộp của Tiệm quyến rũ [Đ]) hay túi máy chủ không mở được (không có trong tBoxes của ib_present_box.lua, hay trỏ tệp script
        /// server không có: Thủ Tuế 31379, Vũ Châu 31362, Sương Khinh 31537, Yên Minh 31538) [Đ]
        /// </summary>
        public const string K_TT = "ngoai_trang", K_ORN = "trang_suc", K_MOUNT = "ngua", K_BOX = "tui", K_LOCK = "tui_khoa";
        public static string Kind(string jx)
        {
            if (jx == null) return null;
            if (jx.StartsWith("0,105,", StringComparison.Ordinal)) return K_MOUNT;
            if (jx.StartsWith("0,108,", StringComparison.Ordinal) || jx.StartsWith("0,109,", StringComparison.Ordinal) || jx.StartsWith("0,110,", StringComparison.Ordinal)) return K_TT;
            if (jx.StartsWith("0,119,", StringComparison.Ordinal) || jx.StartsWith("0,120,", StringComparison.Ordinal) || jx.StartsWith("0,121,", StringComparison.Ordinal)) return K_ORN;
            foreach (var b in BOXES) if (b.Box == jx) return K_BOX;
            return K_LOCK;
        }
        /// <summary>Mã mẫu của game ("108_668") ứng với hàng ngoại trang, trang sức 0,d,p; hàng khác thì null</summary>
        public static string TOf(string jx)
        {
            string k = Kind(jx);
            return k == K_TT || k == K_ORN ? jx.Substring(2).Replace(',', '_') : null;
        }
        /// <summary>Id thú cưỡi của game ứng với món 0,105,p (Mounts: "ma" + p)</summary>
        public static string MountOf(string jx) => jx != null && jx.StartsWith("0,105,", StringComparison.Ordinal) ? "ma" + jx.Substring(6) : null;
        /// <summary>Mẫu ngoại trang mở ra từ túi jx theo dáng body (BOXES); hàng khác hay túi không mở được thì danh sách rỗng</summary>
        public static List<string> Contents(string jx, int body)
        {
            var r = new List<string>();
            foreach (var b in BOXES) if (b.Box == jx && b.Body == body) r.Add(b.T);
            return r;
        }
        /// <summary>Lời dẫn của túi ngoại trang theo other.txt; hàng khác thì null</summary>
        public static string LoreOf(string jx)
        {
            foreach (var l in LORES) if (l.Jx == jx) return l.Lore;
            return null;
        }
        /// <summary>Hàng hợp giới tính, dáng của người chơi (−1 là mọi)</summary>
        public static bool Fits((int Id, int Shop, string Name, string Jx, int Sex, int Body, double Phieu, double Diem) w, Char c)
        {
            int body = ThoiTrang.BodyOf(c), sex = body == 3 ? 2 : 1;
            return (w.Sex < 0 || w.Sex == sex) && (w.Body < 0 || w.Body == body);
        }
        /// <summary>Chỉ số của hàng mã id trong WARES; −1 khi không có</summary>
        public static int IndexOf(int id)
        {
            for (int i = 0; i < WARES.Length; i++) if (WARES[i].Id == id) return i;
            return -1;
        }
    }
}
