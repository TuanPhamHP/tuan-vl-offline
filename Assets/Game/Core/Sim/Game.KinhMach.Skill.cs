// Kinh mạch vòng 3a (docs/thiet-ke/kinh-mach.md mục 5.1; research/kinh-mach/kinh-mach-bo-sung.md mục 1): bốn kỹ năng huyệt cuối mạch, cấp bằng
// tầng huyệt. Cấp Tốc (Bách Li) bật tắt, tốn thể lực, dồn tốc chạy khi di chuyển, cộng né tránh; Thiểm Hiển (Tinh Minh) dịch chuyển tới điểm
// trong tầm; Phá Phủ (Thiếu Xung) 10 giây sinh lực tối đa và phòng nội, ngoại; Nội Hỏa (Khí Xung) bị động. Trạng thái ở c.Mats, chỉ số cộng ở
// Chars.CalcStats (KinhMach.SkillLive). Không RNG; auto không dùng
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Cấp kỹ năng của huyệt cuối node (bằng tầng huyệt, 0 là chưa có)</summary>
        public int KmSkillLv(int node) => KmRealm < 1 ? 0 : KmLevel(node);
        /// <summary>Giây hồi chiêu còn lại của kỹ năng huyệt node</summary>
        public double KmSkillCd(int node) => C.Mats == null ? 0 : Math.Max(0, C.Mats[KinhMach.CdKey(node)] - C.Clock);
        public bool KmCapTocOn => C.Mats != null && C.Mats[KinhMach.K_CAP_TOC] > 0;

        /// <summary>Vì sao chưa dùng được kỹ năng huyệt node; null là được</summary>
        public string KmSkillWhy(int node)
        {
            int l = KmSkillLv(node); var nd = KinhMach.Node(node);
            if (nd == null || !KinhMach.IsSkillNode(node)) return "Huyệt này không có kỹ năng.";
            if (l < 1) return $"Cần đả thông {nd.Name} mới có kỹ năng này.";
            if (node == KinhMach.SK_NOI_HOA) return "Nội Hỏa là kỹ năng bị động, có tác dụng ngay khi huyệt đã thông.";
            if (Dead) return "Đang trọng thương.";
            if (node == KinhMach.SK_CAP_TOC)
            {
                if (KmCapTocOn) return null;
                if (Riding) return "Không dùng Cấp Tốc khi cưỡi ngựa.";
                if (StaminaNow <= 0) return "Hết thể lực.";
                return null;
            }
            if (node == KinhMach.SK_THIEM_HIEN && Riding) return "Không dùng Thiểm Hiển khi cưỡi ngựa.";
            double cd = KmSkillCd(node); if (cd > 0) return $"Còn {Js.Grp(Math.Ceiling(cd))} giây hồi chiêu.";
            double mp = Math.Floor(Player.St.MpMax * KinhMach.SK_MANA_P); if (Player.Mp < mp) return $"Cần {Js.Grp(mp)} nội lực.";
            return null;
        }

        /// <summary>
        /// Dùng kỹ năng huyệt node: Cấp Tốc bật hay tắt; Thiểm Hiển dịch chuyển về điểm (tx, ty) đã nhắm (không nhắm thì theo hướng đang nhìn) tới
        /// ô đi được xa nhất trong tầm (KinhMach.THIEM_RANGE ô, không xuyên ô chặn); Phá Phủ bật 10 giây. Hai chiêu sau tốn 5% nội lực tối đa và
        /// vào hồi chiêu
        /// </summary>
        public bool KmSkillUse(int node, double tx = double.NaN, double ty = double.NaN)
        {
            if (KmSkillWhy(node) != null) return false;
            var c = C; var p = Player; int l = KmSkillLv(node); string name = KinhMach.SkillName(node);
            if (node == KinhMach.SK_CAP_TOC)
            {
                bool on = !KmCapTocOn;
                c.Mats[KinhMach.K_CAP_TOC] = on ? 1 : 0; c.Mats[KinhMach.K_CAP_TOC_N] = 0; capTocMove = 0;
                Log(on ? $"{name} bật: mỗi giây tốn {Js.Grp(KinhMach.CAP_TOC_STAMINA)} thể lực, di chuyển mỗi {Js.Grp(KinhMach.CAP_TOC_EVERY)} giây thêm tốc chạy." : $"{name} tắt.", "info");
                Refresh(); Rev++; return true;
            }
            p.Mp -= Math.Floor(p.St.MpMax * KinhMach.SK_MANA_P);
            c.Mats[KinhMach.CdKey(node)] = c.Clock + KinhMach.SkillCd(node, l);
            // Hồi chiêu hiện trên ô thanh phím (Cds giảm theo nhịp như chiêu thường)
            Cds[KinhMach.SkillIdOf(node)] = KinhMach.SkillCd(node, l);
            if (node == KinhMach.SK_THIEM_HIEN)
            {
                double dx = Math.Cos(p.Dir), dy = Math.Sin(p.Dir), ox = p.X, oy = p.Y, bx = p.X, by = p.Y, reach = KinhMach.THIEM_RANGE;
                // Điểm đã nhắm (CastAt): đi về phía đó, không quá điểm và không quá tầm
                if (!double.IsNaN(tx) && !double.IsNaN(ty)) { double dd = Dist(ox, oy, tx, ty); if (dd > 0.05) { dx = (tx - ox) / dd; dy = (ty - oy) / dd; p.Dir = JsMath.Atan2(dy, dx); reach = Math.Min(reach, dd); } }
                for (double d = 0.25; d <= reach + 1e-9; d += 0.25)
                {
                    double x = p.X + dx * d, y = p.Y + dy * d; if (Blocked(x, y)) break;
                    bx = x; by = y;
                }
                Emit(new CastEvent { Skill = KinhMach.FX_THIEM_HIEN, X = ox, Y = oy });
                p.X = p.Px = bx; p.Y = p.Py = by; p.Path?.Clear(); if (p.State == "move") { p.State = "idle"; p.StateT = 0; }
                Emit(new FxEvent { Fx = Skills.SKILL[KinhMach.FX_THIEM_HIEN]?.Fx, X = bx, Y = by, Dir = p.Dir, R = 1, Color = Skills.SKILL[KinhMach.FX_THIEM_HIEN]?.Color, Skill = KinhMach.FX_THIEM_HIEN });
                Log($"{name}: dịch chuyển {Js.Grp(Math.Round(Dist(ox, oy, bx, by), 1))} ô.", "info");
            }
            else if (node == KinhMach.SK_PHA_PHU)
            {
                c.Mats[KinhMach.K_PHA_PHU_END] = c.Clock + KinhMach.PHA_PHU_DUR;
                Emit(new CastEvent { Skill = KinhMach.FX_PHA_PHU, X = p.X, Y = p.Y });
                // Script chỉ cộng giới hạn sinh lực, không hồi máu: giữ sinh lực hiện tại (Refresh vốn nâng theo tỉ lệ khi trần tăng)
                double hp0 = p.Hp;
                Log($"{name}: {Js.Grp(KinhMach.PHA_PHU_DUR)} giây sinh lực tối đa +{Js.Grp(KinhMach.PHA_PHU_HP[l - 1])}, phòng nội và ngoại +{Js.Grp(KinhMach.PHA_PHU_DEF[l - 1])}.", "good");
                Refresh(); p.Hp = Math.Min(hp0, p.St.HpMax);
            }
            Rev++; return true;
        }

        static readonly int[] KM_CD_NODES = { KinhMach.SK_THIEM_HIEN, KinhMach.SK_PHA_PHU };
        double capTocMove, kmRestoreAt = -1;

        /// <summary>
        /// Ghi cấp bốn kỹ năng huyệt vào c.Skills theo tầng huyệt (Refresh gọi, như chiêu mật tịch theo thành): bảng Võ công, thanh phím đọc cấp từ đó;
        /// huyệt về 0 (tẩy mạch) thì bỏ. Chưa có cảnh giới mà không có kỹ năng nào thì không đụng c.Skills
        /// </summary>
        void KmSyncSkills()
        {
            // Cả lúc Thử võ công (khác chiêu mật tịch): kết thúc thử thì nhân vật về bản chụp nên cấp ghi lúc thử không còn
            var c = C; if (c.Skills == null || c.Mats == null) return;
            foreach (var sd in KinhMach.SKILL_DEFS)
            {
                int l = KmSkillLv(KinhMach.SkillNodeOf(sd.Id));
                if (l > 0) c.Skills[sd.Id] = l; else if (c.Skills.Has(sd.Id)) c.Skills.Delete(sd.Id);
            }
        }
        /// <summary>Kỹ năng huyệt đang có (bảng Võ công, bảng xếp chiêu, cụm chiêu nối sau chiêu sư phụ dạy và chiêu mật tịch)</summary>
        public System.Collections.Generic.List<SkillDef> KmSkills
        {
            get
            {
                var r = new System.Collections.Generic.List<SkillDef>();
                foreach (var sd in KinhMach.SKILL_DEFS) if (KmSkillLv(KinhMach.SkillNodeOf(sd.Id)) > 0) r.Add(sd);
                return r;
            }
        }
        /// <summary>Mỗi RESTORE_EVERY giây (theo đồng hồ nhân vật): huyệt hồi độ bền cộng vào món đang mặc ở ô tương ứng, không quá độ bền tối đa</summary>
        void KmRestoreTick()
        {
            var c = C; double at = Math.Floor(c.Clock / KinhMach.RESTORE_EVERY);
            if (kmRestoreAt < 0) { kmRestoreAt = at; return; }
            if (at == kmRestoreAt) return;
            kmRestoreAt = at;
            foreach (var kv in KinhMach.RESTORE_SLOT)
            {
                double v = KinhMach.SumOf(c, kv.Key); if (!(v > 0)) continue;
                var it = c.Equip?[kv.Value]; if (it == null || !(it.DurMax > 0) || it.Dur >= it.DurMax) continue;
                bool broken = it.Dur <= 0; it.Dur = Math.Min(it.DurMax, it.Dur + v); if (broken) Refresh();
                Rev++;
            }
        }
        /// <summary>
        /// Mỗi nhịp (Game.Tick): Cấp Tốc đang bật thì trừ thể lực, hết thể lực hay lên ngựa thì tắt; đang di chuyển cứ CAP_TOC_EVERY giây thêm một
        /// nấc tốc chạy tới trần, đứng yên thì về 0. Phá Phủ hết giờ thì tính lại chỉ số. Không có kỹ năng nào đang chạy thì không làm gì
        /// </summary>
        void KmSkillTick(double dt)
        {
            var c = C; if (c.Mats == null) return;
            if (c.Mats[KinhMach.K_REALM] > 0)
            {
                KmRestoreTick();
                // Hồi chiêu lưu ở c.Mats qua lần nạp; Cds (không lưu) bắt kịp để ô thanh phím hiện đúng
                foreach (int kn in KM_CD_NODES) { double cd = KmSkillCd(kn); if (cd > 0.5 && Cds[KinhMach.SkillIdOf(kn)] < cd - 0.5) Cds[KinhMach.SkillIdOf(kn)] = cd; }
            }
            if (c.Mats[KinhMach.K_PHA_PHU_END] > 0 && c.Clock >= c.Mats[KinhMach.K_PHA_PHU_END]) { c.Mats[KinhMach.K_PHA_PHU_END] = 0; Refresh(); Rev++; }
            if (!KmCapTocOn) return;
            int l = KmSkillLv(KinhMach.SK_CAP_TOC);
            if (l < 1 || Riding || Dead) { c.Mats[KinhMach.K_CAP_TOC] = 0; c.Mats[KinhMach.K_CAP_TOC_N] = 0; Refresh(); Rev++; return; }
            SpendStamina(KinhMach.CAP_TOC_STAMINA * dt);
            if (StaminaNow <= 0) { c.Mats[KinhMach.K_CAP_TOC] = 0; c.Mats[KinhMach.K_CAP_TOC_N] = 0; Log(KinhMach.SkillName(KinhMach.SK_CAP_TOC) + " tắt: hết thể lực.", "info"); Refresh(); Rev++; return; }
            double n = c.Mats[KinhMach.K_CAP_TOC_N];
            if (Player.State == "move")
            {
                capTocMove += dt;
                if (capTocMove >= KinhMach.CAP_TOC_EVERY && n < KinhMach.CapTocMaxN(l)) { capTocMove = 0; c.Mats[KinhMach.K_CAP_TOC_N] = n + 1; Refresh(); }
            }
            else if (n > 0) { capTocMove = 0; c.Mats[KinhMach.K_CAP_TOC_N] = 0; Refresh(); }
        }
    }
}
