// Thương Hải Châu (docs/thiet-ke/thuong-hai-chau.md): lệnh công khai giám định, đeo, tháo, tôi luyện, tách và hai nguồn châu (lật bài qua
// ải Kiếm Đãng Yến Vân, trùm từ cấp ThuongHai.BOSS_LV). Dữ liệu và luật ở Data/ThuongHai.cs; giao diện và auto chỉ gọi các lệnh này.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng lpRng;
        /// <summary>RNG riêng của Thương Hải Châu (giám định, dòng phụ, tôi luyện, rơi), để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng LpRng => lpRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x1c9a3e57);

        JsMap<Item> PearlSlots => C.Pearls ??= new JsMap<Item>();
        List<Item> PearlBox => C.PearlBag ??= new List<Item>();
        /// <summary>Lý do chưa dùng được Thương Hải Châu (null là dùng được)</summary>
        public string PearlWhy() => ThuongHai.Why(C);
        /// <summary>Số viên chưa giám định cấp lv (khóa hoặc không) đang có</summary>
        public double UnidCount(int lv, bool bind) => C.Mats[ThuongHai.Unid(lv, bind)];
        /// <summary>Món châu theo id trong Tráp hoặc 7 ô; slot là ô đang đeo ("1" … "7"), null nếu ở Tráp</summary>
        Item PearlById(double id, out string slot)
        {
            slot = null;
            foreach (var kv in PearlSlots) if (kv.Value != null && kv.Value.Id == id) { slot = kv.Key; return kv.Value; }
            foreach (var it in PearlBox) if (it.Id == id) return it;
            return null;
        }
        void PearlChanged() { Refresh(); Rev++; }

        /// <summary>Vì sao chưa giám định được một viên cấp lv; null là được</summary>
        public string IdentifyPearlWhy(int lv, bool bind)
        {
            var w = PearlWhy(); if (w != null) return w;
            if (!(UnidCount(lv, bind) > 0)) return "Vật phẩm không thể giám định Thương Hải Châu!";
            if (PearlBox.Count >= ThuongHai.BAG_MAX) return "Tráp đã đầy.";
            return null;
        }
        /// <summary>Giám định một viên chưa giám định cấp lv (miễn phí): ra một châu cấp lv vào Tráp, viên khóa ra châu khóa</summary>
        public bool IdentifyPearl(int lv, bool bind)
        {
            if (IdentifyPearlWhy(lv, bind) != null) return false;
            var p = ThuongHai.Identify(lv, LpRng); if (p == null) return false;
            C.Mats[ThuongHai.Unid(lv, bind)] -= 1;
            var it = ThuongHai.Make(p, C.NextId++, LpRng, bind); PearlBox.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log("Giám định nhận được " + Items.ItemName(it) + ".", "good"); Rev++;
            return true;
        }

        /// <summary>Vì sao chưa đeo được châu id vào ô slot (1–7); null là được. Chữ theo bảng thông báo của client JX2</summary>
        public string EquipPearlWhy(double id, int slot)
        {
            var w = PearlWhy(); if (w != null) return w;
            if (slot < 1 || slot > ThuongHai.SLOTS) return "Ô không hợp lệ.";
            var it = PearlById(id, out var from); var p = ThuongHai.Of(it); if (p == null) return "Không có châu này.";
            if (PkMode != "luyen") return "Chỉ có thể hoán đổi Thương Hải Châu trong kiểu Luyện Công";
            // mỗi loại, mỗi dòng chính chỉ một viên (không tính ô đang thay và ô châu này đang đứng)
            foreach (var kv in PearlSlots)
            {
                if (kv.Key == slot.ToString() || kv.Key == from) continue;
                var q = ThuongHai.Of(kv.Value); if (q == null) continue;
                if (q.Cat == p.Cat || q.Main == p.Main) return "Chỉ được trang bị 1 Thương Hải Châu cùng loại hoặc cùng thuộc tính chính";
            }
            return null;
        }
        /// <summary>Đeo châu id (trong Tráp hay ô khác) vào ô slot; châu đang ở ô đó về chỗ cũ của châu mới (Tráp hay ô kia)</summary>
        public bool EquipPearl(double id, int slot)
        {
            if (EquipPearlWhy(id, slot) != null) return false;
            var it = PearlById(id, out var from); string key = slot.ToString(); var old = PearlSlots[key];
            if (from == null) PearlBox.Remove(it); else PearlSlots.Delete(from);
            PearlSlots[key] = it;
            if (old != null) { if (from == null) PearlBox.Add(old); else PearlSlots[from] = old; }
            PearlChanged(); return true;
        }
        /// <summary>Vì sao chưa tháo được châu ở ô slot; null là được</summary>
        public string UnequipPearlWhy(int slot)
        {
            if (PearlSlots[slot.ToString()] == null) return "Ô trống.";
            if (PkMode != "luyen") return "Chỉ có thể hoán đổi Thương Hải Châu trong kiểu Luyện Công";
            if (PearlBox.Count >= ThuongHai.BAG_MAX) return "Tráp đã đầy.";
            return null;
        }
        /// <summary>Tháo châu ở ô slot về Tráp</summary>
        public bool UnequipPearl(int slot)
        {
            if (UnequipPearlWhy(slot) != null) return false;
            string key = slot.ToString(); var it = PearlSlots[key]; PearlSlots.Delete(key); PearlBox.Add(it);
            PearlChanged(); return true;
        }

        /// <summary>Vì sao chưa tôi luyện được châu id; null là được (chữ theo script left_pearl.lua)</summary>
        public string QuenchPearlWhy(double id)
        {
            var w = PearlWhy(); if (w != null) return w;
            var it = PearlById(id, out _); var p = ThuongHai.Of(it); if (p == null) return "Không có châu này.";
            if (p.Lv < ThuongHai.QUENCH_MIN_LV) return "Thương Hải Châu cấp này không thể Tôi Luyện.";
            if (!ThuongHai.QuenchCost(it, out var vang, out var dust, out _)) return "Vật phẩm không cần Tôi Luyện nữa.";
            if (C.Money < Economy.Vang(vang)) return "Bạn không đủ tiền!";
            if (C.Mats[ThuongHai.DUST] < dust) return "[Bột Trân Châu] trên người không đủ " + dust + ".";
            return null;
        }
        /// <summary>Tôi luyện châu id một lần: trừ tiền, Bột Trân Châu; thành công thì một dòng phụ đang có tăng một mức. Trả true khi đã tôi luyện (thành công hay thất bại)</summary>
        public bool QuenchPearl(double id)
        {
            if (QuenchPearlWhy(id) != null) return false;
            var it = PearlById(id, out var slot); ThuongHai.QuenchCost(it, out var vang, out var dust, out _);
            C.Money -= Economy.Vang(vang); C.Mats[ThuongHai.DUST] -= dust;
            bool ok = ThuongHai.Quench(it, LpRng);
            Log(ok ? "Tôi Luyện thành công" : "Tôi Luyện thất bại", ok ? "good" : "info");
            if (slot != null) PearlChanged(); else Rev++;
            return true;
        }

        /// <summary>Vì sao chưa tách được châu id (chỉ châu trong Tráp, không khóa); null là được</summary>
        public string SplitPearlWhy(double id)
        {
            var it = PearlById(id, out var slot); if (ThuongHai.Of(it) == null) return "Không có châu này.";
            if (slot != null) return "Tháo châu ra Tráp rồi mới tách được.";
            return null;
        }
        /// <summary>Tách châu id ra Bột Trân Châu theo cấp (số lần tôi luyện không đổi số bột)</summary>
        public bool SplitPearl(double id)
        {
            if (SplitPearlWhy(id) != null) return false;
            var it = PearlById(id, out _); var p = ThuongHai.Of(it); int n = ThuongHai.DustOf(p.Lv);
            PearlBox.Remove(it); C.Mats[ThuongHai.DUST] += n;
            Log("Tách " + Items.ItemName(it) + " nhận " + n + " Bột Trân Châu.", "info"); Rev++;
            return true;
        }
        /// <summary>Tách một viên chưa giám định cấp lv (chỉ cấp 1–3 như danh sách cho phép của server)</summary>
        public bool SplitUnid(int lv, bool bind)
        {
            if (!ThuongHai.UnidSplit(lv) || !(UnidCount(lv, bind) > 0)) return false;
            int n = ThuongHai.DustOf(lv); C.Mats[ThuongHai.Unid(lv, bind)] -= 1; C.Mats[ThuongHai.DUST] += n;
            Log("Tách Thương Hải Châu Cấp " + lv + " (Chưa giám định) nhận " + n + " Bột Trân Châu.", "info"); Rev++;
            return true;
        }

        /// <summary>
        /// Dòng riêng của lưu phái trong bộ châu đang bật (bộ cấp cao, cột AttrID3_&lt;lưu phái&gt;): giảm chờ hay tăng sát thương một chiêu,
        /// cộng vào bảng chỉnh chiêu của yếu quyết (BuildJue gọi). Chiêu chưa học hay game không có thì bỏ
        /// </summary>
        void PearlMods()
        {
            if (C?.Pearls == null || !ThuongHai.Usable(C)) return;
            var s = ThuongHai.Suit(C.Pearls); if (s == null) return;
            foreach (var l in s.Lines)
            {
                if (l.Route == 0 || !ThuongHai.OnRoute(l, C.Branch) || !ThuongHai.SkillLine(l, out var id, out var v) || !(C.Skills[id] > 0)) continue;
                if (!jueMods.TryGetValue(id, out var m)) jueMods[id] = m = new JueMod();
                if (l.Magic == ThuongHai.SPEC_CD) m.CdSub += v / 18; else m.CoefK *= 1 + v / 100.0;
            }
        }

        /// <summary>Nhận một viên chưa giám định cấp lv (lật bài, trùm), khóa hay không</summary>
        void PearlGain(string from, int lv, bool bind)
        {
            var id = ThuongHai.Unid(lv, bind);
            C.Mats[id] += 1;
            Emit(new LootEvent { Kind = "item", Text = ItemLooks.Goods(id).Name, Q = ThuongHai.Look(id).Quality });
            Log(from + ": nhận " + ItemLooks.Goods(id).Name + ".", "good"); Rev++;
        }
        // Lá miễn phí theo server chỉ có ở Kiếm Đãng Yến Vân (Game.YenVan.Reward.cs YvFreeCard); lá tạm sau mỗi ải Tàng Kiếm đã bỏ (phiên Thương
        // Hải Châu đồng ý 25/12/2026)
        /// <summary>
        /// Nhận món của một lá: viên chưa giám định cấp lv, hoặc món g (game chưa có thì chỉ báo tên), khóa hay không; trả tên món ra (cũng ghi
        /// ở lastCard cho giao diện lật bài của Kiếm Đãng)
        /// </summary>
        string CardGive(int lv, (string Name, string Id, double N, double Pct) g, bool bind)
        {
            if (lv > 0) { PearlGain("Lật bài", lv, bind); return lastCard = ItemLooks.Goods(ThuongHai.Unid(lv, bind)).Name; }
            // Bình thuốc (Thiên Môn Hồng, Lam Dược của lá miễn phí): vào ô thuốc theo bậc, như dòng Pot của bảng thưởng phó bản
            var pot = MonPhoBan.PotSpec(g.Id);
            if (pot != null) { GivePots(pot, g.N, "Lật bài"); Rev++; return lastCard = (g.N > 1 ? Js.Num(g.N) + " " : "") + g.Name; }
            // Món game chưa có (Id null, hay id đã đặt mà chưa có thẻ món) thì chỉ báo tên
            if (!CardHasGoods(g.Id)) { Log("Lật bài: ra " + g.Name + " (game chưa có món này).", "info"); Rev++; return lastCard = g.Name; }
            var m = C.Mats; string key = Shops.MatKey(g.Id, bind); m[key] = m[key] + g.N;
            Emit(new LootEvent { Kind = "item", Text = ItemLooks.Goods(g.Id).Name, Q = 2 });
            Log("Lật bài: nhận " + (g.N > 1 ? Js.Grp(g.N) + " " : "") + ItemLooks.Goods(g.Id).Name + ".", "good"); Rev++;
            return lastCard = (g.N > 1 ? Js.Num(g.N) + " " : "") + ItemLooks.Goods(g.Id).Name;
        }
        /// <summary>Tên món của lá vừa lật (CardGive)</summary>
        string lastCard;
        /// <summary>
        /// Món id của một lá có thẻ món trong game không (ItemLooks.Goods: bảng món hàng, món của boss thế giới như Đồng Tế Chi Nguyện, Cổ Kim
        /// Thạch, bìa mật tịch) hay là bình thuốc (MonPhoBan.POT_ID); không thì lá chỉ báo tên
        /// </summary>
        public static bool CardHasGoods(string id) => id != null && (ItemLooks.Goods(id) != null || MonPhoBan.PotSpec(id) != null);
        /// <summary>Thiên Kiêu Lệnh đang có (thường và khóa)</summary>
        public double TklHave() => C.Mats[ThuongHai.TKL] + C.Mats[Shops.LOCK + ThuongHai.TKL];
        DungeonState paidD; int paidStage, paidN;
        /// <summary>Lá trả phí còn lật được ở ải vừa qua (ThuongHai.PAID_MAX mỗi ải)</summary>
        public int PaidLeft => Dungeon == null || !Dungeon.Done ? 0 : paidD == Dungeon && paidStage == Dungeon.Stage ? Math.Max(0, ThuongHai.PAID_MAX - paidN) : ThuongHai.PAID_MAX;
        /// <summary>
        /// Lý do chưa lật được lá trả phí (null là lật được), chữ theo JX2. Theo server lật bài chỉ có khi qua ải Kiếm Đãng Yến Vân (nguồn châu
        /// duy nhất cùng trùm từ cấp 100); trong Kiếm Đãng không đòi đã mở Thương Hải Châu (Game.YenVan.Reward.cs)
        /// </summary>
        public string PearlCardPaidWhy()
        {
            if (!InYenVan) return "Lật bài chỉ có khi qua ải Kiếm Đãng Yến Vân.";
            if (!Dungeon.Done) return "Chỉ lật bài được sau khi qua ải.";
            if (PaidLeft <= 0) return "Ải này đã lật hết " + ThuongHai.PAID_MAX + " lá.";
            if (TklHave() < ThuongHai.TKL_COST) return "Thiên Kiêu Lệnh mang theo trên người không đủ!";
            if (Chars.BagFull(C)) return "Hành trang không đủ chỗ.";
            return null;
        }
        /// <summary>
        /// Lật một lá trả phí (bảng JD_IB1): tốn ThuongHai.TKL_COST Thiên Kiêu Lệnh, lệnh khóa dùng trước, đã dùng lệnh khóa thì món ra cũng
        /// khóa; ra viên chưa giám định cấp 1–7 hoặc món khác (ThuongHai.CARD_PAID_GOODS)
        /// </summary>
        public bool PearlCardPaid()
        {
            var why = PearlCardPaidWhy(); if (why != null) { Log(why, "bad"); return false; }
            if (paidD != Dungeon || paidStage != Dungeon.Stage) { paidD = Dungeon; paidStage = Dungeon.Stage; paidN = 0; }
            paidN++;
            var m = C.Mats; string lk = Shops.LOCK + ThuongHai.TKL; bool bind = false;
            for (int i = 0; i < ThuongHai.TKL_COST; i++) { if (m[lk] >= 1) { m[lk] = m[lk] - 1; bind = true; } else m[ThuongHai.TKL] = m[ThuongHai.TKL] - 1; }
            // Kiếm Đãng bản Anh Hùng quay YXJD_IB1 (Game.YenVan.Reward.cs)
            var goods = InYenVan && Dungeon.Yv.Mode == YenVan.HERO ? YenVan.PaidGoodsHero() : ThuongHai.CARD_PAID_GOODS;
            ThuongHai.Card(ThuongHai.CARD_PAID, goods, LpRng, out int lv, out int gi);
            CardGive(lv, gi >= 0 ? goods[gi] : default, bind);
            return true;
        }
        /// <summary>Hạ trùm từ cấp ThuongHai.BOSS_LV: người chơi đủ điều kiện có ThuongHai.BOSS_P xác suất nhận một viên chưa giám định</summary>
        void PearlBoss(Actor m)
        {
            if (m?.Def?.Boss != true || m.Lvl < ThuongHai.BOSS_LV || !ThuongHai.Open(C)) return;
            if (LpRng.Chance(ThuongHai.BOSS_P)) PearlGain(m.Name, ThuongHai.DropLv(LpRng), false);
        }
    }
}
