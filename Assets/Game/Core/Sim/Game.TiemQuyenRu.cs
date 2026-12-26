// Tiệm quyến rũ (equip_shop 3080, docs/thiet-ke/thoi-trang.md mục 15, vòng T5): đổi điểm quyến rũ dùng được lấy hộp ngoại trang, thú cưỡi,
// trang sức đeo hông (mở từ vòng T11, khi trang sức có hình); túi trang sức còn khóa vì server không có script mở túi. Luật, bảng ở Data/TiemQuyenRu.cs, TiemQuyenRuGen.cs. Sim không mở tủ áo nên mốc không đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Điểm quyến rũ dùng được (task 3463 của server)</summary>
        public double TqrUsable => TiemQuyenRu.Usable(C);

        /// <summary>Vì sao chưa đổi được hàng thứ i của tiệm; null là được</summary>
        public string TqrWhy(int i)
        {
            var c = C; if (i < 0 || i >= TiemQuyenRu.WARES.Length) return "Không có hàng này.";
            var w = TiemQuyenRu.WARES[i];
            if (!TiemQuyenRu.Fits(w, c)) return "Hàng này không hợp dáng người.";
            string k = TiemQuyenRu.Kind(w.Jx);
            if (k == TiemQuyenRu.K_BAG) return "Túi trang sức chưa mở được (máy chủ chưa có cách mở túi).";
            if (k == TiemQuyenRu.K_ORN && Jx2Items.Get(TiemQuyenRu.OrnOf(w.Jx)) == null) return "Trang sức này chưa có trong game.";
            if (ThoiTrang.Charm(c) < w.Limit) return "Tổng Mị lực cần từ " + Js.Num(w.Limit) + ".";
            if (TqrUsable < w.Cost) return "Cần " + Js.Num(w.Cost) + " điểm quyến rũ (có " + Js.Num(Math.Floor(TqrUsable)) + ").";
            if (k == TiemQuyenRu.K_MOUNT)
            {
                var id = TiemQuyenRu.MountOf(w.Jx);
                if (Mounts.Get(id) == null) return "Thú cưỡi này chưa có trong game.";
                if (HasMount(id) && MountExpire(id) == null) return "Đã có " + Mounts.Get(id).Name + ".";
            }
            if (k == TiemQuyenRu.K_ORN && Chars.BagFull(c)) return "Hành trang đã đầy.";
            if (k == TiemQuyenRu.K_BOX)
            {
                int n = 0, body = ThoiTrang.BodyOf(c); foreach (var b in TiemQuyenRu.BOXES) if (b.Box == w.Jx && b.Body == body) n++;
                if (Chars.BagFree(c) < n) return "Hành trang cần " + Js.Num(n) + " ô trống.";
            }
            return null;
        }

        /// <summary>
        /// Đổi hàng thứ i: trừ điểm quyến rũ dùng được (cộng phần tổng Mị lực tăng thêm trước), nhận thú cưỡi vĩnh viễn hay mở luôn hộp ngoại
        /// trang ra các món vĩnh viễn, khóa theo dáng (give_item_by_body của ib_present_box.lua) [Đ]
        /// </summary>
        public bool TqrBuy(int i)
        {
            if (TqrWhy(i) != null) return false;
            var c = C; var w = TiemQuyenRu.WARES[i];
            double total = ThoiTrang.Charm(c);
            c.Mats[TiemQuyenRu.K_DUNG] = TiemQuyenRu.Usable(c) - w.Cost;
            c.Mats[TiemQuyenRu.K_MOC] = Math.Max(Math.Max(0, c.Mats[TiemQuyenRu.K_MOC]), total);
            var got = new List<string>();
            if (TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_MOUNT)
            {
                var id = TiemQuyenRu.MountOf(w.Jx);
                if (GainMountTimed(id, 0)) got.Add(Mounts.Get(id).Name);
            }
            else if (TiemQuyenRu.Kind(w.Jx) == TiemQuyenRu.K_ORN)
            {
                // Trang sức đeo hông vĩnh viễn, vào túi (thu vào ngăn trang sức của tủ áo thì cộng Mị lực như món mua ở ngăn)
                var it = TtGive(TiemQuyenRu.OrnOf(w.Jx), null, false); if (it != null) got.Add(Items.ItemName(it));
            }
            else
            {
                int body = ThoiTrang.BodyOf(c);
                foreach (var b in TiemQuyenRu.BOXES) if (b.Box == w.Jx && b.Body == body) { var it = TtGive(b.T, null, false); if (it != null) got.Add(Items.ItemName(it)); }
            }
            Log("Tiệm quyến rũ: đổi " + w.Name + " (" + Js.Num(w.Cost) + " điểm quyến rũ), nhận " + string.Join(", ", got) + ".", "good");
            Rev++; return true;
        }
    }
}
