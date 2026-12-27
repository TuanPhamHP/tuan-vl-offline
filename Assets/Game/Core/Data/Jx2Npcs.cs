// TỆP SINH, đừng sửa tay. Sinh bằng: python3 -I Tools/Jx2Gen/gen_npcs.py (nguồn và quy ước ghi ở đầu script đó).
// Quái và NPC gốc của client JX2 offline; số liệu chiến đấu là hệ số nhân đường cong quái sẵn có của game (World.MobHp, MobAtk, MobXp).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>Một loại NPC thành của JX2: tên Việt (null là chưa dịch, đừng hiện tên Hán), Look.Model, vai chức năng đoán theo tên (null là đứng cảnh)</summary>
    public sealed class Jx2NpcKind { public string Name; public string Model; public double Scale; public string Role; public bool Female; }

    /// <summary>Một NPC đặt sẵn trong bảng tìm đường của client: tên tiếng Trung (khóa NPC_BY_NAME), tọa độ ô 32 mps của map gốc</summary>
    public sealed class Jx2NpcSpot { public string Name; public int X, Y; }

    /// <summary>
    /// Một loại quái trong NpcSort của map gốc: tên gốc tiếng Trung, Id MobDef (mẫu server của map này), cấp thấp, cấp cao trong ini client
    /// (số của trình sửa map, không dùng làm cấp), số lượng tối đa, cấp của mẫu npcs.txt server (0 là không rõ; jx2link.py lấy làm cấp bãi)
    /// </summary>
    public sealed class Jx2Sort { public string Src, Mob; public int Lo, Hi, Number, Lvl; }

    public static class Jx2Npcs
    {
        /// <summary>Tiền tố Look.Model của model JX2: "jx2:&lt;khóa model&gt;:&lt;tỉ lệ %&gt;" (tỉ lệ của nhân vật chính là 60)</summary>
        public const string MODEL = "jx2:";

        /// <summary>Look.Model của PET_LINHDIEU (七彩貂): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string PET_LINHDIEU = "jx2:passby_235_mon_mod220_220f_235:80";

        /// <summary>Look.Model của TK_SUGIA (王安石): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_SUGIA = "jx2:passby_010_010_010f:60";

        /// <summary>Look.Model của TK_CHO (看门狗50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_CHO = "jx2:enemy_004_004_004a:70";

        /// <summary>Look.Model của TK_GIADINH (护院家丁50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_GIADINH = "jx2:enemy_017_017_017e:60";

        /// <summary>Look.Model của TK_TONGQUAN (藏剑山庄外院总管50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_TONGQUAN = "jx2:enemy_066_066_066b:75";

        /// <summary>Look.Model của TK_GIAODAU (山庄教头50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_GIAODAU = "jx2:enemy_042_042_042c:60";

        /// <summary>Look.Model của TK_NOIQUAN (山庄内院总管50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_NOIQUAN = "jx2:enemy_141_141_141a:70";

        /// <summary>Look.Model của TK_LAOBOC (老女仆50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_LAOBOC = "jx2:enemy_091_091_091a:60";

        /// <summary>Look.Model của TK_TIEUTHU (大小姐50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_TIEUTHU = "jx2:enemy_076_076_076e:70";

        /// <summary>Look.Model của TK_DETU (高级山庄弟子50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_DETU = "jx2:enemy_039_039_039b:60";

        /// <summary>Look.Model của TK_TRANGCHU (大庄主50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_TRANGCHU = "jx2:enemy_087_087_087b:70";

        /// <summary>Look.Model của TK_TRUONGLAO (藏剑阁总管50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_TRUONGLAO = "jx2:enemy_140_140_140b:75";

        /// <summary>Look.Model của TK_KIM (金剑50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_KIM = "jx2:enemy_040_040_040b:60";

        /// <summary>Look.Model của TK_MOC (木剑50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_MOC = "jx2:enemy_040_040_040b:60";

        /// <summary>Look.Model của TK_THUY (水剑50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_THUY = "jx2:enemy_040_040_040b:60";

        /// <summary>Look.Model của TK_HOA (火剑50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_HOA = "jx2:enemy_040_040_040b:60";

        /// <summary>Look.Model của TK_THO (土剑50): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_THO = "jx2:enemy_040_040_040b:60";

        /// <summary>Look.Model của TK_RUONG (战场宝箱): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TK_RUONG = "jx2:enemy_113_113_113a:70";

        /// <summary>Look.Model của BSM_THANHTHU (青书): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_THANHTHU = "jx2:enemy_194_194_194a:60";

        /// <summary>Look.Model của BSM_HUYENCHAN (玄真): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_HUYENCHAN = "jx2:enemy_193_191_191a:60";

        /// <summary>Look.Model của BSM_DUONGDIENDUC (杨延德): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_DUONGDIENDUC = "jx2:enemy_205_205a_205aa:60";

        /// <summary>Look.Model của BSM_TUEMINH (慧明): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_TUEMINH = "jx2:enemy_204_204_204a:60";

        /// <summary>Look.Model của BSM_DUONGHY (唐喜): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_DUONGHY = "jx2:enemy_197_197_197a:60";

        /// <summary>Look.Model của BSM_HOANGCHINHNHAT (黄正一): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_HOANGCHINHNHAT = "jx2:enemy_200_200_200a:60";

        /// <summary>Look.Model của BSM_COMAC (古墨): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_COMAC = "jx2:enemy_209_209_209a:60";

        /// <summary>Look.Model của BSM_TUI (高手的包裹): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_TUI = "jx2:enemy_114_114_114a:60";

        /// <summary>Look.Model của HPT_NPC (昆仑副掌门新): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string HPT_NPC = "jx2:passby_088_088_088a:60";

        /// <summary>Look.Model của BSM_DACSU (职能武林盟主1): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BSM_DACSU = "jx2:passby_063_063_063a:60";

        /// <summary>Look.Model của SP_DUONGMON (唐门副门主): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string SP_DUONGMON = "jx2:passby_025_025a_025b:60";

        /// <summary>Look.Model của SP_VODANG (武当护法): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string SP_VODANG = "jx2:passby_031_031c_031c:60";

        /// <summary>Look.Model của SP_NGUDOC (五毒护法): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string SP_NGUDOC = "jx2:passby_026_026c_026c:60";

        /// <summary>Look.Model của DV_THIENKHAI (天王副帮主): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string DV_THIENKHAI = "jx2:passby_023_023a_023b:60";

        /// <summary>Look.Model của DV_TRUTIEUBACH (小白公猪): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string DV_TRUTIEUBACH = "jx2:enemy_222_222_222a:80";

        /// <summary>Look.Model của LH_LANHOA (师门秘室杨门弓骑守卫9): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string LH_LANHOA = "jx2:enemy_206_206_206_206:60";

        /// <summary>Look.Model của BP_DHH (张择端): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_DHH = "jx2:passby_010_010_010a:60";

        /// <summary>Look.Model của BP_LDD (大理二皇子): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_LDD = "jx2:enemy_170_170_170a:60";

        /// <summary>Look.Model của BP_LNT (西洋贵妇): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_LNT = "jx2:passby_107_107_107a:60";

        /// <summary>Look.Model của BP_QDPHO_DL (蚩火大长老): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_QDPHO_DL = "jx2:enemy_173_173b_173b:60";

        /// <summary>Look.Model của BP_QDPHO_TP (恶僧): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_QDPHO_TP = "jx2:enemy_028_028_028b:60";

        /// <summary>Look.Model của BP_QDPHO_TH (野利霸岩): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_QDPHO_TH = "jx2:enemy_041_041_041b:75";

        /// <summary>Look.Model của BP_TD_DL (中年男): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_TD_DL = "jx2:passby_010_010_010g:60";

        /// <summary>Look.Model của BP_KT_DL (大理三皇子): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_KT_DL = "jx2:enemy_170_170_170b:60";

        /// <summary>Look.Model của BP_KT_TP (藏剑阁总管30): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_KT_TP = "jx2:enemy_140_140_140b:75";

        /// <summary>Look.Model của BP_GX_TH (金骑兵): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string BP_GX_TH = "jx2:enemy_064_064b_064b:60";

        /// <summary>Look.Model của KM_CONGTONTHU (程颐): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string KM_CONGTONTHU = "jx2:passby_010_010_010c:60";

        /// <summary>Look.Model của TMT_DUONGNGHIEP (杨业): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TMT_DUONGNGHIEP = "jx2:passby_150_150_150b:80";

        /// <summary>Look.Model của TMT_HOVE (天王副帮主): thú nuôi, NPC, quái riêng của phó bản</summary>
        public const string TMT_HOVE = "jx2:passby_023_023a_023b:60";

        /// <summary>MobDef của mọi quái có trong NpcSort của các map gốc (World.MOBS nối thêm). Id "jxm_&lt;dòng mẫu server&gt;"</summary>
        public static readonly List<MobDef> MOBS = new List<MobDef>
        {
            new MobDef { Id = "jxm_187", Name = "Thiên Binh", Look = new Look { Body = "human", Model = "jx2:enemy_060_060_060a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 天兵 → 天兵1
            new MobDef { Id = "jxm_39", Name = "Cá sấu", Look = new Look { Body = "beast", Model = "jx2:enemy_013_013_013b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 海鳄 → 食人鳄2
            new MobDef { Id = "jxm_16", Name = "Ong độc", Look = new Look { Body = "human", Model = "jx2:enemy_002_002_002b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 毒蜂 → 毒蜂
            new MobDef { Id = "jxm_27", Name = "Kim Giáp", Look = new Look { Body = "beast", Model = "jx2:enemy_007_007_007b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 金甲虫 → 金甲
            new MobDef { Id = "jxm_173", Name = "Ngư Quái", Look = new Look { Body = "human", Model = "jx2:enemy_055_055_055a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 东海水族 → 鱼怪1
            new MobDef { Id = "jxm_174", Name = "Ngư Quái", Look = new Look { Body = "human", Model = "jx2:enemy_055_055_055b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 东海水族士兵 → 鱼怪2
            new MobDef { Id = "jxm_103", Name = "Oa Khấu", Look = new Look { Body = "human", Model = "jx2:enemy_033_033b_033d:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 倭国浪人 → 倭寇4
            new MobDef { Id = "jxm_102", Name = "Oa Khấu", Look = new Look { Body = "human", Model = "jx2:enemy_033_033b_033c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 倭国海盗 → 倭寇3
            new MobDef { Id = "jxm_48", Name = "Côn đồ", Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.38, Xp = 1, Aggro = 0, Elem = "vo" }, // 无赖 → 无赖
            new MobDef { Id = "jxm_330", Name = "Thỏ đen", Look = new Look { Body = "beast", Model = "jx2:enemy_073_073_073c:110", Scale = 0.9 }, Hp = 12, Atk = 1.5, Spd = 2.6, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 0, Elem = "tho", Boss = true }, // 月亮兔 → 小黑兔
            new MobDef { Id = "jxm_329", Name = "Thỏ xám", Look = new Look { Body = "beast", Model = "jx2:enemy_073_073_073b:100", Scale = 0.62 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "vo" }, // 灰兔 → 小灰兔
            new MobDef { Id = "jxm_328", Name = "Thỏ trắng", Look = new Look { Body = "beast", Model = "jx2:enemy_073_073_073a:100", Scale = 0.62 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 野兔 → 小白兔
            new MobDef { Id = "jxm_210", Name = "Heo rừng", Look = new Look { Body = "beast", Model = "jx2:enemy_075_075_075a:70", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 野猪 → 大野猪 (gần nghĩa)
            new MobDef { Id = "jxm_17", Name = "Hồ Ly", Look = new Look { Body = "beast", Model = "jx2:enemy_003_003_003a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.17, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 狐狸 → 狐狸
            new MobDef { Id = "jxm_41", Name = "Bạch Điêu", Look = new Look { Body = "human", Model = "jx2:enemy_014_014_014b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 白雕 → 白雕
            new MobDef { Id = "jxm_56", Name = "Thảo Khấu", Look = new Look { Body = "human", Model = "jx2:enemy_019_019_019a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 草寇 → 草寇
            new MobDef { Id = "jxm_346", Name = "Thương Viên", Look = new Look { Body = "beast", Model = "jx2:enemy_078_078_078b:60", Scale = 0.65 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 苍猿 → 苍猿
            new MobDef { Id = "jxm_18", Name = "Ngân Hồ", Look = new Look { Body = "beast", Model = "jx2:enemy_003_003_003b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 银狐 → 银狐
            new MobDef { Id = "jxm_331", Name = "Sói xám", Look = new Look { Body = "beast", Model = "jx2:enemy_074_074_074a:80", Scale = 0.5 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 小土狼 → 小土狼
            new MobDef { Id = "jxm_332", Name = "Sói xanh", Look = new Look { Body = "beast", Model = "jx2:enemy_074_074_074b:80", Scale = 0.5 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 小青狼 → 小青狼
            new MobDef { Id = "jxm_46", Name = "Lưu Manh", Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "vo" }, // 流氓 → 流氓
            new MobDef { Id = "jxm_26", Name = "Thiết Giáp", Look = new Look { Body = "beast", Model = "jx2:enemy_007_007_007a:60", Scale = 0.92 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "vo" }, // 铁甲虫 → 铁甲
            new MobDef { Id = "jxm_100", Name = "Oa Khấu", Look = new Look { Body = "human", Model = "jx2:enemy_033_033a_033a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 倭国刀客 → 倭寇1
            new MobDef { Id = "jxm_712", Name = "Xi Hỏa cao thủ", Look = new Look { Body = "human", Model = "jx2:enemy_034_034_034a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 蚩火教高手 → 蚩火教高手
            new MobDef { Id = "jxm_709", Name = "Thiên Âm Sát Thủ", Look = new Look { Body = "beast", Model = "jx2:enemy_036_036_036a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 天阴杀手 → 天阴杀手
            new MobDef { Id = "jxm_707", Name = "Thiên Âm Võ Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_035_035b_035b:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 天阴武士 → 天阴武士
            new MobDef { Id = "jxm_708", Name = "Thiên Âm Tiễn Thủ", Look = new Look { Body = "human", Model = "jx2:enemy_035_035_035d:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 天阴箭手 → 天阴箭手
            new MobDef { Id = "jxm_130", Name = "Thương Cuồng", Look = new Look { Body = "beast", Model = "jx2:enemy_040_040_040c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 枪神 → 枪狂
            new MobDef { Id = "jxm_711", Name = "Xi Hỏa giáo đồ", Look = new Look { Body = "human", Model = "jx2:enemy_034_034_034a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 蚩火教徒 → 蚩火教徒
            new MobDef { Id = "jxm_342", Name = "Nữ Tỳ Bà tiên", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077d:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 琵琶仙子 → 女琵琶仙
            new MobDef { Id = "jxm_341", Name = "Nữ Tiêu tiên", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 箫仙子 → 女萧仙
            new MobDef { Id = "jxm_344", Name = "Nữ tản tiên", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077f:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 伞仙子 → 女伞仙
            new MobDef { Id = "jxm_343", Name = "Nữ cầm tiên", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077e:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 琴仙子 → 女琴仙
            new MobDef { Id = "jxm_339", Name = "Nữ Kiếm tiên", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 剑仙子 → 女剑仙
            new MobDef { Id = "jxm_340", Name = "Nữ Địch tiên", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 笛仙子 → 女笛仙
            new MobDef { Id = "jxm_1535", Name = "Nam hồ yêu", Look = new Look { Body = "human", Model = "jx2:enemy_328_328_328_328:60", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 白非 → 男狐妖
            new MobDef { Id = "jxm_1536", Name = "Nữ hồ yêu", Look = new Look { Body = "human", Model = "jx2:enemy_329_329_329_329:60", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 紫嫣 → 女狐仙
            new MobDef { Id = "jxm_24", Name = "Bò cạp", Look = new Look { Body = "beast", Model = "jx2:enemy_006_006_006a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 天蝎 → 天蝎
            new MobDef { Id = "jxm_32", Name = "Cóc", Look = new Look { Body = "beast", Model = "jx2:enemy_010_010_010a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 毒蟾蜍 → 蟾蜍1
            new MobDef { Id = "jxm_706", Name = "Xi Hỏa Đao Khách", Look = new Look { Body = "human", Model = "jx2:enemy_034_034_034a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 蚩火刀客 → 蚩火刀客
            new MobDef { Id = "jxm_38", Name = "Cá sấu", Look = new Look { Body = "beast", Model = "jx2:enemy_013_013_013a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 食人鳄 → 食人鳄1
            new MobDef { Id = "jxm_500", Name = "Rương", Look = new Look { Body = "beast", Model = "jx2:enemy_113_113_113a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 箱子 → 木箱子 (gần nghĩa)
            new MobDef { Id = "jxm_517", Name = "Tàng Hồng Hoa", Look = new Look { Body = "beast", Model = "jx2:enemy_110_110_110a:60", Scale = 0.5 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 草药 → 藏红花
            new MobDef { Id = "jxm_15", Name = "Ong vàng", Look = new Look { Body = "human", Model = "jx2:enemy_002_002_002a:55", Scale = 0.81 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "vo" }, // 大黄蜂 → 大黄蜂
            new MobDef { Id = "jxm_396", Name = "Quan sứ", Look = new Look { Body = "human", Model = "jx2:enemy_098_098a_098a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.29, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 恶吏 → 恶吏
            new MobDef { Id = "jxm_28", Name = "Hổ", Look = new Look { Body = "beast", Model = "jx2:enemy_008_008_008a:60", Scale = 0.85 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.54, Xp = 1, Aggro = 0, Elem = "vo" }, // 老虎 → 老虎
            new MobDef { Id = "jxm_378", Name = "Hoàng Hổ Vương", Look = new Look { Body = "beast", Model = "jx2:enemy_088_088_088a:60", Scale = 1.4 }, Hp = 12, Atk = 1.5, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 0, Elem = "vo", Boss = true }, // 黄虎王 → 黄虎王
            new MobDef { Id = "jxm_367", Name = "Hổ Y Nhân", Look = new Look { Body = "human", Model = "jx2:enemy_084_084_084b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 持叉猎户 → 持叉猎户
            new MobDef { Id = "jxm_366", Name = "Cung Liệp", Look = new Look { Body = "human", Model = "jx2:enemy_084_084_084a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.67, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 持弓猎户 → 持弓猎户
            new MobDef { Id = "jxm_19", Name = "Sói điên", Look = new Look { Body = "beast", Model = "jx2:enemy_004_004_004a:70", Scale = 0.62 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 饿狼 → 饿狼
            new MobDef { Id = "jxm_83", Name = "Lỗ Trí Thâm", Look = new Look { Body = "human", Model = "jx2:enemy_028_028_028a:75", Scale = 1.65 }, Hp = 12, Atk = 1.5, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, Recover = 9 }, // 鲁智深 → 鲁智深
            new MobDef { Id = "jxm_115", Name = "Tống thương quân", Look = new Look { Body = "human", Model = "jx2:enemy_037_037a_037a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 宋军死士 → 宋枪兵
            new MobDef { Id = "jxm_116", Name = "Tống đao binh", Look = new Look { Body = "human", Model = "jx2:enemy_037_037b_037b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 宋刀兵 → 宋刀兵
            new MobDef { Id = "jxm_529", Name = "Tống Hà", Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017e:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 宋河 → 宋河
            new MobDef { Id = "jxm_524", Name = "Quan binh", Look = new Look { Body = "human", Model = "jx2:enemy_037_037b_037b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 官兵 → 官兵
            new MobDef { Id = "jxm_398", Name = "Mật thám", Look = new Look { Body = "human", Model = "jx2:enemy_098_098c_098c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 密探 → 密探
            new MobDef { Id = "jxm_50", Name = "Sơn tặc", Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017e:60", Scale = 1.04 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 山贼 → 山贼
            new MobDef { Id = "jxm_530", Name = "Lý Quỷ", Look = new Look { Body = "human", Model = "jx2:enemy_019_019_019b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 李鬼 → 李鬼
            new MobDef { Id = "jxm_80", Name = "Võ Tòng", Look = new Look { Body = "human", Model = "jx2:enemy_027_027_027a:70", Scale = 1.65 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, Recover = 6 }, // 武松 → 武松
            new MobDef { Id = "jxm_69", Name = "Đãng Đao Khách", Look = new Look { Body = "human", Model = "jx2:enemy_022_022_022c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 荡刀客 → 荡刀客
            new MobDef { Id = "jxm_528", Name = "Cao Cầu", Look = new Look { Body = "human", Model = "jx2:enemy_087_087_087b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.44, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 高逑 → 高逑
            new MobDef { Id = "jxm_61", Name = "Minh Thâu", Look = new Look { Body = "beast", Model = "jx2:enemy_020_020_020b:60", Scale = 0.69 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.9, Xp = 1, Aggro = 0, Elem = "vo" }, // 小偷 → 冥偷
            new MobDef { Id = "jxm_333", Name = "Sói nâu", Look = new Look { Body = "beast", Model = "jx2:enemy_074_074_074c:80", Scale = 0.65 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 0, Elem = "tho", Boss = true }, // 幼狼王 → 小苍狼
            new MobDef { Id = "jxm_63", Name = "ám Tặc", Look = new Look { Body = "beast", Model = "jx2:enemy_020_020_020d:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.83, Xp = 1, Aggro = 0, Elem = "vo" }, // 飞贼 → 暗贼
            new MobDef { Id = "jxm_397", Name = "Bộ khoái", Look = new Look { Body = "human", Model = "jx2:enemy_098_098b_098b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.42, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 捕快 → 捕快
            new MobDef { Id = "jxm_385", Name = "Bát Phụ Hà Đông Sư", Look = new Look { Body = "human", Model = "jx2:enemy_091_091_091b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.68, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 0, Elem = "hoa" }, // 泼妇河东狮 → 泼妇河东狮
            new MobDef { Id = "jxm_381", Name = "Võ Đại Lang-bình thường", Look = new Look { Body = "human", Model = "jx2:enemy_089_089_089b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.68, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 矮汉 → 普通武大郎
            new MobDef { Id = "jxm_132", Name = "Kiếm Tuyệt", Look = new Look { Body = "human", Model = "jx2:enemy_041_041_041b:60", Scale = 1.19 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 刀王 → 剑绝
            new MobDef { Id = "jxm_35", Name = "Dơi hút máu", Look = new Look { Body = "beast", Model = "jx2:enemy_011_011_011b:75", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.17, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 吸血蝙蝠 → 吸血蝙蝠
            new MobDef { Id = "jxm_171", Name = "Ngọc kỳ lân", Look = new Look { Body = "beast", Model = "jx2:enemy_054_054_054b:80", Scale = 1.2 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, Recover = 5 }, // 玉麒麟 → 玉麒麟2
            new MobDef { Id = "jxm_394", Name = "Mộc nhân", Look = new Look { Body = "human", Model = "jx2:enemy_096_096_096a:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.68, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 木人 → 木人
            new MobDef { Id = "jxm_185", Name = "Cơ quan nhân", Look = new Look { Body = "beast", Model = "jx2:enemy_059_059_059a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.21, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 机关木人 → 机关人1
            new MobDef { Id = "jxm_186", Name = "Cơ quan nhân", Look = new Look { Body = "beast", Model = "jx2:enemy_059_059_059b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 机关铜人 → 机关人2
            new MobDef { Id = "jxm_395", Name = "Đồng nhân", Look = new Look { Body = "human", Model = "jx2:enemy_097_097_097a:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.68, Range = 1.3, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 铜人 → 铜人
            new MobDef { Id = "jxm_59", Name = "Lưu Khấu", Look = new Look { Body = "human", Model = "jx2:enemy_019_019_019d:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 山寨小头目 → 流寇
            new MobDef { Id = "jxm_368", Name = "Lý Quỳ", Look = new Look { Body = "human", Model = "jx2:enemy_086_086_086a:80", Scale = 1.5 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, Recover = 4 }, // 李逵 → 李逵
            new MobDef { Id = "jxm_57", Name = "Mãng Khấu", Look = new Look { Body = "human", Model = "jx2:enemy_019_019_019b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.76, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 莽寇 → 莽寇
            new MobDef { Id = "jxm_127", Name = "Thương Tà", Look = new Look { Body = "human", Model = "jx2:enemy_039_039_039c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "kim", Dmg = "noi" }, // 黑风剑客 → 枪邪
            new MobDef { Id = "jxm_42", Name = "Nhãn kính xà", Look = new Look { Body = "beast", Model = "jx2:enemy_015_015_015a:70", Scale = 0.54 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.17, Xp = 1, Aggro = 0, Elem = "thuy" }, // 眼镜蛇 → 眼睛蛇
            new MobDef { Id = "jxm_21", Name = "Nhện", Look = new Look { Body = "beast", Model = "jx2:enemy_005_005_005a:70", Scale = 0.69 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 0, Elem = "moc" }, // 蜘蛛 → 蜘蛛
            new MobDef { Id = "jxm_523", Name = "Quan sai", Look = new Look { Body = "human", Model = "jx2:enemy_037_037a_037a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 官差 → 官差
            new MobDef { Id = "jxm_515", Name = "Lộ tặc", Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017e:60", Scale = 1.04 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.9, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 梁山路匪 → 拦路贼
            new MobDef { Id = "jxm_525", Name = "Vương Luân", Look = new Look { Body = "human", Model = "jx2:enemy_039_039_039b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 王伦 → 王伦
            new MobDef { Id = "jxm_335", Name = "Tiểu Hắc trư", Look = new Look { Body = "beast", Model = "jx2:enemy_075_075_075b:120", Scale = 1 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 0, Elem = "tho", Boss = true }, // 野猪王 → 小黑野猪
            new MobDef { Id = "jxm_126", Name = "Kiếm Tà", Look = new Look { Body = "human", Model = "jx2:enemy_039_039_039b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy", Dmg = "noi" }, // 剑邪 → 剑邪
            new MobDef { Id = "jxm_392", Name = "Dạ Xoa Nha", Look = new Look { Body = "human", Model = "jx2:enemy_094_094_094a:60", Scale = 1.8 }, Hp = 12, Atk = 1.5, Spd = 3.48, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 0, Elem = "vo", Boss = true, Recover = 0 }, // 夜叉鸦 → 夜叉鸦
            new MobDef { Id = "jxm_44", Name = "Quạ Đen", Look = new Look { Body = "beast", Model = "jx2:enemy_016_016_016a:60", Scale = 1.31 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 黑鸦 → 黑鸦
            new MobDef { Id = "jxm_336", Name = "Nữ kiếm khách", Look = new Look { Body = "human", Model = "jx2:enemy_076_076_076a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 0, Elem = "vo" }, // 女剑客 → 女剑客
            new MobDef { Id = "jxm_345", Name = "Mã Hầu", Look = new Look { Body = "beast", Model = "jx2:enemy_078_078_078a:60", Scale = 0.65 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.17, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 马猴 → 马猴
            new MobDef { Id = "jxm_522", Name = "Hủ Thi trên đất", Look = new Look { Body = "human", Model = "jx2:enemy_046_046_046a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 被符咒定住的腐尸 → 躺在地上的腐尸
            new MobDef { Id = "jxm_78", Name = "Bách Nhật Tiễn", Look = new Look { Body = "human", Model = "jx2:enemy_026_026_026a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 百日箭 → 百日箭
            new MobDef { Id = "jxm_180", Name = "Âm Hồn", Look = new Look { Body = "human", Model = "jx2:enemy_057_057_057b:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 幽魂 → 阴魂2
            new MobDef { Id = "jxm_146", Name = "Hủ thi", Look = new Look { Body = "human", Model = "jx2:enemy_046_046_046a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.9, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 腐尸 → 腐尸1
            new MobDef { Id = "jxm_147", Name = "Hủ thi", Look = new Look { Body = "human", Model = "jx2:enemy_046_046_046b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 行尸 → 腐尸2
            new MobDef { Id = "jxm_347", Name = "Tiểu Hồng đao quỷ", Look = new Look { Body = "beast", Model = "jx2:enemy_079_079_079a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 小红刀鬼 → 小红刀鬼
            new MobDef { Id = "jxm_348", Name = "Tiểu Hồng xoa quỷ", Look = new Look { Body = "beast", Model = "jx2:enemy_079_079_079b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.67, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 小红叉鬼 → 小红叉鬼
            new MobDef { Id = "jxm_177", Name = "Oán Quỷ", Look = new Look { Body = "beast", Model = "jx2:enemy_056_056_056b:60", Scale = 0.85 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 怨鬼 → 怨鬼
            new MobDef { Id = "jxm_178", Name = "ác Quỷ", Look = new Look { Body = "beast", Model = "jx2:enemy_056_056_056c:60", Scale = 0.85 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.67, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 恶鬼 → 恶鬼
            new MobDef { Id = "jxm_352", Name = "Lam Phi trảo quỷ", Look = new Look { Body = "beast", Model = "jx2:enemy_079_079_079f:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.29, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 蓝飞爪鬼 → 蓝飞爪鬼
            new MobDef { Id = "jxm_393", Name = "Quỷ Tướng Quân", Look = new Look { Body = "beast", Model = "jx2:enemy_095_095_095a:60", Scale = 1.8 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, Recover = 0 }, // 鬼将军 → 鬼将军
            new MobDef { Id = "jxm_533", Name = "Tín sứ", Look = new Look { Body = "beast", Model = "jx2:enemy_024_024_024b:60", Scale = 0.69 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 信使 → 信使
            new MobDef { Id = "jxm_131", Name = "Đao Tuyệt", Look = new Look { Body = "human", Model = "jx2:enemy_041_041_041a:60", Scale = 1.19 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 刀绝 → 刀绝
            new MobDef { Id = "jxm_129", Name = "Kiếm Cuồng", Look = new Look { Body = "beast", Model = "jx2:enemy_040_040_040b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.21, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 剑狂 → 剑狂
            new MobDef { Id = "jxm_67", Name = "Đao Khách", Look = new Look { Body = "human", Model = "jx2:enemy_022_022_022a:50", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 刀客 → 刀客
            new MobDef { Id = "jxm_334", Name = "Tiểu Dã trư", Look = new Look { Body = "beast", Model = "jx2:enemy_075_075_075a:80", Scale = 0.54 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.21, Xp = 1, Aggro = 0, Elem = "vo" }, // 小野猪 → 小野猪
            new MobDef { Id = "jxm_406", Name = "Hoang mạc đao khách", Look = new Look { Body = "human", Model = "jx2:enemy_105_105_105a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.46, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 荒漠刀客 → 荒漠刀客
            new MobDef { Id = "jxm_728", Name = "Pháp Sư Tây Hạ", Look = new Look { Body = "human", Model = "jx2:enemy_028_028_028c:75", Scale = 1.08 }, Hp = 1.6, Atk = 1.15, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1.6, Aggro = 0, Elem = "vo", Dmg = "noi" }, // 西夏咒师 → 西夏咒师
            new MobDef { Id = "jxm_121", Name = "Kim đao binh", Look = new Look { Body = "human", Model = "jx2:enemy_038_038b_038b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 辽刀兵 → 金刀兵
            new MobDef { Id = "jxm_120", Name = "Kim thương quân", Look = new Look { Body = "beast", Model = "jx2:enemy_038_038_038a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 辽枪兵 → 金枪兵
            new MobDef { Id = "jxm_122", Name = "Kim tiễn binh", Look = new Look { Body = "beast", Model = "jx2:enemy_038_038_038c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.83, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 辽箭兵 → 金箭兵
            new MobDef { Id = "jxm_85", Name = "Tà Tăng", Look = new Look { Body = "human", Model = "jx2:enemy_028_028_028c:60", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "kim", Dmg = "noi" }, // 邪僧 → 邪僧
            new MobDef { Id = "jxm_134", Name = "Đao Sát", Look = new Look { Body = "human", Model = "jx2:enemy_042_042_042a:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.46, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 刀侠 → 刀煞
            new MobDef { Id = "jxm_64", Name = "Kiếm Khách", Look = new Look { Body = "beast", Model = "jx2:enemy_021_021_021a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 剑客 → 剑客
            new MobDef { Id = "jxm_182", Name = "Thụ Quái", Look = new Look { Body = "human", Model = "jx2:enemy_058_058_058a:60", Scale = 1.19 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc", Dmg = "noi" }, // 树怪 → 树怪1
            new MobDef { Id = "jxm_2667", Name = "ZM_shuguai", Look = new Look { Body = "human", Model = "jx2:enemy_058_058_058a:60", Scale = 1.19 }, Hp = 1.6, Atk = 1.15, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1.6, Aggro = 4.5, Elem = "moc" }, // 树怪 → 树怪1
            new MobDef { Id = "jxm_161", Name = "Trùng Quái", Look = new Look { Body = "human", Model = "jx2:enemy_051_051_051a:60", Scale = 1.31 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 虫怪 → 虫怪1
            new MobDef { Id = "jxm_391", Name = "Tà Tiên Nhân", Look = new Look { Body = "beast", Model = "jx2:enemy_093_093_093a:60", Scale = 1.5 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, Recover = 6 }, // 吴越老祖 → 邪仙人
            new MobDef { Id = "jxm_170", Name = "Hỏa kỳ lân", Look = new Look { Body = "beast", Model = "jx2:enemy_054_054_054a:60", Scale = 0.92 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa", Dmg = "noi" }, // 火麒麟 → 火麒麟1
            new MobDef { Id = "jxm_164", Name = "Thạch Nhân", Look = new Look { Body = "human", Model = "jx2:enemy_052_052_052a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.21, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 石人 → 石人1
            new MobDef { Id = "jxm_2668", Name = "ZM_shiren", Look = new Look { Body = "human", Model = "jx2:enemy_052_052_052a:60", Scale = 1.08 }, Hp = 1.6, Atk = 1.15, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1.6, Aggro = 4.5, Elem = "tho" }, // 石人 → 石人1
            new MobDef { Id = "jxm_162", Name = "Trùng Quái", Look = new Look { Body = "human", Model = "jx2:enemy_051_051_051b:60", Scale = 1.31 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 虫怪王 → 虫怪2
            new MobDef { Id = "jxm_156", Name = "Yêu Hồ", Look = new Look { Body = "beast", Model = "jx2:enemy_049_049_049b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.33, Xp = 1, Aggro = 4.5, Elem = "hoa", Dmg = "noi" }, // 灵狐 → 妖狐2
            new MobDef { Id = "jxm_158", Name = "Tuyết Quái", Look = new Look { Body = "beast", Model = "jx2:enemy_050_050_050a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "thuy", Dmg = "noi" }, // 雪怪 → 雪怪1
            new MobDef { Id = "jxm_191", Name = "Tiên Nữ", Look = new Look { Body = "human", Model = "jx2:enemy_061_061_061a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy", Dmg = "noi" }, // 冰心女 → 仙女1
            new MobDef { Id = "jxm_160", Name = "Tuyết Quái", Look = new Look { Body = "beast", Model = "jx2:enemy_050_050_050c:65", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy", Dmg = "noi" }, // 冰怪 → 雪怪3
            new MobDef { Id = "jxm_79", Name = "Thiên Lý Tiêu", Look = new Look { Body = "human", Model = "jx2:enemy_026_026_026b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.83, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 千里镖 → 千里镖
            new MobDef { Id = "jxm_74", Name = "Thích Khách", Look = new Look { Body = "beast", Model = "jx2:enemy_024_024_024b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.48, Range = 1.2, AtkCd = 1.46, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 地杀 → 刺客2
            new MobDef { Id = "jxm_73", Name = "Thích Khách", Look = new Look { Body = "beast", Model = "jx2:enemy_024_024_024a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.48, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 天杀 → 刺客1
            new MobDef { Id = "jxm_140", Name = "Cô Lâu đao thủ", Look = new Look { Body = "human", Model = "jx2:enemy_044_044_044a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.83, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 骷髅刀手 → 骷髅刀手
            new MobDef { Id = "jxm_141", Name = "Cô Lâu thương thủ", Look = new Look { Body = "human", Model = "jx2:enemy_044_044_044b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.83, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 骷髅枪手 → 骷髅枪手
            new MobDef { Id = "jxm_354", Name = "Oan Hồn", Look = new Look { Body = "beast", Model = "jx2:enemy_080_080b_080b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.88, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 冤魂 → 冤魂
            new MobDef { Id = "jxm_355", Name = "Nghiệt Hồn", Look = new Look { Body = "beast", Model = "jx2:enemy_080_080c_080c:100", Scale = 1.8 }, Hp = 12, Atk = 1.5, Spd = 3.8, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 200, CritDmg = 300, AntiCrit = 6000, AntiCritD = 6000, PhaDich = 100, VoCu = 200, FastRec = 100, Recover = 0 }, // 孽魂 → 孽魂
            new MobDef { Id = "jxm_353", Name = "Du Hồn", Look = new Look { Body = "beast", Model = "jx2:enemy_080_080a_080a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "vo", Dmg = "noi" }, // 游魂 → 游魂
            new MobDef { Id = "jxm_362", Name = "Huyền Võ Đao", Look = new Look { Body = "human", Model = "jx2:enemy_083_083_083e:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 幻武刀者 → 幻武刀者
            new MobDef { Id = "jxm_363", Name = "Huyền Võ Kiếm", Look = new Look { Body = "human", Model = "jx2:enemy_083_083f_083f:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 幻武剑者 → 幻武剑者
            new MobDef { Id = "jxm_364", Name = "Huyền Võ Thưong", Look = new Look { Body = "human", Model = "jx2:enemy_083_083_083g:100", Scale = 1.8 }, Hp = 12, Atk = 1.5, Spd = 3.48, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 200, CritDmg = 300, AntiCrit = 6000, AntiCritD = 6000, PhaDich = 100, VoCu = 200, FastRec = 100, Recover = 0 }, // 幻武枪者 → 幻武枪者
            new MobDef { Id = "jxm_373", Name = "Sơn Tặc Đầu Mục", Look = new Look { Body = "human", Model = "jx2:enemy_086_086_086b:70", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3.32, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 200, CritDmg = 300, AntiCrit = 6000, AntiCritD = 6000, PhaDich = 100, VoCu = 200, FastRec = 76.32, Recover = 0 }, // 山贼头目 → 山贼头目
            new MobDef { Id = "jxm_30", Name = "Gấu xám", Look = new Look { Body = "beast", Model = "jx2:enemy_009_009_009a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.21, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 灰熊 → 灰熊
            new MobDef { Id = "jxm_388", Name = "Tăng ác", Look = new Look { Body = "human", Model = "jx2:enemy_092_092_092a:60", Scale = 1.55 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 0, Elem = "vo", Boss = true, Recover = 9 }, // 王小波 → 憎恶
            new MobDef { Id = "jxm_720", Name = "Ngân Hồ", Look = new Look { Body = "human", Model = "jx2:enemy_076_076_076c:70", Scale = 1.4 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 14, Aggro = 6, Elem = "vo", Boss = true }, // 九尾银狐 → 九尾银狐
            new MobDef { Id = "jxm_135", Name = "Kiếm Sát", Look = new Look { Body = "human", Model = "jx2:enemy_042_042_042b:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.17, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 剑煞 → 剑煞
            new MobDef { Id = "jxm_71", Name = "Thương khách trung cấp", Look = new Look { Body = "human", Model = "jx2:enemy_023_023_023b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 名枪客 → 中级枪客
            new MobDef { Id = "jxm_399", Name = "Kiếm Hồn", Look = new Look { Body = "human", Model = "jx2:enemy_099_099_099a:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.3, AtkCd = 1.42, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 剑魂 → 剑魂
            new MobDef { Id = "jxm_338", Name = "Nữ Kiếm hào", Look = new Look { Body = "human", Model = "jx2:enemy_076_076_076c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 女剑豪 → 女剑豪
            new MobDef { Id = "jxm_513", Name = "Mộ Tuyết Kiếm Khách", Look = new Look { Body = "human", Model = "jx2:enemy_023_023_023a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.9, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 暮雪剑客 → 暮雪剑客
            new MobDef { Id = "jxm_514", Name = "Mộ Tuyết Thương Khách", Look = new Look { Body = "human", Model = "jx2:enemy_023_023_023b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 暮雪枪客 → 暮雪枪客
            new MobDef { Id = "jxm_104", Name = "Phiên Di Đao Khách", Look = new Look { Body = "human", Model = "jx2:enemy_034_034_034a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 乌蒙勇士 → 番夷刀客
            new MobDef { Id = "jxm_106", Name = "Phiên Di Tiêu Thủ", Look = new Look { Body = "human", Model = "jx2:enemy_034_034_034c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.9, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 乌蒙族人 → 番夷镖手
            new MobDef { Id = "jxm_404", Name = "Miêu tộc thiếu nữ", Look = new Look { Body = "human", Model = "jx2:enemy_104_104_104a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.83, Xp = 1, Aggro = 0, Elem = "vo" }, // 乌蒙部少女 → 苗族小姑娘1
            new MobDef { Id = "jxm_203", Name = "Huyết Cô Lâu", Look = new Look { Body = "beast", Model = "jx2:enemy_068_068_068a:60", Scale = 1.08 }, Hp = 1.6, Atk = 1.15, Spd = 2.6, Range = 1.2, AtkCd = 1.5, Xp = 1.6, Aggro = 4.5, Elem = "vo" }, // 血骷髅 → 血骷髅
            new MobDef { Id = "jxm_1108", Name = "Xi Hỏa sứ giả", Look = new Look { Body = "human", Model = "jx2:enemy_172_172_172a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim", Dmg = "noi" }, // 蚩火使者 → 蚩火使者
            new MobDef { Id = "jxm_1123", Name = "Dã Mao Tượng", Look = new Look { Body = "beast", Model = "jx2:enemy_167_167_167a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 野毛象 → 野毛象
            new MobDef { Id = "jxm_1122", Name = "Hắc Tinh Tinh", Look = new Look { Body = "human", Model = "jx2:enemy_012_012_012a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 黑猩猩 → 黑猩猩
            new MobDef { Id = "jxm_1125", Name = "Phản quân vệ binh", Look = new Look { Body = "human", Model = "jx2:enemy_039_039_039a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 叛军卫士 → 叛军卫兵
            new MobDef { Id = "jxm_1124", Name = "Phản Quân tuần la", Look = new Look { Body = "human", Model = "jx2:enemy_039_039_039b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 叛军巡逻 → 叛军巡逻
            new MobDef { Id = "jxm_1099", Name = "Độc Giáp Trùng", Look = new Look { Body = "beast", Model = "jx2:enemy_007_007_007c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "moc" }, // 毒甲虫 → 毒甲虫
            new MobDef { Id = "jxm_1106", Name = "Xi Hỏa Bạch giáo đồ", Look = new Look { Body = "human", Model = "jx2:enemy_171_171_171b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "tho" }, // 蚩火白教徒 → 蚩火白教徒
            new MobDef { Id = "jxm_1105", Name = "Xi Hỏa Hắc giáo đồ", Look = new Look { Body = "human", Model = "jx2:enemy_171_171_171a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 蚩火黑教徒 → 蚩火黑教徒
            new MobDef { Id = "jxm_1107", Name = "Xi Hỏa Xích giáo đồ", Look = new Look { Body = "human", Model = "jx2:enemy_171_171_171c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa", Dmg = "noi" }, // 蚩火赤教徒 → 蚩火赤教徒
            new MobDef { Id = "jxm_1102", Name = "Muỗi độc", Look = new Look { Body = "beast", Model = "jx2:enemy_161_161_161a:60", Scale = 1.15 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 毒蚊 → 毒蚊
            new MobDef { Id = "jxm_1100", Name = "Rết độc", Look = new Look { Body = "beast", Model = "jx2:enemy_160_160_160a:140", Scale = 0.62 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.25, Xp = 1, Aggro = 0, Elem = "vo" }, // 毒蜈蚣 → 毒蜈蚣
            new MobDef { Id = "jxm_1112", Name = "Miêu Lĩnh Tuần Trại", Look = new Look { Body = "human", Model = "jx2:enemy_164_164_164a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 0, Elem = "kim" }, // 苗岭巡寨 → 苗岭巡寨
            new MobDef { Id = "jxm_1113", Name = "Mao Ngưu", Look = new Look { Body = "beast", Model = "jx2:enemy_165_165_165a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 苗岭野牦牛 → 苗岭野牦牛
            new MobDef { Id = "jxm_1131", Name = "Trì Đao Hộ Vệ", Look = new Look { Body = "beast", Model = "jx2:enemy_040_040_040a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 持刀护卫 → 持刀护卫
            new MobDef { Id = "jxm_1132", Name = "Trì Mâu Hộ Vệ", Look = new Look { Body = "beast", Model = "jx2:enemy_040_040_040c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim", Recover = 2 }, // 持矛护卫 → 持矛护卫
            new MobDef { Id = "jxm_1127", Name = "Thiên Tầm Võ Tăng", Look = new Look { Body = "human", Model = "jx2:enemy_028_028_028a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 千寻武僧 → 千寻武僧
            new MobDef { Id = "jxm_1128", Name = "Thiên Tầm Pháp Tăng", Look = new Look { Body = "human", Model = "jx2:enemy_028_028_028b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.88, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 千寻法僧 → 千寻法僧
            new MobDef { Id = "jxm_1129", Name = "Ma Ni Tăng", Look = new Look { Body = "human", Model = "jx2:enemy_168_168_168a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 摩尼僧 → 摩尼僧
            new MobDef { Id = "jxm_1130", Name = "Đà La Ni Tăng", Look = new Look { Body = "human", Model = "jx2:enemy_168_168_168b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho" }, // 陀罗尼僧 → 陀罗尼僧
            new MobDef { Id = "jxm_1119", Name = "Hình nhân", Look = new Look { Body = "beast", Model = "jx2:enemy_056_056_056d:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc" }, // 傀儡毒人 → 傀儡人
            new MobDef { Id = "jxm_1120", Name = "Xi Hỏa trưởng lão", Look = new Look { Body = "human", Model = "jx2:enemy_173_173a_173a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa", Dmg = "noi" }, // 蚩火长老 → 蚩火长老
            new MobDef { Id = "jxm_1121", Name = "Xi Hỏa đàn chủ", Look = new Look { Body = "human", Model = "jx2:enemy_174_174_174a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim", Dmg = "noi" }, // 蚩火坛主 → 蚩火坛主
            new MobDef { Id = "jxm_1118", Name = "Tử Dạ Hổ", Look = new Look { Body = "beast", Model = "jx2:enemy_008_008_008c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 子夜虎 → 子夜虎
            new MobDef { Id = "jxm_1117", Name = "Bạch Đầu Điêu", Look = new Look { Body = "human", Model = "jx2:enemy_014_014_014b:60", Scale = 0.92 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 白头雕 → 白头雕
            new MobDef { Id = "jxm_xf074a875", Name = "Huyết bức", Look = new Look { Body = "beast", Model = "jx2:enemy_011_011_011b:75", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 血蝠 → 吸血蝙蝠 (gần nghĩa)
            new MobDef { Id = "jxm_1111", Name = "ác là", Look = new Look { Body = "beast", Model = "jx2:enemy_016_016_016b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 夜啼血鸦 → 啼血鸦
            new MobDef { Id = "jxm_1110", Name = "Xi Hỏa hộ pháp", Look = new Look { Body = "human", Model = "jx2:enemy_172_172_172b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 蚩火护法 → 蚩火护法
            new MobDef { Id = "jxm_1103", Name = "Thực Nhân Thảo", Look = new Look { Body = "beast", Model = "jx2:enemy_162_162_162a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.44, Range = 1.2, AtkCd = 1.17, Xp = 1, Aggro = 4.5, Elem = "moc", Dmg = "noi" }, // 剧毒食人草 → 剧毒食人草
            new MobDef { Id = "jxm_1104", Name = "Độc Tích", Look = new Look { Body = "beast", Model = "jx2:enemy_163_163_163a:130", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho", Dmg = "noi" }, // 巨毒蜥 → 毒蜥
            new MobDef { Id = "jxm_1115", Name = "Miêu Lĩnh Phu nhân", Look = new Look { Body = "human", Model = "jx2:enemy_177_177_177a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy" }, // 苗岭夫人 → 苗岭夫人
            new MobDef { Id = "jxm_1114", Name = "Miêu Lĩnh Hộ ấn", Look = new Look { Body = "beast", Model = "jx2:enemy_166_166b_166a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa", Dmg = "noi" }, // 苗岭护印 → 苗岭护印
            new MobDef { Id = "jxm_1116", Name = "Miêu Lĩnh Thổ ty", Look = new Look { Body = "beast", Model = "jx2:enemy_166_166a_166b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho", Dmg = "noi" }, // 苗岭土司 → 苗岭土司
            new MobDef { Id = "jxm_3078", Name = "Thiên Âm Giáo Mật thám", Look = new Look { Body = "beast", Model = "jx2:enemy_020_020_020b:60", Scale = 0.69 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 50, 0, 0, 50 } }, // 天阴教密探 → 冥偷
            new MobDef { Id = "jxm_3082", Name = "Thiên Âm Giáo Mật thám Đầu Mục", Look = new Look { Body = "beast", Model = "jx2:enemy_020_020_020b:60", Scale = 0.9 }, Hp = 12, Atk = 1.5, Spd = 3, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, EleAtk = new double[] { 0, 100, 0, 0, 100 } }, // 天阴教密探头目 → 冥偷
            new MobDef { Id = "jxm_3077", Name = "Sát thủ Thiên Âm Giáo", Look = new Look { Body = "human", Model = "jx2:enemy_303_303_303_303:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 0, 50, 50, 0 } }, // 天阴教杀手 → 一品堂暗杀使
            new MobDef { Id = "jxm_3081", Name = "Sát thủ Thiên Âm Giáo Đầu Mục", Look = new Look { Body = "human", Model = "jx2:enemy_303_303_303_303:60", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, EleAtk = new double[] { 0, 0, 100, 100, 0 } }, // 天阴教杀手头目 → 一品堂暗杀使
            new MobDef { Id = "jxm_3075", Name = "Giang Hồ Hỗn Hỗn", Look = new Look { Body = "human", Model = "jx2:enemy_105_105_105a:75", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 50, 50, 0, 0, 0 } }, // 江湖混混 → 顶级杀手80
            new MobDef { Id = "jxm_3079", Name = "Giang Hồ Hỗn Hỗn Đầu Mục", Look = new Look { Body = "human", Model = "jx2:enemy_105_105_105a:75", Scale = 1.6 }, Hp = 12, Atk = 1.5, Spd = 3, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, EleAtk = new double[] { 100, 100, 0, 0, 0 } }, // 江湖混混头目 → 顶级杀手80
            new MobDef { Id = "jxm_3076", Name = "Thục Sơn Vượn to", Look = new Look { Body = "human", Model = "jx2:enemy_441_441_441_441:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 0, 50, 0, 50 } }, // 蜀山巨猿 → 雪猿
            new MobDef { Id = "jxm_3080", Name = "Thục Sơn Vượn to Đầu Mục", Look = new Look { Body = "human", Model = "jx2:enemy_441_441_441_441:60", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, EleAtk = new double[] { 0, 0, 100, 0, 100 } }, // 蜀山巨猿头目 → 雪猿
            new MobDef { Id = "jxm_2259", Name = "Ninh Nguyệt Tiên Tử", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.48, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy", Dmg = "noi", EleAtk = new double[] { 0, 0, 100, 0, 0 } }, // 凝月仙子 → 女剑仙
            new MobDef { Id = "jxm_2264", Name = "Ninh Nguyệt Tiên Tử Đầu Mục", Look = new Look { Body = "human", Model = "jx2:enemy_077_077_077a:60", Scale = 1.4 }, Hp = 12, Atk = 1.5, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "thuy", Boss = true, EleAtk = new double[] { 15, 15, 100, 15, 15 } }, // 凝月仙子头目 → 女剑仙
            new MobDef { Id = "jxm_2260", Name = "Ninh Nguyệt Sứ", Look = new Look { Body = "human", Model = "jx2:enemy_076_076_076a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.48, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc", EleAtk = new double[] { 0, 100, 0, 0, 0 } }, // 凝月使 → 女剑客
            new MobDef { Id = "jxm_2265", Name = "Ninh Nguyệt Sử Đầu Mục", Look = new Look { Body = "human", Model = "jx2:enemy_076_076_076a:60", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "moc", Boss = true, EleAtk = new double[] { 15, 100, 15, 15, 15 } }, // 凝月使头目 → 女剑客
            new MobDef { Id = "jxm_2261", Name = "Thiên Âm Thích Khách", Look = new Look { Body = "beast", Model = "jx2:enemy_024_024_024b:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.48, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim", EleAtk = new double[] { 100, 0, 0, 0, 0 } }, // 天阴刺客 → 刺客2
            new MobDef { Id = "jxm_2266", Name = "Thiên Âm Thích Khách Đầu Mục", Look = new Look { Body = "beast", Model = "jx2:enemy_024_024_024b:60", Scale = 1 }, Hp = 12, Atk = 1.5, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "kim", Boss = true, EleAtk = new double[] { 100, 15, 15, 15, 15 } }, // 天阴刺客头目 → 刺客2
            new MobDef { Id = "jxm_2263", Name = "Hồ Tinh", Look = new Look { Body = "beast", Model = "jx2:enemy_003_003_003a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.48, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa", Dmg = "noi", EleAtk = new double[] { 0, 0, 0, 100, 0 } }, // 狐精 → 狐狸
            new MobDef { Id = "jxm_2268", Name = "Hồ Tinh Đầu Mục", Look = new Look { Body = "beast", Model = "jx2:enemy_003_003_003a:60", Scale = 1 }, Hp = 12, Atk = 1.5, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "hoa", Boss = true, EleAtk = new double[] { 15, 15, 15, 100, 15 } }, // 狐精头目 → 狐狸
            new MobDef { Id = "jxm_2262", Name = "Thạch Tinh", Look = new Look { Body = "human", Model = "jx2:enemy_052_052_052a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.32, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho", EleAtk = new double[] { 0, 0, 0, 0, 100 } }, // 石精 → 石人1
            new MobDef { Id = "jxm_2267", Name = "Thạch Tinh Đầu Mục", Look = new Look { Body = "human", Model = "jx2:enemy_052_052_052a:60", Scale = 1.4 }, Hp = 12, Atk = 1.5, Spd = 2.84, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "tho", Boss = true, EleAtk = new double[] { 15, 15, 15, 15, 100 } }, // 石精头目 → 石人1
            new MobDef { Id = "jxm_2217", Name = "Thích Khách Bạch Kỳ", Look = new Look { Body = "human", Model = "jx2:u5bbadb8a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "moc", EleAtk = new double[] { 0, 120, 0, 0, 0 } }, // 白旗刺客 → 白旗刺客
            new MobDef { Id = "jxm_2216", Name = "Thích Khách Hồng Kỳ", Look = new Look { Body = "human", Model = "jx2:u67735bf6:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa", EleAtk = new double[] { 0, 0, 0, 120, 0 } }, // 红旗刺客 → 红旗刺客
            new MobDef { Id = "jxm_2214", Name = "Lam Kỳ Thích Khách", Look = new Look { Body = "human", Model = "jx2:u832849c1:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy", EleAtk = new double[] { 0, 0, 120, 0, 0 } }, // 蓝旗刺客 → 蓝旗刺客
            new MobDef { Id = "jxm_2215", Name = "Thích Khách Hoàng Kỳ", Look = new Look { Body = "human", Model = "jx2:u02b4c52d:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim", EleAtk = new double[] { 120, 0, 0, 0, 0 } }, // 黄旗刺客 → 黄旗刺客
            new MobDef { Id = "jxm_2218", Name = "Thích Khách Hắc Kỳ", Look = new Look { Body = "human", Model = "jx2:u637a5e07:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "tho", EleAtk = new double[] { 0, 0, 0, 0, 120 } }, // 黑旗刺客 → 黑旗刺客
            new MobDef { Id = "jxm_1419", Name = "Tây Bắc Tráng Hán", Look = new Look { Body = "human", Model = "jx2:enemy_301_301_301_301:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.17, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 西北壮汉 → 西北壮汉
            new MobDef { Id = "jxm_1420", Name = "Tây Bắc Yên Hán", Look = new Look { Body = "human", Model = "jx2:enemy_300_300_300_300:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.17, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 西北烟汉 → 西北烟汉
            new MobDef { Id = "jxm_1423", Name = "Nhất Phẩm Đường ám Sáy Sứ", Look = new Look { Body = "human", Model = "jx2:enemy_303_303_303_303:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 一品堂暗杀使 → 一品堂暗杀使
            new MobDef { Id = "jxm_1424", Name = "Kẻ đào mộ", Look = new Look { Body = "human", Model = "jx2:enemy_304_304_304_304:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 0, 50, 0, 0 } }, // 盗墓人 → 盗墓人
            new MobDef { Id = "jxm_86", Name = "Tả hộ pháp", Look = new Look { Body = "human", Model = "jx2:enemy_029_029_029a:60", Scale = 0.92 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 波斯妖姬 → 明教左护法
            new MobDef { Id = "jxm_89", Name = "Hồng bào sứ giả", Look = new Look { Body = "human", Model = "jx2:enemy_029_029_029d:60", Scale = 0.92 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 西域悍妇 → 红袍使者3
            new MobDef { Id = "jxm_1426", Name = "Tây Hạ Dũng Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_305_305_305_305:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 西夏勇士 → 西夏勇士
            new MobDef { Id = "jxm_1425", Name = "Tây Hạ Võ Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_305_305_305b_305:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 西夏武士 → 西夏武士
            new MobDef { Id = "jxm_1430", Name = "Đọat Bảo Nhân", Look = new Look { Body = "human", Model = "jx2:enemy_308_308_308_308:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 夺宝人 → 夺宝人
            new MobDef { Id = "jxm_1429", Name = "Sa Mạc Hành Nhân", Look = new Look { Body = "human", Model = "jx2:enemy_307_307_307_307:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 沙漠行者 → 沙漠行者
            new MobDef { Id = "jxm_1421", Name = "Nhất Phẩm Đường Mật Sứ", Look = new Look { Body = "human", Model = "jx2:enemy_303_303_303b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 一品堂密使 → 一品堂密使
            new MobDef { Id = "jxm_1422", Name = "Cao thủ quan ngoại", Look = new Look { Body = "human", Model = "jx2:enemy_302_302_302_302:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 关外高手 → 关外高手
            new MobDef { Id = "jxm_95", Name = "Nam đệ tử", Look = new Look { Body = "human", Model = "jx2:enemy_031_031_031b:60", Scale = 0.92 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 明教叛徒 → 明教男弟子2
            new MobDef { Id = "jxm_94", Name = "Nam đệ tử", Look = new Look { Body = "human", Model = "jx2:enemy_031_031_031a:60", Scale = 0.92 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 明教奸细 → 明教男弟子1
            new MobDef { Id = "jxm_xd9bed232", Name = "Thiên niên thụ nhân", Look = new Look { Body = "human", Model = "jx2:enemy_058_058_058d:50", Scale = 1.19 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 千年树人 → 树人 (gần nghĩa)
            new MobDef { Id = "jxm_1427", Name = "Dược Nhân", Look = new Look { Body = "human", Model = "jx2:enemy_306_306_306_306:70", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 0, 0, 0, 50 } }, // 药人 → 药人
            new MobDef { Id = "jxm_91", Name = "Hắc bào sứ giả", Look = new Look { Body = "human", Model = "jx2:enemy_030_030_030b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 明月使 → 黑袍使者1
            new MobDef { Id = "jxm_90", Name = "Hữu hộ pháp", Look = new Look { Body = "human", Model = "jx2:enemy_030_030_030a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 暗日使 → 明教右护法
            new MobDef { Id = "jxm_154", Name = "Phi Thiên", Look = new Look { Body = "beast", Model = "jx2:enemy_048_048_048c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 0, 0, 50, 0 } }, // 裂岩螭龙 → 飞天3
            new MobDef { Id = "jxm_157", Name = "Yêu Hồ", Look = new Look { Body = "beast", Model = "jx2:enemy_049_049_049c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 0, 0, 50, 0 } }, // 赤炼火狐 → 妖狐3
            new MobDef { Id = "jxm_360", Name = "Cung tượng", Look = new Look { Body = "human", Model = "jx2:enemy_083_083_083c:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 50, 0, 0, 0 } }, // 持弓兵马俑 → 持弓兵马俑
            new MobDef { Id = "jxm_361", Name = "Đồng tượng", Look = new Look { Body = "human", Model = "jx2:enemy_083_083_083d:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 0, 0, 0, 0, 50 } }, // 空手兵马佣 → 空手兵马俑
            new MobDef { Id = "jxm_359", Name = "Kiếm tượng", Look = new Look { Body = "human", Model = "jx2:enemy_083_083_083b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 50, 0, 0, 0, 0 } }, // 持剑兵马佣 → 持剑兵马俑
            new MobDef { Id = "jxm_358", Name = "Thương tượng", Look = new Look { Body = "human", Model = "jx2:enemy_083_083_083a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.25, Xp = 1, Aggro = 4.5, Elem = "vo", EleAtk = new double[] { 50, 0, 0, 0, 0 } }, // 持戈兵马俑 → 持戈兵马俑
            new MobDef { Id = "jxm_112", Name = "Thuật sĩ ngoại tộc", Look = new Look { Body = "beast", Model = "jx2:enemy_036_036_036a:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 外族术士 → 外族术士
            new MobDef { Id = "jxm_111", Name = "Sát thủ ngoại tộc", Look = new Look { Body = "beast", Model = "jx2:enemy_036_036_036a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "thuy", Dmg = "noi" }, // 外族杀手 → 外族杀手
            new MobDef { Id = "jxm_108", Name = "Võ sĩ dị tộc", Look = new Look { Body = "human", Model = "jx2:enemy_035_035b_035b:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "hoa" }, // 异族武士 → 异族武士
            new MobDef { Id = "jxm_110", Name = "Tiễn thủ dị tộc", Look = new Look { Body = "human", Model = "jx2:enemy_035_035_035d:60", Scale = 1.12 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.3, AtkCd = 1.46, Xp = 1, Aggro = 4.5, Elem = "kim" }, // 异族箭手 → 异族箭手
            new MobDef { Id = "jxm_531", Name = "Hạ Vô Ly", Look = new Look { Body = "human", Model = "jx2:enemy_039_039_039c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.44, Range = 1.3, AtkCd = 1.5, Xp = 1, Aggro = 0, Elem = "vo" }, // 夏无离 → 夏无离
            new MobDef { Id = "jxm_118", Name = "Tống nõ binh", Look = new Look { Body = "human", Model = "jx2:enemy_037_037_037d:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.83, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 宋弩兵 → 宋弩兵
            new MobDef { Id = "jxm_208", Name = "Thỏ", Look = new Look { Body = "beast", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.6, Range = 1.2, AtkCd = 1.5, Xp = 1, Aggro = 4.5, Elem = "vo", Dmg = "noi" }, // 兔子 → 兔子
            new MobDef { Id = "jxm_1483", Name = "Thủ vệ Mộc trường", Look = new Look { Body = "human", Model = "jx2:enemy_175_175_175a:60", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3.64, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 94, CritDmg = 150, AntiCrit = 60, AntiCritD = 184, PhaDich = 100, VoCu = 200 }, // 伐木场守卫 → 伐木场守卫
            new MobDef { Id = "jxm_1477", Name = "Binh sĩ Hồi Phong trại", Look = new Look { Body = "human", Model = "jx2:enemy_039_039_039a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "kim", CritPt = 59, CritDmg = 94, AntiCrit = 38, AntiCritD = 115, PhaDich = 50, VoCu = 100 }, // 回风寨杂兵 → 回风寨杂兵
            new MobDef { Id = "jxm_1478", Name = "Tinh anh Hồi Phong trại", Look = new Look { Body = "human", Model = "jx2:enemy_019_019_019a:60", Scale = 1.08 }, Hp = 1.6, Atk = 1.15, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1.6, Aggro = 4.5, Elem = "vo", CritPt = 94, CritDmg = 150, AntiCrit = 60, AntiCritD = 184, PhaDich = 100, VoCu = 200 }, // 回风寨精英 → 回风寨精英
            new MobDef { Id = "jxm_1484", Name = "Thống lĩnh Hồi Phong trại", Look = new Look { Body = "human", Model = "jx2:enemy_065_065_065a:60", Scale = 1.5 }, Hp = 12, Atk = 1.5, Spd = 3.64, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 94, CritDmg = 150, AntiCrit = 90, AntiCritD = 276, PhaDich = 100, VoCu = 200 }, // 回风寨统领 → 回风寨统领
            new MobDef { Id = "jxm_1479", Name = "Hồi Phong Trại Đội Trưởng", Look = new Look { Body = "human", Model = "jx2:enemy_175_175_175a:60", Scale = 1 }, Hp = 1.6, Atk = 1.15, Spd = 3.64, Range = 1.3, AtkCd = 1.1, Xp = 1.6, Aggro = 4.5, Elem = "vo", CritPt = 94, CritDmg = 150, AntiCrit = 60, AntiCritD = 184, PhaDich = 100, VoCu = 200 }, // 回风寨队长 → 回风寨队长
            new MobDef { Id = "jxm_1481", Name = "Thủ vệ Khoáng trường", Look = new Look { Body = "human", Model = "jx2:enemy_175_175_175a:60", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3.64, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 94, CritDmg = 150, AntiCrit = 60, AntiCritD = 184, PhaDich = 100, VoCu = 200 }, // 矿山守卫 → 矿山守卫
            new MobDef { Id = "jxm_1482", Name = "Thủ vệ kho lương", Look = new Look { Body = "human", Model = "jx2:enemy_175_175_175a:60", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3.64, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 94, CritDmg = 150, AntiCrit = 60, AntiCritD = 184, PhaDich = 100, VoCu = 200 }, // 粮仓守卫 → 粮仓守卫
            new MobDef { Id = "jxm_1480", Name = "Thủ vệ trại ngựa", Look = new Look { Body = "human", Model = "jx2:enemy_175_175_175a:60", Scale = 1.3 }, Hp = 12, Atk = 1.5, Spd = 3.64, Range = 1.3, AtkCd = 1.1, Xp = 14, Aggro = 6, Elem = "vo", Boss = true, CritPt = 94, CritDmg = 150, AntiCrit = 60, AntiCritD = 184, PhaDich = 100, VoCu = 200 }, // 马厩守卫 → 马厩守卫
            new MobDef { Id = "jxm_2449", Name = "Bạch Linh Tự Tăng Nhân", Look = new Look { Body = "human", Model = "jx2:enemy_328_328_328_328:60", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 白灵寺僧人 → 男狐妖
            new MobDef { Id = "jxm_2450", Name = "Hoàng Tộc Phản Quân", Look = new Look { Body = "human", Model = "jx2:enemy_169_169_169b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 皇族叛军 → 龙象法僧
            new MobDef { Id = "jxm_2451", Name = "Hoàng Tộc Tướng Lĩnh", Look = new Look { Body = "human", Model = "jx2:enemy_060_060_060a:80", Scale = 1.38 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 皇族将领 → 猴盾
            new MobDef { Id = "jxm_2447", Name = "Thần Đàn Giáo Chúng", Look = new Look { Body = "human", Model = "jx2:enemy_328_328_328_328:60", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 辰坛教众 → 男狐妖
            new MobDef { Id = "jxm_2448", Name = "Thần Đàn Thuật Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_329_329_329_329:60", Scale = 1.23 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 辰坛术士 → 女狐仙
            new MobDef { Id = "jxm_2452", Name = "Trường Mao Tượng", Look = new Look { Body = "beast", Model = "jx2:enemy_167_167_167a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 长毛象 → 野毛象
            new MobDef { Id = "jxm_2665", Name = "ZM_mohuasongbing", Look = new Look { Body = "human", Model = "jx2:enemy_037_037a_037a:60", Scale = 1 }, Hp = 1.6, Atk = 1.15, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1.6, Aggro = 4.5, Elem = "hoa" }, // 魔化宋兵 → 宋枪兵
            new MobDef { Id = "jxm_2666", Name = "ZM_mohualiaobing", Look = new Look { Body = "human", Model = "jx2:enemy_038_038b_038b:60", Scale = 1.08 }, Hp = 1.6, Atk = 1.15, Spd = 2.6, Range = 1.3, AtkCd = 1.1, Xp = 1.6, Aggro = 4.5, Elem = "tho" }, // 魔化辽兵 → 金刀兵
            new MobDef { Id = "jxm_2440", Name = "Bộ tộc phản loạn", Look = new Look { Body = "human", Model = "jx2:enemy_305_305_305_305:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 叛乱部族 → 西夏勇士
            new MobDef { Id = "jxm_2436", Name = "Nguyệt Đàn Giáo Chúng", Look = new Look { Body = "human", Model = "jx2:enemy_172_172_172b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 月坛教众 → 蚩火护法
            new MobDef { Id = "jxm_2437", Name = "Nguyệt Đàn Thuật Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_172_172_172c:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 月坛术士 → 蚩火大护法
            new MobDef { Id = "jxm_2438", Name = "Thương Ưng", Look = new Look { Body = "human", Model = "jx2:enemy_014_014_014a:60", Scale = 0.77 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 苍鹰 → 突鹰
            new MobDef { Id = "jxm_2435", Name = "Dã nhân", Look = new Look { Body = "human", Model = "jx2:enemy_441_441_441_441:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 野人 → 雪猿
            new MobDef { Id = "jxm_2439", Name = "Mao ngưu cao nguyên", Look = new Look { Body = "beast", Model = "jx2:enemy_165_165_165a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 高原牦牛 → 苗岭野牦牛
            new MobDef { Id = "jxm_2443", Name = "Vệ Thú Phản Quân", Look = new Look { Body = "human", Model = "jx2:enemy_305_305_305b_305:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 卫戍叛军 → 西夏武士
            new MobDef { Id = "jxm_2444", Name = "Vệ Thú Thủ Lĩnh", Look = new Look { Body = "beast", Model = "jx2:enemy_021_021_021a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.2, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 卫戍首领 → 剑客
            new MobDef { Id = "jxm_2441", Name = "Tinh Đàn Giáo Chúng", Look = new Look { Body = "human", Model = "jx2:enemy_320_320_320_320:70", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 星坛教众 → 五行使金
            new MobDef { Id = "jxm_2442", Name = "Tinh Đàn Thuật Sĩ", Look = new Look { Body = "human", Model = "jx2:enemy_030_030_030b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 星坛术士 → 明月使关卡
            new MobDef { Id = "jxm_2445", Name = "Chất Tử Phản Quân", Look = new Look { Body = "human", Model = "jx2:enemy_030_030_030a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 质子叛军 → 明教右护法
            new MobDef { Id = "jxm_2446", Name = "Chất Tử Tướng Lĩnh", Look = new Look { Body = "human", Model = "jx2:enemy_030_030_030b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 质子将领 → 黑袍使者1
            new MobDef { Id = "jxm_2508", Name = "Nhai Thượng Sơn Tặc", Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017e:60", Scale = 1.04 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 崖上山贼 → 山贼
            new MobDef { Id = "jxm_2502", Name = "Nhật đàn hộ pháp", Look = new Look { Body = "human", Model = "jx2:u67735bf6:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 日坛护法 → 红旗刺客
            new MobDef { Id = "jxm_2504", Name = "Tinh Đàn Hộ Pháp", Look = new Look { Body = "human", Model = "jx2:u832849c1:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 星坛护法 → 蓝旗刺客
            new MobDef { Id = "jxm_2503", Name = "Nguyệt Đàn Hộ Pháp", Look = new Look { Body = "human", Model = "jx2:u637a5e07:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 月坛护法 → 黑旗刺客
            new MobDef { Id = "jxm_2507", Name = "Giang Hồ Tiêu Tiểu", Look = new Look { Body = "human", Model = "jx2:enemy_019_019_019b:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 江湖宵小 → 北绿林山大王
            new MobDef { Id = "jxm_2506", Name = "Lưu Vong ác Đồ", Look = new Look { Body = "human", Model = "jx2:enemy_017_017_017e:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 流亡恶徒 → 北绿林山贼
            new MobDef { Id = "jxm_2509", Name = "Hoa Tông Môn Nhân", Look = new Look { Body = "human", Model = "jx2:enemy_131_131_131b:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 花宗门人 → 驭毒阴姬
            new MobDef { Id = "jxm_2505", Name = "Thần Đàn Hộ Pháp", Look = new Look { Body = "human", Model = "jx2:u5bbadb8a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 3.16, Range = 1.3, AtkCd = 1.1, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 辰坛护法 → 白旗刺客
            new MobDef { Id = "jxm_xce9637c5", Name = "Hộ liên nhân Thiên Âm", Look = new Look { Body = "beast", Model = "jx2:enemy_036_036_036a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 天阴护莲人 → 天阴杀手 (gần nghĩa)
            new MobDef { Id = "jxm_x2da9431b", Name = "Đỗ quyên", Look = new Look { Body = "human", Model = "jx2:enemy_ying_ying_ying:10", Scale = 0.62 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 杜鹃 → 小鹰 (gần nghĩa)
            new MobDef { Id = "jxm_xa7cb9d0f", Name = "Thánh đồ kim thân", Look = new Look { Body = "human", Model = "jx2:passby_044_044_044a:60", Scale = 1 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.3, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 金身圣徒 → 明教护法 (gần nghĩa)
            new MobDef { Id = "jxm_x47b7e250", Name = "Cơ quan thú đầu sắt", Look = new Look { Body = "beast", Model = "jx2:enemy_059_059_059a:60", Scale = 1.08 }, Hp = 1, Atk = 1, Spd = 2.84, Range = 1.2, AtkCd = 1.12, Xp = 1, Aggro = 4.5, Elem = "vo" }, // 铁头机关兽 → 机关人1 (gần nghĩa)
        };

        /// <summary>Tên quái tiếng Trung trong NpcSort của map gốc → Id MobDef</summary>
        public static readonly Dictionary<string, string> MOB_BY_NAME = new Dictionary<string, string>
        {
            ["倭国刀客"] = "jxm_100",
            ["倭国海盗"] = "jxm_102",
            ["倭国浪人"] = "jxm_103",
            ["乌蒙勇士"] = "jxm_104",
            ["乌蒙族人"] = "jxm_106",
            ["异族武士"] = "jxm_108",
            ["毒甲虫"] = "jxm_1099",
            ["异族箭手"] = "jxm_110",
            ["毒蜈蚣"] = "jxm_1100",
            ["毒蚊"] = "jxm_1102",
            ["剧毒食人草"] = "jxm_1103",
            ["巨毒蜥"] = "jxm_1104",
            ["蚩火黑教徒"] = "jxm_1105",
            ["蚩火白教徒"] = "jxm_1106",
            ["蚩火赤教徒"] = "jxm_1107",
            ["蚩火使者"] = "jxm_1108",
            ["外族杀手"] = "jxm_111",
            ["蚩火护法"] = "jxm_1110",
            ["夜啼血鸦"] = "jxm_1111",
            ["苗岭巡寨"] = "jxm_1112",
            ["苗岭野牦牛"] = "jxm_1113",
            ["苗岭护印"] = "jxm_1114",
            ["苗岭夫人"] = "jxm_1115",
            ["苗岭土司"] = "jxm_1116",
            ["白头雕"] = "jxm_1117",
            ["子夜虎"] = "jxm_1118",
            ["傀儡毒人"] = "jxm_1119",
            ["外族术士"] = "jxm_112",
            ["蚩火长老"] = "jxm_1120",
            ["蚩火坛主"] = "jxm_1121",
            ["黑猩猩"] = "jxm_1122",
            ["野毛象"] = "jxm_1123",
            ["叛军巡逻"] = "jxm_1124",
            ["叛军卫士"] = "jxm_1125",
            ["千寻武僧"] = "jxm_1127",
            ["千寻法僧"] = "jxm_1128",
            ["摩尼僧"] = "jxm_1129",
            ["陀罗尼僧"] = "jxm_1130",
            ["持刀护卫"] = "jxm_1131",
            ["持矛护卫"] = "jxm_1132",
            ["宋军死士"] = "jxm_115",
            ["宋刀兵"] = "jxm_116",
            ["宋弩兵"] = "jxm_118",
            ["辽枪兵"] = "jxm_120",
            ["辽刀兵"] = "jxm_121",
            ["辽箭兵"] = "jxm_122",
            ["剑邪"] = "jxm_126",
            ["黑风剑客"] = "jxm_127",
            ["剑狂"] = "jxm_129",
            ["枪神"] = "jxm_130",
            ["刀绝"] = "jxm_131",
            ["刀王"] = "jxm_132",
            ["刀侠"] = "jxm_134",
            ["剑煞"] = "jxm_135",
            ["骷髅刀手"] = "jxm_140",
            ["骷髅枪手"] = "jxm_141",
            ["西北壮汉"] = "jxm_1419",
            ["西北烟汉"] = "jxm_1420",
            ["一品堂密使"] = "jxm_1421",
            ["关外高手"] = "jxm_1422",
            ["一品堂暗杀使"] = "jxm_1423",
            ["盗墓人"] = "jxm_1424",
            ["西夏武士"] = "jxm_1425",
            ["西夏勇士"] = "jxm_1426",
            ["药人"] = "jxm_1427",
            ["沙漠行者"] = "jxm_1429",
            ["夺宝人"] = "jxm_1430",
            ["腐尸"] = "jxm_146",
            ["行尸"] = "jxm_147",
            ["回风寨杂兵"] = "jxm_1477",
            ["回风寨精英"] = "jxm_1478",
            ["回风寨队长"] = "jxm_1479",
            ["马厩守卫"] = "jxm_1480",
            ["矿山守卫"] = "jxm_1481",
            ["粮仓守卫"] = "jxm_1482",
            ["伐木场守卫"] = "jxm_1483",
            ["回风寨统领"] = "jxm_1484",
            ["大黄蜂"] = "jxm_15",
            ["玉蜂"] = "jxm_15",
            ["白非"] = "jxm_1535",
            ["紫嫣"] = "jxm_1536",
            ["裂岩螭龙"] = "jxm_154",
            ["灵狐"] = "jxm_156",
            ["赤炼火狐"] = "jxm_157",
            ["雪怪"] = "jxm_158",
            ["毒蜂"] = "jxm_16",
            ["冰怪"] = "jxm_160",
            ["虫怪"] = "jxm_161",
            ["虫怪王"] = "jxm_162",
            ["石人"] = "jxm_164",
            ["狐狸"] = "jxm_17",
            ["火麒麟"] = "jxm_170",
            ["玉麒麟"] = "jxm_171",
            ["东海水族"] = "jxm_173",
            ["东海水族士兵"] = "jxm_174",
            ["怨鬼"] = "jxm_177",
            ["恶鬼"] = "jxm_178",
            ["银狐"] = "jxm_18",
            ["幽魂"] = "jxm_180",
            ["树怪"] = "jxm_182",
            ["机关木人"] = "jxm_185",
            ["机关铜人"] = "jxm_186",
            ["天兵"] = "jxm_187",
            ["饿狼"] = "jxm_19",
            ["冰心女"] = "jxm_191",
            ["血骷髅"] = "jxm_203",
            ["兔子"] = "jxm_208",
            ["毒蜘蛛"] = "jxm_21",
            ["蜘蛛"] = "jxm_21",
            ["野猪"] = "jxm_210",
            ["蓝旗刺客"] = "jxm_2214",
            ["黄旗刺客"] = "jxm_2215",
            ["红旗刺客"] = "jxm_2216",
            ["白旗刺客"] = "jxm_2217",
            ["黑旗刺客"] = "jxm_2218",
            ["凝月仙子"] = "jxm_2259",
            ["凝月使"] = "jxm_2260",
            ["天阴刺客"] = "jxm_2261",
            ["石精"] = "jxm_2262",
            ["狐精"] = "jxm_2263",
            ["凝月仙子头目"] = "jxm_2264",
            ["凝月使头目"] = "jxm_2265",
            ["天阴刺客头目"] = "jxm_2266",
            ["石精头目"] = "jxm_2267",
            ["狐精头目"] = "jxm_2268",
            ["天蝎"] = "jxm_24",
            ["野人"] = "jxm_2435",
            ["月坛教众"] = "jxm_2436",
            ["月坛术士"] = "jxm_2437",
            ["苍鹰"] = "jxm_2438",
            ["高原牦牛"] = "jxm_2439",
            ["叛乱部族"] = "jxm_2440",
            ["星坛教众"] = "jxm_2441",
            ["星坛术士"] = "jxm_2442",
            ["卫戍叛军"] = "jxm_2443",
            ["卫戍首领"] = "jxm_2444",
            ["质子叛军"] = "jxm_2445",
            ["质子将领"] = "jxm_2446",
            ["辰坛教众"] = "jxm_2447",
            ["辰坛术士"] = "jxm_2448",
            ["白灵寺僧人"] = "jxm_2449",
            ["皇族叛军"] = "jxm_2450",
            ["皇族将领"] = "jxm_2451",
            ["长毛象"] = "jxm_2452",
            ["日坛护法"] = "jxm_2502",
            ["月坛护法"] = "jxm_2503",
            ["星坛护法"] = "jxm_2504",
            ["辰坛护法"] = "jxm_2505",
            ["流亡恶徒"] = "jxm_2506",
            ["江湖宵小"] = "jxm_2507",
            ["崖上山贼"] = "jxm_2508",
            ["花宗门人"] = "jxm_2509",
            ["铁甲虫"] = "jxm_26",
            ["魔化宋兵"] = "jxm_2665",
            ["魔化辽兵"] = "jxm_2666",
            ["金甲虫"] = "jxm_27",
            ["老虎"] = "jxm_28",
            ["灰熊"] = "jxm_30",
            ["江湖混混"] = "jxm_3075",
            ["蜀山巨猿"] = "jxm_3076",
            ["天阴教杀手"] = "jxm_3077",
            ["天阴教密探"] = "jxm_3078",
            ["江湖混混头目"] = "jxm_3079",
            ["蜀山巨猿头目"] = "jxm_3080",
            ["天阴教杀手头目"] = "jxm_3081",
            ["天阴教密探头目"] = "jxm_3082",
            ["毒蟾蜍"] = "jxm_32",
            ["野兔"] = "jxm_328",
            ["灰兔"] = "jxm_329",
            ["月亮兔"] = "jxm_330",
            ["小土狼"] = "jxm_331",
            ["小青狼"] = "jxm_332",
            ["幼狼王"] = "jxm_333",
            ["小野猪"] = "jxm_334",
            ["野猪王"] = "jxm_335",
            ["女剑客"] = "jxm_336",
            ["女剑豪"] = "jxm_338",
            ["剑仙子"] = "jxm_339",
            ["笛仙子"] = "jxm_340",
            ["箫仙子"] = "jxm_341",
            ["琵琶仙子"] = "jxm_342",
            ["琴仙子"] = "jxm_343",
            ["伞仙子"] = "jxm_344",
            ["马猴"] = "jxm_345",
            ["苍猿"] = "jxm_346",
            ["小红刀鬼"] = "jxm_347",
            ["小红叉鬼"] = "jxm_348",
            ["吸血蝙蝠"] = "jxm_35",
            ["蓝飞爪鬼"] = "jxm_352",
            ["游魂"] = "jxm_353",
            ["冤魂"] = "jxm_354",
            ["孽魂"] = "jxm_355",
            ["持戈兵马俑"] = "jxm_358",
            ["持剑兵马佣"] = "jxm_359",
            ["持弓兵马俑"] = "jxm_360",
            ["空手兵马佣"] = "jxm_361",
            ["幻武刀者"] = "jxm_362",
            ["幻武剑者"] = "jxm_363",
            ["幻武枪者"] = "jxm_364",
            ["持弓猎户"] = "jxm_366",
            ["持叉猎户"] = "jxm_367",
            ["李逵"] = "jxm_368",
            ["山贼头目"] = "jxm_373",
            ["黄虎王"] = "jxm_378",
            ["食人鳄"] = "jxm_38",
            ["矮汉"] = "jxm_381",
            ["泼妇河东狮"] = "jxm_385",
            ["王小波"] = "jxm_388",
            ["海鳄"] = "jxm_39",
            ["吴越老祖"] = "jxm_391",
            ["夜叉鸦"] = "jxm_392",
            ["鬼将军"] = "jxm_393",
            ["木人"] = "jxm_394",
            ["铜人"] = "jxm_395",
            ["恶吏"] = "jxm_396",
            ["捕快"] = "jxm_397",
            ["密探"] = "jxm_398",
            ["剑魂"] = "jxm_399",
            ["乌蒙部少女"] = "jxm_404",
            ["荒漠刀客"] = "jxm_406",
            ["白雕"] = "jxm_41",
            ["眼镜蛇"] = "jxm_42",
            ["黑鸦"] = "jxm_44",
            ["流氓"] = "jxm_46",
            ["无赖"] = "jxm_48",
            ["山贼"] = "jxm_50",
            ["箱子"] = "jxm_500",
            ["暮雪剑客"] = "jxm_513",
            ["暮雪枪客"] = "jxm_514",
            ["梁山路匪"] = "jxm_515",
            ["草药"] = "jxm_517",
            ["被符咒定住的腐尸"] = "jxm_522",
            ["官差"] = "jxm_523",
            ["官兵"] = "jxm_524",
            ["王伦"] = "jxm_525",
            ["高逑"] = "jxm_528",
            ["宋河"] = "jxm_529",
            ["李鬼"] = "jxm_530",
            ["夏无离"] = "jxm_531",
            ["信使"] = "jxm_533",
            ["草寇"] = "jxm_56",
            ["莽寇"] = "jxm_57",
            ["山寨小头目"] = "jxm_59",
            ["流寇"] = "jxm_59",
            ["小偷"] = "jxm_61",
            ["梁山眼线"] = "jxm_61",
            ["梁山暗贼"] = "jxm_63",
            ["飞贼"] = "jxm_63",
            ["剑客"] = "jxm_64",
            ["刀客"] = "jxm_67",
            ["荡刀客"] = "jxm_69",
            ["蚩火刀客"] = "jxm_706",
            ["天阴武士"] = "jxm_707",
            ["天阴箭手"] = "jxm_708",
            ["天阴杀手"] = "jxm_709",
            ["名枪客"] = "jxm_71",
            ["蚩火教徒"] = "jxm_711",
            ["蚩火教高手"] = "jxm_712",
            ["九尾银狐"] = "jxm_720",
            ["西夏咒师"] = "jxm_728",
            ["天杀"] = "jxm_73",
            ["地杀"] = "jxm_74",
            ["百日箭"] = "jxm_78",
            ["千里镖"] = "jxm_79",
            ["武松"] = "jxm_80",
            ["鲁智深"] = "jxm_83",
            ["邪僧"] = "jxm_85",
            ["波斯妖姬"] = "jxm_86",
            ["西域悍妇"] = "jxm_89",
            ["暗日使"] = "jxm_90",
            ["明月使"] = "jxm_91",
            ["明教奸细"] = "jxm_94",
            ["明教叛徒"] = "jxm_95",
            ["杜鹃"] = "jxm_x2da9431b",
            ["铁头机关兽"] = "jxm_x47b7e250",
            ["金身圣徒"] = "jxm_xa7cb9d0f",
            ["天阴护莲人"] = "jxm_xce9637c5",
            ["千年树人"] = "jxm_xd9bed232",
            ["血蝠"] = "jxm_xf074a875",
        };

        /// <summary>Quái của từng map gốc (id map JX2) theo NpcSort, giữ thứ tự trong tệp ini; mẫu và cấp theo server (Tools/Jx2Gen/gen_npcs.py)</summary>
        public static readonly Dictionary<int, Jx2Sort[]> SORTS = new Dictionary<int, Jx2Sort[]>
        {
            [101] = new[] { new Jx2Sort { Src = "天兵", Mob = "jxm_187", Lo = 1, Hi = 5, Number = 40, Lvl = 96 }, new Jx2Sort { Src = "海鳄", Mob = "jxm_39", Lo = 8, Hi = 10, Number = 50, Lvl = 92 } },
            [102] = new[] { new Jx2Sort { Src = "毒蜂", Mob = "jxm_16", Lo = 1, Hi = 5, Number = 80, Lvl = 64 }, new Jx2Sort { Src = "金甲虫", Mob = "jxm_27", Lo = 8, Hi = 10, Number = 90, Lvl = 68 } },
            [103] = new[] { new Jx2Sort { Src = "东海水族", Mob = "jxm_173", Lo = 1, Hi = 5, Number = 120, Lvl = 40 }, new Jx2Sort { Src = "东海水族士兵", Mob = "jxm_174", Lo = 8, Hi = 10, Number = 115, Lvl = 42 } },
            [104] = new[] { new Jx2Sort { Src = "倭国浪人", Mob = "jxm_103", Lo = 1, Hi = 5, Number = 40, Lvl = 62 }, new Jx2Sort { Src = "倭国海盗", Mob = "jxm_102", Lo = 8, Hi = 10, Number = 50, Lvl = 66 } },
            [105] = new[] { new Jx2Sort { Src = "野兔", Mob = "jxm_328", Lo = 1, Hi = 5, Number = 55, Lvl = 2 }, new Jx2Sort { Src = "灰兔", Mob = "jxm_329", Lo = 8, Hi = 10, Number = 70, Lvl = 5 }, new Jx2Sort { Src = "月亮兔", Mob = "jxm_330", Lo = 8, Hi = 10, Number = 1, Lvl = 10 }, new Jx2Sort { Src = "无赖", Mob = "jxm_48", Lo = 20, Hi = 20, Number = 55, Lvl = 9 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 20, Hi = 20, Number = 50, Lvl = 20 } },
            [106] = new[] { new Jx2Sort { Src = "狐狸", Mob = "jxm_17", Lo = 1, Hi = 5, Number = 80, Lvl = 20 }, new Jx2Sort { Src = "草寇", Mob = "jxm_56", Lo = 8, Hi = 10, Number = 70, Lvl = 26 }, new Jx2Sort { Src = "白雕", Mob = "jxm_41", Lo = 8, Hi = 10, Number = 40, Lvl = 30 } },
            [107] = new[] { new Jx2Sort { Src = "苍猿", Mob = "jxm_346", Lo = 1, Hi = 5, Number = 100, Lvl = 40 }, new Jx2Sort { Src = "银狐", Mob = "jxm_18", Lo = 8, Hi = 10, Number = 105, Lvl = 41 } },
            [108] = new[] { new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 1, Hi = 5, Number = 60, Lvl = 8 }, new Jx2Sort { Src = "铁甲虫", Mob = "jxm_26", Lo = 8, Hi = 10, Number = 50, Lvl = 10 }, new Jx2Sort { Src = "小土狼", Mob = "jxm_331", Lo = 8, Hi = 10, Number = 35, Lvl = 10 }, new Jx2Sort { Src = "小青狼", Mob = "jxm_332", Lo = 20, Hi = 20, Number = 30, Lvl = 12 } },
            [109] = new[] { new Jx2Sort { Src = "倭国刀客", Mob = "jxm_100", Lo = 1, Hi = 5, Number = 280, Lvl = 75 } },
            [110] = new[] { new Jx2Sort { Src = "蚩火教高手", Mob = "jxm_712", Lo = 1, Hi = 5, Number = 280, Lvl = 80 } },
            [111] = new[] { new Jx2Sort { Src = "天阴武士", Mob = "jxm_707", Lo = 1, Hi = 5, Number = 110, Lvl = 36 }, new Jx2Sort { Src = "天阴箭手", Mob = "jxm_708", Lo = 8, Hi = 10, Number = 80, Lvl = 32 }, new Jx2Sort { Src = "天阴杀手", Mob = "jxm_709", Lo = 8, Hi = 10, Number = 1, Lvl = 0 } },
            [112] = new[] { new Jx2Sort { Src = "枪神", Mob = "jxm_130", Lo = 1, Hi = 5, Number = 200, Lvl = 40 } },
            [113] = new[] { new Jx2Sort { Src = "蚩火教徒", Mob = "jxm_711", Lo = 1, Hi = 5, Number = 120, Lvl = 44 } },
            [114] = new[] { new Jx2Sort { Src = "琵琶仙子", Mob = "jxm_342", Lo = 1, Hi = 5, Number = 90, Lvl = 82 }, new Jx2Sort { Src = "箫仙子", Mob = "jxm_341", Lo = 8, Hi = 10, Number = 70, Lvl = 78 } },
            [115] = new[] { new Jx2Sort { Src = "伞仙子", Mob = "jxm_344", Lo = 1, Hi = 5, Number = 80, Lvl = 84 }, new Jx2Sort { Src = "琴仙子", Mob = "jxm_343", Lo = 8, Hi = 10, Number = 80, Lvl = 85 } },
            [116] = new[] { new Jx2Sort { Src = "笛仙子", Mob = "jxm_340", Lo = 1, Hi = 5, Number = 35, Lvl = 86 }, new Jx2Sort { Src = "剑仙子", Mob = "jxm_339", Lo = 8, Hi = 10, Number = 50, Lvl = 88 } },
            [117] = new[] { new Jx2Sort { Src = "天兵", Mob = "jxm_187", Lo = 1, Hi = 5, Number = 40, Lvl = 96 }, new Jx2Sort { Src = "海鳄", Mob = "jxm_39", Lo = 8, Hi = 10, Number = 50, Lvl = 92 } },
            [118] = new[] { new Jx2Sort { Src = "白非", Mob = "jxm_1535", Lo = 15, Hi = 15, Number = 150, Lvl = 90 }, new Jx2Sort { Src = "紫嫣", Mob = "jxm_1536", Lo = 20, Hi = 20, Number = 150, Lvl = 94 } },
            [151] = new[] { new Jx2Sort { Src = "毒蟾蜍", Mob = "jxm_32", Lo = 1, Hi = 5, Number = 50, Lvl = 35 }, new Jx2Sort { Src = "食人鳄", Mob = "jxm_38", Lo = 8, Hi = 10, Number = 60, Lvl = 33 }, new Jx2Sort { Src = "天蝎", Mob = "jxm_24", Lo = 8, Hi = 10, Number = 50, Lvl = 37 }, new Jx2Sort { Src = "蚩火刀客", Mob = "jxm_706", Lo = 20, Hi = 20, Number = 40, Lvl = 40 } },
            [201] = new[] { new Jx2Sort { Src = "野兔", Mob = "jxm_328", Lo = 15, Hi = 15, Number = 80, Lvl = 2 }, new Jx2Sort { Src = "灰兔", Mob = "jxm_329", Lo = 20, Hi = 20, Number = 120, Lvl = 5 }, new Jx2Sort { Src = "月亮兔", Mob = "jxm_330", Lo = 20, Hi = 20, Number = 1, Lvl = 10 }, new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 20, Hi = 20, Number = 50, Lvl = 8 }, new Jx2Sort { Src = "无赖", Mob = "jxm_48", Lo = 20, Hi = 20, Number = 50, Lvl = 9 }, new Jx2Sort { Src = "箱子", Mob = "jxm_500", Lo = 20, Hi = 20, Number = 0, Lvl = 0 }, new Jx2Sort { Src = "草药", Mob = "jxm_517", Lo = 20, Hi = 20, Number = 0, Lvl = 1 } },
            [202] = new[] { new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 12, Hi = 12, Number = 110, Lvl = 20 }, new Jx2Sort { Src = "大黄蜂", Mob = "jxm_15", Lo = 15, Hi = 15, Number = 60, Lvl = 7 }, new Jx2Sort { Src = "铁甲虫", Mob = "jxm_26", Lo = 18, Hi = 18, Number = 80, Lvl = 10 }, new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 20, Hi = 20, Number = 40, Lvl = 8 }, new Jx2Sort { Src = "恶吏", Mob = "jxm_396", Lo = 30, Hi = 30, Number = 20, Lvl = 34 } },
            [203] = new[] { new Jx2Sort { Src = "野兔", Mob = "jxm_328", Lo = 15, Hi = 15, Number = 45, Lvl = 2 }, new Jx2Sort { Src = "灰兔", Mob = "jxm_329", Lo = 20, Hi = 20, Number = 80, Lvl = 5 }, new Jx2Sort { Src = "月亮兔", Mob = "jxm_330", Lo = 20, Hi = 20, Number = 1, Lvl = 10 }, new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 20, Hi = 20, Number = 40, Lvl = 8 }, new Jx2Sort { Src = "无赖", Mob = "jxm_48", Lo = 20, Hi = 20, Number = 40, Lvl = 9 }, new Jx2Sort { Src = "箱子", Mob = "jxm_500", Lo = 20, Hi = 20, Number = 0, Lvl = 0 }, new Jx2Sort { Src = "草药", Mob = "jxm_517", Lo = 20, Hi = 20, Number = 0, Lvl = 1 } },
            [204] = new[] { new Jx2Sort { Src = "老虎", Mob = "jxm_28", Lo = 20, Hi = 20, Number = 150, Lvl = 24 }, new Jx2Sort { Src = "黄虎王", Mob = "jxm_378", Lo = 40, Hi = 40, Number = 1, Lvl = 45 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 40, Hi = 40, Number = 300, Lvl = 20 } },
            [205] = new[] { new Jx2Sort { Src = "野兔", Mob = "jxm_328", Lo = 15, Hi = 15, Number = 85, Lvl = 2 }, new Jx2Sort { Src = "灰兔", Mob = "jxm_329", Lo = 20, Hi = 20, Number = 110, Lvl = 5 }, new Jx2Sort { Src = "月亮兔", Mob = "jxm_330", Lo = 20, Hi = 20, Number = 1, Lvl = 10 }, new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 20, Hi = 20, Number = 60, Lvl = 8 }, new Jx2Sort { Src = "无赖", Mob = "jxm_48", Lo = 20, Hi = 20, Number = 55, Lvl = 9 }, new Jx2Sort { Src = "箱子", Mob = "jxm_500", Lo = 20, Hi = 20, Number = 0, Lvl = 0 }, new Jx2Sort { Src = "小土狼", Mob = "jxm_331", Lo = 20, Hi = 20, Number = 35, Lvl = 10 } },
            [207] = new[] { new Jx2Sort { Src = "饿狼", Mob = "jxm_19", Lo = 30, Hi = 30, Number = 140, Lvl = 30 }, new Jx2Sort { Src = "老虎", Mob = "jxm_28", Lo = 30, Hi = 30, Number = 70, Lvl = 24 }, new Jx2Sort { Src = "黄虎王", Mob = "jxm_378", Lo = 40, Hi = 40, Number = 1, Lvl = 45 }, new Jx2Sort { Src = "持叉猎户", Mob = "jxm_367", Lo = 40, Hi = 40, Number = 15, Lvl = 47 }, new Jx2Sort { Src = "鲁智深", Mob = "jxm_83", Lo = 40, Hi = 40, Number = 0, Lvl = 60 }, new Jx2Sort { Src = "持弓猎户", Mob = "jxm_366", Lo = 40, Hi = 40, Number = 10, Lvl = 41 } },
            [208] = new[] { new Jx2Sort { Src = "宋刀兵", Mob = "jxm_116", Lo = 40, Hi = 40, Number = 20, Lvl = 44 }, new Jx2Sort { Src = "宋军死士", Mob = "jxm_115", Lo = 40, Hi = 40, Number = 10, Lvl = 45 }, new Jx2Sort { Src = "山贼", Mob = "jxm_50", Lo = 30, Hi = 30, Number = 100, Lvl = 35 }, new Jx2Sort { Src = "荡刀客", Mob = "jxm_69", Lo = 40, Hi = 40, Number = 50, Lvl = 47 }, new Jx2Sort { Src = "武松", Mob = "jxm_80", Lo = 60, Hi = 60, Number = 0, Lvl = 60 }, new Jx2Sort { Src = "密探", Mob = "jxm_398", Lo = 60, Hi = 60, Number = 10, Lvl = 46 }, new Jx2Sort { Src = "官兵", Mob = "jxm_524", Lo = 60, Hi = 60, Number = 5, Lvl = 30 }, new Jx2Sort { Src = "高逑", Mob = "jxm_528", Lo = 60, Hi = 60, Number = 1, Lvl = 40 }, new Jx2Sort { Src = "宋河", Mob = "jxm_529", Lo = 60, Hi = 60, Number = 1, Lvl = 40 }, new Jx2Sort { Src = "李鬼", Mob = "jxm_530", Lo = 60, Hi = 60, Number = 1, Lvl = 40 } },
            [209] = new[] { new Jx2Sort { Src = "小偷", Mob = "jxm_61", Lo = 15, Hi = 15, Number = 120, Lvl = 18 }, new Jx2Sort { Src = "飞贼", Mob = "jxm_63", Lo = 20, Hi = 20, Number = 120, Lvl = 22 }, new Jx2Sort { Src = "小青狼", Mob = "jxm_332", Lo = 20, Hi = 20, Number = 80, Lvl = 12 }, new Jx2Sort { Src = "小土狼", Mob = "jxm_331", Lo = 20, Hi = 20, Number = 100, Lvl = 10 }, new Jx2Sort { Src = "幼狼王", Mob = "jxm_333", Lo = 20, Hi = 20, Number = 1, Lvl = 25 } },
            [210] = new[] { new Jx2Sort { Src = "恶吏", Mob = "jxm_396", Lo = 1, Hi = 10, Number = 50, Lvl = 34 }, new Jx2Sort { Src = "捕快", Mob = "jxm_397", Lo = 10, Hi = 20, Number = 90, Lvl = 43 } },
            [211] = new[] { new Jx2Sort { Src = "恶吏", Mob = "jxm_396", Lo = 1, Hi = 10, Number = 25, Lvl = 34 }, new Jx2Sort { Src = "矮汉", Mob = "jxm_381", Lo = 20, Hi = 30, Number = 110, Lvl = 30 }, new Jx2Sort { Src = "泼妇河东狮", Mob = "jxm_385", Lo = 20, Hi = 30, Number = 115, Lvl = 34 } },
            [212] = new[] { new Jx2Sort { Src = "玉麒麟", Mob = "jxm_171", Lo = 1, Hi = 10, Number = 0, Lvl = 50 }, new Jx2Sort { Src = "刀王", Mob = "jxm_132", Lo = 10, Hi = 20, Number = 70, Lvl = 39 }, new Jx2Sort { Src = "吸血蝙蝠", Mob = "jxm_35", Lo = 20, Hi = 30, Number = 50, Lvl = 36 } },
            [213] = new[] { new Jx2Sort { Src = "木人", Mob = "jxm_394", Lo = 1, Hi = 10, Number = 165, Lvl = 33 }, new Jx2Sort { Src = "机关木人", Mob = "jxm_185", Lo = 10, Hi = 20, Number = 12, Lvl = 46 } },
            [214] = new[] { new Jx2Sort { Src = "铜人", Mob = "jxm_395", Lo = 1, Hi = 10, Number = 68, Lvl = 38 }, new Jx2Sort { Src = "机关铜人", Mob = "jxm_186", Lo = 10, Hi = 20, Number = 12, Lvl = 51 } },
            [215] = new[] { new Jx2Sort { Src = "莽寇", Mob = "jxm_57", Lo = 15, Hi = 15, Number = 115, Lvl = 55 }, new Jx2Sort { Src = "黑风剑客", Mob = "jxm_127", Lo = 20, Hi = 20, Number = 100, Lvl = 56 }, new Jx2Sort { Src = "山寨小头目", Mob = "jxm_59", Lo = 20, Hi = 20, Number = 20, Lvl = 59 }, new Jx2Sort { Src = "李逵", Mob = "jxm_368", Lo = 20, Hi = 20, Number = 0, Lvl = 70 } },
            [216] = new[] { new Jx2Sort { Src = "饿狼", Mob = "jxm_19", Lo = 1, Hi = 10, Number = 110, Lvl = 30 }, new Jx2Sort { Src = "蜘蛛", Mob = "jxm_21", Lo = 10, Hi = 20, Number = 111, Lvl = 32 }, new Jx2Sort { Src = "眼镜蛇", Mob = "jxm_42", Lo = 20, Hi = 30, Number = 32, Lvl = 37 } },
            [217] = new[] { new Jx2Sort { Src = "梁山眼线", Mob = "jxm_61", Lo = 10, Hi = 20, Number = 50, Lvl = 18 }, new Jx2Sort { Src = "梁山暗贼", Mob = "jxm_63", Lo = 10, Hi = 20, Number = 150, Lvl = 22 }, new Jx2Sort { Src = "梁山路匪", Mob = "jxm_515", Lo = 10, Hi = 20, Number = 100, Lvl = 25 }, new Jx2Sort { Src = "王伦", Mob = "jxm_525", Lo = 10, Hi = 20, Number = 1, Lvl = 40 }, new Jx2Sort { Src = "官差", Mob = "jxm_523", Lo = 10, Hi = 20, Number = 4, Lvl = 30 } },
            [218] = new[] { new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 10, Lvl = 20 } },
            [219] = new[] { new Jx2Sort { Src = "小土狼", Mob = "jxm_331", Lo = 1, Hi = 10, Number = 600, Lvl = 10 }, new Jx2Sort { Src = "小青狼", Mob = "jxm_332", Lo = 10, Hi = 20, Number = 400, Lvl = 12 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 200, Lvl = 20 } },
            [301] = new[] { new Jx2Sort { Src = "野兔", Mob = "jxm_328", Lo = 1, Hi = 10, Number = 160, Lvl = 2 }, new Jx2Sort { Src = "灰兔", Mob = "jxm_329", Lo = 10, Hi = 15, Number = 100, Lvl = 5 }, new Jx2Sort { Src = "月亮兔", Mob = "jxm_330", Lo = 10, Hi = 15, Number = 1, Lvl = 10 }, new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 10, Hi = 15, Number = 40, Lvl = 8 }, new Jx2Sort { Src = "无赖", Mob = "jxm_48", Lo = 15, Hi = 20, Number = 40, Lvl = 9 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 15, Hi = 20, Number = 80, Lvl = 20 }, new Jx2Sort { Src = "野猪王", Mob = "jxm_335", Lo = 15, Hi = 20, Number = 1, Lvl = 35 } },
            [302] = new[] { new Jx2Sort { Src = "黑鸦", Mob = "jxm_44", Lo = 30, Hi = 40, Number = 150, Lvl = 31 }, new Jx2Sort { Src = "剑邪", Mob = "jxm_126", Lo = 40, Hi = 50, Number = 40, Lvl = 50 }, new Jx2Sort { Src = "夜叉鸦", Mob = "jxm_392", Lo = 50, Hi = 60, Number = 0, Lvl = 70 } },
            [303] = new[] { new Jx2Sort { Src = "马猴", Mob = "jxm_345", Lo = 20, Hi = 20, Number = 120, Lvl = 18 }, new Jx2Sort { Src = "女剑客", Mob = "jxm_336", Lo = 25, Hi = 25, Number = 60, Lvl = 25 }, new Jx2Sort { Src = "铁甲虫", Mob = "jxm_26", Lo = 25, Hi = 25, Number = 200, Lvl = 10 }, new Jx2Sort { Src = "大黄蜂", Mob = "jxm_15", Lo = 25, Hi = 25, Number = 80, Lvl = 7 } },
            [304] = new[] { new Jx2Sort { Src = "野兔", Mob = "jxm_328", Lo = 1, Hi = 1, Number = 180, Lvl = 2 }, new Jx2Sort { Src = "灰兔", Mob = "jxm_329", Lo = 5, Hi = 5, Number = 110, Lvl = 5 }, new Jx2Sort { Src = "月亮兔", Mob = "jxm_330", Lo = 10, Hi = 10, Number = 1, Lvl = 10 }, new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 12, Hi = 12, Number = 40, Lvl = 8 }, new Jx2Sort { Src = "无赖", Mob = "jxm_48", Lo = 18, Hi = 18, Number = 40, Lvl = 9 }, new Jx2Sort { Src = "小青狼", Mob = "jxm_332", Lo = 18, Hi = 18, Number = 50, Lvl = 12 }, new Jx2Sort { Src = "小土狼", Mob = "jxm_331", Lo = 18, Hi = 18, Number = 25, Lvl = 10 }, new Jx2Sort { Src = "幼狼王", Mob = "jxm_333", Lo = 18, Hi = 18, Number = 1, Lvl = 25 }, new Jx2Sort { Src = "被符咒定住的腐尸", Mob = "jxm_522", Lo = 18, Hi = 18, Number = 1, Lvl = 0 } },
            [305] = new[] { new Jx2Sort { Src = "百日箭", Mob = "jxm_78", Lo = 15, Hi = 15, Number = 120, Lvl = 15 }, new Jx2Sort { Src = "眼镜蛇", Mob = "jxm_42", Lo = 20, Hi = 20, Number = 85, Lvl = 37 }, new Jx2Sort { Src = "小土狼", Mob = "jxm_331", Lo = 20, Hi = 20, Number = 150, Lvl = 10 }, new Jx2Sort { Src = "小青狼", Mob = "jxm_332", Lo = 20, Hi = 20, Number = 150, Lvl = 12 }, new Jx2Sort { Src = "幼狼王", Mob = "jxm_333", Lo = 20, Hi = 20, Number = 1, Lvl = 25 } },
            [306] = new[] { new Jx2Sort { Src = "黑鸦", Mob = "jxm_44", Lo = 25, Hi = 30, Number = 20, Lvl = 31 }, new Jx2Sort { Src = "腐尸", Mob = "jxm_146", Lo = 25, Hi = 30, Number = 90, Lvl = 25 }, new Jx2Sort { Src = "行尸", Mob = "jxm_147", Lo = 30, Hi = 35, Number = 65, Lvl = 28 }, new Jx2Sort { Src = "幽魂", Mob = "jxm_180", Lo = 40, Hi = 45, Number = 30, Lvl = 34 } },
            [307] = new[] { new Jx2Sort { Src = "小红刀鬼", Mob = "jxm_347", Lo = 50, Hi = 50, Number = 70, Lvl = 53 }, new Jx2Sort { Src = "小红叉鬼", Mob = "jxm_348", Lo = 50, Hi = 50, Number = 80, Lvl = 54 }, new Jx2Sort { Src = "蓝飞爪鬼", Mob = "jxm_352", Lo = 60, Hi = 60, Number = 55, Lvl = 64 }, new Jx2Sort { Src = "怨鬼", Mob = "jxm_177", Lo = 40, Hi = 40, Number = 55, Lvl = 66 }, new Jx2Sort { Src = "恶鬼", Mob = "jxm_178", Lo = 50, Hi = 50, Number = 50, Lvl = 68 }, new Jx2Sort { Src = "鬼将军", Mob = "jxm_393", Lo = 50, Hi = 50, Number = 0, Lvl = 70 } },
            [308] = new[] { new Jx2Sort { Src = "野兔", Mob = "jxm_328", Lo = 10, Hi = 15, Number = 140, Lvl = 2 }, new Jx2Sort { Src = "灰兔", Mob = "jxm_329", Lo = 15, Hi = 20, Number = 110, Lvl = 5 }, new Jx2Sort { Src = "月亮兔", Mob = "jxm_330", Lo = 15, Hi = 20, Number = 1, Lvl = 10 }, new Jx2Sort { Src = "流氓", Mob = "jxm_46", Lo = 15, Hi = 20, Number = 40, Lvl = 8 }, new Jx2Sort { Src = "无赖", Mob = "jxm_48", Lo = 20, Hi = 30, Number = 40, Lvl = 9 } },
            [309] = new[] { new Jx2Sort { Src = "刀绝", Mob = "jxm_131", Lo = 40, Hi = 40, Number = 70, Lvl = 37 }, new Jx2Sort { Src = "剑狂", Mob = "jxm_129", Lo = 35, Hi = 35, Number = 70, Lvl = 38 }, new Jx2Sort { Src = "信使", Mob = "jxm_533", Lo = 35, Hi = 35, Number = 1, Lvl = 40 } },
            [310] = new[] { new Jx2Sort { Src = "宋刀兵", Mob = "jxm_116", Lo = 40, Hi = 40, Number = 60, Lvl = 44 }, new Jx2Sort { Src = "宋军死士", Mob = "jxm_115", Lo = 40, Hi = 40, Number = 40, Lvl = 45 }, new Jx2Sort { Src = "小野猪", Mob = "jxm_334", Lo = 12, Hi = 12, Number = 40, Lvl = 14 }, new Jx2Sort { Src = "刀客", Mob = "jxm_67", Lo = 30, Hi = 30, Number = 25, Lvl = 39 }, new Jx2Sort { Src = "荒漠刀客", Mob = "jxm_406", Lo = 40, Hi = 40, Number = 5, Lvl = 49 } },
            [311] = new[] { new Jx2Sort { Src = "辽刀兵", Mob = "jxm_121", Lo = 12, Hi = 12, Number = 60, Lvl = 43 }, new Jx2Sort { Src = "辽枪兵", Mob = "jxm_120", Lo = 20, Hi = 25, Number = 70, Lvl = 46 }, new Jx2Sort { Src = "辽箭兵", Mob = "jxm_122", Lo = 25, Hi = 30, Number = 50, Lvl = 42 }, new Jx2Sort { Src = "邪僧", Mob = "jxm_85", Lo = 35, Hi = 40, Number = 80, Lvl = 45 }, new Jx2Sort { Src = "西夏咒师", Mob = "jxm_728", Lo = 35, Hi = 40, Number = 3, Lvl = 45 } },
            [312] = new[] { new Jx2Sort { Src = "剑客", Mob = "jxm_64", Lo = 20, Hi = 20, Number = 200, Lvl = 20 }, new Jx2Sort { Src = "刀侠", Mob = "jxm_134", Lo = 30, Hi = 30, Number = 120, Lvl = 22 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 30, Hi = 30, Number = 400, Lvl = 20 }, new Jx2Sort { Src = "野猪王", Mob = "jxm_335", Lo = 30, Hi = 30, Number = 1, Lvl = 35 }, new Jx2Sort { Src = "流寇", Mob = "jxm_59", Lo = 30, Hi = 30, Number = 1, Lvl = 59 } },
            [313] = new[] { new Jx2Sort { Src = "虫怪", Mob = "jxm_161", Lo = 1, Hi = 10, Number = 155, Lvl = 55 }, new Jx2Sort { Src = "树怪", Mob = "jxm_182", Lo = 10, Hi = 20, Number = 35, Lvl = 50 } },
            [314] = new[] { new Jx2Sort { Src = "虫怪王", Mob = "jxm_162", Lo = 1, Hi = 10, Number = 120, Lvl = 61 }, new Jx2Sort { Src = "石人", Mob = "jxm_164", Lo = 10, Hi = 20, Number = 96, Lvl = 69 }, new Jx2Sort { Src = "火麒麟", Mob = "jxm_170", Lo = 10, Hi = 20, Number = 24, Lvl = 70 }, new Jx2Sort { Src = "吴越老祖", Mob = "jxm_391", Lo = 10, Hi = 20, Number = 1, Lvl = 90 } },
            [315] = new[] { new Jx2Sort { Src = "雪怪", Mob = "jxm_158", Lo = 1, Hi = 10, Number = 130, Lvl = 29 }, new Jx2Sort { Src = "灵狐", Mob = "jxm_156", Lo = 10, Hi = 20, Number = 50, Lvl = 35 } },
            [316] = new[] { new Jx2Sort { Src = "冰怪", Mob = "jxm_160", Lo = 1, Hi = 10, Number = 150, Lvl = 46 }, new Jx2Sort { Src = "冰心女", Mob = "jxm_191", Lo = 10, Hi = 20, Number = 55, Lvl = 69 } },
            [317] = new[] { new Jx2Sort { Src = "女剑客", Mob = "jxm_336", Lo = 1, Hi = 10, Number = 165, Lvl = 25 }, new Jx2Sort { Src = "千里镖", Mob = "jxm_79", Lo = 10, Hi = 20, Number = 60, Lvl = 38 } },
            [318] = new[] { new Jx2Sort { Src = "地杀", Mob = "jxm_74", Lo = 1, Hi = 10, Number = 156, Lvl = 40 }, new Jx2Sort { Src = "天杀", Mob = "jxm_73", Lo = 10, Hi = 20, Number = 111, Lvl = 45 } },
            [319] = new[] { new Jx2Sort { Src = "骷髅刀手", Mob = "jxm_140", Lo = 1, Hi = 10, Number = 140, Lvl = 44 }, new Jx2Sort { Src = "骷髅枪手", Mob = "jxm_141", Lo = 10, Hi = 20, Number = 100, Lvl = 44 } },
            [320] = new[] { new Jx2Sort { Src = "游魂", Mob = "jxm_353", Lo = 1, Hi = 10, Number = 155, Lvl = 45 }, new Jx2Sort { Src = "冤魂", Mob = "jxm_354", Lo = 10, Hi = 20, Number = 105, Lvl = 47 }, new Jx2Sort { Src = "孽魂", Mob = "jxm_355", Lo = 10, Hi = 20, Number = 0, Lvl = 0 } },
            [321] = new[] { new Jx2Sort { Src = "幻武刀者", Mob = "jxm_362", Lo = 1, Hi = 10, Number = 200, Lvl = 40 }, new Jx2Sort { Src = "幻武剑者", Mob = "jxm_363", Lo = 10, Hi = 20, Number = 100, Lvl = 49 }, new Jx2Sort { Src = "幻武枪者", Mob = "jxm_364", Lo = 10, Hi = 20, Number = 1, Lvl = 0 } },
            [322] = new[] { new Jx2Sort { Src = "流寇", Mob = "jxm_59", Lo = 1, Hi = 10, Number = 280, Lvl = 59 }, new Jx2Sort { Src = "山贼头目", Mob = "jxm_373", Lo = 10, Hi = 20, Number = 1, Lvl = 0 } },
            [323] = new[] { new Jx2Sort { Src = "灰熊", Mob = "jxm_30", Lo = 1, Hi = 10, Number = 240, Lvl = 56 }, new Jx2Sort { Src = "王小波", Mob = "jxm_388", Lo = 10, Hi = 20, Number = 1, Lvl = 60 } },
            [324] = new[] { new Jx2Sort { Src = "黑鸦", Mob = "jxm_44", Lo = 1, Hi = 10, Number = 100, Lvl = 31 }, new Jx2Sort { Src = "名枪客", Mob = "jxm_71", Lo = 10, Hi = 20, Number = 200, Lvl = 36 }, new Jx2Sort { Src = "剑煞", Mob = "jxm_135", Lo = 10, Hi = 20, Number = 50, Lvl = 36 }, new Jx2Sort { Src = "九尾银狐", Mob = "jxm_720", Lo = 10, Hi = 20, Number = 1, Lvl = 30 } },
            [325] = new[] { new Jx2Sort { Src = "女剑豪", Mob = "jxm_338", Lo = 1, Hi = 10, Number = 365, Lvl = 42 }, new Jx2Sort { Src = "剑魂", Mob = "jxm_399", Lo = 10, Hi = 20, Number = 25, Lvl = 58 } },
            [326] = new[] { new Jx2Sort { Src = "暮雪剑客", Mob = "jxm_513", Lo = 1, Hi = 10, Number = 160, Lvl = 25 }, new Jx2Sort { Src = "暮雪枪客", Mob = "jxm_514", Lo = 10, Hi = 15, Number = 100, Lvl = 28 } },
            [327] = new[] { new Jx2Sort { Src = "乌蒙部少女", Mob = "jxm_404", Lo = 1, Hi = 10, Number = 100, Lvl = 22 }, new Jx2Sort { Src = "乌蒙族人", Mob = "jxm_106", Lo = 10, Hi = 15, Number = 100, Lvl = 25 }, new Jx2Sort { Src = "乌蒙勇士", Mob = "jxm_104", Lo = 10, Hi = 15, Number = 100, Lvl = 28 } },
            [328] = new[] { new Jx2Sort { Src = "小红刀鬼", Mob = "jxm_347", Lo = 1, Hi = 10, Number = 260, Lvl = 53 }, new Jx2Sort { Src = "小红叉鬼", Mob = "jxm_348", Lo = 10, Hi = 20, Number = 250, Lvl = 54 } },
            [329] = new[] { new Jx2Sort { Src = "血骷髅", Mob = "jxm_203", Lo = 15, Hi = 15, Number = 400, Lvl = 20 } },
            [330] = new[] { new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 10, Lvl = 20 } },
            [331] = new[] { new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 10, Lvl = 20 } },
            [401] = new[] { new Jx2Sort { Src = "蚩火刀客", Mob = "jxm_706", Lo = 1, Hi = 10, Number = 160, Lvl = 40 }, new Jx2Sort { Src = "蚩火使者", Mob = "jxm_1108", Lo = 10, Hi = 20, Number = 110, Lvl = 50 } },
            [402] = new[] { new Jx2Sort { Src = "黑猩猩", Mob = "jxm_1122", Lo = 1, Hi = 10, Number = 180, Lvl = 59 }, new Jx2Sort { Src = "野毛象", Mob = "jxm_1123", Lo = 10, Hi = 20, Number = 120, Lvl = 60 } },
            [403] = new[] { new Jx2Sort { Src = "叛军巡逻", Mob = "jxm_1124", Lo = 1, Hi = 10, Number = 130, Lvl = 62 }, new Jx2Sort { Src = "叛军卫士", Mob = "jxm_1125", Lo = 10, Hi = 20, Number = 70, Lvl = 63 } },
            [404] = new[] { new Jx2Sort { Src = "玉蜂", Mob = "jxm_15", Lo = 1, Hi = 10, Number = 170, Lvl = 7 }, new Jx2Sort { Src = "毒甲虫", Mob = "jxm_1099", Lo = 10, Hi = 20, Number = 200, Lvl = 16 } },
            [405] = new[] { new Jx2Sort { Src = "蚩火黑教徒", Mob = "jxm_1105", Lo = 1, Hi = 10, Number = 200, Lvl = 52 }, new Jx2Sort { Src = "蚩火白教徒", Mob = "jxm_1106", Lo = 10, Hi = 20, Number = 120, Lvl = 52 } },
            [406] = new[] { new Jx2Sort { Src = "蚩火赤教徒", Mob = "jxm_1107", Lo = 1, Hi = 10, Number = 180, Lvl = 53 }, new Jx2Sort { Src = "蚩火刀客", Mob = "jxm_706", Lo = 10, Hi = 20, Number = 100, Lvl = 40 } },
            [407] = new[] { new Jx2Sort { Src = "毒蜈蚣", Mob = "jxm_1100", Lo = 1, Hi = 10, Number = 120, Lvl = 50 }, new Jx2Sort { Src = "毒蚊", Mob = "jxm_1102", Lo = 10, Hi = 20, Number = 90, Lvl = 18 } },
            [408] = new[] { new Jx2Sort { Src = "苗岭野牦牛", Mob = "jxm_1113", Lo = 1, Hi = 10, Number = 140, Lvl = 38 }, new Jx2Sort { Src = "苗岭巡寨", Mob = "jxm_1112", Lo = 10, Hi = 20, Number = 1100, Lvl = 32 } },
            [409] = new[] { new Jx2Sort { Src = "持刀护卫", Mob = "jxm_1131", Lo = 1, Hi = 10, Number = 220, Lvl = 62 }, new Jx2Sort { Src = "持矛护卫", Mob = "jxm_1132", Lo = 10, Hi = 20, Number = 220, Lvl = 62 } },
            [410] = new[] { new Jx2Sort { Src = "千寻武僧", Mob = "jxm_1127", Lo = 1, Hi = 10, Number = 300, Lvl = 62 }, new Jx2Sort { Src = "千寻法僧", Mob = "jxm_1128", Lo = 10, Hi = 20, Number = 350, Lvl = 63 } },
            [411] = new[] { new Jx2Sort { Src = "摩尼僧", Mob = "jxm_1129", Lo = 1, Hi = 10, Number = 350, Lvl = 85 }, new Jx2Sort { Src = "陀罗尼僧", Mob = "jxm_1130", Lo = 10, Hi = 20, Number = 260, Lvl = 85 } },
            [412] = new[] { new Jx2Sort { Src = "傀儡毒人", Mob = "jxm_1119", Lo = 1, Hi = 10, Number = 180, Lvl = 58 }, new Jx2Sort { Src = "蚩火长老", Mob = "jxm_1120", Lo = 10, Hi = 20, Number = 140, Lvl = 58 } },
            [413] = new[] { new Jx2Sort { Src = "蚩火长老", Mob = "jxm_1120", Lo = 1, Hi = 10, Number = 120, Lvl = 58 }, new Jx2Sort { Src = "蚩火坛主", Mob = "jxm_1121", Lo = 10, Hi = 20, Number = 120, Lvl = 61 } },
            [414] = new[] { new Jx2Sort { Src = "白头雕", Mob = "jxm_1117", Lo = 1, Hi = 10, Number = 120, Lvl = 55 }, new Jx2Sort { Src = "子夜虎", Mob = "jxm_1118", Lo = 10, Hi = 20, Number = 75, Lvl = 55 } },
            [416] = new[] { new Jx2Sort { Src = "蚩火使者", Mob = "jxm_1108", Lo = 1, Hi = 10, Number = 140, Lvl = 50 }, new Jx2Sort { Src = "血蝠", Mob = "jxm_xf074a875", Lo = 10, Hi = 20, Number = 110, Lvl = 0 } },
            [417] = new[] { new Jx2Sort { Src = "蚩火护法", Mob = "jxm_1110", Lo = 1, Hi = 10, Number = 140, Lvl = 55 }, new Jx2Sort { Src = "夜啼血鸦", Mob = "jxm_1111", Lo = 10, Hi = 20, Number = 110, Lvl = 68 } },
            [418] = new[] { new Jx2Sort { Src = "毒蚊", Mob = "jxm_1102", Lo = 1, Hi = 10, Number = 300, Lvl = 18 }, new Jx2Sort { Src = "毒蜘蛛", Mob = "jxm_21", Lo = 10, Hi = 20, Number = 220, Lvl = 32 } },
            [419] = new[] { new Jx2Sort { Src = "剧毒食人草", Mob = "jxm_1103", Lo = 1, Hi = 10, Number = 150, Lvl = 51 }, new Jx2Sort { Src = "巨毒蜥", Mob = "jxm_1104", Lo = 10, Hi = 20, Number = 100, Lvl = 36 } },
            [420] = new[] { new Jx2Sort { Src = "苗岭护印", Mob = "jxm_1114", Lo = 1, Hi = 10, Number = 310, Lvl = 53 }, new Jx2Sort { Src = "苗岭夫人", Mob = "jxm_1115", Lo = 10, Hi = 20, Number = 100, Lvl = 48 } },
            [421] = new[] { new Jx2Sort { Src = "苗岭土司", Mob = "jxm_1116", Lo = 1, Hi = 10, Number = 150, Lvl = 54 }, new Jx2Sort { Src = "苗岭夫人", Mob = "jxm_1115", Lo = 10, Hi = 20, Number = 220, Lvl = 48 } },
            [425] = new[] { new Jx2Sort { Src = "江湖混混", Mob = "jxm_3075", Lo = 12, Hi = 12, Number = 81, Lvl = 85 }, new Jx2Sort { Src = "蜀山巨猿", Mob = "jxm_3076", Lo = 15, Hi = 15, Number = 93, Lvl = 95 }, new Jx2Sort { Src = "天阴教杀手", Mob = "jxm_3077", Lo = 15, Hi = 15, Number = 90, Lvl = 90 }, new Jx2Sort { Src = "天阴教密探", Mob = "jxm_3078", Lo = 15, Hi = 15, Number = 89, Lvl = 90 }, new Jx2Sort { Src = "江湖混混头目", Mob = "jxm_3079", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "蜀山巨猿头目", Mob = "jxm_3080", Lo = 15, Hi = 15, Number = 2, Lvl = 95 }, new Jx2Sort { Src = "天阴教杀手头目", Mob = "jxm_3081", Lo = 15, Hi = 15, Number = 2, Lvl = 90 }, new Jx2Sort { Src = "天阴教密探头目", Mob = "jxm_3082", Lo = 15, Hi = 15, Number = 2, Lvl = 90 } },
            [428] = new[] { new Jx2Sort { Src = "凝月仙子", Mob = "jxm_2259", Lo = 12, Hi = 12, Number = 80, Lvl = 95 }, new Jx2Sort { Src = "凝月使", Mob = "jxm_2260", Lo = 15, Hi = 15, Number = 85, Lvl = 95 }, new Jx2Sort { Src = "天阴刺客", Mob = "jxm_2261", Lo = 15, Hi = 15, Number = 76, Lvl = 95 }, new Jx2Sort { Src = "石精", Mob = "jxm_2262", Lo = 15, Hi = 15, Number = 72, Lvl = 95 }, new Jx2Sort { Src = "狐精", Mob = "jxm_2263", Lo = 15, Hi = 15, Number = 83, Lvl = 95 }, new Jx2Sort { Src = "凝月仙子头目", Mob = "jxm_2264", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "凝月使头目", Mob = "jxm_2265", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "天阴刺客头目", Mob = "jxm_2266", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "石精头目", Mob = "jxm_2267", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "狐精头目", Mob = "jxm_2268", Lo = 15, Hi = 15, Number = 2, Lvl = 85 } },
            [429] = new[] { new Jx2Sort { Src = "蓝旗刺客", Mob = "jxm_2214", Lo = 12, Hi = 12, Number = 36, Lvl = 85 }, new Jx2Sort { Src = "黄旗刺客", Mob = "jxm_2215", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "红旗刺客", Mob = "jxm_2216", Lo = 15, Hi = 15, Number = 51, Lvl = 85 }, new Jx2Sort { Src = "黑旗刺客", Mob = "jxm_2218", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "白旗刺客", Mob = "jxm_2217", Lo = 15, Hi = 15, Number = 20, Lvl = 85 } },
            [501] = new[] { new Jx2Sort { Src = "西北壮汉", Mob = "jxm_1419", Lo = 15, Hi = 15, Number = 120, Lvl = 66 }, new Jx2Sort { Src = "西北烟汉", Mob = "jxm_1420", Lo = 20, Hi = 20, Number = 100, Lvl = 69 } },
            [503] = new[] { new Jx2Sort { Src = "一品堂暗杀使", Mob = "jxm_1423", Lo = 15, Hi = 15, Number = 210, Lvl = 70 }, new Jx2Sort { Src = "盗墓人", Mob = "jxm_1424", Lo = 20, Hi = 20, Number = 140, Lvl = 90 } },
            [504] = new[] { new Jx2Sort { Src = "波斯妖姬", Mob = "jxm_86", Lo = 15, Hi = 15, Number = 110, Lvl = 65 }, new Jx2Sort { Src = "西域悍妇", Mob = "jxm_89", Lo = 20, Hi = 20, Number = 110, Lvl = 65 } },
            [505] = new[] { new Jx2Sort { Src = "西夏武士", Mob = "jxm_1425", Lo = 15, Hi = 15, Number = 120, Lvl = 75 }, new Jx2Sort { Src = "西夏勇士", Mob = "jxm_1426", Lo = 20, Hi = 20, Number = 75, Lvl = 75 } },
            [506] = new[] { new Jx2Sort { Src = "沙漠行者", Mob = "jxm_1429", Lo = 15, Hi = 15, Number = 210, Lvl = 90 }, new Jx2Sort { Src = "夺宝人", Mob = "jxm_1430", Lo = 20, Hi = 20, Number = 190, Lvl = 93 } },
            [507] = new[] { new Jx2Sort { Src = "一品堂密使", Mob = "jxm_1421", Lo = 15, Hi = 15, Number = 110, Lvl = 65 }, new Jx2Sort { Src = "关外高手", Mob = "jxm_1422", Lo = 20, Hi = 20, Number = 100, Lvl = 67 } },
            [508] = new[] { new Jx2Sort { Src = "明教奸细", Mob = "jxm_94", Lo = 15, Hi = 15, Number = 120, Lvl = 69 }, new Jx2Sort { Src = "明教叛徒", Mob = "jxm_95", Lo = 20, Hi = 20, Number = 125, Lvl = 69 } },
            [510] = new[] { new Jx2Sort { Src = "药人", Mob = "jxm_1427", Lo = 15, Hi = 15, Number = 95, Lvl = 85 }, new Jx2Sort { Src = "千年树人", Mob = "jxm_xd9bed232", Lo = 20, Hi = 20, Number = 95, Lvl = 0 } },
            [511] = new[] { new Jx2Sort { Src = "暗日使", Mob = "jxm_90", Lo = 15, Hi = 15, Number = 125, Lvl = 68 }, new Jx2Sort { Src = "明月使", Mob = "jxm_91", Lo = 20, Hi = 20, Number = 110, Lvl = 68 } },
            [512] = new[] { new Jx2Sort { Src = "赤炼火狐", Mob = "jxm_157", Lo = 15, Hi = 15, Number = 125, Lvl = 96 }, new Jx2Sort { Src = "裂岩螭龙", Mob = "jxm_154", Lo = 20, Hi = 20, Number = 110, Lvl = 99 } },
            [513] = new[] { new Jx2Sort { Src = "空手兵马佣", Mob = "jxm_361", Lo = 15, Hi = 15, Number = 110, Lvl = 76 }, new Jx2Sort { Src = "持弓兵马俑", Mob = "jxm_360", Lo = 20, Hi = 20, Number = 110, Lvl = 75 } },
            [514] = new[] { new Jx2Sort { Src = "持剑兵马佣", Mob = "jxm_359", Lo = 15, Hi = 15, Number = 90, Lvl = 80 }, new Jx2Sort { Src = "持戈兵马俑", Mob = "jxm_358", Lo = 20, Hi = 20, Number = 100, Lvl = 80 } },
            [600] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 40, Lvl = 60 }, new Jx2Sort { Src = "外族杀手", Mob = "jxm_111", Lo = 60, Hi = 60, Number = 15, Lvl = 64 }, new Jx2Sort { Src = "外族术士", Mob = "jxm_112", Lo = 70, Hi = 70, Number = 0, Lvl = 20 } },
            [601] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 50, Lvl = 60 }, new Jx2Sort { Src = "辽枪兵", Mob = "jxm_120", Lo = 50, Hi = 50, Number = 15, Lvl = 46 }, new Jx2Sort { Src = "辽刀兵", Mob = "jxm_121", Lo = 50, Hi = 50, Number = 10, Lvl = 43 } },
            [602] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 50, Lvl = 60 }, new Jx2Sort { Src = "辽枪兵", Mob = "jxm_120", Lo = 50, Hi = 50, Number = 15, Lvl = 46 }, new Jx2Sort { Src = "辽刀兵", Mob = "jxm_121", Lo = 50, Hi = 50, Number = 10, Lvl = 43 } },
            [604] = new[] { new Jx2Sort { Src = "宋刀兵", Mob = "jxm_116", Lo = 40, Hi = 40, Number = 70, Lvl = 44 }, new Jx2Sort { Src = "宋军死士", Mob = "jxm_115", Lo = 40, Hi = 40, Number = 60, Lvl = 45 }, new Jx2Sort { Src = "宋弩兵", Mob = "jxm_118", Lo = 40, Hi = 40, Number = 45, Lvl = 43 }, new Jx2Sort { Src = "夏无离", Mob = "jxm_531", Lo = 40, Hi = 40, Number = 1, Lvl = 45 } },
            [605] = new[] { new Jx2Sort { Src = "兔子", Mob = "jxm_208", Lo = 1, Hi = 10, Number = 50, Lvl = 1 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 50, Lvl = 20 } },
            [606] = new[] { new Jx2Sort { Src = "兔子", Mob = "jxm_208", Lo = 1, Hi = 10, Number = 50, Lvl = 1 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 50, Lvl = 20 } },
            [607] = new[] { new Jx2Sort { Src = "兔子", Mob = "jxm_208", Lo = 1, Hi = 10, Number = 50, Lvl = 1 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 50, Lvl = 20 } },
            [889] = new[] { new Jx2Sort { Src = "马厩守卫", Mob = "jxm_1480", Lo = 15, Hi = 15, Number = 1, Lvl = 0 }, new Jx2Sort { Src = "矿山守卫", Mob = "jxm_1481", Lo = 20, Hi = 20, Number = 1, Lvl = 0 }, new Jx2Sort { Src = "粮仓守卫", Mob = "jxm_1482", Lo = 20, Hi = 20, Number = 1, Lvl = 0 }, new Jx2Sort { Src = "伐木场守卫", Mob = "jxm_1483", Lo = 20, Hi = 20, Number = 1, Lvl = 0 }, new Jx2Sort { Src = "回风寨统领", Mob = "jxm_1484", Lo = 20, Hi = 20, Number = 1, Lvl = 0 }, new Jx2Sort { Src = "回风寨队长", Mob = "jxm_1479", Lo = 20, Hi = 20, Number = 5, Lvl = 0 }, new Jx2Sort { Src = "回风寨精英", Mob = "jxm_1478", Lo = 20, Hi = 20, Number = 27, Lvl = 0 }, new Jx2Sort { Src = "回风寨杂兵", Mob = "jxm_1477", Lo = 20, Hi = 20, Number = 300, Lvl = 88 } },
            [6000] = new[] { new Jx2Sort { Src = "辰坛教众", Mob = "jxm_2447", Lo = 12, Hi = 12, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "辰坛术士", Mob = "jxm_2448", Lo = 12, Hi = 12, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "白灵寺僧人", Mob = "jxm_2449", Lo = 15, Hi = 15, Number = 55, Lvl = 85 }, new Jx2Sort { Src = "皇族叛军", Mob = "jxm_2450", Lo = 15, Hi = 15, Number = 60, Lvl = 85 }, new Jx2Sort { Src = "皇族将领", Mob = "jxm_2451", Lo = 15, Hi = 15, Number = 59, Lvl = 85 }, new Jx2Sort { Src = "长毛象", Mob = "jxm_2452", Lo = 15, Hi = 15, Number = 56, Lvl = 85 } },
            [6014] = new[] { new Jx2Sort { Src = "天兵", Mob = "jxm_187", Lo = 1, Hi = 5, Number = 40, Lvl = 96 }, new Jx2Sort { Src = "海鳄", Mob = "jxm_39", Lo = 8, Hi = 10, Number = 50, Lvl = 92 } },
            [6015] = new[] { new Jx2Sort { Src = "蓝旗刺客", Mob = "jxm_2214", Lo = 12, Hi = 12, Number = 36, Lvl = 85 }, new Jx2Sort { Src = "黄旗刺客", Mob = "jxm_2215", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "红旗刺客", Mob = "jxm_2216", Lo = 15, Hi = 15, Number = 51, Lvl = 85 }, new Jx2Sort { Src = "黑旗刺客", Mob = "jxm_2218", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "白旗刺客", Mob = "jxm_2217", Lo = 15, Hi = 15, Number = 20, Lvl = 85 } },
            [6017] = new[] { new Jx2Sort { Src = "蓝旗刺客", Mob = "jxm_2214", Lo = 12, Hi = 12, Number = 36, Lvl = 85 }, new Jx2Sort { Src = "黄旗刺客", Mob = "jxm_2215", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "红旗刺客", Mob = "jxm_2216", Lo = 15, Hi = 15, Number = 51, Lvl = 85 }, new Jx2Sort { Src = "黑旗刺客", Mob = "jxm_2218", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "白旗刺客", Mob = "jxm_2217", Lo = 15, Hi = 15, Number = 20, Lvl = 85 } },
            [6018] = new[] { new Jx2Sort { Src = "蓝旗刺客", Mob = "jxm_2214", Lo = 12, Hi = 12, Number = 36, Lvl = 85 }, new Jx2Sort { Src = "黄旗刺客", Mob = "jxm_2215", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "红旗刺客", Mob = "jxm_2216", Lo = 15, Hi = 15, Number = 51, Lvl = 85 }, new Jx2Sort { Src = "黑旗刺客", Mob = "jxm_2218", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "白旗刺客", Mob = "jxm_2217", Lo = 15, Hi = 15, Number = 20, Lvl = 85 } },
            [6021] = new[] { new Jx2Sort { Src = "持刀护卫", Mob = "jxm_1131", Lo = 1, Hi = 10, Number = 220, Lvl = 62 }, new Jx2Sort { Src = "持矛护卫", Mob = "jxm_1132", Lo = 10, Hi = 20, Number = 220, Lvl = 62 } },
            [6022] = new[] { new Jx2Sort { Src = "千寻武僧", Mob = "jxm_1127", Lo = 1, Hi = 10, Number = 300, Lvl = 62 }, new Jx2Sort { Src = "千寻法僧", Mob = "jxm_1128", Lo = 10, Hi = 20, Number = 350, Lvl = 63 } },
            [6023] = new[] { new Jx2Sort { Src = "摩尼僧", Mob = "jxm_1129", Lo = 1, Hi = 10, Number = 350, Lvl = 85 }, new Jx2Sort { Src = "陀罗尼僧", Mob = "jxm_1130", Lo = 10, Hi = 20, Number = 260, Lvl = 85 } },
            [6026] = new[] { new Jx2Sort { Src = "石人", Mob = "jxm_2668", Lo = 5, Hi = 5, Number = 50, Lvl = 87 }, new Jx2Sort { Src = "魔化辽兵", Mob = "jxm_2666", Lo = 5, Hi = 5, Number = 50, Lvl = 87 }, new Jx2Sort { Src = "树怪", Mob = "jxm_2667", Lo = 5, Hi = 5, Number = 50, Lvl = 87 }, new Jx2Sort { Src = "魔化宋兵", Mob = "jxm_2665", Lo = 5, Hi = 5, Number = 50, Lvl = 87 } },
            [6100] = new[] { new Jx2Sort { Src = "月坛教众", Mob = "jxm_2436", Lo = 12, Hi = 12, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "月坛术士", Mob = "jxm_2437", Lo = 12, Hi = 12, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "野人", Mob = "jxm_2435", Lo = 15, Hi = 15, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "苍鹰", Mob = "jxm_2438", Lo = 15, Hi = 15, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "高原牦牛", Mob = "jxm_2439", Lo = 15, Hi = 15, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "叛乱部族", Mob = "jxm_2440", Lo = 15, Hi = 15, Number = 40, Lvl = 85 } },
            [6200] = new[] { new Jx2Sort { Src = "星坛教众", Mob = "jxm_2441", Lo = 12, Hi = 12, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "星坛术士", Mob = "jxm_2442", Lo = 12, Hi = 12, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "卫戍叛军", Mob = "jxm_2443", Lo = 15, Hi = 15, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "卫戍首领", Mob = "jxm_2444", Lo = 15, Hi = 15, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "质子叛军", Mob = "jxm_2445", Lo = 15, Hi = 15, Number = 40, Lvl = 85 }, new Jx2Sort { Src = "质子将领", Mob = "jxm_2446", Lo = 15, Hi = 15, Number = 40, Lvl = 85 } },
            [6300] = new[] { new Jx2Sort { Src = "日坛护法", Mob = "jxm_2502", Lo = 12, Hi = 12, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "月坛护法", Mob = "jxm_2503", Lo = 12, Hi = 12, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "星坛护法", Mob = "jxm_2504", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "辰坛护法", Mob = "jxm_2505", Lo = 15, Hi = 15, Number = 20, Lvl = 85 }, new Jx2Sort { Src = "流亡恶徒", Mob = "jxm_2506", Lo = 15, Hi = 15, Number = 30, Lvl = 85 }, new Jx2Sort { Src = "江湖宵小", Mob = "jxm_2507", Lo = 15, Hi = 15, Number = 30, Lvl = 85 }, new Jx2Sort { Src = "崖上山贼", Mob = "jxm_2508", Lo = 15, Hi = 15, Number = 30, Lvl = 85 }, new Jx2Sort { Src = "花宗门人", Mob = "jxm_2509", Lo = 15, Hi = 15, Number = 30, Lvl = 85 } },
            [8899] = new[] { new Jx2Sort { Src = "凝月仙子", Mob = "jxm_2259", Lo = 12, Hi = 12, Number = 80, Lvl = 95 }, new Jx2Sort { Src = "凝月使", Mob = "jxm_2260", Lo = 15, Hi = 15, Number = 85, Lvl = 95 }, new Jx2Sort { Src = "天阴刺客", Mob = "jxm_2261", Lo = 15, Hi = 15, Number = 76, Lvl = 95 }, new Jx2Sort { Src = "石精", Mob = "jxm_2262", Lo = 15, Hi = 15, Number = 72, Lvl = 95 }, new Jx2Sort { Src = "狐精", Mob = "jxm_2263", Lo = 15, Hi = 15, Number = 83, Lvl = 95 }, new Jx2Sort { Src = "凝月仙子头目", Mob = "jxm_2264", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "凝月使头目", Mob = "jxm_2265", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "天阴刺客头目", Mob = "jxm_2266", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "石精头目", Mob = "jxm_2267", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "狐精头目", Mob = "jxm_2268", Lo = 15, Hi = 15, Number = 2, Lvl = 85 } },
            [8901] = new[] { new Jx2Sort { Src = "天阴护莲人", Mob = "jxm_xce9637c5", Lo = 12, Hi = 12, Number = 34, Lvl = 0 }, new Jx2Sort { Src = "铁头机关兽", Mob = "jxm_x47b7e250", Lo = 15, Hi = 15, Number = 35, Lvl = 0 }, new Jx2Sort { Src = "杜鹃", Mob = "jxm_x2da9431b", Lo = 15, Hi = 15, Number = 33, Lvl = 0 }, new Jx2Sort { Src = "金身圣徒", Mob = "jxm_xa7cb9d0f", Lo = 15, Hi = 15, Number = 31, Lvl = 0 } },
            [8902] = new[] { new Jx2Sort { Src = "小红刀鬼", Mob = "jxm_347", Lo = 1, Hi = 10, Number = 260, Lvl = 53 }, new Jx2Sort { Src = "小红叉鬼", Mob = "jxm_348", Lo = 10, Hi = 20, Number = 250, Lvl = 54 } },
            [8903] = new[] { new Jx2Sort { Src = "刀绝", Mob = "jxm_131", Lo = 40, Hi = 40, Number = 70, Lvl = 37 }, new Jx2Sort { Src = "剑狂", Mob = "jxm_129", Lo = 35, Hi = 35, Number = 70, Lvl = 38 }, new Jx2Sort { Src = "信使", Mob = "jxm_533", Lo = 35, Hi = 35, Number = 1, Lvl = 40 } },
            [8904] = new[] { new Jx2Sort { Src = "梁山眼线", Mob = "jxm_61", Lo = 10, Hi = 20, Number = 50, Lvl = 18 }, new Jx2Sort { Src = "梁山暗贼", Mob = "jxm_63", Lo = 10, Hi = 20, Number = 150, Lvl = 22 }, new Jx2Sort { Src = "梁山路匪", Mob = "jxm_515", Lo = 10, Hi = 20, Number = 100, Lvl = 25 }, new Jx2Sort { Src = "王伦", Mob = "jxm_525", Lo = 10, Hi = 20, Number = 1, Lvl = 40 }, new Jx2Sort { Src = "官差", Mob = "jxm_523", Lo = 10, Hi = 20, Number = 4, Lvl = 30 } },
            [8912] = new[] { new Jx2Sort { Src = "天兵", Mob = "jxm_187", Lo = 1, Hi = 5, Number = 40, Lvl = 96 }, new Jx2Sort { Src = "海鳄", Mob = "jxm_39", Lo = 8, Hi = 10, Number = 50, Lvl = 92 } },
            [8916] = new[] { new Jx2Sort { Src = "宋刀兵", Mob = "jxm_116", Lo = 40, Hi = 40, Number = 70, Lvl = 44 }, new Jx2Sort { Src = "宋军死士", Mob = "jxm_115", Lo = 40, Hi = 40, Number = 60, Lvl = 45 }, new Jx2Sort { Src = "宋弩兵", Mob = "jxm_118", Lo = 40, Hi = 40, Number = 45, Lvl = 43 }, new Jx2Sort { Src = "夏无离", Mob = "jxm_531", Lo = 40, Hi = 40, Number = 1, Lvl = 45 } },
            [8921] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 50, Lvl = 60 }, new Jx2Sort { Src = "辽枪兵", Mob = "jxm_120", Lo = 50, Hi = 50, Number = 15, Lvl = 46 }, new Jx2Sort { Src = "辽刀兵", Mob = "jxm_121", Lo = 50, Hi = 50, Number = 10, Lvl = 43 } },
            [8922] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 40, Lvl = 60 }, new Jx2Sort { Src = "外族杀手", Mob = "jxm_111", Lo = 60, Hi = 60, Number = 15, Lvl = 64 }, new Jx2Sort { Src = "外族术士", Mob = "jxm_112", Lo = 70, Hi = 70, Number = 0, Lvl = 20 } },
            [8923] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 50, Lvl = 60 }, new Jx2Sort { Src = "辽枪兵", Mob = "jxm_120", Lo = 50, Hi = 50, Number = 15, Lvl = 46 }, new Jx2Sort { Src = "辽刀兵", Mob = "jxm_121", Lo = 50, Hi = 50, Number = 10, Lvl = 43 } },
            [8924] = new[] { new Jx2Sort { Src = "凝月仙子", Mob = "jxm_2259", Lo = 12, Hi = 12, Number = 80, Lvl = 95 }, new Jx2Sort { Src = "凝月使", Mob = "jxm_2260", Lo = 15, Hi = 15, Number = 85, Lvl = 95 }, new Jx2Sort { Src = "天阴刺客", Mob = "jxm_2261", Lo = 15, Hi = 15, Number = 76, Lvl = 95 }, new Jx2Sort { Src = "石精", Mob = "jxm_2262", Lo = 15, Hi = 15, Number = 72, Lvl = 95 }, new Jx2Sort { Src = "狐精", Mob = "jxm_2263", Lo = 15, Hi = 15, Number = 83, Lvl = 95 }, new Jx2Sort { Src = "凝月仙子头目", Mob = "jxm_2264", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "凝月使头目", Mob = "jxm_2265", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "天阴刺客头目", Mob = "jxm_2266", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "石精头目", Mob = "jxm_2267", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "狐精头目", Mob = "jxm_2268", Lo = 15, Hi = 15, Number = 2, Lvl = 85 } },
            [8925] = new[] { new Jx2Sort { Src = "兔子", Mob = "jxm_208", Lo = 1, Hi = 10, Number = 50, Lvl = 1 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 50, Lvl = 20 } },
            [8929] = new[] { new Jx2Sort { Src = "宋刀兵", Mob = "jxm_116", Lo = 40, Hi = 40, Number = 70, Lvl = 44 }, new Jx2Sort { Src = "宋军死士", Mob = "jxm_115", Lo = 40, Hi = 40, Number = 60, Lvl = 45 }, new Jx2Sort { Src = "宋弩兵", Mob = "jxm_118", Lo = 40, Hi = 40, Number = 45, Lvl = 43 }, new Jx2Sort { Src = "夏无离", Mob = "jxm_531", Lo = 40, Hi = 40, Number = 1, Lvl = 45 } },
            [8930] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 50, Lvl = 60 }, new Jx2Sort { Src = "辽枪兵", Mob = "jxm_120", Lo = 50, Hi = 50, Number = 15, Lvl = 46 }, new Jx2Sort { Src = "辽刀兵", Mob = "jxm_121", Lo = 50, Hi = 50, Number = 10, Lvl = 43 } },
            [8931] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 40, Lvl = 60 }, new Jx2Sort { Src = "外族杀手", Mob = "jxm_111", Lo = 60, Hi = 60, Number = 15, Lvl = 64 }, new Jx2Sort { Src = "外族术士", Mob = "jxm_112", Lo = 70, Hi = 70, Number = 0, Lvl = 20 } },
            [8932] = new[] { new Jx2Sort { Src = "异族武士", Mob = "jxm_108", Lo = 50, Hi = 50, Number = 60, Lvl = 62 }, new Jx2Sort { Src = "异族箭手", Mob = "jxm_110", Lo = 50, Hi = 50, Number = 50, Lvl = 60 }, new Jx2Sort { Src = "辽枪兵", Mob = "jxm_120", Lo = 50, Hi = 50, Number = 15, Lvl = 46 }, new Jx2Sort { Src = "辽刀兵", Mob = "jxm_121", Lo = 50, Hi = 50, Number = 10, Lvl = 43 } },
            [8933] = new[] { new Jx2Sort { Src = "凝月仙子", Mob = "jxm_2259", Lo = 12, Hi = 12, Number = 80, Lvl = 95 }, new Jx2Sort { Src = "凝月使", Mob = "jxm_2260", Lo = 15, Hi = 15, Number = 85, Lvl = 95 }, new Jx2Sort { Src = "天阴刺客", Mob = "jxm_2261", Lo = 15, Hi = 15, Number = 76, Lvl = 95 }, new Jx2Sort { Src = "石精", Mob = "jxm_2262", Lo = 15, Hi = 15, Number = 72, Lvl = 95 }, new Jx2Sort { Src = "狐精", Mob = "jxm_2263", Lo = 15, Hi = 15, Number = 83, Lvl = 95 }, new Jx2Sort { Src = "凝月仙子头目", Mob = "jxm_2264", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "凝月使头目", Mob = "jxm_2265", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "天阴刺客头目", Mob = "jxm_2266", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "石精头目", Mob = "jxm_2267", Lo = 15, Hi = 15, Number = 2, Lvl = 85 }, new Jx2Sort { Src = "狐精头目", Mob = "jxm_2268", Lo = 15, Hi = 15, Number = 2, Lvl = 85 } },
            [8934] = new[] { new Jx2Sort { Src = "兔子", Mob = "jxm_208", Lo = 1, Hi = 10, Number = 50, Lvl = 1 }, new Jx2Sort { Src = "野猪", Mob = "jxm_210", Lo = 10, Hi = 20, Number = 50, Lvl = 20 } },
            [8936] = new[] { new Jx2Sort { Src = "毒蟾蜍", Mob = "jxm_32", Lo = 1, Hi = 5, Number = 50, Lvl = 35 }, new Jx2Sort { Src = "食人鳄", Mob = "jxm_38", Lo = 8, Hi = 10, Number = 60, Lvl = 33 }, new Jx2Sort { Src = "天蝎", Mob = "jxm_24", Lo = 8, Hi = 10, Number = 50, Lvl = 37 }, new Jx2Sort { Src = "蚩火刀客", Mob = "jxm_706", Lo = 20, Hi = 20, Number = 40, Lvl = 40 } },
        };

        /// <summary>NPC thành theo tên tiếng Trung: tên Việt, model, vai đoán theo tên</summary>
        public static readonly Dictionary<string, Jx2NpcKind> NPC_BY_NAME = new Dictionary<string, Jx2NpcKind>
        {
            ["野叟"] = new Jx2NpcKind { Name = "Dã Tẩu", Model = "jx2:passby_011_011_011a:60", Scale = 0.92 }, // 谪臣
            ["武器店老板"] = new Jx2NpcKind { Name = "Chủ tiệm vũ khí", Model = "jx2:passby_003_003_003a:60", Scale = 1, Role = "smith" }, // 中原武器店老板
            ["药店老板"] = new Jx2NpcKind { Name = "Chủ tiệm thuốc", Model = "jx2:passby_001_001_001a:60", Scale = 1, Role = "doctor" }, // 中原药店掌柜
            ["杂货店老板"] = new Jx2NpcKind { Name = "Chủ tiệm tạp hóa", Model = "jx2:passby_001_001_001a:60", Scale = 1, Role = "merchant" }, // 中原药店掌柜
            ["男装店老板"] = new Jx2NpcKind { Name = "Chủ tiệm y phục nam", Model = "jx2:passby_003_003_003a:60", Scale = 1 }, // 中原武器店老板
            ["女装店老板"] = new Jx2NpcKind { Name = "Chủ tiệm y phục nữ", Model = "jx2:passby_005_005_005a:60", Scale = 1, Female = true }, // 中原绸缎庄老板
            ["饰品店老板"] = new Jx2NpcKind { Name = "Chủ tiệm trang sức", Model = "jx2:passby_004_004_004a:60", Scale = 1 }, // 中原玉器老板
            ["钱庄老板"] = new Jx2NpcKind { Name = "Chủ tiền trang", Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板
            ["物品保管人北"] = new Jx2NpcKind { Name = "Thủ khố phía bắc", Model = "jx2:passby_015_015_015d:60", Scale = 1, Role = "box", Female = true }, // 少年女2
            ["物品保管人东"] = new Jx2NpcKind { Name = "Thủ khố phía đông", Model = "jx2:passby_015_015_015d:60", Scale = 1, Role = "box", Female = true }, // 少年女2
            ["物品保管人西"] = new Jx2NpcKind { Name = "Thủ khố phía tây", Model = "jx2:passby_015_015_015d:60", Scale = 1, Role = "box", Female = true }, // 少年女2
            ["车夫北"] = new Jx2NpcKind { Name = "Xa phu phía bắc", Model = "jx2:passby_006_006_006a:60", Scale = 1, Role = "xaphu" }, // 中原马车船夫
            ["车夫东"] = new Jx2NpcKind { Name = "Xa phu phía đông", Model = "jx2:passby_006_006_006a:60", Scale = 1, Role = "xaphu" }, // 中原马车船夫
            ["车夫西"] = new Jx2NpcKind { Name = "Xa phu phía tây", Model = "jx2:passby_006_006_006a:60", Scale = 1, Role = "xaphu" }, // 中原马车船夫
            ["店铺管理人"] = new Jx2NpcKind { Name = "Quản lý cửa hiệu", Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板
            ["林药师"] = new Jx2NpcKind { Name = "Lâm dược sư", Model = "jx2:passby_001_001_001a:60", Scale = 1, Role = "doctor" }, // 中原药店掌柜 (gần nghĩa)
            ["李丰收"] = new Jx2NpcKind { Name = "Lý Phong Thu", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["擂台老板"] = new Jx2NpcKind { Name = "Chủ lôi đài", Model = "jx2:passby_003_003_003a:60", Scale = 1, Role = "smith" }, // 中原武器店老板
            ["兵马指挥使"] = new Jx2NpcKind { Name = "Binh mã chỉ huy sứ", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["帮派介绍人"] = new Jx2NpcKind { Name = "Người giới thiệu bang phái", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1
            ["游戏推广员"] = new Jx2NpcKind { Name = "Người dẫn đường", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["礼官"] = new Jx2NpcKind { Name = "Lễ quan", Model = "jx2:passby_011_011_011b:60", Scale = 0.92 }, // 紫清上人
            ["捕头"] = new Jx2NpcKind { Name = "Bộ đầu", Model = "jx2:passby_034_040b_040b:60", Scale = 1, Role = "bounty" }, // 六扇门高手2
            ["门派传送人"] = new Jx2NpcKind { Name = "Sứ giả môn phái", Model = "jx2:passby_060_060_060a:60", Scale = 1, Role = "sect" }, // 中年瘦官吏1 (gần nghĩa)
            ["行脚商人"] = new Jx2NpcKind { Name = "Thương nhân du phương", Model = "jx2:passby_076_076_076a:60", Scale = 1, Role = "merchant" }, // 挑担的
            ["藏剑使者"] = new Jx2NpcKind { Name = "Tàng Kiếm sứ giả", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["商会老板"] = new Jx2NpcKind { Name = "Chủ thương hội", Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板
            ["武师"] = new Jx2NpcKind { Name = "Võ sư", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰
            ["幼童"] = new Jx2NpcKind { Name = "Đứa trẻ", Model = "jx2:passby_019_019_019a:60", Scale = 1, Female = true }, // 童女1
            ["代志强"] = new Jx2NpcKind { Name = "Đại Chí Cường", Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板
            ["泉州太守"] = new Jx2NpcKind { Name = "Thái thú Tuyền Châu", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1
            ["城门卫兵"] = new Jx2NpcKind { Name = "Vệ binh cổng thành", Model = "jx2:passby_032_032_032a:60", Scale = 1 }, // 城门卫兵
            ["罗莎"] = new Jx2NpcKind { Name = "La Sa", Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["王业伟"] = new Jx2NpcKind { Name = "Vương Nghiệp Vĩ", Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板
            ["镖师"] = new Jx2NpcKind { Name = "Tiêu sư", Model = "jx2:passby_036_036_036a:60", Scale = 1 }, // 江湖俊杰
            ["衙役"] = new Jx2NpcKind { Name = "Nha dịch", Model = "jx2:passby_034_034_034a:60", Scale = 1 }, // 官府衙役
            ["威尔逊主教"] = new Jx2NpcKind { Name = "Giáo sĩ Uy Nhĩ Tốn", Model = "jx2:passby_065_065_065a:60", Scale = 1 }, // 书生 (gần nghĩa)
            ["夏杰"] = new Jx2NpcKind { Name = "Hạ Kiệt", Model = "jx2:passby_033_033_033a:60", Scale = 1 }, // 城市流氓
            ["钟放"] = new Jx2NpcKind { Name = "Chung Phóng", Model = "jx2:passby_007_007_007a:60", Scale = 1, Role = "smith" }, // 中原铁匠师傅
            ["酒楼老板"] = new Jx2NpcKind { Name = "Chủ tửu lâu", Model = "jx2:passby_059_059_059a:60", Scale = 1 }, // 瘦富家老头
            ["百晓生"] = new Jx2NpcKind { Name = "Bách Hiểu Sinh", Model = "jx2:passby_010_010_010b:60", Scale = 1 }, // 邵雍
            ["周斌举"] = new Jx2NpcKind { Name = "Chu Bân Cử", Model = "jx2:passby_065_065_065a:60", Scale = 1 }, // 书生
            ["百花使者"] = new Jx2NpcKind { Name = "Bách Hoa sứ giả", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["杨宗保"] = new Jx2NpcKind { Name = "Dương Tông Bảo", Model = "jx2:passby_152_152_152b:60", Scale = 1.08 }, // 杨宗保
            ["穆桂英"] = new Jx2NpcKind { Name = "Mộc Quế Anh", Model = "jx2:passby_153_153_153b:60", Scale = 1.08 }, // 穆桂英
            ["藏剑剑僮"] = new Jx2NpcKind { Name = "Tàng Kiếm kiếm đồng", Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["麒麟斋比武特使"] = new Jx2NpcKind { Name = "Đặc sứ tỉ võ Kỳ Lân Trai", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["渔父"] = new Jx2NpcKind { Name = "Lão ngư", Model = "jx2:passby_080_080_080a:60", Scale = 1 }, // 渔民 (gần nghĩa)
            ["山河幻境接引人"] = new Jx2NpcKind { Name = "Người dẫn đường Sơn Hà Huyễn Cảnh", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["隐居的大宋史官"] = new Jx2NpcKind { Name = "Sử quan Đại Tống ẩn cư", Model = "jx2:passby_065_065_065a:60", Scale = 1 }, // 书生 (gần nghĩa)
            ["封印的藏书阁"] = new Jx2NpcKind { Name = "Tàng Thư Các bị phong ấn", Model = "jx2:passby_065_065_065a:60", Scale = 1 }, // 书生 (gần nghĩa)
            ["秘境接引人"] = new Jx2NpcKind { Name = "Người dẫn đường bí cảnh", Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["疯癫的商人"] = new Jx2NpcKind { Name = "Thương nhân điên", Model = "jx2:passby_171_171_171a:60", Scale = 1.08 }, // 商人 (gần nghĩa)
            ["苏羽馨"] = new Jx2NpcKind { Name = "Tô Vũ Hinh", Model = "jx2:passby_588_588_588_588:60", Scale = 0.85 }, // 苏羽馨
            ["世外高人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_011_011_011a:60", Scale = 0.92 }, // 谪臣
            ["船夫"] = new Jx2NpcKind { Name = "Thuyền phu", Model = "jx2:passby_006_006_006a:60", Scale = 1, Role = "xaphu" }, // 中原马车船夫 (gần nghĩa)
            ["神秘少女"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["杨浩辰"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_589_589_589_589:80", Scale = 1.23 }, // 杨浩辰
            ["刘管家"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_059_059_059a:60", Scale = 1 }, // 瘦富家老头
            ["琳汐"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["向丝青"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_068_068_068a:60", Scale = 1, Female = true }, // 普通贵妇
            ["唐宁"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["姚立诚"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_019_019_019a:60", Scale = 1.08 }, // 姚立诚
            ["章伟刚"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_019_019_019a:60", Scale = 1.08 }, // 章伟刚
            ["邬远晴"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["物品保管人南"] = new Jx2NpcKind { Name = "Thủ khố phía nam", Model = "jx2:passby_015_015_015d:60", Scale = 1, Role = "box", Female = true }, // 少年女2
            ["车夫南"] = new Jx2NpcKind { Name = "Xa phu phía nam", Model = "jx2:passby_006_006_006a:60", Scale = 1, Role = "xaphu" }, // 中原马车船夫
            ["周末活动大使"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["李进勇"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["夏侯琴"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_015_015_015c:60", Scale = 1, Female = true }, // 少年女1
            ["张伯汉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["秋蓉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["夏侯英"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_018_018_018a:60", Scale = 1 }, // 童子1
            ["夏侯莲"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_019_019_019a:60", Scale = 1, Female = true }, // 童女1
            ["刘玄清"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["溢宝斋诸葛琴"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["媒婆"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_169_169_169a:60", Scale = 1.08, Female = true }, // 媒婆
            ["巧女"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["侠侣庆典使者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["五行尊者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["方腊"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["侯盾"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["王寅"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["石宝"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_dc_zuanshi_box_zuanshi_box_baoxiang:45", Scale = 0.58 }, // 钻石宝箱 (gần nghĩa)
            ["司行方"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_245_245_245_245:60", Scale = 0.77 }, // 司行方
            ["邓元觉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_246_246_246_246:60", Scale = 1.08 }, // 邓元觉
            ["厉天闰"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["方七佛"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["方百花"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["莫大"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_007_007_007a:60", Scale = 1, Role = "smith" }, // 中原铁匠师傅
            ["云游道人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_053_053_053a:60", Scale = 1 }, // 云游道人
            ["御厨"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_052_052_052a:60", Scale = 1 }, // 御厨
            ["刘一斧"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_006_006_006a:60", Scale = 1 }, // 中原马车船夫
            ["张猎户"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_054_054_054a:60", Scale = 1 }, // 驯兽师
            ["新手推广员"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["赵延年"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_075_075_075a:60", Scale = 1 }, // 教书的
            ["萧远楼"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_036_036_036a:60", Scale = 1 }, // 江湖俊杰
            ["曹彬"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_081_081_081a:45", Scale = 1 }, // 宋将军
            ["兵部侍郞"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["兵部守卫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_032_032_032a:60", Scale = 1 }, // 城门卫兵
            ["赵普"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1
            ["相府守卫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_032_032_032a:60", Scale = 1 }, // 城门卫兵
            ["禁军"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_032_032_032a:60", Scale = 1 }, // 城门卫兵
            ["寇准"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_012_012_012b:60", Scale = 1 }, // 沈括
            ["龙舟使者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["店小二"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_002_002_002a:60", Scale = 1 }, // 中原酒店小二
            ["江湖人士"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_036_036_036a:60", Scale = 1 }, // 江湖俊杰
            ["曹大力"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_029_029c_029d:60", Scale = 1 }, // 丐帮门人
            ["西洋传教士"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_106_106_106a:60", Scale = 1 }, // 传教士 (gần nghĩa)
            ["韩智让邻居"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_096_096_097a:60", Scale = 1 }, // 北方老头2
            ["舞娘"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_067_067_067a:60", Scale = 1, Female = true }, // 超级贵妇
            ["铁嘴神算"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_041_041_041a:60", Scale = 1 }, // 游方相士
            ["退任官员"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_011_011_011e:60", Scale = 0.92 }, // 老年男
            ["李师师"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_015_015_015a:60", Scale = 1 }, // 李师师
            ["汴京马贩"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_104_104_104a:60", Scale = 1 }, // 西北男性
            ["逐鹿九州传送将军"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["麒麟斋颜希尹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["鲁伯能"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["韦应"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_011_011_011d:60", Scale = 0.92 }, // 司马光
            ["张昀"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰
            ["柏翠萍"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_017_017d_017d:60", Scale = 1, Female = true }, // 村妇1
            ["奇怪的书生"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_065_065_065a:60", Scale = 1 }, // 书生
            ["少林方丈"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024b_024b:60", Scale = 1 }, // 少林方丈
            ["玄悲"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024d_024d:60", Scale = 1 }, // 少林僧人
            ["玄晦"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024a_024a:60", Scale = 1 }, // 少林主持
            ["玄苦"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024d_024d:60", Scale = 1 }, // 少林僧人
            ["玄明"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024c_024c:60", Scale = 1 }, // 少林首座
            ["祖闻达"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_006_006_006c:60", Scale = 1 }, // 吐蕃马车船夫
            ["净圆"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024d_024d:60", Scale = 1 }, // 少林僧人
            ["物品保管人"] = new Jx2NpcKind { Name = "Thủ khố", Model = "jx2:passby_015_015_015d:60", Scale = 1, Role = "box", Female = true }, // 少年女2
            ["无名僧"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024a_024a:60", Scale = 1 }, // 少林主持
            ["鸠摩罗"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024d_024d:60", Scale = 1 }, // 少林僧人
            ["净通"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024d_024d:60", Scale = 1 }, // 少林僧人
            ["玄灭尊者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024b_024b:60", Scale = 1 }, // 少林方丈
            ["拜山香客"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_011_011_011e:60", Scale = 0.92 }, // 老年男
            ["伙工头"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_024_024d_024d:60", Scale = 1 }, // 少林僧人
            ["何秀姑"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女
            ["小虎子"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_baihu_baihu_baihu_hu:25", Scale = 0.62 }, // 小虎 (gần nghĩa)
            ["村长"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_071_071_071a:60", Scale = 1 }, // 农家老头
            ["何硕举"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_014_014d_014d:60", Scale = 1 }, // 普通少年男1
            ["二混"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_033_033_033a:60", Scale = 1 }, // 二混
            ["冷大夫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_001_001_001a:60", Scale = 1, Role = "doctor" }, // 中原药店掌柜
            ["宋江"] = new Jx2NpcKind { Name = null, Scale = 1 }, // 宋江
            ["龙在天"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_029_029_029a:60", Scale = 1 }, // 丐帮掌门
            ["马靖生"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_029_029c_029c:60", Scale = 1 }, // 丐帮长老
            ["宋元安"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_029_029c_029d:60", Scale = 1 }, // 丐帮门人
            ["陈钟鹤"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_029_029c_029c:60", Scale = 1 }, // 丐帮长老
            ["尤知味"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_001_001_001b:60", Scale = 1 }, // 西南药店掌柜
            ["洪七"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_006_006_006b:60", Scale = 1 }, // 西南马车船夫
            ["丐帮弟子"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["书童"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_121_121_121a:60", Scale = 1.08 }, // 倒地书童
            ["佘太君"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_066_066_066a:60", Scale = 1 }, // 健康的余太君
            ["杨排风"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_154_154_154b:60", Scale = 1.08 }, // 杨排风
            ["杨洪"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["杨延昭"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_151_151_151b:60", Scale = 1.08 }, // 杨延昭
            ["莫二"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_007_007_007a:60", Scale = 1, Role = "smith" }, // 中原铁匠师傅
            ["锦娘"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_079_079_079a:60", Scale = 1, Female = true }, // 老板娘
            ["游方医生"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_051_051_051a:60", Scale = 1 }, // 游方医生
            ["代矿工"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_050_050_050a:60", Scale = 1 }, // 收集商人
            ["黄大婶"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_017_017d_017f:60", Scale = 1, Female = true }, // 村妇3
            ["难民甲"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_040_040_040a:60", Scale = 0.62 }, // 坐地乞丐
            ["难民乙"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_040_040_040a:60", Scale = 0.62 }, // 坐地乞丐
            ["难民丙"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_040_040_040a:60", Scale = 0.62 }, // 坐地乞丐
            ["难民丁"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_040_040_040a:60", Scale = 0.62 }, // 坐地乞丐
            ["难民"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_040_040_040a:60", Scale = 0.62 }, // 坐地乞丐
            ["周善人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_010_010h_010h:60", Scale = 1 }, // 管家
            ["阿盛"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_072_072_072a:60", Scale = 1 }, // 村中少年
            ["周郁离"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女
            ["成都太守"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_012_012_012a:60", Scale = 1 }, // 官员
            ["王瑾"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_015_015_015a:60", Scale = 1, Female = true }, // 侠女
            ["花圣洛飞"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_430_430_430_430:60", Scale = 1 }, // 洛飞 (gần nghĩa)
            ["华山之巅传送人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["扶摇子"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["受惊的村民"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_006_006_006a:60", Scale = 1 }, // 中原马车船夫
            ["隐居的老者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["真如师太"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_027_027a_027a:60", Scale = 1 }, // 峨嵋掌门
            ["慧心师太"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_027_027b_027b:60", Scale = 1 }, // 峨嵋副掌门
            ["慧音师太"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_027_027c_027c:60", Scale = 1 }, // 峨嵋护法
            ["仪清"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_027_027b_027b:60", Scale = 1 }, // 峨嵋副掌门
            ["叶子馨"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_027_027d_027d:60", Scale = 1 }, // 峨嵋门人
            ["仪和"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_027_027d_027d:60", Scale = 1 }, // 峨嵋门人
            ["林婉依"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_015_015_015a:60", Scale = 1 }, // 李师师
            ["秦凤瑶"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_015_015_015b:60", Scale = 1 }, // 素还真
            ["阳月师太"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_027_027b_027b:60", Scale = 1 }, // 峨嵋副掌门
            ["范仲淹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_011_011_011a:60", Scale = 0.92 }, // 谪臣
            ["禇葛棋"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["士兵"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_032_032_032a:60", Scale = 1 }, // 城门卫兵
            ["士兵队长"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_032_032_032a:60", Scale = 1 }, // 城门卫兵
            ["唐楚红"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["唐天嘯"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["唐敖"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_102_102_102a:60", Scale = 1 }, // 西南男性
            ["唐天海"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_086_086_086a:60", Scale = 1 }, // 唐门门人新
            ["唐婉儿"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_025_025c_025d:60", Scale = 1 }, // 唐门门人
            ["唐春"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_025_025a_025b:60", Scale = 1 }, // 唐门副门主
            ["唐云"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_085_085_085a:60", Scale = 1 }, // 火器房主管
            ["唐忌"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_084_084_084a:60", Scale = 1 }, // 暗器房主管
            ["毒痴"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_011_011_011d:60", Scale = 0.92 }, // 司马光
            ["唐弄月"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["张霆"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰
            ["猎户"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_084_084_084b:60", Scale = 1.08 }, // 猎户
            ["可怜的小孩"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_018_018_018c:60", Scale = 1 }, // 童子3
            ["小店老板"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_002_002_002a:60", Scale = 1 }, // 中原酒店小二
            ["陈飞扬"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_027_027_027b:60", Scale = 1 }, // 西夏将领3
            ["拓跋其"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_093_093_093a:60", Scale = 1 }, // 北方男性1
            ["落魄的山贼"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_017_017_017e:60", Scale = 1 }, // 西夏将领2
            ["紫鹤真人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_031_031a_031a:60", Scale = 1 }, // 武当掌门
            ["俞振生"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_031_031b_031b:60", Scale = 1 }, // 武当副掌门
            ["代剑洲"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["张午阳"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_031_031d_031d:60", Scale = 1 }, // 武当门人
            ["焉茹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["莫秋风"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_031_031d_031d:60", Scale = 1 }, // 武当门人
            ["明月"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_018_018_018a:60", Scale = 1 }, // 童子1
            ["集缘真人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_031_031b_031b:60", Scale = 1 }, // 武当副掌门
            ["蓝野鬼"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_079_079_079f:60", Scale = 0.77 }, // 蓝刀鬼
            ["九头金凤"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_076_076_076a:70", Scale = 1.08 }, // 九头金凤
            ["卓天行"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["金山掌门人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1
            ["刘铁匠"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_212_212_212a:80", Scale = 1.38, Role = "smith" }, // 刘铁匠
            ["莫三"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_007_007_007a:60", Scale = 1, Role = "smith" }, // 中原铁匠师傅
            ["襄阳太守"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1
            ["方卿"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_065_065_065a:60", Scale = 1 }, // 书生
            ["巫寅"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_014_014d_014e:60", Scale = 1 }, // 普通少年男2
            ["襄阳郡守"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_023_023a_023a:60", Scale = 1 }, // 天王帮主
            ["张影"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_036_036_036a:60", Scale = 1 }, // 江湖俊杰
            ["莫有为"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_006_006_006b:60", Scale = 1 }, // 西南马车船夫
            ["司马晋元"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_036_036_036a:60", Scale = 1 }, // 江湖俊杰
            ["韩义"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_010_010h_010h:60", Scale = 1 }, // 管家
            ["古默"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_072_072_072a:60", Scale = 1 }, // 村中少年
            ["千足明"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_110_110_110_110:60", Scale = 0.88 }, // 时迁
            ["古老爹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_071_071_071a:60", Scale = 1 }, // 农家老头
            ["符沂"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_075_075_075a:60", Scale = 1 }, // 教书的
            ["骠骑将军郭君鹏"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["颜辉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["郑贯之"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["董迦罗"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["陈立衡"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["刘典"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["高升泉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["柴凰儿"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_237_237_237_237:60", Scale = 1.08 }, // 柴凰儿
            ["周子雯"] = new Jx2NpcKind { Name = null, Scale = 1 }, // 周子雯
            ["胡曼成"] = new Jx2NpcKind { Name = null, Scale = 1 }, // 胡曼成
            ["和谐"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["巧巧"] = new Jx2NpcKind { Name = null, Scale = 1 }, // 巧巧
            ["刘青眉"] = new Jx2NpcKind { Name = null, Scale = 1 }, // 刘青眉
            ["扈敏"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["柴风儿"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_243_243_243_243:60", Scale = 1.08 }, // 柴风儿
            ["月老"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_011_011_011c:60", Scale = 0.92 }, // 月老
            ["白莹莹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["吴言"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["柳新竹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["泰光"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["熊立"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["方猿"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["勾册"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西图"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["尤郁"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["苗岭首领"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_176_176_176a:60", Scale = 1 }, // 苗岭首领
            ["武林盟长老百晓生"] = new Jx2NpcKind { Name = "Võ Lâm Minh trưởng lão Bách Hiểu Sinh", Model = "jx2:passby_037_037_037a:55", Scale = 1, Role = VanSuc.GUIDE_ROLE }, // 江湖豪杰 (gần nghĩa)
            ["益宝斋主管诸葛棋"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["藏剑少主叶子丘"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_400_400_400_400:60", Scale = 1 }, // 叶子丘 (gần nghĩa)
            ["扶苏公子"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["少林宝珠金刚"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["武当玉面书生陈卓浩"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_065_065_065a:60", Scale = 1 }, // 书生 (gần nghĩa)
            ["杨家军教头杨三宝"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["丐帮刑堂长老仲开嵘"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["唐门玉面蜘蛛唐梦琳"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_005_005_005a:70", Scale = 0.69 }, // 蜘蛛 (gần nghĩa)
            ["五毒左护法秦无命"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_044_044_044a:60", Scale = 1 }, // 明教护法 (gần nghĩa)
            ["聚宝阁主管峨嵋莫烟雨"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["翠烟绿衣仙子萧楚楚"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_061_061_061a:60", Scale = 1.08, Female = true }, // 仙女1 (gần nghĩa)
            ["明教金毛狮王熊霸天"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["昆仑紫霄天师吴不维"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["四大名捕之铁面"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_402_402_402_402:60", Scale = 1 }, // 铁面 (gần nghĩa)
            ["四大名捕之绝情"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_403_403_403_403:60", Scale = 1.38 }, // 绝情 (gần nghĩa)
            ["四大名捕之冰心"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_404_404_404_404:60", Scale = 1 }, // 冰心 (gần nghĩa)
            ["四大名捕之地煞"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_405_405_405_405:60", Scale = 1 }, // 地煞 (gần nghĩa)
            ["物品管理员"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["杂货商"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_008_008_008a:60", Scale = 1, Role = "merchant" }, // 中原当铺老板 (gần nghĩa)
            ["天工巧手刘诗英"] = new Jx2NpcKind { Name = "Thiên Công Xảo Thủ Lưu Thi Anh", Model = "jx2:passby_074_074_074a:60", Scale = 1, Role = VanSuc.ROLE, Female = true }, // 民家少女 (gần nghĩa)
            ["武林盟车夫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1, Role = "xaphu" }, // 江湖豪杰 (gần nghĩa)
            ["西域车夫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1, Role = "xaphu" }, // 江湖豪杰 (gần nghĩa)
            ["段和玄"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李继星"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["噶钦赤巴"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["柳冰清"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["叶聿尘"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_543_543_543_543:90", Scale = 1.42 }, // 叶聿尘
            ["扶寒"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["紫罗山道长元虚子"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["范星澜"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["叶孤棠"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["聂海风"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李远筹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["袁玉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["塞北双鹰虞默山"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_ying_ying_ying:30", Scale = 1.23 }, // 大鹰 (gần nghĩa)
            ["澄信"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["无为上人杨胤秋"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["方音"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["龚慈心"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["郎秋水"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["薛怀月"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["吴念"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["沈醉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["清澜"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["清文"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["车夫"] = new Jx2NpcKind { Name = "Xa phu", Model = "jx2:passby_006_006_006a:60", Scale = 1, Role = "xaphu" }, // 中原马车船夫
            ["梅若童"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_019_019_019a:60", Scale = 1, Female = true }, // 童女1 (gần nghĩa)
            ["少阳派药店老板"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_001_001_001a:60", Scale = 1, Role = "doctor" }, // 中原药店掌柜 (gần nghĩa)
            ["文史派药店老板"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_001_001_001a:60", Scale = 1, Role = "doctor" }, // 中原药店掌柜 (gần nghĩa)
            ["少阳派物品保管人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1, Role = "box" }, // 江湖豪杰 (gần nghĩa)
            ["文史派物品保管人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1, Role = "box" }, // 江湖豪杰 (gần nghĩa)
            ["秦天宗"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["杨烈"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["司马鸣风"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_491_491_491_491:70", Scale = 1.08 }, // 司马鸣风
            ["唐葫芦"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["波斯商人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_108_108_108a:60", Scale = 1 }, // 波斯商人
            ["欧阳画"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["叶老"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["孙方仁"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拓跋弘"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_492_492_492_492:70", Scale = 1.08 }, // 拓跋弘
            ["凤翔太守"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["唐芊芊"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["大考官兔总管"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_181_181_181_181:60", Scale = 1 }, // 大考官兔总管
            ["金牌第一帮使者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["断臂"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["残腿"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_314_314_314_314:70", Scale = 1.15 }, // 残腿
            ["刘三"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏法王"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_318_318_318_318:70", Scale = 1.23 }, // 西夏法王
            ["五行阵使"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_110_110_110_110:70", Scale = 1.08 }, // 五行阵使
            ["独行老驼"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_319_319_319_319:80", Scale = 1.15 }, // 独行老驼
            ["白天成"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["孙二琏"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["车轮霸王"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_102_102_102a:60", Scale = 1.08 }, // 车轮霸王
            ["春十三娘"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_309_309_309_309:60", Scale = 1, Female = true }, // 春十三娘
            ["殷铭"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["虬须大汉"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["叶子秋"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["周不惑"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_087_087b_087b:60", Scale = 1.08 }, // 周不惑
            ["秦不智"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_176c_176_176_176:60", Scale = 1 }, // 秦不智
            ["马不前"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_178_178_178_178:60", Scale = 1 }, // 马不前
            ["陈不为"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_177b_177_177_177:60", Scale = 1 }, // 陈不为
            ["梅不容"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["赵子平"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["王不凡"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_179_179_179_179:60", Scale = 1 }, // 王不凡
            ["云曦和"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["药室看守人"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_306_306_306_306b:75", Scale = 1 }, // 药室看守人
            ["非常道人"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_310_310_310_310:70", Scale = 1.08 }, // 非常道人
            ["昆仑弟子"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["爪王"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_103_103_103a:70", Scale = 1.38 }, // 爪王
            ["守墓人"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_083_083_083d:70", Scale = 1.15 }, // 守墓人
            ["东镇墓将军"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西镇墓将军"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["南镇墓将军"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_316_316_316_316:60", Scale = 1.08 }, // 东南镇墓将军 (gần nghĩa)
            ["北镇墓将军"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_316_316_316_316:80", Scale = 1.5 }, // 东北镇墓将军 (gần nghĩa)
            ["守墓将军"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_316_316_316_316c:80", Scale = 1.5 }, // 守墓将军
            ["穆义"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_081_081_081a:45", Scale = 1 }, // 宋将军
            ["萧天佑"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_064_064b_064b:55", Scale = 1.23 }, // 辽国武将对话
            ["部落守卫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_093_093_093a:60", Scale = 1 }, // 北方男性1
            ["饶麟"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_095_095_095a:60", Scale = 1 }, // 北方男性3
            ["完颜宗翰"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_533_533_533_533:90", Scale = 1.38 }, // 完颜宗翰
            ["颜希尹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_489_489_489_489:70", Scale = 1.08 }, // 完颜希尹 (gần nghĩa)
            ["完颜阿骨打"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_506_506_506_506:70", Scale = 1.38 }, // 完颜阿骨打
            ["银术可"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["完颜娄室"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["阿离"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["阿不罕"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["杨门小将"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第一传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第二传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第三传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第四传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第五传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第六传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第七传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第八传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["拜火教第九传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["折冲镖局镖头项龙"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["闪加"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["赛东恩"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["喇赤"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第一传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第二传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第三传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第四传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第五传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第六传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第七传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第八传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["西夏明门第九传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["折冲镖局镖头项天"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李德翊"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李德庆"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李元亮"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["女真第一传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第二传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第三传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第四传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第五传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第六传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第七传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第八传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["女真第九传道者"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["沐阳程风"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["忽松吉针"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["哈西"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["摸金校尉曹啸天"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["云中仙子"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_061_061_061a:60", Scale = 1.08, Female = true }, // 仙女1 (gần nghĩa)
            ["折冲社真冲散人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["云中军需官"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["寻宝人"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_308_308_308_308:60", Scale = 1 }, // 夺宝人
            ["李纲"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_514_514_514_514:70", Scale = 1 }, // 李纲
            ["大理寺李君节"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1.04 }, // 大理寺李君节
            ["故衣会顾希"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_087_087b_087b:60", Scale = 1.04 }, // 故衣会顾希
            ["被通缉的袁飞云"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_326_326_326_326:60", Scale = 1 }, // 被通缉的袁飞云
            ["狂侠沈风"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_042_042_042a:70", Scale = 1.15 }, // 狂侠沈风
            ["无花和尚"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_368_368_368_368:70", Scale = 1.15 }, // 无花和尚
            ["剑影拓拔残雪"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_341_341_341_341:70", Scale = 1.15 }, // 剑影拓拔残雪
            ["连珠仙子胧月"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_379_379_379_379:70", Scale = 1.15, Female = true }, // 连珠仙子胧月
            ["红莲山军需官"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["前线士官"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["李念瑶"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["神仙府宋其情"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_215_215_215a:75", Scale = 1.12 }, // 神仙府宋其情
            ["莫大婶"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_016_016_016a:60", Scale = 1.04 }, // 莫大婶
            ["小桃叶"] = new Jx2NpcKind { Name = null, Scale = 1 }, // 小桃叶的尸体 (gần nghĩa)
            ["七叶冰心莲晶石"] = new Jx2NpcKind { Name = null, Scale = 1 }, // 七叶冰心莲晶石
            ["葬雪城颜希尹"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_489_489_489_489:70", Scale = 1.04 }, // 葬雪城颜希尹
            ["周老板"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_014_014_014a:60", Scale = 1.04 }, // 周老板
            ["治理官"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["西门鑫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["南宫慧"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["北堂域"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["东方素"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["唐慎微"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["贾富贵"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["贾富贵的箱子"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李仕"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["黎沅芷"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["商人甲"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_171_171_171a:60", Scale = 1.08 }, // 商人
            ["商人乙"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_171_171_171a:60", Scale = 1.08 }, // 商人
            ["商人丙"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_171_171_171a:60", Scale = 1.08 }, // 商人
            ["商人丁"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_171_171_171a:60", Scale = 1.08 }, // 商人
            ["西城区出城守卫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["答谢晚宴举办地"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["北城区出城守卫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["特派官员"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_012_012_012a:60", Scale = 1 }, // 官员 (gần nghĩa)
            ["矿工"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_072_072_072a:60", Scale = 1 }, // 村中少年
            ["伐木工"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_114_114_114a:60", Scale = 1 }, // 伐木 (gần nghĩa)
            ["镖车守卫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["资源收集官"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["入城守卫"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["珍珠商人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_171_171_171a:60", Scale = 1.08 }, // 商人 (gần nghĩa)
            ["重锦"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["哭泣的幼童"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_019_019_019a:60", Scale = 1, Female = true }, // 童女1 (gần nghĩa)
            ["茶水铺老板"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板 (gần nghĩa)
            ["包子铺老板"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板 (gần nghĩa)
            ["幼童关押地"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_019_019_019a:60", Scale = 1, Female = true }, // 童女1 (gần nghĩa)
            ["留守老人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["恢复身份的重锦"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["城门防御"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["敌军将旗"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["锦城百姓黎沅芷"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["募兵军官"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_060_060_060a:60", Scale = 1 }, // 中年瘦官吏1 (gần nghĩa)
            ["统领"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_315_315_315_315:61", Scale = 1.38 }, // 守柱统领 (gần nghĩa)
            ["杨无痕"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["刀兵区"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["枪兵区"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["弩兵区"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["罗天"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["展鸿"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["敌军将领"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_038_038_038a:60", Scale = 1 }, // 西夏将领1 (gần nghĩa)
            ["段轻侯"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["镇远镖局镖头"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["大理皇族统军"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["药店"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_001_001_001a:60", Scale = 1, Role = "doctor" }, // 中原药店掌柜 (gần nghĩa)
            ["物品保管员"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["段心怡"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["段碧"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["段和丰"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["段玉儿"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["段轻人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["局本格贵"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["乃东郭聂"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["赞普堪布"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["都松吉瓦"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["达西翁则"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李元珍"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["萨迦宁布"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_074_074_074a:60", Scale = 1, Female = true }, // 民家少女 (gần nghĩa)
            ["李继明"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["李元旭"] = new Jx2NpcKind { Name = null, Model = "jx2:enemy_327_327_327_327:60", Scale = 1 }, // 李元旭
            ["天启"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["镖局联盟声望使"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["武林盟枯木大师"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["踏云"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["六扇门声望使"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["钱夫人"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["林嘉诚"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_037_037_037a:55", Scale = 1 }, // 江湖豪杰 (gần nghĩa)
            ["商会宝物管理员"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板 (gần nghĩa)
            ["商会联盟声望使"] = new Jx2NpcKind { Name = null, Model = "jx2:passby_008_008_008a:60", Scale = 1 }, // 中原当铺老板 (gần nghĩa)
        };

        /// <summary>
        /// NPC đặt sẵn từng map gốc theo bảng tìm đường của client. Đổi ra ô game: x mps = X·32, y mps = Y·32; px = x mps − origin_mps.x,
        /// py = (y mps − origin_mps.y) / 2 (map.json của jxmap.py export), rồi công thức sim của Tools/Jx2Gen/gen_maps.py.
        /// </summary>
        public static readonly Dictionary<int, Jx2NpcSpot[]> TOWN = new Dictionary<int, Jx2NpcSpot[]>
        {
            [100] = new[] { new Jx2NpcSpot { Name = "野叟", X = 1447, Y = 2800 }, new Jx2NpcSpot { Name = "武器店老板", X = 1386, Y = 3002 }, new Jx2NpcSpot { Name = "药店老板", X = 1439, Y = 2936 }, new Jx2NpcSpot { Name = "杂货店老板", X = 1477, Y = 2998 }, new Jx2NpcSpot { Name = "男装店老板", X = 1339, Y = 3018 }, new Jx2NpcSpot { Name = "女装店老板", X = 1470, Y = 2972 }, new Jx2NpcSpot { Name = "饰品店老板", X = 1522, Y = 2922 }, new Jx2NpcSpot { Name = "钱庄老板", X = 1409, Y = 2928 }, new Jx2NpcSpot { Name = "物品保管人北", X = 1518, Y = 2869 }, new Jx2NpcSpot { Name = "物品保管人东", X = 1554, Y = 3075 }, new Jx2NpcSpot { Name = "物品保管人西", X = 1387, Y = 2902 }, new Jx2NpcSpot { Name = "车夫北", X = 1509, Y = 2882 }, new Jx2NpcSpot { Name = "车夫东", X = 1542, Y = 3062 }, new Jx2NpcSpot { Name = "车夫西", X = 1370, Y = 2892 }, new Jx2NpcSpot { Name = "店铺管理人", X = 1427, Y = 2893 }, new Jx2NpcSpot { Name = "林药师", X = 1558, Y = 2959 }, new Jx2NpcSpot { Name = "李丰收", X = 1606, Y = 2971 }, new Jx2NpcSpot { Name = "擂台老板", X = 1331, Y = 2959 }, new Jx2NpcSpot { Name = "兵马指挥使", X = 1422, Y = 2986 }, new Jx2NpcSpot { Name = "帮派介绍人", X = 1454, Y = 3061 }, new Jx2NpcSpot { Name = "游戏推广员", X = 1450, Y = 2819 }, new Jx2NpcSpot { Name = "礼官", X = 1512, Y = 2990 }, new Jx2NpcSpot { Name = "捕头", X = 1519, Y = 2988 }, new Jx2NpcSpot { Name = "门派传送人", X = 1463, Y = 2962 }, new Jx2NpcSpot { Name = "行脚商人", X = 1462, Y = 2922 }, new Jx2NpcSpot { Name = "藏剑使者", X = 1509, Y = 3107 }, new Jx2NpcSpot { Name = "商会老板", X = 1537, Y = 2933 }, new Jx2NpcSpot { Name = "武师", X = 1424, Y = 2801 }, new Jx2NpcSpot { Name = "幼童", X = 1469, Y = 2826 }, new Jx2NpcSpot { Name = "代志强", X = 1403, Y = 2833 }, new Jx2NpcSpot { Name = "泉州太守", X = 1527, Y = 2989 }, new Jx2NpcSpot { Name = "城门卫兵", X = 1533, Y = 2873 }, new Jx2NpcSpot { Name = "罗莎", X = 1527, Y = 2948 }, new Jx2NpcSpot { Name = "王业伟", X = 1569, Y = 2972 }, new Jx2NpcSpot { Name = "镖师", X = 1568, Y = 3038 }, new Jx2NpcSpot { Name = "衙役", X = 1504, Y = 3025 }, new Jx2NpcSpot { Name = "威尔逊主教", X = 1308, Y = 2930 }, new Jx2NpcSpot { Name = "夏杰", X = 1332, Y = 2927 }, new Jx2NpcSpot { Name = "钟放", X = 1370, Y = 3012 }, new Jx2NpcSpot { Name = "酒楼老板", X = 1459, Y = 3161 }, new Jx2NpcSpot { Name = "百晓生", X = 1415, Y = 3057 }, new Jx2NpcSpot { Name = "周斌举", X = 1298, Y = 2969 }, new Jx2NpcSpot { Name = "百花使者", X = 1434, Y = 2989 }, new Jx2NpcSpot { Name = "杨宗保", X = 1434, Y = 2792 }, new Jx2NpcSpot { Name = "穆桂英", X = 1434, Y = 2792 }, new Jx2NpcSpot { Name = "藏剑剑僮", X = 1509, Y = 3107 }, new Jx2NpcSpot { Name = "麒麟斋比武特使", X = 1447, Y = 2814 }, new Jx2NpcSpot { Name = "渔父", X = 1407, Y = 3156 }, new Jx2NpcSpot { Name = "山河幻境接引人", X = 1457, Y = 2780 }, new Jx2NpcSpot { Name = "隐居的大宋史官", X = 1641, Y = 3011 }, new Jx2NpcSpot { Name = "封印的藏书阁", X = 1655, Y = 3007 }, new Jx2NpcSpot { Name = "秘境接引人", X = 1250, Y = 2990 }, new Jx2NpcSpot { Name = "疯癫的商人", X = 1600, Y = 2963 }, new Jx2NpcSpot { Name = "苏羽馨", X = 1299, Y = 3105 } },
            [101] = new[] { new Jx2NpcSpot { Name = "世外高人", X = 1578, Y = 3113 } },
            [102] = new[] { new Jx2NpcSpot { Name = "船夫", X = 1458, Y = 3162 } },
            [103] = new[] { new Jx2NpcSpot { Name = "神秘少女", X = 1861, Y = 3372 }, new Jx2NpcSpot { Name = "杨浩辰", X = 1856, Y = 3375 } },
            [104] = new[] { new Jx2NpcSpot { Name = "船夫", X = 1568, Y = 2975 } },
            [105] = new[] { new Jx2NpcSpot { Name = "刘管家", X = 1408, Y = 3089 } },
            [106] = new[] { new Jx2NpcSpot { Name = "琳汐", X = 1557, Y = 3068 }, new Jx2NpcSpot { Name = "向丝青", X = 1348, Y = 2966 } },
            [107] = new[] { new Jx2NpcSpot { Name = "唐宁", X = 1417, Y = 2946 } },
            [108] = new[] { new Jx2NpcSpot { Name = "姚立诚", X = 1586, Y = 3019 }, new Jx2NpcSpot { Name = "章伟刚", X = 1437, Y = 2890 }, new Jx2NpcSpot { Name = "邬远晴", X = 1584, Y = 3197 } },
            [150] = new[] { new Jx2NpcSpot { Name = "武器店老板", X = 1698, Y = 3102 }, new Jx2NpcSpot { Name = "药店老板", X = 1674, Y = 3098 }, new Jx2NpcSpot { Name = "杂货店老板", X = 1654, Y = 3063 }, new Jx2NpcSpot { Name = "男装店老板", X = 1746, Y = 3167 }, new Jx2NpcSpot { Name = "女装店老板", X = 1753, Y = 3175 }, new Jx2NpcSpot { Name = "饰品店老板", X = 1700, Y = 3050 }, new Jx2NpcSpot { Name = "钱庄老板", X = 1687, Y = 3248 }, new Jx2NpcSpot { Name = "物品保管人北", X = 1727, Y = 3073 }, new Jx2NpcSpot { Name = "物品保管人东", X = 1757, Y = 3178 }, new Jx2NpcSpot { Name = "物品保管人西", X = 1633, Y = 3052 }, new Jx2NpcSpot { Name = "物品保管人南", X = 1614, Y = 3173 }, new Jx2NpcSpot { Name = "车夫北", X = 1717, Y = 3075 }, new Jx2NpcSpot { Name = "车夫东", X = 1761, Y = 3182 }, new Jx2NpcSpot { Name = "车夫西", X = 1627, Y = 3045 }, new Jx2NpcSpot { Name = "车夫南", X = 1625, Y = 3173 }, new Jx2NpcSpot { Name = "商会老板", X = 1635, Y = 3139 }, new Jx2NpcSpot { Name = "周末活动大使", X = 1713, Y = 3137 }, new Jx2NpcSpot { Name = "兵马指挥使", X = 1680, Y = 3161 }, new Jx2NpcSpot { Name = "捕头", X = 1738, Y = 3158 }, new Jx2NpcSpot { Name = "藏剑使者", X = 1744, Y = 3122 }, new Jx2NpcSpot { Name = "擂台老板", X = 1761, Y = 3133 }, new Jx2NpcSpot { Name = "行脚商人", X = 1697, Y = 3203 }, new Jx2NpcSpot { Name = "李进勇", X = 1767, Y = 3110 }, new Jx2NpcSpot { Name = "夏侯琴", X = 1789, Y = 3152 }, new Jx2NpcSpot { Name = "张伯汉", X = 1712, Y = 3112 }, new Jx2NpcSpot { Name = "秋蓉", X = 1678, Y = 3028 }, new Jx2NpcSpot { Name = "酒楼老板", X = 1660, Y = 3027 }, new Jx2NpcSpot { Name = "夏侯英", X = 1614, Y = 3121 }, new Jx2NpcSpot { Name = "夏侯莲", X = 1614, Y = 3121 }, new Jx2NpcSpot { Name = "刘玄清", X = 1580, Y = 3111 }, new Jx2NpcSpot { Name = "溢宝斋诸葛琴", X = 1647, Y = 3176 }, new Jx2NpcSpot { Name = "媒婆", X = 1599, Y = 3136 }, new Jx2NpcSpot { Name = "巧女", X = 1587, Y = 3144 }, new Jx2NpcSpot { Name = "侠侣庆典使者", X = 1710, Y = 3046 }, new Jx2NpcSpot { Name = "五行尊者", X = 1636, Y = 3161 } },
            [152] = new[] { new Jx2NpcSpot { Name = "方腊", X = 1452, Y = 3008 }, new Jx2NpcSpot { Name = "侯盾", X = 1508, Y = 2956 }, new Jx2NpcSpot { Name = "王寅", X = 1558, Y = 3023 }, new Jx2NpcSpot { Name = "石宝", X = 1349, Y = 2870 }, new Jx2NpcSpot { Name = "司行方", X = 1453, Y = 3131 }, new Jx2NpcSpot { Name = "邓元觉", X = 1284, Y = 2748 }, new Jx2NpcSpot { Name = "厉天闰", X = 1397, Y = 3059 }, new Jx2NpcSpot { Name = "方七佛", X = 1480, Y = 3038 }, new Jx2NpcSpot { Name = "方百花", X = 1686, Y = 3284 } },
            [200] = new[] { new Jx2NpcSpot { Name = "野叟", X = 1183, Y = 2826 }, new Jx2NpcSpot { Name = "武器店老板", X = 1390, Y = 2792 }, new Jx2NpcSpot { Name = "药店老板", X = 1366, Y = 2820 }, new Jx2NpcSpot { Name = "杂货店老板", X = 1429, Y = 2850 }, new Jx2NpcSpot { Name = "男装店老板", X = 1339, Y = 2852 }, new Jx2NpcSpot { Name = "女装店老板", X = 1450, Y = 2843 }, new Jx2NpcSpot { Name = "饰品店老板", X = 1323, Y = 2905 }, new Jx2NpcSpot { Name = "钱庄老板", X = 1435, Y = 2895 }, new Jx2NpcSpot { Name = "物品保管人东", X = 1490, Y = 2953 }, new Jx2NpcSpot { Name = "物品保管人西", X = 1272, Y = 2774 }, new Jx2NpcSpot { Name = "物品保管人南", X = 1296, Y = 2990 }, new Jx2NpcSpot { Name = "车夫东", X = 1469, Y = 2984 }, new Jx2NpcSpot { Name = "车夫西", X = 1266, Y = 2720 }, new Jx2NpcSpot { Name = "车夫南", X = 1260, Y = 2953 }, new Jx2NpcSpot { Name = "店铺管理人", X = 1427, Y = 2803 }, new Jx2NpcSpot { Name = "莫大", X = 1426, Y = 3020 }, new Jx2NpcSpot { Name = "云游道人", X = 1355, Y = 2995 }, new Jx2NpcSpot { Name = "御厨", X = 1581, Y = 2886 }, new Jx2NpcSpot { Name = "刘一斧", X = 1222, Y = 2906 }, new Jx2NpcSpot { Name = "张猎户", X = 1344, Y = 3027 }, new Jx2NpcSpot { Name = "捕头", X = 1392, Y = 2659 }, new Jx2NpcSpot { Name = "礼官", X = 1482, Y = 2764 }, new Jx2NpcSpot { Name = "商会老板", X = 1360, Y = 2925 }, new Jx2NpcSpot { Name = "行脚商人", X = 1416, Y = 2932 }, new Jx2NpcSpot { Name = "门派传送人", X = 1401, Y = 2823 }, new Jx2NpcSpot { Name = "新手推广员", X = 1159, Y = 2838 }, new Jx2NpcSpot { Name = "周末活动大使", X = 1379, Y = 2870 }, new Jx2NpcSpot { Name = "藏剑使者", X = 1228, Y = 2761 }, new Jx2NpcSpot { Name = "赵延年", X = 1291, Y = 2873 }, new Jx2NpcSpot { Name = "萧远楼", X = 1301, Y = 2793 }, new Jx2NpcSpot { Name = "帮派介绍人", X = 1282, Y = 2811 }, new Jx2NpcSpot { Name = "城门卫兵", X = 1246, Y = 2719 }, new Jx2NpcSpot { Name = "曹彬", X = 1572, Y = 2833 }, new Jx2NpcSpot { Name = "兵部侍郞", X = 1559, Y = 2831 }, new Jx2NpcSpot { Name = "兵部守卫", X = 1551, Y = 2864 }, new Jx2NpcSpot { Name = "赵普", X = 1401, Y = 2663 }, new Jx2NpcSpot { Name = "相府守卫", X = 1376, Y = 2687 }, new Jx2NpcSpot { Name = "禁军", X = 1470, Y = 2762 }, new Jx2NpcSpot { Name = "寇准", X = 1422, Y = 2795 }, new Jx2NpcSpot { Name = "龙舟使者", X = 1170, Y = 2828 }, new Jx2NpcSpot { Name = "酒楼老板", X = 1485, Y = 2867 }, new Jx2NpcSpot { Name = "店小二", X = 1472, Y = 2874 }, new Jx2NpcSpot { Name = "江湖人士", X = 1475, Y = 2883 }, new Jx2NpcSpot { Name = "曹大力", X = 1501, Y = 2892 }, new Jx2NpcSpot { Name = "西洋传教士", X = 1333, Y = 2811 }, new Jx2NpcSpot { Name = "武师", X = 1402, Y = 3061 }, new Jx2NpcSpot { Name = "韩智让邻居", X = 1229, Y = 2917 }, new Jx2NpcSpot { Name = "镖师", X = 1380, Y = 2745 }, new Jx2NpcSpot { Name = "舞娘", X = 1270, Y = 2837 }, new Jx2NpcSpot { Name = "铁嘴神算", X = 1316, Y = 2842 }, new Jx2NpcSpot { Name = "退任官员", X = 1356, Y = 2645 }, new Jx2NpcSpot { Name = "幼童", X = 1176, Y = 2818 }, new Jx2NpcSpot { Name = "百晓生", X = 1418, Y = 2973 }, new Jx2NpcSpot { Name = "李师师", X = 1376, Y = 2961 }, new Jx2NpcSpot { Name = "汴京马贩", X = 1546, Y = 2900 }, new Jx2NpcSpot { Name = "杨宗保", X = 1379, Y = 3065 }, new Jx2NpcSpot { Name = "穆桂英", X = 1373, Y = 3069 }, new Jx2NpcSpot { Name = "藏剑剑僮", X = 1228, Y = 2761 }, new Jx2NpcSpot { Name = "麒麟斋比武特使", X = 1377, Y = 3073 }, new Jx2NpcSpot { Name = "逐鹿九州传送将军", X = 1454, Y = 2739 }, new Jx2NpcSpot { Name = "麒麟斋颜希尹", X = 1397, Y = 2868 }, new Jx2NpcSpot { Name = "鲁伯能", X = 1328, Y = 2730 } },
            [202] = new[] { new Jx2NpcSpot { Name = "韦应", X = 1463, Y = 3053 }, new Jx2NpcSpot { Name = "张昀", X = 1420, Y = 3006 }, new Jx2NpcSpot { Name = "柏翠萍", X = 1407, Y = 3032 } },
            [203] = new[] { new Jx2NpcSpot { Name = "奇怪的书生", X = 1545, Y = 3155 } },
            [204] = new[] { new Jx2NpcSpot { Name = "少林方丈", X = 1599, Y = 3182 }, new Jx2NpcSpot { Name = "玄悲", X = 1663, Y = 3212 }, new Jx2NpcSpot { Name = "玄晦", X = 1634, Y = 3242 }, new Jx2NpcSpot { Name = "玄苦", X = 1572, Y = 3122 }, new Jx2NpcSpot { Name = "玄明", X = 1540, Y = 3154 }, new Jx2NpcSpot { Name = "祖闻达", X = 1612, Y = 3096 }, new Jx2NpcSpot { Name = "净圆", X = 1506, Y = 3297 }, new Jx2NpcSpot { Name = "物品保管人", X = 1560, Y = 3162 }, new Jx2NpcSpot { Name = "无名僧", X = 1677, Y = 3048 }, new Jx2NpcSpot { Name = "鸠摩罗", X = 1574, Y = 3193 }, new Jx2NpcSpot { Name = "净通", X = 1682, Y = 3143 }, new Jx2NpcSpot { Name = "玄灭尊者", X = 1732, Y = 3068 }, new Jx2NpcSpot { Name = "拜山香客", X = 1530, Y = 3378 }, new Jx2NpcSpot { Name = "伙工头", X = 1418, Y = 3264 } },
            [205] = new[] { new Jx2NpcSpot { Name = "何秀姑", X = 1738, Y = 2851 }, new Jx2NpcSpot { Name = "小虎子", X = 1729, Y = 2848 }, new Jx2NpcSpot { Name = "村长", X = 1746, Y = 2866 }, new Jx2NpcSpot { Name = "何硕举", X = 1575, Y = 2966 }, new Jx2NpcSpot { Name = "二混", X = 1590, Y = 3236 }, new Jx2NpcSpot { Name = "冷大夫", X = 1850, Y = 2911 } },
            [208] = new[] { new Jx2NpcSpot { Name = "宋江", X = 1517, Y = 2762 } },
            [209] = new[] { new Jx2NpcSpot { Name = "龙在天", X = 1547, Y = 3183 }, new Jx2NpcSpot { Name = "马靖生", X = 1533, Y = 3167 }, new Jx2NpcSpot { Name = "宋元安", X = 1567, Y = 3215 }, new Jx2NpcSpot { Name = "陈钟鹤", X = 1520, Y = 3181 }, new Jx2NpcSpot { Name = "尤知味", X = 1546, Y = 3219 }, new Jx2NpcSpot { Name = "洪七", X = 1521, Y = 3248 }, new Jx2NpcSpot { Name = "物品保管人", X = 1569, Y = 3197 }, new Jx2NpcSpot { Name = "丐帮弟子", X = 1701, Y = 3112 } },
            [218] = new[] { new Jx2NpcSpot { Name = "书童", X = 1827, Y = 3485 } },
            [219] = new[] { new Jx2NpcSpot { Name = "佘太君", X = 1529, Y = 3137 }, new Jx2NpcSpot { Name = "杨宗保", X = 1559, Y = 3085 }, new Jx2NpcSpot { Name = "穆桂英", X = 1480, Y = 3183 }, new Jx2NpcSpot { Name = "杨排风", X = 1454, Y = 3107 }, new Jx2NpcSpot { Name = "杨洪", X = 1634, Y = 3278 }, new Jx2NpcSpot { Name = "物品保管人", X = 1599, Y = 3140 }, new Jx2NpcSpot { Name = "杨延昭", X = 1543, Y = 2939 } },
            [300] = new[] { new Jx2NpcSpot { Name = "野叟", X = 1634, Y = 3549 }, new Jx2NpcSpot { Name = "武器店老板", X = 1698, Y = 3446 }, new Jx2NpcSpot { Name = "药店老板", X = 1737, Y = 3599 }, new Jx2NpcSpot { Name = "杂货店老板", X = 1728, Y = 3491 }, new Jx2NpcSpot { Name = "男装店老板", X = 1732, Y = 3446 }, new Jx2NpcSpot { Name = "女装店老板", X = 1701, Y = 3520 }, new Jx2NpcSpot { Name = "饰品店老板", X = 1824, Y = 3515 }, new Jx2NpcSpot { Name = "钱庄老板", X = 1713, Y = 3618 }, new Jx2NpcSpot { Name = "物品保管人北", X = 1925, Y = 3473 }, new Jx2NpcSpot { Name = "物品保管人西", X = 1693, Y = 3460 }, new Jx2NpcSpot { Name = "物品保管人南", X = 1682, Y = 3652 }, new Jx2NpcSpot { Name = "物品保管人东", X = 1912, Y = 3610 }, new Jx2NpcSpot { Name = "车夫北", X = 1887, Y = 3446 }, new Jx2NpcSpot { Name = "车夫东", X = 1895, Y = 3631 }, new Jx2NpcSpot { Name = "车夫西", X = 1676, Y = 3493 }, new Jx2NpcSpot { Name = "车夫南", X = 1707, Y = 3691 }, new Jx2NpcSpot { Name = "店铺管理人", X = 1874, Y = 3526 }, new Jx2NpcSpot { Name = "莫二", X = 1709, Y = 3454 }, new Jx2NpcSpot { Name = "锦娘", X = 1862, Y = 3474 }, new Jx2NpcSpot { Name = "游方医生", X = 1727, Y = 3605 }, new Jx2NpcSpot { Name = "代矿工", X = 1837, Y = 3430 }, new Jx2NpcSpot { Name = "黄大婶", X = 1846, Y = 3491 }, new Jx2NpcSpot { Name = "捕头", X = 1779, Y = 3473 }, new Jx2NpcSpot { Name = "礼官", X = 1787, Y = 3497 }, new Jx2NpcSpot { Name = "商会老板", X = 1897, Y = 3492 }, new Jx2NpcSpot { Name = "藏剑使者", X = 1776, Y = 3701 }, new Jx2NpcSpot { Name = "行脚商人", X = 1736, Y = 3540 }, new Jx2NpcSpot { Name = "游戏推广员", X = 1638, Y = 3575 }, new Jx2NpcSpot { Name = "帮派介绍人", X = 1611, Y = 3557 }, new Jx2NpcSpot { Name = "门派传送人", X = 1799, Y = 3533 }, new Jx2NpcSpot { Name = "舞娘", X = 1818, Y = 3656 }, new Jx2NpcSpot { Name = "难民甲", X = 1830, Y = 3644 }, new Jx2NpcSpot { Name = "难民乙", X = 1654, Y = 3628 }, new Jx2NpcSpot { Name = "难民丙", X = 1668, Y = 3496 }, new Jx2NpcSpot { Name = "难民丁", X = 1866, Y = 3428 }, new Jx2NpcSpot { Name = "难民", X = 1871, Y = 3590 }, new Jx2NpcSpot { Name = "周善人", X = 1959, Y = 3545 }, new Jx2NpcSpot { Name = "阿盛", X = 1782, Y = 3749 }, new Jx2NpcSpot { Name = "周郁离", X = 1810, Y = 3592 }, new Jx2NpcSpot { Name = "成都太守", X = 1791, Y = 3476 }, new Jx2NpcSpot { Name = "擂台老板", X = 1840, Y = 3570 }, new Jx2NpcSpot { Name = "衙役", X = 1758, Y = 3510 }, new Jx2NpcSpot { Name = "城门卫兵", X = 1677, Y = 3454 }, new Jx2NpcSpot { Name = "武师", X = 1660, Y = 3547 }, new Jx2NpcSpot { Name = "铁嘴神算", X = 1693, Y = 3591 }, new Jx2NpcSpot { Name = "退任官员", X = 1805, Y = 3670 }, new Jx2NpcSpot { Name = "酒楼老板", X = 1769, Y = 3411 }, new Jx2NpcSpot { Name = "王瑾", X = 1783, Y = 3618 }, new Jx2NpcSpot { Name = "百晓生", X = 1741, Y = 3657 }, new Jx2NpcSpot { Name = "镖师", X = 1822, Y = 3378 }, new Jx2NpcSpot { Name = "西洋传教士", X = 1708, Y = 3546 }, new Jx2NpcSpot { Name = "幼童", X = 1639, Y = 3542 }, new Jx2NpcSpot { Name = "龙舟使者", X = 1640, Y = 3525 }, new Jx2NpcSpot { Name = "杨宗保", X = 1809, Y = 3351 }, new Jx2NpcSpot { Name = "穆桂英", X = 1806, Y = 3356 }, new Jx2NpcSpot { Name = "藏剑剑僮", X = 1776, Y = 3701 }, new Jx2NpcSpot { Name = "麒麟斋比武特使", X = 1792, Y = 3363 }, new Jx2NpcSpot { Name = "花圣洛飞", X = 1644, Y = 3529 }, new Jx2NpcSpot { Name = "华山之巅传送人", X = 1642, Y = 3589 }, new Jx2NpcSpot { Name = "山河幻境接引人", X = 1969, Y = 3567 }, new Jx2NpcSpot { Name = "扶摇子", X = 1777, Y = 3527 } },
            [301] = new[] { new Jx2NpcSpot { Name = "受惊的村民", X = 1562, Y = 3133 }, new Jx2NpcSpot { Name = "隐居的老者", X = 1562, Y = 3133 } },
            [303] = new[] { new Jx2NpcSpot { Name = "真如师太", X = 1645, Y = 3159 }, new Jx2NpcSpot { Name = "慧心师太", X = 1684, Y = 3192 }, new Jx2NpcSpot { Name = "慧音师太", X = 1616, Y = 3122 }, new Jx2NpcSpot { Name = "仪清", X = 1678, Y = 3125 }, new Jx2NpcSpot { Name = "叶子馨", X = 1672, Y = 3065 }, new Jx2NpcSpot { Name = "仪和", X = 1594, Y = 3227 }, new Jx2NpcSpot { Name = "物品保管人", X = 1714, Y = 3161 }, new Jx2NpcSpot { Name = "林婉依", X = 1753, Y = 3144 }, new Jx2NpcSpot { Name = "秦凤瑶", X = 1757, Y = 3044 }, new Jx2NpcSpot { Name = "阳月师太", X = 1645, Y = 3090 } },
            [304] = new[] { new Jx2NpcSpot { Name = "范仲淹", X = 1568, Y = 2914 }, new Jx2NpcSpot { Name = "禇葛棋", X = 1580, Y = 3154 }, new Jx2NpcSpot { Name = "士兵", X = 1583, Y = 3181 }, new Jx2NpcSpot { Name = "士兵队长", X = 1583, Y = 3189 } },
            [305] = new[] { new Jx2NpcSpot { Name = "唐楚红", X = 1598, Y = 2819 }, new Jx2NpcSpot { Name = "唐天嘯", X = 1565, Y = 2759 }, new Jx2NpcSpot { Name = "唐敖", X = 1646, Y = 2766 }, new Jx2NpcSpot { Name = "唐天海", X = 1655, Y = 2882 }, new Jx2NpcSpot { Name = "唐婉儿", X = 1552, Y = 2893 }, new Jx2NpcSpot { Name = "物品保管人", X = 1623, Y = 2837 }, new Jx2NpcSpot { Name = "唐春", X = 1663, Y = 2796 }, new Jx2NpcSpot { Name = "唐云", X = 1546, Y = 2800 }, new Jx2NpcSpot { Name = "唐忌", X = 1618, Y = 2748 }, new Jx2NpcSpot { Name = "毒痴", X = 1584, Y = 2792 }, new Jx2NpcSpot { Name = "唐弄月", X = 1542, Y = 2800 } },
            [306] = new[] { new Jx2NpcSpot { Name = "张霆", X = 1531, Y = 2682 } },
            [308] = new[] { new Jx2NpcSpot { Name = "猎户", X = 1481, Y = 2959 }, new Jx2NpcSpot { Name = "可怜的小孩", X = 1407, Y = 2972 }, new Jx2NpcSpot { Name = "小店老板", X = 1396, Y = 3219 } },
            [309] = new[] { new Jx2NpcSpot { Name = "陈飞扬", X = 1284, Y = 2951 } },
            [310] = new[] { new Jx2NpcSpot { Name = "拓跋其", X = 1313, Y = 2995 } },
            [311] = new[] { new Jx2NpcSpot { Name = "落魄的山贼", X = 1356, Y = 2664 } },
            [312] = new[] { new Jx2NpcSpot { Name = "紫鹤真人", X = 1833, Y = 3316 }, new Jx2NpcSpot { Name = "俞振生", X = 1815, Y = 3275 }, new Jx2NpcSpot { Name = "代剑洲", X = 1902, Y = 3374 }, new Jx2NpcSpot { Name = "张午阳", X = 1911, Y = 3313 }, new Jx2NpcSpot { Name = "焉茹", X = 1783, Y = 3312 }, new Jx2NpcSpot { Name = "莫秋风", X = 1746, Y = 3421 }, new Jx2NpcSpot { Name = "物品保管人", X = 1850, Y = 3429 }, new Jx2NpcSpot { Name = "明月", X = 1749, Y = 3342 }, new Jx2NpcSpot { Name = "集缘真人", X = 1848, Y = 3250 } },
            [319] = new[] { new Jx2NpcSpot { Name = "蓝野鬼", X = 1617, Y = 2890 } },
            [326] = new[] { new Jx2NpcSpot { Name = "九头金凤", X = 1496, Y = 2948 } },
            [350] = new[] { new Jx2NpcSpot { Name = "武器店老板", X = 1425, Y = 2930 }, new Jx2NpcSpot { Name = "药店老板", X = 1393, Y = 2967 }, new Jx2NpcSpot { Name = "杂货店老板", X = 1388, Y = 2899 }, new Jx2NpcSpot { Name = "男装店老板", X = 1381, Y = 2892 }, new Jx2NpcSpot { Name = "女装店老板", X = 1485, Y = 2958 }, new Jx2NpcSpot { Name = "饰品店老板", X = 1402, Y = 2912 }, new Jx2NpcSpot { Name = "物品保管人南", X = 1387, Y = 3065 }, new Jx2NpcSpot { Name = "物品保管人西", X = 1359, Y = 2869 }, new Jx2NpcSpot { Name = "物品保管人北", X = 1532, Y = 2861 }, new Jx2NpcSpot { Name = "车夫南", X = 1351, Y = 3029 }, new Jx2NpcSpot { Name = "车夫西", X = 1326, Y = 2895 }, new Jx2NpcSpot { Name = "车夫北", X = 1522, Y = 2860 }, new Jx2NpcSpot { Name = "捕头", X = 1506, Y = 2997 }, new Jx2NpcSpot { Name = "卓天行", X = 1427, Y = 3023 }, new Jx2NpcSpot { Name = "擂台老板", X = 1598, Y = 2956 }, new Jx2NpcSpot { Name = "金山掌门人", X = 1433, Y = 2769 }, new Jx2NpcSpot { Name = "周末活动大使", X = 1452, Y = 2968 }, new Jx2NpcSpot { Name = "兵马指挥使", X = 1503, Y = 3023 }, new Jx2NpcSpot { Name = "商会老板", X = 1455, Y = 2924 }, new Jx2NpcSpot { Name = "刘铁匠", X = 1415, Y = 2930 }, new Jx2NpcSpot { Name = "莫三", X = 1345, Y = 2924 }, new Jx2NpcSpot { Name = "行脚商人", X = 1437, Y = 2982 }, new Jx2NpcSpot { Name = "藏剑使者", X = 1394, Y = 2850 }, new Jx2NpcSpot { Name = "襄阳太守", X = 1521, Y = 2993 }, new Jx2NpcSpot { Name = "酒楼老板", X = 1527, Y = 2914 }, new Jx2NpcSpot { Name = "方卿", X = 1475, Y = 3084 }, new Jx2NpcSpot { Name = "巫寅", X = 1566, Y = 2987 }, new Jx2NpcSpot { Name = "襄阳郡守", X = 1523, Y = 3000 }, new Jx2NpcSpot { Name = "张影", X = 1464, Y = 3038 }, new Jx2NpcSpot { Name = "莫有为", X = 1423, Y = 3102 }, new Jx2NpcSpot { Name = "镖师", X = 1428, Y = 3070 }, new Jx2NpcSpot { Name = "司马晋元", X = 1445, Y = 2785 }, new Jx2NpcSpot { Name = "韩义", X = 1485, Y = 2824 }, new Jx2NpcSpot { Name = "古默", X = 1482, Y = 2863 }, new Jx2NpcSpot { Name = "千足明", X = 1480, Y = 2904 }, new Jx2NpcSpot { Name = "古老爹", X = 1563, Y = 2896 }, new Jx2NpcSpot { Name = "符沂", X = 1512, Y = 2998 }, new Jx2NpcSpot { Name = "杨宗保", X = 1545, Y = 2931 }, new Jx2NpcSpot { Name = "穆桂英", X = 1545, Y = 2931 }, new Jx2NpcSpot { Name = "骠骑将军郭君鹏", X = 1428, Y = 2816 }, new Jx2NpcSpot { Name = "颜辉", X = 1382, Y = 3015 } },
            [400] = new[] { new Jx2NpcSpot { Name = "武器店老板", X = 1570, Y = 3009 }, new Jx2NpcSpot { Name = "药店老板", X = 1522, Y = 3004 }, new Jx2NpcSpot { Name = "杂货店老板", X = 1510, Y = 2955 }, new Jx2NpcSpot { Name = "男装店老板", X = 1467, Y = 2957 }, new Jx2NpcSpot { Name = "女装店老板", X = 1498, Y = 2968 }, new Jx2NpcSpot { Name = "饰品店老板", X = 1496, Y = 2940 }, new Jx2NpcSpot { Name = "物品保管人北", X = 1553, Y = 2912 }, new Jx2NpcSpot { Name = "物品保管人东", X = 1528, Y = 3111 }, new Jx2NpcSpot { Name = "物品保管人南", X = 1455, Y = 3070 }, new Jx2NpcSpot { Name = "车夫北", X = 1548, Y = 2882 }, new Jx2NpcSpot { Name = "车夫东", X = 1574, Y = 3110 }, new Jx2NpcSpot { Name = "车夫南", X = 1465, Y = 3109 }, new Jx2NpcSpot { Name = "商会老板", X = 1485, Y = 2922 }, new Jx2NpcSpot { Name = "礼官", X = 1506, Y = 2848 }, new Jx2NpcSpot { Name = "酒楼老板", X = 1524, Y = 2893 }, new Jx2NpcSpot { Name = "门派传送人", X = 1547, Y = 2980 }, new Jx2NpcSpot { Name = "郑贯之", X = 1592, Y = 2928 }, new Jx2NpcSpot { Name = "董迦罗", X = 1523, Y = 2848 }, new Jx2NpcSpot { Name = "陈立衡", X = 1470, Y = 2848 }, new Jx2NpcSpot { Name = "刘典", X = 1444, Y = 3021 }, new Jx2NpcSpot { Name = "高升泉", X = 1538, Y = 3049 } },
            [404] = new[] { new Jx2NpcSpot { Name = "柴凰儿", X = 1565, Y = 2720 }, new Jx2NpcSpot { Name = "周子雯", X = 1523, Y = 2717 }, new Jx2NpcSpot { Name = "胡曼成", X = 1569, Y = 2780 }, new Jx2NpcSpot { Name = "和谐", X = 1494, Y = 2748 }, new Jx2NpcSpot { Name = "巧巧", X = 1475, Y = 2840 }, new Jx2NpcSpot { Name = "刘青眉", X = 1542, Y = 2691 }, new Jx2NpcSpot { Name = "扈敏", X = 1597, Y = 2756 }, new Jx2NpcSpot { Name = "柴风儿", X = 1552, Y = 2815 }, new Jx2NpcSpot { Name = "月老", X = 1641, Y = 2604 } },
            [407] = new[] { new Jx2NpcSpot { Name = "白莹莹", X = 1615, Y = 3181 }, new Jx2NpcSpot { Name = "吴言", X = 1594, Y = 3168 }, new Jx2NpcSpot { Name = "柳新竹", X = 1605, Y = 3220 }, new Jx2NpcSpot { Name = "泰光", X = 1556, Y = 3214 }, new Jx2NpcSpot { Name = "熊立", X = 1551, Y = 3266 }, new Jx2NpcSpot { Name = "方猿", X = 1550, Y = 3183 }, new Jx2NpcSpot { Name = "勾册", X = 1572, Y = 3159 }, new Jx2NpcSpot { Name = "西图", X = 1605, Y = 3279 }, new Jx2NpcSpot { Name = "物品保管人", X = 1621, Y = 3250 }, new Jx2NpcSpot { Name = "尤郁", X = 1643, Y = 3232 } },
            [408] = new[] { new Jx2NpcSpot { Name = "苗岭首领", X = 1299, Y = 3141 } },
            [425] = new[] { new Jx2NpcSpot { Name = "武林盟长老百晓生", X = 1788, Y = 3152 }, new Jx2NpcSpot { Name = "益宝斋主管诸葛棋", X = 1792, Y = 3237 }, new Jx2NpcSpot { Name = "藏剑少主叶子丘", X = 1789, Y = 3181 }, new Jx2NpcSpot { Name = "扶苏公子", X = 1673, Y = 3172 }, new Jx2NpcSpot { Name = "少林宝珠金刚", X = 1658, Y = 3217 }, new Jx2NpcSpot { Name = "武当玉面书生陈卓浩", X = 1642, Y = 3229 }, new Jx2NpcSpot { Name = "杨家军教头杨三宝", X = 1646, Y = 3225 }, new Jx2NpcSpot { Name = "丐帮刑堂长老仲开嵘", X = 1740, Y = 3301 }, new Jx2NpcSpot { Name = "唐门玉面蜘蛛唐梦琳", X = 1705, Y = 3315 }, new Jx2NpcSpot { Name = "五毒左护法秦无命", X = 1721, Y = 3300 }, new Jx2NpcSpot { Name = "聚宝阁主管峨嵋莫烟雨", X = 1791, Y = 3225 }, new Jx2NpcSpot { Name = "翠烟绿衣仙子萧楚楚", X = 1750, Y = 3100 }, new Jx2NpcSpot { Name = "明教金毛狮王熊霸天", X = 1719, Y = 3128 }, new Jx2NpcSpot { Name = "昆仑紫霄天师吴不维", X = 1853, Y = 3190 }, new Jx2NpcSpot { Name = "四大名捕之铁面", X = 1792, Y = 3185 }, new Jx2NpcSpot { Name = "四大名捕之绝情", X = 1745, Y = 3409 }, new Jx2NpcSpot { Name = "四大名捕之冰心", X = 1858, Y = 3194 }, new Jx2NpcSpot { Name = "四大名捕之地煞", X = 1939, Y = 3442 }, new Jx2NpcSpot { Name = "物品管理员", X = 1691, Y = 3229 }, new Jx2NpcSpot { Name = "杂货商", X = 1723, Y = 3259 }, new Jx2NpcSpot { Name = "药店老板", X = 1734, Y = 3274 }, new Jx2NpcSpot { Name = "天工巧手刘诗英", X = 1676, Y = 3225 }, new Jx2NpcSpot { Name = "武林盟车夫", X = 1741, Y = 3232 }, new Jx2NpcSpot { Name = "西域车夫", X = 1748, Y = 3202 }, new Jx2NpcSpot { Name = "段和玄", X = 1765, Y = 3204 }, new Jx2NpcSpot { Name = "李继星", X = 1764, Y = 3186 }, new Jx2NpcSpot { Name = "噶钦赤巴", X = 1743, Y = 3176 }, new Jx2NpcSpot { Name = "柳冰清", X = 1743, Y = 3176 }, new Jx2NpcSpot { Name = "叶聿尘", X = 1927, Y = 3050 }, new Jx2NpcSpot { Name = "扶寒", X = 1709, Y = 3196 } },
            [426] = new[] { new Jx2NpcSpot { Name = "紫罗山道长元虚子", X = 1511, Y = 3095 }, new Jx2NpcSpot { Name = "范星澜", X = 1478, Y = 3010 }, new Jx2NpcSpot { Name = "叶孤棠", X = 1556, Y = 3038 }, new Jx2NpcSpot { Name = "聂海风", X = 1519, Y = 2954 }, new Jx2NpcSpot { Name = "李远筹", X = 1545, Y = 2907 }, new Jx2NpcSpot { Name = "袁玉", X = 1493, Y = 3120 }, new Jx2NpcSpot { Name = "塞北双鹰虞默山", X = 1532, Y = 3090 }, new Jx2NpcSpot { Name = "澄信", X = 1533, Y = 3149 }, new Jx2NpcSpot { Name = "无为上人杨胤秋", X = 1664, Y = 3099 }, new Jx2NpcSpot { Name = "方音", X = 1640, Y = 2965 }, new Jx2NpcSpot { Name = "龚慈心", X = 1683, Y = 3118 }, new Jx2NpcSpot { Name = "郎秋水", X = 1599, Y = 3043 }, new Jx2NpcSpot { Name = "薛怀月", X = 1629, Y = 2985 }, new Jx2NpcSpot { Name = "吴念", X = 1558, Y = 2970 }, new Jx2NpcSpot { Name = "沈醉", X = 1581, Y = 2914 }, new Jx2NpcSpot { Name = "清澜", X = 1649, Y = 3138 }, new Jx2NpcSpot { Name = "清文", X = 1659, Y = 3060 }, new Jx2NpcSpot { Name = "车夫", X = 1605, Y = 3175 }, new Jx2NpcSpot { Name = "梅若童", X = 1632, Y = 3082 }, new Jx2NpcSpot { Name = "少阳派药店老板", X = 1549, Y = 3108 }, new Jx2NpcSpot { Name = "文史派药店老板", X = 1629, Y = 3101 }, new Jx2NpcSpot { Name = "少阳派物品保管人", X = 1495, Y = 2990 }, new Jx2NpcSpot { Name = "文史派物品保管人", X = 1626, Y = 2950 } },
            [500] = new[] { new Jx2NpcSpot { Name = "酒楼老板", X = 1700, Y = 3180 }, new Jx2NpcSpot { Name = "武器店老板", X = 1746, Y = 3092 }, new Jx2NpcSpot { Name = "饰品店老板", X = 1721, Y = 3116 }, new Jx2NpcSpot { Name = "男装店老板", X = 1738, Y = 3099 }, new Jx2NpcSpot { Name = "女装店老板", X = 1700, Y = 3114 }, new Jx2NpcSpot { Name = "药店老板", X = 1762, Y = 3091 }, new Jx2NpcSpot { Name = "商会老板", X = 1770, Y = 3186 }, new Jx2NpcSpot { Name = "物品保管人东", X = 1799, Y = 3218 }, new Jx2NpcSpot { Name = "物品保管人南", X = 1656, Y = 3215 }, new Jx2NpcSpot { Name = "物品保管人西", X = 1677, Y = 3095 }, new Jx2NpcSpot { Name = "物品保管人北", X = 1827, Y = 3049 }, new Jx2NpcSpot { Name = "车夫东", X = 1802, Y = 3220 }, new Jx2NpcSpot { Name = "车夫南", X = 1671, Y = 3204 }, new Jx2NpcSpot { Name = "车夫北", X = 1849, Y = 3063 }, new Jx2NpcSpot { Name = "车夫西", X = 1671, Y = 3090 }, new Jx2NpcSpot { Name = "秦天宗", X = 1711, Y = 3239 }, new Jx2NpcSpot { Name = "杨烈", X = 1829, Y = 3144 }, new Jx2NpcSpot { Name = "司马鸣风", X = 1601, Y = 3156 }, new Jx2NpcSpot { Name = "唐葫芦", X = 1674, Y = 3168 }, new Jx2NpcSpot { Name = "波斯商人", X = 1686, Y = 3253 }, new Jx2NpcSpot { Name = "欧阳画", X = 1726, Y = 3261 }, new Jx2NpcSpot { Name = "门派传送人", X = 1750, Y = 3143 }, new Jx2NpcSpot { Name = "叶老", X = 1807, Y = 3125 }, new Jx2NpcSpot { Name = "孙方仁", X = 1807, Y = 3046 }, new Jx2NpcSpot { Name = "拓跋弘", X = 1809, Y = 2994 }, new Jx2NpcSpot { Name = "凤翔太守", X = 1885, Y = 3100 }, new Jx2NpcSpot { Name = "捕头", X = 1893, Y = 3115 }, new Jx2NpcSpot { Name = "唐芊芊", X = 1768, Y = 3257 }, new Jx2NpcSpot { Name = "大考官兔总管", X = 1763, Y = 3126 }, new Jx2NpcSpot { Name = "金牌第一帮使者", X = 1774, Y = 3136 } },
            [503] = new[] { new Jx2NpcSpot { Name = "断臂", X = 1412, Y = 2742 }, new Jx2NpcSpot { Name = "残腿", X = 1588, Y = 2976 } },
            [505] = new[] { new Jx2NpcSpot { Name = "刘三", X = 1482, Y = 2996 }, new Jx2NpcSpot { Name = "西夏法王", X = 1538, Y = 3146 } },
            [506] = new[] { new Jx2NpcSpot { Name = "五行阵使", X = 1325, Y = 2715 }, new Jx2NpcSpot { Name = "独行老驼", X = 1545, Y = 2958 }, new Jx2NpcSpot { Name = "白天成", X = 1554, Y = 2658 } },
            [507] = new[] { new Jx2NpcSpot { Name = "店小二", X = 1660, Y = 3292 }, new Jx2NpcSpot { Name = "孙二琏", X = 1649, Y = 3293 }, new Jx2NpcSpot { Name = "车轮霸王", X = 1791, Y = 3173 }, new Jx2NpcSpot { Name = "春十三娘", X = 1884, Y = 3317 } },
            [508] = new[] { new Jx2NpcSpot { Name = "殷铭", X = 1691, Y = 2962 }, new Jx2NpcSpot { Name = "虬须大汉", X = 1792, Y = 3306 } },
            [509] = new[] { new Jx2NpcSpot { Name = "叶子秋", X = 1551, Y = 3214 }, new Jx2NpcSpot { Name = "周不惑", X = 1597, Y = 3204 }, new Jx2NpcSpot { Name = "秦不智", X = 1578, Y = 3193 }, new Jx2NpcSpot { Name = "马不前", X = 1581, Y = 3248 }, new Jx2NpcSpot { Name = "陈不为", X = 1535, Y = 3229 }, new Jx2NpcSpot { Name = "梅不容", X = 1560, Y = 3272 }, new Jx2NpcSpot { Name = "赵子平", X = 1434, Y = 3305 }, new Jx2NpcSpot { Name = "王不凡", X = 1427, Y = 3441 }, new Jx2NpcSpot { Name = "云曦和", X = 1609, Y = 3216 } },
            [510] = new[] { new Jx2NpcSpot { Name = "药室看守人", X = 1575, Y = 2853 } },
            [511] = new[] { new Jx2NpcSpot { Name = "非常道人", X = 1701, Y = 3365 } },
            [512] = new[] { new Jx2NpcSpot { Name = "昆仑弟子", X = 2061, Y = 3404 } },
            [513] = new[] { new Jx2NpcSpot { Name = "爪王", X = 1464, Y = 2998 }, new Jx2NpcSpot { Name = "守墓人", X = 1591, Y = 3177 } },
            [514] = new[] { new Jx2NpcSpot { Name = "东镇墓将军", X = 1803, Y = 2983 }, new Jx2NpcSpot { Name = "西镇墓将军", X = 1475, Y = 2977 }, new Jx2NpcSpot { Name = "南镇墓将军", X = 1629, Y = 3169 }, new Jx2NpcSpot { Name = "北镇墓将军", X = 1626, Y = 2829 }, new Jx2NpcSpot { Name = "守墓将军", X = 1725, Y = 2866 } },
            [600] = new[] { new Jx2NpcSpot { Name = "穆义", X = 1548, Y = 2977 }, new Jx2NpcSpot { Name = "萧天佑", X = 1559, Y = 2877 } },
            [601] = new[] { new Jx2NpcSpot { Name = "部落守卫", X = 1575, Y = 2859 } },
            [602] = new[] { new Jx2NpcSpot { Name = "饶麟", X = 1576, Y = 3028 } },
            [608] = new[] { new Jx2NpcSpot { Name = "完颜宗翰", X = 1447, Y = 2800 }, new Jx2NpcSpot { Name = "颜希尹", X = 1386, Y = 3002 }, new Jx2NpcSpot { Name = "药店老板", X = 1929, Y = 3288 }, new Jx2NpcSpot { Name = "完颜阿骨打", X = 1477, Y = 2998 }, new Jx2NpcSpot { Name = "银术可", X = 1339, Y = 3018 }, new Jx2NpcSpot { Name = "完颜娄室", X = 1470, Y = 2972 }, new Jx2NpcSpot { Name = "阿离", X = 1522, Y = 2922 }, new Jx2NpcSpot { Name = "阿不罕", X = 1409, Y = 2928 }, new Jx2NpcSpot { Name = "物品保管人", X = 1981, Y = 3262 }, new Jx2NpcSpot { Name = "车夫", X = 1857, Y = 3236 }, new Jx2NpcSpot { Name = "杨门小将", X = 1585, Y = 3358 } },
            [5074] = new[] { new Jx2NpcSpot { Name = "拜火教第一传道者", X = 1485, Y = 3140 }, new Jx2NpcSpot { Name = "拜火教第二传道者", X = 1568, Y = 3132 }, new Jx2NpcSpot { Name = "拜火教第三传道者", X = 1642, Y = 3086 }, new Jx2NpcSpot { Name = "拜火教第四传道者", X = 1511, Y = 3393 }, new Jx2NpcSpot { Name = "拜火教第五传道者", X = 1557, Y = 3297 }, new Jx2NpcSpot { Name = "拜火教第六传道者", X = 1688, Y = 3260 }, new Jx2NpcSpot { Name = "拜火教第七传道者", X = 1545, Y = 3505 }, new Jx2NpcSpot { Name = "拜火教第八传道者", X = 1715, Y = 3572 }, new Jx2NpcSpot { Name = "拜火教第九传道者", X = 1766, Y = 3469 }, new Jx2NpcSpot { Name = "车夫", X = 1704, Y = 3359 }, new Jx2NpcSpot { Name = "药店老板", X = 1655, Y = 3305 }, new Jx2NpcSpot { Name = "物品管理员", X = 1593, Y = 3347 }, new Jx2NpcSpot { Name = "折冲镖局镖头项龙", X = 1614, Y = 3330 }, new Jx2NpcSpot { Name = "闪加", X = 1676, Y = 3326 }, new Jx2NpcSpot { Name = "赛东恩", X = 1621, Y = 3412 }, new Jx2NpcSpot { Name = "喇赤", X = 1594, Y = 3373 } },
            [5075] = new[] { new Jx2NpcSpot { Name = "西夏明门第一传道者", X = 1167, Y = 2665 }, new Jx2NpcSpot { Name = "西夏明门第二传道者", X = 1362, Y = 2727 }, new Jx2NpcSpot { Name = "西夏明门第三传道者", X = 1528, Y = 2735 }, new Jx2NpcSpot { Name = "西夏明门第四传道者", X = 1232, Y = 2918 }, new Jx2NpcSpot { Name = "西夏明门第五传道者", X = 1360, Y = 2915 }, new Jx2NpcSpot { Name = "西夏明门第六传道者", X = 1559, Y = 2920 }, new Jx2NpcSpot { Name = "西夏明门第七传道者", X = 1179, Y = 3138 }, new Jx2NpcSpot { Name = "西夏明门第八传道者", X = 1352, Y = 3140 }, new Jx2NpcSpot { Name = "西夏明门第九传道者", X = 1424, Y = 3152 }, new Jx2NpcSpot { Name = "车夫", X = 1486, Y = 2681 }, new Jx2NpcSpot { Name = "药店老板", X = 1434, Y = 2618 }, new Jx2NpcSpot { Name = "物品管理员", X = 1462, Y = 2706 }, new Jx2NpcSpot { Name = "折冲镖局镖头项天", X = 1467, Y = 2643 }, new Jx2NpcSpot { Name = "李德翊", X = 1406, Y = 2645 }, new Jx2NpcSpot { Name = "李德庆", X = 1465, Y = 2585 }, new Jx2NpcSpot { Name = "李元亮", X = 1523, Y = 2631 } },
            [5076] = new[] { new Jx2NpcSpot { Name = "女真第一传道者", X = 1737, Y = 3392 }, new Jx2NpcSpot { Name = "女真第二传道者", X = 1826, Y = 3398 }, new Jx2NpcSpot { Name = "女真第三传道者", X = 1891, Y = 3346 }, new Jx2NpcSpot { Name = "女真第四传道者", X = 1713, Y = 3504 }, new Jx2NpcSpot { Name = "女真第五传道者", X = 1794, Y = 3483 }, new Jx2NpcSpot { Name = "女真第六传道者", X = 1893, Y = 3467 }, new Jx2NpcSpot { Name = "女真第七传道者", X = 1629, Y = 3505 }, new Jx2NpcSpot { Name = "女真第八传道者", X = 1693, Y = 3593 }, new Jx2NpcSpot { Name = "女真第九传道者", X = 1745, Y = 3628 }, new Jx2NpcSpot { Name = "车夫", X = 1861, Y = 3596 }, new Jx2NpcSpot { Name = "药店老板", X = 1815, Y = 3664 }, new Jx2NpcSpot { Name = "物品管理员", X = 1906, Y = 3564 }, new Jx2NpcSpot { Name = "折冲镖局镖头项龙", X = 1836, Y = 3678 }, new Jx2NpcSpot { Name = "沐阳程风", X = 1930, Y = 3581 }, new Jx2NpcSpot { Name = "忽松吉针", X = 1877, Y = 3585 }, new Jx2NpcSpot { Name = "哈西", X = 1846, Y = 3663 } },
            [5077] = new[] { new Jx2NpcSpot { Name = "车夫", X = 1623, Y = 3348 }, new Jx2NpcSpot { Name = "摸金校尉曹啸天", X = 1599, Y = 3365 }, new Jx2NpcSpot { Name = "云中仙子", X = 1579, Y = 3359 }, new Jx2NpcSpot { Name = "折冲社真冲散人", X = 1641, Y = 3365 }, new Jx2NpcSpot { Name = "云中军需官", X = 1770, Y = 3310 }, new Jx2NpcSpot { Name = "寻宝人", X = 1770, Y = 3265 }, new Jx2NpcSpot { Name = "李纲", X = 1529, Y = 3402 }, new Jx2NpcSpot { Name = "大理寺李君节", X = 1529, Y = 3402 }, new Jx2NpcSpot { Name = "故衣会顾希", X = 1603, Y = 3389 }, new Jx2NpcSpot { Name = "被通缉的袁飞云", X = 1603, Y = 3218 }, new Jx2NpcSpot { Name = "狂侠沈风", X = 1539, Y = 3386 }, new Jx2NpcSpot { Name = "无花和尚", X = 1561, Y = 3408 }, new Jx2NpcSpot { Name = "剑影拓拔残雪", X = 1554, Y = 3423 }, new Jx2NpcSpot { Name = "连珠仙子胧月", X = 1558, Y = 3452 } },
            [5078] = new[] { new Jx2NpcSpot { Name = "红莲山军需官", X = 1774, Y = 2954 } },
            [5079] = new[] { new Jx2NpcSpot { Name = "前线士官", X = 4195, Y = 10799 }, new Jx2NpcSpot { Name = "李念瑶", X = 4160, Y = 10992 }, new Jx2NpcSpot { Name = "神仙府宋其情", X = 4077, Y = 11263 }, new Jx2NpcSpot { Name = "莫大婶", X = 4091, Y = 11276 }, new Jx2NpcSpot { Name = "小桃叶", X = 4220, Y = 10941 }, new Jx2NpcSpot { Name = "七叶冰心莲晶石", X = 4217, Y = 11038 }, new Jx2NpcSpot { Name = "葬雪城颜希尹", X = 4200, Y = 11112 }, new Jx2NpcSpot { Name = "周老板", X = 4240, Y = 10921 } },
            [5300] = new[] { new Jx2NpcSpot { Name = "治理官", X = 1791, Y = 3477 }, new Jx2NpcSpot { Name = "西门鑫", X = 1599, Y = 3555 }, new Jx2NpcSpot { Name = "南宫慧", X = 1802, Y = 3727 }, new Jx2NpcSpot { Name = "北堂域", X = 1783, Y = 3402 }, new Jx2NpcSpot { Name = "东方素", X = 1938, Y = 3533 }, new Jx2NpcSpot { Name = "唐慎微", X = 1857, Y = 3403 }, new Jx2NpcSpot { Name = "贾富贵", X = 1748, Y = 3539 }, new Jx2NpcSpot { Name = "贾富贵的箱子", X = 1671, Y = 3550 }, new Jx2NpcSpot { Name = "李仕", X = 1793, Y = 3739 }, new Jx2NpcSpot { Name = "黎沅芷", X = 1742, Y = 3658 }, new Jx2NpcSpot { Name = "商人甲", X = 1854, Y = 3472 }, new Jx2NpcSpot { Name = "商人乙", X = 1645, Y = 3625 }, new Jx2NpcSpot { Name = "商人丙", X = 1876, Y = 3621 }, new Jx2NpcSpot { Name = "商人丁", X = 1752, Y = 3446 }, new Jx2NpcSpot { Name = "西城区出城守卫", X = 1650, Y = 3423 }, new Jx2NpcSpot { Name = "封印的藏书阁", X = 1784, Y = 3468 }, new Jx2NpcSpot { Name = "答谢晚宴举办地", X = 1716, Y = 3536 }, new Jx2NpcSpot { Name = "北城区出城守卫", X = 1943, Y = 3407 } },
            [5301] = new[] { new Jx2NpcSpot { Name = "特派官员", X = 1523, Y = 3160 }, new Jx2NpcSpot { Name = "矿工", X = 1432, Y = 2955 }, new Jx2NpcSpot { Name = "伐木工", X = 1420, Y = 3115 }, new Jx2NpcSpot { Name = "镖车守卫", X = 1434, Y = 2837 }, new Jx2NpcSpot { Name = "资源收集官", X = 1515, Y = 3157 }, new Jx2NpcSpot { Name = "入城守卫", X = 1585, Y = 3171 }, new Jx2NpcSpot { Name = "封印的藏书阁", X = 1532, Y = 3168 }, new Jx2NpcSpot { Name = "珍珠商人", X = 1534, Y = 3189 } },
            [5308] = new[] { new Jx2NpcSpot { Name = "入城守卫", X = 1390, Y = 3227 }, new Jx2NpcSpot { Name = "重锦", X = 1409, Y = 3237 }, new Jx2NpcSpot { Name = "哭泣的幼童", X = 1463, Y = 3164 }, new Jx2NpcSpot { Name = "茶水铺老板", X = 1394, Y = 3220 }, new Jx2NpcSpot { Name = "包子铺老板", X = 1419, Y = 3206 }, new Jx2NpcSpot { Name = "幼童关押地", X = 1480, Y = 2977 }, new Jx2NpcSpot { Name = "封印的藏书阁", X = 1440, Y = 3226 }, new Jx2NpcSpot { Name = "留守老人", X = 1582, Y = 2939 } },
            [5310] = new[] { new Jx2NpcSpot { Name = "留守老人", X = 1499, Y = 3197 }, new Jx2NpcSpot { Name = "恢复身份的重锦", X = 1457, Y = 3028 }, new Jx2NpcSpot { Name = "城门防御", X = 1400, Y = 3001 }, new Jx2NpcSpot { Name = "敌军将旗", X = 1355, Y = 2882 }, new Jx2NpcSpot { Name = "锦城百姓黎沅芷", X = 1368, Y = 3156 } },
            [5604] = new[] { new Jx2NpcSpot { Name = "募兵军官", X = 1469, Y = 2731 }, new Jx2NpcSpot { Name = "统领", X = 1344, Y = 2870 }, new Jx2NpcSpot { Name = "杨无痕", X = 1380, Y = 2916 }, new Jx2NpcSpot { Name = "刀兵区", X = 1534, Y = 2973 }, new Jx2NpcSpot { Name = "枪兵区", X = 1431, Y = 3119 }, new Jx2NpcSpot { Name = "弩兵区", X = 1310, Y = 3042 }, new Jx2NpcSpot { Name = "罗天", X = 1448, Y = 2785 }, new Jx2NpcSpot { Name = "展鸿", X = 1310, Y = 2850 }, new Jx2NpcSpot { Name = "敌军将领", X = 1337, Y = 2738 } },
            [6000] = new[] { new Jx2NpcSpot { Name = "段轻侯", X = 1587, Y = 2726 }, new Jx2NpcSpot { Name = "镇远镖局镖头", X = 1624, Y = 2784 }, new Jx2NpcSpot { Name = "车夫", X = 1588, Y = 2724 }, new Jx2NpcSpot { Name = "大理皇族统军", X = 1558, Y = 2745 }, new Jx2NpcSpot { Name = "药店", X = 1547, Y = 2755 }, new Jx2NpcSpot { Name = "物品保管员", X = 1607, Y = 2818 }, new Jx2NpcSpot { Name = "段心怡", X = 1573, Y = 2770 }, new Jx2NpcSpot { Name = "段碧", X = 1594, Y = 2779 }, new Jx2NpcSpot { Name = "段和丰", X = 1620, Y = 2803 }, new Jx2NpcSpot { Name = "段玉儿", X = 1611, Y = 2808 }, new Jx2NpcSpot { Name = "段轻人", X = 1591, Y = 2796 } },
            [6100] = new[] { new Jx2NpcSpot { Name = "局本格贵", X = 1694, Y = 3603 }, new Jx2NpcSpot { Name = "镇远镖局镖头", X = 1723, Y = 3629 }, new Jx2NpcSpot { Name = "车夫", X = 1645, Y = 3731 }, new Jx2NpcSpot { Name = "乃东郭聂", X = 1656, Y = 3605 }, new Jx2NpcSpot { Name = "赞普堪布", X = 1675, Y = 3638 }, new Jx2NpcSpot { Name = "物品保管员", X = 1646, Y = 3667 }, new Jx2NpcSpot { Name = "都松吉瓦", X = 1675, Y = 3698 }, new Jx2NpcSpot { Name = "达西翁则", X = 1606, Y = 3658 }, new Jx2NpcSpot { Name = "药店", X = 1618, Y = 3695 }, new Jx2NpcSpot { Name = "李元珍", X = 1593, Y = 3669 }, new Jx2NpcSpot { Name = "萨迦宁布", X = 1593, Y = 3682 } },
            [6200] = new[] { new Jx2NpcSpot { Name = "镇远镖局镖头", X = 1465, Y = 2648 }, new Jx2NpcSpot { Name = "车夫", X = 1483, Y = 2681 }, new Jx2NpcSpot { Name = "李继明", X = 1481, Y = 2590 }, new Jx2NpcSpot { Name = "李德庆", X = 1408, Y = 2647 }, new Jx2NpcSpot { Name = "李元亮", X = 1519, Y = 2632 }, new Jx2NpcSpot { Name = "药店", X = 1437, Y = 2618 }, new Jx2NpcSpot { Name = "李元旭", X = 1420, Y = 2632 }, new Jx2NpcSpot { Name = "李德翊", X = 1409, Y = 2645 } },
            [6300] = new[] { new Jx2NpcSpot { Name = "天启", X = 1358, Y = 3259 }, new Jx2NpcSpot { Name = "镖局联盟声望使", X = 1358, Y = 3259 }, new Jx2NpcSpot { Name = "车夫", X = 1391, Y = 3255 }, new Jx2NpcSpot { Name = "武林盟枯木大师", X = 1391, Y = 3255 }, new Jx2NpcSpot { Name = "踏云", X = 1399, Y = 3258 }, new Jx2NpcSpot { Name = "六扇门声望使", X = 1399, Y = 3258 }, new Jx2NpcSpot { Name = "钱夫人", X = 1334, Y = 3134 }, new Jx2NpcSpot { Name = "林嘉诚", X = 1341, Y = 3126 }, new Jx2NpcSpot { Name = "商会宝物管理员", X = 1348, Y = 3121 }, new Jx2NpcSpot { Name = "商会联盟声望使", X = 1399, Y = 3258 } },
        };
    }
}
