// Boss thế giới (Data/WorldBoss.cs, docs/thiet-ke/boss-the-gioi.md; chủ dự án chốt 25/12/2026): mỗi ngày hai đợt 14 giờ 30 và 21 giờ 30
// theo giờ thật GMT+7 (c.Epoch), mỗi đợt 20 phút, chọn boss và chỗ ra theo hạt giống năm-tháng-ngày-giờ. Chỉ chạy khi WbOn (App bật; sim
// và test để tắt nên chuỗi ngẫu nhiên, mốc sim không đổi). Không lưu trạng thái đợt: đợt đã xong (bị hạ, chạy thoát) ghi khóa đợt ở
// c.Mats[WB_DONE] để mở lại game giữa đợt thì boss không ra lại. Lúc vắng mặt (chạy bù, Away) chỉ có tin báo, gom lại báo khi người chơi
// quay về, và boss không có thân trên map.
// Boss chỉ có thân (quái trong Mobs) khi người chơi đứng ở map của boss; rời map thì giữ máu đã mất, quay lại thì dựng lại. Chỉ số tuyệt đối
// của server thay số MkMob tính theo cấp. AI phản công bị động (MobDef.Aggro 0): chỉ đánh lại kẻ đánh mình, không về chỗ cũ (về chỗ thì hồi
// 25% máu mỗi giây, xóa công cả trận). Sổ sát thương ghi theo người đánh, gộp theo đội; thưởng ba lớp làm ở vòng B4.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Một đợt boss thế giới đang chạy (không lưu)</summary>
    public sealed class WbState
    {
        /// <summary>Khóa đợt (WorldBoss.SlotKey), mốc bắt đầu và hết giờ (ms UTC theo c.Epoch)</summary>
        public double Key, Start, End;
        public WbBoss Boss; public int BossIdx, PosIdx;
        /// <summary>Chỗ ra (ô sim của map boss)</summary>
        public double X, Y;
        /// <summary>"live" đang ở map, "dead" đã bị hạ, "gone" đã chạy thoát</summary>
        public string Status = "live";
        /// <summary>Đợt bắt đầu lúc người chơi vắng mặt (chạy bù)</summary>
        public bool AwayStart;
        /// <summary>Sinh lực còn (giữ khi boss không có thân), id quái trên map hiện tại (0 là chưa có thân)</summary>
        public double Hp = WorldBoss.HP, ActorId;
        /// <summary>Sổ sát thương theo người đánh (khóa WbWho: "p" người chơi gộp thú gọi ra, "al:&lt;tên&gt;" đồng đội, "gh:&lt;tên&gt;" giang hồ)</summary>
        public readonly Dictionary<string, WbHit> Hits = new Dictionary<string, WbHit>();
        /// <summary>Id người đánh trúng gần nhất (đòn kết liễu khi không biết nguồn)</summary>
        public double LastSrc;
        /// <summary>Tên người ra đòn cuối và đội của người đó ("pl" đội người chơi, "gh:&lt;tên&gt;" người chơi ảo); null khi chưa bị hạ</summary>
        public string Killer, KillerTeam;
    }

    /// <summary>Một dòng sổ sát thương: tên người đánh, đội, tổng sát thương</summary>
    public sealed class WbHit { public string Name, Team; public double Dmg; }

    public partial class Game
    {
        /// <summary>Bật sự kiện boss thế giới (Runtime/App bật; sim, test để tắt)</summary>
        public bool WbOn;
        /// <summary>Đợt boss thế giới đang chạy hay vừa xong trong khung 20 phút; null khi ngoài khung giờ hoặc sự kiện tắt</summary>
        public WbState Wb;
        /// <summary>Khóa c.Mats: khóa đợt (WorldBoss.SlotKey) của đợt gần nhất đã xong (bị hạ hay chạy thoát)</summary>
        public const string WB_DONE = "wb_xong";
        /// <summary>Đội của người chơi trong sổ sát thương (người chơi, đồng đội bot, thú gọi ra)</summary>
        public const string WB_TEAM = "pl";
        /// <summary>Tin xảy ra lúc vắng mặt, báo một lượt khi người chơi quay về</summary>
        readonly List<string> wbAwayNews = new List<string>();

        /// <summary>Giây còn lại của đợt đang chạy (0 khi không có boss còn sống)</summary>
        public double WbLeft => Wb == null || Wb.Status != "live" ? 0 : Math.Max(0, (Wb.End - C.Epoch) / 1000);
        /// <summary>Quái này là thân boss thế giới đang đứng ở map</summary>
        public bool IsWb(Actor m) => Wb != null && m != null && Wb.ActorId != 0 && m.Id == Wb.ActorId;
        /// <summary>Thân boss thế giới ở map hiện tại (kể cả vừa gục); null khi không có</summary>
        public Actor WbBody() { if (Wb == null || Wb.ActorId == 0) return null; foreach (var m in Mobs) if (m.Id == Wb.ActorId) return m; return null; }
        /// <summary>Người chơi đã gây sát thương lên boss của đợt này (điều kiện mở hộp, rương của server; thú gọi ra tính cho người chơi)</summary>
        public bool WbJoined => Wb != null && Wb.Hits.TryGetValue("p", out var h) && h.Dmg > 0;
        /// <summary>Tổng sát thương của một đội trong sổ (WB_TEAM là đội người chơi)</summary>
        public double WbTeamDmg(string team) { double s = 0; if (Wb != null) foreach (var kv in Wb.Hits) if (kv.Value.Team == team) s += kv.Value.Dmg; return s; }

        /// <summary>Mỗi nhịp khi WbOn: mở đợt mới đúng giờ, giữ thân boss theo map người chơi, chạy thoát khi hết 20 phút</summary>
        void TickWb(double dt)
        {
            var c = C;
            if (!Away && wbAwayNews.Count > 0) { foreach (var s in wbAwayNews) Log("Lúc bạn vắng mặt: " + s, "ht"); wbAwayNews.Clear(); }
            if (Wb != null && Wb.Status == "live" && c.Epoch >= Wb.End) WbEscape();
            int slot = WorldBoss.SlotAt(c.Epoch, out double start);
            if (Wb != null && (slot < 0 || start != Wb.Start)) Wb = null;
            if (slot >= 0 && Wb == null)
            {
                double key = WorldBoss.SlotKey(Economy.DayOf(start), slot);
                // Đợt đã xong (mở lại game giữa đợt sau khi boss bị hạ hay chạy thoát) thì không ra lại
                if (c.Mats[WB_DONE] >= key) return;
                var (bi, pi) = WorldBoss.Pick(WorldBoss.Seed(start));
                var b = WorldBoss.BOSSES[bi];
                Wb = new WbState { Key = key, Start = start, End = start + WorldBoss.LIFE * 1000, Boss = b, BossIdx = bi, PosIdx = pi, X = b.Pos[pi * 2], Y = b.Pos[pi * 2 + 1], AwayStart = Away };
                WbNews(WorldBoss.SayAppear(b));
                if (!Away) Log(b.Info, "ht");
                Rev++;
            }
            var w = Wb; if (w == null || w.Status != "live") return;
            var body = WbBody();
            if (w.ActorId != 0 && body == null) w.ActorId = 0;   // đổi map: Mobs đã dựng lại, thân cũ không còn
            if (body != null)
            {
                // Gục mà chưa qua ApplyDamage (bị gán máu 0 trực tiếp): kết đợt với người đánh gần nhất
                if (body.Hp <= 0) { if (body.State != "dead") WbDie(body, w.LastSrc); return; }
                // Vắng mặt (chạy bù) hay đang ở lôi đài, phó bản, chiến trường, Thử võ công: boss không có thân, giữ máu
                if (!WbCanShow()) { WbHide(body); return; }
                w.Hp = body.Hp;
                // Không về chỗ cũ: mốc nhà đi theo thân, người chơi gục thì thôi đuổi mà không hồi máu
                if (body.Returning == true) { body.Returning = false; body.Target = 0; body.Path.Clear(); }
                if (Dist(body.X, body.Y, body.Home.X, body.Home.Y) > 6) body.Home = new Pt(body.X, body.Y);
                return;
            }
            if (Map.Def.Id == w.Boss.Map && WbCanShow()) WbSpawn();
        }

        /// <summary>Boss có thân được không: người chơi có mặt, không ở lôi đài, phó bản, chiến trường, Thử võ công</summary>
        bool WbCanShow() => !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Wb != null && Map.Def.Id == Wb.Boss.Map;

        /// <summary>Dựng thân boss ở chỗ ra với chỉ số tuyệt đối của server, máu còn lại của đợt</summary>
        Actor WbSpawn()
        {
            var w = Wb; var b = w.Boss;
            var at = PathFind.NearestFree(Map, new Pt(w.X, w.Y)) ?? new Pt(w.X, w.Y);
            var m = MkMob(b.Mob, WorldBoss.LVL, at.X, at.Y, false, false);
            var st = m.St;
            st.HpMax = WorldBoss.HP; st.PatkMin = st.MatkMin = WorldBoss.ATK_MIN; st.PatkMax = st.MatkMax = WorldBoss.ATK_MAX;
            st.Patk = st.Matk = (WorldBoss.ATK_MIN + WorldBoss.ATK_MAX) / 2;
            st.Pdef = st.Mdef = WorldBoss.DEF; st.PdefP = st.MdefP = WorldBoss.DEF_P; st.DodgeR = WorldBoss.DODGE; st.AccR = WorldBoss.ACC;
            m.Hp = Math.Max(1, Math.Min(w.Hp, st.HpMax));
            w.ActorId = m.Id; Rev++;
            return m;
        }

        /// <summary>Bỏ thân boss khỏi map (giữ máu ở đợt); lệnh đánh đang nhắm boss thì thôi</summary>
        void WbHide(Actor body)
        {
            if (body == null) return;
            Wb.Hp = Math.Max(1, body.Hp); Mobs.Remove(body); Wb.ActorId = 0;
            if (Order != null && Order.Target == body.Id) Order = null;
            Rev++;
        }

        /// <summary>Ai đánh: khóa trong sổ, tên, đội; null khi không rõ (môi trường, quái khác)</summary>
        string WbWho(double src, out string name, out string team)
        {
            name = null; team = null;
            if (src == Player.Id) { name = C.Name; team = WB_TEAM; return "p"; }
            // Thú gọi ra của người chơi tính vào người chơi
            foreach (var pet in Pets) if (pet.Id == src) { name = C.Name; team = WB_TEAM; return "p"; }
            foreach (var a in Allies) if (a.Id == src) { name = a.Name; team = WB_TEAM; return "al:" + a.Name; }
            var pc = PcOf(src); if (pc != null) { name = pc.Name; team = "gh:" + pc.Name; return team; }
            return null;
        }

        /// <summary>Ghi một đòn trúng thân boss vào sổ (ApplyDamage gọi sau khi trừ máu)</summary>
        void WbNote(Actor a, double v, double src)
        {
            var w = Wb; if (w == null || w.Status != "live") return;
            w.Hp = Math.Max(0, a.Hp); w.LastSrc = src;
            var k = WbWho(src, out string name, out string team); if (k == null) return;
            if (!w.Hits.TryGetValue(k, out var h)) w.Hits[k] = h = new WbHit { Name = name, Team = team };
            h.Dmg += v;
        }

        /// <summary>Boss bị hạ: không kinh nghiệm, không rơi đồ; ghi đợt đã xong, báo toàn server. Thưởng ba lớp ở vòng B4</summary>
        void WbDie(Actor a, double src)
        {
            var w = Wb; if (w == null || w.Status != "live") return;
            a.Hp = 0; a.State = "dead"; a.StateT = 0; a.Buffs = new List<Buff>(); a.Path = new List<Pt>(); a.Target = 0;
            if (WbWho(src, out string name, out string team) == null) WbWho(w.LastSrc, out name, out team);
            w.Status = "dead"; w.Hp = 0; w.Killer = name ?? "hào kiệt giang hồ"; w.KillerTeam = team;
            C.Mats[WB_DONE] = Math.Max(C.Mats[WB_DONE], w.Key);
            WbNews(WorldBoss.SayKilled(w.Boss, w.Killer));
            Rev++;
        }

        /// <summary>Hết 20 phút mà boss còn sống: chạy thoát, không ai có thưởng</summary>
        void WbEscape()
        {
            var w = Wb; if (w == null || w.Status != "live") return;
            var body = WbBody(); if (body != null) WbHide(body);
            w.Status = "gone"; C.Mats[WB_DONE] = Math.Max(C.Mats[WB_DONE], w.Key);
            WbNews(WorldBoss.SayEscape(w.Boss));
            Rev++;
        }

        /// <summary>Tin hệ thống của boss thế giới (kênh Hệ thống); lúc vắng mặt thì gom lại</summary>
        void WbNews(string text)
        {
            if (Away) { wbAwayNews.Add(text); return; }
            Log(text, "ht");
        }
    }
}
