// Người chơi ảo (chủ dự án 22/12/2026): một dàn nhân vật cố định có tên (hài hước), giới tính, phái, nhánh, cấp riêng tự lên theo giờ
// chơi của người chơi (Char.Stat.Time), đồ và tiềm năng sinh theo cấp. Rủ vào tổ đội bằng chat (Data/ChatCmd.cs, Sim/Game.Party.cs).
// Không lưu trong save: cùng nhân vật, cùng giờ chơi thì cùng dàn bot, cùng cấp.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>Một người chơi ảo: cấp lúc người chơi mới vào game là Base, mỗi giờ chơi lên Rate cấp, tối đa Bots.LVL_MAX</summary>
    public sealed class BotDef { public string Id, Name, Sect, Branch; public bool Female; public double Base, Rate; }

    public static class Bots
    {
        public const double LVL_MAX = 125;
        /// <summary>Tổ đội tối đa (cả người chơi), như JX2</summary>
        public const int PARTY_MAX = 8;
        /// <summary>Lập đội mặc định bao nhiêu bot (cộng người chơi là 5: đủ điều kiện Tàng Kiếm)</summary>
        public const int PARTY_DEFAULT = 4;
        /// <summary>Nhánh đội lập ra luôn phải có một người (chủ dự án 26/12/2026: tổ đội khi tạo luôn có 1 Nga Mi kiếm, tức Phật Gia jx8)</summary>
        public const string PARTY_MUST = "jx8";
        /// <summary>
        /// Nhánh luôn giữ đủ buff cho cả đội (chủ dự án 26/12/2026: Nga Mi kiếm luôn buff đầy đủ và Liên Hoa cho mọi người, ưu tiên người
        /// chơi): buff cả lúc không đánh, làm mới khi buff trên ai đó còn dưới BUFF_REFRESH phần thời gian (ít nhất 3 giây)
        /// </summary>
        public const string BUFFER = "jx8";
        public const double BUFF_REFRESH = 0.2;
        /// <summary>Đi theo: cách người chơi quá FOLLOW_FAR ô thì chạy lại gần còn FOLLOW_NEAR ô; quá TELEPORT ô thì dịch chuyển cạnh người chơi</summary>
        public const double FOLLOW_FAR = 3.5, FOLLOW_NEAR = 2, TELEPORT = 18;
        /// <summary>Tìm quái để đánh trong bán kính này quanh người chơi (chỉ quái đang đánh người trong đội, hoặc mục tiêu người chơi chọn)</summary>
        public const double ASSIST_R = 9;
        /// <summary>Gục thì REVIVE giây sau tự đứng dậy cạnh người chơi với nửa máu</summary>
        public const double REVIVE = 30;
        /// <summary>
        /// Uống bình sinh lực khi máu dưới POT_AT: thuốc JX2 theo cấp như người chơi (Economy.PotLvFor, Game.BotSip), hồi dần nên uống sớm hơn
        /// bình hồi ngay cũ (0,4) [Đ]; ngoài trận hồi OUT_REGEN máu tối đa mỗi giây
        /// </summary>
        public const double POT_AT = 0.6, OUT_REGEN = 0.05;
        /// <summary>Ngập ngừng giữa hai chiêu (giây), như người bấm tay</summary>
        /// <summary>Quái đang đuổi người chơi, mỗi đòn của bot trúng nó thì có chừng này phần quay sang bot</summary>
        public const double TAUNT_P = 0.12;
        public const double THINK = 0.6;
        /*
         * Bộ não đồng đội (chủ dự án 23/12/2026: "bot Tàng Kiếm chỉ biết đi theo sau và dùng chiêu ngắn, cần biết tự đánh, tự giải cứu,
         * buff"). Thứ tự chọn mục tiêu: giải cứu người trong đội đang thấp máu, mục tiêu người chơi chọn, trùm phó bản, quái đang đánh
         * đội, rồi tự xông vào quái gây hấn quanh mình hay quanh người chơi.
         */
        /// <summary>Tự đánh: quái gây hấn trong chừng này ô quanh đồng đội (hoặc quanh người chơi khi đi theo) thì xông vào, không chờ nó đánh trước</summary>
        public const double ENGAGE_R = 7;
        /// <summary>Giải cứu: người trong đội dưới RESCUE_AT phần máu mà đang bị quái nhắm thì đồng đội bỏ mục tiêu khác, đánh quái đó; mỗi đòn trúng có RESCUE_TAUNT phần kéo nó sang mình (cả trùm)</summary>
        public const double RESCUE_AT = 0.4, RESCUE_TAUNT = 0.35;
        /// <summary>Chiêu hồi máu dùng khi người thấp máu nhất trong HEAL_R ô (cả người chơi) dưới HEAL_AT phần máu</summary>
        public const double HEAL_AT = 0.65, HEAL_R = 6;
        /// <summary>
        /// Nhánh hỗ trợ: buff phủ cả đội trong PARTY_BUFF_R ô như JX2 (Nga Mi Phật gia jx8, Thúy Yên Hoa tiên jx30, Dương Gia Cung kỵ jx18,
        /// Minh Giáo Trận jx26); nhánh khác buff cho mình
        /// </summary>
        public static readonly HashSet<string> SUPPORT = new HashSet<string> { "jx8", "jx30", "jx18", "jx26" };
        public const double PARTY_BUFF_R = 8;
        /// <summary>Bình nội lực: dưới MP_POT_AT phần nội lực thì uống (thuốc JX2 theo cấp, hiệu lực riêng với bình sinh lực)</summary>
        public const double MP_POT_AT = 0.4;
        /// <summary>Phẩm chất đồ của bot (0..4): trung bình</summary>
        public const double GEAR_Q = 1;

        public static readonly List<BotDef> ALL = new List<BotDef>
        {
            new BotDef { Id = "bot01", Name = "Đại Hiệp Sợ Vợ", Female = false, Sect = "thieulam", Branch = "votong", Base = 12, Rate = 1.0 },
            new BotDef { Id = "bot02", Name = "Hòa Thượng Ăn Vụng", Female = false, Sect = "thieulam", Branch = "jx2", Base = 30, Rate = 0.8 },
            new BotDef { Id = "bot03", Name = "Thiết Đầu Công Lỡ Cỡ", Female = false, Sect = "thieulam", Branch = "jx3", Base = 48, Rate = 0.9 },
            new BotDef { Id = "bot04", Name = "Kim Cương Hay Khóc", Female = false, Sect = "thieulam", Branch = "votong", Base = 62, Rate = 0.7 },
            new BotDef { Id = "bot05", Name = "Kiếm Gãy Vẫn Chém", Female = false, Sect = "vodang", Branch = "daogia", Base = 15, Rate = 1.1 },
            new BotDef { Id = "bot06", Name = "Đạo Sĩ Quên Bùa", Female = false, Sect = "vodang", Branch = "jx15", Base = 35, Rate = 0.8 },
            new BotDef { Id = "bot07", Name = "Trương Tam Phong Phanh", Female = false, Sect = "vodang", Branch = "daogia", Base = 52, Rate = 0.9 },
            new BotDef { Id = "bot08", Name = "Bút Thần Viết Sai Chính Tả", Female = true, Sect = "vodang", Branch = "jx15", Base = 66, Rate = 0.7 },
            new BotDef { Id = "bot09", Name = "Nga Mi Hát Dở", Female = true, Sect = "ngami", Branch = "jx9", Base = 14, Rate = 1.0 },
            new BotDef { Id = "bot10", Name = "Sư Thái Nóng Tính", Female = true, Sect = "ngami", Branch = "jx8", Base = 33, Rate = 0.9 },
            new BotDef { Id = "bot11", Name = "Đàn Đứt Dây Vẫn Gảy", Female = true, Sect = "ngami", Branch = "jx9", Base = 50, Rate = 0.8 },
            new BotDef { Id = "bot12", Name = "Diệt Tuyệt Bớt Tuyệt", Female = true, Sect = "ngami", Branch = "jx8", Base = 64, Rate = 0.7 },
            new BotDef { Id = "bot13", Name = "Phi Đao Ném Trượt", Female = false, Sect = "duongmon", Branch = "jx6", Base = 18, Rate = 1.0 },
            new BotDef { Id = "bot14", Name = "Bẫy Chuột Chuyên Nghiệp", Female = false, Sect = "duongmon", Branch = "jx31", Base = 37, Rate = 0.9 },
            new BotDef { Id = "bot15", Name = "Ám Khí Lộ Liễu", Female = true, Sect = "duongmon", Branch = "jx6", Base = 54, Rate = 0.8 },
            new BotDef { Id = "bot16", Name = "Đường Môn Lạc Đường", Female = false, Sect = "duongmon", Branch = "jx31", Base = 68, Rate = 0.7 },
            new BotDef { Id = "bot17", Name = "Ngũ Độc Sợ Sâu", Female = true, Sect = "ngudoc", Branch = "jx20", Base = 11, Rate = 1.1 },
            new BotDef { Id = "bot18", Name = "Cổ Trùng Bỏ Nhà Đi", Female = false, Sect = "ngudoc", Branch = "jx21", Base = 31, Rate = 0.9 },
            new BotDef { Id = "bot19", Name = "Độc Thủ Rửa Tay Chưa", Female = false, Sect = "ngudoc", Branch = "jx20", Base = 49, Rate = 0.8 },
            new BotDef { Id = "bot20", Name = "Lam Phượng Hoàng Hôn", Female = true, Sect = "ngudoc", Branch = "jx21", Base = 63, Rate = 0.7 },
            new BotDef { Id = "bot21", Name = "Ăn Mày Có Sổ Đỏ", Female = false, Sect = "caibang", Branch = "jx11", Base = 16, Rate = 1.0 },
            new BotDef { Id = "bot22", Name = "Đả Cẩu Sợ Chó", Female = false, Sect = "caibang", Branch = "jx12", Base = 36, Rate = 0.9 },
            new BotDef { Id = "bot23", Name = "Hồng Thất Công Tác", Female = false, Sect = "caibang", Branch = "jx11", Base = 53, Rate = 0.8 },
            new BotDef { Id = "bot24", Name = "Bang Chủ Nợ Tiền Phòng", Female = true, Sect = "caibang", Branch = "jx12", Base = 67, Rate = 0.7 },
            new BotDef { Id = "bot25", Name = "Dương Tiễn Bắn Lệch", Female = false, Sect = "duonggia", Branch = "jx18", Base = 13, Rate = 1.0 },
            new BotDef { Id = "bot26", Name = "Thương Dài Vướng Cửa", Female = false, Sect = "duonggia", Branch = "jx17", Base = 34, Rate = 0.9 },
            new BotDef { Id = "bot27", Name = "Mục Quế Anh Đào", Female = true, Sect = "duonggia", Branch = "jx18", Base = 51, Rate = 0.8 },
            new BotDef { Id = "bot28", Name = "Kỵ Binh Say Ngựa", Female = false, Sect = "duonggia", Branch = "jx17", Base = 65, Rate = 0.7 },
            new BotDef { Id = "bot29", Name = "Phù Thủy Vẽ Bùa Nhầm", Female = false, Sect = "conlon", Branch = "jx23", Base = 17, Rate = 1.0 },
            new BotDef { Id = "bot30", Name = "Kiếm Tôn Mù Đường", Female = false, Sect = "conlon", Branch = "jx32", Base = 38, Rate = 0.9 },
            new BotDef { Id = "bot31", Name = "Lôi Công Sợ Sét", Female = true, Sect = "conlon", Branch = "jx23", Base = 55, Rate = 0.8 },
            new BotDef { Id = "bot32", Name = "Côn Lôn Lăn Lóc", Female = false, Sect = "conlon", Branch = "jx32", Base = 69, Rate = 0.7 },
            new BotDef { Id = "bot33", Name = "Thánh Hỏa Hết Gas", Female = false, Sect = "minhgiao", Branch = "jx25", Base = 19, Rate = 1.0 },
            new BotDef { Id = "bot34", Name = "Trận Binh Đếm Sai", Female = false, Sect = "minhgiao", Branch = "jx26", Base = 39, Rate = 0.9 },
            new BotDef { Id = "bot35", Name = "Huyết Nhân Sợ Máu", Female = true, Sect = "minhgiao", Branch = "jx27", Base = 56, Rate = 0.8 },
            new BotDef { Id = "bot36", Name = "Giáo Chủ Mất Ghế", Female = false, Sect = "minhgiao", Branch = "jx25", Base = 70, Rate = 0.7 },
            new BotDef { Id = "bot37", Name = "Thúy Yên Múa Vụng", Female = true, Sect = "thuyyen", Branch = "jx29", Base = 15, Rate = 1.0 },
            new BotDef { Id = "bot38", Name = "Tiên Nữ Ăn Vặt", Female = true, Sect = "thuyyen", Branch = "jx30", Base = 40, Rate = 0.9 },
            new BotDef { Id = "bot39", Name = "Linh Nhi Nuôi Chồn Mập", Female = true, Sect = "thuyyen", Branch = "jx30", Base = 57, Rate = 0.8 },
            new BotDef { Id = "bot40", Name = "Hồng Nhan Bạo Lực", Female = true, Sect = "thuyyen", Branch = "jx29", Base = 71, Rate = 0.7 }
        };

        /// <summary>Hồ sơ mang phái, nhánh tạm đóng (Skills.CLOSED_SECTS, CLOSED_BRANCHES) đổi sang nhánh còn mở, cố định theo id (chạy khi nạp lớp)</summary>
        static readonly bool closedFixed = FixClosed();
        static bool FixClosed()
        {
            foreach (var b in ALL) if (Skills.Closed(b.Sect, b.Branch)) { var (s, br) = Skills.OpenAlt(b.Id, b.Female, b.Sect); b.Sect = s; b.Branch = br; }
            return true;
        }

        /// <summary>Cấp của bot sau chừng này giây chơi</summary>
        public static double LvlAt(BotDef b, double playSecs) => Math.Min(LVL_MAX, Math.Floor(b.Base + playSecs / 3600 * b.Rate));

        /// <summary>Câu bot nói (chọn ngẫu nhiên theo bot): nhận lời vào đội, rời đội, gục, đứng dậy, không hiểu lệnh</summary>
        public static readonly Dictionary<string, string[]> SAY = new Dictionary<string, string[]>
        {
            ["join"] = new[] { "Có ta! Bao ăn không?", "Đi thì đi, ai sợ ai.", "Đợi ta xỏ dép đã.", "Đội này có đủ cao thủ chưa? À có ta rồi.", "Ta tới đây! Đừng cướp quái của ta.", "Vâng thưa đại ca!" },
            ["leave"] = new[] { "Ta về ngủ đây.", "Hẹn gặp lại ở quán rượu.", "Đuổi thì đi, ai thèm.", "Nhớ trả tiền thuốc cho ta đấy." },
            ["down"] = new[] { "Á... cứu ta với!", "Ta chỉ nằm nghỉ chút thôi.", "Mẹ ơi!", "Đứa nào đánh lén ta?" },
            ["up"] = new[] { "Ta lại sống rồi!", "Vừa nãy là chiến thuật thôi.", "Hồi máu xong, đánh tiếp!" },
            ["huh"] = new[] { "Đại hiệp nói gì tiểu đệ không hiểu. Gõ \"giup\" xem lệnh nhé.", "Hả? Nói lại đi, tai ta lùng bùng.", "Lệnh gì lạ thế, gõ \"giup\" đi." },
            ["follow"] = new[] { "Theo sát đại ca!", "Đi đâu ta đi đó.", "Rõ!" },
            ["hold"] = new[] { "Ta đứng đây canh.", "Đứng im như tượng.", "Rõ, không nhúc nhích." },
        };
    }
}
