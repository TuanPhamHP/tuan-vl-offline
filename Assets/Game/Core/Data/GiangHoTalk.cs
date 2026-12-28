// Câu nói của giang hồ 100 bot (bản đầu, chờ chủ dự án duyệt toàn bộ ở trang duyệt vòng sau). Giọng bỗ bã kiểu game thủ, chửi thề chỉ
// viết tắt, không xúc phạm nặng (danh sách BANNED). Chống lặp bằng ba lớp: mẫu có chỗ chọn [a|b|c] nên một mẫu ra nhiều câu; bộ biến
// kiểu gõ (không dấu, viết tắt, gõ sai) làm cùng một ý ra nhiều bản; Sim/Game.GiangHo.cs nhớ câu gần nhất của mỗi kênh để không nói lại.
using System;
using System.Collections.Generic;
using System.Text;

namespace LacKiem.Data
{
    public static class GiangHoTalk
    {
        /*
         * Mẫu câu theo tình huống. [a|b|c]: chọn một; {khóa}: điền lúc nói — map (map bot đang ở), boss, lvl (cấp bot), ten (bot khác đang
         * online), sect (phái bot), sect2 (phái khác), tier (mức Tàng Kiếm), item (món đồ), gia (giá), goods (món hàng), n (số).
         */
        public static readonly Dictionary<string, string[]> SAY = new Dictionary<string, string[]>
        {
            ["on"] = new[]
            {
                "[alo|hello|chào] ae", "[vào|lên] game cái nào", "ae còn ai online không", "điểm danh phát", "vừa đi làm về, mệt [vl|thật sự]",
                "tan học rồi, cày thôi ae", "[chào|hi] cả nhà, nay đi đâu đây", "ai pt không cho tôi một chân", "vào xem có gì mới không",
                "cơm nước xong rồi, chiến thôi", "ngủ trưa dậy, lên tí", "mới mở máy, lag [quá|vl]",
            },
            ["off"] = new[]
            {
                "tôi off đây ae", "đi ngủ đây, mai cày tiếp", "vợ gọi rồi, off [đây|nhé]", "mẹ bắt đi học bài, bb ae", "treo máy đi ngủ, đứa nào pk tôi là biết tay",
                "out đây, đánh mãi không lên cấp nản [vl|ghê]", "đi ăn cơm đã, tí vào", "sập nguồn đây ae", "mai đi làm sớm, ngủ thôi",
            },
            ["back"] = new[]
            {
                "lâu lắm mới vào, có gì mới không ae", "nghỉ mấy hôm giờ quay lại, còn ai nhớ tôi không", "đi công tác về, cày bù thôi",
                "bỏ game được [3|4|5] ngày lại nhớ, quay lại đây",
            },
            ["chem"] = new[]
            {
                "server này đông vui phết", "có ai biết {map} quái nhiều không", "{sect} giờ mạnh [vl|thật], không ai đỡ nổi", "{sect2} yếu như sên ae ạ",
                "đố ae {sect} với {sect2} phái nào mạnh hơn", "hôm qua đi Tàng Kiếm gặp đội gà, chết [10|15|20] lần", "tìm vợ trong game, ai nhận không",
                "có ai ở {map} không, đi cùng cho vui", "ai cho xin bình máu với, nghèo [quá|vl]", "{ten} ơi trả tiền tôi mượn hôm qua đi",
                "game cày mệt nhưng vui [phết|ghê]", "nay mưa, ở nhà cày cả ngày", "lag không ae hay mạng nhà tôi", "ai bày bán ở Tuyền Châu thì ghé tôi mua với",
                "nhặt được [3|4|5] món tím mà bán chả ai mua", "đánh {map} [cả buổi|hai tiếng] mới lên được nửa cấp", "{ten} đâu rồi, nãy còn thấy",
                "đêm nay ai đi boss không", "tôi mà có tiền là mua ngựa xịn rồi", "hỏi thật ae chơi bao lâu rồi", "nghe nói {map} có boss rơi đồ cam",
                "đứa nào đứng giữa đường Tuyền Châu chắn lối thế", "server nay sao vắng [thế|vậy]", "ae có thấy {ten} hay ks không",
            },
            ["khoe"] = new[]
            {
                "vừa lên cấp {lvl} rồi ae", "nhặt được {item}, đẹp [vl|quá]", "cấp {lvl} rồi, đứa nào solo không", "solo boss {boss} một mình luôn nhé",
                "đập +{n} ăn ngay phát đầu, nhân phẩm vô cực", "ra đồ xịn rồi, giờ ai đánh lại tôi", "một ngày lên [2|3] cấp, ai bằng",
            },
            ["cay"] = new[]
            {
                "đứa nào vừa giết tôi ở {map} ra đây", "lại chết, lag [vl|vcl]", "boss {boss} đánh đau [vl|thật], chết [2|3|4] lần rồi", "đập đồ hỏng [3|4|5] lần liền, nghỉ game",
                "ks cái gì mà ks, quái của tôi mà", "{ten} ks quái của tôi mãi", "mất [hai|ba] tiếng kinh nghiệm vì một phát lag", "lại rớt mạng",
                "cường hóa tạch, buồn đời", "đi {map} một mình bị quái vây chết", "vừa mua đồ xong thì nhặt được món xịn hơn, cay", "hết thuốc giữa bãi, chết như ngóe",
            },
            ["hoi"] = new[]
            {
                "ae ơi {sect} cộng điểm gì [ạ|thế]", "làm sao để đi {map} vậy", "cấp {lvl} nên train ở đâu ae", "ai chỉ em cách vào Tàng Kiếm với",
                "thuốc mua ở đâu thế mọi người", "em mới chơi, phái nào dễ chơi nhất ạ", "auto bật ở đâu [ạ|vậy]", "sao em đánh mãi không chết con quái nào thế",
            },
            ["tuyen"] = new[]
            {
                "tuyển pt Tàng Kiếm {tier} thiếu [1|2] [người|đánh xa|buff], vào lẹ", "pt TK {tier} còn 1 chỗ, ai vào pm", "cần 1 {sect2} đi TK {tier}, bao đồ",
                "đội TK {tier} đang thiếu người, ai rảnh vào", "TK {tier} [đi không|ai đi không], đủ 5 hệ là chạy",
            },
            ["boss"] = new[]
            {
                "boss {boss} ra ở {map} rồi ae, lên lẹ", "ai đi đánh boss {boss} không", "boss {boss} vừa bị đội nào hốt rồi, chậm chân", "canh boss {boss} cả tiếng mà chưa ra",
            },
            ["rb_ban"] = new[]
            {
                "[Bán] {item} giá {gia}, ai cần pm", "bán {item} {gia}, bớt chút đỉnh", "xả kho: {item} chỉ {gia}", "{item} đây, {gia} ai lấy",
                "bán {item} cùng nhiều đồ khác, ghé sạp ở {cho}", "[Bán] {item} {gia}, ai trả cao hơn thì bán",
            },
            // Kênh Lân cận (vòng 2): người chơi hạ con quái bot đánh nhiều hơn ({me} là tên người chơi), và ngược lại
            ["ks_bi"] = new[]
            {
                "{me} ks quái của tôi à", "ê {me}, con đó tôi đánh nãy giờ mà", "{me} ăn cướp à", "ks vừa thôi {me}", "{me} đánh quái người khác vui lắm hả",
                "thôi nhường {me} đấy", "quái của tôi mà {me}", "{me} có biết xếp hàng không",
            },
            ["ks_cuop"] = new[]
            {
                "xin lỗi nha, tưởng quái vô chủ", "ai bảo đánh chậm", "của tôi rồi nhé", "sorry {me}", "quái ai người nấy đánh, ai nhanh thì ăn",
                "nhanh tay thì được chậm tay thì mất", "để tôi giúp {me} một tay",
            },
            ["rb_mua"] = new[]
            {
                "[Mua] {goods} giá tốt, pm", "thu mua {goods} số lượng lớn", "cần mua {goods}, ai có bán không", "mua đồ cấp {lvl} cho {sect}, trả giá cao",
            },
            // Đấu giá (vòng 2 của mục 11c): rao món Cực phẩm, Thần binh trước phiên ({mon}, {gia} là giá khởi điểm, {gio} là giờ mở phiên)
            ["dg_rao"] = new[]
            {
                "phiên {gio} đấu giá {mon}, khởi điểm {gia}, ae chuẩn bị ví", "đấu giá {gio} lên sàn {mon}, khởi điểm {gia}", "{mon} lên sàn lúc {gio}, ai cần thì canh",
                "{gio} có {mon} trên sàn đấu giá, {gia} khởi điểm, đừng bảo không báo", "sàn đấu giá {gio}: {mon}, hàng hiếm đấy ae",
            },
            // Kênh Lân cận (vòng 3): bot đứng gần nhau tán gẫu, hiện bong bóng trên đầu
            ["ln_chem"] = new[]
            {
                "đứng đây đợi bạn tí", "thuốc ở đây đắt thế", "ai biết thợ rèn đứng đâu không", "nắng quá, đứng bóng cây cho mát", "lag thế, đi mãi không tới",
                "có ai đi {map} không, đi chung", "ăn gì chưa mọi người", "nhìn đồ đẹp thế, mua ở đâu đấy", "đứng chắn đường thế", "chạy nhanh lên xem nào",
                "vừa đi phó bản về, mệt", "tí nữa đi boss không", "ai đổi linh thạch không", "con ngựa kia đẹp nhỉ",
            },
            // Bot ảo thực hơn (mục 14 của giang-ho.md, câu chờ chủ dự án duyệt): tụ tập, đang làm nhiệm vụ, đi ngang qua map, chăm cây, treo máy
            ["tutap"] = new[]
            {
                "đông đủ chưa ae, đi thôi", "đợi {ten} tí, nó bảo đang chạy tới", "tối nay boss {boss} ra mấy giờ ae", "vừa đập đồ tạch, cay [vl|thật]",
                "đứa nào vừa pk tôi ở {map} thế", "ai cho xin hạt giống cái", "nghe nói Tàng Kiếm ải 5 rớt đồ ngon lắm", "đứng đây chém gió tí rồi đi cày",
                "ae cho hỏi {map} quái cấp mấy", "đợi tôi đi sửa đồ đã", "đông vui thế, như hội chợ", "hôm qua treo máy bị pk tụt cấp, nản",
                "ai đi {map} cùng không, đi một mình chán", "{ten} lại out rồi à", "sắp lên {lvl} rồi, cố tí nữa", "tháng này nạp ít thôi, nghèo rồi",
            },
            ["nv_lam"] = new[]
            {
                "nhiệm vụ gì mà bắt chạy xa thế", "{quest} khó [vl|ghê], ai làm rồi chỉ với", "giết mãi chưa đủ số, quái đâu hết rồi",
                "đồ nhiệm vụ rớt ít thế", "đi gặp {npc} xong lại phải quay về, mỏi chân", "xong {quest} là lên cấp rồi", "ai làm {quest} không, đi chung cho nhanh",
                "hỏi {npc} mãi mà không chịu nói", "lại nhiệm vụ đưa thư, chán", "thưởng {quest} có ngon không ae",
            },
            ["di_ngang"] = new[]
            {
                "nhờ đường tí", "đi ngang qua thôi", "đường tắt qua đây nhanh hơn", "map này đông thế", "chạy qua đây suýt bị quái cắn",
                "ai đi {map} không, tôi đang qua đấy", "tránh ra cho tôi qua với", "đi xa phu tốn tiền, chạy bộ cho rẻ",
            },
            ["cay_cham"] = new[]
            {
                "tưới cây tí", "cây ơi lớn nhanh lên", "ai đi qua đừng hôi trái của tôi nhé", "trồng cây cũng mệt phết", "cây này sắp chín rồi",
                "đứng canh cây, không ai được động vào", "hạt này mua đắt, phải chăm kỹ",
            },
            ["treo"] = new[]
            {
                "treo tí đi ăn cơm", "đang treo máy, gọi không trả lời đâu", "afk tí", "treo qua đêm, đứa nào pk là biết tay",
            },
            // Giành vật nhiệm vụ, thủ lĩnh của người chơi (vòng 2, chờ duyệt)
            ["nv_gianh"] = new[]
            {
                "chậm chân rồi {me} ơi", "nhanh tay thì được, chậm tay thì chờ", "của tôi nhé {me}", "nhường tôi phát này nhé {me}",
                "ai bảo đứng ngắm lâu thế", "tí nó hiện lại, {me} chờ lượt sau", "làm cùng nhiệm vụ mà, ai nhanh người đấy hưởng",
                "hehe xin lỗi {me}, tôi đang vội", "đứng đấy mà nhìn {me}", "nhiệm vụ này tôi làm trước rồi nha",
            },
        };

        /// <summary>
        /// Biểu cảm JX2 (mã gõ ở Data/Jx2Emo.cs) theo ý câu: bot gắn một mã sau câu (bot hài hước hay gắn hơn; cay cú có lúc gắn hai lần). Lưu ý mã
        /// ^^ của JX2 là "Mồ hôi", không phải mặt cười
        /// </summary>
        public static readonly Dictionary<string, string[]> EMO = new Dictionary<string, string[]>
        {
            ["on"] = new[] { ":)", "^0^", "^o^" }, ["back"] = new[] { ":)", "^0^", ":B" }, ["off"] = new[] { "(bye)", ":-", "(:Z)" },
            ["chem"] = new[] { ":)", ":D", ":P", ":E", ":Z", ":S", "^^" }, ["khoe"] = new[] { ":K", "(sl)", ":D", "(dm)", "(gt)" },
            ["cay"] = new[] { ":@", ":(", ":L", "(qt)", "(sd)", "(kl)", ":F", ":<" }, ["hoi"] = new[] { "(wh)", ":Z", ":o", "^^" },
            ["tuyen"] = new[] { "(dz)", "(ws)", "(gt)" }, ["boss"] = new[] { "(dz)", "(gt)", "(qt)" }, ["rb_ban"] = new[] { "(jz)", "(yz)", "(sy)" },
            ["dap"] = new[] { ":)", ":P", ":T", ":S", "(dm)" }, ["chuc"] = new[] { "(gz)", "(dm)", "(hx)", "(xh)", ":D" }, ["khia"] = new[] { ":T", ":E", ":P", "(zt)", "(xm)" },
            ["khia_fail"] = new[] { ":E", ":P", "(kl)", "@@" }, ["an_ui"] = new[] { ":)", "(ws)", "^^" }, ["chi"] = new[] { ":I", ":)" }, ["plus"] = new[] { "(ws)", ":)" },
            ["chao_lai"] = new[] { ":)", "^0^", "(ws)" }, ["cai"] = new[] { ":@", ":F", ":T", "(qt)", "(dz)" }, ["cai_end"] = new[] { ":T", "(bye)", ":S" },
            ["ks_bi"] = new[] { ":@", ":F", ":T", "(qt)" }, ["ks_cuop"] = new[] { ":P", ":E", "^^", ":B" }, ["ln_chem"] = new[] { ":)", ":Z", "^^", ":S" },
            ["chuc_me"] = new[] { "(gz)", "(dm)", "(xh)" }, ["khia_me"] = new[] { ":T", ":E", "(zt)" }, ["cuoi_chet"] = new[] { ":P", ":E", "(kl)", "@@" },
            ["rep"] = new[] { ":)", ":P", ":Z", ":S", "(wh)" }, ["rep_chui"] = new[] { ":@", ":T", ":F", "(qt)" },
            ["cam_on_mua"] = new[] { "(jz)", "(yz)", ":D", "(ws)" }, ["mua_sap"] = new[] { "(ws)", ":D", "(dm)" }, ["hoi_mua"] = new[] { "(yz)", "(jz)", ":)" },
            ["chot"] = new[] { "(ws)", "(dm)" }, ["tra_gia"] = new[] { ":S", "^^" }, ["thoi_khoi"] = new[] { ":T", "(bye)" }, ["het_han"] = new[] { "(bye)", ":<" },
            ["tk_qua"] = new[] { "(sl)", ":D", "(gz)" }, ["tk_thua"] = new[] { ":L", "(kl)", ":(", "@@" }, ["pt_vao"] = new[] { "(ws)", "(dz)", ":)" }, ["boss_ra"] = new[] { "(dz)", "(gt)", "(qt)" },
            ["pk_gay"] = new[] { "(dz)", ":F", "(qt)", ":E" }, ["pk_bao_thu"] = new[] { ":@", "(dz)", ":F" }, ["pk_thang"] = new[] { ":K", ":T", ":E", "(sl)" }, ["pk_thua"] = new[] { ":@", "(kl)", ":F", ":L" }, ["cam_on_ban"] = new[] { "(ws)", ":)" },
            // Đấu giá: chủ dự án duyệt câu ngày 24/12/2026, dặn "thêm icon cho vui" (gắn nhiều hơn, xem GiangHo.AUC_EMO_P)
            ["dg_vuot"] = new[] { ":K", ":T", ":E", "(sl)", ":P", "^m^", "(jz)", ":D" },
            ["dg_cay"] = new[] { ":@", "(kl)", ":F", ":L", ":\\", "(sx)", ":<", "(qt)" },
            ["dg_rao"] = new[] { "(jz)", "(yz)", "(sy)", "(gz)", "(dm)", ":D" }, ["bot_ok"] = new[] { ":L", "^^", "(ws)" }, ["bot_khong"] = new[] { ":T", ":S", "(xm)" },
            ["pal_ok"] = new[] { ":)", "(ws)", "^0^", "(dm)" }, ["pal_khong"] = new[] { ":S", ":-", "(xm)" }, ["pal_ghet"] = new[] { ":@", ":F", "(qt)" },
            ["pal_chao"] = new[] { ":)", "^0^", "(ws)" }, ["pal_hoi"] = new[] { ":)", "(wh)", ":P", "^^" }, ["cay_trong"] = new[] { ":)", "(ws)", ":P" },
            ["cay_thu"] = new[] { ":D", "(jz)", "(sl)" }, ["hoi_bi"] = new[] { ":@", ":F", ":T", "(qt)", ":<" }, ["hoi_ban"] = new[] { ":P", ":)", "^^" },
            ["hoi_den"] = new[] { ":P", ":E", "^^" }, ["hoi_chay"] = new[] { "@@", ":S", "^^" }, ["hoi_duoc"] = new[] { ":P", ":E", ":B", "(sl)" },
            ["tutap"] = new[] { ":)", ":D", ":P", "^^", "(dm)", ":Z" }, ["nv_lam"] = new[] { ":S", "^^", ":L", "(wh)", ":Z" }, ["di_ngang"] = new[] { ":)", "^^", "(bye)" },
            ["cay_cham"] = new[] { ":)", "(ws)", ":P" }, ["treo"] = new[] { ":Z", "(bye)" }, ["nv_gianh"] = new[] { ":P", ":E", ":B", "^^", "(sl)" },
        };

        /// <summary>Lời đáp theo tình huống của câu trước: khóa câu trước → các tình huống đáp được</summary>
        public static readonly Dictionary<string, string[]> REPLY_OF = new Dictionary<string, string[]>
        {
            ["chem"] = new[] { "dap" }, ["khoe"] = new[] { "chuc", "khia" }, ["cay"] = new[] { "an_ui", "khia" }, ["hoi"] = new[] { "chi" },
            ["tuyen"] = new[] { "plus" }, ["boss"] = new[] { "boss_dap" }, ["ht_ok"] = new[] { "chuc", "khia" }, ["ht_fail"] = new[] { "an_ui", "khia_fail" },
            ["on"] = new[] { "chao_lai" }, ["back"] = new[] { "chao_lai" }, ["ln_chem"] = new[] { "dap" },
            ["ht_me_ok"] = new[] { "chuc_me", "chuc_me", "khia_me" }, ["ht_me_fail"] = new[] { "an_ui", "khia_fail" },
        };

        /// <summary>Lời đáp mà người bị nói tới có thể cãi lại, thành chuỗi tối đa ARGUE_MAX lượt giữa hai người</summary>
        public static readonly HashSet<string> ARGUE = new HashSet<string> { "khia", "khia_fail", "cai", "ks_bi", "ks_cuop", "rep_chui" };
        public const int ARGUE_MAX = 5;

        /// <summary>Câu đáp (không đáp tiếp nữa, để chuỗi không kéo dài vô tận)</summary>
        /// <summary>Mã đặt trước câu rao đấu giá (Cảm thán, Sao Vàng, Sao Bạc)</summary>
        public static readonly string[] DG_RAO_PRE = { "(gt)", "(gold_star)", "(sliver_star)" };

        public static readonly Dictionary<string, string[]> REPLY = new Dictionary<string, string[]>
        {
            ["dap"] = new[] { "chuẩn", "nói như đúng rồi", "ai hỏi", "thật không đấy", "đồng ý", "xàm", "thế à", "chuẩn không cần chỉnh", "nghe hợp lý đấy", "{ten} nói đúng [đấy|rồi]" },
            ["chuc"] = new[] { "gg", "chúc mừng", "đỉnh [vl|thật]", "nhân phẩm thế", "khao đi", "cho xin tí vía", "ghê vậy" },
            ["khia"] = new[] { "khoe ít thôi", "tí nữa hỏng cho mà xem", "ai hỏi", "thế mà cũng khoe", "đợi tôi lên cấp rồi biết tay", "+{n} mà khoe, tôi đập +15 rồi đây" },
            ["khia_fail"] = new[] { "chia buồn nhé", "tạch rồi kìa", "nhân phẩm có hạn", "đen thôi đỏ quên đi", "đập nữa đi, lần sau ăn" },
            ["an_ui"] = new[] { "thôi đừng cay", "gà thì chịu thôi", "lần sau cẩn thận", "ai bảo đi một mình", "game mà, chơi tiếp đi", "bình tĩnh tự tin" },
            ["chi"] = new[] { "ra xa phu mà đi", "cộng hết vào tiềm năng chính đi em", "train {map} ấy, quái dễ", "hỏi gì hỏi lắm thế, tự tìm hiểu đi", "pm anh chỉ cho", "đọc hướng dẫn đi em" },
            ["plus"] = new[] { "+1", "cho tôi một chân", "tôi {sect} {lvl} vào được không", "còn chỗ không", "đợi tôi 5 phút" },
            ["boss_dap"] = new[] { "lên đây", "đang chạy tới", "để tôi hốt", "xa quá không đi", "đợi tôi với" },
            ["chao_lai"] = new[] { "chào", "hello", "lâu rồi không thấy", "lại vào à", "vào đi đông vui" },
            // Cãi nhau: người bị cà khịa cãi lại, đổi lượt tới khi một bên bỏ (cai_end)
            ["cai"] = new[]
            {
                "nói gì nói lại xem", "ai cần mày khen", "ra đây solo", "gà còn to mồm", "cấp bao nhiêu mà nói", "thích thì nhích", "nói nhiều thế",
                "đánh không lại thì im", "ai bảo", "cãi cùn", "trẻ trâu à", "về luyện thêm đi", "để xem ai gà", "ra Tuyền Châu nói chuyện",
            },
            ["cai_end"] = new[] { "thôi không chấp", "cãi với trẻ con mệt", "out đây, không rảnh", "ok mày nhất", "thôi bỏ đi", "nói chuyện với đầu gối còn hơn" },
            // Người chơi ({me}) lên cấp mốc, hạ trùm, cường hóa: chúc, cà khịa (không dùng {ten})
            ["chuc_me"] = new[] { "gg {me}", "chúc mừng {me}", "{me} đỉnh thế", "khao đi {me}", "cho xin tí vía {me}", "{me} ghê vậy" },
            ["khia_me"] = new[] { "{me} khoe ít thôi", "thế mà cũng lên hệ thống", "tí nữa {me} hỏng cho xem", "ai hỏi {me}" },
            // Người chơi chết gần bot (kênh Lân cận)
            ["cuoi_chet"] = new[] { "{me} gà thế", "lại nằm rồi kìa", "cần hồi sinh không {me}", "ai bảo đánh một mình", "{me} đứng dậy đi", "chết nhanh thế {me}" },
            // Trả lời người chơi gõ chat (Game.GhHear): nhắc tên bot, chào, chửi, hỏi, mua bán, rủ đội; nhắn riêng (@tên)
            ["rep_ten"] = new[] { "gọi gì đấy {me}", "hả", "ơi", "gì thế {me}", "đang bận, tí nói", "{me} gọi tôi à" },
            ["rep_chao"] = new[] { "chào {me}", "hello {me}", "chào bạn", "{me} mới vào à", "hi" },
            ["rep_chui"] = new[] { "nói ai đấy {me}", "{me} nói lại xem", "gà mà to mồm", "ra đây solo {me}", "ai gà chưa biết đâu" },
            ["rep_hoi"] = new[] { "hỏi xa phu ấy {me}", "đọc hướng dẫn đi", "tôi cũng không biết", "pm tôi chỉ cho", "hỏi gì hỏi lắm thế" },
            ["rep_ban"] = new[] { "bán gì thế {me}", "giá bao nhiêu {me}", "pm tôi xem đồ", "đắt thì thôi nhé", "còn không {me}" },
            ["rep_mua"] = new[] { "tôi có, pm", "mua gì {me}", "bao nhiêu thì bán", "qua sạp tôi xem", "trả giá đi {me}" },
            ["rep_pt"] = new[] { "đội tôi full rồi", "vào đây {me}", "cấp bao nhiêu {me}", "đợi tí tôi lập", "đi đâu thế {me}" },
            ["rep_camon"] = new[] { "không có gì", "ok {me}", "chuyện nhỏ", ":)" },
            ["rep"] = new[] { "ok", "ừ", "ai hỏi", "nói gì thế {me}", "thế à", "chuẩn", "{me} nói đúng", "hả" },
            ["rep_mat"] = new[] { "gì thế {me}", "ừ, sao", "đang bận, nói nhanh", "ok", "tí nói nhé", "ai đấy" },
            // Sạp hàng (vòng 4): cảm ơn khi người chơi mua, bán; mặc cả ({n} là phần trăm giảm)
            ["cam_on_mua"] = new[] { "cảm ơn {me}, lần sau ủng hộ tiếp", "đồ tốt đấy, dùng bền nhé", "ok đã giao", "hẹn gặp lại {me}", "mua nữa không {me}", "khai trương rồi" },
            ["cam_on_ban"] = new[] { "ok cảm ơn {me}", "giao dịch vui vẻ", "có nữa thì mang tới", "đủ hàng rồi, cảm ơn" },
            // Đấu giá: bot vừa trả cao hơn người chơi ({mon}, {gia} là giá bot vừa trả); bot vừa bị người chơi trả cao hơn ({gia} là giá người chơi)
            ["dg_vuot"] = new[]
            {
                "{me} trả có thế thôi à, {mon} về tay tôi nhé", "nhường tôi {mon} đi {me}, tôi cần hơn", "{gia} rồi đấy {me}, theo nổi không",
                "đấu giá với tôi á {me}, về cày thêm đi", "{mon} này tôi canh từ sáng rồi {me} ơi", "thêm tí nữa là tôi chịu, {me} có dám không",
                "sorry {me}, {mon} hợp với tôi hơn", "ví {me} mỏng thế à",
            },
            ["dg_cay"] = new[]
            {
                "{me} giàu thế, đè giá tôi à", "được lắm {me}, để xem ai cười cuối", "{me} đẩy {mon} lên {gia} làm gì, có mặc được đâu", "nhớ mặt {me} rồi đấy",
                "{mon} đắt thế mà {me} vẫn lao vào", "thôi nhường {me}, phiên sau đừng có tranh",
            },
            ["bot_ok"] = new[] { "ok bớt cho {me} {n}%", "thôi bớt {n}% làm quen", "bớt {n}% thôi đấy, lỗ vốn rồi", "{n}% là hết cỡ rồi" },
            ["bot_khong"] = new[] { "giá đó rồi, không bớt", "bớt nữa thì lỗ", "không mua thì thôi", "rẻ nhất server rồi đấy", "vừa bớt rồi còn gì" },
            // Giao dịch với người chơi (vòng 5): mua ở sạp người chơi, hỏi mua đồ trong túi ({item}, {gia}), chốt, trả giá, bỏ, hết hạn
            ["mua_sap"] = new[] { "đồ ok đấy {me}", "mua rồi nhé, cảm ơn", "giá được đấy {me}", "lấy cái này nhé", "đúng món đang cần" },
            ["hoi_mua"] = new[] { "bán {item} không {me}, tôi trả {gia}", "{item} của {me} bán không, {gia} nhé", "cần {item}, {gia} được không {me}", "để lại {item} cho tôi {gia} đi" },
            ["chot"] = new[] { "ok chốt {gia}", "được, {gia} thì {gia}", "chốt, giao dịch đi {me}" },
            ["tra_gia"] = new[] { "{gia} thôi, được thì chốt", "trả {gia}, hơn nữa thì thôi", "{gia} là hết cỡ rồi {me}" },
            ["thoi_khoi"] = new[] { "thôi khỏi", "đắt thế ai mua", "thôi để tôi tìm chỗ khác", "thôi không mua nữa" },
            ["het_han"] = new[] { "thôi không mua nữa", "chậm quá, mua chỗ khác rồi", "không trả lời thì thôi nhé" },
            // Người chơi nhắn lại người đang hỏi mua mà không rõ bán hay không: bot hỏi lại cho chắc
            ["hoi_lai"] = new[] { "{item} {gia}, bán không {me}", "chốt không {me}, {gia} nhé", "ok thì tôi lấy {item} {gia}", "bán hay không nói một câu đi {me}" },
            // Đội bot đi Tàng Kiếm (vòng 7): qua ải ({n} là số ải), thua, người chơi vừa vào đội
            ["tk_qua"] = new[] { "qua ải {n} rồi ae", "ải {n} dễ ợt", "đánh tiếp ải sau thôi", "xong ải {n}, nghỉ tí uống thuốc" },
            ["tk_thua"] = new[] { "chết hết rồi, đội gà quá", "ải {n} khó vl, giải tán", "lag chết cả đội", "thằng nào kéo boss thế", "toang ở ải {n}" },
            ["pt_vao"] = new[] { "vào rồi đấy {me}, đi thôi", "đủ người, lên đường", "chào {me}, nhớ mang thuốc", "{me} vào rồi, tới sứ giả Tàng Kiếm đi" },
            // PK (vòng 6): bot lao vào đánh, báo thù, giết được người chơi, bị người chơi giết
            ["pk_gay"] = new[] { "nộp mạng đi {me}", "gặp tôi là xác định", "đứng im cho tôi chém", "{me} ơi chạy đi", "cho xin cái đầu {me}", "bãi này của tôi" },
            ["pk_bao_thu"] = new[] { "nhớ tôi không {me}", "trả thù đây", "lần trước mày giết tôi đấy", "nợ máu phải trả {me}" },
            ["pk_thang"] = new[] { "gà", "về luyện thêm đi {me}", "dễ thế", "nằm đấy nhé {me}", "lần sau né tôi ra", "ez" },
            ["pk_thua"] = new[] { "{me} đợi đấy", "mày nhớ mặt tôi", "tí tôi quay lại", "chơi bẩn thế {me}", "giết người vô tội à {me}", "để xem ai cười sau" },
            // Hảo hữu (vòng 8): nhận lời, từ chối, đang thù thì mắng; hảo hữu lên mạng chào, nhắn hỏi thăm
            ["pal_ok"] = new[] { "ok kết bạn nhé {me}", "đồng ý, có gì pm", "kết thì kết, nhớ rủ đi Tàng Kiếm đấy", "ok bạn hiền", "add rồi đó {me}", "làm bạn thì làm, đừng mượn tiền là được" },
            ["pal_khong"] = new[] { "không quen", "thôi khỏi", "kết bạn làm gì", "để sau nhé {me}", "tôi không add người lạ", "đi cùng vài bữa rồi tính" },
            ["pal_ghet"] = new[] { "mơ đi {me}", "giết tôi xong giờ đòi kết bạn à", "biến", "còn lâu {me}", "nợ máu chưa trả đấy" },
            ["pal_chao"] = new[] { "{me} ơi tôi vào rồi", "hello {me}, nay đi đâu", "có online không {me}", "lên rồi nè {me}", "nay {me} cày ở đâu đấy" },
            ["pal_hoi"] = new[]
            {
                "{me} cấp mấy rồi", "đi Tàng Kiếm không {me}", "nay cày được nhiều không {me}", "có đồ gì ngon không {me}", "{map} đông không {me}",
                "tôi vừa bị {ten} cướp quái, cay ghê", "cho mượn ít bạc không {me}, mai trả", "{me} có hạt giống không, cho xin vài hạt",
            },
            // Cây của bot (vòng 8): trồng, thu; người chơi hôi trái cây của bot (chủ cây là người lạ hay hảo hữu)
            ["cay_trong"] = new[] { "trồng cái cây kiếm tí vía", "gieo hạt đã rồi đi cày", "cây tôi đấy, ai đừng hôi nhé", "trồng cây thôi ae", "để cái cây ở đây tí" },
            ["cay_thu"] = new[] { "chín rồi, hốt", "thu cây thôi", "được ít linh thạch, cũng được", "cây nay sai trái phết" },
            ["hoi_bi"] = new[] { "ê trái của tôi mà {me}", "{me} hôi trái à", "trả trái đây {me}", "nhặt trộm trái nhà người ta à {me}", "cây tôi trồng mà {me} hốt vậy", "hôi trái thế là không đẹp đâu {me}" },
            ["hoi_ban"] = new[] { "lấy đi {me}, bạn bè mà", "để phần tôi một trái {me}", "nhặt hộ tôi à {me}", "hốt đi, cây tôi trồng nhiều" },
            // Bot hôi trái cây của người chơi: tới, bị đuổi, ôm được trái
            ["hoi_den"] = new[] { "trái chín kìa ae", "hôi tí trái nào", "cây {me} chín rồi, hốt", "nhặt tí không ai biết", "trái rụng đầy đất, phí của" },
            ["hoi_chay"] = new[] { "chạy lẹ", "thôi trả đây", "đùa tí thôi {me}", "ấy ấy không lấy nữa", "chủ cây ra rồi, té" },
            ["hoi_duoc"] = new[] { "ngon, được một trái", "cảm ơn {me} nhé", "trái ngọt phết", "chậm chân thế {me}", "lần sau canh kỹ vào {me}" },
        };

        /// <summary>Bảng hiệu sạp trên đầu bot ({name} là tên bot)</summary>
        public static readonly string[] SIGN =
        {
            "Đồ xịn giá hời", "Xả kho cuối ngày", "Hàng hiếm, ai nhanh thì được", "Bán rẻ không lời", "Tiệm tạp hóa giang hồ", "Thu mua giá cao",
            "Đồ cũ còn tốt", "Bao rẻ, bao đẹp", "Ghé xem đi đại hiệp", "Giá cả thương lượng", "Đồ nhặt được, bán lấy tiền thuốc",
        };

        /// <summary>
        /// Chủ sạp ủy thác offline (agent viết 24/12/2026, chờ duyệt cùng kho câu): tên ghép danh xưng với biệt danh, hay tên kiểu game thủ
        /// viết liền; bảng hiệu riêng của sạp ủy thác; câu tự trả lời khi bị nhắn Mật
        /// </summary>
        public static readonly string[] OFF_TITLE = { "Lão", "Tiểu", "Đại", "Bà", "Chú", "Cô", "Anh", "Chị", "Thím", "Bác", "Cụ", "Nàng" };
        public static readonly string[] OFF_NICK =
        {
            "Buôn Đồ Cổ", "Bán Dạo", "Giàu Nứt Vách", "Treo Sạp", "Chợ Đêm", "Tham Lời", "Nghiện Buôn", "Ngủ Quên", "Đi Vắng", "Mê Tiền", "Hét Giá",
            "Ế Hàng", "Gánh Hàng", "Sạp Nhỏ", "Chốt Đơn", "Xả Kho", "Lời Lãi", "Bán Rong", "Tính Toán", "Keo Kiệt", "Hào Phóng", "Đếm Tiền",
            "Mặc Cả", "Buôn Bạc", "Ôm Hàng", "Săn Đồ", "Lướt Sóng", "Chờ Giá", "Bán Lỗ", "Phát Tài",
        };
        public static readonly string[] OFF_GAMER =
        {
            "ShopDoXin", "TiemDoCo", "BanDoReVL", "HangHotGiaMem", "ShopUyThac", "ChoDenTuyenChau", "XaKhoCuoiTuan", "DoHiemGiaHoi", "BuonDoKiemCom",
            "TreoSapDiNgu", "ShopNhaNgheo", "DaiLyDoCo", "VuaDoHiem", "ShopChinhChu", "TiemNhoGocPho", "BanXongNghi", "ThanhLyGap", "DoXinBaoTest",
            "ShopCuaMeBe", "TiemTapHoaVL", "NguoiBanDem", "ShopKhongMacCa", "KhoDoCuaDai", "ThuongGiaVoLam",
        };
        public static readonly string[] OFF_SIGN =
        {
            "Ủy thác: đồ Hiếm giá tốt", "Chủ đi vắng, cứ chọn món", "Đồ xịn, giá niêm yết", "Hàng Ngự Các giá mềm", "Không mặc cả, bán đúng giá",
            "Đồ cấp cao, ai cần thì lấy", "Treo sạp qua đêm", "Bán xong đi ngủ", "Xả đồ Hiếm", "Tiệm đồ cũ chính chủ", "Đồ tốt không lo ế",
            "Hàng hiếm về mỗi sáng",
        };
        /// <summary>Bảng hiệu của tiệm Ngự Các ủy thác (chủ sạp chuyên bán hàng Ngự Các)</summary>
        public static readonly string[] OFF_SIGN_SHOP =
        {
            "Tiệm Ngự Các ủy thác", "Hàng Ngự Các đủ món", "Ngựa, sâm, đá quý đây", "Bạch Câu Hoàn giá sỉ", "Đồ Ngự Các không cần linh thạch",
            "Kỳ trân dị bảo", "Sâm, nước, đá: có hết",
        };
        public static readonly string[] OFF_REPLY = { "[Tự trả lời] Đang ủy thác bày bán, đại hiệp cứ chọn món trên sạp nhé." };

        /// <summary>Thông báo hệ thống do bot gây ra: {name}, {lvl}, {item}, {n}</summary>
        public static readonly string[] SYS_LVL = { "Chúc mừng {name} đạt cấp {lvl}!" };
        public static readonly string[] SYS_ENH_OK = { "{name} cường hóa {item} lên +{n} thành công!" };
        public static readonly string[] SYS_ENH_FAIL = { "{name} cường hóa {item} lên +{n} thất bại, món đồ rớt về +{m}." };
        public static readonly string[] SYS_TK = { "Đội của {name} đã vượt qua ải 5 Tàng Kiếm Sơn Trang!" };

        /// <summary>Món hàng bot hay thu mua (tên như trong game)</summary>
        public static readonly string[] GOODS = { "Anh Hùng Thiếp", "Bạch Câu Hoàn", "Đại Bạch Câu Hoàn", "Nữ Oa Tinh Thạch", "Vô Ngấn Thủy", "Tu Chân Yếu Quyết", "Nhân sâm", "tinh thiết" };

        /// <summary>Chửi thề viết tắt của bot cay cú (giọng bỗ bã chủ dự án chọn): đầu câu, cuối câu</summary>
        public static readonly string[] SWEAR_PRE = { "đm", "vãi", "ối dồi ôi", "đậu xanh", "trời ơi" };
        public static readonly string[] SWEAR_POST = { "vl", "vcl", "vãi", "thật sự", "luôn" };
        /// <summary>Đuôi câu của bot hài hước</summary>
        public static readonly string[] TAIL = { "=))", ":))", ":v", "hehe", "kkk", ":D" };

        /// <summary>
        /// Từ cấm (chữ thường, có dấu và bản không dấu không lẫn với từ thường): câu sinh ra chứa một cụm này thì bỏ, sinh câu khác. Chặn xúc phạm
        /// nặng (tục tĩu trọn chữ, nhắm vào gia đình người khác, vùng miền, khuyết tật), kể cả khi sau này ghép câu bằng AI
        /// </summary>
        public static readonly string[] BANNED =
        {
            "lồn", "cặc", "buồi", "địt", "đụ", "dcm", "đcm", "dkm", "đkm", "dmm", "đmm", "đĩ", "mẹ mày", "bố mày", "cha mày", "con mẹ mày", "bố láo",
            "bắc kỳ", "bac ky", "nam kỳ", "nam ky", "parky", "thiểu năng", "thieu nang", "tàn tật", "dit me", "du ma", "đụ má", "vl mẹ",
        };

        /// <summary>Câu không chứa cụm cấm (so theo chữ thường, tách từ bằng khoảng trắng và dấu câu)</summary>
        public static bool Clean(string s)
        {
            var b = new StringBuilder(" ");
            foreach (var c in s ?? "") b.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
            b.Append(' ');
            var t = b.ToString().Replace("  ", " ");
            foreach (var w in BANNED) if (t.Contains(" " + w + " ")) return false;
            return true;
        }

        /// <summary>Viết tắt kiểu game thủ (chữ thường, theo từ trọn vẹn), cụm hai chữ trước</summary>
        static readonly (string from, string[] to)[] ABBR =
        {
            ("anh em", new[] { "ae" }), ("mọi người", new[] { "mn", "mng" }), ("bây giờ", new[] { "bh" }),
            ("không", new[] { "ko", "k", "hông" }), ("được", new[] { "đc", "dc" }), ("gì", new[] { "j" }), ("với", new[] { "vs" }), ("biết", new[] { "bít", "bt" }),
            ("rồi", new[] { "r", "rùi" }), ("tôi", new[] { "t", "tui" }), ("vậy", new[] { "v", "z" }), ("thôi", new[] { "thui" }), ("nhiều", new[] { "nhìu" }),
            ("trước", new[] { "trc" }), ("người", new[] { "ng" }), ("luôn", new[] { "lun" }), ("bạn", new[] { "b" }), ("thế", new[] { "thế", "z" }),
            ("chưa", new[] { "chưa", "chx" }), ("cũng", new[] { "cx" }), ("quá", new[] { "quá", "wá" }), ("em", new[] { "e" }), ("anh", new[] { "a" }),
        };

        /// <summary>
        /// Áp kiểu gõ lên câu mẫu đã điền: 0 đủ dấu, viết hoa chữ đầu; 1 không dấu, chữ thường; 2 viết tắt, chữ thường; 3 viết tắt, không dấu,
        /// bỏ dấu câu cuối. r: số ngẫu nhiên 0..1 do người gọi cấp (RNG riêng của giang hồ)
        /// </summary>
        public static string Style(string s, int type, Func<double> r)
        {
            if (type == 0) return s.Length > 0 ? char.ToUpperInvariant(s[0]) + s.Substring(1) : s;
            s = s.ToLowerInvariant();
            if (type >= 2)
            {
                var words = new List<string>(s.Split(' '));
                var outw = new List<string>();
                for (int i = 0; i < words.Count; i++)
                {
                    string w = words[i], two = i + 1 < words.Count ? w + " " + words[i + 1] : null; bool done = false;
                    foreach (var (from, to) in ABBR)
                    {
                        if (from.IndexOf(' ') > 0 ? two == from : w == from)
                        {
                            if (r() < 0.8) { outw.Add(to[(int)(r() * to.Length)]); if (from.IndexOf(' ') > 0) i++; done = true; }
                            break;
                        }
                    }
                    if (!done) outw.Add(w);
                }
                s = string.Join(" ", outw);
            }
            if (type == 1 || type == 3) s = ChatCmd.NoMarks(s);
            if (type == 3) s = s.TrimEnd('.', '!', ',', '?');
            return s;
        }

        /// <summary>Gõ sai: đảo hai chữ cái liền nhau trong một từ dài; trả câu sai và từ đúng (null nếu không có từ đủ dài)</summary>
        public static string Typo(string s, Func<double> r, out string fix)
        {
            fix = null; var words = s.Split(' '); var cand = new List<int>();
            for (int i = 0; i < words.Length; i++) if (words[i].Length >= 4 && IsWord(words[i])) cand.Add(i);
            if (cand.Count == 0) return s;
            int k = cand[(int)(r() * cand.Count)]; var w = words[k]; int j = 1 + (int)(r() * (w.Length - 2));
            var a = w.ToCharArray(); (a[j - 1], a[j]) = (a[j], a[j - 1]);
            fix = w; words[k] = new string(a); return string.Join(" ", words);
        }

        static bool IsWord(string w) { foreach (var c in w) if (!char.IsLetter(c)) return false; return true; }

        static readonly string[] TRADE_YES = { "ok", "oke", "okie", "oki", "okay", "uk", "u", "um", "uh", "duoc", "dc", "dong y", "chot", "deal", "ban", "ban di", "ban luon", "lay di", "yes", "y", "co", "nhat tri" };
        static readonly string[] TRADE_NO = { "khong", "ko", "k", "kg", "kh", "hong", "hok", "khoi", "no", "nope", "giu", "khong ban", "ko ban" };
        static readonly string[] TRADE_MORE = { "them", "them di", "it qua", "re qua", "re the", "it the", "tang", "nang gia", "cao hon", "chut nua" };
        static readonly System.Text.RegularExpressions.Regex MONEY = new System.Text.RegularExpressions.Regex(@"(\d+)\s*(vang|bac|dong|v|b|d)?(?![a-z])");

        /// <summary>
        /// Câu người chơi nhắn lại người đang hỏi mua (chủ dự án 23/12/2026: trả lời "ok" mà bot không hiểu): "price" khi có giá (8b, 8 bạc,
        /// 1v200, số trơn hiểu là bạc; price là đồng), "more" khi đòi thêm mà không nói giá, "yes" đồng ý bán, "no" không bán; null là không rõ
        /// </summary>
        public static string TradeAnswer(string text, out double price)
        {
            price = 0; var t = ChatCmd.Fold(text);
            foreach (System.Text.RegularExpressions.Match m in MONEY.Matches(t))
            {
                double n = double.Parse(m.Groups[1].Value); string u = m.Groups[2].Value;
                if (u == "vang" || u == "v") price += n * Economy.DONG_PER_VANG;
                else if (u == "dong" || u == "d") price += n;
                else price += n * Economy.DONG_PER_BAC;  // bạc, hay số trơn (sau vàng là bạc: 1v200)
            }
            if (price > 0) return "price";
            var w = " " + t + " ";
            bool has(string[] ws) { foreach (var x in ws) if (w.Contains(" " + x + " ")) return true; return false; }
            bool yes = has(TRADE_YES), no = has(TRADE_NO), thoi = w.Contains(" thoi ");
            if (no) return "no";
            if (has(TRADE_MORE)) return "more";
            if (yes) return "yes";
            return thoi ? "no" : null;
        }

        /// <summary>Giá kiểu game thủ: 3 vàng 200 bạc / 3v200, 80 bạc / 80b (đủ dấu thì viết chữ); có icon tiền thì số kèm icon</summary>
        public static string Price(double dong, int type)
        {
            double v = Math.Floor(dong / Economy.DONG_PER_VANG), b = Math.Max(1, Math.Floor(dong / Economy.DONG_PER_BAC) % Economy.BAC_PER_VANG);
            // Giao diện có icon tiền: bot cũng gõ số kèm icon như mọi chỗ khác (chủ dự án 23/12/2026: bỏ hẳn chữ vàng, bạc, đồng)
            if (Economy.CoinIcons) return v >= 1 ? (b >= 10 ? $"{v}{Economy.COIN_VANG} {b}{Economy.COIN_BAC}" : $"{v}{Economy.COIN_VANG}") : $"{b}{Economy.COIN_BAC}";
            if (v >= 1) return type == 0 ? (b >= 10 ? $"{v} vàng {b} bạc" : $"{v} vàng") : (b >= 10 ? $"{v}v{b}" : $"{v}v");
            return type == 0 ? $"{b} bạc" : $"{b}b";
        }

        /// <summary>Chọn một nhánh trong mỗi cụm [a|b|c] của mẫu</summary>
        public static string Expand(string tpl, Func<double> r)
        {
            var sb = new StringBuilder(); int i = 0;
            while (i < tpl.Length)
            {
                char c = tpl[i];
                if (c == '[')
                {
                    int e = tpl.IndexOf(']', i); if (e < 0) { sb.Append(tpl, i, tpl.Length - i); break; }
                    var opts = tpl.Substring(i + 1, e - i - 1).Split('|'); sb.Append(opts[(int)(r() * opts.Length)]); i = e + 1;
                }
                else { sb.Append(c); i++; }
            }
            return sb.ToString();
        }

        /// <summary>Điền {khóa} bằng hàm tra; khóa không có giá trị thì trả null để người gọi chọn mẫu khác</summary>
        public static string Fill(string s, Func<string, string> val)
        {
            var sb = new StringBuilder(); int i = 0;
            while (i < s.Length)
            {
                if (s[i] == '{')
                {
                    int e = s.IndexOf('}', i); if (e < 0) { sb.Append(s, i, s.Length - i); break; }
                    var v = val(s.Substring(i + 1, e - i - 1)); if (v == null) return null; sb.Append(v); i = e + 1;
                }
                else sb.Append(s[i++]);
            }
            return sb.ToString();
        }
    }
}
