// Kịch bản từng ải của Lương Sơn (script/missions/liangshan/stage/stage_1.lua tới stage_6.lua, stagehide_1.lua, stagehide_2.lua; ls_rules.md mục 3):
// đợt quái mỗi 30 giây, rương hiệu ứng (ải 1), trợ thủ Lỗ Tuần Nghĩa (ải 2), săn và Khí Ngưng Thần Công (ải 3), công tắc và cơ quan (ải 4), bốn boss
// cùng Thiên thần hạ phàm (ải 5), boss trả lệnh từng con (ải 6), oẳn tù tì và khiêu chiến hiệp sĩ (ải ẩn).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Người của đội đang đứng (người chơi còn sống, đồng đội còn sống)</summary>
        List<Actor> LsTeam() { var l = new List<Actor>(); if (!Dead) l.Add(Player); foreach (var a in Allies) if (a.Hp > 0) l.Add(a); return l; }

        void LsStage(DungeonState d, double dt)
        {
            var v = d.Ls; int st = d.Stage, b = LsBase(d);
            // Đợt quái mỗi 30 giây (ải 1, 2, 4; ải ẩn hiệp sĩ 15 con mỗi điểm ở POS 1, 3, 5, 7)
            int[] wp = st == LuongSon.HIDE_KNIGHT ? LuongSon.KNIGHT_WAVE_POS : st <= 4 ? LuongSon.WAVE_POS[st] : null;
            int wn = st == LuongSon.HIDE_KNIGHT ? LuongSon.KNIGHT_WAVE : st <= 4 ? LuongSon.WAVE_N[st] : 0;
            if (wp != null && v.T >= v.WaveAt)
            {
                v.WaveAt += LuongSon.WAVE_GAP; var bang = LuongSonGen.SETS["bang"];
                foreach (int pi in wp)
                {
                    var p = LsPos(b, pi);
                    for (int i = 0; i < wn; i++) { var m = LsMob(d, bang[(int)LsRng.Int(0, bang.Length - 1)], null, p[0] + LsRng.Range(-1, 1), p[1] + LsRng.Range(-1, 1)); v.Adds.Add(m.Id); v.Life[m.Id] = LuongSon.WAVE_LIFE; v.Kind[m.Id] = 1; }
                }
            }
            switch (st)
            {
                case 1: LsSt1(d); break;
                case 2: LsSt2(d, dt); break;
                case 4: LsSt4(d, dt); break;
                case 5: LsSt5(d, dt); return;
                case LuongSon.HIDE_RPS: case LuongSon.HIDE_KNIGHT: return;
            }
            // Hạ boss chính là qua ải (hộ vệ, quái không cần giết)
            if (v.Bosses.Count > 0 && MobAlive(v.Bosses[0]) == null)
            {
                var id = v.Bosses[0]; var bm = Mobs.Find(m => m.Id == id); double x = bm?.X ?? double.NaN, y = bm?.Y ?? double.NaN;
                int bid = v.BossOf.TryGetValue(id, out var q) ? q : 0; LsTaskAdd(2, bid);
                if (st == 6)
                {
                    v.Kills++; d.BossId = id; LsPass(d, v.Kills, x, y);
                    if (v.Kills < LuongSon.ST6_MAX) { LsReviveAll(0); LsWait(d, 6); }
                }
                else LsPass(d, 0, x, y);
            }
        }

        /* ---------------- Ải 1: rương hiệu ứng ---------------- */

        void LsSt1(DungeonState d)
        {
            var v = d.Ls;
            if (v.T >= v.BuffAt)
            {
                v.BuffAt += LuongSon.WAVE_GAP;
                foreach (int pi in LuongSon.BUFF_POS)
                {
                    var p = LsPos(1, pi); int k = (int)LsRng.Int(0, 3);
                    var m = LsMob(d, LuongSonGen.SETS["ruong_mo"][0], LuongSon.BUFF_NAME[k], p[0], p[1]); m.St.HpMax = m.Hp = 5; m.Def = BoxDef(m.Def);
                    v.Adds.Add(m.Id); v.Life[m.Id] = LuongSon.BUFF_LIFE; v.Kind[m.Id] = 10 + k;
                }
            }
            // Rương bị đánh vỡ (còn hạn mà đã gục): người trong 10 ô thế giới nhận trạng thái 15 giây
            foreach (var id in new List<double>(v.Adds))
            {
                if (!v.Kind.TryGetValue(id, out var k) || k < 10 || k > 13 || MobAlive(id) != null) continue;
                var c = Mobs.Find(m => m.Id == id); double x = c?.X ?? 0, y = c?.Y ?? 0; LsRemove(d, id);
                foreach (var a in LsTeam())
                {
                    if (Math.Abs(a.X - x) + Math.Abs(a.Y - y) > LuongSon.BUFF_R) continue;
                    switch (k - 10)
                    {
                        case 0: AddBuff(a, new Buff { Id = "ls_ruong_vang", Name = "Rương vàng", T = LuongSon.BUFF_T, Dur = LuongSon.BUFF_T, Good = true, AtkP = LuongSon.BUFF_ATK, Color = "#ffd75a" }); break;
                        case 1: AddBuff(a, new Buff { Id = "ls_ruong_bac", Name = "Rương bạc", T = LuongSon.BUFF_T, Dur = LuongSon.BUFF_T, Good = true, PdefR = LuongSon.BUFF_DEF, MdefR = LuongSon.BUFF_DEF, Color = "#d8e0ff" }); break;
                        case 2: a.Mp = a.St.MpMax; break;
                        case 3: a.Hp = a.St.HpMax; break;
                    }
                }
                Log($"Đánh vỡ {LuongSon.BUFF_NAME[k - 10]}!", "good");
            }
        }
        /// <summary>Rương hiệu ứng không đánh lại, không đi</summary>
        static MobDef BoxDef(MobDef src) { src.Atk = 0; src.Spd = 0; src.Aggro = 0; return src; }

        /* ---------------- Ải 2: trợ thủ Lỗ Tuần Nghĩa ---------------- */

        public string LsHelperWhy(int type)
        {
            if (!InLs || Dungeon.Stage != 2 || Dungeon.Ls.Phase != "fight") return "Chỉ gọi trợ thủ khi đang đánh ở Khoái Hoạt Lâm.";
            var v = Dungeon.Ls; var w = MobAlive(v.WaitId); if (w == null || Dist(Player.X, Player.Y, w.X, w.Y) > 3) return "Đứng gần Lỗ Tuần Nghĩa mới gọi trợ thủ được.";
            if (type < 0 || type > 3) return "Không có trợ thủ này.";
            return v.HelperCd > 0 ? $"Còn {Js.Num(Math.Ceiling(v.HelperCd))} giây mới gọi lại được." : null;
        }
        /// <summary>Lỗ Tuần Nghĩa gọi trợ thủ (stage_2.lua dòng 69 tới 110): đứng ở POS 5 30 giây, hồi 30 giây</summary>
        public bool LsHelper(int type)
        {
            var why = LsHelperWhy(type); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ls; if (v.HelperId != 0) LsRemove(d, v.HelperId);
            var p = LsPos(2, LuongSon.HELPER_POS); var h = LsMob(d, LuongSonGen.SETS["tro_thu"][type], LuongSon.HELPER_NAME[type], p[0], p[1], true);
            v.HelperId = h.Id; v.HelperType = type; v.Adds.Add(h.Id); v.Life[h.Id] = LuongSon.HELPER_LIFE; v.Kind[h.Id] = 20 + type; v.HelperCd = LuongSon.HELPER_CD;
            Log($"Lỗ Tuần Nghĩa gọi {LuongSon.HELPER_NAME[type]}: {LuongSon.HELPER_SAY[type]}.", "quest"); Rev++; return true;
        }
        void LsSt2(DungeonState d, double dt)
        {
            var v = d.Ls; var h = MobAlive(v.HelperId); if (h == null) return;
            if ((v.Tick += dt) < 1) return; v.Tick = 0;
            // Vòng sáng của trợ thủ (1416 tới 1419) bán kính 13 ô thế giới
            if (v.HelperType == 0 || v.HelperType == 2)
                foreach (var a in LsTeam())
                {
                    if (Dist(a.X, a.Y, h.X, h.Y) > LuongSon.HELPER_R) continue;
                    if (v.HelperType == 0) AddBuff(a, new Buff { Id = "ls_hovuong", Name = "Hổ Vương", T = 1.5, Dur = 1.5, Good = true, AtkP = LuongSon.HELPER_ATK, Color = "#ffb04a" });
                    else { a.Hp = Math.Min(a.St.HpMax, a.Hp + a.St.HpMax * LuongSon.HELPER_HEAL); a.Mp = Math.Min(a.St.MpMax, a.Mp + a.St.MpMax * LuongSon.HELPER_HEAL); }
                }
            else
                foreach (var m in Mobs)
                {
                    if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id) || Dist(m.X, m.Y, h.X, h.Y) > LuongSon.HELPER_R) continue;
                    var bf = v.HelperType == 1 ? new Buff { Id = "ls_thachma", Name = "Thạch Ma", T = 1.5, Dur = 1.5, Good = false, Slow = LuongSon.HELPER_SLOW, Src = m.Id }
                        : new Buff { Id = "ls_thivuong", Name = "Thi Vương", T = 1.5, Dur = 1.5, Good = false, AtkP = -LuongSon.HELPER_WEAK, Src = m.Id };
                    AddBuff(m, bf);
                }
        }

        /* ---------------- Ải 3: săn, Khí Ngưng Thần Công ---------------- */

        /// <summary>"Thay bằng chúng ta cùng so tài" (stage_3.lua dòng 105 tới 115): săn 180 giây</summary>
        void LsHuntStart(DungeonState d)
        {
            var v = d.Ls; v.Phase = "hunt"; v.PhaseLeft = LuongSon.HUNT_T; v.T = 0; v.WaveAt = 0; v.RivalAt = LuongSon.RIVAL_GAP; v.Score = v.Rival = 0;
            Log("Bạn: Thay bằng chúng ta cùng so tài.", "chat-me");
            Log($"So tài săn bắn {Js.Num(LuongSon.HUNT_T)} giây: mỗi con thú hạ được +1 điểm cho đội.", "quest");
            Emit(new QuestEvent()); Rev++;
        }
        void LsHunt(DungeonState d, double dt)
        {
            var v = d.Ls;
            if (v.T >= v.WaveAt)
            {
                v.WaveAt += LuongSon.HUNT_GAP; var thu = LuongSonGen.SETS["thu"];
                for (int pi = 1; pi <= 9; pi++)
                {
                    var p = LsPos(3, pi);
                    for (int i = 0; i < LuongSon.HUNT_N; i++) { var m = LsMob(d, thu[(int)LsRng.Int(0, thu.Length - 1)], null, p[0] + LsRng.Range(-1, 1), p[1] + LsRng.Range(-1, 1)); v.Adds.Add(m.Id); v.Life[m.Id] = LuongSon.HUNT_LIFE; v.Kind[m.Id] = 3; }
                }
            }
            if (v.T >= v.RivalAt) { v.RivalAt += LuongSon.RIVAL_GAP; v.Rival += (int)LsRng.Int(LuongSon.RIVAL_MIN, LuongSon.RIVAL_MAX); }
            foreach (var id in new List<double>(v.Adds)) if (v.Kind.TryGetValue(id, out var k) && k == 3 && MobAlive(id) == null) { LsRemove(d, id); v.Score++; }
        }
        /// <summary>Hết giờ săn: đội từ bằng trở lên thì mọi người học tạm Khí Ngưng Thần Công; đội trưởng nói lại để khiêu chiến hảo hán</summary>
        void LsHuntEnd(DungeonState d)
        {
            var v = d.Ls; foreach (var id in new List<double>(v.Adds)) LsRemove(d, id);
            v.HuntDone = true; v.Qi = v.Score >= v.Rival; v.Phase = "wait"; v.PhaseLeft = LuongSon.WAIT_MAX; v.T = 0;
            Log(v.Qi ? $"Đội {v.Score} điểm, Trương Thanh và Hoa Vinh {v.Rival} điểm: thắng! Cả đội học tạm Khí Ngưng Thần Công." : $"Đội {v.Score} điểm, Trương Thanh và Hoa Vinh {v.Rival} điểm: thua, vẫn khiêu chiến tiếp được.", v.Qi ? "good" : "info");
            Log("Đội trưởng nói với Trương Thanh hay Hoa Vinh: \"Ta muốn khiêu chiến vị hảo hán Lương Sơn tiếp theo\".", "quest");
            Emit(new QuestEvent()); Rev++;
        }
        public string LsQiWhy()
        {
            if (!InLs || !Dungeon.Ls.Qi) return "Chưa học Khí Ngưng Thần Công.";
            if (Dungeon.Ls.Phase != "fight") return "Chỉ dùng khi đang khiêu chiến.";
            if (Dead) return "Đang trọng thương.";
            if (Dungeon.Ls.QiCd > 0) return "Chưa hồi chiêu.";
            return LsQiTarget() == null ? "Không có kẻ địch trong tầm." : null;
        }
        Actor LsQiTarget()
        {
            var d = Dungeon; var t = MobAlive(Player.Target);
            if (t != null && d.Mine.Contains(t.Id) && !d.Props.Contains(t.Id) && Dist(t.X, t.Y, Player.X, Player.Y) <= LuongSon.QI_R) return t;
            Actor best = null; double bd = LuongSon.QI_R;
            foreach (var m in Mobs) { if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id)) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        /// <summary>Khí Ngưng Thần Công (1424): 20.000 sát thương lên kẻ địch trong tầm, nhịp 18 khung</summary>
        public bool LsQi()
        {
            var why = LsQiWhy(); if (why != null) { Log(why, "bad"); return false; }
            var t = LsQiTarget(); Dungeon.Ls.QiCd = LuongSon.QI_CD;
            Emit(new FxEvent { Fx = "nova", X = t.X, Y = t.Y, Dir = 0, R = 1, Color = "#9ad8ff" });
            ApplyDamage(t, LuongSon.QI_DMG, false, Player.Id, false); Rev++; return true;
        }

        /* ---------------- Ải 4: công tắc và cơ quan ---------------- */

        public Actor LsNearSwitch()
        {
            if (!InLs || Dungeon.Stage != 4 || Dungeon.Ls.Phase != "fight") return null; var v = Dungeon.Ls; Actor best = null; double bd = LuongSon.SWITCH_R;
            foreach (var id in v.Adds) { if (!v.Kind.TryGetValue(id, out var k) || k < 40 || k > 43) continue; var m = MobAlive(id); if (m == null) continue; double q = Dist(m.X, m.Y, Player.X, Player.Y); if (q <= bd) { bd = q; best = m; } }
            return best;
        }
        public string LsSwitchWhy() => LsNearSwitch() == null ? "Không đứng gần công tắc nào." : Dead ? "Đang trọng thương." : Dungeon.Ls.SwitchUsed ? "Lần này đã bật cơ quan, chờ công tắc làm mới." : null;
        /// <summary>Bật công tắc (stage_4.lua dòng 93 tới 99): bị trói 1 giây, bốn cơ quan cùng loại hiện ở POS 2, 4, 6, 8 tới lần làm mới</summary>
        public bool LsSwitch()
        {
            var why = LsSwitchWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ls; int type = v.Kind[LsNearSwitch().Id] - 40;
            AddBuff(Player, new Buff { Id = "ls_congtac", Name = "Bật công tắc", T = 1, Dur = 1, Good = false, Root = true, Src = Player.Id });
            v.SwitchUsed = true; v.MachineType = type;
            foreach (int pi in LuongSon.MACHINE_POS) { var p = LsPos(4, pi); var m = LsMob(d, LuongSonGen.SETS["co_quan"][type], LuongSon.MACHINE_NAME[type], p[0], p[1], true); v.Adds.Add(m.Id); v.Kind[m.Id] = 50 + type; }
            Log($"Bật công tắc {LuongSon.MACHINE_NAME[type]}: bốn cơ quan hiện ra đánh kẻ địch.", "quest"); Rev++; return true;
        }
        void LsSt4(DungeonState d, double dt)
        {
            var v = d.Ls;
            // Mỗi 30 giây dựng lại bốn công tắc, cơ quan cũ biến mất
            if (v.T >= v.SwitchAt)
            {
                v.SwitchAt += LuongSon.WAVE_GAP; v.SwitchUsed = false; v.MachineType = -1;
                foreach (var id in new List<double>(v.Adds)) if (v.Kind.TryGetValue(id, out var k) && k >= 40 && k <= 53) LsRemove(d, id);
                for (int i = 0; i < 4; i++) { var p = LsPos(4, 14 + i); var m = LsMob(d, LuongSonGen.SETS["cong_tac"][i], null, p[0], p[1], true); v.Adds.Add(m.Id); v.Kind[m.Id] = 40 + i; v.Life[m.Id] = LuongSon.SWITCH_LIFE; }
            }
            if (v.MachineType < 0 || (v.Tick += dt) < LuongSon.MACHINE_GAP) return; v.Tick = 0;
            // Cơ quan (1423, 1421, 1420, 1422): mỗi cái đánh kẻ địch gần nhất trong tầm, mất phần sinh lực tối đa (boss nhận Skills.BOSS_HPP) kèm hiệu ứng
            int t = v.MachineType;
            foreach (var id in v.Adds)
            {
                if (!v.Kind.TryGetValue(id, out var k) || k != 50 + t) continue; var mc = MobAlive(id); if (mc == null) continue;
                Actor tg = null; double bd = LuongSon.MACHINE_R;
                foreach (var m in Mobs) { if (m.Hp <= 0 || !d.Mine.Contains(m.Id) || d.Props.Contains(m.Id)) continue; double q = Dist(m.X, m.Y, mc.X, mc.Y); if (q <= bd) { bd = q; tg = m; } }
                if (tg == null) continue;
                double pct = LuongSon.MACHINE_HPP[t] * (tg.Def?.Boss == true ? Skills.BOSS_HPP : 1);
                if (pct > 0) ApplyDamage(tg, tg.St.HpMax * pct, false, Player.Id, false);
                Buff fx = t == 0 ? new Buff { Id = "ls_quanloi", Name = "Hỗn loạn", T = 2, Dur = 2, Good = false, Stun = true }
                    : t == 1 ? new Buff { Id = "ls_diemduong", Name = "Diệm dương", T = 5, Dur = 5, Good = false, AtkSlow = 0.5, Crit = -0.5 }
                    : t == 2 ? new Buff { Id = "ls_lanhsuong", Name = "Lãnh sương", T = 5, Dur = 5, Good = false, Slow = 0.5 }
                    : new Buff { Id = "ls_tatphong", Name = "Tật phong", T = 3, Dur = 3, Good = false, Root = true };
                AddBuff(tg, fx);
                Emit(new FxEvent { Fx = "nova", X = tg.X, Y = tg.Y, Dir = 0, R = 0.8, Color = t == 0 ? "#9ad0ff" : t == 1 ? "#ff7a2a" : t == 2 ? "#bfe8ff" : "#d8c08a" });
            }
        }

        /* ---------------- Ải 5: bốn boss, Thiên thần hạ phàm ---------------- */

        void LsSt5(DungeonState d, double dt)
        {
            var v = d.Ls;
            // Mỗi 30 giây hồi sinh người gục, hồi đầy, vô địch 10 giây, trạng thái thần lại
            if ((v.Tick += dt) >= LuongSon.GOD_REVIVE) { v.Tick = 0; bool any = Dead || Allies.Exists(a => a.Hp <= 0); LsReviveAll(any ? LuongSon.GOD_INV : 0); LsGod(LuongSon.GOD_T); }
            foreach (var id in new List<double>(v.Bosses))
            {
                if (MobAlive(id) != null) continue;
                var bm = Mobs.Find(m => m.Id == id); double x = bm?.X ?? double.NaN, y = bm?.Y ?? double.NaN;
                int bid = v.BossOf.TryGetValue(id, out var q) ? q : 0; LsTaskAdd(2, bid);
                v.Bosses.Remove(id); v.Kills++; LsPass(d, v.Kills, x, y);
                if (v.Kills >= 4) return;
                d.BossId = v.Bosses.Count > 0 ? v.Bosses[0] : 0;
            }
        }

        /* ---------------- Ải ẩn Oẳn tù tì ---------------- */

        /// <summary>Đồng đội bot chơi luôn lúc mở ải (mỗi người tới hai thắng hay hai thua) [Đ]</summary>
        void LsRpsAllies(DungeonState d)
        {
            var v = d.Ls; v.RpsTeamWin = 0;
            foreach (var a in Allies) { int w = 0, l = 0; while (w < LuongSon.RPS_WIN && l < LuongSon.RPS_WIN) { double r = LsRng.Next(); if (r < 1.0 / 3) w++; else if (r < 2.0 / 3) l++; } if (w >= LuongSon.RPS_WIN) v.RpsTeamWin++; }
        }
        public string LsRpsWhy()
        {
            if (!InLs || Dungeon.Stage != LuongSon.HIDE_RPS || Dungeon.Ls.Phase != "fight") return "Chỉ chơi ở ải Oẳn tù tì.";
            var v = Dungeon.Ls; if (v.RpsDone) return "Đã chơi xong.";
            var w = MobAlive(v.WaitId); return w == null || Dist(Player.X, Player.Y, w.X, w.Y) > 3 ? "Đứng gần Nạp Na mới chơi được." : null;
        }
        /// <summary>Ra búa (0), kéo (1), bao (2) với Nạp Na (stagehide_1.lua dòng 109 tới 194); hòa thì ra lại</summary>
        public bool LsRps(int pick)
        {
            var why = LsRpsWhy(); if (why != null) { Log(why, "bad"); return false; }
            var d = Dungeon; var v = d.Ls; int npc = (int)LsRng.Int(0, 2);
            string say = $"Bạn ra {LuongSon.RPS_NAME[pick]}, Nạp Na ra {LuongSon.RPS_NAME[npc]}: ";
            if (pick == npc) Log(say + "hòa.", "info");
            else if ((pick + 1) % 3 == npc) { v.RpsWin++; Log(say + "thắng!", "good"); }
            else { v.RpsLose++; Log(say + "thua.", "bad"); }
            if (v.RpsWin >= LuongSon.RPS_WIN || v.RpsLose >= LuongSon.RPS_WIN)
            {
                v.RpsDone = true; if (v.RpsWin >= LuongSon.RPS_WIN) v.RpsTeamWin++;
                int need = Allies.Count + 1 <= 4 ? 1 : 2;
                Log(v.RpsTeamWin >= need ? $"Đội có {v.RpsTeamWin} người thắng Nạp Na!" : "Đội chưa thắng được Nạp Na.", "quest");
                LsPass(d, 0);
            }
            Rev++; return true;
        }
    }
}
