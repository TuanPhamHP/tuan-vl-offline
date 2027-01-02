// Linh Thạch Bát Quái vòng 4 (Data/BatQuaiBo.cs, docs/thiet-ke/bat-quai.md mục 10): rút Linh thạch (Khảm) ở Công Dã bằng Thiên, Địa, Nhân Nguyên Thạch
// (dòng 1, 2, 3 của trang bị; Hạ, Trung, Thượng tới cấp 4, 6, 7; tỉ lệ theo giá trị vật thêm vào) và Thiên Cơ Toàn (một viên khỏi món Bát Quái);
// Nguyên Thạch bán ở Chủ tiệm tạp hóa; phối phương (tấm pp_<P>, lượt trong Tụ Linh Đỉnh) và hợp thành Linh thạch (Khảm) (bật như bản Trung Quốc, chủ dự
// án chốt 27/12/2026); đổi Nguyệt Hoa; nguồn lượt (sư môn lần 5 mỗi ngày, chiến trường Nhạn Môn Quan, Túi Bảo Thạch, Vạn Bảo đồ) và Vòng Thái Hư
// từ cây Bồ Đề. RNG riêng của Bát Quái. Auto không gọi các lệnh này; sư môn, chiến trường của auto chỉ cộng lượt bằng RNG riêng.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------- Nguồn lượt, phối phương ---------- */
        /// <summary>Lượt phối phương cấp lv trong Tụ Linh Đỉnh</summary>
        public double BqPfLuot(int lv) => lv >= 1 && lv <= 7 && C.Mats != null ? Math.Max(0, C.Mats[BatQuai.PfDinhKey(lv)]) : 0;
        void BqAddPf(int lv, double n) { var k = BatQuai.PfDinhKey(lv); C.Mats[k] = Math.Max(0, C.Mats[k]) + n; }
        /// <summary>
        /// Cộng n lượt Linh thạch (Khảm) cấp lv vào Tụ Linh Đỉnh từ nguồn src (lspf_AddLingShiInBottle; không cần mang đỉnh như server). Bảo rương Sát Thủ
        /// Đường cho phối phương qua BqStdPf
        /// </summary>
        void BqGiveLuot(int lv, double n, string src) { BqAddLuot(lv, n); Log($"{src}: nhận {Js.Grp(n)} Linh thạch (Khảm) cấp {lv}, đã cho vào Tụ Linh Đỉnh.", "good"); Rev++; }
        /// <summary>Cộng n lượt phối phương cấp lv vào Tụ Linh Đỉnh từ nguồn src (lspf_AddPeiFangInBottle)</summary>
        void BqGivePf(int lv, double n, string src) { BqAddPf(lv, n); Log($"{src}: nhận {Js.Grp(n)} Linh thạch (Khảm) phối phương cấp {lv}, đã cho vào Tụ Linh Đỉnh.", "good"); Rev++; }
        /// <summary>Trả việc sư môn (TurnInSectTask gọi sau khi đếm): lần thứ 5 trong ngày được 1 phối phương, cấp theo cấp nhân vật (factiontasklink_temp.lua)</summary>
        void BqSectPf()
        {
            if (Sumon.Today != BatQuai.SECT_PF_AT) return;
            var (lo, hi) = BatQuai.SectPfSpan(C.Lvl); if (lo > 0) BqGivePf((int)BqRng.Int(lo, hi), 1, "Sư môn");
        }
        /// <summary>
        /// Mở bảo rương Sát Thủ Đường (StdOpen gọi; killer_hall_head.lua KH_LingShiPF_Award): rương loại type, opened rương đã mở trong đợt trước
        /// rương này; được thì 1 phối phương vào Tụ Linh Đỉnh, cấp theo cấp nhân vật. Gieo bằng RNG riêng của Bát Quái, chuỗi của Sát Thủ Đường không đổi
        /// </summary>
        void BqStdPf(int type, double opened)
        {
            if (BqRng.Int(1, 100) > BatQuai.StdPfP(type, opened)) return;
            var (lo, hi) = BatQuai.StdPfSpan(C.Lvl); BqGivePf((int)BqRng.Int(lo, hi), 1, "Sát Thủ Đường");
        }
        /// <summary>Hết trận chiến trường Nhạn Môn Quan (EndBattle gọi): 1 Linh thạch (Khảm) vào Tụ Linh Đỉnh, cấp theo cấp nhân vật, trên cấp 100 không có (sign_up_primary_npc.lua)</summary>
        void BqBattleLuot()
        {
            var (lo, hi) = BatQuai.BattleSpan(C.Lvl); if (lo > 0) BqGiveLuot((int)BqRng.Int(lo, hi), 1, "Chiến trường Nhạn Môn Quan");
        }
        /// <summary>Thu cây Bồ Đề (Harvest gọi): Vòng Thái Hư theo bảng cây Thái Hư Bát Nhã của server (BatQuai.TREE_*); trả tên Vòng nhận được hay null</summary>
        string BqTreeVong(PlantDef d)
        {
            var got = new List<int>();
            if (d.Id == "bo_de_binh_dan") { if (BqRng.Chance(BatQuai.TREE_SMALL_A) && BqRng.Chance(BatQuai.TREE_SMALL_LI)) got.Add(BatQuai.LI); }
            else if (d.Id == "bo_de_vang") { if (BqRng.Chance(BatQuai.TREE_BIG_LI)) got.Add(BatQuai.LI); if (BqRng.Chance(BatQuai.TREE_BIG_ZHEN)) got.Add(BatQuai.ZHEN); }
            if (got.Count == 0) return null;
            var names = new List<string>();
            foreach (var g in got) { var k = Shops.MatKey(BatQuai.VONG[g], false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1; names.Add(ItemLooks.Goods(BatQuai.VONG[g]).Name); }
            return string.Join(", ", names);
        }
        /// <summary>Dùng Túi Bảo Thạch (lingshibaoguo.lua: 1 Linh thạch (Khảm) cấp 1 tới 7 vào Tụ Linh Đỉnh) hay Vạn Bảo đồ (peifangsuiji.lua: 1 phối phương cấp 4 tới 7)</summary>
        bool BqUseBag(string id)
        {
            if (GoodsAll(id) < 1) return false;
            if (id == BatQuai.TUI_BAO_THACH)
            {
                TakeGoods(id, 1); int x = (int)BqRng.Int(1, 1000), lv = 1; while (lv <= BatQuai.TBT_CUT.Length && x > BatQuai.TBT_CUT[lv - 1]) lv++;
                BqAddLuot(lv, 1); BqLog($"Chúc mừng bạn nhận được 1 Linh thạch (Khảm) cấp {lv}, đã nhập vào Tụ Linh Đỉnh."); Rev++; return true;
            }
            if (id == BatQuai.VAN_BAO_DO)
            {
                TakeGoods(id, 1); int x = (int)BqRng.Int(1, 100), lv = 4; while (lv - 4 < BatQuai.VBD_CUT.Length && x > BatQuai.VBD_CUT[lv - 4]) lv++;
                BqAddPf(lv, 1); BqLog($"Chúc mừng bạn nhận được 1 Linh thạch (Khảm) phối phương cấp {lv}, đã nhập vào Tụ Linh Đỉnh."); Rev++; return true;
            }
            return false;
        }

        /* ---------- Tụ Linh Đỉnh: phối phương, Nguyệt Hoa ---------- */
        /// <summary>Vì sao chưa lấy được n tấm phối phương cấp lv; null là được</summary>
        public string BqPfTakeWhy(int lv, double n)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (lv < 1 || lv > 7 || n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (BatQuai.PfOfLevel(lv).Count == 0) return $"Không có Linh thạch (Khảm) phối phương cấp {lv}.";
            return BqPfLuot(lv) < n ? $"Tụ Linh Đỉnh chỉ còn {Js.Grp(BqPfLuot(lv))} lượt phối phương cấp {lv}." : null;
        }
        /// <summary>Lấy n tấm phối phương cấp lv (confirm_give_peifang): mỗi tấm chọn đều trong các tấm tạo ra viên cấp lv (lspf_GetRandomPeiFang)</summary>
        public bool BqPfTake(int lv, double n)
        {
            var why = BqPfTakeWhy(lv, n); if (why != null) { Log(why, "bad"); return false; }
            var pool = BatQuai.PfOfLevel(lv); var names = new List<string>();
            for (int i = 0; i < n; i++)
            {
                var f = BatQuai.PF[pool[(int)BqRng.Int(0, pool.Count - 1)]]; var k = Shops.MatKey(BatQuai.PfKey(f.P), false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
                if (names.Count < 3) names.Add(BatQuai.PfMakeText(f));
            }
            C.Mats[BatQuai.PfDinhKey(lv)] = BqPfLuot(lv) - n;
            BqLog($"Lấy ra {Js.Grp(n)} Linh thạch (Khảm) phối phương cấp {lv}: {string.Join("; ", names)}" + (n > names.Count ? $" và {Js.Grp(n - names.Count)} tấm khác." : ".")); Rev++; return true;
        }
        /// <summary>Vì sao chưa nâng được n lượt phối phương lên cấp lv + 1; null là được (cấp 1 tới 5, PF_UP_NEED)</summary>
        public string BqPfUpWhy(int lv, double n)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (lv < 1 || lv >= BatQuai.PF_UP_NEED.Length || n < 1 || n != Math.Floor(n)) return "Chỉ nâng được lượt phối phương cấp 1 tới 5.";
            double need = BatQuai.PF_UP_NEED[lv] * n;
            return BqPfLuot(lv) < need ? $"Bạn không đủ số lần ngẫu nhiên để đổi: cần {Js.Grp(need)} lượt phối phương cấp {lv}, đang có {Js.Grp(BqPfLuot(lv))}." : null;
        }
        /// <summary>Nâng lượt phối phương (give_lspf_change_high)</summary>
        public bool BqPfUp(int lv, double n)
        {
            var why = BqPfUpWhy(lv, n); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[BatQuai.PfDinhKey(lv)] = BqPfLuot(lv) - BatQuai.PF_UP_NEED[lv] * n; BqAddPf(lv + 1, n);
            BqLog($"Bạn nhận được {Js.Grp(n)} lượt Linh thạch (Khảm) phối phương cấp {lv + 1}."); Rev++; return true;
        }
        /// <summary>Vì sao chưa đổi chỉ định được phối phương dòng k của PF_PICK ở cấp lv; null là được</summary>
        public string BqPfPickWhy(int k, int lv)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (lv < 1 || lv > BatQuai.PF_PICK_MAX) return $"Chỉ đổi chỉ định được phối phương cấp 1 tới {BatQuai.PF_PICK_MAX}.";
            double cost = BatQuai.PfPickCost(k, lv); if (!(cost > 0)) return "Không đổi được phối phương này.";
            return BqPfLuot(lv) < cost ? $"Bạn không đủ số lần ngẫu nhiên để đổi thành phối phương: cần {Js.Grp(cost)} lượt cấp {lv}, đang có {Js.Grp(BqPfLuot(lv))}." : null;
        }
        /// <summary>Đổi chỉ định phối phương (give_lspf_zhiding): trừ cấp × tỉ trọng lượt cùng cấp, được tấm đầu tiên của bảng tạo ra đúng viên đó</summary>
        public bool BqPfPick(int k, int lv)
        {
            var why = BqPfPickWhy(k, lv); if (why != null) { Log(why, "bad"); return false; }
            double cost = BatQuai.PfPickCost(k, lv); var f = BatQuai.PF[BatQuai.PfFor(BatQuai.PF_PICK[k, 0], BatQuai.PF_PICK[k, 1], lv)];
            C.Mats[BatQuai.PfDinhKey(lv)] = BqPfLuot(lv) - cost; var key = Shops.MatKey(BatQuai.PfKey(f.P), false); C.Mats[key] = Math.Max(0, C.Mats[key]) + 1;
            BqLog($"Bạn nhận được Linh thạch (Khảm) phối phương cấp {lv}: {BatQuai.PfMakeText(f)}, tốn {Js.Grp(cost)} lượt."); Rev++; return true;
        }
        /* ---------- Hợp thành Linh thạch (Khảm) (ComposeLingShi, lingshipeifang.txt) ---------- */
        /// <summary>
        /// Chọn viên trong hành trang cho công thức PF[k]: viên cần thuộc tính cụ thể chọn trước, rồi viên thuộc tính bất kỳ; cấp phải đúng, ô 0..3 phải
        /// đúng, ô −1 và 4 là vị trí bất kỳ [Đ]; theo thứ tự BagOwned. Trả (khóa viên, số viên) hay null khi không đủ
        /// </summary>
        public List<(string Key, double N)> BqPfStones(int k)
        {
            if (k < 0 || k >= BatQuai.PF.Length) return null;
            var f = BatQuai.PF[k]; var owned = BatQuai.BagOwned(C.Mats); var left = new Dictionary<string, double>(); foreach (var key in owned) left[key] = GoodsAll(key);
            var res = new List<(string, double)>();
            for (int pass = 0; pass < 2; pass++)
                for (int i = 0; i < f.NeedN; i++)
                {
                    if ((f.NAttr(i) >= 0) != (pass == 0)) continue;
                    double n = f.NCount(i);
                    foreach (var key in owned)
                    {
                        if (n <= 0) break;
                        var s = BatQuai.StoneOf(key); if (s.Lv != f.NLv(i) || (f.NAttr(i) >= 0 && s.Id != f.NAttr(i)) || (f.NPos(i) >= 0 && f.NPos(i) <= 3 && s.Part != f.NPos(i))) continue;
                        double t = Math.Min(n, left[key]); if (t <= 0) continue;
                        left[key] -= t; n -= t; res.Add((key, t));
                    }
                    if (n > 0) return null;
                }
            return res;
        }
        /// <summary>Vì sao chưa hợp thành được theo công thức PF[k]; null là được: đứng gần Công Dã, có tấm phối phương (công thức không cần tấm thì thôi), đủ viên, viên tạo ra có trong bảng</summary>
        public string BqMakeWhy(int k)
        {
            var w = BqCdWhy(); if (w != null) return w;
            if (k < 0 || k >= BatQuai.PF.Length) return "Không có công thức này.";
            var f = BatQuai.PF[k];
            if (f.P > 0 && GoodsAll(BatQuai.PfKey(f.P)) < 1) return "Cần tấm phối phương của công thức này.";
            if (f.Attr >= 0 && f.Pos >= 0 && BatQuai.Row(f.Attr, f.Pos)?.Has(f.Lv) != true) return "Viên tạo ra không có trong bảng Linh thạch (Khảm).";
            return BqPfStones(k) == null ? "Chưa đủ Linh thạch (Khảm) theo công thức: " + BatQuai.PfText(f) + "." : null;
        }
        /// <summary>
        /// Hợp thành (ComposeLingShi, engine 0x9f479a): trừ tấm phối phương và các viên, được viên tạo ra (linh khí gieo trong khoảng của cấp). Công
        /// thức thuộc tính bất kỳ (lingshipeifang.txt dòng 42 tới 48) ra một viên ngẫu nhiên cùng cấp như Tụ Linh Đỉnh; đường "tùy ý kết hợp" có gieo
        /// may rủi của engine (0x9f4cb4) chưa làm, công thức không tấm chỉ thành khi khớp đúng [Đ]
        /// </summary>
        public bool BqMake(int k)
        {
            var why = BqMakeWhy(k); if (why != null) { Log(why, "bad"); return false; }
            var f = BatQuai.PF[k]; var pick = BqPfStones(k);
            if (f.P > 0) TakeGoods(BatQuai.PfKey(f.P), 1);
            foreach (var (key, n) in pick) TakeGoods(key, n);
            var row = f.Attr >= 0 && f.Pos >= 0 ? BatQuai.Row(f.Attr, f.Pos) : BqRandomRow(f.Lv);
            if (row == null) { BqLog("Hợp thành Linh thạch (Khảm) thất bại."); Rev++; return true; }
            double lk = BqRollLk(row, f.Lv); BqGiveStone(row, f.Lv, lk);
            BqLog($"Hợp thành Linh Thạch hoàn tất: {BqStoneName(row, f.Lv, lk)}, cấp {f.Lv}."); Rev++; return true;
        }

        /* ---------- Nguyên Thạch ở Chủ tiệm tạp hóa ---------- */
        /// <summary>Giá một Nguyên Thạch id ở tiệm tạp hóa (Đồng); 0 khi không bán</summary>
        public static double BqNtPrice(string id) => BatQuai.IsNguyenThach(id) ? TrangBiBo.Money(BatQuai.NT_VANG[BatQuai.RawIdx(id) % 3]) : 0;
        /// <summary>Vì sao chưa mua được n Nguyên Thạch id ở tiệm tạp hóa npcId; null là được (cửa hàng 35 của server)</summary>
        public string BqNtBuyWhy(string npcId, string id, double n)
        {
            if (World.Npc(npcId)?.Role != "merchant") return "Chỉ Chủ tiệm tạp hóa bán Nguyên Thạch.";
            if (!NearNpc(npcId)) return "Phải đứng gần " + World.Npc(npcId).Name + ".";
            if (!BatQuai.IsNguyenThach(id)) return "Tiệm không bán món này.";
            if (n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (C.Money < BqNtPrice(id) * n) return "Không đủ tiền.";
            return GoodsAll(id) < 1 && Chars.BagFull(C) ? "Hành trang đã đầy." : null;
        }
        public bool BqNtBuy(string npcId, string id, double n)
        {
            var why = BqNtBuyWhy(npcId, id, n); if (why != null) { Log(why, "bad"); return false; }
            C.Money -= BqNtPrice(id) * n; var k = Shops.MatKey(id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            BqLog($"Mua {Js.Grp(n)} {ItemLooks.Goods(id).Name}."); Rev++; return true;
        }

        /* ---------- Rút bằng Nguyên Thạch (TransformAttr) ---------- */
        /// <summary>
        /// Dòng k (1..3) của món it có rút được không: dòng lingshiattr ở ô của món, cấp dòng, linh khí cũ (hào của trang bị linh khí; null ở đồ thường).
        /// Đồ thường lấy dòng JX2 thứ k theo thứ tự trên món; trang bị linh khí lấy hào thứ k. Row null là không rút được
        /// </summary>
        public static (HtRow Row, int Lv, double? Lk) BqLineOf(Item it, int k)
        {
            int part = BatQuai.PartOf(it?.Slot); if (part < 0 || k < 1 || k > 3) return (null, 0, null);
            if (BatQuai.Is(it))
            {
                if (BatQuai.HaoN(it) < k || !int.TryParse(it.Hao[k - 1].J, out var hid)) return (null, 0, null);
                var h = it.Hao[k - 1]; var hr = BatQuai.Row(hid, part); return hr != null && hr.Has((int)h.L) ? (hr, (int)h.L, h.Lk) : (null, 0, null);
            }
            int n = 0;
            if (it.Affix != null)
                foreach (var a in it.Affix)
                {
                    if (a.J == null || a.I != null) continue; n++; if (n != k) continue;
                    if (!int.TryParse(a.J, out var id)) return (null, 0, null);
                    var r = BatQuai.Row(id, part); int lv = (int)(a.L ?? 0);
                    return r != null && r.Has(lv) && lv >= r.MinLv ? (r, lv, null) : (null, 0, null);
                }
            return (null, 0, null);
        }
        /// <summary>Món it không rút được Linh thạch (Khảm) (đồ bộ, đồ hoàng kim, Kim Xà và món dưỡng thành khác, Văn Sức, ngoại trang, Thương Hải Châu, món đã hợp bộ); lý do hay null</summary>
        public static string BqRutNo(Item it)
        {
            if (it == null) return "Chưa chọn trang bị.";
            if (KimXa.IsDt(it) || VanSuc.Is(it) || ThoiTrang.Is(it) || ThuongHai.Is(it)) return "Trang bị này không rút được Linh thạch (Khảm).";
            if (BatQuai.InSuit(it)) return "Món đã hợp bộ Bát Quái, tách bộ trước.";
            if (BatQuai.IsBq(it)) return "Trang bị Bát Quái thì không thể, chỉ dùng Thiên Cơ Toàn.";
            if (it.T != null && Jx2Attrs.SuitOf(Jx2Items.Get(it.T)) != null) return "Đồ bộ không rút được Linh thạch (Khảm).";
            return BatQuai.PartOf(it.Slot) < 0 ? "Chỉ rút được ở đầu, y phục, vũ khí, hạ y." : null;
        }
        /// <summary>
        /// Vì sao chưa rút được: món it trong hành trang, stones[0..2] là Nguyên Thạch đặt ở dòng 1, 2, 3 (null là bỏ trống, ít nhất một viên), mỗi
        /// viên đúng nhóm dòng (Thiên dòng 1, Địa dòng 2, Nhân dòng 3), dòng có trong bảng Linh thạch (Khảm) ở ô của món, cấp dòng không quá cấp tối đa của
        /// viên; đủ viên, vật thêm vào hợp lệ, đủ tiền phí
        /// </summary>
        public string BqRutWhy(Item it, string[] stones, JsMap<double> add = null)
        {
            var w = BqCdWhy(); if (w != null) return w;
            if (it == null || !C.Bag.Contains(it)) return "Đặt trang bị trong hành trang (cởi ra trước).";
            w = BqRutNo(it); if (w != null) return w;
            if (stones == null || stones.Length != 3) return "Chưa đặt Nguyên Thạch.";
            int put = 0; double fee = 0; var need = new Dictionary<string, double>();
            for (int k = 1; k <= 3; k++)
            {
                var s = stones[k - 1]; if (s == null) continue; put++;
                if (BatQuai.RawLine(s) != k) return $"Dòng {k} cần {(k == 1 ? "Thiên" : k == 2 ? "Địa" : "Nhân")} Nguyên Thạch.";
                var (row, lv, _) = BqLineOf(it, k);
                if (row == null) return $"Dòng {k} của trang bị không rút được Linh thạch (Khảm).";
                if (lv > BatQuai.RawMax(s)) return $"{ItemLooks.Goods(s).Name} chỉ rút được tới cấp {BatQuai.RawMax(s)}, dòng {k} cấp {lv}.";
                need[s] = (need.TryGetValue(s, out var x) ? x : 0) + 1; fee += BatQuai.RawFee(s);
            }
            if (put == 0) return "Chưa đặt Nguyên Thạch.";
            foreach (var kv in need) if (GoodsAll(kv.Key) < kv.Value) return $"Không đủ {ItemLooks.Goods(kv.Key).Name}.";
            w = BqAddWhy(add); if (w != null) return w;
            return C.Money < fee ? $"Cần {Economy.Money(fee)} phí rút." : null;
        }
        /// <summary>Linh khí của viên rút ra: gieo trong khoảng của cấp; old khác null thì giữ Âm, Dương của linh khí cũ (get_lingqi_jiou của liutiejiangdizi.lua)</summary>
        double BqRollLkKeep(HtRow row, int lv, double? old)
        {
            double lk = BqRollLk(row, lv); if (old == null || BatQuai.Yang(lk) == BatQuai.Yang(old.Value)) return lk;
            double lo = row.LkMin[lv - 1], hi = row.LkMax[lv - 1];
            if (lk + 1 <= hi) return lk + 1; if (lk - 1 >= lo) return lk - 1; return lk;
        }
        /// <summary>
        /// Rút (TransformAttr): thu phí (cột Price của RAW nhân AttrTransformRate) [Đ], trừ vật thêm vào và các Nguyên Thạch; mỗi viên thành công theo
        /// tỉ lệ của ba_gua_suit_take_out_rate thì thành Linh thạch (Khảm) mang dòng đó (đúng ô của món, cấp của dòng, linh khí gieo lại; hào của trang bị linh
        /// khí giữ Âm, Dương), trượt thì mất viên. Rút được dù một dòng thì món gốc mất; trượt cả thì món còn nguyên [Đ]
        /// </summary>
        public bool BqRut(Item it, string[] stones, JsMap<double> add = null)
        {
            var why = BqRutWhy(it, stones, add); if (why != null) { Log(why, "bad"); return false; }
            double v = BatQuai.Value(add), rate = BatQuai.TakeOutRate(v), fee = 0; string name = Items.ItemName(it);
            for (int k = 1; k <= 3; k++) if (stones[k - 1] != null) fee += BatQuai.RawFee(stones[k - 1]);
            C.Money -= fee; BqTakeAdd(add);
            var got = new List<string>(); int fail = 0;
            for (int k = 1; k <= 3; k++)
            {
                var s = stones[k - 1]; if (s == null) continue;
                TakeGoods(s, 1); var (row, lv, old) = BqLineOf(it, k);
                if (BqRng.Next() * 100 < rate) { double lk = BqRollLkKeep(row, lv, old); BqGiveStone(row, lv, lk); got.Add(BqStoneName(row, lv, lk) + $" cấp {lv}"); }
                else fail++;
            }
            if (got.Count > 0) C.Bag.Remove(it);
            BqLog(got.Count > 0 ? $"Rút từ {name} được: {string.Join("; ", got)}." + (fail > 0 ? $" {fail} viên Nguyên Thạch rút trượt." : "") + $" {name} đã mất."
                : $"Rút Linh thạch (Khảm) từ {name} thất bại, Nguyên Thạch đã mất, trang bị còn nguyên.");
            Rev++; return true;
        }

        /* ---------- Thiên Cơ Toàn ---------- */
        /// <summary>
        /// Vì sao chưa rút được hào k (1..3) khỏi món Bát Quái it bằng Thiên Cơ Toàn; keep là thêm Thiên Cơ đồ để giữ món; null là được: đứng gần Công Dã,
        /// món Bát Quái trong hành trang, chưa hợp bộ, có Thiên Cơ Toàn (và Thiên Cơ đồ khi keep), vật thêm vào hợp lệ, đủ phí
        /// </summary>
        public string BqDrillWhy(Item it, int k, bool keep, JsMap<double> add = null)
        {
            var w = BqCdWhy(); if (w != null) return w;
            if (it == null || !C.Bag.Contains(it)) return "Đặt trang bị trong hành trang (cởi ra trước).";
            if (!BatQuai.IsBq(it)) return "Thiên Cơ Toàn chỉ lấy Linh thạch (Khảm) trên trang bị Bát Quái.";
            if (BatQuai.InSuit(it)) return "Món đã hợp bộ Bát Quái, tách bộ trước.";
            if (k < 1 || k > BatQuai.HaoN(it)) return "Chọn hào cần lấy.";
            if (BqLineOf(it, k).Row == null) return "Hào này không lấy ra được: Thiên Cơ Toàn chỉ lấy viên cấp 1 tới 7 ở ba hào đầu.";
            if (GoodsAll(BatQuai.THIEN_CO_TOAN) < 1) return "Cần Thiên Cơ Toàn (Ngự Các).";
            if (keep && GoodsAll(BatQuai.THIEN_CO_DO) < 1) return "Cần Thiên Cơ đồ để giữ lại trang bị.";
            w = BqAddWhy(add); if (w != null) return w;
            return C.Money < BatQuai.RawFee(BatQuai.THIEN_CO_TOAN) ? $"Cần {Economy.Money(BatQuai.RawFee(BatQuai.THIEN_CO_TOAN))} phí rút." : null;
        }
        /// <summary>
        /// Rút bằng Thiên Cơ Toàn (gongyeshijia.lua how_chouqu): thu phí, trừ Thiên Cơ Toàn (Thiên Cơ đồ khi keep) và vật thêm vào; thành công theo tỉ lệ
        /// rút [Đ] thì được viên của hào k, linh khí có thể đổi nhưng giữ Âm, Dương; món mất, có Thiên Cơ đồ thì món trở về chưa khảm (bỏ cả ba hào,
        /// chưa kích hoạt). Trượt thì món còn nguyên [Đ]
        /// </summary>
        public bool BqDrill(Item it, int k, bool keep, JsMap<double> add = null)
        {
            var why = BqDrillWhy(it, k, keep, add); if (why != null) { Log(why, "bad"); return false; }
            double v = BatQuai.Value(add), rate = BatQuai.TakeOutRate(v); string name = Items.ItemName(it);
            C.Money -= BatQuai.RawFee(BatQuai.THIEN_CO_TOAN); BqTakeAdd(add); TakeGoods(BatQuai.THIEN_CO_TOAN, 1); if (keep) TakeGoods(BatQuai.THIEN_CO_DO, 1);
            if (!(BqRng.Next() * 100 < rate)) { BqLog($"Lấy Linh thạch (Khảm) khỏi {name} thất bại, trang bị còn nguyên."); Rev++; return true; }
            var (row, lv, old) = BqLineOf(it, k); double lk = BqRollLkKeep(row, lv, old); BqGiveStone(row, lv, lk);
            // Đồ [Vô] về chưa khảm vẫn giữ phẩm Thần binh
            if (keep) { it.Hao = null; it.Kh = null; it.Affix = new List<Affix>(); it.Q = BatQuai.IsVo(it) ? Items.Q_NAME.Length - 1 : 0; }
            else C.Bag.Remove(it);
            BqLog($"Lấy được {BqStoneName(row, lv, lk)} cấp {lv} khỏi {name}. " + (keep ? "Nhờ Thiên Cơ đồ, trang bị trở về chưa khảm." : "Trang bị đã mất.")); Rev++; return true;
        }

        /* ---------- Tháo Linh thạch (Khảm) không mất (chủ dự án chốt 03/01/2027; server tắt menu tháo ở Học trò Thợ rèn Lưu) [Đ] ---------- */
        /// <summary>
        /// Vì sao chưa tháo được hào k (1 tới số hào) khỏi món it; null là được: đứng gần Công Dã, món linh khí đang mặc hay trong hành trang, không
        /// thuộc bộ của bảng ba_gua_suit (bộ [Vô] tháo được), hành trang còn chỗ khi chưa có viên cùng loại. Mọi hào, mọi cấp (cả viên cấp 8)
        /// </summary>
        public string BqUnsetWhy(Item it, int k)
        {
            var w = BqCdWhy(); if (w != null) return w;
            w = BqOwnWhy(it); if (w != null) return w;
            if (!BatQuai.Is(it) || k < 1 || k > BatQuai.HaoN(it)) return "Chọn viên Linh thạch (Khảm) cần tháo.";
            if (BatQuai.InSuitLock(it)) return "Món đã hợp bộ Bát Quái, tách bộ trước.";
            var key = BqUnsetKey(it, k); if (key == null || BatQuai.StoneOf(key) == null) return "Viên này không tháo được.";
            if (GoodsAll(key) < 1 && Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Khóa món hàng của viên ở hào k: đúng mã dòng, vị trí, cấp, linh khí lúc khảm</summary>
        static string BqUnsetKey(Item it, int k)
        {
            var h = it.Hao[k - 1]; return int.TryParse(h.J, out var id) ? BatQuai.StoneKey(id, (int)h.P, (int)h.L, h.Lk) : null;
        }
        /// <summary>
        /// Tháo hào k khỏi món it: miễn phí, không thất bại, món còn nguyên; viên về hành trang đúng mã dòng, vị trí, cấp, linh khí, bản khóa (để tháo
        /// không thành cách gỡ khóa giao dịch). Bỏ hào và các dòng của viên đó khỏi món, phẩm chất theo số hào còn lại (đồ [Vô] giữ Thần binh). Trạng
        /// thái kích hoạt giữ nguyên, khảm lại đủ quẻ là có tác dụng lại; bộ [Vô] giữ tên và ba dòng
        /// </summary>
        public bool BqUnset(Item it, int k)
        {
            var why = BqUnsetWhy(it, k); if (why != null) { Log(why, "bad"); return false; }
            var h = it.Hao[k - 1]; var key = BqUnsetKey(it, k); var s = BatQuai.StoneOf(key); string name = Items.ItemName(it);
            var mk = Shops.MatKey(key, true); C.Mats[mk] = Math.Max(0, C.Mats[mk]) + 1;
            it.Hao.RemoveAt(k - 1); if (it.Hao.Count == 0) it.Hao = null;
            it.Affix?.RemoveAll(a => a.J == h.J && (a.L ?? 0) == h.L);
            it.Q = BatQuai.IsVo(it) ? Items.Q_NAME.Length - 1 : BatQuai.HaoN(it);
            BqLog($"Đã tháo {BqStoneName(s.Row, s.Lv, s.Lk)} cấp {s.Lv} khỏi {name}, viên đã cất vào hành trang (khóa).");
            BqChanged(it); return true;
        }
    }
}
