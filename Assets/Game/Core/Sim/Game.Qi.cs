// Tụ khí và chuỗi liên chiêu của Võ Tông theo JX2 (route 4; chủ dự án chốt 23/12/2026): Thất Bảo Chiếu Pháp mỗi lần thi triển tích 1 ô
// (trần bằng cấp chiêu, tuyệt đối 20), mỗi ô sống 180 giây kể từ lúc tụ, ô cũ hết trước và bị tiêu trước; đổi map vẫn giữ ô. Chiêu tiêu
// ô theo SkillDef.Qi; chiêu nối theo SkillDef.After (phải vừa ra một trong các chiêu đó) và SkillDef.Link (cửa sổ giây chiêu đó mở cho
// chiêu sau). Không có cửa sổ xả: ra lại chiêu cuối thì đi lại chuỗi. Không lưu vào save.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số ô tụ khí đang có (bằng số ô còn sống trong qiLife)</summary>
        public double Qi = 0;
        /// <summary>Giây còn lại của từng ô, ô cũ trước</summary>
        readonly List<double> qiLife = new List<double>();
        /// <summary>Chiêu vừa mở cửa sổ nối chiêu (LastLink), tầng của nó (để HUD ghi Khởi, Nối, Xả) và số giây cửa sổ còn lại (gồm cả phần động tác chưa dứt)</summary>
        public string LastLink; public double ChainTier = 0, ChainT = 0;
        /// <summary>Độ dài cửa sổ nối chiêu hiện tại, không tính phần động tác (HUD vẽ vành đếm ngược bằng ChainT / ChainWin, kẹp ở 1)</summary>
        public double ChainWin = 0;
        /// <summary>Cửa sổ xả của bản trước JX2, nay luôn 0 (giữ cho HUD cũ đọc)</summary>
        public double XaT = 0, XaWin = 0;
        /// <summary>Đang vận tụ khí: hết một nhịp thì tự vận nhịp kế tới khi đầy, hết nội lực hoặc có lệnh khác</summary>
        public bool Gathering = false;
        // RNG riêng cho tỉ lệ khống chế theo lần tung chiêu và hồi ô khi bị đánh, để không làm lệch chuỗi ngẫu nhiên của chiến đấu
        Rng procRng, qiRng;

        SkillDef GatherSkill => Skills.GatherOf(C.Sect, C.Branch);
        /// <summary>Nhánh đang theo dùng tụ khí (Võ Tông)</summary>
        public bool UsesQi => GatherSkill != null;
        /// <summary>Số ô tối đa: bằng cấp Thất Bảo Chiếu Pháp (skill_gaslimit) cộng ô của yếu quyết (Thất Bảo Chiếu quyết, Game.JueOwn), không quá trần QI_CAP</summary>
        public double QiMax { get { var s = GatherSkill; return s == null ? 0 : Math.Min(Skills.QI_CAP, SkillLv(s.Id) + jueQi); } }

        /// <summary>Giá trị tâm pháp bị động của một chiêu đang có tác dụng (0 khi chưa học hoặc chiêu thuộc nhánh khác)</summary>
        double Pas(string id, string key)
        {
            double lv = C.Skills[id]; if (!Tr(lv)) return 0; var s = Skills.SKILL[id]; if (s?.Passive == null || !Skills.InUse(s, C.Sect, C.Branch)) return 0;
            var ps = Skills.At(s, lv).Passive; return ps != null && ps.TryGet(key, out var v) ? v : 0;
        }
        /// <summary>Chiêu này đang nối được: không cần chiêu trước, hoặc vừa ra một chiêu trong After và cửa sổ còn mở</summary>
        public bool ChainOpen(SkillDef sd) => sd.After == null || (ChainT > 0 && LastLink != null && Array.IndexOf(sd.After, LastLink) >= 0);
        /// <summary>Số giây còn lại để tung chiêu này trong chuỗi và độ dài gốc của cửa sổ (HUD vẽ vành đếm ngược); 0 khi chưa mở</summary>
        public double ChainLeft(SkillDef sd) => sd.After != null && ChainOpen(sd) ? ChainT : 0;
        public double ChainSpan(SkillDef sd) => ChainWin;
        /// <summary>Ghi nhận chiêu vừa phát động: chiêu có Link mở cửa sổ cho chiêu nối sau, tính từ lúc dứt động tác (dur)</summary>
        void ChainStart(SkillDef sd, double dur)
        {
            if (!Tr(sd.Link)) return;
            LastLink = sd.Id; ChainTier = sd.Chain ?? 0; ChainWin = sd.Link.Value; ChainT = ChainWin + dur;
        }
        /// <summary>Tên các chiêu phải ra ngay trước chiêu này (để báo "Phải ra … trước đã"), nối bằng "hoặc"</summary>
        public string ChainNeed(SkillDef sd)
        {
            if (sd.After == null) return null; string r = null;
            foreach (var id in sd.After) { var k = Skills.SKILL[id]; if (k == null) continue; r = r == null ? k.Name : r + " hoặc " + k.Name; }
            return r;
        }
        /// <summary>Hệ số sát thương cộng thêm theo chuỗi (bản JX2 không có)</summary>
        double ChainDmg(SkillDef sd) => 0;

        /// <summary>Tích n ô (không quá QiMax); có ô thì tăng sức Thất Bảo bám theo</summary>
        void AddQi(double n)
        {
            double max = QiMax; if (Qi >= max) return;
            for (int i = 0; i < n && qiLife.Count < max; i++) qiLife.Add(Skills.QI_LIFE);
            SyncQi(); if (Qi >= max) Emit(new QiEvent { Full = true });
        }
        /// <summary>Tiêu n ô, ô cũ trước</summary>
        void SpendQi(double n) { for (int i = 0; i < n && qiLife.Count > 0; i++) qiLife.RemoveAt(0); SyncQi(); }
        /// <summary>Đặt Qi theo số ô còn sống; hết ô thì gỡ tăng sức Thất Bảo</summary>
        void SyncQi()
        {
            Qi = qiLife.Count; var s = GatherSkill;
            if (Qi <= 0 && s != null && Player.Buffs.Exists(b => b.Id == s.Id)) { Player.Buffs = Player.Buffs.FindAll(b => b.Id != s.Id); Rev++; }
        }
        /// <summary>Đặt số ô thẳng (Thử võ công, công cụ chụp): mọi ô sống đủ QI_LIFE</summary>
        void SetQi(double n) { qiLife.Clear(); for (int i = 0; i < n; i++) qiLife.Add(Skills.QI_LIFE); SyncQi(); }
        /// <summary>Đổi nhánh, bái sư: xóa ô và chuỗi. Đổi map chỉ dứt chuỗi, giữ ô (keepQi)</summary>
        void ResetQi(bool keepQi = false)
        {
            if (!keepQi) { qiLife.Clear(); SyncQi(); }
            LastLink = null; ChainTier = 0; ChainT = 0; ChainWin = 0; XaT = 0; Gathering = false; lapsedT = 0;
        }
        // Cửa sổ nối chiêu vừa hết: chiêu đã mở cửa sổ và số giây còn nhớ (để báo "lỡ nhịp" khi người chơi bấm muộn)
        string lapsedId; double lapsedT;
        void TickQi(double dt)
        {
            if (lapsedT > 0) lapsedT -= dt;
            if (ChainT > 0) { ChainT -= dt; if (ChainT <= 0) { lapsedId = LastLink; lapsedT = 3; ChainT = 0; ChainTier = 0; LastLink = null; } }
            // Ô hết hạn sau QI_LIFE giây
            if (qiLife.Count > 0)
            {
                bool gone = false;
                for (int i = qiLife.Count - 1; i >= 0; i--) { qiLife[i] -= dt; if (qiLife[i] <= 0) { qiLife.RemoveAt(i); gone = true; } }
                if (gone) SyncQi();
            }
        }
        /// <summary>Chiêu này vừa lỡ cửa sổ nối chiêu (bấm muộn trong 3 giây sau khi cửa sổ hết), khác với chưa ra chiêu trước</summary>
        public bool ChainLapsed(SkillDef sd) => sd.After != null && lapsedT > 0 && lapsedId != null && Array.IndexOf(sd.After, lapsedId) >= 0;

        /// <summary>
        /// Vận tụ khí (người chơi bấm Thất Bảo, auto gọi khi thiếu ô): đứng yên vận từng lần tới khi đầy. Di chuyển, lệnh đánh, lệnh
        /// tung chiêu khác đều dừng vận, giữ số ô đã tích. Trả false khi không vận được (đầy, thiếu nội lực, chưa học).
        /// </summary>
        public bool Gather()
        {
            var s = GatherSkill; if (s == null || Dead || Qi >= QiMax || CanCast(s.Id) != "ok") return false;
            Order = null; Player.Path = new List<Pt>(); NpcGoal = null; Channel = null; Gathering = true;
            // Đang dở đòn thì đợi dứt đòn: GatherNext tự bắt đầu nhịp đầu
            Queued = null; if (Player.State != "cast") Cast(s.Id);
            return true;
        }
        /// <summary>Hết một lần vận: vận tiếp nếu chưa đầy và chưa có lệnh khác. Trả true khi đã bắt đầu lần mới</summary>
        bool GatherNext()
        {
            var s = GatherSkill;
            if (s == null || Queued != null || Player.Path.Count > 0 || Qi >= QiMax) { Gathering = false; return false; }
            if (Cast(s.Id) == "ok") return true;
            Gathering = false; return false;
        }
        /// <summary>Một lần thi triển Thất Bảo Chiếu Pháp: tích 1 ô (chiêu phụ có thể thêm 1), tăng sức Thất Bảo bám theo tới khi hết ô</summary>
        void GatherHit(SkillDef sd)
        {
            AddQi(1);
            if (Qi < QiMax && qiRng.Chance(Skills.QiExtraP(SkillLv(sd.Id)))) AddQi(1);
            if (sd.Buff == null || Qi <= 0) return;
            var p = Player; p.Buffs = p.Buffs.FindAll(b => b.Id != sd.Id);
            var nb = sd.Buff.Clone(); nb.Id = sd.Id; nb.Name = sd.Name; nb.T = double.PositiveInfinity; nb.Color = sd.Color; BuffAttr(nb, sd, p);
            AddBuff(p, nb);
        }
        /// <summary>Nội lực lần tụ kế tiếp theo số ô sắp tụ (Skills.QiMp)</summary>
        double GatherMp() => Skills.QiMp(Qi + 1);
        /// <summary>
        /// Thử võ công: nạp đầy tụ khí và mở cửa sổ nối chiêu sau chiêu after (null là chỉ nạp ô), để công cụ chụp hiệu ứng tung thẳng một
        /// chiêu nối. Chỉ chạy khi đang Thử võ công; auto và sim không gọi.
        /// </summary>
        public void TestQi(string after = null)
        {
            if (Testing == null || !UsesQi) return;
            SetQi(QiMax); if (after != null) { LastLink = after; ChainWin = 3; ChainT = 30; }
        }
        /// <summary>Bản cũ theo tầng (DevShot gọi TestQi(2)): tầng 2 mở cửa sổ sau La Hán Quyền, tầng 3 sau Vi Đà Quyền</summary>
        public void TestQi(double tier) => TestQi(tier >= 3 ? "jx38" : tier >= 2 ? "jx35" : null);
        /// <summary>Huệ Nhãn Chú đang bật (Buff.QiBack): bị tấn công khi đang có ô thì có cơ hội hồi 1 ô, tốn nội lực</summary>
        void QiBack()
        {
            if (Qi <= 0 || Qi >= QiMax || Player.Mp < Skills.QI_BACK_MP) return;
            double pr = 0; foreach (var b in Player.Buffs) if (b.QiBack > pr) pr = b.QiBack.Value;
            if (pr <= 0 || !qiRng.Chance(pr)) return;
            Player.Mp -= Skills.QI_BACK_MP; AddQi(1);
        }
    }
}
