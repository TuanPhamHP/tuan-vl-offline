// Bố trí Tiểu Thế Giới bản 2: kiểu dữ liệu của Pack2/bo-tri.json (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 4) và các phép tính
// thuần mà map, màn khu dùng (tên tệp tòa theo dáng, luật hiện ô ruộng, điểm trong vùng, phủ màn, chen người theo y, chữ trên biển).
// Không tham chiếu UnityEngine để test đọc thẳng tệp trên đĩa bằng dotnet test.
using System;
using System.Collections.Generic;
using LacKiem.Save;
using Newtonsoft.Json.Linq;

namespace LacKiem.Present
{
    /// <summary>Một vật rời: tranh T, chân ở (X, Y) trên khung 2688 × 1328, rộng W (hay cao H với Lõi); xếp sẵn từ sau ra trước</summary>
    public sealed class TtgVat
    {
        /// <summary>Tên tranh (tòa có dáng thì là gốc, cộng _1, _2, _3); "loi" là Lõi</summary>
        public string T;
        public double X, Y, W, H;
        /// <summary>Lật ngang</summary>
        public bool Lat;
        /// <summary>Chỉ hiện từ cỡ đảo này (mặc định 1)</summary>
        public int Co = 1;
        /// <summary>Tòa có 3 dáng theo cấp</summary>
        public bool Toa;
        /// <summary>Biển quảng cáo: khóa trong quang_cao (0 là không phải biển có chữ)</summary>
        public int Qc;
        public bool LaLoi => T == "loi";
    }

    /// <summary>Một ô ruộng: số thứ tự N (1..60), chân ô (X, Y) rộng W, chân cây (CayX, CayY)</summary>
    public sealed class TtgO
    {
        public int N;
        public double X, Y, W, CayX, CayY;
    }

    /// <summary>Map tổng của một cỡ đảo: hệ số người Z, vật rời, ô ruộng</summary>
    public sealed class TtgMap
    {
        public int Co;
        public double Z;
        public TtgVat[] Vat;
        public TtgO[] Ruong;
    }

    /// <summary>Một khu: vùng bấm, nhãn trên map; màn khu: vật, điểm đứng, ruộng (Linh điền)</summary>
    public sealed class TtgKhu
    {
        public string Id, Ten, Mau;
        /// <summary>Chữ trên nút vàng; null là khu không có màn tính năng</summary>
        public string Nut;
        /// <summary>Đa giác vùng bấm trên map (tọa độ khung)</summary>
        public (double X, double Y)[] Vung;
        public (double X, double Y) Nhan;
        public int MoTuCo;
        /// <summary>Hệ số cỡ người, thú trong màn khu</summary>
        public double Z;
        public TtgVat[] Vat;
        public (double X, double Y)[] ChoDung;
        /// <summary>Ô ruộng (chỉ Linh điền), rỗng ở khu khác</summary>
        public TtgO[] Ruong;
    }

    /// <summary>Một vai trong thoại: tranh gốc và chiều cao (0 là cây đứng yên)</summary>
    public sealed class TtgVai
    {
        public string Id, Tranh;
        public double Cao;
    }

    /// <summary>Đồ nghề của một việc (mục 6): điểm cầm trên tranh đồ, lật ngang, cao so với thân, góc xoay (độ, ngược kim đồng hồ)</summary>
    public sealed class TtgDoNghe
    {
        public string Id;
        public double NamX, NamY, Cao, Xoay;
        public bool Lat;
    }

    /// <summary>Câu biển quảng cáo: To viết trên biển, Nho hiện khi bấm</summary>
    public sealed class TtgQuangCao
    {
        public int So;
        public string To, Nho;
    }

    /// <summary>Trạng thái hiện của một ô ruộng trên map hay màn Linh điền</summary>
    public enum TtgOHien { An, Mo, Khoa }

    public sealed class TtgBoTri
    {
        /// <summary>Khung thiết kế (2688 × 1328)</summary>
        public double KhungW, KhungH;
        /// <summary>Map theo cỡ, chỉ số 1..3 (phần tử 0 bỏ trống)</summary>
        public TtgMap[] Map;
        public TtgKhu[] Khu;
        public Dictionary<string, TtgVai> Vai = new Dictionary<string, TtgVai>();
        /// <summary>Điểm nắm tay của loài linh thú trên khung lam (tỉ lệ rộng, cao từ góc trái trên)</summary>
        public Dictionary<string, (double X, double Y)> NamTay = new Dictionary<string, (double X, double Y)>();
        public Dictionary<string, TtgDoNghe> DoNghe = new Dictionary<string, TtgDoNghe>();
        /// <summary>Ô viết chữ của từng loại biển: trái, trên, phải, dưới (tỉ lệ từ góc trái trên của tranh)</summary>
        public Dictionary<string, (double L, double T, double R, double B)> OChu = new Dictionary<string, (double L, double T, double R, double B)>();
        public Dictionary<int, TtgQuangCao> QuangCao = new Dictionary<int, TtgQuangCao>();

        /* ---------- Đọc ---------- */

        public static TtgBoTri Parse(string json)
        {
            var r = (JObject)Json.ParseTree(json);
            var b = new TtgBoTri();
            var k = (JArray)r["khung"]; b.KhungW = (double)k[0]; b.KhungH = (double)k[1];
            var maps = (JObject)r["map"];
            int maxCo = 0; foreach (var p in maps.Properties()) maxCo = Math.Max(maxCo, int.Parse(p.Name));
            b.Map = new TtgMap[maxCo + 1];
            foreach (var p in maps.Properties())
            {
                int co = int.Parse(p.Name); var m = (JObject)p.Value;
                b.Map[co] = new TtgMap { Co = co, Z = (double)m["z"], Vat = Vats(m["vat"]), Ruong = Ruongs(m["ruong"]) };
            }
            var khu = new List<TtgKhu>();
            foreach (JObject o in (JArray)r["khu"])
            {
                var vung = new List<(double, double)>(); foreach (var pt in (JArray)o["vung"]) vung.Add(Pt(pt));
                var cho = new List<(double, double)>(); foreach (var pt in (JArray)o["cho_dung"]) cho.Add(Pt(pt));
                khu.Add(new TtgKhu
                {
                    Id = (string)o["id"], Ten = (string)o["ten"], Mau = (string)o["mau"], Nut = (string)o["nut"], Vung = vung.ToArray(), Nhan = Pt(o["nhan"]),
                    MoTuCo = o["mo_tu_co"] != null ? (int)o["mo_tu_co"] : 1, Z = (double)o["z"], Vat = Vats(o["vat"]), ChoDung = cho.ToArray(), Ruong = Ruongs(o["ruong"]),
                });
            }
            b.Khu = khu.ToArray();
            foreach (var p in ((JObject)r["vai"]).Properties())
                b.Vai[p.Name] = new TtgVai { Id = p.Name, Tranh = (string)p.Value["tranh"], Cao = (double)p.Value["cao"] };
            foreach (var p in ((JObject)r["nam_tay"]).Properties()) b.NamTay[p.Name] = Pt(p.Value);
            foreach (var p in ((JObject)r["do_nghe"]).Properties())
            {
                var v = (JObject)p.Value; var nam = Pt(v["nam"]);
                b.DoNghe[p.Name] = new TtgDoNghe { Id = p.Name, NamX = nam.X, NamY = nam.Y, Lat = Num(v["lat"]) != 0, Cao = Num(v["cao"]), Xoay = Num(v["xoay"]) };
            }
            foreach (var p in ((JObject)r["o_chu"]).Properties())
            {
                var a = (JArray)p.Value; b.OChu[p.Name] = ((double)a[0], (double)a[1], (double)a[2], (double)a[3]);
            }
            foreach (var p in ((JObject)r["quang_cao"]).Properties())
            {
                int so = int.Parse(p.Name); b.QuangCao[so] = new TtgQuangCao { So = so, To = (string)p.Value["to"], Nho = (string)p.Value["nho"] };
            }
            return b;
        }

        static double Num(JToken t) => t == null || t.Type == JTokenType.Null ? 0 : (double)t;
        static (double X, double Y) Pt(JToken t) => ((double)t[0], (double)t[1]);

        static TtgVat[] Vats(JToken t)
        {
            var l = new List<TtgVat>();
            if (t is JArray a)
                foreach (JObject o in a)
                    l.Add(new TtgVat
                    {
                        T = (string)o["t"], X = Num(o["x"]), Y = Num(o["y"]), W = Num(o["w"]), H = Num(o["h"]), Lat = Num(o["lat"]) != 0,
                        Co = o["co"] != null ? (int)o["co"] : 1, Toa = Num(o["toa"]) != 0, Qc = o["qc"] != null ? (int)o["qc"] : 0,
                    });
            return l.ToArray();
        }

        static TtgO[] Ruongs(JToken t)
        {
            var l = new List<TtgO>();
            if (t is JArray a)
                foreach (JArray o in a)
                    l.Add(new TtgO { N = (int)o[0], X = (double)o[1], Y = (double)o[2], W = (double)o[3], CayX = (double)o[4], CayY = (double)o[5] });
            return l.ToArray();
        }

        /* ---------- Tra ---------- */

        /// <summary>Map của cỡ đảo (kẹp trong 1..3)</summary>
        public TtgMap MapOf(int co) => Map[Math.Max(1, Math.Min(Map.Length - 1, co))];

        /// <summary>Khu theo id; không có thì null</summary>
        public TtgKhu KhuOf(string id) { foreach (var k in Khu) if (k.Id == id) return k; return null; }

        /// <summary>Vật hiện ở cỡ đảo co, giữ thứ tự mảng (đã xếp từ sau ra trước)</summary>
        public static List<TtgVat> VatTheoCo(TtgVat[] vat, int co)
        {
            var l = new List<TtgVat>(vat.Length);
            foreach (var v in vat) if (v.Co <= co) l.Add(v);
            return l;
        }

        /// <summary>Hệ số bề rộng tòa theo dáng 1, 2, 3</summary>
        public static readonly double[] K_DANG = { 0.82, 0.92, 1 };

        /// <summary>Tên tệp tranh của vật: tòa có dáng thì cộng _&lt;dáng&gt;, Lõi thì loi_&lt;cảnh&gt; (01..12), còn lại đúng T</summary>
        public static string TenTep(TtgVat v, int dang, int canh = 1)
        {
            if (v.LaLoi) return TenLoi(canh);
            return v.Toa ? v.T + "_" + Math.Max(1, Math.Min(3, dang)) : v.T;
        }

        /// <summary>Bề rộng vẽ của vật (đơn vị khung): tòa có dáng nhân K_DANG</summary>
        public static double Rong(TtgVat v, int dang) => v.Toa ? v.W * K_DANG[Math.Max(1, Math.Min(3, dang)) - 1] : v.W;

        /// <summary>Tranh Lõi theo cảnh 1..12</summary>
        public static string TenLoi(int canh) => "loi_" + Math.Max(1, Math.Min(12, canh)).ToString("00");

        /// <summary>
        /// Luật hiện ô ruộng (như cong-cu/xem-bo-tri.html): ô thứ n hiện mở khi n ≤ số ô đã mở; hiện khóa khi nằm trong phần còn lại của luống
        /// đang mở dở hay trong luống kế tiếp (n ≤ trần(mở ÷ 6) × 6 + 6); xa hơn thì để đất trống
        /// </summary>
        public static TtgOHien OHien(int n, int mo)
        {
            if (n <= mo) return TtgOHien.Mo;
            return n <= (mo + 5) / 6 * 6 + 6 ? TtgOHien.Khoa : TtgOHien.An;
        }

        /// <summary>Điểm (x, y) nằm trong đa giác (quét tia)</summary>
        public static bool TrongVung((double X, double Y)[] vung, double x, double y)
        {
            bool inside = false;
            for (int i = 0, j = vung.Length - 1; i < vung.Length; j = i++)
            {
                var a = vung[i]; var b = vung[j];
                if ((a.Y > y) != (b.Y > y) && x < (b.X - a.X) * (y - a.Y) / (b.Y - a.Y) + a.X) inside = !inside;
            }
            return inside;
        }

        /// <summary>Khu bấm được tại điểm (x, y) của khung ở cỡ đảo co (vùng chứa điểm, đã mở theo cỡ); không có thì null</summary>
        public TtgKhu KhuTai(double x, double y, int co)
        {
            foreach (var k in Khu) if (k.MoTuCo <= co && TrongVung(k.Vung, x, y)) return k;
            return null;
        }

        /// <summary>Tỉ lệ phóng để khung phủ kín màn (mức zoom 1): max(rộng màn ÷ rộng khung, cao màn ÷ cao khung)</summary>
        public double PhuMan(double manW, double manH) => Math.Max(manW / KhungW, manH / KhungH);

        /// <summary>Kẹp độ dịch một chiều để khung đã phóng (cỡ len) không hở mép màn (cỡ man): dịch trong [man − len; 0]</summary>
        public static double KepDich(double dich, double len, double man) => len <= man ? (man - len) / 2 : Math.Max(man - len, Math.Min(0, dich));

        /// <summary>Tên tệp của một vai ở một khung: cư dân, khách, thú nhỏ "_0"/"_1"; linh thú "_dung", "_di_0", "_di_1", "_lam", "_luoi"; cây đúng tên tranh</summary>
        public static string TenTepVai(TtgVai v, string khung = null)
        {
            if (v.Cao <= 0) return v.Tranh;
            bool hai = v.Tranh.StartsWith("cudan_") || v.Tranh.StartsWith("thu_") || v.Tranh == "khach";
            if (hai) return v.Tranh + "_" + (khung == "1" || khung == "di_1" ? "1" : "0");
            return v.Tranh + "_" + (khung ?? "dung");
        }

        /* ---------- Chen người theo y ---------- */

        /// <summary>
        /// Chỗ chen một người có chân ở y vào danh sách vật đã xếp (chân y tăng dần là từ sau ra trước): đứng sau mọi vật có chân thấp hơn
        /// mình trên màn, tức trả về chỉ số đầu tiên sau đó mọi vật đều có chân lớn hơn y (tìm từ cuối như xem-bo-tri.html)
        /// </summary>
        public static int ChoChen(IReadOnlyList<double> chanY, double y)
        {
            int i = chanY.Count;
            while (i > 0 && chanY[i - 1] > y) i--;
            return i;
        }

        /* ---------- Chữ trên biển ---------- */

        /// <summary>Giãn dòng chữ biển (mục 9)</summary>
        public const double GIAN_DONG = 1.22;
        /// <summary>Phần bề rộng, chiều cao ô chữ được dùng</summary>
        public const double CHU_RONG = 0.94, CHU_CAO = 0.96;

        /// <summary>
        /// Chia câu thành các dòng và chọn cỡ chữ lớn nhất còn vừa ô w × h: không ngắt giữa một chữ, các dòng dài gần đều nhau. do(chuỗi)
        /// trả bề rộng của chuỗi ở cỡ chữ 1 (chữ phóng theo cỡ). Thử mọi số dòng, mỗi số dòng chia sao cho dòng dài nhất ngắn nhất, rồi lấy
        /// cách cho cỡ chữ to nhất trong giới hạn [coMin; coMax].
        /// </summary>
        public static (string[] dong, double co) ChuBien(string cau, double w, double h, Func<string, double> rongO1, double coMin = 8, double coMax = 63)
        {
            var tu = (cau ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (tu.Length == 0) return (new string[0], coMin);
            string[] tot = null; double coTot = -1;
            for (int n = 1; n <= tu.Length; n++)
            {
                var (dong, dai) = ChiaDeu(tu, n, rongO1);
                double co = Math.Min(w * CHU_RONG / Math.Max(1e-6, dai), h * CHU_CAO / (n * GIAN_DONG));
                co = Math.Min(coMax, co);
                if (co > coTot + 1e-9) { coTot = co; tot = dong; }
            }
            return (tot, Math.Max(coMin, Math.Floor(coTot)));
        }

        /// <summary>Chia các chữ thành đúng n dòng sao cho dòng dài nhất ngắn nhất (quy hoạch động); trả các dòng và độ dài dòng dài nhất ở cỡ 1</summary>
        public static (string[] dong, double dai) ChiaDeu(string[] tu, int n, Func<string, double> rongO1)
        {
            int m = tu.Length; n = Math.Max(1, Math.Min(n, m));
            var rong = new double[m + 1, m + 1];
            for (int i = 0; i < m; i++) for (int j = i + 1; j <= m; j++) rong[i, j] = rongO1(string.Join(" ", tu, i, j - i));
            // f[k, j]: dòng dài nhất nhỏ nhất khi xếp j chữ đầu vào k dòng
            var f = new double[n + 1, m + 1]; var cat = new int[n + 1, m + 1];
            for (int k = 0; k <= n; k++) for (int j = 0; j <= m; j++) f[k, j] = double.MaxValue;
            f[0, 0] = 0;
            for (int k = 1; k <= n; k++)
                for (int j = k; j <= m; j++)
                    for (int i = k - 1; i < j; i++)
                    {
                        if (f[k - 1, i] == double.MaxValue) continue;
                        double v = Math.Max(f[k - 1, i], rong[i, j]);
                        if (v < f[k, j]) { f[k, j] = v; cat[k, j] = i; }
                    }
            var dong = new string[n]; int e = m;
            for (int k = n; k >= 1; k--) { int s = cat[k, e]; dong[k - 1] = string.Join(" ", tu, s, e - s); e = s; }
            return (dong, f[n, m]);
        }
    }
}
