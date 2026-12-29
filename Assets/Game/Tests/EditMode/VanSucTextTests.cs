// Văn Sức vòng D (docs/thiet-ke/van-suc.md mục 6, 11): chữ thẻ đồ và bảng Văn Sức. Dòng thuộc tính in theo tên chỉ số của game, điểm công
// thủ ngũ hành không lộ khóa ea_, ed_, dòng "tăng công một hệ, giảm công hệ khác" in phần ròng, thưởng bộ chưa có tác dụng in số gốc JX2.
using System.Linq;
using LacKiem.Core;
using LacKiem.Data;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanSucTextTests
    {
        static VsPiece P(string id) { var p = VanSuc.Piece(id); Assert.IsNotNull(p, id); return p; }

        [Test]
        public void DongCuaMon()
        {
            // Hoàn Mỹ cấp 4 (cấp dòng 4): dòng 1 lựa chọn 1, dòng 2 lựa chọn 1 (Kim), dòng 3
            var it = VanSuc.MakeWith(P("116_26"), 3, 1, 1, 1, 1);
            var t = VanSuc.LineTexts(it.Affix);
            Assert.AreEqual(3, t.Count, string.Join(" | ", t));
            Assert.AreEqual("Sức Mạnh +72, Dẻo Dai +72, Công ngũ hành +36", t[0]);
            Assert.AreEqual("Công Kim +20, công hệ khác -20", t[1]);
            Assert.AreEqual("Sinh lực +13.000, Thủ ngũ hành +22, Nội lực +9,5%", t[2]);
        }

        [Test]
        public void KhongLoKhoaTho()
        {
            // Mọi món, mọi phẩm chất, nhiều lần rút: chữ không còn khóa ea_, ed_ hay tên khóa khác của game
            var rng = new Rng(11);
            foreach (var p in VanSuc.PIECES)
                for (int q = 0; q < VanSuc.Q_NAME.Length; q++)
                {
                    var it = VanSuc.Make(p, q, 1, rng);
                    foreach (var s in VanSuc.LineTexts(it.Affix))
                    {
                        StringAssert.DoesNotContain("ea_", s, p.Id); StringAssert.DoesNotContain("ed_", s, p.Id);
                        Assert.IsFalse(s.Contains("_"), p.Id + ": " + s);
                    }
                }
        }

        [Test]
        public void DiemNguHanh()
        {
            Assert.IsNull(VanSuc.EleText(new double[5], true));
            Assert.AreEqual("Công ngũ hành +4", VanSuc.EleText(new double[] { 4, 4, 4, 4, 4 }, true));
            Assert.AreEqual("Thủ Thủy +30", VanSuc.EleText(new double[] { 0, 0, 30, 0, 0 }, false));
            Assert.AreEqual("Công Hỏa +8, công hệ khác -8", VanSuc.EleText(new double[] { -8, -8, -8, 8, -8 }, true));
            Assert.AreEqual("Thủ Kim +5, Thủ Mộc +5", VanSuc.EleText(new double[] { 5, 5, 0, 0, 0 }, false));
            Assert.AreEqual("Thủ Kim +58", VanSuc.FastText(P("116_26"), 3));
            Assert.AreEqual("Thủ Thổ +170", VanSuc.FastText(P("116_50"), 15));
        }

        [Test]
        public void ThuongBo()
        {
            var lv = VanSuc.SuitTexts(VanSuc.Suit(32340));
            Assert.AreEqual(3, lv.Count);
            Assert.AreEqual(("Công kích ngoại công +10,0%, Công kích nội công +10,0%", true), lv[0]);
            Assert.AreEqual(("Công ngũ hành +10", true), lv[1]);
            Assert.AreEqual(("Điểm Phá Địch +50", true), lv[2]);
            var pv = VanSuc.SuitTexts(VanSuc.Suit(32341));
            Assert.AreEqual(("Thủ ngũ hành +10", true), pv[1]);
            Assert.AreEqual(("Điểm Vô Cụ +60", true), pv[2]);
            foreach (var s in VanSuc.SUITS) foreach (var (txt, _) in VanSuc.SuitTexts(s)) Assert.IsFalse(txt.Contains("/") || txt.Contains("_"), s.Name + ": " + txt);
        }

        [Test]
        public void SoMonCungBo()
        {
            var eq = new JsMap<Item>(); double id = 1;
            string[] ids = { "116_26", "113_27", "114_28", "115_29", "117_30" };
            for (int i = 0; i < ids.Length; i++) eq[VanSuc.SLOTS[i]] = VanSuc.MakeWith(P(ids[i]), 3, id++, 1, 1, 1);
            Assert.AreEqual(5, VanSuc.SuitWorn(eq, 32340, null));
            Assert.AreEqual(0, VanSuc.SuitWorn(eq, 32341, null));
            Assert.AreEqual(4, VanSuc.SuitWorn(eq, 32340, it => it.T != "117_30"));
            Assert.AreEqual("Hoàn Mỹ", VanSuc.QName(3)); Assert.AreEqual("Vỡ", VanSuc.QName(-1));
            Assert.AreEqual("Kim", VanSuc.ElemName(P("116_26")));
        }
    }
}
