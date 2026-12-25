// Bộ ngoại trang chuyển sinh (docs/thiet-ke/thoi-trang.md mục 15, vòng T6): bảng theo define_reborn.lua của server, tầng min(n, 10), chọn
// hướng, nhận bộ khi trùng sinh và xóa bộ cũ, đổi hướng tốn tầng × 100 Xu, nhận lại tốn 100 × tầng vàng, khảm uẩn linh giữ dòng chuyển sinh.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class ChuyenSinhTrangTests
    {
        [Test]
        public void BangTheoServer()
        {
            Assert.AreEqual(10 * 4 * 2 * 3, ChuyenSinhTrang.COATS.Length, "10 tầng × 4 hướng × 2 dáng × 3 món");
            Assert.AreEqual(0, ChuyenSinhTrang.Tang(0)); Assert.AreEqual(3, ChuyenSinhTrang.Tang(3)); Assert.AreEqual(10, ChuyenSinhTrang.Tang(14));
            // Tầng 1 Long Tử nón: Công kích cấp 3 và Tất cả thuộc tính cấp 1 (g_tbRebornCoats[1][LONGTU])
            var s = ChuyenSinhTrang.Set(1, ChuyenSinhTrang.LONG, 1);
            Assert.AreEqual(3, s.Count); Assert.AreEqual(("108_514", "389:3,102:1"), s[0]);
            // Tầng 1–5 dùng chung mẫu 514 + dáng − 1, tầng 6–10 mẫu riêng từng dáng; tầng 9, 10 không dòng (kèm uẩn linh)
            Assert.AreEqual("108_516", ChuyenSinhTrang.Set(1, ChuyenSinhTrang.HO, 3)[0].T);
            Assert.AreEqual("108_30007", ChuyenSinhTrang.Set(6, ChuyenSinhTrang.LONG, 3)[0].T);
            Assert.IsTrue(ChuyenSinhTrang.Set(10, ChuyenSinhTrang.PHUNG, 1).All(x => x.Lines == ""));
            Assert.IsTrue(ChuyenSinhTrang.IsCoat("110_514") && ChuyenSinhTrang.IsCoat("108_572") && ChuyenSinhTrang.IsCoat("109_636"), "bộ chuyển sinh và bộ đời cũ");
            Assert.IsFalse(ChuyenSinhTrang.IsCoat("108_1"));
            Assert.AreEqual(8, ChuyenSinhTrang.CIXIU.Length);
            Assert.AreEqual(300 * 2, ChuyenSinhTrang.ChangeLsT(3), "đổi hướng tầng 3: 300 Xu quy linh thạch");
            if (!Jx2Items.LoadDefault()) return;
            // Mọi mẫu có trong bảng món (Jx2Data sinh từ đợt 2, có Song Đán, Thanh Sương) và đúng ô, đúng dáng
            if (Jx2Items.Get("108_901") == null) Assert.Ignore("Jx2Data sinh trước đợt 2");
            foreach (var x in ChuyenSinhTrang.COATS)
            {
                var t = Jx2Items.Get(x.T); Assert.IsNotNull(t, x.T);
                Assert.IsTrue(ThoiTrang.IsSlot(t.Slot), x.T); Assert.AreEqual(x.Body, t.Body, x.T);
            }
            // Dòng chuyển sinh quy đổi qua Jx2Attrs.Line: Long Tử tầng 1 nón có hiệu ứng
            Assert.Greater(ChuyenSinhTrang.Effect("389:3,102:1").Count, 0);
            // Uẩn linh tầng 9, 10 (vòng T7): 24 phối phương riêng idx từ 1000, đủ ba phần mỗi tầng, mỗi hướng, có hiệu ứng
            foreach (var x in ChuyenSinhTrang.CIXIU)
                foreach (var t in new[] { "148_" + x.Id, "149_" + (x.Id + 4), "150_" + x.Id })
                {
                    var u = ThoiTrang.UlOfT(t); Assert.IsNotNull(u, t); Assert.GreaterOrEqual(u.Idx, 1000, t); Assert.AreEqual(x.Tang, u.Lvl, t);
                    Assert.Greater(ThoiTrang.UlEffect(u).Count, 0, t + " có hiệu ứng");
                }
        }

        static Game AtNpc(out Char c)
        {
            c = Chars.SimChar("Luân Hồi", BotConfig.DefaultBot()); c.Sect = "vodang"; c.Branch = "daogia"; c.Skills = new JsMap<double> { ["jxb14"] = 1 };
            var g = new Game(c, 3);
            g.GoNpc("huyenco");
            for (int i = 0; i < 400 && !g.Near("rebirth"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Near("rebirth"));
            return g;
        }

        [Test]
        public void NhanBoDoiHuongNhanLai()
        {
            if (!Jx2Items.LoadDefault() || Jx2Items.Get("108_901") == null) Assert.Ignore("chưa có Jx2Data sinh từ đợt 2");
            var g = AtNpc(out var c);
            // Chọn hướng trước lần trùng sinh đầu: miễn phí, chưa có bộ
            Assert.IsTrue(g.CsChooseRoute(ChuyenSinhTrang.LONG));
            Assert.AreEqual(ChuyenSinhTrang.LONG, g.CsRoute);
            Assert.IsNull(c.Equip[ThoiTrang.MU]);
            double nid = c.NextId;
            c.Lvl = 125; c.Money = Economy.Vang(3); c.Mats["loiLuanHoi"] = 1;
            Assert.IsTrue(g.Rebirth());
            // Trùng sinh lần 1: mặc thẳng bộ tầng 1 Long Tử, vĩnh viễn, khóa, có dòng; id riêng (không đổi NextId)
            var mu = c.Equip[ThoiTrang.MU]; Assert.IsNotNull(mu); Assert.AreEqual("108_514", mu.T);
            Assert.IsNull(mu.Exp); Assert.IsTrue(mu.Bind == true); Assert.Greater(mu.Affix.Count, 0);
            Assert.AreEqual(nid, c.NextId);
            // Đổi hướng sang Hổ Tử: tầng × 100 Xu, bộ cũ bị xóa, bộ mới cùng mẫu khác dòng
            c.LsT = 1000;
            Assert.IsTrue(g.CsChooseRoute(ChuyenSinhTrang.HO));
            Assert.AreEqual(1000 - ChuyenSinhTrang.ChangeLsT(1), c.LsT);
            var mu2 = c.Equip[ThoiTrang.MU];
            Assert.AreEqual("108_514", mu2.T); Assert.AreNotEqual(mu.Id, mu2.Id);
            Assert.IsTrue(mu.Affix.Any(a => a.J == "389") && !mu2.Affix.Any(a => a.J == "389"), "nón Hổ Tử không còn dòng Công kích của Long Tử");
            Assert.IsFalse(c.Bag.Any(it => ChuyenSinhTrang.IsCoat(it.T)), "bộ cũ không vào túi");
            // Nhận lại: 100 × tầng vàng
            c.Money = TrangBiBo.Money(100);
            Assert.IsTrue(g.CsReceive());
            Assert.AreEqual(0, c.Money, 1e-6);
            Assert.AreEqual(3, ThoiTrang.SLOTS.Count(s => ChuyenSinhTrang.IsCoat(c.Equip[s]?.T)), "ba món mặc lại vào ba ô");
            // Khảm uẩn linh Sơ chiến (phối phương 1, trong ngăn tủ áo) lên nón chuyển sinh: dòng chuyển sinh giữ nguyên, thêm dòng uẩn linh
            var muc = c.Equip[ThoiTrang.MU]; int n0 = muc.Affix.Count;
            Assert.AreEqual(n0, ChuyenSinhTrang.Base(muc).Count, "trước khảm, mọi dòng là dòng chuyển sinh");
            c.Mats[ThoiTrang.KeyUlN(1)] = 1;
            if (g.TtUlAttach(muc, 1))
            {
                Assert.AreEqual(n0, ChuyenSinhTrang.Base(muc).Count, "khảm giữ dòng chuyển sinh");
                Assert.Greater(muc.Affix.Count, n0, "có thêm dòng uẩn linh");
                // Khảm lại uẩn linh khác: phần chuyển sinh vẫn đủ, phần uẩn linh thay chứ không chồng
                c.Mats[ThoiTrang.KeyUlN(1)] = 1; int n1 = muc.Affix.Count;
                Assert.IsTrue(g.TtUlAttach(muc, 1)); Assert.AreEqual(n1, muc.Affix.Count);
            }
            // Trùng sinh tới lần 9 (tầng 9, hướng Hổ Tử): nhận bộ Song Đán không dòng và ba uẩn linh vào ngăn (vòng T7)
            c.Rebirth = 8; c.Lvl = 125; c.Money = Economy.Vang(1e6); c.LsT = 1e6; c.Mats["loiLuanHoi"] = 100;
            Assert.IsTrue(g.Rebirth());
            Assert.AreEqual(9, g.CsTang);
            Assert.AreEqual("108_901", c.Equip[ThoiTrang.MU]?.T);
            foreach (var t in new[] { "148_135", "149_139", "150_135" }) Assert.AreEqual(1, c.Mats[ThoiTrang.KeyUlN(ThoiTrang.UlOfT(t).Idx)], t);
        }
    }
}
