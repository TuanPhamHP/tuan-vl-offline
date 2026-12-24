// Thương Hải Châu (docs/thiet-ke/thuong-hai-chau.md): lệnh công khai giám định, đeo, tháo, tôi luyện, tách và hai nguồn châu (lật bài qua
// ải Tàng Kiếm, trùm từ cấp ThuongHai.BOSS_LV). Dữ liệu và luật ở Data/ThuongHai.cs; giao diện và auto chỉ gọi các lệnh này.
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

        /// <summary>Nhận một viên chưa giám định (lật bài, trùm): cấp theo ThuongHai.DROP_W, không khóa</summary>
        void PearlGain(string from)
        {
            int lv = ThuongHai.DropLv(LpRng); var id = ThuongHai.Unid(lv, false);
            C.Mats[id] += 1;
            Emit(new LootEvent { Kind = "item", Text = ItemLooks.Goods(id).Name, Q = ThuongHai.Look(id).Quality });
            Log(from + ": nhận " + ItemLooks.Goods(id).Name + ".", "good"); Rev++;
        }
        /// <summary>Qua một ải Tàng Kiếm: người chơi đủ điều kiện có ThuongHai.CARD_P xác suất lật ra một viên chưa giám định</summary>
        void PearlCard()
        {
            if (!ThuongHai.Open(C)) return;
            if (LpRng.Chance(ThuongHai.CARD_P)) PearlGain("Lật bài");
        }
        /// <summary>Hạ trùm từ cấp ThuongHai.BOSS_LV: người chơi đủ điều kiện có ThuongHai.BOSS_P xác suất nhận một viên chưa giám định</summary>
        void PearlBoss(Actor m)
        {
            if (m?.Def?.Boss != true || m.Lvl < ThuongHai.BOSS_LV || !ThuongHai.Open(C)) return;
            if (LpRng.Chance(ThuongHai.BOSS_P)) PearlGain(m.Name);
        }
    }
}
