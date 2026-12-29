// Chuỗi nhiệm vụ Thương Hội "Vì triều đình cống hiến sức lực" (任务链 11, docs/thiet-ke/su-gia-thuong-hoi.md mục 3): Chủ thương hội ở bảy thành,
// theo script task/tasklink/business_link_head.lua và bảng chain_task (Data/ThuongHoiGen.cs). Luật ở Sim/Game.ThuongHoi.cs; tiến độ nằm
// trong c.Mats (không đổi hình dạng save). Chủ dự án chốt 29/12/2026: tiền mỗi lần trả nhân MONEY_MUL, thêm LST linh thạch và SK_BOX Hộp Quà
// Sự Kiện, không thu Nữ Oa Bảo Hạp, tìm bãi theo mẫu NPC engine đếm, mở việc báo tin cho người ngoài thành.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class ThuongHoi
    {
        /// <summary>Chủ thương hội (商会老板) có sẵn trong bảng NPC của client ở bảy thành: Tuyền Châu, Dương Châu, Biện Kinh, Thành Đô, Tương Dương, Đại Lý, Phượng Tường</summary>
        public static readonly string[] NPCS = { "jx100_26", "jx150_15", "jx200_22", "jx300_24", "jx350_17", "jx400_12", "jx500_06" };
        public static bool IsNpc(string id) => Array.IndexOf(NPCS, id) >= 0;

        /// <summary>Điều kiện nhận việc (accept_new_task): cấp 73, đã vào phái, danh vọng 3.000, điểm sư môn (task 336) 4.000</summary>
        public const double LVL = 73, FAME_NEED = 3000, SUMON_NEED = 4000;
        /// <summary>Mỗi ngày 60 lần (can_accept_task); lần đếm lúc trả việc và lúc hủy việc</summary>
        public const double PER_DAY = 60;
        /// <summary>Mỗi lần trả: trừ 3 danh vọng khi hôm nay đã trả dưới FAME_STEP lần, từ đó trừ 5 (hand_up_task ModifyReputation)</summary>
        public const double FAME_COST = 3, FAME_COST_HI = 5, FAME_STEP = 40;
        /// <summary>Hủy việc trừ 5 danh vọng, danh vọng dưới 5 thì không hủy được (confirm_cancel_task)</summary>
        public const double CANCEL_FAME = 5;
        /// <summary>Tiền thêm mỗi lần trả theo bậc cấp (tbCheck_Award, Earn): 73–76 là 10.000, 77–95 là 15.000, từ 96 là 20.000 đồng JX2</summary>
        public static double EarnOf(double lvl) => lvl <= 76 ? 10000 : lvl <= 95 ? 15000 : 20000;
        /// <summary>Tiền mỗi lần trả theo server, đồng JX2: cột Money của prize_form_11 theo cấp (từ 99 lấy cấp 99) cộng EarnOf</summary>
        public static double MoneyJx2(double lvl)
        {
            var m = ThuongHoiGen.MONEY; int i = (int)Math.Max(0, Math.Min(m.Length - 1, Math.Floor(lvl)));
            return m[i] + EarnOf(lvl);
        }
        /// <summary>Tiền mỗi lần trả nhân MONEY_MUL so với server, cả phần cột Money lẫn phần EarnOf (chủ dự án chốt 29/12/2026)</summary>
        public const double MONEY_MUL = 3;
        /// <summary>Tiền mỗi lần trả trong game, Đồng: MoneyJx2 nhân MONEY_MUL, quy sang Đồng như cửa hàng NPC (HanhCuoc.JX)</summary>
        public static double MoneyOf(double lvl) => LacKiem.Core.Js.Round(MoneyJx2(lvl) * MONEY_MUL * HanhCuoc.JX);
        /// <summary>Linh thạch thường (không khóa, c.LsT) thêm mỗi lần trả; server không có (chủ dự án chốt 29/12/2026)</summary>
        public const double LST = 2;
        /// <summary>
        /// Hộp Quà Sự Kiện mỗi lần trả (ksgvn/autoexec/ksg_system_listener.lua _ksg_onActivityFinish_ThuongHoi: DropEventBox(2)), trao đúng số
        /// này, không nhân SuKienThang.BOX_MUL như các nguồn hộp khác (chủ dự án chốt 29/12/2026)
        /// </summary>
        public const double SK_BOX = 2;
        /// <summary>Độ khó theo cấp (entrance_level_11): độ khó cao nhất có cấp mở không quá cấp nhân vật</summary>
        public static int Diff(double lvl)
        {
            int d = 1; var t = ThuongHoiGen.DIFF_LVL; for (int i = 0; i < t.Length; i++) if (lvl >= t[i]) d = i + 1;
            return d;
        }
        /// <summary>Chỉ số của độ khó trong các bảng W (độ khó dưới D0 dùng cột đầu)</summary>
        public static int Col(double lvl) => Math.Max(0, Math.Min(ThuongHoiGen.W_KILL.Length - 1, Diff(lvl) - ThuongHoiGen.D0));

        // Việc hạ quái tìm bãi trong map của việc theo mẫu NPC engine đếm (ThKillDef.Model, rồi ThKillDef.Camp theo event_killnpc.txt), không theo
        // tên hiển thị của kill_monster_11.txt (Đông Hải Thủy Tộc là mẫu Ngư Quái1, Hắc Phong Kiếm Khách là Thương Tà, Oa Quốc Lãng Nhân và Hải
        // Tặc là Oa Khấu4, Oa Khấu3, Khôi Lỗi Độc nhân là Hình nhân); nhờ vậy đủ 22 việc của độ khó 15–20 như server (chủ dự án chốt 29/12/2026).

        /// <summary>
        /// Tên NPC của bảng server khác tên NPC của game (Jx2Npcs.NPC_BY_NAME): tra thêm tên này. Việc báo tin giao cho người ở mọi map như server,
        /// cả map phái và map ngoài thành (chủ dự án chốt 29/12/2026); người mà game chưa có ở map đó thì không giao [Đ]
        /// </summary>
        public static readonly Dictionary<string, string> NPC_ALIAS = new Dictionary<string, string>
        {
            ["Chủ Dược điếm"] = "Chủ tiệm thuốc", ["Chủ Tạp hóa"] = "Chủ tiệm tạp hóa", ["Chủ Tiệm Nam phục"] = "Chủ tiệm y phục nam",
            ["Chủ Tiệm Nữ phục"] = "Chủ tiệm y phục nữ", ["Chủ tửu lầu"] = "Chủ tửu lâu", ["Chủ Kim hoàn"] = "Chủ tiệm trang sức",
            ["Vệ binh thành môn"] = "Vệ binh cổng thành", ["Chủ Tiệm vũ khí"] = "Chủ tiệm vũ khí",
        };

        /// <summary>
        /// Khóa c.Mats: ngày của bộ đếm; số lần đã trả và hủy hôm nay; loại việc đang giữ (0 không có, 1 hạ quái, 2 báo tin); chỉ số việc trong
        /// ThuongHoiGen; tiến độ. Khóa "th_bao_hap" của bản trước (ngày đã nộp Nữ Oa Bảo Hạp) không còn dùng, save cũ giữ cũng không sao
        /// </summary>
        public const string K_DAY = "th_ngay", K_N = "th_lan", K_KIND = "th_loai", K_ID = "th_viec", K_PROG = "th_n";
        public const int KILL = 1, TALK = 2;

        /// <summary>Lời Chủ thương hội (business_entrance, intro_new_task, exit_dialog)</summary>
        public const string SAY = "Hoàng thượng vừa ban chiếu: nhân sĩ nào giúp sức triều đình sẽ được trọng thưởng! Mỗi ngày có thể nhận tối đa 60 lần nhiệm vụ.";
        public const string SAY_BUSY = "Nhiệm vụ lần trước đã hoàn thành chưa? Nhớ là trong ngày phải hoàn thành 60 nhiệm vụ nhé! Hủy một lần sẽ bị trừ đi một lần trên tổng số nhiệm vụ.";
        public const string SAY_INTRO = "Hoàng thượng vừa ban chiếu: nhân sĩ nào giúp sức triều đình sẽ được trọng thưởng! Mỗi ngày có thể nhận tối đa 60 lần nhiệm vụ. Nếu trong ngày không hoàn thành thì hôm sau sẽ được tính lại từ đầu!";
        public const string SAY_DONE = "Ngươi vì nước xả thân, vì dân cứu nạn thật là đại ân đại đức!";
        public const string SAY_WEAK = "Năng lực của ngươi còn kém lắm, đợi đến cấp 73, gia nhập hệ phái, có đủ điểm danh vọng và sư môn hãy quay lại cống hiến sức lực cũng chưa muộn.";
        public const string SAY_FULL = "Hôm nay ngươi đã làm đủ nhiệm vụ rồi, ngày mai lại đến nhé!";
        public const string SAY_CANCEL = "Hủy nhiệm vụ lần này sẽ bị trừ đi 5 điểm danh vọng! Bằng hữu hãy suy nghĩ kỹ nhé!";
        public const string SAY_LOWFAME = "Điểm danh vọng hiện tại của ngươi quá thấp, không thể hủy nhiệm vụ lần này!";
    }
}
