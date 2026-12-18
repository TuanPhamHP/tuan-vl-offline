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
        /// <summary>Đồ đạc</summary>
        public double PickQ; public bool PickGold; public double SellQ; public double BreakQ; public bool AutoEquip; public double EnhanceTo; public double RepairAt;
        /// <summary>Phát triển</summary>
        public bool Attr; public bool SkillUp;
        /// <summary>Phái tự bái sư khi đủ cấp (SectId); rỗng là để người chơi tự chọn</summary>
        public string AutoSect;
        /// <summary>Nhánh tự chọn khi phái có nhánh (BranchDef.Id); rỗng là nhánh đầu của phái</summary>
        public string AutoBranch;

        /// <summary>Bản sao nông, thay cho spread { ...cfg } (Skills dùng chung tham chiếu như JS)</summary>
        public BotCfg Clone() => (BotCfg)MemberwiseClone();
    }

    public static class BotConfig
    {
        public static BotCfg DefaultBot() => new BotCfg
        {
            Map = "", Boss = true, Elite = true, Dodge = true, Kite = true, LvlOver = 1, Pull = 2, Skills = new JsMap<bool>(),
            HpAt = 0.6, MpAt = 0.25, PotMin = 2, PotBuy = 30, ReviveHere = false,
            PickQ = 0, PickGold = true, SellQ = 0, BreakQ = 2, AutoEquip = true, EnhanceTo = 7, RepairAt = 0.2,
            Attr = true, SkillUp = true, AutoSect = "", AutoBranch = "",
        };
    }
}
