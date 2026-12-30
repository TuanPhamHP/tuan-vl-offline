// Nguồn yếu quyết theo JX2 (đợt MT4, Data/HanhCuoc.cs): Lệnh bài sư môn theo điểm cống hiến, Hành Cước Thương Nhân đổi lệnh bài lấy
// yếu quyết hoặc nộp 5 yếu quyết bất kỳ lấy 1 cuốn của hệ phái tự chọn, cửa hàng yếu quyết của hệ phái mới. Gieo bằng bookRng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------------- Lệnh bài sư môn ---------------- */

        /// <summary>
        /// Gọi sau mỗi lần cộng điểm sư môn: cứ đủ CARD_PTS điểm cống hiến kể từ lần phát trước thì được một Lệnh bài sư môn của phái mình
        /// (phái không có lệnh bài thì chỉ tính điểm). Điểm giảm (đổi điểm sư môn) thì mốc lùi theo, như script JX2
        /// </summary>
        void SumonCard()
        {
            var c = C; var m = c.Mats; if (m == null) return;
            double pts = Sumon.Pts, last = m[HanhCuoc.K_CARD_PTS];
            if (pts < last) { m[HanhCuoc.K_CARD_PTS] = pts; return; }
            bool has = HanhCuoc.CARD.TryGetValue(c.Sect ?? "", out var card);
            while (pts - last >= HanhCuoc.CARD_PTS)
            {
                last += HanhCuoc.CARD_PTS;
                if (has) { m[card.Key] = m[card.Key] + 1; Log("Cống hiến sư môn đủ " + Js.Grp(HanhCuoc.CARD_PTS) + " điểm, nhận được " + card.Name + ".", "good"); }
            }
            m[HanhCuoc.K_CARD_PTS] = last;
        }

        /// <summary>Số Lệnh bài sư môn của phái mình đang có (cả món khóa)</summary>
        public double CardHave() => HanhCuoc.CARD.TryGetValue(C.Sect ?? "", out var card) ? C.Mats[card.Key] + C.Mats[Shops.LOCK + card.Key] : 0;
        void CardPay(double n)
        {
            if (!HanhCuoc.CARD.TryGetValue(C.Sect ?? "", out var card)) return;
            var m = C.Mats; string lk = Shops.LOCK + card.Key;
            double a = Math.Min(n, m[lk]); m[lk] = m[lk] - a; m[card.Key] = m[card.Key] - (n - a);
        }

        /* ---------------- Hành Cước Thương Nhân ---------------- */

        /// <summary>Giờ hiện tại (0..23,99) theo GMT+7 của đồng hồ game</summary>
        public double HourNow => ((C.Epoch + Economy.TZ_OFFSET_H * 3600e3) % 86400e3 + 86400e3) % 86400e3 / 3600e3;
        /// <summary>Số lần đổi còn lại hôm nay ở Hành Cước Thương Nhân; vô hạn khi HanhCuoc.DAILY là 0 (không giới hạn)</summary>
        public double HanhCuocLeft
        {
            get
            {
                if (HanhCuoc.DAILY <= 0) return double.PositiveInfinity;
                var m = C.Mats; return m[HanhCuoc.K_DAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, HanhCuoc.DAILY - m[HanhCuoc.K_N]) : HanhCuoc.DAILY;
            }
        }

        /// <summary>Điều kiện chung của mọi lần đổi: đúng thành, sau giờ HOUR, cấp và đã vào phái, còn lượt</summary>
        string HanhCuocBase(int times)
        {
            var c = C; if (!Jx2Books.Loaded) return "Chưa nạp bảng yếu quyết.";
            if (Map?.Def == null || !HanhCuoc.MAPS.Contains(Map.Def.Id)) return "Hành Cước Thương Nhân chỉ buôn bán ở Biện Kinh, Tương Dương, Thành Đô.";
            if (HourNow < HanhCuoc.HOUR) return "Thương nhân chỉ buôn bán từ " + Js.Grp(HanhCuoc.HOUR) + " giờ, giờ này ông đang nghỉ chân.";
            if (c.Lvl < HanhCuoc.LVL || c.Sect == "tanthu") return "Phải đạt cấp " + Js.Grp(HanhCuoc.LVL) + " và đã gia nhập môn phái mới đổi được.";
            if (HanhCuocLeft < times) return HanhCuocLeft <= 0 ? "Hôm nay đã đổi đủ " + Js.Grp(HanhCuoc.DAILY) + " lần, ngày mai quay lại." : "Hôm nay chỉ còn đổi được " + Js.Grp(HanhCuocLeft) + " lần.";
            return null;
        }

        /// <summary>Vì sao chưa đổi được n yếu quyết bằng Lệnh bài sư môn; null là được</summary>
        public string HanhCuocWhy(int n)
        {
            string b = HanhCuocBase(n); if (b != null) return b;
            if (!HanhCuoc.CARD.ContainsKey(C.Sect ?? "")) return "Môn phái của ngươi không có Lệnh bài sư môn, yếu quyết mua ở chủ quầy trong môn phái.";
            if (CardHave() < HanhCuoc.CARDS * n) return "Cần " + Js.Grp(HanhCuoc.CARDS * n) + " Lệnh bài sư môn, đang có " + Js.Grp(CardHave()) + ".";
            if (C.Money < HanhCuoc.COST * n) return "Cần " + Economy.Money(HanhCuoc.COST * n) + ".";
            return null;
        }

        /// <summary>Đổi n yếu quyết bằng Lệnh bài sư môn: mỗi cuốn ngẫu nhiên trong toàn bộ yếu quyết cổ điển phổ thông, hiếm thì rất ít; trả id các cuốn nhận được</summary>
        public List<int> HanhCuocTrade(int n)
        {
            var got = new List<int>(); if (HanhCuocWhy(n) != null) return got;
            CardPay(HanhCuoc.CARDS * n); C.Money -= HanhCuoc.COST * n;
            for (int i = 0; i < n; i++)
            {
                var j = HanhCuocRoll(Jx2Books.JUES.FindAll(x => x.Cls == "pho"), Jx2Books.JUES.FindAll(x => x.Cls == "hiem"));
                if (j == null) continue; GainJue(j.Id, 1, false); got.Add(j.Id);
            }
            HanhCuocCount(n);
            Log("Hành Cước Thương Nhân đổi " + Js.Grp(n) + " yếu quyết: " + string.Join(", ", got.ConvertAll(x => Jx2Books.Jue(x).Name)) + ".", "good");
            Rev++; return got;
        }

        /// <summary>Vì sao chưa nộp được 5 yếu quyết này để lấy một cuốn của hệ phái route; null là được</summary>
        public string HanhCuocSwapWhy(int route, IList<double> give)
        {
            string b = HanhCuocBase(1); if (b != null) return b;
            if (Array.IndexOf(HanhCuoc.SWAP_ROUTES, route) < 0) return "Hệ phái này không đổi ở đây.";
            if (give == null || give.Count != HanhCuoc.SWAP_N) return "Phải nộp đúng " + HanhCuoc.SWAP_N + " yếu quyết.";
            var need = new Dictionary<double, int>(); foreach (var id in give) need[id] = (need.TryGetValue(id, out var k) ? k : 0) + 1;
            foreach (var kv in need) if (JueHave(kv.Key) < kv.Value) return "Không đủ " + (Jx2Books.Jue(kv.Key)?.Name ?? "yếu quyết") + " trong hành trang.";
            if (C.Money < HanhCuoc.SWAP_COST) return "Cần " + Economy.Money(HanhCuoc.SWAP_COST) + ".";
            return null;
        }

        /// <summary>Nộp 5 yếu quyết bất kỳ và tiền, nhận một yếu quyết của hệ phái route (phổ thông, hiếm thì rất ít); trả id cuốn nhận được, 0 khi không đổi được</summary>
        public int HanhCuocSwap(int route, IList<double> give)
        {
            if (HanhCuocSwapWhy(route, give) != null) return 0;
            var m = C.Mats;
            foreach (var id in give) { string k = Jx2Books.JueKey(id), lk = Shops.LOCK + k; if (m[lk] >= 1) m[lk] = m[lk] - 1; else m[k] = m[k] - 1; }
            C.Money -= HanhCuoc.SWAP_COST;
            var j = HanhCuocRoll(Jx2Books.JUES.FindAll(x => x.Cls == "pho" && x.Route == route), Jx2Books.JUES.FindAll(x => x.Cls == "hiem" && x.Route == route),
                Jx2Books.JUES.FindAll(x => x.Cls == "pho").Count, Jx2Books.JUES.FindAll(x => x.Cls == "hiem").Count);
            HanhCuocCount(1);
            if (j == null) { Rev++; return 0; }
            GainJue(j.Id, 1, false); Log("Hành Cước Thương Nhân nhận 5 yếu quyết, trao " + j.Name + ".", "good"); Rev++; return j.Id;
        }

        /// <summary>
        /// Gieo một cuốn: random(1, phổ thông × RARE_K + hiếm) theo đúng số cuốn của cả bảng (script dùng cả bảng cả khi chọn hệ phái), vượt
        /// phần phổ thông là ra cuốn hiếm, nếu đang có cơ hội hiếm; rồi chọn đều trong danh sách
        /// </summary>
        JueDef HanhCuocRoll(List<JueDef> com, List<JueDef> rare, int comN = -1, int rareN = -1)
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            if (comN < 0) comN = com.Count; if (rareN < 0) rareN = rare.Count;
            bool rareOk = m[HanhCuoc.K_RARE_DAY] <= 0 || (m[HanhCuoc.K_RARE_N] >= HanhCuoc.RARE_GAP && day - m[HanhCuoc.K_RARE_DAY] >= HanhCuoc.RARE_DAYS);
            double x = Math.Floor(bookRng.Next() * (comN * HanhCuoc.RARE_K + rareN)) + 1;
            bool isRare = rareOk && rare.Count > 0 && x > comN * HanhCuoc.RARE_K;
            var list = isRare ? rare : com; if (list.Count == 0) return null;
            var j = list[(int)Math.Min(list.Count - 1, Math.Floor(bookRng.Next() * list.Count))];
            if (isRare) { m[HanhCuoc.K_RARE_DAY] = day; m[HanhCuoc.K_RARE_N] = 0; Log("Thương nhân trao một cuốn yếu quyết hiếm: " + j.Name + "!", "good"); }
            else m[HanhCuoc.K_RARE_N] = m[HanhCuoc.K_RARE_N] + 1;
            return j;
        }

        void HanhCuocCount(int n)
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            if (m[HanhCuoc.K_DAY] != day) { m[HanhCuoc.K_DAY] = day; m[HanhCuoc.K_N] = 0; }
            m[HanhCuoc.K_N] = m[HanhCuoc.K_N] + n;
        }

        /// <summary>Gợi ý 5 yếu quyết để nộp: cuốn của hệ phái khác trước, rồi cuốn trùng của hệ phái mình (giữ lại một cuốn mỗi loại)</summary>
        public List<double> HanhCuocPick()
        {
            var r = new List<double>(); string br = C.Branch;
            foreach (var pass in new[] { 0, 1 })
                foreach (var j in Jx2Books.JUES)
                {
                    double have = JueHave(j.Id); if (have < 1) continue;
                    bool mine = j.Branch == br; if ((pass == 0) == mine) continue;
                    double take = mine ? have - 1 : have; foreach (var x in r) if (x == j.Id) take--;
                    for (int i = 0; i < take && r.Count < HanhCuoc.SWAP_N; i++) r.Add(j.Id);
                    if (r.Count >= HanhCuoc.SWAP_N) return r;
                }
            return r;
        }

        /* ---------------- Cửa hàng yếu quyết của hệ phái mới ---------------- */

        /// <summary>Id chủ quầy yếu quyết đứng ở map (mỗi map nhiều nhất một quầy), không có thì null</summary>
        public static string YqShopIn(string map) => map == null ? null : World.NpcOfRole(map, HanhCuoc.SHOP_ROLE)?.Id;
        /// <summary>Yếu quyết bày ở quầy của chủ quầy npc (hệ phái mới), theo id</summary>
        public static List<JueDef> YqShopWares(string npc)
        {
            var r = new List<JueDef>(); if (npc == null || !HanhCuoc.SHOP.TryGetValue(npc, out var routes)) return r;
            foreach (var j in Jx2Books.JUES) if (j.Cls == "moi" && Array.IndexOf(routes, j.Route) >= 0) r.Add(j);
            return r;
        }
        public string YqBuyWhy(double id)
        {
            var j = Jx2Books.Jue(id); if (j == null) return "Không có yếu quyết này.";
            if (!YqShopWares(YqShopIn(Map?.Def?.Id)).Exists(x => x.Id == j.Id)) return "Quầy này không bán " + j.Name + ".";
            if (C.Money < HanhCuoc.SHOP_PRICE) return "Cần " + Economy.Money(HanhCuoc.SHOP_PRICE) + ".";
            return null;
        }
        public bool YqBuy(double id)
        {
            if (YqBuyWhy(id) != null) return false;
            C.Money -= HanhCuoc.SHOP_PRICE; GainJue(id, 1, false);
            Log("Mua " + Jx2Books.Jue(id).Name + ", hết " + Economy.Money(HanhCuoc.SHOP_PRICE) + ".", "good"); Rev++; return true;
        }
    }
}
