// Port của src/data/town.ts. Sim dùng BLDS, RAIL, ROADS, TOWN_ENTRY, TPROPS, isWall (mapgen.ts, char.ts); phần còn lại cho renderer.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    // BldKind: 'thap' | 'caooc' | 'ong' | 'ks' | 'nhamon' | 'chungcu' | 'dinh' | 'quan' | 'ga' | 'vo' | 'thap2'
    // Face: 'n' | 's' | 'e' | 'w'
    // Glyph: 'thuoc' | 'de' | 'tui' | 'sen' | 'rong' | 'ruou' | 'den'
    // Rect: [x0, y0, x1, y1] là double[4]

    public class Bld
    {
        public string Id;
        /// <summary>BldKind</summary>
        public string Kind;
        /// <summary>Rect</summary>
        public double[] R;
        /// <summary>Chiều cao thân, không tính đỉnh trang trí (bản 3D)</summary>
        public double H;
        /// <summary>Chiều cao ở 2,5D nếu khác `h`: nhà cao tầng nén lại vì mặt đứng hiện trọn lên màn hình (do-hoa-2-5d.md mục 6)</summary>
        public double? H25;
        /// <summary>Hướng mặt tiền (Face)</summary>
        public string Face;
        /// <summary>Biến thể màu, kiểu đỉnh</summary>
        public double V;
        /// <summary>Màu neon chính của tòa (lớp Cyber Tiên Hiệp, thanh-tri.md mục 4)</summary>
        public string Neon;
        /// <summary>Biển hiệu: chỉ dùng tên có trong tài liệu thiết kế; nhà không tên chỉ có hình biểu tượng</summary>
        public string Sign;
        public string Glyph;
        /// <summary>Ô không chặn trong vùng chiếm (lối đi xuyên, như cổng ga)</summary>
        public List<double[]> Open;
    }

    // PropKind: 'da' | 'tru' | 'den' | 'chau' | 'sap' | 'xe' | 'bang' | 'ghe' | 'sankhau'
    public class TownProp
    {
        public string Kind;
        public double X, Y, V;
        /// <summary>Ô chặn quanh vật: nửa cạnh theo ô (0 là không chặn, 0,5 là đúng ô của vật)</summary>
        public double B;
        /// <summary>Hướng quay mặt (radian, 0 là nhìn về nam)</summary>
        public double Ry;
    }

    public sealed class Circle { public double X, Y, R; }
    public sealed class TownGate { public double X, Y, Ry; }
    public sealed class RailDef { public double Y, H; public double[] Pillars; }

    /// <summary>
    /// Lạc Hà Trấn v2 (docs/thiet-ke/giao-dien/thanh-tri.md mục 3): đô thị linh thạch cao tầng 72 × 72 ô, không nước,
    /// gần như không cây. Bố cục viết bằng dữ liệu: sim (`genTown`) chặn ô theo vùng chiếm của công trình và vật; renderer 3D,
    /// 2D và minimap dựng hình từ cùng các danh sách này. Sửa trấn thì sửa ở đây, không sửa logic.
    ///
    /// Tọa độ theo ô, gốc ở góc trên trái, y hướng xuống (nam). Vùng chiếm [x0, y0, x1, y1): x1, y1 không tính.
    /// Chiều cao theo đơn vị thế giới (nhân vật cao khoảng 1,25): nhà thấp 1,5 mỗi tầng; nhà cao tầng vẽ dải cửa sổ dày hơn
    /// để đủ số tầng mà không quá cao (chủ dự án duyệt 16/12/2026).
    ///
    /// Máy quay nhìn chéo từ đông nam, nên nhà cao nhất nằm ở phía bắc và tây bắc; nhà nằm giữa máy quay và người chơi hay
    /// NPC thì renderer làm mờ quanh họ.
    /// </summary>
    public static class Town
    {
        public static readonly JsMap<string> NEON = new JsMap<string> { ["lam"] = "#5fd6ff", ["hong"] = "#ff5fd2", ["tim"] = "#b07bff", ["vang"] = "#ffc94d" };
        const string lam = "#5fd6ff", hong = "#ff5fd2", tim = "#b07bff", vang = "#ffc94d";

        static double[] R(double x0, double y0, double x1, double y1) => new[] { x0, y0, x1, y1 };

        /// <summary>{ id, kind, r, h, face, v, neon, ...o }: các trường của o là tham số có tên</summary>
        static Bld B(string id, string kind, double[] r, double h, string face, double v, string neon, double? h25 = null, string sign = null, string glyph = null, List<double[]> open = null) =>
            new Bld { Id = id, Kind = kind, R = r, H = h, Face = face, V = v, Neon = neon, H25 = h25, Sign = sign, Glyph = glyph, Open = open };

        /// <summary>Công trình, theo bảng khu ở mục 3 của thanh-tri.md (xê dịch tối đa 2 ô cho khớp đường)</summary>
        public static readonly List<Bld> BLDS = new List<Bld>
        {
            // Mốc và khu hành chính ở phía bắc (xa máy quay)
            B("linhthap", "thap", R(30, 6, 42, 18), 60, "s", 0, lam, h25: 26),
            B("dinh", "dinh", R(32, 20, 40, 24), 6.5, "s", 0, vang),
            B("huyenco", "quan", R(7, 7, 24, 19), 5, "s", 0, tim, sign: "HUYỀN CƠ QUÁN"),
            B("nhamon", "nhamon", R(42, 15, 56, 23), 20, "s", 0, vang, sign: "NHA MÔN", h25: 12),
            B("caooc1", "caooc", R(58, 6, 67, 13), 42, "w", 0, lam, glyph: "rong", h25: 20),
            B("caooc2", "caooc", R(58, 15, 67, 21), 34, "w", 1, hong, glyph: "sen", h25: 18),
            B("caooc3", "caooc", R(44, 3, 55, 13), 30, "s", 2, tim, h25: 18),
            B("caooc4", "caooc", R(25, 7, 29, 17), 22, "s", 3, lam, h25: 14),
            // Khách sạn và các khối đông
            B("haphong", "ks", R(41, 25, 51, 29), 15, "s", 0, hong, sign: "HÀ PHONG LÂU", h25: 10),
            B("dong1", "caooc", R(52, 25, 56, 29), 10, "s", 1, lam),
            B("dong2", "caooc", R(59, 25, 68, 29), 12, "s", 3, tim),
            B("chodem", "caooc", R(51, 33, 56, 37), 16, "w", 2, hong, sign: "CHỢ ĐÊM", h25: 10),
            B("voduong", "vo", R(59, 33, 67, 44), 4, "w", 0, vang, sign: "VÕ ĐƯỜNG"),
            // Phố Hàng dãy trên: nhà ống 4 đến 6 tầng, mặt tiền nhìn về đường ngang (nam)
            B("ong1", "ong", R(6, 23, 10, 30), 7.5, "s", 0, hong, glyph: "sen"),
            B("ong2", "ong", R(10, 23, 14, 30), 9, "s", 1, lam, glyph: "den"),
            B("ong3", "ong", R(14, 23, 18, 30), 6, "s", 2, tim, glyph: "rong"),
            B("ong4", "ong", R(18, 23, 22, 30), 7.5, "s", 3, vang, glyph: "sen"),
            B("hangren", "ong", R(22, 23, 26, 30), 7.5, "s", 1, lam, sign: "HÀNG RÈN", glyph: "de"),
            B("hangthuoc", "ong", R(27, 23, 31, 30), 9, "s", 0, vang, sign: "HÀNG THUỐC", glyph: "thuoc"),
            // Phố Hàng dãy dưới: mặt tiền nhìn lên đường ngang (bắc); ô [18, 33, 22, 39) để trống cho Linh Phường
            B("ong5", "ong", R(6, 33, 10, 39), 6, "n", 2, lam, glyph: "den"),
            B("tuulau", "ong", R(10, 33, 14, 39), 7.5, "n", 3, hong, sign: "TỬU LÂU", glyph: "ruou"),
            B("ong6", "ong", R(14, 33, 18, 39), 6, "n", 0, tim, glyph: "sen"),
            B("ong7", "ong", R(22, 33, 26, 39), 7.5, "n", 1, vang, glyph: "rong"),
            B("taphoa", "ong", R(26, 33, 30, 39), 6, "n", 2, hong, sign: "TẠP HÓA LẠC HÀ", glyph: "tui"),
            B("ong8", "ong", R(30, 33, 33, 39), 6, "n", 3, lam),
            // Chung cư và nhà thấp phía nam (gần máy quay)
            B("chungcu1", "chungcu", R(26, 46, 34, 56), 18, "e", 0, lam, h25: 10),
            B("chungcu2", "chungcu", R(59, 46, 67, 56), 16, "w", 1, hong, h25: 10),
            B("nam1", "ong", R(5, 57, 13, 63), 6, "n", 1, tim),
            B("nam2", "ong", R(14, 57, 22, 63), 4.5, "n", 2, lam),
            B("nam3", "ong", R(52, 57, 66, 63), 6, "n", 3, vang),
            B("ga", "ga", R(25, 57, 50, 64), 6, "n", 0, lam, sign: "GA LINH XA", open: new List<double[]> { R(35, 57, 38, 64) }),
        };

        /// <summary>Sân Đình: tròn tâm (36, 31), bán kính 7; điểm tới ở mép nam</summary>
        public static readonly Circle PLAZA = new Circle { X = 36, Y = 31, R = 7 };
        /// <summary>Mặt đường nhựa (vẽ nền, không ảnh hưởng chỗ đi được)</summary>
        public static readonly List<double[]> ROADS = new List<double[]>
        {
            R(35, 2, 38, 70), R(2, 30, 70, 33), R(4, 19, 35, 23), R(24, 18, 44, 20), R(38, 23, 70, 25),
            R(2, 39, 35, 41), R(2, 44, 70, 46), R(2, 56, 70, 57), R(56, 2, 58, 70), R(2, 64, 70, 69),
        };
        /// <summary>Quảng trường Ảnh Ảo: sân đá rộng (thay Hồ Sen)</summary>
        public static readonly double[] SQUARE = R(6, 41, 26, 54);
        /// <summary>Cổng tam quan trên tường: bắc, tây, đông (chỉ trang trí, đi map khác vẫn bằng Thần hành)</summary>
        public static readonly List<TownGate> GATES = new List<TownGate>
        {
            new TownGate { X = 36.5, Y = 1, Ry = 0 }, new TownGate { X = 1, Y = 31.5, Ry = Math.PI / 2 }, new TownGate { X = 71, Y = 31.5, Ry = -Math.PI / 2 },
        };
        /// <summary>Tuyến linh xa trên cao: cầu cạn dọc y, trụ mỗi 8 ô (chỉ trụ chặn ô)</summary>
        public static readonly RailDef RAIL = new RailDef { Y = 66.5, H = 5, Pillars = new double[] { 4, 12, 20, 28, 44, 52, 60, 68 } };
        /// <summary>Điểm tới: Thần hành vào trấn, nhân vật mới, nạp save đang ở trấn</summary>
        public static readonly Pt TOWN_ENTRY = new Pt(36.5, 35.5);
        /// <summary>Tường vành đai dày 2 ô</summary>
        public const double WALL = 2;

        static TownProp P(string kind, double x, double y, double b = 0.5, double v = 0, double ry = 0) => new TownProp { Kind = kind, X = x, Y = y, B = b, V = v, Ry = ry };

        static bool Inside(double x, double y) => BLDS.Exists(b => { var r = b.R; return x > r[0] - 0.4 && x < r[2] + 0.4 && y > r[1] - 0.4 && y < r[3] + 0.4; });

        /// <summary>Cột đèn tinh thể quanh Sân Đình và dọc hai trục đường</summary>
        static List<TownProp> Lamps()
        {
            var lamps = new List<TownProp>();
            for (int i = 0; i < 12; i++) { double a = (i + 0.5) / 12 * Math.PI * 2, x = 36 + JsMath.Cos(a) * 7.2, y = 31 + JsMath.Sin(a) * 7.2; if (!Inside(x, y)) lamps.Add(P("den", x, y, 0)); }
            foreach (double y in new double[] { 3, 44, 52 }) { lamps.Add(P("den", 34.5, y + 0.5, 0)); lamps.Add(P("den", 38.5, y + 0.5, 0)); }
            foreach (double x in new double[] { 5, 13, 21, 46, 54, 62 }) { lamps.Add(P("den", x + 0.5, 30.3, 0)); lamps.Add(P("den", x + 0.5, 32.7, 0)); }
            return lamps;
        }

        /// <summary>Sạp, xe đẩy Chợ Đêm</summary>
        static List<TownProp> Market()
        {
            var market = new List<TownProp>();
            for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) market.Add(P((i + j) % 3 == 1 ? "xe" : "sap", 44.5 + i * 2.8, 36.5 + j * 2.9, 0.5, (i * 2 + j) & 3, (j & 1) * Math.PI));
            return market;
        }

        /// <summary>Vật trang trí; vật chặn ô theo b</summary>
        public static readonly List<TownProp> TPROPS = Props();
        /// <summary>
        /// Vật trang trí của bộ tranh thành vẽ tay (docs/thiet-ke/giao-dien/thanh-ve-tay.md, chủ dự án duyệt 20/12/2026). Hoa đào và
        /// cây tán tròn chặn ô như cây, đặt ở góc và mép Quảng trường Ảnh Ảo, ngoài các lối đi; đèn đá, bồn hoa, bồn gỗ, bụi không chặn ô.
        /// </summary>
        static List<TownProp> Deco()
        {
            var l = new List<TownProp>();
            foreach (var p in new[] { (7.5, 42.5), (24.5, 42.5), (7.5, 52.5), (24.5, 52.5) }) l.Add(P("hoadao", p.Item1, p.Item2, 0.5));
            foreach (var p in new[] { (12.5, 42.5), (19.5, 42.5) }) l.Add(P("caytron", p.Item1, p.Item2, 0.5));
            // Đèn đá dọc trục bắc nam, xen giữa các cột đèn lồng
            foreach (double y in new double[] { 10.5, 16.5, 58.5, 62.5 }) { l.Add(P("denda", 34.5, y, 0)); l.Add(P("denda", 38.5, y, 0)); }
            // Bồn hoa trước đình và quanh chợ, bồn gỗ ở hai góc chợ còn lại
            foreach (var p in new[] { (34.6, 25.3), (37.4, 25.3), (43.2, 35.3), (52.0, 35.3) }) l.Add(P("bonhoa", p.Item1, p.Item2, 0));
            foreach (var p in new[] { (43.2, 44.3), (52.0, 44.3) }) l.Add(P("bongo", p.Item1, p.Item2, 0));
            // Bụi cây dọc chân tường phía trong, chừa ba cổng và trục đường chính
            for (int k = 6; k < 68; k += 4)
            {
                if (k >= 30 && k <= 40) continue;
                l.Add(P("bui", k + 0.5, 2.6, 0)); l.Add(P("bui", 2.6, k + 0.5, 0)); l.Add(P("bui", 69.4, k + 0.5, 0));
            }
            return l;
        }

        static List<TownProp> Props()
        {
            var l = new List<TownProp>
            {
                P("da", 33, 31, 1),
                P("tru", 39, 31, 1),
            };
            l.AddRange(Lamps()); l.AddRange(Market());
            l.Add(P("bang", 44.5, 23.5, 0.5));
            // Chậu cảnh trước đình, quanh sân
            double[][] chau = { new double[] { 31.5, 25.5 }, new double[] { 40.5, 25.5 }, new double[] { 33.6, 36.8 }, new double[] { 39.6, 36.8 }, new double[] { 33.5, 24.6 }, new double[] { 38.5, 24.6 } };
            for (int i = 0; i < chau.Length; i++) l.Add(P("chau", chau[i][0], chau[i][1], 0.5, i & 3));
            // Quảng trường Ảnh Ảo: sân khấu và ghế đá
            l.Add(P("sankhau", 15.5, 48, 2));
            double[][] ghe = { new double[] { 9.5, 44.5 }, new double[] { 21.5, 44.5 }, new double[] { 9.5, 51.5 }, new double[] { 21.5, 51.5 } };
            foreach (var g in ghe) l.Add(P("ghe", g[0], g[1], 0.5));
            l.AddRange(Deco());
            return l;
        }

        /// <summary>Ô thuộc tường vành đai</summary>
        public static bool IsWall(double x, double y, double n) => Math.Min(Math.Min(x, y), Math.Min(n - 1 - x, n - 1 - y)) < WALL;
    }
}
