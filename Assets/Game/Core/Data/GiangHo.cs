// Giang hồ 100 người chơi ảo (chủ dự án duyệt 23/12/2026, trang https://claude.ai/artifact/Wwonw2sHw24L51okeYPY6r, thiết kế
// docs/thiet-ke/giang-ho.md). Dàn bot gồm 40 người của tổ đội (Data/Bots.cs, giữ id, tên, phái, nhánh) cộng 60 người mới, mỗi phái 10.
// Tính cách, kiểu lịch, kiểu gõ sinh từ băm id nên cố định giữa các lần chạy; cấp, tiền, việc đang làm nằm trong save (Char.Gh).
using System;
using System.Collections.Generic;

namespace LacKiem.Data
{
    /// <summary>
    /// Một người chơi ảo của giang hồ. Kind: chỉ số trong GiangHo.KINDS (kiểu lịch online); Type: kiểu gõ (0 đủ dấu, 1 không dấu, 2 viết tắt,
    /// 3 lười); War, Fun, Salty, Trade, Grind: hiếu chiến, hài hước, cay cú, máu buôn bán, chăm cày (0..1); Cps: số chữ gõ mỗi giây;
    /// Rate: hệ số tốc lên cấp; Party: bot cũ của tổ đội (Bots.ALL)
    /// </summary>
    public sealed class GhDef
    {
        public string Id, Name, Sect, Branch; public bool Female; public int Kind, Type; public double War, Fun, Salty, Trade, Grind, Cps, Rate;
        public BotDef Party;
    }

    public static class GiangHo
    {
        /// <summary>Tầng thế giới cập nhật mỗi TICK giây game (online, việc, lên cấp); chat chạy mỗi nhịp</summary>
        public const double TICK = 5;
        /// <summary>Kiểu lịch online: cú đêm, công sở, học sinh, treo máy, cày cuốc, chỉ chơi cuối tuần</summary>
        public static readonly string[] KINDS = { "cudem", "congso", "hocsinh", "treomay", "caycuoc", "cuoituan" };
        /// <summary>Phần trăm số bot mỗi kiểu lịch (cộng 100)</summary>
        static readonly int[] KIND_SHARE = { 15, 30, 20, 8, 15, 12 };
        /// <summary>Xác suất đang online theo giờ GMT+7 (0..23) của từng kiểu lịch</summary>
        public static readonly double[][] HOURS =
        {
            new[] { .8, .75, .65, .5, .35, .2, .1, .05, .05, .05, .1, .15, .2, .2, .2, .25, .3, .35, .45, .55, .7, .8, .85, .85 },
            new[] { .15, .05, .02, .02, .02, .02, .03, .05, .08, .1, .1, .2, .55, .5, .12, .1, .1, .15, .35, .6, .75, .8, .65, .35 },
            new[] { .05, .02, 0, 0, 0, 0, .02, .05, .05, .05, .08, .3, .45, .2, .15, .35, .6, .55, .4, .6, .75, .75, .5, .2 },
            new[] { .85, .85, .85, .85, .85, .85, .8, .7, .7, .8, .85, .85, .85, .85, .85, .85, .85, .85, .85, .85, .85, .85, .85, .85 },
            new[] { .5, .35, .2, .12, .1, .1, .15, .3, .45, .55, .6, .6, .65, .6, .6, .6, .65, .7, .75, .8, .85, .85, .8, .65 },
            new[] { .45, .3, .18, .1, .08, .08, .12, .25, .4, .5, .55, .55, .6, .55, .55, .55, .6, .65, .7, .72, .78, .78, .72, .58 },
        };
        /// <summary>Độ dài trung bình một lần online (phút) của từng kiểu lịch</summary>
        public static readonly double[] SESSION_MIN = { 120, 60, 50, 600, 150, 120 };
        /// <summary>Cuối tuần (thứ bảy, chủ nhật) đông hơn: nhân xác suất online; kiểu cuoituan ngày thường chỉ còn CUOITUAN_WEEKDAY</summary>
        public const double WEEKEND_K = 1.2, CUOITUAN_WEEKDAY = 0.25, CUOITUAN_WEEKEND = 1.5;
        /// <summary>Mỗi ngày mỗi bot lệch hứng chơi ngẫu nhiên trong khoảng 1 ± DAY_JITTER</summary>
        public const double DAY_JITTER = 0.35;
        /// <summary>Bỏ game: mỗi ngày mỗi bot có QUIT_P khả năng nghỉ QUIT_MIN..QUIT_MAX ngày rồi quay lại</summary>
        public const double QUIT_P = 0.015, QUIT_MIN = 2, QUIT_MAX = 7;
        /// <summary>Chạy bù tầng thế giới khi lâu không mở game: tối đa CATCH_MAX_H giờ, bước một giờ</summary>
        public const double CATCH_MAX_H = 24 * 30;
        /// <summary>Đổi việc (map, bãi, thành) trung bình mỗi ACT_MIN phút online</summary>
        public const double ACT_MIN = 25;
        /// <summary>
        /// Ví bot theo thang giá của Chợ (chủ dự án 01/01/2027: bot hay hết tiền, món vài trăm vàng không ai mua; trước đó hồ sơ mới có cấp² × 300
        /// đồng và mỗi giờ online kiếm cấp × 1.000 đồng, bot cấp 100 chỉ vài vàng): mức ví gốc bằng sức mua ở đấu giá GiaCho.Purse(cấp, máu buôn
        /// bán), cấp 100 khoảng 500 tới 1.500 vàng. Mỗi giờ online kiếm WALLET_INCOME phần mức gốc, ví đã quá WALLET_CAP lần mức gốc thì thôi
        /// kiếm; thế giới đã có nạp ví lên mức gốc một lần (cờ K_VI trong c.Mats, không đổi save). Chủ dự án 02/01/2027 tăng tốc độ kiếm tiền
        /// 30%: WALLET_INCOME 0,1 thành 0,13
        /// </summary>
        public const double WALLET_INCOME = 0.13, WALLET_CAP = 3;
        public const string K_VI = "gh_vi_cho";
        /// <summary>
        /// Hiện thân (vòng 2): xuất hiện cách người chơi PC_NEAR..PC_SPAWN ô (từ ngoài khung nhìn đi vào), xa quá PC_FAR thì biến; đánh quái
        /// trong PC_ENGAGE ô quanh mốc; trong thành dạo trong PC_ROAM ô quanh mốc; gục PC_DOWN giây rồi về thành; đồ phẩm chất PC_GEAR_Q
        /// </summary>
        public const double PC_NEAR = 12, PC_SPAWN = 24, PC_FAR = 40, PC_ENGAGE = 9, PC_ROAM = 8, PC_DOWN = 8, PC_GEAR_Q = 1;
        /// <summary>
        /// Kênh Lân cận (vòng 3): bot hiện thân trong LN_R ô quanh người chơi tán gẫu LN_PER_MIN câu mỗi phút; bong bóng trên đầu hiện
        /// BUBBLE_S giây cộng BUBBLE_PER_CHAR giây mỗi chữ
        /// </summary>
        public const double LN_PER_MIN = 1.5, LN_R = 16, BUBBLE_S = 3.5, BUBBLE_PER_CHAR = 0.06;
        /// <summary>
        /// Đổi việc thì có PICK_HERE phần chọn đúng map người chơi đang ở (nếu hợp cấp), để người chơi thấy người qua lại; về thành thì
        /// PICK_HERE_TOWN, đi bày sạp thì PICK_HERE_STALL (chợ đông ở thành người chơi đang đứng)
        /// </summary>
        public const double PICK_HERE = 0.3, PICK_HERE_TOWN = 0.45, PICK_HERE_STALL = 0.85;
        /// <summary>
        /// Đổi việc từ cấp 30: xác suất tích lũy tới phó bản là PHOBAN_P cộng 0,3 phần máu buôn bán (trừ phần về thành). Nâng từ 0,3 lên 0,33
        /// ngày 23/12/2026 khi tăng sạp gấp ba (bot ngồi sạp lâu làm vơi người đi Tàng Kiếm)
        /// </summary>
        public const double PHOBAN_P = 0.33;
        /// <summary>
        /// Sạp hàng (vòng 4): bot máu buôn bán từ STALL_TRADE, đi dạo thành thì STALL_P phần ngồi bày sạp quanh điểm vào thành, ngồi lâu gấp
        /// STALL_STAY lần đi dạo, sạp cách nhau ít nhất STALL_GAP ô, chiếm tối đa STALL_VIEW phần trần hiện thân; mỗi sạp STALL_ITEMS món đồ, tối đa STALL_GOODS món hàng, STALL_BUYS đơn
        /// thu mua, làm mới mỗi ngày; cả giang hồ mỗi ngày chỉ RARE_PER_DAY món Cực phẩm (hàng tốt hiếm để giữ nhịp tiến độ). Mua bán phải
        /// đứng trong STALL_R ô quanh bot. Mặc cả được thì giảm DISC_MIN..DISC_MAX trong DISC_S giây. Chủ dự án 23/12/2026 tăng số sạp gấp ba
        /// (trước: STALL_TRADE 0,4, STALL_P 0,65, ngồi lâu gấp 3, trung bình 4 sạp ở thành người chơi lúc đông người)
        /// </summary>
        public const double STALL_TRADE = 0.15, STALL_P = 0.9, STALL_STAY = 4, STALL_GAP = 1.8, STALL_VIEW = 0.7, STALL_R = 3, DISC_MIN = 0.05, DISC_MAX = 0.15, DISC_S = 600;
        public const int STALL_ITEMS = 6, STALL_GOODS = 2, STALL_BUYS = 2, RARE_PER_DAY = 3;
        /// <summary>
        /// Số dòng đơn thu mua mỗi sạp nhân STALL_BUYS_K: từ STALL_BUYS_K tới STALL_BUYS_K × STALL_BUYS dòng, không trùng món, chọn trong
        /// StallBuyList. Chủ dự án 30/12/2026 tăng gấp ba số dòng (trước 1 tới STALL_BUYS dòng), 01/01/2027 gấp bốn nữa "cho sôi động" (12 tới 24
        /// dòng, trước 3 tới 6); số lượng mỗi đơn giữ nguyên. Bán cho đơn thu mua được ở mọi nơi, không cần đứng cạnh sạp
        /// </summary>
        public const int STALL_BUYS_K = 12;
        /// <summary>Giá sạp của món Cực phẩm nhân thêm (hàng hiếm giá cao)</summary>
        public const double RARE_K = 1.8;
        /// <summary>
        /// Bộ não đồ (docs/thiet-ke/bo-nao-do/3-thiet-ke.md mục 3): bot mua đồ có dòng ngẫu nhiên theo hạng của món với nhánh của nó, hệ số muốn
        /// mua GEAR_WANT theo hạng Lệch hệ, Dùng tạm, Đúng hệ, nhân vào trọng số chọn người mua, giá hỏi mua (không quá giá thị trường) và giá
        /// tối đa ở đấu giá. Món lệch hệ hay không mặc được thì chỉ bot máu buôn bán từ GEAR_RESELL mua để bán lại [Đ]
        /// </summary>
        public static readonly double[] GEAR_WANT = { 0.7, 1, 1.5 };
        public const double GEAR_RESELL = 0.6;
        /// <summary>Bot hiếu chiến (GhDef.War) từ mức này chọn dòng đồ theo PK, bot khác theo luyện công (bộ não đồ) [Đ]</summary>
        public const double WAR_PVP = 0.5;
        /// <summary>Thu mua tinh thiết: giá mỗi khối (đồng), số khối mỗi đơn</summary>
        public const double IRON_BUY = 15, IRON_BUY_N = 2000;
        /// <summary>
        /// Giá món Ngự Các ở mọi sạp (bot online và chợ ủy thác): giá linh thạch ở Ngự Các × LT_BAC bạc, theo tỉ giá chủ dự án chốt 24/12/2026
        /// "1 linh thạch = 1 vàng". Cùng ngày chủ dự án chọn kéo sạp bot online về cùng công thức với chợ ủy thác (trước đó giá đặt tay, món đắt
        /// rẻ bất thường: Nữ Oa Tinh Thạch 50 bạc)
        /// </summary>
        public const double LT_BAC = Economy.BAC_PER_VANG;
        /// <summary>Món hàng bot online bày bán hay thu mua (id như Ngự Các) và giá mỗi món ở sạp (bạc, theo LT_BAC); thu mua trả BUY_K giá bán</summary>
        public static readonly (string id, double bac)[] STALL_GOODS_LIST = GoodsPrices(
            Economy.PILL, Economy.PILL_DAI, "hat_bo_de_binh_dan", "hat_ho_lo", "tu_chan_yeu_quyet", "tieu_nhan_sam", "nu_oa_tinh_thach", "vo_ngan_thuy", TangKiem.TICKET);
        static (string id, double bac)[] GoodsPrices(params string[] ids)
        {
            var r = new (string, double)[ids.Length];
            for (int i = 0; i < ids.Length; i++) r[i] = (ids[i], Shops.LsTOf(ids[i]) * LT_BAC);
            return r;
        }
        /// <summary>
        /// Món hàng sạp bot thu mua (chủ dự án chốt 01/01/2027: mọi món Ngự Các có giá linh thạch, trừ ngựa vào ô thú cưỡi và phôi Thiên Địa Huyền
        /// Hoàng thành món đồ), theo thứ tự bày ở Ngự Các, giá mỗi món theo công thức của STALL_GOODS_LIST; thu mua trả BUY_K giá đó. Dựng lười ở
        /// lần dùng đầu (bảng Ngự Các ở lớp Shops)
        /// </summary>
        public static (string id, double bac)[] StallBuyList => stallBuyList ??= BuildBuyList();
        static (string id, double bac)[] stallBuyList;
        static (string id, double bac)[] BuildBuyList()
        {
            var r = new List<(string, double)>();
            foreach (var d in Shops.Of(Shops.NGU_CAC).Goods)
            {
                if (d.Price == null || Mounts.Get(d.Id) != null || BatQuai.IsPhoi(d.Id)) continue;
                double lt = Shops.LsTOf(d.Id); if (lt > 0) r.Add((d.Id, lt * LT_BAC));
            }
            return r.ToArray();
        }
        public const double BUY_K = 0.7;
        /// <summary>
        /// Sạp người chơi (vòng 5): tối đa MY_MAX_WARES món; bot chỉ mua khi giá không quá MY_MAX lần giá thị trường (chủ dự án duyệt 1,5),
        /// mỗi TICK giây mỗi món có MY_BUY_P khả năng có người mua khi giá bằng giá thị trường (rẻ hơn thì nhanh hơn, tối đa gấp đôi); bot
        /// chỉ mua món chênh cấp mình không quá MY_LVL_GAP
        /// </summary>
        public const int MY_MAX_WARES = 12, MAX_HAGGLE = 2;
        public const double MY_MAX = 1.5, MY_BUY_P = 0.015, MY_LVL_GAP = 12;
        /// <summary>
        /// PK (vòng 6): bot hiếu chiến từ PK_DOSAT_WAR bật Đồ sát (10 bot, chủ dự án chốt 23/12/2026; trước là 0,72 ra 17 bot dù tài liệu ghi 5%), từ PK_CHIEN_WAR bật Chiến đấu; bot Đồ sát hay bot đang thù
        /// người chơi (thân thiện từ PK_REVENGE_FR trở xuống) thấy người chơi trong PK_SEEK ô ở map ngoài thì đánh, người chơi ra xa PK_DROP ô
        /// thì thôi; sát thương và độc giữa người chơi và bot nhân PK_DMG (chủ dự án 24/12/2026: đúng 1, đánh thật như JX2, phòng thủ hai bên
        /// đã giảm; trước là 0,1 nên bot cấp 21 chỉ trúng 8 tới 10 máu vào người chơi cấp 14 không đồ); mỗi lần giao chiến bot uống tối đa PK_POTS bình; bị người chơi giết thì
        /// thân thiện giảm PK_FR_KILL. Mỗi điểm PK làm chết mất thêm PK_LOSS_PER phần kinh nghiệm, tối đa thêm PK_LOSS_MAX lần. Giữ tối đa
        /// PK_FOES_MAX cừu nhân
        /// </summary>
        public const double PK_DOSAT_WAR = 0.85, PK_CHIEN_WAR = 0.35, PK_SEEK = 12, PK_DROP = 25, PK_DMG = 1, PK_REVENGE_FR = -30, PK_FR_KILL = 40;
        /// <summary>
        /// Luật JX2 (chủ dự án 24/12/2026): điểm PK từ 0 tới PK_MAX, mỗi mạng hạ gục khi Đồ sát +1; từ PK_RED điểm thanh máu chuyển đỏ. Bot Chiến
        /// đấu hiếu chiến từ PK_CHIEN_HUNT trở lên tự săn người chơi ở phe Chiến đấu khác và người Đồ sát (ước lượng; bot Chiến đấu khác chỉ
        /// đánh trả)
        /// </summary>
        public const double PK_MAX = 10, PK_RED = 4, PK_CHIEN_HUNT = 0.6;
        public const double PK_LOSS_PER = 0.5, PK_LOSS_MAX = 2;
        /// <summary>
        /// Hình phạt theo điểm PK (luật JX2, chủ dự án 24/12/2026; số là ước lượng chờ chỉnh). Từ 1 điểm: không luyện được mật tịch; chết thì
        /// rơi đồ trong hành trang (1 món, thêm 1 món mỗi PK_BAG_STEP điểm), mất PK_MONEY_PER phần tiền mỗi điểm (tối đa PK_MONEY_MAX), mất
        /// kinh nghiệm theo PK_LOSS_PER. Từ PK_RED: thanh máu đỏ, không vào thành từ ngoài map (chết thì hồi sinh ở thành được, đang ở thành
        /// thì đi thành khác được). Từ PK_EQUIP_FROM: chết có xác suất (điểm − PK_EQUIP_FROM + 1) / (PK_MAX − PK_EQUIP_FROM + 1) rơi một món
        /// đang mặc (100% ở PK_MAX). Đồ rơi văng quanh chỗ chết trong PK_DROP_R ô, nằm PK_DROP_T giây. Trong phó bản, lôi đài không phạt.
        /// Điểm PK không tự giảm: đầu thú ở Bộ đầu Biện Kinh (PK_JAIL_NPC, tọa độ 174/165 như JX2) rồi ngồi đại lao PK_JAIL_S giây mỗi điểm,
        /// mãn hạn về 0; hoặc dùng Tiêu Kiếp Tán (PK_PILL, mỗi viên −1 điểm, Ngự Các mục Bảo Đường như JX2)
        /// </summary>
        public const double PK_BAG_STEP = 3, PK_MONEY_PER = 0.01, PK_MONEY_MAX = 0.1, PK_EQUIP_FROM = 5, PK_DROP_R = 2.5, PK_DROP_T = 120, PK_JAIL_S = 600;
        public const string PK_JAIL_NPC = "jx200_20", PK_PILL = "tieu_kiep_tan";
        public const int PK_POTS = 3, PK_FOES_MAX = 20;
        /// <summary>
        /// Bộ não PK của bot (chủ dự án báo 24/12/2026 bot không biết áp sát, giữ chân, né chiêu; số là ước lượng chờ thử tay). Tay nghề
        /// (Game.PcKnack, 0..1) theo hiếu chiến, chăm cày, cấp. Né: thấy chiêu sắp trúng thì sau PK_REACT + (1 − tay nghề) × PK_REACT_K giây
        /// mới phản xạ, né với xác suất PK_DODGE_P × tay nghề, mỗi PK_DODGE_CD giây một lần; chỉ nhìn chiêu trúng trong PK_DODGE_LOOK giây tới,
        /// phải chạy xa hơn PK_DODGE_MAX ô mới thoát thì chịu trận. Người chơi giãn khoảng cách nhanh hơn PK_FLEE_V ô mỗi giây là đang chạy
        /// trốn: bot ưu tiên chiêu khống chế, kéo, lướt. Chiêu lướt tầm dưới PK_DASH_MIN ô không dùng để áp sát
        /// </summary>
        public const double PK_REACT = 0.12, PK_REACT_K = 0.45, PK_DODGE_P = 0.85, PK_DODGE_CD = 0.8, PK_DODGE_LOOK = 1.2, PK_DODGE_MAX = 3.5;
        public const double PK_FLEE_V = 1, PK_DASH_MIN = 3;
        /// <summary>
        /// Đội bot đi Tàng Kiếm (vòng 7): đội TK_SIZE người; gom người quá TK_FORM_WAIT giây mà có TK_SIZE − 1 người thì vẫn vào ải; mỗi ải
        /// TK_STAGE_MIN..TK_STAGE_MAX giây; thiếu người thì rao tuyển mỗi TK_RECRUIT_MIN..TK_RECRUIT_MAX giây, tin tuyển mời người chơi được
        /// trong TK_RECRUIT_S giây; bot trong ải đặt map TK_MAP (không hiện thân ở đâu)
        /// </summary>
        public const int TK_SIZE = 5;
        public const double TK_FORM_WAIT = 600, TK_STAGE_MIN = 180, TK_STAGE_MAX = 420, TK_RECRUIT_MIN = 120, TK_RECRUIT_MAX = 240, TK_RECRUIT_S = 120;
        public const string TK_MAP = "tangkiem_bot";
        /// <summary>
        /// Cướp quái (chủ dự án chốt 23/12/2026: thỉnh thoảng): bot hiện thân đang rảnh cân nhắc KS_EVERY giây một lần, nhảy vào con quái người
        /// chơi đang đánh ở bãi của nó với xác suất (hiếu chiến + cay cú) × KS_P; cướp xong KS_CD giây mới cướp lại. Trước đây xác suất bị tính
        /// lại mỗi nhịp nên bot rảnh gần đó gần như luôn nhảy vào
        /// </summary>
        public const double KS_EVERY = 5, KS_P = 0.03, KS_CD = 180;
        /// <summary>Boss map: bot hiện thân cấp từ cấp boss − BOSS_LVL_GAP, cách boss không quá BOSS_R ô thì kéo tới đánh</summary>
        public const double BOSS_LVL_GAP = 8, BOSS_R = 45;
        /// <summary>
        /// Cây của bot (vòng 8): bot hiện thân đang dạo thành (không ngồi sạp), mỗi lần chọn chỗ đi tiếp có TREE_P khả năng trồng một cây ở
        /// chỗ đang đứng; mỗi map tối đa TREE_MAX cây của bot, mỗi bot một cây. Cây lớn theo thời gian của Plants nhưng tính bằng đồng hồ game
        /// và chỉ có trong phiên. Bồ Đề Rụng Vàng của bot chín thì rụng trái như cây người chơi; chủ cây đang ở đó thì TREE_PICK giây sau ra
        /// nhặt. Người chơi nhặt được tối đa LOOT_DAY trái của bot mỗi ngày (giữ nhịp linh thạch khóa); chủ cây đang hiện thân thì thân thiện
        /// giảm LOOT_FR mỗi trái, chủ cây là hảo hữu thì không giận
        /// </summary>
        public const double TREE_P = 0.08, TREE_PICK = 6, LOOT_FR = 3;
        public const int TREE_MAX = 3, LOOT_DAY = 15;
        /// <summary>Khóa trong c.Mats (không đổi hình dạng save) đếm trái đã hôi: ngày của bộ đếm, số trái hôm đó</summary>
        public const string K_LOOT_DAY = "gh_hoi_ngay", K_LOOT = "gh_hoi_trai";
        /// <summary>Kẻ hôi trái cây của người chơi là bot đang online (vòng 8); bị người chơi đuổi thì thân thiện giảm ROB_FR</summary>
        public const double ROB_FR = 1;
        /// <summary>
        /// Hảo hữu (vòng 8): tối đa PAL_MAX người. Mời kết bạn: thân thiện từ PAL_FR_OK thì nhận, từ PAL_FR_NO trở xuống thì từ chối, ở giữa
        /// theo xác suất; bị từ chối thì PAL_ASK_CD giây sau mới mời lại người đó được. Hảo hữu lên mạng thì báo; mỗi PAL_TALK_MIN..PAL_TALK_MAX
        /// giây có một hảo hữu đang online nhắn hỏi thăm. Thân thiện tăng theo việc tốt: giao dịch FR_TRADE, mua bán ở sạp FR_STALL, vào đội
        /// FR_PARTY, nhắn qua lại FR_CHAT (tối đa FR_CHAT_DAY lần mỗi người mỗi ngày), trần FR_MAX. Tab Gần đây giữ RECENT_MAX người
        /// </summary>
        public const int PAL_MAX = 50, RECENT_MAX = 30;
        public const double PAL_FR_OK = 25, PAL_FR_NO = -10, PAL_ASK_CD = 600, PAL_TALK_MIN = 480, PAL_TALK_MAX = 1200;
        public const double FR_TRADE = 4, FR_STALL = 1, FR_PARTY = 3, FR_CHAT = 1, FR_CHAT_DAY = 5, FR_MAX = 100;
        /// <summary>Xếp hạng (vòng 8): mỗi bảng hiện RANK_TOP người đầu, cộng hàng của người chơi nếu ở ngoài</summary>
        public const int RANK_TOP = 20;
        /// <summary>
        /// Điểm PK có sẵn của bot (để bảng xếp hạng PK có người): bot Đồ sát PK_BASE_DOSAT + PK_BASE_WAR × hiếu chiến × (0,5..1,5), bot Chiến
        /// đấu 0..PK_BASE_CHIEN, cố định theo bot; cộng một điểm mỗi lần Đồ sát giết người chơi; cả tổng kẹp ở PK_MAX
        /// </summary>
        public const double PK_BASE_DOSAT = 6, PK_BASE_WAR = 30, PK_BASE_CHIEN = 4;
        /// <summary>Bị bot lao vào đánh: báo trên nhật ký tối đa mỗi PK_HINT_S giây một lần</summary>
        public const double PK_HINT_S = 60;

        /// <summary>Lời hỏi mua: sau OFFER_CD giây nghỉ, trung bình OFFER_EVERY giây có một lời; lời mời chờ trả lời OFFER_S giây</summary>
        public const double OFFER_CD = 420, OFFER_EVERY = 240, OFFER_S = 90;
        /// <summary>
        /// Giá rao bán của bot với đồ không có giá VNG (đồ ngẫu nhiên phẩm 3 trở xuống): giá thương nhân thu mua (Items.SellPrice) nhân PRICE_K,
        /// rồi nhân theo máu buôn bán. Đồ Tàng Kiếm, Kim Xà, Thần binh theo giá chợ VNG ở GiaCho (docs/thiet-ke/gia-cho-cuong-hoa.md)
        /// </summary>
        public const double PRICE_K = 150;

        /// <summary>
        /// Sạp ủy thác offline (chủ dự án 24/12/2026): dàn chủ sạp riêng, không bao giờ online, chỉ ngồi bày bán quanh quảng trường giữa
        /// mỗi thành trong OFF_TOWNS. Mỗi thành OFF_MIN..OFF_MAX sạp (cố định theo thành) xếp lưới cách nhau OFF_STEP ô (chừa lối đủ hai
        /// người đi qua), ô sạp và tám ô quanh phải trống, cách NPC ít nhất OFF_NPC_GAP ô, cách điểm vào thành OFF_ENTRY_GAP ô; quảng trường
        /// là chỗ thoáng nhất trong OFF_SEEK ô quanh giữa đám NPC của thành, chưa đủ chỗ thì nới dần bán kính từ OFF_R
        /// </summary>
        public static readonly string[] OFF_TOWNS = { "jx100", "jx150", "jx200", "jx300", "jx350", "jx400" };
        public const int OFF_MIN = 30, OFF_MAX = 50;
        public const double OFF_STEP = 3, OFF_NPC_GAP = 2.5, OFF_ENTRY_GAP = 4, OFF_SEEK = 24, OFF_R = 15;
        /// <summary>
        /// Hàng sạp ủy thác mỗi ngày: OFF_ITEMS món đồ cấp người chơi + OFF_LVL_MIN..OFF_LVL_MAX, OFF_HIEM_P phần bậc Hiếm (còn lại Tốt);
        /// mỗi thành mỗi ngày OFF_RARE_DAY món Cực phẩm; OFF_GOODS_MIN..OFF_GOODS_MAX món Ngự Các khác nhau (mọi món Ngự Các bày, cả ngựa,
        /// trừ vật phẩm nhiệm vụ của Ngự Các khóa). OFF_SHOP_P phần chủ sạp (cố định theo người) là tiệm Ngự Các: chỉ OFF_SHOP_ITEMS món đồ,
        /// OFF_SHOP_GOODS_MIN..MAX món Ngự Các. Giá món Ngự Các = giá linh thạch ở Ngự Các × OFF_LT_BAC bạc, lệch theo sạp 0,9 tới 1,15;
        /// món từ OFF_PRICY linh thạch trở lên bày 1 tới 2 cái, ngựa 1 con, món khác 2 tới 8 cái. Giá đồ như sạp bot thường nhân OFF_PRICE_K
        /// (ủy thác không mặc cả). Mỗi món có OFF_SELL_P phần bị người khác mua mất trong ngày (Cực phẩm OFF_SELL_RARE), giờ bán cố định
        /// </summary>
        public const int OFF_ITEMS = 5, OFF_RARE_DAY = 2, OFF_GOODS_MIN = 3, OFF_GOODS_MAX = 6, OFF_SHOP_ITEMS = 2, OFF_SHOP_GOODS_MIN = 6, OFF_SHOP_GOODS_MAX = 10;
        public const double OFF_LVL_MIN = 2, OFF_LVL_MAX = 10, OFF_HIEM_P = 0.9, OFF_PRICE_K = 1.15, OFF_SELL_P = 0.3, OFF_SELL_RARE = 0.6;
        public const double OFF_SHOP_P = 0.25, OFF_LT_BAC = LT_BAC, OFF_PRICY = 400;
        /// <summary>
        /// Quỹ giang hồ: tiền sạp ủy thác bán được (người chơi mua thì vào ngay; người khác mua thì cộng lúc sang ngày theo kỳ vọng của cả
        /// các thành) dùng nâng đồ cho FUND_TOP bot chăm cày, hiếu chiến nhất: mỗi lần mua lên cấp rẻ nhất trong số đó, cường hóa lên n + 1
        /// tốn FUND_PLUS_COST × (n + 1)² × cấp ÷ 10 đồng (tối đa FUND_PLUS_MAX), đổi bộ đồ lên bậc kế (Hiếm, Cực phẩm) tốn FUND_GEAR_COST
        /// theo bậc × cấp ÷ 10. Vắng lâu thì tính tối đa OFF_DAYS_MAX ngày
        /// </summary>
        public const int FUND_TOP = 40, OFF_DAYS_MAX = 7, FUND_NEWS = 3;
        public const double FUND_PLUS_COST = 20000, FUND_PLUS_MAX = 12;
        /// <summary>Tốc độ gia tăng sức mạnh bot (chủ dự án 02/01/2027 tăng 15%): giá mỗi lần quỹ nâng đồ chia hệ số này, cùng quỹ nâng được nhiều hơn 15%</summary>
        public const double FUND_SPEED = 1.15;
        public static readonly double[] FUND_GEAR_COST = { 3000000, 12000000 };

        /// <summary>
        /// Đấu giá (chủ dự án duyệt 24/12/2026, docs/thiet-ke/giang-ho.md mục 11c): cả ngày, mỗi AUC_SLOT_S giây theo giờ thật GMT+7 một
        /// phiên mới (mốc 00, 15, 30, 45 phút), mỗi phiên AUC_LOTS lô đấu cùng lúc, hết đúng mốc, không gia hạn. Chỉ bot treo, người chơi
        /// mua. Đồ chỉ Cực phẩm, Thần binh: mỗi ngày AUC_RARE_DAY món Cực phẩm, mỗi tuần AUC_GOD_WEEK món Thần binh, cấp người chơi +
        /// AUC_LVL_MIN..AUC_LVL_MAX, mức cường hóa theo GiaCho.RollPlus; các ô còn lại là món Ngự Các (không có ngựa),
        /// món từ OFF_PRICY linh thạch 1 cái, món khác 1..AUC_GOODS_N cái.
        /// Chủ dự án 28/12/2026: mỗi phiên AUC_LOTS (70) lô. Đồ quý AUC_GEAR_MIN..AUC_GEAR_MAX lô (tối đa 15, gồm cả Cực phẩm, Thần binh tới lượt):
        /// món bộ Tàng Kiếm phẩm Thần binh, Tàng Kiếm vàng (bộ Hoàng Kim cấp 80), món theo bộ giao dịch được (TrangBiBo.MarketPool), món Kim Xà
        /// đã mở, theo trọng số AUC_W_SET, AUC_W_HK, AUC_W_BO, AUC_W_KX;
        /// AUC_YQ_MIN..AUC_YQ_MAX lô Túi Yếu Quyết (phẩm 2..4, một nửa đúng nhánh người chơi, 1..AUC_YQ_N túi); AUC_BK_MIN..AUC_BK_MAX lô Mảnh
        /// Bạch Kim (1..AUC_BK_N mảnh); còn lại là món Ngự Các, hết món khác nhau thì lặp lại với số lượng khác
        /// </summary>
        public const double AUC_SLOT_S = 900, AUC_PER_DAY = 96;
        public const int AUC_LOTS = 70, AUC_RARE_DAY = 2, AUC_GOD_WEEK = 1, AUC_GOODS_N = 5;
        public const int AUC_GEAR_MIN = 12, AUC_GEAR_MAX = 15, AUC_YQ_MIN = 5, AUC_YQ_MAX = 7, AUC_YQ_N = 3, AUC_BK_MIN = 1, AUC_BK_MAX = 2, AUC_BK_N = 5;
        /// <summary>
        /// Trọng số lô đồ quý. AUC_W_BO: món theo bộ mà bảng đồ server ghi giao dịch được (chủ dự án 16:40 28/12/2026: "đồ nào giao dịch được ở bản
        /// offline thì có" trên Chợ, như đồ Tàng Kiếm); phần này lấy từ phần Kim Xà (trước 0,3) [Đ]
        /// </summary>
        public const double AUC_W_SET = 0.4, AUC_W_HK = 0.3, AUC_W_BO = 0.15, AUC_W_KX = 0.15;
        /// <summary>
        /// Giá thị trường đặt riêng cho món không bán ở Ngự Các, tính bằng linh thạch mỗi cái (× LT_BAC bạc) [Đ: server không có giá]: Túi Yếu
        /// Quyết theo phẩm 0..4, Mảnh Bạch Kim (GiaCho.MANH_BK_GAME, chủ dự án 21:30 ngày 28/12/2026: 199 tới 599 vàng; trước là 20)
        /// </summary>
        public static readonly double[] AUC_YQ_LST = { 5, 10, 25, 60, 150 };
        public const double AUC_BK_LST = GiaCho.MANH_BK_GAME;
        /// <summary>Cấp đồ của lô theo cấp người chơi + AUC_LVL_MIN..AUC_LVL_MAX; mức cường hóa theo GiaCho.RollPlus (28/12/2026, trước là 50% ở +7..+10)</summary>
        public const double AUC_LVL_MIN = 0, AUC_LVL_MAX = 10;
        /// <summary>
        /// Giá (đồng): đồ khởi điểm AUC_START_GEAR, mua đứt AUC_BUYOUT_GEAR lần giá thị trường (MarketPrice); món Ngự Các khởi điểm
        /// AUC_START_GOODS..+0,1 lần giá linh thạch × LT_BAC bạc, mua đứt AUC_BUYOUT_GOODS lần khởi điểm. Bước giá AUC_STEP giá đang có,
        /// làm tròn lên bạc, ít nhất 1 bạc. Giá đang có từ AUC_BUY_LOCK giá mua đứt thì khóa mua đứt. Bot treo trả phí AUC_FEE giá khởi điểm
        /// và thuế AUC_TAX giá bán; khi người chơi mua, phí và thuế vào quỹ giang hồ, phần còn lại vào ví bot bán
        /// </summary>
        public const double AUC_START_GEAR = 0.7, AUC_BUYOUT_GEAR = 1.5, AUC_START_GOODS = 0.9, AUC_BUYOUT_GOODS = 1.3;
        /// <summary>
        /// Chủ dự án 28/12/2026 "giá cả cạnh tranh từ 70 tới 130%": mọi lô khởi điểm AUC_START_MIN..AUC_START_MAX lần giá thị trường, mua đứt
        /// AUC_BUYOUT_GEAR (đồ) hay AUC_BUYOUT_GOODS (món) lần khởi điểm
        /// </summary>
        public const double AUC_START_MIN = 0.7, AUC_START_MAX = 1.3;
        public const double AUC_STEP = 0.05, AUC_BUY_LOCK = 0.8, AUC_FEE = 0.02, AUC_TAX = 0.08;
        /// <summary>
        /// Bot trả giá: đồ có AUC_BID_GEAR_MIN..MAX người để ý (cấp lệch món không quá AUC_LVL_GAP), món Ngự Các 0..AUC_BID_GOODS_MAX;
        /// mỗi người định giá AUC_WANT_MIN..AUC_WANT_MAX lần giá thị trường theo máu buôn bán, cay cú cộng thêm AUC_SALTY_K, không quá ví,
        /// làm tròn xuống bạc;
        /// mỗi người 1..3 lần ra giá vào giờ cố định trong phiên, mỗi lần đẩy 1..3 bước; AUC_SNIPE_P phần lô có người trả cao nhất rình
        /// AUC_SNIPE_S giây cuối
        /// </summary>
        public const int AUC_BID_GEAR_MIN = 3, AUC_BID_GEAR_MAX = 7, AUC_BID_GOODS_MAX = 3;
        public const double AUC_LVL_GAP = 15, AUC_WANT_MIN = 0.85, AUC_WANT_MAX = 1.3, AUC_SALTY_K = 0.1, AUC_SNIPE_P = 0.35, AUC_SNIPE_S = 30;
        /// <summary>Lượt trả giá đã xong giữ trong save AUC_KEEP phiên (để xem ở mục Tôi trả giá) rồi bỏ</summary>
        public const double AUC_KEEP = 96;
        /// <summary>
        /// Câu nói quanh đấu giá (vòng 2): bot vượt giá người chơi nhắn Mật cà khịa với xác suất AUC_TAUNT_P + AUC_TAUNT_SALTY × cay cú;
        /// bot bị người chơi vượt giá nhắn Mật với AUC_CAY_SALTY × cay cú; mỗi lô mỗi loại câu một lần. Phiên sau có món Cực phẩm hay Thần binh
        /// thì AUC_RAO_S giây trước khi mở có bot rao trên kênh Rao bán
        /// </summary>
        public const double AUC_TAUNT_P = 0.2, AUC_TAUNT_SALTY = 0.45, AUC_CAY_SALTY = 0.6, AUC_RAO_S = 300;
        /// <summary>
        /// Biểu cảm JX2 trong câu đấu giá (chủ dự án 24/12/2026: "thêm icon cho vui"): AUC_EMO_P phần câu gắn một mã, thêm mã thứ hai với
        /// AUC_EMO2_P + 0,3 × hài hước; câu rao có AUC_RAO_PRE_P phần đặt thêm một mã đầu câu
        /// </summary>
        public const double AUC_EMO_P = 0.9, AUC_EMO2_P = 0.35, AUC_RAO_PRE_P = 0.5;

        /*
         * Bot ảo thực hơn (chủ dự án chốt 28/12/2026, docs/thiet-ke/giang-ho.md mục 14). Số đánh dấu [Đ] trong tài liệu là agent tự đặt, chờ
         * chủ dự án thử rồi chỉnh.
         */
        /// <summary>
        /// Việc mới ở tầng thế giới (GhPickAct): phần việc không phải dạo thành, phó bản (trước đây toàn là luyện công) chia theo trọng số nền
        /// ACT_NV (làm nhiệm vụ), ACT_TREO (treo máy, cộng ACT_TREO_GRIND × chăm cày), ACT_DIDUNG (đi đường), ACT_CAY (trồng cây, từ cấp 10),
        /// ACT_TUTAP (tụ tập, cộng ACT_TUTAP_FUN × hài hước); phần còn lại là luyện công. Nhân theo kiểu lịch ở ACT_KIND (cột: nhiệm vụ, treo,
        /// đi đường, cây, tụ tập; hàng theo GiangHo.KINDS). Kiểu treo máy (Kind 3) làm treo máy với xác suất TREO_KIND3
        /// </summary>
        public const double ACT_NV = 0.25, ACT_TREO = 0.06, ACT_TREO_GRIND = 0.08, ACT_DIDUNG = 0.16, ACT_CAY = 0.06, ACT_TUTAP = 0.03, ACT_TUTAP_FUN = 0.04;
        public static readonly double[][] ACT_KIND =
        {
            new[] { 0.9, 1.0, 1.0, 0.8, 1.6 }, new[] { 1.3, 0.8, 1.0, 1.0, 0.8 }, new[] { 1.0, 0.6, 1.3, 1.0, 1.8 },
            new[] { 1.0, 1.0, 1.0, 1.0, 1.0 }, new[] { 1.1, 1.6, 0.8, 0.8, 0.5 }, new[] { 1.0, 1.0, 1.2, 1.3, 1.2 },
        };
        public const double TREO_KIND3 = 0.8;
        /// <summary>Treo máy ở map ngoài: map người chơi đang đứng hợp cấp thì TREO_HERE phần treo ngay map đó (cao hơn PICK_HERE để bãi người chơi đông hơn)</summary>
        public const double TREO_HERE = 0.8;
        /// <summary>
        /// Bot vẫn luyện công (không sang việc mới) mà map người chơi đang đứng hợp cấp thì thêm LUYEN_HERE phần luyện ngay map đó, sau lượt
        /// PICK_HERE cũ (mục 14.9: map ngoài không được thưa đi so với trước khi có việc mới) [Đ]
        /// </summary>
        public const double LUYEN_HERE = 0.7;
        /// <summary>
        /// Làm nhiệm vụ: chọn chuỗi thật trong QuestsJx2 hợp cấp (cấp việc từ cấp bot − NV_LVL_UNDER tới cấp bot + NV_LVL_OVER). Người chơi
        /// đang làm việc nào bot đủ cấp thì NV_SAME_P phần bot chọn đúng việc đó, bắt đầu ở đúng bước người chơi đang làm. Thời gian mỗi bước
        /// (giây, ngẫu nhiên trong khoảng): nhận và trả việc, gặp người NV_TALK_MIN..MAX; hạ quái, thu vật, canh giữ NV_KILL_MIN..MAX; tới
        /// nơi, điều tra NV_LOOK_MIN..MAX; thủ lĩnh NV_BOSS_MIN..MAX; luyện cấp NV_LVL_MIN..MAX. Xong việc thì NV_NEXT_P phần làm tiếp việc
        /// sau của chuỗi
        /// </summary>
        public const double NV_LVL_UNDER = 20, NV_LVL_OVER = 3, NV_SAME_P = 0.35, NV_NEXT_P = 0.6;
        /// <summary>Không làm cùng việc với người chơi thì NV_HERE_P phần chọn việc có bước ở map người chơi đang đứng, bắt đầu ở bước đó</summary>
        public const double NV_HERE_P = 0.65;
        /// <summary>
        /// Mật độ quanh người chơi ở map ngoài (mục 14.9) [Đ]: việc nhiệm vụ có bước ở map người chơi thì ưu tiên việc mà chỗ làm bước đó cách người
        /// chơi không quá NV_NEAR ô; bot luyện công, treo máy chọn bãi theo khoảng cách nhân CAMP_NEAR_K (trước 28/12/2026 là 0,6) cộng phần lệch cấp
        /// </summary>
        public const double NV_NEAR = 22, CAMP_NEAR_K = 1.0;
        public const double NV_TALK_MIN = 35, NV_TALK_MAX = 90, NV_KILL_MIN = 150, NV_KILL_MAX = 330, NV_LOOK_MIN = 60, NV_LOOK_MAX = 150;
        public const double NV_BOSS_MIN = 90, NV_BOSS_MAX = 210, NV_LVL_MIN = 180, NV_LVL_MAX = 420;
        /// <summary>
        /// Đi đường: bot đang chuyển map đi xuyên qua một map trong NV_DIDUNG_MIN..MAX giây; map người chơi đang đứng có từ hai lối ra (cổng,
        /// xa phu) thì DIDUNG_HERE phần đi xuyên qua đúng map đó (vào một cổng, ra cổng khác)
        /// </summary>
        public const double DIDUNG_MIN = 60, DIDUNG_MAX = 150, DIDUNG_HERE = 0.7;
        /// <summary>Trồng cây, treo máy, tụ tập ở tầng thế giới: thời gian một lượt (phút, nhân 0,5..1,5 như ACT_MIN)</summary>
        public const double CAY_MIN = 15, TREO_MIN = 60, TUTAP_MIN = 6;
        /// <summary>
        /// Tụ tập: mỗi hội TUTAP_N_MIN..TUTAP_N_MAX người quanh một mốc trong thành (điểm vào thành, thợ rèn, tiền trang, xa phu, thủ khố),
        /// đứng vòng bán kính TUTAP_R ô quay vào giữa; cả hội nói một câu Lân cận mỗi TUTAP_TALK_MIN..MAX giây
        /// </summary>
        public const int TUTAP_N_MIN = 3, TUTAP_N_MAX = 6;
        public const double TUTAP_R = 1.6, TUTAP_TALK_MIN = 14, TUTAP_TALK_MAX = 40;
        /// <summary>
        /// Treo máy hiện thân: ở map ngoài chỉ đánh quái trong TREO_ENGAGE ô quanh mốc (không đuổi xa, không cướp quái); trong thành ngồi yên.
        /// Trồng cây: tìm chỗ trong CAY_R ô quanh mốc, đứng cạnh cây chăm, mỗi CAY_CARE_MIN..MAX giây làm động tác chăm một lúc
        /// </summary>
        public const double TREO_ENGAGE = 5, CAY_R = 9, CAY_CARE_MIN = 12, CAY_CARE_MAX = 30;
        /// <summary>
        /// Kịch bản hiện thân: bot nghĩ lại mỗi PC_THINK_MIN..PC_THINK_MAX giây (lệch nhau giữa các bot); bot đánh quái mà chưa có mục tiêu quét
        /// quái mỗi chừng đó giây, đang đánh thì PC_SCAN_HOT giây; bot cách người chơi quá PC_SPAWN ô mà đang rảnh thì cứ PC_FAR_EVERY nhịp mới
        /// xử lý một lần (gộp thời gian). Đứng ở NPC NPC_STAY_MIN..MAX giây, điều tra LOOK_STAY_MIN..MAX giây mỗi chỗ
        /// </summary>
        public const double PC_THINK_MIN = 0.5, PC_THINK_MAX = 2, PC_SCAN_HOT = 0.25, NPC_STAY_MIN = 8, NPC_STAY_MAX = 22, LOOK_STAY_MIN = 5, LOOK_STAY_MAX = 12;
        public const int PC_FAR_EVERY = 3;
        /// <summary>
        /// Vào, rời map qua cổng hay xa phu (G4): bot mới hiện thân ra ở lối vào cách người chơi GATE_NEAR..PC_FAR − 4 ô (gần người chơi
        /// trước; người chơi đứng ngay cạnh xa phu thì người mới tới hiện ra ngay đó như JX2), không có lối nào trong tầm thì xuất hiện như cũ; đổi việc, thoát game thì đi tới lối ra gần nhất, quá PC_LEAVE_S giây hay
        /// đường dài quá PC_LEAVE_PATH bước thì biến tại chỗ như cũ. Ngay lúc người chơi vào map, bot đã ở sẵn thì đứng sẵn ở chỗ làm việc
        /// </summary>
        public const double GATE_NEAR = 2, PC_LEAVE_S = 30;
        public const int PC_LEAVE_PATH = 160;
        /// <summary>
        /// Đi đường dài: đường từ RIDE_D ô trở lên thì bot từ cấp RIDE_LVL có RIDE_P phần lên ngựa (tốc chạy nhân 1 + RIDE_SPEED, tối đa RIDE_MAX
        /// bot cưỡi cùng lúc cho nhẹ máy); đi bộ đường từ LEAP_D ô mà đoạn trước mặt thoáng thì LEAP_P phần mỗi lần nghĩ dùng khinh công
        /// (bot từ cấp 10, giãn cách LEAP_CD giây)
        /// </summary>
        public const double RIDE_D = 16, RIDE_LVL = 20, RIDE_P = 0.5, RIDE_SPEED = 0.4, LEAP_D = 8, LEAP_P = 0.3, LEAP_CD = 4;
        public const int RIDE_MAX = 3;
        /// <summary>Ngồi nghỉ, chào: bot dạo thành đứng nghỉ có SIT_P phần ngồi xuống (ngồi lâu gấp rưỡi); tới gần người chơi (CHAO_R ô) lần đầu có CHAO_P phần vẫy tay</summary>
        public const double SIT_P = 0.06, CHAO_R = 5, CHAO_P = 0.3;
        /// <summary>Bot dạo thành đứng nghỉ TOWN_IDLE_MIN..MAX giây (nhân 1 + máu buôn bán) giữa hai lần đi (trước 28/12/2026: 6..26 giây)</summary>
        public const double TOWN_IDLE_MIN = 3, TOWN_IDLE_MAX = 12;
        /// <summary>Treo máy: TREO_TOWN phần ngồi yên trong thành, còn lại ở map luyện công</summary>
        public const double TREO_TOWN = 0.12;
        /// <summary>
        /// Ưu tiên hiện thân (giữ trần GhViewCap): 3 đang tương tác với người chơi (giao dịch, PK) hay làm cùng việc, cùng bãi; 2 làm việc
        /// có mục đích (nhiệm vụ, trồng cây, đi đường, bày sạp); 1 tụ tập, luyện công, treo máy ở map ngoài; 0 dạo thành, ngồi treo máy trong thành. Đủ trần mà có bot ưu tiên cao
        /// hơn thì mỗi lần đồng bộ cho một bot ưu tiên 0, 1 rời map qua cổng
        /// </summary>
        public const int PRIO_TALK = 3, PRIO_JOB = 2, PRIO_GRIND = 1, PRIO_IDLE = 0;
        /// <summary>
        /// Giành vật nhiệm vụ, thủ lĩnh (vòng 2, G2): bot làm cùng bước với người chơi có GIANH_P phần quyết giành ở bước đó [Đ]; vật, thủ lĩnh bị
        /// giành hiện lại sau GIANH_BACK_MIN..MAX giây; giành được thì GIANH_SAY_P phần cà khịa trên kênh Lân cận
        /// </summary>
        public const double GIANH_P = 0.5, GIANH_BACK_MIN = 30, GIANH_BACK_MAX = 45, GIANH_SAY_P = 0.7;
        /// <summary>
        /// Cây của bot sống lâu ở tầng thế giới (vòng 2, G5, trong phiên): cây chín ở thành người chơi không đứng thì TREE_OFF_MIN..MAX giây sau
        /// chủ cây (nếu online) ra thu, chủ cây offline quá TREE_OFF_WAIT giây thì cây coi như bỏ; cây chín ở thành người chơi đang đứng mà chủ
        /// cây online chưa ở đây thì gọi chủ cây tới thu, chờ thêm TREE_CALL_WAIT giây. Bot có cây chưa thu, lúc chọn việc mới có CAY_BACK_P phần
        /// về chăm cây [Đ]
        /// </summary>
        public const double TREE_OFF_MIN = 60, TREE_OFF_MAX = 300, TREE_OFF_WAIT = 1800, TREE_CALL_WAIT = 90, CAY_BACK_P = 0.35;

        /// <summary>Cấp tăng mỗi giờ online theo cấp hiện tại (trước khi nhân LVL_SPEED, Rate và độ chăm cày)</summary>
        public static double LvlPerHour(double lvl) => lvl < 20 ? 1.6 : lvl < 40 ? 0.9 : lvl < 60 ? 0.5 : lvl < 80 ? 0.2 : lvl < 100 ? 0.08 : 0.03;
        /// <summary>
        /// Hệ số tốc độ lên cấp của mọi bot (chủ dự án 01/01/2027 tăng tốc): bot online khoảng một phần ba thời gian nên mỗi ngày thật bot cấp 60
        /// tới 80 lên khoảng 6 cấp, 80 tới 100 khoảng 2,5 cấp, trên 100 khoảng 1 cấp (trước đó 1,5, 0,6, 0,2). Chủ dự án 02/01/2027 tăng tốc độ
        /// lên cấp 20%: 4 thành 4,8
        /// </summary>
        public const double LVL_SPEED = 4.8;
        /// <summary>
        /// Cấp bot so với người chơi: hồ sơ mới lấy cấp người chơi cộng LVL_LO tới LVL_HI (chủ dự án 01/01/2027; trước đó một phần ba quanh cấp
        /// người chơi, một phần ba cao hơn 10 tới 40, một phần ba thấp hơn 5 tới 25). Cấp bot chỉ gieo lúc tạo thế giới rồi tự lên theo giờ, chậm
        /// hơn người chơi nhiều, nên thế giới đã có được gieo lại một lần theo cấp người chơi lúc đó (cờ K_GIEO trong c.Mats, không đổi save)
        /// </summary>
        public const double LVL_LO = -5, LVL_HI = 20;
        public const string K_GIEO = "gh_gieo_cap";
        /// <summary>
        /// Trùng sinh riêng của bot (chủ dự án chốt 02/01/2027): hồ sơ mới lấy số lần trùng sinh của người chơi cộng RB_LO tới RB_HI (cố định theo
        /// bot, không âm); thế giới đã có gieo một lần khi nạp (cờ K_TS trong c.Mats), cùng lúc gán phe cố định (SideOf)
        /// </summary>
        public const double RB_LO = -1, RB_HI = 1;
        public const string K_TS = "gh_ts_phe";
        static Dictionary<string, string> sides;
        /// <summary>
        /// Phe chiến trường cố định của bot (chủ dự án chốt 02/01/2027): xếp mọi hồ sơ theo băm id, nửa đầu phe Tống, nửa sau phe Liêu, nên hai phe
        /// luôn bằng nhau và không đổi giữa các lần chơi
        /// </summary>
        public static string SideOf(GhDef d)
        {
            if (sides == null)
            {
                var all = new List<GhDef>(ALL); all.Sort((a, b) => Mix(Hash(a.Id), 0x51de).CompareTo(Mix(Hash(b.Id), 0x51de)));
                var m = new Dictionary<string, string>(); for (int i = 0; i < all.Count; i++) m[all[i].Id] = i < all.Count / 2 ? Points.SIDE_TONG : Points.SIDE_LIEU;
                sides = m;
            }
            return sides.TryGetValue(d.Id, out var s) ? s : Points.SIDE_TONG;
        }

        /// <summary>
        /// Kênh chat Thế giới: số tin tự nói mỗi phút theo số bot online; cộng lời đáp (REPLY_P), chuỗi cãi nhau, tin than chết, tin đội bot thì
        /// cao điểm khoảng 7 tin (đo 23/12/2026: trần 5 tin tự nói ra khoảng 10 tin mỗi phút nên hạ xuống 3,5); nhân cài đặt tần suất của
        /// người chơi. Rao bán bằng RAO_K phần số tin Thế giới
        /// </summary>
        public static double WorldPerMin(int online) => Math.Max(0.3, Math.Min(3.5, online / 20.0));
        public const double RAO_K = 0.35;
        /// <summary>Thông báo hệ thống (cường hóa, mốc cấp) mỗi phút khi đủ 50 bot online</summary>
        public const double SYS_PER_MIN = 0.12;
        /// <summary>Tin có lời đáp: xác suất có bot đáp, và nhịp chờ trước khi đáp (giây, chưa tính thời gian gõ)</summary>
        public const double REPLY_P = 0.55, REPLY_MIN = 2.5, REPLY_MAX = 10;
        /// <summary>Gõ sai một chữ rồi sửa bằng dấu sao ở tin sau</summary>
        public const double TYPO_P = 0.05;
        /// <summary>Nhớ chừng này câu gần nhất của mỗi kênh để không nói lại y hệt</summary>
        public const int RECENT = 160;

        /// <summary>60 người mới: tên, phái, nữ hay không (Thiếu Lâm toàn nam; Nga Mi, Thúy Yên toàn nữ)</summary>
        static readonly (string name, string sect, bool female)[] NEW =
        {
            ("Cao Thủ Ngủ Gật", "thieulam", false), ("Thiết Quyền Bọc Bông", "thieulam", false), ("Nam Đế Ăn Chay", "thieulam", false),
            ("Chưởng Môn Sợ Ma", "thieulam", false), ("DaiCaHocSinh", "thieulam", false), ("AnhBaBienKinh", "thieulam", false),
            ("Kiếm Khách Hết Pin", "vodang", false), ("Lệnh Hồ Xung Nhầm", "vodang", false), ("Nhất Kiếm Lỡ Tay", "vodang", true),
            ("KiemThanVoDoi", "vodang", false), ("VoDangBatTu", "vodang", false), ("DaoSiNghienTra", "vodang", true),
            ("Tiểu Muội Hay Dỗi", "ngami", true), ("Tiểu Long Nữ Mất Ngủ", "ngami", true), ("Mỹ Nhân Ăn Ớt", "ngami", true),
            ("TieuLongNu2008", "ngami", true), ("NgaMyCuteXiu", "ngami", true), ("CoBeHayKhoc", "ngami", true),
            ("Độc Cô Cầu Bại Liên Tục", "duongmon", false), ("SatThuBongDem", "duongmon", false), ("Đao Phủ Run Tay", "duongmon", false),
            ("xXDocCoXx", "duongmon", false), ("BeNa2k9", "duongmon", true), ("Vô Danh Có Họ", "duongmon", false),
            ("Tây Độc Hết Độc", "ngudoc", false), ("Thần Y Chữa Lợn Lành", "ngudoc", true), ("ChiPheoTuyenChau", "ngudoc", false),
            ("MeoMapBienKinh", "ngudoc", true), ("Phá Gia Chi Tử", "ngudoc", false), ("DanChoiPhongDo", "ngudoc", false),
            ("Bắc Cái Đi Xe", "caibang", false), ("Tiêu Phong Xe Buýt", "caibang", false), ("Lão Ngoan Đồng Hồ", "caibang", false),
            ("Huynh Đệ Mượn Tiền", "caibang", false), ("ThichAnPho", "caibang", true), ("KoBietDanh", "caibang", false),
            ("Quách Tĩnh Hay Quên", "duonggia", false), ("Bạch Y Dính Mỡ", "duonggia", true), ("BoDoiTuyenChau", "duonggia", false),
            ("Hiệp Sĩ Chạy Bo", "duonggia", false), ("TrumCuoiTK", "duonggia", false), ("BaoKeChoDem", "duonggia", false),
            ("Đông Tà Lạc Hướng", "conlon", false), ("Thiên Hạ Đệ Nhị", "conlon", false), ("Thánh Nhọ", "conlon", false),
            ("SuPhuDiVang", "conlon", false), ("caothukobietboi", "conlon", false), ("NoobChuyenNghiep", "conlon", true),
            ("Ma Đao Cùn", "minhgiao", false), ("Bá Đạo Tổng Tài Ve Chai", "minhgiao", false), ("Lão Đại Nợ Ngân Hàng", "minhgiao", false),
            ("xXThanhCayDemXx", "minhgiao", false), ("VuaTreoMay", "minhgiao", false), ("ThuongNhanMauMat", "minhgiao", true),
            ("Kiếm Thần Ăn Mì Gói", "thuyyen", true), ("TieuMuoiXinhGai", "thuyyen", true), ("Hoa Khôi Bán Cá", "thuyyen", true),
            ("ThanhBaoThanhDo", "thuyyen", true), ("Đại Tỷ Đòi Nợ", "thuyyen", true), ("Công Chúa Ngủ Ngày", "thuyyen", true),
        };

        /// <summary>Vài bot có nét riêng theo tên (kiểu lịch, tính cách); còn lại sinh từ băm id</summary>
        static void Special(GhDef d)
        {
            switch (d.Name)
            {
                case "VuaTreoMay": d.Kind = 3; d.Fun = 0.05; d.Grind = 1; break;
                case "xXThanhCayDemXx": d.Kind = 0; d.Salty = 0.95; d.War = 0.9; break;
                case "DaiCaHocSinh": case "TieuLongNu2008": case "BeNa2k9": d.Kind = 2; break;
                case "ThuongNhanMauMat": case "Lão Đại Nợ Ngân Hàng": case "Bá Đạo Tổng Tài Ve Chai": d.Trade = 0.95; break;
                case "Hồng Nhan Bạo Lực": case "Sư Thái Nóng Tính": d.Salty = 0.9; d.War = 0.9; break;
                case "caothukobietboi": d.Type = 3; break;
            }
        }

        /// <summary>Cả dàn 100 người, thứ tự cố định: 40 người tổ đội trước, rồi 60 người mới</summary>
        public static readonly List<GhDef> ALL = new List<GhDef>();
        static readonly Dictionary<string, GhDef> BY_ID = new Dictionary<string, GhDef>();
        public static GhDef Of(string id) => id != null && BY_ID.TryGetValue(id, out var d) ? d : null;

        static GiangHo()
        {
            // Nhánh của mỗi phái theo thứ tự gặp trong dàn tổ đội (đủ 22 nhánh), người mới xoay vòng qua các nhánh đó
            var branches = new Dictionary<string, List<string>>();
            foreach (var b in Bots.ALL)
            {
                if (!branches.TryGetValue(b.Sect, out var l)) branches[b.Sect] = l = new List<string>();
                if (!l.Contains(b.Branch)) l.Add(b.Branch);
            }
            foreach (var b in Bots.ALL) Add(new GhDef { Id = b.Id, Name = b.Name, Sect = b.Sect, Branch = b.Branch, Female = b.Female, Party = b });
            var turn = new Dictionary<string, int>();
            for (int i = 0; i < NEW.Length; i++)
            {
                var (name, sect, female) = NEW[i];
                turn.TryGetValue(sect, out int k); turn[sect] = k + 1;
                // Phái tạm đóng không còn trong dàn tổ đội (Bots đã đổi): lấy nhánh đầu của phái rồi Add đổi sang nhánh còn mở
                string branch = branches.TryGetValue(sect, out var br) ? br[(k + 1) % br.Count] : Skills.BranchesOf(sect).Find(_ => true)?.Id ?? "";
                Add(new GhDef { Id = "gh" + (i + 41).ToString("000"), Name = name, Sect = sect, Branch = branch, Female = female });
            }
        }

        static void Add(GhDef d)
        {
            // Phái, nhánh tạm đóng (Skills.CLOSED_SECTS, CLOSED_BRANCHES): người mới mang phái đó đổi sang nhánh còn mở (người tổ đội đã đổi ở Bots)
            if (Skills.Closed(d.Sect, d.Branch)) { var (s, br) = Skills.OpenAlt(d.Id, d.Female, d.Sect); d.Sect = s; d.Branch = br; }
            uint h = Hash(d.Id);
            double R(int salt) => (Mix(h, (uint)salt) & 0xffffff) / (double)0x1000000;
            // Kiểu lịch theo tỉ lệ KIND_SHARE
            int pick = (int)(R(1) * 100), acc = 0; d.Kind = KINDS.Length - 1;
            for (int i = 0; i < KIND_SHARE.Length; i++) { acc += KIND_SHARE[i]; if (pick < acc) { d.Kind = i; break; } }
            // Tên kiểu game thủ (viết liền) thì gõ không dấu hoặc lười; tên có dấu thì gõ đủ dấu hoặc viết tắt
            bool gamer = d.Name.IndexOf(' ') < 0;
            d.Type = gamer ? (R(2) < 0.5 ? 1 : 3) : (R(2) < 0.55 ? 0 : 2);
            d.War = R(3) * R(3); d.Fun = 0.2 + R(4) * 0.8; d.Salty = R(5); d.Trade = R(6) * R(6); d.Grind = R(7);
            d.Cps = 3 + R(8) * 5; d.Rate = 0.7 + R(9) * 0.4;
            Special(d);
            ALL.Add(d); BY_ID[d.Id] = d;
        }

        /// <summary>Băm chuỗi FNV-1a 32 bit (string.GetHashCode đổi theo từng lần chạy .NET)</summary>
        public static uint Hash(string s)
        {
            unchecked { uint h = 2166136261; foreach (var ch in s) { h ^= ch; h *= 16777619; } return h; }
        }

        /// <summary>Trộn hai số 32 bit (murmur3 finalizer), để lấy nhiều số ngẫu nhiên cố định từ một hạt</summary>
        public static uint Mix(uint a, uint b)
        {
            unchecked
            {
                uint h = a ^ (b * 0x9e3779b9u);
                h ^= h >> 16; h *= 0x85ebca6bu; h ^= h >> 13; h *= 0xc2b2ae35u; h ^= h >> 16; return h;
            }
        }

        /// <summary>Số 0..1 cố định theo (bot, ngày, muối): lệch hứng chơi trong ngày, bỏ game</summary>
        public static double DayRoll(GhDef d, double day, int salt) => (Mix(Mix(Hash(d.Id), (uint)(long)day), (uint)salt) & 0xffffff) / (double)0x1000000;

        /// <summary>Giờ trong ngày (0..23) và thứ trong tuần (0 là chủ nhật) theo GMT+7, từ đồng hồ giờ thật (ms)</summary>
        public static int HourOf(double epochMs) => Economy.HourOf(epochMs);
        public static int WeekdayOf(double epochMs) => (int)((Economy.DayOf(epochMs) + 4) % 7 + 7) % 7;

        /// <summary>Xác suất bot đang online lúc này (đã tính lệch trong ngày, cuối tuần); 0 khi đang bỏ game</summary>
        public static double OnlineP(GhDef d, double epochMs)
        {
            double day = Economy.DayOf(epochMs); int wd = WeekdayOf(epochMs); bool weekend = wd == 0 || wd == 6;
            double p = HOURS[d.Kind][HourOf(epochMs)] * (1 + (DayRoll(d, day, 7) * 2 - 1) * DAY_JITTER);
            if (KINDS[d.Kind] == "cuoituan") p *= weekend ? CUOITUAN_WEEKEND : CUOITUAN_WEEKDAY;
            else if (weekend) p *= WEEKEND_K;
            return Math.Max(0, Math.Min(0.97, p));
        }
    }
}
