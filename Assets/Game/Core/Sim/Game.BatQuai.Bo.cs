// Linh Thạch Bát Quái vòng 3 (Data/BatQuaiBo.cs, docs/thiet-ke/bat-quai.md mục 9): bộ Bát Quái ở ba anh em Công Dã. Hợp bộ (gongyeshijia.lua
// hecheng_bagua, engine 0xa95a90): bốn món Bát Quái đã kích hoạt đúng quẻ, đúng khoảng linh khí; mỗi dòng bộ gieo cấp theo ba_gua_attr_active
// trong khoảng do giá trị vật thêm vào và trung bình cấp quẻ quyết định. Tách bộ (dasan_bagua_item): theo ba_gua_suit_scatter có thể mất 1 tới 3
// món, nạp từ 10.000 giá trị thì không mất. Bát Quái Bảo Điển (bagua_baodian). Bộ lưu ở Item.Bs, dòng bộ cộng ở Chars.CalcStats (không tăng
// SAVE_V). Nguyệt Hoa (vật thêm vào) đổi ở Tụ Linh Đỉnh. RNG riêng của Bát Quái. Auto không gọi các lệnh này.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------- Vật thêm vào ---------- */
        /// <summary>Vì sao chưa đặt được các vật thêm vào add (id món hàng → số món); null là được: vật có giá trị (itemvalue.txt), số nguyên, đủ trong hành trang</summary>
        public string BqAddWhy(JsMap<double> add)
        {
            if (add == null) return null;
            foreach (var kv in add)
            {
                if (!(kv.Value > 0)) continue;
                if (!BatQuai.IsValueItem(kv.Key)) return $"{ItemLooks.Goods(kv.Key)?.Name ?? kv.Key} không phải vật thêm vào.";
                if (kv.Value != Math.Floor(kv.Value)) return "Số lượng không hợp lệ.";
                if (GoodsAll(kv.Key) < kv.Value) return $"Không đủ {ItemLooks.Goods(kv.Key)?.Name}: cần {Js.Grp(kv.Value)}, đang có {Js.Grp(GoodsAll(kv.Key))}.";
            }
            return null;
        }
        /// <summary>Trừ các vật thêm vào (khóa trước), theo thứ tự bảng VALUE_ITEMS</summary>
        void BqTakeAdd(JsMap<double> add) { if (add == null) return; foreach (var v in BatQuai.VALUE_ITEMS) { double n = add[v.Id]; if (n > 0) TakeGoods(v.Id, n); } }
        /// <summary>Chữ các vật thêm vào cho nhật ký ("2 Xích Thiết Tinh, 1 Nguyệt Hoa"); rỗng khi không có</summary>
        static string BqAddText(JsMap<double> add)
        {
            var l = new List<string>(); if (add != null) foreach (var v in BatQuai.VALUE_ITEMS) if (add[v.Id] > 0) l.Add(Js.Grp(add[v.Id]) + " " + ItemLooks.Goods(v.Id)?.Name);
            return string.Join(", ", l);
        }

        /* ---------- Hợp bộ ---------- */
        string BqCdWhy() => Near(BatQuai.ROLE_CD) ? null : "Phải đứng gần Công Dã ở Tương Dương, Dương Châu hay Đại Lý.";
        /// <summary>Món đang mặc rồi trong hành trang vào được ô part của bộ s (món Bát Quái đã kích hoạt, đúng quẻ, giới hạn linh khí trong khoảng, chưa vào bộ)</summary>
        public List<Item> BqSuitCand(BqSuitDef s, int part)
        {
            var r = new List<Item>(); if (s == null || part < 0 || part > 3) return r;
            var w = C.Equip[BatQuai.PART_SLOT[part]]; if (BatQuai.SuitFits(s, part, w)) r.Add(w);
            foreach (var it in C.Bag) if (BatQuai.SuitFits(s, part, it)) r.Add(it);
            return r;
        }
        /// <summary>Bốn món sẽ hợp vào bộ s theo ô đầu, áo, vũ khí, quần: món đầu tiên của BqSuitCand mỗi ô (đang mặc trước); null ở ô còn thiếu</summary>
        public Item[] BqSuitPick(BqSuitDef s)
        {
            var r = new Item[4]; for (int p = 0; p < 4; p++) { var l = BqSuitCand(s, p); r[p] = l.Count > 0 ? l[0] : null; }
            return r;
        }
        /// <summary>
        /// Vì sao chưa hợp được bộ suitId với các vật thêm vào add; null là được: đứng gần Công Dã, đủ bốn món (BqSuitPick), vật thêm vào hợp lệ,
        /// giá trị không quá cao so với trung bình cấp quẻ bốn món (cấp thấp nhất được phép theo giá trị phải tới trung bình cấp quẻ, engine 0xa95b31)
        /// </summary>
        public string BqComposeWhy(int suitId, JsMap<double> add = null)
        {
            var w = BqCdWhy(); if (w != null) return w;
            var s = BatQuai.Suit(suitId); if (s == null) return "Không có bộ Bát Quái này.";
            var pick = BqSuitPick(s);
            for (int p = 0; p < 4; p++)
                if (pick[p] == null) return $"Thiếu {BatQuai.PART_NAME[p]} Bát Quái quẻ {BatQuai.GUA_NAME[s.Gua[p]]} đã kích hoạt, giới hạn linh khí {Js.Num(s.LkMin)} tới {Js.Num(s.LkMax)}.";
            w = BqAddWhy(add); if (w != null) return w;
            double v = BatQuai.Value(add); int avg = BatQuai.SuitAvg(pick); var (lo, hi) = BatQuai.ActiveSpan(v);
            if (lo <= 0) return "Giá trị vật thêm vào vượt bảng.";
            if (Math.Min(hi, avg) < lo) return $"Giá trị vật thêm vào {Js.Grp(v)} cần trung bình cấp quẻ bốn món từ {lo}, đang là {avg}. Bớt vật thêm vào hay dùng món cấp quẻ cao hơn.";
            return null;
        }
        /// <summary>Gieo cấp trong [lo, hi] theo tỉ trọng của dòng giá trị v (engine 0xa95bef–0xa95cab: rand(tổng tỉ trọng) rồi cộng dồn; ngoài khoảng thì lấy lo)</summary>
        int BqRollLv(double v, int lo, int hi)
        {
            double sum = 0; for (int l = lo; l <= hi; l++) sum += BatQuai.ActiveW(v, l);
            if (!(sum > 0)) return lo;
            double x = Math.Floor(BqRng.Next() * sum), acc = 0;
            for (int l = lo; l <= hi; l++) { double wl = BatQuai.ActiveW(v, l); if (x >= acc && x < acc + wl) return l; acc += wl; }
            return lo;
        }
        /// <summary>
        /// Hợp bộ (BaguaCompose): trừ vật thêm vào, mỗi dòng bộ gieo cấp theo BatQuai.SuitSpan và tỉ trọng ba_gua_attr_active, lần lăn trị số gieo
        /// lúc này; bốn món mang cùng nhóm (Id của món đầu) và bản sao các dòng. Không thu tiền: hệ số BaGuaComposeRate = 10 của server nhân với gì
        /// chưa đọc được [Đ]
        /// </summary>
        public bool BqCompose(int suitId, JsMap<double> add = null)
        {
            var why = BqComposeWhy(suitId, add); if (why != null) { Log(why, "bad"); return false; }
            var s = BatQuai.Suit(suitId); var pick = BqSuitPick(s); double v = BatQuai.Value(add); int avg = BatQuai.SuitAvg(pick);
            string addText = BqAddText(add); BqTakeAdd(add);
            var lines = new List<HaoSlot>(); var parts = new List<string>();
            // Bốn món [Vô] cùng cấp quẻ 8 (mỗi món bốn viên cấp 8): mọi dòng bộ cấp 8, trị số tối đa (chủ dự án chốt 02/01/2027) [Đ]
            bool all8 = avg >= BatQuai.LV8;
            foreach (var id in s.Attr)
            {
                var (lo, hi) = BatQuai.SuitSpan(v, avg, BatQuai.MinLv(id));
                int lv = all8 ? BatQuai.LV8 : BqRollLv(v, lo, hi); double roll = all8 ? 1 : BqRng.Next();
                var h = new HaoSlot { J = Js.Num(id), L = lv, R = roll }; lines.Add(h); parts.Add(BatQuai.SuitLine(h) + " (cấp " + lv + ")");
            }
            double grp = pick[0].Id; bool worn = false;
            foreach (var it in pick)
            {
                var ls = new List<HaoSlot>(); var aff = new List<Affix>();
                foreach (var h in lines)
                {
                    ls.Add(new HaoSlot { J = h.J, L = h.L, R = h.R });
                    var r = Jx2Attrs.Get(h.J); if (r != null) aff.AddRange(BatQuai.Live(r, (int)h.L, h.R));
                }
                it.Bs = new BqSuit { S = s.Id, G = grp, L = ls, A = aff };
                if (IsWorn(it)) worn = true;
            }
            BqLog($"Hợp thành {s.Name}" + (addText.Length > 0 ? $" (vật thêm vào {addText}, giá trị {Js.Grp(v)})" : "") + ": " + string.Join("; ", parts) + ". Mặc đủ bốn món thì thuộc tính bộ có tác dụng.");
            if (worn) Refresh(); Rev++; return true;
        }

        /* ---------- Tách bộ ---------- */
        /// <summary>Các món cùng nhóm bộ với it đang mặc rồi trong hành trang</summary>
        public List<Item> BqSuitGroup(Item it)
        {
            var r = new List<Item>(); if (it?.Bs == null) return r;
            foreach (var s in BatQuai.PART_SLOT) { var w = C.Equip[s]; if (w?.Bs != null && w.Bs.G == it.Bs.G) r.Add(w); }
            foreach (var b in C.Bag) if (b.Bs != null && b.Bs.G == it.Bs.G) r.Add(b);
            return r;
        }
        /// <summary>Vì sao chưa tách được bộ của món it với vật thêm vào add; null là được: đứng gần Công Dã, món thuộc một bộ, đang mặc hay trong hành trang, vật thêm vào hợp lệ</summary>
        public string BqDeposeWhy(Item it, JsMap<double> add = null)
        {
            var w = BqCdWhy(); if (w != null) return w;
            w = BqOwnWhy(it); if (w != null) return w;
            if (it.Bs == null) return "Món này chưa hợp vào bộ Bát Quái nào.";
            w = BqAddWhy(add); if (w != null) return w;
            return BatQuai.ScatterP(BatQuai.Value(add)) == null ? "Giá trị vật thêm vào vượt bảng." : null;
        }
        /// <summary>
        /// Tách bộ (BaguaDepose): trừ vật thêm vào, gieo số món mất theo ba_gua_suit_scatter (mất 1, 2, 3 món theo phần trăm của dòng giá trị, phần còn
        /// lại không mất), chọn ngẫu nhiên món mất trong nhóm; món còn lại trở về món Bát Quái đã kích hoạt [Đ]. Không thu tiền (BaGuaDeposeRate = 100
        /// chưa rõ nhân với gì) [Đ]
        /// </summary>
        public bool BqDepose(Item it, JsMap<double> add = null)
        {
            var why = BqDeposeWhy(it, add); if (why != null) { Log(why, "bad"); return false; }
            var grp = BqSuitGroup(it); var s = BatQuai.Suit(it.Bs.S); double v = BatQuai.Value(add); var p = BatQuai.ScatterP(v);
            string addText = BqAddText(add); BqTakeAdd(add);
            double x = BqRng.Next() * 100; int lose = x < p[0] ? 1 : x < p[0] + p[1] ? 2 : x < p[0] + p[1] + p[2] ? 3 : 0;
            lose = Math.Min(lose, grp.Count);
            var lost = new List<string>(); bool worn = false;
            for (int i = 0; i < lose; i++)
            {
                int k = (int)BqRng.Int(0, grp.Count - 1); var d = grp[k]; grp.RemoveAt(k); lost.Add(Items.ItemName(d));
                if (BqDestroy(d)) worn = true;
            }
            foreach (var r in grp) { r.Bs = null; if (IsWorn(r)) worn = true; }
            BqLog($"Tách {s?.Name ?? "bộ Bát Quái"}" + (addText.Length > 0 ? $" (vật thêm vào {addText}, giá trị {Js.Grp(v)})" : "") + ": "
                + (lost.Count > 0 ? "mất " + string.Join(", ", lost) + "." : "không mất trang bị nào.") + (grp.Count > 0 ? " Các món còn lại trở về trang bị Bát Quái đã kích hoạt." : ""));
            if (worn) { Refresh(); Player.Look = Chars.LookOf(C); }
            Rev++; return true;
        }
        /// <summary>Hủy món it (đang mặc hay trong hành trang); trả true khi món đang mặc</summary>
        bool BqDestroy(Item it)
        {
            foreach (var s in BatQuai.PART_SLOT) if (C.Equip[s] == it) { C.Equip.Delete(s); return true; }
            C.Bag.Remove(it); return false;
        }

        /* ---------- Nguyệt Hoa ở Tụ Linh Đỉnh ---------- */
        /// <summary>Vì sao chưa đổi được Nguyệt Hoa; null là được: có đỉnh, đủ 5 lượt Linh thạch (Khảm) cấp 5 mỗi viên, hành trang còn chỗ khi chưa có Nguyệt Hoa</summary>
        public string BqMoonWhy(double n = 1)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (BqLuot(BatQuai.NGUYET_HOA_LV) < BatQuai.NGUYET_HOA_NEED * n) return $"Cần {Js.Grp(BatQuai.NGUYET_HOA_NEED * n)} lượt Linh thạch (Khảm) cấp {BatQuai.NGUYET_HOA_LV}, đang có {Js.Grp(BqLuot(BatQuai.NGUYET_HOA_LV))}.";
            return GoodsAll(BatQuai.NGUYET_HOA) < 1 && Chars.BagFull(C) ? "Hành trang đã đầy." : null;
        }
        /// <summary>Đổi 5 lượt Linh thạch (Khảm) cấp 5 lấy 1 Nguyệt Hoa (jubaoping.lua dòng 625 tới 659)</summary>
        public bool BqMoon(double n = 1)
        {
            var why = BqMoonWhy(n); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[BatQuai.DinhKey(BatQuai.NGUYET_HOA_LV)] = BqLuot(BatQuai.NGUYET_HOA_LV) - BatQuai.NGUYET_HOA_NEED * n;
            var k = Shops.MatKey(BatQuai.NGUYET_HOA, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            BqLog($"Bạn nhận được {Js.Grp(n)} Nguyệt Hoa."); Rev++; return true;
        }

        /* ---------- Bát Quái Bảo Điển ---------- */
        /// <summary>Đang có Bát Quái Bảo Điển</summary>
        public bool BqHasBaoDien => GoodsAll(BatQuai.BAO_DIEN) >= 1;
        /// <summary>Vì sao Công Dã chưa tặng Bảo Điển; null là được (bagua_baodian): đứng gần, chưa có quyển nào, hành trang còn chỗ</summary>
        public string BqBaoDienWhy()
        {
            var w = BqCdWhy(); if (w != null) return w;
            if (BqHasBaoDien) return "Chẳng phải ngươi đã có một quyển rồi sao?";
            return Chars.BagFull(C) ? "Hành trang đã đầy, chừa một ô để nhận Bát Quái Bảo Điển." : null;
        }
        /// <summary>Công Dã tặng Bát Quái Bảo Điển (AddItem(2, 1, 2639, 1))</summary>
        public bool BqBaoDienGive()
        {
            var why = BqBaoDienWhy(); if (why != null) { Log(why, "bad"); return false; }
            var k = Shops.MatKey(BatQuai.BAO_DIEN, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            BqLog("Bạn nhận được một Bát Quái Bảo Điển."); Rev++; return true;
        }
    }
}
