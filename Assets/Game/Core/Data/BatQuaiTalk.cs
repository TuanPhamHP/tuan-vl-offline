// Lời NPC của hệ Bát Quái (Runtime/UI/HudBatQuai.cs). Câu rút gọn từ lời server (gongyeshijia.lua, 空空和尚.lua); chỗ tự viết ghi ở mục Chưa
// chốt của docs/thiet-ke/giao-dien/npc.md cho agent thiết kế viết lại.
namespace LacKiem.Data
{
    public static class BatQuaiTalk
    {
        /// <summary>Công Dã: lời chào (rút gọn lời main của gongyeshijia.lua, viên đá gọi là Linh thạch (Khảm))</summary>
        public const string CD_SAY = "Ta là truyền nhân Công Dã thế gia, cùng lão Lưu ở Tương Dương chế ra Linh thạch (Khảm) và trang bị Bát Quái thần kỳ.";
        /// <summary>Công Dã: lời trước nút nhận Tụ Linh Đỉnh (tự viết)</summary>
        public const string CD_DINH = "Ngươi chưa có Tụ Linh Đỉnh. Bảo đỉnh này dung nạp linh khí thế gian, Linh thạch (Khảm) nhận được đều cất trong đó.";
        /// <summary>Công Dã: lời trước nút Lãnh Bảo Điển (lời bagua_baodian)</summary>
        public const string CD_BAO_DIEN = "'Bát Quái Bảo điển' này ghi chép liên quan đến bộ Bát Quái!";
        /// <summary>Công Dã: chưa có vật thêm vào nào (tự viết)</summary>
        public const string CD_ADD_NONE = "Muốn có hiệu quả tốt nhất cần thêm các vật phẩm giá trị như Xích Thiết Tinh, Nguyệt Hoa.";
        /// <summary>Công Dã: giải thích giá trị (rút gọn lời how_jihuo_bagua2, how_jihuo_bagua3 và chongzu_bagua)</summary>
        public const string CD_ADD = "Giá trị cao thì cấp bộ cao hơn, tách bộ ít mất trang bị hơn; nạp 10000 lượng giá trị thì tách ra không mất món nào.";
        /// <summary>Công Dã: chưa đủ bốn món của bộ nào (tự viết, theo lời how_jihuo_bagua2)</summary>
        public const string CD_SUIT_NONE = "Muốn kích hoạt bộ Bát Quái, đầu tiên phải có đủ bốn trang bị Bát Quái đã kích hoạt đúng quái vị của bộ. Xem 'Bát Quái Bảo Điển'.";
        /// <summary>Công Dã: nhắc trước các nút tách bộ (lời chongzu_bagua)</summary>
        public const string CD_DEPOSE = "Xin chú ý! Cần phải nạp vào 10000 lượng giá trị mới có thể đảm bảo khi tách ra trang bị của bạn không biến mất.";
        /// <summary>Công Dã: trước các nút rút Linh thạch (Khảm) (rút gọn lời how_get_lingshi)</summary>
        public const string CD_RUT = "Nguyên Thạch phân thành Thiên, Địa, Nhân, tương ứng với 3 vị trí thuộc tính 1, 2, 3. Muốn nhận được thuộc tính ở vị trí nào phải dùng loại Nguyên Thạch đó.";
        /// <summary>Công Dã: chưa rút được gì (rút gọn lời how_get_lingshi, chouqu_lingshi; tự viết phần chỗ mua)</summary>
        public const string CD_RUT_NONE = "Muốn nhận Linh thạch (Khảm), phải có Nguyên Thạch trước và các trang bị hiệu quả trong hành trang. Nguyên Thạch có bán ở Chủ tiệm tạp hóa.";
        /// <summary>Công Dã: có Thiên Cơ Toàn mà không có trang bị Bát Quái trong hành trang (rút gọn lời how_chouqu)</summary>
        public const string CD_DRILL_NONE = "Trang bị Bát Quái chỉ cần dùng Thiên Cơ toàn là có thể lấy, nhưng chỉ lấy được 1 Linh thạch (Khảm) ra. Hãy cởi trang bị cần lấy cho vào hành trang.";
        /// <summary>Công Dã: trước các nút hợp thành (rút gọn lời hechenglingshi)</summary>
        public const string CD_MAKE = "Chỉ cần phối phương và Linh thạch (Khảm) cùng đặt trên cột hợp thành để tạo ra Linh thạch (Khảm) theo phối phương.";
        /// <summary>Công Dã: chưa đủ Linh thạch (Khảm) cho phối phương nào (tự viết, theo lời lingshipeifanghuode)</summary>
        public const string CD_MAKE_NONE = "Chưa đủ Linh thạch (Khảm) cho phối phương nào. Hoàn thành nhiệm vụ sư môn mỗi ngày, chưởng môn sẽ tặng phối phương vào Tụ Linh Đỉnh.";
        /// <summary>Chủ tiệm tạp hóa: lời về Nguyên Thạch (rút gọn lời yuanshihuode của Công Dã)</summary>
        public const string TH_NT = "Nguyên Thạch khác nhau có vị trí thuộc tính linh khí tương ứng khác nhau, Nguyên Thạch không cùng đẳng cấp lấy được thuộc tính tối cao khác nhau.";
        /// <summary>Thần Du Chân Nhân: lời của choose_lingqi (Thái Hư Bát Quái Bài là Vòng Thái Hư Bát Quái)</summary>
        public const string TD_SAY = "Muốn kích hoạt bát quái trên trang bị, cần Vòng Thái Hư Bát Quái tương ứng, nếu đưa đủ số lượng ta sẽ kích hoạt cho ngươi.";
        /// <summary>Thần Du Chân Nhân: chưa mặc món Bát Quái nào (lời mianfei_jihuo)</summary>
        public const string TD_NONE = "Ta không rảnh kiểm tra hành trang của ngươi, hãy mặc trang bị cần kích hoạt vào rồi đến gặp ta.";
    }
}
