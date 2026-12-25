// Boss thế giới vòng B6 (docs/thiet-ke/boss-the-gioi.md mục 2 và 3, chủ dự án chốt 25/12/2026): đám đông ảo. Mỗi đợt 60 tới 80 người
// (WorldBoss.CrowdN theo hạt giống): người chơi ảo giang hồ đang online cấp từ 79 vào trước, còn lại là hào kiệt khác của server gieo theo
// hạt giống (WorldBoss.FanDef). Đám đông chạy theo từng giây đồng hồ giờ thật tính từ đầu đợt với RNG riêng của đợt, nên kết quả không đổi
// theo cỡ nhịp, lúc vắng mặt (chạy bù) hay lúc mở lại game giữa đợt cũng chạy y như vậy. Người không hiện thân góp sát thương mỗi giây theo
// cấp, có lúc gục rồi quay lại, có người bỏ về; người hiện thân (người chơi đứng gần boss, tới trần GhViewCap) đánh thật bằng chiêu phái như
// người chơi ảo giang hồ, phần sát thương thật trừ vào phần góp mỗi giây của chính người đó để boss chết cùng lúc dù người chơi có nhìn hay
// không. Boss gục thì đám đông tranh hộp nhỏ, rương vàng; người hiện thân chạy tới hộp rồi mới lấy. Người chơi ảo giang hồ nói chuyện trên
// kênh Thế giới lúc boss ra, gục, chạy thoát; người hiện thân tán gẫu kênh Lân cận.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Một người trong đám đông ảo: hồ sơ giang hồ (người chơi ảo của dàn, hoặc hào kiệt gieo thêm với hồ sơ tạm), cấp, sát thương mỗi giây
    /// lúc không hiện thân, giây tới nơi, giây còn nằm (gục), giây đi lấy hộp nhỏ; đã bỏ về, đã có hộp; id thân trên map (0 là không hiện
    /// thân), hộp đang chạy tới; giây định bắt đầu kênh rương vàng (−1 là không tranh); sổ sát thương đã tính tới giây trước
    /// </summary>
    public sealed class WbFan
    {
        public Game.GhLive G; public bool Roster;
        public double Lvl, Dps, Arrive, Down, BoxAt = -1, ChestAt = -1, Led, ActorId;
        public bool Gone, GotBox; public WbBox BoxGo;
        public string Name => G.Def.Name;
        /// <summary>Khóa sổ sát thương, trùng khóa của người chơi ảo hiện thân (WbWho) để đòn thật và phần góp cộng chung</summary>
        public string Key => "gh:" + G.Def.Name;
    }

    public partial class Game
    {
        /// <summary>Thử, đo: số người của đám đông thay cho số gieo theo hạt giống (0 là theo hạt giống, âm là không có đám đông). Auto, sim không đặt</summary>
        public int WbCrowdForce;

        /// <summary>Số người của đám đông còn ở lại đánh (đã tới, chưa bỏ về, kể cả đang nằm chờ hồi sinh)</summary>
        public int WbCrowdHere() { int n = 0; if (Wb != null) foreach (var f in Wb.Fans) if (!f.Gone && Wb.FanT >= f.Arrive) n++; return n; }

        /// <summary>Đám đông của đợt mới: người chơi ảo giang hồ đủ điều kiện vào trước, gieo thêm hào kiệt cho đủ số, gieo sát thương, giờ tới</summary>
        void WbCrowdInit(WbState w, double seed)
        {
            w.Seed = seed; w.FanRng = new Rng(seed * 3 + 17); if (WbCrowdForce < 0) return;
            int n = WbCrowdForce > 0 ? WbCrowdForce : WorldBoss.CrowdN(seed);
            var used = new HashSet<string> { C.Name }; foreach (var g in Gh) used.Add(g.Def.Name);
            double left = Math.Max(0, (w.End - C.Epoch) / 1000);
            // Người chơi ảo giang hồ đang online, cấp từ 79, không ở đội người chơi (đã là đồng đội), không ngồi sạp: rủ nhau lên map boss
            foreach (var g in Gh)
            {
                if (w.Fans.Count >= n) break;
                if (!g.On || g.Stall || g.S.Lvl < WorldBoss.OPEN_LVL || GhInParty(g)) continue;
                WbAddFan(w, g, true, Math.Floor(g.S.Lvl));
                g.S.Map = w.Boss.Map; g.Act = "wb"; g.ActT = Math.Max(g.ActT, left + 60);
            }
            for (int i = 0; w.Fans.Count < n; i++)
            {
                var d = WorldBoss.FanDef(seed, i, used, out double lv);
                WbAddFan(w, new GhLive { Def = d, S = new GhBot { Id = d.Id, Lvl = lv, Map = w.Boss.Map }, On = true, Act = "wb" }, false, lv);
            }
            var r = w.FanRng;
            foreach (var f in w.Fans) { f.Dps = WorldBoss.FanDps(f.Lvl, r.Next()); f.Arrive = Math.Floor(r.Next() * WorldBoss.FAN_ARRIVE); }
            if (!Away) WbCrowdSay(Array.ConvertAll(WorldBoss.SAY_RA, s => s.Replace("{map}", w.Boss.MapName)), "tg", 2);
        }

        /// <summary>Người không hiện thân đang đánh trong giây đang tính (dùng lại, không cấp phát mỗi giây)</summary>
        readonly List<WbFan> wbAbs = new List<WbFan>();

        void WbAddFan(WbState w, GhLive g, bool roster, double lvl) { var f = new WbFan { G = g, Roster = roster, Lvl = lvl }; w.Fans.Add(f); w.FanOf[g] = f; }

        /// <summary>Người chơi ảo giang hồ này đang ở với boss thế giới (không thoát game, không đổi việc giữa đợt)</summary>
        bool WbHolds(GhLive g) => Wb != null && !Wb.Spread && (Wb.Status == "live" || Wb.Status == "dead") && Wb.FanOf.ContainsKey(g);

        /// <summary>Người của đám đông đang đứng ở map boss đánh được (đã tới, không nằm, không bỏ về, còn online)</summary>
        bool WbFanUp(WbFan f) => !f.Gone && Wb.FanT >= f.Arrive && f.Down <= 0 && (!f.Roster || f.G.On);

        /// <summary>Mỗi nhịp: chạy đám đông tới giây hiện tại của đồng hồ giờ thật (không quá hết đợt, hết hộp), rồi đồng bộ người hiện thân</summary>
        void WbCrowdTick()
        {
            var w = Wb; if (w.Fans.Count == 0 || w.Spread) return;
            double cap = w.Status == "dead" ? (w.BoxEnd - w.Start) / 1000 : WorldBoss.LIFE;
            double el = Math.Min(Math.Floor((C.Epoch - w.Start) / 1000), cap); bool moved = false;
            while (w.FanT < el && !w.Spread && (w.Status == "live" || w.Status == "dead")) { WbCrowdSecond(w, ++w.FanT); moved = true; }
            if (moved || !WbCanShow()) WbCrowdSync(w);
        }

        /// <summary>Một giây của đám đông (t là giây tính từ đầu đợt)</summary>
        void WbCrowdSecond(WbState w, double t)
        {
            var r = w.FanRng;
            if (w.Status == "live")
            {
                // Phần góp của cả đám mỗi giây là tổng sát thương mỗi giây của người đang đứng đánh; đòn thật của người hiện thân đã vào sổ trừ
                // vào phần đó, phần còn thiếu chia cho người không hiện thân theo sức đánh. Đòn thật dồn cục (chiêu lớn, người mạnh hơn phần góp)
                // vượt phần góp thì để dành trừ các giây sau, nên boss chết cùng lúc dù người chơi có đứng xem hay không (đo vòng B8: bù từng
                // người từng giây làm boss chết sớm 3 tới 4 phút khi có 24 người hiện thân)
                double owed = 0, real = 0, absDps = 0; var abs = wbAbs; abs.Clear();
                foreach (var f in w.Fans)
                {
                    if (f.Gone || t < f.Arrive) continue;
                    if (f.Roster && !f.G.On) { f.Gone = true; continue; }
                    if (f.Down > 0) { if (--f.Down <= 0 && f.Roster) f.G.S.Map = w.Boss.Map; continue; }
                    if (f.ActorId != 0) { double led = WbLed(w, f); real += led - f.Led; f.Led = led; owed += f.Dps; continue; }
                    // Không hiện thân: có lúc gục dưới đòn boss, về thành hồi sinh (người chơi ảo giang hồ cũng về thành), có người bỏ về luôn
                    if (r.Next() < WorldBoss.FAN_DIE) { WbFanDown(w, f, r); continue; }
                    owed += f.Dps; absDps += f.Dps; abs.Add(f);
                }
                w.Bank += owed - real;
                if (w.Bank > 0 && abs.Count > 0)
                {
                    // Bắt đầu từ một người ngẫu nhiên để người ra đòn cuối không nghiêng về đầu danh sách
                    double v = w.Bank; w.Bank = 0; int k0 = (int)(r.Next() * abs.Count);
                    for (int i = 0; i < abs.Count; i++)
                    {
                        var f = abs[(k0 + i) % abs.Count]; WbFanHit(w, f, v * f.Dps / absDps, t); f.Led = WbLed(w, f);
                        if (w.Status != "live") return;
                    }
                }
                // Người hiện thân tán gẫu kênh Lân cận
                if (GhOn && GhChatK > 0 && GhNext() < WorldBoss.FAN_LN_PER_MIN * GhChatK / 60)
                {
                    WbFan pick = null; int k = 0; foreach (var f in w.Fans) if (f.ActorId != 0 && GhNext() * ++k < 1) pick = f;
                    if (pick != null) GhSay(pick.G, "ln", "wb_danh", 0, WorldBoss.SAY_DANH);
                }
                return;
            }
            if (w.Status != "dead") return;
            // Boss vừa gục: ai còn đứng ở map và đã đánh boss thì hẹn giờ lấy hộp nhỏ; một phần tranh rương vàng, người bắt đầu kênh sớm nhất giữ chỗ
            if (!w.FansBoxed)
            {
                w.FansBoxed = true;
                foreach (var f in w.Fans)
                {
                    if (f.Gone || t < f.Arrive || f.Led <= 0) continue;
                    f.BoxAt = t + WorldBoss.FAN_BOX_MIN + r.Next() * WorldBoss.FAN_BOX_SPAN;
                    if (r.Next() < WorldBoss.FAN_CHEST_P) f.ChestAt = t + WorldBoss.FAN_CHEST_MIN + r.Next() * WorldBoss.FAN_CHEST_SPAN;
                }
                WbChestNext(w, t);
            }
            bool waiting = false;
            foreach (var f in w.Fans)
            {
                if (f.Gone || f.BoxAt < 0 || f.GotBox) continue;
                if (f.Down > 0) { if (--f.Down <= 0 && f.Roster) f.G.S.Map = w.Boss.Map; waiting = true; continue; }
                if (t < f.BoxAt) { waiting = true; continue; }
                // Hiện thân thì chạy tới hộp rồi mới lấy (WbPcTick); không thì lấy luôn một hộp còn lại
                var free = WbFreeBoxes(w); if (free.Count == 0) { f.GotBox = true; continue; }
                if (f.ActorId != 0) { if (f.BoxGo == null || f.BoxGo.Taken) f.BoxGo = free[(int)(r.Next() * free.Count)]; waiting = true; continue; }
                free[(int)(r.Next() * free.Count)].Taken = true; f.GotBox = true;
            }
            // Rương vàng: người giữ chỗ kênh đủ giây mà rương còn thì lấy (người chơi kênh xong trước thì người này mất phần)
            var big = w.Boxes.Find(b => b.Big);
            // Người đang kênh gục hay bỏ về thì người tranh kế tiếp bắt đầu kênh lại từ đầu
            if (big != null && !big.Taken && w.ChestBy != null && (w.ChestBy.Gone || w.ChestBy.Down > 0)) { w.ChestBy.ChestAt = -1; WbChestNext(w, t); }
            if (big != null && !big.Taken && w.ChestBy != null)
            {
                if (t >= w.ChestAt + WorldBoss.BIG_CHANNEL)
                {
                    big.Taken = true;
                    if (WbCanShow()) Log($"{w.ChestBy.Name} đã mở được {WorldBoss.BIG_MOB.Name}.", "info");
                }
                else waiting = true;
            }
            // Không còn ai chờ lấy hộp, rương: đám đông tản đi (hộp còn sót vẫn nằm đó cho người chơi tới hết 30 phút)
            if (!waiting) WbCrowdSpread(w);
        }

        /// <summary>Người tranh rương vàng kế tiếp: người còn đứng ở map có giờ định kênh sớm nhất, bắt đầu không sớm hơn giây t</summary>
        static void WbChestNext(WbState w, double t)
        {
            w.ChestBy = null; w.ChestAt = -1;
            foreach (var f in w.Fans) if (f.ChestAt >= 0 && !f.Gone && f.Down <= 0 && (w.ChestBy == null || f.ChestAt < w.ChestBy.ChestAt)) w.ChestBy = f;
            if (w.ChestBy != null) w.ChestAt = Math.Max(t, w.ChestBy.ChestAt);
        }

        /// <summary>Hộp nhỏ chưa bị lấy</summary>
        static List<WbBox> WbFreeBoxes(WbState w) { var l = new List<WbBox>(); foreach (var b in w.Boxes) if (!b.Big && !b.Taken) l.Add(b); return l; }

        /// <summary>Sát thương đã ghi trong sổ của một người trong đám đông</summary>
        static double WbLed(WbState w, WbFan f) => w.Hits.TryGetValue(f.Key, out var h) ? h.Dmg : 0;

        /// <summary>Người của đám đông gục (không hiện thân): nằm chờ hồi sinh, người chơi ảo giang hồ tạm về thành; có người bỏ về luôn</summary>
        void WbFanDown(WbState w, WbFan f, Rng r)
        {
            f.Down = Math.Floor(r.Range(WorldBoss.FAN_DOWN_MIN, WorldBoss.FAN_DOWN_MAX));
            if (r.Next() < WorldBoss.FAN_QUIT) f.Gone = true;
            if (f.Roster) f.G.S.Map = World.HubOf(w.Boss.Map) ?? World.HOME;
        }

        /// <summary>Phần góp sát thương của một người không qua đòn trên thân: trừ máu (thân trên map nếu có), ghi sổ, hết máu thì người này ra đòn cuối</summary>
        void WbFanHit(WbState w, WbFan f, double v, double t)
        {
            var body = WbBody();
            if (body != null && body.Hp > 0 && body.State != "dead") { body.Hp = Math.Max(0, body.Hp - v); w.Hp = body.Hp; }
            else w.Hp = Math.Max(0, w.Hp - v);
            if (!w.Hits.TryGetValue(f.Key, out var h)) w.Hits[f.Key] = h = new WbHit { Name = f.Name, Team = f.Key };
            h.Dmg += v;
            if (w.Hp <= 0) WbFinish(body, f.Name, f.Key, t, false);
        }

        /// <summary>Boss gục: người chơi ảo giang hồ báo nhau ra hộp</summary>
        void WbCrowdKilled(WbState w) { if (!Away) WbCrowdSay(WorldBoss.SAY_HA, "tg", 1); }

        /// <summary>Vài người chơi ảo giang hồ của đám đông nói một câu trong pool (kênh chan), cách nhau vài giây</summary>
        void WbCrowdSay(string[] pool, string chan, int n)
        {
            if (!GhOn || GhChatK <= 0 || Wb == null) return;
            var roster = Wb.Fans.FindAll(f => f.Roster && f.G.On); if (roster.Count == 0) return;
            for (int i = 0; i < n && roster.Count > 0; i++)
            {
                int k = (int)(GhNext() * roster.Count); var f = roster[k]; roster.RemoveAt(k);
                GhSay(f.G, chan, "wb", 1.5 + i * 3 + GhNext() * 4, pool);
            }
        }

        /// <summary>Đám đông tản đi (boss chạy thoát, hết hộp, hết đợt): người chơi ảo giang hồ sắp đổi việc, hào kiệt gieo thêm biến khỏi map</summary>
        void WbCrowdSpread(WbState w)
        {
            if (w == null || w.Spread) return; w.Spread = true;
            foreach (var f in w.Fans)
            {
                if (f.Roster) { if (f.G.Act == "wb") { f.G.ActT = 20 + GhNext() * 120; if (f.G.S.Map != w.Boss.Map && f.Down > 0) f.G.S.Map = w.Boss.Map; } continue; }
                if (f.ActorId != 0) { var a = PcOf(f.ActorId); if (a != null) { PkForget(a); Pcs.Remove(a); pcs.Remove(a.Id); } f.ActorId = 0; }
                f.G.On = false;
            }
            Rev++;
        }

        /* ---------- Người hiện thân ---------- */

        /// <summary>Chỗ đám đông tụ: thân boss (hay chỗ ra khi chưa có thân), chỗ xác khi boss đã gục</summary>
        Pt WbCrowdAt(WbState w) { if (w.Status == "dead") return new Pt(w.DeadX, w.DeadY); var b = WbBody(); return b != null ? new Pt(b.X, b.Y) : new Pt(w.X, w.Y); }

        /// <summary>
        /// Đồng bộ người hiện thân: người đã biến khỏi map (gục rồi về thành ở TickPcs, đổi map) thì về lại đám đông, gục thì nằm chờ; người chơi
        /// đứng xa boss quá FAN_VIEW ô, rời map hay vắng mặt thì thôi hiện thân; người chơi đứng gần thì dựng thêm, mỗi giây tối đa FAN_SPAWN_S
        /// người, tới trần GhViewCap (chung với người chơi ảo giang hồ khác trên map)
        /// </summary>
        void WbCrowdSync(WbState w)
        {
            // Thôi hiện thân khi người chơi xa quá FAN_VIEW ô; chỉ dựng thêm khi gần hơn FAN_VIEW − FAN_FAR ô, để người hiện thân luôn trong
            // PC_FAR ô quanh người chơi (PcSync bỏ người xa hơn) và không dựng rồi bỏ liên tục ở mép
            var at = WbCrowdAt(w); double pd = Dist(Player.X, Player.Y, at.X, at.Y);
            bool show = WbCanShow() && !w.Spread && (w.Status == "live" || w.Status == "dead"), near = show && pd < WorldBoss.FAN_VIEW;
            foreach (var f in w.Fans)
            {
                if (f.ActorId == 0) continue;
                var a = PcOf(f.ActorId);
                if (a == null)
                {
                    // TickPcs cho người gục về thành (đổi map của hồ sơ): nằm chờ hồi sinh rồi quay lại
                    if (f.G.S.Map != w.Boss.Map && !f.Gone) { f.Down = Math.Max(f.Down, Math.Floor(w.FanRng.Range(WorldBoss.FAN_DOWN_MIN, WorldBoss.FAN_DOWN_MAX))); f.G.Act = "wb"; if (!f.Roster) f.G.S.Map = w.Boss.Map; }
                    f.ActorId = 0; f.BoxGo = null; continue;
                }
                if (!near || f.Gone || (!f.Roster && !f.G.On)) { PkForget(a); Pcs.Remove(a); pcs.Remove(a.Id); f.ActorId = 0; f.BoxGo = null; }
            }
            // Người chơi ảo giang hồ của đám đông do PcSync dựng (map hồ sơ là map boss)
            foreach (var a in Pcs) if (pcs.TryGetValue(a.Id, out var s) && w.FanOf.TryGetValue(s.G, out var ff) && ff.ActorId == 0) ff.ActorId = a.Id;
            if (!near || pd >= WorldBoss.FAN_VIEW - WorldBoss.FAN_FAR) return;
            int add = 0;
            foreach (var f in w.Fans)
            {
                if (Pcs.Count >= GhViewCap || add >= WorldBoss.FAN_SPAWN_S) break;
                if (f.ActorId != 0 || !WbFanUp(f) || (w.Status == "dead" && (f.GotBox || f.BoxAt < 0)) || (f.Roster && GhInParty(f.G))) continue;
                int n0 = Pcs.Count; PcSpawn(f.G); if (Pcs.Count == n0) continue;
                f.ActorId = Pcs[Pcs.Count - 1].Id; add++;
            }
        }

        /// <summary>Chỗ hiện thân của một người trong đám đông: cách chỗ tụ FAN_NEAR tới FAN_FAR ô, đi tới được chỗ tụ; null khi không phải người của đám đông</summary>
        Pt WbSpotFor(GhLive g)
        {
            var w = Wb; if (w == null || w.Spread || !w.FanOf.ContainsKey(g) || !WbCanShow()) return null;
            var c = WbCrowdAt(w); var rng = WbRng;
            for (int i = 0; i < 10; i++)
            {
                double an = rng.Next() * 6.28, r = WorldBoss.FAN_NEAR + rng.Next() * (WorldBoss.FAN_FAR - WorldBoss.FAN_NEAR);
                var q = PathFind.NearestFree(Map, new Pt(c.X + JsMath.Cos(an) * r, c.Y + JsMath.Sin(an) * r));
                if (q != null && PathFind.FindPath(Map, q, new Pt(c.X, c.Y)).Count > 0) return q;
            }
            return null;
        }

        /// <summary>Người hiện thân của đám đông lúc boss còn sống thì nhắm thân boss (PcTarget gọi trước mọi luật chọn quái); null khi không phải</summary>
        Actor WbPcTarget(PcState s)
        {
            var w = Wb; if (w == null || w.Status != "live" || w.Spread || !w.FanOf.ContainsKey(s.G)) return null;
            var b = WbBody(); return b != null && b.Hp > 0 && b.State != "dead" ? b : null;
        }

        /// <summary>
        /// Người hiện thân của đám đông sau khi boss gục (TickPcs gọi): chạy tới hộp đã chọn, tới nơi thì lấy (hộp đã bị lấy thì thôi), không
        /// thì dạo quanh xác chờ; true là đã điều khiển nhịp này. Boss còn sống hay đám đông đã tản thì trả false
        /// </summary>
        bool WbPcTick(Actor a, PcState s, double dt)
        {
            var w = Wb; if (w == null || w.Status != "dead" || w.Spread || !w.FanOf.TryGetValue(s.G, out var f)) return false;
            s.Ax = w.DeadX; s.Ay = w.DeadY; a.Target = 0;
            var b = f.BoxGo;
            if (b != null && b.Taken) { f.BoxGo = b = null; }
            if (b == null) { PcWander(a, s, dt); return true; }
            if (Dist(a.X, a.Y, b.X, b.Y) <= WorldBoss.OPEN_R * 0.8) { b.Taken = true; f.GotBox = true; f.BoxGo = null; a.State = "idle"; a.StateT = 0; a.Path = new List<Pt>(); Rev++; return true; }
            if (a.Path.Count == 0) { var path = PathFind.FindPath(Map, new Pt(a.X, a.Y), new Pt(b.X, b.Y)); if (path.Count == 0) { b.Taken = true; f.GotBox = true; f.BoxGo = null; return true; } a.Path = path; }
            Follow(a, dt); a.State = a.Path.Count > 0 ? "move" : "idle";
            return true;
        }
    }
}
