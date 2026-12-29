// Bộ Cửu Châu (vũ khí, trang sức Cửu Châu, Long Đằng Tứ Hải, Phụng Vũ Cửu Thiên) và trang sức Thái Hư, Cửu Thiên Huyền theo server JX2
// (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 6): màu theo bảng bộ server, chỉ số gốc và dòng cố định đúng bảng, không rơi ngẫu nhiên, đồ cũ trong save
// bỏ dòng ngẫu nhiên khi nạp.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class CuuChauThaiHuTests
    {
        static double V(Affix[] live, string k) { foreach (var a in live) if (a.K == k) return a.V; return double.NaN; }

        [Test]
        public void DongVaMau()
        {
            Assert.IsTrue(Jx2Items.Loaded);
            int cc = 0, th1 = 0, th2 = 0;
            foreach (var t in Jx2Items.ALL)
            {
                bool cuuChau = t.Set >= 178 && t.Set <= 201, thaiHu = t.Set >= 500107 && t.Set <= 500113, cuuThien = t.Set >= 500117 && t.Set <= 500123;
                if (cuuChau) { Assert.AreEqual(TrangBiBo.LINE_CC, t.Line, t.Id); Assert.AreEqual(4, TrangBiBo.SetQ(t), t.Id + " Cửu Châu màu vàng"); cc++; }
                else if (thaiHu) { Assert.AreEqual(TrangBiBo.LINE_TH, t.Line, t.Id); Assert.AreEqual(3, TrangBiBo.SetQ(t), t.Id + " Thái Hư màu tím"); th1++; }
                else if (cuuThien) { Assert.AreEqual(TrangBiBo.LINE_TH, t.Line, t.Id); Assert.AreEqual(4, TrangBiBo.SetQ(t), t.Id + " Cửu Thiên Huyền màu vàng"); th2++; }
                else Assert.AreNotEqual(TrangBiBo.LINE_CC, t.Line, t.Id);
            }
            // 20 vũ khí, 40 trang sức Cửu Châu, nón áo quần Long Đằng và Phụng Vũ của hai dáng game có (6 + 6); bảy trang sức mỗi bậc Thái Hư
            Assert.AreEqual(72, cc); Assert.AreEqual(7, th1); Assert.AreEqual(7, th2);
        }

        [Test]
        public void ChiSoTheoServer()
        {
            // Cửu Châu-Truy Mệnh Cung (0,4,8943, weapon.txt): cấp 70, lưu phái 18, ngoại công 175–350, bộ 189; dòng cố định 247:7, 563:3, 671:1
            var cung = Jx2Items.Get("4_8943");
            Assert.AreEqual(70, cung.Lvl); Assert.AreEqual("jx18", cung.Branch); Assert.AreEqual("bow", cung.WType);
            Assert.AreEqual(175, cung.PMin); Assert.AreEqual(350, cung.PMax); Assert.AreEqual(189, cung.Set);
            // Dòng cố định đúng trị bảng chia 10 như trang bị theo bộ: Thân pháp (Thân Pháp) 50 + 6 × 50 = 350 ra +35; Sát thương 1000 + 2 × 200 ra +140
            var live = Jx2Attrs.FixedLive(cung);
            Assert.AreEqual(35, V(live, "phanxa"), 1e-9, string.Join(",", live.Select(a => a.K + "=" + a.V)));
            Assert.AreEqual(140, V(live, "dmg"), 1e-9);
            // Phụng Vũ Cửu Thiên Y nữ (0,100,3062, cloth.txt): cấp 70, nữ, phòng 28/28; bộ 200 thưởng Sinh lực 653:4 (40 + 3 × 20 = 10%), Tất cả thuộc tính 329:6 (+30)
            var ao = Jx2Items.Get("100_3062");
            Assert.AreEqual(70, ao.Lvl); Assert.AreEqual(2, ao.Sex); Assert.AreEqual(28, ao.PDef); Assert.AreEqual(28, ao.MDef);
            var bo = Jx2Attrs.SuitOf(ao); Assert.IsNotNull(bo); Assert.AreEqual(3, bo.Slots);
            Assert.AreEqual(0.10, V(Jx2Attrs.SuitLive(bo, 0), "hpP"), 1e-9);
            Assert.AreEqual(30, V(Jx2Attrs.SuitLive(bo, 1), "allPot5"), 1e-9);
            // Thái Hư Huyễn Đái (0,102,30): Thân pháp 265:4 (100 + 3 × 50 ra +25), Sinh lực 290:1 (4%)
            var dai = Jx2Items.Get("102_30");
            Assert.AreEqual(TrangBiBo.LINE_TH, dai.Line); Assert.AreEqual(1, dai.LTier);
            Assert.AreEqual(25, V(Jx2Attrs.FixedLive(dai), "phanxa"), 1e-9); Assert.AreEqual(0.04, V(Jx2Attrs.FixedLive(dai), "hpP"), 1e-9);
            StringAssert.StartsWith("Dòng Cửu Châu", Chars.LineReq(cung)); StringAssert.StartsWith("Dòng Thái Hư", Chars.LineReq(dai));
            Assert.AreEqual("Cửu Thiên Huyền", TrangBiBo.LineName(Jx2Items.Get("102_130")));
        }

        [Test]
        public void SinhMonDungMau()
        {
            // Món sinh từ mẫu (lá bài Thông Thiên Đỉnh, đổi Thái Hư, Mạc Tam): màu của bộ, không dòng ngẫu nhiên, độ bền như món phẩm Thường
            var cung = Items.FromTpl(Jx2Items.Get("4_8943"), 1, "duonggia");
            Assert.AreEqual(4, cung.Q, 1e-9); Assert.AreEqual(0, cung.Affix.Count); Assert.AreEqual(Items.DUR_MAX(0), cung.DurMax, 1e-9);
            Assert.AreEqual("Thần binh", Items.Q_NAME[(int)cung.Q]);
            var dai = Items.FromTpl(Jx2Items.Get("102_30"), 2, "duonggia");
            Assert.AreEqual("Cực phẩm", Items.Q_NAME[(int)dai.Q]); Assert.AreEqual(0, dai.Affix.Count);
            Assert.IsTrue(TrangBiBo.IsSet(cung), "auto không bán, không phân giải");
            // Giao dịch theo bảng đồ server: Cửu Châu cột giao dịch 2 (bán thương nhân được, không giao dịch) nên nhận về là đồ khóa; Thái Hư cột 0
            // và server phát AddItem(…, 1, 1, …) không khóa
            Assert.AreEqual(2, Jx2Items.Get("4_8943").Trade); Assert.IsTrue(cung.Bind == true, "Cửu Châu khóa");
            Assert.AreEqual(0, Jx2Items.Get("102_30").Trade); Assert.IsFalse(dai.Bind == true, "Thái Hư giao dịch được");
        }

        [Test]
        public void KhongRoiNgauNhien()
        {
            // Không mẫu Cửu Châu, Thái Hư nào vào danh sách đồ rơi, chợ, sạp, đấu giá của bot, Khí Phường ở mọi lưu phái, cấp 60 tới 125
            foreach (var b in Skills.BRANCHES)
                foreach (var sex in new[] { "nam", "nu" })
                    foreach (var slot in Items.SLOTS)
                        for (int lv = 60; lv <= 125; lv += 5)
                            foreach (var t in Jx2Items.Candidates(slot, lv, null, sex, b.Id)) Assert.IsFalse(TrangBiBo.FixedOnly(t), t.Id + " " + b.Id + " " + lv);
            // Sinh ngẫu nhiên như sạp bot (MakeItem rồi ApplyJx2) ở cấp 70 cho lưu phái Dương Môn Cung (jx18): không ra Cửu Châu, vẫn có mẫu JX2
            for (int i = 0; i < 200; i++)
            {
                var rng = new Rng(9000 + i);
                var it = Items.MakeItem(rng, 7e6 + i, "duonggia", 70, 2, i % 2 == 0 ? "weapon" : "ring", null, "bow");
                Items.ApplyJx2(it, "nam", "jx18", true);
                Assert.IsNotNull(Jx2Items.Get(it.T), "món " + i + " có mẫu JX2");
                Assert.IsFalse(TrangBiBo.FixedOnly(Jx2Items.Get(it.T)), it.T);
            }
        }

        [Test]
        public void DoCuTrongSave()
        {
            // Save trước 28/12/2026: Cửu Châu mua ở sạp bot phẩm Hiếm, có hai dòng ngẫu nhiên, +3. Nạp lại: màu vàng, bỏ dòng ngẫu nhiên, giữ cường hóa
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var old = Items.FromTpl(Jx2Items.Get("4_8943"), c.NextId++, c.Sect); old.Q = 2; old.Plus = 3;
            old.Affix = new List<Affix> { new Affix { K = "phanxa", V = 8, J = "247", L = 2 }, new Affix { K = "hpP", V = 0.05, J = "290", L = 2 } };
            var dai = Items.FromTpl(Jx2Items.Get("102_30"), c.NextId++, c.Sect); dai.Q = 1; dai.Affix = new List<Affix> { new Affix { K = "phanxa", V = 3, J = "247", L = 1 } };
            c.Bag.Add(old); c.Bag.Add(dai);
            new Game(c, 7);
            Assert.AreEqual(4, old.Q, 1e-9); Assert.AreEqual(0, old.Affix.Count); Assert.AreEqual(3, old.Plus, 1e-9);
            Assert.AreEqual(3, dai.Q, 1e-9); Assert.AreEqual(0, dai.Affix.Count);
            Assert.IsTrue(old.Bind == true, "Cửu Châu trong save cũ khóa lúc nạp"); Assert.IsFalse(dai.Bind == true);
        }
    }
}
