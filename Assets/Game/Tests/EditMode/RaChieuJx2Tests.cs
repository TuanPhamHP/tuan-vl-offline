// Thời gian ra chiêu theo số đo trong GameServer JX2 (~/personal/jx2-skill-timeline, phiên source offline dựng; chủ dự án chốt
// 23/12/2026): động tác dài đúng số khung đo được theo cấp, mốc nhát chia theo BurstSpeed như động tác, nhát rơi sau động tác vẫn nổ
// khi người đã tự do (Game.Tails), lên tầng theo xác suất JX2 cộng May Mắn, nội lực đúng bảng JX2
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class RaChieuJx2Tests
    {
        const double DT = 0.05, FPS = 18;
        static Game Test(string sect, string branch)
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.StartTest(sect, branch); g.Events.Clear(); return g;
        }

        [Test]
        public void ThoiGianRaChieuDungSoDo()
        {
            // (chiêu, cấp, số khung đo trong server)
            foreach (var (id, lv, fr) in new[] { ("jx54", 1, 11), ("jx52", 1, 15), ("jx35", 1, 8), ("jx35", 10, 13), ("jx722", 1, 36), ("jx722", 7, 45), ("jx31", 1, 28) })
                Assert.AreEqual(fr / FPS, Skills.At(Skills.SKILL[id], lv).Cast, 0.01, $"{id} cấp {lv}");
            // Nhát của Sư Tử Hống nằm trong động tác (mốc sinh đạn chia BurstSpeed 600 như động tác)
            Assert.LessOrEqual(Skills.SKILL["jx54"].Impact ?? 0.45, 1);
            // Nội lực đúng bảng JX2, không nén
            Assert.AreEqual(110, Skills.At(Skills.SKILL["jx54"], 1).Mp, 0.5); Assert.AreEqual(150, Skills.At(Skills.SKILL["jx54"], 5).Mp, 0.5);
        }

        [Test]
        public void NhatSauDongTacVanNoKhiNguoiDaTuDo()
        {
            var sd = Skills.SKILL["jx1892"]; var last = sd.Beats[sd.Beats.Length - 1];
            Assert.Greater(last.At, 1, "Bạo Lôi Kiếm Canh: nhát cuối rơi sau động tác");
            var g = Test("conlon", "jx32"); var p = g.Player; var t = g.Mobs.Find(m => m.Def.Id == "honhan");
            g.Mobs.RemoveAll(m => m != t); t.X = p.X + 1; t.Y = p.Y; t.Path.Clear();
            // Luật trúng trượt mới (chủ dự án chốt 29/12/2026): người chơi cũng trượt theo né; thử cơ chế chiêu nên đặt né của hình nhân bằng 0
            t.St.DodgeR = 0;
            Assert.AreEqual("ok", g.Cast("jx1892", t));
            int hits = 0; bool freeBeforeLast = false; double dur = p.CastDur;
            for (int i = 0; i < 80; i++)
            {
                g.Tick(DT);
                foreach (var e in g.Events) if (e is DmgEvent dm && dm.Id == t.Id) { hits++; if (hits == sd.Beats.Length && p.State != "cast") freeBeforeLast = true; }
                g.Events.Clear(); t.Hp = t.St.HpMax;
            }
            Assert.AreEqual(sd.Beats.Length, hits, "đủ mọi nhát, kể cả nhát sau động tác");
            Assert.IsTrue(freeBeforeLast, "nhát cuối nổ khi người đã xong động tác");
        }
    }
}
