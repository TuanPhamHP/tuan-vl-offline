// Điều kiện mặc trên thẻ đồ (chủ dự án 28/12/2026, docs/thiet-ke/trang-bi.md mục 3.2a): Chars.EquipReqs liệt kê từng điều kiện kèm đã đủ chưa
// và luôn khớp EquipWhy; mẫu JX2 giới hạn giới tính, hệ phái theo bảng đồ server; lệnh Equip chặn món lệch; món đang mặc mà lệch thì mất hiệu
// lực, không bị tháo, không mất khi lưu và nạp lại; đồng đội bot và bot giang hồ mặc đồ hợp chính mình.
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class EquipReqsTests
    {
        static void Need() { if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv"); }
        static ItemTpl T(string id) { var t = Jx2Items.Get(id); Assert.IsNotNull(t, id); return t; }
        /// <summary>Nhân vật ở phái, nhánh, giới tính, cấp, trùng sinh cho trước (không qua bái sư, chỉ để hỏi điều kiện)</summary>
        static Char Ch(string sect, string branch, string gender, double lvl, double rebirth = 0)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Gender = gender; c.Lvl = lvl; c.Rebirth = rebirth; return c;
        }
        /// <summary>Món của mẫu t: ô thường dựng như cửa hàng (Items.FromTpl), ngoại trang như tủ áo; ô riêng (Kim Xà, Văn Sức) chỉ cần mã mẫu, ô</summary>
        static Item Of(ItemTpl t, double id = 1)
        {
            if (ThoiTrang.IsSlot(t.Slot)) return ThoiTrang.Preview(t);
            if (t.Slot == "weapon" || t.Slot == "helm" || t.Slot == "armor" || t.Slot == "pants" || t.Slot == "ring") return Items.FromTpl(t, id, "tanthu");
            return new Item { Id = id, T = t.Id, Slot = t.Slot, Lvl = t.Lvl, Name = t.Name, Affix = new List<Affix>(), Dur = 100, DurMax = 100 };
        }
        static Chars.EquipReq R(List<Chars.EquipReq> rs, string k) => rs.Find(x => x.Key == k);

        [Test]
        public void KhopEquipWhyMoiMau()
        {
            Need();
            // Mọi mẫu JX2 với nhiều kiểu nhân vật: CanEquip đúng khi và chỉ khi mọi dòng điều kiện đều đủ
            var cs = new[]
            {
                Ch("tanthu", "", "nam", 9), Ch("tanthu", "", "nu", 30), Ch("duonggia", "jx18", "nam", 68), Ch("duonggia", "jx18", "nu", 50),
                Ch("vodang", "daogia", "nam", 90, 5), Ch("ngami", "jx8", "nu", 99, 9), Ch("thieulam", "votong", "nam", 80, 1),
            };
            cs[4].Sumon = new SectWork { Pts = 5000 }; cs[4].Side = "tong"; cs[4].Merit = 200000;
            int n = 0, bad = 0;
            foreach (var t in Jx2Items.ALL)
            {
                var it = Of(t, ++n);
                foreach (var c in cs)
                {
                    var rs = Chars.EquipReqs(c, it); bool all = rs.TrueForAll(x => x.Ok);
                    if (all != Chars.CanEquip(c, it) && bad++ < 5)
                        Assert.Fail($"{t.Id} {t.Name} với {c.Sect}/{c.Branch}/{c.Gender} cấp {c.Lvl}: EquipWhy {Chars.EquipWhy(c, it) ?? "null"}, dòng: " + string.Join("; ", rs.Select(x => x.Label + "=" + x.Text + (x.Ok ? "" : " (thiếu)"))));
                    // Món có yêu cầu giới tính, hệ phái của mẫu thì thẻ luôn có dòng tương ứng
                    if (t.Sex == 1 || t.Sex == 2) Assert.IsNotNull(R(rs, Chars.REQ_SEX), t.Id);
                    if (t.Branch != null && !ThoiTrang.IsSlot(t.Slot)) Assert.IsNotNull(R(rs, Chars.REQ_SECT), t.Id);
                }
            }
            // Mọi id hệ phái của bảng đồ đều có trong Skills.BRANCHES (thẻ không ghi "hệ phái khác")
            foreach (var b in Jx2Items.ALL.Where(x => x.Branch != null).Select(x => x.Branch).Distinct())
                Assert.AreNotEqual("hệ phái khác", Chars.BranchText(b), b);
        }

        [Test]
        public void DongDieuKienTheoAnh()
        {
            Need();
            // Ảnh chủ dự án 28/12/2026: nhân vật cấp 68 chưa trùng sinh
            var c = Ch("duonggia", "jx18", "nam", 68);
            // Khởi Phượng Chương cần trùng sinh 5 cấp 90: dòng cấp đỏ
            var kp = Chars.EquipReqs(c, Of(T("153_34")));
            var lv = R(kp, Chars.REQ_LVL); Assert.IsNotNull(lv); Assert.AreEqual("trùng sinh 5, cấp 90", lv.Text); Assert.IsFalse(lv.Ok);
            Assert.IsNull(R(kp, Chars.REQ_SEX), "huy chương không giới hạn giới tính");
            // Tàng Kiếm Tử Kim mão (nam) cần cấp 80: dòng cấp đỏ, giới tính Nam đủ
            var tk = Chars.EquipReqs(c, Of(T("103_95")));
            Assert.AreEqual("80", R(tk, Chars.REQ_LVL).Text); Assert.IsFalse(R(tk, Chars.REQ_LVL).Ok);
            Assert.AreEqual("Nam", R(tk, Chars.REQ_SEX).Text); Assert.IsTrue(R(tk, Chars.REQ_SEX).Ok);
            Assert.IsNull(R(tk, Chars.REQ_SECT), "Tàng Kiếm không giới hạn hệ phái");
            // Dương Định Trang (bộ Dương Uy): bản nam và bản nữ của Dương Gia Cung Kỵ (lưu phái 18 của server)
            var dn = Chars.EquipReqs(c, Of(T("101_1851")));
            Assert.AreEqual("Nam", R(dn, Chars.REQ_SEX).Text); Assert.AreEqual("Dương Gia Cung Kỵ", R(dn, Chars.REQ_SECT).Text);
            Assert.IsTrue(dn.TrueForAll(x => x.Ok));
            var dnu = Chars.EquipReqs(c, Of(T("101_1853")));
            Assert.AreEqual("Nữ", R(dnu, Chars.REQ_SEX).Text); Assert.IsFalse(R(dnu, Chars.REQ_SEX).Ok); Assert.IsTrue(R(dnu, Chars.REQ_SECT).Ok);
            // Nga Mi nữ cấp 68 xem bản nữ: giới tính đủ, môn phái đỏ
            var nm = Chars.EquipReqs(Ch("ngami", "jx8", "nu", 68), Of(T("101_1853")));
            Assert.IsTrue(R(nm, Chars.REQ_SEX).Ok); Assert.IsFalse(R(nm, Chars.REQ_SECT).Ok);
            Assert.AreEqual("Chỉ Dương Gia Cung Kỵ dùng được.", Chars.EquipWhy(Ch("ngami", "jx8", "nu", 68), Of(T("101_1853"))));
            // Trùng sinh 5 cấp 90 thì Khởi Phượng Chương đủ
            Assert.IsTrue(R(Chars.EquipReqs(Ch("duonggia", "jx18", "nam", 90, 5), Of(T("153_34"))), Chars.REQ_LVL).Ok);
            // Chủ dự án 01/01/2027: cấp yêu cầu của đồ xét cấp quy đổi, trùng sinh về cấp 10 vẫn mặc lại được mão cấp 80 (trùng sinh 1 cấp 10 là 110)
            var ts1 = Ch("duonggia", "jx18", "nam", 10, 1);
            Assert.IsTrue(R(Chars.EquipReqs(ts1, Of(T("103_95"))), Chars.REQ_LVL).Ok); Assert.IsNull(Chars.EquipWhy(ts1, Of(T("103_95"))));
            Assert.IsFalse(R(Chars.EquipReqs(ts1, Of(T("153_34"))), Chars.REQ_LVL).Ok, "trùng sinh 1 cấp 10 chưa tới trùng sinh 5 cấp 90");
            // Vũ khí sai loại: dòng loại vũ khí đỏ kèm loại phái dùng được
            var bow = Jx2Items.ALL.First(x => x.Slot == "weapon" && x.WType == "bow" && x.Branch == null && x.Sex == 0 && x.Line == null && x.Lvl <= 60);
            var wv = R(Chars.EquipReqs(Ch("vodang", "daogia", "nam", 68), Of(bow)), Chars.REQ_WEAPON);
            Assert.IsFalse(wv.Ok); StringAssert.Contains("chỉ dùng kiếm", wv.Text);
        }

        [Test]
        public void ChanMacLechGioiTinhPhai()
        {
            Need();
            var c = Ch("duonggia", "jx18", "nu", 60); var g = new Game(c, 3);
            var nam = Of(T("101_1851"), c.NextId++); var nu = Of(T("101_1853"), c.NextId++);
            c.Bag.Add(nam); g.Equip(nam); Assert.IsTrue(c.Bag.Contains(nam), "nữ không mặc được bản nam");
            c.Bag.Add(nu); g.Equip(nu); Assert.AreSame(nu, c.Equip["pants"], "bản nữ đúng hệ phái thì mặc được");
            // Nga Mi nữ không mặc được đồ của Dương Gia Cung Kỵ
            var c2 = Ch("ngami", "jx8", "nu", 60); var g2 = new Game(c2, 3); var nu2 = Of(T("101_1853"), c2.NextId++);
            c2.Bag.Add(nu2); g2.Equip(nu2); Assert.IsTrue(c2.Bag.Contains(nu2));
        }

        [Test]
        public void DoDangMacLechMatHieuLucKhongMat()
        {
            Need();
            // Save cũ: món lệch giới tính, lệch hệ phái nằm sẵn trên người
            var c = Ch("ngami", "jx8", "nu", 60); var g = new Game(c, 5);
            double p0 = Chars.CharPower(c);
            var lechPhai = Of(T("101_1853"), c.NextId++); var lechGioi = Of(T("103_95"), c.NextId++);
            c.Equip["pants"] = lechPhai; c.Equip["helm"] = lechGioi; g.Refresh();
            Assert.AreEqual(Chars.WHY_SECT, Chars.InactiveWhy(c, lechPhai)); Assert.AreEqual(Chars.WHY_SEX, Chars.InactiveWhy(c, lechGioi));
            Assert.IsFalse(Chars.IsActive(c, lechPhai)); Assert.IsFalse(Chars.IsActive(c, lechGioi));
            Assert.AreEqual(p0, Chars.CharPower(c), 1e-9, "món mất hiệu lực không cộng gì");
            // Lưu và nạp lại: món vẫn nằm trên người
            var d = SaveFile.Parse(SaveFile.Serialize(c), c.Epoch); Assert.IsNotNull(d);
            Assert.AreEqual(lechPhai.T, d.Equip["pants"]?.T); Assert.AreEqual(lechGioi.T, d.Equip["helm"]?.T);
            // Đúng giới tính, đúng hệ phái thì có hiệu lực
            var c3 = Ch("duonggia", "jx18", "nu", 60); Assert.IsNull(Chars.InactiveWhy(c3, lechPhai));
        }

        [Test]
        public void BotMacDoHopChinhMinh()
        {
            Need();
            var c = Ch("duonggia", "jx18", "nam", 60); var g = new Game(c, 9);
            // Đồng đội bot (Game.Party): đồ theo giới tính, hệ phái của bot, không theo người chơi
            var bm = typeof(Game).GetMethod("BotChar", BindingFlags.NonPublic | BindingFlags.Instance); Assert.IsNotNull(bm);
            foreach (var b in Bots.ALL)
                foreach (var lv in new double[] { 20, 60, 90 })
                {
                    var args = new object[] { b, lv, null }; var bc = (Char)bm.Invoke(g, args);
                    foreach (var kv in bc.Equip) Assert.IsNull(Chars.TplWhy(bc, kv.Value), b.Id + " cấp " + lv + " " + kv.Key + " " + kv.Value?.T);
                }
            // Bot giang hồ (Game.GiangHo.Pc)
            var pm = typeof(Game).GetMethod("PcChar", BindingFlags.NonPublic | BindingFlags.Instance); Assert.IsNotNull(pm);
            foreach (var d in GiangHo.ALL.Take(40))
            {
                var pc = (Char)pm.Invoke(g, new object[] { d, 70.0, null });
                foreach (var kv in pc.Equip) Assert.IsNull(Chars.TplWhy(pc, kv.Value), d.Id + " " + kv.Key + " " + kv.Value?.T);
            }
        }
    }
}
