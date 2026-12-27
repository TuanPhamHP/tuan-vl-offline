// Quà xem trước của năm phó bản trên bảng Thế Giới, tab Hoạt động (docs/thiet-ke/giao-dien/the-gioi.md mục 8b): gộp các bảng thưởng đã sinh
// từ server (DunCard của Thái Nhất Tháp, Lương Sơn, Địa Huyền Cung; VktCard của Vạn Kiếm Trũng; bảng lá Kiếm Đãng Yến Vân) thành nhóm ô quà
// để giao diện vẽ, không chép số tay. Chỉ đọc dữ liệu; luật trao thưởng vẫn ở Sim/Game.DunCards.cs, Game.VanKiemTrung.cs, Game.YenVan.Reward.cs.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>
    /// Một ô quà xem trước. Kind: "goods" (món hàng, ngựa: Id tra ItemLooks.Goods), "tpl" (mẫu trang bị Jx2Items), "kx" (mẫu Kim Xà),
    /// "xp" (kinh nghiệm), "danh_vong" (danh vọng Chiết Xung Xã). N là số lượng của dòng hay gặp nhất, W là tổng phần của các dòng cùng món
    /// (trọng số chia tổng bảng) để xếp món hiếm trước, Q là phẩm chất dùng để xếp. Mẫu trang bị cùng tên (bản nam, nữ, các dáng) gộp một ô,
    /// Alt giữ mọi mã mẫu để giao diện chọn bản hợp giới của người chơi
    /// </summary>
    public sealed class QuaXem { public string Kind, Id; public double N, W, TopW; public int Q; public List<string> Alt; }

    /// <summary>Một nhóm quà: tiêu đề, ghi chú (nhận hết hay trúng một món), các ô đã xếp</summary>
    public sealed class NhomQua { public string Title, Note; public readonly List<QuaXem> Items = new List<QuaXem>(); }

    public static class PhoBanQua
    {
        /// <summary>Số ô tối đa mỗi nhóm (hai hàng ô ở cột quà máy tính)</summary>
        public const int MAX = 12;

        /// <summary>
        /// Các nhóm quà của phó bản id (VanKiemTrung.ID, ThaiNhatThap.ID, LuongSon.ID, DiaHuyenCung.ID, YenVan.ID) ở bản mode (Thái Nhất Tháp,
        /// Kiếm Đãng có bảng riêng cho bản Anh Hùng; ba phó bản kia bên trong như nhau). Nhóm không có món nào game có thì bỏ
        /// </summary>
        public static List<NhomQua> Of(string id, int mode)
        {
            var r = new List<NhomQua>();
            switch (id)
            {
                case VanKiemTrung.ID:
                    {
                        var tong = new List<VktCard[]>(); for (int i = 1; i < VanKiemTrungCards.TONG.Length; i++) if (VanKiemTrungCards.TONG[i] != null) tong.Add(VanKiemTrungCards.TONG[i]);
                        Add(r, "Qua mỗi ải", "kinh nghiệm và một món", Xp(), Vkt(tong.ToArray()));
                        Add(r, "Rương Bạc", "trúng một món", null, Vkt(VanKiemTrungCards.YIN));
                        Add(r, "Kim Rương ải cuối", "trúng một món", null, Vkt(VanKiemTrungCards.FREE));
                        Add(r, "Lá trả phí", "trúng một món", null, Vkt(VanKiemTrungCards.PAID));
                        // Nhiệm vụ ngày, tuần ở Hắc Tổng Quản: kinh nghiệm, Huân chương anh hùng, Cổ Linh Ngọc (vàng chưa có tranh)
                        var task = new List<QuaXem>();
                        foreach (var t in VanKiemTrungCards.TASKS) { if (t.Medal > 0) Merge(task, Goods(VanSuc.HUAN_CHUONG, t.Medal, 1)); if (t.Ngoc > 0) Merge(task, Goods(ThoiTrang.CO_LINH_NGOC, t.Ngoc, 1)); }
                        Add(r, "Nhiệm vụ ngày, tuần", "nhận hết", Xp(), task);
                        break;
                    }
                case ThaiNhatThap.ID:
                    {
                        var T = ThaiNhatThapCardsGen.TABLES; bool h = mode == ThaiNhatThap.HERO;
                        string p = h ? "YXTY_" : "TY_";
                        Add(r, "Qua mỗi ải", "kinh nghiệm và một món", Xp(), Dun(T, p + "tong1", p + "tong2", p + "tong3"));
                        Add(r, "Rương Bạc", "trúng một món", null, Dun(T, p + "yin"));
                        Add(r, "Kim Rương", "trúng một món", null, h ? Dun(T, "YXTY_jin1_free", "YXTY_jin2_free") : Dun(T, "TY_free1", "TY_free2"));
                        Add(r, "Lá trả phí", "trúng một món", null, h ? Dun(T, "YXTY_jin1_IB", "YXTY_jin2_IB") : Dun(T, "TY_IB1", "TY_IB2"));
                        // Hoang Hỏa Lưu Kim: qua ải 5 mỗi người gieo ThaiNhatThap.HHLJ_P, nguồn duy nhất
                        var hh = new List<QuaXem> { Goods(ThaiNhatThap.HHLJ, 1, ThaiNhatThap.HHLJ_P) };
                        Add(r, "Qua ải " + ThaiNhatThap.STAGE_NAME[5], "hiếm", null, hh);
                        break;
                    }
                case LuongSon.ID:
                    {
                        var T = LuongSonCardsGen.TABLES;
                        Add(r, "Qua mỗi ải", "kinh nghiệm và một món", Xp(), Dun(T, Keys(T, "LS_tong")));
                        Add(r, "Rương Bạc", "trúng một món", null, Dun(T, "LS_yin"));
                        var hh = new List<string>(); foreach (var k in LuongSon.HAOHAN) if (k != null) hh.Add(k);
                        Add(r, "Rương Hảo Hán", "trúng một món", null, Dun(T, hh.ToArray()));
                        Add(r, "Kim Rương", "trúng một món", null, Dun(T, Keys(T, "LS_jin_free")));
                        Add(r, "Lá trả phí", "trúng một món", null, Dun(T, Keys(T, "LS_jin_IB")));
                        var day = Dun(T, Keys(T, "LS_daily")); Merge(day, Goods(VanSuc.HUAN_CHUONG, 1, 1));
                        Add(r, "Việc ngày", "một món kèm theo", Xp(), day);
                        break;
                    }
                case DiaHuyenCung.ID:
                    {
                        var T = DiaHuyenCungCardsGen.TABLES;
                        Add(r, "Qua mỗi ải", "kinh nghiệm và một món", Xp(), Dun(T, Keys(T, "DHC_tong")));
                        Add(r, "Rương Bạc", "trúng một món", null, Dun(T, "DHC_yin"));
                        Add(r, "Mộ Hậu Chủ Sứ", "trúng một món", null, Dun(T, Keys(T, "DHC_mat")));
                        // Bảo Rương Thiên Âm Tinh Lực (box1.lua): sau mỗi ải, mở tốn tinh lực
                        Add(r, "Rương Tinh Lực", LacKiem.Core.Js.Grp(DiaHuyenCung.JINGLI_ENERGY) + " tinh lực, trúng một món", null, Dun(T, DiaHuyenCung.JINGLI_TABLE));

                        Add(r, "Kim Rương", "trúng một món", null, Dun(T, Keys(T, "DHC_jin_free")));
                        Add(r, "Lá trả phí", "trúng một món", null, Dun(T, Keys(T, "DHC_jin_IB")));
                        var day = Dun(T, Keys(T, "DHC_daily")); Merge(day, Goods(VanSuc.HUAN_CHUONG, 1, 1));
                        Add(r, "Việc ngày", "một món kèm theo", Xp(), day);
                        break;
                    }
                case ThongThien.ID:
                    {
                        var T = ThongThienCardsGen.TABLES;
                        Add(r, "Qua mỗi ải", "kinh nghiệm, Bảo Rương", Xp(), new List<QuaXem>());
                        Add(r, "Lá miễn phí", "trúng một món", null, Dun(T, "TTD_khac", "TTD_tt", "TTD_hn", "TTD_cc", "TTD_sm5"));
                        Add(r, "Lá trả phí", ThongThien.PAID_TTL + " Thông Thiên Lệnh, trúng một món", null, Dun(T, "TTD_ib", "TTD_kim"));
                        var task = new List<QuaXem>();
                        foreach (var t in ThongThien.TASKS) { if (t.CoLinh > 0) Merge(task, Goods(TrangBiBo.CO_LINH, t.CoLinh, 1)); if (t.Ngoc > 0) Merge(task, Goods(ThoiTrang.CO_LINH_NGOC, t.Ngoc, 1)); }
                        Add(r, "Nhiệm vụ ngày, tuần", "nhận hết", Xp(), task);
                        break;
                    }
                case ThaiHu.ID:
                    {
                        var vong = new List<QuaXem>();
                        for (int i = 0; i < ThaiHu.VONG_RATE_P.Length; i++) { var id2 = ThaiHu.VongOfP(ThaiHu.VONG_RATE_P[i]); if (id2 != null && ItemLooks.Goods(id2) != null) Merge(vong, Goods(id2, 1, ThaiHu.VONG_RATE[i] / 100)); }
                        Add(r, "Mỗi ảo giác", "kinh nghiệm, chân khí; ảo giác 8 có tám Vòng Thái Hư", Xp(), vong);
                        var ts = new List<QuaXem>();
                        foreach (var t in ThaiHu.JWL) if (Jx2Items.Get(t) != null) ts.Add(new QuaXem { Kind = "tpl", Id = t, N = 1, W = 1, TopW = 1, Q = 3, Alt = new List<string> { t } });
                        Add(r, "Đủ bộ tám quẻ", "chọn một trang sức Thái Hư", null, ts);
                        break;
                    }
                case YenVan.ID:
                    {
                        bool h = mode == YenVan.HERO;
                        var pass = new List<QuaXem> { new QuaXem { Kind = "danh_vong", Id = YenVan.K_FAME, N = YenVan.FAME_STAGE, W = 1, Q = 0 } };
                        Add(r, "Qua mỗi ải", "nhận hết", Xp(), pass);
                        Add(r, "Lật bài miễn phí", "trúng một món", null, Cards(h ? ThuongHai.CARD_FREE_HERO : ThuongHai.CARD_FREE, true, h ? YenVan.CARD_FREE_HERO_GOODS : ThuongHai.CARD_FREE_GOODS));
                        Add(r, "Lá trả phí", "trúng một món", null, Cards(ThuongHai.CARD_PAID, false, h ? YenVan.PaidGoodsHero() : ThuongHai.CARD_PAID_GOODS));
                        // Hình thức Sao chép (chỉ bản Thường): đội trưởng nhận rương IB và rương thường
                        if (!h)
                        {
                            var copy = new List<QuaXem>();
                            Merge(copy, Goods(YenVan.CHEST_IB, YenVan.COPY_CHEST_IB, 1)); Merge(copy, Goods(YenVan.CHEST, YenVan.COPY_CHEST, 1));
                            Add(r, YenVan.ModeName(YenVan.NORMAL, true), "đội trưởng nhận hết", Xp(), copy);
                        }
                        break;
                    }
            }
            return r;
        }

        /* ---------------- Gộp bảng ---------------- */

        static QuaXem Xp() => new QuaXem { Kind = "xp", N = 0, W = 1 };
        static QuaXem Goods(string id, double n, double w) => new QuaXem { Kind = "goods", Id = id, N = n, W = w, TopW = w, Q = ItemLooks.Goods(id)?.Quality ?? 0 };

        /// <summary>Khóa của tables bắt đầu bằng prefix, theo thứ tự khai trong bảng sinh</summary>
        static string[] Keys(Dictionary<string, DunCard[]> tables, string prefix)
        {
            var r = new List<string>(); foreach (var k in tables.Keys) if (k.StartsWith(prefix, StringComparison.Ordinal)) r.Add(k);
            return r.ToArray();
        }

        /// <summary>
        /// Món của các bảng DunCard (mở nhóm con một tầng, phần chia đều theo trọng số của dòng nhóm con): món hàng có thẻ, ngựa, mẫu trang bị,
        /// mẫu Kim Xà. Tiền, điểm tu luyện, bình thuốc và món game chưa có thì bỏ (bình thuốc, tiền chưa có tranh ô quà)
        /// </summary>
        public static List<QuaXem> Dun(Dictionary<string, DunCard[]> tables, params string[] keys)
        {
            var r = new List<QuaXem>();
            foreach (var k in keys)
            {
                if (k == null || !tables.TryGetValue(k, out var t)) continue;
                double sum = 0; foreach (var c in t) sum += c.W; if (sum <= 0) continue;
                foreach (var c in t)
                {
                    double w = c.W / sum;
                    if (c.Sub != null && tables.TryGetValue(c.Sub, out var sub))
                    {
                        double ss = 0; foreach (var s in sub) ss += s.W; if (ss <= 0) continue;
                        foreach (var s in sub) Merge(r, OfDun(s, w * s.W / ss));
                    }
                    else Merge(r, OfDun(c, w));
                }
            }
            return r;
        }

        static QuaXem OfDun(DunCard c, double w)
        {
            if (c.Tpl != null && Jx2Items.Get(c.Tpl) != null) return new QuaXem { Kind = "tpl", Id = c.Tpl, N = 1, W = w, TopW = w, Q = 3, Alt = new List<string> { c.Tpl } };
            if (c.Kx != null && KimXa.Piece(c.Kx) != null) return new QuaXem { Kind = "kx", Id = c.Kx, N = 1, W = w, TopW = w, Q = 3 };
            if (c.Mount != null && Mounts.Get(c.Mount) != null) return Goods(c.Mount, 1, w);
            if (c.Id != null && ItemLooks.Goods(c.Id) != null) return Goods(c.Id, c.N, w);
            return null;
        }

        /// <summary>Món của các bảng VktCard (Vạn Kiếm Trũng): món hàng có thẻ, mẫu Kim Xà; dòng game chưa có thì bỏ</summary>
        public static List<QuaXem> Vkt(params VktCard[][] tables)
        {
            var r = new List<QuaXem>();
            foreach (var t in tables)
            {
                double sum = VanKiemTrungCards.Total(t); if (sum <= 0) continue;
                foreach (var c in t)
                {
                    double w = c.W / sum;
                    if (c.Kx != null && KimXa.Piece(c.Kx) != null) Merge(r, new QuaXem { Kind = "kx", Id = c.Kx, N = 1, W = w, TopW = w, Q = 3 });
                    else if (c.Id != null && ItemLooks.Goods(c.Id) != null) Merge(r, Goods(c.Id, c.N, w));
                }
            }
            return r;
        }

        /// <summary>Lá Kiếm Đãng: viên Thương Hải Châu chưa giám định theo cấp (phần trăm pearls, khóa khi bind) rồi món khác có thẻ</summary>
        public static List<QuaXem> Cards(double[] pearls, bool bind, (string Name, string Id, double N, double Pct)[] goods)
        {
            var r = new List<QuaXem>();
            for (int i = 0; i < pearls.Length; i++) { string id = ThuongHai.Unid(i + 1, bind); if (pearls[i] > 0 && ItemLooks.Goods(id) != null) Merge(r, Goods(id, 1, pearls[i] / 100)); }
            foreach (var g in goods) if (g.Id != null && g.Pct > 0 && ItemLooks.Goods(g.Id) != null) Merge(r, Goods(g.Id, g.N, g.Pct / 100));
            return r;
        }

        /// <summary>Gộp ô x vào list: cùng loại, cùng món (mẫu trang bị: cùng tên) thì cộng phần, số lượng lấy theo dòng có phần lớn nhất</summary>
        static void Merge(List<QuaXem> list, QuaXem x)
        {
            if (x == null) return;
            foreach (var y in list)
            {
                if (y.Kind != x.Kind) continue;
                if (x.Kind == "tpl" ? Jx2Items.Get(y.Id)?.Name != Jx2Items.Get(x.Id)?.Name : y.Id != x.Id) continue;
                if (x.TopW > y.TopW) { y.N = x.N; y.TopW = x.TopW; }
                if (x.Alt != null) foreach (var a in x.Alt) if (!y.Alt.Contains(a)) y.Alt.Add(a);
                y.W += x.W; return;
            }
            list.Add(x);
        }

        /// <summary>Thêm nhóm: ô đầu (kinh nghiệm) đứng trước, các món còn lại xếp phẩm chất cao trước, cùng phẩm thì hiếm trước, cắt ở MAX ô</summary>
        static void Add(List<NhomQua> r, string title, string note, QuaXem head, List<QuaXem> items)
        {
            var g = new NhomQua { Title = title, Note = note };
            if (head != null) g.Items.Add(head);
            var l = new List<QuaXem>(items); var idx = new Dictionary<QuaXem, int>(); for (int i = 0; i < l.Count; i++) idx[l[i]] = i;
            l.Sort((a, b) => a.Q != b.Q ? b.Q - a.Q : a.W != b.W ? a.W.CompareTo(b.W) : idx[a] - idx[b]);
            foreach (var x in l) { if (g.Items.Count >= MAX) break; g.Items.Add(x); }
            if (l.Count > 0) r.Add(g);
        }
    }
}
