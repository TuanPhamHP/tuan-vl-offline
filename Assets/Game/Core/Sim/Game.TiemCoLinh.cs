// Tiệm tạp hóa Cổ Linh Thạch (equip_shop 3001), hàng ngoại trang phái (docs/thiet-ke/thoi-trang.md mục 15, vòng T12): mỗi món 10 Cổ Linh
// Thạch và 30.000 đồng JX2, hạn 720 giờ, khóa. Bảng ở Data/TiemCoLinhGen.cs (Tools/Jx2Gen/gen_tcl.py); Khắc bản của tiệm này ở thẻ Uẩn Linh.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        public double TclCoLinh => GoodsHave(TrangBiBo.CO_LINH, true) + GoodsHave(TrangBiBo.CO_LINH, false);

        /// <summary>Vì sao chưa đổi được hàng thứ i của tiệm 3001; null là được</summary>
        public string TclWhy(int i)
        {
            var c = C; if (i < 0 || i >= TiemCoLinh.WARES.Length) return "Không có hàng này.";
            var w = TiemCoLinh.WARES[i]; int body = ThoiTrang.BodyOf(c);
            if (w.Body != body) return "Hàng này không hợp dáng người.";
            if (Jx2Items.Get(w.T) == null) return "Món này chưa có trong game.";
            if (TclCoLinh < w.CoLinh) return "Cần " + Js.Num(w.CoLinh) + " Cổ Linh Thạch (có " + Js.Num(TclCoLinh) + ").";
            double m = TrangBiBo.Money(w.Money / 10000);
            if (c.Money < m) return "Không đủ tiền (cần " + Economy.Money(m) + ").";
            if (Chars.BagFull(c)) return "Hành trang đã đầy.";
            return null;
        }

        /// <summary>Đổi hàng thứ i: trừ Cổ Linh Thạch (khóa trước), tiền; nhận ngoại trang hạn 720 giờ, khóa</summary>
        public Item TclBuy(int i)
        {
            if (TclWhy(i) != null) return null;
            var c = C; var w = TiemCoLinh.WARES[i];
            TakeGoods(TrangBiBo.CO_LINH, w.CoLinh); c.Money -= TrangBiBo.Money(w.Money / 10000);
            var it = TtGive(w.T, c.Epoch + w.Hours * 3600e3, false);
            Log("Tiệm Cổ Linh Thạch: đổi " + Items.ItemName(it) + " (hạn " + Js.Num(w.Hours / 24) + " ngày), hết " + Js.Num(w.CoLinh) + " Cổ Linh Thạch.", "good");
            Rev++; return it;
        }
    }
}
