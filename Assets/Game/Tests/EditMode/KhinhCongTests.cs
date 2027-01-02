// Khinh công (võ công căn bản JX2, Core/Sim/Game.Leap.cs, chủ dự án 23/12/2026): mọi nhân vật nhảy tới điểm trong tầm QG_RANGE theo số
// đo trong GameServer JX2 (đứng yên QG_RISE, bay đều QG_SPEED ô mỗi giây, cứng người sau khi dừng; 10 ô hết 32 khung), giãn cách QG_CD
// tính từ lúc rảnh tay; không theo tốc đánh, làm chậm, giảm hồi chiêu; chỉ bị khóa bởi choáng (ngủ, loạn, tê liệt), trói (định thân) và
// phong tỏa khinh công; dừng ở chỗ trống trước ô chặn; giữa không trung không ra chiêu, chiêu bấm lúc đó chờ đáp đất; không ngắt chiêu
// đang ra (kể cả niệm ấn), bấm lúc đó thì chờ chiêu xong rồi nhảy.
using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class KhinhCongTests
    {
        const double DT = 0.05;
        static void Run(Game g, double sec) { for (int i = 0; i < Math.Round(sec / DT); i++) { g.Tick(DT); g.Events.Clear(); } }
        static Game New()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.Mobs.Clear(); g.Events.Clear(); return g;
        }
        static bool Free(Game g, double x, double y)
        {
            int n = (int)g.Map.N, i = (int)Math.Floor(x), j = (int)Math.Floor(y);
            return i >= 0 && j >= 0 && i < n && j < n && g.Map.Block[j * n + i] == 0;
        }
        /// <summary>Hướng (góc) thông thoáng ít nhất d ô tính từ chỗ người chơi đứng</summary>
        static double Open(Game g, double d)
        {
            var p = g.Player;
            for (int k = 0; k < 32; k++)
            {
                double a = k * Math.PI / 16; bool ok = true;
                for (double s = 0; s <= d && ok; s += 0.05) ok = Free(g, p.X + Math.Cos(a) * s, p.Y + Math.Sin(a) * s);
                if (ok) return a;
            }
            Assert.Fail("không có hướng thông thoáng " + d + " ô"); return 0;
        }
        /// <summary>Số nhịp tới khi rảnh tay (hết trạng thái "leap")</summary>
        static int Ticks(Game g) { int n = 0; while (g.Player.State == "leap" && n < 400) { g.Tick(DT); g.Events.Clear(); n++; } return n; }
        /// <summary>Thời gian cả cú nhảy quãng d ô theo số đo: đứng yên, bay, cứng người</summary>
        static double Dur(double d, bool wall = false) => Skills.QG_RISE + d / Skills.QG_SPEED + (wall ? Skills.QG_STIFF_WALL : d < Skills.QG_SHORT ? Skills.QG_STIFF_SHORT : Skills.QG_STIFF);
        static int TicksOf(double sec) => (int)Math.Ceiling(sec / DT - 1e-9);
        static Buff Bad(Action<Buff> set) { var b = new Buff { Id = "thu", Name = "Thử", T = 5, Dur = 5, Good = false }; set(b); return b; }
        /// <summary>
        /// Thử võ công (Game.StartTest: không tốn nội lực) nhánh có một chiêu JX2 loại kind dùng được ngay (không tốn tụ khí, không vận,
        /// không ngồi tấu, múa, giữ tay, không cần ngựa); bỏ hình nhân
        /// </summary>
        static string Learn(Game g, string kind, bool chant = false)
        {
            foreach (var s in Skills.SKILLS)
            {
                // chiêu con ẩn (nhánh "_dt": hào quang, đòn kết, mũi con) không phải chiêu người chơi học
                if (s.Kind != kind || !s.Max.HasValue || s.Branch == null || s.Branch.EndsWith("_dt") || s.Book || s.Qi.HasValue || s.Gather || s.Sit || s.Dance || s.Hold || s.Trap || s.Horse == 2) continue;
                if (s.Beats != null || (s.Impact.HasValue && s.Impact.Value < 1) != chant) continue;
                g.StartTest(s.Sect, s.Branch); g.Mobs.Clear(); g.Events.Clear(); return s.Id;
            }
            Assert.Fail("không có chiêu " + kind); return null;
        }

        [Test]
        public void NhayToiDiemDungThoiGianRoiDapDat()
        {
            var g = New(); var p = g.Player; double a = Open(g, 7), x0 = p.X, y0 = p.Y;
            double tx = x0 + Math.Cos(a) * 6, ty = y0 + Math.Sin(a) * 6;
            Assert.AreEqual("ok", g.CanLeap());
            Assert.AreEqual("ok", g.LeapTo(tx, ty));
            Assert.AreEqual("leap", p.State); Assert.IsNotNull(g.Leap);
            int n = 0; bool still = true, reached = false;
            while (p.State == "leap" && n < 200)
            {
                g.Tick(DT); g.Events.Clear(); n++;
                // Cất cánh đứng yên QG_RISE giây; tới mốc dừng thì đã ở điểm đáp, phần còn lại đứng yên
                if (n * DT < Skills.QG_RISE - 1e-9) still &= p.X == x0 && p.Y == y0;
                if (!reached && n * DT >= Skills.QG_RISE + 6 / Skills.QG_SPEED - 1e-9) { reached = true; Assert.AreEqual(tx, p.X, 1e-6); Assert.AreEqual(ty, p.Y, 1e-6); }
            }
            Assert.IsTrue(still, "cất cánh đứng yên"); Assert.IsTrue(reached);
            Assert.AreEqual(TicksOf(Dur(6)), n, "cả cú nhảy theo số đo");
            Assert.AreEqual("idle", p.State); Assert.IsNull(g.Leap);
            Assert.AreEqual(tx, p.X, 1e-6); Assert.AreEqual(ty, p.Y, 1e-6);
            Assert.AreEqual("cd", g.CanLeap(), "giãn cách tính từ lúc rảnh tay: vừa đáp xong bấm là bị bỏ");
            Assert.AreEqual("cd", g.LeapTo(p.X + 1, p.Y));
            Run(g, Skills.QG_CD + DT);
            Assert.AreEqual("ok", g.CanLeap(), "hết giãn cách thì nhảy tiếp được");
        }

        [Test]
        public void MuoiODungBaMuoiHaiKhungNhuDoTrongJx2()
        {
            Assert.AreEqual(32 / 18.0, Dur(Skills.QG_RANGE), 1e-9, "600 điểm: rảnh ở khung 32");
            Assert.AreEqual(22 / 18.0, Dur(5), 1e-9, "300 điểm: rảnh ở khung 22");
            Assert.AreEqual(15 / 18.0, Dur(2), 1e-9, "120 điểm: rảnh ở khung 15");
        }

        [Test]
        public void XaHonTamThiKeoVeDungTam()
        {
            var g = New(); var p = g.Player; double a = Open(g, Skills.QG_RANGE + 0.5), x0 = p.X, y0 = p.Y;
            Assert.AreEqual("ok", g.LeapTo(x0 + Math.Cos(a) * 30, y0 + Math.Sin(a) * 30));
            Assert.AreEqual(TicksOf(Dur(Skills.QG_RANGE)), Ticks(g), "bấm xa hơn tầm: thời gian như nhảy đủ tầm");
            Assert.AreEqual(Skills.QG_RANGE, Math.Sqrt((p.X - x0) * (p.X - x0) + (p.Y - y0) * (p.Y - y0)), 1e-6);
        }

        [Test]
        public void BamTaiChoThiNhayHetTamTheoHuongMat()
        {
            var g = New(); var p = g.Player; double a = Open(g, Skills.QG_RANGE + 0.5), x0 = p.X, y0 = p.Y;
            p.Dir = a;
            Assert.AreEqual("ok", g.LeapTo(x0, y0));
            Ticks(g);
            Assert.AreEqual(x0 + Math.Cos(a) * Skills.QG_RANGE, p.X, 1e-6); Assert.AreEqual(y0 + Math.Sin(a) * Skills.QG_RANGE, p.Y, 1e-6);
        }

        [Test]
        public void KhongTheoTocDanhLamChamHayGiamHoiChieu()
        {
            var g = New(); var p = g.Player; double a = Open(g, 5);
            p.Buffs.Add(new Buff { Id = "nhanh", Name = "Nhanh", T = 30, Dur = 30, Good = true, Haste = 0.5, Speed = 0.5 });
            p.Buffs.Add(Bad(b => { b.Slow = 0.6; b.AtkSlow = 0.5; b.T = b.Dur = 30; }));
            p.St.Cdr = 0.4;
            Assert.AreEqual("ok", g.CanLeap(), "làm chậm không khóa khinh công");
            Assert.AreEqual("ok", g.LeapTo(p.X + Math.Cos(a) * 4, p.Y + Math.Sin(a) * 4));
            Assert.AreEqual(TicksOf(Dur(4)), Ticks(g), "tốc đánh, tốc chạy, làm chậm không đổi thời gian nhảy");
            Assert.AreEqual(Skills.QG_CD, g.Cds[Skills.QG_ID], 1e-9, "giảm hồi chiêu không rút giãn cách");
        }

        [Test]
        public void ChiBiKhoaBoiKhongCheTroiVaPhongToa()
        {
            var g = New(); var p = g.Player;
            foreach (var (why, b) in new[] { ("choáng, ngủ, loạn, tê liệt", Bad(x => x.Stun = true)), ("trói", Bad(x => x.Root = true)), ("phong tỏa khinh công", Bad(x => x.NoQg = true)) })
            {
                p.Buffs.Clear(); p.Buffs.Add(b);
                Assert.AreEqual("lock", g.CanLeap(), why);
                Assert.AreEqual("lock", g.LeapTo(p.X + 3, p.Y), why);
                Assert.AreNotEqual("leap", p.State, why);
            }
            p.Buffs.Clear(); p.Buffs.Add(Bad(x => { x.DefP = -0.3; x.Dps = 5; x.Tick = 0.5; x.AccP = -0.2; }));
            Assert.AreEqual("ok", g.CanLeap(), "giảm phòng, độc, giảm chính xác không khóa khinh công");
        }

        [Test]
        public void DapTruocOChan()
        {
            var g = New(); var p = g.Player; double x0 = p.X, y0 = p.Y;
            // Hướng có ô chặn cách 2 tới 8 ô, đoạn trước đó thông
            for (int k = 0; k < 64; k++)
            {
                double a = k * Math.PI / 32, wall = -1;
                for (double s = 0.05; s <= 8; s += 0.05) if (!Free(g, x0 + Math.Cos(a) * s, y0 + Math.Sin(a) * s)) { wall = s; break; }
                if (wall < 2) continue;
                Assert.AreEqual("ok", g.LeapTo(x0 + Math.Cos(a) * Skills.QG_RANGE, y0 + Math.Sin(a) * Skills.QG_RANGE));
                int n = Ticks(g);
                double d = Math.Sqrt((p.X - x0) * (p.X - x0) + (p.Y - y0) * (p.Y - y0));
                Assert.IsTrue(Free(g, p.X, p.Y), "dừng ở ô trống");
                Assert.LessOrEqual(d, wall + 1e-6, "không nhảy qua ô chặn");
                Assert.Greater(d, wall - 0.2, "dừng sát trước ô chặn");
                Assert.AreEqual(TicksOf(Dur(d, true)), n, "vướng vật cản thì hạ cánh rút ngắn");
                return;
            }
            Assert.Inconclusive("không thấy ô chặn quanh chỗ đứng");
        }

        [Test]
        public void GiuaKhongTrungKhongRaChieuChieuBamThiChoDapDat()
        {
            var g = New(); string id = Learn(g, "buff"); var p = g.Player; double a = Open(g, 5);
            Assert.AreEqual("ok", g.LeapTo(p.X + Math.Cos(a) * 4, p.Y + Math.Sin(a) * 4));
            Run(g, 0.2);
            Assert.AreEqual("busy", g.Cast(id), "đang bay không ra chiêu");
            Assert.AreEqual("busy", g.LeapTo(p.X, p.Y), "đang bay bấm khinh công là bị bỏ");
            g.Use(id); Assert.AreEqual(id, g.Queued, "chiêu bấm giữa không trung xếp hàng");
            Assert.AreEqual("leap", p.State);
            Ticks(g);
            Assert.AreEqual("cast", p.State, "đáp đất xong thì tung chiêu đã xếp hàng");
        }

        [Test]
        public void DangRaDonThiChoDutDonRoiNhay()
        {
            var g = New(); string nova = Learn(g, "nova"); var p = g.Player; double a = Open(g, 5);
            Assert.AreEqual("ok", g.Cast(nova)); Assert.AreEqual("cast", p.State);
            double x0 = p.X, y0 = p.Y;
            Assert.AreEqual("ok", g.LeapTo(x0 + Math.Cos(a) * 4, y0 + Math.Sin(a) * 4), "bấm khinh công giữa đòn thì chờ");
            Assert.AreEqual("cast", p.State, "đòn đang ra không bị cắt");
            int n = 0; while (p.State == "cast" && n < 400) { g.Tick(DT); g.Events.Clear(); n++; }
            Assert.AreEqual("leap", p.State, "dứt đòn thì nhảy ngay");
            Ticks(g);
            Assert.AreEqual(x0 + Math.Cos(a) * 4, p.X, 1e-6); Assert.AreEqual(y0 + Math.Sin(a) * 4, p.Y, 1e-6);
        }

        [Test]
        public void KhongNgatNiemAnChoNiemXongRoiNhay()
        {
            var g = New(); string id = Learn(g, "nova", true); var p = g.Player; double a = Open(g, 5);
            Assert.AreEqual("ok", g.Cast(id)); Assert.AreEqual(id, g.Chanting, "đang niệm ấn");
            Assert.AreEqual("ok", g.LeapTo(p.X + Math.Cos(a) * 4, p.Y + Math.Sin(a) * 4));
            Assert.AreEqual(id, g.Chanting, "khinh công không ngắt niệm ấn (đo trong JX2)");
            int n = 0; while (p.State == "cast" && n < 400) { g.Tick(DT); g.Events.Clear(); n++; }
            Assert.AreEqual("leap", p.State, "niệm xong thì nhảy");
        }

        [Test]
        public void TuyQuyenCaiBangPhongToaKhinhCong()
        {
            Assert.AreEqual(true, Skills.SKILL["jx112"].Debuff?.NoQg, "Túy Quyền (state_block_qinggong)");
            foreach (var u in Skills.SKILL["jx112"].Ups) Assert.AreEqual(true, u.Debuff?.NoQg, u.Name);
        }
    
        [Test]
        public void CaiVaoOBoChieu()
        {
            // Chủ dự án 02/01/2027: điện thoại bỏ nút khinh công riêng, Khinh công cài vào ô bộ chiêu như chiêu khác; ô chuột, phím tắt không nhận
            var g = New(); var c = g.C;
            Assert.IsTrue(g.BarOk(Skills.QG_ID)); Assert.IsFalse(g.Slottable(Skills.QG_ID), "ô chuột, phím tắt vẫn chỉ nhận chiêu trong bảng");
            g.SetBarSlot(0, 2, Skills.QG_ID); Assert.AreEqual(Skills.QG_ID, g.BarSkill(2, 0)); Assert.IsFalse(g.BarEmpty(2, 0));
            g.SetBarSlot(0, 5, Skills.QG_ID); Assert.AreEqual(Skills.QG_ID, g.BarSkill(5, 0)); Assert.IsNull(g.BarSkill(2, 0), "mỗi bộ chỉ một ô khinh công");
            g.SetSlot("R", Skills.QG_ID); Assert.AreNotEqual(Skills.QG_ID, g.SlotSkill("R"));
            // Xếp một lần vào ô trống đầu tiên; gỡ ra thì không tự xếp lại
            var g2 = New(); var c2 = g2.C; for (int j = 0; j < Chars.BAR_SLOTS; j++) if (g2.BarSkill(j, 0) == Skills.QG_ID) g2.SetBarSlot(0, j, null);
            int first = -1; for (int j = 0; j < Chars.BAR_SLOTS && first < 0; j++) if (g2.BarEmpty(j, 0)) first = j;
            g2.LeapBarOnce(); Assert.AreEqual(Skills.QG_ID, g2.BarSkill(first, 0)); Assert.AreEqual(1, c2.Mats[Game.K_QG_BAR]);
            g2.SetBarSlot(0, first, null); g2.LeapBarOnce(); Assert.IsNull(g2.BarSkill(first, 0), "đã xếp một lần thì không tự xếp lại");
        }
    }
}
