// Thẻ Phong Hoa của Tủ áo (docs/thiet-ke/thoi-trang.md mục 15.8, chủ dự án chốt 27/12/2026): đổi Phiếu Đổi Ngoại Trang kèm điểm Phong Hoa lấy
// ngoại trang, túi ngoại trang, Xe Tuần Lộc (Tiệm Phong Hoa 3071) và trang sức đeo hông (phần trả phiếu của 3128) theo equip_shop_exchange. Món
// nhận vĩnh viễn, khóa (BangdingFlag 1, "mọi ngoại trang đổi ở cửa hàng Phong Hoa đều vĩnh viễn" của VNG). Luật, bảng ở Data/PhongHoa.cs,
// PhongHoaGen.cs. Sim không mở tủ áo nên mốc không đổi.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số Phiếu Đổi Ngoại Trang trong hành trang, cả khóa lẫn không khóa</summary>
        public double PhPhieu => GoodsAll(PhongHoa.PHIEU);

        /// <summary>Số ô hành trang hàng thứ i cần: ngoại trang, trang sức 1 ô, túi số món mở ra đúng dáng, thú cưỡi 0</summary>
        int PhCells(int i)
        {
            var w = PhongHoa.WARES[i]; string k = PhongHoa.Kind(w.Jx);
            if (k == PhongHoa.K_TT || k == PhongHoa.K_ORN) return 1;
            return k == PhongHoa.K_BOX ? PhongHoa.Contents(w.Jx, ThoiTrang.BodyOf(C)).Count : 0;
        }

        /// <summary>Vì sao chưa đổi được hàng thứ i của thẻ Phong Hoa; null là được</summary>
        public string PhWhy(int i)
        {
            var c = C; if (i < 0 || i >= PhongHoa.WARES.Length) return "Không có hàng này.";
            var w = PhongHoa.WARES[i];
            if (!PhongHoa.Fits(w, c)) return "Hàng này không hợp dáng người.";
            string k = PhongHoa.Kind(w.Jx);
            if (k == PhongHoa.K_LOCK) return "Túi ngoại trang này chưa mở được (máy chủ chưa có cách mở túi).";
            if ((k == PhongHoa.K_TT || k == PhongHoa.K_ORN) && Jx2Items.Get(PhongHoa.TOf(w.Jx)) == null) return "Món này chưa có trong game.";
            if (k == PhongHoa.K_BOX && PhCells(i) == 0) return "Túi này không có bộ hợp dáng người.";
            if (k == PhongHoa.K_MOUNT)
            {
                var id = PhongHoa.MountOf(w.Jx);
                if (Mounts.Get(id) == null) return "Thú cưỡi này chưa có trong game.";
                if (HasMount(id) && MountExpire(id) == null) return "Đã có " + Mounts.Get(id).Name + ".";
            }
            double ph = PhPhieu;
            if (ph < w.Phieu) return "Cần " + Js.Grp(w.Phieu) + " Phiếu Đổi Ngoại Trang (có " + Js.Grp(ph) + ").";
            if (TsPoints < w.Diem) return "Cần " + Js.Grp(w.Diem) + " điểm Phong Hoa (có " + Js.Grp(Math.Floor(TsPoints)) + ").";
            // Nộp hết phiếu thì ô của chồng phiếu trống ra trước khi nhận món (Chars.StackCells tính một ô cho cả bản khóa lẫn không khóa)
            int need = PhCells(i), free = Chars.BagFree(c) + (ph - w.Phieu < 1 ? 1 : 0);
            if (free < need) return need == 1 ? "Hành trang đã đầy." : "Hành trang cần " + Js.Grp(need) + " ô trống.";
            return null;
        }

        /// <summary>
        /// Đổi hàng thứ i: nộp phiếu (bản khóa trước) và điểm Phong Hoa, nhận ngoại trang, trang sức vĩnh viễn vào hành trang (thu vào tủ thì cộng
        /// Mị lực như món mua ở thẻ Bán, Trang sức), mở luôn túi ngoại trang ra cả bộ đúng dáng [Đ], hay nhận thú cưỡi vĩnh viễn
        /// </summary>
        public bool PhBuy(int i)
        {
            if (PhWhy(i) != null) return false;
            var c = C; var w = PhongHoa.WARES[i]; string k = PhongHoa.Kind(w.Jx);
            TakeGoods(PhongHoa.PHIEU, w.Phieu);
            c.Mats[TrangSuc.K_PTS] = TsPoints - w.Diem;
            var got = new List<string>();
            if (k == PhongHoa.K_MOUNT)
            {
                var id = PhongHoa.MountOf(w.Jx);
                if (GainMountTimed(id, 0)) got.Add(Mounts.Get(id).Name);
            }
            else if (k == PhongHoa.K_BOX)
            {
                foreach (var t in PhongHoa.Contents(w.Jx, ThoiTrang.BodyOf(c))) { var it = TtGive(t, null, false); if (it != null) got.Add(Items.ItemName(it)); }
            }
            else { var it = TtGive(PhongHoa.TOf(w.Jx), null, false); if (it != null) got.Add(Items.ItemName(it)); }
            Log("Phong Hoa: đổi " + PhName(i) + " (" + Js.Grp(w.Phieu) + " Phiếu Đổi Ngoại Trang" + (w.Diem > 0 ? ", " + Js.Grp(w.Diem) + " điểm Phong Hoa" : "") + "), nhận " + string.Join(", ", got) + ".", "good");
            Rev++; return true;
        }

        /// <summary>Tên hàng thứ i: món ngoại trang, trang sức theo tên mẫu (items.tsv), thú cưỡi theo Mounts, túi theo other.txt</summary>
        public string PhName(int i)
        {
            if (i < 0 || i >= PhongHoa.WARES.Length) return "";
            var w = PhongHoa.WARES[i]; string k = PhongHoa.Kind(w.Jx);
            if (k == PhongHoa.K_TT || k == PhongHoa.K_ORN) return Jx2Items.Get(PhongHoa.TOf(w.Jx))?.Name ?? w.Name;
            if (k == PhongHoa.K_MOUNT) return Mounts.Get(PhongHoa.MountOf(w.Jx))?.Name ?? w.Name;
            return w.Name;
        }
    }
}
