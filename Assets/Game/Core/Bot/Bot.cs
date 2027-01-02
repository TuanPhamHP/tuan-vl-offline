// Port của src/bot/bot.ts. Giữ thứ tự hàm và cấu trúc như bản gốc.
/**
 * Auto: đọc trạng thái Game và gọi đúng các lệnh mà người chơi có.
 * Mỗi 0,1 giây chạy think(): đi từ việc gấp nhất xuống việc ít gấp nhất, việc nào cần làm thì làm rồi thoát.
 * Bật auto là tự làm mọi nhiệm vụ: nhận, làm từng bước, trả; hết việc làm được thì truy nã quái, rồi luyện công.
 */
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Bot
{
    /// <summary>Đích ngoài bãi: map, loại quái cần đánh, hoặc điểm cần tới (vật nhiệm vụ)</summary>
    public class Goal
    {
        public string Map;
        public string Mob;
        public bool Boss;
        public Pt Pt;
        public string Label;
        /// <summary>Nhiệm vụ sinh ra đích này (null là truy nã quái, truy nã sát thủ, luyện công)</summary>
        public string Quest;
        /// <summary>NPC đứng ngoài thành cần gặp ở map này (Pt là chỗ NPC đứng); đứng sát thì làm Act (Bot.NgoaiThanh.cs)</summary>
        public string Npc;
        public Action Act;
    }

    public class Session
    {
        public double T, Xp, Money, Kills, Deaths, Items;
        public double[] Best;
    }

    public class PerHourR { public double Xp, Money, Kills; }

    public partial class Bot
    {
        sealed class BanT { public double Pow, At; }
        /// <summary>
        /// Map luyện công bỏ tạm (id → hết hạn theo c.Clock): đã thận trọng tối đa (Caution từ 6) mà vẫn chết FARM_DEATHS lần trong FARM_WIN giây
        /// ở cùng map thì FarmMap bỏ map đó FARM_BAN giây. Hết tiền mua thuốc rồi chết ngay khi thần hành tới (bãi cung thủ sát điểm vào) thì
        /// trước đây cứ quay lại đúng map đó (sim 26/12/2026: Võ Đang chết 161 lần ở Thanh Khê động)
        /// </summary>
        readonly Dictionary<string, double> farmBan = new Dictionary<string, double>();
        readonly List<(string Map, double At)> farmDeaths = new List<(string, double)>();
        const int FARM_DEATHS = 2; const double FARM_WIN = 1800, FARM_BAN = 7200;
        /// <summary>
        /// Chưa thận trọng tối đa mà đã chết chừng này lần trong FARM_WIN giây ở cùng một map (như ANCHOR_DEATHS của truy nã) thì cũng tránh map
        /// đó FARM_BAN giây. Map bị tránh không làm bãi luyện công, bãi nhiệm vụ, bãi truy nã, bãi sư môn, cũng không đi gặp NPC đứng ở đó; hồi
        /// sinh ở thành thì mua thuốc rồi sang bãi khác (sim 28/12/2026: auto làm thêm các chuỗi JX2 thì Thiếu Lâm chết 29 lần ở bãi Hủ thi
        /// của việc nhiệm vụ, Thúy Yên chết khắp Thiếu Lâm mật thất vì bãi nhiệm vụ không xét luật tránh map của bãi luyện công)
        /// </summary>
        const int MAP_DEATHS = 3;
        /// <summary>
        /// Trần của độ thận trọng (Caution: auto đánh bãi thấp hơn cấp mình chừng ấy cấp, mỗi lần lên cấp bớt 1). Trước là 6: nhân vật đã vượt
        /// sức đồ (lên cấp nhanh nhờ chuỗi nhiệm vụ, hết tiền thuốc) vẫn đánh bãi thấp hơn 5 cấp và chết khắp nơi (sim 28/12/2026: Côn Lôn chết
        /// 216 lần quanh cấp 40 trên origin/main, 123 lần quanh cấp 53 khi auto làm thêm chuỗi). Giờ chết liên tiếp thì lùi tiếp xuống bãi dễ hơn
        /// tới khi sống được rồi mới nhích dần lên; ngưỡng "thận trọng tối đa" của luật tránh map vẫn là 6
        /// </summary>
        const double CAUTION_MAX = 16;
        /// <summary>Map đang bị tránh vì chết liên tiếp ở đó (farmBan)</summary>
        bool MapBanned(string id) => id != null && farmBan.TryGetValue(id, out var t) && t > G.C.Clock;
        /// <summary>Dòng nhật ký báo tránh map, ghi ở đầu nhịp nghĩ kế tiếp</summary>
        string banSay;
        /// <summary>
        /// Việc cần gặp NPC: Map là map NPC đứng (thành, hay map ngoài thành với NPC của chuỗi JX2), Quest là nhiệm vụ của việc này; Kind của
        /// TownQuest: 0 trả, 1 gặp người, 2 nhận, 3 báo danh chiến trường (-1 là việc khác: sư môn, hằng ngày)
        /// </summary>
        sealed class TownTask { public string Npc; public string Label; public Action Act; public string Map; public string Quest; public int Kind = -1; }
        sealed class PotPlanR { public int Th, Tm; public double PrH, PrM, HaveH, HaveM; }

        static double TotalXp(Game g) { double s = g.C.Xp; for (double l = 1; l < g.C.Lvl; l++) s += World.XpNeed(l, g.C.Rebirth); return s; }
        const double RANGED = 4;
        static double Dist(double ax, double ay, double bx, double by) => JsMath.Hypot(ax - bx, ay - by);
        static T At<T>(List<T> a, int i) where T : class => i >= 0 && i < a.Count ? a[i] : null;

        public bool On = false; public string Status = "Đang tắt"; public double Paused = 0; public double Caution = 0;
        public Session Sess;
        double acc = 0; List<double> deathsAt = new List<double>(); double deadT = 0;
        /* Chỉ đánh và nhặt (Cfg.AutoQuest tắt, mặc định trong game): auto giữ quanh chỗ bật (anchor), không làm nhiệm vụ, không về thành,
           không đổi map. Chết thì hồi sinh rồi quay lại chỗ cũ (backTo); người chơi tự điều khiển thì lấy chỗ mới làm mốc (reanchor). */
        Pt anchor; string anchorMap, backTo; bool reanchor, idleSaid; Goal stay;
        /// <summary>Giây đã chờ trong phó bản trước khi auto tự chọn (lời đáp ải 2, sang ải kế)</summary>
        double dunWait;
        /// <summary>Auto chỉ đánh, nhặt quanh chỗ bật; trong phó bản (Tàng Kiếm) cũng vậy, không bỏ ải đi làm nhiệm vụ</summary>
        bool Simple => (!Cfg.AutoQuest && !Errand) || G.Dungeon != null;
        /// <summary>
        /// Tự làm truy nã quái (nút Bắt đầu ở hàng truy nã quái của tab Truy nã trên bảng theo dõi, chủ dự án 25/12/2026): về thành gặp Bộ đầu
        /// nhận và trả lệnh, đi tới bãi quái của lệnh, chỉ đánh quái đó (không giới hạn số lần mỗi ngày); người chơi tự di chuyển, hay chết liên
        /// tiếp thì dừng hẳn auto. Không lưu: tải lại game là tắt. Không mặc, bán, phân giải đồ, không làm nhiệm vụ khác, không tự nhận truy nã
        /// sát thủ (chủ dự án 28/12/2026; sát thủ là nút riêng KillerRun, Bot.MatThat.cs)
        /// </summary>
        public bool Hunt { get; private set; }
        double stuckT = 0; Pt lastPos = new Pt(0, 0); Dictionary<double, double> visited = new Dictionary<double, double>(); double kiteT = 0; bool resting = false;
        HashSet<double> skipDrop = new HashSet<double>(); double lootT = 0; double lootId = 0; double xp0 = 0; int roamCamp = -1; Dictionary<string, BanT> bossBan = new Dictionary<string, BanT>(); string townWhy = "";
        bool sectHint = false; double equipRev = -1; InsertionMap<double, double> mobBan = new InsertionMap<double, double>(); double chaseId = 0; double chaseT = 0; double hitHp = 0; double hitT = 0;

        public Game G;
        public Bot(Game g) { G = g; Sess = Fresh(); }
        public BotCfg Cfg => G.C.Bot;
        Session Fresh() => new Session { T = 0, Xp = 0, Money = 0, Kills = 0, Deaths = 0, Items = 0, Best = new double[] { 0, 0, 0, 0, 0 } };

        public void Attach(Game g) { G = g; if (g.C.BotOn) Start(); }
        public void Start()
        {
            On = true; G.C.BotOn = true; Paused = 0; Sess = Fresh(); xp0 = TotalXp(G); resting = false; stuckT = 0; sectOff = false; sectDrop = 0; dtOff = false;
            anchor = null; anchorMap = null; backTo = null; reanchor = true; idleSaid = false;
            Set("Bắt đầu"); G.Log("Bật auto.", "bot");
        }
        public void Stop() { On = false; Hunt = false; SectRun = false; KillerRun = false; PlantRun = false; G.C.BotOn = false; G.PickQ = 0; G.Stop(); Set("Đang tắt"); G.Log("Tắt auto.", "bot"); }
        /// <summary>Người chơi vừa điều khiển tay: nhường quyền vài giây rồi làm tiếp</summary>
        public void Yield(double sec = 4) { if (On) { Paused = sec; Set("Nhường tay lái"); reanchor = true; backTo = null; } }
        /// <summary>
        /// Người chơi tự di chuyển (phím, joystick, bấm đất, nút Tới nơi): đang tự làm truy nã quái, việc sư môn (Bot.SuMon.cs) hay tự trồng cây
        /// (Bot.TrongCay.cs) thì dừng hẳn, không thì nhường như Yield. Đang đi một lượt truy nã sát thủ thì thôi lượt đó; bấm lúc auto đang tắt
        /// thì tắt luôn auto
        /// </summary>
        public void Moved(double sec = 4)
        {
            if (KillerRun) { KillerRun = false; G.Log("Tự di chuyển nên thôi truy nã sát thủ.", "bot"); if (stWasOff) { Stop(); return; } }
            if (Hunt) StopHunt("Tự di chuyển nên dừng truy nã quái."); else if (SectRun) StopSect(SECT_MOVED); else if (PlantRun) StopPlant(PLANT_MOVED); else Yield(sec);
        }
        /// <summary>Bắt đầu tự làm truy nã quái (bật auto nếu đang tắt); trả lý do không bắt đầu được, null là đã bắt đầu</summary>
        public string StartHunt()
        {
            var g = G; if (g.Testing != null) return "Đang thử võ công.";
            if (g.C.Lvl < BOUNTY_LVL) return $"Truy nã quái mở từ cấp {Js.Grp(BOUNTY_LVL)}.";
            if (!g.C.Bounty.On && g.BountyWhy() != null) return g.BountyWhy();
            if (!On) Start();
            // Không chạy cùng tự làm việc sư môn, tự trồng cây: bật truy nã quái thì tắt hai cái đó. Đang đi lượt sát thủ thì xong lượt làm tiếp truy nã quái
            SectRun = false; PlantRun = false; Hunt = true; stWasOff = false; Paused = 0; deathsAt = new List<double>(); Set("Truy nã quái"); g.Log("Bắt đầu tự làm truy nã quái.", "bot"); return null;
        }
        /// <summary>Dừng tự làm truy nã quái và tắt auto; why là dòng nhật ký nói lý do</summary>
        public void StopHunt(string why = null) { if (!Hunt) return; if (why != null) G.Log(why, "bot"); Stop(); }
        /// <summary>Cấp nhận truy nã quái của auto (như dấu chấm than trên đầu Bộ đầu)</summary>
        const double BOUNTY_LVL = 5;
        public void ResetSession() { Sess = Fresh(); xp0 = TotalXp(G); }
        public PerHourR PerHour() { double h = Math.Max(Sess.T, 1) / 3600; return new PerHourR { Xp = Sess.Xp / h, Money = Sess.Money / h, Kills = Sess.Kills / h }; }

        public void OnEvent(GameEvent e)
        {
            if (!On) return; var s = Sess;
            if (e.T == "kill") s.Kills++;
            if (e is DeathEvent de)
            {
                // Chết ở boss thế giới, Lan Hoa, Hoàng Kim tính riêng (Bot.WorldBoss.cs, Bot.LanHoa.cs, Bot.HoangKim.cs), không đẩy auto sang bãi dễ hay tự tắt
                bool bossFight = WbFighting || LhFighting || HkFighting;
                // Chết ở chiến trường (Game.Bf) là đấu người, không phạt, tự dậy ở hậu doanh: không tính vào chết liên tiếp ở bãi
                s.Deaths++; if (WbFighting) WbDied(); else if (LhFighting) LhDied(); else if (HkFighting) HkDied(); else if (G.Bf == null) deathsAt.Add(G.C.Clock); var ban = new BanT { Pow = Chars.CharPower(G.C) * 1.1, At = G.C.Clock + 1500 };
                // Chết liên tiếp ở một map: đã thận trọng tối đa thì FARM_DEATHS lần, chưa thì MAP_DEATHS lần trong FARM_WIN giây là tránh map đó
                if (!bossFight && !Errand && !G.Town && G.Bf == null)
                {
                    string here = G.Map.Def.Id; double now = G.C.Clock; farmDeaths.Add((here, now)); farmDeaths.RemoveAll(x => x.At < now - FARM_WIN);
                    int nHere = 0; foreach (var x in farmDeaths) if (x.Map == here) nHere++;
                    if (nHere >= (Caution >= 6 ? FARM_DEATHS : MAP_DEATHS))
                    {
                        farmBan[here] = now + FARM_BAN; farmDeaths.RemoveAll(x => x.Map == here); qgAt = -1; npcGoalAt = -1;
                        // Ghi nhật ký ở nhịp nghĩ sau: OnEvent chạy trong lúc người gọi duyệt g.Events, Log thêm sự kiện vào đó
                        banSay = "Chết " + Js.Grp(nHere) + " lần ở " + G.Map.Def.Name + " trong nửa giờ, auto tránh nơi này " + Js.Grp(FARM_BAN / 3600) + " giờ.";
                    }
                }
                if (G.Map.Def.Boss != null && de.By == World.MOBS[G.Map.Def.Boss.Mob]?.Name) bossBan[G.Map.Def.Boss.Mob] = ban;
                if (G.Qobjs.Exists(o => o.Kind == "elite" && o.Name == de.By)) bossBan[de.By] = ban;
            }
            if (e is LootEvent le)
            {
                if (le.Kind == "item") { s.Items++; s.Best[(int)le.Q]++; }
                if (le.Kind == "money") s.Money += le.N ?? 0;
            }
            if (e.T == "level") Caution = Math.Max(0, Caution - 1);
            if (e.T == "rebirth") xp0 = TotalXp(G) - Sess.Xp;
            if (e.T == "map") { visited.Clear(); roamCamp = -1; skipDrop.Clear(); mobBan.Clear(); }
        }
        void Set(string s) { Status = s; }

        public void Tick(double dt)
        {
            if (!On) return; var g = G;
            Sess.T += dt; g.C.Stat.BotTime += dt; Sess.Xp = TotalXp(g) - xp0;
            if (Paused > 0) { Paused -= dt; return; }
            acc += dt; if (acc < 0.1) return; double d = acc; acc = 0; kiteT -= d; Think(d);
        }

        void Think(double dt)
        {
            var g = G; var c = g.C; var p = g.Player; var f = Cfg; g.PickQ = f.PickQ;
            if (banSay != null) { g.Log(banSay, "bot"); banSay = null; }
            // Nga Mi buff (Bot.NgaMi.cs): bấm nút Nga Mi Phật gia khi buff thiếu hay sắp hết, ở mọi nơi kể cả chiến trường (lôi đài tự chặn)
            NmThink(dt);
            // Chiến trường: auto ra trận như bot phe ta (Bot.ChienTruong.cs, chủ dự án chốt 27/12/2026; trước đó 24/12 auto nghỉ ở chiến trường)
            if (g.Bf != null) { BfThink(dt); return; }
            if (g.Dead) { OnDead(dt); return; }
            deadT = 0;
            if (g.PkJail > 0) { Set("Ngồi đại lao"); return; }
            Sip(f);
            if (g.Channel != null) { Set("Thần hành tới " + World.MAP[g.Channel.Map].Name); return; }
            if (Skills.NeedBranch(c.Sect, c.Branch)) g.ChooseBranch(PickBranch(c.Sect));
            Grow(); if (Ride()) return;
            if (SongHold(dt) || StayHold() || DanceHold(dt)) return;
            // Người chơi đang khóa mục tiêu (nút Khóa, phím Tab): đánh đúng mục tiêu đó trước mọi việc khác
            if (LockHold()) return;
            // Boss thế giới (Bot.WorldBoss.cs): đủ điều kiện thì tới đánh, mở hộp, xong thì quay lại
            if (WbHold(dt)) return;
            // Boss Lan Hoa (Bot.LanHoa.cs): cùng luật boss thế giới, sau boss thế giới
            if (LhHold(dt)) return;
            // Ngôi Sao May Mắn, Nữ Oa Bảo Hạp (Bot.NgoiSao.cs): dùng khi được, đứng trong thành chờ sao cháy hết
            if (NsHold()) return;
            // Boss Hoàng Kim (Bot.HoangKim.cs): cùng luật, đánh boss rồi mở Bảo rương quanh chỗ ra
            if (HkHold(dt)) return;
            // Một lượt truy nã sát thủ (nút riêng, Bot.MatThat.cs): làm trước truy nã quái, việc sư môn, auto thường; trong phó bản thì chờ ra
            if (KillerRun && g.Dungeon == null) { ThinkKiller(dt); return; }
            // Tự trồng và thu cây (nút Auto ở dòng Trồng cây, Bot.TrongCay.cs)
            if (PlantRun) { ThinkPlant(dt); return; }
            // Đưa thư cho Dã Tẩu ở chế độ chỉ đánh và nhặt (Bot.DuaThu.cs): rời chỗ đang đánh đi đưa thư, xong thì quay lại
            if (DtHold(dt)) return;
            if (Simple) { ThinkSimple(dt); return; }
            if (Hunt) { ThinkHunt(dt); return; }
            if (SectRun) { ThinkSect(dt); return; }
            WatchSide(dt); WatchSect(dt); WatchDaily(dt); WatchDt(dt);
            if (c.Sect == "tanthu" && c.Lvl >= Skills.SECT_JOIN_LVL && string.IsNullOrEmpty(f.AutoSect) && !sectHint) { sectHint = true; g.Log("Đủ cấp bái sư. Gặp Sứ giả Tịch Phong trong trấn để chọn môn phái, hoặc chọn phái tự nhập trong Chỉnh auto.", "bot"); }
            // Trong trận lôi đài (map lôi đài tính là thành) auto vẫn đánh như ở bãi
            if (g.Town && g.Duel == null) { DoTown(); return; }
            DoField(dt);
        }

        /// <summary>
        /// Người chơi đang khóa mục tiêu (Game.Locked, Game.Lock.cs): auto đánh đúng mục tiêu đó tới khi nó chết, ra xa quá Game.LOCK_FAR ô
        /// (Game tự bỏ khóa) hay người chơi bỏ khóa, rồi chọn mục tiêu như cũ (chủ dự án chốt 29/12/2026). Chỉ đọc state công khai và ra
        /// lệnh như người chơi; vẫn né vùng địch sắp nổ. true là nhịp này đánh mục tiêu khóa
        /// </summary>
        bool LockHold()
        {
            var t = G.Locked; if (t == null) return false;
            if (Cfg.Dodge && Dodge()) return true;
            Set("Đánh mục tiêu khóa: " + t.Name + " cấp " + Js.Grp(t.Lvl)); roamCamp = -1; Fight(t, Attackers()); return true;
        }

        double songIdle;
        /// <summary>
        /// Đang ngồi tấu cầm khúc (Game.Playing, Nga My Tục Gia): còn quái trong vòng khúc thì ngồi tấu tiếp, không ra lệnh nào (lệnh đi,
        /// đánh, tung chiêu đều dừng khúc); vắng quái SONG_IDLE giây thì dừng khúc rồi làm việc như thường. Vẫn né vùng địch sắp nổ và
        /// bỏ khúc ngay khi boss chưa đủ sức đánh lại gần, để phần dưới chạy tránh. true là nhịp này chỉ ngồi tấu
        /// </summary>
        bool SongHold(double dt)
        {
            var g = G; var id = g.Playing; if (id == null) { songIdle = 0; return false; }
            var p = g.Player; var sd = Skills.SKILL[id]; Goal go = null; bool near = false;
            if (Cfg.Dodge && Dodge()) { songIdle = 0; return true; }
            foreach (var m in g.Mobs)
            {
                if (m.Hp <= 0 || m.Returning == true || g.IsProp(m) || Dist(m.X, m.Y, p.X, p.Y) >= sd.Radius + m.R) continue;
                if (m.Def.Boss == true && !Allowed(m, go ??= Simple ? Stay() : GoalOf())) { songIdle = 0; return !CutSong(sd); }
                near = true;
            }
            if (near) songIdle = 0; else songIdle += dt;
            if (songIdle < BotConfig.SONG_IDLE) { Set("Tấu " + sd.Name); return true; }
            songIdle = 0; return !CutSong(sd);
        }
        /// <summary>
        /// Vùng bám người của chiêu dừng khi di chuyển còn chạy (Game.MoveHold: Tẩy Tủy Kinh, Đả Cẩu Côn Trận): còn quái trong vùng thì đứng yên
        /// cho vùng đánh, không ra lệnh đi hay đánh (bước đi là vùng tan); vẫn né vùng địch sắp nổ. true là nhịp này chỉ đứng
        /// </summary>
        bool StayHold()
        {
            var g = G; var z = g.MoveHold; if (z == null) return false;
            if (Cfg.Dodge && Dodge()) return true;
            var p = g.Player;
            foreach (var m in g.Mobs)
                if (m.Hp > 0 && m.Returning != true && !g.IsProp(m) && Dist(m.X, m.Y, p.X, p.Y) < z.R + m.R) { Set("Đứng vận " + z.Skill.Name); return true; }
            return false;
        }
        /// <summary>
        /// Đang múa (Game.Dancing): người múa không đánh thường, không ra chiêu khác tới hết điệu (Game.CanCast), nên auto chỉ đi theo kẻ địch
        /// cho vùng múa đánh: còn quái trong vùng thì đứng, không thì bước tới quái gần nhất trong 8 ô; vẫn né vùng địch sắp nổ. Không có quái
        /// gần thì để phần dưới làm việc như thường (đi bãi). true là nhịp này chỉ múa
        /// </summary>
        double danceRepath;
        bool DanceHold(double dt)
        {
            var g = G; var id = g.Dancing; if (id == null) return false;
            if (Cfg.Dodge && Dodge()) return true;
            var p = g.Player; double r = Skills.At(Skills.SKILL[id], g.SkillLv(id)).Radius; Actor near = null; double bd = 8;
            foreach (var m in g.Mobs)
            {
                if (m.Hp <= 0 || m.Returning == true || g.IsProp(m)) continue; double d = Dist(m.X, m.Y, p.X, p.Y);
                if (d < r + m.R) { Set("Múa " + Skills.SKILL[id].Name); return true; }
                if (d < bd) { bd = d; near = m; }
            }
            if (near == null) return false;
            // tìm đường lại mỗi 0,7 giây như quái đuổi, không tìm mỗi nhịp
            danceRepath -= dt; if (p.Path.Count == 0 || danceRepath <= 0) { g.MoveTo(near.X, near.Y); danceRepath = 0.7; }
            Set("Múa " + Skills.SKILL[id].Name); return true;
        }
        /// <summary>
        /// Dừng khúc sớm theo luật JX2: chỉ Đoạn Thủy Tâm Pháp dừng được (lệnh Use của Game). true là đã tung Đoạn Thủy; chưa học hay chưa
        /// tung được thì ngồi tấu tới hết khúc
        /// </summary>
        bool CutSong(SkillDef sd)
        {
            var g = G;
            if (g.SkillLv(Skills.SONG_CUT) > 0 && g.CanCast(Skills.SONG_CUT) == "ok") { g.Use(Skills.SONG_CUT); return true; }
            Set("Tấu " + sd.Name + " (chờ hết khúc)"); return false;
        }

        /// <summary>
        /// Auto chỉ đánh và nhặt: trong thành thì đứng yên (vừa chết về thành thì quay lại bãi cũ); ngoài bãi thì giữ quanh chỗ bật auto.
        /// </summary>
        void ThinkSimple(double dt)
        {
            var g = G; var p = g.Player; string here = g.Map.Def.Id;
            // Đứng cạnh Tiếp dẫn sư môn (đất môn phái) hay Nam nhân thần bí (Trúc Ty động 2): vào Mật thất sư môn, Sát Thủ Đường (Bot.MatThat.cs)
            if (g.Dungeon == null && (MtTownThink(dt) || StdTownThink(dt))) return;
            if (g.Town && g.Duel == null)
            {
                if (backTo != null && g.CanTravel(backTo)) { Set("Quay lại " + World.MAP[backTo].Name); g.Travel(backTo); return; }
                // Đứng cạnh Lạc Phi ở Thành Đô, đủ điều kiện thì vào Kiếm Đãng Yến Vân (Bot.YenVan.cs)
                if (YvTownThink(dt)) return;
                // Đứng cạnh Nhậm Doanh Doanh, Thần Du Chân Nhân (Tuyền Châu): vào Thông Thiên Đỉnh, Thái Hư (Bot.ThongThien.cs)
                if (TtdTownThink(dt)) return;
                Set("Auto chỉ đánh quái và nhặt đồ: ra bãi quái rồi bật auto");
                if (!idleSaid) { idleSaid = true; g.Log("Auto chỉ tự đánh quái và nhặt đồ. Nhiệm vụ, mua thuốc, bán đồ, sửa đồ làm bằng tay; ra bãi quái rồi bật auto.", "bot"); }
                return;
            }
            // Vừa quay lại bãi sau khi chết thì giữ mốc cũ; còn lại (mới bật, người chơi vừa tự đi, sang map khác) lấy chỗ đang đứng
            if (anchor == null || anchorMap != here || (reanchor && backTo != here)) { anchor = new Pt(p.X, p.Y); anchorMap = here; }
            reanchor = false; backTo = null; idleSaid = false;
            // Phó bản: ải 2 nghe lời Tổng quản đi tìm kiếm, qua ải thì sang ải kế (chờ vài giây cho người chơi kịp chọn tay); mốc đi theo
            // đích của ải (quái gần nhất, trùm khi đã ra) thay vì đứng ở chỗ bật
            if (g.Dungeon != null)
            {
                // Kiếm Đãng Yến Vân: mở ải, khu chết, chờ sang ải (Bot.YenVan.cs)
                if (g.InYenVan && YvThink(dt)) return;
                // Mật thất sư môn, Sát Thủ Đường: bắt đầu ải, mở rương, rời (Bot.MatThat.cs)
                if (g.InMatThat && MtThink(dt)) return;
                if (g.InStd && StdThink(dt)) return;
                if (g.InTtd && TtdThink(dt)) return;
                if (g.Dungeon.Ask != null || g.CanNextStage)
                {
                    if ((dunWait += dt) >= BotConfig.DUNGEON_WAIT) { dunWait = 0; if (g.Dungeon.Ask != null) g.DungeonChoose("search"); else g.NextStage(); }
                    return;
                }
                dunWait = 0;
                // Ải 5: đứng sát kiếm thì rút, sát kiếm đài đúng thì cắm
                if (g.TkAuto()) return;
                var dg = g.DungeonGoal(); if (dg != null) anchor = dg;
            }
            DoField(dt);
        }

        void OnDead(double dt)
        {
            var g = G; deadT += dt; Set("Trọng thương, chờ hồi sinh"); if (deadT < 2.5) return;
            deathsAt = deathsAt.FindAll(t => g.C.Clock - t < 420);
            // Phó bản: hồi sinh tại chỗ miễn phí, về thành là rời ải
            if (g.Dungeon != null) { g.Revive(true); deadT = 0; resting = false; return; }
            if (Simple)
            {
                // Bãi quá sức: chết liên tiếp thì về thành và tắt auto, không lao lại chỗ chết mãi
                if (deathsAt.Count >= BotConfig.ANCHOR_DEATHS) { deathsAt = new List<double>(); g.Revive(false); deadT = 0; g.Log("Chết " + Js.Grp(BotConfig.ANCHOR_DEATHS) + " lần liên tiếp ở bãi này, auto tự tắt.", "bot"); Stop(); return; }
                bool hereOk = Cfg.ReviveHere && g.C.Money >= g.ReviveCost();
                if (!hereOk && anchorMap != null) backTo = anchorMap;
                g.Revive(Cfg.ReviveHere); deadT = 0; resting = false; return;
            }
            if (Errand && deathsAt.Count >= BotConfig.ANCHOR_DEATHS)
            {
                deathsAt = new List<double>(); g.Revive(false); deadT = 0;
                if (KillerRun) StopKiller("Chết " + Js.Grp(BotConfig.ANCHOR_DEATHS) + " lần liên tiếp khi truy nã sát thủ, thôi lượt này.");
                else if (Hunt) StopHunt("Chết " + Js.Grp(BotConfig.ANCHOR_DEATHS) + " lần liên tiếp ở bãi truy nã quái, dừng truy nã quái.");
                else StopSect(SectDeathsMsg());
                return;
            }
            if (!Errand && deathsAt.Count >= 2 && Caution < CAUTION_MAX) { Caution += 2; deathsAt = new List<double>(); g.Log("Chết liên tiếp, auto chuyển sang bãi dễ hơn.", "bot"); }
            g.Revive(Cfg.ReviveHere); deadT = 0; resting = false;
        }

        /// <summary>Quãng đường còn lại (ô) từ đó auto của phái đi bộ khi đánh mới lên ngựa để đi cho nhanh</summary>
        const double RIDE_PATH = 14;
        /// <summary>
        /// Thú cưỡi (docs/thiet-ke/thu-cuoi.md mục 3): lên ngựa mất vài giây đứng yên (Game.MountTime), trong lúc đó auto đứng chờ (trả true).
        /// Phái có chiêu chỉ đánh khi cưỡi (Dương Gia) thì luôn giữ trên ngựa. Phái khác có ngựa thì lên ngựa khi đi đường dài mà không đánh;
        /// vào trận thì xuống ngựa trước nếu bộ chiêu có chiêu không thi triển được khi cưỡi (Horse 1) hay đang cưỡi ngự kiếm (không ra chiêu),
        /// còn lại đánh trên lưng ngựa. Chỉ gọi lệnh công khai của Game.
        /// </summary>
        bool Ride()
        {
            var g = G; if (g.Mounting) { Set("Lên ngựa"); return true; }
            if (!g.CanRide) return false;
            if (g.HorseSkills) { if (!g.Riding && g.MountUp()) { Set("Lên ngựa"); return true; } return false; }
            bool fight = g.Order != null || g.Queued != null || g.Player.State == "cast" || g.CombatT < 3;
            if (g.Riding) { if (fight && (g.FootSkills || g.RideNoSkill)) g.Dismount(); return false; }
            if (fight) return false;
            var path = g.Player.Path; double left = 0, x = g.Player.X, y = g.Player.Y;
            for (int i = 0; i < path.Count && left < RIDE_PATH; i++) { left += Dist(x, y, path[i].X, path[i].Y); x = path[i].X; y = path[i].Y; }
            if (left >= RIDE_PATH && g.MountUp()) { Set("Lên ngựa"); return true; }
            return false;
        }

        /// <summary>Nhánh auto chọn: nhánh đặt trong cấu hình nếu phái có nhánh đó, không thì nhánh đầu</summary>
        // Nhánh tạm đóng (Skills.CLOSED_BRANCHES) không chọn được: lùi về nhánh đầu còn mở
        string PickBranch(string sect) { var b = Cfg.AutoBranch; return Skills.Branch(sect, b) != null && !Skills.Closed(sect, b) ? b : Skills.OpenBranchesOf(sect).Find(_ => true)?.Id; }

        /* ---------- Phát triển nhân vật ---------- */
        void Grow()
        {
            var g = G; var c = g.C; var f = Cfg;
            if (f.Attr && c.AttrPts > 0)
            {
                // Cộng theo tiềm năng chính và phụ của nhánh (Skills.AttrSplit: tỉ lệ gợi ý, trần mềm ATTR_SOFT), phần lẻ vào tiềm năng chính
                foreach (var kv in Skills.AttrSplit(c.Attr, c.Sect, c.Branch, c.AttrPts, c.Rebirth, Chars.Goc1(c) ? 1 : 0)) g.AddAttr(kv.Key, kv.Value);
            }
            if (f.SkillUp && !string.IsNullOrEmpty(c.Branch)) SkillUpNew();
            else if (f.SkillUp && c.SkillPts > 0)
            {
                // Mở chiêu mới trước, sau đó tâm pháp, chiêu chính, rồi tới các chiêu còn lại
                var ss = Skills.SectSkills(c.Sect);
                var order = ss.FindAll(s => !(c.Skills[s.Id] != 0));
                order.AddRange(new[] { At(ss, 5), At(ss, 0), At(ss, 4), At(ss, 3), At(ss, 1), At(ss, 2) });
                order = order.FindAll(s => s != null);
                foreach (var s in order) if (g.CanLearn(s.Id)) { g.Learn(s.Id); break; }
            }
            // Auto trong game không đụng tới đồ: không mặc, không phân giải (chủ dự án chốt ở trang "Duyệt bộ đồ JX2" 22/12/2026); chỉ sim
            // (AutoQuest bật) còn tự thay đồ để đo nhịp lên cấp như người chơi có thay đồ
            if (f.AutoEquip && !Simple && !Errand && g.Rev != pearlRev) { pearlRev = g.Rev; if (g.PearlWhy() == null) PearlUp(); }
            // Vật phẩm danh vọng ba phe: dùng khi phe đã mở (Game.DvUseWhy)
            if (DvOn() && !Simple && !Errand && g.Rev != dvRev) { dvRev = g.Rev; foreach (var id in DanhVong.GOODS) for (int k = 0; k < 1000 && g.UseGoodsWhy(id) == null; k++) g.UseGoods(id); }
            // Mật tịch là đồ ở ô 11 của JX2 nên theo cùng luật thay đồ: chỉ sim tự mang cuốn tốt hơn (mat-tich-day-du.md mục 8)
            if (f.AutoEquip && !Simple && !Errand && g.Rev != bookRev) { bookRev = g.Rev; BookUp(); }
            if (c.Bag.Count == 0 || Simple || Errand) return;
            // Chỉ so đồ lại khi túi hoặc chỉ số đổi (g.rev tăng), không làm mỗi nhịp
            if (f.AutoEquip && g.Rev != equipRev)
            {
                equipRev = g.Rev;
                // So bằng lực chiến theo bộ não đồ (GearBrain.PowerOf: lực chiến cộng phần dòng tốc thi triển, xác suất xuất chiêu, kháng… theo nhánh)
                double now = Chars.CharPower(c), nowB = GearBrain.PowerOf(c, null, GearBrain.PVE); Item best = null; double bp = nowB + 1;
                foreach (var it in c.Bag)
                {
                    // So ở cùng mức cường hóa để không bỏ phí món tốt hơn mà chưa +; auto không mặc ngoại trang (thoi-trang.md mục 2)
                    if (ThoiTrang.Is(it) || !Chars.CanEquip(c, it)) continue;
                    double w = GearBrain.PowerWith(c, it, GearBrain.PVE); if (w > bp) { bp = w; best = it; }
                }
                if (best != null) { g.Equip(best); g.Log("Mặc " + Items.ItemName(best) + " (" + Items.Q_NAME[(int)best.Q] + "), lực chiến " + Js.Grp(now) + " lên " + Js.Grp(Chars.CharPower(c)) + ".", "bot"); return; }
            }
            if (f.BreakQ > f.SellQ) { var it = c.Bag.Find(i => i.Q <= f.BreakQ && i.Q > f.SellQ && Items.CanDismantle(i) && !TrangBiBo.IsSet(i)); if (it != null) { g.Dismantle(it); return; } }
            if (Chars.BagFree(c) <= 4 && f.BreakQ >= 0)
            {
                var l = c.Bag.FindAll(i => i.Q == 3 && Items.CanDismantle(i) && !TrangBiBo.IsSet(i)); Js.Sort(l, (a, b) => a.Lvl - b.Lvl); var it = At(l, 0); if (it != null) g.Dismantle(it);
            }
        }

        double pearlRev = -1, dvRev = -1, bookRev = -1;

        /// <summary>
        /// Mang cuốn mật tịch tốt nhất mang được (docs/thiet-ke/mat-tich-day-du.md mục 8): bậc cao nhất theo Jx2Books.GrpRank, cùng bậc thì
        /// cuốn đã thăng hoa Chân Võ, rồi cuốn nhiều thành hơn, rồi cấp cao hơn; cuốn khác hệ phái, chưa đủ cấp đeo (Game.BookWhy) và cuốn không dạy chiêu nào có trong
        /// game (phổ thông thấp đã bỏ) thì bỏ qua. Chỉ đổi khi hơn hẳn cuốn đang mang. Không đổi, ghép, mua sách; sách trấn phái ở ô phụ để
        /// người chơi tự mang
        /// </summary>
        void BookUp()
        {
            var g = G; var c = g.C; if (c.Books == null || c.Books.Count == 0 || !Jx2Books.Loaded || g.Meditating) return;
            Book best = null; var cur = g.BookWorn; if (cur != null && g.BookWhy(cur) != null) cur = null;
            int Cmp(Book a, Book b)
            {
                if (b == null) return 1; if (a == null) return -1;
                int ra = Jx2Books.GrpRank(Jx2Books.Book(a.N)?.Grp), rb = Jx2Books.GrpRank(Jx2Books.Book(b.N)?.Grp);
                if (ra != rb) return ra.CompareTo(rb);
                // Cùng bậc thì cuốn đã thăng hoa Chân Võ trước (auto không tự thăng hoa, chỉ giữ cuốn người chơi đã luyện)
                if ((a.Cv != null) != (b.Cv != null)) return a.Cv != null ? 1 : -1;
                if (a.Thanh != b.Thanh) return a.Thanh.CompareTo(b.Thanh);
                return a.Lvl.CompareTo(b.Lvl);
            }
            foreach (var b in c.Books)
            {
                var d = Jx2Books.Book(b.N); if (d == null || Jx2Books.GrpRank(d.Grp) < 0 || g.BookWhy(b) != null) continue;
                bool any = false; foreach (var n in d.Skills) if (Skills.SKILL["jx" + n] != null) { any = true; break; }
                if (!any) continue;
                if (Cmp(b, best) > 0) best = b;
            }
            if (best == null || best == cur || Cmp(best, cur) <= 0) return;
            g.BookEquip(best.Id);
        }
        /// <summary>
        /// Thương Hải Châu theo cùng luật thay đồ của sim (chỉ khi AutoEquip, mỗi lần một việc, qua lệnh công khai): giám định viên cấp cao
        /// trước, đeo châu cấp cao nhất hợp luật vào ô trống (chỉ đổi được trong kiểu Luyện Công), Tráp sắp đầy thì tách viên cấp thấp nhất
        /// </summary>
        void PearlUp()
        {
            var g = G; var c = g.C;
            for (int lv = 7; lv >= 1; lv--)
                foreach (var b in new[] { false, true })
                    if (g.IdentifyPearlWhy(lv, b) == null) { g.IdentifyPearl(lv, b); return; }
            if (g.PkMode == "luyen")
                for (int k = 1; k <= ThuongHai.SLOTS; k++)
                {
                    if (c.Pearls[k.ToString()] != null) continue;
                    Item best = null; int bl = 0;
                    foreach (var it in c.PearlBag) { var p = ThuongHai.Of(it); if (p != null && p.Lv > bl && g.EquipPearlWhy(it.Id, k) == null) { best = it; bl = p.Lv; } }
                    if (best != null) { g.EquipPearl(best.Id, k); g.Log("Đeo " + Items.ItemName(best) + " vào ô châu " + k + ".", "bot"); return; }
                }
            if (c.PearlBag.Count >= ThuongHai.BAG_MAX - 2)
            {
                Item low = null; int ll = 99;
                foreach (var it in c.PearlBag) { var p = ThuongHai.Of(it); if (p != null && p.Lv < ll) { low = it; ll = p.Lv; } }
                if (low != null) g.SplitPearl(low.Id);
            }
        }

        /* ---------- Chọn mục tiêu dài hạn ---------- */
        /// <summary>Cấp quái cao nhất auto dám đánh; không dưới 1, không thì chết liên tiếp ở cấp 1 (Caution 6) là đứng yên mãi vì không quái nào vừa sức</summary>
        double MaxLvl() => Math.Max(1, G.C.Lvl + Cfg.LvlOver - Caution);
        bool BossOk(string mob, double lvl)
        {
            var c = G.C; bossBan.TryGetValue(mob, out var b); if (c.Lvl < lvl - 1 + (c.Lvl < World.LEVEL_MAX ? Math.Min(2, Caution) : 0)) return false;
            return b == null || c.Clock > b.At || Chars.CharPower(c) >= b.Pow; // thua boss rồi thì đợi mạnh hơn 10% hoặc 25 phút sau mới thử lại
        }
        /// <summary>Số nhiệm vụ cốt truyện, thế giới auto giữ cùng lúc; nhiệm vụ thế giới thấp hơn nhân vật quá chừng này cấp thì bỏ qua</summary>
        const int SIDE_MAX = 3; const double SIDE_BELOW = 10;
        /// <summary>Giây một việc cốt truyện, thế giới không nhích (ngoài bãi), và giây đi mãi không tới một NPC (trong thành), thì bỏ qua trong phiên</summary>
        const double SIDE_PATIENCE = 1200, NPC_PATIENCE = 120;
        /// <summary>Nhiệm vụ bỏ qua trong phiên auto này (thiếu NPC, thiếu map, làm mãi không xong) và NPC không tới được</summary>
        readonly HashSet<string> questSkip = new HashSet<string>(), questOk = new HashSet<string>(), npcBan = new HashSet<string>();
        /// <summary>Id các nhiệm vụ auto đã bỏ qua trong phiên này (sim in ra để soi dữ liệu)</summary>
        public IEnumerable<string> Skipped => questSkip;
        void SkipQuest(string id, string why)
        {
            if (id == null || !questSkip.Add(id)) return; qgAt = -1; npcGoalAt = -1;
            G.Log("Auto bỏ qua nhiệm vụ \"" + (Quests.QUEST[id]?.Name ?? id) + "\" trong phiên này: " + why + ".", "bot");
        }
        /// <summary>Auto có làm nhiệm vụ này không: dòng cốt truyện, thế giới theo công tắc SideQuests; nhiệm vụ đã bỏ qua thì thôi</summary>
        bool Wanted(string id) { if (questSkip.Contains(id)) return false; var q = Quests.QUEST[id]; return q != null && World.QuestOpen(q) && (Cfg.SideQuests || !Quests.IsSide(q)) && (!DanhVong.Is(q) || DvOn()); }
        /// <summary>Công tắc việc danh vọng ba phe (BotCfg.DvJobs)</summary>
        bool DvOn() => Cfg.DvJobs;
        /// <summary>Việc danh vọng auto muốn nhận lúc này: nhận được, dữ liệu làm được, mọi bước đánh quái vừa sức (như việc thế giới)</summary>
        bool DvWanted(QuestDef q) => DvOn() && !questSkip.Contains(q.Id) && G.CanAccept(q.Id) && DataOk(q) && FitsNow(q);
        /// <summary>Nhiệm vụ đang làm mà auto theo: chính tuyến trước, rồi cốt truyện, thế giới</summary>
        List<string> Active()
        {
            var ks = G.C.Quests.Keys(); ks.RemoveAll(id => !Wanted(id));
            Js.Sort(ks, (a, b) => Quests.LineRank(Quests.QUEST[a].Line) - Quests.LineRank(Quests.QUEST[b].Line));
            return ks;
        }
        // QuestGoal chỉ đọc state, mà mỗi lần nghĩ được hỏi vài lần: nhớ kết quả trong cùng một nhịp nghĩ
        Goal qgCache; double qgAt = -1;
        /// <summary>Bước nhiệm vụ làm được ngoài bãi; bước chưa đủ sức (boss, bãi quá cấp) thì bỏ qua, để truy nã hoặc luyện công trước</summary>
        Goal QuestGoal()
        {
            if (qgAt == G.C.Clock) return qgCache;
            var r = QuestGoalNow(); qgCache = r; qgAt = G.C.Clock; return r;
        }
        Goal QuestGoalNow()
        {
            var g = G;
            foreach (var id in Active())
            {
                // Luyện tới cấp: không có đích riêng, luyện ở bãi hợp cấp như thường (GoalOf); nộp vật phẩm, chọn đường, báo danh chiến trường
                // làm ở thành (TownQuest)
                var s = g.Qstep(id); if (s == null || string.IsNullOrEmpty(s.Map) || s.Kind == "level" || s.Kind == "give" || s.Kind == "choose" || s.Kind == "battle") continue; var m = World.MAP[s.Map];
                // Vừa chết liên tiếp ở map của bước: để sau, không quay lại chỗ chết (không bỏ việc)
                if (MapBanned(s.Map)) continue;
                if (m == null) { SkipQuest(id, "không có map " + s.Map); continue; }
                string label = Quests.QUEST[id].Name + ": " + Quests.StepLabel(s);
                Func<string, bool> camps = mob => m.Camps.Exists(x => x.Mob == mob && x.Lvl <= MaxLvl() + 1);
                bool fight = s.Kind == "kill" || s.Kind == "collect" || s.Kind == "defend" || s.Kind == "elite";
                var md = !string.IsNullOrEmpty(s.Mob) ? World.MOBS[s.Mob] : null;
                if (fight && md == null) { SkipQuest(id, "không có quái " + s.Mob); continue; }
                if (s.Kind == "kill" || s.Kind == "collect")
                {
                    if (md.Boss == true)
                    {
                        if (m.Boss == null || m.Boss.Mob != s.Mob) { SkipQuest(id, md.Name + " không ở " + m.Name); continue; }
                        if (BossOk(s.Mob, m.Boss.Lvl)) return new Goal { Map = s.Map, Mob = s.Mob, Boss = true, Label = label, Quest = id }; continue;
                    }
                    if (!m.Camps.Exists(x => x.Mob == s.Mob)) { SkipQuest(id, md.Name + " không ở " + m.Name); continue; }
                    if (camps(s.Mob)) return new Goal { Map = s.Map, Mob = s.Mob, Label = label, Quest = id }; continue;
                }
                // Thủ lĩnh mà map không có bãi của khuôn (Thiên Âm Thánh Địa của việc danh vọng, Long Hổ động 1 của chuỗi Kiếm Môn quan): hiện ra
                // ở cửa map theo cấp nhân vật (Game.CallElite), không cần bãi của khuôn; chỉ cần cửa map không nằm trong tầm bãi quá sức
                bool ownCamp = m.Camps.Exists(x => x.Mob == s.Mob);
                if ((s.Kind == "defend" || s.Kind == "elite") && !(s.Kind == "elite" && !ownCamp) && !camps(s.Mob)) continue;
                if (s.Kind == "elite" && !ownCamp && !EntrySafe(s.Map)) continue;
                // Thủ lĩnh: thua rồi thì đợi mạnh hơn hoặc 25 phút sau mới thử lại, như boss
                if (s.Kind == "elite" && !BossOk(s.Obj, (m.Camps.Find(x => x.Mob == s.Mob)?.Lvl ?? 0) + 1)) continue;
                if (s.Near == "boss" && m.Boss != null && !BossOk(m.Boss.Mob, m.Boss.Lvl)) continue;
                var o = g.Map.Def.Id == s.Map ? g.Qobjs.Find(x => x.Quest == id) : null;
                // Vật, thủ lĩnh vừa bị người chơi ảo giành (giang-ho.md mục 14, G2): tới chỗ vật đứng chờ nó hiện lại, không bỏ việc
                var wait = o == null && g.Map.Def.Id == s.Map ? g.QuestGrabAt(id) : null;
                return new Goal { Map = s.Map, Pt = o != null ? new Pt(o.X, o.Y) : wait, Label = wait != null ? label + " (chờ hiện lại)" : label, Quest = id };
            }
            return null;
        }
        /// <summary>Bước nộp vật phẩm: thiếu món thì mua ở Ngự Các khóa (món nhiệm vụ giá 1 linh thạch khóa), không được thì Ngự Các thường; vẫn thiếu thì bỏ qua việc</summary>
        void BuyFor(string id)
        {
            var g = G; var s = g.Qstep(id); if (s?.Kind != "give") return;
            // Nộp tiền: thiếu tiền thì bỏ việc trong phiên; nộp món trong túi theo mẫu JX2 (Hiệp Thiếu Kiếm): auto không đi mua ở tiệm, chưa có thì bỏ việc [Đ]
            if (s.Item == Quests.GIVE_MONEY) { if (g.C.Money < s.Need) SkipQuest(id, "không đủ " + Economy.Money(s.Need)); return; }
            if (Quests.GiveTpl(s.Item)) { if (g.BagTpl(s.Item).Count < s.Need) SkipQuest(id, "chưa có " + Quests.GiveName(s.Item)); return; }
            double lack = s.Need - g.GoodsHave(s.Item, true) - g.GoodsHave(s.Item, false); if (lack <= 0) return;
            if (!g.BuyGoods(Shops.NGU_CAC_KHOA, s.Item, lack) && !g.BuyGoods(Shops.NGU_CAC, s.Item, lack)) SkipQuest(id, "không mua được " + (ItemLooks.Goods(s.Item)?.Name ?? s.Item));
        }
        /// <summary>
        /// Lựa chọn auto chọn ở bước chọn: lựa chọn gắn đúng phe đang theo (c.Side) nếu có; không thì lựa chọn đầu tiên chọn được (chưa có phe
        /// thì lựa chọn đầu gắn phe nào là theo phe đó luôn)
        /// </summary>
        string PickOpt(QuestStep s)
        {
            var g = G; if (s?.Opts == null) return null; string side = g.C.Side;
            if (!string.IsNullOrEmpty(side)) foreach (var o in s.Opts) if (o.Side == side) return o.Id;
            foreach (var o in s.Opts) if (string.IsNullOrEmpty(o.Side) || string.IsNullOrEmpty(side) || o.Side == side) return o.Id;
            return null;
        }
        /// <summary>Chọn ở bước chọn của việc id (đang đứng cạnh người hỏi); không lựa chọn nào chọn được thì bỏ việc trong phiên, để không đứng mãi</summary>
        void ChooseFor(string id)
        {
            var s = G.Qstep(id); string o = PickOpt(s);
            if (o == null || !G.Choose(id, o)) SkipQuest(id, "không chọn được ở " + Quests.NpcName(s?.Npc) + (o != null ? ": " + G.ChooseWhy(id, o) : ""));
        }
        /// <summary>
        /// Bãi luyện công hợp cấp: map ngoài có bãi đầu cao nhất mà chưa quá cấp auto dám đánh; bằng nhau thì map khai trước (map chương 1).
        /// Chưa đủ cấp map nào thì map ngoài có bãi đầu thấp nhất (khai trước thắng). Thành thị nằm đâu trong World.MAPS cũng được.
        /// </summary>
        MapDef FarmMap()
        {
            var g = G; MapDef best = null, first = null; double bl = double.NegativeInfinity, mx = MaxLvl();
            foreach (var x in World.MAPS)
            {
                if (x.Town == true || x.Camps == null || x.Camps.Count == 0 || !g.CanTravel(x.Id)) continue;
                if (farmBan.TryGetValue(x.Id, out var fb) && fb > g.C.Clock) continue;
                double l = x.Camps[0].Lvl; if (l <= mx && l > bl) { bl = l; best = x; }
                // chưa đủ cấp map nào: map có bãi đầu thấp nhất (thế giới cũ là map khai đầu tiên; thế giới JX2 không xếp theo cấp)
                if (first == null || l < first.Camps[0].Lvl) first = x;
            }
            return best ?? first;
        }
        Goal GoalOf()
        {
            if (KillerRun) return KillerGoal();
            if (Hunt) return HuntGoal();
            if (SectRun) return SectRunGoal();
            // NPC ngoài thành của việc gặp người đứng ngay map này: đi tới đó trước (việc gặp NPC đứng trước bước ngoài bãi như WhyTown)
            var ng = NpcGoalHere(); if (ng != null) return ng;
            var g = G; var c = g.C; var f = Cfg; var q = QuestGoal(); if (q != null) return q;
            var sg = SectGoal(); if (sg != null) return sg;
            // Việc hằng ngày của Võ Lâm Sứ Giả, Thương Hội (Bot.SuGia.cs)
            var dg = DailyGoal(); if (dg != null) return dg;
            var bm = c.Bounty.On && !string.IsNullOrEmpty(c.Bounty.Map) ? World.MAP[c.Bounty.Map] : null;
            if (bm != null && c.Bounty.N < c.Bounty.Need && World.MOBS[c.Bounty.Mob] != null && !MapBanned(bm.Id) && bm.Camps.Exists(x => x.Mob == c.Bounty.Mob && x.Lvl <= MaxLvl() + 1)) return new Goal { Map = c.Bounty.Map, Mob = c.Bounty.Mob, Label = "Truy nã quái " + World.MOBS[c.Bounty.Mob].Name };
            if (!string.IsNullOrEmpty(f.Map) && g.CanTravel(f.Map) && !World.IsTown(f.Map)) return new Goal { Map = f.Map, Label = "Luyện công ở " + World.MAP[f.Map].Name };
            var m = FarmMap();
            return new Goal { Map = m.Id, Label = "Luyện công ở " + m.Name };
        }
        /// <summary>
        /// Dữ liệu của một nhiệm vụ cốt truyện, thế giới có làm được không (người giao, người nhận trả và NPC cần gặp có thật và đi tới được,
        /// trong thành hay ngoài thành; map và quái có thật, quái có bãi trên map đó). Sai thì bỏ qua cả phiên và ghi nhật ký một lần.
        /// </summary>
        bool DataOk(QuestDef q)
        {
            if (questOk.Contains(q.Id)) return true;
            string bad = null; var gv = World.Npc(q.Giver);
            // NPC ngoài thành (chuỗi JX2): auto thần hành tới map rồi đi bộ tới (Bot.NgoaiThanh.cs), nên chỉ cần map mở và có đường từ điểm vào
            if (gv == null) bad = "không thấy người giao " + q.Giver; else if (!NpcReach(gv)) bad = "không tới được người giao " + gv.Name;
            if (bad == null && !string.IsNullOrEmpty(q.To)) { var to = World.Npc(q.To); if (to == null) bad = "không thấy người nhận trả " + q.To; else if (!NpcReach(to)) bad = "không tới được người nhận trả " + to.Name; }
            if (bad == null && q.Steps != null) foreach (var s in q.Steps)
            {
                var m = !string.IsNullOrEmpty(s.Map) ? World.MAP[s.Map] : null; var md = !string.IsNullOrEmpty(s.Mob) ? World.MOBS[s.Mob] : null;
                if (s.Kind == "talk" || s.Kind == "give" || s.Kind == "choose") { var n = World.Npc(s.Npc); if (n == null) bad = "không thấy người cần gặp " + s.Npc; else if (!NpcReach(n)) bad = "không tới được người cần gặp " + n.Name; }
                else if (s.Kind == "sect" || s.Kind == "level" || s.Kind == "battle") continue;
                else if (m == null) bad = "không có map " + s.Map;
                else if (s.Kind == "reach" || s.Kind == "interact") continue;
                else if (md == null) bad = "không có quái " + s.Mob;
                else if (s.Kind == "elite" && !m.Camps.Exists(x => x.Mob == s.Mob)) continue;
                else if (md.Boss == true ? m.Boss?.Mob != s.Mob : !m.Camps.Exists(x => x.Mob == s.Mob)) bad = md.Name + " không ở " + m.Name;
                if (bad != null) break;
            }
            if (bad != null) { SkipQuest(q.Id, bad); return false; }
            questOk.Add(q.Id); return true;
        }
        /// <summary>
        /// Mọi bước đánh quái của nhiệm vụ đều vừa sức lúc này (bãi không quá cấp, boss không cao hơn nhân vật quá 1 cấp), và đường tới mọi NPC
        /// ngoài thành của việc không đi ngang bãi quá cấp (NpcsFit)
        /// </summary>
        bool FitsNow(QuestDef q)
        {
            if (!NpcsFit(q)) return false;
            double mx = MaxLvl() + 1;
            foreach (var s in q.Steps)
            {
                if (MapBanned(s.Map)) return false;
                // Điều tra, tới nơi quanh một bãi quái (QuestStep.Near: Rương độc dược quanh bãi Đao Tuyệt…): bãi đó phải vừa sức như bãi của bước hạ quái
                if ((s.Kind == "reach" || s.Kind == "interact") && !string.IsNullOrEmpty(s.Near) && !string.IsNullOrEmpty(s.Map))
                {
                    var cp = World.MAP[s.Map]?.Camps?.Find(x => x.Mob == s.Near); if (cp != null && cp.Lvl > mx) return false; continue;
                }
                if (string.IsNullOrEmpty(s.Mob) || string.IsNullOrEmpty(s.Map)) continue; var m = World.MAP[s.Map]; var md = World.MOBS[s.Mob];
                if (m == null || md == null || s.Kind == "reach" || s.Kind == "interact") continue;
                if (md.Boss == true) { if (m.Boss == null || m.Boss.Lvl > G.C.Lvl + 1) return false; continue; }
                if (s.Kind == "elite" && !m.Camps.Exists(x => x.Mob == s.Mob)) { if (!EntrySafe(s.Map)) return false; continue; }
                if (!m.Camps.Exists(x => x.Mob == s.Mob && x.Lvl <= mx)) return false;
            }
            return true;
        }
        /// <summary>
        /// Nhiệm vụ cốt truyện, thế giới auto muốn nhận lúc này: nhận được, dữ liệu làm được, vừa sức; nhiệm vụ thế giới thấp hơn nhân vật
        /// quá SIDE_BELOW cấp thì thôi (chuỗi cốt truyện vẫn nhận để không đứt chuỗi).
        /// </summary>
        bool SideWanted(QuestDef q)
        {
            var g = G; if (questSkip.Contains(q.Id) || !g.CanAccept(q.Id)) return false;
            if (q.Line == "world" && q.Lvl < g.C.Lvl - SIDE_BELOW) return false;
            return DataOk(q) && FitsNow(q);
        }
        int SideCount() { int n = 0; foreach (var kv in G.C.Quests) if (Quests.IsSide(Quests.QUEST[kv.Key]) && !questSkip.Contains(kv.Key)) n++; return n; }
        /// <summary>
        /// Việc nhiệm vụ cần gặp NPC: trả, gặp người, nhận mới; null khi không có. NPC đứng ở thành nào thì TownTask.Map là thành đó.
        /// Việc ở thành đang đứng (hoặc thành gần nhất của bãi đang đứng) làm trước, để không chạy qua lại giữa các thành; còn lại theo
        /// thứ tự trả, gặp, nhận, chính tuyến trước. Nhiệm vụ cốt truyện, thế giới chỉ nhận mới khi đang ở thành hoặc hết việc ngoài bãi.
        /// </summary>
        TownTask TownQuest()
        {
            var g = G; var t = TownQuestNow();
            // Đã tới map ngoài thành của NPC mà lượt dò ngoài bãi không thấy việc (dò việc mới ngoài bãi có nhịp SIDE_SCAN, chỉ khi hết bước
            // ngoài bãi): giữ việc đã chọn lúc ở thành tới khi xong, không thì auto quay về thành nhận truy nã quái rồi lại ra, chạy qua lại mãi
            if (t == null && !g.Town && tqLast != null && tqLast.Map == g.Map.Def.Id && TaskValid(tqLast) && NpcSafe(World.Npc(tqLast.Npc))) t = tqLast;
            tqLast = t; npcGoalAt = -1; return t;
        }
        TownTask TownQuestNow()
        {
            var g = G; string cur = g.Map.Def.Id, here = World.HubOf(cur); int kind = -1; string bid = null, bnpc = null;
            // Trả về true khi việc này ở ngay map đang đứng (NPC ngoài thành đứng ở map này) hay thành gần nhất của nó: chọn luôn
            bool pick(int k, string id, string npc)
            {
                var n = World.Npc(npc);
                // NPC ngoài thành đi tới được thì auto thần hành tới map rồi đi bộ tới (Bot.NgoaiThanh.cs); map đóng hay không có đường thì bỏ
                if (n == null) { SkipQuest(id, "không thấy " + (npc ?? "người cần gặp")); return false; }
                if (!NpcReach(n)) { SkipQuest(id, "không tới được " + n.Name); return false; }
                if (npcBan.Contains(npc)) { SkipQuest(id, "không tới được " + n.Name); return false; }
                // Đường tới NPC đi ngang bãi quá cấp: để sau, đủ sức rồi mới đi (không bỏ việc)
                if (!NpcSafe(n) || MapBanned(n.Map)) return false;
                if (n.Map == cur || n.Map == here) { kind = k; bid = id; bnpc = npc; return true; }
                if (kind < 0) { kind = k; bid = id; bnpc = npc; }
                return false;
            }
            var act = Active(); bool hit = false;
            foreach (var id in act) if (g.QuestReady(id) && pick(0, id, Quests.ToOf(Quests.QUEST[id]))) { hit = true; break; }
            if (!hit) foreach (var id in act) { var s = g.Qstep(id); if ((s?.Kind == "talk" || s?.Kind == "give" || s?.Kind == "choose") && pick(1, id, s.Npc)) { hit = true; break; } }
            // Thắng trận chiến trường: báo danh ở người của phe mình khi vào trận được (đã có phe, còn lượt hôm nay); không được thì để sau
            if (!hit) foreach (var id in act) { var s = g.Qstep(id); if (s?.Kind != "battle") continue;
                    // Đã báo danh BF_GIVEUP trận cho việc này mà chưa xong bước thì bỏ việc trong phiên, để auto không đánh mãi một bước [Đ]
                    if (bfTries.TryGetValue(id, out var nt) && nt >= BF_GIVEUP) { SkipQuest(id, "đã đánh " + BF_GIVEUP + " trận mà chưa xong bước thắng trận"); continue; }
                    // Thiên Môn Trận (QuestStep.Map): báo danh ở Quách Quân Bằng khi đủ điều kiện, đang trong khung giờ, đủ 3 vàng
                    if (s.Map == ThienMonTran.MAP ? g.TmtWhy() == null && pick(4, id, ThienMonTran.SIGNUP) : !string.IsNullOrEmpty(g.C.Side) && g.BattleWhy() == null && pick(3, id, ChienTruong.SignupOf(g.C.Side))) { hit = true; break; } }
            if (!hit) foreach (var q in Quests.QUESTS) if (!Quests.IsSide(q) && !questSkip.Contains(q.Id) && g.CanAccept(q.Id) && pick(2, q.Id, q.Giver)) { hit = true; break; }
            // Việc danh vọng ba phe (không nằm trong Quests.QUESTS): nhận khi đang ở thành hay hết việc ngoài bãi, như việc thế giới
            if (!hit && DvOn() && g.C.Lvl >= DanhVong.LVL && (g.Town || QuestGoal() == null)) foreach (var q in DanhVong.QUESTS) if (DvWanted(q) && pick(2, q.Id, q.Giver)) { hit = true; break; }
            // Đang ở map ngoài thành có người giao việc (NPC ngoài thành của chuỗi JX2, vừa trả việc trước ở đó): nhận luôn việc kế như ở
            // thành, không bỏ đi làm việc khác rồi mới quay lại
            if (!hit && !g.Town && Cfg.SideQuests && SideCount() < SIDE_MAX)
                foreach (var n in World.NpcsOf(cur)) { foreach (var q in Quests.ByGiver(n.Id)) if (Quests.IsSide(q) && SideWanted(q) && pick(2, q.Id, q.Giver)) { hit = true; break; } if (hit) break; }
            // Ngoài bãi, lần dò trước không thấy việc nào để nhận thì SIDE_SCAN giây sau mới dò lại (dò cả trăm nhiệm vụ mỗi 0,1 giây là phí)
            if (!hit && Cfg.SideQuests && (g.Town || (g.C.Clock >= sideScanAt && QuestGoal() == null)) && SideCount() < SIDE_MAX)
            {
                int k0 = kind;
                for (int line = 1; line <= 2 && !hit; line++) foreach (var q in Quests.QUESTS) if (Quests.LineRank(q.Line) == line && Quests.IsSide(q) && SideWanted(q) && pick(2, q.Id, q.Giver)) { hit = true; break; }
                if (!g.Town && kind == k0) sideScanAt = g.C.Clock + SIDE_SCAN;
            }
            if (kind < 0) return null;
            string tid = bid, tnpc = bnpc, name = Quests.QUEST[tid].Name, map = World.Npc(tnpc).Map;
            if (kind == 0) return new TownTask { Npc = tnpc, Map = map, Quest = tid, Kind = 0, Label = "Trả nhiệm vụ " + name, Act = () => g.TurnIn(tid) };
            if (kind == 1) return new TownTask { Npc = tnpc, Map = map, Quest = tid, Kind = 1, Label = "Gặp " + Quests.NpcName(tnpc), Act = () => { BuyFor(tid); if (g.Qstep(tid)?.Kind == "choose") ChooseFor(tid); else g.Talk(tnpc); } };
            if (kind == 3) return new TownTask { Npc = tnpc, Map = map, Quest = tid, Kind = 3, Label = "Báo danh chiến trường", Act = () => { if (g.SignUp(tnpc)) BfTried(tid); } };
            if (kind == 4) return new TownTask { Npc = tnpc, Map = map, Quest = tid, Kind = 4, Label = "Báo danh Thiên Môn Trận", Act = () => { if (g.TmtSignUp(tnpc)) BfTried(tid); } };
            return new TownTask { Npc = tnpc, Map = map, Quest = tid, Kind = 2, Label = "Nhận nhiệm vụ " + name, Act = () => g.AcceptQuest(tid) };
        }
        const double SIDE_SCAN = 5; double sideScanAt = -1;
        /// <summary>
        /// Bước thắng trận (Nhạn Môn Quan, Thiên Môn Trận): số trận auto đã báo danh cho từng việc trong phiên. Server đòi phe mình thắng (Thiên Môn
        /// Trận: đạt 1.000 điểm) nên thua mãi thì auto sẽ đánh mãi; sau BF_GIVEUP trận chưa xong thì bỏ việc trong phiên [Đ] (sim 64 giờ trước đây có
        /// phái chết hơn nghìn lần ở bước này)
        /// </summary>
        readonly Dictionary<string, int> bfTries = new Dictionary<string, int>(); const int BF_GIVEUP = 4;
        void BfTried(string id) => bfTries[id] = (bfTries.TryGetValue(id, out var n) ? n : 0) + 1;
        // Nhiệm vụ cốt truyện, thế giới đang là đích mà mãi không nhích thì bỏ qua trong phiên, để auto không dậm chân một chỗ
        string watchId; double watchStep, watchN, watchT;
        void WatchSide(double dt)
        {
            var go = QuestGoal(); var id = go?.Quest; var st = id != null ? G.C.Quests[id] : null;
            if (st == null || !(Quests.IsSide(Quests.QUEST[id]) || DanhVong.Is(Quests.QUEST[id]))) { watchId = null; return; }
            // Đang chờ boss mọc lại thì không tính là dậm chân
            if (go.Boss && G.BossReadyIn(go.Mob) > 0) return;
            if (id != watchId || st.Step != watchStep || st.N != watchN) { watchId = id; watchStep = st.Step; watchN = st.N; watchT = 0; return; }
            if ((watchT += dt) > SIDE_PATIENCE) { watchId = null; SkipQuest(id, "làm mãi không xong bước đang làm"); }
        }

        /* ---------- Nhiệm vụ sư môn (nhiem-vu-v2.md mục 6) ---------- */
        /// <summary>Giây việc sư môn không nhích trong lúc auto rảnh tay cho nó thì bỏ việc; bỏ đủ SECT_GIVEUP lần thì thôi nhận trong phiên này</summary>
        const double SECT_PATIENCE = 900; const int SECT_GIVEUP = 3;
        double sectN = -1, sectT = 0; int sectDrop = 0; bool sectOff = false;
        /// <summary>Số việc sư môn auto đã bỏ trong phiên này (sim in ra để soi)</summary>
        public int SectDropped => sectDrop;
        /// <summary>Auto được làm việc sư môn: công tắc trong Chỉnh auto (chưa thôi nhận trong phiên), hoặc đang tự làm việc sư môn</summary>
        bool SectOn() => (SectRun || (Cfg.SectJobs && !sectOff)) && G.SectTaskOpen;
        /// <summary>Sứ giả môn phái auto tới: người của thành gần nhất; người đó không tới được thì sứ giả đầu tiên còn tới được ở thành khác</summary>
        NpcDef Envoy()
        {
            var e = G.SectEnvoy(); if (e != null && !npcBan.Contains(e.Id)) return e;
            foreach (var m in World.MAPS) if (m.Town == true && World.Open(m.Id)) foreach (var n in World.NpcsOf(m.Id)) if (SectTasks.IsEnvoy(n) && !npcBan.Contains(n.Id)) return n;
            return null;
        }
        /// <summary>Đích ngoài bãi của việc sư môn đang làm (hạ quái, thu vật phẩm) khi bãi vừa sức; không thì null</summary>
        Goal SectGoal()
        {
            if (!SectOn()) return null; var t = G.SectTaskNow; if (t == null || t.Kind == "talk" || t.N >= t.Need) return null;
            var m = World.MAP[t.Map]; if (m == null || m.Camps == null || World.MOBS[t.Mob] == null || MapBanned(t.Map)) return null;
            double mx = MaxLvl() + 1; bool fit = false; foreach (var x in m.Camps) if (x.Mob == t.Mob && x.Lvl <= mx) { fit = true; break; }
            return fit ? new Goal { Map = t.Map, Mob = t.Mob, Label = "Sư môn: " + G.SectTaskLabel() } : null;
        }
        /// <summary>
        /// Việc sư môn cần gặp người: trả việc đã đủ số (luôn làm), đưa thư và nhận việc mới (chỉ khi `free`: đang ở thành, hoặc ngoài bãi
        /// mà không còn bước nhiệm vụ nào làm được). Không có thì null.
        /// </summary>
        TownTask SectJob(bool free)
        {
            if (!SectOn()) return null; var g = G; var t = g.SectTaskNow;
            if (t != null)
            {
                if (g.SectTaskReady) { var e = Envoy(); return e == null ? null : new TownTask { Npc = e.Id, Map = e.Map, Label = "Trả việc sư môn", Act = () => g.TurnInSectTask() }; }
                if (t.Kind != "talk" || !free) return null;
                var n = World.Npc(t.Npc);
                if (n == null || !World.IsTown(n.Map) || npcBan.Contains(n.Id)) { DropSect("không tới được người nhận thư"); return null; }
                string nid = n.Id; return new TownTask { Npc = nid, Map = n.Map, Label = "Đưa thư sư môn cho " + n.Name, Act = () => g.Talk(nid) };
            }
            if (!free || !g.CanAcceptSectTask()) return null;
            var en = Envoy(); return en == null ? null : new TownTask { Npc = en.Id, Map = en.Map, Label = "Nhận việc sư môn", Act = () => g.AcceptSectTask() };
        }
        /// <summary>Việc sư môn mãi không nhích trong lúc auto rảnh tay cho nó (không còn bước nhiệm vụ nào làm được) thì bỏ, để không dậm chân</summary>
        void WatchSect(double dt)
        {
            var g = G; var t = SectOn() ? g.SectTaskNow : null;
            if (t == null || g.SectTaskReady) { sectN = -1; sectT = 0; return; }
            // Tự làm việc sư môn thì không có nhiệm vụ nào chen vào: mọi lúc đều tính là đang làm việc sư môn
            if (!SectRun && QuestGoal() != null) return;
            if (t.N != sectN) { sectN = t.N; sectT = 0; return; }
            if ((sectT += dt) > SECT_PATIENCE) DropSect("làm mãi không nhích");
        }
        void DropSect(string why)
        {
            sectN = -1; sectT = 0;
            // Tự làm việc sư môn: không bỏ việc (bỏ là chuỗi của vòng về 0), dừng hẳn và báo lý do để người chơi tự xem
            if (SectRun) { StopSect(SectStuckMsg(why)); return; }
            if (!G.AbandonSectTask()) return; sectDrop++;
            if (sectDrop >= SECT_GIVEUP) { sectOff = true; G.Log("Auto thôi nhận việc sư môn trong phiên này: đã bỏ " + sectDrop + " việc, lần cuối vì " + why + ".", "bot"); }
            else G.Log("Auto bỏ việc sư môn đang làm: " + why + ".", "bot");
        }

        /// <summary>
        /// Uống thuốc JX2 (Game.Pots.cs): thuốc hồi dần nên uống sớm hơn ngưỡng đặt (BotConfig.POT_EARLY); nút thuốc tự bỏ dòng đang có hiệu
        /// ứng nên gọi mỗi nhịp nghĩ không phí bình, còn chồng được dòng cả hai lên dòng đơn. Sinh lực dưới CC_AT thì uống Cửu Chuyển nếu có
        /// </summary>
        void Sip(BotCfg f)
        {
            var g = G; var p = g.Player; if (g.Dead) return;
            double hp = p.Hp / p.St.HpMax, hpAt = Math.Min(BotConfig.POT_AT_MAX, f.HpAt + BotConfig.POT_EARLY);
            double mpAt = f.MpAt > 0 ? Math.Min(BotConfig.POT_AT_MAX, f.MpAt + BotConfig.POT_EARLY) : 0;
            if (hp < BotConfig.CC_AT && g.UsePot("cc", 0)) { }
            else if (hp < hpAt) g.UsePot("hp");
            if (p.St.MpMax > 0 && p.Mp / p.St.MpMax < mpAt) g.UsePot("mp");
        }

        /**
         * Cấp thuốc auto mua: cấp cao nhất của dòng mà mua đủ PotBuy bình không quá 30% tiền đang có [Đ] (thuốc giá server nên chỉ khi dư
         * tiền mới lên cấp 3 trở đi). Số bình đang có đếm bình từ cấp liền dưới cấp đó trở lên, cộng bình dòng cả hai.
         */
        PotPlanR PotPlan()
        {
            var c = G.C; double n = Math.Max(1, Cfg.PotBuy);
            int Tier(string k) { int t = 0; var P = Economy.POTS[k]; for (int i = 1; i < P.Length; i++) if (P[i].Price * n <= c.Money * 0.3) t = i; return t; }
            double Have(string k, int t) { int from = Math.Max(0, t - 1); return Chars.PotTotal(c, k, from) + Chars.PotTotal(c, "hm", from); }
            int th = Tier("hp"), tm = Tier("mp");
            return new PotPlanR { Th = th, Tm = tm, PrH = Economy.POTS["hp"][th].Price, PrM = Economy.POTS["mp"][tm].Price, HaveH = Have("hp", th), HaveM = Have("mp", tm) };
        }
        /// <summary>Lý do về thành lúc này (rỗng là không cần) và thành cần về: thành gần nhất có người lo việc đó, hoặc thành của NPC nhiệm vụ</summary>
        string WhyTown(out string town)
        {
            var g = G; var c = g.C; var f = Cfg; var q = PotPlan(); string here = g.Map.Def.Id;
            // Điểm PK từ 4: lính canh không cho vào thành, auto ở lại bãi (chết rồi hồi sinh ở thành thì mới làm việc trong thành)
            if (g.PkTownBan && !g.Town) { town = null; return ""; }
            // Lượt truy nã sát thủ: Bộ đầu ở thành gần map đang đứng nhất (trả ở Bộ đầu nào cũng được)
            if (KillerRun) { town = World.TownWith(here, "bounty"); return KillerWhyTown(); }
            // Truy nã quái: về Bộ đầu ở thành của bãi đang đứng, nhận lệnh quanh thành đó (Game.AcceptBounty), nên vòng lặp ở yên một thành gần
            // bãi. Không xen truy nã sát thủ (chủ dự án 28/12/2026: sát thủ đứng khắp nơi, auto chạy sang thành khác rồi nhận lệnh quái ở đó)
            if (Hunt) { town = World.TownWith(here, "bounty"); return !c.Bounty.On ? "nhận truy nã quái" : c.Bounty.N >= c.Bounty.Need ? "trả truy nã quái" : ""; }
            if (SectRun) return SectWhyTown(out town);
            town = World.TownWith(here, "sect"); if (!string.IsNullOrEmpty(f.AutoSect) && g.CanJoin(f.AutoSect)) return "bái sư";
            town = World.TownWith(here, "doctor");
            if (q.HaveH <= f.PotMin && c.Money >= q.PrH * 8) return "hết " + Economy.POTS["hp"][q.Th].Name;
            if (q.HaveM <= 0 && f.MpAt > 0 && c.Money >= q.PrM * 12) return "hết " + Economy.POTS["mp"][q.Tm].Name;
            town = World.TownWith(here, "merchant"); if (Chars.BagFree(c) <= 1 && c.Bag.Exists(i => i.Q <= f.SellQ && !KimXa.Is(i) && !VanSuc.Is(i) && !ThoiTrang.Is(i) && !TrangBiBo.IsSet(i) && !BatQuai.Is(i))) return "đầy túi";
            town = World.TownWith(here, "smith"); if (f.RepairAt > 0 && c.Equip.Values().Exists(i => i != null && i.Dur < i.DurMax * f.RepairAt && Items.RepairCost(i) <= c.Money)) return "sửa đồ";
            // Ngựa đang dùng mệt (độ bền dưới RepairAt, Game.MountWear.cs): về Thợ rèn cho ăn
            if (f.RepairAt > 0 && g.CurMount != null && g.MountDur(c.Mount) < g.MountDurMax(c.Mount) * f.RepairAt && g.FeedCost(c.Mount) <= c.Money) return "cho ngựa ăn";
            var tq = TownQuest(); if (tq != null) { town = tq.Map; return tq.Label.Substring(0, 1).ToLowerInvariant() + tq.Label.Substring(1); }
            // Việc sư môn: đủ số thì về trả ngay; đưa thư và nhận việc mới thì chờ lúc không còn bước nhiệm vụ nào làm được ngoài bãi
            var sj = SectJob(QuestGoal() == null); if (sj != null) { town = sj.Map; return sj.Label.Substring(0, 1).ToLowerInvariant() + sj.Label.Substring(1); }
            var dj = DailyJob(QuestGoal() == null); if (dj != null) { town = dj.Map; return dj.Label.Substring(0, 1).ToLowerInvariant() + dj.Label.Substring(1); }
            // Đưa thư cho Dã Tẩu (Bot.DuaThu.cs): đang cầm thư thì về giao ngay, nhận lá mới thì chờ rảnh tay như việc sư môn
            var lj = DtJob(QuestGoal() == null); if (lj != null) { town = lj.Map; dtSeen = c.Clock; return DtReason(); }
            town = World.TownWith(here, "bounty");
            if (c.Bounty.On && c.Bounty.N >= c.Bounty.Need) return "trả truy nã quái";
            if (!c.Bounty.On && c.Lvl >= BOUNTY_LVL && g.BountyWhy() == null && QuestGoal() == null) return "nhận truy nã quái";
            town = null; return "";
        }

        /* ---------- Trong trấn ---------- */
        void DoTown()
        {
            var g = G; var c = g.C; var f = Cfg; var q = PotPlan(); double pr = q.PrH; string here = g.Map.Def.Id;
            Action<string, string, Action> at = GoTalk;
            // Đủ cấp và đã chọn phái tự nhập thì đi bái sư trước mọi việc khác
            if (!string.IsNullOrEmpty(f.AutoSect) && g.CanJoin(f.AutoSect)) { at("sect", "Bái sư nhập môn", () => g.JoinSect(f.AutoSect, Skills.BranchesOf(f.AutoSect).Count > 0 ? PickBranch(f.AutoSect) : null)); return; }
            // NPC nhiệm vụ đứng ngoài thành (Bot.NgoaiThanh.cs) thì lo xong việc trong thành (bán, sửa, mua thuốc…) rồi mới thần hành ra, như
            // lên đường tới bãi: ra ngoài thiếu thuốc thì WhyTown lại gọi về, chạy qua lại mãi giữa thành và map của NPC
            var tq = TownQuest(); if (tq != null && World.IsTown(tq.Map)) { at(tq.Npc, tq.Label, tq.Act); return; }
            // Việc sư môn (sau nhiệm vụ, trước truy nã quái): đã ở trong thành thì trả, đưa thư, nhận việc mới luôn
            var sj = SectJob(true); if (sj != null) { at(sj.Npc, sj.Label, sj.Act); return; }
            var dj = DailyJob(true); if (dj != null) { at(dj.Npc, dj.Label, dj.Act); return; }
            var lj = DtJob(true); if (lj != null) { dtSeen = c.Clock; at(lj.Npc, lj.Label, lj.Act); return; }
            if (c.Lvl >= 5)
            {
                if (c.Bounty.On && c.Bounty.N >= c.Bounty.Need) { at("bounty", "Trả truy nã quái", () => g.TurnInBounty()); return; }
                if (!c.Bounty.On && g.BountyWhy() == null && QuestGoal() == null) { at("bounty", "Nhận truy nã quái", () => g.AcceptBounty()); return; }
            }
            // Kim Xà không bán theo phẩm chất: món thừa là thức ăn dưỡng thành (docs/thiet-ke/kim-xa.md); đồ sư môn, chiến trường cũng giữ lại
            var junk = c.Bag.FindAll(i => i.Q <= f.SellQ && !KimXa.Is(i) && !VanSuc.Is(i) && !ThoiTrang.Is(i) && !TrangBiBo.IsSet(i) && !BatQuai.Is(i));
            if (junk.Count > 0)
            {
                at("merchant", "Bán đồ thừa", () => { double s = 0; double g0 = c.Money; foreach (var i in junk) { g.Sell(i); s++; } Sess.Money += c.Money - g0; g.Log("Bán " + Js.Grp(s) + " món, được " + Economy.Money(c.Money - g0) + ".", "bot"); });
                return;
            }
            // Đã về trấn thì sửa luôn mọi món đã mòn mà đủ tiền sửa
            if (f.RepairAt > 0 && (c.Equip.Values().Exists(i => i != null && i.Dur < i.DurMax * 0.95 && Items.RepairCost(i) <= c.Money) || (g.CurMount != null && g.MountDur(c.Mount) < g.MountDurMax(c.Mount) * 0.95 && g.FeedCost(c.Mount) <= c.Money)))
            {
                at("smith", "Sửa đồ", () => { double m0 = c.Money; double n = g.RepairAll(); if (n != 0) g.Log("Sửa " + Js.Grp(n) + " món, hết " + Economy.Money(m0 - c.Money) + ".", "bot"); });
                return;
            }
            // Mua khi thiếu một trong hai loại; whyTown về trấn vì hết thuốc nội lực thì ở đây cũng phải mua, không thì chạy qua lại mãi
            double wantH = f.PotBuy - q.HaveH, wantM = Math.Ceiling(f.PotBuy * 0.6) - q.HaveM;
            bool needH = wantH > f.PotBuy * 0.3 && c.Money >= pr * 3, needM = f.MpAt > 0 && q.HaveM <= 0 && c.Money >= q.PrM * 3;
            if (needH || needM) { at("doctor", "Mua thuốc", () => { if (needH) g.BuyPot("hp", wantH, q.Th); if (f.MpAt > 0) g.BuyPot("mp", Math.Max(0, wantM), q.Tm); }); return; }
            // Auto không tự cường hóa (chủ dự án chốt 28/12/2026, docs/thiet-ke/gia-cho-cuong-hoa.md): luật VNG thất bại về +0, người chơi tự làm ở Thợ rèn
            if (tq != null) { at(tq.Npc, tq.Label, tq.Act); return; }
            var go = GoalOf();
            // Việc nhiệm vụ nằm ngay trong thành (tới nơi, điều tra): chạy tới vật nhiệm vụ
            if (go.Map == here)
            {
                Set(go.Label); var p = g.Player;
                if (go.Pt != null && p.Path.Count == 0 && Dist(go.Pt.X, go.Pt.Y, p.X, p.Y) > 0.8) g.MoveTo(go.Pt.X, go.Pt.Y);
                else if (go.Pt == null && go.Quest != null) SkipQuest(go.Quest, "không thấy nơi cần tới trong thành");
                return;
            }
            Set("Lên đường: " + go.Label); if (!g.Travel(go.Map)) { var fm = FarmMap(); if (fm != null) g.Travel(fm.Id); }
        }
        string npcTry; double npcTry0, npcTryLast;
        /// <summary>
        /// Tới NPC rồi làm act. who là vai (NpcDef.Role) hoặc id NPC. Vai thì dùng người của thành đang đứng; thành này không có (hoặc không
        /// tới được) thì Thần hành sang thành gần nhất có vai đó, cuối cùng là Lạc Hà Trấn. NPC ở thành khác thì Thần hành tới thành của NPC.
        /// </summary>
        void GoTalk(string who, string label, Action act)
        {
            var g = G; var c = g.C; string here = g.Map.Def.Id;
            Set(label);
            var n = World.NpcOfRole(here, who) ?? World.Npc(who);
            if (n != null && npcBan.Contains(n.Id)) n = null;
            if (n == null) { var t = here != World.HOME && World.NpcOfRole(World.HOME, who) != null ? World.HOME : null; if (t != null) g.Travel(t); return; }
            // NPC ở map khác: thần hành tới (từ thành tới map ngoài thành cũng miễn phí); NPC ngoài thành thì tới nơi DoField đi bộ tới NPC (Bot.NgoaiThanh.cs)
            if (n.Map != here) { g.Travel(n.Map); return; }
            if (g.NearNpc(n.Id)) { npcTry = null; act(); return; }
            // Đi mãi không tới (NPC đứng chỗ không vào được): ngoài Lạc Hà Trấn thì coi như thành này không có người đó
            if (npcTry != n.Id || c.Clock - npcTryLast > 5) { npcTry = n.Id; npcTry0 = c.Clock; }
            npcTryLast = c.Clock;
            if (here != World.HOME && c.Clock - npcTry0 > NPC_PATIENCE) { npcTry = null; npcBan.Add(n.Id); g.Log("Auto không tới được " + n.Name + " ở " + g.Map.Def.Name + ", bỏ qua trong phiên này.", "bot"); return; }
            if (g.NpcGoal == null) g.GoNpc(n.Id);
        }

        /* ---------- Tự làm truy nã quái (Hunt) ---------- */
        /// <summary>Không nhận được lệnh thì dừng; trong thành thì gặp Bộ đầu, lên đường; ngoài bãi thì đánh quái của lệnh (DoField theo HuntGoal)</summary>
        void ThinkHunt(double dt)
        {
            var g = G; var c = g.C;
            if (!c.Bounty.On && g.BountyWhy() != null) { StopHunt(g.BountyWhy() + " Dừng truy nã quái."); return; }
            if (g.Town && g.Duel == null) { HuntTown(); return; }
            DoField(dt);
        }
        void HuntTown()
        {
            var g = G; var b = g.C.Bounty;
            // Chỉ truy nã quái: truy nã sát thủ là nút riêng (KillerRun, Bot.MatThat.cs), không tự nhận ở đây (chủ dự án 28/12/2026)
            if (b.On && b.N >= b.Need) { GoTalk("bounty", "Trả truy nã quái", () => g.TurnInBounty()); return; }
            if (!b.On) { GoTalk("bounty", "Nhận truy nã quái", () => { if (!g.AcceptBounty()) StopHunt("Bộ đầu chưa giao được lệnh truy nã quái nào, dừng truy nã quái."); }); return; }
            var go = HuntGoal(); if (go.Map == g.Map.Def.Id) { StopHunt("Không thấy bãi của lệnh truy nã quái, dừng truy nã quái."); return; }
            Set("Lên đường: " + go.Label); if (!g.Travel(go.Map)) StopHunt("Không thần hành được tới " + World.MAP[go.Map].Name + ", dừng truy nã quái.");
        }
        /// <summary>Bãi quái của lệnh đang làm; đã đủ số hay chưa nhận thì ở lại map này (WhyTown đưa về thành)</summary>
        Goal HuntGoal()
        {
            var g = G; var b = g.C.Bounty;
            if (b.On && b.N < b.Need && World.MAP[b.Map ?? ""] != null && World.MOBS[b.Mob ?? ""] != null)
                return new Goal { Map = b.Map, Mob = b.Mob, Label = "Truy nã quái " + World.MOBS[b.Mob].Name };
            return new Goal { Map = g.Map.Def.Id, Label = "Truy nã quái" };
        }

        /* ---------- Ngoài bãi ---------- */
        // Bot giang hồ nằm trong Mobs (người chơi được đánh) nhưng chưa giao chiến thì không tính là đang đánh mình
        /// <summary>Bot giang hồ đang PK mình (Kind "pc", đang giao chiến) đánh từ xa hơn quái: tính là đang đánh mình trong chừng này ô</summary>
        const double PK_BACK_R = 14;
        List<Actor> Attackers() { var g = G; var p = g.Player; return g.Mobs.FindAll(m => m.Hp > 0 && m.Target != 0 && m.Returning != true && !g.IsProp(m) && g.PkAutoOk(m) && Dist(m.X, m.Y, p.X, p.Y) < (m.Kind == "pc" ? PK_BACK_R : 10)); }
        /// <summary>
        /// Bị đánh liên tục quá chừng này giây (bãi 9 con, quái hồi nhanh gấp 1,5, phát hiện xa gấp đôi: chủ dự án 25/12/2026) mà máu còn
        /// trên BUSY_HP thì vẫn đi làm việc ở chỗ khác (về trấn, đổi bãi, tới bãi hay vật nhiệm vụ); không thì auto đánh mãi một bãi
        /// </summary>
        const double BUSY_LEAVE = 12, BUSY_HP = 0.5; double busyT = 0;
        /// <summary>
        /// Đang đi tới bãi, vật nhiệm vụ ở map này mà máu còn trên PASS_HP: quái dọc đường đánh thì không đứng lại đánh trả, đi tiếp (chủ dự
        /// án 26/12/2026: auto làm truy nã quái đi ngang bãi khác, quái gây hấn làm cả đội đứng lại đánh, mãi không tới bãi nhiệm vụ). Chỉ với quái:
        /// người khác (bot giang hồ, Kind "pc") đánh thì vẫn đánh trả như cũ
        /// </summary>
        const double PASS_HP = 0.3;
        void DoField(double dt)
        {
            var g = G; var c = g.C; var p = g.Player; var f = Cfg; var go = Simple ? Stay() : GoalOf(); var at = Attackers();
            if (CheckStuck(dt)) return;
            if (f.Dodge && Dodge()) return;
            busyT = at.Count == 0 ? 0 : busyT + dt;
            bool push = !Simple && busyT > BUSY_LEAVE && p.Hp > p.St.HpMax * BUSY_HP && !at.Exists(m => m.Def.Boss == true);
            bool pass = !Simple && at.Count > 0 && p.Hp > p.St.HpMax * PASS_HP && !at.Exists(m => m.Def.Boss == true || m.Kind == "pc");
            // Về thành hoặc đổi bãi khi đã rảnh tay (chỉ khi auto được làm việc ngoài đánh quái), hoặc khi bị đánh không dứt (push)
            // Trong trận lôi đài không về thành, không đổi bãi: rời đài là thua
            if (!Simple && g.Duel == null && (at.Count == 0 || push || (Chars.PotTotal(c, "hp") == 0 && p.Hp < p.St.HpMax * 0.35)))
            {
                var why = WhyTown(out var town);
                // Tự làm việc sư môn có thể dừng ngay trong WhyTown (không tới được người nhận thư): không ra lệnh gì nữa
                if (!On) return;
                // Việc gặp NPC đứng ngay map ngoài thành này (Bot.NgoaiThanh.cs): không thần hành, đi bộ tới NPC theo đích của GoalOf
                if (why != "" && town == g.Map.Def.Id) { go = GoalOf(); why = ""; }
                if (why != "")
                {
                    // NPC ngoài thành ở map khác: về thành gần nhất trước (về thành và từ thành đi đều miễn phí, nhảy thẳng giữa hai bãi mất phí
                    // thần hành), lo việc trong thành (thuốc, bán, sửa) rồi DoTown mới thần hành tới map của NPC; giữ tiền cho thuốc
                    bool field = town != null && !World.IsTown(town); string say = (field ? "Lên đường: " : "Về trấn: ") + why;
                    if (why != townWhy) g.Log(say + ".", "bot");
                    townWhy = why; Set(say);
                    g.Travel(field ? World.HubOf(g.Map.Def.Id) : town ?? World.HubOf(g.Map.Def.Id));
                    return;
                }
                townWhy = "";
                // Không đủ tiền thần hành thẳng giữa hai bãi thì vòng qua trấn (về trấn và từ trấn đi đều miễn phí); không thì auto
                // đứng yên mãi ở bãi cũ (từng gặp: Võ Đang chết nhiều, hết tiền, đứng 3,7 giờ trong sim 7 giờ)
                if (g.Map.Def.Id != go.Map) { Set("Đổi bãi: " + go.Label); if (!g.Travel(go.Map) && !g.Town) g.Travel(World.HubOf(g.Map.Def.Id)); return; }
            }
            // NPC ngoài thành ở map này: đứng sát thì nói chuyện, nhận, trả (cả khi quái đang đánh: lệnh nói chuyện không tốn nhịp nào)
            if (!Simple && FieldNpcAct(go, dt)) return;
            if (Loot(dt, at.Count)) return;
            if (at.Count == 0)
            {
                double low = p.Hp / p.St.HpMax; if (!resting && (low < 0.35 || (Chars.PotTotal(c, "hp") == 0 && low < 0.6) || (Chars.PotTotal(c, "mp") == 0 && p.Mp < p.St.MpMax * 0.15))) resting = true;
                if (resting) { if (low > 0.9 && p.Mp > p.St.MpMax * 0.6) resting = false; else { g.Stop(); Set("Ngồi vận công hồi phục"); return; } }
            }
            else resting = false;
            if (Flee(go, at)) return;
            // Đang đi đường (đích ở chỗ khác trên map này) hay bị đánh không dứt ở chỗ không phải bãi, vật nhiệm vụ: đi tiếp tới đó, quái
            // đuổi theo thì đánh ở đó; không thì một giây sau xét lại
            if ((pass || push) && g.Duel == null && FarFromGoal(go, at)) { Roam(go, true); return; }
            if (push) busyT = BUSY_LEAVE - 1;
            if (HoldObj(go)) return;
            var t = PickTarget(go, at);
            if (t != null && t.Id != chaseId) { chaseId = t.Id; chaseT = 0; }
            else if (t != null && t.Target == 0) { chaseT += dt; if (chaseT > 14) { mobBan[t.Id] = g.C.Clock + 30; g.Stop(); return; } }
            // Đích đang theo, để SkOk biết có đang đi tới boss không (giữ sát khí cho boss)
            skGoal = go;
            if (t != null) { Set("Đánh " + t.Name + " cấp " + Js.Grp(t.Lvl)); roamCamp = -1; if (!CheckNoDamage(t, dt)) Fight(t, at); return; }
            Roam(go);
        }

        /// <summary>Đích của auto ở map này mà chưa tới: vật nhiệm vụ còn xa, hoặc quái nhiệm vụ không có trong số đang đánh mình và bãi của nó còn xa</summary>
        bool FarFromGoal(Goal go, List<Actor> at)
        {
            var g = G; var p = g.Player; if (go.Map != g.Map.Def.Id) return false;
            if (go.Pt != null) return Dist(go.Pt.X, go.Pt.Y, p.X, p.Y) > 1.2;
            if (string.IsNullOrEmpty(go.Mob) || at.Exists(m => m.Def.Id == go.Mob)) return false;
            // Boss nhiệm vụ đã ra mà hang còn xa: Roam đi thẳng tới hang
            if (go.Boss) { var b = g.Map.Def.Boss; return b != null && b.Mob == go.Mob && g.Map.Boss != null && g.BossReadyIn(b.Mob) <= 0 && Dist(g.Map.Boss.X, g.Map.Boss.Y, p.X, p.Y) > 14; }
            bool has = false;
            foreach (var cp in g.Map.Camps) { if (cp.Mob != go.Mob) continue; has = true; if (Dist(cp.X, cp.Y, p.X, p.Y) < cp.R + 3) return false; }
            return has;
        }

        /// <summary>
        /// Đứng sát vật điều tra, tới nơi (đứng yên 1 giây là xong, Game.TickQuest) mà máu còn trên BUSY_HP: đứng yên cho xong, quái đang
        /// đánh thì chịu đòn. Bãi quái hồi nhanh (25/12/2026) thì auto cứ đuổi theo cung thủ ra khỏi vòng 1,5 ô, mãi không xong bước
        /// </summary>
        bool HoldObj(Goal go)
        {
            var g = G; var p = g.Player; if (go.Pt == null || go.Map != g.Map.Def.Id || p.Hp < p.St.HpMax * BUSY_HP) return false;
            var o = g.Qobjs.Find(x => x.Quest == go.Quest && (x.Kind == "interact" || x.Kind == "reach") && Dist(x.X, x.Y, p.X, p.Y) < 1.4);
            if (o == null) return false;
            if (g.Order != null || p.Path.Count > 0) g.Stop();
            Set(go.Label); return true;
        }

        /// <summary>Lỡ chạm boss chưa đủ sức đánh thì chạy khỏi lãnh địa của nó</summary>
        bool Flee(Goal go, List<Actor> at)
        {
            var g = G; var p = g.Player; var b = at.Find(m => m.Def.Boss == true && !Allowed(m, go)); if (b == null || p.State == "cast") return false;
            if (b.Hp < b.St.HpMax * 0.25 && p.Hp > p.St.HpMax * 0.5) return false;
            var pts = new List<Pt> { new Pt(g.Map.Entry.X, g.Map.Entry.Y) };
            foreach (var cp in g.Map.Camps) pts.Add(new Pt(cp.X, cp.Y));
            var cand = pts.FindAll(c => Dist(c.X, c.Y, b.Home.X, b.Home.Y) > 14);
            Js.Sort(cand, (a, c) => Dist(a.X, a.Y, p.X, p.Y) - Dist(c.X, c.Y, p.X, p.Y));
            var far = At(cand, 0) ?? new Pt(g.Map.Entry.X, g.Map.Entry.Y);
            Set("Tránh " + b.Name); if (g.Order != null || p.Path.Count == 0) g.MoveTo(far.X, far.Y); return true;
        }

        bool CheckStuck(double dt)
        {
            var g = G; var p = g.Player; bool want = p.Path.Count > 0 || g.Order != null;
            if (!want || p.State == "cast" || Dist(p.X, p.Y, lastPos.X, lastPos.Y) > 0.25) { lastPos = new Pt(p.X, p.Y); stuckT = 0; return false; }
            if (g.CombatT < 1) { stuckT = 0; return false; }
            stuckT += dt; if (stuckT < 3) return false; stuckT = 0;
            // Hướng thoát tính từ đồng hồ game, không dùng Math.random, để sim tất định
            g.Log("Bị kẹt, tìm đường khác.", "bot"); double a = (g.C.Clock * 7.13) % 6.28; g.MoveTo(p.X + JsMath.Cos(a) * 4, p.Y + JsMath.Sin(a) * 4); roamCamp = -1; Paused = 0.8; return true;
        }
        bool Dodge()
        {
            var g = G; var p = g.Player;
            foreach (var z in g.Zones)
            {
                if (z.Friendly || z.T < -1.4) continue; double dx = p.X - z.X, dy = p.Y - z.Y, d = JsMath.Hypot(dx, dy); if (d > z.R + 0.15) continue;
                double a0 = d > 0.1 ? JsMath.Atan2(dy, dx) : p.Dir + Math.PI;
                foreach (var o in new[] { 0, 0.5, -0.5, 1, -1, 1.6, -1.6 })
                {
                    double x = z.X + JsMath.Cos(a0 + o) * (z.R + 0.7), y = z.Y + JsMath.Sin(a0 + o) * (z.R + 0.7);
                    if (PathFind.Blocked(g.Map, x, y) || g.Zones.Exists(q => q != z && !q.Friendly && Dist(q.X, q.Y, x, y) < q.R)) continue;
                    g.MoveTo(x, y); Set("Né chiêu"); return true;
                }
            }
            return false;
        }
        bool Loot(double dt, int busy)
        {
            var g = G; var p = g.Player; var f = Cfg; bool full = Chars.BagFull(g.C); double b = busy != 0 ? 2.2 : 10; Drop best = null;
            foreach (var d in g.Drops)
            {
                // Trái của cây bot giang hồ thì không nhặt (hôi trái là việc người chơi tự làm)
                if (skipDrop.Contains(d.Id) || d.Owner != null) continue; if (d.Item != null && (full || d.Item.Q < f.PickQ)) continue; if (d.Item == null && !f.PickGold) continue;
                double k = Dist(d.X, d.Y, p.X, p.Y); if (k < b) { b = k; best = d; }
            }
            if (best == null) return false;
            if (lootId != best.Id) { lootId = best.Id; lootT = 0; } else if ((lootT += dt) > 6) { skipDrop.Add(best.Id); return false; }
            Set("Nhặt đồ"); if (g.Order != null || p.Path.Count == 0) g.MoveTo(best.X, best.Y); return true;
        }

        /// <summary>Mục tiêu "ở lại đây" của chế độ chỉ đánh và nhặt</summary>
        Goal Stay()
        {
            string id = G.Map.Def.Id;
            if (stay == null || stay.Map != id) stay = new Goal { Map = id, Label = "Đánh quái quanh chỗ bật auto" };
            return stay;
        }

        bool Allowed(Actor m, Goal go)
        {
            var f = Cfg;
            if (m.Returning == true || m.Hp <= 0 || G.IsProp(m)) return false;
            // Auto không tự đi giết người: bot giang hồ chỉ nhắm khi đang giao chiến với người chơi
            if (!G.PkAutoOk(m)) return false;
            // Lượt truy nã sát thủ: sát thủ của lượt thì đánh, kể cả khi mẫu của hắn là boss (Bot.MatThat.cs)
            if (KillerRun && !string.IsNullOrEmpty(go.Mob) && m.Def.Id == go.Mob) return true;
            if (m.Def.Boss == true) return G.Dungeon != null || (go.Boss && go.Mob == m.Def.Id) || (f.Boss && BossOk(m.Def.Id, m.Lvl));
            if (m.Elite == true && !f.Elite) return false;
            // Chỉ đánh và nhặt: quái nào trong vòng quanh chỗ bật auto cũng đánh, không xét cấp (người chơi tự chọn bãi)
            if (Simple) return anchor != null && Dist(m.X, m.Y, anchor.X, anchor.Y) <= BotConfig.ANCHOR_R;
            // Truy nã quái, tự làm việc sư môn: quái của lệnh, của việc thì đánh, không xét cấp (Bộ đầu, sứ giả đã chọn bãi hợp cấp, thiếu bãi thì có lúc cao hơn)
            if (Errand && !string.IsNullOrEmpty(go.Mob) && m.Def.Id == go.Mob) return true;
            if (m.Elite == true && m.Lvl > G.C.Lvl + 1 - Caution) return false;
            if (!string.IsNullOrEmpty(go.Mob) && !go.Boss && m.Def.Id != go.Mob) return false;
            // Quái thấp hơn quá GREY_LVL cấp (cùng ngưỡng quái thôi phát hiện xa ở Game.TickMob) không tự đi đánh, trừ quái nhiệm vụ:
            // bãi đông, hồi nhanh (25/12/2026) thì auto đi ngang bãi Heo rừng cấp 1 tới hang boss cứ đánh mãi không tới
            if (G.C.Lvl - m.Lvl > GREY_LVL && m.Def.Id != go.Mob) return false;
            return m.Lvl <= MaxLvl() + (!string.IsNullOrEmpty(go.Mob) ? 1 : 0);
        }
        const double GREY_LVL = 8;
        Actor PickTarget(Goal go, List<Actor> at)
        {
            var g = G; var p = g.Player; var f = Cfg; var cur = g.Order != null ? g.Mobs.Find(m => m.Id == g.Order.Target && m.Hp > 0 && m.Returning != true) : null;
            Func<Actor, double> d = m => Dist(m.X, m.Y, p.X, p.Y);
            // Bị bot giang hồ PK (chủ dự án chốt 26/12/2026): bỏ quái, quay sang đánh trả kẻ PK, đang đánh một kẻ PK thì giữ, không thì kẻ gần
            // nhất. Cả lúc đang đi tới bãi, vật nhiệm vụ (quái dọc đường vẫn bỏ qua như cũ, người khác đánh thì đánh lại)
            if (at.Exists(m => m.Kind == "pc"))
            {
                if (cur != null && cur.Kind == "pc" && cur.Target != 0) return cur;
                var pcs = at.FindAll(m => m.Kind == "pc"); Js.Sort(pcs, (a, b) => d(a) - d(b)); return pcs[0];
            }
            if (at.Count > 0 && at.Count < f.Pull && p.Hp > p.St.HpMax * 0.65 && !at.Exists(m => m.Def.Boss == true || m.Elite == true))
            {
                var mores = g.Mobs.FindAll(m => m.Target == 0 && Allowed(m, go) && m.Def.Boss != true && m.Elite != true && d(m) < 5.5);
                Js.Sort(mores, (a, b) => d(a) - d(b)); var more = At(mores, 0); if (more != null) return more;
            }
            if (cur != null && cur.Target != 0) return cur;
            if (at.Count > 0) { Js.Sort(at, (a, b) => d(a) - d(b)); return at[0]; }
            // Lượt truy nã sát thủ: sát thủ đứng yên không tự đánh trước, tới gần thì đánh hắn (Bot.MatThat.cs)
            var kn = KillerNear(go); if (kn != null) return kn;
            // Đang đi tới vật nhiệm vụ: chỉ đánh quái đang đánh mình, không rẽ đi tìm quái khác
            if (go.Pt != null) return null;
            // Bước hạ boss của nhiệm vụ cốt truyện, thế giới: boss đã ra thì đi thẳng tới hang, chỉ đánh quái đang đánh mình và chính boss.
            // Không thì auto cứ đánh quái mọc lại ở bãi đang đứng, mãi không tới hang (từng đứng 15 phút ở bãi Bọ giáp sắt).
            if (go.Boss && go.Quest != null && Quests.IsSide(Quests.QUEST[go.Quest]) && g.BossReadyIn(go.Mob) <= 0)
            {
                var bs = g.Mobs.Find(m => m.Def.Id == go.Mob && Allowed(m, go) && !Banned(m));
                return bs != null && d(bs) < 31 ? bs : null;
            }
            if (cur != null && d(cur) < 24 && !Banned(cur)) return cur;
            double bb = 11; Actor r = null;
            foreach (var m in g.Mobs)
            {
                if (!Allowed(m, go) || Banned(m)) continue;
                double k = d(m) - (m.Def.Boss == true ? 20 : 0); if (k < bb && (d(m) < 11 || m.Def.Boss == true)) { bb = k; r = m; }
            }
            // Gần theo đường chim bay nhưng phải vòng xa thì bỏ qua, để lúc khác tới bãi đó rồi đánh
            if (r != null && r.Def.Boss != true && !PathFind.ClearLine(g.Map, new Pt(p.X, p.Y), new Pt(r.X, r.Y)))
            {
                double l = 0; Pt q = new Pt(p.X, p.Y); foreach (var s in PathFind.FindPath(g.Map, new Pt(p.X, p.Y), new Pt(r.X, r.Y))) { l += Dist(s.X, s.Y, q.X, q.Y); q = s; }
                if (l == 0 || l > 17) { mobBan[r.Id] = g.C.Clock + 8; return null; }
            }
            return r;
        }
        bool Banned(Actor m) { if (!mobBan.TryGet(m.Id, out var t)) return false; if (t < G.C.Clock) { mobBan.Delete(m.Id); return false; } return true; }

        /// <summary>
        /// Học và lên cấp chiêu kiểu mới (tạm, chỉnh ở vòng cân bằng): học mọi chiêu vừa mở (miễn phí); lên cấp chiêu đang thấp nhất,
        /// chiêu chủ động trước bị động, khi đủ kinh nghiệm và tiền tốn không quá 30% số đang có. Mỗi lần gọi làm một việc.
        /// </summary>
        void SkillUpNew()
        {
            var g = G; var c = g.C; SkillDef best = null; double bs = 1e9;
            foreach (var s in g.MySkills)
            {
                if (g.LearnWhy(s.Id) != null) continue;
                double lv = c.Skills[s.Id]; if (lv == 0) { g.Learn(s.Id); return; }
                if (g.LearnCost(s.Id).Money > c.Money * 0.3) continue;
                double sc = lv * 10 + (s.Kind == "passive" ? 5 : 0); if (sc < bs) { bs = sc; best = s; }
            }
            if (best != null) g.Learn(best.Id);
        }

        /* ---------- Đánh ---------- */
        void Fight(Actor t, List<Actor> at)
        {
            var g = G; var p = g.Player; var f = Cfg; if (g.Queued != null || (p.State == "cast" && p.StateT < p.CastDur * 0.5)) return;
            if (!string.IsNullOrEmpty(g.C.Branch)) { FightNew(t, at); return; }
            var ss = Skills.SectSkills(g.C.Sect); double d = Dist(t.X, t.Y, p.X, p.Y);
            Func<double, double, double, int> near = (x, y, r) => g.Mobs.FindAll(m => m.Hp > 0 && m.Returning != true && Dist(m.X, m.Y, x, y) < r + m.R).Count;
            var melee = at.FindAll(m => string.IsNullOrEmpty(m.Def.Proj) && Dist(m.X, m.Y, p.X, p.Y) < 1.7);
            if (f.Kite && Skills.SECTS[g.C.Sect].Range > RANGED && melee.Count > 0 && kiteT <= 0 && p.Hp < p.St.HpMax * 0.6 && g.Pets.Count == 0)
            {
                var m = melee[0]; double a = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
                foreach (var o in new[] { 0, 0.7, -0.7, 1.3, -1.3 }) { double x = p.X + JsMath.Cos(a + o) * 3, y = p.Y + JsMath.Sin(a + o) * 3; if (!PathFind.Blocked(g.Map, x, y)) { g.MoveTo(x, y); kiteT = 3.2; return; } }
            }
            if (kiteT > 2.5) return;
            double pa = Skills.SECTS[g.C.Sect].Dmg == "noi" ? g.Player.St.Matk : g.Player.St.Patk; bool big = t.Def.Boss == true || t.Elite == true, tough = t.Hp > pa * 2.2;
            Func<string, bool> ok = id => !(f.Skills.TryGet(id, out var sk) && sk == false) && g.CanCast(id) == "ok";
            foreach (var i in new[] { 2, 1, 4, 3 }) // hộ thể, rồi các chiêu diện rộng
            {
                var s = At(ss, i); if (s == null || !ok(s.Id)) continue;
                if (s.Kind == "buff" && s.Dance) continue; // ngưng múa (Đoạn Vân Quyết): auto không tự dừng điệu đang múa
                // Tăng sức tan khi đi hay đánh (Buff.AtkDel, MoveDel: Độ Nguyên Quyết) chỉ để người chơi tự dùng lúc nghỉ, auto không bật giữa trận
                if (s.Kind == "buff" && (s.Buff?.AtkDel == true || s.Buff?.MoveDel == true)) continue;
                if (s.Kind == "buff") { if ((at.Count > 0 || d < 6) && !p.Buffs.Exists(b => b.Id == s.Id)) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "summon") { if (g.Pets.Count == 0 && d < 8) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "heal") { if (p.Hp < p.St.HpMax * 0.72) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "nova") { int n = near(p.X, p.Y, s.Radius); if (n >= 2 || (n >= 1 && (big || tough))) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "bolt") { if (near(t.X, t.Y, 2) >= 2 || big || tough) { g.Attack(t.Id, s.Id); return; } continue; }
                if (near(t.X, t.Y, s.Radius) >= 2 || big || tough) { g.Attack(t.Id, s.Id); return; }
            }
            if (g.Order == null || g.Order.Target != t.Id) g.Attack(t.Id, ss[0].Id);
        }

        /// <summary>
        /// Đánh bằng bộ chiêu của nhánh (tạm, thay bằng auto đọc nhãn ở vòng auto của từng nhánh): duyệt chiêu chủ động từ chiêu mở
        /// muộn nhất về sớm nhất, luật theo kiểu chiêu như bộ cũ; lướt không gây sát thương (dịch chuyển) để dành chạy thoát.
        /// </summary>
        /// <summary>
        /// Võ Tông theo tụ khí JX2 (Sim/Game.Qi.cs): thiếu ô thì vận Thất Bảo tới đầy, bị vây quá 3 quái mà còn ô thì đánh ngay; một mục
        /// tiêu đi đường quyền La Hán → Vi Đà → Đại Tu Di, nhiều quái đi đường cước Ca Diệp → Văn Thù → Vô Ảnh (từ Văn Thù không lên được
        /// Đại Tu Di, nối chéo theo SkillDef.After). Huệ Nhãn Chú bật khi dư từ 4 ô; La Hán Trận bật khi nội lực trên 50%, tắt khi dưới
        /// 20%; Long Trảo Thủ bật khi đánh boss hay tinh anh; Như Lai Thần Chưởng tung theo hồi chiêu, ngoài chuỗi.
        /// </summary>
        static readonly string[] QI_FIST = { "jx35", "jx38", "jx41" }, QI_KICK = { "jx36", "jx39", "jx42" };
        void FightQi(Actor t, List<Actor> at)
        {
            var g = G; var p = g.Player; var f = Cfg; double d = Dist(t.X, t.Y, p.X, p.Y);
            if (g.Queued != null) return;
            bool crowd = at.Count > 3;
            // Đang vận: vận tới đầy; bị vây mà đã có ô thì thôi vận, đánh
            if (g.Gathering && !(crowd && g.Qi >= 1)) return;
            Func<string, bool> on = id => g.SkillLv(id) > 0 && !(f.Skills.TryGet(id, out var e) && e == false);
            Func<string, bool> ok = id => on(id) && g.CanCast(id) == "ok";
            bool tran = p.Buffs.Exists(b => b.Id == "jx40");
            if (on("jx40") && g.CanCast("jx40") == "ok" && ((!tran && p.Mp > p.St.MpMax * 0.5 && (at.Count > 0 || d < 6)) || (tran && p.Mp < p.St.MpMax * 0.2))) { g.Use("jx40"); return; }
            if (ok("jx37") && g.Qi >= 4 && !p.Buffs.Exists(b => b.Id == "jx37") && (at.Count > 0 || d < 6)) { g.Use("jx37"); return; }
            if (ok("jx43") && !p.Buffs.Exists(b => b.Id == "jx43") && d < 6 && (t.Def.Boss == true || t.Elite == true)) { g.Use("jx43"); return; }
            int near = g.Mobs.FindAll(m => m.Hp > 0 && m.Returning != true && Dist(m.X, m.Y, p.X, p.Y) < 2.5 + m.R).Count;
            // Như Lai Thần Chưởng là chiêu trấn phái: tung theo luật sát khí (SkOk), Đấu hồn khi đánh boss (DauHon)
            DauHon(t);
            if (ok("jx44") && d < 3 && SkOk(Skills.At(Skills.SKILL["jx44"], g.SkillLv("jx44")), near, t.Def.Boss == true || t.Elite == true)) { g.Attack(t.Id, "jx44"); return; }
            var plan = near >= 2 ? QI_KICK : QI_FIST; var alt = near >= 2 ? QI_FIST : QI_KICK;
            // Đang trong cửa sổ nối chiêu: lên tầng kế, ưu tiên đường đang đi, không được thì nối chéo (CanCast xét SkillDef.After). Sau Vô Ảnh
            // Cước, Đại Tu Di Chưởng (tầng 3) cửa sổ 5 giây cho hai chiêu đó nên đánh tiếp tầng 3
            if (g.ChainT > 0 && g.ChainTier >= 1 && g.ChainTier <= 3)
            {
                int i = Math.Min(2, (int)g.ChainTier);
                if (ok(plan[i])) { g.Attack(t.Id, plan[i], true, plan[0]); return; }
                if (ok(alt[i])) { g.Attack(t.Id, alt[i], true, plan[0]); return; }
            }
            // Mở chuỗi bằng tầng 1; đang dở đòn tầng 1 thì để lệnh đánh tự lặp
            string first = ok(plan[0]) ? plan[0] : ok(alt[0]) ? alt[0] : null;
            if (first != null) { if (g.Order == null || g.Order.Target != t.Id || g.Order.Skill != first) g.Attack(t.Id, first, true, first); return; }
            // Thiếu ô: vận tới đầy; đã đầy (hoặc chưa học chiêu chuỗi nào, Thất Bảo cấp thấp ít ô) thì đánh đòn thường
            if (!g.Gathering && p.State != "cast" && g.Qi < g.QiMax && g.Gather()) return;
            if (!g.Gathering && (g.Order == null || g.Order.Target != t.Id)) g.Attack(t.Id);
        }

        void FightNew(Actor t, List<Actor> at)
        {
            if (G.UsesQi) { FightQi(t, at); return; }
            // Chiêu mật tịch của cuốn đang mang (cả chiêu chung route 0 như Tu La Công) xếp sau bộ chiêu sư phụ dạy, dùng theo cùng luật kiểu
            // chiêu: lượt duyệt đi từ cuối nên tăng sức mật tịch được bật trước (mat-tich-day-du.md mục 8)
            var g = G; var p = g.Player; var f = Cfg; var ss = g.MySkills; ss.AddRange(g.BookSkills); double d = Dist(t.X, t.Y, p.X, p.Y);
            Func<double, double, double, int> near = (x, y, r) => g.Mobs.FindAll(m => m.Hp > 0 && m.Returning != true && Dist(m.X, m.Y, x, y) < r + m.R).Count;
            var melee = at.FindAll(m => string.IsNullOrEmpty(m.Def.Proj) && Dist(m.X, m.Y, p.X, p.Y) < 1.7);
            if (f.Kite && Skills.RangeOf(g.C.Sect, g.C.Branch) > RANGED && melee.Count > 0 && kiteT <= 0 && p.Hp < p.St.HpMax * 0.6 && g.Pets.Count == 0)
            {
                var m = melee[0]; double a = JsMath.Atan2(p.Y - m.Y, p.X - m.X);
                foreach (var o in new[] { 0, 0.7, -0.7, 1.3, -1.3 }) { double x = p.X + JsMath.Cos(a + o) * 3, y = p.Y + JsMath.Sin(a + o) * 3; if (!PathFind.Blocked(g.Map, x, y)) { g.MoveTo(x, y); kiteT = 3.2; return; } }
            }
            if (kiteT > 2.5) return;
            double pa = Skills.DmgOf(g.C.Sect, g.C.Branch) == "noi" ? p.St.Matk : p.St.Patk; bool big = t.Def.Boss == true || t.Elite == true, tough = t.Hp > pa * 2.2;
            // Lượt 1: tăng sức, gọi thú, hồi máu (chiêu mở muộn trước). Lượt 2: chiêu đánh có sát thương mỗi giây ước tính cao nhất,
            // tính cả số nhát (Beats), vùng nhiều nhịp (Ticks), số quái trúng, thời gian ra đòn; chỉ chọn khi hơn đòn thường.
            // Chiêu niệm lâu (trên 3 giây) chỉ dùng khi đông quái hoặc gặp mục tiêu cứng, để không đứng niệm trước một con quái thường.
            SkillDef best = null; double bestScore = 0;
            // Đánh boss mà thiếu sát khí cho chiêu trấn phái: dùng Đấu hồn nếu cấu hình cho phép (BotCfg.DauHon)
            DauHon(t);
            var basic = Skills.At(ss[0], g.SkillLv(ss[0].Id));
            double basicScore = basic.Coef / Math.Max(0.3, basic.Cast);
            for (int i = ss.Count - 1; i >= 1; i--)
            {
                var s0 = ss[i]; if (s0.Kind == "passive" || (f.Skills.TryGet(s0.Id, out var on) && on == false) || g.CanCast(s0.Id) != "ok") continue;
                var s = Skills.At(s0, g.SkillLv(s0.Id));
                // Chiêu trấn phái (SkillDef.Sk): chỉ tung theo luật sát khí (SkOk); quanh thân, tăng sức đếm quái quanh người, chiêu khác quanh mục tiêu
                if (s.Sk > 0 && !SkOk(s, s.Kind == "nova" || s.Kind == "buff" ? near(p.X, p.Y, Math.Max(1, s.Radius)) : near(t.X, t.Y, Math.Max(1.2, s.Radius)), big)) continue;
                if (s.Kind == "buff" && s.Dance) continue; // ngưng múa (Đoạn Vân Quyết): auto không tự dừng điệu đang múa
                // Tăng sức tan khi đi hay đánh (Buff.AtkDel, MoveDel: Độ Nguyên Quyết) chỉ để người chơi tự dùng lúc nghỉ, auto không bật giữa trận
                if (s.Kind == "buff" && (s.Buff?.AtkDel == true || s.Buff?.MoveDel == true)) continue;
                if (s.Kind == "buff") { if ((at.Count > 0 || d < 6) && !p.Buffs.Exists(b => b.Id == s.Id)) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "summon") { if (g.Pets.Count == 0 && d < 8) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "heal") { if (p.Hp < p.St.HpMax * 0.72) { g.Use(s.Id); return; } continue; }
                // Bẫy (Đường Môn): đặt quanh chân khi đang bị đánh hoặc quái đã tới gần, chưa đủ số bẫy tối đa của chiêu
                if (s.Trap) { if ((at.Count > 0 || d < 3) && g.TrapsOf(s.Id) < Math.Round(s.Count ?? 1)) { g.Use(s.Id); return; } continue; }
                if (s.Kind == "dash" && s.Coef <= 0) continue;
                int n = s.Kind == "nova" ? near(p.X, p.Y, Math.Max(1, s.Radius)) : s.Single ? 1 : Math.Max(1, near(t.X, t.Y, Math.Max(0.6, s.Radius)));
                if (s.Kind == "nova" && n == 0) continue;
                // Vũ đạo: đang múa thì chỉ đổi sang điệu mạnh hơn hẳn (sát thương mỗi giây gấp 1,2), không múa lại điệu đang múa
                if (s.Dance && (s.Every ?? 0) > 0) { var cur = g.Dancing; if (cur == s.Id) continue; if (cur != null) { var cs = Skills.At(Skills.SKILL[cur], g.SkillLv(cur)); if (s.Coef / s.Every.Value <= cs.Coef / Math.Max(0.1, cs.Every ?? 1) * 1.2) continue; } }
                double hits = 1;
                if (s.Beats != null) { hits = 0; foreach (var b in s.Beats) hits += b.K; }
                // Vũ đạo kéo dài tới khi dừng: tính các nhịp trong 5 giây
                if (s.Ticks.HasValue) hits = Math.Max(hits, s.Dance ? Math.Min(s.Ticks.Value, 5 / Math.Max(0.1, s.Every ?? 1)) : s.Ticks.Value);
                if (s.Count.HasValue && s.Kind == "bolt") hits *= Math.Max(1, s.Count.Value);
                double busy = Math.Max(0.3, s.Cast);
                if (busy > 3 && n < 3 && !big && !tough) continue;
                // Hiệu ứng xấu (choáng, trói, làm chậm) có giá với mục tiêu cứng và khi đông quái
                double ctl = s.Debuff != null && (big || tough || n >= 2) ? 1.3 : 1;
                // Sát thương cộng thẳng mỗi nhát (Flat, FlatNpc với quái) quy ra hệ số theo lực đánh: chiêu sát khí JX2 đánh quái chỉ bằng
                // FlatNpc, hệ số 0 (Càn Khôn Đại Na Di), không tính thì auto không bao giờ dùng; phần theo công vũ khí (WpnK: Phần Cầm Chử Hạc
                // Quyết chỉ có phần này) cũng quy ra hệ số
                double coef = s.Coef + ((s.Flat ?? 0) + (t.Kind == "mob" ? s.FlatNpc ?? 0 : 0) + (s.WpnK ?? 0) * (p.St.WpnPMin + p.St.WpnPMax) / 2) / Math.Max(1, pa);
                double score = coef * hits * Math.Max(1, n) * ctl / busy;
                if (score > bestScore) { bestScore = score; best = s; }
            }
            if (best != null && bestScore > basicScore * 1.05)
            {
                if (best.Kind == "nova") g.Use(best.Id); else g.Attack(t.Id, best.Id);
                return;
            }
            if (g.Order == null || g.Order.Target != t.Id) g.Attack(t.Id, ss[0].Id);
        }

        /* ---------- Sát khí (Sim/Game.SatKhi.cs, Data/SatKhi.cs; chủ dự án 27/12/2026) ---------- */
        /// <summary>Đích DoField đang theo: đang đi tới boss thì giữ sát khí, không tung chiêu trấn phái với quái dọc đường</summary>
        Goal skGoal;
        /// <summary>Đích đang dẫn tới boss của map này: boss nhiệm vụ đã ra, hay săn boss tự do khi đủ sức (cùng điều kiện với Roam)</summary>
        bool ToBoss(Goal go)
        {
            var g = G; var b = g.Map.Def.Boss; if (b == null || g.Map.Boss == null || g.BossReadyIn(b.Mob) > 0) return false;
            return (go != null && go.Boss && go.Mob == b.Mob) || (!Simple && Cfg.Boss && BossOk(b.Mob, b.Lvl));
        }
        /// <summary>
        /// Có nên tung chiêu trấn phái s lúc này không: gặp boss hay tinh anh (big), đông từ SatKhi.CROWD quái trong tầm chiêu (n), sinh lực dưới
        /// SatKhi.GUARD_HP với chiêu phòng thân, hay sát khí đã đủ 10 sắp tràn. Đang đi tới boss thì giữ ô, trừ ba trường hợp đầu không kể đông quái.
        /// CanCast đã chặn khi thiếu ô
        /// </summary>
        bool SkOk(SkillDef s, int n, bool big)
        {
            if (!(s.Sk > 0)) return true;
            var g = G; var p = g.Player;
            if (big || g.Sk >= SatKhi.MAX || (SatKhi.IsGuard(s.Id) && p.Hp < p.St.HpMax * SatKhi.GUARD_HP)) return true;
            return n >= SatKhi.CROWD && !ToBoss(skGoal);
        }
        /// <summary>
        /// Đấu hồn khi đánh boss (BotCfg.DauHon, mặc định tắt vì là hàng hiếm): mục tiêu là boss, sát khí thiếu cho một lần tung chiêu trấn phái
        /// ở cấp hiện tại, có Đấu hồn trong hành trang và dùng được ở đây thì dùng một viên (lệnh công khai UseGoods)
        /// </summary>
        void DauHon(Actor t)
        {
            var g = G; if (!Cfg.DauHon || t?.Def?.Boss != true || !g.SkOn) return;
            var id = g.SkSkill; var s0 = id == null ? null : Skills.SKILL[id]; if (s0 == null || (Cfg.Skills != null && Cfg.Skills.TryGet(id, out var on) && on == false)) return;
            var s = Skills.At(s0, g.SkillLv(id)); if (!(s.Sk > 0) || g.Sk >= s.Sk) return;
            if (g.UseGoodsWhy(SatKhi.DAU_HON) == null) g.UseGoods(SatKhi.DAU_HON);
        }

        /// <summary>Đánh mãi không mất máu (bị vách che góc) thì áp sát rồi đánh lại</summary>
        bool CheckNoDamage(Actor t, double dt)
        {
            var g = G; if (Math.Abs(t.Hp - hitHp) > 0.5 || g.Player.State != "cast") { if (g.Player.State == "cast") hitT = 0; hitHp = t.Hp; return false; }
            if ((hitT += dt) < 4) return false; hitT = 0; g.MoveTo(t.X, t.Y); Paused = 1; return true;
        }

        /// <summary>
        /// Đi tìm quái khi chưa có mục tiêu. toGoal: đang đi ngang tới đích ở chỗ khác (bị đánh mà vẫn đi tiếp, Tick), thì không rẽ sang hang boss
        /// không phải đích: tới hang vẫn đang đi ngang nên không đánh, đứng chịu đòn mãi (sim 26/12/2026: đứng 21 phút ở hang Thỏ đen giữa bãi
        /// Heo rừng của Tây Tuyền Châu khi đang đi thu đồ của Côn đồ)
        /// </summary>
        void Roam(Goal go, bool toGoal = false)
        {
            var g = G; var p = g.Player; var f = Cfg; var m = g.Map;
            if (Simple)
            {
                // Hết quái trong vòng: về chỗ bật auto chờ quái mọc lại
                if (anchor != null && Dist(anchor.X, anchor.Y, p.X, p.Y) > 2.5) { Set("Về chỗ bật auto"); if (p.Path.Count == 0 && g.Order == null) g.MoveTo(anchor.X, anchor.Y); }
                else Set("Chờ quái mọc lại");
                return;
            }
            if (m.Camps.Count == 0 && go.Pt == null) { Set(go.Label); return; }
            if (go.Pt != null) { Set(go.Label); if (p.Path.Count == 0 && Dist(go.Pt.X, go.Pt.Y, p.X, p.Y) > 0.8) g.MoveTo(go.Pt.X, go.Pt.Y); return; }
            var b = m.Def.Boss;
            if (b != null && m.Boss != null && g.BossReadyIn(b.Mob) <= 0 && ((go.Boss && go.Mob == b.Mob) || (!toGoal && f.Boss && BossOk(b.Mob, b.Lvl)))) { Set("Tìm " + World.MOBS[b.Mob].Name); if (p.Path.Count == 0) g.MoveTo(m.Boss.X, m.Boss.Y); return; }
            if (roamCamp >= 0 && p.Path.Count > 0) { Set("Tới bãi " + World.MOBS[m.Camps[roamCamp].Mob].Name); return; }
            if (roamCamp >= 0) visited[roamCamp] = g.C.Clock;
            double mx = MaxLvl() + (!string.IsNullOrEmpty(go.Mob) && !go.Boss ? 1 : 0); int best = -1; double bs = -1e9; bool danger = b != null && m.Boss != null && g.BossReadyIn(b.Mob) <= 0 && !BossOk(b.Mob, b.Lvl);
            for (int i = 0; i < m.Camps.Count; i++)
            {
                var cp = m.Camps[i];
                if (!string.IsNullOrEmpty(go.Mob) && !go.Boss && cp.Mob != go.Mob) continue; if (cp.Lvl > mx && !Errand) continue;
                if (danger && Dist(cp.X, cp.Y, m.Boss.X, m.Boss.Y) < 7) continue;
                double vis = visited.TryGetValue(i, out var vt) ? vt : -999;
                int ci = i;
                double s = cp.Lvl * 2.2 - Dist(cp.X, cp.Y, p.X, p.Y) * 0.35 - (g.C.Clock - vis < 25 ? 40 : 0) + (g.Mobs.Exists(q => q.Camp == ci && q.Hp > 0) ? 0 : -60);
                if (s > bs) { bs = s; best = i; }
            }
            if (best < 0) best = 0;
            roamCamp = best; var cpb = m.Camps[best]; Set("Tới bãi " + World.MOBS[cpb.Mob].Name); g.MoveTo(cpb.X, cpb.Y);
        }
    }
}
