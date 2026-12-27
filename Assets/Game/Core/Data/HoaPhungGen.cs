// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_hoaphung.py
// Chuỗi Hỏa Phụng và Vạn Linh Đài: tọa độ server đổi ra ô sim (jx2world.cell_sim; Vạn Linh Đài 8011 dùng lưới 6067), chỉ số mẫu Đông Trấn mộ
// Tướng quân (cùng luật gen_yenvan.py).
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class HoaPhungGen
    {
        /// <summary>Map của Đông Trấn mộ Tướng quân (Hoàng Lăng mộ thất tầng 2), Vạn Linh Đài, Côn Lôn</summary>
        public const string DTMTQ_MAP = "jx514", VLD_MAP = "jx8011", KL_MAP = "jx509";
        /// <summary>Đông Trấn mộ Tướng quân (1803, 2983); điểm vào Vạn Linh Đài (1554, 3222); chỗ về Côn Lôn (1586, 3117)</summary>
        public static readonly double[] DTMTQ = { 226.5, 111.5 }, VLD_ENTRY = { 46.5, 55.5 }, VLD_BACK = { 113.5, 57.5 };
        public static readonly Dictionary<string, YvMob> MOBS = new Dictionary<string, YvMob>
        {
            ["Trấn mộ lãnh quân"] = new YvMob { Key = "Trấn mộ lãnh quân", Row = 1440, Kind = 0, Boss = 1, Res = "镇墓领军", Hp = 8000000, AtkMin = 7000, AtkMax = 7000, Def = 100, DefP = 30, Dodge = 0, Acc = 4000, Spd = 12, AtkSeries = 0, DefSeries = 0, CritPt = 0, CritDmg = 0, AntiCrit = 0, AntiCritD = 0, PhaDich = 0, VoCu = 0, Recover = 17, FastRec = 0, Init = "", MDef = 100, MDefP = 30, Model = "jx2:enemy_316_316_316_316:80", Hk = 1.5 },
        };
        /// <summary>Kiểu hiển thị server của các mẫu NPC chuỗi (gen_npcs.py đọc để ghi hp_models.tsv)</summary>
        public static readonly string[] RES = { "镇墓领军", "昆仑男弟子", "盛世火炬台", "妖狐3", "天元法阵石柱", "昆仑掌门新", "火器房主管", "完颜希尹", "吐蕃药店掌柜", "武当掌门", "中原武器店老板" };
    }
}
