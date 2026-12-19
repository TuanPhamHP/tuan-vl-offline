// Nhánh và cấp chiêu kiểu mới (vo-cong.md mục 6, 7, 10; mon-phai/vo-dang.md): nội suy số liệu theo cấp chiêu, cấp nhân vật cần,
// bái sư chọn nhánh, học và lên cấp chiêu bằng kinh nghiệm và tiền, migrate save bản 8 lên 9, thử võ công theo nhánh.
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Save;
using LacKiem.Sim;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace LacKiem.Tests
{
    public class BranchTests
    {
        static SkillDef S(string id) => Skills.SKILL[id];

        [Test]
        public void NoiSuyTheoCapChieu()
        {
            // Đòn thường: hệ số 90% → 165%, chia ATK_SPEED như mọi đòn không hồi chiêu
            var kp = S("dg_kiemphap");
            Assert.AreEqual(0.9 / Skills.ATK_SPEED, Skills.At(kp, 1).Coef, 1e-3, "đòn thường cấp 1");
            Assert.AreEqual(1.65 / Skills.ATK_SPEED, Skills.At(kp, 20).Coef, 1e-3, "đòn thường cấp 20");
            Assert.AreEqual(Skills.At(kp, 20).Coef, Skills.At(kp, 99).Coef, 1e-9, "quá cấp tối đa phải kẹp ở cấp 20");
            // Chiêu thường: nội lực, hồi chiêu, hệ số nội suy tuyến tính
            var td = S("dg_tichduong");
            Assert.AreEqual(18, Skills.At(td, 1).Mp); Assert.AreEqual(45, Skills.At(td, 20).Mp);
            // Chiêu niệm ấn nhân CHANT_DMG lúc nạp bảng (bảng ghi 1,5 → 3,0)
            Assert.AreEqual((1.5 + 1.5 * 9 / 19) * Skills.CHANT_DMG, Skills.At(td, 10).Coef, 1e-9, "hệ số cấp 10");
            Assert.AreEqual(3.5, Skills.At(td, 10).Cd, 0.03, "hồi chiêu cấp 10");
            // Trấn phái: cấp 20 là Hi, cấp 30 là Top
            var tc = S("dg_thaicuc");
            Assert.AreEqual(30, Skills.MaxLv(tc));
            Assert.AreEqual(180, Skills.At(tc, 20).Mp); Assert.AreEqual(210, Skills.At(tc, 30).Mp); Assert.AreEqual(195, Skills.At(tc, 25).Mp);
            Assert.AreEqual(0.7 * Skills.CHANT_DMG, Skills.At(tc, 30).Coef, 1e-9); Assert.AreEqual(2, Skills.At(tc, 30).Radius, 1e-9);
            Assert.AreEqual("Vạn Kiếm Quy Tông", tc.Name);
            Assert.AreEqual(0.1, Skills.At(tc, 1).Debuff.Slow.Value, 1e-9); Assert.AreEqual(0.62, Skills.At(tc, 20).Debuff.Slow.Value, 1e-9); Assert.AreEqual(0.9, Skills.At(tc, 30).Debuff.Slow.Value, 1e-9);
            // Hiệu ứng xấu và tâm pháp cũng nội suy
            Assert.AreEqual(0.7, Skills.At(S("dg_trienmong"), 20).Debuff.Slow.Value, 1e-9, "làm chậm cấp 20");
            Assert.AreEqual(8, Skills.At(S("dg_trienmong"), 20).Debuff.Dur, 1e-9, "thời gian làm chậm giữ nguyên");
            Assert.AreEqual(0.15, Skills.At(S("dg_kiemkinh"), 20).Passive["mpP"], 1e-9, "nội lực tối đa cấp 20");
            // Chiêu kiểu cũ trả chính nó
            Assert.AreSame(S("tl1"), Skills.At(S("tl1"), 5));
        }

        [Test]
        public void CapNhanVatCan()
        {
            Assert.AreEqual(10, Skills.NeedLvl(S("dg_kiemphap"), 1));
            Assert.AreEqual(13, Skills.NeedLvl(S("dg_kiemphap"), 2), "bước 3 cấp");
            Assert.AreEqual(67, Skills.NeedLvl(S("dg_kiemphap"), 20));
            // Chiêu mở muộn: bước nhỏ lại để vẫn lên được cấp tối đa trước cấp 125
            Assert.AreEqual(125, Skills.NeedLvl(S("dg_chanvu"), 20), "chiêu cấp 110 lên đủ 20 cấp ở cấp 125");
            Assert.AreEqual(125, Skills.NeedLvl(S("dg_thaicuc"), 30), "trấn phái lên đủ 30 cấp ở cấp 125");
            // Chiêu kiểu cũ giữ luật mỗi tầng thêm 2 cấp
            Assert.AreEqual(S("tl2").Unlock + 3, Skills.NeedLvl(S("tl2"), 3));
        }

        /// <summary>Nhân vật Tân Thủ đứng cạnh Sứ giả Tịch Phong</summary>
        static Game AtEnvoy(out Char c)
        {
            c = Chars.SimChar("Đạo Sĩ", BotConfig.DefaultBot()); var g = new Game(c, 5);
            g.GoNpc("sugia");
            for (int i = 0; i < 400 && !g.Near("sect"); i++) { g.Tick(0.05); g.Events.Clear(); }
            Assert.IsTrue(g.Near("sect"), "không đi tới được Sứ giả Tịch Phong");
            return g;
        }

        [Test]
        public void BaiSuChonNhanh()
        {
            var g = AtEnvoy(out var c); c.Lvl = Skills.SECT_JOIN_LVL;
            Assert.IsFalse(g.JoinSect("vodang", "khongco"), "nhận nhánh không có");
            Assert.IsTrue(g.JoinSect("vodang", "daogia"), "không bái sư được Võ Đang Đạo Gia");
            Assert.AreEqual("daogia", c.Branch);
            Assert.AreEqual("dg_kiemphap", string.Join(",", c.Skills.Keys()), "chỉ học đòn thường");
            Assert.AreEqual("dg_kiemphap", g.BasicId);
            Assert.AreEqual(20, g.MySkills.Count, "Đạo Gia có 20 chiêu");
            Assert.AreEqual("noi", Skills.DmgOf(c.Sect, c.Branch));
            Assert.IsFalse(Skills.NeedBranch(c.Sect, c.Branch));
            // Phái chưa làm lại vẫn bái sư không cần nhánh
            var g2 = AtEnvoy(out var c2); c2.Lvl = Skills.SECT_JOIN_LVL;
            Assert.IsTrue(g2.JoinSect("thieulam") && c2.Branch == "" && g2.BasicId == "tl1", "Thiếu Lâm cũ hỏng");
        }

        [Test]
        public void NguKiemBatQuaiTuongKiem()
        {
            var g = AtEnvoy(out var c); g.StartTest("vodang", "daogia"); var p = g.Player;
            var d0 = g.Mobs.Find(m => m.Def?.Id == "honhan"); Assert.IsNotNull(d0, "thiếu hình nhân");
            // Ngự Kiếm Quyết: tức thì, tới đúng điểm nhắm
            double tx = (p.X + d0.X) / 2, ty = (p.Y + d0.Y) / 2;
            Assert.AreEqual("ok", g.CastAt("dg_ngukiem", tx, ty)); Assert.IsNull(g.Chanting == null ? null : Skills.SKILL[g.Chanting].Impact, "Ngự Kiếm không niệm");
            for (int i = 0; i < 4; i++) g.Tick(0.05);
            Assert.Less(JsMath.Hypot(p.X - tx, p.Y - ty), 0.05, "phải tới đúng điểm nhắm sau 0,2 giây");
            // Bát Quái: nổ 8 lần vào một điểm trong chưa tới 1 giây sau khi phát
            g.Events.Clear(); double mx = d0.X, my = d0.Y;
            Assert.AreEqual("ok", g.CastAt("dg_batquai", mx, my));
            for (int i = 0; i < 62; i++) g.Tick(0.05);
            int hits = 0; foreach (var e in g.Events) if (e is DmgEvent de && de.Id == d0.Id) hits++;
            Assert.AreEqual(8, hits, "Bát Quái phải trúng mục tiêu đúng 8 lần");
            Assert.IsFalse(g.Zones.Exists(z => z.Skill?.Id == "dg_batquai"), "vùng nổ phải hết sau chưa tới 1 giây");
            // Huyền Vũ: tường đứng nhiều giây, hình nhân nằm trong tường bị đẩy ra khỏi dải tường
            Assert.AreEqual("ok", g.CastAt("dg_huyenvu", d0.X, d0.Y));
            for (int i = 0; i < 45; i++) g.Tick(0.05);
            var w = g.Zones.Find(z => z.Wall); Assert.IsNotNull(w, "phải có tường");
            double across = (d0.X - w.X) * w.Nx + (d0.Y - w.Y) * w.Ny;
            Assert.GreaterOrEqual(System.Math.Abs(across), Skills.WALL_HALF + d0.R - 1e-6, "hình nhân phải bị đẩy ra ngoài dải tường");
            for (int i = 0; i < 20 * 11; i++) g.Tick(0.05);
            Assert.IsFalse(g.Zones.Exists(z => z.Wall), "tường phải tan sau thời gian đứng");
        }

        [Test]
        public void VongTroiVaKiemThuy()
        {
            var g = AtEnvoy(out var c); g.StartTest("vodang", "daogia"); var p = g.Player;
            var d0 = g.Mobs.Find(m => m.Def?.Id == "honhan"); Assert.IsNotNull(d0, "thiếu hình nhân");
            // Lạc Sương, Triền Mộng: xuất nhanh, niệm 0,8 giây của 1 giây thi triển
            foreach (var id in new[] { "dg_lacsuong", "dg_trienmong" })
            {
                Assert.AreEqual(1, Skills.At(Skills.SKILL[id], 20).Cast, 1e-9); Assert.AreEqual(0.8, Skills.SKILL[id].Impact.Value, 1e-9);
                Assert.AreEqual("ok", g.CastAt(id, d0.X, d0.Y));
                for (int i = 0; i < 14; i++) g.Tick(0.05);
                Assert.AreEqual(id, g.Chanting, "0,7 giây chưa tới mốc phát"); Assert.IsFalse(d0.Buffs.Exists(b => b.Id == id));
                for (int i = 0; i < 4; i++) g.Tick(0.05);
                Assert.IsNull(g.Chanting, "0,9 giây đã phát"); Assert.IsTrue(d0.Buffs.Exists(b => b.Id == id), "hình nhân phải dính trói");
                for (int i = 0; i < 6; i++) g.Tick(0.05);
            }
            // Lạc Sương giảm tốc ra đòn, không giảm tốc chạy; Triền Mộng ngược lại
            var ls = d0.Buffs.Find(b => b.Id == "dg_lacsuong"); var tm = d0.Buffs.Find(b => b.Id == "dg_trienmong");
            Assert.AreEqual(0.5, ls.AtkSlow.Value, 1e-9); Assert.IsNull(ls.Slow);
            Assert.AreEqual(0.7, tm.Slow.Value, 1e-9); Assert.IsNull(tm.AtkSlow);
            // Huyền Âm: nổ ở điểm nhắm rồi tỏa 6 luồng kiếm xuyên thấu chia đều 360 độ, bay 7 ô. Nhắm cách hình nhân 4 ô trên đường
            // thẳng từ người chơi tới nó: hình nhân nằm ngoài vụ nổ nhưng nằm trên một luồng kiếm
            double ux = d0.X - p.X, uy = d0.Y - p.Y, ul = JsMath.Hypot(ux, uy); ux /= ul; uy /= ul;
            double ax = d0.X - ux * 4, ay = d0.Y - uy * 4;
            g.Events.Clear(); Assert.AreEqual("ok", g.CastAt("dg_dianinh", ax, ay));
            int rays = 0; for (int i = 0; i < 44 && rays == 0; i++) { g.Tick(0.05); rays = g.Projs.Count; }
            Assert.AreEqual(6, rays, "phải tỏa đúng 6 luồng kiếm");
            for (int k = 0; k < 6; k++)
            {
                var q = g.Projs[k]; Assert.IsTrue(q.Pierce, "kiếm thủy xuyên thấu");
                double da = JsMath.Atan2(q.Vy, q.Vx) - JsMath.Atan2(g.Projs[0].Vy, g.Projs[0].Vx) - k * System.Math.PI / 3;
                Assert.AreEqual(0, JsMath.Sin(da), 1e-9, "các luồng cách nhau 60 độ"); Assert.AreEqual(1, JsMath.Cos(da), 1e-9);
            }
            for (int i = 0; i < 16; i++) g.Tick(0.05);
            Assert.AreEqual(0, g.Projs.Count, "kiếm bay hết 7 ô thì tan");
            int hits = 0; foreach (var e in g.Events) if (e is DmgEvent de && de.Id == d0.Id) hits++;
            Assert.AreEqual(1, hits, "luồng kiếm đi qua hình nhân phải trúng đúng một lần");
            var sl = d0.Buffs.Find(b => b.Id == "dg_dianinh"); Assert.IsNotNull(sl, "kiếm thủy phải làm chậm"); Assert.AreEqual(0.5, sl.Slow.Value, 1e-9);
            // Nổ ngay tại hình nhân: nó ăn vụ nổ, sáu luồng kiếm xuất phát từ chỗ nó không đánh lại
            for (int i = 0; i < 20; i++) g.Tick(0.05);
            g.Events.Clear(); Assert.AreEqual("ok", g.CastAt("dg_dianinh", d0.X, d0.Y));
            for (int i = 0; i < 60; i++) g.Tick(0.05);
            hits = 0; foreach (var e in g.Events) if (e is DmgEvent de && de.Id == d0.Id) hits++;
            Assert.AreEqual(1, hits, "quái trong vụ nổ chỉ nhận một đòn");
        }

        [Test]
        public void VanKiemVaThuanDuong()
        {
            var g = AtEnvoy(out var c); g.StartTest("vodang", "daogia"); var p = g.Player;
            var d0 = g.Mobs.Find(m => m.Def?.Id == "honhan"); Assert.IsNotNull(d0, "thiếu hình nhân");
            // Tới cách hình nhân dưới 5 ô để đường lửa chắc chắn tới nơi
            for (int k = 0; k < 6 && JsMath.Hypot(p.X - d0.X, p.Y - d0.Y) > 5; k++)
            {
                Assert.AreEqual("ok", g.CastAt("dg_ngukiem", (p.X + d0.X) / 2, (p.Y + d0.Y) / 2));
                for (int i = 0; i < 6; i++) g.Tick(0.05);
            }
            // Thiên Thanh: năm ngọn lửa nối nhau cùng một đường thẳng rồi một dải lửa quét, tất cả xuyên thấu
            g.Events.Clear(); Assert.AreEqual("ok", g.CastAt("dg_thienthanh", d0.X, d0.Y));
            int shots = 0; for (int i = 0; i < 44 && shots == 0; i++) { g.Tick(0.05); shots = g.Projs.Count; }
            Assert.AreEqual(6, shots, "5 ngọn lửa và 1 dải lửa cuối");
            double dir0 = JsMath.Atan2(g.Projs[0].Vy, g.Projs[0].Vx); int waves = 0;
            foreach (var q in g.Projs)
            {
                Assert.IsTrue(q.Pierce, "lửa xuyên thấu"); Assert.AreEqual(dir0, JsMath.Atan2(q.Vy, q.Vx), 1e-9, "cùng một đường thẳng");
                if (q.Wave) { waves++; Assert.AreEqual(q.Skill.Radius * 2, q.R, 1e-9); }
            }
            Assert.AreEqual(1, waves);
            for (int i = 0; i < 40; i++) g.Tick(0.05);
            Assert.AreEqual(0, g.Projs.Count);
            // Đòn bị né phát MissEvent ở chỗ hình nhân (nó có thể nhích đi một chút sau đó), cũng là một lần lửa đi qua
            int Tries() { int n = 0; foreach (var e in g.Events) if ((e is DmgEvent de && de.Id == d0.Id) || (e is MissEvent me && JsMath.Hypot(me.X - d0.X, me.Y - d0.Y) < 0.5)) n++; return n; }
            int hits = Tries();
            Assert.AreEqual(6, hits, "hình nhân trên đường lửa trúng 5 ngọn và dải cuối");
            var tw = c.Equip["weapon"]; Assert.IsNotNull(tw, "thử võ công phải có vũ khí"); Assert.AreEqual("sword", tw.WeaponType, "Võ Đang Đạo Gia cầm kiếm");

            // Vạn Kiếm Quy Tông: 10 thanh kiếm, mỗi thanh đâm 3 lần trong 2 ô quanh con quái của nó rồi tan
            var sd = Skills.At(Skills.SKILL["dg_thaicuc"], 30);
            for (int i = 0; i < 20; i++) g.Tick(0.05);
            var near = g.Mobs.FindAll(m => m.Hp > 0 && JsMath.Hypot(m.X - d0.X, m.Y - d0.Y) < sd.Seek.Value + m.R);
            near.Sort((m1, m2) => { double d1 = JsMath.Hypot(m1.X - d0.X, m1.Y - d0.Y), d2 = JsMath.Hypot(m2.X - d0.X, m2.Y - d0.Y); return d1 != d2 ? d1.CompareTo(d2) : m1.Id.CompareTo(m2.Id); });
            int want = 0;
            for (int i = 0; i < 10; i++) { var t = near[i % near.Count]; if (JsMath.Hypot(t.X - d0.X, t.Y - d0.Y) < sd.Radius + d0.R) want += 3; }
            g.Events.Clear(); Assert.AreEqual("ok", g.CastAt("dg_thaicuc", d0.X, d0.Y));
            int swords = 0; for (int i = 0; i < 44 && swords == 0; i++) { g.Tick(0.05); swords = g.Zones.FindAll(z => z.Skill?.Id == "dg_thaicuc").Count; }
            Assert.AreEqual(10, swords, "phải triệu hồi đúng 10 thanh kiếm");
            for (int i = 0; i < 44; i++) g.Tick(0.05);
            Assert.IsFalse(g.Zones.Exists(z => z.Skill?.Id == "dg_thaicuc"), "kiếm đâm xong thì tan");
            hits = Tries();
            Assert.GreaterOrEqual(want, 3); Assert.AreEqual(want, hits, "mỗi thanh kiếm đâm đúng 3 lần");
            var sl = d0.Buffs.Find(b => b.Id == "dg_thaicuc"); Assert.IsNotNull(sl, "phải làm chậm"); Assert.AreEqual(0.9, sl.Slow.Value, 1e-9);
            // Tích Dương: kiếm bay xa gấp đôi tầm tung chiêu (lúc thấy đạn nó đã bay một nhịp 0,65 ô)
            var td = Skills.At(Skills.SKILL["dg_tichduong"], 20);
            for (int i = 0; i < 20; i++) g.Tick(0.05);
            Assert.AreEqual("ok", g.CastAt("dg_tichduong", d0.X, d0.Y));
            int fire = 0; for (int i = 0; i < 44 && fire == 0; i++) { g.Tick(0.05); fire = g.Projs.Count; }
            Assert.AreEqual(1, fire); Assert.IsTrue(g.Projs[0].Pierce);
            Assert.Greater(g.Projs[0].Left, 2 * td.Range - 0.7); Assert.LessOrEqual(g.Projs[0].Left, 2 * td.Range);
            // Thái Thanh: tụ chiêu 0,4 giây, hai đường kiếm khí cùng một đường thẳng, bay 7 ô; trúng thì choáng 2 giây, đường
            // sau đẩy lùi tối đa 5 ô theo hướng bay
            var tt = Skills.At(Skills.SKILL["dg_thaithanh"], 20);
            Assert.AreEqual(0.4, tt.Cast * tt.Impact.Value, 1e-9, "tụ chiêu 0,4 giây");
            for (int i = 0; i < 30; i++) g.Tick(0.05);
            double bx = d0.X, by = d0.Y, kx = d0.X - p.X, ky = d0.Y - p.Y, kl = JsMath.Hypot(kx, ky); kx /= kl; ky /= kl;
            g.Events.Clear(); Assert.AreEqual("ok", g.CastAt("dg_thaithanh", d0.X, d0.Y));
            int arcs = 0; for (int i = 0; i < 12 && arcs == 0; i++) { g.Tick(0.05); arcs = g.Projs.Count; }
            Assert.AreEqual(2, arcs, "hai đường kiếm khí");
            Assert.AreEqual(0, g.Projs[0].Push, 1e-9); Assert.AreEqual(5, g.Projs[1].Push, 1e-9, "đường sau mới đẩy lùi");
            Assert.LessOrEqual(g.Projs[1].Left, 7 + 1e-9, "bay 7 ô");
            for (int i = 0; i < 20; i++) g.Tick(0.05);
            Assert.AreEqual(0, g.Projs.Count);
            double moved = (d0.X - bx) * kx + (d0.Y - by) * ky;
            Assert.Greater(moved, 0.2, "hình nhân phải bị đẩy lùi theo hướng bay"); Assert.LessOrEqual(moved, 5 + 1e-6);
            var stun = d0.Buffs.Find(b => b.Id == "dg_thaithanh");
            if (stun != null) { Assert.IsTrue(stun.Stun == true); Assert.AreEqual(2, stun.Dur, 1e-9); }
            // Thất Tiệt: bảy kiếm giáng cách nhau 0,15 giây, thời gian niệm giữ 2,4 giây
            Assert.AreEqual(0.15, Skills.SKILL["dg_chanvu"].Every.Value, 1e-9); Assert.AreEqual(2.4, Skills.SKILL["dg_chanvu"].Cast, 1e-9);
        }

        [Test]
        public void BoChieu()
        {
            var g = AtEnvoy(out var c); c.Lvl = 30; g.JoinSect("vodang", "daogia");
            // Học chiêu mới thì tự vào ô trống đầu tiên của bộ đầu; đòn thường không vào bộ chiêu
            g.Learn("dg_kiemphap"); g.Learn("dg_tichduong"); g.Learn("dg_trienmong");
            Assert.AreEqual("dg_tichduong", g.BarSkill(0)); Assert.AreEqual("dg_trienmong", g.BarSkill(1)); Assert.IsNull(g.BarSkill(2));
            Assert.AreEqual(Chars.BAR_SETS, c.Hotbar.Sets.Count); Assert.AreEqual(Chars.BAR_SLOTS, c.Hotbar.Sets[0].Count);
            // Xếp tay: trong một bộ mỗi chiêu một ô; bộ khác xếp riêng
            g.SetBarSlot(0, 5, "dg_tichduong"); Assert.IsNull(g.BarSkill(0)); Assert.AreEqual("dg_tichduong", g.BarSkill(5));
            g.SetBarSlot(2, 0, "dg_tichduong"); Assert.AreEqual("dg_tichduong", g.BarSkill(0, 2)); Assert.AreEqual("dg_tichduong", g.BarSkill(5, 0));
            g.SetBarSlot(0, 1, null); Assert.IsNull(g.BarSkill(1));
            g.SetBarSlot(0, 2, "dg_kiemphap"); Assert.IsNull(g.BarSkill(2), "đòn thường không đặt vào bộ chiêu");
            g.SetBarSlot(0, 2, "dg_lacsuong"); Assert.IsNull(g.BarSkill(2), "chiêu chưa học không đặt được");
            // Đổi bộ
            Assert.AreEqual(0, g.BarSet); g.SetBar(2); Assert.AreEqual(2, g.BarSet); Assert.AreEqual("dg_tichduong", g.BarSkill(0));
            g.SetBar(9); Assert.AreEqual(2, g.BarSet, "bộ ngoài phạm vi thì bỏ qua");
            // Lưu rồi nạp lại giữ nguyên bộ chiêu
            var back = SaveFile.Parse(SaveFile.Serialize(c), 0);
            Assert.AreEqual("dg_tichduong", back.Hotbar.Sets[2][0]); Assert.AreEqual(2, back.Hotbar.Set);
        }

        [Test]
        public void NhamDiemVaNgatNiem()
        {
            var g = AtEnvoy(out var c); c.Lvl = Skills.SECT_JOIN_LVL; g.JoinSect("vodang", "daogia"); g.Learn("dg_tichduong");
            var p = g.Player; p.Mp = p.St.MpMax; double mp0 = p.Mp, x0 = p.X, y0 = p.Y;
            // Nhắm một điểm xa hơn tầm: vẫn tung, nhân vật quay mặt về điểm đó, vào trạng thái niệm
            Assert.AreEqual("ok", g.CastAt("dg_tichduong", x0 + 50, y0));
            Assert.AreEqual("dg_tichduong", g.Chanting); Assert.AreEqual(0, p.Dir, 1e-9); Assert.Less(p.Mp, mp0);
            Assert.AreEqual("cd", g.CanCast("dg_tichduong"));
            // Ngắt lúc chưa phát: về đứng yên, không ra đòn, nhưng vẫn tính như đã tung (mất nội lực, có hồi chiêu)
            for (int i = 0; i < 10; i++) g.Tick(0.05);
            Assert.AreEqual("dg_tichduong", g.Chanting, "0,5 giây chưa tới mốc phát");
            Assert.IsTrue(g.CancelCast()); Assert.IsNull(g.Chanting); Assert.AreEqual("idle", p.State);
            Assert.AreEqual("cd", g.CanCast("dg_tichduong"), "ngắt vẫn có hồi chiêu"); Assert.Less(p.Mp, mp0, "ngắt vẫn mất nội lực");
            Assert.AreEqual(0, g.Projs.Count, "ngắt thì không ra đòn");
            Assert.IsFalse(g.CancelCast(), "không còn gì để ngắt");
            // Niệm đủ thì phát (đạn bay ra), sau mốc phát không ngắt được nữa
            g.Cds = new JsMap<double>(); p.Mp = p.St.MpMax;
            Assert.AreEqual("ok", g.CastAt("dg_tichduong", x0, y0 + 3));
            for (int i = 0; i < 41; i++) g.Tick(0.05);
            Assert.IsNull(g.Chanting, "2,05 giây đã qua mốc phát 83% của 2,4 giây"); Assert.IsFalse(g.CancelCast());
            // Đòn thường không ngắt được
            for (int i = 0; i < 20; i++) g.Tick(0.05);
            Assert.AreEqual("ok", g.CastAt(g.BasicId, x0 + 1, y0)); Assert.IsFalse(g.CancelCast());
        }

        [Test]
        public void HocVaLenCapChieu()
        {
            var g = AtEnvoy(out var c); c.Lvl = Skills.SECT_JOIN_LVL; g.JoinSect("vodang", "daogia");
            double xp0 = c.Xp, money0 = c.Money;
            // Học miễn phí khi đủ cấp mở
            Assert.IsNull(g.LearnWhy("dg_tichduong"));
            Assert.IsTrue(g.Learn("dg_tichduong")); Assert.AreEqual(1, c.Skills["dg_tichduong"]);
            Assert.IsTrue(c.Xp == xp0 && c.Money == money0, "học tốn tiền hoặc kinh nghiệm");
            Assert.AreEqual("lvl", g.LearnWhy("dg_trienmong"), "chiêu cấp 15 học được ở cấp 10");
            // Lên cấp 2 cần cấp 13, đủ kinh nghiệm và tiền
            Assert.AreEqual("lvl", g.LearnWhy("dg_tichduong"));
            c.Lvl = 13; Assert.AreEqual("xp", g.LearnWhy("dg_tichduong"));
            var k = g.LearnCost("dg_tichduong"); Assert.IsTrue(k.Xp > 0 && k.Money > 0, "lên cấp phải tốn");
            c.Xp = k.Xp + 5; c.Money = k.Money - 1; Assert.AreEqual("money", g.LearnWhy("dg_tichduong"));
            c.Money = k.Money + 7;
            Assert.IsTrue(g.Learn("dg_tichduong"), "không lên cấp được");
            Assert.AreEqual(2, c.Skills["dg_tichduong"]); Assert.AreEqual(5, c.Xp); Assert.AreEqual(7, c.Money);
            Assert.AreEqual(13, c.Lvl, "lên cấp chiêu không được làm tụt cấp nhân vật");
            // Chiêu nhánh khác không học được
            Assert.AreEqual("branch", g.LearnWhy("tl1"));
        }

        [Test]
        public void TamPhapTheoCap()
        {
            var c = Chars.SimChar("Tâm Pháp", BotConfig.DefaultBot()); c.Sect = "vodang"; c.Branch = "daogia"; c.Lvl = 60;
            c.Skills = new JsMap<double> { ["dg_kiemphap"] = 1 };
            double mp0 = Chars.CalcStats(c).MpMax;
            c.Skills["dg_kiemkinh"] = 20;
            Assert.AreEqual(System.Math.Round(mp0 * 1.15), Chars.CalcStats(c).MpMax, 1, "Kiếm Kinh cấp 20 phải +15% nội lực tối đa");
            // Nhánh khác (hoặc chưa chọn nhánh) thì tâm pháp không có tác dụng
            c.Branch = ""; Assert.AreEqual(mp0, Chars.CalcStats(c).MpMax, 1e-9, "tâm pháp của nhánh không theo vẫn có tác dụng");
        }

        [Test]
        public void MigrateBan8VoDang()
        {
            // Save bản 8 của Võ Đang cũ: bỏ bộ chiêu cũ, nhánh trống, vào game chọn nhánh miễn phí
            var c0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); c0.Sect = "vodang"; c0.Lvl = 30;
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 8.0; o.Remove("branch"); o["skills"] = new JObject { ["vd1"] = 5.0, ["vd3"] = 2.0 };
            var c = SaveFile.Parse(o.ToString(), 0);
            Assert.IsNotNull(c, "parse trả null");
            Assert.AreEqual(Chars.SAVE_V, c.V);
            Assert.AreEqual("", c.Branch);
            Assert.AreEqual(0, c.Skills.Keys().Count, "còn chiêu cũ của Võ Đang");
            Assert.IsTrue(Skills.NeedBranch(c.Sect, c.Branch));
            var g = new Game(c, 1);
            Assert.IsNull(g.BasicId, "chưa chọn nhánh mà có đòn thường");
            Assert.IsTrue(g.ChooseBranch("daogia"), "không chọn được nhánh");
            Assert.IsTrue(c.Branch == "daogia" && c.Skills["dg_kiemphap"] == 1);
            Assert.IsFalse(g.ChooseBranch("daogia"), "chọn nhánh miễn phí được hai lần");
            // Phái chưa làm lại giữ nguyên bộ chiêu cũ
            var t0 = Chars.SimChar("Cũ", BotConfig.DefaultBot()); t0.Sect = "thieulam";
            var t = JObject.Parse(SaveFile.Serialize(t0)); t["v"] = 8.0; t.Remove("branch"); t["skills"] = new JObject { ["tl1"] = 5.0 };
            var tc = SaveFile.Parse(t.ToString(), 0);
            Assert.IsTrue(tc.Branch == "" && tc.Skills["tl1"] == 5, "Thiếu Lâm cũ mất chiêu");
        }

        [Test]
        public void HaiOChuotVaPhimTat()
        {
            var c = Chars.SimChar("Phím", BotConfig.DefaultBot()); var g = new Game(c, 2);
            g.StartTest("vodang");
            // Ô trái trống là đòn thường, ô phải trống là trống; tâm pháp và chiêu chưa học không đặt được
            Assert.AreEqual("dg_kiemphap", g.SlotSkill("L")); Assert.IsNull(g.SlotSkill("R"));
            g.SetSlot("R", "dg_kiemkinh"); Assert.IsNull(g.SlotSkill("R"), "đặt được tâm pháp vào ô chuột");
            g.SetSlot("R", "dg_tichduong"); Assert.AreEqual("dg_tichduong", g.SlotSkill("R"));
            // Mỗi chiêu một phím, mỗi phím một chiêu
            g.BindKey("Q", "dg_trienmong", "R"); g.BindKey("W", "dg_trienmong", "L");
            Assert.IsNull(g.HotKeyOf("Q"), "một chiêu giữ hai phím");
            Assert.AreEqual("W", g.KeyFor("dg_trienmong")); Assert.AreEqual("L", g.HotKeyOf("W").M);
            g.BindKey("W", "dg_lacsuong", "R"); Assert.IsNull(g.KeyFor("dg_trienmong"), "phím giữ hai chiêu");
            g.BindKey("P", "dg_lacsuong", "R"); Assert.IsNull(g.HotKeyOf("P"), "gán được phím ngoài danh sách");
            g.UnbindKey("W"); Assert.IsNull(g.HotKeyOf("W"));
            // Thoát thử thì về bản chụp: hai ô và phím của nhân vật như cũ
            g.EndTest(); Assert.AreEqual("", c.Hotbar.R); Assert.AreEqual(0, c.Hotbar.Keys.Keys().Count);
        }

        [Test]
        public void DanhLapBangChieuOTrai()
        {
            // Ô trái là chiêu có hồi chiêu: tung chiêu đó, lúc chờ hồi chiêu thì đánh đòn thường, hồi xong lại tung
            var c = Chars.SimChar("Lặp", BotConfig.DefaultBot()); var g = new Game(c, 4);
            g.StartTest("vodang"); g.Testing = null; // giữ hình nhân nhưng có hồi chiêu như thường
            var dummy = g.Mobs.Find(m => m.Def?.Id == "honhan");
            Assert.IsNotNull(dummy, "không có hình nhân");
            g.Attack(dummy.Id, "dg_tichduong", true, "dg_tichduong");
            int td = 0, kp = 0;
            for (int i = 0; i < 400; i++)
            {
                g.Tick(0.05);
                foreach (var e in g.Events) if (e is CastEvent ce) { if (ce.Skill == "dg_tichduong") td++; else if (ce.Skill == "dg_kiemphap") kp++; }
                g.Events.Clear();
            }
            Assert.IsTrue(td >= 2 && kp >= 1, $"Tích Dương {td} lần, đòn thường {kp} lần");
            Assert.IsNotNull(g.Order, "dừng đánh sau một chiêu");
        }

        [Test]
        public void MigrateBan9()
        {
            var c0 = Chars.SimChar("Chín", BotConfig.DefaultBot());
            var o = JObject.Parse(SaveFile.Serialize(c0)); o["v"] = 9.0; o.Remove("hotbar");
            var c = SaveFile.Parse(o.ToString(), 0);
            Assert.IsNotNull(c?.Hotbar, "thiếu hai ô chuột");
            Assert.IsTrue(c.Hotbar.L == "" && c.Hotbar.R == "" && c.Hotbar.Keys.Keys().Count == 0);
        }

        [Test]
        public void ThuVoCongTheoNhanh()
        {
            var c = Chars.SimChar("Thử", BotConfig.DefaultBot()); var g = new Game(c, 2);
            g.StartTest("vodang");
            Assert.AreEqual("daogia", c.Branch, "thử Võ Đang phải vào nhánh đầu");
            Assert.AreEqual(30, c.Skills["dg_thaicuc"]); Assert.AreEqual(20, c.Skills["dg_chanvu"]);
            foreach (var s in g.MySkills) if (s.Kind != "passive") Assert.AreEqual("ok", g.CanCast(s.Id), s.Name);
            g.EndTest();
            Assert.IsTrue(c.Sect == "tanthu" && c.Branch == "", "thoát thử không trả nhân vật về như cũ");
        }
    }
}
