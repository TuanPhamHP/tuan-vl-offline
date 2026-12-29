// Tiên Thiên Thái Dịch Hỗn Nguyên Công (docs/thiet-ke/tiem-nang.md mục 6): theo script server online/jiuzhuanxuangong/jiuzhuan_head.lua của
// Trưởng lão Võ Lâm (global/autoexec.lua Add_aoyun_npc: mẫu Trích Thần, Biện Kinh 200 (1412, 2807)) và taiyihunyuangongtujian.lua (dùng 1.000
// Thái Dịch Hỗn Nguyên Công Đồ đổi 1 Thái Dịch Hỗn Nguyên Phổ); hộp, rương Thái Dịch Đồ theo item_billing/taiyihunyuanhezi.lua,
// taiyihunyuanxiangzi.lua, bày ở Ngự Các mục Thông Thiên như ib.txt. Luật chạy ở Sim/Game.ThaiDich.cs; số lần đã luyện và tuần luyện gần nhất
// nằm trong c.Mats nên không đổi hình dạng save. [S] đọc từ server, [Đ] tự quyết.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class ThaiDich
    {
        /// <summary>Vai NPC (NpcDef.Role) của Trưởng lão Võ Lâm</summary>
        public const string ROLE = "thaidich";
        public const string NPC = "jx200_tlvl";
        public const string NPC_NAME = "Trưởng lão Võ Lâm";
        /// <summary>
        /// [S] Trưởng lão Võ Lâm ở Biện Kinh, ô server (1412, 2807) quy ra ô sim bằng jx2world.cell_sim như Võ Lâm Sứ Giả Biện Kinh (SuGia.NPCS); model
        /// của mẫu Trích Thần (谪臣, passby_011 như Dã Tẩu)
        /// </summary>
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            new NpcDef { Id = NPC, Name = NPC_NAME, Role = ROLE, Map = "jx200", X = 229.5, Y = 209.5, Look = new Look { Body = "human", Model = "jx2:passby_011_011_011a:60", Scale = 0.92 }, Hint = "Tiên Thiên Thái Dịch Hỗn Nguyên Công" },
        };

        /// <summary>[S] Server chỉ nhận đúng cấp 99 (nLv ~= 99 thì từ chối); game nhận từ cấp 99 trở lên vì cấp tối đa là 125 [Đ]</summary>
        public const double LVL = 99;
        /// <summary>[S] XUANGONG_EXP: mỗi lần luyện trừ 2 tỷ kinh nghiệm JX2</summary>
        public const double XP_JX2 = 2e9;
        /// <summary>[S] XUANGONG_QIANNENG: mỗi lần luyện thành cộng 5 điểm tiềm năng</summary>
        public const double PTS = 5;
        /// <summary>Số lần luyện tối đa: server XUAnGONG_TOTAL_NUM 10, chủ dự án chốt 29/12/2026 nâng lên 100 lần (500 điểm)</summary>
        public const double MAX = 100;
        /// <summary>[S] Lần đầu trưởng lão cho mượn phổ; từ lần thứ hai mỗi lần nộp 1 Thái Dịch Hỗn Nguyên Phổ</summary>
        public const double FREE_N = 1;
        /// <summary>[S] 1.000 Thái Dịch Hỗn Nguyên Công Đồ đổi 1 Thái Dịch Hỗn Nguyên Phổ</summary>
        public const double DOI_N = 1000;
        /// <summary>[S] Hộp mở ra 10 tấm, rương 100 tấm; giá Ngự Các 25 và 250 xu (ib.txt mục Thông Thiên)</summary>
        public const double HOP_N = 10, RUONG_N = 100, HOP_XU = 25, RUONG_XU = 250;

        /// <summary>Thái Dịch Hỗn Nguyên Công Đồ 2/0/1082, Thái Dịch Hỗn Nguyên Phổ 2/0/1083, Thái Dịch Đồ (hộp) 2/0/1093, Thái Dịch Đồ (rương) 2/0/1094</summary>
        public const string DO = "thai_dich_do", PHO = "thai_dich_pho", HOP = "thai_dich_hop", RUONG = "thai_dich_ruong";
        /// <summary>Khóa c.Mats: số lần đã luyện (TASK_XUANGONG_NUM), số tuần NangDong.WeekOf của lần luyện gần nhất cộng 1 (TASK_XUANGONG_WEEK; 0 là chưa luyện)</summary>
        public const string K_N = "td_lan", K_WEEK = "td_tuan";

        /// <summary>
        /// Kinh nghiệm game phải nộp ở cấp lvl: 2 tỷ kinh nghiệm JX2 quy theo tỉ lệ Túi Quà như SuKienThang.Xp và KinhMach.UpXp [Đ] (cấp 99 là 19,8 triệu);
        /// cấp tối đa không tích được kinh nghiệm nên là 0
        /// </summary>
        public static double Xp(double lvl) => Js.Round(SuKienThang.Xp(XP_JX2, lvl));

        /* ---------- Thẻ món ---------- */
        /// <summary>
        /// Ô atlas jx2goods: hai món sách ô 770, 771 (gen_goods.py, tranh lớn 化蝶残卷, 化蝶本卷 của quest.txt); hộp, rương dùng chung tranh coll_057,
        /// secr_027 với Xuyên Vân Tiễn Nhỏ, Lớn (HoangKimGoi.CELL + 1, + 2) như quest.txt
        /// </summary>
        public const int CELL = 770, HOP_CELL = HoangKimGoi.CELL + 1, RUONG_CELL = HoangKimGoi.CELL + 2;
        /// <summary>[S] Tên, loại, lời dẫn của quest.txt dòng 1472, 1473, 1483, 1484</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [DO] = new GoodsLook { Name = "Thái Dịch Hỗn Nguyên Công Đồ", Kind = "Nhiệm vụ", Desc = "Thái Dịch Hỗn Nguyên Công Đồ, đồ phổ Thái Dịch Hỗn Nguyên Công bị phát tán, có vẻ có thể tập hợp thành 1 quyển. Chuột phải sử dụng, dùng 1000 tấm có thể chuyển thành 1 quyển Thái Dịch Hỗn Nguyên Phổ.", Art = "jx2goods:" + CELL, Quality = 2 },
            [PHO] = new GoodsLook { Name = "Thái Dịch Hỗn Nguyên Phổ", Kind = "Nhiệm vụ", Desc = "Thái Dịch Hỗn Nguyên Phổ, vật cần thiết để tu hành Thái Dịch Hỗn Nguyên Công, ghi nhớ ảnh luyện công của Thái Dịch Hỗn Nguyên Công.", Art = "jx2goods:" + (CELL + 1), Quality = 3 },
            [HOP] = new GoodsLook { Name = "Thái Dịch Đồ (hộp)", Kind = "Nhiệm vụ", Desc = "Có 10 Thái Dịch Hỗn Nguyên Công Đồ.", Art = "jx2goods:" + HOP_CELL, Quality = 2 },
            [RUONG] = new GoodsLook { Name = "Thái Dịch Đồ (rương)", Kind = "Nhiệm vụ", Desc = "Có 100 Thái Dịch Hỗn Nguyên Công Đồ.", Art = "jx2goods:" + RUONG_CELL, Quality = 3 },
        };
        public static bool IsGoods(string id) => id != null && LOOKS.ContainsKey(id);
        /// <summary>Món có nút Dùng ở Túi đồ: tấm đồ (đổi phổ), hộp, rương; phổ nộp ở Trưởng lão Võ Lâm</summary>
        public static bool Usable(string id) => id == DO || id == HOP || id == RUONG;
        /// <summary>Số tấm đồ hộp, rương mở ra; món khác 0</summary>
        public static double BoxOf(string id) => id == HOP ? HOP_N : id == RUONG ? RUONG_N : 0;
        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            if (id == DO) return $"Dùng {Js.Grp(DOI_N)} tấm đổi 1 Thái Dịch Hỗn Nguyên Phổ, cũng đổi được ở {NPC_NAME} (Biện Kinh).";
            if (id == PHO) return $"Nộp ở {NPC_NAME} (Biện Kinh) khi luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công từ lần thứ hai: mỗi lần +{Js.Grp(PTS)} điểm tiềm năng mãi mãi, tuần một lần, tối đa {Js.Grp(MAX)} lần.";
            if (id == HOP || id == RUONG) return $"Dùng: nhận {Js.Grp(BoxOf(id))} Thái Dịch Hỗn Nguyên Công Đồ.";
            return null;
        }

        /* ---------- Lời thoại (jiuzhuan_head.lua, taiyihunyuangongtujian.lua; số lần, kinh nghiệm theo luật của game) ---------- */
        public const string SAY_LOW = "Ta có thể dạy ngươi Tiên Thiên Thái Dịch Hỗn Nguyên Công, công phu này mỗi lần tu thành, có thể tăng 5 điểm tiềm năng. Nhưng loại thần công này không dễ học, trước tiên phải đạt đến cấp 99 cảnh giới thiên viên mãn mới có thể tu thành, ngoài ra còn cần quyển Thái Dịch Hỗn Nguyên Phổ, ngươi mau luyện đến cấp 99 rồi hẵn đến tìm ta!";
        /// <summary>{0} kinh nghiệm, {1} số lần tối đa, {2} số lần đã luyện</summary>
        public const string SAY_OPEN = "Không ngờ ngươi đã đạt đến trình độ này, được, ta sẽ truyền dạy cho ngươi Tiên Thiên Thái Dịch Hỗn Nguyên Công của võ lâm, thần công này cần có {0} kinh nghiệm và 1 quyển Thái Dịch Hỗn Nguyên Phổ mới có thể luyện, mỗi lần tu thành có thể tăng 5 điểm tiềm năng. Với tư chất của ngươi có thể luyện {1} lần, hiện giờ ngươi đã luyện được {2} lần. Mỗi tuần chỉ có thể luyện 1 lần.";
        public const string SAY_FIRST = "Ta có Thái Dịch Hỗn Nguyên Phổ tìm được ở Tây Bắc Mê cung sa mạc, nhưng chỉ có thể giúp ngươi 1 lần, lần sau ngươi tự tìm lấy.";
        /// <summary>{0} số lần tối đa</summary>
        public const string WHY_FULL = "Tư chất hiện giờ của ngươi chỉ có thể luyện {0} lần, ngươi đã luyện {0} lần.";
        public const string WHY_WEEK = "Mỗi tuần chỉ có thể luyện 1 lần, tuần này ngươi đã luyện rồi.";
        /// <summary>{0} kinh nghiệm cần</summary>
        public const string WHY_XP = "Luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công cần {0} kinh nghiệm, kinh nghiệm của ngươi không đủ.";
        public const string WHY_PHO = "Luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công cần có quyển Thái Dịch Hỗn Nguyên Phổ, hiện giờ ngươi không có.";
        public const string SAY_OK = "Chúc mừng ngươi đã luyện thành công Tiên Thiên Thái Dịch Hỗn Nguyên Công, tăng 5 điểm tiềm năng.";
        /// <summary>{0} tên nhân vật (Msg2Global)</summary>
        public const string NEWS = "Đại hiệp {0} được sự chỉ dẫn của Trưởng lão Võ Lâm, đã luyện đến cảnh giới Tiên Thiên, nhận được điểm tiềm năng, luyện thành công Tiên Thiên Thái Dịch Hỗn Nguyên Công!";
        public const string SAY_DOI = "Có thể đổi 1000 tấm Thái Dịch Hỗn Nguyên Công lấy 1 quyển Thái Dịch Hỗn Nguyên Phổ (cần khi luyện Tiên Thiên Thái Dịch Hỗn Nguyên Công).";
        public const string WHY_DOI = "Trên người ngươi không có 1000 tấm Thái Dịch Hỗn Nguyên Công.";
    }
}
