// Linh Thạch Bát Quái (灵石·八卦) của JX2, vòng 1 và 2 (docs/thiet-ke/bat-quai.md; tra cứu research/linh-thach-bat-quai của jx2-combat-formula).
// Viên đá khảm (Linh Thạch 2/18 của JX2) gọi là "Linh thạch (Khảm)" để khỏi lẫn với tiền linh thạch (chủ dự án chốt 31/12/2026; từ 27/12/2026 gọi là
// Hào Thạch); món khác giữ tên server.
// Trang bị linh khí là phôi Thiên Địa Huyền Hoàng linh khí 120 (equip_shop.lua g_tBaguaItem) và 119 (chủ dự án chốt 27/12/2026) bán ở Ngự Các. Khảm đủ ba viên, tổng linh khí
// bằng giới hạn thì thành món Bát Quái; thứ tự Âm (linh khí chẵn), Dương (lẻ) của ba hào ra quẻ; Thần Du Chân Nhân kích hoạt; mỗi cặp món Bát
// Quái đã kích hoạt đang mặc cho thêm một dòng quẻ kép. Bảng 137 dòng, cấp tối thiểu, 64 quẻ kép ở BatQuaiData.cs (Tools/Jx2Gen/gen_batquai.py);
// luật chạy ở Sim/Game.BatQuai.cs, dòng quẻ kép cộng ở Chars.CalcStats.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một dòng lingshiattr.txt: mã dòng, ô, cấp tối thiểu của viên, linh khí thấp, cao theo cấp 1..7, tỉ trọng đổi chỉ định theo cấp (null là không đổi được)</summary>
    public sealed class HtRow
    {
        public readonly int Id, Part, MinLv;
        public readonly double[] LkMin, LkMax, W;
        public HtRow(int id, int part, int minLv, double[] lkMin, double[] lkMax, double[] w) { Id = id; Part = part; MinLv = minLv; LkMin = lkMin; LkMax = lkMax; W = w; }
        /// <summary>Viên có cấp n</summary>
        public bool Has(int n) => n >= 1 && n <= 7 && LkMax[n - 1] > 0;
    }

    public static partial class BatQuai
    {
        /// <summary>Vai NPC: Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu; 空空和尚.lua) kích hoạt; Công Dã (Tương Dương, Dương Châu, Đại Lý; gongyeshijia.lua) tặng Tụ Linh Đỉnh</summary>
        public const string ROLE_TD = "thandu", ROLE_CD = "congda";
        /// <summary>NPC của hệ (thêm sau, không nhận thư sư môn để chuỗi ngẫu nhiên của sim giữ như trước)</summary>
        public static bool IsNpc(NpcDef n) => n != null && (n.Role == ROLE_TD || n.Role == ROLE_CD);
        /// <summary>
        /// Số hào của món Bát Quái; linh khí của phôi Thiên Địa Huyền Hoàng (equip_shop.lua: nEquipLingqi = 120) và của phôi lẻ 119 (chủ dự án chốt
        /// 27/12/2026, server không bán phôi lẻ [Đ]); cấp mở mục kích hoạt ở Thần Du Chân Nhân
        /// </summary>
        public const int HAO = 3;
        public const double LK_PHOI = 120, LK_PHOI_LE = 119, ACT_LVL = 70;
        /// <summary>
        /// Đồ Bát Quái [Vô] (chủ dự án chốt 02/01/2027, server không có [Đ]): linh khí 240, bốn ô khảm, phẩm Thần binh, ngoại công, nội công, ngoại
        /// phòng, nội phòng gốc gấp VO_K món Thiên Địa Huyền Hoàng cùng mẫu (chủ dự án: cao hơn 20–25%), hình như món Linh khí; Ngự Các mục Linh Khí
        /// 5.000 linh thạch (VO_XU xu). Đồ [Vô] không có quẻ, không ghép quẻ kép, không vào bộ của bảng ba_gua_suit: mặc đủ bốn món [Vô] ở đầu, áo,
        /// vũ khí, quần, mỗi món đủ bốn viên và đầy 240 linh khí, thì tới Thần Du Chân Nhân tạo bộ [Vô], đặt tên và chọn VO_LINES dòng quẻ kép trong
        /// cả 64 dòng ở cấp 8 cho cả bộ (Item.Bs, S = VO_SET); mặc đủ bốn món cùng bộ thì ba dòng có tác dụng
        /// </summary>
        public const double LK_VO = 240, VO_K = 1.22, VO_XU = 2500;
        public const int HAO_VO = 4, VO_LINES = 3;
        /// <summary>Món là đồ [Vô] (giới hạn linh khí 240)</summary>
        public static bool IsVo(Item it) => it?.Lk == LK_VO;
        /// <summary>Chữ đứng trước tên đồ [Vô] (Items.ItemName, thẻ Ngự Các)</summary>
        public const string VO_PRE = "[Vô] ";
        /// <summary>Số ô khảm của món: đồ [Vô] bốn, món linh khí khác ba</summary>
        public static int HaoMax(Item it) => IsVo(it) ? HAO_VO : HAO;
        /// <summary>Đồ [Vô] đủ bốn viên và linh khí đầy 240: vào được bộ [Vô]</summary>
        public static bool VoFull(Item it) => IsVo(it) && HaoN(it) >= HAO_VO && LkSum(it) == LK_VO;
        /// <summary>
        /// Cấp 8 (chủ dự án chốt 02/01/2027, server chỉ tới cấp 7 [Đ]): viên Linh thạch (Khảm) cấp 8 và dòng quẻ kép tự chọn của đồ [Vô] lấy mức cao
        /// nhất của cấp 7 nhân LV8_K, luôn tối đa. Viên cấp 8 chỉ ra từ Túi Linh thạch tự chọn cấp 8: chọn được mọi dòng của cả bốn ô, linh khí tự
        /// chọn LK8_MIN tới LK8_MAX, chỉ khảm vào đồ [Vô]
        /// </summary>
        public const int LV8 = 8;
        public const double LV8_K = 1.3, LK8_MIN = 50, LK8_MAX = 80;
        /// <summary>
        /// Trần trị số JX2 ở cấp 8 theo mã dòng (chủ dự án chốt 02/01/2027): Tốc độ xuất chiêu (371) tối đa 30%, thay cho 33 của cấp 7 nhân 1,3. Thêm
        /// dòng cần giới hạn thì thêm mục vào bảng
        /// </summary>
        public static readonly Dictionary<int, double> LV8_CAP = new Dictionary<int, double> { [371] = 30 };
        /// <summary>
        /// Vị trí thêm cho viên cấp 8 (Túi Linh thạch tự chọn cấp 8; chủ dự án chốt 02/01/2027) [Đ]: mã dòng item_attribute → vị trí khảm được thêm
        /// và trị số cố định của viên (đơn vị của Range, áp cho mọi hiệu ứng của dòng; 0 là theo công thức cấp 8). Công kích 15% (389: công kích
        /// ngoại công lẫn nội công cùng tăng, ngoài bảng lingshiattr) và Nội công % (369, bảng chỉ có ở vũ khí, cấp 8 ra 20%) ở Y phục, Hạ y. Không
        /// vào viên cấp 1 tới 7 và Tụ Linh Đỉnh
        /// </summary>
        public static readonly Dictionary<int, (int[] Parts, double V)> TC8_EXTRA = new Dictionary<int, (int[], double)>
        {
            [389] = (new[] { 1, 3 }, 15), [369] = (new[] { 1, 3 }, 0),
        };
        /// <summary>
        /// Bộ [Vô] (chủ dự án chốt 02/01/2027): tạo bộ tốn VO_SET_MK Thần Mộc và VO_SET_MK Tử Kim Bát Quái; bộ đang mặc đổi ba dòng tốn VO_RE_MK mỗi
        /// thứ; chỉ đổi tên thì miễn phí; tách bộ miễn phí, không mất món
        /// </summary>
        public const double VO_SET_MK = 40, VO_RE_MK = 10;
        /// <summary>Mã bộ (BqSuit.S) của bộ [Vô], ngoài dải mã của ba_gua_suit</summary>
        public const double VO_SET = -1;
        /// <summary>Tên bộ [Vô] sau khi gộp khoảng trắng: từ VO_NAME_MIN tới VO_NAME_MAX ký tự như tên Nga Mi</summary>
        public const int VO_NAME_MIN = 2, VO_NAME_MAX = 16;
        /// <summary>Món thuộc một bộ [Vô]</summary>
        public static bool IsVoSet(Item it) => it?.Bs != null && it.Bs.S == VO_SET;
        /// <summary>Tên bốn ô theo lời NPC server (Mão, Y phục, Vũ khí, Hạ y); ô của lingshiattr: 0 đầu, 1 áo, 2 vũ khí, 3 quần</summary>
        public static readonly string[] PART_NAME = { "Mão", "Y phục", "Vũ khí", "Hạ y" };
        public static readonly string[] PART_SLOT = { "helm", "armor", "weapon", "pants" };
        public static int PartOf(string slot) => slot == "helm" ? 0 : slot == "armor" ? 1 : slot == "weapon" ? 2 : slot == "pants" ? 3 : -1;

        /* ---------- Quẻ ---------- */
        /// <summary>Tám quẻ theo thứ tự mã Lạc Thư của engine (1 Khảm, 2 Khôn, 3 Chấn, 4 Tốn, 6 Càn, 7 Đoài, 8 Cấn, 9 Ly; 5 là Thái Cực, không có quẻ)</summary>
        public static readonly string[] GUA_NAME = { "Khảm", "Khôn", "Chấn", "Tốn", "Càn", "Đoài", "Cấn", "Ly" };
        public static readonly string[] GUA_SYM = { "☵", "☷", "☳", "☴", "☰", "☱", "☶", "☲" };
        public static readonly int[] GUA_CODE = { 1, 2, 3, 4, 6, 7, 8, 9 };
        public const int KAN = 0, KUN = 1, ZHEN = 2, XUN = 3, QIAN = 4, DUI = 5, GEN = 6, LI = 7;
        /// <summary>Âm, Dương ba hào của từng quẻ (engine 0x7c086a, Bảo Điển tGuaWei): bit 0 là hào 1 (viên khảm trước, dưới cùng), bit đặt là Dương</summary>
        static readonly int[] GUA_BITS = { 0b010, 0b000, 0b001, 0b110, 0b111, 0b011, 0b100, 0b101 };
        public static bool Yang(double lk) => ((long)Math.Round(lk) & 1) == 1;
        /// <summary>Âm, Dương hào k (0..2) của quẻ g</summary>
        public static bool GuaYang(int g, int k) => (GUA_BITS[g] >> k & 1) == 1;
        public static string GuaText(int g) => g < 0 || g > 7 ? "" : GUA_SYM[g] + " " + GUA_NAME[g];

        /// <summary>Món là trang bị linh khí (có giới hạn linh khí)</summary>
        public static bool Is(Item it) => it?.Lk > 0;
        public static int HaoN(Item it) => it?.Hao?.Count ?? 0;
        /// <summary>Tổng linh khí các hào đã khảm (linh khí hiện có, item+0xa8 của engine)</summary>
        public static double LkSum(Item it) { double s = 0; if (it?.Hao != null) foreach (var h in it.Hao) s += h.Lk; return s; }
        /// <summary>Quẻ của món (0..7 theo GUA_NAME): đủ ba hào và linh khí hiện có bằng giới hạn (engine 0x74ee24); −1 là chưa thành món Bát Quái</summary>
        public static int Gua(Item it)
        {
            // Đồ [Vô] không có quẻ (dòng quẻ kép đến từ bộ [Vô])
            if (IsVo(it)) return -1;
            if (!Is(it) || HaoN(it) < HAO || LkSum(it) != it.Lk) return -1;
            int b = 0; for (int k = 0; k < HAO; k++) if (Yang(it.Hao[k].Lk)) b |= 1 << k;
            return Array.IndexOf(GUA_BITS, b);
        }
        /// <summary>Cấp quẻ: trung bình cấp các viên (ba viên, đồ [Vô] bốn viên), làm tròn xuống (engine 0x74ef3a); 0 khi chưa đủ hào</summary>
        public static int GuaLv(Item it)
        {
            int n = HaoMax(it); if (HaoN(it) < n) return 0;
            double s = 0; for (int k = 0; k < n; k++) s += it.Hao[k].L;
            return (int)Math.Floor(s / n);
        }
        /// <summary>Món đã thành trang bị Bát Quái: có quẻ, hay đồ [Vô] đủ bốn viên và đầy linh khí (rút viên chỉ bằng Thiên Cơ Toàn)</summary>
        public static bool IsBq(Item it) => Gua(it) >= 0 || VoFull(it);
        /// <summary>Món Bát Quái đã kích hoạt (góp quẻ kép)</summary>
        public static bool Active(Item it) => it?.Kh == true && Gua(it) >= 0;

        /* ---------- Kích hoạt (tBaguaNum, tWood của 空空和尚.lua) ---------- */
        /// <summary>
        /// Vật tiêu khi kích hoạt món linh khí lk quẻ g: số Vòng Thái Hư đúng quẻ, món phụ (Thần Mộc, Tử Kim Bát Quái) và số món phụ. Linh khí tới
        /// 60: Chấn, Tốn 1 Vòng, quẻ khác miễn phí; 61–79: Khảm, Khôn, Càn, Đoài 10, Chấn, Tốn 2, Cấn, Ly 3; 80–120: Khảm, Khôn, Càn, Đoài 10, Chấn,
        /// Tốn 9 kèm 5 Tử Kim, Cấn, Ly 9 kèm 5 Thần Mộc
        /// </summary>
        public static (double Vong, string Extra, double ExtraN) ActCost(double lk, int g)
        {
            bool cz = g == ZHEN || g == XUN, gl = g == GEN || g == LI;
            if (lk <= 60) return (cz ? 1 : 0, null, 0);
            if (lk < 80) return (cz ? 2 : gl ? 3 : 10, null, 0);
            return (cz || gl ? 9 : 10, cz ? TU_KIM : gl ? THAN_MOC : null, cz || gl ? 5 : 0);
        }

        /* ---------- Bảng dòng ---------- */
        static Dictionary<int, List<HtRow>> byId; static List<int> ids;
        static void Index()
        {
            if (byId != null) return;
            var d = new Dictionary<int, List<HtRow>>(); var l = new List<int>();
            foreach (var r in ROWS) { if (!d.TryGetValue(r.Id, out var x)) { d[r.Id] = x = new List<HtRow>(); l.Add(r.Id); } x.Add(r); }
            l.Sort(); ids = l; byId = d;
        }
        /// <summary>Dòng của mã id ở ô part; null khi không có</summary>
        public static HtRow Row(int id, int part) { Index(); if (byId.TryGetValue(id, out var l)) foreach (var r in l) if (r.Part == part) return r; return null; }
        /// <summary>Dòng đầu của mã id ở bất kỳ ô nào (viên cấp 8 khảm được dòng của ô khác); dòng riêng của viên cấp 8 (TC8_EXTRA) dựng tạm; null khi không có</summary>
        public static HtRow Row8(int id)
        {
            Index(); if (byId.TryGetValue(id, out var l) && l.Count > 0) return l[0];
            if (!TC8_EXTRA.TryGetValue(id, out var ex)) return null;
            if (!extra8.TryGetValue(id, out var r)) extra8[id] = r = new HtRow(id, ex.Parts[0], LV8, new double[7], new double[7], new double[7]);
            return r;
        }
        static readonly Dictionary<int, HtRow> extra8 = new Dictionary<int, HtRow>();
        /// <summary>
        /// Viên cấp 8 mã id đặt được ở ô part (chủ dự án chốt 02/01/2027): mã mà bảng lingshiattr chỉ có ở một ô (46 mã, như Tốc độ xuất chiêu chỉ ở
        /// mão, Ngoại công % chỉ ở vũ khí) thì chỉ ở đúng ô đó; mã có ở từ hai ô trở lên đặt được ở cả bốn ô
        /// </summary>
        public static bool Lv8Part(int id, int part)
        {
            if (TC8_EXTRA.TryGetValue(id, out var ex) && Array.IndexOf(ex.Parts, part) >= 0) return true;
            Index(); if (part < 0 || part >= PART_NAME.Length || !byId.TryGetValue(id, out var l) || l.Count == 0) return false;
            int only = l[0].Part; foreach (var x in l) if (x.Part != only) return true;
            return part == only;
        }
        /// <summary>Ô duy nhất của mã id khi bảng chỉ có nó ở một ô; −1 khi mã có ở nhiều ô (viên cấp 8 đặt ở ô nào cũng được) hay không có</summary>
        public static int Lv8Only(int id)
        {
            int n = 0, one = -1; for (int p = 0; p < PART_NAME.Length; p++) if (Lv8Part(id, p)) { n++; one = p; }
            if (TC8_EXTRA.ContainsKey(id)) return n == 1 ? one : -1;
            Index(); if (!byId.TryGetValue(id, out var l) || l.Count == 0) return -1;
            foreach (var x in l) if (x.Part != l[0].Part) return -1;
            return l[0].Part;
        }
        /// <summary>Tên các vị trí viên cấp 8 mã id khảm được, nối bằng dấu phẩy (báo lý do ở túi cấp 8)</summary>
        public static string Lv8Where(int id)
        {
            var r = new List<string>(); for (int p = 0; p < PART_NAME.Length; p++) if (Lv8Part(id, p)) r.Add(PART_NAME[p]);
            return r.Count > 0 ? string.Join(", ", r) : "khác";
        }
        /// <summary>Mã dòng chọn được ở Túi Linh thạch tự chọn cấp 8 cho ô part: mã có dòng thuộc tính tra được và đặt được ở ô đó (Lv8Part), tăng dần</summary>
        public static List<int> Tc8Ids(int part)
        {
            Index(); var r = new List<int>(); foreach (var id in ids) if (Lv8Part(id, part) && Jx2Attrs.Get(Js.Num(id)) != null) r.Add(id);
            foreach (var kv in TC8_EXTRA) if (Lv8Part(kv.Key, part) && Jx2Attrs.Get(Js.Num(kv.Key)) != null && !r.Contains(kv.Key)) r.Add(kv.Key);
            r.Sort(); return r;
        }
        /// <summary>Cấp tối thiểu của mã dòng (cột "Phạm vi đẳng cấp" của item_attribute; không ghi là 1)</summary>
        public static int MinLv(int id) => MIN_LV.TryGetValue(id, out var m) ? m : 1;
        public static int MinLv(AttrRow r) => r != null && int.TryParse(r.Id, out var id) ? MinLv(id) : 1;

        /// <summary>
        /// Khoảng trị số JX2 (đã chia 10) của hiệu ứng i của dòng r ở cấp n, như script/item/lingshipeifang.lua với m là cấp tối thiểu: dòng cố
        /// định a + b·(n − m); cấp n = m từ a/2 tới a; cấp n > m từ a + b·(n − m − 1) + 1 tới a + b·(n − m) (mức tăng b bằng 1 thì chỉ một số)
        /// </summary>
        public static (double Lo, double Hi) Range(AttrRow r, int i, int n)
        {
            if (r == null || r.Magics[i] == null) return (0, 0);
            // Cấp 8: mức cao nhất cấp 7 nhân LV8_K, một số (viên cấp 8, dòng tự chọn của đồ [Vô])
            if (n >= LV8)
            {
                if (int.TryParse(r.Id, out var xid) && TC8_EXTRA.TryGetValue(xid, out var ex) && ex.V > 0) return (ex.V, ex.V);
                double v8 = Js.Round(Range(r, i, LV8 - 1).Hi * LV8_K);
                if (int.TryParse(r.Id, out var rid) && LV8_CAP.TryGetValue(rid, out var cap)) v8 = Math.Min(v8, cap);
                return (v8, v8);
            }
            double a = r.As[i] / 10, b = r.Bs[i] / 10; int m = MinLv(r);
            if (r.Flag == 1) { double v = a + b * (n - m); return (v, v); }
            if (n <= m) return (Math.Floor(a / 2), a);
            if (b == 1) { double v = a + b * (n - m); return (v, v); }
            return (a + b * (n - m - 1) + 1, a + b * (n - m));
        }
        /// <summary>Trị số JX2 của hiệu ứng i ở cấp n với lần lăn roll (0..1), làm tròn như JX2 (số nguyên)</summary>
        public static double Raw(AttrRow r, int i, int n, double roll)
        {
            var (lo, hi) = Range(r, i, n);
            return Js.Round(lo + (hi - lo) * Math.Max(0, Math.Min(1, roll)));
        }

        /// <summary>
        /// Loại hiệu ứng game chưa có trong Jx2Attrs.MAGIC mà Kim Xà, châu đã quy theo engine: tấn công phạm vi (thời gian hỗ trợ tấn công, phòng
        /// thủ đã vào Jx2Attrs.MAGIC ngày 31/12/2026)
        /// </summary>
        static readonly Dictionary<string, string> ALIAS = new Dictionary<string, string>
        {
            ["state_spatter"] = "spatter",
        };
        /// <summary>
        /// Hiệu ứng có tác dụng của dòng r cấp n lăn roll, theo khóa chỉ số của game (lưu vào Item.Affix khi khảm; quẻ kép tính mỗi lần): trị số
        /// JX2 (Raw) nhân hệ số của loại hiệu ứng (Jx2Attrs.MAGIC), khóa phần trăm chia thêm 100, như Kim Xà, châu, Đá quý. Dòng kích hoạt khi
        /// đánh trúng đi qua Jx2Attrs.Line ở cấp tương đối n − m + 1 trên món cấp 70 (cách quy của dòng đồ thường) [Đ]. Hiệu ứng game chưa có thì
        /// bỏ (thẻ đồ in theo lời gốc kèm "chưa có tác dụng")
        /// </summary>
        public static List<Affix> Live(AttrRow r, int n, double roll)
        {
            var res = new List<Affix>(); if (r == null) return res;
            for (int i = 0; i < 3; i++)
            {
                if (r.Magics[i] == null) continue;
                var key = Jx2Attrs.KeyAt(r, i);
                if (key != null && key.StartsWith("proc_", StringComparison.Ordinal))
                {
                    foreach (var a in Jx2Attrs.Line(r, Math.Max(1, n - MinLv(r) + 1), roll, LK_LVL))
                        if ((int)(a.I ?? 0) == i) { if (PROC_RAW.Contains(key)) a.V = ProcRawV(r, i, n, roll, key); res.Add(a); }
                    continue;
                }
                if (key == null && r.Trig == 0 && ALIAS.TryGetValue(r.Magics[i], out var al)) key = al;
                if (key == null || !Jx2Attrs.CURVE.TryGetValue(key, out var d)) continue;
                double m = Jx2Attrs.MagicKey(r.Magics[i], out _, out var mk) ? mk : 1;
                double v = Raw(r, i, n, roll) * m;
                v = d.Pct ? Math.Round(v / 100, 4) : Js.Round(v);
                res.Add(new Affix { K = key, V = v, J = r.Id, L = n, I = i > 0 ? i : (double?)null });
            }
            return res;
        }
        /// <summary>Cấp món dùng để quy dòng kích hoạt khi đánh trúng (phôi Thiên Địa Huyền Hoàng cấp 70)</summary>
        public const double LK_LVL = 70;
        /// <summary>
        /// Dòng kích hoạt phần trăm lên đối phương (giảm phòng, giảm công) lấy đúng trị số của viên như chữ in trên viên (chủ dự án báo 02/01/2027:
        /// viên vũ khí "nội phòng đối phương −15%" khảm vào chỉ còn 11,3% vì quy theo đường cong dòng đồ cấp 70)
        /// </summary>
        public static readonly HashSet<string> PROC_RAW = new HashSet<string>
        {
            "proc_pdefdown", "proc_mdefdown", "proc_pdefrdown", "proc_mdefrdown", "proc_defdown", "proc_atkdown",
            // Trừ điểm phòng (353, 354): viên cấp 8 in −130 mà quy theo cấp tương đối của dòng đồ chỉ còn −115 (chủ dự án báo 03/01/2027)
            "proc_pdefptdown", "proc_mdefptdown",
        };
        /// <summary>Trị số của dòng kích hoạt PROC_RAW khóa key, hiệu ứng i của viên cấp n lần lăn roll: trị số JX2 của viên, khóa phần trăm chia 100</summary>
        public static double ProcRawV(AttrRow r, int i, int n, double roll, string key)
        {
            double v = Raw(r, i, n, roll);
            return key != null && Jx2Attrs.CURVE.TryGetValue(key, out var d) && d.Pct ? Math.Round(v / 100, 4) : v;
        }
        /// <summary>
        /// Tính lại dòng PROC_RAW của các viên đã khảm trên món (hào it.Hao, dòng bộ [Vô] it.Bs) theo ProcRawV; trả số dòng đã đổi. Save khảm trước
        /// 02/01/2027 lưu trị quy theo đường cong, trừ điểm phòng khảm trước 03/01/2027 lưu trị theo cấp tương đối, nên nạp lại một lần (Game.FixOld)
        /// </summary>
        public static int FixProcRaw(Item it)
        {
            int n = 0; if (it == null) return 0;
            void Fix(List<Affix> affs, List<HaoSlot> hs)
            {
                if (affs == null || hs == null) return;
                foreach (var a in affs)
                {
                    if (a?.K == null || !PROC_RAW.Contains(a.K)) continue;
                    var h = hs.Find(x => x.J == a.J && x.L == (a.L ?? 0)); var r = h != null ? Jx2Attrs.Get(a.J) : null; if (r == null) continue;
                    double v = ProcRawV(r, (int)(a.I ?? 0), (int)(a.L ?? 1), h.R, a.K); if (v != a.V) { a.V = v; n++; }
                }
            }
            Fix(it.Affix, it.Hao); Fix(it.Bs?.A, it.Bs?.L);
            return n;
        }

        /// <summary>
        /// Chữ một dòng Linh thạch (Khảm) cấp n theo lời gốc của bảng: /1, /2, /3 thay bằng trị số JX2 (roll null là khoảng của viên chưa khảm "lo-hi");
        /// /t là số giây hiệu quả. Dòng không có hiệu ứng nào game đã có thì thêm "(chưa có tác dụng)" khi dead
        /// </summary>
        public static string Text(AttrRow r, int n, double? roll, bool dead = false)
        {
            if (r == null) return "";
            string s = (r.Desc ?? r.Magic).Replace("<enter>", " ");
            for (int i = 0; i < 3; i++)
            {
                string ph = "/" + (i + 1); int at = s.IndexOf(ph, StringComparison.Ordinal); if (at < 0) continue;
                var (lo, hi) = Range(r, i, n);
                string v = roll != null ? Js.Num(Raw(r, i, n, roll.Value)) : lo == hi ? Js.Num(lo) : Js.Num(lo) + "-" + Js.Num(hi);
                if (at > 0 && char.IsLetter(s[at - 1])) v = " " + v;
                s = s.Substring(0, at) + v + s.Substring(at + ph.Length);
            }
            s = s.Replace("/t", Js.Fixed(Jx2Attrs.DurAt(r, Math.Max(1, n - MinLv(r) + 1)), 1).Replace('.', ',').Replace(",0", "") + " ").Replace("  ", " ").Trim();
            return dead ? s + " (chưa có tác dụng)" : s;
        }
        /// <summary>Dòng r có ít nhất một hiệu ứng game đã có</summary>
        public static bool Alive(AttrRow r, int n) => Live(r, n, 0.5).Count > 0;

        /* ---------- Quẻ kép (twin_diagram) ---------- */
        /// <summary>Lần lăn của dòng quẻ kép: engine gieo lại mỗi lần tính đồ, game lấy giữa khoảng để chỉ số không nhảy khi đổi đồ [Đ]</summary>
        public const double TWIN_ROLL = 0.5;
        static readonly Affix[][] twinLive = new Affix[8 * 8 * 8][];
        static readonly Affix[] NONE = new Affix[0];
        /// <summary>Mã dòng quẻ kép cho món quẻ g khi mặc cùng món quẻ h (engine 0x7c094e: ngoại là quẻ món nhận)</summary>
        public static int TwinId(int g, int h) => g < 0 || h < 0 || g > 7 || h > 7 ? 0 : TWIN[g, h];
        /// <summary>
        /// Hiệu ứng có tác dụng của dòng quẻ kép (món quẻ g nhận, món kia quẻ h, cấp lv 1..7): dựng một lần mỗi bộ ba, CalcStats đọc không cấp
        /// phát. Cấp dưới cấp tối thiểu của dòng (Hút huyết miễn dịch chỉ có ở cấp 7…) thì không có dòng [Đ]
        /// </summary>
        public static Affix[] TwinLive(int g, int h, int lv)
        {
            if (g < 0 || h < 0 || g > 7 || h > 7 || lv < 1) return NONE;
            lv = Math.Min(7, lv); int k = (g * 8 + h) * 8 + lv;
            if (twinLive[k] == null)
            {
                var r = Jx2Attrs.Get(Js.Num(TWIN[g, h]));
                twinLive[k] = r == null || lv < MinLv(r) ? NONE : Live(r, lv, TWIN_ROLL).ToArray();
            }
            return twinLive[k];
        }
        /// <summary>Bỏ bộ đệm dựng từ bảng thuộc tính (dòng quẻ kép, viên, thẻ món; Jx2Attrs nạp lại bảng thì gọi)</summary>
        public static void Reset() { for (int i = 0; i < twinLive.Length; i++) twinLive[i] = null; for (int i = 0; i < twin8.Length; i++) twin8[i] = null; stones.Clear(); dyn.Clear(); }
        static readonly Affix[][] twin8 = new Affix[64][];
        /// <summary>Mã dòng tự chọn của bộ [Vô] (HaoSlot.P của dòng bộ): quẻ món nhận × 8 + quẻ món kia, như ô TWIN[g, h]</summary>
        public static int TwinCode(int g, int h) => g * 8 + h;
        /// <summary>
        /// Dòng quẻ kép mã code (TwinCode) chọn được cho bộ [Vô]: mã 0..63, dòng thuộc tính tra được và có ít nhất một hiệu ứng game đã có ở cấp 8
        /// (dòng chưa có tác dụng không cho chọn, tránh tốn Vòng vô ích) [Đ]
        /// </summary>
        public static bool TwinOk(int code) => code >= 0 && code < 64 && TWIN[code / 8, code % 8] > 0 && TwinLive8(code).Length > 0;
        /// <summary>Hiệu ứng có tác dụng của dòng quẻ kép mã code ở cấp 8 (dòng tự chọn của bộ [Vô]); dựng một lần, dùng chung, đừng sửa phần tử</summary>
        public static Affix[] TwinLive8(int code)
        {
            if (code < 0 || code >= 64) return NONE;
            if (twin8[code] == null) { var r = Jx2Attrs.Get(Js.Num(TWIN[code / 8, code % 8])); twin8[code] = r == null ? NONE : Live(r, LV8, 1).ToArray(); }
            return twin8[code];
        }
        /// <summary>Cấp dòng quẻ kép của cặp: trung bình cấp quẻ hai món, làm tròn xuống (engine 0x76ac90)</summary>
        public static int TwinLv(int lvA, int lvB) => (lvA + lvB) / 2;

        /* ---------- Linh thạch (Khảm) trong hành trang ---------- */
        /// <summary>Tiền tố khóa c.Mats của Linh thạch (Khảm): ht_&lt;mã dòng&gt;_&lt;ô&gt;_&lt;cấp&gt;_&lt;linh khí&gt;; viên xếp chồng, trị số gieo lúc khảm [Đ]</summary>
        public const string HT = "ht_";
        public static string StoneKey(int id, int part, int lv, double lk) => HT + id + "_" + part + "_" + lv + "_" + Js.Num(lk);
        /// <summary>Một viên theo khóa: mã dòng, ô, cấp, linh khí, dòng lingshiattr và dòng thuộc tính</summary>
        public sealed class Stone { public int Id, Part, Lv; public double Lk; public HtRow Row; public AttrRow Attr; public bool Yang => BatQuai.Yang(Lk); }
        static readonly Dictionary<string, Stone> stones = new Dictionary<string, Stone>();
        /// <summary>Viên theo khóa món hàng (bỏ tiền tố khóa k_); null khi không phải Linh thạch (Khảm) hợp lệ</summary>
        public static Stone StoneOf(string key)
        {
            if (key == null) return null;
            if (key.StartsWith(Shops.LOCK, StringComparison.Ordinal)) key = key.Substring(Shops.LOCK.Length);
            if (!key.StartsWith(HT, StringComparison.Ordinal)) return null;
            if (stones.TryGetValue(key, out var s)) return s;
            var p = key.Substring(HT.Length).Split('_');
            if (p.Length == 4 && int.TryParse(p[0], out var id) && int.TryParse(p[1], out var part) && int.TryParse(p[2], out var lv) && double.TryParse(p[3], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var lk))
            {
                // Viên cấp 8: mọi dòng của cả bốn ô vào ô chọn, linh khí LK8_MIN..LK8_MAX; Row là dòng đầu của mã (có thể của ô khác)
                var row = lv == LV8 ? Row8(id) : Row(id, part);
                bool ok = lv == LV8 ? Lv8Part(id, part) && lk >= LK8_MIN && lk <= LK8_MAX && lk == Math.Floor(lk) : row?.Has(lv) == true;
                if (row != null && ok) s = new Stone { Id = id, Part = part, Lv = lv, Lk = lk, Row = row, Attr = Jx2Attrs.Get(p[0]) };
            }
            return stones[key] = s;
        }
        public static bool IsStone(string id) => StoneOf(id) != null;
        /// <summary>Khóa (không tiền tố khóa) các Linh thạch (Khảm) đang có trong c.Mats, cấp cao trước rồi theo ô, mã dòng, linh khí</summary>
        public static List<string> BagOwned(JsMap<double> mats)
        {
            var r = new List<string>(); if (mats == null) return r;
            foreach (var kv in mats)
            {
                if (!(kv.Value >= 1)) continue;
                string k = kv.Key.StartsWith(Shops.LOCK, StringComparison.Ordinal) ? kv.Key.Substring(Shops.LOCK.Length) : kv.Key;
                if (k.StartsWith(HT, StringComparison.Ordinal) && StoneOf(k) != null && !r.Contains(k)) r.Add(k);
            }
            r.Sort((a, b) =>
            {
                var x = StoneOf(a); var y = StoneOf(b);
                int c = y.Lv.CompareTo(x.Lv); if (c != 0) return c;
                c = x.Part.CompareTo(y.Part); if (c != 0) return c;
                c = x.Id.CompareTo(y.Id); return c != 0 ? c : x.Lk.CompareTo(y.Lk);
            });
            return r;
        }

        /* ---------- Tụ Linh Đỉnh (script/item/jubaoping.lua, lib/lingshi_head.lua) ---------- */
        /// <summary>Tụ Linh Đỉnh 2/0/1022: Công Dã tặng khi chưa có (gongyeshijia.lua dòng 24 tới 26); lượt Linh thạch (Khảm) cấp 1..7 ở c.Mats tld_lt_&lt;cấp&gt; (task 2321–2327)</summary>
        public const string DINH = "tu_linh_dinh";
        public static string DinhKey(int lv) => "tld_lt_" + lv;
        /// <summary>Nâng lượt (jubaoping.lua dòng 538 tới 572): 3 lượt cấp 1 ra 1 cấp 2, 3 cấp 2 ra 1 cấp 3, 5 cấp 3 ra 1 cấp 4, 5 cấp 4 ra 1 cấp 5</summary>
        public static readonly double[] UP_NEED = { 0, 3, 3, 5, 5 };
        /// <summary>Đổi chỉ định chỉ tới cấp 5 (zhiding_lingshi); giá là cấp × tỉ trọng của dòng ở cấp đó lượt cùng cấp</summary>
        public const int PICK_MAX = 5;
        public static double PickCost(HtRow r, int lv) => r?.W == null || lv < 1 || lv > PICK_MAX || !r.Has(lv) || lv < r.MinLv ? 0 : lv * r.W[lv - 1];
        /// <summary>Các mã dòng (tăng dần) có cấp tối thiểu tới lv: lấy ngẫu nhiên chọn đều trong số này rồi chọn đều một ô của mã (ls_AddRandomLingShi)</summary>
        public static List<int> IdsUpTo(int lv)
        {
            Index(); var r = new List<int>();
            foreach (var id in ids) { int m = 8; foreach (var x in byId[id]) m = Math.Min(m, x.MinLv); if (m <= lv) r.Add(id); }
            return r;
        }
        /// <summary>Các dòng (ô) của mã id có cấp lv</summary>
        public static List<HtRow> RowsOf(int id, int lv) { Index(); var r = new List<HtRow>(); if (byId.TryGetValue(id, out var l)) foreach (var x in l) if (x.Has(lv)) r.Add(x); return r; }
        /// <summary>Các dòng ở ô part đổi chỉ định được ở cấp lv, theo thứ tự bảng</summary>
        public static List<HtRow> Pickable(int part, int lv) { var r = new List<HtRow>(); foreach (var x in ROWS) if (x.Part == part && PickCost(x, lv) > 0) r.Add(x); return r; }
        /// <summary>
        /// Món bỏ vào đỉnh ở thẻ Tụ Linh Đỉnh (khối "Bỏ vào đỉnh", theo thứ tự hiện; dùng qua Game.UseGoodsN như nút Dùng của món): Linh Thạch Nguyên
        /// Thạch cấp 1 tới 7 và Linh Thạch bao cấp 7 mỗi món 1 lượt Linh thạch (Khảm) đúng cấp, Túi Bảo Thạch 1 lượt Linh thạch (Khảm) cấp ngẫu nhiên, Vạn Bảo đồ 1 lượt
        /// phối phương cấp ngẫu nhiên. Linh thạch (Khảm) đã lấy ra bỏ lại bằng Game.BqPut, BqPutLv (game thêm, jubaoping.lua không có) [Đ]
        /// </summary>
        public static readonly string[] DINH_SRC =
        {
            LatVat.Nt(1), LatVat.Nt(2), LatVat.Nt(3), LatVat.Nt(4), LatVat.Nt(5), LatVat.Nt(6), LatVat.Nt(7), BAO7, TUI_BAO_THACH, VAN_BAO_DO,
        };
        /// <summary>Lý do không bỏ Linh thạch (Khảm) khóa vào đỉnh: viên lấy ra từ đỉnh luôn không khóa, bỏ viên khóa vào rồi lấy ra là gỡ khóa [Đ]</summary>
        public const string PUT_LOCKED = "Linh thạch (Khảm) khóa không bỏ vào đỉnh được.";
        /// <summary>
        /// Dòng nhắc nguồn khi chưa có món nào để bỏ vào đỉnh, theo dữ liệu: Linh Thạch Nguyên Thạch có trong bảng Bảo Rương Thiên Âm Tinh Lực của Địa
        /// Huyền Cung (DiaHuyenCungCardsGen "DHC_jingli") và bảo rương Boss Đại Hoàng Kim Lương Sơn (HoangKimGen.A, B); Ngự Các bán Linh Thạch bao cấp 7,
        /// Túi Bảo Thạch, Vạn Bảo đồ; chiến trường Nhạn Môn Quan, việc sư môn lần thứ 5 mỗi ngày cộng lượt thẳng vào đỉnh (mục 2.12 của bat-quai.md).
        /// BatQuaiTests.NguonDinh giữ câu này khớp dữ liệu
        /// </summary>
        public const string DINH_SRC_HINT = "Linh Thạch Nguyên Thạch rơi từ Bảo Rương Thiên Âm Tinh Lực ở Địa Huyền Cung và bảo rương Boss Đại Hoàng Kim Lương Sơn. "
            + "Ngự Các bán Linh Thạch bao cấp 7, Túi Bảo Thạch, Vạn Bảo Các Vạn Bảo đồ. Chiến trường Nhạn Môn Quan và việc sư môn lần thứ 5 mỗi ngày cộng lượt thẳng vào đỉnh.";

        /* ---------- Món hàng ---------- */
        /// <summary>Linh Thạch bao cấp 7 (2/1/30305, Ngự Các ib.txt dòng 50, 888 Xu): dùng thì cộng 1 lượt cấp 7 vào Tụ Linh Đỉnh</summary>
        public const string BAO7 = "lt_bao_7";
        public const double BAO7_XU = 888;
        /// <summary>
        /// Túi Linh thạch tự chọn cấp 1 tới 7 (chủ dự án chốt 31/12/2026, server không có [Đ]): mở ở thẻ túi trong Túi đồ, chọn thuộc tính (dòng có cấp
        /// tối thiểu tới cấp túi), vị trí và Âm hay Dương, nhận một viên Linh thạch (Khảm) đúng cấp vào hành trang; linh khí gieo trong khoảng của dòng ở
        /// cấp đó, đúng chẵn lẻ đã chọn. Bán ở Ngự Các mục Linh Khí, giá linh thạch TC_LST (Ngự Các khóa theo Shops.LSK_RATE); túi khóa thì viên khóa
        /// </summary>
        public static readonly string[] TC_BAG = { "tui_lt_tc_1", "tui_lt_tc_2", "tui_lt_tc_3", "tui_lt_tc_4", "tui_lt_tc_5", "tui_lt_tc_6", "tui_lt_tc_7" };
        public static readonly double[] TC_LST = { 3, 8, 25, 70, 150, 400, 750 };
        /// <summary>
        /// Túi Linh thạch tự chọn cấp 8 (chủ dự án chốt 02/01/2027, server không có [Đ]): 5.000 linh thạch (TC8_LST); mở ở thẻ túi trong Túi đồ, chọn
        /// vị trí viên, một dòng trong mọi dòng của cả bốn ô (Tc8Ids) và linh khí LK8_MIN..LK8_MAX, nhận một viên cấp 8 trị số tối đa (Game.BqTc8Open).
        /// Món riêng, không nằm trong TC_BAG
        /// </summary>
        public const string TC8 = "tui_lt_tc_8";
        public const double TC8_LST = 5000;
        /// <summary>Cấp của Túi Linh thạch tự chọn id (1 tới 7); 0 khi không phải</summary>
        public static int TcLv(string id) => id == null ? 0 : Array.IndexOf(TC_BAG, id) + 1;
        /// <summary>Dòng row ở cấp lv có viên Dương (linh khí lẻ) hay Âm (chẵn) không: khoảng linh khí của dòng ở cấp đó có số nguyên đúng chẵn lẻ</summary>
        public static bool LkCan(HtRow row, int lv, bool yang)
        {
            if (row == null || !row.Has(lv) || lv < row.MinLv) return false;
            double a = Math.Ceiling(row.LkMin[lv - 1]), b = Math.Floor(row.LkMax[lv - 1]);
            for (double x = a; x <= b && x <= a + 1; x++) if (Yang(x) == yang) return true;
            return false;
        }
        /// <summary>Các dòng chọn được ở Túi Linh thạch tự chọn cấp lv, vị trí part: mọi dòng của ô đó có cấp tối thiểu tới lv</summary>
        public static List<HtRow> TcRows(int part, int lv) { var r = new List<HtRow>(); foreach (var x in ROWS) if (x.Part == part && x.Has(lv) && lv >= x.MinLv) r.Add(x); return r; }
        /// <summary>Vòng Thái Hư Bát Quái theo quẻ (2/1/469–476: Càn 469, Khôn 470, Khảm 471, Đoài 472, Ly 473, Chấn 474, Cấn 475, Tốn 476)</summary>
        public static readonly string[] VONG = { "thai_hu_kan", "thai_hu_kun", "thai_hu_zhen", "thai_hu_xun", "thai_hu_qian", "thai_hu_dui", "thai_hu_gen", "thai_hu_li" };
        public static readonly int[] VONG_P = { 471, 470, 474, 476, 469, 472, 475, 473 };
        /// <summary>Thần Mộc Bát Quái 2/95/550 (Cấn, Ly linh khí 80+), Tử Kim Bát Quái 2/95/551 (Chấn, Tốn linh khí 80+)</summary>
        public const string THAN_MOC = "than_moc_bat_quai", TU_KIM = "tu_kim_bat_quai";
        /// <summary>
        /// Giá Ngự Các: server không bán Vòng Thái Hư, Thần Mộc, Tử Kim, phôi Thiên Địa Huyền Hoàng nên tự định (xu, 1 xu = 2 linh thạch) [Đ]; phôi giảm
        /// 70% từ 150 xu xuống 45 xu (chủ dự án chốt 31/12/2026)
        /// </summary>
        public const double VONG_XU = 10, MOC_KIM_XU = 20, PHOI_XU = 45;
        public static int VongOf(string id) => id == null ? -1 : Array.IndexOf(VONG, id);

        /// <summary>
        /// Phôi Thiên Địa Huyền Hoàng linh khí 120 (equip_shop.lua g_tBaguaItem; mẫu mũ, giáp, quần 85 cho nam, 87 cho nữ, game không có mẫu 86, 88):
        /// id món hàng ở Ngự Các, mẫu nam, mẫu nữ (null là chung), tên, lời dẫn mẫu
        /// </summary>
        public static readonly (string Id, string Male, string Female, string Name, string Desc)[] PHOI =
        {
            ("phoi_bq_helm", "103_85", "103_87", "Thiên Địa Huyền Hoàng Khôi", "Thiên địa Huyền Hoàng, vũ trụ hồng hoang, vạn vật biến hóa, khôi này cũng biến hóa ứng với Thiên Đạo, có sức mạnh vô hạn."),
            ("phoi_bq_armor", "100_85", "100_87", "Thiên Địa Huyền Hoàng Giáp", "Giáp này biến hóa ứng với Thiên Đạo, có sức mạnh vô biên."),
            ("phoi_bq_pants", "101_85", "101_87", "Thiên Địa Huyền Hoàng Trang", "Thiên Địa Huyền Hoàng, vạn vật biến hóa, trang bị được khảm linh khí của trời đất, uy lực vô song."),
            ("phoi_bq_0_17", "0_17", null, "Thiên Địa Huyền Hoàng Thủ", WPN_DESC), ("phoi_bq_2_39", "2_39", null, "Thiên Địa Huyền Hoàng Kiếm", WPN_DESC),
            ("phoi_bq_5_43", "5_43", null, "Thiên Địa Huyền Hoàng Côn", WPN_DESC), ("phoi_bq_1_56", "1_56", null, "Thiên Địa Huyền Hoàng Khí", WPN_DESC),
            ("phoi_bq_3_67", "3_67", null, "Thiên Địa Huyền Hoàng Dao", WPN_DESC), ("phoi_bq_10_78", "10_78", null, "Thiên Địa Huyền Hoàng Cầm", WPN_DESC),
            ("phoi_bq_9_89", "9_89", null, "Thiên Địa Huyền Hoàng Bút", WPN_DESC), ("phoi_bq_8_100", "8_100", null, "Thiên Địa Huyền Hoàng Trượng", WPN_DESC),
            ("phoi_bq_6_111", "6_111", null, "Thiên Địa Huyền Hoàng Thương", WPN_DESC), ("phoi_bq_4_122", "4_122", null, "Thiên Địa Huyền Hoàng Cung", WPN_DESC),
            ("phoi_bq_11_15", "11_15", null, "Thiên Địa Huyền Hoàng Trảo", WPN_DESC), ("phoi_bq_7_15", "7_15", null, "Thiên Địa Huyền Hoàng Nhẫn", WPN_DESC),
        };
        const string WPN_DESC = "Trời đất bao la, vạn vật biến hóa không ngừng, vật này có đủ năng lực để thích ứng với sự biến hóa của càn khôn.";
        /// <summary>
        /// Phôi linh khí 119 (chủ dự án chốt 27/12/2026, server không bán phôi lẻ [Đ]): 27 bộ Bát Quái bộ nào cũng cần ít nhất một quẻ lẻ (Càn, Khảm,
        /// Chấn, Cấn) mà phôi 120 chỉ ra quẻ chẵn. Cùng 15 mẫu, lời dẫn, icon, giá với phôi 120 cùng chỉ số, tên thêm "(linh khí 119)"; id "phoi_bq_le_" + đuôi id phôi 120
        /// </summary>
        public static readonly string[] PHOI_LE = PhoiLeIds();
        const string PHOI_PRE = "phoi_bq_", PHOI_LE_PRE = "phoi_bq_le_";
        static string[] PhoiLeIds() { var r = new string[PHOI.Length]; for (int i = 0; i < PHOI.Length; i++) r[i] = PHOI_LE_PRE + PHOI[i].Id.Substring(PHOI_PRE.Length); return r; }
        /// <summary>Đồ [Vô] bán ở Ngự Các (chủ dự án chốt 02/01/2027): cùng 15 mẫu với phôi 120, id "phoi_bq_vo_" + đuôi id phôi 120, linh khí LK_VO</summary>
        public static readonly string[] PHOI_VO = PhoiVoIds();
        const string PHOI_VO_PRE = "phoi_bq_vo_";
        static string[] PhoiVoIds() { var r = new string[PHOI.Length]; for (int i = 0; i < PHOI.Length; i++) r[i] = PHOI_VO_PRE + PHOI[i].Id.Substring(PHOI_PRE.Length); return r; }
        /// <summary>Chỉ số mẫu (trong PHOI) của phôi 120, phôi lẻ 119 hay đồ [Vô]; −1 khi không phải phôi</summary>
        public static int PhoiOf(string id)
        {
            if (id == null || !id.StartsWith(PHOI_PRE, StringComparison.Ordinal)) return -1;
            for (int i = 0; i < PHOI.Length; i++) if (PHOI[i].Id == id || PHOI_LE[i] == id || PHOI_VO[i] == id) return i;
            return -1;
        }
        public static bool IsPhoiVo(string id) => id != null && id.StartsWith(PHOI_VO_PRE, StringComparison.Ordinal) && Array.IndexOf(PHOI_VO, id) >= 0;
        public static bool IsPhoi(string id) => PhoiOf(id) >= 0;
        public static bool IsPhoiLe(string id) => id != null && id.StartsWith(PHOI_LE_PRE, StringComparison.Ordinal) && Array.IndexOf(PHOI_LE, id) >= 0;
        /// <summary>Giới hạn linh khí của món mua từ phôi id (119 hay 120); 0 khi không phải phôi</summary>
        public static double PhoiLk(string id) => IsPhoiVo(id) ? LK_VO : IsPhoiLe(id) ? LK_PHOI_LE : IsPhoi(id) ? LK_PHOI : 0;
        /// <summary>Mẫu của phôi theo giới tính nhân vật ("nu" lấy mẫu nữ khi có)</summary>
        public static string PhoiTpl(string id, string gender) { int i = PhoiOf(id); return i < 0 ? null : gender == "nu" && PHOI[i].Female != null ? PHOI[i].Female : PHOI[i].Male; }

        /// <summary>Ô atlas jx2goods đầu tiên của khối (gen_goods.py BQ_FIRST_CELL, ô cố định 400 tới 432): Linh thạch (Khảm) Âm 3 tranh, Dương 3 tranh, Tụ Linh Đỉnh, 8 Vòng Thái Hư, Thần Mộc, Tử Kim, Linh Thạch bao, 15 phôi (phôi 119 dùng chung ô của phôi 120)</summary>
        public const int CELL = 400;
        static int StoneCell(bool yang, int lv) => CELL + (yang ? 3 : 0) + (lv <= 3 ? 0 : lv <= 6 ? 1 : 2);
        static int Q(int lv) => lv <= 2 ? 1 : lv <= 4 ? 2 : lv <= 6 ? 3 : 4;

        /// <summary>Món hàng cố định: Tụ Linh Đỉnh, tám Vòng Thái Hư, Thần Mộc, Tử Kim, Linh Thạch bao cấp 7 (tên, lời dẫn server; ghép vào ItemLooks.GOODS_LOOKS)</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = BuildLooks();
        static Dictionary<string, GoodsLook> BuildLooks()
        {
            var d = new Dictionary<string, GoodsLook>
            {
                // quest.txt dòng 1402; câu trong ngoặc của server nói "Linh thạch", game gọi viên đá là Linh thạch (Khảm)
                [DINH] = new GoodsLook { Name = "Tụ Linh Đỉnh", Kind = "Thần bí", Desc = "Bảo đỉnh trong truyền thuyết được tiên nhân thượng cổ sử dụng, có thể dung nạp linh khí trên thế gian (dùng để lấy Linh thạch (Khảm) ngẫu nhiên).", Art = "jx2goods:" + (CELL + 6), Quality = 3 },
                // other.txt dòng 1472, 1473 (sửa "đất,có" và "Thần Du Trân Nhân")
                [THAN_MOC] = new GoodsLook { Name = "Thần Mộc Bát Quái", Kind = "Thần bí", Desc = "Thần Mộc Bát Quái Bàn bao hàm linh khí trời đất, có thể đến gặp Thần Du Chân Nhân kích hoạt Quái Vị chỉ định của trang bị Bát Quái.", Art = "jx2goods:" + (CELL + 15), Quality = 3 },
                [TU_KIM] = new GoodsLook { Name = "Tử Kim Bát Quái", Kind = "Thần bí", Desc = "Tử Kim Bát Quái Bàn bao hàm linh khí trời đất, có thể đến gặp Thần Du Chân Nhân kích hoạt Quái Vị chỉ định của trang bị Bát Quái.", Art = "jx2goods:" + (CELL + 16), Quality = 3 },
                // other.txt dòng 1665
                [BAO7] = new GoodsLook { Name = "Linh Thạch bao cấp 7", Kind = "Thần bí", Desc = "Hành trang chứa 1 mảnh Linh Thạch cấp 7 (chuột phải sử dụng, mở ra nhận được 1 Linh Thạch cấp 7 thêm vào Tụ Linh Đỉnh).", Art = "jx2goods:" + (CELL + 17), Quality = 4 },
            };
            // Túi Linh thạch tự chọn: tên, lời dẫn agent code đặt theo chủ dự án 31/12/2026, tranh dùng chung ô Linh Thạch bao của client
            for (int i = 0; i < TC_BAG.Length; i++)
                d[TC_BAG[i]] = new GoodsLook { Name = "Túi Linh thạch tự chọn cấp " + (i + 1), Kind = "Thần bí", Desc = $"Túi chứa 1 viên Linh thạch (Khảm) cấp {i + 1}.", Art = "jx2goods:" + (CELL + 17), Quality = Q(i + 1) };
            // Túi cấp 8: tên, lời dẫn agent code đặt theo chủ dự án 02/01/2027, tranh chung ô Linh Thạch bao
            d[TC8] = new GoodsLook { Name = "Túi Linh thạch tự chọn cấp 8", Kind = "Thần bí", Desc = "Túi chứa 1 viên Linh thạch (Khảm) cấp 8, tự chọn thuộc tính của mọi vị trí và linh khí.", Art = "jx2goods:" + (CELL + 17), Quality = 4 };
            for (int g = 0; g < 8; g++)
                d[VONG[g]] = new GoodsLook { Name = "Vòng Thái Hư Bát Quái - " + GUA_NAME[g], Kind = "Thần bí", Desc = "Pháp bảo của Cửu Thiên Huyền Nữ dùng trừ yêu diệt ma, chính giữa có chữ " + GUA_NAME[g] + ".", Art = "jx2goods:" + (CELL + 7 + g), Quality = 2 };
            return d;
        }
        public static bool IsGoods(string id) => id != null && (LOOKS.ContainsKey(id) || LOOKS34.ContainsKey(id));
        static readonly Dictionary<string, GoodsLook> dyn = new Dictionary<string, GoodsLook>();
        /// <summary>Thẻ món dựng theo khóa (ItemLooks.Goods gọi): Linh thạch (Khảm) (tên theo Âm, Dương và cấp; lời dẫn other.txt dòng 685 tới 690), phôi Thiên Địa Huyền Hoàng ở Ngự Các, tấm phối phương</summary>
        public static GoodsLook Look(string id)
        {
            if (id == null) return null;
            if (dyn.TryGetValue(id, out var g)) return g;
            var s = StoneOf(id); int pi = PhoiOf(id), pf = PfIdx(id);
            if (pf >= 0 && !id.StartsWith(Shops.LOCK, StringComparison.Ordinal)) g = PfLook(pf);
            else if (s != null && !id.StartsWith(Shops.LOCK, StringComparison.Ordinal))
                // Server ghi "chí âm" cả ở viên Dương (lỗi của bản Việt), game sửa thành "chí dương"
                g = new GoodsLook { Name = (s.Yang ? "Dương" : "Âm") + " Linh thạch (Khảm) cấp " + s.Lv, Kind = "Linh thạch (Khảm)", Desc = "Bảo thạch tụ tập linh khí chí " + (s.Yang ? "dương" : "âm") + " của tam giới, có thể mang lại năng lực rất lớn.", Art = "jx2goods:" + StoneCell(s.Yang, s.Lv), Quality = Q(s.Lv) };
            else if (pi >= 0)
                // Phôi 119 thêm "(linh khí 119)" sau tên để phân biệt ở Ngự Các (tên agent code đặt, chờ agent thiết kế: giao-dien/trang-bi.md mục 7);
                // đồ [Vô] thêm "[Vô] " trước tên, phẩm Thần binh, cùng icon
                g = new GoodsLook { Name = (IsPhoiVo(id) ? VO_PRE : "") + PHOI[pi].Name + (IsPhoiLe(id) ? $" (linh khí {Js.Grp(LK_PHOI_LE)})" : ""), Kind = "Trang bị linh khí", Desc = PHOI[pi].Desc, Art = "jx2goods:" + (CELL + 18 + pi), Quality = IsPhoiVo(id) ? 4 : 3 };
            return dyn[id] = g;
        }

        /// <summary>Bốn quẻ phôi có giới hạn linh khí lẻ (odd) hay chẵn ra được: "Càn, Khảm, Chấn, Cấn" hay "Khôn, Ly, Tốn, Đoài"</summary>
        static string PhoiGuaText(bool odd)
        {
            var r = new List<string>(4);
            foreach (int g in new[] { QIAN, KUN, KAN, LI, ZHEN, XUN, GEN, DUI }) if (GuaOdd(g) == odd) r.Add(GUA_NAME[g]);
            return string.Join(", ", r);
        }

        /// <summary>Dòng công dụng ở thẻ món (Shops.UseLine); null khi không phải món của hệ này</summary>
        public static string UseLine(string id)
        {
            if (id == DINH) return "Dùng ở Túi đồ: xem lượt Linh thạch (Khảm) theo cấp, lấy viên ngẫu nhiên, bỏ Linh Thạch Nguyên Thạch và Linh thạch (Khảm) không khóa vào đỉnh, đổi viên chọn thuộc tính (cấp 1 tới 5), nâng lượt cấp thấp lên cấp trên. Công Dã (Tương Dương, Dương Châu, Đại Lý) tặng một cái.";
            if (id == BAO7) return "Dùng: cộng 1 lượt Linh thạch (Khảm) cấp 7 vào Tụ Linh Đỉnh.";
            int tc = TcLv(id);
            if (tc > 0) return $"Mở ở thẻ túi trong Túi đồ: chọn thuộc tính, vị trí, Âm hay Dương, nhận 1 viên Linh thạch (Khảm) cấp {tc} vào hành trang để khảm. Túi khóa thì viên khóa.";
            if (id == TC8) return $"Mở ở thẻ túi trong Túi đồ: chọn vị trí, thuộc tính và linh khí {Js.Grp(LK8_MIN)} tới {Js.Grp(LK8_MAX)}, nhận 1 viên Linh thạch (Khảm) cấp 8 trị số tối đa. Thuộc tính vốn có ở nhiều vị trí đặt được ở cả bốn vị trí; thuộc tính chỉ có ở một vị trí (như Tốc độ xuất chiêu ở mão) chỉ ra đúng vị trí đó. Viên cấp 8 chỉ khảm vào trang bị [Vô]. Túi khóa thì viên khóa.";
            int v = VongOf(id);
            if (v >= 0) return $"Kích hoạt trang bị Bát Quái quẻ {GUA_NAME[v]} ở Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu), từ cấp {Js.Grp(ACT_LVL)}.";
            if (id == THAN_MOC) return "Kích hoạt trang bị Bát Quái quẻ Cấn, Ly có linh khí từ 80 ở Thần Du Chân Nhân: mỗi món 5 cái kèm 9 Vòng Thái Hư.";
            if (id == TU_KIM) return "Kích hoạt trang bị Bát Quái quẻ Chấn, Tốn có linh khí từ 80 ở Thần Du Chân Nhân: mỗi món 5 cái kèm 9 Vòng Thái Hư.";
            if (id == XICH_THIET || id == NGUYET_HOA) return $"Vật thêm vào khi hợp bộ, tách bộ Bát Quái và rút Linh thạch (Khảm) ở Công Dã: giá trị {Js.Grp(VALUE_ITEMS[ValueIdx(id)].Value)} mỗi món, tổng giá trị không quá {Js.Grp(VALUE_ITEMS[ValueIdx(id)].Max)} khi có món này." + (id == NGUYET_HOA ? $" Đổi ở Tụ Linh Đỉnh: {Js.Grp(NGUYET_HOA_NEED)} lượt Linh thạch (Khảm) cấp {NGUYET_HOA_LV} lấy 1 viên." : "");
            if (id == BAO_DIEN) return "Bảng tra 27 bộ Bát Quái: quẻ cần ở đầu, y phục, vũ khí, hạ y, khoảng linh khí và thuộc tính bộ. Công Dã tặng một quyển.";
            if (IsNguyenThach(id)) return $"Rút Linh thạch (Khảm) dòng {RawLine(id)} của trang bị ở Công Dã, tới cấp {RawMax(id)}; thành công thì viên thành Linh thạch (Khảm), trang bị mất. Bán ở Chủ tiệm tạp hóa.";
            if (id == THIEN_CO_TOAN) return "Lấy một Linh thạch (Khảm) khỏi trang bị Bát Quái ở Công Dã; trang bị mất, thêm Thiên Cơ đồ thì trang bị trở về chưa khảm.";
            if (id == THIEN_CO_DO) return "Vật thêm vào khi lấy Linh thạch (Khảm) bằng Thiên Cơ Toàn: giữ lại trang bị (trở về chưa khảm).";
            if (id == TUI_BAO_THACH) return "Dùng: cộng 1 lượt Linh thạch (Khảm) cấp 1 tới 7 vào Tụ Linh Đỉnh (cấp 1 tới 4 93,9%, cấp 5 5%, cấp 6 1%, cấp 7 0,1%).";
            if (id == VAN_BAO_DO) return "Dùng: cộng 1 lượt phối phương cấp 4 tới 7 vào Tụ Linh Đỉnh (cấp 4 50%, cấp 5 25%, cấp 6 20%, cấp 7 5%).";
            int pk = PfIdx(id);
            if (pk >= 0) return "Công thức: " + PfText(PF[pk]) + ". Hợp thành ở Công Dã.";
            if (IsPhoiVo(id))
                return $"Trang bị [Vô] linh khí {Js.Grp(LK_VO)}, bốn lỗ trống, phẩm Thần binh, chỉ số gốc gấp {Js.Num(VO_K).Replace('.', ',')} món Thiên Địa Huyền Hoàng. Khảm đủ bốn Linh thạch (Khảm) đúng vị trí, tổng linh khí bằng {Js.Grp(LK_VO)}, rồi tới Thần Du Chân Nhân chọn quẻ và ba dòng quẻ kép cấp 8. Khôi, giáp, trang theo giới tính nhân vật.";
            if (IsPhoi(id))
            {
                double lk = PhoiLk(id); bool odd = Yang(lk);
                return $"Trang bị linh khí {Js.Grp(lk)} ({(odd ? "lẻ" : "chẵn")}), ba lỗ trống. Khảm đủ ba Linh thạch (Khảm) đúng vị trí, tổng linh khí bằng {Js.Grp(lk)} thì thành trang bị Bát Quái quẻ {PhoiGuaText(odd)}. Mua xong vào hành trang; khôi, giáp, trang theo giới tính nhân vật.";
            }
            var s = StoneOf(id);
            if (s != null) return $"{Text(s.Attr, s.Lv, null, !Alive(s.Attr, s.Lv))}. Vị trí: {PART_NAME[s.Part]}. Cấp {s.Lv}, linh khí {Js.Num(s.Lk)} ({(s.Yang ? "Dương" : "Âm")}). Khảm vào trang bị linh khí ở thẻ món này.";
            return null;
        }
    }
}
