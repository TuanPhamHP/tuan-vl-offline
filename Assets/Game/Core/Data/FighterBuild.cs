// Build nhân vật đầy đủ như người chơi thật (đấu thủ lôi đài; docs/thiet-ke/loi-dai-ai.md mục 9). Chủ dự án 26/12/2026: "bot phải có đồ bộ,
// học skill và cộng tiềm năng các kiểu chứ". Tiềm năng theo build PK phổ biến của từng nhánh (bài người chơi 52pk, 17173, doyo 2005–2013, ghi
// chép ~/personal/lackiem-scratch-backup/loi-dai-ai/build-nhanh.md): người chơi dồn tiềm năng chính tới đầy (350) rồi mới cộng tiềm năng phụ;
// hạng cao có phần Gân cốt (sinh lực) như bản "trâu". Đồ, chiêu, mật tịch theo hạng ở FighterTier.
namespace LacKiem.Data
{
    /// <summary>Thứ tự cộng tiềm năng của một nhánh: tiềm năng chính tới đầy, rồi (hạng có máu trâu) Gân cốt tới Tank, rồi tiềm năng phụ</summary>
    public class FighterPot
    {
        public string Main, Sub;
        /// <summary>Điểm Gân cốt (thechat) cộng trước tiềm năng phụ ở hạng có FighterTier.Tank (0 là nhánh không đi bản trâu, hoặc Gân cốt đã là chính, phụ)</summary>
        public double Tank;
        /// <summary>Nguồn: bài nào nói build này; "suy luận" khi không có nguồn</summary>
        public string Src;
    }

    /// <summary>Người chơi cùng cấp ở một hạng đấu thủ có gì (Arena.TIERS cùng chỉ số)</summary>
    public class FighterTier
    {
        /// <summary>Bộ sư môn so với bộ cao nhất cấp đó mặc được: 0 đúng bộ cao nhất, −1 thấp hơn một bộ; MaxSet là bộ cao nhất hạng này mặc (bộ 5 hiếm)</summary>
        public int SetDown, MaxSet;
        /// <summary>Cường hóa mọi món, phẩm chất món thường lấp ô bộ sư môn không có (0..3)</summary>
        public double Plus, Q;
        /// <summary>Chiêu không phải chủ lực luyện tới phần này của cấp tối đa cấp đó cho phép (thiếu kinh nghiệm, tiền như người chơi thật)</summary>
        public double SideSkill;
        /// <summary>Có cộng Gân cốt kiểu "trâu" (FighterPot.Tank)</summary>
        public bool Tank;
        /// <summary>Thành của sách trấn phái (cộng cấp chiêu trấn phái trên 10) và mật tịch sư môn; 0 là không có</summary>
        public double Thanh;
        /// <summary>Mật tịch mang theo: dòng hỗ trợ (cả bốn dòng) và số trang phụ lục khảm yếu quyết; S 0 là không mang</summary>
        public double BookS, BookPg;
        /// <summary>Kim Xà (cấp từ 70): số sao tối đa và cấp dưỡng thành; 0 là không có</summary>
        public double KxStar, KxFeed;
        /// <summary>
        /// Văn Sức: phẩm chất 0..3 (âm là không có), cường hóa, mặc từ cấp VanSuc.REQ_LVL + VsFrom, cấp món VsLv lúc bắt đầu rồi thêm một mỗi 10
        /// cấp nhân vật (món cấp 4 trở lên mới có bộ năm món thưởng bộ). Văn Sức rất mạnh (một món cấp 4 Vô Hạ +10: 10.000 sinh lực, 126 điểm
        /// tiềm năng) nên đi chậm theo cấp như người chơi mới mở hệ này
        /// </summary>
        public double VsQ, VsPlus, VsFrom, VsLv;
        /// <summary>
        /// Số lần gieo dòng khi lấp ô bằng món JX2 thường: giữ bộ dòng hợp nhánh nhất (GearBrain.Hunt), như người chơi đi săn, mua đồ hợp hệ
        /// (chủ dự án chốt 29/12/2026: người mới 1–2, người chơi thường 4, người chịu chơi 8)
        /// </summary>
        public int Hunt;
        /// <summary>
        /// Các hệ lắp thêm ngày 31/12/2026 (chủ dự án chốt "lắp các hệ còn thiếu theo hạng", bot mạnh như người chơi thật cùng hạng) [Đ: mức]:
        /// kinh mạch tới cảnh giới KmRealm, huyệt tới tầng KmNode (kẹp theo cảnh giới mở được ở cấp, trùng sinh đó); GemN viên đá quý cấp GemLv
        /// trên mỗi món ở ô khảm được (mũ, áo, quần, trang sức, vũ khí); TdN lần luyện Thái Dịch (từ cấp ThaiDich.LVL); bộ Thương Hải Châu bảy viên
        /// cấp PearlLv (khi tính năng mở). 0 là không có
        /// </summary>
        public int KmRealm, KmNode, GemLv, GemN, PearlLv;
        public double TdN;
        /// <summary>
        /// Các hệ lắp thêm ngày 02/01/2027 (chủ dự án chốt mọi bot đủ hệ thống như nhân vật chính trừ Tiểu Thế Giới, mạnh theo hạng) [Đ: mức]:
        /// cường hóa Kim Xà KxPlus; Dung Luyện mỗi vị trí tới cấp DlCap (khi mở: trùng sinh 9, cấp 90); thuốc, món ăn Food (0 không, 1 một món ăn
        /// hợp tiềm năng chính, 2 Thất Hoa hai tiềm năng, ba món ăn, Bánh ít Bát Bảo, chân gà; lôi đài không dùng); tâm pháp [Siêu] thành SieuThanh từ cấp 99 (thay tâm
        /// pháp Bí Điển cùng hệ); mật tịch chung bị động (Ngũ Hành Tụ Thủ, Bách Thảo) thành ChungThanh
        /// </summary>
        public double KxPlus, DlCap, SieuThanh, ChungThanh;
        public int Food;
        /// <summary>
        /// Đá quý của người chơi ảo bắt đầu từ cấp GEM_FROM, cấp đá tăng một mỗi GEM_STEP cấp nhân vật rồi kẹp ở GemLv của hạng [Đ]: không có cổng
        /// này thì bot cấp 11 mang đá cấp 3 (mũ thêm 4.000 sinh lực) và hạ người một đòn ở lôi đài, Quần Hùng
        /// </summary>
        public const double GEM_FROM = 60, GEM_STEP = 10;
    }

    public static class FighterBuild
    {
        /// <summary>
        /// Ba hạng theo thứ tự Arena.TIERS (02/01/2027 mọi hạng có đủ hệ, mạnh yếu theo mức: người mới cũng có chút mật tịch, Kim Xà một sao, Văn
        /// Sức, đá cấp 2, Thái Dịch 10 lần; Thái Dịch, đá các hạng trên nâng lên 40/100 lần, cấp 4/6): Luyện Tay Chân như người mới chơi (bộ thấp một bậc, +3, chiêu phụ luyện dở), Kỳ Phùng như người chơi
        /// thường (bộ cao nhất tới bộ 4, +3, mật tịch hai trang, Kim Xà 2 sao), Liều Mạng như người chơi chịu chơi (bộ cao nhất kể cả bộ 5, +8, trâu,
        /// mật tịch đủ trang, Kim Xà 3 sao, Văn Sức). [Đ] agent code chọn mức, chỉnh theo số đo ArenaRun (mục 9.6 tài liệu)
        /// </summary>
        public static readonly FighterTier[] TIERS =
        {
            new FighterTier { SetDown = -1, MaxSet = 3, Plus = 3, Q = 1, SideSkill = 0.6, Tank = false, Thanh = 2, BookS = 20, BookPg = 1, KxStar = 1, KxFeed = 2, VsQ = 0, VsPlus = 0, VsFrom = 10, VsLv = 1, Hunt = 2,
                KmRealm = 1, KmNode = 1, GemLv = 2, GemN = 1, TdN = 10, PearlLv = 1, KxPlus = 3, DlCap = 10, Food = 0, SieuThanh = 1, ChungThanh = 1 },
            new FighterTier { SetDown = 0, MaxSet = 4, Plus = 3, Q = 1, SideSkill = 0.85, Tank = false, Thanh = 5, BookS = 50, BookPg = 2, KxStar = 2, KxFeed = 5, VsQ = 1, VsPlus = 5, VsFrom = 5, VsLv = 1, Hunt = 4,
                KmRealm = 2, KmNode = 2, GemLv = 4, GemN = 2, TdN = 40, PearlLv = 3, KxPlus = 6, DlCap = 25, Food = 1, SieuThanh = 5, ChungThanh = 5 },
            new FighterTier { SetDown = 0, MaxSet = 5, Plus = 8, Q = 3, SideSkill = 1, Tank = true, Thanh = 10, BookS = 100, BookPg = 4, KxStar = 3, KxFeed = 10, VsQ = 2, VsPlus = 10, VsFrom = 0, VsLv = 2, Hunt = 8,
                KmRealm = 6, KmNode = 6, GemLv = 6, GemN = 3, TdN = 100, PearlLv = 5, KxPlus = 12, DlCap = 50, Food = 2, SieuThanh = 10, ChungThanh = 10 },
        };

        /// <summary>Tiềm năng theo nhánh. coluc Sức mạnh, noinang Nội công, thechat Gân cốt, phanxa Thân pháp, cambien Linh hoạt</summary>
        public static readonly System.Collections.Generic.Dictionary<string, FighterPot> POT = new System.Collections.Generic.Dictionary<string, FighterPot>
        {
            ["votong"] = new FighterPot { Main = "noinang", Sub = "cambien", Tank = 100, Src = "52pk 2013 (Nội 55, Linh hoạt 45); 2007 có bản Nội, Thân, Gân" },
            ["jx2"] = new FighterPot { Main = "thechat", Sub = "coluc", Tank = 0, Src = "52pk 2008 (Gân 55, Sức 45)" },
            ["jx3"] = new FighterPot { Main = "noinang", Sub = "thechat", Tank = 0, Src = "52pk 2010 (Nội 55, Gân 45)" },
            ["daogia"] = new FighterPot { Main = "noinang", Sub = "cambien", Tank = 100, Src = "52pk 2008–2013 (Nội 55, Linh hoạt 45)" },
            ["jx15"] = new FighterPot { Main = "cambien", Sub = "phanxa", Tank = 150, Src = "52pk 2008 (Linh hoạt 55, Thân 45); 2013 bản Linh hoạt, Gân" },
            ["jx8"] = new FighterPot { Main = "noinang", Sub = "thechat", Tank = 0, Src = "52pk 2006 (Nội 55, Gân 45)" },
            ["jx9"] = new FighterPot { Main = "phanxa", Sub = "noinang", Tank = 50, Src = "dữ liệu chiêu của game: mọi khúc đàn theo Thân pháp (AttrK, DebuffK phanxa), BranchDef Nội 3 : Thân 2; bài 52pk 2007, 2013 dùng Linh hoạt vì bản JX2 của họ khác [Đ]" },
            ["jx6"] = new FighterPot { Main = "phanxa", Sub = "coluc", Tank = 150, Src = "52pk 2008 (Thân 55, Sức 45; bản Thân, Gân rất khó đánh)" },
            ["jx31"] = new FighterPot { Main = "cambien", Sub = "coluc", Tank = 100, Src = "suy luận (không có bài build Nhậm Hiệp)" },
            ["jx20"] = new FighterPot { Main = "phanxa", Sub = "coluc", Tank = 225, Src = "52pk 2007 (Thân 350 rồi Sức; bản trâu Thân, 225 Gân, Sức)" },
            ["jx21"] = new FighterPot { Main = "cambien", Sub = "noinang", Tank = 100, Src = "52pk 2007 (Linh hoạt 55, Nội 45; bản bào mòn thêm Gân)" },
            ["jx11"] = new FighterPot { Main = "coluc", Sub = "thechat", Tank = 0, Src = "52pk 2008 (Sức, Gân)" },
            ["jx12"] = new FighterPot { Main = "phanxa", Sub = "cambien", Tank = 100, Src = "52pk (Thân 350 rồi Linh hoạt)" },
            ["jx17"] = new FighterPot { Main = "coluc", Sub = "thechat", Tank = 0, Src = "52pk 2009 (Sức đầy, Gân)" },
            ["jx18"] = new FighterPot { Main = "phanxa", Sub = "thechat", Tank = 0, Src = "doyo (Thân, Gân)" },
        };
        /// <summary>Gân cốt tối đa của bản trâu theo bài Tà Hiệp: máu qua 10.000 thì mỗi điểm Gân chỉ còn khoảng 5 máu</summary>
        public const double TANK_MAX = 225;
        /// <summary>Số chiêu đánh mạnh nhất (theo sát thương mỗi giây) coi là chủ lực, luyện tối đa trước</summary>
        public const int CORE_SKILLS = 3;
    }
}
