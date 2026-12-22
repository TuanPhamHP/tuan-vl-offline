// Phó bản Tàng Kiếm Sơn Trang (Data/TangKiem.cs, TangKiemGen.cs; chủ dự án 22/12/2026, làm từ ải 1 Sơn Môn). Vào ở Sứ giả Tàng Kiếm hoặc
// chat "đi tàng kiếm": đội từ 5 người, 5 hệ phái, cấp 50. Ải dùng chính map mẫu JX2 (jx901…), mỗi lần vào dựng lại quái từ đầu. Trong ải
// chết không mất kinh nghiệm, hồi sinh tại chỗ miễn phí; về thành, đổi map, hết 30 phút là ra khỏi phó bản. Không lưu: thoát game giữa ải
// thì lần sau vào lại ở thành.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Trạng thái một lượt phó bản đang chạy</summary>
    public sealed class DungeonState
    {
        public string Id; public int Stage; public double Lvl;
        /// <summary>Giây còn lại của ải; qua ải rồi thì là giây chờ trước khi tự về thành</summary>
        public double Left;
        /// <summary>Quái đã hạ trong ải, Chó canh, Gia đinh (kể cả phẫn nộ)</summary>
        public int Kills, DogKills, GiaDinh, AngryAt, KillsAtBoss;
        public bool BossUp, BossRage, Done;
        public double BossId, ChaosT; public int NextKnock;
        public string Back; public Pt BackAt;
        internal List<DungeonPoint> Points = new List<DungeonPoint>();
        internal HashSet<double> Mine = new HashSet<double>(), Counted = new HashSet<double>();
    }
    sealed class DungeonPoint { public TkSpawn S; public double Mob; public double Wait; public int Count; }

    public partial class Game
    {
        /// <summary>Phó bản đang chạy; null khi không ở trong phó bản</summary>
        public DungeonState Dungeon;
        Rng dunRng;
        Rng DunRng => dunRng ?? (dunRng = new Rng(0xd06e + nid));

        /// <summary>Lý do không vào được Tàng Kiếm (null là vào được)</summary>
        public string TangKiemWhy()
        {
            if (Dungeon != null) return "Đang ở trong phó bản.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null) return "Đang thử võ công, kết thúc thử rồi hãy vào.";
            if (!Town || Duel != null) return "Phải đứng trong thành mới vào được.";
            if (Allies.Count + 1 < TangKiem.MIN_PARTY) return $"Cần đội từ {TangKiem.MIN_PARTY} người (gõ \"pt đi tàng kiếm\" để lập đội).";
            var sects = new HashSet<string>(); if (C.Sect != "tanthu") sects.Add(C.Sect);
            foreach (var a in Allies) sects.Add(AllyDef(a).Sect);
            if (sects.Count < TangKiem.MIN_SECTS) return $"Đội cần đủ {TangKiem.MIN_SECTS} hệ phái khác nhau (đang có {sects.Count}).";
            if (C.Lvl < TangKiem.MIN_LVL) return $"Cần cấp {Js.Num(TangKiem.MIN_LVL)} trở lên.";
            foreach (var a in Allies) if (a.Lvl < TangKiem.MIN_LVL) return $"{a.Name} chưa tới cấp {Js.Num(TangKiem.MIN_LVL)}.";
            return null;
        }

        /// <summary>Vào ải 1 Tàng Kiếm Sơn Trang cùng cả đội</summary>
        public bool EnterTangKiem()
        {
            var why = TangKiemWhy(); if (why != null) { Log(why, "bad"); return false; }
            double top = C.Lvl; foreach (var a in Allies) top = Math.Max(top, a.Lvl);
            var d = new DungeonState { Id = "tangkiem", Stage = 1, Lvl = Math.Max(TangKiem.MIN_LVL, Math.Floor(top / 10) * 10), Back = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y) };
            Stop(); Channel = null;
            var e = TangKiemGen.ENTRY.TryGetValue(1, out var ep) ? new Pt(ep[0], ep[1]) : null;
            Enter(TangKiemGen.MAP[1], e);
            Dungeon = d; StartStage(d);
            Log($"Vào {TangKiem.NAME}, ải 1 {TangKiem.STAGE_NAME[1]}: đánh bại {TangKiem.ST1_KILLS} Gia đinh để gọi Tổng quản ngoại viện. Giới hạn 30 phút.", "quest");
            Emit(new QuestEvent()); Rev++;
            return true;
        }

        void StartStage(DungeonState d)
        {
            d.Left = TangKiem.STAGE_CYCLES * TangKiem.CYCLE; d.Kills = d.DogKills = d.GiaDinh = 0; d.BossUp = d.BossRage = d.Done = false; d.BossId = 0; d.NextKnock = 95;
            d.AngryAt = (int)DunRng.Int(TangKiem.ANGRY_LO, TangKiem.ANGRY_HI);
            d.Points.Clear(); d.Mine.Clear(); d.Counted.Clear();
            if (!TangKiemGen.SPAWN.TryGetValue(d.Stage, out var pts)) return;
            foreach (var s in pts)
            {
                if (s.Placed) { DunSpawn(d, s.Kind, s.X, s.Y); continue; }
                var p = new DungeonPoint { S = s }; d.Points.Add(p); p.Mob = DunSpawn(d, s.Kind, s.X, s.Y).Id; p.Count = 1;
            }
        }

        Actor DunSpawn(DungeonState d, string kind, double x, double y, double hpK = 1)
        {
            var at = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(TangKiem.MOBS[kind], d.Lvl, at.X, at.Y, false);
            if (hpK != 1) { m.St.HpMax = Js.Round(m.St.HpMax * hpK); m.Hp = m.St.HpMax; m.St.Patk *= hpK; m.St.Matk *= hpK; }
            d.Mine.Add(m.Id); return m;
        }

        /// <summary>Đích của ải cho auto: trùm khi đã ra, không thì quái của ải còn sống gần người chơi nhất; null khi không ở phó bản</summary>
        public Pt DungeonGoal()
        {
            var d = Dungeon; if (d == null || d.Done) return null;
            var p = Player; Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs)
            {
                if (m.Hp <= 0 || !d.Mine.Contains(m.Id)) continue;
                if (d.BossUp && m.Id == d.BossId) return new Pt(m.X, m.Y);
                double q = Dist(m.X, m.Y, p.X, p.Y); if (q < bd) { bd = q; best = m; }
            }
            return best == null ? null : new Pt(best.X, best.Y);
        }

        /// <summary>Rời phó bản: cả đội về chỗ cũ ở thành</summary>
        public void LeaveDungeon(string why = null)
        {
            var d = Dungeon; if (d == null) return; Dungeon = null;
            if (why != null) Log(why, "info");
            if (Map.Def.Id == TangKiemGen.MAP[d.Stage]) { Stop(); Enter(d.Back, d.BackAt); }
            Emit(new QuestEvent()); Rev++;
        }

        void TickDungeon(double dt)
        {
            var d = Dungeon; if (d == null) return;
            // Đổi map (về thành, hồi sinh ở thành, thần hành) là ra khỏi phó bản
            if (Map.Def.Id != TangKiemGen.MAP[d.Stage]) { Dungeon = null; Log($"Đã rời {TangKiem.NAME}.", "info"); Emit(new QuestEvent()); Rev++; return; }
            d.Left -= dt;
            if (d.Done) { if (d.Left <= 0) LeaveDungeon($"Rời {TangKiem.NAME}."); return; }
            if (d.Left <= 0) { LeaveDungeon($"Hết giờ vượt ải {TangKiem.STAGE_NAME[d.Stage]}, cả đội bị đưa về thành."); return; }
            // Đếm quái của ải vừa gục; duyệt theo chỉ số vì Gia đinh phẫn nộ, boss được thêm vào Mobs ngay trong vòng
            for (int i = 0, n = Mobs.Count; i < n; i++)
            {
                var m = Mobs[i];
                if (m.Hp > 0 || !d.Mine.Contains(m.Id) || !d.Counted.Add(m.Id)) continue;
                d.Kills++;
                if (m.Def.Id == "tk_cho")
                {
                    d.DogKills++;
                    if (d.DogKills == d.AngryAt && DunRng.Chance(TangKiem.ANGRY_P)) { DunSpawn(d, "tk_giadinh_no", m.X, m.Y); Log("Một Gia đinh phẫn nộ lao ra!", "bad"); }
                }
                if ((m.Def.Id == "tk_giadinh" || m.Def.Id == "tk_giadinh_no") && ++d.GiaDinh >= TangKiem.ST1_KILLS && !d.BossUp) SpawnBoss(d);
                if (m.Id == d.BossId) { StageClear(d); return; }
            }
            // Điểm sinh lại: mỗi điểm giữ một con, con cũ gục thì Period chu kỳ sau sinh con mới, tối đa Max lần
            foreach (var p in d.Points)
            {
                var cur = MobAlive(p.Mob); if (cur != null) continue;
                if (p.Count >= p.S.Max) continue;
                if (p.Wait <= 0) p.Wait = Math.Max(1, p.S.Period) * TangKiem.CYCLE;
                p.Wait -= dt;
                if (p.Wait <= 0) { p.Mob = DunSpawn(d, p.S.Kind, p.S.X, p.S.Y).Id; p.Count++; p.Wait = 0; }
            }
            if (d.BossUp) TickBoss(d, dt);
        }

        /// <summary>Đủ Gia đinh: Tổng quản ngoại viện xuất hiện ở chỗ của nó trong ải</summary>
        void SpawnBoss(DungeonState d)
        {
            var bp = TangKiemGen.BOSS.TryGetValue(d.Stage, out var b) ? b : new[] { Player.X, Player.Y };
            var boss = DunSpawn(d, TangKiem.BOSS[d.Stage], bp[0], bp[1]);
            d.BossUp = true; d.BossId = boss.Id; d.KillsAtBoss = d.Kills; d.ChaosT = TangKiem.CHAOS_EVERY;
            Log($"{boss.Name}: {TangKiem.BOSS_SHOUT[boss.Def.Id]}", "bad"); Emit(new QuestEvent()); Rev++;
        }

        void TickBoss(DungeonState d, double dt)
        {
            var b = MobAlive(d.BossId); if (b == null) return;
            // Tổng quản phẫn nộ: giết thêm nhiều quái sau khi boss ra thì boss được máu, công gấp 3
            if (!d.BossRage && d.Kills >= d.KillsAtBoss + TangKiem.BOSS_RAGE_KILLS)
            {
                d.BossRage = true;
                if (DunRng.Chance(TangKiem.BOSS_RAGE_P)) { double k = b.Hp / b.St.HpMax; b.St.HpMax *= 3; b.Hp = b.St.HpMax * k; b.St.Patk *= 3; b.St.Matk *= 3; Log(b.Name + " nổi giận!", "bad"); }
            }
            if (!Tr(b.Target)) return;
            // Hỗn loạn diện rộng định kỳ
            d.ChaosT -= dt;
            if (d.ChaosT <= 0)
            {
                d.ChaosT = TangKiem.CHAOS_EVERY;
                Emit(new FxEvent { Fx = "quake", X = b.X, Y = b.Y, Dir = 0, R = TangKiem.CHAOS_R, Color = "#c04aff" });
                foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < TangKiem.CHAOS_R + a.R)
                        AddBuff(a, new Buff { Id = "tk_chaos", Name = "Hỗn loạn", T = TangKiem.CHAOS_DUR, Dur = TangKiem.CHAOS_DUR, Stun = true, Src = b.Id, Good = false });
            }
            // Đánh lui diện rộng ở mỗi mốc 5% máu từ 95% xuống 5%
            double pct = b.Hp / b.St.HpMax * 100;
            if (d.NextKnock >= 5 && pct <= d.NextKnock)
            {
                // Hô ở mốc đầu và mỗi 25% để nhật ký không ngập (đòn đánh lui vẫn ra ở mọi mốc 5%)
                if (d.NextKnock == 95 || d.NextKnock % 25 == 0) Log($"{b.Name}: {TangKiem.KNOCK_SHOUT}", "bad");
                while (d.NextKnock >= 5 && pct <= d.NextKnock) d.NextKnock -= 5;
                Emit(new FxEvent { Fx = "whirl", X = b.X, Y = b.Y, Dir = 0, R = TangKiem.KNOCK_R, Color = "#ffcf5c" });
                foreach (var a in PartyActors()) if (a.Hp > 0 && Dist(a.X, a.Y, b.X, b.Y) < TangKiem.KNOCK_R + a.R) Knock(a, a.X - b.X, a.Y - b.Y, TangKiem.KNOCK);
            }
        }

        /// <summary>Người chơi và đồng đội</summary>
        IEnumerable<Actor> PartyActors() { yield return Player; foreach (var a in Allies) yield return a; }

        void StageClear(DungeonState d)
        {
            d.Done = true; d.Left = TangKiem.DONE_WAIT;
            double xp = Js.Round(World.MobXp(d.Lvl) * (TangKiem.STAGE_XP.TryGetValue(d.Stage, out var k) ? k : 40));
            GainXp(xp);
            Log($"Qua ải {d.Stage} {TangKiem.STAGE_NAME[d.Stage]}! Được {Js.Num(xp)} kinh nghiệm.", "good");
            // Đồ quý của boss (Tổng Quản khố): rơi xuống đất như đồ của quái
            if (DunRng.Chance(TangKiem.BossGoodP(d.Lvl)) && C.Bag.Count < Chars.BAG_MAX)
            {
                var it = NewItem(DunRng, C.NextId++, C.Sect, d.Lvl, 3, "pants", null, null); C.Bag.Add(it);
                Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log("Nhặt được đồ quý của Tổng quản: " + Items.ItemName(it) + ".", "good");
            }
            Log($"Ải sau chưa mở. Cả đội sẽ về thành sau {Js.Num(TangKiem.DONE_WAIT)} giây (gõ \"ra\" để về ngay).", "info");
            Emit(new QuestEvent()); Rev++;
        }
    }
}
