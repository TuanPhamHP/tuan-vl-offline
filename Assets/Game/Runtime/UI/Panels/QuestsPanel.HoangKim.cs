using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Boss Hoàng Kim ở tab Hoạt động của bảng Thế Giới (tab con H_HK; docs/thiet-ke/boss-hoang-kim.md mục Thẻ): theo khuôn Lan Hoa, Anh Tử.
    /// Nhãn trên tranh "Đang ra · còn mm:ss" hay "Đợt sau h:mm", câu tình trạng có đồng hồ đếm ngược, dòng Hôm nay đọc HoangKim.Today, dòng chỉ
    /// số của hào kiệt đang ra (hay sáu hào kiệt), quà đọc từ HoangKimGen (thưởng C, Bảo rương, Đại Bảo Rương, Mật Bảo Rương). Nút Tới nơi gọi
    /// App.GoHoangKim. Tranh đầu, lời dẫn là bản tạm, chờ agent thiết kế (giao-dien/the-gioi.md mục Chưa chốt).
    /// </summary>
    public sealed partial class QuestsPanel
    {
        const string HK_ART = "boss";
        const string HK_INTRO = "Phiên bản mới mở, Tây Bắc liền dậy sóng: mỗi ngày bốn bận một vị hào kiệt Lương Sơn mang bảo vật xuống núi dạo quanh Phượng Tường, gặp ai cũng muốn thử tay. Đánh hắn tụt máu thì rương rơi lả tả quanh chỗ hắn đứng, hạ được thì cả một trận Đại Bảo Rương. Rương ai nhặt cũng được, miễn đủ cấp tám mươi và đã vào phái; trong rương có Lương Sơn Mật Bảo Rương, phải có chìa khóa vàng mới mở ra Mảnh Thiên Cang.";

        /// <summary>Boss Hoàng Kim có chấm: boss đang ra hay còn rương mở được mà người chơi đủ điều kiện auto đi (Game.HkAutoWhy)</summary>
        const int HK_SUB_SHOW = 2;
        static bool HkDot(Game g) => g.Hk != null && g.HkAutoWhy() == null && (g.Hk.Live || g.HkBoxesLeft(true) + g.HkBoxesLeft(false) > 0);
        static string HkHm(int min) => $"{min / 60}:{min % 60:00}";
        static double NextHk(double now)
        {
            double nx = HoangKim.NextStart(now);
            return nx <= now ? HoangKim.NextStart(nx + HoangKim.LIFE * 1000 + 1) : nx;
        }

        HdSt HkSt(Game g)
        {
            var c = g.C; var w = g.Hk; bool live = w != null && w.Live; var s = new HdSt(); double now = c.Epoch, nx = NextHk(now);
            string why = g.HkAutoWhy(); int boxes = g.HkBoxesLeft(true) + g.HkBoxesLeft(false);
            s.Tag = live ? "Đang ra · còn " + Clock(g.HkLeft) : boxes > 0 ? $"Còn {Fmt.Num(boxes)} rương" : "Đợt sau " + HourMin(nx);
            s.TagOn = (live || boxes > 0) && why == null;
            if (live)
            {
                s.CanGo = !g.Dead; s.Tone = why == null ? 1 : 2;
                s.Status = $"{w.Boss.Name} đang ở {HoangKim.MapName(w.Spot)}, còn {Clock(g.HkLeft)}."
                    + (c.Lvl < HoangKim.MIN_LVL || c.Sect == "tanthu" ? $" Cấp {Fmt.Num(HoangKim.MIN_LVL)} đã vào phái mới nhặt được rương." : "");
            }
            else if (w != null && boxes > 0)
            {
                s.CanGo = !g.Dead; s.Tone = why == null ? 1 : 2;
                s.Status = (w.Status == "dead" ? $"{w.Boss.Name} bị {w.Killer} hạ" : $"{w.Boss.Name} đã bỏ đi") + $", quanh {HoangKim.MapName(w.Spot)} còn {Fmt.Num(boxes)} rương.";
            }
            else if (w != null && w.Status == "dead") { s.Status = $"{w.Boss.Name} bị {w.Killer} hạ. Còn {Clock((nx - now) / 1000)} tới đợt sau."; s.Tone = 3; }
            else { s.Status = $"Còn {Clock((nx - now) / 1000)} nữa {HoangKim.TITLE} mới ra."; s.Tone = 3; }
            if (s.CanGo) s.Go = () => App.GoHoangKim();
            string today = ""; foreach (var t in HoangKim.Today(now, c.Mats)) today += t.State[0];
            s.Key = $"h{(live ? 1 : 0)}{(boxes > 0 ? 1 : 0)}{s.Tone}{(s.CanGo ? 1 : 0)}{(s.TagOn ? 1 : 0)}{today}{w?.Status}{c.Lvl}{c.Sect}";
            return s;
        }

        static List<InfoRow> HkRows(Game g)
        {
            var r = new List<InfoRow>(); double now = g.C.Epoch; var w = g.Hk;
            var parts = new List<string>(); var t = HoangKim.Today(now, g.C.Mats);
            for (int i = 0; i < t.Length; i++) parts.Add($"{HkHm(HoangKim.SLOT_MIN[i])} {(t[i].State == "on" ? "đang có" : t[i].State == "done" ? "đã qua" : "chưa tới")}");
            r.Add(new InfoRow { Label = "Hôm nay", Value = string.Join(" · ", parts), Small = $"Mỗi đợt một vị đứng {Fmt.Num(HoangKim.LIFE / 60)} phút, hết giờ là bỏ đi." });
            var names = new List<string>(); for (int i = 0; i < HoangKimGen.MAP.Length; i++) names.Add(HoangKim.MapName(i));
            r.Add(new InfoRow { Label = "Đường đi", Value = w != null ? $"Thần hành tới {HoangKim.MapName(w.Spot)}, chạy tới chỗ hào kiệt đứng" : "Một trong ba nơi: " + string.Join(", ", names),
                Small = "Mỗi đợt chọn một trong ba chỗ quen của Phượng Tường. Nút Tới nơi đưa thẳng tới chỗ đó." });
            if (w != null)
                r.Add(new InfoRow { Label = w.Boss.Name, Value = $"Cấp {Fmt.Num(HoangKim.LVL)} · {Fmt.Num(HoangKim.HP)} sinh lực · {w.Boss.Fight}",
                    Small = "Tụt mỗi 20% sinh lực rơi 40 Bảo rương quanh chỗ ra, gục thì rơi 40 Đại Bảo Rương; rương nằm 3 phút." });
            else
            {
                var bn = new List<string>(); foreach (var b in HoangKim.BOSSES) bn.Add(b.Name);
                r.Add(new InfoRow { Label = "Hào kiệt", Value = string.Join(", ", bn), Small = $"Cùng cấp {Fmt.Num(HoangKim.LVL)}, {Fmt.Num(HoangKim.HP)} sinh lực, mỗi người một lối đánh." });
            }
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Cấp {Fmt.Num(HoangKim.MIN_LVL)} đã vào phái mới nhặt rương, nhận thưởng",
                Small = $"Mỗi loại rương cách {Fmt.Num(HoangKim.CLICK_CD)} giây mới mở tiếp được. Auto tự đi đánh và nhặt rương." });
            // Gọi hào kiệt bằng Lương Sơn tín vật, Xuyên Vân Tiễn (Game.HoangKimGoi.cs)
            r.Add(new InfoRow { Label = "Gọi hào kiệt", Value = $"{Fmt.Num(HoangKimGoi.TIN_NEED)} Lương Sơn tín vật hay 1 Xuyên Vân Tiễn · tín vật hôm nay {Fmt.Num(g.HgTinUsed)}/{Fmt.Num(HoangKimGoi.TIN_MAX)} lần",
                Small = "Quái ba nơi quanh Phượng Tường rơi tín vật; dùng ở đó gọi Tiểu Boss, Boss Trung, hiếm khi cả Boss Đại Hoàng Kim. Xuyên Vân Tiễn, túi chìa khóa vàng bán ở Ngự Các." });
            return r;
        }

        /// <summary>
        /// Ô quà một dòng bảng: món hàng, mẫu đồ (bỏ đồ khác giới); dòng chưa có trong game thì bỏ. Nhóm con (Tinh Khắc, Thiên Nghĩa, Hiên Viên có
        /// tới 43 món) chỉ hiện HK_SUB_SHOW món đầu để khung quà không dài quá
        /// </summary>
        static void HkAdd(Game g, GiftGroup gr, HkRow d, HashSet<string> seen, string head)
        {
            if (d.Sub != null)
            {
                var sub = HoangKimGen.Sub(d.Sub); if (sub == null) return; int n0 = gr.Gifts.Count;
                foreach (var x in sub) { if (gr.Gifts.Count - n0 >= HK_SUB_SHOW) break; HkAdd(g, gr, x, seen, head); }
                return;
            }
            var it = d.Item; if (it == null) return;
            if (it.Id != null) { if (seen.Add(it.Id) && ItemLooks.Goods(it.Id) != null) gr.Gifts.Add(GoodsGift(it.Id, it.N)); return; }
            if (it.Tpl != null && seen.Add(it.Tpl))
            {
                var t = Jx2Items.Get(it.Tpl); int sex = g.C.Gender == "nu" ? 2 : 1; if (t == null || (t.Sex != 0 && t.Sex != sex)) return;
                gr.Gifts.Add(GearGift(g, t, TplQ(g, t), head));
            }
        }

        static List<GiftGroup> HkGifts(Game g)
        {
            var r = new List<GiftGroup>();
            var kill = new GiftGroup { Title = "Đội ra đòn cuối", Note = $"{Fmt.Num(HoangKim.C_ROLLS)} lượt" };
            kill.Gifts.Add(XpGift(0)); kill.Gifts.Add(GoodsGift(HoangKim.MBR, HoangKim.MBR_C));
            var seen = new HashSet<string>();
            foreach (var d in HoangKimGen.C) HkAdd(g, kill, d, seen, "Hạ Boss Đại Hoàng Kim");
            r.Add(kill);
            var box = new GiftGroup { Title = "Bảo rương", Note = "trúng một món" };
            box.Gifts.Add(GoodsGift(HoangKim.MBR, HoangKim.MBR_A));
            foreach (var d in HoangKimGen.A) HkAdd(g, box, d, seen, "Bảo rương");
            r.Add(box);
            var big = new GiftGroup { Title = "Đại Bảo Rương", Note = "trúng một món" };
            big.Gifts.Add(GoodsGift(HoangKim.MBR, HoangKim.MBR_B));
            foreach (var d in HoangKimGen.B) if (d.Sub == null) HkAdd(g, big, d, seen, "Đại Bảo Rương");
            r.Add(big);
            var mbr = new GiftGroup { Title = "Mật Bảo Rương", Note = "cần chìa khóa vàng" };
            mbr.Gifts.Add(GoodsGift(HoangKim.KEY, 1)); mbr.Gifts.Add(GoodsGift(MonPhoBan.MANH_THIEN_CANG, 1));
            foreach (var d in HoangKimGen.MBR) HkAdd(g, mbr, d, seen, "Lương Sơn Mật Bảo Rương");
            r.Add(mbr);
            return r;
        }
    }
}
