// Dữ liệu lưu của Linh Điền, Luyện Đan, Thế Lực (docs/thiet-ke/the-luc.md mục 6), nằm ở Char.TheLuc. Trường JSON camelCase như mọi phần
// khác của save; save cũ không có khối này thì Game dựng khởi đầu khi nhân vật từ cấp mở (TheLuc.OPEN_LVL). Logic ở Game.TheLuc.cs.
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Sim
{
    /// <summary>Toàn bộ trạng thái Thế Lực của một nhân vật</summary>
    public class TlState
    {
        /// <summary>Phiên bản khối này (TheLuc.STATE_V)</summary>
        public double V;
        /// <summary>
        /// Cấp Lõi thế giới (1..60, trước là cấp Thế Lực), bản nguyên (trước là uy vọng), ví nguyên khí (trước là linh thạch Thế Lực), công tắc
        /// tự mua hạt
        /// </summary>
        public double Lvl, Uy, Lt;
        /// <summary>Số điểm tiềm năng Lõi đã cộng cho nhân vật (mỗi cấp Lõi 1 điểm): tẩy điểm, trùng sinh trả lại đúng số này</summary>
        public double Pts;
        public bool AutoBuy;
        /// <summary>Tự cho linh dân dưới TheLuc.AUTO_FEED_AT chăm chỉ ăn một món trong kho mỗi ngày (bản 7, mặc định bật)</summary>
        public bool AutoFeed;
        /// <summary>
        /// Linh thú tự giao đơn (bản 10, mặc định bật, chủ dự án chốt 30/12/2026): mỗi ngày linh thú làm việc Giao hàng giao các đơn ủy thác kho
        /// đủ hàng, cùng luật giao tay
        /// </summary>
        public bool AutoGive;
        /// <summary>Ngày Thế Lực đã qua và số giây chơi đã tích chưa đủ một ngày</summary>
        public double Day, Secs;
        /// <summary>Trạng thái bộ sinh số riêng của ba hệ thống (mulberry32)</summary>
        public double Rng;
        public List<TlPlot> Plots;
        /// <summary>Cấp nghề luyện đan, kinh nghiệm nghề, cấp lò (bản 8 trở về trước; từ bản 9 lò gộp vào cấp Đan phòng, trường chỉ để đọc save cũ), đan phương đã học</summary>
        public double Craft, CraftExp, Furnace;
        public List<string> Recipes;
        /// <summary>Mẻ đang luyện; null là lò trống</summary>
        public TlBrew Brew;
        public List<TlDisciple> Disciples;
        /// <summary>Ứng viên ở NPC chiêu mộ và ngày làm mới kế tiếp</summary>
        public List<TlDisciple> Candidates;
        public double Refresh;
        /// <summary>Kho Thế Lực: khóa (TheLuc.HerbKey, PillKey, SeedKey) → số lượng; giữ thứ tự thêm vào</summary>
        public JsMap<double> Store;
        public List<TlLog> Log;
        /// <summary>Id kế tiếp cho ô đất, đệ tử, linh thú, đơn ủy thác</summary>
        public double NextId;
        /// <summary>Linh thú viên: các con đang nuôi, số khẩu phần trong máng, Linh Phì chưa nhặt</summary>
        public List<TlBeast> Beasts;
        public double Trough, Dung;
        /// <summary>Bảng ủy thác: các đơn đang treo, ngày sớm nhất có đơn mới</summary>
        public List<TlOrder> Orders;
        public double OrderNext;
        /// <summary>Thời tiết hôm nay (TheLuc.WEATHERS); thương nhân du phương đang ghé (null là không) và ngày sớm nhất ghé lần sau</summary>
        public string Weather;
        public TlMerchant Merchant;
        public double MerchantNext;
        /// <summary>
        /// Đan đã dùng cho nhân vật (bản 4): phần trăm cộng vĩnh viễn theo khóa chỉ số (TheLuc.PILL_STATS, mỗi khóa tối đa PILL_CAP), điểm
        /// tiềm năng từ Ngộ Đạo Đan đã cộng, ngày thật (Economy.DayOf) của lần dùng Tu Vi Đan gần nhất và số viên đã dùng hôm đó
        /// </summary>
        public JsMap<double> Pill;
        public double Ngo, TuViDay, TuViN;
        /// <summary>
        /// Số viên Tiểu, Đại, Thiên Ngộ Đạo Đan đã dùng (29/12/2026, TheLuc.NgoCap): trường mới, save cũ thiếu thì đọc ra 0 nên không tăng STATE_V;
        /// Ngo vẫn là tổng điểm đã cộng
        /// </summary>
        public double NgoTieu, NgoDai, NgoThien;
        /// <summary>Khí Phường (bản 5): lượt chế đang chạy (null là lò nguội), đồ đã chế xong mà túi đầy chờ lấy</summary>
        public TlForge Forge;
        public List<Item> Made;
        /// <summary>
        /// Khai ngộ (bản 6): cấp và mảnh theo mã thần thông (TheLuc.THAN), các thần thông đang vận (tối đa TheLuc.THAN_SLOTS), lượt Khai ngộ
        /// còn, ngày thật (Economy.DayOf) và số lượt đã mua bằng bản nguyên hôm đó; đã xem màn mở đầu chưa
        /// </summary>
        public JsMap<double> Than, Manh;
        public List<string> Slots;
        public double Rolls, RollDay, RollBuy;
        public bool Seen;
        /// <summary>
        /// Cấp từng tòa (bản 9, tieu-the-gioi.md mục 11): id tòa (TheLuc.TOA, cũng là id khu) → cấp 1..TheLuc.TOA_MAX; thiếu khóa là cấp 1.
        /// Tòa đang nâng (null là không tòa nào), mỗi lúc một tòa
        /// </summary>
        public JsMap<double> Toa;
        public TlBuild Build;
    }

    /// <summary>Một lượt nâng tòa: id tòa, cấp đích, số ngày còn lại (tới 0 thì tòa lên cấp đích)</summary>
    public class TlBuild
    {
        public string Toa;
        public double To, Days;
    }

    /// <summary>Một lượt chế ở Khí Phường: ô đồ, lò (TheLuc.FORGES), cấp món, phẩm chất, số ngày còn lại, thành hay hỏng (định lúc bắt đầu)</summary>
    public class TlForge
    {
        public string Slot;
        public double Tier, Lvl, Q, Days;
        public bool Ok;
    }

    /// <summary>Thương nhân du phương: ngày rời đi (hết ngày đó), các món đang bày</summary>
    public class TlMerchant
    {
        public double Until;
        public List<TlOffer> Offers;
    }

    /// <summary>
    /// Một món của thương nhân: loại (seed, beast, recipe, buy), mã, bậc tối thiểu khi thu mua, đơn giá (linh thạch), số còn lại (bán ra hay
    /// thu vào)
    /// </summary>
    public class TlOffer
    {
        public string Kind, Item;
        public double Min, Price, N;
    }

    /// <summary>
    /// Một linh thú: loại (TheLuc.BEASTS), số ngày đã ăn no (đủ Grow là trưởng thành), số ngày đói liền, sản vật chưa nhặt, ngày tích tới sản
    /// vật kế, ngày tích tới Linh Phì kế
    /// </summary>
    public class TlBeast
    {
        public double Id;
        public string Kind;
        public double Age, Hungry, Ready, Prog, DungProg;
    }

    /// <summary>Một đơn ủy thác: người đặt, các dòng hàng, thưởng linh thạch, uy vọng, ngày hết hạn (hết ngày đó thì bỏ)</summary>
    public class TlOrder
    {
        public double Id;
        public string From;
        public List<TlOrderLine> Lines;
        public double Lt, Uy, Due;
    }

    /// <summary>Một dòng hàng: loại (herb, pill, sv), mã món, bậc hay phẩm tối thiểu, số lượng</summary>
    public class TlOrderLine
    {
        public string Kind, Item;
        public double Min, N;
    }

    /// <summary>
    /// Một ô đất: trạng thái ("empty" trống, "grow" đang lớn, "sick" sâu bệnh, "ripe" chín), loại cây, tuổi (ngày), số ngày đã bệnh, đã bị trộm
    /// lứa này chưa; lệnh của ô cho đệ tử: loại cây gieo lại (null là không gieo), bậc thu hoạch (0..3)
    /// </summary>
    public class TlPlot
    {
        public double Id;
        public string State, Crop;
        public double Age, Sick;
        public bool Stolen;
        public string OrderCrop;
        public double OrderGrade;
        /// <summary>Số ngày Linh Phì còn tác dụng (cây tăng 2 ngày tuổi mỗi ngày); lệnh cho đệ tử tự bón ô đang lớn</summary>
        public double Fert;
        public bool OrderFert;
    }

    /// <summary>Mẻ đang luyện: đan phương, hỏa hầu, ngày còn lại, kết quả (quyết định lúc khai lò), phẩm, số viên, bậc chủ dược đã dùng</summary>
    public class TlBrew
    {
        /// <summary>Extra là sản vật làm dẫn dược (null là không dùng)</summary>
        public string Recipe, Fire, Extra;
        public double Days;
        public bool Ok;
        public double Qual, Out, Grade;
    }

    /// <summary>
    /// Một đệ tử (hay ứng viên): linh căn, ngộ tính, thể lực, chăm chỉ (trường Loyal, trước là trung thành); việc đang làm và việc mới (đổi có hiệu lực từ ngày sau); số ngày
    /// còn bị thương; ngày đã đi của chuyến hái thuốc; số ngày đủ lương liên tiếp; ngày nhận đan thưởng gần nhất (−1 là chưa nhận)
    /// </summary>
    public class TlDisciple
    {
        public double Id;
        public string Name;
        public bool Female;
        public double Root, Wit, Body, Loyal;
        /// <summary>Cấp (1 tới TheLuc.LV_MAX) và kinh nghiệm đã tích cho cấp kế (bản 7)</summary>
        public double Lvl, LvExp;
        /// <summary>Loài linh thú (TheLuc.KINDS, bản 8); trường Female còn trong save nhưng không đổi hình</summary>
        public string Kind;
        public string Job, NextJob;
        public double Hurt, Trip, Paid, GiftDay;
        /// <summary>Tiềm năng (trần của ba chỉ số), điểm luyện đã tích cho lần lên tay nghề kế của chỉ số theo việc</summary>
        public double Pot, Exp;
        /// <summary>
        /// Tâm nguyện đang có: loại (dan xin đan, tien xin tiền, nghi xin nghỉ phép, viec xin đổi việc; null là không có), món (đan phương, việc),
        /// số (linh thạch), ngày hết hạn; ngày có tâm nguyện gần nhất; số ngày nghỉ phép còn lại
        /// </summary>
        public string Wish, WishItem;
        public double WishN, WishDue, WishLast, Rest;
    }

    /// <summary>Một dòng nhật ký: ngày Thế Lực, loại (dien, dan, detu, kho, the_luc), nội dung</summary>
    public class TlLog
    {
        public double Day;
        public string Kind, Text;
    }
}
