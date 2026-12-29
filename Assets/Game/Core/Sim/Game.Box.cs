// Rương ở Thủ khố (Data/BoxRules, docs/thiet-ke/jx2-cua-hang-thu-kho.md mục 3): gửi, rút trang bị, vật phẩm xếp chồng, bình thuốc và tiền,
// mở thêm trang bằng Lệnh Bài Mở Rộng Rương. Mọi lệnh cần đứng gần một NPC vai "box" (Thủ khố ở các thành), từ cấp BoxRules.LVL. Auto không
// dùng rương.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Một ô rương: trang bị (It), hoặc một chồng bình thuốc (PotK, PotT, N tới BoxRules.POT_STACK), hoặc vật phẩm xếp chồng (Key là khóa
    /// c.Mats của món, Goods là id món, Locked là phần khóa, N là số đang gửi)
    /// </summary>
    public struct BoxSlot
    {
        public Item It;
        public string PotK; public int PotT;
        public string Key, Goods; public bool Locked;
        public double N;
    }

    public partial class Game
    {
        /// <summary>Sức chứa rương hiện tại (số trang đã mở × 35 ô)</summary>
        public int BoxCap => (int)(Math.Max(BoxRules.PAGES0, Math.Min(BoxRules.PAGES_MAX, C.BoxPages)) * BoxRules.PAGE);

        /// <summary>Số ô rương đang dùng: mỗi trang bị một ô, mỗi khóa vật phẩm xếp chồng một ô, mỗi BoxRules.POT_STACK bình thuốc một ô</summary>
        public int BoxUsed
        {
            get
            {
                var c = C; int n = (c.Box?.Count ?? 0) + BoxPotCells();
                if (c.BoxMats != null) foreach (var kv in c.BoxMats) if (kv.Value >= 1) n++;
                return n;
            }
        }

        /// <summary>
        /// Các ô rương theo thứ tự hiện: trang bị (thứ tự gửi, nút sắp xếp thì theo SortItems), bình thuốc (máu rồi nội lực, phẩm cấp thấp
        /// trước, mỗi chồng tối đa BoxRules.POT_STACK bình), vật phẩm xếp chồng (theo thứ tự khóa trong BoxMats)
        /// </summary>
        public List<BoxSlot> BoxCells()
        {
            var c = C; var r = new List<BoxSlot>();
            if (c.Box != null) foreach (var it in c.Box) r.Add(new BoxSlot { It = it });
            AddBoxPotSlots(r);
            if (c.BoxMats != null)
                foreach (var kv in c.BoxMats)
                {
                    if (!(kv.Value >= 1)) continue;
                    var id = Shops.GoodsOfKey(kv.Key, out bool lk);
                    r.Add(new BoxSlot { Key = kv.Key, Goods = id, Locked = lk, N = kv.Value });
                }
            return r;
        }

        /// <summary>Vì sao chưa mở được rương (null là mở được): cấp, đứng xa Thủ khố</summary>
        public string BoxWhy()
        {
            if (C.Lvl < BoxRules.LVL) return "Tới cấp " + Js.Grp(BoxRules.LVL) + " mới thuê được rương.";
            if (!Near("box")) return "Phải đứng gần Thủ khố.";
            return null;
        }

        /// <summary>Gửi một món trong túi vào rương; true là đã gửi</summary>
        public bool BoxPut(Item it)
        {
            var c = C; if (BoxWhy() != null || it == null || BoxUsed >= BoxCap) return false;
            int i = c.Bag.IndexOf(it); if (i < 0) return false;
            c.Bag.RemoveAt(i); c.Box.Add(it); Rev++; return true;
        }

        /// <summary>Rút một món trong rương về túi; true là đã rút</summary>
        public bool BoxTake(Item it)
        {
            var c = C; if (BoxWhy() != null || it == null || Chars.BagFull(c)) return false;
            int i = c.Box.IndexOf(it); if (i < 0) return false;
            c.Box.RemoveAt(i); c.Bag.Add(it); Rev++; return true;
        }

        /// <summary>Số sẽ chuyển khi xin n trong have: xin từ have trở lên là chuyển hết (kể cả phần lẻ), không thì phần nguyên của n</summary>
        static double BoxAmount(double n, double have) => n >= have ? have : Math.Floor(n);

        /// <summary>
        /// Gửi tối đa n món hàng id (phần khóa hay phần tự do) từ hành trang vào rương, giữ nguyên khóa c.Mats của món; trả số đã gửi. Chỉ
        /// nhận món đang hiện ở hành trang (Chars.BagGoods). Món chưa có trong rương cần một ô trống.
        /// </summary>
        public double BoxPutGoods(string id, bool locked, double n)
        {
            var c = C; if (BoxWhy() != null || id == null || !(n > 0) || c.Mats == null) return 0;
            if (!Chars.BagGoods(c).Contains(id)) return 0;
            string key = Shops.MatKey(id, locked); double have = c.Mats[key]; if (!(have >= 1)) return 0;
            if (c.BoxMats == null) c.BoxMats = new JsMap<double>();
            if (!(c.BoxMats[key] >= 1) && BoxUsed >= BoxCap) return 0;
            double amt = BoxAmount(n, have); if (amt <= 0) return 0;
            if (have - amt > 0) c.Mats[key] = have - amt; else c.Mats.Delete(key);
            c.BoxMats[key] = c.BoxMats[key] + amt; Rev++; return amt;
        }

        /// <summary>Rút tối đa n món của ô vật phẩm xếp chồng có khóa key về hành trang (cùng khóa c.Mats); món chưa có trong hành trang cần một ô trống</summary>
        public double BoxTakeGoods(string key, double n)
        {
            var c = C; if (BoxWhy() != null || key == null || !(n > 0) || c.BoxMats == null) return 0;
            double have = c.BoxMats[key]; if (!(have > 0)) return 0;
            var id = Shops.GoodsOfKey(key, out _);
            if (!Chars.BagGoods(c).Contains(id) && Chars.BagFull(c)) return 0;
            double amt = BoxAmount(n, have); if (amt <= 0) return 0;
            if (have - amt > 0) c.BoxMats[key] = have - amt; else c.BoxMats.Delete(key);
            if (c.Mats == null) c.Mats = new JsMap<double>();
            c.Mats[key] = c.Mats[key] + amt; Rev++; return amt;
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
            double next = C.BoxPages + 1; if (next > BoxRules.PAGES_MAX) return "Rương đã mở đủ " + Js.Grp(BoxRules.PAGES_MAX) + " trang.";
            double need = BoxRules.PageCost(next);
            return BoxKeys < need ? "Cần " + Js.Grp(need) + " " + ItemLooks.Goods(BoxRules.KEY).Name + ", đang có " + Js.Grp(BoxKeys) + "." : null;
        }

        /// <summary>Mở thêm một trang rương: tiêu lệnh bài, phần khóa trước rồi tới phần tự do</summary>
        public bool BoxExpand()
        {
            if (BoxExpandWhy() != null) return false;
            var c = C; double next = c.BoxPages + 1, need = BoxRules.PageCost(next);
            string lk = Shops.MatKey(BoxRules.KEY, true), fk = Shops.MatKey(BoxRules.KEY, false);
            double a = Math.Min(need, c.Mats[lk]); c.Mats[lk] = c.Mats[lk] - a; c.Mats[fk] = c.Mats[fk] - (need - a);
            c.BoxPages = next; Log("Rương mở thêm trang " + Js.Grp(next) + ", chứa được " + Js.Grp(BoxCap) + " ô.", "good");
            Rev++; return true;
        }
    }
}
