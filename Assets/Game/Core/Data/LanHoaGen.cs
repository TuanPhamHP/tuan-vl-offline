// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_lanhoa.py
// Bốn chỗ ra của boss Lan Hoa: ô 32 đơn vị thế giới của server JX2 (script/gmscript.lua, create_lanhua_boss_viet) đổi ra ô sim của map
// game (jx2world.cell_sim), kéo về ô đi được gần nhất đi tới được từ điểm vào của map.
namespace LacKiem.Data
{
    public static class LanHoaGen
    {
        /// <summary>Map của boss (server 606)</summary>
        public const string MAP = "jx606";
        /// <summary>Bốn chỗ ra, mỗi chỗ hai số x, y (ô sim); jx606 Thiên Môn trận nội, lưới 370 ô; server (1219,3129); (1295,3111); (1229,3053); (1398,2948)</summary>
        public static readonly double[] POS = { 186.5, 285.5, 206.5, 254.5, 164.5, 257.5, 186.5, 165.5 };
    }
}
