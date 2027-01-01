// Linh Thạch Bát Quái vòng 3, 4 (docs/thiet-ke/bat-quai.md mục 9, 10): bộ Bát Quái (hợp bộ, tách bộ, Bát Quái Bảo Điển), vật thêm vào theo
// "giá trị" của itemvalue.txt, rút Linh thạch (Khảm) bằng Thiên, Địa, Nhân Nguyên Thạch và Thiên Cơ Toàn, phối phương và hợp thành Linh thạch (Khảm) (bật như
// bản Trung Quốc, chủ dự án chốt 27/12/2026), nguồn lượt, phối phương. Bảng sinh ở BatQuaiData.cs (Tools/Jx2Gen/gen_batquai.py); luật chạy ở
// Sim/Game.BatQuai.Bo.cs, Sim/Game.BatQuai.Rut.cs; dòng bộ cộng ở Chars.CalcStats.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một bộ của ba_gua_suit.txt: mã bộ, tên, quẻ cần theo ô (0 đầu, 1 áo, 2 vũ khí, 3 quần), khoảng giới hạn linh khí mỗi món, mã dòng thuộc tính bộ</summary>
    public sealed class BqSuitDef
    {
        public readonly int Id; public readonly string Name; public readonly int[] Gua; public readonly double LkMin, LkMax; public readonly int[] Attr;
        public BqSuitDef(int id, string name, int[] gua, double lkMin, double lkMax, int[] attr) { Id = id; Name = name; Gua = gua; LkMin = lkMin; LkMax = lkMax; Attr = attr; }
    }

    /// <summary>Một khoảng giá trị vật thêm vào (ValueMin–ValueMax) và các trị của nó (tỉ trọng cấp, phần trăm mất món, phần trăm thành công)</summary>
    public sealed class BqRange
    {
        public readonly double Min, Max; public readonly double[] V;
        public BqRange(double min, double max, double[] v) { Min = min; Max = max; V = v; }
    }

    /// <summary>Một công thức lingshipeifang.txt: P của tấm 2/21/P (0 là không cần tấm), viên tạo ra (mã dòng, ô, cấp; −1 là bất kỳ), phẩm, các viên cần theo bộ bốn số</summary>
    public sealed class BqPf
    {
        public readonly int P, Attr, Pos, Lv, Q; public readonly int[] Need;
        public BqPf(int p, int attr, int pos, int lv, int q, int[] need) { P = p; Attr = attr; Pos = pos; Lv = lv; Q = q; Need = need; }
        public int NeedN => Need.Length / 4;
        public int NAttr(int k) => Need[4 * k];
        public int NPos(int k) => Need[4 * k + 1];
        public int NLv(int k) => Need[4 * k + 2];
        public int NCount(int k) => Need[4 * k + 3];
    }

    public static partial class BatQuai
    {
        /* ---------- Vật thêm vào ("giá trị", itemvalue.txt, engine 0x9fafe2) ---------- */
        /// <summary>Xích Thiết Tinh 2/1/2652, Nguyệt Hoa 2/1/2002: vật thêm vào game chưa có, thêm ở vòng 3 (tên, lời dẫn other.txt dòng 1106, 1025)</summary>
        public const string XICH_THIET = "xich_thiet_tinh", NGUYET_HOA = "nguyet_hoa";
        /// <summary>Xích Thiết Tinh bán ở Ngự Các: server không bán, không có nguồn trong game (Thái Hư Huyễn Cảnh, Võ Lâm Tôn Quý Bảo) [Đ]</summary>
        public const double XICH_THIET_XU = 5;
        public static int ValueIdx(string id) { for (int i = 0; i < VALUE_ITEMS.Length; i++) if (VALUE_ITEMS[i].Id == id) return i; return -1; }
        public static bool IsValueItem(string id) => ValueIdx(id) >= 0;
        /// <summary>
        /// Tổng giá trị của các vật thêm vào (engine 0x9fafe2): mỗi loại số món × giá trị mỗi món, cộng lại rồi kẹp ở trần lớn nhất trong các loại
        /// đã đặt (20 Xích Thiết Tinh ra 7.000, thêm 1 Nguyệt Hoa ra 10.000)
        /// </summary>
        public static double Value(JsMap<double> add)
        {
            if (add == null) return 0; double sum = 0, cap = 0;
            foreach (var v in VALUE_ITEMS) { double n = add[v.Id]; if (n > 0) { sum += n * v.Value; cap = Math.Max(cap, v.Max); } }
            return Math.Min(sum, cap);
        }
        /// <summary>Dòng của bảng t chứa giá trị v; null khi không có (giá trị quá trần bảng)</summary>
        public static BqRange RangeAt(BqRange[] t, double v) { foreach (var r in t) if (v >= r.Min && v <= r.Max) return r; return null; }

        /* ---------- Bộ Bát Quái (ba_gua_suit, ba_gua_attr_active; engine 0xa95a90–0xa95cc6) ---------- */
        public static BqSuitDef Suit(double id) { foreach (var s in SUITS) if (s.Id == id) return s; return null; }
        /// <summary>Món đã hợp vào một bộ (Item.Bs): không bán, không rút Linh thạch (Khảm), không cường hóa cho tới khi tách</summary>
        public static bool InSuit(Item it) => it?.Bs != null;
        /// <summary>Tỉ trọng cấp bộ lv (1..7) ở dòng của giá trị v (0xa99a7e)</summary>
        public static double ActiveW(double v, int lv) { var r = RangeAt(ACTIVE, v); return r == null || lv < 1 || lv > 7 ? 0 : r.V[lv - 1]; }
        /// <summary>Cấp thấp nhất, cao nhất có tỉ trọng ở dòng của giá trị v (0xa998aa, 0xa99994); (0, 0) khi giá trị ngoài bảng</summary>
        public static (int Lo, int Hi) ActiveSpan(double v)
        {
            var r = RangeAt(ACTIVE, v); if (r == null) return (0, 0);
            int lo = 0, hi = 0; for (int i = 0; i < 7; i++) if (r.V[i] > 0) { if (lo == 0) lo = i + 1; hi = i + 1; }
            return (lo, hi);
        }
        /// <summary>
        /// Khoảng cấp của một dòng bộ (engine 0xa95b04–0xa95bdd): cận trên là cấp cao nhất được phép theo giá trị nhưng không quá trung bình cấp quẻ
        /// bốn món (làm tròn xuống); cận dưới là cấp thấp nhất được phép theo giá trị, nâng lên cấp tối thiểu của dòng (cận trên nâng theo). Cận trên
        /// dưới cận dưới được phép (giá trị quá cao so với cấp quẻ) thì không hợp được: trả (0, 0)
        /// </summary>
        public static (int Lo, int Hi) SuitSpan(double v, int avg, int minLv)
        {
            var (lo, hi) = ActiveSpan(v); int up = Math.Min(hi, avg);
            if (lo <= 0 || up < lo) return (0, 0);
            int a = Math.Max(lo, minLv); return (a, Math.Max(up, a));
        }
        /// <summary>Trung bình cấp quẻ của các món, làm tròn xuống (engine 0xa95a1b: tổng cấp quẻ chia số món)</summary>
        public static int SuitAvg(IList<Item> items) { int s = 0; foreach (var it in items) s += GuaLv(it); return items.Count == 0 ? 0 : s / items.Count; }
        /// <summary>
        /// Món it vào được ô part của bộ s: món Bát Quái đã kích hoạt, đúng ô, đúng quẻ, giới hạn linh khí trong khoảng của bộ, chưa thuộc bộ nào. Đồ
        /// [Vô] (linh khí 240) tính như món của khoảng 80 tới 120 (chủ dự án chốt 02/01/2027) [Đ]
        /// </summary>
        public static bool SuitFits(BqSuitDef s, int part, Item it) => s != null && it != null && PartOf(it.Slot) == part && Active(it) && Gua(it) == s.Gua[part]
            && (IsVo(it) ? s.LkMax >= VO_SUIT_LK : it.Lk >= s.LkMin && it.Lk <= s.LkMax) && it.Bs == null;
        /// <summary>Đồ [Vô] vào được bộ có cận trên khoảng linh khí từ mức này (các bộ 80 tới 120)</summary>
        public const double VO_SUIT_LK = 80;
        /// <summary>Phần trăm mất 1, 2, 3 món khi tách bộ với giá trị v (ba_gua_suit_scatter.txt); null khi ngoài bảng</summary>
        public static double[] ScatterP(double v) => RangeAt(SCATTER, v)?.V;
        /// <summary>Quẻ g có số hào Dương lẻ: món quẻ này cần giới hạn linh khí lẻ (tổng linh khí ba hào bằng giới hạn)</summary>
        public static bool GuaOdd(int g) { int y = 0; for (int k = 0; k < HAO; k++) if (GuaYang(g, k)) y++; return y % 2 == 1; }
        /// <summary>Chữ dòng bộ đã hợp: lời gốc với trị số của lần lăn</summary>
        public static string SuitLine(HaoSlot h) { var r = Jx2Attrs.Get(h.J); return r == null ? "" : Text(r, (int)h.L, h.R, !Alive(r, (int)h.L)); }

        /* ---------- Rút Linh thạch (Khảm) (ba_gua_suit_raw_stone, ba_gua_suit_take_out_rate; gongyeshijia.lua chouqu_lingshi) ---------- */
        /// <summary>Thiên, Địa, Nhân Nguyên Thạch phẩm Hạ, Trung, Thượng (2/1/2003–2011, tiệm tạp hóa 35), Thiên Cơ Toàn 2/1/1176 theo thứ tự bảng RAW</summary>
        public static readonly string[] RAW_ID =
        {
            "thien_nguyen_thach_ha", "thien_nguyen_thach_trung", "thien_nguyen_thach_thuong", "dia_nguyen_thach_ha", "dia_nguyen_thach_trung",
            "dia_nguyen_thach_thuong", "nhan_nguyen_thach_ha", "nhan_nguyen_thach_trung", "nhan_nguyen_thach_thuong", "thien_co_toan",
        };
        public const string THIEN_CO_TOAN = "thien_co_toan";
        /// <summary>Thiên Cơ đồ 2/1/1179: vật thêm vào khi rút bằng Thiên Cơ Toàn thì giữ lại trang bị (trở về chưa khảm)</summary>
        public const string THIEN_CO_DO = "thien_co_do";
        /// <summary>Thiên Cơ Toàn ở Ngự Các 1200 Xu (ib.txt dòng 42); Thiên Cơ đồ server không bán, không có nguồn [Đ]</summary>
        public const double THIEN_CO_TOAN_XU = 1200, THIEN_CO_DO_XU = 600;
        /// <summary>Giá ở tiệm tạp hóa theo phẩm Hạ, Trung, Thượng (vàng JX2: 10 lượng, 1 vàng, 100 vàng; jx2-cua-hang-thu-kho.md cửa hàng 35)</summary>
        public static readonly double[] NT_VANG = { 0.1, 1, 100 };
        /// <summary>Hệ số giá rút Linh thạch (Khảm) AttrTransformRate của item_setting.ini; phí mỗi viên là cột Price của RAW nhân hệ số (đồng JX2) [Đ]</summary>
        public const double TRANSFORM_RATE = 1;
        public static int RawIdx(string id) => id == null ? -1 : Array.IndexOf(RAW_ID, id);
        /// <summary>Dòng rút của Nguyên Thạch (1 Thiên, 2 Địa, 3 Nhân; 0 là Thiên Cơ Toàn); −1 khi không phải</summary>
        public static int RawLine(string id) { int i = RawIdx(id); return i < 0 ? -1 : RAW[i, 1]; }
        /// <summary>Cấp tối đa rút được (Hạ 4, Trung 6, Thượng 7)</summary>
        public static int RawMax(string id) { int i = RawIdx(id); return i < 0 ? 0 : RAW[i, 2]; }
        /// <summary>Phí mỗi lần rút bằng món id (đồng JX2 quy ra Đồng của game)</summary>
        public static double RawFee(string id) { int i = RawIdx(id); return i < 0 ? 0 : TrangBiBo.Money(RAW[i, 3] * TRANSFORM_RATE / 10000); }
        /// <summary>Phần trăm rút thành công với giá trị v</summary>
        public static double TakeOutRate(double v) => RangeAt(TAKE_OUT, v)?.V[0] ?? 0;
        /// <summary>Nguyên Thạch (không gồm Thiên Cơ Toàn)</summary>
        public static bool IsNguyenThach(string id) => RawLine(id) >= 1;

        /* ---------- Phối phương (lingshipeifang.txt, lib/lingshipeifang_info.lua, jubaoping.lua) ---------- */
        /// <summary>Tiền tố khóa c.Mats của tấm phối phương: pp_&lt;P&gt; (2/21/P)</summary>
        public const string PF_KEY = "pp_";
        public static string PfKey(int p) => PF_KEY + p;
        static Dictionary<int, int> pfByP;
        /// <summary>Chỉ số công thức trong PF của tấm có khóa id (bỏ tiền tố khóa k_); −1 khi không phải tấm phối phương</summary>
        public static int PfIdx(string id)
        {
            if (id == null) return -1;
            if (id.StartsWith(Shops.LOCK, StringComparison.Ordinal)) id = id.Substring(Shops.LOCK.Length);
            if (!id.StartsWith(PF_KEY, StringComparison.Ordinal) || !int.TryParse(id.Substring(PF_KEY.Length), out var p)) return -1;
            if (pfByP == null) { var d = new Dictionary<int, int>(); for (int i = 0; i < PF.Length; i++) if (PF[i].P > 0 && !d.ContainsKey(PF[i].P)) d[PF[i].P] = i; pfByP = d; }
            return pfByP.TryGetValue(p, out var k) ? k : -1;
        }
        public static bool IsPf(string id) => PfIdx(id) >= 0;
        /// <summary>Khóa (không tiền tố khóa) các tấm phối phương đang có trong c.Mats, cấp viên tạo ra cao trước rồi theo P</summary>
        public static List<string> PfOwned(JsMap<double> mats)
        {
            var r = new List<string>(); if (mats == null) return r;
            foreach (var kv in mats)
            {
                if (!(kv.Value >= 1)) continue;
                string k = kv.Key.StartsWith(Shops.LOCK, StringComparison.Ordinal) ? kv.Key.Substring(Shops.LOCK.Length) : kv.Key;
                if (k.StartsWith(PF_KEY, StringComparison.Ordinal) && PfIdx(k) >= 0 && !r.Contains(k)) r.Add(k);
            }
            r.Sort((a, b) => { var x = PF[PfIdx(a)]; var y = PF[PfIdx(b)]; int c = y.Lv.CompareTo(x.Lv); return c != 0 ? c : x.P.CompareTo(y.P); });
            return r;
        }
        /// <summary>Lượt phối phương cấp lv trong Tụ Linh Đỉnh (task 2328–2334)</summary>
        public static string PfDinhKey(int lv) => "tld_pf_" + lv;
        /// <summary>Nâng lượt phối phương (jubaoping.lua dòng 589 tới 623): 3, 3, 5, 5, 5 lượt cấp lv ra 1 lượt cấp lv + 1 (cấp 1 tới 5)</summary>
        public static readonly double[] PF_UP_NEED = { 0, 3, 3, 5, 5, 5 };
        /// <summary>Đổi chỉ định phối phương tới cấp 6 (zhiding_peifang)</summary>
        public const int PF_PICK_MAX = 6;
        static List<int>[] pfLv;
        /// <summary>Các công thức có tấm tạo ra viên cấp lv: lấy phối phương ngẫu nhiên cấp lv chọn đều trong số này (lspf_GetRandomPeiFang)</summary>
        public static List<int> PfOfLevel(int lv)
        {
            if (pfLv == null)
            {
                var a = new List<int>[8]; for (int i = 0; i < 8; i++) a[i] = new List<int>();
                for (int i = 0; i < PF.Length; i++) if (PF[i].P > 0 && PF[i].Lv >= 1 && PF[i].Lv <= 7) a[PF[i].Lv].Add(i);
                pfLv = a;
            }
            return lv >= 1 && lv <= 7 ? pfLv[lv] : new List<int>();
        }
        /// <summary>Công thức có tấm tạo ra viên (mã dòng, ô, cấp) đầu tiên theo thứ tự bảng (give_lspf_zhiding); −1 khi không có</summary>
        public static int PfFor(int attr, int pos, int lv) { for (int i = 0; i < PF.Length; i++) if (PF[i].P > 0 && PF[i].Attr == attr && PF[i].Pos == pos && PF[i].Lv == lv) return i; return -1; }
        /// <summary>Giá đổi chỉ định phối phương dòng k của PF_PICK ở cấp lv: cấp × tỉ trọng tRandNum của dòng ở cấp đó; 0 khi không đổi được (chưa tới cấp tối thiểu, không có tấm)</summary>
        public static double PfPickCost(int k, int lv)
        {
            if (k < 0 || k >= PF_PICK.GetLength(0) || lv < 1 || lv > PF_PICK_MAX || PF_PICK[k, 2] > lv) return 0;
            var row = Row(PF_PICK[k, 0], PF_PICK[k, 1]); if (row?.W == null || PfFor(PF_PICK[k, 0], PF_PICK[k, 1], lv) < 0) return 0;
            return lv * row.W[lv - 1];
        }
        /// <summary>Đổi 5 lượt Linh thạch (Khảm) cấp 5 lấy 1 Nguyệt Hoa (jubaoping.lua dòng 625 tới 659)</summary>
        public const int NGUYET_HOA_LV = 5; public const double NGUYET_HOA_NEED = 5;
        /// <summary>Chữ viên cần thứ k của công thức (lingshipeifang.lua OnUse): thuộc tính (hay "thuộc tính bất kỳ"), vị trí, cấp, số viên</summary>
        public static string PfNeedText(BqPf f, int k)
        {
            var r = f.NAttr(k) < 0 ? null : Jx2Attrs.Get(Js.Num(f.NAttr(k)));
            string a = r == null ? "Linh thạch (Khảm) thuộc tính bất kỳ" : Text(r, f.NLv(k), null);
            return $"{Js.Num(f.NCount(k))} viên {a} ({PfPosText(f.NPos(k))}, cấp {f.NLv(k)})";
        }
        /// <summary>Chữ viên tạo ra của công thức</summary>
        public static string PfMakeText(BqPf f)
        {
            var r = f.Attr < 0 ? null : Jx2Attrs.Get(Js.Num(f.Attr));
            return $"{(r == null ? "Linh thạch (Khảm) thuộc tính bất kỳ" : Text(r, f.Lv, null))} ({PfPosText(f.Pos)}, cấp {f.Lv})";
        }
        /// <summary>Vị trí theo tXqPos của lingshipeifang.lua: −1 vị trí tương ứng bất kỳ, 0..3 bốn ô, 4 vị trí tùy ý</summary>
        public static string PfPosText(int p) => p < 0 ? "vị trí tương ứng bất kỳ" : p >= 4 ? "vị trí tùy ý" : PART_NAME[p];

        /* ---------- Bảo Điển, túi ---------- */
        /// <summary>Bát Quái Bảo Điển 2/1/2639: Công Dã tặng khi chưa có (gongyeshijia.lua bagua_baodian); thẻ món là bảng tra bộ</summary>
        public const string BAO_DIEN = "bat_quai_bao_dien";
        /// <summary>Túi Bảo Thạch 2/1/2642 (item_billing/lingshibaoguo.lua), Vạn Bảo Các Vạn Bảo đồ 2/1/2643 (peifangsuiji.lua)</summary>
        public const string TUI_BAO_THACH = "tui_bao_thach", VAN_BAO_DO = "van_bao_do";
        /// <summary>Server chỉ phát Túi Bảo Thạch ở sự kiện, Võ Lâm Tôn Quý Bảo; Vạn Bảo đồ không có nguồn: bán ở Ngự Các [Đ]</summary>
        public const double TUI_BAO_THACH_XU = 30, VAN_BAO_DO_XU = 100;
        /// <summary>Túi Bảo Thạch: random(1, 1000) tới 249, 479, 709, 939, 989, 999 là cấp 1 tới 6, còn lại cấp 7</summary>
        public static readonly int[] TBT_CUT = { 249, 479, 709, 939, 989, 999 };
        /// <summary>Vạn Bảo đồ: random(1, 100) tới 50, 75, 95 là phối phương cấp 4, 5, 6, còn lại cấp 7</summary>
        public static readonly int[] VBD_CUT = { 50, 75, 95 };
        /// <summary>Cấp lượt theo cấp nhân vật của nguồn sư môn lần 5 (factiontasklink_temp.lua: dưới 30 cấp 1; dưới 40 1–2; dưới 50 1–3; dưới 60 1–4; dưới 80 1–5; tới 100 2–5)</summary>
        public static (int Lo, int Hi) SectPfSpan(double lvl) => lvl < 30 ? (1, 1) : lvl < 40 ? (1, 2) : lvl < 50 ? (1, 3) : lvl < 60 ? (1, 4) : lvl < 80 ? (1, 5) : lvl <= 100 ? (2, 5) : (0, 0);
        /// <summary>Lần trả việc sư môn trong ngày được phối phương (nCurDayTimes == 5)</summary>
        public const double SECT_PF_AT = 5;
        /// <summary>Cấp Linh thạch (Khảm) thưởng chiến trường Nhạn Môn Quan theo cấp nhân vật (sign_up_primary_npc.lua: tới 70 cấp 1–4; tới 80 1–5; tới 100 2–5)</summary>
        public static (int Lo, int Hi) BattleSpan(double lvl) => lvl <= 70 ? (1, 4) : lvl <= 80 ? (1, 5) : lvl <= 100 ? (2, 5) : (0, 0);
        /// <summary>
        /// Phối phương ở bảo rương Sát Thủ Đường (killer_hall_head.lua KH_LingShiPF_Award, dòng 324 tới 365): tỉ lệ gốc theo loại rương (Hương chủ 30,
        /// Phó Đường chủ 50, Lý Đại Chủy 100, chỉ số theo SatThu.HC, PDC, LDC)
        /// </summary>
        public static readonly double[] STD_PF_P = { 0, 30, 50, 100 };
        /// <summary>
        /// Phần trăm được 1 phối phương khi mở rương loại type, opened là số rương đã mở trong đợt trước rương này (KH_TASK_OPEN_BOX_TIME đọc trước
        /// khi cộng): dưới 7 luôn được (nhánh else của server không gieo); 7 tới 11 còn ⌊p·2/3⌋, 12 tới 17 ⌊p/2⌋, từ 18 ⌊p/4⌋, so với random(1, 100)
        /// </summary>
        public static double StdPfP(int type, double opened)
        {
            double p = type >= 1 && type < STD_PF_P.Length ? STD_PF_P[type] : 0;
            return opened < 7 ? 100 : opened <= 11 ? Math.Floor(p * 2 / 3) : opened <= 17 ? Math.Floor(p / 2) : Math.Floor(p / 4);
        }
        /// <summary>Cấp phối phương Sát Thủ Đường theo cấp nhân vật: dưới 80 cấp 1–5, từ 80 cấp 2–5 (KH_LingShiPF_Award)</summary>
        public static (int Lo, int Hi) StdPfSpan(double lvl) => lvl < 80 ? (1, 5) : (2, 5);
        /// <summary>
        /// Vòng Thái Hư từ cây Bồ Đề (cây Thái Hư Bát Nhã của JX2, chủ dự án chốt 26/12/2026; online/plant): Bồ Đề Bình Dân (Bát Nhã nhỏ) 70% vào
        /// nhánh A rồi 1% một Vòng Ly; Bồ Đề Rụng Vàng (Bát Nhã Đa Mật) 5% một Vòng Ly, 0,5% một Vòng Chấn, hai lần gieo độc lập
        /// </summary>
        public const double TREE_SMALL_A = 0.7, TREE_SMALL_LI = 0.01, TREE_BIG_LI = 0.05, TREE_BIG_ZHEN = 0.005;

        /* ---------- Món hàng vòng 3, 4 ---------- */
        /// <summary>
        /// Ô atlas jx2goods của vòng 3, 4 (gen_goods.py BQ34_FIRST_CELL, ô cố định 433 tới 439): 433 Bát Quái Bảo Điển (coll_067), 434 Thiên Cơ đồ và
        /// Vạn Bảo đồ (神兵锻图碎片), 435 Xích Thiết Tinh (赤铁砂); món khác dùng lại ô đã có: Nguyên Thạch và Thiên Cơ Toàn tranh nguyên thạch thấp,
        /// trung, cao của Linh Thạch Nguyên Thạch (356 tới 358), Nguyệt Hoa ormeta_006 (375), Túi Bảo Thạch coll_038 (417), tấm phối phương 配方技能书 (372)
        /// </summary>
        public const int CELL34 = 433, CELL_NT = 356, CELL_NGUYET_HOA = 375, CELL_TUI = 417, CELL_PF = 372;
        /// <summary>Món hàng cố định vòng 3, 4 (tên, lời dẫn other.txt của server, bỏ thẻ màu; ghép vào ItemLooks.GOODS_LOOKS)</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS34 = BuildLooks34();
        static Dictionary<string, GoodsLook> BuildLooks34()
        {
            var d = new Dictionary<string, GoodsLook>
            {
                // other.txt dòng 1106, 1025
                [XICH_THIET] = new GoodsLook { Name = "Xích Thiết Tinh", Kind = "Thần bí", Desc = "Tinh hoa của sắt là vật thêm vào tốt nhất (là vật thêm vào, giá trị 500).", Art = "jx2goods:" + (CELL34 + 2), Quality = 2 },
                [NGUYET_HOA] = new GoodsLook { Name = "Nguyệt Hoa", Kind = "Thần bí", Desc = "Đá tích tụ ánh trăng mà thành trong truyền thuyết. Làm vật thêm vào giá trị là 300, tối đa là 10000.", Art = "jx2goods:" + CELL_NGUYET_HOA, Quality = 3 },
                // other.txt dòng 1102, 1103
                [THIEN_CO_TOAN] = new GoodsLook { Name = "Thiên Cơ Toàn", Kind = "Thần bí", Desc = "Làm từ đá Nữ Oa dùng để lấy Linh Thạch trên trang bị Bát Quái, đặt vào cột Nguyên Thạch để sử dụng.", Art = "jx2goods:" + (CELL_NT + 2), Quality = 4 },
                [THIEN_CO_DO] = new GoodsLook { Name = "Thiên Cơ đồ", Kind = "Thần bí", Desc = "Trên đó vẽ bản đồ thiết kế trang bị Bát Quái, mỗi vị trí khảm nạm đều được nói rất tường tận.", Art = "jx2goods:" + (CELL34 + 1), Quality = 3 },
                // other.txt dòng 1037, 1040, 1078
                [BAO_DIEN] = new GoodsLook { Name = "Bát Quái Bảo Điển", Kind = "Thần bí", Desc = "Ghi chép về linh thạch, sổ tay giải thích về hệ thống bộ Bát Quái, chuột phải sử dụng.", Art = "jx2goods:" + CELL34, Quality = 2 },
                [TUI_BAO_THACH] = new GoodsLook { Name = "Túi Bảo Thạch", Kind = "Thần bí", Desc = "Túi rất lớn, bên trong chứa nhiều đá quý.", Art = "jx2goods:" + CELL_TUI, Quality = 3 },
                [VAN_BAO_DO] = new GoodsLook { Name = "Vạn Bảo Các Vạn Bảo đồ", Kind = "Thần bí", Desc = "Danh Bảo Đồ trong Vạn Bảo Các, có ghi lại Linh Thạch phối phương.", Art = "jx2goods:" + (CELL34 + 1), Quality = 4 },
            };
            // Thiên, Địa, Nhân Nguyên Thạch (other.txt dòng 1026 tới 1034): tranh nguyên thạch thấp, trung, cao theo phẩm
            string[] nhom = { "Thiên", "Địa", "Nhân" }, pham = { "Hạ", "Trung", "Thượng" }, cap = { "sơ cấp", "trung cấp", "cao cấp" };
            for (int i = 0; i < 9; i++)
                d[RAW_ID[i]] = new GoodsLook
                {
                    Name = $"{nhom[i / 3]} Nguyên Thạch ({pham[i % 3]})", Kind = "Thần bí",
                    Desc = $"Viên đá không chứa linh khí, có thể chứa thuộc tính linh khí {cap[i % 3]}, dùng để hút thuộc tính linh khí dòng {i / 3 + 1} của trang bị.",
                    Art = "jx2goods:" + (CELL_NT + i % 3), Quality = 2 + i % 3,
                };
            return d;
        }
        /// <summary>Thẻ tấm phối phương pp_&lt;P&gt;: tên theo cấp và vị trí của viên tạo ra (game tự đặt, client không có bảng tên 2/21) [Đ], lời dẫn là công thức</summary>
        static GoodsLook PfLook(int k)
        {
            var f = PF[k];
            return new GoodsLook
            {
                Name = $"Linh thạch (Khảm) phối phương cấp {f.Lv} ({PfPosText(f.Pos)})", Kind = "Phối phương",
                Desc = "Ghi chép công thức hợp thành Linh thạch (Khảm) thời Thượng cổ Phong Thần lưu truyền.", Art = "jx2goods:" + CELL_PF, Quality = Math.Max(1, Math.Min(4, f.Q + 1)),
            };
        }
        /// <summary>Chữ công thức của tấm (dòng công dụng): các viên cần và viên tạo ra</summary>
        public static string PfText(BqPf f)
        {
            var l = new List<string>(); for (int k = 0; k < f.NeedN; k++) l.Add(PfNeedText(f, k));
            return string.Join(", ", l) + " → " + PfMakeText(f);
        }
    }
}
