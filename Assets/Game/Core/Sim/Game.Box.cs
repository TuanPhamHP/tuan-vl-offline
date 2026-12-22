// Rương ở Thủ khố (Data/BoxRules, docs/thiet-ke/jx2-cua-hang-thu-kho.md mục 3): gửi, rút đồ và tiền, mở thêm trang bằng Lệnh Bài Mở Rộng
// Rương. Mọi lệnh cần đứng gần một NPC vai "box" (Thủ khố ở các thành), từ cấp BoxRules.LVL. Auto không dùng rương.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Sức chứa rương hiện tại (số trang đã mở × 35 ô)</summary>
        public int BoxCap => (int)(Math.Max(BoxRules.PAGES0, Math.Min(BoxRules.PAGES_MAX, C.BoxPages)) * BoxRules.PAGE);

        /// <summary>Vì sao chưa mở được rương (null là mở được): cấp, đứng xa Thủ khố</summary>
        public string BoxWhy()
        {
            if (C.Lvl < BoxRules.LVL) return "Tới cấp " + Js.Num(BoxRules.LVL) + " mới thuê được rương.";
            if (!Near("box")) return "Phải đứng gần Thủ khố.";
            return null;
        }

        /// <summary>Gửi một món trong túi vào rương; true là đã gửi</summary>
        public bool BoxPut(Item it)
        {
            var c = C; if (BoxWhy() != null || it == null || c.Box.Count >= BoxCap) return false;
            int i = c.Bag.IndexOf(it); if (i < 0) return false;
            c.Bag.RemoveAt(i); c.Box.Add(it); Rev++; return true;
        }

        /// <summary>Rút một món trong rương về túi; true là đã rút</summary>
        public bool BoxTake(Item it)
        {
            var c = C; if (BoxWhy() != null || it == null || c.Bag.Count >= Chars.BAG_MAX) return false;
            int i = c.Box.IndexOf(it); if (i < 0) return false;
            c.Box.RemoveAt(i); c.Bag.Add(it); Rev++; return true;
        }

        /// <summary>Gửi tối đa n Đồng vào rương, không quá trần theo cấp (BoxRules.MoneyCap); trả số đã gửi</summary>
        public double BoxPutMoney(double n)
        {
            var c = C; if (BoxWhy() != null || !(n > 0)) return 0;
            n = Math.Floor(Math.Min(n, Math.Min(c.Money, BoxRules.MoneyCap(c.Lvl) - c.BoxMoney))); if (n <= 0) return 0;
            c.Money -= n; c.BoxMoney += n; Rev++; return n;
        }

        /// <summary>Rút tối đa n Đồng từ rương; trả số đã rút</summary>
        public double BoxTakeMoney(double n)
        {
            var c = C; if (BoxWhy() != null || !(n > 0)) return 0;
            n = Math.Floor(Math.Min(n, c.BoxMoney)); if (n <= 0) return 0;
            c.BoxMoney -= n; c.Money += n; Rev++; return n;
        }

        /// <summary>Số Lệnh Bài Mở Rộng Rương đang có (phần khóa và phần tự do)</summary>
        public double BoxKeys => C.Mats[Shops.MatKey(BoxRules.KEY, true)] + C.Mats[Shops.MatKey(BoxRules.KEY, false)];

        /// <summary>Vì sao chưa mở được trang kế tiếp (null là mở được)</summary>
        public string BoxExpandWhy()
        {
            var w = BoxWhy(); if (w != null) return w;
            double next = C.BoxPages + 1; if (next > BoxRules.PAGES_MAX) return "Rương đã mở đủ " + Js.Num(BoxRules.PAGES_MAX) + " trang.";
            double need = BoxRules.PageCost(next);
            return BoxKeys < need ? "Cần " + Js.Num(need) + " " + ItemLooks.Goods(BoxRules.KEY).Name + ", đang có " + Js.Num(BoxKeys) + "." : null;
        }

        /// <summary>Mở thêm một trang rương: tiêu lệnh bài, phần khóa trước rồi tới phần tự do</summary>
        public bool BoxExpand()
        {
            if (BoxExpandWhy() != null) return false;
            var c = C; double next = c.BoxPages + 1, need = BoxRules.PageCost(next);
            string lk = Shops.MatKey(BoxRules.KEY, true), fk = Shops.MatKey(BoxRules.KEY, false);
            double a = Math.Min(need, c.Mats[lk]); c.Mats[lk] = c.Mats[lk] - a; c.Mats[fk] = c.Mats[fk] - (need - a);
            c.BoxPages = next; Log("Rương mở thêm trang " + Js.Num(next) + ", chứa được " + Js.Num(BoxCap) + " món.", "good");
            Rev++; return true;
        }
    }
}
