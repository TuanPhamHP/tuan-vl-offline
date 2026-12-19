// Port của src/core/types.ts (trừ union GameEvent, ở GameEvents.cs).
// Union chuỗi của TS (SectId, Slot, Elem…) là string; hằng tiện dùng ở các lớp tĩnh cuối tệp.
// Tên trường PascalCase; bộ ghi JSON dùng CamelCaseNamingStrategy nên tên trong JSON trùng tên của bản web.
using System.Collections.Generic;

namespace LacKiem.Core
{
    // 'tanthu': chưa nhập môn, từ cấp 1 tới khi bái sư ở cấp 10
    // SectId: 'tanthu' | 'thieulam' | 'vodang' | 'ngami' | 'duongmon' | 'ngudoc'
    // Gender: 'nam' | 'nu'
    // AttrId: 'coluc' | 'noinang' | 'thechat' | 'khihai' | 'phanxa' | 'cambien' | 'ychi' | 'mayman'
    // Elem (ngũ hành, cộng Vô hệ cho đòn không mang hệ): 'kim' | 'moc' | 'thuy' | 'hoa' | 'tho' | 'vo'
    // DmgType (loại đòn: ngoại công hay nội công): 'ngoai' | 'noi'
    // Slot: 'weapon' | 'helm' | 'armor' | 'boots' | 'pendant' | 'ring'
    // AffixId: 'atkP' | 'hpP' | 'defP' | 'crit' | 'critD' | 'haste' | 'leech' | 'mpRegen' | 'speed' | 'xpP' | 'goldP' | AttrId
    // WeaponTypeId (loại vũ khí, id ổn định, docs/thiet-ke/trang-bi.md mục 3.4; tên hiển thị ở WEAPON_TYPES trong Data/Equipment.cs):
    //   'short_staff' | 'staff' | 'sword' | 'whisk' | 'crossbow' | 'gu_blade' | 'claw' | 'gu_nest' | 'magnetic_needles' | 'bow' | 'saber'

    public class Affix
    {
        /// <summary>AffixId</summary>
        public string K;
        public double V;
    }

    public class Item
    {
        public double Id;
        /// <summary>Slot</summary>
        public string Slot;
        public double Lvl;
        public double Q;
        public string Name;
        public double Atk;
        public double Def;
        public double Hp;
        public List<Affix> Affix;
        public double Plus;
        /// <summary>Độ bền hiện tại và tối đa; về 0 thì món đồ mất tác dụng tới khi sửa</summary>
        public double Dur;
        public double DurMax;
        /// <summary>Chỉ vũ khí: loại vũ khí (WeaponTypeId), cố định từ lúc sinh ra (save bản 8)</summary>
        public string WeaponType;
    }

    public class Stats
    {
        /// <summary>Ngoại công, nội công, ngoại phòng, nội phòng</summary>
        public double Patk, Matk, Pdef, Mdef, HpMax, MpMax;
        /// <summary>Điểm né, điểm chính xác: dùng trong công thức đối kháng</summary>
        public double DodgeR, AccR;
        public double Crit, CritD, Haste, Speed, Cdr, ResGain;
        public double CcRes, DotRed, HealIn;
        /// <summary>Record&lt;Elem, number&gt;: game.ts đọc theo khóa động (st.res[e])</summary>
        public JsMap<double> Res;
        /// <summary>May Mắn: lên tầng chiêu, rơi đồ, rơi tiền, rơi linh thạch, phẩm chất đồ rơi</summary>
        public double Tier2, Tier3, Drop, LuckGold, Stone, Qual;
        public double Leech, HpRegen, MpRegen, Dr, DotP, XpP, GoldP;
    }

    /// <summary>Hiệu ứng có thời hạn trên một actor. SkillDef.Buff, Debuff dùng cùng lớp (Omit&lt;Buff, 't' | 'id' | 'name'&gt;: ba trường đó để null).</summary>
    public class Buff
    {
        public string Id;
        public string Name;
        public double? T;
        public double Dur;
        public bool Good;
        public double? AtkP, DefP, Dr, Haste, Crit, Dodge, Speed;
        public double? HpRegenP, MpRegenP, Shield;
        public bool? Stun, Root;
        public double? Slow;
        /// <summary>Giảm tốc ra đòn (0 tới 1): hồi đòn của quái trôi chậm đi theo tỉ lệ này, nên quái đánh thưa hơn (Lạc Sương Kiếm Ý)</summary>
        public double? AtkSlow;
        public double? Dps, Src, Tick;
        public string Color;

        /// <summary>Bản sao nông, thay cho spread { ...b }</summary>
        public Buff Clone() => (Buff)MemberwiseClone();
    }

    /// <summary>
    /// Số liệu của chiêu kiểu mới ở một mốc cấp chiêu (cấp 20, hoặc cấp 30 của trấn phái); trường để null là giữ như mốc trước.
    /// Cấp ở giữa nội suy tuyến tính (vo-cong.md mục 6, Cấp chiêu).
    /// </summary>
    public class SkillLv
    {
        public double? Range, Radius, Cd, Mp, Cast, Coef;
        public double? Count, Spread, Ticks, Every, Heal;
        public Buff Buff, Debuff;
        public JsMap<double> Passive;
    }

    // SkillKind: 'strike' | 'nova' | 'bolt' | 'blast' | 'dash' | 'buff' | 'heal' | 'summon' | 'passive'
    public class SkillDef
    {
        public string Id;
        /// <summary>SectId</summary>
        public string Sect;
        /// <summary>Nhánh (BranchDef.Id); null là chiêu kiểu cũ của phái chưa làm lại, dùng chung cả phái</summary>
        public string Branch;
        /// <summary>
        /// Cấp chiêu tối đa của chiêu kiểu mới (20, trấn phái 30). Có giá trị thì số liệu ở các trường thường là cấp 1, Hi là cấp 20,
        /// Top là cấp 30, và chiêu đi theo luật mới: học miễn phí, lên cấp tốn kinh nghiệm và tiền. Null là chiêu kiểu cũ (tối đa 10).
        /// </summary>
        public double? Max;
        public SkillLv Hi, Top;
        /// <summary>Nhãn vai trò (vo-cong.md mục 7): aoe, single, control, buff, defense, mobility, trap, stealth…</summary>
        public string[] Tags;
        /// <summary>Tác dụng Yếu Quyết ở 100% hỗ trợ, chỉ để hiện; có tác dụng khi làm Mật Tịch</summary>
        public string Yq;
        public string Name;
        public string Desc;
        /// <summary>SkillKind</summary>
        public string Kind;
        public double Unlock;
        public double Range, Radius, Cd, Mp, Cast, Coef;
        /// <summary>
        /// Phần thời gian thi triển tới mốc phát chiêu; null là 0,45 như mọi đòn của người chơi. Chiêu vận công dài (niệm ấn khoảng
        /// 2 giây rồi phát, chủ dự án chốt 18/12/2026) đặt mốc muộn hơn. Director, binh khí bay, động tác đọc cùng giá trị này.
        /// </summary>
        public double? Impact;
        /// <summary>Chiêu dựng tường (Huyền Vũ Kiếm Trận): chiều dài tường (ô). Tường đặt ở điểm nhắm, vuông góc hướng ra chiêu</summary>
        public double? Wall;
        /// <summary>
        /// Chiêu nổ rồi tỏa kiếm (Địa Ninh Huyền Âm Kiếm): số luồng kiếm chia đều 360 độ quanh tâm nổ và quãng bay của mỗi luồng (ô, tính
        /// từ tâm nổ). Luồng kiếm xuyên thấu, mang sát thương và hiệu ứng xấu của chiêu
        /// </summary>
        public double? Rays, RayLen;
        /// <summary>
        /// Chiêu bắn nối nhau trên một đường thẳng (Thiên Thanh Thuần Dương Kiếm): Gap là số giây giữa hai luồng liên tiếp của cùng một
        /// đòn; Finish là hệ số nhân sát thương của dải lửa quét cuối (bán kính gấp đôi, xuyên thấu), null là không có dải cuối
        /// </summary>
        public double? Gap, Finish;
        /// <summary>
        /// Quãng bay của đạn tính theo số lần tầm tung chiêu (Tích Dương Kiếm Khí: 2, kiếm bay xa gấp đôi tầm tung, kể cả ra ngoài màn
        /// hình); null thì đạn bay Range + 1,2 ô như cũ
        /// </summary>
        public double? Fly;
        /// <summary>
        /// Đẩy lùi (Thái Thanh Kiếm Khí): viên đạn cuối của loạt đẩy kẻ địch nó trúng lùi theo hướng bay tối đa chừng này ô, dừng
        /// trước ô chặn; boss không bị đẩy
        /// </summary>
        public double? Push;
        /// <summary>
        /// Chiêu triệu hồi kiếm (Vạn Kiếm Quy Tông): số thanh kiếm và bán kính tìm địch quanh điểm nhắm (ô). Mỗi thanh lao tới một kẻ
        /// địch, đâm Ticks lần cách nhau Every giây, mỗi lần gây sát thương trong bán kính Radius quanh kẻ địch đó
        /// </summary>
        public double? Swords, Seek;
        public double? Count, Spread;
        public bool? Pierce;
        public double? Ticks, Every;
        public bool? Follow;
        public double? Heal;
        public Buff Buff;
        public Buff Debuff;
        /// <summary>Loại đòn (DmgType); mặc định theo phái</summary>
        public string Dmg;
        public string Elem;
        /// <summary>Partial&lt;Record&lt;'atkP' | 'hpP' | 'defP' | 'crit' | 'critD' | 'haste' | 'leech' | 'mpRegen' | 'hpRegenP' | 'dotP', number&gt;&gt;; char.ts duyệt bằng Object.entries</summary>
        public JsMap<double> Passive;
        public string Fx;
        public string Color;
        public string Icon;

        /// <summary>Bản sao nông (Skills.At dựng số liệu theo cấp chiêu từ đây)</summary>
        public SkillDef CloneDef() => (SkillDef)MemberwiseClone();
    }

    /// <summary>Trang bị đang mặc, rút gọn cho việc vẽ: [bậc theo cấp đồ 1 đến 5, phẩm chất 0 đến 4]; mảng hai phần tử</summary>
    public class Gear
    {
        public double[] Weapon;
        public double[] Armor;
        public double[] Helm;
        public double[] Boots;
        public double? Pendant;
        public double? Ring;
    }

    public class Look
    {
        /// <summary>'human' | 'beast' | 'spider' | 'snake' | 'ghost' | 'scorpion' | 'worm'</summary>
        public string Body;
        public string C1, C2, C3;
        public double? Scale;
        public string Hat;
        /// <summary>Nhân vật nữ; kiểu tóc 0 đến 2, chỉ có tác dụng khi mũ không che tóc</summary>
        public bool? Female;
        public double? HairStyle;
        public string Weapon, Hair, Skin;
        public bool? Tusk, Stripes, Bear, Beard;
        /// <summary>Chỉ người chơi có: ngoại hình đổi theo trang bị; không có món vũ khí thì tay không</summary>
        public Gear Gear;
        /// <summary>Khoá model 3D; người chơi là ao&lt;bậc áo&gt; (ao0 khi chưa mặc áo). Có file assets/models tương ứng thì renderer 3D dùng model</summary>
        public string Model;
        /// <summary>Màu linh mạch (người chơi đã bái sư)</summary>
        public string Aura;
        /// <summary>Loài muông thú chibi (renderer 3D); không có thì dựng người. fur: màu lông riêng, thay màu mặc định của loài</summary>
        public string Species, Fur;
        /// <summary>Bộ tranh nhân vật 2,5D riêng (id NPC, quái trong src/char25/data.ts); không có thì dùng bộ C0 theo giới tính</summary>
        public string Rig;
    }

    public class MobDef
    {
        public string Id;
        public string Name;
        public Look Look;
        public double Hp, Atk, Spd, Range, AtkCd;
        public double Xp;
        public bool? Boss;
        public string Proj;
        public double Aggro;
        /// <summary>'slam' | 'summon' | 'poison' | 'frost' | 'blood'</summary>
        public string Special;
        public string Elem;
        public string Dmg;
        public double? PdefK, MdefK;
    }

    public class CampDef
    {
        public string Mob;
        public double Lvl;
    }

    public class MapBoss
    {
        public string Mob;
        public double Lvl;
        public double Respawn;
    }

    public class MapDef
    {
        public string Id, Name, Desc;
        public double Min, Max, Size, Seed;
        public string Theme;
        public List<CampDef> Camps;
        public MapBoss Boss;
        public bool? Town;
        /// <summary>Thành thị gần nhất: về thành, hồi sinh, trả việc (the-gioi-v2.md); bỏ trống là "lacha"</summary>
        public string Hub;
        /// <summary>'thanh' (thành thị) | 'ngoai' (ngoại thành, dã ngoại) | 'dong' (hang động) | 'phai' (đất môn phái)</summary>
        public string Kind;
        /// <summary>Bộ hình riêng của map (nền, cây cỏ) khi khác Theme; Theme vẫn quyết định cách sinh vật cản</summary>
        public string Skin;
    }

    // QuestLine (dòng nhiệm vụ, nhiem-vu.md mục 3; truy nã giữ cấu trúc riêng trong Char.bounty): 'main' | 'sect' | 'side' | 'daily'
    // và của thế giới mở rộng (nhiem-vu-v2.md): 'arc' (chuỗi cốt truyện) | 'world' (nhiệm vụ thế giới)
    // StepKind (kiểu bước, nhiem-vu.md mục 4): 'kill' | 'collect' | 'talk' | 'reach' | 'interact' | 'defend' | 'elite' | 'sect'
    public class QuestStep
    {
        /// <summary>StepKind</summary>
        public string Kind;
        /// <summary>số con cần hạ, số vật cần thu hoặc điều tra, số đợt cần canh</summary>
        public double Need;
        /// <summary>map làm bước này; quái cần hạ, rơi vật phẩm hoặc kéo tới khi canh; NPC cần gặp</summary>
        public string Map, Mob, Npc;
        /// <summary>thu vật phẩm: tên vật và tỉ lệ rơi mỗi con</summary>
        public string Item;
        public double? Rate;
        /// <summary>tới nơi, điều tra, canh giữ, thủ lĩnh: tên vật (hoặc tên thủ lĩnh) trên map và chỗ đặt: quanh bãi quái `near`, 'boss' là quanh hang boss, bỏ trống là quanh cổng vào</summary>
        public string Obj, Near;
        /// <summary>bước gặp người: lời NPC; các bước khác: lời kể khi xong bước</summary>
        public string Say;
    }

    public class QuestDef
    {
        public string Id;
        /// <summary>QuestLine</summary>
        public string Line;
        public string Name;
        /// <summary>NPC giao và nhận trả</summary>
        public string Giver;
        public double Lvl;
        /// <summary>lời giao, lời khi trả</summary>
        public string Text, Done;
        public List<QuestStep> Steps;
        public double Xp, Gold;
        public double? ItemQ;
        /// <summary>tinh thiết, số bình thuốc sinh lực (phẩm cấp hợp cấp hồi) khi trả</summary>
        public double? Iron, Pots;
        /// <summary>Nhiệm vụ phải trả xong trước mới nhận được (chuỗi cốt truyện, nhiem-vu-v2.md); bỏ trống là không cần</summary>
        public string After;
        /// <summary>Tên chuỗi để gom trong sổ nhiệm vụ (ví dụ "Ba phong thư"); bỏ trống là không thuộc chuỗi</summary>
        public string Arc;
    }

    /// <summary>Điểm { x, y } (đường đi, chỗ sinh, điểm tới trấn)</summary>
    public class Pt
    {
        public double X, Y;
        public Pt() { }
        public Pt(double x, double y) { X = x; Y = y; }
    }

    public class Actor
    {
        public double Id;
        /// <summary>'player' | 'mob' | 'pet'</summary>
        public string Kind;
        public string Name;
        public double Lvl;
        public double X, Y, Px, Py, Dir, R;
        public double Hp, Mp;
        public Stats St;
        public List<Buff> Buffs;
        /// <summary>'idle' | 'move' | 'cast' | 'dead'</summary>
        public string State;
        public double StateT, CastDur;
        public List<Pt> Path;
        public double Target;
        public Look Look;
        public double AtkCd, Moved;
        public MobDef Def;
        public Pt Home;
        public double? Camp;
        public bool? Elite, Returning;
        public double? Life, SpecialCd, Repath, Tele, Flash;
    }

    /// <summary>Vật nhiệm vụ trên map: chỗ cần tới, vật cần điều tra, chỗ cần canh. Chỉ có khi người chơi đang làm bước cần nó</summary>
    public class QObj
    {
        public double Id;
        public string Quest;
        public double Step;
        /// <summary>'reach' | 'interact' | 'defend' | 'elite'</summary>
        public string Kind;
        public string Name;
        public double X, Y, T;
        /// <summary>thủ lĩnh: id con quái đã gọi ra</summary>
        public double? Mob;
    }

    public class Drop
    {
        public double Id;
        public double X, Y;
        public Item Item;
        public double? Money, LsK, Iron, HpPot, MpPot, PotT;
        public string Mat;
        public double T;
    }

    public class Projectile
    {
        public double Id;
        public double X, Y, Vx, Vy, Left;
        public double Owner;
        public SkillDef Skill;
        public double Coef;
        public bool Pierce;
        public List<double> Hit;
        public string Fx, Color;
        public bool Friendly;
        public double R;
        /// <summary>Số giây còn phải chờ trước khi đạn rời chỗ bắn (đạn bắn nối nhau, SkillDef.Gap); đang chờ thì chưa bay, chưa xét trúng</summary>
        public double Delay;
        /// <summary>Dải lửa quét cuối của chiêu bắn nối nhau (SkillDef.Finish), để phần hình vẽ khác luồng thường</summary>
        public bool Wave;
        /// <summary>Số ô đẩy lùi kẻ địch bị viên đạn này trúng (SkillDef.Push); 0 là không đẩy</summary>
        public double Push;
        public double? Wall;
    }

    public class Zone
    {
        public double Id;
        public double X, Y, R, T, Dur, Every, Next;
        public double Owner;
        public SkillDef Skill;
        public double Coef;
        public string Fx, Color;
        public bool Friendly;
        public double? Follow;
        /// <summary>Vùng bám theo một con quái (kiếm của Vạn Kiếm Quy Tông): id con quái; nó chết thì vùng đứng lại ở chỗ cuối</summary>
        public double? Chase;
        /// <summary>
        /// Vùng dạng tường (SkillDef.Wall): đoạn thẳng tâm (X, Y), nửa dài R, chạy theo (Wx, Wy); (Nx, Ny) là pháp tuyến (hướng ra chiêu).
        /// HitAt: lần cuối mỗi quái bị tường đánh (theo T của vùng)
        /// </summary>
        public bool Wall;
        public double Wx, Wy, Nx, Ny;
        public Dictionary<double, double> HitAt;
    }

    /// <summary>Id phái (SectId)</summary>
    public static class SectIds
    {
        public const string Tanthu = "tanthu", Thieulam = "thieulam", Vodang = "vodang", Ngami = "ngami", Duongmon = "duongmon", Ngudoc = "ngudoc";
    }

    /// <summary>Ô trang bị (Slot)</summary>
    public static class Slots
    {
        public const string Weapon = "weapon", Helm = "helm", Armor = "armor", Boots = "boots", Pendant = "pendant", Ring = "ring";
    }
}
