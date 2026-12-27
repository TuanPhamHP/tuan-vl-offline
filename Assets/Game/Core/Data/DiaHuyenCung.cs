// Phó bản Địa Huyền Cung (地玄宫, mission 63, map 427) theo server JX2 script/missions/dixuangong/ (research/dia-huyen-cung/dhc_rules.md;
// docs/thiet-ke/dia-huyen-cung.md; ải thứ tư của chuỗi Hỏa Phụng, nguồn Thiên Ma Tà Tinh). Vào ở Côn Lôn Phái Vân Hi Hòa (Phượng Tường): đội từ 4
// người thuộc 3 lưu phái, ai cũng cấp 80 tới 99, tính cả bot; vé thường 20 tinh lực của người chơi, vé Thiên Kiêu 8 Thiên Kiêu Lệnh (bỏ ba điện,
// đánh 5 kẻ địch cùng lúc); không giới hạn lượt. Thua chỉ theo hạn của pha; không có khu chết. Tọa độ, chỉ số mẫu ở DiaHuyenCungGen.cs, thưởng ở
// DiaHuyenCungCardsGen.cs. Luật chạy ở Sim/Game.DiaHuyenCung*.cs.
namespace LacKiem.Data
{
    public static class DiaHuyenCung
    {
        public const string ID = "dhc", NAME = "Địa Huyền Cung";
        /// <summary>Vai của Côn Lôn Phái Vân Hi Hòa ở Phượng Tường (Tools/Jx2Gen/jx2link.py, id "jx500_dhc")</summary>
        public const string ROLE = "dhc", NPC_ID = "jx500_dhc";
        public const int NORMAL = 1, THIEN_KIEU = 2;
        public static string ModeName(int mode) => mode == THIEN_KIEU ? "Thiên Kiêu" : "Thường";

        /* ---------- Vào (entrynpc.lua dòng 65 tới 163) ---------- */
        public const double LVL_MIN = 80, LVL_MAX = 99, ENERGY = 20, TKL = 8;
        public const int PARTY_MIN = 4, ROUTES = 3;

        /* ---------- Ải: 0 chuẩn bị, 1 Tiền Điện, 2 Trung Điện, 3 Hậu Điện, 4 bản Thiên Kiêu, 5 hậu trường ---------- */
        public const int ST_X = 4, ST_XX = 5;
        public static readonly string[] STAGE_NAME = { "Cửa Địa Huyền Cung", "Tiền Điện", "Trung Điện", "Hậu Điện", "Địa Huyền Cung Thiên Kiêu", "Mộ Hậu Chủ Sứ" };
        /// <summary>Hạn các pha (giây, bảng pha của dhc_rules.md mục 3.1): chuẩn bị đầu 120; ải 1 mở màn 10, đánh 450; ải 2 đánh 600, sau ải 180; ải 3 nói chuyện 120, đánh 600; bản Thiên Kiêu 600; hậu trường chờ 180, đánh 600, kết thúc 60</summary>
        public const double S0 = 120, S1_OPEN = 10, S1_FIGHT = 450, S2_FIGHT = 600, S2_AFTER = 180, S3_TALK = 120, S3_FIGHT = 600, SX_FIGHT = 600, XX_WAIT = 180, XX_FIGHT = 600, XX_END = 60;
        /// <summary>Sau ải 1 không có hạn (đứng tới khi đội trưởng nói với Liễu Hiên); game đặt trần như sau ải 2 [Đ]</summary>
        public const double S1_AFTER = 600;
        /// <summary>Lâu La Thám Tử chạy tới chỗ đánh, 5 giây sau (hay khi bị hạ) sang Tiền Điện</summary>
        public const double SCOUT_RUN = 5;

        /* ---------- Ải 1: Tiền Điện ---------- */
        /// <summary>Giây 1 Thiên Âm Pháp Sư hiện; giây 6 bốc sự kiện: 40% Thiên Quân và Vạn Mã (địch), 40% Nam Cung tỷ muội, 20% Báo Tử Đầu Lâm Xung (phe người chơi)</summary>
        public const double EV_T = 6, EV1_P = 0.4, EV2_P = 0.4;
        /// <summary>Thưởng thêm khi hạ Pháp Sư: hàng đơn vị của cờ (sự kiện 1: 10, 2: 20, 3: 32; mỗi Thiên Quân, Vạn Mã, Nam Cung chết +1; Lâm Xung chết −2) là n, mỗi người cấp² × 30 / 2 × n kinh nghiệm</summary>
        public const double EV_BONUS_K = 30.0 / 2;

        /* ---------- Ải 2: Trung Điện ---------- */
        /// <summary>
        /// Giây 0, 8, …, 112 một nhân sĩ bị giam cầm chạy từ đầu tới cuối điện, sống 16 giây; tới trong 5 ô thế giới là cứu được (+2 điểm). Tốc 10
        /// của mẫu quy ra ô mỗi giây như mọi NPC phó bản (Game.DunDef: 2,2 + 0,08 × tốc)
        /// </summary>
        public const double RUN_GAP = 8, RUN_LAST = 112, RUN_LIFE = 16, RUN_REACH = 5.0 / 3, RUN_SPEED = 2.2 + 0.08 * 10; public const int RUN_N = 15;
        /// <summary>Người chạy gục khi boss, quái đi lại đứng sát trong chừng này ô [Đ: người chạy đứng làm vật, server cho quái đánh chết]; Tuyền Cứ trừ sinh lực theo vòng sáng</summary>
        public const double RUN_BLOCK = 1.2;
        /// <summary>Giây 25, 85 Hàn Băng Trận (1537 Trạng thái Băng Sương: chậm 50%, tầm 23), giây 55 Liệt Hỏa Trận (1538 Trạng thái Hỏa Diễm: 2.000 mỗi lần, tầm 8), sống 15 giây; tầm là ô thế giới (EffectRadius của chiêu)</summary>
        public static readonly double[] ICE_AT = { 25, 85 }, FIRE_AT = { 55 };
        public const double TRAN_LIFE = 15, ICE_R = 23.0 / 3, FIRE_R = 8.0 / 3, ICE_SLOW = 0.5, FIRE_DMG = 2000;
        /// <summary>Tuyền Cứ: vòng sáng 1513 Tuyền Cư Sát Thương tầm 35: 3.000 sát thương mỗi giây lên NPC phe đối địch (damage_life_monster: người chạy phe ta), −600 phòng ngoại, nội của người chơi</summary>
        public const double TC_DMG = 3000, TC_DEF = 600, TC_R = 35.0 / 3;
        /// <summary>Ải 1 sự kiện 1: Thiên Quân mang 1526 (đồng minh tầm 15 hồi 1% sinh lực tối đa mỗi 8 khung), Vạn Mã mang 1527 (+100 hộ giáp)</summary>
        public const double EV_R = 15.0 / 3, EV_HEAL = 0.01 * 18 / 8, EV_ARMOR = 100;

        /* ---------- Ải 3: Hậu Điện ---------- */
        /// <summary>Đệ tử bị giam cầm quanh Cung Chủ: 5 + 14 − số nhân sĩ chết − số đã cứu; chết thì hóa Cương Thi phe địch</summary>
        public const int HOSTAGE_BASE = 19;
        /// <summary>Người phe ta (con tin máu 1.000, Võ Lâm Tinh Anh) bị chiêu vùng của Cung Chủ đánh: game cho mỗi 3 giây hai con tin gục hóa Cương Thi [Đ]</summary>
        public const double HOSTAGE_GAP = 3; public const int HOSTAGE_PER = 2;
        /// <summary>Võ Lâm Tinh Anh (một người mỗi nhân sĩ đã cứu) đánh kẻ địch gần nhất mỗi 1,5 giây với lực đánh của mẫu [Đ: đứng làm vật]</summary>
        public const double ALLY_GAP = 1.5, ALLY_R = 6;

        /* ---------- Bản Thiên Kiêu ---------- */
        /// <summary>Thiên thần hạ phàm 10 phút; mỗi 15 giây hồi sinh người gục kèm 10 giây vô địch</summary>
        public const double GOD_T = 600, GOD_REVIVE = 15, GOD_INV = 10;

        /* ---------- Hậu trường: Mộ Hậu Chủ Sứ ---------- */
        /// <summary>Mỗi lần "Truy tìm Kẻ Chủ Mưu" tốn 2 Thiên Kiêu Lệnh, tối đa 4 boss</summary>
        public const double XX_TKL = 2; public const int XX_MAX = 4;
        /// <summary>Bộ đếm Thiên Kiêu Lệnh đã tiêu ở Địa Huyền Cung (task 3142): vào Thiên Kiêu +8, mỗi boss +2, mỗi Rương Bạc +2, mỗi lá trả phí +2; từ 50 dùng bossMod2; ra bậc 4 thì về 0</summary>
        public const string K_SCORE = "dhc_diem"; public const double SCORE_HIGH = 50;
        /// <summary>Mộ Hậu Chủ Sứ theo bậc (khóa mẫu) và trọng số bossMod (dưới 50) / bossMod2 (từ 50)</summary>
        public static readonly string[][] XX_BOSS =
        {
            null,
            new[] { "Hồng Kỳ Tinh Địa", "Hắc Kỳ Tinh Địa", "Lam Kỳ Tinh Địa", "Hoàng Kỳ Tinh Địa", "Bạch Kỳ Tinh Địa" },
            new[] { "Hồng Kỳ Chủ Địa", "Hắc Kỳ Chủ Địa", "Lam Kỳ Chủ Địa", "Hoàng Kỳ Chủ Địa", "Bạch Kỳ Chủ Địa" },
            new[] { "Lôi Thường Chủ Địa", "Hỏa Đường Chủ Địa", "Phong Đường Chủ Địa" },
            new[] { "Uyển Nhu Vân Địa", "Uyển Thanh Nhi Địa" },
        };
        public static readonly double[][] XX_W =
        {
            null,
            new double[] { 1430, 1430, 1430, 1430, 1430 }, new double[] { 510, 510, 510, 510, 510 }, new double[] { 100, 100, 100 }, new double[] { 0, 0 },
        };
        public static readonly double[][] XX_W2 =
        {
            null,
            new double[] { 1440, 1440, 1430, 1430, 1430 }, new double[] { 500, 500, 500, 500, 500 }, new double[] { 100, 100, 100 }, new double[] { 15, 15 },
        };
        public static readonly string[] XX_CHEST = { null, "Tinh Anh Bảo Rương", "Ngũ Kỳ Bảo Rương", "Tam Đường Bảo Rương", "Ngưng Nguyệt Bảo Rương" };
        /// <summary>Tên hiện của Mộ Hậu Chủ Sứ theo mẫu: catalog ghi tên mẫu có hậu tố "Địa"</summary>
        public static string Shown(string key) => key.EndsWith(" Địa") ? key.Substring(0, key.Length - 4) : key;

        /* ---------- Thưởng ---------- */
        /// <summary>Kinh nghiệm JX2 ải 1, 2, 3 (cũng là kẻ địch chết thứ 1, 3, 5 của bản Thiên Kiêu): 2,0, 2,5, 3,0 triệu; Mộ Hậu Chủ Sứ 1 tới 4: 3,5, 4,0, 4,5, 5,0 triệu</summary>
        public static readonly double[] XP = { 0, 2000000, 2500000, 3000000 };
        public static readonly double[] XP_XX = { 0, 3500000, 4000000, 4500000, 5000000 };
        /// <summary>Rương Bạc 2 Thiên Kiêu Lệnh; lá trả phí Kim Rương 2 Thiên Kiêu Lệnh (t_cost)</summary>
        public const double YIN_TKL = 2, PAID_TKL = 2; public const int YIN_N = 4, CARDS = 8;
        /// <summary>
        /// Bảo Rương Thiên Âm Tinh Lực (npc/box1.lua, npcMod "天阴精力箱" sống 180 giây; server tắt ở mission.lua Box4 và mọi stage, chủ dự án chốt
        /// 27/12/2026 bật lại): một rương sau ải 1, 2, 3, sau Cung Chủ của bản Thiên Kiêu và sau mỗi kẻ chủ mưu ở hậu trường; mỗi người mở một lần
        /// (MV_IS_OPENED_BOX đặt lại mỗi ải), tốn 20 tinh lực, cần một ô trống, rút một dòng bảng DHC_jingli. Game không có dáng 箱子钱, mượn dáng
        /// Rương Kim Cương (IBbaoxiang) [Đ]
        /// </summary>
        public const string JINGLI_NAME = "Bảo Rương Thiên Âm Tinh Lực", JINGLI_KEY = "IBbaoxiang", JINGLI_TABLE = "DHC_jingli";
        public const double JINGLI_ENERGY = 20, JINGLI_LIFE = 180;


        /* ---------- Nhiệm vụ ngày (daily_task.lua) ---------- */
        public static readonly string[] TASK_NAME = { "Sơ thám", "Đại phá", "Truy hung" };
        public static readonly string[] TASK_SAY = { "Thông ba điện, hạ Cung Chủ Địa Huyền Cung.", "Hạ đủ bốn Mộ Hậu Chủ Sứ.", "Hạ kẻ địch được chỉ định." };
        public static readonly double[] TASK_XP = { 3000000, 4000000, 6000000 };
        /// <summary>Boss chỉ định của việc 3 theo trọng số: Pháp Sư 15, Ngục Tốt 15, Cung Chủ 20, năm Tinh Anh 10 mỗi con</summary>
        public static readonly string[] TASK_BOSS = { "Thiên Âm Pháp Sư Địa", "Thiên Âm Ngục Tốt Địa", "Địa Huyền Cung Cung Chủ Địa", "Hồng Kỳ Tinh Địa", "Hắc Kỳ Tinh Địa", "Lam Kỳ Tinh Địa", "Hoàng Kỳ Tinh Địa", "Bạch Kỳ Tinh Địa" };
        public static readonly double[] TASK_BOSS_W = { 15, 15, 20, 10, 10, 10, 10, 10 };
        public const string K_TASK = "dhc_nv";

        /* ---------- Lời (entrynpc.lua, stage*.lua) ---------- */
        public const string SAY_NPC = "Thiên Âm Giáo chiếm cứ Địa Huyền Cung, giam cầm không ít nhân sĩ võ lâm. Số lưu phái trong tổ đội càng nhiều giải thưởng càng tốt.";
        public const string SAY_S0 = "Có mắt không tròng, tiếp chiêu đây!";
        public const string SAY_S1 = "Ta đợi ngươi đến cứu người";
        public const string SAY_S3 = "Nói ít thôi, xem đây!";
        public const string SAY_XX = "Truy tìm Kẻ Chủ Mưu";
    }
}
