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
                Kill = "Phương trượng dặn: ác nghiệp không dứt thì chuông chùa khó yên. {mob} đang quấy {map}, ngươi xuống núi hàng phục {n} tên.",
                Collect = "Tàng Kinh Các cần vật chứng để ghi sổ công đức. Mang về {n} {item} lấy từ {mob} ở {map}.",
                Talk = "Có phong thư của Giới Luật Viện gửi {npc} ở {map}. Thư niêm sáp linh quang, đừng mở dọc đường.",
                Done = "A di đà Phật. Việc đã tròn, sổ công đức ghi thêm một dòng.",
            },
            ["vodang"] = new SectLines
            {
                Kill = "Chân nhân nói: thuận thế mà làm. Thế ở {map} đang nghiêng vì {mob}, ngươi tới đó dẹp {n} tên cho cân lại.",
                Collect = "Lò đan của Tử Tiêu Cung đang thiếu vị dẫn. Lấy {n} {item} từ {mob} ở {map} mang về.",
                Talk = "Thư của chưởng môn gửi {npc} ở {map}. Đi nhẹ, nói ít, đưa tận tay.",
                Done = "Việc xong mà tâm không động, khá lắm. Sư môn ghi công cho ngươi.",
            },
            ["ngami"] = new SectLines
            {
                Kill = "Sư thái có lệnh: dân quanh {map} kêu khổ vì {mob}. Kiếm Nga Mi không ra khỏi vỏ thì thôi, đã ra thì hạ đủ {n} tên.",
                Collect = "Dược phòng trên Kim Đỉnh cần {n} {item}. {mob} ở {map} có thứ đó, ngươi đi lấy về.",
                Talk = "Thư tay của sư thái gửi {npc} ở {map}. Giữ cho khô, mực pha linh thạch gặp nước là nhòe.",
                Done = "Làm gọn, không ồn ào. Sư thái sẽ biết tên ngươi.",
            },
            ["duongmon"] = new SectLines
            {
                Kill = "Đường gia bảo ra giá rồi: {n} đầu {mob} ở {map}. Ám khí bắn đi là phải có tiếng báo về.",
                Collect = "Xưởng cơ quan cần vật liệu thử trận. Mang về {n} {item}, lấy từ {mob} ở {map}, đừng làm trầy.",
                Talk = "Bản vẽ cơ quan gửi {npc} ở {map}. Ống thư có khóa, bẻ sai nấc là cháy, cứ đưa nguyên ống.",
                Done = "Đủ số, đúng hẹn. Đường Môn không thiếu công ai một phân.",
            },
            ["ngudoc"] = new SectLines
            {
                Kill = "Giáo chủ muốn thử cổ mới. {mob} ở {map} hợp làm mồi, ngươi hạ {n} tên rồi về kể lại chúng ngã ra sao.",
                Collect = "Vạc luyện độc đang đói. Kiếm {n} {item} từ {mob} ở {map}, tươi thì tốt hơn.",
                Talk = "Lọ thuốc giải gửi {npc} ở {map}. Đừng ngửi, đừng lắc, đưa xong thì rửa tay.",
                Done = "Vạc sôi rồi đấy. Công của ngươi, giáo chủ nhớ.",
            },
        };
        /// <summary>Lời chung cho phái chưa có lời riêng (phái mở sau này)</summary>
        public static readonly SectLines COMMON = new SectLines
        {
            Kill = "Sư môn có lệnh: {mob} đang quấy {map}, ngươi tới đó hạ {n} tên.",
            Collect = "Sư môn cần {n} {item}, lấy từ {mob} ở {map}.",
            Talk = "Có phong thư của sư môn gửi {npc} ở {map}, ngươi mang tới tận tay.",
            Done = "Việc đã xong, sư môn ghi công cho ngươi.",
        };
        public static SectLines LinesOf(string sect) => (sect != null ? LINES[sect] : null) ?? COMMON;

        // Phái sinh từ JX2 (SkillsJx2.SECTS) chưa có lời riêng: dùng lời chung
        static SectTasks() { foreach (var sd in SkillsJx2.SECTS) if (LINES[sd.Id] == null) LINES[sd.Id] = COMMON; }

        /// <summary>Lời người nhận thư đáp lại</summary>
        public const string TALK_REPLY = "Thư của quý phái, ta nhận rồi. Về thưa lại rằng mọi việc vẫn như đã hẹn.";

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
