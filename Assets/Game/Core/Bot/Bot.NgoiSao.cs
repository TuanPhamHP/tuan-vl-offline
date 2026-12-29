// Auto với Ngôi Sao May Mắn, Nữ Oa Bảo Hạp (docs/thiet-ke/ngoi-sao-bao-hap.md mục 5): như vật phẩm danh vọng ba phe, auto dùng khi lệnh công khai
// cho phép (UseGoodsWhy). Nữ Oa dùng hết lượt ngày mỗi khi g.Rev đổi. Sao chỉ dùng ở bảy đại thành; sao đang chạy thì auto đứng yên trong thành
// tới khi cháy hết (60 giây mỗi sao, tối đa 16 sao mỗi ngày), vì rời thành là mất các lần kinh nghiệm còn lại. Boss thế giới, Lan Hoa xét trước
// (đứng trước trong Bot.Think). Võ Lâm Bảo Hạp tốn vàng hay xu khi đổi nên auto không đổi, không mở chìa [Đ]. Sim không có sao, Nữ Oa.
using LacKiem.Data;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        double nsRev = -1;
        /// <summary>Có món id trong hành trang (cả khóa lẫn không khóa); xét nhanh trước UseGoodsWhy</summary>
        bool Has(string id) => G.GoodsHave(id, false) + G.GoodsHave(id, true) >= 1;

        /// <summary>Mỗi lần nghĩ: dùng Nữ Oa còn lượt; ở bảy đại thành thì dùng sao hay đứng chờ sao đang chạy. true là nhịp này chỉ đứng hưởng sao</summary>
        bool NsHold()
        {
            var g = G;
            if (g.Rev != nsRev)
            {
                nsRev = g.Rev;
                // Thương Hội không thu Nữ Oa Bảo Hạp nữa (chủ dự án chốt 29/12/2026), nên không chừa hộp nào
                double nuOa = System.Math.Min(NgoiSao.NU_OA_MAX, G.GoodsHave(NgoiSao.NU_OA, false) + G.GoodsHave(NgoiSao.NU_OA, true));
                if (nuOa >= 1 && g.UseGoodsWhy(NgoiSao.NU_OA) == null) g.UseGoodsN(NgoiSao.NU_OA, nuOa);
            }
            if (!g.NsCityOk) return false;
            if (!g.NsSaoRunning && Has(NgoiSao.SAO) && g.UseGoodsWhy(NgoiSao.SAO) == null) g.UseGoods(NgoiSao.SAO);
            if (!g.NsSaoRunning) return false;
            if (g.Player.Path.Count > 0) g.Stop();
            Set("Hưởng Ngôi Sao May Mắn (còn " + ((int)System.Math.Ceiling(g.NsSaoLeft)).ToString() + " giây)");
            return true;
        }
    }
}
