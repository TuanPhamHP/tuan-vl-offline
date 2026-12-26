// Hội thoại giang hồ có mạch (docs/thiet-ke/giang-ho-hoi-thoai.md, chủ dự án giao 26/12/2026, chờ duyệt): tính cách cố định của bot,
// ma trận quan hệ mười phái, biệt danh phái, hằng nhịp và chủ đề. Kho câu sinh từ tài liệu ở GiangHoThoaiGen.cs; luật ở
// Sim/Game.GiangHo.Talk.cs. Mọi thứ ở đây là dữ liệu thuần, không ngẫu nhiên (tính cách băm từ id bằng GiangHo.Hash).
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>
    /// Một câu mẫu của kho: T là mẫu ([a|b], {khóa}); Tinh là các tính cách được nói câu này (null là ai cũng nói); Y là ý của câu hỏi, câu đáp
    /// (câu hỏi có ý chỉ được đáp bằng câu đáp cùng ý hay câu đáp không gắn ý)
    /// </summary>
    public sealed class GhLine
    {
        public readonly string T, Y; public readonly string[] Tinh;
        public GhLine(string t, string[] tinh, string y = null) { T = t; Tinh = tinh; Y = y; }
        public bool For(string tinh) => Tinh == null || Array.IndexOf(Tinh, tinh) >= 0;
    }

    /// <summary>
    /// Cảnh dựng sẵn nhiều lượt. Vai: điều kiện thô ("A=thieulam B=caibang/jx12 C@thayboi AB=T,G dem wb"); Loi: các câu theo thứ tự (vai,
    /// mẫu); Roles: các vai có câu, theo thứ tự chữ cái
    /// </summary>
    public sealed class GhCanh
    {
        public readonly string Id, Ten, ChuDe, Vai, Roles; public readonly (char Role, string T)[] Loi;
        public readonly Dictionary<char, string> Sect = new Dictionary<char, string>(), Branch = new Dictionary<char, string>();
        public readonly Dictionary<char, string[]> Tinh = new Dictionary<char, string[]>();
        public readonly List<(char A, char B, string Rels)> Rel = new List<(char, char, string)>();
        /// <summary>Chỉ diễn ban đêm (GiangHoThoai.IsNight); chỉ diễn khi đợt boss thế giới đang diễn ra</summary>
        public readonly bool Dem, Wb;

        public GhCanh(string id, string ten, string chude, string vai, string[] loi)
        {
            Id = id; Ten = ten; ChuDe = chude; Vai = vai;
            Loi = new (char, string)[loi.Length]; var rs = new SortedSet<char>();
            for (int i = 0; i < loi.Length; i++) { Loi[i] = (loi[i][0], loi[i].Substring(2)); rs.Add(loi[i][0]); }
            Roles = string.Concat(rs);
            foreach (var tok in (vai ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (tok == "dem") { Dem = true; continue; }
                if (tok == "wb") { Wb = true; continue; }
                if (tok.Length > 2 && tok[1] == '@') { Tinh[tok[0]] = tok.Substring(2).Split(','); continue; }
                if (tok.Length > 3 && tok[2] == '=' && char.IsUpper(tok[1])) { Rel.Add((tok[0], tok[1], tok.Substring(3).Replace(",", ""))); continue; }
                if (tok.Length > 2 && tok[1] == '=')
                {
                    var s = tok.Substring(2); int k = s.IndexOf('/');
                    if (k > 0) { Sect[tok[0]] = s.Substring(0, k); Branch[tok[0]] = s.Substring(k + 1); } else Sect[tok[0]] = s;
                }
            }
        }
    }

    /// <summary>
    /// Một tính cách: Toi, ToiNu là xưng (nam, nữ); Ban, BanNu là gọi người được nói tới (theo giới người đó); Khia: xác suất cà khịa khi đáp
    /// (trước khi cộng theo quan hệ phái); W: hệ số chủ đề hay nói (chủ đề không ghi là 1)
    /// </summary>
    public sealed class GhTinhDef
    {
        public string Id, Ten, Toi, ToiNu, Ban, BanNu; public double Khia; public Dictionary<string, double> W;
        public double TopicW(string topic) => W != null && W.TryGetValue(topic, out var w) ? w : 1;
    }

    public static class GiangHoThoai
    {
        /// <summary>Mạch kênh sống TOPIC_TTL giây sau câu cuối; câu tự nói có KEEP_P phần nói tiếp chủ đề đang sống</summary>
        public const double TOPIC_TTL = 150, KEEP_P = 0.55;
        /// <summary>Mỗi lượt tự nói ở kênh Thế giới có SCENE_P phần thử mở một cảnh; không diễn lại SCENE_RECENT cảnh gần nhất; câu cách nhau SCENE_GAP_MIN..MAX giây cộng thời gian gõ</summary>
        public const double SCENE_P = 0.3, SCENE_GAP_MIN = 2.5, SCENE_GAP_MAX = 7;
        public const int SCENE_RECENT = 40;
        /// <summary>
        /// Trong 60 giây gần nhất kênh Thế giới có CAP_SOFT câu của bot thì không mở câu tự nói, cảnh; tới CAP_HARD thì bỏ cả lời đáp. Chủ dự án
        /// chọn "đông vui hơn" ngày 26/12/2026: trần 20 câu mỗi phút, khoảng 30% lượt tự nói mở cảnh, nhịp tự nói nhân TALK_K
        /// </summary>
        public const int CAP_SOFT = 15, CAP_HARD = 20;
        public const double TALK_K = 1.4;
        /// <summary>Bot vừa tự nói thì SELF_CD giây sau mới được chọn tự nói tiếp</summary>
        public const double SELF_CD = 28;
        /// <summary>Câu riêng của tính cách được dùng thay câu chung cho các tình huống cũ với xác suất TINH_P</summary>
        public const double TINH_P = 0.65;
        /// <summary>Khi đã cà khịa: phần dùng câu chọc riêng của phái người kia theo quan hệ T, G, B; phụ họa mà quan hệ M, H thì KHEN_P phần khen phái người kia</summary>
        public const double CHOC_T = 0.65, CHOC_G = 0.5, CHOC_B = 0.12, KHEN_P = 0.25;
        /// <summary>Sau một câu chọc phái, BENH_P phần có người phái thân với người bị chọc đứng ra bênh</summary>
        public const double BENH_P = 0.3;
        /// <summary>Câu hỏi có HOI_REPLY_P phần có người đáp; người hỏi cảm ơn với CAMON_P; sau lời phụ họa CHEN_P phần có người thứ ba chen câu chốt</summary>
        public const double HOI_REPLY_P = 0.8, CAMON_P = 0.35, CHEN_P = 0.22;

        /// <summary>Thứ tự phái của ma trận REL</summary>
        public static readonly string[] SECTS = { "thieulam", "vodang", "ngami", "duongmon", "ngudoc", "caibang", "duonggia", "conlon", "minhgiao", "thuyyen" };
        /// <summary>
        /// Quan hệ phái (mục 3 của tài liệu): H huynh đệ, M đồng minh, B bình thường, G ganh, cà khịa, T thù, D đồng môn. Hàng, cột theo SECTS
        /// </summary>
        static readonly string[] REL_ROWS =
        {
            "DGMBGHMBTG",
            "GDMBBMMGTG",
            "MMDBTMMMTG",
            "BBBDTBMBBB",
            "GBTTDGBGMG",
            "HMMBGDMBMB",
            "MMMMBMDBTT",
            "BGMBGBBDTB",
            "TTTBMMTTDM",
            "GGGBGBTBMD",
        };

        /// <summary>Quan hệ hai phái (mã một chữ); phái lạ là B</summary>
        public static char RelSect(string a, string b)
        {
            int i = Array.IndexOf(SECTS, a), j = Array.IndexOf(SECTS, b);
            return i < 0 || j < 0 ? 'B' : REL_ROWS[i][j];
        }

        /// <summary>Hai cặp nhánh cùng phái tính là ganh: Cái Bang Tĩnh Y với Ô Y, Võ Đang Đạo Gia với Tục Gia</summary>
        static readonly string[] BRANCH_GANH = { "jx11|jx12", "daogia|jx15" };

        /// <summary>Quan hệ của hai người theo phái và nhánh</summary>
        public static char Rel(string sectA, string branchA, string sectB, string branchB)
        {
            char r = RelSect(sectA, sectB);
            if (r == 'D' && branchA != branchB)
                foreach (var p in BRANCH_GANH) if (p == branchA + "|" + branchB || p == branchB + "|" + branchA) return 'G';
            return r;
        }
        public static char Rel(GhDef a, GhDef b) => a == null || b == null ? 'B' : Rel(a.Sect, a.Branch, b.Sect, b.Branch);

        /// <summary>Cộng vào xác suất cà khịa theo quan hệ</summary>
        public static double KhiaBonus(char rel) => rel == 'T' ? 0.35 : rel == 'G' ? 0.25 : rel == 'M' ? -0.15 : rel == 'H' ? -0.25 : rel == 'D' ? -0.1 : 0;
        /// <summary>
        /// Xác suất cà khịa của tính cách t khi đáp người có quan hệ rel: phần cộng theo quan hệ nhân (0,4 + độ cà khịa của tính cách), nên gà
        /// mờ, tốt bụng gặp phái thù vẫn ít khi chọc, trẻ trâu thì gần như luôn chọc; kẹp 0,03..0,92
        /// </summary>
        public static double KhiaP(GhTinhDef t, char rel) => Math.Max(0.03, Math.Min(0.92, t.Khia + KhiaBonus(rel) * (0.4 + t.Khia)));
        /// <summary>Hệ số bốc phái {phai2} của câu tự nói theo quan hệ với phái người nói: hay nhắc phái thù, phái ganh</summary>
        public static double RivalW(char rel) => rel == 'T' ? 3 : rel == 'G' ? 2.5 : rel == 'M' ? 0.6 : rel == 'H' ? 0.4 : rel == 'D' ? 0 : 1;
        /// <summary>Hệ số được chọn đáp theo quan hệ với người nói: người phái thù, ganh, thân hay đáp hơn</summary>
        public static double ReplyW(char rel) => rel == 'T' ? 1.8 : rel == 'G' ? 1.6 : rel == 'H' ? 1.3 : rel == 'D' ? 1.3 : rel == 'M' ? 1.2 : 1;
        /// <summary>Phần câu cà khịa dùng câu chọc riêng của phái người kia</summary>
        public static double ChocP(char rel) => rel == 'T' ? CHOC_T : rel == 'G' ? CHOC_G : rel == 'B' ? CHOC_B : 0;

        /// <summary>Biệt danh phái dùng trong câu chọc ({biet})</summary>
        public static readonly Dictionary<string, string[]> BIET = new Dictionary<string, string[]>
        {
            ["thieulam"] = new[] { "đầu trọc", "sư Thiếu Lâm", "chú tiểu" },
            ["vodang"] = new[] { "đạo sĩ mũi trâu", "đạo sĩ Võ Đang", "thầy pháp" },
            ["ngami"] = new[] { "vú em Nga Mi", "ni cô", "hội buff máu" },
            ["duongmon"] = new[] { "dân ném phi tiêu", "Đường Môn bắn lén", "thợ đặt bẫy" },
            ["ngudoc"] = new[] { "dân nuôi sâu", "hội nuôi rắn", "thầy cổ" },
            ["caibang"] = new[] { "ăn mày", "hội cầm bát", "bang ăn xin" },
            ["duonggia"] = new[] { "lính Dương phủ", "kỵ binh", "quân nhà Dương" },
            ["conlon"] = new[] { "thầy cúng gọi sét", "đạo sĩ Côn Lôn", "hội vẽ bùa" },
            ["minhgiao"] = new[] { "ma giáo", "hội đốt lửa", "giáo đồ Minh Giáo" },
            ["thuyyen"] = new[] { "hội múa quạt", "hoa hồng có gai", "tiên nữ Thúy Yên" },
        };

        static Dictionary<string, double> W(params object[] kv)
        {
            var d = new Dictionary<string, double>();
            for (int i = 0; i + 1 < kv.Length; i += 2) d[(string)kv[i]] = Convert.ToDouble(kv[i + 1]);
            return d;
        }

        /// <summary>Mười hai tính cách (mục 4 của tài liệu)</summary>
        public static readonly GhTinhDef[] TINH =
        {
            new GhTinhDef { Id = "tauhai", Ten = "Tấu hài", Toi = "tui", ToiNu = "tui", Ban = "ông", BanNu = "bà", Khia = 0.35, W = W("doithuong", 2, "chet", 1.3, "caycap", 1.3, "sukien", 1.2) },
            new GhTinhDef { Id = "caycu", Ten = "Cay cú", Toi = "tôi", ToiNu = "tôi", Ban = "ông", BanNu = "bà", Khia = 0.6, W = W("chet", 2, "lag", 1.5, "cuonghoa", 2, "pk", 1.8, "tien", 1.2, "loidai", 1.3) },
            new GhTinhDef { Id = "khoedo", Ten = "Khoe đồ", Toi = "anh", ToiNu = "chị", Ban = "mấy chú", BanNu = "mấy chú", Khia = 0.5, W = W("khoe", 3, "ngua", 2.2, "cuonghoa", 1.4, "loidai", 1.3) },
            new GhTinhDef { Id = "thanhlag", Ten = "Thánh lag", Toi = "tôi", ToiNu = "tôi", Ban = "ông", BanNu = "bà", Khia = 0.25, W = W("lag", 3.5, "chet", 1.4, "phoban", 1.2) },
            new GhTinhDef { Id = "gamo", Ten = "Gà mờ", Toi = "em", ToiNu = "em", Ban = "anh", BanNu = "chị", Khia = 0.08, W = W("hoiduong", 3.5, "xin", 1.8, "chet", 1.2) },
            new GhTinhDef { Id = "daigia", Ten = "Đại gia", Toi = "anh", ToiNu = "chị", Ban = "chú em", BanNu = "cô em", Khia = 0.5, W = W("tien", 2.5, "khoe", 1.5, "ngua", 2, "daquy", 1.6, "bosstg", 1.3) },
            new GhTinhDef { Id = "laolang", Ten = "Lão làng", Toi = "ông", ToiNu = "bà", Ban = "mấy đứa", BanNu = "mấy đứa", Khia = 0.6, W = W("phai", 2, "caycap", 1.5, "pk", 1.2, "loidai", 1.2) },
            new GhTinhDef { Id = "tretrau", Ten = "Trẻ trâu", Toi = "tao", ToiNu = "tao", Ban = "mày", BanNu = "mày", Khia = 0.8, W = W("pk", 3, "loidai", 2.2, "phai", 2, "chientruong", 1.5) },
            new GhTinhDef { Id = "totbung", Ten = "Tốt bụng", Toi = "mình", ToiNu = "mình", Ban = "bạn", BanNu = "bạn", Khia = 0.05, W = W("phoban", 1.8, "chientruong", 1.2, "chet", 1) },
            new GhTinhDef { Id = "conbuon", Ten = "Con buôn", Toi = "em", ToiNu = "em", Ban = "đại hiệp", BanNu = "đại hiệp", Khia = 0.2, W = W("tien", 3.5, "daquy", 1.5) },
            new GhTinhDef { Id = "thayboi", Ten = "Thầy bói nhân phẩm", Toi = "thầy", ToiNu = "thầy", Ban = "con", BanNu = "con", Khia = 0.3, W = W("cuonghoa", 3, "daquy", 2, "sukien", 2.2, "pk", 1) },
            new GhTinhDef { Id = "hong", Ten = "Thánh hóng", Toi = "tui", ToiNu = "tui", Ban = "ông", BanNu = "bà", Khia = 0.35, W = W("pk", 1.8, "bosstg", 1.8, "phai", 1.4, "doithuong", 1.2, "sukien", 1.2) },
        };
        static readonly Dictionary<string, GhTinhDef> TINH_BY_ID = new Dictionary<string, GhTinhDef>();
        public static GhTinhDef TinhDef(string id) => id != null && TINH_BY_ID.TryGetValue(id, out var t) ? t : null;

        /// <summary>Bot có tên gợi ý rõ thì gán tính cách theo tên (agent chọn, chờ duyệt cùng kho câu)</summary>
        public static readonly Dictionary<string, string> BY_NAME = new Dictionary<string, string>
        {
            ["Đại Hiệp Sợ Vợ"] = "tauhai", ["Hòa Thượng Ăn Vụng"] = "tauhai", ["Kim Cương Hay Khóc"] = "caycu", ["Đạo Sĩ Quên Bùa"] = "thanhlag",
            ["Sư Thái Nóng Tính"] = "caycu", ["Diệt Tuyệt Bớt Tuyệt"] = "laolang", ["Đường Môn Lạc Đường"] = "gamo", ["Ngũ Độc Sợ Sâu"] = "gamo",
            ["Ăn Mày Có Sổ Đỏ"] = "daigia", ["Hồng Thất Công Tác"] = "totbung", ["Bang Chủ Nợ Tiền Phòng"] = "tauhai", ["Kỵ Binh Say Ngựa"] = "khoedo",
            ["Kiếm Tôn Mù Đường"] = "gamo", ["Thánh Hỏa Hết Gas"] = "thanhlag", ["Giáo Chủ Mất Ghế"] = "laolang", ["Tiên Nữ Ăn Vặt"] = "hong",
            ["Linh Nhi Nuôi Chồn Mập"] = "totbung", ["Hồng Nhan Bạo Lực"] = "tretrau",
            ["Cao Thủ Ngủ Gật"] = "thanhlag", ["Chưởng Môn Sợ Ma"] = "thayboi", ["DaiCaHocSinh"] = "tretrau", ["AnhBaBienKinh"] = "daigia",
            ["Kiếm Khách Hết Pin"] = "thanhlag", ["Lệnh Hồ Xung Nhầm"] = "gamo", ["KiemThanVoDoi"] = "khoedo", ["Tiểu Muội Hay Dỗi"] = "caycu",
            ["Mỹ Nhân Ăn Ớt"] = "tauhai", ["TieuLongNu2008"] = "tretrau", ["NgaMyCuteXiu"] = "khoedo", ["CoBeHayKhoc"] = "caycu",
            ["Độc Cô Cầu Bại Liên Tục"] = "caycu", ["Đao Phủ Run Tay"] = "gamo", ["xXDocCoXx"] = "tretrau", ["BeNa2k9"] = "tretrau",
            ["Vô Danh Có Họ"] = "hong", ["Thần Y Chữa Lợn Lành"] = "totbung", ["ChiPheoTuyenChau"] = "caycu", ["MeoMapBienKinh"] = "hong",
            ["Phá Gia Chi Tử"] = "daigia", ["DanChoiPhongDo"] = "khoedo", ["Bắc Cái Đi Xe"] = "tauhai", ["Lão Ngoan Đồng Hồ"] = "tauhai",
            ["Huynh Đệ Mượn Tiền"] = "gamo", ["Quách Tĩnh Hay Quên"] = "thanhlag", ["BoDoiTuyenChau"] = "totbung", ["TrumCuoiTK"] = "laolang",
            ["BaoKeChoDem"] = "tretrau", ["Thiên Hạ Đệ Nhị"] = "laolang", ["Thánh Nhọ"] = "thayboi", ["SuPhuDiVang"] = "laolang",
            ["caothukobietboi"] = "tretrau", ["NoobChuyenNghiep"] = "gamo", ["Bá Đạo Tổng Tài Ve Chai"] = "daigia", ["Lão Đại Nợ Ngân Hàng"] = "daigia",
            ["xXThanhCayDemXx"] = "caycu", ["VuaTreoMay"] = "laolang", ["ThuongNhanMauMat"] = "conbuon", ["Kiếm Thần Ăn Mì Gói"] = "tauhai",
            ["Hoa Khôi Bán Cá"] = "conbuon", ["ThanhBaoThanhDo"] = "hong", ["Đại Tỷ Đòi Nợ"] = "conbuon", ["Công Chúa Ngủ Ngày"] = "thanhlag",
            ["Đông Tà Lạc Hướng"] = "gamo",
        };

        /// <summary>Bot ngoài dàn 100 người (chủ sạp ủy thác): bốc theo trọng số từ băm id</summary>
        static readonly (string id, double w)[] HASH_W =
        {
            ("thayboi", 1), ("totbung", 1), ("hong", 1), ("khoedo", 1), ("conbuon", 2), ("daigia", 1), ("tauhai", 1), ("laolang", 1),
            ("gamo", 1), ("thanhlag", 1), ("caycu", 1), ("tretrau", 0.5),
        };

        static readonly Dictionary<string, GhTinhDef> ofBot = new Dictionary<string, GhTinhDef>();
        static bool dealt;

        /// <summary>
        /// Chia tính cách cho dàn 100 người một lần: bot có tên gợi ý lấy theo tên (BY_NAME); bot còn lại theo thứ tự băm id, nét nổi bật quyết
        /// định trước (cay cú, hiếu chiến, máu buôn bán) nếu tính cách đó chưa đủ phần, không thì nhận tính cách đang ít người nhất, nên mỗi tính
        /// cách có khoảng tám người
        /// </summary>
        static void Deal()
        {
            dealt = true;
            var count = new Dictionary<string, int>(); foreach (var t in TINH) count[t.Id] = 0;
            var rest = new List<GhDef>();
            foreach (var d in GiangHo.ALL)
            {
                if (BY_NAME.TryGetValue(d.Name, out var id) && TINH_BY_ID.ContainsKey(id)) { ofBot[d.Id] = TINH_BY_ID[id]; count[id]++; }
                else rest.Add(d);
            }
            rest.Sort((a, b) => GiangHo.Mix(GiangHo.Hash(a.Id), 77).CompareTo(GiangHo.Mix(GiangHo.Hash(b.Id), 77)));
            int fair = (GiangHo.ALL.Count + TINH.Length - 1) / TINH.Length;
            foreach (var d in rest)
            {
                string id = d.Salty > 0.85 && count["caycu"] < fair ? "caycu" : d.War > 0.7 && count["tretrau"] < fair ? "tretrau"
                    : d.Trade > 0.6 && count["conbuon"] < fair ? "conbuon" : d.Trade > 0.6 && count["daigia"] < fair ? "daigia" : null;
                if (id == null)
                {
                    int off = (int)(GiangHo.Hash(d.Id) % (uint)TINH.Length), best = int.MaxValue;
                    for (int k = 0; k < TINH.Length; k++) { var t = TINH[(k + off) % TINH.Length]; if (count[t.Id] < best) { best = count[t.Id]; id = t.Id; } }
                }
                ofBot[d.Id] = TINH_BY_ID[id]; count[id]++;
            }
        }

        /// <summary>Tính cách cố định của bot (chia một lần cho dàn 100 người, bot khác băm id); không đổi giữa các lần chạy</summary>
        public static GhTinhDef TinhOf(GhDef d)
        {
            if (d == null) return TINH[0];
            lock (ofBot)
            {
                if (!dealt) Deal();
                if (ofBot.TryGetValue(d.Id, out var t)) return t;
                double r = (GiangHo.Mix(GiangHo.Hash(d.Id), 77) & 0xffffff) / (double)0x1000000, sum = 0;
                foreach (var x in HASH_W) sum += x.w;
                double v = r * sum; string id = HASH_W[HASH_W.Length - 1].id;
                foreach (var x in HASH_W) { v -= x.w; if (v < 0) { id = x.id; break; } }
                t = TinhDef(id) ?? TINH[0]; ofBot[d.Id] = t; return t;
            }
        }

        /// <summary>Trọng số gốc của chủ đề khi mở chuyện mới (chao chỉ có lúc vào game, chung chỉ làm câu dự phòng)</summary>
        public static readonly Dictionary<string, double> TOPIC_W = new Dictionary<string, double>
        {
            ["hoiduong"] = 1, ["khoe"] = 1, ["xin"] = 0.6, ["lag"] = 0.7, ["phoban"] = 1, ["bosstg"] = 0.6, ["bossmap"] = 0.6, ["pk"] = 1,
            ["chet"] = 0.7, ["loidai"] = 0.6, ["chientruong"] = 0.6, ["cuonghoa"] = 1.2, ["daquy"] = 0.6, ["sukien"] = 0.5, ["dem"] = 1,
            ["caycap"] = 1, ["tien"] = 0.8, ["ngua"] = 0.5, ["phai"] = 1.2, ["doithuong"] = 1,
        };

        /// <summary>Tính cách có chửi thề viết tắt khi cay (tốt bụng, gà mờ, thầy bói, con buôn thì không)</summary>
        public static bool Swears(string tinh) => tinh != "totbung" && tinh != "gamo" && tinh != "thayboi" && tinh != "conbuon";

        /// <summary>Đêm theo giờ GMT+7: từ 23 giờ tới trước 6 giờ sáng</summary>
        public static bool IsNight(int hour) => hour >= 23 || hour < 6;

        /// <summary>
        /// Hệ số ngữ cảnh của chủ đề: giờ (phút trong ngày GMT+7), đợt boss thế giới đang diễn ra, cấp người nói. Chủ đề ban đêm chỉ có ban đêm;
        /// boss thế giới nặng khi đợt đang diễn ra và trong nửa giờ trước 14 giờ 30, 21 giờ 30
        /// </summary>
        public static double TopicCtx(string topic, int minuteOfDay, bool wbLive, double lvl)
        {
            int h = minuteOfDay / 60;
            switch (topic)
            {
                case "dem": return IsNight(h) ? 6 : 0;
                case "bosstg": return wbLive ? 6 : (minuteOfDay >= 840 && minuteOfDay < 870) || (minuteOfDay >= 1260 && minuteOfDay < 1290) ? 2 : 0.35;
                case "phoban": return lvl >= 30 ? 1 : 0.2;
                case "chientruong": return lvl >= 40 ? 1 : 0.3;
                case "hoiduong": return lvl < 30 ? 1.6 : 1;
                case "doithuong": return (h >= 11 && h < 13) || (h >= 18 && h < 20) ? 1.6 : IsNight(h) ? 0.5 : 1;
            }
            return 1;
        }

        /// <summary>
        /// Tình huống cũ của giang hồ gắn chủ đề, để lời đáp lấy câu cùng chủ đề (lượt "mo"); tình huống không có ở đây (chuỗi cãi nhau, rao
        /// bán, sạp) giữ luật đáp cũ
        /// </summary>
        public static readonly Dictionary<string, string> SIT_TOPIC = new Dictionary<string, string>
        {
            ["on"] = "chao", ["back"] = "chao", ["khoe"] = "khoe", ["cay"] = "chet", ["boss"] = "bossmap", ["wb"] = "bosstg",
            ["tk_qua"] = "phoban", ["tk_thua"] = "phoban", ["pk_thang"] = "pk", ["pk_thua"] = "pk", ["cuoi_chet"] = "chet",
        };
        /// <summary>Tình huống cũ có câu "mo" cùng chủ đề trong kho mới: dùng câu đó (theo tính cách) với xác suất TOPIC_MO_P</summary>
        public static readonly HashSet<string> SIT_USE_TOPIC = new HashSet<string> { "khoe", "cay", "boss" };
        public const double TOPIC_MO_P = 0.6;

        /// <summary>Từ khóa (đã bỏ dấu) trong câu người chơi gõ → chủ đề, theo thứ tự ưu tiên</summary>
        static readonly (string topic, string[] words)[] TOPIC_WORDS =
        {
            ("cuonghoa", new[] { "cuong hoa", "dap do", "tach", "nhan pham", "dap len" }),
            ("daquy", new[] { "da quy", "kham da", "duc lo" }),
            ("lag", new[] { "lag", "rot mang", "giat lag" }),
            ("pk", new[] { "pk", "do sat", "ten do", "diem pk" }),
            ("loidai", new[] { "loi dai" }),
            ("chientruong", new[] { "chien truong", "tong lieu", "nhan mon" }),
            ("phoban", new[] { "tang kiem", "pho ban", "van kiem", "thai nhat", "dia huyen", "luong son" }),
            ("bossmap", new[] { "boss", "trum" }),
            ("sukien", new[] { "hop hen xui", "su kien", "banh" }),
            ("ngua", new[] { "ngua", "thu cuoi", "thoi trang" }),
            ("tien", new[] { "dau gia", "gia ca", "tinh thiet", "linh thach", "ngu cac" }),
            ("chet", new[] { "chet", "nam dat", "hoi sinh" }),
            ("caycap", new[] { "len cap", "kinh nghiem", "cay cap", "train" }),
            ("doithuong", new[] { "an com", "an gi", "di lam", "di hoc", "buon ngu" }),
        };
        /// <summary>Tên phái người chơi hay gõ (đã bỏ dấu) → id phái. "duong mon" là Đường Môn; Dương Gia gõ "duong gia", "duong phu", "thien ba"</summary>
        static readonly (string sect, string[] words)[] SECT_WORDS =
        {
            ("thieulam", new[] { "thieu lam" }), ("vodang", new[] { "vo dang" }), ("ngami", new[] { "nga mi", "nga my" }),
            ("duongmon", new[] { "duong mon" }), ("ngudoc", new[] { "ngu doc" }), ("caibang", new[] { "cai bang" }),
            ("duonggia", new[] { "duong gia", "duong phu", "thien ba" }), ("conlon", new[] { "con lon" }), ("minhgiao", new[] { "minh giao", "ma giao" }),
            ("thuyyen", new[] { "thuy yen" }),
        };

        static bool HasWord(string folded, string w) => (" " + folded + " ").Contains(" " + w + " ");

        /// <summary>Chủ đề của câu người chơi gõ; null là không khớp chủ đề nào</summary>
        public static string TopicOfText(string text)
        {
            var t = ChatCmd.Fold(text ?? "");
            foreach (var (topic, ws) in TOPIC_WORDS) foreach (var w in ws) if (HasWord(t, w)) return topic;
            return null;
        }

        /// <summary>Phái được nhắc trong câu người chơi gõ; null là không nhắc phái nào</summary>
        public static string SectOfText(string text)
        {
            var t = ChatCmd.Fold(text ?? "");
            foreach (var (s, ws) in SECT_WORDS) foreach (var w in ws) if (HasWord(t, w)) return s;
            return null;
        }

        /// <summary>Lượt của kho chủ đề</summary>
        public static readonly string[] ACTS = { "mo", "hoi", "dap", "hua", "khia", "cai", "chot", "ai_ok", "ai_khia", "ai_fail" };
        /// <summary>Chỗ trống dùng được trong kho (cảnh thêm tên vai và phaiX, bietX, goiX)</summary>
        public static readonly HashSet<string> KEYS = new HashSet<string>
        {
            "ten", "me", "ai", "toi", "ban", "goi", "phai", "phai2", "biet", "map", "thanh", "boss", "wb", "lvl", "n", "tier", "item",
        };

        /// <summary>
        /// Biểu cảm, chửi thề, đuôi câu (GiangHoTalk.EMO, Game.GhCompose) theo chủ đề, lượt và tính cách: câu kể về chết, lag, cường hóa, PK chỉ
        /// mang giọng cay (chửi thề, viết hoa) khi người nói là cay cú, thánh lag, trẻ trâu; khoe đồ, đại gia kể thì là giọng khoe
        /// </summary>
        public static string EmoKey(string topic, string act, string tinh = null)
        {
            if (act == "mo" && (topic == "chet" || topic == "lag" || topic == "cuonghoa" || topic == "pk") && tinh != null
                && tinh != "caycu" && tinh != "thanhlag" && tinh != "tretrau")
                return tinh == "khoedo" || tinh == "daigia" ? "khoe" : "chem";
            switch (act)
            {
                case "hoi": return "hoi";
                case "dap": return "chi";
                case "khia": case "ai_khia": return "khia";
                case "cai": return "cai";
                case "chot": return "cai_end";
                case "ai_ok": return "chuc";
                case "ai_fail": return "an_ui";
                case "hua": return topic == "khoe" || topic == "caycap" || topic == "bossmap" ? "chuc" : topic == "chet" || topic == "lag" ? "an_ui" : "dap";
            }
            switch (topic)
            {
                case "khoe": case "ngua": return "khoe";
                case "chet": case "lag": case "cuonghoa": case "pk": return "cay";
                case "bosstg": case "bossmap": return "boss";
                case "hoiduong": return "hoi";
                case "chao": return "on";
                case "phoban": return "tuyen";
                case "dem": return "ln_chem";
            }
            return "chem";
        }

        static GiangHoThoai()
        {
            foreach (var t in TINH) TINH_BY_ID[t.Id] = t;
        }

        /// <summary>Kiểm dữ liệu (test dùng): tính cách, chủ đề, phái, chỗ trống trong kho đều có thật, ma trận đối xứng; trả các lỗi</summary>
        public static List<string> Check()
        {
            var e = new List<string>();
            for (int i = 0; i < SECTS.Length; i++)
            {
                if (REL_ROWS[i].Length != SECTS.Length) e.Add("hàng ma trận " + SECTS[i] + " sai độ dài");
                for (int j = 0; j < SECTS.Length; j++)
                {
                    char r = REL_ROWS[i][j];
                    if ("HMBGTD".IndexOf(r) < 0) e.Add($"mã lạ {r} ở {SECTS[i]}/{SECTS[j]}");
                    if (r != REL_ROWS[j][i]) e.Add($"ma trận không đối xứng ở {SECTS[i]}/{SECTS[j]}");
                    if ((i == j) != (r == 'D')) e.Add($"đồng môn sai chỗ ở {SECTS[i]}/{SECTS[j]}");
                }
                if (!BIET.ContainsKey(SECTS[i])) e.Add("thiếu biệt danh " + SECTS[i]);
                if (!GiangHoThoaiGen.PHAI.ContainsKey(SECTS[i])) e.Add("thiếu câu phái " + SECTS[i]);
            }
            foreach (var kv in BY_NAME) if (TinhDef(kv.Value) == null) e.Add("tính cách lạ " + kv.Value + " của " + kv.Key);
            void lines(string where, Dictionary<string, Dictionary<string, GhLine[]>> box, HashSet<string> keys)
            {
                foreach (var a in box) foreach (var b in a.Value) foreach (var l in b.Value)
                {
                    if (!GiangHoTalk.Clean(l.T)) e.Add($"{where} {a.Key}/{b.Key}: có từ cấm: {l.T}");
                    if (l.Tinh != null) foreach (var p in l.Tinh) if (TinhDef(p) == null) e.Add($"{where} {a.Key}/{b.Key}: tính cách lạ {p}");
                    foreach (var k in KeysOf(l.T)) if (!keys.Contains(k)) e.Add($"{where} {a.Key}/{b.Key}: chỗ trống lạ {{{k}}}");
                }
            }
            lines("chude", GiangHoThoaiGen.CHUDE, KEYS); lines("phai", GiangHoThoaiGen.PHAI, KEYS);
            lines("cap", GiangHoThoaiGen.CAP, KEYS); lines("tinh", GiangHoThoaiGen.TINH, KEYS);
            foreach (var t in TOPIC_W.Keys) if (!GiangHoThoaiGen.CHUDE.ContainsKey(t)) e.Add("chủ đề không có câu: " + t);
            foreach (var t in SIT_TOPIC.Values) if (!GiangHoThoaiGen.CHUDE.ContainsKey(t)) e.Add("tình huống gắn chủ đề lạ: " + t);
            var sk = new HashSet<string>(KEYS);
            foreach (var r in "ABCD") { sk.Add(r.ToString()); sk.Add("phai" + r); sk.Add("biet" + r); sk.Add("goi" + r); }
            foreach (var c in GiangHoThoaiGen.CANH)
            {
                if (!GiangHoThoaiGen.CHUDE.ContainsKey(c.ChuDe)) e.Add($"cảnh {c.Id}: chủ đề lạ {c.ChuDe}");
                foreach (var kv in c.Sect) if (Array.IndexOf(SECTS, kv.Value) < 0) e.Add($"cảnh {c.Id}: phái lạ {kv.Value}");
                foreach (var kv in c.Tinh) foreach (var p in kv.Value) if (TinhDef(p) == null) e.Add($"cảnh {c.Id}: tính cách lạ {p}");
                foreach (var (role, t) in c.Loi)
                {
                    if (!GiangHoTalk.Clean(t)) e.Add($"cảnh {c.Id}: có từ cấm: {t}");
                    foreach (var k in KeysOf(t)) if (!sk.Contains(k)) e.Add($"cảnh {c.Id}: chỗ trống lạ {{{k}}}");
                }
            }
            return e;
        }

        /// <summary>Các khóa {…} trong mẫu</summary>
        public static List<string> KeysOf(string t)
        {
            var r = new List<string>(); int i = 0;
            while ((i = t.IndexOf('{', i)) >= 0) { int j = t.IndexOf('}', i); if (j < 0) break; r.Add(t.Substring(i + 1, j - i - 1)); i = j + 1; }
            return r;
        }
    }
}
