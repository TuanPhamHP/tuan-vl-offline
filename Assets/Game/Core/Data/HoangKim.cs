// Boss Hoàng Kim (Boss Đại Hoàng Kim Lương Sơn, 梁山黄金BOSS) và Thần Tài Bảo Rương (财神宝箱) theo server JX2 (docs/thiet-ke/boss-hoang-kim.md;
// chủ dự án giao 27/12/2026). Boss: script/online/liangshanboss/ (lsb_head.lua LSB_Create_Gold_Boss, lsb_npc_table.lua, lsb_award_table.lua,
// npc/gld_boos_death.lua, box/box_a.lua, box_b.lua, item/lsmibox.lua, lsb_goldboss.lua) và settings/npcs.txt (yangxiong, linchong, luzhishen,
// likui, husanliang, shixiu), BossCfg 梁山Boss.ini. Lịch theo lời Đại Sứ hoạt động của server (npc 活动大使 Activity1_201206): mỗi ngày 12:30,
// 15:30, 19:30, 22:30, mỗi lần một trong sáu hào kiệt ở một trong ba chỗ của Phượng Tường, sống 30 phút. Thần Tài: online_activites/treasure_box/
// (trigger.lua: mỗi giờ online một Mộc Rương; wooden_box.lua: 25 Mộc Rương cộng 20 Xu vật phẩm ghép Tàng Rương; treasure_box.lua, gold_box.lua,
// platina_box.lua, mammon_box.lua: mở rương). Bảng thưởng sinh ở HoangKimGen.cs; luật chạy ở Sim/Game.HoangKim.cs, Sim/Game.ThanTai.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Một dòng bảng gf_EventGiveRandAward của server: trọng số; kinh nghiệm JX2 (Xp, kiểu 2), tiền đồng JX2 (Money, kiểu 3), nhóm con (Sub, kiểu
    /// 31 gọi hàm), hay một món (Item, trao bằng Game.DunGive); không có gì là món game chưa có. News: báo toàn server khi trúng
    /// </summary>
    public sealed class HkRow
    {
        public string Name, Sub; public double W, Xp, Money; public DunCard Item; public bool News;
    }

    /// <summary>Một trong sáu hào kiệt Lương Sơn: id mẫu server, tên, trọng số chọn (trên 1000), công ngoại và nội, mẫu quái, dòng cách đánh cho thẻ</summary>
    public sealed class HkBoss
    {
        public string Id, Name, Fight; public double W, AtkMin, AtkMax; public MobDef Mob;
    }

    public static class HoangKim
    {
        /* ---------- Lịch ---------- */
        /// <summary>Giờ ra mỗi ngày (phút từ 0 giờ GMT+7): 12:30, 15:30, 19:30, 22:30 (Đại Sứ hoạt động: "Mỗi ngày 12:30, 15:30, 19:30, 22:30 sẽ xuất hiện Boss Đại Hoàng Kim Lương Sơn")</summary>
        public static readonly int[] SLOT_MIN = { 12 * 60 + 30, 15 * 60 + 30, 19 * 60 + 30, 22 * 60 + 30 };
        /// <summary>Boss sống 30 phút (LSB_NPC_GOLD_BOSS cột 4: 30 * 60, SetNpcLifeTime)</summary>
        public const double LIFE = 30 * 60;
        const double DAY_MS = 86400e3, TZ_MS = Economy.TZ_OFFSET_H * 3600e3;
        public static double SlotStart(double day, int i) => day * DAY_MS - TZ_MS + SLOT_MIN[i] * 60e3;
        /// <summary>Đợt đang chạy lúc epochMs (chỉ số trong SLOT_MIN), −1 khi ngoài mọi khung; start là mốc bắt đầu (ms UTC)</summary>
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
        /// <summary>Khóa duy nhất của một đợt (ngày × số khung + khung), lưu ở c.Mats[K_DONE] khi boss đã gục hay đã đi</summary>
        public static double SlotKey(double day, int i) => day * SLOT_MIN.Length + i;
        /// <summary>Mốc bắt đầu đợt kế tiếp chưa hết giờ tính từ epochMs (kể cả đợt đang chạy)</summary>
        public static double NextStart(double epochMs)
        {
            double day = Economy.DayOf(epochMs);
            for (int k = 0; k < 2; k++)
                for (int i = 0; i < SLOT_MIN.Length; i++) { double s = SlotStart(day + k, i); if (epochMs < s + LIFE * 1000) return s; }
            return SlotStart(day + 2, 0);
        }
        /// <summary>Khóa c.Mats: khóa đợt gần nhất boss đã xong (gục hay hết giờ); mở lại game giữa đợt thì boss không ra lại</summary>
        public const string K_DONE = "hk_xong";

        public struct SlotInfo { public string State; public double Start, End; }
        /// <summary>Các khung của ngày chứa epochMs: "on" đang có boss, "done" đã qua hay boss đã xong, "wait" chưa tới</summary>
        public static SlotInfo[] Today(double epochMs, JsMap<double> mats)
        {
            double day = Economy.DayOf(epochMs); var r = new SlotInfo[SLOT_MIN.Length];
            for (int i = 0; i < r.Length; i++)
            {
                double s = SlotStart(day, i), e = s + LIFE * 1000;
                bool done = epochMs >= e || (mats != null && mats[K_DONE] >= SlotKey(day, i));
                r[i] = new SlotInfo { Start = s, End = e, State = done ? "done" : epochMs >= s ? "on" : "wait" };
            }
            return r;
        }
        /// <summary>
        /// Chỗ ra (0..2 theo HoangKimGen.MAP) và hào kiệt (0..5) của đợt bắt đầu lúc startMs. Server: Relay gọi Create_LSB_BOSS(nRand) với nRand
        /// là chỗ (lịch Relay không có trong bản giải nén), hào kiệt rút gf_GetRandItemByTable(LSB_NPC_GOLD_BOSS, 1000). Game rút cả hai bằng hạt
        /// giống năm-tháng-ngày-giờ như boss thế giới (WorldBoss.Seed), chỗ chia đều [Đ]
        /// </summary>
        public static (int Spot, int Boss) Pick(double startMs)
        {
            var r = new Rng(WorldBoss.Seed(startMs));
            int spot = (int)r.Int(0, HoangKimGen.MAP.Length - 1);
            double x = Math.Floor(r.Next() * 1000) + 1, pos = 0;
            for (int i = 0; i < BOSSES.Length; i++) { if (x > pos && x <= pos + BOSSES[i].W) return (spot, i); pos += BOSSES[i].W; }
            return (spot, 0);
        }

        /* ---------- Chỉ số (npcs.txt: sáu mẫu chung mọi cột trừ model, công, chiêu) ---------- */
        public const string TITLE = "Boss Hoàng Kim";
        /// <summary>Cấp 85, sinh lực 16.000.000, chính xác 2000, né 30; phòng thủ ngoại, nội 150 điểm 30%</summary>
        public const double LVL = 85, HP = 16000000, ACC = 2000, DODGE = 30, DEF = 150, DEF_P = 0.30;
        /// <summary>Phạm vi 1200 đơn vị thế giới (ô sim 96 đơn vị), AI 5 nên chủ động đánh người trong tầm</summary>
        public const double AGGRO = 1200.0 / 96;
        /// <summary>Chiêu 4 của cả sáu mẫu: 1336 "NPC vòng sáng duy trì" cấp 12 (như boss Lương Sơn trong phó bản, Game.NpcAuraOn)</summary>
        public const int AURA = 12;
        /// <summary>LSB_Check_LR, Min_Level: cấp 80 đã vào phái mới nhận thưởng, mở rương; auto cũng đi từ mức này</summary>
        public const double MIN_LVL = 80;

        /// <summary>
        /// Model theo cột NpcResType, đã nhập sẵn cho boss Lương Sơn trong phó bản (LuongSonGen.MOBS); tỉ lệ 1,2 lần như boss phó bản, kẹp 1,8.
        /// Tốc chạy 20 của server đổi 2,2 + 0,08 × 20; khung đòn 18 đổi 1,1 giây (gen_npcs.py); thời gian phục hồi 20
        /// </summary>
        static MobDef Mob(string id, string name, string model, double scale, string special) => new MobDef
        {
            Id = "hk_" + id, Name = name, Look = new Look { Body = "human", Model = model, Scale = scale }, Hp = 1, Atk = 1, Spd = 3.8, Range = 1.3,
            AtkCd = 1.1, Xp = 0, Aggro = AGGRO, Elem = "vo", Boss = true, Special = special, Recover = 20,
        };
        /// <summary>
        /// Sáu hào kiệt theo thứ tự LSB_NPC_GOLD_BOSS (trọng số 165, 167 × 5). Chiêu server gộp vào chiêu đặc biệt của boss game [Đ]: 622 "NPC Đánh
        /// loạn phạm vi lớn" và các chiêu riêng (Lâm Xung bôn lang, ngự mã, phá phong; Lỗ Trí Thâm minh vương chú, xông kích phá) thành "slam"
        /// (vùng chấn động trước mặt); Hỗ Tam Nương múa kiếm 1411–1413 thành "blood" (năm vùng quanh mục tiêu); 701, 703 là đòn thường đánh gần
        /// </summary>
        public static readonly HkBoss[] BOSSES =
        {
            new HkBoss { Id = "yangxiong", Name = "Bệnh Quan Sác Dương Hùng", W = 165, AtkMin = 4400, AtkMax = 6000, Fight = "đánh gần, đánh loạn quanh mình",
                Mob = Mob("yangxiong", "Bệnh Quan Sác Dương Hùng", "jx2:enemy_136_136_136a:90", 1.8, "slam") },
            new HkBoss { Id = "linchong", Name = "Báo Tử Đầu Lâm Xung", W = 167, AtkMin = 3200, AtkMax = 4400, Fight = "thương pháp bôn lang, ngự mã, phá phong",
                Mob = Mob("linchong", "Báo Tử Đầu Lâm Xung", "jx2:enemy_063_063_063a:60", 1.8, "slam") },
            new HkBoss { Id = "luzhishen", Name = "Hoa Hòa Thượng Lỗ Trí Thâm", W = 167, AtkMin = 3600, AtkMax = 5000, Fight = "nội công đánh gần, minh vương chú, xông kích phá",
                Mob = Mob("luzhishen", "Hoa Hòa Thượng Lỗ Trí Thâm", "jx2:enemy_028_028_028a:90", 1.8, "slam") },
            new HkBoss { Id = "likui", Name = "Hắc Toàn Phong Lý Quỳ", W = 167, AtkMin = 4400, AtkMax = 6000, Fight = "song phủ tuyền phong, đánh chậm, đánh loạn",
                Mob = Mob("likui", "Hắc Toàn Phong Lý Quỳ", "jx2:enemy_086_086_086a:80", 1.38, "slam") },
            new HkBoss { Id = "husanliang", Name = "Nhất Trượng Thanh Hổ Tam Nương", W = 167, AtkMin = 2400, AtkMax = 3600, Fight = "song đao múa kiếm ba thức quanh mục tiêu",
                Mob = Mob("husanliang", "Nhất Trượng Thanh Hổ Tam Nương", "jx2:enemy_076_076_076a:80", 1.8, "blood") },
            new HkBoss { Id = "shixiu", Name = "Phanh Mệnh Tam Lang Thạch Tú", W = 167, AtkMin = 4400, AtkMax = 6000, Fight = "đánh gần, đánh loạn quanh mình",
                Mob = Mob("shixiu", "Phanh Mệnh Tam Lang Thạch Tú", "jx2:enemy_023_023_023b:90", 1.8, "slam") },
        };

        /* ---------- Bảo rương quanh boss ---------- */
        /// <summary>梁山Boss.ini: sinh lực dưới 80, 60, 40, 20% thì gọi DealPer20 (lsb_goldboss.lua) rải BOX_N Bảo rương (box_a.lua)</summary>
        public static readonly double[] SPRING = { 0.8, 0.6, 0.4, 0.2 };
        /// <summary>GlodBoss_Drop_Num, GlodBoss_Death_Num: 40 rương mỗi lần</summary>
        public const int BOX_N = 40;
        /// <summary>Rải quanh chỗ ra của boss (LSB_GOLD_BOSS_LOCATION, không theo chỗ boss đang đứng): bán kính 400 (Bảo rương), 200 (Đại Bảo Rương) đơn vị thế giới, ô sim 96 đơn vị</summary>
        public const double BOX_R = 400.0 / 96, BIG_R = 200.0 / 96;
        /// <summary>Rương sống 3 phút (SetNpcLifeTime 3 * 60)</summary>
        public const double BOX_LIFE = 3 * 60;
        /// <summary>Click_Space_time: 60 giây giữa hai lần mở Bảo rương (Pre_Click_Time1), giữa hai lần mở Đại Bảo Rương (Pre_Click_Time2)</summary>
        public const double CLICK_CD = 60;
        /// <summary>Khóa c.Mats: mốc (ms theo c.Epoch) lần mở Bảo rương, Đại Bảo Rương gần nhất</summary>
        public const string K_CD_A = "hk_cd_a", K_CD_B = "hk_cd_b";
        /// <summary>Phải đứng gần chừng này ô mới mở được (như hộp boss thế giới)</summary>
        public const double OPEN_R = WorldBoss.OPEN_R;
        /// <summary>
        /// Bảo rương, Đại Bảo Rương là quái làm vật (đứng yên, không đánh). Model 资源宝箱 của server chưa nhập, tạm dùng bảo rương Tàng Kiếm như hộp
        /// boss thế giới [Đ]
        /// </summary>
        public static readonly MobDef BOX_MOB = new MobDef { Id = "hk_hop", Name = "Bảo rương", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.6 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
        public static readonly MobDef BIG_MOB = new MobDef { Id = "hk_ruong", Name = "Đại Bảo Rương", Look = new Look { Body = "beast", Model = Jx2Npcs.TK_RUONG, Scale = 0.8 }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };

        /* ---------- Thưởng (lsb_define.lua, lsb_head.lua) ---------- */
        /// <summary>Exp_Award_A, B, C (kinh nghiệm JX2, quy đổi bằng WorldBoss.Xp như việc ngày Lương Sơn) và số Lương Sơn Mật Bảo Rương (Box_Num_A, B, C)</summary>
        public const double XP_A = 50000, XP_B = 100000, XP_C = 500000, MBR_A = 10, MBR_B = 20, MBR_C = 40;
        /// <summary>LSB_Get_Award_C(3, …): đội ra đòn cuối rút 3 lượt bảng C (một mình thì trao thẳng, đội thì gieo xúc xắc)</summary>
        public const int C_ROLLS = 3;
        /// <summary>
        /// Thiên Cang Lệnh (dòng 1) và Hiên Viên (dòng 7) của bảng C: mỗi ngày cả server chỉ ra một lần (GS_GLOBAL_VALUE1, 2, xóa lúc 6 giờ), đã ra
        /// thì rút lại random(2, 6). Game là một người chơi nên giữ mỗi ngày một lần cho nhân vật (ngày GMT+7) [Đ]
        /// </summary>
        public const string K_TCL = "hk_tcl", K_XV = "hk_xv";

        /* ---------- Lương Sơn Mật Bảo Rương (lsmibox.lua) và chìa khóa (活动大使 deal_exchange_201206) ---------- */
        /// <summary>Mở một rương: 1 Chìa khóa vàng Lương Sơn, cấp 80 đã vào phái; được 300.000 kinh nghiệm JX2, 1 Mảnh Thiên Cang, một dòng bảng MBR (RandRange 100.000)</summary>
        public const double MBR_XP = 300000, MBR_RAND = 100000;
        /// <summary>Đổi chìa khóa ở Đại Sứ hoạt động: 100 Lương Sơn Mật Bảo Rương cộng 50 vàng được 1 chìa (Item_cost, Coin_cost)</summary>
        public const double KEY_MBR = 100, KEY_VANG = 50;

        /* ---------- Thần Tài Bảo Rương ---------- */
        /// <summary>trigger.lua: cứ đủ 3600 giây online trong ngày thì nhận một Mộc Rương (VET_TREASURE_BOX_PNUM xóa mỗi ngày)</summary>
        public const double MOC_ONLINE_S = 3600;
        /// <summary>Khóa c.Mats: ngày GMT+7 và số Mộc Rương online đã nhận hôm nay</summary>
        public const string K_MOC_NGAY = "ttb_ngay", K_MOC_N = "ttb_n";
        /// <summary>wooden_box.lua: 25 Mộc Rương cộng 20 Xu vật phẩm (2/1/30230, món TrangBiBoCt.XU) ghép 1 Tàng Rương</summary>
        public const double MOC_GHEP = 25, MOC_XU = 20;
        /// <summary>Thang trọng số của bốn rương (gf_EventGiveRandAward(…, 10000))</summary>
        public const double CHEST_RAND = 10000;

        /* ---------- Món mới (khóa c.Mats, không đổi cấu trúc save) ---------- */
        public const string MBR = "ls_mat_bao_ruong", KEY = "ls_chia_khoa_vang", MOC = "moc_ruong", TANG = "tang_ruong", KIM = "kim_ruong", BACH_KIM = "bach_kim_ruong", THAN_TAI = "than_tai_bao_ruong";
        /// <summary>Ô atlas Jx2Goods đầu tiên của khối (Tools/Jx2Gen/gen_goods.py, ô 520 tới 526)</summary>
        public const int CELL = 520;
        /// <summary>Tên, lời dẫn theo cột "Thuyết minh" của other.txt server (dòng 1700 tới 1704, 1744, 1745), tranh là icon gốc client ở atlas Jx2Goods</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [MBR] = new GoodsLook { Name = "Lương Sơn Mật Bảo Rương", Kind = "Bảo rương", Desc = "Rương chứa Bảo Tàng phải mở bằng chìa khóa vàng Lương Sơn.", Art = "jx2goods:" + CELL, Quality = 2 },
            [KEY] = new GoodsLook { Name = "Chìa khóa vàng Lương Sơn", Kind = "Chìa khóa", Desc = "Mở Lương Sơn Mật Bảo Rương để nhận báu vật.", Art = "jx2goods:" + (CELL + 1), Quality = 3 },
            [MOC] = new GoodsLook { Name = "Mộc Rương", Kind = "Bảo rương", Desc = "Rương có chất lượng gỗ tốt.", Art = "jx2goods:" + (CELL + 2), Quality = 1 },
            [TANG] = new GoodsLook { Name = "Tàng Rương", Kind = "Bảo rương", Desc = "Tàng Rương.", Art = "jx2goods:" + (CELL + 3), Quality = 2 },
            [KIM] = new GoodsLook { Name = "Kim Rương", Kind = "Bảo rương", Desc = "Bảo rương cất giấu nhiều báu vật.", Art = "jx2goods:" + (CELL + 4), Quality = 3 },
            [BACH_KIM] = new GoodsLook { Name = "Bạch Kim Rương", Kind = "Bảo rương", Desc = "Kim Rương.", Art = "jx2goods:" + (CELL + 5), Quality = 3 },
            [THAN_TAI] = new GoodsLook { Name = "Thần Tài Bảo Rương", Kind = "Bảo rương", Desc = "Rương vàng vô cùng quý giá.", Art = "jx2goods:" + (CELL + 6), Quality = 4 },
        };
        public static GoodsLook Look(string id) => id != null && LOOKS.TryGetValue(id, out var l) ? l : null;
        /// <summary>Món dùng được ở Túi đồ (mở rương, ghép Mộc Rương); chìa khóa không dùng riêng</summary>
        public static bool IsGoods(string id) => id == MBR || id == MOC || id == TANG || id == KIM || id == BACH_KIM || id == THAN_TAI;
        /// <summary>Bảng của rương id (Tàng, Kim, Bạch Kim, Thần Tài); null với món khác</summary>
        public static HkRow[] ChestTable(string id) => id == TANG ? HoangKimGen.TANG : id == KIM ? HoangKimGen.KIM : id == BACH_KIM ? HoangKimGen.BACH_KIM : id == THAN_TAI ? HoangKimGen.THAN_TAI : null;
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            if (id == MBR) return $"Dùng: tốn 1 Chìa khóa vàng Lương Sơn, nhận kinh nghiệm, 1 Mảnh Thiên Cang và một món ngẫu nhiên (lớn nhất là Thiên Cang Lệnh, Đại Định Hồn). Cấp {Js.Grp(MIN_LVL)} đã vào phái mới mở được. Đổi {Js.Grp(KEY_MBR)} rương cộng {Js.Grp(KEY_VANG)} vàng lấy 1 chìa khóa.";
            if (id == KEY) return "Mở Lương Sơn Mật Bảo Rương. Đổi được bằng 100 Lương Sơn Mật Bảo Rương cộng 50 vàng ở thẻ rương.";
            if (id == MOC) return $"Dùng: {Js.Grp(MOC_GHEP)} Mộc Rương cộng {Js.Grp(MOC_XU)} Vật phẩm Xu ghép 1 Tàng Rương. Mỗi giờ online trong ngày nhận 1 Mộc Rương, trả việc ngày Lương Sơn cũng được 1.";
            if (id == TANG) return "Dùng: mở ra kinh nghiệm, tiền, hay Kim Rương, Bạch Kim Rương, hiếm khi Thần Tài Bảo Rương.";
            if (id == KIM) return "Dùng: mở ra kinh nghiệm, tiền, thuốc tiên đơn, Quân Công, hiếm khi Bạch Kim Rương.";
            if (id == BACH_KIM) return "Dùng: mở ra kinh nghiệm, tiền, Quân Công, Định Hồn, hiếm khi Thần Tài Bảo Rương.";
            if (id == THAN_TAI) return "Dùng: mở ra rất nhiều kinh nghiệm, hay Thiên Thạch linh thạch, Định Hồn, Đại Định Hồn, túi Thiên Thạch Tinh Thạch.";
            return null;
        }

        /* ---------- Rút thưởng ---------- */
        /// <summary>Dòng của bảng t ứng số r trong [0, 1) trên thang rand (gf_GetRandItemByTable: random(1, nMax) rơi vào khoảng cộng dồn); vượt tổng thì null</summary>
        public static HkRow Roll(HkRow[] t, double r, double rand)
        {
            double x = Math.Floor(r * rand) + 1, pos = 0;
            foreach (var d in t) { if (x > pos && x <= pos + d.W) return d; pos += d.W; }
            return null;
        }
        public static double SumW(HkRow[] t) { double s = 0; foreach (var d in t) s += d.W; return s; }
        /// <summary>Tỉ lệ một lượt của bảng t ra dòng d</summary>
        public static double Pct(HkRow[] t, HkRow d, double rand) => d.W / rand;

        /* ---------- Tin hệ thống (câu server) ---------- */
        public static string MapName(int spot) => World.MAP[HoangKimGen.MAP[spot]]?.Name ?? HoangKimGen.MAP[spot];
        /// <summary>LSB_Create_Gold_Boss khi Relay gọi: "Tại bản đồ %s (X:%d, Y:%d) có người phát hiện tung tích của Boss%s Hoàng Kim, …"</summary>
        public static string SayAppear(int spot, HkBoss b) => $"Tại bản đồ {MapName(spot)} (X:{HoangKimGen.XY[spot * 2]}, Y:{HoangKimGen.XY[spot * 2 + 1]}) có người phát hiện tung tích của Boss {b.Name} Hoàng Kim, các vị đại hiệp mau đi đánh bại để nhận thưởng.";
        /// <summary>gld_boos_death.lua (một người): "%s Đã đánh bại Boss%s Đại Hoàng Kim"</summary>
        public static string SayKilled(string killer, HkBoss b) => $"{killer} đã đánh bại Boss Đại Hoàng Kim {b.Name}.";
        /// <summary>Hết 30 phút (gld_boss_remove.lua không báo gì) [Đ]</summary>
        public static string SayGone(int spot, HkBoss b) => $"Boss Đại Hoàng Kim {b.Name} ở {MapName(spot)} đã bỏ đi, hẹn giang hồ lần sau.";
        /// <summary>LSB_Get_Award_C khi ra Thiên Cang Lệnh hay món Hiên Viên</summary>
        public static string SayLucky(string who, string item) => $"Người chơi {who} tham gia hoạt động khiêu chiến Boss Đại Hoàng Kim đã may mắn nhận được phần thưởng {item}";
        /// <summary>gf_EventGiveRandAward cột 8 = 1 (Lương Sơn Mật Bảo Rương)</summary>
        public static string SayRand(string who, string from, string item, double n) => $"Chúc mừng người chơi {who} trong {from} nhận được {item}*{Js.Grp(n)}";
    }
}
