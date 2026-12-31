// Thời gian hỗ trợ tấn công, phòng thủ tăng (chủ dự án chốt 31/12/2026): dòng đồ thường state_attack_buff_time, state_defence_buff_time có tác
// dụng (Jx2Attrs.MAGIC), nhân thời gian tăng sức theo Style1 của skills.txt (8 tấn công, 10 phòng thủ; ThuongHai.BuffTimeK), Ngọc Nữ Tâm Kinh
// kéo dài cả hai loại 0,2% mỗi điểm Thân pháp
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class HoTroKeoDaiTests
    {
        const double DT = 0.05;

        static Game Real(string sect = "ngami", string branch = "jx8")
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); c.Sect = sect; c.Branch = branch; c.Lvl = 90;
            var g = new Game(c, 5); g.Mobs.Clear(); g.Events.Clear(); return g;
        }
        /// <summary>Tung chiêu id ở cấp lv (đủ nội lực) rồi chờ tăng sức gắn lên người</summary>
        static Buff CastBuff(Game g, string id, double lv = 3)
        {
            g.C.Skills[id] = lv; g.Refresh(); var p = g.Player;
            for (int i = 0; i < 100 && p.State == "cast"; i++) { g.Tick(DT); g.Events.Clear(); }
            p.Buffs.RemoveAll(x => x.Id == id);
            p.Mp = p.St.MpMax; Assert.AreEqual("ok", g.Cast(id), id);
            for (int i = 0; i < 100 && !p.Buffs.Exists(x => x.Id == id); i++) { g.Tick(DT); g.Events.Clear(); }
            var b = p.Buffs.Find(x => x.Id == id); Assert.IsNotNull(b, id + " phải gắn tăng sức"); return b;
        }
        /// <summary>Mặc mũ chỉ có các dòng JX2 (mã dòng, cấp dòng) ở trị cao nhất của cấp</summary>
        static void WearLines(Game g, params (string Id, int Lv)[] lines)
        {
            var aff = new List<Affix>();
            foreach (var (id, lv) in lines) aff.AddRange(Jx2Attrs.Line(Jx2Attrs.Get(id), lv, 1, 90, 1, true));
            g.C.Equip["helm"] = new Item { Id = 990001, Name = "Mũ thử", Slot = "helm", Lvl = 1, Q = 1, Dur = 100, DurMax = 100, Affix = aff };
            g.Refresh();
        }
        /// <summary>Thời gian tăng sức id trên game mới (không vướng giãn cách), mặc mũ có các dòng cho trước</summary>
        static double DurOf(string id, params (string Id, int Lv)[] lines) { var g = Real(); WearLines(g, lines); return CastBuff(g, id).T.Value; }

        [Test]
        public void DongDoThuongCoTriSoServer()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            // Dòng 41, 42 cố định a + (cấp − 1)·b chia 10 như engine: cấp 1 là 5%, cấp 7 là 35%
            foreach (var (id, key) in new[] { ("41", "atkBuffT"), ("42", "defBuffT"), ("292", "atkBuffT"), ("293", "defBuffT") })
                Assert.AreEqual(key, Jx2Attrs.KeyAt(Jx2Attrs.Get(id), 0), id);
            Assert.AreEqual(0.05, Jx2Attrs.Line(Jx2Attrs.Get("41"), 1, 1, 90, 1, true)[0].V, 1e-9);
            Assert.AreEqual(0.35, Jx2Attrs.Line(Jx2Attrs.Get("42"), 7, 1, 90, 1, true)[0].V, 1e-9);
            Assert.AreEqual(0.25, Jx2Attrs.Line(Jx2Attrs.Get("292"), 1, 1, 90, 1, true)[0].V, 1e-9, "dòng cố định 292 cấp 1 là 25%");
            // Dòng ghép 13705: cả hai loại cùng 10% ở cấp 1
            var ghep = Jx2Attrs.Line(Jx2Attrs.Get("13705"), 1, 1, 90, 1, true);
            Assert.AreEqual(2, ghep.Count); Assert.AreEqual("atkBuffT", ghep[0].K); Assert.AreEqual("defBuffT", ghep[1].K); Assert.AreEqual(0.1, ghep[1].V, 1e-9);
            // Bể gieo theo item_attr_match: 41, 42 không có trên vũ khí (0;11), có trên món khác; 292, 293 chỉ ở dạng cố định (0;127)
            Assert.IsFalse(Jx2Attrs.Eligible(Jx2Attrs.Get("41"), 0)); Assert.IsTrue(Jx2Attrs.Eligible(Jx2Attrs.Get("41"), 100));
            Assert.IsFalse(Jx2Attrs.Eligible(Jx2Attrs.Get("292"), 100));
            Assert.AreEqual("Thời gian hỗ trợ tấn công tăng", Jx2Attrs.CURVE["atkBuffT"].Name);
        }

        [Test]
        public void DongDoKeoDaiDungLoaiHoTro()
        {
            if (!Jx2Items.LoadDefault()) Assert.Ignore("chưa có Jx2Data/items.tsv");
            Assert.AreEqual(8, ThuongHai.AssistOf("jx86"), "Phật Quang Chiến Khí là hỗ trợ tấn công");
            Assert.AreEqual(10, ThuongHai.AssistOf("jx85"), "Bất Diệt Tâm Pháp là hỗ trợ phòng thủ");
            Assert.AreEqual(8, ThuongHai.AssistOf("jx742"), "Huyễn Thần Quyết là hỗ trợ tấn công");
            // Chủ dự án chốt theo server 31/12/2026: Tục Mệnh Quyết (Style1 12) không thuộc hai loại nên không được kéo dài
            Assert.AreEqual(0, ThuongHai.AssistOf("jx743"));

            var g0 = Real(); WearLines(g0); double a0 = g0.Player.St.AtkBuffT, f0 = g0.Player.St.DefBuffT;
            double t0 = DurOf("jx86"), d0 = DurOf("jx85");
            var g = Real(); WearLines(g, ("41", 7));
            Assert.AreEqual(a0 + 0.35, g.Player.St.AtkBuffT, 1e-9); Assert.AreEqual(f0, g.Player.St.DefBuffT, 1e-9);
            Assert.AreEqual(t0 / (1 + a0) * (1 + a0 + 0.35), DurOf("jx86", ("41", 7)), 1e-6, "hỗ trợ tấn công dài thêm 35%");
            Assert.AreEqual(d0, DurOf("jx85", ("41", 7)), 1e-6, "dòng tấn công không kéo dài hỗ trợ phòng thủ");
            Assert.AreEqual(d0 / (1 + f0) * (1 + f0 + 0.15), DurOf("jx85", ("42", 3)), 1e-6, "hỗ trợ phòng thủ dài thêm 15%");
            Assert.AreEqual(t0, DurOf("jx86", ("42", 3)), 1e-6, "dòng phòng thủ không kéo dài hỗ trợ tấn công");
        }

        [Test]
        public void NgocNuTamKinhKeoDaiTheoThanPhap()
        {
            var sk = Skills.SKILL["jx75"];
            Assert.AreEqual(0.002, sk.Hi.PassiveK["atkbufft.phanxa"], 1e-12); Assert.AreEqual(0.002, sk.Hi.PassiveK["defbufft.phanxa"], 1e-12);
            // Mốc: game mới chưa học Ngọc Nữ Tâm Kinh (mục cấp 0 trong c.Skills vẫn tính tâm pháp kiểu mới ở cấp 1, Skills.At kẹp cấp từ 1)
            var g = Real(); var c = g.C; Assert.IsFalse(c.Skills.Has("jx75"));
            double a0 = g.Player.St.AtkBuffT, f0 = g.Player.St.DefBuffT;
            c.Skills["jx75"] = 10; c.Attr["phanxa"] += 137; g.Refresh();
            int pi = Array.IndexOf(Attrs.ATTR_IDS, "phanxa"); double dex = g.Player.St.Pts[pi];
            Assert.Greater(dex, 137 - 1e-9);
            // Trị trạng thái JX2 là số phần trăm nguyên: 0,2 × Thân pháp bỏ phần lẻ, khớp mô tả chiêu
            double want = Math.Floor(0.2 * dex + 1e-9) / 100;
            Assert.AreEqual(a0 + want, g.Player.St.AtkBuffT, 1e-9); Assert.AreEqual(f0 + want, g.Player.St.DefBuffT, 1e-9);
            Func<string, double> pf = k => { int i = Array.IndexOf(Attrs.ATTR_IDS, k); return i >= 0 ? g.Player.St.Pts[i] : 0; };
            Assert.AreEqual("Thời gian hỗ trợ kéo dài " + Js.Num(Math.Round(want * 100)) + "%", SkillText.Jx2Lines(SkillText.Jx2Desc("jx75"), 10, pf)[3]);
            StringAssert.Contains("Ngọc Nữ Tâm Kinh cộng thêm 0,2% thời gian hỗ trợ tấn công mỗi điểm", Skills.AttrNote("ngami", "jx8", "phanxa"));
        }
    }
}
