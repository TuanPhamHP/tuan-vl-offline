// Gọi hào kiệt Lương Sơn bằng Lương Sơn tín vật, Xuyên Vân Tiễn (Data/HoangKimGoi.cs, docs/thiet-ke/boss-hoang-kim.md mục 10): ở ba map quanh
// Phượng Tường, cấp 80 đã vào phái; rút LSB_NPC_SELECT ra Tiểu Boss, Boss Trung hay (hiếm, khi được phép) Boss Đại Hoàng Kim ở chỗ ra của map.
// Boss nhỏ, trung đứng ngay chỗ gọi, sống 5, 10 phút; người gọi hạ thì rương của riêng mình rơi ngay đó (thưởng A, B), sống 3 phút. Không lưu
// (như Boss Hoàng Kim): thoát game thì hào kiệt, rương đang có mất. Thân chỉ có khi người chơi đứng ở map đó. Gieo bằng HkRng, không đụng chuỗi
// chiến đấu; sim không tới cấp 80 nên không rơi tín vật.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Một hào kiệt hay rương của người gọi (không lưu): map, chỗ (ô sim), mốc hết (ms theo c.Epoch); hào kiệt (Boss null là rương), Boss Trung hay
    /// Tiểu Boss, sinh lực còn; rương: mẫu (BOX_C, D, E), tên hiện; id thân đang dựng
    /// </summary>
    public sealed class HgSummon
    {
        public string Map, Name; public double X, Y, End, Hp, ActorId; public HgBoss Boss; public bool Mid; public MobDef Box;
    }

    public partial class Game
    {
        /// <summary>Hào kiệt, rương người chơi đã gọi đang còn</summary>
        public readonly List<HgSummon> Hgs = new List<HgSummon>();

        /// <summary>Quái này là hào kiệt do người chơi gọi</summary>
        public bool IsHg(Actor m) { if (m == null || Hgs.Count == 0) return false; foreach (var s in Hgs) if (s.Boss != null && s.ActorId == m.Id) return true; return false; }
        HgSummon HgOf(double actorId) { if (actorId == 0) return null; foreach (var s in Hgs) if (s.ActorId == actorId) return s; return null; }
        bool HgCanShow(HgSummon s) => !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Map.Def.Id == s.Map;
        /// <summary>Hào kiệt hay rương ở map hiện tại cho khung HUD (hào kiệt còn sống trước); null khi không có</summary>
        public HgSummon HgHere()
        {
            HgSummon box = null;
            foreach (var s in Hgs) { if (s.Map != Map.Def.Id) continue; if (s.Boss != null) return s; box ??= s; }
            return box;
        }
        public Actor HgBody(HgSummon s) { if (s == null || s.ActorId == 0) return null; foreach (var m in Mobs) if (m.Id == s.ActorId) return m; return null; }
        public double HgLeft(HgSummon s) => s == null ? 0 : Math.Max(0, (s.End - C.Epoch) / 1000);
        public double HgHpMax(HgSummon s) => s?.Mid == true ? HoangKimGoi.HP_MID : HoangKimGoi.HP_SMA;

        /* ---------------- Rơi tín vật ---------------- */

        /// <summary>KillMob gọi: cấp 80 đã vào phái, hạ quái đúng của ba map quanh Phượng Tường thì 20% rơi 1 Lương Sơn tín vật (lsb_trigger.lua)</summary>
        void HgDrop(Actor m)
        {
            if (C.Lvl < HoangKim.MIN_LVL || C.Sect == "tanthu" || m?.Def == null || Map?.Def == null) return;
            if (!HoangKimGoi.DROP_MOBS.TryGetValue(Map.Def.Id, out var ids) || Array.IndexOf(ids, m.Def.Id) < 0) return;
            if (HkRng.Next() >= HoangKimGoi.DROP_P) return;
            HkGoods(HoangKimGoi.TIN_VAT, 1, false);
        }

        /* ---------------- Gọi ---------------- */

        double HgTinToday() => C.Mats[HoangKimGoi.K_TIN_DAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, C.Mats[HoangKimGoi.K_TIN_N]) : 0;
        double HgGoldToday() => C.Mats[HoangKimGoi.K_GOLD_DAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, C.Mats[HoangKimGoi.K_GOLD_N]) : 0;
        /// <summary>Số lần đã dùng tín vật hôm nay (ngày GMT+7 của đồng hồ game)</summary>
        public double HgTinUsed => HgTinToday();
        /// <summary>Giây còn phải chờ để gọi tiếp (hai món chung 120 giây)</summary>
        public double HgCd => Math.Max(0, (C.Mats[HoangKimGoi.K_CD] + HoangKimGoi.CD * 1000 - C.Epoch) / 1000);

        /// <summary>Vì sao chưa gọi được bằng món id (tín vật hay Xuyên Vân Tiễn); null là được (lsxinwu.lua, chuanyunjian.lua)</summary>
        public string HgSummonWhy(string id)
        {
            bool tin = id == HoangKimGoi.TIN_VAT;
            if (Testing != null || Duel != null || Dungeon != null || Bf != null) return "Hiện tại không thể sử dụng đạo cụ này.";
            if (HgCd > 0) return $"Đạo cụ còn {Js.Grp(Math.Ceiling(HgCd))} giây mới dùng lại được.";
            var lr = HkLrWhy(); if (lr != null) return lr;
            double need = tin ? HoangKimGoi.TIN_NEED : 1;
            if (GoodsAll(id) < need) return tin ? $"Số lượng Lương Sơn tín vật không đủ {Js.Grp(need)}." : "Số lượng Xuyên Vân Tiễn không đủ 1 cái.";
            if (tin && HgTinToday() >= HoangKimGoi.TIN_MAX) return $"Mỗi ngày sử dụng tối đa {Js.Grp(HoangKimGoi.TIN_MAX)} lần Lương Sơn tín vật.";
            if (Array.IndexOf(HoangKimGen.MAP, Map.Def.Id) < 0) return HoangKimGoi.WHY_MAP;
            foreach (var s in Hgs) if (s.Box != HoangKimGoi.BOX_E) return HoangKimGoi.WHY_BUSY;
            return null;
        }
        /// <summary>Boss Đại Hoàng Kim gọi ra được lúc này không (LSB_CreateBoss, LSB_Allow_GlodBoss, LSB_Is_Num_Allow)</summary>
        bool HgGoldOk()
        {
            if (!HkOn || (Hk != null && Hk.Live)) return false;
            double h = Math.Floor(((C.Epoch / 1000 + Economy.TZ_OFFSET_H * 3600) % 86400 + 86400) % 86400 / 3600);
            if (h >= HoangKimGoi.GOLD_OFF_FROM && h < HoangKimGoi.GOLD_OFF_TO) return false;
            return HgGoldToday() < HoangKimGoi.GOLD_MAX;
        }
        /// <summary>
        /// Gọi một hào kiệt bằng món id: trừ món, ghi lần dùng (tín vật), thời gian chờ; rút LSB_NPC_SELECT (6, 60, 934 trên 1000), trúng Boss Đại
        /// Hoàng Kim mà không được phép thì random(2, 3). Boss Đại Hoàng Kim ra ở chỗ ra của map (cùng luật đợt Boss Hoàng Kim) và để lại Bảo Rương Hoàng
        /// Kim ở chỗ gọi; Boss Trung, Tiểu Boss đứng ngay chỗ gọi
        /// </summary>
        public bool HgSummonUse(string id)
        {
            var why = HgSummonWhy(id); if (why != null) { Log(why, "bad"); return false; }
            bool tin = id == HoangKimGoi.TIN_VAT; var c = C; var m = c.Mats; double day = Economy.DayOf(c.Epoch);
            TakeGoods(id, tin ? HoangKimGoi.TIN_NEED : 1);
            if (tin) { m[HoangKimGoi.K_TIN_N] = HgTinToday() + 1; m[HoangKimGoi.K_TIN_DAY] = day; }
            m[HoangKimGoi.K_CD] = c.Epoch;
            var rng = HkRng; double x = Math.Floor(rng.Next() * HoangKimGoi.SELECT_RAND) + 1;
            int kind = x <= HoangKimGoi.W_GOLD ? 1 : x <= HoangKimGoi.W_GOLD + HoangKimGoi.W_MID ? 2 : 3;
            if (kind == 1 && !HgGoldOk()) kind = rng.Next() < 0.5 ? 2 : 3;
            var p = Player;
            if (kind == 1)
            {
                m[HoangKimGoi.K_GOLD_N] = HgGoldToday() + 1; m[HoangKimGoi.K_GOLD_DAY] = day;
                int spot = Array.IndexOf(HoangKimGen.MAP, Map.Def.Id), bi = HkPickBoss(rng.Next());
                HkStartSummoned(spot, bi);
                Hgs.Add(new HgSummon { Map = Map.Def.Id, X = p.X, Y = p.Y, End = c.Epoch + HoangKimGoi.BOX_LIFE * 1000, Box = HoangKimGoi.BOX_E, Name = "Bảo Rương Hoàng Kim của " + c.Name });
                Log($"Boss Đại Hoàng Kim {HoangKim.BOSSES[bi].Name} trốn thoát, đánh rơi Bảo Rương Hoàng Kim.", "good");
                HkNews(HoangKimGoi.SayGold(c.Name, HoangKim.BOSSES[bi].Name, HoangKim.MapName(spot)));
            }
            else
            {
                bool mid = kind == 2; var b = HoangKimGoi.Pick(mid ? HoangKimGoi.MID : HoangKimGoi.SMA, rng.Next());
                Hgs.Add(new HgSummon { Map = Map.Def.Id, X = p.X, Y = p.Y, End = c.Epoch + (mid ? HoangKimGoi.LIFE_MID : HoangKimGoi.LIFE_SMA) * 1000, Boss = b, Mid = mid, Hp = mid ? HoangKimGoi.HP_MID : HoangKimGoi.HP_SMA, Name = b.Name });
                Log(mid ? HoangKimGoi.SayMid(b.Name) : HoangKimGoi.SaySma(b.Name), "good");
            }
            TickHg(); Rev++; return true;
        }
        /// <summary>Hào kiệt Boss Đại Hoàng Kim theo trọng số LSB_NPC_GOLD_BOSS ứng số r trong [0, 1)</summary>
        static int HkPickBoss(double r)
        {
            double x = Math.Floor(r * 1000) + 1, pos = 0;
            for (int i = 0; i < HoangKim.BOSSES.Length; i++) { if (x > pos && x <= pos + HoangKim.BOSSES[i].W) return i; pos += HoangKim.BOSSES[i].W; }
            return 0;
        }

        /* ---------------- Mỗi nhịp ---------------- */

        /// <summary>Hết giờ thì bỏ; dựng thân khi người chơi ở map đó, rời map thì giữ máu; hào kiệt gục ở ApplyDamage (HgDie)</summary>
        void TickHg()
        {
            if (Hgs.Count == 0) return; double now = C.Epoch; bool changed = false;
            for (int i = Hgs.Count - 1; i >= 0; i--)
            {
                var s = Hgs[i]; var body = HgBody(s); if (body == null) s.ActorId = 0;
                // Thân hết máu mà chưa qua ApplyDamage (chiêu đặt máu thẳng): coi như người chơi hạ, như Boss Hoàng Kim
                if (body != null && s.Boss != null && body.Hp <= 0) { if (body.State != "dead") { HgDie(body, Player.Id); changed = true; } continue; }
                if (now >= s.End)
                {
                    if (body != null) { Mobs.Remove(body); if (Order != null && Order.Target == body.Id) Order = null; }
                    if (s.Boss != null && !Away) Log($"{s.Name} đã bỏ đi.", "info");
                    Hgs.RemoveAt(i); changed = true; continue;
                }
                if (!HgCanShow(s)) { if (body != null) { if (s.Boss != null) s.Hp = Math.Max(1, body.Hp); Mobs.Remove(body); s.ActorId = 0; if (Order != null && Order.Target == body.Id) Order = null; changed = true; } continue; }
                if (body == null)
                {
                    var at = PathFind.NearestFree(Map, new Pt(s.X, s.Y)) ?? new Pt(s.X, s.Y);
                    if (s.Boss != null)
                    {
                        body = MkMob(s.Boss.Mob, HoangKimGoi.LVL, at.X, at.Y, false, false); var st = body.St;
                        st.HpMax = HgHpMax(s); st.PatkMin = st.MatkMin = HoangKimGoi.ATK_MIN; st.PatkMax = st.MatkMax = HoangKimGoi.ATK_MAX; st.Patk = st.Matk = (HoangKimGoi.ATK_MIN + HoangKimGoi.ATK_MAX) / 2;
                        st.Pdef = st.Mdef = HoangKimGoi.DEF; st.PdefP = st.MdefP = HoangKimGoi.DEF_P; st.DodgeR = HoangKimGoi.DODGE; st.AccR = HoangKimGoi.ACC;
                        body.Hp = Math.Max(1, Math.Min(s.Hp, st.HpMax));
                    }
                    else { body = MkMob(s.Box, 1, at.X, at.Y, false, false); body.Dir = 0.6; body.Name = s.Name; }
                    s.ActorId = body.Id; changed = true;
                }
                else if (s.Boss != null) s.Hp = body.Hp;
                if (s.Boss == null) { body.Hp = body.St.HpMax; body.Target = 0; body.Path.Clear(); }
            }
            if (changed) Rev++;
        }

        /// <summary>
        /// Hào kiệt gục (ApplyDamage gọi thay KillMob): không kinh nghiệm, không đồ rơi như mẫu server; người chơi (hay đồng đội) ra đòn cuối thì rương
        /// của người gọi rơi ngay chỗ người chơi đứng (sma_boss_death.lua, mid_boss_death.lua), bot giang hồ hạ thì không có rương
        /// </summary>
        void HgDie(Actor a, double src)
        {
            var s = HgOf(a.Id); if (s == null) return;
            a.Hp = 0; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0;
            C.Stat.Kills++; if (s.Mid) C.Stat.Bosses++;
            bool ours = BsmOurs(src);
            if (ours) SkKill(true);
            Emit(new KillEvent { Mob = a.Def.Id, Name = a.Name, Boss = s.Mid, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
            Hgs.Remove(s);
            if (ours && !Away)
            {
                var p = Player;
                Hgs.Add(new HgSummon { Map = Map.Def.Id, X = p.X, Y = p.Y, End = C.Epoch + HoangKimGoi.BOX_LIFE * 1000, Box = s.Mid ? HoangKimGoi.BOX_D : HoangKimGoi.BOX_C, Name = s.Mid ? "Đại Bảo Rương của " + C.Name : C.Name + " Bảo Rương" });
                Log($"Đã hạ {s.Name}, rương rơi ngay chỗ đứng.", "good");
            }
            Rev++;
        }

        /* ---------------- Mở rương ---------------- */

        /// <summary>Rương của người gọi gần nhất trong tầm mở; null khi không có</summary>
        public Actor HgNearBox()
        {
            var p = Player; Actor best = null; double bd = HoangKim.OPEN_R;
            foreach (var s in Hgs)
            {
                if (s.Boss != null || s.ActorId == 0) continue; double d = Dist(p.X, p.Y, s.X, s.Y);
                if (d <= bd) foreach (var o in Mobs) if (o.Id == s.ActorId) { best = o; bd = d; break; }
            }
            return best;
        }
        /// <summary>Vì sao chưa mở được rương (quái làm vật id); null là được (box_c.lua, box_d.lua, box_e.lua: cấp 80 đã vào phái, hành trang còn chỗ)</summary>
        public string HgOpenWhy(double actorId)
        {
            var s = HgOf(actorId); if (s == null || s.Boss != null) return "Bảo rương đã biến mất.";
            if (Dead) return "Đang trọng thương.";
            if (Dist(Player.X, Player.Y, s.X, s.Y) > HoangKim.OPEN_R) return "Đứng gần " + s.Name + " hơn mới mở được.";
            var lr = HkLrWhy(); if (lr != null) return lr;
            if (Chars.BagFull(C)) return "Không gian hành trang không đủ.";
            return null;
        }
        /// <summary>Mở rương: Bảo Rương thưởng A, Đại Bảo Rương thưởng B (như rương quanh Boss Hoàng Kim, không chờ 60 giây), Bảo Rương Hoàng Kim thưởng cố định C và một lượt bảng C</summary>
        public bool HgOpen(double actorId)
        {
            var why = HgOpenWhy(actorId); if (why != null) { Log(why, "bad"); return false; }
            var s = HgOf(actorId); var body = HgBody(s); if (body != null) Mobs.Remove(body); Hgs.Remove(s);
            if (s.Box == HoangKimGoi.BOX_E) { HkFixC(); HkRollC(); Rev++; return true; }
            bool big = s.Box == HoangKimGoi.BOX_D; string from = "Mở " + s.Name;
            double xp = WorldBoss.Xp(big ? HoangKim.XP_B : HoangKim.XP_A, C.Lvl, C.Rebirth); GainXp(xp);
            double n = big ? HoangKim.MBR_B : HoangKim.MBR_A; HkGoods(HoangKim.MBR, n, false);
            Log($"{from}: được {Js.Grp(xp)} kinh nghiệm, {Js.Grp(n)} {HoangKim.LOOKS[HoangKim.MBR].Name}.", "good");
            var t = big ? HoangKimGen.B : HoangKimGen.A;
            HkGive(HoangKim.Roll(t, HkRng.Next(), HoangKim.SumW(t)), from, HkRng, null);
            Rev++; return true;
        }

        /* ---------------- Túi đồ ---------------- */

        /// <summary>Vì sao chưa dùng được món id của khối này ở Túi đồ; null là được</summary>
        string HgUseWhy(string id)
        {
            if (id == HoangKimGoi.TIN_VAT || id == HoangKimGoi.XVT) return HgSummonWhy(id);
            if (GoodsAll(id) < 1) return $"Không có {ItemLooks.Goods(id)?.Name} trong hành trang.";
            return Chars.BagFull(C) ? "Không gian hành trang không đủ." : null;
        }
        /// <summary>Dùng một món: tín vật, Xuyên Vân Tiễn gọi hào kiệt; túi mở ra Xuyên Vân Tiễn, chìa khóa vàng Lương Sơn (không khóa như AddItem của server)</summary>
        bool HgUse(string id)
        {
            if (id == HoangKimGoi.TIN_VAT || id == HoangKimGoi.XVT) return HgSummonUse(id);
            if (HgUseWhy(id) != null) return false;
            var (o, n) = HoangKimGoi.BagOf(id); if (o == null) return false;
            TakeGoods(id, 1); HkGoods(o, n, false);
            Log($"Các hạ nhận được {ItemLooks.Goods(o)?.Name} x{Js.Grp(n)}.", "good");
            Rev++; return true;
        }
    }
}
