// Port của test/pots.ts: dược phẩm sáu phẩm cấp. Phần uống, mua cần Game (để trong #if GAME_READY);
// phần kiểm tệp tranh chờ tranh của bản Unity.
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class PotsTests
    {
        [Test]
        public void NhanVatMoiCoMuoiBinh()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 40;
            Assert.IsTrue(Chars.PotTotal(c, "hp") == 10 && c.Pots["hp"][0] == 10, "nhân vật mới phải có 10 bình Thường");
            Assert.AreEqual(6, Chars.PotTotal(c, "mp"));
            Assert.AreEqual(0, Chars.PotTotal(c, "hp", 1), "tính từ phẩm cấp 1 trở lên");
        }

        [Test]
        public void UongVaMua()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Lvl = 40;
            var g = new Game(c, 1); var p = g.Player;
            // Mất ít máu thì uống bình nhỏ nhất đủ bù
            c.Pots["hp"] = new List<double> { 5, 0, 3, 0, 0, 0 }; p.Hp = p.St.HpMax - 100;
            Assert.IsTrue(g.UsePot("hp") && c.Pots["hp"][0] == 4, "mất 100 sinh lực phải uống bình Thường");
            // Mất nhiều thì nhảy lên bậc Hiếm, có hồi dần
            g.HpCd = 0; p.Hp = System.Math.Max(1, p.St.HpMax - 1000); double before = p.Hp;
            Assert.IsTrue(g.UsePot("hp") && c.Pots["hp"][2] == 2, "mất 1.000 sinh lực phải uống bình Hiếm");
            Assert.IsTrue(Js.Round(p.Hp - before) >= System.Math.Min(Economy.PotAmount(Economy.POTS["hp"][2], p.St.HpMax).Now, p.St.HpMax - before) - 1, "chưa hồi ngay đủ lượng");
            Assert.IsTrue(p.Buffs.Any(b => b.Id == "thuoc-hp" && b.T == Economy.POT_HOT), "bình Hiếm chưa có hồi dần");
            Assert.AreEqual(Economy.POTS["hp"][2].Cd, g.HpCd, "thời gian chờ");
            Assert.IsFalse(g.UsePot("hp"), "đang chờ mà vẫn uống được");

            // Cực phẩm giải trạng thái xấu
            g.HpCd = 0; c.Pots["hp"] = new List<double> { 0, 0, 0, 1, 0, 0 }; p.Hp = 1;
            p.Buffs.Add(new Buff { Id = "doc", Name = "Trúng độc", T = 5, Dur = 5, Good = false, Dps = 10 });
            Assert.IsTrue(g.UsePot("hp") && !p.Buffs.Any(b => !b.Good), "Cực phẩm chưa giải trạng thái xấu");

            // Chỉ định phẩm cấp không có thì không uống
            g.HpCd = 0; p.Hp = 1; Assert.IsFalse(g.UsePot("hp", 4), "uống được bình Thần phẩm không có trong túi");

            // Mua ở Dược sư, đúng giá; đứng xa thì không mua được
            var doc = World.NPCS.Find(n => n.Role == "doctor"); c.Money = 10000;
            Assert.AreEqual(0, g.BuyPot("mp", 5, 1), "đứng xa Dược sư vẫn mua được");
            p.X = doc.X + 1; p.Y = doc.Y;
            Assert.IsTrue(g.BuyPot("mp", 5, 1) == 5 && c.Money == 10000 - 5 * Economy.POTS["mp"][1].Price && c.Pots["mp"][1] == 5, "mua 5 bình Tốt");
        }

        [Test]
        public void ChonPhamCapVaLuongHoi()
        {
            // Auto chọn phẩm cấp theo sinh lực tối đa
            Assert.IsTrue(Economy.PotTierFor("hp", 400) == 0 && Economy.PotTierFor("hp", 2000) == 1 && Economy.PotTierFor("hp", 8000) == 2 && Economy.PotTierFor("hp", 8000, 700) == 3 && Economy.PotTierFor("hp", 40000, 1e9) == 5, "potTierFor chọn sai phẩm cấp");
            // Từ Hiếm trở lên hồi theo phần trăm: phái máu dày và máu mỏng cùng hồi 25%; Thường, Tốt vẫn cố định
            Assert.IsTrue(Economy.PotAmount(Economy.POTS["hp"][2], 12000).Now == 3000 && Economy.PotAmount(Economy.POTS["hp"][2], 6000).Now == 1500 && Economy.PotAmount(Economy.POTS["hp"][1], 12000).Now == 600, "lượng hồi phần trăm sai");
        }

        [Test]
        public void TenLoiDanTranh()
        {
            // Tên, lời dẫn, tranh (docs/thiet-ke/giao-dien/duoc-pham-cua-hang.md mục 4): tên 2 đến 5 chữ, lời dẫn 1 đến 2 câu tối đa 120 ký tự
            var names = new HashSet<string>();
            foreach (var k in new[] { "hp", "mp" })
            {
                Assert.AreEqual(Economy.POT_TIERS, Economy.POTS[k].Length, $"{k} số bình");
                for (int t = 0; t < Economy.POTS[k].Length; t++)
                {
                    var d = Economy.POTS[k][t];
                    int words = Regex.Split(d.Name.Trim(), @"\s+").Length, len = CodePoints(d.Desc), dots = Regex.Matches(d.Desc, "[.!?]").Count;
                    Assert.IsTrue(words >= 2 && words <= 5, $"{d.Name}: {words} chữ, cần 2 đến 5"); names.Add(d.Name);
                    Assert.IsTrue(len > 0 && len <= 120 && dots >= 1 && dots <= 2, $"{d.Name}: lời dẫn {len} ký tự, {dots} câu");
                    Assert.AreEqual(k + (t + 1), d.Art, $"{d.Name}: tranh");
                }
            }
            Assert.AreEqual(2 * Economy.POT_TIERS, names.Count, "có tên dược phẩm trùng nhau");
        }

        [Test, Ignore("chờ tranh dược phẩm của bản Unity (bản web kiểm assets/items/<art>.webp và <art>_s.webp)")]
        public void DuTepTranh() { }

        internal static int CodePoints(string s) { int n = 0; for (int i = 0; i < s.Length; i++) { n++; if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length && char.IsLowSurrogate(s[i + 1])) i++; } return n; }
    }
}
