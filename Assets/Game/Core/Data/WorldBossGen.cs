// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_worldboss.py
// Chỗ ra của bốn boss thế giới: ô 32 đơn vị thế giới của server JX2 (script/function/world_boss/wb_define.lua) đổi ra ô sim của map
// game (jx2world.cell_sim), kéo về ô đi được gần nhất đi tới được từ điểm vào của map.
namespace LacKiem.Data
{
    public static class WorldBossGen
    {
        /// <summary>Theo thứ tự WorldBoss.BOSSES: năm chỗ ra, mỗi chỗ hai số x, y (ô sim)</summary>
        public static readonly double[][] POS =
        {
            // jx102 Đào Hoa đảo, lưới 354 ô; server (1564,2893); (1565,2700); (1398,2638); (1406,2874); (1476,2996)
            new double[] { 217.5, 156.5, 153.5, 91.5, 77.5, 126.5, 158.5, 202.5, 222.5, 219.5 },
            // jx508 Quang Minh đỉnh, lưới 312 ô; server (1684,3330); (1780,3118); (1665,3092); (1619,3253); (1538,3115)
            new double[] { 222.5, 208.5, 183.5, 105.5, 136.5, 135.5, 174.5, 204.5, 101.5, 185.5 },
            // jx401 Điểm Thương sơn, lưới 317 ô; server (1487,2892); (1566,2898); (1647,2965); (1568,3095); (1633,3188)
            new double[] { 69.5, 149.5, 97.5, 125.5, 146.5, 120.5, 163.5, 190.5, 216.5, 199.5 },
            // jx151 Vân Mộng Trạch, lưới 274 ô; server (1522,2970); (1537,2823); (1456,2781); (1443,2925); (1375,3045)
            new double[] { 170.5, 131.5, 126.5, 77.5, 85.5, 90.5, 129.5, 143.5, 146.5, 205.5 },
        };
    }
}
