// Phó bản Vạn Kiếm Trũng (万剑冢, mission 57, map 6020) theo server JX2 settings/static_script/missions/cangjianshanzhuang/ (research/
// van-kiem-trung/vkt_rules.md; docs/thiet-ke/van-kiem-trung.md; chủ dự án chốt 25/12/2026). Vào ở Hắc Tổng Quản Nhật Nguyệt Thần Giáo
// (Phượng Tường): đội từ 5 người thuộc 5 lưu phái, ai cũng từ cấp 70, tính cả đồng đội bot; bản Thường tốn 15 tinh lực của người chơi
// (đồng đội bot không tốn), bản Thiên Kiêu 3 Thiên Kiêu Lệnh; không giới hạn lượt. Bốn ải đánh trên cùng một sân, mỗi ải chuẩn bị 5 phút
// (đội trưởng nói với Giang Biệt Hạc mở ải; quá giờ thì đóng phó bản), đánh 8 phút (thua thì về bước chuẩn bị của ải đó, không mất gì);
// gục thì hồi sinh ở mật thất, Trận Linh cho quay lại trận bằng 1 Thiên Kiêu Lệnh; cả phó bản tối đa 150 phút. Thưởng ở VanKiemTrungCards.cs,
// tọa độ, chỉ số mẫu ở VanKiemTrungGen.cs. Luật chạy ở Sim/Game.VanKiemTrung.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một nhóm quái của một đợt: mẫu (khóa VanKiemTrungGen.MOBS), tên hiện, số con</summary>
    public sealed class VktWave { public string Mob, Name; public int N; public VktWave(string mob, string name, int n) { Mob = mob; Name = name; N = n; } }

    public static class VanKiemTrung
    {
        public const string ID = "vkt", NAME = "Vạn Kiếm Trũng";
        /// <summary>Vai và id NPC vào phó bản (Hắc Tổng Quản ở Phượng Tường; Tools/Jx2Gen/jx2link.py)</summary>
        public const string ROLE = "vkt", NPC_ID = "jx500_vkt";
        /// <summary>Bản Thường (15 tinh lực mỗi người) và Thiên Kiêu (đội trưởng 3 Thiên Kiêu Lệnh), bên trong như nhau</summary>
        public const int NORMAL = 1, THIEN_KIEU = 2;
        public static string ModeName(int mode) => mode == THIEN_KIEU ? "Thiên Kiêu" : "Thường";

        /* ---------- Nhịp (mission.lua firePhases) ---------- */
        /// <summary>Chuẩn bị tối đa 5 phút, đánh 8 phút, sau ải 4 còn 5 phút để mở Kim Rương và rời ải; cả phó bản 150 phút</summary>
        public const double PREP = 300, FIGHT = 480, END = 300, MISSION = 150 * 60;
        public static readonly string[] STAGE_NAME = { "", "Sát thủ Binh Mã Dũng", "Kiếm Trũng Cơ Quan", "Hộ Kiếm Kiếm Linh", "Ma Kiếm" };
        /// <summary>Giây phá phong ấn đầu ải (chỉ là diễn) trước khi quái, boss đầu tiên ra</summary>
        public static readonly double[] SEAL_T = { 0, 14, 14, 14, 13 };
        public static readonly string[] SEAL_NAME = { "", "Thương Ưng Phong Ấn", "Thanh Long Phong Ấn", "Hỏa Phượng Phong Ấn", "Bạch Hổ Phong Ấn" };

        /* ---------- Mẫu NPC (khóa VanKiemTrungGen.MOBS) ---------- */
        public const string M_DUNG = "Vạn Kiếm Binh Mã Dũng", M_XATHU = "Vạn Kiếm Binh Mã Dũng Xạ Thủ", M_THONGLINH = "Vạn Kiếm Binh Mã Thống Lĩnh",
            M_PHANTHAN = "Vạn Kiếm Thống Lĩnh phân thân", M_THACH = "Thạch Nhân Quỹ Khổi Lỗi", M_MOC = "Mộc Nhân Yêu", M_HOADIEM = "Hỏa Diễm Thạch Nhân Khổi Lỗi",
            M_BANLONG = "Cơ Quan Bàn Long Trụ", M_THIEN = "Thiên Kiếm Diệp Phong", M_DIA = "Địa Kiếm Diệp Băng", M_NHAN = "Nhân Kiếm Diệp Mộng",
            M_MKN = "Vạn Kiếm Ma Kiếm Nô", M_KIEMHON = "Huyễn ảnh Kiếm Hồn", M_KIEMMA = "Kiếm Ma Giang Biệt Hạc", M_GBH = "Vạn Kiếm Giang Biệt Hạc",
            M_NDD = "Vạn Kiếm Nhậm Doanh Doanh", M_NNH = "Vạn Kiếm Nhậm Ngã Hành", M_TRANLINH = "Ngô Nhân Hạnh", M_HTQ = "Thần giáo Hắc Tổng Quản";
        /// <summary>Tên hiện của NPC phe ta, vật</summary>
        public const string N_GBH = "Giang Biệt Hạc", N_NDD = "Nhậm Doanh Doanh", N_NNH = "Nhậm Ngã Hành", N_TRANLINH = "Trận Linh";

        /* ---------- Ải 1, 2: ba đợt quái rồi boss ---------- */
        /// <summary>
        /// Đợt quái theo ải (mission.lua fishNum): đợt sau ra WAVE_GAP giây sau khi đợt trước chết hết, mỗi con ở một trong năm điểm sinh ngẫu
        /// nhiên rồi chạy tới điểm tụ. Bản Thường dùng mẫu Xạ Thủ cho Binh Mã Bách Phu Trưởng như server (fish1_3, head.lua:154)
        /// </summary>
        public static readonly VktWave[][][] WAVES =
        {
            null,
            new[]
            {
                new[] { new VktWave(M_DUNG, "Binh Mã Dũng", 4), new VktWave(M_XATHU, "Xạ thủ Binh Mã Dũng", 1), new VktWave(M_XATHU, "Binh Mã Bách Phu Trưởng", 1) },
                new[] { new VktWave(M_DUNG, "Binh Mã Dũng", 6), new VktWave(M_XATHU, "Xạ thủ Binh Mã Dũng", 4), new VktWave(M_XATHU, "Binh Mã Bách Phu Trưởng", 2) },
                new[] { new VktWave(M_DUNG, "Binh Mã Dũng", 8), new VktWave(M_XATHU, "Xạ thủ Binh Mã Dũng", 8), new VktWave(M_XATHU, "Binh Mã Bách Phu Trưởng", 4) },
            },
            new[]
            {
                new[] { new VktWave(M_THACH, "Thạch Nhân Quỹ Khổi Lỗi", 8) },
                new[] { new VktWave(M_THACH, "Thạch Nhân Quỹ Khổi Lỗi", 6), new VktWave(M_MOC, "Mộc Nhân Yêu", 4) },
                new[] { new VktWave(M_THACH, "Thạch Nhân Quỹ Khổi Lỗi", 6), new VktWave(M_MOC, "Mộc Nhân Yêu", 4), new VktWave(M_HOADIEM, "Hỏa Diễm Thạch Nhân Khổi Lỗi", 2) },
            },
        };
        public const double WAVE_GAP = 5;
        /// <summary>Boss ải 1 Thống lĩnh tượng binh mã, ải 2 Cơ Quan Bàn Long Trụ (đứng yên); tên hiện</summary>
        public const string N_THONGLINH = "Thống lĩnh tượng binh mã", N_PHANTHAN = "Thống Lĩnh Tượng (Phân thân)", N_HOADIEM_ADD = "Hỏa Diễm Thạch Nhân";
        /// <summary>Mốc máu của boss ải 1, 2, 4 (callFish2): 75%, 50%, 25%</summary>
        public static readonly double[] HP_MARK = { 0.75, 0.5, 0.25 };
        /// <summary>Ải 1: mỗi mốc sinh một phân thân, máu bằng phần trăm hiện tại của boss, sống CLONE_LIFE giây; không cần giết</summary>
        public const double CLONE_LIFE = 30;
        /// <summary>Ải 2: mỗi mốc gọi HOADIEM_N Hỏa Diễm Thạch Nhân quanh boss, mang hào quang đốt BURN sinh lực mỗi giây trong BURN_R ô (chiêu 1626)</summary>
        public const int HOADIEM_N = 2; public const double BURN = 888, BURN_R = 2;

        /* ---------- Ải 3: Thiên Kiếm, Địa Kiếm, Nhân Kiếm rồi bộ ba ---------- */
        /// <summary>Lần lượt từng người, người sau ra DIEP_GAP giây sau khi người trước gục; bộ ba cùng ra TRIO_GAP giây sau người thứ ba; đủ 6 lượt hạ là qua ải</summary>
        public const double DIEP_GAP = 5, TRIO_GAP = 9; public const int ST3_KILLS = 6;
        public static readonly string[] DIEP = { M_THIEN, M_DIA, M_NHAN };
        /// <summary>
        /// "Tử Vong" (1622-1624): trong bộ ba, ai xuống dưới TUVONG_AT máu tung một lần, hai người kia hồi đầy và mạnh lên TUVONG_DUR giây (Diệp
        /// Phong: tốc chạy, tốc đánh, bạo kích; Diệp Băng: công gấp đôi; Diệp Mộng: hồi 1% sinh lực mỗi 8 khung)
        /// </summary>
        public const double TUVONG_AT = 0.1, TUVONG_DUR = 60;

        /* ---------- Ải 4: Ma Kiếm Nô ---------- */
        /// <summary>Giây Kiếm Ma Giang Biệt Hạc hiện (Giang Biệt Hạc phản bội, ma hóa), giây bắt đầu đánh; sau khi Ma Kiếm Nô gục còn END_TALK giây thoại kết</summary>
        public const double ST4_KIEMMA = 35, ST4_FIGHT = 42, END_TALK = 25;
        /// <summary>Mỗi mốc máu của Ma Kiếm Nô gọi 4, 7, 10 Huyễn ảnh Kiếm Hồn ((n+1)×3+1); Kiếm Hồn và Kiếm Ma không giết được, xóa khi boss gục</summary>
        public static readonly int[] KIEMHON_N = { 4, 7, 10 };

        /* ---------- Mật thất, rương ---------- */
        /// <summary>Đứng trong chừng này ô quanh chỗ hồi sinh là đang ở mật thất; quay lại trận tốn BACK_TKL Thiên Kiêu Lệnh (wrx_npc.lua)</summary>
        public const double DEATH_R = 5, NEAR = 3, BACK_TKL = 1;
        /// <summary>Rương qua ải rải trong ±5 ô thế giới quanh tâm (một ô thế giới chừng một phần ba ô sim)</summary>
        public const double CHEST_SPREAD = 5.0 / 3;
        public static MobDef ChestMob(string id, string name, string model, double scale) => new MobDef { Id = id, Name = name, Look = new Look { Body = "beast", Model = model, Scale = scale }, Hp = 1, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0, Elem = "vo" };
        public const string CHEST_TONG = "vkt_ruong_dong", CHEST_YIN = "vkt_ruong_bac", CHEST_KIM = "vkt_kim_ruong";

        /* ---------- Lời (mission.lua, jt_npc.lua, wrx_npc.lua) ---------- */
        public const string SAY_HTQ = "Lối vào ải Vạn Kiếm Trũng. Tổ đội càng nhiều lưu phái thì thưởng càng tốt, cãi nhau cũng càng vui.";
        public const string SAY_OPEN = "Đội trưởng đối thoại Giang Biệt Hạc mở ải.";
        public const string SAY_ST2 = "Giết nhanh, đừng để chúng gọi Hỏa Viêm Thạch Nhân!";
        public const string SAY_TRIO = "Trảm!";
        public const string SAY_BETRAY = "Giang Biệt Hạc (Tử Điện Đại nhân) lộ mặt phản bội, ma hóa thành Kiếm Ma!";
        public const string SAY_KIM = "Mở Bảo Rương Vạn Kiếm Trũng mới có thể rời ải.";
    }
}
