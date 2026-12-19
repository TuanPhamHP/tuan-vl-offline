// Thế giới mở rộng (the-gioi-v2.md): quái, map, NPC mới. Chỉ dữ liệu; KHÔNG tham chiếu World, Quests hay Towns trong
// phần khởi tạo (World nạp các danh sách này lúc khởi tạo tĩnh, tham chiếu ngược sẽ thành vòng).
// Thiết kế: docs/thiet-ke/ban-do-v2.md (map), quai-vat-v2.md (quái), nhiem-vu-v2.md (NPC giao việc).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class WorldV2
    {
        /* ---------- Hàm dựng gọn (chỉ dùng trong tệp này) ---------- */
        /// <summary>Người: áo c1, viền tối c2, màu nhấn c3</summary>
        static Look H(string c1, string c2, string c3, string hat, string weapon, double? scale = null, bool female = false, string hair = null, string skin = null, bool beard = false) =>
            new Look { Body = "human", C1 = c1, C2 = c2, C3 = c3, Hat = hat, Weapon = weapon, Scale = scale, Female = female ? true : (bool?)null, Hair = hair, Skin = skin, Beard = beard ? true : (bool?)null };
        /// <summary>Thú bốn chân: mặc định dáng sói; tusk là dáng heo, stripes là hổ</summary>
        static Look B(string c1, string c2, string c3, double scale, bool tusk = false, bool stripes = false) =>
            new Look { Body = "beast", C1 = c1, C2 = c2, C3 = c3, Scale = scale, Tusk = tusk ? true : (bool?)null, Stripes = stripes ? true : (bool?)null };
        /// <summary>Thân khác: 'snake' | 'spider' | 'ghost'</summary>
        static Look O(string body, string c1, string c2, string c3, double? scale = null) => new Look { Body = body, C1 = c1, C2 = c2, C3 = c3, Scale = scale };
        /// <summary>Quái thường; proj khác null là đánh xa</summary>
        static MobDef M(string id, string name, string elem, Look look, double hp, double atk, double spd, double range, double atkCd, double xp, double aggro, string proj = null, string dmg = null, double? pdefK = null, double? mdefK = null) =>
            new MobDef { Id = id, Name = name, Elem = elem, Look = look, Hp = hp, Atk = atk, Spd = spd, Range = range, AtkCd = atkCd, Xp = xp, Aggro = aggro, Proj = proj, Dmg = dmg, PdefK = pdefK, MdefK = mdefK };
        /// <summary>Boss map; special: 'slam' | 'summon' | 'poison' | 'frost' | 'blood'</summary>
        static MobDef X(string id, string name, string elem, Look look, double hp, double atk, double spd, double range, double atkCd, double xp, double aggro, string special, string proj = null, string dmg = null, double? pdefK = null, double? mdefK = null) =>
            new MobDef { Id = id, Name = name, Elem = elem, Look = look, Hp = hp, Atk = atk, Spd = spd, Range = range, AtkCd = atkCd, Xp = xp, Aggro = aggro, Boss = true, Special = special, Proj = proj, Dmg = dmg, PdefK = pdefK, MdefK = mdefK };
        static CampDef C(string mob, double lvl) => new CampDef { Mob = mob, Lvl = lvl };
        static MapDef Thanh(string id, string name, string desc, double seed) =>
            new MapDef { Id = id, Name = name, Desc = desc, Min = 1, Max = 99, Size = 72, Seed = seed, Theme = "town", Town = true, Kind = "thanh", Camps = new List<CampDef>() };
        static MapDef Ngoai(string id, string name, string desc, double min, double max, double size, double seed, string theme, string skin, string hub, MapBoss boss, params CampDef[] camps) =>
            new MapDef { Id = id, Name = name, Desc = desc, Min = min, Max = max, Size = size, Seed = seed, Theme = theme, Skin = skin, Hub = hub, Kind = "ngoai", Camps = new List<CampDef>(camps), Boss = boss };
        static MapBoss Bs(string mob, double lvl, double respawn) => new MapBoss { Mob = mob, Lvl = lvl, Respawn = respawn };
        static NpcDef N(string id, string name, string role, string map, string spot, Look look, string hint) =>
            new NpcDef { Id = id, Name = name, Role = role, Map = map, Spot = spot, Look = look, Hint = hint };

        // Bảng màu theo thế lực (quai-vat-v2.md mục 2): lưu manh, sơn tặc màu đất; quan binh Tống đỏ và thép; quân Liêu nâu lông thú
        // và lam lục; dư đảng Huyết Liên đỏ thẫm và đen; xác sống xám lục; Thiết Diêu (Tây Hạ) nâu sẫm và vàng cát; hải tặc chàm.
        // Mũ và binh khí lấy trong CrowdProps.HATS, WEAPONS (Runtime): lính đội 'helmet', hòa thượng 'monk', khách Tây Vực 'turban'.
        public static readonly List<MobDef> MOBS = new List<MobDef>
        {
            // Hạnh Hoa Thôn, cấp 8 đến 18
            M("luumanh", "Lưu manh", "tho", H("#8a7a5c", "#4a3f30", "#b5563a", "band", "pole"), 0.95, 0.9, 2.6, 1.3, 1.5, 1, 3.5),
            M("condo", "Côn đồ", "kim", H("#9a6a48", "#3a2a20", "#c9a24a", "band", "club", 1.08, beard: true), 1.1, 1, 2.6, 1.3, 1.6, 1.1, 4),
            M("soidat", "Sói đất", "moc", B("#b59a62", "#6a5636", "#e8dcc0", 0.8), 0.85, 1, 3.4, 1.2, 1.2, 1, 4.5),
            M("bogiap", "Bọ giáp sắt", "tho", O("spider", "#2c3038", "#15171c", "#8fa3b8", 0.85), 1.1, 0.95, 2.4, 1.2, 1.5, 1.05, 3, pdefK: 1.25),
            M("lonloi", "Lợn lòi", "tho", B("#3c3632", "#211d1b", "#efe6d0", 0.95, tusk: true), 1.25, 1, 2.6, 1.2, 1.6, 1.1, 0),
            X("hannha", "Hàn Nha Mật Sứ", "thuy", H("#2b2f3a", "#5a4630", "#7fd0d8", "hood", "blade", 1.45), 13, 1.55, 3, 1.9, 1.5, 16, 5.5, "frost"),
            // Long Tuyền Thôn, cấp 18 đến 27
            M("caolua", "Cáo lửa", "moc", B("#c8582a", "#5a2414", "#f4e4cc", 0.75), 0.85, 1.05, 3.5, 1.2, 1.2, 1, 5),
            M("tromngoc", "Kẻ trộm ngọc", "kim", H("#3f4a44", "#1f2724", "#7fd6a8", "hood", "dagger"), 0.95, 1.05, 3.1, 1.3, 1.3, 1.1, 4.5),
            M("thaokhau", "Thảo khấu", "kim", H("#7a6a3c", "#3a321f", "#b8482c", "straw", "blade"), 1.15, 1.1, 2.8, 1.3, 1.5, 1.15, 5),
            M("khaucung", "Thảo khấu cung thủ", "kim", H("#6f7040", "#34351f", "#c9a24a", "straw", "bow"), 0.8, 0.95, 2.6, 5.5, 1.9, 1.1, 6, "arrow"),
            X("khauvuong", "Thiết Tí Khấu Vương", "kim", H("#6a3a22", "#2a1a12", "#d9a441", "band", "hammer", 1.5, beard: true), 14, 1.55, 2.8, 1.9, 1.6, 17, 5.5, "slam"),
            // Giang Tân Thôn, cấp 21 đến 40: xác sống và hồn ma (hệ Âm của tài liệu tham chiếu, tạm là hệ Thủy kháng ngoại công cao)
            M("huthi", "Hủ thi", "thuy", H("#5a6a52", "#2a3328", "#9a8a4a", "band", "claw", skin: "#8fa58a"), 1.3, 1, 2.2, 1.3, 1.7, 1.1, 4, pdefK: 1.3, mdefK: 0.8),
            M("hanhthi", "Hành thi", "thuy", H("#3a4a5a", "#1c2630", "#e6c84a", "official", "claw", skin: "#a9b79a"), 1.25, 1.1, 2.6, 1.3, 1.5, 1.15, 4.5, pdefK: 1.3, mdefK: 0.8),
            M("vonghon", "Vong hồn", "thuy", O("ghost", "#d8e4e0", "#6f8a8a", "#f4fbf8"), 0.8, 1.05, 2.9, 4.5, 1.9, 1.1, 5.5, "ghostfire", "noi", 1.4, 0.7),
            M("amhon", "Âm hồn", "thuy", O("ghost", "#8fd0a0", "#2f6a4a", "#d8ffe0", 1.1), 0.9, 1.1, 3, 4.8, 1.8, 1.2, 6, "ghostfire", "noi", 1.4, 0.7),
            X("quytannuong", "Quỷ Tân Nương", "thuy", H("#a3202a", "#2a0f14", "#e8c46a", "long", "claw", 1.5, female: true, hair: "#1a1a1e", skin: "#c9d6cc"), 17, 1.6, 2.8, 4.6, 1.6, 20, 6, "summon", "ghostfire", "noi", 1.2, 0.9),
            // Vân Mộng Trạch, cấp 33 đến 40
            M("rannuoc", "Rắn nước đầm", "thuy", O("snake", "#3f6a6a", "#1f3a3c", "#d8d07a"), 0.85, 1.05, 2.9, 1.2, 1.3, 1, 3.5),
            M("thuykhau", "Thủy khấu", "tho", H("#4f5a3a", "#262c1c", "#9a7a3a", "straw", "blade"), 1.15, 1.1, 2.7, 1.3, 1.5, 1.15, 4.5),
            M("bocapdam", "Bọ cạp đầm", "moc", O("spider", "#4a6a3a", "#22331c", "#b8f06a"), 1.05, 1.1, 3, 1.4, 1.3, 1.1, 4.5, pdefK: 1.2),
            M("liendao", "Tàn Liên đao khách", "hoa", H("#8f1f24", "#1c0c0f", "#c9a24a", "hood", "blade"), 1.2, 1.15, 3, 1.4, 1.4, 1.25, 5.5),
            X("danchu", "Chướng Khí Đàn Chủ", "hoa", H("#5a1418", "#1a0a0c", "#9be86a", "mask", "staff", 1.5), 17, 1.6, 2.8, 4.6, 1.6, 20, 6, "poison", "fire", "noi"),
            // Lương Sơn Bạc, cấp 34 đến 47
            M("laula", "Lâu la giả danh", "tho", H("#6a5a3c", "#2f2819", "#b03a2e", "band", "axe"), 1.15, 1.05, 2.7, 1.3, 1.5, 1.1, 4.5),
            M("quanbinh", "Quan binh", "thuy", H("#a8322a", "#5a6068", "#c8ccd2", "helmet", "blade"), 1.25, 1.1, 2.7, 1.3, 1.5, 1.2, 5, pdefK: 1.15),
            M("camtu", "Cảm tử quân", "hoa", H("#b3262a", "#3a3f46", "#e8c46a", "band", "pole"), 1.1, 1.15, 3.1, 1.4, 1.3, 1.25, 6),
            M("mattham", "Mật thám", "thuy", H("#5a5f66", "#2a2d32", "#a8b0b8", "mask", "bow"), 0.85, 1, 3, 5, 1.8, 1.2, 6, "arrow"),
            X("giatoanphong", "Giả Toàn Phong", "tho", H("#2a2622", "#5a1a14", "#d9a441", "band", "axe", 1.6, skin: "#7a5a44", beard: true), 18, 1.6, 2.9, 1.9, 1.5, 21, 6, "slam"),
            // Kiếm Các Thục Đạo, cấp 36 đến 42
            M("nontre", "Đao khách nón tre", "kim", H("#5a5f4a", "#2a2d22", "#c8b070", "straw", "blade"), 1.15, 1.1, 2.8, 1.4, 1.5, 1.15, 5),
            M("soithuc", "Sói núi Thục", "moc", B("#5f6a70", "#30383c", "#d8dcd8", 0.9), 0.95, 1.1, 3.6, 1.2, 1.2, 1.05, 5.5),
            M("kiemcuong", "Cuồng kiếm khách", "thuy", H("#3c5a78", "#1c2a3a", "#d8e6f0", "long", "sword", hair: "#2a2a30"), 1, 1.15, 3.2, 1.5, 1.3, 1.2, 5.5),
            M("dieutham", "Thiết Diêu thám tử", "kim", H("#4a4238", "#1f1a15", "#b8a06a", "mask", "bow"), 0.85, 1, 2.9, 5.2, 1.9, 1.2, 6, "arrow"),
            X("doankieu", "Đoạn Kiều Thiết Diêu", "kim", H("#3a342c", "#15120e", "#d0b060", "mask", "hammer", 1.55), 18, 1.6, 2.8, 2, 1.6, 21, 6, "slam", pdefK: 1.2),
            // Nhị Long Sơn, cấp 38 đến 48
            M("soidoi", "Sói đói", "hoa", B("#6a5248", "#33241f", "#e8d8c8", 0.9), 0.9, 1.1, 3.6, 1.2, 1.2, 1.05, 6),
            M("sancung", "Thợ săn lậu cầm cung", "kim", H("#6a5a40", "#352c20", "#a8c070", "hood", "bow"), 0.85, 1, 2.7, 5.5, 1.9, 1.15, 6, "arrow"),
            M("hovang", "Hổ vàng", "kim", B("#d99a3a", "#2a2420", "#f6ecd8", 1.05, stripes: true), 1.1, 1.15, 3.5, 1.4, 1.3, 1.2, 5.5),
            M("sanxoa", "Thợ săn lậu cầm chĩa", "kim", H("#5f4a34", "#2c2218", "#c9a24a", "hood", "spear", beard: true), 1.25, 1.1, 2.8, 1.5, 1.5, 1.2, 5),
            X("hovuong", "Kim Tình Hổ Vương", "kim", B("#e8a83a", "#1f1a16", "#fff2c8", 1.7, stripes: true), 19, 1.65, 3.5, 2, 1.4, 22, 6.5, "summon"),
            // Kiếm Môn Quan, cấp 39 đến 49
            M("daothue", "Đao khách thuê", "kim", H("#5a4a3a", "#2a221a", "#a8a8a0", "band", "blade"), 1.15, 1.1, 2.8, 1.3, 1.5, 1.15, 5),
            M("linhgia", "Lính giả áo Tống", "thuy", H("#8f3a34", "#4a5058", "#b8bcc2", "helmet", "blade"), 1.25, 1.1, 2.7, 1.3, 1.5, 1.2, 5, pdefK: 1.15),
            M("tusi", "Tử sĩ khăn đỏ", "hoa", H("#3a3a40", "#b3262a", "#e0b04a", "band", "pole"), 1.1, 1.15, 3.2, 1.4, 1.3, 1.25, 6),
            M("hoangmac", "Đao khách hoang mạc", "tho", H("#b89a62", "#5a4628", "#e8dcc0", "turban", "blade"), 1.3, 1.15, 3, 1.4, 1.4, 1.3, 5.5),
            X("dieutuong", "Thiết Diêu Thống Lĩnh", "kim", H("#2f2a26", "#6a5a3a", "#e0c070", "helmet", "axe", 1.6, beard: true), 19, 1.65, 2.9, 2, 1.5, 23, 6.5, "summon", pdefK: 1.25),
            // Vũ Di Sơn, cấp 40 đến 46
            M("nganho", "Cáo bạc", "kim", B("#d8dde2", "#7a8490", "#f8fafc", 0.8), 0.9, 1.1, 3.6, 1.2, 1.2, 1.1, 5),
            M("ranluc", "Rắn lục núi", "moc", O("snake", "#5fae4a", "#2a5a2c", "#f0e05a"), 0.85, 1.1, 2.9, 1.2, 1.3, 1.05, 4),
            M("trommo", "Kẻ đào trộm", "tho", H("#5a5248", "#2a2622", "#c8a85a", "hood", "hammer"), 1.2, 1.1, 2.7, 1.3, 1.6, 1.2, 4.5),
            M("tratac", "Trà tặc", "moc", H("#4f6a44", "#253322", "#d8c070", "straw", "blade"), 1.15, 1.15, 2.9, 1.3, 1.4, 1.2, 5),
            X("hochua", "Ngân Sương Hồ Chúa", "thuy", B("#eef2f6", "#8fa6bc", "#bfe6ff", 1.6), 18, 1.6, 3.6, 1.9, 1.4, 21, 6.5, "frost"),
            // Nhạn Môn Quan, cấp 42 đến 52
            M("lieucung", "Liêu cung binh", "moc", H("#7a5a3c", "#1f5a5f", "#d8c8a0", "hood", "bow"), 0.85, 1.05, 2.8, 5.5, 1.9, 1.2, 6, "arrow"),
            M("daongu", "Lính đào ngũ", "thuy", H("#8a4a40", "#50565e", "#a8acb0", "band", "blade"), 1.15, 1.1, 2.7, 1.3, 1.5, 1.15, 4.5),
            M("lieudao", "Liêu đao binh", "hoa", H("#6f4f34", "#1c4f55", "#c9a24a", "hood", "blade"), 1.25, 1.15, 3, 1.4, 1.4, 1.25, 5.5),
            M("lieuthuong", "Liêu thương binh", "moc", H("#5f4630", "#236068", "#e0d0a0", "hood", "spear", 1.08), 1.35, 1.15, 3.1, 1.5, 1.5, 1.3, 5.5, pdefK: 1.15),
            X("thietlang", "Thiết Lang Tiên Phong", "moc", H("#4a3524", "#1a6a72", "#f0d890", "helmet", "axe", 1.6, beard: true), 20, 1.65, 3.1, 2, 1.5, 24, 6.5, "slam", pdefK: 1.2),
            // Thanh Thành Sơn, cấp 50 đến 61
            M("kiemta", "Tà kiếm khách", "thuy", H("#2c3a5a", "#12161f", "#7fb0e8", "long", "sword", hair: "#d8d8e0"), 1.1, 1.15, 3.2, 1.5, 1.3, 1.25, 5.5),
            M("nhenrung", "Nhện rừng trúc", "moc", O("spider", "#3f5a34", "#1c2a18", "#e0d04a"), 1, 1.1, 3.2, 1.3, 1.2, 1.1, 5),
            M("tadao", "Đạo sĩ lạc đạo", "hoa", H("#4a3a5a", "#1f1828", "#e8a03a", "topknot", "staff", beard: true), 0.9, 1.1, 2.8, 4.8, 1.8, 1.25, 6, "fire", "noi", mdefK: 1.2),
            M("trunggiap", "Trùng giáp", "tho", O("spider", "#6a5a34", "#2f2716", "#d8b04a", 1.15), 1.35, 1.1, 2.6, 1.4, 1.6, 1.25, 4.5, pdefK: 1.3),
            X("trungmau", "Thiên Túc Trùng Mẫu", "moc", O("spider", "#4a2f5a", "#1c1224", "#b8f06a", 1.7), 20, 1.65, 3, 2, 1.5, 24, 6.5, "poison", pdefK: 1.25),
            // Đông Hải Hải Tân, cấp 52 đến 66
            M("cuada", "Cua đá bãi triều", "thuy", O("spider", "#4a7a8a", "#1f3a44", "#e8f0d8"), 1.3, 1.05, 2.5, 1.3, 1.6, 1.15, 3.5, pdefK: 1.3),
            M("thuytac", "Thủy tặc", "thuy", H("#2f3a6a", "#141a33", "#d8c070", "band", "blade"), 1.15, 1.1, 2.9, 1.3, 1.5, 1.2, 5),
            M("langkhach", "Lãng khách Đông Doanh", "kim", H("#3a3f5f", "#191c2c", "#e8e0d0", "topknot", "sword"), 1.1, 1.15, 3.3, 1.5, 1.3, 1.3, 6),
            M("haikhau", "Hải khấu Đông Doanh", "thuy", H("#27315a", "#10152a", "#c8423a", "band", "bow"), 0.9, 1.05, 2.9, 5, 1.8, 1.25, 6, "arrow"),
            X("thuyenchu", "Hắc Triều Thuyền Chủ", "thuy", H("#1f2748", "#0c0f1f", "#e8c46a", "band", "sword", 1.6, beard: true), 21, 1.7, 3.1, 2, 1.5, 25, 6.5, "summon"),
            // Phong Đô Quỷ Thành, cấp 53 đến 68: toàn quỷ (hệ Âm của tài liệu tham chiếu)
            M("xichquy", "Xích tiểu quỷ", "thuy", H("#7a2a20", "#2a1210", "#e8b04a", "band", "blade", 0.85, skin: "#c84a3a"), 1, 1.1, 3.3, 1.3, 1.2, 1.15, 5.5, pdefK: 1.3, mdefK: 0.8),
            M("quysai", "Quỷ sai cầm chĩa", "thuy", H("#5a2a2a", "#1f1012", "#c9a24a", "official", "spear", skin: "#b8453a"), 1.25, 1.1, 2.8, 1.5, 1.5, 1.2, 5, pdefK: 1.3, mdefK: 0.8),
            M("lamtrao", "Lam trảo quỷ", "thuy", H("#2a3a6a", "#10182c", "#8fd8ff", "mask", "claw", skin: "#5a7ac8"), 0.9, 1.1, 3, 4.6, 1.8, 1.25, 6, "ghostfire", "noi", 1.3, 0.8),
            M("oanquy", "Oán nữ", "thuy", O("ghost", "#e8e8f0", "#3a3a4a", "#c8423a", 1.05), 0.9, 1.15, 3, 4.8, 1.8, 1.25, 6, "ghostfire", "noi", 1.4, 0.7),
            M("acquy", "Ác quỷ sừng đỏ", "thuy", H("#3a1a1a", "#150a0a", "#e84a2a", "crown", "hammer", 1.2, skin: "#8a2a22"), 1.4, 1.15, 2.7, 1.5, 1.6, 1.3, 5.5, pdefK: 1.4, mdefK: 0.8),
            X("quysoai", "Quỷ Soái Vô Diện", "thuy", H("#2a2f3a", "#0f1218", "#7fe0c0", "mask", "axe", 1.7, skin: "#9fb08d"), 24, 1.75, 3, 2, 1.5, 28, 7, "blood", pdefK: 1.25, mdefK: 0.9),
            // Đại Thảo Nguyên, cấp 55 đến 64
            M("soithao", "Sói thảo nguyên", "moc", B("#a89a78", "#5a5038", "#f0e8d0", 0.95), 1, 1.1, 3.6, 1.2, 1.2, 1.1, 6),
            M("matac", "Mã tặc", "tho", H("#7a5f3a", "#3a2c1a", "#c8423a", "hood", "blade", beard: true), 1.2, 1.15, 3.1, 1.4, 1.4, 1.2, 5.5),
            M("cungdumuc", "Cung thủ du mục", "hoa", H("#8a6a44", "#1f5a5f", "#e8d8a8", "hood", "bow"), 0.9, 1.1, 2.9, 5.5, 1.8, 1.25, 6, "arrow"),
            M("vosidumuc", "Võ sĩ du mục", "hoa", H("#6a4a2c", "#236068", "#e0c070", "helmet", "blade", 1.1), 1.35, 1.15, 3.1, 1.4, 1.4, 1.3, 5.5, pdefK: 1.15),
            X("langtuong", "Kim Trướng Lang Tướng", "hoa", H("#5a3a1f", "#1a6a72", "#ffd870", "crown", "axe", 1.65, beard: true), 22, 1.7, 3.2, 2, 1.5, 26, 7, "summon", pdefK: 1.2),
        };

        // Thứ tự: ba thành, rồi map ngoài theo cấp tăng dần (bảng ở the-gioi-v2.md mục 2). Seed không trùng nhau và không trùng sáu map cũ.
        public static readonly List<MapDef> MAPS = new List<MapDef>
        {
            Thanh("bienkinh", "Biện Kinh", "Kinh đô nhà Tống: ngự đạo thẳng tắp, cờ đỏ rợp trời, chuyện thiên hạ đều qua đây trước.", 131),
            Thanh("thanhdo", "Thành Đô", "Đất Thục xanh trúc và mái cong, chợ gấm họp tới khuya dưới chân chùa cổ.", 137),
            Thanh("tuyenchau", "Tuyền Châu", "Thương cảng phương nam, thuyền buôn bốn biển chen nhau dưới bóng tháp đá.", 139),
            Ngoai("hanhhoa", "Hạnh Hoa Thôn", "Thôn hoa hạnh ngoài cổng nam kinh thành, đẹp thì đẹp mà lưu manh nhiều hơn hoa.", 8, 18, 56, 149, "bamboo", "thon", "bienkinh", Bs("hannha", 19, 150),
                C("luumanh", 8), C("luumanh", 9), C("condo", 10), C("soidat", 11), C("bogiap", 12), C("soidat", 13), C("condo", 14), C("lonloi", 15), C("bogiap", 16), C("lonloi", 17)),
            Ngoai("longtuyen", "Long Tuyền Thôn", "Làng lò kiếm bên suối, cáo lửa rình gà còn thảo khấu rình sắt.", 18, 27, 58, 151, "bamboo", "thon", "tuyenchau", Bs("khauvuong", 28, 170),
                C("caolua", 18), C("caolua", 19), C("tromngoc", 20), C("caolua", 21), C("tromngoc", 22), C("thaokhau", 23), C("khaucung", 24), C("thaokhau", 25), C("khaucung", 26), C("thaokhau", 27)),
            Ngoai("giangtan", "Giang Tân Thôn", "Thôn bến sông không còn người sống, đêm xuống thì người chết ra đồng.", 21, 40, 60, 157, "grave", "thon_hoang", "thanhdo", Bs("quytannuong", 41, 220),
                C("huthi", 21), C("huthi", 23), C("huthi", 25), C("hanhthi", 27), C("hanhthi", 29), C("vonghon", 31), C("hanhthi", 33), C("vonghon", 35), C("amhon", 37), C("amhon", 39)),
            Ngoai("vanmong", "Vân Mộng Trạch", "Đầm cổ mù sương, lối đi chỉ rộng bằng lưng trâu, còn lại là bùn và thứ nằm dưới bùn.", 33, 40, 60, 163, "bamboo", "dam_lay", "tuyenchau", Bs("danchu", 42, 200),
                C("rannuoc", 33), C("rannuoc", 34), C("thuykhau", 35), C("bocapdam", 36), C("thuykhau", 37), C("bocapdam", 38), C("liendao", 38), C("liendao", 39), C("liendao", 40)),
            Ngoai("luongson", "Lương Sơn Bạc", "Bến nước mênh mông lau sậy, quan binh vây ngoài, cờ giả cắm trong.", 34, 47, 62, 167, "bamboo", "dam_lay", "bienkinh", Bs("giatoanphong", 49, 210),
                C("laula", 34), C("laula", 36), C("laula", 38), C("quanbinh", 40), C("quanbinh", 42), C("quanbinh", 44), C("camtu", 45), C("mattham", 46), C("camtu", 47)),
            Ngoai("kiemcac", "Kiếm Các Thục Đạo", "Đường vào Thục treo trên vách đá, ai giữ cây cầu cuối đạo thì giữ cả đất Thục.", 36, 42, 60, 173, "ridge", "nui_da", "thanhdo", Bs("doankieu", 44, 200),
                C("nontre", 36), C("soithuc", 36), C("nontre", 37), C("kiemcuong", 38), C("soithuc", 38), C("kiemcuong", 39), C("nontre", 40), C("dieutham", 41), C("kiemcuong", 41), C("dieutham", 42)),
            Ngoai("nhilong", "Nhị Long Sơn", "Hai dãy núi nằm như hai con rồng ngủ, thợ săn lậu và hổ vàng tranh nhau từng lối mòn.", 38, 48, 60, 179, "ridge", "nui_da", "bienkinh", Bs("hovuong", 50, 210),
                C("soidoi", 38), C("soidoi", 39), C("sancung", 41), C("soidoi", 42), C("hovang", 43), C("sancung", 44), C("hovang", 45), C("sanxoa", 46), C("sanxoa", 47), C("hovang", 48)),
            Ngoai("kiemmon", "Kiếm Môn Quan", "Cửa ải hai vách dựng đứng, lính trên thành mặc áo Tống nhưng không ai nhận ra mặt.", 39, 49, 62, 181, "ridge", "bien_ai", "thanhdo", Bs("dieutuong", 51, 220),
                C("daothue", 39), C("daothue", 40), C("daothue", 41), C("linhgia", 43), C("linhgia", 44), C("tusi", 45), C("linhgia", 45), C("tusi", 46), C("hoangmac", 48), C("hoangmac", 49)),
            Ngoai("vudi", "Vũ Di Sơn", "Núi trà chín khúc suối, cáo bạc chạy trong sương, dưới gốc tùng nào đó có người đang đào.", 40, 46, 58, 191, "ridge", "nui_da", "tuyenchau", Bs("hochua", 48, 200),
                C("nganho", 40), C("ranluc", 41), C("nganho", 42), C("trommo", 42), C("ranluc", 43), C("trommo", 44), C("tratac", 44), C("tratac", 45), C("tratac", 46)),
            Ngoai("nhanmon", "Nhạn Môn Quan", "Ải bắc gió thổi quanh năm, bên này cờ Tống, bên kia khói bếp quân Liêu.", 42, 52, 62, 193, "ridge", "bien_ai", "bienkinh", Bs("thietlang", 54, 240),
                C("lieucung", 42), C("daongu", 43), C("lieudao", 44), C("daongu", 45), C("lieudao", 46), C("lieucung", 47), C("lieudao", 48), C("lieuthuong", 49), C("lieuthuong", 50), C("lieuthuong", 52)),
            Ngoai("thanhthanh", "Thanh Thành Sơn", "Núi xanh như thành lũy, đạo quán bỏ hoang, sâu bọ lớn dần theo từng tầng mây.", 50, 61, 62, 197, "bamboo", null, "thanhdo", Bs("trungmau", 63, 260),
                C("kiemta", 50), C("kiemta", 51), C("nhenrung", 52), C("kiemta", 53), C("nhenrung", 54), C("tadao", 55), C("nhenrung", 56), C("tadao", 57), C("trunggiap", 59), C("trunggiap", 61)),
            Ngoai("donghai", "Đông Hải Hải Tân", "Bãi biển gió mặn, triều rút lộ xác thuyền, triều lên thì hải khấu lên theo.", 52, 66, 64, 199, "bamboo", "bo_bien", "tuyenchau", Bs("thuyenchu", 68, 280),
                C("cuada", 52), C("cuada", 54), C("thuytac", 55), C("thuytac", 56), C("cuada", 57), C("thuytac", 58), C("langkhach", 60), C("langkhach", 62), C("haikhau", 64), C("haikhau", 66)),
            Ngoai("phongdo", "Phong Đô Quỷ Thành", "Thành của người chết: đèn xanh treo dọc phố, chợ họp lúc nửa đêm, không ai trả tiền thật.", 53, 68, 64, 211, "grave", "quy_thanh", "thanhdo", Bs("quysoai", 70, 300),
                C("xichquy", 53), C("quysai", 54), C("xichquy", 56), C("quysai", 58), C("lamtrao", 60), C("lamtrao", 62), C("oanquy", 64), C("oanquy", 66), C("acquy", 67), C("acquy", 68)),
            Ngoai("thaonguyen", "Đại Thảo Nguyên", "Cỏ tới chân trời, tiếng vó ngựa đến trước bóng người, bên kia là trướng vàng của nước Liêu.", 55, 64, 64, 223, "ridge", "thao_nguyen", "bienkinh", Bs("langtuong", 66, 280),
                C("soithao", 55), C("soithao", 56), C("matac", 57), C("soithao", 58), C("matac", 59), C("cungdumuc", 60), C("cungdumuc", 61), C("vosidumuc", 62), C("vosidumuc", 63), C("vosidumuc", 64)),
        };

        // Mỗi thành: dược sư, thợ rèn, thương nhân, xa phu và người giao việc (nhiem-vu-v2.md). Chỗ đứng là khóa trong Towns.SPOT_KEYS,
        // mỗi chỗ một người. Nhân vật lịch sử giữ tên (Khấu Chuẩn, Xa Thái Quân, Phạm Trọng Yêm), Chu Quý lấy từ Thủy Hử; còn lại tự đặt.
        public static readonly List<NpcDef> NPCS = new List<NpcDef>
        {
            /* ---------- Biện Kinh ---------- */
            N("bk_duocsu", "Dược sư Hồ Tế Sinh", "doctor", "bienkinh", "duoc_diem", H("#8fb8a0", "#35584a", "#f0ead8", "long", null, hair: "#d8d2c6", beard: true), "Mua thuốc"),
            N("bk_thoren", "Thợ rèn Lỗ Đại Chùy", "smith", "bienkinh", "binh_khi", H("#7a4a2c", "#2f1d16", "#b9b2a4", "band", "hammer", 1.1, beard: true), "Cường hóa, phân giải"),
            N("bk_thuongnhan", "Thương nhân Tiền Vạn Quán", "merchant", "bienkinh", "tap_hoa", H("#9a3a2c", "#431c17", "#e8c46a", "official", null, 1.05, beard: true), "Bán đồ"),
            N("bk_xaphu", "Xa phu Lão Mã", "xaphu", "bienkinh", "xa_phu", H("#6a5a44", "#2f271d", "#c9a24a", "straw", null, beard: true), "Thần hành"),
            // Bảng truy nã: thành nào cũng có (chủ dự án chốt 19/12/2026); bãi truy nã lấy quanh thành đang nhận (Game.AcceptBounty)
            N("bk_bodau", "Bổ đầu Thiết Diện", "bounty", "bienkinh", "quang_truong_4", H("#2e3640", "#7c2a22", "#c9a24a", "helmet", "blade", beard: true), "Nhiệm vụ truy nã, lặp lại"),
            // Sứ giả môn phái: thành nào cũng có một người ở chỗ đứng su_gia, giao nhiệm vụ sư môn (nhiem-vu-v2.md mục 6); bái sư vẫn ở Lạc Hà Trấn
            N("bk_sugia", "Sứ giả Mạc Thính Phong", "sumon", "bienkinh", "su_gia", H("#3a3f4a", "#a8323a", "#e8c46a", "official", "sword", hair: "#2a2420", beard: true), "Nhiệm vụ sư môn, lặp lại"),
            N("khauchuan", "Tể tướng Khấu Chuẩn", "quest", "bienkinh", "nha_mon", H("#7a2a36", "#2a1218", "#e8c46a", "official", null, hair: "#cfc8bc", beard: true), "Chuỗi Ba phong thư: Biện Kinh"),
            N("xathaiquan", "Xa Thái Quân", "quest", "bienkinh", "vo_su", H("#5a4a6a", "#241c2e", "#d8c890", "long", "staff", female: true, hair: "#e8e8ec"), "Chuỗi Khói lửa biên ải"),
            N("lucvanchu", "Tiên sinh Lục Vãn Chu", "quest", "bienkinh", "tuu_lau", H("#3a4a5a", "#1a222c", "#e8c46a", "topknot", "fan", hair: "#2a2420"), "Liên lạc viên Tịch Phong"),
            N("thoivanbut", "Sư gia Thôi Văn Bút", "quest", "bienkinh", "bang_cao_thi", H("#4a5a52", "#222b27", "#d8d0b8", "official", null, hair: "#3a3430"), "Việc của phủ doãn"),
            N("bk_vb_bac", "Vệ binh cổng bắc", "quest", "bienkinh", "cong_bac", H("#a8322a", "#5a6068", "#c8ccd2", "helmet", "blade"), "Canh cổng"),
            N("bk_vb_nam", "Vệ binh cổng nam", "quest", "bienkinh", "cong_nam", H("#a8322a", "#5a6068", "#c8ccd2", "helmet", "spear"), "Canh cổng, dẹp côn đồ"),
            N("bk_vb_dong", "Vệ binh cổng đông", "quest", "bienkinh", "cong_dong", H("#a8322a", "#5a6068", "#c8ccd2", "helmet", "blade", beard: true), "Canh cổng"),
            N("bk_vb_tay", "Vệ binh cổng tây", "quest", "bienkinh", "cong_tay", H("#a8322a", "#5a6068", "#c8ccd2", "helmet", "spear"), "Canh cổng"),
            N("tanghanhnhi", "Cô hái thuốc Tang Hạnh Nhi", "quest", "bienkinh", "hem_1", H("#d8a8b0", "#6a3a48", "#f4ecd8", "straw", null, female: true, hair: "#2a2420"), "Tìm ông nội mất tích"),
            N("chuquy", "Chủ quán Chu Quý", "quest", "bienkinh", "hem_2", H("#5a4a34", "#2a2218", "#c8423a", "band", null, 1.05, beard: true), "Chuỗi Lương Sơn"),
            N("bk_tieunhi", "Tiểu nhị A Tứ", "quest", "bienkinh", "quang_truong_1", H("#8a8a70", "#3f3f30", "#e8dcc0", "band", null), "Chuyện nghe ở tửu lầu"),
            N("thilang", "Thị lang Đỗ Thủ Chính", "quest", "bienkinh", "quang_truong_2", H("#3a5a7a", "#1a2a3a", "#e8c46a", "official", null, beard: true), "Việc Binh bộ"),
            N("hobatquy", "Lái ngựa Hồ Bất Quy", "quest", "bienkinh", "quang_truong_3", H("#7a5a3c", "#3a2a1a", "#1f5a5f", "hood", null, beard: true, skin: "#c89a70"), "Chuyện bên kia ải"),
            N("gioisan", "Hòa thượng Giới Sân", "quest", "bienkinh", "mieu", H("#c88a3a", "#6a3a1a", "#f0e0b0", "monk", "pole", skin: "#d8b890"), "Tăng Thiếu Lâm vân du"),
            /* ---------- Thành Đô ---------- */
            N("td_duocsu", "Dược sư Đường Tiểu Uyển", "doctor", "thanhdo", "duoc_diem", H("#7fb89a", "#2f5a48", "#f0ead8", "long", null, female: true, hair: "#1f1a18"), "Mua thuốc"),
            N("td_thoren", "Thợ rèn Mạnh Hỏa Lô", "smith", "thanhdo", "binh_khi", H("#6a4030", "#2a1a14", "#c8b8a0", "band", "hammer", 1.1), "Cường hóa, phân giải"),
            N("td_thuongnhan", "Thương nhân Cẩm Tứ Nương", "merchant", "thanhdo", "tap_hoa", H("#b8487a", "#4a1c34", "#f0d890", "long", null, female: true, hair: "#2a1f1c"), "Bán đồ"),
            N("td_xaphu", "Xa phu Thục Lão Tam", "xaphu", "thanhdo", "xa_phu", H("#5a6a4a", "#283020", "#c9a24a", "straw", null), "Thần hành"),
            N("td_bodau", "Bổ đầu Lôi Chấn Sơn", "bounty", "thanhdo", "bang_cao_thi", H("#34402e", "#7c2a22", "#c9a24a", "helmet", "blade"), "Nhiệm vụ truy nã, lặp lại"),
            N("td_sugia", "Sứ giả Liễu Tàng Thư", "sumon", "thanhdo", "su_gia", H("#34463e", "#8a3040", "#e8c46a", "topknot", "fan", female: true, hair: "#1f1a18"), "Nhiệm vụ sư môn, lặp lại"),
            N("phamtrongyem", "Tri phủ Phạm Trọng Yêm", "quest", "thanhdo", "nha_mon", H("#2f5a52", "#142a26", "#e8c46a", "official", null, hair: "#3a3430", beard: true), "Chuỗi Ba phong thư: Thành Đô"),
            N("catvongon", "Thầy bói Cát Vô Ngôn", "quest", "thanhdo", "quang_truong_1", H("#4a4a5a", "#20202a", "#d8c070", "topknot", "staff", hair: "#b8b8c0", beard: true), "Liên lạc viên Tịch Phong"),
            N("tinhnguyet", "Sư thái Tĩnh Nguyệt", "quest", "thanhdo", "mieu", H("#c8c8b8", "#6a6a5a", "#8fc8a8", "hood", null, female: true), "Chuỗi Quỷ thành"),
            N("td_nd_nam", "Nạn dân Lão Trương", "quest", "thanhdo", "cong_nam", H("#7a705c", "#3a352c", "#a89878", "straw", null, hair: "#c8c0b0", beard: true), "Người Giang Tân Thôn chạy nạn"),
            N("td_nd_bac", "Nạn dân Thím Lưu", "quest", "thanhdo", "cong_bac", H("#8a7a70", "#40383a", "#b8a890", "band", null, female: true, hair: "#4a4038"), "Người chạy nạn"),
            N("td_nd_dong", "Nạn dân A Ngưu", "quest", "thanhdo", "cong_dong", H("#6a6a58", "#30302a", "#a8a088", "band", null), "Người chạy nạn"),
            N("td_nd_tay", "Nạn dân Bà Tần", "quest", "thanhdo", "cong_tay", H("#807468", "#3a3430", "#b0a490", "hood", null, female: true, hair: "#d8d4cc"), "Người chạy nạn"),
            N("phucvien", "Viên ngoại Phúc Mãn Đường", "quest", "thanhdo", "quang_truong_2", H("#a86a2a", "#4a2c12", "#f0d070", "official", null, 1.08, beard: true), "Việc thiện, việc buôn"),
            N("manhthietquan", "Giáo úy Mạnh Thiết Quan", "quest", "thanhdo", "vo_su", H("#a8322a", "#5a6068", "#c8ccd2", "helmet", "blade", 1.05, beard: true), "Người của ải Kiếm Môn"),
            N("td_tieunhi", "Tiểu nhị A Mãn", "quest", "thanhdo", "tuu_lau", H("#7a8a6a", "#363f30", "#e8dcc0", "band", null), "Chuyện nghe ở tửu lầu"),
            /* ---------- Tuyền Châu ---------- */
            N("tc_duocsu", "Dược sư Lâm Bạch Truật", "doctor", "tuyenchau", "duoc_diem", H("#a8c8b8", "#40685a", "#f0ead8", "topknot", null, hair: "#2a2420", beard: true), "Mua thuốc"),
            N("tc_thoren", "Thợ rèn Âu Thiết Mao", "smith", "tuyenchau", "binh_khi", H("#4a5a6a", "#1f2830", "#b9b2a4", "band", "hammer", 1.1, skin: "#b88860"), "Cường hóa, phân giải"),
            N("tc_thuongnhan", "Thương nhân Bồ La Tân", "merchant", "tuyenchau", "tap_hoa", H("#e8e0d0", "#2f3a6a", "#e8c46a", "turban", null, skin: "#b8845a", beard: true), "Bán đồ"),
            N("tc_xaphu", "Xa phu Trần Thuận Phong", "xaphu", "tuyenchau", "xa_phu", H("#4a6a7a", "#1f3038", "#c9a24a", "straw", null), "Thần hành"),
            N("tc_bodau", "Bổ đầu Hải Thanh Phong", "bounty", "tuyenchau", "bang_cao_thi", H("#2a3c4e", "#7c2a22", "#c9a24a", "helmet", "blade"), "Nhiệm vụ truy nã, lặp lại"),
            N("tc_sugia", "Sứ giả Hàn Quy Phàm", "sumon", "tuyenchau", "su_gia", H("#2f3f58", "#a8323a", "#e8c46a", "hood", "staff", hair: "#cfc8bc", beard: true, skin: "#d0a880"), "Nhiệm vụ sư môn, lặp lại"),
            N("thachvonghai", "Đề cử Thạch Vọng Hải", "quest", "tuyenchau", "nha_mon", H("#2f3a6a", "#141a33", "#e8c46a", "official", null, hair: "#4a4440", beard: true), "Chuỗi Ba phong thư: Tuyền Châu"),
            N("lamthatnuong", "Thuyền nương Lam Thất Nương", "quest", "tuyenchau", "quang_truong_1", H("#3a6a8a", "#1a3040", "#f0e0b0", "straw", null, female: true, hair: "#1f1a18", skin: "#d0a880"), "Liên lạc viên Tịch Phong"),
            N("thanhhu", "Đạo trưởng Thanh Hư", "quest", "tuyenchau", "mieu", H("#3a4a6a", "#1a2030", "#d8e0f0", "topknot", "sword", hair: "#e0e0e8", beard: true), "Đạo sĩ Võ Đang vân du"),
            N("vientranhai", "Tiêu đầu Viên Trấn Hải", "quest", "tuyenchau", "tieu_cuc", H("#5a3a2a", "#2a1a12", "#d9a441", "band", "blade", 1.08, beard: true), "Tiêu cục Trấn Hải"),
            N("kimtoanban", "Quản kho Kim Toán Bàn", "quest", "tuyenchau", "thu_kho", H("#6a6a4a", "#303020", "#e8c46a", "official", null), "Kho Thị bạc ty"),
            N("haitau", "Bà bán canh Hải Tẩu", "quest", "tuyenchau", "quang_truong_2", H("#c87a5a", "#5a3020", "#f0e8d0", "band", null, female: true, hair: "#3a3028"), "Hàng canh đầu bến"),
        };
    }
}
