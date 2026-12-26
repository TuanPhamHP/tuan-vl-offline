// Danh vọng ba phe Thiên Hành Tiêu Cục, Lục Phiến Môn, Tụ Bảo Trai theo JX2 server (docs/thiet-ke/danh-vong.md): ba danh vọng pop 3, 4, 5
// (task 3327–3329, script/missions/yp/pop_ex.lua), chuỗi dẫn nhập và việc ngày, tuần (gtask 344–369), vật phẩm danh vọng 2/1/31052–31057.
// Chỉ dữ liệu; luật ở Sim/Game.DanhVong.cs. Nhiệm vụ là QuestDef dòng LINE, chỉ nằm trong Quests.QUEST và người giao (Quests.ByGiver), không
// vào Quests.QUESTS, để các bảng và test của nhiệm vụ cốt truyện, thế giới không đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một phe danh vọng: tên, pop và task của server, NPC, tiệm danh vọng, hai vật phẩm cộng danh vọng (+100, +10)</summary>
    public sealed class DvFaction
    {
        public int Pop; public double Task; public string Name, Npc, NpcName, Say, Info, ItemBig, ItemSmall; public int Shop;
    }

    /// <summary>Thông tin thêm của một nhiệm vụ danh vọng: phe, loại (dẫn nhập, ngày, tuần), số gtask, kinh nghiệm JX2, có mở danh vọng không</summary>
    public sealed class DvQuest
    {
        public string Id; public int Faction, Gtask; public string Kind; public double Jx2Xp; public bool Opens;
        public bool Repeat => Kind != DanhVong.K_INTRO;
    }

    public static class DanhVong
    {
        /// <summary>Dòng (QuestDef.Line) của nhiệm vụ danh vọng; vai NPC (NpcDef.Role) của ba NPC phe</summary>
        public const string LINE = "dv", ROLE = "danhvong";
        /// <summary>Loại nhiệm vụ: dẫn nhập (một lần), ngày, tuần</summary>
        public const string K_INTRO = "intro", K_DAY = "ngay", K_WEEK = "tuan";
        /// <summary>Cấp nhận việc (gtask_condition 30001: Lv 80)</summary>
        public const double LVL = 80;
        /// <summary>Danh vọng khi xong chuỗi dẫn nhập (_gtask_award), mỗi lần trả việc lặp (_gtask_award1)</summary>
        public const double OPEN_GAIN = 2000, TASK_GAIN = 100;
        /// <summary>Số lần trả việc tuần tối đa mỗi tuần (pop_ex.lua: đếm 4 bit, dừng ở 10)</summary>
        public const int WEEK_MAX = 10;
        /// <summary>
        /// Mốc mức danh vọng theo VNG và điều kiện tiệm 3074–3076 (2.000, 6.000, 13.000, 24.000, 40.000), trần 40.000 [Đ]. Bảng chung của engine
        /// (settings/pop/pop_level.txt) ghi 12.000, 20.000 nhưng tiệm đòi 13.000 "Công danh lớn lao" và 24.000
        /// </summary>
        public static readonly double[] TIERS = { 0, 2000, 6000, 13000, 24000, 40000 };
        public const double CAP = 40000;
        /// <summary>Tên mức (pop_ex.lua tLevelName)</summary>
        public static readonly string[] TIER_NAMES = { "Sơ xuất mao lư", "Bộc lộ tài năng", "Danh tiếng thước khởi", "Công danh lớn lao", "Cựu phụ thịnh danh", "Vạn người ngưỡng mộ" };
        public static int TierOf(double v) { int k = 0; for (int i = 1; i < TIERS.Length; i++) if (v >= TIERS[i]) k = i; return k; }
        public static string TierName(double v) => TIER_NAMES[TierOf(v)];
        /// <summary>Mốc kế tiếp; đã ở mức cao nhất thì NaN</summary>
        public static double NextTier(double v) { foreach (var t in TIERS) if (v < t) return t; return double.NaN; }

        /// <summary>Thành NPC phe đứng [Đ]: Đại Lý phủ, thành của Thất Lạc Nhai (map 6300 có quái), như hai NPC Văn Sức (VanSuc.NPC_MAP)</summary>
        public const string NPC_MAP = "jx400";
        /// <summary>Id NPC theo map gốc 6300 như jx425_lta của Văn Sức</summary>
        public const string NPC_TK = "jx6300_tk", NPC_DV = "jx6300_dv", NPC_LGT = "jx6300_lgt", NPC_TTB = "jx6300_ttb";

        /// <summary>Vật phẩm danh vọng (other.txt 2/1/31052–31057): ba loại +100, ba loại +10</summary>
        public const string LENH_KY = "lenh_ky_tieu_cuc", LENH_BAI = "lenh_bai_luc_phien", TIN_VAT = "tin_vat_tu_bao", DON_KIEM = "don_kiem_tieu_su",
            MAT_THU = "mat_thu_luc_phien", HANG_HOA = "hang_hoa_bi_mat";
        public const double ITEM_BIG = 100, ITEM_SMALL = 10;

        public static readonly DvFaction[] FACTIONS =
        {
            new DvFaction { Pop = 3, Task = 3327, Name = "Thiên Hành Tiêu Cục", Npc = NPC_TK, NpcName = "Thiên Khải-Tiêu Đầu", Shop = 3074, ItemBig = LENH_KY, ItemSmall = DON_KIEM,
                Say = "Gánh Nhật Nguyệt, đeo Tinh Thần, tôi vận tiêu không có nơi không thể vận đến.",
                Info = "Một trong những tiêu cục lớn nhất trung nguyên, khẩu hiệu uy tín thiên hạ, hàng đến đúng ngày, gần đây phái tổng tiêu đầu Thiên Khởi đến Thất Lạc Nhai xây dựng phân cục, để mở rộng phạm vi kinh doanh." },
            new DvFaction { Pop = 4, Task = 3328, Name = "Lục Phiến Môn", Npc = NPC_DV, NpcName = "Đạp vân-Lục Phiến Môn", Shop = 3075, ItemBig = LENH_BAI, ItemSmall = MAT_THU,
                Say = "Yếu quyết tu luyện khinh công chỉ có chăm chỉ, không ngừng cố gắng sẽ có thu hoạch.",
                Info = "Bộ khoái của quan phủ trung nguyên lập thành một tổ chức, bề ngoài mang trọng trách trừ gian diệt ác, nhưng thực tế là làm công việc thám thính tình hình địch, giám sát quan lại." },
            new DvFaction { Pop = 5, Task = 3329, Name = "Tụ Bảo Trai", Npc = NPC_LGT, NpcName = "Lâm Gia Thành-người giàu", Shop = 3076, ItemBig = TIN_VAT, ItemSmall = HANG_HOA,
                Say = "Quan quan cư câu, tại hạ chi châu; Yếu điều thục nữ, quân tử hiếu cầu.",
                Info = "Gần đây mới xuất hiện tổ chức, tương truyền là do thương hội ở khắp nơi tập hợp thành, nhưng không rõ người lãnh đạo là ai." },
        };
        /// <summary>Phe của NPC id; -1 khi không phải NPC phe</summary>
        public static int FactionOfNpc(string id) { for (int i = 0; i < FACTIONS.Length; i++) if (FACTIONS[i].Npc == id) return i; return -1; }
        /// <summary>Khóa c.Mats của danh vọng phe f, trùng khóa tiệm 3074–3076 đọc (ThoiTrang.KeyPop)</summary>
        public static string Key(int f) => ThoiTrang.KeyPop(FACTIONS[f].Task);
        /// <summary>Khóa c.Mats của cờ đã mở danh vọng phe f</summary>
        public static string KeyOpen(int f) => "dv_mo_" + Js.Num(FACTIONS[f].Task);
        /// <summary>Khóa ngày đã trả việc ngày, tuần và số lần trong tuần của việc tuần (theo số gtask)</summary>
        public static string KeyDay(DvQuest m) => "dv_ngay_" + m.Gtask;
        public static string KeyWeek(DvQuest m) => "dv_tuan_" + m.Gtask;
        public static string KeyWeekN(DvQuest m) => "dv_tuan_n_" + m.Gtask;
        /// <summary>Lời NPC khi chưa mở danh vọng (pop_npc_talk)</summary>
        public const string SAY_LOCKED = "Hãy hoàn thành nhiệm vụ hướng dẫn danh vọng trước rồi quay lại!";
        /// <summary>Lời server khi trả việc lặp (Msg2Player)</summary>
        public const string SAY_DONE = "Nhiệm vụ hoàn thành!";

        /// <summary>
        /// Bốn NPC ở Đại Lý phủ [Đ] (chỗ đứng ở server: Thất Lạc Nhai 6300, yp/vn/server_start.lua, autoexec.lua). Model theo NpcResType của mẫu
        /// server (npcs.txt): Đạp Vân 素还真 (passby 015b), Lâm Gia Thành 赵佶 (passby 014a); Thiên Khải 天王副帮主 (lưới passby 023a, texture 023b)
        /// chưa nhập nên dùng 天王帮主 cùng lưới, texture 023a [Đ]; Trư Tiểu Bạch 小白公猪 (enemy 222) chưa nhập nên tạm dùng heo rừng
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC_TK, Name = "Thiên Khải-Tiêu Đầu", Role = ROLE, Map = NPC_MAP, X = 138.5, Y = 97.5, Look = new Look { Body = "human", Model = "jx2:passby_023_023a_023a:60", Scale = 1 }, Hint = "Danh vọng Thiên Hành Tiêu Cục" }, // 天启
            new NpcDef { Id = NPC_DV, Name = "Đạp vân-Lục Phiến Môn", Role = ROLE, Map = NPC_MAP, X = 142.5, Y = 97.5, Look = new Look { Body = "human", Model = "jx2:passby_015_015_015b:60", Scale = 1 }, Hint = "Danh vọng Lục Phiến Môn" }, // 踏云
            new NpcDef { Id = NPC_LGT, Name = "Lâm Gia Thành-người giàu", Role = ROLE, Map = NPC_MAP, X = 146.5, Y = 97.5, Look = new Look { Body = "human", Model = "jx2:passby_014_014_014a:60", Scale = 1 }, Hint = "Danh vọng Tụ Bảo Trai" }, // 林嘉诚
            new NpcDef { Id = NPC_TTB, Name = "Trư Tiểu Bạch", Role = null, Map = NPC_MAP, X = 148.5, Y = 99.5, Look = new Look { Body = "beast", Model = "jx2:enemy_075_075_075a:70", Scale = 0.7 } }, // 小白公猪
        };
        /// <summary>NPC của tính năng này (việc sư môn không chọn làm người nhận thư, để chuỗi ngẫu nhiên của sim không đổi)</summary>
        public static bool IsNpc(string id) => id == NPC_TK || id == NPC_DV || id == NPC_LGT || id == NPC_TTB;

        /* ---------- Nhiệm vụ ---------- */

        /// <summary>Võ Lâm Minh trưởng lão Bách Hiểu Sinh (Trưởng lão Bách Hiểu Sinh của gtask), đứng ở Đại Lý phủ</summary>
        static string BHS => VanSuc.GUIDE_NPC;
        /// <summary>Tiêu sư ở Biện Kinh, Hàng xóm Hàn Trí Nhượng (Biện Kinh), Đại Chí Cường (Tuyền Châu), Chu Uất Ly (Thành Đô)</summary>
        const string TIEU_SU = "jx200_45", HAN_TRI_NHUONG = "jx200_44", DAI_CHI_CUONG = "jx100_29", CHU_UAT_LY = "jx300_38";
        /// <summary>Map: Thất Lạc Nhai, Thiên Âm Thánh Địa, Hưng Khánh, Quỳnh Kết, Thiên Long Tự, Bộ lạc Vương Kỳ</summary>
        const string TLN = "jx6300", TATD = "jx6400", HK = "jx6200", QK = "jx6100", TLT = "jx6000", VK = "jx600";
        /// <summary>
        /// Khuôn thủ lĩnh hiện ra ở Thiên Âm Thánh Địa (Thiên Âm ác Đồ, Khâm Phạm Triều Đình, Kiều Dương; server: mẫu TXBJ_TYET, LSM_CTQF, LSM_QY,
        /// kiểu hiển thị 杀手10, 800.000 sinh lực) [Đ]: Thiên Âm Thích Khách, quái game mang đúng model của 杀手10 (enemy 024b)
        /// </summary>
        public const string ELITE_MOB = "jxm_2261";
        public const string NAME_TIEU_KY = "Thiên Âm ác Đồ", NAME_KHAM_PHAM = "Khâm Phạm Triều Đình", NAME_KIEU_DUONG = "Kiều Dương";

        static QuestStep Talk(string npc, string say = null) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Kill(string map, string mob, double need) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need };
        /// <summary>Thu vật trên map (Phong Tín Tử, Biện Lôi): vật điều tra quanh cổng vào [Đ]</summary>
        static QuestStep Pick(string map, string obj, double need) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Need = need };
        /// <summary>Giao gói hàng cho người ở map không có NPC của game: tới chỗ người đó [Đ]</summary>
        static QuestStep Reach(string map, string who) => new QuestStep { Kind = "reach", Map = map, Obj = who, Need = 1 };
        /// <summary>Thủ lĩnh hiện ra khi tới gần chỗ của bước ở map không có bãi quái [Đ]</summary>
        static QuestStep Elite(string map, string name) => new QuestStep { Kind = "elite", Map = map, Mob = ELITE_MOB, Obj = name, Need = 1 };

        static readonly List<DvQuest> META_LIST = new List<DvQuest>();
        static QuestDef Q(int gtask, int f, string kind, string name, string giver, string to, string text, string done, List<QuestStep> steps, double jx2Xp = 0, bool opens = false)
        {
            string id = "dv" + gtask;
            META_LIST.Add(new DvQuest { Id = id, Faction = f, Gtask = gtask, Kind = kind, Jx2Xp = jx2Xp, Opens = opens });
            string after = kind == K_INTRO && gtask != 344 && gtask != 349 && gtask != 353 ? "dv" + (gtask - 1) : null;
            return new QuestDef { Id = id, Line = LINE, Arc = "Danh vọng " + FACTIONS[f].Name, Name = name, Giver = giver, To = to, Lvl = LVL, Text = text, Done = done, Steps = steps, After = after };
        }
        /// <summary>Kinh nghiệm JX2 của mỗi việc dẫn nhập (gtask_prize 30531), quy theo cấp bằng WorldBoss.Xp</summary>
        public const double INTRO_XP = 100000;
        static List<QuestStep> None() => new List<QuestStep>();
        /// <summary>Ba bước Dạ yến (gtask_condition 30420–30422): Dây Bầu, Quả Vải, Thịt Lạp theo thứ tự Biện Kinh, Tuyền Châu, Thành Đô [Đ]</summary>
        static List<QuestStep> DaYen() => new List<QuestStep> { Talk(HAN_TRI_NHUONG), Talk(DAI_CHI_CUONG), Talk(CHU_UAT_LY) };

        /// <summary>26 nhiệm vụ (gtask 344–369), lời giao, lời trả theo gtask_dialog.txt; &lt;sex&gt; của server ghi "đại hiệp" [Đ]</summary>
        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Thiên Hành Tiêu Cục ----------
            Q(344, 0, K_INTRO, "Mới đến", NPC_TK, null,
                "Ta thân là tổng tiêu đầu của Thiên Hành Tiêu Cục, muốn đạt đến trình độ cao hơn thì rất khó khăn, nay đến đây hy vọng mở rộng thị trường mới, cho dù sau này không thể ngồi vững chức long đầu tiêu cục cũng có chỗ đứng ở thế lực ba phe, vị đại hiệp này đồng ý giúp ta một tay không?",
                "Ta đồng ý giúp đỡ tiêu đầu hoàn thành nguyện vọng!", None(), INTRO_XP),
            Q(345, 0, K_INTRO, "Đại diện tứ phương", NPC_TK, BHS,
                "Tiêu cục thề \"uy tín thiên hạ, giao hàng đúng ngày\", cần phải có mối quan hệ tốt với các bên, mời đại hiệp đến Võ Lâm Minh thông báo tin tiêu cục sẽ lập phân cục ở Thất Lạc Nhai cho Bách Hiểu Sinh trưởng lão biết.",
                "Tốt lắm, ta sẽ thông báo tin tốt này cho thế lực ba phe, đại hiệp vất vả rồi.", None(), INTRO_XP),
            Q(346, 0, K_INTRO, "Hồi báo tiêu đầu", BHS, NPC_TK,
                "Ta hiểu rồi, ta sẽ chuyển lời cho tín sứ ba nước. Ngươi hãy về phục mệnh đi.",
                "Vất vả cho ngươi rồi!", None(), INTRO_XP),
            Q(347, 0, K_INTRO, "Giở thủ đoạn", NPC_TK, null,
                "Quà mang đến rồi, tiếp theo đến lượt tiêu cục của ta ra tay rồi! Nghe nói Thiên Âm Thánh Địa có một số kẻ cướp đang âm mưu cướp xe tiêu của ta, nhờ đại hiệp trừng trị một phen.",
                "Tốt lắm, đại hiệp thật tài giỏi.", new List<QuestStep> { Elite(TATD, NAME_TIEU_KY) }, INTRO_XP),
            Q(348, 0, K_INTRO, "Chỗ đứng", NPC_TK, null,
                "Ha ha, đại hiệp quả không phụ lòng của ta, thể hiện Thiên Hành Tiêu Cục văn võ song toàn, làm rất tốt. Ta sẽ cho đại hiệp mở danh vọng Thiên Hành Tiêu Cục.",
                "Đa tạ tổng tiêu đầu, ta sẽ cố gắng hết sức!", None(), 0, true),
            Q(358, 0, K_DAY, "Tìm tiêu kỳ bị mất", NPC_TK, null, "Đến Thất Lạc Nhai tiêu diệt 20 Lưu Vong ác Đồ.", SAY_DONE,
                new List<QuestStep> { Kill(TLN, "jxm_2506", 20) }),
            Q(359, 0, K_DAY, "Báo bình an", NPC_TK, null, "Đối thoại với Biện Kinh Tiêu Sư.", SAY_DONE,
                new List<QuestStep> { Talk(TIEU_SU, "Tốt, vất vả rồi!") }),
            Q(360, 0, K_DAY, "Thiên Hành Tiêu Cục-Uy tín", NPC_TK, null,
                "Mang gói hàng đến Thiên Âm Thánh Địa giao cho Đồng Mã Quán, Quách Tĩnh An và Viên Thông Đại Sư.", SAY_DONE,
                new List<QuestStep> { Reach(TATD, "Đồng Mã Quán"), Reach(TATD, "Quách Tĩnh An"), Reach(TATD, "Viên Thông Đại Sư") }),
            Q(361, 0, K_WEEK, "Thiên Hành Tiêu Cục-Đúng hẹn", NPC_TK, null, "Mang gói hàng đến Bộ Lạc Vương Kỳ giao cho Tiêu Thiên Hựu.", SAY_DONE,
                new List<QuestStep> { Reach(VK, "Tiêu Thiên Hựu") }),
            // ---------- Lục Phiến Môn ----------
            Q(349, 1, K_INTRO, "Thám thính", NPC_DV, BHS,
                "Phụng lệnh của Ngự Sử đến Thất Lạc Nhai truy bắt khâm phạm bỏ trốn, không ngờ lúc chúng tôi đến thì hắn đã bỏ trốn rồi, nhờ đại hiệp giúp đỡ đi thăm dò.",
                "Nghe nói Đạp Vân khinh công vô song, đi lại như gió, khâm phạm này thoát được từ tay của người đó thì chắc là do Thiên Âm Giáo nhúng tay vào.", None(), INTRO_XP),
            Q(350, 1, K_INTRO, "Hồi báo", BHS, NPC_DV,
                "Ta nghe nói khâm phạm chạy trốn đến Thất Lạc Nhai, mời đại hiệp đi bắt 20 Thần Đàn Hộ Pháp tra khảo thử rồi quay về phục mệnh.",
                "Sứ giả Đạp Vân, ta đã hoàn thành nhiệm vụ rồi.", new List<QuestStep> { Kill(TLN, "jxm_2505", 20) }, INTRO_XP),
            Q(351, 1, K_INTRO, "Bắt giữ", NPC_DV, null,
                "Cuối cùng đã thăm dò được tin tức của khâm phạm, nhờ đại hiệp đến Thiên Âm Thánh Địa-Hồ Tâm Đảo dụ khâm phạm xuất hiện rồi bắt hắn quy án.",
                "Sứ giả Đạp Vân, ta đã bắt khâm phạm về rồi.", new List<QuestStep> { Elite(TATD, NAME_KHAM_PHAM) }, INTRO_XP),
            Q(352, 1, K_INTRO, "Tiếp tục", NPC_DV, null,
                "Cám ơn đại hiệp đã giúp ta bắt khâm phạm, nhưng ta còn phải ở lại đây một thời gian, nếu đại hiệp có thời gian thì đồng ý giúp đỡ chúng ta không?",
                "Ta sẽ cố gắng hết sức!", None(), 0, true),
            Q(362, 1, K_DAY, "Tiêu diệt tận gốc (Hưng Khánh)", NPC_DV, null, "Đến Hưng Khánh tiêu diệt 20 Tinh Đàn Thuật Sĩ.", SAY_DONE,
                new List<QuestStep> { Kill(HK, "jxm_2442", 20) }),
            Q(363, 1, K_DAY, "Tiêu diệt tận gốc (Quỳnh Kết)", NPC_DV, null, "Đến Quỳnh Kết tiêu diệt 20 Nguyệt Đàn Thuật Sĩ.", SAY_DONE,
                new List<QuestStep> { Kill(QK, "jxm_2437", 20) }),
            Q(364, 1, K_DAY, "Tiêu diệt tận gốc (Thiên Long Tự)", NPC_DV, null, "Đến Thiên Long Tự tiêu diệt 20 Bạch Linh Tự Tăng Nhân.", SAY_DONE,
                new List<QuestStep> { Kill(TLT, "jxm_2449", 20) }),
            Q(365, 1, K_WEEK, "Thiên lý truy hung", NPC_DV, null, "Tiêu diệt \"Kiều Dương\".", SAY_DONE,
                new List<QuestStep> { Elite(TATD, NAME_KIEU_DUONG) }),
            // ---------- Tụ Bảo Trai ----------
            Q(353, 2, K_INTRO, "Thiên lý tầm phương", NPC_LGT, null,
                "Ta muốn khiến cho Tiền phu nhân nở một nụ cười, nghe nói ở Thất Lạc Nhai có một loại hoa lạ, tiếc là đường đi hiểm trở và nhiều kẻ cướp, đại hiệp đồng ý hái giúp ta một đóa hoa không?",
                "Ta mang hoa lạ đến đây.", new List<QuestStep> { Pick(TLN, "Phong Tín Tử nở rộ", 1) }, INTRO_XP),
            Q(354, 2, K_INTRO, "Yêu thương", NPC_LGT, NPC_TTB,
                "Yêu ai yêu cả đường đi, chỉ cần ta nuôi béo Trư Tiểu Bạch của Tiền phu nhân, chắc là sẽ được mỹ nhân hồi đáp?",
                "Ôi (Hình như ăn no quá rồi)", new List<QuestStep> { Pick(TATD, "Biện Lôi", 10) }, INTRO_XP),
            Q(355, 2, K_INTRO, "Phục mệnh", NPC_TTB, NPC_LGT, "Ôi",
                "Tôi đã thu tập Biện Lôi tươi nhất và cho Trư Tiểu Bạch ăn rồi, nó rất thích.", None(), INTRO_XP),
            Q(356, 2, K_INTRO, "Dạ yến", NPC_LGT, null,
                "Tôi muốn mời Tiền phu nhân ăn yến tiệc nhưng lương sản của Thất Lạc Nhai không đủ, đại hiệp có thể tìm cho tôi một số \"Thịt Lạp\" \"Dây Bầu\" \"Quả Vải\" được không, có những tài liệu này, tôi có thể mệnh đầu bếp nấu ra món ăn ngon, chắc chị ấy vui sẽ tươi cười.",
                "Đại hiệp giúp đỡ rất nhiều rồi!", DaYen(), INTRO_XP),
            Q(357, 2, K_INTRO, "Nước chảy đá mòn", NPC_LGT, null,
                "Ta sẽ tiếp tục kiên trì, sẽ có ngày khiến cho Tiền phu nhân cảm động, đại hiệp sẽ giúp ta chứ?",
                "Ta sẽ cố gắng hết sức!", None(), 0, true),
            Q(366, 2, K_DAY, "Mỗi ngày một đóa hoa", NPC_LGT, null, "Đến Thất Lạc Nhai thu thập 1 \"Phong Tín Tử nở rộ\".", SAY_DONE,
                new List<QuestStep> { Pick(TLN, "Phong Tín Tử nở rộ", 1) }),
            Q(367, 2, K_DAY, "Thức ăn của Trư Tiểu Bạch", NPC_LGT, null, "Đến Thiên Âm Thánh Địa thu thập 10 \"Biện Lôi\" cho Trư Tiểu Bạch ăn.", SAY_DONE,
                new List<QuestStep> { Pick(TATD, "Biện Lôi", 10) }),
            Q(368, 2, K_DAY, "Dạ yến phong phú", NPC_LGT, null,
                "Đến Biện Kinh đối thoại với hàng xóm Hàn Trí Nhượng nhận Dây Bầu, đến Tuyền Châu đối thoại với Đại Chí Cường nhận Quả Vải, đến Thành Đô đối thoại với Chu Uất Ly nhận Thịt Lạp.", SAY_DONE,
                DaYen()),
            Q(369, 2, K_WEEK, "Công tử nổi giận", NPC_LGT, null, "Đến Thất Lạc Nhai tiêu diệt 20 Nhật Đàn Hộ Pháp.", SAY_DONE,
                new List<QuestStep> { Kill(TLN, "jxm_2502", 20) }),
        };
        static readonly Dictionary<string, DvQuest> META = BuildMeta();
        static Dictionary<string, DvQuest> BuildMeta() { var r = new Dictionary<string, DvQuest>(); foreach (var m in META_LIST) r[m.Id] = m; return r; }
        /// <summary>Thông tin danh vọng của nhiệm vụ id; null khi không phải nhiệm vụ danh vọng</summary>
        public static DvQuest Meta(string id) => id != null && META.TryGetValue(id, out var m) ? m : null;
        public static bool Is(QuestDef q) => q != null && q.Line == LINE;
        /// <summary>Việc lặp (ngày, tuần) của phe f theo thứ tự server (ba việc ngày rồi việc tuần)</summary>
        public static List<QuestDef> Repeats(int f) => QUESTS.FindAll(q => Meta(q.Id).Faction == f && Meta(q.Id).Repeat);
        /// <summary>Chuỗi dẫn nhập của phe f theo thứ tự</summary>
        public static List<QuestDef> Intro(int f) => QUESTS.FindAll(q => Meta(q.Id).Faction == f && !Meta(q.Id).Repeat);

        /* ---------- Vật phẩm danh vọng ---------- */

        /// <summary>Phe và số danh vọng của vật phẩm id (pop_ex.lua pop_use_item_do); (-1, 0) khi không phải</summary>
        public static (int Faction, double Gain) ItemGain(string id)
        {
            for (int i = 0; i < FACTIONS.Length; i++) { if (FACTIONS[i].ItemBig == id) return (i, ITEM_BIG); if (FACTIONS[i].ItemSmall == id) return (i, ITEM_SMALL); }
            return (-1, 0);
        }
        public static readonly string[] GOODS = { LENH_KY, LENH_BAI, TIN_VAT, DON_KIEM, MAT_THU, HANG_HOA };
        public static bool IsGoods(string id) => id != null && Array.IndexOf(GOODS, id) >= 0;
        /// <summary>
        /// Vật phẩm +10 ở Túi cao thủ Boss sư môn [Đ] như Vé Tiếu Y Vàng: "Sư môn phong thưởng bảo rương" của Đại Hội Tỷ Võ (item_box.lua
        /// tFactionBox_Free) cho mỗi loại 3 cái với trọng số 400 so với Vé Tiếu Y Bạc 1000, nên mỗi loại có xác suất Bạc × 400/1000
        /// </summary>
        public static readonly double BSM_P = ThoiTrang.VE_BSM.Bac * 400 / 1000;
        public const double BSM_N = 3;
        /// <summary>Tên, lời dẫn (other.txt), icon client (atlas goods-icons ô 125–129, Tools/Jx2Gen/gen_goods.py; Tín Vật Tụ Bảo Trai cùng tranh 黄金虎纹收集卡 với Hoàng Kim Đại Ngân Phiếu ô 70)</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [LENH_KY] = new GoodsLook { Name = "Lệnh Kỳ Tiêu Cục", Kind = "Thần bí", Desc = "Sử dụng tăng 100 điểm danh vọng Thiên Hành Tiêu Cục (cần phải mở danh vọng tương ứng mới được dùng).", Art = "jx2goods:125", Quality = 3 },
            [LENH_BAI] = new GoodsLook { Name = "Lệnh Bài Lục Phiến Môn", Kind = "Thần bí", Desc = "Sử dụng tăng 100 điểm danh vọng Lục Phiến Môn (cần phải mở danh vọng tương ứng mới được dùng).", Art = "jx2goods:126", Quality = 3 },
            [TIN_VAT] = new GoodsLook { Name = "Tín Vật Tụ Bảo Trai", Kind = "Thần bí", Desc = "Sử dụng tăng 100 điểm danh vọng Tụ Bảo Trai (cần phải mở danh vọng tương ứng mới được dùng).", Art = "jx2goods:70", Quality = 3 },
            [DON_KIEM] = new GoodsLook { Name = "Độn Kiếm Tiêu Sư", Kind = "Thần bí", Desc = "Sử dụng tăng 10 điểm danh vọng Thiên Hành Tiêu Cục (cần phải mở danh vọng tương ứng mới được dùng).", Art = "jx2goods:127", Quality = 2 },
            [MAT_THU] = new GoodsLook { Name = "Mật Thư Lục Phiến Môn", Kind = "Thần bí", Desc = "Sử dụng tăng 10 điểm danh vọng Lục Phiến Môn (cần phải mở danh vọng tương ứng mới được dùng).", Art = "jx2goods:128", Quality = 2 },
            [HANG_HOA] = new GoodsLook { Name = "Hàng hóa bị mất", Kind = "Thần bí", Desc = "Sử dụng tăng 10 điểm danh vọng Tụ Bảo Trai (cần phải mở danh vọng tương ứng mới được dùng).", Art = "jx2goods:129", Quality = 2 },
        };
        /// <summary>Dòng công dụng ở thẻ món hàng</summary>
        public static string UseLine(string id)
        {
            var (f, n) = ItemGain(id); if (f < 0) return null;
            return "Dùng: cộng " + Js.Num(n) + " danh vọng " + FACTIONS[f].Name + " (phải mở danh vọng này trước).";
        }
    }
}
