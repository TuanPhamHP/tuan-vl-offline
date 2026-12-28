// Chiêu lướt có sát thương của người chơi ảo khi đánh quái (chủ dự án báo 28/12/2026 bot Dương Gia "không dùng được các chiêu khác": Bôn Lang
// Thương jx724, Đảo Hải Thương jx729 bị bộ chọn chiêu đánh quái bỏ qua, trong khi auto của người chơi vẫn dùng). Dùng chung cho mọi bộ chọn
// chiêu đánh quái của bot (bot giang hồ PcPick, đồng đội AllyPick, bot chiến trường không não BfFoePick):
//   1. Lọc: BotDashOk(a, sk, t, dist) như auto của người chơi (lướt không sát thương, không hiệu ứng thì bỏ), thêm điều kiện mục tiêu trong
//      tầm chiêu, không bị định thân, đường thẳng tới mục tiêu thoáng (không lướt xuyên tường).
//   2. Bắt đầu ra đòn: BotDashBegin(a, sk, t). Xung kích (SkillDef.Rush) lao tới từ đầu đòn như RushStep của người chơi, tới mốc Impact thì
//      hết quãng, dừng cách mục tiêu 1 ô hay khi chạm mục tiêu, gặp ô chặn thì dừng; phần di chuyển chạy trong TickBotRush mỗi nhịp (Game.Tick).
//   3. Phát chiêu: AllyResolve (phe người chơi, case "dash") đánh như người chơi: đầu sói bay thẳng (SkillDef.Shot) hay đánh quanh chỗ tới; lướt
//      thường (không Rush) thì tới cách mục tiêu 1 ô lúc phát nếu đường thẳng thoáng. Bot phe địch phát qua FoeResolve (đã có case "dash").
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Một cú xung kích đang lao của bot: hướng, quãng còn lại, tốc độ (ô mỗi giây), mục tiêu</summary>
        sealed class BotRushRun { public double Rx, Ry, Left, V, T; }
        readonly Dictionary<double, BotRushRun> botRush = new Dictionary<double, BotRushRun>();
        readonly List<double> botRushDone = new List<double>();

        /// <summary>
        /// Bot dùng được chiêu sk lên mục tiêu t (cách dist ô) không, xét riêng chiêu lướt: chiêu không phải lướt luôn true. Lướt không sát thương,
        /// không hiệu ứng xấu thì bỏ như auto của người chơi; còn lại cần mục tiêu trong tầm chiêu, không bị định thân, đường thẳng thoáng
        /// </summary>
        public bool BotDashOk(Actor a, SkillDef sk, Actor t, double dist)
        {
            if (sk.Kind != "dash") return true;
            if (!(sk.Coef > 0) && sk.Debuff == null) return false;
            if (t == null || HasRoot(a) || dist > sk.Range + t.R) return false;
            return ClearLine(a.X, a.Y, t.X, t.Y, 0.3);
        }

        /// <summary>
        /// Bot vừa bắt đầu ra chiêu sk nhắm t (đã đặt a.State = "cast", a.CastDur): xung kích thì lao tới cách t 1 ô, không quá tầm chiêu, tới mốc
        /// Impact thì hết quãng (như người chơi); chiêu khác thì thôi. Phần di chuyển chạy trong TickBotRush
        /// </summary>
        public void BotDashBegin(Actor a, SkillDef sk, Actor t)
        {
            botRush.Remove(a.Id);
            if (sk.Kind != "dash" || !sk.Rush || t == null) return;
            double dx = t.X - a.X, dy = t.Y - a.Y, d = JsMath.Hypot(dx, dy); if (d < 1e-6) return;
            double go = Math.Min(sk.Range, Math.Max(0, d - 1)); a.Dir = JsMath.Atan2(dy, dx); if (go <= 0.05) return;
            botRush[a.Id] = new BotRushRun { Rx = dx / d, Ry = dy / d, Left = go, V = go / Math.Max(0.05, a.CastDur * (sk.Impact ?? 0.45)), T = t.Id };
        }

        /// <summary>Mỗi nhịp: bot đang xung kích lao tiếp theo hướng đã định; hết quãng, chạm mục tiêu, gặp ô chặn, thôi ra đòn thì dừng</summary>
        void TickBotRush(double dt)
        {
            if (botRush.Count == 0) return;
            botRushDone.Clear();
            foreach (var kv in botRush)
            {
                var a = Actor(kv.Key); var r = kv.Value;
                if (a == null || a.Hp <= 0 || a.State != "cast") { botRushDone.Add(kv.Key); continue; }
                double step = Math.Min(r.Left, r.V * dt), nx = a.X + r.Rx * step, ny = a.Y + r.Ry * step;
                if (Blocked(nx, ny)) { botRushDone.Add(kv.Key); continue; }
                a.Moved += step; a.X = nx; a.Y = ny; r.Left -= step;
                var t = Actor(r.T);
                if (r.Left <= 1e-6 || (t != null && t.Hp > 0 && JsMath.Hypot(t.X - a.X, t.Y - a.Y) < t.R + Skills.RUSH_HIT)) botRushDone.Add(kv.Key);
            }
            foreach (var id in botRushDone) botRush.Remove(id);
        }

        /// <summary>
        /// Phát chiêu lướt của bot phe người chơi (AllyResolve): lướt thường tới cách mục tiêu 1 ô nếu đường thẳng thoáng (xung kích đã lao trong lúc
        /// ra đòn); rồi đầu sói bay thẳng phía trước (SkillDef.Shot, xuyên tối đa Count con) hay đánh quanh chỗ tới
        /// </summary>
        void BotDashHit(Actor a, SkillDef sd, double co, Actor t, double tx, double ty)
        {
            if (!sd.Rush && t != null)
            {
                double d = JsMath.Hypot(tx - a.X, ty - a.Y), k = d > 1e-6 ? Math.Max(0, d - 1) / d : 0, nx = a.X + (tx - a.X) * k, ny = a.Y + (ty - a.Y) * k;
                if (!Blocked(nx, ny) && ClearLine(a.X, a.Y, nx, ny, 0.2)) { a.Moved += d * k; a.X = nx; a.Y = ny; }
            }
            if (t != null) a.Dir = JsMath.Atan2(t.Y - a.Y, t.X - a.X);
            if (Tr(sd.Shot))
            {
                double an = a.Dir;
                Projs.Add(new Projectile { Id = nid++, X = a.X, Y = a.Y, Vx = JsMath.Cos(an) * Skills.SHOT_V, Vy = JsMath.Sin(an) * Skills.SHOT_V, Left = sd.Shot.Value, Owner = a.Id, Skill = sd, Coef = co, Pierce = true, Max = (int)Math.Round(sd.Count ?? 0), Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = true, R = sd.Radius * Skills.PROJ_HIT_K, Push = sd.Push ?? 0 });
                return;
            }
            double cx = sd.Rush ? a.X : tx, cy = sd.Rush ? a.Y : ty;
            Emit(new FxEvent { Fx = sd.Fx, X = cx, Y = cy, Dir = a.Dir, R = sd.Radius, Color = sd.Color, Skill = sd.Id });
            if (!(co > 0) && sd.Debuff == null) return;
            foreach (var m in Mobs.FindAll(x => x.Hp > 0 && x.Kind != "pc" && JsMath.Hypot(x.X - cx, x.Y - cy) < sd.Radius + x.R)) { Hit(a, m, co, sd); PushPull(a, m, sd); }
        }
    }
}
