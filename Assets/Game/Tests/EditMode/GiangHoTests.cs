// Giang hồ 100 người chơi ảo, vòng 1 (docs/thiet-ke/giang-ho.md): dàn bot, lịch online theo giờ thật, chat không lặp và không có từ cấm,
// hồ sơ bot lưu trong save (bản 23), tắt giang hồ thì game chạy như cũ.
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class GiangHoTests
    {
        static bool Tr(double? v) => v.HasValue && v.Value != 0;
        // SIM_EPOCH là 8 giờ sáng thứ năm theo GMT+7
        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H, AT4 = Economy.SIM_EPOCH + 20 * H;

        static Game NewGame(double epoch, double seed = 3)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), epoch);
            c.Lvl = 40; var g = new Game(c, seed); g.GhOn = true; return g;
        }

        static List<LogEvent> Run(Game g, double secs)
        {
            var r = new List<LogEvent>();
            for (int i = 0, n = (int)(secs / 0.05); i < n; i++) { g.Tick(0.05); foreach (var e in g.Events) if (e is LogEvent l) r.Add(l); g.Events.Clear(); }
            return r;
        }

        [Test]
        public void TramBotDuTenDuPhai()
        {
            Assert.AreEqual(100, GiangHo.ALL.Count);
            var ids = new HashSet<string>(); var names = new HashSet<string>(); var perSect = new Dictionary<string, int>(); var branches = new HashSet<string>();
            foreach (var d in GiangHo.ALL)
            {
                Assert.IsTrue(ids.Add(d.Id), "trùng id " + d.Id); Assert.IsTrue(names.Add(d.Name), "trùng tên " + d.Name);
                perSect.TryGetValue(d.Sect, out int n); perSect[d.Sect] = n + 1;
                Assert.IsNotNull(Skills.Branch(d.Sect, d.Branch), d.Name + ": nhánh lạ " + d.Branch);
                Assert.IsFalse(Skills.Closed(d.Sect, d.Branch), d.Name + ": bot không mang phái, nhánh tạm đóng");
                branches.Add(d.Sect + "/" + d.Branch);
                if (d.Sect == "thieulam") Assert.IsFalse(d.Female, d.Name);
                if (d.Sect == "ngami" || d.Sect == "thuyyen") Assert.IsTrue(d.Female, d.Name);
                Assert.IsTrue(GiangHoTalk.Clean(d.Name), d.Name);
            }
            Assert.AreEqual(Skills.OPEN.Length, perSect.Count, "mọi phái còn mở đều có bot");
            // Bot phái, nhánh tạm đóng dồn sang phái còn mở, nên phái nào cũng giữ ít nhất 10 người
            foreach (var kv in perSect) Assert.GreaterOrEqual(kv.Value, 10, kv.Key);
            int open = 0; foreach (var s in Skills.OPEN) open += Skills.OpenBranchesOf(s).Count;
            Assert.AreEqual(open, branches.Count, "đủ mọi nhánh còn mở");
            // 40 người tổ đội giữ nguyên id, tên
            for (int i = 0; i < Bots.ALL.Count; i++) { Assert.AreEqual(Bots.ALL[i].Id, GiangHo.ALL[i].Id); Assert.AreEqual(Bots.ALL[i].Name, GiangHo.ALL[i].Name); }
        }

        [Test]
        public void TamGioToiDongHonBonGioSang()
        {
            double eve = 0, dawn = 0;
            for (int s = 1; s <= 5; s++)
            {
                var a = NewGame(AT21, s); Run(a, 1); eve += a.GhOnline();
                var b = NewGame(AT4, s); Run(b, 1); dawn += b.GhOnline();
            }
            eve /= 5; dawn /= 5;
            Assert.Greater(eve, 45, "21 giờ ngày thường phải đông"); Assert.Less(dawn, 25, "4 giờ sáng phải vắng");
        }

        [Test]
        public void ChatKhongLapKhongTuCam()
        {
            var g = NewGame(AT21); var logs = Run(g, 1800);
            var tg = logs.FindAll(l => l.Tone == "tg"); var rb = logs.FindAll(l => l.Tone == "rb"); var ht = logs.FindAll(l => l.Tone == "ht");
            // Chủ dự án chọn "đông vui hơn" ngày 26/12/2026 (docs/thiet-ke/giang-ho-hoi-thoai.md mục 7): trần 20 câu mỗi phút, cao điểm khoảng 11
            Assert.Greater(tg.Count, 50, "30 phút cao điểm phải có nhiều tin Thế giới"); Assert.Less(tg.Count, 20 * 30, "không ngập kênh: trần 20 tin mỗi phút");
            Assert.Greater(rb.Count, 10, "có rao bán");
            var seen = new Queue<string>();
            foreach (var l in tg)
            {
                Assert.IsTrue(GiangHoTalk.Clean(l.Text), l.Text);
                Assert.IsFalse(l.Text.Contains("{") || l.Text.Contains("|"), "mẫu chưa điền hết: " + l.Text);
                var body = l.Text.Substring(l.Text.IndexOf(": ") + 2);
                if (body.StartsWith("*")) continue;
                var k = ChatCmd.Fold(body);
                Assert.IsFalse(seen.Contains(k), "lặp câu: " + l.Text);
                seen.Enqueue(k); if (seen.Count > 100) seen.Dequeue();
            }
            foreach (var l in rb) Assert.IsFalse(l.Text.Contains("{") || l.Text.Contains("|"), l.Text);
            foreach (var l in ht) Assert.IsFalse(l.Text.Contains("{"), l.Text);
        }

        [Test]
        public void CapBotTheoNguoiChoiVaGieoLai()
        {
            // Chủ dự án 01/01/2027: bot mới lấy cấp người chơi −5 tới +20; thế giới đã có gieo lại một lần theo cấp người chơi lúc nạp
            var g = NewGame(AT21); Run(g, 1);
            Assert.AreEqual(1, g.C.Mats[GiangHo.K_GIEO], 1e-9);
            foreach (var b in g.C.Gh.Bots) Assert.That(b.Lvl, Is.InRange(35, 61), b.Id);
            // Save cũ: bot tụt xa dưới người chơi cấp 100, chưa có cờ gieo lại
            foreach (var b in g.C.Gh.Bots) b.Lvl = 30;
            g.C.Lvl = 100; g.C.Mats.Delete(GiangHo.K_GIEO);
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21); var g2 = new Game(c2, 3) { GhOn = true }; Run(g2, 1);
            Assert.AreEqual(1, c2.Mats[GiangHo.K_GIEO], 1e-9); int above = 0;
            foreach (var b in c2.Gh.Bots) { Assert.That(b.Lvl, Is.InRange(95, 121), b.Id); if (b.Lvl > 100) above++; }
            Assert.Greater(above, 50, "phần lớn bot cao hơn người chơi");
            // Đã gieo rồi thì lần nạp sau không gieo nữa
            foreach (var b in c2.Gh.Bots) b.Lvl = 30;
            var c3 = SaveFile.Parse(SaveFile.Serialize(c2), AT21); var g3 = new Game(c3, 3) { GhOn = true }; Run(g3, 1);
            foreach (var b in c3.Gh.Bots) Assert.Less(b.Lvl, 31, b.Id);
            // Tốc độ lên cấp nhân GiangHo.LVL_SPEED (chủ dự án 02/01/2027: 4 tăng 20% thành 4,8); kiếm tiền 0,1 tăng 30%; quỹ nâng đồ nhanh hơn 15%
            Assert.AreEqual(4.8, GiangHo.LVL_SPEED, 1e-9); Assert.AreEqual(0.13, GiangHo.WALLET_INCOME, 1e-9); Assert.AreEqual(1.15, GiangHo.FUND_SPEED, 1e-9);
        }

        [Test]
        public void HoSoBotLuuTrongSave()
        {
            var g = NewGame(AT21); Run(g, 10);
            Assert.IsNotNull(g.C.Gh); Assert.AreEqual(100, g.C.Gh.Bots.Count);
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21);
            Assert.IsNotNull(c2.Gh); Assert.AreEqual(100, c2.Gh.Bots.Count);
            for (int i = 0; i < 100; i++) { Assert.AreEqual(g.C.Gh.Bots[i].Id, c2.Gh.Bots[i].Id); Assert.AreEqual(g.C.Gh.Bots[i].Lvl, c2.Gh.Bots[i].Lvl, 1e-9); }
            // Hồ sơ dị dạng: bỏ cả, save vẫn đọc được; bot thiếu số thì bỏ riêng bot đó
            var js = SaveFile.Serialize(g.C);
            var bad = Newtonsoft.Json.Linq.JObject.Parse(js); bad["gh"] = "hỏng";
            var c3 = SaveFile.Parse(bad.ToString(), AT21); Assert.IsNotNull(c3); Assert.IsNull(c3.Gh);
            var half = Newtonsoft.Json.Linq.JObject.Parse(js); ((Newtonsoft.Json.Linq.JObject)half["gh"]["bots"][0])["lvl"] = "x";
            var c4 = SaveFile.Parse(half.ToString(), AT21); Assert.AreEqual(99, c4.Gh.Bots.Count);
            // Save bản 22 không có hồ sơ: lên bản 23, Game dựng dàn bot khi bật giang hồ
            var old = Newtonsoft.Json.Linq.JObject.Parse(js); old.Remove("gh"); old["v"] = 22;
            var c5 = SaveFile.Parse(old.ToString(), AT21); Assert.AreEqual(Chars.SAVE_V, c5.V); Assert.IsNull(c5.Gh);
        }

        [Test]
        public void VangNhaBotVanLenCap()
        {
            var g = NewGame(AT21); Run(g, 1);
            double before = 0; foreach (var b in g.C.Gh.Bots) before += b.Lvl;
            var js = SaveFile.Serialize(g.C);
            var c = SaveFile.Parse(js, AT21); c.Epoch = AT21 + 72 * H;
            var g2 = new Game(c, 3) { GhOn = true }; Run(g2, 1);
            double after = 0; foreach (var b in g2.C.Gh.Bots) after += b.Lvl;
            Assert.Greater(after, before + 50, "ba ngày vắng mặt bot phải lên cấp");
        }

        [Test]
        public void TatGiangHoThiNhuCu()
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), AT21);
            var g = new Game(c, 3); var logs = Run(g, 120);
            Assert.AreEqual(0, g.Gh.Count); Assert.IsNull(g.C.Gh);
            Assert.IsFalse(logs.Exists(l => l.Tone == "tg" || l.Tone == "rb"));
        }

        /// <summary>Map luyện công đang mở hợp cấp lv (có bãi quái)</summary>
        static string FieldFor(double lv)
        {
            foreach (var m in World.MAPS)
                if (World.Open(m.Id) && m.Town != true && m.Camps != null && m.Camps.Count > 0 && m.Min <= lv && lv <= m.Max) return m.Id;
            return null;
        }

        [Test]
        public void BotHienThanDanhQuaiThat()
        {
            var g = NewGame(AT21); g.C.Lvl = 20; g.Refresh();
            var field = FieldFor(20); Assert.IsNotNull(field, "cần một map luyện công cấp 20");
            g.Enter(field); g.GhViewCap = 6;
            double xp0 = g.C.Xp; var dead = new HashSet<double>(); int maxPc = 0;
            for (int i = 0; i < 20 * 60 * 5; i++)
            {
                g.Tick(0.05); g.Events.Clear();
                maxPc = Math.Max(maxPc, g.Pcs.Count);
                foreach (var m in g.Mobs) if (m.Hp <= 0) dead.Add(m.Id);
                foreach (var a in g.Pcs) { Assert.AreEqual("pc", a.Kind); Assert.IsNotNull(g.AllyChar(a), "renderer cần nhân vật của bot"); }
            }
            Assert.Greater(maxPc, 0, "phải có bot hiện thân ở map luyện công của người chơi"); Assert.LessOrEqual(maxPc, 6, "không vượt trần");
            Assert.AreEqual(0, g.Allies.Count, "bot giang hồ không vào đội");
            Assert.Greater(dead.Count, 0, "bot phải hạ được quái thật");
            Assert.AreEqual(xp0, g.C.Xp, "quái do bot hạ không cho người chơi kinh nghiệm");
            g.Enter(World.HOME); Assert.AreEqual(0, g.Pcs.Count, "đổi map thì bot hiện thân biến");
        }

        [Test]
        public void BotDiDaoTrongThanh()
        {
            var g = NewGame(AT21); g.Enter(World.HOME); g.GhViewCap = 8;
            var start = new Dictionary<double, (double, double)>(); bool moved = false;
            for (int i = 0; i < 20 * 120; i++)
            {
                g.Tick(0.05); g.Events.Clear();
                foreach (var a in g.Pcs)
                {
                    if (!start.TryGetValue(a.Id, out var s0)) start[a.Id] = (a.X, a.Y);
                    else if (Math.Abs(a.X - s0.Item1) + Math.Abs(a.Y - s0.Item2) > 1.5) moved = true;
                }
            }
            Assert.Greater(start.Count, 0, "trong thành phải có người"); Assert.IsTrue(moved, "bot phải đi lại");
        }

        static bool HasEmo(string text)
        {
            foreach (var w in text.Split(' ')) foreach (var e in Jx2Emo.ALL) if (w == e.Code) return true;
            return false;
        }

        [Test]
        public void BieuCamVaCaiNhau()
        {
            var g = NewGame(AT21); var logs = Run(g, 3600);
            var tg = logs.FindAll(l => l.Tone == "tg");
            Assert.Greater(tg.FindAll(l => HasEmo(l.Text)).Count, 10, "bot phải gắn biểu cảm JX2 vào câu");
            // Câu cãi nhau (REPLY["cai"], ["cai_end"]) có xuất hiện: một bot bị cà khịa cãi lại
            string[] marks = { "ra day solo", "noi gi noi lai xem", "tre trau", "cai cun", "khong chap", "ga con to mom", "thich thi nhich", "ai can may khen", "bo di" };
            int argue = tg.FindAll(l => { var f = ChatCmd.Fold(l.Text); foreach (var m in marks) if (f.Contains(m)) return true; return false; }).Count;
            Assert.Greater(argue, 0, "phải có bot cãi lại");
            Assert.AreEqual(77, Jx2Emo.ALL.Length, "bảng biểu cảm 77 mục (sinh bởi gen_emo.py)");
        }

        [Test]
        public void BotDapNguoiChoi()
        {
            var g = NewGame(AT21); Run(g, 5);
            g.Chat("chào cả nhà");
            Assert.IsNotNull(g.MeBubble, "câu người chơi hiện bong bóng");
            var logs = Run(g, 15);
            Assert.IsTrue(logs.Exists(l => l.Tone == "tg" && (ChatCmd.Fold(l.Text).Contains("chao") || ChatCmd.Fold(l.Text).Contains("hello") || ChatCmd.Fold(l.Text).Contains(" hi")
                || ChatCmd.Fold(l.Text).Contains(ChatCmd.Fold(g.C.Name)))), "chào thì có bot chào lại");
            Assert.IsNull(g.MeBubble, "bong bóng tắt sau vài giây");
            // Nhắn riêng ba bot đang online: có bot đáp trên kênh Mật (có lúc bot lờ đi như người thật)
            var on = g.Gh.FindAll(x => x.On); Assert.Greater(on.Count, 3);
            int replies = 0;
            for (int i = 0; i < 3; i++)
            {
                g.Chat("@" + on[i].Def.Name + " bán đồ không");
                var w = Run(g, 15);
                Assert.IsTrue(w.Exists(l => l.Tone == "mat" && l.Text.StartsWith("Gửi " + on[i].Def.Name)), "ghi lại tin đã gửi");
                if (w.Exists(l => l.Tone == "mat" && l.Text.StartsWith(on[i].Def.Name + ": "))) replies++;
            }
            Assert.Greater(replies, 0, "bot đáp tin nhắn riêng");
            g.Chat("@Không Ai Tên Thế này");
            Assert.IsTrue(Run(g, 1).Exists(l => l.Text.Contains("Không có ai tên")));
        }

        [Test]
        public void LenCapMocCoThongBao()
        {
            var g = NewGame(AT21); g.C.Lvl = 19; Run(g, 5);
            g.GainXp(World.XpNeed(19, g.C.Rebirth) + 1);
            var logs = Run(g, 2);
            Assert.IsTrue(logs.Exists(l => l.Tone == "ht" && l.Text.Contains(g.C.Name) && l.Text.Contains("20")), "lên cấp 20 có thông báo hệ thống");
        }

        /// <summary>Chờ tới khi ở thành có sạp đang bày (bot hiện thân), trả id bot; null nếu 10 phút không có</summary>
        static string WaitStall(Game g)
        {
            for (int i = 0; i < 20 * 600; i++)
            {
                g.Tick(0.05); g.Events.Clear();
                foreach (var s in g.StallsHere()) if (g.StallActor(s.Def.Id) != null) return s.Def.Id;
            }
            return null;
        }

        [Test]
        public void MuaBanOSap()
        {
            var g = NewGame(AT21); g.Enter(World.HOME); g.C.Money = Economy.Vang(50); g.C.Iron = 5000;
            var id = WaitStall(g); Assert.IsNotNull(id, "ở thành phải có người bày sạp");
            var a = g.StallActor(id); Assert.IsNotNull(g.PcSign(a), "sạp có bảng hiệu");
            var wares = g.StallWares(id); Assert.GreaterOrEqual(wares.Count, GiangHo.STALL_ITEMS);
            int i = wares.FindIndex(w => w.It != null);
            Assert.IsNotNull(g.StallBuyWhy(id, i), "đứng xa thì không mua được");
            g.Player.X = a.X + 0.8; g.Player.Y = a.Y;
            Assert.IsNull(g.StallBuyWhy(id, i), g.StallBuyWhy(id, i) ?? "");
            double money = g.C.Money, price = g.StallPriceNow(id, wares[i]); int bag = g.C.Bag.Count; string name = Items.ItemName(wares[i].It);
            Assert.IsTrue(g.StallBuy(id, i));
            Assert.AreEqual(money - price, g.C.Money, 1e-6); Assert.AreEqual(bag + 1, g.C.Bag.Count);
            Assert.AreEqual(0, g.StallWares(id)[i].Left, "món đã bán không bán lại");
            Assert.IsNotNull(g.StallBuyWhy(id, i));
            // Nạp lại save trong ngày: hàng giống hệt, món đã bán vẫn đã bán
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21); var g2 = new Game(c2, 3) { GhOn = true }; g2.Enter(World.HOME); Run(g2, 1);
            var w2 = g2.StallWares(id);
            Assert.AreEqual(0, w2[i].Left); Assert.AreEqual(name, Items.ItemName(w2[i].It), "hàng sinh cố định theo bot và ngày");
            // Bán tinh thiết hay món hàng cho đơn thu mua, đứng xa sạp vẫn bán được (30/12/2026)
            var buys = g.StallBuys(id); int bi = buys.FindIndex(b => b.Goods == "iron");
            g.Player.X = a.X + 2 * GiangHo.STALL_R + 2; g.Player.Y = a.Y;
            if (bi >= 0)
            {
                double iron = g.C.Iron, m0 = g.C.Money;
                Assert.IsNull(g.StallSellWhy(id, bi), "đứng xa sạp vẫn bán cho đơn thu mua");
                Assert.Greater(g.StallSell(id, bi, 100), 0); Assert.Less(g.C.Iron, iron); Assert.Greater(g.C.Money, m0);
            }
        }

        [Test]
        public void DonThuMuaGapBaKhongTrung()
        {
            // Danh sách thu mua đủ món cho 24 dòng không trùng (mọi món Ngự Các trừ ngựa, phôi Bát Quái)
            Assert.AreEqual(12, GiangHo.STALL_BUYS_K, "12 tới 24 dòng mỗi sạp");
            Assert.GreaterOrEqual(GiangHo.StallBuyList.Length, GiangHo.STALL_BUYS_K * GiangHo.STALL_BUYS);
            foreach (var (id, bac) in GiangHo.StallBuyList) { Assert.Greater(bac, 0, id); Assert.IsNull(Mounts.Get(id), id); Assert.IsFalse(BatQuai.IsPhoi(id), id); }
            var g = NewGame(AT21); g.Enter(World.HOME); Run(g, 1);
            int n = 0;
            foreach (var x in g.Gh)
            {
                var bs = g.StallBuys(x.Def.Id); if (bs == null || Game.IsOff(x.Def.Id)) continue;
                Assert.GreaterOrEqual(bs.Count, GiangHo.STALL_BUYS_K, x.Def.Id);
                Assert.LessOrEqual(bs.Count, GiangHo.STALL_BUYS_K * GiangHo.STALL_BUYS, x.Def.Id);
                var seen = new HashSet<string>(); foreach (var b in bs) Assert.IsTrue(seen.Add(b.Goods), "đơn thu mua không trùng món: " + b.Goods);
                // Chủ dự án 01/01/2027: số dòng gấp 4 (12 tới 24), món chọn trong mọi món Ngự Các, số lượng mỗi đơn giữ nguyên
                foreach (var b in bs)
                    if (b.Goods == "iron") Assert.AreEqual(GiangHo.IRON_BUY_N, b.N, 1e-9, "đơn thu tinh thiết");
                    else { Assert.That(b.N, Is.InRange(3, 10), b.Goods); Assert.IsTrue(System.Array.Exists(GiangHo.StallBuyList, x => x.id == b.Goods), b.Goods); }
                if (++n >= 30) break;
            }
            Assert.Greater(n, 0);
        }

        [Test]
        public void MonCucPhamMoiNgayCoTran()
        {
            for (double day = 20000; day < 20010; day++)
            {
                int rare = 0; foreach (var d in GiangHo.ALL) if (Game.RareToday(d, day)) rare++;
                Assert.AreEqual(GiangHo.RARE_PER_DAY, rare, "mỗi ngày đúng RARE_PER_DAY bot được bày món Cực phẩm");
            }
        }

        [Test]
        public void MacCaQuaChat()
        {
            var g = NewGame(AT21); g.Enter(World.HOME);
            var id = WaitStall(g); Assert.IsNotNull(id);
            var bot = g.Gh.Find(x => x.Def.Id == id); bool replied = false, cut = false;
            for (int k = 0; k < 6 && !cut; k++)
            {
                g.Chat("@" + bot.Def.Name + " bớt đi");
                var logs = Run(g, 15);
                if (logs.Exists(l => l.Tone == "mat" && l.Text.StartsWith(bot.Def.Name + ": "))) replied = true;
                if (g.StallDiscount(id) > 0) cut = true;
                Run(g, GiangHo.DISC_S + 1);
                if (!g.StallOpen(id)) break;
            }
            Assert.IsTrue(replied, "bot đáp khi mặc cả");
        }

        static Item Gear(Game g, int seed, double lvl)
        {
            var it = Items.MakeItem(new Rng(seed), g.C.NextId++, "vodang", lvl, 2); g.C.Bag.Add(it); return it;
        }

        [Test]
        public void SapNguoiChoiCoBotMua()
        {
            var g = NewGame(AT21); g.Enter(World.HOME); Run(g, 6);
            Assert.IsNull(g.MyStallWhy(), g.MyStallWhy() ?? "");
            Assert.IsTrue(g.MyStallOpen("Đồ rẻ đây"));
            var cheap = new List<Item>(); for (int i = 0; i < 4; i++) cheap.Add(Gear(g, 10 + i, 40));
            var dear = Gear(g, 99, 40);
            foreach (var it in cheap) Assert.IsTrue(g.MyStallAdd(it, Game.MarketPrice(it)));
            Assert.IsTrue(g.MyStallAdd(dear, Game.MarketPrice(dear) * 3));
            double m0 = g.C.Money; Run(g, 1800);
            Assert.Greater(g.MyStallSold, 0, "giá bằng giá thị trường thì có bot mua");
            Assert.Greater(g.C.Money, m0);
            Assert.IsTrue(g.C.Bag.Contains(dear), "giá gấp ba thì không ai mua");
            foreach (var it in cheap) if (!g.C.Bag.Contains(it)) Assert.IsFalse(g.MyWares.Exists(w => w.ItemId == it.Id));
            // Đi khỏi chỗ bày thì sạp tự dọn
            g.Player.X += 3; Run(g, 6);
            Assert.IsFalse(g.MyStallOn, "đi khỏi chỗ thì dọn sạp");
        }

        [Test]
        public void BotHoiMuaVaMacCa()
        {
            var g = NewGame(AT21); g.Enter(World.HOME);
            for (int i = 0; i < 6; i++) Gear(g, 50 + i, 40);
            bool sold = false, quit = false;
            for (int round = 0; round < 12 && !(sold && quit); round++)
            {
                for (int t = 0; t < 20 * 1800 && g.Offer == null; t++) { g.Tick(0.05); g.Events.Clear(); }
                if (g.Offer == null) break;
                Assert.IsNotNull(g.OfferItem()); Assert.IsNotNull(g.OfferBotName());
                if (!quit) { Assert.AreEqual("quit", g.TradeHaggle(g.Offer.Price * 2), "đòi gấp đôi thì bot bỏ"); quit = true; Assert.IsNull(g.Offer); continue; }
                double m0 = g.C.Money, price = g.Offer.Price; var it = g.OfferItem();
                Assert.IsTrue(g.TradeAccept()); Assert.AreEqual(m0 + price, g.C.Money, 1e-6); Assert.IsFalse(g.C.Bag.Contains(it));
                sold = true;
            }
            Assert.IsTrue(quit && sold, "phải có bot hỏi mua (trong vài giờ ở thành lúc đông người)");
        }

        [Test]
        public void TienInBangIcon()
        {
            double m = 3 * Economy.DONG_PER_VANG + 512 * Economy.DONG_PER_BAC + 7;
            Assert.AreEqual("3 vàng 512 bạc", Economy.Money(m)); Assert.AreEqual("20 bạc 8 đồng", Economy.Money(Economy.Bac(20) + 8));
            Assert.AreEqual("0 đồng", Economy.Money(0)); Assert.AreEqual("1.234 vàng", Economy.Money(Economy.Vang(1234)));
            try
            {
                Economy.CoinIcons = true;
                string V = Economy.COIN_VANG.ToString(), B = Economy.COIN_BAC.ToString(), D = Economy.COIN_DONG.ToString();
                Assert.AreEqual("3" + V + " 512" + B, Economy.Money(m)); Assert.AreEqual("20" + B + " 8" + D, Economy.Money(Economy.Bac(20) + 8));
                Assert.AreEqual("7" + B, GiangHoTalk.Price(Economy.Bac(7), 0)); Assert.AreEqual("3" + V + " 200" + B, GiangHoTalk.Price(m - Economy.Bac(312), 1));
                foreach (var s in new[] { Economy.Money(m), GiangHoTalk.Price(m, 0) }) StringAssert.DoesNotContain("bạc", s);
            }
            finally { Economy.CoinIcons = false; }
        }

        [Test]
        public void HieuCauTraLoiHoiMua()
        {
            void Is(string text, string want, double price = 0)
            {
                Assert.AreEqual(want, GiangHoTalk.TradeAnswer(text, out double p), text);
                if (want == "price") Assert.AreEqual(price, p, 1e-6, text);
            }
            foreach (var t in new[] { "ok", "Ok!", "ừ", "đc", "được", "oke bán luôn", "ok thôi", "chốt" }) Is(t, "yes");
            foreach (var t in new[] { "không", "ko", "thôi", "không bán", "thôi khỏi" }) Is(t, "no");
            foreach (var t in new[] { "ít quá", "thêm chút nữa đi", "rẻ thế" }) Is(t, "more");
            Is("8b", "price", 8 * Economy.DONG_PER_BAC); Is("8 bạc nhé", "price", 8 * Economy.DONG_PER_BAC); Is("10", "price", 10 * Economy.DONG_PER_BAC);
            Is("1v200", "price", Economy.DONG_PER_VANG + 200 * Economy.DONG_PER_BAC); Is("2 vàng", "price", 2 * Economy.DONG_PER_VANG);
            Is("hả", null); Is("ai đấy", null);
        }

        [Test]
        public void TraLoiHoiMuaBangChat()
        {
            var g = NewGame(AT21); g.Enter(World.HOME);
            for (int i = 0; i < 6; i++) Gear(g, 50 + i, 40);
            string[] steps = { "hả", "ok", "không", "" }; int k = 0;
            for (int round = 0; round < 12 && k < steps.Length; round++)
            {
                for (int t = 0; t < 20 * 900 && g.Offer == null; t++) { g.Tick(0.05); g.Events.Clear(); }
                // Lời hỏi mua đến theo xác suất (trung bình khoảng 11 phút một lời), 15 phút có khi chưa có: chờ thêm lượt sau thay vì dừng
                if (g.Offer == null) continue;
                var it = g.OfferItem(); string who = g.OfferBotName(); double m0 = g.C.Money, price = g.Offer.Price;
                switch (steps[k])
                {
                    case "hả":
                        g.Chat("@" + who + " hả"); Run(g, 5);
                        Assert.IsNotNull(g.Offer, "câu không rõ thì bot hỏi lại, lời mời còn đó");
                        Assert.IsTrue(g.C.Bag.Contains(it)); g.TradeDecline(); break;
                    case "ok":
                        // Trả lời ok là nhận lời (giao diện mở bảng Giao dịch có sẵn món), chốt ở bảng Giao dịch mới bán
                        g.Chat("@" + who + " ok");
                        Assert.IsNotNull(g.Offer); Assert.IsTrue(g.Offer.Agreed, "trả lời ok là nhận lời"); Assert.IsTrue(g.C.Bag.Contains(it));
                        Run(g, 30); Assert.IsNotNull(g.Offer, "đã nhận lời thì lời mời còn chờ chốt");
                        Assert.IsTrue(g.TradeAccept()); Assert.IsFalse(g.C.Bag.Contains(it)); Assert.AreEqual(m0 + price, g.C.Money, 1e-6); break;
                    case "không":
                        g.Chat("@" + who + " không");
                        Assert.IsNull(g.Offer); Assert.IsTrue(g.C.Bag.Contains(it), "trả lời không thì giữ đồ"); break;
                    default:
                        // Nói đúng giá bot trả là nhận lời như ok; đòi gấp rưỡi thì bot bỏ
                        g.Chat("@" + who + " " + GiangHoTalk.Price(price, 1));
                        Assert.IsTrue(g.Offer != null && g.Offer.Agreed, "nói giá bằng giá bot trả là nhận lời");
                        g.Chat("@" + who + " " + GiangHoTalk.Price(price * 1.5, 1));
                        Assert.IsNull(g.Offer, "đòi quá 1,4 lần thì bot bỏ"); Assert.IsTrue(g.C.Bag.Contains(it)); break;
                }
                k++;
            }
            Assert.AreEqual(steps.Length, k, "phải có đủ lời hỏi mua (trong vài giờ ở thành lúc đông người)");
        }

        /// <summary>Đưa một bot chế độ mode lên map người chơi, online, luyện công; chạy tới khi nó hiện thân rồi đặt người chơi đứng cạnh</summary>
        /// <summary>Đặt người chơi cạnh bot, ở ô trống gần nhất (đặt thẳng a.X + 1,5 có lúc lọt vào tường, đòn tầm xa không bao giờ thấy đường)</summary>
        static void Near(Game g, Actor a)
        {
            var at = PathFind.NearestFree(g.Map, new Pt(a.X + 1.5, a.Y)) ?? new Pt(a.X + 1.5, a.Y); g.Player.X = at.X; g.Player.Y = at.Y;
        }

        static Actor BringBot(Game g, string mode, out Game.GhLive bot, double maxLvl = 999)
        {
            if (g.Gh.Count == 0) { g.Tick(0.05); g.Events.Clear(); }
            // Bot gieo từ cấp người chơi −5 trở lên (GiangHo.LVL_LO) nên trần cấp của test thì hạ cấp bot xuống trần
            bot = g.Gh.Find(x => Game.BotPkMode(x.Def) == mode && x.S.Lvl >= 15);
            Assert.IsNotNull(bot, "dàn bot phải có người chế độ " + mode); bot.S.Lvl = Math.Min(bot.S.Lvl, maxLvl);
            for (int i = 0; i < 20 * 30; i++)
            {
                bot.On = true; bot.S.Quit = 0; bot.Act = "luyen"; bot.Stall = false; bot.S.Map = g.Map.Def.Id; bot.ActT = 9999;
                g.Tick(0.05); g.Events.Clear();
                var b = bot; var a = g.Pcs.Find(x => g.PcBotId(x) == b.Def.Id);
                if (a != null) { Near(g, a); g.Player.Path = new List<Pt>(); return a; }
            }
            Assert.Fail("bot không hiện thân"); return null;
        }

        [Test]
        public void ViBotTheoGiaCho()
        {
            // Chủ dự án 01/01/2027: bot hay hết tiền ở Chợ; ví gốc bằng sức mua đấu giá (GiaCho.Purse), bot cấp 100 mua được món vài trăm vàng
            var g = NewGame(AT21); g.C.Lvl = 100; Run(g, 1);
            foreach (var b in g.Gh) Assert.GreaterOrEqual(b.S.Money, GiaCho.Purse(Math.Floor(b.S.Lvl), b.Def.Trade) - 1, b.Def.Id);
            Assert.Greater(GiaCho.Purse(100, 0), Economy.Vang(300), "bot cấp 100 ít máu buôn bán nhất vẫn có hơn 300 vàng");
            // Save cũ: ví theo kinh tế cũ (vài vàng), chưa có cờ thì nạp lên mức gốc một lần
            foreach (var b in g.C.Gh.Bots) b.Money = Economy.Vang(2);
            g.C.Mats.Delete(GiangHo.K_VI);
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21); var g2 = new Game(c2, 3) { GhOn = true }; Run(g2, 1);
            Assert.AreEqual(1, c2.Mats[GiangHo.K_VI], 1e-9);
            foreach (var b in g2.Gh) Assert.GreaterOrEqual(b.S.Money, GiaCho.Purse(Math.Floor(b.S.Lvl), b.Def.Trade) - 1, b.Def.Id);
            // Mỗi giờ online kiếm WALLET_INCOME phần mức gốc
            var on = g2.Gh.Find(x => x.On); Assert.IsNotNull(on); on.S.Money = 0; Run(g2, 60);
            Assert.Greater(on.S.Money, 0, "bot online kiếm thêm tiền");
        }

        [Test]
        public void DanhHieuTrenDauChiTop10LucChien()
        {
            // Chủ dự án 01/01/2027: thẻ tên chỉ hiện danh hiệu của người chơi và 10 bot đầu bảng lực chiến; tác dụng vẫn có ở mọi bot
            var g = NewGame(AT21); g.Enter(FieldFor(40) ?? FieldFor(30)); g.GhViewCap = 30;
            var a = BringBot(g, "luyen", out var bot); var c = g.AllyChar(a); Assert.IsNotNull(c);
            var d = DanhHieu.Of(DanhHieu.TREO_MAY); c.Mats[d.Key] = 3; c.Mats[DanhHieu.K_DEO] = d.Id;
            void Wait() { for (int i = 0; i < (DanhHieu.SHOW_REFRESH + 0.5) / 0.05; i++) { bot.On = true; bot.S.Quit = 0; bot.ActT = 9999; g.Tick(0.05); g.Events.Clear(); } }
            foreach (var o in g.Gh) if (o != bot) o.S.Lvl = 1;
            Wait(); Assert.IsTrue(g.TitleOf(a, out int id, out int lv), "bot đầu bảng lực chiến hiện danh hiệu"); Assert.AreEqual(d.Id, id); Assert.AreEqual(3, lv);
            foreach (var o in g.Gh) if (o != bot) o.S.Lvl = 125;
            Wait(); Assert.IsFalse(g.TitleOf(a, out _, out _), "ngoài 10 bot đầu bảng thì ẩn");
            // Người chơi luôn hiện
            g.C.Mats[d.Key] = 1; g.C.Mats[DanhHieu.K_DEO] = d.Id; Assert.IsTrue(g.TitleOf(g.Player, out _, out _));
        }

        [Test]
        public void BotDoSatDanhNguoiChoi()
        {
            var g = NewGame(AT21); g.C.Lvl = 40; g.Refresh(); g.Enter(FieldFor(40) ?? FieldFor(30)); g.GhViewCap = 30;
            var a = BringBot(g, "dosat", out var bot);
            Assert.IsTrue(g.PkField);
            // Bảo hộ Tân Thủ: chưa vào phái thì bot không đánh, không đổi được chế độ PK, không đánh được ai
            Assert.IsTrue(g.PkNewbie);
            for (int i = 0; i < 20 * 20; i++) { g.Tick(0.05); g.Events.Clear(); Near(g, a); Assert.IsFalse(g.PcHostile(a), "Tân Thủ không bị bot đánh"); }
            g.SetPkMode("dosat"); Assert.AreEqual("luyen", g.PkMode, "Tân Thủ không đổi được chế độ PK");
            StringAssert.Contains("Tân Thủ", g.PkAttack(a.Id));
            g.C.Sect = "vodang"; g.C.Branch = "daogia"; g.Refresh(); Assert.IsFalse(g.PkNewbie);
            double hp0 = g.Player.Hp, hpMin = hp0; bool hostile = false;
            for (int i = 0; i < 20 * 60 && !g.Dead; i++)
            {
                g.Tick(0.05); g.Events.Clear(); if (g.PcHostile(a)) hostile = true; hpMin = Math.Min(hpMin, g.Player.Hp);
                if (Math.Abs(g.Player.X - a.X) + Math.Abs(g.Player.Y - a.Y) > 6) Near(g, a);
            }
            Assert.IsTrue(hostile, "bot Đồ sát thấy người chơi ở map ngoài thì đánh");
            Assert.IsTrue(g.Dead || hpMin < hp0, "đòn của bot trúng người chơi");
            // Luật JX2 (chủ dự án 24/12/2026): bị Đồ sát đánh trước thì Luyện công cũng đánh trả được
            if (!g.Dead && a.Hp > 0 && g.PcHostile(a)) { Assert.IsTrue(g.Mobs.Contains(a), "Luyện công đánh trả được kẻ đang đánh mình"); Assert.IsNull(g.PkAttack(a.Id)); }
            g.SetPkMode("chien1");
            if (!g.Dead && a.Hp > 0) { g.Tick(0.05); Assert.IsTrue(g.Mobs.Contains(a), "Chiến đấu đánh được người Đồ sát"); }
            // Người chơi bị bot giết thì bot vào danh sách cừu nhân
            for (int i = 0; i < 20 * 300 && !g.Dead; i++) { g.Tick(0.05); g.Events.Clear(); if (Math.Abs(g.Player.X - a.X) + Math.Abs(g.Player.Y - a.Y) > 6 && a.Hp > 0) Near(g, a); }
            // Kẻ giết có thể là bot Đồ sát khác đi ngang (trần hiện thân 30)
            if (g.Dead) Assert.IsNotEmpty(g.PkFoes, "kẻ giết vào danh sách cừu nhân");
        }

        [Test]
        public void BotTanThuKhongPk()
        {
            // Bot còn là Tân Thủ (dưới cấp 10) không đi PK, không hiện tên đỏ, người chơi Đồ sát cũng không đánh được
            var g = NewGame(AT21); g.C.Lvl = 40; g.C.Sect = "vodang"; g.C.Branch = "daogia"; g.Refresh(); g.Enter(FieldFor(40) ?? FieldFor(30)); g.GhViewCap = 30;
            var a = BringBot(g, "dosat", out var bot); bot.S.Lvl = 5;
            Assert.AreEqual("luyen", g.PcPkMode(a));
            for (int i = 0; i < 20 * 20; i++) { g.Tick(0.05); g.Events.Clear(); Near(g, a); Assert.IsFalse(g.PcHostile(a), "bot Tân Thủ không đánh người"); }
            g.SetPkMode("dosat"); StringAssert.Contains("Tân Thủ", g.PkAttack(a.Id));
        }

        [Test]
        public void TrongThanhKhongPk()
        {
            var g = NewGame(AT21); g.Enter(World.HOME); g.GhViewCap = 30;
            var a = BringBot(g, "dosat", out _);
            Assert.IsFalse(g.PkField);
            double hp0 = g.Player.Hp;
            for (int i = 0; i < 20 * 30; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsFalse(g.PcHostile(a)); Assert.AreEqual(hp0, g.Player.Hp, 1e-6, "trong thành không ai đánh ai");
        }

        [Test]
        public void DoSatGietNguoiVoToiCongDiemPk()
        {
            var g = NewGame(AT21); g.TestBoost("vodang", "daogia"); g.Enter(FieldFor(40) ?? FieldFor(30)); g.GhViewCap = 30;
            var a = BringBot(g, "luyen", out var bot, 35);
            g.SetPkMode("dosat");
            // Test luật điểm PK, không đo cân bằng: bot còn ít máu (bình hồi theo phần trăm máu tối đa nên cũng ít) để hạ nhanh
            a.St.HpMax = 60; a.Hp = 60;
            Assert.IsNull(g.PkAttack(a.Id), "Đồ sát đánh được mọi người");
            Assert.IsTrue(g.Mobs.Contains(a));
            for (int i = 0; i < 20 * 900 && a.Hp > 0; i++)
            {
                bot.On = true; bot.S.Quit = 0; bot.ActT = 9999;
                g.Tick(0.05); g.Events.Clear();
                // Đánh như người chơi thật: chiêu đánh đã hồi thì dùng, không thì đòn thường
                if (g.Player.State != "cast" && a.Hp > 0 && g.Mobs.Contains(a))
                {
                    var sk = g.MySkills.Find(x => Tr(x.Cd) && (x.Kind == "strike" || x.Kind == "blast" || x.Kind == "bolt") && g.C.Skills[x.Id] > 0 && !(g.Cds[x.Id] > 0));
                    g.Attack(a.Id, sk?.Id);
                }
                if (g.Player.Hp < g.Player.St.HpMax * 0.5) g.UsePot("hp");
                if (Math.Abs(g.Player.X - a.X) + Math.Abs(g.Player.Y - a.Y) > 6) Near(g, a);
            }
            Assert.LessOrEqual(a.Hp, 0, $"người chơi cấp 60 hạ được bot (chết {g.C.Stat.Deaths}, bot {bot.Def.Name} cấp {a.Lvl}, trong Pcs {g.Pcs.Contains(a)}, bot đánh {g.PcHostile(a)}, map {g.Map.Def.Id})");
            Assert.AreEqual(1, g.PkPts, 1e-3, "Đồ sát hạ gục một mạng: điểm PK +1");
            Assert.IsFalse(g.PkRed, "dưới 4 điểm PK thanh máu chưa đỏ");
            Assert.Less(bot.S.Fr, 0, "bot nhớ thù");
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21);
            Assert.AreEqual("dosat", c2.Pk.Mode); Assert.Greater(c2.Pk.Pts, 0.9);
        }

        [Test]
        public void CheDoPkTheoBangJx2()
        {
            // Bảng của chủ dự án 24/12/2026: Chiến đấu đánh phe khác số và Đồ sát, Đồ sát đánh mọi chế độ, Luyện công không đánh ai
            foreach (var m in Game.PK_MODES) { Assert.IsFalse(Game.PkMay("luyen", m), "Luyện công không đánh " + m); Assert.IsTrue(Game.PkMay("dosat", m), "Đồ sát đánh " + m); }
            Assert.IsTrue(Game.PkMay("chien1", "chien2")); Assert.IsTrue(Game.PkMay("chien1", "chien3")); Assert.IsTrue(Game.PkMay("chien3", "dosat"));
            Assert.IsFalse(Game.PkMay("chien1", "chien1"), "cùng phe không đánh nhau"); Assert.IsFalse(Game.PkMay("chien2", "luyen"), "Chiến đấu không đánh Luyện công");
            // Bot Chiến đấu chia đủ ba phe
            var g = NewGame(AT21); g.Tick(0.05); g.Events.Clear();
            var camps = new HashSet<int>(); foreach (var b in g.Gh) camps.Add(Game.PkCamp(Game.BotPkMode(b.Def)));
            Assert.IsTrue(camps.Contains(1) && camps.Contains(2) && camps.Contains(3), "bot Chiến đấu có đủ phe 1, 2, 3");

            // Đồ sát: bot Luyện công vào danh sách quái (chiêu, vùng trúng được) nhưng auto không tự nhắm khi nó chưa giao chiến
            g.C.Lvl = 40; g.C.Sect = "vodang"; g.C.Branch = "daogia"; g.Refresh(); g.Enter(FieldFor(40) ?? FieldFor(30)); g.GhViewCap = 30;
            var a = BringBot(g, "luyen", out _);
            g.SetPkMode("chien1"); g.Tick(0.05); g.Events.Clear(); Assert.IsFalse(g.Mobs.Contains(a), "Chiến đấu không đánh được người Luyện công");
            g.SetPkMode("dosat"); g.Tick(0.05); g.Events.Clear();
            Assert.IsTrue(g.Mobs.Contains(a), "Đồ sát đánh được người Luyện công"); Assert.IsFalse(g.PkAutoOk(a), "auto không tự đi giết người");

            // Save trước luật mới: "chien" thành Chiến đấu 1, điểm PK kẹp ở PK_MAX
            g.C.Pk.Mode = "chien"; g.C.Pk.Pts = 37;
            var c2 = SaveFile.Parse(SaveFile.Serialize(g.C), AT21);
            Assert.AreEqual("chien1", c2.Pk.Mode); Assert.AreEqual(GiangHo.PK_MAX, c2.Pk.Pts, 1e-9);
        }

        [Test]
        public void HinhPhatVaXoaDiemPk()
        {
            // Luật JX2 (chủ dự án 24/12/2026): 10 điểm PK chết thì rơi 4 món trong hành trang, chắc chắn rơi một món đang mặc, mất 10% tiền
            var g = NewGame(AT21); var c = g.C; c.Sect = "vodang"; c.Branch = "daogia"; g.Refresh(); g.Enter(FieldFor(40) ?? FieldFor(30));
            c.Pk = new PkState { Mode = "dosat", Pts = 10, Foes = new List<string>() };
            var rng = new Rng(7); foreach (var sl in Items.SLOTS) c.Equip[sl] = Items.MakeItem(rng, c.NextId++, "vodang", 40, 1, sl);
            for (int i = 0; i < 6; i++) c.Bag.Add(Items.MakeItem(rng, c.NextId++, "vodang", 40, 1));
            c.Money = 100000; int worn = 0; foreach (var sl in Items.SLOTS) if (c.Equip[sl] != null) worn++;
            g.Player.Hp = 1; g.Player.Buffs.Add(new Buff { Id = "doc_thu", Name = "Độc", T = 5, Good = false, Dps = 1e6, Tick = 0.5 });
            for (int i = 0; i < 20 * 10 && !g.Dead; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Dead, "người chơi phải chết vì độc");
            Assert.AreEqual(2, c.Bag.Count, "10 điểm PK: rơi 4 món trong hành trang");
            int worn2 = 0; foreach (var sl in Items.SLOTS) if (c.Equip[sl] != null) worn2++;
            Assert.AreEqual(worn - 1, worn2, "10 điểm PK: chắc chắn rơi một món đang mặc");
            Assert.AreEqual(5, g.Drops.FindAll(d => d.Item != null).Count, "đồ rơi quanh chỗ chết");
            Assert.AreEqual(90000, c.Money, 1e-6, "10 điểm PK: mất thêm 10% tiền");

            // Từ 4 điểm không vào thành từ ngoài map; chết thì hồi sinh ở thành được, ở thành thì đi thành khác được
            g.Revive(false); Assert.IsTrue(g.Town, "hồi sinh ở thành");
            string field = FieldFor(40) ?? FieldFor(30); g.Enter(field); Assert.IsFalse(g.Town);
            Assert.IsFalse(g.Travel(World.HubOf(field)), "điểm PK từ 4 không vào được thành");
            Assert.IsNotNull(g.MeditateWhy());

            // Tiêu Kiếp Tán: mỗi viên giảm 1 điểm
            c.Mats[Shops.MatKey(GiangHo.PK_PILL, false)] = 1;
            Assert.IsNull(g.UseGoodsWhy(GiangHo.PK_PILL)); Assert.IsTrue(g.UseGoods(GiangHo.PK_PILL)); Assert.AreEqual(9, g.PkPts, 1e-9);

            // Đầu thú ở Bộ đầu Biện Kinh: ngồi đại lao 10 phút mỗi điểm, không đi được, mãn hạn thì điểm PK về 0
            g.Enter("jx200"); var n = World.Npc(GiangHo.PK_JAIL_NPC); g.Player.X = n.X + 1; g.Player.Y = n.Y;
            Assert.IsNull(g.PkSurrenderWhy()); Assert.IsTrue(g.PkSurrender());
            Assert.AreEqual(9 * GiangHo.PK_JAIL_S, g.PkJail, 1e-6);
            double x0 = g.Player.X, y0 = g.Player.Y; g.MoveTo(x0 + 4, y0);
            for (int i = 0; i < 40; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual(x0, g.Player.X, 1e-9, "ngồi đại lao thì không đi được"); Assert.AreEqual(y0, g.Player.Y, 1e-9);
            c.Pk.Jail = 0.2; for (int i = 0; i < 10; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual(0, g.PkPts, 1e-9, "mãn hạn đại lao thì điểm PK về 0"); Assert.AreEqual(0, g.PkJail, 1e-9);
            // Điểm PK không tự giảm theo thời gian
            c.Pk.Pts = 3; g.Enter(field); for (int i = 0; i < 20 * 60; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.AreEqual(3, g.PkPts, 1e-9, "điểm PK không tự giảm");
        }

        [Test]
        public void DoiBotDiTangKiem()
        {
            // Lần qua ải 5 đầu tiên dao động mạnh theo ngày (đo 23/12/2026: phút 47 tới 133), nên xét cả ba giờ cao điểm
            var g = NewGame(AT21); g.C.Lvl = 50; var logs = Run(g, 3 * 3600);
            Assert.IsTrue(logs.Exists(l => l.Tone == "ht" && l.Text.Contains("vượt qua ải 5")), "trong ba giờ cao điểm phải có đội bot qua hết Tàng Kiếm");
            Assert.IsTrue(logs.Exists(l => l.Tone == "tg" && ChatCmd.Fold(l.Text).Contains("tk")), "đội thiếu người thì rao tuyển");
        }

        [Test]
        public void NguoiChoiVaoDoiBotQuaTinTuyen()
        {
            var g = NewGame(AT21); g.C.Lvl = 60; g.Refresh();
            Game.GhParty p = null;
            for (int i = 0; i < 20 * 3600 && p == null; i++) { g.Tick(0.05); g.Events.Clear(); p = g.GhRecruiting; if (p != null && p.Tier > g.C.Lvl) p = null; }
            Assert.IsNotNull(p, "phải có đội rao tuyển");
            var members = new List<Game.GhLive>(p.Members);
            g.Chat("+1");
            Assert.AreEqual(members.Count, g.Allies.Count, "các bot của đội thành đồng đội");
            Assert.IsFalse(g.GhParties.Contains(p));
            foreach (var m in members) Assert.IsTrue(g.Allies.Exists(a => a.Name == m.Def.Name));
            Run(g, 10);
            foreach (var a in g.Pcs) Assert.IsFalse(members.Exists(m => m.Def.Name == a.Name), "đồng đội không hiện thân thêm lần nữa");
            g.Disband(); Assert.AreEqual(0, g.Allies.Count);
        }

        [Test]
        public void LapDoiChiLayNguoiOnline()
        {
            var g = NewGame(AT21); g.C.Lvl = 50; Run(g, 5);
            g.Chat("pt");
            Assert.Greater(g.Allies.Count, 0);
            foreach (var a in g.Allies) Assert.IsTrue(g.Gh.Exists(x => x.Def.Name == a.Name && x.On), a.Name + " phải đang online");
        }

        [Test]
        public void KieuGoVaGia()
        {
            var r = new Rng(5); Func<double> f = r.Next;
            Assert.AreEqual("anh em oi khong", GiangHoTalk.Style("Anh em ơi không", 1, () => 0.99));
            Assert.AreEqual("Đi thôi", GiangHoTalk.Style("đi thôi", 0, f));
            StringAssert.DoesNotContain("không", GiangHoTalk.Style("tôi không biết", 2, () => 0.1));
            Assert.AreEqual("3 vàng", GiangHoTalk.Price(3 * Economy.DONG_PER_VANG, 0));
            Assert.AreEqual("80b", GiangHoTalk.Price(80 * Economy.DONG_PER_BAC, 1));
            Assert.IsFalse(GiangHoTalk.Clean("đồ bắc kỳ"));
            Assert.IsTrue(GiangHoTalk.Clean("lag vl"));
            Assert.IsTrue(GiangHoTalk.Clean("con quái lớn quá"));
        }

        /* ---------------- Vòng 8: hảo hữu, xếp hạng, cây của bot, bot hôi trái ---------------- */

        [Test]
        public void KetBanTheoThanThien()
        {
            var g = NewGame(AT21); Run(g, 5);
            var on = g.Gh.FindAll(x => x.On); Assert.Greater(on.Count, 10);
            var friend = on[0]; var foe = on[1]; friend.S.Fr = 60; foe.S.Fr = -50;
            Assert.IsTrue(g.PalAdd(friend.Def.Id)); Assert.IsTrue(g.PalAdd(foe.Def.Id));
            StringAssert.Contains("chờ", g.PalAskWhy(friend.Def.Id), "đã mời thì chờ trả lời");
            var logs = Run(g, 15);
            Assert.IsTrue(Game.IsPal(friend), "thân thiện cao thì nhận lời"); Assert.IsFalse(Game.IsPal(foe), "đang thù thì từ chối");
            Assert.IsTrue(logs.Exists(l => l.Tone == "mat" && l.Text.StartsWith(friend.Def.Name + ": ")), "bot trả lời trên kênh Mật");
            StringAssert.Contains("từ chối", g.PalAskWhy(foe.Def.Id), "bị từ chối thì chưa mời lại được");
            var off = g.Gh.Find(x => !x.On); if (off != null) StringAssert.Contains("không online", g.PalAskWhy(off.Def.Id));
            Assert.AreEqual(1, g.Pals().Count); Assert.AreEqual(friend, g.Pals()[0]);
            var rec = g.GhRecent(); Assert.IsTrue(rec.Contains(friend) && rec.Contains(foe), "người vừa mời kết bạn vào tab Gần đây");
            // Lưu: hảo hữu, Gần đây đi theo save; trường dị dạng thì bỏ riêng trường đó
            var js = Newtonsoft.Json.Linq.JObject.Parse(SaveFile.Serialize(g.C));
            int fi = g.C.Gh.Bots.FindIndex(b => b.Id == friend.Def.Id), xi = g.C.Gh.Bots.FindIndex(b => b.Id == foe.Def.Id);
            ((Newtonsoft.Json.Linq.JObject)js["gh"]["bots"][xi])["met"] = "x";
            var c2 = SaveFile.Parse(js.ToString(), AT21);
            Assert.AreEqual(100, c2.Gh.Bots.Count); Assert.Greater(c2.Gh.Bots[fi].Pal, 0); Assert.AreEqual(0, c2.Gh.Bots[xi].Met);
            g.PalRemove(friend.Def.Id); Assert.IsFalse(Game.IsPal(friend));
        }

        [Test]
        public void HaoHuuDuocMoiVaoDoi()
        {
            var g = NewGame(AT21); Run(g, 5);
            var x = g.Gh.Find(b => b.On && !b.Stall && b.Act != "phoban"); Assert.IsNotNull(x);
            double fr = x.S.Fr;
            Assert.IsNull(g.GhInviteWhy(x.Def.Id)); Assert.IsTrue(g.GhInvite(x.Def.Id));
            Assert.AreEqual(1, g.Allies.Count); Assert.AreEqual(x.Def.Name, g.Allies[0].Name);
            Assert.AreEqual(fr + GiangHo.FR_PARTY, x.S.Fr, 1e-9, "vào đội cộng thân thiện"); Assert.AreEqual("tổ đội", x.S.MetWhy);
            StringAssert.Contains("trong đội", g.GhInviteWhy(x.Def.Id));
        }

        [Test]
        public void XepHangGopNguoiChoiVoiBot()
        {
            var g = NewGame(AT21); Run(g, 1);
            foreach (var kind in Game.RANKS)
            {
                var rows = g.GhRank(kind, out var me);
                Assert.IsTrue(me.Me && me.Name == g.C.Name, kind);
                if (kind != "pk") { Assert.AreEqual(GiangHo.RANK_TOP, rows.Count, kind); Assert.Greater(me.Rank, 0, kind); }
                for (int i = 1; i < rows.Count; i++) { Assert.GreaterOrEqual(rows[i - 1].Val, rows[i].Val, kind); Assert.AreEqual(i + 1, rows[i].Rank, kind); }
                if (kind == "power") foreach (var r in rows) Assert.Greater(r.Val, 0, "lực chiến của " + r.Name);
                if (kind == "pk") { foreach (var r in rows) Assert.Greater(r.Val, 0, "bảng PK bỏ người 0 điểm"); Assert.AreEqual(0, me.Rank, "chưa có điểm PK thì chưa có hạng"); }
            }
            Assert.Greater(g.GhRank("pk", out _).Count, 0, "bot Đồ sát có điểm PK sẵn");
            g.C.Lvl = 125; var top = g.GhRank("lvl", out var me2); Assert.AreEqual(1, me2.Rank); Assert.IsTrue(top[0].Me);
        }

        [Test]
        public void BotTrongCayTrongThanh()
        {
            var g = NewGame(AT21); g.Enter(World.HOME); g.GhViewCap = 12;
            int maxTrees = 0;
            for (int i = 0; i < 20 * 900 && g.GhTrees.Count == 0; i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.Greater(g.GhTrees.Count, 0, "bot dạo thành phải có lúc trồng cây");
            for (int i = 0; i < 20 * 300; i++) { g.Tick(0.05); g.Events.Clear(); maxTrees = Math.Max(maxTrees, g.GhTrees.FindAll(t => t.P.Done == 0).Count); }
            Assert.LessOrEqual(maxTrees, GiangHo.TREE_MAX);
            var t0 = g.GhTrees.Count > 0 ? g.GhTrees[0] : null;
            if (t0 != null) { Assert.IsNotNull(g.GhById(t0.Owner)); Assert.AreEqual(g.GhById(t0.Owner).Def.Name, t0.OwnerName); }
            // Vòng 2 của bot ảo thực hơn (giang-ho.md mục 14, G5): cây của bot sống ở tầng thế giới, rời map không mất; chỉ không vẽ ở map khác
            var live = g.GhTrees.FindAll(t => t.P.Done == 0 && t.P.Map == World.HOME);
            g.Enter(FieldFor(40) ?? World.HOME); Run(g, 0.1);
            foreach (var t in live) if (t.P.Done == 0) Assert.IsTrue(g.GhTrees.Contains(t), "rời map thì cây của bot vẫn còn ở tầng thế giới");
        }

        [Test]
        public void HoiTraiCayCuaBotCoTran()
        {
            var g = NewGame(AT21); g.Enter(World.HOME); Run(g, 5);
            var owner = g.Gh.Find(x => x.On); var at = PathFind.NearestFree(g.Map, new Pt(36.5, 37.5));
            var far = PathFind.NearestFree(g.Map, new Pt(at.X + 20, at.Y + 20)); g.Player.X = far.X; g.Player.Y = far.Y;
            var t = new GhTree { P = new PlantT { Kind = "bo_de_vang", Map = g.Map.Def.Id, X = at.X, Y = at.Y, At = g.C.Epoch - 241e3, Roll = -1 }, Owner = owner.Def.Id, OwnerName = owner.Def.Name };
            g.GhTrees.Add(t); Run(g, 0.1);
            var fruits = g.Drops.FindAll(d => d.Owner == owner.Def.Id); Assert.AreEqual(5, fruits.Count, "cây của bot chín thì rụng năm trái");
            double money = g.C.Money, lsk = g.C.LsK;
            g.Player.X = fruits[0].X; g.Player.Y = fruits[0].Y; g.Tick(0.05); g.Events.Clear();
            Assert.IsTrue(g.C.Money > money || g.C.LsK > lsk, "nhặt được trái"); Assert.AreEqual(GiangHo.LOOT_DAY - 1, g.GhLootLeft());
            Assert.AreEqual("bị bạn hôi trái", owner.S.MetWhy);
            // Hết lượt hôi hôm nay: trái nằm yên, báo một lần
            g.C.Mats[GiangHo.K_LOOT] = GiangHo.LOOT_DAY;
            var d2 = g.Drops.Find(d => d.Owner == owner.Def.Id); g.Player.X = d2.X; g.Player.Y = d2.Y;
            var logs = Run(g, 0.5);
            Assert.IsTrue(g.Drops.Contains(d2), "quá trần thì không nhặt"); Assert.AreEqual(1, logs.FindAll(l => l.Text.Contains("đã hôi đủ")).Count);
            // Auto không đi nhặt trái của bot
            g.C.Mats[GiangHo.K_LOOT] = 0; g.Player.X = far.X; g.Player.Y = far.Y;
            // Chủ cây không ra thu thì một lúc sau cây coi như đã thu rồi biến mất
            Run(g, GiangHo.TREE_PICK + 40 + Plants.HARVESTED + 2);
            Assert.IsFalse(g.GhTrees.Contains(t));
        }

        [Test]
        public void BotGiangHoToiHoiTraiCayNguoiChoi()
        {
            var g = NewGame(AT21); var c = g.C; c.Sect = "vodang"; c.Branch = "daogia"; g.Refresh(); g.Enter(World.HOME); g.GhViewCap = 10;
            foreach (var d in Plants.ALL) c.Mats[d.Seed] = 5;
            Run(g, 10);
            var at = PathFind.NearestFree(g.Map, new Pt(36.5, 37.5)); g.Player.X = at.X; g.Player.Y = at.Y;
            Assert.IsTrue(g.Plant("bo_de_vang"), g.PlantWhy("bo_de_vang")); var tree = c.Plants[0];
            Run(g, 1); c.Epoch += Plants.Of("bo_de_vang").Grow * 1000; Run(g, 0.1);
            int fruits = g.Drops.FindAll(d => d.Art == Plants.FRUIT_ART && d.Owner == null).Count; Assert.AreEqual(5, fruits);
            var far = PathFind.NearestFree(g.Map, new Pt(tree.X + 25, tree.Y + 25)); g.Player.X = far.X; g.Player.Y = far.Y;
            var logs = Run(g, Plants.ROB_DELAY + 0.3);
            var robs = g.Pcs.FindAll(a => g.PcRobbing(a));
            Assert.AreEqual(0, g.Robbers.Count, "giang hồ có người online thì kẻ hôi trái là bot giang hồ");
            Assert.IsTrue(robs.Count >= Plants.ROB_MIN && robs.Count <= Plants.ROB_MAX, "số bot hôi trái " + robs.Count);
            Assert.IsTrue(logs.Exists(l => l.Text.Contains(robs[0].Name) && l.Text.Contains("tới hôi trái")), "báo tên người tới hôi");
            foreach (var a in robs) Assert.AreEqual("hôi trái của bạn", g.GhById(g.PcDef(a).Id).S.MetWhy);
            Run(g, 40);
            Assert.AreEqual(0, g.Pcs.FindAll(a => g.PcRobbing(a)).Count, "hôi xong thì thôi");
            int left = g.Drops.FindAll(d => d.Art == Plants.FRUIT_ART && d.Owner == null).Count;
            Assert.IsTrue(left < fruits && left >= fruits - robs.Count, "mỗi bot ôm tối đa một trái, còn " + left);
        }

        /// <summary>Chạy tới khi bot đã chọn hiện thân trên map người chơi rồi đặt người chơi đứng cạnh</summary>
        static Actor BringThis(Game g, Game.GhLive bot)
        {
            for (int i = 0; i < 20 * 30; i++)
            {
                bot.On = true; bot.S.Quit = 0; bot.Act = "luyen"; bot.Stall = false; bot.S.Map = g.Map.Def.Id; bot.ActT = 9999;
                g.Tick(0.05); g.Events.Clear();
                var a = g.Pcs.Find(x => g.PcBotId(x) == bot.Def.Id);
                if (a != null) { Near(g, a); g.Player.Path = new List<Pt>(); return a; }
            }
            Assert.Fail("bot không hiện thân"); return null;
        }

        static void Heal(Game g, Actor a) { g.Player.Hp = g.Player.St.HpMax; a.Hp = a.St.HpMax; }

        [Test]
        public void BotPkNeVungChieu()
        {
            // Bộ não PK (chủ dự án báo 24/12/2026 bot không né chiêu): vùng chiêu của người chơi phủ lên bot đang đánh nhau thì bot có lúc chạy
            // ra (xác suất, phản xạ theo tay nghề), không đứng chịu trận mọi lần
            var g = NewGame(AT21); g.C.Sect = "vodang"; g.C.Branch = "daogia"; g.Refresh(); g.Enter(FieldFor(40) ?? FieldFor(30)); g.GhViewCap = 30;
            // Bot cao cấp có đủ hệ thống (mật tịch khi đã nạp Jx2Books) một đòn hạ người chơi cấp 40 dù hồi đầy mỗi nhịp, rồi nghỉ DoSat.SATED: hạ cấp bot
            var a = BringBot(g, "dosat", out _, 45);
            for (int i = 0; i < 20 * 10 && !g.PcHostile(a); i++) { g.Tick(0.05); g.Events.Clear(); Heal(g, a); Near(g, a); }
            Assert.IsTrue(g.PcHostile(a), "bot Đồ sát lao vào đánh");
            var sd = Skills.Of("vodang", "daogia")[0]; int dodged = 0, n = 16;
            for (int k = 0; k < n; k++)
            {
                // Bot hạ được người chơi hay thấy bất lợi bỏ chạy thì thôi giao chiến một lúc (DoSat.SATED, DoSat.BACK): chờ nó giao chiến lại mới phủ vùng
                for (int i = 0; i < 20 * 60 && !g.PcHostile(a); i++) { g.Tick(0.05); g.Events.Clear(); Heal(g, a); Near(g, a); }
                Assert.IsTrue(g.PcHostile(a), "bot Đồ sát giao chiến lại");
                // Đang ra đòn thì không né được: chờ bot dứt đòn rồi mới phủ vùng
                for (int i = 0; i < 40 && a.State == "cast"; i++) { g.Tick(0.05); g.Events.Clear(); Heal(g, a); }
                double cx = a.X, cy = a.Y; bool left = false;
                g.Zones.Add(new Zone { Id = 1e9 + k, X = cx, Y = cy, R = 1.3, T = 0, Dur = 2, Every = 0.5, Next = 0.1, Owner = g.Player.Id, Skill = sd, Coef = 0.01, Friendly = true });
                for (int i = 0; i < 20 && !left; i++) { g.Tick(0.05); g.Events.Clear(); Heal(g, a); left = Math.Sqrt((a.X - cx) * (a.X - cx) + (a.Y - cy) * (a.Y - cy)) > 1.3 + a.R; }
                if (left) dodged++;
                // Giãn một giây giữa hai lần phủ vùng như người chơi thật (né xong phải chờ PK_DODGE_CD mới né tiếp)
                g.Zones.Clear(); Near(g, a); for (int i = 0; i < 20; i++) { g.Tick(0.05); g.Events.Clear(); Heal(g, a); }
            }
            Assert.GreaterOrEqual(dodged, 6, $"bot Đồ sát né vùng chiêu {dodged}/{n} lần");
            Assert.Less(dodged, n, "có lúc chịu trận, không né trúng mọi lần");
        }

        [Test]
        public void BotPkLuotApSat()
        {
            // Người chơi giãn ra ngoài tầm đánh thì bot cận chiến có chiêu lướt, xung kích dùng nó để áp sát (trước 24/12/2026 bot bỏ hẳn chiêu lướt)
            var g = NewGame(AT21); g.C.Lvl = 60; g.C.Sect = "vodang"; g.C.Branch = "daogia"; g.Refresh(); g.Enter(FieldFor(40) ?? FieldFor(30)); g.GhViewCap = 30;
            if (g.Gh.Count == 0) { g.Tick(0.05); g.Events.Clear(); }
            var dashes = new HashSet<string>();
            bool Fit(Game.GhLive b)
            {
                if (b.S.Lvl < 20 || b.S.Lvl > 60 || Skills.Basic(b.Def.Sect, b.Def.Branch) is not SkillDef bs || bs.Range > 3) return false;
                return Skills.Of(b.Def.Sect, b.Def.Branch).Exists(s => s.Kind == "dash" && s.Range >= GiangHo.PK_DASH_MIN && s.Unlock <= b.S.Lvl);
            }
            var bot = g.Gh.Find(Fit); Assert.IsNotNull(bot, "dàn bot phải có người cận chiến có chiêu lướt");
            foreach (var s in Skills.Of(bot.Def.Sect, bot.Def.Branch)) if (s.Kind == "dash") dashes.Add(s.Id);
            var a = BringThis(g, bot);
            // Người chơi Đồ sát đánh trước (vùng chiêu phủ lên bot) để bot đánh trả
            g.SetPkMode("dosat"); g.Tick(0.05); g.Events.Clear(); Assert.IsTrue(g.Mobs.Contains(a), "Đồ sát đánh được bot");
            g.Zones.Add(new Zone { Id = 1e9, X = a.X, Y = a.Y, R = 2, T = 0, Dur = 1, Every = 0.25, Next = 0, Owner = g.Player.Id, Skill = Skills.Of("vodang", "daogia")[0], Coef = 0.2, Friendly = true });
            for (int i = 0; i < 20 * 3 && !g.PcHostile(a); i++) { g.Tick(0.05); g.Events.Clear(); Heal(g, a); }
            Assert.IsTrue(g.PcHostile(a), "bị đánh thì bot đánh trả");
            g.Zones.Clear(); int used = 0, n0 = g.AllyCastN(a, out _);
            // Đặt người chơi cách bot khoảng 5 ô, đường thẳng thông; giữ khoảng đó tới khi bot ra đòn mới, vì bot đang dở động tác hay đang
            // nghĩ (PcState.Think, sau mỗi đòn) thì đi bộ áp sát, chỉ chọn chiêu lướt khi tới lượt quyết định mà người chơi còn ở xa (luật
            // giãn cách xuất chiêu 25/12/2026 đổi nhịp ra đòn của bot, nên đặt một lần mỗi 2 giây không còn trúng lúc bot quyết định)
            void Place()
            {
                for (int j = 0; j < 12; j++)
                {
                    double an = j * 0.52, x = a.X + Math.Cos(an) * 5, y = a.Y + Math.Sin(an) * 5;
                    var at = PathFind.NearestFree(g.Map, new Pt(x, y)); if (at == null || !PathFind.ClearLine(g.Map, new Pt(a.X, a.Y), at, 0.05)) continue;
                    g.Player.X = at.X; g.Player.Y = at.Y; g.Player.Path = new List<Pt>(); break;
                }
            }
            for (int k = 0; k < 12 && used == 0; k++)
            {
                for (int i = 0; i < 40 && used == 0; i++)
                {
                    if (a.State != "cast") Place();
                    g.Tick(0.05); g.Events.Clear(); Heal(g, a); g.Order = null;
                    int n1 = g.AllyCastN(a, out var id); if (n1 != n0) { n0 = n1; if (id != null && dashes.Contains(id)) used++; }
                }
            }
            Assert.Greater(used, 0, $"bot {bot.Def.Sect}/{bot.Def.Branch} cấp {bot.S.Lvl} dùng chiêu lướt để áp sát");
        }
    }
}
