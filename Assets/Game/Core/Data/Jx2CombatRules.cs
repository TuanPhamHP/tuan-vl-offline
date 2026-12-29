// Công thức nền chiến đấu JX2 (docs/thiet-ke/chien-dau-jx2.md, chủ dự án chốt 23/12/2026): các phép đo trong game của phiên source
// offline ở ~/personal/jx2-combat-formula/README.md mục 0. Số liệu theo bảng (nhóm sinh lực, phần tự cộng hệ phái, thang quái, ngũ hành)
// nằm ở tệp sinh Jx2Combat.cs (Tools/Jx2Gen/gen_combat.py).
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    public static partial class Jx2Combat
    {
        /// <summary>Điểm khởi đầu của năm thuộc tính JX2 (Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt), đo trên dáng nam tiêu chuẩn</summary>
        public static readonly int[] START = { 5, 4, 4, 5, 2 };
        /// <summary>Năm tiềm năng của game nhận tác dụng của năm thuộc tính JX2, cùng thứ tự với START</summary>
        public static readonly string[] ATTR5 = { "coluc", "phanxa", "noinang", "thechat", "cambien" };
        /// <summary>Trần tổng một thuộc tính</summary>
        public const double ATTR_CAP = 999;
        /// <summary>
        /// Chính xác, né tránh thêm mỗi lần trùng sinh (gblvar_cfg.ini gblvarTransLife2HitPara 8500, 2DogePara 10000, chia 100 như hệ số
        /// thuộc tính; engine SO2GameSvrD VA 0x6101E8, 0x60FC44). Không giới hạn số lần (docs/thiet-ke/tiem-nang.md mục 4): engine đọc số lần ở
        /// VA 0xADD282 không tự kẹp, game trùng sinh vô hạn nên chủ dự án chốt 30/12/2026 bỏ trần 5 lần cũ, mỗi lần cộng đủ ACC_TL, DODGE_TL
        /// </summary>
        public const double ACC_TL = 85, DODGE_TL = 100;
        /// <summary>Số lần trùng sinh tính vào chính xác, né tránh: đúng số lần đã trùng sinh, không âm, không trần</summary>
        public static double TlTimes(double rebirth) => Math.Max(0, rebirth);
        /// <summary>
        /// Chính xác, né tránh mỗi cấp và mỗi điểm thuộc tính (gblvar_cfg.ini). Phần cấp nhân (cấp + LV_ADD) như engine (VA 0x61059C, 0x60FFF8:
        /// lea 0x1(%rax) trước khi nhân hệ số; số đo bảng nhân vật cấp 10 khớp: chính xác 101, né 120), chủ dự án chốt 30/12/2026
        /// </summary>
        public const double ACC_LV = 8.5, DODGE_LV = 10, ACC_PT = 0.85, DODGE_PT = 1, LV_ADD = 1;
        /// <summary>
        /// Sàn tỉ lệ trúng của mọi người đánh (người chơi, đồng đội, thú, đấu thủ lôi đài, người chơi ảo, bot chiến trường, quái): trúng =
        /// chính xác / (chính xác + né) kẹp HIT_MIN–100%, rồi cộng bùa né tạm thời của người bị đánh (Game.Hit). Engine SO2GameSvrD (0x5CFD98,
        /// 0x5D00DC) tính khác: nấc 5 × ⌊20 × chính xác / né⌋ kẹp 95–100% khi người đánh người, 10 × ⌊10 × chính xác / né⌋ kẹp 50–100% khi có
        /// quái. Chủ dự án chốt 30/12/2026 giữ công thức chính xác / (chính xác + né) và nâng sàn 50% cũ lên 66% cho mọi phe [Đ]
        /// </summary>
        public const double HIT_MIN = 0.66;
        /// <summary>
        /// Tê liệt (engine SO2GameSvrD 0x5B4FD6: ô 0xA8 của người đánh có bit Palsy và rand(100) &lt; 25 thì đòn mất, không gây gì, không báo
        /// trượt): phần đòn của người đang tê liệt (Buff.Palsy) bị mất, gieo bằng RNG riêng (chủ dự án chốt 30/12/2026)
        /// </summary>
        public const double PALSY_LOSE = 0.25;
        /// <summary>
        /// Bỏ qua phòng ngự đối phương x% (state_ignore_defence của đồ, Buff.Pen của chiêu, yếu quyết): xác suất mỗi đòn bỏ qua hoàn toàn phòng
        /// ngự của mục tiêu (điểm phòng, tỉ lệ phòng coi là 0), tối đa PEN_MAX (chủ dự án chốt 29/12/2026; [Đ] giữ trần 80% cũ làm trần xác suất)
        /// </summary>
        public const double PEN_MAX = 0.8;
        /// <summary>Bạo kích: gốc 5%, mỗi điểm Linh hoạt 0,1%, trần 50%; sát thương bạo kích × 1,1</summary>
        public const double CRIT_BASE = 0.05, CRIT_OBS = 0.001, CRIT_CAP = 0.5, CRIT_DMG = 1.1;
        /// <summary>Phần thêm của đòn bạo kích kẹp 300% (engine SO2GameSvrD): hệ số đòn bạo kích của quái tối đa 4</summary>
        public const double CRIT_DMG_MAX = 4;
        /// <summary>
        /// Phá Địch, Vô Cụ (engine SO2GameSvrD, gblvar_cfg.ini dòng 31–37): sát thương nhân (1000 + Phá Địch người đánh − Vô Cụ người bị
        /// đánh) phần nghìn, kẹp [600, 1150] (người với người và với quái cùng mức): mỗi điểm chênh 0,1%, tăng tối đa 15%, giảm tối đa 40%
        /// </summary>
        public const double DESTINY_LO = 600, DESTINY_HI = 1150;
        /// <summary>Tấn công phạm vi (state_spatter): vùng sát thương nới thêm 2 ô mỗi phía quanh mục tiêu</summary>
        public const double SPATTER_R = 2;
        /// <summary>
        /// Thọ thương (engine SO2GameSvrD, docs/thiet-ke/thuong-hai-chau.md mục 7): đòn của chiêu có cột Retrusive có HURT_P xác suất (cộng
        /// phần tăng của chiêu) làm người bị đánh khựng; thời gian = gốc × (100 + trì hoãn của chiêu − giảm thời gian trúng thương)/100 khung,
        /// gốc của người chơi HURT_FRAMES (mẫu npcs.txt dòng 9–12), 18 khung một giây
        /// </summary>
        public const double HURT_P = 0.25, HURT_FRAMES = 17, FPS = 18;
        /// <summary>Chiêu tăng xác suất và thời gian thọ thương của đòn (script chiêu: damage_retrusive_rate_add %, damage_recovery_delay % cấp 1 → cấp tối đa)</summary>
        public static readonly Dictionary<string, (double Rate, double Lo, double Hi, int Max)> HURT_SKILL = new Dictionary<string, (double, double, double, int)>
        {
            ["jx29"] = (100, 30, 80, 6), ["jx170"] = (100, 50, 100, 6), ["jx1038"] = (100, 20, 50, 7),
        };
        /// <summary>
        /// Chiêu giảm thời gian trúng thương của người chơi (state_fast_recovery trong script chiêu, trị thật %, cấp 1 → cấp tối đa): tăng sức
        /// (Kim Chung Tráo, Sát Ý) có tác dụng khi đang mang, tâm pháp (Thiên Cân Hạp, Khí Hóa Du Long, Côn Hư Kiếm Quyết) khi đã học
        /// </summary>
        public static readonly Dictionary<string, (double Lo, double Hi)> FAST_REC_SKILL = new Dictionary<string, (double, double)>
        {
            ["jx26"] = (32, 200), ["jx1875"] = (10, 70), ["jx106"] = (15, 45), ["jx1063"] = (5, 35), ["jx1885"] = (30, 30),
        };
        /// <summary>
        /// Thể lực (体力, engine SO2GameSvrD; chủ dự án chốt làm 25/12/2026): gốc tối đa STAMINA_BASE (hằng số ở bốn hàm dựng nhân vật, không
        /// theo cấp, phái), tối đa = gốc × (100 + %)/100 + điểm; hồi tự nhiên ngoài trận STAMINA_REGEN điểm mỗi giây (1 điểm mỗi 2 giây),
        /// trong trận STAMINA_REGEN_FIGHT (1 điểm mỗi 6 giây; STAMINA_FIGHT_T giây sau đòn cuối còn tính là trong trận); khinh công tốn
        /// QG_STAMINA khi không ở kiểu Luyện công (skills.txt chiêu 20 cost_stamina_point_pk, PKFlag khác 0), thiếu thì không thi triển được;
        /// Bánh Ngô (usable.txt 1/1/1, state_stamina_restore_per8f 2 mỗi nửa giây) hồi FOOD_STAMINA điểm mỗi giây trong FOOD_T giây
        /// </summary>
        public const double STAMINA_BASE = 100, STAMINA_REGEN = 0.5, STAMINA_REGEN_FIGHT = 1.0 / 6, STAMINA_FIGHT_T = 6, QG_STAMINA = 5, FOOD_STAMINA = 4, FOOD_T = 5;
        static HashSet<string> retrusive;
        /// <summary>Chiêu id có thể làm người trúng đòn thọ thương: cột Retrusive của skills.txt (ThuongHai.RETRUSIVE_SKILLS), đòn thường Tân Thủ tt1</summary>
        public static bool Retrusive(string id)
        {
            if (retrusive == null) { var h = new HashSet<string> { "tt1" }; foreach (var x in ThuongHai.RETRUSIVE_SKILLS) h.Add("jx" + x); retrusive = h; }
            return id != null && retrusive.Contains(id);
        }
        /// <summary>Tốc đánh: Thân pháp 0,17, Linh hoạt 0,12 mỗi điểm trên nền tốc đánh thường 71 (đo)</summary>
        public const double HASTE_DEX = 0.17 / 71, HASTE_OBS = 0.12 / 71;
        /// <summary>Hệ số sát thương khi mục tiêu cao cấp hơn người đánh (đo ở mục tiêu cao hơn 64–69 cấp; chênh nhỏ chưa đo, đang giả định)</summary>
        public const double LVL_K = 0.85;
        /// <summary>
        /// Xác suất magic sát thương theo chênh cấp (skillfunctions.lua dòng 43: (… + (cấp mình − cấp đối phương) × B …) × D + X, D mặc định 100;
        /// gần như mọi chiêu B 20, X 100): mục tiêu cao hơn N cấp thì phần sát thương của chiêu chỉ có hiệu lực 100 − 0,2 × N %, bằng hay thấp
        /// cấp hơn là 100%. Phần chênh cấp của xác suất khống chế (B 1 tới 20 trên X dưới 100) chỉ 0,01 tới 0,2 điểm phần trăm mỗi cấp, chưa làm
        /// </summary>
        public const double LVL_PROB = 0.002;
        /// <summary>
        /// Phòng thủ khi người đánh người [E] (SO2GameSvrD, hàm tính sát thương 0x5c922c–0x5c9326): cả hai bên có kiểu NPC 5 ở npc+0x15c, tức
        /// người chơi (kiểu này chỉ gán ở AddPlayer 0x4cb491 và LoadPlayerBaseInfo 0x51fef7), thì điểm phòng hiệu lực bị chặn tối đa PVP_DEF_CAP
        /// phần sát thương đúng loại trước phòng thủ, nên phòng chỉ đỡ được tối đa 85% một đòn PK. Ngoài nhánh đó engine chặn ở cả phần sát thương
        /// </summary>
        public const double PVP_DEF_CAP = 0.85;
        /// <summary>
        /// Chênh cấp khi người đánh người [E] (SO2GameSvrD 0x5c8f55–0x5c902c): cả hai bên qua hàm 0x4b9eee (cờ 0x200 ở npc+0x138, cờ này chỉ bật
        /// ở AddPlayer 0x4cb488, cùng chỗ gán kiểu 5 của người chơi), người đánh cao cấp hơn, từ cấp LVL_PEN_SRC và người bị đánh từ cấp
        /// LVL_PEN_DST: điểm phòng của người bị đánh bớt thêm LVL_PEN_K × chênh cấp + LVL_PEN_BASE, tối đa LVL_PEN_MAX, cộng cùng phần bỏ qua
        /// điểm phòng của người đánh (IgnorePointDefencePercent)
        /// </summary>
        public const double LVL_PEN_SRC = 80, LVL_PEN_DST = 75, LVL_PEN_K = 0.03, LVL_PEN_BASE = 0.07, LVL_PEN_MAX = 0.25;
        /// <summary>Phần điểm phòng bị bỏ thêm theo chênh cấp khi người đánh người (LVL_PEN_*), 0 khi không đủ điều kiện</summary>
        public static double LvlPtPen(double src, double dst) =>
            src > dst && src >= LVL_PEN_SRC && dst >= LVL_PEN_DST ? Math.Min(LVL_PEN_MAX, LVL_PEN_K * (src - dst) + LVL_PEN_BASE) : 0;
        /// <summary>Trùm và quái tinh anh so với quái thường cùng cấp: trung vị bảng quái JX2 (trùm), bảng quái xanh blue_boss_settings (tinh anh)</summary>
        public const double BOSS_HP = 10, BOSS_ATK = 2.5, ELITE_HP = 5, ELITE_ATK = 1.5;

        /// <summary>Điểm phòng từ Gân cốt (ngoại) hoặc Nội công (nội): 0,5 mỗi điểm tới 50, 0,25 tới 150, 0,2 từ đó (đo 13 mức tới 999)</summary>
        public static double DefOf(double v)
        {
            if (v <= 0) return 0;
            return Math.Floor(0.5 * Math.Min(v, 50) + 0.25 * Math.Max(0, Math.Min(v - 50, 100)) + 0.2 * Math.Max(v - 150, 0));
        }

        /// <summary>Nhóm sinh lực của nhánh ("si", "hiep", "an"); null là chưa vào phái</summary>
        public static string ClassOf(string branch) => branch != null && CLASS.TryGetValue(branch, out var c) ? c : null;

        /// <summary>Sinh lực gốc theo cấp L và tổng Gân cốt G (chưa có đồ): Sĩ 100·L + 30·G, Hiệp 75·L + 25·G, Ẩn 50·L + 20·G, chưa vào phái như Ẩn; tâm pháp nền cộng hệ số × (L + 1)</summary>
        public static double LifeOf(string branch, double L, double G)
        {
            string c = ClassOf(branch);
            double v = c == "si" ? 100 * L + 30 * G : c == "hiep" ? 75 * L + 25 * G : 50 * L + 20 * G;
            if (branch != null && LIFE_RATE.TryGetValue(branch, out var r)) v += r * (L + 1);
            return v;
        }
        /// <summary>Sinh lực từ 10.000 làm tròn xuống bội 100 (đo: 10.030 thành 10.000)</summary>
        public static double RoundLife(double v) => v >= 10000 ? Math.Floor(v / 100) * 100 : Math.Floor(v);

        /// <summary>Nội lực gốc: 10 + k·(L + N), k là 1 (Sĩ, chưa vào phái), 3 (Hiệp), 6 (Ẩn)</summary>
        public static double ManaOf(string branch, double L, double N)
        {
            string c = ClassOf(branch); double k = c == "hiep" ? 3 : c == "an" ? 6 : 1;
            return 10 + k * (L + N);
        }

        /// <summary>Phần năm thuộc tính tự cộng theo hệ phái tại cấp L (Sức mạnh, Thân pháp, Nội công, Gân cốt, Linh hoạt); chưa vào phái là 0</summary>
        public static int Bounce(string branch, double L, int i)
        {
            if (branch == null || !BOUNCE.TryGetValue(branch, out var t) || t.Length == 0 || L < 1) return 0;
            return t[Math.Min(t.Length, (int)L) - 1][i];
        }

        /// <summary>Thang số quái thường ở cấp L, nội suy giữa các khoảng của MOB (sinh lực nội suy theo log)</summary>
        public struct MobStat { public double Hp, AtkMin, AtkMax, Acc, Dodge, Pdef, PdefP, Mdef, MdefP; }
        public static MobStat MobAt(double L)
        {
            var t = MOB; int i = 0; while (i < t.Length - 2 && L > t[i + 1][0]) i++;
            var a = t[i]; var b = t[i + 1]; double f = Math.Max(0, Math.Min(1, (L - a[0]) / (b[0] - a[0])));
            if (L < a[0]) f = (L - a[0]) / (b[0] - a[0]);
            double lin(int k) => Math.Max(0, a[k] + (b[k] - a[k]) * f);
            double hp = Math.Exp(Math.Log(Math.Max(1, a[1])) + (Math.Log(Math.Max(1, b[1])) - Math.Log(Math.Max(1, a[1]))) * f);
            return new MobStat
            {
                Hp = Math.Max(20, Math.Round(hp)), AtkMin = Math.Max(1, Math.Round(lin(2))), AtkMax = Math.Max(2, Math.Round(lin(3))), Acc = Math.Round(lin(4)), Dodge = Math.Round(lin(5)),
                Pdef = Math.Round(lin(6)), PdefP = lin(7) / 100, Mdef = Math.Round(lin(8)), MdefP = lin(9) / 100,
            };
        }

        /// <summary>Hệ số ngũ hành tương khắc (bảng anti_series): hệ bên đánh e, hệ bên chịu d; hệ lạ coi như không thuộc tính</summary>
        public static double Anti(string e, string d)
        {
            int i = Array.IndexOf(ELEMS, e ?? "vo"), j = Array.IndexOf(ELEMS, d ?? "vo");
            if (i < 0) i = 0; if (j < 0) j = 0;
            return ANTI[i][j] / 100.0;
        }

        /// <summary>Gieo chỉ số gốc của món khi sinh: [0,9; 1,1] × bảng, làm tròn (đo trên 6 cây Thần Quy, 2 Tử Kim mão)</summary>
        public static double RollBase(LacKiem.Core.Rng rng, double v) => v <= 0 ? 0 : Math.Max(1, Math.Round(v * rng.Range(0.9, 1.1)));
    }
}
