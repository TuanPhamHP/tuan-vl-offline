// Kim Xà (docs/thiet-ke/kim-xa.md): mở Túi Kim Xà ra một món 1 tới 3 sao theo tỉ lệ rương JX2. Dữ liệu và cách rút dòng ở Data/KimXa.cs.
using System;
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

        /* ---------------- Tinh luyện, mở khoáng, Băng Tinh Thạch (vòng 3) ---------------- */

        /// <summary>
        /// Kết quả tinh luyện đang chờ chọn: món và dòng ẩn mới. Không lưu vào save: đóng game giữa chừng là giữ thuộc tính cũ, như server khi đóng
        /// khung (vật liệu, phí đã mất)
        /// </summary>
        public Item KxPendItem { get; private set; }
        public List<Affix> KxPendHide { get; private set; }

        /// <summary>
        /// Vì sao chưa tinh luyện được món it; null là được: đứng gần Ngũ Hành Tôn Giả, món có dòng ẩn, không có kết quả đang chờ, đủ Luyện Lô
        /// Thiết đúng cấp và phí (equip_evolution, đồng JX2)
        /// </summary>
        public string KxRefineWhy(Item it)
        {
            var p = KimXa.Piece(it?.T); if (p == null) return "Không phải trang bị dưỡng thành.";
            if (!NearNpc(KX_NPC)) return "Phải đứng gần Ngũ Hành Tôn Giả ở Thành Đô.";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong hành trang.";
            if (KxPendItem != null) return "Hãy chọn Thu hoạch hay Hủy bỏ kết quả tinh luyện trước.";
            var e = KimXa.Refine(p); if (e == null || (it.Hide?.Count ?? 0) == 0) return "Món này không có thuộc tính mở khóa để tinh luyện.";
            if (GoodsAll(e.Mat) < e.N) return $"Cần {Js.Num(e.N)} {ItemLooks.Goods(e.Mat)?.Name}.";
            double fee = TrangBiBo.Money(e.Money / 10000);
            return C.Money < fee ? $"Cần {Economy.Money(fee)} phí tinh luyện." : null;
        }
        /// <summary>Tinh luyện món it: trừ vật liệu và phí, rút lại mọi dòng ẩn (KimXa.RollHide) vào kết quả chờ; người chơi chọn ở KxRefineTake</summary>
        public bool KxRefine(Item it)
        {
            var why = KxRefineWhy(it); if (why != null) { Log(why, "bad"); return false; }
            var e = KimXa.Refine(KimXa.Piece(it.T));
            TakeGoods(e.Mat, e.N); C.Money -= TrangBiBo.Money(e.Money / 10000);
            KxPendItem = it; KxPendHide = KimXa.RollHide(it, KxRng);
            Log($"Tinh luyện {Items.ItemName(it)}: chọn Thu hoạch để nhận thuộc tính mới, Hủy bỏ để giữ thuộc tính cũ.", "info");
            Rev++; return true;
        }
        /// <summary>Thu hoạch (takeNew: món nhận dòng ẩn mới) hay Hủy bỏ (giữ dòng cũ) kết quả tinh luyện đang chờ; vật liệu, phí không trả lại</summary>
        public bool KxRefineTake(bool takeNew)
        {
            var it = KxPendItem; if (it == null) return false;
            if (takeNew && (IsWorn(it) || C.Bag.Contains(it)))
            {
                it.Hide = KxPendHide; if (IsWorn(it)) Refresh();
                Log($"{Items.ItemName(it)} nhận thuộc tính mở khóa mới.", "good");
            }
            else Log($"{Items.ItemName(it)} giữ thuộc tính mở khóa cũ.", "info");
            KxPendItem = null; KxPendHide = null; Rev++; return true;
        }

        /// <summary>Vì sao chưa mở được khoáng id (UseGoodsWhy gọi); null là được: có dụng cụ mở</summary>
        string KxOreWhy(string id)
        {
            var tool = KimXa.ORES[KimXa.OreOf(id)].Tool;
            return GoodsAll(tool) < 1 ? $"Cần 1 {ItemLooks.Goods(tool)?.Name} để mở {ItemLooks.Goods(id)?.Name}." : null;
        }
        /// <summary>Mở một khoáng (UseGoods đã trừ khoáng): trừ một dụng cụ, ra một viên đá không khóa cấp 1 tới 4 theo KimXa.ORE_W</summary>
        void KxOpenOre(string id)
        {
            int o = KimXa.OreOf(id); TakeGoods(KimXa.ORES[o].Tool, 1);
            var got = KimXa.OreRoll(o, KxRng.Next()); var k = Shops.MatKey(got, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Emit(new LootEvent { Kind = "mat", Text = ItemLooks.Goods(got)?.Name, Q = ItemLooks.Goods(got)?.Quality ?? 2 });
            Log($"Mở {ItemLooks.Goods(id)?.Name}: nhận được 1 {ItemLooks.Goods(got)?.Name}.", "good");
        }

        /// <summary>Số lần ghép được công thức i của Băng Tinh Thạch với số món đang có (KimXa.COMBINE)</summary>
        public double KxCombineMax(int i)
        {
            if (i < 0 || i >= KimXa.COMBINE.Length) return 0;
            var r = KimXa.COMBINE[i];
            return Math.Floor(Math.Min(GoodsAll(r.In) / r.InN, GoodsAll(MonPhoBan.BANG_TINH) / r.Bang));
        }
        /// <summary>Vì sao chưa ghép được n lần công thức i; null là được: đứng gần Ngũ Hành Tôn Giả, đủ đá cấp dưới và Băng Tinh Thạch</summary>
        public string KxCombineWhy(int i, double n = 1)
        {
            if (i < 0 || i >= KimXa.COMBINE.Length || n < 1) return "Công thức không hợp lệ.";
            if (!NearNpc(KX_NPC)) return "Phải đứng gần Ngũ Hành Tôn Giả ở Thành Đô.";
            var r = KimXa.COMBINE[i];
            if (GoodsAll(r.In) < r.InN * n) return $"Cần {Js.Num(r.InN * n)} {ItemLooks.Goods(r.In)?.Name}.";
            return GoodsAll(MonPhoBan.BANG_TINH) < r.Bang * n ? $"Cần {Js.Num(r.Bang * n)} {ItemLooks.Goods(MonPhoBan.BANG_TINH)?.Name}." : null;
        }
        /// <summary>Ghép n lần công thức i: trừ đá cấp dưới và Băng Tinh Thạch, cộng n viên cấp trên bản khóa như server (chắc chắn, không tốn tiền)</summary>
        public bool KxCombine(int i, double n = 1)
        {
            var why = KxCombineWhy(i, n); if (why != null) { Log(why, "bad"); return false; }
            var r = KimXa.COMBINE[i];
            TakeGoods(r.In, r.InN * n); TakeGoods(MonPhoBan.BANG_TINH, r.Bang * n);
            var k = Shops.MatKey(r.Out, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            Log($"Ghép được {Js.Num(n)} {ItemLooks.Goods(r.Out)?.Name} (khóa).", "good");
            Rev++; return true;
        }

        /// <summary>Vì sao chưa đổi được n Bí Ngân Toản hay Bí Ngân Chùy (KimXa.HC_TOOLS) bằng Huân chương anh hùng; null là được</summary>
        public string KxToolWhy(string id, double n = 1)
        {
            int i = Array.FindIndex(KimXa.HC_TOOLS, t => t.Id == id); if (i < 0 || n < 1) return "Không đổi được món này.";
            if (!NearNpc(KX_NPC)) return "Phải đứng gần Ngũ Hành Tôn Giả ở Thành Đô.";
            double need = KimXa.HC_TOOLS[i].Hc * n;
            return GoodsAll(VanSuc.HUAN_CHUONG) < need ? $"Cần {Js.Num(need)} {ItemLooks.Goods(VanSuc.HUAN_CHUONG)?.Name}." : null;
        }
        /// <summary>Đổi n Bí Ngân Toản hay Bí Ngân Chùy: trừ Huân chương anh hùng, món ra không khóa như cửa hàng 3029</summary>
        public bool KxTool(string id, double n = 1)
        {
            var why = KxToolWhy(id, n); if (why != null) { Log(why, "bad"); return false; }
            var t = Array.Find(KimXa.HC_TOOLS, x => x.Id == id);
            TakeGoods(VanSuc.HUAN_CHUONG, t.Hc * n);
            var k = Shops.MatKey(id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            Log($"Đổi được {Js.Num(n)} {ItemLooks.Goods(id)?.Name}.", "good");
            Rev++; return true;
        }
    }
}
