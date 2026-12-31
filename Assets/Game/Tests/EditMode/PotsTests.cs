// Thuốc JX2 (chủ dự án chốt 29/12/2026, docs/thiet-ke/kinh-te.md mục 3.1): bảng theo usable.txt của server, hồi dần đúng điểm và thời gian,
// Cửu Chuyển hồi đầy, giãn cách và bộ phần trăm chỉ khi PK, hệ số nội lực theo tâm pháp, giá, mua, quái không rơi thuốc, túi Ngự Các.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PotsTests
    {
        const double DT = 0.05;

        static Game NewG(string sect = "tanthu", string branch = "", double lvl = 40)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl; c.Sect = sect; c.Branch = branch;
            return new Game(c, 1);
        }
        /// <summary>Chạy sec giây; giữ CombatT thấp để không có hồi phục khi nghỉ (2% mỗi giây) xen vào số đo</summary>
        static void Step(Game g, double sec)
        {
            for (int i = 0, n = (int)Math.Round(sec / DT); i < n; i++) { g.CombatT = 0; g.Tick(DT); g.Events.Clear(); }
        }

        /// <summary>Bán bình thuốc cho tiệm ở Túi đồ (chủ dự án chốt 31/12/2026): nửa giá Dược sư làm tròn xuống, bán ở mọi nơi; Cửu Chuyển không bán</summary>
        [Test]
        public void BanThuocNuaGiaDuocSu()
        {
            Assert.AreEqual(512, Economy.PotSellPrice("hp", 0), 1e-9, "Kim Sáng Tán mua 1.024 đồng");
            foreach (var k in new[] { "hp", "mp", "hm" })
                for (int t = 0; t < Economy.PotTiers(k); t++) Assert.AreEqual(Math.Floor(Economy.Pot(k, t).Price / 2), Economy.PotSellPrice(k, t), 1e-9, k + t);
            Assert.AreEqual(0, Economy.PotSellPrice("cc", 0), 1e-9, "Cửu Chuyển không có giá Dược sư");
            var g = NewG(); var c = g.C; Chars.PotRowOf(c, "mp")[2] = 10; double money = c.Money, price = Economy.PotSellPrice("mp", 2);
            Assert.AreEqual(4 * price, g.SellPot("mp", 4, 2), 1e-9);
            Assert.AreEqual(6, Chars.PotRowOf(c, "mp")[2], 1e-9); Assert.AreEqual(money + 4 * price, c.Money, 1e-9);
            StringAssert.Contains("Không đủ", g.SellPotWhy("mp", 7, 2) ?? ""); Assert.AreEqual(0, g.SellPot("mp", 7, 2), 1e-9);
            Chars.PotRowOf(c, "cc")[0] = 3; StringAssert.Contains("không bán", g.SellPotWhy("cc", 1, 0) ?? ""); Assert.AreEqual(0, g.SellPot("cc", 1, 0), 1e-9);
            Assert.AreEqual(3, Chars.PotRowOf(c, "cc")[0], 1e-9);
        }

        [Test]
        public void NhanVatMoiCoMuoiBinh()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            Assert.AreEqual(10, c.Pots["hp"][0], "10 Kim Sáng Tán"); Assert.AreEqual(6, c.Pots["mp"][0], "6 Tiểu Hoàn Đơn");
            CollectionAssert.AreEqual(Economy.POT_KINDS, c.Pots.Select(kv => kv.Key).ToArray(), "đủ bốn dòng thuốc");
            Assert.AreEqual(5, c.Pots["hm"].Count); Assert.AreEqual(1, c.Pots["cc"].Count);
            Assert.AreEqual(0, Chars.PotTotal(c, "hp", 1), "tính từ cấp 2 trở lên");
            Assert.AreEqual(10, Chars.PotQuick(c, "hp")); Assert.AreEqual(6, Chars.PotQuick(c, "mp"));
        }

        [Test]
        public void BangThuocTheoServer()
        {
            // usable.txt dòng 50–64, 80 và giá tiệm 30 (đồng JX2) × 10,24
            var want = new (string K, string Name, double Hp, double Mp, double HpP, double MpP, double Dur, double Cd, double Dong)[]
            {
                ("hp", "Kim Sáng Tán", 15, 0, 0, 0, 20, 0, 100), ("hp", "Chỉ Huyết Tán", 40, 0, 0, 0, 20, 0, 300), ("hp", "Bạch Vân Tán", 75, 0, 300, 0, 20, 180, 720),
                ("hp", "Thiên Hương Cẩm Tục", 600, 0, 500, 0, 10, 180, 25000), ("hp", "Hắc Ngọc Đoạn Tục Cao", 1000, 0, 1000, 0, 5, 180, 30000),
                ("mp", "Tiểu Hoàn Đơn", 0, 1, 0, 0, 10, 0, 100), ("mp", "Hoàn Dương Đơn", 0, 1, 0, 0, 20, 0, 200), ("mp", "Đại Hoàn Đơn", 0, 1, 0, 300, 30, 60, 700),
                ("mp", "Nhất Nguyên Phục Thủy Đơn", 0, 4, 0, 500, 10, 60, 23000), ("mp", "Vạn Vật Quy Nguyên Đơn", 0, 10, 0, 1000, 5, 60, 28000),
                ("hm", "Thanh Tâm Tán", 30, 1, 0, 0, 10, 0, 240), ("hm", "Ích Khí Tán", 40, 1, 0, 0, 20, 0, 480), ("hm", "Ngọc Linh Tán", 75, 2, 300, 300, 20, 180, 800),
                ("hm", "Ngũ Hoa Ngọc Lộ Hoàn", 300, 4, 500, 500, 10, 180, 30000), ("hm", "Sinh Sinh Hóa Tán", 500, 5, 800, 800, 10, 180, 35000),
            };
            var arts = new HashSet<string>();
            for (int i = 0; i < want.Length; i++)
            {
                var w = want[i]; int t = i % 5; var d = Economy.POTS[w.K][t];
                Assert.AreEqual(w.Name, d.Name); Assert.AreEqual(t + 1, d.Lv, d.Name);
                Assert.AreEqual(w.Hp, d.Hp, d.Name); Assert.AreEqual(w.Mp, d.Mp, d.Name); Assert.AreEqual(w.HpP, d.HpP, d.Name); Assert.AreEqual(w.MpP, d.MpP, d.Name);
                Assert.AreEqual(w.Dur, d.Dur, d.Name); Assert.AreEqual(w.Cd, d.Cd, d.Name); Assert.IsFalse(d.Full, d.Name);
                Assert.AreEqual(Math.Round(w.Dong * 10.24), d.Price, d.Name + ": giá");
                Assert.AreEqual("1/0/" + (2 + i), d.Jx2, d.Name); Assert.AreEqual("jx2goods:" + (750 + i), d.Art, d.Name); arts.Add(d.Art);
                Assert.IsFalse(string.IsNullOrEmpty(d.Desc), d.Name);
            }
            Assert.AreEqual(1024, Economy.POTS["hp"][0].Price); Assert.AreEqual(7373, Economy.POTS["hp"][2].Price); Assert.AreEqual(358400, Economy.POTS["hm"][4].Price);
            var cc = Economy.POTS["cc"][0];
            Assert.IsTrue(cc.Full && cc.Cd == 180 && cc.Lv == 7 && cc.Price == 0 && cc.Name == "Cửu Chuyển Hoàn Hồn Đan" && cc.Art == "jx2goods:765", "Cửu Chuyển");
            Assert.AreEqual(15, arts.Count);
            // Tổng hồi = trị × thời gian × 18/8 nhịp mỗi giây: Kim Sáng 675, Thiên Hương 13.500
            Assert.AreEqual(675, Economy.PotTotal(Economy.POTS["hp"][0], false, 1, 1, 1).Hp, 1e-9);
            Assert.AreEqual(13500, Economy.PotTotal(Economy.POTS["hp"][3], false, 1, 1, 1).Hp, 1e-9);
            // Bộ PK: Bạch Vân 3% mỗi nhịp × 45 nhịp = 135% sinh lực tối đa
            Assert.AreEqual(1.35 * 10000, Economy.PotTotal(Economy.POTS["hp"][2], true, 10000, 1, 1).Hp, 1e-6);
            // Món không có bộ PK (cấp 1, 2) khi PK vẫn hồi theo điểm
            Assert.AreEqual(675, Economy.PotTotal(Economy.POTS["hp"][0], true, 10000, 1, 1).Hp, 1e-9);
        }

        [Test]
        public void HoiDanDungDiemVaThoiGian()
        {
            var a = NewG(); var b = NewG();
            foreach (var g in new[] { a, b }) { g.Player.Hp = 10; g.Player.Mp = 1; }
            Assert.IsTrue(a.UsePot("hp", 0), "uống Kim Sáng Tán");
            Assert.AreEqual(9, a.C.Pots["hp"][0]);
            var bf = a.Player.Buffs.Single(x => x.Id == "thuoc-hp");
            Assert.AreEqual(20, bf.T); Assert.AreEqual(15 * 18.0 / 8, bf.HotHp.Value, 1e-12, "15 điểm mỗi nhịp 8 khung");
            Assert.AreEqual(10, a.Player.Hp, "không hồi ngay");
            Step(a, 10); Step(b, 10);
            Assert.AreEqual(337.5, a.Player.Hp - b.Player.Hp, 1e-6, "nửa thời gian hồi nửa lượng");
            Step(a, 15); Step(b, 15);
            Assert.AreEqual(675, a.Player.Hp - b.Player.Hp, 1e-6, "hết 20 giây hồi đúng 675 sinh lực rồi thôi");
            Assert.IsFalse(a.Player.Buffs.Any(x => x.Id == "thuoc-hp"));
            // Ngoài PK không giãn cách: uống lại ngay được
            Assert.IsTrue(a.UsePot("hp", 0)); Assert.AreEqual(0, a.PotCdLeft("hp"));
            // Uống bình cùng dòng là thay hiệu ứng cũ (cùng nhóm hiệu lực); dòng cả hai chồng lên được
            a.C.Pots["hp"][1] = 1; a.C.Pots["hm"][0] = 1;
            Assert.IsTrue(a.UsePot("hp", 1)); Assert.AreEqual(1, a.Player.Buffs.Count(x => x.Id == "thuoc-hp")); Assert.AreEqual("Chỉ Huyết Tán", a.Player.Buffs.First(x => x.Id == "thuoc-hp").Name);
            Assert.IsTrue(a.UsePot("hm", 0)); Assert.IsTrue(a.Player.Buffs.Any(x => x.Id == "thuoc-hm") && a.Player.Buffs.Any(x => x.Id == "thuoc-hp"));
        }

        [Test]
        public void NutNhanhKhongUongDe()
        {
            var g = NewG(); var p = g.Player; var c = g.C;
            c.Pots["hp"][0] = 5; c.Pots["hp"][2] = 3; c.Pots["hm"][1] = 2; p.Hp = p.St.HpMax - 300;
            // Thiếu ít: bình nhỏ nhất có tổng hồi đủ 80% phần thiếu
            Assert.AreEqual(("hp", 0), g.PotNext("hp"));
            Assert.IsTrue(g.UsePot("hp")); Assert.AreEqual(4, c.Pots["hp"][0]);
            // Dòng sinh lực đang có hiệu ứng: nút sinh lực chuyển sang dòng cả hai, rồi hết dòng thì không uống
            Assert.AreEqual(("hm", 1), g.PotNext("hp"));
            Assert.IsTrue(g.UsePot("hp")); Assert.AreEqual(1, c.Pots["hm"][1]);
            Assert.IsFalse(g.UsePot("hp"), "hai dòng đều đang có tác dụng thì không uống đè");
            // Thiếu nhiều: bình lớn nhất đủ bù
            p.Buffs.Clear(); p.Hp = 1;
            Assert.AreEqual(("hp", 2), g.PotNext("hp"));
            // Cửu Chuyển chỉ uống khi gọi đúng dòng
            c.Pots["cc"][0] = 1; c.Pots["hp"][0] = 0; c.Pots["hp"][2] = 0; c.Pots["hm"][1] = 0; p.Buffs.Clear();
            Assert.AreEqual(((string)null, -1), g.PotNext("hp"));
            Assert.IsTrue(g.UsePot("cc", 0)); Assert.AreEqual(p.St.HpMax, p.Hp); Assert.AreEqual(p.St.MpMax, p.Mp, "Cửu Chuyển hồi đầy ngay cả nội lực");
            Assert.IsFalse(g.UsePot("hp", 0), "không có bình thì không uống");
        }

        [Test]
        public void CuuChuyenHoiDay()
        {
            var g = NewG(); var p = g.Player; g.C.Pots["cc"][0] = 2; p.Hp = 1; p.Mp = 0;
            Assert.IsTrue(g.UsePot("cc", 0));
            Assert.AreEqual(p.St.HpMax, p.Hp); Assert.AreEqual(p.St.MpMax, p.Mp); Assert.AreEqual(1, g.C.Pots["cc"][0]);
            Assert.IsFalse(p.Buffs.Any(x => x.Id == "thuoc-cc"), "hồi ngay, không có hiệu ứng hồi dần");
            Assert.AreEqual(0, g.PotCdLeft("cc"), "ngoài PK không giãn cách");
            Assert.IsNotNull(g.PotWhy("cc", 0), "đang đầy thì không uống");
            p.Hp = 1; Assert.IsTrue(g.UsePot("cc", 0), "ngoài PK uống lại ngay được");
        }

        [Test]
        public void GianCachVaPhanTramChiKhiPk()
        {
            var g = NewG("thieulam", "jx2"); var p = g.Player; var c = g.C;
            c.Pots["hp"][2] = 3; c.Pots["hp"][0] = 3; c.Pots["cc"][0] = 2;
            // Đánh quái (Luyện công): Bạch Vân hồi theo điểm, không giãn cách
            Assert.IsFalse(g.PotPk); p.Hp = 1;
            Assert.IsTrue(g.UsePot("hp", 2)); Assert.AreEqual(75 * 18.0 / 8, p.Buffs.First(x => x.Id == "thuoc-hp").HotHp.Value, 1e-9); Assert.AreEqual(0, g.PotCdLeft("hp"));
            // Bật PK: bộ phần trăm (3% mỗi nhịp) và giãn cách 180 giây
            g.SetPkMode("chien1"); Assert.IsTrue(g.PotPk);
            p.Buffs.Clear(); p.Hp = 1;
            Assert.IsTrue(g.UsePot("hp", 2));
            Assert.AreEqual(0.03 * p.St.HpMax * 18 / 8, p.Buffs.First(x => x.Id == "thuoc-hp").HotHp.Value, 1e-9, "bộ PK theo phần trăm");
            Assert.AreEqual(180, g.PotCdLeft("hp")); Assert.AreEqual(180, g.PotCdFull("hp"));
            p.Buffs.Clear(); p.Hp = 1;
            Assert.IsNotNull(g.PotWhy("hp", 2), "đang giãn cách khi PK"); Assert.IsFalse(g.UsePot("hp", 0), "giãn cách tính theo dòng");
            Assert.AreEqual(((string)null, -1), g.PotNext("hp"));
            // Cửu Chuyển khi PK giãn cách 180 giây
            Assert.IsTrue(g.UsePot("cc", 0)); Assert.AreEqual(180, g.PotCdLeft("cc")); p.Hp = 1; Assert.IsFalse(g.UsePot("cc", 0));
            // Giãn cách chạy theo thời gian; về Luyện công thì không chặn nữa
            Step(g, 60); Assert.AreEqual(120, g.PotCdLeft("hp"), 1e-6);
            g.SetPkMode("luyen"); p.Buffs.Clear(); p.Hp = 1;
            Assert.IsTrue(g.UsePot("hp", 0), "về Luyện công thì uống được ngay");
        }

        [Test]
        public void NoiLucNhanHeSoTamPhap()
        {
            // Thiền Tăng (少林禅圆功 2400%): gấp 25; Thiếu Lâm Tục Gia không có dòng này: gấp 1
            Assert.AreEqual(25, Economy.MpPotK("jx3")); Assert.AreEqual(18, Economy.MpPotK("jx8")); Assert.AreEqual(2, Economy.MpPotK("jx6")); Assert.AreEqual(1, Economy.MpPotK("jx2")); Assert.AreEqual(1, Economy.MpPotK(""));
            var g = NewG("thieulam", "jx3"); var p = g.Player; p.Mp = 0;
            Assert.IsTrue(g.UsePot("mp", 0));
            Assert.AreEqual(1 * 25 * 18.0 / 8, p.Buffs.First(x => x.Id == "thuoc-mp").HotMp.Value, 1e-9);
            // Bộ PK không nhân hệ số
            g.SetPkMode("chien1"); p.Buffs.Clear(); p.Mp = 0; g.C.Pots["mp"][2] = 1;
            Assert.IsTrue(g.UsePot("mp", 2)); Assert.AreEqual(0.03 * p.St.MpMax * 18 / 8, p.Buffs.First(x => x.Id == "thuoc-mp").HotMp.Value, 1e-9);
            Assert.AreEqual(60, g.PotCdLeft("mp"), "thuốc nội lực giãn cách 60 giây khi PK");
        }

        [Test]
        public void MuaODuocSu()
        {
            var g = NewG(); var c = g.C; var p = g.Player;
            var doc = World.NPCS.Find(n => n.Role == "doctor"); c.Money = 100000;
            Assert.AreEqual(0, g.BuyPot("hp", 5, 1), "đứng xa Dược sư vẫn mua được");
            p.X = doc.X + 1; p.Y = doc.Y;
            Assert.AreEqual(5, g.BuyPot("hp", 5, 1)); Assert.AreEqual(100000 - 5 * 3072, c.Money); Assert.AreEqual(5, c.Pots["hp"][1]);
            Assert.AreEqual(2, g.BuyPot("hm", 2, 0)); Assert.AreEqual(2, c.Pots["hm"][0]);
            Assert.AreEqual(0, g.BuyPot("cc", 1, 0), "Dược sư không bán Cửu Chuyển");
            Assert.AreEqual(0, g.BuyPot("hp", 1, 4), "thiếu tiền");
            // Không đủ tiền cho n bình thì mua phần vừa đủ
            c.Money = 2500; Assert.AreEqual(2, g.BuyPot("mp", 9, 0)); Assert.AreEqual(2500 - 2048, c.Money);
        }

        [Test]
        public void QuaiKhongRoiThuocAutoMuaVaUong()
        {
            // Auto chạy 10 phút game: không món rơi nào là thuốc, không nhặt được thuốc (bảng droprate của server không có thuốc). Hết thuốc mà đủ
            // tiền thì auto về Dược sư mua thuốc giá server
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Money = 200000; c.Pots["hp"][0] = 0;
            var g = new Game(c, 7); var b = new LacKiem.Bot.Bot(g); b.Start();
            int pots = 0; double bought = 0, last = 0;
            void Run(int ticks)
            {
                for (int i = 0; i < ticks; i++)
                {
                    g.Tick(DT); b.Tick(DT);
                    foreach (var e in g.Events) { b.OnEvent(e); if (e is LootEvent le && le.Kind == "pot") pots++; }
                    g.Events.Clear();
                    foreach (var d in g.Drops) if (d.HpPot.HasValue || d.MpPot.HasValue) pots++;
                    double n = Chars.PotTotal(c, "hp"); if (n >= last + 20) bought += n - last; last = n;
                }
            }
            Run(12000);
            Assert.IsTrue(c.Stat.Kills > 100, "chạy thử không hạ được quái"); Assert.AreEqual(0, pots, "quái rơi thuốc");
            Assert.Greater(bought, 0, "hết thuốc mà đủ tiền thì auto phải mua");
            // Thuốc hồi dần: auto uống khi sinh lực dưới HpAt + POT_EARLY (0,8 với cấu hình mặc định), không uống đè lúc thuốc còn tác dụng
            var p = g.Player; p.Buffs.RemoveAll(x => x.Id.StartsWith("thuoc-")); p.Hp = p.St.HpMax * 0.7; double n0 = Chars.PotQuick(c, "hp");
            Run(10);
            Assert.IsTrue(p.Buffs.Any(x => x.Id == "thuoc-hp"), "sinh lực 70% mà auto chưa uống"); Assert.AreEqual(n0 - 1, Chars.PotQuick(c, "hp"), "uống đúng một bình");
        }

        [Test]
        public void TuiThuocNguCac()
        {
            var g = NewG(); var c = g.C;
            foreach (var id in new[] { PotBags.HAC_NGOC, PotBags.VAN_VAT, PotBags.SINH_SINH, PotBags.CUU_CHUYEN })
            {
                Assert.Contains(id, Shops.NGU_CAC_GOODS, id); Assert.AreEqual("Thái Hoa", Shops.NguCacTab(id)); Assert.IsNotNull(ItemLooks.Goods(id), id);
                Assert.AreEqual(PotBags.BAGS[id].Xu * 2, Shops.LsTOf(id), id + ": giá xu × 2 linh thạch");
            }
            Assert.AreEqual(720, Shops.LsTOf(PotBags.CUU_CHUYEN)); Assert.AreEqual(40, Shops.LsTOf(PotBags.VAN_VAT));
            c.Mats[Shops.MatKey(PotBags.CUU_CHUYEN, false)] = 1; c.Mats[Shops.MatKey(PotBags.SINH_SINH, true)] = 1;
            Assert.IsTrue(g.UseGoods(PotBags.CUU_CHUYEN)); Assert.AreEqual(100, c.Pots["cc"][0]); Assert.AreEqual(0, g.GoodsHave(PotBags.CUU_CHUYEN, false));
            Assert.IsTrue(g.UseGoods(PotBags.SINH_SINH)); Assert.AreEqual(100, c.Pots["hm"][4]);
            Assert.IsFalse(g.UseGoods(PotBags.SINH_SINH), "hết túi");
        }

        [Test]
        public void ThuongBangVaNhiemVu()
        {
            // Bảng thưởng trỏ thẳng thuốc JX2 cùng mã
            Assert.AreEqual("hp:4", MonPhoBan.POTS["1,0,6"]); Assert.AreEqual("hm:4", MonPhoBan.POTS["1,0,16"]); Assert.AreEqual("mp:4", MonPhoBan.POTS["1,0,11"]); Assert.AreEqual("cc:0", MonPhoBan.POTS["1,0,32"]);
            foreach (var kv in MonPhoBan.POTS) foreach (var part in kv.Value.Split(',')) { var x = part.Split(':'); Assert.IsNotNull(Economy.Pot(x[0], int.Parse(x[1])), kv.Key); }
            // Thưởng nhiệm vụ: Kim Sáng dưới cấp 20, Chỉ Huyết dưới 40, còn lại Bạch Vân
            Assert.AreEqual(0, Economy.PotQuestT(10)); Assert.AreEqual(1, Economy.PotQuestT(30)); Assert.AreEqual(2, Economy.PotQuestT(90));
        }

        internal static int CodePoints(string s) { int n = 0; for (int i = 0; i < s.Length; i++) { n++; if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) i++; } return n; }
    }
}
