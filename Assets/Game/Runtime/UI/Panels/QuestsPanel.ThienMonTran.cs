using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Thiên Môn Trận trong tab Hoạt động của bảng Thế Giới (quy tắc 8 của CLAUDE.md; luật ở Sim/Game.ThienMonTran.cs, số ở
    /// Data/ThienMonTran.cs; docs/thiet-ke/nhiem-vu-thien-mon-tran-chien.md). Cùng khuôn thẻ Chiến trường: tranh đầu (tạm mượn tranh Chiến
    /// trường), lời dẫn tạm, một trận, khung giờ, điều kiện và vé vào, lượt hôm nay, quà đọc từ bảng thưởng server (ThienMonTran.XP_BASE,
    /// MERIT_WIN, HC_WIN, WIN_EXTRA). Nút Tới nơi đưa tới Quách Quân Bằng ở Tương Dương. Tranh riêng, lời dẫn chờ agent thiết kế
    /// (giao-dien/the-gioi.md mục Chưa chốt)
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Tab con thứ 19, đứng sau Cuối tuần (QuestsPanel.CuoiTuan.cs H_CTU)</summary>
        public const int H_TMT = 18;
        const string TMT_NAME = "Thiên Môn Trận", TMT_ART = "chien_truong";
        const float TMT_ANCHOR = 20;
        /// <summary>Lời dẫn tạm của agent code</summary>
        const string TMT_INTRO = "Mộc Quế Anh nhờ Phiêu Kỵ tướng quân Quách Quân Bằng dựng lại Thiên Môn Trận cho quân sĩ diễn võ. Mười sáu người một phe, "
            + "tranh bốn trận nhãn Sinh, Tử, Cảnh, Diệt: giữ càng nhiều thì điểm lên càng nhanh, phe nào đủ một nghìn điểm trước thì thắng. Đánh nhau cho vui "
            + "chứ hạ bao nhiêu người cũng không được điểm nào, nên ai đứng canh trận nhãn mới là người có công.";

        HdSt TmtSt(Game g)
        {
            var c = g.C; int turns = g.TmtTurns(); var s = new HdSt(); string npc = ThienMonTran.SIGNUP; var n = World.Npc(npc);
            bool open = ThienMonTran.IsOpen(c.Epoch);
            if (turns <= 0) { s.Tag = "Hết trận"; s.Status = $"Hôm nay diễn võ đủ {Fmt.Num(ThienMonTran.DAILY)} trận rồi, mai quay lại."; s.Tone = 3; }
            else if (c.Lvl < ThienMonTran.LVL) { s.Tag = $"Cần cấp {Fmt.Num(ThienMonTran.LVL)}"; s.Status = $"Cần cấp {Fmt.Num(ThienMonTran.LVL)}, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else if (!open)
            {
                int m = (int)Math.Ceiling(ThienMonTran.SecToOpen(c.Epoch) / 60);
                s.Tag = "Chưa mở"; s.Status = $"Mở lúc 11:00 và 16:00, còn {(m >= 60 ? $"{m / 60} giờ {m % 60} phút" : $"{m} phút")}. Có thể tới chỗ Quách Quân Bằng chờ trước."; s.Tone = 2; s.CanGo = n != null;
            }
            else
            {
                s.Tag = $"Còn {Fmt.Num(turns)} trận";
                string why = c.Sect == "tanthu" ? "Chưa vào phái. Bái sư đã, Thiên Môn Trận không nhận người tự học." : g.TmtWhy();
                if (why != null) { s.Status = why; s.Tone = 2; }
                else { s.TagOn = true; s.Status = $"Báo danh ở {MapName(n?.Map)}, phí {Fmt.Num(ThienMonTran.FEE_VANG)} vàng."; s.CanGo = n != null; }
            }
            if (s.CanGo) s.Go = () => App.GoNpcAt(npc);
            s.Key = $"tmt{turns}|{c.Lvl}|{c.Sect}|{(open ? 1 : 0)}|{s.Tone}{(s.CanGo ? 1 : 0)}{(g.Bf != null ? 1 : 0)}";
            return s;
        }

        static List<InfoRow> TmtRows(Game g)
        {
            var c = g.C; int turns = g.TmtTurns(); var r = new List<InfoRow>();
            r.Add(new InfoRow
            {
                Label = "Một trận", Value = $"{Fmt.Num(ThienMonTran.READY / 60)} phút chuẩn bị, tối đa {Fmt.Num(ThienMonTran.FIGHT / 60)} phút giao chiến",
                Small = $"Mỗi {Fmt.Num(ThienMonTran.PT_TICK)} giây mỗi trận nhãn của phe được {Fmt.Num(ThienMonTran.EYE_TICK)} điểm, phá trận nhãn được {Fmt.Num(ThienMonTran.EYE_PT)}. Một phe đạt {Fmt.Num(ThienMonTran.FLAG_AT)} điểm thì Đại trận kỳ hiện, đoạt kỳ địch được {Fmt.Num(ThienMonTran.FLAG_PT)}. Đủ {Fmt.Num(ThienMonTran.WIN_PT)} điểm là thắng, hết giờ là hòa.",
            });
            r.Add(new InfoRow { Label = "Giờ mở", Value = "11:00 tới 13:00 và 16:00 tới 18:00", Small = "Ngoài giờ này Quách Quân Bằng không nhận báo danh." });
            r.Add(new InfoRow { Label = "Đường đi", Value = $"Quách Quân Bằng ở {MapName(World.Npc(ThienMonTran.SIGNUP)?.Map)}", Small = "Trong trận auto ra trận cùng phe ta, tự đi phá trận nhãn." });
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Cấp {Fmt.Num(ThienMonTran.LVL)} trở lên, đã vào phái, điểm PK dưới {Fmt.Num(ThienMonTran.PK_MAX)}" });
            r.Add(new InfoRow { Label = "Vé vào", Value = $"{Fmt.Num(ThienMonTran.FEE_VANG)} vàng mỗi trận" });
            r.Add(new InfoRow { Label = "Hôm nay", Value = $"Đã đánh {Fmt.Num(ThienMonTran.DAILY - turns)}/{Fmt.Num(ThienMonTran.DAILY)} trận", Small = $"Điểm Thiên Môn đang có {Fmt.Num(Math.Max(0, c.Mats[ThienMonTran.K_MARK]))}/{Fmt.Num(ThienMonTran.MARK_MAX)}." });
            // Bàn đổi điểm ở Quách Quân Bằng (TrangBiBoDd.TMT_COSTS): giá nón, áo, quần và vũ khí của hai bậc, điểm mỗi trận theo ThienMonTran.MarkOf
            string Pts(string rc, string grp) => Fmt.Num(TrangBiBoCt.Mats(Array.Find(TrangBiBoDd.TMT_COSTS, x => x.Recipe == rc && x.Group == grp))[0].n);
            r.Add(new InfoRow
            {
                Label = "Đổi điểm", Value = $"Tinh Khắc {Pts(TrangBiBoDd.TK0, "nón")}, vũ khí {Pts(TrangBiBoDd.TK0, "vũ khí")}; Thiên Nghĩa {Pts(TrangBiBoDd.TN0, "nón")}, vũ khí {Pts(TrangBiBoDd.TN0, "vũ khí")}",
                Small = $"Đổi ở Quách Quân Bằng, món ra khóa. Mỗi trận thắng được {Fmt.Num(ThienMonTran.MarkOf(true, 0))} điểm, thua hay hòa {Fmt.Num(ThienMonTran.MarkOf(false, 0))}; dùng Quân Công Chương thì điểm nhân theo quân công.",
            });
            return r;
        }

        /// <summary>Quà Thiên Môn Trận: hết trận có kinh nghiệm, công trạng, Huân chương anh hùng, điểm Thiên Môn; phe thắng trúng thêm một món</summary>
        List<GiftGroup> TmtGifts(Game g)
        {
            var c = g.C; var r = new List<GiftGroup>();
            var end = new GiftGroup { Title = "Hết trận", Note = "thua, hòa cũng có, ít hơn" };
            end.Gifts.Add(XpGift(WorldBoss.Xp(ThienMonTran.XP_BASE[0] + ThienMonTran.XP_EXTRA, c.Lvl, c.Rebirth)));
            var ct = Tinted(GiftOf(ItemArt.Get("cong_trang", true), "Công trạng", ThienMonTran.MERIT_WIN[0], BD_PT)); end.Gifts.Add(ct);
            end.Gifts.Add(GoodsGift(VanSuc.HUAN_CHUONG, ThienMonTran.HC_WIN[0]));
            r.Add(end);
            var win = new GiftGroup { Title = "Phe thắng", Note = "trúng một món" };
            var seen = new HashSet<string>();
            foreach (var e in ThienMonTran.WIN_EXTRA) if (e.Goods != null && seen.Add(e.Goods)) win.Gifts.Add(GoodsGift(e.Goods, 1));
            r.Add(win);
            var qc = new GiftGroup { Title = "Quân Công Chương", Note = "chọn ở người báo danh chiến trường" };
            for (int k = 1; k < LatVat.QC.Length; k++) qc.Gifts.Add(GoodsGift(LatVat.QC[k], 1));
            r.Add(qc);
            return r;
        }
    }
}
