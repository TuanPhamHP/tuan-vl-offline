// Port của src/bot/config.ts.
using LacKiem.Core;

namespace LacKiem.Bot
{
    public class BotCfg
    {
        /// <summary>Chiến đấu</summary>
        /// <summary>Bản đồ luyện công khi không có việc nhiệm vụ làm được; rỗng là tự chọn theo cấp</summary>
        public string Map; public bool Boss; public bool Elite; public bool Dodge; public bool Kite;
        public double LvlOver; public double Pull; public JsMap<bool> Skills;
        /// <summary>Hồi phục</summary>
        public double HpAt; public double MpAt; public double PotMin; public double PotBuy; public bool ReviveHere;
        /// <summary>Đồ đạc. EnhanceTo không còn dùng: auto không tự cường hóa từ 28/12/2026 (docs/thiet-ke/gia-cho-cuong-hoa.md), giữ để đọc save cũ</summary>
        public double PickQ; public bool PickGold; public double SellQ; public double BreakQ; public bool AutoEquip; public double EnhanceTo; public double RepairAt;
        /// <summary>Phát triển</summary>
        public bool Attr; public bool SkillUp;
        /// <summary>Dùng Đấu hồn khi đánh boss mà sát khí thiếu cho chiêu trấn phái (Bot.DauHon); mặc định tắt vì Đấu hồn là hàng hiếm</summary>
        public bool DauHon;
        /// <summary>Phái tự bái sư khi đủ cấp (SectId); rỗng là để người chơi tự chọn</summary>
        public string AutoSect;
        /// <summary>Nhánh tự chọn khi phái có nhánh (BranchDef.Id); rỗng là nhánh đầu của phái</summary>
        public string AutoBranch;
        /// <summary>Tự nhận và làm nhiệm vụ cốt truyện, thế giới (the-gioi-v2.md mục 4); tắt thì auto chỉ làm chính tuyến, truy nã quái, luyện công</summary>
        public bool SideQuests;
        /// <summary>Tự nhận và làm nhiệm vụ sư môn ở sứ giả môn phái (nhiem-vu-v2.md mục 6) khi đã nhập môn; tắt thì auto không đụng tới việc sư môn</summary>
        public bool SectJobs;
        /// <summary>
        /// Tự làm việc danh vọng ba phe (docs/thiet-ke/danh-vong.md mục 5): chuỗi dẫn nhập ở NPC phe từ cấp 80, ba việc ngày, việc tuần khi phe
        /// đã mở, chỉ khi vừa sức; dùng vật phẩm danh vọng khi phe đã mở. Tắt thì auto không đụng tới việc danh vọng
        /// </summary>
        public bool DvJobs;
        /// <summary>
        /// Tự làm việc hằng ngày của Võ Lâm Sứ Giả (việc cá nhân, từ cấp 70) và chuỗi việc Thương Hội (từ cấp 73, đủ danh vọng, điểm sư môn) như
        /// việc sư môn (docs/thiet-ke/su-gia-thuong-hoi.md mục 5). Tắt thì auto không đụng tới hai việc này
        /// </summary>
        public bool DailyJobs;
        /// <summary>
        /// Tự đưa thư hằng ngày cho Dã Tẩu (Data/DuaThu.cs, Bot/Bot.DuaThu.cs; chủ dự án 29/12/2026): rảnh tay thì nhận thư ở Dã Tẩu gần nhất,
        /// đưa tới người nhận, lặp tới đủ DuaThu.PER_DAY lá trong ngày. Khác SectJobs, DailyJobs, cờ này có tác dụng cả trong game (AutoQuest tắt:
        /// rời chỗ đang đánh đi đưa thư rồi quay lại như boss thế giới) lẫn trong sim. Có công tắc riêng trong Cài đặt; save cũ thiếu trường thì
        /// lấy mặc định bật (SaveFile.Parse bù trường theo DefaultBot)
        /// </summary>
        public bool LetterJobs;
        /// <summary>
        /// Auto tự làm việc ngoài đánh quái: nhiệm vụ mọi dòng, truy nã quái, bái sư, về thành mua thuốc, bán đồ, sửa đồ, đổi bãi theo cấp.
        /// Chủ dự án chốt 19/12/2026: trong game auto CHỈ tự đánh quái quanh chỗ bật và nhặt đồ, nhiệm vụ làm bằng tay, nên mặc định tắt
        /// và không có công tắc trong Cài đặt. Sim bật lên (Chars.SimChar) để đo nhịp độ cả chương như trước.
        /// </summary>
        public bool AutoQuest;

        /// <summary>Bản sao nông, thay cho spread { ...cfg } (Skills dùng chung tham chiếu như JS)</summary>
        public BotCfg Clone() => (BotCfg)MemberwiseClone();
    }

    public static class BotConfig
    {
        public static BotCfg DefaultBot() => new BotCfg
        {
            Map = "", Boss = true, Elite = true, Dodge = true, Kite = true, LvlOver = 1, Pull = 2, Skills = new JsMap<bool>(),
            HpAt = 0.6, MpAt = 0.25, PotMin = 2, PotBuy = 30, ReviveHere = false,
            PickQ = 0, PickGold = true, SellQ = 0, BreakQ = 2, AutoEquip = true, EnhanceTo = 0, RepairAt = 0.2,
            Attr = true, SkillUp = true, AutoSect = "", AutoBranch = "", SideQuests = true, SectJobs = true, DvJobs = true, DailyJobs = true, LetterJobs = true, AutoQuest = false,
        };

        /// <summary>Bán kính (ô) quanh chỗ bật auto mà auto tìm quái khi chỉ đánh và nhặt (AutoQuest tắt)</summary>
        public const double ANCHOR_R = 16;
        /// <summary>
        /// Thuốc JX2 hồi dần (Game.Pots.cs): auto uống sớm hơn ngưỡng HpAt, MpAt của người chơi đặt thêm POT_EARLY phần lượng tối đa (trần
        /// POT_AT_MAX), dưới CC_AT sinh lực thì uống Cửu Chuyển Hoàn Hồn Đan nếu có (hồi đầy ngay) [Đ]
        /// </summary>
        public const double POT_EARLY = 0.2, POT_AT_MAX = 0.9, CC_AT = 0.25;
        /// <summary>Trong phó bản, auto chờ chừng này giây cho người chơi tự chọn (lời đáp, sang ải kế) rồi mới chọn thay</summary>
        public const double DUNGEON_WAIT = 3;
        /// <summary>Chết chừng này lần trong 7 phút ở chế độ chỉ đánh và nhặt thì auto tự tắt (bãi quá sức)</summary>
        public const int ANCHOR_DEATHS = 3;
        /// <summary>Đang ngồi tấu cầm khúc (Game.Playing) mà không còn quái trong vòng khúc chừng này giây thì auto dừng khúc, đứng dậy</summary>
        public const double SONG_IDLE = 2;
    }
}
