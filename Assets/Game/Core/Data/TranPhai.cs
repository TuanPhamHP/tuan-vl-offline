// Sách trấn phái 0,112,101-114 và ghép tàn quyển ở sư phụ lưu phái theo server JX2 (docs/thiet-ke/boss-su-mon.md mục 7; chủ dự án chốt
// 25/12/2026 làm đúng server): sách đeo ở ô mật tịch phụ (Char.BookPhu), mỗi thành cộng một cấp cho chiêu trấn phái của sách (hàm 7963a4 của
// engine, chiêu có Style1 3 hay 7); chiêu trấn phái tự học tối đa cấp ULT_LEARN, cấp 11-20 chỉ đến từ sách. Tàn quyển (BossSuMon.TanKey) đem tới
// sư phụ lưu phái ghép thành sách (confirm_change_book). Luật chạy ở Sim/Game.TranPhai.cs.
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>Một sư phụ lưu phái: id NPC, tên, map, chiêu trấn phái (cột 7 của sách), lưu phái JX2 (route), sách trấn phái ghép ra (0,112,p)</summary>
    public sealed class TranMaster { public string Npc, Name, Map, Skill; public int Route, Book; }

    public static class TranPhai
    {
        /// <summary>Chiêu trấn phái học ở sư phụ tối đa cấp này; cấp trên đó do thành của sách trấn phái (玄悲.lua: "Từ cấp 10 trở đi phải lĩnh hội Mật tịch trấn phái")</summary>
        public const double ULT_LEARN = 10;
        /// <summary>Nhóm sách trấn phái trong Jx2Data/books.tsv (gen_books.py)</summary>
        public const string GRP = "tran";
        /// <summary>Vai NPC của sư phụ lưu phái (Tools/Jx2Gen/jx2link.py)</summary>
        public const string ROLE = "suphu";

        /// <summary>
        /// Mười bốn sư phụ (bảng NPC đặt sẵn Jx2Npcs.TOWN, tên Việt theo Jx2Data/work/geo; tệp script ở bsm_missing.md mục B.3): id NPC "jx&lt;map&gt;_sp&lt;route&gt;"
        /// </summary>
        public static readonly TranMaster[] MASTERS =
        {
            new TranMaster { Npc = "jx204_sp2", Name = "Huyền Bi", Map = "jx204", Route = 2, Book = 101, Skill = "jx32" },
            new TranMaster { Npc = "jx204_sp4", Name = "Huyền Khổ", Map = "jx204", Route = 4, Book = 102, Skill = "jx44" },
            new TranMaster { Npc = "jx204_sp3", Name = "Huyền Hối", Map = "jx204", Route = 3, Book = 103, Skill = "jx57" },
            new TranMaster { Npc = "jx305_sp6", Name = "Đường Thiên Tiếu", Map = "jx305", Route = 6, Book = 104, Skill = "jx74" },
            new TranMaster { Npc = "jx303_sp8", Name = "Tuệ Tâm sư thái", Map = "jx303", Route = 8, Book = 105, Skill = "jx89" },
            new TranMaster { Npc = "jx303_sp9", Name = "Huệ Âm sư thái", Map = "jx303", Route = 9, Book = 106, Skill = "jx102" },
            new TranMaster { Npc = "jx209_sp11", Name = "Mã Tịnh Sinh", Map = "jx209", Route = 11, Book = 107, Skill = "jx113" },
            new TranMaster { Npc = "jx209_sp12", Name = "Tống Nguyên An", Map = "jx209", Route = 12, Book = 108, Skill = "jx124" },
            new TranMaster { Npc = "jx312_sp14", Name = "Du Chấn Sinh", Map = "jx312", Route = 14, Book = 109, Skill = "jx146" },
            new TranMaster { Npc = "jx312_sp15", Name = "Đại Kiếm Châu", Map = "jx312", Route = 15, Book = 110, Skill = "jx159" },
            new TranMaster { Npc = "jx219_sp17", Name = "Dương Tông Bảo", Map = "jx219", Route = 17, Book = 111, Skill = "jx732" },
            new TranMaster { Npc = "jx219_sp18", Name = "Mộc Quế Anh", Map = "jx219", Route = 18, Book = 112, Skill = "jx745" },
            new TranMaster { Npc = "jx407_sp20", Name = "Ngô Ngôn", Map = "jx407", Route = 20, Book = 113, Skill = "jx775" },
            new TranMaster { Npc = "jx407_sp21", Name = "Liễu Tân Trúc", Map = "jx407", Route = 21, Book = 114, Skill = "jx774" },
        };
        public static TranMaster Master(string npc) => npc == null ? null : Array.Find(MASTERS, m => m.Npc == npc);
        /// <summary>
        /// Chiêu trấn phái (chiêu ở cột 7 của mười bốn sách, Style1 3 hay 7 trong skills.txt): theo bảng sách chứ không theo SkillDef.Ult, vì Vạn
        /// Tướng Thần Công là chiêu tăng sức nên bộ sinh chiêu không gắn Ult
        /// </summary>
        public static bool IsTranSkill(string id) => id != null && Array.Exists(MASTERS, m => m.Skill == id);

        /// <summary>
        /// Ghép ở sư phụ (confirm_change_book): gieo random(1,100) một lần; đủ thượng, trung, hạ thì chắc ra sách; thiếu thì xét theo thứ tự thượng
        /// + trung 5, thượng + hạ 50, trung + hạ 60, chỉ thượng 1, chỉ trung 3, chỉ hạ 40 phần trăm. Mỗi loại trang có mặt mất đúng một tờ, thất
        /// bại thì mất hẳn. Trả phần trăm ra sách theo ba cờ có thượng, trung, hạ (0 khi không có trang nào)
        /// </summary>
        public static double Chance(bool up, bool mid, bool low)
        {
            if (up && mid && low) return 100;
            if (up && mid) return 5; if (up && low) return 50; if (mid && low) return 60;
            if (up) return 1; if (mid) return 3; if (low) return 40;
            return 0;
        }

        /* ---------- Lời (玄悲.lua và mười ba tệp cùng kiểu) ---------- */
        public const string SAY_MENU = "Ta nhận được một quyển Mật tịch trấn phái";
        public const string SAY_NOT_MINE = "Ngươi không phải là đệ tử của ta, Mật tịch trấn phái sao có thể giao cho ngươi chứ?";
        public const string SAY_NO_PAGE = "Ngươi chưa từng nhận trang mật tịch nào sao lại bảo là đã có nó?";
        public const string SAY_INTRO = "Thật không ngờ thông qua luyện thức ngươi lại có thể nhận được Mật tịch trấn phái, thật xứng đáng là đồ đệ của bổn môn. Ta sẽ giúp ngươi đóng lại thành một quyển hoàn chỉnh nhưng thành công hay không còn xem ngươi có may mắn không nữa.";
        public const string SAY_FULL = "Nếu như ngươi có đủ 3 tập Thượng_Trung_Hạ, ta nhất định sẽ đóng lại thành một quyển hoàn chỉnh cho ngươi.";
        public const string SAY_OK = "Ngươi thật là may mắn, đây là quyển Mật tịch trấn phái hoàn chỉnh!";
        public const string SAY_FAIL = "Báo lỗi, đổi Mật tịch trấn phái thất bại!";
        public const string SAY_LEARN = "Võ công này có 20 cấp. Từ cấp 10 trở đi phải lĩnh hội Mật tịch trấn phái của bổn môn, mới có thể học được.";
    }
}
