// Văn Sức vòng B (docs/thiet-ke/van-suc.md): bảng 225 món cấp 1–6 năm hệ, tỉ trọng dòng theo script server, trị số dòng theo bảng JX2 chia
// 10, điểm thủ đúng hệ theo cường hóa, thưởng bộ chỉ khi đủ năm món cùng bộ, công thức điểm công thủ ngũ hành của VNG, năm ô (hai ô trang
// sức), cấp 90 mới mặc, không khóa khi mặc, không phân giải, lưu và nạp lại.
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
    public class VanSucTests
    {
        static Game NewGame(double lvl = 90)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); return g;
        }
        static VsPiece P(string id) { var p = VanSuc.Piece(id); Assert.IsNotNull(p, id); return p; }
        static double V(Item it, string k) => it.Affix.Where(a => a.K == k).Sum(a => a.V);
        static Item Bare(Char c, string id, double plus = 0) { var it = VanSuc.MakeWith(P(id), 0, c.NextId++); it.Plus = plus; return it; }

        [Test]
        public void BangMon()
        {
            Assert.AreEqual(225, VanSuc.PIECES.Length);
            var byLvl = VanSuc.PIECES.GroupBy(p => p.Lvl).ToDictionary(x => x.Key, x => x.Count());
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5, 6 }, byLvl.Keys);
            Assert.AreEqual(25, byLvl[1]); Assert.AreEqual(25, byLvl[3]); Assert.AreEqual(50, byLvl[4]); Assert.AreEqual(50, byLvl[6]);
            CollectionAssert.AreEquivalent(Attrs.ELEMS, VanSuc.PIECES.Select(p => p.Elem).Distinct());
            CollectionAssert.AreEquivalent(new[] { "vs_mu", "vs_ao", "vs_quan", "vs_tsuc" }, VanSuc.PIECES.Select(p => p.Slot).Distinct());
            Assert.AreEqual(VanSuc.TSUC, P("117_11").Slot, "ngọc bội chung ô trang sức");
            foreach (var p in VanSuc.PIECES)
            {
                Assert.IsFalse(Items.SLOTS.Contains(p.Slot), "ô Văn Sức nằm ngoài Items.SLOTS");
                Assert.IsFalse(string.IsNullOrEmpty(p.Name) || char.IsLower(p.Name[0]), p.Id + " tên viết hoa chữ đầu: " + p.Name);
                Assert.AreEqual(p.Lvl >= 4, p.Suit != 0, p.Id + ": cấp 4–6 thuộc bộ, cấp 1–3 không");
            }
            foreach (var s in VanSuc.SLOTS) Assert.IsNotNull(Items.SLOT_NAME[s], s);
            Assert.AreEqual("Văn Sức Giới Chỉ", Items.SLOT_NAME[VanSuc.TSUC2]);
            Assert.AreEqual("Ám Kim Thiên Văn", P("116_11").Name); Assert.AreEqual("kim", P("116_11").Elem);
            // Mỗi bộ 25 món: đủ năm ô (detail) mỗi ô năm hệ
            foreach (var s in VanSuc.SUITS)
            {
                var ps = VanSuc.PIECES.Where(p => p.Suit == s.Id).ToList();
                Assert.AreEqual(25, ps.Count, s.Name); Assert.AreEqual(5, ps.Select(p => p.Detail).Distinct().Count(), s.Name);
            }
            // Mẫu ở Jx2Data (gen_items.py): cấp yêu cầu 90, không phòng thủ, không gắn bộ của hệ đồ thường, có icon
            if (Jx2Items.Loaded)
                foreach (var p in VanSuc.PIECES)
                {
                    var t = Jx2Items.Get(p.Id); Assert.IsNotNull(t, p.Id); Assert.AreEqual(p.Slot, t.Slot); Assert.AreEqual(90, t.Lvl, p.Id);
                    Assert.AreEqual(0, t.PDef); Assert.AreEqual(0, t.MDef); Assert.AreEqual(0, t.Set); Assert.GreaterOrEqual(t.Icon, 0);
                    Assert.IsTrue(string.IsNullOrEmpty(t.Fixed), p.Id + " không có dòng cố định");
                }
        }

        [Test]
        public void TiTrongDongTheoScript()
        {
            Assert.AreEqual(1, VanSuc.Part(P("116_11"))); Assert.AreEqual(2, VanSuc.Part(P("113_11"))); Assert.AreEqual(3, VanSuc.Part(P("114_11")));
            Assert.AreEqual(4, VanSuc.Part(P("115_11"))); Assert.AreEqual(4, VanSuc.Part(P("117_11")));
            CollectionAssert.AreEqual(new[] { 10, 10, 20, 15, 10, 10, 15, 5, 5 }, VanSuc.LINES.Where(l => l.Zone == 1).Select(l => l.W[0]));
            Assert.AreEqual(24, VanSuc.LINES.Count(l => l.Zone == 2)); Assert.AreEqual(1, VanSuc.LINES.Count(l => l.Zone == 3));
            CollectionAssert.AreEqual(new[] { 50, 0, 0, 0 }, VanSuc.LineAt(2, 19).W, "tất cả thuộc tính chỉ ở mũ");
            CollectionAssert.AreEqual(new[] { 90, 98, 95, 90 }, VanSuc.LineAt(2, 11).W, "sát thương");
            CollectionAssert.AreEqual(new[] { 90, 100, 95, 90 }, VanSuc.LineAt(2, 17).W, "chính xác");
            CollectionAssert.AreEqual(new[] { 0, 0, 25, 0 }, VanSuc.LineAt(2, 22).W, "giảm thọ thương chỉ ở quần");
            CollectionAssert.AreEqual(new[] { 0, 0, 0, 25 }, VanSuc.LineAt(2, 21).W, "phá địch chỉ ở trang sức");
            CollectionAssert.AreEqual(new[] { "810", "1174", "14410", "14857" }, VanSuc.LineAt(1, 1).Attr);
            // Dòng game chưa có hiệu ứng nào thì không rút: kèm độc sát, kèm cổ độc; hai dòng kích hoạt khi bị đánh, khi đánh có từ vòng F, vô cụ,
            // phá địch từ khi game có điểm Phá Địch, Vô Cụ
            foreach (var no in new[] { 15, 16 }) Assert.IsFalse(VanSuc.Live(VanSuc.LineAt(2, no), 1), "dòng 2." + no);
            foreach (var no in new[] { 1, 6, 11, 12, 17, 18, 19, 20, 21, 22, 23, 24 }) Assert.IsTrue(VanSuc.Live(VanSuc.LineAt(2, no), 1), "dòng 2." + no);
            // Rút nhiều lần: dòng 2 "tất cả thuộc tính" chỉ ra trên mũ
            int muAll = 0;
            foreach (var id in new[] { "116_11", "113_11", "114_11", "115_11", "117_11" })
                for (int s = 0; s < 400; s++)
                {
                    var it = VanSuc.Make(P(id), 1, s + 1, new Rng(s * 13 + 5));
                    bool all = it.Affix.Any(a => a.K == "allPot5");
                    if (id == "116_11") { if (all) muAll++; } else Assert.IsFalse(all, id + " ra dòng tất cả thuộc tính");
                    Assert.IsFalse(it.Affix.Any(a => VanSuc.LineOf(a.J)?.Zone == 2 && new[] { 15, 16 }.Contains(VanSuc.LineOf(a.J).No)), "rút phải dòng chưa có tác dụng");
                }
            Assert.Greater(muAll, 0, "mũ có lúc ra dòng tất cả thuộc tính");
        }

        [Test]
        public void SinhMonBaDong()
        {
            var seen = new HashSet<string>();
            for (int q = 0; q <= 3; q++)
                foreach (var p in VanSuc.PIECES)
                {
                    var it = VanSuc.Make(p, q, 1, new Rng(q * 1000 + p.Detail * 7 + p.Lvl));
                    Assert.AreEqual(p.Slot, it.Slot); Assert.AreEqual(p.Id, it.T); Assert.AreEqual(q, it.Q); Assert.AreEqual(90, it.Lvl); Assert.AreEqual(p.Name, it.Name);
                    Assert.AreEqual(100, it.Dur); Assert.AreEqual(100, it.DurMax); Assert.AreEqual(0, it.Plus); Assert.IsNull(it.Bind, "Văn Sức không khóa");
                    var zones = it.Affix.Select(a => VanSuc.LineOf(a.J).Zone).Distinct().OrderBy(z => z).ToArray();
                    CollectionAssert.AreEqual(new[] { 1, 2, 3 }, zones, p.Id + " đủ ba dòng");
                    foreach (var a in it.Affix) { Assert.AreEqual(1 + q, a.L, "cấp dòng = 1 + phẩm chất"); seen.Add(a.K); }
                }
            Assert.IsTrue(seen.Count >= 15, "dòng đủ đa dạng: " + string.Join(",", seen));
            // Cùng seed thì cùng món
            var x = VanSuc.Make(P("113_27"), 2, 9, new Rng(5)); var y = VanSuc.Make(P("113_27"), 2, 9, new Rng(5));
            Assert.AreEqual(string.Join(";", x.Affix.Select(a => a.J + ":" + a.K + "=" + a.V)), string.Join(";", y.Affix.Select(a => a.J + ":" + a.K + "=" + a.V)));
        }

        [Test]
        public void TriSoDong()
        {
            // Dòng 1 "Sức mạnh + Gân cốt" 810 "225;35", công mọi hệ "10;10": Hoàn Mỹ cấp dòng 4 là (225 + 3·35)/10 = 33 mỗi tiềm năng, công 4
            // (tooltip VNG "33/33, công ngũ hành 4"); Vỡ cấp dòng 1 là 22,5 làm tròn như Math.round của JS (KimXa.Effect) thành 23, công 1
            var hm = VanSuc.MakeWith(P("116_11"), 3, 1, 1);
            Assert.AreEqual(33, V(hm, "coluc")); Assert.AreEqual(33, V(hm, "thechat")); Assert.AreEqual(4, V(hm, "ea_all"));
            var vo = VanSuc.MakeWith(P("116_11"), 0, 1, 1);
            Assert.AreEqual(23, V(vo, "coluc")); Assert.AreEqual(23, V(vo, "thechat")); Assert.AreEqual(1, V(vo, "ea_all"));
            Assert.IsTrue(vo.Affix.All(a => a.J == "810" && a.L == 1)); Assert.AreEqual(new double?[] { null, 1, 2 }, vo.Affix.Select(a => a.I).ToArray());
            // Cấp món 4: 14857 "450;90", "180;60": Hoàn Mỹ (450 + 270)/10 = 72, công (180 + 180)/10 = 36
            var hm4 = VanSuc.MakeWith(P("116_26"), 3, 1, 1); Assert.AreEqual(72, V(hm4, "coluc")); Assert.AreEqual(36, V(hm4, "ea_all"));
            // Dòng 3 cố định 800: sinh lực 5%, thủ mọi hệ 2 điểm, nội lực 3,5% (Vỡ cấp 1); khóa phần trăm ghi dạng phần
            var l3 = VanSuc.MakeWith(P("113_11"), 0, 1, 0, 0, 1);
            Assert.AreEqual(0.05, V(l3, "hpP"), 1e-9); Assert.AreEqual(2, V(l3, "ed_all")); Assert.AreEqual(0.035, V(l3, "mpP"), 1e-9);
            // Dòng 2 "tăng công Kim, giảm công hệ khác" 14151 giữ cả ba hiệu ứng: Kim +3, mọi hệ −3, Kim +3 (Vỡ cấp 1)
            var kim = VanSuc.MakeWith(P("113_11"), 0, 1, 0, 1);
            CollectionAssert.AreEqual(new[] { "ea_kim", "ea_all", "ea_kim" }, kim.Affix.Select(a => a.K)); CollectionAssert.AreEqual(new double[] { 3, -3, 3 }, kim.Affix.Select(a => a.V));
            // Sát thương 789 "150;50" Vô Hạ (cấp dòng 3): (150 + 100)/10 = 25; tỉ lệ nội ngoại công 790 "15;5" Vỡ: 1,5% mỗi loại
            Assert.AreEqual(25, V(VanSuc.MakeWith(P("113_11"), 2, 1, 0, 11), "dmg"));
            var pm = VanSuc.MakeWith(P("113_11"), 0, 1, 0, 12); Assert.AreEqual(0.015, V(pm, "patkP"), 1e-9); Assert.AreEqual(0.015, V(pm, "matkP"), 1e-9);
            // Vô cụ 14126 "200;100", phá địch 795 "100;70" cấp dòng 1: điểm engine 20 và 10
            var vc = VanSuc.Effects("14126", 1); Assert.AreEqual(1, vc.Count); Assert.AreEqual("voCu", vc[0].K); Assert.AreEqual(20, vc[0].V);
            var pd = VanSuc.Effects("795", 1); Assert.AreEqual(1, pd.Count); Assert.AreEqual("phaDich", pd[0].K); Assert.AreEqual(10, pd[0].V);
        }

        [Test]
        public void KhangTheoCuongHoaVaDiemNguHanh()
        {
            var g = NewGame(); var c = g.C;
            var st0 = Chars.CalcStats(c); Assert.IsNull(st0.EleAtk, "không mặc Văn Sức thì không có mảng"); Assert.IsNull(st0.EleDef);
            // Món cấp 1 hệ Kim không dòng: +0 thủ Kim 10, +15 thủ Kim 100 (armory_level.txt Fastness_1)
            var it = Bare(c, "116_11"); c.Equip[VanSuc.MU] = it;
            var st = Chars.CalcStats(c);
            CollectionAssert.AreEqual(new double[] { 10, 0, 0, 0, 0 }, st.EleDef); CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 0 }, st.EleAtk);
            it.Plus = 15; Assert.AreEqual(100, Chars.CalcStats(c).EleDef[0]);
            it.Plus = 7; Assert.AreEqual(52, Chars.CalcStats(c).EleDef[0]);
            // Cấp 6 hệ Thổ +15: 170
            var t6 = Bare(c, "114_50", 15); c.Equip[VanSuc.QUAN] = t6; Assert.AreEqual(170, Chars.CalcStats(c).EleDef[4]);
            // Dòng công, thủ cộng vào điểm: công Kim (dòng 2.1) và thủ mọi hệ (dòng 3) trên áo
            var ao = VanSuc.MakeWith(P("113_13"), 0, c.NextId++, 1, 1, 1); c.Equip[VanSuc.AO] = ao;
            st = Chars.CalcStats(c);
            // dòng 1 công mọi hệ +1; dòng 2 Kim +3 −3 +3 (hệ khác −3); dòng 3 thủ mọi hệ +2; áo hệ Thủy thủ +10
            CollectionAssert.AreEqual(new double[] { 4, -2, -2, -2, -2 }, st.EleAtk);
            CollectionAssert.AreEqual(new double[] { 52 + 2, 2, 10 + 2, 2, 170 + 2 }, st.EleDef);
            // Đồ thường không đổi: dòng thủ mọi hệ của Văn Sức không vào phần trăm kháng
            Assert.AreEqual(st0.Res["kim"], st.Res["kim"], 1e-12);
            // Player.St nhận mảng sau Refresh; món hỏng (độ bền 0) không cộng
            g.Refresh(); CollectionAssert.AreEqual(st.EleDef, g.Player.St.EleDef);
            ao.Dur = 0; Assert.AreEqual(54 - 2, Chars.CalcStats(c).EleDef[0]); ao.Dur = 100;
        }

        [Test]
        public void ThuongBoChiKhiDuNamMon()
        {
            var g = NewGame(); var c = g.C;
            // Long Văn cấp 4 (32340): công 10%, công mọi hệ 10, phá địch 50
            var ids = new[] { "116_26", "113_27", "114_28", "115_29", "117_30" };
            var its = ids.Select(id => Bare(c, id)).ToList();
            for (int i = 0; i < 4; i++) c.Equip[VanSuc.SLOTS[i]] = its[i];
            var s4 = Chars.CalcStats(c);
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 0 }, s4.EleAtk, "bốn món chưa bật bộ");
            c.Equip[VanSuc.TSUC2] = its[4];
            var s5 = Chars.CalcStats(c);
            CollectionAssert.AreEqual(new double[] { 10, 10, 10, 10, 10 }, s5.EleAtk, "đủ năm món: công mọi hệ +10");
            Assert.Greater(s5.Patk, s4.Patk, "công +10%"); Assert.Greater(s5.Matk, s4.Matk);
            var lv = VanSuc.SuitLive(32340);
            CollectionAssert.AreEqual(new[] { "patkP", "matkP", "ea_all", "phaDich" }, lv.Select(a => a.K));
            CollectionAssert.AreEqual(new[] { 0.1, 0.1, 10, 50 }, lv.Select(a => a.V));
            Assert.AreEqual(s4.PhaDich + 50, s5.PhaDich, "đủ năm món: Phá Địch +50");
            // Điểm thủ theo hệ của từng món cấp 4 (+0 là 40): Kim (mũ), Mộc (áo), Thủy (quần), Hỏa, Thổ (trang sức)
            CollectionAssert.AreEqual(new double[] { 40, 40, 40, 40, 40 }, s5.EleDef);
            // Một món của bộ khác (Phượng Văn 32341) thì không bật
            c.Equip[VanSuc.TSUC2] = Bare(c, "117_35");
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 0 }, Chars.CalcStats(c).EleAtk, "khác bộ không bật");
            // Đủ năm món Phượng Văn cấp 4: sinh lực 20%, thủ mọi hệ 10, vô cụ 60
            var fv = new[] { "116_31", "113_32", "114_33", "115_34", "117_35" };
            for (int i = 0; i < 4; i++) c.Equip[VanSuc.SLOTS[i]] = Bare(c, fv[i]);
            c.Equip.Delete(VanSuc.TSUC2); var f4 = Chars.CalcStats(c);
            c.Equip[VanSuc.TSUC2] = Bare(c, fv[4]); var f5 = Chars.CalcStats(c);
            Assert.Greater(f5.HpMax, f4.HpMax, "sinh lực +20%");
            CollectionAssert.AreEqual(new double[] { 50, 50, 50, 50, 50 }, f5.EleDef, "thủ mọi hệ +10 trên điểm thủ 40 của từng hệ");
            Assert.AreEqual(f4.VoCu + 60, f5.VoCu, "đủ năm món: Vô Cụ +60");
            var fl = VanSuc.SuitLive(32341); CollectionAssert.AreEqual(new[] { "hpP", "ed_all", "voCu" }, fl.Select(a => a.K)); CollectionAssert.AreEqual(new[] { 0.2, 10, 60 }, fl.Select(a => a.V));
            // Món cấp 1–3 không có bộ: đủ năm món cũng không thưởng
            var l1 = new[] { "116_11", "113_12", "114_13", "115_14", "117_15" };
            for (int i = 0; i < 5; i++) c.Equip[VanSuc.SLOTS[i]] = Bare(c, l1[i]);
            CollectionAssert.AreEqual(new double[] { 0, 0, 0, 0, 0 }, Chars.CalcStats(c).EleAtk);
        }

        [Test]
        public void CongThucNguHanhVng()
        {
            // Z = 70 ra +20,59% (500·70/170 phần nghìn)
            Assert.AreEqual(1 + 0.5 * 70 / 170, VanSuc.EleMul(new double[] { 70, 0, 0, 0, 0 }, null), 1e-12);
            Assert.AreEqual(0.2059, VanSuc.EleMul(new double[] { 30, 40, 0, 0, 0 }, new double[] { 0, 0, 5, 0, 0 }) - 1, 1e-4);
            // Mỗi hệ lấy công trừ thủ, hệ âm tính 0
            Assert.AreEqual(30, VanSuc.EleZ(new double[] { 50, 30, 0, 0, 0 }, new double[] { 20, 40, 0, 0, 0 }));
            Assert.AreEqual(0, VanSuc.EleZ(new double[] { -3, -3, 0, 0, 0 }, null));
            Assert.AreEqual(1, VanSuc.EleMul(null, new double[] { 10, 10, 10, 10, 10 }), "người đánh không có điểm công");
            Assert.AreEqual(1, VanSuc.EleMul(new double[] { 10, 0, 0, 0, 0 }, new double[] { 10, 0, 0, 0, 0 }));
            // Trần 50%
            Assert.Less(VanSuc.EleMul(new double[] { 1e9, 0, 0, 0, 0 }, null), 1.5);
        }

        [Test]
        public void CapMacHaiOTrangSucKhongKhoaKhongPhanGiai()
        {
            var g = NewGame(89); var c = g.C;
            var a = VanSuc.Make(P("115_11"), 1, c.NextId++, new Rng(1)); c.Bag.Add(a);
            Assert.AreEqual("Cần đạt cấp 90.", Chars.EquipWhy(c, a)); g.Equip(a); Assert.IsTrue(c.Bag.Contains(a), "cấp 89 chưa mặc được");
            c.Lvl = 90; g.Refresh(); Assert.IsNull(Chars.EquipWhy(c, a));
            g.Equip(a); Assert.AreSame(a, c.Equip[VanSuc.TSUC]); Assert.IsNull(a.Bind, "Văn Sức không khóa khi mặc");
            // Ngọc bội vào ô trang sức thứ hai; món thứ ba thay món yếu hơn (cấp món thấp hơn)
            var b = VanSuc.Make(P("117_22"), 1, c.NextId++, new Rng(2)); c.Bag.Add(b); g.Equip(b); Assert.AreSame(b, c.Equip[VanSuc.TSUC2]);
            var d = VanSuc.Make(P("115_17"), 1, c.NextId++, new Rng(3)); c.Bag.Add(d); g.Equip(d);
            Assert.AreSame(d, c.Equip[VanSuc.TSUC]); Assert.AreSame(b, c.Equip[VanSuc.TSUC2]); Assert.IsTrue(c.Bag.Contains(a), "món cấp 1 bị thay về túi");
            // Mũ vào ô của nó, không đụng ô Mão của đồ thường
            var helm = c.Equip["helm"]; var mu = VanSuc.Make(P("116_12"), 0, c.NextId++, new Rng(4)); c.Bag.Add(mu); g.Equip(mu);
            Assert.AreSame(mu, c.Equip[VanSuc.MU]); Assert.AreSame(helm, c.Equip["helm"]);
            // Không phân giải, không cường hóa ở thợ rèn, bán thương nhân được; tháo ra về túi
            Assert.IsFalse(Items.CanDismantle(a)); Assert.IsFalse(g.Dismantle(a)); Assert.IsTrue(c.Bag.Contains(a));
            g.Unequip(VanSuc.TSUC2); Assert.IsTrue(c.Bag.Contains(b)); Assert.IsNull(c.Equip[VanSuc.TSUC2]);
            Assert.IsTrue(g.Sell(a)); Assert.IsFalse(c.Bag.Contains(a));
            // Không hao mòn: ô Văn Sức không nằm trong danh sách ô bị mòn khi trúng đòn
            var worn = (string[])typeof(Game).GetField("WORN", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            foreach (var s in VanSuc.SLOTS) CollectionAssert.DoesNotContain(worn, s);
        }

        [Test]
        public void LuuVaNapLai()
        {
            var g = NewGame(); var c = g.C;
            var a = VanSuc.Make(P("113_27"), 2, c.NextId++, new Rng(11)); a.Plus = 7; c.Bag.Add(a); g.Equip(a);
            var b = VanSuc.Make(P("117_18"), 3, c.NextId++, new Rng(12)); b.Plus = 15; c.Equip[VanSuc.TSUC2] = b;
            var e = VanSuc.Make(P("114_40"), 0, c.NextId++, new Rng(13)); c.Bag.Add(e);
            var js = SaveFile.Serialize(c); var d = SaveFile.Parse(js, c.Epoch);
            Assert.IsNotNull(d, "nạp lại hỏng");
            string Sig(Item x) => x.T + "|" + x.Slot + "|" + x.Q + "|" + x.Plus + "|" + x.Bind + "|" + string.Join(";", x.Affix.Select(f => f.J + ":" + f.K + "=" + f.V + "@" + f.L + "#" + f.I));
            Assert.AreEqual(Sig(a), Sig(d.Equip[VanSuc.AO])); Assert.AreEqual(Sig(b), Sig(d.Equip[VanSuc.TSUC2]));
            Assert.AreEqual(Sig(e), Sig(d.Bag.Find(x => x.T == e.T)));
            Assert.AreEqual(js, SaveFile.Serialize(d), "ghi lại lần hai khác lần đầu");
            CollectionAssert.AreEqual(Chars.CalcStats(c).EleDef, Chars.CalcStats(d).EleDef);
            CollectionAssert.AreEqual(Chars.CalcStats(c).EleAtk, Chars.CalcStats(d).EleAtk);
        }

        [Test]
        public void QuaiCoDiemNguHanhTheoServerVaLucChien()
        {
            // npc_wuxing của server: trong các mẫu quái game có, chỉ quái dã ngoại cấp 75–99 mang điểm công, không quái nào có điểm thủ. Danh
            // sách lấy theo dữ liệu sinh (Jx2Npcs, gen_npcs.py nối mẫu qua npc_replace_name): quái nào có điểm cũng phải là mẫu server
            var pts = World.MOBS.Values().Where(m => m.EleAtk != null || m.EleDef != null).ToList();
            Assert.That(pts.Count, Is.GreaterThanOrEqualTo(6));
            foreach (var p in pts)
            {
                Assert.That(System.Text.RegularExpressions.Regex.IsMatch(p.Id, "^jxm_[0-9]+$"), p.Id + ": điểm ngũ hành chỉ đến từ mẫu server");
                Assert.IsNull(p.EleDef, p.Id + ": npc_wuxing không cho quái điểm thủ");
            }
            CollectionAssert.IsSubsetOf(new[] { "jxm_154", "jxm_157", "jxm_358", "jxm_360", "jxm_1424", "jxm_1427" }, pts.Select(m => m.Id));
            // Đối chiếu tay vài dòng npc_wuxing (thứ tự Kim, Mộc, Thủy, Hỏa, Thổ): Ninh Nguyệt Tiên Tử công Thủy 100, Đầu Mục của nó thêm 15 mỗi
            // hệ còn lại, Lam Kỳ Thích Khách công Thủy 120, Giang Hồ Hỗn Hỗn công Kim và Mộc 50
            CollectionAssert.AreEqual(new double[] { 0, 0, 100, 0, 0 }, World.MOBS["jxm_2259"].EleAtk);
            CollectionAssert.AreEqual(new double[] { 15, 15, 100, 15, 15 }, World.MOBS["jxm_2264"].EleAtk);
            CollectionAssert.AreEqual(new double[] { 0, 0, 120, 0, 0 }, World.MOBS["jxm_2214"].EleAtk);
            CollectionAssert.AreEqual(new double[] { 50, 50, 0, 0, 0 }, World.MOBS["jxm_3075"].EleAtk);
            var cung = World.MOBS["jxm_360"]; CollectionAssert.AreEqual(new double[] { 0, 50, 0, 0, 0 }, cung.EleAtk); Assert.IsNull(cung.EleDef);
            // MkMob chép điểm sang Stats của quái, bản sao riêng
            var g = NewGame();
            var mk = typeof(Game).GetMethod("MkMob", BindingFlags.NonPublic | BindingFlags.Instance);
            var m = (Actor)mk.Invoke(g, new object[] { cung, 80.0, g.Player.X, g.Player.Y, false, true });
            CollectionAssert.AreEqual(cung.EleAtk, m.St.EleAtk); Assert.AreNotSame(cung.EleAtk, m.St.EleAtk); Assert.IsNull(m.St.EleDef);
            Assert.AreEqual(1 + 0.5 * 50 / 150.0, VanSuc.EleMul(m.St.EleAtk, null), 1e-9, "người không có điểm thủ chịu thêm 16,7%");
            Assert.AreEqual(1, VanSuc.EleMul(m.St.EleAtk, new double[] { 0, 50, 0, 0, 0 }), 1e-9);
            // Lực chiến: điểm thủ tăng tới mốc 50 mỗi hệ rồi thôi, điểm công luôn tăng
            var s = Chars.CalcStats(g.C); double p0 = Chars.Power(s, 90, "ngoai");
            s.EleDef = new double[] { 0, 50, 0, 0, 0 }; double p1 = Chars.Power(s, 90, "ngoai");
            s.EleDef = new double[] { 50, 50, 50, 50, 50 }; double p2 = Chars.Power(s, 90, "ngoai");
            s.EleDef = new double[] { 80, 80, 80, 80, 80 }; double p3 = Chars.Power(s, 90, "ngoai");
            Assert.Greater(p1, p0); Assert.Greater(p2, p1); Assert.AreEqual(p2, p3);
            s.EleAtk = new double[] { 20, 0, 0, 0, 0 }; Assert.Greater(Chars.Power(s, 90, "ngoai"), p2);
        }
    }
}
