// Bộ não PK dùng chung của mọi người chơi ảo (docs/thiet-ke/pk-ai.md; chủ dự án 26/12/2026: "tôi muốn bot pk 'Thông minh' hơn, bao gồm
// tất cả các hoạt động như lôi đài, đồ sát, chiến trường"). Mỗi người chơi ảo đang đánh có một PkMind giữ trạng thái riêng của nó: nhân vật
// đầy đủ (Chars.BuildFighter), bộ chiêu và hồi chiêu, đồ nghề ngoài chiêu (yếu quyết, tụ khí, cổ trùng; dòng kích hoạt của đồ ở Game.ActorProcs.cs), khúc đàn đang tấu,
// trận đang bật, tàng hình, kế đánh theo nhánh (Data/PkPlan.cs) đang theo. Logic ở Game.Pk.*.cs; phần riêng của từng hoạt động (lôi đài:
// Game.Duel.Brain.cs) chỉ lo mục tiêu và luật trận.
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Thân của người chơi ảo đang PK mà renderer, bộ đo đọc: số lần ra đòn, chiêu đang niệm, khinh công, thể lực, bình đã uống. Lôi đài dùng
    /// chính DuelState (kế thừa lớp này); bot giang hồ, bot chiến trường có thân riêng trong PkMind.Body
    /// </summary>
    public class PkBody
    {
        /// <summary>Số lần ra đòn và chiêu vừa ra (renderer so số lần để phát động tác), chiêu đang niệm và chỗ nhắm lúc bắt đầu niệm</summary>
        public int CastN; public string CastId; public SkillDef Pend; public double PendX, PendY;
        /// <summary>Cú khinh công đang bay (null là không nhảy), giây giãn cách còn lại, thể lực khinh công (ArenaAi.STAMINA)</summary>
        public Game.LeapRun Leap; public double LeapCd, Stamina = ArenaAi.STAMINA;
        /// <summary>Bình sinh lực đã uống trong trận, tối đa mỗi trận; bậc bình sinh lực, nội lực (−1 là không có) và giây hồi bình</summary>
        public int FoePots, PotMax = Arena.POTS, FoePotT = -1, FoeMpT = -1; public double FoePotCd, FoeMpCd;
        /// <summary>Đếm cho đo đạc: số lần khinh công, số lần bắt đầu né</summary>
        public int Leaps, Dodges;
    }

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
        /// <summary>RNG riêng cho lên tầng, hiệu ứng có xác suất, tụ khí thêm ô (người chơi gieo bằng procRng)</summary>
        public Rng Rng = new Rng(11);

        /* Đồ nghề ngoài chiêu */
        /// <summary>Số liệu chiêu chỉnh theo yếu quyết đang khảm, tên các yếu quyết</summary>
        internal readonly Dictionary<string, Game.JueMod> JueMods = new Dictionary<string, Game.JueMod>();
        public readonly List<string> Jues = new List<string>();
        /// <summary>
        /// Hiệu ứng kích theo xác suất của yếu quyết đang khảm (đánh trúng, bị đánh, ra chiêu; dựng một lần trong PkJue như jueProcs của người
        /// chơi) và RNG riêng để gieo chúng (không đụng Rng của bộ não)
        /// </summary>
        internal readonly List<Game.JueProc> JueProcs = new List<Game.JueProc>();
        public Rng JueRng = new Rng(17);
        /// <summary>Tụ khí (Võ Tông): ô khí, giây còn của cửa sổ nối, tầng chuỗi, chiêu vừa mở cửa sổ</summary>
        public double Qi, ChainT, ChainTier; public string LastLink;
        /// <summary>Ô tụ khí tối đa cộng thêm từ yếu quyết như người chơi (Thất Bảo Chiếu quyết, Game.JueOwn), dựng lại ở PkJue</summary>
        public double QiAdd;
        /// <summary>Sát khí của người chơi ảo (chiêu trấn phái, SkillDef.Sk): bot giang hồ PK ở map thường hiện thân với SatKhi.FOE_START ô [Đ], không tích thêm</summary>
        public double Sk = SatKhi.FOE_START;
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

        /* Lớp hoạt động gắn vào bộ não (Game.Pk.Brain.cs, PkBrainReset) */
        /// <summary>Thân (khinh công, bình, đếm lượt ra đòn); tay nghề; RNG quyết định của bộ não (lôi đài: duelRng)</summary>
        public PkBody Body; public ArenaSkill Ai; public Rng Dec;
        /// <summary>Lôi đài: vùng nguy là vùng người chơi tung, ghi nhật ký mỗi lần tung chiêu, câu nói theo luật đài</summary>
        public bool Arena;
        /// <summary>Đứng về phe người chơi (đồng đội ở chiến trường): đánh kẻ địch trong Mobs qua AllyResolve, né đòn của phe địch</summary>
        public bool Ally;
        /// <summary>Câu nói theo tình huống (ArenaTalk.SAY): tình huống, tên chiêu, bắt buộc nói; null là không nói</summary>
        public System.Action<string, string, bool> Say;

        /* Quan sát đối thủ (như người đứng đối diện thấy) */
        /// <summary>Lúc (C.Clock) thấy đối thủ tung từng chiêu có hồi chiêu: tự tính lúc chiêu đó hồi xong</summary>
        public readonly Dictionary<string, double> Seen = new Dictionary<string, double>();
        /// <summary>Lượt tung của người chơi đã thấy (so tham chiếu Pending); số lần ra đòn đã thấy của đối thủ không phải người chơi; số bình người chơi đã uống</summary>
        public object SeenKey; public int SeenN, SeenPots;
        /// <summary>Đối thủ đứng yên bao lâu, chỗ đứng nhịp trước, đang chạy xa bao lâu</summary>
        public double Still, Tx, Ty, RunT;

        /* Quyết định */
        /// <summary>Vừa thoát khống chế lúc nào; nhịp trước có đang dính không</summary>
        public double FreeAt = -99; public bool WasHeld;
        /// <summary>Chiêu khống chế vừa tung đang chờ xem có dính (tới hạn CtrlBy), và hạn cuối của chuỗi combo đang mở</summary>
        public SkillDef Ctrl; public double CtrlBy, ComboUntil = -1;
        /// <summary>Đích đi ngang, lùi giữ tầm đang theo; giây còn được đi; lúc được cân nhắc đi ngang lần sau</summary>
        public Pt MoveTo; public double MoveT, StrafeAt;
        /// <summary>Né: chiêu vừa né (tên) và lúc kiểm xem có thật thoát không; máu lúc né</summary>
        public string Dodged; public double DodgeAt = -1, DodgeHp;
        /// <summary>Đang lui ra chờ bình, hồi chiêu tới lúc nào; lúc được khinh công thoát lần sau; giây đã chờ né một mối nguy</summary>
        public double ResetUntil, EscapeAt, ThreatT;
        /// <summary>Ngoài lôi đài: vùng nguy đang đứng trong lần trước, lúc thấy nó, đã quyết chịu trận vùng đó chưa (phản xạ như bot giang hồ)</summary>
        public object ZoneSeen; public double ZoneAt; public bool ZoneStay;

        /// <summary>Sát thương đã gây lên đối thủ và đã nhận (đồ sát: giảm dần theo cửa sổ DoSat.WIN giây để ước nhịp mất máu hai bên)</summary>
        public double DmgOut, DmgIn;

        /* Đếm cho bộ đo (Tools/Sim): số chuỗi khống chế dính, số lần ra đòn, khinh công thoát, khinh công áp sát; đồ sát: số lần bắt đầu chạy,
           chạy thoát, gọi đồng bọn, quay lại báo thù */
        public int Combos, Casts, Escapes, LeapIns, Flees, Fled, Calls, Returns;
        /// <summary>Chiến trường (Game.ChienTruong.Brain.cs): lúc cân nhắc lại mục tiêu; số lần đổi mục tiêu, trong đó vì che đồng đội máu thấp; số lần rút về hậu doanh</summary>
        public double PickAt; public int Picks, Peels, Retreats;
    }
}
