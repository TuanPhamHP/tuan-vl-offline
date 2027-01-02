// Port của src/sim/char.ts: kiểu dữ liệu Char, QState, NewLook (hàm ở Chars.cs).
// Tên trường JSON là camelCase của tên C# (CamelCaseNamingStrategy trong Save/Json.cs), trùng tên của bản web.
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;

namespace LacKiem.Sim
{
    /// <summary>Tiến độ một nhiệm vụ đang làm: bước hiện tại (bằng số bước là xong mọi bước, chờ trả) và bộ đếm của bước đó</summary>
    public class QState
    {
        public double Step;
        public double N;
    }

    /// <summary>
    /// Hai ô chiêu chuột và phím tắt (vo-cong.md mục 7, save bản 10), cộng các bộ chiêu của cụm chiêu trên màn hình (save bản 11).
    /// Lưu theo nhân vật; auto không dùng, vẫn gọi lệnh như người chơi.
    /// </summary>
    public class Hotbar
    {
        /// <summary>Chiêu ở ô chuột trái, chuột phải; rỗng là trống (ô trái trống thì đánh bằng đòn thường)</summary>
        public string L, R;
        /// <summary>Phím tắt (Q, W, E…) → chiêu và ô chuột nó nạp vào</summary>
        public JsMap<HotKey> Keys;
        /// <summary>
        /// Các bộ chiêu (Game.BAR_SETS bộ, mỗi bộ Game.BAR_SLOTS ô, rỗng là ô trống): người chơi xếp chiêu vào ô rồi đổi qua lại giữa
        /// các bộ ngay trên màn hình (chủ dự án chốt 18/12/2026, phái có hàng chục chiêu thì một bộ không đủ). Từ save bản 33 ô còn giữ
        /// được vật phẩm, trang bị, thú cưỡi dạng "o:&lt;khóa ô vật phẩm&gt;" (Data/OVatPham.cs, Game.OBoChieu.cs, chủ dự án chốt 29/12/2026)
        /// </summary>
        public List<List<string>> Sets;
        /// <summary>Bộ đang dùng (0 là bộ đầu)</summary>
        public double Set;
    }
    public class HotKey
    {
        /// <summary>Id chiêu; ô chuột: 'L' | 'R'</summary>
        public string S, M;
    }

    /// <summary>Truy nã: { on, map, mob, need, n, done }</summary>
    public class Bounty
    {
        public bool On;
        public string Map;
        public string Mob;
        public double Need;
        public double N;
        public double Done;
    }

    /// <summary>Thống kê: { kills, deaths, time, bosses, botTime }</summary>
    public class CharStat
    {
        public double Kills;
        public double Deaths;
        public double Time;
        public double Bosses;
        public double BotTime;
    }

    /// <summary>Bộ đếm trong ngày: { day, deaths }</summary>
    public class Daily
    {
        public double Day;
        public double Deaths;
        /// <summary>Số lượt vào Tàng Kiếm Sơn Trang trong ngày (save bản 21; TangKiem.DAILY_MAX lượt, từ lượt 2 tốn Anh Hùng Thiếp)</summary>
        public double Tk;
    }

    /// <summary>Giang hồ 100 người chơi ảo (save bản 23): giờ cập nhật cuối (ms, theo Epoch), ngày đã xét bỏ game, hồ sơ từng bot</summary>
    public class GhWorld
    {
        public double T, Day;
        public List<GhBot> Bots;
        /// <summary>
        /// Sạp ủy thác offline (trường tùy chọn, vẫn bản 23): món người chơi đã mua ở sạp nào, ngày nào (GhBot chỉ dùng Id, StallDay, Sold);
        /// quỹ giang hồ (đồng) chưa tiêu; ngày đã cộng tiền bán cho người khác lần cuối
        /// </summary>
        public List<GhBot> Off;
        public double Fund, FundDay;
        /// <summary>Đấu giá (trường tùy chọn, vẫn bản 23): các lượt trả giá của người chơi; hòm giữ món đã thắng mà túi đầy</summary>
        public List<AucBid> Auc;
        public List<AucBox> AucBoxes;
    }

    /// <summary>
    /// Một lượt trả giá của người chơi ở lô I của phiên S: số tiền đã giữ (đồng), lúc trả (ms), cấp dùng để sinh lô (L); Buy là mua đứt;
    /// Back là đã bị vượt giá và đã trả lại tiền; Done là phiên của lô đã chốt
    /// </summary>
    public class AucBid
    {
        public double S, I, Amt, T, L;
        public bool Buy, Back, Done;
    }

    /// <summary>Một món trong hòm đấu giá: đồ (It) hoặc món hàng (Goods × N)</summary>
    public class AucBox
    {
        public Item It;
        public string Goods;
        public double N;
    }

    /// <summary>PK của người chơi (giang hồ vòng 6, save bản 23): chế độ (Game.PK_MODES); điểm PK 0..GiangHo.PK_MAX; cừu nhân (id bot đã giết người chơi)</summary>
    /// <summary>Một dòng của Char.MountInfo: giờ hết hạn (ms theo Char.Epoch, null là vĩnh viễn), độ bền đang có (null là đầy), dòng "mã:cấp" gắn thêm</summary>
    public class MountTag
    {
        public double? Exp;
        public double? Dur;
        public List<string> Lines;
    }

    public class PkState
    {
        public string Mode;
        public double Pts;
        public List<string> Foes;
        /// <summary>Giây ngồi đại lao còn lại (đầu thú ở Bộ đầu Biện Kinh); 0 là không ngồi tù</summary>
        public double Jail;
    }

    /// <summary>Hồ sơ một bot giang hồ: cấp (có phần lẻ), tiền (đồng), thân thiện với người chơi, bỏ game tới lúc (ms, 0 là không), map đang ở</summary>
    public class GhBot
    {
        public string Id, Map;
        public double Lvl, Money, Fr, Quit;
        /// <summary>Sạp hàng: ngày (theo DayOf) của hàng đang bày; số hiệu món đã bán trong ngày (món hàng bán từng cái nên có thể lặp); số đã thu theo từng đơn thu mua</summary>
        public double StallDay, StallLvl;
        public List<double> Sold, Bought;
        /// <summary>
        /// Xã hội (vòng 8, trường tùy chọn, vẫn bản 23): thành hảo hữu lúc (ms, 0 là không); lần cuối có chuyện với người chơi (ms) và chuyện
        /// gì (cho tab Gần đây); điểm PK kiếm thêm do giết người chơi
        /// </summary>
        public double Pal, Met, Pk;
        public string MetWhy;
        /// <summary>Quỹ giang hồ đã nâng cho bot này (trường tùy chọn): số bậc phẩm chất đồ thêm (0..2), cấp cường hóa mọi món</summary>
        public double Gear, Plus;
        /// <summary>
        /// Số lần trùng sinh riêng của bot (trường tùy chọn, chủ dự án chốt 02/01/2027): lên GiangHo.LVL_MAX thì trùng sinh về cấp
        /// Economy.REBIRTH_START như người chơi, dùng ở mọi nơi bot hiện thân, kể cả chiến trường, Quần Hùng
        /// </summary>
        public double Rebirth;
        /// <summary>Phe chiến trường cố định của bot ("tong", "lieu"; trường tùy chọn, GiangHo.SideOf, chủ dự án chốt 02/01/2027)</summary>
        public string Side;
    }

    /// <summary>
    /// Việc sư môn đang làm (save bản 12): loại việc, đích, số cần và số đã đạt, thành đã nhận. On tắt thì các trường khác không có nghĩa.
    /// </summary>
    public class SectTask
    {
        public bool On;
        /// <summary>'kill' (hạ quái) | 'collect' (thu vật phẩm quái rơi) | 'talk' (đưa thư cho một người ở thành khác)</summary>
        public string Kind;
        /// <summary>Map của bãi quái (hạ quái, thu vật phẩm) hoặc thành của người nhận thư</summary>
        public string Map;
        public string Mob;
        public string Npc;
        /// <summary>Tên vật phẩm phải thu, chụp lúc nhận việc</summary>
        public string Item;
        /// <summary>Thành đã nhận việc</summary>
        public string Hub;
        public double Need;
        public double N;
    }

    /// <summary>
    /// Nhiệm vụ sư môn (save bản 12): điểm sư môn, việc đang làm, số việc đã trả trong ngày `Day` (ngày GMT+7, Economy.DayOf),
    /// chuỗi việc liên tiếp của vòng đang làm, số vòng và tổng số việc đã xong.
    /// </summary>
    public class SectWork
    {
        /// <summary>Điểm sư môn tích lũy: chỉ tăng, xét danh hiệu và điều kiện mặc đồ sư môn</summary>
        public double Pts;
        /// <summary>Điểm sư môn tiêu được (save bản 13): nhận điểm thì tăng cùng Pts, mua đồ sư môn thì trừ</summary>
        public double Spend;
        public SectTask Task;
        public double Day;
        public double Today;
        public double Streak;
        public double Rounds;
        public double Done;
    }

    /// <summary>
    /// Một cây đang trồng (save bản 14): loại cây (PlantDef.Id), map và ô, lúc trồng theo đồng hồ giờ thật (ms, Char.Epoch) nên tắt game
    /// cây vẫn lớn; Roll là dòng thưởng đã gieo lúc trồng (Hồ Lô Hên Xui: màu quả), −1 là gieo lúc thu; Done là lúc đã thu (0 là chưa).
    /// </summary>
    public class PlantT
    {
        public string Kind, Map;
        public double X, Y, At, Roll, Done;
    }

    /// <summary>Toàn bộ dữ liệu được lưu của một nhân vật. Đổi cấu trúc thì tăng SAVE_V và thêm bước migrate trong SaveFile.cs.</summary>
    public class Char
    {
        // Thứ tự khai báo theo thứ tự trường của newChar, để JSON ra giống bản web
        public double V;
        public string Name;
        /// <summary>SectId</summary>
        public string Sect;
        /// <summary>Nhánh đã chọn lúc bái sư (BranchDef.Id, save bản 9); rỗng khi là Tân Thủ hoặc phái chưa làm lại theo nhánh</summary>
        public string Branch;
        /// <summary>Giới tính, kiểu tóc (0 đến 2), màu tóc; chọn lúc tạo nhân vật</summary>
        public double HairStyle;
        public string HairColor;
        /// <summary>Loài muông thú chibi chọn lúc tạo nhân vật (renderer 3D); xem SPECIES trong Data/Looks.cs</summary>
        public string Species;
        /// <summary>Gender: 'nam' | 'nu'</summary>
        public string Gender;
        public double Lvl;
        public double Xp;
        /// <summary>Tiền thường, đơn vị Đồng (1 Bạc = 1024 Đồng, 1 Vàng = 1024 Bạc)</summary>
        public double Money;
        /// <summary>Linh thạch khóa và linh thạch thường</summary>
        public double LsK;
        public double LsT;
        public double Iron;
        /// <summary>Record&lt;AttrId, number&gt;</summary>
        public JsMap<double> Attr;
        public double AttrPts;
        /// <summary>Cấp từng chiêu đã học, gồm cả chiêu của nhánh cũ (giữ cấp, không có tác dụng)</summary>
        public JsMap<double> Skills;
        /// <summary>Điểm võ công của bộ chiêu kiểu cũ; nhánh kiểu mới lên cấp chiêu bằng kinh nghiệm và tiền</summary>
        public double SkillPts;
        /// <summary>Hai ô chuột và phím tắt (save bản 10)</summary>
        public Hotbar Hotbar;
        /// <summary>Số lần đã trùng sinh</summary>
        public double Rebirth;
        /// <summary>Partial&lt;Record&lt;Slot, Item&gt;&gt;</summary>
        public JsMap<Item> Equip;
        public List<Item> Bag;
        /// <summary>Số bình theo phẩm cấp 0 đến 5 (POTS trong Economy.cs), khóa 'hp', 'mp'</summary>
        public JsMap<List<double>> Pots;
        /// <summary>Vật phẩm xếp chồng theo id, xem MATS trong Data/Economy.cs</summary>
        public JsMap<double> Mats;
        /// <summary>Rương ở Thủ khố (save bản 18, Data/Box.cs): đồ gửi, số trang đã mở, tiền gửi (Đồng); Thủ khố ở thành nào cũng mở chung một rương</summary>
        public List<Item> Box;
        /// <summary>Thương Hải Châu (save bản 24, Data/ThuongHai.cs): 7 ô châu khóa "1" … "7", Tráp tối đa ThuongHai.BAG_MAX món</summary>
        public JsMap<Item> Pearls;
        public List<Item> PearlBag;
        /// <summary>Thể lực đang có (save bản 25, Game.Stamina.cs); null là đầy (Stats.StaminaMax)</summary>
        public double? Stamina;
        public double BoxPages;
        public double BoxMoney;
        /// <summary>
        /// Vật phẩm xếp chồng gửi ở rương Thủ khố (save bản 27, Game.Box.cs): khóa y như trong Mats nên phần khóa và phần tự do giữ nguyên
        /// trạng thái khi gửi, rút; mỗi khóa một ô rương
        /// </summary>
        public JsMap<double> BoxMats;
        /// <summary>Bình thuốc gửi ở rương Thủ khố (save bản 27): số bình theo phẩm cấp như Pots, khóa 'hp', 'mp'; mỗi BoxRules.POT_STACK bình một ô</summary>
        public JsMap<List<double>> BoxPots;
        public string Map;
        public double X;
        public double Y;
        public double NextId;
        /// <summary>Nhiệm vụ đang làm (id → bước hiện tại, bộ đếm của bước); nhiệm vụ đã trả</summary>
        public JsMap<QState> Quests;
        public List<string> Qdone;
        public Bounty Bounty;
        public JsMap<double> BossAt;
        public CharStat Stat;
        public BotCfg Bot;
        public bool BotOn;
        public double Seen;
        public double Clock;
        /// <summary>Đồng hồ giờ thật (ms UTC), chạy theo nhịp sim; dùng để tính ngày theo GMT+7</summary>
        public double Epoch;
        /// <summary>Bộ đếm trong ngày, về 0 khi qua ngày</summary>
        public Daily Daily;
        /// <summary>Nhiệm vụ sư môn: điểm, việc đang làm, bộ đếm ngày và chuỗi (save bản 12)</summary>
        public SectWork Sumon;
        /// <summary>Danh vọng (save bản 13): một số chung, chỉ tăng; điều kiện học kỹ năng và tham gia hoạt động</summary>
        public double Fame;
        /// <summary>
        /// Công trạng tích lũy (xét quân hàm; bị hạ trong chiến trường thì trừ chút ít như server) và điểm tích lũy chiến trường (task 707 của
        /// server: chỉ có từ trận chiến trường, tiêu khi đổi trang bị chiến trường)
        /// </summary>
        public double Merit, MeritSpend;
        /// <summary>Phe chiến trường: "" chưa chọn, "tong", "lieu" (Points.SIDE_*)</summary>
        public string Side;
        /// <summary>Cây đang trồng (save bản 14), mỗi loại nhiều nhất một cây</summary>
        public List<PlantT> Plants;
        /// <summary>Thú cưỡi đã có (id trong Data/Mounts.cs, save bản 16), theo thứ tự nhận</summary>
        public List<string> Mounts;
        /// <summary>Thú cưỡi ở ô thú cưỡi (id); rỗng là ô trống</summary>
        public string Mount;
        /// <summary>Đang cưỡi con ở ô thú cưỡi</summary>
        public bool Riding;
        /// <summary>
        /// Hạn dùng, độ bền, dòng script gắn thêm của từng thú cưỡi theo id (docs/thiet-ke/thu-cuoi.md mục 3.3, Game.MountWear.cs); con không có
        /// dòng là vĩnh viễn, đầy độ bền. Null khi không con nào có dòng (save cũ không có trường này, không đổi SAVE_V)
        /// </summary>
        public JsMap<MountTag> MountInfo;
        /// <summary>Mật tịch đang sở hữu (save bản 20) và cuốn đang mang ở ô Mật tịch (Book.Id, 0 là ô trống)</summary>
        public List<Book> Books;
        public double BookOn;
        /// <summary>Sách trấn phái 0,112 đang mang ở ô mật tịch phụ (Book.Id, 0 là ô trống; Data/TranPhai.cs)</summary>
        public double BookPhu;
        /// <summary>Tu vi (điểm để luyện mật tịch) và số giây đang mở game đã tích chưa đủ một lần cộng (Jx2Books.TUVI_STEP)</summary>
        public double TuVi, TuViT;
        /// <summary>Số giây tọa thiền còn hưởng hệ số của Tiểu Nhân sâm (×2) và Đại Nhân sâm (×4)</summary>
        public double SamTieu, SamDai;
        /// <summary>Luyện kỹ: mỗi cấp tốn gấp đôi, mọi bậc +1 (nút trong tab Mật tịch)</summary>
        public bool LuyenKy;
        /// <summary>Lịch luyện (task 3409 của server, save bản 26): điểm để luyện tầng Chân Võ, đổi từ tu vi 300:1, giữ tối đa ChanVo.LL_MAX</summary>
        public double LichLuyen;
        /// <summary>Kỷ Yếu Chân Võ đang giữ (save bản 26, Game.ChanVo.cs); không chiếm ô hành trang [Đ]</summary>
        public List<CvNote> KyYeu;
        /// <summary>Giang hồ 100 người chơi ảo (save bản 23); null là chưa dựng, Game dựng khi bật GhOn</summary>
        public GhWorld Gh;
        /// <summary>PK (giang hồ vòng 6, save bản 23); null là chưa có, Game dựng khi cần</summary>
        public PkState Pk;
        /// <summary>Linh Điền, Luyện Đan, Thế Lực (docs/thiet-ke/the-luc.md, 24/12/2026); null là chưa mở, Game dựng khi đạt TheLuc.OPEN_LVL</summary>
        public TlState TheLuc;
        /// <summary>Phúc Lợi, mục Tiêu Linh Thạch (save bản 29, Game.TieuLinhThach.cs): bộ đếm ngày, tháng và các mốc đã nhận; null là chưa có</summary>
        public SpendState Tlt;
        /// <summary>
        /// Hàng 8 ô phím tắt vật phẩm dưới khung chat bản máy tính, phím 1 tới 8 (save bản 30, ô 1, ô 2 mặc định thuốc nhanh từ bản 31;
        /// Data/OVatPham.cs, Game.OVatPham.cs): mỗi ô là khóa một món dùng được ("pot:&lt;dòng&gt;:&lt;cấp&gt;" cho bình thuốc, "nhanh:hp",
        /// "nhanh:mp" cho thuốc nhanh, id món hàng; từ bản 33 "tb:&lt;id món&gt;" cho trang bị, "ngua:&lt;id&gt;" cho thú cưỡi), "" là ô trống; hết món
        /// hay món mất thì ô vẫn giữ gán
        /// </summary>
        public List<string> ItemBar;
        /// <summary>
        /// Tọa thiền lúc ghi save (save bản 32, Game.UyThacMt.cs): Book.Id của cuốn đang luyện, 0 là không ngồi, và tầng Chân Võ đang luyện, 0 là
        /// luyện mật tịch thường. Nạp lại thì Game ngồi lại nếu vẫn ngồi được, Runtime ủy thác luyện bù thời gian vắng mặt bằng Bạch Câu Hoàn
        /// </summary>
        public double MedOn, MedCv;
        /// <summary>
        /// Nhân vật Nga Mi Phật gia đi kèm (save bản 34, docs/thiet-ke/buff-nga-mi.md, Game.NgaMi.cs): không hiện thân, cấp, kinh nghiệm,
        /// tiềm năng, chiêu, 9 ô đồ riêng; nút Nga Mi Phật gia trên HUD đặt các chiêu tăng sức của nó lên nhân vật chính. Danh vọng, điểm sư
        /// môn, công trạng, phe đọc của nhân vật chính (Game.NmSync). Null là chưa tạo
        /// </summary>
        public Char NgaMi;
    }

    /// <summary>
    /// Linh thạch thường đã tiêu ở Ngự Các (save bản 29, Data/TieuLinhThach.cs): ngày (Economy.DayOf) và tháng (năm × 12 + tháng, GMT+7) của
    /// hai bộ đếm, số đã tiêu, các mốc đã nhận dạng bit. Một lần tiêu cộng vào cả hai bộ đếm; qua ngày, qua tháng thì Game tự trao quà đã
    /// đạt mà chưa nhận rồi đưa bộ đếm về 0
    /// </summary>
    public class SpendState
    {
        public double Day, Month;
        public double DaySpent, MonthSpent;
        public double DayClaim, MonthClaim;
    }

    /// <summary>Ngoại hình chọn ở màn tạo nhân vật: loài (bản 3D), giới tính (bản 2,5D)</summary>
    public class NewLook
    {
        public string Species;
        /// <summary>null là 'nam'</summary>
        public string Gender;
    }
}
