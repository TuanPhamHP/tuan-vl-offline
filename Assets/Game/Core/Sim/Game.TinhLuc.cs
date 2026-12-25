// Tinh lực (Data/TinhLuc.cs): tính hồi lười theo c.Epoch như engine bù theo mốc giờ lúc vào game, nên đang chơi, rời game, chạy bù đều đúng
// và sim vẫn tất định. Lần đầu có trần (tới cấp LVL_MIN, trùng sinh) thì nạp đầy trần ngay (chủ dự án chốt không chép lỗi server phải vào lại
// game mới có). Phó bản trừ của người chơi, đồng đội bot không tốn (chủ dự án chốt).
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Trần tinh lực hiện tại theo cấp, trùng sinh</summary>
        public double TinhLucMax => TinhLuc.Cap(C.Lvl, C.Rebirth);
        /// <summary>Tinh lực đang có (đã cộng phần hồi tới c.Epoch)</summary>
        public double TinhLucNow { get { TlSync(); return Math.Max(0, C.Mats[TinhLuc.K_POINTS]); } }
        /// <summary>Giây tới lần hồi kế (0 khi đầy hay chưa có trần)</summary>
        public double TinhLucNext
        {
            get
            {
                TlSync(); var m = C.Mats; if (TinhLucMax <= 0 || m[TinhLuc.K_POINTS] >= TinhLucMax) return 0;
                return Math.Max(0, (m[TinhLuc.K_AT] + TinhLuc.REGEN_MS - C.Epoch) / 1000);
            }
        }

        /// <summary>
        /// Cộng phần hồi tới c.Epoch: mỗi REGEN_MS một điểm, kẹp trần, giữ phần lẻ của mốc; lần đầu có trần thì nạp đầy. Đầy thì mốc đi theo giờ
        /// (như engine: đầy không tích thêm). Gọi mỗi nhịp, rẻ khi chưa tới mốc
        /// </summary>
        void TlSync()
        {
            var c = C; var m = c.Mats; double cap = TinhLuc.Cap(c.Lvl, c.Rebirth);
            if (cap <= 0) return;
            if (!(m[TinhLuc.K_AT] > 0)) { m[TinhLuc.K_POINTS] = cap; m[TinhLuc.K_AT] = c.Epoch; return; }
            double pts = m[TinhLuc.K_POINTS];
            if (pts >= cap) { if (pts > cap) m[TinhLuc.K_POINTS] = cap; m[TinhLuc.K_AT] = c.Epoch; return; }
            double n = Math.Floor((c.Epoch - m[TinhLuc.K_AT]) / TinhLuc.REGEN_MS);
            if (n < 1) return;
            double add = Math.Min(n, cap - pts);
            m[TinhLuc.K_POINTS] = pts + add;
            m[TinhLuc.K_AT] = m[TinhLuc.K_POINTS] >= cap ? c.Epoch : m[TinhLuc.K_AT] + n * TinhLuc.REGEN_MS;
        }

        /// <summary>Vì sao chưa trừ được n tinh lực của người chơi; null là được</summary>
        public string TinhLucWhy(double n)
        {
            if (TinhLucMax <= 0) return "Cấp " + Js.Num(TinhLuc.LVL_MIN) + " trở lên mới có Tinh Lực.";
            if (TinhLucNow < n) return "Cần " + Js.Num(n) + " điểm Tinh Lực (đang có " + Js.Num(TinhLucNow) + "). Mỗi 10 phút hồi phục 1 điểm Tinh Lực.";
            return null;
        }
        /// <summary>Trừ n tinh lực của người chơi (vé phó bản); trả false khi không đủ</summary>
        public bool TinhLucUse(double n)
        {
            if (TinhLucWhy(n) != null) return false;
            var m = C.Mats; bool full = m[TinhLuc.K_POINTS] >= TinhLucMax;
            m[TinhLuc.K_POINTS] -= n;
            // Đang đầy thì đồng hồ hồi bắt đầu từ lúc tiêu
            if (full) m[TinhLuc.K_AT] = C.Epoch;
            Log("Đã tiêu hao " + Js.Num(n) + " điểm Tinh Lực.", "info"); Rev++; return true;
        }
        /// <summary>Cộng n tinh lực (kẹp trần, phần vượt mất); trả số thật cộng</summary>
        public double TinhLucAdd(double n)
        {
            double cap = TinhLucMax, cur = TinhLucNow; if (cap <= 0 || n <= 0) return 0;
            double add = Math.Min(n, cap - cur); C.Mats[TinhLuc.K_POINTS] = cur + add;
            if (add > 0) Log("Ngươi nhận được " + Js.Num(add) + " điểm Tinh Lực.", "good");
            Rev++; return add;
        }

        /// <summary>Vì sao chưa dùng thuốc tinh lực id được (UseGoods); null là được: phải có trần và chưa đầy (vfs_item_drug.lua)</summary>
        string TinhLucPillWhy(string id)
        {
            if (TinhLucMax <= 0) return "Cấp " + Js.Num(TinhLuc.LVL_MIN) + " trở lên mới có Tinh Lực, chưa dùng được " + ItemLooks.Goods(id).Name + ".";
            if (TinhLucNow >= TinhLucMax) return "Tinh Lực đang đầy, sử dụng " + ItemLooks.Goods(id).Name + " thất bại.";
            return null;
        }
    }
}
