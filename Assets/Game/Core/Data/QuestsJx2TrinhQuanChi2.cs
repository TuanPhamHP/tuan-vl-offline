// Chuỗi Trịnh Quán Chi (tuyến Tây Nam ở Đại Lý) của thế giới JX2, đoạn 7 tới 13 (docs/thiet-ke/nhiem-vu-trinh-quan-chi-2.md), nối sau đoạn 1 tới 6
// (QuestsJx2TrinhQuanChi). Dựng theo server JX2 gốc: script/task/world/大理/lv58 (Đổng Già La), lv10 task_012 tới task_024 (Trịnh Quán Chi),
// lv20 task_017 tới task_020 (Cao Thăng Tuyền), lv30 task_006 tới task_009 (Bạch Doanh Doanh), lv75 (Lưu Điển), lv80 (Nhị Hoàng Tử),
// task_trigger.lua (Xa Thái Quân, Bách Hiểu Sinh, quái rơi đồ), NPC ở script/西南区/…/npc/ và tửu lâu, Vũ Nương ở 5 thành; biến 1309 tới 1319.
// Mỗi việc là một đoạn giữa hai lần đổi người giao của server; mỗi lần server gọi GivePlayerAward là một lần danh vọng đặt đúng chỗ (giữa việc ở
// QuestStep.Fame, lúc trả ở FameFix), danh vọng = Reputation_Award_List[cấp][xn_step_n] × 4 (task_award.lua), cộng 444; lựa chọn từ chối ngân
// lượng ở Đổng Già La (ModifyReputation(10)) cộng thêm 10, tổng 454. Kinh nghiệm đúng số server: Exp_Award_List × 2 của mỗi lần GivePlayerAward
// cộng mọi lần GivePlayerExp(SkeyDali, …) (settings/task/world_task_exp.ini mục [dali]) trong đoạn, gộp lúc trả, cộng 17.901.027 (ở cấp 55 tới
// 81 số này cỡ 0,3 tới 1,5 cấp mỗi việc của game, nên không phải quy đổi như đoạn 1 tới 6). Tiền 0 vì GivePlayerAward của server tắt Earn; lựa
// chọn nhận ngân lượng ở Đổng Già La là Earn(250000), tức 250.000 đồng (QuestOpt.Gold).
// Người phải đánh là thủ lĩnh hiện ra ở bãi gần chỗ server (bước elite, khuôn và cấp theo bãi cộng 2); vật gọi boss (pháo hiệu, ngòi nổ) gộp vào
// bước đó. Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World trong phần khởi tạo (QuestsJx2 nối danh sách này lúc khởi tạo).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2TrinhQuanChi2
    {
        public const string ARC = QuestsJx2TrinhQuanChi.ARC;
        /// <summary>Danh vọng đoạn 7 tới 13 theo server: 20 lần GivePlayerAward (444) cộng lựa chọn từ chối ngân lượng (10)</summary>
        public const double FAME_TOTAL = 444, FAME_OPT = 10;
        /// <summary>Kinh nghiệm đoạn 7 tới 13 theo server (Exp_Award_List × 2 cộng world_task_exp.ini [dali])</summary>
        public const double XP_TOTAL = 17901027;

        const string TRINH = QuestsJx2TrinhQuanChi.TRINH, CAO = QuestsJx2TrinhQuanChi.CAO, BHS = QuestsJx2TrinhQuanChi.BHS, BACH = QuestsJx2TrinhQuanChi.BACH;
        // NPC có sẵn trong dữ liệu thành: Đổng Già La, Lưu Điển (Đại Lý), Vũ Nương (Biện Kinh, Thành Đô), Chủ tửu lâu 5 thành; Xa Thái Quân dựng ở
        // chuỗi Thiên Môn Trận
        public const string DONG = "jx400_17", LUU_DIEN = "jx400_19", VN_BK = "jx200_46", VN_TD = "jx300_30", XA = QuestsJx2ThienMonTran.XA;
        public const string TL_BK = "jx200_38", TL_DC = "jx150_25", TL_TC = "jx100_39", TL_TD = "jx350_23", TL_TDO = "jx300_46";
        /// <summary>NPC dựng thêm: Nhị Hoàng Tử Đoàn Tố Thuận ở Tây Song Bản Nạp nam (script/global/autoexec.lua CreateNpc ở 403, 1458, 2842)</summary>
        public const string NHI_HT = "jx403_nhihoangtu";
        /// <summary>Lựa chọn ở Đổng Già La khi đưa Đổng Ca Minh về (lv58 task_002_01): nhận 25 vàng hay từ chối lấy 10 danh vọng</summary>
        public const string OPT_BAC = "tqc_dcm_bac", OPT_TU = "tqc_dcm_tu";

        static QuestStep Talk(string npc, string say, double fame = 0) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say, Fame = fame };
        static QuestStep Kill(string map, string mob, double need, string say) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Người của server phải đánh (bước elite): thủ lĩnh hiện ra ở bãi near; khuôn mob, cấp là cấp bãi của mob cộng 2 (mob không có bãi ở map thì cấp nhân vật cộng 2)</summary>
        static QuestStep Boss(string map, string mob, string name, string say, string near = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = near ?? mob, Need = 1, Say = say };
        /// <summary>Một việc của chuỗi; xp, fame là kinh nghiệm và danh vọng server lúc trả; tiền 0</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double lvl, double xp, double fame, string text, string done, List<QuestStep> steps, double? itemQ = 2) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = lvl, Xp = xp, Gold = 0, FameFix = fame, Text = text, Done = done, Steps = steps, ItemQ = itemQ };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Đoạn 7 (biến 1309, bước 5 tới 8): con trai quốc sư ----------
            // lv58 task_000_00 (daliguoshi 127.777), Xa Thái Quân SheTaiJun_Talk_01 (Level_58 xn_step_1: 12, yangmenxuexi), mua 5 món ở tửu lâu 5 thành
            // (Pay 5 vàng mỗi món, ở đây không thu), lv58 task_002_00/01 (Level_58 xn_step_2: 20, teshecai) và lựa chọn Earn(250000) hay ModifyReputation(10)
            Q("tqc9", "tqc8", DONG, null, "Con trai quốc sư", 54, 405377, 20,
                "Nghe nói thiếu hiệp ở Đại Lý đã giúp rất nhiều đại sự, quốc sư ta cũng vô cùng cảm kích. Có thể thay lão phu đến Thiên Ba Dương phủ một chuyến không? Nhi tử Đổng Ca Minh đến Dương Môn học võ, muốn về thăm phụ thân nhưng chưa quen đường thuộc lối. Phiền thiếu hiệp đến Dương Môn báo cho Xa Thái Quân rồi đón nó về.",
                "Thật sự cảm ơn thiếu hiệp! Xin thiếu hiệp hãy nghỉ ngơi, sau này còn nhiều việc phải nhờ đến.", new List<QuestStep>
            {
                Talk(XA, "Thiếu hiệp vất vả quá! Đổng Ca Minh đến đây chưa lâu, võ công học được cũng chưa nhiều, đưa công tử về thăm phụ mẫu vài hôm rồi sớm quay lại luyện võ nhé. Công tử muốn mua đặc sản Đại Tống về biếu cha mẹ: Cá sấy khô ở tửu lâu Biện Kinh, Vịt quay ở Dương Châu, Ngỗng hấp đậu xanh ở Tuyền Châu, Bánh tổ ở Tương Dương, Bánh ít mặn ở Thành Đô. Phiền bằng hữu giúp công tử nhé!", 12),
                Talk(TL_BK, "Khách quan muốn dùng gì? Cá sấy khô của bổn điếm đây, gói sẵn một phần cho công tử mang về Đại Lý. Đa tạ, đa tạ!"),
                Talk(TL_DC, "Vịt quay Dương Châu đây, khách quan cầm lấy một phần. Đa tạ, đa tạ!"),
                Talk(TL_TC, "Ngỗng hấp đậu xanh của Tuyền Châu đây, khách quan cầm lấy một phần. Đa tạ, đa tạ!"),
                Talk(TL_TD, "Bánh tổ Tương Dương đây, khách quan cầm lấy một phần. Đa tạ, đa tạ!"),
                Talk(TL_TDO, "Bánh ít mặn Thành Đô đây, khách quan cầm lấy một phần. Đủ năm món rồi, mau đưa công tử về Đại Lý đi thôi!"),
                new QuestStep
                {
                    Kind = "choose", Npc = DONG, Need = 1,
                    Say = "Cha! Con đã bình an trở về, còn đem về vô số đặc sản Đại Tống. Những món này đều do vị thiếu hiệp đây mua giúp, cha mau thưởng cho thiếu hiệp đi! (Đổng Già La: Có chút thành ý, xin thiếu hiệp nhận cho!)",
                    Opts = new List<QuestOpt>
                    {
                        new QuestOpt { Id = OPT_BAC, Label = "Đa tạ quốc sư", Say = "Đây là chút ngân lượng, thiếu hiệp cứ nhận lấy.", Gold = 250000 },
                        new QuestOpt { Id = OPT_TU, Label = "Chỉ là việc mọn, không dám nhận ngân lượng", Say = "Thiếu hiệp quả là người hào hiệp, cả Đại Lý đều nhớ ơn thiếu hiệp.", Fame = FAME_OPT },
                    },
                },
            }, null),

            // ---------- Đoạn 8 (biến 1311, bước 1 tới 8): Bạch Thủy động ----------
            // lv58 task_003_00 (cấp 55): 20 Dơi độc ở Bạch Thủy động 1 (trigger 260; game chỉ có Huyết bức ở đó); task_010_00 Level_60 xn_step_1 (16,
            // baishuidong); hạ Xi Hỏa ác Tăng ở tầng 1; task_112_00 Level_60 xn_step_2 (24, cihuoesheng) và áo cấp 61
            Q("tqc10", "tqc9", DONG, null, "Xi Hỏa ác Tăng", 55, 744000, 24,
                "Có việc này muốn nhờ thiếu hiệp, nhưng mấy hôm trước thấy thiếu hiệp vất vả nên không dám nói. Bạch Thủy động ở Vũ Lăng sơn có rất nhiều dơi độc, thiếu hiệp có thể đến tầng 1 giết giúp ta 20 con không?",
                "Thiếu hiệp vất vả quá! Sau này còn nhiều việc nhờ đến thiếu hiệp, bây giờ hãy nghỉ ngơi đã.", new List<QuestStep>
            {
                Kill("jx416", "jxm_xf074a875", 20, "Đã giết được 20 con dơi độc, quay về gặp Đổng Già La."),
                Talk(DONG, "Xi Hỏa giáo đồ gần đây lại xuất hiện ở Bạch Thủy động, thủ lĩnh của chúng là tên Xi Hỏa ác Tăng vô cùng lợi hại, Đại Tống đã cử bao nhiêu binh sĩ đến tiêu trừ đều không thấy trở về. Thiếu hiệp muốn đi thì trông cả vào thiếu hiệp, Xi Hỏa ác Tăng ở tầng 1 Bạch Thủy động.", 16),
                Boss("jx416", "jxm_1108", "Xi Hỏa ác Tăng", "Đánh bại Xi Hỏa ác Tăng, trở về tìm Đổng Già La."),
            }),
            // lv58 task_013_00: hạ Dạ Xoa ở Bạch Thủy động 2 (227,212); task_015_00 Level_61 xn_step_1 (20, cihuoyecha), 1 Vẫn Thiết, mũ cấp 64, quần cấp 66;
            // Earn(100000) là tiền hàng nhờ đưa cho Trịnh Quán Chi (đoạn 9 trả lại), ở đây không đưa
            Q("tqc11", "tqc10", DONG, null, "Dạ Xoa ở Bạch Thủy động", 55, 557600, 20,
                "Xi Hỏa giáo đồ đang tụ tập ở Vũ Lăng sơn. Cách đây không lâu Bạch Thủy động lại xuất hiện Dạ Xoa, hắn đã sát hại bao nhiêu người đi qua đó. Lần này phiền bằng hữu đến tầng 2 Bạch Thủy động một chuyến, có đồng đội hỗ trợ thì càng tốt!",
                "Đa tạ thiếu hiệp, lần này may mà có thiếu hiệp giúp đỡ. Lần trước ta còn nợ Trịnh cô nương 10 lượng tiền hàng, thiếu hiệp có thể giúp ta đem đến cho Trịnh Quán Chi được không?", new List<QuestStep>
            {
                Boss("jx417", "jxm_1110", "Dạ Xoa", "Đánh bại Dạ Xoa, trở về gặp Đổng Già La."),
            }),

            // ---------- Đoạn 9 (biến 1311 bước 8, 1312, 1313, 1314): món nợ ----------
            // lv10 task_012_00 (daikuanzhuanjiao); Vũ Nương Thành Đô task_014_11, hạ Ngục Hỏa Cuồng Nhân ở Điểm Thương sơn, task_014_31 Level_62 xn_step_1
            // (8, chengduwuniang); Vũ Nương Biện Kinh task_014_12, 10 Huyết Nha Vũ từ ác là ở Bạch Thủy động 2 (40%), task_014_22 Level_62 xn_step_2 (8,
            // bianjingwuniang); trả Trịnh Quán Chi task_015_00 Level_62 xn_step_3 (20, shouhuidiaokuan). Tiền hàng 10 lượng, hai món nợ 20 lượng không đi tay
            Q("tqc12", "tqc11", DONG, TRINH, "Món nợ của Trịnh Quán Chi", 55, 1604340, 20,
                "Xin thiếu hiệp đem 10 lượng tiền hàng này đến Đại Lý trả cho Trịnh Quán Chi.",
                "Đa tạ! Ta đã thu thập được một số tin tức của Xi Hỏa giáo. Cao Quốc công cần gặp thiếu hiệp, rảnh thì hãy đi tìm ông ấy. Còn chuyện ở Long Nhãn động thì ta cũng đang muốn nhờ thiếu hiệp.", new List<QuestStep>
            {
                Talk(TRINH, "Đa tạ thiếu hiệp! Ngươi vừa mới đánh bại Dạ Xoa à? Vất vả cho ngươi quá. Vũ Nương ở Thành Đô và Biện Kinh còn nợ ta một món tiền, mỗi người 10 lượng, ngươi có thể đi lấy về giúp ta không?"),
                Talk(VN_TD, "Tiền nợ của Trịnh Quán Chi à? Ngươi nói ta mới nhớ… Mấy hôm trước đi ngang qua Điểm Thương sơn ta bị Ngục Hỏa Cuồng Nhân đánh lén! Ngươi giúp ta hạ tên này thì ta trả nợ ngay."),
                Boss("jx401", "jxm_1108", "Ngục Hỏa Cuồng Nhân", "Đã đánh bại Ngục Hỏa Cuồng Nhân, về Thành Đô báo cho Vũ Nương."),
                Talk(VN_TD, "Tốt quá, 10 lượng đây, xin nhận lấy!", 8),
                Talk(VN_BK, "Ngươi đến giúp Trịnh Quán Chi đòi nợ à? Thế này vậy, ta đang muốn may bộ trang phục mới nhưng còn thiếu 10 Huyết Nha Vũ. Đến tầng 2 Bạch Thủy động đánh ác là có thể tìm được Huyết Nha Vũ."),
                Collect("jx417", "jxm_1111", "Huyết Nha Vũ", 10, 0.4, "Đã lấy đủ 10 Huyết Nha Vũ, về Biện Kinh gặp Vũ Nương."),
                Talk(VN_BK, "Tốt quá, 10 lượng đây, xin nhận lấy! Từ nay ta chẳng còn nợ nần gì với họ Trịnh ấy cả.", 8),
            }, null),

            // ---------- Đoạn 10 (biến 1315, 1316 bước 1 tới 3): Long Nhãn động ----------
            // lv10 task_016_00; vào Long Nhãn động từ Điểm Thương sơn (trap 点苍山to龙眼洞); task_018_00 Level_63 xn_step_1 (12, xunzhaohuoji); 15 Khôi Lỗi
            // Độc Nhân (game gọi Hình nhân), 15 Xi Hỏa trưởng lão ở tầng 1; task_020_00 Level_63 xn_step_2 (20, huojishizhong) và vũ khí cấp 64
            Q("tqc13", "tqc12", TRINH, null, "Người làm mất tích", 55, 1321200, 20,
                "Mấy hôm trước ở Long Nhãn động tầng 1 có tập hợp một số Xi Hỏa trưởng lão, đây là những nhân vật chủ yếu của Xi Hỏa giáo. Ta đã cho Điếm Hỏa Kế đến đó dò la nhưng không thấy trở về. Từ Đại Lý đi về phía nam đến Điểm Thương sơn thì sẽ thấy Long Nhãn động, lần này phiền bằng hữu nhé!",
                "Đa tạ thiếu hiệp đã báo thù cho Điếm Hỏa Kế! Bạch Doanh Doanh, giáo chủ Ngũ Độc giáo, cho người đến tìm thiếu hiệp, mau đến đó một chuyến.", new List<QuestStep>
            {
                new QuestStep { Kind = "reach", Map = "jx412", Obj = "Long Nhãn động tầng 1", Near = "jxm_1119", Need = 1, Say = "Long Nhãn động tầng 1 khắp nơi đều là Khôi Lỗi Độc Nhân, trong động còn có một số Xi Hỏa trưởng lão. Quay về báo cho Trịnh Quán Chi." },
                Talk(TRINH, "Vậy ư… Thiếu hiệp có thể giúp ta tiêu trừ 15 Khôi Lỗi Độc Nhân và 15 Xi Hỏa trưởng lão ở Long Nhãn động tầng 1 được không?", 12),
                Kill("jx412", "jxm_1119", 15, "Đã giết được 15 Khôi Lỗi Độc Nhân."),
                Kill("jx412", "jxm_1120", 15, "Đã giết được 15 Khôi Lỗi Độc Nhân và Xi Hỏa trưởng lão, quay về gặp Trịnh Quán Chi."),
            }),
            // lv30 task_006_00 (zaishangwudu): hạ Xi Hỏa Đại trưởng lão ở Long Nhãn động 1 (194,185); task_008_00/01 Level_65 xn_step_1 (28, fangongcihuo)
            // và mũ cấp 65; Bạch Doanh Doanh bảo đi hỏi Bách Hiểu Sinh
            Q("tqc14", "tqc13", BACH, null, "Cơn giận của Ngũ Độc giáo", 55, 888300, 28,
                "Chuyện có liên quan đến Khôi Lỗi Độc Nhân ở Long Nhãn động, ngươi biết rồi chứ? Khôi Lỗi Độc Nhân đã bị người của Xi Hỏa giáo ép buộc tiết lộ phương pháp phối chế độc dược, người có thể theo phương pháp này chế ra độc dược là Đại trưởng lão của Xi Hỏa giáo. Hắn đang ở tầng 1 Long Nhãn động, một mình ngươi khó thắng nổi, nên có đồng đội hỗ trợ.",
                "Sao ngươi biết Khôi Lỗi Độc Nhân ở Long Nhãn động? Trịnh Quán Chi sai đi ư? Cô ta chỉ là người buôn bán, sao lại quan tâm đến Xi Hỏa giáo như vậy? Bị Xi Hỏa giáo làm khó thì có thể chuyển đi nơi khác làm ăn, đằng này cô ta còn ở lại Đại Lý liên tục nhờ ngươi dò la tin tức của chúng. Ngươi không thấy khác thường sao? (Có lẽ nên đến hỏi Bách Hiểu Sinh xem sao.)", new List<QuestStep>
            {
                Boss("jx412", "jxm_1120", "Xi Hỏa Đại trưởng lão", "Đã đánh bại Xi Hỏa Đại trưởng lão, hồi báo Ngũ Độc giáo chủ."),
            }),

            // ---------- Đoạn 11 (biến 1316 bước 3 tới 9): thân thế Trịnh thị ----------
            // Bách Hiểu Sinh BaiXiaoSheng_Talk (qiyi); lv75 task_000_00 Level_75 xn_step_1 (12, dalirizi); 10 mảnh Đại Lý Cựu Chí từ Hắc Tinh Tinh ở Tây
            // Song Bản Nạp bắc (40%); task_001_00/01 Level_75 xn_step_2 (32, heixingxing) và quần cấp 57
            Q("tqc15", "tqc14", BHS, LUU_DIEN, "Đại Lý Cựu Chí", 55, 1463750, 32,
                "Chả phải lần trước ta đã nói rồi, sao lại đến nữa? Chuyện khác ư… Những điều ngươi quan tâm đều có hết trong tấm Đại Lý Cựu Chí. Hiện giờ Lưu Điển đang giữ, mau đến Đại Lý tìm ông ấy đi.",
                "Ta đã xác định được thân thế của Trịnh Quán Chi. Cuối thời Đường, Trịnh Mãi Tự cướp ngôi lập nên Đại Trường Hòa, mười mấy năm sau Triệu Thiện Chính và Dương Can Trinh cướp ngôi, Dương Can Trinh còn giết hại cả dòng tộc họ Trịnh. Người sống sót sang lánh nạn ở Đại Tống; Đoàn Tư Bình lập lại Đại Lý cho gọi Trịnh gia về, xếp vào lục đại gia tộc, nhưng họ Trịnh quyết không quay lại. Dòng tộc Trịnh gia có cách đặt tên riêng, Trịnh Quán Chi đích thực là hậu nhân của họ Trịnh. Cô ta đến Đại Lý làm gì thì ta không rõ, ngươi nên gặp cô ấy hỏi xem sao.", new List<QuestStep>
            {
                Talk(LUU_DIEN, "Đại Lý Cựu Chí đã bị Hắc Tinh Tinh cướp đi, có thể giúp ta tìm về không? Chúng ở Tây Song Bản Nạp, ngươi đến đó tìm 10 tấm Đại Lý Cựu Chí nhé!", 12),
                Collect("jx402", "jxm_1122", "Đại Lý Cựu Chí", 10, 0.4, "Đã thu thập được 10 tấm Đại Lý Cựu Chí, về Đại Lý gặp Lưu Điển."),
            }),
            // lv10 task_022_00 tới task_022_04 (zhengshihouren): hạ Ma Hô La Già ở Tây Song Bản Nạp bắc; task_024_00 Level_80 xn_step_1 (40,
            // weizhengshifuchou), 2 Vẫn Thiết, vũ khí cấp 76
            Q("tqc16", "tqc15", TRINH, null, "Báo thù cho Trịnh thị", 55, 2738300, 40,
                "Thiếu hiệp đã biết thân thế của ta rồi sao? Không sai, ta thuộc họ Trịnh, một trong lục đại gia tộc ở Đại Lý. Ta lớn lên ở Tuyền Châu, lần này Đại Lý nội loạn mới phái ta đến đây thăm dò tin tức của Xi Hỏa giáo. Năm đó Dương gia đã nhờ Ma Hô La Già giết sạch tộc Trịnh, hắn đầu người thân rắn, là một trong những hung thủ. Hậu nhân Dương gia không trực tiếp làm chuyện đó nên ta không muốn báo thù họ, nhưng con quái vật Ma Hô La Già thì suốt đời này ta không thể tha. Hắn được Xi Hỏa giáo gọi đến phía bắc Tây Song Bản Nạp để phục hồi sức mạnh; thiếu hiệp hãy tranh thủ đến đó đánh bại hắn, tốt nhất nên có đồng đội hỗ trợ.",
                "Ngươi đã diệt được Ma Hô La Già rồi ư? Ngươi quả là hảo hán, cả Trịnh tộc ta mang ơn thiếu hiệp.", new List<QuestStep>
            {
                Boss("jx402", "jxm_1123", "Ma Hô La Già", "Đã đánh bại Ma Hô La Già, về báo cho Trịnh Quán Chi."),
            }),

            // ---------- Đoạn 12 (biến 1317): chiến thư của Xi Hỏa giáo ----------
            // Mở song song với đoạn 10 khi xong món nợ (Cao Thăng Tuyền đòi 1312 = 6, 1313 = 5). lv20 task_018_00 (tiaozhanshu): tỷ võ với A Tu La ở Long
            // Nhãn động 2 (212,216), lấy mật hàm Xi Hỏa giáo; task_020_00 Level_70 xn_step_1 (28, datanxiangqing), 1 Vẫn Thiết, vũ khí cấp 70
            Q("tqc17", "tqc12", CAO, null, "Chiến thư của Xi Hỏa giáo", 55, 1438210, 28,
                "Xi Hỏa giáo gửi chiến thư, hẹn thiếu hiệp đến tầng 2 Long Nhãn động tỷ võ với A Tu La. Lần này xem như bọn chúng chủ động. Thiếu hiệp dẫn theo bao nhiêu đồng đội cũng được, nhưng nhất cử nhất động phải thận trọng!",
                "Thiếu hiệp đã chiến thắng trở về! Để ta xem bức mật hàm này… Nhị Hoàng Tử hiện đang ẩn náu ở Tây Song Bản Nạp, lại cấu kết với Xi Hỏa giáo, chuyện này không đơn giản. Thiếu hiệp mau đến chỗ Đổng Quốc sư cầu kiến.", new List<QuestStep>
            {
                Boss("jx413", "jxm_1121", "A Tu La", "Đánh bại A Tu La, nhận được mật hàm của Xi Hỏa giáo. Đem về cho Cao Thăng Tuyền xem."),
            }),

            // ---------- Đoạn 13 (biến 1318, 1319): Tam Hoàng Tử ----------
            // lv58 task_017_00 (cấp 80): hạ Đoàn Thừa Ân ở Tây Song Bản Nạp nam; Nhị Hoàng Tử lv80 task_000_00 Level_76 xn_step_1 (20, duanchengen) đưa chiếu
            // thư; task_019_00 Level_76 xn_step_2 (28), 1 Vẫn Thiết, mũ 72, áo 70, quần 74. Server bắt chờ 20 phút rồi mới giao đoạn sau, ở đây không chờ
            Q("tqc18", "tqc17", DONG, null, "Chiếu thư của Tiên đế", 80, 1525550, 28,
                "Sự việc của Nhị Hoàng Tử vô cùng cấp bách, phiền thiếu hiệp đến Tây Song Bản Nạp tiêu trừ quân phản loạn. Đầu lĩnh quân phản loạn là đội trưởng hộ vệ của Nhị Hoàng Tử tên Đoàn Thừa Ân, một cao thủ có tiếng ở Đại Lý. Nhất định phải đánh bại hắn!",
                "Đúng là bút tích của Tiên đế. Ta thấy Tam Hoàng Tử mới xứng đáng kế vị, nhưng ý Tiên đế đã như vậy thì phải xem lại. Có tin gì ta sẽ báo thiếu hiệp sau.", new List<QuestStep>
            {
                Boss("jx403", "jxm_1125", "Đoàn Thừa Ân", "Đã đánh bại Đoàn Thừa Ân, chắc chắn Nhị Hoàng Tử ở gần đây thôi."),
                Talk(NHI_HT, "Đoàn Thừa Ân đã bị đánh bại rồi, lẽ nào ngươi lại nối giáo cho giặc? Cái gì là cấu kết với Xi Hỏa giáo, cái gì là phản loạn? Phụ hoàng chỉ muốn ta kế vị, đáng tiếc Lão tam làm giả thánh chỉ, đẩy ta đến đây còn vu khống ta tác loạn. Chiếu thư thật của Tiên hoàng đang ở trong tay ta, ngươi đem đến cho Đổng Quốc sư xác minh giúp ta, nhớ bảo trọng!", 20),
            }),
            // lv58 task_019_01/02: Tam Hoàng Tử trốn vào Thiên Tầm tháp; hạ Càn Đạt Bà ở tầng 1 lấy pháo hiệu, task_021_00 Level_81 xn_step_1 (20, qiandapo);
            // hạ Khẩn Na La ở tầng 2 (213,200) lấy ngòi nổ, task_023_00 Level_81 xn_step_2 (32, jinnaluo); đốt pháo hiệu ở tầng 3 gọi Tam Hoàng Tử Đoàn Tố
            // Khánh (三皇子段素庆.lua) rồi hạ; task_025_00/01 Level_81 xn_step_3 (44, dalisanhuangzi), 1 Vẫn Thiết, áo 71, mũ 73, quần 75
            Q("tqc19", "tqc18", DONG, null, "Tam Hoàng Tử", 80, 5214400, 44,
                "Không xong rồi, Tam Hoàng Tử không chịu thoái vị. Ta định dùng uy lực bức hắn thoái vị, không ngờ hắn lại được người của Thiên Tầm tháp đưa vào trong tháp. Đại Lý này chỉ có thiếu hiệp là võ công cao cường, mau truy bắt Tam Hoàng Tử! Hắn rất thích pháo, hiện ở tầng cuối cùng của Thiên Tầm tháp: phải đánh bại Càn Đạt Bà hộ vệ của hắn ở tầng 1 để lấy pháo, rồi đốt pháo làm tín hiệu gọi hắn ra.",
                "Tam Hoàng Tử trước khi rời Đại Lý đã có trong tay bản Sơn Hà Xã Tắc, vì vậy được Xi Hỏa giáo và Thiên Tầm tháp kết làm đồng minh, Xi Hỏa giáo vì thế ngày càng tác loạn. Nay Nhị Hoàng Tử sắp lên ngôi, nhưng Tiên đế và Đại Hoàng Tử hiện giờ không biết ở đâu! Dù sao cũng đa tạ thiếu hiệp đã quá vất vả!", new List<QuestStep>
            {
                Boss("jx409", "jxm_1132", "Càn Đạt Bà", "Đã đánh bại Càn Đạt Bà, lấy được pháo hiệu. Mau về Đại Lý giao cho Đổng Quốc sư."),
                Talk(DONG, "Đã lấy được pháo hiệu nhưng chưa có ngòi nổ. Ngòi nổ đang ở chỗ Khẩn Na La, hắn ở tầng 2 Thiên Tầm tháp, ngươi phải đánh bại hắn mới lấy được.", 20),
                Boss("jx410", "jxm_1128", "Khẩn Na La", "Đã đánh bại Khẩn Na La, lấy được ngòi nổ. Mau về Đại Lý giao cho Đổng Quốc sư."),
                Talk(DONG, "Bây giờ ngươi có thể đến tầng 3 Thiên Tầm tháp đốt pháo hiệu gọi Tam Hoàng Tử ra được rồi! Phải cẩn thận, cận vệ của hắn đều là cao thủ.", 32),
                // Thiên Tầm tháp 3 chỉ có bãi cấp 85: khuôn Phản quân vệ binh không có bãi ở đây, nên Tam Hoàng Tử theo cấp nhân vật cộng 2 (server tạo cấp 80)
                Boss("jx411", "jxm_1125", "Tam Hoàng Tử Đoàn Tố Khánh", "Pháo hiệu nổ vang, Tam Hoàng Tử hiện ra. Đã đánh bại Tam Hoàng Tử, về Đại Lý gặp Đổng Quốc sư.", "jxm_1129"),
            }),
        };

        /// <summary>
        /// NPC chuỗi cần mà dữ liệu bản đồ chưa có: Nhị Hoàng Tử Đoàn Tố Thuận ở Tây Song Bản Nạp nam, chỗ đứng theo CreateNpc của
        /// script/global/autoexec.lua (403, 1458, 2842) đổi bằng Tools/Jx2Gen/npc_spot.py --cell. Model là kiểu hiển thị 大理二皇子 đã nhập
        /// (Jx2Npcs.BP_LDD, enemy_170_170_170a), không cần nhập thêm
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NHI_HT, Name = "Đoàn Tố Thuận", Role = null, Map = "jx403", X = 80.5, Y = 83.5, Look = new Look { Body = "human", Model = Jx2Npcs.BP_LDD, Scale = 1 }, Hint = "Nhị Hoàng Tử Đại Lý" }, // 大理二皇子
        };
    }
}
