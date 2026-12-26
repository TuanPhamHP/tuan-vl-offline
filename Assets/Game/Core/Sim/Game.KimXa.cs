// Kim Xà (docs/thiet-ke/kim-xa.md): mở Túi Kim Xà ra một món 1 tới 3 sao theo tỉ lệ rương JX2. Dữ liệu và cách rút dòng ở Data/KimXa.cs.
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
        /// Mở Túi Kim Xà (UseGoods gọi sau khi đã trừ một túi, UseGoodsWhy đã chừa ô trống): bốc bậc theo tỉ lệ rương JX2 (KimXa.BAG_W: 1, 2,
        /// 3 sao 30% mỗi bậc, 3 sao ngũ hành Kim tới Thổ 1% mỗi hệ, Âm 5%; trang duyệt KX-6), rồi một trong ba ô ngang nhau. Túi khóa (mua bằng
        /// linh thạch khóa) thì món cũng khóa
        /// </summary>
        void KxOpenBag(bool locked)
        {
            var rng = KxRng; double sum = 0; foreach (var w in KimXa.BAG_W) sum += w.W;
            double x = rng.Next() * sum; int par = KimXa.BAG_W[0].P;
            foreach (var w in KimXa.BAG_W) { if (x < w.W) { par = w.P; break; } x -= w.W; }
            var pool = new List<KxPiece>(); foreach (var p in KimXa.PIECES) if (p.Id.EndsWith("_" + par)) pool.Add(p);
            var pick = pool[(int)rng.Int(0, pool.Count - 1)];
            var it = KimXa.Make(pick, C.NextId++, rng); if (locked) it.Bind = true;
            C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Mở {ItemLooks.Goods(KimXa.BAG).Name}: nhận được {Items.ItemName(it)}.", "good");
        }

        /* ---------------- Dưỡng thành (vòng 2) ---------------- */

        /// <summary>NPC Ngũ Hành Tôn Giả ở Thành Đô (equip_feed_npc.lua: mẫu Côn Lôn Tân Chưởng Môn, map 300 (1921, 3576))</summary>
        public const string KX_NPC = "jx300_nhtg";

        /// <summary>
        /// Vì sao chưa nuôi được món it bằng food (khóa Thiết Tinh) hay foodItem (món Kim Xà khác trong hành trang); null là được: đứng gần Ngũ
        /// Hành Tôn Giả, món chưa tối đa, có thức ăn, đủ phí (kinh nghiệm × hệ số theo số sao, đồng JX2)
        /// </summary>
        public string KxFeedWhy(Item it, string food, Item foodItem, double n = 1)
        {
            var p = KimXa.Piece(it?.T); if (p == null) return "Không phải trang bị dưỡng thành.";
            if (!NearNpc(KX_NPC)) return "Phải đứng gần Ngũ Hành Tôn Giả ở Thành Đô.";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong hành trang.";
            if (KimXa.FeedLv(it) >= KimXa.MaxLv(p)) return "Trang bị đã đạt cấp dưỡng thành tối đa.";
            double exp = KxFoodExp(food, foodItem, n);
            if (foodItem != null)
            {
                if (foodItem == it || !KimXa.Is(foodItem) || !C.Bag.Contains(foodItem)) return "Thức ăn phải là trang bị dưỡng thành khác trong hành trang.";
            }
            else if (KimXa.FoodExp(food) <= 0) return "Thức ăn không hợp lệ.";
            else if (GoodsAll(food) < n) return $"Không đủ {ItemLooks.Goods(food)?.Name}.";
            if (exp <= 0) return "Thức ăn này không cho kinh nghiệm.";
            double fee = TrangBiBo.Money(KimXa.FeedFee(p, exp) / 10000);
            return C.Money < fee ? $"Cần {Economy.Money(fee)} phí dưỡng thành." : null;
        }
        double KxFoodExp(string food, Item foodItem, double n) => foodItem != null ? KimXa.ItemFoodExp(foodItem) : KimXa.FoodExp(food) * n;
        /// <summary>
        /// Nuôi món it: trừ thức ăn và phí, cộng kinh nghiệm, lên cấp theo bảng equip_feed_exp (phần thừa ở cấp tối đa mất), dòng hiện tính lại theo cấp,
        /// dòng ẩn mở khi đủ cấp. Trả số cấp đã lên
        /// </summary>
        public int KxFeed(Item it, string food, Item foodItem = null, double n = 1)
        {
            var why = KxFeedWhy(it, food, foodItem, n); if (why != null) { Log(why, "bad"); return -1; }
            var p = KimXa.Piece(it.T); double exp = KxFoodExp(food, foodItem, n);
            C.Money -= TrangBiBo.Money(KimXa.FeedFee(p, exp) / 10000);
            if (foodItem != null) C.Bag.Remove(foodItem); else TakeGoods(food, n);
            double lv = KimXa.FeedLv(it), max = KimXa.MaxLv(p), have = (it.Fx ?? 0) + exp; int up = 0;
            while (lv < max && have >= KimXa.NeedExp(p, lv)) { have -= KimXa.NeedExp(p, lv); lv++; up++; }
            if (lv >= max) have = 0;
            it.Fl = lv; it.Fx = have; KimXa.Regrow(it);
            if (IsWorn(it)) Refresh();
            Log($"Nuôi {Items.ItemName(it)}: +{Js.Num(exp)} kinh nghiệm" + (up > 0 ? $", lên cấp dưỡng thành {Js.Num(lv)}." : "."), "good");
            for (int i = 0; i < (it.Hide?.Count ?? 0); i++)
            {
                double ul = KimXa.UnlockLv(it, i);
                if (ul > lv - up && ul <= lv) Log($"Mở thuộc tính ẩn: {Jx2Attrs.Lines(new[] { it.Hide[i] })[0]}.", "good");
            }
            Rev++; return up;
        }
    }
}
