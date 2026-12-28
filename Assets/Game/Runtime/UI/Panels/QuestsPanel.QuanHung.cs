using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Quần hùng chiến và Đội chiến trong tab Hoạt động của bảng Thế Giới (quy tắc 8 của CLAUDE.md; luật ở Sim/Game.QuanHung.cs, số ở
    /// Data/QuanHung.cs; docs/thiet-ke/nhiem-vu-quan-hung-viec-nho.md mục 1). Cùng khuôn thẻ Thiên Môn Trận: tranh đầu (tạm mượn tranh Chiến
    /// trường), lời dẫn tạm, một trận, giờ mở, đường đi, điều kiện và vé vào, hôm nay, quà đọc từ bảng PayAward (QuanHung.XP_*, FAME, VANG).
    /// Nút Tới nơi đưa tới Chủ lôi đài gần nhất trong hai thành (Thành Đô, Tuyền Châu). Tranh riêng, lời dẫn chờ agent thiết kế (giao-dien/the-gioi.md
    /// mục Chưa chốt)
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Tab con thứ 20, 21, đứng sau Thiên Môn Trận (H_TMT)</summary>
        public const int H_QHC = 19, H_DC = 20;
        const string QHC_ART = "chien_truong";
        const float QHC_ANCHOR = 30;
        /// <summary>Lời dẫn tạm của agent code</summary>
        const string QHC_INTRO = "Đại Chí Cường mở lôi đài trăm người ở Thành Đô và Tuyền Châu, ai lên đài cũng tự mình làm chủ. Không phe, không đồng đội, "
            + "không hậu doanh, gục là xuống đài. Người cuối cùng còn đứng thắng; hết mười lăm phút thì ai hạ nhiều người nhất trong số còn đứng thắng. "
            + "Trận đầu miễn phí, có thưởng mỗi ngày một lần, trận sau nộp phí và chia tiền cho người thắng.";
        const string DC_INTRO = "Lôi đài tổ đội hỗn chiến: các đội cùng lên một sàn, mỗi đội tự mình làm chủ. Đội nào còn người đứng sau cùng thắng; hết "
            + "mười lăm phút thì đội hạ nhiều người nhất thắng. Đội trưởng báo danh, cả đội từ cấp sáu mươi. Cả đội gục trước khi hết giờ thì xuống đài tay trắng.";

        /// <summary>Chủ lôi đài nhận báo danh gần người chơi nhất (đang ở Tuyền Châu thì ở đó, còn lại Thành Đô)</summary>
        static string QhcNpc(Game g) { foreach (var id in QuanHung.SIGNUP) if (World.Npc(id)?.Map == g.Map.Def.Id) return id; return QuanHung.SIGNUP[0]; }

        HdSt QhcSt(Game g, bool team)
        {
            var c = g.C; var s = new HdSt(); string npc = QhcNpc(g); var n = World.Npc(npc);
            int r = g.QhcRound(team); bool paid = g.QhcPaidToday(team); double lv = team ? QuanHung.DC_LVL : QuanHung.LVL_1;
            if (r == 0)
            {
                int m = (int)Math.Ceiling(QuanHung.SecToOpen(c.Epoch, team) / 60);
                s.Tag = "Chưa mở"; s.Status = $"Trận thứ 1 mở lúc {QuanHung.HoursText(team)}, còn {(m >= 60 ? $"{m / 60} giờ {m % 60} phút" : $"{m} phút")}. Có thể tới chỗ Chủ lôi đài chờ trước."; s.Tone = 2; s.CanGo = n != null;
            }
            else
            {
                s.Tag = $"Trận thứ {r}" + (r == 1 && paid ? ", đã nhận thưởng" : "");
                string why = g.QhcWhy(team);
                if (why != null) { s.Status = why; s.Tone = 2; s.CanGo = n != null && g.Bf == null && c.Lvl >= lv; }
                else { s.TagOn = true; s.Status = $"Báo danh ở Chủ lôi đài {MapName(n?.Map)}" + (r == 2 ? $", phí {Fmt.Num(team ? QuanHung.DC_FEE_2 : QuanHung.FEE_2)} vàng." : "."); s.CanGo = n != null; }
            }
            if (s.CanGo) s.Go = () => App.GoNpcAt(npc);
            s.Key = $"qhc{(team ? 1 : 0)}{r}|{c.Lvl}|{c.Sect}|{(paid ? 1 : 0)}|{g.Allies.Count}|{s.Tone}{(s.CanGo ? 1 : 0)}{(g.Bf != null ? 1 : 0)}";
            return s;
        }

        static List<InfoRow> QhcRows(Game g, bool team)
        {
            var r = new List<InfoRow>(); bool paid = g.QhcPaidToday(team);
            r.Add(new InfoRow
            {
                Label = "Một trận", Value = $"{Fmt.Num(QuanHung.READY / 60)} phút chuẩn bị, {Fmt.Num(QuanHung.FIGHT / 60)} phút giao chiến",
                Small = team ? $"Gục thì nằm tới khi cả đội gục hay hết trận. Đội cuối cùng còn người đứng thắng; hết giờ đội hạ nhiều người nhất thắng, không ai gục là hòa. Trên đài có {Fmt.Num(QuanHung.DC_BOT_TEAMS + 1)} đội, mỗi đội bằng số người của đội bạn."
                    : $"Gục là xuống đài. Người cuối cùng còn đứng thắng; hết giờ người hạ nhiều nhất trong số còn đứng thắng, không ai gục là hòa. Trên đài có {Fmt.Num(QuanHung.BOTS + 1)} đấu thủ, đồng đội tạm rời đội tới hết trận.",
            });
            r.Add(new InfoRow { Label = "Giờ mở", Value = $"Trận thứ 1 lúc {QuanHung.HoursText(team)}, trận thứ 2 sau đó nửa giờ", Small = "Mỗi trận nhận báo danh trong nửa giờ, mỗi lần báo danh là một trận." });
            r.Add(new InfoRow { Label = "Đường đi", Value = "Chủ lôi đài ở Thành Đô hay Tuyền Châu", Small = "Auto không tự báo danh; vào trận rồi thì auto đánh như ở chiến trường." });
            r.Add(new InfoRow
            {
                Label = "Điều kiện", Value = team ? $"Đội từ {QuanHung.DC_MIN} người, mọi người cấp {Fmt.Num(QuanHung.DC_LVL)} trở lên, đã vào phái" : $"Trận thứ 1 cấp {Fmt.Num(QuanHung.LVL_1)}, trận thứ 2 cấp {Fmt.Num(QuanHung.LVL_2)} trở lên, đã vào phái",
            });
            r.Add(new InfoRow
            {
                Label = "Vé vào", Value = team ? $"Trận thứ 1 miễn phí; trận thứ 2 đội trưởng nộp {Fmt.Num(QuanHung.DC_FEE_2)} vàng" : $"Trận thứ 1 miễn phí; trận thứ 2 nộp {Fmt.Num(QuanHung.FEE_2)} vàng",
                Small = team ? $"Trận thứ 2 đội thắng nhận {Fmt.Num(QuanHung.DC_BONUS_RATE * 100)}% tổng phí của các đội." : $"Trận thứ 2 mỗi lần hạ người được {Fmt.Num(QuanHung.KILL_VANG_2)} vàng, người thắng nhận {Fmt.Num(QuanHung.BONUS_RATE * 100)}% tổng phí.",
            });
            r.Add(new InfoRow { Label = "Hôm nay", Value = paid ? "Đã nhận thưởng trận thứ 1" : "Chưa nhận thưởng trận thứ 1", Small = "Thưởng trận thứ 1 mỗi ngày chỉ nhận lần đầu, đánh thêm không được nữa." });
            return r;
        }

        /// <summary>Quà trận thứ 1 (PayAward): thắng, thua đọc từ bảng thưởng server</summary>
        List<GiftGroup> QhcGifts(Game g, bool team)
        {
            var r = new List<GiftGroup>();
            var win = new GiftGroup { Title = "Thắng", Note = team ? "lần đầu trong ngày" : $"lần đầu trong ngày, thêm {Fmt.Num(QuanHung.VANG)} vàng" };
            var lose = new GiftGroup { Title = team ? "Hết giờ chưa thắng" : "Thua, bị loại, hòa", Note = team ? "cả đội bị loại thì không có" : $"thêm {Fmt.Num(QuanHung.VANG)} vàng" };
            if (!team)
            {
                win.Gifts.Add(XpGift(QuanHung.XP_WIN)); win.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", QuanHung.FAME, BD_FAME)); win.Gifts.Add(GoodsGift(QuanHung.BAT_NHA_NHO, 1));
                lose.Gifts.Add(XpGift(QuanHung.XP_LOSE)); lose.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", QuanHung.FAME, BD_FAME)); lose.Gifts.Add(GoodsGift(QuanHung.BAT_NHA_NHO, 1));
            }
            else
            {
                win.Gifts.Add(XpGift(QuanHung.DC_XP_WIN)); win.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", QuanHung.FAME, BD_FAME));
                win.Gifts.Add(GoodsGift(QuanHung.THIEN_THACH, QuanHung.DC_TT_N)); win.Gifts.Add(GoodsGift(QuanHung.BAT_NHA, 1));
                lose.Gifts.Add(XpGift(QuanHung.DC_XP_LOSE)); lose.Gifts.Add(GiftOf(ItemArt.DanhVong(true), "Danh vọng", QuanHung.FAME, BD_FAME)); lose.Gifts.Add(GoodsGift(QuanHung.BAT_NHA, 1));
            }
            r.Add(win); r.Add(lose);
            return r;
        }
    }
}
