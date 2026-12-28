// Hoạt động cuối tuần An Bang Định Quốc (Data/CuoiTuan.cs; docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần B): quái rơi nguyên liệu quân dụng tối
// thứ 6, thứ 7 (Kill_All), nộp ở Đại sứ hoạt động cuối tuần lấy điểm công lao (supply_material_all), đổi thưởng ở Lễ quan (award_240,
// get_cheap_exp) mỗi ngày ba lần trong khung thứ 6 tới Chủ nhật. Mọi số ở c.Mats, không đổi hình dạng save; giờ theo đồng hồ game c.Epoch,
// ngày GMT+7; rơi và danh vọng gieo bằng RNG riêng nên không lệch chuỗi ngẫu nhiên của chiến đấu. Auto không làm [Đ].
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng ctRng;
        /// <summary>RNG riêng của hoạt động cuối tuần (rơi nguyên liệu, danh vọng mỗi lần đổi)</summary>
        Rng CtRng => ctRng ?? (ctRng = new Rng(0x4354 + nid));
        /// <summary>Câu kết quả của lệnh vừa làm (giao diện hiện ở dòng đầu hội thoại)</summary>
        public string CtLastText;

        /// <summary>Đang trong khung hoạt động (thứ 6, thứ 7 từ 19 giờ tới 24 giờ, Chủ nhật 14 giờ tới 22 giờ)</summary>
        public bool CtOpen => CuoiTuan.Open(C.Epoch);
        /// <summary>Quái đang rơi nguyên liệu quân dụng (tối thứ 6, thứ 7)</summary>
        public bool CtDropOn => CuoiTuan.DropOn(C.Epoch);
        /// <summary>Điểm công lao còn hiệu lực: quá 2 ngày không có điểm mới thì về 0 (AddPlayerPoint của server)</summary>
        public double CtPoints
        {
            get
            {
                var m = C.Mats; if (m == null) return 0; double v = m[CuoiTuan.K_PT], d = m[CuoiTuan.K_PT_DAY];
                if (double.IsNaN(v) || v <= 0 || Economy.DayOf(C.Epoch) - d > CuoiTuan.PT_KEEP_DAYS) return 0;
                return v;
            }
        }
        /// <summary>Số lần đã đổi thưởng hôm nay (Add240Times)</summary>
        public double CtExToday => C.Mats != null && C.Mats[CuoiTuan.K_EX_DAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, C.Mats[CuoiTuan.K_EX_N]) : 0;
        /// <summary>Tổng nguyên liệu quân dụng đang mang (bản khóa và bản thường)</summary>
        public double CtMats() { double n = 0; foreach (var id in CuoiTuan.QD) n += GoodsAll(id); return n; }

        /// <summary>Cộng (hay trừ) điểm công lao: điểm cũ quá hạn thì xóa trước, rồi ghi ngày có điểm (AddPlayerPoint)</summary>
        void CtAddPoints(double n)
        {
            var m = C.Mats; double v = CtPoints + n;
            m[CuoiTuan.K_PT] = Math.Max(0, v); m[CuoiTuan.K_PT_DAY] = Economy.DayOf(C.Epoch); Rev++;
        }

        /// <summary>Quái gục trong tối thứ 6, thứ 7: 20% rơi một nguyên liệu quân dụng ngẫu nhiên vào hành trang (10% ở map tân thủ)</summary>
        void CtKill(Actor m)
        {
            if (m?.Def == null || C.Lvl < CuoiTuan.LVL || !CtDropOn) return;
            double p = CuoiTuan.NEWBIE_MAPS.Contains(Map?.Def?.Id ?? "") ? CuoiTuan.DROP_NEWBIE : CuoiTuan.DROP;
            var r = CtRng; int i = (int)r.Int(0, CuoiTuan.QD.Length - 1); if (!r.Chance(p)) return;
            string id = CuoiTuan.QD[i], k = Shops.MatKey(id, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1; Rev++;
            Log($"Nhặt được 1 {ItemLooks.Goods(id)?.Name}.", "good");
        }

        /// <summary>Vì sao chưa nộp được nguyên liệu lúc này; null là nộp được</summary>
        public string CtSupplyWhy()
        {
            if (C.Lvl < CuoiTuan.LVL) return $"Từ cấp {Js.Grp(CuoiTuan.LVL)} mới tham gia được hoạt động cuối tuần.";
            if (!CtOpen) return CuoiTuan.NPC_SAY_OFF;
            if (CtMats() < 1) return "Hình như người không mang vật tư cho Đại Tống.";
            return null;
        }
        /// <summary>Nộp toàn bộ nguyên liệu quân dụng (supply_material_all_confirm): mỗi món 1 điểm công lao; trả số điểm nhận được</summary>
        public double CtSupply()
        {
            if (CtSupplyWhy() != null) return 0;
            double n = 0;
            foreach (var id in CuoiTuan.QD) { double h = GoodsAll(id); if (h <= 0) continue; TakeGoods(id, h); n += h; }
            double pt = n * CuoiTuan.PT_PER_MAT; CtAddPoints(pt);
            CtLastText = $"Bạn nhận được {Js.Grp(pt)} điểm công lao, hiện có {Js.Grp(CtPoints)} điểm.";
            Log(CtLastText, "good");
            return pt;
        }

        /// <summary>Kinh nghiệm lần đổi kế tiếp theo điểm đang có (đủ 240 điểm thì MaxXp + 100.000)</summary>
        public double CtExXp() => CuoiTuan.ExXp(C.Lvl, CtPoints);
        /// <summary>Vì sao chưa đổi thưởng được lúc này; null là đổi được</summary>
        public string CtExWhy()
        {
            if (C.Lvl < CuoiTuan.LVL) return $"Từ cấp {Js.Grp(CuoiTuan.LVL)} mới tham gia được hoạt động cuối tuần.";
            if (!CtOpen) return CuoiTuan.NPC_SAY_OFF;
            if (CtPoints <= 0) return "Rất tiếc điểm An Bang của ngươi chưa đủ. Hãy vì Đại Tống cống hiến thêm.";
            if (CtExToday >= CuoiTuan.EX_DAY) return "Mỗi ngày chỉ đổi phần thưởng được 3 lần.";
            return null;
        }
        /// <summary>
        /// Đổi thưởng ở Lễ quan: đủ 240 điểm thì trừ 240, nhận MaxXp + 100.000 kinh nghiệm và random(7, 15) danh vọng (award_240); chưa đủ thì đổi
        /// hết điểm lấy MaxXp × điểm / 240 kinh nghiệm, không có danh vọng (get_cheap_exp). Cả hai tính vào ba lần mỗi ngày
        /// </summary>
        public bool CtExchange()
        {
            if (CtExWhy() != null) return false;
            var c = C; double day = Economy.DayOf(c.Epoch), pts = CtPoints, xp = CtExXp(), fame = 0;
            c.Mats[CuoiTuan.K_EX_N] = CtExToday + 1; c.Mats[CuoiTuan.K_EX_DAY] = day;
            if (pts >= CuoiTuan.PT_EX) { CtAddPoints(-CuoiTuan.PT_EX); fame = CtRng.Int(CuoiTuan.FAME_MIN, CuoiTuan.FAME_MAX); }
            else CtAddPoints(-pts);
            GainXp(xp); GainFame(fame); Rev++;
            CtLastText = $"Bạn nhận được {Js.Grp(xp)} điểm kinh nghiệm" + (fame > 0 ? $" và {Js.Grp(fame)} danh vọng." : ".");
            Log(CtLastText, "good");
            Emit(new QuestEvent());
            return true;
        }
    }
}
