// Kim Xà (docs/thiet-ke/kim-xa.md): mở Túi Kim Xà ra một món 1 sao. Dữ liệu và cách rút dòng ở Data/KimXa.cs.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng kxRng;
        /// <summary>RNG riêng của Kim Xà (chọn món, rút dòng), để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng KxRng => kxRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x4b58a915);

        /// <summary>
        /// Mở Túi Kim Xà (UseGoods gọi sau khi đã trừ một túi, UseGoodsWhy đã chừa ô trống): một món 1 sao ngẫu nhiên, ba món
        /// ngang nhau (trang duyệt KX-6: game mới có bậc 1 sao). Túi khóa (mua bằng linh thạch khóa) thì món cũng khóa
        /// </summary>
        void KxOpenBag(bool locked)
        {
            var pool = new List<KxPiece>(); foreach (var p in KimXa.PIECES) if (p.Star == 1) pool.Add(p);
            var rng = KxRng; var pick = pool[(int)rng.Int(0, pool.Count - 1)];
            var it = KimXa.Make(pick, C.NextId++, rng); if (locked) it.Bind = true;
            C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Mở {ItemLooks.Goods(KimXa.BAG).Name}: nhận được {Items.ItemName(it)}.", "good");
        }
    }
}
