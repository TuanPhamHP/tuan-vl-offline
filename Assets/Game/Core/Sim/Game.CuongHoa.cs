// Cường hóa đồ thường theo luật VNG (docs/thiet-ke/gia-cho-cuong-hoa.md, chủ dự án giao 28/12/2026): định hồn ở Thợ rèn để thất bại từ +7,
// +10 trở lên chỉ rớt về +7, +10 (engine JX2, hàm Định Hồn 0x851d94; cùng cờ Item.Dh với Kim Xà), điểm cường hóa +16..+20 của VNG. Lệnh
// cường hóa ở Game.Commands.cs (Enhance).
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Khóa c.Mats giữ điểm cường hóa +16..+20 của từng món (theo mã món), không đổi cấu trúc save</summary>
        static string EnhPtsKey(Item it) => "chd_" + Js.Num(it.Id);
        /// <summary>Điểm cường hóa (số lần thất bại ở cấp đang có, từ +15 trở lên) của món</summary>
        public double EnhPts(Item it) => it == null ? 0 : System.Math.Max(0, C.Mats[EnhPtsKey(it)]);
        void EnhPtsSet(Item it, double n) { if (n > 0) C.Mats[EnhPtsKey(it)] = n; else C.Mats.Delete(EnhPtsKey(it)); }

        /// <summary>
        /// Vì sao chưa cường hóa được món it ở Thợ rèn (lệnh Enhance, safe là cường hóa an toàn); null là được. Trang sức không cường hóa được
        /// (Items.IsJewel, chủ dự án chốt 29/12/2026); Kim Xà cường hóa ở Thợ rèn Lưu, Văn Sức ở Lưu Thi Anh, ngoại trang và món đã hợp bộ Bát Quái
        /// không cường hóa; còn lại cần đứng gần Thợ rèn, chưa tối đa, đủ tiền và tinh thiết
        /// </summary>
        public string EnhanceWhy(Item it, bool safe = false)
        {
            if (it == null) return "Chưa chọn món.";
            if (Items.IsJewel(it)) return Items.JEWEL_NO_ENH;
            if (KimXa.Is(it)) return "Trang bị dưỡng thành cường hóa ở Thợ rèn Lưu (Tương Dương).";
            if (VanSuc.Is(it) || ThoiTrang.Is(it) || BatQuai.InSuitLock(it)) return "Món này không cường hóa ở Thợ rèn.";
            if (!Near("smith")) return "Phải đứng gần Thợ rèn.";
            if (it.Plus >= Items.PlusMaxOf(it)) return "Đã đạt mức tối đa.";
            var e = Items.EnhanceCost(it); if (C.Money < e.Money || C.Iron < e.Iron) return "Không đủ tiền hoặc tinh thiết.";
            return safe ? SafeWhy(it) : null;
        }

        /// <summary>
        /// Vì sao chưa định hồn được món it bằng Định Hồn Thiên Thạch Thần Thạch (big false, giữ +7) hay Đại Định Hồn (big true, giữ +10); null
        /// là được: đứng gần Thợ rèn, món đang mặc hay trong túi, món cường hóa được ở Thợ rèn, chưa có cờ đó, có một viên. Kim Xà định hồn ở Thợ
        /// rèn Lưu (KxSoul)
        /// </summary>
        public string SoulWhy(Item it, bool big)
        {
            if (it == null) return "Chưa chọn món.";
            if (Items.IsJewel(it)) return Items.JEWEL_NO_ENH;
            if (KimXa.Is(it)) return "Trang bị dưỡng thành định hồn ở Thợ rèn Lưu (Tương Dương).";
            if (VanSuc.Is(it) || ThoiTrang.Is(it) || BatQuai.InSuitLock(it)) return "Món này không cường hóa ở Thợ rèn.";
            if (!Near("smith")) return "Phải đứng gần Thợ rèn.";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong túi.";
            if (KimXa.HasDh(it, big ? KimXa.DH10 : KimXa.DH7)) return $"Món đã định hồn (+{(big ? 10 : 7)}).";
            string g = big ? MonPhoBan.DAI_DINH_HON : TrangBiBoCt.DINH_HON;
            return GoodsAll(g) < 1 ? $"Cần 1 {ItemLooks.Goods(g)?.Name}." : null;
        }
        /// <summary>Định hồn món it: trừ một viên, gắn cờ giữ +7 hay +10; cờ ở lại sau mọi lần cường hóa (engine không xét cấp cường hóa hiện tại)</summary>
        public bool Soul(Item it, bool big)
        {
            var why = SoulWhy(it, big); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(big ? MonPhoBan.DAI_DINH_HON : TrangBiBoCt.DINH_HON, 1);
            it.Dh = (double)((int)(it.Dh ?? 0) | (int)(big ? KimXa.DH10 : KimXa.DH7));
            Log($"{Items.ItemName(it)} đã định hồn: cường hóa từ +{(big ? 10 : 7)} trở lên thất bại sẽ về +{(big ? 10 : 7)}.", "good");
            Rev++; return true;
        }
    }
}
