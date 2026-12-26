// Trang sức đeo hông (thời trang đợt 2 vòng T9, docs/thiet-ke/thoi-trang.md mục 15): món detail 119 đầu-vai, 120 lưng-eo, 121 chân của
// server (settings/item/ornament.txt; "cánh" của VNG là món 120), ba ô ts_dau, ts_lung, ts_chan ngoài Items.SLOTS. Món không chỉ số, theo luật
// của ngoại trang (ThoiTrang.IsSlot nhận cả ba ô: không bán, không phân giải, không mòn, auto không mặc, khóa, có hạn). Ngăn trang sức của tủ áo
// (collect/ornament.txt, TrangSucData.ORNS) mua bằng điểm Phong Hoa (task 3407, c.Mats[VanSuc.PHONG_HOA]) theo cẩm nang VNG; món vĩnh
// viễn thu vào ngăn thì cộng Mị lực. Hình trên người (hiệu ứng .3e gắn xương) làm ở vòng T10, T11.
using System;

namespace LacKiem.Data
{
    public static partial class TrangSuc
    {
        public const string DAU = "ts_dau", LUNG = "ts_lung", CHAN = "ts_chan";
        public static readonly string[] SLOTS = { DAU, LUNG, CHAN };
        public static bool IsSlot(string s) => s == DAU || s == LUNG || s == CHAN;
        public static string PartName(string s) => s == DAU ? "Đầu vai" : s == LUNG ? "Lưng" : s == CHAN ? "Chân" : "";
        /// <summary>Đã có món idx trong ngăn trang sức của tủ áo</summary>
        public static string KeyOrn(int idx) => "tsa_" + idx;
        /// <summary>Điểm Phong Hoa (task 3407 "ornamentScore"), chung khóa với Văn Sức (VanSuc.PHONG_HOA)</summary>
        public static string K_PTS => VanSuc.PHONG_HOA;
        /// <summary>Quà tân thủ của server (ksgvn/event/newplayer/newplayer_head.lua): 100 điểm Phong Hoa, phát một lần cùng lúc nhận Tủ áo [Đ]</summary>
        public const double QUA_TAN_THU = 100;
        public const string K_QUA = "ts_qua";

        public static CoatDef Orn(int idx, int body) { foreach (var x in ORNS) if (x.Idx == idx && x.Body == body) return x; return null; }
        public static CoatDef OrnOfT(string t) { foreach (var x in ORNS) if (x.T == t) return x; return null; }
        /// <summary>Mị lực của các món đã có trong ngăn trang sức (Charm theo dáng)</summary>
        public static double Charm(Sim.Char c, int body)
        {
            double s = 0; if (c?.Mats == null) return 0;
            foreach (var x in ORNS) if (x.Body == body && x.Charm > 0 && c.Mats[KeyOrn(x.Idx)] >= 1) s += x.Charm;
            return s;
        }
    }
}
