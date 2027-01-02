// Port của src/data/skills.ts. Bảng SECTS, SKILLS sinh từ literal của bản web (giữ nguyên số, thứ tự khóa và comment).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public class SectDef
    {
        /// <summary>SectId</summary>
        public string Id;
        public string Name, Role, Weapon, Desc, Diff;
        /// <summary>Loại đòn của phái (DmgType); main: tiềm năng chính (tô sáng trên bảng); ratio: tỉ lệ cộng điểm gợi ý trước khi chọn nhánh</summary>
        public string Dmg;
        public string Main;
        /// <summary>Tiềm năng phụ theo thứ tự ưu tiên (tô nhạt trên bảng); null là không có</summary>
        public List<string> Sub;
        /// <summary>Partial&lt;Record&lt;AttrId, number&gt;&gt;</summary>
        public JsMap<double> Ratio;
        public double Range, HpK, AtkK, DefK;
        public string C1, C2, C3, Hat, Wpn, Hair;
        public bool? Beard;
        /// <summary>Màu linh mạch của đệ tử phái (người chơi); ngoại hình áo quần thì theo đồ đang mặc</summary>
        public string Aura;
        /// <summary>Chỉ nhận một giới (Gender)</summary>
        public string Gender;
        /// <summary>Lời Sứ giả Tịch Phong giới thiệu phái, hiện trên bảng bái sư</summary>
        public string Pitch;
        /// <summary>Vũ khí nhập môn: loại vũ khí dùng được khi chưa chọn nhánh; phần tử đầu là loại của vũ khí sinh ra cho phái (trang-bi.md mục 3.4)</summary>
        public List<string> EntryWeaponTypes;
    }

    public static class Skills
    {
        /// <summary>Triệt tiêu ngoại công (Vô Tướng Thần Công) cộng thêm mỗi điểm Dẻo Dai [JX2 ghi "liên quan Gân cốt", hệ số ước lượng]</summary>
        public const double PSHIELD_PER_THECHAT = 8;

        /// <summary>Cấp được bái sư nhập môn</summary>
        public const double SECT_JOIN_LVL = 10;

        public static readonly JsMap<SectDef> SECTS = new JsMap<SectDef>
        {
            ["tanthu"] = new SectDef { Id = "tanthu", Name = "Tân Thủ", Role = "Chưa nhập môn", Weapon = "Đoản Côn", EntryWeaponTypes = new List<string> { "short_staff", "sword", "bow", "saber" }, Diff = "Dễ", Desc = "Người mới vào giang hồ, đánh bằng tay không. Đủ cấp 10 thì gặp Sứ giả các phái để bái sư.", Dmg = "ngoai", Main = "coluc", Ratio = new JsMap<double> { ["coluc"] = 2, ["thechat"] = 2, ["phanxa"] = 1 }, Range = 1.6, HpK = 1, AtkK = 1, DefK = 1, C1 = "#8a7a62", C2 = "#4a3e30", C3 = "#c9b48a", Wpn = "club", Hair = "#1a1412" },
            ["thieulam"] = new SectDef { Id = "thieulam", Name = "Thiếu Lâm", Role = "Ngoại công, cận chiến", Weapon = "Côn", EntryWeaponTypes = new List<string> { "staff" }, Diff = "Dễ", Desc = "Máu dày, đòn rộng, chịu được cả bầy. Treo máy lâu nhất mà ít tốn thuốc.", Dmg = "ngoai", Main = "coluc", Ratio = new JsMap<double> { ["coluc"] = 3, ["thechat"] = 2 }, Range = 1.7, HpK = 1.2, AtkK = 1.02, DefK = 1.2, C1 = "#c8782a", C2 = "#7d2a1c", C3 = "#e8c46a", Hat = "monk", Wpn = "staff", Hair = "#2a1a14", Aura = "#ffcf5c", Pitch = "Thiếu Lâm dạy người ta đứng vững trước. Ai muốn che cho người khác thì lên Tung Sơn." },
            ["vodang"] = new SectDef { Id = "vodang", Name = "Võ Đang", Role = "Nội công, tầm trung", Weapon = "Kiếm", EntryWeaponTypes = new List<string> { "sword" }, Diff = "Vừa", Desc = "Kiếm khí xuyên thấu, chân khí hóa giải sát thương. Đánh đều, ít điểm yếu.", Dmg = "noi", Main = "noinang", Ratio = new JsMap<double> { ["noinang"] = 3, ["thechat"] = 1, ["phanxa"] = 1 }, Range = 5, HpK = 1, AtkK = 1.02, DefK = 1, C1 = "#e9e4d4", C2 = "#27405c", C3 = "#8fb7c9", Hat = "topknot", Wpn = "sword", Hair = "#191517", Beard = true, Aura = "#8fe3ff", Pitch = "Võ Đang không vội. Ai chịu ngồi yên học một nét bùa mười ngày thì sau này một nét đánh bằng mười người." },
            ["ngami"] = new SectDef { Id = "ngami", Name = "Nga Mi", Role = "Nội công, trị thương", Weapon = "Phất trần", EntryWeaponTypes = new List<string> { "whisk" }, Diff = "Dễ", Desc = "Tự hồi máu giữa trận, băng phong làm chậm kẻ địch. Đánh boss một mình rất lì.", Dmg = "noi", Main = "noinang", Ratio = new JsMap<double> { ["noinang"] = 3, ["thechat"] = 1, ["khihai"] = 1 }, Range = 5.5, HpK = 0.95, AtkK = 0.96, DefK = 0.95, C1 = "#d9a7b8", C2 = "#8e3f5c", C3 = "#f4e3d7", Hat = "long", Wpn = "whisk", Hair = "#1d1418", Aura = "#ffd6ec", Pitch = "Hai mươi năm trước Nam Cương có dịch, người xuống núi đầu tiên là Nga Mi. Họ cứu người trước, hỏi chuyện sau." },
            ["duongmon"] = new SectDef { Id = "duongmon", Name = "Đường Môn", Role = "Ngoại công, tầm xa", Weapon = "Nỏ", EntryWeaponTypes = new List<string> { "crossbow" }, Diff = "Khó", Desc = "Ám khí bắn nhanh, chí mạng cao, đặt lưới trói chân. Máu giấy, đừng để bị áp sát.", Dmg = "ngoai", Main = "coluc", Ratio = new JsMap<double> { ["coluc"] = 3, ["cambien"] = 1, ["thechat"] = 1 }, Range = 6.5, HpK = 0.88, AtkK = 1.05, DefK = 0.85, C1 = "#2f4a44", C2 = "#171f22", C3 = "#c9a24a", Hat = "mask", Wpn = "xbow", Hair = "#14110f", Aura = "#ffb13d", Pitch = "Đường Môn bán cơ quan cho cả triều đình. Họ không thích người, chỉ thích việc được làm cho đúng." },
            ["ngudoc"] = new SectDef { Id = "ngudoc", Name = "Ngũ Độc", Role = "Cổ Sư, độc và triệu hồi", Weapon = "Cổ đao", EntryWeaponTypes = new List<string> { "gu_blade" }, Diff = "Vừa", Desc = "Thả cổ trùng cắn phá, độc ngấm lan cả bầy. Đứng sau đàn cổ mà nhìn quái gục dần.", Dmg = "noi", Main = "noinang", Ratio = new JsMap<double> { ["noinang"] = 3, ["thechat"] = 1, ["khihai"] = 1 }, Range = 5.5, HpK = 0.95, AtkK = 0.92, DefK = 0.95, C1 = "#54347a", C2 = "#25163a", C3 = "#8ccf5a", Hat = "horns", Wpn = "sickle", Hair = "#1b1024", Aura = "#8cff5a", Pitch = "Người ta sợ Ngũ Độc, nhưng chưa từng thấy Ngũ Độc thất hứa. Vào đó rồi thì đừng sợ côn trùng." },
        };

        static SkillDef S(SkillDef s) => s;

        public static readonly List<SkillDef> SKILLS = new List<SkillDef>
        {
            // Tân Thủ: đánh tay không trước khi nhập môn
            S(new SkillDef { Id = "tt1", Elem = "kim", Sect = "tanthu", Name = "Quyền Cước", Kind = "strike", Unlock = 1, Range = 1.6, Radius = 1.3, Cd = 0, Mp = 0, Cast = 0.6, Coef = 0.95, Fx = "slash", Color = "#f0e2c0", Icon = "quyen", Desc = "Đấm đá cơ bản, trúng kẻ địch trước mặt." }),
            S(new SkillDef { Id = "tt2", Elem = "tho", Sect = "tanthu", Name = "Tảo Địa Cước", Kind = "nova", Unlock = 5, Range = 2, Radius = 2.3, Cd = 6, Mp = 10, Cast = 0.55, Coef = 1.25, Fx = "whirl", Color = "#e0c88a", Icon = "taodia", Desc = "Quét chân một vòng, trúng mọi kẻ địch xung quanh." }),
            // Bộ chiêu cũ làm tay đã bỏ (chủ dự án chốt 21/12/2026): Võ Tông vt_*, Đạo Gia dg_* thay bằng chiêu sinh từ JX2 (SkillsJx2,
            // nhánh votong, daogia), bộ chiêu kiểu cũ Nga Mi nm1–6, Đường Môn dm1–6, Ngũ Độc nd1–6 bỏ hẳn. Save bản 17 đổi id (SaveFile.V16to17).
        };

        /// <summary>
        /// Tốc đánh gốc (giảm 60% ngày 15/12/2026, đòn cũ nhanh quá): đòn đánh thường (chiêu không hồi chiêu, đánh liên tục)
        /// ra chậm đi 1 / ATK_SPEED lần so với bảng trên và mạnh lên cùng tỉ lệ, để sát thương mỗi giây giữ như cũ.
        /// Chiêu có hồi chiêu giữ tốc độ ra chiêu: làm chậm cả chúng thì phái dựa vào chiêu (Võ Đang, Nga Mi) mất gần nửa sát thương
        /// và chiêu hồi máu, tăng sức đến muộn (sim: chết 16 đến 20 lần trong 7 giờ).
        /// Tốc đánh từ Thân Pháp, trang bị, chiêu tăng sức vẫn cộng như trước (castDur trong game.ts).
        /// </summary>
        public const double ATK_SPEED = 0.4;
        /// <summary>Hệ số của chiêu kiểu cũ viết theo thang X% × 1,5; chia số này khi nạp bảng để về thang JX2 (docs/thiet-ke/chien-dau-jx2.md)</summary>
        public const double OLD_KX = 1.5;

        /// <summary>
        /// Chiêu niệm ấn (có SkillDef.Impact, thi triển 2,4 giây) mạnh thêm 10% để bù thời gian niệm; vẫn phải niệm, không cho auto bỏ
        /// niệm (chủ dự án chốt 18/12/2026; về sau Yếu Quyết tăng tốc xuất chiêu). Nhân vào hệ số lúc nạp bảng như ATK_SPEED, nên số
        /// trong bảng SKILLS là số trước khi nhân. Hai chiêu xuất nhanh Triền Mộng, Lạc Sương (thi triển 1 giây, niệm 0,8 giây, chủ dự
        /// án chốt 19/12/2026) cũng có Impact nên cũng được nhân.
        /// </summary>
        public const double CHANT_DMG = 1.1;

        /// <summary>
        /// Tường kiếm (SkillDef.Wall): quái vào trong dải dày WALL_HALF hai bên tường bị đẩy ra cách mép dải WALL_PUSH ô về phía nó đang
        /// đứng, nên không đi xuyên qua được; mỗi quái nhận sát thương của tường tối đa một lần mỗi WALL_HIT giây; tường xét mỗi WALL_STEP giây
        /// </summary>
        public const double WALL_HALF = 0.45, WALL_PUSH = 0.6, WALL_HIT = 1, WALL_STEP = 0.1;

        /// <summary>
        /// Cầm khúc ngồi tấu (SkillDef.Sit): giây ngồi xuống trước nhịp tấu đầu tiên, không theo tốc đánh (động tác 弹琴1a của JX2 dài
        /// khoảng 0,8 giây, ước lượng; chủ dự án 23/12/2026)
        /// </summary>
        public const double SIT_IN = 0.8;
        /// <summary>
        /// Luật tấu khúc của JX2 (chủ dự án duyệt 24/12/2026, 17173: 随意你必须要用断水才能中断的): đã tấu thì người bị giữ tới hết khúc, chỉ
        /// Đoạn Thủy Tâm Pháp (SONG_CUT) dừng được; trúng đòn có SONG_BREAK xác suất gãy khúc
        /// </summary>
        public const string SONG_CUT = "jx94";
        public const double SONG_BREAK = 0.1;

        /// <summary>
        /// Khinh công (võ công căn bản JX2, skill 20 "Khinh công", thi triển Thế Vân Tung; chủ dự án 23/12/2026): mọi nhân vật đều có, không
        /// học, không lên cấp, không tốn nội lực, nhảy tới một điểm trong tầm (Game.LeapTo). Số đo trong GameServer JX2 (phiên source offline,
        /// 18 khung mỗi giây, 60 điểm bản đồ mỗi ô): đứng yên QG_RISE giây đầu (cất cánh), rồi bay đều QG_SPEED ô mỗi giây (30 điểm mỗi
        /// khung) tới điểm đáp, dừng xong còn cứng người QG_STIFF giây (QG_STIFF_SHORT khi quãng dưới 2,5 ô, không có pha bay; QG_STIFF_WALL
        /// khi vướng vật cản dừng giữa đường); động tác hạ cánh bắt đầu QG_SLIDE giây trước khi dừng. Cả cú 12 + d/30 khung (10 ô: 32 khung,
        /// khoảng 1,78 giây). Tầm QG_RANGE ô (UseRange 600 điểm). Giãn cách QG_CD giây tính từ lúc rảnh tay (skill_cast_interval 9 khung).
        /// Không theo tốc đánh, làm chậm hay giảm hồi chiêu
        /// </summary>
        public const string QG_ID = "khinhcong", QG_NAME = "Khinh công";
        public const double QG_RANGE = 10, QG_SPEED = 9, QG_CD = 9 / 18.0;
        public const double QG_RISE = 5 / 18.0, QG_STIFF = 7 / 18.0, QG_STIFF_SHORT = 6 / 18.0, QG_STIFF_WALL = 3 / 18.0, QG_SLIDE = 2 / 18.0;
        /// <summary>Quãng ngắn hơn chừng này (ô) thì không có pha bay, cứng người QG_STIFF_SHORT (150 điểm)</summary>
        public const double QG_SHORT = 2.5;

        /// <summary>Luồng kiếm tỏa ra sau vụ nổ (SkillDef.Rays): tốc độ bay (ô mỗi giây) và bán kính xét trúng của mỗi luồng</summary>
        public const double RAY_V = 11, RAY_R = 0.5;

        /// <summary>Dải lửa quét cuối (SkillDef.Finish) xuất phát sau luồng cuối cùng WAVE_WAIT giây</summary>
        public const double WAVE_WAIT = 0.1;
        /// <summary>
        /// Kiếm triệu hồi (SkillDef.Swords): thanh đầu tới nơi sau SWORD_DELAY giây kể từ lúc phát chiêu, mỗi thanh sau trễ thêm
        /// SWORD_GAP giây; tới nơi 0,1 giây thì đâm lần đầu
        /// </summary>
        public const double SWORD_DELAY = 0.35, SWORD_GAP = 0.07;

        /// <summary>
        /// Bẫy (SkillDef.Trap, Đường Môn): đặt cách người tối đa TRAP_NEAR ô (JX2 UseRange 32, chủ dự án 22/12/2026: chỉ quanh người
        /// một ô), nằm chờ TRAP_LIFE giây (đạn bẫy JX2 sống 3240 khung), TRAP_ARM giây sau khi đặt mới kích được, xét chạm mỗi TRAP_STEP giây
        /// </summary>
        public const double TRAP_NEAR = 1, TRAP_LIFE = 180, TRAP_ARM = 0.4, TRAP_STEP = 0.1;
        /// <summary>
        /// Đặt bẫy ở một điểm (chủ dự án 22/12/2026): chỉ đặt được trong tầm TrapReach quanh người, nhắm xa hơn thì nhân vật chạy tới
        /// rồi mới đặt. TRAP_AIM là bán kính chọn điểm khi giữ nút chiêu rồi kéo. TRAP_BOOK là tầm của bẫy từ mật tịch môn phái Đường Môn
        /// (Thiên La Địa Võng và các bậc trên), ngoại lệ duy nhất được đặt từ xa; chiêu đó sinh ở đợt chiêu mật tịch thì đặt Range bằng số này
        /// </summary>
        public const double TRAP_AIM = 8, TRAP_BOOK = 5;
        /// <summary>Buff có hiệu ứng khi bị đánh (Buff.HurtHeal, HurtExtend): phần sinh lực hồi mỗi lần, số giây buff được kéo dài thành (Phồn Hoa Mậu 15 giây)</summary>
        public const double HURT_HEAL = 0.05, HURT_EXTEND = 15;
        /// <summary>
        /// Quãng đẩy lùi kẻ đánh của Triêm Y, Tứ Linh (Buff.KnockHurt; JX2 state_knockback_when_lose_hp z = 9 · 65536 + xác suất): 9 đơn vị 16 điểm
        /// bản đồ, quy như quãng đánh lui của chiêu (jx2skill.knock: 9 × 16 / 60 = 2,4 ô)
        /// </summary>
        public const double KNOCK_HURT = 2.4;
        /// <summary>Ba món y phục Bổ Thạch Thuật hồi độ bền (Buff.RepairSlot "armor"): mão, áo, hạ y, những món có ngoại phòng, nội phòng JX2</summary>
        public static readonly string[] CLOTH_SLOTS = { "helm", "armor", "pants" };
        /// <summary>Bán kính (ô) đồng đội nhận vô địch theo nhịp của Vạn Tướng Thần Công (Buff.InvEvery; ước lượng như vùng lan tỏa JX2)</summary>
        public const double PULSE_R = 6;
        /// <summary>Nhịp tỏa hào quang của trận kỳ (Phụ Kỳ Lệnh): JX2 cờ Phụ Kỳ duy trì 2 giây, phát lại liên tục</summary>
        public const double FLAG_EVERY = 2;
        /// <summary>
        /// Boss nhận chừng này phần của mọi sát thương theo phần sinh lực tối đa (độc Buff.DpsHpP, ấn Buff.HitHpPct): 0, chủ dự án chốt 25/12/2026
        /// "chiêu độc hoặc tất cả các chiêu theo phần trăm máu chỉ tác dụng với người chơi và quái thường". Boss là quái có MobDef.Boss (boss map,
        /// boss phó bản, boss nhiệm vụ, boss thế giới); quái tinh anh tính là quái thường. Trước đó là 0,4 (quy đổi như làm chậm còn 40%), Vô Thiên
        /// Ma Công lên boss thế giới 75 triệu sinh lực thì một Ngũ Độc gây chừng 430.000 mỗi giây
        /// </summary>
        public const double BOSS_HPP = 0;
        /// <summary>Tầm đặt bẫy quanh người: TRAP_NEAR, trừ chiêu có tầm riêng lớn hơn (bẫy mật tịch, TRAP_BOOK)</summary>
        public static double TrapReach(SkillDef s) => Math.Max(TRAP_NEAR, s.Range);
        /// <summary>
        /// Linh Điêu của Thúy Yên Linh Nữ (thú nuôi thật, chủ dự án 22/12/2026): xuất hiện khi đã học PET_SKILL, đi theo người, tự đánh
        /// quái; công theo phần công của chủ, máu theo phần máu của chủ, chết thì PET_RESPAWN giây sau quay lại. Số liệu ước lượng (JX2
        /// tính chỉ số Linh Điêu theo cấp chiêu Nuôi Tiểu Điêu và thức ăn, lõi chưa có hệ thống cho ăn)
        /// </summary>
        public const string PET_SKILL = "jx1218", PET_NAME = "Linh Điêu";
        public const double PET_ATK = 0.35, PET_HP = 0.4, PET_SPEED = 1.3, PET_RESPAWN = 15;
        /// <summary>Hình Linh Điêu: chồn bảy màu 七彩貂 (Jx2Npcs.PET_LINHDIEU, chủ dự án chọn 22/12/2026); tỉ lệ theo chiều cao JX2 60 như quái sinh ra</summary>
        public const double PET_SCALE = 0.5;
        /// <summary>Xung kích (SkillDef.Rush): dừng sớm khi tới cách kẻ địch RUSH_HIT ô (cộng bán kính nó); đạn theo sau (SkillDef.Shot) bay SHOT_V ô mỗi giây</summary>
        public const double RUSH_HIT = 0.8, SHOT_V = 8;
        /// <summary>
        /// Hình hiệu ứng JX2 vẽ to gấp FX_SCALE lần cỡ gốc (Runtime Jx2FxView.SIZE). Đạn bay của người chơi (tên Dương Gia Cung, ám khí
        /// Đường Môn, kiếm khí Võ Đang, đầu sói Bôn Lang...) nhân bán kính trúng SkillDef.Radius với PROJ_HIT_K để đạn chạm quái trên màn
        /// hình là trúng (chủ dự án 22/12/2026: tên lướt qua đầu sói mà không trúng). Đạn của quái giữ nguyên.
        /// </summary>
        public const double FX_SCALE = 2, PROJ_HIT_K = FX_SCALE;
        /// <summary>
        /// Yếu quyết cho mọi đòn đánh của nhánh có tỉ lệ xuyên thấu (JX2: "Cung Pháp quyết", vật phẩm 2/6/131, AddendaAttribute 131
        /// state_pierce_attack = 75; docs/thiet-ke/jx2-yeu-quyet-mat-tich.md): nhánh → tỉ lệ gốc, nhân với phần trăm dòng "Hỗ trợ tấn
        /// công" của mật tịch đang mang (dòng 100% thì xuyên 75%; chủ dự án chọn theo bảng gốc 22/12/2026). Tên Dương Gia Cung không tự
        /// xuyên mục tiêu; chỉ xuyên nhờ yếu quyết này khi có hệ thống Mật Tịch
        /// </summary>
        public static readonly JsMap<double> PIERCE_YQ = new JsMap<double> { ["jx18"] = 0.75 };

        /* ---------- Tụ khí và chuỗi liên chiêu của Võ Tông theo JX2 (route 4; chủ dự án chốt 23/12/2026) ---------- */
        /// <summary>
        /// Trần tuyệt đối số ô (La Hán Công state_max_gas_limit 20); số ô Thất Bảo Chiếu Pháp tích được bằng cấp chiêu (skill_gaslimit). Mỗi ô
        /// sống QI_LIFE giây kể từ lúc tụ, ô cũ hết trước và bị tiêu trước; đổi map vẫn giữ ô
        /// </summary>
        public const double QI_CAP = 20, QI_LIFE = 180;
        /// <summary>
        /// Nội lực mỗi lần tụ theo ô sắp tụ: ô 1–2, ô 3–5, ô 6 trở đi, đúng JX2 30 / 60 / 80 (Thất Bảo Chiếu Pháp: "mỗi ô 30 điểm, ô 3 tới 5 thêm
        /// 30, từ ô 6 thêm 50"; trước nén còn 28 / 35 / 40 theo công thức nội lực cũ đã bỏ ngày 23/12/2026)
        /// </summary>
        public static double QiMp(double next) => next <= 2 ? 30 : next <= 5 ? 60 : 80;
        /// <summary>Chiêu phụ Nhập Thần Tọa Chiếu của Thất Bảo: từ cấp 5, xác suất được thêm 1 ô ở lần tụ (8% → 15% ở cấp 10)</summary>
        public static double QiExtraP(double lv) => lv < 5 ? 0 : 0.08 + (Math.Min(10, lv) - 5) / 5 * 0.07;
        /// <summary>Huệ Nhãn Chú: mỗi lần hồi ô khi bị đánh tốn chừng này nội lực (đúng JX2 30)</summary>
        public const double QI_BACK_MP = 30;
        /// <summary>Chiêu vận tụ khí của bộ chiêu đang dùng; null là nhánh không dùng tụ khí</summary>
        public static SkillDef GatherOf(string sect, string branch) { foreach (var k in Of(sect, branch)) if (k.Gather) return k; return null; }

        public static readonly JsMap<SkillDef> SKILL;
        /// <summary>Tốc bay mặc định của đạn chiêu (ô mỗi giây) khi chiêu không ghi SkillDef.Speed</summary>
        public const double PROJ_V = 13;
        /// <summary>Tốc bay của đạn chiêu sd (ô mỗi giây): theo bảng đạn JX2 (SkillDef.Speed), không có thì PROJ_V</summary>
        public static double ProjV(SkillDef sd) => sd?.Speed ?? PROJ_V;

        static Skills()
        {
            // Phái, hệ phái và chiêu sinh từ dữ liệu JX2 (SkillsJx2.cs, Tools/Jx2Gen/gen_skills.py): nạp trước khi chia tốc đánh và lập bảng tra
            var join = new List<string>(JOINABLE);
            foreach (var sd in SkillsJx2.SECTS) { SECTS[sd.Id] = sd; if (!join.Contains(sd.Id)) join.Add(sd.Id); }
            JOINABLE = join.ToArray();
            BRANCHES.AddRange(SkillsJx2.BRANCHES);
            SKILLS.AddRange(SkillsJx2.SKILLS);
            // Bốn kỹ năng huyệt cuối mạch Kinh mạch (không thuộc phái, cấp theo tầng huyệt)
            SKILLS.AddRange(KinhMach.SKILL_DEFS);
            // Tâm pháp [Siêu] Mật Tịch Siêu Cấp 99 (VNG, Data/MatTich99.cs): bản sao tâm pháp Bí Điển cùng hệ phái, dải jx39201–jx39222
            SKILLS.AddRange(MatTich99.TamPhap(SkillsJx2.SKILLS));
            // for (const s of SKILLS) if (s.kind !== 'passive' && !s.cd) { s.cast = +(s.cast / ATK_SPEED).toFixed(3); s.coef = +(s.coef / ATK_SPEED).toFixed(3); }
            // +chuỗi của toFixed là số thập phân thường, ParseFloat đọc ra cùng giá trị như toán tử +
            foreach (var s in SKILLS)
                if (s.Kind != "passive" && !s.Gather && !s.BasicSub && (s.Cd == 0 || double.IsNaN(s.Cd)))
                {
                    s.Cast = Js.ParseFloat(Js.Fixed(s.Cast / ATK_SPEED, 3));
                    s.Coef = Js.ParseFloat(Js.Fixed(s.Coef / ATK_SPEED, 3));
                    // Bảng theo cấp (LvTab) cũng chia như trường thường, để số từng cấp khớp số nội suy
                    if (s.LvTab != null)
                        foreach (var key in new[] { "Cast", "Coef" })
                            if (s.LvTab.TryGet(key, out var arr) && arr != null)
                            {
                                var na = new double[arr.Length];
                                for (int i = 0; i < arr.Length; i++) na[i] = Js.ParseFloat(Js.Fixed(arr[i] / ATK_SPEED, 3));
                                s.LvTab[key] = na;
                            }
                    foreach (var h in new[] { s.Hi, s.Top })
                    {
                        if (h == null) continue;
                        if (h.Cast.HasValue) h.Cast = Js.ParseFloat(Js.Fixed(h.Cast.Value / ATK_SPEED, 3));
                        if (h.Coef.HasValue) h.Coef = Js.ParseFloat(Js.Fixed(h.Coef.Value / ATK_SPEED, 3));
                    }
                }
            // Chiêu kiểu cũ (Tân Thủ, phái chưa làm lại) viết theo thang cũ X% × 1,5: đổi sang thang JX2 (nền chiến đấu JX2 23/12/2026)
            foreach (var s in SKILLS)
                if (s.Kind != "passive" && s.Coef > 0 && !SkillsJx2.IsJx(s.Branch))
                {
                    s.Coef = Js.ParseFloat(Js.Fixed(s.Coef / OLD_KX, 3));
                    foreach (var h in new[] { s.Hi, s.Top }) if (h?.Coef != null) h.Coef = Js.ParseFloat(Js.Fixed(h.Coef.Value / OLD_KX, 3));
                }
            // Chiêu sinh từ JX2 (mọi nhánh, SkillsJx2.IsJx) có Impact chỉ để đặt mốc trúng theo dữ liệu JX2, không phải niệm ấn: không nhân CHANT_DMG
            foreach (var s in SKILLS)
                if (s.Impact.HasValue && s.Coef > 0 && !s.Qi.HasValue && !SkillsJx2.IsJx(s.Branch))
                {
                    s.Coef = Js.ParseFloat(Js.Fixed(s.Coef * CHANT_DMG, 3));
                    foreach (var h in new[] { s.Hi, s.Top }) if (h?.Coef != null) h.Coef = Js.ParseFloat(Js.Fixed(h.Coef.Value * CHANT_DMG, 3));
                }
            SKILL = new JsMap<SkillDef>();
            foreach (var s in SKILLS) SKILL[s.Id] = s;
            foreach (var id in NEED_PET) if (SKILL[id] != null) SKILL[id].NeedPet = true;
            foreach (var kv in CD_OVER) if (SKILL[kv.Key] != null) SKILL[kv.Key].Cd = kv.Value;
            OPEN = Array.FindAll(JOINABLE, s => !CLOSED_SECTS.Contains(s));
        }
        /// <summary>
        /// Phái, nhánh tạm đóng (chủ dự án chốt 02/01/2027: Ngũ Độc quá mạnh so với phái khác, Thúy Yên Linh Nữ): không bái sư, không chuyển sang
        /// bằng Tu Luyện Châu, bot không mang (hồ sơ bot thuộc phái, nhánh đóng đổi sang nhánh còn mở, OpenAlt); nhân vật người chơi đang thuộc
        /// phái, nhánh đó giữ nguyên
        /// </summary>
        public static readonly HashSet<string> CLOSED_SECTS = new HashSet<string> { "ngudoc" }, CLOSED_BRANCHES = new HashSet<string> { "jx30" };
        public static bool Closed(string sect, string branch = null) => sect != null && CLOSED_SECTS.Contains(sect) || !string.IsNullOrEmpty(branch) && CLOSED_BRANCHES.Contains(branch);
        /// <summary>Phái bái sư được và còn mở (JOINABLE trừ CLOSED_SECTS)</summary>
        public static readonly string[] OPEN;
        /// <summary>Nhánh còn mở của phái</summary>
        public static List<BranchDef> OpenBranchesOf(string sect) => BRANCHES.FindAll(b => b.Sect == sect && !CLOSED_BRANCHES.Contains(b.Id));
        /// <summary>
        /// Phái, nhánh thay cho hồ sơ bot mang phái, nhánh đã đóng: cố định theo id. Phái còn mở mà chỉ đóng một nhánh thì sang nhánh còn mở
        /// của chính phái đó; phái đóng thì xoay qua các nhánh còn mở của phái hợp giới tính
        /// </summary>
        public static (string Sect, string Branch) OpenAlt(string id, bool female, string sect = null)
        {
            var c = sect != null && !CLOSED_SECTS.Contains(sect) ? OpenBranchesOf(sect) : new List<BranchDef>();
            if (c.Count == 0) foreach (var s in OPEN)
            {
                var sd = SECTS[s]; if (sd == null || !string.IsNullOrEmpty(sd.Gender) && sd.Gender != (female ? "nu" : "nam")) continue;
                // Như dàn bot gốc: Thiếu Lâm chỉ nam, Nga Mi, Thúy Yên chỉ nữ (dáng đồ theo giới, TangKiem)
                if (female ? s == "thieulam" : s == "ngami" || s == "thuyyen") continue;
                c.AddRange(OpenBranchesOf(s));
            }
            uint h = 2166136261; foreach (char ch in id ?? "") { h ^= ch; h *= 16777619; }
            var x = c[(int)(h % (uint)c.Count)]; return (x.Sect, x.Id);
        }
        /// <summary>
        /// Hồi chiêu (giây) chủ dự án chỉnh lại cho chiêu sinh từ JX2, đè Cd của SkillsJx2 (tệp sinh, không sửa tay) lúc nạp: Thiếu Lâm Long Trảo
        /// Thủ 60 → 45 giây (02/01/2027)
        /// </summary>
        public static readonly Dictionary<string, double> CD_OVER = new Dictionary<string, double> { ["jx43"] = 45 };
        /// <summary>Chiêu nổ cương thi của chính mình (SkillDef.NeedPet): Thi Bộc Đại Pháp của Tà Hiệp</summary>
        static readonly string[] NEED_PET = { "jx369" };

        /// <summary>Thứ tự ô kỹ năng trên thanh: 1..5 là chủ động, ô cuối là tâm pháp</summary>
        public static List<SkillDef> SectSkills(string s) => SKILLS.FindAll(k => k.Sect == s);
        /// <summary>Các phái bái sư được (trừ Tân Thủ): năm phái gốc rồi tới các phái sinh từ JX2 (SkillsJx2.SECTS, nối trong hàm dựng tĩnh)</summary>
        public static readonly string[] JOINABLE = { "thieulam", "vodang", "ngami", "duongmon", "ngudoc" };
        public const double SKILL_MAX = 10;
        public static double SkillCoef(SkillDef d, double lv) => d.Coef * (1 + 0.08 * (lv - 1));

        /* ---------- Nhánh (vo-cong.md mục 1, 7; file từng phái ở docs/thiet-ke/mon-phai/) ---------- */
        /// <summary>
        /// Nhánh (hệ phái) của mọi phái: nạp từ SkillsJx2.BRANCHES trong hàm dựng tĩnh (sinh từ JX2, kể cả Võ Tông, Đạo Gia).
        /// Phái có nhánh thì bái sư phải chọn nhánh; thứ tự trong bảng là thứ tự hiện trên bảng bái sư.
        /// </summary>
        public static readonly List<BranchDef> BRANCHES = new List<BranchDef>
        {
        };
        public static List<BranchDef> BranchesOf(string sect) => BRANCHES.FindAll(b => b.Sect == sect);
        public static BranchDef Branch(string sect, string id) => string.IsNullOrEmpty(id) ? null : BRANCHES.Find(b => b.Sect == sect && b.Id == id);
        /// <summary>Phái có nhánh mà nhân vật chưa chọn: chưa có chiêu nào, phải chọn nhánh (miễn phí) mới đánh được</summary>
        public static bool NeedBranch(string sect, string branch) => string.IsNullOrEmpty(branch) && BranchesOf(sect).Count > 0;
        /// <summary>Bộ chiêu đang dùng: chiêu của nhánh đang theo, hoặc bộ chiêu cũ của phái chưa làm lại. Phần tử đầu là đòn thường.</summary>
        /// <summary>Bộ chiêu của phái (nhánh) do sư phụ dạy; chiêu mật tịch (SkillDef.Book) không nằm ở đây, xem BookOf</summary>
        public static List<SkillDef> Of(string sect, string branch)
        {
            if (BranchesOf(sect).Count == 0) return SKILLS.FindAll(k => k.Sect == sect && !k.Book);
            return SKILLS.FindAll(k => k.Sect == sect && k.Branch == branch && !string.IsNullOrEmpty(branch) && !k.Book);
        }
        /// <summary>Chiêu mật tịch của nhánh (đợt MT3): có khi mang cuốn mật tịch đã lĩnh hội từ 1 thành</summary>
        public static List<SkillDef> BookOf(string sect, string branch) => SKILLS.FindAll(k => k.Book && k.Sect == sect && k.Branch == branch);
        /// <summary>
        /// Chiêu tung quanh thân, không cần mục tiêu (tăng sức, hồi máu, triệu hồi, đánh quanh thân, đặt bẫy, chiêu bắn kèm thế đứng như
        /// Kỳ Môn Thuẫn): bấm phím tắt là dùng luôn
        /// </summary>
        public static bool SelfCast(SkillDef s) => s.Kind == "buff" || s.Kind == "heal" || s.Kind == "summon" || s.Kind == "nova" || s.Trap || (s.Kind == "bolt" && s.Buff != null);
        /// <summary>Đòn thường của bộ chiêu đang dùng; null khi chưa có chiêu (chưa chọn nhánh)</summary>
        public static SkillDef Basic(string sect, string branch) { var l = Of(sect, branch); return l.Count > 0 ? l[0] : null; }
        /// <summary>Chiêu này thuộc bộ chiêu đang dùng (chiêu của nhánh khác giữ cấp nhưng không có tác dụng)</summary>
        public static bool InUse(SkillDef s, string sect, string branch) => s != null && (s.Branch == null || (s.Sect == sect && s.Branch == branch));
        /// <summary>Loại đòn, tiềm năng chính, tỉ lệ cộng điểm, tầm đánh: theo nhánh nếu có, không thì theo phái</summary>
        public static string DmgOf(string sect, string branch) => Branch(sect, branch)?.Dmg ?? SECTS[sect].Dmg;
        public static string MainOf(string sect, string branch) => Branch(sect, branch)?.Main ?? SECTS[sect].Main;
        public static JsMap<double> RatioOf(string sect, string branch) => Branch(sect, branch)?.Ratio ?? SECTS[sect].Ratio;
        public static List<string> SubOf(string sect, string branch) => Branch(sect, branch)?.Sub ?? SECTS[sect].Sub;
        /// <summary>Chỉ số của khóa hệ số theo thuộc tính (SkillDef.PassiveK, BuffK): điểm lực đánh, phòng ngoại, phòng nội, chính xác</summary>
        public static readonly string[] K_STATS = { "dmg", "pdef", "mdef", "acc", "haste", "maxdmg", "atkp", "mpregen", "burst", "atkbufft", "defbufft" };
        /// <summary>K_HASTE: tốc thi triển (phần) mỗi điểm tiềm năng (JX2 state_burst_enhance_rate c: Võ Đang Kiếm Kinh 0,05% Thân pháp), trần theo Passive "hasteCap" của chiêu</summary>
        /// <summary>K_MAXDMG: tỉ lệ sát thương tối đa (phần) mỗi điểm tiềm năng (Thiên Hỏa Diễm Dương 0,01% Thân pháp), chỉ dùng cho tăng sức (BuffK)</summary>
        /// <summary>K_ATKP: lực đánh phần trăm mỗi điểm tiềm năng, kẹp trần theo khóa BuffK "atkp.cap" (Sát ý); K_MPREGEN: hồi nội lực mỗi giây (phần) mỗi điểm (Độ Nguyên Quyết)</summary>
        /// <summary>K_ATKBUFFT, K_DEFBUFFT: thời gian hỗ trợ tấn công, phòng thủ tăng (phần) mỗi điểm tiềm năng (Ngọc Nữ Tâm Kinh 0,2% Thân pháp), vào Stats.AtkBuffT, DefBuffT</summary>
        public const int K_DMG = 0, K_PDEF = 1, K_MDEF = 2, K_ACC = 3, K_HASTE = 4, K_MAXDMG = 5, K_ATKP = 6, K_MPREGEN = 7, K_BURST = 8, K_ATKBUFFT = 9, K_DEFBUFFT = 10;
        /// <summary>Khóa K_STATS lưu phần mỗi điểm (in "x% mỗi điểm", không làm tròn xuống thành điểm); còn lại là điểm mỗi điểm tiềm năng</summary>
        public static bool PctK(int st) => st == K_HASTE || st == K_BURST || st == K_MAXDMG || st == K_ATKP || st == K_MPREGEN || st == K_ATKBUFFT || st == K_DEFBUFFT;
        /// <summary>
        /// Tách khóa "&lt;chỉ số&gt;.&lt;tiềm năng&gt;" thành chỉ số trong K_STATS và tiềm năng trong Attrs.ATTR_IDS, không cắt chuỗi (calcStats gọi
        /// rất nhiều); khóa lạ thì false
        /// </summary>
        public static bool SplitK(string key, out int stat, out int attr)
        {
            stat = attr = -1; int dot = key?.IndexOf('.') ?? -1; if (dot <= 0) return false;
            for (int i = 0; i < K_STATS.Length; i++) if (K_STATS[i].Length == dot && string.CompareOrdinal(key, 0, K_STATS[i], 0, dot) == 0) { stat = i; break; }
            int n = key.Length - dot - 1;
            for (int i = 0; i < Attrs.ATTR_IDS.Length; i++) { var a = Attrs.ATTR_IDS[i]; if (a.Length == n && string.CompareOrdinal(key, dot + 1, a, 0, n) == 0) { attr = i; break; } }
            return stat >= 0 && attr >= 0;
        }
        /// <summary>Vai của một tiềm năng với nhánh: 2 chính, 1 phụ, 0 không thuộc đường cộng của nhánh</summary>
        public static int AttrRole(string sect, string branch, string k)
        {
            if (k == MainOf(sect, branch)) return 2;
            var sub = SubOf(sect, branch); return sub != null && sub.Contains(k) ? 1 : 0;
        }
        /// <summary>
        /// Tác dụng riêng của tiềm năng k với một nhánh, dựng từ dữ liệu (bảng Nhân vật hiện dưới mô tả chung): phần cộng vào công kích
        /// (Sức mạnh hay Nội công theo loại đòn, tâm pháp cộng Thân pháp, Linh hoạt theo Jx2Combat.ATK_EXTRA, tâm pháp PassiveK) và các
        /// chiêu có hệ số theo tiềm năng này (AttrK, DpsK). Rỗng khi tiềm năng không có tác dụng riêng với nhánh
        /// </summary>
        public static string AttrNote(string sect, string branch, string k)
        {
            if (string.IsNullOrEmpty(sect) || SECTS[sect] == null) return "";
            string N(double x) => Js.Num(Math.Round(x * 100) / 100).Replace('.', ',');
            bool noi = DmgOf(sect, branch) == "noi"; string kind = noi ? "nội công" : "ngoại công";
            Jx2Combat.ATK_EXTRA.TryGetValue(branch ?? "", out var ex);
            var parts = new List<string>();
            double atk = k == (noi ? "noinang" : "coluc") ? (ex?[0] ?? 1) : k == "phanxa" ? (ex?[1] ?? 0) : k == "cambien" ? (ex?[2] ?? 0) : 0;
            if (atk > 0) parts.Add("mỗi điểm cộng " + N(atk) + " " + kind + (k == "phanxa" || k == "cambien" ? " nhờ tâm pháp của hệ" : ""));
            var hit = new List<string>();
            // Cùng thứ tự K_STATS (dmg, pdef, mdef, acc, haste, maxdmg, atkp, mpregen, burst, atkbufft, defbufft); trước chỉ có năm tên nên tâm
            // pháp có khóa maxdmg, atkp, mpregen, burst làm bảng Nhân vật ném IndexOutOfRange (Văn Sức vòng D, 25/12/2026)
            string[] what = { "sát thương", "ngoại phòng", "nội phòng", "chính xác", "tốc đánh", "sát thương tối đa", "công kích", "hồi nội lực", "tốc xuất chiêu",
                "thời gian hỗ trợ tấn công", "thời gian hỗ trợ phòng thủ" };
            // Khóa lưu phần (PctK) in phần trăm mỗi điểm: 0,002 là 0,2%, không làm tròn thành 0
            string NK(int st, double x) => PctK(st) ? Js.Num(Math.Round(x * 10000) / 100).Replace('.', ',') + "%" : N(x);
            foreach (var s in Of(sect, branch))
            {
                // Tâm pháp luôn có tác dụng, tăng sức chỉ khi đang vận: cộng theo thuộc tính lúc tung chiêu
                foreach (var (map, when) in new[] { (s.Hi?.PassiveK ?? s.PassiveK, ""), (s.Hi?.BuffK ?? s.BuffK, " khi vận") })
                {
                    if (map == null) continue;
                    foreach (var kv in map)
                        if (SplitK(kv.Key, out int st, out int ai) && Attrs.ATTR_IDS[ai] == k && kv.Value > 0 && st < what.Length) parts.Add(s.Name + when + " cộng thêm " + NK(st, kv.Value) + " " + what[st] + " mỗi điểm");
                }
                var ak = s.Hi?.AttrK ?? s.AttrK; var dk = s.Hi?.DpsK ?? s.DpsK;
                if ((ak != null && ak[k] > 0) || (dk != null && dk[k] > 0)) hit.Add(s.Name);
            }
            var b = Branch(sect, branch); string who = b != null ? SECTS[sect].Name + " " + b.Name : SECTS[sect].Name;
            string r = parts.Count > 0 ? "Với " + who + ", " + string.Join(", ", parts) + "." : "";
            if (hit.Count > 0)
                r += (r.Length > 0 ? " " : "") + "Chiêu mạnh lên theo tiềm năng này: " + string.Join(", ", hit.GetRange(0, Math.Min(3, hit.Count)))
                    + (hit.Count > 3 ? " và " + (hit.Count - 3) + " chiêu khác." : ".");
            return r;
        }
        /// <summary>
        /// Trần mềm khi auto cộng điểm (chien-dau-jx2.md mục Tiềm năng theo hệ phái): một tiềm năng trong đường cộng có từ mức này trở lên thì
        /// điểm dồn sang các tiềm năng còn dưới mức; tất cả đã tới thì lại chia theo tỉ lệ
        /// </summary>
        public const double ATTR_SOFT = 350;
        /// <summary>
        /// Bốn tiềm năng tự phân mới chỉ nhận điểm của auto, người chơi ảo khi tiềm năng chính của nhánh đã có từ mức này (bằng trần mềm), để lúc
        /// đầu điểm vẫn dồn vào tiềm năng chính, phụ như trước [Đ]
        /// </summary>
        public const double COMBAT_FROM = ATTR_SOFT;
        /// <summary>Trọng số gốc mỗi tiềm năng mới trong tỉ lệ chia (tỉ lệ nhánh: chính 3, phụ 2 hoặc 1), tiềm năng hợp vai nhánh gấp đôi [Đ]</summary>
        public const double COMBAT_W = 0.3;
        /// <summary>Trọng số tiềm năng phụ khi người chơi ảo (Chars.BuildFighter) chia phần sau tiềm năng chính giữa tiềm năng phụ và tiềm năng mới</summary>
        public const double FIGHTER_SUB_W = 2;
        /// <summary>
        /// Trọng số bốn tiềm năng mới của một nhánh khi auto, người chơi ảo chia điểm [Đ]: mỗi tiềm năng COMBAT_W; nhánh nội công thêm cho Khí Hải
        /// (tốn nội lực, hồi phục nội lực), nhánh cận chiến thêm cho Ý Chí (đứng giữa đòn, dính khống chế), nhánh có từ một phần tư chiêu chủ động gây hiệu
        /// ứng xấu (choáng, định thân, ngủ, câm, làm chậm, độc) thêm cho Linh Thức, nhánh đánh xa thêm cho Thân Ảnh (né đòn khi thả diều). Dựng một
        /// lần mỗi nhánh; bảng trả về chỉ để đọc
        /// </summary>
        public static JsMap<double> CombatRatio(string sect, string branch)
        {
            string key = (sect ?? "") + "/" + (branch ?? "");
            lock (combatRatio) { if (combatRatio.TryGetValue(key, out var hit)) return hit; }
            var r = CombatRatioOf(sect, branch);
            lock (combatRatio) combatRatio[key] = r;
            return r;
        }
        static readonly Dictionary<string, JsMap<double>> combatRatio = new Dictionary<string, JsMap<double>>();
        static JsMap<double> CombatRatioOf(string sect, string branch)
        {
            var r = new JsMap<double>(); foreach (var k in Attrs.COMBAT4) r[k] = COMBAT_W;
            if (string.IsNullOrEmpty(sect) || SECTS[sect] == null) return r;
            if (DmgOf(sect, branch) == "noi") r["khihai"] += COMBAT_W;
            string role = Branch(sect, branch)?.Role ?? SECTS[sect].Role ?? "";
            if (role.Contains("cận chiến")) r["ychi"] += COMBAT_W;
            if (role.Contains("xa")) r["thananh"] += COMBAT_W;
            int act = 0, ctl = 0;
            foreach (var s in Of(sect, branch))
            {
                if (s.Kind == "passive") continue; act++;
                var d = s.Hi?.Debuff ?? s.Debuff; var d2 = s.Hi?.Debuff2 ?? s.Debuff2;
                if (Ctl(d) || Ctl(d2)) ctl++;
            }
            if (act > 0 && ctl * 4 >= act) r["linhthuc"] += COMBAT_W;
            return r;
        }
        /// <summary>Hiệu ứng xấu có khống chế, làm chậm hay độc (CombatRatio đếm chiêu khống chế của nhánh)</summary>
        static bool Ctl(Buff d) => d != null && (d.Stun == true || d.Root == true || d.Sleep == true || d.Silence == true || (d.Slow ?? 0) > 0 || (d.Dps ?? 0) > 0 || (d.DpsFlat ?? 0) > 0);
        /// <summary>
        /// Chia pts điểm tiềm năng theo tỉ lệ gợi ý của nhánh (RatioOf), tính cả điểm đã cộng (have, theo Attrs.ATTR_IDS): mỗi điểm vào tiềm
        /// năng thiếu nhất so với tỉ lệ, bỏ qua tiềm năng đã chạm ATTR_SOFT khi còn tiềm năng dưới mức; phần lẻ vào tiềm năng chính.
        /// Auto, Thử võ công, người chơi ảo và đồng đội dùng chung
        /// </summary>
        /// <summary>start: điểm khởi đầu của mỗi tiềm năng tính vào trần phân điểm (1 sau bái sư, Chars.StartOf); 0 giữ trần cũ</summary>
        public static JsMap<double> AttrSplit(JsMap<double> have, string sect, string branch, double pts, double rebirth = 0, double start = 0)
        {
            double cap = Attrs.AllocCap(rebirth) - start;
            var r = RatioOf(sect, branch); var add = new JsMap<double>(); if (r == null || !(pts > 0)) return add;
            var ks = r.Keys(); int n = (int)Math.Floor(pts);
            // Bốn tiềm năng tự phân mới (Attrs.COMBAT4) chen vào sau khi tiềm năng chính chạm COMBAT_FROM, trọng số theo vai nhánh (CombatRatio) [Đ]
            string main = MainOf(sect, branch); var cw = CombatRatio(sect, branch);
            for (int i = 0; i < n; i++)
            {
                string best = null; double bv = 0; bool soft = false;
                // Chỉ tiềm năng tự phân được (Attrs.Allocatable); trần mềm chỉ xét các tiềm năng trong tỉ lệ của nhánh
                foreach (var k in ks) if (r[k] > 0 && Attrs.Allocatable(k) && (have?[k] ?? 0) + add[k] < Math.Min(ATTR_SOFT, cap)) { soft = true; break; }
                foreach (var k in ks)
                {
                    // Trần điểm tự phân mỗi tiềm năng (Attrs.AllocCap)
                    double w = r[k], v = (have?[k] ?? 0) + add[k]; if (!(w > 0) || !Attrs.Allocatable(k) || v >= cap || (soft && v >= ATTR_SOFT)) continue;
                    double q = v / w; if (best == null || q < bv) { best = k; bv = q; }
                }
                // Tiềm năng mới không bị trần mềm giữ lại, chỉ dừng ở trần tự phân
                if ((have?[main] ?? 0) + add[main] >= Math.Min(COMBAT_FROM, cap))
                    foreach (var kv in cw)
                    {
                        if (r.Has(kv.Key)) continue;
                        double v = (have?[kv.Key] ?? 0) + add[kv.Key]; if (!(kv.Value > 0) || v >= cap) continue;
                        double q = v / kv.Value; if (best == null || q < bv) { best = kv.Key; bv = q; }
                    }
                // Mọi tiềm năng trong tỉ lệ đã chạm trần: dồn sang tiềm năng JX2 khác đang thấp nhất (JX2 không cho quá trần mỗi tiềm năng)
                if (best == null)
                    foreach (var k in Attrs.ATTR_IDS)
                    {
                        double v = (have?[k] ?? 0) + add[k]; if (!Attrs.Allocatable(k) || v >= cap) continue;
                        if (best == null || v < bv) { best = k; bv = v; }
                    }
                if (best == null) break;
                add[best] += 1;
            }
            double left = pts - n; if (left > 0) add[MainOf(sect, branch)] += left;
            return add;
        }
        public static double RangeOf(string sect, string branch) => Branch(sect, branch)?.Range ?? SECTS[sect].Range;

        /// <summary>
        /// Nhánh mà mỗi kích sát thương của chiêu gieo lên tầng riêng (chủ dự án báo 31/12/2026): Nga My Tục Gia (cầm khúc, Bích Hải), Thúy Yên
        /// Vũ Tiên (vũ đạo). Nhánh khác gieo một lần lúc tung, tầng thay thức cuối
        /// </summary>
        public static readonly HashSet<string> UP_EACH = new HashSet<string> { "jx9", "jx29" };
        /// <summary>
        /// Chiêu có nhiều kích sát thương (vùng theo nhịp, đòn nhiều nhịp) ở nhánh UP_EACH và có tầng: mỗi kích gieo tầng 3 trước rồi tầng 2, kích
        /// nào lên tầng thì kích đó mang hệ số, hiệu ứng của tầng. Điệu cổ vũ, chiêu tăng sức vẫn gieo một lần lúc tung
        /// </summary>
        public static bool UpPerHit(SkillDef s) => s?.Ups != null && s.Ups.Length > 0 && s.Branch != null && UP_EACH.Contains(s.Branch) && !s.DanceBuff
            && s.Kind != "buff" && s.Kind != "heal" && ((s.Ticks ?? 0) > 0 || s.Beats != null && s.Beats.Length > 1);

        /* ---------- Cấp chiêu kiểu mới (vo-cong.md mục 6, 7) ---------- */
        public static bool IsNew(SkillDef s) => s.Max.HasValue;
        public static double MaxLv(SkillDef s) => s.Max ?? SKILL_MAX;
        /// <summary>
        /// Cấp nhân vật cần để có cấp chiêu k. Chiêu sinh từ JX2 đọc SkillDef.Lv (cấp học theo script sư phụ JX2); chiêu kiểu mới khác:
        /// cấp mở + bước × (k − 1), bước = min(3, (125 − cấp mở) / (cấp tối đa − 1)). Chiêu kiểu cũ (Tân Thủ): mỗi tầng thêm 2 cấp.
        /// </summary>
        public static double NeedLvl(SkillDef s, double k)
        {
            // Chiêu sinh từ JX2: cấp học từng cấp chiêu theo script sư phụ (SkillDef.Lv)
            if (s.Lv != null && k >= 1 && k <= s.Lv.Length) return s.Lv[(int)k - 1];
            if (!IsNew(s)) return s.Unlock + (k - 1) * 2 - (k > 1 ? 1 : 0);
            double step = Math.Min(3, (World.LEVEL_MAX - s.Unlock) / (s.Max.Value - 1));
            return Math.Ceiling(s.Unlock + step * (k - 1) - 1e-9);
        }

        static readonly Dictionary<string, SkillDef[]> LV = new Dictionary<string, SkillDef[]>();
        /// <summary>
        /// Số liệu của chiêu ở cấp lv (đã nội suy, có bộ đệm). Chiêu kiểu cũ trả chính nó: hệ số theo cấp của chúng tính ở chỗ dùng
        /// (SkillCoef, thời gian tăng sức…). Chiêu kiểu mới trả bản sao có Range, Radius, Cd, Mp, Cast, Coef, Buff, Debuff, Passive
        /// đúng cấp; đừng sửa bản sao đó.
        /// </summary>
        public static SkillDef At(SkillDef s, double lv)
        {
            if (!IsNew(s)) return s;
            int max = (int)s.Max.Value, l = (int)Math.Max(1, Math.Min(max, Math.Round(lv)));
            if (!LV.TryGetValue(s.Id, out var arr)) LV[s.Id] = arr = new SkillDef[max + 1];
            return arr[l] ?? (arr[l] = Build(s, l));
        }
        static SkillDef Build(SkillDef s, int l)
        {
            // Mốc: cấp 1 là trường thường, cấp 20 là Hi, cấp 30 là Top (chỉ trấn phái); trường mốc để null là giữ như mốc trước
            double hiLv = Math.Min(20, s.Max.Value), t1 = hiLv > 1 ? (Math.Min(l, hiLv) - 1) / (hiLv - 1) : 1, t2 = l > 20 ? (l - 20) / (s.Max.Value - 20) : 0;
            var h = s.Hi ?? new SkillLv(); var top = s.Top ?? new SkillLv();
            double V(double a, double? b, double? c) { double v = a + ((b ?? a) - a) * t1; return l > 20 ? v + ((c ?? b ?? a) - v) * t2 : v; }
            double? N(double? a, double? b, double? c) => a.HasValue ? V(a.Value, b, c) : (double?)null;
            var r = s.CloneDef(); r.AtLv = l;
            r.Range = V(s.Range, h.Range, top.Range); r.Radius = V(s.Radius, h.Radius, top.Radius); r.Cd = V(s.Cd, h.Cd, top.Cd);
            r.Mp = Math.Round(V(s.Mp, h.Mp, top.Mp)); r.Cast = V(s.Cast, h.Cast, top.Cast); r.Coef = V(s.Coef, h.Coef, top.Coef);
            r.Flat = N(s.Flat, h.Flat, top.Flat); r.FlatNpc = N(s.FlatNpc, h.FlatNpc, top.FlatNpc);
            r.Push = N(s.Push, h.Push, top.Push); r.HpPct = N(s.HpPct, h.HpPct, top.HpPct); r.Count = N(s.Count, h.Count, top.Count); r.Spread = N(s.Spread, h.Spread, top.Spread); r.Heal = N(s.Heal, h.Heal, top.Heal);
            r.Ticks = s.Ticks.HasValue ? Math.Round(V(s.Ticks.Value, h.Ticks, top.Ticks)) : (double?)null; r.Every = N(s.Every, h.Every, top.Every);
            r.Buff = LerpBuff(s.Buff, h.Buff, top.Buff, V); r.Debuff = LerpBuff(s.Debuff, h.Debuff, top.Debuff, V); r.Debuff2 = LerpBuff(s.Debuff2, h.Debuff2, top.Debuff2, V);
            r.Drain = N(s.Drain, h.Drain, top.Drain); r.MpP = N(s.MpP, h.MpP, top.MpP);
            r.DefAdd = N(s.DefAdd, h.DefAdd, top.DefAdd); r.CoefNpc = N(s.CoefNpc, h.CoefNpc, top.CoefNpc); r.PushP = N(s.PushP, h.PushP, top.PushP);
            r.Sk = N(s.Sk, h.Sk, top.Sk);
            r.HpCost = N(s.HpCost, h.HpCost, top.HpCost); r.RayK = N(s.RayK, h.RayK, top.RayK); r.ThornsIgnore = N(s.ThornsIgnore, h.ThornsIgnore, top.ThornsIgnore); r.WpnK = N(s.WpnK, h.WpnK, top.WpnK);
            r.AttrK = LerpMap(s.AttrK, h.AttrK, top.AttrK, V); r.DpsK = LerpMap(s.DpsK, h.DpsK, top.DpsK, V); r.DebuffK = LerpMap(s.DebuffK, h.DebuffK, top.DebuffK, V);
            r.PassiveK = LerpMap(s.PassiveK, h.PassiveK, top.PassiveK, V); r.BuffK = LerpMap(s.BuffK, h.BuffK, top.BuffK, V);
            if (s.Passive != null)
            {
                r.Passive = new JsMap<double>();
                foreach (var kv in s.Passive)
                {
                    double? b = h.Passive != null && h.Passive.TryGet(kv.Key, out var hb) ? hb : (double?)null;
                    double? c = top.Passive != null && top.Passive.TryGet(kv.Key, out var tc) ? tc : (double?)null;
                    r.Passive[kv.Key] = V(kv.Value, b, c);
                }
                // Trị số đúng từng cấp của JX2 (SkillDef.PassiveLv) thay cho nội suy
                if (s.PassiveLv != null) foreach (var kv in s.PassiveLv) if (kv.Value != null && kv.Value.Length > 0) r.Passive[kv.Key] = kv.Value[Math.Min(l, kv.Value.Length) - 1];
            }
            // Trị số đúng từng cấp của JX2 cho các trường lệch đường thẳng (SkillDef.LvTab)
            if (s.LvTab != null) foreach (var kv in s.LvTab) if (kv.Value != null && kv.Value.Length > 0) SetLv(r, kv.Key, kv.Value[Math.Min(l, kv.Value.Length) - 1]);
            return r;
        }
        /// <summary>Đặt một trường của chiêu đã dựng theo khóa của SkillDef.LvTab; false là khóa chưa hỗ trợ (test kiểm mọi khóa sinh ra)</summary>
        public static bool SetLv(SkillDef r, string key, double v)
        {
            int dot = key.IndexOf('.');
            if (dot < 0)
            {
                switch (key)
                {
                    case "Range": r.Range = v; break; case "Radius": r.Radius = v; break; case "Cd": r.Cd = v; break; case "Mp": r.Mp = Math.Round(v); break;
                    case "Cast": r.Cast = v; break; case "Coef": r.Coef = v; break; case "Flat": r.Flat = v; break; case "FlatNpc": r.FlatNpc = v; break;
                    case "Push": r.Push = v; break; case "Count": r.Count = v; break; case "Spread": r.Spread = v; break; case "Heal": r.Heal = v; break;
                    case "Ticks": r.Ticks = Math.Round(v); break; case "Every": r.Every = v; break;
                    // ô sát khí mỗi lần tung của chiêu trấn phái theo cấp (SkillDef.Sk)
                    case "Sk": r.Sk = v; break;
                    case "HpPct": r.HpPct = v; break; case "MaxHit": r.MaxHit = Math.Round(v); break;
                    case "Drain": r.Drain = v; break; case "MpP": r.MpP = v; break;
                    case "DefAdd": r.DefAdd = v; break; case "CoefNpc": r.CoefNpc = v; break; case "PushP": r.PushP = v; break;
                    case "HpCost": r.HpCost = v; break; case "RayK": r.RayK = v; break; case "Pen": r.Pen = v; break;
                    case "SubCount": r.SubCount = Math.Round(v); break; case "Stealth": r.Stealth = v; break;
                    case "Throw": r.Throw = v; break; case "ThornsIgnore": r.ThornsIgnore = v; break; case "LinkP": r.LinkP = v; break; case "WpnK": r.WpnK = v; break;
                    // số nhịp theo cấp (Liên Xạ Thuật 3 → 7 mũi): cắt mảng nhịp còn chừng này nhịp đầu
                    case "BeatN": { int n = (int)Math.Round(v); if (r.Beats == null || n < 1 || n > r.Beats.Length) return false; if (n < r.Beats.Length) r.Beats = r.Beats[..n]; break; }
                    default: return false;
                }
                return true;
            }
            string head = key.Substring(0, dot), f = key.Substring(dot + 1);
            // Nhịp theo cấp ("Beats.<i>.KF", "Beats.<i>.KA", "Beats.<i>.K", thời điểm "Beats.<i>.At"): chép mảng nhịp và nhịp đó trước khi đặt
            if (head == "Beats")
            {
                int d3 = f.IndexOf('.'); if (d3 < 0 || !int.TryParse(f.Substring(0, d3), out int bi) || r.Beats == null || bi < 0) return false;
                // nhịp đã cắt theo số nhịp của cấp này (BeatN: Liên Xạ Thuật cấp 1 còn 3 mũi): bỏ qua
                if (bi >= r.Beats.Length) return true;
                var bs = (Beat[])r.Beats.Clone(); var bt = bs[bi].Clone(); bs[bi] = bt; r.Beats = bs;
                switch (f.Substring(d3 + 1)) { case "K": bt.K = v; break; case "KA": bt.KA = v; break; case "KF": bt.KF = v; break; case "At": bt.At = v; break; default: return false; }
                return true;
            }
            // Tầng chiêu theo cấp ("Ups.<i>.Debuff.<trường>", "Ups.<i>.K": Bá Vương Tạ Giáp tầng 2 giảm phòng 16% tới 36%): chép mảng tầng và
            // tầng đó trước khi đặt, vì bản dựng theo cấp dùng chung mảng Ups với chiêu gốc
            if (head == "Ups")
            {
                int d2 = f.IndexOf('.'); if (d2 < 0 || !int.TryParse(f.Substring(0, d2), out int ui) || r.Ups == null || ui < 0 || ui >= r.Ups.Length) return false;
                string uf = f.Substring(d2 + 1); var ups = (SkillUp[])r.Ups.Clone(); var u = ups[ui].Clone(); ups[ui] = u; r.Ups = ups;
                if (uf == "K") { u.K = v; return true; }
                if (uf.StartsWith("Debuff.", StringComparison.Ordinal)) { u.Debuff = u.Debuff?.Clone(); return u.Debuff != null && u.Debuff.SetNum(uf.Substring(7), v); }
                if (uf.StartsWith("Buff.", StringComparison.Ordinal)) { u.Buff = u.Buff?.Clone(); return u.Buff != null && u.Buff.SetNum(uf.Substring(5), v); }
                return false;
            }
            JsMap<double> M(JsMap<double> m) { m = m ?? new JsMap<double>(); m[f] = v; return m; }
            switch (head)
            {
                case "Buff": return r.Buff != null && r.Buff.SetNum(f, v);
                case "Debuff": return r.Debuff != null && r.Debuff.SetNum(f, v);
                case "Debuff2": return r.Debuff2 != null && r.Debuff2.SetNum(f, v);
                case "DebuffK": r.DebuffK = M(r.DebuffK); return true;
                case "AttrK": r.AttrK = M(r.AttrK); return true;
                case "DpsK": r.DpsK = M(r.DpsK); return true;
                case "BuffK": r.BuffK = M(r.BuffK); return true;
                case "PassiveK": r.PassiveK = M(r.PassiveK); return true;
                case "Passive": r.Passive = M(r.Passive); return true;
                default: return false;
            }
        }
        static JsMap<double> LerpMap(JsMap<double> a, JsMap<double> b, JsMap<double> c, Func<double, double?, double?, double> v)
        {
            if (a == null) return null;
            var r = new JsMap<double>();
            foreach (var kv in a) r[kv.Key] = v(kv.Value, b != null && b.TryGet(kv.Key, out var x) ? x : (double?)null, c != null && c.TryGet(kv.Key, out var y) ? y : (double?)null);
            return r;
        }
        static Buff LerpBuff(Buff a, Buff b, Buff c, Func<double, double?, double?, double> v)
        {
            if (a == null) return null;
            var r = a.Clone(); b = b ?? new Buff(); c = c ?? new Buff();
            double? N(double? x, double? y, double? z) => x.HasValue ? v(x.Value, y, z) : (double?)null;
            r.Dur = v(a.Dur, b.Dur > 0 ? b.Dur : (double?)null, c.Dur > 0 ? c.Dur : (double?)null);
            r.Pdef = N(a.Pdef, b.Pdef, c.Pdef); r.Mdef = N(a.Mdef, b.Mdef, c.Mdef); r.Dmg = N(a.Dmg, b.Dmg, c.Dmg);
            r.AtkP = N(a.AtkP, b.AtkP, c.AtkP); r.DefP = N(a.DefP, b.DefP, c.DefP); r.Dr = N(a.Dr, b.Dr, c.Dr); r.Haste = N(a.Haste, b.Haste, c.Haste); r.Burst = N(a.Burst, b.Burst, c.Burst);
            r.Crit = N(a.Crit, b.Crit, c.Crit); r.Dodge = N(a.Dodge, b.Dodge, c.Dodge); r.Speed = N(a.Speed, b.Speed, c.Speed);
            r.HpRegenP = N(a.HpRegenP, b.HpRegenP, c.HpRegenP); r.MpRegenP = N(a.MpRegenP, b.MpRegenP, c.MpRegenP); r.Shield = N(a.Shield, b.Shield, c.Shield);
            r.HpMaxP = N(a.HpMaxP, b.HpMaxP, c.HpMaxP);
            r.Acc = N(a.Acc, b.Acc, c.Acc); r.AccP = N(a.AccP, b.AccP, c.AccP); r.Chance = N(a.Chance, b.Chance, c.Chance);
            r.Thorns = N(a.Thorns, b.Thorns, c.Thorns); r.Pen = N(a.Pen, b.Pen, c.Pen); r.PtPen = N(a.PtPen, b.PtPen, c.PtPen); r.HalfDmg = N(a.HalfDmg, b.HalfDmg, c.HalfDmg); r.ManaCost = N(a.ManaCost, b.ManaCost, c.ManaCost); r.MdefP = N(a.MdefP, b.MdefP, c.MdefP); r.PdefP = N(a.PdefP, b.PdefP, c.PdefP); r.Slow = N(a.Slow, b.Slow, c.Slow); r.AtkSlow = N(a.AtkSlow, b.AtkSlow, c.AtkSlow); r.Dps = N(a.Dps, b.Dps, c.Dps);
            r.QiBack = N(a.QiBack, b.QiBack, c.QiBack); r.PShield = N(a.PShield, b.PShield, c.PShield); r.MpGuard = N(a.MpGuard, b.MpGuard, c.MpGuard); r.MpGuardK = N(a.MpGuardK, b.MpGuardK, c.MpGuardK);
            r.LowHp = N(a.LowHp, b.LowHp, c.LowHp); r.LowDefP = N(a.LowDefP, b.LowDefP, c.LowDefP); r.LowMdefP = N(a.LowMdefP, b.LowMdefP, c.LowMdefP);
            r.HurtStun = N(a.HurtStun, b.HurtStun, c.HurtStun); r.HurtSlow = N(a.HurtSlow, b.HurtSlow, c.HurtSlow); r.HurtDown = N(a.HurtDown, b.HurtDown, c.HurtDown);
            r.HurtHeal = N(a.HurtHeal, b.HurtHeal, c.HurtHeal); r.HurtExtend = N(a.HurtExtend, b.HurtExtend, c.HurtExtend);
            r.MShield = N(a.MShield, b.MShield, c.MShield); r.HitHpPct = N(a.HitHpPct, b.HitHpPct, c.HitHpPct); r.MaxDmgP = N(a.MaxDmgP, b.MaxDmgP, c.MaxDmgP); r.AtkTrans = N(a.AtkTrans, b.AtkTrans, c.AtkTrans); r.RandElem = N(a.RandElem, b.RandElem, c.RandElem); r.YinP = N(a.YinP, b.YinP, c.YinP); r.InvEvery = N(a.InvEvery, b.InvEvery, c.InvEvery); r.InvDur = N(a.InvDur, b.InvDur, c.InvDur); r.InvMana = N(a.InvMana, b.InvMana, c.InvMana);
            r.Curse = N(a.Curse, b.Curse, c.Curse); r.CurseDur = N(a.CurseDur, b.CurseDur, c.CurseDur);
            r.CastHurt = N(a.CastHurt, b.CastHurt, c.CastHurt); r.HurtAtkSlow = N(a.HurtAtkSlow, b.HurtAtkSlow, c.HurtAtkSlow); r.PShieldK = N(a.PShieldK, b.PShieldK, c.PShieldK);
            r.CastHurtFlat = N(a.CastHurtFlat, b.CastHurtFlat, c.CastHurtFlat); r.CastHurtAtk = N(a.CastHurtAtk, b.CastHurtAtk, c.CastHurtAtk); r.ChargeP = N(a.ChargeP, b.ChargeP, c.ChargeP); r.ArmorDec = N(a.ArmorDec, b.ArmorDec, c.ArmorDec); r.PdefR = N(a.PdefR, b.PdefR, c.PdefR); r.MdefR = N(a.MdefR, b.MdefR, c.MdefR); r.Cage = N(a.Cage, b.Cage, c.Cage); r.CageHp = N(a.CageHp, b.CageHp, c.CageHp); r.CageHpK = N(a.CageHpK, b.CageHpK, c.CageHpK);
            r.Immune = N(a.Immune, b.Immune, c.Immune); r.DpsFlat = N(a.DpsFlat, b.DpsFlat, c.DpsFlat); r.DpsHpP = N(a.DpsHpP, b.DpsHpP, c.DpsHpP); r.DpsNpcK = N(a.DpsNpcK, b.DpsNpcK, c.DpsNpcK);
            if (a.Wound != null) r.Wound = LerpBuff(a.Wound, b.Wound, c.Wound, v);
            r.CcStun = N(a.CcStun, b.CcStun, c.CcStun); r.CcRoot = N(a.CcRoot, b.CcRoot, c.CcRoot); r.CcKnock = N(a.CcKnock, b.CcKnock, c.CcKnock); r.CcSlow = N(a.CcSlow, b.CcSlow, c.CcSlow);
            r.RepairT = N(a.RepairT, b.RepairT, c.RepairT); r.InCut = N(a.InCut, b.InCut, c.InCut); r.OutExt = N(a.OutExt, b.OutExt, c.OutExt);
            r.AssistK = N(a.AssistK, b.AssistK, c.AssistK); r.KnockHurt = N(a.KnockHurt, b.KnockHurt, c.KnockHurt); r.DodgePt = N(a.DodgePt, b.DodgePt, c.DodgePt);
            return r;
        }
    }

    /// <summary>Nhánh của một phái (hệ phái kiểu VL2): bái sư ở cấp 10 là chọn luôn phái và nhánh</summary>
    public class BranchDef
    {
        public string Id, Sect, Name, Weapon, Role, Desc;
        /// <summary>
        /// Loại đòn (DmgType), tiềm năng chính và phụ (lời sư phụ JX2, chien-dau-jx2.md mục Tiềm năng theo hệ phái), tỉ lệ cộng điểm gợi ý
        /// (auto dùng qua Skills.AttrSplit), tầm đánh (auto dùng để lùi lại)
        /// </summary>
        public string Dmg, Main;
        public List<string> Sub;
        public JsMap<double> Ratio;
        public double Range;
        /// <summary>Loại vũ khí của nhánh (WeaponTypeId); phần tử đầu là loại của vũ khí tặng lúc bái sư</summary>
        public List<string> WeaponTypes;
    }
}
