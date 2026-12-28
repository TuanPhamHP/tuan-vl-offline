// Luật và số của thú cưỡi theo JX2 server (docs/thiet-ke/thu-cuoi.md); bảng thú cưỡi gốc sinh ở Mounts.cs bởi Tools/Jx2Gen/gen_horses.py.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Sim;

namespace LacKiem.Data
{
    /// <summary>Số của luật lên ngựa (engine SO2GameSvrD hàm 0x5bade0, docs/thiet-ke/thu-cuoi.md mục 3.1)</summary>
    public static class MountRules
    {
        /// <summary>Thời gian lên ngựa = MOUNT_FRAMES / (100 + state_mounting_speed_add) khung (tối thiểu 1) ở 18 khung mỗi giây</summary>
        public const double MOUNT_FRAMES = 9000;
        /// <summary>Thể lực dưới phần này của thể lực tối đa thì không lên, xuống ngựa được (engine so với 10%) [Đ nghĩa]</summary>
        public const double TIRED = 0.1;
        /// <summary>Chiêu cộng tốc lên ngựa: Dương Gia Thương Tâm Pháp (720), Dương Gia Cung Tâm Pháp (733)</summary>
        public static readonly string[] MOUNT_SPEED_SKILLS = { "jx720", "jx733" };
        /// <summary>state_mounting_speed_add của 720, 733 theo cấp 1..10 (timeline server route-17, route-18: 100 → 400)</summary>
        public static readonly double[] MOUNT_SPEED_LV = { 100, 130, 160, 200, 230, 260, 300, 330, 360, 400 };
        /// <summary>
        /// Mòn ngựa (abrade_rate.ini [Defend] Horse=160, [Move] Horse=200): trọng số đọc là phần trăm nghìn [Đ: chưa đọc được hàm dùng bảng
        /// của engine; bản VN đã tắt NPC cho ngựa ăn nên ngựa không thể mòn nhanh]. Bị đánh trúng khi cưỡi: 0,16% mất 1 độ bền mỗi đòn; di
        /// chuyển trên lưng ngựa: 0,2% mỗi giây. Chiến mã sơ cấp 50 độ bền chạy liên tục khoảng 7 giờ
        /// </summary>
        public const double WEAR_HIT = 160 / 100000.0, WEAR_MOVE = 200 / 100000.0;
        /// <summary>
        /// Ngựa còn độ bền × 100 / tối đa ≤ 10 (phép chia số nguyên của engine) thì tự xuống ngựa và dòng ngựa thôi tác dụng, không lên lại
        /// được tới khi cho ăn (SO2GameSvrD: sau mỗi lần xét mòn gửi lệnh 0x10, đoạn kiểm mỗi khung 0x5be4a2–0x5be528 tắt trạng thái cưỡi
        /// rồi gỡ thuộc tính ngựa; docs/thiet-ke/thu-cuoi.md mục 12.4)
        /// </summary>
        public const double TIRED_PCT = 10;
        /// <summary>Ngựa mệt theo luật engine: độ bền cur trên tối đa max còn ≤ TIRED_PCT phần trăm (phần nguyên)</summary>
        public static bool Tired(double cur, double max) => max > 0 && System.Math.Floor(System.Math.Max(0, cur) * 100 / max) <= TIRED_PCT;
        /// <summary>
        /// Chiến Tượng Nguyên Soái (0/105/30033) theo bản VN: NPC Dạ Thảo (online/viet_event/200908/yecao/npc_yecao.lua 940–975) đổi 200.000
        /// điểm tích lũy chiến trường cộng 2.400 xu vật phẩm, hạn 90 ngày; game bày ở NPC báo danh chiến trường, xu quy linh thạch như Ngự Các
        /// (× 2), đổi cũng xét điều kiện cưỡi của zhanxiang.lua (quân hàm Nguyên Soái, 250.000 công trạng) để không đổi về con không cưỡi được [Đ]
        /// </summary>
        public const string CHIEN_TUONG = "ma30033";
        public const double CT_PTS = 200000, CT_XU = 2400, CT_DAYS = 90;
        /// <summary>Giá linh thạch của Chiến Tượng (xu × 2 như Shops.LsTOf)</summary>
        public static double CtLsT => CT_XU * 2;
        /// <summary>Ngựa nhận khi chuyển sinh (ksgvn/define/define_reborn.lua): lần 1–3 Niên thú, 4–5 Bạch Hổ, 6 Hắc Hổ, 7 Thiếu Dương Thất Tinh
        /// Kiếm, 8 Văn Sử Thất Quân Kiếm, 9 Long Mã, 10 Cửu Vĩ Tuyết Hồ; mỗi con 30 ngày. Trùng sinh của game ứng với chuyển sinh [Đ]</summary>
        public static readonly string[] REBIRTH_HORSE = { "ma33", "ma33", "ma33", "ma30009", "ma30009", "ma30011", "ma10107", "ma10108", "ma30056", "ma163" };
        public const double REBIRTH_HORSE_DAYS = 30;
        /// <summary>Ngựa của lần chuyển sinh thứ n (1..10); ngoài bảng thì null</summary>
        public static string RebirthHorse(double n) => n >= 1 && n <= REBIRTH_HORSE.Length ? REBIRTH_HORSE[(int)n - 1] : null;
        /// <summary>Dương Gia Ngự Mã Thuật (723, bị động, horse_limit 2): phòng ngự khi cưỡi theo bậc ngựa, chính xác 5% chỉ khi cưỡi</summary>
        public const string HORSE_SKILL = "jx723";
        /// <summary>state_horse_armor_add và state_horse_armor_add_lvl_enhance (chia 100, nhân bậc ngựa) của 723 cấp 1..8 (timeline server route-17)</summary>
        public static readonly double[] HORSE_ARMOR = { 5, 7, 9, 11, 13, 15, 17, 20 }, HORSE_ARMOR_LV = { 80, 140, 200, 260, 320, 380, 440, 500 };
        /// <summary>Hộ giáp cộng khi cưỡi con bậc tier với Ngự Mã Thuật cấp lv (cấp 8, ngựa bậc 9: 20 + 5 × 9 = 65)</summary>
        public static double HorseArmor(double lv, double tier)
        {
            if (!(lv >= 1)) return 0; int k = (int)System.Math.Min(HORSE_ARMOR.Length, System.Math.Floor(lv)) - 1;
            return HORSE_ARMOR[k] + HORSE_ARMOR_LV[k] / 100 * System.Math.Max(1, tier);
        }
        /// <summary>Tốc lên ngựa của tâm pháp sd ở cấp lv (cấp vượt bảng lấy mốc cuối)</summary>
        public static double MountSpeedAt(SkillDef sd, double lv) => lv < 1 ? 0 : MOUNT_SPEED_LV[(int)System.Math.Min(MOUNT_SPEED_LV.Length, System.Math.Floor(lv)) - 1];
    }

    public static partial class Mounts
    {
        static Dictionary<string, MountDef> byId;

        /// <summary>Ngựa theo id; id lạ hoặc rỗng thì null. Bảng tra dựng lần đầu gọi (không phụ thuộc thứ tự khởi tạo của hai tệp partial)</summary>
        public static MountDef Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (byId == null)
            {
                var d = new Dictionary<string, MountDef>();
                foreach (var m in ALL) d[m.Id] = m;
                byId = d;
            }
            return byId.TryGetValue(id, out var r) ? r : null;
        }

        /// <summary>Hiệu ứng tốc chạy của engine (dòng 101, 403, 404): cộng vào phần trăm tốc chạy, ngoài trần Attrs.CAPS.Speed (mục 2.2)</summary>
        public const string MOVE = "state_move_speed_percent_add";

        /// <summary>Trị hiện của dòng r ở cấp lv (a + (lv − 1)·b chia 10 như engine chia trị trên đồ, Jx2Attrs.RAW_DIV)</summary>
        public static double RowVal(MountRow r, double lv) => r == null ? 0 : (r.A + (System.Math.Max(1, lv) - 1) * r.B) / Jx2Attrs.RAW_DIV;
        /// <summary>Tách "mã dòng:cấp"; sai dạng thì false</summary>
        public static bool SplitLine(string s, out MountRow r, out double lv)
        {
            r = null; lv = 0; if (string.IsNullOrEmpty(s)) return false;
            int k = s.IndexOf(':'); string id = k < 0 ? s : s.Substring(0, k);
            if (!ROWS.TryGetValue(id, out r)) return false;
            lv = k < 0 ? 1 : Js.ParseFloat(s.Substring(k + 1)); if (!(lv >= 1 && lv <= 10)) lv = 1;
            return true;
        }
        /// <summary>Phần tốc chạy của một dòng (0 nếu dòng không phải tốc chạy)</summary>
        public static double LineSpeed(string s) => SplitLine(s, out var r, out var lv) && r.Magic == MOVE ? RowVal(r, lv) / 100 : 0;

        /// <summary>
        /// Dòng khác tốc chạy của danh sách dòng ("mã:cấp") quy về khóa chỉ số game qua Jx2Attrs.MAGIC như dòng đồ, trị đúng bảng server
        /// (khóa phần trăm chia thêm 100); hiệu ứng game chưa có thì bỏ. Có tác dụng khi đang cưỡi (Chars.CalcStats)
        /// </summary>
        public static List<Affix> Live(IList<string> lines, List<Affix> into = null)
        {
            var res = into ?? new List<Affix>(); if (lines == null) return res;
            foreach (var s in lines)
            {
                if (!SplitLine(s, out var r, out var lv) || r.Magic == MOVE) continue;
                if (!Jx2Attrs.MagicKey(r.Magic, out var key, out var m)) continue;
                bool pct = Jx2Attrs.CURVE.TryGetValue(key, out var kd) && kd.Pct;
                double v = RowVal(r, lv) * m / (pct ? 100 : 1);
                res.Add(new Affix { K = key, V = v, J = null, L = lv });
            }
            return res;
        }
        static readonly Dictionary<string, Affix[]> liveOf = new Dictionary<string, Affix[]>();
        /// <summary>Dòng gốc có tác dụng của con d (đệm sẵn, CalcStats đọc không cấp phát)</summary>
        public static Affix[] LiveBase(MountDef d)
        {
            if (d == null) return NONE;
            if (!liveOf.TryGetValue(d.Id, out var a)) liveOf[d.Id] = a = Live(d.Base).ToArray();
            return a;
        }
        static readonly Affix[] NONE = new Affix[0];

        /// <summary>Chữ của một dòng "mã:cấp" theo lời gốc JX2 ("Tốc độ di chuyển 20%", "Chính xác +100")</summary>
        public static string LineText(string s)
        {
            if (!SplitLine(s, out var r, out var lv)) return null;
            string v = Js.Num(RowVal(r, lv)), t = r.Text ?? r.Magic;
            return t.Contains("/1") ? t.Replace("/1", " " + v).Replace("  ", " ") : t + " " + v;
        }

        /// <summary>
        /// Ngựa nhận khi bái sư (JX2: Dương Tông Bảo, Mục Quế Anh gọi AddItem(0,105,10,1) lúc nhập hệ phái Dương Môn, docs/thiet-ke/thu-cuoi.md
        /// mục 4). Thay bảng tặng theo cấp cũ (LADDER 10/22/23/24): Chiến mã cao cấp, Tướng quân chiến mã mua ở quầy chiến mã Dương Môn
        /// </summary>
        static readonly Dictionary<string, string[]> JOIN = new Dictionary<string, string[]>
        {
            ["duonggia"] = new[] { "ma10" },
        };
        /// <summary>Ngựa phái tặng lúc bái sư; phái không có thì null</summary>
        public static string[] LadderOf(string sect) => sect != null && JOIN.TryGetValue(sect, out var l) ? l : null;

        /// <summary>Quân hàm, công trạng Chiến Tượng đòi (zhanxiang.lua: quân hàm 6 Nguyên Soái, công trạng 250.000)</summary>
        public const double NEED_RANK = 6, NEED_MERIT = 250000;
        /// <summary>Vì sao nhân vật c chưa cưỡi được con này (phái, cấp, điều kiện mặc theo script); null là cưỡi được</summary>
        public static string UseWhy(MountDef d, Char c)
        {
            if (d == null) return "Không có thú cưỡi này.";
            if (d.Sect != null && d.Sect != c.Sect) return "Chỉ đệ tử " + (Skills.SECTS[d.Sect]?.Name ?? d.Sect) + " cưỡi được.";
            if (c.Lvl < d.Lvl) return "Cần đạt cấp " + Js.Grp(d.Lvl) + ".";
            // silingmount.lua: "Nhân vật đã chuyển sinh mới có thể sử dụng" (trùng sinh của game ứng với chuyển sinh)
            if (d.Need == "rebirth" && !(c.Rebirth >= 1)) return "Nhân vật đã chuyển sinh mới có thể sử dụng.";
            // zhanxiang.lua: quân hàm Nguyên Soái và 250.000 công trạng
            if (d.Need == "nguyensoai" && (Chars.RankOf(c) < NEED_RANK || c.Merit < NEED_MERIT))
                return "Yêu cầu cần ít nhất " + Js.Grp(NEED_MERIT) + " điểm quân công cùng với quân hàm Nguyên Soái mới có thể sử dụng.";
            return null;
        }
        /// <summary>Bản cũ theo phái, cấp (giao diện cửa hàng chưa có nhân vật)</summary>
        public static string UseWhy(MountDef d, string sect, double lvl) => UseWhy(d, new Char { Sect = sect, Lvl = lvl });

        /// <summary>Con nhân vật c đang cưỡi được tính chỉ số (đang cưỡi, có con đó, cưỡi được, chưa mệt tới ngưỡng 10%); null là đi bộ</summary>
        public static MountDef RideOf(Char c)
        {
            if (c == null || !c.Riding || c.Mounts == null || !c.Mounts.Contains(c.Mount)) return null;
            var d = Get(c.Mount); if (d == null || UseWhy(d, c) != null) return null;
            // Engine gỡ thuộc tính ngựa khi độ bền còn ≤ 10% (MountRules.Tired)
            double cur = c.MountInfo?[d.Id]?.Dur ?? d.Dur;
            return MountRules.Tired(System.Math.Min(cur, d.Dur), d.Dur) ? null : d;
        }

        /// <summary>
        /// Luật chiêu theo ngựa dùng chung cho người chơi và mọi người chơi ảo (Game.HorseRule, bộ chọn chiêu của bot): ride là con đang cưỡi
        /// (RideOf, null là đi bộ). 'ride' cưỡi ngự kiếm (không ra chiêu), 'foot' chiêu Horse 1 mà đang cưỡi, 'horse' chiêu Horse 2 mà đang đi
        /// bộ, 'warhorse' chiêu Horse 2 mà ngựa không phải chiến mã Dương Môn; null là được
        /// </summary>
        public static string HorseRule(MountDef ride, SkillDef sd)
        {
            if (ride != null && ride.NoSkill) return "ride";
            if (sd.Horse == 1 && ride != null) return "foot";
            if (sd.Horse == 2) { if (ride == null) return "horse"; if (!ride.War) return "warhorse"; }
            return null;
        }

        /// <summary>
        /// Chiến mã Dương Môn phát cho nhân vật người chơi ảo Dương Gia đã bái sư theo hạng đồ (FighterBuild.TIERS) [Đ, chủ dự án báo 28/12/2026
        /// bot Dương Gia không cưỡi ngựa nên không ra được chiêu]: hạng thấp Chiến mã sơ cấp, hạng giữa Chiến mã cao cấp, hạng cao Tướng quân chiến
        /// mã, hạng cao từ cấp 80 Nguyên soái chiến mã (đều là ngựa phái tặng có sẵn trong Mounts)
        /// </summary>
        public static readonly string[] BOT_WARHORSE = { "ma10", "ma22", "ma23", "ma24" };

        /// <summary>Tốc chạy cộng thêm khi cưỡi con d theo dòng gốc (phần); giao diện thẻ ngựa, cửa hàng đọc</summary>
        public static double SpeedOf(MountDef d) => d?.SpeedP ?? 0;

        /// <summary>Con tốt hơn khi tự chọn ngựa: tốc chạy cao hơn, bằng nhau thì bậc cao hơn</summary>
        public static bool Better(MountDef a, MountDef b) => b == null || a.SpeedP > b.SpeedP || (a.SpeedP == b.SpeedP && a.Tier > b.Tier);
    }
}
