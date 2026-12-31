// Túi Yếu Quyết, túi Mật Tịch và các món mở ra từ túi (docs/thiet-ke/diem-va-tui.md mục 5; tên, lời dẫn, tranh ở
// docs/thiet-ke/giao-dien/diem-va-tui.md mục 5). Mọi món nằm trong c.Mats theo id, nên không đổi hình dạng save.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Một loại túi: loại (YQ hoặc MT), nhánh ghi trên túi, phẩm chất 0..4. Locked: túi của đúng nhánh đó (Rương Thế Giới), mở ra đồ của
    /// nhánh ghi trên túi; túi thường (cây trồng) mở ra đồ của nhánh người chơi
    /// </summary>
    public class PouchDef
    {
        public string Id, Kind, Sect, Branch, Label;
        public int Quality;
        public bool Locked;
    }

    public static class Pouches
    {
        public const string YQ = "yq", MT = "mt";
        const string P_YQ = "tui_yq_", P_MT = "tui_mt_", P_ITEM = "yq_";
        /// <summary>Tiền tố túi khóa nhánh (Rương Thế Giới của Năng động, chủ dự án 24/12/2026): mọi nhánh JX2, mở ra đồ của nhánh ghi trên túi</summary>
        const string P_YQ_NHANH = "tui_yqp_", P_MT_NHANH = "tui_mtp_";

        /// <summary>Nhánh đã có túi: phái, nhánh, tên ghi trên túi. Đợt đầu chỉ Võ Đang Đạo Gia</summary>
        static readonly string[][] BRANCHES = { new[] { "vodang", "daogia", "Võ Đang Đạo Gia" } };

        /// <summary>Tên, lời dẫn của túi theo loại và phẩm chất (chủ dự án duyệt 19 và 20/12/2026); chép nguyên từ tài liệu thiết kế</summary>
        static readonly string[][] YQ_TEXT =
        {
            new[] { "Cẩm Nang Nhặt Được", "Lượm ở gốc đa đầu làng. Mở ra toàn chữ người khác viết, may ra có dòng đọc được." },
            new[] { "Cẩm Nang Sư Huynh", "Sư huynh dúi cho trước lúc xuống núi, dặn đừng mở. Đương nhiên là phải mở." },
            new[] { "Cẩm Nang Ba Nút", "Thắt ba nút cho chắc. Gỡ xong nút thứ ba thì quên mất mình gỡ để làm gì." },
            new[] { "Cẩm Nang Gia Truyền", "Truyền qua bảy đời, đời nào cũng định mở rồi lại thôi. Đời này hết kiên nhẫn." },
            new[] { "Cẩm Nang Trời Rơi", "Rơi trúng đầu đúng lúc đang khấn xin bí kíp. Lần sau nhớ khấn nhỏ thôi." },
        };
        static readonly string[][] MT_TEXT =
        {
            new[] { "Tay Nải Đồng Nát", "Mua cân ở hàng đồng nát. Lẫn giữa đống giấy gói xôi có một cuốn sách hẳn hoi." },
            new[] { "Tay Nải Thư Sinh", "Thư sinh trượt khoa thi bỏ lại. Sách luyện văn chẳng còn cuốn nào, sách luyện võ thì đủ." },
            new[] { "Bọc Sách Quên Trả", "Mượn từ tàng thư các ba mươi năm trước. Giờ đem trả thì ngại quá." },
            new[] { "Tay Nải Niêm Phong", "Dán ba lớp bùa niêm phong. Bùa không giữ được sách, chỉ giữ chân người đứng xem." },
            new[] { "Tay Nải Tổ Sư", "Tổ sư buộc lại trước khi bế quan, chặt tới mức trăm năm sau mới có người gỡ nổi." },
        };

        /// <summary>
        /// Cuốn mật tịch đã có tên theo nhánh (bậc Môn Phái). Túi Mật Tịch mọi bậc tạm thời ra một trong các cuốn này, tới khi có
        /// tên cuốn bậc cao. Phán Quan Bút Phổ của Tục Gia chờ nhánh Tục Gia.
        /// </summary>
        static readonly JsMap<string[]> BOOKS = new JsMap<string[]> { ["daogia"] = new[] { "mt_tu_tieu_kiem_pho" } };
        static readonly JsMap<GoodsLook> BOOK_LOOKS = new JsMap<GoodsLook>
        {
            ["mt_tu_tieu_kiem_pho"] = new GoodsLook { Name = "Tử Tiêu Kiếm Phổ", Kind = "Mật tịch Môn Phái", Art = "mt_tu_tieu_kiem_pho", Quality = 0 },
            ["mt_phan_quan_but_pho"] = new GoodsLook { Name = "Phán Quan Bút Phổ", Kind = "Mật tịch Môn Phái", Art = "mt_phan_quan_but_pho", Quality = 0 },
        };

        /// <summary>
        /// Trọng số Yếu Quyết theo chiêu khi mở túi (chủ dự án duyệt 20/12/2026): chiêu thường YQ_W, chiêu ghi ở đây hiếm hơn.
        /// Đạo Gia giờ là chiêu sinh từ JX2 (save bản 17): 16 chiêu mang Yếu Quyết chuyển từ bộ làm tay cũ (Tools/Jx2Gen/gen_skills.py YQ);
        /// Tích Dương Kiếm Khí (jx136), Bát Quái Kiếm Khí (jx144) hiếm như trước, mỗi chiêu hiếm khoảng 1,7%, mỗi chiêu thường khoảng 6,9%.
        /// </summary>
        public const double YQ_W = 4;
        public static readonly JsMap<double> YQ_RARE = new JsMap<double> { ["jx136"] = 1, ["jx144"] = 1, ["jx146"] = 1 };

        public static readonly JsMap<PouchDef> POUCH = new JsMap<PouchDef>();
        /// <summary>Id mọi túi theo thứ tự hiện: nhánh, loại, phẩm chất tăng dần</summary>
        public static readonly List<string> IDS = new List<string>();
        static readonly JsMap<GoodsLook> looks = new JsMap<GoodsLook>();

        static Pouches()
        {
            foreach (var b in BRANCHES)
                foreach (var kind in new[] { YQ, MT })
                    for (int q = 0; q < 5; q++)
                    {
                        var d = new PouchDef { Id = (kind == YQ ? P_YQ : P_MT) + b[1] + "_" + q, Kind = kind, Sect = b[0], Branch = b[1], Label = b[2], Quality = q };
                        POUCH[d.Id] = d; IDS.Add(d.Id);
                        var t = (kind == YQ ? YQ_TEXT : MT_TEXT)[q];
                        looks[d.Id] = new GoodsLook { Name = t[0], Desc = t[1], Kind = (kind == YQ ? "Túi Yếu Quyết (" : "Túi Mật Tịch (") + b[2] + ")", Art = (kind == YQ ? "tui_yeu_quyet_" : "tui_mat_tich_") + q, Quality = q };
                    }
            // Túi khóa nhánh cho mọi nhánh của các phái bái sư được: cùng tên, lời dẫn, tranh với túi thường; dòng loại ghi nhánh
            foreach (var sect in Skills.JOINABLE)
                foreach (var br in Skills.BranchesOf(sect))
                    foreach (var kind in new[] { YQ, MT })
                        for (int q = 0; q < 5; q++)
                        {
                            string label = Skills.SECTS[sect].Name + " " + br.Name;
                            var d = new PouchDef { Id = LockedId(kind, br.Id, q), Kind = kind, Sect = sect, Branch = br.Id, Label = label, Quality = q, Locked = true };
                            POUCH[d.Id] = d; IDS.Add(d.Id);
                            var t = (kind == YQ ? YQ_TEXT : MT_TEXT)[q];
                            looks[d.Id] = new GoodsLook { Name = t[0], Desc = t[1], Kind = (kind == YQ ? "Túi Yếu Quyết (" : "Túi Mật Tịch (") + label + ")", Art = (kind == YQ ? "tui_yeu_quyet_" : "tui_mat_tich_") + q, Quality = q };
                        }
        }

        /// <summary>Id túi khóa nhánh (PouchDef.Locked) của một nhánh</summary>
        public static string LockedId(string kind, string branch, int q) => (kind == YQ ? P_YQ_NHANH : P_MT_NHANH) + branch + "_" + q;

        public static string PouchId(string kind, string branch, int q) => (kind == YQ ? P_YQ : P_MT) + branch + "_" + q;
        public static bool IsPouch(string id) => id != null && POUCH[id] != null;

        /// <summary>Id trong c.Mats của Yếu Quyết một chiêu ở một phẩm chất</summary>
        public static string YqId(string skill, int q) => P_ITEM + skill + "_" + q;

        /// <summary>Tách id Yếu Quyết thành chiêu và phẩm chất; id không đúng dạng hoặc chiêu lạ trả false</summary>
        public static bool TryYq(string id, out SkillDef s, out int q)
        {
            s = null; q = 0;
            if (id == null || !id.StartsWith(P_ITEM, StringComparison.Ordinal)) return false;
            int cut = id.LastIndexOf('_'); if (cut <= P_ITEM.Length || cut != id.Length - 2) return false;
            char ch = id[id.Length - 1]; if (ch < '0' || ch > '4') return false;
            s = Skills.SKILL[id.Substring(P_ITEM.Length, cut - P_ITEM.Length)]; q = ch - '0';
            return s != null && !string.IsNullOrEmpty(s.Yq);
        }

        /// <summary>Các chiêu có Yếu Quyết của một nhánh kèm trọng số, theo thứ tự bảng chiêu (ổn định cho RNG)</summary>
        public static List<KeyValuePair<SkillDef, double>> YqPool(string sect, string branch)
        {
            var r = new List<KeyValuePair<SkillDef, double>>();
            foreach (var s in Skills.SectSkills(sect))
                if (s.Branch == branch && !string.IsNullOrEmpty(s.Yq)) r.Add(new KeyValuePair<SkillDef, double>(s, YQ_RARE.Has(s.Id) ? YQ_RARE[s.Id] : YQ_W));
            return r;
        }
        public static string[] Books(string branch) => BOOKS[branch] ?? new string[0];

        /// <summary>
        /// Gieo món mở ra từ một túi: Yếu Quyết chọn chiêu theo trọng số, phẩm chất bằng bậc túi; mật tịch chọn đều trong các cuốn của
        /// nhánh. Trả id món trong c.Mats; nhánh chưa có món nào thì null.
        /// </summary>
        public static string Roll(PouchDef d, Rng rng, string branch = null, double lvl = 0)
        {
            if (Jx2Books.Loaded) return RollJx2(d, rng, branch ?? d.Branch, lvl);
            if (d.Kind == MT) { var b = Books(d.Branch); return b.Length == 0 ? null : b[(int)Math.Min(b.Length - 1, Math.Floor(rng.Next() * b.Length))]; }
            var pool = YqPool(d.Sect, d.Branch); if (pool.Count == 0) return null;
            double sum = 0; foreach (var kv in pool) sum += kv.Value;
            double x = rng.Next() * sum;
            foreach (var kv in pool) { x -= kv.Value; if (x < 0) return YqId(kv.Key.Id, d.Quality); }
            return YqId(pool[pool.Count - 1].Key.Id, d.Quality);
        }

        /// <summary>
        /// Ruột túi theo đồ JX2 (chủ dự án chọn ở trang "Duyệt Mật Tịch JX2", vòng 1 mục ng-cay): túi giữ làm nguồn phụ, mở ra đồ của
        /// hệ phái người chơi. Túi Yếu Quyết ra một yếu quyết cổ điển hoặc hệ phái mới của nhánh; yếu quyết hiếm có trọng số 1 + bậc túi
        /// / 2 so với YQ_W của yếu quyết thường. Túi Mật Tịch bậc 0, 1 ra một cuốn phổ thông đeo được ở cấp nhân vật, từ bậc 2 ra cuốn
        /// sư môn sơ cấp của nhánh. Trả khóa c.Mats của yếu quyết (jue_&lt;id&gt;) hoặc P_JXBOOK + mã cuốn (Game thêm cuốn vào c.Books)
        /// </summary>
        static string RollJx2(PouchDef d, Rng rng, string branch, double lvl)
        {
            if (d.Kind == MT)
            {
                var pool = new List<BookDef>();
                foreach (var b in Jx2Books.BOOKS) if (d.Quality >= 2 ? b.Grp == "so" && b.Branch == branch : b.Grp == "pho" && b.Lvl <= Math.Max(1, lvl)) pool.Add(b);
                if (pool.Count == 0) foreach (var b in Jx2Books.BOOKS) if (b.Grp == "pho") pool.Add(b);
                return pool.Count == 0 ? null : P_JXBOOK + pool[(int)Math.Min(pool.Count - 1, Math.Floor(rng.Next() * pool.Count))].Id;
            }
            var js = new List<JueDef>(); double sum = 0;
            foreach (var j in Jx2Books.JUES) if (j.Branch == branch && (j.Cls == "pho" || j.Cls == "hiem" || j.Cls == "moi")) { js.Add(j); sum += JueW(j, d.Quality); }
            if (js.Count == 0) return null;
            double x = rng.Next() * sum;
            foreach (var j in js) { x -= JueW(j, d.Quality); if (x < 0) return Jx2Books.JueKey(j.Id); }
            return Jx2Books.JueKey(js[js.Count - 1].Id);
        }
        static double JueW(JueDef j, int q) => j.Cls == "hiem" ? 1 + q / 2.0 : YQ_W;

        /// <summary>Dữ liệu hiển thị của túi, cuốn mật tịch có tên, Yếu Quyết (tên ghép "&lt;Tên chiêu&gt; · Yếu Quyết", cuộn theo phẩm, icon chiêu ghép ở tâm); id khác trả null</summary>
        public static GoodsLook Look(string id)
        {
            if (id == null) return null;
            var l = looks[id] ?? BOOK_LOOKS[id]; if (l != null) return l;
            // Yếu quyết JX2 (jue_<id>) và mật tịch JX2 vừa mở từ túi (jxbook_<mã cuốn>, chỉ để hiện ở màn mở túi; cuốn nằm ở c.Books)
            int ju = Jx2Books.JueOfKey(id);
            if (ju > 0)
            {
                var j = Jx2Books.Jue(ju); if (j == null) return null;
                l = new GoodsLook { Name = j.Name, Kind = "Yếu quyết " + Jx2Books.ClsName(j.Cls).ToLower(), Art = "jx2jue:" + ju, Quality = JueQ(j.Cls) };
                looks[id] = l; return l;
            }
            if (id.StartsWith(P_JXBOOK, StringComparison.Ordinal) && int.TryParse(id.Substring(P_JXBOOK.Length), out var bn))
            {
                var bd = Jx2Books.Book(bn); if (bd == null) return null;
                l = new GoodsLook { Name = bd.Name, Kind = "Mật tịch " + Jx2Books.GrpName(bd.Grp).ToLower(), Art = "jx2book:" + bn, Quality = bd.Grp == "pho" ? 1 : 3 };
                looks[id] = l; return l;
            }
            if (!TryYq(id, out var s, out int q)) return null;
            l = new GoodsLook { Name = s.Name + " · Yếu Quyết", Kind = "Yếu Quyết", Art = "cuon_yeu_quyet_" + q, Quality = q, Icon = s.Id };
            looks[id] = l; return l;
        }

        /// <summary>Tiền tố id hiện cuốn mật tịch JX2 vừa mở từ túi</summary>
        public const string P_JXBOOK = "jxbook_";
        /// <summary>Màu phẩm chất của yếu quyết theo lớp</summary>
        static int JueQ(string cls) => cls == "hiem" || cls == "at3" ? 4 : cls == "at2" ? 3 : cls == "at1" || cls == "moi" ? 2 : 1;

        /// <summary>Dòng công dụng trên thẻ; id không thuộc nhóm này trả null</summary>
        public static string UseLine(string id)
        {
            int ju = Jx2Books.JueOfKey(id);
            if (ju > 0) { var j = Jx2Books.Jue(ju); return j == null ? null : Jx2Books.JueText(j, -1) + ". Khảm vào trang phụ lục của mật tịch đang mang, số có dấu * nhân theo dòng hỗ trợ của sách."; }
            var d = id == null ? null : POUCH[id];
            if (d != null) return d.Kind == YQ ? "Mở ra một Yếu Quyết ngẫu nhiên của " + d.Label + "." : "Mở ra một cuốn mật tịch ngẫu nhiên của " + d.Label + ".";
            if (TryYq(id, out var s, out _)) return s.Yq.Replace('−', '-') + ". Khảm vào ô phụ lục của mật tịch, sẽ mở ở bản sau.";
            if (id != null && BOOK_LOOKS[id] != null) return "Dùng trong hệ thống Mật Tịch, sẽ mở ở bản sau.";
            return null;
        }

        /// <summary>Số món của Owned (mỗi món một ô hành trang), đếm không cấp phát để hỏi túi đầy mỗi nhịp</summary>
        public static int OwnedCount(JsMap<double> mats)
        {
            if (mats == null) return 0;
            int n = 0;
            // Túi bán ở Ngự Các (Shops.NGU_CAC_YQ) nằm trong Shops.HELD, hành trang đếm ở đó cùng phần khóa
            foreach (var id in IDS) if (mats[id] >= 1 && !Shops.IsHeld(id)) n++;
            foreach (var id in HanhCuoc.CardKeys) if (mats[id] >= 1 || mats[Shops.LOCK + id] >= 1) n++;
            foreach (var id in BOOK_LOOKS.Keys()) if (mats[id] >= 1) n++;
            foreach (var k in mats.Keys())
            {
                if (!(mats[k] >= 1)) continue;
                if (TryYq(k, out _, out _)) { n++; continue; }
                // Yếu quyết JX2: món khóa chỉ tính khi không có món tự do cùng id (Owned gộp hai phần thành một ô)
                bool locked = k.StartsWith(Shops.LOCK, StringComparison.Ordinal);
                int j = Jx2Books.JueOfKey(locked ? k.Substring(Shops.LOCK.Length) : k);
                if (j > 0 && (!locked || !(mats[Jx2Books.JueKey(j)] >= 1))) n++;
            }
            return n;
        }

        /// <summary>Id các món nhóm này đang có trong hành trang, theo thứ tự: túi, mật tịch, Yếu Quyết (xếp theo id)</summary>
        public static List<string> Owned(JsMap<double> mats)
        {
            var r = new List<string>(); if (mats == null) return r;
            foreach (var id in IDS) if (mats[id] >= 1 && !Shops.IsHeld(id)) r.Add(id);
            // Lệnh bài sư môn (Data/HanhCuoc.cs), cả món khóa
            foreach (var id in HanhCuoc.CardKeys) if (mats[id] >= 1 || mats[Shops.LOCK + id] >= 1) r.Add(id);
            foreach (var id in BOOK_LOOKS.Keys()) if (mats[id] >= 1) r.Add(id);
            var yq = new List<string>();
            foreach (var k in mats.Keys()) if (mats[k] >= 1 && TryYq(k, out _, out _)) yq.Add(k);
            yq.Sort(StringComparer.Ordinal); r.AddRange(yq);
            // Yếu quyết JX2, cả món khóa (k_jue_…), theo id
            var ju = new List<int>();
            foreach (var k in mats.Keys())
            {
                if (!(mats[k] >= 1)) continue;
                int n = Jx2Books.JueOfKey(k.StartsWith(Shops.LOCK, StringComparison.Ordinal) ? k.Substring(Shops.LOCK.Length) : k);
                if (n > 0 && !ju.Contains(n)) ju.Add(n);
            }
            ju.Sort(); foreach (var n in ju) r.Add(Jx2Books.JueKey(n));
            return r;
        }
    }
}
