// Nguồn mật tịch vòng M3 (Data/MatTichNguon.cs, docs/thiet-ke/mat-tich-day-du.md mục 5): quái rơi phổ thông cao, thưởng việc sư môn,
// Túi mật tịch sư môn cao cấp của Lương Sơn, Phiếu Đổi Mật Tịch Siêu Cấp ở Rương Vàng boss thế giới, các đường đổi ở Nhà Sưu Tầm Mật Tịch
// và tiệm danh vọng. Mọi lần gieo dùng RNG riêng MtRng; cuốn mới sinh bằng MtRng và đánh số bằng bộ đếm riêng (MatTichNguon.K_NID), nên
// chuỗi ngẫu nhiên chiến đấu, bookRng và c.NextId (hạt giống dòng đồ rơi) không đổi. Auto không gọi các lệnh đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng mtRng;
        Rng MtRng => mtRng ?? (mtRng = new Rng(0x6d74 + nid));

        /// <summary>Khóa c.Mats của bộ đếm id cuốn sinh từ nguồn mới; id bắt đầu từ MT_ID0, xa hẳn c.NextId và id ngoại trang (ThoiTrang.ID0)</summary>
        public const string K_MT_NID = "mt_nid";
        public const double MT_ID0 = 3e9;

        /// <summary>Thêm một cuốn mới ở cấp 1 (Jx2Books.Make) bằng MtRng và id riêng; ghi nhật ký kèm nguồn from</summary>
        Book MtGain(int n, string from)
        {
            var d = Jx2Books.Book(n); if (d == null) return null;
            if (C.Books == null) C.Books = new List<Book>();
            var m = C.Mats; double uid = Math.Max(MT_ID0, m[K_MT_NID]); m[K_MT_NID] = uid + 1;
            var b = Jx2Books.Make(d, MtRng, uid); C.Books.Add(b);
            Emit(new LootEvent { Kind = "item", Text = d.Name, N = 1, Q = 3 });
            Log(from + ": nhận được mật tịch " + d.Name + ".", "good");
            Rev++; return b;
        }

        /// <summary>Số món hàng id đang có, cả khóa lẫn không khóa</summary>
        public double MtGoods(string id) => GoodsAll(id);

        /* ---------------- Nguồn rơi ---------------- */

        /// <summary>Quái thường cấp 33–55 rơi phổ thông cao theo bảng MatTichNguon.MOB_DROP (gọi ở KillMob)</summary>
        void MtMobDrop(Actor m)
        {
            string id = m?.Def?.Id; if (id == null || !Jx2Books.Loaded || !MatTichNguon.MOB_DROP.ContainsKey(id)) return;
            int b = MatTichNguon.MobDrop(id, MtRng.Next()); if (b > 0) MtGain(b, m.Name + " rơi");
        }

        /// <summary>Trả việc sư môn: gieo MatTichNguon.SM_ROLLS lần theo PayAward của server</summary>
        void MtSectRoll()
        {
            if (!Jx2Books.Loaded || C.Sect == "tanthu") return;
            var so = MatTichNguon.SoPair(C.Branch); var r = MtRng;
            for (int i = 0; i < MatTichNguon.SM_ROLLS; i++)
            {
                int b = MatTichNguon.SectRoll(C.Lvl, so, r.Next); if (b > 0) MtGain(b, "Phần thưởng đặc biệt của việc sư môn");
            }
        }

        /// <summary>Hạ boss Tụ Nghĩa nhóm grp ở Lương Sơn: gieo Túi mật tịch sư môn cao cấp</summary>
        void MtLsRoll(int grp)
        {
            if (!MatTichNguon.LsBag(grp, MtRng.Next())) return;
            MtGiveGoods(MatTichNguon.TUI, 1, "Rương Lương Sơn");
        }

        /// <summary>Rương Vàng Đại Chiến: gieo Phiếu Đổi Mật Tịch Siêu Cấp</summary>
        void MtWbRoll(string from)
        {
            if (!(MtRng.Next() < MatTichNguon.WB_PHIEU_P)) return;
            MtGiveGoods(MatTichNguon.PHIEU, 1, from);
        }

        void MtGiveGoods(string id, double n, string from)
        {
            var k = Shops.MatKey(id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            var look = ItemLooks.Goods(id);
            Emit(new LootEvent { Kind = "item", Text = look?.Name ?? id, N = n, Q = look?.Quality ?? 3 });
            Log(from + ": nhận được " + Js.Num(n) + " " + (look?.Name ?? id) + ".", "good"); Rev++;
        }

        /* ---------------- Túi mật tịch sư môn cao cấp ---------------- */

        string MtUseGoodsWhy(string id)
        {
            var look = ItemLooks.Goods(id);
            if (GoodsAll(id) < 1) return "Không có " + look.Name + " trong hành trang.";
            if (id == MatTichNguon.PHIEU) return look.Name + " dùng ở Tiệm Danh Vọng khi nâng Chân Quyển cao cấp lên siêu cấp.";
            if (id == MatTichNguon.MANH90) return look.Name + " dùng để đổi Bí Điển ở Nhà Sưu Tầm Mật Tịch, Phụng Tường phủ.";
            if (id == MatTichNguon.MANH99) return look.Name + " dùng để ghép Mật Tịch Siêu Cấp 99 ở Nhà Sưu Tầm Mật Tịch, Phụng Tường phủ.";
            if (!Jx2Books.Loaded) return "Chưa nạp bảng mật tịch.";
            return null;
        }
        /// <summary>Mở túi (shimen_book_bag.lua → MA_GiveFactionBook): một trong 17 cuốn trung cấp, chia đều, không theo hệ phái người mở</summary>
        bool MtUseGoods(string id)
        {
            if (MtUseGoodsWhy(id) != null) return false;
            TakeGoods(id, 1);
            var l = MatTichNguon.LS_BOOKS; MtGain(l[(int)Math.Min(l.Length - 1, Math.Floor(MtRng.Next() * l.Length))], "Mở " + ItemLooks.Goods(id).Name);
            return true;
        }

        /* ---------------- Đường đổi ---------------- */

        /// <summary>Cuốn nhận của đường đổi t đúng hệ phái người chơi; null khi hệ phái không có</summary>
        public BookDef MtOwnOut(MtTrade t) => t?.OutGrp == null ? null : MatTichNguon.Of(t.OutGrp, C.Branch);

        /// <summary>Cuốn sách nộp được cho đường đổi t: đúng nhóm, cùng hệ phái khi t.InSame, không phải cuốn đang mang ở hai ô</summary>
        bool MtCanGive(MtTrade t, Book b)
        {
            var d = b == null ? null : Jx2Books.Book(b.N); if (d == null || d.Grp != t.InGrp) return false;
            if (b.Id == C.BookOn || b.Id == C.BookPhu) return false;
            return !t.InSame || d.Branch == C.Branch;
        }

        /// <summary>
        /// Cuốn mặc định sẽ nộp cho đường đổi id: cuốn chưa khảm yếu quyết, cấp thấp nhất trước, rồi ít thành hơn, rồi id nhỏ; tối đa t.InN cuốn
        /// </summary>
        public List<Book> MtPick(string id)
        {
            var t = MatTichNguon.Trade(id); var r = new List<Book>(); if (t?.InGrp == null || C.Books == null) return r;
            foreach (var b in C.Books) if (MtCanGive(t, b) && (b.Jue == null || b.Jue.Count == 0)) r.Add(b);
            r.Sort((a, b) => a.Lvl != b.Lvl ? a.Lvl.CompareTo(b.Lvl) : a.Thanh != b.Thanh ? a.Thanh.CompareTo(b.Thanh) : a.Id.CompareTo(b.Id));
            if (r.Count > t.InN) r.RemoveRange(t.InN, r.Count - t.InN);
            return r;
        }

        /// <summary>
        /// Mọi cuốn nộp được cho đường đổi id (bảng đổi cho người chơi chọn, vòng M5), kể cả cuốn đã khảm yếu quyết: chưa khảm trước, rồi cấp
        /// thấp, ít thành, id nhỏ như MtPick. Cuốn đang mang ở hai ô không có ở đây
        /// </summary>
        public List<Book> MtCandidates(string id)
        {
            var t = MatTichNguon.Trade(id); var r = new List<Book>(); if (t?.InGrp == null || C.Books == null) return r;
            foreach (var b in C.Books) if (MtCanGive(t, b)) r.Add(b);
            int J(Book b) => b.Jue == null ? 0 : b.Jue.Count;
            r.Sort((a, b) => J(a) != J(b) ? J(a).CompareTo(J(b)) : a.Lvl != b.Lvl ? a.Lvl.CompareTo(b.Lvl) : a.Thanh != b.Thanh ? a.Thanh.CompareTo(b.Thanh) : a.Id.CompareTo(b.Id));
            return r;
        }

        /// <summary>Danh sách cuốn sẽ nộp: pick (id cuốn người chơi chọn) nếu có, không thì MtPick; null khi pick không hợp lệ</summary>
        List<Book> MtGive(MtTrade t, IList<double> pick, out string why)
        {
            why = null;
            if (pick == null || pick.Count == 0) return MtPick(t.Id);
            var r = new List<Book>();
            foreach (var uid in pick)
            {
                var b = BookById(uid);
                if (b == null) { why = "Không có cuốn đã chọn trong hành trang."; return null; }
                if (r.Contains(b)) { why = "Một cuốn chỉ nộp được một lần."; return null; }
                if (b.Id == C.BookOn || b.Id == C.BookPhu) { why = "Cất " + Jx2Books.Book(b.N)?.Name + " về hành trang trước khi nộp."; return null; }
                if (!MtCanGive(t, b)) { why = Jx2Books.Book(b.N)?.Name + " không hợp đường đổi này."; return null; }
                r.Add(b);
            }
            return r;
        }

        /// <summary>Tên nhóm sách nộp, dùng cho lý do thiếu sách</summary>
        static string MtGrpText(MtTrade t) => t.InGrp == "so" ? "mật tịch sư môn sơ cấp (cấp 45) bất kỳ" : Jx2Books.GrpName(t.InGrp) + " cùng hệ phái";

        /// <summary>
        /// Vì sao chưa đổi được theo đường id; null là đổi được. pick: id các cuốn sẽ nộp (bỏ trống thì lấy theo MtPick). Xét: bảng đã nạp, đúng
        /// chỗ (Nhà Sưu Tầm ở Phụng Tường phủ, tiệm danh vọng ở Đại Lý phủ), hệ phái có cuốn nhận, danh vọng, đủ món hàng, vàng, sách, ô hành trang
        /// </summary>
        public string MtTradeWhy(string id, IList<double> pick = null)
        {
            var t = MatTichNguon.Trade(id); if (t == null) return "Không có đường đổi này.";
            if (!Jx2Books.Loaded) return "Chưa nạp bảng mật tịch.";
            bool dv = t.Faction >= 0; string map = dv ? DanhVong.NPC_MAP : MatTichNguon.NPC_MAP;
            if (Map?.Def?.Id != map) return dv ? "Phải tới Tiệm Danh Vọng ở " + (World.MAP[map]?.Name ?? map) + "." : "Phải tới gặp " + MatTichNguon.NPC_NAME + " ở " + (World.MAP[map]?.Name ?? map) + ".";
            if (t.Own && MtOwnOut(t) == null) return C.Sect == "tanthu" ? "Phải bái sư nhập môn mới đổi được mật tịch theo hệ phái." : "Hệ phái của ngươi không có " + Jx2Books.GrpName(t.OutGrp) + ".";
            if (dv && DvPoints(t.Faction) < t.PopMin)
                return "Cần danh vọng " + DanhVong.FACTIONS[t.Faction].Name + " đạt " + DanhVong.TierName(t.PopMin) + " (" + Js.Num(t.PopMin) + "), hiện có " + Js.Num(DvPoints(t.Faction)) + ".";
            foreach (var (g, n) in t.Mats) if (GoodsAll(g) < n) return "Cần " + Js.Num(n) + " " + (ItemLooks.Goods(g)?.Name ?? g) + ", đang có " + Js.Num(GoodsAll(g)) + ".";
            if (t.Vang > 0 && C.Money < TrangBiBo.Money(t.Vang)) return "Cần " + Economy.Money(TrangBiBo.Money(t.Vang)) + ".";
            if (t.InGrp != null)
            {
                var give = MtGive(t, pick, out var w); if (give == null) return w;
                if (give.Count < t.InN) return "Cần " + Js.Num(t.InN) + " cuốn " + MtGrpText(t) + " chưa khảm yếu quyết, không phải cuốn đang mang; đang có " + Js.Num(give.Count) + ".";
                if (give.Count > t.InN) return "Chỉ nộp " + Js.Num(t.InN) + " cuốn.";
            }
            if (t.OutGoods != null && GoodsAll(t.OutGoods) < 1 && Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận " + ItemLooks.Goods(t.OutGoods)?.Name + ".";
            return null;
        }

        /// <summary>Đổi theo đường id (lệnh của người chơi, auto không gọi); trả cuốn vừa nhận (null khi nhận món hàng hay không đổi được)</summary>
        public Book MtTrade(string id, IList<double> pick = null)
        {
            if (MtTradeWhy(id, pick) != null) return null;
            var t = MatTichNguon.Trade(id); var c = C;
            var give = t.InGrp != null ? MtGive(t, pick, out _) : null;
            foreach (var (g, n) in t.Mats) TakeGoods(g, n);
            if (t.Vang > 0) c.Money -= TrangBiBo.Money(t.Vang);
            if (give != null) foreach (var b in give) c.Books.Remove(b);
            string from = t.Faction >= 0 ? "Tiệm Danh Vọng " + DanhVong.FACTIONS[t.Faction].Name : MatTichNguon.NPC_NAME;
            if (t.OutGoods != null) { MtGiveGoods(t.OutGoods, t.OutN, from); return null; }
            BookDef d = t.Own ? MtOwnOut(t) : null;
            if (d == null) { var pool = MatTichNguon.Pool(t.OutGrp); d = pool[(int)Math.Min(pool.Count - 1, Math.Floor(MtRng.Next() * pool.Count))]; }
            return MtGain(d.Id, from);
        }
    }
}
