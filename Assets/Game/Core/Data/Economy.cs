// Port của src/data/economy.ts.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Kết quả splitMoney</summary>
    public sealed class MoneySplit { public double Vang, Bac, Dong; }

    public sealed class RepairDef
    {
        public double Base, PerLvl;
        public double[] QMul;
        public double Plus, WeaponWear, ArmorWear;
    }

    /// <summary>Kết quả rebirthCost</summary>
    public sealed class RebirthCostDef { public double Money, LsT, Core; }

    public sealed class StoneDropDef { public double Mob, Elite, BossMin, BossMax; }

    public sealed class CoreDropDef { public double MinBossLvl, Rate; }

    public sealed class MatDef { public string Name, Desc; }

    /// <summary>
    /// Một loại thuốc JX2 (settings/item/usable.txt của server, docs/thiet-ke/kinh-te.md mục 3.1). Thuốc hồi dần theo nhịp 8 khung của
    /// engine (18 khung mỗi giây, Economy.POT_TICKS nhịp mỗi giây); Cửu Chuyển hồi đầy ngay. Khóa dòng (PotKind): "hp" sinh lực, "mp" nội
    /// lực, "hm" cả hai, "cc" Cửu Chuyển
    /// </summary>
    public class PotDef
    {
        /// <summary>Tên, lời dẫn theo cột "Thuyết minh" của usable.txt; mã món JX2 (G/D/P)</summary>
        public string Name, Desc, Jx2;
        /// <summary>Tranh: ô atlas icon JX2 "jx2goods:&lt;ô&gt;" (Tools/Jx2Gen/gen_goods.py)</summary>
        public string Art;
        /// <summary>Cấp của món (cột Cấp của usable.txt): 1 tới 5, Cửu Chuyển 7</summary>
        public int Lv;
        /// <summary>Bộ thường: điểm sinh lực, nội lực hồi mỗi nhịp (state_life_restore_per8f, state_neili_restore_per8f); nội lực nhân hệ số tâm pháp</summary>
        public double Hp, Mp;
        /// <summary>Bộ PK: phần vạn lượng tối đa mỗi nhịp (state_life_per_per8f, 100 là 1%); 0 là món không có bộ PK</summary>
        public double HpP, MpP;
        /// <summary>Giây hiệu lực (cột 16)</summary>
        public double Dur;
        /// <summary>Giãn cách khi PK, giây (cột 28 chia 18 khung); 0 là không giãn cách</summary>
        public double Cd;
        /// <summary>Hồi đầy sinh lực, nội lực ngay (imme_life_percent_add 100 của Cửu Chuyển)</summary>
        public bool Full;
        /// <summary>Giá ở Dược sư (Đồng, giá tiệm 30 × 10,24); 0 là Dược sư không bán</summary>
        public double Price;
    }

    /// <summary>Tốc độ hồi thật của một bình cho một người: điểm mỗi giây, giây hiệu lực</summary>
    public struct PotRate { public double HpS, MpS, Dur; }

    /// <summary>
    /// Tiền tệ, giá dịch vụ, tỉ lệ rơi tiền và linh thạch. Xem docs/thiet-ke/kinh-te.md.
    /// Mọi con số kinh tế nằm ở đây để đổi một chỗ.
    /// </summary>
    public static class Economy
    {
        /* ---------- Tiền thường: lưu bằng Đồng ---------- */
        public const double DONG_PER_BAC = 1024, BAC_PER_VANG = 1024, DONG_PER_VANG = DONG_PER_BAC * BAC_PER_VANG;
        public static double Bac(double n) => n * DONG_PER_BAC;
        public static double Vang(double n) => n * DONG_PER_VANG;
        public static MoneySplit SplitMoney(double d)
        {
            d = Math.Max(0, Math.Floor(d));
            return new MoneySplit { Vang = Math.Floor(d / DONG_PER_VANG), Bac = Math.Floor(d / DONG_PER_BAC) % BAC_PER_VANG, Dong = d % DONG_PER_BAC };
        }

        /// <summary>
        /// Ký tự đánh dấu icon tiền trong chữ hiển thị (vùng dùng riêng của Unicode, sau dải biểu cảm 0xE000): Runtime/UI/Emo.cs gắn tranh nén
        /// vàng, nén bạc, đồng xu của JX2 vào đúng các mã này, nên chữ nào có chúng cũng hiện icon (chủ dự án 23/12/2026: bỏ hẳn chữ vàng, bạc,
        /// đồng, thay bằng icon)
        /// </summary>
        public const char COIN_VANG = '\uE100', COIN_BAC = '\uE101', COIN_DONG = '\uE102';
        /// <summary>true khi giao diện đã có tranh icon tiền (Emo.Setup bật); false thì in chữ "vàng, bạc, đồng" (sim, test, thiếu tranh)</summary>
        public static bool CoinIcons;

        /// <summary>Tiền (đồng) để hiển thị: hai bậc lớn nhất, như "3 vàng 512 bạc", "20 bạc 8 đồng"; bật CoinIcons thì số kèm icon thay chữ</summary>
        public static string Money(double d)
        {
            var m = SplitMoney(d);
            string V(double n) => Group(n) + (CoinIcons ? COIN_VANG.ToString() : " vàng");
            string B(double n) => Js.Grp(n) + (CoinIcons ? COIN_BAC.ToString() : " bạc");
            string D(double n) => Js.Grp(n) + (CoinIcons ? COIN_DONG.ToString() : " đồng");
            if (m.Vang > 0) return m.Bac > 0 ? V(m.Vang) + " " + B(m.Bac) : V(m.Vang);
            if (m.Bac > 0) return m.Dong > 0 ? B(m.Bac) + " " + D(m.Dong) : B(m.Bac);
            return D(m.Dong);
        }

        /// <summary>Số nguyên có dấu chấm ngăn nghìn như vi-VN (số vàng có thể lớn)</summary>
        static string Group(double n)
        {
            var s = Js.Num(Math.Floor(n)); var b = new System.Text.StringBuilder(s.Length + s.Length / 3);
            for (int i = 0; i < s.Length; i++) { if (i > 0 && (s.Length - i) % 3 == 0) b.Append('.'); b.Append(s[i]); }
            return b.ToString();
        }

        /* ---------- Ngày theo giờ thật GMT+7 ---------- */
        public const double TZ_OFFSET_H = 7;
        public static double DayOf(double epochMs) => Math.Floor((epochMs + TZ_OFFSET_H * 3600e3) / 86400e3);
        /// <summary>Mốc giờ cố định cho sim, để kết quả tất định. Date.UTC(2026, 0, 1, 1, 0, 0)</summary>
        public const double SIM_EPOCH = 1767229200000;

        /* ---------- Nhiệm vụ sư môn (docs/thiet-ke/nhiem-vu-v2.md mục 6) ---------- */
        /// <summary>Số việc sư môn trả được mỗi ngày (ngày theo GMT+7, DayOf), và số việc liên tiếp làm thành một vòng</summary>
        public const double SUMON_DAILY = 20, SUMON_ROUND = 10;
        /// <summary>Thưởng mỗi việc: phần kinh nghiệm của một cấp (World.XpNeed), tiền gốc cộng tiền theo cấp, điểm sư môn</summary>
        public const double SUMON_XP = 0.04, SUMON_MONEY = 30, SUMON_MONEY_LVL = 20, SUMON_PTS = 10;
        /// <summary>
        /// Kinh nghiệm theo cấp (chủ dự án 25/12/2026): tới cấp SUMON_HIGH_LVL là SUMON_XP một cấp, không dưới SUMON_XP_MIN; trên cấp đó là
        /// SUMON_XP_HIGH một cấp cộng SUMON_XP_LVL × cấp
        /// </summary>
        public const double SUMON_XP_MIN = 20000, SUMON_HIGH_LVL = 60, SUMON_XP_HIGH = 0.03, SUMON_XP_LVL = 500;
        /// <summary>Chủ dự án 28/12/2026: kinh nghiệm mỗi việc (cả việc khép vòng) nhân SUMON_XP_MUL, mỗi việc thêm SUMON_TUVI điểm luyện (không quá trần tu vi)</summary>
        public const double SUMON_XP_MUL = 3, SUMON_TUVI = 100;
        /// <summary>Việc khép vòng (việc thứ SUMON_ROUND liên tiếp): kinh nghiệm nhân lên, điểm sư môn và linh thạch cộng thêm</summary>
        public const double SUMON_ROUND_XP = 3, SUMON_ROUND_PTS = 50, SUMON_ROUND_LST = 1;
        /// <summary>Danh vọng khi khép một vòng việc sư môn (ngân sách danh vọng mỗi ngày, diem-va-tui.md mục 2.4)</summary>
        public const double SUMON_ROUND_FAME = 10;
        /// <summary>Tỉ lệ gieo loại việc: đưa thư, thu vật phẩm; phần còn lại là hạ quái</summary>
        public const double SUMON_TALK_P = 0.2, SUMON_COLLECT_P = 0.35;
        /// <summary>Số quái phải hạ, số vật phải thu và tỉ lệ rơi vật mỗi con</summary>
        public const double SUMON_KILL_MIN = 12, SUMON_KILL_MAX = 18, SUMON_COLLECT_MIN = 5, SUMON_COLLECT_MAX = 8, SUMON_DROP = 0.5;
        /// <summary>Bãi hợp cấp: không cao hơn nhân vật quá SUMON_OVER cấp, không thấp hơn quá SUMON_BELOW cấp</summary>
        public const double SUMON_OVER = 1, SUMON_BELOW = 8;
        public static double SumonXp(double lvl, double rebirth, bool round)
        {
            double need = World.XpNeed(lvl, rebirth);
            double xp = lvl > SUMON_HIGH_LVL ? need * SUMON_XP_HIGH + SUMON_XP_LVL * lvl : Math.Max(SUMON_XP_MIN, need * SUMON_XP);
            return Js.Round(xp * (round ? SUMON_ROUND_XP : 1) * SUMON_XP_MUL);
        }
        public static double SumonMoney(double lvl) => SUMON_MONEY + SUMON_MONEY_LVL * lvl;
        public static double SumonPts(bool round) => SUMON_PTS + (round ? SUMON_ROUND_PTS : 0);

        /* ---------- Nhóm A: giá cố định ---------- */
        /// <summary>Thần hành tới map không phải trấn</summary>
        public const double TRAVEL_FEE = 500;
        /// <summary>
        /// Ủy thác rời mạng: rời game lúc auto đang bật thì khi quay lại game mô phỏng thật khoảng thời gian vắng mặt (không cộng thưởng
        /// ước lượng). Vắng dưới OFFLINE_MIN giây thì bỏ qua; tối đa OFFLINE_MAX giây mỗi lần (24 giờ: có nhiều viên đan thì vắng một
        /// ngày vẫn chạy đủ). Từ 19/12/2026 thời gian chạy bù không còn miễn phí mà tiêu quỹ thời gian ủy thác (Game.SpendOffline).
        /// </summary>
        public const double OFFLINE_MIN = 60, OFFLINE_MAX = 24 * 3600;
        /// <summary>
        /// Đan ủy thác (chủ dự án đặt 19/12/2026): mua xong viên đan nằm trong hành trang; người chơi mở Túi đồ bấm "Dùng" thì mỗi viên
        /// Bạch Câu Hoàn hay Đại Bạch Câu Hoàn mới cộng OFFLINE_PILL_SECONDS giây vào quỹ thời gian ủy thác (Game.UseGoods), dùng nhiều
        /// viên thì cộng dồn. Đại Bạch Câu Hoàn cộng vào quỹ riêng, kinh nghiệm nhận trong thời gian của quỹ đó nhân OFFLINE_DAI_XP.
        /// Giá ở Data/Shops.cs.
        /// </summary>
        public const double OFFLINE_PILL_SECONDS = 8 * 3600, OFFLINE_DAI_XP = 1.5;
        /// <summary>Id món (cũng là khóa c.Mats của viên chưa dùng; viên mua ở Ngự Các khóa thêm tiền tố Shops.LOCK)</summary>
        public const string PILL = "bach_cau_hoan", PILL_DAI = "dai_bach_cau_hoan";
        /// <summary>Khóa c.Mats của hai quỹ thời gian ủy thác, tính bằng giây (quỹ thường và quỹ của Đại Bạch Câu Hoàn), để không đổi hình dạng save</summary>
        public const string OFFLINE_S = "uy_thac_s", OFFLINE_DAI_S = "uy_thac_dai_s";
        /// <summary>Quỹ của Bạch Câu Tiên Đơn (Data/MonPhoBan.cs): kinh nghiệm nhân MonPhoBan.TIEN_XP, tiêu trước hai quỹ kia</summary>
        public const string OFFLINE_TIEN_S = "uy_thac_tien_s";
        /// <summary>Hồi sinh tại chỗ: lần đầu trong ngày, mỗi lần chết sau trong cùng ngày gấp đôi</summary>
        public static readonly double REVIVE_BASE = Bac(2);
        public static double ReviveCost(double deathsToday) => REVIVE_BASE * JsMath.Pow(2, Math.Max(0, deathsToday - 1));

        /* ---------- Nhóm B: sửa đồ ---------- */
        /// <summary>
        /// Giá sửa đầy một món hỏng hoàn toàn: (base + cấp × perLvl) × hệ số phẩm chất × (1 + cấp cường hóa × plus).
        /// Sửa khi mới hỏng một phần thì rẻ hơn nhiều vì giá tăng theo bình phương phần đã hỏng.
        /// Mòn: vũ khí xét mòn nhiều nhất một lần mỗi WEAPON_WEAR_GAP giây có đòn trúng, mỗi lần weaponWear cơ hội mất 1 độ bền; mỗi đòn bị
        /// trúng, một món giáp hoặc trang sức có armorWear cơ hội. Vũ khí trước mòn theo từng mục tiêu trúng (0,006 mỗi đòn), chiêu đánh lan trúng
        /// cả bãi nên 140 độ bền cạn sau 3–5 giờ luyện công. Chủ dự án 26/12/2026: 100 độ bền phải chịu được 8 giờ đánh không nghỉ, rồi nâng
        /// khoảng xét mòn lên 3 giây; với weaponWear = 1/288 thì 100 độ bền chịu khoảng 24 giờ đánh liên tục
        /// </summary>
        public static readonly RepairDef REPAIR = new RepairDef { Base = 800, PerLvl = 240, QMul = new double[] { 1, 1.5, 2.5, 4, 6 }, Plus = 0.1, WeaponWear = 1.0 / 288, ArmorWear = 0.012 };
        /// <summary>Khoảng giây tối thiểu giữa hai lần xét mòn vũ khí, dù trong đó trúng bao nhiêu mục tiêu</summary>
        public const double WEAPON_WEAR_GAP = 3;

        /* ---------- Lên cấp chiêu kiểu mới (vo-cong.md mục 6, Cấp chiêu) ---------- */
        /// <summary>
        /// Công thức tạm, chốt bằng sim ở vòng cân bằng của Võ Đang. Học (cấp 1) miễn phí. Lên cấp k tốn kinh nghiệm bằng
        /// (XpBase + XpStep × k) phần kinh nghiệm cần của cấp nhân vật mà cấp chiêu đó yêu cầu (needLvl, chưa trùng sinh), trừ vào phần đang tích,
        /// không làm tụt cấp; và tiền bằng Money × (cấp nhân vật cần)² × k / 10 Đồng. Mỗi cấp chiêu một số cố định, không đổi theo cấp hay số lần
        /// trùng sinh của nhân vật (chủ dự án 02/01/2027; trước lấy theo cấp nhân vật hiện tại nên nhân vật cấp cao học chiêu cấp thấp tốn hàng chục
        /// triệu kinh nghiệm). maxed: nhân vật ở cấp tối đa không tích được kinh nghiệm nên chỉ tốn tiền
        /// </summary>
        public const double SKILL_UP_XP_BASE = 0.02, SKILL_UP_XP_STEP = 0.005, SKILL_UP_MONEY = 2;
        public static (double Xp, double Money) SkillUpCost(double k, double needLvl, bool maxed = false)
        {
            if (k <= 1) return (0, 0);
            double xp = maxed ? 0 : World.XpNeed(Math.Max(1, needLvl)) * (SKILL_UP_XP_BASE + SKILL_UP_XP_STEP * k);
            return (Js.Round(xp), Js.Round(SKILL_UP_MONEY * needLvl * needLvl * k / 10));
        }

        /* ---------- Nhóm C: trùng sinh ---------- */
        /// <summary>REBIRTH_LEVEL là cấp trùng sinh cao nhất; lần đầu trùng sinh ở REBIRTH_FIRST (chủ dự án chốt 02/01/2027)</summary>
        public const double REBIRTH_LEVEL = 125, REBIRTH_START = 10, REBIRTH_FIRST = 115;
        /// <summary>Cấp cần để trùng sinh khi đã trùng sinh `n` lần: lần đầu cấp 115, mỗi lần sau thêm 1 cấp, tối đa 125</summary>
        public static double RebirthLevel(double n) => Math.Min(REBIRTH_LEVEL, REBIRTH_FIRST + Math.Max(0, n));
        /// <summary>`n` là số lần đã trùng sinh</summary>
        public static RebirthCostDef RebirthCost(double n) => new RebirthCostDef { Money = Vang(2 * JsMath.Pow(n + 1, 2)), LsT = n >= 1 ? 10 * n : 0, Core = n + 1 };

        /* ---------- Rơi linh thạch và Lõi ---------- */
        public static readonly StoneDropDef STONE_DROP = new StoneDropDef { Mob = 0.003, Elite = 0.03, BossMin = 1, BossMax = 3 };
        /// <summary>
        /// Giây linh thạch rơi ra nằm trên đất (vật rơi khác 60 giây): chủ dự án 23/12/2026 giữ tỉ lệ rơi nhưng chơi tay hay bỏ sót viên hiếm
        /// </summary>
        public const double STONE_LIFE = 180;
        /// <summary>
        /// Giờ vàng linh thạch (chủ dự án 23/12/2026): mỗi ngày trong các khung giờ GMT+7 [từ, tới) này, tỉ lệ quái thường và tinh anh rơi
        /// linh thạch khóa nhân STONE_RUSH_K (boss rơi chắc 1 tới 3 viên, không đổi)
        /// </summary>
        public static readonly (int From, int To)[] STONE_RUSH = { (0, 7), (10, 11), (15, 16) };
        public const double STONE_RUSH_K = 3;
        /// <summary>Giờ trong ngày (0..23) theo GMT+7, từ đồng hồ giờ thật (ms)</summary>
        public static int HourOf(double epochMs) => (int)(Math.Floor((epochMs + TZ_OFFSET_H * 3600e3) / 3600e3) % 24 + 24) % 24;
        /// <summary>Khung giờ vàng linh thạch đang chạy lúc epochMs (chỉ số trong STONE_RUSH), −1 nếu ngoài khung</summary>
        public static int StoneRushAt(double epochMs)
        {
            int h = HourOf(epochMs);
            for (int i = 0; i < STONE_RUSH.Length; i++) if (h >= STONE_RUSH[i].From && h < STONE_RUSH[i].To) return i;
            return -1;
        }
        /// <summary>Hệ số tỉ lệ rơi linh thạch khóa từ quái lúc epochMs: STONE_RUSH_K trong giờ vàng, 1 ngoài giờ</summary>
        public static double StoneRushK(double epochMs) => StoneRushAt(epochMs) >= 0 ? STONE_RUSH_K : 1;
        /// <summary>Linh thạch khóa thưởng khi trả truy nã, trả nhiệm vụ chính</summary>
        public const double STONE_BOUNTY = 1;
        /// <summary>
        /// Truy nã (chủ dự án 25/12/2026; 26/12/2026 bỏ giới hạn số lần mỗi ngày): bộ đếm lần trong ngày (GMT+7) về 0 lúc 00:00, lệnh đang làm
        /// dở qua nửa đêm vẫn giữ và trả sau nửa đêm thì tính là lần của ngày mới. Lần thứ a là bội của BOUNTY_BIG thì phải hạ
        /// BOUNTY_BIG_KILL × a con và trả thêm BOUNTY_BIG_BAC × a bạc; lần khác hạ BOUNTY_KILL_MIN tới BOUNTY_KILL_MAX con. Kinh nghiệm
        /// bằng số con phải hạ nhân kinh nghiệm một con quái cùng cấp nhân vật (World.MobXp)
        /// </summary>
        public const double BOUNTY_BIG = 5, BOUNTY_BIG_KILL = 20, BOUNTY_BIG_BAC = 22, BOUNTY_KILL_MIN = 20, BOUNTY_KILL_MAX = 30;
        /// <summary>
        /// Chủ dự án 27/12/2026: lệnh thường nhân tiền thưởng BOUNTY_MONEY_K; lệnh lớn (bội của BOUNTY_BIG) nhân BOUNTY_BIG_MONEY_K và thêm
        /// BOUNTY_BIG_TUVI điểm luyện, BOUNTY_BIG_TIEUY Điểm Tiếu Y. Hộp nguyên liệu sự kiện (Hộp Hên Xui, cộng thẳng, không nhân BOX_MUL): lệnh
        /// thường BOUNTY_BOX, lệnh lớn BOUNTY_BIG_BOX (chủ dự án 01/01/2027: 3 và 25; trước lệnh thường 0, lệnh lớn 5)
        /// </summary>
        public const double BOUNTY_MONEY_K = 3, BOUNTY_BIG_MONEY_K = 1.3, BOUNTY_BOX = 3, BOUNTY_BIG_BOX = 25, BOUNTY_BIG_TUVI = 50, BOUNTY_BIG_TIEUY = 3;
        /// <summary>
        /// Chủ dự án 28/12/2026: kinh nghiệm truy nã nhân BOUNTY_XP_K; mỗi lệnh BOUNTY_LST linh thạch, lệnh lớn thứ a (bội của BOUNTY_BIG) thay bằng
        /// max(floor(1 + a / BOUNTY_BIG_LST_DIV), BOUNTY_BIG_LST_MIN): lệnh 10 được 4, lệnh 100 được 6
        /// </summary>
        public const double BOUNTY_XP_K = 1.15, BOUNTY_LST = 2, BOUNTY_BIG_LST_DIV = 20, BOUNTY_BIG_LST_MIN = 4;
        /// <summary>Linh thạch thưởng khi trả lệnh truy nã thứ a trong ngày</summary>
        public static double BountyLsT(double a, bool big) => big ? Math.Max(Math.Floor(1 + a / BOUNTY_BIG_LST_DIV), BOUNTY_BIG_LST_MIN) : BOUNTY_LST;
        /// <summary>
        /// Chủ dự án chốt 29/12/2026: mỗi lệnh truy nã quái cộng BOUNTY_FAME danh vọng, lệnh lớn (bội của BOUNTY_BIG) cộng BOUNTY_BIG_FAME thay cho
        /// BOUNTY_FAME. Truy nã sát thủ không đổi
        /// </summary>
        public const double BOUNTY_FAME = 1, BOUNTY_BIG_FAME = 3;
        /// <summary>
        /// Chủ dự án chốt 31/12/2026: mỗi lệnh truy nã quái thêm BOUNTY_XP_PCT kinh nghiệm của cấp đang đứng, lệnh lớn (bội của BOUNTY_BIG)
        /// thêm BOUNTY_BIG_XP_PCT thay cho BOUNTY_XP_PCT; cộng ngoài phần theo số quái. Cấp tối đa thì không có
        /// </summary>
        public const double BOUNTY_XP_PCT = 0.01, BOUNTY_BIG_XP_PCT = 0.03;
        /// <summary>Khóa trong c.Mats (không đổi hình dạng save): ngày GMT+7 của bộ đếm, số lần đã trả hôm đó, thứ tự trong ngày của truy nã đang nhận</summary>
        public const string K_BOUNTY_DAY = "truy_na_ngay", K_BOUNTY_N = "truy_na_lan", K_BOUNTY_NTH = "truy_na_thu";
        public static double StoneQuest(double questIdx) => 2 + Math.Floor(questIdx / 3);
        /// <summary>Lõi Luân Hồi chỉ rơi từ boss từ cấp này trở lên</summary>
        public static readonly CoreDropDef CORE_DROP = new CoreDropDef { MinBossLvl = 100, Rate = 0.03 };

        /* ---------- Vật phẩm xếp chồng ---------- */
        public static readonly JsMap<MatDef> MATS = new JsMap<MatDef>
        {
            ["loiLuanHoi"] = new MatDef { Name = "Lõi Luân Hồi", Desc = "Cần để trùng sinh. Rơi ngẫu nhiên từ boss cấp 100 trở lên." },
            ["loiTaiThiet"] = new MatDef { Name = "Lõi Tái Thiết", Desc = "Tẩy toàn bộ điểm tiềm năng khi chưa trùng sinh." },
        };

        /* ---------- Dược phẩm (thuốc JX2, chủ dự án chốt 29/12/2026; docs/thiet-ke/kinh-te.md mục 3.1) ---------- */
        /// <summary>Bốn dòng thuốc: sinh lực, nội lực, cả hai (mỗi dòng năm cấp), Cửu Chuyển (một bình)</summary>
        public static readonly string[] POT_KINDS = { "hp", "mp", "hm", "cc" };
        /// <summary>Số cấp tối đa của một dòng (dòng Cửu Chuyển chỉ có một bình)</summary>
        public const int POT_TIERS = 5;
        /// <summary>Số nhịp hồi mỗi giây: engine chạy 18 khung mỗi giây, mỗi nhịp 8 khung (state_*_per8f, sl_medicine_head.lua dòng 4–20)</summary>
        public const double POT_TICKS = 18.0 / 8;
        /// <summary>Giá Dược sư bằng giá tiệm 30 của JX2 (đồng) nhân hệ số này, như mọi tiệm JX2 của game (Jx2Shops.cs)</summary>
        public const double POT_PRICE_K = 10.24;
        /// <summary>Trần kéo dài thời gian thương dược từ dòng đồ (Stats.PotDur): gấp đôi thời gian [Đ]</summary>
        public const double POT_DUR_MAX = 1;
        static double JxPrice(double dong) => Math.Round(dong * POT_PRICE_K);
        /// <summary>Ô atlas jx2goods đầu tiên của 16 bình (gen_goods.py POT_FIRST_CELL): sinh lực, nội lực, cả hai theo cấp rồi Cửu Chuyển</summary>
        public const int POT_CELL = 750;
        static string Cell(int i) => "jx2goods:" + (POT_CELL + i);

        /// <summary>
        /// Bảng thuốc theo usable.txt của server (dòng 50–64, 80): trị mỗi nhịp, giây hiệu lực, bộ PK, giãn cách cột 28 (3240 khung là 180
        /// giây, 1080 là 60 giây), giá tiệm 30 (Chủ tiệm thuốc). Đọc theo khóa động POTS[k][t], t là cấp − 1
        /// </summary>
        public static readonly JsMap<PotDef[]> POTS = new JsMap<PotDef[]>
        {
            ["hp"] = new[]
            {
                new PotDef { Name = "Kim Sáng Tán", Jx2 = "1/0/2", Lv = 1, Hp = 15, Dur = 20, Price = JxPrice(100), Art = Cell(0), Desc = "Đơn dược thông thường dùng để trị vết thương nhẹ." },
                new PotDef { Name = "Chỉ Huyết Tán", Jx2 = "1/0/3", Lv = 2, Hp = 40, Dur = 20, Price = JxPrice(300), Art = Cell(1), Desc = "Đơn dược thông thường dùng để trị vết thương nhẹ." },
                new PotDef { Name = "Bạch Vân Tán", Jx2 = "1/0/4", Lv = 3, Hp = 75, HpP = 300, Dur = 20, Cd = 180, Price = JxPrice(720), Art = Cell(2), Desc = "Được tinh chế từ thảo dược vùng Trung Nguyên và nguồn nước suối tinh khiết, trị thương hữu hiệu." },
                new PotDef { Name = "Thiên Hương Cẩm Tục", Jx2 = "1/0/5", Lv = 4, Hp = 600, HpP = 500, Dur = 10, Cd = 180, Price = JxPrice(25000), Art = Cell(3), Desc = "Đệ tử Nga My luôn đem bên mình, nhanh chóng phục hồi vết thương." },
                new PotDef { Name = "Hắc Ngọc Đoạn Tục Cao", Jx2 = "1/0/6", Lv = 5, Hp = 1000, HpP = 1000, Dur = 5, Cd = 180, Price = JxPrice(30000), Art = Cell(4), Desc = "Thánh dược, tương truyền được mang từ Tây Vực vào Trung Nguyên, phục hồi vết thương cực kỳ hữu hiệu." },
            },
            ["mp"] = new[]
            {
                new PotDef { Name = "Tiểu Hoàn Đơn", Jx2 = "1/0/7", Lv = 1, Mp = 1, Dur = 10, Price = JxPrice(100), Art = Cell(5), Desc = "Đơn dược thông thường, có thể phục hồi nội lực, rất dễ mua." },
                new PotDef { Name = "Hoàn Dương Đơn", Jx2 = "1/0/8", Lv = 2, Mp = 1, Dur = 20, Price = JxPrice(200), Art = Cell(6), Desc = "Đơn dược thông thường, có thể tăng công lực." },
                new PotDef { Name = "Đại Hoàn Đơn", Jx2 = "1/0/9", Lv = 3, Mp = 1, MpP = 300, Dur = 30, Cd = 60, Price = JxPrice(700), Art = Cell(7), Desc = "Tăng công lực, nhanh chóng phục hồi nội lực." },
                new PotDef { Name = "Nhất Nguyên Phục Thủy Đơn", Jx2 = "1/0/10", Lv = 4, Mp = 4, MpP = 500, Dur = 10, Cd = 60, Price = JxPrice(23000), Art = Cell(8), Desc = "Nhanh chóng phục hồi nội lực." },
                new PotDef { Name = "Vạn Vật Quy Nguyên Đơn", Jx2 = "1/0/11", Lv = 5, Mp = 10, MpP = 1000, Dur = 5, Cd = 60, Price = JxPrice(28000), Art = Cell(9), Desc = "Nhanh chóng phục hồi nội lực." },
            },
            ["hm"] = new[]
            {
                new PotDef { Name = "Thanh Tâm Tán", Jx2 = "1/0/12", Lv = 1, Hp = 30, Mp = 1, Dur = 10, Price = JxPrice(240), Art = Cell(10), Desc = "Đơn dược thông dụng, có thể đem theo bên mình để trị thương và phục hồi nội lực." },
                new PotDef { Name = "Ích Khí Tán", Jx2 = "1/0/13", Lv = 2, Hp = 40, Mp = 1, Dur = 20, Price = JxPrice(480), Art = Cell(11), Desc = "Cầm máu và chữa lành vết thương cực kỳ hữu hiệu." },
                new PotDef { Name = "Ngọc Linh Tán", Jx2 = "1/0/14", Lv = 3, Hp = 75, Mp = 2, HpP = 300, MpP = 300, Dur = 20, Cd = 180, Price = JxPrice(800), Art = Cell(12), Desc = "Thuốc hay do Bách Thảo đường chế, có thể trị thương phục hồi nội lực." },
                new PotDef { Name = "Ngũ Hoa Ngọc Lộ Hoàn", Jx2 = "1/0/15", Lv = 4, Hp = 300, Mp = 4, HpP = 500, MpP = 500, Dur = 10, Cd = 180, Price = JxPrice(30000), Art = Cell(13), Desc = "Nhanh chóng phục hồi sinh lực và nội lực." },
                new PotDef { Name = "Sinh Sinh Hóa Tán", Jx2 = "1/0/16", Lv = 5, Hp = 500, Mp = 5, HpP = 800, MpP = 800, Dur = 10, Cd = 180, Price = JxPrice(35000), Art = Cell(14), Desc = "Nhanh chóng phục hồi sinh lực và nội lực." },
            },
            // Cửu Chuyển: hồi ngay toàn bộ sinh lực, nội lực ở cả hai bộ; Dược sư không bán (Ngự Các bán Bao Cửu Chuyển 100 viên, Data/PotBags.cs)
            ["cc"] = new[]
            {
                new PotDef { Name = "Cửu Chuyển Hoàn Hồn Đan", Jx2 = "1/0/32", Lv = 7, Full = true, Cd = 180, Art = Cell(15), Desc = "Thần dược, bất luận mắc bệnh gì đều có thể lập tức khỏi bệnh. Dùng là hồi phục toàn bộ nội lực, sinh lực." },
            },
        };
        /// <summary>Tên dòng thuốc hiện trên thẻ, quầy</summary>
        public static readonly JsMap<string> POT_KIND_NAME = new JsMap<string> { ["hp"] = "Thuốc sinh lực", ["mp"] = "Thuốc nội lực", ["hm"] = "Thuốc sinh lực và nội lực", ["cc"] = "Thần dược" };
        /// <summary>Số thứ tự của dòng trong POT_KINDS; dòng lạ trả −1</summary>
        public static int PotKindIx(string k) => k == "hp" ? 0 : k == "mp" ? 1 : k == "hm" ? 2 : k == "cc" ? 3 : -1;
        /// <summary>Số cấp của dòng k (0 nếu dòng lạ)</summary>
        public static int PotTiers(string k) => POTS[k]?.Length ?? 0;
        /// <summary>Bình dòng k cấp t + 1; ngoài bảng thì null</summary>
        public static PotDef Pot(string k, int t) { var r = k == null ? null : POTS[k]; return r != null && t >= 0 && t < r.Length ? r[t] : null; }
        /// <summary>Bán bình thuốc cho tiệm ở Túi đồ được chừng này phần giá Dược sư (chủ dự án chốt 31/12/2026: nửa giá)</summary>
        public const double POT_SELL_K = 0.5;
        /// <summary>Tiền bán một bình dòng k cấp t + 1 (làm tròn xuống); bình không bán ở Dược sư (Cửu Chuyển) thì 0, không bán được</summary>
        public static double PotSellPrice(string k, int t) { var d = Pot(k, t); return d == null || !(d.Price > 0) ? 0 : Math.Floor(d.Price * POT_SELL_K); }
        /// <summary>Màu phẩm chất của bình (Theme.QHex, Items.POT_COLOR): cấp 1 tới 5 là 0 tới 4, Cửu Chuyển là 5</summary>
        public static int PotQ(string k, int t) => k == "cc" ? 5 : Math.Max(0, Math.Min(4, t));
        /// <summary>Chữ cấp hiện trên thẻ: "Cấp 1" … "Cấp 5", Cửu Chuyển "Cấp 7"</summary>
        public static string PotGrade(string k, int t) => "Cấp " + (Pot(k, t)?.Lv ?? t + 1);
        /// <summary>Bình có hồi sinh lực không (đếm vào số bình sinh lực mỗi trận lôi đài, nút thuốc sinh lực)</summary>
        public static bool PotHealsHp(PotDef d) => d != null && (d.Full || d.Hp > 0 || d.HpP > 0);
        public static bool PotHealsMp(PotDef d) => d != null && (d.Full || d.Mp > 0 || d.MpP > 0);

        /// <summary>
        /// Hệ số thuốc nội lực theo tâm pháp nền của hệ phái: state_medica_neili_effect_add của server/script/skill/&lt;hệ phái&gt;/&lt;tâm
        /// pháp&gt;.lua (trị là %, cùng một trị từ cấp 1); hệ không có dòng này (Thiếu Lâm Tục Gia, Cái Bang Tĩnh Y, Dương Môn, Tân Thủ) giữ gấp 1
        /// </summary>
        public static readonly JsMap<double> MED_NEILI = new JsMap<double>
        {
            ["jx3"] = 2400, ["daogia"] = 2400, ["jx23"] = 2400, ["votong"] = 1700, ["jx8"] = 1700, ["jx21"] = 1400, ["jx27"] = 1000,
            ["jx9"] = 900, ["jx29"] = 900, ["jx20"] = 200, ["jx31"] = 200, ["jx32"] = 200,
            ["jx6"] = 100, ["jx12"] = 100, ["jx15"] = 100, ["jx30"] = 100, ["jx26"] = 100, ["jx25"] = 100,
        };
        /// <summary>Hệ số nhân điểm nội lực của thuốc (bộ thường) cho nhánh branch: 1 + trị/100 [Đ: không xét đã học tâm pháp nền]</summary>
        public static double MpPotK(string branch) => 1 + (string.IsNullOrEmpty(branch) ? 0 : MED_NEILI[branch]) / 100;

        /// <summary>
        /// Tốc độ hồi của bình d cho người có lượng tối đa hpMax, mpMax. Đang PK (lôi đài, bật PK, chiến trường) mà món có bộ PK thì hồi theo
        /// phần trăm lượng tối đa (cặp 3–4 của usable.txt); còn lại hồi theo điểm, nội lực nhân hệ số tâm pháp mpK [Đ: bộ PK không nhân hệ số]
        /// </summary>
        public static PotRate PotRates(PotDef d, bool pk, double hpMax, double mpMax, double mpK)
        {
            if (d == null || d.Full) return new PotRate();
            bool usePk = pk && (d.HpP > 0 || d.MpP > 0);
            return usePk
                ? new PotRate { HpS = d.HpP / 10000 * hpMax * POT_TICKS, MpS = d.MpP / 10000 * mpMax * POT_TICKS, Dur = d.Dur }
                : new PotRate { HpS = d.Hp * POT_TICKS, MpS = d.Mp * mpK * POT_TICKS, Dur = d.Dur };
        }
        /// <summary>Tổng sinh lực, nội lực một bình hồi được (Cửu Chuyển: đúng phần đang thiếu tính bằng lượng tối đa)</summary>
        public static (double Hp, double Mp) PotTotal(PotDef d, bool pk, double hpMax, double mpMax, double mpK)
        {
            if (d == null) return (0, 0);
            if (d.Full) return (hpMax, mpMax);
            var r = PotRates(d, pk, hpMax, mpMax, mpK); return (r.HpS * r.Dur, r.MpS * r.Dur);
        }
        /// <summary>
        /// Cấp bình (t, 0 tới 4) của người chơi ảo, đồng đội cấp lvl: bình như người cùng cấp hay mua [Đ]. Thưởng nhiệm vụ dùng PotQuestT
        /// </summary>
        public static int PotLvFor(double lvl) => lvl < 20 ? 0 : lvl < 40 ? 1 : lvl < 60 ? 2 : lvl < 80 ? 3 : 4;
        /// <summary>Cấp bình sinh lực thưởng khi trả nhiệm vụ (QuestDef.Pots): Kim Sáng dưới cấp 20, Chỉ Huyết dưới 40, còn lại Bạch Vân [Đ]</summary>
        public static int PotQuestT(double lvl) => Math.Min(2, PotLvFor(lvl));
    }
}
