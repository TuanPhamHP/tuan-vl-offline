// Tụ khí và chuỗi liên chiêu của Võ Tông (docs/thiet-ke/mon-phai/thieu-lam.md mục 6.1, 6.2). Không lưu vào save: vào map mới là về 0.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số ô tụ khí đang có</summary>
        public double Qi = 0;
        /// <summary>Tầng chuỗi của chiêu vừa phát động (0 là chưa có) và số giây cửa sổ nối chiêu còn lại (gồm cả phần động tác chưa dứt)</summary>
        public double ChainTier = 0, ChainT = 0;
        /// <summary>Độ dài cửa sổ nối chiêu hiện tại, không tính phần động tác (HUD vẽ vành đếm ngược bằng ChainT / ChainWin, kẹp ở 1)</summary>
        public double ChainWin = 0;
        /// <summary>
        /// Cửa sổ xả của tầng 3 (chủ dự án 21/12/2026): mở khi phát động một chiêu tầng 2, trong lúc còn chạy thì Đại Tu Di Chưởng và
        /// Vô Ảnh Cước tung được nhiều lần liền, tới khi hết ô hoặc hết giờ, không phải đánh lại từ Khởi chiêu. Tung chiêu tầng 3 không
        /// nạp lại cửa sổ này. XaWin là độ dài gốc (không tính động tác), cho vành đếm ngược của HUD.
        /// </summary>
        public double XaT = 0, XaWin = 0;
        /// <summary>Đang vận tụ khí: hết một nhịp thì tự vận nhịp kế tới khi đầy, hết nội lực hoặc có lệnh khác</summary>
        public bool Gathering = false;
        // RNG riêng cho tỉ lệ khống chế theo lần tung chiêu và hồi ô khi bị đánh, để không làm lệch chuỗi ngẫu nhiên của chiến đấu
        Rng procRng, qiRng;

        SkillDef GatherSkill => Skills.GatherOf(C.Sect, C.Branch);
        /// <summary>Nhánh đang theo dùng tụ khí (Võ Tông)</summary>
        public bool UsesQi => GatherSkill != null;
        /// <summary>Số ô tối đa: theo cấp chiêu vận tụ khí, đủ QI_BASE ở cấp chiêu 10</summary>
        public double QiMax { get { var s = GatherSkill; return s == null ? 0 : Math.Min(Skills.QI_CAP, Math.Min(Skills.QI_BASE, SkillLv(s.Id))); } }

        /// <summary>Giá trị tâm pháp bị động của một chiêu đang có tác dụng (0 khi chưa học hoặc chiêu thuộc nhánh khác)</summary>
        double Pas(string id, string key)
        {
            double lv = C.Skills[id]; if (!Tr(lv)) return 0; var s = Skills.SKILL[id]; if (s?.Passive == null || !Skills.InUse(s, C.Sect, C.Branch)) return 0;
            var ps = Skills.At(s, lv).Passive; return ps != null && ps.TryGet(key, out var v) ? v : 0;
        }
        /// <summary>Độ dài cửa sổ nối chiêu sau một chiêu tầng tier (1 tới 3), đã cộng Long Hổ Thần Công; 0 là không mở cửa sổ</summary>
        public double ChainWindow(double tier)
        {
            int i = (int)tier - 1; if (i < 0 || i >= Skills.CHAIN_WIN.Length) return 0;
            return Skills.CHAIN_WIN[i] + Pas("vt_longho", "chainWin");
        }
        /// <summary>Chiêu tầng trên đang nối được: vừa phát động chiêu tầng ngay dưới và cửa sổ còn chạy</summary>
        public bool ChainOpen(SkillDef sd) => !Tr(sd.Chain) || sd.Chain <= 1 || (ChainTier == sd.Chain - 1 && ChainT > 0) || (sd.Chain == 3 && XaT > 0);
        /// <summary>Số giây còn lại để tung chiêu này trong chuỗi và độ dài gốc của cửa sổ đó (HUD vẽ vành đếm ngược); 0 khi không mở</summary>
        public double ChainLeft(SkillDef sd) => !Tr(sd.Chain) || sd.Chain <= 1 ? 0 : Math.Max(ChainTier == sd.Chain - 1 ? ChainT : 0, sd.Chain == 3 ? XaT : 0);
        public double ChainSpan(SkillDef sd) => sd.Chain == 3 && XaT > 0 ? XaWin : ChainWin;
        /// <summary>Ghi nhận một chiêu của chuỗi vừa phát động: mở cửa sổ nối cho tầng trên, tính từ lúc dứt động tác (dur)</summary>
        void ChainStart(double tier, double dur)
        {
            ChainTier = tier; ChainWin = ChainWindow(tier); ChainT = ChainWin > 0 ? ChainWin + dur : 0;
            if (tier == 2) { XaWin = ChainWin; XaT = ChainT; } else if (tier != 3) XaT = 0;
        }
        /// <summary>Tên chiêu tầng ngay dưới của một chiêu trong chuỗi (để báo "Phải ra … trước đã"); nhiều chiêu thì nối bằng "hoặc"</summary>
        public string ChainNeed(SkillDef sd)
        {
            if (!Tr(sd.Chain) || sd.Chain <= 1) return null; string r = null;
            foreach (var k in MySkills) if (k.Chain == sd.Chain - 1) r = r == null ? k.Name : r + " hoặc " + k.Name;
            return r;
        }
        /// <summary>Tăng sát thương theo tầng chuỗi của Long Hổ Thần Công (tầng 2, 3, 4)</summary>
        double ChainDmg(SkillDef sd) => Tr(sd.Chain) && sd.Chain >= 2 ? Pas("vt_longho", "chain" + Js.Num(sd.Chain.Value)) : 0;

        void AddQi(double n) { double max = QiMax; if (Qi >= max) return; Qi = Math.Min(max, Qi + n); if (Qi >= max) Emit(new QiEvent { Full = true }); }
        void ResetQi() { Qi = 0; ChainTier = 0; ChainT = 0; ChainWin = 0; XaT = 0; Gathering = false; lapsedT = 0; }
        // Cửa sổ nối chiêu vừa hết: tầng của chiêu đã mở cửa sổ và số giây còn nhớ (để báo "lỡ nhịp" khi người chơi bấm muộn)
        double lapsedTier, lapsedT;
        void TickQi(double dt)
        {
            if (lapsedT > 0) lapsedT -= dt;
            if (XaT > 0) { XaT -= dt; if (XaT <= 0) { XaT = 0; lapsedTier = 2; lapsedT = 3; } }
            if (ChainT > 0) { ChainT -= dt; if (ChainT <= 0) { lapsedTier = ChainTier; lapsedT = 3; ChainT = 0; ChainTier = 0; } }
        }
        /// <summary>Chiêu tầng trên này vừa lỡ cửa sổ nối chiêu (bấm muộn trong 3 giây sau khi cửa sổ hết), khác với chưa ra chiêu tầng dưới</summary>
        public bool ChainLapsed(SkillDef sd) => Tr(sd.Chain) && lapsedT > 0 && lapsedTier == sd.Chain - 1;

        /// <summary>
        /// Vận tụ khí (người chơi bấm Thất Bảo, auto gọi khi hết ô): đứng yên vận từng nhịp tới khi đầy. Di chuyển, lệnh đánh, lệnh
        /// tung chiêu khác đều dừng vận, giữ số ô đã tích. Trả false khi không vận được (đầy, thiếu nội lực, chưa học).
        /// </summary>
        public bool Gather()
        {
            var s = GatherSkill; if (s == null || Dead || Qi >= QiMax || CanCast(s.Id) != "ok") return false;
            Order = null; Player.Path = new System.Collections.Generic.List<Pt>(); NpcGoal = null; Channel = null; Gathering = true;
            // Đang dở đòn thì đợi dứt đòn: GatherNext tự bắt đầu nhịp đầu
            Queued = null; if (Player.State != "cast") Cast(s.Id);
            return true;
        }
        /// <summary>Hết một nhịp vận: vận tiếp nếu chưa đầy và chưa có lệnh khác. Trả true khi đã bắt đầu nhịp mới</summary>
        bool GatherNext()
        {
            var s = GatherSkill;
            if (s == null || Queued != null || Player.Path.Count > 0 || Qi >= QiMax) { Gathering = false; return false; }
            if (Cast(s.Id) == "ok") return true;
            Gathering = false; return false;
        }
        /// <summary>
        /// Thử võ công: nạp đầy tụ khí và mở cửa sổ nối chiêu cho tầng tier (0 là chỉ nạp ô), để công cụ chụp hiệu ứng tung thẳng một
        /// chiêu tầng cao. Chỉ chạy khi đang Thử võ công; auto và sim không gọi.
        /// </summary>
        public void TestQi(double tier = 0)
        {
            if (Testing == null || !UsesQi) return;
            Qi = QiMax; if (tier >= 2) { ChainTier = tier - 1; ChainWin = Math.Max(1, ChainWindow(ChainTier)); ChainT = 30; }
        }
        /// <summary>Huệ Nhãn Chú đang bật: bị tấn công thì có cơ hội hồi 1 ô, tốn nội lực</summary>
        void QiBack()
        {
            if (Qi <= 0 || Qi >= QiMax || Player.Mp < Skills.QI_BACK_MP || !Player.Buffs.Exists(b => b.Id == "vt_huenhan")) return;
            if (!qiRng.Chance(Skills.QI_BACK_P)) return;
            Player.Mp -= Skills.QI_BACK_MP; AddQi(1);
        }
    }
}
