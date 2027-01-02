// Chiến trường Tống Liêu, trận chính Nhạn Môn Quan (docs/thiet-ke/chien-truong.md), vòng 1: một trận 15 phút (1 chuẩn bị, 14 giao chiến) trên bản đồ Chiến trường
// chính, phe người chơi 20 người (người chơi và 19 bot đồng đội Kind "ally"), phe địch 25 bot (Kind "bf", nằm trong Mobs để chiêu của phe
// ta trúng, phát chiêu bằng FoeResolve nên đạn, vùng của chúng trúng người chơi và đồng đội). Bot lấy từ 100 người chơi ảo giang hồ.
// Mỗi phe đứng ở lối ra hậu doanh của mình, quanh đó là vùng hòa bình; chết thì chờ ChienTruong.REVIVE giây rồi dậy ở đó, không mất gì.
// Điểm theo server (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 3.2): hạ người phe địch được điểm theo quân hàm người bị hạ cộng
// liên trảm, cộng vào điểm công cộng của phe; điểm cá nhân của người chơi cộng cùng lúc vào công trạng và điểm tích lũy; hết giờ phe nhiều
// điểm công cộng hơn thắng, thưởng theo BT_EndBattle (ChienTruong.Award). Lính, tướng, bảng điểm trên HUD làm ở các vòng sau. Trận không lưu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Trận chiến trường đang đánh; null là không ở chiến trường</summary>
        public sealed class BattleState
        {
            /// <summary>Phe của người chơi và phe địch (Points.SIDE_TONG, SIDE_LIEU)</summary>
            public string Side, Foe;
            /// <summary>"ready" (chuẩn bị, chưa ai đánh được ai), "fight" (giao chiến); T là giây đã qua của giai đoạn</summary>
            public string Phase = "ready"; public double T;
            /// <summary>Số mạng phe ta và phe địch đã hạ, số mạng người chơi hạ và số lần người chơi chết</summary>
            public int Mine, Theirs, MyKills, MyDeaths;
            /// <summary>Điểm công cộng phe ta và phe địch (BT_AddMissionPoint): mỗi mạng hạ được cộng điểm theo quân hàm người bị hạ và liên trảm</summary>
            public double PubMine, PubTheirs;
            /// <summary>Điểm trận của người chơi (trần ChienTruong.PT_CAP) và hệ số tích cực (phần trăm)</summary>
            public double Pts, Act = ChienTruong.ACT_START;
            /// <summary>Số mạng hạ liên tục chưa gục của từng người trong trận (theo Actor.Id), tính điểm liên trảm</summary>
            public readonly Dictionary<double, int> Series = new Dictionary<double, int>();
            /// <summary>Giây còn lại tới lúc người chơi dậy ở hậu doanh</summary>
            public double Down;
            /// <summary>Điểm trận của từng bot (theo Actor.Id), tính như điểm của người chơi: hạ được cộng điểm, bị hạ mất một phần ba; để xếp hạng</summary>
            public readonly Dictionary<double, double> BotPts = new Dictionary<double, double>();
            /// <summary>Map và chỗ đứng trước khi vào trận, hết trận trả về đó</summary>
            public string BackMap; public Pt BackAt;
            /// <summary>Giây mỗi phe đã yên ắng (không ai nhắm kẻ địch, Game.BfQuietTick): đủ lâu thì phe đó đẩy lên tìm địch</summary>
            public double QuietMine, QuietFoe;
            /// <summary>
            /// Mục tiêu trận (Game.ChienTruong.Npc.cs), theo phe [0] Tống, [1] Liêu: bậc tướng đã ra (0 chưa, 1 Tiên phong, 2 Tướng quân, 3 Nguyên
            /// soái, MV_NPC_TYPE_SONG…), giây giao chiến lúc ra; số lính, Hiệu úy, Đô thống, Tiên phong, Tướng quân đã gục từ lần sinh lại gần nhất
            /// (MV_KILL_SONG_…_COUNT). WinBy: phe hạ được Nguyên soái phe kia, thắng ngay ở nhịp sau
            /// </summary>
            public readonly int[] Stage = new int[2], DeadSoldier = new int[2], DeadLooey = new int[2], DeadCaptain = new int[2], DeadPioneer = new int[2], DeadGeneral = new int[2];
            public readonly double[] StageAt = new double[2];
            public string WinBy;
            /// <summary>Điểm cá nhân từ hạ lính của từng người (theo Actor.Id), trần ChienTruongMuc.SOLDIER_PT_CAP</summary>
            public readonly Dictionary<double, double> SoldierPts = new Dictionary<double, double>();
            /// <summary>Lệnh chỉ huy phe người chơi, phe địch (Game.ChienTruong.Lenh.cs)</summary>
            public readonly BfCmd CmdMine = new BfCmd(), CmdFoe = new BfCmd();
            /// <summary>Phần riêng của trận Thiên Môn Trận (Game.ThienMonTran.cs); null là trận Nhạn Môn Quan</summary>
            public TmtState Tmt;
            /// <summary>Phần riêng của trận lôi đài nhiều người Quần hùng chiến, Đội chiến (Game.QuanHung.cs); null là trận chiến trường</summary>
            public QhcState Qhc;
        }
        public BattleState Bf;
        /// <summary>Bot phe địch của trận (cả con đang chờ hồi sinh, đã rời Mobs)</summary>
        readonly List<Actor> bfFoes = new List<Actor>();
        Rng bfRng;

        /// <summary>Giây còn lại của giai đoạn đang chạy</summary>
        public double BattleLeft => Bf == null ? 0 : Math.Max(0, (Bf.Phase == "ready" ? BfReadyT : BfFightT) - Bf.T);
        /// <summary>Số trận còn đánh được hôm nay (giờ Việt Nam)</summary>
        public int BattleTurns()
        {
            var c = C; double day = Economy.DayOf(c.Epoch);
            return c.Mats[ChienTruong.K_DAY] == day ? Math.Max(0, ChienTruong.DAILY - (int)c.Mats[ChienTruong.K_N]) : ChienTruong.DAILY;
        }
        /// <summary>Vì sao chưa vào chiến trường được; null là vào được</summary>
        public string BattleWhy()
        {
            var c = C;
            if (Bf != null) return "Đang ở trong chiến trường.";
            if (Testing != null || Duel != null || Dungeon != null || InArena) return "Đang bận việc khác, chưa vào chiến trường được.";
            if (Dead) return "Đang trọng thương.";
            if (c.Lvl < ChienTruong.LVL) return "Cần đạt cấp " + Js.Grp(ChienTruong.LVL) + " mới vào chiến trường.";
            if (c.Sect == "tanthu") return "Phải bái sư nhập môn mới vào chiến trường.";
            if (string.IsNullOrEmpty(c.Side)) return "Chưa chọn phe Tống hay Liêu.";
            if (BattleTurns() <= 0) return "Hôm nay đã đánh đủ " + ChienTruong.DAILY + " trận chiến trường.";
            return null;
        }

        /// <summary>Vì sao chưa báo danh được ở NPC npcId (ChienTruong.SIGNUP_*): phải đứng gần, đúng phe của NPC, rồi tới BattleWhy; null là được</summary>
        public string SignUpWhy(string npcId)
        {
            string camp = ChienTruong.CampOfNpc(npcId); if (camp == null) return "Người này không nhận báo danh chiến trường.";
            if (!NearNpc(npcId)) return "Phải đứng gần " + (World.Npc(npcId)?.Name ?? "người báo danh") + ".";
            if (string.IsNullOrEmpty(C.Side)) return "Chưa chọn phe Tống hay Liêu.";
            if (C.Side != camp) return "Chỉ nhận người phe " + Points.SideName(camp) + "; phe " + Points.SideName(C.Side) + " báo danh ở " + World.Npc(ChienTruong.SignupOf(C.Side))?.Name + ".";
            return BattleWhy();
        }
        /// <summary>Báo danh ở NPC của phe mình rồi vào trận (EnterBattle)</summary>
        public bool SignUp(string npcId, bool buffer = false) => SignUpWhy(npcId) == null && EnterBattle(buffer);
        /// <summary>Chọn phe lần đầu ở NPC báo danh: theo phe của NPC (server xếp phe theo NPC người chơi báo danh), một lần duy nhất như ChooseSide</summary>
        public bool JoinSideAt(string npcId)
        {
            string camp = ChienTruong.CampOfNpc(npcId);
            return camp != null && NearNpc(npcId) && ChooseSide(camp);
        }

        /// <summary>
        /// Vào trận: mất một lượt, rời tổ đội, đứng ở hậu doanh phe mình; 19 bot phe ta và 25 bot phe địch vào theo. buffer: lập tổ đội chiến trường
        /// với một Nga Mi (Bots.BUFFER) đi theo buff cho người chơi. Server JX2 không cho tổ đội trong trận (BT_SetPlayerState gọi LeaveTeam,
        /// FORBIDENT_CREATE_TEAM); đây là yêu cầu của chủ dự án ngày 27/12/2026
        /// </summary>
        public bool EnterBattle(bool buffer = false)
        {
            if (BattleWhy() != null) return false;
            var c = C; double day = Economy.DayOf(c.Epoch);
            if (c.Mats[ChienTruong.K_DAY] != day) { c.Mats[ChienTruong.K_DAY] = day; c.Mats[ChienTruong.K_N] = 0; }
            c.Mats[ChienTruong.K_N] = c.Mats[ChienTruong.K_N] + 1;
            BfBegin(c.Side, null, buffer);
            return true;
        }

        /// <summary>
        /// Dựng trận (Nhạn Môn Quan khi tmt null, Thiên Môn Trận khi có): rời tổ đội, đứng ở hậu doanh phe side, bot hai phe theo số người của trận,
        /// buffer thì thêm Nga Mi đi theo buff
        /// </summary>
        void BfBegin(string side, TmtState tmt, bool buffer)
        {
            var c = C;
            if (Allies.Count > 0) { foreach (var a in Allies) ally.Remove(a.Id); Allies.Clear(); Log("Tổ đội tạm giải tán, vào chiến trường mỗi người một phe.", "info"); }
            Stop();
            Bf = new BattleState { Side = side, Foe = ChienTruong.Other(side), BackMap = Map.Def.Id, BackAt = new Pt(Player.X, Player.Y), Tmt = tmt };
            bfRng = new Rng(0xbf17 + c.Clock * 7 + nid);
            Enter(BfMapId, BfCamp(Bf.Side));
            // Nhạn Môn Quan: bản đồ trận là bản sao riêng để chặn, mở ngự đạo trên lưới (Game.ChienTruong.Npc.cs)
            if (tmt == null) { BfOwnMap(); c.Mats[ChienTruong.K_IN] = 1; }
            // Người chơi ảo giang hồ, mỗi trận một lượt xáo
            var pool = new List<GhDef>(GiangHo.ALL);
            for (int i = pool.Count - 1; i > 0; i--) { int j = (int)Math.Floor(bfRng.Next() * (i + 1)); var t = pool[i]; pool[i] = pool[j]; pool[j] = t; }
            int an = tmt != null ? ThienMonTran.ALLY_N : ChienTruong.ALLY_N, fn = tmt != null ? ThienMonTran.FOE_N : ChienTruong.FOE_N;
            // Thế giới giang hồ đã dựng (chủ dự án chốt 02/01/2027): phe cố định theo hồ sơ, đồng đội lấy từ phe người chơi, địch từ phe kia; bot
            // mang cấp, trùng sinh riêng, ưu tiên bot đủ cấp vào trận và đang không bỏ game, thiếu thì lấy bot cùng phe đã bái sư
            bfOwn = C.Gh?.Bots != null && C.Gh.Bots.Count > 0;
            if (bfOwn)
            {
                double min = tmt != null ? ThienMonTran.LVL : ChienTruong.LVL;
                var mine = new List<GhDef>(); var foe = new List<GhDef>();
                for (int pass = 0; pass < 2; pass++)
                    foreach (var d in pool)
                    {
                        var r = GhRec(d); if (r == null || mine.Contains(d) || foe.Contains(d)) continue;
                        double lv = Math.Floor(r.Lvl); if (pass == 0 ? lv < min || r.Quit > C.Epoch : lv < Skills.SECT_JOIN_LVL) continue;
                        var to = (r.Side ?? GiangHo.SideOf(d)) == Bf.Side ? mine : foe;
                        if (to.Count < (to == mine ? an : fn)) to.Add(d);
                    }
                for (int i = 0; i < mine.Count; i++) BfSpawn(mine[i], true, i);
                for (int i = 0; i < foe.Count; i++) BfSpawn(foe[i], false, i);
            }
            else
            {
                // Chưa có thế giới giang hồ: chia hai phe theo lượt xáo, cấp đẩy vào dải của người chơi, trùng sinh bằng người chơi
                int k = 0;
                for (int i = 0; i < an && pool.Count > 0; i++, k++) BfSpawn(pool[k % pool.Count], true, i);
                for (int i = 0; i < fn && pool.Count > 0; i++, k++) BfSpawn(pool[k % pool.Count], false, i);
            }
            // Vai của bot theo hồ sơ giang hồ (Game.ChienTruong.Lenh.cs, chỉ trận Nhạn Môn Quan)
            if (tmt == null) { BfAssignRoles(Allies); BfAssignRoles(bfFoes); }
            Log((tmt != null ? "Vào Thiên Môn Trận, Quân " : "Vào chiến trường Nhạn Môn Quan, phe ") + Points.SideName(Bf.Side) + ". Còn " + Js.Grp(BfReadyT) + " giây chuẩn bị.", "good");
            if (buffer) BfAddBuffer();
            Rev++;
        }

        /// <summary>Trận đang dựng dùng cấp, trùng sinh, phe riêng của bot (có thế giới giang hồ)</summary>
        bool bfOwn;
        /// <summary>Bản ghi giang hồ của hồ sơ d (cấp, trùng sinh, phe riêng); đọc cả khi giang hồ đang tắt; null khi thế giới chưa dựng</summary>
        GhBot GhRec(GhDef d)
        {
            var l = Gh.Count > 0 ? GhById(d.Id) : null; if (l != null) return l.S;
            if (C.Gh?.Bots != null) foreach (var x in C.Gh.Bots) if (x?.Id == d.Id) return x;
            return null;
        }

        /// <summary>Dựng một bot chiến trường từ hồ sơ giang hồ: phe ta vào Allies, phe địch vào Mobs (Kind "bf") và danh sách bfFoes</summary>
        void BfSpawn(GhDef d, bool mine, int slot)
        {
            var b = new BotDef { Id = "ct_" + d.Id, Name = d.Name, Sect = d.Sect, Branch = d.Branch, Female = d.Female };
            // Cấp, trùng sinh riêng của bot khi có thế giới giang hồ (bfOwn); không thì cấp theo dải của người chơi, trùng sinh bằng người chơi
            var rec = bfOwn ? GhRec(d) : null;
            double lv = Math.Max(Skills.SECT_JOIN_LVL, Math.Min(Bots.LVL_MAX, rec != null ? Math.Floor(rec.Lvl) : C.Lvl + Math.Round(mine ? bfRng.Range(ChienTruong.ALLY_LV_LO, ChienTruong.ALLY_LV_HI) : bfRng.Range(ChienTruong.FOE_LV_LO, ChienTruong.FOE_LV_HI))));
            double rb = rec?.Rebirth ?? C.Rebirth;
            // Vòng C (pk-ai.md mục 5): bot hai phe là nhân vật đầy đủ như người chơi cùng cấp (Chars.BuildFighter như bot giang hồ), đánh bằng bộ
            // não PK chung (Game.ChienTruong.Brain.cs); nhánh trống thì dựng kiểu cũ (BotChar) và đánh như cũ
            int tier = BfTier(d); bool brain = !string.IsNullOrEmpty(d.Branch);
            List<SkillDef> kit; Char c;
            // Trùng sinh riêng của bot (chủ dự án chốt 02/01/2027, thay luật bám người chơi 31/12/2026)
            if (brain) { c = Chars.BuildFighter(new FighterSpec { Name = d.Name, Gender = d.Female ? "nu" : "nam", Sect = d.Sect, Branch = d.Branch, Lvl = lv, Rebirth = rb, Tier = tier, Epoch = C.Epoch, Seed = GiangHo.Mix(GiangHo.Hash(d.Id), (uint)lv) }); kit = PcFarmKit(c); }
            else c = BotChar(b, lv, out kit);
            var st = Chars.CalcStats(c);
            var at = BfSpot(mine ? Bf.Side : Bf.Foe);
            var a = new Actor
            {
                Id = nid++, Kind = mine ? "ally" : "bf", Name = d.Name, Lvl = lv, X = at.X, Y = at.Y, Px = at.X, Py = at.Y, Dir = 0, R = 0.3,
                Hp = st.HpMax, Mp = st.MpMax, St = st, Buffs = new List<Buff>(), State = "idle", StateT = 0, CastDur = 0, Path = new List<Pt>(), Target = 0, Look = Chars.LookOf(c),
            };
            ally[a.Id] = new AllyState { Def = b, C = c, Kit = kit, Slot = slot };
            if (mine) Allies.Add(a);
            else { a.Def = PkDef(c.Sect); bfFoes.Add(a); Mobs.Add(a); }
            if (brain) BfBrainNew(a, ally[a.Id], d, mine, tier);
            bfGh[a.Id] = d;
        }

        /// <summary>Một chỗ trống trong vùng hòa bình của phe</summary>
        Pt BfSpot(string side)
        {
            var cp = BfCamp(side); double ang = bfRng.Range(0, Math.PI * 2), r = bfRng.Range(0, ChienTruong.PEACE_R * 0.6);
            return PathFind.NearestFree(Map, new Pt(cp.X + JsMath.Cos(ang) * r, cp.Y + JsMath.Sin(ang) * r)) ?? new Pt(cp.X, cp.Y);
        }

        /// <summary>Phe của một người trong trận: người chơi và đồng đội theo phe người chơi, bot Kind "bf" theo phe địch</summary>
        string BfSideOf(Actor a) => a.Kind == "bf" ? Bf.Foe : Bf.Side;
        /// <summary>Đứng trong vùng hòa bình của phe mình (không đánh được, không bị đánh)</summary>
        bool BfSafe(Actor a) { if (Bf.Qhc != null) return false; var cp = BfCamp(BfSideOf(a)); return Dist(a.X, a.Y, cp.X, cp.Y) < ChienTruong.PEACE_R; }
        /// <summary>Người trong trận (người chơi, đồng đội, bot địch): đòn giữa hai người nhân hệ số PK như giang hồ</summary>
        static bool BfPerson(Actor a) => a != null && (a.Kind == "player" || a.Kind == "ally" || a.Kind == "bf");

        /// <summary>
        /// Một người vừa gục trong trận (playerdeath.lua OnDeath): cộng mạng cho phe kia; người hạ được điểm theo quân hàm người bị hạ
        /// (ChienTruong.KILL_PT) cộng điểm liên kích (ChienTruong.SeriesPt), điểm đó vào điểm công cộng phe người hạ. Người chơi hạ thì điểm cá
        /// nhân, tích cực tăng, kênh chat báo tổng hạ gục, liên kích, tổng điểm; người chơi gục thì tích cực tăng, bị người phe địch hạ thì mất
        /// ⌈điểm của mình / 3⌉
        /// </summary>
        void BfDown(Actor a, double src)
        {
            // Lôi đài nhiều người: gục là bị loại, đếm số người hạ (Game.QuanHung.cs)
            if (Bf.Qhc != null) { QhcDown(a, src); return; }
            var b = Bf; bool foe = a.Kind == "bf";
            if (foe) { b.Mine++; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); ally[a.Id].Down = ChienTruong.REVIVE; ally[a.Id].Pend = null; }
            else b.Theirs++;
            bool me = a == Player; int rank = me ? Chars.RankOf(C) : 1; double kp = ChienTruong.KILL_PT[rank - 1];
            if (me) b.Act = Math.Min(ChienTruong.ACT_MAX, b.Act + Math.Floor(ChienTruong.ACT_DEATH * ChienTruong.ActK(C.Branch)));
            b.Series[a.Id] = 0;
            // Người hạ phải là người phe kia đang trong trận (đòn của quái, vùng vô chủ thì không ai được điểm)
            double sid = src; bool byMe = sid == Player.Id && foe;
            bool byFoe = !foe && bfFoes.Exists(x => x.Id == sid), byAlly = foe && Allies.Exists(x => x.Id == sid);
            if (!byMe && !byFoe && !byAlly) { Rev++; return; }
            // Thiên Môn Trận: hạ người không cộng điểm phe, không có điểm cá nhân (playerdeath.lua chỉ đếm số hạ, số gục cho độ tích cực)
            if (b.Tmt != null) { if (byMe) { b.MyKills++; Emit(new KillEvent { Mob = "bf", Name = a.Name, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl }); } Rev++; return; }
            int n = b.Series.TryGetValue(sid, out var s0) ? s0 + 1 : 1; b.Series[sid] = n;
            // Lệnh chỉ huy đếm người gục gần đây của mỗi phe (lệnh rút, Game.ChienTruong.Lenh.cs)
            (foe ? b.CmdFoe : b.CmdMine).Down.Add(b.T);
            double pt = kp + ChienTruong.SeriesPt(n);
            // Kênh chiến trường (Game.ChienTruong.Talk.cs): chỉ đọc, đếm người gục, liên trảm, chỉ huy gục để hô và cà khịa
            BfTalkDown(a, sid, n);
            if (foe) b.PubMine += pt; else b.PubTheirs += pt;
            // Điểm của bot để xếp hạng điểm cá nhân (bảng theo dõi chiến trường): người hạ được cộng, bot bị hạ mất một phần ba điểm của một mạng
            if (!byMe) b.BotPts[sid] = (b.BotPts.TryGetValue(sid, out var bp) ? bp : 0) + pt;
            if (!me) b.BotPts[a.Id] = Math.Max(0, (b.BotPts.TryGetValue(a.Id, out var vp) ? vp : 0) - Math.Ceiling(kp / 3));
            if (byMe)
            {
                b.MyKills++; Emit(new KillEvent { Mob = "bf", Name = a.Name, X = a.X, Y = a.Y, Xp = 0, Lvl = a.Lvl });
                HpBattleKill();
                b.Act = Math.Min(ChienTruong.ACT_MAX, b.Act + Math.Floor(ChienTruong.ACT_KILL * ChienTruong.ActK(C.Branch)));
                BfGain(pt);
                // Dòng báo mỗi mạng người chơi hạ (chủ dự án 30/12/2026): tổng điểm là điểm trận sau khi cộng
                Log($"Hạ gục {a.Name}, tổng hạ gục: {Js.Grp(b.MyKills)}, liên kích: {Js.Grp(n)}, tổng điểm: {Js.Grp(b.Pts)}", "good");
            }
            if (me && byFoe) BfLose(Math.Ceiling(kp / 3));
            Rev++;
        }
        /// <summary>Điểm cá nhân của người chơi (BT_AddPersonalPoint): không vượt trần điểm trận; cộng cùng lúc điểm trận, công trạng, điểm tích lũy</summary>
        void BfGain(double n)
        {
            var c = C; n = Math.Min(n, ChienTruong.PT_CAP - Bf.Pts); if (!(n > 0)) return;
            Bf.Pts += n; c.Merit += n; c.MeritSpend += n; Rev++;
        }
        /// <summary>Bị hạ (BT_DecPersonalPoint): trừ điểm trận (không đủ thì trừ hết phần đang có), điểm tích lũy cùng số đó, công trạng một phần ba</summary>
        void BfLose(double n)
        {
            var c = C; if (Bf.Pts < n) n = Bf.Pts; if (!(n > 0)) return;
            Bf.Pts -= n; c.MeritSpend = Math.Max(0, c.MeritSpend - n); c.Merit = Math.Max(0, c.Merit - Math.Ceiling(n / 3)); Rev++;
        }

        /// <summary>Hồi sinh một người ở vùng hòa bình phe mình, đầy máu và nội lực</summary>
        void BfRevive(Actor a)
        {
            var at = BfSpot(BfSideOf(a));
            a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Hp = a.St.HpMax; a.Mp = a.St.MpMax; a.State = "idle"; a.StateT = 0; a.Path = new List<Pt>(); a.Buffs = new List<Buff>(); a.Target = 0;
            if (a.Kind == "bf" && !Mobs.Contains(a)) Mobs.Add(a);
            if (a != Player) { if (ally.TryGetValue(a.Id, out var s0)) s0.Back = false; BfBrainLife(a, a.Kind == "ally"); }
        }

        void TickBattle(double dt)
        {
            if (Bf == null) return;
            if (Map.Def.Id != BfMapId) { BfClear(); return; }
            // Lôi đài nhiều người: giai đoạn, kết toán riêng, không hồi sinh (Game.QuanHung.cs)
            if (Bf.Qhc != null) { TickQhc(dt); return; }
            var p = Player; Bf.T += dt;
            if (Bf.Phase == "ready" && Bf.T >= BfReadyT)
            {
                Bf.Phase = "fight"; Bf.T = 0; Log(Bf.Tmt != null ? "Khai chiến! Phá trận nhãn, phe nào đạt " + Js.Grp(ThienMonTran.WIN_PT) + " điểm trước thì thắng." : "Khai chiến! Hạ Nguyên soái phe địch là thắng ngay, hết giờ phe nhiều điểm hơn thì thắng.", "good"); Rev++;
                // Lính, sĩ quan, tiễn tháp, hỏa pháo ra lúc khai chiến (RunMission, mission.lua 46–86)
                BfNpcBegin();
            }
            // Hạ được Nguyên soái phe kia ở nhịp trước: thắng ngay (npc_death.lua 220–241)
            else if (Bf.Phase == "fight" && Bf.WinBy != null) { EndBattle(); return; }
            else if (Bf.Phase == "fight" && Bf.T >= BfFightT) { if (Bf.Tmt != null) EndTmt(0); else EndBattle(); return; }
            // Người chơi gục: chờ REVIVE giây rồi dậy ở hậu doanh, không mất gì. Hồi ở doanh trại theo chỗ đứng, không nhân hồi phục nội lực nhận
            // được (Game.MpIn) [Đ]
            if (Dead) { Bf.Down -= dt; if (Bf.Down <= 0) { BfRevive(p); Rev++; } }
            else if (BfSafe(p)) { p.Hp = Math.Min(p.St.HpMax, p.Hp + p.St.HpMax * ChienTruong.CAMP_REGEN * dt); p.Mp = Math.Min(p.St.MpMax, p.Mp + p.St.MpMax * ChienTruong.CAMP_REGEN * dt); }
            if (Bf.Tmt != null && TickTmt(dt)) return;
            BfQuietTick(dt);
            BfCommandTick(dt);
            TickBfNpcs(dt);
            TickBfFoes(dt);
            BfTalkTick(dt);
        }

        /// <summary>
        /// Hết giờ: phe nhiều điểm công cộng hơn thắng (bằng nhau thì hòa); thưởng theo BT_EndBattle (ChienTruong.Award): điểm tích lũy, công
        /// trạng, Huân chương anh hùng khi thắng; kinh nghiệm, linh thạch theo hạng, Túi Quà đủ ở ChienTruong.FULL_TIMES lượt đầu mỗi ngày. Về lại
        /// map trước khi vào trận
        /// </summary>
        void EndBattle()
        {
            var b = Bf; var c = C; int r = b.PubMine > b.PubTheirs ? 1 : b.PubMine < b.PubTheirs ? -1 : 0;
            // Hạ Nguyên soái là thắng ngay, không so điểm (npc_death.lua 239: MV_WINNER = phe người hạ)
            if (b.WinBy != null) r = b.WinBy == b.Side ? 1 : -1;
            string res = r > 0 ? "thắng" : r < 0 ? "thua" : "hòa";
            BfTalkEnd(r);
            Log($"Chiến trường kết thúc: phe {Points.SideName(b.Side)} {res}, {Js.Grp(b.PubMine)} điểm so với {Js.Grp(b.PubTheirs)}. Bạn hạ {b.MyKills}, gục {b.MyDeaths}, được {Js.Grp(b.Pts)} điểm trận.", r < 0 ? "bad" : "good");
            var aw = ChienTruong.Award(r, b.Act, b.PubMine, ChienTruong.ALLY_N + 1, ChienTruong.FOE_N, b.Pts, Chars.RankOf(c));
            // Quân Công Chương đã chọn trước ở NPC báo danh (Game.LatVat.cs, sign_up_npc.lua get_all_award): trừ một cái, nhân công trạng, kinh nghiệm
            // trận đầu trong ngày, Huân chương theo loại; điểm tích lũy không nhân
            int qc = QcSpend(); bool win = r > 0;
            double merit = aw.Merit * LatVat.QC_MERIT[qc];
            c.MeritSpend += aw.Pts; c.Merit += merit;
            double hc = win ? LatVat.QC_HC_WIN[qc] : LatVat.QC_HC_LOSE[qc];
            if (hc > 0) c.Mats[VanSuc.HUAN_CHUONG] = c.Mats[VanSuc.HUAN_CHUONG] + hc;
            // Thưởng thêm KSG Nhạn Môn Quan (ksg_system_listener.lua): hệ số theo loại Quân Công cộng 1 khi thắng; Huân chương anh hùng khóa
            // (nStatus 4) và Hộp Quà Sự Kiện (Game.SuKienThang.cs) nhân hệ số
            double rate = LatVat.KsgRate(qc, win), hcK = LatVat.KSG_HC * rate; var hk = Shops.MatKey(VanSuc.HUAN_CHUONG, true);
            c.Mats[hk] = Math.Max(0, c.Mats[hk]) + hcK;
            SktGive(SuKienThang.SRC_CT * rate, "Thưởng chiến trường");
            // Chân khí Kinh mạch: trận chính Nhạn Môn Quan thua (hay hòa) 10, thắng 30 (AwardZhenQi_ZhanChang); chưa có cảnh giới thì không nhận
            KmGainQi(r > 0 ? KinhMach.QI_CT_WIN : KinhMach.QI_CT_LOSE, "Chiến trường Nhạn Môn Quan");
            // Bát Quái: 1 Linh thạch (Khảm) vào Tụ Linh Đỉnh theo cấp nhân vật (sign_up_primary_npc.lua; RNG riêng, Game.BatQuai.Rut.cs)
            BqBattleLuot();
            double day = Economy.DayOf(c.Epoch), xp = 0;
            // Lượt đủ thưởng (ChienTruong.FULL_TIMES lượt đầu trong ngày, chủ dự án 01/01/2027): lượt đếm lúc vào trận; trận vào hôm trước mà
            // xong sau nửa đêm cũng tính đủ
            int nth = (int)c.Mats[ChienTruong.K_N]; bool full = c.Mats[ChienTruong.K_DAY] != day || nth <= ChienTruong.FULL_TIMES;
            // Kinh nghiệm trận nhân Quân Công Chương, rồi thêm 5.000.000 kinh nghiệm JX2 không nhân (get_all_award); cả phần không dưới
            // ChienTruong.XP_DAY_MIN (chủ dự án 28/12/2026). Trước 01/01/2027 chỉ lần nhận thưởng đầu trong ngày
            if (full)
            {
                c.Mats[ChienTruong.K_XP] = day;
                xp = Js.Round(aw.Xp * World.XpNeed(c.Lvl, c.Rebirth) * LatVat.QC_XP[qc]) + WorldBoss.Xp(ChienTruong.XP_DAY_JX2, c.Lvl, c.Rebirth);
                if (c.Lvl < World.LEVEL_MAX) xp = Math.Max(xp, ChienTruong.XP_DAY_MIN);
            }
            Log($"Thưởng chiến trường: {Js.Grp(aw.Pts)} điểm tích lũy, {Js.Grp(merit)} công trạng" + (xp > 0 ? $", {Js.Grp(xp)} kinh nghiệm" : "") + $", {Js.Grp(hc + hcK)} Huân chương anh hùng"
                + (qc > 0 ? $" (dùng {ItemLooks.Goods(LatVat.QC[qc]).Name})" : "") + $" (tích cực {Js.Grp(Math.Min(ChienTruong.ACT_MAX, b.Act))}%).", "good");
            // Linh thạch theo hạng điểm cá nhân (chủ dự án chốt 29/12/2026), ở lượt đủ thưởng
            int rank = BfRank(out int nPeople);
            if (full)
            {
                double lst = ChienTruong.RankLsT(rank);
                if (lst > 0)
                {
                    c.LsT += lst; Emit(new LootEvent { Kind = "stone", Text = Js.Grp(lst) + " linh thạch", N = lst, Q = 4 });
                    Log($"Xếp hạng {Js.Grp(rank)}/{Js.Grp(nPeople)} điểm cá nhân: thưởng {Js.Grp(lst)} linh thạch.", "good");
                }
                else Log($"Xếp hạng {Js.Grp(rank)}/{Js.Grp(nPeople)} điểm cá nhân, chưa vào top 10 nên không có linh thạch.", "info");
            }
            // Túi Quà Võ Lâm ở lượt đủ thưởng, theo lượt đếm lúc vào trận (TuiQua.CT_N, chủ dự án chốt 30/12/2026; ba lượt bằng nhau từ 01/01/2027)
            if (full && TuiQua.CT_N.Length > 0)
            {
                int ti = Math.Max(1, Math.Min(nth, TuiQua.CT_N.Length));
                TqGive(TuiQua.CT_N[ti - 1], $"Chiến trường trận thứ {Js.Grp(Math.Max(1, nth))} hôm nay");
            }

            BfClear(); Enter(b.BackMap, b.BackAt); if (Dead) { Player.State = "idle"; Player.Hp = Player.St.HpMax; }
            if (xp > 0) GainXp(xp);
            // Bước nhiệm vụ "thắng một trận chiến trường" (Game.Quest.cs, vòng A0 của nhiem-vu-jx2.md)
            if (win) QuestBattleWon(ChienTruong.MAP);
            Rev++;
        }

        /// <summary>Rời trận trước khi hết giờ (lệnh "ra", đổi map): trận tính thua, không thưởng</summary>
        public void LeaveBattle()
        {
            if (Bf == null) return; var b = Bf;
            if (b.Qhc != null) { LeaveQhc(); return; }
            Log("Rời chiến trường giữa trận: tính thua, không có thưởng.", "bad");
            BfClear(); Enter(b.BackMap, b.BackAt); if (Dead) { Player.State = "idle"; Player.Hp = Player.St.HpMax; }
        }

        /// <summary>Dọn trận: bỏ bot hai phe; gọi trước khi đổi map</summary>
        void BfClear()
        {
            // Lôi đài nhiều người: đội của người chơi (Đội chiến) và đội tạm rời (Quần hùng chiến) về lại sau trận
            var keep = QhcParty();
            BfBrainClear(); BfNpcClear();
            foreach (var a in Allies) ally.Remove(a.Id); Allies.Clear();
            foreach (var a in bfFoes) { ally.Remove(a.Id); Mobs.Remove(a); }
            bfFoes.Clear(); Bf = null; bft = null; C.Mats.Delete(ChienTruong.K_IN); Rev++;
            if (keep != null) QhcRestore(keep);
        }

        /// <summary>Kẻ địch gần nhất trong tầm thấy, có đường nhìn, không đứng trong vùng hòa bình của nó. mine: người tìm là phe ta</summary>
        Actor BfTarget(Actor a, bool mine)
        {
            Actor best = null; double bd = ChienTruong.SEE;
            void look(Actor o)
            {
                if (o.Hp <= 0 || BfSafe(o)) return; double d = Dist(a.X, a.Y, o.X, o.Y);
                if (d < bd && ClearLine(a.X, a.Y, o.X, o.Y, 0.05)) { bd = d; best = o; }
            }
            if (mine) { foreach (var o in bfFoes) look(o); }
            else { if (!Dead) look(Player); foreach (var o in Allies) look(o); }
            return best;
        }

        /// <summary>Không thấy địch: tiến qua thôn giữa về phía hậu doanh địch, dừng ở rìa vùng hòa bình của nó. Lúc chuẩn bị thì đứng yên</summary>
        void BfAdvance(Actor a, bool mine, double dt)
        {
            if (Bf.Phase != "fight") { if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); } return; }
            // Lôi đài nhiều người: đồng đội không thấy địch thì theo người chơi
            if (Bf.Qhc != null) { if (a.Kind == "ally" && !Dead) Chase(a, Player.X, Player.Y, 2, dt); else if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); } return; }
            if (Bf.Tmt != null) { var g = TmtGoal(a, mine, ally.TryGetValue(a.Id, out var st0) ? st0.Slot : -1); Chase(a, g.X, g.Y, 0.6, dt); return; }
            var mid = ChienTruong.MID; var foe = ChienTruong.CampOf(mine ? Bf.Foe : Bf.Side);
            var own = ChienTruong.CampOf(mine ? Bf.Side : Bf.Foe);
            // Chưa qua thôn giữa (gần hậu doanh mình hơn) thì đi tới thôn, qua rồi thì đi thẳng tới hậu doanh địch
            bool past = Dist(a.X, a.Y, own.X, own.Y) > Dist(mid.X, mid.Y, own.X, own.Y);
            var to = past ? foe : mid;
            Chase(a, to.X, to.Y, past ? ChienTruong.PEACE_R + 1 : 3, dt);
        }

        /// <summary>Bot về hậu doanh: máu dưới RETREAT_AT thì rút, đầy tới BACK_AT thì ra trận lại. Trả true khi đang rút</summary>
        bool BfRetreat(Actor a, AllyState s, double dt)
        {
            // Thiên Môn Trận: hậu doanh tách riêng, gục không mất điểm, nên không rút về (dậy ở hậu doanh rồi ra tiền tuyến đầy máu) [Đ]
            if (Bf.Tmt != null || Bf.Qhc != null) { s.Back = false; return false; }
            if (!s.Back && a.Hp < a.St.HpMax * ChienTruong.RETREAT_AT && a.State != "cast") s.Back = true;
            if (!s.Back) return false;
            if (BfSafe(a))
            {
                a.Hp = Math.Min(a.St.HpMax, a.Hp + a.St.HpMax * ChienTruong.CAMP_REGEN * dt); a.Mp = Math.Min(a.St.MpMax, a.Mp + a.St.MpMax * ChienTruong.CAMP_REGEN * dt);
                if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); }
                if (a.Hp >= a.St.HpMax * ChienTruong.BACK_AT) s.Back = false;
                return true;
            }
            var cp = BfCamp(BfSideOf(a)); Chase(a, cp.X, cp.Y, ChienTruong.PEACE_R * 0.5, dt); return true;
        }

        /// <summary>Số người phe ta (người chơi, đồng đội) đứng trong bán kính r quanh (x, y): bot địch dùng để chấm chiêu diện rộng</summary>
        int BfMineNear(double x, double y, double r)
        {
            int n = 0; var p = Player;
            if (!Dead && Dist(p.X, p.Y, x, y) < r + p.R) n++;
            foreach (var o in Allies) if (o.Hp > 0 && Dist(o.X, o.Y, x, y) < r + o.R) n++;
            return n;
        }

        /// <summary>Bot địch chọn chiêu: tự hồi máu khi dưới nửa máu, buff khi chưa có, còn lại chiêu đánh điểm cao nhất (hệ số × số người trúng)</summary>
        SkillDef BfFoePick(Actor a, AllyState s, Actor t, double dist)
        {
            SkillDef best = null, basic = null; double bestScore = 0;
            foreach (var sk in s.Kit)
            {
                if (!Tr(sk.Cd)) { if (basic == null || sk.Range > basic.Range) basic = sk; continue; }
                if (s.Cds[sk.Id] > 0 || a.Mp < sk.Mp) continue;
                if (sk.Kind == "heal") { if (a.Hp < a.St.HpMax * 0.5) return sk; continue; }
                if (sk.Kind == "buff") { if (sk.Buff != null && !a.Buffs.Exists(b => b.Id == sk.Id)) return sk; continue; }
                // Chiêu lướt có sát thương (Bôn Lang Thương, Đảo Hải Thương…) dùng được như bot đánh quái (Game.BotDash.cs)
                if (!BotDashOk(a, sk, t, dist)) continue;
                bool nova = sk.Kind == "nova";
                double reach = nova ? sk.Radius : sk.Range + t.R;
                int hits = nova ? BfMineNear(a.X, a.Y, sk.Radius) : sk.Kind == "blast" || (sk.Kind == "strike" && !sk.Single) || sk.Pierce == true ? BfMineNear(t.X, t.Y, Math.Max(1.2, sk.Radius)) : 1;
                if (nova && hits == 0) continue;
                double co = sk.Coef; if (sk.Beats != null) { double k = 0; foreach (var b in sk.Beats) k += b.K; co *= k; } if (Tr(sk.Ticks)) co *= sk.Ticks.Value;
                double score = Math.Max(0.05, co) * Math.Min(5, Math.Max(1, hits)) * (dist <= reach ? 1.6 : 1) * (sk.Debuff != null && !t.Buffs.Exists(b => b.Id == sk.Id) ? 1.4 : 1) + sk.Cd * 0.01;
                if (score > bestScore) { bestScore = score; best = sk; }
            }
            return best ?? basic;
        }

        /// <summary>Bộ não bot phe địch: như đồng đội nhưng nhắm người chơi và đồng đội, phát chiêu bằng FoeResolve</summary>
        void TickBfFoes(double dt)
        {
            foreach (var a in bfFoes.ToArray())
            {
                var s = ally[a.Id]; var ps = BfPs(a);
                // Bot có bộ não chung (Game.ChienTruong.Brain.cs): hồi chiêu, nghĩ, bình, khinh công do PkAlways lo như đấu thủ lôi đài
                if (ps == null) { CdTick(s.Cds, CastHold(a), dt); s.Think -= dt; s.PotCd -= dt; s.MpPotCd -= dt; }
                if (a.Hp <= 0) { if (ps != null) BfDeadTick(a, s, dt); s.Down -= dt; if (s.Down <= 0) BfRevive(a); continue; }
                TickBuffs(a, dt); if (a.Hp <= 0) continue;
                if (ps != null) { BfUpkeep(a, ps, dt); if (a.Hp <= 0) continue; }
                if (HasStun(a)) { if (a.State == "cast") { a.State = "idle"; s.Pend = null; if (ps != null) ps.Pend = null; qhcCast.Remove(a.Id); } continue; }
                // Lôi đài nhiều người: người chơi ảo nhắm nhau thì đánh tay đôi, nhắm người chơi, đồng đội thì xuống bộ não như phe địch chiến trường
                if (Bf.Qhc != null && QhcAct(a, s, ps, dt)) continue;
                if (ps != null) { BfAct(a, s, ps, false, dt); continue; }
                a.Mp = Math.Min(a.St.MpMax, a.Mp + a.St.MpRegen * dt);
                // Thuốc JX2 theo cấp, bộ PK của chiến trường (Game.Pots.cs BotSip)
                if (a.Hp < a.St.HpMax * Bots.POT_AT && s.PotCd <= 0) s.PotCd = BotSip(a, "hp", true, s.C?.Branch);
                if (a.Mp < a.St.MpMax * Bots.MP_POT_AT && s.MpPotCd <= 0) s.MpPotCd = BotSip(a, "mp", true, s.C?.Branch);
                if (a.State == "cast")
                {
                    if (s.Pend != null && a.StateT >= a.CastDur * (s.Pend.Impact ?? 0.45))
                    {
                        var q = s.Pend; s.Pend = null; var tg = Actor(s.PendT);
                        if (tg != null && tg.Hp > 0) FoeResolve(a, q, tg.X, tg.Y, true, tg); else FoeResolve(a, q, s.PendX, s.PendY, true);
                    }
                    if (a.StateT < a.CastDur) continue; a.State = "idle"; a.StateT = 0; s.Think = Bots.THINK;
                }
                if (Bf.Phase != "fight") { BfAdvance(a, false, dt); continue; }
                if (BfRetreat(a, s, dt)) continue;
                var t = BfTarget(a, false);
                if (t == null) { BfAdvance(a, false, dt); continue; }
                if (s.Think > 0) continue;
                double dist = Dist(a.X, a.Y, t.X, t.Y);
                var sk = BfFoePick(a, s, t, dist); if (sk == null) continue;
                bool nova = sk.Kind == "nova"; bool self = Skills.SelfCast(sk) && !nova;
                double reach = self ? 1e9 : nova ? sk.Radius * 0.8 : sk.Range + t.R * 0.6;
                if (!self && (dist > reach || !ClearLine(a.X, a.Y, t.X, t.Y, 0.05))) { Chase(a, t.X, t.Y, Math.Max(1, (nova ? sk.Radius * 0.8 : sk.Range) * 0.85), dt); continue; }
                a.Path = new List<Pt>(); a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X);
                if (Tr(sk.Cd)) s.Cds[sk.Id] = sk.Cd * (1 - a.St.Cdr);
                a.Mp = Math.Max(0, a.Mp - sk.Mp);
                a.State = "cast"; a.StateT = 0; a.CastDur = CastDur(a, sk); a.CastId = sk.Id;
                BotDashBegin(a, sk, t);
                s.Pend = sk; s.PendT = t.Id; s.PendX = t.X; s.PendY = t.Y; s.CastN++; s.CastId = sk.Id;
            }
        }
    }
}
