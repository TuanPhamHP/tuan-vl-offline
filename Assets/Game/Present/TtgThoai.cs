// Thoại Tiểu Thế Giới bản 2: kiểu dữ liệu của Pack2/thoai.json, nhịp nói và bộ chọn đoạn (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 9,
// Art/_Example/tieu-the-gioi/style-moi/thoai/quy-cach.md). Bộ chọn dùng System.Random riêng của giao diện, không đụng RNG của luật.
using System;
using System.Collections.Generic;
using LacKiem.Data;
using LacKiem.Save;
using Newtonsoft.Json.Linq;

namespace LacKiem.Present
{
    /// <summary>Một đoạn thoại: các cặp (vai, câu), câu cuối là câu chốt; Khi là "dem", "mua" hay null (lúc nào cũng được)</summary>
    public sealed class TtgDoan
    {
        public string Id, Ten, Khi;
        public (string Vai, string Cau)[] Loi;
        /// <summary>Các vai khác nhau trong đoạn, theo thứ tự lên tiếng</summary>
        public string[] Vai;
    }

    /// <summary>Một chủ đề: các khu được diễn (O rỗng là mọi khu) và kho đoạn</summary>
    public sealed class TtgChuDe
    {
        public string Id, Ten;
        public string[] O;
        public TtgDoan[] Doan;
        public bool DienO(string khu) => O.Length == 0 || Array.IndexOf(O, khu) >= 0;
    }

    /// <summary>Loại vai theo tranh của nó trong bo-tri.json</summary>
    public enum TtgLoaiVai { CuDan, Khach, LinhThu, ThuNho, CayRuong, CayCanh }

    public sealed class TtgThoai
    {
        /// <summary>Tên hiện của vai theo id</summary>
        public Dictionary<string, string> TenVai = new Dictionary<string, string>();
        public TtgChuDe[] ChuDe;

        public static TtgThoai Parse(string json)
        {
            var r = (JObject)Json.ParseTree(json);
            var t = new TtgThoai();
            foreach (var p in ((JObject)r["vai"]).Properties()) t.TenVai[p.Name] = (string)p.Value;
            var cds = new List<TtgChuDe>();
            foreach (JObject c in (JArray)r["chude"])
            {
                var o = new List<string>(); if (c["o"] is JArray oa) foreach (var x in oa) o.Add((string)x);
                var ds = new List<TtgDoan>();
                foreach (JObject d in (JArray)c["doan"])
                {
                    var loi = new List<(string, string)>(); var vai = new List<string>();
                    foreach (JArray l in (JArray)d["loi"]) { string v = (string)l[0]; loi.Add((v, (string)l[1])); if (!vai.Contains(v)) vai.Add(v); }
                    ds.Add(new TtgDoan { Id = (string)d["id"], Ten = (string)d["ten"], Khi = (string)d["khi"], Loi = loi.ToArray(), Vai = vai.ToArray() });
                }
                cds.Add(new TtgChuDe { Id = (string)c["id"], Ten = (string)c["ten"], O = o.ToArray(), Doan = ds.ToArray() });
            }
            t.ChuDe = cds.ToArray();
            return t;
        }

        public TtgChuDe ChuDeOf(string id) { foreach (var c in ChuDe) if (c.Id == id) return c; return null; }

        /* ---------- Nhịp nói (anh chốt 28/12/2026: nhanh 1,25 lần bản đầu) ---------- */

        /// <summary>Câu hiện CAU_GOC giây cộng CAU_MOI_CHU giây mỗi chữ cái, kẹp trong [CAU_MIN; CAU_MAX]</summary>
        public const double CAU_GOC = 0.96, CAU_MOI_CHU = 0.048, CAU_MIN = 1.44, CAU_MAX = 3.6;
        /// <summary>Nghỉ giữa hai câu; câu chốt giữ thêm; câu trước mờ đi trong MO_CU giây khi câu mới hiện</summary>
        public const double NGHI = 0.32, GIU_CHOT = 1.52, MO_CU = 0.45;
        /// <summary>Mỗi màn khu tối đa từng ấy đoạn diễn cùng lúc</summary>
        public const int DOAN_CUNG_LUC = 2;

        /// <summary>Số chữ cái của câu (bỏ dấu cách, dấu câu)</summary>
        public static int SoChuCai(string cau)
        {
            int n = 0; if (cau != null) foreach (char ch in cau) if (char.IsLetter(ch)) n++;
            return n;
        }

        /// <summary>Thời gian một câu hiện (giây), câu chốt cộng GIU_CHOT</summary>
        public static double ThoiGianCau(string cau, bool chot = false)
            => Math.Max(CAU_MIN, Math.Min(CAU_MAX, CAU_GOC + CAU_MOI_CHU * SoChuCai(cau))) + (chot ? GIU_CHOT : 0);

        /// <summary>Thời gian cả đoạn từ câu đầu tới lúc câu chốt tắt: tổng các câu, cộng nghỉ giữa hai câu</summary>
        public static double ThoiGianDoan(TtgDoan d)
        {
            double s = 0;
            for (int i = 0; i < d.Loi.Length; i++) s += ThoiGianCau(d.Loi[i].Cau, i == d.Loi.Length - 1) + (i > 0 ? NGHI : 0);
            return s;
        }

        /* ---------- Vai ---------- */

        /// <summary>Loại vai theo tranh: cudan_ là cư dân, khach là khách, linhthu_ là linh thú, thu_ là thú nhỏ, cây cao 0 là cây ruộng (cay_*_2) hay cây cảnh</summary>
        public static TtgLoaiVai LoaiVai(TtgVai v)
        {
            string t = v.Tranh ?? "";
            if (t == "khach") return TtgLoaiVai.Khach;
            if (t.StartsWith("cudan_")) return TtgLoaiVai.CuDan;
            if (t.StartsWith("linhthu_")) return TtgLoaiVai.LinhThu;
            if (t.StartsWith("thu_")) return TtgLoaiVai.ThuNho;
            return t.StartsWith("cay_") && t.EndsWith("_2") ? TtgLoaiVai.CayRuong : TtgLoaiVai.CayCanh;
        }

        /// <summary>Loài linh thú của vai linh thú (linhthu_&lt;loài&gt;), cây trồng của vai cây ruộng (cay_&lt;cây&gt;_2); vai khác null</summary>
        public static string GocVai(TtgVai v)
        {
            switch (LoaiVai(v))
            {
                case TtgLoaiVai.LinhThu: return v.Tranh.Substring("linhthu_".Length);
                case TtgLoaiVai.CayRuong: return v.Tranh.Substring(4, v.Tranh.Length - 6);
                default: return null;
            }
        }

        /// <summary>Khu có vật mang tranh này ở cỡ đảo co (vai cây cảnh chỉ nói khi khu có cây đó)</summary>
        public static bool KhuCoTranh(TtgKhu k, string tranh, int co)
        {
            foreach (var v in k.Vat) if (v.Co <= co && v.T == tranh) return true;
            return false;
        }

        /* ---------- Ngày đêm ---------- */

        /// <summary>Giờ bắt đầu và kết thúc đêm (GMT+7, theo đồng hồ c.Epoch); tạm làm, mục 4 kế hoạch điểm 5</summary>
        public const int DEM_TU = 19, DEM_DEN = 5;
        /// <summary>Đang là đêm theo đồng hồ game (ms, Char.Epoch)</summary>
        public static bool LaDem(double epochMs) { int h = Economy.HourOf(epochMs); return h >= DEM_TU || h < DEM_DEN; }
    }

    /// <summary>
    /// Bộ chọn đoạn thoại cho một màn khu (hay cả Tiểu Thế Giới). Đoạn đủ điều kiện khi: chủ đề diễn ở khu; Khi khớp đêm, mưa; chủ đề
    /// khach chỉ khi có khách; mọi vai có mặt (CoVai do giao diện quyết: cư dân, thú nhỏ đang ở khu; linh thú đang nuôi loài đó; cây ruộng
    /// có ô chín; cây cảnh khu có tranh). Không lặp đoạn trong một chủ đề cho tới khi đã diễn ít nhất nửa kho của chủ đề đó (cửa sổ
    /// trần(n ÷ 2) lần diễn gần nhất); nếu mọi đoạn đủ điều kiện đều đang bị chặn thì lấy đoạn diễn lâu nhất rồi, để màn khu ít đoạn diễn
    /// được không im hẳn. Chọn chủ đề đều nhau rồi chọn đoạn đều nhau, bằng System.Random riêng.
    /// </summary>
    public sealed class TtgChonThoai
    {
        /// <summary>Ngữ cảnh lúc chọn</summary>
        public sealed class NguCanh
        {
            public string Khu;
            public bool Dem, Mua, CoKhach;
            /// <summary>Vai (id trong thoai.json) có thể tham gia; null là mọi vai</summary>
            public Func<string, bool> CoVai;
        }

        readonly TtgThoai kho;
        readonly Random rng;
        readonly Dictionary<string, List<string>> gan = new Dictionary<string, List<string>>();
        readonly Dictionary<string, long> lanCuoi = new Dictionary<string, long>();
        long dem;

        public TtgChonThoai(TtgThoai kho, Random rng) { this.kho = kho; this.rng = rng ?? new Random(); }
        /// <summary>Gieo theo số cho trước (giao diện gieo theo giờ máy, test gieo cố định)</summary>
        public TtgChonThoai(TtgThoai kho, int seed) : this(kho, new Random(seed)) { }

        /// <summary>Đoạn đủ điều kiện diễn trong ngữ cảnh (chưa xét chống lặp)</summary>
        public static bool DuDieuKien(TtgChuDe c, TtgDoan d, NguCanh n)
        {
            if (!c.DienO(n.Khu)) return false;
            if (c.Id == "khach" && !n.CoKhach) return false;
            if (d.Khi == "dem" && !n.Dem) return false;
            if (d.Khi == "mua" && !n.Mua) return false;
            if (n.CoVai != null) foreach (var v in d.Vai) if (!n.CoVai(v)) return false;
            return true;
        }

        /// <summary>Đoạn đang bị chặn vì vừa diễn trong cửa sổ trần(n ÷ 2) lần gần nhất của chủ đề</summary>
        public bool BiChan(TtgChuDe c, TtgDoan d) => gan.TryGetValue(c.Id, out var l) && l.Contains(d.Id);

        /// <summary>Cỡ cửa sổ chống lặp của chủ đề</summary>
        public static int CuaSo(TtgChuDe c) => (c.Doan.Length + 1) / 2;

        /// <summary>Chọn một đoạn cho ngữ cảnh; loai bỏ thêm đoạn nào (đang diễn ở chỗ khác…). Không có đoạn nào thì (null, null). Chưa ghi là đã diễn</summary>
        public (TtgChuDe chuDe, TtgDoan doan) Chon(NguCanh n, Func<TtgDoan, bool> loai = null)
        {
            var theoChuDe = new List<(TtgChuDe c, List<TtgDoan> ds)>();
            TtgChuDe cuC = null; TtgDoan cuD = null; long cuT = long.MaxValue;
            foreach (var c in kho.ChuDe)
            {
                List<TtgDoan> ds = null;
                foreach (var d in c.Doan)
                {
                    if (!DuDieuKien(c, d, n) || (loai != null && loai(d))) continue;
                    if (!BiChan(c, d)) (ds ??= new List<TtgDoan>()).Add(d);
                    else { long t = lanCuoi.TryGetValue(d.Id, out var x) ? x : -1; if (t < cuT) { cuT = t; cuC = c; cuD = d; } }
                }
                if (ds != null) theoChuDe.Add((c, ds));
            }
            if (theoChuDe.Count == 0) return (cuC, cuD);
            var (cc, l) = theoChuDe[rng.Next(theoChuDe.Count)];
            return (cc, l[rng.Next(l.Count)]);
        }

        /// <summary>Ghi đoạn vừa bắt đầu diễn vào sổ chống lặp</summary>
        public void DaDien(TtgChuDe c, TtgDoan d)
        {
            if (!gan.TryGetValue(c.Id, out var l)) gan[c.Id] = l = new List<string>();
            l.Remove(d.Id); l.Add(d.Id);
            while (l.Count > CuaSo(c)) l.RemoveAt(0);
            lanCuoi[d.Id] = ++dem;
        }
    }
}
