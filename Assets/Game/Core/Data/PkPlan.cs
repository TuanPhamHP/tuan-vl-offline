// Kế đánh PK theo nhánh của người chơi ảo (docs/thiet-ke/pk-ai.md mục 3; chủ dự án 26/12/2026: "combo chiêu thì nga mi tục gia và võ đang
// tục gia rất là mạnh đấy nhé"). Mỗi nhánh có các chuỗi combo chuẩn của người chơi giỏi (nguồn: bài người chơi 52pk 2005–2013, ghi chép đầy
// đủ ở ~/personal/lackiem-scratch-backup/loi-dai-ai/combo-nhanh.md), có điều kiện mở và điều kiện từng bước; bộ não (Sim/Game.Pk.Plan.cs) theo
// chuỗi khi mở được, không thì chấm điểm chiêu chung. Chỉ dùng chiêu, số của người chơi.
namespace LacKiem.Data
{
    /// <summary>
    /// Một bước của chuỗi: chiêu (Id, "a|b" là chiêu đầu tiên dùng được), điều kiện (If: các mục cách bằng dấu phẩy, đều phải đúng: held đối
    /// thủ đang dính khống chế, free không dính, near:X cách tới X ô, far:X cách từ X ô, melee/ranged đối thủ cận chiến hay đánh xa, low:X máu
    /// mình dưới phần X, tlow:X máu đối thủ dưới X, thp:X máu đối thủ từ X, rush đối thủ đang lao vào (khoảng cách giảm nhanh), casting:X đối thủ đang niệm chiêu còn từ X giây, mp:X nội lực từ phần X,
    /// song:X đối thủ trong vùng khúc đàn sẵn sàng rộng nhất, cách mép vào trong từ X ô, hidden mình đang tàng hình, noinv mình không còn vô địch)
    /// </summary>
    public class PkStep
    {
        public string Id, If;
        /// <summary>Chiêu khống chế phải dính mới đi tiếp (trượt thì bỏ chuỗi)</summary>
        public bool Land;
        /// <summary>Chưa dùng được ngay (hồi chiêu, nội lực, điều kiện) thì bỏ qua bước này</summary>
        public bool Opt;
        /// <summary>Khúc đàn: dừng khi nào ("land" đối thủ dính khống chế của khúc, số giây, "end" tấu hết)</summary>
        public string Cut;
        /// <summary>Chờ chiêu hồi tối đa chừng này giây rồi mới bỏ chuỗi (mặc định PkPlans.WAIT)</summary>
        public double Wait = -1;
    }

    /// <summary>Một chuỗi combo: tên, gặp đối thủ nào (melee, ranged, null là mọi kiểu), điều kiện mở (như PkStep.If), các bước, nguồn</summary>
    public class PkChain
    {
        public string Name, Vs, If, Src;
        public PkStep[] Steps;
        /// <summary>Bật trận (PkPlanDef.Toggle) khi mở chuỗi này</summary>
        public bool Toggle;
        /// <summary>Giây tối thiểu giữa hai lần mở chuỗi này</summary>
        public double Every = 4;
    }

    /// <summary>Kế đánh của một nhánh: trận bật tắt (giữ khi nội lực đủ), các chuỗi theo thứ tự ưu tiên</summary>
    public class PkPlanDef
    {
        public string Branch, Toggle, Src;
        /// <summary>Trận bật suốt trận (true) hay chỉ khi mở chuỗi có Toggle (false)</summary>
        public bool ToggleAlways;
        /// <summary>Khoảng cách muốn giữ với đối thủ (ô); 0 là theo tầm chiêu như bộ não chung tự tính (Cầm phải ngồi trong vùng khúc đàn)</summary>
        public double Keep;
        public PkChain[] Chains;
    }

    public static class PkPlans
    {
        /// <summary>Chờ chiêu của bước hồi tối đa (giây); chuỗi quá CHAIN_MAX giây chưa xong thì bỏ</summary>
        public const double WAIT = 1.2, CHAIN_MAX = 16;
        /// <summary>Trận bật tắt: tắt khi nội lực dưới TOGGLE_OFF, bật lại khi từ TOGGLE_ON</summary>
        public const double TOGGLE_OFF = 0.3, TOGGLE_ON = 0.55;
        /// <summary>Khúc đàn: đối thủ ở ngoài vùng khúc quá chừng này giây thì Đoạn Thủy dừng khúc</summary>
        public const double SONG_OUT = 1.2;
        /// <summary>Khúc đàn: chỉ ngồi tấu khi đối thủ ở trong vùng khúc, cách mép vào trong ít nhất chừng này ô</summary>
        public const double SONG_IN = 0.4;
        /// <summary>Đoạn Thủy Tâm Pháp (dừng khúc ngay, Skills.SONG_CUT của người chơi)</summary>
        public const string SONG_CUT = "jx94";

        static PkStep S(string id, string cond = null, bool land = false, bool opt = false, string cut = null, double wait = -1) => new PkStep { Id = id, If = cond, Land = land, Opt = opt, Cut = cut, Wait = wait };

        public static readonly PkPlanDef[] ALL =
        {
            // Nga Mi Tục Gia (Cầm): "loạn + định + Tùy Ý"; ra chữ thì Đoạn Thủy đổi khúc ("出字断水"); chỉ vào sát khi đối thủ đang loạn, định
            new PkPlanDef { Branch = "jx9", Src = "combo-nhanh.md mục 2 [C9][C13][C15][C19]", Chains = new[]
            {
                // Đối thủ đang bị giữ (choáng, ngủ, loạn, định) trong vùng khúc: Tùy Ý dồn, Mê Tâm nối, Phần Cầm kết
                new PkChain { Name = "Xả khi đối thủ bị giữ", If = "held,near:3.6", Every = 2, Src = "C9, C19", Steps = new[]
                    { S("jx91", "held", cut: "end"), S("jx101", opt: true, cut: "end"), S("jx99", opt: true) } },
                new PkChain { Name = "Bích Hải đẩy kẻ áp sát", Vs = "melee", If = "near:2.2,rush", Every = 6, Src = "C9, C13", Steps = new[] { S("jx406") } },
                // Đối thủ đang niệm chiêu dài (đứng yên, chưa né được) trong vùng khúc: ngồi Tùy Ý, Mê Tâm ngay ("đánh lúc đối thủ ra đòn")
                new PkChain { Name = "Chen lúc đối thủ niệm", If = "casting:0.8,near:3.6", Every = 2, Src = "nghien-cuu-pk.md mục 3 ý 3", Steps = new[]
                    { S("jx91|jx101", cut: "end") } },
                // Đối thủ vào vùng khúc: rải khống chế (loạn, định, ngủ), ra chữ thì Đoạn Thủy đổi sang Tùy Ý, Mê Tâm
                new PkChain { Name = "Loạn, định rồi xả", If = "song:0.8", Every = 2, Src = "C9, C13, C19", Steps = new[]
                    { S("jx97|jx100|jx95", cut: "land"), S("jx91", "held", cut: "end", opt: true), S("jx101", opt: true, cut: "end"), S("jx99", opt: true) } },
                new PkChain { Name = "Mê Tâm sát người", If = "near:2.6", Every = 3, Src = "C16, C3", Steps = new[] { S("jx101", cut: "end"), S("jx99", opt: true) } },
                // Đối thủ ở ngoài vùng khúc: đánh xa bằng Phần Cầm, Bích Hải (đòn ngoại công, đánh lui) như Cầm giữ khoảng cách
                new PkChain { Name = "Phần Cầm, Bích Hải từ xa", If = "far:3.2", Every = 4, Src = "C4, C9, C20", Steps = new[] { S("jx99", opt: true), S("jx406", opt: true) } },
            } },
            // Võ Đang Tục Gia (Bút): có Quân Tử thì giết, Quân Tử đang hồi thì mài bằng Thế Vân + Thiếu Dương; Tàn Ảnh vô địch khi bị khống chế, máu thấp
            new PkPlanDef { Branch = "jx15", Toggle = "jx155", Src = "combo-nhanh.md mục 3 [B7][B8][B9][B11][B14][B22]", Chains = new[]
            {
                // Tàn Ảnh làm phòng thủ trước rồi mới làm đòn: mất máu thì tàng hình vô địch 10 giây, hết vô địch thì rơi xuống Tàn Ảnh Thích
                new PkChain { Name = "Tàn Ảnh thủ", If = "low:0.9", Every = 1, Src = "B10, B12, B16, B23", Steps = new[] { S("jx156") } },
                new PkChain { Name = "Tàn Ảnh Thích", If = "hidden,noinv", Every = 1, Src = "B10, B14", Steps = new[] { S("jx156"), S("jx152", opt: true), S("jx158", opt: true) } },
                new PkChain { Name = "Quân Tử giết", If = "free", Every = 6, Src = "B9, B11, B14", Steps = new[]
                    { S("jx410", land: true), S("jx157|jx151", "far:2", opt: true), S("jx152"), S("jx158", opt: true), S("jx153", opt: true) } },
                new PkChain { Name = "Thiếu Âm máu dày", Vs = "melee", If = "thp:0.6", Every = 6, Src = "B8, B22", Steps = new[]
                    { S("jx410", land: true), S("jx151", "far:2", opt: true), S("jx154"), S("jx158", opt: true) } },
            } },
            // Thiếu Lâm Võ Tông: chuỗi quyền cước theo tụ khí ở Game.Pk.Kit.cs (PkQiPick); La Hán Trận bật khi đuổi
            new PkPlanDef { Branch = "votong", Toggle = "jx40", ToggleAlways = true, Src = "combo-nhanh.md mục 4", Chains = new PkChain[0] },
            // Thiếu Lâm Tục Gia: để đối thủ ra tay trước, Xả Thân ngắt rồi Đạt Ma, Kim Cang Phục Ma Khuyên, Nhiên Mộc, Vô Thường
            new PkPlanDef { Branch = "jx2", Src = "combo-nhanh.md mục 5", Chains = new[]
            {
                new PkChain { Name = "Xả Thân vào", If = "far:2.5", Every = 8, Src = "mục 5", Steps = new[]
                    { S("jx29"), S("jx31", opt: true), S("jx401", opt: true), S("jx27", opt: true), S("jx28", opt: true) } },
                new PkChain { Name = "Đao côn liền", If = "near:2.5", Every = 3, Src = "mục 5", Steps = new[] { S("jx27"), S("jx28", opt: true), S("jx31", opt: true) } },
            } },
            // Thiếu Lâm Thiền Tăng: Bất Động đặt xa, Đà Lôi Phá hai lần, Cà Sa; bị áp sát thì Sư Tử Hống rồi Đà Lôi Phá
            new PkPlanDef { Branch = "jx3", Src = "combo-nhanh.md mục 6", Chains = new[]
            {
                new PkChain { Name = "Sư Tử Hống khi bị áp sát", If = "near:3", Every = 8, Src = "mục 6", Steps = new[] { S("jx54", land: true), S("jx51"), S("jx51", opt: true), S("jx52", opt: true) } },
                new PkChain { Name = "Bất Động đặt xa", If = "far:3", Every = 6, Src = "mục 6", Steps = new[] { S("jx55", land: true), S("jx51"), S("jx51", opt: true), S("jx52", opt: true) } },
            } },
            // Võ Đang Đạo Gia: Lạc Sương + Triền Mộng, Bôn Lôi, Tích Dương, Vô Hình Kiếm, Thái Thanh, Lưỡng Nghi, Liệt Diệm; Bôn Lôi không đẩy thì không Tích Dương
            new PkPlanDef { Branch = "daogia", Src = "combo-nhanh.md mục 7", Chains = new[]
            {
                new PkChain { Name = "Phủ chậm rồi dồn", Every = 6, Src = "mục 7", Steps = new[]
                    { S("jx135|jx134", land: true), S("jx134", opt: true), S("jx131", opt: true), S("jx136", opt: true), S("jx409", opt: true), S("jx133", opt: true), S("jx139", opt: true), S("jx130", opt: true) } },
            } },
            // Nga Mi Phật Gia: không để đứt tăng sức, Như Ý, Ngọc Nữ, hồi máu khi đối thủ lùi
            new PkPlanDef { Branch = "jx8", Toggle = "jx80", ToggleAlways = true, Src = "combo-nhanh.md mục 8", Chains = new PkChain[0] },
            // Đường Môn Ám Khí: bẫy ngủ, loạn rồi Xuyên Tâm, Tỏa Mệnh, Truy Tâm + Bạo Vũ; ngủ thì Mãn Thiên; đánh trong 20 giây Hàm Sa
            new PkPlanDef { Branch = "jx6", Src = "combo-nhanh.md mục 9", Chains = new[]
            {
                new PkChain { Name = "Bạo Vũ rồi Mãn Thiên", If = "held", Every = 4, Src = "mục 9", Steps = new[] { S("jx70"), S("jx73", opt: true) } },
            } },
            // Đường Môn Nhậm Hiệp (suy luận từ mô tả chiêu): Linh Tê Truy Mệnh, Mê Tung Thuấn Bộ, Linh Lung Thích / Thê Phong Đoạt, Bích Lạc Nhẫn, Toái Mộng Băng
            new PkPlanDef { Branch = "jx31", Src = "combo-nhanh.md mục 10 (suy luận)", Chains = new[]
            {
                new PkChain { Name = "Hỗn Độn thoát khống chế", If = "low:0.5", Every = 30, Src = "suy luận", Steps = new[] { S("jx1879") } },
            } },
            // Ngũ Độc Tà Hiệp: thả thú, thú tới sát đối thủ thì Thi Bộc, Vạn Độc Đoạt Mệnh Đao, rồi ra
            new PkPlanDef { Branch = "jx20", Src = "combo-nhanh.md mục 11", Chains = new[]
            {
                new PkChain { Name = "Nổ xác rồi Vạn Độc", If = "near:6", Every = 5, Src = "mục 11", Steps = new[] { S("jx369", land: true), S("jx372"), S("jx368", opt: true) } },
            } },
            // Ngũ Độc Cổ Sư: Thi, Tâm, Huyết Cổ lên đối thủ, Vạn Cổ ra giữa, Phong Cổ khi có Huyết Cổ
            new PkPlanDef { Branch = "jx21", Src = "combo-nhanh.md mục 12", Chains = new PkChain[0] },
        };

        static System.Collections.Generic.Dictionary<string, PkPlanDef> byBranch;
        /// <summary>Nhánh tạm tắt kế đánh (bộ đo Tools/Sim so có và không có kế đánh; "all" là tắt hết)</summary>
        public static readonly System.Collections.Generic.HashSet<string> OFF = new System.Collections.Generic.HashSet<string>();
        /// <summary>Kế đánh của nhánh; null là chưa có</summary>
        public static PkPlanDef Of(string branch)
        {
            if (branch == null || OFF.Contains(branch) || OFF.Contains("all")) return null;
            if (byBranch == null) { var d = new System.Collections.Generic.Dictionary<string, PkPlanDef>(); foreach (var p in ALL) d[p.Branch] = p; byBranch = d; }
            return byBranch.TryGetValue(branch, out var x) ? x : null;
        }
    }
}
