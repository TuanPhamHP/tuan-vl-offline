// Kịch bản bảy ải và ải ẩn của Hồn Đoạn Thông Thiên Đỉnh (settings/static_script/missions/hunduantongtianding/mission.lua stageFight1 tới
// stageFight8; docs/thiet-ke/thong-thien-thai-hu.md mục 1.3). Mọi mốc tính theo giây đánh của ải (TtdState.T). Chiêu vùng của boss là Zone
// báo trước (TntZone) với sát thương server quy ra hệ số trên lực đánh; đòn theo phần trăm sinh lực tối đa trừ thẳng mỗi giây.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Đặt boss đang đánh (khung trên đầu, auto nhắm)</summary>
        void TtdBoss(DungeonState d, Actor b) { d.Ttd.BossId = b?.Id ?? 0; d.BossId = b?.Id ?? 0; d.BossUp = b != null; }
        /// <summary>Quái chạy tới (x, y) không đuổi người (AT_SM_MOVE); tới nơi thì Walk bỏ nó</summary>
        void TtdWalk(DungeonState d, Actor m, double x, double y)
        {
            var dst = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var path = PathFind.FindPath(Map, new Pt(m.X, m.Y), dst);
            if (path.Count > 0) { m.Path = path; m.State = "move"; m.StateT = 0; }
            m.Target = 0; m.Home = dst; d.Ttd.Walk[m.Id] = new[] { dst.X, dst.Y };
        }
        static void TtdWarp(Actor m, double x, double y) { m.X = m.Px = x; m.Y = m.Py = y; m.Path?.Clear(); }
        /// <summary>Thay quái old bằng mẫu key cùng chỗ (Tử Vệ hóa Ma Vệ, hoa hóa Mộng, Khổi Lỗi hóa Huyết Ma, kiếm thức tỉnh)</summary>
        Actor TtdSwap(DungeonState d, Actor old, string key, string name, string role)
        {
            double x = old.X, y = old.Y; TtdRemove(d, old.Id);
            return TtdSpawn(d, key, name, x, y, role);
        }
        /// <summary>Quái còn sống của ải mang vai role</summary>
        List<Actor> TtdOf(DungeonState d, string role)
        {
            var l = new List<Actor>();
            foreach (var kv in d.Ttd.Role) if (kv.Value == role) { var m = MobAlive(kv.Key); if (m != null) l.Add(m); }
            return l;
        }

        /* ---------------- Mở trận ---------------- */

        /// <summary>Dựng NPC của ải lúc mở (createSomeNpc của từng stageFight)</summary>
        void TtdStageStart(DungeonState d)
        {
            var v = d.Ttd; var G = ThongThienGen.MOBS;
            switch (d.Stage)
            {
                case 1:
                    for (int i = 0; i < ThongThienGen.TYSS.Length / 2; i++) TtdSpawn(d, "Thông Thiên Tử Vệ", "Thông Thiên Tử Vệ", ThongThienGen.TYSS[i * 2], ThongThienGen.TYSS[i * 2 + 1], "tyss");
                    string[] col = { "xanh", "vàng", "đỏ", "trắng", "đen" };
                    for (int i = 0; i < ThongThienGen.WLRS.Length / 2; i++) v.Allies.Add(TtdProp(d, "Nhật Nguyệt giáo đồ " + col[i / 2], "Thần Giáo Tinh Anh", ThongThienGen.WLRS[i * 2], ThongThienGen.WLRS[i * 2 + 1]).Id);
                    // Huyết Hầu Tiêu Dương đứng ở dạng nói chuyện tới giây 60
                    v.Boss2Id = TtdProp(d, "Huyết Hầu Tiêu Dương", "Huyết Hầu Tiêu Dương", ThongThienGen.BOSS1_INIT[0], ThongThienGen.BOSS1_INIT[1]).Id;
                    v.GuideId = TtdProp(d, "Thông Thiên Nhậm Doanh Doanh", "Nhậm Doanh Doanh", ThongThienGen.START[0] + 1, ThongThienGen.START[1]).Id;
                    break;
                case 2:
                    v.Boss2Id = TtdSpawn(d, "Thất Sát", "Thất Sát", ThongThienGen.BOSS2[0], ThongThienGen.BOSS2[1], "sp3").Id;
                    var pq = TtdSpawn(d, "Phá Quân", "Phá Quân", ThongThienGen.BOSS2[2], ThongThienGen.BOSS2[3], "sp3"); v.BossId = pq.Id;
                    v.Boss3Id = TtdSpawn(d, "Tham Lang", "Tham Lang", ThongThienGen.BOSS2[4], ThongThienGen.BOSS2[5], "sp3").Id;
                    v.PqLast = pq.St.HpMax; v.PqInv = 0; v.Merged = false; v.Scream = 0; v.NextA = ThongThien.ST2_JUMP0; v.NextB = ThongThien.ST2_SCREAM;
                    TtdBoss(d, pq);
                    break;
                case 3:
                    TtdBoss(d, TtdSpawn(d, "Phục Mộng", "Phục Mộng", ThongThienGen.BOSS5[0], ThongThienGen.BOSS5[1], "boss"));
                    v.GuideId = TtdProp(d, "Thông Thiên Nhậm Doanh Doanh", "Nhậm Doanh Doanh", ThongThienGen.START[4] + 1, ThongThienGen.START[5]).Id;
                    v.NextA = ThongThien.ST3_CALL0; v.NextB = ThongThien.ST3_CHANGE0;
                    break;
                case 4:
                    TtdBoss(d, TtdSpawn(d, "Tất Yển", "Tất Yển", ThongThienGen.ALTAR[0], ThongThienGen.ALTAR[1], "boss"));
                    v.NextA = ThongThien.ST4_CALL0; v.NextB = ThongThien.ST4_CHANGE0; v.NextC = ThongThien.ST4_AOE0;
                    break;
                case 5:
                    v.Unkill.Add(TtdSpawn(d, "Kiếm Ma Giang Biệt Hạc", "Kiếm Ma Giang Biệt Hạc", ThongThienGen.KIEMMA[0], ThongThienGen.KIEMMA[1], "kiemma").Id);
                    TtdProp(d, "Lò nướng lớn", "Lò luyện Tàng Kiếm", ThongThienGen.LO[0], ThongThienGen.LO[1]);
                    v.GuideId = TtdProp(d, "Thông Thiên Nhậm Doanh Doanh", "Nhậm Doanh Doanh", ThongThienGen.QRS5[0], ThongThienGen.QRS5[1]).Id;
                    v.SwordIds = new double[9];
                    for (int i = 0; i < 9; i++) v.SwordIds[i] = TtdProp(d, ThongThien.SWORDS[i], ThongThien.SWORDS[i], ThongThienGen.SWORDS[i * 2], ThongThienGen.SWORDS[i * 2 + 1]).Id;
                    // Thứ tự kích hoạt ngẫu nhiên (floyd_rm4n): xáo 0..8
                    v.Order = new int[9]; for (int i = 0; i < 9; i++) v.Order[i] = i;
                    for (int i = 8; i > 0; i--) { int j = (int)TtdRng.Int(0, i); int t = v.Order[i]; v.Order[i] = v.Order[j]; v.Order[j] = t; }
                    v.Woke = 0; v.Step = 0; v.NddHp = ThongThien.NDD_HP; v.NextB = ThongThien.ST5_BUFF0;
                    break;
                case 6:
                    v.BossId = TtdSpawn(d, "Hắc Trưởng Lão Tiêu Nguyệt", "Hắc Trưởng Lão Tiêu Nguyệt", ThongThienGen.BOSS6[0], ThongThienGen.BOSS6[1], "elder").Id;
                    v.Boss2Id = TtdSpawn(d, "Bạch Trưởng Lão Tất Thiên", "Bạch Trưởng Lão Tất Thiên", ThongThienGen.BOSS6[2], ThongThienGen.BOSS6[3], "elder").Id;
                    TtdBoss(d, MobAlive(v.BossId)); v.ElderDown = -1; v.ElderT = 0; v.NextA = ThongThien.ST6_GU0;
                    break;
                case 7:
                    v.Unkill.Add(TtdSpawn(d, "Thông Thiên Lão Tổ 7A", "Thông Thiên Lão Tổ", ThongThienGen.LAOTO[0], ThongThienGen.LAOTO[1], "laoto").Id);
                    TtdBoss(d, TtdSpawn(d, "Thông Thiên Nhậm Ngã Hành A", "Tà Nhậm Ngã Hành", ThongThienGen.TA_NNH[0], ThongThienGen.TA_NNH[1], "boss"));
                    v.Allies.Add(TtdProp(d, "Thông Thiên Hướng Vấn Thiên", "Hướng Vấn Thiên", ThongThienGen.HVT[0], ThongThienGen.HVT[1]).Id);
                    v.GuideId = TtdProp(d, "Thông Thiên Nhậm Doanh Doanh", "Nhậm Doanh Doanh", ThongThienGen.QRS7[0], ThongThienGen.QRS7[1]).Id;
                    v.NddHp = ThongThien.NDD_HP; v.NextA = ThongThien.ST7_ROSE0;
                    Log("Phải đánh bại Tà Nhậm Ngã Hành trước lúc Nhậm Doanh Doanh không trụ nổi.", "bad");
                    break;
                case 8:
                    TtdBoss(d, TtdSpawn(d, "Thông Thiên Lão Tổ 7B", "Thông Thiên Lão Tổ", ThongThienGen.LAOTO[0], ThongThienGen.LAOTO[1], "boss"));
                    v.Allies.Add(TtdProp(d, "Thông Thiên Hướng Vấn Thiên", "Hướng Vấn Thiên", ThongThienGen.HVT[0], ThongThienGen.HVT[1]).Id);
                    v.Allies.Add(TtdProp(d, "Thông Thiên Nhậm Ngã Hành B", "Nhậm Ngã Hành", ThongThienGen.NNH_B[0], ThongThienGen.NNH_B[1]).Id);
                    v.GuideId = TtdProp(d, "Thông Thiên Nhậm Doanh Doanh", "Nhậm Doanh Doanh", ThongThienGen.QRS7[0], ThongThienGen.QRS7[1]).Id;
                    Log("Giết Thông Thiên Lão Tổ! Hướng Vấn Thiên và Nhậm Ngã Hành cùng các hạ ra tay.", "bad");
                    break;
            }
        }

        /// <summary>Mỗi nhịp lúc đánh: quái đi đường, vùng phần trăm, la hét; kịch bản của ải</summary>
        void TtdStage(DungeonState d, double dt)
        {
            var v = d.Ttd;
            // Quái đi đường: không nhận mục tiêu tới khi tới nơi
            if (v.Walk.Count > 0)
                foreach (var id in new List<double>(v.Walk.Keys))
                {
                    var m = MobAlive(id); if (m == null) { v.Walk.Remove(id); continue; }
                    var w = v.Walk[id]; m.Target = 0;
                    if (Dist(m.X, m.Y, w[0], w[1]) < 0.8 || m.Path == null || m.Path.Count == 0) { v.Walk.Remove(id); TtdArrive(d, m); }
                }
            v.TickT += dt;
            bool sec = v.TickT >= 1; if (sec) v.TickT -= 1;
            if (sec) TtdSecond(d);
            if (Dungeon != d || v.Phase != "fight") return;
            switch (d.Stage)
            {
                case 1: TtdSt1(d); break;
                case 2: TtdSt2(d, dt, sec); break;
                case 3: TtdSt3(d); break;
                case 4: TtdSt4(d); break;
                case 5: TtdSt5(d); break;
                case 6: TtdSt6(d, sec); break;
                case 7: TtdSt7(d); break;
                case 8: TtdSt8(d); break;
            }
        }

        /// <summary>Mỗi giây: la hét Sát Phá Lang, vùng phần trăm của Tất Yển, Cổ Trùng chạm người, Nhậm Doanh Doanh mất máu (ải 5, 7)</summary>
        void TtdSecond(DungeonState d)
        {
            var v = d.Ttd; var team = TtdTeam();
            if (v.Dot.Count > 0)
                foreach (var id in new List<double>(v.Dot.Keys))
                {
                    var (pct, left) = v.Dot[id]; var a = id == Player.Id ? Player : Allies.Find(x => x.Id == id);
                    if (a == null || a.Hp <= 0 || left <= 0) { v.Dot.Remove(id); continue; }
                    ApplyDamage(a, a.St.HpMax * pct, false, d.BossId, true); v.Dot[id] = (pct, left - 1);
                }
            for (int i = v.PctZones.Count - 1; i >= 0; i--)
            {
                var z = v.PctZones[i]; z[4] -= 1; if (z[4] < 0) { v.PctZones.RemoveAt(i); continue; }
                foreach (var a in team) if (Dist(a.X, a.Y, z[0], z[1]) <= z[2] + a.R) ApplyDamage(a, a.St.HpMax * z[3], false, d.BossId, true);
            }
            foreach (var gu in TtdOf(d, "gu"))
                foreach (var a in team) if (Dist(a.X, a.Y, gu.X, gu.Y) <= ThongThien.ST6_GU_R + a.R) ApplyDamage(a, gu.St.Patk * ThongThien.ST6_GU_K, false, gu.Id, false);
            if (v.NddHp > 0)
            {
                if (d.Stage == 5) v.NddHp -= ThongThien.ST5_NDD_LOSS;
                else if (d.Stage == 7) v.NddHp -= ThongThien.ST7_NDD_LOSS;
                if (v.NddHp <= 0) v.NddHp = 1;
            }
        }

        /// <summary>Quái đi đường tới nơi: Cổ Trùng biến mất; hoa hồng trừ hay hồi máu cho Nhậm Doanh Doanh</summary>
        void TtdArrive(DungeonState d, Actor m)
        {
            var v = d.Ttd; v.Role.TryGetValue(m.Id, out var role);
            if (role == "gu") TtdRemove(d, m.Id);
            else if (role == "rose_r" || role == "rose_p") TtdRose(d, m, role);
        }
        void TtdRose(DungeonState d, Actor m, string role)
        {
            var v = d.Ttd; TtdRemove(d, m.Id);
            if (role == "rose_r") { v.NddHp = Math.Max(1, v.NddHp - ThongThien.ST7_ROSE_HIT); Log($"{ThongThien.ROSE_RED} chạm tới Nhậm Doanh Doanh!", "bad"); }
            else { v.NddHp = Math.Min(ThongThien.NDD_HP, v.NddHp + ThongThien.ST7_ROSE_HIT); Log($"{ThongThien.ROSE_PINK} chữa trị cho Nhậm Doanh Doanh.", "good"); }
        }

        /* ---------------- Ải 1: Huyết Chiến Sơn Môn ---------------- */

        void TtdSt1(DungeonState d)
        {
            var v = d.Ttd;
            // Đồng đội gục cũng làm Tiêu Dương hồi máu (bossRestore ở onPlayerDeath)
            int downs = Allies.FindAll(a => a.Hp <= 0).Count;
            if (downs > v.Downs) for (int i = v.Downs; i < downs; i++) TtdSt1Heal(d);
            v.Downs = downs;
            if (v.Step == 0 && v.T >= ThongThien.ST1_BOSS)
            {
                // callBoss: Tiêu Dương ra đánh, đi tới chỗ của ải; Tử Vệ còn sống hóa Thông Thiên Ma Vệ
                v.Step = 1; v.NextA = ThongThien.ST1_SKILL;
                var stand = MobAlive(v.Boss2Id); double bx = stand?.X ?? ThongThienGen.BOSS1_INIT[0], by = stand?.Y ?? ThongThienGen.BOSS1_INIT[1];
                if (stand != null) TtdRemove(d, stand.Id);
                var b = TtdSpawn(d, "Huyết Hầu Tiêu Dương", "Huyết Hầu Tiêu Dương", bx, by, "boss"); TtdBoss(d, b); TtdWalk(d, b, ThongThienGen.BOSS1[0], ThongThienGen.BOSS1[1]);
                foreach (var t in TtdOf(d, "tyss")) TtdSwap(d, t, "Thông Thiên Ma Vệ", "Thông Thiên Ma Vệ", "mave");
                Log("Huyết Hầu Tiêu Dương: Phụ Thể Đại Pháp của Lão Tổ đang luyện đến cảnh giới cuối cùng, kẻ nào dám quấy nhiễu. Tử Vệ nghe lệnh: hãy giết chết những kẻ xâm nhập!", "bad");
                return;
            }
            if (v.Step < 1) return;
            var boss = MobAlive(v.BossId);
            if (boss == null) { TtdPass(d); return; }
            if (v.T >= v.NextA)
            {
                // doSkill: điểm danh một người trong 40 ô thế giới, Huyết Hầu Lang Quyền bay tới chỗ người đó
                v.NextA += ThongThien.ST1_EVERY;
                var l = TtdTeam(); l.RemoveAll(a => Dist(a.X, a.Y, boss.X, boss.Y) > ThongThien.ST1_PICK_R);
                if (l.Count > 0)
                {
                    var a = l[(int)Math.Min(l.Count - 1, Math.Floor(TtdRng.Next() * l.Count))];
                    TntZone(boss, "Huyết Hầu Lang Quyền", a.X, a.Y, ThongThien.ST1_R, ThongThien.ST1_DELAY, 0.2, 1, ThongThien.ST1_DMG * boss.St.Patk, null, "#c0392b");
                    Log($"{(a == Player ? C.Name : a.Name)} bị Tiêu Dương điểm danh rồi. Huyết Hầu Sát Lang Đao!", "bad");
                }
            }
        }
        /// <summary>bossRestore: người chơi hay đồng đội gục ở ải 1 thì Tiêu Dương hồi 10% sinh lực tối đa</summary>
        void TtdSt1Heal(DungeonState d)
        {
            var b = MobAlive(d.Ttd.BossId); if (b == null || d.Ttd.Step < 1) return;
            b.Hp = Math.Min(b.St.HpMax, b.Hp + b.St.HpMax * ThongThien.ST1_HEAL);
            Log("Huyết Hầu Tiêu Dương hút máu hồi phục chân khí!", "bad");
        }

        /* ---------------- Ải 2: Hiệp Lộ Tương Phùng ---------------- */

        void TtdSt2(DungeonState d, double dt, bool sec)
        {
            var v = d.Ttd;
            if (v.Merged)
            {
                var spl = MobAlive(v.BossId);
                if (spl == null) { TtdPass(d); return; }
                if (v.T >= v.NextB)
                {
                    // doSkill2: la hét, cấp tăng mỗi lần (tối đa 20)
                    v.NextB += ThongThien.ST2_SCREAM; v.Scream = Math.Min(20, v.Scream + 1); double pct = ThongThien.ScreamPct(v.Scream);
                    foreach (var a in TtdTeam()) if (Dist(a.X, a.Y, spl.X, spl.Y) <= ThongThien.ST2_SCREAM_R) v.Dot[a.Id] = (pct, ThongThien.ST2_SCREAM_T);
                    Log($"Sát Phá Lang la hét (cấp {v.Scream}): mất {Js.Grp(pct * 100)}% sinh lực mỗi giây trong {Js.Grp(ThongThien.ST2_SCREAM_T)} giây.", "bad");
                }
                return;
            }
            Actor qs = MobAlive(v.Boss2Id), pq = MobAlive(v.BossId), tl = MobAlive(v.Boss3Id);
            // callBoss: một trong ba xuống 20% sinh lực thì hợp thành Sát Phá Lang (cả ba gục cũng hợp)
            double P(Actor a) => a == null ? 0 : Math.Floor(100 * a.Hp / a.St.HpMax);
            if ((qs == null || P(qs) <= 20) || (pq == null || P(pq) <= 20) || (tl == null || P(tl) <= 20))
            {
                double avg = Math.Max(10, Math.Min(100, Math.Floor((P(qs) + P(pq) + P(tl)) / 3)));
                foreach (var a in new[] { qs, pq, tl }) if (a != null) TtdRemove(d, a.Id);
                var s = TtdSpawn(d, "Sát Phá Lang", "Sát Phá Lang", ThongThienGen.SPL[0], ThongThienGen.SPL[1], "boss"); s.Hp = Math.Max(1, s.St.HpMax * avg / 100);
                v.Merged = true; v.Dot.Clear(); TtdBoss(d, s);
                if (v.NextB <= v.T) v.NextB = Math.Ceiling(v.T / ThongThien.ST2_SCREAM) * ThongThien.ST2_SCREAM;
                Log($"Thất Sát, Phá Quân, Tham Lang hợp thể thành Sát Phá Lang ({Js.Grp(avg)}% sinh lực)!", "bad");
                return;
            }
            // Phá Quân: mỗi lần mất 10% sinh lực tối đa thì vô địch 6 giây
            if (v.PqInv > 0) { v.PqInv -= dt; if (pq != null) pq.Hp = Math.Max(pq.Hp, v.PqHold); }
            else if (pq != null && v.PqLast - pq.Hp >= pq.St.HpMax * ThongThien.ST2_PQ_STEP)
            {
                v.PqLast = pq.Hp; v.PqHold = pq.Hp; v.PqInv = ThongThien.ST2_PQ_INV;
                Log("Phá Quân vô địch trong chốc lát!", "bad");
            }
            if (sec && tl != null && tl.Hp <= tl.St.HpMax * ThongThien.ST2_TL_AT)
            {
                // Tham Lang dưới 50% sinh lực: mỗi giây đánh hút máu người gần nhất
                Actor tgt = null; double bd = 1.8;
                foreach (var a in TtdTeam()) { double q = Dist(a.X, a.Y, tl.X, tl.Y); if (q < bd) { bd = q; tgt = a; } }
                if (tgt != null) { double dmg = tl.St.Patk; ApplyDamage(tgt, dmg, false, tl.Id, false); tl.Hp = Math.Min(tl.St.HpMax, tl.Hp + dmg); }
            }
            if (qs != null && v.T >= v.NextA)
            {
                // doSkill3: Thất Sát nhảy tới một trong bốn chỗ
                v.NextA += ThongThien.ST2_JUMP; int k = (int)Math.Min(3, Math.Floor(TtdRng.Next() * 4));
                TtdWarp(qs, ThongThienGen.QS_JUMP[k * 2], ThongThienGen.QS_JUMP[k * 2 + 1]);
            }
        }

        /* ---------------- Ải 3: Như Mộng Nhược Tiên ---------------- */

        void TtdSt3(DungeonState d)
        {
            var v = d.Ttd; var b = MobAlive(v.BossId);
            if (b == null) { TtdPass(d); return; }
            if (v.T >= v.NextB)
            {
                // changeFish: hoa còn lại hóa một trong ba Mộng
                v.NextB += ThongThien.ST3_CHANGE;
                foreach (var f in TtdOf(d, "flower")) { int k = (int)Math.Min(2, Math.Floor(TtdRng.Next() * 3)); TtdSwap(d, f, ThongThien.DREAMS[k], ThongThien.DREAMS[k], "dream"); }
            }
            if (v.T >= v.NextA)
            {
                // callFish: Mộng còn sống về cạnh Phục Mộng, mười Ngạc Mộng Chi Hoa mọc ở chỗ cố định
                v.NextA += ThongThien.ST3_CALL;
                foreach (var m in TtdOf(d, "dream")) TtdWarp(m, b.X + TtdRng.Range(-1, 1), b.Y + TtdRng.Range(-1, 1));
                for (int i = 0; i < ThongThienGen.FISH.Length / 2; i++)
                {
                    var f = TtdSpawn(d, "Ngạc Mộng Chi Noãn", "Ngạc Mộng Chi Hoa", ThongThienGen.FISH[i * 2], ThongThienGen.FISH[i * 2 + 1], "flower");
                    f.St.PatkMin = f.St.PatkMax = f.St.Patk = f.St.MatkMin = f.St.MatkMax = f.St.Matk = 0;
                }
                Log("Phục Mộng: Nhìn xem Ngạc Mộng Chi Hoa đẹp quá, chúng sắp kết trái rồi! Phá hoa trước khi chúng hóa Mộng.", "bad");
            }
        }

        /* ---------------- Ải 4: Huyết Nhục Khổi Lỗi ---------------- */

        void TtdSt4(DungeonState d)
        {
            var v = d.Ttd; var b = MobAlive(v.BossId);
            if (b == null) { TtdPass(d); return; }
            if (v.T >= v.NextA)
            {
                // callFish: năm Huyết Nhục Khổi Lỗi ra ở năm chỗ, đi về tế đàn
                v.NextA += ThongThien.ST4_CALL;
                for (int i = 0; i < 5; i++)
                {
                    var p = TtdSpawn(d, "Thông Thiên Huyết Nhục Khổi Lỗi", "Huyết Nhục Khổi Lỗi", ThongThienGen.PUPPET[i * 2], ThongThienGen.PUPPET[i * 2 + 1], "puppet");
                    TtdWalk(d, p, ThongThienGen.PUPPET_GO[i * 2], ThongThienGen.PUPPET_GO[i * 2 + 1]);
                }
                Log("Huyết Nhục Khổi Lỗi kéo về Tế Đàn!", "bad");
            }
            if (v.T >= v.NextB)
            {
                // changeFish: con nào trong 15 ô thế giới quanh tế đàn hóa Huyết Ma Khổi Lỗi
                v.NextB += ThongThien.ST4_CHANGE;
                foreach (var p in TtdOf(d, "puppet"))
                    if (Dist(p.X, p.Y, ThongThienGen.ALTAR[0], ThongThienGen.ALTAR[1]) <= ThongThien.ST4_ALTAR_R) TtdSwap(d, p, "Thông Thiên Huyết Ma Khổi Lỗi", "Huyết Ma Khổi Lỗi", "huyetma");
            }
            if (v.T >= v.NextC)
            {
                // doSkill: Tất Yển về tế đàn, vùng 1635 sống 10 giây, mỗi giây mất 3% sinh lực tối đa
                v.NextC += ThongThien.ST4_AOE;
                TtdWarp(b, ThongThienGen.ALTAR[0], ThongThienGen.ALTAR[1]);
                var c = ThongThienGen.AOE4;
                TntZone(b, "Tất Yển phóng thích", c[0], c[1], ThongThien.ST4_AOE_R, 1, ThongThien.ST4_AOE_T, 1, 0, null, "#7d3c98");
                v.PctZones.Add(new[] { c[0], c[1], ThongThien.ST4_AOE_R, ThongThien.ST4_AOE_PCT, ThongThien.ST4_AOE_T + 1 });
                Log("Tất Yển phóng thích sát thương quanh Tế Đàn, hãy tránh xa!", "bad");
            }
        }

        /* ---------------- Ải 5: Thần Lư Luyện Ma ---------------- */

        void TtdSt5(DungeonState d)
        {
            var v = d.Ttd;
            // changeFish: kích hoạt Ma Kiếm theo thứ tự ở giây 2, 45, 90, 150
            while (v.Step < ThongThien.ST5_WAKE_T.Length && v.T >= ThongThien.ST5_WAKE_T[v.Step])
            {
                var names = new List<string>();
                for (int k = 0; k < ThongThien.ST5_WAKE_N[v.Step] && v.Woke < 9; k++, v.Woke++)
                {
                    int i = v.Order[v.Woke]; var dorm = MobAlive(v.SwordIds[i]); if (dorm == null) continue;
                    var s = TtdSwap(d, dorm, ThongThien.SWORDS[i], ThongThien.SWORDS[i], "sword"); v.SwordIds[i] = s.Id; names.Add(s.Name);
                }
                v.Step++;
                if (names.Count > 0) Log("Ma Kiếm thức tỉnh: " + string.Join(", ", names) + ".", "bad");
            }
            int alive = 0;
            for (int i = 0; i < 9; i++) if (MobAlive(v.SwordIds[i]) != null) alive++;
            if (alive == 0 && v.Woke >= 9) { Log("Chín Ma Kiếm đã bị phá, Lò luyện Tàng Kiếm tắt lửa.", "good"); TtdPass(d); return; }
            var cur = TtdOf(d, "sword"); TtdBoss(d, cur.Count > 0 ? cur[0] : null);
            if (v.T >= v.NextB)
            {
                // doSkill: Trạng thái Ma Kiếm lên mọi người trong 50 ô thế giới quanh lò
                v.NextB += ThongThien.ST5_BUFF;
                foreach (var a in TtdTeam())
                    if (Dist(a.X, a.Y, ThongThienGen.LO[0], ThongThienGen.LO[1]) <= ThongThien.ST5_BUFF_R)
                    {
                        a.Buffs.RemoveAll(b => b.Id == "ttd_makiem");
                        AddBuff(a, new Buff { Id = "ttd_makiem", Name = "Trạng thái Ma Kiếm", T = ThongThien.ST5_BUFF, Dur = ThongThien.ST5_BUFF, Good = true, AtkP = ThongThien.ST5_BUFF_ATK, Color = "#c0392b" });
                    }
                Refresh();
            }
        }

        /* ---------------- Ải 6: Sinh Tử Tương Y ---------------- */

        void TtdSt6(DungeonState d, bool sec)
        {
            var v = d.Ttd; Actor hac = MobAlive(v.BossId), bach = MobAlive(v.Boss2Id);
            if (hac == null && bach == null) { TtdPass(d); return; }
            if ((hac == null) != (bach == null))
            {
                int down = hac == null ? 0 : 1;
                if (v.ElderDown != down) { v.ElderDown = down; v.ElderT = 0; Log($"{(down == 0 ? "Hắc Trưởng Lão Tiêu Nguyệt" : "Bạch Trưởng Lão Tất Thiên")} gục! Hãy giết người còn lại trong vòng {Js.Grp(ThongThien.ST6_REVIVE)} giây!", "bad"); }
                TtdBoss(d, hac ?? bach);
                if (sec && (v.ElderT += 1) > ThongThien.ST6_REVIVE)
                {
                    // checkBoss: quá 20 giây thì người gục sống lại đủ máu ở chỗ cũ
                    var at = TtdAt(ThongThienGen.BOSS6, down);
                    var nb = TtdSpawn(d, down == 0 ? "Hắc Trưởng Lão Tiêu Nguyệt" : "Bạch Trưởng Lão Tất Thiên", down == 0 ? "Hắc Trưởng Lão Tiêu Nguyệt" : "Bạch Trưởng Lão Tất Thiên", at[0], at[1], "elder");
                    if (down == 0) v.BossId = nb.Id; else v.Boss2Id = nb.Id;
                    v.ElderDown = -1; v.ElderT = 0;
                    Log($"{nb.Name} sống lại!", "bad");
                }
                return;
            }
            if (v.T >= v.NextA)
            {
                // callFish: Thiên Sí Cổ từ chỗ Hắc chạy sang Bạch, Minh Hàn Cổ ngược lại
                v.NextA += ThongThien.ST6_GU;
                var g1 = TtdSpawn(d, "Thiên Sí Cổ", "Thiên Sí Cổ", hac.X, hac.Y, "gu"); v.Unkill.Add(g1.Id); TtdWalk(d, g1, bach.X, bach.Y);
                var g2 = TtdSpawn(d, "Minh Hàn Cổ", "Minh Hàn Cổ", bach.X, bach.Y, "gu"); v.Unkill.Add(g2.Id); TtdWalk(d, g2, hac.X, hac.Y);
                Log("Cổ Trùng được phóng thích, đừng giết, hãy tránh xa!", "bad");
            }
        }

        /* ---------------- Ải 7, ải ẩn 8 ---------------- */

        void TtdSt7(DungeonState d)
        {
            var v = d.Ttd;
            if (MobAlive(v.BossId) == null) { TtdPass(d); return; }
            // checkFish: hoa tới sát Nhậm Doanh Doanh hay tới đỉnh
            foreach (var role in new[] { "rose_r", "rose_p" })
                foreach (var r in TtdOf(d, role))
                    if (Dist(r.X, r.Y, ThongThienGen.QRS7[0], ThongThienGen.QRS7[1]) <= ThongThien.ST7_ROSE_R || Dist(r.X, r.Y, ThongThienGen.ROSE_GO[0], ThongThienGen.ROSE_GO[1]) <= ThongThien.ST7_ROSE_R) TtdRose(d, r, role);
            if (v.T >= v.NextA)
            {
                // callFish: năm hoa hồng (đỏ hay hồng ngẫu nhiên) chạy về đỉnh
                v.NextA += ThongThien.ST7_ROSE;
                for (int i = 0; i < 5; i++)
                {
                    bool red = TtdRng.Next() < 0.5;
                    var r = TtdSpawn(d, red ? "Tật Đố Chi Huyết Tường Vi" : "Tư Luyến Chi Phấn Mai Khôi", red ? ThongThien.ROSE_RED : ThongThien.ROSE_PINK, ThongThienGen.ROSE[i * 2], ThongThienGen.ROSE[i * 2 + 1], red ? "rose_r" : "rose_p");
                    TtdWalk(d, r, ThongThienGen.ROSE_GO[0], ThongThienGen.ROSE_GO[1]);
                }
                Log("Huyết Tường Vi, Phấn Mai Khôi xuất hiện rồi.", "bad");
            }
        }

        void TtdSt8(DungeonState d)
        {
            var v = d.Ttd; var b = MobAlive(v.BossId);
            // checkBoss: Thông Thiên Lão Tổ xuống 10% sinh lực là thắng
            if (b == null || b.Hp <= b.St.HpMax * ThongThien.ST8_WIN) { if (b != null) TtdRemove(d, b.Id); TtdPass(d); }
        }
    }
}
