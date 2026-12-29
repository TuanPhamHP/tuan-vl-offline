// Trần điểm tiềm năng cho trùng sinh vô hạn (docs/thiet-ke/tiem-nang.md mục 7, chủ dự án chốt 29/12/2026): trần tự phân giữ JX2 tới trùng sinh 5,
// từ lần thứ 6 mỗi lần +50; trần tổng mỗi thuộc tính bằng mức cảnh giới Kinh mạch cộng 50 mỗi lần trùng sinh từ lần thứ 6
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TiemNangTranTests
    {
        static int Idx(string k) => Array.IndexOf(Attrs.ATTR_IDS, k);
        static Game NewGame(double lvl = 99)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); g.Events.Clear(); return g;
        }

        [Test]
        public void TranTuPhanTheoTrungSinh()
        {
            // Tới trùng sinh 5 đúng JX2, từ trùng sinh 6 mỗi lần +50, không dừng
            double[] jx2 = { 350, 450, 500, 550, 600, 650 };
            for (int r = 0; r < jx2.Length; r++) Assert.AreEqual(jx2[r], Attrs.AllocCap(r), "trùng sinh " + r);
            Assert.AreEqual(700, Attrs.AllocCap(6)); Assert.AreEqual(900, Attrs.AllocCap(10)); Assert.AreEqual(1400, Attrs.AllocCap(20));
            // AddAttr theo trần mới: trùng sinh 10 phân được tới 900 điểm gồm gốc 1 như JX2
            var g = NewGame(); var c = g.C; c.Rebirth = 10; c.Attr = Chars.EmptyAttr(); c.AttrPts = 2000;
            g.AddAttr("coluc", 1000); Assert.AreEqual(900 - Chars.StartOf(c, 0), c.Attr["coluc"]); Assert.AreEqual(2000 - c.Attr["coluc"], c.AttrPts);
            // Auto không cộng quá trần mới
            var add = Skills.AttrSplit(c.Attr, c.Sect, c.Branch, c.AttrPts, c.Rebirth, 1);
            foreach (var kv in add) Assert.LessOrEqual(c.Attr[kv.Key] + kv.Value, 900 - 1 + 1e-9, kv.Key);
        }

        [Test]
        public void TranTongTheoKinhMachVaTrungSinh()
        {
            var g = NewGame(); var c = g.C;
            Assert.AreEqual(999, KinhMach.AttrCap(c)); c.Rebirth = 5; Assert.AreEqual(999, KinhMach.AttrCap(c));
            c.Rebirth = 6; Assert.AreEqual(1049, KinhMach.AttrCap(c)); c.Rebirth = 10; Assert.AreEqual(1249, KinhMach.AttrCap(c));
            c.Mats[KinhMach.K_REALM] = 3; Assert.AreEqual(1600, KinhMach.RealmCap(c)); Assert.AreEqual(1850, KinhMach.AttrCap(c));
            Assert.AreEqual(2950, Attrs.TotalCap(2200, 20));
            // CalcStats kẹp mọi tiềm năng ở trần tổng: năm tiềm năng JX2 (phần hệ phái ngoài trần) và tiềm năng riêng của game
            c.Mats[KinhMach.K_REALM] = 0; c.Attr["coluc"] = 5000; c.Attr["ychi"] = 5000;
            var s10 = Chars.CalcStats(c);
            Assert.AreEqual(1249 + Jx2Combat.Bounce(c.Branch, c.Lvl, 0), s10.Pts[Idx("coluc")], 1e-9);
            Assert.AreEqual(1249, s10.Pts[Idx("ychi")], 1e-9);
            c.Rebirth = 5; var s5 = Chars.CalcStats(c);
            Assert.AreEqual(999 + Jx2Combat.Bounce(c.Branch, c.Lvl, 0), s5.Pts[Idx("coluc")], 1e-9); Assert.AreEqual(999, s5.Pts[Idx("ychi")], 1e-9);
            Assert.Less(s5.PatkMax, s10.PatkMax, "trần tổng cao hơn thì Sức Mạnh cho thêm công");
        }
    }
}
