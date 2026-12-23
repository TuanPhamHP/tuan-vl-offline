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
        /// <summary>Cấp Thế Lực, uy vọng, ví linh thạch Thế Lực, công tắc tự mua hạt</summary>
        public double Lvl, Uy, Lt;
        public bool AutoBuy;
        /// <summary>Ngày Thế Lực đã qua và số giây chơi đã tích chưa đủ một ngày</summary>
        public double Day, Secs;
        /// <summary>Trạng thái bộ sinh số riêng của ba hệ thống (mulberry32)</summary>
        public double Rng;
        public List<TlPlot> Plots;
        /// <summary>Cấp nghề luyện đan, kinh nghiệm nghề, cấp lò, đan phương đã học</summary>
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
        /// <summary>Id kế tiếp cho ô đất, đệ tử</summary>
        public double NextId;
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
    }

    /// <summary>Mẻ đang luyện: đan phương, hỏa hầu, ngày còn lại, kết quả (quyết định lúc khai lò), phẩm, số viên, bậc chủ dược đã dùng</summary>
    public class TlBrew
    {
        public string Recipe, Fire;
        public double Days;
        public bool Ok;
        public double Qual, Out, Grade;
    }

    /// <summary>
    /// Một đệ tử (hay ứng viên): linh căn, ngộ tính, thể lực, trung thành; việc đang làm và việc mới (đổi có hiệu lực từ ngày sau); số ngày
    /// còn bị thương; ngày đã đi của chuyến hái thuốc; số ngày đủ lương liên tiếp; ngày nhận đan thưởng gần nhất (−1 là chưa nhận)
    /// </summary>
    public class TlDisciple
    {
        public double Id;
        public string Name;
        public bool Female;
        public double Root, Wit, Body, Loyal;
        public string Job, NextJob;
        public double Hurt, Trip, Paid, GiftDay;
    }

    /// <summary>Một dòng nhật ký: ngày Thế Lực, loại (dien, dan, detu, kho, the_luc), nội dung</summary>
    public class TlLog
    {
        public double Day;
        public string Kind, Text;
    }
}
