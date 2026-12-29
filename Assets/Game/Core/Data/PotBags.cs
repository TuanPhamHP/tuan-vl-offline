// Túi thuốc bán ở Ngự Các theo JX2 (server/settings/item/ib.txt trang 12 Thái Hoa dòng 150, 155–157; món other.txt 2/1/483, 489, 495, 50255):
// mở ra 100 bình thuốc JX2 vào hành trang (chủ dự án chốt 29/12/2026, docs/thiet-ke/kinh-te.md mục 3.1). Giá xu × 2 linh thạch như mọi món
// Ngự Các (Shops.NGU_CAC_XU); dùng túi ở Game.Pots.cs (PbUse).
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class PotBags
    {
        public const string HAC_NGOC = "tui_hac_ngoc_tieu", VAN_VAT = "tui_van_vat_tieu", SINH_SINH = "tui_sinh_sinh_tieu", CUU_CHUYEN = "bao_cuu_chuyen";
        /// <summary>Ô atlas jx2goods đầu tiên của bốn túi (gen_goods.py POT_FIRST_CELL + 16, ngay sau 16 bình)</summary>
        public const int CELL = Economy.POT_CELL + 16;

        /// <summary>Món trong túi: dòng, cấp − 1 của Economy.POTS, số bình; giá xu ở Ngự Các JX2</summary>
        public sealed class Bag { public string K; public int T; public double N, Xu; public string Jx2; }
        public static readonly Dictionary<string, Bag> BAGS = new Dictionary<string, Bag>
        {
            // ib.txt dòng 155–157: Vạn Vật Quy Nguyên Đơn (tiểu) 20 xu, Hắc Ngọc Đoạn Tục Cao (tiểu) 25 xu, Sinh Sinh Hóa Tán (tiểu) 25 xu
            [VAN_VAT] = new Bag { K = "mp", T = 4, N = 100, Xu = 20, Jx2 = "2/1/495" },
            [HAC_NGOC] = new Bag { K = "hp", T = 4, N = 100, Xu = 25, Jx2 = "2/1/489" },
            [SINH_SINH] = new Bag { K = "hm", T = 4, N = 100, Xu = 25, Jx2 = "2/1/483" },
            // ib.txt dòng 150: Bao Cửu Chuyển (100) 360 xu
            [CUU_CHUYEN] = new Bag { K = "cc", T = 0, N = 100, Xu = 360, Jx2 = "2/1/50255" },
        };
        public static bool IsGoods(string id) => id != null && BAGS.ContainsKey(id);

        /// <summary>Tên, lời dẫn theo cột "Thuyết minh" của other.txt; icon gốc client</summary>
        public static readonly Dictionary<string, GoodsLook> LOOKS = new Dictionary<string, GoodsLook>
        {
            [HAC_NGOC] = new GoodsLook { Name = "Hắc Ngọc Đoạn Tục Cao (tiểu)", Kind = "Dược phẩm", Desc = "Hắc Ngọc Đoạn Tục Cao túi nhỏ, chứa 100 bình Hắc Ngọc Đoạn Tục Cao.", Art = "jx2goods:" + (CELL + 0), Quality = 3 },
            [VAN_VAT] = new GoodsLook { Name = "Vạn Vật Quy Nguyên Đơn (tiểu)", Kind = "Dược phẩm", Desc = "Vạn Vật Quy Nguyên Đơn túi nhỏ, chứa 100 bình Vạn Vật Quy Nguyên Đơn.", Art = "jx2goods:" + (CELL + 1), Quality = 3 },
            [SINH_SINH] = new GoodsLook { Name = "Sinh Sinh Hóa Tán (tiểu)", Kind = "Dược phẩm", Desc = "Sinh Sinh Hóa Tán túi nhỏ, chứa 100 bình Sinh Sinh Hóa Tán.", Art = "jx2goods:" + (CELL + 2), Quality = 3 },
            [CUU_CHUYEN] = new GoodsLook { Name = "Bao Cửu Chuyển (100)", Kind = "Thần bí", Desc = "Một bao chứa đầy Cửu Chuyển Hoàn Hồn Đan. Mở bao nhận được 100 viên.", Art = "jx2goods:" + (CELL + 3), Quality = 4 },
        };

        /// <summary>Dòng công dụng trên thẻ món (Shops.UseLine)</summary>
        public static string UseLine(string id)
        {
            if (!BAGS.TryGetValue(id ?? "", out var b)) return null;
            var d = Economy.Pot(b.K, b.T);
            return $"Dùng: mở ra {Js.Grp(b.N)} bình {d?.Name} vào hành trang.";
        }
    }
}
