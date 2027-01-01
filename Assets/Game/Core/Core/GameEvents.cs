// Port union GameEvent của src/core/types.ts (quy ước mục 4): lớp cơ sở có T là chuỗi như bản web,
// mỗi loại một lớp con sealed. Nơi nhận dùng switch (e) { case KillEvent k: … } hoặc so e.T.
namespace LacKiem.Core
{
    /// <summary>Sự kiện sim bắn ra; renderer, audio, UI và bot cùng đọc, sim không biết ai đang nghe.</summary>
    public abstract class GameEvent
    {
        public readonly string T;
        protected GameEvent(string t) { T = t; }
    }

    /// <summary>{ t: 'dmg' }</summary>
    public sealed class DmgEvent : GameEvent
    {
        public double X, Y, V;
        public bool Crit, ToPlayer;
        public bool? Dot;
        public double Id;
        public DmgEvent() : base("dmg") { }
    }

    /// <summary>{ t: 'heal' }</summary>
    public sealed class HealEvent : GameEvent
    {
        public double X, Y, V;
        public HealEvent() : base("heal") { }
    }

    /// <summary>Kinh nghiệm thưởng hiện thành chữ nổi trên đầu người chơi (ăn sự kiện, trả nhiệm vụ, truy nã, đưa thư, sư môn; chủ dự án 29/12/2026)</summary>
    public sealed class XpEvent : GameEvent
    {
        public double X, Y, V;
        public XpEvent() : base("xp") { }
    }

    /// <summary>{ t: 'miss' }</summary>
    public sealed class MissEvent : GameEvent
    {
        public double X, Y;
        public MissEvent() : base("miss") { }
    }

    /// <summary>{ t: 'fx' }</summary>
    public sealed class FxEvent : GameEvent
    {
        public string Fx;
        public double X, Y, Dir, R;
        public string Color;
        /// <summary>Id chiêu, chỉ là dữ liệu kèm theo</summary>
        public string Skill;
        /// <summary>Id người tung khi không phải người chơi (đấu thủ lôi đài, bot PK, boss dùng chiêu: Game.FoeResolve); 0 là người chơi hay không rõ</summary>
        public double Src;
        public FxEvent() : base("fx") { }
    }

    /// <summary>{ t: 'cast' }</summary>
    /// <summary>Mục tiêu miễn khống chế (boss miễn choáng, trói, kéo): chỉ để hiện chữ "Kháng", không đổi kết quả chiến đấu</summary>
    /// <summary>Chiêu vừa lên tầng (SkillDef.Ups): tên tầng hiện nổi trên đầu người tung</summary>
    public sealed class SkillUpEvent : GameEvent
    {
        public double X, Y, Id;
        public string Skill, Name;
        public SkillUpEvent() : base("skillup") { }
    }

    public sealed class ResistEvent : GameEvent
    {
        public double X, Y, Id;
        public string Skill;
        /// <summary>Đòn bay bị khiên chặn (Kỳ Môn Thuẫn), không phải kháng hiệu ứng</summary>
        public bool Block;
        public ResistEvent() : base("resist") { }
    }

    /// <summary>Tụ khí vừa đầy (Võ Tông): giao diện báo một dòng khi người chơi tự vận</summary>
    public sealed class QiEvent : GameEvent
    {
        public bool Full;
        public QiEvent() : base("qi") { }
    }

    public sealed class CastEvent : GameEvent
    {
        public string Skill;
        public double X, Y;
        public CastEvent() : base("cast") { }
    }

    /// <summary>Người chơi bắt đầu một cú khinh công (Game.LeapTo): từ (X, Y) tới điểm đáp (Tx, Ty)</summary>
    public sealed class LeapEvent : GameEvent
    {
        public double X, Y, Tx, Ty;
        public LeapEvent() : base("leap") { }
    }

    /// <summary>
    /// Vùng cầm khúc, vũ đạo (SkillDef.Dance) của người chơi tới lượt đánh một kẻ địch trong vùng: chỉ để hình đặt hiệu ứng trúng lên
    /// kẻ đó (vùng theo nhịp không phát FxEvent, để Director không coi mỗi nhịp là một đòn mới). Id là kẻ bị đánh
    /// </summary>
    public sealed class ZoneHitEvent : GameEvent
    {
        public string Skill;
        public double X, Y, Id;
        public ZoneHitEvent() : base("zonehit") { }
    }

    /// <summary>{ t: 'kill' }</summary>
    public sealed class KillEvent : GameEvent
    {
        public string Mob, Name;
        public bool Boss;
        public double X, Y, Xp, Lvl;
        public KillEvent() : base("kill") { }
    }

    /// <summary>{ t: 'level' }</summary>
    public sealed class LevelEvent : GameEvent
    {
        public double Lvl;
        public LevelEvent() : base("level") { }
    }

    /// <summary>{ t: 'loot' }</summary>
    public sealed class LootEvent : GameEvent
    {
        public string Text;
        public double Q;
        /// <summary>'item' | 'money' | 'stone' | 'iron' | 'pot' | 'mat'</summary>
        public string Kind;
        public double? N;
        public LootEvent() : base("loot") { }
    }

    /// <summary>{ t: 'log' }</summary>
    public sealed class LogEvent : GameEvent
    {
        public string Text;
        /// <summary>'good' | 'bad' | 'info' | 'bot' | 'quest', hoặc null</summary>
        public string Tone;
        public LogEvent() : base("log") { }
    }

    /// <summary>{ t: 'death' }</summary>
    public sealed class DeathEvent : GameEvent
    {
        public string By;
        public DeathEvent() : base("death") { }
    }

    /// <summary>{ t: 'map' }</summary>
    public sealed class MapEvent : GameEvent
    {
        public string Id;
        public MapEvent() : base("map") { }
    }

    /// <summary>{ t: 'quest' }</summary>
    public sealed class QuestEvent : GameEvent
    {
        public QuestEvent() : base("quest") { }
    }

    /// <summary>{ t: 'enhance' }</summary>
    public sealed class EnhanceEvent : GameEvent
    {
        public bool Ok;
        public double Plus;
        public EnhanceEvent() : base("enhance") { }
    }

    /// <summary>{ t: 'boss' }</summary>
    public sealed class BossEvent : GameEvent
    {
        public string Name;
        public BossEvent() : base("boss") { }
    }

    /// <summary>{ t: 'npc' }</summary>
    public sealed class NpcEvent : GameEvent
    {
        public string Id;
        public NpcEvent() : base("npc") { }
    }

    /// <summary>{ t: 'rebirth' }</summary>
    public sealed class RebirthEvent : GameEvent
    {
        public double N;
        public RebirthEvent() : base("rebirth") { }
    }

    /// <summary>Nhận danh hiệu mới hay danh hiệu lên cấp (Sim/Game.DanhHieu.cs): Id danh hiệu, cấp mới, cấp trước (0 là mới nhận); Worn là vừa tự đeo vì đang không đeo gì</summary>
    public sealed class DanhHieuEvent : GameEvent
    {
        public int Id, Lv, From;
        public bool New, Worn;
        public DanhHieuEvent() : base("danhhieu") { }
    }

    /// <summary>{ t: 'sect' }</summary>
    public sealed class SectEvent : GameEvent
    {
        /// <summary>SectId</summary>
        public string Id;
        public SectEvent() : base("sect") { }
    }
}
