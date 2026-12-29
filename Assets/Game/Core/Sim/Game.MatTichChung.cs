// Cơ chế chiêu mật tịch chung route 0 (docs/thiet-ke/mat-tich-day-du.md mục 3.3, 7; vòng M4, 27/12/2026). Số từng thành ở
// Tools/Jx2Gen/ovr_chung.py theo script server 秘籍武功/*.lua:
// - Bổ Kim Thuật, Bổ Thạch Thuật: ngồi vận công 20 phút, mỗi Buff.RepairT giây hồi 1 độ bền, tốn 1 Tinh Thiết (Char.Iron); đi, đánh, bị
//   đánh là dừng (Buff.MoveDel, AtkDel, HurtDel); hết Tinh Thiết hay đồ đã đầy độ bền thì dừng. Không chạy khi Thử võ công.
// - Thiên Hà Thần Công: hiệu ứng xấu người khác gây lên người mang ngắn đi (Buff.InCut); Tử Hà Thần Công: hiệu ứng xấu người mang gây và
//   tăng sức người mang tự tung dài thêm (Buff.OutExt); cả hai từ thành 6 đổi trị số tăng sức tự tung (Buff.AssistK).
// - Triêm Y Thập Bát Điệt, Tứ Linh: bị đánh trúng thì xác suất đẩy lùi kẻ đánh (Buff.KnockHurt); Tứ Linh Chiến Ý, Vô Song thêm điểm né
//   (Buff.DodgePt, Game.Hit).
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Hiệu ứng xấu b người khác gây lên a: Tử Hà của người gây (chỉ người chơi mang được mật tịch) làm dài thêm OutExt, Thiên Hà của a làm
        /// ngắn đi InCut (trần 95%). Chỉ đổi thời gian còn lại (T), như phần kéo dài hỗ trợ của ThuongHai.BuffTimeK
        /// </summary>
        void DebuffTimeK(Actor a, Buff b)
        {
            if (!(b.T is double t) || double.IsInfinity(t)) return;
            double k = 1; var p = Player;
            if (p != a && b.Src == p.Id && p.Buffs.Count > 0) k *= 1 + BuffSum(p, null, 0);
            if (a.Buffs.Count > 0) { double cut = BuffSum(a, null, 1); if (cut > 0) k *= 1 - Math.Min(0.95, cut); }
            if (k != 1) b.T = t * k;
        }

        /// <summary>
        /// Tổng một trường của các tăng sức a đang mang, bỏ tăng sức Id skip: f 0 là OutExt, 1 là InCut, 2 là AssistK, 3 là DodgePt
        /// </summary>
        static double BuffSum(Actor a, string skip, int f)
        {
            double s = 0; var bs = a.Buffs;
            for (int i = 0; i < bs.Count; i++)
            {
                var b = bs[i]; if (skip != null && b.Id == skip) continue;
                s += (f == 0 ? b.OutExt : f == 1 ? b.InCut : f == 2 ? b.AssistK : b.DodgePt) ?? 0;
            }
            return s;
        }
        /// <summary>Điểm né tạm thời của a (Buff.DodgePt), cộng vào Stats.DodgeR khi quái đánh</summary>
        static double DodgePts(Actor a) => a.Buffs.Count > 0 ? BuffSum(a, null, 3) : 0;

        /// <summary>
        /// Tăng sức nb người chơi p tự tung: Tử Hà kéo dài thời gian còn lại thêm OutExt; Thiên Hà, Tử Hà từ thành 6 nhân các trị số có lợi
        /// của nb với 1 + AssistK (âm là yếu đi). Không tính chính tăng sức đang tung lại (cùng Id)
        /// </summary>
        void SelfBuffK(Actor p, Buff nb)
        {
            if (p.Buffs.Count == 0) return;
            double ext = BuffSum(p, nb.Id, 0), ak = BuffSum(p, nb.Id, 2);
            if (ext > 0 && nb.T is double t && !double.IsInfinity(t)) nb.T = t * (1 + ext);
            if (ak == 0) return;
            double k = Math.Max(0, 1 + ak);
            double? M(double? v) => v > 0 ? v.Value * k : v;
            nb.AtkP = M(nb.AtkP); nb.DefP = M(nb.DefP); nb.Dr = M(nb.Dr); nb.Haste = M(nb.Haste); nb.Burst = M(nb.Burst); nb.Crit = M(nb.Crit);
            nb.Dodge = M(nb.Dodge); nb.Speed = M(nb.Speed); nb.Pdef = M(nb.Pdef); nb.Mdef = M(nb.Mdef); nb.Dmg = M(nb.Dmg); nb.MdefP = M(nb.MdefP);
            nb.PdefR = M(nb.PdefR); nb.MdefR = M(nb.MdefR); nb.Acc = M(nb.Acc); nb.AccP = M(nb.AccP); nb.Shield = M(nb.Shield); nb.PShield = M(nb.PShield);
            nb.MShield = M(nb.MShield); nb.Thorns = M(nb.Thorns); nb.Pen = M(nb.Pen); nb.PtPen = M(nb.PtPen); nb.PdefP = M(nb.PdefP); nb.HalfDmg = M(nb.HalfDmg); nb.HpRegenP = M(nb.HpRegenP);
            nb.MpRegenP = M(nb.MpRegenP); nb.DodgePt = M(nb.DodgePt);
        }

        /// <summary>
        /// dst bị src đánh trúng (đòn đã qua bước trượt, sát thương d): ngồi vận công tan (Buff.HurtDel); mất máu thì mỗi tăng sức có KnockHurt
        /// gieo ccRng (như xác suất đánh lui của chiêu, SkillDef.PushP), trúng thì đẩy src lùi Skills.KNOCK_HURT ô ra xa dst. Boss không bị đẩy
        /// như các đòn đánh lui khác. Chỉ gieo khi có tăng sức đó, nên người không mang sách không lệch chuỗi ngẫu nhiên
        /// </summary>
        void HurtBuffs(Actor src, Actor dst, double d)
        {
            var bs = dst.Buffs; bool del = false;
            for (int i = 0; i < bs.Count; i++) if (bs[i].HurtDel == true) { del = true; break; }
            if (del)
            {
                dst.Buffs = bs.FindAll(b => b.HurtDel != true); bs = dst.Buffs;
                if (dst == Player) { Log("Bị đánh trúng, ngưng vận công.", "info"); Rev++; }
            }
            if (!(d > 0) || src.Hp <= 0 || src.Def?.Boss == true) return;
            for (int i = 0; i < bs.Count; i++)
            {
                var b = bs[i]; if (!(b.KnockHurt > 0)) continue;
                if (ccRng.Chance(Math.Min(1, b.KnockHurt.Value))) { Knock(src, src.X - dst.X, src.Y - dst.Y, Skills.KNOCK_HURT); return; }
            }
        }

        /// <summary>
        /// Mỗi nhịp khi người chơi đang ngồi vận công Bổ Kim, Bổ Thạch (tăng sức có RepairT): tích giây, đủ RepairT giây thì hồi 1 độ bền và
        /// trừ 1 Tinh Thiết. Hết Tinh Thiết, không có món cần hồi thì đứng dậy (bỏ tăng sức) và ghi nhật ký. Thử võ công thì không hồi gì
        /// </summary>
        void TickRepair(double dt)
        {
            var p = Player; Buff rb = null;
            for (int i = 0; i < p.Buffs.Count; i++) if (p.Buffs[i].RepairT > 0) { rb = p.Buffs[i]; break; }
            if (rb == null || Testing != null) return;
            // nhịp đầu sau khi ngồi: chưa có món cần hồi hay hết Tinh Thiết thì đứng dậy ngay, không chờ hết chu kỳ đầu
            string why = rb.RepairAcc == null ? RepairWhy(rb.RepairSlot) : null;
            rb.RepairAcc = (rb.RepairAcc ?? 0) + dt;
            while (why == null && rb.RepairAcc >= rb.RepairT.Value) { rb.RepairAcc -= rb.RepairT.Value; why = RepairOne(rb.RepairSlot); }
            if (why != null) { p.Buffs = p.Buffs.FindAll(b => b != rb); Log("Ngưng " + rb.Name + ": " + why, "info"); Rev++; }
        }
        /// <summary>Vì sao chưa hồi được độ bền cho slot; null là hồi được</summary>
        string RepairWhy(string slot)
        {
            if (RepairTarget(slot) == null) return slot == "weapon" ? "vũ khí đã đầy độ bền." : "y phục đã đầy độ bền.";
            return C.Iron < 1 ? "hết Tinh Thiết." : null;
        }

        /// <summary>Món Bổ Kim (slot "weapon") hay Bổ Thạch ("armor") sẽ hồi: vũ khí đang cầm, hoặc món y phục có tỉ lệ độ bền thấp nhất; null là không có món cần hồi</summary>
        public Item RepairTarget(string slot)
        {
            if (slot == "weapon") { var w = C.Equip["weapon"]; return w != null && w.DurMax > 0 && w.Dur < w.DurMax ? w : null; }
            Item best = null; double bv = 2;
            foreach (var s in Skills.CLOTH_SLOTS)
            {
                var it = C.Equip[s]; if (it == null || !(it.DurMax > 0) || it.Dur >= it.DurMax) continue;
                double r = it.Dur / it.DurMax; if (r < bv) { best = it; bv = r; }
            }
            return best;
        }

        /// <summary>Hồi 1 độ bền cho món của slot, tốn 1 Tinh Thiết; trả lý do dừng (null là đã hồi)</summary>
        string RepairOne(string slot)
        {
            string why = RepairWhy(slot); if (why != null) return why;
            var it = RepairTarget(slot); C.Iron -= 1; bool broken = it.Dur <= 0; it.Dur = Math.Min(it.DurMax, it.Dur + 1);
            // Món hỏng có lại độ bền thì có lại tác dụng
            if (broken) Refresh();
            Rev++; return null;
        }
    }
}
