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
            double cd = KmSkillCd(node); if (cd > 0) return $"Còn {Js.Num(Math.Ceiling(cd))} giây hồi chiêu.";
            double mp = Math.Floor(Player.St.MpMax * KinhMach.SK_MANA_P); if (Player.Mp < mp) return $"Cần {Js.Num(mp)} nội lực.";
            return null;
        }

        /// <summary>
        /// Dùng kỹ năng huyệt node: Cấp Tốc bật hay tắt; Thiểm Hiển dịch chuyển theo hướng đang nhìn tới ô đi được xa nhất trong tầm
        /// (KinhMach.THIEM_RANGE ô, không xuyên ô chặn); Phá Phủ bật 10 giây. Hai chiêu sau tốn 5% nội lực tối đa và vào hồi chiêu
        /// </summary>
        public bool KmSkillUse(int node)
        {
            if (KmSkillWhy(node) != null) return false;
            var c = C; var p = Player; int l = KmSkillLv(node); string name = KinhMach.SkillName(node);
            if (node == KinhMach.SK_CAP_TOC)
            {
                bool on = !KmCapTocOn;
                c.Mats[KinhMach.K_CAP_TOC] = on ? 1 : 0; c.Mats[KinhMach.K_CAP_TOC_N] = 0; capTocMove = 0;
                Log(on ? $"{name} bật: mỗi giây tốn {Js.Num(KinhMach.CAP_TOC_STAMINA)} thể lực, di chuyển mỗi {Js.Num(KinhMach.CAP_TOC_EVERY)} giây thêm tốc chạy." : $"{name} tắt.", "info");
                Refresh(); Rev++; return true;
            }
            p.Mp -= Math.Floor(p.St.MpMax * KinhMach.SK_MANA_P);
            c.Mats[KinhMach.CdKey(node)] = c.Clock + KinhMach.SkillCd(node, l);
            if (node == KinhMach.SK_THIEM_HIEN)
            {
                double dx = Math.Cos(p.Dir), dy = Math.Sin(p.Dir), ox = p.X, oy = p.Y, bx = p.X, by = p.Y;
                for (double d = 0.25; d <= KinhMach.THIEM_RANGE + 1e-9; d += 0.25)
                {
                    double x = p.X + dx * d, y = p.Y + dy * d; if (Blocked(x, y)) break;
                    bx = x; by = y;
                }
                Emit(new CastEvent { Skill = KinhMach.FX_THIEM_HIEN, X = ox, Y = oy });
                p.X = p.Px = bx; p.Y = p.Py = by; p.Path?.Clear(); if (p.State == "move") { p.State = "idle"; p.StateT = 0; }
                Emit(new FxEvent { Fx = Skills.SKILL[KinhMach.FX_THIEM_HIEN]?.Fx, X = bx, Y = by, Dir = p.Dir, R = 1, Color = Skills.SKILL[KinhMach.FX_THIEM_HIEN]?.Color, Skill = KinhMach.FX_THIEM_HIEN });
                Log($"{name}: dịch chuyển {Js.Num(Math.Round(Dist(ox, oy, bx, by), 1))} ô.", "info");
            }
            else if (node == KinhMach.SK_PHA_PHU)
            {
                c.Mats[KinhMach.K_PHA_PHU_END] = c.Clock + KinhMach.PHA_PHU_DUR;
                Emit(new CastEvent { Skill = KinhMach.FX_PHA_PHU, X = p.X, Y = p.Y });
                // Script chỉ cộng giới hạn sinh lực, không hồi máu: giữ sinh lực hiện tại (Refresh vốn nâng theo tỉ lệ khi trần tăng)
                double hp0 = p.Hp;
                Log($"{name}: {Js.Num(KinhMach.PHA_PHU_DUR)} giây sinh lực tối đa +{Js.Num(KinhMach.PHA_PHU_HP[l - 1])}, phòng nội và ngoại +{Js.Num(KinhMach.PHA_PHU_DEF[l - 1])}.", "good");
                Refresh(); p.Hp = Math.Min(hp0, p.St.HpMax);
            }
            Rev++; return true;
        }

        double capTocMove, kmRestoreAt = -1;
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
            if (c.Mats[KinhMach.K_REALM] > 0) KmRestoreTick();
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
