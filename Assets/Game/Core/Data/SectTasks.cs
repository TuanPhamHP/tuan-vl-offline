// Nhiệm vụ sư môn (docs/thiet-ke/nhiem-vu-v2.md mục 6): lời sứ giả theo phái, tên vật phẩm thu theo loại quái. Số liệu ở Economy.cs.
// Chỉ dữ liệu và hàm thuần; gieo việc, tiến độ, thưởng nằm ở Sim/Game.SectTask.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Lời của một phái cho ba loại việc và lúc trả việc. Chỗ trống: {n} số lượng, {mob} tên quái, {item} vật phẩm, {map} nơi, {npc} người nhận thư</summary>
    public class SectLines
    {
        public string Kill, Collect, Talk, Done;
    }

    public static class SectTasks
    {
        /// <summary>Vai NPC giao việc sư môn ở các thành; sứ giả bái sư (vai "sect") ở Lạc Hà Trấn cũng giao việc sau khi đã nhập môn</summary>
        public const string ROLE = "sumon";
        public static bool IsEnvoy(NpcDef n) => n != null && (n.Role == ROLE || n.Role == "sect");

        /// <summary>Lời giao việc theo phái (giọng theo the-gioi.md mục 1: ngắn, giọng giang hồ, không giảng giải)</summary>
        public static readonly JsMap<SectLines> LINES = new JsMap<SectLines>
        {
            ["thieulam"] = new SectLines
            {
                Kill = "Phương trượng tụng kinh mà {mob} ở {map} gõ mõ lệch nhịp. Ngươi xuống núi hàng phục {n} tên, nhẹ tay nhưng dứt khoát.",
                Collect = "Tàng Kinh Các cần vật chứng ghi sổ công đức. Mang về {n} {item} lấy từ {mob} ở {map}, đừng mang cả con.",
                Talk = "Thư của Giới Luật Viện gửi {npc} ở {map}. Đừng mở, lần trước có chú tiểu mở ra, giờ vẫn đang quét sân.",
                Done = "A di đà Phật. Sổ công đức ghi thêm một dòng, bữa tối thêm một miếng đậu phụ.",
            },
            ["vodang"] = new SectLines
            {
                Kill = "Thế ở {map} đang nghiêng vì {mob}. Ngươi tới dẹp {n} tên cho cân, đừng dẹp quá tay kẻo nghiêng sang bên kia.",
                Collect = "Lò đan Tử Tiêu Cung thiếu vị dẫn. Lấy {n} {item} từ {mob} ở {map} về, nhanh kẻo sư thúc bỏ tạm củ gừng.",
                Talk = "Thư chưởng môn gửi {npc} ở {map}. Đi nhẹ, nói ít, và đừng dừng lại đánh Thái Cực giữa đường.",
                Done = "Việc xong mà tâm không động, khá lắm. Ta thì động rồi, vì đợi lâu quá.",
            },
            ["ngami"] = new SectLines
            {
                Kill = "Dân {map} kêu khổ vì {mob}. Kiếm Nga Mi đã ra khỏi vỏ thì hạ đủ {n} tên, chứ rút ra cất vào mãi mòn vỏ.",
                Collect = "Dược phòng Kim Đỉnh cần {n} {item}. {mob} ở {map} có sẵn, chúng không cho thì ngươi thuyết phục bằng kiếm.",
                Talk = "Thư tay của sư thái gửi {npc} ở {map}. Giữ cho khô, sư thái viết lại lần nữa là cả núi phải nín thở.",
                Done = "Làm gọn, không ồn ào. Sư thái gật đầu một cái, năm nay mới gật hai lần.",
            },
            ["duongmon"] = new SectLines
            {
                Kill = "Đường gia bảo ra giá: {n} đầu {mob} ở {map}. Phi đao nhớ nhặt về, xưởng đang tính tiền từng cái.",
                Collect = "Xưởng cơ quan cần vật liệu. Mang về {n} {item} từ {mob} ở {map}, đừng làm trầy, thợ xưởng khóc đấy.",
                Talk = "Bản vẽ cơ quan gửi {npc} ở {map}. Ống thư có khóa, bẻ sai nấc là cháy. Lông mày ta mất vì thế.",
                Done = "Đủ số, đúng hẹn. Đường Môn không thiếu công ai một phân, chỉ thiếu ngón tay của vài thợ.",
            },
            ["ngudoc"] = new SectLines
            {
                Kill = "Giáo chủ có cổ mới muốn thử. {mob} ở {map} hợp làm mồi, hạ {n} tên rồi về kể chúng ngã kiểu gì, giáo chủ thích nghe.",
                Collect = "Vạc luyện độc đang đói, réo cả đêm. Kiếm {n} {item} từ {mob} ở {map}, tươi thì nó chịu im.",
                Talk = "Lọ thuốc giải gửi {npc} ở {map}. Đừng ngửi, đừng lắc, đừng hỏi giải cho cái gì.",
                Done = "Vạc sôi rồi, nghe như nó khen ngươi. Mà nó khen ai thì người đó nên rửa tay.",
            },
        };
        /// <summary>Lời chung cho phái chưa có lời riêng (phái mở sau này)</summary>
        public static readonly SectLines COMMON = new SectLines
        {
            Kill = "Sư môn có lệnh: {mob} đang quấy {map}, ngươi tới hạ {n} tên. Sư huynh ngươi định đi, nhưng tự nhiên đau bụng.",
            Collect = "Sư môn cần {n} {item}, lấy từ {mob} ở {map}. Để làm gì thì ta cũng chưa được nghe.",
            Talk = "Thư của sư môn gửi {npc} ở {map}, đưa tận tay. Bồ câu nhà ta xin nghỉ phép rồi.",
            Done = "Việc đã xong, sư môn ghi công. Mực hơi nhạt, nhưng ghi thật.",
        };
        public static SectLines LinesOf(string sect) => (sect != null ? LINES[sect] : null) ?? COMMON;

        // Phái sinh từ JX2 (SkillsJx2.SECTS) chưa có lời riêng: dùng lời chung
        static SectTasks() { foreach (var sd in SkillsJx2.SECTS) if (LINES[sd.Id] == null) LINES[sd.Id] = COMMON; }

        /// <summary>Lời người nhận thư đáp lại</summary>
        public const string TALK_REPLY = "Thư của quý phái, ta nhận rồi. Về thưa lại mọi việc vẫn như đã hẹn, và chữ chưởng môn vẫn khó đọc như cũ.";

        /// <summary>Tên vật phẩm theo từ trong tên quái (viết thường); xét lần lượt, từ nào khớp trước thì lấy</summary>
        static readonly (string key, string item)[] BY_NAME =
        {
            ("huyết liên", "Phù lệnh Huyết Liên"), ("giáo đồ", "Phù lệnh tà giáo"), ("tín đồ", "Phù lệnh tà giáo"), ("sói", "Nanh sói"), ("lang", "Nanh sói"), ("heo", "Nanh heo rừng"), ("lợn", "Nanh heo rừng"),
            ("gấu", "Mật gấu"), ("hổ", "Vuốt hổ"), ("báo", "Vuốt báo"), ("thỏ", "Lông thỏ rừng"), ("khỉ", "Lông khỉ núi"), ("vượn", "Lông vượn núi"), ("dơi", "Cánh dơi"),
            ("tặc", "Lệnh bài sơn tặc"), ("phỉ", "Lệnh bài sơn tặc"), ("cướp", "Lệnh bài sơn tặc"), ("lâu la", "Lệnh bài sơn tặc"), ("lưu manh", "Khăn buộc đầu lưu manh"), ("côn đồ", "Khăn buộc đầu lưu manh"),
            ("binh", "Thẻ bài quân"), ("lính", "Thẻ bài quân"), ("quân", "Thẻ bài quân"), ("kỵ", "Thẻ bài quân"), ("cung thủ", "Bao tên rỗng"), ("thích khách", "Mảnh mặt nạ thích khách"), ("sát thủ", "Mảnh mặt nạ thích khách"),
        };
        /// <summary>Tên vật phẩm theo thân hình quái (Look.Body) khi tên quái không nói lên điều gì</summary>
        static readonly JsMap<string> BY_BODY = new JsMap<string>
        {
            ["spider"] = "Tơ nhện", ["snake"] = "Nọc rắn", ["scorpion"] = "Đuôi bọ cạp", ["ghost"] = "Mảnh tàn hồn", ["worm"] = "Kén cổ trùng", ["beast"] = "Da thú", ["human"] = "Tín vật giang hồ",
        };
        /// <summary>Vật phẩm phải thu từ một loại quái: theo tên quái trước, rồi theo thân hình; quái thú có nanh, vằn, dáng gấu thì theo dấu đó</summary>
        public static string ItemOf(MobDef d)
        {
            if (d == null) return "Tín vật";
            string n = (d.Name ?? "").ToLowerInvariant();
            foreach (var (key, item) in BY_NAME) if (n.Contains(key)) return item;
            var l = d.Look; string body = l?.Body ?? "human";
            if (body == "beast") { if (l.Tusk == true) return "Nanh heo rừng"; if (l.Bear == true) return "Mật gấu"; if (l.Stripes == true) return "Vuốt hổ"; }
            return BY_BODY[body] ?? "Tín vật giang hồ";
        }

        /// <summary>Điền chỗ trống của một câu lời thoại</summary>
        public static string Fill(string s, double n, string mob, string item, string map, string npc) =>
            (s ?? "").Replace("{n}", Js.Num(n)).Replace("{mob}", mob ?? "").Replace("{item}", item ?? "").Replace("{map}", map ?? "").Replace("{npc}", npc ?? "");
    }
}
