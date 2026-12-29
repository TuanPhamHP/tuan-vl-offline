// Dòng kích hoạt khi đánh trúng của mọi phe mặc đồ (chủ dự án chốt 29/12/2026: cơ chế như nhau cho người chơi, người chơi ảo, đồng đội, bot
// chiến trường, đấu thủ lôi đài). Danh sách dòng dựng từ nhân vật (đồ, dòng cố định của mẫu, quẻ Bát Quái, thưởng bộ, Thương Hải Châu, chiêu
// khai báo Procs) bằng cùng một hàm cho người chơi (BuildProcs) và cho từng người khác; người khác giữ trong bộ đệm theo Actor.Id, dựng lần đầu
// cần (đòn đầu tiên nó đánh trúng hay bị đánh trúng) và dựng lại khi nhân vật hay bộ chỉ số của actor đổi, không dựng mỗi đòn. Mỗi người gieo
// bằng RNG riêng theo Actor.Id, không đụng Rng chiến đấu, attrRng của người chơi hay RNG bộ não PK của bot.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Dòng kích hoạt của nhân vật c thêm vào list, theo thứ tự cố định (người chơi gieo attrRng theo thứ tự này): dòng ngẫu nhiên và dòng cố
        /// định của từng món đang có hiệu lực, quẻ kép và bộ Bát Quái, thưởng bộ đang bật, Thương Hải Châu, chiêu đang học có SkillDef.Procs
        /// </summary>
        static void CharProcs(Char c, List<ProcLine> list)
        {
            if (c?.Equip == null) return;
            foreach (var kv in c.Equip)
            {
                var it = kv.Value; if (!Chars.IsActive(c, it)) continue;
                // Món dưỡng thành (Kim Xà, Hào Hiệp, Thiên Hạ Vô Song…): dòng hiện và dòng ẩn đã mở theo điều kiện phát sinh của bảng (KimXa.Procs, vòng
                // V4 docs/thiet-ke/co-che-lech-29-12.md mục 2.3 e), thay đường dòng đồ để dòng có hàng trong attrs.tsv không tính hai lần
                if (KimXa.IsDt(it)) KimXa.Procs(it, list);
                else Jx2Attrs.AddProcs(it.Affix, list);
                if (it.T != null) Jx2Attrs.AddProcs(Jx2Attrs.FixedLive(Jx2Items.Get(it.T)), list);
                // Đá quý đang khảm: độc sát của Hắc Diệu ở vũ khí (Gem.Procs)
                if (it.Gem != null) Gem.Procs(it, list);
            }
            // Dòng quẻ kép loại kích hoạt khi đánh trúng của các cặp món Bát Quái đã kích hoạt (như Chars.CalcStats)
            BqTwinProcs(c, list);
            // Dòng thưởng bộ đang bật loại kích hoạt khi đánh trúng (bộ sư môn 3–5…): đếm ô của cùng bộ như Chars.CalcStats
            if (Jx2Attrs.SUITS.Count > 0)
            {
                Dictionary<SuitDef, int> cnt = null;
                foreach (var kv in c.Equip)
                {
                    var it = kv.Value; if (it?.T == null || !Chars.IsActive(c, it)) continue;
                    var d = Jx2Attrs.SuitOf(Jx2Items.Get(it.T)); if (d == null) continue;
                    cnt ??= new Dictionary<SuitDef, int>(); cnt[d] = cnt.TryGetValue(d, out var n0) ? n0 + 1 : 1;
                }
                if (cnt != null) foreach (var kv in cnt) { int on = Jx2Attrs.SuitOn(kv.Key, kv.Value); for (int k = 0; k < on; k++) Jx2Attrs.AddProcs(Jx2Attrs.SuitLive(kv.Key, k), list); }
            }
            // Thương Hải Châu: dòng kích hoạt khi đánh trúng của 7 ô châu
            ThuongHai.Procs(c, list);
            if (c.Skills == null) return;
            foreach (var kv in c.Skills)
            {
                var sk = Skills.SKILL[kv.Key]; if (sk?.Procs == null || !Skills.InUse(sk, c.Sect, c.Branch)) continue;
                foreach (var pr in sk.Procs)
                {
                    // Trị số theo cấp chiêu (ProcLine.VLv; Thích Cốt ấn giảm công 3% tới 15%): bản sao mang V của cấp đang học
                    if ((pr.VLv == null || pr.VLv.Length == 0) && pr.KLv == null) { list.Add(pr); continue; }
                    int lv = Math.Max(1, (int)kv.Value); var q = pr.Clone();
                    if (pr.VLv != null && pr.VLv.Length > 0) q.V = pr.VLv[Math.Min(pr.VLv.Length, lv) - 1];
                    if (pr.KLv != null) { q.K = new JsMap<double>(); foreach (var e in pr.KLv) if (e.Value.Length > 0) q.K[e.Key] = e.Value[Math.Min(e.Value.Length, lv) - 1]; }
                    list.Add(q);
                }
            }
        }

        /// <summary>Dòng kích hoạt đã dựng của một actor khác người chơi: nhân vật và bộ chỉ số lúc dựng (đổi thì dựng lại), danh sách, RNG riêng</summary>
        sealed class ActorProcSet { public Char C; public Stats St; public readonly List<ProcLine> L = new List<ProcLine>(); public Rng Rng; }
        /// <summary>Bộ đệm dòng kích hoạt theo Actor.Id (Actor.Id không dùng lại nên mục cũ chỉ thừa, đầy ACTOR_PROCS_MAX thì xóa hết rồi dựng lại dần)</summary>
        readonly Dictionary<double, ActorProcSet> actorProcs = new Dictionary<double, ActorProcSet>();
        const int ACTOR_PROCS_MAX = 512;

        /// <summary>
        /// Nhân vật mặc đồ của actor a khác người chơi: người chơi ảo có bộ não PK (đấu thủ lôi đài, bot giang hồ đã bái sư, bot chiến trường), đồng
        /// đội, bot giang hồ hiện thân khác (AllyChar); null là không mặc đồ (quái, thú gọi ra)
        /// </summary>
        Char ProcChar(Actor a)
        {
            if (a == null || a == Player) return null;
            var k = PkOf(a); if (k != null) return k.Char;
            if (a.Kind == "mob" || a.Kind == "pet") return null;
            return AllyChar(a);
        }

        /// <summary>Dòng kích hoạt của actor a (dựng lần đầu cần, dựng lại khi nhân vật hay bộ chỉ số của a đổi); null là a không mặc đồ</summary>
        ActorProcSet ProcSetOf(Actor a)
        {
            var c = ProcChar(a); if (c == null) return null;
            if (actorProcs.TryGetValue(a.Id, out var s) && s.C == c && s.St == a.St) return s;
            if (s == null && actorProcs.Count >= ACTOR_PROCS_MAX) actorProcs.Clear();
            if (s == null) actorProcs[a.Id] = s = new ActorProcSet { Rng = new Rng(a.Id * 104729 + 0x51ed) };
            s.C = c; s.St = a.St; s.L.Clear(); CharProcs(c, s.L);
            return s;
        }

        /// <summary>
        /// Gieo dòng kích hoạt của đồ actor me mặc lúc on ("hit" me đánh trúng other, "hurt" me bị other đánh trúng), tác dụng lên other hay lên
        /// me (Self) như dòng của người chơi (ApplyProc); bằng RNG riêng của me, chỉ gieo khi có dòng
        /// </summary>
        void ActorProcHit(Actor me, Actor other, string t, string on)
        {
            var s = ProcSetOf(me); if (s == null || s.L.Count == 0) return;
            for (int i = 0; i < s.L.Count; i++)
            {
                var pr = s.L[i]; if (me.Hp <= 0 || other.Hp <= 0) return;
                if ((pr.On ?? "hit") != on || !s.Rng.Chance(pr.Chance)) continue;
                ApplyProc(pr, other, t, me);
            }
        }
        /// <summary>Số dòng kích hoạt của đồ actor a đang mặc (soi, test); 0 khi a không mặc đồ</summary>
        public int ProcCount(Actor a) => ProcSetOf(a)?.L.Count ?? 0;
        /// <summary>Bản sao danh sách dòng kích hoạt của actor a (người chơi: danh sách của người chơi) để soi, test; rỗng khi a không mặc đồ</summary>
        public List<ProcLine> ProcsOf(Actor a) => new List<ProcLine>(a == Player ? procs : ProcSetOf(a)?.L ?? new List<ProcLine>());

        /// <summary>Lúc (đồng hồ game C.Clock) dòng kích hoạt có giãn cách (ProcLine.Cd) của từng người mang được tác dụng lại, theo (Actor.Id, ProcLine.Id)</summary>
        readonly Dictionary<(double, string), double> procReady = new Dictionary<(double, string), double>();
        /// <summary>Dòng pr có giãn cách của người mang owner đã hết giãn cách chưa; hết thì đặt lại giãn cách và trả true (Game.ApplyProc gọi)</summary>
        bool ProcReady(ProcLine pr, Actor owner)
        {
            var k = (owner.Id, pr.Id);
            if (procReady.TryGetValue(k, out var at) && C.Clock < at) return false;
            if (procReady.Count >= ACTOR_PROCS_MAX * 4) procReady.Clear();
            procReady[k] = C.Clock + pr.Cd; return true;
        }
        /// <summary>
        /// Hút sinh lực, hút nội lực của dòng sự kiện Kim Xà (mã 55, 57, 66–68 của special_state_config; KimXa.EVENTS): đối phương mất V sinh lực như
        /// một đòn không qua phòng thủ (ApplyDamage, như phản đòn), hay mất tới V nội lực; người mang nhận V sinh lực, nội lực. Người mang nhận đủ V dù đối
        /// phương không có nội lực, vì quái của game không có thanh nội lực còn NPC của server có [Đ]
        /// </summary>
        void ProcSuck(ProcLine pr, Actor dst, Actor owner)
        {
            if (dst == null || owner == null || dst == owner || dst.Hp <= 0 || owner.Hp <= 0 || !(pr.V > 0)) return;
            if (pr.Kind == "lifesuck")
            {
                ApplyDamage(dst, pr.V, false, owner.Id, false);
                owner.Hp = Math.Min(owner.St.HpMax, owner.Hp + pr.V);
            }
            else { dst.Mp = Math.Max(0, dst.Mp - pr.V); GainMp(owner, pr.V); }
        }
    }
}
