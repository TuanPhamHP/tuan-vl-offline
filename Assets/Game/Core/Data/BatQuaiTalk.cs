// Lời NPC của hệ Bát Quái (Runtime/UI/HudBatQuai.cs). Câu rút gọn từ lời server (gongyeshijia.lua, 空空和尚.lua); chỗ tự viết ghi ở mục Chưa
// chốt của docs/thiet-ke/giao-dien/npc.md cho agent thiết kế viết lại.
namespace LacKiem.Data
{
    public static class BatQuaiTalk
    {
        /// <summary>Công Dã: lời chào (rút gọn lời main của gongyeshijia.lua, viên đá gọi là Hào Thạch)</summary>
        public const string CD_SAY = "Ta là truyền nhân Công Dã thế gia, cùng lão Lưu ở Tương Dương chế ra Hào Thạch và trang bị Bát Quái thần kỳ.";
        /// <summary>Công Dã: lời trước nút nhận Tụ Linh Đỉnh (tự viết)</summary>
        public const string CD_DINH = "Ngươi chưa có Tụ Linh Đỉnh. Bảo đỉnh này dung nạp linh khí thế gian, Hào Thạch nhận được đều cất trong đó.";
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
        /// <summary>Thần Du Chân Nhân: lời của choose_lingqi (Thái Hư Bát Quái Bài là Vòng Thái Hư Bát Quái)</summary>
        public const string TD_SAY = "Muốn kích hoạt bát quái trên trang bị, cần Vòng Thái Hư Bát Quái tương ứng, nếu đưa đủ số lượng ta sẽ kích hoạt cho ngươi.";
        /// <summary>Thần Du Chân Nhân: chưa mặc món Bát Quái nào (lời mianfei_jihuo)</summary>
        public const string TD_NONE = "Ta không rảnh kiểm tra hành trang của ngươi, hãy mặc trang bị cần kích hoạt vào rồi đến gặp ta.";
    }
}
