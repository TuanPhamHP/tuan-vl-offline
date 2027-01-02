// Hiệu ứng yếu quyết áp vào chiêu (đợt MT2, Data/Jx2Books.cs; trang duyệt "Duyệt Mật Tịch JX2", mục yq-hieu-luc, yq-hieu-ung).
// Hiệu lực = trunc(số gốc × (dòng hỗ trợ của cuốn đang mang + Stats.BookAdd) / 100) theo cờ của từng số (hàm 8682da của server).
// Mỗi hiệu ứng thuộc một trong bốn nhóm: sửa số liệu chiêu (hồi chiêu, tốc ra đòn, phạm vi, tầm, thời gian, nội lực, hệ số, xác suất
// hiệu ứng phụ), hiệu ứng lên mục tiêu khi chiêu đánh trúng (kích theo xác suất như dòng đồ 7c), hiệu ứng lên bản thân khi ra chiêu
// hoặc khi bị đánh, và chỉ số thường trực khi mang sách. Loại chưa có cơ chế trong lõi thì JueLive trả false, giao diện hiện mờ.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số liệu chiêu đã chỉnh theo yếu quyết đang khảm (dựng lại trong Refresh)</summary>
        internal sealed class JueMod
        {
            public double CdSub, CastK = 1, RadiusAdd, RangeK = 1, DurK = 1, MpK = 1, ChanceAdd, CoefK = 1, CoefAdd;
            /// <summary>Đòn đánh trúng cả vòng tròn quanh người tung bán kính SelfR ô (lk_self_circle: Vô ảnh quyết); 0 là không</summary>
            public double SelfR;
            /// <summary>K nhân thêm của nhịp tính từ cuối (Jx2Books.SUB_BEAT: tăng công cước con của Vô ảnh quyết); null là không</summary>
            public Dictionary<int, double> BeatK;
            /// <summary>Giây cộng vào cửa sổ nối chiêu sau chiêu này (SkillDef.Link; state_cast_effect_time_add: Vi Đà quyết)</summary>
            public double LinkAdd;
            /// <summary>
            /// Phần riêng của dòng chỉnh chiêu trên đồ (Data/SkillMods.cs, Game.GearMods.cs): hồi chiêu nhân, thời gian duy trì nhân (vùng theo nhịp,
            /// không có thì tăng sức, không có thì hiệu ứng xấu), giây cộng vào hiệu ứng (hiệu ứng xấu, không có thì tăng sức), ô tụ khí cộng rồi
            /// nhân, số mũi cộng, xác suất lên tầng 2, tầng 3 cộng (phần), độc sát của hiệu ứng xấu nhân, hiệu ứng xấu thêm giảm công, giảm phần
            /// trăm điểm ngoại phòng (state_physical_parmor_per_dec_no_ignore, lớp "phòng thủ trang bị" như dòng đồ; trước 29/12/2026 giảm tỷ lệ
            /// ngoại phòng), nhận thêm sát thương (phần)
            /// </summary>
            public double CdK = 1, PersistK = 1, DurAdd, QiAdd, QiK = 1, CountAdd, Up2Add, Up3Add, DotK = 1, DebAtk, DebPdefP, DebDr;
            /// <summary>
            /// Yếu quyết bỏ qua có đối tượng là mục tiêu của chiêu (state_ignore_defence, state_ignore_dodge; Target 1, WhenEffect 1, Time −1;
            /// docs/thiet-ke/co-che-lech-29-12.md mục 4.3): chiêu tăng sức cộng vào tăng sức của chiêu (Buff.Pen, Buff.IgnDodge), chiêu đánh cộng
            /// vào các đòn của chiêu (SkillDef.Pen, SkillDef.IgnDodge), tâm pháp bị động thành chỉ số thường trực (StPen, StIgnDodge đã cộng vào
            /// Stats, ở đây chỉ để JueNote ghi)
            /// </summary>
            public double BuffPen, BuffIgnDodge, Pen, IgnDodge, StPen, StIgnDodge;
            /// <summary>
            /// Hiệu ứng thời gian −1 (theo trạng thái của chiêu) lên người nhận tăng sức tự thân, kích chắc chắn (JueIntoBuff; Khất Thảo quyết,
            /// Thông Tý quyết, Yêu quyết Ngũ Linh Quy Nguyên): cộng vào tăng sức của chiêu, lâu đúng bằng tăng sức (Buff.AtkP, PdefR, MdefR)
            /// </summary>
            public double BuffAtkP, BuffPdefR, BuffMdefR;
        }
        /// <summary>
        /// Một hiệu ứng kích theo xác suất của yếu quyết: chiêu nào (null là mọi đòn), lúc nào ("hit" đánh trúng, "cast" ra chiêu, "hurt" bị đánh).
        /// Follow: Rate −1, không gieo, kích khi trong cùng lần xét đã có hiệu ứng trước nó kích (hàm 868b00 của server) [E]. Need: chỉ kích khi
        /// người mang đang có tăng sức của chiêu này (Id buff là id chiêu; engine 60ea8a hỏi chiêu có trạng thái trên người). Bind: Time −1,
        /// thời gian lấy theo trạng thái của chiêu Skill (JueBind, sau khi dựng xong phần sửa chiêu)
        /// </summary>
        internal sealed class JueProc { public string Skill, On, Need; public ProcLine P; public double Qi; public bool Follow, Bind; }

        readonly Dictionary<string, JueMod> jueMods = new Dictionary<string, JueMod>();
        readonly List<JueProc> jueProcs = new List<JueProc>();
        /// <summary>Xác suất tên xuyên thấu của mọi đòn bắn (Cung Pháp quyết của Dương Gia Cung Kỵ, state_pierce_attack)</summary>
        double juePierce;
        /// <summary>Tốc lên ngựa cộng thêm từ yếu quyết (322 Ngự-Dương Gia Ngự Mã Thuật, state_mounting_speed_add 200 nhân dòng hỗ trợ; Game.MountSpeedAdd)</summary>
        double jueMount;
        /// <summary>Tốc lên ngựa cộng thêm từ yếu quyết đang khảm (docs/thiet-ke/thu-cuoi.md mục 12.3)</summary>
        public double JueMountSpeed => jueMount;

        /// <summary>
        /// Quy đổi điểm sát thương JX2 sang phần công lực của game (ước lượng: nhân vật JX2 cấp 60 đánh khoảng 3.000–6.000 mỗi đòn): "Hỗ trợ
        /// công kích 500" thành +500 / DMG_REF hệ số. Độc sát điểm mỗi giây chia DOT_REF thành phần công mỗi giây. Điểm phòng thủ chia DEF_REF
        /// thành phần phòng thủ. Đẩy lùi theo đơn vị DamageRange (16 điểm bản đồ) như bộ sinh chiêu (Tools/Jx2Gen/jx2skill.py)
        /// </summary>
        public const double DMG_REF = 4000, DOT_REF = 1000, DEF_REF = 1000, CELL_JX = 16.0 / 60;
        /// <summary>
        /// Phạm vi sát thương thêm của yếu quyết (state_missle_damage_range_add, mô tả JX2 "phạm vi hiệu quả của cầm tăng 13 ô") quy ra bán kính
        /// theo ô của game. Ô trong mô tả là ô của engine: một đơn vị tọa độ thế giới, 32 điểm bản đồ (script server ra lệnh NpcCommand(x*32,
        /// y*32), đặt chỗ SetPos(x/32, y/32); ~/personal/jx2-skill-timeline/README.md mục 2) [S]. Phạm vi là cạnh vùng vuông quanh đạn như
        /// engine Kingsoft đếm ô quanh đạn [Đ], nên thêm v ô vào cạnh là bán kính thêm v × 32 / 2 điểm; ô của game 60 điểm. Khúc đàn có yếu quyết
        /// 13 ô ở dòng hỗ trợ 100 thành cạnh 23 + 13 = 36 ô, 1.152 điểm, gần bằng bề ngang màn 1.280 điểm ảnh của JX2 (1 điểm ngang ≈ 1 điểm ảnh),
        /// khớp lời người chơi "khúc rộng hơn một màn hình"; bản trước (26/12/2026) chia thêm 2 theo đơn vị 16 điểm của bộ sinh chiêu thành 1,7 ô
        /// </summary>
        public const double RANGE_JX = 32.0 / 2 / 60;

        /// <summary>Dòng hỗ trợ của cuốn đang mang cho Type 1..4, đã cộng Stats.BookAdd (dòng đồ "Hỗ trợ mật tịch"); không mang sách thì −1</summary>
        public double JueS(int type)
        {
            var b = BookWorn; if (b == null || type < 1 || type > 4) return -1;
            return b.S[type - 1] + (Player?.St?.BookAdd ?? 0);
        }

        static long Sc(long v, double s) => (long)Math.Truncate(v * s / 100);
        /// <summary>Trị số đã nhân: cờ 0 nhân, 1 cố định, 2 phần 16 bit thấp nhân (16 bit cao là tham số giữ nguyên)</summary>
        static long JueV(JueFx e, double s) => e.VFix == 1 ? e.Value : e.VFix == 2 ? (e.Value & ~0xFFFFL) | Sc(e.Value & 0xFFFF, s) : Sc(e.Value, s);
        /// <summary>Phần 16 bit thấp của trị số đã nhân (số gói)</summary>
        static long JueLow(JueFx e, double s) => e.VFix == 2 ? Sc(e.Value & 0xFFFF, s) : JueV(e, s);
        /// <summary>
        /// Tỉ lệ kích (0..1): trống coi là 100; nhân khi cờ 0 và khác −1. Rate −1 trả 0: hiệu ứng đó không tự gieo mà đi theo hiệu ứng đã kích
        /// trước nó trong cùng lần xét (JueProc.Follow; hàm 868b00 của server: Rate −1 qua khi cờ "đã có hiệu ứng kích" bật, không thì gieo
        /// rand(100) &lt; −1 nên không bao giờ qua) [E]
        /// </summary>
        static double JueRate(JueFx e, double s) { long r = e.Rate ?? 100; if (e.RFix == 0 && r != -1) r = Sc(r, s); return Math.Max(0, Math.Min(100, r)) / 100.0; }
        /// <summary>
        /// Thời gian (giây): khung chia 18, chỉ nhân khi cờ 0 và dương; số âm trả def. −1 là theo trạng thái của chiêu: hàm 868b00 của server
        /// gắn trạng thái của yếu quyết vào chiêu trên người nhận (bảng npc+0xBE8, hàm 60eaf8) với thời gian 0xFFFFFF khung, và gỡ nó khi trạng thái
        /// của chiêu hết (hàm 60eb36, gọi từ các hàm gỡ trạng thái) [E]; game lấy thời gian đó ở JueBind hay gộp vào tăng sức (JueIntoBuff).
        /// −2 là "khi điều kiện còn" (engine đặt thời gian −1, không gắn chiêu), −3 vĩnh viễn
        /// </summary>
        static double JueSec(JueFx e, double s, double def) { long t = e.TFix == 0 && e.Time > 0 ? Sc(e.Time, s) : e.Time; return t > 0 ? t / 18.0 : def; }

        /// <summary>Chiêu game nhận hiệu ứng: chiêu cùng id, không có thì chiêu gốc (chiêu cha mà game gộp chiêu con vào); null khi game không có</summary>
        static string JueSkill(JueFx e)
        {
            string a = "jx" + e.Skill; if (Skills.SKILL[a] != null) return a;
            string b = e.Src > 0 ? "jx" + e.Src : null; return b != null && Skills.SKILL[b] != null ? b : null;
        }

        static readonly HashSet<string> MODS = new HashSet<string>
        {
            "state_cast_interval_reduce", "state_burst_enhance_rate", "state_burst_enhance_rate2", "state_burst_enhance_rate_spec_1",
            "state_missle_damage_range_add", "state_skill_use_range_add", "state_skill_persist_time_add", "state_skill_persist_time_dec",
            "state_mana_cost_reduce", "state_sub1_rate_add", "state_sub2_rate_add", "imme_damage_life", "state_attack_npc_add_spec",
            "state_deep_sleep", "state_gas_limit_add", "lk_self_circle", "state_cast_effect_time_add",
        };
        /// <summary>
        /// Hiệu ứng lên mục tiêu khi đánh trúng: loại thuộc tính → kiểu hiệu ứng của ApplyProc. Giảm phòng tách ngoại, nội như dòng đồ
        /// (Jx2Attrs.PROC, chủ dự án chốt 29/12/2026): *_parmor_per_dec giảm phần trăm điểm phòng đúng loại, *_def_point_dec,
        /// neili_defence_point_dec giảm điểm phòng đúng loại (trước: ngoại giảm phần trăm cả hai loại phòng, điểm quy ra phần trăm theo DEF_REF)
        /// </summary>
        static readonly Dictionary<string, string> HITS = new Dictionary<string, string>
        {
            ["state_physical_parmor_per_dec"] = "pdefdown", ["state_magic_parmor_per_dec"] = "mdefdown", ["state_physical_def_point_dec"] = "pdefptdown",
            ["state_neili_defence_point_dec"] = "mdefptdown", ["state_fetter"] = "root", ["state_slow"] = "slow", ["state_vertigo"] = "stun",
            ["state_confusion"] = "stun", ["state_sleep"] = "stun", ["state_lock"] = "stun", ["state_burst_dec_rate"] = "atkslow",
            ["state_attack_speed_dec"] = "atkslow", ["state_skill_cast_interval_add"] = "atkslow", ["state_poison_damage"] = "poison",
            ["state_gu_poison_damage"] = "poison", ["state_p_attack_percent_dec"] = "atkdown", ["state_m_attack_percent_dec"] = "atkdown",
            ["imme_knockback"] = "push", ["state_vertigo_attack"] = "stun",
            // Giảm thuộc tính của địch (quái không có tiềm năng): sức mạnh, nội công thành giảm công; gân cốt, thân pháp thành giảm phòng
            ["state_strength_dec"] = "atkdown", ["state_energy_dec"] = "atkdown", ["state_vitality_dec"] = "defdown", ["state_dexterity_dec"] = "defdown",
            ["state_dec_allability"] = "atkdown",
        };
        /// <summary>
        /// Hiệu ứng lên bản thân (ra chiêu, bị đánh): loại thuộc tính → trường của Buff. Tăng phòng ngự state_*_parmor_poi_add là tỷ lệ phòng
        /// đúng loại (Buff.PdefR, MdefR; engine DecPhysicalParmorPoint, chuỗi client "Phòng ngự ngoại công ±%d%%"), trước 29/12/2026 là phần
        /// trăm điểm phòng (Buff.DefP cả hai loại, Buff.MdefP)
        /// </summary>
        static readonly HashSet<string> SELF = new HashSet<string>
        {
            "state_p_attack_percent_add", "state_m_attack_percent_add", "state_physical_parmor_poi_add", "state_magic_parmor_poi_add",
            "state_move_speed_percent_add", "state_receive_half_damage", "state_ignore_defence", "state_ignore_dodge", "state_attack_speed_add",
            "imme_agggas_point",
        };
        /// <summary>Chỉ số thường trực khi mang sách (lúc kích 8, bản thân)</summary>
        static readonly HashSet<string> PASSIVE = new HashSet<string>
        {
            "state_accuracy_percent_adjust", "state_life_max_percent_add", "state_receive_half_damage", "state_pierce_attack",
            "state_fetter_immune", "state_vertigo_immune", "state_confusion_immune", "state_sleep_immune", "state_knockdown_immune",
            "state_knockback_immune", "state_immune", "state_p_attack_percent_add", "state_m_attack_percent_add",
            "state_mounting_speed_add", "state_physical_parmor_poi_add", "state_magic_parmor_poi_add",
        };
        /// <summary>Hiệu ứng bỏ qua (phòng ngự, né tránh) có đối tượng là mục tiêu của chiêu: Tâm Nhãn, Huệ Nhãn, Thu Minh quyết, Bá Hoàng Đoạn</summary>
        static bool JueIgn(JueFx e) => e.Target != "bản thân" && (e.Magic == "state_ignore_defence" || e.Magic == "state_ignore_dodge");

        /// <summary>Loại thuộc tính gộp được vào tăng sức của chiêu (JueIntoBuff)</summary>
        static readonly HashSet<string> INTO_BUFF = new HashSet<string>
        {
            "state_p_attack_percent_add", "state_m_attack_percent_add", "state_physical_parmor_poi_add", "state_magic_parmor_poi_add",
        };
        /// <summary>
        /// Hiệu ứng thời gian −1 (theo trạng thái của chiêu), lúc kích 1 (buff áp lên), gắn vào chiêu tăng sức tự thân (bản thân, hay mục tiêu
        /// của chiêu tăng sức là chính người thi triển): trạng thái của yếu quyết sống đúng bằng tăng sức nên gộp vào tăng sức của chiêu
        /// </summary>
        static bool JueBuffable(JueFx e)
        {
            if (e.Time != -1 || e.When != 1 || e.Target == "vật triệu hồi" || !INTO_BUFF.Contains(e.Magic)) return false;
            var id = JueSkill(e); var sk = id != null ? Skills.SKILL[id] : null; return sk?.Kind == "buff" && sk.Buff != null;
        }
        /// <summary>
        /// Gộp hiệu ứng JueBuffable (trị v đã nhân dòng hỗ trợ, phần trăm) vào tăng sức của chiêu qua m: Khất Thảo quyết (tỷ lệ phòng ngoại, nội
        /// vào tăng sức Khất Thiên Thảo Địa 300 giây; trước 29/12/2026 là buff riêng 5 giây), Thông Tý quyết (tăng công vào tăng sức Thông Tý Quyền;
        /// trước không có tác dụng), Yêu quyết Ngũ Linh Quy Nguyên (trước hiện mờ). Chỉ gọi khi tỉ lệ kích đủ 100%. Dùng chung cho người chơi
        /// (BuildJue) và người chơi ảo (PkJue)
        /// </summary>
        static void JueIntoBuff(JueFx e, double v, JueMod m)
        {
            double p = v / 100.0;
            if (e.Magic == "state_physical_parmor_poi_add") m.BuffPdefR += p;
            else if (e.Magic == "state_magic_parmor_poi_add") m.BuffMdefR += p;
            else m.BuffAtkP += p;
        }

        /// <summary>Hiệu ứng này có cơ chế trong lõi không (giao diện hiện mờ hiệu ứng chưa có tác dụng)</summary>
        public static bool JueLive(JueFx e)
        {
            if (JueSkill(e) == null && e.Magic != "state_pierce_attack") return false;
            // "Tỷ lệ xuất chiêu": chiêu có hiệu ứng phụ theo xác suất thì cộng vào xác suất đó, chiêu đánh khác thì tăng hệ số (ước lượng)
            if (e.Magic == "state_sub1_rate_add" || e.Magic == "state_sub2_rate_add") { var sk = Skills.SKILL[JueSkill(e)]; return sk?.Debuff?.Chance != null || sk?.Coef > 0; }
            if (MODS.Contains(e.Magic)) return true;
            // Bỏ qua phòng ngự, né tránh đối tượng mục tiêu (chiêu tăng sức, chiêu đánh, tâm pháp bị động; JueIgnore)
            if (JueIgn(e)) return e.Target != "vật triệu hồi";
            // Thời gian theo trạng thái của chiêu tăng sức tự thân: vào tăng sức của chiêu (JueIntoBuff)
            if (JueBuffable(e)) return true;
            bool self = e.Target == "bản thân";
            if (!self && HITS.ContainsKey(e.Magic)) return true;
            if (e.Magic == "state_p_attack_percent_add" || e.Magic == "state_m_attack_percent_add") return e.Target != "vật triệu hồi";
            if (self && e.When == 8) return PASSIVE.Contains(e.Magic);
            return self && SELF.Contains(e.Magic);
        }
        /// <summary>Ô tụ khí tối đa cộng thêm từ yếu quyết (state_gas_limit_add: Thất Bảo Chiếu quyết), dựng lại ở BuildJue</summary>
        double jueQi;
        /// <summary>
        /// Luật yếu quyết riêng của game (chủ dự án chốt 02/01/2027), dùng chung BuildJue của người chơi và PkJue của người chơi ảo, xét trước
        /// bước lọc trùng theo chiêu: tụ khí tối đa (state_gas_limit_add, Thất Bảo Chiếu quyết "tụ khí tối đa tăng 4* ô", trước đây không có
        /// tác dụng) cộng vào qi; vòng tròn quanh người tung (lk_self_circle của Jx2Books.JUE_OVER, Vô ảnh quyết); cửa sổ nối chiêu dài thêm
        /// (state_cast_effect_time_add, Vi Đà quyết); tăng công của cước con
        /// (Jx2Books.SUB_BEAT) nhân K đúng nhịp của chiêu gốc, thay vì thành tăng sức 3 khung lúc ra chiêu (hết trước khi trúng đòn nào từ cấp 7
        /// Vô ảnh Cước) và bị lọc trùng mất hai dòng. true là đã xử lý
        /// </summary>
        static bool JueOwn(JueDef j, JueFx e, double s, Func<JueMod> mod, HashSet<string> seen, ref double qi)
        {
            switch (e.Magic)
            {
                case "state_gas_limit_add": if (seen.Add(j.Id + "|qi")) qi += JueV(e, s); return true;
                case "lk_self_circle": { var m = mod(); m.SelfR = Math.Max(m.SelfR, JueV(e, s) / 100.0); return true; }
                // Vi Đà quyết "kéo dài thời gian trong 15* giây": cửa sổ nối chiêu sau Vi Đà Quyền dài thêm, để kịp tụ khí rồi nối Vô ảnh Cước
                // (chủ dự án báo 02/01/2027: đã khảm mà không thấy tác dụng, trước đây hiệu ứng này không có cơ chế)
                case "state_cast_effect_time_add": mod().LinkAdd += JueV(e, s); return true;
            }
            if ((e.Magic == "state_p_attack_percent_add" || e.Magic == "state_m_attack_percent_add") && e.Target == "bản thân"
                && Jx2Books.SUB_BEAT.TryGetValue(e.Skill, out int back))
            {
                if (!seen.Add(j.Id + "|" + e.Skill + "|" + e.Magic)) return true;
                var m = mod(); m.BeatK ??= new Dictionary<int, double>();
                m.BeatK[back] = (m.BeatK.TryGetValue(back, out var k0) ? k0 : 1) * (1 + JueV(e, s) / 100.0);
                return true;
            }
            return false;
        }

        /// <summary>Số hiệu ứng có tác dụng trên tổng số hiệu ứng của một yếu quyết</summary>
        public static (int live, int all) JueCover(JueDef j)
        {
            int n = 0; if (j == null) return (0, 0);
            foreach (var e in j.Fx) if (JueLive(e)) n++;
            return (n, j.Fx.Count);
        }

        /// <summary>
        /// Dựng lại chỉnh số liệu chiêu, hiệu ứng kích theo xác suất và chỉ số thường trực từ các yếu quyết đang khảm trên cuốn đang mang
        /// (gọi trong Refresh, sau khi tính Stats). Bỏ hiệu ứng của chiêu chưa học
        /// </summary>
        void BuildJue()
        {
            jueMods.Clear(); jueProcs.Clear(); juePierce = 0; jueMount = 0; jueQi = 0;
            // Dòng bộ Thương Hải Châu riêng của lưu phái (Game.ThuongHai.cs) chỉnh chiêu như yếu quyết, có cả khi không mang sách
            PearlMods();
            // Dòng chỉnh chiêu của đồ đang mặc: dòng thưởng bộ đang bật, dòng cố định của mẫu (Game.GearMods.cs; mọi bộ, kể cả Hỏa Phụng trở lên)
            GearModsTo(jueMods, C);
            // Tầng 4–6 của Chân Võ Mật Tịch (Game.ChanVo.cs) chỉnh chiêu như yếu quyết, có cả khi cuốn chưa khảm yếu quyết nào
            CvMods();
            var b = BookWorn; if (b == null || !Jx2Books.Loaded || b.Jue == null) return;
            var st = Player.St; var c = C; double atkP = 0;
            // Yếu quyết gắn cùng hiệu ứng vào chiêu cha và chiêu con (đạn) mà game gộp làm một chiêu: chỉ tính một lần
            var seen = new HashSet<string>();
            foreach (var jid in b.Jue)
            {
                var j = Jx2Books.Jue(jid); if (j == null || (j.Branch != null && j.Branch != c.Branch)) continue;
                double s = JueS(j.Type); if (s < 0) continue;
                foreach (var e in j.Fx)
                {
                    if (!JueLive(e)) continue;
                    string id = JueSkill(e);
                    if (id != null && !(c.Skills[id] > 0)) continue;
                    JueMod M() { if (!jueMods.TryGetValue(id, out var m)) jueMods[id] = m = new JueMod(); return m; }
                    if (id != null && JueOwn(j, e, s, M, seen, ref jueQi)) continue;
                    if (!seen.Add(j.Id + "|" + id + "|" + e.Magic + "|" + e.When)) continue;
                    double v = JueV(e, s), rate = JueRate(e, s); bool self = e.Target == "bản thân";
                    switch (e.Magic)
                    {
                        case "state_cast_interval_reduce": M().CdSub += v / 18; continue;
                        case "state_burst_enhance_rate": case "state_burst_enhance_rate2": case "state_burst_enhance_rate_spec_1":
                            M().CastK /= 1 + Math.Max(0, JueLow(e, s)) / 100.0; continue;
                        case "state_missle_damage_range_add": M().RadiusAdd += v * RANGE_JX; continue;
                        case "state_skill_use_range_add": M().RangeK *= 1 + v / 100.0; continue;
                        case "state_skill_persist_time_add": M().DurK *= 1 + v / 100.0; continue;
                        case "state_skill_persist_time_dec": M().DurK *= Math.Max(0.2, 1 - v / 100.0); continue;
                        case "state_mana_cost_reduce": M().MpK *= Math.Max(0, 1 - v / 100.0); continue;
                        case "state_sub1_rate_add": case "state_sub2_rate_add":
                            if (Skills.SKILL[id]?.Debuff?.Chance != null) M().ChanceAdd += v / 100.0; else M().CoefK *= 1 + v / 200.0;
                            continue;
                        // Kéo dài gây mê, gây ngủ của chiêu: kéo dài thời gian hiệu ứng của chiêu
                        case "state_deep_sleep": M().DurK *= 1 + v / 100.0; continue;
                        case "imme_damage_life": M().CoefAdd += v / DMG_REF; continue;
                        case "state_attack_npc_add_spec": M().CoefK *= 1 + v / 100.0; continue;
                        case "state_pierce_attack": juePierce = Math.Min(1, juePierce + v / 100.0); continue;
                    }
                    // Bỏ qua phòng ngự, né tránh đối tượng mục tiêu (Tâm Nhãn, Huệ Nhãn, Thu Minh quyết, Bá Hoàng Đoạn): vào số liệu chiêu hay
                    // chỉ số thường trực, nên người chơi và người chơi ảo cùng đường (trước: Huệ Nhãn gắn buff khi ra chiêu, Tâm Nhãn mờ)
                    if (JueIgn(e)) { JueIgnore(e, id, v, M(), st); continue; }
                    // Thời gian −1 lên người nhận tăng sức tự thân, kích chắc chắn: vào tăng sức của chiêu, lâu đúng bằng tăng sức
                    if (rate >= 1 && JueBuffable(e)) { JueIntoBuff(e, v, M()); continue; }
                    // Tăng công gắn vào chiêu: chiêu đánh thì nhân hệ số của chiêu (sát thương cơ bản), chiêu tăng sức thì thành buff khi ra chiêu
                    if ((e.Magic == "state_p_attack_percent_add" || e.Magic == "state_m_attack_percent_add") && (!self || e.When == 8))
                    {
                        var sk = Skills.SKILL[id];
                        if (sk != null && sk.Coef > 0) { M().CoefK *= 1 + v / 100.0; continue; }
                        if (e.When == 8) { atkP += v / 100.0; continue; }
                    }
                    if (self && e.When == 8) { jueMount += JuePassive(e.Magic, v, st); continue; }
                    JueProcOf(j, e, id, v, rate, s, jueProcs);
                }
            }
            if (atkP > 0) { st.Patk *= 1 + atkP; st.Matk *= 1 + atkP; }
            // Hiệu ứng thời gian −1: lấy thời gian trạng thái của chiêu đã chỉnh theo yếu quyết
            JueBind(jueProcs, SkillAt);
        }

        /// <summary>
        /// Hiệu ứng kích có thời gian −1 (JueProc.Bind) lấy thời gian trạng thái của chiêu nó gắn, at(id) là số liệu chiêu đã chỉnh theo yếu quyết:
        /// lên mục tiêu thì hiệu ứng xấu của chiêu (Bá Vương Tạ Giáp 45 giây, các Cổ của Ngũ Độc, Thu Nguyệt Phú), lên bản thân thì tăng sức;
        /// engine gỡ trạng thái của yếu quyết khi trạng thái của chiêu trên người đó hết [E]. Chiêu không có trạng thái đó thì giữ mặc định
        /// (2 giây lên mục tiêu, 5 giây lên bản thân) [Đ]: engine khi ấy để 0xFFFFFF khung, gần như vĩnh viễn. Dùng chung cho người chơi
        /// (BuildJue) và người chơi ảo (PkJue)
        /// </summary>
        static void JueBind(List<JueProc> list, Func<string, SkillDef> at)
        {
            for (int i = 0; i < list.Count; i++)
            {
                var jp = list[i]; if (!jp.Bind || jp.Skill == null) continue;
                var sd = at(jp.Skill); double d = (jp.P.Self ? sd?.Buff?.Dur : sd?.Debuff?.Dur) ?? 0;
                if (d <= 0) continue;
                jp.P.Dur = d; if (jp.P.Kind == "stun" || jp.P.Kind == "root") jp.P.V = d;
            }
        }

        /// <summary>
        /// Bỏ qua phòng ngự (state_ignore_defence), né tránh (state_ignore_dodge) có đối tượng là mục tiêu của chiêu id, trị v đã nhân dòng hỗ trợ
        /// (phần trăm; Tỉ lệ trống là 100% nên không gieo). Hiệu ứng thuộc trạng thái của chiêu (Time −1, WhenEffect 1, docs/thiet-ke/co-che-lech-29-12.md
        /// mục 4.3): chiêu tăng sức (60 Tâm Nhãn, 37 Huệ Nhãn Chú: tự thân nên mục tiêu là người thi triển) thì cộng vào tăng sức của chiêu, lâu
        /// đúng bằng tăng sức; tâm pháp bị động (66 Thu Hào Minh Tra, không bao giờ được tung) thì thành chỉ số thường trực khi học và mang sách;
        /// chiêu đánh (1062 Bá Hoàng Đoạn) thì chỉ các đòn của chiêu đó [Đ]. Dùng chung cho người chơi (BuildJue) và người chơi ảo (PkJue)
        /// </summary>
        static void JueIgnore(JueFx e, string id, double v, JueMod m, Stats st)
        {
            var sk = Skills.SKILL[id]; bool def = e.Magic == "state_ignore_defence"; double p = v / 100.0;
            // Tâm pháp bị động: trần như Chars.CalcStats (bỏ qua phòng 60%, bỏ qua né 100%)
            if (sk?.Kind == "passive") { if (def) { st.Pen = Math.Min(0.6, st.Pen + p); m.StPen += p; } else { st.IgnDodge = Math.Min(1, st.IgnDodge + p); m.StIgnDodge += p; } }
            else if (sk?.Kind == "buff" && sk.Buff != null) { if (def) m.BuffPen += p; else m.BuffIgnDodge += p; }
            else if (def) m.Pen += p; else m.IgnDodge += p;
        }

        /// <summary>
        /// Chỉ số thường trực khi mang sách (lúc kích 8, bản thân) cộng vào st; trả tốc lên ngựa cộng thêm (chỉ người chơi dùng). Dùng chung cho
        /// người chơi (BuildJue) và người chơi ảo (PkJue)
        /// </summary>
        static double JuePassive(string magic, double v, Stats st)
        {
            switch (magic)
            {
                case "state_accuracy_percent_adjust": st.AccR *= 1 + v / 100.0; break;
                case "state_life_max_percent_add": st.HpMax *= 1 + v / 100.0; break;
                case "state_receive_half_damage": st.HalfDmg = Math.Min(0.5, st.HalfDmg + v / 100.0); break;
                case "state_mounting_speed_add": return v;
                // Tăng tỷ lệ phòng đúng loại (Bí kiếp Ngũ Độc Đao Pháp "phòng thủ nội ngoại công tăng 5%"), chung trần 95% như Chars.CalcStats
                case "state_physical_parmor_poi_add": st.PdefP = Math.Min(0.95, st.PdefP + v / 100.0); break;
                case "state_magic_parmor_poi_add": st.MdefP = Math.Min(0.95, st.MdefP + v / 100.0); break;
                default: if (magic.EndsWith("_immune")) st.CcRes = Math.Min(Attrs.CAPS.CcRes, st.CcRes + v / 100.0); break;
            }
            return 0;
        }

        /// <summary>
        /// Hiệu ứng kích theo xác suất của một hiệu ứng yếu quyết thêm vào list: lên mục tiêu khi đánh trúng (HITS), lên bản thân khi ra chiêu
        /// hay bị đánh (SELF), hồi ô tụ khí khi ra chiêu; false là hiệu ứng không thuộc các loại này. Dùng chung cho người chơi (BuildJue,
        /// jueProcs) và người chơi ảo (PkJue, PkMind.JueProcs)
        /// </summary>
        static bool JueProcOf(JueDef j, JueFx e, string id, double v, double rate, double s, List<JueProc> list)
        {
            bool self = e.Target == "bản thân";
            if (!self && HITS.TryGetValue(e.Magic, out var kind))
            {
                double dur = JueSec(e, s, 2), val = kind switch
                {
                    "defdown" => e.Magic.EndsWith("ity_dec") ? Math.Min(0.5, v / DEF_REF) : v / 100.0,
                    "pdefdown" or "mdefdown" => v / 100.0, "pdefptdown" or "mdefptdown" => v,
                    "slow" => Math.Min(0.85, v / 100.0), "atkslow" => Math.Min(0.6, v / 100.0),
                    "atkdown" => e.Magic.EndsWith("_dec") && !e.Magic.Contains("percent") ? Math.Min(0.5, v / DEF_REF) : v / 100.0,
                    "poison" => v / DOT_REF, "push" => v * CELL_JX, "stun" or "root" => dur, _ => 0,
                };
                bool bind = e.Time == -1; string need = null;
                // Choáng khi tấn công: trạng thái trên người mang, mọi đòn có v% xác suất choáng 1 giây. Gắn vào tăng sức (Túy Điệp, thời gian −1)
                // thì chỉ có khi tăng sức còn (engine gỡ cùng tăng sức), trước 29/12/2026 có suốt khi học chiêu và mang sách
                if (kind == "stun" && e.Magic == "state_vertigo_attack")
                {
                    val = 1; rate = Math.Min(1, v / 100.0);
                    if (bind && id != null && Skills.SKILL[id]?.Kind == "buff") need = id;
                    id = null; bind = false;
                }
                list.Add(new JueProc
                {
                    Skill = id, On = "hit", Need = need, Follow = e.Rate == -1, Bind = bind,
                    P = new ProcLine { Kind = kind, Id = "jue" + j.Id + ":" + e.Magic, V = val, Chance = rate, Dur = dur },
                });
                return true;
            }
            if (!self || !SELF.Contains(e.Magic)) return false;
            string on = e.When == 7 || e.When == 6 ? "hurt" : "cast";
            // Lúc bị công kích (7): engine chỉ xét khi người mang đang có trạng thái của chiêu gắn (hàm 868b00 gọi 60ea8a trước khi gieo) [E].
            // Chiêu tăng sức (Kim Cang Bất Hoại, Hương Cổ, Kim Lư Hộ Thể) thì phải đang có tăng sức; tâm pháp bị động coi như luôn có [Đ]
            string needHurt = e.When == 7 && id != null && Skills.SKILL[id]?.Kind == "buff" ? id : null;
            if (e.Magic == "imme_agggas_point") { list.Add(new JueProc { Skill = id, On = "cast", Qi = Math.Max(1, JueLow(e, s)), Follow = e.Rate == -1, P = new ProcLine { Chance = rate } }); return true; }
            var bf = new Buff { Good = true, Name = j.Name };
            switch (e.Magic)
            {
                case "state_p_attack_percent_add": case "state_m_attack_percent_add": bf.AtkP = v / 100.0; break;
                // Tỷ lệ phòng đúng loại (trước 29/12/2026: Buff.DefP phần trăm điểm cả hai loại, Buff.MdefP)
                case "state_physical_parmor_poi_add": bf.PdefR = v / 100.0; break;
                case "state_magic_parmor_poi_add": bf.MdefR = v / 100.0; break;
                case "state_move_speed_percent_add": bf.Speed = v / 100.0; break;
                case "state_receive_half_damage": bf.HalfDmg = v / 100.0; break;
                case "state_ignore_defence": bf.Pen = v / 100.0; break;
                case "state_ignore_dodge": bf.IgnDodge = v / 100.0; break;
                case "state_attack_speed_add": bf.Haste = v / 100.0; break;
            }
            list.Add(new JueProc
            {
                Skill = id, On = on, Need = needHurt, Follow = e.Rate == -1, Bind = e.Time == -1,
                P = new ProcLine { Id = "jue" + j.Id + ":" + e.Magic, Chance = rate, Dur = JueSec(e, s, 5), Self = true, Buff = bf },
            });
            return true;
        }

        /// <summary>Số liệu chiêu của người chơi ở cấp đang học, đã chỉnh theo yếu quyết (bản sao; không có yếu quyết thì như Skills.At)</summary>
        public SkillDef SkillAt(string id)
        {
            // Đổi đòn thường (Buff.Basic): đòn thường thành chiêu thay thế ở cấp của chiêu gốc đang bật. Tăng sức của chiêu thường (Thiếu Lâm Long
            // Trảo Thủ → Long Trảo Thủ) đè tăng sức của chiêu tụ khí luôn bật (Thất Bảo Chiếu Pháp → Thất Bảo Quyền Pháp); trước lấy tăng sức đứng
            // đầu danh sách nên Long Trảo Thủ không đổi được đòn thường (chủ dự án báo 02/01/2027)
            if (id != null && id == BasicId && Player != null)
            {
                Buff gb = null;
                foreach (var b in Player.Buffs)
                {
                    if (string.IsNullOrEmpty(b.Basic) || !(Skills.SKILL[b.Basic] is SkillDef bs)) continue;
                    if (Skills.SKILL[b.Id]?.Gather == true) { gb ??= b; continue; }
                    return Skills.At(bs, Math.Max(1, SkillLv(b.Id)));
                }
                if (gb != null) return Skills.At(Skills.SKILL[gb.Basic], Math.Max(1, SkillLv(gb.Id)));
            }
            var sd = Skills.At(Skills.SKILL[id], SkillLv(id));
            return jueMods.TryGetValue(id, out var m) ? JueApply(sd, m) : sd;
        }

        static SkillDef JueApply(SkillDef s0, JueMod m)
        {
            var s = s0.CloneDef();
            if ((m.CdSub > 0 || m.CdK != 1) && s.Cd > 0) s.Cd = Math.Max(Math.Min(s.Cd, 0.5), (s.Cd - m.CdSub) * m.CdK);
            s.Cast *= m.CastK; s.Radius += m.RadiusAdd; s.Range *= m.RangeK; s.Mp *= m.MpK;
            // Vòng tròn quanh người tung (lk_self_circle): đòn quạt 360 độ, không nhỏ hơn vùng trước mặt của đòn thường (Radius + 0,7)
            if (m.SelfR > 0 && s.Kind == "strike" && !s.Single) { s.Arc = 360; s.Radius = Math.Max(s.Radius + 0.7, m.SelfR); }
            if (m.LinkAdd > 0 && s.Link.HasValue) s.Link = s.Link.Value + m.LinkAdd;
            if (m.BeatK != null && s.Beats != null)
            {
                var bs = (Beat[])s.Beats.Clone();
                foreach (var kv in m.BeatK) { int i = bs.Length - 1 - kv.Key; if (i < 0) continue; bs[i] = bs[i].Clone(); bs[i].K *= kv.Value; }
                s.Beats = bs;
            }
            s.Coef = s.Coef * m.CoefK + (s.Coef > 0 ? m.CoefAdd : 0);
            if (m.DurK != 1)
            {
                if (s.Buff != null) { s.Buff = s.Buff.Clone(); s.Buff.Dur *= m.DurK; }
                if (s.Debuff != null) { s.Debuff = s.Debuff.Clone(); s.Debuff.Dur *= m.DurK; }
                if (s.Ticks.HasValue) s.Ticks = Math.Max(1, Math.Round(s.Ticks.Value * m.DurK));
            }
            if (m.ChanceAdd > 0 && s.Debuff?.Chance != null) { s.Debuff = s.Debuff.Clone(); s.Debuff.Chance = Math.Min(1, s.Debuff.Chance.Value + m.ChanceAdd); }
            // Bỏ qua phòng ngự, né tránh của yếu quyết (JueIgnore): vào tăng sức của chiêu tăng sức, vào các đòn của chiêu đánh
            // Hiệu ứng thời gian −1 lên người nhận tăng sức tự thân (JueIntoBuff): tăng công, tỷ lệ phòng ngoại, nội vào tăng sức của chiêu
            if ((m.BuffPen > 0 || m.BuffIgnDodge > 0 || m.BuffAtkP > 0 || m.BuffPdefR > 0 || m.BuffMdefR > 0) && s.Buff != null)
            {
                s.Buff = s.Buff.Clone();
                if (m.BuffPen > 0) s.Buff.Pen = (s.Buff.Pen ?? 0) + m.BuffPen;
                if (m.BuffIgnDodge > 0) s.Buff.IgnDodge = (s.Buff.IgnDodge ?? 0) + m.BuffIgnDodge;
                if (m.BuffAtkP > 0) s.Buff.AtkP = (s.Buff.AtkP ?? 0) + m.BuffAtkP;
                if (m.BuffPdefR > 0) s.Buff.PdefR = (s.Buff.PdefR ?? 0) + m.BuffPdefR;
                if (m.BuffMdefR > 0) s.Buff.MdefR = (s.Buff.MdefR ?? 0) + m.BuffMdefR;
            }
            if (m.Pen > 0) s.Pen = (s.Pen ?? 0) + m.Pen;
            if (m.IgnDodge > 0) s.IgnDodge = (s.IgnDodge ?? 0) + m.IgnDodge;
            if (m.PersistK != 1 || m.DurAdd != 0 || m.QiAdd != 0 || m.QiK != 1 || m.CountAdd != 0 || m.Up2Add > 0 || m.Up3Add > 0 || m.DotK != 1
                || m.DebAtk != 0 || m.DebPdefP != 0 || m.DebDr != 0) GearApply(s, m);
            return s;
        }

        /// <summary>
        /// Tóm tắt các chỉnh số liệu của yếu quyết đang khảm lên chiêu id (bảng Võ công): hồi chiêu, tốc độ thi triển, phạm vi, tầm,
        /// thời gian, nội lực, hệ số; null khi chiêu không có chỉnh nào
        /// </summary>
        public string JueNote(string id)
        {
            if (!jueMods.TryGetValue(id, out var m)) return null;
            var parts = new List<string>();
            string N(double x) => x.ToString("0.#").Replace('.', ',');
            if (m.CdSub > 0) parts.Add("hồi chiêu −" + N(m.CdSub) + " giây");
            if (m.CdK < 1) parts.Add("hồi chiêu −" + N((1 - m.CdK) * 100) + "%");
            if (m.CastK < 1) parts.Add("thi triển nhanh hơn " + N((1 / m.CastK - 1) * 100) + "%");
            if (m.RadiusAdd > 0) parts.Add("phạm vi +" + N(m.RadiusAdd) + " ô");
            if (m.RangeK > 1) parts.Add("tầm +" + N((m.RangeK - 1) * 100) + "%");
            if (m.DurK != 1) parts.Add("thời gian " + (m.DurK > 1 ? "+" : "−") + N(Math.Abs(m.DurK - 1) * 100) + "%");
            if (m.MpK < 1) parts.Add("nội lực −" + N((1 - m.MpK) * 100) + "%");
            if (m.CoefK != 1 || m.CoefAdd > 0) parts.Add("sát thương +" + N(((m.CoefK - 1) + m.CoefAdd) * 100) + "%");
            if (m.ChanceAdd > 0) parts.Add("xác suất hiệu ứng phụ +" + N(m.ChanceAdd * 100) + "%");
            // Yếu quyết bỏ qua (JueIgnore): tăng sức, các đòn của chiêu, hay chỉ số thường trực của tâm pháp bị động
            double pen = m.BuffPen + m.Pen + m.StPen, ign = m.BuffIgnDodge + m.IgnDodge + m.StIgnDodge;
            if (pen > 0) parts.Add(N(pen * 100) + "% xác suất bỏ qua phòng ngự" + (m.StPen > 0 ? " (thường trực)" : ""));
            if (ign > 0) parts.Add(N(ign * 100) + "% xác suất bỏ qua né tránh" + (m.StIgnDodge > 0 ? " (thường trực)" : ""));
            // Hiệu ứng theo thời gian tăng sức (JueIntoBuff)
            if (m.BuffAtkP > 0) parts.Add("tăng sức thêm " + N(m.BuffAtkP * 100) + "% công");
            if (m.BuffPdefR > 0) parts.Add("tăng sức thêm " + N(m.BuffPdefR * 100) + "% ngoại phòng");
            if (m.BuffMdefR > 0) parts.Add("tăng sức thêm " + N(m.BuffMdefR * 100) + "% nội phòng");
            // Dòng chỉnh chiêu của đồ (Game.GearMods.cs)
            if (m.PersistK >= 1 + SkillMods.FOREVER / 100.0) parts.Add("duy trì lâu dài");
            else if (m.PersistK != 1) parts.Add("thời gian duy trì " + (m.PersistK > 1 ? "+" : "−") + N(Math.Abs(m.PersistK - 1) * 100) + "%");
            if (m.DurAdd != 0) parts.Add("hiệu ứng " + (m.DurAdd > 0 ? "+" : "−") + N(Math.Abs(m.DurAdd)) + " giây");
            if (m.QiAdd != 0 || m.QiK != 1) parts.Add("tụ khí tiêu hao " + (m.QiAdd < 0 || m.QiK < 1 ? "giảm" : "tăng"));
            if (m.CountAdd != 0) parts.Add("số mũi +" + N(m.CountAdd));
            if (m.Up2Add > 0) parts.Add("xác suất lên tầng 2 +" + N(m.Up2Add * 100) + "%");
            if (m.Up3Add > 0) parts.Add("xác suất lên tầng 3 +" + N(m.Up3Add * 100) + "%");
            if (m.DotK != 1) parts.Add("độc sát +" + N((m.DotK - 1) * 100) + "%");
            if (m.DebAtk != 0) parts.Add("mục tiêu giảm công " + N(m.DebAtk * 100) + "%");
            if (m.DebPdefP != 0) parts.Add("mục tiêu giảm ngoại phòng " + N(m.DebPdefP * 100) + "%");
            if (m.DebDr != 0) parts.Add("mục tiêu nhận thêm " + N(m.DebDr * 100) + "% sát thương");
            foreach (var jp in jueProcs) if (jp.Skill == id && jp.On == "hit") { parts.Add("đánh trúng kèm hiệu ứng"); break; }
            return parts.Count == 0 ? null : string.Join(", ", parts);
        }

        /// <summary>
        /// Hiệu ứng jp qua cửa tỉ lệ không: Rate −1 (Follow) không gieo, qua khi trong cùng lần xét đã có hiệu ứng trước nó kích (fired);
        /// còn lại gieo bằng r. Qua thì bật fired (hàm 868b00 của server: cờ bật khi hiệu ứng đầu tiên qua tỉ lệ, không tắt lại trong lần xét) [E]
        /// </summary>
        static bool JueRoll(JueProc jp, Rng r, ref bool fired) { if (!(jp.Follow ? fired : r.Chance(jp.P.Chance))) return false; fired = true; return true; }

        /// <summary>Ra chiêu id: hiệu ứng "cast" của yếu quyết (buff bản thân, hồi ô tụ khí) gieo theo xác suất bằng attrRng</summary>
        void JueCast(string id)
        {
            bool fired = false;
            for (int i = 0; i < jueProcs.Count; i++)
            {
                var jp = jueProcs[i]; if (jp.On != "cast" || (jp.Skill != null && jp.Skill != id) || !JueRoll(jp, attrRng, ref fired)) continue;
                if (jp.Qi > 0) { AddQi(jp.Qi); continue; }
                ApplyProc(jp.P, Player, null);
            }
        }

        /// <summary>
        /// Hiệu ứng yếu quyết sau một đòn trúng (Game.Hit) của chiêu skill: người chơi đánh trúng đối thủ, đối thủ đánh trúng người chơi (đối thủ
        /// như dòng kích hoạt của đồ, ProcFoe: quái, đấu thủ lôi đài, bot giang hồ khi PK, người phe địch ở chiến trường); người chơi ảo đang PK
        /// (đấu thủ, bot giang hồ, bot chiến trường cả hai phe) đánh trúng ai, bị ai đánh trúng, theo yếu quyết khảm trên mật tịch của nó (PkJue).
        /// Chủ dự án chốt 28/12/2026 cơ chế chiêu như nhau mọi phe; trước 29/12/2026 chỉ người chơi đánh quái, bị quái đánh
        /// </summary>
        void JueHits(Actor src, Actor dst, string t, string skill)
        {
            if (jueProcs.Count > 0)
            {
                if (src == Player && ProcFoe(dst)) JueHit(dst, t, "hit", skill);
                else if (dst == Player && ProcFoe(src)) JueHit(src, t, "hurt", null);
            }
            if (pkMinds.Count == 0) return;
            if (PkOf(src) is PkMind ks && ks.JueProcs.Count > 0) PkJueHit(src, ks, dst, t, "hit", skill);
            if (dst.Hp > 0 && PkOf(dst) is PkMind kd && kd.JueProcs.Count > 0) PkJueHit(dst, kd, src, t, "hurt", null);
        }

        /// <summary>Chiêu skill của người chơi đánh trúng đối thủ foe (on "hit"), hoặc đối thủ foe đánh trúng người chơi (on "hurt"); gieo attrRng</summary>
        void JueHit(Actor foe, string t, string on, string skill)
        {
            bool fired = false;
            for (int i = 0; i < jueProcs.Count; i++)
            {
                var jp = jueProcs[i]; if (foe.Hp <= 0 || Player.Hp <= 0) return;
                if (jp.On != on || (on == "hit" && jp.Skill != null && jp.Skill != skill) || jp.Qi > 0) continue;
                if ((jp.Need != null && !HasBuff(Player, jp.Need)) || !JueRoll(jp, attrRng, ref fired)) continue;
                ApplyProc(jp.P, foe, t);
            }
        }

        /// <summary>
        /// Người chơi ảo me (bộ não k) đánh trúng other (on "hit", chiêu skill) hay bị other đánh trúng (on "hurt"): hiệu ứng yếu quyết của nó
        /// lên other hay lên chính nó (Self) như JueHit của người chơi, gieo bằng RNG yếu quyết riêng của nó (PkMind.JueRng)
        /// </summary>
        void PkJueHit(Actor me, PkMind k, Actor other, string t, string on, string skill)
        {
            var l = k.JueProcs; bool fired = false;
            for (int i = 0; i < l.Count; i++)
            {
                var jp = l[i]; if (me.Hp <= 0 || other.Hp <= 0) return;
                if (jp.On != on || (on == "hit" && jp.Skill != null && jp.Skill != skill) || jp.Qi > 0) continue;
                if ((jp.Need != null && !HasBuff(me, jp.Need)) || !JueRoll(jp, k.JueRng, ref fired)) continue;
                ApplyProc(jp.P, other, t, me);
            }
        }

        /// <summary>Người chơi ảo m ra chiêu id (PkCast): hiệu ứng "cast" của yếu quyết (buff bản thân, hồi ô tụ khí) như JueCast của người chơi</summary>
        void PkJueCast(Actor m, PkMind k, PcState s, string id)
        {
            var l = k.JueProcs; bool fired = false;
            for (int i = 0; i < l.Count; i++)
            {
                var jp = l[i]; if (jp.On != "cast" || (jp.Skill != null && jp.Skill != id) || !JueRoll(jp, k.JueRng, ref fired)) continue;
                if (jp.Qi > 0) { k.Qi = Math.Min(PkQiMax(k, s), k.Qi + jp.Qi); continue; }
                ApplyProc(jp.P, m, null, m);
            }
        }

        /// <summary>Đòn bắn có xuyên thấu nhờ yếu quyết không (gieo attrRng chỉ khi có xác suất)</summary>
        bool JuePierce() => juePierce > 0 && attrRng.Chance(juePierce);
    }
}
