// Trash talk của đấu thủ lôi đài (docs/thiet-ke/loi-dai-ai.md mục 4 và 7). Chủ dự án cho agent code tự viết ở đợt 26/12/2026, chờ duyệt sau.
// Giọng bỗ bã như người chơi ảo giang hồ (GiangHoTalk): chửi thề chỉ viết tắt, câu lọc qua GiangHoTalk.Clean. [a|b]: chọn một;
// {me}: tên người chơi; {sect}: tên phái người chơi; {skill}: tên chiêu (chiêu người chơi vừa hụt, chiêu đấu thủ vừa mở combo).
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class ArenaTalk
    {
        public static readonly Dictionary<string, string[]> SAY = new Dictionary<string, string[]>
        {
            // Vào trận (lúc đếm ngược)
            ["vao"] = new[]
            {
                "lên đài rồi thì đừng khóc nhé {me}", "[3 phút|ba phút] thôi, xong tôi còn đi ăn", "{me} hả, nghe tên là thấy dễ rồi",
                "thắp nhang chưa {me}", "đánh nhẹ thôi, tôi mới [thay áo|giặt áo]", "khán đài vỗ tay cho người sắp thua đi ae",
                "để xem {sect} có gì hay", "tôi nhường {me} ra tay trước, cho đỡ tủi", "cho chọn chỗ nằm trước đấy {me}",
            },
            // Mở combo: khống chế vừa dính, sắp dồn
            ["combo"] = new[]
            {
                "đứng im, [đẹp|ngoan] lắm", "{skill} dính rồi, giờ tới phần chính", "combo đây, [đếm|xem] cho kỹ nhé",
                "nằm yên cho tôi tập chiêu", "lại đây, chưa xong đâu", "đỡ được bộ này tôi bỏ nghề", "[một|hai|ba] nhát nữa thôi {me}",
            },
            // Người chơi hụt chiêu (đấu thủ vừa né)
            ["ne"] = new[]
            {
                "múa đẹp đó, mà trúng ai vậy", "{skill} đánh vào không khí à {me}", "hụt rồi, tiếc ghê [chưa|ha]", "tôi ở đây cơ mà",
                "lệch [tí|chút] xíu thôi, cố lên", "đánh trượt thế này về luyện mộc nhân đi", "né nhẹ cái cho có không khí",
            },
            // Người chơi chạy xa
            ["chay"] = new[]
            {
                "chạy đâu {me}, đài có [48|bốn mươi tám] ô thôi", "bay hoài không mỏi cánh à", "đứng lại nói chuyện tử tế coi",
                "chạy nhanh thế, [quên|bỏ] gì ở nhà à", "đuổi mỏi chân [vl|thật sự]", "chạy vòng vòng là thua giờ đấy",
            },
            // Người chơi uống bình
            ["binh_ng"] = new[]
            {
                "uống từ từ thôi, hết thuốc là hết chuyện", "uống nữa đi, tôi chờ", "còn [mấy|bao nhiêu] bình nữa {me}",
                "thuốc đắt đấy, đánh cho đáng tiền vào", "bơm máu nhanh thế, tay quen rồi nhỉ",
            },
            // Đấu thủ uống bình
            ["binh_toi"] = new[]
            {
                "nghỉ tí uống ngụm nước", "tưởng tôi hết máu à, [có|còn] thuốc nhé", "bình này tôi mua bằng tiền thật đấy",
                "[ực|ực ực], xong rồi, đánh tiếp", "đỡ khát, cảm ơn {me} đã chờ",
            },
            // Khinh công áp sát
            ["khinh"] = new[] { "tôi tới đây", "[bay|nhảy] một cái là tới", "xa mấy cũng tới, {me} ơi", "khinh công [học|luyện] để làm gì, để đuổi {me} chứ gì" },
            // Khinh công thoát khỏi người chơi áp sát
            ["thoat"] = new[] { "gần quá, [ngại|sợ] lắm", "giữ khoảng cách, nam nữ thụ thụ bất thân", "bai bai, đuổi theo đi", "đứng xa cho dễ nói chuyện" },
            // Đấu thủ sắp thua (máu thấp)
            ["sap_thua"] = new[]
            {
                "từ từ, để tôi [lấy hơi|vén tay áo]", "hôm nay tay run, mai tính sổ", "mạng còn dài lắm nhé", "khoan, để tôi đổi chiêu",
                "đánh hay đấy, nhưng chưa xong đâu", "trọng tài ơi lag [quá|vl]",
            },
            // Người chơi sắp thua (máu thấp)
            ["sap_thang"] = new[]
            {
                "ngủ ngon nha, dậy là về thành", "đỏ máu rồi kìa {me}", "chuẩn bị gọi [xe|cáng] chưa", "đứng vững nào, sắp ngã rồi",
                "thôi xuống đài đi cho đỡ đau", "{me} ơi, máu còn [bằng|có] cái móng tay",
            },
            // Đấu thủ thắng
            ["thang"] = new[]
            {
                "gà", "về luyện thêm đi {me}", "dễ [thế|ghê]", "nằm đấy nhé {me}", "đấu tiếp không, tôi còn đứng đây", "ez, khán đài về đi",
                "{sect} mà chỉ thế thôi à", "lần sau mang thêm thuốc nhé",
            },
            // Đấu thủ thua
            ["thua"] = new[]
            {
                "{me} đợi đấy", "hôm nay tay run, mai tính sổ", "lag thôi, không tính", "ăn may thôi {me}", "tôi nhường đấy, đừng kể với ai",
                "được rồi, công nhận được", "đánh lại, đánh lại",
            },
            // Sắp hết giờ, đấu thủ đang nhiều máu hơn
            ["het_gio"] = new[] { "còn mấy giây thôi {me}, cố đi", "hết giờ là tôi thắng nhé", "đếm ngược đi ae, [10|mười] chín tám..." },
        };

        /// <summary>Câu vào trận theo phái người chơi (chèn thêm vào vao khi gặp phái đó)</summary>
        public static readonly Dictionary<string, string[]> VS = new Dictionary<string, string[]>
        {
            ["thieulam"] = new[] { "tụng kinh xong chưa sư huynh", "đầu trọc đánh đau không đấy", "hết khí thì ngồi thở chút đi" },
            ["vodang"] = new[] { "Võ Đang đứng xa ném kiếm à, lại gần đây", "đạo sĩ mà nóng tính thế", "đừng bay, đánh tử tế" },
            ["ngami"] = new[] { "Nga Mi đánh nhẹ tay thôi tỷ", "đàn hay đấy, mà tôi điếc", "niệm phật cũng không cứu được đâu" },
            ["duongmon"] = new[] { "lại chôn mìn, đánh nhau hay đi làm vườn", "ám khí bay đâu cũng được, trừ chỗ tôi", "Đường Môn lén lút quen rồi" },
            ["ngudoc"] = new[] { "mang theo con gì đấy, rắn hay rết", "độc nhẹ thôi, tôi yếu bụng", "Ngũ Độc không đánh tay được à" },
            ["caibang"] = new[] { "ăn mày mà võ cũng ra gì phết", "gậy đánh chó đừng đánh người", "Cái Bang xin cơm xong chưa" },
            ["duonggia"] = new[] { "cưỡi ngựa lên đài là phạm luật đấy", "thương dài thế, cầm có mỏi không" },
            ["conlon"] = new[] { "sét đánh tôi không chết đâu", "Côn Lôn gọi mưa gió giỏi lắm à" },
            ["minhgiao"] = new[] { "Minh Giáo lửa to thế, cháy nhà bây giờ", "đừng thắp lửa trên đài" },
            ["thuyyen"] = new[] { "Thúy Yên múa đẹp, nhưng tôi không xem đâu", "hoa lá cành thế, đánh nhau hay đi hội" },
        };

        /// <summary>Hồi giữa hai câu của đấu thủ (giây), hồi riêng mỗi tình huống, số câu gần nhất không nói lại</summary>
        public const double GAP = 7, SIT_GAP = 22; public const int RECENT = 8;
        /// <summary>Giây bong bóng hiện trên đầu: gốc cộng theo độ dài câu</summary>
        public const double BUBBLE_S = 2.5, BUBBLE_PER_CHAR = 0.06;
        /// <summary>Xác suất nói khi gặp tình huống (tình huống thường; vào trận, thắng, thua luôn nói)</summary>
        public const double P = 0.6;
    }
}
