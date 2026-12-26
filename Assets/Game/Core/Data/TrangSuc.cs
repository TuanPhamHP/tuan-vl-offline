// Trang sức đeo hông (thời trang đợt 2 vòng T9, docs/thiet-ke/thoi-trang.md mục 15): món detail 119 đầu-vai, 120 lưng-eo, 121 chân của
// server (settings/item/ornament.txt; "cánh" của VNG là món 120), ba ô ts_dau, ts_lung, ts_chan ngoài Items.SLOTS. Món không chỉ số, theo luật
// của ngoại trang (ThoiTrang.IsSlot nhận cả ba ô: không bán, không phân giải, không mòn, auto không mặc, khóa, có hạn). Ngăn trang sức của tủ áo
// (collect/ornament.txt, TrangSucData.ORNS) mua bằng điểm Phong Hoa (task 3407, c.Mats[VanSuc.PHONG_HOA]) theo cẩm nang VNG; món vĩnh
// viễn thu vào ngăn thì cộng Mị lực. Hình trên người là hiệu ứng .3e gắn xương (vòng T10, T11): bảng HINH ở TrangSucHinhGen.cs, renderer
// Runtime/World/Fx/TrangSucView.cs.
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

        /// <summary>Các hiệu ứng gắn xương của món id (detail_particular); null là món không có hình</summary>
        public static TsGan[] HinhOf(string id) => id != null && HINH.TryGetValue(id, out var h) ? h : null;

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

    /// <summary>
    /// Một hiệu ứng .3e của trang sức gắn vào xương (mục [Cap_n], [Cloth_n], [Foot_n] của bảng client 4a4cb0bb): Bone là SoltName, Fx là tên
    /// hiệu ứng đã nhập (Tools/Jx2Gen/gen_trangsuc_fx.py), 9 số Trans đọc theo thứ tự tỉ lệ S, góc R (bội của nửa vòng, π rad), dời T (cm);
    /// gốc đặt ở chỗ của xương, xoay theo khung của người (Runtime/World/Fx/TrangSucView) [Đ]
    /// </summary>
    public sealed class TsGan
    {
        public readonly string Bone, Fx;
        public readonly double[] S, R, T;
        public TsGan(string bone, string fx, double sx, double sy, double sz, double rx, double ry, double rz, double tx, double ty, double tz)
        {
            Bone = bone; Fx = fx; S = new[] { sx, sy, sz }; R = new[] { rx, ry, rz }; T = new[] { tx, ty, tz };
        }
    }
}
