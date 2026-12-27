// Thần Binh Các trưởng lão: đổi Võ Lâm Hoàng Kim Lệnh lấy trang bị Sư Môn Hoàng Kim bộ 4 (docs/thiet-ke/chia-khoa-vang.md mục 3; chủ dự án chốt
// 27/12/2026 theo server JX2). Nguồn: online_activites/shimen_tier4/tier4.lua (VET_Tier4ExchaneEquip_Dlg, VET_Tier4ExchaneEquip), string.lua
// (VET_TB_TIER4_EXCHANGE_COST, VET_TB_TIER4_EXCHANGE_EQUIP, lời NPC), npc/spwan.lua (mẫu Tô Thức ở Tương Dương 350 (1470, 2811), dòng tạo NPC bị chú
// thích, chủ dự án chọn mở lại). Bảng món của server theo lưu phái và dáng người khớp đúng sư môn bộ 4 của items.tsv (dáng 1, 3 game có; mười bốn
// lưu phái cổ điển BossSuMon.ROUTES), nên cửa hàng lọc items.tsv thay vì chép bảng. Luật ở Sim/Game.ThanBinhCac.cs.
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class ThanBinhCac
    {
        /// <summary>NPC (Jx2Maps, sinh bởi jx2link.py) và vai</summary>
        public const string NPC = "jx350_tbc", ROLE = "thanbinhcac";
        /// <summary>Mỗi món (VET_TB_TIER4_EXCHANGE_COST và VET_Tier4ExchaneEquip): 999 Võ Lâm Hoàng Kim Lệnh, 2 Nữ Oa Tinh Thạch, 2.000 vàng, 2.000 điểm sư môn</summary>
        public const double HKL = 999, NU_OA = 2, VANG = 2000, SU_MON = 2000;
        /// <summary>Lời NPC của server (VET_TB_TIER4_NPC_DLG 8, 12, 13, 21)</summary>
        public const string SAY_INTRO = "Thần Binh Các được kiến lập từ Hán Triều, bên trong lưu giữ vô số thần binh lợi khí. Ta phụng mệnh đương kim Võ Lâm Minh Chủ khai thông Thần Binh Các mang thần binh tặng cho thiên hạ hào kiệt cùng chống Thát Lỗ. Nếu các hạ mang theo Võ Lâm Hoàng Kim Lệnh là có thể đến tìm ta đổi trang bị rồi. Hiện tại món trang bị được trao đổi là Trang bị Sư Môn Hoàng Kim bộ 4.",
            SAY_HELP = "Thông qua vượt ải Sát Thủ Đường và nhiệm vụ Võ Lâm Sứ Giả mỗi ngày có thể nhận được Võ Lâm Hoàng Kim Lệnh.",
            SAY_PICK = "Chú ý, trang bị được đổi sẽ phù hợp với thể hình cùng hệ phái của các hạ và đều được khóa.",
            SAY_NO_ROUTE = "Các hạ vẫn chưa gia nhập hệ phái, gia nhập hệ phái sau hãy tìm ta.",
            SAY_NONE = "Không có trang bị thích hợp!";
        /// <summary>Lưu phái có bảng đổi (mười bốn lưu phái cổ điển; tám hệ phái mới không có, server báo "Không có trang bị thích hợp!")</summary>
        public static bool HasRoute(string branch) => System.Array.IndexOf(BossSuMon.ROUTES, BossSuMon.Route(branch)) >= 0;
    }
}
