// Số liệu bộ não đấu thủ lôi đài (docs/thiet-ke/loi-dai-ai.md mục 2; chủ dự án giao 26/12/2026: "bot pk lôi đài phải cực giỏi giống người pk").
// Từ vòng 3 chỉ số của đấu thủ lấy từ nhân vật đầy đủ (Chars.BuildFighter, Data/FighterBuild.cs); bảng này chỉ đổi tay nghề theo hạng.
namespace LacKiem.Data
{
    /// <summary>Tay nghề của đấu thủ ở một hạng (Arena.TIERS cùng chỉ số)</summary>
    public class ArenaSkill
    {
        /// <summary>Tay nghề 0..1 của bộ não PK (PcState.Knack): phản xạ né, xác suất né, đón đầu chiêu nhắm đất</summary>
        public double Knack;
        /// <summary>Giây nghĩ giữa hai chiêu (lệch ngẫu nhiên 0,7 tới 1,3 lần), và giây nghĩ khi đang nối combo</summary>
        public double Think, ComboGap;
        /// <summary>Giây nghỉ sau đòn thường (người giữ phím đánh thường gần như không nghỉ)</summary>
        public double BasicGap;
        /// <summary>Uống bình sinh lực khi máu dưới PotAt; dưới PotHi khi vừa thoát khống chế hay người chơi giữ chiêu lớn sẵn sàng</summary>
        public double PotAt, PotHi;
        /// <summary>Hệ số dùng khinh công (0 không dùng, 1 dùng mỗi khi có lợi)</summary>
        public double Leap;
        /// <summary>Xác suất đi ngang vòng quanh người chơi khi rảnh giữa hai chiêu (mỗi lần cân nhắc)</summary>
        public double Strafe;
        /// <summary>Có theo dõi hồi chiêu người chơi để chọn lúc dồn không; có đọc chiêu người chơi đang vận để chen không</summary>
        public bool Read;
    }

    public static class ArenaAi
    {
        /// <summary>Ba hạng theo thứ tự Arena.TIERS: Luyện Tay Chân như người mới biết PK, Kỳ Phùng như người chơi khá, Liều Mạng như cao thủ</summary>
        public static readonly ArenaSkill[] TIERS =
        {
            new ArenaSkill { Knack = 0.55, Think = 0.9, ComboGap = 0.35, BasicGap = 0.25, PotAt = 0.4, PotHi = 0.5, Leap = 0.35, Strafe = 0.3, Read = false },
            new ArenaSkill { Knack = 0.8, Think = 0.5, ComboGap = 0.18, BasicGap = 0.1, PotAt = 0.5, PotHi = 0.6, Leap = 0.7, Strafe = 0.45, Read = true },
            new ArenaSkill { Knack = 1, Think = 0.25, ComboGap = 0.08, BasicGap = 0.03, PotAt = 0.55, PotHi = 0.65, Leap = 1, Strafe = 0.5, Read = true },
        };
        /// <summary>Uống bình nội lực khi nội lực dưới chừng này phần</summary>
        public const double MP_POT_AT = 0.35;
        /// <summary>Chiêu lớn: hồi chiêu từ BIG_CD giây (hay sát thương cao nhất bộ)</summary>
        public const double BIG_CD = 15;
        /// <summary>Đánh xa: dải giữ tầm tối thiểu, và phần tầm chiêu xa nhất dùng làm mép ngoài (không quá FAR_MAX ô)</summary>
        public const double NEAR_MIN = 3, FAR_K = 0.85, FAR_MAX = 8;
        /// <summary>Người chơi cách dưới ESCAPE ô thì đấu thủ đánh xa khinh công thoát (khi có lợi)</summary>
        public const double ESCAPE = 2.5;
        /// <summary>Giây tối thiểu giữa hai lần khinh công thoát khi bị áp sát (vòng 3: thoát liên tục làm mất lượt đánh)</summary>
        public const double ESCAPE_CD = 5;
        /// <summary>Cận chiến khinh công áp sát khi người chơi cách quá GAP_LEAP ô; đáp cách người chơi LAND_GAP ô</summary>
        public const double GAP_LEAP = 4.5, LAND_GAP = 1.5;
        /// <summary>Người chơi đứng yên quá STILL giây thì chiêu nhắm đất, chiêu vùng được cộng điểm</summary>
        public const double STILL = 1.2;
        /// <summary>Người chơi vận chiêu dài từ LONG_CAST giây là lúc chen chiêu nhanh (ra đòn tới FAST_CAST giây)</summary>
        public const double LONG_CAST = 0.8, FAST_CAST = 0.55;
        /// <summary>Ân hạn sau khi khống chế tan mà chuỗi combo vẫn tính (giây)</summary>
        public const double COMBO_GRACE = 0.6;
        /// <summary>Quỹ thể lực khinh công của đấu thủ như người chơi ở chế độ PK (Jx2Combat.STAMINA_BASE, QG_STAMINA mỗi cú, hồi STAMINA_REGEN_FIGHT)</summary>
        public const double STAMINA = 100;
        /// <summary>Đi ngang: dài mỗi bước (ô), giây giữa hai lần cân nhắc</summary>
        public const double STRAFE_STEP = 2.2, STRAFE_EVERY = 1.6;

        /// <summary>Giới tính đấu thủ theo tên (ArenaText.FIGHTERS chỉ có tên, biệt hiệu): Nga Mi đều là nữ, Ngũ Độc có ba nữ</summary>
        public static bool Female(string sect, string name) => sect == "ngami" || name == "Hà Xà Xà" || name == "Phượng Bếp" || name == "Hạt Tử Nương";

        /// <summary>
        /// Nhánh đấu thủ được dùng: mọi nhánh của phái. Từ vòng 3 (26/12/2026) đấu thủ có tụ khí Thất Bảo nên Võ Tông lên đài được
        /// </summary>
        public static System.Collections.Generic.List<string> Branches(string sect)
        {
            var r = new System.Collections.Generic.List<string>();
            foreach (var b in Skills.OpenBranchesOf(sect)) r.Add(b.Id);
            return r;
        }
    }
}
