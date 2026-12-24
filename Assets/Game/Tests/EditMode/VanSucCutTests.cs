// Văn Sức vòng E3 (docs/thiet-ke/van-suc.md mục 5, 11): chế Khắc Bản Hoàn Mỹ cấp 3 từ bốn Văn Sức Hoàn Mỹ cấp 2 cùng ô theo
// enhance/cut_block_level.txt của server, ở Thiên Công Xảo Thủ Lưu Thi Anh; bốn món lấy từ hành trang, có món khóa thì ra bản khóa.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class VanSucCutTests
    {
        static Game NewGame()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = 90; c.Bag.Clear(); g.Refresh(); return g;
        }
        static void Stand(Game g)
        {
            var n = World.Npc(VanSuc.NPC); Assert.IsNotNull(n);
            g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            Assert.IsTrue(g.Near(VanSuc.ROLE), "đứng cạnh Lưu Thi Anh");
        }
        /// <summary>Văn Sức mẫu id phẩm chất q, cường hóa plus, cất vào hành trang</summary>
        static Item Add(Char c, string id, double q = 3, double plus = 0)
        {
            var p = VanSuc.Piece(id); Assert.IsNotNull(p, id);
            var it = VanSuc.MakeWith(p, q, c.NextId++, 1, 1, 1); it.Plus = plus; c.Bag.Add(it); return it;
        }
        /// <summary>Bốn Văn Sức Hoàn Mỹ cấp 2 của ô detail (particular 16–20, khác hệ)</summary>
        static List<Item> Four(Char c, int detail) => new[] { 16, 17, 18, 19 }.Select((k, i) => Add(c, detail + "_" + k, 3, i * 3)).ToList();
        static double Goods(Game g, string id) => g.GoodsHave(id, false) + g.GoodsHave(id, true);

        [Test]
        public void BangCheKhacBanTheoServer()
        {
            // cut_block_level.txt: dòng 1–5 ứng detail 113–117, món chính 1 và ba nguyên liệu cùng ô, tỉ lệ 0 cộng 34 mỗi nguyên liệu, ra 1 khắc bản
            Assert.AreEqual(5, VanSuc.CUTS.Length);
            var want = new Dictionary<int, (int P, string Id)> { [113] = (31262, "kb_hm3_ao"), [114] = (31263, "kb_hm3_quan"), [115] = (31264, "kb_hm3_nhan"), [116] = (31261, "kb_hm3_dau"), [117] = (31265, "kb_hm3_boi") };
            foreach (var x in VanSuc.CUTS)
            {
                Assert.AreEqual(want[x.Detail].P, x.Award); Assert.AreEqual(want[x.Detail].Id, VanSuc.CutPlateId(x));
                Assert.AreEqual(1, x.Main); Assert.AreEqual(3, x.Stuff); Assert.AreEqual(4, VanSuc.CutNeed(x)); Assert.AreEqual(1, x.Count);
                Assert.AreEqual(0, x.Base); Assert.AreEqual(34, x.Add);
                Assert.AreEqual(68, VanSuc.CutRate(x, 2)); Assert.AreEqual(100, VanSuc.CutRate(x, 3), "0 + 3 × 34 = 102, luôn thành công");
            }
            var c = NewGame().C;
            Assert.IsTrue(VanSuc.CutOk(Add(c, "113_16"))); Assert.IsFalse(VanSuc.CutOk(Add(c, "113_16", 2)), "Vô Hạ");
            Assert.IsFalse(VanSuc.CutOk(Add(c, "113_11")), "cấp 1"); Assert.IsFalse(VanSuc.CutOk(Add(c, "113_21")), "cấp 3"); Assert.IsFalse(VanSuc.CutOk(null));
        }

        [Test]
        public void DuBonMonRaDungKhacBanCungO()
        {
            var g = NewGame(); var c = g.C; Stand(g);
            foreach (var x in VanSuc.CUTS)
            {
                c.Bag.Clear(); var four = Four(c, x.Detail); var other = Add(c, x.Detail == 116 ? "113_20" : "116_20");
                string id = VanSuc.CutPlateId(x); double have = Goods(g, id), rev = g.Rev;
                CollectionAssert.AreEqual(four.Skip(1), g.VsCutMats(four[0]), "nguyên liệu hợp lệ cùng ô, không gồm món đầu");
                Assert.IsNull(g.VsCutWhy(four), x.Detail.ToString());
                Assert.AreEqual("ok", g.VsCut(four));
                Assert.AreEqual(have + 1, g.GoodsHave(id, false), "một khắc bản thường"); Assert.AreEqual(0, g.GoodsHave(id, true));
                Assert.IsFalse(four.Any(c.Bag.Contains), "bốn món mất, kể cả cường hóa"); Assert.AreSame(other, c.Bag.Single());
                Assert.Greater(g.Rev, rev);
            }
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("Khắc Bản Hoàn Mỹ Cấp 3")), "nhật ký báo khắc bản nhận được");
            Assert.IsTrue(g.Events.Exists(e => e is LootEvent l && l.Text.StartsWith("Khắc Bản Hoàn Mỹ Cấp 3")));
            // Khắc bản chế ra mở được ở thẻ Mở khắc bản (vòng E1)
            Assert.IsNotNull(g.VsOpenPlate("kb_hm3_ao", new VsPick { Ele = "kim", L1 = 1, L2 = 1, L3 = 1 }));
        }

        [Test]
        public void SaiDieuKienBiTuChoiKhongTruGi()
        {
            var g = NewGame(); var c = g.C; Stand(g);
            var four = Four(c, 114); var lv1 = Add(c, "114_11"); var lv3 = Add(c, "114_21"); var vh = Add(c, "114_20", 2); var dau = Add(c, "116_16");
            int n = c.Bag.Count;
            void No(IList<Item> x, string why)
            {
                StringAssert.Contains(why, g.VsCutWhy(x)); Assert.AreEqual("no", g.VsCut(x));
                Assert.AreEqual(n, c.Bag.Count, "không trừ món"); Assert.AreEqual(0, Goods(g, "kb_hm3_quan"), "không ra khắc bản");
            }
            No(new[] { four[0], four[1], four[2], lv1 }, "không phải Văn Sức Hoàn Mỹ Cấp 2");
            No(new[] { four[0], four[1], four[2], lv3 }, "không phải Văn Sức Hoàn Mỹ Cấp 2");
            No(new[] { four[0], four[1], four[2], vh }, "không phải Văn Sức Hoàn Mỹ Cấp 2");
            No(new[] { four[0], four[1], four[2], dau }, "không cùng vị trí");
            No(four.Take(3).ToList(), "Cần 4 Văn Sức Hoàn Mỹ Cấp 2 cùng vị trí");
            No(new[] { four[0], four[1], four[2], four[3], dau }, "Cần 4");
            No(new[] { four[0], four[1], four[1], four[2] }, "một lần");
            No(null, "Cần 4");
            No(new[] { four[0], four[1], four[2], null }, "Chỉ đặt vào được Văn Sức");
            Assert.IsFalse(g.VsCutMats(lv1).Any(), "món đầu không hợp thì không có nguyên liệu");
            CollectionAssert.DoesNotContain(g.VsCutMats(four[0]), vh);
            // Món đang mặc không đặt vào được
            c.Bag.Remove(four[3]); c.Equip[VanSuc.QUAN] = four[3]; g.Refresh(); n = c.Bag.Count;
            No(four, "phải nằm trong hành trang");
            CollectionAssert.DoesNotContain(g.VsCutMats(four[0]), four[3]);
        }

        [Test]
        public void CoMonKhoaRaBanKhoa()
        {
            var g = NewGame(); var c = g.C; Stand(g);
            var four = Four(c, 117); four[2].Bind = true;
            Assert.AreEqual("ok", g.VsCut(four));
            Assert.AreEqual(1, g.GoodsHave("kb_hm3_boi", true), "bản khóa"); Assert.AreEqual(0, g.GoodsHave("kb_hm3_boi", false));
            Assert.IsTrue(g.Events.Exists(e => e is LogEvent l && l.Text.Contains("khóa vì có món khóa")));
            // Bản khóa mở ra món khóa
            Assert.AreEqual(true, g.VsOpenPlate("kb_hm3_boi", new VsPick { Ele = "tho", L1 = 2, L2 = 2, L3 = 1 }).Bind);
        }

        [Test]
        public void XaLuuThiAnhBiTuChoi()
        {
            var g = NewGame(); var c = g.C; var four = Four(c, 116);
            Assert.IsFalse(g.Near(VanSuc.ROLE));
            StringAssert.Contains("Phải đứng gần Thiên Công Xảo Thủ Lưu Thi Anh", g.VsCutWhy(four));
            Assert.AreEqual("no", g.VsCut(four)); Assert.AreEqual(4, c.Bag.Count); Assert.AreEqual(0, Goods(g, "kb_hm3_dau"));
            Stand(g); Assert.AreEqual("ok", g.VsCut(four)); Assert.AreEqual(1, Goods(g, "kb_hm3_dau"));
        }
    }
}
