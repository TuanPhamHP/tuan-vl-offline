// Hoạt động thế lực ngoài thành của Thế Lực Ba Phe theo JX2 server (docs/thiet-ke/the-luc-ba-phe.md mục 10; chủ dự án chốt 27/12/2026 làm như
// server): Trí Đoạt Kinh Thư (script/missions/yp/dqh_npc.lua, cdz_npc.lua, award.lua yp_aw_giveAward_6, custom award StealingBooks_a…g), độ cống
// hiến thế lực và thưởng tuần (dhf_npc.lua, yp_head.lua yp_setValue(1), yp_clearPlayerData, award.lua yp_aw_giveAward_18, Contribute_Point_900…5000),
// Quân Đoàn (tls/hss/mm mission.lua callArmy, onNpcDeath, onNpcRemove, onTalk; award.lua yp_aw_giveAward_4, 5; npc_legion_*) và tách trang bị Linh
// Đồ ra Linh Thiết ở Chủ tiệm vũ khí (settings/item/equip_recycle.txt nhóm 1 tới 5). Chỉ dữ liệu; luật ở Sim/Game.BaPheHd.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Phần thưởng một mức của bảng thưởng server (custom award): kinh nghiệm JX2, danh vọng thế lực, Lôi Viêm Thạch, Hào Hiệp Lệnh, độ cống hiến, món game chưa có</summary>
    public sealed class BpHdAward
    {
        public string Key; public double Xp, Dv, LoiViem, HaoHiep, Gxd, TinVat, Tkl; public string[] Missing = new string[0];
    }

    public static class BaPheHd
    {
        /* ---------- Bản đồ thế lực ---------- */
        /// <summary>Ba bản đồ thế lực theo phe 1 Đại Lý, 2 Thổ Phồn, 3 Tây Hạ (yp_head.lua tMainMapID 6000, 6100, 6200)</summary>
        public static readonly string[] MAPS = { "jx6000", "jx6100", "jx6200" };
        public static readonly string[] MAP_NAMES = { "Thiên Long Tự", "Quỳnh Kết", "Hưng Khánh" };
        /// <summary>Phe (0 Đại Lý, 1 Thổ Phồn, 2 Tây Hạ) có bản đồ thế lực id; −1 khi không phải</summary>
        public static int CampOfMap(string id) => Array.IndexOf(MAPS, id);

        /* ---------- Vai NPC ---------- */
        /// <summary>Người giao Trí Đoạt Kinh Thư (dqh), Người Truyền Đạo (cdz), người phát thưởng độ cống hiến (dhf), túi Quân Đoàn</summary>
        public const string R_KT = "bp_kinhthu", R_TD = "bp_truyendao", R_GX = "bp_conghien";
        /// <summary>Vai NPC đứng ngoài thành (ba bản đồ thế lực là bãi quái, không phải thành thị) như server</summary>
        public static bool Wild(string role) => role == R_KT || role == R_TD || role == R_GX;

        /* ---------- Trí Đoạt Kinh Thư ---------- */
        /// <summary>Nhận việc tốn 5 tinh lực (dqh_talk_1_4: yp_getValue(3) &lt; 5 thì "Điểm tinh lực của đại hiệp không đủ!")</summary>
        public const double KT_ENERGY = 5;
        /// <summary>Chín Người Truyền Đạo xếp lưới 3 × 3 (cdz_npc.lua tNpcDir), ba người giữ Kim Cang Kinh (floyd_rm4n(9, 3))</summary>
        public const int KT_N = 9, KT_BOOKS = 3;
        /// <summary>Hai bản đồ đích của phe f (dqh_npc.lua tMapType): Đại Lý đi Quỳnh Kết, Hưng Khánh; Thổ Phồn đi Thiên Long Tự, Hưng Khánh; Tây Hạ đi Thiên Long Tự, Quỳnh Kết</summary>
        public static int[] KtTargets(int f) => f == 0 ? new[] { 1, 2 } : f == 1 ? new[] { 0, 2 } : new[] { 0, 1 };
        /// <summary>Kim Cang Kinh 2/95/825 (other.txt dòng 1282: chồng 3, không giao dịch, không bán)</summary>
        public const string KIM_CANG = "kim_cang_kinh";
        /// <summary>Đoạt đúng sách: 1% thêm 1 Kim Lăng Tửu 2/95/822 (game chưa có món này)</summary>
        public const double KT_KLT_P = 0.01;
        /// <summary>Khóa c.Mats: bản đồ đích (chỉ số MAPS + 1, 0 là chưa nhận), bit người giữ sách (bit 1…9, TASK_FIELD_PVP_STEAL_BOOK), bit người đã hỏi (TASK_FIELD_PVP_STEALED), số lần hỏi nhầm (byte 1 của TASK_FIELD_PVP_STEAL_STEP)</summary>
        public const string K_KT_MAP = "bp_kt_map", K_KT_BOOK = "bp_kt_sach", K_KT_ASKED = "bp_kt_hoi", K_KT_MISS = "bp_kt_sai";
        /// <summary>Bỏ qua (dqh_talk_1_3_1): 3 Thiên Kiêu Lệnh và 5 tinh lực, thưởng như hỏi nhầm 2 lần (StealingBooks_c). Server còn đòi thẻ tháng mà game không có [Đ]</summary>
        public const double KT_SKIP_TKL = 3, KT_SKIP_MISS = 2;
        /// <summary>Quân sĩ hiện ra khi hỏi nhầm: hai con, đứng 5 phút (SetNpcLifeTime(5 × 60)), người chơi mất nửa sinh lực đang có (ModifyLife(GetLife() / 2))</summary>
        public const int KT_GUARDS = 2;
        public const double KT_GUARD_LIFE = 300;

        /// <summary>Người giao việc ba phe (yp_head.lua tNpcs.dqh, dqh_npc.lua tNpcName) và lời của họ</summary>
        public static readonly string[] KT_GIVER = { "Đoạn Khinh Hầu", "Đạt Tây Ông Tắc", "Lý Đức Khánh" };
        public static readonly string[] KT_INTRO =
        {
            "Gần đây Thân Vương say mê phật học nhưng sách trong tàng kinh các đã bị mất hết, đại hiệp hãy đến chỗ hai thế lực khác để mượn.",
            "Ôi, ba quyển kinh thư quan trọng trong Tàng Kinh Các của bổn tự đã không cánh mà bay, theo như đệ tử của Thanh Mộc Nhai thì rất có thể đã bị các thế lực khác lấy đi, đại hiệp có thể giúp đỡ bổn tự việc này không?",
            "Gần đây Lý tướng quân mượn vài quyển kinh thư xem, không ngờ bị người khác làm hư hại. Ha Ha, đại hiệp có thể giúp ta đến chỗ hai thế lực còn lại để trộm không? Tại hạ vô cùng cảm kích!",
        };
        /// <summary>Lời giao việc theo phe và bản đồ đích (dqh_npc.lua tNpcName chỉ số 3, 5: "Làm phiền đại hiệp … đoạt về 3 quyển Kim Cang Kinh.")</summary>
        public static string KtGo(int f, int to) => (f == 1 ? "Làm phiền đại hiệp thay bần tăng đến " : f == 2 ? "Làm phiền đại hiệp thay ta đến " : "Làm phiền đại hiệp đã thay bổn vương đến ")
            + MAP_NAMES[to] + " đoạt về 3 quyển Kim Cang Kinh.";
        /// <summary>Lời hỏi lại khi chưa đủ sách (chỉ số 4, 6)</summary>
        public static string KtAsk(int to) => "Đại hiệp đã đến " + MAP_NAMES[to] + " đoạt về 3 quyển Kim Cang Kinh chưa?";
        public const string KT_HELP = "Đại hiệp có thể đến phạm vi của thế lực khác tìm 9 Người Truyền Đạo vào, 9 Người Truyền Đạo này cất giữ 3 Kim Cang Kinh. Chúc đại hiệp nhanh chóng lấy về.";
        public const string KT_THANKS = "Đa tạ đại hiệp! Đây là quà tặng, hãy nhận lấy!";
        public const string KT_CANCELED = "Đã hủy bỏ nhiệm vụ!";
        public const string KT_NOT_DONE = "Đại Hiệp chưa hoàn thành nhiệm!";
        public const string KT_NO_ENERGY = "Điểm tinh lực của đại hiệp không đủ!";
        public const string KT_OTHER = "Ta giúp được gì cho đại hiệp?";

        /// <summary>Tên thứ tự của chín Người Truyền Đạo trong lời gợi ý (cdz_npc.lua tCDZList)</summary>
        public static readonly string[] KT_ORD = { "Đệ Nhất", "Đệ Nhị", "Đệ Tam", "Đệ Tứ", "Đệ Ngũ", "Đệ Lục", "Đệ Thất", "Đệ Bát", "Đệ Cửu" };
        /// <summary>Tên hiển thị Người Truyền Đạo theo bản đồ (yp_head.lua tNpcs.cdz1…9)</summary>
        public static readonly string[] KT_TD_NAME = { "Đại Lý Truyền Đạo", "Thổ Phồn Truyền Đạo", "Tây Hạ Truyền Đạo" };
        /// <summary>Lời Người Truyền Đạo theo bản đồ: câu chào khi không có việc, câu khi trao sách (cdz_npc.lua tSomeFeihua)</summary>
        public static readonly string[] KT_TD_HI =
        {
            "Thiếu hiệp có muốn tham ngộ một đoạn phật pháp cùng với ta không?",
            "Thoát lục đạo chúng sinh, giải trừ sáu loại phiền nạo, tu lục ban nhược hành, nhận được sáu loại phật thân, sinh ra sáu loại trí tuệ. Thiếu hiệp quả là người có tuệ căn, hay là chúng ta về trong tự nào!",
            "Thiếu hiệp có đồng ý gia nhập không?",
        };
        public static readonly string[] KT_TD_GIVE =
        {
            "Hảo hán tha mạng, đây là do ở trên đưa xuống, nên ta đưa lại, ta thật sự không biết!",
            "Quyển kinh thư này quả thật rất tốt, nên tặng cho thiếu hiệp, khi có thời gian hãy đến nhà của ta trò chuyện nhé.",
            "Được rồi, trên đường đi ta nhặt được quyển kinh thư này, nếu của ngươi thì hãy cầm lấy đi.",
        };
        public const string KT_TD_OWN = "Đại hiệp hãy đến doanh trại phe địch để đoạt kinh thư!";
        public const string KT_TD_FULL = "Ngươi đã trộm 3 Kim Cang Kinh rồi.";
        public const string KT_TD_EMPTY = "Chỗ của ta đã hết kinh thư để ngươi trộm rồi!";
        /// <summary>Lời khi người này không giữ sách: kể tên những người kề bên và số sách họ giữ (cdz_npc.lua find_neighbor)</summary>
        public static string KtTdHint(string near, int n) => $"Trên người ta không có Kim Cang Kinh, nhưng ta thấy được {near} trong số người truyền đạo, có người mang theo {n} quyển.";

        /// <summary>
        /// Người kề bên (trên, dưới, phải, trái) của Người Truyền Đạo thứ i (1…9) trên lưới 3 × 3, theo đúng thứ tự find_neighbor của server
        /// (a là hàng dưới, b hàng trên khi ở hàng giữa; hàng cuối chỉ có hàng trên; c cột phải, d cột trái)
        /// </summary>
        public static List<int> KtNear(int i)
        {
            int x = (i - 1) / 3 + 1, y = (i - 1) % 3 + 1; var r = new List<int>();
            int Id(int xx, int yy) => (xx - 1) * 3 + yy;
            if (x > 1 && x < 3) { r.Add(Id(x + 1, y)); r.Add(Id(x - 1, y)); }
            else if (x == 1) r.Add(Id(x + 1, y));
            else r.Add(Id(x - 1, y));
            if (y > 1 && y < 3) { r.Add(Id(x, y + 1)); r.Add(Id(x, y - 1)); }
            else if (y == 1) r.Add(Id(x, y + 1));
            else r.Add(Id(x, y - 1));
            return r;
        }

        /// <summary>
        /// Thưởng Trí Đoạt Kinh Thư theo số lần hỏi nhầm 0…6 trở lên (StealingBooks_a…g, custom award 110 tới 116; mọi dòng đều trao). Danh vọng thế
        /// lực cộng vào thế lực đang ở, Lôi Viêm Thạch và Hào Hiệp Lệnh không khóa (cột bind trống)
        /// </summary>
        public static readonly BpHdAward[] KT_AWARD =
        {
            new BpHdAward { Key = "StealingBooks_a", Xp = 10000000, Dv = 20, LoiViem = 4, HaoHiep = 4, Gxd = 40 },
            new BpHdAward { Key = "StealingBooks_b", Xp = 5000000, Dv = 20, LoiViem = 4, HaoHiep = 3, Gxd = 40 },
            new BpHdAward { Key = "StealingBooks_c", Xp = 4000000, Dv = 20, LoiViem = 3, HaoHiep = 2, Gxd = 30 },
            new BpHdAward { Key = "StealingBooks_d", Xp = 3000000, Dv = 20, LoiViem = 3, HaoHiep = 1, Gxd = 30 },
            new BpHdAward { Key = "StealingBooks_e", Xp = 2000000, Dv = 10, LoiViem = 2, Gxd = 20 },
            new BpHdAward { Key = "StealingBooks_f", Xp = 1000000, Dv = 10, LoiViem = 2 },
            new BpHdAward { Key = "StealingBooks_g", Xp = 500000, Dv = 10, LoiViem = 1 },
        };
        public static BpHdAward KtAward(double miss) => KT_AWARD[(int)Math.Max(0, Math.Min(KT_AWARD.Length - 1, miss))];

        /* ---------- Độ cống hiến thế lực ---------- */
        /// <summary>Khóa c.Mats: độ cống hiến tuần này (TASK_FIELD_PVP_GXD), tuần của số đó (NangDong.WeekOf), tuần đã nhận thưởng (TASK_FIELD_PVP_GXD_WARD)</summary>
        public const string K_GXD = "bp_conghien", K_GXD_WEEK = "bp_conghien_tuan", K_GXD_GOT = "bp_conghien_nhan";
        /// <summary>Người phát thưởng độ cống hiến ba phe (yp_head.lua tNpcs.dhf, dhf_npc.lua tNpcName) và lời chào</summary>
        public static readonly string[] GX_NPC = { "Đoàn Hòa Phong", "Đô Tùng Cát Ngõa", "Lý Kế Minh" };
        public static readonly string[] GX_SAY =
        {
            "Phụ vương bảo ta chuẩn bị của hồi môn, nhưng chiến sự liên miên, quốc khố trống rỗng thì làm sao còn lụa là gấm vóc!",
            "A di đà phật! Cám ơn các vị, số da này sẽ do bổn tự quản lý giúp, thiện tai! Thiện tai!",
            "Ha ha, bọn khốn Thiên Âm Giáo, hãy trả châu báu lại cho lão tử!",
        };
        public const string GX_HELP = "Độ cống hiến dùng để đo lường mức độ cống hiến trong tuần đối với thế lực, chí có thể giao nộp vật phẩm cần thu thập tương ứng của thế lực để nâng cao.";
        public const string GX_GOT = "Tuần này đã nhận rồi, tuần sau hãy quay lại!";
        public const string GX_LOW = "Độ cống hiến tuần này của đại hiệp không đủ để nhận thưởng, hãy tiếp tục cố gắng!";
        /// <summary>
        /// Thưởng tuần theo mức cao nhất đạt được (yp_aw_giveAward_18, Contribute_Point_*, custom award 170 tới 174): 5.000, 2.100, 1.500, 1.200, 900.
        /// Hoàng Đàn Tiên Chủng, Kim Lăng Tửu, Đổi Tiêu Lệnh game chưa có
        /// </summary>
        public static readonly double[] GX_TIERS = { 5000, 2100, 1500, 1200, 900 };
        public static readonly BpHdAward[] GX_AWARD =
        {
            new BpHdAward { Key = "Contribute_Point_5000", Xp = 80000000, HaoHiep = 10, LoiViem = 50 },
            new BpHdAward { Key = "Contribute_Point_2100", Xp = 50000000, HaoHiep = 5, LoiViem = 20 },
            new BpHdAward { Key = "Contribute_Point_1500", Xp = 30000000, Missing = new[] { "Hoàng Đàn Tiên Chủng_Loại 2", "Kim Lăng Tửu" } },
            new BpHdAward { Key = "Contribute_Point_1200", Xp = 20000000, LoiViem = 10 },
            new BpHdAward { Key = "Contribute_Point_900", Xp = 10000000, Missing = new[] { "Đổi Tiêu Lệnh ×10" } },
        };
        /// <summary>Mức thưởng tuần ứng với độ cống hiến n (chỉ số trong GX_TIERS); −1 khi dưới 900</summary>
        public static int GxTier(double n) { for (int i = 0; i < GX_TIERS.Length; i++) if (n >= GX_TIERS[i]) return i; return -1; }

        /* ---------- Quân Đoàn ---------- */
        /// <summary>
        /// Mỗi ngày Quân Đoàn ra ở một bản đồ thế lực rút ngẫu nhiên (yp_ChooseArmy: random(1, 3)) trong khung 21:15 tới 22:00 (callArmy, đồng hồ game
        /// GMT+7), đứng 15 phút (SetNpcLifeTime 900) rồi tan. Game rút bản đồ bằng hạt giống của ngày như boss thế giới [Đ]
        /// </summary>
        public const int QD_FROM = 21 * 60 + 15, QD_TO = 22 * 60;
        public const double QD_LIFE = 900;
        /// <summary>Túi đứng 5 phút (SetNpcLifeTime(5 × 60)); mỗi người một túi mỗi ngày (TASK_FIELD_PVP_PICKBOX)</summary>
        public const double QD_PACK_LIFE = 300;
        public const int QD_PACKS = 10;
        /// <summary>Khóa c.Mats: ngày Quân Đoàn đã xong (bị hạ hay đã tan), ngày đã nhặt túi</summary>
        public const string K_QD_DONE = "bp_qd_xong", K_QD_PICK = "bp_qd_tui";
        /// <summary>Phe có Quân Đoàn ngày day (0 Đại Lý, 1 Thổ Phồn, 2 Tây Hạ)</summary>
        public static int QdCampOf(double day) => (int)new Rng(0x9d2c + (int)day).Int(0, 2);
        const double DAY_MS = 86400e3, TZ_MS = Economy.TZ_OFFSET_H * 3600e3;
        /// <summary>Mốc mở khung của ngày day (ms UTC)</summary>
        public static double QdStart(double day) => day * DAY_MS - TZ_MS + QD_FROM * 60e3;
        public static double QdEnd(double day) => day * DAY_MS - TZ_MS + QD_TO * 60e3;
        /// <summary>
        /// Thưởng khi Quân Đoàn bị hạ (cho người không thuộc thế lực của bản đồ) hay tan sau 15 phút (cho người thuộc thế lực đó) đang ở bản đồ:
        /// npc_legion_disappear (8.000.000 kinh nghiệm, 1 Hào Hiệp Lệnh, 20 độ cống hiến). Túi: npc_legion_package (3 Thiên Kiêu Lệnh, 5 Hào Hiệp
        /// Lệnh, 10 Võ Lâm Minh Tín Vật)
        /// </summary>
        public static readonly BpHdAward QD_AWARD = new BpHdAward { Key = "npc_legion_disappear", Xp = 8000000, HaoHiep = 1, Gxd = 20 };
        public static readonly BpHdAward QD_PACK = new BpHdAward { Key = "npc_legion_package", Tkl = 3, HaoHiep = 5, TinVat = 10 };
        /// <summary>Chỉ số chủ tướng và hai phó tướng (npcs.txt: cấp 85; chủ tướng 20.000.000 sinh lực, công 3000–3500, chính xác 4000, né 1000, phòng ngoại 150 30%, nội 150 50%; phó tướng 1.000.000, công 2200–2500, chính xác 2000, né 1000, phòng 50 15%)</summary>
        public const double QD_LVL = 85, QD_HP = 20000000, QD_ATK_MIN = 3000, QD_ATK_MAX = 3500, QD_ACC = 4000, QD_DODGE = 1000, QD_PDEF = 150, QD_PDEF_P = 0.30, QD_MDEF = 150, QD_MDEF_P = 0.50;
        public const double QD_AIDE_HP = 1000000, QD_AIDE_MIN = 2200, QD_AIDE_MAX = 2500, QD_AIDE_ACC = 2000, QD_AIDE_DODGE = 1000, QD_AIDE_DEF = 50, QD_AIDE_DEF_P = 0.15;
        /// <summary>Kinh nghiệm của mẫu khi hạ (Trị kinh nghiệm 1, số JX2): chủ tướng 200.000, phó tướng 50.000</summary>
        public const double QD_KILL_XP = 200000, QD_AIDE_XP = 50000;
        /// <summary>Tên chủ tướng, phó tướng (yp_head.lua tNpcs.army1…3), tên dùng trong tin hệ thống (tPackage[4]) theo bản đồ</summary>
        public static readonly string[] QD_LEAD_NAME = { "Trụ Trì Thiên Long Tự", "Trụ Trì Hóa Sinh Tự", "Tây Hạ Chinh Nam Tướng Quân" };
        public static readonly string[] QD_AIDE_NAME = { "Chấp Sự Thiên Long Tự", "Chấp Sự Hóa Sinh Tự", "Tây Hạ Chinh Nam Quân Sĩ" };
        public static readonly string[] QD_NEWS_NAME = { "Trụ trì Đại Lý Thiên Long Tự", "Thổ Phồn Hóa Sinh Tự-Xích Ba", "Tây Hạ Chinh Nam Tướng Quân" };
        /// <summary>Tin khi Quân Đoàn ra (callArmy strMsg), khi bị hạ (onNpcDeath), khi tan mà chưa bị hạ (onNpcRemove)</summary>
        public static readonly string[] QD_SAY_COME =
        {
            "Trụ trì Đại Lý Thiên Long Tự đang truyền đạo ở Thiên Long Tự, các hiệp sĩ phục vụ cho Đại Lý hãy đi nghe dạy bảo!",
            "Xích Ba Thổ Phồn Hóa Sinh Tự đang truyền đạo ở Quỳnh Kết, các hiệp sĩ phục vụ cho Thổ Phồn hãy đi nghe dạy bảo!",
            "Tây Hạ Chinh Nam Tướng Quân đang tuần tra ở Hưng Khánh, các hiệp sĩ phục vụ cho Tây Hạ hãy đi nghe dạy bảo!",
        };
        public static string QdSayKilled(int f) => $"{QD_NEWS_NAME[f]} bị tiêu diệt, tất cả người chơi không thuộc thế lực phe ta nhận được phần thưởng!";
        public static string QdSayGone(int f) => $"{QD_NEWS_NAME[f]} chưa bị tiêu diệt, tất cả thuộc thế lực phe ta nhận được phần thưởng!";
        /// <summary>Tên túi (tPackage[1]) và tên khi bị hạ, khi tan (tPackage[2], [3])</summary>
        public static readonly string[] QD_PACK_NAME = { "Túi Thiên Long Tự", "Túi Hóa Sinh Tự", "Rương Quân Nhu Tây Hạ" };
        public static readonly string[] QD_PACK_FOE = { "Túi của Trụ Trì", "Túi của Xích Ba", "Rương của Tướng Quân" };
        public static readonly string[] QD_PACK_OWN = { "Quà tặng của Trụ trì", "Quà tặng của Xích Ba", "Quà tặng của Tướng Quân" };
        /// <summary>Chỗ Quân Đoàn ra (tPos.army: 6000 (1380,2516), 6100 (1644,3191), 6200 (1274,3020)) đổi ra ô sim</summary>
        public static readonly double[] QD_POS = { 89.5, 150.5, 93.5, 148.5, 270.5, 300.5 };
        /// <summary>
        /// Model theo kiểu hiển thị của mẫu server: chủ tướng 陀罗尼僧 (enemy 168), 千寻衲师 (enemy 169), 西夏将领1 (enemy 038); phó tướng 蚩火大长老 (enemy
        /// 173b), 恶僧 (enemy 028b), 野利霸岩 (enemy 041b) trong PETS của gen_npcs.py. Look.Scale của phó tướng giữ như cũ (bán kính va chạm của sim).
        /// Server cho Quân Đoàn đi tuần theo tArmyMove; game cho đứng ở chỗ ra như boss dã ngoại [Đ]
        /// </summary>
        public static readonly MobDef[] QD_LEAD =
        {
            new MobDef { Id = "bp_qd0", Name = QD_LEAD_NAME[0], Look = new Look { Body = "human", Model = "jx2:enemy_168_168_168b:60", Scale = 1.3 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Aggro = 400.0 / 96, Elem = "vo" },
            new MobDef { Id = "bp_qd1", Name = QD_LEAD_NAME[1], Look = new Look { Body = "human", Model = "jx2:enemy_169_169_169a:60", Scale = 1.3 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Aggro = 400.0 / 96, Elem = "vo" },
            new MobDef { Id = "bp_qd2", Name = QD_LEAD_NAME[2], Look = new Look { Body = "human", Model = "jx2:enemy_038_038_038a:60", Scale = 1.3 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Aggro = 400.0 / 96, Elem = "vo" },
        };
        public static readonly MobDef[] QD_AIDE =
        {
            new MobDef { Id = "bp_qd_pho0", Name = QD_AIDE_NAME[0], Look = new Look { Body = "human", Model = Jx2Npcs.BP_QDPHO_DL, Scale = 1.3 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Aggro = 600.0 / 96, Elem = "vo" },
            new MobDef { Id = "bp_qd_pho1", Name = QD_AIDE_NAME[1], Look = new Look { Body = "human", Model = Jx2Npcs.BP_QDPHO_TP, Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Aggro = 600.0 / 96, Elem = "vo" },
            new MobDef { Id = "bp_qd_pho2", Name = QD_AIDE_NAME[2], Look = new Look { Body = "human", Model = Jx2Npcs.BP_QDPHO_TH, Scale = 1.55 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Aggro = 600.0 / 96, Elem = "vo" },
        };
        /// <summary>Phó tướng đứng lệch chủ tướng chừng này ô (server sinh cả ba ở cùng chỗ) để ba thân không chồng nhau [Đ]</summary>
        public const double QD_AIDE_OFF = 1.5;

        /* ---------- Tách Linh Đồ ---------- */
        /// <summary>
        /// Trang bị Linh Đồ tách được ở Chủ tiệm vũ khí (equip_recycle.txt nhóm 1 tới 5: vũ khí Linh Đồ, Mão 103/30235–30238, Y 100/30235–30238, Khố
        /// 101/30235–30246, Giới 102/30221–30222), mỗi món ra 1 Linh Thiết không khóa (gBind1 0), không tốn tiền, không hỏi lại (NeedCfm 0)
        /// </summary>
        public static readonly string[] LD_WEAPON = { "3_30207", "8_30208", "0_30209", "1_30210", "2_30211", "10_30212", "0_30213", "5_30214", "2_30215", "9_30216",
            "6_30217", "4_30218", "7_30219", "11_30220", "2_30221", "13_30222", "12_30223", "9_30761", "3_30761", "11_30762" };
        public static bool LdOk(Item it)
        {
            var t = it?.T; if (t == null) return false;
            if (Array.IndexOf(LD_WEAPON, t) >= 0) return it.Slot == "weapon";
            int k = t.IndexOf('_'); if (k <= 0 || !int.TryParse(t.Substring(0, k), out int d) || !int.TryParse(t.Substring(k + 1), out int p)) return false;
            return (d == 103 || d == 100) && p >= 30235 && p <= 30238 || d == 101 && p >= 30235 && p <= 30246 || d == 102 && p >= 30221 && p <= 30222;
        }
        public const double LD_BACK = 1;

        /* ---------- Vật phẩm, ô atlas ---------- */
        /// <summary>Ô atlas goods-icons của khối (Tools/Jx2Gen/gen_goods.py BPHD_FIRST_CELL, ô 379 tới 399)</summary>
        public const int FIRST_CELL = 379;
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [KIM_CANG] = new GoodsLook { Name = "Kim Cang Kinh", Kind = "Thần bí", Desc = "Chi chít toàn là chữ nhìn vào đau đầu, có lẽ là thứ họ muốn.", Art = "jx2goods:" + (FIRST_CELL + 0), Quality = 2 },
        };
        public static bool IsGoods(string id) => id == KIM_CANG;
        public static string UseLine(string id) => id == KIM_CANG ? "Vật nhiệm vụ Trí Đoạt Kinh Thư: đủ 3 quyển thì về trả ở người giao việc của thế lực." : null;

        /* ---------- NPC ---------- */
        /// <summary>
        /// Tọa độ server (yp_head.lua tPos, ô 32 đơn vị thế giới) đổi ra ô sim bằng jx2world.cell_sim rồi kéo về ô đi được, đi tới được từ điểm vào
        /// của bản đồ (gen_yenvan.reach_spot): chín Người Truyền Đạo cdz1…9, người giao việc dqh, người phát thưởng dhf, chỗ Quân Đoàn ra (army)
        /// </summary>
        static readonly double[][] TD_POS =
        {
            new double[] { 81.5, 142.5, 122.5, 131.5, 151.5, 92.5, 151.5, 194.5, 157.5, 141.5, 212.5, 177.5, 160.5, 268.5, 234.5, 288.5, 273.5, 242.5 },   // 6000: (1380,2491) … (1519,2930)
            new double[] { 84.5, 192.5, 172.5, 136.5, 221.5, 103.5, 182.5, 266.5, 209.5, 212.5, 305.5, 189.5, 300.5, 346.5, 305.5, 283.5, 406.5, 297.5 }, // 6100: (1565,3244) … (1892,3884)
            new double[] { 116.5, 217.5, 201.5, 173.5, 259.5, 120.5, 222.5, 280.5, 263.5, 236.5, 331.5, 172.5, 277.5, 371.5, 336.5, 314.5, 364.5, 294.5 }, // 6200: (1167,2665) … (1424,3152)
        };
        /// <summary>dqh: 6000 (1576,2735), 6100 (1602,3657), 6200 (1465,2585); dhf: 6000 (1623,2805), 6100 (1680,3698), 6200 (1484,2587)</summary>
        static readonly double[] KT_POS = { 227.5, 158.5, 234.5, 318.5, 188.5, 91.5 }, GX_POS = { 266.5, 165.5, 274.5, 305.5, 195.5, 86.5 };
        /// <summary>
        /// Model theo kiểu hiển thị của mẫu server (npcs.json res_type): Thổ Phồn Truyền Đạo 谪臣 (passby 011), Tây Hạ Truyền Đạo 西夏法王 (enemy 318),
        /// Lý Đức Khánh 暗器房主管 (passby 084), Đoàn Hòa Phong 邵雍 (passby 010b), Đô Tùng Cát Ngõa 玄真 (enemy 193), Đại Lý Truyền Đạo 中年男 (passby
        /// 010g), Đoạn Khinh Hầu 大理三皇子 (enemy 170b), Đạt Tây Ông Tắc 藏剑阁总管30 (enemy 140b), Lý Kế Minh 金骑兵 (enemy 064b); bốn model sau nằm
        /// trong PETS của gen_npcs.py
        /// </summary>
        static readonly string[] TD_MODEL = { Jx2Npcs.BP_TD_DL, "jx2:passby_011_011_011a:60", "jx2:enemy_318_318_318_318:70" };
        static readonly double[] TD_SCALE = { 1, 0.92, 1.23 };
        static readonly string[] KT_MODEL = { Jx2Npcs.BP_KT_DL, Jx2Npcs.BP_KT_TP, "jx2:passby_084_084_084a:60" };
        static readonly string[] GX_MODEL = { "jx2:passby_010_010_010b:60", Jx2Npcs.BSM_HUYENCHAN, Jx2Npcs.BP_GX_TH };
        public static string KtGiverId(int f) => MAPS[f] + "_bp_kt";
        public static string GxId(int f) => MAPS[f] + "_bp_gx";
        public static string TdId(int f, int i) => MAPS[f] + "_bp_td" + i;
        /// <summary>Người Truyền Đạo: phe của bản đồ và thứ tự 1…9; (−1, 0) khi không phải</summary>
        public static (int F, int I) TdOf(string id)
        {
            if (id == null) return (-1, 0);
            for (int f = 0; f < MAPS.Length; f++)
            {
                string pre = MAPS[f] + "_bp_td";
                if (id.StartsWith(pre, StringComparison.Ordinal) && int.TryParse(id.Substring(pre.Length), out int i) && i >= 1 && i <= KT_N) return (f, i);
            }
            return (-1, 0);
        }
        static List<NpcDef> BuildNpcs()
        {
            var r = new List<NpcDef>();
            for (int f = 0; f < MAPS.Length; f++)
            {
                for (int i = 1; i <= KT_N; i++)
                    r.Add(new NpcDef { Id = TdId(f, i), Name = KT_TD_NAME[f] + " " + Js.Num(i), Role = R_TD, Map = MAPS[f], X = TD_POS[f][(i - 1) * 2], Y = TD_POS[f][(i - 1) * 2 + 1],
                        Look = new Look { Body = "human", Model = TD_MODEL[f], Scale = TD_SCALE[f] }, Hint = "Người Truyền Đạo" });
                r.Add(new NpcDef { Id = KtGiverId(f), Name = KT_GIVER[f], Role = R_KT, Map = MAPS[f], X = KT_POS[f * 2], Y = KT_POS[f * 2 + 1],
                    Look = new Look { Body = "human", Model = KT_MODEL[f], Scale = 1 }, Hint = "Trí Đoạt Kinh Thư" });
                r.Add(new NpcDef { Id = GxId(f), Name = GX_NPC[f], Role = R_GX, Map = MAPS[f], X = GX_POS[f * 2], Y = GX_POS[f * 2 + 1],
                    Look = new Look { Body = "human", Model = GX_MODEL[f], Scale = 1 }, Hint = "Độ cống hiến thế lực" });
            }
            return r;
        }
        public static readonly List<NpcDef> NPCS = BuildNpcs();
        public static bool IsNpc(string id) { foreach (var n in NPCS) if (n.Id == id) return true; return false; }

        /// <summary>
        /// Quân sĩ hiện ra khi hỏi nhầm (cdz_npc.lua tFightNpc): Đại Lý Hoàng Tộc Quân Sĩ 马厩守卫 (enemy 175), Thổ Phồn Phiên Tăng 邪僧 (enemy 028), Tây Hạ
        /// Quân Sĩ 憎恶 (enemy 092); npcs.txt dòng 2374 tới 2376: cấp 85, 60.000 sinh lực, công 1500–2000, chính xác 2000, né 500, phòng 50 và 15%, tốc
        /// chạy 14, AI 5 (chủ động đánh), kinh nghiệm 200.000 (số JX2)
        /// </summary>
        public static readonly MobDef[] KT_GUARD =
        {
            new MobDef { Id = "bp_kt_qs0", Name = "Đại Lý Hoàng Tộc Quân Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_175_175_175a:60", Scale = 1.3 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.3, AtkCd = 1.1, Aggro = 600.0 / 96, Elem = "vo" },
            new MobDef { Id = "bp_kt_qs1", Name = "Thổ Phồn Phiên Tăng", Look = new Look { Body = "human", Model = "jx2:enemy_028_028_028c:60", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.3, AtkCd = 1.1, Aggro = 600.0 / 96, Elem = "vo" },
            new MobDef { Id = "bp_kt_qs2", Name = "Tây Hạ Quân Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_092_092_092a:60", Scale = 1.55 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.3, AtkCd = 1.1, Aggro = 600.0 / 96, Elem = "vo" },
        };
        public const double KT_GUARD_LVL = 85, KT_GUARD_HP = 60000, KT_GUARD_MIN = 1500, KT_GUARD_MAX = 2000, KT_GUARD_ACC = 2000, KT_GUARD_DODGE = 500, KT_GUARD_DEF = 50, KT_GUARD_DEF_P = 0.15, KT_GUARD_XP = 200000;
    }
}
