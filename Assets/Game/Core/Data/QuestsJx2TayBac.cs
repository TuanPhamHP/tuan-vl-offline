// Chuỗi nhiệm vụ JX2 "Tây Bắc" (西北区), đoạn 01 tới 08 (docs/thiet-ke/nhiem-vu-tay-bac-phai.md, chủ dự án giao 28/12/2026). Theo server JX2
// offline: script/task/world/xibei/task_main.lua (biến TASK_XB_ID 2030, bước 0 tới 39: 01 Tây Hạ ám dũng, 02 Tình khốn khách sạn, 03 Xuân Thập
// Tam Nương, 04 Chiêu binh mãi mã, 05 Trần Thương ám độ, 06 Bất tử kim đơn, 07 Nam nhi tranh cốt, 08 Kỳ phùng địch thủ), NPC ở script/中原一区/汴京/npc/寇准.lua (nhận khi cấp từ 70), script/西北区/{凤翔府,龙门镇,昆仑,光明顶}/npc/, chỗ đứng
// trong script/global/autoexec.lua dòng 1265 tới 1320; quái của bước ở settings/trigger/kill.txt dòng 1220 tới 1223, 1241, tỉ lệ rơi ở
// xibei/task_trigger.lua (5%, thuốc tỉnh rượu 15%).
// Mỗi lần server gọi GivePlayerAward("Award_XB_nn", "Easy") là một lần trả việc ở đây: kinh nghiệm = Exp_Award_List × 2 cộng world_task_exp.ini
// [xibei] của mọi lần GivePlayerExp từ lần trả trước tới lần này (kể cả các lần gặp người không có GivePlayerAward); danh vọng = Reputation_Award_List × 4,
// cố định (QuestDef.FameFix); tiền 0 vì GivePlayerAward tắt Earn. QuestsJx2 nối QUESTS, NPCS vào cuối danh sách của nó. Chỉ dữ liệu; KHÔNG tham
// chiếu Quests, World hay QuestsJx2 trong phần khởi tạo.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2TayBac
    {
        public const string ARC = "Tây Bắc";
        public const string FIRST = "xb1", LAST = "xb17";
        /// <summary>Cấp nhận việc đầu (寇准.lua: nXbValue == 0 and nLevel >= 70)</summary>
        public const double LVL = 70;
        /// <summary>
        /// NPC dựng thêm (QuestsJx2.NPCS): Âu Dương Họa ở Phụng Tường phủ (AddNpc 500, 1727, 3262, mẫu 张择端), Tiểu nhị (507, 1660, 3293, mẫu 吐蕃小二)
        /// và Tôn Nhị Liên (507, 1649, 3293, mẫu 普通少年男1) ở quán trọ Long Môn trấn
        /// </summary>
        public const string ADH = "jx500_adh", TIEU_NHI = "jx507_tn", TNL = "jx507_tnl";
        /// <summary>Xa Luân Bá Vương ở Long Môn trấn (507, 1791, 3173), Diệp Lão ở Phụng Tường phủ (500, 1808, 3125, mẫu 北方老人2), Diệp Tử Thu ở Côn
        /// Lôn (509, 1551, 3214, mẫu 昆仑男弟子)</summary>
        public const string XLBV = "jx507_xlbv", DIEP_LAO = "jx500_diep", DTT = "jx509_dtt";
        /// <summary>Triệu Tử Bình ở Côn Lôn (509, 1432, 3305, mẫu 昆仑男弟子)</summary>
        public const string TTB = "jx509_ttb";
        /// <summary>Thác Bạt Hoằng (500, 1808, 2994, mẫu 北方男性3), Tư Mã Minh Phong (500, 1600, 3157, mẫu 明教教主 司马鸣风) ở Phụng Tường phủ</summary>
        public const string TBH = "jx500_tbh", TMMP = "jx500_tmmp";
        /// <summary>Bộ đầu Phụng Tường (捕头, bảng tìm đường)</summary>
        const string BO_DAU = "jx500_16";
        /// <summary>Khấu Chuẩn, Bách Hiểu Sinh ở Biện Kinh (bảng tìm đường)</summary>
        const string KHAU = "jx200_36", BHS = "jx200_50";
        // Quái của bước (Jx2Npcs): Bắc Phụng Tường jx504 Yêu cơ Ba Tư dựng bằng mẫu Tả hộ pháp jxm_86, Tây Vực Hàn Phụ bằng mẫu Hồng bào sứ giả jxm_89
        // (npc_replace_name); Long Môn trấn jx507 Nhất Phẩm Đường Mật Sứ jxm_1421, Cao thủ quan ngoại jxm_1422; Nam Phụng Tường jx501 Tây Bắc Tráng
        // Hán jxm_1419
        // Cổ Dương động 1 jx511: Âm Nhật Sứ, Minh Nguyệt Sứ (kill.txt 1224, 1225) dựng bằng mẫu Hữu hộ pháp jxm_90, Hắc bào sứ giả jxm_91 như cặp
        // Tả hộ pháp, Hồng bào sứ giả ở Bắc Phụng Tường [Đ]; Quang Minh đỉnh jx508 Nam đệ tử jxm_94
        const string BPT = "jx504", LMT = "jx507", NPT = "jx501", CDD = "jx511", QMD = "jx508";

        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Thủ lĩnh hiện ra ở bãi `mob` (cao hơn bãi 2 cấp)</summary>
        static QuestStep Look(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        /// <summary>Một lần trả việc ứng với một lần GivePlayerAward của server: xp, fame đúng số server; cấp nhận 70 cho cả đoạn</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double xp, double fame, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = LVL, Xp = xp, Gold = 0, FameFix = fame, Text = text, Done = done, Steps = steps };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // Bước 0, 1 ở Khấu Chuẩn, bước 2 ở Bách Hiểu Sinh: Award_XB_01 (25.000 × 2, danh vọng 2,5 × 4) cộng xixiafengbo 816.000
            Q("xb1", null, KHAU, BHS, "Tây Hạ ám dũng", 866000, 10,
                "Gần đây ta nhận được tin báo, Tây Hạ đang liên hệ mật thiết với nước Liêu. Tây Hạ đã âm thầm điều động thành viên Nhất Phẩm Đường ở Trung Nguyên đối phó với đại Tống. Trường Ca Môn ắt đã nắm thông tin về động thái của Tây Hạ, ngươi hãy tới gặp Bách Hiểu Sinh ở Biện Kinh, hỏi xem Trường Ca Môn có thể giúp được gì không.",
                "Chuyện này Trường Ca Môn ta cũng có nghe qua, và ở Phụng Tường dò thám được có người Tây Hạ đang ẩn nấp. Đại Tống gặp nạn, Trường Ca Môn ta lẽ nào lại ngồi yên? Âu Dương Họa đang ở Phụng Tường, thiếu hiệp mang chỉ thị của ta đến gặp ông ấy.",
                new List<QuestStep>()),
            // Bước 3, 4 ở Âu Dương Họa: một bộ y phục Yêu cơ Ba Tư và một bộ của Tây Vực Hàn Phụ ở Bắc Phụng Tường (kill.txt 1220, 1221, rơi 5%);
            // Award_XB_02 (50.000 × 2, 5 × 4) cộng fengxiang 816.000 (lúc nhận ở Âu Dương Họa) và bosihua 1.632.000
            Q("xb2", "xb1", BHS, ADH, "Giai nhân Tây Vực", 2548000, 20,
                "Âu Dương Họa đang ở Phụng Tường, mau đi tìm ông ta. [Âu Dương Họa mải vẽ tranh, muốn xem phục sức của thiếu nữ Tây Vực] Ngươi đến phía Bắc thành lấy bộ y phục của người đẹp Ba Tư và người đàn bà Tây Vực, ta sẽ vẽ nên bức tranh giai nhân tuyệt đẹp.",
                "Tuyệt, thiếu nữ Tây Vực quả nhiên là khác với thiếu nữ Trung Nguyên. [Đọc thư chỉ thị của Trường Ca Môn] Chuyện đại sự này liên quan đến giang sơn xã tắc của Đại Tống, sao ngươi không nói sớm? Gần Long Môn trấn gần đây có sự xuất hiện của người Tây Hạ, ta nghi ngờ là Nhất Phẩm Đường Mật Sứ đang hoạt động.", new List<QuestStep>
            {
                Collect(BPT, "jxm_86", "Y phục Yêu cơ Ba Tư", 1, 0.05),
                Collect(BPT, "jxm_89", "Y phục Tây Vực Hàn Phụ", 1, 0.05, "Đã có đủ hai bộ y phục. Mang về Phụng Tường cho Âu Dương Họa."),
            }),
            // Bước 4, 5: Nhất Phẩm Đường lệnh bài từ Nhất Phẩm Đường Mật Sứ ở Long Môn trấn (kill.txt 1222, rơi 5%); Award_XB_03 (62.500 × 2, 6 × 4)
            // cộng yipintang 1.632.000
            Q("xb3", "xb2", ADH, null, "Nhất Phẩm Đường lệnh bài", 1757000, 24,
                "Long Môn trấn là một thị trấn nhỏ ở phía Tây, ra khỏi Tây thành là thấy. Ngươi đến đó điều tra xem có hành tung của nhân sĩ Nhất Phẩm Đường không, xem có thể thu được chứng cứ nào không. Phải cẩn thận, ta đợi tin nhé!",
                "Không ngoài dự kiến, quả thực là người của Tây Hạ Nhất Phẩm Đường, Nhất Phẩm Đường Mật Sứ chuyên thu thập tình báo trong âm thầm. Mật thám Tôn Nhị Liên ta phái đi hiện ở Long Môn trấn, không biết hắn có phát hiện gì mới không?", new List<QuestStep>
            {
                Collect(LMT, "jxm_1421", "Nhất Phẩm Đường lệnh bài", 1, 0.05, "Tìm được Nhất Phẩm Đường lệnh bài trên người Mật Sứ. Về Phụng Tường báo cho Âu Dương Họa."),
            }),
            // Bước 5 tới 8: Tôn Nhị Liên say mèm ở quán trọ Long Môn, tiểu nhị cần 10 thuốc tỉnh rượu từ Tây Bắc Tráng Hán ở Nam Phụng Tường (kill.txt
            // 1223, rơi 15%); Award_XB_04 (75.000 × 2, 7,5 × 4) cộng longmenkezhan 729.600, mizui 729.600, xingjiuyao 2.188.800
            Q("xb4", "xb3", ADH, TIEU_NHI, "Tình khốn khách sạn", 3798000, 30,
                "Tôn Nhị Liên được phái đến quán trọ Long Môn ở Long Môn trấn để thu thập tình báo, hắn nhất định có thêm thông tin.",
                "Đủ thuốc tỉnh rượu rồi, để tiểu nhị đỡ khách quan dậy cho uống. Khách quan đợi một lát, xem anh ta tỉnh chưa.", new List<QuestStep>
            {
                Talk(TNL, "Tôn Nhị Liên say mèm, nói không ra lời. Tìm tiểu nhị quán trọ hỏi cách giải rượu."),
                Talk(TIEU_NHI, "Tiểu nhị: thuốc tỉnh rượu trong quán hết rồi, khách quan đến phủ nam tìm Tây Bắc tráng sĩ lấy 10 phần thuốc tỉnh rượu đưa cho ta."),
                Collect(NPT, "jxm_1419", "Thuốc tỉnh rượu", 10, 0.15, "Đã có 10 phần thuốc tỉnh rượu. Mang về quán trọ Long Môn cho tiểu nhị."),
            }),
            // Bước 8 tới 10: Tôn Nhị Liên tỉnh mà vẫn ngẩn ngơ, tiểu nhị kể bệnh tương tư; Award_XB_05 (25.000 × 2, 2,5 × 4) cộng wujikeshi 729.600
            Q("xb5", "xb4", TIEU_NHI, null, "Tương tư vô phương", 779600, 10,
                "Đã sai tiểu nhị cho Tôn Nhị Liên uống thuốc tỉnh rượu, hãy xem anh ta tỉnh chưa.",
                "Tôn Nhị Liên mắc bệnh tương tư bà chủ quán, ngày ngày uống rượu giải sầu. Khách quan đi hỏi Âu Dương Họa xem bệnh tương tư phải chữa thế nào.", new List<QuestStep>
            {
                Talk(TNL, "Tôn Nhị Liên tỉnh rồi mà vẫn ngẩn ngơ, hỏi gì cũng không đáp. Hỏi tiểu nhị xem anh ta bị gì."),
            }),
            // Bước 10 tới 14: Âu Dương Họa bảo xin vật tùy thân của bà chủ quán, tiểu nhị chỉ chỗ Xuân Thập Tam Nương ở đông bắc Long Môn trấn, hạ
            // bà ta (春十三娘.lua OnDeath, bước 12 sang 13) rồi đem chiếc yếm cho Tôn Nhị Liên; Award_XB_06 (500.000 × 2, 25 × 4) cộng laobanniang
            // 2.016.000 (lúc tiểu nhị chỉ chỗ bà chủ) và dudou 672.000
            Q("xb6", "xb5", TIEU_NHI, TNL, "Xuân Thập Tam Nương", 3688000, 100,
                "Đi hỏi Âu Dương Họa, bệnh tương tư của Tôn Nhị Liên phải chữa thế nào.",
                "[Tôn Nhị Liên ôm chiếc yếm, tỉnh hẳn] Đa tạ thiếu hiệp! Ta nghe được ở quán, Nhất Phẩm Đường đang chiêu mộ cao thủ quan ngoại ở Long Môn trấn, chắc chắn có âm mưu. Thiếu hiệp đi điều tra xem bọn cao thủ ấy có manh mối gì không.", new List<QuestStep>
            {
                Talk(ADH, "Âu Dương Họa: tâm bệnh phải dùng tâm dược, xin được vật tùy thân của bà chủ quán thì Tôn Nhị Liên sẽ tỉnh. Quay lại Long Môn trấn hỏi tiểu nhị tung tích bà chủ."),
                Talk(TIEU_NHI, "Tiểu nhị: bà chủ Xuân Thập Tam Nương ở phía đông bắc Long Môn trấn, tính khí dữ dằn lắm."),
                Boss(LMT, "jxm_1422", "Xuân Thập Tam Nương", "Xin đắc tội với cô nương. Mau đem chiếc yếm giao cho Tôn Nhị Liên để giải nỗi sầu tương tư."),
            }),
            // Bước 14, 15: thư mời của Nhất Phẩm Đường từ Cao thủ quan ngoại ở Long Môn trấn (kill.txt 1241, rơi 5%); Award_XB_07 (62.500 × 2, 6 × 4)
            // cộng yipintangzhuangda 672.000
            Q("xb7", "xb6", TNL, null, "Cao thủ quan ngoại", 797000, 24,
                "Đi đến Long Môn trấn, điều tra cao thủ quan ngoại xem có manh mối về Nhất Phẩm Đường không.",
                "Thư mời của Nhất Phẩm Đường! Bọn chúng chiêu binh mãi mã khắp quan ngoại, Nhất Phẩm Đường sắp có âm mưu lớn. Thiếu hiệp mau về Phụng Tường báo cho Âu Dương Họa biết.", new List<QuestStep>
            {
                Collect(LMT, "jxm_1422", "Thư mời Nhất Phẩm Đường", 1, 0.05, "Lấy được thư mời của Nhất Phẩm Đường. Về báo cho Tôn Nhị Liên."),
            }),
            // Bước 15, 16 ở Âu Dương Họa: Award_XB_08 (25.000 × 2, 2,5 × 4) cộng qianru 672.000
            Q("xb8", "xb7", TNL, ADH, "Chiêu binh mãi mã", 722000, 10,
                "Biết Nhất Phẩm Đường sắp có âm mưu lớn, hãy mau về Phụng Tường báo cho Âu Dương Họa biết.",
                "Nhất Phẩm Đường chiêu mộ cao thủ quan ngoại, ắt muốn tiềm nhập Trung Nguyên. Việc này phải tìm người trong giới lục lâm Tây Bắc hỏi cho rõ, thiếu hiệp đi tìm Xa Luân Bá Vương!",
                new List<QuestStep>()),
            // Bước 16 tới 20 (đoạn 05): Xa Luân Bá Vương nhận lời giới thiệu vào Nhất Phẩm Đường nếu cứu được Sát Thủ Oa Oa khỏi tay Lục Phiến Môn; Âu
            // Dương Họa chỉ sang Bách Hiểu Sinh, Bách Hiểu Sinh đưa Pháo hiệu Lục Phiến Môn để gặp bộ khoái Viên Phi Vân ở Bắc Phụng Tường (Map_Data
            // của task_head.lua, 12 chỗ quanh 160–197, 176–196); Award_XB_09 (25.000 × 2, 2,5 × 4) cộng jiaoruyipintang, citanjimi,
            // bukuaiyuanyunfei, haoxi (mỗi khóa 672.000)
            Q("xb9", "xb8", ADH, DIEP_LAO, "Trần Thương ám độ", 2738000, 10,
                "Muốn biết Nhất Phẩm Đường tiềm nhập Trung Nguyên ra sao, phải có người lẫn vào trong chúng. Xa Luân Bá Vương ở Long Môn trấn là người của giới lục lâm Tây Bắc, thiếu hiệp đi tìm hắn.",
                "Viên bộ khoái đã dặn rồi phải không? Đạn khói lão có đây, khách quan cứ cầm lấy. Chỉ xin khách quan giúp lão một việc nhỏ: con trai lão là Diệp Tử Thu đang tu luyện trên Côn Lôn, đã lâu chưa về nhà.", new List<QuestStep>
            {
                Talk(XLBV, "Xa Luân Bá Vương: muốn vào Nhất Phẩm Đường thì cứu Sát Thủ Oa Oa ra khỏi nhà lao Lục Phiến Môn trước đã. Về Phụng Tường tìm Âu Dương Họa hỏi vị trí nhà lao Lục Phiến Môn."),
                Talk(ADH, "Âu Dương Họa: nhà lao Lục Phiến Môn canh giữ cẩn mật, Bách Hiểu Sinh quen biết rộng, hãy đến Biện Kinh nhờ ông ấy giúp đỡ."),
                Talk(BHS, "Bách Hiểu Sinh: bộ khoái Viên Phi Vân của Lục Phiến Môn là người quen cũ, cầm Pháo hiệu Lục Phiến Môn đến Bắc Phụng Tường đốt lên là gặp được hắn."),
                Look(BPT, "Pháo hiệu Lục Phiến Môn", 1, "jxm_86", "Viên Phi Vân: Sát Thủ Oa Oa sắp bị giải qua Bắc Phụng Tường, muốn cướp ngục thì cần đạn khói. Đến Phụng Tường tìm thương nhân Diệp Lão mua đạn khói."),
            }),
            // Bước 20 tới 22: Diệp Lão gửi thư và gói đồ cho con trai Diệp Tử Thu ở Côn Lôn; Award_XB_10 (25.000 × 2, 2,5 × 4) cộng jiashu 672.000
            Q("xb10", "xb9", DIEP_LAO, DTT, "Gia thư", 722000, 10,
                "Mang thư và gói đồ cho Diệp Tử Thu con trai Diệp Lão đang tu luyện trên Côn Lôn phái.",
                "Thư của cha ta? Đa tạ thiếu hiệp đường xa mang tới. Phiền thiếu hiệp báo cho cha ta biết, chờ làm xong việc ta sẽ về nhà một chuyến.",
                new List<QuestStep>()),
            // Bước 22 tới 25: Diệp Lão đưa Yên Mạc Đạn, cướp ngục ở chỗ Viên Phi Vân (đánh bại Viên Bộ Đầu, task_005_08), cứu Sát Thủ Oa Oa rồi về
            // Xa Luân Bá Vương phục mệnh; Award_XB_11 (750.000 × 2, 25 × 4) cộng yanwudan 672.000, jieqiu 1.344.000
            Q("xb11", "xb10", DTT, XLBV, "Kiếp tù", 3516000, 100,
                "Giúp Diệp Tử Thu báo cho Diệp Lão, chờ làm xong việc sẽ về nhà một chuyến.",
                "Sát Thủ Oa Oa đã ra khỏi nhà lao rồi à? Khá lắm, ta không nhìn lầm người. Ngươi nghỉ ngơi một chút, ta còn việc thứ hai giao cho ngươi.", new List<QuestStep>
            {
                Talk(DIEP_LAO, "Diệp Lão: đa tạ khách quan báo tin. Đây là Yên Mạc Đạn, theo bản đồ mà Viên Bộ Đầu giao cho đi cướp ngục."),
                Boss(BPT, "jxm_89", "Viên Bộ Đầu", "A?! Là đạn khói! Có người cướp ngục! Đã cứu Sát Thủ Oa Oa, tìm Xa Luân Bá Vương phục mệnh."),
            }),
            // Bước 25 tới 29 (đoạn 06): Xa Luân Bá Vương muốn biết chuyện Trường Sinh Bất Lão đơn, Diệp Tử Thu chỉ sang sư huynh Triệu Tử Bình, Triệu Tử
            // Bình cần 10 lưu huỳnh của Âm Nhật Sứ ở Cổ Dương động 1 (kill.txt 1224, rơi 15%); Award_XB_12 (100.000 × 2, 10 × 4) cộng diergekaoyan
            // 735.840, jiazhuangrumen 735.840, anrishi 2.208.000
            Q("xb12", "xb11", XLBV, TTB, "Trường sinh bất lão đơn", 3879680, 40,
                "Nghe nói Côn Lôn phái đang luyện Trường Sinh Bất Lão đơn, Nhất Phẩm Đường rất muốn có thứ này. Ngươi tìm Diệp Tử Thu thám thính tình hình Trường Sinh Bất Lão đơn.",
                "Đủ 10 lưu huỳnh rồi. Lò đơn còn thiếu tiêu thạch, phải có cả hai mới luyện được.", new List<QuestStep>
            {
                Talk(DTT, "Diệp Tử Thu: việc luyện đơn do sư huynh Triệu Tử Bình trông coi. Tìm Triệu Tử Bình hỏi về việc gia nhập Côn Lôn phái và việc chế luyện đơn dược."),
                Talk(TTB, "Triệu Tử Bình: muốn giúp luyện đơn thì đến Tầng 1 Cổ Dương động, lấy 10 lưu huỳnh từ tay Âm Nhật Sứ."),
                Collect(CDD, "jxm_90", "Lưu huỳnh", 10, 0.15, "Đã có 10 lưu huỳnh. Mang về Côn Lôn cho Triệu Tử Bình."),
            }),
            // Bước 29, 30: 10 tiêu thạch của Minh Nguyệt Sứ (kill.txt 1225, rơi 15%); Award_XB_13 (100.000 × 2, 10 × 4) cộng mingyueshi 2.208.000
            Q("xb13", "xb12", TTB, null, "Tiêu thạch Cổ Dương", 2408000, 40,
                "Đến tầng 1 Cổ Dương động, lấy 10 Tiêu thạch từ tay Minh Nguyệt Sứ.",
                "Lưu huỳnh, tiêu thạch đủ cả. Đan dược này thực ra chẳng phải trường sinh bất tử gì, chỉ là thứ thuốc kích thích sức lực trong chốc lát. Ngươi đến báo với Xa Luân Bá Vương về Trường sinh bất tử đơn.", new List<QuestStep>
            {
                Collect(CDD, "jxm_91", "Tiêu thạch", 10, 0.15, "Đã có 10 tiêu thạch. Mang về Côn Lôn cho Triệu Tử Bình."),
            }),
            // Bước 30, 31: báo Xa Luân Bá Vương; Award_XB_14 (25.000 × 2, 2,5 × 4) cộng busidan 735.840
            Q("xb14", "xb13", TTB, XLBV, "Bất tử kim đơn", 785840, 10,
                "Đến báo với Xa Luân Bá Vương về Trường sinh bất tử đơn.",
                "Hóa ra chỉ là thuốc lừa người! Khá lắm, ngươi làm việc chu đáo. Nghỉ ngơi đi, ta sẽ giao thử thách cuối cùng để ngươi được nhận vào Nhất Phẩm Đường.",
                new List<QuestStep>()),
            // Bước 31 tới 34 (đoạn 07): đánh bại Di Tu Đại Hán ở Quang Minh đỉnh (虬须大汉.lua, bước 32 sang 33), về Xa Luân Bá Vương; Award_XB_15
            // (750.000 × 2, 25 × 4) cộng disanjianshi 1.471.680
            Q("xb15", "xb14", XLBV, null, "Di Tu Đại Hán", 2971680, 100,
                "Di Tu Đại Hán đang ở Quang Minh đỉnh, hãy đến đó đánh bại hắn để có cách gia nhập Nhất Phẩm Đường.",
                "Đánh bại được Di Tu Đại Hán, ngươi đủ tư cách vào Nhất Phẩm Đường rồi. Nghe nói Viên bộ khoái lần trước bị thương nặng, ngươi đến nha môn phủ Phụng Tường hỏi thăm xem sao.", new List<QuestStep>
            {
                Boss(QMD, "jxm_94", "Di Tu Đại Hán", "Đã đánh bại Di Tu Đại Hán. Về Long Môn trấn báo cho Xa Luân Bá Vương."),
            }),
            // Bước 34 tới 36: Bộ đầu nha môn Phụng Tường đưa thuốc của Lục Phiến Môn, đem cho Viên Phi Vân ở Bắc Phụng Tường (Map_Data, như xb9);
            // Award_XB_16 (25.000 × 2, 2,5 × 4) cộng tiexueernv 735.840; trả ở Xa Luân Bá Vương, người kế tiếp của server [Đ]
            Q("xb16", "xb15", XLBV, XLBV, "Thiết huyết nhi nữ", 785840, 10,
                "Đến nha môn phủ Phụng Tường hỏi thăm thương tích của Viên Bộ khoái.",
                "Ngươi về rồi à. Từ nay ngươi là người của Nhất Phẩm Đường, bắt đầu hành động đi!", new List<QuestStep>
            {
                Talk(BO_DAU, "Bộ đầu: Viên bộ khoái bị thương vẫn chưa về nha môn. Đây là thuốc của Lục Phiến Môn, phiền thiếu hiệp mang đến Bắc Phụng Tường cho hắn."),
                Look(BPT, "Thuốc của Lục Phiến Môn", 1, "jxm_86", "Viên Phi Vân nhận thuốc: đa tạ thiếu hiệp. Ngươi đến chỗ Xa Luân Bá Vương, bắt đầu hành động gián điệp của mình tại Nhất Phẩm Đường!"),
            }),
            // Bước 36 tới 39 (đoạn 08): Xa Luân Bá Vương sai hỏi Thác Bạt Hoằng việc điều tra Quang Minh đỉnh, Thác Bạt Hoằng nhờ đem Mật dược Nhất Phẩm
            // Đường cho Tư Mã Minh Phong; Award_XB_17 (50.000 × 2, 2,5 × 4) cộng xixiayongshi, dishou (mỗi khóa 685.440). Bước 39 rẽ sang hai nhánh
            // (TASK_XB_ID_01, 02) chưa làm
            Q("xb17", "xb16", XLBV, TMMP, "Kỳ phùng địch thủ", 1470880, 10,
                "Đến Phụng Tường, hỏi Thác Bạt Hoằng về tiến triển nhiệm vụ điều tra ở Quang Minh đỉnh.",
                "Mật dược của Nhất Phẩm Đường? Thác Bạt Hoằng có lòng rồi. Thiếu hiệp chuyển lời đến Thác Bạt Hoằng giúp ta, đồng thời có thể tìm Âu Dương Họa tiền bối hỏi thăm về ta.", new List<QuestStep>
            {
                Talk(TBH, "Thác Bạt Hoằng: ngươi giúp ta đem Mật dược Nhất Phẩm Đường đến cho Tư Mã Minh Phong, đồng thời chiêm ngưỡng phong thái của vị đại hiệp này."),
            }),
        };

        /// <summary>
        /// NPC của chuỗi dựng thêm (vào QuestsJx2.NPCS): tên Việt theo autoexec.lua, chỗ đứng đổi bằng Tools/Jx2Gen/npc_spot.py --cell, model theo mẫu
        /// của AddNpc (张择端 đã có ở BP_DHH; 吐蕃小二 chưa có nên mượn 中原酒店小二, 北方老人2 mượn model Dã Tẩu [Đ]; 普通少年男1 như Tưởng Duy)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = ADH, Name = "Âu Dương Họa", Role = null, Map = "jx500", X = 192.5, Y = 214.5, Look = new Look { Body = "human", Model = Jx2Npcs.BP_DHH, Scale = 1 } }, // 欧阳画 → 张择端
            new NpcDef { Id = TIEU_NHI, Name = "Tiểu nhị", Role = null, Map = LMT, X = 127.5, Y = 166.5, Look = new Look { Body = "human", Model = "jx2:passby_002_002_002a:60", Scale = 1 }, Hint = "Quán trọ Long Môn" }, // 店小二 → 吐蕃小二 (mượn 中原酒店小二)
            new NpcDef { Id = XLBV, Name = "Xa Luân Bá Vương", Role = null, Map = LMT, X = 130.5, Y = 83.5, Look = new Look { Body = "human", Model = "jx2:enemy_102_102_102a:60", Scale = 1.08 } }, // 车轮霸王
            new NpcDef { Id = DIEP_LAO, Name = "Diệp Lão", Role = null, Map = "jx500", X = 173.5, Y = 141.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011a:60", Scale = 0.92 }, Hint = "Thương nhân" }, // 叶老 → 北方老人2 (mượn 谪臣 như Dã Tẩu)
            new NpcDef { Id = DTT, Name = "Diệp Tử Thu", Role = null, Map = "jx509", X = 133.5, Y = 102.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 叶子秋 → 昆仑男弟子 (như 昆仑弟子)
            new NpcDef { Id = TTB, Name = "Triệu Tử Bình", Role = null, Map = "jx509", X = 136.5, Y = 175.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 } }, // 赵子平 → 昆仑男弟子 (như 昆仑弟子)
            new NpcDef { Id = TBH, Name = "Thác Bạt Hoằng", Role = null, Map = "jx500", X = 130.5, Y = 97.5, Look = new Look { Body = "human", Model = "jx2:passby_095_095_095a:60", Scale = 1 } }, // 拓拔弘 → 北方男性3
            new NpcDef { Id = TMMP, Name = "Tư Mã Minh Phong", Role = null, Map = "jx500", X = 115.5, Y = 221.5, Look = new Look { Body = "human", Model = "jx2:passby_491_491_491_491:70", Scale = 1.08 } }, // 司马鸣风
            new NpcDef { Id = TNL, Name = "Tôn Nhị Liên", Role = null, Map = LMT, X = 123.5, Y = 170.5, Look = new Look { Body = "human", Model = "jx2:passby_014_014d_014d:60", Scale = 1 } }, // 孙二琏 → 普通少年男1
        };
    }
}
