// Nga Mi buff (chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md, Sim/Game.NgaMi.cs): tạo Nga Mi Phật gia, save bản 34, kinh nghiệm
// như nhân vật chính từ mọi nguồn (31/12/2026) và trần cấp, tiềm năng, võ công bằng kinh nghiệm của Nga Mi và tiền chung, mặc đồ từ Túi đồ,
// nút buff, giữ bản mạnh hơn, lôi đài, auto, đồ rơi gieo theo Nga Mi, cửa hàng sư môn Nga Mi Phật gia ở Sứ giả môn phái (31/12/2026).
using System;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Char = LacKiem.Sim.Char;

namespace LacKiem.Tests
{
    public class NgaMiTests
    {
        const double DT = 0.05, NOW = 1767229200000;
        static readonly string[] SKILLS50 = { "jx75", "jx76", "jx78", "jx79", "jx80", "jx81", "jx83", "jx85", "jx86", "jx87" };

        /// <summary>Nhân vật chính Dương Gia đã bái sư, cấp lvl, đủ danh vọng học chiêu; có Nga Mi tên "Tiểu Nga" khi nm</summary>
        static Game Hero(double lvl = 60, bool nm = true, double seed = 7)
        {
            var c = Chars.SimChar("Bánh Mì Pate", BotConfig.DefaultBot()); var g = new Game(c, seed);
            Assert.IsTrue(g.TestBoost("duonggia")); c.Lvl = lvl; c.Xp = 0; c.Fame = 20000; c.Money = 1e9; g.Refresh();
            if (nm) Assert.IsNull(g.NmCreate("Tiểu Nga"));
            return g;
        }
        static void Step(Game g, int n = 1) { for (int i = 0; i < n; i++) { g.Tick(DT); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; } }
        /// <summary>Đưa Nga Mi lên cấp lvl (nhân vật chính phải từ cấp đó trở lên) và học sẵn các chiêu tăng sức tới cấp 50</summary>
        static Char Learned(Game g, double lvl = 50)
        {
            var nm = g.NmChar; nm.Lvl = lvl;
            foreach (var id in SKILLS50) nm.Skills[id] = 1;
            nm.Skills["jx76"] = 4; nm.Skills["jx80"] = 5;
            return nm;
        }
        static void Give(Game g, Actor a, Buff b) =>
            typeof(Game).GetMethod("AddBuff", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, new object[] { a, b });

        [Test]
        public void TaoNgaMiNhuVuaBaiSu()
        {
            var c = Chars.SimChar("Bánh Mì Pate", BotConfig.DefaultBot()); var g = new Game(c, 7);
            Assert.IsFalse(g.NmShown); Assert.IsFalse(g.NmCanCreate); StringAssert.Contains("bái sư", g.NmCreateWhy("Tiểu Nga"));
            StringAssert.Contains("Bái sư", g.NmBuffWhy());
            Assert.IsTrue(g.TestBoost("duonggia"));
            Assert.IsTrue(g.NmShown); Assert.IsTrue(g.NmCanCreate); StringAssert.Contains("Chưa có Nga Mi", g.NmBuffWhy());
            StringAssert.Contains("ký tự", g.NmCreateWhy("A")); StringAssert.Contains("ký tự", g.NmCreateWhy(new string('a', NgaMi.NAME_MAX + 1)));
            StringAssert.Contains("trùng", g.NmCreateWhy(" bánh mì   PATE "));
            double id0 = c.NextId;
            Assert.IsNull(g.NmCreate("  Tiểu   Nga "));
            var nm = g.NmChar; Assert.IsNotNull(nm); Assert.AreSame(nm, c.NgaMi);
            Assert.AreEqual("Tiểu Nga", nm.Name); Assert.AreEqual(NgaMi.START_LVL, nm.Lvl); Assert.AreEqual(0, nm.Xp);
            Assert.AreEqual(NgaMi.SECT, nm.Sect); Assert.AreEqual(NgaMi.BRANCH, nm.Branch); Assert.AreEqual(NgaMi.GENDER, nm.Gender);
            Assert.AreEqual(1, nm.Skills[Skills.Basic(NgaMi.SECT, NgaMi.BRANCH).Id], "đòn thường cấp 1");
            Assert.AreEqual(1, nm.Skills.Count);
            // Như vừa bái sư: gốc về 1, mọi điểm chưa cộng
            Assert.AreEqual(Chars.TotalPotential(NgaMi.START_LVL, 0) + Chars.FreeStart(nm), nm.AttrPts);
            Assert.AreEqual(0, g.NmAttrSpent());
            var w = nm.Equip["weapon"]; Assert.IsNotNull(w, "kiếm nhập môn"); Assert.AreEqual("sword", w.WeaponType); Assert.AreEqual(id0, w.Id, "id món theo dãy của nhân vật chính");
            Assert.AreEqual(id0 + 1, c.NextId); Assert.IsTrue(Chars.Armed(nm));
            Assert.AreEqual(0, nm.Bag.Count); StringAssert.Contains("Đã có", g.NmCreateWhy("Khác"));
            StringAssert.Contains("chưa học chiêu tăng sức", g.NmBuffWhy());
            Assert.Greater(g.NmPower(), 0);
        }

        [Test]
        public void GhiNapBan34()
        {
            var g = Hero(); var c = g.C; var nm = Learned(g); nm.Xp = 1234; nm.Attr["noinang"] = 7;
            var js = SaveFile.Serialize(c); StringAssert.Contains("\"ngaMi\":{", js);
            var d = SaveFile.Parse(js, NOW); Assert.IsNotNull(d); Assert.AreEqual(Chars.SAVE_V, d.V);
            Assert.IsNotNull(d.NgaMi); Assert.AreEqual("Tiểu Nga", d.NgaMi.Name); Assert.AreEqual(50, d.NgaMi.Lvl); Assert.AreEqual(1234, d.NgaMi.Xp);
            Assert.AreEqual(7, d.NgaMi.Attr["noinang"]); Assert.AreEqual(4, d.NgaMi.Skills["jx76"]); Assert.AreEqual(nm.Equip["weapon"].Id, d.NgaMi.Equip["weapon"].Id);
            Assert.AreEqual(js, SaveFile.Serialize(d), "ghi lại lần hai giống lần đầu");
            var g2 = new Game(d, 7); Assert.IsNotNull(g2.NmStats()); Assert.IsNull(g2.NmBuffWhy());
            // Bản 33 chưa có Nga Mi: nạp lên bản 34, không có Nga Mi
            var j = JObject.Parse(js); j["v"] = 33.0; j.Remove("ngaMi");
            var o = SaveFile.Parse(j.ToString(Newtonsoft.Json.Formatting.None), NOW); Assert.IsNotNull(o); Assert.AreEqual(Chars.SAVE_V, o.V); Assert.IsNull(o.NgaMi);
            // Dị dạng không ném lỗi: không phải object, sai phái thì bỏ; thiếu khóa tiềm năng, túi có đồ, cấp lố, Nga Mi lồng thì sửa
            foreach (var bad in new JToken[] { "x", 5, new JArray(), JObject.Parse("{\"lvl\":\"9\",\"sect\":\"ngami\"}"), JObject.Parse("{\"lvl\":9,\"sect\":\"vodang\"}") })
            {
                var k = JObject.Parse(js); k["ngaMi"] = bad;
                var r = SaveFile.Parse(k.ToString(Newtonsoft.Json.Formatting.None), NOW); Assert.IsNotNull(r, bad.ToString()); Assert.IsNull(r.NgaMi, bad.ToString());
            }
            var m = JObject.Parse(js); var n = (JObject)m["ngaMi"];
            n["attr"] = JObject.Parse("{\"noinang\":-3,\"thechat\":\"a\"}"); n["bag"] = JArray.Parse("[1,2]"); n["lvl"] = 999; n["ngaMi"] = new JObject { ["lvl"] = 1, ["sect"] = "ngami" };
            n["equip"]["helm"] = "mũ"; n["skills"]["jx79"] = -2; n["branch"] = "jx9"; n["gender"] = "nam";
            var f = SaveFile.Parse(m.ToString(Newtonsoft.Json.Formatting.None), NOW); Assert.IsNotNull(f); var fn = f.NgaMi; Assert.IsNotNull(fn);
            Assert.AreEqual(World.LEVEL_MAX, fn.Lvl); Assert.AreEqual(0, fn.Bag.Count); Assert.IsNull(fn.NgaMi); Assert.IsFalse(fn.Equip.Has("helm"));
            foreach (var key in Attrs.ATTR_IDS) Assert.IsTrue(fn.Attr.Has(key), key);
            Assert.AreEqual(0, fn.Attr["noinang"]); Assert.IsFalse(fn.Skills.Has("jx79")); Assert.AreEqual(NgaMi.BRANCH, fn.Branch); Assert.AreEqual(NgaMi.GENDER, fn.Gender);
            Assert.IsNotNull(new Game(f, 7).NmStats());
            // Thiếu các trường danh sách (save sửa tay, bản dở): nạp, tính chỉ số, bấm nút vẫn chạy
            var q = JObject.Parse(js); var qn = (JObject)q["ngaMi"];
            foreach (var key in new[] { "pearls", "pearlBag", "box", "boxMats", "books", "mounts", "pots", "stat", "daily", "hotbar", "sumon", "quests", "name" }) qn.Remove(key);
            var h = SaveFile.Parse(q.ToString(Newtonsoft.Json.Formatting.None), NOW); Assert.IsNotNull(h?.NgaMi);
            var g3 = new Game(h, 7); Assert.IsNotNull(g3.NmStats()); Assert.IsNull(g3.NgaMiBuff()); Assert.Greater(g3.NmPower(), 0);
            Assert.AreEqual("Nga Mi", h.NgaMi.Name, "thiếu tên thì đặt tên mặc định");
            Assert.IsNotNull(SaveFile.Parse(SaveFile.Serialize(h), NOW)?.NgaMi);
        }

        [Test]
        public void KinhNghiemMoiNguonNhuNhanVatChinhKhongBiChia()
        {
            double Kill(Game g, out double nmGain)
            {
                g.Enter("jx306"); Step(g);
                var m = g.Mobs.Where(x => x.Hp > 0 && x.Def != null && x.Def.Boss != true && x.Elite != true).OrderBy(x => x.Id).First();
                var p = g.Player; double xp0 = g.C.Xp, lv0 = g.C.Lvl; var nm = g.NmChar; double n0 = nm?.Xp ?? 0, nl0 = nm?.Lvl ?? 0;
                p.X = p.Px = m.X + 1; p.Y = p.Py = m.Y; p.Path.Clear(); m.Hp = 1; g.Attack(m.Id);
                for (int i = 0; i < 400 && m.Hp > 0; i++) Step(g);
                Assert.LessOrEqual(m.Hp, 0); Assert.AreEqual(lv0, g.C.Lvl);
                nmGain = nm == null ? 0 : nm.Xp - n0; Assert.AreEqual(nl0, nm?.Lvl ?? 0, "Nga Mi chưa lên cấp ở lượt thử");
                return g.C.Xp - xp0;
            }
            // Hạ quái: Nga Mi nhận đúng số nhân vật chính nhận, nhân vật chính nhận như khi không có Nga Mi
            var a = Hero(40, true); a.NmChar.Lvl = 39; double ga = Kill(a, out double na);
            var b = Hero(40, false); double gb = Kill(b, out _);
            Assert.Greater(ga, 0); Assert.AreEqual(gb, ga, 1e-9, "nhân vật chính nhận đúng như khi không có Nga Mi");
            Assert.AreEqual(ga, na, 1e-9, "Nga Mi nhận đúng số nhân vật chính nhận");
            // Nguồn khác (thưởng nhiệm vụ, vật phẩm): cùng số, kể cả hệ số tạm thời của nhân vật chính
            var nm = a.NmChar; double n1 = nm.Xp, c1 = a.C.Xp;
            double r = a.RewardXp(1234); Assert.AreEqual(1234, r); Assert.AreEqual(c1 + 1234, a.C.Xp); Assert.AreEqual(n1 + 1234, nm.Xp);
            a.SetXpMul(2); double n2 = nm.Xp; double r2 = a.GainXp(100); a.SetXpMul(1);
            Assert.AreEqual(200, r2); Assert.AreEqual(n2 + 200, nm.Xp, "hệ số của nhân vật chính tính cho cả Nga Mi");
            // Nhân vật chính cấp tối đa vẫn chia cho Nga Mi
            a.C.Lvl = World.LEVEL_MAX; double n3 = nm.Xp; Assert.AreEqual(0, a.GainXp(50)); Assert.AreEqual(n3 + 50, nm.Xp);
        }

        [Test]
        public void ThuVoCongKhongChiaKinhNghiem()
        {
            var g = Hero(40); var nm = g.NmChar; nm.Lvl = 20;
            g.StartTest("vodang"); Assert.IsNotNull(g.Testing);
            g.GainXp(5000); Assert.AreEqual(0, g.NmChar.Xp, "đang thử võ công thì Nga Mi không nhận");
            g.EndTest(); Assert.AreEqual(20, g.NmChar.Lvl); Assert.AreEqual(0, g.NmChar.Xp);
        }

        [Test]
        public void TranCapBangNhanVatChinhTichDayThanh()
        {
            var g = Hero(12); var c = g.C; var nm = g.NmChar; double pts0 = nm.AttrPts;
            g.NmGainXp(1e12);
            Assert.AreEqual(12, nm.Lvl, "không vượt cấp nhân vật chính"); Assert.AreEqual(World.XpNeed(12, 0), nm.Xp, "tích tới đầy thanh rồi dừng");
            Assert.AreEqual(pts0 + Attrs.PotAt(11, 0) + Attrs.PotAt(12, 0), nm.AttrPts, "lên cấp nhận điểm tiềm năng");
            double v = g.GainXp(World.XpNeed(12, c.Rebirth) - c.Xp);
            Assert.AreEqual(13, c.Lvl); Assert.AreEqual(13, nm.Lvl, "nhân vật chính lên cấp thì Nga Mi đầy thanh lên theo");
            Assert.AreEqual(Math.Min(v, World.XpNeed(13, 0)), nm.Xp, "rồi nhận thêm đúng số nhân vật chính vừa nhận");
        }

        [Test]
        public void TiemNangCongTayTayMienPhi()
        {
            var g = Hero(80); var nm = g.NmChar; nm.Lvl = 80; nm.AttrPts = 300; double hp0 = g.NmStats().HpMax; var mainAttr = Json.Stringify(g.C.Attr); double mainPts = g.C.AttrPts;
            g.NmAddAttr("thechat", 50); Assert.AreEqual(50, nm.Attr["thechat"]); Assert.AreEqual(250, nm.AttrPts);
            Assert.Greater(g.NmStats().HpMax, hp0, "chỉ số tính lại sau khi cộng");
            g.NmAddAttr("noinang", 1e6); Assert.AreEqual(0, nm.AttrPts, "không cộng quá số điểm có");
            Assert.AreEqual(300, g.NmAttrSpent());
            Assert.IsNull(g.NmResetWhy(), "cấp 80 vẫn tẩy được (luôn miễn phí)"); Assert.IsTrue(g.NmResetAttrs());
            Assert.AreEqual(0, g.NmAttrSpent()); Assert.AreEqual(300, nm.AttrPts); Assert.AreEqual(g.NmStats().HpMax, hp0, 1e-9);
            Assert.IsNotNull(g.NmResetWhy()); Assert.IsFalse(g.NmResetAttrs());
            Assert.AreEqual(mainAttr, Json.Stringify(g.C.Attr), "tiềm năng nhân vật chính không đổi"); Assert.AreEqual(mainPts, g.C.AttrPts);
        }

        [Test]
        public void VoCongBangKinhNghiemNgaMiTienChung()
        {
            var g = Hero(60); var c = g.C; var nm = g.NmChar;
            Assert.AreEqual("lvl", g.NmLearnWhy("jx79"), "Độ Nguyên Quyết mở ở cấp 20");
            Assert.IsNull(g.NmLearnWhy("jx75")); Assert.IsTrue(g.NmLearn("jx75")); Assert.AreEqual(1, nm.Skills["jx75"]);
            Assert.IsTrue(g.NmLearn("jx76")); Assert.AreEqual(1, nm.Skills["jx76"], "Quan Âm Quyết cần Ngọc Nữ Tâm Kinh cấp 1");
            // Lên cấp tốn kinh nghiệm của Nga Mi, tiền của nhân vật chính
            nm.Lvl = 30; nm.Xp = 0; Assert.AreEqual("xp", g.NmLearnWhy("jx76"));
            var k = g.NmLearnCost("jx76"); Assert.Greater(k.Xp, 0); Assert.Greater(k.Money, 0);
            nm.Xp = k.Xp + 5; double money = c.Money, mainXp = c.Xp;
            Assert.IsTrue(g.NmLearn("jx76")); Assert.AreEqual(2, nm.Skills["jx76"]); Assert.AreEqual(5, nm.Xp, 1e-9); Assert.AreEqual(money - k.Money, c.Money, 1e-9);
            Assert.AreEqual(mainXp, c.Xp, "kinh nghiệm nhân vật chính không đổi"); Assert.AreEqual(0, c.Skills["jx76"]);
            c.Money = 0; nm.Xp = 1e9; Assert.AreEqual("money", g.NmLearnWhy("jx76"), "ví chung"); c.Money = 1e9;
            Assert.AreEqual("req", g.NmLearnWhy("jx81"), "Liên Hoa cần Quan Âm cấp 4");
            // Danh vọng của nhân vật chính mở cổng học chiêu (Đại Bi Chú cấp 55 cần 3.000)
            nm.Lvl = 60; nm.Skills["jx84"] = 4; c.Fame = 0; Assert.AreEqual("fame", g.NmLearnWhy("jx88"));
            c.Fame = 3000; Assert.IsNull(g.NmLearnWhy("jx88"));
            Assert.AreEqual("branch", g.NmLearnWhy(Skills.Of(c.Sect, c.Branch)[0].Id), "chiêu phái khác");
            Assert.IsTrue(g.NmSkillList().All(s => s.Sect == NgaMi.SECT && s.Branch == NgaMi.BRANCH && !s.Book));
        }

        [Test]
        public void MacDoTuTuiDoChinOKhongMon()
        {
            var g = Hero(60); var c = g.C; var nm = g.NmChar; var rng = new Rng(9);
            var it = Items.MakeItem(rng, c.NextId++, NgaMi.SECT, 10, 1, "armor"); Items.ApplyJx2(it, NgaMi.GENDER, NgaMi.BRANCH, true);
            if (Chars.BagFull(c)) c.Bag.RemoveAt(0);
            c.Bag.Add(it); double def0 = g.NmStats().Pdef;
            Assert.IsTrue(g.NmCanEquip(it)); Assert.IsNull(g.NmEquip(it));
            Assert.AreSame(it, nm.Equip["armor"]); Assert.IsFalse(c.Bag.Contains(it)); Assert.AreNotSame(it, c.Equip["armor"]);
            Assert.AreNotEqual(def0, g.NmStats().Pdef, "chỉ số tính lại sau khi mặc");
            // Mặc thay: món cũ về Túi đồ
            var it2 = Items.MakeItem(rng, c.NextId++, NgaMi.SECT, 10, 2, "armor"); Items.ApplyJx2(it2, NgaMi.GENDER, NgaMi.BRANCH, true);
            if (Chars.BagFull(c)) c.Bag.RemoveAt(0);
            c.Bag.Add(it2); Assert.IsNull(g.NmEquip(it2)); Assert.AreSame(it2, nm.Equip["armor"]); Assert.IsTrue(c.Bag.Contains(it));
            StringAssert.Contains("Túi đồ", g.NmEquipWhy(it2), "món không ở trong Túi đồ");
            if (Jx2Items.Loaded)
            {
                // Đồ của nhân vật chính (Dương Gia nam) Nga Mi không mặc được
                var mine = Items.MakeItem(rng, c.NextId++, c.Sect, 10, 1, "armor"); Items.ApplyJx2(mine, c.Gender, c.Branch, true);
                if (Chars.BagFull(c)) c.Bag.RemoveAt(0);
                c.Bag.Add(mine); Assert.IsNotNull(g.NmEquipWhy(mine));
            }
            // Tháo về Túi đồ; Túi đồ đầy thì không tháo
            while (!Chars.BagFull(c)) c.Bag.Add(Items.MakeItem(rng, c.NextId++, c.Sect, 10, 0, "helm"));
            StringAssert.Contains("đầy", g.NmUnequip("armor")); Assert.AreSame(it2, nm.Equip["armor"]);
            c.Bag.RemoveAt(c.Bag.Count - 1); Assert.IsNull(g.NmUnequip("armor")); Assert.IsNull(nm.Equip["armor"]); Assert.IsTrue(c.Bag.Contains(it2));
            Assert.IsNotNull(g.NmUnequip("armor"), "ô trống");
            Assert.IsFalse(NgaMi.SLOTS.Contains("horse"), "không có ô thú cưỡi"); Assert.AreEqual(9, NgaMi.SLOTS.Length);
        }

        [Test]
        public void NutBuffTheoDoTiemNangCapChieu()
        {
            var g = Hero(60); var nm = Learned(g); var p = g.Player;
            Assert.IsNull(g.NmBuffWhy()); Assert.IsNull(g.NgaMiBuff());
            foreach (var id in NgaMi.BUFFS) { var b = p.Buffs.Find(x => x.Id == id); Assert.IsNotNull(b, id); Assert.AreEqual(NgaMi.SRC, b.Src); Assert.IsTrue(b.Good); }
            Assert.IsNull(p.Buffs.Find(x => x.Id == "jx80"), "tạm không có Phật Quang Phổ Chiếu");
            Assert.IsNull(p.Buffs.Find(x => x.Id == "jx76"), "không có hồi máu");
            var bd = p.Buffs.Find(x => x.Id == "jx85"); Assert.AreEqual(Skills.At(Skills.SKILL["jx85"], 1).Buff.Dur * ThuongHai.BuffTimeK(Skills.At(Skills.SKILL["jx85"], 1), g.NmStats()), bd.T.Value, 1e-9);
            // Hiệu quả theo tiềm năng của Nga Mi (Phật Quang Chiến Khí: lực đánh theo Nội công) và theo cấp chiêu
            double atk0 = p.Buffs.Find(x => x.Id == "jx86").AtkP.Value;
            nm.AttrPts = 500; g.NmAddAttr("noinang", 400); Assert.IsNull(g.NgaMiBuff());
            double atk1 = p.Buffs.Find(x => x.Id == "jx86").AtkP.Value; Assert.Greater(atk1, atk0, "thêm Nội công thì mạnh hơn");
            nm.Skills["jx86"] = 6; Assert.IsNull(g.NgaMiBuff()); Assert.Greater(p.Buffs.Find(x => x.Id == "jx86").AtkP.Value, atk1, "cấp chiêu cao hơn thì mạnh hơn");
            double hp0 = p.Buffs.Find(x => x.Id == "jx85").HpMaxP.Value; nm.Skills["jx85"] = 5; Assert.IsNull(g.NgaMiBuff()); Assert.Greater(p.Buffs.Find(x => x.Id == "jx85").HpMaxP.Value, hp0);
            // Nhân vật chính có chỉ số theo buff
            g.Refresh();
            // Không cầm kiếm thì không buff
            Assert.IsNull(g.NmUnequip("weapon")); StringAssert.Contains("kiếm", g.NmBuffWhy()); Assert.IsNotNull(g.NgaMiBuff());
        }

        [Test]
        public void BatDietTangGioiHanSinhLuc()
        {
            // Bất Diệt Tâm Pháp (JX2 state_life_max_percent_add, chủ dự án báo 31/12/2026): giới hạn sinh lực +19% ở cấp 2, cộng 0,05% mỗi điểm
            // Dẻo Dai (Gân cốt) của Nga Mi, trần 90%; máu đang có giữ nguyên; dựng lại chỉ số không mất phần tăng; hết buff thì giới hạn về như cũ
            var g = Hero(60); var nm = Learned(g); nm.Skills["jx85"] = 2; var p = g.Player;
            g.Refresh(); double base0 = p.St.HpMax, hp0 = p.Hp;
            Assert.IsNull(g.NgaMiBuff());
            var bd = p.Buffs.Find(x => x.Id == "jx85"); Assert.IsNull(bd.Dr, "không còn quy về giảm sát thương");
            double want = Math.Floor(Math.Min(0.9, 0.19 + 0.0005 * g.NmStats().Pts[Array.IndexOf(Attrs.ATTR_IDS, "thechat")]) * 100 + 1e-6) / 100;
            Assert.AreEqual(want, bd.HpMaxP.Value, 1e-9);
            Assert.AreEqual(base0 * (1 + want), p.St.HpMax, 1e-6, "sinh lực tối đa tăng ngay khi nhận buff"); Assert.AreEqual(hp0, p.Hp, 1e-9, "máu đang có giữ nguyên");
            StringAssert.Contains("giới hạn sinh lực +", string.Join("; ", SkillText.BuffLines(bd)));
            g.Refresh(); Assert.AreEqual(base0 * (1 + want), p.St.HpMax, 1e-6, "Refresh giữ phần tăng");
            Assert.AreEqual(base0, Chars.CalcStats(g.C).HpMax, 1e-6, "chỉ số gốc không đổi");
            p.Hp = p.St.HpMax; Step(g); Assert.AreEqual(base0 * (1 + want), p.St.HpMax, 1e-6, "nhịp sau vẫn giữ, không nhân hai lần");
            // Hết buff: giới hạn về như cũ, máu kẹp xuống
            bd.T = 0.01; for (int i = 0; i < 3; i++) { g.Tick(DT); g.Events.Clear(); }
            Assert.IsNull(p.Buffs.Find(x => x.Id == "jx85")); Assert.AreEqual(base0, p.St.HpMax, 1e-6); Assert.LessOrEqual(p.Hp, base0 + 1e-6);
            // Gân cốt cao thì kẹp ở 90% (người tung giả có 3.000 Dẻo Dai)
            var sd5 = Skills.At(Skills.SKILL["jx85"], 5); var nb = sd5.Buff.Clone();
            var pts = new double[Attrs.ATTR_IDS.Length]; pts[Array.IndexOf(Attrs.ATTR_IDS, "thechat")] = 3000;
            var caster = new Actor { St = new Stats { Pts = pts }, Buffs = new System.Collections.Generic.List<Buff>() };
            typeof(Game).GetMethod("BuffAttr", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, new object[] { nb, sd5, caster });
            Assert.AreEqual(0.9, nb.HpMaxP.Value, 1e-9);
        }

        [Test]
        public void BuffKhopMoTaChieu()
        {
            // Số của buff trên nút Nga Mi (tab Buff) bằng số trong mô tả chiêu JX2 tính bằng tiềm năng của Nga Mi (chủ dự án báo 31/12/2026: Lưu
            // Thủy Quyết 29% so với 44%, Liên Hoa Tâm Kinh 45,6% so với 45%): phần theo tiềm năng, hệ số theo cấp, bỏ phần lẻ như mô tả
            var g = Hero(90); var nm = Learned(g, 60);
            nm.AttrPts = 2000; g.NmAddAttr("thechat", 300); g.NmAddAttr("noinang", 400);
            var st = g.NmStats(); double P(string a) => st.Pts[Array.IndexOf(Attrs.ATTR_IDS, a)];
            void Check(string id, int lv, int tok, Func<Buff, double?> get)
            {
                nm.Skills[id] = lv; var pv = g.NmPreview().Find(x => x.Sd.Id == id); Assert.IsNotNull(pv.B, id);
                string want = SkillText.TokText(SkillText.Jx2Desc(id).Toks[tok], lv, P);
                Assert.AreEqual(want, Js.Num(Math.Round(get(pv.B).Value * 100, 6)), id + " cấp " + lv);
            }
            Check("jx83", 9, 2, b => b.Speed); Check("jx83", 3, 2, b => b.Speed);
            Check("jx81", 4, 1, b => b.Burst); Check("jx81", 8, 1, b => b.Burst);
            Check("jx85", 2, 1, b => b.HpMaxP); Check("jx85", 5, 1, b => b.HpMaxP);
            Check("jx86", 1, 1, b => b.AtkP); Check("jx86", 4, 1, b => b.AtkP); Check("jx86", 5, 1, b => b.AtkP);
            Check("jx87", 6, 1, b => b.AtkP);
        }

        [Test]
        public void GiuBanManhHon()
        {
            var g = Hero(60); Learned(g); var p = g.Player; Assert.IsNull(g.NgaMiBuff());
            var mine = p.Buffs.Find(x => x.Id == "jx86"); double atk = mine.AtkP.Value;
            // Bản yếu hơn cùng chiêu từ người khác (bot Nga Mi kiếm): giữ bản Nga Mi
            var weak = mine.Clone(); weak.Src = 99; weak.AtkP = atk / 2; weak.T = 300; Give(g, p, weak);
            Assert.AreSame(mine, p.Buffs.Find(x => x.Id == "jx86"));
            // Bản mạnh hơn thì thay
            var strong = mine.Clone(); strong.Src = 99; strong.AtkP = atk * 2; strong.T = 10; Give(g, p, strong);
            Assert.AreSame(strong, p.Buffs.Find(x => x.Id == "jx86"));
            // Auto thấy bản người khác mạnh hơn thì không bấm vì chiêu đó; bản yếu hơn thì bấm
            Assert.IsFalse(g.NmNeedBuff(), "mọi buff khác còn lâu, jx86 của người khác mạnh hơn");
            var weak2 = mine.Clone(); weak2.Src = 98; weak2.AtkP = atk / 3; p.Buffs.RemoveAll(x => x.Id == "jx86"); p.Buffs.Add(weak2);
            Assert.IsTrue(g.NmNeedBuff(), "bản người khác yếu hơn bản Nga Mi");
            Assert.IsNull(g.NgaMiBuff(true)); Assert.AreEqual(NgaMi.SRC, p.Buffs.Find(x => x.Id == "jx86").Src);
            // Cùng người tung: như cũ, bản mới đè
            var self = p.Buffs.Find(x => x.Id == "jx86").Clone(); self.AtkP = 0.001; Give(g, p, self); Assert.AreSame(self, p.Buffs.Find(x => x.Id == "jx86"));
            // Sắp hết thì auto bấm lại
            Assert.IsNull(g.NgaMiBuff()); Assert.IsFalse(g.NmNeedBuff());
            p.Buffs.Find(x => x.Id == "jx85").T = 2; Assert.IsTrue(g.NmNeedBuff());
        }

        [Test]
        public void LoiDaiGoBuffKhongBamDuoc()
        {
            var g = Hero(60); Learned(g); var c = g.C; c.Side = Points.SIDE_TONG; c.Fame = 20000;
            Assert.IsNull(g.NgaMiBuff()); Assert.IsTrue(g.Player.Buffs.Exists(b => b.Src == NgaMi.SRC));
            Assert.IsNull(g.DuelWhy(), g.DuelWhy()); Assert.IsTrue(g.StartDuel(0));
            Assert.IsFalse(g.Player.Buffs.Exists(b => b.Src == NgaMi.SRC), "lên đài thì gỡ buff Nga Mi");
            StringAssert.Contains("lôi đài", g.NmBuffWhy()); Assert.IsNotNull(g.NgaMiBuff()); Assert.IsFalse(g.NmNeedBuff());
        }

        [Test]
        public void AutoChiTuBamNut()
        {
            var g = Hero(60); var nm = Learned(g); var bot = new LacKiem.Bot.Bot(g);
            double pts = nm.AttrPts; var eq = nm.Equip.Keys().ToList();
            bot.Start();
            for (int i = 0; i < 60; i++) { g.Tick(DT); bot.Tick(DT); g.Events.Clear(); if (!g.Dead) g.Player.Hp = g.Player.St.HpMax; }
            // Độ Nguyên Quyết mất khi di chuyển, ra đòn (MoveDel, AtkDel) nên không xét; các buff khác auto giữ đủ, không cần bấm thêm
            foreach (var id in NgaMi.BUFFS) if (id != "jx79") Assert.IsTrue(g.Player.Buffs.Exists(b => b.Id == id && b.Src == NgaMi.SRC), id);
            Assert.IsFalse(g.NmNeedBuff());
            Assert.AreEqual(pts, nm.AttrPts, "auto không cộng tiềm năng cho Nga Mi"); CollectionAssert.AreEquivalent(eq, nm.Equip.Keys().ToList(), "auto không đổi đồ Nga Mi");
            bot.Stop();
        }

        [Test]
        public void DoRoiMotPhanTheoNgaMi()
        {
            var g = Hero(40); int nmItems = 0, all = 0;
            var drop = typeof(Game).GetMethod("NmDropItem", BindingFlags.NonPublic | BindingFlags.Instance);
            var roll = typeof(Game).GetMethod("NmDropRoll", BindingFlags.NonPublic | BindingFlags.Instance);
            for (int i = 0; i < 2000; i++) { all++; if ((bool)roll.Invoke(g, null)) nmItems++; }
            Assert.That(nmItems / (double)all, Is.InRange(NgaMi.DROP_SHARE - 0.04, NgaMi.DROP_SHARE + 0.04), "khoảng 1/5 món gieo theo Nga Mi");
            var it = (Item)drop.Invoke(g, new object[] { 1e6, 40.0, 2.0 });
            Assert.AreEqual(40, it.Lvl, 1, "cấp theo cấp quái"); Assert.AreEqual(2, it.Q);
            if (it.Slot == "weapon") Assert.AreEqual("sword", it.WeaponType);
            var nm = g.NmChar; nm.Lvl = 40; if (Jx2Items.Loaded && it.Slot != "weapon") Assert.IsNull(Chars.EquipWhy(nm, it), "Nga Mi cấp 40 mặc được");
            // Chưa có Nga Mi thì không gieo (không gọi RNG)
            var h = Hero(40, false); for (int i = 0; i < 50; i++) Assert.IsFalse((bool)roll.Invoke(h, null));
        }

        [Test]
        public void CuaHangSuMonNgaMiPhatGiaOSuGia()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            const string ENVOY = "jx100_23";
            Assert.IsNull(Hero(60, false).NmShopOf(ENVOY), "chưa có Nga Mi thì không bày");
            var g = Hero(60); var c = g.C;
            Assert.IsNull(g.NmShopOf(World.NPCS.First(x => !SectTasks.IsEnvoy(x)).Id), "chỉ Sứ giả môn phái bán");
            Assert.AreEqual("sect:duonggia", g.ShopOf(ENVOY)?.Id, "cửa hàng sư môn của phái mình vẫn như cũ");
            var s = g.NmShopOf(ENVOY); Assert.IsNotNull(s); StringAssert.StartsWith("sect:", s.Id);
            var tpls = s.Wares.Select(w => Jx2Items.Get(w.T)).ToList();
            Assert.IsTrue(tpls.All(t => t != null && t.Line == "sm" && t.Branch == NgaMi.BRANCH && t.Sex != 1), "chỉ đồ nữ nhánh Phật gia");
            for (double tier = 1; tier <= 5; tier++) Assert.IsTrue(tpls.Exists(t => t.LTier == tier && t.Slot == "weapon"), "kiếm bộ " + tier);
            // Mua ở Sứ giả bằng tiền, điểm sư môn của nhân vật chính (không trừ điểm); món vào Túi đồ, Nga Mi mặc được, nhân vật chính thì không
            var kiem = s.Wares.First(w => Jx2Items.Get(w.T).Slot == "weapon" && Jx2Items.Get(w.T).LTier == 2);
            StringAssert.Contains("gần", g.NmBuyWhy(ENVOY, kiem.T) ?? "mua được", "phải đứng gần Sứ giả");
            var n = World.Npc(ENVOY); g.Enter(n.Map, new Pt(n.X, n.Y)); g.Player.X = n.X; g.Player.Y = n.Y + 1; g.Events.Clear();
            Assert.AreEqual(ENVOY, g.NmEnvoy(), "Sứ giả gần nhất ở map đang đứng");
            c.Sumon.Pts = 0; StringAssert.Contains("điểm sư môn", g.NmBuyWhy(ENVOY, kiem.T) ?? "mua được");
            c.Sumon.Pts = kiem.Sumon; c.Money = kiem.Price; int bag0 = c.Bag.Count;
            var it = g.NmBuy(ENVOY, kiem.T); Assert.IsNotNull(it, g.NmBuyWhy(ENVOY, kiem.T));
            Assert.AreEqual(0, c.Money, 1e-6); Assert.AreEqual(kiem.Sumon, c.Sumon.Pts, 1e-9); Assert.AreEqual(bag0 + 1, c.Bag.Count); Assert.Contains(it, c.Bag);
            Assert.AreEqual("sword", it.WeaponType); Assert.IsNotNull(Chars.EquipWhy(c, it), "nhân vật chính Dương Gia không mặc được");
            g.NmChar.Lvl = 50; Assert.IsNull(g.NmEquip(it)); Assert.AreSame(it, g.NmChar.Equip["weapon"]);
            // Bộ 4 đổi bằng Ma Tinh cộng vàng như cửa hàng sư môn của phái mình
            var b4 = s.Wares.First(w => Jx2Items.Get(w.T).LTier == 4 && Jx2Items.Get(w.T).Slot == "armor");
            c.Money = 1e12; StringAssert.Contains("Ma Tinh", g.NmBuyWhy(ENVOY, b4.T) ?? "mua được");
            // Nhân vật chính đã là Nga Mi Phật gia: cửa hàng sư môn của mình đã đủ, không bày thêm
            c.Sect = NgaMi.SECT; c.Branch = NgaMi.BRANCH; Assert.IsNull(g.NmShopOf(ENVOY)); Assert.IsNotNull(g.NmBuyWhy(ENVOY, kiem.T));
        }
    }
}
