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
            // Thiếu Lâm
            S(new SkillDef { Id = "tl1", Elem = "kim", Sect = "thieulam", Name = "La Hán Côn", Kind = "strike", Unlock = 1, Range = 1.8, Radius = 1.5, Cd = 0, Mp = 0, Cast = 0.62, Coef = 1, Fx = "slash", Color = "#f3c766", Icon = "lahan", Desc = "Quét côn trước mặt, trúng mọi kẻ địch trong vòng cung." }),
            S(new SkillDef { Id = "tl2", Elem = "kim", Sect = "thieulam", Name = "Phục Ma Tảo", Kind = "nova", Unlock = 4, Range = 2.2, Radius = 2.7, Cd = 5, Mp = 12, Cast = 0.6, Coef = 1.5, Fx = "whirl", Color = "#f0a63c", Icon = "phucma", Desc = "Xoay côn đánh toàn bộ kẻ địch xung quanh." }),
            S(new SkillDef { Id = "tl3", Elem = "vo", Sect = "thieulam", Name = "Kim Cang Hộ Thể", Kind = "buff", Unlock = 8, Range = 0, Radius = 0, Cd = 26, Mp = 20, Cast = 0.4, Coef = 0, Fx = "guard", Color = "#ffd977", Icon = "kimchung", Buff = new Buff { Dur = 14, Good = true, Dr = 0.22, AtkP = 0.1 }, Desc = "Giảm sát thương nhận vào, tăng nhẹ công lực trong 14 giây." }),
            S(new SkillDef { Id = "tl4", Elem = "kim", Sect = "thieulam", Name = "Sư Tử Hống", Kind = "nova", Unlock = 16, Range = 3, Radius = 3.6, Cd = 15, Mp = 24, Cast = 0.6, Coef = 1.3, Fx = "roar", Color = "#ffe6a8", Icon = "sutu", Debuff = new Buff { Dur = 1.8, Good = false, Stun = true }, Desc = "Gầm vang làm choáng kẻ địch xung quanh 1,8 giây." }),
            S(new SkillDef { Id = "tl5", Elem = "tho", Sect = "thieulam", Name = "Đạt Ma Chấn Địa", Kind = "dash", Unlock = 26, Range = 7, Radius = 2.8, Cd = 11, Mp = 30, Cast = 0.55, Coef = 3.1, Fx = "quake", Color = "#ff9a3d", Icon = "datma", Desc = "Phi thân giáng xuống mục tiêu, chấn động cả vùng." }),
            S(new SkillDef { Id = "tl6", Elem = "vo", Sect = "thieulam", Name = "Dịch Cân Tâm Pháp", Kind = "passive", Unlock = 6, Range = 0, Radius = 0, Cd = 0, Mp = 0, Cast = 0, Coef = 0, Fx = "", Color = "#e8c46a", Icon = "dichcan", Passive = new JsMap<double> { ["hpP"] = 0.018, ["hpRegenP"] = 0.001, ["leech"] = 0.003 }, Desc = "Tâm pháp: tăng sinh lực tối đa, tự hồi máu và hút máu." }),
            // Võ Đang
            S(new SkillDef { Id = "vd1", Elem = "kim", Sect = "vodang", Name = "Thái Cực Kiếm Khí", Kind = "bolt", Unlock = 1, Range = 5.5, Radius = 0.55, Cd = 0, Mp = 0, Cast = 0.62, Coef = 0.95, Pierce = true, Fx = "swordqi", Color = "#a9dbe8", Icon = "thaicuc", Desc = "Phóng kiếm khí xuyên qua mọi kẻ địch trên đường bay." }),
            S(new SkillDef { Id = "vd2", Elem = "kim", Sect = "vodang", Name = "Thất Tinh Kiếm Trận", Kind = "nova", Unlock = 4, Range = 2.4, Radius = 2.8, Cd = 7, Mp = 16, Cast = 0.45, Coef = 0.55, Ticks = 6, Every = 0.5, Follow = true, Fx = "orbit", Color = "#bfe6f2", Icon = "thattinh", Desc = "Bảy thanh kiếm xoay quanh thân trong 3 giây, chém kẻ địch áp sát." }),
            S(new SkillDef { Id = "vd3", Elem = "vo", Sect = "vodang", Name = "Thuần Dương Chân Khí", Kind = "buff", Unlock = 8, Range = 0, Radius = 0, Cd = 24, Mp = 24, Cast = 0.4, Coef = 0, Fx = "guard", Color = "#8fd0ff", Icon = "thuanduong", Buff = new Buff { Dur = 15, Good = true, Shield = 1.7, MpRegenP = 0.01 }, Desc = "Ngưng chân khí thành khiên hấp thụ sát thương theo công lực." }),
            S(new SkillDef { Id = "vd4", Elem = "thuy", Sect = "vodang", Name = "Nhu Vân Kiếm Bộ", Kind = "dash", Unlock = 16, Range = 7, Radius = 2.1, Cd = 9, Mp = 20, Cast = 0.4, Coef = 2, Fx = "cloud", Color = "#dff3f7", Icon = "nhuvan", Debuff = new Buff { Dur = 3, Good = false, Slow = 0.45 }, Desc = "Lướt mây áp sát, chém và làm chậm kẻ địch quanh mục tiêu." }),
            S(new SkillDef { Id = "vd5", Elem = "kim", Sect = "vodang", Name = "Vạn Kiếm Quy Tông", Kind = "blast", Unlock = 26, Range = 7, Radius = 3, Cd = 14, Mp = 40, Cast = 0.7, Coef = 0.95, Ticks = 6, Every = 0.35, Fx = "swordrain", Color = "#c9f0ff", Icon = "vankiem", Desc = "Mưa kiếm trút xuống một vùng liên tục trong 2 giây." }),
            S(new SkillDef { Id = "vd6", Elem = "vo", Sect = "vodang", Name = "Thái Cực Thần Công", Kind = "passive", Unlock = 6, Range = 0, Radius = 0, Cd = 0, Mp = 0, Cast = 0, Coef = 0, Fx = "", Color = "#8fb7c9", Icon = "thaicucthan", Passive = new JsMap<double> { ["atkP"] = 0.016, ["mpRegen"] = 0.5, ["hpRegenP"] = 0.0006 }, Desc = "Tâm pháp: tăng nội công, hồi nội lực và hồi máu nhẹ." }),
            // Nga Mi
            S(new SkillDef { Id = "nm1", Elem = "thuy", Sect = "ngami", Name = "Phi Tuyết Chỉ", Kind = "bolt", Unlock = 1, Range = 6, Radius = 0.5, Cd = 0, Mp = 0, Cast = 0.62, Coef = 1.12, Fx = "petal", Color = "#ffd3e0", Icon = "phituyet", Desc = "Điểm chỉ lực lạnh như tuyết vào một mục tiêu." }),
            S(new SkillDef { Id = "nm2", Elem = "hoa", Sect = "ngami", Name = "Phật Quang Phổ Chiếu", Kind = "heal", Unlock = 4, Range = 0, Radius = 3, Cd = 9, Mp = 22, Cast = 0.5, Coef = 1, Heal = 1.5, Fx = "light", Color = "#ffe9ad", Icon = "phatquang", Desc = "Hồi máu cho bản thân, phật quang gây sát thương kẻ địch gần." }),
            S(new SkillDef { Id = "nm3", Elem = "vo", Sect = "ngami", Name = "Thanh Tâm Chú", Kind = "buff", Unlock = 8, Range = 0, Radius = 0, Cd = 28, Mp = 20, Cast = 0.4, Coef = 0, Fx = "guard", Color = "#ffc4d8", Icon = "thanhtam", Buff = new Buff { Dur = 18, Good = true, HpRegenP = 0.012, MpRegenP = 0.012, AtkP = 0.12 }, Desc = "Hồi máu và nội lực theo thời gian, tăng công lực." }),
            S(new SkillDef { Id = "nm4", Elem = "thuy", Sect = "ngami", Name = "Băng Liên Trận", Kind = "blast", Unlock = 16, Range = 6.5, Radius = 2.7, Cd = 10, Mp = 28, Cast = 0.6, Coef = 0.6, Ticks = 5, Every = 0.6, Fx = "frost", Color = "#bfe9ff", Icon = "banglien", Debuff = new Buff { Dur = 1.4, Good = false, Slow = 0.5 }, Desc = "Sen băng nở trên đất, làm chậm và gây sát thương 3 giây." }),
            S(new SkillDef { Id = "nm5", Elem = "hoa", Sect = "ngami", Name = "Kim Đỉnh Phật Đăng", Kind = "nova", Unlock = 26, Range = 3, Radius = 4, Cd = 14, Mp = 38, Cast = 0.6, Coef = 3, Heal = 0.8, Fx = "lantern", Color = "#ffdf8c", Icon = "phatdang", Desc = "Đèn phật bừng sáng, gây sát thương lớn quanh thân và hồi máu." }),
            S(new SkillDef { Id = "nm6", Elem = "vo", Sect = "ngami", Name = "Từ Hàng Tâm Pháp", Kind = "passive", Unlock = 6, Range = 0, Radius = 0, Cd = 0, Mp = 0, Cast = 0, Coef = 0, Fx = "", Color = "#d9a7b8", Icon = "tuhang", Passive = new JsMap<double> { ["atkP"] = 0.012, ["hpP"] = 0.012, ["mpRegen"] = 0.6 }, Desc = "Tâm pháp: tăng nội công, sinh lực và hồi nội lực." }),
            // Đường Môn
            S(new SkillDef { Id = "dm1", Elem = "kim", Sect = "duongmon", Name = "Liên Châu Tiễn", Kind = "bolt", Unlock = 1, Range = 6.8, Radius = 0.45, Cd = 0, Mp = 0, Cast = 0.56, Coef = 0.52, Count = 2, Spread = 0.05, Fx = "arrow", Color = "#e9d08a", Icon = "lienchau", Desc = "Bắn liền hai mũi tên vào mục tiêu." }),
            S(new SkillDef { Id = "dm2", Elem = "kim", Sect = "duongmon", Name = "Mạn Thiên Hoa Vũ", Kind = "bolt", Unlock = 4, Range = 6, Radius = 0.5, Cd = 5, Mp = 14, Cast = 0.5, Coef = 1, Count = 9, Spread = 1.1, Pierce = true, Fx = "needle", Color = "#cfe8c9", Icon = "manthien", Desc = "Tung chùm phi châm hình quạt xuyên thấu." }),
            S(new SkillDef { Id = "dm3", Elem = "vo", Sect = "duongmon", Name = "Ám Ảnh Bộ", Kind = "buff", Unlock = 8, Range = 0, Radius = 0, Cd = 22, Mp = 18, Cast = 0.25, Coef = 0, Fx = "guard", Color = "#7fb5a3", Icon = "amanh", Buff = new Buff { Dur = 12, Good = true, Haste = 0.25, Dodge = 0.18, Crit = 0.12 }, Desc = "Tăng tốc đánh, né tránh và chí mạng trong 12 giây." }),
            S(new SkillDef { Id = "dm4", Elem = "moc", Sect = "duongmon", Name = "Thiên La Địa Võng", Kind = "blast", Unlock = 16, Range = 7, Radius = 2.6, Cd = 12, Mp = 24, Cast = 0.5, Coef = 0.7, Ticks = 4, Every = 0.7, Fx = "net", Color = "#c9a24a", Icon = "thienla", Debuff = new Buff { Dur = 1.2, Good = false, Root = true }, Desc = "Giăng lưới cơ quan trói chân kẻ địch trong vùng." }),
            S(new SkillDef { Id = "dm5", Elem = "kim", Sect = "duongmon", Name = "Bạo Vũ Lê Hoa", Kind = "blast", Unlock = 26, Range = 7, Radius = 2.7, Cd = 13, Mp = 36, Cast = 0.6, Coef = 0.82, Ticks = 8, Every = 0.22, Fx = "needlerain", Color = "#f6e7b8", Icon = "baovu", Desc = "Mưa châm dồn dập xuống một vùng nhỏ." }),
            S(new SkillDef { Id = "dm6", Elem = "vo", Sect = "duongmon", Name = "Truy Hồn Tâm Pháp", Kind = "passive", Unlock = 6, Range = 0, Radius = 0, Cd = 0, Mp = 0, Cast = 0, Coef = 0, Fx = "", Color = "#c9a24a", Icon = "truyhon", Passive = new JsMap<double> { ["crit"] = 0.011, ["critD"] = 0.03, ["leech"] = 0.003, ["mpRegen"] = 0.25 }, Desc = "Tâm pháp: tăng chí mạng, sát thương chí mạng và hút máu." }),
            // Ngũ Độc
            S(new SkillDef { Id = "nd1", Elem = "moc", Sect = "ngudoc", Name = "Xích Luyện Độc Chưởng", Kind = "bolt", Unlock = 1, Range = 5.8, Radius = 0.5, Cd = 0, Mp = 0, Cast = 0.62, Coef = 0.72, Fx = "venom", Color = "#a5e06a", Icon = "xichluyen", Debuff = new Buff { Dur = 4, Good = false, Dps = 0.22 }, Desc = "Độc chưởng gây sát thương rồi ngấm độc 4 giây." }),
            S(new SkillDef { Id = "nd2", Elem = "moc", Sect = "ngudoc", Name = "Dưỡng Cổ Thuật", Kind = "summon", Unlock = 4, Range = 0, Radius = 0, Cd = 16, Mp = 24, Cast = 0.5, Coef = 0.42, Count = 3, Fx = "summon", Color = "#b6e36f", Icon = "duongco", Desc = "Thả 3 cổ trùng trong 25 giây, tự tìm quái để cắn và hút đòn thay chủ." }),
            S(new SkillDef { Id = "nd3", Elem = "moc", Sect = "ngudoc", Name = "Vạn Cổ Thực Tâm", Kind = "blast", Unlock = 8, Range = 6.2, Radius = 2.9, Cd = 8, Mp = 20, Cast = 0.5, Coef = 0.5, Fx = "curse", Color = "#b07be0", Icon = "vancothuc", Debuff = new Buff { Dur = 6, Good = false, Dps = 0.45 }, Desc = "Gieo cổ vào cả nhóm kẻ địch, ăn mòn trong 6 giây." }),
            S(new SkillDef { Id = "nd4", Elem = "hoa", Sect = "ngudoc", Name = "Huyết Cổ Phệ Thể", Kind = "bolt", Unlock = 16, Range = 6.2, Radius = 0.6, Cd = 7, Mp = 22, Cast = 0.5, Coef = 2.2, Heal = 0.9, Fx = "blood", Color = "#ff6a6a", Icon = "huyetco", Desc = "Huyết cổ cắn mục tiêu rồi mang máu về cho chủ." }),
            S(new SkillDef { Id = "nd5", Elem = "moc", Sect = "ngudoc", Name = "Ngũ Độc Luân Hồi", Kind = "blast", Unlock = 26, Range = 6.5, Radius = 3.2, Cd = 14, Mp = 38, Cast = 0.7, Coef = 0.6, Ticks = 7, Every = 0.5, Fx = "swamp", Color = "#8ccf5a", Icon = "luanhoi", Debuff = new Buff { Dur = 2, Good = false, Slow = 0.3, Dps = 0.2 }, Desc = "Đầm độc sôi trào, ăn mòn và làm chậm mọi kẻ đứng trong đó." }),
            S(new SkillDef { Id = "nd6", Elem = "vo", Sect = "ngudoc", Name = "Cổ Mẫu Tâm Pháp", Kind = "passive", Unlock = 6, Range = 0, Radius = 0, Cd = 0, Mp = 0, Cast = 0, Coef = 0, Fx = "", Color = "#8ccf5a", Icon = "comau", Passive = new JsMap<double> { ["dotP"] = 0.035, ["atkP"] = 0.01, ["mpRegen"] = 0.5, ["hpP"] = 0.008 }, Desc = "Tâm pháp: tăng sát thương độc, sức mạnh cổ trùng và hồi nội lực." }),
        };

        /// <summary>
        /// Tốc đánh gốc (giảm 60% ngày 15/12/2026, đòn cũ nhanh quá): đòn đánh thường (chiêu không hồi chiêu, đánh liên tục)
        /// ra chậm đi 1 / ATK_SPEED lần so với bảng trên và mạnh lên cùng tỉ lệ, để sát thương mỗi giây giữ như cũ.
        /// Chiêu có hồi chiêu giữ tốc độ ra chiêu: làm chậm cả chúng thì phái dựa vào chiêu (Võ Đang, Nga Mi) mất gần nửa sát thương
        /// và chiêu hồi máu, tăng sức đến muộn (sim: chết 16 đến 20 lần trong 7 giờ).
        /// Tốc đánh từ Phản Xạ, trang bị, chiêu tăng sức vẫn cộng như trước (castDur trong game.ts).
        /// </summary>
        public const double ATK_SPEED = 0.4;

        public static readonly JsMap<SkillDef> SKILL;

        static Skills()
        {
            // for (const s of SKILLS) if (s.kind !== 'passive' && !s.cd) { s.cast = +(s.cast / ATK_SPEED).toFixed(3); s.coef = +(s.coef / ATK_SPEED).toFixed(3); }
            // +chuỗi của toFixed là số thập phân thường, ParseFloat đọc ra cùng giá trị như toán tử +
            foreach (var s in SKILLS)
                if (s.Kind != "passive" && (s.Cd == 0 || double.IsNaN(s.Cd)))
                {
                    s.Cast = Js.ParseFloat(Js.Fixed(s.Cast / ATK_SPEED, 3));
                    s.Coef = Js.ParseFloat(Js.Fixed(s.Coef / ATK_SPEED, 3));
                }
            SKILL = new JsMap<SkillDef>();
            foreach (var s in SKILLS) SKILL[s.Id] = s;
        }

        /// <summary>Thứ tự ô kỹ năng trên thanh: 1..5 là chủ động, ô cuối là tâm pháp</summary>
        public static List<SkillDef> SectSkills(string s) => SKILLS.FindAll(k => k.Sect == s);
        /// <summary>Các phái bái sư được (trừ Tân Thủ)</summary>
        public static readonly string[] JOINABLE = { "thieulam", "vodang", "ngami", "duongmon", "ngudoc" };
        public const double SKILL_MAX = 10;
        public static double SkillCoef(SkillDef d, double lv) => d.Coef * (1 + 0.08 * (lv - 1));
    }
}
