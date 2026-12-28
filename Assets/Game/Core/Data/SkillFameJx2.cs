// Cổng danh vọng học chiêu thường của thế giới JX2 theo server (vòng A11, docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 3).
// Nguồn: cột thứ tư của bảng SKILLS trong script sư phụ phía server (ví dụ script/中原二区/武当/npc/武当道家.lua), hàm canlearnskill ở
// script/global/技能树操作.lua dòng 47 so GetReputation() với cột này cho mỗi lần học, lên cấp chiêu (showlimit(4): "chưa đủ điểm danh vọng
// để học võ công mới, hãy đi làm nhiệm vụ tích lũy điểm danh vọng"); chú thích của server ghi nhầm là cống hiến sư môn. Bảng đã gom ở
// ~/personal/jx2-assets/catalog/rules/skill-learn.json (cost[i][2]); số không đổi theo cấp chiêu. Chỉ giữ chiêu có trong SkillsJx2 và
// đòi từ 30 tới 1.200; võ công cấp 55, 80 (3.000, 10.000) đi theo Points.JX2_FAME_55, JX2_FAME_80 như vòng A0.
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class SkillFameJx2
    {
        /// <summary>Danh vọng server đòi khi học, lên cấp chiêu: số danh vọng, các id chiêu server (khóa "jx" + id trong SkillsJx2)</summary>
        static readonly Dictionary<int, int[]> BY_FAME = new Dictionary<int, int[]>
        {
            [30] = new[] { 24, 35, 47, 61, 78, 92, 105, 116, 149, 352, 367, 722, 735 },
            [50] = new[] { 25, 36, 48, 59, 77, 353, 368, 723, 736 },
            [60] = new[] { 62, 93, 109, 117, 127, 128, 129, 130, 131, 150, 354 },
            [80] = new[] { 49, 63, 79, 1023, 1025, 1058, 1059, 1087, 1088, 1089, 1134, 1136, 1137, 1170, 1171, 1222, 1223, 1224 },
            [100] = new[] { 26, 37, 50, 64, 80, 94, 107, 118, 132, 151, 355, 369, 724, 737 },
            [180] = new[] { 370, 725, 738 },
            [200] = new[] { 65, 81, 95, 356 },
            [220] = new[] { 371 },
            [300] = new[] { 27, 38, 51, 66, 82, 96, 108, 119, 133, 136, 152, 357, 372, 726, 739, 1024, 1026, 1060, 1061, 1062, 1090, 1092, 1094, 1138, 1139, 1141, 1172, 1173, 1225, 1226 },
            [400] = new[] { 134, 135, 153 },
            [500] = new[] { 28, 39, 52, 67, 68, 83, 97, 106, 120, 137, 154, 358, 373, 727, 740 },
            [600] = new[] { 40, 53, 69, 98, 138, 155, 359, 374, 728, 741 },
            [700] = new[] { 29, 70, 84, 110, 121, 360, 1027, 1028, 1029, 1063, 1064, 1065, 1091, 1093, 1095, 1140, 1142, 1143, 1174, 1175, 1227, 1228 },
            [800] = new[] { 41, 54, 71, 85, 99, 139, 156, 361, 375, 729, 742 },
            [1000] = new[] { 30, 42, 55, 72, 86, 100, 111, 122, 140, 141, 142, 143, 144, 157, 362, 376, 730, 743 },
            [1200] = new[] { 87, 1030, 1031, 1176, 1229 },
        };

        /// <summary>
        /// Bật cổng chiêu thường. Chủ dự án bật ngày 28/12/2026 (không chạy sim theo yêu cầu chủ dự án): bảng danh vọng nhiệm vụ đủ ở mọi dải
        /// cấp (DanhVongNhiemVuTheoCapTests); auto bỏ qua chiêu thiếu danh vọng (Game.LearnWhy trả "fame") nên không thử học lặp
        /// (nhiem-vu-quan-hung-viec-nho.md mục 3.2)
        /// </summary>
        public static bool ON = true;

        /// <summary>Id chiêu ("jx" + id server), danh vọng cần</summary>
        public static readonly Dictionary<string, double> FAME = Build();

        static Dictionary<string, double> Build()
        {
            var d = new Dictionary<string, double>();
            foreach (var kv in BY_FAME) foreach (int id in kv.Value) d["jx" + id] = kv.Key;
            return d;
        }
    }
}
