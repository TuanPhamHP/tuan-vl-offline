// Hội thoại giang hồ có mạch (docs/thiet-ke/giang-ho-hoi-thoai.md mục 5.7): kho câu hợp lệ, bot giữ tính cách, lời đáp cùng chủ đề và đúng
// lượt, cặp phái thù thì giọng cà khịa, không lặp câu gần nhau, không quá trần mỗi phút, cảnh nhiều lượt diễn đủ, sự kiện thật gắn chủ đề.
// Đặt biến môi trường LK_GH_DUMP=<tệp> thì ghi một giờ kênh Thế giới lúc 21 giờ ra tệp đó để đọc.
using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class GiangHoThoaiTests
    {
        // SIM_EPOCH là 8 giờ sáng thứ năm theo GMT+7
        const double H = 3600e3, AT21 = Economy.SIM_EPOCH + 13 * H, AT2 = Economy.SIM_EPOCH + 18 * H;

        static Game NewGame(double epoch, double seed = 3)
        {
            var c = Chars.NewChar("Thiếu hiệp", new NewLook { Gender = "nam" }, BotConfig.DefaultBot(), epoch);
            c.Lvl = 40; var g = new Game(c, seed) { GhOn = true, GhTraceOn = true }; return g;
        }

        static void Run(Game g, double secs)
        {
            for (int i = 0, n = (int)(secs / 0.05); i < n; i++) { g.Tick(0.05); g.Events.Clear(); }
        }

        static Game peak;
        /// <summary>Một giờ cao điểm (21 giờ ngày thường), chạy một lần cho mọi test đọc nhật ký hội thoại</summary>
        static Game Peak()
        {
            if (peak != null) return peak;
            peak = NewGame(AT21); Run(peak, 3600);
            var dump = Environment.GetEnvironmentVariable("LK_GH_DUMP");
            if (!string.IsNullOrEmpty(dump))
            {
                var lines = new List<string>();
                foreach (var r in peak.GhTrace)
                {
                    if (r.Chan != "tg" && r.Chan != "ht") continue;
                    var who = r.Bot == null ? "[Hệ thống]" : GiangHo.Of(r.Bot).Name + " (" + Skills.SECTS[r.Sect].Name + ", " + r.Tinh + ")";
                    lines.Add($"{TimeSpan.FromSeconds(r.At):mm\\:ss} #{r.Idx} ^{r.Parent} [{r.Topic}/{r.Act}/{r.Kind}{(r.Scene != null ? "/" + r.Scene : "")}{(r.Choc ? "/choc" : "")}] {who}: {r.Text}");
                }
                System.IO.File.WriteAllLines(dump, lines);
            }
            return peak;
        }

        static List<GhTraceRow> Tg(Game g) => g.GhTrace.FindAll(r => r.Chan == "tg" && r.Bot != null);

        [Test]
        public void KhoCauHopLe()
        {
            var errs = GiangHoThoai.Check();
            Assert.IsEmpty(errs, string.Join("\n", errs));
            Assert.AreEqual(22, GiangHoThoaiGen.CHUDE.Count, "21 chủ đề cộng nhóm chung");
            int n = 0;
            foreach (var box in new[] { GiangHoThoaiGen.CHUDE, GiangHoThoaiGen.PHAI, GiangHoThoaiGen.CAP, GiangHoThoaiGen.TINH })
                foreach (var a in box.Values) foreach (var l in a.Values) n += l.Length;
            foreach (var c in GiangHoThoaiGen.CANH) n += c.Loi.Length;
            Assert.Greater(n, 1400, "kho câu phải nhiều");
            Assert.Greater(GiangHoThoaiGen.CANH.Length, 60, "nhiều cảnh nhiều lượt");
            // Mỗi tính cách có ít nhất ba bot, có câu riêng cho lúc vào game
            var per = new Dictionary<string, int>();
            foreach (var d in GiangHo.ALL) { var t = GiangHoThoai.TinhOf(d).Id; per.TryGetValue(t, out int k); per[t] = k + 1; }
            TestContext.WriteLine("số bot theo tính cách: " + string.Join(", ", per.OrderBy(kv => kv.Key).Select(kv => kv.Key + " " + kv.Value)));
            foreach (var t in GiangHoThoai.TINH)
            {
                Assert.GreaterOrEqual(per.TryGetValue(t.Id, out int k) ? k : 0, 3, "tính cách " + t.Id + " cần ít nhất ba bot");
                Assert.IsTrue(GiangHoThoaiGen.TINH[t.Id].ContainsKey("on"), t.Id);
            }
            // Mọi cảnh đều có đủ bot trong dàn 100 người cho từng vai có điều kiện
            // (trừ cảnh cần phái, nhánh tạm đóng: không bot nào mang, cảnh đó không được chọn)
            foreach (var c in GiangHoThoaiGen.CANH)
                foreach (char r in c.Roles)
                    if (!(c.Sect.TryGetValue(r, out var cs) && Skills.Closed(cs)) && !(c.Branch.TryGetValue(r, out var cb) && Skills.Closed(null, cb)))
                    Assert.IsTrue(GiangHo.ALL.Exists(d => (!c.Sect.TryGetValue(r, out var s) || d.Sect == s) && (!c.Branch.TryGetValue(r, out var b) || d.Branch == b)
                        && (!c.Tinh.TryGetValue(r, out var ts) || Array.IndexOf(ts, GiangHoThoai.TinhOf(d).Id) >= 0)), $"cảnh {c.Id}: không bot nào đóng được vai {r}");
        }

        [Test]
        public void MaTranQuanHeDoiXung()
        {
            var S = GiangHoThoai.SECTS; Assert.AreEqual(10, S.Length);
            foreach (var a in S) foreach (var b in S) Assert.AreEqual(GiangHoThoai.RelSect(a, b), GiangHoThoai.RelSect(b, a), a + "/" + b);
            Assert.AreEqual('T', GiangHoThoai.RelSect("conlon", "minhgiao"));
            Assert.AreEqual('G', GiangHoThoai.RelSect("thieulam", "vodang"));
            Assert.AreEqual('H', GiangHoThoai.RelSect("thieulam", "caibang"));
            Assert.AreEqual('T', GiangHoThoai.RelSect("duonggia", "thuyyen"));
            // Cái Bang Tĩnh Y với Ô Y ganh nhau, cùng nhánh là đồng môn
            Assert.AreEqual('G', GiangHoThoai.Rel("caibang", "jx11", "caibang", "jx12"));
            Assert.AreEqual('D', GiangHoThoai.Rel("caibang", "jx11", "caibang", "jx11"));
        }

        [Test]
        public void BotGiuTinhCach()
        {
            foreach (var d in GiangHo.ALL) Assert.AreSame(GiangHoThoai.TinhOf(d), GiangHoThoai.TinhOf(d), "tính cách cố định");
            Assert.AreEqual("gamo", GiangHoThoai.TinhOf(GiangHo.ALL.Find(d => d.Name == "Đường Môn Lạc Đường")).Id);
            var g = Peak(); var rows = g.GhTrace.FindAll(r => r.Bot != null && r.LineTinh != null);
            Assert.Greater(rows.Count, 40, "phải có nhiều câu riêng của tính cách");
            var spoke = new HashSet<string>();
            foreach (var r in rows)
            {
                Assert.Contains(r.Tinh, r.LineTinh.Split(','), $"{GiangHo.Of(r.Bot).Name} ({r.Tinh}) nói câu của {r.LineTinh}: {r.Text}");
                spoke.Add(r.Tinh);
            }
            Assert.GreaterOrEqual(spoke.Count, 9, "đa số tính cách phải lên tiếng bằng giọng riêng");
        }

        [Test]
        public void CauDapCungChuDe()
        {
            var g = Peak(); var tr = g.GhTrace; int replies = 0, hoi = 0, cai = 0;
            foreach (var r in tr)
            {
                if (r.Parent < 0 || r.Topic == null) continue;
                var p = tr[r.Parent]; if (p.Topic == null) continue;
                Assert.AreEqual(p.Topic, r.Topic, $"đáp lạc chủ đề: \"{p.Text}\" → \"{r.Text}\"");
                replies++;
                if (r.Kind == "canh") continue;
                if (p.Act == "hoi" && p.Bot != null) { Assert.Contains(r.Act, new[] { "dap", "khia" }, "câu hỏi phải được trả lời: " + r.Text); hoi++; }
                if ((p.Act == "khia" || p.Act == "cai") && r.Bot == p.To) { Assert.Contains(r.Act, new[] { "cai", "chot" }, "bị chọc thì cãi: " + r.Text); cai++; }
            }
            Assert.Greater(replies, 100, "phải có nhiều lời đáp"); Assert.Greater(hoi, 5, "câu hỏi có người đáp"); Assert.Greater(cai, 5, "có người cãi lại");
            // Mạch kênh: nhiều câu tự nói nói tiếp chủ đề vừa nói
            var spont = tr.FindAll(r => r.Spont && r.Chan == "tg"); int keep = 0;
            for (int i = 1; i < spont.Count; i++) if (spont[i].Topic == spont[i - 1].Topic) keep++;
            Assert.Greater(keep, spont.Count / 5, "câu tự nói phải hay nói tiếp chủ đề đang sống");
        }

        [Test]
        public void PhaiThuThiCaKhia()
        {
            var g = NewGame(AT21); Run(g, 1);
            double KhiaRate(char want, out double choc)
            {
                int n = 0, k = 0, c = 0;
                foreach (var a in g.Gh) foreach (var b in g.Gh)
                {
                    if (a == b || GiangHoThoai.Rel(a.Def, b.Def) != want) continue;
                    for (int i = 0; i < 4; i++) { var r = g.GhDecideFor(a, b); n++; if (r.act == "khia") { k++; if (r.choc) c++; } }
                }
                choc = k == 0 ? 0 : (double)c / k; return (double)k / Math.Max(1, n);
            }
            double t = KhiaRate('T', out double chocT), gg = KhiaRate('G', out double chocG), m = KhiaRate('M', out double chocM), h = KhiaRate('H', out double chocH);
            TestContext.WriteLine($"cà khịa: thù {t:0.00} (chọc phái {chocT:0.00}), ganh {gg:0.00} ({chocG:0.00}), đồng minh {m:0.00}, huynh đệ {h:0.00}");
            Assert.Greater(t, m + 0.3, "phái thù cà khịa nhiều hơn hẳn đồng minh"); Assert.Greater(t, h + 0.35);
            Assert.Greater(gg, m + 0.2, "phái ganh cà khịa nhiều hơn đồng minh");
            Assert.Greater(chocT, 0.5, "phái thù chọc thẳng vào phái người kia"); Assert.AreEqual(0, chocM); Assert.AreEqual(0, chocH);
            // Trong một giờ chạy thật: câu chọc phái chủ yếu giữa phái thù, ganh
            var tr = Peak().GhTrace; int choc = 0, hot = 0;
            foreach (var r in tr)
            {
                if (!r.Choc || r.Parent < 0 || r.Kind == "benh") continue; var p = tr[r.Parent]; if (p.Bot == null) continue;
                choc++; char rel = GiangHoThoai.Rel(r.Sect, r.Branch, p.Sect, p.Branch); if (rel == 'T' || rel == 'G') hot++;
            }
            Assert.Greater(choc, 3, "phải có câu chọc phái"); Assert.GreaterOrEqual(hot, choc * 0.75, "chọc phái chủ yếu giữa phái thù, ganh");
        }

        [Test]
        public void KhongLapCauGanNhau()
        {
            var tg = Tg(Peak()); var seen = new Queue<string>();
            foreach (var r in tg)
            {
                if (r.Text.StartsWith("*")) continue;
                Assert.IsTrue(GiangHoTalk.Clean(r.Text), r.Text);
                Assert.IsFalse(r.Text.Contains("{") || r.Text.Contains("|") || r.Text.Contains("["), "mẫu chưa điền hết: " + r.Text);
                var k = ChatCmd.Fold(r.Text);
                Assert.IsFalse(seen.Contains(k), "lặp câu: " + r.Text);
                seen.Enqueue(k); if (seen.Count > 120) seen.Dequeue();
            }
            // Không diễn lại một cảnh trong SCENE_RECENT cảnh gần nhất
            var scenes = new List<string>();
            foreach (var r in tg) if (r.Scene != null && (scenes.Count == 0 || scenes[scenes.Count - 1] != r.Scene)) scenes.Add(r.Scene);
            int win = Math.Min(GiangHoThoai.SCENE_RECENT, GiangHoThoaiGen.CANH.Length / 2);
            for (int i = 0; i < scenes.Count; i++)
                for (int j = Math.Max(0, i - win + 1); j < i; j++) Assert.AreNotEqual(scenes[i], scenes[j], "diễn lại cảnh " + scenes[i]);
        }

        [Test]
        public void KhongSpamQuaNhip()
        {
            var tg = Tg(Peak());
            int maxWin = 0;
            for (int i = 0; i < tg.Count; i++)
            {
                int n = 0; for (int j = i; j >= 0 && tg[j].At > tg[i].At - 60 + 1e-6; j--) n++;
                maxWin = Math.Max(maxWin, n);
            }
            double perMin = tg.Count / 60.0;
            TestContext.WriteLine($"kênh Thế giới: {tg.Count} câu trong 60 phút ({perMin:0.0} câu mỗi phút), nhiều nhất {maxWin} câu trong 60 giây");
            Assert.LessOrEqual(maxWin, GiangHoThoai.CAP_HARD, "không quá trần mỗi phút");
            Assert.Greater(perMin, 4, "cao điểm phải đông vui"); Assert.Less(perMin, 18);
            // Một bot tự nói cách nhau ít nhất SELF_CD giây, và không nói quá 8 câu trong một phút
            var last = new Dictionary<string, double>(); var byBot = new Dictionary<string, List<double>>();
            foreach (var r in tg)
            {
                if (!byBot.TryGetValue(r.Bot, out var l)) byBot[r.Bot] = l = new List<double>(); l.Add(r.At);
                if (!r.Spont) continue;
                if (last.TryGetValue(r.Bot, out var t0)) Assert.GreaterOrEqual(r.At - t0, GiangHoThoai.SELF_CD - 0.2, GiangHo.Of(r.Bot).Name + " tự nói dồn dập");
                last[r.Bot] = r.At;
            }
            foreach (var kv in byBot)
                for (int i = 0; i < kv.Value.Count; i++)
                {
                    int n = 0; for (int j = i; j >= 0 && kv.Value[j] > kv.Value[i] - 60; j--) n++;
                    Assert.LessOrEqual(n, 8, GiangHo.Of(kv.Key).Name + " nói quá nhiều trong một phút");
                }
        }

        [Test]
        public void CanhNhieuLuotDienDu()
        {
            var tg = Tg(Peak()); var full = 0; var ids = new HashSet<string>();
            var byScene = new List<List<GhTraceRow>>();
            foreach (var r in tg)
            {
                if (r.Scene == null) continue;
                if (byScene.Count == 0 || byScene[byScene.Count - 1][0].Scene != r.Scene) byScene.Add(new List<GhTraceRow>());
                byScene[byScene.Count - 1].Add(r);
            }
            foreach (var s in byScene)
            {
                var def = Array.Find(GiangHoThoaiGen.CANH, c => c.Id == s[0].Scene); ids.Add(def.Id);
                if (s.Count != def.Loi.Length) continue;
                var who = new HashSet<string>(); foreach (var r in s) who.Add(r.Bot);
                Assert.GreaterOrEqual(who.Count, 2, "cảnh có ít nhất hai người: " + def.Id);
                for (int i = 1; i < s.Count; i++) Assert.Greater(s[i].At, s[i - 1].At, "câu của cảnh theo thứ tự");
                // Vai có điều kiện phái thì người đóng đúng phái
                for (int i = 0; i < s.Count; i++) if (def.Sect.TryGetValue(def.Loi[i].Role, out var sect)) Assert.AreEqual(sect, s[i].Sect, def.Id);
                full++;
            }
            TestContext.WriteLine($"{byScene.Count} cảnh, {full} cảnh đủ câu, {ids.Count} cảnh khác nhau");
            Assert.Greater(full, 10, "nhiều cảnh nhiều lượt diễn đủ trong một giờ cao điểm");
        }

        [Test]
        public void SuKienNguoiChoiDungChuDe()
        {
            int hit = 0;
            for (int s = 1; s <= 4; s++)
            {
                // Hạt ngẫu nhiên của giang hồ theo giờ thật, nên mỗi lần lệch vài giây
                var g = NewGame(AT21 + s * 7000); g.C.Lvl = 19; Run(g, 5);
                g.GainXp(World.XpNeed(19, g.C.Rebirth) + 1); Run(g, 1);
                var ht = g.GhTrace.FindLast(r => r.Chan == "ht" && r.Text.Contains(g.C.Name) && r.Text.Contains("20"));
                Assert.IsNotNull(ht, "lên cấp 20 có thông báo hệ thống");
                Assert.AreEqual("caycap", ht.Topic);
                Assert.AreEqual("caycap", g.GhTopicOf("tg"), "mạch kênh sang chủ đề cày cấp");
                Run(g, 25);
                foreach (var r in g.GhTrace) if (r.Parent == ht.Idx) { Assert.AreEqual("caycap", r.Topic); Assert.Contains(r.Act, new[] { "ai_ok", "ai_khia" }); hit++; }
            }
            Assert.Greater(hit, 0, "bot chúc hay cà khịa người chơi lên cấp");
            // Người chơi gõ chuyện đập đồ, nhắc tên phái: bot đáp đúng chủ đề
            var g2 = NewGame(AT21, 7); Run(g2, 5);
            int n0 = g2.GhTrace.Count; g2.Chat("đập đồ tạch hoài, chán quá"); Run(g2, 15);
            Assert.IsTrue(g2.GhTrace.Skip(n0).Any(r => r.Bot != null && r.Topic == "cuonghoa"), "đáp chuyện cường hóa");
            // Lời đáp tính cả thời gian gõ theo tốc độ gõ của bot (câu dài, bot gõ chậm có thể quá 15 giây), nên chờ 25 giây
            n0 = g2.GhTrace.Count; g2.Chat("minh giáo là mạnh nhất"); Run(g2, 25);
            Assert.IsTrue(g2.GhTrace.Skip(n0).Any(r => r.Bot != null && r.Topic == "phai" && r.Kind == "phai"), "nhắc tên phái thì có người phái đó tự hào hay người phái khác chọc");
        }

        [Test]
        public void BanDemMoiCoChuyenBanDem()
        {
            Assert.IsFalse(Tg(Peak()).Exists(r => r.Topic == "dem"), "21 giờ chưa phải ban đêm");
            var g = NewGame(AT2); Run(g, 1800);
            Assert.IsTrue(Tg(g).Exists(r => r.Topic == "dem"), "2 giờ sáng có chuyện cú đêm");
        }
    }
}
