// Lôi đài tỉ thí với đấu thủ máy (docs/thiet-ke/diem-va-tui.md mục 4; chủ dự án duyệt 20/12/2026).
namespace LacKiem.Data
{
    /// <summary>Một mức đối thủ: hệ số chỉ số so với người chơi và công trạng khi thắng</summary>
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
        /// công): chỉ số là bản sao chỉ số người chơi nhân hệ số mức, chiêu là chiêu của phái với thời gian niệm, hồi chiêu, số luồng,
        /// vùng, hiệu ứng xấu như của người chơi. Mức hệ số 1 là đúng một bản sao của người chơi.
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
        /// <summary>Giây đấu thủ ngập ngừng giữa hai chiêu, như người bấm tay; không có thì nó nối chiêu khít từng nhịp và auto không thắng nổi</summary>
        public const double FOE_THINK = 1.4;
        // Đo 20/12/2026 sau khi đấu thủ biết né chiêu, phủ hiệu ứng xấu, khống chế rồi mới dồn chiêu lớn (Võ Đang Đạo Gia thử nhanh
        // cấp 60, 12 trận mỗi dòng). Người chơi bật chiêu tăng sức lúc đếm ngược, dồn hai chiêu lớn rồi để auto đánh tiếp: mức 0,8
        // thắng 12/12, khoảng 36 giây; mức 1 (bản sao) thắng 9/12, khoảng 58 giây; mức 1,3 thua 12/12, khoảng 43 giây. Chỉ bật auto
        // từ đầu: mức 0,8 thắng 12/12, mức 1 thua 12/12 (khoảng 48 giây), mức 1,3 thua 12/12. Mức bản sao rất nhạy với FOE_THINK:
        // 1,2 giây thì cách chơi trên chỉ thắng 2/12, 1,3 giây 3/12, 1,6 giây 11/12.
        // Trước đó (cùng ngày) chủ dự án báo dồn Vạn Kiếm Quy Tông và Chân Vũ Thất Tiệt Kiếm là thắng trong 7 giây: đấu thủ khi ấy chỉ
        // lấy chiêu theo cấp mở nên thiếu chiêu của nhân vật thử nhanh, và hệ số 0,12 để hai chiêu lớn lấy gần hết máu.
        /// <summary>Đấu thủ đánh xa bị áp sát dưới KITE_NEAR ô thì lùi ra KITE_STEP ô rồi mới đánh tiếp, mỗi KITE_CD giây một lần</summary>
        public const double KITE_NEAR = 3, KITE_STEP = 4.5, KITE_CD = 3.5;
        /// <summary>
        /// Né chiêu: đấu thủ đang đứng trong vùng chiêu của người chơi, hoặc trong tầm chiêu quanh thân người chơi đang niệm, thì chạy
        /// ra ngoài với xác suất DODGE_P, mỗi DODGE_CD giây xét một lần; vùng phải chạy xa hơn DODGE_MAX ô mới thoát thì chịu trận.
        /// Đang niệm chiêu thì không né (đã ra tay thì phải đánh hết đòn, như người chơi).
        /// </summary>
        public const double DODGE_P = 0.65, DODGE_CD = 2.5, DODGE_MAX = 3.5;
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
            foreach (var s in SECTS) if (Skills.BranchesOf(s).Count > 0) r.Add(s);
            if (r.Count == 0) r.AddRange(SECTS);
            return r;
        }
        /// <summary>Khóa trong c.Mats: ngày (GMT+7) của bộ đếm, số trận tính thưởng đã đánh hôm đó (không đổi hình dạng save)</summary>
        public const string K_DAY = "ld_ngay", K_N = "ld_tran";
    }
}
