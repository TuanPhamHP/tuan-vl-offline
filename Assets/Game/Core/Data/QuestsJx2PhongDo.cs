// Chuỗi Phong Đô Quỷ Thành của thế giới JX2 (biến 1402, vòng A9 của nhiem-vu-danh-vong.md, docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần A;
// chủ dự án giao 28/12/2026), dựng theo server JX2 gốc: script/中原二区/成都/npc/难民.lua (bước 0→10), 江津村/npc/张霆.lua (10→20), 峨嵋/npc/阳月师太.lua
// (20→50, 75→80), 封魔洞一层/npc/蓝野鬼.lua (35→40), 中原一区/少林/npc/玄灭尊者.lua (50→60), 武当/npc/集缘真人.lua (60→70), trap 江津村to丰都.lua
// (70→75), 成都/npc/王瑾.lua (80→85), online/crosscountry/吴越老祖.lua (85→90, hạ Ngô Việt Lão Tổ). Chuỗi không đi qua GivePlayerAward: danh vọng là
// ModifyReputation ở từng NPC (cộng 136), kinh nghiệm là GivePlayerExp(SkeyFDGC, "fengduguicheng1…11") đọc settings/task/world_task_exp.ini mục
// [fengduguicheng] (cộng 419.775), tiền là Earn (cộng 10.000 đồng). Mỗi việc ở đây là một lần thưởng của server; danh vọng đặt đúng chỗ server cộng:
// lúc trả ở QuestDef.FameFix, giữa việc ở QuestStep.Fame. Kinh nghiệm, tiền chỉ khai được ở việc, nên lần thưởng giữa việc cộng vào lúc trả.
// Cấp nhận 40 theo điều kiện GetLevel() >= 40 của Nạn dân (task_info.txt không ghi cấp). Ngô Việt Lão Tổ (吴越老祖) là boss cấp 90 ở Thiên Sư động
// tầng 2, dữ liệu quái đặt tên Tà Tiên Nhân theo npc_replace_name_old.txt (jxm_391).
// Lệch server [Đ]: vật phẩm bán ở tiệm phái, tiệm vũ khí (Phá Ma Chú, Thiên Phật Châu ở Tổ Văn Đạt; Xá Lợi Kim Đơn ở Diệp Tử Hinh; Chiết Xung Bút ở
// tiệm vũ khí) bán ở Ngự Các khóa 1 linh thạch khóa như vật nhiệm vụ khác; không kiểm mang theo Xá Lợi, Thiên Phật Châu, Độn ẩn linh phù lúc vào
// Phong Đô nên không tặng Độn ẩn linh phù; Trương Đình đổi 15 Tuyết Phách lấy 10 U Hồn chưa làm.
// Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World trong phần khởi tạo (QuestsJx2 nối danh sách này lúc khởi tạo, World đọc QuestsJx2.NPCS).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2PhongDo
    {
        public const string ARC = "Phong Đô Quỷ Thành";
        public const string FIRST = "pd1", LAST = "pd10";
        /// <summary>Danh vọng cả chuỗi theo server (11 lần ModifyReputation): test so tổng</summary>
        public const double FAME_TOTAL = 136;
        /// <summary>Kinh nghiệm cả chuỗi theo server (world_task_exp.ini [fengduguicheng] 1 tới 11)</summary>
        public const double XP_TOTAL = 419775;
        /// <summary>Tiền cả chuỗi theo server (11 lần Earn), tính bằng đồng</summary>
        public const double GOLD_TOTAL = 10000;
        /// <summary>Cấp nhận theo 难民.lua (GetLevel() >= 40)</summary>
        public const double LVL = 40;

        // NPC có sẵn trong dữ liệu thành: Nạn dân (难民, Thành Đô 233,244), Vương Cẩn (王瑾, Thành Đô 222,226)
        public const string NAN_DAN = "jx300_35", VUONG_CAN = "jx300_47";
        // NPC dựng thêm (NPCS bên dưới), đứng đúng map và chỗ của server (npc_pos_info.txt) đổi bằng npc_spot.py
        public const string TRUONG_DINH = "jx306_truongdinh", DUONG_NGUYET = "jx303_duongnguyet", LAM_DA_QUY = "jx319_lamdaquy",
            HUYEN_DIET = "jx204_huyendiet", TAP_NGUYEN = "jx312_tapnguyen";
        // Vật phẩm server mua ở tiệm phái, tiệm vũ khí; game bán ở Ngự Các khóa (Shops.NGU_CAC_QUEST), tranh client ô 685 tới 688
        public const string PHA_MA_CHU = "pha_ma_chu", XA_LOI = "xa_loi_kim_don", THIEN_PHAT = "thien_phat_chau", CHIET_XUNG = "chiet_xung_but";

        // Quái của bước (Jx2Npcs): Phong Ma động 2 jx320 Du Hồn jxm_353 (task_info.txt: "tầng 2 Phong Ma động, đánh Du Hồn lấy U Hồn"); Phong Đô jx307 bãi
        // Tiểu Hồng đao quỷ jxm_347;
        // Thiên Sư động 2 jx314 Tà Tiên Nhân jxm_391 (吴越老祖, boss cấp 90)
        const string PHONG_MA_2 = "jx320", PHONG_DO = "jx307", THIEN_SU_2 = "jx314";
        public const string DU_HON = "jxm_353", NGO_VIET = "jxm_391";
        /// <summary>Bãi Tiểu Hồng đao quỷ (cấp 53, bãi thấp nhất của Phong Đô): chỗ đặt vật của bước thám thính</summary>
        const string TIEU_HONG_DAO = "jxm_347";

        static QuestStep Talk(string npc, string say, double fame = 0) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say, Fame = fame };
        static QuestStep Give(string npc, string item, double need, string say = null, double fame = 0) => new QuestStep { Kind = "give", Npc = npc, Item = item, Need = need, Say = say, Fame = fame };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        /// <summary>
        /// Tới nơi: vật đặt quanh bãi near, đứng sát là xong (trap 江津村to丰都 của server đặt bước 75 khi vào Phong Đô). Không đặt quanh cổng vào vì
        /// cổng vào Phong Đô nằm sát cổng dịch chuyển về Giang Tân Thôn
        /// </summary>
        static QuestStep Reach(string map, string obj, string near, string say) => new QuestStep { Kind = "reach", Map = map, Obj = obj, Near = near, Need = 1, Say = say };
        /// <summary>Một việc của chuỗi: xp, gold, fame đúng số server của các lần thưởng gói trong việc (fame là phần cộng lúc trả)</summary>
        static QuestDef Q(string id, string after, string giver, string to, string name, double xp, double gold, double fame, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = giver, To = to, Lvl = LVL, Xp = xp, Gold = gold, FameFix = fame, Text = text, Done = done, Steps = steps };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            // ---------- Thành Đô, Giang Tân thôn: yêu ma ở Giang Tân ----------
            // 难民.lua bước 0→5→10 (cấp 40): 2 Bánh Ngô (1,1,1), Earn 500, fengduguicheng1 5.365, danh vọng 5
            Q("pd1", null, NAN_DAN, null, "Nạn dân Giang Tân", 5365, 500, 5,
                "Làm ơn cho tôi 2 cái bánh ngô! Mấy ngày nay tôi chẳng có gì để ăn.",
                "Xin đa tạ! Chúng tôi đều là người của Giang Tân thôn, nơi đó đột nhiên xuất hiện nhiều yêu ma quỷ quái, mong đại hiệp ra tay giúp đỡ! Có vị đại hiệp tên là Trương Đình đang diệt trừ bọn yêu quái ở đó, có việc gì cứ hỏi y.", new List<QuestStep>
            {
                Give(NAN_DAN, "banh_ngo", 2, "Nạn dân nhận 2 cái bánh ngô, ăn ngấu nghiến."),
            }),
            // 张霆.lua fengdu bước 10→15→20: 10 Phá Ma Chú (2,3,12), Earn 800, fengduguicheng2 8.990, danh vọng 10
            Q("pd2", "pd1", TRUONG_DINH, null, "Thi độc", 8990, 800, 10,
                "Ta đã trúng Thi độc, mau tìm 10 Phá Ma Chú đến khắc chế chúng!",
                "Hay lắm! Đa tạ bằng hữu tương trợ! Ta vốn nghĩ chỉ cần một mình ta cũng có thể đuổi bọn yêu ma quỷ quái nhưng xem ra không được. Hãy đến Nga My sơn tìm Dương Nguyệt Sư Thái, với pháp lực của bà ta không chừng sẽ có cách đối phó.", new List<QuestStep>
            {
                Give(TRUONG_DINH, PHA_MA_CHU, 10, "Trương Đình dùng Phá Ma Chú áp chế thi độc."),
            }),

            // ---------- Nga My, Phong Ma động ----------
            // 阳月师太.lua bước 20→25→30: 1 Xá Lợi Kim Đơn (2,3,7), Earn 1.000, fengduguicheng3 16.530, danh vọng 15
            Q("pd3", "pd2", DUONG_NGUYET, null, "Phong Ma động", 16530, 1000, 15,
                "Đúng là nghiệp chướng! Đám yêu nghiệt này nhất định là từ dưới Phong Ma động chạy ra. Năm xưa lão ni đã giam chúng ở đó nên mới để lại hậu hoạn cho thôn dân! Ngươi hãy đi lấy 1 viên Xá Lợi Kim Đơn, ta sẽ làm phép giúp ngươi đến Phong Ma động diệt trừ yêu ma.",
                "Năm xưa khi ta giam chúng trong động đã mất rất nhiều chân khí, bây giờ không thể trực tiếp đối đầu với chúng. Ta đã làm phép, hiện giờ ngươi có thể tự do ra vào Phong Ma động.", new List<QuestStep>
            {
                Give(DUONG_NGUYET, XA_LOI, 1, "Dương Nguyệt Sư Thái nhận Xá Lợi Kim Đơn, bắt đầu làm phép."),
            }),
            // 阳月师太.lua bước 30→35: 10 U Hồn (2,1,51) từ Du Hồn ở Phong Ma động tầng 2, Earn 800, fengduguicheng4 43.500, danh vọng 10. Tỉ lệ rơi
            // 50% [Đ]; lối đổi 15 Tuyết Phách lấy 10 U Hồn ở Trương Đình (huanyouhun) chưa làm
            Q("pd4", "pd3", DUONG_NGUYET, null, "U Hồn", 43500, 800, 10,
                "Trong Phong Ma động có con yêu quái tên là Du Hồn, khi nó bị tiêu diệt sẽ dồn tất cả sức mạnh kết thành U Hồn. Ngươi hãy lấy 10 viên cho ta, ta có thể biết được tình hình của bọn chúng để tính bước tiếp theo. Du Hồn ở tầng 2 Phong Ma động; nếu thực lực của ngươi chưa đủ thì hãy đến Giang Tân thôn tìm đại hiệp Trương Đình nhờ giúp đỡ.",
                "Hay lắm! Ta cảm thấy trong đó có chút sức mạnh nhỏ nhoi. Điều đó chứng tỏ nhất định có kẻ khác mở cửa động Phong Ma.", new List<QuestStep>
            {
                Collect(PHONG_MA_2, DU_HON, "U Hồn", 10, 0.5, "Đã lấy đủ 10 viên U Hồn, quay về gặp Dương Nguyệt Sư Thái."),
            }),
            // Bước 35→40 ở Lam Dã Quỷ (蓝野鬼.lua, không thưởng); 40→45 ở Dương Nguyệt: Earn 800, fengduguicheng5 35.235, danh vọng 10
            Q("pd5", "pd4", DUONG_NGUYET, null, "Kẻ mở cửa động", 35235, 800, 10,
                "Nhất định có kẻ khác mở cửa động Phong Ma. Ngươi mau đến Phong Ma động hỏi Lam Dã Quỷ kẻ nào đã mở cửa động.",
                "Ngươi nói Phong Đô Quỷ Thành đã xuất hiện ở phía đông Giang Tân thôn? Không thể nào! Ma tướng của Quỷ Thành không thể có sức mạnh lớn đến như vậy, trừ phi chúng có bản đồ Sơn Hà Xã Tắc. Ngươi mau đi điều tra rõ!", new List<QuestStep>
            {
                Talk(LAM_DA_QUY, "Không phải ta làm! Thật sự không phải ta làm mà! Ngươi đến Phong Đô Quỷ Thành xem thử. Gần đây lão đại chúng tôi đột nhiên xuất hiện ở nhân gian, nhất định là lão đại thả chúng tôi ra!"),
            }),
            // Bước 45→50 ở Dương Nguyệt: 2 Xá Lợi Kim Đơn (server kiểm 2, trừ 1, viên kia mang theo vào Quỷ Thành; game không kiểm mang theo nên trừ cả
            // hai [Đ]), Earn 800, fengduguicheng6 34.800, danh vọng 10 ở bước; 50→55 ở Huyền Diệt Tôn Giả: Earn 800, fengduguicheng7 35.525, danh vọng 11
            Q("pd6", "pd5", DUONG_NGUYET, HUYEN_DIET, "Vào Quỷ Thành", 34800 + 35525, 800 + 800, 11,
                "Hiện giờ ngươi chưa thể vào Quỷ Thành được. Hãy đi lấy 2 viên Xá Lợi Kim Đơn đến đây.",
                "Ra là vậy! Không ngờ Phong Đô Quỷ thành lại xuất hiện ở nhân gian. Với sức lực của sư thái kết hợp với Xá Lợi Kim Đơn vẫn chưa đủ, ta sẽ giúp thí chủ.", new List<QuestStep>
            {
                Give(DUONG_NGUYET, XA_LOI, 2, "Hai viên kim đơn này giúp ngươi tránh yêu khí nhập thể. Ngoài ra với công lực của ta không đủ giúp ngươi xâm nhập Quỷ Thành an toàn. Hãy đến Thiếu Lâm Tự tìm Huyền Diệt Tôn Giả, ông ta ở trong Tháp Lâm, với công lực của ông ta có thể giúp ngươi vào Quỷ Thành.", 10),
            }),

            // ---------- Thiếu Lâm, Võ Đang: Thiên Phật Châu, Độn ẩn linh phù ----------
            // 玄灭尊者.lua bước 55→60: 2 Thiên Phật Châu (2,3,4; server kiểm 2, trừ 1 [Đ] như trên), Earn 1.000, fengduguicheng8 35.525, danh vọng 12
            Q("pd7", "pd6", HUYEN_DIET, null, "Thiên Phật Châu", 35525, 1000, 12,
                "Thí chủ hãy giúp ta tìm 2 xâu Thiên Phật Châu về trước đã!",
                "Ta đã phù phép để yêu ma không nhập được vào ngươi. Nhớ lấy! Phép thuật ta chỉ giúp ngươi phòng thân chứ không thể đi lại trong Quỷ thành. Ngươi phải đến Võ Đang tìm Tập Nguyên chân nhân thỉnh Độn ẩn linh phù mới có thể đi lại trong Quỷ thành.", new List<QuestStep>
            {
                Give(HUYEN_DIET, THIEN_PHAT, 2, "Huyền Diệt Tôn Giả nhận Thiên Phật Châu, chắp tay niệm chú."),
            }),
            // 集缘真人.lua bước 60→65→70: 1 Chiết Xung Bút (0,9,76) và 1 Chu Sa (2,2,30), Earn 1.000, fengduguicheng9 44.805, danh vọng 15. Server tặng
            // Độn ẩn linh phù (2,1,150) để mang vào Quỷ Thành; game không kiểm mang theo nên không tặng [Đ]
            Q("pd8", "pd7", TAP_NGUYEN, null, "Độn ẩn linh phù", 44805, 1000, 15,
                "Thì ra là vậy! Ngươi hãy tìm 1 cây Chiết Xung Bút và 1 phần Chu Sa về đây, ta sẽ vẽ cho ngươi 1 lá Độn ẩn linh phù.",
                "Hay lắm! Hãy cầm lấy tấm Độn ẩn linh phù này, mang theo cùng Xá Lợi Kim Đơn và Thiên Phật Châu thì mới bình an ra vào Phong Đô Quỷ Thành. Ta đã từng vào Phong Đô Quỷ Thành một lần, trong đó rất nguy hiểm, ngươi điều tra xong lập tức quay về báo tin cho Dương Nguyệt Sư Thái biết.", new List<QuestStep>
            {
                Give(TAP_NGUYEN, CHIET_XUNG, 1, "Tập Nguyên Chân Nhân nhận Chiết Xung Bút."),
                Give(TAP_NGUYEN, "chu_sa", 1, "Tập Nguyên Chân Nhân mài Chu Sa, vẽ Độn ẩn linh phù."),
            }),

            // ---------- Phong Đô, Thành Đô, Thiên Sư động ----------
            // Trap 江津村to丰都 bước 70→75 (vào Phong Đô); 阳月师太.lua bước 75→80: Earn 1.200, fengduguicheng10 43.500, danh vọng 18
            Q("pd9", "pd8", TAP_NGUYEN, DUONG_NGUYET, "Thám thính Quỷ Thành", 43500, 1200, 18,
                "Đem theo Xá Lợi Kim Đơn, Thiên Phật Châu, Độn ẩn linh phù đến Phong Đô Quỷ Thành ở phía đông Giang Tân thôn điều tra, xong quay về báo tin cho Dương Nguyệt Sư Thái.",
                "Xem ra đành phải tìm cô ta rồi. Cô ta chính là sư muội của ta, võ công cao hơn ta rất nhiều nhưng năm xưa đã cực lực phản đối ta giam bọn yêu ma ở Phong Ma động; ta trẻ tuổi cố chấp không nghe nên gây ra đại họa hôm nay. Cô ta đã bị ta trục xuất khỏi sư môn, lúc trước có người thấy cô ta ở Thành Đô, tên tục gia là Vương Cẩn.", new List<QuestStep>
            {
                Reach(PHONG_DO, "Quỷ Thành Phong Đô", TIEU_HONG_DAO, "Đã dò xét Phong Đô Quỷ Thành, nơi này âm khí ngút trời. Quay về Nga My báo cho Dương Nguyệt Sư Thái."),
            }),
            // 王瑾.lua bước 80→85: Earn 1.300, fengduguicheng11 116.000, danh vọng 20 (cộng ở bước gặp Vương Cẩn); 吴越老祖.lua bước 85→90: hạ Ngô Việt Lão
            // Tổ, server không thưởng. Server cho kinh nghiệm, tiền ngay lúc gặp Vương Cẩn; game chỉ khai được ở lúc trả nên nhận sau khi hạ Ngô Việt [Đ]
            Q("pd10", "pd9", DUONG_NGUYET, VUONG_CAN, "Ngô Việt Lão Tổ", 116000, 1300, 0,
                "Ngươi hãy đi tìm Vương Cẩn ở Thành Đô và nói năm xưa là do ta không đúng với cô ta, mong cô ta hãy lấy việc cứu sinh linh đồ thán làm trọng và chỉ cách đuổi bọn Quỷ Thành khỏi nhân gian.",
                "Ngươi đã đánh bại được Ngô Việt Lão Tổ? Không có sức hắn giúp, phong ấn Phong Ma động sẽ dần yên. Ta sẽ báo tin cho sư tỷ, nàng nghe chắc cũng nhẹ lòng.", new List<QuestStep>
            {
                Talk(VUONG_CAN, "Cuối cùng cô ta cũng chịu đến tìm ta. Thật ra mấy năm nay ta cũng không giận cô ta, chỉ chuyên tâm thanh tu trên núi. Theo ta tính, bản đồ Sơn Hà Xã Tắc đã bị chia thành nhiều mảnh, chỉ dựa vào sức mạnh của yêu quái thì không thể mở phong ấn được, nhất định là có người khác giúp sức. Người đó là Ngô Việt Lão Tổ ở Thiên Sư động Thanh Thành sơn, sức mạnh của hắn ngay cả chưởng môn các phái ở Trung Nguyên liên thủ cũng không bì được, huống chi bây giờ hắn lại có mảnh bản đồ Sơn Hà Xã Tắc trong tay. Phong Ma động nhất định là do hắn mở.", 20),
                Kill(THIEN_SU_2, NGO_VIET, 1, "Thành công đánh bại Ngô Việt Lão Tổ. Quay về Thành Đô báo cho Vương Cẩn."),
            }),
        };

        /// <summary>
        /// NPC chuỗi cần mà dữ liệu bản đồ chưa có (đứng ngoài thành, ở map môn phái, dã ngoại và hang): chỗ đứng theo bảng NPC của client
        /// (npc_pos_info.txt) đổi bằng Tools/Jx2Gen/npc_spot.py; model chép kiểu hiển thị game đã gán cho tên đó (Jx2Npcs.KIND), đều đã nhập
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = TRUONG_DINH, Name = "Trương Đình", Role = null, Map = "jx306", X = 93.5, Y = 53.5, Look = new Look { Body = "human", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, Hint = "Đại hiệp diệt yêu" }, // 张霆 (191,167), 江湖豪杰
            new NpcDef { Id = DUONG_NGUYET, Name = "Dương Nguyệt Sư Thái", Role = null, Map = "jx303", X = 125.5, Y = 165.5, Look = new Look { Body = "human", Female = true, Model = "jx2:passby_027_027b_027b:60", Scale = 1 } }, // 阳月师太 (205,193), 峨嵋副掌门
            new NpcDef { Id = LAM_DA_QUY, Name = "Lam Dã Quỷ", Role = null, Map = "jx319", X = 42.5, Y = 167.5, Look = new Look { Body = "human", Model = "jx2:enemy_079_079_079f:60", Scale = 0.77 } }, // 蓝野鬼 (202,180), 蓝刀鬼
            new NpcDef { Id = HUYEN_DIET, Name = "Huyền Diệt Tôn Giả", Role = null, Map = "jx204", X = 213.5, Y = 93.5, Look = new Look { Body = "human", Model = "jx2:passby_024_024b_024b:60", Scale = 1 } }, // 玄灭尊者 (216,191), 少林方丈
            new NpcDef { Id = TAP_NGUYEN, Name = "Tập Nguyên Chân Nhân", Role = null, Map = "jx312", X = 226.5, Y = 154.5, Look = new Look { Body = "human", Model = "jx2:passby_031_031b_031b:60", Scale = 1 } }, // 集缘真人 (231,203), 武当副掌门
        };
    }
}
