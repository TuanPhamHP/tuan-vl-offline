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

    // PotKind: 'hp' | 'mp'
    public class PotDef
    {
        /// <summary>Tên hài hước và lời dẫn theo docs/thiet-ke/giao-dien/duoc-pham-cua-hang.md mục 4</summary>
        public string Name, Desc;
        /// <summary>Id tranh trong assets/items (bản 512 px cho thẻ, `_s` 128 px cho ô)</summary>
        public string Art;
        /// <summary>lượng hồi ngay và lượng hồi dần trong POT_HOT giây: số cố định, hoặc phần của lượng tối đa khi `pct`</summary>
        public double Now, Hot;
        public bool? Pct;
        /// <summary>giây chờ trước khi uống tiếp thuốc cùng loại</summary>
        public double Cd, Price;
        /// <summary>giải mọi trạng thái xấu</summary>
        public bool? Cleanse;
        /// <summary>tác dụng thêm trong POT_HOT giây: giảm sát thương nhận, tăng tốc đánh</summary>
        public double? Dr, Haste;
    }

    /// <summary>Kết quả potAmount</summary>
    public sealed class PotHeal { public double Now, Hot; }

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
        /// (XpBase + XpStep × k) phần kinh nghiệm cần của cấp nhân vật hiện tại, trừ vào phần đang tích, không làm tụt cấp;
        /// và tiền bằng Money × (cấp nhân vật cần)² × k / 10 Đồng. Ở cấp tối đa kinh nghiệm không tích được nên chỉ tốn tiền.
        /// </summary>
        public const double SKILL_UP_XP_BASE = 0.02, SKILL_UP_XP_STEP = 0.005, SKILL_UP_MONEY = 2;
        public static (double Xp, double Money) SkillUpCost(double k, double needLvl, double xpNeedNow)
        {
            if (k <= 1) return (0, 0);
            return (Js.Round(xpNeedNow * (SKILL_UP_XP_BASE + SKILL_UP_XP_STEP * k)), Js.Round(SKILL_UP_MONEY * needLvl * needLvl * k / 10));
        }

        /* ---------- Nhóm C: trùng sinh ---------- */
        public const double REBIRTH_LEVEL = 125, REBIRTH_START = 10;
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
        /// BOUNTY_BIG_BOX hộp nguyên liệu sự kiện, BOUNTY_BIG_TUVI điểm luyện, BOUNTY_BIG_TIEUY Điểm Tiếu Y
        /// </summary>
        public const double BOUNTY_MONEY_K = 3, BOUNTY_BIG_MONEY_K = 1.3, BOUNTY_BIG_BOX = 5, BOUNTY_BIG_TUVI = 50, BOUNTY_BIG_TIEUY = 3;
        /// <summary>
        /// Chủ dự án 28/12/2026: kinh nghiệm truy nã nhân BOUNTY_XP_K; mỗi lệnh BOUNTY_LST linh thạch, lệnh lớn thứ a (bội của BOUNTY_BIG) thay bằng
        /// max(floor(1 + a / BOUNTY_BIG_LST_DIV), BOUNTY_BIG_LST_MIN): lệnh 10 được 4, lệnh 100 được 6
        /// </summary>
        public const double BOUNTY_XP_K = 1.15, BOUNTY_LST = 2, BOUNTY_BIG_LST_DIV = 20, BOUNTY_BIG_LST_MIN = 4;
        /// <summary>Linh thạch thưởng khi trả lệnh truy nã thứ a trong ngày</summary>
        public static double BountyLsT(double a, bool big) => big ? Math.Max(Math.Floor(1 + a / BOUNTY_BIG_LST_DIV), BOUNTY_BIG_LST_MIN) : BOUNTY_LST;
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

        /* ---------- Dược phẩm ---------- */
        /// <summary>Sáu phẩm cấp, gọi tên và tô màu như phẩm chất đồ; phẩm cấp nào cũng mua được ngay từ đầu, khác nhau ở tác dụng và giá</summary>
        public static readonly string[] POT_GRADE = { "Thường", "Tốt", "Hiếm", "Cực phẩm", "Thần phẩm", "Tiên phẩm" };
        public static readonly int POT_TIERS = POT_GRADE.Length;
        /// <summary>Thời gian hồi dần, giây</summary>
        public const double POT_HOT = 5;

        /// <summary>
        /// Thường và Tốt hồi lượng cố định, rẻ, cho đầu game. Từ Hiếm trở lên hồi theo phần trăm lượng tối đa,
        /// để phái máu dày hay máu mỏng, nội lực nhiều hay ít đều thấy cùng tác dụng; giá cố định, cấp thấp thấy đắt, cấp cao thấy rẻ.
        /// Record&lt;PotKind, PotDef[]&gt;: đọc theo khóa động POTS[k].
        /// </summary>
        public static readonly JsMap<PotDef[]> POTS = new JsMap<PotDef[]>
        {
            ["hp"] = new[]
            {
                new PotDef { Name = "Bột Rắc Bừa", Desc = "Rắc lên vết thương thì cầm máu, rắc nhầm vào bát cháo thì cầm luôn cả bữa sáng.", Art = "hp1", Now = 200, Hot = 0, Cd = 6, Price = 15 },
                new PotDef { Name = "Lọ Bổ Máu Say Xỉn", Desc = "Uống vào mặt đỏ như say rượu. Có người uống ba lọ rồi hát cả đêm, chẳng ai dám bảo là tác dụng phụ.", Art = "hp2", Now = 600, Hot = 0, Cd = 6, Price = 45 },
                new PotDef { Name = "Đan Trẻ Lại Hơi Hơi", Desc = "Tên nghe như thuốc trẻ lại, thật ra chỉ vết thương được trẻ lại. Ông cụ đầu làng uống cả hũ vẫn bảy mươi tuổi.", Art = "hp3", Now = 0.25, Hot = 0.1, Pct = true, Cd = 5, Price = 160 },
                new PotDef { Name = "Đan Nghẹn Cổ", Desc = "Viên to bằng quả táo tàu. Nuốt trôi thì khỏe, nuốt không trôi thì khỏe theo kiểu khác.", Art = "hp4", Now = 0.35, Hot = 0.15, Pct = true, Cd = 5, Price = 600, Cleanse = true },
                new PotDef { Name = "Đan Chín Lần Suýt Nổ", Desc = "Luyện chín lần chín ngày. Lần thứ mười lò nổ, nên mới chỉ có chín chuyển.", Art = "hp5", Now = 0.45, Hot = 0.2, Pct = true, Cd = 4, Price = 2000, Cleanse = true },
                new PotDef { Name = "Sương Đào Chính Hãng", Desc = "Sương đọng trên đào tiên, ba trăm năm mới hứng được một giọt. Hàng ở Dược sư thì đừng hỏi hứng ở đâu.", Art = "hp6", Now = 0.6, Hot = 0.25, Pct = true, Cd = 4, Price = 6000, Cleanse = true, Dr = 0.2 },
            },
            ["mp"] = new[]
            {
                new PotDef { Name = "Bột Ngủ Gật", Desc = "Pha nước ấm, uống chậm, nhắm mắt đếm tới mười. Đếm tới ba đã ngủ là thuốc tốt.", Art = "mp1", Now = 60, Hot = 0, Cd = 6, Price = 12 },
                new PotDef { Name = "Lọ Hít Hắt Xì", Desc = "Hít một hơi thì tĩnh tâm, hít hai hơi thì hắt xì. Đừng mở nắp lúc đang đánh boss.", Art = "mp2", Now = 150, Hot = 0, Cd = 6, Price = 36 },
                new PotDef { Name = "Đan Hút Hồn Mèo", Desc = "Gom linh khí trong vòng mười bước. Con mèo nhà bên lần nào cũng uể oải khi chủ uống thuốc.", Art = "mp3", Now = 0.3, Hot = 0.1, Pct = true, Cd = 5, Price = 130 },
                new PotDef { Name = "Đan Bổ Tăng Cân", Desc = "Bồi bổ nguyên khí, bồi luôn cả cân nặng. Đệ tử Nga Mi chỉ dám uống nửa viên.", Art = "mp4", Now = 0.4, Hot = 0.15, Pct = true, Cd = 5, Price = 480, Cleanse = true },
                new PotDef { Name = "Đan Dựng Tóc Gáy", Desc = "Đan khí bốc thẳng lên đỉnh đầu. Uống xong tóc dựng như vừa bị sét đánh nhẹ.", Art = "mp5", Now = 0.5, Hot = 0.2, Pct = true, Cd = 4, Price = 1600, Cleanse = true },
                new PotDef { Name = "Nước Hồ Lạnh Run", Desc = "Nước hồ trên đỉnh núi tuyết, lạnh tới mức uống xong phải ra đòn nhanh hơn cho ấm người.", Art = "mp6", Now = 0.65, Hot = 0.25, Pct = true, Cd = 4, Price = 4800, Cleanse = true, Haste = 0.15 },
            },
        };

        /// <summary>Lượng hồi thật của một bình với lượng tối đa `max`</summary>
        public static PotHeal PotAmount(PotDef d, double max) => d.Pct == true ? new PotHeal { Now = d.Now * max, Hot = d.Hot * max } : new PotHeal { Now = d.Now, Hot = d.Hot };
        /// <summary>Bình còn đáng dùng: bình phần trăm luôn đáng; bình cố định khi hồi ngay được từ 15% lượng tối đa</summary>
        public static bool PotUseful(string k, int t, double max) => POTS[k][t].Pct == true || POTS[k][t].Now >= max * 0.15;
        /// <summary>Phẩm cấp thuốc rơi từ quái theo cấp quái; boss rơi cao hơn một bậc</summary>
        public static int PotDropTier(double lvl, bool boss) => Math.Min(POT_TIERS - 1, (lvl < 15 ? 0 : lvl < 30 ? 1 : lvl < 45 ? 2 : lvl < 70 ? 3 : lvl < 100 ? 4 : 5) + (boss ? 1 : 0));
        /// <summary>
        /// Phẩm cấp auto nên mua. Bình cố định lớn nhất mà hồi ngay không quá 45% lượng tối đa; khi bình cố định chỉ còn hồi dưới 20%
        /// thì chuyển sang Hiếm, rồi lên bậc phần trăm cao hơn khi giá mỗi bình không quá `budget`.
        /// </summary>
        public static int PotTierFor(string k, double max, double budget = 0)
        {
            var P = POTS[k]; int t = 0; for (int i = 1; i < POT_TIERS; i++) if (P[i].Pct != true && P[i].Now <= max * 0.45) t = i;
            if (P[t].Now < max * 0.2) { t = 2; for (int i = 3; i < POT_TIERS; i++) if (P[i].Price <= budget) t = i; }
            return t;
        }
        /// <summary>Phẩm cấp lúc uống: bình nhỏ nhất đang có mà hồi ngay đủ 80% lượng đã mất; không có thì bình lớn nhất đang có</summary>
        public static int PotPick(IReadOnlyList<double> have, double missing, string k, double max)
        {
            // have[i] ngoài mảng là undefined ở JS: undefined > 0 là false
            int top = -1; for (int i = 0; i < POT_TIERS; i++) if (i < have.Count && have[i] > 0) { if (PotAmount(POTS[k][i], max).Now >= missing * 0.8) return i; top = i; }
            return top;
        }
    }
}
