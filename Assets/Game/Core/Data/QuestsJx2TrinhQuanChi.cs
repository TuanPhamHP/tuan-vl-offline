// Chuỗi Trịnh Quán Chi (tuyến Tây Nam ở Đại Lý) của thế giới JX2, đoạn 1 tới 6 (docs/thiet-ke/nhiem-vu-jx2.md mục 9), dựng theo server JX2
// gốc: script/task/world/大理/lv10…lv50 (biến 1300–1309, task_head.lua), task_trigger.lua (Triệu Diên Niên, Mạc Tam), NPC ở
// script/西南区/…/npc/ (郑贯之, 高升泉, 白莹莹, 苗岭族长, 陈立衡) và Bách Hiểu Sinh ở Biện Kinh (中原一区/汴京/npc/百晓生.lua task_100_*).
// Mỗi việc ở đây là một đoạn giữa hai lần đổi người giao của server; mỗi lần server gọi GivePlayerAward là một lần danh vọng đặt đúng chỗ:
// giữa việc thì ở bước (QuestStep.Fame), lúc trả thì ở QuestDef.FameFix. Danh vọng = Reputation_Award_List[cấp][xn_step_n] × 4
// (script/task/world/task_award.lua): đoạn 1 cộng 8, đoạn 2 cộng 56, đoạn 3 cộng 8, đoạn 4 cộng 44, đoạn 5 cộng 88, đoạn 6 cộng 32, tổng 236.
// Cấp nhận theo điều kiện cấp trong script (GetLevel), không theo chữ của bảng nhiệm vụ task_info.txt (bảng ghi 30, 35 nhưng script đòi
// 50, trên 51). Kinh nghiệm, tiền, đồ theo luật chung của việc JX2 (Quests, QuestsJx2.GOLD_K): kinh nghiệm server VN phóng to nhiều lần so
// với bảng lên cấp, không quy đổi được. Người của server mà game chưa có trong dữ liệu quái (Xi Hỏa Yêu Nữ, Huyết Lân Độc Mãng, Ngự Độc Âm
// Cơ, Miêu Lĩnh Dũng Sĩ, Lực Sĩ, Thủ Lĩnh, Phụng Hoàng) là thủ lĩnh hiện ra ở bãi gần chỗ server đặt (bước elite), như các việc JX2 khác;
// vật gọi boss của server (Dược Huyết, Tín tiêu, Phụng Hoàng Linh) gộp vào bước đó.
// Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World trong phần khởi tạo (QuestsJx2 nối danh sách này lúc khởi tạo, World đọc QuestsJx2.NPCS).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2TrinhQuanChi
    {
        public const string ARC = "Trịnh Quán Chi";
        /// <summary>Danh vọng đoạn 1 tới 6 theo server (19 lần GivePlayerAward có danh vọng, 20 lần kể cả lần 0 điểm): test so tổng</summary>
        public const double FAME_TOTAL = 236;

        // NPC có sẵn trong dữ liệu thành: Trịnh Quán Chi, Trần Lập Hoành (dữ liệu ghi Trần Lập Hành), Cao Thăng Tuyền (Đại Lý phủ),
        // Bách Hiểu Sinh, Triệu Diên Niên (Biện Kinh), Mạc Tam (Tương Dương)
        public const string TRINH = "jx400_16", TRAN_LH = "jx400_18", CAO = "jx400_20", BHS = "jx200_50", TRIEU = "jx200_27", MAC_TAM = "jx350_19";
        // NPC dựng thêm (NPCS bên dưới), đứng đúng map và chỗ của server
        public const string BACH = "jx407_bachdoanhdoanh", TOC_TRUONG = "jx408_toctruong";
        /// <summary>Lựa chọn ở Vũ Lăng sơn (đoạn 3): chân núi hay trên núi (lv20/task_main.lua task_008_02)</summary>
        public const string OPT_CHAN = "tqc_vl_chan", OPT_NUI = "tqc_vl_nui";

        static QuestStep Talk(string npc, string say, double fame = 0) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say, Fame = fame };
        static QuestStep Kill(string map, string mob, double need, string say = null, string @if = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say, If = @if };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Người của server phải đánh (bước elite): thủ lĩnh hiện ra ở bãi mob, khuôn là quái của bãi, cao hơn bãi 2 cấp</summary>
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        /// <summary>Một việc của chuỗi; fame là danh vọng server lúc trả</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double lvl, double fame, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = lvl, FameFix = fame, Text = text, Done = done, Steps = steps, ItemQ = itemQ };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Đoạn 1 (biến 1300, cấp 10): dược liệu bị cướp ----------
            // lv10 task_000_00 tới task_003_00: 15 dược liệu từ Ngọc Phong ở Thúy Yên (50%), Level_10 xn_step_1 (0 điểm); hạ Xi Hỏa Yêu Nữ (167,196)
            // lấy hóa đơn; trả Level_10 xn_step_2 (8) và vũ khí cấp 10. Server thu 15 Kim lúc nhận việc, ở đây không thu
            Q("tqc1", null, TRINH, null, "Nữ thương nhân", 10, 8,
                "Ta thấy thiếu hiệp thân thủ không tệ, giúp tiểu nữ một việc nhỏ được không? Tiểu nữ là Trịnh Quán Chi, lần này đến Đại Lý buôn bán, không may bị người của Xi Hỏa giáo cướp mất dược liệu. Phiền thiếu hiệp đến Thúy Yên đem 15 dược liệu về giúp ta.",
                "Đúng là hóa đơn của ta rồi, đa tạ thiếu hiệp, chút thành ý xin nhận cho! Nghĩ cũng lạ, Xi Hỏa giáo cướp dược liệu của ta để làm gì chứ? Ta là người Hán, mới đến Đại Lý làm ăn nên không hiểu tình hình ở đây lắm. Nghe nói chuyện gì liên quan đến Xi Hỏa giáo thì có thể hỏi Quốc công Cao Thăng Tuyền.", new List<QuestStep>
            {
                Collect("jx404", "jxm_15", "Dược liệu", 15, 0.5, "Đã thu thập đủ 15 dược liệu, quay về tìm Trịnh Quán Chi."),
                Talk(TRINH, "Nhanh như vậy đã về rồi ư? Nhưng ta vừa phát hiện hóa đơn mua hàng đã bị Xi Hỏa Yêu Nữ lấy mất. Thiếu hiệp đến Thúy Yên đem về giúp ta được không?"),
                Boss("jx404", "jxm_1099", "Xi Hỏa Yêu Nữ", "Xi Hỏa Yêu Nữ gục ngã. Lấy được hóa đơn của Trịnh Quán Chi."),
            }, 1),

            // ---------- Đoạn 2 (biến 1301, 1302, cấp 20 rồi 50): điều tra Ngũ Độc giáo ----------
            // lv20 task_000_00 tới task_004_00: 20 Rết độc ở Ngũ Độc giáo, Level_20 xn_step_1 (8) kèm Dược Huyết; dùng Dược Huyết ở Ngũ Độc giáo gọi
            // Huyết Lân Độc Mãng (cấp 20) rồi hạ; trả Level_20 xn_step_2 (12) và vũ khí cấp 22
            Q("tqc2", "tqc1", CAO, null, "Đại Lý quốc công", 20, 12,
                "Xi Hỏa giáo vốn là một giáo phái nhỏ ở Đại Lý, ngày càng lớn mạnh, hoàng đế mới lên ngôi được mấy ngày thì chúng bắt đầu náo loạn cả Đại Lý. Có kẻ phản loạn cấu kết với Xi Hỏa giáo, rất có thể là Ngũ Độc giáo, vì giáo phái này ở không xa Đại Lý, giáo đồ lại tinh thông độc thuật. Thiếu hiệp đến Ngũ Độc giáo xem tình hình, nhân tiện trừ luôn 20 con rết độc nhé!",
                "Thiếu hiệp vất vả quá, chút thành ý xin nhận cho! Nhưng vẫn chưa biết được Xi Hỏa giáo và Ngũ Độc giáo có liên quan với nhau hay không. Để ta nghĩ thêm đã.", new List<QuestStep>
            {
                Kill("jx407", "jxm_1100", 20, "Đã diệt 20 con rết độc, quay về gặp Cao Thăng Tuyền."),
                Talk(CAO, "Ở đó độc trùng rất nhiều, nhưng không thể dựa vào đó mà cho rằng Xi Hỏa giáo và Ngũ Độc giáo có liên quan. Gần Ngũ Độc giáo dạo này xuất hiện Huyết Lân Độc Mãng, đã làm hại biết bao người. Thiếu hiệp mang theo Dược Huyết này đến đó dụ nó ra mà tiêu trừ!", 8),
                Boss("jx407", "jxm_1102", "Huyết Lân Độc Mãng", "Mùi Dược Huyết dụ được độc mãng ra. Diệt được Huyết Lân Độc Mãng, quay về gặp Cao Thăng Tuyền."),
            }, 1),
            // lv20 task_005_00 (cấp 50), lv30 task_001_00 tới task_004_02, lv20 task_007_00: 20 độc chủng từ Thực Nhân Thảo ở Mê cung tầng 2 (50%),
            // Level_30 xn_step_1 (12); hạ Ngự Độc Âm Cơ (221,195), Level_30 xn_step_2 (16) và vũ khí cấp 34; trả Cao Thăng Tuyền Level_30 xn_step_3 (8)
            Q("tqc3", "tqc2", CAO, null, "Giáo chủ Ngũ Độc", 50, 8,
                "Ngũ Độc giáo tuy thuộc tà phái nhưng xưa nay có tiếng trong giới võ lâm, ta nghĩ việc này không liên quan đến họ. Thiếu hiệp thử đến Ngũ Độc giáo hỏi giáo chủ Bạch Doanh Doanh xem sao?",
                "Hai giáo phái này chẳng có quan hệ gì, ngược lại còn là đối thủ, Xi Hỏa giáo còn trộm cách luyện độc của Ngũ Độc giáo ư? Không có liên quan gì với nhau thì tốt rồi. Ta đã cho người đi thăm dò tình hình của Xi Hỏa giáo, chắc cũng sắp về rồi.", new List<QuestStep>
            {
                Talk(BACH, "Hỏi ta về Xi Hỏa giáo? Cao Thăng Tuyền vẫn còn nghi ngờ ta sao? Ông ta đường đường là Quốc công Đại Lý mà việc cỏn con này cũng quản không nổi? Thôi được, ta đang cần 20 hạt độc chủng của Thực Nhân Thảo để tinh luyện độc dược, ngươi đến tầng 2 Mê cung của bổn giáo đem về đây đã."),
                Collect("jx419", "jxm_1103", "Độc chủng", 20, 0.5, "Đã thu thập đủ 20 hạt, quay về gặp Bạch Doanh Doanh."),
                Talk(BACH, "Thật tốt quá! Nhưng có việc còn gấp hơn. Gần đây Ngự Độc Âm Cơ đến tầng 2 Mê cung thu thập độc vật, còn bắt dân làng đến để luyện độc. Ngươi đi tiêu trừ tên này giúp ta, xong việc ta sẽ nói cho nghe.", 12),
                Boss("jx419", "jxm_1103", "Ngự Độc Âm Cơ", "Đã thu phục Ngự Độc Âm Cơ, trở về hồi báo Bạch Doanh Doanh."),
                Talk(BACH, "Ngự Độc Âm Cơ chính là người của Xi Hỏa giáo. Nếu ta có dính líu với Xi Hỏa giáo thì lẽ nào lại sai ngươi đi giết hắn? Xi Hỏa giáo phản loạn là vì muốn thay hoàng đế. Ngươi về hỏi Cao Thăng Tuyền cho rõ, nhân tiện báo với ông ấy rằng cách phối độc dược của Khôi Lỗi Độc Nhân đã bị Xi Hỏa giáo đánh cắp.", 16),
            }, 1),

            // ---------- Đoạn 3 (biến 1303, 1304, 1305, cấp trên 51): Vũ Lăng sơn ----------
            // lv20 task_008_00 tới task_011_00: chọn chân núi (10 Bạch giáo đồ, 10 Hắc giáo đồ) hay trên núi (15 Xích giáo đồ); trả Level_35 xn_step_1
            // (8) và vũ khí cấp 40
            Q("tqc4", "tqc3", CAO, null, "Vũ Lăng sơn", 52, 8,
                "Có chuyện gấp lại phải nhờ thiếu hiệp. Xi Hỏa giáo lại hoạt động ở Vũ Lăng sơn, sát hại vô số thảo dân. Vũ Lăng sơn không thuộc Đại Lý mà là đất Đại Tống, triều đình biết được e rằng không hay, chi bằng thiếu hiệp đến đó đánh đuổi bọn chúng. Lần này giáo đồ chia làm hai nơi: dưới chân núi có Bạch giáo đồ và Hắc giáo đồ, trên núi có Xích giáo đồ và Xi Hỏa Đao khách. Thời gian không nhiều, thiếu hiệp chọn một nơi, nơi kia ta sẽ phái người đến sau.",
                "Đa tạ thiếu hiệp! Lần này Xi Hỏa giáo tác loạn có phải liên quan đến hoàng đế mới không thì ta cũng không rõ. Đại Lý có lục đại gia tộc, chuyện này có thể dính tới Xi Hỏa giáo, thiếu hiệp thử tìm hiểu xem.", new List<QuestStep>
            {
                new QuestStep
                {
                    Kind = "choose", Npc = CAO, Need = 1, Say = "Thiếu hiệp đến chân núi Vũ Lăng thì đánh 10 tên Xi Hỏa Bạch giáo đồ và 10 tên Xi Hỏa Hắc giáo đồ. Lên Vũ Lăng sơn thì đánh 15 tên Xi Hỏa Xích giáo đồ là được!",
                    Opts = new List<QuestOpt>
                    {
                        new QuestOpt { Id = OPT_CHAN, Label = "Đến chân núi Vũ Lăng", Say = "Đánh bại 10 tên Xi Hỏa Bạch giáo đồ và 10 tên Xi Hỏa Hắc giáo đồ." },
                        new QuestOpt { Id = OPT_NUI, Label = "Lên Vũ Lăng sơn", Say = "Đánh bại 15 tên Xi Hỏa Xích giáo đồ." },
                    },
                },
                Kill("jx405", "jxm_1106", 10, "Đã đánh bại 10 tên Xi Hỏa Bạch giáo đồ.", OPT_CHAN),
                Kill("jx405", "jxm_1105", 10, "Giáo đồ còn lại quát: \"Đừng xen vào việc của Xi Hỏa giáo ta!\" Hỏi chuyện hoàng tử lên ngôi thì chúng chỉ đáp: \"Không liên quan gì đến ngươi.\" Hay là quay về gặp Cao Thăng Tuyền.", OPT_CHAN),
                Kill("jx406", "jxm_1107", 15, "Giáo đồ còn lại quát: \"Đừng xen vào việc của Xi Hỏa giáo ta!\" Hỏi chuyện hoàng tử lên ngôi thì chúng chỉ đáp: \"Không liên quan gì đến ngươi.\" Hay là quay về gặp Cao Thăng Tuyền.", OPT_NUI),
            }, 2),

            // ---------- Đoạn 4 (biến 1303, 1306, cấp 35): lục đại gia tộc, Miêu Lĩnh ----------
            // Bách Hiểu Sinh task_100_00 tới task_100_20: Level_40 xn_step_1 (8); Triệu Diên Niên (trigger Zhaoyannian_Talk_02): Level_40 xn_step_2 (12);
            // Tộc trưởng Miêu Lĩnh (162,196) đòi hạ Miêu Lĩnh Dũng Sĩ (165,187), lv40 task_002_00: Level_40 xn_step_3 (16); trả ở Triệu Diên Niên
            // (Zhaoyannian_Talk): Level_40 xn_step_4 (8) và áo cấp 44
            Q("tqc5", "tqc4", CAO, TRIEU, "Lục đại gia tộc", 35, 8,
                "Nghe nói Đại Lý có lục đại gia tộc, việc lần này có thể liên quan đến Xi Hỏa giáo nhưng ta cũng không tiện nói rõ. Thiếu hiệp đến Biện Kinh hỏi Bách Hiểu Sinh xem.",
                "Xi Hỏa giáo tác loạn vì muốn truất ngôi đương kim hoàng thượng, ngoài ra còn gì nữa thì ta cũng không rõ. Ngươi đến Đại Lý hỏi những người Hán ở đó, may ra có chút manh mối. (Người Hán ở Đại Lý… xem ra phải tìm Trịnh Quán Chi rồi.)", new List<QuestStep>
            {
                Talk(BHS, "Đại Lý có sáu tộc lớn gọi là lục đại gia tộc: Trịnh, Dương, Triệu, Đổng, Cao và Đoàn; Đoàn gia là hoàng tộc. Cuối nhà Đường, Nam Chiếu suy yếu, gian thần Trịnh Mãi Tư đoạt ngôi lập Đại Trường Hòa, rồi các quý tộc thay nhau đảo chính, cuối cùng Đoàn Tư Bình lập nên nước Đại Lý. Cao gia và Đổng gia là gia tộc mới, quốc sư đương triều Đổng Già La thuộc họ Đổng. Còn Trịnh thị bị diệt vong từ trước khi Đại Lý thành lập, nên thực ra chỉ còn năm nhà. Chuyện Xi Hỏa giáo thì ta không rõ, ngươi đến hỏi Triệu Diên Niên xem!", 8),
                Talk(TRIEU, "Đương triều hoàng đế Đại Lý là Đoàn Tư Thông, cách hoàng đế khai quốc Đoàn Tư Bình đến ba đời. Trước khi băng hà, Đoàn Tư Thông để lại thánh chỉ truyền ngôi cho một trong ba vị hoàng tử, nhưng cả ba đều muốn tranh ngôi báu. Hoàng tử cả mất tích, nhị hoàng tử phản loạn, cuối cùng Tam Hoàng tử Đoàn Tố Khánh lên ngôi. Muốn tìm manh mối về Xi Hỏa giáo thì đến hỏi Tộc trưởng Miêu Lĩnh, lão ta trước đây có qua lại với chúng.", 12),
                Talk(TOC_TRUONG, "Ngươi là ai? Cao Quốc công phái đến hỏi về Xi Hỏa giáo à? Ta biết rất rõ về giáo phái này, nhưng xem ngươi có bản lĩnh gì đã! Thắng được Miêu Lĩnh đệ nhất dũng sĩ ở đây thì ta sẽ nói cho ngươi nghe."),
                Boss("jx408", "jxm_1113", "Miêu Lĩnh Dũng Sĩ", "Đã đánh bại Miêu Lĩnh Dũng Sĩ, quay về gặp Tộc trưởng Miêu Lĩnh."),
                Talk(TOC_TRUONG, "Quả là có bản lĩnh. Phản loạn ư? Ta không nghĩ vậy. Xi Hỏa giáo tôn thờ đại thần Xi Vưu nên không mấy thiện cảm với con cháu Viêm Hoàng các ngươi, song nguyên tắc của giáo rất nghiêm khắc. Lần này Xi Hỏa giáo nổi lên là muốn lật đổ hoàng đế, lập lại một đế chế. (Hay là quay lại tìm Triệu Diên Niên.)", 16),
            }, 2),

            // ---------- Đoạn 5 (biến 1307, 1308, cấp 45 rồi 50): Yến Tử động ----------
            // lv10 task_004_00 tới task_007_00: 10 da hươu từ Miêu Lĩnh Hộ ấn ở Yến Tử động 1 (30%), Level_45 xn_step_1 (12) kèm Tín tiêu; thổi Tín
            // tiêu ở Yến Tử động 1 gọi Miêu Lĩnh Lực Sĩ (cấp 50), hạ lấy mật thư; trả Level_45 xn_step_2 (20) và vũ khí cấp 46
            Q("tqc6", "tqc5", TRINH, null, "Tín sứ Miêu Lĩnh", 45, 20,
                "Thiếu hiệp đến thật đúng lúc! Mấy hôm trước ta nghe một thương nhân nói Xi Hỏa giáo thuộc người Ô Man, đối lập với Bạch tộc, mà Đại Lý lại do tổ tiên Bạch tộc gây dựng. Nghe nói tín sứ Miêu Lĩnh ở Yến Tử động tầng 1, muốn biết Miêu Lĩnh và Xi Hỏa giáo có quan hệ gì thì chỉ còn cách cướp thư, nhưng đừng làm hại tính mạng chúng. Trước tiên thiếu hiệp đến Yến Tử động tầng 1 tìm 10 tấm da hươu, ta sẽ làm giúp một cái tín tiêu của Miêu Lĩnh.",
                "Quả nhiên Miêu Lĩnh và Xi Hỏa giáo có quan hệ với nhau, nhưng trong thư viết gì ta cũng không hiểu. Để ta tìm người dịch đã, có tin gì sẽ báo thiếu hiệp sau.", new List<QuestStep>
            {
                Collect("jx420", "jxm_1114", "Da hươu", 10, 0.3, "Đã tìm đủ 10 tấm da hươu, quay về gặp Trịnh Quán Chi."),
                Talk(TRINH, "Tốt quá, ta làm tín tiêu ngay đây, thiếu hiệp đợi một lát… Xong rồi. Thiếu hiệp đến Yến Tử động tầng 1 thổi tín tiêu này lên, tín sứ Miêu Lĩnh sẽ xuất hiện ngay. Nhưng phải cẩn thận!", 12),
                Boss("jx420", "jxm_1115", "Miêu Lĩnh Lực Sĩ", "Tiếng tín tiêu vang lên, Miêu Lĩnh Lực Sĩ xuất hiện. Đánh bại hắn, lấy được một bức thư, đem về cho Trịnh Quán Chi."),
            }, 2),
            // lv10 task_008_00, lv50 task_000_00 tới task_001_00, lv40 task_004_00 tới task_006_01, lv10 task_010_00: Trần Lập Hoành (183,177) đòi 10 bội
            // đao từ Miêu Lĩnh Thổ ty ở Yến Tử động 2 (30%), Level_50 xn_step_1 (16); Tộc trưởng Miêu Lĩnh Level_50 xn_step_2 (8) rồi đòi lệnh bài từ
            // Miêu Lĩnh Thủ Lĩnh (196,216), Level_50 xn_step_3 (12); trả ở Trịnh Quán Chi Level_50 xn_step_4 (20) và vũ khí cấp 52
            Q("tqc7", "tqc6", TRINH, null, "Mục đích của Xi Hỏa giáo", 50, 20,
                "Thiếu hiệp yên tâm, ta không đọc được bức thư nhưng biết một người đọc được: Trần Lập Hoành, gốc người Hán nhưng ở Đại Lý đã lâu nên hiểu tiếng nơi này. Ông ấy ở phía bắc thành Đại Lý.",
                "Tộc trưởng nói Xi Hỏa giáo không chống mà còn muốn giúp hoàng đế ư? Ta nghe nói Đoàn thị mang cả dòng máu Ô Man lẫn Bạch tộc, nên Xi Hỏa giáo không vì chuyện bộ tộc mà làm loạn. Họ bảo ngươi đến hỏi Cao Quốc công? Vậy mau đi đi, Quốc công Cao Thăng Tuyền ở ngay trong thành Đại Lý.", new List<QuestStep>
            {
                Talk(TRAN_LH, "Có phải Trịnh Quán Chi nhờ thiếu hiệp điều tra quan hệ giữa Miêu Lĩnh và Xi Hỏa giáo? Ta cũng đang có chuyện muốn nhờ. Bọn Thổ ty ở Miêu Lĩnh ngày càng tác loạn, cướp bóc, ức hiếp thảo dân, mấy huynh đệ của ta cũng bị chúng bức chết. Thiếu hiệp đến Yến Tử động tầng 2 giết bọn Thổ ty, đem 10 thanh bội đao về đây báo thù cho các huynh đệ ấy."),
                Collect("jx421", "jxm_1116", "Bội đao", 10, 0.3, "Đã lấy được 10 thanh bội đao, quay về gặp Trần Lập Hoành."),
                Talk(TRAN_LH, "Đúng là bội đao của bọn Thổ ty, đa tạ thiếu hiệp. Còn bức thư: đây là thư Tộc trưởng Miêu Lĩnh gửi Xi Hỏa giáo, nói rằng thế lực của Xi Hỏa giáo giờ rất mạnh, đã khiến nhân sĩ võ lâm chú ý, nhất cử nhất động nên thận trọng. Thiếu hiệp nên đến Miêu Lĩnh tìm Tộc trưởng.", 16),
                Talk(TOC_TRUONG, "Lại hỏi về Xi Hỏa giáo? Được thôi, nhưng ngươi phải giúp ta một việc đã. Mấy ngày trước bọn Thổ ty đến đây làm loạn, cướp mất Miêu Lĩnh lệnh bài của ta. Ngươi đến Yến Tử động tầng 2 đánh bại tên đầu lĩnh, đem lệnh bài về đây.", 8),
                Boss("jx421", "jxm_1116", "Miêu Lĩnh Thủ Lĩnh", "Đã lấy được Miêu Lĩnh lệnh bài, về gặp Tộc trưởng Miêu Lĩnh."),
                Talk(TOC_TRUONG, "Ngươi quả rất có bản lĩnh, muốn hỏi gì thì hỏi đi. Đại Lý do Bạch tộc kiến lập, nhưng Đoàn Tư Bình, vị hoàng đế khai quốc, mang dòng máu của cả hai bộ tộc, nên Xi Hỏa giáo không vì chuyện đối lập đó mà tác loạn. Không phải lật đổ, ngược lại còn ủng hộ. Ngươi đến Đại Lý hỏi Cao quốc công thì khắc biết. (Xem ra lão cũng chẳng biết thêm gì, phải về hỏi Trịnh cô nương thôi.)", 12),
            }, 2),

            // ---------- Đoạn 6 (biến 1309, cấp 54): Phụng Nhãn động ----------
            // lv20 task_013_00 tới task_016_00: 10 nanh Tử Dạ Hổ, 10 lông Bạch Đầu Điêu ở Phụng Nhãn động (40% mỗi loại), Level_55 xn_step_1 (8); Mạc
            // Tam ở Tương Dương làm Phụng Hoàng Linh (trigger MoSan_Talk); gọi và hạ Phụng Hoàng (cấp 60) ở Phụng Nhãn động; trả Level_55 xn_step_2 (24)
            // và mũ cấp 55. Server cho Phụng Hoàng Linh 30 phút, ở đây không tính giờ
            Q("tqc8", "tqc7", CAO, null, "Phụng Hoàng Linh", 54, 24,
                "Thiếu hiệp đã biết hết cả rồi. Lúc hoàng đế mới đăng quang, cả Đại Lý hỗn loạn một trận: ba vị hoàng tử chẳng ai nhường ai, cuối cùng Tam Hoàng tử lên ngôi, còn Xi Hỏa giáo thì muốn đòi ngôi lại cho Nhị Hoàng tử. Muốn thảo phạt Xi Hỏa giáo và Nhị Hoàng tử phải có thế lực vững chắc đã. Phụng Hoàng, biểu tượng của Xi Hỏa giáo, đã xuất hiện ở Phụng Nhãn động, không thể để giáo phái này bành trướng! Thiếu hiệp đến Phụng Nhãn động thu thập 10 nanh Dạ Hổ và 10 lông Bạch Đầu Điêu.",
                "Thiếu hiệp quả là tuổi trẻ tài cao, giang hồ lại thêm một nhân tài. Quốc sư Đổng Già La ở Đại Lý lại gặp chuyện, thiếu hiệp mau đến đó đi!", new List<QuestStep>
            {
                Collect("jx414", "jxm_1118", "Nanh Tử Dạ Hổ", 10, 0.4, "Đã tìm được 10 nanh Dạ Hổ."),
                Collect("jx414", "jxm_1117", "Lông Bạch Đầu Điêu", 10, 0.4, "Đã tìm được 10 lông Bạch Đầu Điêu, quay về gặp Cao Thăng Tuyền."),
                Talk(CAO, "Vật phẩm đã đủ. Phiền thiếu hiệp đem đến Tương Dương nhờ Mạc Tam chế tạo Phụng Hoàng Linh, dùng nó để gọi Phụng Hoàng ra. Nhớ gửi bồ câu báo cho ông ấy trước.", 8),
                Talk(MAC_TAM, "Đến nhờ ta chế tạo Phụng Hoàng Linh à? Đợi một lát nhé… Xong rồi! Nhưng Phụng Hoàng Linh này rất mau mất tác dụng, hãy mau đến Phụng Nhãn động gọi ra và đánh bại Phụng Hoàng!"),
                Boss("jx414", "jxm_1117", "Phụng Hoàng", "Phụng Hoàng Linh gọi được Phụng Hoàng. Diệt được Phụng Hoàng, quay về gặp Cao Thăng Tuyền."),
            }, 2),
        };

        /// <summary>
        /// NPC chuỗi cần mà dữ liệu bản đồ chưa có (đứng ngoài thành, ở map môn phái và map dã ngoại): chỗ đứng theo bảng NPC của client
        /// (Jx2Npcs.TOWN 白莹莹 ở map 407, 苗岭首领 ở map 408) đổi bằng Tools/Jx2Gen/npc_spot.py. Model là model đã nhập: Tộc trưởng chép kiểu
        /// hiển thị game gán cho 苗岭首领; client không có kiểu hiển thị riêng cho 白莹莹 (game gán tạm 江湖豪杰, nam) nên dùng 侠女 như 王瑾
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = BACH, Name = "Bạch Doanh Doanh", Role = null, Map = "jx407", X = 141.5, Y = 139.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_015_015_015a:60", Scale = 1 }, Hint = "Giáo chủ Ngũ Độc" }, // 白莹莹 (201,198), model 侠女
            new NpcDef { Id = TOC_TRUONG, Name = "Tộc trưởng Miêu Lĩnh", Role = null, Map = "jx408", X = 170.5, Y = 258.5, Look = new Look { Body = "human", Model = "jx2:enemy_176_176_176a:60", Scale = 1 } }, // 苗岭族长, chỗ 苗岭首领 (162,196)
        };
    }
}
