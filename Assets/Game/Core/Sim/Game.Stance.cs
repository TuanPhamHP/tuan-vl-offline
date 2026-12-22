using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Thế đứng của Kỳ Môn Thuẫn (Dương Gia Cung, chủ dự án chốt 22/12/2026): suốt thế đứng người chơi mang khiên chặn mọi đòn bay của địch
    /// (Buff.Block) và cứ SkillDef.Volley giây lại bắn thêm một loạt như lúc bấm, nhắm kẻ địch gần nhất trong tầm, không có ai thì bắn
    /// theo hướng đang quay mặt. Hết thế đứng, trọng thương hay đổi map thì thôi bắn; dính choáng thì bỏ loạt tới lượt.
    /// </summary>
    public partial class Game
    {
        /// <summary>Khoảng cộng thêm vào bán kính người khi xét đạn chạm khiên (khiên rộng hơn thân)</summary>
        const double BLOCK_R = 0.35;
        SkillDef volSd; double volCo, volNext; int volLeft;

        /// <summary>Bắt đầu đếm loạt: thế đứng Dur giây có Dur / Volley loạt, kể cả loạt lúc bấm</summary>
        void StartVolley(SkillDef sd, double co)
        {
            volSd = sd; volCo = co; volNext = sd.Volley.Value;
            volLeft = (int)System.Math.Round((sd.Buff?.Dur ?? 0) / sd.Volley.Value) - 1;
        }

        void TickVolley(double dt)
        {
            var sd = volSd; if (sd == null) return; var p = Player;
            if (p.Hp <= 0 || volLeft <= 0 || !p.Buffs.Exists(b => b.Id == sd.Id)) { volSd = null; return; }
            volNext -= dt; if (volNext > 0) return;
            volNext += sd.Volley.Value; volLeft--;
            if (HasStun(p)) return;
            Actor t = null; double bd = sd.Range + 1;
            foreach (var m in Mobs) { if (m.Hp <= 0) continue; double d = Dist(m.X, m.Y, p.X, p.Y); if (d < bd) { bd = d; t = m; } }
            double tx = t?.X ?? p.X + JsMath.Cos(p.Dir), ty = t?.Y ?? p.Y + JsMath.Sin(p.Dir);
            if (t != null) p.Dir = JsMath.Atan2(ty - p.Y, tx - p.X);
            FireBolts(p, sd, volCo, tx, ty);
        }

        /// <summary>Đạn của địch chạm khiên chặn đòn bay của người chơi thì tan (Kỳ Môn Thuẫn)</summary>
        bool Blocks(Projectile q, Actor p)
        {
            if (p.Hp <= 0 || JsMath.Hypot(p.X - q.X, p.Y - q.Y) > q.R + p.R + BLOCK_R) return false;
            foreach (var b in p.Buffs)
                if (b.Block == true) { Emit(new ResistEvent { X = p.X, Y = p.Y, Id = p.Id, Skill = b.Id, Block = true }); return true; }
            return false;
        }
    }
}
