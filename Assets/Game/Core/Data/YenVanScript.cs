// Kịch bản boss của Kiếm Đãng Yến Vân (vòng A6 tới A10, docs/thiet-ke/kiem-dang-yen-van.md mục 2.3 và 6): mốc giây theo MkOnceProcedure của
// script/missions/jiandangyanyun/stage/tstage0x.lua, số theo script chiêu script/skill/外传新增/剑荡燕云/*.lua (damage_factor_z ở cấp chiêu
// 10 của bản Thường, cấp 20 của bản Anh Hùng). Bộ chạy chung ở Sim/Game.YenVan.Script.cs đọc các bảng này, không có vòng lặp riêng cho từng ải.
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>
    /// Một bước của kịch bản: mốc giây trong vòng (At, −1 là không theo giây) hay mốc máu của boss (Hp, phần sinh lực còn lại 0..1, −1 là
    /// không theo máu; mỗi trận phát một lần), người ra chiêu (khóa YenVan.NPC), hành động (khóa của bộ chạy), câu nói kèm (null là không)
    /// </summary>
    public sealed class YvStep { public double At = -1, Hp = -1; public string Who, Act, Say; }

    /// <summary>
    /// Kịch bản của một pha: độ dài vòng (giây; hết vòng thì chạy lại từ đầu, trừ khi đang giữ vòng như Dục Hỏa Trùng Sinh) và các bước. Boss
    /// của pha (khóa YenVan.NPC); hạ hết thì sang pha kế, hết pha thì qua ải. Start là hành động lúc pha bắt đầu (null là không có)
    /// </summary>
    public sealed class YvPhase { public string[] Bosses; public double Loop; public YvStep[] Steps; public string Start; }

    public static class YenVanScript
    {
        static YvStep T(double at, string who, string act, string say = null) => new YvStep { At = at, Who = who, Act = act, Say = say };

        /// <summary>Kịch bản theo ải (chỉ số 1 tới 6), mỗi ải một hay nhiều pha</summary>
        public static readonly Dictionary<int, YvPhase[]> STAGES = new Dictionary<int, YvPhase[]>
        {
            // Ải 1 (tstage01.lua): vòng 5 s Hỏa Quyền, 10 s Đại Viêm Giới + Bất Tri Hỏa, 20 s, 25 s lặp lại, 30 s Dục Hỏa Trùng Sinh (không ra từ
            // giây 240 của trận); vòng mới khi hết hộ tống, hay khi đã qua 120 giây mà không còn việc chờ. Thanh Diên nhắc tránh Hỏa Quyền ở 4 s, 19 s
            [1] = new[]
            {
                new YvPhase { Bosses = new[] { "zr" }, Loop = 120, Steps = new[]
                {
                    T(4, "qy", "say", "Mau tránh Hỏa Quyền!"), T(5, "zr", "hoaquyen"), T(10, "zr", "daiviem"), T(10, "zr", "batrihoa"),
                    T(19, "qy", "say", "Mau tránh Hỏa Quyền!"), T(20, "zr", "hoaquyen"), T(25, "zr", "daiviem"), T(25, "zr", "batrihoa"),
                    T(30, "zr", "duchoa", "Lửa sẽ ban cho ta sức mạnh vô biên!"),
                } },
            },
            // Ải 2 (tstage02.lua): vòng 60 giây
            [2] = new[]
            {
                new YvPhase { Bosses = new[] { "yy" }, Loop = 60, Steps = new[]
                {
                    T(3, "yy", "loihong"), T(5, "yy", "khongthien"), T(13, "yy", "loihong"), T(18, "yy", "khongthien"), T(28, "yy", "khongthien"),
                    T(38, "yy", "loihong"), T(43, "yy", "loihong"), T(48, "yy", "hacquan", "Hãy nếm mùi lợi hại của cơ quan!"),
                } },
            },
            // Ải 3 (tstage03.lua): Tô Tuệ Nhàn định thân đánh trước, Phương Thắng và Tô Y Y đứng làm NPC; hạ nàng thì Phương Thắng vào trận; hạ
            // hắn thì cả hai sống lại cùng đánh (hai vòng song song trong một vòng 10 giây); hạ đủ cả hai thì Tô Y Y vào trận với Tiêu Diệt (mất
            // phần trăm sinh lực mỗi giây, cứ 15 giây tăng 1)
            [3] = new[]
            {
                new YvPhase { Bosses = new[] { "shx" }, Loop = 10, Start = "troi", Steps = new[] { T(3, "shx", "docdiem"), T(6, "shx", "yenvu") } },
                new YvPhase { Bosses = new[] { "fj" }, Loop = 10, Steps = new[] { T(5, "fj", "thaptu"), T(7, "fj", "tuquang"), T(7, "fj", "banghoan") } },
                new YvPhase { Bosses = new[] { "shx", "fj" }, Loop = 10, Steps = new[]
                {
                    T(3, "shx", "docdiem"), T(7, "shx", "yenvu"), T(3, "fj", "thaptu"), T(7, "fj", "tuquang"), T(7, "fj", "banghoan"),
                } },
                new YvPhase { Bosses = new[] { "syy" }, Loop = 60, Start = "tieudiet", Steps = new YvStep[0] },
            },
            // Ải 4 (tstage04.lua): vòng 48 giây
            [4] = new[]
            {
                new YvPhase { Bosses = new[] { "sl" }, Loop = 48, Steps = new[]
                {
                    T(5, "sl", "lucdao"), T(10, "sl", "huyettri", "Kẻ làm việc ác, trụy lạc địa ngục"), T(20, "sl", "thienma", "Liên đài phật quang, hàng phục kẻ ác"),
                    T(30, "sl", "baoluan_niem"), T(35, "sl", "baoluan"), T(45, "sl", "thienma", "Liên đài phật quang, hàng phục kẻ ác"),
                } },
            },
            // Ải 6, Sao chép (tstage06.lua): năm boss Sao chép cùng ra, đánh như quái thường. Lục Đạo Luân Hồi mỗi 20 giây (MkOnceProcedure) chỉ
            // chạy khi tìm thấy Tư Mã Minh Phong, người mà chỉ ải 4 dựng ra; Sao chép nhảy thẳng từ ải 1 sang ải 6, lời gọi trong Init đã bị chú
            // thích bỏ, nên trên server chiêu này không bao giờ ra và game cũng không có [Đ]
            [6] = new[]
            {
                new YvPhase { Bosses = new[] { "zr", "yy", "syy", "sl", "hy" }, Loop = 20, Steps = new YvStep[0] },
            },
            // Ải 5 (tstage05.lua): vòng 62 giây; Xử Quyết 6 giây sau Tử Vong Tuyên Cáo cùng lúc Kim Bài hiện, hoa hồng 5 giây sau đó; Kim Ô 8 lần cách 3 giây
            [5] = new[]
            {
                new YvPhase { Bosses = new[] { "hy" }, Loop = 62, Steps = new[]
                {
                    T(5, "hy", "tuvong", "Tà ác trong lòng chính là nguồn gốc trụy lạc."), T(24, "hy", "kimo"), T(48, "hy", "tamma"),
                } },
            },
        };

        /* ---------- Số của chiêu: (bản Thường cấp 10, bản Anh Hùng cấp 20) ---------- */
        /// <summary>Sát thương cộng thẳng của chiêu boss (damage_factor_z) theo khóa hành động; chiêu theo phần trăm ghi ở hằng số riêng</summary>
        public static readonly Dictionary<string, (double Normal, double Hero)> DMG = new Dictionary<string, (double, double)>
        {
            ["hoaquyen"] = (20000, 60000),      // 1785 火拳, kèm đánh ngã
            ["daiviem"] = (6000, 20000),        // 1787 大炎戒, mỗi 6 khung trong 72 khung
            ["batrihoa"] = (30000, 400000),     // 1786 不知火 đánh dấu 54 khung rồi nổ 1788 不知火爆
            ["duongviem"] = (20000, 60000),     // 1783 阳炎 của Hộ Tống Hắc Dầu, mỗi 8 giây
            ["loihong"] = (5000, 10000),        // 2105 雷吼
            ["thuonghoa"] = (2000, 20000),      // 2107 苍火, mỗi giây trong 6 giây, chậm 50%
            ["docdiem"] = (8000, 20000),        // 1792 毒焰, mỗi giây trong 3 giây
            ["yenvu"] = (7000, 15000),          // 1793 烟雨迷离标记 rồi 1791 烟雨迷离伤害, mỗi giây trong 3 giây
            ["thaptu"] = (4000, 8000),          // 1789 十字墙 (damage_reserved 60000 trong 15 giây) [Đ: quy ra mỗi giây]
            ["tuquang"] = (10000, 20000),       // 2110 死光 của Kiến Đen
            ["banghoan"] = (10000, 20000),      // 1790 冰环标记 rồi 2109 冰环伤害, choáng 3 giây
            ["lucdao"] = (10000, 30000),        // 1801 六道轮回 lan từ người mang dấu
            ["huyettri"] = (10000, 10000),      // 2121 血池地狱 rồi 2122, mỗi giây trong 4 giây
            ["thienma"] = (600000, 900000),     // 2120 天魔降伏, báo trước 2123
            ["kimo"] = (10000, 10000),          // 2116 金乌普照
        };
        /// <summary>Không Thiền: người bị Dạ Oanh hiện cạnh mất chừng này phần sinh lực tối đa (35% Thường, 50% Anh Hùng), bị trói 3 giây</summary>
        public const double KHONGTHIEN_N = 0.35, KHONGTHIEN_H = 0.5;
        /// <summary>Lôi Hống: trong 10 giây sau khi trúng, đòn kế tiếp của boss làm mất thêm chừng này phần sinh lực tối đa (2119 雷吼子子, 25% / 40%)</summary>
        public const double LOIHONG_N = 0.25, LOIHONG_H = 0.4;
        /// <summary>Dục Hỏa Trùng Sinh: mỗi Hộ Tống chạm boss thì boss hồi chừng này phần sinh lực tối đa (5% / 15%)</summary>
        public const double DUCHOA_N = 0.05, DUCHOA_H = 0.15;
        /// <summary>Tiêu Diệt: mất phần trăm sinh lực tối đa mỗi giây lúc đầu (2% / 3,3%), cứ 15 giây tăng thêm 1%</summary>
        public const double TIEUDIET_N = 0.02, TIEUDIET_H = 0.033, TIEUDIET_STEP = 0.01, TIEUDIET_FIRST = 5, TIEUDIET_EVERY = 15;
        /// <summary>Tử Vong Tuyên Cáo: mất phần trăm sinh lực tối đa mỗi giây trong 6 giây (10% / 20%); Xử Quyết 150% sinh lực tối đa (cấp 20 ở cả hai bản)</summary>
        public const double TUVONG_N = 0.10, TUVONG_H = 0.20, TUVONG_T = 6, XUQUYET = 1.5;
        /// <summary>Lục Đạo Luân Hồi: làm chậm người đứng gần người mang dấu (30% / 60%)</summary>
        public const double LUCDAO_SLOW_N = 0.3, LUCDAO_SLOW_H = 0.6;
        /// <summary>
        /// Thiên Vũ Bảo Luân [Đ]: năm biến thể của server (1796 tới 1800) giảm thuộc tính 1000 điểm và giảm lực đánh, tốc đánh, bạo kích; game quy
        /// về một trạng thái 300 giây giảm lực đánh 30% (Thường) / 80% (Anh Hùng) và chậm 20%, Bát Vân Kiếm gỡ
        /// </summary>
        public const double BAOLUAN_N = 0.3, BAOLUAN_H = 0.8, BAOLUAN_T = 300, BAOLUAN_SLOW = 0.2;
        /// <summary>
        /// Hoa Thánh Chúc Phúc: hoa Đỏ, Lam tăng sát thương 100% (Thường) / 250% (Anh Hùng) trong 10 giây; hoa Vàng tăng 1000 / 2500 điểm sát thương,
        /// game quy ra tăng lực đánh 50% / 125% [Đ]
        /// </summary>
        public const double HOA_N = 1.0, HOA_H = 2.5, HOA_VANG_N = 0.5, HOA_VANG_H = 1.25, HOA_T = 10;

        /* ---------- Thời gian, bán kính (ô sim; một ô thế giới của server chừng một phần ba ô sim) [Đ] ---------- */
        /// <summary>Hỏa Quyền, Lôi Hống: đạn bay tới người bị nhắm, game vẽ thành vùng báo trước 1 giây ở chỗ người đó (né được)</summary>
        public const double BOLT_DELAY = 1.0, BOLT_R = 1.3;
        /// <summary>Đại Viêm Giới: vòng lửa quanh boss 4 giây, báo trước 0,8 giây</summary>
        public const double DAIVIEM_R = 3.2, DAIVIEM_DELAY = 0.8, DAIVIEM_T = 4, DAIVIEM_EVERY = 1.0 / 3;
        /// <summary>Bất Tri Hỏa: ba điểm trong 11 điểm cố định, đánh dấu 3 giây rồi nổ</summary>
        public const double BATRIHOA_R = 2.4, BATRIHOA_DELAY = 3;
        /// <summary>Dương Viêm của Hộ Tống: vùng quanh hộ tống, báo trước 1 giây, cứ 8 giây một lần, lần đầu sau 2 giây</summary>
        public const double DUONGVIEM_R = 2.5, DUONGVIEM_EVERY = 8, DUONGVIEM_FIRST = 2;
        /// <summary>
        /// Hộ Tống chạm boss khi đứng trong chừng này ô (5 ô thế giới); Hộ Tống đi chừng này ô chim bay mỗi giây (server tốc 3, boss 20) [Đ]; điểm
        /// ra cách boss không quá DUCHOA_FAR ô thì bỏ (điểm trên bệ đá kéo về mép bệ có thể trùng chỗ boss)
        /// </summary>
        public const double DUCHOA_TOUCH = 1.8, HSY_SPD = 1.0, DUCHOA_FAR = 5;
        /// <summary>Không Thiền: boss biến đi sau 2 giây, hiện lại 3 giây sau đó; quạ sống 20 giây</summary>
        public const double KHONGTHIEN_LEAVE = 2, KHONGTHIEN_BACK = 5, QUA_LIFE = 20;
        /// <summary>Hắc Quan sống 15 giây, nối Hắc Quan kênh chừng này giây (DoWait của server) [Đ]; Thương Hỏa phong chiêu 5 phút, vùng cháy 6 giây</summary>
        public const double HACQUAN_LIFE = 15, HACQUAN_CHANNEL = 1.5, THUONGHOA_T = 300, THUONGHOA_BURN = 6, THUONGHOA_R = 1.7;
        /// <summary>Độc Diễm: vùng quanh Tô Tuệ Nhàn 3 giây, kéo mọi người về sát nàng; Yên Vũ Mê Ly đánh dấu 2 giây rồi vùng 3 giây</summary>
        public const double DOCDIEM_R = 3.7, DOCDIEM_T = 3, YENVU_R = 1.7, YENVU_DELAY = 2, YENVU_T = 3;
        /// <summary>Thập Tự Tường: tường ở chỗ người bị nhắm, báo trước 1,5 giây, đứng 5 giây; Tử Quang: Kiến Đen đứng 8 giây, vùng quanh kiến báo trước 1 giây</summary>
        public const double THAPTU_R = 1.6, THAPTU_DELAY = 1.5, THAPTU_T = 5, KIEN_LIFE = 8, TUQUANG_R = 3, TUQUANG_DELAY = 1;
        /// <summary>Băng Hoàn: đánh dấu 3 giây rồi nổ ở chỗ người đó, choáng 3 giây</summary>
        public const double BANGHOAN_R = 2.3, BANGHOAN_DELAY = 3, BANGHOAN_STUN = 3;
        /// <summary>
        /// Lục Đạo Luân Hồi: 5 người mang dấu 10 giây, cứ LUCDAO_EVERY giây (đạn 1801 sống 54 khung) [Đ] đánh người đứng trong chừng này ô quanh
        /// họ (đạn rộng 11 ô thế giới)
        /// </summary>
        public const double LUCDAO_T = 10, LUCDAO_R = 3.7, LUCDAO_EVERY = 3;
        /// <summary>Huyết Trì: vùng ở chỗ người bị nhắm mỗi giây trong 4 giây, báo trước 1 giây</summary>
        public const double HUYETTRI_R = 3.7, HUYETTRI_N = 4;
        /// <summary>Thiên Ma Hàng Phục: vùng quanh boss báo trước 1,8 giây (2123 sống 32 khung)</summary>
        public const double THIENMA_R = 5, THIENMA_DELAY = 1.8;
        /// <summary>Bát Vân Kiếm sống 10 giây</summary>
        public const double KIEM_LIFE = 10;
        /// <summary>
        /// Xử Quyết (2124: đạn sống 18 khung, tan khi chạm người đầu tiên, 150% sinh lực tối đa) [Đ]: game cho đạn đánh sau chừng này giây kể từ
        /// lúc Kim Bài hiện để người chơi kịp cầm, trúng người gần boss nhất trong XUQUYET_R ô. Kim Bài sống 7 giây, cầm thì vô địch 10 giây; hoa
        /// sống 6 giây
        /// </summary>
        public const double XUQUYET_DELAY = 3, XUQUYET_R = 6, KIMBAI_LIFE = 7, KIMBAI_INV = 10, HOA_LIFE = 6;
        /// <summary>Kim Ô Phổ Chiếu: 8 lần cách 3 giây, mỗi lần vùng ở chỗ một người, báo trước 1 giây; Tâm Ma: 8 bản sao sống 15 giây</summary>
        public const double KIMO_N = 8, KIMO_EVERY = 3, KIMO_R = 1.7, TAMMA_N = 8, TAMMA_LIFE = 15;
        /// <summary>Đứng trong chừng này ô quanh vật bấm (Hắc Quan, Bát Vân Kiếm, Kim Bài, hoa) mới bấm được (server: 8 ô thế giới)</summary>
        public const double USE_R = 2.7;
        /// <summary>Auto chỉ tới hoa hồng trong chừng này ô quanh mình (hoa sống 6 giây)</summary>
        public const double HOA_NEAR = 10;

        /// <summary>Tên chiêu hiện ở nhật ký, theo bản Việt của server</summary>
        public static readonly Dictionary<string, string> NAME = new Dictionary<string, string>
        {
            ["hoaquyen"] = "Hỏa Quyền", ["daiviem"] = "Đại Viêm Giới", ["batrihoa"] = "Bất Tri Hỏa", ["duchoa"] = "Dục Hỏa Trùng Sinh", ["duongviem"] = "Dương Viêm",
            ["loihong"] = "Lôi Hống", ["khongthien"] = "Không Thiền", ["hacquan"] = "Thương Hỏa", ["thuonghoa"] = "Thương Hỏa", ["docdiem"] = "Độc Diễm",
            ["yenvu"] = "Yên Vũ Mê Ly", ["thaptu"] = "Thập Tự Tường", ["tuquang"] = "Tử Quang", ["banghoan"] = "Băng Hoàn", ["tieudiet"] = "Tiêu Diệt",
            ["lucdao"] = "Lục Đạo Luân Hồi", ["huyettri"] = "Huyết Trì Địa Ngục", ["thienma"] = "Thiên Ma Hàng Phục", ["baoluan"] = "Thiên Vũ Bảo Luân",
            ["tuvong"] = "Tử Vong Tuyên Cáo", ["xuquyet"] = "Xử Quyết", ["kimo"] = "Kim Ô Phổ Chiếu", ["tamma"] = "Tâm Ma Huyễn Tượng", ["hoathanh"] = "Hoa Thánh Chúc Phúc",
        };
    }
}
