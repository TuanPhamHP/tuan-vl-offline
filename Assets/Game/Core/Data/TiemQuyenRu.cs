// Tiệm quyến rũ (equip_shop 3080, thời trang đợt 2 vòng T5, docs/thiet-ke/thoi-trang.md mục 15): server mở bằng nút trong tủ áo (hàm c2s 88 →
// show_equip_shop(3080)); mỗi hàng đòi tổng Mị lực tới mốc (task 3461) và trừ "điểm quyến rũ dùng được" (task 3463). Bảng hàng sinh ở
// TiemQuyenRuGen.cs (Tools/Jx2Gen/gen_tqr.py); tệp này là luật.
using System;
using System.Collections.Generic;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    public static partial class TiemQuyenRu
    {
        /// <summary>
        /// Điểm quyến rũ dùng được: task 3463 do engine cộng, script server chỉ đọc. Game [Đ]: điểm đã cộng ở K_DUNG, mốc tổng Mị lực đã cộng ở
        /// K_MOC; tổng Mị lực vượt mốc thì phần vượt thành điểm dùng được (Mị lực giảm vì ngựa hết hạn rồi tăng lại không cộng hai lần)
        /// </summary>
        public const string K_DUNG = "mi_luc_dung", K_MOC = "mi_luc_moc";
        /// <summary>Điểm dùng được hiện có (chỉ đọc; phần chưa cộng tính thẳng từ tổng Mị lực)</summary>
        public static double Usable(Char c)
        {
            if (c?.Mats == null) return 0;
            return Math.Max(0, c.Mats[K_DUNG]) + Math.Max(0, ThoiTrang.Charm(c) - Math.Max(0, c.Mats[K_MOC]));
        }

        /// <summary>
        /// Loại hàng: hộp ngoại trang (mở ngay khi đổi [Đ]), thú cưỡi, trang sức đeo hông (món 0,119/120/121, có hình từ vòng T11) hay túi trang
        /// sức 2/1/315xx (khóa: bảng other.txt trỏ script\item\ornament_bag.lua mà server không có tệp này, túi không mở được)
        /// </summary>
        public const string K_BOX = "hop", K_MOUNT = "ngua", K_ORN = "trang_suc", K_BAG = "tui_trang_suc";
        public static string Kind(string jx)
        {
            if (jx == null) return null;
            if (jx.StartsWith("0,105,", StringComparison.Ordinal)) return K_MOUNT;
            if (jx.StartsWith("0,119,", StringComparison.Ordinal) || jx.StartsWith("0,120,", StringComparison.Ordinal) || jx.StartsWith("0,121,", StringComparison.Ordinal)) return K_ORN;
            foreach (var b in BOXES) if (b.Box == jx) return K_BOX;
            return K_BAG;   // túi trang sức 2/1/315xx
        }
        /// <summary>Mã món trang sức của game ("119_17") ứng với hàng 0,119,17; hàng khác thì null</summary>
        public static string OrnOf(string jx) => Kind(jx) == K_ORN ? jx.Substring(2).Replace(',', '_') : null;
        /// <summary>Id thú cưỡi của game ứng với món 0,105,p (Mounts: "ma" + p)</summary>
        public static string MountOf(string jx) => jx != null && jx.StartsWith("0,105,", StringComparison.Ordinal) ? "ma" + jx.Substring(6) : null;
        /// <summary>
        /// Mẫu món mở ra từ hộp, túi của hàng jx theo dáng body (thử trên chân dung ở Tủ áo, thoi-trang.md mục 15.7): hộp ngoại trang theo
        /// BOXES (ib_present_box.lua); túi trang sức 2/1/315xx theo lời dẫn client other.txt "Mở nhận 1 bộ trang sức đeo hông &lt;tên&gt; tương
        /// ứng", tức các món ngăn trang sức cùng tên nhóm, cùng dáng [Đ] (server không có script mở túi nên vẫn không đổi được). Hàng khác
        /// thì danh sách rỗng
        /// </summary>
        public static List<string> Contents(string jx, string name, int body)
        {
            var r = new List<string>(); string k = Kind(jx);
            if (k == K_BOX) { foreach (var b in BOXES) if (b.Box == jx && b.Body == body) r.Add(b.T); }
            else if (k == K_BAG) { foreach (var x in TrangSuc.ORNS) if (x.Body == body && x.Group == name) r.Add(x.T); }
            return r;
        }
        /// <summary>Hàng hợp giới tính, dáng của người chơi (−1 là mọi)</summary>
        public static bool Fits((int Id, string Name, string Jx, int Sex, int Body, double Limit, double Cost, string Extra) w, Char c)
        {
            int body = ThoiTrang.BodyOf(c), sex = body == 3 ? 2 : 1;
            return (w.Sex < 0 || w.Sex == sex) && (w.Body < 0 || w.Body == body);
        }
    }
}
