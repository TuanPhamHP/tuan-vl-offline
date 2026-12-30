// Tiểu Thế Giới bản 2 (docs/thiet-ke/giao-dien/tieu-the-gioi-2.md, mục Kiểm tra của style-moi/prompt-agent-code.md): mọi tên tranh trong
// bo-tri.json có tệp trong Pack2; 30 câu quảng cáo mỗi câu đúng một biển; loại biển có câu thì có ô chữ; vai trong thoai.json có trong
// bo-tri.json; mọi khóa tranh trong mã có tệp. Cùng các phép tính thuần của Present/TtgBoTri.cs, TtgThoai.cs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using LacKiem.Data;
using LacKiem.Present;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TtgPack2Tests
    {
        static string dir;
        static TtgBoTri bt;
        static TtgThoai th;

        static bool Load()
        {
            if (bt != null) return true;
            string root; try { root = TestUtil.RepoRoot(); } catch (DirectoryNotFoundException) { return false; }
            dir = Path.Combine(root, "Assets", "Game", "Art", "TieuTheGioi", "Pack2");
            string a = Path.Combine(dir, "bo-tri.json"), b = Path.Combine(dir, "thoai.json");
            if (!File.Exists(a) || !File.Exists(b)) return false;
            // Tệp LFS chưa kéo về thì chỉ là con trỏ, bỏ qua
            string ja = File.ReadAllText(a), jb = File.ReadAllText(b);
            if (ja.StartsWith("version https://git-lfs") || jb.StartsWith("version https://git-lfs")) return false;
            bt = TtgBoTri.Parse(ja); th = TtgThoai.Parse(jb);
            return true;
        }

        static void Need() { if (!Load()) Assert.Ignore("không có Pack2 (chưa git lfs pull?)"); }
        static bool Has(string name) => File.Exists(Path.Combine(dir, name + ".png"));

        [Test]
        public void DocDuBoTriVaThoai()
        {
            Need();
            Assert.AreEqual(2688, bt.KhungW); Assert.AreEqual(1328, bt.KhungH);
            Assert.AreEqual(17, bt.Khu.Length, "17 khu");
            // Map cỡ 3 vẽ 48 ô: hai chỗ luống còn lại của thiết kế nằm trên biển đã nướng vào nền map_3 (tieu-the-gioi-2.md mục 11, Tools/Ttg/chinh_bo_tri.py)
            Assert.AreEqual(6, bt.MapOf(1).Ruong.Length); Assert.AreEqual(36, bt.MapOf(2).Ruong.Length); Assert.AreEqual(48, bt.MapOf(3).Ruong.Length);
            Assert.AreEqual(60, bt.KhuOf("ruong").Ruong.Length, "Linh điền 60 ô");
            Assert.AreEqual(9, bt.Khu.Count(k => k.Nut != null), "9 khu có nút vàng");
            Assert.AreEqual(30, bt.QuangCao.Count);
            Assert.AreEqual(25, th.ChuDe.Length); Assert.AreEqual(400, th.ChuDe.Sum(c => c.Doan.Length));
            Assert.AreEqual(1690, th.ChuDe.Sum(c => c.Doan.Sum(d => d.Loi.Length)));
        }

        [Test]
        public void MoiTranhTrongBoTriCoTep()
        {
            Need();
            var miss = new SortedSet<string>(StringComparer.Ordinal);
            void Chk(string n) { if (!Has(n)) miss.Add(n); }
            void Vats(IEnumerable<TtgVat> vat)
            {
                foreach (var v in vat)
                {
                    if (v.LaLoi) { for (int c = 1; c <= 12; c++) Chk(TtgBoTri.TenLoi(c)); continue; }
                    if (v.Toa) for (int d = 1; d <= 3; d++) Chk(TtgBoTri.TenTep(v, d)); else Chk(v.T);
                }
            }
            for (int co = 1; co <= 3; co++)
            {
                Vats(bt.MapOf(co).Vat);
                for (int x = 0; x < 3; x++) for (int y = 0; y < 2; y++) Chk($"map_{co}_{x}{y}");
            }
            foreach (var k in bt.Khu) { Vats(k.Vat); Chk($"nen_{k.Id}_0"); Chk($"nen_{k.Id}_1"); }
            Chk("o_ruong"); Chk("o_ruong_khoa"); Chk("cay_mam");
            foreach (var c in TheLuc.CROPS) { Chk($"cay_{c.Id}_1"); Chk($"cay_{c.Id}_2"); }
            foreach (var v in bt.Vai.Values)
            {
                if (v.Cao <= 0) { Chk(v.Tranh); continue; }
                if (TtgThoai.LoaiVai(v) == TtgLoaiVai.LinhThu) foreach (var s in TtgKeys.KHUNG_LINH_THU) Chk(v.Tranh + s);
                else { Chk(TtgBoTri.TenTepVai(v, "0")); Chk(TtgBoTri.TenTepVai(v, "1")); }
            }
            foreach (var d in bt.DoNghe.Keys) Chk("do_" + d);
            foreach (var b in bt.OChu.Keys) Chk(b);
            CollectionAssert.IsEmpty(miss, "thiếu tranh: " + string.Join(", ", miss));
        }

        /// <summary>Cỡ ảnh PNG (đọc đầu tệp)</summary>
        static (int w, int h) CoAnh(string name)
        {
            var b = new byte[24];
            using (var f = File.OpenRead(Path.Combine(dir, name + ".png"))) f.Read(b, 0, 24);
            return ((b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19], (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23]);
        }

        [Test]
        public void RuongMoThemLienCanhCumCu()
        {
            // Mỗi luống (6 ô liền số) mở sau phải nằm sát một luống đã mở: tâm ô gần nhất cách không quá 1,15 bề rộng ô (cách một lối giữa
            // hai luống), để ô mở thêm xếp liền mạch với cụm cũ thay vì nhảy sang góc khác của ruộng (chủ dự án 30/12/2026)
            Need();
            foreach (var (ten, ruong) in new[] { ("màn Linh điền", bt.KhuOf("ruong").Ruong), ("map cỡ 3", bt.MapOf(3).Ruong) })
            {
                for (int i = 0; i < ruong.Length; i++) Assert.AreEqual(i + 1, ruong[i].N, ten + ": số ô theo thứ tự");
                for (int l = 1; l * 6 < ruong.Length; l++)
                {
                    double gan = double.MaxValue;
                    for (int i = l * 6; i < l * 6 + 6; i++)
                        for (int j = 0; j < l * 6; j++) gan = Math.Min(gan, Math.Sqrt(Math.Pow(ruong[i].X - ruong[j].X, 2) + Math.Pow(ruong[i].Y - ruong[j].Y, 2)));
                    Assert.LessOrEqual(gan, ruong[0].W * 1.15, $"{ten}: luống {l + 1} nằm xa cụm luống đã mở");
                }
            }
        }

        [Test]
        public void VatKhongDeLenORuong()
        {
            // Màn Linh điền: không vật nào (biển, tòa ở dáng lớn nhất, cây, đèn) che tâm một ô ruộng; mặt ô là hình thoi rộng w, cao 0,6w tính cả bờ
            Need();
            var k = bt.KhuOf("ruong");
            foreach (var v in k.Vat)
            {
                var (w0, h0) = v.LaLoi ? CoAnh(TtgBoTri.TenLoi(12)) : CoAnh(TtgBoTri.TenTep(v, 3));
                double w = v.LaLoi ? v.H * w0 / h0 : TtgBoTri.Rong(v, 3), h = w * h0 / w0;
                foreach (var o in k.Ruong)
                {
                    double cx = o.X, cy = o.Y - o.W * 0.3;
                    Assert.IsFalse(cx > v.X - w / 2 && cx < v.X + w / 2 && cy > v.Y - h && cy < v.Y, $"{v.T} ở ({v.X}, {v.Y}) che ô {o.N}");
                }
            }
        }

        [Test]
        public void CaiDatNhapTranh()
        {
            // .meta của Pack2: bản web nén ASTC 6×6 (50) như mọi texture web, không dùng 8×8 (51) của gói xuất (vỡ viền khi phóng); mipmap
            // đúng luật TtgKeys.CoMipmap (vật neo đáy mà map tổng vẽ thu nhỏ). Editor/BuildWeb.WebTextures đặt lại khi nhập, test giữ .meta khớp
            Need();
            var sai = new List<string>();
            foreach (var f in Directory.GetFiles(dir, "*.png.meta"))
            {
                string name = Path.GetFileName(f); name = name.Substring(0, name.Length - ".png.meta".Length);
                string m = File.ReadAllText(f).Replace("\r\n", "\n");
                var web = Regex.Match(m, @"buildTarget: WebGL\n(?:\s+\w+: [^\n]*\n)*?\s+textureFormat: (-?\d+)");
                if (!web.Success || web.Groups[1].Value != "50") sai.Add(name + " (WebGL " + (web.Success ? web.Groups[1].Value : "?") + ")");
                var piv = Regex.Match(m, @"spritePivot: \{x: ([\d.]+), y: ([\d.]+)\}");
                bool day = piv.Success && double.Parse(piv.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture) < 0.01;
                bool mip = Regex.IsMatch(m, @"enableMipMap: 1");
                if (mip != TtgKeys.CoMipmap(name, day)) sai.Add(name + (mip ? " (thừa mipmap)" : " (thiếu mipmap)"));
            }
            CollectionAssert.IsEmpty(sai, "cài đặt nhập sai: " + string.Join(", ", sai.Take(20)));
        }

        [Test]
        public void QuangCaoMoiCauDungMotBien()
        {
            Need();
            var dem = new Dictionary<int, int>();
            foreach (var k in bt.Khu) foreach (var v in k.Vat) if (v.Qc > 0) dem[v.Qc] = (dem.TryGetValue(v.Qc, out var n) ? n : 0) + 1;
            for (int i = 1; i <= 30; i++)
            {
                Assert.IsTrue(bt.QuangCao.ContainsKey(i), "thiếu câu quảng cáo " + i);
                Assert.AreEqual(1, dem.TryGetValue(i, out var n) ? n : 0, $"câu {i} phải treo đúng một biển trong khu[]");
            }
            CollectionAssert.IsSubsetOf(dem.Keys.ToList(), bt.QuangCao.Keys.ToList(), "biển trỏ tới câu không có");
        }

        [Test]
        public void LoaiBienCoQcThiCoOChu()
        {
            Need();
            foreach (var vat in bt.Khu.Select(k => k.Vat).Concat(new[] { 1, 2, 3 }.Select(c => bt.MapOf(c).Vat)))
                foreach (var v in vat)
                    if (v.Qc > 0)
                    {
                        Assert.IsTrue(bt.OChu.TryGetValue(v.T, out var o), "biển " + v.T + " không có ô chữ");
                        Assert.IsTrue(o.L >= 0 && o.T >= 0 && o.R <= 1 && o.B <= 1 && o.L < o.R && o.T < o.B, "ô chữ sai " + v.T);
                    }
        }

        [Test]
        public void VaiTrongThoaiCoTrongBoTri()
        {
            Need();
            foreach (var c in th.ChuDe)
                foreach (var d in c.Doan)
                {
                    foreach (var v in d.Vai)
                    {
                        Assert.IsTrue(bt.Vai.ContainsKey(v), $"vai {v} của đoạn {d.Id} không có trong bo-tri.json");
                        Assert.IsTrue(th.TenVai.ContainsKey(v), $"vai {v} của đoạn {d.Id} không có tên");
                    }
                    Assert.IsTrue(d.Khi == null || d.Khi == "dem" || d.Khi == "mua", "khi lạ ở " + d.Id);
                    Assert.That(d.Loi.Length, Is.InRange(2, 6), "số câu của " + d.Id);
                }
            var khu = new HashSet<string>(bt.Khu.Select(k => k.Id));
            foreach (var c in th.ChuDe) foreach (var o in c.O) Assert.IsTrue(khu.Contains(o), $"chủ đề {c.Id} trỏ tới khu lạ {o}");
            // Vai cây ruộng trỏ tới cây có trong luật, vai linh thú trỏ tới loài có trong luật
            foreach (var v in bt.Vai.Values)
            {
                var t = TtgThoai.LoaiVai(v);
                if (t == TtgLoaiVai.CayRuong) Assert.IsNotNull(TheLuc.Crop(TtgThoai.GocVai(v)), "cây lạ " + v.Id);
                if (t == TtgLoaiVai.LinhThu) Assert.IsNotNull(TheLuc.Kind(TtgThoai.GocVai(v)), "loài lạ " + v.Id);
            }
        }

        [Test]
        public void MoiKhoaTranhTrongMaCoTep()
        {
            Need();
            var miss = TtgKeys.All().Where(k => !Has(k)).Distinct().ToList();
            CollectionAssert.IsEmpty(miss, "thiếu tranh: " + string.Join(", ", miss));
            // Chuỗi trọn vẹn truyền thẳng vào hàm lấy tranh trong giao diện Tiểu Thế Giới
            var ui = Path.Combine(TestUtil.RepoRoot(), "Assets", "Game", "Runtime", "UI");
            var re = new Regex(@"(?:TtgArt\.Tex|TtgArt\.Sprite|\bPic|\bIconBtn|\bArtBtn|\bTtgPic)\(\s*""([a-z0-9_]+)""\s*[,)]");
            var files = Directory.GetFiles(ui, "TheLucView*.cs").Concat(Directory.GetFiles(ui, "TtgUi*.cs"));
            var bad = new SortedSet<string>(StringComparer.Ordinal);
            foreach (var f in files) foreach (Match m in re.Matches(File.ReadAllText(f))) if (!Has(m.Groups[1].Value)) bad.Add(Path.GetFileName(f) + ": " + m.Groups[1].Value);
            CollectionAssert.IsEmpty(bad, "khóa tranh trong mã không có tệp: " + string.Join(", ", bad));
        }

        [Test]
        public void NhomGoiTheoTen()
        {
            Need();
            // Mỗi tệp Pack2 thuộc đúng một nhóm: 18 mảnh map chia 3 gói, 34 nền khu chia 17 gói, còn lại vào gói chung
            var names = Directory.GetFiles(dir).Where(f => f.EndsWith(".png") || f.EndsWith(".json")).Select(Path.GetFileNameWithoutExtension).ToList();
            var groups = names.GroupBy(GroupOf).ToDictionary(g => g.Key, g => g.Count());
            for (int c = 1; c <= 3; c++) Assert.AreEqual(6, groups["map" + c], "nền map cỡ " + c);
            foreach (var k in bt.Khu) Assert.AreEqual(2, groups["nen_" + k.Id], "nền khu " + k.Id);
            Assert.AreEqual(1 + 3 + 17, groups.Count);
            Assert.AreEqual(names.Count - 18 - 34, groups["chung"]);
        }

        /// <summary>Bản sao TtgArt.GroupOf (Runtime không biên dịch được ngoài Unity): sửa một bên thì sửa cả hai</summary>
        static string GroupOf(string name)
        {
            if (name.Length > 5 && name.StartsWith("map_") && name[4] >= '1' && name[4] <= '9' && name[5] == '_') return "map" + name[4];
            if (name.StartsWith("nen_")) { int i = name.LastIndexOf('_'); if (i > 4) return name.Substring(0, i); }
            return "chung";
        }

        [Test]
        public void TenTepToaVaHienORuong()
        {
            var toa = new TtgVat { T = "toa_kho", W = 100, Toa = true };
            Assert.AreEqual("toa_kho_1", TtgBoTri.TenTep(toa, 1)); Assert.AreEqual("toa_kho_3", TtgBoTri.TenTep(toa, 3));
            Assert.AreEqual(82, TtgBoTri.Rong(toa, 1), 1e-9); Assert.AreEqual(92, TtgBoTri.Rong(toa, 2), 1e-9); Assert.AreEqual(100, TtgBoTri.Rong(toa, 3), 1e-9);
            Assert.AreEqual("toa_quan_an", TtgBoTri.TenTep(new TtgVat { T = "toa_quan_an", W = 50 }, 2), "tòa một dáng giữ đúng tên");
            Assert.AreEqual("loi_07", TtgBoTri.TenTep(new TtgVat { T = "loi", H = 30 }, 1, 7));
            // 24 ô mở: luống 5 khóa hiện, luống 6 trở đi để trống
            Assert.AreEqual(TtgOHien.Mo, TtgBoTri.OHien(24, 24)); Assert.AreEqual(TtgOHien.Khoa, TtgBoTri.OHien(30, 24)); Assert.AreEqual(TtgOHien.An, TtgBoTri.OHien(31, 24));
            // 4 ô mở: phần còn lại của luống 1 và cả luống 2 hiện khóa
            Assert.AreEqual(TtgOHien.Khoa, TtgBoTri.OHien(5, 4)); Assert.AreEqual(TtgOHien.Khoa, TtgBoTri.OHien(12, 4)); Assert.AreEqual(TtgOHien.An, TtgBoTri.OHien(13, 4));
            Assert.AreEqual(TtgOHien.Mo, TtgBoTri.OHien(60, 60));
        }

        [Test]
        public void DiemTrongVungVaBamKhu()
        {
            Need();
            var sq = new[] { (0.0, 0.0), (10.0, 0.0), (10.0, 10.0), (0.0, 10.0) };
            Assert.IsTrue(TtgBoTri.TrongVung(sq, 5, 5)); Assert.IsFalse(TtgBoTri.TrongVung(sq, 11, 5)); Assert.IsFalse(TtgBoTri.TrongVung(sq, 5, -1));
            foreach (var k in bt.Khu)
            {
                double cx = k.Vung.Average(p => p.X), cy = k.Vung.Average(p => p.Y);
                Assert.IsTrue(TtgBoTri.TrongVung(k.Vung, cx, cy), "tâm vùng " + k.Id);
                var hit = bt.KhuTai(cx, cy, 3); Assert.IsNotNull(hit, "bấm tâm " + k.Id);
                if (k.MoTuCo > 1) Assert.AreNotEqual(k.Id, bt.KhuTai(cx, cy, 1)?.Id, "khu chưa mở ở cỡ 1 không bấm được: " + k.Id);
            }
            // Phủ màn: màn rộng hơn tỉ lệ khung thì theo bề rộng, kẹp dịch không hở mép
            double k0 = bt.PhuMan(1600, 900); Assert.AreEqual(Math.Max(1600 / 2688.0, 900 / 1328.0), k0, 1e-12);
            Assert.AreEqual(0, TtgBoTri.KepDich(50, 2000, 1600)); Assert.AreEqual(-400, TtgBoTri.KepDich(-900, 2000, 1600));
        }

        [Test]
        public void ChenNguoiTheoY()
        {
            var y = new List<double> { 100, 200, 300 };
            Assert.AreEqual(0, TtgBoTri.ChoChen(y, 50)); Assert.AreEqual(2, TtgBoTri.ChoChen(y, 250)); Assert.AreEqual(3, TtgBoTri.ChoChen(y, 300)); Assert.AreEqual(3, TtgBoTri.ChoChen(y, 999));
        }

        [Test]
        public void ChuBienKhongNgatGiuaChuVaVuaO()
        {
            Need();
            // Đo giả: mỗi ký tự rộng 0,55 cỡ chữ
            Func<string, double> rong = s => s.Length * 0.55;
            foreach (var kv in bt.QuangCao)
            {
                var (dong, co) = TtgBoTri.ChuBien(kv.Value.To, 200, 90, rong);
                Assert.AreEqual(kv.Value.To.Split(' ').Where(t => t.Length > 0).ToArray(), string.Join(" ", dong).Split(' '), "không mất, không ngắt chữ: " + kv.Key);
                if (co > 8)
                {
                    Assert.LessOrEqual(dong.Max(d => rong(d)) * co, 200 * TtgBoTri.CHU_RONG + 1e-6, "tràn ngang " + kv.Key);
                    Assert.LessOrEqual(dong.Length * co * TtgBoTri.GIAN_DONG, 90 * TtgBoTri.CHU_CAO + 1e-6, "tràn dọc " + kv.Key);
                }
            }
            var (d2, _) = TtgBoTri.ChiaDeu(new[] { "Ăn", "No", "Mới", "Trả", "Tiền" }, 2, rong);
            Assert.AreEqual(2, d2.Length); Assert.AreEqual("Ăn No Mới", d2[0]); Assert.AreEqual("Trả Tiền", d2[1]);
        }

        [Test]
        public void NhipNoi()
        {
            Assert.AreEqual(TtgThoai.CAU_MIN, TtgThoai.ThoiGianCau("Thiếu."), 1e-9, "câu ngắn kẹp dưới");
            Assert.AreEqual(TtgThoai.CAU_MAX, TtgThoai.ThoiGianCau(new string('a', 200)), 1e-9, "câu dài kẹp trên");
            Assert.AreEqual(0.96 + 0.048 * 20, TtgThoai.ThoiGianCau(new string('b', 20)), 1e-9);
            Assert.AreEqual(7, TtgThoai.SoChuCai("Ăn no, rồi!"), "chỉ đếm chữ cái");
            Assert.AreEqual(TtgThoai.CAU_MIN + TtgThoai.GIU_CHOT, TtgThoai.ThoiGianCau("Ừ.", true), 1e-9, "câu chốt giữ thêm");
            var d = new TtgDoan { Loi = new[] { ("a", "Ừ."), ("b", "Ừ.") } };
            Assert.AreEqual(TtgThoai.CAU_MIN * 2 + TtgThoai.NGHI + TtgThoai.GIU_CHOT, TtgThoai.ThoiGianDoan(d), 1e-9);
            // Đêm 19:00–05:00 GMT+7
            double ngay = Economy.SIM_EPOCH - (Economy.SIM_EPOCH + Economy.TZ_OFFSET_H * 3600e3) % 86400e3;
            Assert.IsTrue(TtgThoai.LaDem(ngay + 2 * 3600e3)); Assert.IsFalse(TtgThoai.LaDem(ngay + 12 * 3600e3));
            Assert.IsTrue(TtgThoai.LaDem(ngay + 19 * 3600e3)); Assert.IsFalse(TtgThoai.LaDem(ngay + 5 * 3600e3));
        }

        [Test]
        public void ChonThoaiTheoKhuDemMuaKhachVaVai()
        {
            Need();
            var chon = new TtgChonThoai(th, 7);
            var n = new TtgChonThoai.NguCanh { Khu = "ben", CoKhach = false };
            for (int i = 0; i < 200; i++)
            {
                var (c, d) = chon.Chon(n); Assert.IsNotNull(d);
                Assert.IsTrue(c.DienO("ben"), "đúng khu"); Assert.AreNotEqual("khach", c.Id, "không khách thì không diễn chủ đề khách");
                Assert.IsNull(d.Khi, "ngày khô thì không diễn đoạn đêm, mưa"); chon.DaDien(c, d);
            }
            n = new TtgChonThoai.NguCanh { Khu = "ben", CoKhach = true, Dem = true, Mua = true };
            var seen = new HashSet<string>();
            for (int i = 0; i < 2000; i++) { var (c, d) = chon.Chon(n); seen.Add(c.Id); if (d.Khi != null) seen.Add("khi:" + d.Khi); chon.DaDien(c, d); }
            Assert.IsTrue(seen.Contains("khach") && seen.Contains("khi:dem") && seen.Contains("khi:mua"), string.Join(",", seen));
            // Chỉ cư dân có mặt: không đoạn nào gọi linh thú hay cây
            var cuDan = new HashSet<string>(bt.Vai.Values.Where(v => TtgThoai.LoaiVai(v) == TtgLoaiVai.CuDan).Select(v => v.Id));
            n = new TtgChonThoai.NguCanh { Khu = "cu", CoVai = cuDan.Contains };
            for (int i = 0; i < 300; i++) { var (c, d) = chon.Chon(n); Assert.IsNotNull(d); Assert.IsTrue(d.Vai.All(cuDan.Contains)); chon.DaDien(c, d); }
            // Không ai có mặt: không đoạn nào
            Assert.IsNull(chon.Chon(new TtgChonThoai.NguCanh { Khu = "cu", CoVai = _ => false }).doan);
        }

        [Test]
        public void KhongLapTruocNuaKho()
        {
            Need();
            var cd = th.ChuDeOf("an"); int w = TtgChonThoai.CuaSo(cd);
            Assert.AreEqual((cd.Doan.Length + 1) / 2, w);
            var chon = new TtgChonThoai(th, 11);
            var n = new TtgChonThoai.NguCanh { Khu = "an" };
            var lich = new Dictionary<string, List<string>>();
            for (int i = 0; i < 3000; i++)
            {
                var (c, d) = chon.Chon(n); chon.DaDien(c, d);
                if (!lich.TryGetValue(c.Id, out var l)) lich[c.Id] = l = new List<string>();
                int last = l.LastIndexOf(d.Id);
                if (last >= 0) Assert.GreaterOrEqual(l.Count - last, TtgChonThoai.CuaSo(c), $"đoạn {d.Id} lặp sớm trong chủ đề {c.Id}");
                l.Add(d.Id);
            }
        }
    }
}
