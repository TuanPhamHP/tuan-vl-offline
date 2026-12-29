using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using static LacKiem.Runtime.UI.Ui;
using static LacKiem.Runtime.UI.GiftUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab Nhiệm vụ, mục Hằng ngày: hai dòng Võ Lâm Sứ Giả và Thương Hội cạnh Việc sư môn, Đưa thư (docs/thiet-ke/su-gia-thuong-hoi.md mục 4;
    /// cùng loại việc lặp mỗi ngày nên đặt ở đây, không ở tab Hoạt động). Chi tiết đọc state của Game.SuGia, Game.ThuongHoi; "Tới nơi" tới Võ Lâm
    /// Sứ Giả, Chủ thương hội gần nhất, người nhận tin hay bãi quái của việc đang làm
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Hai dòng thêm vào danh sách Hằng ngày</summary>
        static void NgayDaily(Game g, System.Collections.Generic.List<Entry> r)
        {
            var c = g.C;
            double sgN = g.SgCount(false) + g.SgCount(true), sgMax = SuGia.PERSONAL_MAX + SuGia.TEAM_MAX;
            var e = new Entry { Key = "sugia", Name = "Võ Lâm Sứ Giả", Right = $"{Fmt.Num(sgN)}/{Fmt.Num(sgMax)}", RightCol = GOLD };
            if (c.Lvl < SuGia.LVL) { e.Sub = $"Cấp {Fmt.Num(SuGia.LVL)} hẵng tới"; e.Dim = true; }
            else if (c.Sect == "tanthu") { e.Sub = "Chưa có sư phụ"; e.Dim = true; }
            else if (g.SgState(false) == 2 || g.SgState(true) == 2) { e.Sub = "Xong rồi, về nộp"; e.SubCol = Theme.OK; e.Doing = true; }
            else if (g.SgState(false) == 1) { e.Sub = $"Đã hạ {Fmt.Num(g.SgProg())}/{Fmt.Num(g.SgNeed())} con"; e.Doing = true; }
            else if (g.SgState(true) == 1) { e.Sub = "Đang làm việc của Minh Chủ"; e.Doing = true; }
            else e.Sub = sgN >= sgMax ? DONE_DAY : "Chưa nhận";
            r.Add(e);

            e = new Entry { Key = "thuonghoi", Name = "Nhiệm vụ Thương Hội", Right = $"{Fmt.Num(g.ThDone())}/{Fmt.Num(ThuongHoi.PER_DAY)}", RightCol = GOLD };
            int k = g.ThKind();
            if (k == 0 && c.Lvl < ThuongHoi.LVL) { e.Sub = $"Cấp {Fmt.Num(ThuongHoi.LVL)} hẵng tới"; e.Dim = true; }
            else if (k == 0 && g.ThAcceptWhy(false) == ThuongHoi.SAY_WEAK) { e.Sub = "Chưa đủ danh vọng, sư môn"; e.Dim = true; }
            else if (k != 0 && g.ThReady()) { e.Sub = "Xong rồi, về trả"; e.SubCol = Theme.OK; e.Doing = true; }
            else if (k != 0) { e.Sub = "Đang làm cho triều đình"; e.Doing = true; }
            else e.Sub = g.ThDone() >= ThuongHoi.PER_DAY ? DONE_DAY : "Chưa nhận";
            r.Add(e);
        }

        /// <summary>Võ Lâm Sứ Giả: việc cá nhân, tổ đội của hôm nay và tiến độ, số lần, thưởng mỗi lần nộp</summary>
        Det SgDet(Game g)
        {
            var c = g.C; var t = new Det
            {
                Title = "Nhiệm vụ thường nhật Võ Lâm Sứ Giả", Giver = SuGia.NPC_NAME + " ở Biện Kinh, Thành Đô, Tương Dương, Dương Châu, Tuyền Châu, Phượng Tường, Đại Lý",
                Quote = SuGia.SAY,
            };
            foreach (bool team in new[] { false, true })
            {
                int s = g.SgState(team); string head = team ? "Tổ đội" : "Cá nhân";
                // Việc cá nhân đang làm ghi số con đã hạ trên số con phải hạ
                string text = !team && s == 1 ? $"{head}: {g.SgTaskName(false)}, đã hạ {Fmt.Num(g.SgProg())}/{Fmt.Num(g.SgNeed())} con" : $"{head}: {g.SgTaskLabel(team)}";
                t.Steps.Add((text, s == 2 ? 2 : s == 1 ? 1 : 0, $"{Fmt.Num(g.SgCount(team))}/{Fmt.Num(g.SgMax(team))}"));
            }
            t.Gifts.Add(XpGift(g.SgXp(false)));
            var hk = ItemLooks.Goods(SuGia.HKL);
            if (hk != null) { var gf = GiftOf(ItemArt.Goods(SuGia.HKL, true), hk.Name, 1, Theme.QHex(hk.Quality)); gf.Goods = SuGia.HKL; t.Gifts.Add(gf); }
            t.Info = "Mỗi lần nộp còn được một món ngẫu nhiên: Tiêu Kiếp tán, Đấu hồn, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch hay 5 danh vọng. Nộp bằng 2 Xu thì kinh nghiệm thêm 30%, Hoàng Kim Lệnh gấp đôi.";
            var f = t.Foot; QuestSpot w = null;
            if (c.Lvl < SuGia.LVL) { f.Status = $"Cấp {Fmt.Num(SuGia.LVL)} trở lên mới có thể nhận nhiệm vụ thường nhật."; f.Tone = 2; return t; }
            if (c.Sect == "tanthu") { f.Status = "Gia nhập môn phái mới có thể nhận nhiệm vụ thường nhật."; f.Tone = 2; return t; }
            if (g.SgState(false) == 2 || g.SgState(true) == 2) { w = g.SgWhere(g.SgState(false) == 2 ? false : true); f.Status = $"Xong rồi, về nộp {SuGia.NPC_NAME}{Where(w?.Npc)}."; f.Tone = 1; }
            else if (g.SgState(false) == 1) { w = g.SgWhere(false); f.Status = $"Đang thu phục ở {g.SgPlaces()}, đã hạ {Fmt.Num(g.SgProg())}/{Fmt.Num(g.SgNeed())} con."; }
            else if (g.SgState(true) == 1) { w = g.SgWhere(true); f.Status = $"Vào {TangKiem.NAME} hạ trùm để tìm vật."; }
            else if (g.SgAcceptWhy(false, false) == null || g.SgAcceptWhy(true, false) == null) { w = g.SgWhere(false); f.Status = $"{SuGia.NPC_NAME}{Where(w?.Npc)} đang có việc của Minh Chủ."; }
            else { f.Status = "Hôm nay nhận đủ lượt rồi, mai quay lại."; f.Tone = 3; }
            var ww = w; f.CanGo = ww != null && !g.Dead; f.Go = () => Go(g, ww, g.SgState(false) == 1 ? g.SgCamp().cp?.Mob : null);
            return t;
        }

        /// <summary>Thương Hội: việc đang giữ và tiến độ, số lần hôm nay, thưởng mỗi lần trả (tiền, linh thạch, Hộp Quà Sự Kiện, danh vọng), điều kiện</summary>
        Det ThDet(Game g)
        {
            var c = g.C; int k = g.ThKind(); bool ready = g.ThReady(); var w = g.ThWhere();
            var t = new Det { Title = "Nhiệm vụ Thương Hội", Giver = "Chủ thương hội ở bảy thành", Quote = ThuongHoi.SAY };
            if (k != 0)
            {
                t.Steps.Add((g.ThTaskLabel(), ready ? 2 : 1, k == ThuongHoi.KILL ? $"{Fmt.Num(g.ThProg())}/{Fmt.Num(g.ThNeed())}" : null));
                t.Say = g.ThTaskText();
            }
            // Thưởng mỗi lần trả đọc từ Game.ThReward: linh thạch, Hộp Quà Sự Kiện (đúng ThuongHoi.SK_BOX, không nhân BOX_MUL), tiền ghi bằng chữ
            var (money, fame, lst, box) = g.ThReward();
            if (lst > 0) t.Gifts.Add(GiftOf(ItemArt.LinhThach, "Linh thạch", lst, BD_LST, GLOW_LST));
            if (box > 0) t.Gifts.Add(GiftOf(ItemArt.Goods(SuKienThang.HOP, true), ItemLooks.Goods(SuKienThang.HOP)?.Name ?? "Hộp sự kiện", box, BD_SUMON));
            t.Extra = Extra(money, 0);
            t.Info = $"Mỗi lần trả danh vọng {(fame >= 0 ? "+" : "")}{Fmt.Num(fame)} (từ lần thứ {Fmt.Num(ThuongHoi.FAME_STEP + 1)} trong ngày trừ nhiều hơn); hủy việc trừ {Fmt.Num(ThuongHoi.CANCEL_FAME)} danh vọng và mất một lần. Cần cấp {Fmt.Num(ThuongHoi.LVL)}, đã vào phái, {Fmt.Num(ThuongHoi.FAME_NEED)} danh vọng, {Fmt.Num(ThuongHoi.SUMON_NEED)} điểm sư môn.";
            var f = t.Foot;
            if (k == 0 && g.ThAcceptWhy(false) == ThuongHoi.SAY_WEAK) { f.Status = $"Chưa đủ sức: danh vọng {Fmt.Num(c.Fame)}/{Fmt.Num(ThuongHoi.FAME_NEED)}, điểm sư môn {Fmt.Num(g.Sumon.Pts)}/{Fmt.Num(ThuongHoi.SUMON_NEED)}."; f.Tone = 2; return t; }
            if (ready) { f.Status = $"Xong rồi, về trả Chủ thương hội{Where(w?.Npc)}. Thành nào cũng nhận."; f.Tone = 1; }
            else if (k == ThuongHoi.TALK) f.Status = $"Đi báo tin cho {Quests.NpcName(w?.Npc)}{Where(w?.Npc)}.";
            else if (k == ThuongHoi.KILL) f.Status = $"Đang truy sát ở {MapName(w?.Map)}.";
            else if (g.ThDone() >= ThuongHoi.PER_DAY) { f.Status = "Hôm nay làm đủ nhiệm vụ rồi, ngày mai lại đến nhé!"; f.Tone = 3; return t; }
            else f.Status = $"Chủ thương hội{Where(w?.Npc)} đang tìm người giúp triều đình.";
            f.CanGo = w != null && !g.Dead; f.Go = () => Go(g, w, g.ThMob());
            if (k != 0) { f.Alt = "Hủy việc"; f.AltFn = () => { if (!g.ThCancel()) App.Hud.Toast(g.ThCancelWhy()); Host.Refresh(); }; }
            return t;
        }

        /// <summary>Tới nơi: có NPC thì tới NPC, không thì tới bãi của quái `mob` ở map của chỗ cần tới</summary>
        void Go(Game g, QuestSpot w, string mob)
        {
            if (w == null) return;
            if (!string.IsNullOrEmpty(w.Npc)) { App.GoNpcAt(w.Npc); return; }
            App.GoMob(w.Map, mob);
        }
    }
}
