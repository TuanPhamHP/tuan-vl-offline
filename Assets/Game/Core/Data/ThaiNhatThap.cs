// Phó bản Thái Nhất Tháp (太一塔, mission 66, map 6075) theo server JX2 script/missions/taiyi/ (research/thai-nhat-thap/tnt_rules.md;
// docs/thiet-ke/thai-nhat-thap.md; chủ dự án chốt 25/12/2026, ải thứ hai của chuỗi Hỏa Phụng). Vào ở Tiên Phong Dương Tôn Bảo (bản Thường) hay
// Mộc Quế Anh (bản Anh Hùng) ở Tương Dương, Thành Đô, Biện Kinh, Tuyền Châu: cấp 90, bản Thường đội 1 tới 8 người, bản Anh Hùng 4 tới 8 người
// thuộc 4 lưu phái trở lên và chỉ thứ Tư, thứ Bảy, Chủ nhật; vé 20 tinh lực của người chơi hay 4 Thiên Kiêu Lệnh của đội trưởng; 16 lượt mỗi
// ngày gộp hai bản. Sáu ải trên một map: ba ải Phạn Thiên Lâm rồi ba ải tháp; mỗi ải chuẩn bị 5 phút, đánh 5 phút, khu kết thúc 5 phút; cả phó
// bản 120 phút. Tọa độ, chỉ số mẫu ở ThaiNhatThapGen.cs, thưởng ở ThaiNhatThapCardsGen.cs. Luật chạy ở Sim/Game.ThaiNhatThap*.cs.
using System;

namespace LacKiem.Data
{
    public static class ThaiNhatThap
    {
        public const string ID = "tnt", NAME = "Thái Nhất Tháp";
        /// <summary>Vai của hai Tiên Phong ở bốn thành (Tools/Jx2Gen/jx2link.py): id "jx&lt;map&gt;_tnt_yzb" mở bản Thường, "_mgy" mở bản Anh Hùng</summary>
        public const string ROLE = "tnt";
        public static bool IsHeroNpc(string npcId) => npcId != null && npcId.EndsWith("_mgy", StringComparison.Ordinal);
        public const int NORMAL = 1, HERO = 2;
        public static string ModeName(int mode) => mode == HERO ? "Anh Hùng" : "Thường";
        public static int Lv(int mode) => mode == HERO ? 1 : 2;

        /* ---------- Vào phó bản (TY/head.lua dòng 14 tới 75, 652 tới 678; muguiying_npc.lua, yangzongbao_npc.lua) ---------- */
        public const double ENTER_LVL = 90, ENERGY = 20, TKL = 4, DAY_MAX = 16;
        public const int PARTY_MAX = 8, HERO_MIN = 4, HERO_ROUTES = 4;
        /// <summary>Bản Anh Hùng chỉ mở thứ Tư, thứ Bảy, Chủ nhật (date("%w") là 3, 6, 0) theo giờ GMT+7</summary>
        public static bool HeroDay(double day) { int w = (int)(((long)day + 4) % 7); return w == 3 || w == 6 || w == 0; }
        /// <summary>Khóa c.Mats: ngày (Economy.DayOf) và số lượt đã vào hôm đó</summary>
        public const string K_DAY = "tnt_ngay", K_N = "tnt_n";

        /* ---------- Nhịp (tStage00 tới tStage06, phasebase.lua) ---------- */
        public const double PREP0 = 300, PREP = 300, FIGHT = 300, END = 300, MISSION = 120 * 60;
        public static readonly string[] STAGE_NAME = { "Khu chuẩn bị", "Nhiên Tịch Chi Thương", "Cự Thú Thôn Vân", "Phạn Thiên Chi Mộng", "Tịch Tà Chi Hí", "Nghiệp Nhẫn", "Hàng Long Hữu Hối" };
        /// <summary>Giây thoại mở màn trước khi boss đánh (mỗi câu 2 giây): 3, 3, 2, 9, 5, 4 câu</summary>
        public static readonly double[] TALK_T = { 0, 6, 6, 4, 18, 10, 8 };
        /// <summary>Thoại kết sau khi boss gục, trước khi qua ải (ải 1, 2, 5 có thoại; ải 3 sáu câu; ải 4, 6 qua ngay)</summary>
        public static readonly double[] OUTRO_T = { 0, 6, 6, 12, 0, 17, 0 };
        /// <summary>Đi từ khu chết quay lại trận (jjg_npc.lua): 1 Thiên Kiêu Lệnh</summary>
        public const double BACK_TKL = 1;
        /// <summary>Đứng trong chừng này ô quanh khu chết là đang ở khu chết; đứng gần NPC trong NEAR ô thì nói chuyện được</summary>
        public const double DEATH_R = 6, NEAR = 3;
        /// <summary>Rương rải trong ±5 ô thế giới quanh chỗ rơi (boxes.lua), một ô thế giới chừng một phần ba ô sim</summary>
        public const double CHEST_SPREAD = 5.0 / 3;
        /// <summary>Đổi bán kính, khoảng cách của script (ô thế giới) sang ô sim</summary>
        public const double WU = 1.0 / 3;

        /* ---------- Mẫu NPC (khóa ThaiNhatThapGen.MOBS) ---------- */
        static string H(int mode, string hero, string normal) => mode == HERO ? hero : normal;
        public static string M_XY(int m) => H(m, "TYT_HyuxiuluoXY", "TYT_NyuxiuluoXY");
        public static string M_SHARD(int m) => H(m, "TYT_HXYsuiying", "TYT_NXYsuiying");
        public static string M_TYS1(int m) => H(m, "TYT_HjingleiTYS", "TYT_NjingleiTYS");
        public static string M_TYS2(int m) => H(m, "TYT_HyehuoTYS", "TYT_NyehuoTYS");
        public static string M_CUB(int m) => H(m, "TYT_HTYXS", "TYT_NTYXS");
        public static string M_YZB(int m) => H(m, "TYT_HtaiyiYZB", "TYT_NtaiyiYZB");
        public static string M_MGY(int m) => H(m, "TYT_HtaiyiMGY", "TYT_NtaiyiMGY");
        public static string M_BIXIE(int m) => H(m, "TYT_HBixie", "TYT_NBixie");
        public static string M_HHLJ(int m) => H(m, "TYT_HHHLJ", "TYT_NHHLJ");
        public static string M_YLFH(int m) => H(m, "TYT_HYLFH", "TYT_NYLFH");
        public static string M_SOUL(int m) => H(m, "TYT_HSongsoul", "TYT_NSongsoul");
        public const string M_PUPPET = "TYT_Hkuilei", M_MEIMO = "TYT_Hmeimo", M_MEIKING = "TYT_Hmeimoking", M_STORM = "TYT_LJFB", M_SHADOW = "TYT_HYLFHshadow",
            M_SWORD = "TYT_HHLJsword", M_ALLY_YZB = "TYT_TaiyiBSYZB", M_ALLY_MGY = "TYT_TaiyiBSMGY", M_GUIDE_YZB = "TYT_XianfengYZB", M_GUIDE_MGY = "TYT_XianfengMGY",
            M_JJG = "TYT_Jingjing", M_ROD = "TYT_Bileizhen";
        public static readonly string[] M_MUSH = { "TYT_BlackMogu", "TYT_GrennMogu", "TYT_RedMogu", "TYT_BlueMogu" };
        public static readonly string[] MUSH_NAME = { "Nấm Đen", "Nấm Lục", "Nấm Đỏ", "Nấm Lam" };
        public const int BLACK = 0, GREEN = 1, RED = 2, BLUE = 3;
        /// <summary>Tên hiện</summary>
        public const string N_MGY = "Mộc Quế Anh", N_YZB = "Dương Tôn Bảo", N_JJG = "Thanh Thanh Cô Nương", N_XY = "Ngọc Tu La Tiêu Dịch", N_SHARD = "Tu La Toái ảnh",
            N_TYS = "Cửu Long Thôn Vân Thú", N_CUB = "Thôn Vân Thú", N_ROD = "Cột Thu Lôi", N_MGY_BOSS = "Mộc Quế Anh (bị mê hoặc)", N_YZB_BOSS = "Dương Tôn Bảo (bị mê hoặc)",
            N_PUPPET = "Con Rối", N_MEIMO = "Mị Ma", N_MEIKING = "Mị Hoặc Vương", N_BIXIE = "Thần Thú Tịch Tà", N_HHLJ = "Hoang Hỏa Lưu Kim", N_STORM = "Lưu Kim Phong Bạo",
            N_SWORD = "Hoang Hỏa Lưu Kim Đao", N_YLFH = "Gia Luật Phi Hồng", N_SHADOW = "Gia Luật Phi Hồng (ảnh)", N_SOUL = "Đại Tống Anh Hồn";

        /// <summary>Sát thương theo bản: cấp 1 của chiêu là bản Anh Hùng, cấp 2 là bản Thường (script/skill/外传新增/太一塔)</summary>
        public static double D(int mode, double hero, double normal) => mode == HERO ? hero : normal;

        /* ---------- Ải 1: Ngọc Tu La Tiêu Dịch (T1) ---------- */
        /// <summary>Mốc máu gọi 2 Toái ảnh, boss tàng hình và +300% công ngoại tới khi hạ hết Toái ảnh</summary>
        public static readonly double[] ST1_MARK = { 0.95, 0.75, 0.55, 0.35, 0.15 };
        public const int ST1_SHARDS = 2; public const double ST1_STEALTH_ATK = 3;
        /// <summary>Toái ảnh tỏa Toái ảnh Cháy (1761) 750 hay 300 sinh lực mỗi giây quanh mình</summary>
        public const double ST1_SHARD_BURN_H = 750, ST1_SHARD_BURN_N = 300, ST1_SHARD_BURN_R = 2;
        /// <summary>Mỗi 10 giây Bạo toàn màn hình (1763): tối đa 8 người trong 50 ô, mỗi phát nổ bán kính 9 ô thế giới, 30.000 hay 7.000</summary>
        public const double ST1_BLAST_GAP = 10, ST1_BLAST_H = 30000, ST1_BLAST_N = 7000, ST1_BLAST_R = 9 * WU, ST1_BLAST_DELAY = 1.5; public const int ST1_BLAST_MAX = 8;

        /* ---------- Ải 2: Cửu Long Thôn Vân Thú (T2) ---------- */
        /// <summary>Hình 1: mỗi 20 giây 10 Cột Thu Lôi sống 10 giây, boss bị trói 10 giây và tung Sấm toàn màn hình 50% hay 10% sinh lực tối đa mỗi giây trong 3 giây</summary>
        public const double ST2_THUNDER_GAP = 20, ST2_ROD_LIFE = 10, ST2_THUNDER_ROOT = 10, ST2_THUNDER_H = 0.5, ST2_THUNDER_N = 0.1, ST2_THUNDER_N_TICK = 3, ST2_THUNDER_DELAY = 2;
        /// <summary>Bấm Cột Thu Lôi trong 9 ô thế giới thì vô địch 12 giây, mỗi người một cột mỗi đợt</summary>
        public const double ST2_ROD_R = 9 * WU, ST2_ROD_INV = 12;
        /// <summary>Hình 1: mỗi 3 giây một Thôn Vân Thú nhỏ mọc chỗ một người ngẫu nhiên, bị trói, nổ 1766 (3.000, trói 3 giây) khi chạm người; nổ cạnh boss thì boss mất 2.000.000 [suy luận]</summary>
        public const double ST2_CUB_GAP = 3, ST2_CUB_BOOM = 3000, ST2_CUB_BOOM_R = 15 * WU, ST2_CUB_BOSS = 2000000, ST2_CUB_LIFE = 300;
        /// <summary>Hình 1 xuống 50% máu: đánh choáng toàn thể, tự chết sau 4 giây, 4 giây sau hình 2 mọc cùng chỗ với phần trăm máu đã ghi</summary>
        public const double ST2_HALF = 0.5, ST2_MORPH_T = 4, ST2_STUN = 3;
        /// <summary>Hình 2: mỗi 15 giây 3 người bị gắn bom; 5 giây sau chỗ người đó đứng mọc Lửa trại, Đống Lửa Cháy 35% hay 3% sinh lực mỗi giây</summary>
        public const double ST2_BOMB_GAP = 15, ST2_BOMB_DELAY = 5, ST2_FIRE_H = 0.35, ST2_FIRE_N = 0.03, ST2_FIRE_R = 1.6; public const int ST2_BOMBS = 3;

        /* ---------- Ải 3: Dương Tôn Bảo và Mộc Quế Anh bị mê hoặc (T3) ---------- */
        /// <summary>Mỗi 2 giây máu hai người đặt bằng trung bình phần trăm; mỗi 50 giây hai người bị trói 4 giây rồi đổi chỗ</summary>
        public const double ST3_SYNC = 2, ST3_SWAP_GAP = 50, ST3_SWAP_ROOT = 4;
        /// <summary>Mộc Quế Anh: thủ ngoại 9999 điểm, 99%; thủ nội 0. Dương Tôn Bảo ngược lại (mẫu server)</summary>
        public const double ST3_DEF = 9999, ST3_DEFP = 0.99;
        /// <summary>Vòng sáng hồi máu của Mộc Quế Anh (1657 state_life_per_per8f 20 điểm mỗi 8 khung)</summary>
        public const double ST3_MGY_REGEN = 20 * 18.0 / 8;
        /// <summary>Mỗi 6 giây một Con Rối ở 1 trong 6 chỗ, sống 7 giây, tung ngay Bẫy Nổ (1768) bán kính 15 ô thế giới, 30.000 hay 7.000, hất ngã</summary>
        public const double ST3_PUPPET_GAP = 6, ST3_PUPPET_LIFE = 7, ST3_PUPPET_R = 15 * WU, ST3_PUPPET_H = 30000, ST3_PUPPET_N = 7000, ST3_PUPPET_DELAY = 2;
        /// <summary>Bản Anh Hùng: mỗi 15 giây Đả kích trầm trọng (1658) rồi Đánh bay (1659), 8.000 mỗi chiêu, lên người gây sát thương nhiều nhất</summary>
        public const double ST3_HEAVY_GAP = 15, ST3_HEAVY = 8000;
        /// <summary>Bản Anh Hùng: mỗi 10 giây 3 Mị Ma; Mị Ma tới gần Dương Tôn Bảo (15 ô thế giới) hóa Mị Hoặc Vương, gần Mộc Quế Anh thì nổ (1656, 5.000)</summary>
        public const double ST3_MEIMO_GAP = 10, ST3_MEIMO_R = 15 * WU, ST3_MEIMO_BOOM = 5000, ST3_MEIMO_BOOM_R = 20 * WU; public const int ST3_MEIMO_N = 3, ST3_MEIMO_LOSE = 18;

        /* ---------- Ải 4: Thần Thú Tịch Tà (T4) ---------- */
        /// <summary>Chu kỳ 45 giây: giây 15 mọc nấm và khiên, giây 20 boss đi ăn nấm, giây 30 chưa tới thì được dịch tới</summary>
        public const double ST4_CYCLE = 45, ST4_MUSH_T = 15, ST4_GO_T = 20, ST4_WARP_T = 30, ST4_EAT_R = 1.2;
        /// <summary>Khiên hút 5.000.000 sát thương ngoại và 5.000.000 nội trong 60 giây; game gộp một khiên 10.000.000 [Đ]</summary>
        public const double ST4_SHIELD = 10000000, ST4_SHIELD_DUR = 60;
        /// <summary>Boss ăn nấm: Đỏ +26% tốc chạy, +100% công 15 giây; Lục hồi 40% hay 20% sinh lực; Đen mất khiên, +22% tốc chạy 15 giây; Lam: người gây sát thương nhiều nhất bị chậm 80%, mất 5% sinh lực mỗi giây 5 giây</summary>
        public const double ST4_RED_SPD = 0.26, ST4_RED_ATK = 1, ST4_BUFF_T = 15, ST4_GREEN_H = 0.4, ST4_GREEN_N = 0.2, ST4_BLACK_SPD = 0.22, ST4_BLUE_SLOW = 0.8, ST4_BLUE_HPP = 0.05, ST4_BLUE_T = 5;
        /// <summary>Người ăn nấm: mất 4,5% hay 2% sinh lực mỗi giây trong 10 giây; Lục +1.000 lực đánh, Đỏ, Lam +100% công, cùng 30 giây; Đen không cho gì</summary>
        public const double ST4_EAT_HPP_H = 0.045, ST4_EAT_HPP_N = 0.02, ST4_EAT_LOSE_T = 10, ST4_EAT_BUFF_T = 30, ST4_EAT_DMG = 1000, ST4_EAT_ATK = 1;
        /// <summary>Mỗi 6 giây Tịch Tà Tử Đạn Bạo (1769) lên 3 người: nổ bán kính 9 ô thế giới, 24.000 hay 4.200</summary>
        public const double ST4_BLAST_GAP = 6, ST4_BLAST_H = 24000, ST4_BLAST_N = 4200, ST4_BLAST_R = 9 * WU, ST4_BLAST_DELAY = 1.5; public const int ST4_BLAST_MAX = 3;

        /* ---------- Ải 5: Hoang Hỏa Lưu Kim (T5) ---------- */
        /// <summary>Ngưng Băng Quyết (2,95,1510): mở trận được 1 viên, dùng thì vô địch 4 giây, hồi 8 giây, chỉ dùng ở ải 5; thu lại khi rời ải</summary>
        public const string NBQ = "ngung_bang_quyet";
        public const double NBQ_INV = 4, NBQ_CD = 8;
        /// <summary>Hoang Hỏa Lưu Kim (2,0,30072): qua ải 5 mỗi người gieo 1% (kill_trigger.lua drop_huanghuoliujin); nguồn duy nhất</summary>
        public const string HHLJ = "hoang_hoa_luu_kim";
        public const double HHLJ_P = 0.01;
        /// <summary>Đại Kim Đao: giây 0, 6, …, 60 đánh dấu chân một người, 2 giây sau chém bán kính 18 ô thế giới, 90.000 hay 15.000</summary>
        public const double ST5_CUT_GAP = 6, ST5_CUT_LAST = 60, ST5_CUT_DELAY = 2, ST5_CUT_R = 18 * WU, ST5_CUT_H = 90000, ST5_CUT_N = 15000;
        /// <summary>Giây 1, 16, 31, 46, 60: 50% Hoang Hỏa Liệt Diệm (cả đài, 16.000 hay 4.000), 50% Hoang Hỏa Chi Cầu (150% hay 30% sinh lực tối đa, đỡ bằng Ngưng Băng Quyết)</summary>
        public static readonly double[] ST5_FIRE_AT = { 1, 16, 31, 46, 60 };
        public const double ST5_FLAME_H = 16000, ST5_FLAME_N = 4000, ST5_BALL_H = 1.5, ST5_BALL_N = 0.3, ST5_FIRE_DELAY = 2, ST5_ARENA_R = 50 * WU;
        /// <summary>Từ giây 61 boss về giữa đài; tới nơi thì bị trói 10 giây, tung Hoang Hỏa Lưu Kim 6.000 hay 1.400 mỗi giây trong 10 giây; giây 70 chưa tới thì được dịch vào; bộ đếm về −10</summary>
        public const double ST5_ULT_GO = 61, ST5_ULT_WARP = 70, ST5_ULT_T = 10, ST5_ULT_H = 6000, ST5_ULT_N = 1400, ST5_ULT_RESET = -10;
        /// <summary>Lưu Kim Phong Bạo: tàng hình, tuần tra, chạm thì bị trói 3 giây (Lốc Xoáy Định Thân)</summary>
        public const double ST5_STORM_R = 1, ST5_STORM_ROOT = 3, ST5_STORM_SPD = 1.6, ST5_SWORD_T = 5;

        /* ---------- Ải 6: Gia Luật Phi Hồng (T6) ---------- */
        /// <summary>Trên 65% và dưới 35%: mỗi 10 giây bị trói 4 giây, Lưu Quang Tuyệt Ảnh (1680, 500.000 mỗi 9 khung) theo đường thẳng tới một người và Hồi Long Thương (1756, 10.000 hay 3.500)</summary>
        public const double ST6_HI = 0.65, ST6_LO = 0.35, ST6_BEAM_GAP = 10, ST6_BEAM_FIRST = 5, ST6_BEAM_ROOT = 4, ST6_BEAM = 500000, ST6_BEAM_DELAY = 1.5, ST6_BEAM_LEN = 12, ST6_BEAM_R = 1.2,
            ST6_SPEAR_H = 10000, ST6_SPEAR_N = 3500, ST6_SPEAR_R = 2;
        /// <summary>35 tới 65%: boss bị dịch tới giữa và trói, bóng mọc; mỗi giây chia máu; mỗi 3 giây vòng tròn nổ (1775, bán kính 7 ô thế giới, 90.000 hay 15.000) rồi cháy (1776, 20.000 hay 3.000 mỗi giây 3 giây)</summary>
        public const double ST6_RING_GAP = 3, ST6_RING_R = 7 * WU, ST6_RING_H = 90000, ST6_RING_N = 15000, ST6_BURN_H = 20000, ST6_BURN_N = 3000, ST6_BURN_T = 3, ST6_RING_DELAY = 1.5;
        /// <summary>Liệt Hỏa: mỗi 6 giây một đống ở một trong 23 chỗ (hỗn loạn 3 giây khi đứng trong); dưới 35% lần đầu sau 13 giây, lửa ở lại</summary>
        public const double ST6_FIRE_GAP = 6, ST6_FIRE_FIRST = 13, ST6_FIRE_R = 1.3, ST6_CONFUSE = 3;
        /// <summary>Bẫy: giẫm vào cụm ô bẫy khi đang đánh thì mọc 3 Đại Tống Anh Hồn, mỗi người cách nhau trên 5 giây</summary>
        public const int ST6_SOULS = 3; public const double ST6_TRAP_GAP = 5;

        /* ---------- Lời (TY/head.lua, tstage0*.lua) ---------- */
        /// <summary>Lời chào của hai Tiên Phong (yangzongbao_npc.lua, muguiying_npc.lua; sửa chính tả bản dịch)</summary>
        public const string SAY_GUIDE = "Trận chiến Kim Sa Than, Dương Lệnh Công bị gian thần Phan Mỹ bán đứng nên đã sa vào tay quân Liêu và hi sinh nơi đất Liêu. Biết tin Dương Nghiệp được an táng ở nơi tên là Thái Nhất Tháp, ta và Quế Anh phụng lệnh xông vào tháp tìm hài cốt và bội đao Hoang Hỏa Lưu Kim của Lệnh Công. Thái Nhất Tháp cơ quan trùng trùng, đại hiệp đã sẵn sàng chưa?";
        public const string SAY_OPEN = "Đội trưởng nói với Mộc Quế Anh \"Mở ải\".";
        public const string SAY_NEXT = "Đội trưởng nói với Mộc Quế Anh để sang ải kế; mở rương trước khi đi, rương ải này sẽ biến mất.";
        public const string SAY_ST2 = "Thần Lôi Động Cửu Thiên! Mau tới Cột Thu Lôi!";
        public const string SAY_ST2_BOMB = "Mang bom tới chỗ không người!";
        public const string SAY_ST3 = "Cả hai bị mê hoặc rồi! Mộc Quế Anh chỉ sợ nội công, Dương Tôn Bảo chỉ sợ ngoại công.";
        public const string SAY_ST4 = "Đừng để Thần Thú ăn nấm Đỏ, Lam, Lục. Để nó ăn Nấm Đen thì khiên mới vỡ.";
        public const string SAY_ST5_BALL = "Hoang Hỏa Chi Cầu! Mau dùng Ngưng Băng Quyết!";
        public const string SAY_ST6 = "Tránh phía trước và phía sau Gia Luật Phi Hồng, tránh vùng hài cốt ven sân!";
    }
}
