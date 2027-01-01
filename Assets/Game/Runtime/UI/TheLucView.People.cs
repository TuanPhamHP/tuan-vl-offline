using System;
using System.Collections.Generic;
using LacKiem.Present;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Người, thú trong màn khu của Tiểu Thế Giới bản 2 (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md mục 5, 6, 9; style-moi/thoai/quy-cach.md).
    /// Cư dân, trẻ em, thú nhỏ, khách, linh thú vẽ bằng tranh, đứng ở điểm đứng cho_dung của khu, cao 96, 76, 100, 66 nhân z, có bóng bầu
    /// dục, cách nhau ít nhất 110 nhân z, đi thẳng giữa các điểm gần nhau, đổi hai khung khi đi, lật ngang theo hướng, chen vào vật theo
    /// chân. Linh thú đứng ở khu của việc (trồng trọt, canh gác ở Linh điền; chăn nuôi ở Linh súc viên; phụ luyện ở Đan phòng; khai khoáng
    /// ở Mỏ; hái thuốc, giao hàng ở Bến Hư Không; nghỉ, bị thương ở Tổ Linh Thú), cầm đồ nghề ở khung lam (bóng, đồ nghề, thân; việc chưa có
    /// tranh đồ nghề thì đứng), lười thì nằm kèm zzz; một hai con không lười ghé khu sinh hoạt để diễn thoại (chỉ là phần nhìn). Cư dân
    /// mỗi khu chia tổng TheLuc.Crowd theo số điểm đứng
    /// của các khu đã mở, 2 tới 14 người. Thoại đọc thoai.json qua TtgChonThoai: các vai đi tới đứng cạnh nhau, quay mặt vào nhau rồi mới
    /// nói; tối đa hai đoạn cùng lúc, đứng xa nhau. Cư dân không lưu; ngẫu nhiên dùng System.Random riêng gieo theo giờ máy.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>
        /// Icon việc: tranh đồ nghề do_&lt;việc&gt; của linh thú (giao-dien/linh-thu.md mục 8); việc Nghỉ không có, việc chưa có tranh
        /// (TtgKeys.CHO_TRANH) cũng không, nên linh thú làm việc đó đứng ở khu của việc mà không cầm đồ nghề
        /// </summary>
        static string JobIcon(string job) => job != null && job != TL.JOB_NEW && TL.Job(job) != null && !TtgKeys.ChoTranh("do_" + job) ? "do_" + job : null;
        /// <summary>Tranh của ô việc, huy hiệu việc trong bảng: icon việc (Giao hàng có do_giao từ 30/12/2026); null là không có</summary>
        static string JobArt(string job) => JobIcon(job);

        /// <summary>Chỉ cho công cụ chụp: linh thú này hiện mây lành lên cấp giữ yên ở giữa nhịp và nói câu lên cấp (bản 1; bản 2 chưa dùng)</summary>
        public static double DevLevel = -1;

        /// <summary>Một người hay con thú trên màn khu</summary>
        sealed class Ng
        {
            /// <summary>Id vai (bo-tri.json vai, thoai.json), tranh gốc, loại, chiều cao vẽ, tốc độ đi (đơn vị khung mỗi giây)</summary>
            public string Vai, Tranh; public TtgLoaiVai Loai; public float Cao, Toc;
            /// <summary>Linh thú: id, việc đang làm ở khu này (null là nghỉ), lười, ghé khu sinh hoạt</summary>
            public double Disc = -1; public string Viec; public bool Luoi, Ghe;
            /// <summary>Chỗ, đích, điểm đứng đang giữ, điểm gốc (chỗ làm)</summary>
            public Vector2 Pos, To; public int Diem = -1, Goc = -1;
            public float Cho, Anim, Nhun; public bool Trai, Di;
            public VisualElement Root, Fig, Body, Tool, Zzz; public string Khung; public float BodyW;
            public Dien Dien;
        }

        /// <summary>Một đoạn thoại đang diễn: vai ra người (hay chỗ của vai cây), pha gom, câu đang nói, bong bóng</summary>
        sealed class Dien
        {
            public TtgChuDe C; public TtgDoan D;
            public readonly Dictionary<string, Ng> Ai = new Dictionary<string, Ng>();
            public readonly Dictionary<string, Vector2> Cay = new Dictionary<string, Vector2>();
            public Vector2 Tam; public bool Noi; public float Gom, T; public int Cau = -1; public bool Nghi;
            public VisualElement Bub, BubCu; public float BubCuT; public Vector2 BubAt, BubCuAt;
        }

        const float GIAN = 110, DIEM_XA = 320, GOM_MAX = 6, DIEN_XA = 520;
        readonly List<Ng> nguoi = new List<Ng>();
        readonly List<Dien> dien = new List<Dien>();
        readonly List<Ng> nguoiXep = new List<Ng>();
        readonly System.Random prnd = new System.Random(Environment.TickCount);
        TtgChonThoai chon;
        bool[] diemGiu;
        float dienCho, xepT;
        /// <summary>Đoạn đã rút trước lúc dựng khu (đã gọi đủ vai), diễn trước các đoạn khác</summary>
        readonly List<(TtgChuDe c, TtgDoan d)> dienHang = new List<(TtgChuDe, TtgDoan)>();

        float Z => (float)(khuDef?.Z ?? 1);

        /* ---------------- Dựng, gỡ ---------------- */

        /// <summary>Khu của việc linh thú (theo mục 5 và điểm lệch 8 của kế hoạch); khu chưa mở theo cỡ đảo thì về Tổ</summary>
        string KhuViec(TlDisciple d)
        {
            string k = d.Hurt > 0 || d.Rest > 0 ? "to" : d.Job switch { "trong" => "ruong", "gac" => "ruong", "nuoi" => "suc", "phu" => "dan", "khai" => "mo", "giao" => "ben", _ => "to" };
            var kd = BoTri?.KhuOf(k); return kd != null && kd.MoTuCo <= khuCo ? k : "to";
        }

        /// <summary>Số cư dân của khu: tổng TheLuc.Crowd chia theo số điểm đứng của các khu đã mở, 2 tới 14; máy yếu tối đa 6</summary>
        int SoCuDan(TlState t)
        {
            var bt = BoTri; int sum = 0;
            foreach (var k in bt.Khu) if (k.MoTuCo <= khuCo) sum += k.ChoDung.Length;
            int n = (int)Math.Round(TL.Crowd(t.Lvl) * khuDef.ChoDung.Length / (double)Math.Max(1, sum));
            n = Math.Max(2, Math.Min(14, n)); if (Quality.Low) n = Math.Min(n, 6);
            return n;
        }

        void NguoiUp(Game g)
        {
            nguoi.Clear(); dien.Clear(); dienHang.Clear(); nguoiXep.Clear();
            var bt = BoTri; var th = TtgArt.Thoai; var t = g.TL;
            if (bt == null || khuDef == null || khuDef.ChoDung.Length == 0) return;
            if (th != null && chon == null) chon = new TtgChonThoai(th, Environment.TickCount);
            diemGiu = new bool[khuDef.ChoDung.Length];
            float z = Z;
            // Linh thú làm việc ở khu này
            foreach (var d in t.Disciples)
            {
                if (KhuViec(d) != khuId) continue;
                var n = ThemLinhThu(d, false, ChoLam(t)); if (n == null) continue;
                n.Goc = n.Diem;
            }
            // Một hai linh thú không lười ghé khu sinh hoạt (điểm lệch 6): ưu tiên loài có đoạn diễn được ở khu này
            if (khuDef.Nut == null && th != null)
            {
                var ung = new List<TlDisciple>();
                foreach (var d in t.Disciples) if (d.Loyal > 0 && KhuViec(d) != khuId && CoDoanVoi(th, Loai(d))) ung.Add(d);
                int ghe = Math.Min(ung.Count, 1 + prnd.Next(2));
                for (int i = 0; i < ghe; i++) { int j = prnd.Next(ung.Count); ThemLinhThu(ung[j], true); ung.RemoveAt(j); }
            }
            // Khách hư không ở Bến
            if (khuId == "ben" && t.Merchant != null) Them("kh", true);
            // Con nuôi ở Linh súc viên
            if (khuId == "suc") foreach (var b in t.Beasts) Them(b.Kind == "linh_ke" ? "ga" : "nai", false);
            // Thú nhỏ ở khu sinh hoạt
            if (khuDef.Nut == null) { string[] pet = { "mn", "cho", "tho", "hac" }; int np = khuDef.ChoDung.Length > 30 ? 2 : 1; for (int i = 0; i < np; i++) Them(pet[prnd.Next(pet.Length)], false); }
            // Rút trước vài đoạn đủ điều kiện (cư dân gọi thêm được) rồi gọi đủ vai cho chúng
            int cu = SoCuDan(t), coCu = 0;
            if (chon != null)
                for (int i = 0; i < 2; i++)
                {
                    var (c, d) = chon.Chon(NguCanhKhu(g, true), dd => dienHang.Exists(x => x.d == dd));
                    if (d == null) break;
                    bool du = true;
                    foreach (var v in d.Vai) if (LoaiVaiId(v) == TtgLoaiVai.CuDan && !nguoi.Exists(x => x.Vai == v)) { if (coCu >= cu || Them(v, false) == null) du = false; else coCu++; }
                    if (du) dienHang.Add((c, d));
                }
            // Thêm người dạo cho đủ số: mỗi vai một người trước, hết vai thì lặp
            var cuVai = new List<string>(); foreach (var kv in bt.Vai) if (TtgThoai.LoaiVai(kv.Value) == TtgLoaiVai.CuDan) cuVai.Add(kv.Key);
            for (int tries = 0; coCu < cu && tries < 40; tries++)
            {
                var chua = cuVai.FindAll(v => !nguoi.Exists(x => x.Vai == v)); var nguon = chua.Count > 0 ? chua : cuVai;
                if (Them(nguon[prnd.Next(nguon.Count)], false) != null) coCu++;
            }
            dienCho = 1.2f;
            NguoiChenLai();
        }

        void NguoiDown()
        {
            foreach (var d in dien) { d.Bub?.RemoveFromHierarchy(); d.BubCu?.RemoveFromHierarchy(); }
            nguoi.Clear(); dien.Clear(); dienHang.Clear(); nguoiXep.Clear(); diemGiu = null;
        }

        static string Loai(TlDisciple d) => d.Kind ?? TL.KindOf(d.Id);

        /// <summary>Thoại có đoạn cần vai này diễn được ở khu đang xem</summary>
        bool CoDoanVoi(TtgThoai th, string vai)
        {
            foreach (var c in th.ChuDe) { if (!c.DienO(khuId)) continue; foreach (var d in c.Doan) if (Array.IndexOf(d.Vai, vai) >= 0) return true; }
            return false;
        }

        TtgLoaiVai LoaiVaiId(string v) => BoTri != null && BoTri.Vai.TryGetValue(v, out var vv) ? TtgThoai.LoaiVai(vv) : TtgLoaiVai.CayCanh;

        /// <summary>Chỗ làm việc trên màn khu: một ô ruộng đã mở ở Linh điền, không thì chân tòa chính của khu; không có thì null</summary>
        Vector2? ChoLam(TlState t)
        {
            if (khuDef.Ruong != null && khuDef.Ruong.Length > 0 && t.Plots.Count > 0)
            {
                var o = khuDef.Ruong[prnd.Next(Math.Min(t.Plots.Count, khuDef.Ruong.Length))]; return new Vector2((float)o.X, (float)o.Y);
            }
            foreach (var v in khuDef.Vat) if (v.Co <= khuCo && (v.Toa || v.T.StartsWith("toa_") || v.LaLoi)) return new Vector2((float)v.X, (float)v.Y + 40 * Z);
            return null;
        }

        Ng ThemLinhThu(TlDisciple d, bool ghe, Vector2? gan = null)
        {
            var n = Them(Loai(d), false, gan); if (n == null) return null;
            n.Disc = d.Id; n.Ghe = ghe; n.Luoi = d.Loyal <= 0 && !ghe;
            n.Viec = !ghe && d.Hurt <= 0 && d.Rest <= 0 && JobIcon(d.Job) != null ? d.Job : null;
            return n;
        }

        /// <summary>Thêm một vai ở một điểm đứng còn trống (cách người khác đủ xa), gần chỗ gan nếu có; dung là đứng yên một chỗ. Hết chỗ thì null</summary>
        Ng Them(string vai, bool dung, Vector2? gan = null)
        {
            var bt = BoTri; if (!bt.Vai.TryGetValue(vai, out var v) || v.Cao <= 0) return null;
            int p = gan.HasValue ? ChonDiem(null, gan.Value, 420 * Z) : -1;
            if (p < 0) p = ChonDiem(null, Vector2.zero, -1); if (p < 0) return null;
            var loai = TtgThoai.LoaiVai(v); float z = Z;
            var n = new Ng { Vai = vai, Tranh = v.Tranh, Loai = loai, Cao = (float)v.Cao * z, Cho = 0.5f + (float)prnd.NextDouble() * 4, Trai = prnd.Next(2) == 0 };
            n.Toc = z * (loai == TtgLoaiVai.LinhThu ? 75 : loai == TtgLoaiVai.ThuNho ? 80 : v.Cao < 90 ? 92 : 64);
            if (dung) n.Cho = float.MaxValue;
            GiuDiem(n, p); n.Pos = n.To = Diem(p);
            Dung(n); nguoi.Add(n);
            return n;
        }

        Vector2 Diem(int i) { var p = khuDef.ChoDung[i]; return new Vector2((float)p.X, (float)p.Y); }

        void GiuDiem(Ng n, int p) { if (n.Diem >= 0 && n.Diem < diemGiu.Length) diemGiu[n.Diem] = false; n.Diem = p; if (p >= 0) diemGiu[p] = true; }

        /// <summary>Khoảng cách trên mặt đất (trục y nhân đôi vì đất nhìn nghiêng)</summary>
        static float DatXa(Vector2 a, Vector2 b) { float dx = a.x - b.x, dy = (a.y - b.y) * 2; return Mathf.Sqrt(dx * dx + dy * dy); }

        /// <summary>
        /// Chọn một điểm đứng còn trống, cách mọi người khác (chỗ và đích) ít nhất 110 nhân z. xa &lt; 0 là bất kỳ đâu; không thì trong bán
        /// kính xa quanh gan, lấy ngẫu nhiên trong vài điểm gần nhất. Không có thì -1
        /// </summary>
        int ChonDiem(Ng ai, Vector2 gan, float xa)
        {
            var pts = khuDef.ChoDung; float min = GIAN * Z; var ok = new List<(int i, float d)>();
            for (int i = 0; i < pts.Length; i++)
            {
                if (diemGiu[i]) continue; var p = Diem(i);
                if (xa >= 0 && DatXa(p, gan) > xa) continue;
                bool chat = false;
                foreach (var o in nguoi) if (o != ai && (DatXa(o.Pos, p) < min || DatXa(o.To, p) < min)) { chat = true; break; }
                if (!chat) ok.Add((i, xa >= 0 ? DatXa(p, gan) : (float)prnd.NextDouble()));
            }
            if (ok.Count == 0) return -1;
            ok.Sort((a, b) => a.d.CompareTo(b.d));
            return ok[prnd.Next(Math.Min(ok.Count, xa >= 0 ? 4 : ok.Count))].i;
        }

        /* ---------------- Vẽ một người ---------------- */

        /// <summary>Dựng phần tử của một người: gốc ở chân, bóng bầu dục, rồi (lật theo hướng) đồ nghề, thân; zzz trên đầu</summary>
        void Dung(Ng n)
        {
            n.Root = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(n.Root, 0, 0); n.Root.style.width = 0; n.Root.style.height = 0;
            float bw = n.Cao * 0.46f; var sh = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(sh, -bw / 2, -bw * 0.18f); sh.style.width = bw; sh.style.height = bw * 0.33f;
            Ui.Radius(sh, bw / 2); sh.style.backgroundColor = C("#3c4628", 0x55 / 255f); n.Root.Add(sh);
            n.Fig = new VisualElement { pickingMode = PickingMode.Ignore }; Ui.Abs(n.Fig, 0, 0); n.Fig.style.width = 0; n.Fig.style.height = 0;
            n.Fig.style.transformOrigin = new TransformOrigin(0, 0, 0); n.Root.Add(n.Fig);
            n.Tool = new VisualElement { pickingMode = PickingMode.Ignore }; n.Tool.style.position = Position.Absolute; n.Tool.style.display = DisplayStyle.None; n.Fig.Add(n.Tool);
            n.Body = new VisualElement { pickingMode = PickingMode.Ignore }; n.Body.style.position = Position.Absolute; n.Fig.Add(n.Body);
            n.Khung = null; DatKhung(n, KhungNghi(n));
            DatCho(n);
        }

        /// <summary>Khung đứng yên: linh thú lười nằm, đang làm việc ở chỗ làm cầm đồ nghề, không thì đứng</summary>
        string KhungNghi(Ng n)
        {
            if (n.Loai != TtgLoaiVai.LinhThu) return "0";
            if (n.Luoi) return "luoi";
            return n.Viec != null && n.Dien == null && n.Diem == n.Goc ? "lam" : "dung";
        }

        void DatKhung(Ng n, string khung)
        {
            if (n.Khung == khung) return; n.Khung = khung;
            var bt = BoTri; var tex = TtgArt.Tex(TtgBoTri.TenTepVai(bt.Vai[n.Vai], khung)); if (tex == null) return;
            float h = n.Cao, w = h * tex.width / Math.Max(1f, tex.height); n.BodyW = w;
            n.Body.style.backgroundImage = new StyleBackground(tex); n.Body.style.left = -w / 2; n.Body.style.top = -h; n.Body.style.width = w; n.Body.style.height = h;
            // Đồ nghề ở khung lam: điểm nắm tay của loài (tỉ lệ từ góc trái trên khung lam), điểm cầm của đồ (trước khi lật), cao theo thân, xoay quanh điểm nắm
            bool lam = khung == "lam" && n.Viec != null && bt.NamTay.TryGetValue(n.Vai, out _) && bt.DoNghe.ContainsKey(n.Viec);
            n.Tool.style.display = lam ? DisplayStyle.Flex : DisplayStyle.None;
            if (lam)
            {
                var nt = bt.NamTay[n.Vai]; var dn = bt.DoNghe[n.Viec]; var tt = TtgArt.Tex("do_" + n.Viec);
                if (tt == null) { n.Tool.style.display = DisplayStyle.None; }
                else
                {
                    float gx = -w / 2 + (float)nt.X * w, gy = -h + (float)nt.Y * h, th = (float)dn.Cao * h, tw = th * tt.width / Math.Max(1f, tt.height);
                    float nx = (float)dn.NamX * tw, ny = (float)dn.NamY * th;
                    n.Tool.style.backgroundImage = new StyleBackground(tt); n.Tool.style.width = tw; n.Tool.style.height = th;
                    n.Tool.style.left = gx - nx; n.Tool.style.top = gy - ny; n.Tool.style.transformOrigin = new TransformOrigin(nx, ny, 0);
                    n.Tool.style.scale = new Scale(new Vector3(dn.Lat ? -1 : 1, 1, 1)); n.Tool.style.rotate = new Rotate(-(float)dn.Xoay);
                }
            }
            // Zzz trên đầu con lười
            if (khung == "luoi" && n.Zzz == null)
            {
                var zt = TtgArt.Tex("zzz"); if (zt != null) { n.Zzz = Anh(zt); n.Zzz.style.position = Position.Absolute; float s = n.Cao * 0.36f; n.Zzz.style.width = s; n.Zzz.style.height = s * zt.height / Math.Max(1f, zt.width); n.Root.Add(n.Zzz); }
            }
            if (n.Zzz != null) n.Zzz.style.display = khung == "luoi" ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void DatCho(Ng n)
        {
            n.Root.style.translate = new Translate(n.Pos.x, n.Pos.y);
            n.Fig.style.scale = new Scale(new Vector3(n.Trai ? -1 : 1, 1, 1));
        }

        /* ---------------- Chen theo chân ---------------- */

        /// <summary>Đưa người trở lại cây phần tử sau khi vật của khu dựng lại, rồi xếp</summary>
        void NguoiChenLai()
        {
            if (khuVat == null) return;
            foreach (var n in nguoi) n.Root?.RemoveFromHierarchy();
            nguoiXep.Clear(); Xep(true);
        }

        /// <summary>
        /// Xếp người vào giữa vật tĩnh theo chân: chỗ chen là TtgBoTri.ChoChen trên chân y của vật tĩnh, người cùng chỗ theo chân tăng dần.
        /// Chỉ đổi chỗ phần tử khi thứ tự đổi
        /// </summary>
        void Xep(bool luon)
        {
            if (khuVat == null) return;
            var moi = new List<(Ng n, int s)>(nguoi.Count);
            foreach (var n in nguoi) moi.Add((n, TtgBoTri.ChoChen(khuTinhY, n.Pos.y)));
            moi.Sort((a, b) => a.s != b.s ? a.s.CompareTo(b.s) : a.n.Pos.y.CompareTo(b.n.Pos.y));
            bool doi = luon || moi.Count != nguoiXep.Count;
            if (!doi) for (int i = 0; i < moi.Count; i++) if (moi[i].n != nguoiXep[i] || moi[i].n.Root.parent != khuVat || XepCho(moi[i].n) != moi[i].s) { doi = true; break; }
            if (!doi) return;
            foreach (var (n, _) in moi) n.Root.RemoveFromHierarchy();
            nguoiXep.Clear(); xepCho.Clear();
            foreach (var (n, s) in moi)
            {
                int at = s < khuTinh.Count ? khuVat.IndexOf(khuTinh[s].e) : khuVat.childCount;
                if (at < 0) at = khuVat.childCount;
                khuVat.Insert(at, n.Root); nguoiXep.Add(n); xepCho[n] = s;
            }
        }
        readonly Dictionary<Ng, int> xepCho = new Dictionary<Ng, int>();
        int XepCho(Ng n) => xepCho.TryGetValue(n, out var s) ? s : -1;

        /* ---------------- Mỗi khung ---------------- */

        void NguoiFrame(Game g, float dt)
        {
            if (khuDef == null || nguoi.Count == 0) return;
            float z = Z;
            foreach (var n in nguoi)
            {
                n.Anim += dt;
                if (n.Di) BuocDi(n, dt);
                else if (n.Dien == null && !n.Luoi && (n.Cho -= dt) <= 0) DiDao(n);
                // Khung: đi thì đổi hai khung (linh thú di_0, di_1), đứng thì khung nghỉ; nói thì nhún hai nhịp
                string k = n.Di ? (n.Loai == TtgLoaiVai.LinhThu ? ((int)(n.Anim / 0.2f) % 2 == 0 ? "di_0" : "di_1") : ((int)(n.Anim / 0.22f) % 2 == 0 ? "0" : "1")) : KhungNghi(n);
                DatKhung(n, k);
                float bob = 0;
                if (n.Nhun > 0) { n.Nhun -= dt; float u = Mathf.Clamp01(1 - n.Nhun / 0.5f); bob = -Mathf.Abs(Mathf.Sin(u * Mathf.PI * 2)) * 6 * z; }
                n.Body.style.translate = new Translate(0, bob);
                if (n.Tool.style.display == DisplayStyle.Flex && n.Viec != null && BoTri.DoNghe.TryGetValue(n.Viec, out var dn))
                    n.Tool.style.rotate = new Rotate(-(float)dn.Xoay + Mathf.Sin(n.Anim * Mathf.PI * 2 / 0.8f) * 5);
                if (n.Zzz != null && n.Khung == "luoi")
                {
                    float c = n.Anim % 2f / 2f; n.Zzz.style.left = n.Cao * 0.12f; n.Zzz.style.top = -n.Cao * 0.95f - c * 20 * z; n.Zzz.style.opacity = 1 - c;
                }
                DatCho(n);
            }
            DienFrame(g, dt);
            if ((xepT += dt) > 0.1f) { xepT = 0; Xep(false); }
        }

        void BuocDi(Ng n, float dt)
        {
            var d = n.To - n.Pos; float len = d.magnitude, step = n.Toc * dt;
            if (Mathf.Abs(d.x) > 0.5f) n.Trai = d.x < 0;
            if (len <= step) { n.Pos = n.To; n.Di = false; n.Anim = 0; }
            else n.Pos += d / len * step;
        }

        void DiToi(Ng n, int p)
        {
            if (p < 0) return; GiuDiem(n, p); n.To = Diem(p);
            n.Di = (n.To - n.Pos).sqrMagnitude > 1; n.Anim = 0;
        }

        /// <summary>Hết lúc đứng: linh thú đang làm việc ít khi rời chỗ làm (hay quay về), người khác dạo sang một điểm gần</summary>
        void DiDao(Ng n)
        {
            n.Cho = 2.5f + (float)prnd.NextDouble() * 4.5f;
            if (n.Viec != null && n.Goc >= 0)
            {
                if (n.Diem != n.Goc) { if (!DiemChat(n, n.Goc)) DiToi(n, n.Goc); return; }
                if (prnd.NextDouble() < 0.7) { n.Cho += 4; return; }
            }
            DiToi(n, ChonDiem(n, n.Pos, DIEM_XA * Z));
        }

        bool DiemChat(Ng n, int p)
        {
            if (diemGiu[p] && n.Diem != p) return true;
            var q = Diem(p); foreach (var o in nguoi) if (o != n && DatXa(o.To, q) < GIAN * Z * 0.6f) return true;
            return false;
        }

        /* ---------------- Thoại ---------------- */

        /// <summary>Ngữ cảnh chọn thoại của khu: đêm 19:00–05:00 (điểm lệch 5), mưa, khách; goi là còn gọi thêm cư dân được (lúc dựng khu)</summary>
        TtgChonThoai.NguCanh NguCanhKhu(Game g, bool goi)
        {
            var t = g.TL;
            return new TtgChonThoai.NguCanh
            {
                Khu = khuId, Dem = TtgThoai.LaDem(g.C.Epoch), Mua = Mua(t), CoKhach = khuId == "ben" && t.Merchant != null,
                CoVai = v => CoVai(t, v, goi),
            };
        }

        /// <summary>Vai có mặt để diễn: người có vai đó đang rảnh (cư dân gọi thêm được khi goi); cây ruộng có ô chín ở Linh điền; cây cảnh khu có tranh</summary>
        bool CoVai(TlState t, string v, bool goi)
        {
            var bt = BoTri; if (!bt.Vai.TryGetValue(v, out var vv)) return false;
            var loai = TtgThoai.LoaiVai(vv);
            if (loai == TtgLoaiVai.CayRuong)
            {
                if (khuId != "ruong") return false; string crop = TtgThoai.GocVai(vv);
                for (int i = 0; i < t.Plots.Count; i++) if (t.Plots[i].State == "ripe" && t.Plots[i].Crop == crop) return true;
                return false;
            }
            if (loai == TtgLoaiVai.CayCanh) return TtgThoai.KhuCoTranh(khuDef, vv.Tranh, khuCo);
            if (goi && loai == TtgLoaiVai.CuDan) return true;
            return nguoi.Exists(n => n.Vai == v && n.Dien == null && !n.Luoi);
        }

        void DienFrame(Game g, float dt)
        {
            if (chon != null && dien.Count < TtgThoai.DOAN_CUNG_LUC && (dienCho -= dt) <= 0)
            {
                dienCho = 2.5f + (float)prnd.NextDouble() * 4;
                BatDau(g);
            }
            for (int i = dien.Count - 1; i >= 0; i--) if (!DienBuoc(dien[i], dt)) dien.RemoveAt(i);
        }

        /// <summary>Bắt đầu một đoạn: đoạn đã rút sẵn trước, không thì chọn mới; gọi người cho từng vai, chọn chỗ gom xa đoạn đang diễn</summary>
        void BatDau(Game g)
        {
            TtgChuDe c = null; TtgDoan d = null;
            var nc = NguCanhKhu(g, false);
            while (dienHang.Count > 0 && d == null)
            {
                var (hc, hd) = dienHang[0]; dienHang.RemoveAt(0);
                if (TtgChonThoai.DuDieuKien(hc, hd, nc)) { c = hc; d = hd; }
            }
            if (d == null) (c, d) = chon.Chon(nc, x => dien.Exists(y => y.D == x));
            if (d == null) return;
            var dn = new Dien { C = c, D = d };
            var bt = BoTri; var t = g.TL;
            foreach (var v in d.Vai)
            {
                var vv = bt.Vai[v]; var loai = TtgThoai.LoaiVai(vv);
                if (loai == TtgLoaiVai.CayRuong || loai == TtgLoaiVai.CayCanh) { if (!ChoCay(t, vv, out var at)) return; dn.Cay[v] = at; continue; }
                Ng ai = null; float best = float.MaxValue;
                foreach (var n in nguoi) if (n.Vai == v && n.Dien == null && !n.Luoi && !dn.Ai.ContainsValue(n)) { float dd = (float)prnd.NextDouble(); if (dd < best) { best = dd; ai = n; } }
                if (ai == null) return;
                dn.Ai[v] = ai;
            }
            // Chỗ gom: chỗ cây (nếu có vai cây) hay người đầu tiên; xa các đoạn đang diễn
            Vector2 tam = dn.Cay.Count > 0 ? First(dn.Cay.Values) : dn.Ai.Count > 0 ? First(dn.Ai.Values).Pos : Vector2.zero;
            foreach (var o in dien) if (DatXa(o.Tam, tam) < DIEN_XA * Z) return;
            dn.Tam = tam;
            // Người đầu đứng lại (hay tới gần cây), người khác tới điểm trống gần nhất quanh chỗ gom; ai không có chỗ gần thì thôi đoạn này
            bool dau = dn.Cay.Count == 0; var di = new List<(Ng n, int p)>(); var giu = new List<int>();
            foreach (var n in dn.Ai.Values)
            {
                if (dau) { dau = false; di.Add((n, -1)); continue; }
                int p = ChonDiem(n, tam, 280 * Z);
                if (p < 0 && DatXa(n.Pos, tam) > 400 * Z) { foreach (var q in giu) diemGiu[q] = false; return; }
                if (p >= 0) { diemGiu[p] = true; giu.Add(p); }
                di.Add((n, p));
            }
            foreach (var q in giu) diemGiu[q] = false;
            foreach (var (n, p) in di)
            {
                n.Dien = dn; n.Cho = float.MaxValue;
                if (p < 0) { if (n.Di) { n.Di = false; n.To = n.Pos; } } else DiToi(n, p);
            }
            chon.DaDien(c, d); dien.Add(dn);
        }

        static T First<T>(IEnumerable<T> xs) { foreach (var x in xs) return x; return default; }

        /// <summary>Chỗ nói của vai cây: ô chín của cây đó ở Linh điền, hay vật mang tranh cây cảnh của khu (lấy ngẫu nhiên)</summary>
        bool ChoCay(TlState t, TtgVai vv, out Vector2 at)
        {
            at = default; var l = new List<Vector2>();
            if (TtgThoai.LoaiVai(vv) == TtgLoaiVai.CayRuong)
            {
                string crop = TtgThoai.GocVai(vv);
                if (khuDef.Ruong != null) foreach (var o in khuDef.Ruong) if (o.N - 1 < t.Plots.Count && t.Plots[o.N - 1].State == "ripe" && t.Plots[o.N - 1].Crop == crop) l.Add(new Vector2((float)o.CayX, (float)(o.CayY - 2.5 * 64 * khuDef.Z)));
            }
            else foreach (var v in khuDef.Vat) if (v.Co <= khuCo && v.T == vv.Tranh) l.Add(new Vector2((float)v.X, (float)(v.Y - v.W * 1.1)));
            if (l.Count == 0) return false;
            at = l[prnd.Next(l.Count)]; return true;
        }

        /// <summary>
        /// Một nhịp của đoạn: gom (đợi mọi người tới, tối đa 6 giây), quay mặt vào nhau, rồi từng câu theo nhịp của quy-cach.md (câu hiện
        /// 0,96 giây cộng 0,048 giây mỗi chữ cái, kẹp 1,44–3,6; nghỉ 0,32; câu chốt giữ thêm 1,52; câu trước mờ trong 0,45; người nói nhún
        /// hai nhịp). Xong thì tản ra. Trả false khi đoạn đã xong
        /// </summary>
        bool DienBuoc(Dien d, float dt)
        {
            // Bong bóng cũ mờ dần
            if (d.BubCu != null) { d.BubCuT -= dt; d.BubCu.style.opacity = Mathf.Clamp01(d.BubCuT / (float)TtgThoai.MO_CU); if (d.BubCuT <= 0) { d.BubCu.RemoveFromHierarchy(); d.BubCu = null; } else DatBong(d.BubCu, d.BubCuAt); }
            if (d.Bub != null) DatBong(d.Bub, d.BubAt = DauVai(d, d.D.Loi[d.Cau].Vai));
            if (!d.Noi)
            {
                d.Gom += dt;
                bool toi = true; foreach (var n in d.Ai.Values) if (n.Di) toi = false;
                if (!toi && d.Gom < GOM_MAX) return true;
                // Quay mặt vào giữa nhóm
                Vector2 tam = Vector2.zero; int k = 0; foreach (var n in d.Ai.Values) { tam += n.Pos; k++; } foreach (var c in d.Cay.Values) { tam += c; k++; }
                if (k > 0) tam /= k;
                foreach (var n in d.Ai.Values) { if (n.Di) { n.Di = false; n.To = n.Pos; } if (Mathf.Abs(tam.x - n.Pos.x) > 2) n.Trai = tam.x < n.Pos.x; else if (d.Ai.Count == 1 && d.Cay.Count > 0) n.Trai = First(d.Cay.Values).x < n.Pos.x; }
                d.Noi = true; d.Cau = 0; d.T = 0; d.Nghi = false; NoiCau(d);
                return true;
            }
            d.T += dt;
            var loi = d.D.Loi; bool chot = d.Cau == loi.Length - 1; float dur = (float)TtgThoai.ThoiGianCau(loi[d.Cau].Cau, chot);
            if (!d.Nghi && d.T >= dur)
            {
                if (chot) { KetThuc(d); return false; }
                d.Nghi = true; d.T = 0;
            }
            else if (d.Nghi && d.T >= TtgThoai.NGHI) { d.Nghi = false; d.T = 0; d.Cau++; NoiCau(d); }
            return true;
        }

        /// <summary>Câu thứ d.Cau: bong bóng mới trên đầu người nói (hay trên cây), bong bóng trước mờ đi; người nói nhún hai nhịp</summary>
        void NoiCau(Dien d)
        {
            var (vai, cau) = d.D.Loi[d.Cau];
            if (d.Bub != null) { d.BubCu?.RemoveFromHierarchy(); d.BubCu = d.Bub; d.BubCuAt = d.BubAt; d.BubCuT = (float)TtgThoai.MO_CU; }
            d.Bub = Bong(cau, 24); d.Bub.style.position = Position.Absolute; d.Bub.style.maxWidth = 420;
            d.Bub.style.translate = new Translate(Length.Percent(-50), Length.Percent(-100)); Phong(d.Bub, CtlK, 50, 100); khuBub.Add(d.Bub);
            d.BubAt = DauVai(d, vai); DatBong(d.Bub, d.BubAt);
            if (d.Ai.TryGetValue(vai, out var n)) n.Nhun = 0.5f;
        }

        /// <summary>Đỉnh đầu của vai (tọa độ khung)</summary>
        Vector2 DauVai(Dien d, string vai)
        {
            if (d.Ai.TryGetValue(vai, out var n)) return new Vector2(n.Pos.x, n.Pos.y - n.Cao - 4 * Z);
            return d.Cay.TryGetValue(vai, out var c) ? c : d.Tam;
        }

        void DatBong(VisualElement b, Vector2 at) { var p = KhuMan(at.x, at.y); b.style.left = KepBong(b, p.x); b.style.top = p.y - 18; }
        /// <summary>
        /// Tâm ngang của bong bóng (đặt giữa theo translate −50%, phóng CtlK) kẹp cho cả bóng nằm trong màn, cách mép 8; màn dọc chỉ thấy một phần
        /// khung nên người đứng sát mép màn hay gặp. Bóng chưa đo được cỡ thì để nguyên
        /// </summary>
        float KepBong(VisualElement b, float x)
        {
            float w = khuHost.resolvedStyle.width, bw = b.resolvedStyle.width * b.resolvedStyle.scale.value.x;
            if (float.IsNaN(w) || float.IsNaN(bw) || bw < 2) return x;
            float half = bw / 2 + 8; return half * 2 >= w ? w / 2 : Mathf.Clamp(x, half, w - half);
        }

        void KetThuc(Dien d)
        {
            d.Bub?.RemoveFromHierarchy(); d.BubCu?.RemoveFromHierarchy();
            foreach (var n in d.Ai.Values) { n.Dien = null; n.Cho = 1.5f + (float)prnd.NextDouble() * 3; }
        }
    }
}
