// Dòng chỉnh chiêu của đồ đang mặc (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.2): dòng thưởng bộ đang bật và dòng cố định của mẫu
// loại *_spec, state_skill_adjust (Data/SkillMods.cs giải) đổ vào bảng chỉnh chiêu của yếu quyết (JueMod). Người chơi dựng trong BuildJue,
// người chơi ảo (lôi đài, PK giang hồ, chiến trường) dựng trong PkNew, PkJue (Game.Pk.Kit.cs) rồi PkKit áp vào bộ chiêu, nên cùng một bộ đồ
// cho cùng tác dụng ở mọi người mặc (chủ dự án 28/12/2026: cơ chế chiêu như nhau). Chỉ chỉnh chiêu nhân vật đã học.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Cộng dòng chỉnh chiêu của đồ c đang mặc vào mods: dòng cố định của món còn hiệu lực, rồi dòng thưởng bộ đang bật (đếm ô như
        /// Chars.CalcStats, Jx2Attrs.SuitOn). Nhiều nguồn chỉnh cùng chiêu thì cộng dồn [Đ]
        /// </summary>
        static void GearModsTo(Dictionary<string, JueMod> mods, Char c)
        {
            if (c?.Equip == null || !Jx2Attrs.Loaded) return;
            Dictionary<SuitDef, int> cnt = null;
            foreach (var kv in c.Equip)
            {
                var it = kv.Value; if (it?.T == null || !Chars.IsActive(c, it)) continue;
                var t = Jx2Items.Get(it.T); if (t == null) continue;
                foreach (var f in Jx2Attrs.FixedOf(t)) GearRow(mods, c, f.Row, f.Lv);
                var d = Jx2Attrs.SuitOf(t); if (d == null) continue;
                if (cnt == null) cnt = new Dictionary<SuitDef, int>();
                cnt[d] = cnt.TryGetValue(d, out var n0) ? n0 + 1 : 1;
            }
            if (cnt == null) return;
            foreach (var kv in cnt)
            {
                int on = Jx2Attrs.SuitOn(kv.Key, kv.Value);
                for (int k = 0; k < on; k++) GearRow(mods, c, kv.Key.Lines[k].Row, kv.Key.Lines[k].Lv);
            }
        }

        /// <summary>Một dòng (cố định hay thưởng bộ): mỗi chỉnh chiêu có tác dụng, chiêu c đã học, vào JueMod của chiêu đó</summary>
        static void GearRow(Dictionary<string, JueMod> mods, Char c, AttrRow r, int lv)
        {
            if (!SkillMods.Is(r)) return;
            foreach (var sm in SkillMods.Of(r, lv))
            {
                if (!SkillMods.Live(sm) || !(c.Skills[sm.Skill] > 0)) continue;
                if (!mods.TryGetValue(sm.Skill, out var m)) mods[sm.Skill] = m = new JueMod();
                double v = sm.V;
                switch (sm.Kind)
                {
                    case SkillMods.DMG: m.CoefK *= 1 + v / 100.0; break;
                    case SkillMods.CD: m.CdSub += v / 18; break;
                    case SkillMods.CD_P: m.CdK *= Math.Max(0, 1 + v / 100.0); break;
                    case SkillMods.PERSIST: m.PersistK *= 1 + v / 100.0; break;
                    case SkillMods.DUR: m.DurAdd += v; break;
                    // Tốc thi triển +v%: thời gian ra chiêu chia 1 + v/100 như state_burst_enhance_rate_spec_1 của yếu quyết
                    case SkillMods.CAST: m.CastK /= 1 + v / 100.0; break;
                    case SkillMods.MP: m.MpK *= Math.Max(0, 1 - v / 100.0); break;
                    case SkillMods.QI: m.QiAdd += v; break;
                    case SkillMods.QI_P: m.QiK *= Math.Max(0, 1 + v / 100.0); break;
                    case SkillMods.COUNT: m.CountAdd += v; break;
                    case SkillMods.UP2: m.Up2Add += v / 100.0; break;
                    case SkillMods.UP3: m.Up3Add += v / 100.0; break;
                    case SkillMods.DOT: m.DotK *= 1 + v / 100.0; break;
                    case SkillMods.DEB_ATK: m.DebAtk += v / 100.0; break;
                    case SkillMods.DEB_DEF: m.DebPdefP += v / 100.0; break;
                    case SkillMods.DEB_DR: m.DebDr += v / 100.0; break;
                }
            }
        }

        /// <summary>Phần JueApply của dòng chỉnh chiêu trên đồ (s là bản sao của chiêu ở cấp đang học)</summary>
        static void GearApply(SkillDef s, JueMod m)
        {
            // Thời gian duy trì (state_persist_time_add_spec, 65535% là "duy trì lâu dài"): chiêu có vùng theo nhịp thì kéo dài số nhịp nhưng
            // không quá thời gian chờ của chiêu, để tung lại không chồng nhiều vùng (Tà Độc Công đã kéo dài bằng thời gian chờ) [Đ]; không
            // có vùng thì kéo dài tăng sức, không có tăng sức thì hiệu ứng xấu. Hiệu ứng xấu gắn theo từng nhịp của vùng không kéo dài
            if (m.PersistK != 1)
            {
                if (s.Ticks.HasValue)
                {
                    double ev = s.Every ?? 1, n = s.Ticks.Value, cap = Math.Max(n, ev > 0 && s.Cd > 0 ? Math.Floor(s.Cd / ev) : n);
                    s.Ticks = Math.Max(1, Math.Round(Math.Min(n * m.PersistK, cap)));
                }
                else if (s.Buff != null) { s.Buff = s.Buff.Clone(); s.Buff.Dur *= m.PersistK; }
                else if (s.Debuff != null) { s.Debuff = s.Debuff.Clone(); s.Debuff.Dur *= m.PersistK; }
            }
            // Giây cộng vào hiệu ứng (skill_effect_persist_time: choáng của Đạt Ma Võ Kinh 2 lên 5 giây, định thân Bất Động Minh Vương Chú 1 lên 3)
            if (m.DurAdd != 0)
            {
                if (s.Debuff != null) { s.Debuff = s.Debuff.Clone(); s.Debuff.Dur = Math.Max(0, s.Debuff.Dur + m.DurAdd); }
                else if (s.Buff != null) { s.Buff = s.Buff.Clone(); s.Buff.Dur = Math.Max(0, s.Buff.Dur + m.DurAdd); }
            }
            if (s.Qi.HasValue && (m.QiAdd != 0 || m.QiK != 1)) s.Qi = Math.Max(0, Math.Round((s.Qi.Value + m.QiAdd) * m.QiK));
            if (m.CountAdd != 0 && s.Count.HasValue) s.Count = Math.Max(1, s.Count.Value + m.CountAdd);
            // Xác suất chiêu phụ 1, 2 của JX2 là xác suất lên tầng 2, 3: cộng vào những cấp đã có tầng (cấp chưa mở tầng giữ 0) [Đ]
            if ((m.Up2Add > 0 || m.Up3Add > 0) && s.Ups != null)
            {
                var ups = (SkillUp[])s.Ups.Clone();
                for (int i = 0; i < ups.Length && i < 2; i++)
                {
                    double add = i == 0 ? m.Up2Add : m.Up3Add; if (!(add > 0) || ups[i]?.P == null) continue;
                    var u = ups[i].Clone(); u.P = new double[ups[i].P.Length];
                    for (int k = 0; k < u.P.Length; k++) u.P[k] = ups[i].P[k] > 0 ? Math.Min(1, ups[i].P[k] + add) : 0;
                    ups[i] = u;
                }
                s.Ups = ups;
            }
            // Độc sát, xuất huyết của hiệu ứng xấu (state_lost_life_per18, state_poison_damage phần trăm): nhân cả phần theo lực đánh, theo tiềm năng, điểm cố định
            if (m.DotK != 1 && s.Debuff != null)
            {
                s.Debuff = s.Debuff.Clone();
                if (s.Debuff.Dps.HasValue) s.Debuff.Dps *= m.DotK;
                if (s.Debuff.DpsFlat.HasValue) s.Debuff.DpsFlat *= m.DotK;
                if (s.DpsK != null) { var k = new JsMap<double>(); foreach (var kv in s.DpsK) k[kv.Key] = kv.Value * m.DotK; s.DpsK = k; }
            }
            // Hiệu ứng trạng thái thêm vào hiệu ứng xấu của chiêu: giảm công (Buff.AtkP âm như "Giảm sức chiến đấu"), giảm ngoại phòng
            // state_physical_parmor_per_dec_no_ignore (lớp "phòng thủ trang bị" như dòng đồ *_parmor_per_dec: Buff.PdefP âm là phần trăm điểm
            // ngoại phòng, không hạ hệ số dưới 0; docs/thiet-ke/co-che-lech-29-12.md mục 5; trước 29/12/2026 hạ tỷ lệ ngoại phòng Buff.PdefR),
            // nhận thêm sát thương (Buff.Dr âm)
            if ((m.DebAtk != 0 || m.DebPdefP != 0 || m.DebDr != 0) && s.Debuff != null)
            {
                s.Debuff = s.Debuff.Clone();
                if (m.DebAtk != 0) s.Debuff.AtkP = (s.Debuff.AtkP ?? 0) - m.DebAtk;
                if (m.DebPdefP != 0) s.Debuff.PdefP = (s.Debuff.PdefP ?? 0) - m.DebPdefP;
                if (m.DebDr != 0) s.Debuff.Dr = (s.Debuff.Dr ?? 0) - m.DebDr;
            }
        }

        /// <summary>
        /// Số liệu chiêu id của nhân vật c ở cấp đã học, chỉ áp dòng chỉnh chiêu của đồ c đang mặc (không có yếu quyết, châu): cùng đường với
        /// người chơi ảo (PkJue, PkKit); null khi c chưa học chiêu hay game không có chiêu
        /// </summary>
        public static SkillDef GearSkillAt(Char c, string id)
        {
            var s0 = id != null ? Skills.SKILL[id] : null; double lv = c?.Skills?[id] ?? 0; if (s0 == null || !(lv > 0)) return null;
            var mods = new Dictionary<string, JueMod>(); GearModsTo(mods, c);
            var sd = Skills.At(s0, lv);
            return mods.TryGetValue(id, out var m) ? JueApply(sd, m) : sd;
        }
    }
}
