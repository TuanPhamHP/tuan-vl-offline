// Linh Điêu của Thúy Yên Linh Nữ: thú nuôi thật đi theo người, tự đánh quái, các chiêu tiếng tiêu ra lệnh cho nó lao vào đánh
// (SkillDef.PetFrom). Chủ dự án chốt làm thú nuôi thật ngày 22/12/2026; số liệu ở Skills.PET_*.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        double petWait;

        /// <summary>Linh Điêu đang sống của người chơi; null khi không có</summary>
        public Actor LinhDieu { get { foreach (var a in Pets) if (a.Name == Skills.PET_NAME && a.Hp > 0) return a; return null; } }

        /// <summary>Có Linh Điêu không: Linh Nữ (nhánh có PET_SKILL) đã học Nuôi Tiểu Điêu</summary>
        bool HasPetSkill => Tr(C.Skills[Skills.PET_SKILL]) && Skills.InUse(Skills.SKILL[Skills.PET_SKILL], C.Sect, C.Branch);

        /// <summary>Gọi Linh Điêu ra cạnh người chơi khi chưa có (vào map, vừa học, chết đủ PET_RESPAWN giây); mỗi nhịp</summary>
        void TickLinhDieu(double dt)
        {
            var p = Player;
            if (!HasPetSkill) { if (Pets.RemoveAll(a => a.Name == Skills.PET_NAME) > 0) Rev++; return; }
            // Điêu còn trong danh sách (kể cả vừa hết máu, chờ dọn ở cuối nhịp rồi PetDied hẹn giờ) thì chưa gọi con mới
            if (p.State == "dead" || Channel != null || Pets.Exists(a => a.Name == Skills.PET_NAME)) return;
            // Vừa vào map hoặc vừa học thì gọi ra ngay; chết thì chờ PET_RESPAWN giây (PetDied đặt petWait)
            if (petWait > 0) { petWait -= dt; return; }
            var s = PathFind.NearestFree(Map, new Pt(p.X + JsMath.Cos(p.Dir + 2.4), p.Y + JsMath.Sin(p.Dir + 2.4)));
            double sx = s?.X ?? p.X, sy = s?.Y ?? p.Y;
            var st = CloneStats(p.St); double atk = Math.Max(p.St.Patk, p.St.Matk) * Skills.PET_ATK;
            st.Patk = atk; st.Matk = atk; st.HpMax = Math.Round(p.St.HpMax * Skills.PET_HP); st.Speed = p.St.Speed * Skills.PET_SPEED; st.Leech = 0; st.MpMax = 0;
            Pets.Add(new Actor { Id = nid++, Kind = "pet", Name = Skills.PET_NAME, Lvl = p.Lvl, X = sx, Y = sy, Px = sx, Py = sy, Dir = p.Dir, R = 0.25, Hp = st.HpMax, Mp = 0, St = st, Buffs = new List<Buff>(), State = "idle", StateT = 0, Path = new List<Pt>(), Life = double.PositiveInfinity,
                Look = new Look { Body = "beast", Model = Jx2Npcs.PET_LINHDIEU, Scale = Skills.PET_SCALE } });
            Rev++;
        }

        /// <summary>Linh Điêu vừa chết: hẹn PET_RESPAWN giây sau gọi lại</summary>
        void PetDied(Actor a) { if (a.Name == Skills.PET_NAME) petWait = Skills.PET_RESPAWN; }

        /// <summary>
        /// Nhịp do Linh Điêu đánh (SkillDef.PetFrom): Điêu còn sống thì lao tới cạnh mục tiêu (hoặc điểm nhắm), nhận mục tiêu đó và trả true;
        /// Điêu chết thì nhịp này không đánh
        /// </summary>
        bool PetStrike(double tx, double ty, Actor t)
        {
            var d = LinhDieu; if (d == null) return false;
            double dx = d.X - tx, dy = d.Y - ty, l = JsMath.Hypot(dx, dy);
            double nx = l > 1e-6 ? tx + dx / l * 0.8 : tx + 0.8, ny = l > 1e-6 ? ty + dy / l * 0.8 : ty;
            if (!Blocked(nx, ny)) { d.X = nx; d.Y = ny; }
            d.Dir = JsMath.Atan2(ty - d.Y, tx - d.X); d.Path = new List<Pt>(); d.State = "cast"; d.StateT = 0; d.CastDur = 0.35;
            if (t != null) d.Target = t.Id;
            return true;
        }
    }
}
