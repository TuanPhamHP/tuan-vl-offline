// "[Siêu] Mật Tịch Siêu Cấp 99" theo VNG (phiên bản "Bí Điển Thần Binh", tính năng từ 02/07/2026, bài
// https://volam2.vnggames.com/su-kien/pbm-bi-dien-than-binh/mat-tich-cap-99.html; ghi chép ở ~/personal/lackiem-scratch-backup/mat-tich/web.md
// phụ lục "VNG: Mật Tịch Siêu Cấp 99"). Server JX2 không có bậc này nên mọi số lấy từ bài VNG; chủ dự án duyệt làm ngày 27/12/2026 (vòng M7,
// docs/thiet-ke/mat-tich-day-du.md mục 12). Không đổi Jx2Data: 22 cuốn dựng từ cuốn Bí Điển cùng hệ phái lúc nạp books.tsv
// (Jx2Books.Load gọi AddBooks), 22 tâm pháp dựng từ tâm pháp Bí Điển cùng hệ phái lúc nạp bảng chiêu (Skills gọi TamPhap).
// Dải id riêng không trùng server: sách 0/107/39101–39122, tâm pháp jx39201–jx39222.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class MatTich99
    {
        /// <summary>Nhóm sách (BookDef.Grp), cấp đeo ("Cần: 0 chuyển 99 cấp")</summary>
        public const string GRP = "sieu99";
        public const double LVL = 99;
        /// <summary>Id đầu của dải sách và dải tâm pháp: phần tử thứ i của ROWS là sách BOOK0 + i, tâm pháp "jx" + (TP0 + i)</summary>
        public const int BOOK0 = 39101, TP0 = 39201;

        /// <summary>
        /// Mỗi hệ phái một cuốn, theo thứ tự cuốn Bí Điển trong books.tsv: id cuốn Bí Điển, id tâm pháp Bí Điển (chiêu thứ hai của cuốn), tên
        /// gốc của cuốn như Bí Điển (bỏ lỗi mã chữ "Yý", "Aả" của bảng server)
        /// </summary>
        public static readonly (int Bd, int BdTp, string Name)[] ROWS =
        {
            (30045, 30224, "Kim Cang Bát Nhã"), (30046, 30226, "Tiềm Long Tịch Diệt"), (30047, 30228, "Vô Trần Bồ Đề"), (30048, 30230, "Thiên La Liên Châu"),
            (30049, 30232, "Như Ý Kim Đỉnh"), (30050, 30234, "Bích Hải Tuyệt Âm"), (30051, 30236, "Hỗn Độn Trấn Nhạc"), (30052, 30238, "Quỹ Thiên Du Long"),
            (30053, 30240, "Ảo Ảnh Mê Tung"), (30054, 30242, "Quân Tử Tiệt Phong"), (30055, 30244, "Trấn Quân Phi Long Thương"), (30056, 30246, "Xuyên Vân Lạc Hồng"),
            (30057, 30248, "U Minh Phong Ma"), (30058, 30250, "Linh Cổ Ảo Tà"), (30059, 30252, "Cửu Thiên Phong Lôi"), (30060, 30260, "Hồng Trần Túy Mộng"),
            (30061, 30262, "Phong Hoa Thiên Diệp"), (30062, 30254, "Hồi Phong Trảm Nhật"), (30063, 30256, "Phụ Kỳ Hành Trận"), (30064, 30258, "Ngưng Huyết Phong Hồn"),
            (30065, 30266, "Mê Tung"), (30066, 30267, "Thiên Phong"),
        };

        /// <summary>
        /// Thuộc tính theo thành 1 → 10 (VNG): Tất cả thuộc tính 60 → 150 (thêm 10 mỗi thành), Phá Địch và Vô Cụ 10 → 100. Chúng thay ba dòng
        /// của tâm pháp Bí Điển (10 → 100, 5 → 50, 5 → 50), không cộng hai lần; phần tâm pháp trung cấp của hệ phái giữ nguyên
        /// </summary>
        public const double POT_LO = 60, POT_HI = 150, PD_LO = 10, PD_HI = 100, VC_LO = 10, VC_HI = 100;
        /// <summary>Đỡ đòn, Bỏ qua đỡ đòn +1 → +10: game chưa có chỉ số đỡ đòn nên chỉ hiện, ghi "chưa có tác dụng trong bản này" (SkillDef.LineOn)</summary>
        public static readonly string[] NOCORE = { "Đỡ đòn", "Bỏ qua đỡ đòn" };
        static readonly double[] NOCORE_LV = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        public static int BookId(int i) => BOOK0 + i;
        public static string TpId(int i) => "jx" + (TP0 + i);
        /// <summary>Có phải tâm pháp [Siêu] (dải jx39201–jx39222)</summary>
        public static bool IsTamPhap(string id)
        {
            if (id == null || !id.StartsWith("jx", System.StringComparison.Ordinal) || !int.TryParse(id.Substring(2), out var n)) return false;
            return n >= TP0 && n < TP0 + ROWS.Length;
        }

        /// <summary>
        /// 22 tâm pháp [Siêu]: bản sao tâm pháp Bí Điển cùng hệ phái (cùng phái, nhánh, ngũ hành, phần trung cấp), đổi tên, cấp mở 99 và ba dòng
        /// Tất cả thuộc tính, Phá Địch, Vô Cụ theo VNG; thêm hai dòng chỉ hiện Đỡ đòn, Bỏ qua đỡ đòn. Thiếu tâm pháp Bí Điển thì bỏ dòng đó
        /// </summary>
        public static List<SkillDef> TamPhap(List<SkillDef> skills)
        {
            var by = new Dictionary<string, SkillDef>(); foreach (var s in skills) by[s.Id] = s;
            var r = new List<SkillDef>();
            for (int i = 0; i < ROWS.Length; i++)
            {
                if (!by.TryGetValue("jx" + ROWS[i].BdTp, out var bd) || bd.Passive == null) continue;
                var t = bd.CloneDef();
                t.Id = TpId(i); t.Name = "[Siêu] Tâm Pháp " + ROWS[i].Name; t.Unlock = LVL;
                t.Passive = Swap(bd.Passive, POT_LO, PD_LO, VC_LO);
                t.Hi = new SkillLv { Passive = Swap(bd.Hi?.Passive ?? bd.Passive, POT_HI, PD_HI, VC_HI) };
                t.Lines = (string[])NOCORE.Clone(); t.LineVals = new[] { NOCORE_LV, NOCORE_LV }; t.LineOn = new[] { false, false };
                r.Add(t);
            }
            return r;
        }
        static JsMap<double> Swap(JsMap<double> src, double pot, double pd, double vc)
        {
            var m = new JsMap<double>();
            foreach (var kv in src) m[kv.Key] = kv.Key == "allPot5" ? pot : kv.Key == "phaDich" ? pd : kv.Key == "voCu" ? vc : kv.Value;
            return m;
        }

        /// <summary>
        /// Thêm 22 cuốn [Siêu] sau khi nạp books.tsv: tên "[Siêu] Mật Tịch X", cấp đeo 99, bốn dòng khởi điểm 22/1/22/22 (ô "220;220" thay
        /// "200;200" của Bí Điển, ô "10;10" giữ nguyên nên hệ ngoại công là ngoại 22, nội 1 và hệ nội công ngược lại), còn lại như Bí Điển: bậc
        /// tăng trưởng (đã chỉnh T_OVER), 3 trang lúc sinh (tối đa 4), phụ lục, phẩm chất chiêu, điểm luyện ("Luyện 0/150"), icon và bìa của
        /// cuốn Bí Điển cùng hệ phái. Chiêu: chiêu chủ động của Bí Điển (không có chiêu mới) và tâm pháp [Siêu]
        /// </summary>
        public static void AddBooks(List<BookDef> books, Dictionary<int, BookDef> map)
        {
            for (int i = 0; i < ROWS.Length; i++)
            {
                if (!map.TryGetValue(ROWS[i].Bd, out var bd) || bd.Skills.Length < 2 || map.ContainsKey(BookId(i))) continue;
                var s = new string[4]; for (int k = 0; k < 4; k++) s[k] = bd.S[k] == "10;10" ? bd.S[k] : "220;220";
                var d = new BookDef
                {
                    Id = BookId(i), Name = "[Siêu] Mật Tịch " + ROWS[i].Name, Grp = GRP, Route = bd.Route, Lvl = LVL, S = s, T = (string[])bd.T.Clone(),
                    Pg = bd.Pg, A = bd.A, Q = bd.Q, Skills = new[] { bd.Skills[0], TP0 + i }, SkillName = bd.SkillName, Icon = bd.Icon, Big = bd.Big, Pts = bd.Pts,
                };
                books.Add(d); map[d.Id] = d;
            }
        }
    }
}
