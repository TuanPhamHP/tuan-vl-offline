// Thành phần chỉ số của tab Chỉ số (Chars.Breakdown, CalcStats kèm sổ nguồn): các dòng cộng lại đúng bằng chỉ số, đủ dòng cho mọi chỉ số
// tab hiện, và tính kèm sổ không làm đổi chỉ số.
using System;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class StatBreakTests
    {
        static readonly string[] IDS = { "patk", "matk", "pdef", "mdef", "hp", "mp", "crit", "critD", "dodge", "acc", "haste", "burst", "speed", "cdr", "ccRes", "res",
            "potDur", "mpHealIn", "dotRed", "ccDur", "effHit", "effDur", "resPen", "critDRes", "tier", "drop", "leech", "mpRegen" };

        /// <summary>Nhân vật Võ Đang cấp 60 mặc đồ thử (mỗi món của TestKit mặc lần lượt, món sau thay món trước cùng ô)</summary>
        static Game Hero()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 60; c.Sect = "vodang"; c.Branch = "daogia";
            c.Skills = new JsMap<double> { [Skills.Basic("vodang", "daogia").Id] = 1 };
            var g = new Game(c, 7); g.TestKit();
            foreach (var it in c.Bag.ToList()) g.Equip(it);
            // Vài dòng trên vũ khí để có đủ loại dòng: điểm cộng, phần trăm nhân, phần trăm cộng thẳng, đường cong
            var w = c.Equip["weapon"];
            foreach (var (k, v) in new[] { ("dmg", 40.0), ("atkP", 0.1), ("pdef", 30.0), ("defP", 0.1), ("hp", 500.0), ("hpP", 0.1), ("crit", 0.05), ("ccRes", 0.1), ("res", 0.05) })
                w.Affix.Add(new Affix { K = k, V = v });
            g.Refresh(); return g;
        }

        static double Sum(StatTrace tr, string id, byte unit, bool hi = false) =>
            tr.Rows[id].Where(l => l.Unit == unit).Sum(l => hi && !double.IsNaN(l.V2) ? l.V2 : l.V);
        static bool Capped(StatTrace tr, string id) => tr.Rows[id].Any(l => l.Unit == StatLine.NOTE && l.Label.StartsWith("Chạm trần"));

        [Test]
        public void DongCongLaiBangChiSo()
        {
            var g = Hero(); var c = g.C; var tr = Chars.Breakdown(c); var s = tr.Stats;
            foreach (var id in IDS) Assert.IsTrue(tr.Rows.ContainsKey(id), "thiếu dòng của " + id);
            Assert.Greater(c.Equip.Count(kv => kv.Value != null), 3, "đồ thử phải mặc được vài món");
            // Công: (vũ khí + phần cộng) × (1 + phần trăm), làm tròn xuống; khoảng lấy đầu dưới, đầu trên của dòng vũ khí
            double pm = Sum(tr, "patk", StatLine.MUL);
            Assert.AreEqual(s.PatkMin, Math.Floor(Sum(tr, "patk", StatLine.PT) * (1 + pm)), 1, "ngoại công đầu dưới");
            Assert.AreEqual(s.PatkMax, Math.Floor(Sum(tr, "patk", StatLine.PT, true) * (1 + pm)), 1, "ngoại công đầu trên");
            Assert.IsTrue(tr.Rows["patk"].Any(l => l.Label.StartsWith("Vũ khí") && !double.IsNaN(l.V2)), "có dòng khoảng sát thương vũ khí");
            Assert.IsTrue(tr.Rows["patk"].Any(l => l.Label.StartsWith("Vũ khí") && l.Label.EndsWith("(dòng)") && l.V == 40), "dòng thuộc tính của vũ khí ghi riêng");
            Assert.AreEqual(s.Pdef, Math.Floor(Sum(tr, "pdef", StatLine.PT) * (1 + Sum(tr, "pdef", StatLine.MUL))), 1, "ngoại phòng");
            Assert.AreEqual(s.Mdef, Math.Floor(Sum(tr, "mdef", StatLine.PT) * (1 + Sum(tr, "mdef", StatLine.MUL))), 1, "nội phòng");
            Assert.AreEqual(s.HpMax, Jx2Combat.RoundLife(Sum(tr, "hp", StatLine.PT) * (1 + Sum(tr, "hp", StatLine.MUL))), 100, "sinh lực");
            Assert.AreEqual(s.MpMax, Js.Round(Sum(tr, "mp", StatLine.PT) * (1 + Sum(tr, "mp", StatLine.MUL))), 1, "nội lực");
            Assert.AreEqual(s.AccR, Sum(tr, "acc", StatLine.PT) * (1 + Sum(tr, "acc", StatLine.MUL)), 1e-6, "chính xác");
            Assert.AreEqual(s.DodgeR, Sum(tr, "dodge", StatLine.PT) * (1 + Sum(tr, "dodge", StatLine.MUL)), 1e-6, "điểm né tránh");
            Assert.AreEqual(s.DodgeR, tr.Rows["dodge"].Single(l => l.Unit == StatLine.SUB).V, 1e-9, "tổng phụ điểm né tránh");
            Assert.AreEqual(s.CritD, Sum(tr, "critD", StatLine.PCT), 1e-9, "sát thương chí mạng");
            // Phần trăm cộng thẳng, đường cong: chưa chạm trần thì cộng đúng bằng chỉ số
            foreach (var (id, v) in new[] { ("crit", s.Crit), ("haste", s.Haste), ("burst", s.Burst), ("speed", s.Speed / 4.3 - 1), ("ccRes", s.CcRes), ("res", s.Res["kim"]),
                ("dotRed", s.DotRed), ("ccDur", s.CcDur), ("effHit", s.EffHit), ("resPen", s.ResPen), ("drop", s.Drop), ("leech", s.Leech) })
                if (!Capped(tr, id)) Assert.AreEqual(v, Sum(tr, id, StatLine.PCT), 1e-9, id);
        }

        [Test]
        public void SoNguonKhongDoiChiSo()
        {
            var g = Hero(); var c = g.C;
            var a = Chars.CalcStats(c); var b = Chars.Breakdown(c).Stats;
            Assert.AreEqual(a.PatkMin, b.PatkMin); Assert.AreEqual(a.MatkMax, b.MatkMax); Assert.AreEqual(a.Pdef, b.Pdef); Assert.AreEqual(a.Mdef, b.Mdef);
            Assert.AreEqual(a.HpMax, b.HpMax); Assert.AreEqual(a.Crit, b.Crit); Assert.AreEqual(a.AccR, b.AccR); Assert.AreEqual(a.Haste, b.Haste);
        }
    }
}
