// Túi Yếu Quyết, túi Mật Tịch (docs/thiet-ke/diem-va-tui.md mục 5): dữ liệu túi, mở túi, trọng số Yếu Quyết, RNG riêng.
// Đây là luật ruột túi kiểu cũ (khi chưa nạp bảng Mật Tịch JX2); ruột theo đồ JX2 kiểm ở BookTests.TuiRaDoJx2TheoNhanh.
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PouchTests
    {
        static Game New(double seed = 9) => new Game(Chars.SimChar("Thử", BotConfig.DefaultBot(), "tho"), seed);
        // Bảng Mật Tịch JX2 nạp tĩnh (BookTests): bỏ đi để kiểm luật cũ, BookTests tự nạp lại trong SetUp của nó
        [SetUp] public void BoBangJx2() => Jx2Books.Unload();

        [Test]
        public void DuLieuTui()
        {
            // Túi thường: một nhánh, hai loại × năm phẩm chất; túi khóa nhánh (Rương Thế Giới của Năng động): mọi nhánh của phái bái sư được
            int branches = 0; foreach (var s in Skills.JOINABLE) branches += Skills.BranchesOf(s).Count;
            Assert.AreEqual(10 + branches * 10, Pouches.IDS.Count, "túi thường và túi khóa nhánh");
            foreach (var id in Pouches.IDS)
            {
                var d = Pouches.POUCH[id]; if (!d.Locked) continue;
                var l = ItemLooks.Goods(id);
                Assert.IsTrue(l != null && l.Quality == d.Quality && l.Kind.Contains(d.Label) && l.Art == (d.Kind == Pouches.YQ ? "tui_yeu_quyet_" : "tui_mat_tich_") + d.Quality, id);
                Assert.AreEqual(Pouches.LockedId(d.Kind, d.Branch, d.Quality), id);
            }
            var names = new HashSet<string>();
            foreach (var id in Pouches.IDS)
            {
                if (Pouches.POUCH[id].Locked) continue;
                var d = Pouches.POUCH[id]; var l = ItemLooks.Goods(id);
                Assert.IsTrue(l != null && l.Quality == d.Quality && !string.IsNullOrEmpty(l.Desc) && names.Add(l.Name), id + ": thiếu tên, lời dẫn hoặc trùng tên");
                StringAssert.Contains("Võ Đang Đạo Gia", l.Kind); StringAssert.Contains("Võ Đang Đạo Gia", Shops.UseLine(id, false));
                Assert.AreEqual((d.Kind == Pouches.YQ ? "tui_yeu_quyet_" : "tui_mat_tich_") + d.Quality, l.Art);
            }
            Assert.AreEqual("Cẩm Nang Trời Rơi", ItemLooks.Goods(Pouches.PouchId(Pouches.YQ, "daogia", 4)).Name);
            Assert.AreEqual("Tay Nải Đồng Nát", ItemLooks.Goods(Pouches.PouchId(Pouches.MT, "daogia", 0)).Name);
            // Yếu Quyết: tên ghép từ tên chiêu, cuộn theo phẩm, icon chiêu
            var yq = ItemLooks.Goods(Pouches.YqId("jx136", 3));
            Assert.IsTrue(yq.Name == "Tích Dương Kiếm Khí · Yếu Quyết" && yq.Art == "cuon_yeu_quyet_3" && yq.Quality == 3 && yq.Icon == "jx136");
            Assert.IsNull(ItemLooks.Goods("yq_khongco_1")); Assert.IsNull(ItemLooks.Goods("yq_jx136_7")); Assert.IsNull(ItemLooks.Goods("yq_jx136")); Assert.IsNull(ItemLooks.Goods("yq_dg_tichduong_1"), "Yếu Quyết chiêu làm tay cũ không còn");
            Assert.AreEqual("Tử Tiêu Kiếm Phổ", ItemLooks.Goods("mt_tu_tieu_kiem_pho").Name);
        }

        [Test]
        public void MoTui()
        {
            var g = New(); var m = g.C.Mats; string yq = Pouches.PouchId(Pouches.YQ, "daogia", 2), mt = Pouches.PouchId(Pouches.MT, "daogia", 1);
            Assert.IsTrue(g.OpenPouchWhy(yq) != null && g.OpenPouch(yq) == null, "không có túi mà vẫn mở được");
            m[yq] = 3; m[mt] = 1; double rev = g.Rev;
            string got = g.OpenPouch(yq);
            Assert.IsTrue(Pouches.TryYq(got, out var s, out int q) && q == 2 && s.Sect == "vodang" && s.Branch == "daogia", "túi Hiếm phải ra Yếu Quyết Đạo Gia phẩm Hiếm");
            Assert.IsTrue(m[yq] == 2 && m[got] == 1 && g.Rev > rev);
            var all = g.OpenPouchAll(yq); Assert.IsTrue(all.Count == 2 && m[yq] == 0 && all.All(x => Pouches.TryYq(x, out _, out int qq) && qq == 2));
            Assert.AreEqual("mt_tu_tieu_kiem_pho", g.OpenPouch(mt)); Assert.IsTrue(m[mt] == 0 && m["mt_tu_tieu_kiem_pho"] == 1);
            Assert.LessOrEqual(Pouches.Owned(m).Count(x => Pouches.TryYq(x, out _, out _)), 3, "tối đa ba loại Yếu Quyết sau ba lần mở");
            m[yq] = 100; Assert.AreEqual(Game.POUCH_OPEN_MAX, g.OpenPouchAll(yq).Count, "Mở hết có trần");
        }

        [Test]
        public void TrongSoYeuQuyet()
        {
            var pool = Pouches.YqPool("vodang", "daogia");
            Assert.AreEqual(16, pool.Count, "16 chiêu Đạo Gia có Yếu Quyết (chuyển từ bộ làm tay cũ sang chiêu JX2)");
            foreach (var kv in pool) Assert.AreEqual(Pouches.YQ_RARE.Has(kv.Key.Id) ? 1 : Pouches.YQ_W, kv.Value, kv.Key.Id);
            // Gieo nhiều lần: Tích Dương, Bát Quái hiếm hơn hẳn một chiêu thường
            var g = New(4); string id = Pouches.PouchId(Pouches.YQ, "daogia", 0); var n = new Dictionary<string, int>();
            for (int i = 0; i < 4000; i++) { g.C.Mats[id] = 1; string got = g.OpenPouch(id); n[got] = (n.TryGetValue(got, out int k) ? k : 0) + 1; }
            int rare1 = n.TryGetValue(Pouches.YqId("jx136", 0), out int a) ? a : 0, rare2 = n.TryGetValue(Pouches.YqId("jx144", 0), out int b) ? b : 0;
            int common = n[Pouches.YqId("jx134", 0)];
            Assert.IsTrue(rare1 > 20 && rare2 > 20 && rare1 < 110 && rare2 < 110 && common > 170 && common < 310, $"tỉ lệ lệch: hiếm {rare1}, {rare2}, thường {common}");
            Assert.AreEqual(16, n.Count, "4.000 lần mở phải ra đủ mọi chiêu");
        }

        [Test]
        public void MoTuiKhongLechChienDau()
        {
            // Mở túi dùng RNG riêng: hai game cùng hạt giống, một bên mở túi, chuỗi ngẫu nhiên chính vẫn trùng
            var a = New(77); var b = New(77); string id = Pouches.IDS[0];
            a.C.Mats[id] = 20; a.OpenPouchAll(id);
            for (int i = 0; i < 50; i++) Assert.AreEqual(a.Rng.Next(), b.Rng.Next());
        }
    }
}
