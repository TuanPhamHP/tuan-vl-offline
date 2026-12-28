// Mật thất sư môn (门派密室, 师门关卡) theo server JX2 script/task/faction_back_room/ (back_room_head.lua, stage_info.lua, npc_master.lua,
// back_room_function.lua, mission/*.lua; docs/thiet-ke/mat-that-sat-thu.md; chủ dự án chốt 27/12/2026). Bảy phái cổ điển, mỗi phái một mật
// thất (map 3101 tới 3107), vào ở Tiếp dẫn sư môn ở đất môn phái bằng một lệnh bài sư môn, một mình. Mỗi độ khó (tuần hoàn) 9 ải: ải 1 tới 8
// hạ đủ số thủ vệ trong giờ của ải, ải 9 hạ cao thủ; qua ải 4, 8, 9 thì nhận bảo rương (tín vật sư môn ba cấp, kinh nghiệm, cống hiến sư môn)
// và lưu tiến độ. Tín vật đổi ở Tiếp dẫn sư môn lấy thuốc tiềm năng, trang bị sư môn bộ 4, 5, tàn quyển trấn phái. Tọa độ, chỉ số mẫu ở
// MatThatGen.cs (Tools/Jx2Gen/gen_matthat.py). Luật chạy ở Sim/Game.MatThat.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một phái có mật thất: phái game, tên mật thất, Tiếp dẫn sư môn, ba lời của Tiếp dẫn (giới thiệu, bối cảnh, lúc vào), ba tín vật</summary>
    public sealed class MtFaction
    {
        public string Sect, Room, Npc, NpcName, Say, Story, Warn;
        public string[] Totem, TotemName;
    }

    public static class MatThat
    {
        public const string ID = "matthat", NAME = "Mật thất sư môn";
        /// <summary>Vai NPC của Tiếp dẫn sư môn ở đất môn phái</summary>
        public const string ROLE = "matthat";

        /* ---------- Vào (npc_master.lua, back_room_head.lua) ---------- */
        /// <summary>Cấp thấp nhất để vào (backroom_select_difficulty); trị PK từ 4 không vào được (backroom_challenge)</summary>
        public const double ENTER_LVL = 50, PK_MAX = 4;
        /// <summary>9 độ khó (tuần hoàn), mỗi độ khó 9 ải (MAX_DIFFICULTY_LEVEL, MAX_STAGE)</summary>
        public const int DIFFS = 9, STAGES = 9;
        /// <summary>Tên độ khó (TB_DIFF_NAME)</summary>
        public static readonly string[] DIFF_NAME = { "", "Sơ xuất mao lư", "Ngưu đao tiểu thí", "Tiểu thành sơ diễn", "Võ nghệ thí luyện", "Tuyệt học uyên thâm", "Kỳ công mạc trắc", "Cái thế vô song", "Bí truyền nghịch thiên", "Sư tổ nguyên thần" };
        /// <summary>Cấp cần cho từng độ khó (BR_CheckLevel tbLevelNeed), xét lúc vào ải 1, 5, 9</summary>
        static readonly double[] LVL_NEED = { 0, 50, 50, 50, 50, 50, 70, 70, 85, 85 };
        public static double LvlNeed(int diff) => diff >= 1 && diff <= DIFFS ? LVL_NEED[diff] : double.PositiveInfinity;
        /// <summary>Độ khó cao nhất được chọn để bắt đầu theo cấp (backroom_select_difficulty): 50–69 chỉ độ khó 1, 70–79 tới 2, 80–89 tới 3, từ 90 tới 4</summary>
        public static int StartMax(double lvl) => lvl < ENTER_LVL ? 0 : lvl < 70 ? 1 : lvl < 80 ? 2 : lvl < 90 ? 3 : 4;
        /// <summary>
        /// Số lần xóa tiến độ mỗi tuần còn nhận được bảo rương (MAX_FAILURE_TIMES): xóa tay hay qua hết độ khó 9 đều tính một lần; từ lần thứ
        /// nhất trở đi rương không mở được. Đọc tiến độ miễn phí (dòng tốn 3 lệnh của script bị chú thích, chỉ còn trong lời giới thiệu)
        /// </summary>
        public const double FAIL_MAX = 1;
        /// <summary>Sư môn mật thất lệnh (2,0,1048): tiếp ải sau khi gục tốn 2 (NEED_NUM_JIEGUAN), tăng một lần nhận thưởng trong tuần tốn 50</summary>
        public const string LENH = "mat_that_lenh";
        public const double REVIVE_LENH = 2, RESET_LENH = 50;
        /// <summary>Khóa c.Mats: tuần (NangDong.WeekOf), số lần vào, số lần xóa tiến độ, tiến độ lưu (độ khó × 100 + ải), thời gian tốt nhất mỗi độ khó</summary>
        public const string K_WEEK = "mt_tuan", K_ATTEND = "mt_vao", K_FAIL = "mt_xoa", K_SAVE = "mt_luu", K_BEST = "mt_nhanh";

        /* ---------- Nhịp (back_room_head.lua) ---------- */
        /// <summary>Chuẩn bị 5 phút (đầu lượt, sau ải 4, 8, 9 và sau khi tiếp ải ở ải 1, 5, 9), nghỉ giữa hai ải 10 giây, chờ rời 2 phút</summary>
        public const double PREP = 300, SHORT = 10, END = 120;
        /// <summary>Thủ vệ gục thì dựng lại ở chỗ cũ sau chừng này giây [Đ: server để engine tự hồi sinh xác, không ghi giờ]</summary>
        public const double RESPAWN = 5;
        /// <summary>Ải xét điều kiện vào (BR_NextStage: ải 1, 5, 9) và ải có bảo rương, lưu tiến độ (BR_EndStage: ải 4, 8, 9)</summary>
        public static bool CheckAt(int stage) => stage == 1 || stage == 5 || stage == 9;
        public static bool BoxAt(int stage) => stage == 4 || stage == 8 || stage == 9;
        /// <summary>Qua ải 4, 8, 9 thì vào chuẩn bị 5 phút; ải khác nghỉ 10 giây</summary>
        public static bool PauseAfter(int stage) => BoxAt(stage);

        /* ---------- Bảo rương (TB_DROP_INFO, BR_GetBoxAward) ---------- */
        /// <summary>Tín vật cấp 1, 2, 3 theo độ khó 1..9 và ải 4, 8, 9; số từ 2 trở lên thì 30% bớt một, 30% thêm một</summary>
        public static int[] Drop(int diff, int stage)
        {
            if (!BoxAt(stage) || diff < 1 || diff > DIFFS) return new[] { 0, 0, 0 };
            int k = stage == 4 ? 0 : stage == 8 ? 1 : 2;
            return (int[])DROP[diff][k].Clone();
        }
        static readonly int[][][] DROP =
        {
            null,
            new[] { new[] { 10, 0, 0 }, new[] { 10, 0, 0 }, new[] { 10, 0, 0 } },
            new[] { new[] { 11, 0, 0 }, new[] { 11, 0, 0 }, new[] { 11, 0, 0 } },
            new[] { new[] { 12, 0, 0 }, new[] { 12, 0, 0 }, new[] { 12, 0, 0 } },
            new[] { new[] { 0, 8, 0 }, new[] { 0, 8, 0 }, new[] { 0, 8, 0 } },
            new[] { new[] { 0, 9, 0 }, new[] { 0, 9, 0 }, new[] { 0, 9, 0 } },
            new[] { new[] { 0, 9, 0 }, new[] { 0, 9, 0 }, new[] { 0, 9, 0 } },
            new[] { new[] { 0, 9, 0 }, new[] { 0, 9, 0 }, new[] { 0, 9, 0 } },
            new[] { new[] { 0, 0, 72 }, new[] { 0, 0, 48 }, new[] { 0, 0, 24 } },
            new[] { new[] { 0, 0, 24 }, new[] { 0, 0, 24 }, new[] { 0, 0, 24 } },
        };
        /// <summary>
        /// Quy đổi kinh nghiệm JX2 sang thang game theo cùng phần trăm một cấp ở cấp hiện tại của người chơi (MatThatGen.JX2_NEED, uplevel.txt
        /// cột chưa chuyển sinh) [Đ]: mật thất, truy nã sát thủ, Sát Thủ Đường là việc cấp 20 tới 90, mốc cấp 90 của WorldBoss.Xp làm thưởng cấp
        /// thấp gần như bằng 0. Cấp ngoài bảng thì theo WorldBoss.Xp. Kinh nghiệm để qua cấp L của JX2 là dòng cấp L + 1, tức JX2_NEED[L]
        /// (docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 1; trước 28/12/2026 lấy nhầm dòng cấp L); cấp 70 tới 99 vì vậy nhận đúng số JX2
        /// </summary>
        public static double Xp(double jx2, double lvl, double rebirth)
        {
            int i = (int)Math.Floor(lvl); double need = i >= 1 && i < MatThatGen.JX2_NEED.Length ? MatThatGen.JX2_NEED[i] : 0;
            return need > 0 ? Js.Round(jx2 / need * World.XpNeed(lvl, rebirth)) : WorldBoss.Xp(jx2, lvl, rebirth);
        }
        /// <summary>Kinh nghiệm JX2 mỗi rương (bản miễn phí IB_VERSION 1: 160.000), cống hiến sư môn 25, không cộng khi đã quá 12.500</summary>
        public const double BOX_XP = 160000, BOX_SUMON = 25, SUMON_CAP = 12500;

        /* ---------- Đổi phần thưởng ở Tiếp dẫn sư môn (npc_master.lua backroom_get_reward) ---------- */
        /// <summary>Vật phẩm tiêu hao: Ngũ Hoa Tụ Nguyên Tán 5 tín vật cấp 1, Thất Hoa 8 tín vật cấp 1 cộng 50 vàng (TB_NORMAL_ITEM 2 tới 16)</summary>
        public static double PotTotem(int i) => i < 5 ? 5 : 8;
        public static double PotVang(int i) => i < 5 ? 0 : 50;
        /// <summary>Đổi tín vật cấp 2 lấy cấp 1 theo 1:1, cấp 3 lấy cấp 1 theo 1:2 (backroom_exchange_totem_confirm)</summary>
        public static double DownRate(int tier) => tier == 2 ? 1 : tier == 3 ? 2 : 0;
        /// <summary>
        /// Trang bị sư môn bộ 4 đổi bằng tín vật cấp 2, bộ 5 bằng tín vật cấp 3 (backroom_tbNeedTotem): mũ, áo, quần, hai món trang sức, vũ khí.
        /// Ô game: helm, armor, pants, ring (cả Bội lẫn Giới), weapon
        /// </summary>
        public static readonly string[] EQUIP_SLOT = { "helm", "armor", "pants", "ring", "weapon" };
        static readonly double[] EQ4 = { 110, 130, 110, 150, 240 }, EQ5 = { 240, 360, 240, 480, 720 };
        public static double EquipNeed(int gen, string slot) { int i = Array.IndexOf(EQUIP_SLOT, slot); return i < 0 ? 0 : gen == 4 ? EQ4[i] : gen == 5 ? EQ5[i] : 0; }
        public static int EquipTier(int gen) => gen == 4 ? 2 : gen == 5 ? 3 : 0;
        /// <summary>Tàn quyển trấn phái thượng, trung, hạ: 110, 300, 500 tín vật cấp 2 (TB_BOOK_REQUIRE)</summary>
        public static readonly double[] TAN_NEED = { 110, 300, 500 };

        /* ---------- Bảy phái (TB_FACTION_NAME, g_tbDialog, TB_TOTEM_INFO) ---------- */
        public static readonly MtFaction[] FACTIONS =
        {
            new MtFaction { Sect = "thieulam", Room = "La Hán Đường", Npc = "jx204_mtsm", NpcName = "Huyền Không",
                Say = "La Hán Đường đã tu sửa xong, thập bát La Hán đã quay về. Chúng đệ tử có thể vào trong tu tập, tham thiền, luyện võ.",
                Story = "Từ khi Thiếu Lâm tự được sáng lập, Đạt Ma viện, La Hán đường được dựng lên đến nay, võ nghệ Thiếu Lâm bắt đầu danh trấn thiên hạ. La Hán đường là nơi cư ngụ của các hộ tự võ tăng, võ nghệ cao thâm, có trách nhiệm canh giữ an toàn cho Thiếu Lâm tự. Bây giờ việc tu sửa đã xong, họ kiêm thêm việc ở Sư môn mật thất, giúp chúng đệ tử rèn luyện võ nghệ.",
                Warn = "Mật thất của bổn phái là La Hán đường, chỉ cho phép đệ tử bổn phái vào trong tu luyện. Trong đường có rất nhiều cao thủ, cần phải hết sức cẩn thận đó!",
                Totem = new[] { "tv_thieulam_1", "tv_thieulam_2", "tv_thieulam_3" }, TotemName = new[] { "Văn Thù Xá Lợi", "Phổ Hiền Xá Lợi", "Đại Minh Vương Xá Lợi" } },
            new MtFaction { Sect = "vodang", Room = "Huyền Vũ Phong", Npc = "jx312_mtsm", NpcName = "Tiết Vân Tranh",
                Say = "Mật thất của bổn phái là Huyền Vũ Phong, chỉ cho phép đệ tử của bổn phái vào, chỉ cần thi triển Thế Vân Tung thì có thể lên núi tu luyện.",
                Story = "Trong bảy mươi hai đỉnh núi ở Võ Đang sơn, chỉ có Huyền Vũ Phong mây phủ tứ bề, đẹp như tiên cảnh. Có rất nhiều cao sĩ trong phái lánh xa cõi đời tục lụy, ẩn thân tu luyện tại Huyền Vũ Phong, âm thầm bảo vệ an toàn cho tông phái. Đệ tử có gì chưa rõ trong lúc luyện võ, hay muốn thử thực lực của mình, đều có thể đến Huyền Vũ Phong thử một phen.",
                Warn = "Huyền Vũ Phong thanh tịnh yên bình, ẩn hiện trong mây, là nơi các chân nhân trong phái lánh đời luyện võ, chúng đệ tử có thể đến để nhận chỉ giáo!",
                Totem = new[] { "tv_vodang_1", "tv_vodang_2", "tv_vodang_3" }, TotemName = new[] { "Thiên Toàn Mộc", "Thiên Cơ Mộc", "Thiên Khu Mộc" } },
            new MtFaction { Sect = "ngami", Room = "Vô Tướng Gian", Npc = "jx303_mtsm", NpcName = "Tuệ Vân Sư Thái",
                Say = "Sư môn mật thất của bổn phái ở Vô Tướng Gian, chỉ có đệ tử bổn phái mới được phép đến đó để nhận chỉ giáo của tiền bối.",
                Story = "Phật pháp rời xa thập tướng, không ngã tướng, không chúng sinh tướng, đó gọi là vô tướng. Vô Tướng Gian được kiến tạo từ lúc bổn phái khai sơn lập phái. Võ công Nga My ngoài việc cường thân hộ thể còn dùng để cứu nhân độ thế. Trong Vô Tướng Gian có nhiều tiền bối tài năng xuất chúng của sư môn, chúng đệ tử có thể đến đó tham thiền ngộ Phật, tu luyện võ nghệ.",
                Warn = "Vô Tướng Gian là nơi tu luyện của các bậc tiền bối trong phái, chúng đệ tử có thể đến đó để nhận khảo nghiệm, kiểm tra trình độ võ học của bản thân!",
                Totem = new[] { "tv_ngami_1", "tv_ngami_2", "tv_ngami_3" }, TotemName = new[] { "Hoa sen", "Kim Liên Hoa", "Tịnh Bình Tiên Liễu" } },
            new MtFaction { Sect = "caibang", Room = "Hào Tung Cốc", Npc = "jx209_mtsm", NpcName = "Bàng Lã Vọng",
                Say = "Hào Tung Cốc là Sư môn mật thất của bổn bang, chỉ có đệ tử bổn bang mới có thể đến đó để rèn luyện!",
                Story = "Năm đó bang chúng ta tụ nghĩa ở Hào Tung Cốc, rầm rộ chưa từng thấy, đặt nền móng cho Cái Bang thành Thiên hạ đệ nhất bang. Trong bang chọn Hào Tung Cốc làm nơi tu luyện của sư môn, tập hợp truyền công trưởng lão, dựng nhiều cơ quan để chúng đệ tử nhớ lại sự anh dũng của tiền bối và siêng năng luyện võ.",
                Warn = "Ta là người truyền công của bổn bang, Hào Tung Cốc là tu luyện trường của sư môn, chúng đệ tử có thể vào đây để nhận khảo nghiệm, tu luyện ngày một tiến bộ!",
                Totem = new[] { "tv_caibang_1", "tv_caibang_2", "tv_caibang_3" }, TotemName = new[] { "Long Đầu Đại", "Tử Kim Bát", "Lục Ngọc Trượng" } },
            new MtFaction { Sect = "duongmon", Room = "Trúc Hải", Npc = "jx305_mtsm", NpcName = "Đường Tô Mạc",
                Say = "Đường Môn mật thất Trúc Hải, chỉ cho phép đệ tử của bổn môn vào, trong mật thất toàn là cao thủ tiền bối của bổn môn, phải hết sức cẩn thận đó!",
                Story = "Trúc Hải không thuộc tứ đại phòng của bổn môn, có quy tắc riêng. Cao thủ tiền bối của tứ đại phòng đều tập trung ở Trúc Hải nghiên cứu cạm bẫy, ám khí và hỏa khí mới. Chưa nắm rõ tâm pháp bổn môn thì chớ bén mảng đến, nhưng đệ tử có lòng tin thì nhất định sẽ được mở rộng tầm mắt.",
                Warn = "Mật thất Trúc Hải là nơi tập trung các cao thủ tiền bối ở tứ đại phòng của bổn môn, đệ tử nào đủ can đảm, hãy đến để so tài!",
                Totem = new[] { "tv_duongmon_1", "tv_duongmon_2", "tv_duongmon_3" }, TotemName = new[] { "Bạch Hỏa thạch", "Bí Độc phương", "Cơ quan bí lục" } },
            new MtFaction { Sect = "duonggia", Room = "Trung Võ Hiệu Trường", Npc = "jx219_mtsm", NpcName = "Dương Diên Chiêu",
                Say = "Trung Võ Hiệu Trường là nơi tu luyện của các đệ tử Dương Môn ta. Nhất định mọi người phải hết sức nỗ lực, mang vinh quang về cho Dương Gia!",
                Story = "Gia phụ Dương Nghiệp nhận thụ phong của triều đình, một lòng báo quốc, trấn thủ thiên môn trận. Con cháu Dương gia phải cần mẫn luyện võ, báo ơn triều đình, làm rạng uy danh Dương Gia quân.",
                Warn = "Dương Gia quân uy chấn thiên hạ, Trung Võ Hiệu Trường là thao trường khắc nghiệt nhất thiên hạ, không hề thua kém cấm quân, phải hết sức cẩn thận đó!",
                Totem = new[] { "tv_duonggia_1", "tv_duonggia_2", "tv_duonggia_3" }, TotemName = new[] { "Mã Đáng", "Tinh Bì Tiễn Đại", "Kim Cang Thuẫn" } },
            new MtFaction { Sect = "ngudoc", Room = "U Nan Quật", Npc = "jx407_mtsm", NpcName = "Câu Sách",
                Say = "Ngũ Độc mật thất ở U Nan Quật, chỉ cho phép đệ tử bổn giáo vào để luyện thi cổ, nhưng sống chết do trời định, ta phải cảnh báo chư vị điều đó!",
                Story = "Bổn giáo từ lúc Thi Thương, Cổ Thương sáng lập vẫn thường gặp hung thần ác thi và thiên niên độc cổ rất khó thu phục. Giáo phái cho thu thập những thi cổ hiếm thấy, tàng trữ ở U Nan Quật, phái cao thủ tiền bối đến nghiên cứu; dần dà những tiền bối này đều mất hết trí nhớ. Đệ tử có thể đến đây tu luyện, nhưng không ra được thì đừng trách sư môn không báo trước.",
                Warn = "U Nan Quật không giống Thi Thương và Cổ Thương, là mật thất của sư môn, chứa đầy nguy cơ, nếu không ra được cũng đừng trách sư môn vô tình đó!",
                Totem = new[] { "tv_ngudoc_1", "tv_ngudoc_2", "tv_ngudoc_3" }, TotemName = new[] { "Nhện Độc", "Rết độc", "Thi độc" } },
        };
        /// <summary>Chỉ số phái trong FACTIONS (cũng là chỉ số của MatThatGen), -1 là phái không có mật thất</summary>
        public static int FactionIdx(string sect) { for (int i = 0; i < FACTIONS.Length; i++) if (FACTIONS[i].Sect == sect) return i; return -1; }
        public static MtFaction Faction(string sect) { int i = FactionIdx(sect); return i < 0 ? null : FACTIONS[i]; }
        public static MtFaction FactionOfNpc(string npc) { foreach (var f in FACTIONS) if (f.Npc == npc) return f; return null; }

        /// <summary>
        /// Bảng ải của hệ phái JX2 (MatThatGen.ROUTES); nhánh game "votong" là 4, "daogia" 14, "jxN" là N (ChanVoData.RouteOf). Đường Môn Nhậm
        /// Hiệp (31) không có bảng riêng ở server, dùng bảng Đường Môn (6) [Đ]
        /// </summary>
        public static int RouteIdx(string branch)
        {
            int r = ChanVoData.RouteOf(branch); if (r == 31) r = 6;
            return Array.IndexOf(MatThatGen.ROUTES, r);
        }
        public static int RouteNo(string branch) { int i = RouteIdx(branch); return i < 0 ? 0 : MatThatGen.ROUTES[i]; }
        /// <summary>Giờ (giây) và số thủ vệ phải hạ của ải; ải 9 là giờ boss, 1 cao thủ</summary>
        public static double StageTime(int ri, int diff, int stage) => stage >= STAGES ? MatThatGen.BOSS_TIME[ri] : MatThatGen.TIME[ri][diff - 1][stage - 1];
        public static int StageNeed(int ri, int diff, int stage) => stage >= STAGES ? 1 : MatThatGen.NEED[ri][diff - 1][stage - 1];
        public static int StageCount(int ri, int diff, int stage) => stage >= STAGES ? 1 : MatThatGen.COUNT[ri][diff - 1][stage - 1];
        /// <summary>Khóa mẫu MatThatGen.MOBS của thủ vệ, cao thủ độ khó diff</summary>
        public static string GuardKey(int route, int diff) => "mt" + route + "_g" + diff;
        public static string BossKey(int route, int diff) => "mt" + route + "_b" + diff;

        /* ---------- Món hàng ---------- */
        /// <summary>Ô atlas jx2goods của tín vật thứ i (0..20, phái theo FACTIONS rồi cấp): 480 tới 499 rồi 540 (gen_goods.py MT_FIRST_CELL)</summary>
        public static int TotemCell(int i) => i < 20 ? 480 + i : 520 + i;
        static readonly string[] TOTEM_DESC = { "Tín vật mật thất sư môn cấp 1, đổi thuốc tiềm năng ở Tiếp dẫn sư môn.", "Tín vật mật thất sư môn cấp 2, đổi trang bị sư môn bộ 4, tàn quyển trấn phái ở Tiếp dẫn sư môn.", "Tín vật mật thất sư môn cấp 3, đổi trang bị sư môn bộ 5 ở Tiếp dẫn sư môn." };
        public static readonly Dictionary<string, GoodsLook> LOOKS = Looks();
        static Dictionary<string, GoodsLook> Looks()
        {
            var r = new Dictionary<string, GoodsLook>();
            for (int f = 0; f < FACTIONS.Length; f++)
                for (int t = 0; t < 3; t++)
                    r[FACTIONS[f].Totem[t]] = new GoodsLook { Name = FACTIONS[f].TotemName[t], Kind = "Tín vật sư môn", Desc = TOTEM_DESC[t], Art = "jx2goods:" + TotemCell(f * 3 + t), Quality = t + 1 };
            // Sư môn mật thất lệnh dùng chung tranh lệnh bài sư môn (skius_008 như server, tệp lenh_bai_su_mon của HanhCuoc)
            r[LENH] = new GoodsLook { Name = "Sư môn mật thất lệnh", Kind = "Thần bí", Desc = "Gục trong mật thất thì dùng 2 tấm để tiếp ải; 50 tấm đổi thêm một lần nhận bảo rương trong tuần ở Tiếp dẫn sư môn.", Art = "lenh_bai_su_mon", Quality = 2 };
            return r;
        }
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Tín vật cấp tier (1..3) của phái sect; null khi phái không có mật thất</summary>
        public static string Totem(string sect, int tier) { var f = Faction(sect); return f == null || tier < 1 || tier > 3 ? null : f.Totem[tier - 1]; }

        /* ---------- NPC ---------- */
        /// <summary>
        /// Bảy Tiếp dẫn sư môn ở đất môn phái (npc_master.lua backroom_main: Huyền Không 205/204, Tiết Vân Tranh 233/204, Tuệ Vân Sư Thái 214/191,
        /// Bàng Lã Vọng 191/200, Đường Tô Mạc 209/183, Dương Diên Chiêu 192/183, Câu Sách 196/197), chỗ đứng ở MatThatGen.RECEPT. Server không
        /// có mẫu riêng: mượn dáng sư phụ lưu phái đầu tiên của map [Đ]
        /// </summary>
        public static readonly List<NpcDef> NPCS = Npcs();
        static List<NpcDef> Npcs()
        {
            var r = new List<NpcDef>();
            for (int i = 0; i < FACTIONS.Length; i++)
            {
                var f = FACTIONS[i]; string map = MatThatGen.SECT_MAP[i]; Look look = null;
                foreach (var n in Jx2Maps.NPCS) if (n.Map == map && n.Role == "suphu") { look = n.Look; break; }
                r.Add(new NpcDef { Id = f.Npc, Name = f.NpcName, Role = ROLE, Map = map, X = MatThatGen.RECEPT[i][0], Y = MatThatGen.RECEPT[i][1], Look = look ?? new Look { Body = "human", C1 = "#6a4a2a", C2 = "#2a1a10", C3 = "#d9b36a" }, Hint = "Tiếp dẫn sư môn, vào " + NAME });
            }
            return r;
        }
    }
}
