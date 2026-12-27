// Món dễ còn lại của bảng thưởng (docs/thiet-ke/mon-chua-co.md mục 15, chủ dự án giao ngày 27/12/2026): Võ Lâm Bảo Điển 2/1/3206
// (item/wulinbaodian.lua) đổi mật tịch, Điểm Tinh Ngọc-Nhỏ 2/201/16 nâng thẳng Văn Sức lên +15 và Cổ Kim Thạch 2/201/14 (món boss thế giới
// đã có) nâng thẳng lên +10 theo cùng script isolate/functions/armory/item/armory_enhance.lua, bảng settings/item/enhance/armory_advance.txt.
// Tên, lời dẫn theo settings/item/other.txt, plate_item.txt của server (bỏ mã màu); icon client ở ô atlas 600, 601 (gen_goods.py
// MD_FIRST_CELL). Luật chạy ở Sim/Game.MonDe.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class MonDe
    {
        /* ---------- Khóa món hàng (c.Mats) ---------- */
        /// <summary>Võ Lâm Bảo Điển 2/1/3206, Điểm Tinh Ngọc-Nhỏ 2/201/16; Cổ Kim Thạch 2/201/14 là món của boss thế giới (WorldBoss.GOODS)</summary>
        public const string BAO_DIEN = "vo_lam_bao_dien", DIEM_TINH_NGOC = "diem_tinh_ngoc_nho", CO_KIM = "co_kim_thach";

        /* ---------- Cường hóa cao cấp Văn Sức (armory_advance.txt) ---------- */
        /// <summary>
        /// Cấp cường hóa đích của đá id theo armory_advance.txt: Cổ Kim Thạch dòng 2 (FinallyLevel 10), Điểm Tinh Ngọc-Nhỏ dòng 4 (FinallyLevel
        /// 15); cả hai SuccessProbability 100, FinallyQuality −1 và Bind −1 (giữ phẩm chất, giữ cờ khóa). 0 khi không phải đá cường hóa cao cấp.
        /// Điểm Tinh Ngọc 2/201/15 (dòng 3, lên +15 và Hoàn Mỹ) không có trong bảng thưởng nào của game nên chưa làm
        /// </summary>
        public static int AdvanceTo(string id) => id == CO_KIM ? 10 : id == DIEM_TINH_NGOC ? 15 : 0;

        /* ---------- Võ Lâm Bảo Điển (wulinbaodian.lua) ---------- */
        /// <summary>Lựa chọn change_miji(1): 5 Ngũ Hành Mật tịch 0/107/155 cùng 1 Bảo Điển đổi 1 Mật tịch ngũ hành toàn tập 0/107/157</summary>
        public const int BD_NGU_HANH = 1;
        /// <summary>
        /// Lựa chọn change_miji(3): 1 mật tịch sư môn sơ cấp của hệ phái mình (cuốn Mật tịch hay Tâm Pháp, cột 3, 4 của tGaojiMiji) cùng 1 Bảo
        /// Điển đổi cuốn sư môn trung cấp cùng hệ phái (cột 1). Lựa chọn 2 (Lăng Ba Vi Bộ đổi Lăng Ba Vi Bộ toàn tập 0/112/158) chưa làm vì game
        /// chưa có tuyệt kỹ Lăng Ba Vi Bộ
        /// </summary>
        public const int BD_SU_MON = 3;
        /// <summary>Id cuốn Ngũ Hành Mật tịch, Mật tịch ngũ hành toàn tập trong Jx2Books; số cuốn Ngũ Hành phải nộp</summary>
        public const int NGU_HANH = 155, NGU_HANH_TT = 157, NGU_HANH_N = 5;
        /// <summary>Số cuốn phải nộp của lựa chọn kind</summary>
        public static int BdNeed(int kind) => kind == BD_NGU_HANH ? NGU_HANH_N : 1;

        /// <summary>Món của nhóm này (Cổ Kim Thạch thuộc WorldBoss.GOODS nên không có ở đây)</summary>
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);

        /// <summary>Ô atlas jx2goods của món đầu (gen_goods.py MD_FIRST_CELL): Võ Lâm Bảo Điển ô 600, Điểm Tinh Ngọc-Nhỏ ô 601</summary>
        public const int CELL = 600;
        /// <summary>Tên, lời dẫn của other.txt (2/1/3206) và plate_item.txt (2/201/16) server</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [BAO_DIEN] = new GoodsLook { Name = "Võ Lâm Bảo Điển", Kind = "Thần bí", Desc = "Bảo điển ghi lại võ học trong võ lâm có thể tham khảo để sửa lại quyển mật tịch rách nát. Tuyển tập những mảnh mật tịch thành 1 quyển sẽ luyện được đến tầng 10.", Art = "jx2goods:600", Quality = 3 },
            [DIEM_TINH_NGOC] = new GoodsLook { Name = "Điểm Tinh Ngọc-Nhỏ", Kind = "Nguyên liệu", Desc = "Bảo ngọc dùng để làm trang trí cho Đằng Long Đồ Long Nhãn, có thể kích hoạt tiềm năng của Văn Sức, trực tiếp tăng cường Văn Sức lên cấp 15.", Art = "jx2goods:601", Quality = 4 },
        };

        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải món của nhóm này</summary>
        public static string UseLine(string id)
        {
            switch (id)
            {
                case BAO_DIEN: return "Dùng: " + Js.Grp(NGU_HANH_N) + " Ngũ Hành Mật tịch đổi 1 Mật tịch ngũ hành toàn tập luyện được tới tầng 10, hoặc 1 mật tịch sư môn sơ cấp của hệ phái mình đổi 1 cuốn trung cấp cùng hệ phái. Mỗi lần đổi mất một Bảo Điển.";
                case DIEM_TINH_NGOC: case CO_KIM: return "Dùng: nâng thẳng một Văn Sức đang dưới +" + Js.Grp(AdvanceTo(id)) + " lên +" + Js.Grp(AdvanceTo(id)) + ", chắc chắn thành công, phẩm chất giữ nguyên.";
            }
            return null;
        }
    }
}
