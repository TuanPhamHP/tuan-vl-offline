// Bộ não PK dùng chung của mọi người chơi ảo (docs/thiet-ke/pk-ai.md; chủ dự án 26/12/2026: "tôi muốn bot pk 'Thông minh' hơn, bao gồm
// tất cả các hoạt động như lôi đài, đồ sát, chiến trường"). Mỗi người chơi ảo đang đánh có một PkMind giữ trạng thái riêng của nó: nhân vật
// đầy đủ (Chars.BuildFighter), bộ chiêu và hồi chiêu, đồ nghề ngoài chiêu (dòng kích hoạt, yếu quyết, tụ khí, cổ trùng), khúc đàn đang tấu,
// trận đang bật, tàng hình, kế đánh theo nhánh (Data/PkPlan.cs) đang theo. Logic ở Game.Pk.*.cs; phần riêng của từng hoạt động (lôi đài:
// Game.Duel.Brain.cs) chỉ lo mục tiêu và luật trận.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public sealed class PkMind
    {
        /// <summary>Actor của người chơi ảo, đối thủ đang nhắm (Actor.Id)</summary>
        public double Id, Target;
        /// <summary>Nhân vật đầy đủ của người chơi ảo; null là bot cũ chưa dựng nhân vật</summary>
        public Char Char;
        /// <summary>Nhánh (Char.Branch), kế đánh của nhánh (null là chỉ chấm điểm chiêu chung)</summary>
        public string Branch; public PkPlanDef Plan;
        /// <summary>Cấp từng chiêu đã học (để gieo lên tầng như người chơi)</summary>
        public readonly Dictionary<string, double> Lv = new Dictionary<string, double>();
        /// <summary>RNG riêng cho lên tầng, hiệu ứng có xác suất, dòng kích hoạt, tụ khí thêm ô (người chơi gieo bằng procRng)</summary>
        public Rng Rng = new Rng(11);

        /* Đồ nghề ngoài chiêu */
        /// <summary>Dòng kích hoạt của đồ, thưởng bộ, chiêu có Procs (như BuildProcs của người chơi)</summary>
        public readonly List<ProcLine> Procs = new List<ProcLine>();
        /// <summary>Số liệu chiêu chỉnh theo yếu quyết đang khảm, tên các yếu quyết</summary>
        internal readonly Dictionary<string, Game.JueMod> JueMods = new Dictionary<string, Game.JueMod>();
        public readonly List<string> Jues = new List<string>();
        /// <summary>Tụ khí (Võ Tông): ô khí, giây còn của cửa sổ nối, tầng chuỗi, chiêu vừa mở cửa sổ</summary>
        public double Qi, ChainT, ChainTier; public string LastLink;
        /// <summary>Cổ trùng đang gọi ra (Actor.Id, nằm trong Mobs)</summary>
        public readonly HashSet<double> Pets = new HashSet<double>();

        /* Khúc đàn ngồi tấu (SkillDef.Sit, Nga Mi Tục Gia) */
        /// <summary>Khúc đang tấu (bản đã gieo tầng), vùng bám người của nó, số nhịp đã tấu, giây đã tấu, độ dài khúc</summary>
        public SkillDef Song; public Zone SongZone; public int SongBeat; public double SongT, SongDur;
        /// <summary>Cách dừng khúc của bước kế đánh: "land" (đối thủ dính khống chế của khúc), số giây, "end"; giây đối thủ ở ngoài vùng khúc</summary>
        public string SongCut; public double SongOut;
        /// <summary>Đối thủ dính khống chế của khúc đang tấu chưa (ra chữ)</summary>
        public bool SongLanded;
        /// <summary>Lần ra đòn đang niệm là lần đầu của chiêu tàng hình hai bước (phát thì tàng hình thay vì đánh)</summary>
        public bool HideNext;

        /* Kế đánh theo nhánh */
        /// <summary>Chuỗi đang theo, bước kế, lúc mở chuỗi, lúc bước trước xong; chiêu khống chế đang chờ xem có dính (tới hạn LandBy)</summary>
        public PkChain Chain; public int Step; public double ChainAt, StepAt; public string WaitLand; public double LandBy;
        /// <summary>Số chuỗi đã mở, đã đi hết (đo)</summary>
        public int Chains, ChainsDone;
        /// <summary>Lúc mở chuỗi gần nhất theo tên (không mở lại một chuỗi quá dày)</summary>
        public readonly Dictionary<string, double> ChainSeen = new Dictionary<string, double>();
    }
}
