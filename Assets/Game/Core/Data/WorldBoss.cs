// Boss thế giới (世界BOSS) theo script server JX2 script/function/world_boss/ (docs/thiet-ke/boss-the-gioi.md; chủ dự án chốt 25/12/2026).
// Mỗi ngày hai đợt 14 giờ 30 và 21 giờ 30 theo giờ thật GMT+7 (server chỉ thứ Bảy, Chủ nhật); mỗi đợt chọn một trong bốn boss, một trong
// năm chỗ ra (WorldBossGen.cs) theo hạt giống năm-tháng-ngày-giờ. Chỉ số boss giữ đúng npcs.txt (cấp 90, 75 triệu sinh lực, phản công bị
// động). Thưởng ba lớp như server: đội ra đòn cuối, 50 Đại Chiến Bảo Hạp, một Rương Vàng Đại Chiến. Luật chạy ở Sim/Game.WorldBoss.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một boss thế giới: id, tên, map, lời dẫn của server (WB_WORLD_BOSS_INFO), mẫu quái, năm chỗ ra (x, y ô sim)</summary>
    public sealed class WbBoss
    {
        public string Id, Name, Map, MapName, Info;
        /// <summary>Lời dẫn hài của game trên bảng Thế Giới (docs/thiet-ke/giao-dien/the-gioi.md mục 3, chủ dự án duyệt 25/12/2026); Info giữ lời gốc của server</summary>
        public string Quip;
        public MobDef Mob;
        public double[] Pos;
        public int PosCount => Pos == null ? 0 : Pos.Length / 2;
    }

    /// <summary>Một dòng thưởng: món hàng (id của game), số lượng, món khóa, trọng số trong bảng, báo toàn server khi trúng</summary>
    public sealed class WbAward
    {
        public string Goods; public double N, W; public bool Locked, News;
    }

    public static class WorldBoss
    {
        /* ---------- Lịch ---------- */
        /// <summary>Giờ ra mỗi ngày (phút tính từ 0 giờ GMT+7): 14 giờ 30 và 21 giờ 30 (chủ dự án chốt 25/12/2026)</summary>
        public static readonly int[] SLOT_MIN = { 14 * 60 + 30, 21 * 60 + 30 };
        /// <summary>Boss sống 20 phút rồi chạy thoát (wb_head.lua: SetNpcLifeTime(npcIndex, 20 * 60))</summary>
        public const double LIFE = 20 * 60;

        /* ---------- Chỉ số (npcs.txt dòng WorldBoss_HL…MW, InitScript tzwj_boss.lua) ---------- */
        public const double LVL = 90, HP = 75000000, ATK_MIN = 2000, ATK_MAX = 4000;
        /// <summary>Phòng thủ ngoại, nội 2000 điểm, 65%; né tránh 120; chính xác 9000</summary>
        public const double DEF = 2000, DEF_P = 0.65, DODGE = 120, ACC = 9000;
        /// <summary>
        /// InitScript của bốn mẫu là tzwj_boss.lua (cột InitScript của npcs.txt): +100 điểm công thiên mệnh (Phá Địch), +200 điểm thủ thiên mệnh
        /// (Vô Cụ), +150 điểm thủ mỗi hệ ngũ hành, không có điểm công ngũ hành. Tệp world_boss.lua (Phá Địch, Vô Cụ 2000, công ngũ hành 900)
        /// có trong server nhưng không dòng nào của npcs.txt dùng
        /// </summary>
        public const double PHA_DICH = 100, VO_CU = 200, ELE_DEF = 150;
        /// <summary>Cột Bạo kích, Bạo thương trống; Chống bạo kích 50, Chống bạo thương 100 (trị thật như MobDef.AntiCrit, AntiCritD)</summary>
        public const double ANTI_CRIT = 50, ANTI_CRIT_D = 100;
        /// <summary>
        /// Thọ thương: cột recover_time 17 khung của cả bốn mẫu; cột skill3 là 635 "BOSS Bị động miễn dịch" cấp 20 nên giảm thời gian trúng
        /// thương 100% (50 ở cấp 1 tới 100 ở cấp 20, như FAST_REC của Tools/Jx2Gen/gen_npcs.py), đòn thường không làm boss khựng
        /// </summary>
        public const double RECOVER = 17, FAST_REC = 100;

        /* ---------- Thưởng (wb_head.lua, wb_boss_death.lua) ---------- */
        /// <summary>Mở hộp, rương: chuyển sinh/cấp từ 79, đã vào phái (gf_CheckBaseCondition(79)), đã gây sát thương lên boss</summary>
        public const double OPEN_LVL = 79;
        /// <summary>Số Đại Chiến Bảo Hạp rải quanh xác boss (bán kính tăng dần 1…50 ô thế giới), hộp và rương sống 30 phút</summary>
        public const int BOX_N = 50;
        public const double BOX_LIFE = 30 * 60, BIG_LIFE = 30 * 60;
        /// <summary>Rương Vàng: kênh 15 giây (ProgressSlot(15 * 18)), bị định thân 16 giây; chết hay bị ngắt thì hủy</summary>
        public const double BIG_CHANNEL = 15;
        /// <summary>Kinh nghiệm theo số JX2 (hạ boss, hộp nhỏ, rương vàng), quy đổi sang thang game bằng Xp</summary>
        public const double JX2_KILL_XP = 8000000, JX2_SMALL_XP = 4000000, JX2_BIG_XP = 10000000;
        /// <summary>
        /// Kinh nghiệm để từ cấp 90 lên 91 chưa chuyển sinh của JX2: settings/uplevel.txt dòng cấp 91, vì dòng cấp L là kinh nghiệm từ L − 1
        /// lên L (script abluemoon_npc.lua, zgc_public_fun.lua; docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 1). Trước 28/12/2026 lấy nhầm dòng 90
        /// </summary>
        public const double JX2_NEED_90 = 857601585;
        /// <summary>
        /// Quy đổi kinh nghiệm JX2 sang thang game [Đ]: cùng phần trăm một cấp. Cấp 70 tới 99 lấy kinh nghiệm lên cấp JX2 của chính cấp người chơi
        /// (XpJx2.NEED), mà World.XpNeed ở dải này đã là số server, nên người chưa trùng sinh nhận đúng số JX2 như server. Cấp khác lấy cấp 90
        /// của JX2 (cấp boss) làm mốc, áp lên số cần để lên cấp hiện tại. Ở cấp 90 hạ boss 8 triệu là 0,93% một cấp, hộp nhỏ 0,47%, rương vàng 1,17%
        /// </summary>
        public static double Xp(double jx2, double lvl, double rebirth)
        {
            double need = lvl >= XpJx2.FROM && lvl <= XpJx2.TO ? XpJx2.NEED[(int)Math.Floor(lvl) - XpJx2.FROM] : JX2_NEED_90;
            return Js.Round(jx2 / need * World.XpNeed(lvl, rebirth));
        }
        /// <summary>Khóa c.Mats: khóa đợt đã mở Đại Chiến Bảo Hạp (mỗi đợt một hộp), ngày đã mở Rương Vàng (mỗi ngày một rương)</summary>
        public const string K_BOX = "wb_hop", K_BIG = "wb_ruong";
        /// <summary>Đứng trong chừng này ô mới mở được hộp, rương</summary>
        public const double OPEN_R = 2.5;
        /// <summary>
        /// Hộp nhỏ thứ i (1…50) rải trong vuông ±i ô 32 đơn vị thế giới quanh xác (wb_boss_death.lua); một ô thế giới chừng một phần ba ô sim
        /// (jx2world.cell_sim) nên bán kính ô sim là i × BOX_SPREAD
        /// </summary>
        public const double BOX_SPREAD = 1.0 / 3;
        /// <summary>Hộp nhỏ, rương vàng là quái làm vật (đứng yên, không đánh, luôn đầy máu, auto và đồng đội không đánh) như kiếm của Tàng Kiếm.
        /// Model Đại Chiến Bảo Hạp (青铜宝箱) và Rương Vàng (世界BOSS宝箱) của server chưa nhập (lưới tĩnh), tạm dùng bảo rương Tàng Kiếm và
        /// rương kim cương đã có model [Đ]</summary>
        public static readonly MobDef BOX_MOB = new MobDef { Id = "wb_hop", Name = "Đại Chiến Bảo Hạp", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.7 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
        public static readonly MobDef BIG_MOB = new MobDef { Id = "wb_ruong", Name = "Rương Vàng Đại Chiến", Look = new Look { Body = "beast", Model = "jx2:passby_dc_zuanshi_box_zuanshi_box_baoxiang:135", Scale = 1.2 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
        /// <summary>Thưởng hạ boss cho mọi người trong đội ra đòn cuối (wb_KillAward): 1 Thiên Văn Thạch, 20 Mảnh Mật Tịch</summary>
        public static readonly WbAward[] KILL =
        {
            new WbAward { Goods = VanSuc.THIEN_VAN, N = 1, News = true },
            new WbAward { Goods = MANH_MAT_TICH, N = 20, News = true },
        };
        /// <summary>Đại Chiến Bảo Hạp (wb_SmallBoxAward): một món theo trọng số, tổng 100.000</summary>
        public static readonly WbAward[] SMALL =
        {
            new WbAward { Goods = MANH_MAT_TICH, N = 1, Locked = true, W = 20000 },
            new WbAward { Goods = VanSuc.LUU_KIM, N = 1, Locked = true, W = 5000, News = true },
            // Script ghi tên "Da Địa Long" cho 2/1/30672 và "Da Ma Lang" cho 2/1/30673; tên đúng theo other.txt
            new WbAward { Goods = "da_ma_lang", N = 50, W = 7000 },
            new WbAward { Goods = "da_dia_long", N = 50, W = 7000 },
            new WbAward { Goods = "viem_linh_ti", N = 50, W = 7000 },
            new WbAward { Goods = "huyen_viem_thiet", N = 30, W = 7000 },
            new WbAward { Goods = "tien_am_thach", N = 20, W = 7000 },
            new WbAward { Goods = "dong_te_chi_nguyen", N = 1, W = 5000 },
            new WbAward { Goods = Jx2Books.K_SAM_DAI, N = 1, Locked = true, W = 4999 },
            new WbAward { Goods = Jx2Books.K_SAM_TIEU, N = 1, Locked = true, W = 10000 },
            new WbAward { Goods = Jx2Books.K_TU_CHAN, N = 1, Locked = true, W = 20000 },
            new WbAward { Goods = "mat_tich_tieu_dao", N = 1, W = 1, News = true },
        };
        /// <summary>Rương Vàng Đại Chiến (wb_BigBoxAward): luôn có 40 Mảnh Mật Tịch, cộng một món theo trọng số, tổng 1000</summary>
        public static readonly WbAward BIG_FIXED = new WbAward { Goods = MANH_MAT_TICH, N = 40, News = true };
        public static readonly WbAward[] BIG =
        {
            new WbAward { Goods = "lang_ba_vi_bo", N = 1, W = 140 },
            new WbAward { Goods = "tieu_dao_tan_quyen", N = 1, W = 150 },
            new WbAward { Goods = Jx2Books.K_TU_CHAN, N = 3, W = 409 },
            new WbAward { Goods = "vay_ky_lan", N = 1, W = 70, News = true },
            new WbAward { Goods = "dong_te_chi_nguyen", N = 5, W = 20 },
            new WbAward { Goods = Jx2Books.K_SAM_DAI, N = 1, W = 100 },
            new WbAward { Goods = Jx2Books.K_SAM_TIEU, N = 2, W = 100 },
            new WbAward { Goods = "co_kim_thach", N = 1, W = 1 },
            new WbAward { Goods = "mat_tich_tieu_dao", N = 1, W = 10, News = true },
        };
        /// <summary>Mảnh Mật Tịch của server (2/1/30669) là món "manh_mat_tich" sẵn có của game</summary>
        public const string MANH_MAT_TICH = "manh_mat_tich";

        /* ---------- Bốn boss (wb_define.lua) ---------- */
        static MobDef Mob(string id, string name, string model) => new MobDef
        {
            // Look theo quy ước gen_npcs.py: tỉ lệ % cột 缩放比例 (140), Scale = độ cao tên 320 / 130 nhân 1,3 của boss, kẹp 1,8; tốc chạy gốc 10
            // đổi 2,2 + 0,08 × 10; khung đòn 18 đổi 0,75 giây, kẹp 1,1; AI 2 (phản công bị động) nên Aggro 0; kinh nghiệm 1 của server thành 0.
            // Hp, Atk là hệ số của MkMob, bị thay bằng số tuyệt đối của server lúc dựng (Game.WbSpawn)
            Id = id, Name = name, Look = new Look { Body = "human", Model = model, Scale = 1.8 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.3, AtkCd = 1.1,
            Xp = 0, Aggro = 0, Elem = "vo", Boss = true, EleDef = new[] { ELE_DEF, ELE_DEF, ELE_DEF, ELE_DEF, ELE_DEF },
            AntiCrit = ANTI_CRIT, AntiCritD = ANTI_CRIT_D, PhaDich = PHA_DICH, VoCu = VO_CU, Recover = RECOVER, FastRec = FAST_REC,
        };
        public static readonly WbBoss[] BOSSES =
        {
            new WbBoss { Id = "wb_hl", Name = "Đào Hoa Đảo Chủ Hoàng Long", Map = "jx102", MapName = "Đào Hoa đảo", Pos = WorldBossGen.POS[0],
                Mob = Mob("wb_hl", "Đào Hoa Đảo Chủ Hoàng Long", "jx2:passby_514_514_514_514:140"),
                Info = "Gần đây có rất nhiều hiệp sĩ xông vào Đào Hoa Đảo-Thanh Âm Động, liên tục hãm hại Tiên Tử trong động. Đào Hoa Đảo Chủ Hoàng Long biết được nên nổi giận, quyết định đích thân đánh bại những kẻ xâm phạm để bảo vệ Đào Hoa Đảo.",
                Quip = "Chủ hòn đảo đẹp nhất giang hồ. Khách tới ngắm hoa thì tiếp, khách tới ghẹo tiên nữ thì tiễn bằng chưởng." },
            new WbBoss { Id = "wb_clbz", Name = "Tây Vực Thương Lang Bá Vương", Map = "jx508", MapName = "Quang Minh đỉnh", Pos = WorldBossGen.POS[1],
                Mob = Mob("wb_clbz", "Tây Vực Thương Lang Bá Vương", "jx2:passby_492_492_492_492:140"),
                Info = "Thương Lang Bá Vương hoành hành Tây Vực, luôn thừa cơ cướp bóc những người dân trong thôn hoặc đi ngang qua đó.",
                Quip = "Cướp khắp Tây Vực, từ thương đoàn tới nồi cháo của dân. Tự phong Bá Vương, tới giờ chưa ai dám hỏi ai phong." },
            new WbBoss { Id = "wb_tj", Name = "Ngọc Sơn Chi Linh Thiên Cửu", Map = "jx401", MapName = "Điểm Thương sơn", Pos = WorldBossGen.POS[2],
                Mob = Mob("wb_tj", "Ngọc Sơn Chi Linh Thiên Cửu", "jx2:passby_533_533_533_533:140"),
                Info = "Sau khi đứa con thứ hai Già Lâu La bị sát hại, thần trí của Thiên Cửu bị bấn loạn, từng là Hộ Sơn Thần Điều nhưng nay đã biến thành hình dạng con người, quanh quẩn ở Điểm Thương Sơn và điên cuồng tấn công mọi sinh linh.",
                Quip = "Vốn là thần điều giữ núi, nay hóa thành người mà tính vẫn là chim. Gặp ai cũng mổ, gọi đó là chào hỏi." },
            new WbBoss { Id = "wb_mw", Name = "U Trạch Chi Ảnh Minh Võ", Map = "jx151", MapName = "Vân Mộng Trạch", Pos = WorldBossGen.POS[3],
                Mob = Mob("wb_mw", "U Trạch Chi Ảnh Minh Võ", "jx2:passby_491_491_491_491:140"),
                Info = "Minh Võ là một võ lâm cao thủ ẩn cư, kỹ năng thích sát thần bí, cao siêu và năng lực giám định chính xác bảo thạch. Lần hiện thân này mục đích là để tìm thần khí gây ảnh hưởng cực lớn cho võ lâm.",
                Quip = "Cao thủ ẩn cư, giỏi ám sát, giỏi cả xem ngọc. Ẩn kỹ tới mức phải ra giữa đầm đứng cho người ta tìm." },
        };

        /* ---------- Tin hệ thống (câu của server, sửa cho xuôi) ---------- */
        public static string SayAppear(WbBoss b) => $"Theo tình báo, {b.Name} hiện đang xuất hiện ở bản đồ {b.MapName}, các hiệp sĩ hãy đến đó xem thử.";
        /// <summary>Tin boss ra kèm phái võ công của đợt (chủ dự án 25/12/2026: boss dùng chiêu một phái bốc theo đợt)</summary>
        public static string SayAppear(WbBoss b, string sect) => SayAppear(b) + $" Lần này {b.Name} dùng võ công {SectName(sect)}.";
        public static string SectName(string sect) => Skills.SECTS[sect]?.Name ?? sect;
        /// <summary>Tin thưởng báo toàn server (câu của gf_EventGiveRandAward)</summary>
        public static string SayLucky(string who, string from, string item, double n) => $"Chúc mừng người chơi {who} trong {from} nhận được {item}*{Js.Grp(n)}";
        public static string SayEscape(WbBoss b) => $"Sau một hồi chiến đấu kịch liệt, {b.Name} ở {b.MapName} đã chạy thoát!";
        public static string SayKilled(WbBoss b, string killer) => $"Sau một hồi chiến đấu kịch liệt, cuối cùng {b.Name} đã bị {killer} tiêu diệt thành công.";

        /* ---------- Lịch theo giờ thật ---------- */
        const double DAY_MS = 86400e3, TZ_MS = Economy.TZ_OFFSET_H * 3600e3;

        /// <summary>Đợt đang chạy lúc epochMs (0 hoặc 1 theo SLOT_MIN), −1 nếu ngoài cả hai khung 20 phút; start là mốc bắt đầu (ms UTC)</summary>
        public static int SlotAt(double epochMs, out double start)
        {
            double day = Economy.DayOf(epochMs);
            for (int i = 0; i < SLOT_MIN.Length; i++)
            {
                double s = SlotStart(day, i);
                if (epochMs >= s && epochMs < s + LIFE * 1000) { start = s; return i; }
            }
            start = double.NaN; return -1;
        }
        /// <summary>Mốc bắt đầu (ms UTC) của đợt i trong ngày day (Economy.DayOf)</summary>
        public static double SlotStart(double day, int i) => day * DAY_MS - TZ_MS + SLOT_MIN[i] * 60e3;
        /// <summary>Khóa duy nhất của một đợt (ngày × 2 + đợt), lưu ở c.Mats để biết đợt đã xong hay đã nhận hộp</summary>
        public static double SlotKey(double day, int i) => day * SLOT_MIN.Length + i;
        /// <summary>Đợt kế tiếp từ epochMs (mốc bắt đầu, ms UTC), kể cả đợt đang chạy</summary>
        public static double NextStart(double epochMs)
        {
            double day = Economy.DayOf(epochMs);
            for (int k = 0; k < 2; k++)
                for (int i = 0; i < SLOT_MIN.Length; i++) { double s = SlotStart(day + k, i); if (epochMs < s + LIFE * 1000) return s; }
            return SlotStart(day + 2, 0);
        }

        /// <summary>Hạt giống của đợt bắt đầu lúc startMs: năm-tháng-ngày-giờ theo GMT+7 như date("%Y%m%d%H") của Relay</summary>
        public static double Seed(double startMs)
        {
            double local = startMs + TZ_MS; long days = (long)Math.Floor(local / DAY_MS);
            int hour = (int)(Math.Floor(local / 3600e3) % 24 + 24) % 24;
            var (y, m, d) = Civil(days);
            return y * 1000000.0 + m * 10000 + d * 100 + hour;
        }
        /// <summary>Boss (chỉ số trong BOSSES) và chỗ ra (0..4) của hạt giống: random(4) rồi random(5) như wb_RelayCallCreateBoss, bằng Rng của game</summary>
        public static (int Boss, int Pos) Pick(double seed)
        {
            var r = new Rng(seed);
            int b = (int)r.Int(0, BOSSES.Length - 1);
            int p = (int)r.Int(0, BOSSES[b].PosCount - 1);
            return (b, p);
        }
        /// <summary>
        /// Phái võ công của đợt (chủ dự án 25/12/2026): bốc một trong Skills.OPEN (phái chơi được còn mở) bằng lượt rút thứ ba của cùng hạt
        /// giống, sau lượt chọn boss và chỗ ra của Pick, nên phần boss, chỗ ra giữ nguyên
        /// </summary>
        public static string SectOf(double seed)
        {
            var r = new Rng(seed); int b = (int)r.Int(0, BOSSES.Length - 1); r.Int(0, BOSSES[b].PosCount - 1);
            return Skills.OPEN[(int)r.Int(0, Skills.OPEN.Length - 1)];
        }
        /// <summary>
        /// Chiêu tấn công boss được dùng: chiêu chủ động có sát thương hay hiệu ứng xấu (đánh thường, đánh quanh thân, đạn, nổ vùng, lướt
        /// đánh); bỏ chiêu hỗ trợ, tăng sức, hồi máu, triệu hồi, bị động, tụ khí, trận bật tắt, tường, bẫy, khúc đàn, điệu múa, thế đứng mang
        /// tăng sức. Cấp boss là WorldBoss.LVL nên chiêu mở trên cấp 90 không có
        /// </summary>
        public static bool IsAttack(SkillDef s)
        {
            if (s == null || s.Book || s.Gather || s.Toggle || s.Trap || s.Sit || s.Dance || s.DanceBuff || s.Wall.HasValue || s.Heal.HasValue || s.Buff != null) return false;
            if (s.Kind != "strike" && s.Kind != "nova" && s.Kind != "bolt" && s.Kind != "blast" && s.Kind != "dash") return false;
            if (s.Unlock > LVL) return false;
            return s.Coef > 0 || s.Debuff != null;
        }

        /// <summary>Ngày dương lịch của số ngày tính từ 1/1/1970 (thuật toán civil_from_days của Howard Hinnant)</summary>
        public static (int Y, int M, int D) Civil(long z)
        {
            z += 719468;
            long era = (z >= 0 ? z : z - 146096) / 146097, doe = z - era * 146097;
            long yoe = (doe - doe / 1460 + doe / 36524 - doe / 146096) / 365, y = yoe + era * 400;
            long doy = doe - (365 * yoe + yoe / 4 - yoe / 100), mp = (5 * doy + 2) / 153;
            long d = doy - (153 * mp + 2) / 5 + 1, m = mp < 10 ? mp + 3 : mp - 9;
            return ((int)(y + (m <= 2 ? 1 : 0)), (int)m, (int)d);
        }
        public static WbBoss Of(string id) { foreach (var b in BOSSES) if (b.Id == id) return b; return null; }

        /* ---------- Món thưởng mới (game chưa có) ---------- */
        /// <summary>
        /// Món JX2 chưa có trong game: tên, lời dẫn lấy nguyên cột "Thuyết minh" của other.txt, plate_item.txt, book.txt server (thêm dấu chấm
        /// cuối), tranh là icon gốc trong atlas Jx2Goods (ô 31 trở đi, Tools/Jx2Gen/gen_goods.py). Chưa có công dụng: nhận, cất, bán được.
        /// Không nằm trong ItemLooks.GOODS_LOOKS (bảng món Ngự Các có luật tên 2 đến 4 chữ); ItemLooks.Goods tra thêm bảng này
        /// </summary>
        public static readonly JsMap<GoodsLook> GOODS = new JsMap<GoodsLook>
        {
            ["huyen_viem_thiet"] = new GoodsLook { Name = "Huyền Viêm Thiết", Kind = "Nguyên liệu", Desc = "Thiết thạch sở hữu đặc tính, có thể dùng để chế tạo trang bị Linh Đồ.", Art = "jx2goods:31", Quality = 1 },
            ["viem_linh_ti"] = new GoodsLook { Name = "Viêm Linh Ti", Kind = "Nguyên liệu", Desc = "Sợi tơ có chứa linh tính, có thể dùng để chế tạo trang bị Linh Đồ.", Art = "jx2goods:32", Quality = 1 },
            ["da_ma_lang"] = new GoodsLook { Name = "Da Ma Lang", Kind = "Nguyên liệu", Desc = "Da trên người của Ma Lang, có thể dùng để chế tạo trang bị Linh Đồ.", Art = "jx2goods:33", Quality = 1 },
            ["da_dia_long"] = new GoodsLook { Name = "Da Địa Long", Kind = "Nguyên liệu", Desc = "Da trên người của Địa Long, có thể dùng để chế tạo trang bị Linh Đồ.", Art = "jx2goods:34", Quality = 1 },
            ["tien_am_thach"] = new GoodsLook { Name = "Tiên Âm Thạch", Kind = "Nguyên liệu", Desc = "Đá có âm thanh của tiên cảnh, có thể dùng để chế tạo trang bị Linh Đồ.", Art = "jx2goods:35", Quality = 1 },
            ["dong_te_chi_nguyen"] = new GoodsLook { Name = "Đồng Tế Chi Nguyện", Kind = "Vật phẩm", Desc = "Trên đó ghi chép ước nguyện tốt đẹp của thành viên bang hội và Chu Công Tề.", Art = "jx2goods:36", Quality = 2 },
            ["vay_ky_lan"] = new GoodsLook { Name = "Vẩy Kỳ Lân", Kind = "Nguyên liệu", Desc = "Vẩy Hỏa Kỳ Lân, tài nguyên đúc hiếm có.", Art = "jx2goods:37", Quality = 3 },
            ["co_kim_thach"] = new GoodsLook { Name = "Cổ Kim Thạch", Kind = "Nguyên liệu", Desc = "Kim Thạch được phủ vàng rất đẹp, có thể nâng lượng lớn cấp độ cho Văn Sức.", Art = "jx2goods:38", Quality = 4 },
            ["lang_ba_vi_bo"] = new GoodsLook { Name = "Lăng Ba Vi Bộ", Kind = "Mật tịch", Desc = "Ghi lại tuyệt kỹ Lăng Ba Vi Bộ.", Art = "jx2goods:39", Quality = 3 },
            ["mat_tich_tieu_dao"] = new GoodsLook { Name = "Mật Tịch Tiêu Dao", Kind = "Mật tịch", Desc = "Mật tịch võ học ghi chép tuyệt học trấn phái của Phái Tiêu Dao: Lăng Ba Vi Bộ; thoát khỏi vòng vây của vạn quân như đi giữa đồng vắng.", Art = "jx2goods:40", Quality = 4 },
            ["tieu_dao_tan_quyen"] = new GoodsLook { Name = "Mật Tịch Tiêu Dao Tàn Quyển", Kind = "Mật tịch", Desc = "Tàn quyển Mật tịch võ học ghi chép tuyệt học trấn phái của Phái Tiêu Dao; có thể giảm sát thương của bản thân.", Art = "jx2goods:41", Quality = 3 },
        };
        /// <summary>
        /// Giá bán mỗi món cho tiệm (Đồng) [Đ: server để giá 0, mật tịch 10]. Mốc: quái cấp 90 rơi chừng 190 Đồng mỗi lần, đồ cấp 90 bán 200 tới
        /// 4000 Đồng. Nguyên liệu rơi theo xấp 20 tới 50 nên mỗi món rẻ; món hiếm (Vẩy Kỳ Lân 7% rương vàng, mật tịch, Cổ Kim Thạch 0,1%) bán
        /// được nhiều hơn một lần hạ boss thường
        /// </summary>
        public static readonly JsMap<double> SELL = new JsMap<double>
        {
            ["huyen_viem_thiet"] = 12, ["viem_linh_ti"] = 8, ["da_ma_lang"] = 8, ["da_dia_long"] = 8, ["tien_am_thach"] = 18,
            ["dong_te_chi_nguyen"] = 300, ["vay_ky_lan"] = 3000, ["co_kim_thach"] = 20000,
            ["lang_ba_vi_bo"] = 5000, ["mat_tich_tieu_dao"] = 30000, ["tieu_dao_tan_quyen"] = 5000,
        };
        /// <summary>Thẻ của món mới; món khác trả null (ItemLooks.Goods tra tiếp)</summary>
        public static GoodsLook Look(string id) => id == null ? null : GOODS[id];
        /// <summary>Món mới đang có trong c.Mats (phần tự do hay phần khóa), để Túi đồ hiện ô</summary>
        public static List<string> BagOwned(JsMap<double> mats)
        {
            var r = new List<string>(); if (mats == null) return r;
            foreach (var kv in GOODS) if (mats[Shops.MatKey(kv.Key, false)] >= 1 || mats[Shops.MatKey(kv.Key, true)] >= 1) r.Add(kv.Key);
            return r;
        }
        /// <summary>Tổng trọng số của một bảng thưởng</summary>
        public static double SumW(WbAward[] t) { double s = 0; foreach (var a in t) s += a.W; return s; }
        /// <summary>Rút một dòng theo trọng số, r trong [0, 1)</summary>
        public static WbAward Roll(WbAward[] t, double r)
        {
            double x = r * SumW(t);
            foreach (var a in t) { x -= a.W; if (x < 0) return a; }
            return t[t.Length - 1];
        }

        /* ---------- Đám đông ảo (vòng B6, chủ dự án chốt 25/12/2026) ---------- */
        /// <summary>
        /// Mỗi đợt có CROWD_MIN tới CROWD_MAX người chơi ảo cấp từ OPEN_LVL kéo tới đánh, số người gieo theo hạt giống của đợt. Người chơi ảo
        /// giang hồ đang online đủ cấp vào trước, còn lại là hào kiệt khác của server (FanDef) [Đ]. Họ góp sát thương không cần hiện thân;
        /// người chơi đứng gần boss thì một phần hiện thân, tới trần hiện thân của giang hồ (điện thoại 10, máy tính 24)
        /// </summary>
        public const int CROWD_MIN = 60, CROWD_MAX = 80;
        /// <summary>Số người của đợt: lượt rút thứ tư của hạt giống, sau boss, chỗ ra (Pick) và phái (SectOf), nên ba phần đó giữ nguyên</summary>
        public static int CrowdN(double seed)
        {
            var r = new Rng(seed); int b = (int)r.Int(0, BOSSES.Length - 1); r.Int(0, BOSSES[b].PosCount - 1); r.Int(0, Skills.OPEN.Length - 1);
            return CROWD_MIN + (int)r.Int(0, CROWD_MAX - CROWD_MIN);
        }
        /// <summary>
        /// Một người trong đám đông lần lượt tới trong FAN_ARRIVE giây đầu (tin lan ra, thần hành, chạy tới chỗ boss). Lúc không hiện thân, mỗi
        /// giây có FAN_DIE phần gục dưới đòn boss, nằm FAN_DOWN_MIN tới FAN_DOWN_MAX giây (về thành hồi sinh rồi quay lại), gục rồi thì FAN_QUIT
        /// phần bỏ về luôn [Đ]
        /// </summary>
        public const double FAN_ARRIVE = 180, FAN_DIE = 1.0 / 300, FAN_DOWN_MIN = 20, FAN_DOWN_MAX = 60, FAN_QUIT = 0.05;
        /// <summary>Cấp của hào kiệt gieo thêm: FAN_LVL_MIN tới FAN_LVL_MIN + FAN_LVL_SPAN − 1</summary>
        public const double FAN_LVL_MIN = OPEN_LVL, FAN_LVL_SPAN = 27;
        /// <summary>
        /// Sát thương mỗi giây vào boss của một người trong đám đông (u trong [0, 1) gieo theo người): (FAN_DPS0 + FAN_DPS_LV × (cấp − 79)) ×
        /// (FAN_DPS_LO + FAN_DPS_K × u). Cân ở vòng B8 để boss thường chết sát 20 phút khi người chơi không đánh, có đợt chạy thoát [Đ]
        /// </summary>
        public const double FAN_DPS0 = 950, FAN_DPS_LV = 20, FAN_DPS_LO = 0.55, FAN_DPS_K = 0.9;
        public static double FanDps(double lvl, double u) => (FAN_DPS0 + FAN_DPS_LV * Math.Max(0, lvl - OPEN_LVL)) * (FAN_DPS_LO + FAN_DPS_K * u);
        /// <summary>
        /// Boss gục: mỗi người còn đứng ở map tới lấy một Đại Chiến Bảo Hạp sau FAN_BOX_MIN tới FAN_BOX_MIN + FAN_BOX_SPAN giây; FAN_CHEST_P
        /// phần số người tranh Rương Vàng, bắt đầu kênh sau FAN_CHEST_MIN tới FAN_CHEST_MIN + FAN_CHEST_SPAN giây, người bắt đầu sớm nhất kênh
        /// đủ BIG_CHANNEL giây thì lấy được [Đ]
        /// </summary>
        public const double FAN_BOX_MIN = 4, FAN_BOX_SPAN = 50, FAN_CHEST_P = 0.4, FAN_CHEST_MIN = 6, FAN_CHEST_SPAN = 30;
        /// <summary>Người hiện thân xuất hiện cách boss FAN_NEAR tới FAN_FAR ô; người chơi đứng cách boss quá FAN_VIEW ô thì đám đông thôi hiện thân, mỗi giây dựng thêm tối đa FAN_SPAWN_S người</summary>
        public const double FAN_NEAR = 2, FAN_FAR = 8, FAN_VIEW = 40; public const int FAN_SPAWN_S = 3;
        /// <summary>Người hiện thân tán gẫu kênh Lân cận chừng FAN_LN_PER_MIN câu mỗi phút cả đám (bong bóng trên đầu)</summary>
        public const double FAN_LN_PER_MIN = 2;

        /// <summary>Tên hào kiệt gieo thêm [Đ]: kiểu game thủ viết liền, hoặc danh hiệu cộng đuôi vui như dàn giang hồ</summary>
        static readonly string[] FAN_GAMER =
        {
            "BossLaCuaTao", "HotHopDaoHoa", "ProTopServer", "ChemBossThue", "KiemKhachVN", "SieuNhanDoGiap", "TanThuCap99", "ThichSanBoss",
            "RuongVangCuaToi", "DanhBossMoiNgay", "xXBaDaoXx", "LaoDaiHamHop", "ChuyenGiaChetSom", "OngVuaBuffMau", "CaoThuMoiNap", "TieuMuoiSanBoss",
        };
        static readonly string[] FAN_HEAD = { "Kiếm Thánh", "Đao Vương", "Thần Quyền", "Độc Thủ", "Thiết Chưởng", "Phi Hiệp", "Huyết Ma", "Tiêu Dao", "Lãng Tử", "Cuồng Đao", "Bạch Kiếm", "Hắc Long", "Lão Tướng", "Tiểu Hiệp", "Đại Hiệp", "Nữ Hiệp" };
        static readonly string[] FAN_TAIL = { "Đi Lạc", "Mất Dép", "Hết Mana", "Lag Cả Ngày", "Ăn Vạ", "Quên Bơm Máu", "Chạy Bo", "Săn Hộp", "Chờ Rương", "Mê Boss", "Đánh Dạo", "Bất Tỉnh", "Đứng Hóng", "Gõ Phím", "Nợ Tiền Thuốc", "Treo Đêm" };
        static readonly string[] FAN_NUM = { "88", "99", "2k3", "VIP", "123", "79" };

        /// <summary>
        /// Hồ sơ hào kiệt thứ i gieo thêm của đợt (cố định theo hạt giống và i): tên không trùng tên đã có (used, thêm tên mới vào), phái và
        /// nhánh chơi được, giới tính hợp phái, tính cách và kiểu gõ như dàn giang hồ. lvl là cấp
        /// </summary>
        public static GhDef FanDef(double seed, int i, HashSet<string> used, out double lvl)
        {
            string id = "wbk_" + Js.Num(seed) + "_" + i; uint h = GiangHo.Hash(id);
            double R(int salt) => (GiangHo.Mix(h, (uint)salt) & 0xffffff) / (double)0x1000000;
            string name = null; bool gamer = R(1) < 0.4;
            for (int t = 0; name == null || used.Contains(name); t++)
            {
                if (gamer) name = FAN_GAMER[(int)(R(2 + t * 10) * FAN_GAMER.Length)] + (t > 0 ? FAN_NUM[(int)(R(3 + t * 10) * FAN_NUM.Length)] + (t > 3 ? (t - 3).ToString() : "") : "");
                else name = FAN_HEAD[(int)(R(4 + t * 10) * FAN_HEAD.Length)] + " " + FAN_TAIL[(int)(R(5 + t * 10) * FAN_TAIL.Length)] + (t > 8 ? " " + (t - 8) : "");
            }
            used.Add(name);
            var brs = new List<BranchDef>(); foreach (var b in Skills.BRANCHES) if (Array.IndexOf(Skills.OPEN, b.Sect) >= 0 && !Skills.CLOSED_BRANCHES.Contains(b.Id)) brs.Add(b);
            var br = brs[(int)(R(6) * brs.Count)]; var g = Skills.SECTS[br.Sect]?.Gender;
            bool female = g == "nu" || (g != "nam" && R(7) < 0.4);
            lvl = FAN_LVL_MIN + Math.Floor(R(8) * FAN_LVL_SPAN);
            return new GhDef
            {
                Id = id, Name = name, Sect = br.Sect, Branch = br.Id, Female = female, Kind = 4, Type = gamer ? (R(9) < 0.5 ? 1 : 3) : (R(9) < 0.55 ? 0 : 2),
                War = R(10) * R(10), Fun = 0.2 + R(11) * 0.8, Salty = R(12), Trade = 0, Grind = R(13), Cps = 3 + R(14) * 5, Rate = 1,
            };
        }

        /* ---------- Lời người chơi ảo quanh boss thế giới [Đ] ---------- */
        /// <summary>Boss vừa ra (kênh Thế giới); {map} là tên map boss</summary>
        public static readonly string[] SAY_RA = { "boss tg ra ở {map} kìa ae, lên lẹ", "{map} có boss tg, ai đi ko", "boss tg ra rồi, tập trung {map}", "lên {map} hốt boss tg thôi ae", "boss thế giới đây rồi, {map} nha" };
        /// <summary>Đang đánh (kênh Lân cận, bong bóng)</summary>
        public static readonly string[] SAY_DANH = { "boss đánh đau vl", "đừng đứng chụm, nó đánh lan đó", "ai còn thuốc cho xin bình", "máu nó tụt chậm quá", "đông thế này mà chưa chết", "chém tiếp ae, sắp rồi", "nó đổi mục tiêu rồi kìa", "chết lần 3 rồi huhu" };
        /// <summary>Boss gục (kênh Thế giới)</summary>
        public static readonly string[] SAY_HA = { "hạ rồi ae, hốt hộp lẹ", "boss tg die rồi, chạy ra hộp", "gg boss tg, rương vàng đâu rồi", "xong boss, ai lấy được rương vàng chưa" };
        /// <summary>Boss chạy thoát (kênh Thế giới)</summary>
        public static readonly string[] SAY_THOAT = { "boss tg chạy mất rồi, đông mà ko giết nổi", "lại để boss chạy, buồn", "hết giờ rồi, mai đánh tiếp ae", "boss tg trâu quá, thua" };
    }
}
