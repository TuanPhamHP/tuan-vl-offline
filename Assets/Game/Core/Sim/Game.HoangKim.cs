// Boss Hoàng Kim (Data/HoangKim.cs, docs/thiet-ke/boss-hoang-kim.md; chủ dự án giao 27/12/2026): mỗi ngày bốn đợt 12:30, 15:30, 19:30, 22:30
// theo giờ GMT+7 của đồng hồ game (c.Epoch), mỗi đợt một trong sáu hào kiệt Lương Sơn ra ở một trong ba chỗ của Phượng Tường, sống 30 phút như
// LSB_Create_Gold_Boss. Chỉ chạy khi HkOn (App bật; sim, test để tắt nên chuỗi ngẫu nhiên, mốc sim không đổi). Không lưu trạng thái đợt: boss đã
// xong (gục, hết giờ) ghi khóa đợt ở c.Mats[HoangKim.K_DONE]. Lúc vắng mặt (chạy bù) boss không có thân, không có thưởng; tin gom lại báo sau.
// Boss chỉ có thân khi người chơi đứng ở map boss, rời map thì giữ máu đã mất. Boss dã ngoại thường: chỉ số tuyệt đối của npcs.txt thay số theo
// cấp, bộ não quái thường (TickMob), vòng sáng 1336. Sinh lực qua mỗi mốc 80, 60, 40, 20% (梁山Boss.ini, DealPer20) rải 40 Bảo rương quanh chỗ
// ra, boss gục rải 40 Đại Bảo Rương; rương sống 3 phút, ai cấp 80 đã vào phái cũng mở được, mỗi loại cách 60 giây (box_a.lua, box_b.lua). Đội
// người chơi ra đòn cuối nhận thưởng C (500.000 kinh nghiệm JX2, 40 Lương Sơn Mật Bảo Rương, 3 lượt bảng C). Mật Bảo Rương mở bằng Chìa khóa vàng
// Lương Sơn (lsmibox.lua), chìa đổi bằng 100 rương cộng 50 vàng. Gieo bằng RNG riêng (HkRng), không đụng chuỗi chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một rương quanh boss: chỗ (ô sim), id quái làm vật đang dựng (0 là chưa có thân), mốc hết (ms), Đại Bảo Rương hay Bảo rương, đã bị mở</summary>
    public sealed class HkBox { public double X, Y, ActorId, End; public bool Big, Taken; }

    /// <summary>
    /// Một đợt Boss Hoàng Kim (không lưu): khóa, mốc bắt đầu, hết giờ (ms UTC); chỗ (0..2), map, ô sim; hào kiệt; trạng thái "live", "dead",
    /// "gone"; sinh lực còn, id thân; người hạ; số mốc sinh lực đã rải rương; các rương
    /// </summary>
    public sealed class HkState
    {
        public double Key, Start, End; public int Spot; public string Map; public double X, Y; public HkBoss Boss;
        public string Status = "live"; public double Hp = HoangKim.HP, ActorId; public string Killer; public int Sprung;
        public readonly List<HkBox> Boxes = new List<HkBox>();
        public bool Live => Status == "live";
    }

    public partial class Game
    {
        /// <summary>Bật Boss Hoàng Kim (Runtime/App bật; sim, test để tắt)</summary>
        public bool HkOn;
        /// <summary>Đợt của khung đang chạy (cả khi boss đã gục, còn rương); null khi ngoài khung hay tắt</summary>
        public HkState Hk;
        readonly List<string> hkAwayNews = new List<string>();
        Rng hkRng;
        /// <summary>RNG riêng của Boss Hoàng Kim và Thần Tài Bảo Rương</summary>
        Rng HkRng => hkRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2b8e51a7);

        /// <summary>Giây còn lại của đợt khi boss còn sống (0 khi không có)</summary>
        public double HkLeft => Hk == null || !Hk.Live ? 0 : Math.Max(0, (Hk.End - C.Epoch) / 1000);
        /// <summary>Quái này là thân boss đang đứng</summary>
        public bool IsHk(Actor m) => Hk != null && m != null && Hk.ActorId != 0 && m.Id == Hk.ActorId;
        /// <summary>Quái này là Bảo rương, Đại Bảo Rương</summary>
        public bool HkIsBox(Actor m) => m?.Def != null && ((Hk != null && (m.Def == HoangKim.BOX_MOB || m.Def == HoangKim.BIG_MOB)) || HoangKimGoi.IsBoxDef(m.Def));
        /// <summary>Thân boss ở map hiện tại; null khi không có</summary>
        public Actor HkBody() { if (Hk == null || Hk.ActorId == 0) return null; foreach (var m in Mobs) if (m.Id == Hk.ActorId) return m; return null; }
        /// <summary>Chỗ boss đang đứng (thân còn sống nếu có, không thì chỗ ra) cho nút Tới nơi và auto</summary>
        public Pt HkSpot() { var b = HkBody(); return b != null && b.Hp > 0 ? new Pt(b.X, b.Y) : Hk != null ? new Pt(Hk.X, Hk.Y) : null; }
        /// <summary>Số rương chưa mở còn trên map (big: Đại Bảo Rương hay Bảo rương)</summary>
        public int HkBoxesLeft(bool big) { int n = 0; if (Hk != null) foreach (var b in Hk.Boxes) if (!b.Taken && b.Big == big && b.End > C.Epoch) n++; return n; }

        /// <summary>Mỗi nhịp khi HkOn: mở đợt đúng giờ, giữ thân boss theo map người chơi, hết 30 phút thì bỏ đi, rải rương theo mốc sinh lực</summary>
        void TickHk(double dt)
        {
            var c = C;
            if (!Away && hkAwayNews.Count > 0) { foreach (var s in hkAwayNews) Log("Lúc bạn vắng mặt: " + s, "ht"); hkAwayNews.Clear(); }
            if (Hk != null && Hk.Live && c.Epoch >= Hk.End) HkTimeUp();
            int slot = HoangKim.SlotAt(c.Epoch, out double start);
            if (Hk != null && (slot < 0 || start != Hk.Start) && !Hk.Live && HkBoxesLeft(true) + HkBoxesLeft(false) == 0) { HkClear(); Hk = null; Rev++; }
            // Boss Đại Hoàng Kim do người chơi gọi (Game.HoangKimGoi.cs) đang sống lúc tới giờ đợt: đợt đó không ra nữa (Relay thấy đã có Boss Hoàng Kim)
            if (slot >= 0 && Hk != null && Hk.Live && Hk.Key < 0 && Hk.Start != start) c.Mats[HoangKim.K_DONE] = Math.Max(c.Mats[HoangKim.K_DONE], HoangKim.SlotKey(Economy.DayOf(start), slot));
            if (slot >= 0 && (Hk == null || (Hk.Start != start && !Hk.Live)))
            {
                if (Hk != null) HkClear();
                double key = HoangKim.SlotKey(Economy.DayOf(start), slot); var (spot, bi) = HoangKim.Pick(start);
                Hk = new HkState
                {
                    Key = key, Start = start, End = start + HoangKim.LIFE * 1000, Spot = spot, Map = HoangKimGen.MAP[spot], Boss = HoangKim.BOSSES[bi],
                    X = HoangKimGen.POS[spot * 2], Y = HoangKimGen.POS[spot * 2 + 1],
                };
                if (c.Mats[HoangKim.K_DONE] >= key) Hk.Status = "gone"; else HkNews(HoangKim.SayAppear(spot, Hk.Boss));
                Rev++;
            }
            var w = Hk; if (w == null) return;
            if (w.Live)
            {
                var body = HkBody();
                if (w.ActorId != 0 && body == null) w.ActorId = 0;   // đổi map: Mobs đã dựng lại, thân cũ không còn
                if (body != null)
                {
                    if (body.Hp <= 0) { if (body.State != "dead") HkDie(body, 0); }
                    else if (!HkCanShow()) HkHide(body);
                    else
                    {
                        w.Hp = body.Hp;
                        while (w.Sprung < HoangKim.SPRING.Length && body.Hp < body.St.HpMax * HoangKim.SPRING[w.Sprung]) { w.Sprung++; HkScatter(false); }
                    }
                }
                else if (HkCanShow()) HkSpawn();
            }
            TickHkBoxes();
        }

        /// <summary>
        /// Boss Đại Hoàng Kim do người chơi gọi bằng tín vật, Xuyên Vân Tiễn (LSB_Create_Gold_Boss với nFlag 0): hào kiệt bi ra ở chỗ ra spot của map
        /// người gọi, sống 30 phút như đợt thường; khóa đợt âm nên không ghi vào K_DONE
        /// </summary>
        void HkStartSummoned(int spot, int bi)
        {
            if (Hk != null) HkClear();
            double now = C.Epoch;
            Hk = new HkState { Key = -1, Start = now, End = now + HoangKim.LIFE * 1000, Spot = spot, Map = HoangKimGen.MAP[spot], Boss = HoangKim.BOSSES[bi], X = HoangKimGen.POS[spot * 2], Y = HoangKimGen.POS[spot * 2 + 1] };
            Rev++;
        }

        /// <summary>Có thân boss, rương được không: người chơi có mặt ở map boss, không ở lôi đài, phó bản, chiến trường, Thử võ công</summary>
        bool HkCanShow() => !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Hk != null && Map.Def.Id == Hk.Map;

        /// <summary>Dựng thân boss ở chỗ ra với chỉ số tuyệt đối của npcs.txt, máu còn lại của đợt, vòng sáng 1336</summary>
        Actor HkSpawn()
        {
            var w = Hk; var b = w.Boss;
            var at = PathFind.NearestFree(Map, new Pt(w.X, w.Y)) ?? new Pt(w.X, w.Y);
            var m = MkMob(b.Mob, HoangKim.LVL, at.X, at.Y, false, false); var st = m.St;
            st.HpMax = HoangKim.HP; st.PatkMin = st.MatkMin = b.AtkMin; st.PatkMax = st.MatkMax = b.AtkMax; st.Patk = st.Matk = (b.AtkMin + b.AtkMax) / 2;
            st.Pdef = st.Mdef = HoangKim.DEF; st.PdefP = st.MdefP = HoangKim.DEF_P; st.DodgeR = HoangKim.DODGE; st.AccR = HoangKim.ACC;
            m.Hp = Math.Max(1, Math.Min(w.Hp, st.HpMax));
            NpcAuraOn(m, HoangKim.AURA);
            w.ActorId = m.Id; Rev++;
            return m;
        }

        void HkHide(Actor body)
        {
            var w = Hk; w.Hp = Math.Max(1, body.Hp); Mobs.Remove(body); w.ActorId = 0;
            if (Order != null && Order.Target == body.Id) Order = null;
            Rev++;
        }

        /// <summary>Bỏ thân boss và mọi thân rương khỏi map</summary>
        void HkClear()
        {
            var w = Hk; if (w == null) return;
            if (w.ActorId != 0) { double id = w.ActorId; Mobs.RemoveAll(o => o.Id == id); if (Order != null && Order.Target == id) Order = null; w.ActorId = 0; }
            foreach (var b in w.Boxes) if (b.ActorId != 0) { double id = b.ActorId; Mobs.RemoveAll(o => o.Id == id); b.ActorId = 0; }
        }

        /// <summary>Hết 30 phút: boss bỏ đi, không ai có thưởng, ghi đợt đã xong</summary>
        void HkTimeUp()
        {
            var w = Hk; var body = HkBody(); if (body != null) HkHide(body);
            w.Status = "gone"; C.Mats[HoangKim.K_DONE] = Math.Max(C.Mats[HoangKim.K_DONE], w.Key);
            HkNews(HoangKim.SayGone(w.Spot, w.Boss)); Rev++;
        }

        /// <summary>
        /// Rải 40 rương quanh chỗ ra của boss (LSB_GOLD_BOSS_LOCATION), sống 3 phút: big là Đại Bảo Rương lúc boss gục (bán kính 200 đơn vị thế
        /// giới), không thì Bảo rương mỗi mốc sinh lực (400). Chỉ thêm dữ liệu; thân rương dựng ở TickHkBoxes (có thể đang duyệt Mobs)
        /// </summary>
        void HkScatter(bool big)
        {
            var w = Hk; var rng = HkRng; double r = big ? HoangKim.BIG_R : HoangKim.BOX_R, end = C.Epoch + HoangKim.BOX_LIFE * 1000;
            var grid = Map.Def.Id == w.Map ? Map : GetMap(w.Map);
            for (int i = 0; i < HoangKim.BOX_N; i++)
            {
                double a = rng.Next() * Math.PI * 2, d = Math.Sqrt(rng.Next()) * r;
                var at = PathFind.NearestFree(grid, new Pt(w.X + Math.Cos(a) * d, w.Y + Math.Sin(a) * d)) ?? new Pt(w.X, w.Y);
                w.Boxes.Add(new HkBox { X = at.X, Y = at.Y, End = end, Big = big });
            }
            Rev++;
        }

        /// <summary>Rương mỗi nhịp: hết 3 phút hay đã mở thì bỏ; dựng thân khi người chơi ở map boss, giữ đầy máu</summary>
        void TickHkBoxes()
        {
            var w = Hk; bool show = HkCanShow(); double now = C.Epoch; bool gone = false;
            foreach (var b in w.Boxes)
            {
                Actor m = null; if (b.ActorId != 0) foreach (var o in Mobs) if (o.Id == b.ActorId) { m = o; break; }
                if (m == null) b.ActorId = 0;
                bool dead = b.Taken || now >= b.End;
                if (dead) gone = true;
                if (dead || !show) { if (m != null) { Mobs.Remove(m); b.ActorId = 0; } continue; }
                if (m == null) { m = MkMob(b.Big ? HoangKim.BIG_MOB : HoangKim.BOX_MOB, 1, b.X, b.Y, false, false); m.Dir = 0.6; b.ActorId = m.Id; }
                m.Hp = m.St.HpMax; m.Target = 0; m.Path.Clear();
            }
            if (gone) { int n = w.Boxes.RemoveAll(b => (b.Taken || now >= b.End) && b.ActorId == 0); if (n > 0) Rev++; }
        }

        /// <summary>
        /// Boss gục (ApplyDamage gọi thay KillMob, kể cả khi bot giang hồ ra đòn cuối): ghi đợt đã xong, báo toàn server; đội người chơi ra đòn cuối
        /// (đứng ở map boss, cấp 80 đã vào phái) nhận thưởng C trao thẳng như khi đánh một mình; luôn rải 40 Đại Bảo Rương (gld_boos_death.lua)
        /// </summary>
        void HkDie(Actor a, double src)
        {
            var w = Hk; if (w == null || !w.Live) return; var b = w.Boss;
            a.Hp = 0; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0;
            w.Status = "dead"; w.Hp = 0; C.Mats[HoangKim.K_DONE] = Math.Max(C.Mats[HoangKim.K_DONE], w.Key);
            bool ours = BsmOurs(src);
            w.Killer = ours ? C.Name : Actor(src)?.Name ?? "hào kiệt giang hồ";
            C.Stat.Kills++; C.Stat.Bosses++;
            if (ours) SkKill(true);
            Emit(new KillEvent { Mob = a.Def.Id, Name = a.Name, Boss = true, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
            HkNews(HoangKim.SayKilled(w.Killer, b));
            if (ours && !Away && HkLrWhy() == null)
            {
                HkFixC();
                for (int i = 0; i < HoangKim.C_ROLLS; i++) HkRollC();
            }
            HkScatter(true);
            Rev++;
        }

        /// <summary>LSB_Check_LR: cấp 80 đã vào phái; null là đủ</summary>
        string HkLrWhy() => C.Lvl < HoangKim.MIN_LVL ? "Các hạ chưa đạt cấp độ " + Js.Grp(HoangKim.MIN_LVL) + "." : C.Sect == "tanthu" ? "Các hạ chưa có hệ phái." : null;

        /// <summary>LSB_Get_Award_Fix_C: 500.000 kinh nghiệm JX2 và 40 Lương Sơn Mật Bảo Rương</summary>
        void HkFixC()
        {
            string from = "Hạ Boss Đại Hoàng Kim";
            double xp = WorldBoss.Xp(HoangKim.XP_C, C.Lvl, C.Rebirth); GainXp(xp);
            HkGoods(HoangKim.MBR, HoangKim.MBR_C, false);
            Log($"{from}: được {Js.Grp(xp)} kinh nghiệm, {Js.Grp(HoangKim.MBR_C)} {HoangKim.LOOKS[HoangKim.MBR].Name}.", "good");
        }

        /// <summary>
        /// Một lượt bảng C trao thẳng (LSB_Get_Award_C với nFlag 1): Thiên Cang Lệnh (dòng 1) và Hiên Viên (dòng 7) mỗi ngày một lần, đã ra thì rút
        /// lại đều trong dòng 2 tới 6 (random(2, 6)); hai món này báo toàn server
        /// </summary>
        void HkRollC()
        {
            var t = HoangKimGen.C; var rng = HkRng; double day = Economy.DayOf(C.Epoch);
            var d = HoangKim.Roll(t, rng.Next(), HoangKim.SumW(t)) ?? t[t.Length - 1];
            int i = Array.IndexOf(t, d);
            if (i == 0) { if (C.Mats[HoangKim.K_TCL] == day) d = t[1 + (int)rng.Int(0, 4)]; else C.Mats[HoangKim.K_TCL] = day; }
            else if (i == t.Length - 1) { if (C.Mats[HoangKim.K_XV] == day) d = t[1 + (int)rng.Int(0, 4)]; else C.Mats[HoangKim.K_XV] = day; }
            HkGive(d, "Hạ Boss Đại Hoàng Kim", rng, HkNewsC);
        }
        /// <summary>Tin toàn server của bảng C và Hiên Viên (LSB_Is_Notice)</summary>
        void HkNewsC(string item) => Log(HoangKim.SayLucky(C.Name, item), "ht");

        /// <summary>
        /// Trao một dòng bảng: kinh nghiệm JX2 (WorldBoss.Xp), tiền đồng JX2, nhóm con (rút tiếp), hay một món (DunGive, không báo kiểu phó bản);
        /// dòng món game chưa có thì nhật ký ghi tên. Dòng News thì gọi news với tên món
        /// </summary>
        void HkGive(HkRow d, string from, Rng rng, Action<string> news)
        {
            if (d == null) return;
            if (d.Sub != null)
            {
                var sub = HoangKimGen.Sub(d.Sub);
                if (sub != null) HkGive(HoangKim.Roll(sub, rng.Next(), HoangKim.SumW(sub)) ?? sub[sub.Length - 1], from, rng, news);
                return;
            }
            if (d.Xp > 0) { double xp = WorldBoss.Xp(d.Xp, C.Lvl, C.Rebirth); GainXp(xp); Log($"{from}: nhận được {Js.Grp(xp)} kinh nghiệm.", "good"); return; }
            if (d.Money > 0) { double m = TrangBiBo.Money(d.Money / 10000); C.Money += m; Log($"{from}: nhận được {Economy.Money(m)}.", "good"); Rev++; return; }
            if (d.Item == null) { Log($"{from}: {d.Name} (món này game chưa có).", "info"); return; }
            var it = d.Item;
            DunGive(it.Global ? new DunCard { Name = it.Name, G = it.G, D = it.D, P = it.P, N = it.N, W = it.W, Bind = it.Bind, Id = it.Id, Tpl = it.Tpl, Pot = it.Pot } : it, from, "", HK_NO_SUB, rng);
            if (d.News) news?.Invoke(ItemLooks.Goods(it.Id)?.Name ?? (it.Tpl != null ? Jx2Items.Get(it.Tpl)?.Name : null) ?? d.Name);
        }
        static readonly Dictionary<string, DunCard[]> HK_NO_SUB = new Dictionary<string, DunCard[]>();

        /// <summary>Cộng n món hàng id vào hành trang (bản khóa khi locked; Mật Bảo Rương, chìa khóa, Mộc Rương giao dịch được theo other.txt nên không khóa)</summary>
        void HkGoods(string id, double n, bool locked)
        {
            var k = Shops.MatKey(id, locked); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            var look = ItemLooks.Goods(id); Emit(new LootEvent { Kind = "item", Text = look?.Name ?? id, N = n, Q = look?.Quality ?? 2 });
            Rev++;
        }

        /* ---------------- Mở rương quanh boss ---------------- */

        /// <summary>Rương ứng với quái làm vật id; null khi không phải</summary>
        public HkBox HkBoxOf(double actorId)
        {
            if (Hk == null || actorId == 0) return null;
            foreach (var b in Hk.Boxes) if (b.ActorId == actorId) return b;
            return null;
        }

        /// <summary>Giây còn phải chờ để mở loại rương big (0 là mở được)</summary>
        public double HkCd(bool big) => Math.Max(0, (C.Mats[big ? HoangKim.K_CD_B : HoangKim.K_CD_A] + HoangKim.CLICK_CD * 1000 - C.Epoch) / 1000);

        /// <summary>
        /// Vì sao chưa mở được rương (quái làm vật id); null là mở được. Điều kiện server (box_a.lua, box_b.lua): mỗi loại cách 60 giây, cấp 80 đã
        /// vào phái, hành trang còn chỗ; không đòi đã đánh boss. Phải đứng gần
        /// </summary>
        public string HkOpenWhy(double actorId)
        {
            var b = HkBoxOf(actorId);
            if (b == null || b.Taken || b.End <= C.Epoch) return "Bảo rương đã bị người khác nhặt mất.";
            if (Dead) return "Đang trọng thương.";
            if (Away) return "Đang vắng mặt.";
            if (Dist(Player.X, Player.Y, b.X, b.Y) > HoangKim.OPEN_R) return "Đứng gần " + (b.Big ? HoangKim.BIG_MOB.Name : HoangKim.BOX_MOB.Name) + " hơn mới mở được.";
            if (HkCd(b.Big) > 0) return $"Thời gian CD nhấp vào Bảo Rương là {Js.Grp(HoangKim.CLICK_CD)} giây (còn {Js.Grp(Math.Ceiling(HkCd(b.Big)))} giây).";
            var lr = HkLrWhy(); if (lr != null) return lr;
            if (Chars.BagFull(C)) return "Không gian hành trang không đủ.";
            return null;
        }

        /// <summary>Mở rương: Bảo rương cho thưởng A (50.000 kinh nghiệm JX2, 10 Mật Bảo Rương, một dòng bảng A), Đại Bảo Rương thưởng B (100.000, 20, bảng B)</summary>
        public bool HkOpen(double actorId)
        {
            var why = HkOpenWhy(actorId); if (why != null) { Log(why, "bad"); return false; }
            var b = HkBoxOf(actorId); b.Taken = true; C.Mats[b.Big ? HoangKim.K_CD_B : HoangKim.K_CD_A] = C.Epoch;
            string from = "Mở " + (b.Big ? HoangKim.BIG_MOB.Name : HoangKim.BOX_MOB.Name);
            double xp = WorldBoss.Xp(b.Big ? HoangKim.XP_B : HoangKim.XP_A, C.Lvl, C.Rebirth); GainXp(xp);
            double n = b.Big ? HoangKim.MBR_B : HoangKim.MBR_A; HkGoods(HoangKim.MBR, n, false);
            Log($"{from}: được {Js.Grp(xp)} kinh nghiệm, {Js.Grp(n)} {HoangKim.LOOKS[HoangKim.MBR].Name}.", "good");
            var t = b.Big ? HoangKimGen.B : HoangKimGen.A;
            HkGive(HoangKim.Roll(t, HkRng.Next(), HoangKim.SumW(t)), from, HkRng, null);
            TickHkBoxes(); Rev++; return true;
        }

        /// <summary>Rương chưa mở gần người chơi nhất trong HoangKim.OPEN_R ô; null khi không có</summary>
        public Actor HkNearBox()
        {
            if (Hk == null) return null; var p = Player; Actor best = null; double bd = HoangKim.OPEN_R;
            foreach (var b in Hk.Boxes)
            {
                if (b.Taken || b.ActorId == 0 || b.End <= C.Epoch) continue; double d = Dist(p.X, p.Y, b.X, b.Y);
                if (d <= bd) foreach (var o in Mobs) if (o.Id == b.ActorId) { best = o; bd = d; break; }
            }
            return best;
        }

        /// <summary>Rương nên tới mở (cho HUD, auto): loại đã hết CD, gần người chơi nhất; null khi không có hay chưa đủ điều kiện</summary>
        public HkBox HkWant()
        {
            if (Hk == null || HkLrWhy() != null || !HkCanShow()) return null; var p = Player; HkBox best = null; double bd = double.MaxValue;
            foreach (var b in Hk.Boxes)
            {
                if (b.Taken || b.End <= C.Epoch || HkCd(b.Big) > 0) continue; double d = Dist(p.X, p.Y, b.X, b.Y);
                if (d < bd) { bd = d; best = b; }
            }
            return best;
        }

        /* ---------------- Lương Sơn Mật Bảo Rương, chìa khóa ---------------- */

        /// <summary>Vì sao chưa mở được Lương Sơn Mật Bảo Rương (lsmibox.lua): cấp 80 đã vào phái, có rương, có chìa khóa, hành trang còn chỗ</summary>
        string HkMbrWhy()
        {
            var lr = HkLrWhy(); if (lr != null) return lr;
            if (GoodsAll(HoangKim.MBR) < 1) return "Số lượng Lương Sơn Mật Bảo Rương không đủ 1 cái.";
            if (GoodsAll(HoangKim.KEY) < 1) return "Số lượng chìa khóa vàng Lương Sơn không đủ 1 cái.";
            if (Chars.BagFull(C)) return "Không gian hành trang không đủ.";
            return null;
        }

        /// <summary>Mở một Mật Bảo Rương: trừ 1 chìa, 1 rương; 300.000 kinh nghiệm JX2, 1 Mảnh Thiên Cang, một dòng bảng MBR (cột 8 báo toàn server)</summary>
        bool HkMbrOpen()
        {
            if (HkMbrWhy() != null) return false;
            TakeGoods(HoangKim.KEY, 1); TakeGoods(HoangKim.MBR, 1);
            string from = "Mở " + HoangKim.LOOKS[HoangKim.MBR].Name;
            double xp = WorldBoss.Xp(HoangKim.MBR_XP, C.Lvl, C.Rebirth); GainXp(xp);
            HkGoods(MonPhoBan.MANH_THIEN_CANG, 1, false);
            Log($"{from}: được {Js.Grp(xp)} kinh nghiệm, 1 Mảnh Thiên Cang.", "good");
            var d = HoangKim.Roll(HoangKimGen.MBR, HkRng.Next(), HoangKim.MBR_RAND);
            HkGive(d, from, HkRng, item => Log(HoangKim.SayRand(C.Name, from, item, d.Item?.N ?? 1), "ht"));
            Rev++; return true;
        }

        /// <summary>Vì sao chưa đổi được chìa khóa: 100 Lương Sơn Mật Bảo Rương cộng 50 vàng</summary>
        public string HkKeyWhy()
        {
            if (GoodsAll(HoangKim.MBR) < HoangKim.KEY_MBR) return $"Cần {Js.Grp(HoangKim.KEY_MBR)} {HoangKim.LOOKS[HoangKim.MBR].Name}.";
            if (C.Money < TrangBiBo.Money(HoangKim.KEY_VANG)) return "Cần " + Economy.Money(TrangBiBo.Money(HoangKim.KEY_VANG)) + ".";
            return null;
        }
        /// <summary>Đổi 1 Chìa khóa vàng Lương Sơn (deal_exchange_201206 của Đại Sứ hoạt động; game đặt ở thẻ rương trong Túi đồ vì chưa có NPC này)</summary>
        public bool HkKeyBuy()
        {
            var why = HkKeyWhy(); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(HoangKim.MBR, HoangKim.KEY_MBR); C.Money -= TrangBiBo.Money(HoangKim.KEY_VANG);
            HkGoods(HoangKim.KEY, 1, false);
            Log($"Đổi {Js.Grp(HoangKim.KEY_MBR)} {HoangKim.LOOKS[HoangKim.MBR].Name} và {Economy.Money(TrangBiBo.Money(HoangKim.KEY_VANG))} lấy 1 {HoangKim.LOOKS[HoangKim.KEY].Name}.", "good");
            Rev++; return true;
        }

        /* ---------------- Auto, tin ---------------- */

        /// <summary>
        /// Vì sao auto chưa đi đánh Boss Hoàng Kim được; null là đi được (cùng luật boss thế giới, Lan Hoa): boss đang ra hay còn rương mở được,
        /// không vắng mặt, không bận việc khác, không ngồi đại lao, cấp 80 đã vào phái (LSB_Check_LR), tới được map
        /// </summary>
        public string HkAutoWhy()
        {
            var w = Hk; if (w == null || (!w.Live && HkBoxesLeft(true) + HkBoxesLeft(false) == 0)) return HoangKim.TITLE + " chưa ra.";
            if (Away) return "Đang vắng mặt.";
            if (Testing != null || Duel != null || Dungeon != null || Bf != null || InArena) return "Đang bận việc khác.";
            if (PkJail > 0) return "Đang ngồi đại lao.";
            if (C.Lvl < HoangKim.MIN_LVL || C.Sect == "tanthu") return "Cấp " + Js.Grp(HoangKim.MIN_LVL) + " trở lên đã gia nhập môn phái mới tham gia được.";
            if (!CanTravel(w.Map)) return "Chưa tới được " + HoangKim.MapName(w.Spot) + ".";
            return null;
        }

        void HkNews(string text)
        {
            if (Away) { hkAwayNews.Add(text); return; }
            Log(text, "ht");
        }
    }
}
