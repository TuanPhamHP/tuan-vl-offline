// Hành trang và rương theo JX2 (chủ dự án 23/12/2026): nút "Tự động sắp xếp" của hai cửa sổ (ini update_c/4b7593bb SortOutItem,
// ui/d869935d BtnSortOut). Sức chứa ở Chars.BagCap, BagFull.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Tự động sắp xếp hành trang: theo thứ tự ô trang bị, phẩm chất cao trước, cấp cao trước, cường hóa cao trước</summary>
        public void SortBag() { SortItems(C.Bag); Rev++; }

        /// <summary>Tự động sắp xếp rương (phải đứng gần Thủ khố như lấy, gửi đồ)</summary>
        public bool BoxSort()
        {
            if (BoxWhy() != null) return false;
            SortItems(C.Box);
            // Vật phẩm xếp chồng xếp theo khóa, bỏ khóa đã hết
            var bm = C.BoxMats;
            if (bm != null)
            {
                var keys = bm.Keys(); keys.Sort(System.StringComparer.Ordinal); var m = new JsMap<double>();
                foreach (var k in keys) if (bm[k] > 0) m[k] = bm[k];
                C.BoxMats = m;
            }
            Rev++; return true;
        }

        static void SortItems(List<Item> l)
        {
            l.Sort((a, b) =>
            {
                int sa = System.Array.IndexOf(Items.SLOTS, a.Slot), sb = System.Array.IndexOf(Items.SLOTS, b.Slot);
                if (sa != sb) return (sa < 0 ? 99 : sa).CompareTo(sb < 0 ? 99 : sb);
                if (a.Q != b.Q) return b.Q.CompareTo(a.Q);
                if (a.Lvl != b.Lvl) return b.Lvl.CompareTo(a.Lvl);
                if (a.Plus != b.Plus) return b.Plus.CompareTo(a.Plus);
                return a.Id.CompareTo(b.Id);
            });
        }
    }
}
