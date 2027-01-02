// Lôi đài tỉ thí với đấu thủ máy (docs/thiet-ke/diem-va-tui.md mục 4; chủ dự án duyệt 20/12/2026).
namespace LacKiem.Data
{
    /// <summary>Một mức đối thủ: công trạng khi thắng. K (hệ số chỉ số so với người chơi) không còn dùng từ 26/12/2026: đấu thủ là nhân vật đầy
    /// đủ dựng theo hạng (Data/FighterBuild.cs, docs/thiet-ke/loi-dai-ai.md mục 9)</summary>
    public class ArenaTier
    {
        public string Name;
        public double K, Merit;
    }

    public static class Arena
    {
        /// <summary>Điều kiện tham gia</summary>
        public const double MIN_LVL = 20, MIN_FAME = 200;
        /// <summary>Thời gian một trận (giây); hết giờ là thua. Chủ dự án 26/12/2026: 3 phút (trước là 90 giây)</summary>
        public const double TIME = 180;
        /// <summary>Số trận tính thưởng mỗi ngày; đủ số này được DAY_FAME danh vọng</summary>
        public const double DAY_FIGHTS = 10, DAY_FAME = 5;
        /// <summary>Thua một trận tính thưởng: công trạng an ủi và danh vọng bị trừ. Trận ngoài lượt tính thưởng không được, không mất gì</summary>
        public const double LOSE_MERIT = 3, LOSE_FAME = 2;
        /// <summary>Đếm ngược trước trận (giây): hai bên đứng yên, đồng hồ trận chưa chạy</summary>
        public const double READY = 3;
        /// <summary>Ba mức đối thủ, tên theo docs/thiet-ke/giao-dien/loi-dai.md</summary>
        public static readonly ArenaTier[] TIERS =
        {
            new ArenaTier { Name = "Luyện Tay Chân", K = 0.8, Merit = 10 }, new ArenaTier { Name = "Kỳ Phùng Địch Thủ", K = 1, Merit = 20 }, new ArenaTier { Name = "Liều Mạng Một Phen", K = 1.3, Merit = 35 },
        };
        /// <summary>
        /// Đấu thủ đánh như người chơi (chủ dự án 20/12/2026: "bot phải giống người, mạnh hơn cũng được"; không độn máu, không bớt
        /// công): chiêu là chiêu của phái với thời gian niệm, hồi chiêu, số luồng, vùng, hiệu ứng xấu như của người chơi. Trước 26/12/2026
        /// chỉ số là bản sao chỉ số người chơi nhân K; từ đó là nhân vật đầy đủ cùng cấp (đồ bộ, chiêu, tiềm năng) tính bằng CalcStats.
        /// </summary>
        /// <summary>
        /// Sát thương, độc và khiên giữa người với người trên lôi đài nhân hệ số này, cho cả hai chiều như nhau. Chủ dự án 24/12/2026: đúng 1
        /// như PK giang hồ và chiến trường, đánh thật vì phòng thủ hai bên đã giảm. Trước là 0,07, vì một đòn của nhân vật cấp 60 đủ chiêu
        /// lấy khoảng 70% máu của chính nó: hai bản sao đánh nhau không giảm thì trận xong trong 5 giây, ai ra tay trước thắng. Số đo bên
        /// dưới làm với 0,07.
        /// </summary>
        public const double PVP_DMG = 1;
        /// <summary>Mỗi bên uống tối đa POTS bình sinh lực mỗi trận; đấu thủ uống khi máu dưới POT_AT, cùng bậc bình người chơi mang</summary>
        public const int POTS = 3; public const double POT_AT = 0.45;
        // Đo 20/12/2026 với bộ não cũ (FOE_THINK 1,4 giây giữa hai chiêu, né theo DODGE_P, lùi KITE_STEP ô): xem lịch sử git. Từ 26/12/2026
        // tay nghề đấu thủ theo hạng ở ArenaAi.TIERS, bộ não ở Sim/Game.Duel.Brain.cs, số đo ở docs/thiet-ke/loi-dai-ai.md mục 6.
        /// <summary>Đấu thủ đánh xa bị áp sát dưới KITE_NEAR ô thì ưu tiên chiêu khống chế để cắt đuôi (bộ não PK giang hồ và lôi đài)</summary>
        public const double KITE_NEAR = 3;
        /// <summary>Đấu thủ cận chiến lướt vào ngay khi người chơi cách xa hơn chừng này ô</summary>
        public const double RUSH_FROM = 2.5;
        /// <summary>
        /// Map lôi đài: sàn DECK × DECK ô đi được hết (48 ô mỗi cạnh, gấp ba bản thiết kế 16 ô theo ý chủ dự án 20/12/2026), bao quanh là vành chặn 2 ô (chỗ đặt mép đài, khán đài, cờ). Không nằm trong World.MAPS
        /// để Thần hành, auto, nhiệm vụ sư môn không thấy nó; Game.GetMap tự nhận id này. Vào bằng StartDuel, ra bằng LeaveArena.
        /// </summary>
        public const string MAP = "loidai";
        public const double DECK = 48, RIM = 2;
        /// <summary>Hai bên đứng cách tâm đài chừng này ô theo mỗi trục lúc vào trận</summary>
        public const double START = 4;
        public static readonly LacKiem.Core.MapDef MAP_DEF = new LacKiem.Core.MapDef
        {
            Id = MAP, Name = "Lôi Đài", Desc = "", Min = 1, Max = 125, Size = DECK + RIM * 2, Seed = 1, Theme = "town", Town = true, Hub = "lacha", Kind = "dai",
            Camps = new System.Collections.Generic.List<LacKiem.Core.CampDef>(),
        };
        /// <summary>Phông của sân đấu theo mức (chủ dự án duyệt 20/12/2026): sân đá, sân thượng neon, biển mây</summary>
        public static readonly string[] SCENES = { "phong_san_da", "phong_san_thuong", "phong_bien_may" };
        /// <summary>Vai của NPC giữ đài (NpcDef.Role)</summary>
        public const string ROLE = "arena", NPC = "daichu";
        public static readonly string[] SECTS = { "thieulam", "vodang", "ngami", "duongmon", "ngudoc" };
        /// <summary>
        /// Phái được chọn làm đấu thủ: phái có bộ chiêu theo nhánh. Từ save bản 17 (21/12/2026) mọi nhánh là chiêu sinh từ JX2 và năm
        /// phái đều có nhánh, nên cả năm phái lên đài; đấu thủ dùng chiêu JX2 của nhánh đầu (Game.FoeSkills).
        /// </summary>
        public static System.Collections.Generic.List<string> ReadySects()
        {
            var r = new System.Collections.Generic.List<string>();
            // Phái tạm đóng (Skills.CLOSED_SECTS) không lên đài
            foreach (var s in SECTS) if (!Skills.Closed(s) && Skills.OpenBranchesOf(s).Count > 0) r.Add(s);
            if (r.Count == 0) r.AddRange(SECTS);
            return r;
        }
        /// <summary>Khóa trong c.Mats: ngày (GMT+7) của bộ đếm, số trận tính thưởng đã đánh hôm đó (không đổi hình dạng save)</summary>
        public const string K_DAY = "ld_ngay", K_N = "ld_tran";
    }
}
