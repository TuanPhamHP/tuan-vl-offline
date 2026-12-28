// Chuỗi cốt truyện Thiên Môn Trận của thế giới JX2 (biến 1401, docs/thiet-ke/nhiem-vu-jx2.md mục 11, chủ dự án giao 28/12/2026), dựng theo
// server JX2 gốc: NPC ở script/中原一区/{汴京,天波杨府,杏花村,汴京府西}/npc/ (店小二, 江湖人士, 金牛帮帮主, 兵部侍郎, 佘太君, 韩智让邻居, 张昀,
// 韩智让, 穆桂英), script/北区/{雁门关,大草原一,大草原二,王旗部落}/npc/ (宋军护卫队长, 杨业, 部落守卫, 饶麟, 穆义, 萧天佑),
// script/missions/tianmenzhen/tmz_npc.lua (Quách Quân Bằng, bước 136 tới 138) và tmz_task_npc.lua (Gia Luật Bảo Đồ, bước 139).
// Chuỗi này không đi qua GivePlayerAward: danh vọng là ModifyReputation gọi thẳng ở từng NPC, kinh nghiệm là GivePlayerExp(SkeyTianmenzhen, khóa)
// đọc settings/task/world_task_exp.ini mục [tianmenzhen] (vài chỗ ModifyExp số cứng), tiền là Earn. Mỗi việc ở đây gói các bước server giữa
// hai lần thưởng; danh vọng cộng ở đúng chỗ server cộng: lúc trả thì ở QuestDef.FameFix, giữa việc thì ở QuestStep.Fame, lựa chọn phe ở
// QuestOpt.Fame. Kinh nghiệm chỉ khai được ở việc (QuestDef.Xp), nên việc nào có nhiều lần GivePlayerExp thì cộng các lần đó vào lúc trả.
// Cộng mỗi nhánh phe 256 danh vọng (thêm 5 ở Bộ đầu Biện Kinh của server chưa làm), 16.802.240 kinh nghiệm, 8.000 đồng.
// Bước 120 chọn phe là phe chiến trường c.Side (bước choose của nền A0); bước 137 thắng một trận chiến trường Nhạn Môn Quan có sẵn (bước
// battle), chiến trường Thiên Môn Trận riêng chưa làm (chủ dự án chốt 28/12/2026).
// Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World trong phần khởi tạo (QuestsJx2 nối danh sách này lúc khởi tạo, World đọc QuestsJx2.NPCS).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2ThienMonTran
    {
        public const string ARC = "Thiên Môn Trận";
        public const string FIRST = "tmt1", LAST = "tmt20";
        /// <summary>Danh vọng mỗi nhánh phe theo server (ModifyReputation của chuỗi, không kể Bộ đầu): test so tổng</summary>
        public const double FAME_TOTAL = 256;
        /// <summary>Kinh nghiệm cả chuỗi theo server (world_task_exp.ini [tianmenzhen] cộng hai lần ModifyExp số cứng), hai nhánh như nhau</summary>
        public const double XP_TOTAL = 16802240;

        // NPC có sẵn trong dữ liệu bản đồ: Tiểu nhị, Nhân sĩ giang hồ, Tào Đại Lực, Hàng xóm Hàn Trí Nhượng, Mộc Quế Anh (Biện Kinh). Server đặt phần
        // Thiên Môn Trận của Mộc Quế Anh vào 天波杨府/npc/穆桂英.lua, nhưng ở game Mộc Quế Anh của Thiên Ba Dương phủ là sư phụ Dương Môn đứng ngoài
        // thành, nên chuỗi dùng Mộc Quế Anh ở Biện Kinh [Đ]
        public const string TIEU_NHI = "jx200_39", NHAN_SI = "jx200_40", TAO = "jx200_41", HANG_XOM = "jx200_44", MQA = "jx200_54";
        // NPC dựng thêm (NPCS bên dưới), đứng đúng map và chỗ của server (npc_pos_info.txt, task_info.txt) đổi bằng npc_spot.py
        public const string THI_LANG = "jx200_thilang", XA = "jx219_xathaiquan", HO_VE = "jx604_hove", DUONG = "jx604_duongnghiep",
            TRUONG_VAN = "jx202_truongvan", HAN = "jx203_hantrinhuong", NHIEU = "jx602_nhieulan", THU_VE = "jx601_thuve",
            MUC = "jx600_mucnghia", TIEU = "jx600_tieuthienhuu", QUACH = "jx350_quachquanbang";
        /// <summary>Lựa chọn ở Tiêu Thiên Hựu (bước 120, 萧天佑.lua say1401_14): danh nghĩa Tống triều hay Liêu quốc, gắn phe chiến trường c.Side</summary>
        public const string OPT_TONG = "tmt_phe_tong", OPT_LIEU = "tmt_phe_lieu";

        // Quái của bước (Jx2Npcs): Hổ jxm_28 ở Thiếu Lâm (server: Hổ dữ); Quan sứ jxm_396 ở Hạnh Hoa thôn; Nhạn Môn quan jx604 Tống thương quân
        // jxm_115 (宋军死士, server gọi Kiêu binh, Tống quân tử sĩ), Tống đao binh jxm_116; Huyền Võ Đao jxm_362 ở Kim Quang động; Lưu Khấu jxm_59 ở
        // Long Hổ động 1; Sát thủ ngoại tộc jxm_111 ở Bộ lạc Vương Kỳ
        const string THIEU_LAM = "jx204", HANH_HOA = "jx202", NHAN_MON = "jx604", KIM_QUANG = "jx321", LONG_HO = "jx322", VUONG_KY = "jx600";

        static QuestStep Talk(string npc, string say, double fame = 0, string @if = null) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say, Fame = fame, If = @if };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        /// <summary>Người của server phải đánh (bước elite): thủ lĩnh hiện ra ở bãi mob, khuôn là quái của bãi, cao hơn bãi 2 cấp</summary>
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        /// <summary>Một việc của chuỗi: xp, gold, fame đúng số server của các lần thưởng gói trong việc (fame là phần cộng lúc trả)</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double xp, double gold, double fame, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = 15, Xp = xp, Gold = gold, FameFix = fame, Text = text, Done = done, Steps = steps };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Biện Kinh: tin về bản đồ Sơn Hà Xã Tắc ----------
            // Bước 0→5 ở Tiểu nhị (店小二.lua, cấp 15, ModifyReputation 4; server thu 15 Kim, ở đây không thu); 5→10→15 ở Nhân sĩ giang hồ: 5 đuôi hổ từ
            // Hổ dữ ở Thiếu Lâm, trả Earn 800, ModifyExp 1.000, danh vọng 10
            Q("tmt1", null, TIEU_NHI, NHAN_SI, "Bí mật động trời", 1000, 800, 10,
                "Nhìn ngươi là biết đi tìm kho báu ở Nhạn Môn quan, còn muốn giấu ta ư? Khách quan quả nhiên tinh mắt, không giấu gì, đây là bí mật lớn: nghe nói mảnh Sơn Hà Xã Tắc đột nhiên lại xuất hiện, cụ thể tiểu nhân không rõ, ngài thử hỏi Nhân sĩ giang hồ bên kia xem!",
                "Nghe nói Bản đồ Sơn Hà Xã Tắc trong truyền thuyết đã xuất hiện ở Nhạn Môn quan, thiên hạ đều đổ đến nơi này! Bản đồ rốt cuộc là bảo vật gì thì ta không rõ, nhưng bang chủ của ta ắt sẽ biết. Hãy đến tửu lầu tìm Tào Đại Lực, bang chủ Kim Ngưu bang, hỏi thăm cớ sự!", new List<QuestStep>
            {
                Talk(NHAN_SI, "Được! Ta sẽ cho ngươi biết! Nhưng… ái da! Ta lại thèm nhấm Hổ Vĩ Tửu nữa rồi! Ra Tây môn Biện Kinh phủ là Thiếu Lâm tự, ở đó có nhiều Hổ dữ. Hãy giúp ta lấy về 5 cái đuôi hổ để ngâm rượu, nhớ cẩn thận!", 4),
                Collect(THIEU_LAM, "jxm_28", "Đuôi hổ", 5, 0.5, "Đã có 5 cái đuôi hổ, đem về cho Nhân sĩ giang hồ ở Biện Kinh."),
            }),
            // Bước 15→20→25 ở Tào Đại Lực (金牛帮帮主.lua): 5 bộ quan phục từ Quan sứ ở Hạnh Hoa thôn (lời mời ghi 20, server kiểm 5), trả GivePlayerExp
            // xunwen, Earn 1.000, danh vọng 15
            Q("tmt2", "tmt1", TAO, null, "Kim Ngưu bang chủ", 1216000, 1000, 15,
                "Huynh đài muốn biết lai lịch của Bản đồ Sơn Hà Xã Tắc? Ta muốn đột nhập vào thiên lao, giờ cần quan phục của bọn Quan sứ ở Hạnh Hoa thôn. Ngươi đừng hỏi tại sao, chỉ cần nói có giúp hay không? Hạnh Hoa thôn có nhiều Quan sứ tham lam, hãy đoạt 5 bộ quan phục của chúng về!",
                "Ha ha… Đã đến lúc đại ca này đến cứu các huynh đệ ra khỏi chốn lao tù! Bản đồ Sơn Hà Xã Tắc trong truyền thuyết là thần vật có sức mạnh thần phục thiên hạ: kẻ làm quan có được sẽ làm hoàng đế, người luyện võ có được có thể thống nhất giang hồ, chỉ Thiên Tử mới có được thần vật này! Chẳng hiểu vì sao gần đây truyền rằng thần vật xuất hiện ở Nhạn Môn quan. Muốn biết rõ hãy đến đó xem thử!", new List<QuestStep>
            {
                Collect(HANH_HOA, "jxm_396", "Quan phục", 5, 0.5, "Đã đoạt đủ 5 bộ quan phục, đem về cho Tào Đại Lực ở Biện Kinh."),
            }),

            // ---------- Nhạn Môn quan, Biện Kinh, Thiên Ba Dương phủ: đầu quân Dương Gia ----------
            // Bước 25→30 ở Tống quân trưởng hộ vệ (宋军护卫队长.lua): GivePlayerExp jieyu, danh vọng 15
            Q("tmt3", "tmt2", TAO, HO_VE, "Cổng quân doanh", 405080, 0, 15,
                "Hãy đến Nhạn Môn quan điều tra rõ ngọn nguồn! Hỏi người trong quân doanh ở đó xem Bản đồ Sơn Hà Xã Tắc ở đâu.",
                "Quá khen, quá khen! Ta đây chỉ là đội trưởng thôi. Bản đồ Sơn Hà Xã Tắc chỉ có Đại nhân tướng quân mới biết được. Quân doanh không thể tùy tiện ra vào, ngươi đến Biện Kinh phủ tìm Binh bộ Thị Lang báo danh, nhưng cũng không chắc lắm.",
                new List<QuestStep>()),
            // Bước 30→35→40 ở Binh Bộ Thị Lang (兵部侍郎.lua): 1 đuôi hổ, trả GivePlayerExp yangmen, danh vọng 12 (Earn đã tắt)
            Q("tmt4", "tmt3", THI_LANG, null, "Báo danh đầu quân", 1216000, 0, 12,
                "Đại Tống đại loạn, quốc gia hưng vong, thất phu hữu trách, ngươi muốn báo danh đầu quân giết giặc ư? Hăng hái đầu quân ta rất hoan nghênh, nhưng để khảo nghiệm năng lực của ngươi, hãy đến chân núi Thiếu Lâm tự đánh Hổ dữ lấy về 1 cái đuôi hổ!",
                "Khà khà… Quả nhiên là nhân tài! Ngươi đã là quân binh Đại Tống. Muốn đến Nhạn Môn quan chống trả Liêu quân thì ta không có quyền, chỉ có Xa Thái Quân ở Thiên Ba Dương phủ mới có quyền quyết định chuyện của Dương Gia quân.", new List<QuestStep>
            {
                Collect(THIEU_LAM, "jxm_28", "Đuôi hổ", 1, 0.5, "Đã có 1 cái đuôi hổ, đem về cho Binh Bộ Thị Lang ở Biện Kinh."),
            }),
            // Bước 40→45 ở Xa Thái Quân (天波杨府/npc/佘太君.lua tmz_question): Earn 1.000, GivePlayerExp setaijun, danh vọng 12
            Q("tmt5", "tmt4", THI_LANG, XA, "Xa Lão Thái Quân", 405080, 1000, 12,
                "Có việc gì hãy đến Thiên Ba Dương phủ gặp Xa Thái Quân mà hỏi! Hỏi ta cũng vô ích!",
                "Khà khà, chuyện này dễ thôi! Chuyện của Dương Gia quân lão đây có thể tự quyết, cứ nói là ta phái ngươi đi sẽ dễ dàng đầu quân! Tiện thể ngươi chuyển lời cho phu quân Dương Nghiệp của ta ở Nhạn Môn quan rằng: tiểu nhân lộng quyền, hà tất phải phô tài.",
                new List<QuestStep>()),
            // Bước 45→50 ở Dương Nghiệp (杨业.lua): chỉ GivePlayerExp yangjiajiang, không có danh vọng
            Q("tmt6", "tmt5", XA, DUONG, "Lời nhắn của Thái Quân", 658540, 0, 0,
                "Giúp ta chuyển lời cho phu quân Dương Nghiệp ở Nhạn Môn quan, đồng thời hỏi thăm tin tức về Bản đồ Sơn Hà Xã Tắc!",
                "Phu nhân thật có lòng! Được rồi, tiểu anh hùng lần đầu đến Nhạn Môn quan, cũng không tiện lên tiền tuyến ngay. Trước tiên hãy giúp ta trừng trị những tên tướng không giữ luật tự tiện hành động!",
                new List<QuestStep>()),
            // Bước 50→55: 10 Mộc bài từ Kiêu binh ở Nhạn Môn quan (game: Tống thương quân), GivePlayerExp shumupai, danh vọng 18
            Q("tmt7", "tmt6", DUONG, null, "Trừng trị Kiêu binh", 1976000, 0, 18,
                "Đến Nhạn Môn quan trừng trị một số Kiêu binh, thu về 10 Mộc bài.",
                "Quả nhiên thân thủ bất phàm, hoàn thành nhiệm vụ nhanh như vậy! Thế thì giao cho ngươi một nhiệm vụ khó khăn vậy: quân Liêu chưa gặp qua ngươi, hãy giúp ta qua quân doanh phe Liêu thám thính tin tức. Nghe nói ở Biện Kinh phủ có một người Hán tên là Hàn Trí Nhượng kết hôn cùng một thiếu nữ người Khiết Đan. Ngươi đến tìm ông ấy, nói là thông gia, chắc chắn sẽ được hậu đãi, tranh thủ thu thập tin tức!", new List<QuestStep>
            {
                Collect(NHAN_MON, "jxm_115", "Mộc bài", 10, 0.5, "Đã thu về 10 Mộc bài, quay về gặp Dương Nghiệp."),
            }),

            // ---------- Biện Kinh, Hạnh Hoa thôn: tìm Hàn Trí Nhượng ----------
            // Bước 55→60 ở Hàng xóm Hàn Trí Nhượng (韩智让邻居.lua): GivePlayerExp hanzhirang, Earn 1.200, danh vọng 15
            Q("tmt8", "tmt7", DUONG, HANG_XOM, "Tìm Hàn Trí Nhượng", 658540, 1200, 15,
                "Mau đến Biện Kinh phủ tìm Hàn Trí Nhượng lão nhân.",
                "Ngươi là họ hàng xa đến vấn an lão nhân ư? Tốt lắm, xem như ngươi có lòng! Mấy năm nay Hàn Trí Nhượng lão nhân chịu rất nhiều khổ sở, để tuổi già được yên bình, lão đã chuyển đến sống ở Hạnh Hoa thôn! Đừng quên nhắn giúp ta, lão còn nợ ta một nhát đao! Khà khà…",
                new List<QuestStep>()),
            // Bước 60→65→70 ở Trương Vân (张昀.lua): 10 bộ quan phục từ Quan sứ, trả GivePlayerExp eli, Earn 1.000, danh vọng 12
            Q("tmt9", "tmt8", TRUONG_VAN, null, "Đại hiệp Trương Vân", 1824000, 1000, 12,
                "Cư dân của Hạnh Hoa thôn đã đi đâu hết rồi, Hàn Trí Nhượng lão nhân ở đâu ư? Tìm ta có chuyện chi? Giúp ta lấy 10 bộ quan phục của bọn Quan sứ ở Hạnh Hoa thôn đã rồi hãy đến đây!",
                "Quả nhiên là hảo hán! Hàn Trí Nhượng vì muốn tránh loạn lạc đã ẩn tránh ở Tây Biện Kinh, tự mình đi tìm ông ta đi!", new List<QuestStep>
            {
                Collect(HANH_HOA, "jxm_396", "Quan phục", 10, 0.5, "Đã lấy được 10 bộ quan phục, quay về gặp Trương Vân."),
            }),
            // Bước 70→75 ở Hàn Trí Nhượng, Tây Biện Kinh (韩智让.lua): GivePlayerExp tandexialuo, Earn 1.000, danh vọng 15
            Q("tmt10", "tmt9", TRUONG_VAN, HAN, "Một nhát đao", 608000, 1000, 15,
                "Cư dân của Hạnh Hoa thôn đã đến Tây Biện Kinh lánh nạn, ngươi mau đến đó đi. Hàn Trí Nhượng đang ở Tây Biện Kinh (189, 174).",
                "Ta nhớ rồi, câu chuyện một nhát đao sau này ta sẽ kể ngươi nghe. Năm xưa ta có một hồng nhan tri kỷ người Khiết Đan, ta và nàng gặp nhau ở Nhạn Môn quan, rồi Khiết Đan đem quân đánh Trung Nguyên. Người Hán nói nàng là cẩu Khiết Đan, chửi và đánh đập nàng, ta cũng mang tiếng là gian tế. Sau này nàng quay về cố hương… Nếu có gặp, hãy nói rằng ta giới thiệu ngươi tới, có chuyện gì nàng sẽ giúp ngươi lo liệu. Tên nàng là Tiêu Yến Yến. Ngươi cũng có thể tìm Hàn Đức Nhượng, em trai ta!",
                new List<QuestStep>()),

            // ---------- Đại Thảo Nguyên, Bộ lạc Vương Kỳ: phò mã Mục Nghĩa ----------
            // Bước 75→80 ở Nhiêu Lân, Đại Thảo Nguyên 2 (饶麟.lua): GivePlayerExp dacaoyuan, Earn 1.000, danh vọng 15
            Q("tmt11", "tmt10", HAN, NHIEU, "Đại Thảo Nguyên", 608000, 1000, 15,
                "Hãy đến đại thảo nguyên ngoài Nhạn Môn quan tìm Tiêu Yến Yến hoặc Hàn Đức Nhượng!",
                "Họ Tiêu và họ Hàn đó đều thuộc dòng dõi quý tộc, một người Hán như ngươi sao có thể quen biết họ? Tên họ Hàn đó có lẽ vốn cũng là người Hán. Mấy hôm trước nghe Đại Vương nói lãnh địa Tống triều sắp thuộc về tay chúng ta rồi. Sao cứ nhắc đến Bản đồ Sơn Hà Xã Tắc hoài vậy? Ngươi đến Bộ lạc Vương Kỳ tìm phò mã Mục Nghĩa hỏi đi!",
                new List<QuestStep>()),
            // Bước 80→85 ở Thủ vệ bộ lạc, Đại Thảo Nguyên 1 (部落守卫.lua, lựa chọn quay về hỏi Nhiêu Lân), 85→90 ở Nhiêu Lân: GivePlayerExp huifu,
            // Earn 1.000, danh vọng 10. Lựa chọn hối lộ 50 lượng của server (nhảy thẳng tới bước 100, bỏ 30 danh vọng của Nhiêu Lân, Mục Nghĩa) không làm
            Q("tmt12", "tmt11", NHIEU, null, "Vượt ải Vương Kỳ", 608000, 1000, 10,
                "Ngươi đến Bộ lạc Vương Kỳ hỏi xem, may ra có chút manh mối. Đi qua Đại Thảo Nguyên 1 là tới.",
                "Ta đang phụ trách vận chuyển lương thực vào Bộ lạc Vương Kỳ, nhân cơ hội này có thể trà trộn để vào. Ngươi mau đến Kim Quang động và Long Hổ động lấy đủ Gấm vàng, Mục Lôi Văn Đao, Chỉ Nam Ngư về đây, rồi đích thân vận chuyển vào Bộ lạc Vương Kỳ giao tận tay phò mã Mục Nghĩa!", new List<QuestStep>
            {
                Talk(THU_VE, "Làm gì có tên người Hán nào? Phía trước là Bộ lạc Vương Kỳ nhưng ngươi không dễ dàng vào được đó đâu! Được người ủy thác đến tìm người thân và bạn bè ư? Vậy thì quay về hỏi Nhiêu Lân xem có cách nào vượt ải không."),
            }),
            // Bước 90→95 ở Mục Nghĩa (穆义.lua): server kiểm và lấy 20 Gấm vàng, 20 Mục Lôi Văn Đao, 15 Chỉ Nam Ngư (lời Nhiêu Lân ghi 10, 10, 5);
            // GivePlayerExp liaoguofuma, danh vọng 20
            Q("tmt13", "tmt12", NHIEU, MUC, "Lương thảo Vương Kỳ", 1710000, 0, 20,
                "Đến Kim Quang động lấy 20 Gấm vàng, 20 Mục Lôi Văn Đao từ Huyền Võ Đao, đến Long Hổ động lấy 15 Chỉ Nam Ngư từ Lưu Khấu, rồi đem đến Bộ lạc Vương Kỳ giao cho phò mã Mục Nghĩa.",
                "Những thứ này không phải là do Nhiêu Lân phụ trách mang lại hay sao? Nhiêu Lân lâm bệnh nên nhờ ngươi chuyển thay ư? Thôi được, ta nhận được rồi, ngươi yên tâm.", new List<QuestStep>
            {
                Collect(KIM_QUANG, "jxm_362", "Gấm vàng", 20, 0.5, "Đã có 20 Gấm vàng."),
                Collect(KIM_QUANG, "jxm_362", "Mục Lôi Văn Đao", 20, 0.5, "Đã có 20 Mục Lôi Văn Đao."),
                Collect(LONG_HO, "jxm_59", "Chỉ Nam Ngư", 15, 0.5, "Đã có đủ hàng, đem đến Bộ lạc Vương Kỳ giao cho phò mã Mục Nghĩa."),
            }),
            // Bước 95→105 ở Mục Nghĩa (say1401_13, mytalk2): GivePlayerExp zhenshishenfen, danh vọng 15
            Q("tmt14", "tmt13", MUC, MUC, "Thân phận thật", 570000, 0, 15,
                "Tại hạ có chuyện này muốn báo cho đại nhân: ta được một người bạn ủy thác đến thăm hỏi hai người. Các hạ có biết Tiêu Yến Yến và Hàn Đức Nhượng không?",
                "Hai cái tên này ngươi cũng dám tùy tiện nói ra sao? Yến Yến là tên cúng cơm của đương triều Tiêu Thái Hậu, Hàn Đức Nhượng là tên gốc Hán của đương triều Đại thừa tướng Gia Luật Long Vận. Thiếu hiệp là người Hán? Không giấu gì các hạ, ta vốn là Dương Gia Tứ Lang Dương Diên Huy, trên chiến trường thất lạc với tướng phụ, nhẫn nhục thu sinh, đổi tên thành Mục Nghĩa: chữ Mộc và chữ Dị ghép lại thành chữ Dương. Tiểu anh hùng mau đến Nhạn Môn quan báo cho phụ thân ta là Dương Nghiệp rằng Khiết Đan đã chuẩn bị 10 vạn binh mã sắp tấn công Nhạn Môn quan, còn bày Thiên Môn trận. Ta ở đây mọi việc bình yên, không phải lo lắng gì cả.",
                new List<QuestStep>()),
            // Bước 105→110 ở Dương Nghiệp: GivePlayerExp zhunbeichutao, danh vọng 18
            Q("tmt15", "tmt14", MUC, DUONG, "Mười vạn quân Liêu", 570000, 0, 18,
                "Tiểu anh hùng, ngươi mau đến Nhạn Môn quan báo cho phụ thân ta là Dương Nghiệp rằng Khiết Đan đã chuẩn bị 10 vạn binh mã sắp tấn công Nhạn Môn quan, còn bày Thiên Môn trận.",
                "Có thật không? Ngươi vừa từ chỗ Dương Diên Huy trở về ư? Nó vẫn còn sống trên thế gian, còn làm phò mã nước Liêu, ông trời đối đãi ta thật quá tốt rồi! Ngươi hãy nhanh chóng quay về báo với Diên Huy rằng hãy yên tâm, ta đã suy tính, nhất định sẽ chuẩn bị trước. Còn nữa, mẹ nó rất nhớ nó, có thời gian hãy quay lại thăm bà ấy.",
                new List<QuestStep>()),
            // Bước 110→115 ở Mục Nghĩa (mytalk1): chỉ GivePlayerExp wangqibuluo, không có danh vọng
            Q("tmt16", "tmt15", DUONG, MUC, "Hồi báo Tứ Lang", 608000, 0, 0,
                "Phiền bằng hữu hồi báo lại cho nhi tử Dương Diên Huy ở Bộ lạc Vương Kỳ.",
                "Phụ thân ta rất vui, nhờ ngươi nhắn rằng nếu có rảnh thì về thăm ư? Ta rất muốn về thăm phụ thân, nhưng bận rộn thế này sao đi được đây? Thay trang phục thường dân mà đi thì cần phải có lệnh bài và đổi sang trang phục của quân Tống mới qua được ải.",
                new List<QuestStep>()),
            // Bước 115→120 ở Mục Nghĩa: 1 Liêu Thông lệnh từ Sát thủ ngoại tộc, 1 Tống quân quân phục từ Tống đao binh ở Nhạn Môn quan;
            // GivePlayerExp chutao, danh vọng 25
            Q("tmt17", "tmt16", MUC, null, "Về thăm phụ mẫu", 1140000, 0, 25,
                "Liêu Thông lệnh có thể đánh Sát thủ ngoại tộc quanh Bộ lạc Vương Kỳ để lấy, quân phục Tống binh có thể đến Nhạn Môn quan đánh Tống đao binh để lấy!",
                "Lần này ta về thăm phụ mẫu, ngươi tranh thủ thời gian đến gặp Tiêu Thiên Hựu thăm dò về Bản đồ Sơn Hà Xã Tắc. Việc này rất quan trọng, có thể ảnh hưởng đến cơ nghiệp của cả Đại Tống, vì vậy nên thận trọng.", new List<QuestStep>
            {
                Collect(VUONG_KY, "jxm_111", "Liêu Thông lệnh", 1, 0.3, "Đã có Liêu Thông lệnh."),
                Collect(NHAN_MON, "jxm_116", "Tống quân quân phục", 1, 0.3, "Đã có Liêu Thông lệnh và quân phục Tống binh, đem về cho Mục Nghĩa."),
            }),

            // ---------- Thiên Môn đại trận: chọn phe ----------
            // Bước 120 ở Tiêu Thiên Hựu (萧天佑.lua): Liêu quốc → 125, GivePlayerExp xiaotianyou, danh vọng 25 ngay; Tống triều → 130, về Dương Nghiệp
            // → 135, GivePlayerExp huibao, danh vọng 25. Bước 125/135→136 ở Mộc Quế Anh: GivePlayerExp guojunpen. Hai nhánh cùng 570.000 nên kinh
            // nghiệm khai một lần lúc trả (570.000 + 150.000)
            Q("tmt18", "tmt17", TIEU, MQA, "Thiên Môn đại trận", 720000, 0, 0,
                "Ngươi là thuộc hạ của Mục Nghĩa, được phái đến góp sức kiến công lập nghiệp? Thật may, ta đang bày Thiên Môn trận để tấn công Nhạn Môn quan, tướng soái lại không đủ. Bản đồ Sơn Hà Xã Tắc là minh chứng cho thiên tử, là thánh vật trời ban, vốn là vật gia truyền của hoàng đế nhà Tống, không ngờ lại xuất hiện tại vùng Nhạn Môn quan. Ta dùng mười vạn tinh binh lập nên Thiên Môn đại trận vây quanh, chỉ cần nắm được nó trong tay, nước Đại Liêu ta sẽ nắm được thiên hạ!",
                "Nghe nói lần này ngươi muốn tham gia phá Thiên Môn Trận? Chuyện này không phải trò đùa, ngay cả ta dù đã nắm rõ mọi yếu điểm của Thiên Môn Trận cũng chưa nắm chắc phần thắng. Vì thế ta đã lệnh cho Phiêu Kỵ tướng quân Quách Quân Bằng đến Tương Dương (178, 175) lập nên Thiên Môn Trận cho quân sĩ ngày đêm rèn luyện, mong sớm tìm ra cách phá giải huyền cơ. Thiếu hiệp nếu muốn tham gia thì hãy đến đó rèn luyện trước.", new List<QuestStep>
            {
                new QuestStep
                {
                    Kind = "choose", Npc = TIEU, Need = 1, Say = "Lấy danh nghĩa phe nào để vào Thiên Môn trận đoạt Bản đồ Sơn Hà Xã Tắc?",
                    Opts = new List<QuestOpt>
                    {
                        new QuestOpt { Id = OPT_TONG, Label = "Tống triều", Side = "tong", Say = "Làm sao ta có thể sát hại tướng lĩnh quân Tống? Hay là quay về báo cho lão tướng quân Dương Nghiệp vậy." },
                        new QuestOpt { Id = OPT_LIEU, Label = "Liêu quốc", Side = "lieu", Fame = 25, Say = "Thôi được, quân Tống vô đạo như vậy, ta sẽ lấy danh nghĩa tướng lĩnh Liêu quốc vào Thiên Môn trận đoạt Bản đồ Sơn Hà Xã Tắc. Chi bằng tìm Mộc Quế Anh ở Biện Kinh thám thính tình hình trước." },
                    },
                },
                Talk(DUONG, "A! Sơn Hà Xã Tắc Đồ quả nhiên đã xuất hiện rồi, thật là nghiệp chướng! Lão phu hi vọng thiếu hiệp hãy nhanh chóng đến Thiên Môn Trận đoạt lấy Sơn Hà Xã Tắc Đồ. Hãy tìm Mộc Quế Anh ở Biện Kinh thám thính tình hình trước.", 25, OPT_TONG),
            }),
            // Bước 136→137 ở Quách Quân Bằng (tmz_npc.lua: GivePlayerExp guojunpen), thắng một trận Thiên Môn Trận (bước battle với Map là bản đồ
            // Thiên Môn Trận: phe mình đạt 1.000 điểm, Game.EndTmt; docs/thiet-ke/nhiem-vu-thien-mon-tran-chien.md), 137→138 ở Quách Quân Bằng
            // (GivePlayerExp yanwushengli). Không có danh vọng
            Q("tmt19", "tmt18", QUACH, null, "Diễn võ Thiên Môn Trận", 450000, 0, 0,
                "Như lời Mộc tướng quân đã nói, thật sự ta đã lập nên trận pháp. Thiếu hiệp có thể tham gia thử nghiệm một trận, chiến thắng rồi hãy đến tìm ta.",
                "Xem ra các hạ đã rõ cách bày bố Thiên Môn Trận rồi, hãy mau về bẩm báo với Mộc tướng quân đi.", new List<QuestStep>
            {
                new QuestStep { Kind = "battle", Map = ThienMonTran.MAP, Need = 1, Say = "Chiến thắng 1 lần Thiên Môn Trận, quay về gặp Quách Quân Bằng ở Tương Dương." },
            }),
            // Bước 138→139 ở Mộc Quế Anh (GivePlayerExp yanwushengli), hạ quân quan Liêu Gia Luật Bảo Đồ ở Nhạn Môn quan (194,195; tmz_task_npc.lua,
            // GivePlayerExp liaojunjunguan; server cấp 70), 140→141 ở Mộc Quế Anh (GivePlayerExp huibingmuguiying). Không có danh vọng; hết chuỗi
            Q("tmt20", "tmt19", MQA, null, "Bản đồ Sơn Hà Xã Tắc", 850000, 0, 0,
                "Lần này thiếu hiệp vượt ải nắm được bao nhiêu khả năng chiến thắng? Khoảng năm phần, hoặc ít hơn ư? Chẳng lẽ lại là vì mảnh bản đồ Sơn Hà Xã Tắc? Thám tử quân ta hồi báo, mảnh bản đồ đã bị bí mật mang đến Nhạn Môn quan rồi, có lẽ giờ đang trên đường ra thảo nguyên. Thiếu hiệp hãy tìm quân quan quân Liêu ở Nhạn Môn quan (194, 195) đoạt lại bản đồ.",
                "Xem ra quân Liêu đã đổi hướng đi, bản đồ đã bị hộ tống chuyển về rồi. Thiếu hiệp chớ lo âu, ngày sau nếu muốn thám thính thêm thông tin hãy đến đây tìm ta.", new List<QuestStep>
            {
                Boss(NHAN_MON, "jxm_116", "Gia Luật Bảo Đồ", "Hạ được Gia Luật Bảo Đồ nhưng lục khắp nơi cũng không thấy bản đồ, hãy quay về tìm Mộc Quế Anh hỏi thăm tin tức."),
            }),
        };

        /// <summary>
        /// NPC chuỗi cần mà dữ liệu bản đồ chưa có. Chỗ đứng theo bảng chỗ đứng NPC của server (npc_pos_info.txt; Quách Quân Bằng theo lời Mộc Quế Anh,
        /// Tương Dương 178,175; Binh Bộ Thị Lang 194,176; Hàn Trí Nhượng theo task_info, Tây Biện Kinh 189,174) đổi bằng Tools/Jx2Gen/npc_spot.py.
        /// Model theo bảng mẫu NPC của client (mẫu → kiểu hiển thị): đã có trong game thì chép (佘太君, 张昀, 饶麟, 部落守卫, 穆义, 萧天佑 trong
        /// Jx2Npcs; 兵部侍郎 → 程颐 như Công Tôn Thư; 韩智让 → 谪臣 như Dã Tẩu; Quách Quân Bằng lấy kiểu game đã gán cho 骠骑将军郭君鹏);
        /// Dương Nghiệp (杨业), Tống quân trưởng hộ vệ (宋军护卫队长 → 天王副帮主) là model mới khai ở PETS của gen_npcs.py
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = THI_LANG, Name = "Binh Bộ Thị Lang", Role = null, Map = "jx200", X = 284.5, Y = 167.5, Look = new Look { Body = "human", Model = Jx2Npcs.KM_CONGTONTHU, Scale = 1 } }, // 兵部侍郎 (194,176), mẫu 程颐
            new NpcDef { Id = XA, Name = "Xa Thái Quân", Role = null, Map = "jx219", X = 328.5, Y = 309.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_066_066_066a:60", Scale = 1 } }, // 佘太君 (191,195), autoexec.lua
            new NpcDef { Id = HO_VE, Name = "Tống quân trưởng hộ vệ", Role = null, Map = "jx604", X = 106.5, Y = 183.5, Look = new Look { Body = "human", Model = Jx2Npcs.TMT_HOVE, Scale = 1 } }, // 宋军护卫队长 (164,181), mẫu 天王副帮主
            new NpcDef { Id = DUONG, Name = "Dương Nghiệp", Role = null, Map = "jx604", X = 106.5, Y = 162.5, Look = new Look { Body = "human", Model = Jx2Npcs.TMT_DUONGNGHIEP, Scale = 1 }, Hint = "Dương lão tướng quân" }, // 杨业 (168,179)
            new NpcDef { Id = TRUONG_VAN, Name = "Trương Vân", Role = null, Map = "jx202", X = 184.5, Y = 213.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, Hint = "Đại hiệp" }, // 张昀 (177,187)
            new NpcDef { Id = HAN, Name = "Hàn Trí Nhượng", Role = null, Map = "jx203", X = 88.5, Y = 69.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011a:60", Scale = 1 } }, // 韩智让 (189,174), mẫu 谪臣
            new NpcDef { Id = NHIEU, Name = "Nhiêu Lân", Role = null, Map = "jx602", X = 173.5, Y = 111.5, Look = new Look { Body = "human", Model = "jx2:passby_095_095_095a:60", Scale = 1 } }, // 饶麟 (197,189)
            new NpcDef { Id = THU_VE, Name = "Thủ vệ bộ lạc", Role = null, Map = "jx601", X = 117.5, Y = 45.5, Look = new Look { Body = "human", Model = "jx2:passby_093_093_093a:60", Scale = 1 } }, // 部落守卫 (196,178)
            new NpcDef { Id = MUC, Name = "Mục Nghĩa", Role = null, Map = "jx600", X = 161.5, Y = 117.5, Look = new Look { Body = "human", Model = "jx2:passby_081_081_081a:45", Scale = 1 }, Hint = "Phò mã" }, // 穆义 (193,185)
            new NpcDef { Id = TIEU, Name = "Tiêu Thiên Hựu", Role = null, Map = "jx600", X = 133.5, Y = 82.5, Look = new Look { Body = "human", Model = "jx2:enemy_064_064b_064b:55", Scale = 1 }, Hint = "Đại tướng quân" }, // 萧天佑 (194,179)
            new NpcDef { Id = QUACH, Name = "Quách Quân Bằng", Role = null, Map = "jx350", X = 96.5, Y = 124.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, Hint = "Phiêu Kỵ tướng quân" }, // 骠骑将军郭君鹏 (178,175)
        };
    }
}
