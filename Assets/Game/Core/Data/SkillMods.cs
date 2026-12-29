// Dòng đồ, dòng bộ loại chỉnh chiêu (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.2; chủ dự án chốt 29/12/2026: có tác dụng ở mọi bộ có
// loại dòng này, kể cả Hỏa Phụng trở lên, cả cho người chơi ảo). Hai dạng của server JX2:
//  - Dòng *_spec (state_attack_add_spec, state_persist_time_add_spec, state_skill_cast_interval_dec_spec_1..6, state_burst_enhance_rate_spec_1..5,
//    state_mana_cost_reduce_spec): trị bảng item_attribute chia 10 ra số gói, 16 bit cao là mã chiêu JX2, 16 bit thấp là trị, như ThuongHai.SkillLine.
//    Đơn vị theo tên hàm của engine SO2GameSvrD (KSpecialAttribute::SkillDamageAddPSpec, SkillPersistTimeAddPSpec có chữ P là phần trăm;
//    SkillCastIntervalDecSpec1..6 là khung, 18 khung một giây) và khớp lời dòng: 529 "tăng 10%" ra 10, 530 "giảm 5 giây" ra 90 khung, 532 "kéo
//    dài 20%" ra 20, 498 "duy trì lâu dài" ra 65535 (65535% thời gian). Các số _1, _2, _3 là ô trạng thái riêng để một dòng chỉnh được ba chiêu.
//  - Dòng state_skill_adjust: trị chia 10 là mã một hàng của settings/skill/skill_adjust.txt (SkillModsGen.cs): các chiêu, kiểu (0 hiệu ứng trạng
//    thái của chiêu, 1 thông số chiêu, 2 sát thương), thông số, trị cộng thẳng hay phần trăm. Trước đây tài liệu Thương Hải Châu ghi bảng này
//    nằm trong engine; thật ra nó là tệp bảng của server.
// Mỗi chỉnh chiêu quy về một loại (SkillMod.Kind) mà Game.JueMod có cơ chế; loại hay chiêu game chưa có thì Live false và thẻ đồ ghi
// "(chưa có tác dụng)". Chiêu con JX2 mà game gộp vào chiêu gốc thì chỉnh chiêu gốc (như JueSkill của yếu quyết).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một hàng của skill_adjust.txt: mã, chiêu JX2, kiểu (0 trạng thái, 1 thông số chiêu, 2 sát thương), thông số, trị cộng thẳng, phần trăm (NaN là trống)</summary>
    public sealed class AdjustRow
    {
        public readonly int Id, Type; public readonly int[] Skills; public readonly string Attr; public readonly double Val, Pct;
        public AdjustRow(int id, int[] skills, int type, string attr, double val, double pct) { Id = id; Skills = skills; Type = type; Attr = attr; Val = val; Pct = pct; }
    }

    /// <summary>Một chỉnh chiêu đã giải: chiêu game (null là game không có chiêu), loại (SkillMods.DMG…; null là loại game chưa có), trị, chữ loại gốc</summary>
    public struct SkillMod
    {
        public string Skill, Kind, Magic; public double V;
        public override string ToString() => Skill + " " + (Kind ?? "?" + Magic) + " " + V;
    }

    public static partial class SkillMods
    {
        /// <summary>
        /// Loại chỉnh chiêu: sát thương +V% (hệ số chiêu), hồi chiêu −V khung, hồi chiêu +V% (âm là rút ngắn), thời gian duy trì +V%, thời gian
        /// hiệu ứng +V giây, tốc thi triển +V%, nội lực −V%, tụ khí +V ô (âm là bớt), tụ khí +V%, số mũi +V, xác suất lên tầng 2, tầng 3 +V%,
        /// độc sát, xuất huyết của chiêu +V%, hiệu ứng xấu của chiêu thêm giảm công V%, giảm ngoại phòng V%, nhận thêm sát thương V%
        /// </summary>
        public const string DMG = "dmg", CD = "cd", CD_P = "cdP", PERSIST = "persist", DUR = "dur", CAST = "cast", MP = "mp", QI = "qi", QI_P = "qiP",
            COUNT = "count", UP2 = "up2", UP3 = "up3", DOT = "dot", DEB_ATK = "debAtk", DEB_DEF = "debDef", DEB_DR = "debDr";
        /// <summary>Trị 65535 của state_persist_time_add_spec: "duy trì lâu dài", "hiệu quả vĩnh viễn"</summary>
        public const int FOREVER = 65535;
        public const string ADJUST_MAGIC = "state_skill_adjust";

        /// <summary>Loại dòng *_spec game giải được (16 bit cao mã chiêu, 16 bit thấp trị)</summary>
        public static string SpecKind(string magic)
        {
            if (magic == null) return null;
            if (magic == "state_attack_add_spec") return DMG;
            if (magic == "state_persist_time_add_spec") return PERSIST;
            if (magic == "state_mana_cost_reduce_spec") return MP;
            if (magic.StartsWith("state_skill_cast_interval_dec_spec_", StringComparison.Ordinal)) return CD;
            if (magic.StartsWith("state_burst_enhance_rate_spec_", StringComparison.Ordinal)) return CAST;
            return null;
        }
        /// <summary>Loại hiệu ứng là dòng chỉnh chiêu (dòng *_spec game giải được hay state_skill_adjust)</summary>
        public static bool IsSkillMagic(string magic) => SpecKind(magic) != null || magic == ADJUST_MAGIC;

        /// <summary>Tách số gói của dòng *_spec: trị bảng chia 10, 16 bit cao là mã chiêu JX2, 16 bit thấp là trị</summary>
        public static void Unpack(double raw, out int skill, out int v)
        {
            long pk = (long)Math.Round(raw / Jx2Attrs.RAW_DIV); skill = (int)(pk >> 16); v = (int)(pk & 0xFFFF);
        }

        static Dictionary<int, AdjustRow> adjust;
        static Dictionary<int, int> parent;
        /// <summary>Hàng mã id của skill_adjust.txt; null nếu không có</summary>
        public static AdjustRow Adjust(int id)
        {
            if (adjust == null) { var m = new Dictionary<int, AdjustRow>(); foreach (var r in ADJUST) m[r.Id] = r; adjust = m; }
            return adjust.TryGetValue(id, out var x) ? x : null;
        }
        /// <summary>Chiêu game nhận chỉnh chiêu của mã JX2 jx: chiêu cùng mã, không có thì chiêu gốc (chiêu cha game gộp chiêu con vào); null khi game không có</summary>
        public static string Target(int jx)
        {
            string a = "jx" + jx; if (Skills.SKILL[a] != null) return a;
            if (parent == null) { var m = new Dictionary<int, int>(); foreach (var p in PARENT) m[p[0]] = p[1]; parent = m; }
            if (parent.TryGetValue(jx, out var pj)) { string b = "jx" + pj; if (Skills.SKILL[b] != null) return b; }
            return null;
        }

        static readonly Dictionary<(AttrRow, int), List<SkillMod>> cache = new Dictionary<(AttrRow, int), List<SkillMod>>();
        /// <summary>Bỏ bộ đệm (bảng dòng thuộc tính nạp lại)</summary>
        public static void Reset() => cache.Clear();

        /// <summary>
        /// Các chỉnh chiêu của dòng r ở cấp lv (cả chỉnh chiêu game chưa có cơ chế, để biết dòng có phải dòng chỉnh chiêu không); bản dùng chung,
        /// đừng sửa. Trong một dòng, mỗi cặp chiêu và loại chỉ tính một lần (hàng 12, 13 của skill_adjust cùng giảm ngoại công và nội công của Bá
        /// Vương Tạ Giáp, game gộp làm một giảm công; chiêu con và chiêu gốc cùng một dòng là một chiêu của game)
        /// </summary>
        public static List<SkillMod> Of(AttrRow r, int lv)
        {
            if (r == null) return NONE;
            if (cache.TryGetValue((r, lv), out var got)) return got;
            List<SkillMod> res = null; HashSet<string> seen = null;
            void Add(string skill, string kind, double v, string magic)
            {
                if (res == null) { res = new List<SkillMod>(); seen = new HashSet<string>(); }
                if (skill != null && kind != null && !seen.Add(skill + "|" + kind)) return;
                res.Add(new SkillMod { Skill = skill, Kind = kind, V = v, Magic = magic });
            }
            for (int i = 0; i < 3; i++)
            {
                string m = r.Magics[i]; if (m == null) continue;
                double raw = r.As[i] + (lv - 1) * r.Bs[i];
                string sk = SpecKind(m);
                if (sk != null) { Unpack(raw, out var jx, out var v); Add(Target(jx), sk, v, m); continue; }
                if (m != ADJUST_MAGIC) continue;
                var a = Adjust((int)Math.Round(raw / Jx2Attrs.RAW_DIV));
                if (a == null) { Add(null, null, 0, m); continue; }
                var done = new HashSet<string>();
                foreach (var jx in a.Skills)
                {
                    string t = Target(jx); if (t == null || !done.Add(t)) continue;
                    AdjKind(a, out var kind, out var v);
                    Add(t, kind, v, a.Attr);
                }
                if (done.Count == 0) Add(null, null, 0, a.Attr);
            }
            return cache[(r, lv)] = res ?? NONE;
        }
        static readonly List<SkillMod> NONE = new List<SkillMod>();

        /// <summary>Loại và trị của một hàng skill_adjust; thông số game chưa có cơ chế thì kind null</summary>
        static void AdjKind(AdjustRow a, out string kind, out double v)
        {
            bool hv = !double.IsNaN(a.Val) && a.Val != 0, hp = !double.IsNaN(a.Pct) && a.Pct != 0;
            kind = null; v = 0;
            switch (a.Attr)
            {
                // Sát thương chiêu +x% (kiểu 2), tấn công của vật triệu hồi +x% (hệ số chiêu gọi thú)
                case "damage_life": case "imme_summon_attack_add": if (hp) { kind = DMG; v = a.Pct; } break;
                // Giãn cách: trị là khung (âm là rút ngắn), phần trăm âm là rút ngắn
                case "skill_cast_interval": if (hv) { kind = CD; v = -a.Val; } else if (hp) { kind = CD_P; v = a.Pct; } break;
                // Thời gian hiệu ứng của chiêu: trị là giây ("Thời gian choáng của Đạt Ma Võ Kinh tăng lên 5 giây": gốc 2 giây, hàng 1 cộng 3)
                case "skill_effect_persist_time": if (hv) { kind = DUR; v = a.Val; } else if (hp) { kind = PERSIST; v = a.Pct; } break;
                case "cost_gas_point": if (hv) { kind = QI; v = a.Val; } else if (hp) { kind = QI_P; v = a.Pct; } break;
                case "cost_mana_point": if (hp) { kind = MP; v = -a.Pct; } break;
                case "skill_missle_num": if (hv) { kind = COUNT; v = a.Val; } break;
                // Xác suất chiêu phụ 1, 2 của JX2 là xác suất lên tầng 2, tầng 3 của game (SkillDef.Ups)
                case "skill_sub_skill1_probability": if (hv) { kind = UP2; v = a.Val; } break;
                case "skill_sub_skill2_probability": if (hv) { kind = UP3; v = a.Val; } break;
                // Hiệu ứng trạng thái của chiêu: thêm vào hiệu ứng xấu chiêu gắn lên mục tiêu
                case "state_p_attack_percent_dec": case "state_m_attack_percent_dec": if (hv) { kind = DEB_ATK; v = a.Val; } break;
                case "state_physical_parmor_per_dec_no_ignore": if (hv) { kind = DEB_DEF; v = a.Val; } break;
                case "state_add_damage_percent": if (hv) { kind = DEB_DR; v = a.Val; } break;
                case "state_lost_life_per18": case "state_poison_damage": if (hp) { kind = DOT; v = a.Pct; } break;
            }
        }

        /// <summary>Chỉnh chiêu này có cơ chế trong game: chiêu có, loại có, và chiêu có phần mà loại đó chỉnh (chiêu tâm pháp bị động không có hồi chiêu…)</summary>
        public static bool Live(SkillMod m)
        {
            if (m.Skill == null || m.Kind == null || m.V == 0) return false;
            var s = Skills.SKILL[m.Skill]; if (s == null) return false;
            bool act = s.Kind != "passive";
            switch (m.Kind)
            {
                case DMG: return s.Coef > 0 || (s.Hi?.Coef ?? 0) > 0;
                case CD: case CD_P: return act && s.Cd > 0;
                case PERSIST: return act && (s.Ticks.HasValue || s.Buff != null || s.Debuff != null);
                case DUR: return act && (s.Debuff != null || s.Buff != null);
                case CAST: return act && s.Cast > 0;
                case MP: return act && (s.Mp > 0 || (s.Hi?.Mp ?? 0) > 0 || (s.MpP ?? 0) > 0);
                case QI: case QI_P: return (s.Qi ?? 0) > 0;
                case COUNT: return (s.Count ?? 0) > 0;
                case UP2: return s.Ups != null && s.Ups.Length >= 1;
                case UP3: return s.Ups != null && s.Ups.Length >= 2;
                case DOT: return s.Debuff != null && ((s.Debuff.Dps ?? 0) > 0 || (s.Debuff.DpsFlat ?? 0) > 0);
                case DEB_ATK: case DEB_DEF: case DEB_DR: return act && s.Debuff != null;
            }
            return false;
        }

        /// <summary>Dòng r là dòng chỉnh chiêu (có ít nhất một hiệu ứng loại chỉnh chiêu)</summary>
        public static bool Is(AttrRow r) { if (r == null) return false; foreach (var m in r.Magics) if (IsSkillMagic(m)) return true; return false; }
        /// <summary>Dòng r cấp lv có ít nhất một chỉnh chiêu có tác dụng trong game (thẻ đồ bỏ chữ "chưa có tác dụng")</summary>
        public static bool RowLive(AttrRow r, int lv)
        {
            if (!Is(r)) return false;
            foreach (var m in Of(r, lv)) if (Live(m)) return true;
            return false;
        }
    }
}
