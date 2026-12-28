// Hoạt động cuối tuần "An Bang Định Quốc" của JX2 (vòng A7 của nhiem-vu-danh-vong.md, docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần B; chủ dự
// án giao 28/12/2026), dựng theo server JX2 gốc: script/task/weekend/task_head.lua (khung giờ CheckTime, bảng nguyên liệu, điểm công lao
// AddPlayerPoint, WEEK_MATERIAL), task_main.lua (nộp nguyên liệu supply_*, đổi thưởng get_award, award_240, get_cheap_exp, calculate_exp),
// task_trigger.lua Kill_All (rơi nguyên liệu), 甄子丹.lua (Đại sứ hoạt động cuối tuần), 中原一区/汴京/npc/大内总管.lua (Lễ quan đổi thưởng), NPC dựng ở
// script/global/autoexec.lua AddNpcWeekEnd. Vòng này làm phần nguyên liệu quân dụng (nguồn điểm của server đủ cho cả 9 lần đổi trong tuần:
// WEEK_MATERIAL 2.160 = 9 × 240); chuyển hàng, diệt Oa Khấu, gọi võ sư ngoại tộc chờ bản đồ Oa Khấu (mục "Còn lại" của tài liệu).
// Chỉ dữ liệu, không đụng Game hay World.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class CuoiTuan
    {
        public const string TITLE = "Hoạt động cuối tuần", SUB = "An Bang Định Quốc";
        /// <summary>Vai của Đại sứ hoạt động cuối tuần (NpcDef.Role): nộp nguyên liệu, xem công lao</summary>
        public const string ROLE = "cuoituan";
        /// <summary>Cấp tối thiểu [Đ]: server không chặn cấp (Kill_All rơi cho mọi người), game mở từ cấp 20 như vòng A7 đề xuất</summary>
        public const double LVL = 20;

        /// <summary>Bảy nguyên liệu quân dụng 2/0/307 tới 313 (task_head.lua material_table), id món hàng của game theo thứ tự server</summary>
        public const string QD_KT = "qd_khoang_thach", QD_GO = "qd_go", QD_LM = "qd_lua_mach", QD_TD = "qd_thuoc_da", QD_TT = "qd_to_tam", QD_DT = "qd_duoc_thao", QD_LH = "qd_linh_huyet";
        public static readonly string[] QD = { QD_KT, QD_GO, QD_LM, QD_TD, QD_TT, QD_DT, QD_LH };

        /// <summary>Mỗi nguyên liệu nộp được 1 điểm công lao (POINT_PER_MATERIALS)</summary>
        public const double PT_PER_MAT = 1;
        /// <summary>Điểm đổi một lần thưởng (award_240), số lần đổi mỗi ngày (Add240Times), số nguyên liệu cần cho cả tuần (WEEK_MATERIAL)</summary>
        public const double PT_EX = 240, EX_DAY = 3, WEEK_MAT = 2160;
        /// <summary>Kinh nghiệm cộng thêm khi đổi đủ 240 điểm (award_240: calculate_exp + 100000)</summary>
        public const double EX_BONUS = 100000;
        /// <summary>Danh vọng mỗi lần đổi đủ 240 điểm: random(7, 15) (ModifyReputation)</summary>
        public const int FAME_MIN = 7, FAME_MAX = 15;
        /// <summary>Điểm công lao mất khi quá 2 ngày không có điểm mới (AddPlayerPoint: nTime - nLastTime > 2), tức sang tuần sau</summary>
        public const double PT_KEEP_DAYS = 2;

        /// <summary>Tỉ lệ rơi một nguyên liệu mỗi con quái (Kill_All): 20%, ở tám map tân thủ 10%</summary>
        public const double DROP = 0.2, DROP_NEWBIE = 0.1;
        /// <summary>Tám map tân thủ của Kill_All (105, 108, 201, 203, 205, 301, 304, 308)</summary>
        public static readonly HashSet<string> NEWBIE_MAPS = new HashSet<string> { "jx105", "jx108", "jx201", "jx203", "jx205", "jx301", "jx304", "jx308" };

        // Khóa c.Mats (không đổi hình dạng save): điểm công lao, ngày có điểm gần nhất, ngày và số lần đã đổi thưởng
        public const string K_PT = "ct_diem", K_PT_DAY = "ct_diem_ngay", K_EX_DAY = "ct_doi_ngay", K_EX_N = "ct_doi_lan";

        // Đại sứ hoạt động cuối tuần (autoexec.lua: 宋将军 "Đại sứ hoạt động cuối tuần" ở Biện Kinh 1380,2872, Tương Dương 1452,2967, Dương Châu 1714,3137),
        // chỗ đứng đổi bằng npc_spot.py --cell
        public const string NPC_BK = "jx200_daisu_ct", NPC_TD = "jx350_daisu_ct", NPC_DC = "jx150_daisu_ct";
        /// <summary>Lễ quan đổi thưởng (goto_liguan: Biện Kinh, Thành Đô, Tuyền Châu), NPC có sẵn của dữ liệu thành</summary>
        public static readonly string[] LE_QUAN = { "jx200_21", "jx300_23", "jx100_21" };
        public static bool IsLeQuan(string npc) => npc != null && Array.IndexOf(LE_QUAN, npc) >= 0;

        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC_BK, Name = "Đại sứ hoạt động cuối tuần", Role = ROLE, Map = "jx200", X = 240.5, Y = 242.5, Look = new Look { Body = "human", Model = "jx2:passby_081_081_081a:45", Scale = 1 }, Hint = SUB },
            new NpcDef { Id = NPC_TD, Name = "Đại sứ hoạt động cuối tuần", Role = ROLE, Map = "jx350", X = 157.5, Y = 170.5, Look = new Look { Body = "human", Model = "jx2:passby_081_081_081a:45", Scale = 1 }, Hint = SUB },
            new NpcDef { Id = NPC_DC, Name = "Đại sứ hoạt động cuối tuần", Role = ROLE, Map = "jx150", X = 135.5, Y = 107.5, Look = new Look { Body = "human", Model = "jx2:passby_081_081_081a:45", Scale = 1 }, Hint = SUB },
        };

        /// <summary>Thứ trong tuần theo giờ Việt Nam (GMT+7), 0 là Chủ nhật như date("%w") của server</summary>
        public static int WeekDay(double epochMs) => (int)(((long)Economy.DayOf(epochMs) + 4) % 7 + 7) % 7;
        /// <summary>Phút trong ngày theo giờ Việt Nam</summary>
        public static double DayMin(double epochMs) => ((epochMs + Economy.TZ_OFFSET_H * 3600e3) % 86400e3 + 86400e3) % 86400e3 / 60e3;
        /// <summary>Khung của thứ wd (CheckTime): thứ 6, thứ 7 từ 19 giờ tới 24 giờ, Chủ nhật 14 giờ tới 22 giờ; ngày khác không có (begin &lt; 0)</summary>
        public static (double begin, double end) Window(int wd) => wd == 0 ? (14 * 60, 22 * 60) : wd == 5 || wd == 6 ? (19 * 60, 24 * 60) : (-1, -1);
        /// <summary>Đang trong khung hoạt động (thứ 6, thứ 7, Chủ nhật)</summary>
        public static bool Open(double epochMs) { var (b, e) = Window(WeekDay(epochMs)); double m = DayMin(epochMs); return b >= 0 && m >= b && m <= e; }
        /// <summary>Quái rơi nguyên liệu quân dụng: chỉ tối thứ 6, thứ 7 (Kill_All: CheckTime(5) hay CheckTime(6))</summary>
        public static bool DropOn(double epochMs) { int wd = WeekDay(epochMs); return (wd == 5 || wd == 6) && Open(epochMs); }
        /// <summary>Giờ mở kế tiếp tính từ now (đang mở thì trả now), để thẻ Hoạt động đếm ngược</summary>
        public static double NextOpen(double now)
        {
            if (Open(now)) return now;
            double day0 = now - DayMin(now) * 60e3;
            for (int k = 0; k < 8; k++)
            {
                double d = day0 + k * 86400e3; var (b, _) = Window(WeekDay(d + 3600e3)); if (b < 0) continue;
                double t = d + b * 60e3; if (t > now) return t;
            }
            return now;
        }
        /// <summary>Giờ đóng của khung đang mở</summary>
        public static double CloseAt(double now) { var (_, e) = Window(WeekDay(now)); return now - DayMin(now) * 60e3 + e * 60e3; }

        /// <summary>Kinh nghiệm tối đa theo cấp (calculate_exp): cấp² × hệ số của dải cấp 1–30, 31–40, 41–50, 51–60, 61–70, 71–80, từ 81</summary>
        public static double MaxXp(double lvl)
        {
            double k = lvl <= 30 ? 5 : lvl <= 40 ? 8 : lvl <= 50 ? 10 : lvl <= 60 ? 15 : lvl <= 70 ? 30 : lvl <= 80 ? 60 : 90;
            return lvl * lvl * k;
        }
        /// <summary>Kinh nghiệm một lần đổi: đủ 240 điểm thì MaxXp + 100.000, chưa đủ thì MaxXp × điểm / 240 (get_cheap_exp)</summary>
        public static double ExXp(double lvl, double pts) => pts >= PT_EX ? MaxXp(lvl) + EX_BONUS : Math.Floor(MaxXp(lvl) * Math.Max(0, pts) / PT_EX);

        /// <summary>Lời dẫn thẻ Hoạt động (agent code viết theo introduce_detail của server, chờ agent thiết kế viết lại)</summary>
        public const string INTRO = "Đại Tống loạn trong giặc ngoài, Oa Khấu nhân lúc chiến sự phương bắc mà quấy nhiễu vùng biển, quân Tống thiếu cả người lẫn của. "
            + "Tối thứ 6, thứ 7, đánh quái ở đâu cũng có thể nhặt được nguyên liệu quân dụng; đem nộp cho Đại sứ hoạt động cuối tuần để tích điểm công lao, "
            + "đủ 240 điểm thì tới Lễ quan đổi kinh nghiệm và danh vọng, mỗi ngày ba lần, từ thứ 6 tới Chủ nhật.";
        public const string NPC_SAY = "Chân Tử Đan đại hiệp được triều đình ủy thác quản lý mọi việc liên quan đại hội tỷ võ lần này, hoạt động cuối tuần hiện do ta phụ trách!";
        public const string NPC_SAY_OFF = "Hoạt động chống giặc Man từ 19 giờ tới 24 giờ thứ 6, thứ 7, Chủ nhật từ 14 giờ tới 22 giờ. Những giờ khác không thể tham gia hoạt động.";
        public const string LE_QUAN_SAY = "Dùng điểm An Bang Định Quốc đổi phần thưởng: đủ 240 điểm thì được kinh nghiệm và danh vọng, chưa đủ thì đổi được ít kinh nghiệm. Mỗi ngày chỉ đổi được 3 lần.";
    }
}
