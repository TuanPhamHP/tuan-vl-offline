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
            // Võ Đang Đạo Gia (docs/thiet-ke/mon-phai/vo-dang.md mục 4). Kiểu mới: số ở trường thường là cấp 1, Hi là cấp 20, Top là cấp 30.
            // Chiêu cần cơ chế chưa có trong sim tạm chạy như kiểu gần nhất (ghi "Tạm" ở cuối dòng), làm đúng ở vòng sau của kế hoạch Võ Đang.
            // Chủ dự án chốt 18/12/2026: chiêu có hồi chiêu niệm ấn khoảng 2 giây rồi mới phát (thi triển 2,4 giây, phát ở 83%, còn 0,4 giây thu chiêu);
            // ngày 18/12 tối chốt thêm: chiêu nào cũng niệm ấn rõ ràng, nên Triền Mộng cũng 2,4 giây; đòn thường vẫn theo tốc đánh.
            // Riêng Ngự Kiếm Quyết là dịch chuyển tức thì, không niệm (chủ dự án sửa lại cùng tối, theo video mẫu). Cũng tối đó: Bát Quái là
            // nổ 8 lần vào một điểm (không phải vùng rộng), Huyền Vũ là tường kiếm chắn đường thật (SkillDef.Wall).
            S(new SkillDef { Id = "dg_kiemphap", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Võ Đang Kiếm Pháp", Kind = "bolt", Tags = new[] { "single" }, Unlock = 10, Range = 6, Radius = 0.5, Cd = 0, Mp = 0, Cast = 0.62, Coef = 0.9, Hi = new SkillLv { Coef = 1.65 }, Fx = "swordqi", Color = "#a9dbe8", Icon = "thaicuc", Yq = "Nội công cơ bản +8%", Desc = "Đòn thường. Kiếm khí cơ bản bay thẳng vào mục tiêu." }),
            S(new SkillDef { Id = "dg_tichduong", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "hoa", Name = "Tích Dương Kiếm Khí", Kind = "bolt", Tags = new[] { "aoe" }, Unlock = 10, Range = 7, Radius = 0.6, Fly = 2, Cd = 4, Mp = 18, Cast = 2.4, Impact = 0.83, Coef = 1.5, Pierce = true, Hi = new SkillLv { Cd = 3, Mp = 45, Coef = 3 }, Fx = "swordqi", Color = "#ff8a4a", Icon = "tichduong", Yq = "Thi triển nhanh hơn 25%", Desc = "Vệt kiếm lửa đỏ rực hệ Hỏa bắn thẳng, xuyên cả hàng, bay xa gấp đôi tầm tung chiêu." }),
            S(new SkillDef { Id = "dg_kiemkinh", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Võ Đang Kiếm Kinh", Kind = "passive", Tags = new[] { "buff" }, Unlock = 12, Passive = new JsMap<double> { ["mpP"] = 0.03, ["mpRegen"] = 0.3 }, Hi = new SkillLv { Passive = new JsMap<double> { ["mpP"] = 0.15, ["mpRegen"] = 1.5 } }, Fx = "", Color = "#8fb7c9", Icon = "kiemkinh", Yq = "Nội lực dưới 30% thì hồi nội lực gấp đôi", Desc = "Tâm pháp nhập môn: tăng nội lực tối đa, hồi nội lực." }),
            S(new SkillDef { Id = "dg_trienmong", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "moc", Name = "Triền Mộng Kiếm Ý", Kind = "blast", Tags = new[] { "control" }, Unlock = 15, Range = 7, Radius = 2, Cd = 15, Mp = 20, Cast = 1, Impact = 0.8, Coef = 0.8, Debuff = new Buff { Dur = 8, Good = false, Slow = 0.5 }, Hi = new SkillLv { Cd = 12, Mp = 50, Coef = 1.6, Debuff = new Buff { Slow = 0.7 } }, Fx = "bind", Color = "#7fe08a", Icon = "trienmong", Yq = "Thời gian +60%, nội lực −40%", Desc = "Vòng kiếm ý hệ Mộc từ trên trời giáng xuống quấn chân mục tiêu và quái quanh nó, tốc chạy giảm mạnh. Xuất nhanh, chỉ niệm 0,8 giây." }),
            S(new SkillDef { Id = "dg_vonga", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Vô Ngã Tâm Pháp", Kind = "buff", Tags = new[] { "defense" }, Unlock = 20, Cd = 30, Mp = 30, Cast = 2.4, Impact = 0.83, Buff = new Buff { Dur = 60, Good = true, Dr = 0.12 }, Hi = new SkillLv { Cd = 20, Mp = 60, Buff = new Buff { Dur = 180, Dr = 0.2 } }, Fx = "guard", Color = "#8fe3ff", Icon = "vonga", Yq = "Khi khiên bật: mỗi nội lực chặn thêm 1 sát thương, thời gian hiệu ứng xấu giảm 30%; thi triển nhanh hơn 60%", Desc = "Dồn nội khí thành tấm chắn: sát thương nhận vào trừ vào nội lực trước. Tạm: giảm sát thương nhận vào." }),
            S(new SkillDef { Id = "dg_thaithanh", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "kim", Name = "Thái Thanh Kiếm Khí", Kind = "bolt", Tags = new[] { "aoe", "control" }, Unlock = 25, Range = 7, Radius = 1.5, Fly = 1, Count = 2, Gap = 0.12, Pierce = true, Push = 5, Cd = 15, Mp = 25, Cast = 0.5, Impact = 0.8, Coef = 0.9, Debuff = new Buff { Dur = 2, Good = false, Stun = true }, Hi = new SkillLv { Cd = 10, Mp = 60, Coef = 1.8 }, Fx = "swordqi", Color = "#eef2e6", Icon = "thaithanh", Yq = "Hồi chiêu −5 giây", Desc = "Ném hai đường kiếm khí vòng cung hệ Kim nằm ngang, chém xuyên mọi kẻ địch trên đường bay 7 ô. Kẻ địch choáng 2 giây và bị đẩy lùi 5 ô. Xuất nhanh, chỉ tụ chiêu 0,4 giây." }),
            S(new SkillDef { Id = "dg_thaihu", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Thái Hư Chân Khí", Kind = "passive", Tags = new[] { "buff", "defense" }, Unlock = 25, Passive = new JsMap<double> { ["mpP"] = 0.1 }, Hi = new SkillLv { Passive = new JsMap<double> { ["mpP"] = 0.5 } }, Fx = "", Color = "#8fb7c9", Icon = "thaihu", Yq = "Khi khiên Vô Ngã chặn đòn, 10% sát thương chặn được hoàn lại thành nội lực", Desc = "Nội lực tối đa tăng mạnh, Khí Hải cho nhiều nội lực hơn, khiên Vô Ngã chặn nhiều hơn. Tạm: chỉ phần nội lực tối đa." }),
            S(new SkillDef { Id = "dg_lacsuong", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "thuy", Name = "Lạc Sương Kiếm Ý", Kind = "blast", Tags = new[] { "control" }, Unlock = 30, Range = 7, Radius = 2.5, Cd = 15, Mp = 20, Cast = 1, Impact = 0.8, Coef = 1, Debuff = new Buff { Dur = 8, Good = false, AtkSlow = 0.3 }, Hi = new SkillLv { Cd = 12, Mp = 50, Coef = 2, Debuff = new Buff { AtkSlow = 0.5 } }, Fx = "frost", Color = "#6cc4ff", Icon = "lacsuong", Yq = "Thời gian +60%, nội lực −40%", Desc = "Vòng sương kiếm hệ Thủy từ trên trời giáng xuống khóa tay quái trong vùng, quái ra đòn thưa hẳn. Xuất nhanh, chỉ niệm 0,8 giây." }),
            S(new SkillDef { Id = "dg_luongnghi", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Chính Lưỡng Nghi Kiếm Pháp", Kind = "passive", Tags = new[] { "buff" }, Unlock = 35, Passive = new JsMap<double> { ["atkP"] = 0.03 }, Hi = new SkillLv { Passive = new JsMap<double> { ["atkP"] = 0.15 } }, Fx = "", Color = "#8fb7c9", Icon = "luongnghi", Yq = "Nội công thêm 5%", Desc = "Tăng nội công và tốc độ thi triển. Tạm: chỉ phần nội công." }),
            S(new SkillDef { Id = "dg_huyenvu", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "tho", Name = "Huyền Vũ Kiếm Trận", Kind = "blast", Tags = new[] { "trap", "control", "defense" }, Unlock = 40, Range = 8, Radius = 2.5, Wall = 5, Cd = 60, Mp = 40, Cast = 2.4, Impact = 0.83, Coef = 0.8, Ticks = 6, Every = 1, Hi = new SkillLv { Cd = 40, Mp = 90, Coef = 1.6, Ticks = 10 }, Fx = "wall", Color = "#e0b85a", Icon = "huyenvu", Yq = "Nội lực −40%, hồi chiêu −15 giây", Desc = "Dựng một hàng kiếm khí dài 5 ô chắn ngang hướng ra chiêu; quái không đi xuyên qua được, chạm tường thì bị đẩy lùi và nhận sát thương, mỗi giây tối đa một lần." }),
            S(new SkillDef { Id = "dg_ngukiem", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Ngự Kiếm Quyết", Kind = "dash", Tags = new[] { "mobility" }, Unlock = 45, Range = 6, Radius = 0.5, Cd = 30, Mp = 20, Cast = 0.15, Coef = 0, Hi = new SkillLv { Range = 9, Cd = 20, Mp = 40 }, Fx = "blink", Color = "#8fe3ff", Icon = "ngukiem", Yq = "Hồi chiêu −12 giây", Desc = "Dịch chuyển tức thì tới điểm chọn (giữ nút chiêu rồi kéo để chọn điểm); chạm nhanh thì tới sát mục tiêu. Không cần niệm." }),
            S(new SkillDef { Id = "dg_nguhanh", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Ngũ Hành Kiếm Ý", Kind = "passive", Tags = new[] { "buff" }, Unlock = 50, Passive = new JsMap<double>(), Fx = "", Color = "#8fb7c9", Icon = "nguhanh", Yq = "Đủ 5 hệ thì chiêu kế tiếp không tốn nội lực", Desc = "Đánh liên tiếp bằng nhiều hệ khác nhau thì sát thương tăng dần. Tạm: chưa có tác dụng." }),
            S(new SkillDef { Id = "dg_batquai", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "tho", Name = "Bát Quái Kiếm Khí", Kind = "blast", Tags = new[] { "burst", "control" }, Unlock = 55, Range = 8, Radius = 1.2, Cd = 12, Mp = 50, Cast = 2.4, Impact = 0.83, Coef = 0.5, Ticks = 8, Every = 0.1, Debuff = new Buff { Dur = 1, Good = false, Root = true }, Hi = new SkillLv { Cd = 9, Mp = 110, Coef = 1.0 }, Fx = "bagua", Color = "#e0b85a", Icon = "batquai", Yq = "+10% tỉ lệ lên tầng 2", Desc = "Kiếm khí hệ Thổ đánh vào một điểm rồi nổ liên tiếp 8 lần trong chưa tới 1 giây, khóa chân mục tiêu; dùng để dồn sát thương nhanh vào một chỗ." }),
            S(new SkillDef { Id = "dg_thaicuc", Sect = "vodang", Branch = "daogia", Max = 30, Elem = "vo", Name = "Vạn Kiếm Quy Tông", Kind = "blast", Tags = new[] { "aoe", "control" }, Unlock = 60, Range = 8, Radius = 2, Swords = 10, Seek = 6, Cd = 30, Mp = 100, Cast = 2.4, Impact = 0.83, Coef = 0.3, Ticks = 3, Every = 0.2, Debuff = new Buff { Dur = 3, Good = false, Slow = 0.1 }, Hi = new SkillLv { Cd = 20, Mp = 180, Coef = 0.55, Debuff = new Buff { Slow = 0.62 } }, Top = new SkillLv { Cd = 18, Mp = 210, Coef = 0.7, Debuff = new Buff { Slow = 0.9 } }, Fx = "taiji", Color = "#f2f6ff", Icon = "thaicuc", Desc = "Trấn phái. Triệu hồi mười thanh kiếm năm màu ngũ hành lao tới kẻ địch quanh điểm nhắm. Mỗi thanh chém qua lại ba lượt rồi tan, mỗi lượt gây sát thương trong 2 ô quanh kẻ địch và làm chậm bước chạy 3 giây." }),
            S(new SkillDef { Id = "dg_tamthanh", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "kim", Name = "Thái Ất Tam Thanh Kiếm", Kind = "bolt", Tags = new[] { "aoe" }, Unlock = 70, Range = 7, Radius = 0.6, Cd = 6, Mp = 40, Cast = 2.4, Impact = 0.83, Coef = 1.2, Count = 3, Spread = 0.35, Pierce = true, Hi = new SkillLv { Cd = 4, Mp = 90, Coef = 2.3 }, Fx = "swordqi", Color = "#e8eef5", Icon = "tamthanh", Yq = "+10% tỉ lệ lên tầng 2", Desc = "Ba luồng kiếm khí hệ Kim xuyên thấu." }),
            S(new SkillDef { Id = "dg_thanmon", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "moc", Name = "Thần Môn Thập Tam Kiếm", Kind = "blast", Tags = new[] { "single", "control" }, Unlock = 80, Range = 6, Radius = 0.8, Cd = 10, Mp = 45, Cast = 2.4, Impact = 0.83, Coef = 0.25, Ticks = 13, Every = 0.1, Debuff = new Buff { Dur = 4, Good = false, AtkP = -0.2 }, Hi = new SkillLv { Cd = 7, Mp = 95, Coef = 0.45, Debuff = new Buff { AtkP = -0.3 } }, Fx = "needles", Color = "#7fe08a", Icon = "thanmon", Yq = "+10% tỉ lệ lên tầng 2", Desc = "Chớp mắt chém 13 kiếm hệ Mộc vào huyệt Thần Môn, mục tiêu tạm mất sức đánh." }),
            S(new SkillDef { Id = "dg_dianinh", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "thuy", Name = "Địa Ninh Huyền Âm Kiếm", Kind = "blast", Tags = new[] { "aoe" }, Unlock = 90, Range = 8, Radius = 2.5, Cd = 8, Mp = 45, Cast = 2.4, Impact = 0.83, Coef = 2.2, Rays = 6, RayLen = 7, Debuff = new Buff { Dur = 3, Good = false, Slow = 0.3 }, Hi = new SkillLv { Cd = 6, Mp = 100, Coef = 4.2, Debuff = new Buff { Slow = 0.5 } }, Fx = "earth", Color = "#4fb4ff", Icon = "dianinh", Yq = "+10% tỉ lệ lên tầng 2", Desc = "Kiếm khí hệ Thủy nổ ở điểm nhắm rồi tỏa sáu luồng kiếm thủy ra sáu phía. Mỗi luồng bay 7 ô tính từ tâm nổ, xuyên qua quái, gây sát thương và làm chậm." }),
            S(new SkillDef { Id = "dg_thienthanh", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "hoa", Name = "Thiên Thanh Thuần Dương Kiếm", Kind = "bolt", Tags = new[] { "aoe" }, Unlock = 95, Range = 8, Radius = 0.6, Cd = 8, Mp = 50, Cast = 2.4, Impact = 0.83, Coef = 0.3, Count = 5, Gap = 0.08, Finish = 2.5, Pierce = true, Hi = new SkillLv { Cd = 6, Mp = 110, Coef = 0.55 }, Fx = "swordqi", Color = "#ff9440", Icon = "thienthanh", Yq = "+10% tỉ lệ lên tầng 2", Desc = "Năm ngọn lửa kiếm hệ Hỏa nối nhau lao theo một đường thẳng, xuyên qua mọi kẻ địch trên đường; cuối cùng một dải lửa rộng quét dọc đường đó, mạnh gấp 2,5 lần một ngọn." }),
            S(new SkillDef { Id = "dg_huyenthien", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Huyền Thiên Hộ Thể", Kind = "passive", Tags = new[] { "defense" }, Unlock = 100, Passive = new JsMap<double> { ["defP"] = 0.05 }, Hi = new SkillLv { Passive = new JsMap<double> { ["defP"] = 0.2 } }, Fx = "", Color = "#8fb7c9", Icon = "huyenthien", Yq = "Sinh lực dưới 30% thì tự dùng Ngự Kiếm Quyết ra xa 5 ô, mỗi 60 giây một lần", Desc = "Tăng phòng thủ; khi khiên Vô Ngã đang bật thì chịu đòn tốt hơn. Tạm: chỉ phần phòng thủ." }),
            S(new SkillDef { Id = "dg_chanvu", Sect = "vodang", Branch = "daogia", Max = 20, Elem = "vo", Name = "Chân Vũ Thất Tiệt Kiếm", Kind = "blast", Tags = new[] { "aoe" }, Unlock = 110, Range = 8, Radius = 6, Cd = 30, Mp = 120, Cast = 2.4, Impact = 0.83, Coef = 3, Ticks = 7, Every = 0.15, Hi = new SkillLv { Cd = 22, Mp = 200, Coef = 5 }, Fx = "stars", Color = "#c9f0ff", Icon = "chanvu", Yq = "Khi bảy sao xuất hiện, kẻ địch trong vùng giảm 50% tốc chạy", Desc = "Bảy sao Bắc Đẩu lần lượt giáng xuống một vùng rất rộng." }),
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

        /// <summary>Luồng kiếm tỏa ra sau vụ nổ (SkillDef.Rays): tốc độ bay (ô mỗi giây) và bán kính xét trúng của mỗi luồng</summary>
        public const double RAY_V = 11, RAY_R = 0.5;

        /// <summary>Dải lửa quét cuối (SkillDef.Finish) xuất phát sau luồng cuối cùng WAVE_WAIT giây</summary>
        public const double WAVE_WAIT = 0.1;
        /// <summary>
        /// Kiếm triệu hồi (SkillDef.Swords): thanh đầu tới nơi sau SWORD_DELAY giây kể từ lúc phát chiêu, mỗi thanh sau trễ thêm
        /// SWORD_GAP giây; tới nơi 0,1 giây thì đâm lần đầu
        /// </summary>
        public const double SWORD_DELAY = 0.35, SWORD_GAP = 0.07;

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
                    foreach (var h in new[] { s.Hi, s.Top })
                    {
                        if (h == null) continue;
                        if (h.Cast.HasValue) h.Cast = Js.ParseFloat(Js.Fixed(h.Cast.Value / ATK_SPEED, 3));
                        if (h.Coef.HasValue) h.Coef = Js.ParseFloat(Js.Fixed(h.Coef.Value / ATK_SPEED, 3));
                    }
                }
            foreach (var s in SKILLS)
                if (s.Impact.HasValue && s.Coef > 0)
                {
                    s.Coef = Js.ParseFloat(Js.Fixed(s.Coef * CHANT_DMG, 3));
                    foreach (var h in new[] { s.Hi, s.Top }) if (h?.Coef != null) h.Coef = Js.ParseFloat(Js.Fixed(h.Coef.Value * CHANT_DMG, 3));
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

        /* ---------- Nhánh (vo-cong.md mục 1, 7; file từng phái ở docs/thiet-ke/mon-phai/) ---------- */
        /// <summary>
        /// Nhánh có bộ chiêu kiểu mới. Phái chưa làm lại không có nhánh nào ở đây và giữ bộ chiêu cũ (Branch của chiêu là null).
        /// Phái có nhánh thì bái sư phải chọn nhánh; thứ tự trong bảng là thứ tự hiện trên bảng bái sư.
        /// </summary>
        public static readonly List<BranchDef> BRANCHES = new List<BranchDef>
        {
            new BranchDef { Id = "daogia", Sect = "vodang", Name = "Đạo Gia", Weapon = "Kiếm", Role = "Nội công, đánh xa", Dmg = "noi", Main = "noinang", Ratio = new JsMap<double> { ["noinang"] = 3, ["cambien"] = 1, ["thechat"] = 1 }, Range = 6, WeaponTypes = new List<string> { "sword" }, Desc = "Kiếm khí đủ năm hệ cộng Vô hệ, khống chế từ xa, khiên nội lực, dịch chuyển. Đòi thao tác cao, đổi lại là sát thương mạnh nhất." },
        };
        public static List<BranchDef> BranchesOf(string sect) => BRANCHES.FindAll(b => b.Sect == sect);
        public static BranchDef Branch(string sect, string id) => string.IsNullOrEmpty(id) ? null : BRANCHES.Find(b => b.Sect == sect && b.Id == id);
        /// <summary>Phái có nhánh mà nhân vật chưa chọn: chưa có chiêu nào, phải chọn nhánh (miễn phí) mới đánh được</summary>
        public static bool NeedBranch(string sect, string branch) => string.IsNullOrEmpty(branch) && BranchesOf(sect).Count > 0;
        /// <summary>Bộ chiêu đang dùng: chiêu của nhánh đang theo, hoặc bộ chiêu cũ của phái chưa làm lại. Phần tử đầu là đòn thường.</summary>
        public static List<SkillDef> Of(string sect, string branch)
        {
            if (BranchesOf(sect).Count == 0) return SectSkills(sect);
            return SKILLS.FindAll(k => k.Sect == sect && k.Branch == branch && !string.IsNullOrEmpty(branch));
        }
        /// <summary>Chiêu tung quanh thân, không cần mục tiêu (tăng sức, hồi máu, triệu hồi, đánh quanh thân): bấm phím tắt là dùng luôn</summary>
        public static bool SelfCast(SkillDef s) => s.Kind == "buff" || s.Kind == "heal" || s.Kind == "summon" || s.Kind == "nova";
        /// <summary>Đòn thường của bộ chiêu đang dùng; null khi chưa có chiêu (chưa chọn nhánh)</summary>
        public static SkillDef Basic(string sect, string branch) { var l = Of(sect, branch); return l.Count > 0 ? l[0] : null; }
        /// <summary>Chiêu này thuộc bộ chiêu đang dùng (chiêu của nhánh khác giữ cấp nhưng không có tác dụng)</summary>
        public static bool InUse(SkillDef s, string sect, string branch) => s != null && (s.Branch == null || (s.Sect == sect && s.Branch == branch));
        /// <summary>Loại đòn, tiềm năng chính, tỉ lệ cộng điểm, tầm đánh: theo nhánh nếu có, không thì theo phái</summary>
        public static string DmgOf(string sect, string branch) => Branch(sect, branch)?.Dmg ?? SECTS[sect].Dmg;
        public static string MainOf(string sect, string branch) => Branch(sect, branch)?.Main ?? SECTS[sect].Main;
        public static JsMap<double> RatioOf(string sect, string branch) => Branch(sect, branch)?.Ratio ?? SECTS[sect].Ratio;
        public static double RangeOf(string sect, string branch) => Branch(sect, branch)?.Range ?? SECTS[sect].Range;

        /* ---------- Cấp chiêu kiểu mới (vo-cong.md mục 6, 7) ---------- */
        public static bool IsNew(SkillDef s) => s.Max.HasValue;
        public static double MaxLv(SkillDef s) => s.Max ?? SKILL_MAX;
        /// <summary>
        /// Cấp nhân vật cần để có cấp chiêu k: cấp mở + bước × (k − 1), bước = min(3, (125 − cấp mở) / (cấp tối đa − 1)).
        /// Chiêu kiểu cũ giữ luật cũ: mỗi tầng thêm 2 cấp.
        /// </summary>
        public static double NeedLvl(SkillDef s, double k)
        {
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
            var r = s.CloneDef();
            r.Range = V(s.Range, h.Range, top.Range); r.Radius = V(s.Radius, h.Radius, top.Radius); r.Cd = V(s.Cd, h.Cd, top.Cd);
            r.Mp = Math.Round(V(s.Mp, h.Mp, top.Mp)); r.Cast = V(s.Cast, h.Cast, top.Cast); r.Coef = V(s.Coef, h.Coef, top.Coef);
            r.Count = N(s.Count, h.Count, top.Count); r.Spread = N(s.Spread, h.Spread, top.Spread); r.Heal = N(s.Heal, h.Heal, top.Heal);
            r.Ticks = s.Ticks.HasValue ? Math.Round(V(s.Ticks.Value, h.Ticks, top.Ticks)) : (double?)null; r.Every = N(s.Every, h.Every, top.Every);
            r.Buff = LerpBuff(s.Buff, h.Buff, top.Buff, V); r.Debuff = LerpBuff(s.Debuff, h.Debuff, top.Debuff, V);
            if (s.Passive != null)
            {
                r.Passive = new JsMap<double>();
                foreach (var kv in s.Passive)
                {
                    double? b = h.Passive != null && h.Passive.TryGet(kv.Key, out var hb) ? hb : (double?)null;
                    double? c = top.Passive != null && top.Passive.TryGet(kv.Key, out var tc) ? tc : (double?)null;
                    r.Passive[kv.Key] = V(kv.Value, b, c);
                }
            }
            return r;
        }
        static Buff LerpBuff(Buff a, Buff b, Buff c, Func<double, double?, double?, double> v)
        {
            if (a == null) return null;
            var r = a.Clone(); b = b ?? new Buff(); c = c ?? new Buff();
            double? N(double? x, double? y, double? z) => x.HasValue ? v(x.Value, y, z) : (double?)null;
            r.Dur = v(a.Dur, b.Dur > 0 ? b.Dur : (double?)null, c.Dur > 0 ? c.Dur : (double?)null);
            r.AtkP = N(a.AtkP, b.AtkP, c.AtkP); r.DefP = N(a.DefP, b.DefP, c.DefP); r.Dr = N(a.Dr, b.Dr, c.Dr); r.Haste = N(a.Haste, b.Haste, c.Haste);
            r.Crit = N(a.Crit, b.Crit, c.Crit); r.Dodge = N(a.Dodge, b.Dodge, c.Dodge); r.Speed = N(a.Speed, b.Speed, c.Speed);
            r.HpRegenP = N(a.HpRegenP, b.HpRegenP, c.HpRegenP); r.MpRegenP = N(a.MpRegenP, b.MpRegenP, c.MpRegenP); r.Shield = N(a.Shield, b.Shield, c.Shield);
            r.Slow = N(a.Slow, b.Slow, c.Slow); r.AtkSlow = N(a.AtkSlow, b.AtkSlow, c.AtkSlow); r.Dps = N(a.Dps, b.Dps, c.Dps);
            return r;
        }
    }

    /// <summary>Nhánh của một phái (hệ phái kiểu VL2): bái sư ở cấp 10 là chọn luôn phái và nhánh</summary>
    public class BranchDef
    {
        public string Id, Sect, Name, Weapon, Role, Desc;
        /// <summary>Loại đòn (DmgType), tiềm năng chính, tỉ lệ cộng điểm gợi ý (auto dùng), tầm đánh (auto dùng để lùi lại)</summary>
        public string Dmg, Main;
        public JsMap<double> Ratio;
        public double Range;
        /// <summary>Loại vũ khí của nhánh (WeaponTypeId); phần tử đầu là loại của vũ khí tặng lúc bái sư</summary>
        public List<string> WeaponTypes;
    }
}
