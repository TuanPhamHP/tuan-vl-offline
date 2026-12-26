// Câu nói riêng của đồ sát (docs/thiet-ke/pk-ai.md mục 4.1; chủ dự án chốt 26/12/2026: "agent tự viết câu gọi đồng bọn và câu bỏ chạy riêng
// cho đồ sát, giọng bỗ bã, trêu tếu như kho câu giang hồ, đúng lore và quan hệ các phái"). Cú pháp như kho câu giang hồ (GiangHoTalk):
// [a|b] là chọn một, {me} tên người chơi, {toi} cách bot xưng, {map} map đang đứng, {name} tên bot. Hai chỗ trống riêng do Game.GiangHo.DoSat.cs
// điền trước khi gửi: {dong} tên đồng bọn được gọi, {pphai} phái người chơi. Quan hệ phái theo ma trận GiangHoThoai.REL (giang-ho-hoi-thoai.md
// mục 3): thù (T) thì gọi nhau trừ hại, ganh (G) thì gọi nhau dạy cho một bài, đồng môn thì gọi sư huynh, sư tỷ.
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static class DoSatTalk
    {
        /// <summary>Bot gây sự gọi đồng bọn tới đánh hội đồng (kênh Lân cận)</summary>
        public static readonly string[] GOI =
        {
            "{dong} ơi ra đây, có con mồi béo đang mải đánh quái",
            "ae {dong} vào [nhanh|lẹ], {me} đang đứng một mình kìa",
            "một mình {toi} ngại tay, {dong} qua chém chung cho vui",
            "{dong} đâu rồi, ra {map} chia phần điểm pk này",
            "gọi viện binh đây, {dong} nhớ mang bình theo",
            "{dong} ơi, hội đồng mới là chân ái, solo làm gì cho mệt",
            "có hàng ngon ở đây, {dong} tới trước được chém trước",
            "{dong} bỏ bãi quái đó đi, qua đây có người cho chém",
            "alo alo {dong}, toạ độ ngay chỗ {toi} đứng, tới liền",
            "{me} khiêu khích {toi} kìa {dong}, vào dạy dỗ giùm",
        };

        /// <summary>Gọi đồng bọn theo quan hệ phái của bot với phái người chơi (mã GiangHoThoai.REL)</summary>
        public static readonly Dictionary<char, string[]> GOI_REL = new Dictionary<char, string[]>
        {
            ['T'] = new[]
            {
                "{dong} ơi, dân {pphai} đứng đây kìa, trừ hại cho giang hồ thôi",
                "thù cũ chưa trả, {pphai} lại dẫn xác tới, {dong} vào xử",
                "gặp {pphai} là ngứa tay, {dong} qua đây cùng ngứa",
            },
            ['G'] = new[]
            {
                "{dong} ơi, {pphai} lại lên mặt kìa, vào dạy cho một bài",
                "bên {pphai} hay nói mình yếu lắm, {dong} ra chứng minh giùm",
                "{pphai} đây rồi, {dong} vào xem ai hơn ai",
            },
            ['D'] = new[]
            {
                "{dong} ơi, người trong nhà mà không biết điều, ra dọn dẹp môn hộ",
                "đồng môn với nhau mà chẳng nể, {dong} ra phân xử giùm",
            },
        };

        /// <summary>Gọi đồng môn (đồng bọn cùng phái với bot gọi)</summary>
        public static readonly string[] GOI_DONGMON =
        {
            "sư huynh {dong} ơi, có người ăn hiếp {toi} ngay trước mặt nè",
            "đồng môn đâu, {dong} ra mặt đi, mất mặt sư môn bây giờ",
            "{dong} ơi, sư phụ dặn có chuyện thì gọi nhau, giờ là lúc đó",
        };

        /// <summary>Đồng bọn đáp lời gọi (kênh Lân cận)</summary>
        public static readonly string[] TOI =
        {
            "tới liền, đợi [tí|chút]",
            "chém ai, chỉ mặt đi",
            "đợi {toi} uống bình đã rồi qua",
            "khinh công qua đây, giữ nó lại",
            "chém xong nhớ chia đồ rơi nhé",
            "để {toi} bỏ dở con boss đã, tới đây",
            "đông vậy mà còn gọi, nhát thế",
            "ok, {toi} đứng sau đánh lén",
        };

        /// <summary>Bot bỏ chạy (sắp chết, bất lợi): câu chung</summary>
        public static readonly string[] CHAY =
        {
            "thôi xin kiếu, nhà có việc",
            "hết bình rồi, rút trước ae",
            "chạy là thượng sách, ba mươi sáu kế mà",
            "đánh không lại thì chạy, có gì mà nhục",
            "{me} đợi đấy, {toi} đi uống thuốc rồi quay lại",
            "khinh công học để dành lúc này đây",
            "lag quá, {toi} đi chỗ khác đánh tiếp",
            "hôm nay tay run, để mai tính sổ",
            "chạy đây, đuổi được thì giỏi",
            "rút lui chiến lược thôi, không phải sợ đâu",
        };

        /// <summary>Bot bỏ chạy: câu riêng theo phái của bot</summary>
        public static readonly Dictionary<string, string[]> CHAY_PHAI = new Dictionary<string, string[]>
        {
            ["thieulam"] = new[] { "a di đà phật, bần tăng xin lui, oan oan tương báo", "chuông chùa gọi về tụng kinh, bần tăng đi trước" },
            ["vodang"] = new[] { "tẩu vi thượng sách, sư phụ Võ Đang dạy thế", "thái cực là phải biết lùi, {toi} lùi đây" },
            ["ngami"] = new[] { "bổn cô nương không chấp, đi đây", "niệm phật xong rồi, giờ niệm chân chạy" },
            ["duongmon"] = new[] { "để lại vài cái bẫy làm quà, tạm biệt", "ám khí hết rồi, về nhà lấy thêm" },
            ["ngudoc"] = new[] { "độc ngấm rồi đấy, tự lo thân nhé, {toi} đi", "con rết của {toi} đói rồi, về cho ăn" },
            ["caibang"] = new[] { "ăn mày chạy nhanh lắm, đuổi đi", "bát cơm rơi rồi, {toi} đi nhặt" },
            ["duonggia"] = new[] { "thu quân, về doanh trại chỉnh lại đội hình", "ngựa mỏi rồi, rút về Thiên Ba phủ" },
            ["conlon"] = new[] { "gió đổi chiều, bùa hết linh, rút", "để {toi} lên núi luyện thêm vài đạo bùa" },
            ["minhgiao"] = new[] { "lửa tạm tắt, chưa tàn đâu", "thánh hỏa bảo {toi} về, gặp lại sau" },
            ["thuyyen"] = new[] { "múa xong rồi, không diễn nữa", "hoa rụng thì về Điểm Thương, đừng theo" },
        };

        /// <summary>Bot hồi máu xong quay lại báo thù (thêm vào câu báo thù giang hồ có sẵn)</summary>
        public static readonly string[] LAI =
        {
            "{toi} quay lại rồi đây {me}, hiệp hai nào",
            "hồi đầy máu rồi, lúc nãy là nhường thôi",
            "chạy là để lấy đà, giờ mới đánh thật",
            "tưởng {toi} bỏ đi luôn hả, còn lâu",
            "uống thuốc xong rồi, {me} còn đứng đó không",
            "về nhà mài lại binh khí, giờ tính tiếp",
        };
    }
}
