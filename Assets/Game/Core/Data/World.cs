// Port của src/data/world.ts. Bảng MOBS, MAPS, NPCS sinh từ literal của bản web (giữ nguyên số, thứ tự khóa và comment).
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public sealed class MobHardDef { public double Hp, Atk, Loot, Boss, From, Full; }

    public class NpcDef
    {
        public string Id;
        public string Name;
        /// <summary>'quest' | 'smith' | 'doctor' | 'merchant' | 'bounty' | 'rebirth' | 'sect'</summary>
        public string Role;
        public double X, Y;
        public Look Look;
        public string Hint;
        /// <summary>Thành thị NPC đứng (id map); mặc định Lạc Hà Trấn</summary>
        public string Map = "lacha";
        /// <summary>Chỗ đứng có tên trong thành (Towns.SPOT_KEYS); có thì X, Y lấy từ TownDef.Spots lúc nạp</summary>
        public string Spot;
    }

    public static class World
    {
        static MobDef M(MobDef m) => m;

        public static readonly JsMap<MobDef> MOBS = FromEntries(Join(Join(new List<MobDef>
        {
            // Thanh Trúc Lâm
            // Hình nhân gỗ cho chế độ thử võ công: đứng yên, không đánh, không cho kinh nghiệm (Game.callDummies)
            M(new MobDef { Id = "honhan", Elem = "vo", Name = "Hình nhân gỗ", Look = new Look { Body = "human", C1 = "#8a6a44", C2 = "#5a4028", C3 = "#c9a24a", Hat = "band", Rig = "honhan" }, Hp = 40, Atk = 0, Spd = 0, Range = 1, AtkCd = 99, Xp = 0, Aggro = 0 }),
            // Đấu thủ lôi đài (Game.Duel.cs): hình người theo màu phái, chỉ số do Game đặt lại theo người chơi nên Hp, Atk ở đây không dùng.
            // Tên ở đây chỉ là nhãn dự phòng: mỗi trận Game đặt tên theo ArenaText.FIGHTERS
            M(new MobDef { Id = "dauthu_thieulam", Elem = "vo", Name = "Đấu thủ Thiếu Lâm", Look = new Look { Body = "human", C1 = "#c8782a", C2 = "#7d2a1c", C3 = "#e8c46a", Hat = "monk", Weapon = "staff", Hair = "#2a1a14" }, Hp = 1, Atk = 1, Spd = 4.3, Range = 1.7, AtkCd = 1.1, Xp = 0, Aggro = 40 }),
            M(new MobDef { Id = "dauthu_vodang", Elem = "vo", Name = "Đấu thủ Võ Đang", Look = new Look { Body = "human", C1 = "#e9e4d4", C2 = "#27405c", C3 = "#8fb7c9", Hat = "topknot", Weapon = "sword", Hair = "#191517", Beard = true }, Hp = 1, Atk = 1, Spd = 4.3, Range = 5, AtkCd = 1.3, Xp = 0, Aggro = 40, Proj = "arrow" }),
            M(new MobDef { Id = "dauthu_ngami", Elem = "vo", Name = "Đấu thủ Nga Mi", Look = new Look { Body = "human", Female = true, C1 = "#d9a7b8", C2 = "#8e3f5c", C3 = "#f4e3d7", Hat = "long", Weapon = "whisk", Hair = "#1d1418" }, Hp = 1, Atk = 1, Spd = 4.3, Range = 5.5, AtkCd = 1.3, Xp = 0, Aggro = 40, Proj = "arrow" }),
            M(new MobDef { Id = "dauthu_duongmon", Elem = "vo", Name = "Đấu thủ Đường Môn", Look = new Look { Body = "human", C1 = "#2f4a44", C2 = "#171f22", C3 = "#c9a24a", Hat = "mask", Weapon = "xbow", Hair = "#14110f" }, Hp = 1, Atk = 1, Spd = 4.3, Range = 6.5, AtkCd = 1.4, Xp = 0, Aggro = 40, Proj = "arrow" }),
            M(new MobDef { Id = "dauthu_ngudoc", Elem = "vo", Name = "Đấu thủ Ngũ Độc", Look = new Look { Body = "human", C1 = "#54347a", C2 = "#25163a", C3 = "#8ccf5a", Hat = "horns", Weapon = "sickle", Hair = "#1b1024" }, Hp = 1, Atk = 1, Spd = 4.3, Range = 5.5, AtkCd = 1.3, Xp = 0, Aggro = 40, Proj = "arrow" }),
            M(new MobDef { Id = "heo", Elem = "tho", Name = "Heo rừng", Look = new Look { Body = "beast", C1 = "#6b4a34", C2 = "#3e2a1f", C3 = "#e8dcc0", Scale = 0.85, Tusk = true }, Hp = 1, Atk = 0.9, Spd = 2.5, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 0 }),
            M(new MobDef { Id = "ran", Elem = "moc", Name = "Thanh xà", Look = new Look { Body = "snake", C1 = "#4f9a4a", C2 = "#2c5a34", C3 = "#e6d04e" }, Hp = 0.8, Atk = 1, Spd = 2.8, Range = 1.2, AtkCd = 1.3, Xp = 0.95, Aggro = 3 }),
            M(new MobDef { Id = "sontac", Elem = "kim", Name = "Sơn tặc", Look = new Look { Body = "human", Species = "chuot", C1 = "#7c5a3a", C2 = "#40291d", C3 = "#a8322a", Hat = "band", Weapon = "blade", Rig = "sontac" }, Hp = 1.05, Atk = 1.05, Spd = 2.7, Range = 1.3, AtkCd = 1.5, Xp = 1.1, Aggro = 4 }),
            M(new MobDef { Id = "trai", Elem = "kim", Name = "Độc Nhãn Trại Chủ", Look = new Look { Body = "human", Species = "chuot", C1 = "#8a2b22", C2 = "#2c1915", C3 = "#d9a441", Hat = "band", Weapon = "axe", Scale = 1.45, Beard = true, Rig = "trai" }, Hp = 13, Atk = 1.55, Spd = 2.8, Range = 1.9, AtkCd = 1.6, Xp = 16, Boss = true, Aggro = 5, Special = "slam" }),
            // Hắc Phong Lĩnh
            M(new MobDef { Id = "soi", Elem = "moc", Name = "Sói xám", Look = new Look { Body = "beast", C1 = "#7f8488", C2 = "#4b5157", C3 = "#e2e0d8", Scale = 0.85 }, Hp = 0.9, Atk = 1.05, Spd = 3.6, Range = 1.2, AtkCd = 1.2, Xp = 1, Aggro = 5 }),
            M(new MobDef { Id = "thophi", Elem = "kim", Name = "Thổ phỉ", Look = new Look { Body = "human", Species = "chon", C1 = "#5d5140", C2 = "#2d2620", C3 = "#c07a2c", Hat = "straw", Weapon = "blade", Rig = "thophi" }, Hp = 1.15, Atk = 1.1, Spd = 2.8, Range = 1.3, AtkCd = 1.5, Xp = 1.15, Aggro = 4.5 }),
            M(new MobDef { Id = "cungthu", Elem = "kim", Name = "Phỉ cung thủ", Look = new Look { Body = "human", Species = "chon", C1 = "#6a6a3c", C2 = "#33331f", C3 = "#c9a24a", Hat = "hood", Weapon = "bow", Rig = "cungthu" }, Hp = 0.8, Atk = 0.95, Spd = 2.6, Range = 5.5, AtkCd = 1.9, Xp = 1.1, Aggro = 6, Proj = "arrow" }),
            M(new MobDef { Id = "langvuong", Elem = "moc", Name = "Huyết Nha Lang Vương", Look = new Look { Body = "beast", C1 = "#8c2f2a", C2 = "#3d1714", C3 = "#f0e2c6", Scale = 1.7 }, Hp = 15, Atk = 1.55, Spd = 3.6, Range = 1.9, AtkCd = 1.4, Xp = 18, Boss = true, Aggro = 6, Special = "summon" }),
            // Cổ Mộ Hoang
            M(new MobDef { Id = "cuongthi", Elem = "thuy", PdefK = 1.3, MdefK = 0.8, Name = "Cương thi", Look = new Look { Body = "human", Species = "khi", C1 = "#3b5a52", C2 = "#1f2f33", C3 = "#b59a4a", Hat = "official", Weapon = "claw", Skin = "#a9b79a" }, Hp = 1.3, Atk = 1.05, Spd = 2.2, Range = 1.3, AtkCd = 1.6, Xp = 1.15, Aggro = 4 }),
            M(new MobDef { Id = "uhon", Elem = "thuy", Dmg = "noi", PdefK = 1.4, MdefK = 0.7, Name = "U hồn", Look = new Look { Body = "ghost", C1 = "#a8c9c4", C2 = "#4b6f78", C3 = "#e8f4ef" }, Hp = 0.8, Atk = 1.05, Spd = 2.9, Range = 4.5, AtkCd = 1.9, Xp = 1.1, Aggro = 5.5, Proj = "ghostfire" }),
            M(new MobDef { Id = "nhen", Elem = "moc", Name = "Nhện mộ", Look = new Look { Body = "spider", C1 = "#4a3350", C2 = "#22172a", C3 = "#d0563f" }, Hp = 0.95, Atk = 1.05, Spd = 3.2, Range = 1.3, AtkCd = 1.2, Xp = 1.05, Aggro = 4.5 }),
            M(new MobDef { Id = "thivuong", Elem = "thuy", PdefK = 1.2, MdefK = 0.9, Name = "Thiên Niên Thi Vương", Look = new Look { Body = "human", Species = "khi", C1 = "#5b2b4a", C2 = "#22131f", C3 = "#d9a441", Hat = "official", Weapon = "claw", Skin = "#9fb08d", Scale = 1.6 }, Hp = 17, Atk = 1.6, Spd = 2.6, Range = 2, AtkCd = 1.6, Xp = 20, Boss = true, Aggro = 6, Special = "poison" }),
            // Hàn Băng Cốc
            M(new MobDef { Id = "gau", Elem = "tho", PdefK = 1.2, Name = "Gấu tuyết", Look = new Look { Body = "beast", C1 = "#dfe6ea", C2 = "#9fb2bd", C3 = "#f7f7f2", Scale = 1.2, Bear = true }, Hp = 1.4, Atk = 1.1, Spd = 2.5, Range = 1.5, AtkCd = 1.7, Xp = 1.2, Aggro = 4 }),
            M(new MobDef { Id = "ho", Elem = "kim", Name = "Bạch hổ", Look = new Look { Body = "beast", C1 = "#ecebe4", C2 = "#37393f", C3 = "#fbfaf4", Scale = 1.05, Stripes = true }, Hp = 1.05, Atk = 1.15, Spd = 3.6, Range = 1.4, AtkCd = 1.2, Xp = 1.15, Aggro = 5.5 }),
            M(new MobDef { Id = "bangkiem", Elem = "thuy", Dmg = "noi", Name = "Băng Cung kiếm khách", Look = new Look { Body = "human", Species = "cao", Fur = "#e9eef2", C1 = "#b9d4e2", C2 = "#3c5f7a", C3 = "#f1f6f7", Hat = "topknot", Weapon = "sword" }, Hp = 1, Atk = 1.1, Spd = 2.9, Range = 4.5, AtkCd = 1.8, Xp = 1.2, Aggro = 5.5, Proj = "ice" }),
            M(new MobDef { Id = "cungchu", Elem = "thuy", Dmg = "noi", Name = "Băng Cung Cung Chủ", Look = new Look { Body = "human", Species = "cao", Fur = "#f4f7fa", C1 = "#e6f1f5", C2 = "#4a7fa3", C3 = "#c8ecff", Hat = "long", Weapon = "sword", Hair = "#cfdfe8", Scale = 1.45 }, Hp = 18, Atk = 1.6, Spd = 3, Range = 4.8, AtkCd = 1.6, Xp = 22, Boss = true, Aggro = 6.5, Proj = "ice", Special = "frost" }),
            // Huyết Liên Đàn
            M(new MobDef { Id = "giaodo", Elem = "hoa", Name = "Huyết Liên giáo đồ", Look = new Look { Body = "human", Species = "doi", C1 = "#8f1f24", C2 = "#2a0f12", C3 = "#e0b04a", Hat = "hood", Weapon = "blade" }, Hp = 1.1, Atk = 1.1, Spd = 3, Range = 1.4, AtkCd = 1.4, Xp = 1.15, Aggro = 5 }),
            M(new MobDef { Id = "bocap", Elem = "hoa", PdefK = 1.2, Name = "Xích hạt", Look = new Look { Body = "scorpion", C1 = "#b8431f", C2 = "#4a1a12", C3 = "#f2a33a" }, Hp = 1.15, Atk = 1.1, Spd = 3.1, Range = 1.5, AtkCd = 1.4, Xp = 1.15, Aggro = 4.5 }),
            M(new MobDef { Id = "hophap", Elem = "hoa", Dmg = "noi", MdefK = 1.3, Name = "Huyết Liên hộ pháp", Look = new Look { Body = "human", Species = "soi", Fur = "#3a3238", C1 = "#2b2226", C2 = "#7a1a1f", C3 = "#d9a441", Hat = "mask", Weapon = "staff", Scale = 1.1 }, Hp = 1.3, Atk = 1.15, Spd = 2.8, Range = 4.8, AtkCd = 1.8, Xp = 1.3, Aggro = 5.5, Proj = "fire" }),
            M(new MobDef { Id = "giaochu", Elem = "hoa", Dmg = "noi", Name = "Huyết Liên Giáo Chủ", Look = new Look { Body = "human", Species = "cao", Fur = "#8f1f24", C1 = "#b3202a", C2 = "#1c0c0f", C3 = "#ffcf5c", Hat = "crown", Weapon = "sword", Hair = "#e9e2da", Scale = 1.6 }, Hp = 24, Atk = 1.75, Spd = 3.1, Range = 4.5, AtkCd = 1.5, Xp = 28, Boss = true, Aggro = 7, Proj = "fire", Special = "blood" }),
        }, WorldV2.MOBS), Jx2Npcs.MOBS));

        /// <summary>Nối bảng gốc với bảng của thế giới mở rộng (WorldV2.cs)</summary>
        static List<T> Join<T>(List<T> a, List<T> b) { a.AddRange(b); return a; }

        // Object.fromEntries(list.map(m => [m.id, m])): khóa trùng thì phần tử sau thắng
        static JsMap<MobDef> FromEntries(List<MobDef> l)
        {
            var r = new JsMap<MobDef>();
            foreach (var m in l) r[m.Id] = m;
            return r;
        }

        public static readonly List<MapDef> MAPS = Join(Join(new List<MapDef>
        {
            new MapDef { Id = "lacha", Name = "Lạc Hà Trấn", Desc = "Thị trấn bên sông, nơi nghỉ chân của khách giang hồ.", Min = 1, Max = 60, Size = 72, Seed = 11, Theme = "town", Skin = "tran_lat", Town = true, Camps = new List<CampDef> {  } },
            new MapDef { Id = "truclam", Name = "Thanh Trúc Lâm", Desc = "Rừng trúc phía nam trấn, sơn tặc lập trại ở sâu bên trong.", Min = 1, Max = 10, Size = 56, Seed = 23, Theme = "bamboo", Camps = new List<CampDef> { new CampDef { Mob = "heo", Lvl = 1 }, new CampDef { Mob = "heo", Lvl = 2 }, new CampDef { Mob = "ran", Lvl = 3 }, new CampDef { Mob = "ran", Lvl = 4 }, new CampDef { Mob = "heo", Lvl = 5 }, new CampDef { Mob = "sontac", Lvl = 6 }, new CampDef { Mob = "ran", Lvl = 7 }, new CampDef { Mob = "sontac", Lvl = 8 }, new CampDef { Mob = "sontac", Lvl = 9 } }, Boss = new MapBoss { Mob = "trai", Lvl = 11, Respawn = 150 } },
            new MapDef { Id = "hacphong", Name = "Hắc Phong Lĩnh", Desc = "Đèo gió đen, sói và thổ phỉ chia nhau từng con dốc.", Min = 10, Max = 21, Size = 60, Seed = 37, Theme = "ridge", Camps = new List<CampDef> { new CampDef { Mob = "soi", Lvl = 10 }, new CampDef { Mob = "soi", Lvl = 11 }, new CampDef { Mob = "thophi", Lvl = 12 }, new CampDef { Mob = "soi", Lvl = 13 }, new CampDef { Mob = "cungthu", Lvl = 14 }, new CampDef { Mob = "thophi", Lvl = 15 }, new CampDef { Mob = "soi", Lvl = 16 }, new CampDef { Mob = "cungthu", Lvl = 17 }, new CampDef { Mob = "thophi", Lvl = 18 }, new CampDef { Mob = "thophi", Lvl = 19 } }, Boss = new MapBoss { Mob = "langvuong", Lvl = 22, Respawn = 180 } },
            new MapDef { Id = "como", Name = "Cổ Mộ Hoang", Desc = "Nghĩa địa bỏ hoang, đêm nào cũng nghe tiếng đất động.", Min = 20, Max = 32, Size = 60, Seed = 58, Theme = "grave", Camps = new List<CampDef> { new CampDef { Mob = "nhen", Lvl = 20 }, new CampDef { Mob = "cuongthi", Lvl = 21 }, new CampDef { Mob = "nhen", Lvl = 23 }, new CampDef { Mob = "uhon", Lvl = 24 }, new CampDef { Mob = "cuongthi", Lvl = 25 }, new CampDef { Mob = "nhen", Lvl = 26 }, new CampDef { Mob = "uhon", Lvl = 27 }, new CampDef { Mob = "cuongthi", Lvl = 28 }, new CampDef { Mob = "uhon", Lvl = 29 }, new CampDef { Mob = "cuongthi", Lvl = 30 } }, Boss = new MapBoss { Mob = "thivuong", Lvl = 33, Respawn = 210 } },
            new MapDef { Id = "hanbang", Name = "Hàn Băng Cốc", Desc = "Thung lũng tuyết không tan, lãnh địa của Băng Cung.", Min = 31, Max = 44, Size = 62, Seed = 71, Theme = "snow", Camps = new List<CampDef> { new CampDef { Mob = "gau", Lvl = 31 }, new CampDef { Mob = "ho", Lvl = 32 }, new CampDef { Mob = "gau", Lvl = 34 }, new CampDef { Mob = "ho", Lvl = 35 }, new CampDef { Mob = "bangkiem", Lvl = 36 }, new CampDef { Mob = "gau", Lvl = 37 }, new CampDef { Mob = "bangkiem", Lvl = 39 }, new CampDef { Mob = "ho", Lvl = 40 }, new CampDef { Mob = "bangkiem", Lvl = 41 }, new CampDef { Mob = "bangkiem", Lvl = 42 } }, Boss = new MapBoss { Mob = "cungchu", Lvl = 45, Respawn = 240 } },
            new MapDef { Id = "huyetlien", Name = "Huyết Liên Đàn", Desc = "Tổng đàn ma giáo giữa rừng lá đỏ. Đã vào thì khó ra.", Min = 43, Max = 60, Size = 64, Seed = 97, Theme = "blood", Camps = new List<CampDef> { new CampDef { Mob = "bocap", Lvl = 43 }, new CampDef { Mob = "giaodo", Lvl = 44 }, new CampDef { Mob = "bocap", Lvl = 46 }, new CampDef { Mob = "giaodo", Lvl = 48 }, new CampDef { Mob = "hophap", Lvl = 49 }, new CampDef { Mob = "bocap", Lvl = 51 }, new CampDef { Mob = "giaodo", Lvl = 53 }, new CampDef { Mob = "hophap", Lvl = 55 }, new CampDef { Mob = "giaodo", Lvl = 57 }, new CampDef { Mob = "hophap", Lvl = 58 } }, Boss = new MapBoss { Mob = "giaochu", Lvl = 61, Respawn = 300 } },
        }, WorldV2.MAPS), Jx2Maps.MAPS);
        /// <summary>
        /// Cạnh map ngoài nhân hệ số này: diện tích gấp 6 (chủ dự án yêu cầu 18/12/2026), rồi cạnh gấp đôi nữa (19/12/2026), tức cạnh
        /// gấp khoảng 4,9 lần bản gốc. Trấn giữ nguyên vì bố cục vẽ tay theo ô.
        /// </summary>
        public static readonly double MAP_SIDE_K = Math.Sqrt(6) * 2;
        /// <summary>Số bãi quái mỗi map ngoài nhân hệ số này: lượng quái gấp 3 (18/12/2026).</summary>
        public const int CAMP_MULT = 3;
        /// <summary>Số quái mỗi bãi (chủ dự án 25/12/2026: gấp 1,5 làm tròn xuống để luyện công nhanh, trước là 6; 19/12/2026 từ 5 lên 6)</summary>
        public const int CAMP_SIZE = 9;
        /// <summary>Bán kính một bãi quái, ô (19/12/2026: quái đứng tản ra, bãi rộng gấp đôi, trước là 3,4)</summary>
        public const double CAMP_R = 6.8;
        /// <summary>Quái đuổi xa chỗ sinh tới chừng này ô thì bỏ về (19/12/2026: gấp đôi, trước là 12 và 15 cho boss)</summary>
        public const double LEASH = 24, LEASH_BOSS = 30;
        /// <summary>
        /// Quái bãi (có Camp) đuổi xa gấp đôi LEASH và phát hiện người chơi xa gấp AGGRO_K lần MobDef.Aggro (chủ dự án 25/12/2026: luyện công
        /// nhanh hơn; bản gấp 3 làm Côn Lôn, Thúy Yên bị vây chết hàng trăm lần trong sim 64 giờ). Boss map, quái phó bản, nhiệm vụ, canh giữ
        /// giữ tầm cũ.
        /// </summary>
        public const double CAMP_LEASH = LEASH * 2, AGGRO_K = 2;
        /// <summary>Quái bãi chết thì sau ngẫu nhiên trong khoảng này (giây) sinh lại (chủ dự án 25/12/2026: nhanh gấp 1,5, trước là 11 tới 18)</summary>
        public const double RESPAWN_MIN = 11 / 1.5, RESPAWN_MAX = 18 / 1.5;

        public static readonly JsMap<MapDef> MAP = MapIndex();
        static JsMap<MapDef> MapIndex()
        {
            var r = new JsMap<MapDef>();
            foreach (var m in MAPS) { if (m.Town != true && !Jx2Maps.Has(m.Id)) Enlarge(m); r[m.Id] = m; }
            return r;
        }

        /// <summary>Phóng map ngoài: cạnh × MAP_SIDE_K; mỗi bãi lặp CAMP_MULT lần liền nhau để cấp quái vẫn tăng dần từ cửa vào.</summary>
        static void Enlarge(MapDef m)
        {
            m.Size = Math.Round(m.Size * MAP_SIDE_K);
            var camps = new List<CampDef>(m.Camps.Count * CAMP_MULT);
            foreach (var c in m.Camps) for (int k = 0; k < CAMP_MULT; k++) camps.Add(new CampDef { Mob = c.Mob, Lvl = c.Lvl });
            m.Camps = camps;
        }

        public const double LEVEL_MAX = 125;
        static double XpBase(double l) => Js.Round(45 + 34 * l + 7 * JsMath.Pow(l, 2.45));
        /// <summary>
        /// Nhịp lên cấp (docs/thiet-ke/nhip-do.md, chốt 15/12/2026 với 8 giờ auto mỗi ngày): cấp 60 khoảng 56 giờ, cấp 100 khoảng
        /// 170 giờ (hết nhiệm vụ), cấp 125 lần đầu khoảng 480 giờ. Tới cấp 60 nhân đường cong gốc theo XP_MUL (nội suy theo cấp, đo bằng sim);
        /// sau 60 mỗi cấp tốn thêm XP_SLOPE[0] tới cấp XP_KNEE rồi XP_SLOPE[1], và tăng theo kinh nghiệm quái cùng cấp.
        /// Phần sau cấp 60 là ước tính, chỉnh khi có map chương 2. Sau trùng sinh nhân RebirthXpK. Từ 28/12/2026 cấp 70 tới 99 thay bằng số
        /// server JX2 (XpJx2), các hệ số ở đây chỉ còn quyết định cấp dưới 70 và dáng của cấp trên 99.
        /// </summary>
        public static readonly double[][] XP_MUL = { new double[] { 1, 9 }, new double[] { 5, 10.5 }, new double[] { 15, 24.5 }, new double[] { 25, 19 }, new double[] { 35, 19 }, new double[] { 45, 13.5 }, new double[] { 55, 9.5 }, new double[] { 60, 8.4 } };
        public static readonly double[] XP_SLOPE = { 0.024, 0.072 };
        public const double XP_KNEE = 100;
        /// <summary>
        /// Kinh nghiệm lên cấp sau trùng sinh: mỗi lần trùng sinh thêm REBIRTH_XP_STEP lần số chưa trùng sinh (chủ dự án chốt 01/01/2027: lần 1 gấp
        /// 1,2, lần 2 gấp 1,4, lần 3 gấp 1,6, không trần; trước đó mọi lần đều nhân 0,6)
        /// </summary>
        public const double REBIRTH_XP_STEP = 0.2;
        public static double RebirthXpK(double rebirth) => 1 + REBIRTH_XP_STEP * Math.Max(0, rebirth);
        static double XpMul(double l)
        {
            for (int i = 1; i < XP_MUL.Length; i++)
            {
                double a = XP_MUL[i - 1][0], ma = XP_MUL[i - 1][1], b = XP_MUL[i][0], mb = XP_MUL[i][1];
                if (l <= b) return ma + ((mb - ma) * (l - a)) / (b - a);
            }
            return XP_MUL[XP_MUL.Length - 1][1];
        }
        static double XpLow(double l) => XpBase(l) * XpMul(l);
        /// <summary>Đường cong của game trước bản server: còn dùng cho cấp dưới 70 và làm dáng cho cấp trên 99 (XpJx2.Apply)</summary>
        static double XpOld(double l) =>
            l <= 60 ? XpLow(l) : XpLow(60) * (MobXp(l) / MobXp(60)) * JsMath.Exp(XP_SLOPE[0] * (Math.Min(l, XP_KNEE) - 60) + XP_SLOPE[1] * Math.Max(0, l - XP_KNEE));
        /// <summary>
        /// Kinh nghiệm để qua cấp l. Cấp 70 tới 99 theo uplevel.txt của server JX2 (XpJx2, chủ dự án 28/12/2026), dưới 70 giữ đường cong cũ,
        /// trên 99 giữ dáng cũ neo ở số server của cấp 99 (docs/thiet-ke/kinh-nghiem-cap-jx2.md). Sau trùng sinh nhân RebirthXpK
        /// </summary>
        public static double XpNeed(double l, double rebirth = 0) => Js.Round(XpJx2.Apply(l, x => XpOld(x)) * RebirthXpK(rebirth));
        /// <summary>
        /// Độ cứng của quái (tăng 15/12/2026 vì quái cũ chết sau 2 giây, người chơi gần như không phải uống thuốc).
        /// Máu và công nhân thêm, giữ như cũ tới cấp `from`, tăng dần tới đủ ở cấp `full`, để Tân Thủ không bị đuối.
        /// Boss chỉ nhận phần `boss` của mức tăng. Thời gian hạ một con dài ra khoảng 1,7 đến 2,2 lần tùy phái, nên kinh nghiệm,
        /// tiền và tỉ lệ rơi mỗi con nhân `loot` (killMob) để thu mỗi giờ gần như cũ; độ mòn mỗi đòn chia theo (REPAIR trong economy.ts).
        /// </summary>
        public static readonly MobHardDef MOB_HARD = new MobHardDef { Hp = 3.2, Atk = 1.6, Loot = 1.65, Boss = 0.5, From = 8, Full = 25 };
        static double HardRamp(double l) => Math.Max(0, Math.Min(1, (l - MOB_HARD.From) / (MOB_HARD.Full - MOB_HARD.From)));
        static double HardK(double top, double l, bool boss = false) => 1 + (top - 1) * HardRamp(l) * (boss ? MOB_HARD.Boss : 1);
        public static double MobLootK(double l) => HardK(MOB_HARD.Loot, l);
        /// <summary>Kinh nghiệm quái cùng cấp theo đường cong cũ của game; còn làm dáng đường cong lên cấp (XpOld) nên không đổi</summary>
        public static double MobXp(double l) => (7 + 3.2 * l + 0.05 * l * l) * MobLootK(l);
        /// <summary>
        /// Kinh nghiệm một con quái thường cùng cấp l cho các khoản quy theo quái (truy nã, Tàng Kiếm): dưới 70 như MobXp, từ 70 theo đường
        /// thẳng của mẫu quái server (XpJx2.MobAt; docs/thiet-ke/kinh-nghiem-cap-jx2.md mục 7)
        /// </summary>
        public static double MobXpAt(double l) => l < XpJx2.FROM ? MobXp(l) : XpJx2.MobAt(l);
        /// <summary>
        /// Kinh nghiệm gốc khi hạ quái mẫu d cấp l, đã nhân d.Xp (chưa nhân tinh anh, chênh cấp, XpP, XclK): dưới 70 như cũ MobXp(l) × d.Xp;
        /// từ 70 theo server (XpJx2.MobOf: đúng "Trị kinh nghiệm 1" của mẫu npcs.txt khi khớp cấp, không thì đường thẳng) × d.Xp
        /// </summary>
        public static double MobXpKill(MobDef d, double l) => (l < XpJx2.FROM ? MobXp(l) : XpJx2.MobOf(d.Id, d.Boss == true, l)) * d.Xp;
        public static double MobHp(double l, bool boss = false) => (34 + 17 * l + 1.15 * l * l) * HardK(MOB_HARD.Hp, l, boss);
        public static double MobAtk(double l, bool boss = false) => (7 + 3.3 * l + 0.045 * l * l) * HardK(MOB_HARD.Atk, l, boss);
        /// <summary>mobDef của bản web (phòng thủ quái theo cấp); trùng tên với kiểu MobDef nhưng C# phân biệt theo ngữ cảnh</summary>
        public static double MobDef(double l) => 3 + 4 * l;

        public static readonly List<NpcDef> NPCS = Place(Join(Join(new List<NpcDef>
        {
            new NpcDef { Id = "truongtran", Name = "Trưởng trấn Lâm Bá", Role = "quest", X = 36, Y = 26, Look = new Look { Body = "human", Species = "gau", C1 = "#4b6a72", C2 = "#27343a", C3 = "#d9a441", Hat = "official", Hair = "#d8d2c6", Beard = true, Rig = "truongtran" }, Hint = "Nhiệm vụ chính" },
            new NpcDef { Id = "thoren", Name = "Thợ rèn Thiết Ngưu", Role = "smith", X = 24, Y = 30, Look = new Look { Body = "human", Species = "trau", C1 = "#8a5430", C2 = "#33201a", C3 = "#b9b2a4", Hat = "band", Weapon = "hammer", Scale = 1.1, Rig = "thoren" }, Hint = "Cường hóa, phân giải" },
            new NpcDef { Id = "duocsu", Name = "Dược sư Tố Vân", Role = "doctor", X = 29, Y = 30, Look = new Look { Body = "human", Species = "tho", C1 = "#9fc2a0", C2 = "#3f6a55", C3 = "#f0ead8", Hat = "long", Rig = "duocsu" }, Hint = "Mua thuốc" },
            new NpcDef { Id = "thuongnhan", Name = "Thương nhân Chu Phúc", Role = "merchant", X = 28, Y = 32.5, Look = new Look { Body = "human", Species = "meo", Fur = "#e0a060", C1 = "#a8452f", C2 = "#4b1f1a", C3 = "#e8c46a", Hat = "straw", Beard = true, Scale = 1.05, Rig = "thuongnhan" }, Hint = "Bán đồ" },
            new NpcDef { Id = "sugia", Name = "Sứ giả Tịch Phong", Role = "sect", X = 42, Y = 29.5, Look = new Look { Body = "human", Species = "soi", C1 = "#3a3f4a", C2 = "#a8323a", C3 = "#e8c46a", Hat = "official", Hair = "#2a2420", Rig = "sugia" }, Hint = "Bái sư nhập môn" },
            new NpcDef { Id = "huyenco", Name = "Đạo nhân Huyền Cơ", Role = "rebirth", X = 20, Y = 19.5, Look = new Look { Body = "human", Species = "de", C1 = "#2b3142", C2 = "#5a4fcf", C3 = "#9ff0ff", Hat = "topknot", Hair = "#e8e8f0", Beard = true, Rig = "huyenco" }, Hint = "Trùng sinh" },
            new NpcDef { Id = "bangtruyna", Name = "Bổ đầu Hàn Thiết", Role = "bounty", X = 43, Y = 24.5, Look = new Look { Body = "human", Species = "cho", C1 = "#2e3640", C2 = "#7c2a22", C3 = "#c9a24a", Hat = "official", Weapon = "blade", Rig = "bangtruyna" }, Hint = "Truy nã quái, lặp lại" },
            // Lôi Đài Chủ (docs/thiet-ke/giao-dien/loi-dai.md mục 1, 2): góc đông bắc Quảng trường Ảnh Ảo, áo nửa đỏ son nửa lam sẫm.
            // Chưa có model riêng, dùng thân NPC chung nhuộm màu
            new NpcDef { Id = Arena.NPC, Name = ArenaText.NPC_TITLE + " " + ArenaText.NPC_NAME, Role = Arena.ROLE, X = 28, Y = 41, Look = new Look { Body = "human", C1 = "#b8362a", C2 = "#27407c", C3 = "#e8c56a", Hat = "official", Hair = "#2a2420", Beard = true }, Hint = ArenaText.MENU },
        }, WorldV2.NPCS), Join(Join(Join(Join(Join(Join(Join(Join(Join(Join(Join(Join(Jx2NpcsOnce(), VanSuc.NPCS), YenVan.NPCS), DanhVong.NPCS), MatTichNguon.NPCS), BaPhe.NPCS), BaPheHd.NPCS), SuGia.NPCS), MatThat.NPCS), SatThu.NPCS), QuestsJx2.NPCS), CuoiTuan.NPCS), ThaiDich.NPCS)));  // ThaiDich.NPCS: Trưởng lão Võ Lâm ở Biện Kinh (Tiên Thiên Thái Dịch Hỗn Nguyên Công, docs/thiet-ke/tiem-nang.md mục 6);  // CuoiTuan.NPCS: ba Đại sứ hoạt động cuối tuần (nhiem-vu-phong-do-cuoi-tuan.md phần B);  // QuestsJx2.NPCS: NPC thành các chuỗi nhiệm vụ JX2 cần mà bảng tìm đường không có (nhiem-vu-jx2.md mục 6); SuGia.NPCS: bảy Võ Lâm Sứ Giả (docs/thiet-ke/su-gia-thuong-hoi.md);  // BaPheHd.NPCS: Người Truyền Đạo, người giao Trí Đoạt Kinh Thư, người phát thưởng cống hiến ở ba bản đồ thế lực; BaPhe.NPCS: sáu NPC Thế Lực Ba Phe ở Đại Lý phủ; VanSuc.NPCS: hai NPC Văn Sức của Võ Lâm Minh (đứng ở Đại Lý phủ); YenVan.NPCS: Lạc Phi ở Thành Đô; DanhVong.NPCS: bốn NPC danh vọng ba phe ở Đại Lý phủ; MatTichNguon.NPCS: Nhà Sưu Tầm Mật Tịch ở Phụng Tường phủ

        /// <summary>
        /// NPC gốc JX2 của mọi map (Jx2Maps.NPCS, sinh từ Jx2Npcs.TOWN và NPC_BY_NAME; jx2link.py đã đặt mỗi NPC một ô). Phòng dữ liệu sinh lại
        /// có hai NPC chung một ô trên cùng map thì giữ NPC đầu, để chạm và đi tới luôn trúng một người.
        /// </summary>
        static List<NpcDef> Jx2NpcsOnce()
        {
            var r = new List<NpcDef>(); var used = new HashSet<(string, double, double)>();
            foreach (var n in Jx2Maps.NPCS) if (used.Add((n.Map, Math.Floor(n.X), Math.Floor(n.Y)))) r.Add(n);
            return r;
        }

        /// <summary>NPC có Spot thì đứng ở chỗ có tên của thành (TownDef.Spots); thiếu chỗ thì đứng cạnh điểm tới</summary>
        static List<NpcDef> Place(List<NpcDef> l)
        {
            int miss = 0; var lost = new Dictionary<string, int>();
            foreach (var n in l)
            {
                if (n.Spot == null) continue;
                var t = Towns.Of(n.Map); var p = t?.Spot(n.Spot);
                if (p == null && t?.Entry != null) { p = new Pt(t.Entry.X + 2 + miss % 5 * 2, t.Entry.Y - 3 - miss / 5 * 2); miss++; }
                // Thành chưa có TownDef (dữ liệu thành nạp sau): xếp tạm thành lưới quanh giữa map, để vẫn gặp được
                if (p == null && t == null && n.Map != null)
                {
                    lost.TryGetValue(n.Map, out int k); lost[n.Map] = k + 1; double h = Math.Floor((MAP[n.Map]?.Size ?? 72) / 2);
                    p = new Pt(h - 9 + k % 7 * 3 + 0.5, h - 8 + k / 7 * 3 + 0.5);
                }
                if (p != null) { n.X = p.X; n.Y = p.Y; }
            }
            return l;
        }

        static readonly List<NpcDef> NO_NPC = new List<NpcDef>();
        static readonly Dictionary<string, NpcDef> NPC_BY_ID = NpcIndex();
        static readonly Dictionary<string, List<NpcDef>> NPC_BY_MAP = NpcMapIndex();
        static Dictionary<string, NpcDef> NpcIndex()
        {
            // Trùng id thì NPC khai trước thắng (NPC của Lạc Hà Trấn giữ nguyên)
            var r = new Dictionary<string, NpcDef>();
            foreach (var n in NPCS) if (n?.Id != null && !r.ContainsKey(n.Id)) r[n.Id] = n;
            return r;
        }
        static Dictionary<string, List<NpcDef>> NpcMapIndex()
        {
            var r = new Dictionary<string, List<NpcDef>>();
            foreach (var n in NPCS) { if (n?.Map == null) continue; if (!r.TryGetValue(n.Map, out var l)) r[n.Map] = l = new List<NpcDef>(); l.Add(n); }
            return r;
        }

        /// <summary>NPC của một thành thị. Danh sách lập sẵn lúc nạp, dùng chung: chỉ đọc, không sửa.</summary>
        public static List<NpcDef> NpcsOf(string mapId) => mapId != null && NPC_BY_MAP.TryGetValue(mapId, out var l) ? l : NO_NPC;
        /// <summary>NPC theo id; không có thì trả null</summary>
        public static NpcDef Npc(string id) => id != null && NPC_BY_ID.TryGetValue(id, out var n) ? n : null;
        /// <summary>NPC đầu tiên giữ vai `role` (NpcDef.Role) trong một thành; không có thì trả null</summary>
        public static NpcDef NpcOfRole(string mapId, string role) { foreach (var n in NpcsOf(mapId)) if (n.Role == role) return n; return null; }
        /// <summary>Map là thành thị</summary>
        public static bool IsTown(string mapId) => mapId != null && MAP[mapId]?.Town == true;
        /// <summary>
        /// Thế giới chỉ còn map JX2 (chủ dự án 21/12/2026: "dựng theo hoàn toàn bộ map của source offline"). Map, NPC, nhiệm vụ của thế giới
        /// cũ (chương 1, thế giới mở rộng) vẫn nằm trong dữ liệu để test và save cũ đọc được, nhưng không vào được: Thần hành, bảng Bản đồ,
        /// auto, việc sư môn chỉ thấy map Open; save đứng ở map cũ được đưa về thành JX2 hợp cấp (Game, lúc nạp).
        /// Test cơ chế dựng trên thế giới cũ (bái sư ở Lạc Hà Trấn, nhiệm vụ, việc sư môn…) đặt false trước khi tạo nhân vật (Tests/WorldMode).
        /// </summary>
        public static bool JX2_ONLY = true;
        /// <summary>
        /// Tắt chính tuyến chương 1 của thế giới cũ (Game.NextMain) và danh vọng đòi khi học chiêu. Nhiệm vụ khác nhận được hay không theo
        /// QuestOpen: thế giới JX2 chỉ còn việc có người giao, NPC và map ở thế giới JX2 (chuỗi Tân thủ của QuestsJx2).
        /// </summary>
        public static bool QuestsOff => JX2_ONLY;
        /// <summary>
        /// Nhiệm vụ làm được ở thế giới đang chạy: người giao, NPC của bước gặp người và map của các bước đều vào được (Open). Nhờ vậy thế giới
        /// JX2 tắt mọi nhiệm vụ của thế giới cũ mà vẫn chạy QuestsJx2, còn chế độ thế giới cũ (test) thì ngược lại. Chỉ chặn map, NPC có thật
        /// mà đang đóng; dữ liệu sai (NPC, map không có) vẫn để auto tự phát hiện và bỏ qua như trước
        /// </summary>
        public static bool QuestOpen(QuestDef q)
        {
            if (q == null || Shut(Npc(q.Giver)?.Map)) return false;
            foreach (var s in q.Steps) if (Shut(s.Map) || ((s.Kind == "talk" || s.Kind == "choose") && Shut(Npc(s.Npc)?.Map))) return false;
            return true;
        }
        static bool Shut(string mapId) => !string.IsNullOrEmpty(mapId) && MAP.Has(mapId) && !Open(mapId);
        /// <summary>Thành mặc định: nhân vật mới xuất phát, nơi về khi dữ liệu thiếu Hub</summary>
        public static string HOME => JX2_ONLY ? Jx2Maps.START : "lacha";
        /// <summary>
        /// Map vào được từ giao diện và auto (Thần hành, bảng Bản đồ, bãi luyện công, việc sư môn). Chế độ thế giới cũ (test) thì ngược lại:
        /// chỉ map cũ, để hai thế giới không lẫn vào nhau
        /// </summary>
        public static bool Open(string mapId) => mapId != null && (JX2_ONLY ? Jx2Maps.Has(mapId) : MAP.Has(mapId) && !Jx2Maps.Has(mapId));
        /// <summary>Thành đưa nhân vật về khi save đứng ở map đã đóng: thành JX2 có bãi hợp cấp (Jx2Maps.TownFor)</summary>
        public static string TownFor(double lvl) => JX2_ONLY ? Jx2Maps.TownFor(lvl) : HOME;
        /// <summary>Thành gần nhất của một map (về thành, hồi sinh): thành thì là chính nó; map ngoài theo MapDef.Hub, bỏ trống hoặc sai thì HOME</summary>
        public static string HubOf(string mapId)
        {
            var m = mapId != null ? MAP[mapId] : null; if (m == null) return HOME; if (m.Town == true) return m.Id;
            return IsTown(m.Hub) ? m.Hub : HOME;
        }
        /// <summary>Thành có NPC giữ vai `role` gần map này nhất: thành của map, không có thì Lạc Hà Trấn, không nữa thì thành đầu tiên có vai đó; null khi không thành nào có</summary>
        public static string TownWith(string mapId, string role)
        {
            string hub = HubOf(mapId); if (NpcOfRole(hub, role) != null) return hub; if (NpcOfRole(HOME, role) != null) return HOME;
            foreach (var m in MAPS) if (m.Town == true && NpcOfRole(m.Id, role) != null) return m.Id;
            return null;
        }
        /// <summary>Map ngoài nhận một thành làm Hub, theo thứ tự khai trong MAPS</summary>
        public static List<MapDef> WildOf(string hub) { var r = new List<MapDef>(); foreach (var m in MAPS) if (m.Town != true && HubOf(m.Id) == hub) r.Add(m); return r; }
        /// <summary>Cấp bãi thấp nhất của map ngoài; map không có bãi thì trả vô cực</summary>
        public static double CampMin(MapDef m) { double r = double.PositiveInfinity; if (m?.Camps != null) foreach (var c in m.Camps) if (c.Lvl < r) r = c.Lvl; return r; }
    }
}
