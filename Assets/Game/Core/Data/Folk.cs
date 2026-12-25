// Trò chơi dân gian có thưởng ở NPC "Trò chơi dân gian" mọi thành (chủ dự án 22/12/2026). Trò đầu tiên: Oẳn tù xì, cược Linh Thạch.
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>Một trò trong bảng chọn trò của NPC: id, tên hiển thị, một câu giới thiệu; Ready false là trò chưa mở (hiện mờ)</summary>
    public sealed class FolkGame { public string Id, Name, Desc; public bool Ready; }

    public static class Folk
    {
        /// <summary>Vai NPC (NpcDef.Role) và tên NPC đứng ở mọi thành (Tools/Jx2Gen/jx2link.py MIN_ROLES dựng cạnh điểm vào)</summary>
        public const string ROLE = "dangian", NPC_NAME = "Trò chơi dân gian";
        /// <summary>Lời NPC khi bắt chuyện</summary>
        public const string NPC_SAY = "Giang hồ mệt mỏi thì ghé lão chơi vài ván dân gian. Đặt chút Linh Thạch, thắng lão trả gấp đôi, thua thì lão an ủi miễn phí.";

        public static readonly List<FolkGame> GAMES = new List<FolkGame>
        {
            new FolkGame { Id = "oantuxi", Name = "Oẳn tù xì", Ready = true,
                Desc = "Ra Búa, Kéo hoặc Bao cùng lúc với lão. Búa đập Kéo, Kéo cắt Bao, Bao trùm Búa. Hòa thì ra lại." },
        };

        /* ---------- Oẳn tù xì ---------- */
        /// <summary>Ba thứ ra tay, theo thứ tự hiện trên giao diện</summary>
        public static readonly string[] RPS = { "bua", "keo", "bao" };
        public static readonly Dictionary<string, string> RPS_NAME = new Dictionary<string, string> { ["bua"] = "Cái Búa", ["keo"] = "Cái Kéo", ["bao"] = "Cái Bao" };
        /// <summary>Thứ bên trái thắng thứ bên phải: Búa đập Kéo, Kéo cắt Bao, Bao trùm Búa</summary>
        public static readonly Dictionary<string, string> RPS_BEATS = new Dictionary<string, string> { ["bua"] = "keo", ["keo"] = "bao", ["bao"] = "bua" };
        /// <summary>Thời gian chọn mỗi lượt (giây); hết giờ thì lấy thứ đang chọn, chưa chọn thì chọn ngẫu nhiên</summary>
        public const double RPS_TIME = 7;
        /// <summary>Cược tối thiểu (Linh Thạch); không có trần (thắng, thua, hòa đều 1/3 nên kỳ vọng bằng 0), tối đa là số đang có</summary>
        public const double MIN_BET = 1;

        /// <summary>Kết quả với người chơi: 1 thắng, 0 hòa, −1 thua</summary>
        public static int Judge(string me, string foe) => me == foe ? 0 : RPS_BEATS[me] == foe ? 1 : -1;
    }
}
