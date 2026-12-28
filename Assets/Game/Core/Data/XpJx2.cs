// Kinh nghiệm lên cấp 70 tới 99 theo server JX2 (docs/thiet-ke/kinh-nghiem-cap-jx2.md, chủ dự án 28/12/2026: "game đang để kinh nghiệm
// lên cấp quá thấp"). Nguồn: settings/uplevel.txt cột "Kinh nghiệm thăng cấp nhân vật chưa chuyển sinh"; dòng cấp L là kinh nghiệm để từ
// cấp L − 1 lên L (script/online/abluemoon/abluemoon_npc.lua hỏi "cấp L lên L + 1 cần bao nhiêu" và đọc dòng L + 1; zgc_public_fun.lua,
// worldcup06/mrfootball_npc.lua cũng đọc dòng cấp + 1). Kinh nghiệm hạ quái từ cấp 70 theo settings/npcs.txt (bảng sinh XpJx2Mob, chủ dự án
// 28/12/2026 lúc 11:40). Lớp này chỉ là dữ liệu, không tham chiếu World hay QuestsV2 để cả hai cùng dùng được mà không vướng vòng khởi tạo tĩnh.
using System;

namespace LacKiem.Data
{
    public static class XpJx2
    {
        /// <summary>Cấp đầu và cấp cuối lấy số server</summary>
        public const int FROM = 70, TO = 99;
        /// <summary>
        /// NEED[i]: kinh nghiệm để qua cấp FROM + i (từ FROM + i lên FROM + i + 1), tức uplevel.txt dòng cấp FROM + i + 1. Cấp 96, 97, 98 cùng
        /// 1.950.000.000 như server; cấp 99 lấy dòng cấp 100 (2.000.000.000) vì engine dừng ở 99 còn game lên tới 125 [Đ]
        /// </summary>
        public static readonly double[] NEED =
        {
            12710867, 16524127, 21481365, 27925775, 37699796, 50894725, 68707878, 92755636, 125220108, 169047146,
            196094689, 227469839, 263865014, 306083416, 355056762, 411865844, 477764379, 554206680, 642879749, 745740509,
            857601585, 986241823, 1134178096, 1304304811, 1499950532, 1724943112, 1950000000, 1950000000, 1950000000, 2000000000,
        };

        /// <summary>
        /// Kinh nghiệm để qua cấp l (chưa nhân hệ số trùng sinh). Dưới FROM giữ đường cong cũ `old`; FROM tới TO theo server; trên TO server không
        /// có số nên giữ dáng đường cong cũ, neo ở cấp TO: NEED[TO] × old(l) / old(TO) [Đ]
        /// </summary>
        public static double Apply(double l, Func<double, double> old)
        {
            if (l < FROM) return old(l);
            if (l <= TO) return NEED[(int)Math.Floor(l) - FROM];
            return NEED[TO - FROM] * old(l) / old(TO);
        }

        /* ---------- Kinh nghiệm hạ quái từ cấp FROM (chủ dự án 28/12/2026; tài liệu mục 7) ---------- */
        /// <summary>Quái lệch cấp mẫu server quá chừng này thì không lấy kinh nghiệm của mẫu mà theo đường thẳng MobAt</summary>
        public const double MOB_LV_GAP = 2;
        /// <summary>
        /// Kinh nghiệm một con quái thường cấp l (từ FROM) khi không khớp mẫu: đường thẳng của các mẫu quái server cấp 60 tới 99
        /// (XpJx2Mob.A + B × cấp, cấp 70 khoảng 964, cấp 99 khoảng 1.533); trên 99 server không có quái nên kéo dài đường thẳng [Đ]
        /// </summary>
        public static double MobAt(double l) => XpJx2Mob.A + XpJx2Mob.B * l;
        /// <summary>
        /// Kinh nghiệm gốc khi hạ quái mẫu `id` cấp l (từ FROM), chưa nhân MobDef.Xp, tinh anh, chênh cấp: quái thường có mẫu server
        /// (XpJx2Mob.MOB, "Trị kinh nghiệm 1" của npcs.txt) cấp lệch không quá MOB_LV_GAP thì lấy đúng số của mẫu; trùm và quái khác theo MobAt
        /// </summary>
        public static double MobOf(string id, bool boss, double l) =>
            !boss && id != null && XpJx2Mob.MOB.TryGetValue(id, out var v) && Math.Abs(v[0] - l) <= MOB_LV_GAP && v[1] > 0 ? v[1] : MobAt(l);

        /* ---------- Giảm kinh nghiệm khi người chơi cao cấp hơn quái (chủ dự án 28/12/2026; tài liệu mục 7) ---------- */
        /// <summary>
        /// Người chơi cao hơn quái quá GAP_FREE cấp thì mỗi cấp vượt mất GAP_STEP, không dưới GAP_MIN. Quái từ FROM dùng ngưỡng GAP_FREE_70 vì
        /// kinh nghiệm quái server ở dải này gần như phẳng theo cấp. Công thức của engine chưa đọc được nên đây là luật của game [Đ]
        /// </summary>
        public const double GAP_FREE = 5, GAP_FREE_70 = 10, GAP_STEP = 0.11, GAP_MIN = 0.08;
        /// <summary>Hệ số kinh nghiệm khi người chơi cấp pl hạ quái cấp ml; quái cao hơn người chơi không được cộng thêm</summary>
        public static double GapK(double pl, double ml)
        {
            double free = ml >= FROM ? GAP_FREE_70 : GAP_FREE, over = pl - ml;
            return over > free ? Math.Max(GAP_MIN, 1 - (over - free) * GAP_STEP) : 1;
        }
    }
}
