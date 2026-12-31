// Buff Nga Mi cho bot chiến trường hai phe (chủ dự án chốt 31/12/2026, docs/thiet-ke/buff-nga-mi.md mục 9): bot có bộ não chung nhận sáu chiêu
// tăng sức của nút Nga Mi Phật gia (NgaMi.BUFFS), như một Nga Mi Phật gia nữ cùng cấp, cùng hạng đồ với bot đó (Chars.BuildFighter) buff cho nó:
// hạng thấp buff yếu, hạng cao buff gần tối đa. Đặt lúc vào trận và mỗi lần hồi sinh; sắp hết thì tự làm mới như auto của người chơi (NgaMi.REFRESH,
// AUTO_EVERY). Nguồn NgaMi.BOT_SRC; bản cùng chiêu của bot Nga Mi Phật gia thật mạnh hơn thì giữ bản đó (AddBuff, KeepOldBuff).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Nga Mi Phật gia dựng sẵn theo cấp và hạng: chỉ số, người tung tạm cho BuffAttr, Atk, các chiêu buff đã học đúng cấp</summary>
        sealed class BfNm { public Stats St; public Actor Src; public List<SkillDef> Skills; }
        /// <summary>Nga Mi theo khóa (trùng sinh × 1000 + cấp) × 8 + hạng (dựng một lần mỗi phiên, nhiều bot cùng cấp, cùng hạng dùng chung)</summary>
        readonly Dictionary<long, BfNm> bfNm = new Dictionary<long, BfNm>();
        /// <summary>Nga Mi buff của từng bot (theo Actor.Id) và số giây từ lần xét làm mới trước</summary>
        readonly Dictionary<double, BfNm> bfNmOf = new Dictionary<double, BfNm>();
        readonly Dictionary<double, double> bfNmAt = new Dictionary<double, double>();

        /// <summary>Nga Mi Phật gia cấp lv, trùng sinh rb, hạng tier như người chơi ảo cùng cấp, cùng hạng</summary>
        BfNm BfNmBuild(double lv, int tier, double rb = 0)
        {
            long key = ((long)rb * 1000 + (long)lv) * 8 + tier;
            if (bfNm.TryGetValue(key, out var r)) return r;
            var c = Chars.BuildFighter(new FighterSpec { Name = "Nga Mi", Gender = NgaMi.GENDER, Sect = NgaMi.SECT, Branch = NgaMi.BRANCH, Lvl = lv, Rebirth = rb, Tier = tier, Epoch = C.Epoch, Seed = (uint)key ^ 0x4e4d });
            var st = Chars.CalcStats(c); var list = new List<SkillDef>();
            foreach (var id in NgaMi.BUFFS)
            {
                var sd = Skills.SKILL[id]; double l = c.Skills[id]; if (sd == null || !(l > 0)) continue;
                var at = Skills.At(sd, l); if (at?.Buff != null) list.Add(at);
            }
            var src = new Actor { Id = NgaMi.BOT_SRC, Kind = "ngami", Name = c.Name, Lvl = lv, St = st, Hp = st.HpMax, Mp = st.MpMax, Buffs = new List<Buff>(), Path = new List<Pt>(), State = "idle" };
            return bfNm[key] = new BfNm { St = st, Src = src, Skills = list };
        }

        /// <summary>Gắn Nga Mi buff cho bot vừa dựng bộ não (BfBrainNew), theo cấp, trùng sinh và hạng đồ của bot</summary>
        void BfNmNew(Actor a, int tier, double rb) { bfNmOf[a.Id] = BfNmBuild(a.Lvl, tier, rb); bfNmAt[a.Id] = 0; }

        /// <summary>Đặt mọi buff Nga Mi lên bot; đang đầy máu thì giữ đầy theo giới hạn sinh lực mới (Bất Diệt Tâm Pháp)</summary>
        void BfNmBuff(Actor a)
        {
            if (!bfNmOf.TryGetValue(a.Id, out var n) || n.Skills.Count == 0 || a.Hp <= 0) return;
            bool full = a.Hp >= a.St.HpMax - 1e-6;
            foreach (var sd in n.Skills) AddBuff(a, NmMake(sd, n.St, n.Src, NgaMi.BOT_SRC));
            HpBuffSync(a); if (full) a.Hp = a.St.HpMax;
        }

        /// <summary>
        /// Mỗi NgaMi.AUTO_EVERY giây (BfUpkeep, cả bot ở xa với số giây đã dồn): thiếu một buff Nga Mi, hay bản của Nga Mi còn dưới NgaMi.REFRESH phần
        /// thời gian (ít nhất NgaMi.REFRESH_MIN giây), thì đặt lại cả bộ như auto của người chơi bấm nút; buff mất khi di chuyển, ra đòn (Độ Nguyên
        /// Quyết) không tính, bản của người khác thì người đó lo
        /// </summary>
        void BfNmTick(Actor a, double dt)
        {
            if (!bfNmOf.TryGetValue(a.Id, out var n) || n.Skills.Count == 0 || a.Hp <= 0) return;
            double t = (bfNmAt.TryGetValue(a.Id, out var x) ? x : 0) + dt;
            if (t < NgaMi.AUTO_EVERY) { bfNmAt[a.Id] = t; return; }
            bfNmAt[a.Id] = 0;
            foreach (var sd in n.Skills)
            {
                if (sd.Buff.MoveDel == true || sd.Buff.AtkDel == true) continue;
                Buff o = null; foreach (var b in a.Buffs) if (b.Id == sd.Id) { o = b; break; }
                if (o == null || o.Src == NgaMi.BOT_SRC && (o.T ?? 0) < Math.Max(NgaMi.REFRESH_MIN, sd.Buff.Dur * ThuongHai.BuffTimeK(sd, n.St) * NgaMi.REFRESH)) { BfNmBuff(a); return; }
            }
        }

        /// <summary>Bộ buff Nga Mi mà bot cấp lv, hạng tier nhận (test, bộ đo đọc), kèm tổng độ mạnh theo cách so bản mạnh hơn của AddBuff</summary>
        public (List<Buff> Buffs, double Pow) BfNmPreview(double lv, int tier, double rb = 0)
        {
            var n = BfNmBuild(lv, tier, rb); var r = new List<Buff>(); double pow = 0;
            foreach (var sd in n.Skills) { var b = NmMake(sd, n.St, n.Src, NgaMi.BOT_SRC); r.Add(b); pow += BuffPow(b); }
            return (r, pow);
        }

        /// <summary>Bỏ Nga Mi buff của mọi bot (hết trận, BfBrainClear); bảng Nga Mi dựng sẵn theo cấp, hạng giữ cho trận sau</summary>
        void BfNmClear() { bfNmOf.Clear(); bfNmAt.Clear(); }
    }
}
