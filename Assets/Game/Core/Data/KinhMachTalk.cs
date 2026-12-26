// Chữ của Kinh mạch theo docs/thiet-ke/giao-dien/kinh-mach.md mục 1 (agent thiết kế; chủ dự án chốt 27/12/2026 giữ tên server cho sáu món):
// lời Nhạc Bất Quần, câu đả thông, hụt, tẩy, lý do chưa đả thông, báo toàn server, nhãn bảng. Tên món đọc từ ItemLooks, số từ KinhMach.cs
namespace LacKiem.Data
{
    public static class KinhMachTalk
    {
        /* ---------- Mục 1.2: lời Nhạc Bất Quần ---------- */
        public const string SAY_NONE = "Ta là Quân Tử Kiếm Nhạc Bất Quần, xưa nay không giấu ai điều gì. Quyển trong tay áo là sách nấu ăn.";
        public const string SAY_OPEN = "Kinh mạch cũng như đường phố: thông thì chạy, tắc thì ngồi chửi. Ngươi tới để thông hay tới để chửi?";
        public const string SAY_LVL = "Chưa đủ cấp mà đòi đột phá thì chỉ có đột tử. Về luyện thêm đi, ta quân tử nên mới nói thật.";
        public const string SAY_REBIRTH = "Cảnh giới này dành cho người chết đi sống lại nhiều lần. Trông ngươi còn tươi quá.";
        public const string SAY_SAINT = "Bốn huyệt cuối chưa thông mà đòi làm Thánh. Thánh kiểu đó người ta gọi là thánh nói.";
        public const string SAY_GIFT = "Lòng thành thì ta thấy rồi. Còn lễ thì ta chưa thấy.";
        /// <summary>Đột phá xong; {0} là cảnh giới mới</summary>
        public const string SAY_UP = "Thông rồi! Từ nay ngươi là {0}. Thấy người nhẹ hẳn là phải, hành trang cũng vừa nhẹ đi.";
        public const string SAY_TOP = "Đã là Võ Thánh rồi còn tìm ta làm gì? Trên đó hết bậc, ngươi ngồi xuống uống trà đi.";
        public const string SAY_CRAFT = "Bạc đấy, bạc thật. Khắp giang hồ chỉ có ta là không bạc với ai.";
        public const string SAY_CRAFT_DONG = "Chưa đủ ba người đồng thì ghép kiểu gì? Ta là quân tử, không phải ảo thuật.";
        public const string SAY_CRAFT_VANG = "Người đồng đủ rồi, vàng thì chưa. Quân tử không bàn chuyện tiền, chỉ chìa tay.";

        /* ---------- Mục 1.3: đả thông, tẩy mạch ---------- */
        /// <summary>Đả thông thành; {0} huyệt, {1} tầng</summary>
        public const string NODE_OK = "Thông! {0} lên tầng {1}.";
        /// <summary>Đả thông hụt; {0} chân khí, {1} số món, {2} tên món (không có vật liệu thì bỏ phần món)</summary>
        public const string NODE_MISS = "Đả thông hụt: mất {0} chân khí, {1} {2}.", NODE_MISS_QI = "Đả thông hụt: mất {0} chân khí.";
        /// <summary>Câu đùa nối sau câu hụt, giao diện xoay vòng lần lượt (không dùng RNG của sim)</summary>
        public static readonly string[] MISS_JOKE = { "Huyệt này khó tính, để hôm khác nó vui.", "Châm lệch một ly, chân khí đi một dặm.", "Huyệt có nhúc nhích. Nhúc nhích thôi." };
        public const string NODE_RISK = "Hụt thì mất cả chân khí lẫn vật liệu, huyệt vẫn giữ tầng.";
        /// <summary>Hỏi lại trước khi tẩy; {0} số huyệt, {1} chân khí, {2} tên Đồng Nhân, {3} tên Ngân Nhân</summary>
        public const string RESET_ASK = "Tẩy là {0} huyệt về tầng 0, {1} chân khí về Khí Hải. {2}, {3} đã tốn thì mất luôn. Bấm lần nữa để tẩy.";
        public const string RESET_OK = "Tẩy xong: {0} chân khí đã về Khí Hải.";
        public const string NODE_FULL = "Đã thông đủ sáu tầng.";

        /* ---------- Mục 1.4: báo toàn server ---------- */
        public const string NEWS_HOANG = "{0} đả thông kinh mạch, lên cảnh giới Võ Hoàng! Giang hồ xin dịch ra một chút cho Hoàng thượng ngồi.";
        public const string NEWS_THANH = "{0} đã thành Võ Thánh! Từ nay ho một tiếng, võ lâm tưởng sấm.";

        /* ---------- Mục 2.5: lý do chưa đả thông ---------- */
        public const string WHY_NONE = "Chưa có cảnh giới, gặp Nhạc Bất Quần ở Hoa Sơn để đột phá.";
        /// <summary>{0} cảnh giới, {1} tầng</summary>
        public const string WHY_REALM = "Cần cảnh giới {0} mới đả thông tầng {1}.";
        /// <summary>{0} tầng, {1} huyệt; nhiều huyệt thì {1} là danh sách nối "hoặc"</summary>
        public const string WHY_PRE = "Cần đạt tầng {0} trước: {1}.", WHY_PRE_MANY = "Cần một huyệt đạt tầng {0} trước: {1}.", OR = " hoặc ";
        /// <summary>Huyệt gốc: huyệt cuối của mạch phải đạt tầng trước; {0} tầng, {1} huyệt cuối</summary>
        public const string WHY_ROOT = "Cần đạt tầng {0} trước: {1}.";
        /// <summary>{0} huyệt, {1} huyệt kia</summary>
        public const string WHY_CLASH = "{0} tương xung với huyệt đã mở: {1}.";
        public const string WHY_QI = "Khí Hải thiếu {0} chân khí.";
        /// <summary>{0} trần, {1} cảnh giới</summary>
        public const string WHY_FULL = "Đan Điền đã gần đầy trần {0} của cảnh giới {1}.";
        /// <summary>{0} số, {1} món</summary>
        public const string WHY_MAT = "Thiếu {0} {1} cho một lần thử.";

        /* ---------- Bảng, hội thoại ---------- */
        public const string NO_REALM = "Chưa khai mạch";
        public const string ROOT_NOTE = "Huyệt gốc của mạch, mở không tốn chân khí. Mỗi tầng sau cần {0} đạt tầng trước.";
        public const string NOT_LIVE = "(chưa có tác dụng)";
        public const string TU_LINH = "Tụ Linh còn {0} phút";
        public const string BTN_NODE = "Đả thông", BTN_UP = "Đột phá", BTN_CRAFT_1 = "Ghép 1", BTN_CRAFT_ALL = "Ghép hết {0}", BTN_RESET = "Tẩy mạch", BTN_RESET_ARM = "Tẩy thật",
            BTN_GO = "Đi tới", BTN_PANEL = "Bảng Kinh mạch";
        /// <summary>Khung ghép: "Mỗi lần {tiền}, ghép là ăn chắc."</summary>
        public const string CRAFT_FEE = "Mỗi lần {0}, ghép là ăn chắc.";
    }
}
