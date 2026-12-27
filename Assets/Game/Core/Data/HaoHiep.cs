// Trang sức Hào Hiệp (docs/thiet-ke/the-luc-ba-phe.md mục 5): ghép Hào Hiệp Giới 0/102/31126 hay Hào Hiệp Bội 0/102/31127 bằng Phối Phương Trang
// Sức Hào Hiệp 2/1/30878 (settings/static_script/item/item_haoxia_recipe.lua dòng 10, 94 tới 114). Món dưỡng thành như Kim Xà: mẫu, dòng thuộc tính
// ở KimXaData.cs (KimXa.HAO_HIEP, sinh bởi Tools/Jx2Gen/gen_kimxa.py). Luật ở Sim/Game.HaoHiep.cs.
namespace LacKiem.Data
{
    public static class HaoHiep
    {
        /// <summary>
        /// Công thức (server và VNG trùng nhau): 1 phối phương, 10 Lưu Li Kim, 20 Linh Thiết, 200 Hào Hiệp Lệnh, 100 vàng (Pay(100 × 10.000)). Ba nguyên
        /// liệu, không có Tiên Âm Ngọc: 9 Tiên Âm Ngọc chỉ có ở đường đổi Nhẫn Hào Hiệp (Phế) 31135, không làm
        /// </summary>
        public const double LUU_LI_KIM_N = 10, LINH_THIET_N = 20, HAO_HIEP_N = 200, VANG = 100;
        /// <summary>Hai món ghép ra (ComposeRing: 1 Hào Hiệp Giới, 2 Hào Hiệp Bội), khóa (gf_AddItemEx2 tham số thứ năm 1)</summary>
        public static readonly string[] OUT = { "102_31126", "102_31127" };
        public static readonly string[] OUT_NAME = { "Hào Hiệp Giới", "Hào Hiệp Bội" };
        /// <summary>Ghép cần hành trang trống 1 ô (gf_Judge_Room_Weight(1, 100))</summary>
        public const int ROOM = 1;
        /// <summary>Món nguyên liệu và số (thứ tự như bảng tHaoXiaRecipe)</summary>
        public static readonly (string Id, double N)[] MATS = { (BaPhe.LUU_LI_KIM, LUU_LI_KIM_N), (BaPhe.LINH_THIET, LINH_THIET_N), (VanSuc.HAO_HIEP, HAO_HIEP_N) };
    }
}
