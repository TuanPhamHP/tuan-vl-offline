// Chuỗi nhiệm vụ JX2 của Hạ Hầu Cầm ở Dương Châu (nhiem-vu-jx2.md mục 10, chủ dự án giao 28/12/2026). Theo server JX2 offline: lời giao, bước,
// thưởng ở script/task/world/lizhi_扬州 (task_main.lua bước 6 tới 29 của biến TASK_FIVE 119; task_two_main.lua, task_three_main.lua,
// task_four_main.lua là ba nhánh TASK_YZ_TWO 147, TASK_YZ_THREE 148, TASK_YZ_FOUR 149), lizhi_长歌门/talk_夏侯琴.lua (mật hàm Chương Vĩ Cương,
// báo tin ba người của Trường Ca Môn), NPC ở script/江南区/{扬州,龙泉村,清溪洞,武夷山,泉州府北,两水洞二层,东海海滨一}/npc/ và
// script/中原二区/唐门/npc/唐春.lua; quái của bước ở settings/trigger/kill.txt dòng 533 tới 545; chỗ đứng NPC theo settings/task/task_info.txt
// dòng 206 tới 253, settings/abluemoon_npcpos_sect.txt và CreateNpc của script/global/autoexec.lua (AddNpcYz).
// Mỗi lần server gọi GivePlayerAward là một lần trả việc ở đây: kinh nghiệm = Exp_Award_List × 2 cộng world_task_exp.ini [yangzhou_xiahouqin];
// danh vọng = Reputation_Award_List × 4, cố định (QuestDef.FameFix, không qua Points.SplitQuestFame); tiền 0 vì GivePlayerAward của server tắt
// Earn. QuestsJx2 nối QUESTS, NPCS vào cuối danh sách của nó. Chỉ dữ liệu; KHÔNG tham chiếu Quests, World hay danh sách của QuestsJx2 trong
// phần khởi tạo (chỉ dùng hằng chuỗi).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2HaHauCam
    {
        /// <summary>Tên chuỗi theo nhãn "Nh.vụ Hạ Hầu Cầm" của task_info.txt (từ bước 6 của biến 119); mật hàm và báo tin Trường Ca Môn mang nhãn
        /// "Nh.vụ Vương Nghiệp Vĩ" nên ở chuỗi Ba bức thư (QuestsJx2.ARC1)</summary>
        public const string ARC = "Hạ Hầu Cầm";
        /// <summary>Việc đầu: báo tin ba người của Trường Ca Môn, nối sau k5 (thử thách hồ ly, server task_four_03 đặt TASK_FIVE = 1)</summary>
        public const string FIRST = "hh1", AFTER = "k5";
        /// <summary>Danh vọng cả chuỗi theo server (41 lần GivePlayerAward, hai lần đầu của nhánh bốn gộp một lần trả), chưa tính 10 điểm khi
        /// nói thật với Viễn Tinh (ModifyReputation(10, 0) ở four_05_02)</summary>
        public const double FAME_TOTAL = 620, FAME_TRUE = 10;

        // NPC có sẵn: Hạ Hầu Cầm, Hạ Hầu Liên, Lý Tiến Dũng, Trương Bá Hán, Thu Dung, Lưu Huyền Thanh (Dương Châu, bảng tìm đường của client),
        // Chung Phóng (Tuyền Châu), Triệu Diên Niên (Biện Kinh); Công Tôn Thư, Gia Cát Kỳ (NPC dựng thêm của hai chuỗi trước)
        public const string HHC = "jx150_22";
        const string LIEN = "jx150_27", LTD = "jx150_21", TBH = "jx150_23", THU_DUNG = "jx150_24", LHT = "jx150_28", CHUNG = "jx100_38", TRIEU = "jx200_27",
            CTT = QuestsJx2KiemMon.CTT, GIA_CAT = QuestsJx2PhamTrongYem.GIA_CAT;
        /// <summary>
        /// NPC dựng thêm (NPCS bên dưới): Trần Mẫn, Mãnh Nham, Phùng Đồng Nhi, Tưởng Duy ở Dương Châu; Hướng Ty Thanh ở Long Tuyền Thôn, Đường Ninh
        /// ở Vũ Di sơn, Đường Xuân ở Đường Môn, Viễn Tinh ở Bắc Tuyền Châu
        /// </summary>
        public const string TRAN_MAN = "jx150_tranman", MANH_NHAM = "jx150_manhnham", PHUNG = "jx150_phungdongnhi", TUONG_DUY = "jx150_tuongduy",
            HUONG = "jx106_huongtythanh", DUONG_NINH = "jx107_duongninh", DUONG_XUAN = "jx305_duongxuan", VIEN_TINH = "jx108_vientinh";
        /// <summary>Hai lựa chọn ở bước cuối của nhánh bốn (four_05_01 của server): nói thật (cộng 10 danh vọng) hay gạt Viễn Tinh</summary>
        public const string OPT_THAT = "hh39_that", OPT_GAT = "hh39_gat";

        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Thủ lĩnh hiện ra quanh bãi near; khuôn mob không có bãi trên map thì cấp theo nhân vật (Game.CallElite)</summary>
        static QuestStep Boss(string map, string mob, string name, string near, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = near, Need = 1, Say = say };
        /// <summary>Điều tra, đào, lấy vật đặt quanh bãi near: đứng sát là xong</summary>
        static QuestStep Look(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        static QuestStep Give(string npc, string item, double need, string say = null) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say };
        /// <summary>
        /// Một lần trả việc ứng với một lần GivePlayerAward của server: xp, fame đúng số server; lvl là cấp bảng thưởng của lần đó (Level_N);
        /// itemQ khi server tặng trang bị
        /// </summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double lvl, double xp, double fame, string text, string done, List<QuestStep> steps, double? itemQ = null, string arc = ARC) =>
            new QuestDef { Id = id, Line = "arc", Arc = arc, After = after, Name = name, Giver = giver, To = to, Lvl = lvl, Xp = xp, Gold = 0, FameFix = fame, Text = text, Done = done, Steps = steps, ItemQ = itemQ };

        // Quái của bước (Jx2Npcs): Thiếu Lâm jx204 Hổ jxm_28 (server: hổ dữ ở Thiếu Lâm, Linh Bảo sơn); Long Tuyền Thôn jx106 Thảo Khấu jxm_56; Vân
        // Mộng Trạch jx151 Cóc jxm_32 (毒蟾蜍, server Cóc độc), Bò cạp jxm_24 (天蝎); Thanh Khê động jx111 Thiên Âm Võ Sĩ jxm_707; Vũ Di sơn jx107
        // Thương Viên jxm_346, Ngân Hồ jxm_18; Lưỡng Thủy động 1 jx112 Thương Cuồng jxm_130 (枪神, server Thương Thần); Lưỡng Thủy động 2 jx113 Xi Hỏa
        // giáo đồ jxm_711, khuôn Hỏa kỳ lân jxm_170; Giang Tân Thôn jx306 Âm Hồn jxm_180; Hạnh Hoa thôn jx202 Ong vàng jxm_15; Thất Tinh động 2
        // jx325 Nữ kiếm hào jxm_338; Đông Hải Hải Tân 1 jx103 Ngư Quái jxm_173 (东海水族), jxm_174 (东海水族士兵)
        const string THIEU_LAM = "jx204", LONG_TUYEN = "jx106", VAN_MONG = "jx151", THANH_KHE = "jx111", VU_DI = "jx107", LUONG_THUY1 = "jx112",
            LUONG_THUY2 = "jx113", GIANG_TAN = "jx306", HANH_HOA = "jx202", THAT_TINH2 = "jx325", DONG_HAI = "jx103";

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Phần của chuỗi Vương Nghiệp Vĩ (nhãn "Nh.vụ Vương Nghiệp Vĩ" ở task_info.txt dòng 40 tới 46) ----------
            // TASK_THREE (117): mật hàm trong người Chương Vĩ Cương tới tay Hạ Hầu Cầm (task_four_00 của 夏侯琴.lua: Level_18 hard)
            Q("v6", "v5", CHUNG, HHC, "Mật hàm của Chương Vĩ Cương", 18, 1666, 20,
                "[Trong người Chương Vĩ Cương có một bức mật hàm: chuyến hàng đã được chuyển đi nơi khác, Hạ Hầu Cầm ở Dương Châu là người liên lạc với Trường Ca Môn, cần phải trừ khử.] Thiếu hiệp mau tới Dương Châu báo cho Hạ Hầu Cầm biết.",
                "Ta ngày ngày ngồi gảy đàn, nào phải nữ hiệp gì đâu? [Xem mật hàm; theo thiếu hiệp, chuyến hàng đó có liên quan đến mảnh Sơn Hà Xã Tắc] Có chuyện đại sự thật rồi, đa tạ thiếu hiệp đã thông báo. Đây chút tạ lễ, xin nhận lấy!",
                new List<QuestStep>(), null, QuestsJx2.ARC1),
            // TASK_FIVE (119) bước 1 tới 5: thư cho ba người liên lạc của Trường Ca Môn, về Hạ Hầu Cầm (Level_18 hard, mũ Level_21)
            Q("hh1", AFTER, HHC, null, "Liên lạc Trường Ca Môn", 18, 1666, 20,
                "Mảnh Sơn Hà Xã Tắc gần Giang Nam có khả năng rơi vào tay bọn Xi Hỏa giáo, thân phận của ta cũng đã bại lộ. Hy vọng thiếu hiệp có thể giúp ta thông báo cho những người liên lạc khác trong Trường Ca Môn: Công Tôn Thư ở Tương Dương, Triệu Diên Niên ở Biện Kinh, Gia Cát Kỳ ở cổng Giang Tân Thôn.",
                "Đa tạ thiếu hiệp, đây là chút quà mọn, xin nhận lấy!", new List<QuestStep>
            {
                Talk(CTT, "[Thiếu hiệp đưa thư của Hạ Hầu Cầm: mảnh Sơn Hà Xã Tắc có khả năng rơi vào tay Xi Hỏa giáo] Đa tạ tiểu huynh đệ!"),
                Talk(TRIEU, "[Thiếu hiệp đưa thư của Hạ Hầu Cầm: mảnh Sơn Hà Xã Tắc có khả năng rơi vào tay Xi Hỏa giáo, thân phận của cô ấy đã bị bại lộ] Đa tạ ngươi!"),
                Talk(GIA_CAT, "[Thiếu hiệp đưa thư của Hạ Hầu Cầm: mảnh Sơn Hà Xã Tắc có khả năng rơi vào tay Xi Hỏa giáo] Đa tạ anh hùng!"),
            }, 1, QuestsJx2.ARC1),

            // ---------- Bệnh lạ của Liên Nhi (怜儿的奇症, TASK_FIVE bước 6 tới 12) ----------
            // Bước 6, 7: hỏi đại phu Trần Mẫn (task_07_01 ở Trần Mẫn: Level_20 easy)
            Q("hh2", FIRST, HHC, TRAN_MAN, "Bệnh lạ của Hạ Hầu Liên", 20, 10802, 4,
                "Người thân gửi ta nuôi giùm hai đứa con, đứa lớn tên Hạ Hầu Anh, đứa nhỏ tên Hạ Hầu Liên. Hiện em gái đang mắc chứng bệnh lạ. Đại phu Trần Mẫn bảo cần một số dược liệu, ngươi đến hỏi giúp ta được không?",
                "[Hỏi bệnh tình của Hạ Hầu Liên cần tìm dược liệu gì] Đứa bé đó hình như trúng độc, ta đang theo dõi bệnh tình. Ngươi giúp ta tìm 1 Hoàng hổ linh cốt về đây!",
                new List<QuestStep>()),
            // Bước 8, 9: Hoàng hổ linh cốt rơi 5% từ hổ (kill.txt 533, LaoHu_Killed); task_09_01: Level_20 easy
            Q("hh3", "hh2", TRAN_MAN, null, "Hoàng hổ linh cốt", 20, 10802, 4,
                "Chỉ có Hoàng hổ linh cốt mới làm giảm bệnh tình đứa bé. Hổ dữ ở Thiếu Lâm có loại xương này.",
                "Đúng là thứ này rồi! [Trần Mẫn bào chế Hổ cốt linh phấn] Ngươi mau đem Hổ cốt linh phấn cho Hạ Hầu Liên.", new List<QuestStep>
            {
                Collect(THIEU_LAM, "jxm_28", "Hoàng hổ linh cốt", 1, 0.05, "Lấy được Hoàng hổ linh cốt, mau mang về cho đại phu Trần Mẫn."),
            }),
            // Bước 10: Hổ cốt linh phấn cho Hạ Hầu Liên (task_10_01: Level_20 easy)
            Q("hh4", "hh3", TRAN_MAN, LIEN, "Hổ cốt linh phấn", 20, 10802, 4,
                "Ngươi mau đem Hổ cốt linh phấn cho Hạ Hầu Liên, khuyên con bé uống.",
                "Mẹ có bảo không được tùy tiện lấy đồ của người khác. [Nghe nói thuốc do thím Hạ Hầu Cầm bảo mang tới, Hạ Hầu Liên uống thuốc] Đa tạ!",
                new List<QuestStep>()),
            // Bước 11: về báo Hạ Hầu Cầm (task_11_01: Level_20 hard)
            Q("hh5", "hh4", LIEN, HHC, "Về gặp Hạ Hầu Cầm", 20, 12576, 20,
                "[Hạ Hầu Liên đã uống thuốc, sẽ mau chóng bình phục. Về báo cho Hạ Hầu Cầm.]",
                "[Thuốc đã đưa cho Hạ Hầu Liên, nhưng đại phu có nói cần phải theo dõi bệnh tình] Vậy ta yên tâm rồi! Chút quà xin nhận lấy!",
                new List<QuestStep>()),

            // ---------- Giá binh khí tăng vọt (价格高涨的武器, bước 12 tới 14) ----------
            // Bước 12, 13: hỏi thợ rèn Mãnh Nham (task_13_01: Level_25 easy)
            Q("hh6", "hh5", HHC, MANH_NHAM, "Giá binh khí tăng vọt", 25, 17999, 4,
                "Nghe nói giá cả và nguyên liệu làm vũ khí ở Giang Nam đột nhiên tăng cao, thợ rèn Mãnh Nham bị ép làm một số binh khí, ngươi đến đó điều tra xem!",
                "Do một số địa phương thu mua tất cả binh khí, dẫn đến khoáng thạch cũng tăng giá, người có tiền chưa chắc mua được. Mới đây có bà lão dùng dao ép ta làm một số binh khí. [Hỏi người ép là ai] Đợi ngươi tìm đủ nguyên liệu về ta sẽ nói sau.",
                new List<QuestStep>()),
            // Bước 14: 20 Sinh Thiết rơi 33,3% từ Thảo Khấu ở Long Tuyền Thôn (kill.txt 534); task_14_01: Level_25 hard, trang sức Level_25
            Q("hh7", "hh6", MANH_NHAM, null, "Sinh Thiết ở Long Tuyền Thôn", 25, 21199, 20,
                "Nghe nói thương nhân ở Dương Châu lúc vận chuyển Sinh Thiết ngang qua Long Tuyền Thôn bị Thảo Khấu cướp mất, ngươi mau đến đó đoạt 20 miếng về!",
                "Có nguyên liệu rồi ta bắt tay làm binh khí đây! Người ép ta tên Hướng Ty Thanh, hắn đang ở Long Tuyền Thôn!", new List<QuestStep>
            {
                Collect(LONG_TUYEN, "jxm_56", "Sinh Thiết", 20, 0.333, "Đoạt lại đủ 20 miếng Sinh Thiết từ tay Thảo Khấu."),
            }, 1),

            // ---------- Người đàn bà bí ẩn (神秘女人, bước 15 tới 20) ----------
            // Bước 15: Hướng Ty Thanh ở Long Tuyền Thôn (task_15_01: Level_30 easy)
            Q("hh8", "hh7", MANH_NHAM, HUONG, "Hướng Ty Thanh", 30, 26029, 4,
                "Người ép ta tên Hướng Ty Thanh, hắn đang ở Long Tuyền Thôn! [Đến Long Tuyền Thôn hỏi rõ Hướng Ty Thanh]",
                "[Hỏi vì sao thu mua lượng lớn binh khí] Ha! Ha! Lão nương đây chính là người Xi Hỏa giáo, ngươi hiểu rồi chứ! Ta có lòng tốt muốn cứu đứa bé gái, giờ ngươi nói vậy, ta không thèm quan tâm sự sống chết của nó nữa. [Nghe nhắc tới Hạ Hầu Liên, thiếu hiệp xin cô ta ra tay cứu] Ta cũng muốn cứu nhưng thiếu một số dược liệu tìm mãi không thấy!",
                new List<QuestStep>()),
            // Bước 16: 3 chén Thiềm Tô rơi 10% từ Cóc độc ở Vân Mộng Trạch (kill.txt 535); task_16_01: Level_30 hard
            Q("hh9", "hh8", HUONG, null, "Ba chén Thiềm Tô", 30, 31797, 20,
                "Có thể giúp ta đến Vân Mộng Trạch đánh Cóc độc lấy 3 chén Thiềm Tô về không?",
                "Tìm được rồi à? [Hướng Ty Thanh luyện Thiềm Tô thành Thiên Thiềm Hóa Độc cao] Hãy đưa Thiên Thiềm Hóa Độc cao cho đại phu Trần Mẫn kiểm nghiệm xem!", new List<QuestStep>
            {
                Collect(VAN_MONG, "jxm_32", "Thiềm Tô", 3, 0.1, "Lấy đủ 3 chén Thiềm Tô từ Cóc độc ở Vân Mộng Trạch."),
            }),
            // Bước 17: Trần Mẫn kiểm nghiệm thuốc (task_17_01: Level_30 easy)
            Q("hh10", "hh9", HUONG, TRAN_MAN, "Thiên Thiềm Hóa Độc cao", 30, 26029, 4,
                "Hãy đưa Thiên Thiềm Hóa Độc cao cho đại phu Trần Mẫn kiểm nghiệm xem!",
                "[Hỏi thuốc cao Thiên Thiềm Hóa Độc này cứu được Hạ Hầu Liên không] Ta chưa thấy qua loại thuốc này bao giờ nhưng để ta xem. [Trần Mẫn xem thuốc] Được rồi! Ngươi có thể mang số thuốc này đi tìm Hạ Hầu Cầm!",
                new List<QuestStep>()),
            // Bước 18: hỏi ý Hạ Hầu Cầm (task_18_01: Level_30 easy)
            Q("hh11", "hh10", TRAN_MAN, HHC, "Hỏi ý Hạ Hầu Cầm", 30, 26029, 4,
                "Thuốc không sao, nhưng phải hỏi ý kiến Hạ Hầu Cầm. Ngươi có thể mang số thuốc này đi tìm cô ấy!",
                "[Kể chuyện Hướng Ty Thanh tặng thuốc cứu Liên Nhi, Trần Mẫn đại phu đã kiểm chứng] Hướng Ty Thanh? Ta không biết người này, nhưng Trần Mẫn đại phu đã nói không sao thì cứ mang cho Liên Nhi.",
                new List<QuestStep>()),
            // Bước 19: thuốc cho Liên Nhi (task_19_01 ở Hạ Hầu Liên: Level_30 hard, vũ khí Level_28)
            Q("hh12", "hh11", HHC, LIEN, "Thuốc cho Liên Nhi", 30, 31797, 20,
                "Trần Mẫn đại phu đã nói không sao thì cứ mang Thiên Thiềm Hóa Độc cao cho Liên Nhi.",
                "[Thiếu hiệp: thuốc này có thể trị chứng đau bụng, mau dùng đi!] Ồ! Thuốc hay quá! Ta không sao rồi, đa tạ!",
                new List<QuestStep>(), 1),

            // ---------- Bảo vật thần bí của Lôi Thắng (救助雷胜, 神秘宝物, bước 20 tới 29) ----------
            // Bước 20: báo Hạ Hầu Cầm, nhận tin Lôi Thắng bị truy sát (task_20_01: Level_34 easy)
            Q("hh13", "hh12", LIEN, HHC, "Tin của Lôi Thắng", 34, 30614, 4,
                "[Hạ Hầu Liên uống thuốc xong bụng hết đau. Về báo cho Hạ Hầu Cầm yên tâm.]",
                "[Liên Nhi nói uống thuốc xong bụng hết đau rồi] Vậy ta yên tâm, đa tạ ngươi! Ta nhận được tin báo Lôi Thắng trong lúc đến Dương Châu bị kẻ địch truy sát, hiện đang ẩn nấp ở Thanh Khê động, ngươi giúp ta đến đó giải vây cho ông ta.",
                new List<QuestStep>()),
            // Bước 21, 22: thi thể Lôi Thắng ở Thanh Khê động (雷胜的尸体.lua: thêm Phi Bộc kim châm, Dữ thê thư); task_22_02: Level_34 easy
            Q("hh14", "hh13", HHC, null, "Giải vây Lôi Thắng", 34, 30614, 4,
                "Lôi Thắng, đầu mục Xi Hỏa giáo nương nhờ Trường Ca Môn, bị truy sát, hiện đang ẩn nấp trong Thanh Khê động ở Long Tuyền Thôn. Thiếu hiệp mau đến cứu ông ta!",
                "[Báo tin buồn: Lôi Thắng đã chết trong Thanh Khê động] Sao? Hắn chết rồi ư? Lôi Thắng đến Dương Châu lần này có mang theo vật phẩm quan trọng, ngươi thử kiểm tra trên thi thể hắn xem.", new List<QuestStep>
            {
                Look(THANH_KHE, "Thi thể của Lôi Thắng", 1, "jxm_707", "Lôi Thắng đã chết trong Thanh Khê động. Trên thi thể có một cây Phi Bộc kim châm và một bức thư chưa gửi. Về báo cho Hạ Hầu Cầm."),
            }),
            // Bước 23: lục soát thi thể lấy nửa tấm bản đồ (task_23_01: Level_34 easy)
            Q("hh15", "hh14", HHC, null, "Lục soát thi thể", 34, 30614, 4,
                "Lôi Thắng đến Dương Châu lần này có mang theo vật phẩm quan trọng, ngươi quay lại Thanh Khê động lục soát thi thể hắn xem.",
                "[Đưa nửa tấm bản đồ thần bí, kể chuyện trong động có nhiều người Khiết Đan] Sao? Thiên Âm giáo Khiết Đan cũng tham gia vụ này à? Ngươi mau quay lại Thanh Khê động đánh Thiên Âm võ sĩ đoạt nửa tấm bản đồ còn lại!", new List<QuestStep>
            {
                Look(THANH_KHE, "Thi thể của Lôi Thắng", 1, "jxm_707", "Tìm thấy nửa tấm bản đồ thần bí trên thi thể Lôi Thắng. Trong động còn nhiều người Khiết Đan, nửa tấm còn lại chắc trên người chúng."),
            }),
            // Bước 24: nửa tấm bản đồ còn lại rơi 5% từ Thiên Âm Võ Sĩ (kill.txt 537); task_24_01: Level_34 hard
            Q("hh16", "hh15", HHC, null, "Nửa tấm bản đồ còn lại", 34, 40223, 20,
                "Ngươi mau quay lại Thanh Khê động đánh Thiên Âm võ sĩ đoạt nửa tấm bản đồ còn lại!",
                "Cuối cùng đã tìm đủ tấm bản đồ. Hãy đến Tạp hóa mua Cuốc, mang theo Bản đồ thần bí tìm tấm bia ở Vũ Di sơn khai quật lên.", new List<QuestStep>
            {
                Collect(THANH_KHE, "jxm_707", "Nửa tấm bản đồ thần bí", 1, 0.05, "Đoạt lại nửa tấm bản đồ bên phải từ tay Thiên Âm võ sĩ."),
            }),
            // Bước 25, 26: đào dưới tấm bia ở miếu thờ trên Vũ Di sơn (task_smdt.lua); task_26_01: Level_34 easy
            Q("hh17", "hh16", HHC, null, "Bảo vật trên Vũ Di sơn", 34, 30614, 4,
                "Mang theo Bản đồ thần bí lên Vũ Di sơn, theo chỉ dẫn của bản đồ tìm tấm bia ở miếu thờ mà khai quật lên!",
                "[Đưa vật phẩm của Lôi Thắng mang theo] Đúng rồi! Ngươi mau mang đến cho Đường Ninh ở Vũ Di sơn.", new List<QuestStep>
            {
                Look(VU_DI, "Tấm bia trên Vũ Di sơn", 1, "jxm_346", "Theo chỉ dẫn của bản đồ, đào được bảo vật thần bí dưới tấm bia. Mang bảo vật về cho Hạ Hầu Cầm."),
            }),
            // Bước 27: bảo vật tới tay Đường Ninh (task_27_01 ở Đường Ninh: Level_34 easy)
            Q("hh18", "hh17", HHC, DUONG_NINH, "Gửi bảo vật cho Đường Ninh", 34, 30614, 4,
                "Ngươi mau mang bảo vật thần bí đến tận tay Đường Ninh ở Vũ Di sơn!",
                "[Hạ Hầu Cầm nhờ mang bảo vật đến cho đại nhân] Ngươi giúp ta chuyển lời với Hạ Hầu Cầm: đồ ta đã nhận được rồi, cứ yên tâm.",
                new List<QuestStep>()),
            // Bước 28: chuyển lời Hạ Hầu Cầm (task_28_01: Level_34 hard, vũ khí Level_34)
            Q("hh19", "hh18", DUONG_NINH, HHC, "Chuyển lời Đường Ninh", 34, 40218, 20,
                "Hãy quay về nhắn với Hạ Hầu Cầm yên tâm, đồ ta đã nhận được rồi!",
                "[Báo đã đem bảo vật thần bí cho Đường Ninh] Phiền thiếu hiệp quá! Hiện chưa có gì cần ngươi giúp, thiếu hiệp hãy đi tu luyện thêm!",
                new List<QuestStep>(), 1),

            // ---------- Nhánh một (TASK_YZ_ONE 146): Dữ thê thư tìm được trên thi thể Lôi Thắng (task_yqs.lua) ----------
            // Phùng Đồng Nhi (冯彤儿.lua task_01_01: Level_31 easy, mũ Level_31)
            Q("hh20", "hh14", HHC, PHUNG, "Thư gửi vợ của Lôi Thắng", 31, 35227, 4,
                "[Bức thư tìm được trên thi thể Lôi Thắng] Hình như đây là thư của Lôi Thắng viết cho người yêu nhưng sao anh ta không gửi đi, trong thư có nhắc đến người yêu của Lôi Thắng đang ở Dương Châu tên Phùng Đồng Nhi. Giúp anh ta hoàn thành tâm nguyện này đi!",
                "Ngươi cứ nói! Ta ít nhiều đã đoán được chuyện bất hạnh! [Nghe tin Lôi Thắng bị hãm hại trên đường đến Dương Châu, nhận bức thư] Ta và chàng sắp nên nghĩa phu thê... nào ngờ... Chàng từng là người của Xi Hỏa giáo, đã hãm hại nhiều người nên trong lòng không yên, đã quyết định rời khỏi giang hồ, cùng vợ con sống cuộc đời ẩn dật. Báo thù ư? Chàng cũng không sống lại được, lại gây thêm thù hận chất chồng! Thôi thì...",
                new List<QuestStep>(), 1),

            // ---------- Nhánh hai (TASK_YZ_TWO 147): Phi Bộc kim châm tìm được trên thi thể Lôi Thắng (task_fpjz.lua) ----------
            // Bước 1: hỏi Đường Xuân, Đường Môn Lão Lão (two task_01_01: Level_36 easy)
            Q("hh21", "hh14", HHC, DUONG_XUAN, "Phi Bộc kim châm", 36, 40221, 8,
                "[Cây kim tìm được trên thi thể Lôi Thắng] Phi Bộc kim châm hình như là hung khí giết chết Lôi Thắng. Ngươi thử đến Đường Môn tìm Đường Xuân hỏi xem!",
                "Ta với ngươi không quen biết, có chuyện gì không? [Nhờ Lão Lão điều tra hung thủ dùng Phi Bộc kim châm của Đường Môn] Một ngày ta còn đứng trong Đường Môn sẽ tuân thủ theo gia pháp, không cần thiếu hiệp ra tay.",
                new List<QuestStep>()),
            // Bước 2: 20 đuôi bò cạp rơi 33,3% ở Vân Mộng Trạch (kill.txt 536); task_02_01: Level_36 hard, áo Level_36, mở nhánh ba
            Q("hh22", "hh21", DUONG_XUAN, null, "Bò cạp vĩ châm", 36, 52373, 24,
                "Ta có thể giúp ngươi, nhưng trước tiên phải đến Vân Mộng Trạch lấy 20 cái đuôi bò cạp về đây!",
                "Đúng thứ này rồi! Ta sẽ giúp ngươi điều tra nhưng cần khoảng thời gian, lát quay lại đi!", new List<QuestStep>
            {
                Collect(VAN_MONG, "jxm_24", "Bò cạp vĩ châm", 20, 0.333, "Lấy đủ 20 Bò cạp vĩ châm ở Vân Mộng Trạch."),
            }, 1),

            // ---------- Nhánh ba (TASK_YZ_THREE 148): dị thú ở Vũ Di sơn, âm mưu ở Lưỡng Thủy động ----------
            // Bước 1, 2: tay nải của Trương Bá Hán (Túi tầm thường ở Vũ Di sơn, kill.txt 538); task_02_01: Level_45 hard
            Q("hh23", "hh22", TBH, null, "Tay nải của Trương Bá Hán", 45, 96473, 24,
                "Thật là xui xẻo! Mấy ngày trước con trai ta té bị thương ở chân, ta định lên Vũ Di sơn hái ít dược thảo về, kết quả bị đám vượn trắng, hồ ly tấn công. Ngươi giúp ta đến đó mang tay nải về được không?",
                "Đúng nó rồi! Đa tạ! Đa tạ! [Hỏi đám quái này ở đâu ra] Sao ta biết? Ngươi thử đến Dương Châu tìm Lý Tiến Dũng, được mệnh danh Thiết Chủy, may ra sẽ giúp được cho ngươi!", new List<QuestStep>
            {
                Look(VU_DI, "Tay nải của Trương Bá Hán", 1, "jxm_18", "Tìm thấy tay nải của Trương Bá Hán ở Vũ Di sơn."),
            }),
            // Bước 3: hỏi Lý Tiến Dũng (task_03_01: Level_45 easy)
            Q("hh24", "hh23", TBH, LTD, "Dị thú ở Vũ Di sơn", 45, 61384, 8,
                "Ngươi thử đến Dương Châu tìm Lý Tiến Dũng, được mệnh danh Thiết Chủy, may ra sẽ giúp được cho ngươi!",
                "[Hỏi vì sao gần đây Vũ Di sơn xuất hiện nhiều Thương Viên và Ngân Hồ] Có chuyện này nữa sao? Thương Viên xuất hiện báo hiệu điềm xấu bắt đầu.",
                new List<QuestStep>()),
            // Bước 4: da Thương Viên rơi 5% (kill.txt 539); task_04_01: Level_45 easy
            Q("hh25", "hh24", LTD, null, "Da Thương Viên", 45, 61384, 8,
                "Phiền thiếu hiệp đến Vũ Di sơn tìm tấm da Thương Viên về!",
                "Đúng là tấm da này rồi! Ở đây muốn nói sắp có thảm họa chiến tranh, kết quả thì... Mà ngươi nói Vũ Di sơn có Thương Viên và Ngân Hồ phải không?", new List<QuestStep>
            {
                Collect(VU_DI, "jxm_346", "Da Thương Viên", 1, 0.05, "Lấy được một tấm da Thương Viên."),
            }),
            // Bước 5: lông Ngân Hồ rơi 5% (kill.txt 540); task_05_01: Level_45 hard
            Q("hh26", "hh25", LTD, null, "Lông Ngân Hồ", 45, 96473, 24,
                "Thôi vậy, phiền thiếu hiệp đến Vũ Di sơn một chuyến lấy lông Ngân Hồ về đây!",
                "Đúng là loại lông này! Ở đây chỉ điềm may, ngươi có thể yên tâm. [Hỏi rốt cuộc là tốt hay xấu] Cái này thì... ta không tiện nói ra, ngươi thử tìm người bạn Lưu Huyền Thanh của ta xem!", new List<QuestStep>
            {
                Collect(VU_DI, "jxm_18", "Lông Ngân Hồ", 1, 0.05, "Lấy được một sợi lông Ngân Hồ."),
            }),
            // Bước 6: hỏi Lưu Huyền Thanh (task_06_01: Level_45 easy)
            Q("hh27", "hh26", LTD, LHT, "Lưu Huyền Thanh", 45, 61384, 8,
                "Phong thủy ở Vũ Di sơn đều tập trung ở Lưỡng Thủy động, ta nghi dị thú xuất hiện có liên quan đến việc này, mà Lưu Huyền Thanh ngày ngày đều vào động luyện đơn, ngươi thử đến Dương Châu tìm anh ta xem!",
                "[Hỏi nguyên nhân xuất hiện dị thú] Chuyện gì vậy? Sao lại phong tỏa cửa động, còn đánh người bị thương nữa, thật không xem vương pháp ra gì! Ngươi đánh bại 30 tên Thương thần để ta nguôi cơn giận rồi mới nói!",
                new List<QuestStep>()),
            // Bước 7, 8: 30 Thương thần ở Lưỡng Thủy động 1 (kill.txt 541); task_08_01: Level_45 hard
            Q("hh28", "hh27", LHT, null, "Thương thần ở Lưỡng Thủy động", 45, 96473, 24,
                "Ngươi đánh bại 30 tên Thương thần ở Lưỡng Thủy động để ta nguôi cơn giận rồi mới nói!",
                "Thiếu hiệp quả nhiên thân thủ bất phàm. Nói về Lưỡng Thủy động thì không ai hiểu bằng ta, nơi đó chính là điểm tích tụ linh khí của Vũ Di sơn. Mười năm trước trong một lần luyện đơn, lò luyện nổ tung, ta may mắn thoát chết nhưng phu nhân ta đã không qua khỏi.", new List<QuestStep>
            {
                Kill(LUONG_THUY1, "jxm_130", 30, "Đã giáo huấn xong 30 tên Thương thần. Về gặp Lưu Huyền Thanh."),
            }),
            // Bước 9: cát ở Lưỡng Thủy động tầng 1 (task_kpz.lua, bình không); task_09_01: Level_45 hard, mũ Level_39
            Q("hh29", "hh28", LHT, null, "Cát Lưỡng Thủy động", 45, 96473, 24,
                "Ngươi giúp ta làm một chuyện nữa được không, ta hứa sẽ nói hết những gì ta biết. Ở đây có chiếc bình không, ngươi vào Lưỡng Thủy động tầng 1 lấy một ít cát về đây. Ta muốn dùng cát rải quanh nhà để tưởng nhớ người quá cố.",
                "Phiền thiếu hiệp quá! Lần cuối cùng vào động ta thấy đám người Xi Hỏa giáo đồ đang bàn kế hoạch gì đó ở tầng 2, xem ra chúng có liên quan đến dị thú ở Vũ Di sơn. Lần trước ngang qua Túy Xuân lầu ta thấy Thu Dung cô nương có qua lại với bọn Xi Hỏa giáo đồ, ngươi đến hỏi cô ta thử xem!", new List<QuestStep>
            {
                Look(LUONG_THUY1, "Cát ở Lưỡng Thủy động", 1, "jxm_130", "Đã lấy đầy bình cát ở Lưỡng Thủy động tầng 1."),
            }, 1),
            // Bước 10 tới 12: Thu Dung đòi Thiên Hương phấn, Tưởng Duy làm phấn từ ám yên (Âm hồn), Chu sa, tổ ong (Ong vàng), hộp trang điểm (Nữ kiếm
            // hào); task_12_01 ở Tưởng Duy: Level_40 hard
            Q("hh30", "hh29", LHT, TUONG_DUY, "Thiên Hương phấn", 40, 66440, 24,
                "Lần trước ngang qua Túy Xuân lầu ta thấy Thu Dung cô nương có qua lại với bọn Xi Hỏa giáo đồ, ngươi đến hỏi cô ta thử xem!",
                "[Tưởng Duy làm xong phấn] Thiên Hương phấn đây! Thiếu hiệp cầm lấy!", new List<QuestStep>
            {
                Talk(THU_DUNG, "[Hỏi thăm về đám người Xi Hỏa giáo đồ] Ha! Ha! Sao ta phải nói cho ngươi nghe? Túy Xuân lầu ta nếu có loại phấn tên Thiên Hương phấn thì khách sẽ đến nườm nượp. Chỉ tiệm phấn Tưởng Duy ở Dương Châu mới có, ta đến vài lần nhưng không mua được, ngươi giúp ta tìm một hộp được không?"),
                Talk(TUONG_DUY, "[Nhờ làm một hộp Thiên Hương phấn] Không phải ta không muốn làm, thực chất nguyên liệu rất khó tìm: khói âm trên người Âm hồn ở Giang Tân Thôn, một phần Chu sa, tổ ong trên người Ong vàng ở Hạnh Hoa Thôn và hộp trang điểm trên người Nữ Kiếm hào ở Thất Tinh động tầng 2. Tìm đủ nguyên liệu ta sẽ giúp ngươi làm."),
                Collect(GIANG_TAN, "jxm_180", "Ám yên", 1, 0.2, "Lấy được khói âm từ Âm hồn ở Giang Tân Thôn."),
                Collect(HANH_HOA, "jxm_15", "Tổ ong vàng", 1, 0.2, "Lấy được tổ ong từ Ong vàng ở Hạnh Hoa Thôn."),
                Collect(THAT_TINH2, "jxm_338", "Hộp trang điểm", 1, 0.2, "Lấy được hộp trang điểm từ Nữ Kiếm hào ở Thất Tinh động tầng 2."),
                Give(TUONG_DUY, "chu_sa", 1, "Đúng là số nguyên liệu này rồi! Đợi ta một lát!"),
            }),
            // Bước 13: Thiên Hương phấn cho Thu Dung (task_13_qr_01: Level_45 hard)
            Q("hh31", "hh30", TUONG_DUY, THU_DUNG, "Phấn cho Thu Dung", 45, 96473, 24,
                "[Mang Thiên Hương phấn cho Thu Dung ở Dương Châu để đổi lấy tin tức của Xi Hỏa giáo.]",
                "Tìm được rồi à? Xem ra có chút bản lĩnh! Mà ta còn chuyện muốn nhờ thiếu hiệp giúp đỡ. Lần trước bọn người Xi Hỏa giáo đến đây đã lấy cắp Tử Phụng kim thoa của ta.",
                new List<QuestStep>()),
            // Bước 14: Tử Phụng kim thoa rơi 5% từ Xi Hỏa giáo đồ ở Lưỡng Thủy động 2 (kill.txt 542); task_14_01: Level_45 hard
            Q("hh32", "hh31", THU_DUNG, null, "Tử Phụng kim thoa", 45, 96473, 24,
                "Đó là vật định tình, ngươi giúp ta đến Lưỡng Thủy động tầng 2 đánh Xi Hỏa giáo đồ lấy Tử Phụng kim thoa về. Yên tâm! Việc này là lần cuối ta nhờ ngươi.",
                "Đúng là vật này rồi! Đa tạ thiếu hiệp giúp đỡ! Lần trước họ đến đây uống rượu có nhắc đến mảnh Sơn Hà Xã Tắc có thể triệu gọi Hỏa Kỳ Lân trong Lưỡng Thủy động. Con vật này nếu qua 49 ngày sẽ có sức mạnh thần kỳ, nuốt được cả nửa nhà Tống. Ta chỉ biết vậy thôi!", new List<QuestStep>
            {
                Collect(LUONG_THUY2, "jxm_711", "Tử Phụng kim thoa", 1, 0.05, "Đoạt lại Tử Phụng kim thoa từ tay Xi Hỏa giáo đồ."),
            }),
            // Bước 15, 16: Thượng Cổ Hỏa Kỳ Lân ở Lưỡng Thủy động 2 (火麒麟.lua OnDeath: Hỏa Kỳ Lân huyết); task_16_01: Level_50 hell, áo Level_44.
            // Khuôn Hỏa kỳ lân không có bãi ở Lưỡng Thủy động 2, nên thủ lĩnh hiện quanh bãi Xi Hỏa giáo đồ theo cấp nhân vật
            Q("hh33", "hh32", THU_DUNG, null, "Thượng Cổ Hỏa Kỳ Lân", 50, 174902, 36,
                "Đánh bại Kỳ Lân nhớ về kể ta nghe nha! [Xi Hỏa giáo âm mưu gọi hồn Thượng Cổ Hỏa Kỳ Lân, định chiếm đoạt Đại Tống. Mau đến Lưỡng Thủy động tầng 2 đánh bại nó.]",
                "[Báo đã đánh bại Hỏa Kỳ Lân trước thời hạn] Nguy hiểm lắm! Hay quá! Hay quá! [Nhưng mảnh Sơn Hà Xã Tắc còn trong tay Trường Ca Môn sao lại rơi vào tay Xi Hỏa giáo? Phải về Đường Môn gặp Đường Xuân xem có kết quả giám định ám khí chưa.]", new List<QuestStep>
            {
                Boss(LUONG_THUY2, "jxm_170", "Thượng Cổ Hỏa Kỳ Lân", "jxm_711", "Thượng Cổ Hỏa Kỳ Lân gục ngã, để lại một bình Hỏa Kỳ Lân huyết. Về Dương Châu báo cho Thu Dung."),
            }, 1),

            // ---------- Nhánh hai, tiếp (TASK_YZ_TWO bước 4 tới 7): kết quả giám định ám khí, chân tướng ----------
            // Bước 4: Đường Xuân (task_04_01: Level_50 easy)
            Q("hh34", "hh33", THU_DUNG, DUONG_XUAN, "Kết quả giám định ám khí", 50, 87359, 12,
                "[Truy tìm nguồn gốc của ám khí gần có kết quả. Đến Đường Môn gặp Đường Xuân hỏi xem ai sử dụng ám khí đó.]",
                "Thiếu hiệp đến đúng lúc lắm! Tất cả ám khí và độc dược đều có làm dấu, chỉ có Đường Ninh không bị khống chế do hắn đã tinh thông thuật chế tạo ám khí, hiện ta không biết hắn trốn ở đâu.",
                new List<QuestStep>()),
            // Bước 5: Đường Ninh nói thật (two_05_02: Level_50 easy)
            Q("hh35", "hh34", DUONG_XUAN, DUONG_NINH, "Sát thủ Đường Ninh", 50, 87359, 12,
                "Tất cả ám khí của Đường Môn đều có ghi lại, chỉ có của sát thủ phản bội Đường Môn là Đường Ninh là không có. [Thiếu hiệp từng gặp người này trên Vũ Di sơn]",
                "Thiếu hiệp quả nhiên đến tìm ta, có phải Hạ Hầu Cầm phái tới? [Hỏi vì sao giết Lôi Thắng] Ngươi quả thật thông minh, từ Phi Bộc kim châm điều tra được đến đây. Phu quân Thái Hồng Tuyệt là người Xi Hỏa giáo nên con đường sát thủ của ta cũng bắt đầu từ đó; chàng chết dưới tay Hỏa Kỳ Lân, ta và Xi Hỏa giáo cũng cắt đứt quan hệ. Lúc đó một người phụ nữ tên Hướng Ty Thanh ra lệnh ta phải giết Lôi Thắng, đoạt lấy mảnh bản đồ Sơn Hà Xã Tắc, tiếc thay ta không tìm được. Ta vẫn không hiểu vì sao Hạ Hầu Cầm bảo ngươi mang mảnh Sơn Hà Xã Tắc đến, ngươi về hỏi lại xem!",
                new List<QuestStep>()),
            // Bước 6, 7: chân tướng ở Hạ Hầu Cầm (two_06_02: Level_50 hard); Hỏa Kỳ Lân huyết cứu Liên Nhi (have_one, không có thưởng)
            Q("hh36", "hh35", DUONG_NINH, HHC, "Chân tướng", 50, 150583, 28,
                "Ta vẫn không hiểu vì sao Hạ Hầu Cầm bảo ngươi mang mảnh Sơn Hà Xã Tắc đến, ngươi về hỏi lại xem!",
                "[Hỏi vì sao phản bội Trường Ca Môn, đem mảnh Sơn Hà Xã Tắc cho Xi Hỏa giáo] Ngươi điều tra ra rồi à? Chuyện này làm ta day dứt bấy lâu. Người đàn bà Hướng Ty Thanh đã bỏ trốn cùng phu quân ta, ả còn có ý định cướp Anh Nhi đi. Anh Nhi và Liên Nhi là con của ta. Chính ả hạ độc Liên Nhi: Hóa độc cao đúng là thuốc giải nhưng thêm Thiềm Tô sẽ thành loại độc định kỳ phát tác, ả đã uy hiếp ta làm nhiều điều có lỗi với lương tâm. Chất độc trong người Liên Nhi chỉ có máu của Hỏa Kỳ Lân trong truyền thuyết mới giải được. [Trao Hỏa Kỳ Lân huyết] Đa tạ thiếu hiệp mang bảo vật ra cứu Liên Nhi. Hình như Xi Hỏa giáo đang âm mưu lớn ở Đông Hải Hải Tân.",
                new List<QuestStep>()),

            // ---------- Nhánh bốn (TASK_YZ_FOUR 149, không có việc trước, Viễn Tinh chỉ nhờ người từ cấp 50): ngư quái ăn thịt người ----------
            // four_00_01 (nhận việc) và four_02_01 (Lang Nha ngọc bội) ở Viễn Tinh: Level_50 normal hai lần, gộp một lần trả
            Q("hh37", null, VIEN_TINH, null, "Ngư quái ăn thịt người", 50, 203902, 40,
                "Gần đây Đông Hải Hải Tân xuất hiện nhiều ngư quái, nhiều ngư dân không dám ra biển đánh bắt, nghe nói họ đã phạm thượng với Long Vương gia mới bị trừng phạt như vậy. Phu quân ta mấy ngày trước ra biển hiện chưa trở về, ta e đã bị lũ thủy tộc giết hại. Nghe nói Đông Hải Hải Tân có Ngư Quái Đầu Mục, chỉ cần giết nó là có thể trả thù cho phu quân tiểu nữ.",
                "[Đưa Lang Nha ngọc bội, có thể là của lệnh công] Đa tạ ân nhân! Đúng là vật định tình của chúng ta, chàng vẫn mang theo bên mình... [Muốn tìm hiểu rõ Đông Hải hải tộc] Thử tìm Lý Tiến Dũng xem!", new List<QuestStep>
            {
                Boss(DONG_HAI, "jxm_173", "Ngư Quái Đầu Mục", "jxm_173", "Ngư Quái Đầu Mục gục ngã, trên người nó có một chiếc Lang Nha ngọc bội. Về gặp Viễn Tinh."),
            }),
            // four_03_01 ở Lý Tiến Dũng: Level_50 normal
            Q("hh38", "hh37", VIEN_TINH, LTD, "Đông Hải hải tộc", 50, 101951, 20,
                "Thử tìm Lý Tiến Dũng ở Dương Châu xem!",
                "[Hỏi về Đông Hải hải tộc, có phải Long Vương lão gia làm không] Ta chỉ nghe nói trên người chúng có mang một số đồ, ngươi giúp ta thu thập thượng y và hạ y của dân làng mỗi thứ 5 cái được không?",
                new List<QuestStep>()),
            // Thượng y, hạ y rơi 10% (kill.txt 544, 545), về Lý Tiến Dũng (four_04_01, không thưởng), rồi nói thật hay gạt Viễn Tinh (four_05_02: Level_50
            // hell và 10 danh vọng; four_05_03: Level_50 hell và áo Level_52)
            Q("hh39", "hh38", LTD, VIEN_TINH, "Sự thật về thủy tộc", 50, 174902, 36,
                "Ta chỉ nghe nói trên người chúng có mang một số đồ, ngươi giúp ta thu thập thượng y và hạ y của dân làng mỗi thứ 5 cái được không?",
                "[Viễn Tinh lặng người nhìn ra biển hồi lâu]", new List<QuestStep>
            {
                Collect(DONG_HAI, "jxm_173", "Thượng y của dân làng", 5, 0.1, "Thu đủ 5 thượng y của dân làng từ Đông Hải thủy tộc."),
                Collect(DONG_HAI, "jxm_174", "Hạ y của dân làng", 5, 0.1, "Thu đủ 5 hạ y của dân làng từ Đông Hải thủy tộc binh sĩ."),
                Talk(LTD, "Đúng là quần áo của dân làng bị mất. Sách cổ có ghi chép, mỗi khi thủy tộc xuất hiện dân làng sẽ biến mất. [Thì ra dân làng đã bị biến thành Đông Hải thủy tộc; thủy tộc rơi ra ngọc bội chính là phu quân của Viễn Tinh]"),
                new QuestStep { Kind = "choose", Npc = VIEN_TINH, Need = 1, Say = "Thiếu hiệp đến đây có chuyện gì?", Opts = new List<QuestOpt>
                {
                    new QuestOpt { Id = OPT_THAT, Label = "Nói sự thật", Fame = FAME_TRUE,
                        Say = "[Dân làng không mất tích mà đã biến thành Đông Hải thủy tộc, người thiếu hiệp giết chính là phu quân cô] Huhu... Ta đã giết chàng rồi!" },
                    new QuestOpt { Id = OPT_GAT, Label = "Gạt cô ta",
                        Say = "[Dân làng bị Đông Hải thủy tộc bắt đến Long cung làm lao dịch, ngọc bội do một ngư quái khác nhặt được] Đa tạ thiếu hiệp, hy vọng chàng còn sống!" },
                } },
            }),
        };

        /// <summary>
        /// NPC của chuỗi dựng thêm (vào QuestsJx2.NPCS, không nhận thư sư môn). Tên theo lời thoại server; chỗ đứng đổi bằng Tools/Jx2Gen/npc_spot.py:
        /// bốn người ở Dương Châu theo tọa độ hiển thị của task_info.txt, abluemoon_npcpos_sect.txt (Trần Mẫn 214,201; Mãnh Nham 196,195; Phùng
        /// Đồng Nhi 208,199; Tưởng Duy 209,202), bốn người ngoài thành theo ô của bảng tìm đường client hay CreateNpc của autoexec.lua (--cell).
        /// Model theo mẫu server (cột res_type của npcs.json, bảng đổi tên npc_replace_name), đều đã có trong npc_models.tsv: Trần Mẫn 中原药店掌柜,
        /// Mãnh Nham 中原武器店老板, Phùng Đồng Nhi 少年女3 (cùng lưới với 少年女2), Tưởng Duy mẫu Thiếu niên nam1 (普通少年男1), Hướng Ty Thanh
        /// 普通贵妇, Đường Ninh mẫu Hiệp nữ (侠女), Đường Xuân 唐门副门主, Viễn Tinh mẫu Tố Hoàn Chân (素还真)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = TRAN_MAN, Name = "Trần Mẫn", Role = null, Map = "jx150", X = 165.5, Y = 135.5, Look = new Look { Body = "human", Model = "jx2:passby_001_001_001a:60", Scale = 1 }, Hint = "Đại phu" }, // 陈敏 → 中原药店掌柜, 214,201
            new NpcDef { Id = MANH_NHAM, Name = "Mãnh Nham", Role = null, Map = "jx150", X = 85.5, Y = 151.5, Look = new Look { Body = "human", Model = "jx2:passby_003_003_003a:60", Scale = 1 }, Hint = "Thợ rèn" }, // 孟岩 → 中原武器店老板, 196,195
            new NpcDef { Id = PHUNG, Name = "Phùng Đồng Nhi", Role = null, Map = "jx150", X = 138.5, Y = 140.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_015_015_015d:60", Scale = 1 } }, // 冯彤儿 → 少年女3, 208,199
            new NpcDef { Id = TUONG_DUY, Name = "Tưởng Duy", Role = null, Map = "jx150", X = 157.5, Y = 154.5, Look = new Look { Body = "human", Model = "jx2:passby_014_014d_014d:60", Scale = 1 }, Hint = "Tiệm phấn" }, // 蒋维 → 普通少年男1, 209,202
            new NpcDef { Id = HUONG, Name = "Hướng Ty Thanh", Role = null, Map = "jx106", X = 84.5, Y = 140.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_068_068_068a:60", Scale = 1 } }, // 向丝青 → 普通贵妇, 1348,2966
            new NpcDef { Id = DUONG_NINH, Name = "Đường Ninh", Role = null, Map = "jx107", X = 154.5, Y = 164.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_015_015_015a:60", Scale = 1 } }, // 唐宁 → 侠女, 1417,2946
            new NpcDef { Id = DUONG_XUAN, Name = "Đường Xuân", Role = null, Map = "jx305", X = 138.5, Y = 85.5, Look = new Look { Body = "human", Model = "jx2:passby_025_025a_025b:60", Scale = 1 }, Hint = "Đường Môn Lão Lão" }, // 唐春 → 唐门副门主, 1663,2796
            new NpcDef { Id = VIEN_TINH, Name = "Viễn Tinh", Role = null, Map = "jx108", X = 202.5, Y = 143.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_015_015_015b:60", Scale = 1 } }, // 邬远晴 → 素还真, 1585,3195
        };
    }
}
