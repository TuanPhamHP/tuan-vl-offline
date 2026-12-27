// Boss Lan Hoa, Anh Tử (兰花BOSS、英子BOSS) theo server JX2 (docs/thiet-ke/boss-lan-hoa.md; chủ dự án chốt 27/12/2026): hai boss dã ngoại cùng
// ra mỗi ngày hai lần 9 giờ 30 và 14 giờ 30 theo giờ GMT+7 của đồng hồ game, mỗi lần một giờ, cùng một chỗ ở Thiên Môn trận nội (map 606 của
// server, script/gmscript.lua create_lanhua_boss_viet sinh cả hai ở cùng tọa độ; tbMapID ghi "Tài nguyên chiến"). Chỉ số giữ đúng npcs.txt dòng
// lanhua_viet, yingzi_viet (cùng cấp 95, 10 triệu sinh lực; khác model, chiêu, kinh nghiệm), cả hai dùng chung bảng rơi (52 trong 55 dòng) của
// droprate/boss/npcdropratelanhua_viet.ini với 10 lượt rơi (cột "Số lượng vật rơi"). Hai con độc lập: OnDeath (lanhua_boss.lua) chỉ xóa xác,
// hạ con này không ảnh hưởng con kia. Luật chạy ở Sim/Game.LanHoa.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Một dòng bảng rơi Lan Hoa: tên server, vật phẩm g, d, p, trọng số RandRate (trên RandRange 100.000); trao: món hàng của game (Goods), mẫu
    /// đồ items.tsv (Tpl), mật tịch (Book), Túi Hành Trang (Bag, mở luôn theo lanhua_bag.lua); News là báo toàn server khi trúng
    /// </summary>
    public sealed class LhDrop
    {
        public string Name; public int G, D, P; public double W;
        public string Goods, Tpl; public int Book; public bool Bag, News;
    }

    /// <summary>
    /// Một trong hai boss: id, tên, khóa c.Mats của đợt đã xong, mẫu quái, kinh nghiệm của mẫu (số JX2), chiêu tung một lần dưới SPRING_HP sinh
    /// lực (tên, hình vùng, màu), dòng mô tả cách đánh cho thẻ
    /// </summary>
    public sealed class LhBoss
    {
        public string Id, Name, KDone, SpringName, SpringFx, SpringColor, Fight; public MobDef Mob; public double KillXp;
    }

    public static class LanHoa
    {
        /* ---------- Lịch (chủ dự án chốt 27/12/2026; server chạy create_boss.lua lúc 10:15, 18:15, 22:15 nhưng main() rỗng) ---------- */
        /// <summary>Giờ ra mỗi ngày (phút tính từ 0 giờ GMT+7): 9 giờ 30 và 14 giờ 30</summary>
        public static readonly int[] SLOT_MIN = { 9 * 60 + 30, 14 * 60 + 30 };
        /// <summary>Boss đứng một giờ rồi biến mất (chủ dự án chốt; server SetNpcLifeTime 3 giờ)</summary>
        public const double LIFE = 3600;

        const double DAY_MS = 86400e3, TZ_MS = Economy.TZ_OFFSET_H * 3600e3;
        /// <summary>Mốc bắt đầu (ms UTC) của đợt i trong ngày day (Economy.DayOf)</summary>
        public static double SlotStart(double day, int i) => day * DAY_MS - TZ_MS + SLOT_MIN[i] * 60e3;
        /// <summary>Đợt đang chạy lúc epochMs (0, 1), −1 khi ngoài cả hai khung; start là mốc bắt đầu</summary>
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
        /// <summary>Khóa duy nhất của một đợt (ngày × 2 + đợt), lưu ở c.Mats[K_DONE] khi boss đã gục hay đã đi</summary>
        public static double SlotKey(double day, int i) => day * SLOT_MIN.Length + i;
        /// <summary>Mốc bắt đầu đợt kế tiếp chưa hết giờ tính từ epochMs (kể cả đợt đang chạy)</summary>
        public static double NextStart(double epochMs)
        {
            double day = Economy.DayOf(epochMs);
            for (int k = 0; k < 2; k++)
                for (int i = 0; i < SLOT_MIN.Length; i++) { double s = SlotStart(day + k, i); if (epochMs < s + LIFE * 1000) return s; }
            return SlotStart(day + 2, 0);
        }
        /// <summary>
        /// Chỗ ra (0..3 trong LanHoaGen.POS) của đợt bắt đầu lúc startMs: server truyền nIndex khi gọi, game rút bằng hạt giống năm-tháng-ngày-giờ
        /// như boss thế giới (WorldBoss.Seed) [Đ]
        /// </summary>
        public static int PosOf(double startMs) => (int)new Rng(WorldBoss.Seed(startMs)).Int(0, PosCount - 1);
        public static int PosCount => LanHoaGen.POS.Length / 2;
        /// <summary>Khóa c.Mats của từng boss: khóa đợt gần nhất boss đó đã xong (bị hạ hay hết giờ), mở lại game giữa đợt thì không ra lại</summary>
        public const string K_DONE = "lh_xong", K_DONE_AT = "lh_xong_anhtu";

        /// <summary>
        /// Một khung giờ trong ngày của đồng hồ game: "on" đang có boss, "done" khung đã qua hay boss đã gục, "wait" chưa tới; Start, End là mốc
        /// (ms UTC). Dùng cho thẻ ở tab Hoạt động
        /// </summary>
        public struct SlotInfo { public string State; public double Start, End; }
        /// <summary>Hai khung của ngày chứa epochMs; khung xong khi đã qua giờ hay cả hai boss đã xong (c.Mats[KDone] không nhỏ hơn khóa khung)</summary>
        public static SlotInfo[] Today(double epochMs, JsMap<double> mats)
        {
            double day = Economy.DayOf(epochMs); var r = new SlotInfo[SLOT_MIN.Length];
            for (int i = 0; i < r.Length; i++)
            {
                double s = SlotStart(day, i), e = s + LIFE * 1000, key = SlotKey(day, i);
                bool all = true; foreach (var b in BOSSES) if (!(mats != null && mats[b.KDone] >= key)) all = false;
                bool done = epochMs >= e || all;
                r[i] = new SlotInfo { Start = s, End = e, State = done ? "done" : epochMs >= s ? "on" : "wait" };
            }
            return r;
        }

        /* ---------- Chỉ số (npcs.txt dòng lanhua_viet, yingzi_viet: hai mẫu chung mọi cột trừ model, chiêu, kinh nghiệm, BossCfg) ---------- */
        public const string ID = "lanhua", NAME = "Lan Hoa", AT_ID = "anhtu", AT_NAME = "Anh Tử";
        /// <summary>Tên hoạt động trên bảng Thế Giới</summary>
        public const string TITLE = NAME + ", " + AT_NAME;
        /// <summary>Cả hai: cấp 95, sinh lực 10.000.000, ngoại công và nội công 3200–3500, chính xác 3200, né 80</summary>
        public const double LVL = 95, HP = 10000000, ATK_MIN = 3200, ATK_MAX = 3500, ACC = 3200, DODGE = 80;
        /// <summary>Phòng thủ ngoại 0 điểm, 36%; phòng thủ nội 99000 điểm, 36% (cột 18 tới 21 của npcs.txt, đọc như boss sư môn)</summary>
        public const double PDEF = 0, PDEF_P = 0.36, MDEF = 99000, MDEF_P = 0.36;
        /// <summary>Cột Phạm vi 300 đơn vị thế giới (một ô sim 96 đơn vị); AI 5 nên chủ động đánh người trong tầm</summary>
        public const double AGGRO = 300.0 / 96;
        /// <summary>
        /// Server không đặt điều kiện đánh. Auto đi đánh (cùng luật boss thế giới: đủ cấp, đã vào phái) từ cấp AUTO_LVL, kém cấp boss 5 [Đ]
        /// </summary>
        public const double AUTO_LVL = 90;
        /// <summary>Kinh nghiệm của mẫu (Trị kinh nghiệm 1) cho đội hạ boss, theo số JX2, quy đổi bằng WorldBoss.Xp như boss sư môn: Lan Hoa 8000, Anh Tử 2000</summary>
        public const double KILL_XP = 8000, AT_KILL_XP = 2000;
        /// <summary>
        /// Chiêu của mẫu: 710 "NPC tấn công tiễn 2" cấp 2 và 638 "Đánh nội công (phổ thông)" cấp 1, mỗi chiêu 50%. Game cho đánh thường tầm xa
        /// bằng tên (MobDef.Proj), mỗi lần một mũi như quái thường [Đ]; tầm bắn RANGE ô [Đ]
        /// </summary>
        public const double RANGE = 5;
        /// <summary>
        /// lanhua_viet.ini: sinh lực dưới 5% thì tung 664 "BOSS Duy trì sát thương phạm vi lớn" cấp 2 (đạn "Thiên La Đóng Băng"), SpringDelay 120
        /// phút nên mỗi đợt một lần. Game dựng vùng băng quanh boss: bán kính, trễ, thời gian, nhịp gây sát thương, hệ số mỗi nhịp [Đ]
        /// </summary>
        public const double SPRING_HP = 0.05, SPRING_R = 4, SPRING_DELAY = 1, SPRING_DUR = 8, SPRING_EVERY = 0.5, SPRING_K = 0.5;
        /// <summary>yingzi_viet.ini: cùng SpringDelay, ngưỡng 5%, nhưng tung 663 "BOSS Trúng độc phạm vi lớn" cấp 2 (đạn "Hậu Phương Thủy"): vùng độc</summary>
        public const string SPRING_NAME = "Thiên La Đóng Băng", AT_SPRING_NAME = "Hậu Phương Thủy";
        /// <summary>Tầm đánh của Anh Tử: mẫu tay không (cột 武器资源名称 空手), đánh gần như quái người</summary>
        public const double AT_RANGE = 1.3;
        /// <summary>
        /// Model 师门秘室杨门弓骑守卫9 (cột NpcResType; client image\enemy\206, cao 180, tỉ lệ 60), cung kỵ Dương Môn cưỡi ngựa. Theo quy ước gen_npcs.py:
        /// Scale = 180 / 130 nhân 1,3 của boss, kẹp 1,8; tốc chạy 100 của server đổi 2,2 + 0,08 × 100, kẹp 3,8; khung đòn 27 đổi 1,13 giây
        /// </summary>
        public static readonly MobDef MOB = new MobDef
        {
            Id = ID, Name = NAME, Look = new Look { Body = "human", Model = Jx2Npcs.LH_LANHOA, Scale = 1.8 }, Hp = 1, Atk = 1, Spd = 3.8, Range = RANGE,
            AtkCd = 1.13, Xp = 0, Aggro = AGGRO, Elem = "vo", Boss = true, Proj = "arrow", Recover = 17,
        };
        /// <summary>
        /// Anh Tử: model 杨延德 (client image\enemy\205, cao 130, tỉ lệ 60), cùng model Dương Diên Đức của boss sư môn (Jx2Npcs.BSM_DUONGDIENDUC),
        /// Scale 130 / 130 nhân 1,3. Chiêu 649 "BOSS Đánh ngã phạm vi lớn" cấp 2 (50%) thành chiêu đặc biệt "slam" của boss game (vùng chấn động
        /// trước mặt mỗi 6–8,5 giây), 638 "Đánh nội công" thành đòn thường đánh gần [Đ]
        /// </summary>
        public static readonly MobDef AT_MOB = new MobDef
        {
            Id = AT_ID, Name = AT_NAME, Look = new Look { Body = "human", Model = Jx2Npcs.BSM_DUONGDIENDUC, Scale = 1.3 }, Hp = 1, Atk = 1, Spd = 3.8, Range = AT_RANGE,
            AtkCd = 1.13, Xp = 0, Aggro = AGGRO, Elem = "vo", Boss = true, Special = "slam", Recover = 17,
        };
        public static readonly LhBoss LAN_HOA = new LhBoss
        {
            Id = ID, Name = NAME, KDone = K_DONE, Mob = MOB, KillXp = KILL_XP, SpringName = SPRING_NAME, SpringFx = "frost", SpringColor = "#bfe9ff",
            Fight = "bắn tên xa " + RANGE + " ô",
        };
        public static readonly LhBoss ANH_TU = new LhBoss
        {
            Id = AT_ID, Name = AT_NAME, KDone = K_DONE_AT, Mob = AT_MOB, KillXp = AT_KILL_XP, SpringName = AT_SPRING_NAME, SpringFx = "swamp", SpringColor = "#9acb55",
            Fight = "đánh gần, chấn động đánh ngã quanh trước mặt",
        };
        /// <summary>Hai boss theo thứ tự CreateNpc của server</summary>
        public static readonly LhBoss[] BOSSES = { LAN_HOA, ANH_TU };
        public static LhBoss Of(string id) { foreach (var b in BOSSES) if (b.Id == id) return b; return null; }
        /// <summary>Server sinh hai con cùng tọa độ; game đặt Anh Tử lệch chừng này ô (trục x) để hai thân không chồng lên nhau lúc đứng yên [Đ]</summary>
        public const double AT_OFFSET = 1.5;

        /* ---------- Tin hệ thống (câu của server, sửa cho xuôi) ---------- */
        public static string MapName => World.MAP[LanHoaGen.MAP]?.Name ?? "Thiên Môn trận nội";
        /// <summary>Msg2Global của create_lanhua_boss_viet: "Có người nhìn thấy Lan Hoa và Anh Tử xuất hiện tại …"; names là các boss còn ra</summary>
        public static string SayAppear(IList<string> names) => $"Có người nhìn thấy {string.Join(" và ", names)} xuất hiện tại {MapName}.";
        public static string SayAppear() => SayAppear(new[] { NAME, AT_NAME });
        public static string SayKilled(string boss, string killer) => $"Sau một hồi chiến đấu kịch liệt, cuối cùng {boss} đã bị {killer} tiêu diệt thành công.";
        /// <summary>Hết giờ mà chưa bị hạ [Đ]; names là các boss còn sống</summary>
        public static string SayGone(IList<string> names) => $"{string.Join(" và ", names)} ở {MapName} đã bỏ đi, hẹn giang hồ lần sau.";
        public static string SayLucky(string who, string boss, string item) => $"Chúc mừng người chơi {who} hạ {boss} nhận được {item}!";

        /* ---------- Bảng rơi (droprate/boss/npcdropratelanhua_viet.ini, chung cho Lan Hoa và Anh Tử) ---------- */
        /// <summary>RandRange của tệp; mỗi lượt gieo một số trong [0, RAND) rồi lấy dòng theo trọng số cộng dồn, vượt tổng (78.345 sau khi bỏ ba món thức ăn Cổ Mẫu) là không rơi</summary>
        public const double RAND = 100000;
        /// <summary>Cột "Số lượng vật rơi" của npcs.txt</summary>
        public const int ROLLS = 10;
        /// <summary>Túi Hành Trang 2/1/30072 (lanhua_bag.lua): Đông Phương Long Châu 0/102/24 50%, Như ý 0/102/23 25%, Cát Tường 0/102/22 25%</summary>
        public static readonly (string Tpl, double W)[] BAG = { ("102_24", 50), ("102_23", 25), ("102_22", 25) };
        /// <summary>
        /// Màu ba nhẫn của Túi Hành Trang theo "Màu sắc trang bị" của bộ trong suit_attribute của client: Đông Phương Long Châu (bộ 500102) vàng,
        /// Như ý, Cát Tường (bộ 500101 "Như ý Cát Tường") tím. Chỉ đổi màu, chỉ số và dòng cố định vẫn của mẫu như món theo bộ (Items.FromTpl)
        /// </summary>
        public static readonly Dictionary<string, double> BAG_Q = new Dictionary<string, double> { ["102_24"] = 4, ["102_23"] = 3, ["102_22"] = 3 };
        /// <summary>
        /// Đồ mặc rơi từ bảng (MagicRate=1, cấp dòng 1 tới 10 của npcdropratelanhua_viet.ini: món nào cũng có dòng ma pháp): phẩm gieo như đồ boss
        /// thường của game (Items.RollQuality, may mắn 9 nhân phẩm chất của người chơi, Game.KillMob), dòng thuộc tính theo phẩm [Đ]
        /// </summary>
        public const double LUCK = 9;

        /// <summary>Món mới (khóa c.Mats, không đổi cấu trúc save)</summary>
        public const string MANH_BANG = "manh_bang_thach", BANG = "bang_thach", BL_LO = "bong_lai_lo_thuy", BL_TIEN = "bong_lai_tien_thuy", CHAN_THO = "chan_tho";

        static LhDrop G(string name, int d, int p, double w, string goods) => new LhDrop { Name = name, G = 2, D = d, P = p, W = w, Goods = goods };
        static LhDrop E(string name, int d, int p, double w, string tpl) => new LhDrop { Name = name, G = 0, D = d, P = p, W = w, Tpl = tpl };
        static LhDrop B(string name, int p, double w, bool news = false) => new LhDrop { Name = name, G = 0, D = 107, P = p, W = w, Book = p, News = news };

        /// <summary>
        /// 52 trong 55 dòng của tệp, đúng thứ tự, trọng số giữ nguyên. Chủ dự án chốt 27/12/2026 bỏ ba dòng thức ăn Cổ Mẫu (Mảnh Băng thạch 2/1/148
        /// 3.990, Băng thạch 2/1/149 2.660, Chân thỏ 2/1/112 15.000) tới khi game có hệ Cổ Mẫu: phần trọng số đó không chia lại cho dòng khác mà
        /// thành lượt trống, vì bảng server vốn cho phép tổng dưới RandRange (lượt vượt tổng là không rơi). Đồ dáng người 2 và 4 của JX2 (35, 36,
        /// 71, 72) game chưa dựng nên trao món cùng giới dáng 1, 3 (17, 18, 53, 54), cùng chỉ số [Đ]
        /// </summary>
        public static readonly LhDrop[] DROP =
        {
            G("Nhân Sâm Vạn Năm", 1, 30071, 11000, MonPhoBan.NHAN_SAM_VN),
            G("Mảnh Thiên thạch", 2, 7, 8000, MonPhoBan.MANH_TT),
            G("Thiên thạch", 2, 8, 10000, WeaponKf.THIEN_THACH),
            G("Bồng Lai Lộ Thủy", 1, 1052, 4000, BL_LO),
            G("Bồng Lai Tiên Thủy", 1, 1012, 4000, BL_TIEN),
            G("Vạn Nhẫn chưa giám định", 1, 375, 1000, "hop_vk76_375"), G("Hỏa Tinh chưa giám định", 1, 376, 1000, "hop_vk76_376"),
            G("Liệt Diệm chưa giám định", 1, 377, 1000, "hop_vk76_377"), G("Mãn Thiên Hoa Vũ chưa giám định", 1, 378, 1000, "hop_vk76_378"),
            G("Cổ Đính chưa giám định", 1, 379, 1000, "hop_vk76_379"), G("Hi Nhân Cầm chưa giám định", 1, 380, 1000, "hop_vk76_380"),
            G("Thần Hành chưa giám định", 1, 381, 1000, "hop_vk76_381"), G("A La Hán Trượng chưa giám định", 1, 382, 1000, "hop_vk76_382"),
            G("Đại Hào Lôi Thương chưa giám định", 1, 383, 1000, "hop_vk76_383"), G("Thần Cung chưa giám định", 1, 384, 1000, "hop_vk76_384"),
            G("Mãnh Hổ chưa giám định", 1, 385, 1000, "hop_vk76_385"), G("Lăng Phong chưa giám định", 1, 386, 1000, "hop_vk76_386"),
            E("Sơn Quỷ Diện", 103, 17, 1000, "103_17"), E("Mật Thần quán", 103, 18, 1000, "103_18"),
            E("Sơn Quỷ huyết y", 100, 17, 1000, "100_17"), E("Thiên Giáng bào", 100, 18, 1000, "100_18"),
            E("Sát Kiếp trang", 101, 17, 1000, "101_17"), E("Ô Tàm trang", 101, 18, 1000, "101_18"),
            E("Chung Quỳ diện", 103, 35, 1000, "103_17"), E("Dị Thần cân", 103, 36, 1000, "103_18"),
            E("Huyết Hà Quỷ Vương giáp", 100, 35, 1000, "100_17"), E("Long Bá Ô kim y", 100, 36, 1000, "100_18"),
            E("Huyết Hà trang", 101, 35, 1000, "101_17"), E("Thiên Cương Trang", 101, 36, 1000, "101_18"),
            E("Tu La", 103, 53, 1000, "103_53"), E("Chu Tước", 103, 54, 1000, "103_54"),
            E("Thiên y", 100, 53, 1000, "100_53"), E("Phi Thiên Thái Thường", 100, 54, 1000, "100_54"),
            E("Hổ Tiếu", 101, 53, 1000, "101_53"), E("Thái Thanh", 101, 54, 1000, "101_54"),
            E("Vu Hàm", 103, 71, 1000, "103_53"), E("Trường sinh", 103, 72, 1000, "103_54"),
            E("Vô Song Đấu y", 100, 71, 1000, "100_53"), E("Ngũ Sắc Nghê Thường", 100, 72, 1000, "100_54"),
            E("Hồng Ngọc", 101, 71, 1000, "101_53"), E("Xuất Vân", 101, 72, 1000, "101_54"),
            B("Chiêm Y Phổ", 66, 75), B("Thiên Hà Mật tịch", 64, 75), B("Tử Hà Mật tịch", 65, 75),
            B("Ngũ Quỷ Mật tịch", 63, 1000), B("Bổ Kim Mật tịch", 61, 1000), B("Bổ Thạch Mật tịch", 62, 1000), B("Tu La Mật tịch", 60, 1000),
            B("Kim Thiền Phổ", 59, 1000),
            new LhDrop { Name = "Sổ tay chế tạo vũ khí", G = 2, D = 0, P = 397, W = 100, Goods = BossSuMon.SO_TAY },
            B("Ngũ Hành Mật tịch", 155, 10, true),
            new LhDrop { Name = "Túi Hành Trang", G = 2, D = 1, P = 30072, W = 10, Bag = true, News = true },
        };
        /// <summary>Tổng trọng số của bảng: 78.345 (server 99.995, bỏ 21.650 của ba món thức ăn Cổ Mẫu)</summary>
        public static double SumW() { double s = 0; foreach (var d in DROP) s += d.W; return s; }
        /// <summary>Dòng ứng số ngẫu nhiên r trong [0, 1): r × RAND rơi vào khoảng cộng dồn của dòng nào; vượt tổng thì null (không rơi)</summary>
        public static LhDrop Roll(double r)
        {
            double x = r * RAND;
            foreach (var d in DROP) { if (x < d.W) return d; x -= d.W; }
            return null;
        }
        /// <summary>Mẫu đồ của Túi Hành Trang theo số ngẫu nhiên r trong [0, 1) (random(1, 100) của lanhua_bag.lua)</summary>
        public static string BagRoll(double r)
        {
            double x = r * 100;
            foreach (var (t, w) in BAG) { if (x < w) return t; x -= w; }
            return BAG[BAG.Length - 1].Tpl;
        }
        /// <summary>Tỉ lệ một lượt rơi ra cuốn n (0 khi bảng không có)</summary>
        public static double BookP(int n) { double s = 0; foreach (var d in DROP) if (d.Book == n) s += d.W; return s / RAND; }

        /* ---------- Món mới (game chưa có) ---------- */
        /// <summary>
        /// Tên, lời dẫn lấy nguyên cột "Thuyết minh" của other.txt (bỏ mã màu), tranh là icon gốc trong atlas Jx2Goods (ô LH_CELL trở đi,
        /// Tools/Jx2Gen/gen_goods.py). Công dụng theo server: hai bình Bồng Lai là Tiên Thảo Lộ (XCL, dùng được); Mảnh Băng thạch, Băng thạch,
        /// Chân thỏ chỉ có một chỗ dùng trên server là thức ăn của Cổ Mẫu (GU_FEED); chủ dự án chốt 27/12/2026 bỏ ba món này khỏi bảng rơi tới khi
        /// có hệ Cổ Mẫu, nên game không còn nguồn nào; giữ định nghĩa, icon, số để làm Cổ Mẫu sau
        /// </summary>
        public const int LH_CELL = 330;
        public static readonly JsMap<GoodsLook> GOODS = new JsMap<GoodsLook>
        {
            [MANH_BANG] = new GoodsLook { Name = "Mảnh Băng thạch", Kind = "Nguyên liệu", Desc = "Dùng để tăng cấp vũ khí.", Art = "jx2goods:" + LH_CELL, Quality = 1 },
            [BANG] = new GoodsLook { Name = "Băng thạch", Kind = "Nguyên liệu", Desc = "Dùng để tăng cấp vũ khí.", Art = "jx2goods:" + (LH_CELL + 1), Quality = 2 },
            [BL_LO] = new GoodsLook { Name = "Bồng Lai Lộ Thủy", Kind = "Dược phẩm", Desc = "Lộ thủy đến từ Bồng Lai tiên đảo. Đánh quái nhân 1.2 kinh nghiệm trong 2 giờ.", Art = "jx2goods:" + (LH_CELL + 2), Quality = 2 },
            [BL_TIEN] = new GoodsLook { Name = "Bồng Lai Tiên Thủy", Kind = "Dược phẩm", Desc = "Dược thủy đến từ Bồng Lai tiên đảo. Đánh quái nhân 1.5 kinh nghiệm trong 2 giờ.", Art = "jx2goods:" + (LH_CELL + 2), Quality = 3 },
            [CHAN_THO] = new GoodsLook { Name = "Chân thỏ", Kind = "Vật phẩm", Desc = "Có thể đem lại điều may mắn.", Art = "jx2goods:" + (LH_CELL + 3), Quality = 1 },
        };
        /// <summary>
        /// Giá bán cho tiệm (Đồng) của ba món thức ăn Cổ Mẫu [Đ: theo cột Giá của other.txt nhân 10]. Hai bình Bồng Lai không bán được như server
        /// (giá 0, không thể vứt)
        /// </summary>
        public static readonly JsMap<double> SELL = new JsMap<double>
        {
            [MANH_BANG] = 20, [BANG] = 60, [CHAN_THO] = 200,
        };

        /* ---------- Bồng Lai: Tiên Thảo Lộ (script/item/xiancao.lua, tItemInfo; EatXcl của engine) ---------- */
        /// <summary>
        /// Món, thời gian hiệu quả (giây), tốc kinh nghiệm (phần trăm): Bồng Lai Tiên Thủy 2/1/1012 7200 giây 150, Bồng Lai Lộ Thủy 2/1/1052 7200
        /// giây 120 (Bồng Lai Tiên Lộ 2/0/109 200 và Tiên Đơn 2/1/1013 300 cùng bảng nhưng game chưa có). Đánh quái nhận kinh nghiệm nhân tốc/100
        /// </summary>
        public static readonly (string Id, double Sec, double Speed)[] XCL = { (BL_TIEN, 7200, 150), (BL_LO, 7200, 120) };
        /// <summary>Khóa c.Mats: tốc kinh nghiệm đang có (phần trăm) và mốc hết hiệu quả (ms UTC theo c.Epoch)</summary>
        public const string K_XCL_SPEED = "xcl_toc", K_XCL_END = "xcl_het";
        public static bool IsXcl(string id) { foreach (var x in XCL) if (x.Id == id) return true; return false; }
        public static double XclSpeed(string id) { foreach (var x in XCL) if (x.Id == id) return x.Speed; return 0; }
        public static double XclSec(string id) { foreach (var x in XCL) if (x.Id == id) return x.Sec; return 0; }
        /// <summary>Tên bình theo tốc (để báo hiệu quả đang có)</summary>
        public static string XclName(double speed) { foreach (var x in XCL) if (x.Speed == speed) return GOODS[x.Id]?.Name; return "Tiên Thảo Lộ"; }

        /* ---------- Thức ăn Cổ Mẫu (settings/item/gu_matrix_feed.txt) ---------- */
        /// <summary>
        /// Chỗ dùng duy nhất trên server của ba món: Cổ Sư Ngũ Độc cho Cổ Mẫu ăn (kỹ năng 349 "Nuôi Cổ Mẫu"), mỗi món cộng độ no, tuổi thọ và đổi
        /// bốn hệ Độc, Huyết, Linh, Ma của Cổ Mẫu (khoảng ngẫu nhiên "a,b"), hệ quyết định Tiểu Cổ sinh ra (gu_insect.txt, kỹ năng 350 "Sinh Cổ").
        /// Game chưa có Cổ Mẫu, Tiểu Cổ (349, 350 là bị động rỗng), nên giữ số ở đây chờ hệ thống đó [Đ]
        /// </summary>
        public static readonly (string Id, double Hunger, double Life, string Doc, string Huyet, string Linh, string Ma)[] GU_FEED =
        {
            (CHAN_THO, 2000, 200, "0", "0", "1", "0"),
            (MANH_BANG, 2000, 100, "-2,2", "-2,2", "-2,2", "-2,2"),
            (BANG, 2000, 100, "-2,3", "-2,3", "-2,3", "-2,3"),
        };
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            foreach (var x in XCL)
                if (x.Id == id) return $"Dùng: đánh quái nhận kinh nghiệm nhân {Js.Num(x.Speed / 100).Replace('.', ',')} trong {Js.Num(x.Sec / 3600)} giờ. Đang có bình yếu hơn thì thay, thời gian cũ về 0; cùng loại thì cộng thêm thời gian.";
            foreach (var f in GU_FEED)
                if (f.Id == id) return "Thức ăn của Cổ Mẫu (Cổ Sư Ngũ Độc, Nuôi Cổ Mẫu): độ no " + Js.Grp(f.Hunger) + ", tuổi thọ " + Js.Grp(f.Life) + ". Game chưa có Cổ Mẫu nên món này tạm không rơi ở đâu; ai đã có thì bán cho tiệm được.";
            return null;
        }
        public static GoodsLook Look(string id) => id == null ? null : GOODS[id];
        /// <summary>Món mới đang có trong c.Mats (phần tự do hay phần khóa), để Túi đồ hiện ô</summary>
        public static List<string> BagOwned(JsMap<double> mats)
        {
            var r = new List<string>(); if (mats == null) return r;
            foreach (var kv in GOODS) if (mats[Shops.MatKey(kv.Key, false)] >= 1 || mats[Shops.MatKey(kv.Key, true)] >= 1) r.Add(kv.Key);
            return r;
        }
    }
}
