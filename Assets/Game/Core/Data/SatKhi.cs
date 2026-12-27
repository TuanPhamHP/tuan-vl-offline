// Sát khí (Momentum, 杀气) của JX2 và hai món nạp sát khí Đấu hồn (2,1,1157), Nghịch Lân (2,1,1156) theo server (docs/thiet-ke/sat-khi.md;
// nghiên cứu ~/personal/jx2-combat-formula/research/sat-khi/sat-khi.md; chủ dự án chốt 27/12/2026). Sát khí là số nguyên 0 tới 10 (trần cứng
// của engine KPlayerMomentum), chỉ chạy khi đã học chiêu trấn phái (SkillDef.Sk): tăng theo giờ online và khi hạ quái, boss, người; giảm khi
// tung chiêu trấn phái và khi offline. Chiến trường, lôi đài cấm trấn phái và không có sát khí như VNG về sau; phó bản khóa tăng (phần lớn xóa
// về 0 lúc vào). Lưu ở c.Mats (không đổi SAVE_V). Luật chạy ở Sim/Game.SatKhi.cs.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class SatKhi
    {
        /// <summary>Trần sát khí (engine gán cứng 0xa ở KPlayerMomentum +0xC)</summary>
        public const double MAX = 10;

        /* ---------- Tăng, giảm (settings/player/momentum.ini [General]; cặp A,B: cộng A mỗi B lần) ---------- */
        /// <summary>Online: +1 mỗi 360 giây (nhịp online của engine, theo đồng hồ game c.Clock để sim tất định)</summary>
        public const double ONLINE_S = 360;
        /// <summary>Offline: −1 mỗi 360 giây lúc nạp nhân vật; thời gian vắng mặt chạy bù cũng tính như offline (chủ dự án 27/12/2026)</summary>
        public const double OFFLINE_S = 360;
        /// <summary>Hạ quái thường: +1 mỗi 100 con (A,B = 1,100)</summary>
        public const double KILL_MOB_N = 100;
        /// <summary>Hạ boss, kể cả quái xanh (tinh anh, NPC cờ 0x4000): +1 mỗi con (1,1)</summary>
        public const double KILL_BOSS_N = 1;
        /// <summary>Hạ người chơi: +1 mỗi 2 người (1,2). Bị giết thì không được gì (B = 0, luật tắt)</summary>
        public const double KILL_PC_N = 2;
        /// <summary>Học cấp 1 chiêu trấn phái: sư phụ cho 10 điểm (玄悲.lua:318-340, faction_head.lua:798-805)</summary>
        public const double LEARN_GIFT = 10;

        /* ---------- Luyện cấp 6–10 bằng số lần tung (skill_need_practice, skill_level_practice; 17173 ngày 18/01/2013) ---------- */
        /// <summary>Đang ở cấp từ PRACTICE_FROM tới dưới PRACTICE_TO (5 tới 9): mỗi lần tung +1 điểm luyện, đủ PRACTICE thì lên một cấp</summary>
        public const double PRACTICE_FROM = 5, PRACTICE_TO = 10, PRACTICE = 100;

        /* ---------- Đối thủ máy ---------- */
        /// <summary>Bot giang hồ PK ở map thường: sát khí lúc hiện thân [Đ]; không tích thêm</summary>
        public const double FOE_START = 10;
        /// <summary>
        /// Boss NPC tung chiêu trấn phái (boss sư môn, boss thế giới): NPC không có sát khí, giữ giãn cách 60 giây như hồi chiêu cũ của game [Đ]
        /// </summary>
        public const double NPC_CD = 60;

        /// <summary>Chiêu trấn phái phòng thân: auto tung khi sinh lực dưới GUARD_HP (Dịch Cân Kinh, Vạn Tướng Thần Công, Càn Khôn Đại Na Di)</summary>
        public static readonly string[] GUARD = { "jx32", "jx89", "jx1066" };
        public const double GUARD_HP = 0.5;
        /// <summary>Auto tung trấn phái khi đông từ chừng này quái trong tầm chiêu</summary>
        public const int CROWD = 3;

        /* ---------- Lưu ở c.Mats ---------- */
        /// <summary>Trị sát khí; bộ đếm hạ quái thường, hạ người (engine không lưu bộ đếm, game lưu theo chủ dự án); điểm luyện của chiêu (thêm id chiêu)</summary>
        public const string K_SK = "sk", K_MOB = "sk_quai", K_PC = "sk_nguoi", K_PRACTICE = "sk_luyen_";

        /* ---------- Phó bản (missionbase.lua, tmission.lua: bClearMomentum, bForbitMomentum) ---------- */
        /// <summary>
        /// Phó bản giữ số ô mang vào nhưng khóa tăng: Địa Huyền Cung (dixuangong/mission.lua:41-45), Kiếm Đãng Yến Vân (86.ini:44-47). Phó bản
        /// khác (Tàng Kiếm, Vạn Kiếm Trũng, Thái Nhất Tháp, Lương Sơn) xóa về 0 lúc vào và khóa tăng
        /// </summary>
        public static readonly string[] DUN_KEEP = { DiaHuyenCung.ID, YenVan.ID };
        public static bool DunClears(string dungeonId) => Array.IndexOf(DUN_KEEP, dungeonId) < 0;

        /// <summary>Ô sát khí một lần tung chiêu sd (đã dựng theo cấp, Skills.At); 0 khi chiêu không tiêu sát khí</summary>
        public static double Cost(SkillDef sd) => sd?.Sk ?? 0;
        public static bool IsGuard(string id) => Array.IndexOf(GUARD, id) >= 0;

        static Dictionary<string, string> tranOf;
        /// <summary>Chiêu trấn phái (chiêu có Sk) của nhánh; null khi nhánh không có. Mỗi nhánh JX2 có đúng một chiêu như vậy</summary>
        public static string TranOf(string branch)
        {
            if (string.IsNullOrEmpty(branch)) return null;
            if (tranOf == null)
            {
                var d = new Dictionary<string, string>();
                foreach (var s in Skills.SKILLS) if (s.Sk > 0 && !string.IsNullOrEmpty(s.Branch) && !d.ContainsKey(s.Branch)) d[s.Branch] = s.Id;
                tranOf = d;
            }
            return tranOf.TryGetValue(branch, out var id) ? id : null;
        }

        /* ---------- Đấu hồn, Nghịch Lân (other.txt dòng 1007-1008, script item_billing/shaqilei.lua) ---------- */
        public const string DAU_HON = "dau_hon", NGHICH_LAN = "nghich_lan";
        /// <summary>Ô atlas jx2goods (gen_goods.py SK_FIRST_CELL, ô cố định AT): Đấu hồn coll_051a0.spr, Nghịch Lân coll_106a0.spr</summary>
        public const int CELL = 318;
        /// <summary>
        /// Giá Ngự Các của Đấu hồn: 15 linh thạch một viên (chủ dự án chốt 27/12/2026, thay giá cũ 35 xu theo thương nhân Tài Nguyên Chiến);
        /// Ngự Các khóa theo LSK_RATE. Server không bày món này ở Ngự Các
        /// </summary>
        public const double DAU_HON_LST = 15;
        public static bool IsGoods(string id) => id == DAU_HON || id == NGHICH_LAN;
        /// <summary>Tên, lời dẫn của other.txt; món không chồng ở server (chồng tối đa 1), game cho chồng như món hàng khác; hạn 7 tới 30 ngày bỏ [Đ]</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [DAU_HON] = new GoodsLook { Name = "Đấu hồn", Kind = "Thần bí", Desc = "Anh hùng cái thế, thách thức cả số mệnh. (Chuột phải sử dụng, sát khí tăng 10 điểm)", Art = "jx2goods:" + CELL, Quality = 3 },
            [NGHICH_LAN] = new GoodsLook { Name = "Nghịch Lân", Kind = "Thần bí", Desc = "Rồng có vẩy ngược, chạm vào sẽ nổi giận. (Chuột phải sử dụng, sát khí tăng 1 điểm)", Art = "jx2goods:" + (CELL + 1), Quality = 2 },
        };
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id) =>
            id == DAU_HON ? "Dùng: trị sát khí thành " + Js.Grp(MAX) + ". Chỉ dùng được khi đã học chiêu trấn phái và sát khí dưới " + Js.Grp(MAX) + "."
            : id == NGHICH_LAN ? "Dùng: trị sát khí cộng 1. Chỉ dùng được khi đã học chiêu trấn phái và sát khí dưới " + Js.Grp(MAX) + "."
            : null;
        /// <summary>Lời server khi sát khí đã đủ (shaqilei.lua dòng 71-74)</summary>
        public const string SAY_FULL = "Trị sát khí hiện tại của bạn là 10, không thể sử dụng";
    }
}
