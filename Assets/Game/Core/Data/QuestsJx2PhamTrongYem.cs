// Chuỗi Phạm Trọng Yêm của thế giới JX2 (nhánh 1A, thư thứ ba của Triệu Diên Niên; docs/thiet-ke/nhiem-vu-jx2.md mục 6), dựng theo server JX2
// gốc: script/task/world/lizhi_成都 (biến 120–123) và lizhi_江津村 (biến 150), NPC ở script/中原*/…/npc/, mục tiêu giết ở settings/trigger/kill.txt
// dòng 513–517, 546–559. Mỗi việc ở đây là một nhóm khóa kinh nghiệm của server (baifangfanzhongyan, nenglishilian, zhengyishilian…); mỗi
// lần server gọi GivePlayerAward là một lần danh vọng đặt đúng chỗ: giữa việc thì ở bước (QuestStep.Fame), lúc trả thì ở QuestDef.FameFix.
// Danh vọng = Reputation_Award_List[cấp][độ khó] × 4 (script/task/world/task_award.lua dòng 1942): đoạn Thành Đô 88 (7 lần), đoạn Giang Tân
// Thôn 428 (24 lần), cộng 516. Kinh nghiệm, tiền, đồ theo luật chung của việc JX2 (Quests, QuestsJx2.LETTER_XP, GOLD_K).
// Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World trong phần khởi tạo (QuestsJx2 nối danh sách này lúc khởi tạo, World đọc QuestsJx2.NPCS).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2PhamTrongYem
    {
        /// <summary>Danh vọng cả chuỗi theo server (88 ở Thành Đô, 428 ở Giang Tân Thôn): test so tổng</summary>
        public const double FAME_TOTAL = 516;

        // NPC có sẵn trong dữ liệu thành: Triệu Diên Niên (Biện Kinh), Thái thú và bốn nạn dân Giáp, Ất, Bính, Đinh (Thành Đô)
        const string TRIEU = "jx200_27", THAI_THU = "jx300_39", GIAP = "jx300_31", AT = "jx300_32", BINH = "jx300_33", DINH = "jx300_34";
        // NPC dựng thêm (NPCS bên dưới), đứng đúng map và chỗ của server
        public const string PHAM = "jx304_pham", GIA_CAT = "jx304_giacat", DUONG_KY = "jx305_duongky", HONG_THAT = "jx209_hongthat",
            DE_TU = "jx209_detu", LONG = "jx209_longtaithien", VO_DANH = "jx204_vodanh", PHUONG_TRUONG = "jx204_phuongtruong",
            TONG_GIANG = "jx208_tonggiang", TRAN = "jx309_tranphiduong";

        static QuestStep Talk(string npc, string say, double fame = 0) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say, Fame = fame };
        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Hái, nhặt vật đặt quanh bãi quái near (bước điều tra)</summary>
        static QuestStep Hai(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        /// <summary>Người của server đổi sang đánh (Tống Vạn, Lý Lập, Cố Đại Tẩu, Trần Phi Dương): thủ lĩnh hiện ra ở bãi mob, khuôn là quái của bãi</summary>
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        /// <summary>Nộp need món hàng item (c.Mats) cho NPC</summary>
        static QuestStep Give(string npc, string item, double need, string say = null, double fame = 0) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say, Fame = fame };
        /// <summary>Một việc của chuỗi; fame là danh vọng server lúc trả (0 vẫn là số cố định, không vào lượt chia SplitQuestFame)</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double lvl, double fame, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "arc", Arc = QuestsJx2.ARC1, After = after, Name = name, Giver = giver, To = to, Lvl = lvl, FameFix = fame, Text = text, Done = done, Steps = steps, ItemQ = itemQ };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Thành Đô (lizhi_成都): Phạm Trọng Yêm thử lòng người đưa thư ----------
            // Thư thứ ba (teach_main.lua task_024_01; server Dã Tẩu đưa cả ba thư, ở đây Triệu Diên Niên trao như b1, b2). Trả: Level_10 easy, 0 danh vọng
            Q("b3", "tt7", TRIEU, PHAM, "Thư gửi Phạm Trọng Yêm", 10, 0,
                "Lão phu lo các nơi xảy ra biến cố nên muốn liên lạc vài vị. Phạm Trọng Yêm là văn quan, hiện ở Nam Thành Đô. Chỉ cần mang thư này đến tận tay ông ấy là được, đi đường cẩn thận.",
                "Tái hạ thu lai phong cảnh dị, Hành dương nhạn khứ vô lưu ý... Thư của Triệu Diên Niên? Tô Hàng mượn danh chở Hoa Thạch Cương để đưa mảnh Sơn Hà Xã Tắc vào cung, đám người Lương Sơn lại bày mưu cướp. Chuyện này không đơn giản! Phạm mỗ đang có chút chuyện muốn nhờ thiếu hiệp giúp.",
                new List<QuestStep>()),
            // Năng lực thí luyện, Chính nghĩa thí luyện 1 (task_two_*, task_three_00_01): xương sói 35%, Tử Tinh hoa 20%; Level_14 easy ở Đường Kỵ, Level_14 hard + mũ lúc trả
            Q("p1", "b3", PHAM, null, "Lang Cốt tửu", 12, 20,
                "Phạm mỗ có nhờ Đường Kỵ ở Đường Môn làm giúp Lang Cốt tửu, không biết xong chưa? Phiền thiếu hiệp đến đó xem thử, rồi mang rượu về đây.",
                "Rượu ngon! Rượu ngon! Lang Cốt tửu của Đường Môn quả danh chấn thiên hạ. Thiếu hiệp giúp Phạm mỗ thêm một lần nữa được không?", new List<QuestStep>
            {
                Talk(DUONG_KY, "Dạo này Đường phủ bận nhiều việc nên quên mất chuyện Lang Cốt tửu. Thiếu hiệp giúp ta tìm 10 Thổ Lang cốt và 10 Thanh Lang cốt được không?"),
                Collect("jx305", "jxm_331", "Thổ Lang cốt", 10, 0.35, "Đủ 10 Thổ Lang cốt từ bầy sói xám quanh Đường Môn."),
                Collect("jx305", "jxm_332", "Thanh Lang cốt", 10, 0.35, "Đủ 10 Thanh Lang cốt từ bầy sói xanh."),
                Talk(DUONG_KY, "Nhưng muốn làm Lang Cốt tửu còn cần 8 đóa Tử Tinh hoa. Bách Nhật Tiễn ở gần Đường Môn có loại hoa này, thiếu hiệp giúp ta nhé!", 4),
                Collect("jx305", "jxm_78", "Tử Tinh hoa", 8, 0.2, "Bách Nhật Tiễn tuy lợi hại nhưng không làm khó được thiếu hiệp. Đủ 8 đóa Tử Tinh hoa."),
                Talk(DUONG_KY, "Võ công của thiếu hiệp quả nhiên cao cường. Lang Cốt tửu đây, phiền thiếu hiệp mang cho Phạm tiên sinh."),
            }, 1),
            // Chính nghĩa thí luyện 2 (task_three_02, 03): thái thú mua chuộc, người chơi từ chối; Level_16 hell lúc trả
            Q("p2", "p1", PHAM, null, "Thái thú Thành Đô", 14, 28,
                "Thái thú Thành Đô muốn tìm Phạm mỗ, phiền thiếu hiệp đến đó một chuyến.",
                "Thiếu hiệp tính khí thẳng thắn. Bản đồ Sơn Hà Xã Tắc liên quan tới vận mệnh quốc gia, Phạm mỗ phải kiểm tra thiếu hiệp: đi tìm Lang Cốt tửu để thử lòng kiên nhẫn, tìm thái thú để hiểu phẩm chất. Thiếu hiệp quả nhiên là người ngay thẳng, không màng danh lợi, thật đáng khâm phục!", new List<QuestStep>
            {
                Talk(THAI_THU, "Haha! Vị hậu bối này có muốn ra sức giúp triều đình không? Lão già Phạm Trọng Yêm không nể mặt bổn quan mà còn lăng mạ, ngươi hủy hoại danh tiếng của hắn thì công danh bổng lộc, vinh hoa phú quý cả đời hưởng không hết... Ngươi đã quyết thì đi đi!"),
            }),
            // Cái Bang chi hành 1, 2, 3 (task_four_*): tín vật cho Hồng Thất (Level_18 easy), hành lý 10% từ Trộm vặt, Phi tặc (Level_18 easy ở đệ tử),
            // thư của Hồng Thất về cho Phạm Trọng Yêm (Level_18 hell lúc trả)
            Q("p3", "p2", PHAM, null, "Tai mắt Cái Bang", 16, 28,
                "Cái Bang tai mắt nhiều, lão có viết thư nhờ đệ tử Cái Bang dò la tin tức. Xin giúp ta mang tín vật này đến Cái Bang tìm Hồng Thất.",
                "Thì ra còn bí mật bên trong. Tây Hạ Nhất Phẩm Đường là tổ chức gián điệp của nước Tây Hạ, phụ trách phá hoại ở phía tây; chúng đã mật báo cho Lương Sơn rằng trong Hoa Thạch Cương có bản đồ Sơn Hà Xã Tắc. Nhưng Tống Giang tuy là thủ lĩnh sơn tặc mà chính trực, có lòng yêu nước, không thể nào cấu kết với người Tây Hạ.", new List<QuestStep>
            {
                Talk(HONG_THAT, "Thiếu hiệp đến vì chuyện của Phạm tiên sinh phải không? Ta đã cho đệ tử Cái Bang đến phân đà Thành Đô dò la, hiện vẫn chưa về. Ngươi giúp ta khai thông con đường đó được không?", 4),
                Talk(DE_TU, "Ài! Không phải ta không muốn về, mà là... mấy hôm trước đi ngang Lương Sơn Bạc bị đám sơn tặc phục kích, may chạy thoát nhưng hành lý đã bị chúng lấy mất."),
                Collect("jx209", "jxm_61", "Hành lý của đệ tử Cái Bang", 1, 0.1, "Tìm thấy hành lý của đệ tử Cái Bang trong tay bọn trộm vặt."),
                Talk(DE_TU, "Đúng là hành lý của ta! Đa tạ thiếu hiệp, ta lập tức về gặp sư thúc đây. Không lo sư thúc khiển trách nữa rồi!", 4),
                Talk(HONG_THAT, "Đệ tử dò la tin tức đã về, đa tạ thiếu hiệp dọc đường giúp đỡ. Hiện Thành Đô đang náo loạn, phiền thiếu hiệp mang thư này về cho Phạm tiên sinh."),
            }),
            // Bái phỏng Gia Cát Kỳ 1 (task_four_0607_01 → lizhi_江津村 task_01_*): đưa tín vật, không có bước; Level_20 hard lúc trả
            Q("p4", "p3", PHAM, GIA_CAT, "Tìm Gia Cát Kỳ", 18, 20,
                "Sự việc hệ trọng! Xin mang tín vật này đi tìm Gia Cát Kỳ, ông ấy đứng ở cổng sang Giang Tân Thôn.",
                "Thiếu hiệp có biết Trường Ca Môn không? Đó là tổ chức do nguyên lão khai quốc nhà Tống sáng lập. Mấy hôm trước Công Tôn Thư phát hiện cửa động Phong Ma đã mở, yêu ma nhân cơ hội ra ngoài hại người, lão phu cùng một số đệ tử phải đến đó bày trận. Nhưng thiếu hiệp không phải lo, lão phu sẽ giới thiệu một người nhất định giúp được.",
                new List<QuestStep>()),

            // ---------- Giang Tân Thôn (lizhi_江津村): đi tìm Trần Phi Dương ----------
            // Bái phỏng Gia Cát Kỳ 2, Cái Bang đường chủ 1, 2 (task_02 tới task_05): Level_20 normal khi nạn dân Giáp đòi rượu, Level_20 normal khi
            // nộp rượu (server kiểm đủ 20 bình, Giáp giữ 5, mỗi nạn dân khác 5), Level_20 hard + áo lúc trả
            Q("p5", "p4", GIA_CAT, GIAP, "Thiêu tửu cho nạn dân", 20, 20,
                "Người này tên Trần Phi Dương, đệ tử sáu túi của Cái Bang, cương nghị quyết đoán, rất có nghĩa khí. Thiếu hiệp hãy mang bức thư này đến Thành Đô tìm Nạn dân Giáp, người này sẽ dẫn đi gặp Trần Phi Dương.",
                "Mấy hôm rồi không gặp Trần đà chủ, nghe đâu đà chủ đến Kiếm Các Thục đạo, thiếu hiệp thử đến đó tìm xem!", new List<QuestStep>
            {
                Talk(GIAP, "Ta không biết chữ, xem thiếu hiệp hiền lành chắc không gạt ta, nhưng hiện ta đang thèm rượu. Thiếu hiệp tìm giúp ta 20 bình Thiêu tửu được không?", 12),
                Give(GIAP, "thieu_tuu", 5, "Nhìn mấy bình rượu này làm ta nhớ mấy huynh đệ cùng hoạn nạn. Ta giữ 5 bình, thiếu hiệp đem số còn lại chia cho các huynh đệ ấy giúp ta, mỗi người 5 bình.", 12),
                Give(AT, "thieu_tuu", 5, "Rượu ngon quá! Nhất định là Thiêu tửu! Ở đây có 5 bình, từ từ uống thôi."),
                Give(BINH, "thieu_tuu", 5, "Không rượu, không bánh ngô, sao sống đây! Ha ha, 5 bình Thiêu tửu, cạn vài chung mới được!"),
                Give(DINH, "thieu_tuu", 5, "(Ực... ực...) Thú vị nhỉ!"),
            }, 1),
            // Liệu thương chi dược 1, 2 (task_06, task_07): Level_24 normal khi gặp Trần Phi Dương, 10 hổ cốt 20% từ Hổ, Level_24 hard lúc trả
            Q("p6", "p5", GIAP, TRAN, "Hổ cốt trị thương", 22, 20,
                "Trần đà chủ ở Kiếm Các Thục đạo. Thiếu hiệp cứ mang thư của Gia Cát tiền bối tới, đà chủ xem là hiểu.",
                "Xem ra võ công thiếu hiệp không tồi, đúng là hậu sinh khả úy. Có hổ cốt ta chỉ cần dưỡng thương vài ngày là khỏi. Lương Sơn cao thủ như mây, sau này hãy đến đó một chuyến.", new List<QuestStep>
            {
                Talk(TRAN, "(Đọc xong, vẻ mặt thay đổi hẳn) Ta cũng đang phiền chuyện này. Ý chí của thiếu hiệp thật đáng khâm phục. Ta định xuống núi giúp một tay nhưng bị bọn yêu ma trong Kim Quang động đả thương, đi đứng bất tiện. Thiếu hiệp tìm giúp ta 10 cái hổ cốt được không?", 12),
                Collect("jx204", "jxm_28", "Hổ cốt", 10, 0.2, "Đủ 10 hổ cốt cho Trần Phi Dương."),
            }),
            // Hoang dã oan hồn 1, 2 (task_08, task_09): pháp khí là Tỏa Yêu Chung, Level_26 normal khi Gia Cát Kỳ nhận; có chuông thì mỗi Hủ thi,
            // Hành thi cho một oan hồn; Level_26 hard + mũ lúc trả
            Q("p7", "p6", TRAN, GIA_CAT, "Tỏa Yêu Chung", 25, 20,
                "Đây là pháp khí ta lấy được trong Kim Quang động, xin mang về cho Gia Cát Kỳ trừ yêu. Nếu có tin tức thì lập tức đến Kiếm Các Thục đạo hội ngộ với các huynh đệ!",
                "Hừm... Thiếu hiệp có biết các thây ma, cương thi này đều là dân làng chết không được siêu thoát hóa thành không? Ta không nhẫn tâm hủy chúng. Nghe nói cao tăng Thiếu Lâm có thể dùng Phật pháp siêu độ cho các hồn ma.", new List<QuestStep>
            {
                Talk(GIA_CAT, "Để ta xem tiểu tử Phi Dương tìm được bảo bối gì? Khá lắm! Không ngờ hắn tìm được Tỏa Yêu Chung, loại chuông Trương Thiên Sư dùng nhốt các hồn ma. Thiếu hiệp dùng nó thu 25 oan hồn Hủ thi và 15 oan hồn Hành thi ở Giang Tân Thôn. Nếu năng lực không đủ, có thể đến Giang Tân Thôn tìm Trương Đình nghĩ cách.", 12),
                Collect("jx306", "jxm_146", "Oan hồn Hủ thi", 25, 1, "Tỏa Yêu Chung đã nhốt đủ 25 oan hồn Hủ thi."),
                Collect("jx306", "jxm_147", "Oan hồn Hành thi", 15, 1, "Tỏa Yêu Chung đã nhốt đủ 15 oan hồn Hành thi."),
            }, 1),
            // Thiếu niên vãng sự 1, 2, 3 (task_10 tới task_12): Level_28 normal khi gặp Vô Danh Tăng, 5 đóa Vọng Giang Hồng (server: giết hoa, 40%;
            // map của game không có bãi hoa nên hái quanh bãi Hủ thi), Level_28 normal khi nộp hoa, Level_28 hard lúc trả (siêu độ xong)
            Q("p8", "p7", GIA_CAT, VO_DANH, "Siêu độ oan hồn", 27, 20,
                "Thiếu hiệp quả là từ bi, sau này sẽ gặp điều lành! Giờ nhờ thiếu hiệp mang oan hồn đến Thiếu Lâm một chuyến, tìm cao tăng siêu độ.",
                "Oan hồn bên trong đã được siêu thoát, quả thật công đức vô lượng. Thành Đô xảy ra biến cố lớn như vậy, Thiếu Lâm không thể đứng nhìn. Thí chủ yên tâm, lão nạp sẽ nói lại với Phương Trượng lưu ý chuyện này. A Di Đà Phật!", new List<QuestStep>
            {
                Talk(VO_DANH, "Thí chủ xin dừng bước! Nơi đây cho các cao tăng tu luyện, không nên mang hồn ma vào... Đám oan hồn kia đã chết nhưng không thể giải thoát. Thí chủ giao Tỏa Yêu Chung cho bần tăng, ta sẽ có cách giúp chúng siêu thoát. Thí chủ hãy đến Giang Tân Thôn tìm di vật để giải thoát cho oan hồn, bất cứ thứ gì ở Giang Tân Thôn cũng được.", 12),
                Hai("jx306", "Vọng Giang Hồng", 5, "jxm_146", "Hái đủ 5 đóa Vọng Giang Hồng, loài hoa đỏ rất đẹp của Giang Tân Thôn."),
                Talk(VO_DANH, "Ta sẽ đem Tỏa Yêu Chung và Vọng Giang Hồng đặt dưới tháp, các đệ tử sẽ niệm kinh siêu thoát oan hồn. Bần tăng nghe nói Tỏa Yêu Chung mất tích trong cuộc chiến chánh tà, thì ra là nhờ Trần Phi Dương. Phi Dương từ nhỏ mất song thân, được Huyền Từ đại sư mang về Thiếu Lâm nuôi dưỡng, về sau được Long Tại Thiên bang chủ Cái Bang thu làm đệ tử, truyền dạy võ công. Thời gian không còn nhiều, thí chủ ở đây đợi ta mang chuông về.", 12),
            }),
            // Mật tín nghi vân 1, 2 (task_13, task_14): Level_28 normal khi Gia Cát Kỳ nhờ, 4 lông quạ 10% từ Quạ Đen, Level_28 hard + quần lúc trả
            Q("p9", "p8", VO_DANH, GIA_CAT, "Mật thư mực lạ", 28, 20,
                "A Di Đà Phật! Thí chủ quay về gặp Gia Cát Kỳ đi.",
                "Đem lông vũ đốt thành tro rải lên bức thư, chữ sẽ hiện ra... Ô Mông Bộ! Đó là địa bàn của người Miêu, nghe nói chúng thuộc giáo đồ Xi Hỏa Giáo. Thiếu hiệp nhớ thận trọng!", new List<QuestStep>
            {
                Talk(GIA_CAT, "Ta phát hiện trong hành lý của Trần Phi Dương còn bức thư được viết bằng loại mực đặc biệt. Giang Tân Thôn có rất nhiều quạ đen, chỉ cần đem lông của chúng về ta sẽ có cách đọc.", 12),
                Collect("jx306", "jxm_44", "Lông quạ đen", 4, 0.1, "Đủ 4 sợi lông quạ đen."),
            }, 1),
            // Đoạt lại thư ở Ô Mông Bộ (task_15, trigger Sn, Zr, Ys): năm trang, hai trang từ Thiếu nữ Ô Mông Bộ (trang đầu 20%, sau 10%), hai từ
            // Ô Mông Tộc Nhân, một từ Ô Mông Dũng Sĩ (10%); Lương Sơn hảo hán 1 (task_17): Level_34 normal lúc trả ở Tống Giang
            Q("p10", "p9", GIA_CAT, TONG_GIANG, "Thư gửi Trường Ca Môn", 30, 12,
                "Trần Phi Dương đề cập trong thư về món đồ quý rơi vào tay Ô Mông Bộ. Thiếu hiệp mau giúp đoạt về!",
                "Có một tên hảo hán đang đến à? Khẩu khí khá lắm! Muốn thử sức thì qua bên kia đấu với Vân Lý Kim Cang Tống Vạn, Thôi Mệnh Phán Quan Lý Lập, Mẫu Đại Trùng Cố Đại Tẩu, thắng được họ ta sẽ cho ngươi ở lại.", new List<QuestStep>
            {
                Collect("jx327", "jxm_404", "Trang thư", 2, 0.2, "Thư này gửi Trường Ca Môn, khoảng bốn trang, một số trang rơi vào tay người Miêu."),
                Collect("jx327", "jxm_106", "Trang thư", 2, 0.1),
                Collect("jx327", "jxm_104", "Trang thư", 1, 0.1, "Thư này xem ra do Tống Giang viết... Không được! Phải đi Lương Sơn tìm Tống Giang hỏi cho ra lẽ!"),
            }),
            // Lương Sơn hảo hán 2 (task_18, task_19): server ba người ra đánh khi gặp (ChangeNpcToFight); ở đây là thủ lĩnh hiện ra ở bãi; Level_34
            // hell + áo lúc trả
            Q("p11", "p10", TONG_GIANG, null, "Hảo hán Lương Sơn", 34, 28,
                "Thắng không nổi họ thì đừng xưng hiệp khách với ta! Haha!",
                "Thiếu hiệp tuổi trẻ tài cao, ta đã nhìn lầm người! Thư gửi Trường Ca Môn sao lại ở đây?... Chuyến hàng Hoa Cương thạch chứa mảnh Sơn Hà Xã Tắc, tin này do Trần Phi Dương nói với ta. Gần đây ta lại nhận được tin đám người Tây Hạ Nhất Phẩm Đường muốn nhúng tay vào vụ này. Ta nghi có người tiết lộ, mà người ta nghi là Trần Phi Dương, hắn vốn không phải người Hán.", new List<QuestStep>
            {
                Boss("jx208", "jxm_50", "Tống Vạn", "Vân Lý Kim Cang Tống Vạn chịu thua."),
                Boss("jx208", "jxm_50", "Lý Lập", "Thôi Mệnh Phán Quan Lý Lập chịu thua."),
                Boss("jx208", "jxm_50", "Cố Đại Tẩu", "Mẫu Đại Trùng Cố Đại Tẩu chịu thua."),
            }, 1),
            // Đồng nhân đích bí mật 1, 2 (task_20, task_21): Level_36 normal khi gặp Phương Trượng, 8 mảnh đồng 20% từ Đồng nhân ở Thiếu Lâm mật thất,
            // Level_36 hard + mũ lúc trả
            Q("p12", "p11", TONG_GIANG, PHUONG_TRUONG, "Bí mật đồng nhân", 36, 24,
                "Mảnh Sơn Hà Xã Tắc liên quan đến giang sơn Đại Tống. Trần Phi Dương từ nhỏ được Thiếu Lâm nuôi dưỡng, thiếu hiệp thử đến đó hỏi xem, ta cũng hy vọng Trần Phi Dương trong sạch.",
                "Đây không phải kinh văn, lão nạp cũng không hiểu. Thí chủ thử tìm Gia Cát Kỳ xem có giải thích được không?", new List<QuestStep>
            {
                Talk(PHUONG_TRUONG, "Lão nạp chỉ có thể cho thí chủ một manh mối. Phi Dương từ nhỏ sống tại Thiếu Lâm nhưng cương quyết không chịu xuất gia. Năm 17 tuổi, trong tự có một người thợ chuyên tu sửa đồng nhân ở mật thất, từ đó Phi Dương thường lui tới, không lâu sau bái Long Tại Thiên làm sư phụ, gia nhập Cái Bang.", 16),
                Collect("jx214", "jxm_395", "Mảnh đồng khắc chữ", 8, 0.2, "Đồng nhân giữ nhiều mảnh đồng, trên đó có khắc chữ lạ."),
            }, 1),
            // Thị chính thị tà 1, 2 (task_22, task_23): Level_38 normal khi Gia Cát Kỳ nhận mảnh đồng, 4 bánh ngô và 2 măng xào (server tự nấu bằng kỹ
            // năng sống, đưa 10 lượng để mua; ở đây mua ở Ngự Các khóa), Level_38 hard + quần lúc trả
            Q("p13", "p12", PHUONG_TRUONG, GIA_CAT, "Mật mã Tây Hạ", 38, 24,
                "A Di Đà Phật. Thí chủ mang mảnh đồng về tìm Gia Cát Kỳ.",
                "Tuyệt diệu! Không ngờ người Tây Hạ thiết kế được mật mã này: đây là mật mã giao tiếp viết bằng thể chữ lệ của người Tây Hạ. Nhưng hiện giờ vẫn chưa khẳng định được Trần Phi Dương thuộc phe chánh hay tà, tất cả đều là giả thiết, không chứng cứ.", new List<QuestStep>
            {
                Talk(GIA_CAT, "Ta phải tốn chút thời gian cho mấy dòng chữ này, sợ thiếu hiệp đợi lâu. Giúp ta mua 2 đĩa măng xào, 4 cái bánh ngô về đây!", 16),
                Give(GIA_CAT, "banh_ngo", 4),
                Give(GIA_CAT, "mang_xao", 2, "Thiếu hiệp về đúng lúc lắm, ta đã tìm ra bí mật bên trong."),
            }, 1),
            // Chân thực thân phận 1, 2 (task_24 tới task_29): Level_40 normal khi gặp Trần Phi Dương, 10 Đao Tuyệt, 8 Kiếm Cuồng, rồi hạ chính Trần
            // Phi Dương (server ChangeNpcToFight; ở đây thủ lĩnh hiện ra ở bãi Kiếm Cuồng); Level_40 hell + vũ khí lúc trả
            Q("p14", "p13", GIA_CAT, TRAN, "Thân phận thật", 40, 32,
                "Phiền thiếu hiệp lại đến gặp Trần Phi Dương một chuyến xem sao. Trần Phi Dương thành danh đã lâu, võ công cao cường, thiếu hiệp không nên khiêu chiến với hắn.",
                "Ta chỉ thử thôi, không ngờ ngươi chính là gian tế của Tây Hạ... Gian tế thì sao? Ta đâu phải người Hán, có lẽ chết là cách hay nhất!", new List<QuestStep>
            {
                Talk(TRAN, "Thiếu hiệp có chuyện gì mà gấp vậy?... Nội ứng của Tây Hạ ở Trung Nguyên? Nếu ngươi đã biết rồi thì đừng mong rời khỏi đây. Đao Tuyệt, Kiếm Cuồng mau bắt hắn lại!", 16),
                Kill("jx309", "jxm_131", 10),
                Kill("jx309", "jxm_129", 8, "Mấy ngày không gặp mà võ công tiến bộ hẳn, ngay cả cao thủ của Tây Hạ cũng bị đánh bại. Xem ra cuộc chiến giữa ta và ngươi không thể tránh khỏi."),
                Boss("jx309", "jxm_129", "Trần Phi Dương", "Trần Phi Dương buông kiếm, máu thấm vạt áo."),
            }, 2),
            // Thanh phong phi dương 1, 2, 3 (task_30 tới task_32): di thư cho Phương Trượng (Level_40 normal), cho bang chủ Cái Bang (Level_40 normal),
            // về gặp Gia Cát Kỳ (Level_40 hard + quần lúc trả); server kết ở bước 33
            Q("p15", "p14", TRAN, GIA_CAT, "Thanh phong dĩ khứ", 40, 24,
                "Ta không sống được bao lâu. Ở đây có 2 bức thư viết cho bang chủ Cái Bang và Phương Trượng Thiếu Lâm, hy vọng thiếu hiệp giúp ta đưa cho họ, nói rằng Phi Dương có lỗi với hai vị.",
                "Thiếu hiệp hãy ra giang hồ rèn luyện thêm đi!", new List<QuestStep>
            {
                Talk(PHUONG_TRUONG, "Phi Dương vẫn là... Đa tạ thí chủ đã chuyển lời. Thí chủ đã trách nhầm Trần Phi Dương: mấy ngày trước hắn có đến đây tìm lão nạp tâm sự, lòng rối bời, một bên là võ lâm Trung Nguyên, một bên là tổ quốc. Lão nạp có giải thích nhưng cuối cùng hắn vẫn chọn kết liễu đời mình. Hắn xem thí chủ là một người bạn thật sự.", 16),
                Talk(LONG, "Trần huynh đệ này thật là hồ đồ! Thiếu hiệp võ công phi phàm nhưng vẫn không phải đối thủ của hắn, nếu không phải hắn nhường thì không tài nào đả thương được. Lão đây cảm ơn thiếu hiệp đã giúp huynh ấy toại nguyện. Trong thư Trần huynh đệ có nhắc đến kế hoạch cướp mảnh Sơn Hà Xã Tắc, thiếu hiệp mau về báo để mọi người đề phòng.", 16),
            }, 2),
        };

        /// <summary>
        /// NPC của chuỗi mà dữ liệu bản đồ chưa đặt (bảng tìm đường của client chỉ được dựng ở thành), đứng đúng map của server, phần lớn ngoài
        /// thành. Tên theo npc_pos_info.txt của server; chỗ đứng là tọa độ client (Jx2Npcs.TOWN, ô 32 đơn vị thế giới) đổi bằng
        /// Tools/Jx2Gen/npc_spot.py &lt;map&gt; X Y --cell (jx2world.cell_sim rồi ô đi được gần nhất, đi tới được từ điểm vào). npc_pos_info.txt
        /// ghi Phạm Trọng Yêm 162/182, rơi xa ô đi được, nên theo bảng client 196/182. Gia Cát Kỳ không có trong bảng client: npc_pos_info.txt
        /// ghi "Chử Cát Kỳ" (褚葛棋) ở Nam Thành Đô 197/197, gần cổng sang Giang Tân Thôn. Model theo Jx2Npcs.NPC_BY_NAME (đã có trong
        /// npc_models.tsv); Tống Giang dùng model Cập Thời Vũ Tống Giang của Lương Sơn, Gia Cát Kỳ mẫu Thư sinh (npc_replace_name: 诸葛棋 → 书生)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = PHAM, Name = "Phạm Trọng Yêm", Map = "jx304", X = 124.5, Y = 71.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011a:60", Scale = 0.92 } }, // 范仲淹 1568,2914
            new NpcDef { Id = GIA_CAT, Name = "Gia Cát Kỳ", Map = "jx304", X = 210.5, Y = 149.5, Look = new Look { Body = "human", Model = "jx2:passby_065_065_065a:60", Scale = 1 } }, // 诸葛棋 (书生), npc_pos_info "Chử Cát Kỳ" 197,197
            new NpcDef { Id = DUONG_KY, Name = "Đường Kỵ", Map = "jx305", X = 107.5, Y = 84.5, Look = new Look { Body = "human", Model = "jx2:passby_084_084_084a:60", Scale = 1 } }, // 唐忌 1618,2748
            new NpcDef { Id = HONG_THAT, Name = "Hồng Thất", Map = "jx209", X = 124.5, Y = 160.5, Look = new Look { Body = "human", Model = "jx2:passby_006_006_006b:60", Scale = 1 } }, // 洪七 1521,3248
            new NpcDef { Id = DE_TU, Name = "Đệ tử Cái Bang", Map = "jx209", X = 139.5, Y = 55.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 丐帮弟子 1701,3112
            new NpcDef { Id = LONG, Name = "Long Tại Thiên", Map = "jx209", X = 111.5, Y = 130.5, Look = new Look { Body = "human", Model = "jx2:passby_029_029_029a:60", Scale = 1 }, Hint = "Bang chủ Cái Bang" }, // 龙在天 1547,3183
            new NpcDef { Id = VO_DANH, Name = "Vô Danh Tăng", Map = "jx204", X = 189.5, Y = 106.5, Look = new Look { Body = "human", Model = "jx2:passby_024_024a_024a:60", Scale = 1 } }, // 无名僧 1677,3048
            new NpcDef { Id = PHUONG_TRUONG, Name = "Thiếu Lâm Phương Trượng", Map = "jx204", X = 208.5, Y = 176.5, Look = new Look { Body = "human", Model = "jx2:passby_024_024b_024b:60", Scale = 1 }, Hint = "Huyền Từ đại sư" }, // 少林方丈 1599,3182
            new NpcDef { Id = TONG_GIANG, Name = "Tống Giang", Map = "jx208", X = 78.5, Y = 85.5, Look = new Look { Body = "human", Model = "jx2:enemy_069_069_069a:80", Scale = 1 } }, // 宋江 1517,2762
            new NpcDef { Id = TRAN, Name = "Trần Phi Dương", Map = "jx309", X = 111.5, Y = 146.5, Look = new Look { Body = "human", Model = "jx2:enemy_027_027_027b:60", Scale = 1 } }, // 陈飞扬 1284,2951
        };
    }
}
