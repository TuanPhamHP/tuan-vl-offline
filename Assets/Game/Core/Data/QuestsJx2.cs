// Nhiệm vụ của thế giới JX2 (chủ dự án 23/12/2026: người mới vào không thấy việc gì để làm). Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World
// trong phần khởi tạo. Chuỗi Tân thủ theo Arc 0 của docs/tham-khao/vltk2/07-nhiem-vu-chinh-tuyen.md: Dã Tẩu ở Tuyền Châu giao, cấp 1 đến 10,
// NPC và bãi quái đều có sẵn ở Tuyền Châu (jx100), Tây Tuyền Châu (jx105), Bắc Tuyền Châu (jx108). JX2 bắt "luyện lên cấp N" thì ở đây
// thay bằng việc dẹp quái ở bãi hợp cấp, vì sổ nhiệm vụ chưa có kiểu bước theo cấp.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsJx2
    {
        /// <summary>Người giao chuỗi Tân thủ: Dã Tẩu ở Tuyền Châu</summary>
        public const string GIVER = "jx100_00";
        /// <summary>Việc đầu của chuỗi Tân thủ: nhân vật mới nhận luôn lúc vào game (Game.StartNewbie)</summary>
        public const string FIRST = "tt1";
        public const string ARC = "Tân thủ Tuyền Châu";

        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        /// <summary>Việc của chuỗi Tân thủ; thưởng để trống (Xp = 0) thì Quests tự đặt theo cấp như chính tuyến</summary>
        static QuestDef TanThu(string id, string after, string name, double lvl, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "arc", Arc = ARC, After = after, Name = name, Giver = GIVER, Lvl = lvl, Text = text, Done = done, Steps = steps, ItemQ = itemQ };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            TanThu("tt1", null, "Thăm hỏi", 1,
                "Mới tới Tuyền Châu thì phải biết chỗ mua sắm. Lão tặng thiếu hiệp cuốn Giang Hồ Chỉ Nam, cứ theo đó mà chào các chủ tiệm trong thành.",
                "Biết chỗ mua sắm rồi thì ra ngoài thành rèn luyện được. Chút quà này thiếu hiệp cầm lấy.", new List<QuestStep>
            {
                Talk("jx100_01", "Binh khí trong tiệm đều rèn kỹ. Lên cấp thì ghé lại xem món mới."),
                Talk("jx100_04", "Áo vải bền, mặc lâu không rách. Thiếu hiệp cần thì cứ ghé."),
                Talk("jx100_05", "Y phục nữ ở đây may theo kiểu Giang Nam, giang hồ ai cũng khen."),
                Talk("jx100_06", "Nhẫn, dây chuyền, ngọc bội đủ cả. Đeo vào thêm sức, thêm may."),
                Talk("jx100_02", "Mất máu thì uống thuốc, đừng cố. Tiệm ta lúc nào cũng có sẵn."),
                Talk("jx100_03", "Lặt vặt gì cũng có. Túi đầy thì mang đồ thừa tới đây bán."),
            }, 1),
            TanThu("tt2", "tt1", "Cách chiến đấu", 1,
                "Muốn đi xa thì phải biết đánh. Thiếu hiệp hỏi chuyện Vệ binh, Võ sư, Thủ khố, rồi ra Tây Tuyền Châu bắt vài con thỏ hoang thử tay.",
                "Ra tay được rồi đấy. Đường còn dài, cứ từ từ mà đi.", new List<QuestStep>
            {
                Talk("jx100_31", "Ra cổng tây là Tây Tuyền Châu, cổng bắc là Bắc Tuyền Châu. Thỏ hoang ngoài đó hiền, hợp cho người mới tập."),
                Talk("jx100_27", "Thấy quái thì ra tay trước, máu xuống nửa thì uống thuốc. Bấm Space là tự đánh, tự nhặt đồ."),
                Talk("jx100_08", "Đồ chưa dùng tới thì gửi ở rương của ta, đi xa không lo đầy túi."),
                Kill("jx105", "jxm_328", 15, "Thỏ hoang chạy tán loạn. Tay đã quen kiếm hơn một chút."),
            }),
            TanThu("tt3", "tt2", "Giao lưu", 3,
                "Đi giang hồ phải có bạn. Thiếu hiệp ghé tửu lâu và tiêu cục làm quen, nghe họ kể chuyện ngoài thành.",
                "Đường bắc yên rồi, tửu lâu lại đông khách. Thiếu hiệp bắt đầu có chút tiếng tăm rồi đấy.", new List<QuestStep>
            {
                Talk("jx100_39", "Tin giang hồ đều qua tửu lâu. Dạo này bọn lưu manh ở Bắc Tuyền Châu chặn đường khách tới quán ta."),
                Talk("jx100_34", "Tiêu cục cần người có gan. Dẹp được bọn lưu manh thì ta nhớ mặt thiếu hiệp."),
                Kill("jx108", "jxm_46", 20, "Bọn lưu manh bỏ chạy về phía rừng, đường bắc thông rồi."),
            }, 1),
            TanThu("tt4", "tt3", "Kiến thức môn phái", 5,
                "Trước khi bái sư nên biết các phái ra sao. Bách Hiểu Sinh biết hết chuyện thiên hạ, hỏi hắn rồi gặp Sứ giả môn phái.",
                "Biết người biết ta. Giờ chỉ còn luyện cho đủ sức.", new List<QuestStep>
            {
                Talk("jx100_40", "Mỗi phái một đường võ, có phái đánh gần, có phái đánh xa, có phái chữa thương. Tới cấp 10 thì gặp Sứ giả môn phái mà chọn."),
                Talk("jx100_23", "Tới cấp 10 thiếu hiệp quay lại, ta đưa tới phái mình chọn."),
                Kill("jx105", "jxm_328", 30, "Thỏ trắng ở Tây Tuyền Châu đã thưa hẳn. Tay kiếm vững hơn nhiều rồi."),
            }),
            TanThu("tt5", "tt4", "Câu chuyện năm xưa", 7,
                "Năm xưa lão cũng từng cầm kiếm. Thỏ xám phá ruộng ở Tây Tuyền Châu, sói xám kéo về Bắc Tuyền Châu, thiếu hiệp dẹp chúng rồi về đây nghe lão kể chuyện.",
                "Năm ấy lão đi khắp giang hồ, giờ chỉ còn cái chân đau. Thiếu hiệp đủ sức rồi, đi tìm sư môn đi.", new List<QuestStep>
            {
                Kill("jx105", "jxm_329", 20, "Thỏ xám nhanh hơn thỏ trắng nhiều, đánh trúng được là đã khá."),
                Kill("jx108", "jxm_331", 20, "Bắc Tuyền Châu yên ắng trở lại."),
            }, 2),
            TanThu("tt6", "tt5", "Chọn đường", 7,
                "Muốn đi xa phải có sư môn. Luyện tới cấp 10 rồi gặp Sứ giả môn phái trong thành mà bái sư một nơi hợp với mình.",
                "Có sư môn rồi thì đường giang hồ bớt cô độc. Bộ đầu trong thành treo truy nã, sứ giả môn phái có việc sư môn mỗi ngày, cứ thế mà luyện.", new List<QuestStep>
            {
                new QuestStep { Kind = "sect", Need = 1 },
            }),
        };
    }
}
