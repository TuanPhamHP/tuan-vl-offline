// Chữ hiển thị của Sự kiện tháng theo thiết kế docs/thiet-ke/giao-dien/su-kien-thang.md (agent thiết kế, chủ dự án duyệt 26/12/2026): lời
// Liên Chi (mục 1), chữ của hội thoại (mục 2), chữ của tab Sự Kiện ở bảng Thế Giới (mục 3). Chỉ dữ liệu, chép nguyên văn; {0}, {1}… là chỗ
// điền số, tên đọc từ dữ liệu game. Tên, lời dẫn món ở SuKienThangData.cs (gen_sukien.py đọc mục 5 của thiết kế).
namespace LacKiem.Data
{
    public static class SuKienThangTalk
    {
        /* ---------- Mục 1: lời Liên Chi ---------- */
        /// <summary>Câu giới thiệu, hiện trước câu của tháng khi người chơi chưa bắt đầu tháng này</summary>
        public const string INTRO = "Ta là Liên Chi, trước coi Hỏa Khí phòng. Nổ hai lần thì kinh thành chuyển ta sang lo hội hè cho lành. Mang nguyên liệu tới đây, ta làm bánh cho.";
        /// <summary>Câu của Liên Chi theo tháng 1..12 (chỉ số 0 bỏ trống)</summary>
        public static readonly string[] LIEN_CHI =
        {
            null,
            "Tết tới rồi! Ta thức trắng ba đêm canh nồi bánh chưng. Đêm thứ ba mới nhớ ra là chưa nhóm lửa.",
            "Ta viết câu đối tặng khắp phố. Nhà nào cũng treo ngược, bảo treo xuôi thì đọc ra chữ của ta.",
            "Ta xịt thử nước hoa lên con chó đầu ngõ. Giờ nó có ba con mèo theo tán, đang xin ta thuốc giải.",
            "Kinh thành lại giao thuốc nổ cho ta! Cả phố tự nhiên rủ nhau về quê thăm họ hàng, thăm luôn cả tháng.",
            "Ta nấu mười bát chè đãi khách. Nếm thử chín bát, còn một bát. Khách nhìn ta, ta nhìn bát.",
            "Đồ chơi cho trẻ con thì ta phải chơi thử cho an toàn. Bọn trẻ xếp hàng chờ từ mùng một, đứa đầu hàng đã mọc râu.",
            "Cuốn lưu bút của ta có mười hai trang, trang nào cũng ghi mãi không quên. Ký tên: ông chủ tiệm mực ta còn thiếu nợ.",
            "Ngưu Lang Chức Nữ mỗi năm gặp một lần. Ta với ông chủ nhà cũng vậy, năm nào ông ấy đòi, năm đó ta trốn được.",
            "Bánh thập cẩm mười món nhân đây! Ta nhớ được sáu. Bốn món kia ai cắn trúng thì báo ta ghi vào công thức.",
            "Mẻ nước hoa tháng ba nồng quá, ong đuổi ta ba dặm. Mẻ này dịu hơn, ong chỉ đi bộ theo.",
            "Ta gói quà tặng sư phụ cũ. Người gửi trả kèm lời phê: gói chưa vuông, làm lại, nộp trước giờ Ngọ.",
            "Thương nhân phương Tây dặn treo ngôi sao lên ngọn thông. Tối qua ta trèo lên treo, sáng nay cả phố mới tìm được thang.",
        };

        /* ---------- Mục 2: hội thoại Liên Chi ---------- */
        /// <summary>Vai trò cạnh tên: "{sự kiện} · còn {n} ngày", ngày cuối "{sự kiện} · hết đêm nay"</summary>
        public const string ROLE_DAYS = "{0} · còn {1} ngày", ROLE_LAST = "{0} · hết đêm nay";
        /// <summary>Bốn ô đáy (thứ tự trên dải): chữ, khóa ấn UiIcons</summary>
        public static readonly (string Text, string Icon)[] ZONES = { ("Mở hộp", "mo"), ("Đổi bánh", "doi"), ("Dùng bánh", "dung"), ("Quà mốc", "qua") };
        public const int Z_BOX = 0, Z_MAKE = 1, Z_USE = 2, Z_GIFT = 3;

        /// <summary>Dòng nhỏ dưới thanh tiến độ (mục 2.2): {0} số mốc quà (GIFT_REQ)</summary>
        public const string BAR_GIFT_AT = "Quà ở mốc {0}", BAR_GIFT_READY = "Đủ {0}, nhận quà đi", BAR_GIFT_DONE = "Đã nhận quà {0}",
            BAR_C_LOCK = "Khóa: cần {0} bánh mỗi loại", BAR_C_OPEN = "Vạch trắng là mốc có quà";
        /// <summary>Câu việc tiếp theo (mục 2.2), chọn câu đầu tiên đúng</summary>
        public const string NEXT_LVL = "Cấp {0} mới đổi và dùng được bánh, đang cấp {1}. Hộp cứ mở, nhớ là hết tháng thì thu lại.",
            NEXT_GIFT = "Có quà chờ nhận ở ô Quà mốc. Quà không nhận thì hết tháng cũng đi theo tháng.",
            NEXT_LOCK_BOTH = "Dùng thêm {0} {1} và {2} {3} nữa là mở khóa {4}.",
            NEXT_LOCK_ONE = "Dùng thêm {0} {1} nữa là mở khóa {2}.",
            NEXT_MILESTONE = "Dùng thêm {0} {1} nữa là nhận {2}.",
            NEXT_NO_MILESTONE = "Hết mốc rồi. {0} vẫn dùng tiếp được, chỉ là không còn ai vỗ tay.",
            NEXT_C_CAP = "Dùng đủ {0} {1} rồi. Tháng này Liên Chi phải công nhận thiếu hiệp ăn khỏe.";

        /// <summary>Khu Mở hộp (mục 2.3)</summary>
        public const string BOX_HAVE = "Mỗi hộp ra một loại nguyên liệu. Đang có {0} {1}, {2} {3}, {4} {5}, {6} {7}.",
            BOX_EMPTY = "Hết hộp rồi. Đi phó bản, việc sư môn, chiến trường, boss, trồng cây hay online đủ giờ đều được nhét hộp.",
            BOX_OPEN1 = "Mở 1", BOX_OPEN_ALL = "Mở hết {0}", BOX_WHERE = "Xem chỗ kiếm";
        /// <summary>Khu Đổi bánh (mục 2.3)</summary>
        public const string MAKE_BTN = "Đổi {0}", MAKE_AB = "Ra bánh nào là do tay, mỗi bên một nửa.", MAKE_C = "Ra một {0}.",
            MAKE_LACK = "Thiếu {0} {1}.", MAKE_LACK_TDN = "Thiếu {0} {1}, Ngự Các có bán.", MAKE_LVL = "Cấp {0} trở lên mới đổi được.";
        /// <summary>Khu Dùng bánh (mục 2.3)</summary>
        public const string USE_HAVE = "Đang có {0}", USE_BTN = "Dùng {0}", USE_LVL = "Cấp {0} trở lên mới dùng được.",
            USE_LOCK = "Khóa tới khi dùng đủ {0} {1} và {0} {2}.", USE_NONE = "Chưa có cái nào, sang Đổi bánh.", USE_CAP = "Tháng này dùng đủ {0} rồi, để người khác ăn với.";
        /// <summary>Khu Quà mốc (mục 2.3)</summary>
        public const string GIFT_LACK = "Dùng đủ {0} {1}, còn thiếu {2}.", GIFT_READY = "Đã dùng đủ {0} {1}.", GIFT_DONE = "Tháng này nhận rồi.",
            GIFT_BTN = "Nhận quà", GIFT_BTN_DONE = "Đã nhận", MILE_TITLE = "Mốc {0}", MILE_NOTE = "tới mốc là tự vào túi";

        /* ---------- Mục 3: tab Sự Kiện ở bảng Thế Giới ---------- */
        /// <summary>Tên trên tranh: "Sự kiện tháng {tháng}"</summary>
        public const string TAB = "Sự Kiện", BANNER = "Sự kiện tháng {0}";
        /// <summary>Câu chỉ dẫn chung, đứng sau câu của tháng trong lời dẫn</summary>
        public const string GUIDE = "Đi phó bản, chạy việc sư môn, ra chiến trường đều được nhét hộp quà. Mở hộp lấy nguyên liệu mang cho Liên Chi làm bánh, phần ăn thì khỏi ai làm hộ.";
        /// <summary>Câu của tháng ở lời dẫn thẻ, tháng 1..12</summary>
        public static readonly string[] CARD =
        {
            null,
            "Cả giang hồ gác kiếm về gói bánh. Đại hiệp chém sắt như chém bùn, cắt đòn bánh tét thì khoanh dày khoanh mỏng, bị mẹ tịch thu dao.",
            "Ngày xuân gặp nhau không ai rút kiếm, chỉ rút hồng bao. Cao thủ khinh công thấy trẻ con là phóng lên mái nhà, trẻ con giờ cũng biết khinh công.",
            "Kinh thành mở hội nước hoa, sát thủ thất nghiệp cả tháng. Nấp trên xà nhà nín thở hai canh giờ, chủ nhà bước vào hỏi ai xịt mùi hoa nhài.",
            "Pháo hoa nổ rợp trời, chưởng môn các phái ngồi xem rất trật tự. Ghế hàng đầu để trống, vì hàng đầu năm ngoái giờ vẫn chưa mọc lại lông mày.",
            "Nóng tới mức cao thủ hệ Hỏa bị cả phái mời ra ngoài ngủ. Cao thủ hệ Thủy thì một tháng nhận bốn trăm lời kết nghĩa huynh đệ.",
            "Ngày của trẻ con, các đại hiệp sáu mươi tuổi xếp hàng nhận quà rất đúng giờ. Hỏi tuổi thì ai cũng khai lên tám, râu là râu giả.",
            "Các phái cho đệ tử nghỉ hè. Đệ tử ôm nhau khóc ngoài cổng, sư phụ đóng cổng lại rồi mở tiệc.",
            "Đêm Thất Tịch, có đôi thì đi ngắm sao, lẻ bóng thì đi đánh quái. Bầy quái đã gửi đơn xin mọi người sớm có đôi.",
            "Trăng tròn, bánh tròn, bụng cũng tròn. Khinh công cả giang hồ tháng này đồng loạt thấp đi một thước, thợ lợp ngói làm không hết việc.",
            "Hội nước hoa trở lại vì mẻ tháng ba bán ế, à không, vì được yêu mến. Cái Bang cũng cử người dự thi, ban giám khảo xin nghỉ ốm cả bàn.",
            "Đệ tử các phái đua nhau tặng quà thầy. Sư phụ dặn thầy không cần quà cáp, dặn ba lần, lần nào cũng kèm địa chỉ nhà.",
            "Ông lão áo đỏ từ phương Tây chui ống khói tặng quà. Ba phái đã bắt nhầm ông vì tưởng trộm, có phái bắt hai lần vì quà lần đầu nhỏ.",
        };
        /// <summary>Dòng nhỏ của dòng "Tháng này" trên thẻ, tháng 1..12</summary>
        public static readonly string[] CARD_SMALL =
        {
            null,
            "Nhà nào cũng bảo bánh nhà mình vuông nhất, kể cả nhà gói bánh tét.",
            "Lì xì mở ra thì phải cười, dù bên trong là lời chúc.",
            "Cả kinh thành thơm nức, trừ người vừa đi đánh quái về.",
            "Nhìn lên trời cho đẹp, nhìn xuống đất kẻo giẫm ngòi.",
            "Nóng thì ăn chè. Vẫn nóng thì đổ tại chè.",
            "Đồ chơi dành cho trẻ con, người lớn chỉ thử hộ tới tối.",
            "Lưu bút viết ba trang không mỏi, chép bài một dòng đã đau tay.",
            "Có đôi thì tặng quà, lẻ bóng thì tự tặng rồi giả vờ bất ngờ.",
            "Trăng thì ai cũng có phần, bánh thì phải nhanh tay.",
            "Giống tháng ba, chỉ khác là lần này có mở cửa sổ.",
            "Quà biếu thầy thì thầy nhận, điểm thì vẫn thế.",
            "Trang trí cây thông thì đông người, dọn thì chưa thấy ai.",
        };
        /// <summary>Neo dọc ảnh nền theo tháng (mục 3): 36%, riêng tháng 4, 5, 6, 10 là 40%</summary>
        public static float BannerAnchor(int month) => month == 4 || month == 5 || month == 6 || month == 10 ? 0.40f : 0.36f;
        /// <summary>Các dòng của thẻ: nhãn, chữ, dòng nhỏ</summary>
        public const string ROW_MONTH = "Tháng này", ROW_TIME = "Thời gian", ROW_TIME_V = "Từ ngày 1 tới hết ngày {0} tháng {1}",
            ROW_TIME_S = "Sang tháng là thu hết hộp, nguyên liệu và bánh, cất kỹ mấy cũng thu.", ROW_USED = "Đã dùng", ROW_BOX = "Kiếm hộp",
            ROW_BOX_S = "Số trong ô là số hộp mỗi lần. Không giới hạn mỗi ngày.", ROW_COND = "Điều kiện", ROW_COND_V = "Cấp {0} trở lên mới đổi và dùng được bánh",
            ROW_COND_S = "Chưa đủ cấp vẫn nhặt và mở hộp được.";
        /// <summary>Nhãn nguồn hộp (số đọc từ SRC_* nhân BOX_MUL; riêng Thương Hội là ThuongHoi.SK_BOX, không nhân)</summary>
        public const string SRC_ONLINE = "Online {0} phút", SRC_DUN = "Mỗi ải phó bản", SRC_TNT = "Mỗi ải Thái Nhất Tháp", SRC_SECT = "Trả việc sư môn", SRC_TH = "Trả việc Thương Hội",
            SRC_CT = "Chiến trường", SRC_CT_WIN = "Chiến trường, thắng", SRC_WB_KILL = "Tự tay hạ boss", SRC_WB_SMALL = "Đại Chiến Bảo Hạp",
            SRC_WB_BIG = "Rương Vàng", SRC_PLANT = "Thu hoạch cây", SRC_PLANT_BIG = "Thu hoạch Bồ Đề Rụng Vàng";
        /// <summary>Nhãn trên tranh và câu tình trạng ở chân thẻ (chọn dòng đầu tiên đúng)</summary>
        public const string TAG_DAYS = "Còn {0} ngày", TAG_LAST = "Hết đêm nay", TAG_LVL = "Cần cấp {0}",
            ST_LVL = "Cần cấp {0}, đang cấp {1}. Hộp thì cứ mở trong Túi đồ.", ST_GIFT = "Quà {0} đang chờ, gặp Liên Chi ở Biện Kinh mà nhận.",
            ST_BOX = "Còn {0} hộp chưa mở. Liên Chi đứng ở Biện Kinh.", ST_IDLE = "Liên Chi đứng ở Biện Kinh, bếp vẫn đỏ lửa.";
        /// <summary>Nhóm quà của thẻ: tiêu đề, ghi chú</summary>
        public const string G_BOX_NOTE = "trúng một loại", G_AB = "Hai loại bánh thường", G_EACH = "mỗi cái một món", G_MILE = "Mốc {0}", G_MILE_NOTE = "đã qua thì mờ",
            G_MILE_TIP = "Dùng đủ {0} {1}: {2}.", G_GIFT = "Dùng đủ {0} mỗi loại", G_GIFT_NOTE = "mỗi tháng một lần";
    }
}
