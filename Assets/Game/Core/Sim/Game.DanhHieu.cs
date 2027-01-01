// Danh hiệu (Data/DanhHieu.cs; docs/thiet-ke/giao-dien/prompt-danh-hieu.md, danh-hieu.md): xét lên cấp theo bộ đếm mỗi nhịp, lệnh đeo, tháo của
// người chơi, đếm lần cường hóa thất bại, dùng Thẻ Tiền Đồ. Chỉ số cộng ở Chars.CalcStats; người chơi ảo nhận danh hiệu ở Chars.BuildFighter.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// Xét lên cấp mọi danh hiệu theo bộ đếm (mỗi nhịp, và ngay sau khi dùng thẻ): cấp mới cao hơn cấp đã lưu thì lưu, báo DanhHieuEvent, ghi
        /// nhật ký. Nhận danh hiệu mới khi đang không đeo gì thì tự đeo (danh-hieu.md mục 5). Bộ đếm chỉ tăng nên không có chuyện tụt cấp
        /// </summary>
        void DhTick()
        {
            var c = C; if (c.Mats == null || Testing != null) return;
            bool changed = false;
            foreach (var d in DanhHieu.ALL)
            {
                int had = DanhHieu.Lv(c, d); if (had >= DanhHieu.MAX_LV || DanhHieu.Progress(c, d) < d.Need[had]) continue;
                int lv = DanhHieu.LevelAt(d, DanhHieu.Progress(c, d)); c.Mats[d.Key] = lv; changed = true;
                bool worn = had == 0 && DanhHieu.Worn(c) == null;
                if (worn) c.Mats[DanhHieu.K_DEO] = d.Id;
                Emit(new DanhHieuEvent { Id = d.Id, Lv = lv, From = had, New = had == 0, Worn = worn });
                Log(had == 0 ? "Nhận danh hiệu " + d.Name + (worn ? ", đã đeo." : ".") : "Danh hiệu " + d.Name + " lên cấp " + lv + "/" + DanhHieu.MAX_LV + ".", "good");
            }
            if (changed) { Refresh(); Rev++; }
        }

        /// <summary>
        /// Danh hiệu đang đeo của a để thẻ tên trên đầu vẽ: người chơi, và đồng đội, người chơi ảo (giang hồ, Quần Hùng, chiến trường), đấu thủ
        /// lôi đài mang tên một bot trong DanhHieu.SHOW_TOP người đầu bảng lực chiến (DhTop); false khi không đeo, không hiện hay a không có nhân vật
        /// </summary>
        public bool TitleOf(Actor a, out int id, out int lv)
        {
            id = 0; lv = 0; if (a == null) return false;
            var c = a == Player ? C : IsDuelFoe(a) ? Duel.Char : a.Kind == "pc" || a.Kind == "ally" || a.Kind == "bf" ? AllyChar(a) : null;
            if (c == null || a != Player && !DhTop().Contains(c.Name)) return false;
            var d = DanhHieu.Worn(c); if (d == null) return false;
            id = d.Id; lv = DanhHieu.Lv(c, d); return true;
        }

        readonly HashSet<string> dhTop = new HashSet<string>(); double dhTopAt = double.NegativeInfinity;
        /// <summary>
        /// Tên DanhHieu.SHOW_TOP bot giang hồ đầu bảng xếp hạng lực chiến (GhRank "power", bỏ hàng của người chơi), làm mới mỗi
        /// DanhHieu.SHOW_REFRESH giây theo đồng hồ game; giang hồ tắt thì rỗng
        /// </summary>
        HashSet<string> DhTop()
        {
            if (C.Clock >= dhTopAt && C.Clock - dhTopAt < DanhHieu.SHOW_REFRESH) return dhTop;
            dhTopAt = C.Clock; dhTop.Clear();
            if (GhOn && Gh.Count > 0)
                foreach (var r in GhRank("power", out _)) { if (r.Me) continue; dhTop.Add(r.Name); if (dhTop.Count >= DanhHieu.SHOW_TOP) break; }
            return dhTop;
        }

        /// <summary>Vì sao chưa đeo được danh hiệu id; null là đeo được</summary>
        public string DhWearWhy(int id)
        {
            var d = DanhHieu.Of(id); if (d == null) return "Không có danh hiệu này.";
            if (!DanhHieu.Has(C, d)) return "Chưa có danh hiệu " + d.Name + ".";
            if (DanhHieu.Worn(C) == d) return "Đang đeo " + d.Name + " rồi.";
            return null;
        }
        /// <summary>Đeo danh hiệu id; danh hiệu đang đeo (nếu có) về dòng khi không đeo</summary>
        public bool DhWear(int id)
        {
            if (DhWearWhy(id) != null) return false;
            C.Mats[DanhHieu.K_DEO] = id; Refresh(); Rev++; return true;
        }
        /// <summary>Tháo danh hiệu đang đeo; dòng khi không đeo của nó có tác dụng lại</summary>
        public bool DhOff()
        {
            if (DanhHieu.Worn(C) == null) return false;
            C.Mats[DanhHieu.K_DEO] = 0; Refresh(); Rev++; return true;
        }

        /// <summary>Một lần cường hóa thất bại (thợ rèn, Kim Xà, Văn Sức), kể cả an toàn giữ cấp: cộng bộ đếm của Thất Bại Là Mẹ</summary>
        void DhEnhFail() { if (Testing == null) C.Mats[DanhHieu.K_FAIL] = Math.Max(0, C.Mats[DanhHieu.K_FAIL]) + 1; }

        /// <summary>Thẻ Tiền Đồ: đủ mốc cấp cuối của Phá Gia Chi Bảo thì thôi dùng</summary>
        string DhCardWhy()
        {
            var d = DanhHieu.Of(DanhHieu.PHA_GIA);
            return DanhHieu.Progress(C, d) >= d.Need[DanhHieu.MAX_LV - 1] ? d.Name + " đã tối đa cấp, không cần thêm thẻ." : null;
        }
        /// <summary>Dùng một Thẻ Tiền Đồ: cộng bộ đếm rồi xét lên cấp ngay</summary>
        void DhCardUse()
        {
            C.Mats[DanhHieu.K_THE] = Math.Max(0, C.Mats[DanhHieu.K_THE]) + 1;
            var d = DanhHieu.Of(DanhHieu.PHA_GIA); int had = DanhHieu.Lv(C, d);
            DhTick();
            if (DanhHieu.Lv(C, d) == had && had < DanhHieu.MAX_LV)
                Log("Dùng " + ItemLooks.Goods(DanhHieu.THE).Name + ": " + Js.Grp(DanhHieu.Progress(C, d)) + "/" + Js.Grp(d.Need[had]) + " thẻ tới cấp " + (had + 1) + " của " + d.Name + ".", "good");
        }
    }
}
