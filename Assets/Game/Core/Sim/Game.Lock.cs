// Khóa mục tiêu (nút Khóa, phím Tab trên HUD; docs/thiet-ke/giao-dien/hud.md mục nút Khóa, chủ dự án chốt 29/12/2026): chỉ chọn và nhắm,
// không đi, không đánh. Chiêu cần mục tiêu nhắm vào mục tiêu khóa, auto bám mục tiêu khóa tới khi nó chết, ra xa hay người chơi bỏ khóa.
// Mục tiêu khóa là state công khai của Game, không lưu save.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Tầm chọn mục tiêu của nút Khóa, phím Tab (ô), giữ như bản xoay vòng cũ</summary>
        public const double LOCK_PICK = 9;
        /// <summary>Mục tiêu khóa ra xa người chơi quá chừng này ô thì bỏ khóa, auto thôi bám [Đ]</summary>
        public const double LOCK_FAR = 15;

        /// <summary>Id mục tiêu đang khóa (một actor trong Mobs), 0 là không khóa. Không lưu save</summary>
        public double LockTarget { get; private set; }

        /// <summary>Mục tiêu đang khóa nếu còn sống trong Mobs, null là không khóa</summary>
        public Actor Locked
        {
            get
            {
                if (LockTarget == 0) return null;
                foreach (var m in Mobs) if (m.Id == LockTarget) return m.Hp > 0 ? m : null;
                return null;
            }
        }

        /// <summary>Khóa một mục tiêu còn sống trong Mobs, trong LOCK_FAR ô: chỉ chọn, không đi, không đánh. false là không khóa được</summary>
        public bool LockOn(double id)
        {
            var p = Player;
            foreach (var m in Mobs)
            {
                if (m.Id != id) continue;
                if (m.Hp <= 0 || Dist(m.X, m.Y, p.X, p.Y) > LOCK_FAR) return false;
                LockTarget = id; return true;
            }
            return false;
        }

        /// <summary>Bỏ khóa mục tiêu</summary>
        public void LockOff() => LockTarget = 0;

        /// <summary>
        /// Nút Khóa, phím Tab: mục tiêu còn sống trong LOCK_PICK ô xếp gần tới xa, khóa con kế sau con đang khóa (hết vòng thì quay về con gần
        /// nhất), không đi, không đánh. Không còn ai trong tầm thì bỏ khóa; trong tầm chỉ còn đúng con đang khóa thì bấm lại là bỏ khóa [Đ].
        /// Trả id đang khóa sau lệnh, 0 là đã bỏ khóa
        /// </summary>
        public double LockNext()
        {
            var p = Player; var l = new List<Actor>();
            foreach (var m in Mobs) if (m.Hp > 0 && Dist(m.X, m.Y, p.X, p.Y) < LOCK_PICK) l.Add(m);
            if (l.Count == 0 || (l.Count == 1 && l[0].Id == LockTarget)) { LockOff(); return 0; }
            l.Sort((a, b) => { int k = Dist(a.X, a.Y, p.X, p.Y).CompareTo(Dist(b.X, b.Y, p.X, p.Y)); return k != 0 ? k : a.Id.CompareTo(b.Id); });
            int i = l.FindIndex(m => m.Id == LockTarget);
            LockTarget = l[(i + 1) % l.Count].Id; return LockTarget;
        }

        /// <summary>
        /// Mục tiêu cho chiêu cần mục tiêu khi người chơi không chỉ định con nào: mục tiêu đang khóa, rồi con dưới con trỏ (hover), con đang
        /// đánh, cuối cùng con gần nhất; null là không có ai
        /// </summary>
        public Actor AimTarget(double hover = 0)
        {
            var t = Locked; if (t != null) return t;
            double cur = hover != 0 ? hover : Order != null ? Order.Target : 0;
            if (cur != 0) foreach (var m in Mobs) if (m.Id == cur && m.Hp > 0) return m;
            return NearestMob();
        }

        /// <summary>
        /// Cài đặt "Tự chọn mục tiêu trong tầm chiêu" đang bật (chủ dự án chốt 02/01/2027): mục tiêu đang khóa (ở đâu cũng được), rồi con dưới
        /// con trỏ (hover), rồi con đang đánh hay con gần nhất trong tầm chiêu sd, thấy được, tức là quay người đánh luôn không phải chạy tới.
        /// null là không có ai, khi đó chiêu tung theo hướng mặt
        /// </summary>
        public Actor AimInRange(SkillDef sd, double hover = 0)
        {
            var t = Locked; if (t != null) return t;
            if (hover != 0) foreach (var m in Mobs) if (m.Id == hover && m.Hp > 0) return m;
            var p = Player; double rg = CastRange(sd);
            bool near(Actor m) => m.Hp > 0 && m.Returning != true && !IsProp(m) && Dist(p.X, p.Y, m.X, m.Y) - m.R * 0.6 <= rg && ClearLine(p.X, p.Y, m.X, m.Y, 0.05);
            if (Order != null) foreach (var m in Mobs) if (m.Id == Order.Target && near(m)) return m;
            Actor best = null; double bd = double.MaxValue;
            foreach (var m in Mobs) { if (!near(m)) continue; double d = Dist(p.X, p.Y, m.X, m.Y); if (d < bd) { bd = d; best = m; } }
            return best;
        }

        /// <summary>Mỗi nhịp: mục tiêu khóa chết, biến mất (đổi map, bị dọn) hay ra xa quá LOCK_FAR ô thì bỏ khóa</summary>
        void TickLock()
        {
            if (LockTarget == 0) return;
            var m = Locked; var p = Player;
            if (m == null || Dist(m.X, m.Y, p.X, p.Y) > LOCK_FAR) LockTarget = 0;
        }
    }
}
