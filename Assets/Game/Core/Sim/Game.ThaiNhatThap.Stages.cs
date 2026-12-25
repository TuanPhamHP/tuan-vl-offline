// Kịch bản sáu ải của Thái Nhất Tháp (script/missions/taiyi/stage/tstage01.lua tới tstage06.lua; research/thai-nhat-thap/tnt_rules.md mục 4).
// Mọi mốc tính theo giây đánh của ải (TntState.T); chiêu vùng của boss là Zone báo trước (T âm) với sát thương server quy ra hệ số trên lực đánh
// của người tung như Kiếm Đãng; đòn theo phần sinh lực tối đa bỏ qua phòng thủ, vô địch thì không mất. Vòng sáng Boss tiêu phòng ở cuối tệp.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ---------------- Công cụ chung ---------------- */

        /// <summary>Người của đội đang ở trong trận (người chơi, đồng đội còn sống, không đứng ở khu chết)</summary>
        List<Actor> TntTeam()
        {
            var l = new List<Actor>(); var v = Dungeon.Tnt;
            if (!Dead && !v.InDeath) l.Add(Player);
            foreach (var a in Allies) if (a.Hp > 0 && !TntNearDeath(a)) l.Add(a);
            return l;
        }
        /// <summary>Tối đa n người ngẫu nhiên của đội trong trận cách near không quá r ô (r ≤ 0 là cả sân)</summary>
        List<Actor> TntPick(int n, Actor near, double r)
        {
            var l = TntTeam(); if (near != null && r > 0) l.RemoveAll(a => Dist(a.X, a.Y, near.X, near.Y) > r);
            var g = TntRng; for (int i = l.Count - 1; i > 0; i--) { int j = (int)g.Int(0, i); var t = l[i]; l[i] = l[j]; l[j] = t; }
            if (l.Count > n) l.RemoveRange(n, l.Count - n);
            return l;
        }
        readonly Dictionary<string, SkillDef> tntSkills = new Dictionary<string, SkillDef>();
        /// <summary>Chiêu vùng của boss: báo trước delay giây, đứng dur giây, đánh mỗi every giây; sát thương server dmg quy ra hệ số trên lực đánh của owner</summary>
        Zone TntZone(Actor owner, string name, double x, double y, double r, double delay, double dur, double every, double dmg, Buff debuff, string color)
        {
            string k = name + (debuff == null ? "" : "#" + debuff.Id);
            if (!tntSkills.TryGetValue(k, out var sd)) { sd = new SkillDef { Id = "tnt_" + name, Name = name, Kind = "blast", Coef = 0, Debuff = debuff, Elem = owner?.Def?.Elem ?? "vo" }; tntSkills[k] = sd; }
            var z = new Zone { Id = nid++, X = x, Y = y, R = r, T = -delay, Dur = dur, Every = every, Next = 0, Owner = owner.Id, Skill = sd, Coef = dmg / Math.Max(1, owner.St.Patk), Fx = "nova", Color = color, Friendly = false };
            Zones.Add(z); return z;
        }
        /// <summary>Đòn theo phần sinh lực tối đa (imme_life_percent_damage): bỏ qua phòng thủ, vô địch thì không mất</summary>
        void TntPct(Actor src, Actor a, double pct) { if (a.Hp > 0 && pct > 0) ApplyDamage(a, a.St.HpMax * pct, false, src?.Id ?? 0, false); }
        static Buff TntRoot(double t) => new Buff { Id = "tnt_troi", Name = "Định thân", T = t, Dur = t, Good = false, Root = true, Color = "#c8b06a" };
        /// <summary>Kịch bản trói quái (CastState của script): đặt Src là chính nó để vòng sáng miễn khống chế không chặn</summary>
        void TntRootMob(Actor m, double t, string id = "tnt_troi") { var b = TntRoot(t); b.Id = id; b.Src = m.Id; AddBuff(m, b); }
        static Buff TntStun(string id, string name, double t) => new Buff { Id = id, Name = name, T = t, Dur = t, Good = false, Stun = true, Color = "#d0a0ff" };
        /// <summary>Quái chạy tới chỗ at (không đuổi người trên đường)</summary>
        void TntGo(Actor m, double[] at)
        {
            var dst = PathFind.NearestFree(Map, new Pt(at[0], at[1])) ?? new Pt(at[0], at[1]);
            var path = PathFind.FindPath(Map, new Pt(m.X, m.Y), dst);
            if (path.Count > 0) { m.Path = path; m.State = "move"; m.StateT = 0; m.Target = 0; }
        }
        static void TntWarp(Actor m, double x, double y) { m.X = m.Px = x; m.Y = m.Py = y; m.Path?.Clear(); }
        /// <summary>Thêm một quái gọi thêm của ải (sống life giây, 0 là tới hết ải)</summary>
        Actor TntAdd(DungeonState d, string key, string name, double x, double y, double life = 0)
        {
            var m = TntSpawn(d, key, name, x, y); d.Tnt.Adds.Add(m.Id); if (life > 0) d.Tnt.Life[m.Id] = life; return m;
        }
        /// <summary>Đặt d.BossId (khung trên đầu, auto nhắm) cho boss đang đánh được</summary>
        void TntSetBoss(DungeonState d, Actor b) { d.BossId = b?.Id ?? 0; d.BossUp = b != null; }

        /* ---------------- Mở trận ---------------- */

        /// <summary>Đầu pha đánh: boss đứng sẵn ở dạng nói chuyện (ải 1, 4, 6) hay chờ thoại xong mới ra; ải 5 mỗi người nhận một Ngưng Băng Quyết</summary>
        void TntStageStart(DungeonState d)
        {
            var v = d.Tnt; int m = v.Mode; v.Talked = false; v.Mark = 0; v.Wave = 1; v.A = v.B = v.C = -1; v.Cycle = 0;
            switch (d.Stage)
            {
                case 1: { var b = TntSpawn(d, ThaiNhatThap.M_XY(m), ThaiNhatThap.N_XY, ThaiNhatThapGen.BOSS[1][0], ThaiNhatThapGen.BOSS[1][1]); v.BossId = b.Id; v.Unkill.Add(b.Id); break; }
                case 4: { var b = TntSpawn(d, ThaiNhatThap.M_BIXIE(m), ThaiNhatThap.N_BIXIE, ThaiNhatThapGen.BOSS[4][0], ThaiNhatThapGen.BOSS[4][1]); v.BossId = b.Id; v.Unkill.Add(b.Id); break; }
                case 5: v.Nbq = 1; v.NbqCd = 0; Log("Nhận được 1 Ngưng Băng Quyết: dùng để vô địch 4 giây, chống Hoang Hỏa Chi Cầu.", "quest"); break;
                case 6: { var b = TntSpawn(d, ThaiNhatThap.M_YLFH(m), ThaiNhatThap.N_YLFH, ThaiNhatThapGen.BOSS[6][0], ThaiNhatThapGen.BOSS[6][1]); v.BossId = b.Id; v.Unkill.Add(b.Id); break; }
            }
        }

        /// <summary>Kịch bản của ải đang đánh (TickTnt gọi mỗi nhịp)</summary>
        void TntStage(DungeonState d, double dt)
        {
            var v = d.Tnt;
            if (!v.Talked)
            {
                if (v.T < ThaiNhatThap.TALK_T[d.Stage]) return;
                v.Talked = true; v.T = 0; TntTalkDone(d); return;
            }
            switch (d.Stage)
            {
                case 1: TntSt1(d, dt); break;
                case 2: TntSt2(d, dt); break;
                case 3: TntSt3(d, dt); break;
                case 4: TntSt4(d, dt); break;
                case 5: TntSt5(d, dt); break;
                case 6: TntSt6(d, dt); break;
            }
        }
        /// <summary>Hết thoại mở màn: boss thành địch hay mới ra; từ đây T đếm lại từ 0</summary>
        void TntTalkDone(DungeonState d)
        {
            var v = d.Tnt; int m = v.Mode; var B = ThaiNhatThapGen.BOSS;
            switch (d.Stage)
            {
                case 1: case 4: case 6:
                {
                    var b = MobAlive(v.BossId); if (b == null) break; v.Unkill.Remove(b.Id); TntSetBoss(d, b);
                    if (d.Stage == 1) v.A = ThaiNhatThap.ST1_BLAST_GAP;
                    if (d.Stage == 4) Log("Mộc Quế Anh: " + ThaiNhatThap.SAY_ST4, "chat");
                    if (d.Stage == 6) { v.A = ThaiNhatThap.ST6_BEAM_FIRST; Log("Mộc Quế Anh: " + ThaiNhatThap.SAY_ST6, "chat"); }
                    Log($"{b.Name} bắt đầu tấn công!", "bad"); break;
                }
                case 2:
                {
                    var b = TntSpawn(d, ThaiNhatThap.M_TYS1(m), ThaiNhatThap.N_TYS, B[2][0], B[2][1]); v.BossId = b.Id; TntSetBoss(d, b);
                    v.A = ThaiNhatThap.ST2_THUNDER_GAP; v.B = ThaiNhatThap.ST2_CUB_GAP; Log($"{b.Name} (Kinh Lôi) xuất hiện!", "bad"); break;
                }
                case 3:
                {
                    // Map được dọn, hai Tiên Phong bị mê hoặc thành boss phe địch
                    TntRemove(d, v.GuideId); TntRemove(d, v.Guide2Id); v.GuideId = v.Guide2Id = 0;
                    var mg = TntSpawn(d, ThaiNhatThap.M_MGY(m), ThaiNhatThap.N_MGY_BOSS, B[3][0], B[3][1]);
                    var yz = TntSpawn(d, ThaiNhatThap.M_YZB(m), ThaiNhatThap.N_YZB_BOSS, ThaiNhatThapGen.ST3_YZB[0], ThaiNhatThapGen.ST3_YZB[1]);
                    v.BossId = mg.Id; v.Boss2Id = yz.Id; TntSetBoss(d, mg);
                    v.A = ThaiNhatThap.ST3_SYNC; v.B = ThaiNhatThap.ST3_PUPPET_GAP; v.C = ThaiNhatThap.ST3_SWAP_GAP; v.Cycle = ThaiNhatThap.ST3_HEAVY_GAP; v.Shield = ThaiNhatThap.ST3_MEIMO_GAP;
                    Log(ThaiNhatThap.SAY_ST3, "bad"); break;
                }
                case 5:
                {
                    var b = TntSpawn(d, ThaiNhatThap.M_HHLJ(m), ThaiNhatThap.N_HHLJ, B[5][0], B[5][1]); v.BossId = b.Id; TntSetBoss(d, b);
                    // Bốn vòng tuần tra, mỗi vòng bốn Phong Bạo bắt đầu ở bốn điểm của vòng
                    for (int r = 0; r < ThaiNhatThapGen.ST5_PATROL.Length; r++)
                    {
                        var ring = ThaiNhatThapGen.ST5_PATROL[r]; int n = ring.Length / 2;
                        for (int j = 0; j < n; j++) v.Storms.Add(new[] { r, (j + 1) % n, ring[j * 2], ring[j * 2 + 1] });
                    }
                    v.A = 0; v.Mark = -1; Log($"{b.Name} xuất hiện! Lưu Kim Phong Bạo tuần tra quanh đài.", "bad"); break;
                }
            }
        }

        /* ---------------- Ải 1: Ngọc Tu La Tiêu Dịch ---------------- */

        void TntSt1(DungeonState d, double dt)
        {
            var v = d.Tnt; int md = v.Mode; var b = MobAlive(v.BossId);
            if (b == null) { TntBossDown(d); return; }
            // Mốc máu: hai Toái ảnh ở giữa sân, boss tàng hình (không giết được) và +300% công tới khi hạ hết Toái ảnh
            while (v.Mark < ThaiNhatThap.ST1_MARK.Length && b.Hp <= b.St.HpMax * ThaiNhatThap.ST1_MARK[v.Mark])
            {
                v.Mark++;
                for (int i = 0; i < ThaiNhatThap.ST1_SHARDS; i++) TntAdd(d, ThaiNhatThap.M_SHARD(md), ThaiNhatThap.N_SHARD, ThaiNhatThapGen.BOSS[1][0] + (i == 0 ? -1.5 : 1.5), ThaiNhatThapGen.BOSS[1][1]);
                v.Unkill.Add(b.Id); v.Flag = true;
                AddBuff(b, new Buff { Id = "tnt_xy_vodich", Name = "Tiêu Dịch Vô Địch", T = 9999, Dur = 9999, Good = true, AtkP = ThaiNhatThap.ST1_STEALTH_ATK, Color = "#c06aff" });
                Emit(new FxEvent { Fx = "whirl", X = b.X, Y = b.Y, Dir = 0, R = 2, Color = "#c06aff" });
                Log($"{b.Name} tung Tiêu Dịch Vô Địch, ẩn thân! Hạ hết {ThaiNhatThap.N_SHARD}.", "bad");
            }
            v.Adds.RemoveAll(id => MobAlive(id) == null);
            if (v.Flag && v.Adds.Count == 0) { v.Flag = false; v.Unkill.Remove(b.Id); b.Buffs.RemoveAll(x => x.Id == "tnt_xy_vodich"); Log($"{b.Name} hiện thân!", "quest"); }
            // Toái ảnh Cháy: 750 hay 300 sinh lực mỗi giây quanh mỗi Toái ảnh
            if ((v.C += dt) >= 1)
            {
                v.C = 0;
                foreach (var id in v.Adds)
                {
                    var s = MobAlive(id); if (s == null) continue;
                    foreach (var a in TntTeam()) if (Dist(a.X, a.Y, s.X, s.Y) < ThaiNhatThap.ST1_SHARD_BURN_R + a.R) ApplyDamage(a, ThaiNhatThap.D(md, ThaiNhatThap.ST1_SHARD_BURN_H, ThaiNhatThap.ST1_SHARD_BURN_N), false, s.Id, true);
                }
            }
            // Mỗi 10 giây Bạo toàn màn hình: tối đa 8 người trong 50 ô, mỗi chỗ nổ bán kính 9 ô thế giới
            if (v.T >= v.A)
            {
                v.A += ThaiNhatThap.ST1_BLAST_GAP;
                foreach (var a in TntPick(ThaiNhatThap.ST1_BLAST_MAX, b, 50 * ThaiNhatThap.WU))
                    TntZone(b, "Tiêu Dịch Bạo toàn màn hình", a.X, a.Y, ThaiNhatThap.ST1_BLAST_R, ThaiNhatThap.ST1_BLAST_DELAY, 0.3, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST1_BLAST_H, ThaiNhatThap.ST1_BLAST_N), null, "#c06aff");
            }
        }

        /* ---------------- Ải 2: Cửu Long Thôn Vân Thú ---------------- */

        /// <summary>Cột Thu Lôi gần người chơi nhất trong tầm nhặt; null khi không có</summary>
        public Actor TntNearRod()
        {
            if (!InTnt || Dungeon.Stage != 2) return null; var v = Dungeon.Tnt; Actor best = null; double bd = ThaiNhatThap.ST2_ROD_R;
            foreach (var id in v.Adds) { if (!v.Kind.TryGetValue(id, out var k) || k != 10) continue; var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        /// <summary>Vì sao chưa nhặt Cột Thu Lôi được; null là được: đứng gần cột, đợt này chưa nhặt</summary>
        public string TntRodWhy()
        {
            if (TntNearRod() == null) return "Không đứng gần Cột Thu Lôi nào.";
            if (Dead) return "Đang trọng thương.";
            return Dungeon.Tnt.Picked.Contains(Player.Id) ? "Đợt này đã nhặt một Cột Thu Lôi." : null;
        }
        /// <summary>Nhặt Cột Thu Lôi (tstage02.lua dòng 195 tới 221): vô địch 12 giây, mỗi người một cột mỗi đợt</summary>
        public bool TntRod()
        {
            var why = TntRodWhy(); if (why != null) { Log(why, "bad"); return false; }
            var r = TntNearRod(); Dungeon.Tnt.Picked.Add(Player.Id); TntRemove(Dungeon, r.Id);
            AddBuff(Player, new Buff { Id = "tnt_thulei", Name = "Cột Thu Lôi", T = ThaiNhatThap.ST2_ROD_INV, Dur = ThaiNhatThap.ST2_ROD_INV, Good = true, Inv = true, Color = "#9ad0ff" });
            Emit(new FxEvent { Fx = "thunder", X = Player.X, Y = Player.Y, Dir = 0, R = 1, Color = "#9ad0ff" });
            Rev++; return true;
        }

        void TntSt2(DungeonState d, double dt)
        {
            var v = d.Tnt; int md = v.Mode; var b = MobAlive(v.BossId);
            if (v.Wave == 1)
            {
                if (b == null) { TntBossDown(d); return; }
                // Hình 1 xuống 50%: đánh choáng toàn thể, tự chết sau 4 giây; 4 giây sau hình 2 mọc cùng chỗ
                if (b.Hp <= b.St.HpMax * ThaiNhatThap.ST2_HALF)
                {
                    v.Wave = 2; v.Shield = Math.Max(3000.0 / b.St.HpMax, b.Hp / b.St.HpMax); v.Cycle = ThaiNhatThap.ST2_MORPH_T * 2; v.Unkill.Add(b.Id);
                    foreach (var a in TntTeam()) AddBuff(a, TntStun("tnt_choang", "Đánh choáng toàn thể", ThaiNhatThap.ST2_STUN));
                    foreach (var id in new List<double>(v.Adds)) TntRemove(d, id);
                    Zones.RemoveAll(z => !z.Friendly);
                    Emit(new FxEvent { Fx = "nova", X = b.X, Y = b.Y, Dir = 0, R = 3, Color = "#ffd75a" });
                    Log($"{b.Name} đánh choáng toàn thể rồi biến hình!", "bad"); return;
                }
                // Mỗi 20 giây: mười Cột Thu Lôi, boss bị trói, sấm toàn màn hình 3 nhịp
                if (v.T >= v.A)
                {
                    v.A += ThaiNhatThap.ST2_THUNDER_GAP; v.Picked.Clear();
                    var rods = ThaiNhatThapGen.ST2_RODS;
                    for (int i = 0; i < rods.Length / 2; i++) { var r = TntProp(d, ThaiNhatThap.M_ROD, ThaiNhatThap.N_ROD, new[] { rods[i * 2], rods[i * 2 + 1] }); v.Adds.Add(r.Id); v.Kind[r.Id] = 10; v.Life[r.Id] = ThaiNhatThap.ST2_ROD_LIFE; }
                    TntRootMob(b, ThaiNhatThap.ST2_THUNDER_ROOT);
                    v.C = v.T + ThaiNhatThap.ST2_THUNDER_DELAY; v.Mark = (int)ThaiNhatThap.ST2_THUNDER_N_TICK;
                    // Đồng đội bot tự chạy tới cột gần nhất [Đ]: được vô địch như người nhặt
                    foreach (var a in Allies) if (a.Hp > 0) AddBuff(a, new Buff { Id = "tnt_thulei", Name = "Cột Thu Lôi", T = ThaiNhatThap.ST2_ROD_INV, Dur = ThaiNhatThap.ST2_ROD_INV, Good = true, Inv = true, Color = "#9ad0ff" });
                    Log("Mộc Quế Anh: " + ThaiNhatThap.SAY_ST2, "chat");
                }
                if (v.Mark > 0 && v.T >= v.C)
                {
                    v.Mark--; v.C += 1;
                    foreach (var a in TntTeam()) { TntPct(b, a, ThaiNhatThap.D(md, ThaiNhatThap.ST2_THUNDER_H, ThaiNhatThap.ST2_THUNDER_N)); Emit(new FxEvent { Fx = "thunder", X = a.X, Y = a.Y, Dir = 0, R = 1, Color = "#9ad0ff" }); }
                }
                // Mỗi 3 giây một Thôn Vân Thú nhỏ mọc chỗ một người ngẫu nhiên, bị trói; ai đứng sát thì nó nổ
                if (v.T >= v.B)
                {
                    v.B += ThaiNhatThap.ST2_CUB_GAP;
                    foreach (var a in TntPick(1, b, 50 * ThaiNhatThap.WU))
                    {
                        var c = TntAdd(d, ThaiNhatThap.M_CUB(md), ThaiNhatThap.N_CUB, a.X + 0.6, a.Y, ThaiNhatThap.ST2_CUB_LIFE);
                        TntRootMob(c, ThaiNhatThap.ST2_CUB_LIFE); v.Born[c.Id] = v.T; v.Kind[c.Id] = 11;
                    }
                }
                foreach (var id in new List<double>(v.Adds))
                {
                    if (!v.Kind.TryGetValue(id, out var k) || k != 11 || !v.Born.TryGetValue(id, out var born) || v.T - born < 1.5) continue;
                    var c = MobAlive(id); if (c == null) { TntRemove(d, id); continue; }
                    bool near = false; foreach (var a in TntTeam()) if (Dist(a.X, a.Y, c.X, c.Y) < 1.2 + a.R) { near = true; break; }
                    if (!near) continue;
                    // Cơ Giới Thú Nổ (1766): 3.000 sát thương và trói 3 giây quanh nó; nổ cạnh boss thì boss mất 2.000.000 [suy luận]
                    TntZone(b, "Cơ Giới Thú Nổ", c.X, c.Y, ThaiNhatThap.ST2_CUB_BOOM_R, 0.5, 0.3, 1, ThaiNhatThap.ST2_CUB_BOOM, TntRoot(3), "#ffb04a");
                    if (Dist(b.X, b.Y, c.X, c.Y) < ThaiNhatThap.ST2_CUB_BOOM_R + b.R) ApplyDamage(b, ThaiNhatThap.ST2_CUB_BOSS, false, Player.Id, false);
                    TntRemove(d, id);
                }
                return;
            }
            // Đang biến hình: 4 giây boss tự chết, 4 giây sau hình 2 mọc
            if (v.Cycle > 0)
            {
                double was = v.Cycle; v.Cycle -= dt;
                if (was > ThaiNhatThap.ST2_MORPH_T && v.Cycle <= ThaiNhatThap.ST2_MORPH_T && b != null) { v.Flag2 = true; v.C = b.X; v.LastHp = b.Y; TntRemove(d, b.Id); }
                if (v.Cycle <= 0)
                {
                    double x = v.Flag2 ? v.C : ThaiNhatThapGen.BOSS[2][0], y = v.Flag2 ? v.LastHp : ThaiNhatThapGen.BOSS[2][1];
                    var b2 = TntSpawn(d, ThaiNhatThap.M_TYS2(md), ThaiNhatThap.N_TYS, x, y); b2.Hp = Math.Max(3000, b2.St.HpMax * v.Shield);
                    v.BossId = b2.Id; TntSetBoss(d, b2); v.A = v.T + ThaiNhatThap.ST2_BOMB_GAP; v.Shield = 0;
                    Log($"{b2.Name} (Nghiệp Hỏa) xuất hiện!", "bad");
                }
                return;
            }
            if (b == null) { v.Fires.Clear(); TntBossDown(d); return; }
            // Hình 2, mỗi 15 giây: ba người bị gắn bom, 5 giây sau chỗ họ đứng mọc Lửa trại ở lại tới hết ải
            if (v.T >= v.A)
            {
                v.A += ThaiNhatThap.ST2_BOMB_GAP;
                foreach (var a in TntPick(ThaiNhatThap.ST2_BOMBS, b, 50 * ThaiNhatThap.WU))
                {
                    v.Bombs[a.Id] = ThaiNhatThap.ST2_BOMB_DELAY;
                    AddBuff(a, new Buff { Id = "tnt_bom", Name = "Pháo trồng đạn", T = ThaiNhatThap.ST2_BOMB_DELAY, Dur = ThaiNhatThap.ST2_BOMB_DELAY, Good = false, Color = "#ff7a2a" });
                }
                if (v.Bombs.ContainsKey(Player.Id)) Log("Mộc Quế Anh: " + ThaiNhatThap.SAY_ST2_BOMB, "chat");
            }
            foreach (var id in new List<double>(v.Bombs.Keys))
            {
                if ((v.Bombs[id] -= dt) > 0) continue;
                v.Bombs.Remove(id);
                var a = id == Player.Id ? Player : Allies.Find(x => x.Id == id); if (a == null) continue;
                v.Fires.Add(new[] { a.X, a.Y, 0 }); Emit(new FxEvent { Fx = "nova", X = a.X, Y = a.Y, Dir = 0, R = ThaiNhatThap.ST2_FIRE_R, Color = "#ff7a2a" });
            }
            // Đống Lửa Cháy: 35% hay 3% sinh lực tối đa mỗi giây quanh mỗi Lửa trại
            if ((v.Cycle -= dt) <= -1)
            {
                v.Cycle = 0;
                foreach (var f in v.Fires)
                {
                    Emit(new FxEvent { Fx = "nova", X = f[0], Y = f[1], Dir = 0, R = ThaiNhatThap.ST2_FIRE_R, Color = "#ff7a2a" });
                    foreach (var a in TntTeam()) if (Dist(a.X, a.Y, f[0], f[1]) < ThaiNhatThap.ST2_FIRE_R + a.R) TntPct(b, a, ThaiNhatThap.D(md, ThaiNhatThap.ST2_FIRE_H, ThaiNhatThap.ST2_FIRE_N));
                }
            }
        }

        /* ---------------- Ải 3: Phạn Thiên Chi Mộng ---------------- */

        void TntSt3(DungeonState d, double dt)
        {
            var v = d.Tnt; int md = v.Mode; bool hero = md == ThaiNhatThap.HERO;
            var mg = MobAlive(v.BossId); var yz = MobAlive(v.Boss2Id);
            if (mg == null && yz == null) { TntBossDown(d); return; }
            TntSetBoss(d, mg ?? yz);
            // Mỗi 2 giây máu hai người đặt bằng trung bình phần trăm; vòng sáng hồi máu của Mộc Quế Anh
            if (v.T >= v.A)
            {
                v.A += ThaiNhatThap.ST3_SYNC;
                if (mg != null && yz != null) { double p = (mg.Hp / mg.St.HpMax + yz.Hp / yz.St.HpMax) / 2; mg.Hp = Math.Max(1, mg.St.HpMax * p); yz.Hp = Math.Max(1, yz.St.HpMax * p); }
                if (mg != null) mg.Hp = Math.Min(mg.St.HpMax, mg.Hp + ThaiNhatThap.ST3_MGY_REGEN * ThaiNhatThap.ST3_SYNC);
            }
            // Mỗi 50 giây hai người bị trói 4 giây rồi đổi chỗ
            if (v.T >= v.C && mg != null && yz != null)
            {
                v.C += ThaiNhatThap.ST3_SWAP_GAP; TntRootMob(mg, ThaiNhatThap.ST3_SWAP_ROOT); TntRootMob(yz, ThaiNhatThap.ST3_SWAP_ROOT); v.Flag = true; v.LastHp = v.T + ThaiNhatThap.ST3_SWAP_ROOT;
                Log("Mộc Quế Anh và Dương Tôn Bảo sắp đổi chỗ!", "bad");
            }
            if (v.Flag && v.T >= v.LastHp)
            {
                v.Flag = false;
                if (mg != null && yz != null) { double x = mg.X, y = mg.Y; TntWarp(mg, yz.X, yz.Y); TntWarp(yz, x, y); }
            }
            // Mỗi 6 giây một Con Rối ở một trong sáu chỗ, tung ngay Bẫy Nổ (hất ngã)
            if (v.T >= v.B)
            {
                v.B += ThaiNhatThap.ST3_PUPPET_GAP;
                var pts = ThaiNhatThapGen.ST3_PUPPET; int k = (int)TntRng.Int(0, pts.Length / 2 - 1);
                var c = TntAdd(d, ThaiNhatThap.M_PUPPET, ThaiNhatThap.N_PUPPET, pts[k * 2], pts[k * 2 + 1], ThaiNhatThap.ST3_PUPPET_LIFE); TntRootMob(c, ThaiNhatThap.ST3_PUPPET_LIFE); v.Unkill.Add(c.Id);
                TntZone(mg ?? yz, "Bẫy Nổ", c.X, c.Y, ThaiNhatThap.ST3_PUPPET_R, ThaiNhatThap.ST3_PUPPET_DELAY, 0.3, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST3_PUPPET_H, ThaiNhatThap.ST3_PUPPET_N), TntStun("tnt_hatnga", "Hất ngã", 1.5), "#ffb04a");
            }
            if (!hero) return;
            // Bản Anh Hùng: mỗi 15 giây Dương Tôn Bảo tung Đả kích trầm trọng rồi Đánh bay lên người y đang nhắm (người gây sát thương nhiều nhất) [Đ]
            if (v.T >= v.Cycle && yz != null)
            {
                v.Cycle += ThaiNhatThap.ST3_HEAVY_GAP;
                var t = TntTeam().Find(a => a.Id == yz.Target) ?? (TntPick(1, yz, 0).Count > 0 ? TntPick(1, yz, 0)[0] : null);
                if (t != null)
                {
                    TntZone(yz, "Đả kích trầm trọng", t.X, t.Y, 1.2, 0.6, 0.3, 1, ThaiNhatThap.ST3_HEAVY, null, "#ff4a4a");
                    TntZone(yz, "Đánh bay", t.X, t.Y, 1.2, 1.2, 0.3, 1, ThaiNhatThap.ST3_HEAVY, TntStun("tnt_danhbay", "Đánh bay", 1), "#ff4a4a");
                }
            }
            // Mỗi 10 giây ba Mị Ma ở ba trong 32 chỗ phía tây nam sân
            if (v.T >= v.Shield)
            {
                v.Shield += ThaiNhatThap.ST3_MEIMO_GAP;
                var pts = ThaiNhatThapGen.ST3_MEIMO; var idx = new List<int>(); for (int i = 0; i < pts.Length / 2; i++) idx.Add(i);
                for (int i = 0; i < ThaiNhatThap.ST3_MEIMO_N && idx.Count > 0; i++)
                {
                    int j = (int)TntRng.Int(0, idx.Count - 1); int k = idx[j]; idx.RemoveAt(j);
                    var mm = TntAdd(d, ThaiNhatThap.M_MEIMO, ThaiNhatThap.N_MEIMO, pts[k * 2], pts[k * 2 + 1]); v.Kind[mm.Id] = 30;
                }
            }
            // Mỗi 2 giây: Mị Ma gần Dương Tôn Bảo hóa Mị Hoặc Vương (mỗi lần một con), gần Mộc Quế Anh thì nổ; từ 18 con trở lên là thua ải
            if (v.T >= v.Wave * ThaiNhatThap.ST3_SYNC)
            {
                v.Wave++;
                v.Adds.RemoveAll(id => MobAlive(id) == null);
                bool turned = false; int count = 0;
                foreach (var id in new List<double>(v.Adds))
                {
                    if (!v.Kind.TryGetValue(id, out var k) || (k != 30 && k != 31)) continue;
                    var mm = MobAlive(id); if (mm == null) continue; count++;
                    if (k != 30) continue;
                    if (!turned && yz != null && Dist(mm.X, mm.Y, yz.X, yz.Y) <= ThaiNhatThap.ST3_MEIMO_R)
                    {
                        turned = true; double x = mm.X, y = mm.Y; TntRemove(d, id);
                        var king = TntAdd(d, ThaiNhatThap.M_MEIKING, ThaiNhatThap.N_MEIKING, x, y); v.Kind[king.Id] = 31;
                        Log($"{ThaiNhatThap.N_MEIMO} hóa {ThaiNhatThap.N_MEIKING}!", "bad");
                    }
                    else if (mg != null && Dist(mm.X, mm.Y, mg.X, mg.Y) <= ThaiNhatThap.ST3_MEIMO_R)
                    {
                        TntZone(mg, "Mị Ma Nổ", mm.X, mm.Y, ThaiNhatThap.ST3_MEIMO_BOOM_R, 0.3, 0.3, 1, ThaiNhatThap.ST3_MEIMO_BOOM, TntStun("tnt_daylui", "Đẩy lùi", 0.8), "#ff6ad0");
                        TntRemove(d, id); count--;
                    }
                }
                if (mg != null && yz != null && Dist(mg.X, mg.Y, yz.X, yz.Y) <= ThaiNhatThap.ST3_MEIMO_R) Log("Hai người đứng gần nhau quá, mau tách họ ra!", "bad");
                if (count >= ThaiNhatThap.ST3_MEIMO_LOSE) { Log($"Có {count} Mị Ma, Mị Hoặc Vương trên sân!", "bad"); TntFail(d); }
            }
        }

        /* ---------------- Ải 4: Thần Thú Tịch Tà ---------------- */

        /// <summary>Nấm gần người chơi nhất trong 2 ô; null khi không có</summary>
        public Actor TntNearMush()
        {
            if (!InTnt || Dungeon.Stage != 4 || Dungeon.Tnt.Phase != "fight") return null; var v = Dungeon.Tnt; Actor best = null; double bd = 2;
            foreach (var id in v.Adds) { if (!v.Kind.TryGetValue(id, out var k) || k < 40 || k > 43) continue; var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        public string TntMushWhy() => TntNearMush() == null ? "Không đứng gần cây nấm nào." : Dead ? "Đang trọng thương." : null;
        /// <summary>Người chơi ăn nấm (tstage04.lua dòng 516 tới 586)</summary>
        public bool TntMush()
        {
            var why = TntMushWhy(); if (why != null) { Log(why, "bad"); return false; }
            TntEatMush(Dungeon, Player, TntNearMush()); Rev++; return true;
        }
        /// <summary>
        /// Một người ăn nấm: mất 4,5% hay 2% sinh lực mỗi giây trong 10 giây; Lục +1.000 lực đánh, Đỏ, Lam +100% công, cùng 30 giây; Đen không cho gì.
        /// Ăn đúng cây boss đang nhắm thì boss tìm cây kế
        /// </summary>
        void TntEatMush(DungeonState d, Actor who, Actor mush)
        {
            var v = d.Tnt; int c = v.Kind[mush.Id] - 40; bool hero = v.Mode == ThaiNhatThap.HERO;
            TntRemove(d, mush.Id);
            AddBuff(who, new Buff { Id = "tnt_nam_doc", Name = "Trúng độc nấm", T = ThaiNhatThap.ST4_EAT_LOSE_T, Dur = ThaiNhatThap.ST4_EAT_LOSE_T, Good = false, Dps = 0, Tick = 1, DpsHpP = hero ? ThaiNhatThap.ST4_EAT_HPP_H : ThaiNhatThap.ST4_EAT_HPP_N, Color = "#7aff6a" });
            if (c == ThaiNhatThap.GREEN) AddBuff(who, new Buff { Id = "tnt_nam_luc", Name = "Nấm Lục", T = ThaiNhatThap.ST4_EAT_BUFF_T, Dur = ThaiNhatThap.ST4_EAT_BUFF_T, Good = true, Dmg = ThaiNhatThap.ST4_EAT_DMG, Color = "#7aff6a" });
            else if (c == ThaiNhatThap.RED || c == ThaiNhatThap.BLUE) AddBuff(who, new Buff { Id = "tnt_nam_" + c, Name = ThaiNhatThap.MUSH_NAME[c], T = ThaiNhatThap.ST4_EAT_BUFF_T, Dur = ThaiNhatThap.ST4_EAT_BUFF_T, Good = true, AtkP = ThaiNhatThap.ST4_EAT_ATK, Color = c == ThaiNhatThap.RED ? "#ff6a6a" : "#6a9aff" });
            if (who == Player) Log($"Ăn {ThaiNhatThap.MUSH_NAME[c]}.", "info");
            if (v.Step.TryGetValue(v.BossId, out var tg) && tg == (int)mush.Id) v.Step.Remove(v.BossId);
        }
        /// <summary>Cây nấm boss nhắm: Đỏ, Lam, Lục, Đen theo thứ tự (tstage04.lua dòng 397 tới 442); null khi hết nấm</summary>
        Actor TntMushTarget(DungeonState d)
        {
            var v = d.Tnt;
            foreach (int want in new[] { ThaiNhatThap.RED, ThaiNhatThap.BLUE, ThaiNhatThap.GREEN, ThaiNhatThap.BLACK })
                foreach (var id in v.Adds) if (v.Kind.TryGetValue(id, out var k) && k == 40 + want) { var m = MobAlive(id); if (m != null) return m; }
            return null;
        }

        void TntSt4(DungeonState d, double dt)
        {
            var v = d.Tnt; int md = v.Mode; bool hero = md == ThaiNhatThap.HERO; var b = MobAlive(v.BossId);
            if (b == null) { TntBossDown(d); return; }
            // Khiên hút sát thương: phần máu mất từ nhịp trước được trả lại cho tới khi khiên hết (game gộp ngoại, nội [Đ])
            if (v.Shield > 0)
            {
                double lost = v.LastHp - b.Hp; if (lost > 0) { double k = Math.Min(lost, v.Shield); b.Hp += k; v.Shield -= k; if (v.Shield <= 0) Log("Khiên của Thần Thú Tịch Tà đã vỡ!", "quest"); }
                if (v.T >= v.C) { v.Shield = 0; }
            }
            v.LastHp = b.Hp;
            double cy = v.T % ThaiNhatThap.ST4_CYCLE, prev = (v.T - dt) % ThaiNhatThap.ST4_CYCLE; if (prev < 0) prev += ThaiNhatThap.ST4_CYCLE;
            bool At(double s) => prev < s && cy >= s || (cy < prev && s <= cy);
            // Giây 15: xóa nấm cũ, mọc 2 Nấm Đen và 4 nấm ngẫu nhiên ở 6 trong 8 chỗ; boss nhận khiên 60 giây
            if (At(ThaiNhatThap.ST4_MUSH_T))
            {
                foreach (var id in new List<double>(v.Adds)) if (v.Kind.TryGetValue(id, out var k) && k >= 40 && k <= 43) TntRemove(d, id);
                var pts = ThaiNhatThapGen.ST4_MUSH; var idx = new List<int>(); for (int i = 0; i < pts.Length / 2; i++) idx.Add(i);
                for (int i = 0; i < 6 && idx.Count > 0; i++)
                {
                    int j = (int)TntRng.Int(0, idx.Count - 1); int at = idx[j]; idx.RemoveAt(j);
                    int c = i < 2 ? ThaiNhatThap.BLACK : (int)TntRng.Int(1, 3);
                    var m = TntProp(d, ThaiNhatThap.M_MUSH[c], ThaiNhatThap.MUSH_NAME[c], new[] { pts[at * 2], pts[at * 2 + 1] }); v.Adds.Add(m.Id); v.Kind[m.Id] = 40 + c;
                }
                v.Shield = ThaiNhatThap.ST4_SHIELD; v.C = v.T + ThaiNhatThap.ST4_SHIELD_DUR; v.LastHp = b.Hp; v.Step.Remove(b.Id); v.Flag = false;
                Emit(new FxEvent { Fx = "whirl", X = b.X, Y = b.Y, Dir = 0, R = 2, Color = "#9ad8ff" });
                Log("Nấm mọc khắp sân! Thần Thú Tịch Tà dựng khiên.", "bad");
                // Đồng đội bot tự ăn các nấm màu cho boss chỉ còn Nấm Đen [Đ]
                foreach (var a in Allies)
                {
                    if (a.Hp <= 0) continue;
                    Actor pick = null; foreach (var id in v.Adds) if (v.Kind.TryGetValue(id, out var k) && k > 40 && k <= 43) { pick = MobAlive(id); if (pick != null) break; }
                    if (pick == null) break; TntEatMush(d, a, pick);
                }
            }
            // Giây 20: boss đi ăn cây nấm đầu tiên theo thứ tự Đỏ, Lam, Lục, Đen; giây 30 chưa tới thì được dịch tới
            if (At(ThaiNhatThap.ST4_GO_T)) v.Flag = true;
            if (v.Flag)
            {
                if (!v.Step.TryGetValue(b.Id, out var tid) || MobAlive(tid) == null)
                {
                    var t = TntMushTarget(d); if (t == null) v.Flag = false; else { v.Step[b.Id] = (int)t.Id; TntGo(b, new[] { t.X, t.Y }); }
                }
                if (v.Flag && v.Step.TryGetValue(b.Id, out tid))
                {
                    var t = MobAlive(tid);
                    if (t != null && cy >= ThaiNhatThap.ST4_WARP_T && Dist(b.X, b.Y, t.X, t.Y) > ThaiNhatThap.ST4_EAT_R) TntWarp(b, t.X + 0.8, t.Y);
                    if (t != null && Dist(b.X, b.Y, t.X, t.Y) <= ThaiNhatThap.ST4_EAT_R + 0.9) { v.Flag = false; TntBixieEat(d, b, v.Kind[t.Id] - 40); }
                }
            }
            // Mỗi 6 giây Tịch Tà Tử Đạn Bạo lên 3 người
            if (v.T >= v.A)
            {
                v.A = v.T + ThaiNhatThap.ST4_BLAST_GAP;
                foreach (var a in TntPick(ThaiNhatThap.ST4_BLAST_MAX, b, 50 * ThaiNhatThap.WU))
                    TntZone(b, "Tịch Tà Tử Đạn Bạo", a.X, a.Y, ThaiNhatThap.ST4_BLAST_R, ThaiNhatThap.ST4_BLAST_DELAY, 0.3, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST4_BLAST_H, ThaiNhatThap.ST4_BLAST_N), null, "#ff8a3a");
            }
        }
        /// <summary>Tịch Tà ăn nấm màu c (tstage04.lua dòng 331 tới 394), rồi mọi nấm còn lại bị xóa</summary>
        void TntBixieEat(DungeonState d, Actor b, int c)
        {
            var v = d.Tnt; bool hero = v.Mode == ThaiNhatThap.HERO;
            foreach (var id in new List<double>(v.Adds)) if (v.Kind.TryGetValue(id, out var k) && k >= 40 && k <= 43) TntRemove(d, id);
            v.Step.Remove(b.Id);
            switch (c)
            {
                case ThaiNhatThap.RED: AddBuff(b, new Buff { Id = "tnt_bixie_do", Name = "Nấm Đỏ", T = ThaiNhatThap.ST4_BUFF_T, Dur = ThaiNhatThap.ST4_BUFF_T, Good = true, Speed = ThaiNhatThap.ST4_RED_SPD, AtkP = ThaiNhatThap.ST4_RED_ATK, Color = "#ff6a6a" }); break;
                case ThaiNhatThap.GREEN: b.Hp = Math.Min(b.St.HpMax, b.Hp + b.St.HpMax * (hero ? ThaiNhatThap.ST4_GREEN_H : ThaiNhatThap.ST4_GREEN_N)); v.LastHp = b.Hp; break;
                case ThaiNhatThap.BLACK: v.Shield = 0; AddBuff(b, new Buff { Id = "tnt_bixie_den", Name = "Nấm Đen", T = ThaiNhatThap.ST4_BUFF_T, Dur = ThaiNhatThap.ST4_BUFF_T, Good = true, Speed = ThaiNhatThap.ST4_BLACK_SPD, Color = "#5a5a5a" }); break;
                case ThaiNhatThap.BLUE:
                {
                    var t = TntTeam().Find(a => a.Id == b.Target) ?? (TntTeam().Count > 0 ? TntTeam()[0] : null);
                    if (t != null) AddBuff(t, new Buff { Id = "tnt_bixie_lam", Name = "Băng phong", T = ThaiNhatThap.ST4_BLUE_T, Dur = ThaiNhatThap.ST4_BLUE_T, Good = false, Slow = ThaiNhatThap.ST4_BLUE_SLOW, Dps = 0, Tick = 1, DpsHpP = ThaiNhatThap.ST4_BLUE_HPP, Color = "#6a9aff" });
                    break;
                }
            }
            Log($"Thần Thú Tịch Tà ăn {ThaiNhatThap.MUSH_NAME[c]}" + (c == ThaiNhatThap.BLACK ? ", khiên vỡ!" : "!"), c == ThaiNhatThap.BLACK ? "quest" : "bad");
        }

        /* ---------------- Ải 5: Hoang Hỏa Lưu Kim ---------------- */

        void TntSt5(DungeonState d, double dt)
        {
            var v = d.Tnt; int md = v.Mode; var b = MobAlive(v.BossId);
            // Hoang Hỏa Lưu Kim gục: xóa Phong Bạo, 5 giây sau hóa Hoang Hỏa Lưu Kim Đao, thoại rồi qua ải
            if (b == null)
            {
                double bx = v.C >= 0 ? v.C : ThaiNhatThapGen.BOSS[5][0], by = v.LastHp > 0 ? v.LastHp : ThaiNhatThapGen.BOSS[5][1];
                v.Storms.Clear(); TntBossDown(d);
                var sw = TntProp(d, ThaiNhatThap.M_SWORD, ThaiNhatThap.N_SWORD, new[] { bx, by }); v.Adds.Add(sw.Id);
                return;
            }
            v.C = b.X; v.LastHp = b.Y;
            TntStorms(d, dt);
            v.A += dt; int sec = (int)Math.Floor(v.A);
            if (sec != v.Mark)
            {
                v.Mark = sec;
                // Đại Kim Đao: giây 0, 6, …, 60 đánh dấu dưới chân một người, 2 giây sau chém
                if (sec >= 0 && sec <= ThaiNhatThap.ST5_CUT_LAST && sec % (int)ThaiNhatThap.ST5_CUT_GAP == 0)
                    foreach (var a in TntPick(1, b, 0))
                        TntZone(b, "Đại Kim Đao", a.X, a.Y, ThaiNhatThap.ST5_CUT_R, ThaiNhatThap.ST5_CUT_DELAY, 0.3, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST5_CUT_H, ThaiNhatThap.ST5_CUT_N), null, "#ffd75a");
                // Giây 1, 16, 31, 46, 60: Hoang Hỏa Liệt Diệm hay Hoang Hỏa Chi Cầu (mỗi bên một nửa)
                if (Array.IndexOf(ThaiNhatThap.ST5_FIRE_AT, (double)sec) >= 0)
                {
                    if (TntRng.Chance(0.5))
                        TntZone(b, "Hoang Hỏa Liệt Diệm", b.X, b.Y, ThaiNhatThap.ST5_ARENA_R, ThaiNhatThap.ST5_FIRE_DELAY, 0.3, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST5_FLAME_H, ThaiNhatThap.ST5_FLAME_N), null, "#ff5a2a");
                    else
                    {
                        v.Flag2 = true; v.B = v.T + ThaiNhatThap.ST5_FIRE_DELAY; Log("Mộc Quế Anh: " + ThaiNhatThap.SAY_ST5_BALL, "bad");
                        // Đồng đội bot tự dùng Ngưng Băng Quyết [Đ]
                        foreach (var a in Allies) if (a.Hp > 0) AddBuff(a, new Buff { Id = "tnt_nbq", Name = "Ngưng Băng Quyết", T = ThaiNhatThap.NBQ_INV + ThaiNhatThap.ST5_FIRE_DELAY, Dur = ThaiNhatThap.NBQ_INV + ThaiNhatThap.ST5_FIRE_DELAY, Good = true, Inv = true, Color = "#9ad8ff" });
                    }
                }
            }
            if (v.Flag2 && v.T >= v.B)
            {
                v.Flag2 = false;
                foreach (var a in TntTeam()) TntPct(b, a, ThaiNhatThap.D(md, ThaiNhatThap.ST5_BALL_H, ThaiNhatThap.ST5_BALL_N));
                Emit(new FxEvent { Fx = "nova", X = b.X, Y = b.Y, Dir = 0, R = 6, Color = "#ff5a2a" });
            }
            // Từ giây 61 boss về giữa đài; tới nơi (hay giây 70) thì bị trói 10 giây, tung Hoang Hỏa Lưu Kim, bộ đếm về −10
            if (v.A >= ThaiNhatThap.ST5_ULT_GO && !v.Flag)
            {
                var c = ThaiNhatThapGen.ST5_CENTER; bool there = Dist(b.X, b.Y, c[0], c[1]) <= 1.2;
                if (!there && v.A < ThaiNhatThap.ST5_ULT_WARP) { if (b.Path == null || b.Path.Count == 0) TntGo(b, c); }
                else
                {
                    if (!there) TntWarp(b, c[0], c[1]);
                    TntRootMob(b, ThaiNhatThap.ST5_ULT_T);
                    TntZone(b, "Hoang Hỏa Lưu Kim", b.X, b.Y, ThaiNhatThap.ST5_ARENA_R, 1, ThaiNhatThap.ST5_ULT_T, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST5_ULT_H, ThaiNhatThap.ST5_ULT_N), null, "#ff3a1a");
                    Log("Hoang Hỏa Lưu Kim tung tuyệt chiêu Hoang Hỏa Lưu Kim!", "bad");
                    v.Flag = true; v.Cycle = v.T + ThaiNhatThap.ST5_ULT_T;
                }
            }
            if (v.Flag && v.T >= v.Cycle) { v.Flag = false; v.A = ThaiNhatThap.ST5_ULT_RESET; v.Mark = (int)ThaiNhatThap.ST5_ULT_RESET - 1; }
        }
        /// <summary>Lưu Kim Phong Bạo đi theo vòng tuần tra; chạm người thì người đó bị trói 3 giây (Lốc Xoáy Định Thân)</summary>
        void TntStorms(DungeonState d, double dt)
        {
            var v = d.Tnt; double step = ThaiNhatThap.ST5_STORM_SPD * dt; bool fx = (v.Shield += dt) >= 1.5; if (fx) v.Shield = 0;
            foreach (var s in v.Storms)
            {
                var ring = ThaiNhatThapGen.ST5_PATROL[(int)s[0]]; int n = ring.Length / 2, k = (int)s[1];
                double tx = ring[k * 2], ty = ring[k * 2 + 1], dx = tx - s[2], dy = ty - s[3], l = Math.Sqrt(dx * dx + dy * dy);
                if (l <= step) { s[2] = tx; s[3] = ty; s[1] = (k + 1) % n; } else { s[2] += dx / l * step; s[3] += dy / l * step; }
                if (fx) Emit(new FxEvent { Fx = "whirl", X = s[2], Y = s[3], Dir = 0, R = ThaiNhatThap.ST5_STORM_R, Color = "#d8c08a" });
                foreach (var a in TntTeam())
                    if (Dist(a.X, a.Y, s[2], s[3]) < ThaiNhatThap.ST5_STORM_R + a.R && !a.Buffs.Exists(x => x.Id == "tnt_locxoay"))
                    {
                        var bf = TntRoot(ThaiNhatThap.ST5_STORM_ROOT); bf.Id = "tnt_locxoay"; bf.Name = "Lốc Xoáy Định Thân"; AddBuff(a, bf);
                        Emit(new FxEvent { Fx = "whirl", X = s[2], Y = s[3], Dir = 0, R = 1, Color = "#ffd75a" });
                    }
            }
        }

        /* ---------------- Ải 6: Gia Luật Phi Hồng ---------------- */

        void TntSt6(DungeonState d, double dt)
        {
            var v = d.Tnt; int md = v.Mode; var b = MobAlive(v.BossId);
            if (b == null) { TntRemove(d, v.Boss2Id); v.Fires.Clear(); TntBossDown(d); return; }
            double hp = b.Hp / b.St.HpMax;
            // Bẫy ven sân: giẫm vào thì mọc 3 Đại Tống Anh Hồn, mỗi người cách nhau trên 5 giây
            var tr = ThaiNhatThapGen.ST6_TRAP;
            foreach (var a in TntTeam())
                for (int i = 0; i + 2 < tr.Length; i += 3)
                    if (Dist(a.X, a.Y, tr[i], tr[i + 1]) <= tr[i + 2] && (!v.TrapAt.TryGetValue(a.Id, out var at) || v.T - at > ThaiNhatThap.ST6_TRAP_GAP))
                    {
                        v.TrapAt[a.Id] = v.T;
                        for (int k = 0; k < ThaiNhatThap.ST6_SOULS; k++) TntAdd(d, ThaiNhatThap.M_SOUL(md), ThaiNhatThap.N_SOUL, a.X + TntRng.Range(-1, 1), a.Y + TntRng.Range(-1, 1));
                        if (a == Player) Log("Giẫm vào vùng hài cốt, Đại Tống Anh Hồn hiện ra!", "bad");
                        break;
                    }
            // Lần đầu xuống 65%: boss bị dịch về giữa và trói, bóng mọc chia máu
            if (v.Wave == 1 && hp <= ThaiNhatThap.ST6_HI)
            {
                v.Wave = 2; var c = ThaiNhatThapGen.ST6_CENTER; TntWarp(b, c[0], c[1]); TntRootMob(b, 600, "tnt_ylfh_troi");
                var s = TntSpawn(d, ThaiNhatThap.M_SHADOW, ThaiNhatThap.N_SHADOW, ThaiNhatThapGen.ST6_SHADOW[0], ThaiNhatThapGen.ST6_SHADOW[1]); s.Hp = s.St.HpMax * hp;
                TntRootMob(s, 600, "tnt_ylfh_troi");
                v.Boss2Id = s.Id; v.B = v.T + ThaiNhatThap.ST6_RING_GAP; v.C = v.T + ThaiNhatThap.ST6_FIRE_GAP; v.Cycle = v.T + 1;
                var perm = new int[ThaiNhatThapGen.ST6_FIRE.Length / 2]; for (int i = 0; i < perm.Length; i++) perm[i] = i;
                for (int i = perm.Length - 1; i > 0; i--) { int j = (int)TntRng.Int(0, i); var t = perm[i]; perm[i] = perm[j]; perm[j] = t; }
                v.Perm = perm; v.PermAt = 0;
                Log($"{b.Name} bị dịch về giữa sân, {ThaiNhatThap.N_SHADOW} hiện ra!", "bad");
            }
            // Lần đầu xuống 35%: bỏ trói, xóa bóng và mọi Liệt Hỏa; lại Lưu Quang Tuyệt Ảnh, Liệt Hỏa ở lại
            if (v.Wave == 2 && hp <= ThaiNhatThap.ST6_LO)
            {
                v.Wave = 3; b.Buffs.RemoveAll(x => x.Id == "tnt_ylfh_troi"); TntRemove(d, v.Boss2Id); v.Boss2Id = 0; v.Fires.Clear();
                v.A = v.T + ThaiNhatThap.ST6_BEAM_GAP; v.C = v.T + ThaiNhatThap.ST6_FIRE_FIRST; Log($"{b.Name} thoát trói!", "bad");
            }
            if (v.Wave != 2)
            {
                // Trên 65% và dưới 35%: mỗi 10 giây trói 4 giây, Lưu Quang Tuyệt Ảnh theo đường thẳng tới một người, Hồi Long Thương vào chỗ người đó
                if (v.T >= v.A)
                {
                    v.A = v.T + ThaiNhatThap.ST6_BEAM_GAP; TntRootMob(b, ThaiNhatThap.ST6_BEAM_ROOT);
                    foreach (var t in TntPick(1, b, 0))
                    {
                        double dx = t.X - b.X, dy = t.Y - b.Y, l = Math.Max(0.01, Math.Sqrt(dx * dx + dy * dy)); dx /= l; dy /= l;
                        for (double s = 1.2; s <= ThaiNhatThap.ST6_BEAM_LEN; s += 1.6)
                            foreach (int sg in new[] { 1, -1 })
                                TntZone(b, "Lưu Quang Tuyệt Ảnh", b.X + dx * s * sg, b.Y + dy * s * sg, ThaiNhatThap.ST6_BEAM_R, ThaiNhatThap.ST6_BEAM_DELAY, 0.3, 1, ThaiNhatThap.ST6_BEAM, null, "#ffe6a8");
                        TntZone(b, "Hồi Long Thương", t.X, t.Y, ThaiNhatThap.ST6_SPEAR_R, ThaiNhatThap.ST6_BEAM_DELAY + 0.5, 0.3, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST6_SPEAR_H, ThaiNhatThap.ST6_SPEAR_N), TntStun("tnt_daylui", "Đẩy lùi", 0.8), "#ffb04a");
                    }
                }
                if (v.Wave == 3) TntFireTick(d, dt);
                return;
            }
            // 35 tới 65%: mỗi giây chia máu với bóng; mỗi 3 giây vòng tròn nổ rồi cháy; mỗi 6 giây một Liệt Hỏa
            var sh = MobAlive(v.Boss2Id);
            if (v.T >= v.Cycle && sh != null)
            {
                v.Cycle = v.T + 1; double p = (hp + sh.Hp / sh.St.HpMax) / 2; b.Hp = Math.Max(1, b.St.HpMax * p); sh.Hp = Math.Max(1, sh.St.HpMax * p);
            }
            if (v.T >= v.B)
            {
                v.B = v.T + ThaiNhatThap.ST6_RING_GAP;
                double r = TntRng.Next(); var spots = new List<Pt>();
                if (r < 0.2) spots.Add(new Pt(b.X, b.Y));                                                                     // 1777: vòng lớn quanh boss
                else if (r < 0.4) for (int i = 0; i < 6; i++) spots.Add(new Pt(b.X + 4 * Math.Cos(i * Math.PI / 3), b.Y + 4 * Math.Sin(i * Math.PI / 3)));   // 1771: sáu vòng quanh boss
                else if (r < 0.7) foreach (var a in TntTeam()) spots.Add(new Pt(a.X, a.Y));                                    // 1772: dưới chân từng người
                else for (int i = 0; i < 8; i++) spots.Add(new Pt(b.X + TntRng.Range(-9, 9), b.Y + TntRng.Range(-9, 9)));       // 1773: tám chỗ ngẫu nhiên
                double rr = r < 0.2 ? ThaiNhatThap.ST6_RING_R * 2 : ThaiNhatThap.ST6_RING_R;
                foreach (var q in spots)
                {
                    TntZone(b, "Phi Hồng Viên Bạo", q.X, q.Y, rr, ThaiNhatThap.ST6_RING_DELAY, 0.3, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST6_RING_H, ThaiNhatThap.ST6_RING_N), null, "#ff6a3a");
                    TntZone(b, "Phi Hồng Viên Thiêu", q.X, q.Y, rr, ThaiNhatThap.ST6_RING_DELAY + 0.4, ThaiNhatThap.ST6_BURN_T, 1, ThaiNhatThap.D(md, ThaiNhatThap.ST6_BURN_H, ThaiNhatThap.ST6_BURN_N), null, "#ff9a3a");
                }
            }
            TntFireTick(d, dt);
        }
        /// <summary>Liệt Hỏa: mỗi 6 giây một đống ở chỗ kế trong hoán vị 23 chỗ; ai đứng trong thì hỗn loạn 3 giây (game dùng choáng [Đ])</summary>
        void TntFireTick(DungeonState d, double dt)
        {
            var v = d.Tnt;
            if (v.T >= v.C)
            {
                v.C = v.T + ThaiNhatThap.ST6_FIRE_GAP;
                if (v.Perm == null) { v.Perm = new int[ThaiNhatThapGen.ST6_FIRE.Length / 2]; for (int i = 0; i < v.Perm.Length; i++) v.Perm[i] = i; }
                int k = v.Perm[v.PermAt % v.Perm.Length]; v.PermAt++;
                v.Fires.Add(new[] { ThaiNhatThapGen.ST6_FIRE[k * 2], ThaiNhatThapGen.ST6_FIRE[k * 2 + 1], 1 });
            }
            v.Shield += dt;
            bool fx = v.Shield >= 1.5; if (fx) v.Shield = 0;
            foreach (var f in v.Fires)
            {
                if (fx) Emit(new FxEvent { Fx = "nova", X = f[0], Y = f[1], Dir = 0, R = ThaiNhatThap.ST6_FIRE_R, Color = "#ff4a1a" });
                foreach (var a in TntTeam())
                    if (Dist(a.X, a.Y, f[0], f[1]) < ThaiNhatThap.ST6_FIRE_R + a.R && !a.Buffs.Exists(x => x.Id == "tnt_honloan"))
                        AddBuff(a, TntStun("tnt_honloan", "Liệt Phùng Hỗn Loạn", ThaiNhatThap.ST6_CONFUSE));
            }
        }

        /* ---------------- Vòng sáng Boss tiêu phòng (Thái Nhất Tháp, Kiếm Đãng) ---------------- */

        /// <summary>Quái đang mang vòng sáng 1336 (mẫu server có chiêu này ở cấp 12)</summary>
        readonly HashSet<double> auraMobs = new HashSet<double>();
        double auraT;
        /// <summary>
        /// Đánh dấu m mang vòng sáng 1336 cấp lv (NPC光环持续.lua): mọi cấp miễn khống chế, miễn đẩy lùi; cấp lan chiêu con theo bảng
        /// state_diffuse_skill_effect (NpcAura.SUB): cấp 12 tỏa Boss tiêu phòng (boss削防.lua) ở đây, các cấp khác do phó bản dùng tự xử
        /// </summary>
        void NpcAuraOn(Actor m, int lv = NpcAura.BOSS_LV)
        {
            AddBuff(m, new Buff { Id = "npc_aura", Name = "Vòng sáng duy trì", Good = true, Immune = 1 });
            if (lv == NpcAura.BOSS_LV) auraMobs.Add(m.Id);
        }
        /// <summary>
        /// Mỗi nửa giây: người chơi, đồng đội đứng trong NpcAura.R ô quanh quái mang vòng sáng (thuộc phó bản mine) bị Boss tiêu phòng 1425: mất
        /// 600 điểm phòng thủ ngoại, 600 điểm phòng thủ nội, 50% né (chủ dự án chốt 25/12/2026 làm đúng server cho Thái Nhất Tháp và Kiếm Đãng)
        /// </summary>
        void BossAura(HashSet<double> mine, double dt)
        {
            if ((auraT += dt) < 0.5) return; auraT = 0;
            auraMobs.RemoveWhere(id => !mine.Contains(id));
            if (auraMobs.Count == 0) return;
            foreach (var id in auraMobs)
            {
                var m = MobAlive(id); if (m == null) continue;
                if (!Dead && Dist(m.X, m.Y, Player.X, Player.Y) <= NpcAura.R) NpcAuraHit(Player);
                foreach (var a in Allies) if (a.Hp > 0 && Dist(m.X, m.Y, a.X, a.Y) <= NpcAura.R) NpcAuraHit(a);
            }
        }
        void NpcAuraHit(Actor a)
        {
            var have = a.Buffs.Find(b => b.Id == NpcAura.ID);
            if (have != null) { have.T = NpcAura.T; return; }
            AddBuff(a, new Buff { Id = NpcAura.ID, Name = NpcAura.NAME, T = NpcAura.T, Dur = NpcAura.T, Good = false, Pdef = -NpcAura.PDEF, Mdef = -NpcAura.MDEF, Dodge = -NpcAura.DODGE, Color = "#8a6aff" });
        }
    }
}
