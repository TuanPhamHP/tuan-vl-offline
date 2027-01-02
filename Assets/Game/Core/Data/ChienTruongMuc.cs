// Mục tiêu trận Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md mục C2, chủ dự án chốt 28/12/2026): lính, sĩ quan, chuỗi tướng, ngự đạo và ba
// hỏa pháo theo script server JX2 (script/newbattles/mainbattle) và bảng mẫu NPC của server (pak_settings_s/38ebcb17.txt). Số người thu về
// trận 20 người đánh 25 người theo phần đã duyệt 24/12/2026 (chien-truong.md mục 9): mỗi phe 10 lính, 3 Hiệu úy, 2 Đô thống, máu NPC chia
// 10, chuỗi tướng đúng ngưỡng JX2 với số người thật. Chỗ nào không có trong server ghi [Đ]. Từ 02/01/2027 trận đánh trên bản đồ Thiên Môn
// Trận (ChienTruong.FIELD): chỗ đứng của server (đổi từ ô 32 đơn vị của CreateNpc sang ô jx884 bằng Tools/Jx2Gen/npc_spot.py --cell) được
// đặt lại theo địa hình jx6006 [Đ], giữ số lượng và thứ bậc từ hậu doanh ra tiền tuyến như bản cũ.
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class ChienTruongMuc
    {
        /// <summary>Loại NPC trận chính (mainbattle_head.lua 29–39)</summary>
        public const int SOLDIER = 1, TOWER = 2, LOOEY = 3, CAPTAIN = 4, PIONEER = 5, GENERAL = 6, MARSHAL = 7, CANNON = 10;

        /// <summary>
        /// Một loại NPC: tên mỗi phe (tNpcInfo, mainbattle_head.lua 43–55), cấp, máu (bảng mẫu NPC server chia 10), lực tay min max và điểm phòng,
        /// tỉ lệ phòng (cột Tăng tấn công, Phòng thủ, Phòng ngự 100% của bảng mẫu, không chia), điểm khi người hạ (tKillNpcPoint, mainbattle_head.lua
        /// 91–103, battlepoint_head.lua 77–83), độ tích cực (battleactivity_head.lua 36, 38, 43), mẫu quái của game làm hình. Lính có hai mẫu
        /// (cận chiến, cung nỏ: tNpcInfo chọn ngẫu nhiên, ở đây xen kẽ [Đ]). Tầm đánh, tầm phát hiện, dây buộc, tốc chạy là [Đ]
        /// </summary>
        public sealed class Kind
        {
            public int Type; public string NameTong, NameLieu, MobTong, MobLieu; public double Lvl, Hp, AtkMin, AtkMax, Def, DefP, Range, Aggro, Leash, Spd, Pt, Act, Scale;
            /// <summary>Mẫu cung nỏ của lính (Cường nõ binh Tống, Ngạnh tiễn binh Liêu); null với loại khác</summary>
            public string RangedTong, RangedLieu, RangedMobTong, RangedMobLieu; public double RangedMin, RangedMax, RangedRange;
            public string NameOf(string side) => side == Points.SIDE_LIEU ? NameLieu : NameTong;
            public string MobOf(string side) => side == Points.SIDE_LIEU ? MobLieu : MobTong;
            public string RangedNameOf(string side) => side == Points.SIDE_LIEU ? RangedLieu : RangedTong;
            public string RangedOf(string side) => side == Points.SIDE_LIEU ? RangedMobLieu : RangedMobTong;
        }

        // Bảng mẫu NPC server (38ebcb17.txt): Tinh binh-Tống, Dũng sĩ-Liêu 50.000 máu, 1.000–1.200, cấp 60; Cường nõ binh: Tống, Ngạnh tiễn
        // binh-Liêu 50.000, 800–1.000, cấp 60; Tống, Liêu đô úy (Hiệu úy) 200.000, 2.500, phòng 100 điểm 20%, cấp 65; Đô thống 2.000.000, 1.500,
        // cấp 65; Tiên phong 20.000.000, 5.000–6.000, phòng 100 điểm 20%, cấp 80; Tướng quân 50.000.000, 8.000–10.000, phòng 100 điểm 20%, cấp
        // 85; Nguyên soái 1.500.000.000, 12.000–15.000, phòng 100 điểm 70%, cấp 90; Hỏa pháo trung quân 1.200.000; Tiễn tháp 100.000.000, đánh 1
        // (bày cho có, coi như bất tử, không đánh). Máu chia 10 như đã duyệt
        public static readonly Kind[] KINDS =
        {
            new Kind { Type = SOLDIER, NameTong = "Tống quân tinh binh", NameLieu = "Liêu quân dũng sĩ", MobTong = "jxm_116", MobLieu = "jxm_121", Lvl = 60, Hp = 5000, AtkMin = 1000, AtkMax = 1200,
                Range = 1.4, Aggro = 7, Leash = 10, Spd = 2.6, Pt = 1, Act = 20, Scale = 1,
                RangedTong = "Tống quân cường nõ binh", RangedLieu = "Liêu quân ngạnh tiễn binh", RangedMobTong = "jxm_118", RangedMobLieu = "jxm_122", RangedMin = 800, RangedMax = 1000, RangedRange = 5 },
            new Kind { Type = LOOEY, NameTong = "Tống hiệu úy", NameLieu = "Liêu hiệu úy", MobTong = "jxm_115", MobLieu = "jxm_120", Lvl = 65, Hp = 20000, AtkMin = 2500, AtkMax = 2500, Def = 100, DefP = 0.2,
                Range = 1.5, Aggro = 7, Leash = 10, Spd = 2.6, Pt = 2, Act = 20, Scale = 1.15 },
            new Kind { Type = CAPTAIN, NameTong = "Tống Đô thống", NameLieu = "Liêu Đô thống", MobTong = "jxm_116", MobLieu = "jxm_121", Lvl = 65, Hp = 200000, AtkMin = 1500, AtkMax = 1500,
                Range = 1.5, Aggro = 8, Leash = 12, Spd = 2.6, Pt = 3, Act = 20, Scale = 1.3 },
            new Kind { Type = PIONEER, NameTong = "Tống tiên phong", NameLieu = "Liêu tiên phong", MobTong = "jxm_115", MobLieu = "jxm_120", Lvl = 80, Hp = 2000000, AtkMin = 5000, AtkMax = 6000, Def = 100, DefP = 0.2,
                Range = 1.6, Aggro = 9, Leash = 14, Spd = 3, Pt = 15, Act = 80, Scale = 1.5 },
            new Kind { Type = GENERAL, NameTong = "Tướng quân (Tống)", NameLieu = "Tướng quân (Liêu)", MobTong = "jxm_116", MobLieu = "jxm_121", Lvl = 85, Hp = 5000000, AtkMin = 8000, AtkMax = 10000, Def = 100, DefP = 0.2,
                Range = 1.7, Aggro = 9, Leash = 14, Spd = 3, Pt = 20, Act = 80, Scale = 1.65 },
            new Kind { Type = MARSHAL, NameTong = "Tống nguyên soái", NameLieu = "Liêu nguyên soái", MobTong = "jxm_115", MobLieu = "jxm_120", Lvl = 90, Hp = 150000000, AtkMin = 12000, AtkMax = 15000, Def = 100, DefP = 0.7,
                Range = 1.8, Aggro = 10, Leash = 12, Spd = 3, Pt = 30, Act = 80, Scale = 1.8 },
            new Kind { Type = CANNON, NameTong = "Pháo đài Tống", NameLieu = "Pháo đài Liêu", MobTong = "jxm_118", MobLieu = "jxm_122", Lvl = 80, Hp = 120000, Pt = 8, Act = 80, Scale = 1.4 },
            new Kind { Type = TOWER, NameTong = "Tiễn tháp-Tống", NameLieu = "Tiễn tháp-Liêu", MobTong = "jxm_118", MobLieu = "jxm_122", Lvl = 70, Hp = 100000, Scale = 1.3 },
        };
        public static Kind KindOf(int type) { foreach (var k in KINDS) if (k.Type == type) return k; return null; }

        /// <summary>Số NPC mỗi phe (đã duyệt 24/12/2026, server 35 lính, 12 Hiệu úy, 6 Đô thống cho 200 người mỗi phe)</summary>
        public const int SOLDIER_N = 10, LOOEY_N = 3, CAPTAIN_N = 2;
        /// <summary>NPC đánh mỗi ATK_CD giây (cột Thời gian mỗi công kích thường 18 khung, 18 khung một giây); tìm lại mục tiêu mỗi PICK giây [Đ]</summary>
        public const double ATK_CD = 1, PICK = 0.5;
        /// <summary>Lính gục sinh lại ở mốc mỗi 3 phút giao chiến (timer.lua 95–99: mỗi 9 lượt 20 giây sinh lại số lính đã chết)</summary>
        public const double SOLDIER_RESPAWN = 180;
        /// <summary>Điểm cá nhân từ hạ lính tối đa mỗi người mỗi trận (KILL_SOLDIER_POINT_LIMITED, mainbattle_head.lua 61); điểm công cộng vẫn cộng</summary>
        public const double SOLDIER_PT_CAP = 200;
        /// <summary>Ngưỡng tướng: điểm công cộng của một phe đạt 100, 200, 400 nhân số người phe kia thì Tiên phong, Tướng quân, Nguyên soái phe kia ra (mainbattle_head.lua 414–436)</summary>
        public static readonly double[] STAGE_PT = { 100, 200, 400 };

        /// <summary>Chỗ đứng NPC của một phe trên bản đồ trận (ô jx6006)</summary>
        public sealed class Spots { public Pt[] Soldier, Looey, Captain, Tower; public Pt Pioneer, General, Marshal; }
        // Số lượng theo bản jx884 (10 lính rải trong 35 chỗ của server, Hiệu úy 3 trong 12, Đô thống 2 trong 6, mỗi tướng một chỗ, hai tiễn tháp;
        // position.lua). Chỗ đứng đặt lại trên jx6006 [Đ], theo thứ bậc của bản jx884, đo bằng đường đi: Nguyên soái ngay sau chỗ đứng của phe
        // (10 ô), Tướng quân 22 ô, Tiên phong 40 ô, sĩ quan ở hai cánh 34 tới 54 ô, lính 16 tới 57 ô, chỗ nào cũng gần phe mình hơn phe kia ít
        // nhất 35 ô. Phe Liêu là điểm đối xứng của phe Tống qua tâm bản đồ (thôn giữa), dời vào ô trống gần nhất, nên khoảng cách tới phe mình,
        // tới phe kia và tới thôn giữa của hai phe phần lớn lệch dưới 10 ô; riêng Đô thống và Hiệu úy cánh tây của Liêu gần thôn giữa hơn chỗ
        // tương ứng bên Tống (35, 37 ô so với 75, 67 ô). Bộ đo 8 trận mỗi phe (Tools/Sim ct, LK_CT_SIDE) cho hai phe cùng kết quả; bản jx884 cũ
        // lệch hẳn về Tống (người chơi phe Tống thắng 5/6, phe Liêu thắng 0/6)
        static readonly Spots TONG = new Spots
        {
            Soldier = new[] { new Pt(156.5, 104.5), new Pt(120.5, 113.5), new Pt(110.5, 100.5), new Pt(157.5, 96.5), new Pt(90.5, 110.5), new Pt(140.5, 105.5), new Pt(94.5, 130.5), new Pt(92.5, 136.5), new Pt(184.5, 116.5), new Pt(108.5, 124.5) },
            Looey = new[] { new Pt(86.5, 118.5), new Pt(170.5, 122.5), new Pt(86.5, 102.5) },
            Captain = new[] { new Pt(90.5, 94.5), new Pt(178.5, 126.5) },
            Tower = new[] { new Pt(126.5, 110.5), new Pt(152.5, 110.5) },
            Pioneer = new Pt(100.5, 120.5), General = new Pt(118.5, 102.5), Marshal = new Pt(146.5, 98.5),
        };
        static readonly Spots LIEU = new Spots
        {
            Soldier = new[] { new Pt(140.5, 202.5), new Pt(176.5, 193.5), new Pt(186.5, 206.5), new Pt(139.5, 210.5), new Pt(206.5, 196.5), new Pt(156.5, 201.5), new Pt(202.5, 176.5), new Pt(204.5, 170.5), new Pt(112.5, 190.5), new Pt(189.5, 180.5) },
            Looey = new[] { new Pt(210.5, 188.5), new Pt(126.5, 184.5), new Pt(210.5, 204.5) },
            Captain = new[] { new Pt(206.5, 212.5), new Pt(118.5, 180.5) },
            Tower = new[] { new Pt(170.5, 196.5), new Pt(144.5, 196.5) },
            Pioneer = new Pt(196.5, 186.5), General = new Pt(178.5, 204.5), Marshal = new Pt(150.5, 208.5),
        };
        public static Spots SpotsOf(string side) => side == Points.SIDE_LIEU ? LIEU : TONG;

        /// <summary>
        /// Dải trap ngự đạo mỗi phe: chặn tới khi Tướng quân phe đó ra (trap_royal_road.lua 17; dải gốc ở mission.lua 26–34). jx6006 không có lối
        /// tắt tự nhiên nào đối xứng cho hai phe, nên ngự đạo đặt như jx884 [Đ]: dải 22 ô chắn ngang trước Nguyên soái, hai tiễn tháp đứng hai đầu,
        /// Liêu là điểm đối xứng của Tống. Chặn thì từ thôn giữa tới chỗ đứng mỗi phe dài thêm 4 ô (65 thành 69), từ hành lang vào tới Nguyên soái
        /// dài thêm 4 tới 8 ô; đường nối hai chỗ đứng không đổi (130 ô)
        /// </summary>
        static readonly Pt[] ROAD_TONG = { new Pt(128.5, 110.5), new Pt(150.5, 110.5) }, ROAD_LIEU = { new Pt(168.5, 196.5), new Pt(146.5, 196.5) };
        public static Pt[] RoadOf(string side) => side == Points.SIDE_LIEU ? ROAD_LIEU : ROAD_TONG;

        /// <summary>
        /// Ba hỏa pháo (tEmplacementPos, position.lua 256–260: giữa, bên Tống, bên Liêu), đặt lại trên jx6006 [Đ]: [0] phía đông, cách chỗ đứng
        /// hai phe cùng 72 ô đường đi, cách thôn giữa 54 ô (ngoài tầm bắn), thành chỗ tranh thứ hai như khẩu giữa của jx884; [1] bên Tống, [2] bên
        /// Liêu là điểm đối xứng của nó, mỗi khẩu cách chỗ đứng phe mình 28 ô đường đi
        /// </summary>
        public static readonly Pt[] CANNON_AT = { new Pt(202.5, 150.5), new Pt(152.5, 116.5), new Pt(146.5, 190.5) };
        /// <summary>
        /// Tầm bắn (ô): 80 đơn vị cho khẩu giữa, 60 cho hai khẩu bên (EMPLACEMENT0RANGE…, mainbattle_head.lua 105–107, đo bằng BT_GetDistance trên
        /// tọa độ CreateNpc); một đơn vị đó bằng khoảng 0,47 ô (jx884 và jx6006 cùng cỡ ô)
        /// </summary>
        public static readonly double[] CANNON_R = { 37.6, 28.2, 28.2 };
        /// <summary>Pháo bắn mỗi 10 giây (INTERVAL_TIME = 10 × 18 khung, mission_head.lua 103)</summary>
        public const double FIRE_EVERY = 10;
        /// <summary>Tên hỏa pháo theo phe giữ (Create_Emplacement, mainbattle_head.lua 192–198)</summary>
        public static string CannonName(string side) => side == Points.SIDE_TONG ? "Pháo đài Tống" : side == Points.SIDE_LIEU ? "Pháo đài Liêu" : "Pháo đài trung lập";

        /// <summary>
        /// Pháo trúng người theo hệ phái (tRouteHurt, mainbattle_head.lua 109–144): tỉ lệ trúng (phần trăm) và số sinh lực mất thẳng. Nhánh của game
        /// mang số hệ phái JX2 (jx8 là Nga My Phật gia, route 8)
        /// </summary>
        static readonly double[,] ROUTE_HURT =
        {
            { 0, 0 }, { 100, 1000 }, { 100, 1000 }, { 100, 600 }, { 100, 600 }, { 100, 1000 }, { 30, 1000 }, { 100, 1000 }, { 100, 600 }, { 100, 600 },
            { 100, 1000 }, { 100, 1000 }, { 30, 1000 }, { 100, 1000 }, { 50, 800 }, { 30, 1000 }, { 100, 1000 }, { 100, 1000 }, { 100, 1000 }, { 100, 1000 },
            { 30, 1000 }, { 50, 800 }, { 50, 800 }, { 50, 800 }, { 50, 800 }, { 50, 800 }, { 50, 800 }, { 50, 800 }, { 50, 800 }, { 50, 800 },
            { 50, 800 }, { 50, 800 }, { 50, 800 },
        };
        public static (double p, double dmg) RouteHurt(string branch)
        {
            // Nhánh kiểu cũ (không mang số hệ phái) tính như hệ phái thường trúng 100%, 1.000 [Đ]; chưa có nhánh (Tân Thủ) như route 0
            if (string.IsNullOrEmpty(branch)) return (0, 0);
            int r = 1;
            if (branch.StartsWith("jx", System.StringComparison.Ordinal) && (!int.TryParse(branch.Substring(2), out r) || r < 0 || r >= ROUTE_HURT.GetLength(0))) r = 1;
            return (ROUTE_HURT[r, 0] / 100, ROUTE_HURT[r, 1]);
        }
    }
}
