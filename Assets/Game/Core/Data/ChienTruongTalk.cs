// Kênh chiến trường Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md mục C4, chủ dự án giao 28/12/2026): bot chỉ huy mỗi phe hô lệnh theo
// diễn biến thật của trận, bot hai phe cà khịa nhau khi có chuyện, cộng thông báo hệ thống và lời NPC chép đúng script server JX2
// (script/newbattles/mainbattle). Server có hai kênh trong trận (head.lua tBattleChannel, tCampChannel; BT_SetPlayerState gọi EnterChannel
// cả hai): kênh "Nhạn Môn Rực Lửa" cả trận đọc được, kênh "Nhạn Môn Rực Lửa phe Tống/Liêu" chỉ phe đó đọc. Câu của bot là bản đầu do agent
// code viết theo giọng "siêu trẻ trâu" chủ dự án chốt 24/12/2026 (chien-truong.md mục 9), chửi thề chỉ viết tắt, chờ duyệt ở mục 11 của
// docs/thiet-ke/chien-truong.md. Mọi số dưới đây là [Đ] (agent code tự chọn).
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class ChienTruongTalk
    {
        /// <summary>
        /// Tone nhật ký của hai kênh: CH_ALL là kênh chung của trận (tBattleChannel "Nhạn Môn Rực Lửa", id 15), CH_SIDE là kênh phe
        /// (tCampChannel "Nhạn Môn Rực Lửa phe Tống" id 22, "phe Liêu" id 23). Người chơi chỉ đọc kênh phe của mình, nên lệnh của chỉ huy
        /// phe địch không hiện; chỉ huy phe địch chỉ lộ mặt khi hô to trên kênh chung
        /// </summary>
        public const string CH_ALL = "ct", CH_SIDE = "phe";

        /// <summary>Soi state trận mỗi TICK giây (đếm theo nhịp trận, không theo giờ thật)</summary>
        public const double TICK = 1;
        /// <summary>
        /// Trần tần suất cho màn hình điện thoại: tối đa CAP_MIN câu của bot mỗi 60 giây trên hai kênh cộng lại, hai câu cách nhau ít nhất GAP
        /// giây; câu tới giờ mà chưa đủ khoảng cách thì chờ, chờ quá WAIT_MAX giây thì bỏ. Lệnh của một chỉ huy cách nhau ít nhất ORDER_GAP giây,
        /// cùng một loại lệnh lặp lại sau ít nhất ORDER_CD giây. Cà khịa có trần riêng KHIA_CAP câu mỗi 60 giây, để luôn còn chỗ cho lệnh của chỉ
        /// huy và tiếng kêu cứu. Thông báo hệ thống, lời NPC không tính trần
        /// </summary>
        public const int CAP_MIN = 8, KHIA_CAP = 4;
        public const double GAP = 3, WAIT_MAX = 8, ORDER_GAP = 30, ORDER_CD = 120;
        /// <summary>Chỉ huy một phe gục thì phe kia cà khịa, mỗi chỉ huy cách nhau ít nhất CMD_DOWN_CD giây (chỉ huy cũng là bot, gục nhiều lần)</summary>
        public const double CMD_DOWN_CD = 240;
        /// <summary>Thôn giữa phải giữ một trạng thái mới HOLD_STABLE giây liền thì mới hô (tránh hô theo từng bước chân ra vào)</summary>
        public const double HOLD_STABLE = 3;
        /// <summary>Mốc liên trảm để khoe, để chỉ huy phe kia hô dồn (số mạng hạ liên tục chưa gục)</summary>
        public static readonly int[] STREAKS = { 3, 5, 8, 12 };
        /// <summary>Kêu cứu khi ở thôn giữa phe kia đông hơn phe mình từ CALL_DIFF người</summary>
        public const int CALL_DIFF = 3;
        /// <summary>Kêu cứu chỉ nói số người phe mình còn ở thôn giữa khi số đó từ CALL_FEW trở xuống</summary>
        public const int CALL_FEW = 5;
        /// <summary>
        /// Còn LAST giây thì hai phe cà khịa hết giờ. Lệnh của chỉ huy (dồn, rút, gom quân, dồn đánh tướng, giữ tướng, chiếm pháo, ba phút cuối) do
        /// sim ra theo thế trận (Game.ChienTruong.Lenh.cs, số ở Data/BfAi.cs), kênh chỉ hô lại
        /// </summary>
        public const double LAST = 60;
        /// <summary>Thông báo điểm công cộng mỗi SCORE_EVERY giây giao chiến (timer.lua 86–88: mỗi 9 lượt 20 giây)</summary>
        public const double SCORE_EVERY = 180;
        /// <summary>Bảng điểm cá nhân sau RANK_AT giây giao chiến (timer.lua 90–93 BT_ShowBattleRank(10) mỗi 10 phút), chỉ RANK_N người đầu cho vừa điện thoại</summary>
        public const double RANK_AT = 600; public const int RANK_N = 3;
        /// <summary>Bong bóng câu nói trên đầu người nói: giây hiện cơ bản cộng theo số chữ</summary>
        public const double BUBBLE_S = 2.5, BUBBLE_PER_CHAR = 0.06;

        /// <summary>Xác suất: khoe liên trảm, phe kia đáp, chỉ huy phe địch hô to trên kênh chung, giết người chơi rồi chọc, kêu cứu, cà khịa thôn giữa</summary>
        public const double P_BOAST = 0.35, P_REPLY = 0.5, P_SHOUT = 0.35, P_TAUNT_ME = 0.4, P_CALL = 0.6, P_MID = 0.55, P_CMD_DOWN = 0.6;
        /// <summary>Bot cay cú (Salty từ SALTY_AT) có thể thêm chửi thề viết tắt đầu câu cà khịa; bot hài hước (Fun từ FUN_AT) có thể thêm đuôi cười</summary>
        public const double SALTY_AT = 0.6, P_SWEAR = 0.35, FUN_AT = 0.6, P_TAIL = 0.4;

        /* ---------------- Thông báo hệ thống và lời NPC, chép đúng script server ---------------- */

        /// <summary>Giữa giai đoạn chuẩn bị (mission/timer.lua 43, Msg2MSAll mỗi 30 giây): {t} giờ còn lại, {a} {b} số người hai phe</summary>
        public const string SYS_READY = "Còn {t}, Nhạn Môn Rực Lửa sắp bắt đầu. Số người Tống-Liêu hiện là: Tống [{a}]:[{b}] Liêu";
        /// <summary>Khai chiến (mission/mission.lua 47, RunMission)</summary>
        public const string SYS_START = "Thám tử hồi báo, địch phương đã hành động, tướng sĩ phe ta nhanh chóng vào trong chuẩn bị tác chiến.";
        /// <summary>Điểm công cộng (mission/timer.lua 88)</summary>
        public const string SYS_SCORE = "Điểm tích lũy công cộng Tống-Liêu hiện là: Tống [{a}]:[{b}] Liêu";
        /// <summary>Đầu bảng điểm cá nhân (functions.lua 959–967 BT_ShowBattleRank; server in "thứ1: (Tống)Tên 12 Phút", chữ "Phút" là lỗi dịch nên đổi thành "điểm")</summary>
        public const string SYS_RANK = "Nhạn Môn Rực Lửa, tích lũy cá nhân {n} người đầu: {list}";
        /// <summary>Hết trận (mission/timer.lua 62) và câu báo thắng thua (mission/mission.lua 93–97)</summary>
        public const string SYS_END = "Nhạn Môn Rực Lửa đã kết thúc.";
        public const string SYS_WIN_TONG = "Qua những hồi giao tranh ác liệt, phe Tống giành thắng lợi chung cuộc tại Nhạn Môn Quan-chiến dịch chính!";
        public const string SYS_WIN_LIEU = "Chiến dịch chính Nhạn Môn Quan: phe Liêu giành thắng lợi chung cuộc!";
        public const string SYS_DRAW = "Qua những hồi giao tranh ác liệt, Tống-Liêu đôi bên bất phân thắng bại tại Nhạn Môn Quan-chiến dịch chính!";
        /// <summary>Binh sĩ gác cổng hậu doanh (soldier_npc.lua 27), nói trên kênh phe lúc chuẩn bị</summary>
        public const string NPC_GUARD = "Binh sĩ", NPC_GUARD_SAY = "Tướng sĩ phe ta không phân biệt tuổi tác, chỉ cần đoàn kết đánh đuổi ngoại xâm là được!";
        /// <summary>Chủ soái mỗi phe (maingeneral_npc.lua 6–7, 25), nói trên kênh phe lúc khai chiến</summary>
        public const string MARSHAL_TONG = "Dương Nghiệp", MARSHAL_LIEU = "Gia Luật Hưu Cách";
        public const string MARSHAL_SAY = "Thời gian quyết chiến đã đến, ta tự hào các tướng sĩ tham gia trận chiến ngày hôm nay.";
        /// <summary>Hậu tố tên bot chỉ huy trong dòng chat</summary>
        public const string CMD_TAG = " (chỉ huy)";

        /*
         * Câu của bot. [a|b|c]: chọn một; {ten}: tên người được nói tới; {n}: số; {phe}: phe người nói; {phe2}: phe kia. Kiểu gõ (đủ dấu,
         * không dấu, viết tắt) theo hồ sơ giang hồ của người nói (GhDef.Type, GiangHoTalk.Style); lệnh của chỉ huy không gõ kiểu không dấu
         * viết tắt cùng lúc để còn đọc được.
         */

        /// <summary>Lệnh của chỉ huy phe người chơi trên kênh phe, theo loại lệnh</summary>
        public static readonly Dictionary<string, string[]> ORDER = new Dictionary<string, string[]>
        {
            // Lúc chuẩn bị
            ["chuan_bi"] = new[]
            {
                "Ae đứng gọn trong hậu doanh, buff đầy đi, khai chiến là cùng ra thôn giữa",
                "Chuẩn bị nha [mọi người|ae], khai chiến là [kéo|dồn] hết ra thôn giữa, đừng ai chạy lẻ",
                "Ai thiếu bình thì [mua lẹ|mua ngay] đi, [lát|tí nữa] vào trận không có thời gian đâu",
            },
            // Khai chiến
            ["khai"] = new[]
            {
                "Khai chiến rồi! Theo t ra thôn giữa, [đi cụm|đi theo nhóm] nha",
                "[Xuất phát|Lên đường] ae ơi, chiếm thôn giữa trước rồi tính",
                "Phe {phe} đâu, ra thôn giữa [cắm chốt|chiếm chỗ] trước bọn {phe2}",
            },
            // Phe mình vừa giữ được thôn giữa
            ["giu"] = new[]
            {
                "Thôn giữa là của mình rồi, giữ chặt, đừng đuổi sâu vào hậu doanh nó",
                "Đứng quanh thôn giữa thôi, ai lẻ thì gom lại",
                "Giữ thôn giữa nha ae, máu thấp thì lùi về sau uống bình",
            },
            // Phe kia vừa chiếm thôn giữa
            ["lay_lai"] = new[]
            {
                "Mất thôn giữa rồi, gom đủ người rồi lên lấy lại một lượt",
                "Đừng lên lẻ tẻ, đợi đông rồi [ập vào|úp] thôn giữa",
                "Bọn {phe2} chiếm thôn giữa rồi, ai hồi máu xong ra cửa hậu doanh tập trung",
            },
            // Phe mình đông hơn rõ ở tiền tuyến, cả đội đẩy lên
            ["day"] = new[]
            {
                "Bên mình đông hơn rồi, đẩy lên sát hậu doanh nó!",
                "Dồn lên ae, [ép|đè] bọn {phe2} sát nhà nó, đừng vào vùng hòa bình",
                "Lên lên lên, ngoài kia nó còn {n} người thôi",
            },
            // Phe kia đông hơn rõ, đẩy tới sát hậu doanh mình
            ["bi_de"] = new[]
            {
                "Bọn nó đè sát nhà rồi, hồi máu xong ra cùng lúc, đừng ra lẻ",
                "Đợi đủ người rồi hẵng ra, ra từng đứa là [bị bế|ăn hành] hết",
                "Bọn {phe2} lên sát cửa rồi, [gom|tụ] lại trong hậu doanh đã",
            },
            // Phe mình gục nhiều trong một lúc
            ["rut"] = new[]
            {
                "Rút! Rút về hậu doanh hồi máu rồi ra lại cùng lúc",
                "Đừng lao vào nữa, lùi lại gom quân đã",
                "Gục {n} người rồi, ai còn sống lùi về sau thôn giữa",
            },
            // Một người phe kia đang liên trảm: dồn nó
            ["don"] = new[]
            {
                "Tập trung đánh {ten}, nó liên trảm {n} mạng rồi",
                "Dồn {ten} trước, [hạ nó là bọn kia vỡ|nó đang gánh team nó]",
                "{ten} kìa, ai gần thì [quây|bế] nó lại",
            },
            // Còn ba phút, đang thua, đang thắng, đang hòa
            ["cuoi_thua"] = new[]
            {
                "Còn 3 phút, thua {n} điểm, dồn hết lên hạ người lấy điểm!",
                "Sắp hết giờ rồi, đang thua {n} điểm, gỡ được bao nhiêu thì gỡ ae",
            },
            ["cuoi_thang"] = new[]
            {
                "Còn 3 phút, đang hơn {n} điểm, đừng chết lãng nhách nha",
                "Giữ điểm thôi ae, đứng cụm, đừng đuổi sâu",
            },
            ["cuoi_hoa"] = new[]
            {
                "Còn 3 phút mà đang hòa, [cố|ráng] hạ thêm vài mạng là thắng",
            },
            // Tướng phe kia vừa ra: dồn đánh tướng ({ten} tên tướng)
            ["danh_tuong"] = new[]
            {
                "{ten} ra rồi, dồn hết vào nó ae!",
                "Bỏ hết, tập trung đánh {ten}, hạ nó là ăn to",
                "Tướng bên nó ra rồi kìa, [quây|úp] {ten} lại",
            },
            // Tướng phe mình đang bị áp sát: về giữ tướng
            ["giu_tuong"] = new[]
            {
                "{ten} của mình bị úp rồi, ai gần về đỡ tướng!",
                "Về giữ {ten} đi ae, tướng nằm là [toang|xong phim]",
            },
            // Pháo giữa chưa phải của mình: đi chiếm pháo ({ten} tên pháo)
            ["phao"] = new[]
            {
                "Ra chiếm pháo giữa đi ae, pháo bắn đau lắm",
                "Ai rảnh ra cướp {ten} giùm cái",
            },
        };

        /// <summary>Kêu cứu trên kênh phe (một bot phe mình đang ở thôn giữa, không phải chỉ huy): {n} số người phe mình còn ở đó</summary>
        public static readonly string[] CALL =
        {
            "Cứu thôn giữa với, bên này còn {n} người",
            "Ai rảnh ra thôn giữa giúp cái, bọn {phe2} úp đông quá",
            "[Cứu|Help] với ae ơi, kẹt ở thôn giữa rồi",
        };

        /// <summary>Chỉ huy phe địch hô to trên kênh chung, theo loại lệnh của nó (giọng khiêu khích, người chơi đọc được)</summary>
        public static readonly Dictionary<string, string[]> SHOUT = new Dictionary<string, string[]>
        {
            ["khai"] = new[]
            {
                "Phe {phe} ra thôn giữa! Bọn {phe2} về nhà ăn cơm đi",
                "{phe2} đâu ra đây, hôm nay cho về hậu doanh nằm hết",
            },
            ["giu"] = new[] { "Thôn giữa là của phe {phe} rồi nha, {phe2} đứng xa ra" },
            ["lay_lai"] = new[] { "Thôn giữa cho bọn {phe2} giữ hộ tí thôi, lát lấy lại" },
            ["day"] = new[] { "Phe {phe} đè lên đây! {phe2} chạy về nhà đi", "Ép sát hậu doanh bọn {phe2}, đứa nào ló ra là bế" },
            ["bi_de"] = new[] { "Đè được mấy phút đâu mà gáy {phe2} ơi" },
            ["rut"] = new[] { "Rút tí lấy đà thôi, đừng tưởng bở nha {phe2}" },
            ["don"] = new[] { "Phe {phe} dồn thằng {ten} cho t, nó gáy quá rồi", "{ten} liên trảm {n} mạng thì sao, lát nằm thôi" },
            ["cuoi_thang"] = new[] { "Còn 3 phút, {phe2} thua chắc rồi =))" },
            ["cuoi_thua"] = new[] { "Còn 3 phút thôi, lật kèo cho bọn {phe2} xem" },
            ["cuoi_hoa"] = new[] { "Hòa à, 3 phút đủ để bế hết bọn {phe2}" },
            ["danh_tuong"] = new[] { "Phe {phe} dồn {ten} cho t, hạ tướng là thắng!" },
            ["giu_tuong"] = new[] { "Đụng vào {ten} là nằm nha bọn {phe2}" },
            ["phao"] = new[] { "Pháo giữa là của phe {phe}, đứa nào lại gần là ăn đạn" },
        };

        /// <summary>Cà khịa trên kênh chung, theo chuyện vừa xảy ra</summary>
        public static readonly Dictionary<string, string[]> KHIA = new Dictionary<string, string[]>
        {
            // Người nói đang liên trảm {n} mạng
            ["lien_tram"] = new[]
            {
                "Liên trảm {n} rồi, bên {phe2} còn ai không",
                "{n} mạng không chết, gánh team mệt ghê",
                "Ai cản được t không {phe2} ơi",
                "{n} mạng rồi nha, [xếp hàng|đứng thành hàng] vào đi",
            },
            // Phe kia cay vì {ten} đang liên trảm
            ["lien_tram_cay"] = new[]
            {
                "{ten} [hack|bật hack] à, sao lì thế",
                "Ae {phe} đâu quây {ten} lại coi",
                "{ten} gáy ít thôi, lát t bế",
                "Để t xử {ten}, gáy quá rồi",
            },
            // Bot phe địch vừa hạ người chơi {ten}
            ["chet_me"] = new[]
            {
                "{ten} về hậu doanh nằm nghỉ đi",
                "Ơ {ten} [giấy|mỏng] à, một combo là bay",
                "{ten} ơi lần sau mang thêm bình nha",
                "Ra đây làm gì {ten}, về luyện thêm đi",
            },
            // Người chơi {ten} đang liên trảm: phe địch cay
            ["me_lien_tram"] = new[]
            {
                "{ten} mạnh thế, bên t đâu quây nó lại",
                "{ten} đừng gáy, để t ra",
                "Ê {ten} [chơi thuốc|uống nhầm thuốc] à",
            },
            // Phe người nói vừa chiếm thôn giữa
            ["chiem_thon"] = new[]
            {
                "Thôn giữa là nhà phe {phe} rồi nha",
                "Bọn {phe2} chạy đâu hết rồi, thôn giữa trống trơn =))",
                "Cắm chốt thôn giữa, {phe2} khóc đi",
            },
            // Phe người nói vừa mất thôn giữa
            ["mat_thon"] = new[]
            {
                "Cho mượn thôn giữa tí thôi, lát lấy lại",
                "Bên t đi hồi máu thôi, đừng vội mừng",
                "Được mấy phút đâu mà gáy",
            },
            // Người nói vừa thấy chỉ huy phe kia ({ten}) gục
            ["ha_chi_huy"] = new[]
            {
                "Chỉ huy bên {phe2} nằm rồi ae ơi =))",
                "{ten} chỉ huy kiểu gì nằm sớm thế",
                "Bế được chỉ huy {ten} rồi, bọn kia [rã đám|loạn hết] luôn",
            },
            // Còn một phút: phe đang thắng chọc, phe đang thua chống chế
            ["het_gio_thang"] = new[]
            {
                "Còn 1 phút, {phe2} chuẩn bị nhận thua đi",
                "Hơn {n} điểm rồi, {phe2} gỡ kiểu gì đây",
                "GG {phe2}, về ngủ sớm",
            },
            ["het_gio_thua"] = new[]
            {
                "Còn 1 phút thôi, cố lên ae",
                "Thắng cũng nhờ hên thôi, có gì đâu mà gáy",
                "Trận sau biết tay",
            },
            // Hết trận
            ["ket_thang"] = new[]
            {
                "GG ez",
                "Phe {phe} thắng rồi nha, {phe2} về luyện thêm",
                "Hơn {n} điểm, [quá đã|đã ghê]",
            },
            ["ket_thua"] = new[]
            {
                "Thua vì team t treo máy hết",
                "Trận sau gặp lại, đừng chạy",
                "Lag quá nên thua thôi",
            },
            ["ket_hoa"] = new[]
            {
                "Hòa thôi, chưa phân thắng bại",
                "Trận sau phân xử tiếp",
            },
            // Tướng phe kia vừa ra (phe đó đang bị dồn): phe người nói chọc
            ["tuong_ra"] = new[]
            {
                "Tướng {phe2} ra rồi kìa, sắp thua tới nơi =))",
                "Bên {phe2} phải gọi tướng ra đỡ rồi, yếu thế",
            },
            // Người nói vừa thấy tướng phe kia ({ten}) gục
            ["ha_tuong"] = new[]
            {
                "Hạ được {ten} rồi, dễ ợt",
                "{ten} nằm rồi ae, tướng gì mà mỏng thế",
            },
            // Phe người nói vừa chiếm một hỏa pháo
            ["chiem_phao"] = new[]
            {
                "Pháo về tay phe {phe} rồi nha",
                "Ăn đạn pháo đi bọn {phe2} ơi",
            },
        };
    }
}
