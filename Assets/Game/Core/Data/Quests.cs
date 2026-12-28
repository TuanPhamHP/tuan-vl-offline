// Port của src/data/quests.ts. Bảng QUESTS sinh từ lời gọi hàm dựng của bản web (giữ nguyên thứ tự, số và comment).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Nhiệm vụ nhiều bước (docs/thiet-ke/nhiem-vu.md). Mỗi nhiệm vụ gồm các bước nối tiếp; xong bước cuối thì về gặp người giao để trả.
    /// Chương 1 giữ mốc cấp, map, boss, lời kể và tổng thưởng như bản cũ, mỗi hồi thêm bước kể chuyện bằng việc làm.
    /// </summary>
    public static class Quests
    {
        static QuestStep Kill(string map, string mob, double need, string say = null) => new QuestStep { Kind = "kill", Map = map, Mob = mob, Need = need, Say = say };
        static QuestStep Collect(string map, string mob, string item, double need, double rate, string say = null) => new QuestStep { Kind = "collect", Map = map, Mob = mob, Item = item, Need = need, Rate = rate, Say = say };
        static QuestStep Talk(string npc, string say) => new QuestStep { Kind = "talk", Npc = npc, Need = 1, Say = say };
        static QuestStep Reach(string map, string obj, string near, string say = null) => new QuestStep { Kind = "reach", Map = map, Obj = obj, Near = near, Need = 1, Say = say };
        /// <summary>look của bản web: bước điều tra</summary>
        static QuestStep Look(string map, string obj, double need, string near, string say = null) => new QuestStep { Kind = "interact", Map = map, Obj = obj, Near = near, Need = need, Say = say };
        static QuestStep Defend(string map, string obj, string mob, double waves, string near, string say = null) => new QuestStep { Kind = "defend", Map = map, Obj = obj, Mob = mob, Need = waves, Near = near, Say = say };
        /// <summary>Thủ lĩnh: một tinh anh có tên riêng, cao hơn bãi 2 cấp, hiện ra khi người chơi tới gần bãi `mob`</summary>
        static QuestStep Boss(string map, string mob, string name, string say = null) => new QuestStep { Kind = "elite", Map = map, Mob = mob, Obj = name, Near = mob, Need = 1, Say = say };
        static QuestDef Main(string id, string name, double lvl, string text, string done, List<QuestStep> steps, double? itemQ = null) =>
            new QuestDef { Id = id, Line = "main", Name = name, Giver = "truongtran", Lvl = lvl, Text = text, Done = done, Steps = steps, Xp = 0, Gold = 0, ItemQ = itemQ };

        public static readonly List<QuestDef> QUESTS = new List<QuestDef>
        {
            /* ---------- Thanh Trúc Lâm, cấp 1 đến 10 ---------- */
            Main("q1", "Ruộng nát", 1, "Heo rừng phá ruộng ba đêm liền, dân trấn sắp không còn gì ăn. Thiếu hiệp đuổi giúp vài con.", "Lạ thật, heo chạy khỏi rừng như thể bị thứ gì xua ra.", new List<QuestStep>
            {
                Kill("truclam", "heo", 20),
                Look("truclam", "Dấu chân lạ", 1, "heo", "Dấu giày người, rất nhiều, đi về phía sâu trong rừng trúc."),
            }, 1),
            Main("q1b", "Rắn trúc", 3, "Rắn trúc bò ra tận bờ ruộng, đã có người bị cắn. Dược sư Tố Vân cần mật rắn để làm thuốc giải.", "Có thuốc giải rồi. Nhưng chuyện rừng bị đốt thì phải hỏi bọn trong rừng.", new List<QuestStep>
            {
                Kill("truclam", "ran", 25),
                Collect("truclam", "ran", "Túi mật rắn", 8, 0.35),
                Talk("duocsu", "Mật rắn tươi thế này thì làm thuốc giải được. Lạ là rắn chỉ bò ra khi rừng bị đốt, mà ai lại đốt rừng giữa mùa mưa?"),
            }, 1),
            Main("q2", "Dấu chân trong trúc", 5, "Trong rừng có trại sơn tặc mới dựng. Chúng không cướp của, chỉ bắt người. Hãy dò xem.", "Trên người chúng có bông sen khắc bằng máu. Ta chưa từng thấy dấu này.", new List<QuestStep>
            {
                Kill("truclam", "sontac", 25),
                Collect("truclam", "sontac", "Mảnh vải khắc sen máu", 8, 0.3),
                Talk("duocsu", "Màu này là máu người, khắc lên vải khi máu còn nóng. Kẻ làm việc này không phải sơn tặc tầm thường."),
            }, 1),
            Main("q2b", "Người đưa tin", 7, "Bổ đầu Hàn Thiết gửi một người vào rừng dò trại sơn tặc, ba ngày rồi chưa về. Thiếu hiệp đi tìm giúp.", "Người đưa tin không về nữa. Nhưng thư của hắn cho ta biết kẻ đứng sau bọn sơn tặc.", new List<QuestStep>
            {
                Reach("truclam", "Lều canh bỏ hoang", "sontac", "Lều trống, đồ đạc bị lục tung. Có mấy mảnh thư rơi quanh đây."),
                Look("truclam", "Thư bị xé", 3, "sontac", "Ghép lại được: sơn tặc nhận tiền của người mặc áo đỏ, mỗi người bắt được trả một nén bạc."),
                Kill("truclam", "sontac", 30),
                Talk("bangtruyna", "Đó là người của ta. Hắn chết vì mấy nén bạc của bọn áo đỏ. Thiếu hiệp bắt được kẻ cầm đầu thì ta trả thù cho hắn được."),
            }, 1),
            Main("q3", "Trại chủ một mắt", 8, "Kẻ cầm đầu tên Độc Nhãn. Bắt được hắn mới biết người bị bắt đưa đi đâu.", "Hắn khai đưa người qua Hắc Phong Lĩnh, giao cho bọn áo đỏ.", new List<QuestStep>
            {
                Kill("truclam", "trai", 1),
                Look("truclam", "Lồng giam", 3, "sontac", "Lồng trống, chỉ còn dây trói và vết máu. Người đã bị đưa đi trước."),
            }, 2),
            Main("q3b", "Chọn đường", 10, "Muốn đi xa phải có sư môn. Sứ giả các phái đang ở trong trấn, tới gặp và bái sư một nơi hợp với mình.", "Có sư môn rồi thì đường giang hồ bớt cô độc. Giữ lấy giới luật của phái.", new List<QuestStep>
            {
                new QuestStep { Kind = "sect", Need = 1 },
            }, 1),
            /* ---------- Hắc Phong Lĩnh, cấp 10 đến 21 ---------- */
            Main("q4", "Đèo gió đen", 11, "Muốn qua đèo phải dọn bầy sói trước. Dạo này chúng dữ khác thường.", "Mắt sói đỏ ngầu. Có người đã cho chúng uống thuốc.", new List<QuestStep>
            {
                Kill("hacphong", "soi", 40),
                Collect("hacphong", "soi", "Túi thuốc trên cổ sói", 10, 0.3),
                Boss("hacphong", "soi", "Sói đầu đàn mắt đỏ", "Con đầu đàn gục xuống, trên cổ nó đeo túi thuốc to gấp đôi những con khác."),
                Talk("duocsu", "Thuốc kích cuồng, trộn thêm thứ bột đỏ ta chưa thấy bao giờ. Ai đó đang nuôi bầy sói này làm chó giữ cửa."),
            }, 1),
            Main("q4b", "Mũi tên tẩm độc", 13, "Phỉ cung thủ bắn lén người qua đèo từ trên vách đá. Dẹp chúng đi, mang một mũi tên về cho thợ rèn xem.", "Có kẻ bán vũ khí tốt cho thổ phỉ. Kẻ đó có tiền, có đường dây.", new List<QuestStep>
            {
                Kill("hacphong", "cungthu", 40),
                Look("hacphong", "Bó tên tẩm độc", 3, "cungthu"),
                Boss("hacphong", "cungthu", "Thần tiễn mắt ưng", "Cây cung của hắn bọc linh thạch, loại cung thổ phỉ không bao giờ mua nổi."),
                Talk("thoren", "Mũi tên này rèn theo kiểu Đường Gia, ta học ba năm ở đó nên nhận ra ngay. Bọn thổ phỉ không tự rèn được thứ này."),
            }, 2),
            Main("q5", "Chặn đường áp tải", 14, "Thổ phỉ nhận tiền hộ tống đoàn áo đỏ. Cắt tay chân của chúng đi.", "Có tấm bản đồ vẽ một ngôi mộ cổ. Đoàn người đã đi về hướng đó.", new List<QuestStep>
            {
                Kill("hacphong", "thophi", 50),
                Boss("hacphong", "thophi", "Đầu mục áp tải", "Đầu mục chết vẫn nắm chặt chìa khóa thùng xe."),
                Look("hacphong", "Xe áp tải", 1, "thophi", "Trong thùng xe có tấm bản đồ vẽ một ngôi mộ cổ, đánh dấu bằng bông sen đỏ."),
            }, 2),
            Main("q5b", "Trạm nghỉ trên đèo", 16, "Thổ phỉ dùng một trạm nghỉ bỏ hoang làm chỗ giam người trước khi đưa đi. Đánh chiếm lấy nó.", "Xích còn mới, người bị giam ở đây chưa lâu. Phải nhanh lên.", new List<QuestStep>
            {
                Reach("hacphong", "Trạm nghỉ bỏ hoang", "thophi"),
                Defend("hacphong", "Trạm nghỉ", "thophi", 3, "thophi", "Thổ phỉ bỏ chạy, để lại cả chìa khóa xích."),
                Look("hacphong", "Xích sắt", 3, "thophi"),
            }, 2),
            Main("q6", "Nanh máu", 18, "Huyết Nha Lang Vương chắn lối xuống núi. Không hạ nó thì không ai qua được.", "Nanh nó ngấm máu người. Bọn áo đỏ nuôi nó làm chó giữ cửa.", new List<QuestStep>
            {
                Reach("hacphong", "Hang sói", "boss", "Xương người chất đống trước cửa hang. Lang Vương đang ở bên trong."),
                Kill("hacphong", "langvuong", 1),
            }, 2),
            Main("q6b", "Nanh sói nhiễm độc", 20, "Sói trên đèo vẫn còn điên dù Lang Vương đã chết. Mang nanh của chúng về cho Dược sư.", "Bọn áo đỏ đã rời đèo, đi về phía Cổ Mộ Hoang.", new List<QuestStep>
            {
                Kill("hacphong", "soi", 70),
                Collect("hacphong", "soi", "Nanh sói nhiễm độc", 10, 0.25),
                Talk("duocsu", "Thuốc trong nanh sói giống thuốc trong túi lần trước, nhưng đặc hơn. Kẻ cho sói uống thuốc đang thử liều."),
            }, 2),
            /* ---------- Cổ Mộ Hoang, cấp 20 đến 32 ---------- */
            Main("q7", "Đất động trong mộ", 22, "Người chết ở Cổ Mộ Hoang đang đứng dậy. Cho họ yên nghỉ lại.", "Trong miệng mỗi cương thi đều ngậm một cánh sen đỏ.", new List<QuestStep>
            {
                Kill("como", "cuongthi", 50),
                Collect("como", "cuongthi", "Cánh sen đỏ", 12, 0.3),
                Boss("como", "cuongthi", "Cương thi đội mũ quan", "Cánh sen trong miệng nó to và đỏ hơn hẳn, như thể đã ngậm nhiều năm."),
                Talk("huyenco", "Không phải hoa. Là linh thạch nhuộm máu, mài mỏng như cánh sen. Có kẻ dùng nó để điều khiển xác chết."),
            }, 2),
            Main("q7b", "Tơ nhện trên bia", 24, "Nhện mộ giăng tơ khắp nghĩa địa, chặn lối người đi tìm thân nhân. Phá tổ nhện và mang tơ về.", "Có kẻ đang giữ xác người chết cho nguyên vẹn. Để làm gì?", new List<QuestStep>
            {
                Kill("como", "nhen", 60),
                Collect("como", "nhen", "Tơ nhện độc", 10, 0.25),
                Talk("duocsu", "Tơ nhện này dùng để bó xác, giữ cho xác không rã. Đây là việc của người, không phải của nhện."),
            }, 2),
            Main("q7c", "Tiếng khóc trong mộ", 26, "Đêm đêm Cổ Mộ Hoang vọng tiếng khóc. U hồn lảng vảng quanh những hũ tro không tên.", "Người mất tích không phải ai cũng còn sống. Ta sẽ báo cho thân nhân họ.", new List<QuestStep>
            {
                Kill("como", "uhon", 60),
                Look("como", "Hũ tro không tên", 4, "uhon"),
                Talk("huyenco", "Những hồn này là người trấn mình. Kẻ giết họ đã rút sạch chân khí trước khi họ chết. Ta sẽ làm lễ siêu độ."),
            }, 2),
            Main("q8", "Thi vương nghìn năm", 29, "Thứ điều khiển cả nghĩa địa nằm ở quan tài sâu nhất.", "Thi Vương chỉ là vật thí nghiệm. Bí thuật này vốn của Băng Cung.", new List<QuestStep>
            {
                Look("como", "Bia mộ cổ", 3, "cuongthi", "Ba tấm bia cùng chỉ về một hầm mộ phía trong, nơi chôn vị tướng nghìn năm trước."),
                Kill("como", "thivuong", 1),
            }, 3),
            Main("q8b", "Mộ đạo phía sau", 31, "Sau quan tài Thi Vương có một mộ đạo dẫn ra phía tây bắc. Cương thi còn sót lại đang canh lối.", "Bức vẽ trên vách là núi tuyết và một cung điện băng. Mộ đạo dẫn về Hàn Băng Cốc.", new List<QuestStep>
            {
                Reach("como", "Cửa mộ đạo", "cuongthi"),
                Defend("como", "Cửa mộ đạo", "cuongthi", 4, "cuongthi"),
                Look("como", "Bức vẽ trên vách", 2, "cuongthi"),
            }, 2),
            /* ---------- Hàn Băng Cốc, cấp 31 đến 44 ---------- */
            Main("q9a", "Gấu tuyết phát cuồng", 33, "Gấu tuyết ở Hàn Băng Cốc xuống núi tấn công người đi đường, chuyện chưa từng có.", "Trong mật gấu có cùng thứ thuốc kích cuồng. Bọn áo đỏ đã qua đây trước ta.", new List<QuestStep>
            {
                Kill("hanbang", "gau", 70),
                Collect("hanbang", "gau", "Mật gấu đông cứng", 8, 0.25),
                Boss("hanbang", "gau", "Gấu tuyết lông bạc"),
            }, 2),
            Main("q9", "Cửa cung đóng", 35, "Băng Cung không tiếp khách. Đánh tới khi chúng chịu mở cửa.", "Đệ tử Băng Cung cũng đang tìm người mất tích. Vậy ai lấy bí thuật?", new List<QuestStep>
            {
                Reach("hanbang", "Cổng Băng Cung", "bangkiem", "Cổng băng đóng chặt. Kiếm khách Băng Cung kéo ra chặn đường."),
                Kill("hanbang", "bangkiem", 70),
                Boss("hanbang", "bangkiem", "Đại đệ tử Băng Cung", "Đại đệ tử thua kiếm, cuối cùng cũng chịu vào báo Cung chủ."),
            }, 2),
            Main("q9b", "Hổ trắng săn người", 38, "Bạch hổ ở thung lũng tuyết săn cả người. Thương nhân Chu Phúc nói có người hỏi mua da hổ với giá rất lạ.", "Linh thạch đỏ... Có người ở Đông Đô đang dùng huyết liên thạch để trả tiền.", new List<QuestStep>
            {
                Kill("hanbang", "ho", 80),
                Collect("hanbang", "ho", "Da hổ trắng", 8, 0.25),
                Talk("thuongnhan", "Da hổ trắng à? Tháng trước có khách ở Đông Đô đặt mua cả trăm tấm, trả bằng linh thạch đỏ. Ta chưa thấy loại linh thạch nào màu như thế."),
            }, 3),
            Main("q10", "Cung chủ Băng Cung", 41, "Cung chủ muốn thử kiếm trước khi nói chuyện.", "Bà nhận ra bông sen: kẻ phản đồ năm xưa, nay là Huyết Liên Giáo Chủ.", new List<QuestStep>
            {
                Kill("hanbang", "cungchu", 1),
                Talk("sugia", "Tần Uyên... Võ Lâm Minh đã tìm hắn ba mươi năm. Thiếu hiệp về báo Trưởng trấn, ta sẽ gửi tin cho các phái."),
            }, 3),
            Main("q10b", "Dấu vết phản đồ", 43, "Cung chủ Bạch Sương cho vào hang băng nơi Tần Uyên từng tu luyện. Vài đệ tử Băng Cung vẫn theo hắn, đang canh hang.", "Tần Uyên đi xa hơn chúng ta nghĩ. Đường tới Huyết Liên Đàn đã rõ.", new List<QuestStep>
            {
                Reach("hanbang", "Hang băng của Tần Uyên", "bangkiem"),
                Look("hanbang", "Bút ký đóng băng", 3, "bangkiem"),
                Kill("hanbang", "bangkiem", 60),
                Talk("sugia", "Bút ký nói hắn học Hàn Phách thuật để giữ xác, rồi học cách rút chân khí người sống. Phải chặn hắn trước khi hắn luyện thành."),
            }, 3),
            /* ---------- Huyết Liên Đàn, cấp 43 đến 60 ---------- */
            Main("q11a", "Bọ cạp rừng đỏ", 45, "Xích hạt bò khắp rừng lá đỏ, ai bị chích đều không đi nổi. Muốn cứu người phải có thuốc trước.", "Thuốc đã sẵn. Giờ chỉ còn việc vào đàn cứu người.", new List<QuestStep>
            {
                Kill("huyetlien", "bocap", 80),
                Collect("huyetlien", "bocap", "Nọc xích hạt", 10, 0.25),
                Talk("duocsu", "Nọc này hòa với thuốc giải sẽ chữa được cho người bị rút chân khí. Mang được bao nhiêu người về thì mang."),
            }, 3),
            Main("q11", "Rừng lá đỏ", 47, "Phá vòng ngoài của Huyết Liên Đàn để cứu người bị giam.", "Người trấn mình còn sống. Chỉ còn một việc cuối.", new List<QuestStep>
            {
                Kill("huyetlien", "giaodo", 80),
                Look("huyetlien", "Lồng giam", 5, "giaodo", "Người trấn còn sống, gầy rộc nhưng còn đi được. Phải đưa họ ra khỏi rừng."),
                Defend("huyetlien", "Lối ra khỏi rừng", "giaodo", 4, "", "Giáo đồ thôi đuổi theo. Người trấn đã ra khỏi rừng lá đỏ."),
            }, 3),
            Main("q11b", "Lò luyện huyết thạch", 50, "Người được cứu kể trong đàn có những lò lửa đỏ, ai bị đưa vào đó không trở ra. Phá hết các lò.", "Lò đã tắt. Tần Uyên mất nguồn huyết thạch, hắn sẽ phải liều.", new List<QuestStep>
            {
                Kill("huyetlien", "giaodo", 90),
                Look("huyetlien", "Lò luyện huyết thạch", 4, "giaodo"),
                Boss("huyetlien", "giaodo", "Đường chủ Hồng Liên"),
            }, 3),
            Main("q11c", "Hộ pháp Hữu sứ", 52, "Hai hộ pháp canh đường lên đài sen. Hữu sứ đang làm lễ ở đàn tế phía đông.", "Hữu sứ chết, đàn tế tan. Chỉ còn Tả sứ đứng giữa thiếu hiệp và Giáo Chủ.", new List<QuestStep>
            {
                Kill("huyetlien", "hophap", 60),
                Boss("huyetlien", "hophap", "Hộ pháp Hữu sứ"),
                Defend("huyetlien", "Đàn tế", "hophap", 4, "hophap"),
            }, 3),
            Main("q12", "Sen tàn", 56, "Giáo Chủ đang chờ ở đài sen. Lần này đừng để hắn chạy.", "Trong đài sen không có viên huyết liên thạch nào thành Lõi, Tần Uyên đã thất bại. Nhưng sổ ghi chép của hắn bị xé mất mấy trang, chẳng biết rơi vào tay ai. Lạc Hà Trấn mãi nhớ ơn thiếu hiệp. Giang hồ còn dài, hẹn gặp lại.", new List<QuestStep>
            {
                Boss("huyetlien", "hophap", "Hộ pháp Tả sứ", "Tả sứ ngã xuống, đường lên đài sen không còn ai canh."),
                Kill("huyetlien", "giaochu", 1),
                Look("huyetlien", "Đài sen", 1, "boss", "Giữa đài sen có cuốn sổ ghi chép của Tần Uyên, mấy trang cuối đã bị xé."),
            }, 4),
        };

        public static readonly JsMap<QuestDef> QUEST;
        /// <summary>Chính tuyến theo thứ tự: hồi sau mở khi hồi trước đã trả</summary>
        public static readonly List<QuestDef> MAIN;

        static Quests()
        {
            // Cấp phần thưởng (nhip-do.md): hồi có boss hoặc bái sư 90% kinh nghiệm một cấp, hồi khác 70%; tiền, tinh thiết và 10 bình
            // thuốc sinh lực hợp cấp tăng theo cấp hồi; linh thạch khóa tăng theo thứ tự hồi (stoneQuest); đồ thưởng theo `itemQ`.
            // Chuỗi Tân thủ của thế giới JX2 trước, để nằm đầu sổ nhiệm vụ (Quests.ARCS theo thứ tự khai)
            QUESTS.AddRange(QuestsJx2.QUESTS);
            QUESTS.AddRange(QuestsV2.QUESTS);
            Points.SplitQuestFame(QUESTS);
            foreach (var q in QUESTS)
            {
                // Nhiệm vụ của thế giới mở rộng tự đặt thưởng (Xp > 0) thì giữ nguyên; việc chỉ tặng món như server (QuestDef.Gift) không nhận thưởng chung
                if (q.Xp > 0 || q.Gift != null) continue;
                bool big = q.Steps.Exists(s => s.Kind == "sect" || (s.Kind == "kill" && !string.IsNullOrEmpty(s.Mob) && World.MOBS[s.Mob]?.Boss == true));
                // Nhiệm vụ thế giới JX2 (chủ dự án chốt 23/12/2026): việc đưa thư (không có bước, trả ở người nhận) LETTER_XP một cấp, việc hạ
                // thủ lĩnh như việc diệt boss, tiền gấp GOLD_K
                bool jx = QuestsJx2.QUESTS.Contains(q), letter = jx && q.Steps.Count == 0 && !string.IsNullOrEmpty(q.To);
                if (jx && q.Steps.Exists(s => s.Kind == "elite")) big = true;
                q.Xp = Js.Round(World.XpNeed(q.Lvl) * (letter ? QuestsJx2.LETTER_XP : big ? 0.9 : 0.7));
                q.Gold = Js.Round((80 + q.Lvl * 60) * (jx ? QuestsJx2.GOLD_K : 1));
                q.Iron = Js.Round(4 + q.Lvl * 0.6); q.Pots = 10;
            }
            QUEST = new JsMap<QuestDef>();
            foreach (var q in QUESTS) QUEST[q.Id] = q;
            MAIN = QUESTS.FindAll(q => q.Line == "main");
            BY_GIVER = new Dictionary<string, List<QuestDef>>(); ARCS = new List<string>();
            foreach (var q in QUESTS)
            {
                if (q.Giver != null) { if (!BY_GIVER.TryGetValue(q.Giver, out var l)) BY_GIVER[q.Giver] = l = new List<QuestDef>(); l.Add(q); }
                if (q.Line == "arc" && !ARCS.Contains(ArcOf(q))) ARCS.Add(ArcOf(q));
            }
            // Nhiệm vụ danh vọng ba phe (Data/DanhVong.cs, docs/thiet-ke/danh-vong.md): chỉ vào bảng tra và người giao, không vào QUESTS (thưởng,
            // điều kiện nhận, trả ở Sim/Game.DanhVong.cs)
            foreach (var q in DanhVong.QUESTS)
            {
                QUEST[q.Id] = q;
                if (!BY_GIVER.TryGetValue(q.Giver, out var l)) BY_GIVER[q.Giver] = l = new List<QuestDef>(); l.Add(q);
            }
        }

        /// <summary>Thêm một nhiệm vụ ngoài chính tuyến lúc chạy (test, công cụ soi); game không gọi. Trùng id thì không thêm.</summary>
        public static bool Register(QuestDef q)
        {
            if (q?.Id == null || q.Line == "main" || QUEST[q.Id] != null) return false;
            // Việc có danh vọng cố định: Fame lấy FameFix như lượt chia lúc nạp bảng (Points.SplitQuestFame); việc khác giữ Fame đã đặt
            if (Points.FixedFame(q)) q.Fame = q.FameFix ?? 0;
            QUESTS.Add(q); QUEST[q.Id] = q;
            if (q.Giver != null) { if (!BY_GIVER.TryGetValue(q.Giver, out var l)) BY_GIVER[q.Giver] = l = new List<QuestDef>(); l.Add(q); }
            if (q.Line == "arc" && !ARCS.Contains(ArcOf(q))) ARCS.Add(ArcOf(q));
            return true;
        }
        /// <summary>Gỡ nhiệm vụ đã thêm bằng Register</summary>
        public static void Unregister(string id)
        {
            var q = id != null ? QUEST[id] : null; if (q == null || q.Line == "main") return;
            QUESTS.Remove(q); QUEST.Delete(id); if (q.Giver != null && BY_GIVER.TryGetValue(q.Giver, out var l)) l.Remove(q);
            if (q.Line == "arc" && !QUESTS.Exists(x => x.Line == "arc" && ArcOf(x) == ArcOf(q))) ARCS.Remove(ArcOf(q));
        }

        static readonly List<QuestDef> NO_QUEST = new List<QuestDef>();
        static readonly Dictionary<string, List<QuestDef>> BY_GIVER;
        /// <summary>Tên các chuỗi cốt truyện (QuestDef.Arc) theo thứ tự xuất hiện trong dữ liệu</summary>
        public static readonly List<string> ARCS;
        /// <summary>Nhiệm vụ do một NPC giao, mọi dòng, theo thứ tự khai. Danh sách dùng chung: chỉ đọc.</summary>
        public static List<QuestDef> ByGiver(string npc) => npc != null && BY_GIVER.TryGetValue(npc, out var l) ? l : NO_QUEST;
        /// <summary>Dòng của thế giới mở rộng (cốt truyện, thế giới): không thuộc thứ tự chính tuyến</summary>
        public static bool IsSide(QuestDef q) => q != null && (q.Line == "arc" || q.Line == "world");
        /// <summary>Thứ tự hiển thị và ưu tiên của dòng: chính tuyến, cốt truyện, thế giới, rồi các dòng khác</summary>
        public static int LineRank(string line) => line == "main" ? 0 : line == "arc" ? 1 : line == "world" ? 2 : 3;
        public static string LineName(string line) =>
            line == "main" ? "Chính tuyến" : line == "arc" ? "Cốt truyện" : line == "world" ? "Thế giới" : line == "sect" ? "Môn phái" : line == "side" ? "Phụ tuyến" : line == "daily" ? "Hằng ngày" : line == DanhVong.LINE ? "Danh vọng" : "Nhiệm vụ";
        /// <summary>Tên chuỗi của một nhiệm vụ cốt truyện; chưa đặt thì gom vào "Chuyện giang hồ"</summary>
        public static string ArcOf(QuestDef q) => string.IsNullOrEmpty(q?.Arc) ? "Chuyện giang hồ" : q.Arc;

        public static string NpcName(string id) => World.Npc(id)?.Name ?? id;
        /// <summary>Món của bước nộp ('give') là tiền: Need là số Đồng trừ thẳng vào c.Money (Pay của server, chuỗi nhập môn Thiếu Lâm, Ngũ Độc)</summary>
        public const string GIVE_MONEY = "dong";
        /// <summary>Bước nộp đòi món trong túi theo mã mẫu JX2 (Jx2Items, ví dụ Hiệp Thiếu Kiếm 2_14) thay vì món hàng ở c.Mats</summary>
        public static bool GiveTpl(string item) => item != null && item != GIVE_MONEY && ItemLooks.Goods(item) == null && Jx2Items.Get(item) != null;
        /// <summary>Tên món của bước nộp: món hàng (ItemLooks), mẫu JX2, hay chính mã khi không tra được</summary>
        public static string GiveName(string item) => ItemLooks.Goods(item)?.Name ?? Jx2Items.Get(item)?.Name ?? item;
        /// <summary>NPC nhận trả của một nhiệm vụ: QuestDef.To, trống thì người giao</summary>
        public static string ToOf(QuestDef q) => string.IsNullOrEmpty(q?.To) ? q?.Giver : q.To;
        /// <summary>Tên thành NPC đứng, để chỉ đường ("ở Biện Kinh"); NPC của Lạc Hà Trấn hoặc không rõ thì rỗng</summary>
        static string NpcWhere(string id) { var n = World.Npc(id); return n == null || n.Map == World.HOME ? "" : " ở " + (World.MAP[n.Map]?.Name ?? n.Map); }

        // `${x}` với chuỗi undefined in ra "undefined"
        static string Str(string s) => s ?? "undefined";

        /// <summary>Mô tả ngắn của một bước cho sổ nhiệm vụ và bảng theo dõi</summary>
        public static string StepLabel(QuestStep s)
        {
            string mob = !string.IsNullOrEmpty(s.Mob) ? World.MOBS[s.Mob]?.Name ?? s.Mob : "", where = !string.IsNullOrEmpty(s.Map) ? " ở " + (World.MAP[s.Map]?.Name ?? s.Map) : "";
            switch (s.Kind)
            {
                case "kill": return s.Need == 1 ? "Hạ " + mob + where : "Hạ " + Js.Grp(s.Need) + " " + mob + where;
                case "collect": return "Thu " + Js.Grp(s.Need) + " " + Str(s.Item) + " từ " + mob + where;
                case "talk": return "Gặp " + Str(NpcName(s.Npc)) + NpcWhere(s.Npc);
                case "reach": return "Tới " + Str(s.Obj) + where;
                case "interact": return s.Need == 1 ? "Điều tra " + Str(s.Obj) + where : "Điều tra " + Js.Grp(s.Need) + " " + Str(s.Obj) + where;
                case "defend": return "Canh " + Str(s.Obj) + " qua " + Js.Grp(s.Need) + " đợt " + mob;
                case "elite": return "Hạ " + Str(s.Obj) + where;
                // Nộp tiền (GIVE_MONEY, như Pay của server) hay món trong túi theo mã mẫu JX2 (Hiệp Thiếu Kiếm 2_14), còn lại là món hàng ở c.Mats
                case "give": return s.Item == GIVE_MONEY ? "Nộp " + Economy.Money(s.Need) + " cho " + Str(NpcName(s.Npc)) + NpcWhere(s.Npc)
                    : "Mang " + Js.Grp(s.Need) + " " + Str(GiveName(s.Item)) + " tới " + Str(NpcName(s.Npc)) + NpcWhere(s.Npc);
                case "level": return "Luyện tới cấp " + Js.Grp(s.Need) + where;
                case "sect": return World.JX2_ONLY ? "Bái sư ở Sứ giả môn phái, từ cấp " + Js.Grp(Skills.SECT_JOIN_LVL) : "Bái sư ở Sứ giả Tịch Phong";
                // Vòng A0 (nhiem-vu-jx2.md): chọn một trong hai đường ở NPC, thắng trận chiến trường Nhạn Môn Quan
                case "choose": return "Quyết định với " + Str(NpcName(s.Npc)) + NpcWhere(s.Npc);
                case "battle": return (s.Need == 1 ? "Thắng một trận" : "Thắng " + Js.Grp(s.Need) + " trận") + (s.Map == ThienMonTran.MAP ? " Thiên Môn Trận" : " chiến trường Nhạn Môn Quan");
            }
            return null;
        }
    }
}
