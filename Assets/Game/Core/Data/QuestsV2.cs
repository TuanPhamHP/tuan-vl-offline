// Nhiệm vụ của thế giới mở rộng (nhiem-vu-v2.md). Chỉ dữ liệu; KHÔNG tham chiếu Quests hay World trong phần khởi tạo.
// Hai dòng: 'arc' (chuỗi cốt truyện, nối bằng After, gom theo Arc) và 'world' (nhiệm vụ thế giới của từng thành).
// Chỉ dùng kiểu bước đang có; mọi map, quái, NPC đều khai ở WorldV2.cs hoặc World.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class QuestsV2
    {
        /* ---------- Hàm dựng bước: chép từ Quests.cs để không tham chiếu ngược ---------- */
        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Reach(string map, string obj, string near, string say = null) => new QuestStep { Kind = "reach", Map = map, Obj = obj, Near = near, Need = 1, Say = say };
        static QuestStep Look(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        static QuestStep Defend(string map, string obj, string mob, double waves, string near, string say = null) => new QuestStep { Kind = "defend", Map = map, Obj = obj, Mob = mob, Need = waves, Near = near, Say = say };
        /// <summary>Thủ lĩnh: tinh anh có tên riêng, cao hơn bãi `mob` 2 cấp, hiện ra khi tới gần bãi đó</summary>
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };

        /* ---------- Thưởng (the-gioi-v2.md mục 4) ---------- */
        /// <summary>
        /// Kinh nghiệm cần để qua cấp `l`: bản sao của World.XpNeed (không gọi World ở đây vì vòng khởi tạo tĩnh). Đổi XP_MUL hay đường cong
        /// gốc ở World.cs thì sửa cả bảng này; WorldV2Tests so hai bên.
        /// </summary>
        static double Need(double l)
        {
            double[][] mul = { new double[] { 1, 9 }, new double[] { 5, 10.5 }, new double[] { 15, 24.5 }, new double[] { 25, 19 }, new double[] { 35, 19 }, new double[] { 45, 13.5 }, new double[] { 55, 9.5 }, new double[] { 60, 8.4 } };
            Func<double, double> low = x =>
            {
                double k = mul[mul.Length - 1][1];
                for (int i = 1; i < mul.Length; i++) if (x <= mul[i][0]) { k = mul[i - 1][1] + (mul[i][1] - mul[i - 1][1]) * (x - mul[i - 1][0]) / (mul[i][0] - mul[i - 1][0]); break; }
                return Js.Round(45 + 34 * x + 7 * JsMath.Pow(x, 2.45)) * k;
            };
            Func<double, double> mobXp = x => 7 + 3.2 * x + 0.05 * x * x;
            Func<double, double> old = x => x <= 60 ? low(x) : low(60) * (mobXp(x) / mobXp(60)) * JsMath.Exp(0.024 * (Math.Min(x, 100) - 60) + 0.072 * Math.Max(0, x - 100));
            // Cấp 70 tới 99 theo server JX2 như World.XpNeed (XpJx2 chỉ là dữ liệu, không kéo World vào vòng khởi tạo)
            return Js.Round(XpJx2.Apply(l, old));
        }
        /// <summary>Phần kinh nghiệm một cấp: việc chỉ gặp người, việc thường, việc nhiều bước, khâu có boss</summary>
        const double K_TALK = 0.25, K_ARC = 0.3, K_HARD = 0.4, K_BOSS = 0.6, K_WORLD = 0.1;
        /// <summary>Chuỗi cốt truyện: `k` là phần kinh nghiệm một cấp ở cấp nhận; tiền, tinh thiết, 10 bình thuốc như chính tuyến chương 1</summary>
        static QuestDef Arc(string id, string arc, string name, string giver, double lvl, string after, double k, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "arc", Arc = arc, Name = name, Giver = giver, Lvl = lvl, After = after, Text = text, Done = done, Steps = steps, Xp = Js.Round(Need(lvl) * k), Gold = Js.Round(80 + lvl * 60), Iron = Js.Round(4 + lvl * 0.6), Pots = 10, ItemQ = itemQ };
        /// <summary>Nhiệm vụ thế giới: 10% kinh nghiệm một cấp, nửa tiền của chuỗi, 3 bình thuốc</summary>
        static QuestDef Wq(string id, string name, string giver, double lvl, string text, string done, List<QuestStep> steps) =>
            new QuestDef { Id = id, Line = "world", Name = name, Giver = giver, Lvl = lvl, Text = text, Done = done, Steps = steps, Xp = Js.Round(Need(lvl) * K_WORLD), Gold = Js.Round((80 + lvl * 60) / 2), Iron = Js.Round(2 + lvl * 0.3), Pots = 3 };

        const string LK = "Lên kinh", TD = "Ba phong thư: Thành Đô", BK = "Ba phong thư: Biện Kinh", TC = "Ba phong thư: Tuyền Châu", QT = "Quỷ thành", BA = "Khói lửa biên ải", LS = "Lương Sơn";

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            /* ---------- Lên kinh, cấp 10: từ Lạc Hà Trấn tới Biện Kinh, nhận ba phong thư ---------- */
            Arc("lk1", LK, "Thư tiến cử", "sugia", 10, null, K_TALK, "Tịch Phong không phải tên ta, đó là tên của cả một đường dây đưa tin. Thiếu hiệp cầm thư này lên Biện Kinh tìm Lục Vãn Chu ở tửu lầu, rồi mang hồi âm về cho ta.", "Hồi âm chỉ có bốn chữ: người này dùng được. Từ nay thiếu hiệp là chân chạy của Tịch Phong, việc ở kinh thành cứ hỏi Lục tiên sinh.", new List<QuestStep>
            {
                Talk("bk_vb_nam", "Thư có dấu gió à? Vào đi. Tửu lầu ở giữa ngự đạo, người kể chuyện áo xanh ngồi bàn trong cùng."),
                Talk("lucvanchu", "Nét chữ lão Tịch Phong vẫn xấu như xưa. Thư ta nhận rồi, hồi âm đây, mang về cho lão rồi quay lại gặp ta."),
            }),
            Arc("lk2", LK, "Ba phong thư", "lucvanchu", 10, "lk1", K_ARC, "Muốn cầm thư của Tịch Phong thì phải giữ được thư. Hòm thư của ta ở Hạnh Hoa Thôn vừa bị lưu manh cạy, thiếu hiệp ra đó dọn bọn chúng và xem còn lại gì.", "Lưu manh chỉ là tay sai, kẻ thuê chúng muốn đọc thư chứ không muốn tiền. Ba phong thư này phải tới tay ba người: Khấu tướng công ở kinh thành, Phạm tri phủ ở Thành Đô, Thạch đề cử ở Tuyền Châu. Đi nơi nào trước tùy thiếu hiệp.", new List<QuestStep>
            {
                Kill("hanhhoa", "luumanh", 15),
                Look("hanhhoa", "Hòm thư bị cạy", 2, "luumanh", "Khóa bị cạy bằng dao tốt, không phải dao của lưu manh. Thư bên trong vẫn còn nguyên niêm."),
            }),

            /* ---------- Ba phong thư: Thành Đô, cấp 12 đến 38 (sói và rượu thuốc, nạn dân, Giang Tân Thôn, Kiếm Các) ---------- */
            Arc("td1", TD, "Rượu xương sói", "phamtrongyem", 12, "lk2", K_ARC, "Thư ta đọc rồi. Nhưng lính gác Thục đạo đang ngã bệnh vì gió núi, việc ấy gấp hơn thư. Thiếu hiệp kiếm xương sói đất về cho Dược sư Đường Tiểu Uyển ngâm rượu thuốc.", "Lo trước cái lo của thiên hạ, vui sau cái vui của thiên hạ. Có rượu thuốc rồi, giờ mới tới chuyện trong thư: dân Giang Tân Thôn đang bỏ làng mà chạy.", new List<QuestStep>
            {
                Collect("hanhhoa", "soidat", "Xương sói đất", 10, 0.35),
                Talk("td_duocsu", "Xương còn tươi, ngâm ba ngày là dùng được. Lạ là bệnh của lính gác không giống phong hàn, giống trúng hơi độc từ thứ gì đó chôn dưới đất hơn."),
            }),
            Arc("td2", TD, "Người từ Giang Tân", "catvongon", 21, "td1", K_ARC, "Quẻ hôm nay xấu. Nạn dân ở cổng nam toàn người Giang Tân Thôn, thiếu hiệp hỏi Lão Trương rồi ra thôn xem thứ gì đuổi họ đi.", "Xác mới chôn mà đã đi được, lại đi thành hàng. Có kẻ đang gọi chúng.", new List<QuestStep>
            {
                Talk("td_nd_nam", "Đêm rằm, người chôn ngoài bãi đứng dậy đi vào làng. Ông từ giữ đền dán bùa khắp cổng, sáng ra bùa rách hết, ông từ cũng không còn."),
                Reach("giangtan", "Cổng thôn Giang Tân", "huthi", "Cổng thôn mở toang, bùa vàng rách treo lủng lẳng. Trong thôn có tiếng chân kéo lê."),
                Kill("giangtan", "huthi", 30),
            }),
            Arc("td3", TD, "Bùa rách", "catvongon", 27, "td2", K_HARD, "Bùa của ông từ không tự rách. Thiếu hiệp nhặt mấy lá bùa trên trán hành thi về đây, tiện xem cái giếng giữa làng.", "Cánh sen khô... Sổ của Tịch Phong có ghi dấu này: dư đảng Huyết Liên chạy về tây nam, nay tự xưng là Tàn Liên.", new List<QuestStep>
            {
                Kill("giangtan", "hanhthi", 30),
                Collect("giangtan", "hanhthi", "Bùa trấn thi rách", 8, 0.3),
                Look("giangtan", "Giếng làng", 3, "hanhthi", "Thành giếng có vết khắc hình cánh sen khô. Ai đó đã thả thứ gì xuống nước."),
                Talk("tinhnguyet", "Bùa bị cắt bằng móng tay người sống, cắt đúng nét trấn. Kẻ làm việc này biết đọc bùa, và hắn muốn người chết đi lại."),
            }),
            Arc("td4", TD, "Bàn siêu độ", "catvongon", 31, "td3", K_HARD, "Sư thái Tĩnh Nguyệt muốn lập đàn siêu độ ngay trong thôn. Thiếu hiệp gom tro cốt vô chủ, rồi giữ đàn cho tới khi tụng xong.", "Ông từ giữ đền tới chết, hóa hồn rồi vẫn giữ. Chìa khóa này mở từ đường, nơi cô dâu năm ấy không bao giờ bước ra.", new List<QuestStep>
            {
                Collect("giangtan", "vonghon", "Tro cốt vô chủ", 10, 0.3),
                Defend("giangtan", "Bàn siêu độ", "vonghon", 3, "vonghon", "Tiếng tụng dứt, vong hồn tan dần như sương gặp nắng."),
                Boss("giangtan", "vonghon", "Vong hồn ông từ", "Hồn ông từ tan đi, để lại chiếc chìa khóa đền còn ấm."),
            }),
            Arc("td5", TD, "Cô dâu không về", "catvongon", 37, "td4", K_BOSS, "Mọi âm hồn trong thôn đều quay mặt về từ đường. Thứ ở trong đó chết oan đã lâu, nay có kẻ đánh thức. Thiếu hiệp cho nàng yên nghỉ.", "Huyết liên thạch... Bọn Tàn Liên lấy cả một thôn làm chỗ thử thuật gọi xác. Phạm tri phủ cần biết chuyện này, và ngài đang có việc ở Thục đạo.", new List<QuestStep>
            {
                Reach("giangtan", "Từ đường họ Giang", "boss", "Trong từ đường treo đầy lụa đỏ đã mục. Có tiếng khóc rất khẽ."),
                Kill("giangtan", "quytannuong", 1),
                Look("giangtan", "Kiệu hoa mục", 1, "boss", "Dưới đệm kiệu giấu một mảnh huyết liên thạch nứt, vẫn còn rỉ ánh đỏ."),
            }, 2),
            Arc("td6", TD, "Cuồng kiếm trên Thục đạo", "phamtrongyem", 38, "td5", K_HARD, "Đao khách nón tre chặn Thục đạo, xe lương không lên ải được. Cầm đầu là kiếm khách Lệ Thu Hàn, xưa nay không nhận tiền của ai. Thiếu hiệp hỏi xem lần này hắn nhận của ai.", "Kẻ giữ cầu không phải giang hồ Trung Nguyên. Chuyện này dính tới phong thư của Khấu tướng công, thiếu hiệp nên về kinh một chuyến.", new List<QuestStep>
            {
                Kill("kiemcac", "nontre", 30),
                Kill("kiemcac", "kiemcuong", 25),
                Boss("kiemcac", "kiemcuong", "Cuồng kiếm Lệ Thu Hàn", "Lệ Thu Hàn buông kiếm: \"Ta không nhận tiền. Chúng giữ sư muội ta ở cây cầu cuối đạo.\""),
            }, 3),

            /* ---------- Ba phong thư: Biện Kinh, cấp 10 đến 48 (lưu manh, ông lang và mật sứ, Kiếm Môn Quan, thẻ bài Thiết Diêu) ---------- */
            Arc("bk1", BK, "Lưu manh có chủ", "khauchuan", 10, "lk2", K_ARC, "Thư nói có kẻ lạ đang mua chuộc lưu manh quanh kinh thành. Xa Thái Quân đã cho người dò trước, thiếu hiệp sang hỏi rồi ra Hạnh Hoa Thôn lấy lời khai.", "Năm tờ khai cùng nhắc một người áo lông, nói giọng bắc, trả tiền để chúng canh một cối xay bỏ hoang. Canh cho ai thì chúng không biết.", new List<QuestStep>
            {
                Talk("xathaiquan", "Côn đồ Hạnh Hoa Thôn dạo này tiêu bạc nén, loại bạc đúc ở phương bắc. Bắt vài đứa điểm chỉ vào tờ khai cho ta."),
                Kill("hanhhoa", "condo", 20),
                Collect("hanhhoa", "condo", "Tờ khai điểm chỉ", 5, 0.35),
            }),
            Arc("bk2", BK, "Ông lang mất tích", "tanghanhnhi", 16, "bk1", K_BOSS, "Ông nội cháu là Tang lão lang trung, vào Hạnh Hoa Thôn hái thuốc rồi không về. Ông luôn mang túi hương dẫn lộ, chỉ cần có trứng bọ giáp là cháu chế được hương dò theo.", "Ông cháu về rồi! Ông bảo kẻ áo lông bắt ông chế thuốc trị vết thương do băng, và trong người hắn có một phong thư niêm bằng cánh sen khô.", new List<QuestStep>
            {
                Collect("hanhhoa", "bogiap", "Trứng bọ giáp", 8, 0.35),
                Look("hanhhoa", "Vệt hương dẫn lộ", 3, "boss", "Vệt hương dẫn tới một cối xay bỏ hoang. Trong đó có người ho, và có người nói giọng bắc."),
                Kill("hanhhoa", "hannha", 1),
            }, 2),
            Arc("bk3", BK, "Thư niêm sen khô", "khauchuan", 20, "bk2", K_TALK, "Mật sứ nước Liêu mang thư của dư đảng Huyết Liên, chuyện này không còn là việc của một kinh thành. Thiếu hiệp báo cho người của Tịch Phong ở cả ba thành, càng nhanh càng tốt.", "Ba thành đã biết. Trong thư có nhắc một cửa ải phía tây. Khi nào đủ sức, thiếu hiệp tới Kiếm Môn Quan giúp ta.", new List<QuestStep>
            {
                Talk("lucvanchu", "Sen khô là dấu của Tàn Liên. Chúng bán mấy trang sổ bị xé của Tần Uyên cho kẻ trả giá cao nhất, và kẻ đó ở ngoài ải."),
                Talk("catvongon", "Quẻ đã ứng. Đất Thục sẽ để mắt tới Kiếm Môn Quan."),
                Talk("lamthatnuong", "Tin tới bến rồi. Thuyền nào chở linh thạch đỏ, Tuyền Châu sẽ giữ lại."),
            }),
            Arc("bk4", BK, "Ải có nội gian", "khauchuan", 42, "bk3", K_ARC, "Kiếm Môn Quan báo về vẫn bình yên, mà xe lương gửi lên thì không thấy quay lại. Thiếu hiệp tới ải xem lính giữ thành là ai.", "Thiết Diêu Ty của Tây Hạ. Chúng lấy ải từ bên trong, không tốn một mũi tên.", new List<QuestStep>
            {
                Kill("kiemmon", "daothue", 30),
                Collect("kiemmon", "linhgia", "Bản vẽ bố phòng", 8, 0.3),
                Talk("manhthietquan", "Số hiệu trên mấy tấm giáp này là của anh em ta chết trận năm ngoái. Kẻ đang mặc chúng không phải lính Tống."),
            }),
            Arc("bk5", BK, "Ba thủ lĩnh", "khauchuan", 47, "bk4", K_HARD, "Lính giả nghe lệnh ba thủ lĩnh. Hạ cả ba thì ải rối, quân ta mới có cửa lấy lại.", "Mật thư hẹn giao hàng ở cây cầu treo cuối Kiếm Các. Hàng là mấy trang sổ của Tần Uyên.", new List<QuestStep>
            {
                Boss("kiemmon", "linhgia", "Bách phu trưởng áo Tống"),
                Boss("kiemmon", "tusi", "Thủ lĩnh tử sĩ"),
                Boss("kiemmon", "hoangmac", "Thủ lĩnh đao khách hoang mạc", "Trong ngực áo hắn có mật thư viết chữ Tây Hạ, đóng dấu chim ưng sắt."),
                Look("kiemmon", "Hòm lệnh tiễn", 2, "hoangmac"),
            }),
            Arc("bk6", BK, "Cầu treo cuối đạo", "khauchuan", 48, "bk5", K_BOSS, "Thẻ bài Thiết Diêu là thứ duy nhất khiến kẻ giữ cầu chịu ló mặt. Thiếu hiệp gom đủ thẻ ở Kiếm Các rồi tới cầu treo.", "Ba trang đã về tay ta, nhưng sổ bị xé nhiều hơn ba trang. Tây Hạ muốn Lõi, Liêu cũng muốn, còn kẻ bán thì vẫn ở tây nam. Thiếu hiệp nghỉ đi, việc này còn dài.", new List<QuestStep>
            {
                Collect("kiemcac", "dieutham", "Thẻ bài Thiết Diêu", 10, 0.3),
                Reach("kiemcac", "Cầu treo cuối đạo", "boss", "Xích sắt căng ngang cầu. Một bóng người đứng giữa cầu, không quay lại."),
                Kill("kiemcac", "doankieu", 1),
                Look("kiemcac", "Ống đồng niêm sáp", 1, "boss", "Trong ống là ba trang sổ chép tay, nét chữ của Tần Uyên, vẽ cách đúc một viên Lõi từ chân khí người sống."),
            }, 3),

            /* ---------- Ba phong thư: Tuyền Châu, cấp 19 đến 59 (ngọc bị trộm, thảo khấu, cáo Long Tuyền, kho báu Vũ Di, hải khấu) ---------- */
            Arc("tc1", TC, "Ngọc vỡ", "thachvonghai", 19, "lk2", K_ARC, "Thư đến đúng lúc. Kho Thị bạc ty mất một rương ngọc cống, bọn trộm chạy về Long Tuyền Thôn, vừa chạy vừa đập ngọc ra bán lẻ.", "Ngọc là chuyện nhỏ. Sắt tốt chảy ra biển cho hải khấu rèn đao mới là chuyện lớn.", new List<QuestStep>
            {
                Collect("longtuyen", "tromngoc", "Mảnh ngọc vỡ", 12, 0.35),
                Boss("longtuyen", "tromngoc", "Tay buôn ngọc Kim Bất Hoán", "Kim Bất Hoán ôm khư khư cuốn sổ, tới lúc ngã vẫn không buông."),
                Look("longtuyen", "Sổ sách buôn lậu", 1, "tromngoc", "Sổ ghi ngọc đổi lấy sắt Long Tuyền, sắt lại chở ra biển. Người nhận ký bằng hình con sóng đen."),
            }),
            Arc("tc2", TC, "Thử gió", "lamthatnuong", 20, "tc1", K_ARC, "Lục tiên sinh tin ngươi, ta thì chưa. Cáo lửa ở Long Tuyền nhanh hơn người thường, hạ được hai chục con và con đầu đàn rồi hãy nói chuyện.", "Được. Thẻ gió này là của ngươi, từ nay thuyền của Tịch Phong ở bến nào cũng chở ngươi.", new List<QuestStep>
            {
                Kill("longtuyen", "caolua", 20),
                Boss("longtuyen", "caolua", "Cáo già đuôi cháy"),
            }),
            Arc("tc3", TC, "Lò kiếm bị chiếm", "thachvonghai", 24, "tc2", K_BOSS, "Thảo khấu chiếm lò kiếm Long Tuyền, bắt thợ rèn ngày đêm. Thiếu hiệp giữ lấy kho sắt rồi hạ kẻ cầm đầu, hắn có cánh tay bọc sắt.", "Cánh tay sắt của hắn khắc linh mạch kiểu Đông Doanh. Có người ngoài biển trả công cho hắn bằng nghề chứ không bằng bạc.", new List<QuestStep>
            {
                Kill("longtuyen", "thaokhau", 30),
                Defend("longtuyen", "Kho sắt", "thaokhau", 3, "thaokhau", "Thảo khấu rút chạy, thợ rèn trong lò đã được cởi trói."),
                Kill("longtuyen", "khauvuong", 1),
            }, 2),
            Arc("tc4", TC, "Nửa tấm bản đồ", "lamthatnuong", 35, "tc3", K_ARC, "Kim Bất Hoán khai trước khi chết: tiền bán sắt chôn ở Vũ Di Sơn, bản đồ xé đôi, một nửa do thủy khấu Vân Mộng Trạch giữ. Vào đầm lấy về, coi chừng bọ cạp.", "Ghép lại rồi: gốc tùng ba ngọn, bên suối khúc thứ tư. Tàn Liên cần tiền, ta cần biết chúng định mua gì.", new List<QuestStep>
            {
                Kill("vanmong", "bocapdam", 25),
                Collect("vanmong", "thuykhau", "Mảnh bản đồ ướt", 6, 0.25),
                Look("vanmong", "Thuyền nan mắc cạn", 2, "liendao", "Trên thuyền có áo đỏ thêu sen khô. Tàn Liên cũng đang tìm tấm bản đồ này."),
            }),
            Arc("tc5", TC, "Kho báu Vũ Di", "lamthatnuong", 42, "tc4", K_HARD, "Phải đào trước bọn đào trộm. Tới gốc tùng ba ngọn ở Vũ Di Sơn, tìm chỗ đất mới lấp, và giữ lấy cái rương cho tới khi thuyền ta tới.", "Bạc thì chia cho thợ rèn Long Tuyền. Phần của người tìm ra kho báu ta để riêng ở đây. Còn tấm hải đồ này chỉ một bãi ở Đông Hải.", new List<QuestStep>
            {
                Reach("vudi", "Gốc tùng ba ngọn", "trommo"),
                Look("vudi", "Hố đất mới lấp", 3, "trommo", "Xẻng chạm vào nắp rương đá. Có tiếng chân người đang lên núi."),
                Defend("vudi", "Rương đá", "trommo", 3, "trommo", "Bọn đào trộm bỏ chạy. Rương mở ra: bạc nén và một tấm hải đồ vẽ tay."),
            }, 3),
            Arc("tc6", TC, "Sóng đen", "vientranhai", 59, "tc5", K_HARD, "Hải khấu bắt vợ ta trên chuyến tiêu ra đảo, đòi đổi lấy tấm hải đồ. Ta không đổi, ta nhờ thiếu hiệp: tìm bãi giam người ở Đông Hải, mở lồng, giữ bến cho thuyền con rời bãi.", "Vợ ta về rồi, tiêu cục Trấn Hải nợ thiếu hiệp một mạng. Cờ sóng đen là của Hắc Triều Thuyền Chủ. Hắn còn ngoài khơi, nhưng từ nay hắn biết bờ này có người giữ.", new List<QuestStep>
            {
                Kill("donghai", "thuytac", 40),
                Look("donghai", "Lồng tre trên bãi", 3, "thuytac", "Lồng mở, người bị giam dìu nhau ra thuyền con."),
                Defend("donghai", "Bến thuyền con", "thuytac", 4, "thuytac", "Thuyền con đã ra khỏi tầm tên."),
                Boss("donghai", "langkhach", "Lãng khách một tay", "Hắn chết đứng, tay còn lại nắm lá cờ sóng đen."),
            }, 3),

            /* ---------- Quỷ thành, cấp 27 đến 66: gom ba vật trấn của ba nhà, đi quanh Phong Đô, hạ Quỷ Soái ---------- */
            Arc("qt1", QT, "Lời người chạy nạn", "td_nd_nam", 27, null, K_ARC, "Lão chạy được, bà con thì không. Nghe nói bùa trấn thi dán lên trán thì xác nằm yên, thiếu hiệp lấy giúp ít lá cũ trên mình hành thi, lão mang lên chùa xin sư thái chép lại.", "Sư thái nói đóng được cửa quỷ thành thì làng lão mới yên. Lão già rồi, đành trông vào thiếu hiệp.", new List<QuestStep>
            {
                Collect("giangtan", "hanhthi", "Trấn Thi Phù cũ", 10, 0.3),
                Talk("tinhnguyet", "Bùa này chép lại được, nhưng chỉ giữ được xác. Gốc của chuyện nằm ở Phong Đô: cửa quỷ thành đang hé, âm khí tràn xuống theo dòng sông."),
            }),
            Arc("qt2", QT, "Tịnh Liên Đan", "tinhnguyet", 37, "qt1", K_ARC, "Muốn vào Phong Đô phải có ba vật trấn của ba nhà. Vật thứ nhất là Tịnh Liên Đan của Nga Mi, luyện bằng hồn hỏa của âm hồn đã được siêu độ.", "Đan thành rồi. Ngậm nó thì âm khí không vào được phổi. Hai vật còn lại phải xin người ngoài: tràng hạt của Thiếu Lâm và lá phù của Võ Đang.", new List<QuestStep>
            {
                Collect("giangtan", "amhon", "Đốm hồn hỏa", 10, 0.3),
                Look("giangtan", "Mộ phần vô chủ", 4, "amhon", "Thắp xong bốn nén hương, mấy đốm lửa xanh quanh mộ lặng dần."),
            }),
            Arc("qt3", QT, "Tràng hạt và lá phù", "tinhnguyet", 45, "qt2", K_HARD, "Hòa thượng Giới Sân đang ở miếu Biện Kinh, Đạo trưởng Thanh Hư ở miếu Tuyền Châu. Hai người ấy không cho không thứ gì, thiếu hiệp chịu khó.", "Đan, châu, phù đã đủ. Ba nhà cãi nhau ba trăm năm, hóa ra vẫn ngồi chung được một mâm khi quỷ gõ cửa.", new List<QuestStep>
            {
                Talk("gioisan", "Bồ Đề Niệm Châu ta cho mượn. Đổi lại, thí chủ lên Nhị Long Sơn dẹp bớt sói đói, người chết ở đó chưa ai dám lên nhặt xác."),
                Kill("nhilong", "soidoi", 30),
                Talk("thanhhu", "Thái Ất Trấn Phù phải vẽ bằng chu sa núi Vũ Di, mà chu sa thì bọn đào trộm vét sạch rồi. Lấy lại được bao nhiêu thì vẽ bấy nhiêu."),
                Collect("vudi", "trommo", "Chu sa núi", 8, 0.3),
                Talk("thanhhu", "Đủ chu sa rồi. Lá phù này trấn được một cổng thành, nhớ đừng để ướt."),
            }),
            Arc("qt4", QT, "Hai vòng quanh thành quỷ", "tinhnguyet", 58, "qt3", K_HARD, "Thiếu hiệp mang ba vật trấn đi quanh Phong Đô hai vòng, thắp lại đèn trấn ở bốn góc thành. Vòng đầu quỷ còn ngủ, vòng sau thì không.", "Một nửa là chưa đủ. Có thứ đang chống cửa từ bên trong, nó mặc giáp và không có mặt.", new List<QuestStep>
            {
                Reach("phongdo", "Cổng Quỷ Môn", "xichquy", "Cổng không có cánh, chỉ có hai hàng đèn xanh. Tràng hạt trong tay nóng lên."),
                Look("phongdo", "Đèn trấn vòng một", 4, "quysai"),
                Look("phongdo", "Đèn trấn vòng hai", 4, "lamtrao", "Bốn ngọn đèn cùng đổi sang màu vàng. Cả thành quỷ rú lên."),
                Defend("phongdo", "Đàn trấn giữa chợ quỷ", "quysai", 4, "quysai", "Quỷ sai tan vào khói hương. Cửa quỷ thành khép lại một nửa."),
            }),
            Arc("qt5", QT, "Quỷ Soái", "tinhnguyet", 66, "qt4", K_BOSS, "Quỷ Soái Vô Diện là tướng giữ thành từ thời chưa có nhà Tống. Hắn không tự dậy, có kẻ dựng hắn dậy. Hạ phó tướng trước, rồi tới hắn.", "Cửa đã đóng. Nhưng thẻ sen khô nói còn một kẻ ở Thanh Thành Sơn, sâu hơn chỗ chúng ta với tới được lúc này. Bần ni sẽ giữ ba vật trấn, chờ thiếu hiệp.", new List<QuestStep>
            {
                Boss("phongdo", "acquy", "Phó tướng sừng gãy"),
                Kill("phongdo", "quysoai", 1),
                Look("phongdo", "Ấn trấn dưới ngai", 1, "boss", "Dưới ngai có một tấm thẻ khắc sen khô và dòng chữ: \"Thiên Sư Động, tầng dưới, lão tổ đang chờ.\""),
            }, 3),

            /* ---------- Khói lửa biên ải, cấp 42 đến 62: thấy cả hai bên ải trước khi trống trận nổi ---------- */
            Arc("ba1", BA, "Rượu tiễn quân", "bk_tieunhi", 42, null, K_ARC, "Khách quan nghe chưa? Thị lang Binh bộ đang tìm người ra ải mà không ai dám nhận. Ngài mê da hổ vàng Nhị Long Sơn, có quà ra mắt thì dễ nói chuyện.", "Thị lang nhận lời rồi hả? Vậy bữa rượu tiễn này tiểu nhân mời. Ra ải nhớ mặc ấm.", new List<QuestStep>
            {
                Collect("nhilong", "hovang", "Da hổ vàng", 5, 0.25),
                Talk("thilang", "Da đẹp. Nhưng ta cần người hơn cần da: Nhạn Môn Quan ba tháng nay gửi về toàn tin vui, mà lính đào ngũ thì ngày một đông."),
            }),
            Arc("ba2", BA, "Thẻ gỗ doanh trại", "thilang", 44, "ba1", K_ARC, "Mỗi lính Tống đeo một thẻ gỗ ghi doanh trại. Thiếu hiệp ra Nhạn Môn Quan thu thẻ của lính đào ngũ về, ta muốn biết doanh nào đang rã.", "Toàn thẻ của doanh tiền quân, doanh của Dương lão tướng. Lính của Dương Nghiệp không bỏ chạy vì sợ, họ bỏ đi vì đói. Lương bị cắt từ kinh thành.", new List<QuestStep>
            {
                Reach("nhanmon", "Cổng quân doanh", "daongu", "Cổng doanh trại bỏ ngỏ, bếp nguội, cờ Tống rách một nửa."),
                Collect("nhanmon", "daongu", "Thẻ gỗ doanh trại", 10, 0.3),
                Kill("nhanmon", "lieucung", 30),
            }),
            Arc("ba3", BA, "Áo của hai bên", "xathaiquan", 48, "ba2", K_HARD, "Lão thân có đứa con ở lại bên kia ải năm xưa, sống chết không rõ. Muốn qua đồng cỏ phải có thẻ thông quan của Liêu và áo lính của ta. Thiếu hiệp lấy cả hai.", "Thư nhà của giặc cũng là thư nhà. Thiếu hiệp giữ lấy, sang bên kia có khi gặp người nhận.", new List<QuestStep>
            {
                Collect("nhanmon", "lieudao", "Thẻ thông quan bằng xương", 8, 0.25),
                Collect("nhanmon", "daongu", "Quân phục Tống", 8, 0.3),
                Boss("nhanmon", "lieuthuong", "Bách phu trưởng Liêu", "Trong túi hắn có lá thư nhà viết dở, hỏi con trai đã biết cưỡi ngựa chưa."),
            }),
            Arc("ba4", BA, "Bên kia đồng cỏ", "hobatquy", 57, "ba3", K_ARC, "Ta buôn ngựa hai mươi năm, bên nào cũng có người quen. Mã tặc đang cướp cả trại Liêu lẫn đoàn buôn Tống, thiếu hiệp dẹp chúng rồi ta chỉ đường tới bãi chợ ngựa.", "Thấy chưa? Bên này cỏ cũng có người già, trẻ nhỏ. Đánh nhau thì khổ như nhau cả.", new List<QuestStep>
            {
                Kill("thaonguyen", "matac", 40),
                Reach("thaonguyen", "Bãi chợ ngựa", "matac"),
                Look("thaonguyen", "Lều bỏ lại", 3, "soithao", "Trong lều còn nồi sữa chưa nguội và đồ chơi trẻ con. Dân du mục cũng đang chạy trước khi trống trận nổi."),
            }),
            Arc("ba5", BA, "Trước giờ nổi trống", "hobatquy", 62, "ba4", K_HARD, "Sứ giả trướng vàng đang đi dọc đồng cỏ gom quân. Trên người hắn có thư của một người Hán làm phò mã bên ấy. Thiếu hiệp lấy thư, đưa cho Xa Thái Quân.", "Thư tới tay rồi thì ta xong việc. Trận này sớm muộn cũng nổ. Lúc ấy thiếu hiệp đứng bên nào, ta vẫn bán ngựa cho thiếu hiệp.", new List<QuestStep>
            {
                Boss("thaonguyen", "vosidumuc", "Sứ giả trướng vàng"),
                Look("thaonguyen", "Bọc thư da dê", 1, "vosidumuc", "Thư viết chữ Hán, nét bút cứng như mũi thương, ký một chữ Mộc."),
                Talk("xathaiquan", "Nét chữ này... Tứ lang nhà ta viết chữ Mộc đúng như thế. Nó còn sống, và nó xin hai bên đừng đánh. Khi trống nổi, mỗi người phải chọn chỗ đứng, lão thân không chọn thay thiếu hiệp được."),
            }, 3),

            /* ---------- Lương Sơn, cấp 35 đến 46: bọn giả danh hảo hán và kẻ thuê chúng ---------- */
            Arc("ls1", LS, "Cờ giả", "chuquy", 35, null, K_ARC, "Quán ta nhỏ nhưng tin thì lớn. Có bọn lâu la cắm cờ \"Thế thiên hành đạo\" đi cướp dân nghèo quanh bến nước. Tống đại ca nhờ người ngoài dẹp giúp, kẻo oan cho cả trại.", "Vải cờ là vải quan cấp, thêu vội. Lương Sơn không thêu cờ bằng chỉ của kho triều đình.", new List<QuestStep>
            {
                Kill("luongson", "laula", 30),
                Collect("luongson", "laula", "Cờ hiệu giả", 8, 0.3),
            }),
            Arc("ls2", LS, "Đầu lĩnh trong miếu", "chuquy", 41, "ls1", K_HARD, "Bọn giả danh tụ ở một miếu hoang ven bạc, cứ lúc quan binh đổi gác là đầu lĩnh ra chia của. Thiếu hiệp tới đó mà chờ.", "Cướp mà phải nộp một nửa cho mật thám. Vậy là có người trong đám quan binh nuôi bọn này.", new List<QuestStep>
            {
                Reach("luongson", "Miếu hoang ven bạc", "laula"),
                Defend("luongson", "Miếu hoang", "laula", 3, "laula"),
                Boss("luongson", "laula", "Đầu lĩnh mạo danh", "Hắn khai: mỗi vụ cướp xong đều có mật thám tới nhận một nửa."),
            }),
            Arc("ls3", LS, "Kẻ thuê cờ", "chuquy", 46, "ls2", K_BOSS, "Thiếu hiệp lấy thư trên người mật thám, rồi hạ tên Giả Toàn Phong đang cầm đầu bọn mạo danh. Hắn vác đôi búa mà đi còn không vững.", "Thư ghi rõ: Đô giám vây trại thuê người giả làm Lương Sơn để xin thêm quân, thêm lương. Tống đại ca gửi lời tạ và một câu: ngày nào thiếu hiệp cần thuyền qua bến nước, cứ gõ ba tiếng ở quán này.", new List<QuestStep>
            {
                Collect("luongson", "mattham", "Thư tay của Đô giám", 6, 0.25),
                Kill("luongson", "giatoanphong", 1),
            }, 2),

            /* ---------- Nhiệm vụ thế giới: Biện Kinh ---------- */
            Wq("w_bk1", "Dán cáo thị", "thoivanbut", 10, "Phủ doãn có cáo thị mới về việc cấm mua bán linh thạch đỏ. Thiếu hiệp báo cho vệ binh bốn cổng dán lên, ta còn một chồng công văn chưa đọc.", "Bốn cổng đã dán. Việc nhỏ mà chạy đủ một vòng kinh thành, coi như thiếu hiệp biết đường rồi đó.", new List<QuestStep>
            {
                Talk("bk_vb_bac", "Cấm linh thạch đỏ à? Cổng bắc tuần trước vừa bắt được một xe, chủ xe nói giọng lạ lắm."),
                Talk("bk_vb_dong", "Dán ngay. Dân đi Nhạn Môn Quan qua cổng này, ai cũng nên đọc."),
                Talk("bk_vb_nam", "Được. Mà thiếu hiệp rảnh thì giúp ta chuyện côn đồ ngoài Hạnh Hoa Thôn."),
                Talk("bk_vb_tay", "Cổng tây vắng, dán cho chim đọc vậy."),
            }),
            Wq("w_bk2", "Giày thêu", "bk_vb_nam", 10, "Côn đồ Hạnh Hoa Thôn chặn đường cướp cả giày thêu của các cô đi lễ. Thiếu hiệp lấy lại giúp ta mười đôi, khổ chủ đang đứng chân đất ngoài cổng kia.", "Đủ mười đôi. Ta làm lính gác mười năm, chưa bao giờ phải đi phát giày.", new List<QuestStep>
            {
                Collect("hanhhoa", "condo", "Giày thêu", 10, 0.4),
            }),
            Wq("w_bk3", "Đuôi hổ cho Thái y viện", "thoivanbut", 42, "Thái y viện cần đuôi hổ làm thuốc trị phong thấp cho lính ải. Hổ vàng Nhị Long Sơn đang nhiều, thiếu hiệp đi một chuyến.", "Đủ rồi. Lạ là thợ săn lậu trên núi không bán đuôi, chỉ bán da, mà khách mua lại trả bằng linh thạch đỏ.", new List<QuestStep>
            {
                Collect("nhilong", "hovang", "Đuôi hổ", 10, 0.3),
            }),
            Wq("w_bk4", "Ngựa hay sói", "hobatquy", 55, "Đàn ngựa ta gửi ở Đại Thảo Nguyên bị sói xé mất mấy con. Thiếu hiệp dẹp bầy sói giúp ta, tiện nhặt lại mấy cái hàm thiếc.", "Ngựa còn thì chợ còn. Chợ còn thì hai bên ải còn có chuyện để nói với nhau ngoài chuyện đánh.", new List<QuestStep>
            {
                Kill("thaonguyen", "soithao", 40),
                Collect("thaonguyen", "soithao", "Hàm thiếc ngựa", 8, 0.3),
            }),

            /* ---------- Nhiệm vụ thế giới: Thành Đô ---------- */
            Wq("w_td1", "Phát chẩn", "phucvien", 12, "Ta mở kho phát cháo ba ngày. Thiếu hiệp báo giúp cho bà con chạy nạn ở bốn cổng, kẻo người ở xa không hay.", "Tốt. Làm việc thiện cũng phải có người chạy việc, không thì thiện cũng nguội như cháo.", new List<QuestStep>
            {
                Talk("td_nd_bac", "Có cháo thật sao? Mấy đứa nhỏ nhịn từ hôm qua rồi."),
                Talk("td_nd_dong", "Ta còn đi được, để ta cõng mấy cụ già tới."),
                Talk("td_nd_nam", "Viên ngoại tốt bụng. Giá mà có ai tốt bụng với cả cái làng của lão."),
                Talk("td_nd_tay", "Bà đi chậm, thiếu hiệp nói họ để phần cho bà một bát."),
            }),
            Wq("w_td2", "Quán vắng", "td_tieunhi", 22, "Từ ngày Giang Tân Thôn có ma, khách buôn đường sông không ai dám ghé. Chủ quán bảo có móng hủ thi treo trước cửa thì tà không vào, thiếu hiệp kiếm giúp.", "Treo lên rồi. Khách thì chưa thấy, nhưng ruồi bay hết, cũng coi như có ích.", new List<QuestStep>
            {
                Collect("giangtan", "huthi", "Móng hủ thi", 10, 0.35),
            }),
            Wq("w_td3", "Đao mẻ nấu lại", "manhthietquan", 37, "Ải thiếu sắt rèn mũi tên. Đao khách nón tre trên Thục đạo dùng đại đao thép tốt, thiếu hiệp thu về cho ta mười lưỡi, mẻ cũng được.", "Thép này nấu lại được ba trăm mũi tên. Ải Kiếm Môn ghi công thiếu hiệp.", new List<QuestStep>
            {
                Collect("kiemcac", "nontre", "Lưỡi đại đao mẻ", 10, 0.3),
            }),
            Wq("w_td4", "Tơ nhện Thanh Thành", "phucvien", 52, "Thợ gấm Thục nói tơ nhện rừng Thanh Thành dệt chung với tơ tằm thì dao chém không đứt. Ta muốn thử một tấm, nhưng núi ấy giờ đầy tà kiếm khách.", "Tấm gấm đầu tiên ta biếu Phạm tri phủ. Tấm thứ hai, nếu dệt nổi, là của thiếu hiệp.", new List<QuestStep>
            {
                Kill("thanhthanh", "kiemta", 40),
                Collect("thanhthanh", "nhenrung", "Tơ nhện rừng", 10, 0.3),
            }),

            /* ---------- Nhiệm vụ thế giới: Tuyền Châu ---------- */
            Wq("w_tc1", "Sắt Long Tuyền", "kimtoanban", 22, "Sổ kho thiếu mười thỏi sắt Long Tuyền, mà thảo khấu ngoài thôn thì thừa. Thiếu hiệp cân lại sổ giúp ta.", "Khớp sổ. Trên đời không gì đẹp bằng một trang sổ khớp.", new List<QuestStep>
            {
                Collect("longtuyen", "thaokhau", "Thỏi sắt Long Tuyền", 10, 0.35),
            }),
            Wq("w_tc2", "Canh rắn", "haitau", 33, "Khách thuyền mê canh rắn nước của ta, mà người bắt rắn ở Vân Mộng Trạch bỏ nghề cả rồi. Thiếu hiệp bắt giúp ta một mớ, thịt phải tươi.", "Tươi đấy. Ngồi xuống, bát đầu tiên không lấy tiền, bát thứ hai lấy gấp đôi.", new List<QuestStep>
            {
                Collect("vanmong", "rannuoc", "Thịt rắn nước", 10, 0.35),
            }),
            Wq("w_tc3", "Lông cáo bạc", "kimtoanban", 41, "Thuyền buôn Đại Thực đặt mười bộ lông cáo bạc Vũ Di Sơn, trả trước bằng hồ tiêu. Kho đã nhận tiêu, giờ thiếu lông.", "Đủ mười bộ. Hồ tiêu đã vào sổ, lông cáo ra sổ, còn thiếu hiệp thì vào sổ ơn.", new List<QuestStep>
            {
                Collect("vudi", "nganho", "Lông cáo bạc", 10, 0.25),
            }),
            Wq("w_tc4", "Mai cua xanh", "haitau", 52, "Cua đá bãi triều Đông Hải to bằng cái nong, mai nấu cao trị được chứng say sóng. Lính thủy của Thạch đề cử đang cần cao, còn ta thì cần tiền của lính thủy.", "Cao nấu xong đen như mực. Lính thủy uống vào hết say sóng, chỉ còn say vì mùi.", new List<QuestStep>
            {
                Kill("donghai", "cuada", 40),
                Collect("donghai", "cuada", "Mai cua xanh", 10, 0.3),
            }),
        };
    }
}
