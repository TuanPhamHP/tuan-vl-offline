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
        /// <summary>Công Dã: các mục hợp bộ, gỡ bộ, rút Hào Thạch của server làm ở vòng sau (tự viết)</summary>
        public const string CD_LATER = "Hợp thành, gỡ bộ trang bị Bát Quái và rút Hào Thạch khỏi trang bị sẽ mở ở bản sau.";
        /// <summary>Thần Du Chân Nhân: lời của choose_lingqi (Thái Hư Bát Quái Bài là Vòng Thái Hư Bát Quái)</summary>
        public const string TD_SAY = "Muốn kích hoạt bát quái trên trang bị, cần Vòng Thái Hư Bát Quái tương ứng, nếu đưa đủ số lượng ta sẽ kích hoạt cho ngươi.";
        /// <summary>Thần Du Chân Nhân: chưa mặc món Bát Quái nào (lời mianfei_jihuo)</summary>
        public const string TD_NONE = "Ta không rảnh kiểm tra hành trang của ngươi, hãy mặc trang bị cần kích hoạt vào rồi đến gặp ta.";
    }
}
