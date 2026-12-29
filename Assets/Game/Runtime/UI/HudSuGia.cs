using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hộp thoại Võ Lâm Sứ Giả và Chủ thương hội (Sim/Game.SuGia.cs, Sim/Game.ThuongHoi.cs, docs/thiet-ke/su-gia-thuong-hoi.md mục 4) theo menu
    /// của server: Sứ Giả có nhận, nộp (thường hay dùng 2 Xu), hủy việc cá nhân và tổ đội, xem tình hình hôm nay; Chủ thương hội có nhận, trả,
    /// hủy việc, giới thiệu, xem số lần hôm nay. Chỉ đọc state, bấm nút là gọi lệnh
    /// </summary>
    public sealed partial class Hud
    {
        void SgNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet;
            Say(SuGia.SAY);
            Say($"Hôm nay nhiệm vụ thường nhật cá nhân là {g.SgTaskName(false)}, nhiệm vụ thường nhật tổ đội là {g.SgTaskName(true)}.");
            foreach (bool tm in new[] { false, true })
            {
                bool team = tm; string k = team ? "tổ đội" : "cá nhân"; int s = g.SgState(team);
                string count = $"({Fmt.Num(g.SgCount(team))}/{Fmt.Num(g.SgMax(team))} hôm nay)";
                if (s == 0)
                {
                    var why = g.SgAcceptWhy(team);
                    if (why == null) sh.Task(team ? $"Việc tổ đội hôm nay: {g.SgTaskLabel(true)}. Đi một mình thì việc nhận cho riêng mình." : $"Việc cá nhân hôm nay là {g.SgTaskName(false)}, hạ đủ {Fmt.Num(g.SgNeed())} con {g.SgMobName()} là xong việc.")
                        .Gold($"Nhận nhiệm vụ thường nhật {k} {count}", () => { g.SgAccept(team); npcRev = -1; });
                    else Why(why);
                    continue;
                }
                var row = sh.Task(s == 2 ? $"Nhiệm vụ thường nhật {k} đã xong, nộp để nhận thưởng." : team ? $"Đang làm nhiệm vụ thường nhật {k}: {g.SgTaskLabel(team)}."
                    : $"Đang làm nhiệm vụ thường nhật cá nhân {g.SgTaskName(false)}, đã hạ {Fmt.Num(g.SgProg())}/{Fmt.Num(g.SgNeed())} con.");
                // Việc cá nhân đang làm: nút tới bãi ngoài vừa sức (như dòng ở bảng theo dõi, bảng Thế Giới) và nút tới Thần Du Chân Nhân ở Tuyền Châu để
                // vào Thái Hư Huyễn Cảnh, nơi quái Thái Hư của loài cũng được tính
                if (s == 1 && !team)
                {
                    var cp = g.SgCamp().cp;
                    if (cp != null) row.Gold($"Tới bãi {World.MOBS[cp.Mob]?.Name}", () => { CloseNpc(); SgGo(g); }, !g.Dead, "di_toi");
                    if (g.SgThu()) row.Gold($"Vào {ThaiHu.NAME} ở Thần Du Chân Nhân", () => { CloseNpc(); if (!g.Dead) app.GoNpcAt(ThaiHu.NPC_IN); }, !g.Dead);
                }
                if (s == 2)
                {
                    row.Gold($"Nộp và nhận thưởng nhiệm vụ {k}", () => { if (!g.SgTurnIn(team, false)) { npcSay = g.SgTurnInWhy(team, false); npcBad = true; } npcRev = -1; });
                    row.Gold($"Dùng {Fmt.Num(SuGia.BONUS_XU)} Xu đổi phần thưởng", () => { if (!g.SgTurnIn(team, true)) { npcSay = g.SgTurnInWhy(team, true); npcBad = true; } npcRev = -1; }, g.SgTurnInWhy(team, true) == null);
                }
                row.Drop(sgDrop == (team ? 2 : 1) ? "Bấm lần nữa để hủy (mất lượt)" : $"Hủy nhiệm vụ thường nhật {k}", () =>
                {
                    int me = team ? 2 : 1;
                    if (sgDrop == me) { sgDrop = 0; g.SgCancel(team); } else sgDrop = me;
                    npcRev = -1;
                });
            }
            Say($"Thưởng mỗi lần nộp: {Fmt.Num(g.SgXp(false))} kinh nghiệm, một món ngẫu nhiên (Tiêu Kiếp tán, Đấu hồn, Thần Nông Đơn, Bát Nhã Chứng Thư, Ngự dụng bạch ngọc thạch hay 5 danh vọng) và 1 Võ Lâm Hoàng Kim Lệnh.");
            Say(SuGia.SAY_BONUS);
        }
        /// <summary>Nút hủy việc của Sứ Giả đang chờ bấm lần hai: 1 cá nhân, 2 tổ đội</summary>
        int sgDrop;

        /// <summary>
        /// Tới nơi của việc cá nhân Võ Lâm Sứ Giả (Game.SgWhere): đang làm thì tới bãi ngoài của loài phải hạ (khác map thì Thần hành trước, bấm lần
        /// nữa thì tới bãi), loài không có bãi ngoài thì tới Thần Du Chân Nhân để vào Thái Hư; xong rồi thì tới Võ Lâm Sứ Giả gần nhất để nộp
        /// </summary>
        void SgGo(Game g)
        {
            var w = g.SgWhere(false); if (w == null || g.Dead) return;
            if (!string.IsNullOrEmpty(w.Npc)) app.GoNpcAt(w.Npc); else app.GoMob(w.Map, g.SgCamp().cp?.Mob);
        }
        /// <summary>Dòng bảng theo dõi của việc cá nhân Võ Lâm Sứ Giả khi đang làm hay xong chờ nộp; null khi không có</summary>
        (string T, string D, bool Ok)? SgTrackRow(Game g)
        {
            int s = g.SgState(false); if (s == 0) return null; int p = g.SgPersonalNow(); if (p < 0) return null;
            string t = $"{SuGia.NPC_NAME} · {SuGia.PERSONAL[p].Name}";
            if (s == 2) { var w = g.SgWhere(false); return (t, $"Về gặp {SuGia.NPC_NAME}{(w?.Npc != null ? TownOf(g, w.Npc) : "")} để nộp", true); }
            // Ghi bãi mà dòng này dẫn tới (bãi ngoài vừa sức nhất), vì loài có bãi ở nhiều map (Thỏ có bảy map) thì dòng quá dài; quái Thái Hư cũng tính
            var (m, cp) = g.SgCamp(); bool thu = g.SgThu();
            string where = m != null ? $"{World.MOBS[cp.Mob]?.Name} ở {m.Name}" + (thu ? $" hay trong {ThaiHu.NAME}" : "") : $"{g.SgMobName()} trong {ThaiHu.NAME}";
            return (t, $"Hạ {where}: {Fmt.Num(g.SgProg())}/{Fmt.Num(g.SgNeed())}", false);
        }

        void ThNpcBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet; int k = g.ThKind(); bool ready = g.ThReady();
            Say(k == 0 ? ThuongHoi.SAY : ThuongHoi.SAY_BUSY);
            if (k == 0)
            {
                var why = g.ThAcceptWhy();
                if (why == null) sh.Task("Vì triều đình cống hiến sức lực.").Gold($"Nhận việc Thương Hội ({Fmt.Num(g.ThDone() + 1)}/{Fmt.Num(ThuongHoi.PER_DAY)})", () => { g.ThAccept(); npcRev = -1; });
                else Why(why);
            }
            else
            {
                var row = sh.Task(ready ? "Nhiệm vụ đã hoàn thành!" : g.ThTaskText() + (k == ThuongHoi.KILL ? $" ({Fmt.Num(g.ThProg())}/{Fmt.Num(g.ThNeed())})" : ""));
                if (ready) row.Gold("Trả việc Thương Hội", () => { if (!g.ThTurnIn()) { npcSay = g.ThTurnInWhy(); npcBad = true; } npcRev = -1; });
                row.Drop(thDrop ? "Bấm lần nữa để hủy (trừ 5 danh vọng)" : "Hủy bỏ nhiệm vụ", () =>
                {
                    if (!thDrop) { thDrop = true; npcSay = ThuongHoi.SAY_CANCEL; npcBad = false; npcRev = -1; return; }
                    thDrop = false; if (!g.ThCancel()) { npcSay = g.ThCancelWhy(); npcBad = true; } npcRev = -1;
                });
            }
            var (money, fame, lst, box) = g.ThReward();
            Say($"Thưởng mỗi lần trả: {Fmt.Money(money)}, {Fmt.Num(lst)} linh thạch, {Fmt.Num(box)} {ItemLooks.Goods(SuKienThang.HOP)?.Name ?? "Hộp Quà Sự Kiện"}, danh vọng {(fame >= 0 ? "+" : "")}{Fmt.Num(fame)}. Hôm nay đã hoàn thành {Fmt.Num(g.ThDone())} lần nhiệm vụ, còn có thể nhận {Fmt.Num(Math.Max(0, ThuongHoi.PER_DAY - g.ThDone()))} lần.");
            TbtNpcRows(g);
            sh.Svc("Giới thiệu tỉ mỉ nhiệm vụ thương hội", () => { npcSay = ThuongHoi.SAY_INTRO; npcBad = false; npcRev = -1; }, "nhiem_vu");
        }

        /// <summary>
        /// Tụ Bảo Trai ở Chủ thương hội (tubaotrai_OnNpcTalk; Data/TuBaoTrai.cs): lời của server, hai dòng menu "Mở Tụ Bảo Trai (Kỳ …)", "Nhận thưởng
        /// tích lũy Tụ Bảo Trai" cùng mở bảng Tụ Bảo Trai (TuBaoTraiPanel); dòng số lượt tích lũy của server. Dòng nhận Huyền Thạch cho danh phận Đại
        /// Hiệp bỏ vì game không có tài khoản VIP
        /// </summary>
        void TbtNpcRows(Game g)
        {
            var row = npcSheet.Task(TuBaoTrai.SAY + " (" + string.Format(TuBaoTrai.SAY_SPIN_NUM, Fmt.Num(g.TbtCount())) + ")");
            row.Gold(string.Format(TuBaoTrai.BTN_OPEN, TuBaoTrai.PeriodName(g.TbtPeriodNow)), () => { CloseNpc(); Panels?.Open(TuBaoTraiPanel.ID); });
            row.Gold(TuBaoTrai.BTN_CLAIM + (g.TbtAnyReady() ? " (có mốc chờ nhận)" : ""), () => { CloseNpc(); TuBaoTraiPanel.ToMilestones = true; Panels?.Open(TuBaoTraiPanel.ID); });
        }
        /// <summary>Nút hủy việc Thương Hội đang chờ bấm lần hai</summary>
        bool thDrop;
    }
}
