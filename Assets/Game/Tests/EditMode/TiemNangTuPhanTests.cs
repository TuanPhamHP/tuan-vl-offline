// Bốn tiềm năng tự phân mới ngoài năm tiềm năng JX2 (docs/thiet-ke/tiem-nang.md mục 9, danh sách chủ dự án chốt 29/12/2026): Khí Hải hồi phục,
// Ý Chí chống hiệu ứng, Linh Thức tăng hiệu ứng, Thân Ảnh né và kháng né; tác dụng có hiệu lực trong combat, trần tự phân và trần tổng áp cho
// cả bốn, auto và người chơi ảo chia điểm vào chúng
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class TiemNangTuPhanTests
    {
        bool jx2Was;
        [SetUp] public void Jx2() { jx2Was = World.JX2_ONLY; World.JX2_ONLY = true; }
        [TearDown] public void Restore() => World.JX2_ONLY = jx2Was;

        const BindingFlags NP = BindingFlags.NonPublic | BindingFlags.Instance, NS = BindingFlags.NonPublic | BindingFlags.Static;
        static double K(double pts) => pts / (pts + Attrs.ATTR_K);
        static Game NewGame(double lvl = 99)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot());
            var g = new Game(c, 1); Assert.IsTrue(g.TestBoost("vodang")); c.Lvl = lvl; g.Refresh(); g.Events.Clear(); return g;
        }
        /// <summary>Tân Thủ cấp lvl không mặc gì: chỉ số chỉ đến từ tiềm năng, để so đúng hệ số đường cong</summary>
        static Game Clean(double lvl = 99)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = lvl;
            var g = new Game(c, 1); foreach (var k in c.Equip.Keys()) c.Equip.Delete(k); g.Refresh(); g.Events.Clear(); return g;
        }
        /// <summary>Vào một bãi ngoài có quái thường, trả con quái gần nhất (máu thật to để không chết)</summary>
        static Actor Mob(Game g)
        {
            foreach (var kv in World.MAP)
            {
                if (kv.Value?.Kind != "ngoai") continue;
                g.Enter(kv.Key); var m = g.Mobs.Find(x => x.Hp > 0 && x.Def?.Boss != true && x.St != null);
                if (m == null) continue;
                m.St.HpMax = m.Hp = 1e12; g.Events.Clear(); return m;
            }
            Assert.Fail("không có bãi quái"); return null;
        }
        static void Hit(Game g, Actor src, Actor dst) => typeof(Game).GetMethod("Hit", NP).Invoke(g, new object[] { src, dst, 0.01, null });
        static void PutDebuff(Game g, Actor src, Actor dst, SkillDef sd) => typeof(Game).GetMethod("PutDebuff", NP).Invoke(g, new object[] { src, dst, sd, sd.Debuff, sd.Id, 1.0 });
        static int Misses(Game g, Actor src, Actor dst, int n)
        {
            int k = 0;
            for (int i = 0; i < n; i++) { g.Events.Clear(); Hit(g, src, dst); k += g.Events.Count(e => e is MissEvent); dst.Hp = Math.Max(dst.Hp, 1e9); }
            g.Events.Clear(); return k;
        }
        static SkillDef Slow() => new SkillDef { Id = "thu_cham", Name = "Thử chậm", Color = "#ffffff", Debuff = new Buff { Dur = 10, Slow = 0.3, Good = false } };
        static SkillDef Stun() => new SkillDef { Id = "thu_choang", Name = "Thử choáng", Color = "#ffffff", Debuff = new Buff { Dur = 1, Stun = true, Good = false } };

        [Test]
        public void ChinTiemNangTuPhan()
        {
            // Năm tiềm năng JX2 và bốn tiềm năng mới nhận điểm tự phân; May Mắn thì không
            CollectionAssert.AreEquivalent(new[] { "coluc", "noinang", "thechat", "phanxa", "cambien", "khihai", "ychi", "linhthuc", "thananh" }, Attrs.ATTR_IDS.Where(Attrs.Allocatable));
            var g = Clean(20); var c = g.C; c.AttrPts = 100;
            g.AddAttr("mayman", 5); Assert.AreEqual(100, c.AttrPts, "May Mắn không nhận điểm tự phân");
            foreach (var k in Attrs.COMBAT4) { g.AddAttr(k, 5); Assert.AreEqual(5, c.Attr[k], k); }
            Assert.AreEqual(80, c.AttrPts);
            // Không có điểm gốc: chỗ còn phân được bằng trần tự phân; trùng sinh 10 thì 900
            Assert.AreEqual(Attrs.AllocCap(0) - 5, g.AllocRoom("thananh"));
            c.Rebirth = 10; c.AttrPts = 2000; g.AddAttr("linhthuc", 1000); Assert.AreEqual(900, c.Attr["linhthuc"]);
            // Trần tổng (Kinh mạch + trùng sinh) áp cho tiềm năng mới
            c.Attr["thananh"] = 5000; Assert.AreEqual(1249, Chars.CalcStats(c).Pts[Array.IndexOf(Attrs.ATTR_IDS, "thananh")], 1e-9);
            // Save cũ thiếu khóa tiềm năng mới đọc ra 0 (c.Attr là bảng)
            c.Attr.Delete("thananh"); Assert.AreEqual(0, c.Attr["thananh"]); Assert.DoesNotThrow(() => Chars.CalcStats(c));
        }

        [Test]
        public void KhiHaiHoiPhuc()
        {
            var g = Clean(); var c = g.C; var s0 = Chars.CalcStats(c);
            c.Attr["khihai"] = 650; var s1 = Chars.CalcStats(c);
            // Chủ dự án đổi 29/12/2026: tăng hồi phục NỘI LỰC nhận được, trần 0,8 (350 điểm 9,49%, 650 điểm 16%, 1.500 điểm 29,27%)
            Assert.AreEqual(0.8 * K(650), s1.MpHealIn, 1e-9); Assert.AreEqual(0.16, s1.MpHealIn, 1e-9);
            Assert.AreEqual(0, s1.HealIn, 1e-12, "Khí Hải thôi cho hồi phục sinh lực nhận được");
            Assert.AreEqual(0, s1.Cdr, 1e-12, "chủ dự án bỏ hẳn giảm hồi chiêu khỏi Khí Hải");
            Assert.AreEqual(s0.MpMax + 650 * 6, s1.MpMax, 1); Assert.AreEqual(s0.MpRegen + 650 * 0.05, s1.MpRegen, 1e-6);
            Assert.AreEqual(s0.HpRegen, s1.HpRegen, 1e-9, "không thêm hồi sinh lực");
            c.Attr["khihai"] = 350; Assert.AreEqual(0.0949, Chars.CalcStats(c).MpHealIn, 5e-5);
            c.Mats[KinhMach.K_REALM] = 3; c.Attr["khihai"] = 1500; Assert.AreEqual(0.2927, Chars.CalcStats(c).MpHealIn, 5e-5);
            c.Mats.Delete(KinhMach.K_REALM); c.Attr["khihai"] = 650;
            // Trong trận: hồi sinh lực giữ nguyên số
            g.Refresh(); var p = g.Player; p.Hp = 1;
            typeof(Game).GetMethod("HealPlayer", NP).Invoke(g, new object[] { 1000.0 });
            Assert.AreEqual(1 + Math.Min(1000.0, p.St.HpMax - 1), p.Hp, 1e-6);
        }

        [Test]
        public void KhiHaiHoiNoiLucTuNguonNgoai()
        {
            var tick = typeof(Game).GetMethod("TickBuffs", NP); var gain = typeof(Game).GetMethod("GainMp", NS);
            // Cùng một bình nội lực hồi dần: có Khí Hải thì hồi nhiều hơn đúng 1 + MpHealIn
            (double Got, double Want, double K) Sip(double kh)
            {
                var g = Clean(); var c = g.C; c.Attr["khihai"] = kh; g.Refresh(); var p = g.Player; p.Mp = 0;
                Chars.PotRowOf(c, "mp")[0] = 1; Assert.IsTrue(g.UsePot("mp", 0));
                for (int i = 0; i < 100000 && p.Buffs.Any(b => b.Id == "thuoc-mp"); i++) tick.Invoke(g, new object[] { p, 0.05 });
                var tot = Economy.PotTotal(Economy.POTS["mp"][0], g.PotPk, p.St.HpMax, p.St.MpMax, g.PotMpK).Mp;
                Assert.Less(tot * (1 + p.St.MpHealIn), p.St.MpMax, "bình không chạm nội lực tối đa");
                return (p.Mp, tot, p.St.MpHealIn);
            }
            var a = Sip(0); var b = Sip(650);
            Assert.AreEqual(0, a.K, 1e-12); Assert.AreEqual(a.Want, a.Got, 1e-6);
            Assert.AreEqual(0.16, b.K, 1e-9); Assert.AreEqual(a.Want, b.Want, 1e-9); Assert.AreEqual(b.Want * 1.16, b.Got, 1e-6);

            var g2 = Clean(); var c2 = g2.C; c2.Attr["khihai"] = 650; g2.Refresh(); var pl = g2.Player; pl.Buffs.Clear(); var tp = typeof(Game).GetMethod("TickPlayer", NP);
            // Hồi tự nhiên mỗi giây không nhân (Khí Hải đã cộng thẳng vào MpRegen); CombatT nhỏ để không có hồi khi nghỉ
            g2.CombatT = 0; pl.Mp = 0; tp.Invoke(g2, new object[] { 0.05 });
            Assert.AreEqual(pl.St.MpRegen * 0.05, pl.Mp, 1e-9, "hồi tự nhiên không đổi");
            // Bùa hồi nội lực mỗi giây của chiêu (Độ Nguyên Quyết) thì nhân
            pl.Buffs.Add(new Buff { Id = "thu_dnq", Name = "Thử hồi khí", T = 10, Dur = 10, Good = true, MpRegenP = 0.01 });
            g2.CombatT = 0; pl.Mp = 0; tp.Invoke(g2, new object[] { 0.05 });
            Assert.AreEqual((pl.St.MpRegen + pl.St.MpMax * 0.01 * 1.16) * 0.05, pl.Mp, 1e-9);
            // Hút nội lực, hạ địch hồi nội lực, đan, rương phó bản đi qua GainMp: người có Khí Hải nhận thêm, quái giữ nguyên số
            pl.Mp = 0; gain.Invoke(null, new object[] { pl, 100.0 }); Assert.AreEqual(116, pl.Mp, 1e-9);
            var m = Mob(g2); m.St.MpMax = 1000; m.Mp = 0; gain.Invoke(null, new object[] { m, 100.0 }); Assert.AreEqual(100, m.Mp, 1e-9);
            pl.Mp = pl.St.MpMax - 10; gain.Invoke(null, new object[] { pl, 100.0 }); Assert.AreEqual(pl.St.MpMax, pl.Mp, 1e-9, "kẹp ở nội lực tối đa");
        }

        [Test]
        public void HieuQuaThuongDuocKeoDaiThoiGianThuoc()
        {
            // Dòng đồ "Hiệu quả thương dược" là kéo dài thời gian thuốc (chủ dự án chốt 29/12/2026), cả khóa mới potDur lẫn khóa cũ healIn của món đã lưu;
            // không còn tăng hồi phục sinh lực nhận được
            var g = Clean(); var c = g.C;
            c.Equip["ring"] = new Item { Id = 90001, Slot = "ring", Lvl = 1, Q = 0, Dur = 100, DurMax = 100, Affix = new List<Affix> { new Affix { K = "potDur", V = 0.1 }, new Affix { K = "healIn", V = 0.05 } } };
            g.Refresh(); var p = g.Player;
            Assert.AreEqual(0.15, p.St.PotDur, 1e-9); Assert.AreEqual(0, p.St.HealIn, 1e-12); Assert.AreEqual(0, p.St.MpHealIn, 1e-12);
            var d = Economy.Pot("hp", 0); Assert.IsNotNull(d); Assert.IsFalse(d.Full);
            var r = Economy.PotRates(d, false, p.St.HpMax, p.St.MpMax, 1);
            double dur = (double)typeof(Game).GetMethod("DrinkOn", NP).Invoke(g, new object[] { p, d, "hp", false, 1.0 });
            Assert.AreEqual(r.Dur * 1.15, dur, 1e-9);
            var b = p.Buffs.Find(x => x.Id == "thuoc-hp"); Assert.IsNotNull(b);
            Assert.AreEqual(r.Dur * 1.15, b.T.Value, 1e-9); Assert.AreEqual(r.HpS, b.HotHp.Value, 1e-9, "hồi mỗi giây giữ nguyên");
            // Trần gấp đôi thời gian
            c.Equip["ring"].Affix[0].V = 5; g.Refresh(); Assert.AreEqual(Economy.POT_DUR_MAX, p.St.PotDur, 1e-9);
        }

        [Test]
        public void YChiChongHieuUng()
        {
            var g = Clean(); var c = g.C; var m = Mob(g); var p = g.Player;
            c.Attr["ychi"] = 650; g.Refresh(); var s = p.St;
            Assert.AreEqual(0.7 * K(650), s.CcRes, 1e-9); Assert.AreEqual(0.5 * K(650), s.CcDur, 1e-9); Assert.AreEqual(0.5 * K(650), s.DotRed, 1e-9);
            Assert.AreEqual(Attrs.BaseRes(c.Lvl) + 0.3 * K(650), s.Res["kim"], 1e-9);
            Assert.AreEqual(0, s.HealIn, 1e-9, "Ý Chí thôi cho hồi phục nhận được"); Assert.AreEqual(0, s.MpHealIn, 1e-9);
            // Hiệu ứng xấu quái gắn lên người chơi ngắn đi theo Ý Chí
            PutDebuff(g, m, p, Slow()); var b = p.Buffs.Find(x => x.Id == "thu_cham"); Assert.IsNotNull(b);
            Assert.AreEqual(10 * (1 - s.CcDur), b.T.Value, 1e-9); Assert.AreEqual(b.T.Value, b.Dur, 1e-9);
            // Kháng khống chế: choáng của quái bị kháng một phần
            int resisted = 0;
            for (int i = 0; i < 300; i++) { p.Buffs.Clear(); g.Events.Clear(); PutDebuff(g, m, p, Stun()); if (g.Events.Any(e => e is ResistEvent)) resisted++; }
            Assert.Greater(resisted, 0);
            // Giảm độc áp cho cả người chơi ảo, đồng đội (người có chỉ số), như người chơi
            var dmg = typeof(Game).GetMethod("ApplyDamage", NP);
            double hp0 = p.Hp = 1e6; dmg.Invoke(g, new object[] { p, 1000.0, false, m.Id, true }); Assert.AreEqual(1000 * (1 - s.DotRed), hp0 - p.Hp, 1e-6);
        }

        [Test]
        public void LinhThucTangHieuUng()
        {
            var g = Clean(); var c = g.C; var m = Mob(g); var p = g.Player;
            c.Attr["linhthuc"] = 650; g.Refresh(); var s = p.St;
            Assert.AreEqual(0.7 * K(650), s.EffHit, 1e-9); Assert.AreEqual(0.5 * K(650), s.EffDur, 1e-9); Assert.AreEqual(0.3 * K(650), s.ResPen, 1e-9);
            Assert.AreEqual(p.St.AccR, Chars.CalcStats(c).AccR, 1e-9);
            // Tỉ lệ gây hiệu ứng của chiêu nhân 1 + EffHit
            var procP = typeof(Game).GetMethod("ProcP", NS);
            Assert.AreEqual(0.3 * (1 + s.EffHit), (double)procP.Invoke(null, new object[] { p, 0.3 }), 1e-12);
            Assert.AreEqual(0.3, (double)procP.Invoke(null, new object[] { m, 0.3 }), 1e-12, "quái không có Linh Thức giữ nguyên số");
            // Kéo dài hiệu ứng xấu gây ra; người chịu có cùng mức rút ngắn của Ý Chí thì giữ nguyên
            PutDebuff(g, p, m, Slow()); var b = m.Buffs.Find(x => x.Id == "thu_cham"); Assert.IsNotNull(b);
            Assert.AreEqual(10 * (1 + s.EffDur), b.T.Value, 1e-9);
            var durK = typeof(Game).GetMethod("DebuffDurK", NS);
            m.St.CcDur = s.EffDur; Assert.AreEqual(1, (double)durK.Invoke(null, new object[] { p, m }), 1e-12); m.St.CcDur = 0;
            // Khắc thẳng kháng khống chế: kháng của quái thấp hơn tỉ lệ gây hiệu ứng thì choáng không bị kháng; không có Linh Thức thì bị kháng một phần
            m.St.CcRes = s.EffHit * 0.9; int resisted = 0;
            for (int i = 0; i < 300; i++) { m.Buffs.Clear(); g.Events.Clear(); PutDebuff(g, p, m, Stun()); if (g.Events.Any(e => e is ResistEvent)) resisted++; }
            Assert.AreEqual(0, resisted, "Linh Thức trừ hết kháng khống chế");
            c.Attr["linhthuc"] = 0; g.Refresh(); resisted = 0;
            for (int i = 0; i < 300; i++) { m.Buffs.Clear(); g.Events.Clear(); PutDebuff(g, p, m, Stun()); if (g.Events.Any(e => e is ResistEvent)) resisted++; }
            Assert.Greater(resisted, 0, "không có Linh Thức thì quái kháng được một phần");
            // Xuyên kháng ngũ hành: cùng một đòn, quái có kháng hệ nhận sát thương nhiều hơn khi người đánh có Linh Thức
            m.St.CcRes = 0; m.Buffs.Clear();
            foreach (var e in Attrs.ELEMS) m.St.Res[e] = 0.3;
            double Dmg() { double h0 = m.Hp = 1e12; typeof(Game).GetMethod("Hit", NP).Invoke(g, new object[] { p, m, 3.0, null }); g.Events.Clear(); return h0 - m.Hp; }
            c.Attr["coluc"] = 999; g.Refresh(); double sum0 = 0, sum1 = 0; for (int i = 0; i < 200; i++) sum0 += Dmg();
            c.Attr["linhthuc"] = 650; g.Refresh(); for (int i = 0; i < 200; i++) sum1 += Dmg();
            Assert.Greater(sum1, sum0 * 1.03, "xuyên 6% kháng hệ thì sát thương tăng");
        }

        [Test]
        public void ThanAnhNeVaKhangNe()
        {
            var g = Clean(); var c = g.C; var m = Mob(g); var p = g.Player; var s0 = Chars.CalcStats(c);
            c.Attr["thananh"] = 650; g.Refresh(); var s1 = p.St;
            // Mỗi điểm nửa lượng né của một điểm Thân Pháp, nửa lượng chính xác của một điểm Linh Hoạt
            Assert.AreEqual(s0.DodgeR + 650 * Jx2Combat.DODGE_PT * Attrs.THAN_ANH_K, s1.DodgeR, 1e-6);
            Assert.AreEqual(s0.AccR + 650 * Jx2Combat.ACC_PT * Attrs.THAN_ANH_K, s1.AccR, 1e-6);
            Assert.AreEqual(0.5 * K(650), s1.CritDRes, 1e-9);
            // Né tránh: quái đánh trượt nhiều hơn (cho quái chính xác gấp bốn né của người chơi để tỉ lệ trúng không chạm sàn 66%, Jx2Combat.HIT_MIN)
            m.St.AccR = 4 * s0.DodgeR; int with = Misses(g, m, p, 3000); c.Attr["thananh"] = 0; g.Refresh(); int without = Misses(g, m, p, 3000);
            Assert.Greater(with, without, "Thân Ảnh cộng né tránh trước đòn quái");
            // Giảm sát thương chí mạng phải nhận: đòn bạo kích của quái nhẹ hơn
            c.Mats[KinhMach.K_REALM] = 3; c.Attr["thananh"] = 1500; g.Refresh();
            Assert.Greater(p.St.CritDRes, 0.18); Assert.AreEqual(0.5 * K(1500) , p.St.CritDRes, 1e-9);
        }

        [Test]
        public void AutoChiaDiemVaoTiemNangMoi()
        {
            // Trọng số theo vai nhánh: Võ Tông (nội công, cận chiến) ưu tiên Khí Hải, Ý Chí
            var vt = Skills.CombatRatio("thieulam", "votong");
            Assert.AreEqual(2 * Skills.COMBAT_W, vt["khihai"], 1e-12); Assert.AreEqual(2 * Skills.COMBAT_W, vt["ychi"], 1e-12);
            foreach (var b in Skills.BRANCHES) foreach (var kv in Skills.CombatRatio(b.Sect, b.Id)) Assert.That(kv.Value, Is.EqualTo(Skills.COMBAT_W).Or.EqualTo(2 * Skills.COMBAT_W), b.Id + " " + kv.Key);
            Assert.IsTrue(Skills.BRANCHES.Any(b => Skills.CombatRatio(b.Sect, b.Id)["linhthuc"] > Skills.COMBAT_W), "có nhánh khống chế ưu tiên Linh Thức");
            Assert.IsTrue(Skills.BRANCHES.Any(b => Skills.CombatRatio(b.Sect, b.Id)["thananh"] > Skills.COMBAT_W), "có nhánh đánh xa ưu tiên Thân Ảnh");
            // Tiềm năng chính chưa tới 350 thì không chia vào tiềm năng mới (đầu game như cũ)
            var early = Skills.AttrSplit(null, "vodang", "daogia", 300, 0, 1);
            Assert.IsTrue(Attrs.COMBAT4.All(k => early[k] == 0));
            // Tiềm năng chính đã chạm trần mềm: phần sau chia cả vào bốn tiềm năng mới, tổng đủ, không vượt trần
            var have = new JsMap<double> { ["noinang"] = 349, ["cambien"] = 233, ["thechat"] = 116 };
            var late = Skills.AttrSplit(have, "vodang", "daogia", 300, 0, 1);
            Assert.AreEqual(300, Attrs.ATTR_IDS.Sum(k => late[k]), 1e-9);
            Assert.IsTrue(Attrs.COMBAT4.All(k => late[k] > 0), "bốn tiềm năng mới đều có điểm");
            Assert.Greater(late["khihai"], late["ychi"], "Đạo Gia nội công ưu tiên Khí Hải");
            // Auto của người chơi cấp 99 trùng sinh 5 (Bot.Grow dùng AttrSplit): có điểm ở tiềm năng mới, tiềm năng chính vẫn nhiều nhất
            var g = NewGame(); var c = g.C; c.Rebirth = 5; c.Attr = Chars.EmptyAttr(); c.AttrPts = g.PotTotal();
            foreach (var kv in Skills.AttrSplit(c.Attr, c.Sect, c.Branch, c.AttrPts, c.Rebirth, 1)) g.AddAttr(kv.Key, kv.Value);
            Assert.AreEqual(0, c.AttrPts, 1e-9); Assert.IsTrue(Attrs.COMBAT4.All(k => c.Attr[k] > 0));
            Assert.IsTrue(Attrs.ATTR_IDS.All(k => c.Attr[Skills.MainOf(c.Sect, c.Branch)] >= c.Attr[k]), "tiềm năng chính vẫn nhiều nhất");
            // Người chơi ảo (Chars.BuildFighter): cấp 99 trùng sinh 5 cũng có điểm ở tiềm năng mới, tổng điểm đủ, không vượt trần
            var f = Chars.BuildFighter(new FighterSpec { Name = "Ảo", Gender = "nam", Sect = "vodang", Branch = "daogia", Lvl = 99, Rebirth = 5, Tier = 2, Seed = 3 });
            // Tổng gồm điểm Thái Dịch của hạng (FighterTier.TdN lần, mỗi lần ThaiDich.PTS, chủ dự án chốt 31/12/2026 lắp các hệ còn thiếu cho bot)
            Assert.IsTrue(Attrs.COMBAT4.All(k => f.Attr[k] > 0)); Assert.AreEqual(Chars.TotalPotential(99, 5) + Attrs.RebirthPts(5) + FighterBuild.TIERS[2].TdN * ThaiDich.PTS, Attrs.ATTR_IDS.Sum(k => f.Attr[k]), 1e-9);
            Assert.IsTrue(Attrs.ATTR_IDS.All(k => f.Attr[k] <= Attrs.AllocCap(5)));
        }
    }
}
