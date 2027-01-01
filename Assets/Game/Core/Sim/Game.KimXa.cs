// Kim Xà (docs/thiet-ke/kim-xa.md): mở Túi Kim Xà ra một món 1 tới 3 sao theo tỉ lệ rương JX2. Dữ liệu và cách rút dòng ở Data/KimXa.cs. Nuôi,
// tinh luyện ở Ngũ Hành Tôn Giả dùng chung cho mọi món dưỡng thành (Thiên Hạ Vô Song, Linh Đồ, Hào Hiệp…; docs/thiet-ke/duong-thanh.md).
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
        /// <summary>
        /// Rút bù dòng dưỡng thành cho món cũ trong save (docs/thiet-ke/duong-thanh.md mục 4): món dưỡng thành ngoài Kim Xà, Hào Hiệp (Thiên Hạ Vô
        /// Song, Linh Đồ, Hào Hiệp, Ẩm Huyết…) sinh trước đợt này không có dòng nào; Game gọi lúc nạp save cho hành trang, đồ đang mặc, rương Thủ khố,
        /// hòm đấu giá, đồ Khí Phường chờ lấy. Dấu đã rút là Item.Hide khác null nên mỗi món chỉ rút một lần; RNG riêng theo id món (KimXa.ItemRng),
        /// không đụng chuỗi ngẫu nhiên chiến đấu. Đồ của người chơi ảo, sạp, phiên đấu giá sinh lại mỗi lần nên đã có dòng. Trả số món đã rút
        /// </summary>
        int DtBackfill()
        {
            var c = C; int n = 0;
            void F(Item it) { if (KimXa.Backfill(it)) n++; }
            if (c.Bag != null) foreach (var it in c.Bag) F(it);
            if (c.Equip != null) foreach (var k in c.Equip.Keys()) F(c.Equip[k]);
            if (c.Box != null) foreach (var it in c.Box) F(it);
            if (c.Gh?.AucBoxes != null) foreach (var b in c.Gh.AucBoxes) F(b?.It);
            if (c.TheLuc?.Made != null) foreach (var it in c.TheLuc.Made) F(it);
            if (n > 0) Log($"{Js.Grp(n)} món trang bị dưỡng thành cũ đã nhận thuộc tính dưỡng thành theo bảng của server.", "good");
            return n;
        }

        /// <summary>NPC Ngũ Hành Tôn Giả ở Thành Đô (equip_feed_npc.lua: mẫu Côn Lôn Tân Chưởng Môn, map 300 (1921, 3576))</summary>
        public const string KX_NPC = "jx300_nhtg";

        /// <summary>
        /// Vì sao chưa nuôi được món dưỡng thành it (Kim Xà, Hào Hiệp, Thiên Hạ Vô Song…; KimXa.Dt) bằng food (khóa Thiết Tinh) hay foodItem (món
        /// dưỡng thành khác trong hành trang); null là được: đứng gần Ngũ Hành Tôn Giả, món chưa tối đa, có thức ăn, đủ phí (kinh nghiệm × hệ số theo
        /// số sao, đồng JX2)
        /// </summary>
        public string KxFeedWhy(Item it, string food, Item foodItem, double n = 1)
        {
            var p = KimXa.Dt(it?.T); if (p == null) return "Không phải trang bị dưỡng thành.";
            if (!NearNpc(KX_NPC)) return "Phải đứng gần Ngũ Hành Tôn Giả ở Thành Đô.";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong hành trang.";
            if (KimXa.FeedLv(it) >= KimXa.MaxLv(p)) return "Trang bị đã đạt cấp dưỡng thành tối đa.";
            double exp = KxFoodExp(food, foodItem, n);
            if (foodItem != null)
            {
                if (foodItem == it || !KimXa.IsDt(foodItem) || !C.Bag.Contains(foodItem)) return "Thức ăn phải là trang bị dưỡng thành khác trong hành trang.";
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
            var p = KimXa.Dt(it.T); double exp = KxFoodExp(food, foodItem, n);
            C.Money -= TrangBiBo.Money(KimXa.FeedFee(p, exp) / 10000);
            if (foodItem != null) C.Bag.Remove(foodItem); else TakeGoods(food, n);
            double lv = KimXa.FeedLv(it), max = KimXa.MaxLv(p), have = (it.Fx ?? 0) + exp; int up = 0;
            while (lv < max && have >= KimXa.NeedExp(p, lv)) { have -= KimXa.NeedExp(p, lv); lv++; up++; }
            if (lv >= max) have = 0;
            it.Fl = lv; it.Fx = have; KimXa.Regrow(it);
            if (IsWorn(it)) Refresh();
            Log($"Nuôi {Items.ItemName(it)}: +{Js.Grp(exp)} kinh nghiệm" + (up > 0 ? $", lên cấp dưỡng thành {Js.Grp(lv)}." : "."), "good");
            for (int i = 0; i < (it.Hide?.Count ?? 0); i++)
            {
                double ul = KimXa.UnlockLv(it, i);
                if (ul > lv - up && ul <= lv) Log($"Mở thuộc tính ẩn: {KimXa.LineText(it.Hide[i])}.", "good");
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
            var p = KimXa.Dt(it?.T); if (p == null) return "Không phải trang bị dưỡng thành.";
            if (!NearNpc(KX_NPC)) return "Phải đứng gần Ngũ Hành Tôn Giả ở Thành Đô.";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong hành trang.";
            if (KxPendItem != null) return "Hãy chọn Thu hoạch hay Hủy bỏ kết quả tinh luyện trước.";
            var e = KimXa.Refine(p); if (e == null || (it.Hide?.Count ?? 0) == 0) return "Món này không có thuộc tính mở khóa để tinh luyện.";
            if (GoodsAll(e.Mat) < e.N) return $"Cần {Js.Grp(e.N)} {ItemLooks.Goods(e.Mat)?.Name}.";
            double fee = TrangBiBo.Money(e.Money / 10000);
            return C.Money < fee ? $"Cần {Economy.Money(fee)} phí tinh luyện." : null;
        }
        /// <summary>Tinh luyện món it: trừ vật liệu và phí, rút lại mọi dòng ẩn (KimXa.RollHide) vào kết quả chờ; người chơi chọn ở KxRefineTake</summary>
        public bool KxRefine(Item it)
        {
            var why = KxRefineWhy(it); if (why != null) { Log(why, "bad"); return false; }
            var e = KimXa.Refine(KimXa.Dt(it.T));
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
            if (GoodsAll(r.In) < r.InN * n) return $"Cần {Js.Grp(r.InN * n)} {ItemLooks.Goods(r.In)?.Name}.";
            return GoodsAll(MonPhoBan.BANG_TINH) < r.Bang * n ? $"Cần {Js.Grp(r.Bang * n)} {ItemLooks.Goods(MonPhoBan.BANG_TINH)?.Name}." : null;
        }
        /// <summary>Ghép n lần công thức i: trừ đá cấp dưới và Băng Tinh Thạch, cộng n viên cấp trên bản khóa như server (chắc chắn, không tốn tiền)</summary>
        public bool KxCombine(int i, double n = 1)
        {
            var why = KxCombineWhy(i, n); if (why != null) { Log(why, "bad"); return false; }
            var r = KimXa.COMBINE[i];
            TakeGoods(r.In, r.InN * n); TakeGoods(MonPhoBan.BANG_TINH, r.Bang * n);
            var k = Shops.MatKey(r.Out, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            Log($"Ghép được {Js.Grp(n)} {ItemLooks.Goods(r.Out)?.Name} (khóa).", "good");
            Rev++; return true;
        }

        /// <summary>Vì sao chưa đổi được n Bí Ngân Toản hay Bí Ngân Chùy (KimXa.HC_TOOLS) bằng Huân chương anh hùng; null là được</summary>
        public string KxToolWhy(string id, double n = 1)
        {
            int i = Array.FindIndex(KimXa.HC_TOOLS, t => t.Id == id); if (i < 0 || n < 1) return "Không đổi được món này.";
            if (!NearNpc(KX_NPC)) return "Phải đứng gần Ngũ Hành Tôn Giả ở Thành Đô.";
            double need = KimXa.HC_TOOLS[i].Hc * n;
            return GoodsAll(VanSuc.HUAN_CHUONG) < need ? $"Cần {Js.Grp(need)} {ItemLooks.Goods(VanSuc.HUAN_CHUONG)?.Name}." : null;
        }
        /// <summary>Đổi n Bí Ngân Toản hay Bí Ngân Chùy: trừ Huân chương anh hùng, món ra không khóa như cửa hàng 3029</summary>
        public bool KxTool(string id, double n = 1)
        {
            var why = KxToolWhy(id, n); if (why != null) { Log(why, "bad"); return false; }
            var t = Array.Find(KimXa.HC_TOOLS, x => x.Id == id);
            TakeGoods(VanSuc.HUAN_CHUONG, t.Hc * n);
            var k = Shops.MatKey(id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            Log($"Đổi được {Js.Grp(n)} {ItemLooks.Goods(id)?.Name}.", "good");
            Rev++; return true;
        }

        /* ---------------- Cường hóa Kim Xà (vòng 4) ---------------- */

        /// <summary>
        /// Vì sao chưa cường hóa được món Kim Xà it; null là được: đứng gần Thợ rèn Lưu (武器强化.lua), món đang mặc hay trong hành trang, chưa +15,
        /// đủ một viên vật liệu của cấp kế (KimXa.ENH) và phí
        /// </summary>
        public string KxEnhWhy(Item it, bool safe = false)
        {
            if (!KimXa.Is(it)) return "Không phải trang bị dưỡng thành.";
            if (!NearNpc(SMITH_LUU)) return "Phải đứng gần " + (World.Npc(SMITH_LUU)?.Name ?? "Thợ rèn Lưu") + ".";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong hành trang.";
            if (it.Plus >= KimXa.EnhMax) return $"Trang bị đã cường hóa tới +{Js.Grp(KimXa.EnhMax)}.";
            var r = KimXa.ENH[(int)it.Plus];
            if (GoodsAll(r.Mat) < 1) return $"Cần 1 {ItemLooks.Goods(r.Mat)?.Name}.";
            double fee = TrangBiBo.Money(KimXa.EnhFee(it.Plus) / 10000);
            if (C.Money < fee) return $"Cần {Economy.Money(fee)} phí cường hóa.";
            return safe ? SafeWhy(it) : null;
        }
        /// <summary>
        /// Cường hóa món Kim Xà it một cấp (engine 0x850112): trừ vật liệu và phí trước, thành công khi rand(100) nhỏ hơn tỉ lệ của bảng; thất
        /// bại về +0, hay về +7, +10 nếu đã định hồn (KimXa.EnhFailTo); không bao giờ mất món. Lên từ +10 trở lên thì báo toàn server. Trả 'ok' |
        /// 'fail' | 'no'
        /// </summary>
        public string KxEnhance(Item it, bool safe = false)
        {
            var why = KxEnhWhy(it, safe); if (why != null) { Log(why, "bad"); return "no"; }
            var r = KimXa.ENH[(int)it.Plus];
            TakeGoods(r.Mat, 1); C.Money -= TrangBiBo.Money(KimXa.EnhFee(it.Plus) / 10000);
            // Cường hóa an toàn (kiểu 3 của engine): tốn thêm Cường Hóa Quyển của dòng, thất bại giữ nguyên cấp (Game.ChiaVang.cs)
            if (safe) TakeGoods(SafeQuyen(it), 1);
            bool ok = KxRng.Next() * 100 < r.Odd;
            if (ok) it.Plus++; else if (!safe) it.Plus = KimXa.EnhFailTo(it, it.Plus);
            if (!ok) DhEnhFail();
            Emit(new EnhanceEvent { Ok = ok, Plus = it.Plus });
            if (ok) Log(it.Plus >= 10 ? $"Người chơi {C.Name} cường hóa {Items.ItemName(it)} lên +{Js.Grp(it.Plus)}!" : $"{Items.ItemName(it)} lên +{Js.Grp(it.Plus)}.", it.Plus >= 10 ? "ht" : "good");
            else Log($"Cường hóa {Items.ItemName(it)} thất bại, còn +{Js.Grp(it.Plus)}.", "bad");
            if (IsWorn(it)) Refresh();
            Rev++; return ok ? "ok" : "fail";
        }
        /// <summary>Vì sao chưa định hồn được món Kim Xà it bằng Định Hồn (big false, giữ +7) hay Đại Định Hồn (big true, giữ +10); null là được</summary>
        public string KxSoulWhy(Item it, bool big)
        {
            if (!KimXa.Is(it)) return "Không phải trang bị dưỡng thành.";
            if (!NearNpc(SMITH_LUU)) return "Phải đứng gần " + (World.Npc(SMITH_LUU)?.Name ?? "Thợ rèn Lưu") + ".";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong hành trang.";
            if (KimXa.HasDh(it, big ? KimXa.DH10 : KimXa.DH7)) return $"Trang bị đã định hồn (+{(big ? 10 : 7)}).";
            string g = big ? MonPhoBan.DAI_DINH_HON : TrangBiBoCt.DINH_HON;
            return GoodsAll(g) < 1 ? $"Cần 1 {ItemLooks.Goods(g)?.Name}." : null;
        }
        /// <summary>Định hồn món Kim Xà it: trừ một viên, gắn cờ giữ +7 hay +10 (engine không xét cấp cường hóa hiện tại, cờ ở lại sau mọi lần cường hóa)</summary>
        public bool KxSoul(Item it, bool big)
        {
            var why = KxSoulWhy(it, big); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(big ? MonPhoBan.DAI_DINH_HON : TrangBiBoCt.DINH_HON, 1);
            it.Dh = (double)((int)(it.Dh ?? 0) | (int)(big ? KimXa.DH10 : KimXa.DH7));
            Log($"{Items.ItemName(it)} đã định hồn: cường hóa từ +{(big ? 10 : 7)} trở lên thất bại sẽ về +{(big ? 10 : 7)}.", "good");
            Rev++; return true;
        }
    }
}
