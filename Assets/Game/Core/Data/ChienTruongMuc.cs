// Mục tiêu trận Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md mục C2, chủ dự án chốt 28/12/2026): lính, sĩ quan, chuỗi tướng, ngự đạo và ba
// hỏa pháo theo script server JX2 (script/newbattles/mainbattle) và bảng mẫu NPC của server (pak_settings_s/38ebcb17.txt). Số người thu về
// trận 20 người đánh 25 người theo phần đã duyệt 24/12/2026 (chien-truong.md mục 9): mỗi phe 10 lính, 3 Hiệu úy, 2 Đô thống, máu NPC chia
// 10, chuỗi tướng đúng ngưỡng JX2 với số người thật. Chỗ đứng đổi từ ô 32 đơn vị của CreateNpc sang ô của bản đồ jx884 bằng
// Tools/Jx2Gen/npc_spot.py (--cell). Chỗ nào không có trong server ghi [Đ].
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

        /// <summary>Chỗ đứng NPC của một phe (position.lua, đổi sang ô jx884)</summary>
        public sealed class Spots { public Pt[] Soldier, Looey, Captain, Tower; public Pt Pioneer, General, Marshal; }
        // Lính: 10 chỗ rải đều trong 35 chỗ của server (thứ tự 0, 3, 7, 10, 14, 17, 21, 24, 28, 31 trong tSoldierSong, tSoldierLiao) [Đ chọn];
        // Hiệu úy thứ tự 0, 4, 8 trong 12 chỗ (tLooeySong, tLooeyLiao); Đô thống thứ tự 1, 4 trong 6 chỗ (tCaptainSong, tCaptainLiao); tướng đúng
        // một chỗ của server (tPioneer, tGeneral, tMarshal); tiễn tháp hai chỗ mỗi phe (tArrowBuildingSong, tArrowBuildingLiao)
        static readonly Spots TONG = new Spots
        {
            // (1710,3429) (1682,3423) (1629,3444) (1602,3468) (1603,3538) (1621,3606) (1615,3674) (1674,3611) (1665,3614) (1659,3480)
            Soldier = new[] { new Pt(178.5, 200.5), new Pt(167.5, 208.5), new Pt(156.5, 232.5), new Pt(155.5, 249.5), new Pt(179.5, 272.5), new Pt(207.5, 289.5), new Pt(228.5, 314.5), new Pt(227.5, 273.5), new Pt(225.5, 277.5), new Pt(178.5, 234.5) },
            // (1627,3447) (1667,3421) (1642,3517)
            Looey = new[] { new Pt(156.5, 234.5), new Pt(161.5, 212.5), new Pt(185.5, 252.5) },
            // (1684,3407) (1658,3498)
            Captain = new[] { new Pt(162.5, 202.5), new Pt(184.5, 241.5) },
            // (1670,3655) (1670,3688)
            Tower = new[] { new Pt(240.5, 289.5), new Pt(250.5, 300.5) },
            Pioneer = new Pt(169.5, 258.5), General = new Pt(200.5, 291.5), Marshal = new Pt(221.5, 307.5), // (1609,3502) (1607,3599) (1614,3653)
        };
        static readonly Spots LIEU = new Spots
        {
            // (1868,3645) (1893,3615) (1913,3618) (1894,3545) (1894,3448) (1850,3407) (1821,3419) (1796,3562) (1831,3617) (1846,3467)
            Soldier = new[] { new Pt(303.5, 220.5), new Pt(301.5, 201.5), new Pt(309.5, 196.5), new Pt(278.5, 178.5), new Pt(246.5, 145.5), new Pt(217.5, 146.5), new Pt(212.5, 160.5), new Pt(251.5, 216.5), new Pt(281.5, 223.5), new Pt(236.5, 168.5) },
            // (1799,3426) (1880,3441) (1867,3519)
            Looey = new[] { new Pt(207.5, 170.5), new Pt(239.5, 148.5), new Pt(260.5, 178.5) },
            // (1838,3412) (1854,3526)
            Captain = new[] { new Pt(215.5, 152.5), new Pt(258.5, 185.5) },
            // (1830,3653) (1830,3682)
            Tower = new[] { new Pt(293.5, 235.5), new Pt(302.5, 244.5) },
            Pioneer = new Pt(265.5, 162.5), General = new Pt(297.5, 199.5), Marshal = new Pt(311.5, 216.5), // (1899,3502) (1891,3605) (1885,3652)
        };
        public static Spots SpotsOf(string side) => side == Points.SIDE_LIEU ? LIEU : TONG;

        /// <summary>
        /// Dải trap ngự đạo mỗi phe (InitMission, mission.lua 26–34: x = 1669, 1670 với y 3650–3695 bên trái, phe Tống; x = 1828, 1829 với y
        /// 3650–3690 bên phải, phe Liêu), đổi sang ô jx884: chặn tới khi Tướng quân phe đó ra (trap_royal_road.lua 17)
        /// </summary>
        static readonly Pt[] ROAD_TONG = { new Pt(238.3, 288.0), new Pt(253.6, 302.7) }, ROAD_LIEU = { new Pt(291.3, 235.0), new Pt(305.0, 248.0) };
        public static Pt[] RoadOf(string side) => side == Points.SIDE_LIEU ? ROAD_LIEU : ROAD_TONG;

        /// <summary>Ba hỏa pháo (tEmplacementPos, position.lua 256–260): [0] giữa (1765,3376), [1] bên Tống (1668,3457), [2] bên Liêu (1839,3449)</summary>
        public static readonly Pt[] CANNON_AT = { new Pt(179.5, 164.5), new Pt(173.5, 224.5), new Pt(228.5, 164.5) };
        /// <summary>
        /// Tầm bắn (ô): 80 đơn vị cho khẩu giữa, 60 cho hai khẩu bên (EMPLACEMENT0RANGE…, mainbattle_head.lua 105–107, đo bằng BT_GetDistance trên
        /// tọa độ CreateNpc); một đơn vị đó bằng khoảng 0,47 ô jx884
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
