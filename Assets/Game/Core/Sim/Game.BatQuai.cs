// Linh Thạch Bát Quái vòng 1, 2 (Data/BatQuai.cs, docs/thiet-ke/bat-quai.md): Tụ Linh Đỉnh (lấy Linh thạch (Khảm) ngẫu nhiên, đổi chỉ định, nâng lượt;
// Công Dã tặng đỉnh; bỏ Linh thạch (Khảm) không khóa ngược vào đỉnh do game thêm), nguồn lượt (Linh Thạch Nguyên Thạch, Linh Thạch bao cấp 7), khảm
// Linh thạch (Khảm) vào trang bị linh khí ở mọi nơi như chuột phải của JX2, kích hoạt món Bát Quái đang mặc ở Thần Du Chân Nhân từ cấp 70. Hiệu ứng viên lưu ở Item.Affix, hào ở Item.Hao, cờ kích hoạt ở
// Item.Kh (không tăng SAVE_V). RNG riêng. Auto không gọi các lệnh này.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng bqRng;
        /// <summary>RNG riêng của Bát Quái (viên lấy từ Tụ Linh Đỉnh, linh khí của viên, lần lăn trị số lúc khảm)</summary>
        Rng BqRng => bqRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2545f491);
        /// <summary>Câu kết quả của lệnh Bát Quái gần nhất (đúng câu ghi nhật ký; hội thoại, thẻ món hiện ở dòng báo)</summary>
        public string BqLastText { get; private set; }
        void BqLog(string t) { BqLastText = t; Log(t, "good"); }
        string BqOwnWhy(Item it) => it == null || (!IsWorn(it) && !C.Bag.Contains(it)) ? "Món phải đang mặc hay nằm trong hành trang." : null;
        void BqChanged(Item it) { if (IsWorn(it)) Refresh(); Rev++; }

        /* ---------- Tụ Linh Đỉnh ---------- */
        /// <summary>Đang có Tụ Linh Đỉnh trong hành trang</summary>
        public bool BqHasDinh => GoodsAll(BatQuai.DINH) >= 1;
        /// <summary>Số lượt Linh thạch (Khảm) cấp lv trong Tụ Linh Đỉnh</summary>
        public double BqLuot(int lv) => lv >= 1 && lv <= 7 && C.Mats != null ? Math.Max(0, C.Mats[BatQuai.DinhKey(lv)]) : 0;
        void BqAddLuot(int lv, double n) { var k = BatQuai.DinhKey(lv); C.Mats[k] = Math.Max(0, C.Mats[k]) + n; }
        string BqDinhWhy() => BqHasDinh ? null : "Cần Tụ Linh Đỉnh trong hành trang (Công Dã ở Tương Dương, Dương Châu, Đại Lý tặng).";

        /// <summary>Vì sao Công Dã chưa tặng Tụ Linh Đỉnh; null là tặng được: đứng gần Công Dã, chưa có đỉnh, hành trang còn chỗ</summary>
        public string BqDinhGiveWhy()
        {
            if (!Near(BatQuai.ROLE_CD)) return "Phải đứng gần Công Dã ở Tương Dương, Dương Châu hay Đại Lý.";
            if (BqHasDinh) return "Đã có Tụ Linh Đỉnh trong hành trang.";
            return Chars.BagFull(C) ? "Hành trang đã đầy, chừa một ô để nhận Tụ Linh Đỉnh." : null;
        }
        /// <summary>Công Dã tặng một Tụ Linh Đỉnh khóa (gongyeshijia.lua: AddItem(2, 0, 1022, 1, 1) khi chưa có)</summary>
        public bool BqDinhGive()
        {
            var why = BqDinhGiveWhy(); if (why != null) { Log(why, "bad"); return false; }
            var k = Shops.MatKey(BatQuai.DINH, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            BqLog("Nhận được Tụ Linh Đỉnh."); Rev++; return true;
        }

        /// <summary>Cho viên vào hành trang (món hàng xếp chồng ht_…, không khóa)</summary>
        void BqGiveStone(HtRow row, int lv, double lk) { var k = Shops.MatKey(BatQuai.StoneKey(row.Id, row.Part, lv, lk), false); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1; }
        /// <summary>Linh khí của viên mới: số nguyên đều trong khoảng của dòng ở cấp đó (engine AddLingShi, GetLingShiAttrRange)</summary>
        double BqRollLk(HtRow row, int lv) => BqRng.Int(row.LkMin[lv - 1], row.LkMax[lv - 1]);
        /// <summary>Một viên ngẫu nhiên cấp lv (ls_AddRandomLingShi): mã dòng chọn đều trong các mã có cấp tối thiểu tới lv, ô chọn đều trong các ô của mã</summary>
        HtRow BqRandomRow(int lv)
        {
            var ids = BatQuai.IdsUpTo(lv); if (ids.Count == 0) return null;
            var rows = BatQuai.RowsOf(ids[(int)BqRng.Int(0, ids.Count - 1)], lv); if (rows.Count == 0) return null;
            return rows[(int)BqRng.Int(0, rows.Count - 1)];
        }

        /// <summary>Vì sao chưa lấy được n viên cấp lv từ Tụ Linh Đỉnh; null là được</summary>
        public string BqTakeWhy(int lv, double n)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (lv < 1 || lv > 7 || n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            return BqLuot(lv) < n ? (BqLuot(lv) <= 0 ? $"Hiện tại ngươi không có Linh thạch (Khảm) cấp {lv} để ở chỗ ta." : $"Tụ Linh Đỉnh chỉ còn {Js.Grp(BqLuot(lv))} lượt Linh thạch (Khảm) cấp {lv}.") : null;
        }
        /// <summary>Lấy n viên cấp lv (confirm_give_lingshi): mỗi viên một mã dòng, ô, linh khí ngẫu nhiên; trả câu kết quả hay null</summary>
        public string BqTake(int lv, double n)
        {
            var why = BqTakeWhy(lv, n); if (why != null) { Log(why, "bad"); return null; }
            var names = new List<string>(); double got = 0;
            for (int i = 0; i < n; i++)
            {
                var row = BqRandomRow(lv); if (row == null) break;
                double lk = BqRollLk(row, lv); BqGiveStone(row, lv, lk); got++;
                if (names.Count < 5) names.Add(BqStoneName(row, lv, lk));
            }
            C.Mats[BatQuai.DinhKey(lv)] = BqLuot(lv) - got;
            string text = $"Lấy ra {Js.Grp(got)} Linh thạch (Khảm) cấp {lv}: {string.Join("; ", names)}" + (got > names.Count ? $" và {Js.Grp(got - names.Count)} viên khác." : ".");
            BqLog(text); Rev++; return text;
        }
        /// <summary>Tên ngắn của viên cho nhật ký: Âm, Dương, linh khí, thuộc tính, vị trí</summary>
        static string BqStoneName(HtRow row, int lv, double lk) =>
            $"{(BatQuai.Yang(lk) ? "Dương" : "Âm")} {Js.Num(lk)} {BatQuai.Text(Jx2Attrs.Get(Js.Num(row.Id)), lv, null)} ({BatQuai.PART_NAME[row.Part]})";

        /// <summary>Vì sao chưa đổi được viên chỉ định (mã id, ô part, cấp lv); null là được: có đỉnh, cấp 1..5, dòng đổi được, đủ lượt cùng cấp</summary>
        public string BqPickWhy(int lv, int part, int id)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (lv < 1 || lv > BatQuai.PICK_MAX) return $"Chỉ đổi chỉ định được Linh thạch (Khảm) cấp 1 tới {BatQuai.PICK_MAX}.";
            var row = BatQuai.Row(id, part); double cost = BatQuai.PickCost(row, lv);
            if (!(cost > 0)) return "Không đổi được Linh thạch (Khảm) này.";
            return BqLuot(lv) < cost ? $"Bạn không đủ số lần ngẫu nhiên để đổi lấy loại đá bạn cần: cần {Js.Grp(cost)} lượt cấp {lv}, đang có {Js.Grp(BqLuot(lv))}." : null;
        }
        /// <summary>Đổi chỉ định (give_lingshi_zhiding): trừ cấp × tỉ trọng lượt cùng cấp, được một viên đúng thuộc tính và ô, linh khí ngẫu nhiên</summary>
        public bool BqPick(int lv, int part, int id)
        {
            var why = BqPickWhy(lv, part, id); if (why != null) { Log(why, "bad"); return false; }
            var row = BatQuai.Row(id, part); double cost = BatQuai.PickCost(row, lv), lk = BqRollLk(row, lv);
            C.Mats[BatQuai.DinhKey(lv)] = BqLuot(lv) - cost; BqGiveStone(row, lv, lk);
            BqLog($"Bạn nhận được Linh thạch (Khảm) cấp {lv}: {BqStoneName(row, lv, lk)}, tốn {Js.Grp(cost)} lượt."); Rev++; return true;
        }

        /// <summary>Vì sao chưa nâng được n lượt lên cấp lv + 1; null là được: có đỉnh, cấp 1..4, đủ UP_NEED × n lượt cấp lv</summary>
        public string BqUpWhy(int lv, double n)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (lv < 1 || lv >= BatQuai.UP_NEED.Length || n < 1 || n != Math.Floor(n)) return "Chỉ nâng được lượt cấp 1 tới 4.";
            double need = BatQuai.UP_NEED[lv] * n;
            return BqLuot(lv) < need ? $"Bạn không đủ số lần ngẫu nhiên để đổi: cần {Js.Grp(need)} lượt cấp {lv}, đang có {Js.Grp(BqLuot(lv))}." : null;
        }
        /// <summary>Nâng lượt (give_ls_change_high): UP_NEED[lv] lượt cấp lv ra 1 lượt cấp lv + 1, n lần</summary>
        public bool BqUp(int lv, double n)
        {
            var why = BqUpWhy(lv, n); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[BatQuai.DinhKey(lv)] = BqLuot(lv) - BatQuai.UP_NEED[lv] * n; BqAddLuot(lv + 1, n);
            BqLog($"Bạn nhận được {Js.Grp(n)} lượt Linh thạch (Khảm) cấp {lv + 1}, có thể tách lấy từ Tụ Linh Đỉnh."); Rev++; return true;
        }

        /* ---------- Bỏ Linh thạch (Khảm) ngược vào đỉnh (game thêm, chủ dự án 30/12/2026; jubaoping.lua không có) [Đ] ---------- */
        /// <summary>
        /// Vì sao chưa bỏ được n viên Linh thạch (Khảm) key vào Tụ Linh Đỉnh; null là được: mang đỉnh, là Linh thạch (Khảm), đủ n viên không khóa trong hành trang
        /// (viên đã khảm không tính). Khóa có tiền tố k_, hay chỉ còn viên khóa, thì từ chối vì viên lấy ra từ đỉnh luôn không khóa (BatQuai.PUT_LOCKED)
        /// </summary>
        public string BqPutWhy(string key, double n)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            var s = BatQuai.StoneOf(key); if (s == null) return "Không phải Linh thạch (Khảm).";
            if (s.Lv >= BatQuai.LV8) return "Tụ Linh Đỉnh chỉ giữ lượt Linh thạch (Khảm) cấp 1 tới 7, viên cấp 8 không bỏ vào được.";
            if (n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (key.StartsWith(Shops.LOCK, StringComparison.Ordinal)) return BatQuai.PUT_LOCKED;
            double free = Math.Max(0, GoodsHave(key, false));
            if (free < 1) return GoodsHave(key, true) >= 1 ? BatQuai.PUT_LOCKED : "Không có viên Linh thạch (Khảm) này trong hành trang.";
            return free < n ? $"Chỉ có {Js.Grp(free)} viên không khóa." : null;
        }
        /// <summary>Bỏ n viên Linh thạch (Khảm) key (không khóa) vào đỉnh: viên mất, cộng n lượt Linh thạch (Khảm) đúng cấp của viên [Đ]</summary>
        public bool BqPut(string key, double n)
        {
            var why = BqPutWhy(key, n); if (why != null) { Log(why, "bad"); return false; }
            var s = BatQuai.StoneOf(key); var k = Shops.MatKey(key, false);
            C.Mats[k] = C.Mats[k] - n; BqAddLuot(s.Lv, n);
            BqLog($"Đã bỏ {Js.Grp(n)} Linh thạch (Khảm) {BqStoneName(s.Row, s.Lv, s.Lk)} vào Tụ Linh Đỉnh, thêm {Js.Grp(n)} lượt Linh thạch (Khảm) cấp {s.Lv}."); Rev++; return true;
        }
        /// <summary>Số viên Linh thạch (Khảm) cấp lv trong hành trang: không khóa (bỏ vào đỉnh được) hay khóa</summary>
        public double BqStoneCount(int lv, bool locked)
        {
            double n = 0;
            foreach (var k in BatQuai.BagOwned(C.Mats)) if (BatQuai.StoneOf(k).Lv == lv) n += Math.Max(0, GoodsHave(k, locked));
            return n;
        }
        /// <summary>Vì sao chưa bỏ được n viên Linh thạch (Khảm) cấp lv (không khóa, mọi thuộc tính) vào đỉnh; null là được</summary>
        public string BqPutLvWhy(int lv, double n)
        {
            var w = BqDinhWhy(); if (w != null) return w;
            if (lv < 1 || lv > 7 || n < 1 || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            double free = BqStoneCount(lv, false);
            if (free < 1) return BqStoneCount(lv, true) >= 1 ? BatQuai.PUT_LOCKED : $"Không có Linh thạch (Khảm) cấp {lv} trong hành trang.";
            return free < n ? $"Chỉ có {Js.Grp(free)} viên Linh thạch (Khảm) cấp {lv} không khóa." : null;
        }
        /// <summary>
        /// Bỏ n viên Linh thạch (Khảm) cấp lv không khóa vào đỉnh (nút Bỏ 1, Bỏ hết theo cấp ở thẻ Tụ Linh Đỉnh): lấy viên theo thứ tự hành trang
        /// (BatQuai.BagOwned: ô, mã dòng, linh khí), cộng n lượt cấp lv, một dòng nhật ký [Đ]
        /// </summary>
        public bool BqPutLv(int lv, double n)
        {
            var why = BqPutLvWhy(lv, n); if (why != null) { Log(why, "bad"); return false; }
            double left = n;
            foreach (var key in BatQuai.BagOwned(C.Mats))
            {
                if (left <= 0) break;
                if (BatQuai.StoneOf(key).Lv != lv) continue;
                var k = Shops.MatKey(key, false); double take = Math.Min(left, Math.Max(0, C.Mats[k])); if (take <= 0) continue;
                C.Mats[k] = C.Mats[k] - take; left -= take;
            }
            BqAddLuot(lv, n);
            BqLog($"Đã bỏ {Js.Grp(n)} Linh thạch (Khảm) cấp {lv} vào Tụ Linh Đỉnh, thêm {Js.Grp(n)} lượt Linh thạch (Khảm) cấp {lv}."); Rev++; return true;
        }

        /* ---------- Nguồn lượt: Linh Thạch Nguyên Thạch, Linh Thạch bao cấp 7 ---------- */
        /// <summary>Cấp lượt mà món id cộng vào Tụ Linh Đỉnh khi dùng (source_store.lua, item_use_head.lua); 0 khi không phải</summary>
        public static int BqSourceLv(string id) => id == BatQuai.BAO7 ? 7 : LatVat.NtLv(id);
        string BqSourceWhy(string id) => GoodsAll(id) < 1 ? $"Không có {ItemLooks.Goods(id)?.Name} trong hành trang." : null;
        /// <summary>Dùng một món nguồn: trừ một món (khóa trước), cộng 1 lượt cấp đó vào Tụ Linh Đỉnh (lspf_AddLingShiInBottleEx; không cần mang đỉnh như server)</summary>
        bool BqUseSource(string id)
        {
            // Túi Bảo Thạch, Vạn Bảo đồ (vòng 4, Game.BatQuai.Rut.cs)
            if (id == BatQuai.TUI_BAO_THACH || id == BatQuai.VAN_BAO_DO) return BqUseBag(id);
            int lv = BqSourceLv(id); if (lv <= 0 || BqSourceWhy(id) != null) return false;
            TakeGoods(id, 1); BqAddLuot(lv, 1);
            BqLog($"Các hạ nhận được 1 viên cấp {lv} Linh thạch (Khảm), đã cho vào Tụ Linh Đỉnh."); Rev++; return true;
        }
        /// <summary>
        /// Bỏ tối đa n món nguồn id vào đỉnh một lần (UseGoodsN gọi; nút Bỏ 1, Bỏ hết ở thẻ Tụ Linh Đỉnh, Dùng N ở thẻ viên): như BqUseSource lặp
        /// lại, trừ món khóa trước, cộng đúng số lượt cấp đó, gộp một dòng nhật ký; trả số món đã bỏ
        /// </summary>
        double BqUseSourceN(string id, double n)
        {
            int lv = BqSourceLv(id); double k = Math.Min(Math.Floor(n), Math.Floor(GoodsAll(id)));
            if (lv <= 0 || !(k >= 1)) return 0;
            TakeGoods(id, k); BqAddLuot(lv, k);
            BqLog($"Các hạ nhận được {Js.Grp(k)} viên cấp {lv} Linh thạch (Khảm), đã cho vào Tụ Linh Đỉnh."); Rev++; return k;
        }

        /// <summary>Vì sao chưa dùng được món Bát Quái id ở Túi đồ (UseGoodsWhy gọi); null là dùng được (chỉ Linh Thạch bao cấp 7)</summary>
        string BqUseGoodsWhy(string id)
        {
            if (id == BatQuai.BAO7 || id == BatQuai.TUI_BAO_THACH || id == BatQuai.VAN_BAO_DO) return BqSourceWhy(id);
            if (id == BatQuai.DINH) return "Lấy Linh thạch (Khảm), đổi, nâng lượt ở thẻ Tụ Linh Đỉnh trong Túi đồ.";
            if (BatQuai.TcLv(id) > 0) return "Chọn thuộc tính, vị trí, Âm hay Dương ở thẻ túi trong Túi đồ rồi bấm Lấy.";
            if (id == BatQuai.BAO_DIEN) return "Bảng tra bộ Bát Quái nằm ngay trên thẻ Bảo Điển trong Túi đồ.";
            if (BatQuai.IsValueItem(id)) return "Vật thêm vào khi hợp bộ, tách bộ, rút Linh thạch (Khảm) ở Công Dã (Tương Dương, Dương Châu, Đại Lý).";
            if (BatQuai.IsNguyenThach(id) || id == BatQuai.THIEN_CO_TOAN || id == BatQuai.THIEN_CO_DO) return "Rút Linh thạch (Khảm) ở Công Dã (Tương Dương, Dương Châu, Đại Lý).";
            return "Mang tới Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu) để kích hoạt trang bị Bát Quái.";
        }

        /* ---------- Túi Linh thạch tự chọn (chủ dự án chốt 31/12/2026, server không có) [Đ] ---------- */
        /// <summary>
        /// Vì sao chưa mở được Túi Linh thạch tự chọn bag để lấy viên mã id, ô part, Âm hay Dương (yang); null là được: là túi tự chọn, có túi trong
        /// hành trang, dòng có ở ô đó từ cấp tối thiểu tới cấp túi, khoảng linh khí của dòng ở cấp túi có số đúng chẵn lẻ
        /// </summary>
        public string BqTcWhy(string bag, int part, int id, bool yang)
        {
            int lv = BatQuai.TcLv(bag); if (lv <= 0) return "Không phải Túi Linh thạch tự chọn.";
            if (GoodsAll(bag) < 1) return $"Không có {ItemLooks.Goods(bag)?.Name} trong hành trang.";
            var row = BatQuai.Row(id, part);
            if (row == null || !row.Has(lv) || lv < row.MinLv) return $"Thuộc tính này không có Linh thạch (Khảm) cấp {lv} ở vị trí {(part >= 0 && part < BatQuai.PART_NAME.Length ? BatQuai.PART_NAME[part] : "này")}.";
            return BatQuai.LkCan(row, lv, yang) ? null : $"Thuộc tính này ở cấp {lv} không có viên {(yang ? "Dương" : "Âm")}.";
        }
        /// <summary>
        /// Mở Túi Linh thạch tự chọn: trừ một túi (khóa trước), cho một viên đúng mã, ô, cấp túi; linh khí gieo đều trong các số đúng chẵn lẻ của
        /// khoảng dòng ở cấp đó (RNG riêng của Bát Quái). Túi khóa thì viên khóa, như món mua ở Ngự Các khóa
        /// </summary>
        public bool BqTcOpen(string bag, int part, int id, bool yang)
        {
            var why = BqTcWhy(bag, part, id, yang); if (why != null) { Log(why, "bad"); return false; }
            int lv = BatQuai.TcLv(bag); var row = BatQuai.Row(id, part);
            bool locked = GoodsHave(bag, true) >= 1; TakeGoods(bag, 1);
            double a = Math.Ceiling(row.LkMin[lv - 1]), b = Math.Floor(row.LkMax[lv - 1]);
            if (BatQuai.Yang(a) != yang) a++;
            if (BatQuai.Yang(b) != yang) b--;
            double lk = a + 2 * BqRng.Int(0, (b - a) / 2);
            var k = Shops.MatKey(BatQuai.StoneKey(row.Id, row.Part, lv, lk), locked); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            BqLog($"Mở {ItemLooks.Goods(bag)?.Name}: nhận {BqStoneName(row, lv, lk)}{(locked ? " (khóa)" : "")}, đã cất vào hành trang."); Rev++; return true;
        }

        /* ---------- Túi Linh thạch tự chọn cấp 8 (chủ dự án chốt 02/01/2027, server không có) [Đ] ---------- */
        /// <summary>
        /// Vì sao chưa mở được Túi Linh thạch tự chọn cấp 8 lấy viên mã id ở vị trí part, linh khí lk; null là được: có túi, vị trí là một trong bốn ô,
        /// mã có trong bảng (dòng của ô nào cũng được), linh khí là số nguyên LK8_MIN..LK8_MAX
        /// </summary>
        public string BqTc8Why(int part, int id, double lk)
        {
            if (GoodsAll(BatQuai.TC8) < 1) return $"Không có {ItemLooks.Goods(BatQuai.TC8)?.Name} trong hành trang.";
            if (part < 0 || part >= BatQuai.PART_NAME.Length) return "Chọn vị trí của viên: Mão, Y phục, Vũ khí hay Hạ y.";
            if (BatQuai.Row8(id) == null || Jx2Attrs.Get(Js.Num(id)) == null) return "Thuộc tính này không có trong bảng Linh thạch (Khảm).";
            if (!BatQuai.Lv8Part(id, part)) { int only = BatQuai.Lv8Only(id); return $"Thuộc tính này chỉ có ở vị trí {(only >= 0 ? BatQuai.PART_NAME[only] : "khác")}."; }
            if (!(lk >= BatQuai.LK8_MIN && lk <= BatQuai.LK8_MAX) || lk != Math.Floor(lk)) return $"Linh khí của viên cấp 8 chọn từ {Js.Grp(BatQuai.LK8_MIN)} tới {Js.Grp(BatQuai.LK8_MAX)}.";
            return null;
        }
        /// <summary>Mở Túi Linh thạch tự chọn cấp 8: trừ một túi (khóa trước), cho một viên cấp 8 đúng mã, vị trí, linh khí đã chọn; túi khóa thì viên khóa</summary>
        public bool BqTc8Open(int part, int id, double lk)
        {
            var why = BqTc8Why(part, id, lk); if (why != null) { Log(why, "bad"); return false; }
            bool locked = GoodsHave(BatQuai.TC8, true) >= 1; TakeGoods(BatQuai.TC8, 1);
            var k = Shops.MatKey(BatQuai.StoneKey(id, part, BatQuai.LV8, lk), locked); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            BqLog($"Mở {ItemLooks.Goods(BatQuai.TC8)?.Name}: nhận {(BatQuai.Yang(lk) ? "Dương" : "Âm")} {Js.Num(lk)} {BatQuai.Text(Jx2Attrs.Get(Js.Num(id)), BatQuai.LV8, null)} ({BatQuai.PART_NAME[part]}) cấp 8{(locked ? " (khóa)" : "")}, đã cất vào hành trang."); Rev++; return true;
        }

        /* ---------- Phôi Thiên Địa Huyền Hoàng ---------- */
        /// <summary>
        /// Phôi mua ở Ngự Các (equip_shop.lua: AddItem với dòng trống rồi SetItemMaxLingQi 120): món đúng mẫu theo giới tính, phẩm Thường, không dòng,
        /// giới hạn linh khí theo id phôi (120, phôi lẻ 119 do chủ dự án chốt 27/12/2026); mua bằng linh thạch khóa thì món khóa. Null khi chưa nạp bảng mẫu
        /// </summary>
        Item BqPhoi(string goodsId, bool locked)
        {
            var t = Jx2Items.Get(BatQuai.PhoiTpl(goodsId, C.Gender)); if (t == null) return null;
            var it = Items.FromTpl(t, C.NextId++, C.Sect);
            it.Affix = new List<Affix>(); it.Lk = BatQuai.PhoiLk(goodsId); it.Hao = null; it.Kh = null;
            // Đồ [Vô] (chủ dự án chốt 02/01/2027): chỉ số gốc gấp VO_K, phẩm Thần binh luôn
            if (BatQuai.IsPhoiVo(goodsId))
            {
                double k = BatQuai.VO_K;
                it.PMin = Math.Round(it.PMin * k); it.PMax = Math.Round(it.PMax * k); it.MMin = Math.Round(it.MMin * k); it.MMax = Math.Round(it.MMax * k);
                it.PDef = Math.Round(it.PDef * k); it.MDef = Math.Round(it.MDef * k); it.Q = Items.Q_NAME.Length - 1;
            }
            if (locked) it.Bind = true;
            return it;
        }

        /* ---------- Khảm ---------- */
        /// <summary>
        /// Vì sao chưa khảm được viên stone vào món it; null là được (BesetItem, Bảo Điển mục 2): món đang mặc hay trong hành trang, là trang bị linh
        /// khí còn lỗ trống, có viên, ô của viên khớp ô của món, tổng linh khí không vượt giới hạn, không trùng thuộc tính với viên đã khảm
        /// </summary>
        public string BqInsertWhy(Item it, string stone)
        {
            var w = BqOwnWhy(it); if (w != null) return w;
            if (!BatQuai.Is(it)) return "Chỉ khảm được vào trang bị linh khí.";
            if (BatQuai.HaoN(it) >= BatQuai.HaoMax(it)) return $"Trang bị đã khảm đủ {(BatQuai.IsVo(it) ? "bốn" : "ba")} Linh thạch (Khảm).";
            var s = BatQuai.StoneOf(stone); if (s == null) return "Không phải Linh thạch (Khảm).";
            if (s.Lv >= BatQuai.LV8 && !BatQuai.IsVo(it)) return "Linh thạch (Khảm) cấp 8 chỉ khảm vào trang bị [Vô].";
            if (GoodsAll(stone) < 1) return $"Không có {ItemLooks.Goods(stone)?.Name} trong hành trang.";
            if (s.Part != BatQuai.PartOf(it.Slot)) return $"Vị trí có thể: {BatQuai.PART_NAME[s.Part]}.";
            double left = it.Lk.Value - BatQuai.LkSum(it);
            if (s.Lk > left) return $"Linh khí của viên ({Js.Num(s.Lk)}) vượt linh khí còn lại của trang bị ({Js.Num(left)}).";
            if (it.Hao != null) foreach (var h in it.Hao) if (h.J == Js.Num(s.Id)) return "Không khảm được hai Linh thạch (Khảm) cùng thuộc tính lên một trang bị.";
            return null;
        }
        /// <summary>
        /// Khảm (BesetItem): trừ một viên (khóa trước), thêm hào cuối với lần lăn trị số gieo lúc này [Đ], hiệu ứng có tác dụng vào Item.Affix, phẩm
        /// chất theo số hào; đủ ba hào và linh khí đầy thì thành món Bát Quái chưa kích hoạt
        /// </summary>
        public bool BqInsert(Item it, string stone)
        {
            var why = BqInsertWhy(it, stone); if (why != null) { Log(why, "bad"); return false; }
            // Viên cấp 8 luôn trị số tối đa (chủ dự án 02/01/2027), không gieo
            var s = BatQuai.StoneOf(stone); double roll = s.Lv >= BatQuai.LV8 ? 1 : BqRng.Next();
            TakeGoods(stone.StartsWith(Shops.LOCK, StringComparison.Ordinal) ? stone.Substring(Shops.LOCK.Length) : stone, 1);
            if (it.Hao == null) it.Hao = new List<HaoSlot>();
            it.Hao.Add(new HaoSlot { J = Js.Num(s.Id), P = s.Part, L = s.Lv, Lk = s.Lk, R = roll });
            if (it.Affix == null) it.Affix = new List<Affix>();
            it.Affix.AddRange(BatQuai.Live(s.Attr, s.Lv, roll));
            it.Q = Math.Max(it.Q, BatQuai.HaoN(it));
            bool full = BatQuai.LkSum(it) == it.Lk; int gua = BatQuai.Gua(it);
            string text = full ? "Khảm nạm thành công, linh khí tràn đầy." : "Khảm nạm thành công.";
            if (BatQuai.VoFull(it)) text += $" {Items.ItemName(it)} đủ bốn viên, linh khí đầy: mặc đủ bốn món [Vô] rồi tới Thần Du Chân Nhân tạo bộ [Vô].";
            else if (gua >= 0) text += $" {Items.ItemName(it)} thành trang bị Bát Quái quẻ {BatQuai.GUA_NAME[gua]} cấp {BatQuai.GuaLv(it)}, chưa kích hoạt.";
            else if (BatQuai.HaoN(it) >= BatQuai.HaoMax(it)) text += $" Tổng linh khí {Js.Num(BatQuai.LkSum(it))}/{Js.Num(it.Lk.Value)} chưa đầy nên không thành trang bị Bát Quái.";
            BqLog(text); BqChanged(it); return true;
        }

        /* ---------- Quẻ kép ---------- */
        /// <summary>Quẻ, cấp quẻ của các món Bát Quái đã kích hoạt, còn hiệu lực đang mặc (theo thứ tự ô đầu, áo, vũ khí, quần)</summary>
        public List<(Item It, int Gua, int Lv)> BqWorn() => BqWorn(C);
        /// <summary>Như trên cho nhân vật c bất kỳ (dòng kích hoạt của người chơi ảo, đồng đội, Game.CharProcs)</summary>
        static List<(Item It, int Gua, int Lv)> BqWorn(Char c)
        {
            var r = new List<(Item, int, int)>();
            foreach (var slot in BatQuai.PART_SLOT)
            {
                var it = c.Equip[slot]; if (!BatQuai.Active(it) || !Chars.IsActive(c, it)) continue;
                r.Add((it, BatQuai.Gua(it), BatQuai.GuaLv(it)));
            }
            return r;
        }
        /// <summary>Dòng quẻ kép món it đang nhận (thẻ đồ): mỗi món Bát Quái kích hoạt khác đang mặc một dòng (mã dòng, cấp, hiệu ứng có tác dụng)</summary>
        public List<(int Id, int Lv, Affix[] Live)> BqTwinOf(Item it)
        {
            var r = new List<(int, int, Affix[])>(); var w = BqWorn(); int me = w.FindIndex(x => x.It == it); if (me < 0) return r;
            for (int j = 0; j < w.Count; j++)
                if (j != me) { int lv = BatQuai.TwinLv(w[me].Lv, w[j].Lv); r.Add((BatQuai.TwinId(w[me].Gua, w[j].Gua), lv, BatQuai.TwinLive(w[me].Gua, w[j].Gua, lv))); }
            return r;
        }
        /// <summary>Dòng quẻ kép loại kích hoạt khi đánh trúng của nhân vật c (CharProcs gọi, cho người chơi và mọi phe mặc đồ)</summary>
        static void BqTwinProcs(Char c, List<ProcLine> list)
        {
            // Bộ [Vô] không có món kích hoạt: xét cả món đã vào bộ, không thì bỏ sót dòng bộ
            bool any = false; foreach (var kv in c.Equip) if (kv.Value?.Kh == true || kv.Value?.Bs != null) { any = true; break; }
            if (!any) return;
            var w = BqWorn(c);
            for (int i = 0; i < w.Count; i++)
                for (int j = 0; j < w.Count; j++) if (i != j) Jx2Attrs.AddProcs(BatQuai.TwinLive(w[i].Gua, w[j].Gua, BatQuai.TwinLv(w[i].Lv, w[j].Lv)), list);
            // Dòng bộ Bát Quái loại kích hoạt khi đánh trúng (như Chars.CalcStats)
            var bs = Chars.BqSuitWorn(c); if (bs?.A != null) Jx2Attrs.AddProcs(bs.A, list);
        }

        /* ---------- Kích hoạt ở Thần Du Chân Nhân (vòng 2) ---------- */
        /// <summary>
        /// Vì sao chưa kích hoạt được món Bát Quái đang mặc ở ô slot (helm, armor, pants, weapon); null là được (空空和尚.lua choose_lingqi): đứng
        /// gần Thần Du Chân Nhân, từ cấp 70, món đang mặc (NPC không xem hành trang), là món Bát Quái chưa kích hoạt, đủ vật tiêu theo linh khí và quẻ
        /// </summary>
        public string BqActWhy(string slot)
        {
            if (!Near(BatQuai.ROLE_TD)) return "Phải đứng gần Thần Du Chân Nhân ở Biện Kinh, Thành Đô hay Tuyền Châu.";
            if (!KimXa.LvlOk(BatQuai.ACT_LVL, C.Lvl, C.Rebirth)) return $"Cấp {Js.Grp(BatQuai.ACT_LVL)} trở lên mới kích hoạt được lực bát quái của trang bị.";
            if (BatQuai.PartOf(slot) < 0) return "Chỉ kích hoạt được đầu, y phục, hạ y, vũ khí.";
            var it = C.Equip[slot]; if (it == null) return "Ngươi không mặc nó trên người!";
            int g = BatQuai.Gua(it);
            if (!BatQuai.Is(it)) return "Trang bị ngươi đang mặc không phải trang bị bát quái.";
            if (BatQuai.IsVo(it)) return "Trang bị [Vô] không kích hoạt riêng: mặc đủ bốn món [Vô] rồi tạo bộ [Vô].";
            if (it.Kh == true) return "Trang bị trên người ngươi đã kích hoạt rồi.";
            if (g < 0) return "Trang bị ngươi đang mặc không phải trang bị bát quái chưa kích hoạt.";
            var (n, extra, en) = BatQuai.ActCost(it.Lk.Value, g);
            if (GoodsAll(BatQuai.VONG[g]) < n) return $"Cần {Js.Grp(n)} {ItemLooks.Goods(BatQuai.VONG[g]).Name}, đang có {Js.Grp(GoodsAll(BatQuai.VONG[g]))}.";
            if (extra != null && GoodsAll(extra) < en) return $"Có đủ {ItemLooks.Goods(extra).Name} rồi đến gặp ta: cần {Js.Grp(en)}, đang có {Js.Grp(GoodsAll(extra))}.";
            return null;
        }
        /// <summary>Kích hoạt (item_jihuo, jihuo_zhengua, mianfei_jihuo_weizhi): trừ Vòng Thái Hư đúng quẻ và món phụ (khóa trước), đặt cờ kích hoạt</summary>
        public bool BqAct(string slot)
        {
            var why = BqActWhy(slot); if (why != null) { Log(why, "bad"); return false; }
            var it = C.Equip[slot]; int g = BatQuai.Gua(it); var (n, extra, en) = BatQuai.ActCost(it.Lk.Value, g);
            if (n > 0) TakeGoods(BatQuai.VONG[g], n);
            if (extra != null && en > 0) TakeGoods(extra, en);
            it.Kh = true;
            BqLog($"Chúc mừng bạn đã kích hoạt {BatQuai.PART_NAME[BatQuai.PartOf(slot)]} trang bị thuộc tính bát quái (quẻ {BatQuai.GUA_NAME[g]})."); BqChanged(it); return true;
        }

        /* ---------- Bộ [Vô] ở Thần Du Chân Nhân (chủ dự án chốt 02/01/2027, server không có) [Đ] ---------- */
        /// <summary>Bốn món đang mặc ở ô đầu, áo, vũ khí, quần (thứ tự BatQuai.PART_SLOT); null ở ô trống</summary>
        public Item[] BqVoPick() { var r = new Item[4]; for (int i = 0; i < 4; i++) r[i] = C.Equip[BatQuai.PART_SLOT[i]]; return r; }
        /// <summary>Bốn món đang mặc đã là một bộ [Vô] (cùng nhóm): lưu lại là đổi dòng, đổi tên bộ đó</summary>
        public bool BqVoSetWorn()
        {
            var p = BqVoPick(); foreach (var it in p) if (!BatQuai.IsVoSet(it) || it.Bs.G != p[0].Bs.G) return false;
            return true;
        }
        /// <summary>Ba dòng (mã TwinCode) của bộ [Vô] mà món it thuộc; rỗng khi không thuộc bộ [Vô]</summary>
        public static List<int> BqVoLines(Item it)
        {
            var r = new List<int>(BatQuai.VO_LINES); if (!BatQuai.IsVoSet(it) || it.Bs.L == null) return r;
            foreach (var h in it.Bs.L) if (h.P >= 0 && h.P < 64) r.Add((int)h.P);
            return r;
        }
        /// <summary>Tên bộ [Vô] đã gộp khoảng trắng</summary>
        public static string BqVoName(string name) => string.Join(" ", (name ?? "").Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries));
        /// <summary>Số Thần Mộc (bằng số Tử Kim) cần khi lưu bộ với ba dòng lines: tạo mới VO_SET_MK, bộ đang mặc đổi dòng VO_RE_MK, giữ dòng (chỉ đổi tên) 0</summary>
        public double BqVoCost(IList<int> lines)
        {
            if (!BqVoSetWorn()) return BatQuai.VO_SET_MK;
            var cur = BqVoLines(C.Equip["helm"]); bool same = lines != null && cur.Count == lines.Count;
            if (same) foreach (var d in lines) if (!cur.Contains(d)) same = false;
            return same ? 0 : BatQuai.VO_RE_MK;
        }
        /// <summary>
        /// Vì sao chưa tạo (hay lưu lại) được bộ [Vô] tên name với ba dòng lines (mã TwinCode); null là được: đứng gần Thần Du Chân Nhân, từ cấp 70,
        /// mặc đủ bốn món [Vô] ở đầu, áo, vũ khí, quần, mỗi món đủ bốn viên và đầy 240 linh khí, không món nào thuộc bộ khác, tên từ VO_NAME_MIN tới
        /// VO_NAME_MAX ký tự, đúng ba dòng khác nhau có tác dụng, có gì đổi so với bộ đang mặc, đủ Thần Mộc và Tử Kim (BqVoCost)
        /// </summary>
        public string BqVoSetWhy(IList<int> lines, string name)
        {
            if (!Near(BatQuai.ROLE_TD)) return "Phải đứng gần Thần Du Chân Nhân ở Biện Kinh, Thành Đô hay Tuyền Châu.";
            if (!KimXa.LvlOk(BatQuai.ACT_LVL, C.Lvl, C.Rebirth)) return $"Cấp {Js.Grp(BatQuai.ACT_LVL)} trở lên mới tạo được bộ [Vô].";
            var p = BqVoPick(); bool again = BqVoSetWorn();
            for (int i = 0; i < p.Length; i++)
            {
                var it = p[i];
                if (!BatQuai.IsVo(it)) return $"Mặc đủ bốn món [Vô] ở Mão, Y phục, Vũ khí, Hạ y: ô {BatQuai.PART_NAME[i]} chưa có.";
                if (!BatQuai.VoFull(it)) return $"{Items.ItemName(it)} chưa khảm đủ bốn Linh thạch (Khảm), tổng linh khí {Js.Grp(BatQuai.LK_VO)}.";
                if (!again && it.Bs != null) return $"{Items.ItemName(it)} đang thuộc bộ khác, tách bộ đó trước.";
            }
            string n = BqVoName(name);
            if (n.Length < BatQuai.VO_NAME_MIN || n.Length > BatQuai.VO_NAME_MAX) return $"Tên bộ cần từ {BatQuai.VO_NAME_MIN} tới {BatQuai.VO_NAME_MAX} ký tự.";
            if (lines == null || lines.Count != BatQuai.VO_LINES) return $"Chọn đúng {BatQuai.VO_LINES} dòng quẻ kép.";
            for (int i = 0; i < lines.Count; i++)
            {
                if (!BatQuai.TwinOk(lines[i])) return "Dòng quẻ kép này không có trong bảng hay chưa có tác dụng trong game.";
                for (int j = 0; j < i; j++) if (lines[j] == lines[i]) return "Ba dòng quẻ kép phải khác nhau.";
            }
            double mk = BqVoCost(lines);
            if (again && mk <= 0 && n == p[0].Bs.N) return "Bộ đã có đúng tên và ba dòng này rồi.";
            if (GoodsAll(BatQuai.THAN_MOC) < mk) return $"Cần {Js.Grp(mk)} {ItemLooks.Goods(BatQuai.THAN_MOC).Name}, đang có {Js.Grp(GoodsAll(BatQuai.THAN_MOC))}.";
            if (GoodsAll(BatQuai.TU_KIM) < mk) return $"Cần {Js.Grp(mk)} {ItemLooks.Goods(BatQuai.TU_KIM).Name}, đang có {Js.Grp(GoodsAll(BatQuai.TU_KIM))}.";
            return null;
        }
        /// <summary>
        /// Tạo bộ [Vô] từ bốn món đang mặc (hay đổi dòng, đổi tên bộ đang mặc): trừ Thần Mộc, Tử Kim (khóa trước), bốn món mang cùng nhóm (giữ nhóm
        /// cũ khi lưu lại), tên và bản sao ba dòng cấp 8 trị số tối đa
        /// </summary>
        public bool BqVoSet(IList<int> lines, string name)
        {
            var why = BqVoSetWhy(lines, name); if (why != null) { Log(why, "bad"); return false; }
            var p = BqVoPick(); bool again = BqVoSetWorn(); double mk = BqVoCost(lines); string n = BqVoName(name), old = again ? p[0].Bs.N : null;
            if (mk > 0) { TakeGoods(BatQuai.THAN_MOC, mk); TakeGoods(BatQuai.TU_KIM, mk); }
            double grp = again ? p[0].Bs.G : p[0].Id;
            var names = new List<string>();
            foreach (var d in lines) names.Add(BatQuai.Text(Jx2Attrs.Get(Js.Num(BatQuai.TWIN[d / 8, d % 8])), BatQuai.LV8, null));
            foreach (var it in p)
            {
                var ls = new List<HaoSlot>(); var aff = new List<Affix>();
                foreach (var d in lines)
                {
                    string j = Js.Num(BatQuai.TWIN[d / 8, d % 8]); ls.Add(new HaoSlot { J = j, P = d, L = BatQuai.LV8, R = 1 });
                    var r = Jx2Attrs.Get(j); if (r != null) aff.AddRange(BatQuai.Live(r, BatQuai.LV8, 1));
                }
                it.Bs = new BqSuit { S = BatQuai.VO_SET, G = grp, N = n, L = ls, A = aff };
            }
            string lineText = "ba dòng cấp 8 " + string.Join("; ", names);
            if (!again) BqLog($"Chúc mừng bạn đã tạo bộ [Vô] {n}: {lineText}. Mặc đủ bốn món thì ba dòng có tác dụng.");
            else if (mk > 0) BqLog($"Bộ [Vô] {n}{(old != n ? $" (trước là {old})" : "")} đổi sang {lineText}.");
            else BqLog($"Đã đổi tên bộ [Vô] {old} thành {n}.");
            Refresh(); Rev++; return true;
        }
        /// <summary>Vì sao chưa tách được bộ [Vô] của món it; null là được: đứng gần Thần Du Chân Nhân, món thuộc bộ [Vô], đang mặc hay trong hành trang</summary>
        public string BqVoSplitWhy(Item it)
        {
            if (!Near(BatQuai.ROLE_TD)) return "Phải đứng gần Thần Du Chân Nhân ở Biện Kinh, Thành Đô hay Tuyền Châu.";
            if (!BatQuai.IsVoSet(it)) return "Món này không thuộc bộ [Vô] nào.";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải ở trên người hay trong hành trang.";
            return null;
        }
        /// <summary>Tách bộ [Vô] (miễn phí, không mất món): mọi món cùng nhóm đang mặc, trong hành trang bỏ tên và ba dòng, trở về đồ [Vô] rời</summary>
        public bool BqVoSplit(Item it)
        {
            var why = BqVoSplitWhy(it); if (why != null) { Log(why, "bad"); return false; }
            var grp = BqSuitGroup(it); string n = it.Bs.N; bool worn = false;
            foreach (var r in grp) { r.Bs = null; if (IsWorn(r)) worn = true; }
            BqLog($"Đã tách bộ [Vô] {n}: {grp.Count} món trở về trang bị [Vô] rời.");
            if (worn) Refresh(); Rev++; return true;
        }
    }
}
