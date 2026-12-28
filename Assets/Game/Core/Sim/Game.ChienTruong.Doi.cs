// Chiến trường: tổ đội một Nga Mi đi theo buff (chủ dự án chốt 27/12/2026) và các số cho bảng theo dõi chiến trường trên HUD (HudChienTruong.cs).
// Server JX2 không cho tổ đội trong trận (BT_SetPlayerState gọi LeaveTeam, FORBIDENT_CREATE_TEAM); tổ đội chiến trường là yêu cầu của chủ dự án.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Lập tổ đội chiến trường: một Nga Mi (Bots.BUFFER) cấp gần người chơi nhất đứng cạnh người chơi ở hậu doanh. Thứ tự tìm (chủ dự án báo lỗi
        /// 28/12/2026 "không tìm được Nga Mi để buff", [Đ] cách sửa): Nga Mi đang online rảnh như rủ đội (PartyPool); giang hồ bật mà không ai rảnh
        /// thì một Nga Mi đang offline (không bỏ game, không trong đội bot) vào game như thường (GhLogin) rồi theo vào trận; vẫn không có thì Nga Mi
        /// của dàn tổ đội (Bots.ALL) chưa ở đội
        /// </summary>
        void BfAddBuffer()
        {
            var best = BfBufferPick();
            if (best == null) { Log("Không tìm được Nga Mi nào rảnh để theo vào trận.", "bad"); return; }
            AddAlly(best); var a = Allies[Allies.Count - 1]; ally[a.Id].BfBuff = true;
            Log(best.Name + " theo bạn vào trận, chỉ lo buff.", "good"); Rev++;
        }

        /// <summary>Nga Mi theo vào trận (BfAddBuffer); null khi cả ba nguồn đều không có ai</summary>
        BotDef BfBufferPick()
        {
            BotDef best = null; double bs = double.MaxValue;
            void consider(BotDef b) { if (b == null || b.Branch != Bots.BUFFER || InParty(b)) return; double sc = Math.Abs(BotLvl(b) - C.Lvl); if (sc < bs) { bs = sc; best = b; } }
            foreach (var b in PartyPool()) consider(b);
            if (best != null) return best;
            if (GhOn && Gh.Count > 0)
            {
                GhLive pick = null; double ps = double.MaxValue;
                foreach (var g in Gh)
                {
                    if (g.On || g.Def.Branch != Bots.BUFFER || GhAway(g, C.Epoch) || GhPartyOf(g) != null || InParty(BotDefOf(g.Def))) continue;
                    double sc = Math.Abs(g.S.Lvl - C.Lvl); if (sc < ps) { ps = sc; pick = g; }
                }
                if (pick != null) { GhLogin(pick); return BotDefOf(pick.Def); }
            }
            foreach (var b in Bots.ALL) consider(b);
            return best;
        }

        /// <summary>Một nhịp của Nga Mi đi theo buff: dịch chuyển khi bị bỏ quá xa, buff khi có người cần (BufferPick), còn lại đứng cạnh người chơi</summary>
        void BfBufferTick(Actor a, AllyState s, double dt)
        {
            var p = Player;
            if (Dead) { if (a.State == "move") { a.State = "idle"; a.Path = new List<Pt>(); } return; }
            if (Dist(a.X, a.Y, p.X, p.Y) > Bots.TELEPORT)
            {
                var at = PathFind.NearestFree(Map, new Pt(p.X + 1, p.Y - 1)) ?? new Pt(p.X, p.Y);
                a.X = a.Px = at.X; a.Y = a.Py = at.Y; a.Path = new List<Pt>(); a.State = "idle"; return;
            }
            var bf = s.Think <= 0 ? BufferPick(a, s) : null;
            if (bf != null)
            {
                a.Path = new List<Pt>(); s.Cds[bf.Id] = bf.Cd * (1 - a.St.Cdr); a.Mp = Math.Max(0, a.Mp - bf.Mp);
                a.State = "cast"; a.StateT = 0; a.CastDur = CastDur(a, bf); a.CastId = bf.Id;
                s.Pend = bf; s.PendT = a.Id; s.PendX = a.X; s.PendY = a.Y; s.CastN++; s.CastId = bf.Id;
                return;
            }
            double ang = s.Slot * 0.9 + 2.2, fx = p.X + JsMath.Cos(ang) * Bots.FOLLOW_NEAR, fy = p.Y + JsMath.Sin(ang) * Bots.FOLLOW_NEAR;
            if (Dist(a.X, a.Y, p.X, p.Y) > Bots.FOLLOW_FAR || (a.Path.Count > 0 && Dist(a.X, a.Y, fx, fy) > 0.4)) Chase(a, fx, fy, 0.3, dt);
            else if (a.State == "move") a.State = "idle";
        }

        /// <summary>Đồng đội này là Nga Mi đi theo buff của tổ đội chiến trường</summary>
        public bool IsBfBuffer(Actor a) => Bf != null && a != null && ally.TryGetValue(a.Id, out var s) && s.BfBuff;

        /// <summary>Tổ đội chiến trường của người chơi (Nga Mi đi theo buff), cho khung tổ đội trên HUD; rỗng khi không lập</summary>
        public List<Actor> BfParty() { var l = new List<Actor>(); if (Bf != null) foreach (var a in Allies) if (IsBfBuffer(a) || Bf.Qhc != null) l.Add(a); return l; }

        /// <summary>Giây còn lại của giai đoạn đang chạy (chuẩn bị hay giao chiến)</summary>
        public double BfLeft() => Bf == null ? 0 : Math.Max(0, (Bf.Phase == "ready" ? BfReadyT : BfFightT) - Bf.T);

        /// <summary>Hạng điểm cá nhân của người chơi trong trận (1 là cao nhất, mọi người của hai phe), n là số người trong trận</summary>
        public int BfRank(out int n)
        {
            n = 1 + bfFoes.Count; foreach (var a in Allies) if (!IsBfBuffer(a)) n++;
            int r = 1; if (Bf == null) return r;
            foreach (var kv in Bf.BotPts) if (kv.Value > Bf.Pts) r++;
            return r;
        }

        /// <summary>
        /// Thôn giữa lúc này: 0 trống, 1 phe ta giữ (chỉ người phe ta trong BfAi.HOLD_R ô quanh tâm thôn), 2 phe địch giữ, 3 đang tranh chấp;
        /// ours, theirs là số người mỗi phe đứng trong đó
        /// </summary>
        public int BfMidState(out int ours, out int theirs)
        {
            ours = 0; theirs = 0; if (Bf == null) return 0;
            var mid = ChienTruong.MID; var p = Player;
            if (!Dead && Dist(p.X, p.Y, mid.X, mid.Y) < BfAi.HOLD_R) ours++;
            foreach (var o in Allies) if (o.Hp > 0 && Dist(o.X, o.Y, mid.X, mid.Y) < BfAi.HOLD_R) ours++;
            foreach (var o in bfFoes) if (o.Hp > 0 && Dist(o.X, o.Y, mid.X, mid.Y) < BfAi.HOLD_R) theirs++;
            return ours == 0 && theirs == 0 ? 0 : theirs == 0 ? 1 : ours == 0 ? 2 : 3;
        }
    }
}
