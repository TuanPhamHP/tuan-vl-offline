// Món dễ còn lại của bảng thưởng (Data/MonDe.cs; docs/thiet-ke/mon-chua-co.md mục 15): cường hóa cao cấp Văn Sức bằng Cổ Kim Thạch, Điểm
// Tinh Ngọc-Nhỏ (armory_advance.txt) và Võ Lâm Bảo Điển đổi mật tịch (wulinbaodian.lua). Lệnh của người chơi, auto không gọi; không RNG riêng
// ngoài MtRng của cuốn mật tịch mới (Game.MatTichNguon.cs), nên chuỗi ngẫu nhiên chiến đấu không đổi. Không đổi save.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------- Cường hóa cao cấp Văn Sức ---------- */

        /// <summary>
        /// Vì sao chưa dùng được đá stone (Cổ Kim Thạch, Điểm Tinh Ngọc-Nhỏ) cho Văn Sức it; null là được. Server mở giao diện cường hóa loại 203
        /// ngay khi dùng đá (armory_enhance.lua OnUse), nên không đòi đứng gần Lưu Thi Anh. Văn Sức đã ở cấp đích hay cao hơn thì không dùng [Đ]
        /// </summary>
        public string VsAdvanceWhy(Item it, string stone)
        {
            int to = System.Math.Min(MonDe.AdvanceTo(stone), VanSuc.PlusMax);
            if (to <= 0) return "Không phải đá cường hóa cao cấp Văn Sức.";
            string name = ItemLooks.Goods(stone)?.Name ?? stone;
            if (VsHave(stone) < 1) return "Không có " + name + " trong hành trang.";
            if (!VanSuc.Is(it)) return "Chỉ dùng được cho Văn Sức.";
            if (!VsOwned(it)) return "Món này không ở trên người hay trong hành trang.";
            if (it.Plus >= to) return Items.ItemName(it) + " đã ở +" + Js.Grp(it.Plus) + ", " + name + " chỉ nâng tới +" + Js.Grp(to) + ".";
            return null;
        }

        /// <summary>
        /// Dùng một đá stone nâng thẳng Văn Sức it lên cấp đích của armory_advance.txt (Cổ Kim Thạch +10, Điểm Tinh Ngọc-Nhỏ +15), chắc chắn
        /// thành công; phẩm chất, dòng, cờ khóa giữ nguyên (FinallyQuality, Bind −1). Đá khóa dùng trước, món không khóa thêm như VsEnhance [Đ]
        /// </summary>
        public bool VsAdvance(Item it, string stone)
        {
            if (VsAdvanceWhy(it, stone) != null) return false;
            int to = System.Math.Min(MonDe.AdvanceTo(stone), VanSuc.PlusMax); bool worn = VsWorn(it);
            string name = Items.ItemName(it); double from = it.Plus;
            VsTake(stone, 1);
            it.Plus = to;
            Emit(new EnhanceEvent { Ok = true, Plus = it.Plus });
            Log("Dùng " + ItemLooks.Goods(stone).Name + ": " + name + " từ +" + Js.Grp(from) + " lên thẳng +" + Js.Grp(to) + ".", "good");
            if (worn) Refresh();
            Rev++; return true;
        }

        /* ---------- Võ Lâm Bảo Điển ---------- */

        /// <summary>Cuốn sẽ nhận của lựa chọn kind: Mật tịch ngũ hành toàn tập, hay cuốn sư môn trung cấp đúng hệ phái người chơi</summary>
        public BookDef BdOut(int kind) =>
            kind == MonDe.BD_NGU_HANH ? Jx2Books.Book(MonDe.NGU_HANH_TT) : kind == MonDe.BD_SU_MON ? MatTichNguon.Of("trung", C.Branch) : null;

        /// <summary>Cuốn b nộp được cho lựa chọn kind: Ngũ Hành Mật tịch, hay cuốn sư môn sơ cấp cùng hệ phái; không phải cuốn đang mang ở hai ô</summary>
        bool BdCanGive(int kind, Book b)
        {
            var d = b == null ? null : Jx2Books.Book(b.N); if (d == null || b.Id == C.BookOn || b.Id == C.BookPhu) return false;
            return kind == MonDe.BD_NGU_HANH ? d.Id == MonDe.NGU_HANH : kind == MonDe.BD_SU_MON && d.Grp == "so" && C.Branch != null && d.Branch == C.Branch;
        }

        /// <summary>
        /// Cuốn sẽ nộp cho lựa chọn kind: chưa khảm yếu quyết, cấp thấp trước, rồi ít thành, rồi id nhỏ, tối đa MonDe.BdNeed(kind) cuốn như
        /// MtPick [Đ] (server nhận bất kỳ cuốn nào đúng mã, người chơi đặt vào ô)
        /// </summary>
        public List<Book> BdPick(int kind)
        {
            var r = new List<Book>(); if (C.Books == null) return r;
            foreach (var b in C.Books) if (BdCanGive(kind, b) && (b.Jue == null || b.Jue.Count == 0)) r.Add(b);
            r.Sort((a, b) => a.Lvl != b.Lvl ? a.Lvl.CompareTo(b.Lvl) : a.Thanh != b.Thanh ? a.Thanh.CompareTo(b.Thanh) : a.Id.CompareTo(b.Id));
            int n = MonDe.BdNeed(kind); if (r.Count > n) r.RemoveRange(n, r.Count - n);
            return r;
        }

        /// <summary>
        /// Vì sao chưa đổi được theo lựa chọn kind của Võ Lâm Bảo Điển; null là đổi được (confirm_change_miji, OnPutinCheck): bảng mật tịch đã nạp,
        /// có Bảo Điển, đã vào lưu phái và hệ phái có cuốn trung cấp (lựa chọn 3), đủ cuốn nộp. Dùng ở bất cứ đâu như OnUse của server
        /// </summary>
        public string BdWhy(int kind)
        {
            if (kind != MonDe.BD_NGU_HANH && kind != MonDe.BD_SU_MON) return "Không có lựa chọn này.";
            if (!Jx2Books.Loaded) return "Chưa nạp bảng mật tịch.";
            if (GoodsAll(MonDe.BAO_DIEN) < 1) return "Trong người bạn không có 1 Võ Lâm Bảo Điển.";
            if (kind == MonDe.BD_SU_MON && (C.Sect == "tanthu" || C.Branch == null)) return "Hay là thiếu hiệp vào lưu phái trước rồi đến đổi Mật tịch sư môn.";
            if (BdOut(kind) == null) return kind == MonDe.BD_SU_MON ? "Hệ phái của ngươi không có mật tịch sư môn trung cấp." : "Chưa nạp bảng mật tịch.";
            int need = MonDe.BdNeed(kind), have = BdPick(kind).Count;
            if (have >= need) return null;
            if (kind == MonDe.BD_NGU_HANH)
                return "Cần " + Js.Grp(need) + " Ngũ Hành Mật tịch chưa khảm yếu quyết, không phải cuốn đang mang; đang có " + Js.Grp(have) + ".";
            var so = new List<string>(); foreach (var id in MatTichNguon.SoPair(C.Branch)) so.Add(Jx2Books.Book(id)?.Name);
            return "Cần 1 cuốn " + string.Join(" hoặc ", so) + " chưa khảm yếu quyết, không phải cuốn đang mang.";
        }

        /// <summary>Đổi theo lựa chọn kind của Võ Lâm Bảo Điển (lệnh của người chơi): nộp cuốn và một Bảo Điển (bản khóa trước), nhận cuốn mới ở cấp 1</summary>
        public Book BdTrade(int kind)
        {
            if (BdWhy(kind) != null) return null;
            var give = BdPick(kind); var d = BdOut(kind);
            foreach (var b in give) C.Books.Remove(b);
            TakeGoods(MonDe.BAO_DIEN, 1);
            return MtGain(d.Id, "Võ Lâm Bảo Điển");
        }
    }
}
