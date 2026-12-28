// Ba loại điểm: danh vọng, điểm sư môn, công trạng (docs/thiet-ke/diem-va-tui.md; tên bậc ở docs/thiet-ke/giao-dien/diem-va-tui.md).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một bậc của thang điểm: đạt từ `At` điểm thì mang tên `Name`; `Art` là id tranh (quân hiệu), có thể trống</summary>
    public class PointTier
    {
        public double At;
        public string Name, Art;
    }

    public static class Points
    {
        /// <summary>Bậc danh vọng: ranh giới trùng mốc học kỹ năng. Bậc trên 10.000 tính sau</summary>
        public static readonly PointTier[] FAME_TIERS =
        {
            new PointTier { At = 0, Name = "Vô Danh Tiểu Tốt" }, new PointTier { At = 200, Name = "Sơ Nhập Giang Hồ" },
            new PointTier { At = 600, Name = "Tiểu Hữu Danh" }, new PointTier { At = 1200, Name = "Danh Động Nhất Phương" },
            new PointTier { At = 2000, Name = "Uy Chấn Võ Lâm" }, new PointTier { At = 3000, Name = "Danh Chấn Thiên Hạ" },
            new PointTier { At = 10000, Name = "Lưu Danh Thiên Cổ" },
        };

        /// <summary>Danh vọng đòi của chiêu cuối (trấn phái) và trần của mọi chiêu khác</summary>
        public const double FAME_ULT = 10000, FAME_SKILL_MAX = 3000;

        /// <summary>
        /// Thế giới JX2, cổng danh vọng của server (chủ dự án bật ngày 28/12/2026): mọi cấp của võ công cấp 55 đòi 3.000, của võ công cấp 80
        /// (trấn phái) đòi 10.000. Server ghi số này ở cột 4 bảng SKILLS của từng sư phụ (script/&lt;khu&gt;/&lt;phái&gt;/npc/*.lua) và
        /// canlearnskill (script/global/技能树操作.lua dòng 47) so GetReputation() với số của cấp sắp học: xét danh vọng chung (c.Fame), chỉ so,
        /// không trừ (chỉ trừ kinh nghiệm và tiền). Cả 14 chiêu cấp 55 có cột 4 là 3.000, cả 21 chiêu cấp 80 là 10.000; các chiêu thường
        /// đòi 30 tới 1.200 ở server nhưng chưa bật (chỉ bật hai mốc chủ dự án chốt)
        /// </summary>
        public const double JX2_FAME_55 = 3000, JX2_FAME_80 = 10000;
        /// <summary>Cấp nhân vật học cấp 1 của võ công cấp 55, cấp 80 (SkillDef.Unlock, đọc từ script sư phụ)</summary>
        public const double JX2_LV_55 = 55, JX2_LV_80 = 80;

        /// <summary>
        /// Danh vọng một chiêu đòi để học và lên cấp, theo cấp mở của chiêu: dưới 10 là 0, rồi 200, 600, 1.200, 2.000, từ cấp 50 là 3.000;
        /// chiêu cuối (SkillDef.Ult) 10.000. Thế giới JX2: chỉ võ công cấp 55 (3.000) và cấp 80 (10.000) như server, chiêu khác 0.
        /// </summary>
        public static double FameNeed(SkillDef s)
        {
            if (s == null) return 0;
            // Thế giới JX2: chiêu học theo cấp như JX2; võ công cấp 55 và 80 theo hai mốc của server (JX2_FAME_*), chiêu thường theo cột danh
            // vọng của bảng sư phụ server (SkillFameJx2, 30 tới 1.200; vòng A11, cờ SkillFameJx2.ON bật từ 28/12/2026). Chiêu mật tịch (theo sách), kỹ năng huyệt Kinh mạch không
            // học ở sư phụ nên không có cổng này
            if (World.QuestsOff)
            {
                if (s.Book || s.Km) return 0;
                if (s.Unlock >= JX2_LV_80) return JX2_FAME_80;
                if (s.Unlock >= JX2_LV_55) return JX2_FAME_55;
                return SkillFameJx2.ON && SkillFameJx2.FAME.TryGetValue(s.Id, out var f) ? f : 0;
            }
            if (s.Ult) return FAME_ULT;
            int k = (int)Math.Min(5, Math.Floor(s.Unlock / 10));
            return k <= 0 ? 0 : FAME_TIERS[k].At;
        }

        /// <summary>
        /// Đường danh vọng của nhiệm vụ theo cấp nhiệm vụ: làm hết nhiệm vụ dưới cấp L thì có chừng này, khớp mốc học kỹ năng
        /// (cấp 10: 200 … cấp 50: 3.000); toàn bộ chính tuyến và cốt truyện cộng lại QUEST_FAME.
        /// </summary>
        static readonly double[][] FAME_CURVE = { new double[] { 1, 0 }, new double[] { 10, 200 }, new double[] { 20, 600 }, new double[] { 30, 1200 }, new double[] { 40, 2000 }, new double[] { 50, 3000 }, new double[] { 60, 3600 } };
        public const double QUEST_FAME = 3600;

        /// <summary>top: cấp của nhiệm vụ cao nhất; điểm neo cuối của đường dời tới đó khi có nhiệm vụ trên cấp 60</summary>
        static double Curve(double lvl, double top)
        {
            var c = FAME_CURVE;
            if (lvl <= c[0][0]) return c[0][1];
            for (int i = 1; i < c.Length; i++)
                {
                double x1 = i == c.Length - 1 ? Math.Max(c[i][0], top) : c[i][0];
                if (lvl <= x1) return c[i - 1][1] + (c[i][1] - c[i - 1][1]) * (lvl - c[i - 1][0]) / (x1 - c[i - 1][0]);
            }
            return c[c.Length - 1][1];
        }

        /// <summary>
        /// Việc có danh vọng cố định theo server (QuestDef.FameFix, hay bước, lựa chọn có Fame): không vào lượt chia SplitQuestFame, nên thêm
        /// việc JX2 mới không làm đổi số của các việc đã có (chủ dự án chốt 28/12/2026)
        /// </summary>
        public static bool FixedFame(QuestDef q)
        {
            if (q == null) return false; if (q.FameFix.HasValue) return true;
            if (q.Steps != null) foreach (var s in q.Steps) { if (s.Fame > 0) return true; if (s.Opts != null) foreach (var o in s.Opts) if (o.Fame > 0) return true; }
            return false;
        }

        /// <summary>
        /// Chia QUEST_FAME cho các nhiệm vụ theo cấp: các nhiệm vụ cùng cấp chia đều phần tăng của đường danh vọng từ cấp đó tới cấp
        /// nhiệm vụ kế tiếp, nhóm cấp cao nhất nhận phần còn lại. Mọi số tròn 5, mỗi nhiệm vụ ít nhất 5. Gọi một lần khi nạp bảng nhiệm vụ.
        /// Việc có danh vọng cố định (FixedFame) đứng ngoài lượt chia: Fame = FameFix (trống là 0, phần của bước cộng lúc xong bước).
        /// </summary>
        public static void SplitQuestFame(List<QuestDef> quests)
        {
            var by = new List<QuestDef>();
            foreach (var q in quests) { if (FixedFame(q)) q.Fame = q.FameFix ?? 0; else by.Add(q); }
            // Sắp ổn định theo cấp (List.Sort không ổn định)
            var idx = new Dictionary<QuestDef, int>(); for (int i = 0; i < by.Count; i++) idx[by[i]] = i;
            by.Sort((a, b) => a.Lvl != b.Lvl ? a.Lvl.CompareTo(b.Lvl) : idx[a].CompareTo(idx[b]));
            double given = 0, top = by.Count > 0 ? by[by.Count - 1].Lvl + 4 : 0;   // cộng 4 cấp để nhiệm vụ cao nhất cũng có phần
            for (int i = 0; i < by.Count;)
            {
                int j = i; while (j < by.Count && by[j].Lvl == by[i].Lvl) j++;
                double upto = j < by.Count ? Math.Round(Curve(by[j].Lvl, top) / 5) * 5 : QUEST_FAME;
                int n = j - i; double each = Math.Max(5, Math.Floor((upto - given) / n / 5) * 5);
                for (int k = i; k < j; k++) by[k].Fame = each;
                // Phần lẻ dồn cho nhiệm vụ đầu nhóm
                double rest = upto - given - each * n; if (rest > 0) by[i].Fame += rest;
                given += each * n + Math.Max(0, rest); i = j;
            }
        }

        /// <summary>Mốc điểm sư môn tích lũy của 7 bậc danh hiệu (khép một vòng mỗi ngày được 150 điểm: bậc cao nhất khoảng 100 ngày)</summary>
        public static readonly double[] SUMON_MARKS = { 0, 300, 1000, 2500, 5000, 9000, 15000 };

        /// <summary>Danh hiệu sư môn theo phái, 7 bậc từ thấp lên cao. Tân Thủ không có danh hiệu</summary>
        public static readonly JsMap<string[]> SUMON_TITLES = new JsMap<string[]>
        {
            ["thieulam"] = new[] { "Hỏa Đầu Tăng", "Sa Di", "Tỳ Kheo", "La Hán", "Hộ Pháp Kim Cương", "Trưởng Lão", "Đại Trưởng Lão" },
            ["vodang"] = new[] { "Tạp Dịch Đạo Đồng", "Đạo Đồng", "Đạo Sĩ", "Chân Truyền Đạo Sĩ", "Chân Nhân", "Trưởng Lão", "Đại Trưởng Lão" },
            ["ngami"] = new[] { "Hái Thuốc Đệ Tử", "Ký Danh Đệ Tử", "Nhập Thất Đệ Tử", "Chân Truyền Đệ Tử", "Hộ Pháp", "Trưởng Lão", "Đại Trưởng Lão" },
            ["caibang"] = new[] { "Khất Nhi", "Nhất Đại Đệ Tử", "Tam Đại Đệ Tử", "Ngũ Đại Đệ Tử", "Thất Đại Đệ Tử", "Bát Đại Trưởng Lão", "Cửu Đại Trưởng Lão" },
            ["duongmon"] = new[] { "Gia Đinh Tạp Vụ", "Ngoại Đường Đệ Tử", "Nội Đường Đệ Tử", "Cơ Quan Sư", "Đường Chủ", "Trưởng Lão", "Đại Trưởng Lão" },
            ["ngudoc"] = new[] { "Tạp Dịch Nuôi Cổ", "Ngoại Đàn Đệ Tử", "Nội Đàn Đệ Tử", "Cổ Sư", "Hộ Pháp", "Trưởng Lão", "Đại Trưởng Lão" },
        };

        /// <summary>Quân hàm 6 bậc theo server JX2 (newbattles/head.lua), chung tên cho hai phe; quân hiệu là tranh quan_hieu_&lt;phe&gt;_&lt;bậc 1..6&gt;</summary>
        public static readonly string[] RANKS = { "Binh Sĩ", "Hiệu Úy", "Đô Thống", "Tiên Phong", "Tướng Quân", "Nguyên Soái" };
        /// <summary>
        /// Mốc công trạng tích lũy của quân hàm theo server JX2 (battlefield_callback.lua CalcBattleRank; chủ dự án 25/12/2026: theo server, thay
        /// mốc 500 … 40.000 duyệt ngày 20/12/2026). Server còn giới hạn mỗi phe 1 Nguyên soái, 8 Tướng quân, 10 Tiên phong theo hạng công trạng
        /// tuần; phe ở đây chỉ có người chơi nên chỉ giữ mốc, chưa làm suy giảm tuần (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 3.2)
        /// </summary>
        public static readonly double[] RANK_MARKS = { 0, 15000, 50000, 80000, 120000, 250000 };

        public const string SIDE_TONG = "tong", SIDE_LIEU = "lieu";
        public static string SideName(string side) => side == SIDE_TONG ? "Tống" : side == SIDE_LIEU ? "Liêu" : "";
        public static string RankArt(string side, int tier) => string.IsNullOrEmpty(side) ? null : "quan_hieu_" + side + "_" + (tier + 1);

        /// <summary>Bậc đang ở (0 là bậc đầu) theo bảng mốc tăng dần</summary>
        public static int TierAt(double[] marks, double pts)
        {
            int t = 0; for (int i = 1; i < marks.Length; i++) if (pts >= marks[i]) t = i; return t;
        }
        public static int FameTier(double fame) { int t = 0; for (int i = 1; i < FAME_TIERS.Length; i++) if (fame >= FAME_TIERS[i].At) t = i; return t; }
        /// <summary>Danh hiệu sư môn theo phái và điểm tích lũy; phái không có bảng (Tân Thủ) trả null</summary>
        public static string SumonTitle(string sect, double pts) { var row = SUMON_TITLES[sect]; return row == null ? null : row[TierAt(SUMON_MARKS, pts)]; }

        /// <summary>Danh hiệu chung cho phái chưa có danh hiệu riêng (phái sinh từ JX2, SkillsJx2.SECTS)</summary>
        static readonly string[] SUMON_COMMON = { "Tạp Dịch Đệ Tử", "Ký Danh Đệ Tử", "Nhập Thất Đệ Tử", "Chân Truyền Đệ Tử", "Hộ Pháp", "Trưởng Lão", "Đại Trưởng Lão" };
        static Points() { foreach (var sd in SkillsJx2.SECTS) if (SUMON_TITLES[sd.Id] == null) SUMON_TITLES[sd.Id] = SUMON_COMMON; }
    }
}
