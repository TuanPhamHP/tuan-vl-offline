// Mục tiêu trận Nhạn Môn Quan (docs/thiet-ke/chien-truong-bot.md mục C2, chủ dự án chốt 28/12/2026): lính, sĩ quan, chuỗi tướng, tiễn tháp
// chặn ngự đạo và ba hỏa pháo theo script server (script/newbattles/mainbattle). NPC phe địch nằm trong Mobs nên người chơi, đồng đội đánh
// được như mọi kẻ địch; NPC phe người chơi nằm trong BfNpcMine, đòn, đạn, vùng của bot phe địch trúng được (FoeResolve, TickProj, TickZones).
// Hỏa pháo khẩu giữa chưa ai chiếm nằm ở cả hai chỗ. Ai hạ NPC cũng tính như server: người hạ được điểm cá nhân, phe được điểm công cộng
// (npc_death.lua process_player_kill_npc), NPC hạ NPC thì chỉ đếm cho chuỗi tướng. Số ở Data/ChienTruongMuc.cs. Ngẫu nhiên dùng Rng của trận
// (sinh NPC, tỉ lệ trúng pháo), như mọi đòn đánh trong trận.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Một NPC của trận: loại, phe (null là pháo chưa ai chiếm), chỗ đứng gốc, giờ sinh lại (giây giao chiến, âm là không sinh lại)</summary>
        public sealed class BfNpc
        {
            public Actor A; public ChienTruongMuc.Kind K; public string Side; public Pt Post; public int Slot; public bool Ranged;
            public double Respawn = -1, Cd, Pick, Fire; public double TargetId;
            /// <summary>Pháo vừa bị hạ: phe sẽ giữ pháo khi sinh lại ở nhịp sau</summary>
            public string Capture;
        }
        /// <summary>Tướng chờ ra ở nhịp kế (phe, bậc 1 Tiên phong, 2 Tướng quân, 3 Nguyên soái, ra vì ngưỡng điểm): ApplyDamage không đổi danh sách giữa vòng duyệt</summary>
        readonly List<(string side, int stage, bool byPts)> bfStageQ = new List<(string, int, bool)>();
        readonly List<BfNpc> bfNpcs = new List<BfNpc>();
        /// <summary>NPC phe người chơi đang đứng (không nằm trong Mobs): renderer vẽ, HUD đặt tên</summary>
        public readonly List<Actor> BfNpcMine = new List<Actor>();
        /// <summary>NPC đòn của phe địch trúng được: NPC phe người chơi và hỏa pháo chưa ai chiếm</summary>
        readonly List<Actor> bfFoeHit = new List<Actor>();
        /// <summary>Ô của hai ngự đạo đang bị chặn (chỉ số ô, giá trị gốc) theo phe [0] Tống, [1] Liêu; bản đồ trận là bản sao riêng nên không đụng bản lưu chung</summary>
        readonly List<int>[] bfRoad = { new List<int>(), new List<int>() };

        /// <summary>Mọi NPC của trận (HUD, bảng theo dõi đọc)</summary>
        public IReadOnlyList<BfNpc> BfNpcs => bfNpcs;
        static int BfSi(string side) => side == Points.SIDE_LIEU ? 1 : 0;
        BfNpc BfNpcOf(Actor a) { if (a == null || a.Kind != "bfn") return null; foreach (var n in bfNpcs) if (n.A == a) return n; return null; }
        /// <summary>NPC này đứng về phe người chơi (đánh bot phe địch, bị bot phe địch đánh)</summary>
        public bool BfNpcIsMine(Actor a) => BfNpcOf(a)?.Side == Bf?.Side;

        /// <summary>Đặt NPC vào đúng danh sách theo phe và còn sống: phe địch và pháo trung lập vào Mobs, phe người chơi và pháo trung lập vào bfFoeHit</summary>
        void BfNpcPlace(BfNpc n)
        {
            var a = n.A; Mobs.Remove(a); BfNpcMine.Remove(a); bfFoeHit.Remove(a);
            if (a.Hp <= 0) return;
            if (n.Side != Bf.Side) Mobs.Add(a);
            if (n.Side == Bf.Side) BfNpcMine.Add(a);
            if (n.Side != Bf.Foe) bfFoeHit.Add(a);
        }

        /// <summary>Dựng thân NPC: mẫu quái của game làm hình, cấp, máu, lực tay, tỉ lệ phòng của loại (chỉ số khác theo thang quái JX2 của cấp đó)</summary>
        Actor BfNpcBody(ChienTruongMuc.Kind k, string side, Pt at, bool ranged, string name)
        {
            var baseDef = World.MOBS[ranged ? k.RangedOf(side) : k.MobOf(side)];
            var look = ScaledLook(baseDef.Look, (baseDef.Look.Scale ?? 1) * k.Scale);
            var def = new MobDef { Id = "ct_" + k.Type + "_" + side + (ranged ? "_r" : ""), Name = name, Look = look, Hp = 1, Atk = 1, Spd = k.Spd, Range = ranged ? k.RangedRange : k.Range, AtkCd = 1, Xp = 0, Aggro = k.Aggro, Elem = "vo" };
            var p = PathFind.NearestFree(Map, at) ?? at;
            var m = MkMob(def, k.Lvl, p.X, p.Y, false, false); Mobs.Remove(m);
            var st = m.St; double lo = ranged ? k.RangedMin : k.AtkMin, hi = ranged ? k.RangedMax : k.AtkMax;
            st.HpMax = k.Hp; st.PatkMin = st.MatkMin = lo; st.PatkMax = st.MatkMax = Math.Max(lo + 1, hi); st.Patk = st.Matk = (lo + hi) / 2;
            st.Pdef = st.Mdef = k.Def; st.PdefP = st.MdefP = k.DefP;
            m.Hp = st.HpMax; m.Kind = "bfn"; m.Name = name; m.R = 0.32 * (look.Scale ?? 1);
            if (k.Type == ChienTruongMuc.TOWER) m.Buffs.Add(new Buff { Id = "ct_thap", Name = "Tiễn tháp", T = 1e9, Dur = 1e9, Good = true, Inv = true, Color = "#c8bda8" });
            return m;
        }

        /// <summary>Thêm một NPC vào trận ở chỗ đứng gốc của nó</summary>
        BfNpc BfNpcAdd(int type, string side, Pt post, int slot, bool ranged = false)
        {
            var k = ChienTruongMuc.KindOf(type);
            string name = type == ChienTruongMuc.CANNON ? ChienTruongMuc.CannonName(side) : ranged ? k.RangedNameOf(side) : k.NameOf(side);
            var n = new BfNpc { K = k, Side = side, Post = post, Slot = slot, Ranged = ranged, A = BfNpcBody(k, side, post, ranged, name) };
            bfNpcs.Add(n); BfNpcPlace(n); Rev++;
            return n;
        }

        /// <summary>Sinh lại một NPC đã gục ở chỗ đứng gốc, đầy máu</summary>
        void BfNpcRevive(BfNpc n)
        {
            var a = n.A; var at = PathFind.NearestFree(Map, n.Post) ?? n.Post;
            a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Hp = a.St.HpMax; a.State = "idle"; a.StateT = 0; a.Path = new List<Pt>(); a.Target = 0; a.Returning = null;
            if (n.K.Type != ChienTruongMuc.TOWER) a.Buffs = new List<Buff>();
            if (n.K.Type == ChienTruongMuc.CANNON && n.Capture != null) { n.Side = n.Capture == "-" ? null : n.Capture; a.Name = ChienTruongMuc.CannonName(n.Side); n.Capture = null; }
            n.Respawn = -1; n.Cd = 0; n.TargetId = 0; BfNpcPlace(n); Rev++;
        }

        /// <summary>
        /// Khai chiến (RunMission, mission.lua 46–86): lính, Hiệu úy, Đô thống mỗi phe, tiễn tháp chặn hai ngự đạo, ba hỏa pháo (khẩu giữa chưa ai
        /// chiếm vì game không có trận Pháo đài, khẩu bên phe nào của phe đó). Bản đồ trận là bản sao riêng để chặn ngự đạo
        /// </summary>
        void BfNpcBegin()
        {
            if (Bf.Tmt != null || Bf.Qhc != null || bfNpcs.Count > 0) return;
            foreach (var side in new[] { Points.SIDE_TONG, Points.SIDE_LIEU })
            {
                var s = ChienTruongMuc.SpotsOf(side);
                for (int i = 0; i < ChienTruongMuc.SOLDIER_N; i++) BfNpcAdd(ChienTruongMuc.SOLDIER, side, s.Soldier[i % s.Soldier.Length], i, i % 2 == 1);
                for (int i = 0; i < ChienTruongMuc.LOOEY_N; i++) BfNpcAdd(ChienTruongMuc.LOOEY, side, s.Looey[i % s.Looey.Length], i);
                for (int i = 0; i < ChienTruongMuc.CAPTAIN_N; i++) BfNpcAdd(ChienTruongMuc.CAPTAIN, side, s.Captain[i % s.Captain.Length], i);
                for (int i = 0; i < s.Tower.Length; i++) BfNpcAdd(ChienTruongMuc.TOWER, side, s.Tower[i], i);
                BfRoadBlock(side, true);
            }
            for (int i = 0; i < ChienTruongMuc.CANNON_AT.Length; i++) BfNpcAdd(ChienTruongMuc.CANNON, i == 0 ? null : i == 1 ? Points.SIDE_TONG : Points.SIDE_LIEU, ChienTruongMuc.CANNON_AT[i], i);
        }

        /// <summary>Bản đồ trận là bản sao của bản lưu chung, để chặn, mở ngự đạo trên lưới mà không làm hỏng bản đồ của ván khác</summary>
        void BfOwnMap()
        {
            var m = Map; var copy = new MapRt { N = m.N, Block = (byte[])m.Block.Clone(), Def = m.Def, Props = m.Props, Camps = m.Camps, Water = m.Water, Entry = m.Entry, Boss = m.Boss, Road = m.Road, Portals = m.Portals };
            Map = copy;
        }

        /// <summary>
        /// Chặn hay mở ngự đạo của phe (trap_royal_road.lua 17–33: lối tắt bị đẩy lùi tới khi Tướng quân phe đó xuất hiện; Destroy_ArrowBuilding,
        /// mainbattle_head.lua 324–331): chặn là đánh dấu ô chặn trên dải trap của server (ChienTruongMuc.ROAD_*), mở là trả ô về như cũ
        /// </summary>
        void BfRoadBlock(string side, bool on)
        {
            var cells = bfRoad[BfSi(side)];
            if (!on) { foreach (var k in cells) Map.Block[k] = 0; cells.Clear(); Rev++; return; }
            if (cells.Count > 0) return;
            var seg = ChienTruongMuc.RoadOf(side); double len = JsMath.Hypot(seg[1].X - seg[0].X, seg[1].Y - seg[0].Y); int n = Map.N;
            for (double t = 0; t <= len; t += 0.25)
            {
                double x = seg[0].X + (seg[1].X - seg[0].X) * t / len, y = seg[0].Y + (seg[1].Y - seg[0].Y) * t / len;
                for (int dj = -1; dj <= 1; dj++)
                    for (int di = -1; di <= 1; di++)
                    {
                        int i = (int)Math.Floor(x) + di, j = (int)Math.Floor(y) + dj; if (i < 0 || j < 0 || i >= n || j >= n) continue;
                        int k = j * n + i; if (Map.Block[k] != 0 || Map.Water != null && Map.Water[k] != 0) continue;
                        Map.Block[k] = 1; cells.Add(k);
                    }
            }
            // Người đang đứng trên dải chặn thì đẩy ra ô trống gần nhất
            void unstick(Actor a) { if (a != null && a.Hp > 0 && Blocked(a.X, a.Y)) { var p = PathFind.NearestFree(Map, new Pt(a.X, a.Y)); if (p != null) { a.X = a.Px = p.X; a.Y = a.Py = p.Y; a.Path = new List<Pt>(); } } }
            unstick(Player); foreach (var a in Allies) unstick(a); foreach (var a in bfFoes) unstick(a);
            Rev++;
        }

        /// <summary>Ngự đạo của phe đang mở (Tướng quân phe đó đã xuất hiện)</summary>
        public bool BfRoadOpen(string side) => Bf != null && Bf.Stage[BfSi(side)] >= 2;

        /// <summary>
        /// Mỗi nhịp giao chiến: NPC tìm kẻ địch gần chỗ đứng (người, NPC, pháo phe khác) trong tầm phát hiện, đuổi trong dây buộc rồi đánh mỗi giây
        /// (cột thời gian mỗi đòn 18 khung của server); hết địch thì về chỗ. Hỏa pháo bắn mỗi 10 giây; lính gục sinh lại ở mốc 3 phút kế tiếp
        /// </summary>
        void TickBfNpcs(double dt)
        {
            if (bfNpcs.Count == 0 || Bf.Phase != "fight") return;
            if (bfStageQ.Count > 0) { var q = bfStageQ.ToArray(); bfStageQ.Clear(); foreach (var (side, stage, byPts) in q) BfGeneral(side, stage, byPts); }
            foreach (var a in BfNpcMine) PreTick(a, dt);
            for (int i = 0; i < bfNpcs.Count; i++)
            {
                var n = bfNpcs[i]; var a = n.A;
                if (a.Hp <= 0)
                {
                    // Xác NPC phe người chơi nằm 1,1 giây như quái trong Mobs rồi mới bỏ khỏi danh sách vẽ
                    if (a.StateT > 1.1 && (BfNpcMine.Contains(a) || bfFoeHit.Contains(a))) BfNpcPlace(n);
                    if (n.Respawn >= 0 && Bf.T >= n.Respawn) BfNpcRevive(n);
                    continue;
                }
                // Độc, choáng, giảm tốc trên NPC phe địch cũng phải tính (TickMob không chạy cho NPC chiến trường)
                if (n.K.Type != ChienTruongMuc.TOWER) { TickBuffs(a, dt); if (a.Hp <= 0) continue; }
                if (n.K.Type == ChienTruongMuc.CANNON) { n.Fire += dt; if (n.Fire >= ChienTruongMuc.FIRE_EVERY) { n.Fire -= ChienTruongMuc.FIRE_EVERY; BfCannonFire(n); } continue; }
                if (n.K.Type == ChienTruongMuc.TOWER) continue;
                if (HasStun(a)) { if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); } continue; }
                n.Cd -= dt; n.Pick -= dt;
                if (a.State == "cast" && a.StateT >= a.CastDur) { a.State = "idle"; a.StateT = 0; }
                var t = n.TargetId != 0 ? BfNpcFoeAlive(n, n.TargetId) : null;
                if (n.Pick <= 0 || t == null) { n.Pick = ChienTruongMuc.PICK; t = BfNpcPick(n); n.TargetId = t?.Id ?? 0; }
                if (t == null)
                {
                    if (Dist(a.X, a.Y, n.Post.X, n.Post.Y) > 0.8) Chase(a, n.Post.X, n.Post.Y, 0.4, dt);
                    else if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); }
                    continue;
                }
                double range = n.Ranged ? n.K.RangedRange : n.K.Range, d = Dist(a.X, a.Y, t.X, t.Y);
                if (d > range + t.R || !ClearLine(a.X, a.Y, t.X, t.Y, 0.05)) { if (a.State != "cast") Chase(a, t.X, t.Y, range * 0.8, dt); continue; }
                if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); }
                a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X);
                if (n.Cd > 0) continue;
                n.Cd = ChienTruongMuc.ATK_CD; a.State = "cast"; a.StateT = 0; a.CastDur = 0.6;
                Hit(a, t, 1);
            }
        }

        /// <summary>Kẻ địch còn đánh được của NPC n theo id (null nếu đã gục, vào hậu doanh hay ra khỏi dây buộc)</summary>
        Actor BfNpcFoeAlive(BfNpc n, double id)
        {
            var t = Actor(id); if (t == null || t.Hp <= 0 || (t == Player && Dead)) return null;
            if (BfPerson(t) && BfSafe(t)) return null;
            if (Dist(t.X, t.Y, n.Post.X, n.Post.Y) > n.K.Leash) return null;
            return t;
        }

        /// <summary>Kẻ địch gần nhất trong tầm phát hiện của NPC, không quá dây buộc tính từ chỗ đứng gốc: người phe kia, NPC và pháo không cùng phe</summary>
        Actor BfNpcPick(BfNpc n)
        {
            var a = n.A; Actor best = null; double bd = n.K.Aggro;
            void look(Actor o)
            {
                if (o == null || o.Hp <= 0 || (o == Player && Dead) || (BfPerson(o) && BfSafe(o)) || Hidden(o)) return;
                double d = Dist(a.X, a.Y, o.X, o.Y); if (d >= bd || Dist(o.X, o.Y, n.Post.X, n.Post.Y) > n.K.Leash) return;
                if (!ClearLine(a.X, a.Y, o.X, o.Y, 0.05)) return;
                bd = d; best = o;
            }
            if (n.Side == Bf.Foe) { look(Player); foreach (var o in Allies) look(o); }
            else if (n.Side == Bf.Side) foreach (var o in bfFoes) look(o);
            foreach (var m in bfNpcs) if (m != n && m.Side != n.Side && m.K.Type != ChienTruongMuc.TOWER && m.A.Hp > 0) look(m.A);
            return best;
        }

        /// <summary>
        /// Hỏa pháo bắn (injure_timer.lua): mỗi người không cùng phe với pháo đứng trong tầm, ngoài hậu doanh, trúng theo tỉ lệ của hệ phái, mất
        /// thẳng số sinh lực của hệ phái (tRouteHurt, mainbattle_head.lua 109–144); pháo chưa ai chiếm bắn mọi người
        /// </summary>
        void BfCannonFire(BfNpc n)
        {
            var c = n.A; double r = ChienTruongMuc.CANNON_R[n.Slot];
            void fire(Actor o, string side, string branch)
            {
                if (o == null || o.Hp <= 0 || side == n.Side || BfSafe(o) || Dist(o.X, o.Y, c.X, c.Y) > r) return;
                var h = ChienTruongMuc.RouteHurt(branch); if (h.p <= 0 || !Rng.Chance(h.p)) return;
                Emit(new FxEvent { Fx = "hit", X = o.X, Y = o.Y, Dir = 0, R = 0.8, Color = "#ff9a40", Src = c.Id });
                ApplyDamage(o, h.dmg, false, c.Id, false);
                if (o == Player) Log("Bạn bị hỏa pháo đánh trúng! Tổn thất " + Js.Grp(h.dmg) + " điểm sinh lực", "bad");
            }
            if (!Dead) fire(Player, Bf.Side, C.Branch);
            foreach (var o in Allies.ToArray()) fire(o, Bf.Side, ally.TryGetValue(o.Id, out var s) ? s.C?.Branch : null);
            foreach (var o in bfFoes.ToArray()) fire(o, Bf.Foe, ally.TryGetValue(o.Id, out var s) ? s.C?.Branch : null);
        }

        /// <summary>
        /// Một NPC vừa gục (ApplyDamage gọi): pháo đổi sang phe người hạ và sinh lại đầy máu; NPC khác đếm cho chuỗi tướng như
        /// process_camp_fight_camp (npc_death.lua 116–245), lính hẹn sinh lại ở mốc 3 phút kế tiếp, Nguyên soái gục là phe kia thắng ngay. Người phe
        /// kia hạ thì được điểm cá nhân, phe người hạ được điểm công cộng rồi xét ngưỡng tướng (process_player_kill_npc, 54–113)
        /// </summary>
        void BfNpcDown(Actor a, double src)
        {
            var n = BfNpcOf(a); if (n == null) return;
            var b = Bf; a.State = "dead"; a.StateT = 0; a.Path = new List<Pt>(); a.Target = 0;
            bool byMe = src == Player.Id; var ka = byMe ? Player : Actor(src);
            string ks = byMe ? b.Side : ka == null ? null : ka.Kind == "ally" ? b.Side : ka.Kind == "bf" ? b.Foe : ka.Kind == "bfn" ? BfNpcOf(ka)?.Side : null;
            bool person = byMe || (ka != null && (ka.Kind == "ally" || ka.Kind == "bf"));
            var k = n.K; string side = n.Side;
            if (k.Type == ChienTruongMuc.CANNON)
            {
                // Pháo đổi chủ (Create_Emplacement): người, NPC hạ thì sang phe đó ở nhịp sau; vùng, độc vô chủ thì giữ phe cũ
                n.Capture = ks ?? side ?? "-"; n.Respawn = b.T;
                if (ks != null && ks != side) Log($"Phe {Points.SideName(ks)} đã chiếm {(n.Slot == 0 ? "hỏa pháo giữa" : "hỏa pháo phe " + Points.SideName(n.Slot == 1 ? Points.SIDE_TONG : Points.SIDE_LIEU))}.", ks == b.Side ? "good" : "bad");
            }
            else
            {
                int si = BfSi(side);
                switch (k.Type)
                {
                    case ChienTruongMuc.SOLDIER:
                        b.DeadSoldier[si]++; n.Respawn = (Math.Floor(b.T / ChienTruongMuc.SOLDIER_RESPAWN) + 1) * ChienTruongMuc.SOLDIER_RESPAWN; break;
                    case ChienTruongMuc.LOOEY:
                        if (++b.DeadLooey[si] == ChienTruongMuc.LOOEY_N && b.DeadCaptain[si] == ChienTruongMuc.CAPTAIN_N) bfStageQ.Add((side, 1, false));
                        break;
                    case ChienTruongMuc.CAPTAIN:
                        if (++b.DeadCaptain[si] == ChienTruongMuc.CAPTAIN_N)
                        {
                            if (b.DeadLooey[si] == ChienTruongMuc.LOOEY_N) bfStageQ.Add((side, 1, false));
                            if (b.DeadPioneer[si] == 1) bfStageQ.Add((side, 2, false));
                        }
                        break;
                    case ChienTruongMuc.PIONEER:
                        if (++b.DeadPioneer[si] == 1)
                        {
                            if (b.DeadGeneral[si] == 1) bfStageQ.Add((side, 3, false));
                            if (b.DeadCaptain[si] == ChienTruongMuc.CAPTAIN_N) bfStageQ.Add((side, 2, false));
                        }
                        break;
                    case ChienTruongMuc.GENERAL:
                        if (++b.DeadGeneral[si] == 1 && b.DeadPioneer[si] == 1) bfStageQ.Add((side, 3, false));
                        break;
                    case ChienTruongMuc.MARSHAL:
                        {
                            string win = ChienTruong.Other(side), who = byMe ? Player.Name : ka?.Name ?? a.Name;
                            Log($"{who} đã đánh bại nguyên soái phe {Points.SideName(side)}, phe {Points.SideName(win)} giành thắng lợi chung cuộc.", win == b.Side ? "good" : "bad");
                            b.WinBy = win; break;
                        }
                }
            }
            if (byMe) Emit(new KillEvent { Mob = "bfn", Name = a.Name, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
            // Điểm: chỉ khi người phe khác hạ (NPC hạ NPC không ai được điểm, npc_death.lua 27–52)
            if (person && ks != null && ks != side)
            {
                double pt = k.Pt, sp = 0;
                bool cap = k.Type == ChienTruongMuc.SOLDIER && (b.SoldierPts.TryGetValue(src, out sp) ? sp : 0) >= ChienTruongMuc.SOLDIER_PT_CAP;
                if (!cap)
                {
                    if (k.Type == ChienTruongMuc.SOLDIER) b.SoldierPts[src] = sp + pt;
                    if (byMe) { BfGain(pt); b.Act = Math.Min(ChienTruong.ACT_MAX, b.Act + Math.Floor(k.Act * ChienTruong.ActK(C.Branch))); }
                    else b.BotPts[src] = (b.BotPts.TryGetValue(src, out var bp) ? bp : 0) + pt;
                }
                else if (byMe) b.Act = Math.Min(ChienTruong.ACT_MAX, b.Act + Math.Floor(k.Act * ChienTruong.ActK(C.Branch)));
                if (ks == b.Side) b.PubMine += pt; else b.PubTheirs += pt;
                BfJudge(ks);
            }
            Rev++;
        }

        /// <summary>
        /// Ngưỡng tướng theo điểm (Judge_State_By_Point, mainbattle_head.lua 405–444): điểm công cộng của phe vừa ghi điểm đạt 100, 200, 400 nhân số
        /// người phe kia thì tướng kế tiếp của phe kia ra
        /// </summary>
        void BfJudge(string side)
        {
            var b = Bf; string foe = ChienTruong.Other(side); int fi = BfSi(foe);
            double pts = side == b.Side ? b.PubMine : b.PubTheirs, cnt = foe == b.Side ? ChienTruong.ALLY_N + 1 : ChienTruong.FOE_N;
            int st = b.Stage[fi];
            double need = st == 0 ? 100 : st == 1 ? 200 : st == 2 ? 400 : double.MaxValue;
            if (pts < cnt * need) return;
            if (bfStageQ.Exists(q => q.side == foe && q.stage == st + 1)) return;
            Log($"Tích lũy phe {Points.SideName(side)} vượt quá {Js.Grp(cnt * need)}, buộc {(st == 0 ? "tiên phong" : st == 1 ? "đại tướng" : "nguyên soái")} phe {Points.SideName(foe)} xuất hiện.", foe == b.Foe ? "good" : "bad");
            bfStageQ.Add((foe, st + 1, true));
        }

        /// <summary>
        /// Tướng kế tiếp của phe ra (Try_To_Create_FightNPC, mainbattle_head.lua 334–403): chỉ khi phe đó đang ở bậc ngay dưới; các lớp dưới đã gục
        /// sống lại; Tướng quân ra thì tiễn tháp ngự đạo của phe đó bị phá, ngự đạo mở. byPts: ra vì ngưỡng điểm (câu báo đã in ở BfJudge)
        /// </summary>
        void BfGeneral(string side, int stage, bool byPts)
        {
            var b = Bf; int si = BfSi(side); if (b.Stage[si] != stage - 1) return;
            string sn = Points.SideName(side), other = Points.SideName(ChienTruong.Other(side)), tone = side == b.Foe ? "good" : "bad";
            var s = ChienTruongMuc.SpotsOf(side);
            void revive(int type, ref int dead) { if (dead <= 0) return; foreach (var n in bfNpcs) if (n.Side == side && n.K.Type == type && n.A.Hp <= 0) BfNpcRevive(n); dead = 0; }
            if (stage == 1)
            {
                if (!byPts) Log($"Hiệu úy và đô thống của phe {sn} bị đánh bại, {sn} tiên phong đã xuất hiện.", tone);
                BfNpcAdd(ChienTruongMuc.PIONEER, side, s.Pioneer, 0); Log($"{sn} tiên phong đã xuất hiện", tone);
                revive(ChienTruongMuc.LOOEY, ref b.DeadLooey[si]); revive(ChienTruongMuc.CAPTAIN, ref b.DeadCaptain[si]);
            }
            else if (stage == 2)
            {
                if (!byPts) Log($"Đô thống tiên phong của phe {sn} bị đánh bại, {sn} đại tướng đã xuất hiện.", tone);
                BfNpcAdd(ChienTruongMuc.GENERAL, side, s.General, 0); Log($"{sn} tướng quân đã xuất hiện, hiện hậu doanh đối phương không ai trấn giữ, ta có thể tấn công vào đó!", tone);
                revive(ChienTruongMuc.LOOEY, ref b.DeadLooey[si]); revive(ChienTruongMuc.PIONEER, ref b.DeadPioneer[si]); revive(ChienTruongMuc.CAPTAIN, ref b.DeadCaptain[si]);
                foreach (var n in bfNpcs) if (n.Side == side && n.K.Type == ChienTruongMuc.TOWER && n.A.Hp > 0) { n.A.Hp = 0; n.A.State = "dead"; n.A.StateT = 0; BfNpcPlace(n); }
                BfRoadBlock(side, false);
            }
            else if (stage == 3)
            {
                if (!byPts) Log($"Đại tướng và tiên phong của phe {sn} bị đánh bại, {sn} nguyên soái đã xuất hiện.", tone);
                BfNpcAdd(ChienTruongMuc.MARSHAL, side, s.Marshal, 0); Log($"Phe {other} đã bức nguyên soái phe {sn} xuất hiện!", tone);
                revive(ChienTruongMuc.PIONEER, ref b.DeadPioneer[si]); revive(ChienTruongMuc.GENERAL, ref b.DeadGeneral[si]);
                revive(ChienTruongMuc.CAPTAIN, ref b.DeadCaptain[si]); revive(ChienTruongMuc.LOOEY, ref b.DeadLooey[si]);
            }
            b.Stage[si] = stage; b.StageAt[si] = b.T; Rev++;
        }

        /// <summary>Dọn NPC của trận (BfClear)</summary>
        void BfNpcClear()
        {
            foreach (var n in bfNpcs) Mobs.Remove(n.A);
            bfNpcs.Clear(); BfNpcMine.Clear(); bfFoeHit.Clear(); bfRoad[0].Clear(); bfRoad[1].Clear(); bfStageQ.Clear();
        }

        /// <summary>Tướng đang đứng của phe (Tiên phong, Tướng quân, Nguyên soái cao nhất còn sống); null nếu không có</summary>
        public Actor BfGeneralOf(string side)
        {
            Actor best = null; int bt = 0;
            foreach (var n in bfNpcs) if (n.Side == side && n.A.Hp > 0 && n.K.Type >= ChienTruongMuc.PIONEER && n.K.Type <= ChienTruongMuc.MARSHAL && n.K.Type > bt) { bt = n.K.Type; best = n.A; }
            return best;
        }
        /// <summary>Phe đang giữ hỏa pháo thứ i (0 giữa, 1 bên Tống, 2 bên Liêu); null là chưa ai chiếm</summary>
        public string BfCannonSide(int i) { foreach (var n in bfNpcs) if (n.K.Type == ChienTruongMuc.CANNON && n.Slot == i) return n.Side; return null; }
        /// <summary>Số NPC còn đứng của phe theo loại</summary>
        public int BfNpcCount(string side, int type) { int c = 0; foreach (var n in bfNpcs) if (n.Side == side && n.K.Type == type && n.A.Hp > 0) c++; return c; }
    }
}
