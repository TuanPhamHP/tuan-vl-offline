// Thần Tài Bảo Rương (Data/HoangKim.cs, docs/thiet-ke/boss-hoang-kim.md mục Thần Tài; server online_activites/treasure_box/): Mộc Rương nhận theo giờ
// online trong ngày (trigger.lua, Runtime gọi AddOnline; sim không gọi) và khi trả việc ngày Lương Sơn (award.lua vaf_liangshan_daily_task); 25 Mộc
// Rương cộng 20 Xu vật phẩm ghép Tàng Rương (wooden_box.lua); Tàng Rương, Kim Rương, Bạch Kim Rương, Thần Tài Bảo Rương mở ra một dòng bảng
// (treasure_box.lua, gold_box.lua, platina_box.lua, mammon_box.lua). Người chơi tự mở ở Túi đồ như server, auto không mở. Cũng là chỗ nối nút
// Dùng của Lương Sơn Mật Bảo Rương (Game.HoangKim.cs) vào UseGoods. Mọi số ở c.Mats, không đổi cấu trúc save; gieo bằng HkRng.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Số Mộc Rương online đã nhận hôm nay (VET_TREASURE_BOX_PNUM)</summary>
        public double TtbOnlineToday() => C.Mats != null && C.Mats[HoangKim.K_MOC_NGAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, C.Mats[HoangKim.K_MOC_N]) : 0;

        /// <summary>AddOnline gọi: cứ đủ 3600 giây online trong ngày thì nhận một Mộc Rương (trigger.lua OnTimer), số đã nhận xóa khi sang ngày</summary>
        void TtbOnline()
        {
            double due = Math.Floor(OnlineToday() / HoangKim.MOC_ONLINE_S), got = TtbOnlineToday();
            if (due <= got || Testing != null) return;
            C.Mats[HoangKim.K_MOC_NGAY] = Economy.DayOf(C.Epoch); C.Mats[HoangKim.K_MOC_N] = due;
            TtbGive(due - got, "Online " + Js.Grp(due) + " giờ hôm nay");
        }

        /// <summary>Nhận n Mộc Rương (get_award_woodenbox; món giao dịch loại 2 của other.txt nên không khóa)</summary>
        void TtbGive(double n, string from)
        {
            if (!(n > 0)) return;
            HkGoods(HoangKim.MOC, n, false);
            Log($"{from}: nhận {Js.Grp(n)} {HoangKim.LOOKS[HoangKim.MOC].Name}.", "good");
        }

        /// <summary>Vì sao chưa dùng được món Hoàng Kim, Thần Tài id (Túi đồ); null là dùng được</summary>
        string HkUseWhy(string id)
        {
            if (id == HoangKim.MBR) return HkMbrWhy();
            if (id == HoangKim.MOC)
            {
                if (GoodsAll(HoangKim.MOC) < HoangKim.MOC_GHEP) return $"Số lượng Mộc Rương trong hành trang thiếu hiệp không đủ {Js.Grp(HoangKim.MOC_GHEP)}.";
                if (GoodsAll(TrangBiBoCt.XU) < HoangKim.MOC_XU) return $"Số lượng Xu vật phẩm trong hành trang thiếu hiệp không đủ {Js.Grp(HoangKim.MOC_XU)}.";
                return null;
            }
            if (HoangKim.ChestTable(id) == null) return "Không có món này.";
            if (GoodsAll(id) < 1) return "Không có " + HoangKim.LOOKS[id].Name + " trong hành trang.";
            if (Chars.BagFull(C)) return "Không gian hành trang không đủ.";
            return null;
        }

        /// <summary>Dùng một món: mở Mật Bảo Rương, ghép Tàng Rương (25 Mộc Rương, 20 Xu vật phẩm), hay mở một rương Thần Tài</summary>
        bool HkUse(string id)
        {
            if (HkUseWhy(id) != null) return false;
            if (id == HoangKim.MBR) return HkMbrOpen();
            if (id == HoangKim.MOC)
            {
                TakeGoods(HoangKim.MOC, HoangKim.MOC_GHEP); TakeGoods(TrangBiBoCt.XU, HoangKim.MOC_XU); HkGoods(HoangKim.TANG, 1, true);
                Log($"Ghép {Js.Grp(HoangKim.MOC_GHEP)} Mộc Rương và {Js.Grp(HoangKim.MOC_XU)} Xu vật phẩm: được 1 Tàng Rương.", "good");
                return true;
            }
            TakeGoods(id, 1);
            var t = HoangKim.ChestTable(id); string from = "Mở " + HoangKim.LOOKS[id].Name;
            HkGive(HoangKim.Roll(t, HkRng.Next(), HoangKim.CHEST_RAND), from, HkRng, null);
            Rev++; return true;
        }
    }
}
