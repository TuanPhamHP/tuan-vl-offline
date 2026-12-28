using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab Hoạt động của bảng Thế Giới, thẻ Hoạt động cuối tuần An Bang Định Quốc (Data/CuoiTuan.cs, Sim/Game.CuoiTuan.cs;
    /// docs/thiet-ke/nhiem-vu-phong-do-cuoi-tuan.md phần B). Khuôn Tàng Kiếm: tranh đầu, lời dẫn, các dòng (giờ mở, nguyên liệu, công lao, hôm nay,
    /// đường đi, điều kiện), quà đọc từ dữ liệu, câu tình trạng và nút Tới nơi đưa tới Đại sứ hoạt động cuối tuần hay Lễ quan gần nhất
    /// (App.GoNpcAt). Tranh đầu mượn tranh Chiến trường, chờ agent thiết kế (mục "Chưa chốt" của giao-dien/the-gioi.md)
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Tab con thứ 18, sau Thái Hư (H_THU)</summary>
        public const int H_CTU = 17;
        const string CTU_ART = "chien_truong";
        const float CTU_ANCHOR = 30;

        /// <summary>Đại sứ hoạt động cuối tuần gần nhất theo thành của map đang đứng (Tương Dương, Dương Châu, còn lại Biện Kinh)</summary>
        static string CtuDaiSu(Game g)
        {
            string hub = g.Map?.Def?.Id; if (hub != null && !World.IsTown(hub)) hub = g.Map.Def.Hub;
            return hub == "jx350" ? CuoiTuan.NPC_TD : hub == "jx150" ? CuoiTuan.NPC_DC : CuoiTuan.NPC_BK;
        }
        /// <summary>Lễ quan gần nhất (Thành Đô, Tuyền Châu, còn lại Biện Kinh)</summary>
        static string CtuLeQuan(Game g)
        {
            string hub = g.Map?.Def?.Id; if (hub != null && !World.IsTown(hub)) hub = g.Map.Def.Hub;
            return hub == "jx300" ? CuoiTuan.LE_QUAN[1] : hub == "jx100" ? CuoiTuan.LE_QUAN[2] : CuoiTuan.LE_QUAN[0];
        }
        static readonly string[] WD_NAME = { "Chủ nhật", "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7" };

        HdSt CtuSt(Game g)
        {
            var c = g.C; var s = new HdSt(); double now = c.Epoch; bool open = g.CtOpen, lv = c.Lvl >= CuoiTuan.LVL;
            double mats = g.CtMats(), pts = g.CtPoints, ex = g.CtExToday; string go = null;
            double nx = CuoiTuan.NextOpen(now);
            s.Tag = open ? "Đang mở · còn " + Clock((CuoiTuan.CloseAt(now) - now) / 1000) : WD_NAME[CuoiTuan.WeekDay(nx)] + " " + HourMin(nx);
            if (!lv) { s.Status = $"Từ cấp {Fmt.Num(CuoiTuan.LVL)} mới tham gia, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else if (!open)
            {
                s.Status = $"Còn {Clock((nx - now) / 1000)} nữa mới mở." + (mats > 0 ? $" Đang mang {Fmt.Num(mats)} nguyên liệu quân dụng chờ nộp." : "") + (pts > 0 ? $" Công lao {Fmt.Num(pts)} điểm." : "");
                s.Tone = 3; go = CtuDaiSu(g);
            }
            else if (mats > 0) { go = CtuDaiSu(g); s.Tone = 1; s.Status = $"Đang mang {Fmt.Num(mats)} nguyên liệu quân dụng, tới Đại sứ hoạt động cuối tuần nộp lấy điểm công lao."; }
            else if (pts >= CuoiTuan.PT_EX && ex < CuoiTuan.EX_DAY)
            {
                go = CtuLeQuan(g); s.Tone = 1;
                s.Status = $"Công lao {Fmt.Num(pts)} điểm, đủ đổi thưởng. Tới Lễ quan đổi, hôm nay còn {Fmt.Num(CuoiTuan.EX_DAY - ex)} lần.";
            }
            else if (ex >= CuoiTuan.EX_DAY) { s.Tone = 3; s.Status = $"Hôm nay đã đổi đủ {Fmt.Num(CuoiTuan.EX_DAY)} lần, công lao {Fmt.Num(pts)} điểm giữ cho ngày mai."; }
            else if (g.CtDropOn) { s.Tone = 1; s.Status = $"Đánh quái ở đâu cũng có thể nhặt nguyên liệu quân dụng. Công lao {Fmt.Num(pts)}/{Fmt.Num(CuoiTuan.PT_EX)} điểm."; }
            else { s.Tone = 2; go = CtuLeQuan(g); s.Status = $"Chủ nhật quái không rơi nguyên liệu; công lao {Fmt.Num(pts)} điểm, chưa đủ {Fmt.Num(CuoiTuan.PT_EX)} vẫn đổi được ít kinh nghiệm ở Lễ quan."; }
            s.TagOn = open && lv;
            if (lv && go != null && World.Npc(go) != null) { s.CanGo = true; var id = go; s.Go = () => App.GoNpcAt(id); }
            s.Key = $"ctu{(open ? 1 : 0)}|{(g.CtDropOn ? 1 : 0)}|{mats}|{pts}|{ex}|{s.Tone}|{(s.CanGo ? 1 : 0)}|{c.Lvl}|{go}";
            return s;
        }

        static List<InfoRow> CtuRows(Game g)
        {
            var c = g.C; var r = new List<InfoRow>();
            r.Add(new InfoRow { Label = "Giờ mở", Value = "Thứ 6, thứ 7 từ 19:00 tới 24:00; Chủ nhật từ 14:00 tới 22:00", Small = "Nguyên liệu chỉ rơi tối thứ 6, thứ 7; nộp nguyên liệu và đổi thưởng được cả ba ngày, giờ Việt Nam." });
            var names = new List<string>(); foreach (var id in CuoiTuan.QD) names.Add(ItemLooks.Goods(id)?.Name ?? id);
            r.Add(new InfoRow { Label = "Nguyên liệu", Value = $"Đang mang {Fmt.Num(g.CtMats())} món quân dụng",
                Small = $"Mỗi con quái gục có {Fmt.Num(CuoiTuan.DROP * 100)}% rơi một món ({Fmt.Num(CuoiTuan.DROP_NEWBIE * 100)}% ở map tân thủ), bảy loại: {string.Join(", ", names)}. Mỗi món nộp được {Fmt.Num(CuoiTuan.PT_PER_MAT)} điểm công lao." });
            r.Add(new InfoRow { Label = "Công lao", Value = $"{Fmt.Num(g.CtPoints)} điểm An Bang Định Quốc",
                Small = $"Quá {Fmt.Num(CuoiTuan.PT_KEEP_DAYS)} ngày không có điểm mới thì điểm về 0, tức là không để sang tuần sau. Cả tuần nộp đủ {Fmt.Num(CuoiTuan.WEEK_MAT)} món là đủ {Fmt.Num(CuoiTuan.WEEK_MAT / CuoiTuan.PT_EX)} lần đổi." });
            r.Add(new InfoRow { Label = "Hôm nay", Value = $"Đã đổi thưởng {Fmt.Num(g.CtExToday)}/{Fmt.Num(CuoiTuan.EX_DAY)} lần",
                Small = $"Đủ {Fmt.Num(CuoiTuan.PT_EX)} điểm thì đổi được kinh nghiệm và danh vọng; chưa đủ thì đổi hết điểm lấy ít kinh nghiệm, vẫn tính một lần." });
            r.Add(new InfoRow { Label = "Đường đi", Value = "Đại sứ hoạt động cuối tuần ở Biện Kinh, Tương Dương, Dương Châu; Lễ quan ở Biện Kinh, Thành Đô, Tuyền Châu",
                Small = "Nộp nguyên liệu ở Đại sứ, đổi thưởng ở Lễ quan." });
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Từ cấp {Fmt.Num(CuoiTuan.LVL)}", Small = "Auto không làm hoạt động này. Chuyển hàng, diệt Oa Khấu, gọi võ sư ngoại tộc của server chưa mở." });
            return r;
        }

        /// <summary>Quà đọc từ Data/CuoiTuan: một lần đổi đủ 240 điểm ở cấp hiện tại, bảy nguyên liệu quân dụng</summary>
        static List<GiftGroup> CtuGifts(Game g)
        {
            var r = new List<GiftGroup>();
            var ex = new GiftGroup { Title = "Đổi 240 điểm", Note = $"mỗi ngày {Fmt.Num(CuoiTuan.EX_DAY)} lần" };
            ex.Gifts.Add(XpGift(CuoiTuan.ExXp(g.C.Lvl, CuoiTuan.PT_EX)));
            var fm = Tinted(GiftOf(ItemArt.DanhVong(true), $"Danh vọng {Fmt.Num(CuoiTuan.FAME_MIN)} tới {Fmt.Num(CuoiTuan.FAME_MAX)}", CuoiTuan.FAME_MAX, BD_FAME)); fm.NoNum = true; ex.Gifts.Add(fm);
            r.Add(ex);
            var mat = new GiftGroup { Title = "Nguyên liệu quân dụng", Note = "rơi tối thứ 6, thứ 7" };
            foreach (var id in CuoiTuan.QD) { var lk = ItemLooks.Goods(id); var gf = GiftOf(ItemArt.Goods(id, true), lk?.Name ?? id, 1, Theme.QHex(lk?.Quality ?? 0)); gf.Goods = id; gf.NoNum = true; mat.Gifts.Add(gf); }
            r.Add(mat);
            return r;
        }
    }
}
