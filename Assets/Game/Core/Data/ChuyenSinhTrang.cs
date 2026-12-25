// Bộ ngoại trang chuyển sinh theo bản KSG của server JX2 (docs/thiet-ke/thoi-trang.md mục 15, vòng T6; script/ksgvn/define/define_reborn.lua,
// libs/lib_reborn.lua). Lần trùng sinh n của game ứng với tầng min(n, 10) như ngựa chuyển sinh (MountRules.REBIRTH_HORSE) [Đ]; mỗi tầng,
// mỗi hướng (Long Tử, Hổ Tử, Ưng Tử, Phụng Tử) một bộ ba món nón, áo, quần vĩnh viễn, khóa, mang dòng thuộc tính gắn sẵn (KsgReborn:
// ReceiveCoat tbParam). Bảng sinh ở ChuyenSinhTrangGen.cs (Tools/Jx2Gen/gen_cstrang.py); tệp này là luật, giá và cách quy đổi dòng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Data
{
    public static partial class ChuyenSinhTrang
    {
        /// <summary>Tầng tối đa (MAX_REBORN_LEVEL); lần trùng sinh thứ 11 trở đi giữ bộ tầng 10 như ReceiveCoat của server</summary>
        public const int MAX_TANG = 10;
        /// <summary>Hướng tu luyện (REBORN_ROUTE_*): 1 Long Tử, 2 Hổ Tử, 3 Ưng Tử, 4 Phụng Tử; 0 là chưa chọn</summary>
        public const int LONG = 1, HO = 2, UNG = 3, PHUNG = 4;
        public static readonly int[] ROUTES = { LONG, HO, UNG, PHUNG };
        public static string RouteName(int r) => r == LONG ? "Long Tử" : r == HO ? "Hổ Tử" : r == UNG ? "Ưng Tử" : r == PHUNG ? "Phụng Tử" : "";
        /// <summary>Lời giới thiệu các hướng (script/online/chuyen_sinh/translife_npc.lua view_info)</summary>
        public static string RouteInfo(int r) =>
            r == LONG ? "Long Tử dùng chân khí Long Tử Quang tạo ra sức công kích cực lớn, tấn công địch thủ; tu theo hướng này gia tăng Công Kích, Độ Tập Trung, Chính Xác."
            : r == HO ? "Hổ Tử dùng chân khí Hổ Tử Quang tạo ra bức tường phòng ngự vững chắc, giảm sức tấn công của địch thủ; tu theo hướng này gia tăng Giảm Thọ Thương, Nội Ngoại Phòng, Sinh Lực, Nội Lực."
            : r == UNG ? "Ưng Tử dùng chân khí Ưng Tử Quang khiến thân pháp nhẹ nhàng như phong vân, xuất chiêu địch thủ không kịp phản ứng; tu theo hướng này gia tăng Bỏ Qua Phòng Ngự Đối Phương, Độ Tập Trung, Chính Xác."
            : r == PHUNG ? "Phụng Tử dùng chân khí Phụng Tử Quang đem lại hiệu quả hỗ trợ vô biên, kéo dài hiệu quả các chiêu thức võ công; tu theo hướng này gia tăng Xác Suất Xuất Chiêu, Độ Tập Trung, Thời Gian Hỗ Trợ Tấn Công, Thời Gian Hỗ Trợ Phòng Thủ."
            : "";

        /// <summary>Hướng đã chọn ở c.Mats (số REBORN_ROUTE_* của KSG, 0 chưa chọn); không đổi hình dạng save [Đ]</summary>
        public const string K_ROUTE = "cs_huong";
        public static int Route(Char c) { double r = c?.Mats?[K_ROUTE] ?? 0; return r >= 1 && r <= 4 ? (int)r : 0; }
        /// <summary>Tầng bộ ngoại trang ứng với số lần trùng sinh n: min(n, 10), 0 khi chưa trùng sinh</summary>
        public static int Tang(double rebirth) => rebirth < 1 ? 0 : (int)Math.Min(MAX_TANG, Math.Floor(rebirth));

        /// <summary>Đổi hướng (KsgReborn:ChangeRoute): tầng × 100 Xu; game trả linh thạch thường quy đổi như Ngự Các (Shops.LsTOf: xu × XU_LS)</summary>
        public const double CHANGE_XU = 100, XU_LS = 2;
        public static double ChangeLsT(int tang) => tang * CHANGE_XU * XU_LS;
        /// <summary>Nhận lại ấn và ngoại trang (KsgReborn:ReceiveCoatAndSeal): 100 × tầng vàng JX2 (TrangBiBo.Money)</summary>
        public const double RECEIVE_VANG = 100;
        public static double ReceiveVang(int tang) => tang * RECEIVE_VANG;

        /// <summary>Ba món của tầng, hướng, dáng (1 hay 3); thiếu thì rỗng</summary>
        public static List<(string T, string Lines)> Set(int tang, int route, int body)
        {
            var r = new List<(string, string)>();
            foreach (var x in COATS) if (x.Tang == tang && x.Route == route && x.Body == body) r.Add((x.T, x.Lines));
            return r;
        }

        static HashSet<string> allT;
        /// <summary>
        /// Món t là ngoại trang chuyển sinh (bộ của mọi tầng, mọi hướng cộng các bộ đời cũ trong tbRemoveCoatP): nhận bộ mới thì các món này ở ô
        /// ngoại trang và trong túi bị xóa như KsgItem:DeleteAll của server
        /// </summary>
        public static bool IsCoat(string t)
        {
            if (allT == null)
            {
                var s = new HashSet<string>();
                foreach (var x in COATS) s.Add(x.T);
                foreach (var p in OLD_P) foreach (var d in new[] { 108, 109, 110 }) foreach (var b in new[] { 0, 2 }) s.Add(d + "_" + (p + b));
                allT = s;
            }
            return t != null && allT.Contains(t);
        }

        /// <summary>
        /// Hiệu ứng của dòng "mã:cấp,..." theo khóa chỉ số của game: mỗi dòng item_attribute qua Jx2Attrs.Line với FIXED_K, trị bảng chia 10
        /// như uẩn linh (thoi-trang.md mục 9) [Đ]; hiệu ứng game chưa có tác dụng thì bỏ (không bày)
        /// </summary>
        public static List<Affix> Effect(string lines)
        {
            var r = new List<Affix>();
            if (string.IsNullOrEmpty(lines)) return r;
            foreach (var p in lines.Split(','))
            {
                int k = p.IndexOf(':'); if (k <= 0) continue;
                if (!int.TryParse(p.Substring(k + 1), out int lv)) continue;
                r.AddRange(Jx2Attrs.Line(Jx2Attrs.Get(p.Substring(0, k)), lv, 0.5, 1, Jx2Attrs.FIXED_K, true));
            }
            return r;
        }

        /// <summary>
        /// Phần hiệu ứng gắn sẵn của món ngoại trang chuyển sinh: các Affix có mã dòng thuộc bộ của mẫu it.T (mọi tầng, mọi hướng). Khảm uẩn
        /// linh thay hiệu ứng uẩn linh cũ nhưng giữ phần này, vì trên server dòng chuyển sinh là thuộc tính của món, uẩn linh là phần thêu riêng
        /// </summary>
        public static List<Affix> Base(Item it)
        {
            var keep = new List<Affix>(); if (it?.Affix == null || !IsCoat(it.T)) return keep;
            var ids = new HashSet<string>();
            foreach (var x in COATS)
                if (x.T == it.T && x.Lines.Length > 0) foreach (var p in x.Lines.Split(',')) { int k = p.IndexOf(':'); if (k > 0) ids.Add(p.Substring(0, k)); }
            foreach (var a in it.Affix) if (a.J != null && ids.Contains(a.J)) keep.Add(a);
            return keep;
        }
    }
}
