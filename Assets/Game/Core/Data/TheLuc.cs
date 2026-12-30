// Tiểu Thế Giới (docs/thiet-ke/tieu-the-gioi.md, chủ dự án đổi từ Thế Lực ngày 24/12/2026; luật gốc Linh Điền, Luyện Đan ở the-luc.md):
// mọi con số. Code giữ tên cũ (TheLuc, Tl*); chữ trong game là tên mới: nguyên khí (ví riêng, trường Lt), bản nguyên (trường Uy), linh dân
// (đệ tử), Lõi thế giới 60 cấp 12 cảnh (trường Lvl). Ví nguyên khí khép kín, không đụng linh thạch khóa, linh thạch thường hay tiền thường.
// Logic ở Sim/Game.TheLuc.cs.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>
    /// Một loại cây Linh Điền: ngày chín, sản lượng, giá hạt, giá bán gốc của dược liệu (nguyên khí), cấp Lõi mở cây này (mua hạt, gieo); Art là
    /// mã cây có tranh để dùng tạm khi cây mới chưa có tranh riêng
    /// </summary>
    public sealed class TlCropDef { public string Id, Name, Art, Alt, Lore; public int Ripe, Yield; public double Seed, Price, MinLvl; }

    /// <summary>Bậc dược liệu theo tuổi cây chia ngày chín: từ From lần trở lên; hệ số giá, điểm phẩm khi làm chủ dược</summary>
    public sealed class TlGradeDef { public string Name; public double From, PriceK, QualPts; }

    /// <summary>Một nguyên liệu của đan phương: loại cây, số lượng</summary>
    public sealed class TlIngr { public string Crop; public int N; }

    /// <summary>
    /// Đan phương: cấp đan, chủ dược (bậc của chủ dược quyết định điểm phẩm), nguyên liệu phụ, số ngày luyện, số viên một mẻ, giá bán gốc,
    /// giá mua đan phương (0 là có sẵn), bản nguyên và chăm chỉ khi dùng làm thưởng cho linh dân.
    /// Phần Tiểu Thế Giới (tieu-the-gioi.md mục 5): cấp Lõi mở đan phương (mua, luyện); cấp Lõi từ đó mẻ mới ra được Cực phẩm (0 là luôn được);
    /// công dụng với nhân vật (Use: mp hồi nội lực, stat cộng vĩnh viễn phần trăm chỉ số Stat, xp kinh nghiệm, pts điểm tiềm năng; null là chưa
    /// có); Pts điểm tiềm năng mỗi viên; Rare khác 0 là đan chỉ thành khi mẻ đạt Cực phẩm và qua thêm xác suất này; Art như của cây
    /// </summary>
    public sealed class TlRecipeDef
    {
        public string Id, Name, Use, Stat, Art, Alt, Lore; public int Tier, Days, Out; public TlIngr Main; public TlIngr[] Others; public double Price, Buy, Gift, MinLvl, CucLvl, Pts, Rare;
    }

    /// <summary>Hỏa hầu: cộng vào tỷ lệ thành công, cộng điểm phẩm</summary>
    public sealed class TlFireDef { public string Id, Name; public double Rate, Pts; }

    /// <summary>Phẩm đan: điểm tối thiểu, hệ số giá, hệ số hiệu quả</summary>
    public sealed class TlQualDef { public string Name; public double From, PriceK, EffK; }

    /// <summary>Cấp lò: thưởng tỷ lệ, giá nâng lên cấp này, khóa (mở sau bản đầu)</summary>
    public sealed class TlFurnaceDef { public int Lvl; public double Bonus, Price; public bool Locked; }

    /// <summary>
    /// Một tòa có cấp (tieu-the-gioi.md mục 11): id là id khu trong bo-tri.json (ruong, suc, to, dan, khi, mo, kho, ben), tên khu, tranh gốc
    /// của tòa (cộng _1, _2, _3 theo dáng), cấp Lõi mở tòa; vật của chính đảo tốn khi nâng: loại (TlCost.Kind), mã, số mỗi cấp (null là không có)
    /// </summary>
    public sealed class TlToaDef { public string Id, Name, Tranh, OwnKind, OwnId; public double MinLvl, OwnN; }

    /// <summary>
    /// Một dòng chi phí nâng tòa: loại (lt nguyên khí, iron tinh thiết, lsk linh thạch khóa, ore khoáng trong kho, herb dược liệu trong kho
    /// mọi bậc, sv sản vật trong kho), mã (khoáng, cây, sản vật), số lượng
    /// </summary>
    public sealed class TlCost { public string Kind, Id; public double N; }

    /// <summary>Một cảnh của Lõi thế giới (5 cấp): tên, số ô ruộng, chỗ trong Linh thú viên, linh dân tối đa; vật phẩm mốc để lên cảnh này</summary>
    public sealed class TlRealmDef { public string Name; public int Plots, Beasts, Disciples; public TlMile[] Mile; }

    /// <summary>
    /// Một dòng vật phẩm mốc khi lên cảnh: loại (iron tinh thiết, lsk linh thạch khóa, mat món hàng trong túi theo id Ngự Các, gear trang bị
    /// trong túi từ phẩm chất Q và cấp MinLvl), số lượng. Vật phẩm mốc bị luyện hóa mất
    /// </summary>
    public sealed class TlMile { public string Kind, Id; public int Q; public double MinLvl, N; }

    /// <summary>
    /// Linh thú nuôi ở Linh thú viên: giá con non, số ngày ăn no thì trưởng thành, khẩu phần Thanh Linh Thảo mỗi ngày, trưởng thành rồi cứ
    /// Every ngày ăn no ra một sản vật Good, Dung ngày ra một Linh Phì
    /// </summary>
    public sealed class TlBeastDef { public string Id, Name, Good, Hide; public int Grow, Eat, Every, Dung; public double Price; }

    /// <summary>
    /// Sản vật của linh thú: giá bán; làm dẫn dược lúc khai lò thì cộng tỷ lệ thành, điểm phẩm (cả hai bằng 0 là không làm dẫn dược); Art là
    /// sản vật có tranh để mượn tạm
    /// </summary>
    public sealed class TlGoodDef { public string Id, Name, Art, Lore; public double Price, Rate, Pts; }

    /// <summary>Khoáng thạch ở mỏ linh khoáng: cấp Lõi mở loại khoáng này, giá bán (nguyên khí)</summary>
    public sealed class TlOreDef { public string Id, Name, Alt, Lore; public double MinLvl, Price; }

    /// <summary>
    /// Một lò của Khí Phường: loại khoáng dùng, cấp Lõi mở, số ngày chế, số khoáng, số da lông (món giáp; vũ khí không cần da lông mà thêm
    /// FORGE_WEAPON_ORE khoáng), xác suất gốc từng phẩm chất theo thứ tự Thường, Tốt, Hiếm, Cực phẩm, Thần binh (phần trăm, độ dài là trần
    /// phẩm chất của lò)
    /// </summary>
    public sealed class TlForgeDef { public string Ore, Name; public double MinLvl; public int Days, OreN, HideN; public double[] Q; }

    /// <summary>
    /// Một loại hàng ủy thác có thể đòi: loại (herb dược liệu, pill đan, sv sản vật), mã món, bậc hay phẩm tối thiểu cao nhất có thể đòi,
    /// số lượng nhỏ nhất, lớn nhất
    /// </summary>
    public sealed class TlOrderKind { public string Kind, Item; public int MaxMin, NMin, NMax; }

    /// <summary>
    /// Thời tiết một ngày: xác suất; hệ số sâu bệnh, hệ số trộm; tuổi cây đang lớn cộng thêm; Dry là nắng hạn (ô không có linh dân trồng trọt chăm
    /// thì cây đang lớn không lớn hôm đó)
    /// </summary>
    public sealed class TlWeatherDef { public string Id, Name, Desc; public double P, PestK, TheftK, Grow; public bool Dry; }

    /// <summary>Một món khách hư không có thể bày: loại (seed hạt, beast linh thú non, recipe đan phương, buy thu mua), mã, hệ số giá, số lượng</summary>
    public sealed class TlOfferKind { public string Kind, Item; public double PriceK; public int NMin, NMax, Min; }

    /// <summary>Một thần thông bị động (Khai ngộ): tên, khóa tác dụng, tác dụng mỗi cấp, chữ mô tả tác dụng, lời dẫn</summary>
    public sealed class TlThanDef { public string Id, Name, Effect, Desc, Lore; public double Per; }

    /// <summary>Công việc của linh dân</summary>
    public sealed class TlJobDef { public string Id, Name, Desc; }
    /// <summary>Kỹ năng bị động của linh thú: id, việc, tên, công dụng, lời dẫn (giao-dien/linh-thu.md mục 4), cấp mở; icon là kn_&lt;việc&gt;_&lt;cấp&gt;</summary>
    public sealed class TlPerkDef { public string Id, Job, Name, Desc, Lore; public int Lvl; }

    public static class TheLuc
    {
        /* ---------- Nền chung (mục 2) ---------- */
        /// <summary>Giây chơi thực của một ngày Tiểu Thế Giới (seconds_per_day); chơi thử thấy chậm thì chỉnh số này trước</summary>
        public const double SECONDS_PER_DAY = 60;
        public const int MONTH_DAYS = 30;
        /// <summary>Mở từ cấp nhân vật này (chủ dự án chốt 24/12/2026), nhận khởi đầu: nguyên khí, hạt, lò cấp 1, nghề cấp 1, Tiểu Thế Giới cấp 1</summary>
        public const double OPEN_LVL = 10, START_LT = 100;
        public const string START_SEED = "thanh_linh_thao";
        public const int START_SEEDS = 5;
        /// <summary>
        /// Phiên bản khối dữ liệu trong save (the_luc.phien_ban); 2 thêm Linh thú viên, Linh Phì, ủy thác, tay nghề linh dân; 3 đổi thành Tiểu Thế
        /// Giới (cấp Thế Lực 1, 2, 3 thành Lõi cấp 1, 3, 5; thưởng đơn ủy thác thành bản nguyên); 4 thêm phần đan đã dùng (Pill, Ngo, TuViDay, TuViN); 5 thêm Khí Phường (Forge, Made); 6 thêm Khai ngộ (Than, Manh, Slots, Rolls,
        /// RollDay, RollBuy) và cờ đã xem màn mở đầu (Seen); 7 chăm chỉ, cấp linh dân, tự cho ăn; 8 linh dân thành linh thú (loài Kind, tên theo loài);
        /// 9 cấp từng tòa (Toa) và tòa đang nâng (Build), lò Đan phòng gộp vào cấp Đan phòng (Furnace chỉ còn để đọc save cũ); 10 công tắc
        /// linh thú tự giao đơn ủy thác (AutoGive, mặc định bật)
        /// </summary>
        public const double STATE_V = 10;
        /// <summary>Số ngày nhật ký giữ lại</summary>
        public const int LOG_DAYS = 30;

        /* ---------- Linh Điền (mục 3) ---------- */
        public static readonly TlCropDef[] CROPS =
        {
            new TlCropDef { Id = "thanh_linh_thao", Name = "Thanh Linh Thảo", Ripe = 3, Yield = 3, Seed = 5, Price = 4 },
            new TlCropDef { Id = "tu_linh_hoa", Name = "Tụ Linh Hoa", Ripe = 5, Yield = 2, Seed = 15, Price = 15 },
            new TlCropDef { Id = "truc_co_qua", Name = "Trúc Cơ Quả", Ripe = 10, Yield = 1, Seed = 60, Price = 100 },
            // Cây mở theo cảnh: tên, tên cũ ở dòng nhỏ, lời dẫn của agent thiết kế (giao-dien/tieu-the-gioi.md mục 6)
            new TlCropDef { Id = "huyet_sam", Name = "Sâm Đỏ Mặt", Alt = "Huyết Sâm", Lore = "Củ sâm hay ngượng. Càng khen càng đỏ, càng đỏ càng đắt.", Ripe = 6, Yield = 2, Seed = 40, Price = 35, MinLvl = 11 },
            new TlCropDef { Id = "kim_cot_thao", Name = "Cỏ Chống Gậy", Alt = "Kim Cốt Thảo", Lore = "Cỏ già lưng còng mà xương cứng hơn người hái.", Ripe = 8, Yield = 2, Seed = 80, Price = 70, MinLvl = 16 },
            new TlCropDef { Id = "long_nha_qua", Name = "Quả Răng Sữa", Alt = "Long Nha Quả", Lore = "Hình răng rồng con. Rồng mẹ đang đi tìm.", Ripe = 12, Yield = 1, Seed = 200, Price = 220, MinLvl = 16 },
            new TlCropDef { Id = "ngo_dao_qua", Name = "Bồ Đề Biết Tuốt", Alt = "Ngộ Đạo Quả", Lore = "Hỏi gì cũng rụng một lá. Hỏi nhiều quá thì trụi.", Ripe = 30, Yield = 1, Seed = 3000, Price = 2500, MinLvl = 46 },
        };
        public static TlCropDef Crop(string id) { if (id == null) return null; foreach (var c in CROPS) if (c.Id == id) return c; return null; }

        /// <summary>Bốn bậc dược liệu theo thứ tự: Thường, Lâu Năm, Trân Phẩm, Linh Dược</summary>
        public static readonly TlGradeDef[] GRADES =
        {
            new TlGradeDef { Name = "Thường", From = 1, PriceK = 1, QualPts = 0 },
            new TlGradeDef { Name = "Lâu Năm", From = 3, PriceK = 2.5, QualPts = 10 },
            new TlGradeDef { Name = "Trân Phẩm", From = 10, PriceK = 6, QualPts = 25 },
            new TlGradeDef { Name = "Linh Dược", From = 30, PriceK = 15, QualPts = 40 },
        };
        /// <summary>Bậc (0..3) của cây tuổi age, ngày chín ripe; cây chưa chín tính bậc Thường</summary>
        public static int GradeOf(double age, int ripe)
        {
            int g = 0; for (int i = 0; i < GRADES.Length; i++) if (age >= GRADES[i].From * ripe) g = i;
            return g;
        }

        /// <summary>Sâu bệnh mỗi ngày với cây đang lớn; quá PEST_DIE ngày không chữa thì cây chết, mất hết (chủ dự án sửa 24/12/2026)</summary>
        public const double PEST_P = 0.03;
        public const int PEST_DIE = 3;
        /// <summary>Trộm mỗi ngày với cây từ bậc THEFT_GRADE (Lâu Năm), mỗi lứa một lần; mất nửa sản lượng làm tròn lên, để lại ít nhất 1</summary>
        public const double THEFT_P = 0.02;
        public const int THEFT_GRADE = 1;
        /// <summary>Sản lượng còn lại sau khi bị trộm</summary>
        public static int AfterTheft(int yield) => Math.Max(1, yield - (int)Math.Ceiling(yield / 2.0));

        /* ---------- Luyện Đan (mục 4) ---------- */
        public static readonly TlRecipeDef[] RECIPES =
        {
            new TlRecipeDef { Id = "hoi_khi_dan", Name = "Hồi Khí Đan", Tier = 1, Main = I("thanh_linh_thao", 3), Others = new TlIngr[0], Days = 1, Out = 3, Price = 8, Buy = 0, Gift = 3, Use = "mp" },
            // Tụ Linh Đan có từ đầu vì đã là đan thưởng linh dân (bảng mục 5 ghi mở ở Linh Vực); dùng cho nhân vật thì cộng hồi nội lực
            new TlRecipeDef { Id = "tu_linh_dan", Name = "Đan Hút Sương", Alt = "Tụ Linh Đan", Lore = "Dậy từ canh tư hứng sương nén lại thành viên. Uống vào ợ ra mây, trời quang cũng có mưa lất phất trên đầu.", Tier = 2, Main = I("tu_linh_hoa", 2), Others = new[] { I("thanh_linh_thao", 1) }, Days = 2, Out = 2, Price = 30, Buy = 200, Gift = 8, Use = "stat", Stat = "mpReg" },
            new TlRecipeDef { Id = "truc_co_dan", Name = "Trúc Cơ Đan", Tier = 4, Main = I("truc_co_qua", 1), Others = new[] { I("tu_linh_hoa", 2), I("thanh_linh_thao", 2) }, Days = 5, Out = 1, Price = 300, Buy = 1500, Gift = 25 },
            new TlRecipeDef { Id = "tu_vi_dan", Name = "Tu Vi Đan", Lore = "Mười năm khổ luyện gói gọn trong một viên, vị như đất. Sư phụ bảo uống thế là ăn gian, rồi hỏi còn viên nào không.", Tier = 1, Main = I("thanh_linh_thao", 4), Others = new[] { I("tu_linh_hoa", 1) }, Days = 2, Out = 2, Price = 20, Buy = 300, Gift = 4, Use = "xp", CucLvl = 26 },
            new TlRecipeDef { Id = "huyet_khi_dan", Name = "Đan Ăn Khỏe", Alt = "Huyết Khí Đan", Lore = "Uống xong đói gấp đôi. Máu dày thêm, ví mỏng đi, chủ quán cơm đầu ngõ coi ngươi như người nhà.", Tier = 3, Main = I("huyet_sam", 2), Others = new[] { I("thanh_linh_thao", 2) }, Days = 3, Out = 2, Price = 90, Buy = 1200, Gift = 10, MinLvl = 11, Use = "stat", Stat = "hp" },
            new TlRecipeDef { Id = "nguyen_khi_dan", Name = "Đan Hít Sâu", Alt = "Nguyên Khí Đan", Lore = "Hít một hơi dài ba khắc, cả phòng thấy ngột. Nhớ thở ra, tháng trước có người quên mà bay mất dép.", Tier = 3, Main = I("tu_linh_hoa", 3), Others = new[] { I("huyet_sam", 1) }, Days = 3, Out = 2, Price = 90, Buy = 1200, Gift = 10, MinLvl = 11, Use = "stat", Stat = "mp" },
            new TlRecipeDef { Id = "duong_huyet_dan", Name = "Đan Ngủ Ngon", Alt = "Dưỡng Huyết Đan", Lore = "Vết thương lành trong lúc ngáy. Hàng xóm không bị thương nhưng sáng ra trông mệt hơn ngươi.", Tier = 3, Main = I("huyet_sam", 1), Others = new[] { I("tu_linh_hoa", 2) }, Days = 3, Out = 2, Price = 80, Buy = 1000, Gift = 10, MinLvl = 11, Use = "stat", Stat = "hpReg" },
            new TlRecipeDef { Id = "kim_cot_dan", Name = "Đan Gặm Đá", Alt = "Kim Cốt Đan", Lore = "Xương cứng như đá, răng cứng hay không phải cắn mới biết. Viên trong hình là của người thử trước ngươi.", Tier = 5, Main = I("kim_cot_thao", 2), Others = new[] { I("huyet_sam", 1) }, Days = 4, Out = 2, Price = 200, Buy = 3000, Gift = 15, MinLvl = 16, Use = "stat", Stat = "pdef" },
            new TlRecipeDef { Id = "ho_tam_dan", Name = "Đan Hết Hồi Hộp", Alt = "Hộ Tâm Đan", Lore = "Tim đập đều đặn, kể cả lúc nhìn giá sửa đồ. Đừng uống trước khi tỏ tình, người ta tưởng ngươi không thật lòng.", Tier = 5, Main = I("kim_cot_thao", 2), Others = new[] { I("tu_linh_hoa", 2) }, Days = 4, Out = 2, Price = 200, Buy = 3000, Gift = 15, MinLvl = 16, Use = "stat", Stat = "mdef" },
            new TlRecipeDef { Id = "long_luc_dan", Name = "Đan Vật Trâu", Alt = "Long Lực Đan", Lore = "Sức vật ngã một con trâu. Trâu không đồng ý thử, nên con số ghi trên nhãn là do người bán tự đoán.", Tier = 6, Main = I("long_nha_qua", 1), Others = new[] { I("huyet_sam", 2) }, Days = 5, Out = 1, Price = 400, Buy = 5000, Gift = 20, MinLvl = 16, Use = "stat", Stat = "patk" },
            new TlRecipeDef { Id = "than_niem_dan", Name = "Đan Nhớ Dai", Alt = "Thần Niệm Đan", Lore = "Nhớ hết khẩu quyết, nhớ luôn ai nợ mình ba đồng từ năm lên bảy. Từ ngày có đan này, bạn bè ít ghé hẳn.", Tier = 6, Main = I("long_nha_qua", 1), Others = new[] { I("tu_linh_hoa", 3) }, Days = 5, Out = 1, Price = 400, Buy = 5000, Gift = 20, MinLvl = 16, Use = "stat", Stat = "matk" },
            // Ngộ Đạo Đan: chỉ thành khi mẻ đạt Cực phẩm và qua thêm Rare (5%, 2%, 1%); ra luôn ở phẩm Cực
            new TlRecipeDef { Id = "tieu_ngo_dao_dan", Name = "Tiểu Ngộ Đạo Đan", Lore = "Nuốt vào bỗng hiểu ra nhiều điều, quên một nửa sau bữa trưa. Nửa còn lại là chuyện nhà người khác.", Tier = 8, Main = I("ngo_dao_qua", 1), Others = new[] { I("long_nha_qua", 2), I("kim_cot_thao", 2) }, Days = 10, Out = 1, Price = 20000, Buy = 30000, Gift = 50, MinLvl = 46, Use = "pts", Pts = 1, Rare = 0.05 },
            new TlRecipeDef { Id = "dai_ngo_dao_dan", Name = "Đại Ngộ Đạo Đan", Lore = "Hiểu hết đạo trời, trừ khoản vì sao lò cứ nổ đúng lúc sắp xong. Người luyện ra nó cũng muốn biết.", Tier = 9, Main = I("ngo_dao_qua", 2), Others = new[] { I("long_nha_qua", 3), I("truc_co_qua", 3) }, Days = 15, Out = 1, Price = 60000, Buy = 80000, Gift = 80, MinLvl = 51, Use = "pts", Pts = 2, Rare = 0.02 },
            new TlRecipeDef { Id = "thien_ngo_dao_dan", Name = "Thiên Ngộ Đạo Đan", Lore = "Trời ngộ ra trước, ngươi chỉ xin ké một viên. Uống xong nhìn đâu cũng thấy đạo, nhìn giá mẻ sau thì tỉnh lại ngay.", Tier = 10, Main = I("ngo_dao_qua", 3), Others = new[] { I("long_nha_qua", 5), I("truc_co_qua", 5) }, Days = 20, Out = 1, Price = 200000, Buy = 200000, Gift = 100, MinLvl = 56, Use = "pts", Pts = 3, Rare = 0.01 },
        };
        static TlIngr I(string crop, int n) => new TlIngr { Crop = crop, N = n };
        public static TlRecipeDef Recipe(string id) { if (id == null) return null; foreach (var r in RECIPES) if (r.Id == id) return r; return null; }

        public static readonly TlFireDef[] FIRES =
        {
            new TlFireDef { Id = "van", Name = "Văn hỏa", Rate = 10, Pts = 0 },
            new TlFireDef { Id = "vo", Name = "Võ hỏa", Rate = -15, Pts = 20 },
        };
        public static TlFireDef Fire(string id) { foreach (var f in FIRES) if (f.Id == id) return f; return null; }

        /// <summary>tỷ lệ = RATE_BASE + RATE_PER_LVL × (cấp nghề − cấp đan) + hỏa hầu + thưởng lò + thưởng phụ luyện, kẹp RATE_MIN..RATE_MAX</summary>
        public const double RATE_BASE = 50, RATE_PER_LVL = 5, RATE_MIN = 5, RATE_MAX = 95;
        /// <summary>điểm phẩm = ngẫu nhiên(1..QUAL_ROLL) + QUAL_PER_LVL × cấp nghề + điểm hỏa hầu + điểm bậc chủ dược</summary>
        public const int QUAL_ROLL = 100;
        public const double QUAL_PER_LVL = 2;
        /// <summary>Bốn phẩm theo thứ tự: Hạ, Trung, Thượng, Cực</summary>
        public static readonly TlQualDef[] QUALS =
        {
            new TlQualDef { Name = "Hạ phẩm", From = 0, PriceK = 1, EffK = 1 },
            new TlQualDef { Name = "Trung phẩm", From = 60, PriceK = 1.5, EffK = 1.25 },
            new TlQualDef { Name = "Thượng phẩm", From = 90, PriceK = 2.5, EffK = 1.6 },
            new TlQualDef { Name = "Cực phẩm", From = 115, PriceK = 5, EffK = 2 },
        };
        public static int QualOf(double pts) { int q = 0; for (int i = 0; i < QUALS.Length; i++) if (pts >= QUALS[i].From) q = i; return q; }

        /// <summary>Kinh nghiệm luyện đan: mỗi mẻ EXP_PER_TIER × cấp đan, thất bại nhận EXP_FAIL_K; lên cấp cần EXP_NEED × cấp hiện tại, tối đa CRAFT_MAX</summary>
        public const double EXP_PER_TIER = 10, EXP_FAIL_K = 0.5, EXP_NEED = 50;
        public const int CRAFT_MAX = 10;
        public static readonly TlFurnaceDef[] FURNACES =
        {
            new TlFurnaceDef { Lvl = 1, Bonus = 0, Price = 0 },
            new TlFurnaceDef { Lvl = 2, Bonus = 5, Price = 800 },
            new TlFurnaceDef { Lvl = 3, Bonus = 10, Price = 4000 },
        };
        /// <summary>Hồi Khí Đan: phần nội lực tối đa hồi lại (nhân hệ số hiệu quả của phẩm)</summary>
        public const double MP_RESTORE = 0.3;

        /* ---------- Công dụng của đan với nhân vật (tieu-the-gioi.md mục 5, mức "vừa") ---------- */
        /// <summary>
        /// Tám đan Sinh lực, Thể chất cộng vĩnh viễn STAT_PCT theo phẩm (Hạ, Trung, Thượng, Cực) vào chỉ số cuối cùng của nhân vật; mỗi chỉ số
        /// tối đa PILL_CAP. Khóa chỉ số và tên hiển thị theo PILL_STATS
        /// </summary>
        public static readonly double[] STAT_PCT = { 0.001, 0.0015, 0.0025, 0.005 };
        public const double PILL_CAP = 0.10;
        public static readonly (string key, string name)[] PILL_STATS =
        {
            ("hp", "sinh lực tối đa"), ("mp", "nội lực tối đa"), ("hpReg", "hồi sinh lực"), ("mpReg", "hồi nội lực"),
            ("pdef", "ngoại phòng"), ("mdef", "nội phòng"), ("patk", "ngoại công"), ("matk", "nội công"),
        };
        public static string PillStatName(string key) { foreach (var (k, n) in PILL_STATS) if (k == key) return n; return key; }
        /// <summary>Tu Vi Đan: XP_PCT theo phẩm của kinh nghiệm cần để qua cấp đang đứng; tối đa TUVI_DAY viên mỗi ngày thật (GMT+7)</summary>
        public static readonly double[] XP_PCT = { 0.005, 0.01, 0.02, 0.04 };
        public const int TUVI_DAY = 10;
        /// <summary>
        /// Ngộ Đạo Đan giới hạn theo số viên mỗi nhân vật (chủ dự án chốt 29/12/2026, thay trần tổng 30 điểm cũ): Tiểu (+1 điểm) tối đa NGO_TIEU_MAX
        /// viên, Đại (+2) tối đa NGO_DAI_MAX viên, Thiên (+3) không giới hạn
        /// </summary>
        public const double NGO_TIEU_MAX = 100, NGO_DAI_MAX = 500;
        public const string NGO_TIEU = "tieu_ngo_dao_dan", NGO_DAI = "dai_ngo_dao_dan", NGO_THIEN = "thien_ngo_dao_dan";
        /// <summary>Số viên tối đa của một loại Ngộ Đạo Đan; 0 là không giới hạn (Thiên, đan khác)</summary>
        public static double NgoCap(string recipe) => recipe == NGO_TIEU ? NGO_TIEU_MAX : recipe == NGO_DAI ? NGO_DAI_MAX : 0;
        /// <summary>Số viên Ngộ Đạo Đan loại recipe nhân vật đã dùng (TlState.NgoTieu, NgoDai, NgoThien; save cũ thiếu trường thì 0)</summary>
        public static double NgoUsed(LacKiem.Sim.TlState t, string recipe) => t == null ? 0 : recipe == NGO_TIEU ? t.NgoTieu : recipe == NGO_DAI ? t.NgoDai : recipe == NGO_THIEN ? t.NgoThien : 0;
        /// <summary>Cộng một viên vào bộ đếm của loại recipe</summary>
        public static void NgoCount(LacKiem.Sim.TlState t, string recipe)
        {
            if (recipe == NGO_TIEU) t.NgoTieu++; else if (recipe == NGO_DAI) t.NgoDai++; else if (recipe == NGO_THIEN) t.NgoThien++;
        }
        /// <summary>Lời giới hạn số viên của một loại Ngộ Đạo Đan (dòng công dụng)</summary>
        static string NgoLimit(TlRecipeDef rd) { double cap = NgoCap(rd.Id); return cap > 0 ? $"mỗi nhân vật dùng tối đa {LacKiem.Core.Js.Grp(cap)} viên {rd.Name}" : $"{rd.Name} không giới hạn số viên"; }

        /* ---------- Lõi thế giới (tieu-the-gioi.md mục 2, 3, 4) ---------- */
        /// <summary>Cấp Lõi tối đa, số cấp mỗi cảnh</summary>
        public const int CORE_MAX = 60, REALM_SIZE = 5;
        static TlMile Iron(double n) => new TlMile { Kind = "iron", N = n };
        static TlMile Lsk(double n) => new TlMile { Kind = "lsk", N = n };
        static TlMile Mat(string id, double n) => new TlMile { Kind = "mat", Id = id, N = n };
        static TlMile Gear(int q, double n, double minLvl = 0) => new TlMile { Kind = "gear", Q = q, MinLvl = minLvl, N = n };
        /// <summary>
        /// 12 cảnh (tên tạm chờ agent thiết kế) theo thứ tự; Mile là vật phẩm mốc để lên cảnh đó (cảnh đầu không có). Ô ruộng 4, 8, 12, 16, 20,
        /// 24 ở sáu cảnh đầu, rồi từ Trung Thiên mỗi cảnh thêm một luống 6 ô tới 60 (chủ dự án duyệt 28/12/2026, tieu-the-gioi.md mục 11)
        /// </summary>
        public static readonly TlRealmDef[] REALMS =
        {
            new TlRealmDef { Name = "Hỗn Độn", Plots = 4, Beasts = 2, Disciples = 2, Mile = new TlMile[0] },
            new TlRealmDef { Name = "Sơ Khai", Plots = 8, Beasts = 4, Disciples = 3, Mile = new[] { Iron(3000), Lsk(100) } },
            new TlRealmDef { Name = "Linh Vực", Plots = 12, Beasts = 6, Disciples = 4, Mile = new[] { Iron(10000), Mat("vo_ngan_thuy", 1), Gear(2, 1, 30) } },
            new TlRealmDef { Name = "Động Thiên", Plots = 16, Beasts = 6, Disciples = 5, Mile = new[] { Iron(30000), Mat("vo_ngan_thuy", 2), Gear(3, 1) } },
            new TlRealmDef { Name = "Phúc Địa", Plots = 20, Beasts = 8, Disciples = 6, Mile = new[] { Mat("nu_oa_tinh_thach", 1), Gear(3, 3) } },
            new TlRealmDef { Name = "Tiểu Thiên", Plots = 24, Beasts = 8, Disciples = 7, Mile = new[] { Mat("nu_oa_tinh_thach", 3), Mat("loi_luan_hoi", 1) } },
            new TlRealmDef { Name = "Trung Thiên", Plots = 30, Beasts = 10, Disciples = 8, Mile = new[] { Mat("nu_oa_tinh_thach", 5), Mat("loi_luan_hoi", 2), Gear(4, 1) } },
            new TlRealmDef { Name = "Đại Thiên", Plots = 36, Beasts = 10, Disciples = 9, Mile = new[] { Mat("nu_oa_tinh_thach", 8), Mat("loi_luan_hoi", 3), Gear(4, 2) } },
            new TlRealmDef { Name = "Huyền Hoàng", Plots = 42, Beasts = 12, Disciples = 10, Mile = new[] { Mat("nu_oa_tinh_thach", 12), Mat("loi_luan_hoi", 5), Gear(4, 3) } },
            new TlRealmDef { Name = "Thái Hư", Plots = 48, Beasts = 12, Disciples = 10, Mile = new[] { Mat("nu_oa_tinh_thach", 20), Mat("loi_luan_hoi", 8), Gear(4, 5) } },
            new TlRealmDef { Name = "Hồng Mông", Plots = 54, Beasts = 12, Disciples = 11, Mile = new[] { Mat("nu_oa_tinh_thach", 30), Mat("loi_luan_hoi", 12), Gear(4, 8) } },
            new TlRealmDef { Name = "Vô Cực", Plots = 60, Beasts = 12, Disciples = 12, Mile = new[] { Mat("nu_oa_tinh_thach", 50), Mat("loi_luan_hoi", 20), Gear(4, 12) } },
        };
        /// <summary>Số thứ tự cảnh (0..11) của cấp Lõi lvl</summary>
        public static int RealmIdx(double lvl) => Math.Max(0, Math.Min(REALMS.Length - 1, ((int)lvl - 1) / REALM_SIZE));
        /// <summary>Cảnh của cấp Lõi lvl (số ô ruộng, chỗ nuôi, linh dân tối đa theo cảnh)</summary>
        public static TlRealmDef Realm(double lvl) => REALMS[RealmIdx(lvl)];
        /// <summary>Số thứ tự cảnh (1..12) của cấp Lõi lvl</summary>
        public static int Canh(double lvl) => RealmIdx(lvl) + 1;
        /// <summary>Cỡ đảo trên map Tiểu Thế Giới bản 2 (chủ dự án duyệt 28/12/2026): cỡ 1 ở cảnh 1, cỡ 2 ở cảnh 2 tới 8, cỡ 3 ở cảnh 9 tới 12</summary>
        public static int IsleSize(double lvl) { int c = Canh(lvl); return c <= 1 ? 1 : c <= 8 ? 2 : 3; }
        /// <summary>Bản nguyên, nguyên khí để Lõi lên từ cấp n lên n + 1: 50 × n², 100 × n^1,5 (làm tròn lên)</summary>
        public static double CoreBn(double n) => 50 * n * n;
        public static double CoreNk(double n) => Math.Ceiling(100 * Math.Pow(n, 1.5));
        /// <summary>Từ cấp n lên n + 1 là lên cảnh mới (cần vật phẩm mốc của cảnh sau)</summary>
        public static bool CoreMile(double n) => n % REALM_SIZE == 0 && n < CORE_MAX;
        /// <summary>Tên một cấp Lõi: "Hỗn Độn tầng 3"</summary>
        public static string CoreName(double lvl) => Realm(lvl).Name + " tầng " + (((int)lvl - 1) % REALM_SIZE + 1);

        /// <summary>
        /// Luyện hóa ra bản nguyên: trang bị = cấp món × REFINE_Q[phẩm chất] × (1 + REFINE_PLUS × cường hóa); dược liệu, đan, sản vật trong kho
        /// = giá bán × REFINE_STORE_K (làm tròn xuống). Giao đơn ủy thác thưởng bản nguyên ORDER_BN_K lần công thức uy vọng cũ
        /// </summary>
        public static readonly double[] REFINE_Q = { 1, 3, 10, 40, 200 };
        public const double REFINE_PLUS = 0.1, REFINE_STORE_K = 0.5, ORDER_BN_K = 10;
        /// <summary>Chủ dự án 28/12/2026: luyện hóa (phân giải) trang bị trong Tiểu Thế Giới còn được nguyên khí theo phẩm chất: Cực phẩm (tím) 5, Thần binh (vàng) 15 mỗi món</summary>
        public static readonly double[] REFINE_NK = { 0, 0, 0, 5, 15 };
        public static double RefineNk(LacKiem.Core.Item it) => it == null ? 0 : REFINE_NK[(int)Math.Max(0, Math.Min(REFINE_NK.Length - 1, it.Q))];
        public static double RefineValue(LacKiem.Core.Item it) => it == null ? 0 : Math.Floor(Math.Max(1, it.Lvl) * REFINE_Q[(int)Math.Max(0, Math.Min(REFINE_Q.Length - 1, it.Q))] * (1 + REFINE_PLUS * Math.Max(0, it.Plus)));

        /// <summary>Bản nguyên (trước là uy vọng): luyện thành 1 mẻ, cộng thêm khi ra Thượng phẩm, Cực phẩm; hóa sinh một linh dân</summary>
        public const double UY_BREW = 1, UY_THUONG = 3, UY_CUC = 10, UY_RECRUIT = 5;

        /// <summary>
        /// Chỉ số linh dân: linh căn, ngộ tính, thể lực ngẫu nhiên STAT_MIN..STAT_MAX; chăm chỉ ban đầu, tối đa, mốc cảnh báo. Chăm chỉ thay
        /// trung thành từ 25/12/2026 (tên LOYAL và trường Loyal của save giữ nguyên)
        /// </summary>
        public const int STAT_MIN = 20, STAT_MAX = 80;
        public const double LOYAL_START = 60, LOYAL_MAX = 100, LOYAL_WARN = 20;
        /// <summary>
        /// Chăm chỉ (chủ dự án 25/12/2026): linh dân không bao giờ bỏ đi; mỗi ngày làm việc trừ DILIGENT_WORK, thiếu lương trừ WAGE_MISS; về 0
        /// thì lười biếng (ở lại nhưng không làm việc, không luyện tay nghề, không lên cấp). Cho ăn (FEED), thưởng đan, đáp ứng tâm nguyện
        /// thì hồi. Tự cho ăn (TlState.AutoFeed): mỗi ngày con nào dưới AUTO_FEED_AT thì ăn một món giá bán thấp nhất trong Kho
        /// </summary>
        public const double DILIGENT_WORK = 2, AUTO_FEED_AT = 50;
        /// <summary>Món ăn của linh dân và chăm chỉ hồi mỗi món: cây (mọi bậc, khóa HerbKey) hay sản vật (Good, khóa GoodKey)</summary>
        public static readonly (string Id, bool Good, double Val)[] FEED =
        {
            ("thanh_linh_thao", false, 5), ("tu_linh_hoa", false, 12), ("huyet_sam", false, 20), ("kim_cot_thao", false, 25),
            ("truc_co_qua", false, 30), ("long_nha_qua", false, 40), ("ke_noan", true, 15), ("loc_nhung", true, 40),
        };
        /// <summary>Chăm chỉ một món trong kho hồi khi cho ăn; 0 là không ăn được</summary>
        public static double FeedVal(string key)
        {
            if (key == null) return 0;
            if (key.StartsWith("sv_")) { string id = key.Substring(3); foreach (var f in FEED) if (f.Good && f.Id == id) return f.Val; return 0; }
            var (cid, n) = Split(key); if (n < 0) return 0;
            foreach (var f in FEED) if (!f.Good && f.Id == cid) return f.Val;
            return 0;
        }
        /// <summary>
        /// Cấp linh dân (chủ dự án 25/12/2026): 1 tới LV_MAX; mỗi ngày làm việc +1 kinh nghiệm, cấp n lên n + 1 cần LV_EXP_K × n; mỗi cấp
        /// trên 1 thêm LV_BONUS cơ hội ra thêm 1 khi thu hoạch, hái thuốc, đào khoáng, nhặt sản vật. Kỹ năng bị động mở ở cấp 5, 10, 15, 20
        /// làm ở vòng sau
        /// </summary>
        public const double LV_MAX = 20, LV_EXP_K = 10, LV_BONUS = 0.03;
        public static double LvNeed(double lvl) => LV_EXP_K * lvl;
        public static double LvBonus(double lvl) => LV_BONUS * Math.Max(0, lvl - 1);
        /// <summary>
        /// Kỹ năng bị động (chủ dự án duyệt khung 4 mốc ngày 25/12/2026): mỗi việc bốn kỹ năng mở ở cấp 5, 10, 15, 20; chỉ có tác dụng khi
        /// linh thú đang làm đúng việc đó, đổi việc thì dùng bộ của việc mới. Tên, lời dẫn của agent thiết kế (giao-dien/linh-thu.md mục 4);
        /// công dụng ghi số cụ thể, số liệu ở các hằng PERK_*
        /// </summary>
        public static readonly TlPerkDef[] PERKS =
        {
            new TlPerkDef { Id = "trong5", Job = "trong", Lvl = 5, Name = "Tiện Tay Cuốc Luôn", Desc = "Chăm thêm 1 ô ruộng", Lore = "Cuốc xong ô nhà mình, thấy ô bên cạnh ngứa mắt. Thế là cuốc luôn, không ai nhờ." },
            new TlPerkDef { Id = "trong10", Job = "trong", Lvl = 10, Name = "Hát Cho Cây Nghe", Desc = "Mỗi ngày ô mình chăm có 20% lớn thêm 1 ngày tuổi", Lore = "Hát dở tới mức cây phải lớn nhanh để được thu hoạch đi chỗ khác." },
            new TlPerkDef { Id = "trong15", Job = "trong", Lvl = 15, Name = "Hai Tay Hai Cuốc", Desc = "Chăm thêm 1 ô ruộng nữa", Lore = "Tay trái cuốc ô này, tay phải cuốc ô kia. Hỏi cầm bát cơm bằng gì thì nó chưa nghĩ tới." },
            new TlPerkDef { Id = "trong20", Job = "trong", Lvl = 20, Name = "Vét Tận Gốc", Desc = "Mỗi lần thu hoạch chắc chắn thêm 1", Lore = "Thu xong còn quay lại lật từng cục đất. Ruộng sạch tới mức giun cũng phải dọn nhà." },
            new TlPerkDef { Id = "hai5", Job = "hai", Lvl = 5, Name = "Ngã Có Bài Bản", Desc = "Tỉ lệ bị thương khi hái thuốc giảm một nửa", Lore = "Vẫn ngã đều như trước, chỉ khác là giờ biết chọn bụi mềm mà ngã." },
            new TlPerkDef { Id = "hai10", Job = "hai", Lvl = 10, Name = "Đường Tắt Của Ông Nội", Desc = "Mỗi 2 ngày một chuyến thay vì 3", Lore = "Ông nội dặn lối này đi nhanh hơn. Ông không dặn là phải bơi." },
            new TlPerkDef { Id = "hai15", Job = "hai", Lvl = 15, Name = "Mũi Ngửi Ra Hoa", Desc = "Tỉ lệ mang về Tụ Linh Hoa gấp đôi", Lore = "Đứng ở cổng ngửi được hoa trên đỉnh núi. Mùi chân mình thì chưa bao giờ ngửi thấy." },
            new TlPerkDef { Id = "hai20", Job = "hai", Lvl = 20, Name = "Nhổ Nhầm Ông Sâm", Desc = "Mỗi chuyến 10% mang về thêm 1 Huyết Sâm", Lore = "Tưởng củ cải nên nhổ. Củ cải mở mắt hỏi nhổ xong có biết trồng lại không." },
            new TlPerkDef { Id = "nuoi5", Job = "nuoi", Lvl = 5, Name = "Kể Chuyện Trừ Cơm", Desc = "Mỗi ngày mỗi con 20% không tốn khẩu phần", Lore = "Kể chuyện hay quá, đàn gà nghe quên cả ăn. Chuyện nào cũng kết thúc bằng nồi cháo." },
            new TlPerkDef { Id = "nuoi10", Job = "nuoi", Lvl = 10, Name = "Nhặt Không Sót Quả Nào", Desc = "Mỗi con thêm 20% cơ hội nhặt thêm 1 sản vật", Lore = "Gà vừa nhấc chân đã thấy quả trứng biến mất. Nó đang nghi ngờ chính mình." },
            new TlPerkDef { Id = "nuoi15", Job = "nuoi", Lvl = 15, Name = "Chải Lông Có Nghề", Desc = "Tỉ lệ ra da lông gấp rưỡi", Lore = "Chải tới đâu lông rụng tới đó. Con nai khen mát, rồi soi gương và im lặng." },
            new TlPerkDef { Id = "nuoi20", Job = "nuoi", Lvl = 20, Name = "Cơm Nắm Thúc Lớn", Desc = "Thú non lớn 2 ngày tuổi mỗi ngày", Lore = "Một nắm cơm, hai lời khen. Hôm trước còn là gà con, hôm sau đã đòi ra ở riêng." },
            new TlPerkDef { Id = "phu5", Job = "phu", Lvl = 5, Name = "Quạt Đều Tay", Desc = "Tỉ lệ thành công của mẻ đan +2%", Lore = "Quạt ba canh giờ không lệch một nhịp. Ngủ rồi mà tay vẫn quạt." },
            new TlPerkDef { Id = "phu10", Job = "phu", Lvl = 10, Name = "Lửa To Cho Nhanh", Desc = "Mẻ đan khai lò lúc có người này ngắn đi 1 ngày (ít nhất 1 ngày)", Lore = "Sách dạy lửa nhỏ ba ngày. Nó đọc sách bằng cách nhét sách vào lò." },
            new TlPerkDef { Id = "phu15", Job = "phu", Lvl = 15, Name = "Nếm Thử Không Chết", Desc = "Tỉ lệ thành công của mẻ đan +3% nữa", Lore = "Mẻ nào cũng nếm trước một miếng. Lưỡi đã đổi sang màu xanh, nó bảo hợp với lông." },
            new TlPerkDef { Id = "phu20", Job = "phu", Lvl = 20, Name = "Vét Đáy Lò", Desc = "Mẻ đan thành có 20% ra thêm 1 viên", Lore = "Người ta đổ lò là xong. Nó thò cả nửa mình vào trong, chui ra kèm một viên và ít muội." },
            new TlPerkDef { Id = "gac5", Job = "gac", Lvl = 5, Name = "Ho Một Tiếng", Desc = "Tỉ lệ bị trộm giảm 25%", Lore = "Nửa đêm ho một tiếng thật to. Trộm sợ thì ít, sợ lây ho thì nhiều." },
            new TlPerkDef { Id = "gac10", Job = "gac", Lvl = 10, Name = "Bắt Sâu Giờ Nghỉ", Desc = "Tỉ lệ ruộng bị sâu bệnh giảm 20%", Lore = "Đi tuần thấy con sâu nào cũng mời về đồn uống trà. Chưa con nào ra khỏi đồn." },
            new TlPerkDef { Id = "gac15", Job = "gac", Lvl = 15, Name = "Thức Thật Cả Đêm", Desc = "Tỉ lệ bị trộm giảm thêm 25%", Lore = "Đêm đầu tiên nó thức thật, cả đảo lo lắng tới hỏi thăm." },
            new TlPerkDef { Id = "gac20", Job = "gac", Lvl = 20, Name = "Khóa Cả Lối Mình Về", Desc = "Trộm không vào được ruộng", Lore = "Khóa kỹ tới mức trộm nản, chủ cũng nản. Chìa khóa nó cất ở bên trong." },
            new TlPerkDef { Id = "khai5", Job = "khai", Lvl = 5, Name = "Đội Nồi Vào Mỏ", Desc = "Tỉ lệ bị thương khi khai khoáng giảm một nửa", Lore = "Đá rơi xuống kêu keng một tiếng. Trưa về nồi vẫn nấu cơm được, hơi móp." },
            new TlPerkDef { Id = "khai10", Job = "khai", Lvl = 10, Name = "Đào Từ Phía Kia", Desc = "Mỗi ngày một chuyến thay vì 2", Lore = "Ai cũng đào từ ngoài vào. Nó hỏi sao không đào từ trong ra, và nó làm thật." },
            new TlPerkDef { Id = "khai15", Job = "khai", Lvl = 15, Name = "Giấu Một Cục Trong Má", Desc = "Mỗi chuyến thêm 1 khoáng", Lore = "Hỏi có giấu gì không thì nó lắc đầu, trong miệng kêu lạo xạo." },
            new TlPerkDef { Id = "khai20", Job = "khai", Lvl = 20, Name = "Nhặt Của Trời Rơi", Desc = "Mỗi chuyến 10% kèm 1 khoáng loại cao nhất đã mở", Lore = "Đang ngồi nghỉ thì khoáng quý rơi trúng đầu. Nó xin nghỉ thêm để thử vận may." },
            // Giao hàng (giao-dien/linh-thu.md mục 4, chủ dự án duyệt 30/12/2026); cấp 10 và 20 chỉ tính cho đơn linh thú giao
            new TlPerkDef { Id = "giao5", Job = "giao", Lvl = 5, Name = "Hẹn Mai Lại Mai", Desc = "Đơn ủy thác mới treo thêm 3 ngày mới hết hạn", Lore = "Khách hỏi bao giờ có hàng, nó bảo mai. Hỏi mai nào thì nó đã đi khuất." },
            new TlPerkDef { Id = "giao10", Job = "giao", Lvl = 10, Name = "Đứng Cười Chờ Thưởng", Desc = "Đơn nó giao được thêm 10% nguyên khí và bản nguyên", Lore = "Giao xong không về, cứ đứng cười. Khách thưởng thêm để nó đi chỗ khác cười." },
            new TlPerkDef { Id = "giao15", Job = "giao", Lvl = 15, Name = "Gõ Cửa Hỏi Đơn", Desc = "Đơn mới đến sau 1 ngày thay vì 2", Lore = "Gõ cửa hỏi nhà có thiếu gì không. Gõ tới lần thứ ba thì thiếu yên tĩnh, thế là có đơn." },
            new TlPerkDef { Id = "giao20", Job = "giao", Lvl = 20, Name = "Đếm Luôn Cả Hộp", Desc = "Món nào đơn đòi từ 3 trở lên thì thiếu 1 vẫn giao được, thưởng đủ", Lore = "Khách đặt năm, nó giao bốn. Đếm lại vẫn đủ năm, vì nó đếm luôn cả cái hộp." },
        };
        public static TlPerkDef Perk(string id) { foreach (var p in PERKS) if (p.Id == id) return p; return null; }
        /// <summary>Bốn kỹ năng của một việc theo cấp mở; việc Nghỉ không có</summary>
        public static List<TlPerkDef> PerksOf(string job) { var r = new List<TlPerkDef>(); foreach (var p in PERKS) if (p.Job == job) r.Add(p); return r; }
        /// <summary>
        /// Số liệu kỹ năng: cơ hội lớn thêm 1 ngày; hệ số tỉ lệ bị thương; chuyến hái, chuyến đào rút ngắn; cơ hội Huyết Sâm; cơ hội không tốn
        /// khẩu phần; cơ hội nhặt thêm; hệ số da lông; điểm thành công phụ lò; cơ hội thêm viên; hệ số trộm, sâu bệnh; cơ hội khoáng quý
        /// </summary>
        public const double PERK_GROW_P = 0.2, PERK_HURT_K = 0.5, PERK_SAM_P = 0.1, PERK_FREE_EAT_P = 0.2, PERK_GATHER_P = 0.2, PERK_HIDE_K = 1.5,
            PERK_HELP_5 = 2, PERK_HELP_15 = 3, PERK_PILL_P = 0.2, PERK_THEFT_K = 0.75, PERK_PEST_K = 0.8, PERK_ORE_P = 0.1;
        public const int PERK_HERB_DAYS = 2, PERK_MINE_DAYS = 1;
        /// <summary>
        /// Giao hàng: đơn mới treo thêm PERK_DUE_ADD ngày (giao5); đơn linh thú giao thêm PERK_GIVE_K nguyên khí và bản nguyên (giao10, cộng thẳng
        /// với phần của Bến Hư Không, làm tròn xuống một lần); đơn mới cách PERK_ORDER_GAP ngày (giao15); món đơn đòi từ PERK_SHORT_MIN trở lên
        /// thì thiếu PERK_SHORT vẫn giao (giao20)
        /// </summary>
        public const double PERK_GIVE_K = 0.1;
        public const int PERK_DUE_ADD = 3, PERK_ORDER_GAP = 1, PERK_SHORT_MIN = 3, PERK_SHORT = 1;
        /// <summary>
        /// Linh dân chờ hóa sinh ở Linh dân cư (docs/thiet-ke/tieu-the-gioi.md mục 1): số người, tự ra lượt mới sau mỗi CANDIDATE_DAYS ngày;
        /// muốn ra lượt mới sớm thì trả RerollFee nguyên khí, cảnh càng cao càng đắt. Chỉ số ba người cộng STAT_REALM mỗi cảnh (cả sàn và trần, trần
        /// tối đa 100), nên Lõi lên cảnh thì linh dân mới khá dần
        /// </summary>
        public const int CANDIDATES = 3, CANDIDATE_DAYS = 30, STAT_REALM = 2;
        public const double REROLL = 40;
        public static double RerollFee(double lvl) => REROLL * (1 + RealmIdx(lvl));
        public static int StatMin(double lvl) => STAT_MIN + STAT_REALM * RealmIdx(lvl);
        public static int StatMax(double lvl) => Math.Min(100, STAT_MAX + STAT_REALM * RealmIdx(lvl));
        /// <summary>Phí hóa sinh = 20 + tổng ba chỉ số đầu ÷ 5, làm tròn xuống</summary>
        public static double RecruitFee(double root, double wit, double body) => 20 + Math.Floor((root + wit + body) / 5);

        /// <summary>Lương mỗi ngày mỗi người; đủ lương WAGE_STREAK ngày liên tiếp +1 chăm chỉ, thiếu một ngày −WAGE_MISS</summary>
        public const double WAGE = 2, WAGE_UP = 1, WAGE_MISS = 5;
        public const int WAGE_STREAK = 5;
        /// <summary>Mỗi linh dân nhận một viên đan thưởng mỗi GIFT_DAYS ngày</summary>
        public const int GIFT_DAYS = 5;

        public static readonly TlJobDef[] JOBS =
        {
            new TlJobDef { Id = "trong", Name = "Trồng trọt", Desc = "Chăm 4 ô: chữa sâu, thu hoạch, gieo lại theo lệnh của ô" },
            new TlJobDef { Id = "hai", Name = "Hái thuốc", Desc = "Mỗi 3 ngày mang về Thanh Linh Thảo, có lúc kèm Tụ Linh Hoa" },
            new TlJobDef { Id = "nuoi", Name = "Chăn nuôi", Desc = "Đổ đầy máng ăn từ kho, nhặt sản vật và Linh Phì ở Linh súc viên về kho" },
            new TlJobDef { Id = "phu", Name = "Phụ luyện đan", Desc = "Cộng tỷ lệ thành công lúc khai lò" },
            new TlJobDef { Id = "gac", Name = "Canh gác", Desc = "Giảm tỷ lệ bị trộm" },
            new TlJobDef { Id = "khai", Name = "Khai khoáng", Desc = "Mỗi 2 ngày đào khoáng thạch ở mỏ linh khoáng, thể lực càng cao càng nhiều; mở từ cảnh Sơ Khai" },
            // Giao hàng (chủ dự án chốt 30/12/2026): kỹ năng, câu bong bóng, loài hợp, tranh do_giao chờ agent thiết kế (prompt-linh-thu-giao-hang.md)
            new TlJobDef { Id = "giao", Name = "Giao hàng", Desc = "Mỗi ngày xem bảng ủy thác ở Bến Hư Không, đơn nào kho đủ hàng thì giao" },
            new TlJobDef { Id = "nghi", Name = "Nghỉ", Desc = "Bị thương thì hồi phục nhanh gấp đôi" },
        };
        public static TlJobDef Job(string id) { foreach (var j in JOBS) if (j.Id == id) return j; return null; }
        /// <summary>Việc mặc định của linh dân mới chiêu mộ</summary>
        public const string JOB_NEW = "nghi";
        /// <summary>Trồng trọt: mỗi người chăm FARM_PLOTS ô; mỗi lần thu có (linh căn × FARM_BONUS_K)% thêm 1 sản lượng</summary>
        public const int FARM_PLOTS = 4;
        public const double FARM_BONUS_K = 0.5;
        /// <summary>
        /// Tay nghề (agent thêm 24/12/2026): mỗi ngày làm việc không bị thương cộng 1 điểm luyện vào chỉ số của việc; đủ PRACTICE_BASE + chỉ
        /// số ÷ PRACTICE_DIV điểm (làm tròn xuống) thì chỉ số +1, không vượt tiềm năng
        /// </summary>
        public const double PRACTICE_BASE = 5, PRACTICE_DIV = 10;
        /// <summary>Tiềm năng (trần của ba chỉ số) = chỉ số cao nhất lúc làm ứng viên + POT_MIN..POT_MAX, tối đa 100</summary>
        public const int POT_MIN = 10, POT_MAX = 30;
        /// <summary>Thưởng Tụ Linh Đan thêm GIFT_STAT vào chỉ số của việc đang làm (Thượng phẩm trở lên gấp đôi); Trúc Cơ Đan thêm GIFT_POT tiềm năng</summary>
        public const double GIFT_STAT = 1, GIFT_POT = 5;
        /// <summary>
        /// Tâm nguyện linh dân (agent thêm 24/12/2026): mỗi ngày linh dân chưa có tâm nguyện có WISH_P cơ hội nảy một, cách lần trước ít nhất
        /// WISH_GAP ngày; hạn WISH_DAYS ngày. Đáp ứng thì chăm chỉ +WISH_LOYAL; từ chối −WISH_DECLINE; để quá hạn −WISH_EXPIRE
        /// </summary>
        public const double WISH_P = 0.04, WISH_LOYAL = 10, WISH_DECLINE = 3, WISH_EXPIRE = 6;
        public const int WISH_GAP = 10, WISH_DAYS = 5;
        /// <summary>Xin tiền tiêu vặt WISH_COIN_MIN..MAX nguyên khí; xin nghỉ phép WISH_REST ngày (không làm việc, vẫn nhận lương)</summary>
        public const int WISH_COIN_MIN = 10, WISH_COIN_MAX = 30, WISH_REST = 3;

        /// <summary>
        /// Chỉ số mà mỗi việc luyện: trồng trọt linh căn, phụ luyện ngộ tính (chỉ ngày lò đang luyện), hái thuốc, chăn nuôi, canh gác thể lực;
        /// giao hàng, nghỉ chưa luyện chỉ số nào (giao hàng chờ thiết kế chốt)
        /// </summary>
        public static string JobStat(string job) => job switch { "trong" => "root", "phu" => "wit", "hai" => "body", "nuoi" => "body", "gac" => "body", "khai" => "body", _ => null };
        public static string StatName(string stat) => stat switch { "root" => "linh căn", "wit" => "ngộ tính", "body" => "thể lực", _ => "" };
        /// <summary>Số điểm luyện cần để chỉ số v lên thêm 1</summary>
        public static double PracticeNeed(double v) => PRACTICE_BASE + Math.Floor(v / PRACTICE_DIV);

        /// <summary>Hái thuốc: mỗi HERB_DAYS ngày một chuyến, HERB_MIN..HERB_MAX Thanh Linh Thảo bậc Thường, HERB_TU_P kèm 1 Tụ Linh Hoa</summary>
        public const int HERB_DAYS = 3, HERB_MIN = 2, HERB_MAX = 5;
        public const double HERB_TU_P = 0.2;
        /// <summary>Bị thương mỗi chuyến hái thuốc: (INJURE_BASE − thể lực ÷ INJURE_DIV)%, tối thiểu INJURE_MIN%; nghỉ INJURE_DAYS ngày</summary>
        public const double INJURE_BASE = 10, INJURE_DIV = 10, INJURE_MIN = 2;
        public const int INJURE_DAYS = 5;
        /// <summary>Phụ luyện đan cộng (ngộ tính ÷ HELP_DIV) vào tỷ lệ, làm tròn xuống</summary>
        public const double HELP_DIV = 20;

        /// <summary>Một loài linh thú (giao-dien/linh-thu.md mục 2): khóa, tên hiện, tên cổ, việc hợp, lời dẫn, hậu tố tên riêng</summary>
        public sealed class TlKindDef { public string Id, Name, Old, Job, Lore; public string[] Suf; }
        /// <summary>Mười loài linh thú (chủ dự án duyệt 25/12/2026); con nào cũng làm được mọi việc, làm việc hợp thì được cộng (FIT_*)</summary>
        public static readonly TlKindDef[] KINDS =
        {
            new TlKindDef { Id = "chuot", Name = "Chuột Tha Lộc", Old = "Tầm Dược Thử", Job = "hai", Lore = "Đi hái một gùi, về còn nửa gùi. Nửa kia nó bảo gửi tiền trang, tiền trang là cái hang sau Kho.", Suf = new[] { "Gùi", "Lủm", "Tha", "Hột", "Nia", "Cót", "Râu", "Tót" } },
            new TlKindDef { Id = "trau", Name = "Trâu Vác Mây", Old = "Thanh Vân Ngưu", Job = "trong", Lore = "Cày xong vắt mây lên cổ lau mồ hôi. Ruộng bên cạnh vì thế mưa mãi không tạnh.", Suf = new[] { "Nghé", "Mây", "Cày", "Rơm", "Lì", "Mõ", "Ụt", "Bừa" } },
            new TlKindDef { Id = "meo", Name = "Mèo Canh Nửa Buổi", Old = "Song Vĩ Miêu", Job = "gac", Lore = "Nhận gác cả đêm, gác thật nửa đêm. Nửa còn lại do cái đuôi thứ hai trực thay.", Suf = new[] { "Mướp", "Vện", "Rình", "Ngáp", "Khoang", "Chuông", "Vờn", "Nhem" } },
            new TlKindDef { Id = "rong", Name = "Rồng Thổi Bếp", Old = "Đan Hỏa Long", Job = "phu", Lore = "Tổ tiên hô mưa gọi gió, đến đời nó thì hô lửa nhỏ lại kẻo khê mẻ đan.", Suf = new[] { "Khè", "Vảy", "Than", "Nhang", "Uốn", "Khói", "Bễ", "Sấm" } },
            new TlKindDef { Id = "ho", Name = "Hổ Mọc Cánh", Old = "Phi Dực Hổ", Job = "giao", Lore = "Người ta nói như hổ thêm cánh. Nó thêm rồi, giờ đang tìm người dạy bay.", Suf = new[] { "Vằn", "Gầm", "Cánh", "Vuốt", "Phành", "Oai", "Nhào", "Lông" } },
            new TlKindDef { Id = "gau", Name = "Gấu Ôm Đá", Old = "Tinh Thạch Hùng", Job = "khai", Lore = "Ngủ đông trong mỏ, tỉnh dậy đá đã mọc đầy lưng. Từ đó nó coi đi làm là đi thăm họ hàng.", Suf = new[] { "Ú", "Phệ", "Đá", "Mật", "Nục", "Khều", "Đèn", "Cục" } },
            new TlKindDef { Id = "soi", Name = "Sói Ru Gà", Old = "Khiếu Nguyệt Lang", Job = "nuoi", Lore = "Đàn gà sợ nó đúng một ngày. Hôm sau chúng bắt nó thổi sáo ru ngủ, thiếu một bài là mổ.", Suf = new[] { "Hú", "Trăng", "Sáo", "Bờm", "Xám", "Ngân", "Tru", "Gió" } },
            new TlKindDef { Id = "cao", Name = "Cáo Đếm Đuôi", Old = "Cửu Vĩ Hồ", Job = "phu", Lore = "Có chín đuôi, sáng nào đếm cũng ra tám. Cái thứ chín đang quạt lò nên không giơ lên.", Suf = new[] { "Chín", "Tám", "Lửa", "Ranh", "Phẩy", "Bông", "Xòe", "Liếc" } },
            new TlKindDef { Id = "rua", Name = "Rùa Cõng Vườn", Old = "Huyền Sơn Quy", Job = "trong", Lore = "Trên lưng có sẵn một mảnh vườn, tưới ruộng nhà ngươi chỉ là làm thêm. Nó nói thế, rất chậm.", Suf = new[] { "Rêu", "Chậm", "Thông", "Mai", "Rề", "Đợi", "Núi", "Khề" } },
            new TlKindDef { Id = "coc", Name = "Cóc Ngậm Tiền", Old = "Tam Túc Kim Thiềm", Job = "khai", Lore = "Thấy gì sáng cũng ngậm thử. Muốn biết hôm nay đào được gì thì bảo nó há miệng.", Suf = new[] { "Xu", "Cắc", "Tía", "Ngậm", "Phình", "Nhảy", "Kẽm", "Chum" } },
        };
        public static TlKindDef Kind(string id) { if (id == null) return null; foreach (var k in KINDS) if (k.Id == id) return k; return null; }
        /// <summary>Tiền tố tên riêng (mục 3); tên là tiền tố cộng hậu tố của loài, 12 × 8 = 96 tên mỗi loài</summary>
        public static readonly string[] NAME_PRE = { "Tiểu", "Lão", "A", "Bé", "Út", "Ba", "Tư", "Cậu", "Đại", "Cụ", "Thím", "Chú" };
        /// <summary>
        /// Băm số (splitmix64) của id cộng muối: loài và tên rút theo id linh thú, không dùng bộ sinh số của đảo nên chuỗi ngẫu nhiên đang có
        /// (chỉ số ứng viên, sâu bệnh, trộm…) không lệch; save cũ lấy loài cố định theo id
        /// </summary>
        public static ulong Mix(double id, ulong salt)
        {
            unchecked
            {
                ulong x = (ulong)(long)Math.Floor(id) * 0x9E3779B97F4A7C15UL + salt * 0xD1B54A32D192ED03UL;
                x ^= x >> 30; x *= 0xBF58476D1CE4E5B9UL; x ^= x >> 27; x *= 0x94D049BB133111EBUL; x ^= x >> 31; return x;
            }
        }
        /// <summary>Loài của linh thú có id này</summary>
        public static string KindOf(double id) => KINDS[(int)(Mix(id, 1) % (ulong)KINDS.Length)].Id;
        /// <summary>Tên riêng cho linh thú id thuộc loài kind, tránh các tên trong taken (con đang có, ứng viên cùng lượt): bắt đầu ở một tên theo id rồi dò tên kế</summary>
        public static string NameOf(string kind, double id, ICollection<string> taken)
        {
            var k = Kind(kind) ?? KINDS[0]; int n = NAME_PRE.Length * k.Suf.Length, at = (int)(Mix(id, 2) % (ulong)n);
            for (int i = 0; i < n; i++) { int j = (at + i) % n; string s = NAME_PRE[j % NAME_PRE.Length] + " " + k.Suf[j / NAME_PRE.Length]; if (taken == null || !taken.Contains(s)) return s; }
            return NAME_PRE[at % NAME_PRE.Length] + " " + k.Suf[at / NAME_PRE.Length] + " " + Math.Floor(id);
        }
        /// <summary>
        /// Cộng theo loài khi làm đúng việc hợp (chủ dự án chọn 25/12/2026, phương án cả hai nhỏ): trồng trọt, hái thuốc, chăn nuôi, khai khoáng
        /// thêm FIT_OUT cơ hội ra thêm 1 (bằng 3 cấp); phụ luyện đan +FIT_HELP tỷ lệ thành; canh gác trộm nhân FIT_THEFT_K; kinh nghiệm mỗi ngày
        /// nhân FIT_EXP; giao hàng thêm FIT_GIVE nguyên khí cho đơn nó giao (30/12/2026, Hổ Mọc Cánh chuyển từ Canh gác sang Giao hàng)
        /// </summary>
        public const double FIT_OUT = 0.09, FIT_HELP = 2, FIT_THEFT_K = 0.88, FIT_EXP = 1.25, FIT_GIVE = 0.09;
        /// <summary>Mức cộng theo loài hiện sau chữ "hợp …" ở thẻ linh thú; việc chưa ghi mức thì null</summary>
        public static string FitNote(string job) => job == "giao" ? $"đơn giao thêm {Math.Round(FIT_GIVE * 100)}% nguyên khí" : null;
        /// <summary>
        /// Câu bong bóng của linh thú (giao-dien/linh-thu.md mục 5): đang làm việc theo việc, lười biếng, được cho ăn, lên cấp, mở kỹ năng mới.
        /// Con lười chỉ nói câu lười; lên cấp mà mở luôn kỹ năng thì nói câu mở kỹ năng
        /// </summary>
        public static string TalkWork(string job) => job switch
        {
            "trong" => "Cây ơi lớn nhanh, ta còn đi ngủ.", "hai" => "Cây này hình như vừa nháy mắt với ta.", "nuoi" => "Xếp hàng! Con nào chen thì ăn sau!",
            "phu" => "Lửa vừa rồi, đừng ai thở mạnh.", "gac" => "Ai đó? À, cái bóng của ta.", "khai" => "Hòn này kêu rỗng, y như bụng ta.",
            "giao" => "Hàng dễ vỡ. Tim ta cũng thế.", _ => null,
        };
        /// <summary>Câu dự phòng của việc Giao hàng (linh-thu.md mục 5), xen với câu chính theo id linh thú và ngày, không dùng bộ sinh số</summary>
        public static readonly string[] TALK_GIAO_MORE =
        {
            "Đơn ghi giao gấp. Ta gấp làm tư rồi đây.", "Không ai ở nhà à? Vậy ta ăn hộ, à nhầm, nhận hộ.", "Kho thiếu một củ. Đừng nhìn ta, ta mới ăn sáng.",
        };
        /// <summary>Câu đang làm việc của linh thú id vào ngày day: việc Giao hàng xoay vòng câu chính và câu dự phòng, việc khác như TalkWork</summary>
        public static string TalkWork(string job, double id, double day)
        {
            if (job != "giao") return TalkWork(job);
            int i = (int)(Math.Abs(Math.Floor(id) + Math.Floor(day)) % (TALK_GIAO_MORE.Length + 1));
            return i == 0 ? TalkWork(job) : TALK_GIAO_MORE[i - 1];
        }
        public static readonly string[] TALK_LAZY =
        {
            "Hôm nay ta bận nằm.", "Đất chỗ này êm, dậy thì phí.", "Nghe mùi lộc nhung thì ta mới mở mắt.", "Ta đang tu luyện. Tu môn không động đậy.",
            "Mai làm. Mai của ngày mai ấy.", "Khò… năm phút nữa… khò…",
        };
        public static readonly string[] TALK_FED =
        {
            "Ngon! Ta suýt quên là mình đang dỗi.", "Còn nữa không? Hỏi cho biết thôi.", "Ăn của ngươi rồi, thôi thì làm vậy.", "Miếng này đáng giá ba luống cuốc.",
            "Lần sau nhớ hâm nóng nhé.",
        };
        public static readonly string[] TALK_LVL =
        {
            "Ta vừa mạnh lên, hay là cái quần chật đi nhỉ?", "Thấy chưa, ngủ đủ giấc là lên cấp!", "Xin một tràng vỗ tay. Vỗ nhỏ thôi, gà đang ngủ.",
            "Từ nay gọi ta là tiền bối.", "Cấp mới, cơm cũng phải bát mới.",
        };
        public static readonly string[] TALK_PERK =
        {
            "Ta vừa nghĩ ra một trò!", "Học lỏm được một chiêu, đừng hỏi lỏm của ai.", "Tay ta tự biết làm, ta chỉ đi theo.", "Nhìn đây, chiêu này ông tổ ta cũng chưa biết.",
            "Nghề dạy ta, giờ ta dạy lại nghề.",
        };

        /// <summary>
        /// Đảo đông vui: tổng số người hiện trên đảo theo cảnh, tính cả linh dân (giao-dien/tieu-the-gioi.md mục 3); cư dân chỉ để cảnh sinh động,
        /// không có trong save, không làm việc. Máy yếu giảm cư dân trước
        /// </summary>
        public static readonly int[] CROWD = { 6, 9, 14, 19, 22, 25, 28, 33, 38, 41, 45, 48 };
        public static int Crowd(double lvl) => CROWD[RealmIdx(lvl)];

        /* ---------- Linh thú viên, Linh Phì, dẫn dược (agent thêm 24/12/2026, chủ dự án bảo nuôi con vật như game nông trại) ---------- */
        public static readonly TlBeastDef[] BEASTS =
        {
            new TlBeastDef { Id = "linh_ke", Name = "Linh Kê", Good = "ke_noan", Hide = "linh_vu", Grow = 5, Eat = 1, Every = 2, Dung = 4, Price = 40 },
            new TlBeastDef { Id = "bach_loc", Name = "Bạch Lộc", Good = "loc_nhung", Hide = "loc_bi", Grow = 12, Eat = 2, Every = 6, Dung = 2, Price = 300 },
        };
        public static TlBeastDef Beast(string id) { if (id == null) return null; foreach (var b in BEASTS) if (b.Id == id) return b; return null; }
        public static readonly TlGoodDef[] GOODS =
        {
            new TlGoodDef { Id = "ke_noan", Name = "Linh Kê Noãn", Price = 8, Rate = 0, Pts = 10 },
            new TlGoodDef { Id = "loc_nhung", Name = "Lộc Nhung", Price = 60, Rate = 8, Pts = 12 },
            new TlGoodDef { Id = "linh_phi", Name = "Linh Phì", Price = 2 },
            // Da lông cho Khí Phường (tên, lời dẫn của agent thiết kế): mỗi lần linh thú ra sản vật có HIDE_P kèm một món, vào thẳng kho
            new TlGoodDef { Id = "linh_vu", Name = "Lông Gà Biết Bay", Price = 6, Lore = "Gà thì không bay được, lông thì bay khắp sân. Ai quét người đó hiểu." },
            new TlGoodDef { Id = "loc_bi", Name = "Áo Khoác Của Nai", Price = 40, Lore = "Nai thay áo mỗi mùa, áo cũ để lại đầu giường kèm mẩu giấy dặn đừng giặt nước nóng." },
        };
        public const double HIDE_P = 0.35;
        public static TlGoodDef Good(string id) { if (id == null) return null; foreach (var g in GOODS) if (g.Id == id) return g; return null; }
        /// <summary>Thức ăn của linh thú (mọi bậc, lấy bậc thấp trước); máng chứa tối đa TROUGH_MAX khẩu phần</summary>
        public const string FOOD = "thanh_linh_thao";
        public const double TROUGH_MAX = 30;
        /// <summary>Đói quá HUNGER_LEAVE ngày liền (ngày thứ 4 không có ăn) thì linh thú bỏ chuồng, mất hẳn</summary>
        public const int HUNGER_LEAVE = 3;
        /// <summary>Mỗi con giữ tối đa READY_MAX sản vật chưa nhặt (đầy thì ngừng ra); Linh Phì chưa nhặt tối đa DUNG_MAX cả viên</summary>
        public const int READY_MAX = 3, DUNG_MAX = 10;
        /// <summary>Bán linh thú trưởng thành được BEAST_SELL_K giá con non; con non không bán được, chỉ thả đi</summary>
        public const double BEAST_SELL_K = 0.5;
        /// <summary>Chăn nuôi: mỗi lần nhặt sản vật một con có (thể lực × HERD_BONUS_K)% thêm 1; chỉ tính người có thể lực cao nhất</summary>
        public const double HERD_BONUS_K = 0.25;
        /// <summary>Bón Linh Phì: FERT_DAYS ngày tiếp theo cây tăng 2 ngày tuổi mỗi ngày (cả cây chín, để lên bậc nhanh)</summary>
        public const string FERT = "linh_phi";
        public const int FERT_DAYS = 5;
        /// <summary>Khóa kho của sản vật linh thú</summary>
        public static string GoodKey(string good) => "sv_" + good;

        /* ---------- Thời tiết, khách hư không (agent thêm 24/12/2026) ---------- */
        /// <summary>Thời tiết của ngày kế được định lúc sang ngày, hiện suốt ngày đó để người chơi kịp lo; xác suất cộng lại bằng 1</summary>
        public static readonly TlWeatherDef[] WEATHERS =
        {
            new TlWeatherDef { Id = "nang", Name = "Nắng ráo", Desc = "Bình thường", P = 0.55, PestK = 1, TheftK = 1 },
            new TlWeatherDef { Id = "mua", Name = "Mưa phùn", Desc = "Ẩm ướt, sâu bệnh gấp đôi", P = 0.22, PestK = 2, TheftK = 1 },
            new TlWeatherDef { Id = "han", Name = "Nắng hạn", Desc = "Ô không có linh thú trồng trọt tưới thì cây đứng tuổi", P = 0.13, PestK = 1, TheftK = 1, Dry = true },
            new TlWeatherDef { Id = "suong", Name = "Sương mù", Desc = "Trộm dễ lẻn vào, gấp ba", P = 0.05, PestK = 1, TheftK = 3 },
            new TlWeatherDef { Id = "linh_vu", Name = "Linh vũ", Desc = "Mưa linh khí, cây đang lớn thêm 1 ngày tuổi", P = 0.05, PestK = 1, TheftK = 1, Grow = 1 },
        };
        public static TlWeatherDef Weather(string id) { if (id != null) foreach (var w in WEATHERS) if (w.Id == id) return w; return WEATHERS[0]; }

        /// <summary>Khách hư không ghé tiểu thế giới MERCHANT_STAY ngày, cách nhau MERCHANT_GAP_MIN..MAX ngày; bày MERCHANT_OFFERS món</summary>
        public const int MERCHANT_STAY = 3, MERCHANT_GAP_MIN = 12, MERCHANT_GAP_MAX = 20, MERCHANT_OFFERS = 3, MERCHANT_FIRST = 6;
        /// <summary>
        /// Món có thể bày: bán hạt, linh thú non, đan phương rẻ hơn giá thường (PriceK nhân giá gốc); thu mua dược liệu từ bậc Min hay đan
        /// giá cao (PriceK nhân giá bán gốc). Chỉ bày món có ích lúc đó (đan phương chưa học, còn chỗ nuôi...)
        /// </summary>
        public static readonly TlOfferKind[] OFFER_KINDS =
        {
            new TlOfferKind { Kind = "seed", Item = "truc_co_qua", PriceK = 0.7, NMin = 2, NMax = 4 },
            new TlOfferKind { Kind = "seed", Item = "tu_linh_hoa", PriceK = 0.7, NMin = 4, NMax = 8 },
            new TlOfferKind { Kind = "beast", Item = "bach_loc", PriceK = 0.8, NMin = 1, NMax = 1 },
            new TlOfferKind { Kind = "beast", Item = "linh_ke", PriceK = 0.75, NMin = 1, NMax = 2 },
            new TlOfferKind { Kind = "recipe", Item = "tu_linh_dan", PriceK = 0.75, NMin = 1, NMax = 1 },
            new TlOfferKind { Kind = "recipe", Item = "truc_co_dan", PriceK = 0.8, NMin = 1, NMax = 1 },
            new TlOfferKind { Kind = "buy", Item = "tu_linh_hoa", PriceK = 2.5, NMin = 3, NMax = 6, Min = 1 },
            new TlOfferKind { Kind = "buy", Item = "thanh_linh_thao", PriceK = 2.5, NMin = 6, NMax = 12, Min = 1 },
            new TlOfferKind { Kind = "buy", Item = "hoi_khi_dan", PriceK = 2, NMin = 4, NMax = 8, Min = 1 },
            // Vòng 3: hạt, đan phương, thu mua của cây và đan mở theo cảnh (TlOfferable chỉ bày khi Lõi đã mở)
            new TlOfferKind { Kind = "seed", Item = "huyet_sam", PriceK = 0.7, NMin = 2, NMax = 5 },
            new TlOfferKind { Kind = "seed", Item = "kim_cot_thao", PriceK = 0.7, NMin = 2, NMax = 4 },
            new TlOfferKind { Kind = "seed", Item = "long_nha_qua", PriceK = 0.75, NMin = 1, NMax = 2 },
            new TlOfferKind { Kind = "recipe", Item = "tu_vi_dan", PriceK = 0.75, NMin = 1, NMax = 1 },
            new TlOfferKind { Kind = "recipe", Item = "huyet_khi_dan", PriceK = 0.75, NMin = 1, NMax = 1 },
            new TlOfferKind { Kind = "recipe", Item = "kim_cot_dan", PriceK = 0.8, NMin = 1, NMax = 1 },
            new TlOfferKind { Kind = "recipe", Item = "long_luc_dan", PriceK = 0.8, NMin = 1, NMax = 1 },
            new TlOfferKind { Kind = "buy", Item = "huyet_sam", PriceK = 2.5, NMin = 3, NMax = 6, Min = 1 },
        };

        /* ---------- Bảng ủy thác (agent thêm 24/12/2026) ---------- */
        /// <summary>Tối đa ORDER_SLOTS đơn; còn chỗ thì cứ ORDER_GAP ngày có thêm một đơn (giao xong hay từ chối cũng chờ); hạn ORDER_DUE_MIN..MAX ngày</summary>
        public const int ORDER_SLOTS = 3, ORDER_GAP = 2, ORDER_DUE_MIN = 6, ORDER_DUE_MAX = 12;
        /// <summary>Thưởng nguyên khí = giá bán gốc của hàng ở bậc, phẩm tối thiểu × ORDER_PAY_MIN..MAX; bản nguyên = 1 + giá trị ÷ ORDER_UY_DIV, tối đa ORDER_UY_MAX</summary>
        public const double ORDER_PAY_MIN = 1.4, ORDER_PAY_MAX = 2.0, ORDER_UY_DIV = 40, ORDER_UY_MAX = 8;
        /// <summary>Đơn một món 60%, hai món 32%, ba món 8%</summary>
        public static readonly double[] ORDER_LINES_P = { 0.6, 0.92, 1 };
        /// <summary>Hàng có thể đòi; đơn chỉ đòi thứ Tiểu Thế Giới làm ra được lúc đó (đan phương đã học, Trúc Cơ Quả từ cấp 2, sản vật của linh thú đang nuôi)</summary>
        public static readonly TlOrderKind[] ORDER_KINDS =
        {
            new TlOrderKind { Kind = "herb", Item = "thanh_linh_thao", MaxMin = 1, NMin = 4, NMax = 10 },
            new TlOrderKind { Kind = "herb", Item = "tu_linh_hoa", MaxMin = 1, NMin = 2, NMax = 5 },
            new TlOrderKind { Kind = "herb", Item = "truc_co_qua", MaxMin = 0, NMin = 1, NMax = 2 },
            new TlOrderKind { Kind = "pill", Item = "hoi_khi_dan", MaxMin = 2, NMin = 3, NMax = 8 },
            new TlOrderKind { Kind = "pill", Item = "tu_linh_dan", MaxMin = 1, NMin = 2, NMax = 4 },
            new TlOrderKind { Kind = "pill", Item = "truc_co_dan", MaxMin = 0, NMin = 1, NMax = 1 },
            new TlOrderKind { Kind = "herb", Item = "huyet_sam", MaxMin = 1, NMin = 2, NMax = 5 },
            new TlOrderKind { Kind = "herb", Item = "kim_cot_thao", MaxMin = 0, NMin = 1, NMax = 3 },
            new TlOrderKind { Kind = "herb", Item = "long_nha_qua", MaxMin = 0, NMin = 1, NMax = 2 },
            new TlOrderKind { Kind = "pill", Item = "tu_vi_dan", MaxMin = 1, NMin = 2, NMax = 5 },
            new TlOrderKind { Kind = "pill", Item = "huyet_khi_dan", MaxMin = 1, NMin = 1, NMax = 3 },
            new TlOrderKind { Kind = "pill", Item = "kim_cot_dan", MaxMin = 0, NMin = 1, NMax = 2 },
            new TlOrderKind { Kind = "sv", Item = "ke_noan", MaxMin = 0, NMin = 2, NMax = 6 },
            new TlOrderKind { Kind = "sv", Item = "loc_nhung", MaxMin = 0, NMin = 1, NMax = 2 },
        };
        public static readonly string[] ORDER_FROM =
        {
            "Hiệu thuốc Hồi Xuân ở Tuyền Châu", "Tiêu cục Biện Kinh", "Khách điếm Thành Đô", "Lão hái thuốc núi Thanh Thành", "Phú hộ họ Trương",
            "Võ quán Dương Châu", "Thầy lang làng Đạo Hương", "Quân doanh Tương Dương", "Thương đoàn Tây Vực", "Bà đỡ họ Mạc",
        };
        /// <summary>Khóa kho của một dòng ủy thác ở bậc, phẩm n</summary>
        public static string OrderKey(string kind, string item, int n) => kind == "herb" ? HerbKey(item, n) : kind == "pill" ? PillKey(item, n) : GoodKey(item);
        /// <summary>Tên hàng của một dòng ủy thác: "Thanh Linh Thảo từ Lâu Năm", "Hồi Khí Đan từ Trung phẩm", "Linh Kê Noãn"</summary>
        public static string OrderItemName(string kind, string item, int min)
        {
            if (kind == "herb") { var c = Crop(item); return c == null ? item : c.Name + (min > 0 ? " từ " + GRADES[Math.Min(min, GRADES.Length - 1)].Name : ""); }
            if (kind == "pill") { var r = Recipe(item); return r == null ? item : r.Name + (min > 0 ? " từ " + QUALS[Math.Min(min, QUALS.Length - 1)].Name : ""); }
            var g = Good(item); return g == null ? item : g.Name;
        }

        /* ---------- Mỏ linh khoáng, Khí Phường (tieu-the-gioi.md mục 6, 7; tên khoáng của agent thiết kế, tên lò tạm) ---------- */
        public static readonly TlOreDef[] ORES =
        {
            new TlOreDef { Id = "thanh_dong", Name = "Đá Lót Chum", Alt = "Thanh Đồng Khoáng", Lore = "Hôm qua còn lót chum dưa, hôm nay lên lò rèn.", MinLvl = 6, Price = 10 },
            new TlOreDef { Id = "huyen_thiet", Name = "Đá Cứng Đầu", Alt = "Huyền Thiết Khoáng", Lore = "Đập ba ngày không vỡ, dỗ một câu thì nứt.", MinLvl = 11, Price = 30 },
            new TlOreDef { Id = "tu_kim", Name = "Đá Mất Ngủ", Alt = "Tử Kim Khoáng", Lore = "Sáng suốt đêm. Để cạnh giường là lỗi của ngươi.", MinLvl = 21, Price = 90 },
            new TlOreDef { Id = "thien_than", Name = "Đá Lạc Trời", Alt = "Thiên Thần Khoáng", Lore = "Rơi từ trên cao xuống, hỏi đường về mãi chưa ai chỉ.", MinLvl = 36, Price = 300 },
        };
        public static TlOreDef Ore(string id) { if (id == null) return null; foreach (var o in ORES) if (o.Id == id) return o; return null; }
        /// <summary>Khóa kho của khoáng thạch</summary>
        public static string OreKey(string ore) => "kh_" + ore;
        /// <summary>Mỏ linh khoáng và Khí Phường mở từ cấp Lõi MINE_LVL (cảnh Sơ Khai)</summary>
        public const double MINE_LVL = 6;
        /// <summary>
        /// Khai khoáng: mỗi MINE_DAYS ngày một chuyến, MINE_MIN..MINE_MAX khoáng cộng thể lực ÷ MINE_DIV (làm tròn xuống); loại khoáng gieo trong
        /// các loại đã mở, loại thấp hơn một bậc thì dễ ra gấp đôi; rủi ro bị thương như hái thuốc
        /// </summary>
        public const int MINE_DAYS = 2, MINE_MIN = 1, MINE_MAX = 3;
        public const double MINE_DIV = 40;
        public static readonly TlForgeDef[] FORGES =
        {
            new TlForgeDef { Ore = "thanh_dong", Name = "Lò Thanh Đồng", MinLvl = 6, Days = 2, OreN = 4, HideN = 1, Q = new double[] { 70, 30 } },
            new TlForgeDef { Ore = "huyen_thiet", Name = "Lò Huyền Thiết", MinLvl = 11, Days = 3, OreN = 6, HideN = 2, Q = new double[] { 50, 35, 15 } },
            new TlForgeDef { Ore = "tu_kim", Name = "Lò Tử Kim", MinLvl = 21, Days = 4, OreN = 8, HideN = 3, Q = new double[] { 35, 35, 22, 8 } },
            new TlForgeDef { Ore = "thien_than", Name = "Lò Thiên Thần", MinLvl = 36, Days = 5, OreN = 10, HideN = 4, Q = new double[] { 30, 35, 24, 10, 1 } },
        };
        /// <summary>Món chế được: áo, quần, mũ, vũ khí theo phái (hệ đồ JX2 không có ô giày; món khác bổ sung sau)</summary>
        public static readonly (string slot, string name)[] FORGE_SLOTS = { ("armor", "Áo"), ("pants", "Quần"), ("helm", "Mũ"), ("weapon", "Vũ khí") };
        public static string ForgeSlotName(string slot) { foreach (var (k, n) in FORGE_SLOTS) if (k == slot) return n; return null; }
        /// <summary>
        /// Giá một lần chế ở lò t (0..3), cấp món L: tinh thiết FORGE_IRON × L × (t + 1), nguyên khí FORGE_LT × (t + 1) × (1 + L ÷ 10), làm tròn
        /// lên; vũ khí thêm FORGE_WEAPON_ORE khoáng. Tỷ lệ thành gốc FORGE_RATE%
        /// </summary>
        public const double FORGE_IRON = 3, FORGE_LT = 20, FORGE_RATE = 60;
        public const int FORGE_WEAPON_ORE = 2, FORGE_GIFTS = 5;
        public static double ForgeIron(int t, double lvl) => Math.Ceiling(FORGE_IRON * Math.Max(1, lvl) * (t + 1));
        public static double ForgeLt(int t, double lvl) => Math.Ceiling(FORGE_LT * (t + 1) * (1 + Math.Max(1, lvl) / 10));
        public static int ForgeOreN(int t, string slot) => FORGES[t].OreN + (slot == "weapon" ? FORGE_WEAPON_ORE : 0);
        public static int ForgeHideN(int t, string slot) => slot == "weapon" ? 0 : FORGES[t].HideN;
        /// <summary>
        /// Cống hiến (mục 6): mỗi FORGE_PTS điểm (điểm mỗi món như bản nguyên khi luyện hóa, RefineValue) cộng 1% tỷ lệ thành tới 100%; phần dư
        /// dời 1% xác suất từ bậc thấp nhất lên bậc kề trên, tối đa FORGE_SHIFT_MAX%. Thần binh giữ tỷ lệ gốc, không nhận phần dời
        /// </summary>
        public const double FORGE_PTS = 100, FORGE_SHIFT_MAX = 50;
        /// <summary>Bản nguyên khi chế thành một món phẩm q: FORGE_UY × (q + 1)</summary>
        public const double FORGE_UY = 5;
        /// <summary>
        /// Tỷ lệ thành (%) và xác suất từng phẩm chất (phần) khi chế ở lò t với pts điểm cống hiến; plus là phần cộng tỷ lệ thành gốc (cấp Khí
        /// Phường, Game.TlForgeOdds), điểm cống hiến lấp tới 100% rồi mới dời phẩm chất
        /// </summary>
        public static (double rate, double[] quals) ForgeOdds(int t, double pts, double plus = 0)
        {
            var f = FORGES[t]; double bonus = Math.Floor(Math.Max(0, pts) / FORGE_PTS), bas = Math.Min(100, FORGE_RATE + Math.Max(0, plus));
            double rate = Math.Min(100, bas + bonus), shift = Math.Min(FORGE_SHIFT_MAX, bonus - (rate - bas));
            var q = (double[])f.Q.Clone(); int top = q.Length - 1 - (q.Length > 4 ? 1 : 0);
            for (int i = 0; i < top && shift > 0; i++) { double m = Math.Min(shift, q[i]); q[i] -= m; q[i + 1] += m; shift -= m; }
            for (int i = 0; i < q.Length; i++) q[i] /= 100;
            return (rate, q);
        }

        /* ---------- Nâng cấp từng tòa (tieu-the-gioi.md mục 11, chủ dự án duyệt phương án 5a(a) ngày 28/12/2026) ---------- */
        /// <summary>
        /// Tám tòa có cấp, theo thứ tự khu trên đảo. Mỏ, Khí Phường mở cùng mỏ linh khoáng (MINE_LVL). Vật của chính đảo: Linh điền Thanh Linh
        /// Thảo, Linh súc viên Linh Kê Noãn, Tổ Linh Thú Linh Vũ, Đan phòng Tụ Linh Hoa, Khí Phường Lộc Bì, Kho Linh Phì, Bến Hư Không linh thạch
        /// khóa; Mỏ không có vật riêng mà tốn khoáng gấp đôi
        /// </summary>
        public static readonly TlToaDef[] TOA =
        {
            new TlToaDef { Id = "ruong", Name = "Linh điền", Tranh = "toa_choi_ruong", MinLvl = 1, OwnKind = "herb", OwnId = "thanh_linh_thao", OwnN = 10 },
            new TlToaDef { Id = "suc", Name = "Linh súc viên", Tranh = "toa_chuong", MinLvl = 1, OwnKind = "sv", OwnId = "ke_noan", OwnN = 3 },
            new TlToaDef { Id = "to", Name = "Tổ Linh Thú", Tranh = "toa_to_linh_thu", MinLvl = 1, OwnKind = "sv", OwnId = "linh_vu", OwnN = 2 },
            new TlToaDef { Id = "dan", Name = "Đan phòng", Tranh = "toa_dan_phong", MinLvl = 1, OwnKind = "herb", OwnId = "tu_linh_hoa", OwnN = 3 },
            new TlToaDef { Id = "khi", Name = "Khí Phường", Tranh = "toa_khi_phuong", MinLvl = MINE_LVL, OwnKind = "sv", OwnId = "loc_bi", OwnN = 2 },
            new TlToaDef { Id = "mo", Name = "Mỏ", Tranh = "toa_mo", MinLvl = MINE_LVL },
            new TlToaDef { Id = "kho", Name = "Kho", Tranh = "toa_kho", MinLvl = 1, OwnKind = "sv", OwnId = "linh_phi", OwnN = 3 },
            new TlToaDef { Id = "ben", Name = "Bến Hư Không", Tranh = "toa_cong", MinLvl = 1, OwnKind = "lsk", OwnN = 20 },
        };
        public static TlToaDef Toa(string id) { if (id == null) return null; foreach (var d in TOA) if (d.Id == id) return d; return null; }
        /// <summary>Tòa vẽ bằng tranh gốc này (vật có trường toa trong bo-tri.json); null là không phải tòa có cấp</summary>
        public static TlToaDef ToaOfTranh(string tranh) { if (tranh == null) return null; foreach (var d in TOA) if (d.Tranh == tranh) return d; return null; }

        /// <summary>Cấp tối đa của tòa; cấp tòa không vượt số thứ tự cảnh của Lõi (Canh)</summary>
        public const int TOA_MAX = 12;
        /// <summary>Dáng tranh của tòa theo cấp: dáng 1 ở cấp 1 tới 4, dáng 2 ở cấp 5 tới 8, dáng 3 ở cấp 9 tới 12</summary>
        public static int ToaDang(double lvl) => lvl <= 4 ? 1 : lvl <= 8 ? 2 : 3;
        /// <summary>Lò Đan phòng cũ 1, 2, 3 thành Đan phòng cấp 1, 4, 6 khi nạp save bản 8 trở về trước</summary>
        public static readonly int[] FURNACE_TO_DAN = { 1, 1, 4, 6 };

        /// <summary>
        /// Chi phí nâng tòa từ cấp n lên n + 1: nguyên khí TOA_LT × (5n + 1)^1,5 làm tròn lên hàng chục (bằng nửa nguyên khí nâng Lõi ở cấp Lõi
        /// mở cấp tòa đó), tinh thiết TOA_IRON × n, khoáng TOA_ORE × n (Mỏ gấp đôi) của lò cao nhất đã mở ở cảnh đích, vật của chính đảo OwnN × n
        /// </summary>
        public const double TOA_LT = 50, TOA_IRON = 200, TOA_ORE = 4;
        /// <summary>Số ngày nâng tòa từ cấp n lên n + 1: n ngày tiểu thế giới; mỗi lúc một tòa, khu vẫn chạy trong lúc nâng</summary>
        public static double ToaDays(int n) => n;
        /// <summary>Khoáng tốn khi nâng lên cấp đích to: khoáng của lò cao nhất mở ở cảnh số to (Thanh Đồng cấp 2, Huyền Thiết 3 tới 4, Tử Kim 5 tới 7, Thiên Thần 8 tới 12)</summary>
        public static string ToaOre(int to)
        {
            double lv = (Math.Max(2, to) - 1) * REALM_SIZE + 1; string ore = FORGES[0].Ore;
            foreach (var f in FORGES) if (f.MinLvl <= lv) ore = f.Ore;
            return ore;
        }
        public static TlCost[] ToaCost(string id, int n)
        {
            var d = Toa(id); if (d == null || n < 1) return new TlCost[0];
            var l = new List<TlCost>
            {
                new TlCost { Kind = "lt", N = Math.Ceiling(TOA_LT * Math.Pow(5 * n + 1, 1.5) / 10) * 10 },
                new TlCost { Kind = "iron", N = TOA_IRON * n },
                new TlCost { Kind = "ore", Id = ToaOre(n + 1), N = TOA_ORE * n * (d.OwnKind == null ? 2 : 1) },
            };
            if (d.OwnKind != null) l.Add(new TlCost { Kind = d.OwnKind, Id = d.OwnId, N = d.OwnN * n });
            return l.ToArray();
        }

        /// <summary>
        /// Hiệu quả mỗi cấp trên 1 (k = cấp − 1), cộng thẳng vào xác suất, hệ số đang có: Linh điền cơ hội thu thêm 1 +TOA_FARM_OUT, sâu bệnh
        /// ×(1 − TOA_PEST × k); Linh súc viên cơ hội nhặt thêm 1 +TOA_GATHER, da lông HIDE_P + TOA_HIDE × k; Tổ Linh Thú kinh nghiệm linh thú
        /// ×(1 + TOA_EXP × k), chăm chỉ mất mỗi ngày DILIGENT_WORK − TOA_DILIGENT × k; Đan phòng tỷ lệ thành +TOA_BREW điểm (thay nâng lò);
        /// Khí Phường tỷ lệ thành +TOA_FORGE điểm; Mỏ cơ hội thêm 1 khoáng +TOA_MINE_OUT, bị thương ×(1 − TOA_MINE_HURT × k); Kho giá bán và bản
        /// nguyên luyện hóa ×(1 + TOA_SELL × k), ×(1 + TOA_REFINE × k); Bến Hư Không đơn treo ORDER_SLOTS + cấp ÷ TOA_ORDER_EVERY, bản nguyên
        /// giao đơn ×(1 + TOA_ORDER_UY × k)
        /// </summary>
        public const double TOA_FARM_OUT = 0.02, TOA_PEST = 0.04, TOA_GATHER = 0.02, TOA_HIDE = 0.02, TOA_EXP = 0.05, TOA_DILIGENT = 0.1,
            TOA_BREW = 2, TOA_FORGE = 1, TOA_MINE_OUT = 0.02, TOA_MINE_HURT = 0.04, TOA_SELL = 0.02, TOA_REFINE = 0.02, TOA_ORDER_UY = 0.03;
        public const int TOA_ORDER_EVERY = 4;
        /// <summary>Số đơn ủy thác treo cùng lúc theo cấp Bến Hư Không: 3, thêm 1 ở cấp 4, 8, 12</summary>
        public static int OrderSlots(double benLvl) => ORDER_SLOTS + (int)Math.Floor(Math.Max(1, benLvl) / TOA_ORDER_EVERY);

        /// <summary>
        /// Các dòng hiệu quả của tòa ở cấp lvl, mỗi dòng (tên, giá trị) để màn Nâng cấp hiện "trước › sau" bằng hai lần gọi (cấp, cấp + 1)
        /// </summary>
        public static (string name, string value)[] ToaLines(string id, double lvl)
        {
            double k = Math.Max(0, Math.Floor(lvl) - 1);
            string P(double v) => Pct(v);
            string Pts(double v) => (v >= 0 ? "+" : "") + LacKiem.Core.Js.Num(Math.Round(v * 10) / 10).Replace('.', ',');
            switch (id)
            {
                case "ruong": return new[] { ("Cơ hội thu thêm 1", "+" + P(TOA_FARM_OUT * k)), ("Sâu bệnh", "−" + P(TOA_PEST * k)) };
                case "suc": return new[] { ("Cơ hội nhặt thêm 1 sản vật", "+" + P(TOA_GATHER * k)), ("Da lông", P(HIDE_P + TOA_HIDE * k)) };
                case "to": return new[] { ("Kinh nghiệm linh thú", "+" + P(TOA_EXP * k)), ("Chăm chỉ mất mỗi ngày làm", LacKiem.Core.Js.Num(Math.Round((DILIGENT_WORK - TOA_DILIGENT * k) * 10) / 10).Replace('.', ',')) };
                case "dan": return new[] { ("Tỷ lệ thành khai lò", Pts(TOA_BREW * k) + " điểm") };
                case "khi": return new[] { ("Tỷ lệ thành chế đồ", LacKiem.Core.Js.Num(FORGE_RATE + TOA_FORGE * k) + "%") };
                case "mo": return new[] { ("Cơ hội thêm 1 khoáng", "+" + P(TOA_MINE_OUT * k)), ("Bị thương", "−" + P(TOA_MINE_HURT * k)) };
                case "kho": return new[] { ("Giá bán ở Kho", "+" + P(TOA_SELL * k)), ("Bản nguyên khi luyện hóa ở Kho", "+" + P(TOA_REFINE * k)) };
                case "ben": return new[] { ("Đơn ủy thác treo cùng lúc", LacKiem.Core.Js.Num(OrderSlots(k + 1))), ("Bản nguyên khi giao đơn", "+" + P(TOA_ORDER_UY * k)) };
            }
            return new (string, string)[0];
        }

        /* ---------- Chữ hiển thị của agent thiết kế (giao-dien/tieu-the-gioi.md mục 6) ---------- */
        /// <summary>Lời dẫn của 12 cảnh, hiện lúc lên cảnh và ở Điện Lõi</summary>
        public static readonly string[] REALM_LORE =
        {
            "Chưa có trời, chưa có đất, chưa có cả chỗ ngồi. Bù lại chưa ai phá được gì, và cũng chưa ai đòi ngươi đóng tiền chợ.",
            "Có cỏ, có đất, có người than mỏi lưng. Ba dấu hiệu chắc chắn của một thế giới thật. Con gà đầu tiên đã kịp ăn mất nắm hạt giống đầu tiên.",
            "Linh khí dày tới mức phơi quần áo ba ngày không khô. Linh thú bảo lông ẩm tu luyện nhanh hơn, chắc để đỡ phải tắm.",
            "Trong động có trời, trong trời có mây, trên mây có người đòi tăng khẩu phần. Ngươi giả vờ không nghe, tiếng vọng nhắc lại đủ bảy lần.",
            "Đất lành chim đậu. Chim đậu xong thì ăn hạt giống, ăn xong thì rủ thêm họ hàng. Cũng may cái phúc này chia đều cho cả hàng rào.",
            "Nói là nhỏ nhưng đủ rộng để lạc đường đi ăn cơm. Người ta vẽ bản đồ, rồi lạc luôn chỗ để bản đồ.",
            "Không lớn, không nhỏ, vừa đúng cỡ để hàng xóm ganh tị. Mà ngươi làm gì có hàng xóm, nên linh thú phải thay phiên nhau ganh tị giúp.",
            "Đi từ đầu này tới đầu kia mất một buổi, tới nơi thì quên định làm gì. Đi về thì nhớ ra, nên lại phải đi.",
            "Trời màu huyền, đất màu hoàng, ví màu trống. Cổ nhân bảo trời đất vốn thế, chỉ cái ví là do ngươi tự làm.",
            "Trống rỗng một cách sang trọng. Ai hỏi sao không có gì thì đáp là cố ý, ai hỏi nữa thì nhắm mắt làm ra vẻ đang nhập định.",
            "Trước khi có trời đất đã có một hàng người chờ ở cửa Kho. Không ai biết họ chờ gì, nhưng không ai dám rời chỗ vì sợ mất lượt.",
            "Không còn giới hạn nào nữa, trừ giờ đi ngủ. Bước qua cảnh này là hết đường để tiến, chỉ còn đường về ăn cơm.",
        };
        /// <summary>Câu báo khi Khí Phường chế thành, hỏng; màn mở đầu cho save đã có Thế Lực</summary>
        public const string FORGE_OK = "Lò kêu keng một tiếng, thợ rèn giả vờ không ngạc nhiên.", FORGE_FAIL = "Lò ợ một cái, nguyên liệu thành kỷ niệm.",
            OPEN_OLD = "Sơn môn cũ của ngươi đã dọn cả vào đây. Không ai làm rơi con gà nào.";

        /* ---------- Khai ngộ, thần thông (tieu-the-gioi.md mục 4) ---------- */
        /// <summary>
        /// 12 thần thông bị động. Effect: dr giảm sát thương nhận, dmg tăng sát thương, crit chí mạng, acc chính xác, dodge né tránh, speed tốc chạy,
        /// hpReg, mpReg hồi máu, nội lực mỗi giây theo phần tối đa, leech hút máu, thorns phản sát thương, shield khiên Bất Diệt, luck kinh nghiệm
        /// và rơi đồ. Per là tác dụng mỗi cấp (phần, 0,002 là 0,2%)
        /// </summary>
        public static readonly TlThanDef[] THAN =
        {
            new TlThanDef { Id = "kim_cuong", Name = "Kim Cương Thể", Effect = "dr", Per = 0.002, Desc = "giảm sát thương nhận", Lore = "Đứng yên cho người ta đánh, người đánh mỏi tay trước. Nhược điểm duy nhất là đi may áo, kim của thợ gãy mất sáu cây." },
            new TlThanDef { Id = "pha_quan", Name = "Phá Quân", Effect = "dmg", Per = 0.002, Desc = "tăng sát thương gây ra", Lore = "Một mình xông vào, cả đám xông ra. Lúc ngoảnh lại khoe với đồng đội mới nhớ mình đi một mình." },
            new TlThanDef { Id = "hoi_tam", Name = "Hội Tâm", Effect = "crit", Per = 0.0015, Desc = "chí mạng", Lore = "Đánh trúng đúng chỗ đau nhất, hoàn toàn do tình cờ. Cứ gật gù như đã tính trước, đừng ai kể ra là lúc đó ngươi trượt chân." },
            new TlThanDef { Id = "thien_nhan", Name = "Thiên Nhãn", Effect = "acc", Per = 0.0025, Desc = "chính xác", Lore = "Thấy rõ con muỗi đậu cách ba dặm, đếm được cả chân. Chìa khóa cầm trên tay thì vẫn tìm cả buổi." },
            new TlThanDef { Id = "luu_van", Name = "Lưu Vân", Effect = "dodge", Per = 0.0015, Desc = "né tránh", Lore = "Đòn tới thì người hóa mây bay đi. Chủ nợ tới cũng dùng được, có điều chủ nợ thường mang theo quạt." },
            new TlThanDef { Id = "truy_phong", Name = "Truy Phong", Effect = "speed", Per = 0.0025, Desc = "tốc chạy", Lore = "Chạy nhanh tới mức cái bóng phải xin nghỉ giữa đường. Gió đuổi theo hỏi đi đâu mà vội, ngươi cũng không biết." },
            new TlThanDef { Id = "hoi_xuan", Name = "Hồi Xuân", Effect = "hpReg", Per = 0.0001, Desc = "hồi máu tối đa mỗi giây", Lore = "Vết thương tự lành, chỉ để lại vết sẹo làm vốn kể chuyện. Kể lần thứ mười thì con heo rừng đã thành con rồng." },
            new TlThanDef { Id = "linh_tuyen", Name = "Linh Tuyền", Effect = "mpReg", Per = 0.0002, Desc = "hồi nội lực tối đa mỗi giây", Lore = "Trong bụng có một con suối, chảy róc rách suốt ngày đêm. Đừng nhảy mạnh, và đừng đứng cạnh người đang buồn đi giải." },
            new TlThanDef { Id = "hap_huyet", Name = "Hấp Huyết", Effect = "leech", Per = 0.001, Desc = "hút máu theo sát thương gây ra", Lore = "Muỗi cũng tu tiên được, miễn là kiên trì và chưa bị vỗ. Môn này do một con muỗi sống ba trăm năm truyền lại." },
            new TlThanDef { Id = "phan_chan", Name = "Phản Chấn", Effect = "thorns", Per = 0.0025, Desc = "phản lại sát thương nhận", Lore = "Đánh ta một, tự đau một chút, coi như phí dịch vụ. Có tên cướp đấm xong ngồi khóc, ngươi phải dỗ mãi mới nín." },
            new TlThanDef { Id = "bat_diet", Name = "Bất Diệt", Effect = "shield", Per = 0.005, Desc = "khiên theo máu tối đa khi dưới 30% máu, 90 giây một lần", Lore = "Tưởng xong rồi, hóa ra mới nghỉ giữa hiệp. Thầy lang đã hai lần viết giấy báo tử, hai lần bị đòi lại tiền giấy." },
            new TlThanDef { Id = "co_duyen", Name = "Cơ Duyên", Effect = "luck", Per = 0.0025, Desc = "kinh nghiệm và rơi đồ", Lore = "Vấp hòn đá cũng lòi ra bí kíp, ngã xuống vực thì gặp cao nhân. Hữu duyên thật, chỉ có hai đầu gối là không đồng ý." },
        };
        public static TlThanDef Than(string id) { if (id == null) return null; foreach (var d in THAN) if (d.Id == id) return d; return null; }
        /// <summary>Cấp tối đa, số ô vận cùng lúc; lên cấp n → n + 1 tốn 1 + n ÷ 5 mảnh (làm tròn xuống)</summary>
        public const int THAN_MAX = 40, THAN_SLOTS = 4;
        public static int ThanCost(double n) => 1 + (int)Math.Floor(n / 5);
        /// <summary>Lượt Khai ngộ mua thêm bằng bản nguyên: lượt đầu mỗi ngày thật ROLL_PRICE, mỗi lượt sau trong ngày gấp đôi</summary>
        public const double ROLL_PRICE = 20000;
        /// <summary>Bất Diệt: dưới SHIELD_AT máu thì khiên Per × cấp máu tối đa, giữ SHIELD_T giây, SHIELD_CD giây một lần</summary>
        public const double SHIELD_AT = 0.3, SHIELD_CD = 90, SHIELD_T = 10;
        /// <summary>Tổng tác dụng của khóa effect từ các thần thông đang vận (ô) của t; không có thì 0</summary>
        public static double ThanBonus(LacKiem.Sim.TlState t, string effect)
        {
            if (t?.Slots == null || t.Than == null) return 0; double v = 0;
            for (int i = 0; i < t.Slots.Count; i++) { var d = Than(t.Slots[i]); if (d != null && d.Effect == effect) v += d.Per * Math.Max(0, Math.Min(THAN_MAX, t.Than[d.Id])); }
            return v;
        }

        /* ---------- Kho ---------- */
        /// <summary>Khóa kho của dược liệu (loại cây, bậc 0..3), của đan (đan phương, phẩm 0..3), của hạt</summary>
        public static string HerbKey(string crop, int grade) => crop + "@" + grade;
        public static string PillKey(string recipe, int qual) => recipe + "@" + qual;
        public static string SeedKey(string crop) => "hat_" + crop;
        /// <summary>Tách khóa kho "mã@bậc"; khóa hạt trả bậc −1</summary>
        public static (string id, int lvl) Split(string key)
        {
            if (key == null) return (null, -1);
            int i = key.LastIndexOf('@'); if (i < 0) return (key, -1);
            return int.TryParse(key.Substring(i + 1), out int n) ? (key.Substring(0, i), n) : (key, -1);
        }

        /// <summary>Giá bán một món trong kho (nguyên khí, làm tròn xuống); hạt không bán được (0)</summary>
        public static double SellPrice(string key)
        {
            if (key != null && key.StartsWith("sv_")) { var gd = Good(key.Substring(3)); return gd != null ? gd.Price : 0; }
            if (key != null && key.StartsWith("kh_")) { var od = Ore(key.Substring(3)); return od != null ? od.Price : 0; }
            var (id, n) = Split(key); if (n < 0) return 0;
            var c = Crop(id); if (c != null && n < GRADES.Length) return Math.Floor(c.Price * GRADES[n].PriceK);
            var r = Recipe(id); if (r != null && n < QUALS.Length) return Math.Floor(r.Price * QUALS[n].PriceK);
            return 0;
        }

        /// <summary>Tên hiển thị một món trong kho: "Thanh Linh Thảo (Lâu Năm)", "Hồi Khí Đan (Thượng phẩm)", "Hạt Thanh Linh Thảo"</summary>
        public static string ItemName(string key)
        {
            if (key != null && key.StartsWith("hat_")) { var sc = Crop(key.Substring(4)); return sc != null ? "Hạt " + sc.Name : key; }
            if (key != null && key.StartsWith("sv_")) { var gd = Good(key.Substring(3)); return gd != null ? gd.Name : key; }
            if (key != null && key.StartsWith("kh_")) { var od = Ore(key.Substring(3)); return od != null ? od.Name : key; }
            var (id, n) = Split(key);
            var c = Crop(id); if (c != null && n >= 0 && n < GRADES.Length) return c.Name + " (" + GRADES[n].Name + ")";
            var r = Recipe(id); if (r != null && n >= 0 && n < QUALS.Length) return r.Name + " (" + QUALS[n].Name + ")";
            return key ?? "";
        }

        /* ---------- Đan trong túi nhân vật ---------- */
        /// <summary>Đan lấy ra túi (c.Mats) có khóa "tl_&lt;đan phương&gt;_&lt;phẩm&gt;"; chỉ đan có công dụng với nhân vật (Use) lấy ra được</summary>
        public const string BAG_PREFIX = "tl_";
        public static readonly string[] BAG_RECIPES = Array.ConvertAll(Array.FindAll(RECIPES, r => r.Use != null), r => r.Id);
        public static string BagId(string recipe, int qual) => BAG_PREFIX + recipe + "_" + qual;
        /// <summary>Hồi chiêu (giây) của Hồi Khí Đan trong túi, dùng chung với bình nội lực</summary>
        public const double MP_CD = 6;
        /// <summary>Phần nội lực tối đa một viên Hồi Khí Đan phẩm q hồi lại</summary>
        public static double MpRestore(int q) => MP_RESTORE * QUALS[Math.Max(0, Math.Min(QUALS.Length - 1, q))].EffK;

        static readonly Dictionary<string, GoodsLook> looks = new Dictionary<string, GoodsLook>();
        /// <summary>Thẻ món hàng của đan Tiểu Thế Giới trong túi (ItemLooks.Goods tìm tới đây); không phải đan Tiểu Thế Giới thì null</summary>
        public static GoodsLook Look(string id)
        {
            var (r, q) = BagSplit(id); if (r == null) return null;
            if (looks.TryGetValue(id, out var g)) return g;
            var rd = Recipe(r);
            return looks[id] = new GoodsLook
            {
                Name = rd.Name + " (" + QUALS[q].Name + ")", Kind = "Đan Tiểu Thế Giới", Art = "tlart:" + r, Quality = q + 1,
                Desc = rd.Use == "mp" ? "Đan luyện ở lò Tiểu Thế Giới. Cất lại kho thì không được; dùng hết rồi luyện mẻ khác."
                    : "Đan luyện ở lò Tiểu Thế Giới, dùng thì có tác dụng mãi mãi. Cất lại kho thì không được.",
            };
        }
        /// <summary>Dòng công dụng của đan Tiểu Thế Giới trong túi; không phải thì null</summary>
        public static string UseLine(string id)
        {
            var (r, q) = BagSplit(id); if (r == null) return null;
            var rd = Recipe(r);
            switch (rd.Use)
            {
                case "mp": return $"Dùng: hồi {Math.Round(MpRestore(q) * 100)}% nội lực tối đa, chung hồi chiêu với bình nội lực.";
                case "stat": return $"Dùng: {PillStatName(rd.Stat)} +{Pct(STAT_PCT[q])} mãi mãi; đan cộng mỗi chỉ số tối đa {Pct(PILL_CAP)}.";
                case "xp": return $"Dùng: +{Pct(XP_PCT[q])} kinh nghiệm của cấp đang đứng; mỗi ngày tối đa {TUVI_DAY} viên.";
                case "pts": return $"Dùng: +{LacKiem.Core.Js.Grp(rd.Pts)} điểm tiềm năng mãi mãi, giữ khi tẩy điểm, trùng sinh; {NgoLimit(rd)}.";
                default: return "Chưa có công dụng với nhân vật.";
            }
        }
        /// <summary>Công dụng của một đan phương với nhân vật, gộp các phẩm (Đan phòng hiện lúc chọn đan)</summary>
        public static string RecipeUse(TlRecipeDef rd)
        {
            int top = QUALS.Length - 1;
            switch (rd.Use)
            {
                case "mp": return $"Dùng cho nhân vật: hồi {Math.Round(MpRestore(0) * 100)}% tới {Math.Round(MpRestore(top) * 100)}% nội lực tối đa theo phẩm.";
                case "stat": return $"Dùng cho nhân vật: {PillStatName(rd.Stat)} +{Pct(STAT_PCT[0])} tới +{Pct(STAT_PCT[top])} mãi mãi theo phẩm, đan cộng tối đa {Pct(PILL_CAP)}.";
                case "xp": return $"Dùng cho nhân vật: +{Pct(XP_PCT[0])} tới +{Pct(XP_PCT[top])} kinh nghiệm của cấp đang đứng theo phẩm, mỗi ngày tối đa {TUVI_DAY} viên.";
                case "pts": return $"Dùng cho nhân vật: +{LacKiem.Core.Js.Grp(rd.Pts)} điểm tiềm năng mãi mãi, giữ khi tẩy điểm, trùng sinh; {NgoLimit(rd)}.";
                default: return null;
            }
        }
        /// <summary>Phần trăm viết kiểu Việt: 0,0015 thành "0,15%"; dưới 1% giữ hai chữ số lẻ (0,0001 thành "0,01%")</summary>
        public static string Pct(double v) => LacKiem.Core.Js.Num(Math.Abs(v) < 0.01 ? Math.Round(v * 10000) / 100 : Math.Round(v * 1000) / 10).Replace('.', ',') + "%";
        /// <summary>Đan này dùng được trên người (nút Dùng ở Túi đồ)</summary>
        public static bool Usable(string id) { var (r, _) = BagSplit(id); return r != null && Recipe(r).Use != null;
        }

        /// <summary>Các khóa đan Tiểu Thế Giới đang có trong túi (để Túi đồ liệt kê), phẩm thấp trước</summary>
        public static List<string> BagOwned(LacKiem.Core.JsMap<double> mats)
        {
            var r = new List<string>(); if (mats == null) return r;
            foreach (var rid in BAG_RECIPES) for (int q = 0; q < QUALS.Length; q++) { var id = BagId(rid, q); if (mats[id] >= 1) r.Add(id); }
            return r;
        }

        /// <summary>Tách khóa đan trong túi; không phải đan Tiểu Thế Giới thì (null, −1)</summary>
        public static (string recipe, int qual) BagSplit(string id)
        {
            if (id == null || !id.StartsWith(BAG_PREFIX)) return (null, -1);
            int i = id.LastIndexOf('_'); if (i <= BAG_PREFIX.Length) return (null, -1);
            var r = id.Substring(BAG_PREFIX.Length, i - BAG_PREFIX.Length);
            return Recipe(r) != null && int.TryParse(id.Substring(i + 1), out int q) && q >= 0 && q < QUALS.Length ? (r, q) : (null, -1);
        }
    }
}
