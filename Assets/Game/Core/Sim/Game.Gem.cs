// Đá quý (Data/Gem.cs, docs/thiet-ke/da-quy.md): ở Hoàn Nhan Hy Y (Tương Dương) đục lỗ (luôn thành công, mỗi lần tốn đủ 4 loại đá theo bảng
// giá của mẫu), khảm (mỗi lỗ một viên, khảm đè thì đá cũ mất, món khóa), tháo (tốn Vật phẩm Xu bằng cấp đá, trả đá về; chủ dự án bật), ghép 4
// viên thành 1 viên cấp trên tới cấp 6 (phí vàng theo cấp); mở túi đá quý ở Túi đồ. Lỗ lưu ở Item.Gem, không tăng SAVE_V. RNG riêng.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng gemRng;
        /// <summary>RNG riêng của Đá quý (loại đá khi mở túi)</summary>
        Rng GemRng => gemRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x1b873593);

        string GemNearWhy() => Near(Gem.ROLE) ? null : "Phải đứng gần Hoàn Nhan Hy Y ở Tương Dương.";
        string GemOwnWhy(Item it) => it == null || (!IsWorn(it) && !C.Bag.Contains(it)) ? "Món phải đang mặc hay nằm trong hành trang." : null;
        void GemGive(string id, double n, bool locked) { var k = Shops.MatKey(id, locked); C.Mats[k] = Math.Max(0, C.Mats[k]) + n; }
        void GemChanged(Item it) { if (IsWorn(it)) Refresh(); Rev++; }
        /// <summary>Câu kết quả của lần đục, khảm, tháo, ghép, mở rương gần nhất (đúng câu ghi nhật ký; hội thoại Hoàn Nhan Hy Y hiện ở dòng đầu)</summary>
        public string GemLastText { get; private set; }
        void GemLog(string t) { GemLastText = t; Log(t, "good"); }

        /// <summary>Vì sao chưa đục được lỗ kế tiếp của món it; null là được: gần NPC, món có lỗ trong bảng, chưa đủ lỗ, đủ 4 loại đá theo giá của lỗ</summary>
        public string GemHoleWhy(Item it)
        {
            var w = GemNearWhy() ?? GemOwnWhy(it); if (w != null) return w;
            if (!Gem.Holeable(it)) return "Món này không đục lỗ được.";
            int k = Gem.Holes(it) + 1; if (k > Gem.MAX_HOLE) return $"Món đã có đủ {Gem.MAX_HOLE} lỗ.";
            var (n, lv) = Gem.HoleCost(it, k); if (!(n > 0)) return "Món này không đục thêm lỗ được.";
            for (int t = 1; t <= 4; t++) if (GoodsAll(Gem.Key(t, lv)) < n) return $"Cần {Js.Num(n)} {Gem.Def(Gem.Key(t, lv)).Name} (mỗi lần đục tốn đủ bốn loại đá).";
            return null;
        }
        /// <summary>Đục lỗ kế tiếp (common_enhance_gem, Gem_Op 0): trừ đủ 4 loại đá, lỗ thành trống (trị 1)</summary>
        public bool GemHole(Item it)
        {
            var why = GemHoleWhy(it); if (why != null) { Log(why, "bad"); return false; }
            int k = Gem.Holes(it) + 1; var (n, lv) = Gem.HoleCost(it, k);
            for (int t = 1; t <= 4; t++) TakeGoods(Gem.Key(t, lv), n);
            if (it.Gem == null) it.Gem = new System.Collections.Generic.List<double>();
            while (it.Gem.Count < k) it.Gem.Add(Gem.HOLE_NONE);
            it.Gem[k - 1] = Gem.HOLE_EMPTY;
            GemLog($"Đục lỗ thứ {k} trên {Items.ItemName(it)}."); GemChanged(it); return true;
        }

        /// <summary>Trị của lỗ k (1..3) trên món: 0 chưa đục, 1 trống, loại × 100 + cấp là đá</summary>
        public static double GemAt(Item it, int k) => it?.Gem != null && k >= 1 && k <= it.Gem.Count ? it.Gem[k - 1] : Gem.HOLE_NONE;
        /// <summary>Vì sao chưa khảm được viên gem vào lỗ k của món it; null là được</summary>
        public string GemInsertWhy(Item it, int k, string gem)
        {
            var w = GemNearWhy() ?? GemOwnWhy(it); if (w != null) return w;
            if (GemAt(it, k) < Gem.HOLE_EMPTY) return $"Lỗ thứ {k} chưa đục.";
            var g = Gem.Def(gem); if (g == null || Gem.PartOf(it.Slot) < 0) return "Không khảm được viên này.";
            return GoodsAll(gem) < 1 ? $"Không có {g.Name} trong hành trang." : null;
        }
        /// <summary>Khảm (Gem_Op 1): trừ một viên, ghi vào lỗ; lỗ đã có đá thì đá cũ mất (engine ghi đè); món khóa như lời của client</summary>
        public bool GemInsert(Item it, int k, string gem)
        {
            var why = GemInsertWhy(it, k, gem); if (why != null) { Log(why, "bad"); return false; }
            var g = Gem.Def(gem); var old = Gem.DefP(it.Gem[k - 1]);
            TakeGoods(gem, 1); it.Gem[k - 1] = g.P; it.Bind = true;
            GemLog($"Khảm {g.Name} vào lỗ thứ {k} của {Items.ItemName(it)}" + (old != null ? $", {old.Name} cũ bị thay mất." : "."));
            GemChanged(it); return true;
        }

        /// <summary>Vì sao chưa tháo được đá ở lỗ k; null là được: có đá, đủ Vật phẩm Xu bằng cấp đá (consume_cnt_remove)</summary>
        public string GemRemoveWhy(Item it, int k)
        {
            var w = GemNearWhy() ?? GemOwnWhy(it); if (w != null) return w;
            var g = Gem.DefP(GemAt(it, k)); if (g == null) return $"Lỗ thứ {k} chưa khảm đá.";
            return GoodsAll(TrangBiBoCt.XU) < g.Remove ? $"Cần {Js.Num(g.Remove)} {ItemLooks.Goods(TrangBiBoCt.XU)?.Name}." : null;
        }
        /// <summary>Tháo (Gem_Op 2, engine _DoRemoveGems; server khóa ở NPC, chủ dự án bật): trừ Xu, lỗ về trống, đá trả về bản khóa [Đ]</summary>
        public bool GemRemove(Item it, int k)
        {
            var why = GemRemoveWhy(it, k); if (why != null) { Log(why, "bad"); return false; }
            var g = Gem.DefP(it.Gem[k - 1]);
            TakeGoods(TrangBiBoCt.XU, g.Remove); it.Gem[k - 1] = Gem.HOLE_EMPTY; GemGive(g.Key, 1, true);
            GemLog($"Tháo {g.Name} khỏi lỗ thứ {k} của {Items.ItemName(it)}."); GemChanged(it); return true;
        }

        /// <summary>Số lần ghép được viên loại t lên cấp lv với số đá cấp lv − 1 và tiền đang có</summary>
        public double GemComposeMax(int t, int lv)
        {
            if (lv < 2 || lv > Gem.COMPOSE_MAX) return 0;
            double byGem = Math.Floor(GoodsAll(Gem.Key(t, lv - 1)) / Gem.COMPOSE_NEED), fee = TrangBiBo.Money(Gem.COMPOSE_GOLD[lv]);
            return fee > 0 ? Math.Min(byGem, Math.Floor(C.Money / fee)) : byGem;
        }
        /// <summary>Vì sao chưa ghép được n viên loại t cấp lv; null là được: gần NPC, cấp 2..6, đủ 4n viên cấp dưới và phí vàng</summary>
        public string GemComposeWhy(int t, int lv, double n = 1)
        {
            var w = GemNearWhy(); if (w != null) return w;
            if (t < 1 || t > 4 || lv < 2 || lv > Gem.COMPOSE_MAX || n < 1) return $"Chỉ ghép được tới cấp {Gem.COMPOSE_MAX}.";
            var lo = Gem.Def(Gem.Key(t, lv - 1));
            if (GoodsAll(lo.Key) < Gem.COMPOSE_NEED * n) return $"Cần {Js.Num(Gem.COMPOSE_NEED * n)} {lo.Name}.";
            double fee = TrangBiBo.Money(Gem.COMPOSE_GOLD[lv] * n);
            return C.Money < fee ? $"Cần {Economy.Money(fee)} phí ghép." : null;
        }
        /// <summary>Ghép n lần (Cẩm Nang Đá Quý, imp_item_gem_box.lua): 4 viên cấp lv − 1 ra 1 viên cấp lv, chắc chắn, phí vàng mỗi viên ra; viên ra không khóa như khi rút khỏi Cẩm Nang</summary>
        public bool GemCompose(int t, int lv, double n = 1)
        {
            var why = GemComposeWhy(t, lv, n); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(Gem.Key(t, lv - 1), Gem.COMPOSE_NEED * n); C.Money -= TrangBiBo.Money(Gem.COMPOSE_GOLD[lv] * n);
            GemGive(Gem.Key(t, lv), n, false);
            GemLog($"Ghép được {Js.Num(n)} {Gem.Def(Gem.Key(t, lv)).Name}."); Rev++; return true;
        }

        /// <summary>Số lượt Rương May Mắn đã quay hôm nay (ib: lượt loại hai)</summary>
        public double GemLuckyToday(bool ib) => C.Mats != null && C.Mats[Gem.K_LB_DAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, C.Mats[ib ? Gem.K_LB_IB : Gem.K_LB_FREE]) : 0;
        /// <summary>Vì sao chưa quay được n lượt Rương May Mắn (ib: lượt loại hai); null là được: gần NPC, cấp 90, còn lượt hôm nay, đủ Huân chương anh hùng</summary>
        public string GemLuckyWhy(bool ib, double n = 1)
        {
            var w = GemNearWhy(); if (w != null) return w;
            if (C.Rebirth * 100 + C.Lvl < Gem.LUCKY_LVL) return $"Cấp {Js.Num(Gem.LUCKY_LVL)} trở lên mới mở được Rương May Mắn Đá Quý.";
            double max = ib ? Gem.LUCKY_IB_MAX : Gem.LUCKY_FREE_MAX, left = max - GemLuckyToday(ib);
            if (n < 1 || left < n) return left <= 0 ? $"Hôm nay đã dùng hết {Js.Num(max)} lượt." : $"Hôm nay chỉ còn {Js.Num(left)} lượt.";
            double need = (ib ? Gem.LUCKY_IB_COST : Gem.LUCKY_FREE_COST) * n;
            return GoodsAll(VanSuc.HUAN_CHUONG) < need ? $"Cần {Js.Num(need)} {ItemLooks.Goods(VanSuc.HUAN_CHUONG)?.Name}." : null;
        }
        /// <summary>Quay n lượt (_lb_OnLottery): mỗi lượt trừ Huân chương anh hùng, ra một viên không khóa theo bảng, cấp 4 trở lên báo toàn server. Trả dòng kết quả hay null</summary>
        public string GemLucky(bool ib, double n = 1)
        {
            var why = GemLuckyWhy(ib, n); if (why != null) { Log(why, "bad"); return null; }
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            if (m[Gem.K_LB_DAY] != day) { m[Gem.K_LB_DAY] = day; m[Gem.K_LB_FREE] = 0; m[Gem.K_LB_IB] = 0; }
            var got = new System.Collections.Generic.Dictionary<string, double>(); var order = new System.Collections.Generic.List<string>();
            for (int i = 0; i < n; i++)
            {
                TakeGoods(VanSuc.HUAN_CHUONG, ib ? Gem.LUCKY_IB_COST : Gem.LUCKY_FREE_COST);
                var k = ib ? Gem.K_LB_IB : Gem.K_LB_FREE; m[k] = Math.Max(0, m[k]) + 1;
                var g = Gem.LuckyRoll(ib, GemRng.Next()); GemGive(g.Key, 1, false);
                if (!got.ContainsKey(g.Name)) { got[g.Name] = 0; order.Add(g.Name); } got[g.Name]++;
                if (g.Lv >= Gem.LUCKY_NEWS_LV) Log($"Chúc mừng {C.Name} mở Rương May Mắn Đá Quý nhận được {g.Name}!", "ht");
            }
            var parts = new System.Collections.Generic.List<string>(); foreach (var name in order) parts.Add(Js.Num(got[name]) + " " + name);
            string text = $"Rương May Mắn Đá Quý ({Js.Num(n)} lượt): được {string.Join(", ", parts)}.";
            GemLog(text); Rev++; return text;
        }

        /// <summary>
        /// Nâng đồ đã khảm lên món mới (sư môn, chiến trường, Hỏa Phụng): chủ dự án chốt 26/12/2026 chép lỗ và đá sang món mới khi món mới cũng có
        /// lỗ (server chỉ chép khi nâng thất bại); món mới không có lỗ thì đá trả về hành trang bản khóa [Đ], không mất
        /// </summary>
        void GemCarry(Item from, Item to)
        {
            if (from?.Gem == null || to == null) return;
            if (Gem.Holeable(to)) { to.Gem = new System.Collections.Generic.List<double>(from.Gem); return; }
            foreach (var v in from.Gem) { var g = Gem.DefP(v); if (g != null) { GemGive(g.Key, 1, true); Log($"{Items.ItemName(to)} không có lỗ: {g.Name} trả về hành trang.", "info"); } }
        }

        /// <summary>Vì sao chưa dùng được món đá quý id ở Túi đồ (UseGoodsWhy gọi); null là dùng được (chỉ túi đá quý)</summary>
        string GemUseGoodsWhy(string id)
        {
            if (Gem.PouchLv(id) > 0) return GoodsAll(id) < 1 ? $"Không có {ItemLooks.Goods(id)?.Name} trong hành trang." : null;
            return "Mang tới Hoàn Nhan Hy Y ở Tương Dương để khảm vào trang bị đã đục lỗ.";
        }
        /// <summary>Mở một túi đá quý (item_gem_pag.lua): một viên cấp của túi, loại ngẫu nhiên đều 4 loại, khóa</summary>
        bool GemUseGoods(string id) => GemOpenPouch(id, 1) > 0;
        /// <summary>Mở tối đa n túi đá quý id (UseGoodsN gộp một dòng nhật ký): mỗi túi một viên khóa cấp của túi, loại ngẫu nhiên; trả số túi đã mở</summary>
        double GemOpenPouch(string id, double n)
        {
            int lv = Gem.PouchLv(id); if (lv <= 0) return 0;
            var got = new double[5]; double k = 0;
            while (k < n && GoodsAll(id) >= 1) { TakeGoods(id, 1); int t = (int)GemRng.Int(1, 4); GemGive(Gem.Key(t, lv), 1, true); got[t]++; k++; }
            if (k < 1) return 0;
            var parts = new System.Collections.Generic.List<string>();
            for (int t = 1; t <= 4; t++) if (got[t] > 0)
                {
                    var g = Gem.Def(Gem.Key(t, lv)); parts.Add(Js.Num(got[t]) + " " + g.Name);
                    Emit(new LootEvent { Kind = "mat", Text = g.Name, Q = ItemLooks.Goods(g.Key)?.Quality ?? 2 });
                }
            GemLog(k == 1 ? $"Mở {ItemLooks.Goods(id)?.Name}: nhận được 1 {Gem.Def(Gem.Key(Array.FindIndex(got, x => x > 0), lv)).Name} (khóa)."
                          : $"Mở {Js.Num(k)} {ItemLooks.Goods(id)?.Name}: nhận được {string.Join(", ", parts)} (khóa).");
            Rev++; return k;
        }
    }
}
