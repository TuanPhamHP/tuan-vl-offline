using System;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hồn Đoạn Thông Thiên Đỉnh (Sim/Game.ThongThien.cs): hộp thoại Thánh Nữ Nhậm Doanh Doanh ở Phượng Tường (vào, nhiệm vụ ngày tuần, đổi Tinh luyện
    /// Băng Thạch), hộp phó bản (mở ải, rương, lật bài, khu hồi sinh, rời ải), dòng bảng theo dõi. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Hộp thoại Thánh Nữ Nhậm Doanh Doanh</summary>
        void TtdNpcBox(Game g, NpcDef n, Action<string> Say)
        {
            var c = g.C;
            Say(ThongThien.SAY_NPC);
            Say(ThongThien.SAY_COND);
            npcSheet.Task($"Đội có {Fmt.Num(g.Allies.Count + 1)} người, {Fmt.Num(g.YvRoutes())} lưu phái. Thông Thiên Lệnh {Fmt.Num(g.TtlHave())}, bộ đếm chắc ra {Fmt.Num(g.TtdSpecial)}/{Fmt.Num(ThongThien.SPECIAL_MAX)}.")
                .Gold(g.Allies.Count == 0 ? "Gọi đội đủ lưu phái" : "Bổ sung đội đủ lưu phái", () => g.FormParty(Bots.PARTY_MAX - 1, ThongThien.ROLE));
            npcSheet.Choice("Tại hạ muốn tham gia Hồn Đoạn Thông Thiên Huyễn Cảnh", () =>
            {
                var why = g.TtdWhy();
                if (why != null) { Toast(why); return; }
                CloseNpc(); g.EnterTtd();
            }, icon: "pho_ban", enabled: c.Lvl >= ThongThien.ENTER_LVL);
            // Nhiệm vụ ngày, tuần (gtask 83, 84); hai việc lật bài thu phí nhận ở Hắc Tổng Quản, đếm cả lá trả phí ở đây
            for (int ti = 0; ti < ThongThien.TASKS.Length; ti++)
            {
                int i = ti; var t = ThongThien.TASKS[i];
                if (g.TtdTaskDone(i)) { Say($"{t.Task}: đã trả {(t.Weekly ? "tuần này" : "hôm nay")}."); continue; }
                if (!g.TtdTaskHeld(i)) { if (g.TtdTaskWhy(i) == null) npcSheet.Task(null).Gold("Nhận: " + t.Task, () => g.TtdTaskTake(i)); continue; }
                if (g.TtdTaskClaimWhy(i) == null) npcSheet.Task(null).Gold("Trả: " + t.Task, () => g.TtdTaskClaim(i));
                else Say($"{t.Task}: {Fmt.Num(g.TtdTaskN(i))}/{Fmt.Num(t.Times)} lần.");
            }
            Say("Việc lật bài thu phí ngày, tuần nhận ở Hắc Tổng Quản; lá trả phí ở đây cũng được tính.");
            // Tụ Bảo Thương Nhân Cổ Linh Thạch (equip_shop 3001): Tinh luyện Băng Thạch cho việc nâng trang sức Thái Hư
            var bw = g.ThuBangWhy();
            npcSheet.Choice($"Đổi Tinh luyện Băng Thạch ({Fmt.Num(ThaiHu.BANG_CL)} Cổ Linh Thạch)", () => { if (!g.ThuBang()) Toast(g.ThuBangWhy() ?? "Chưa đổi được."); npcRev = -1; },
                why: bw, pic: ItemArt.Goods(ThaiHu.BANG, true), q: 2);
        }

        /// <summary>Hộp Thông Thiên Đỉnh trong hộp phó bản chung</summary>
        void TtdFrame(Game g, DungeonState d)
        {
            var v = d.Ttd; if (v == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool death = v.Phase == "fight" && v.InDeath && !g.Dead;
            var chest = g.TtdNearChest();
            bool show = v.Phase != "fight" || death || chest != null;
            string openWhy = v.Phase == "prep" ? g.TtdOpenWhy(false) : null, godWhy = v.Phase == "prep" ? g.TtdOpenWhy(true) : null, backWhy = death ? g.TtdBackWhy() : null, leaveWhy = g.TtdLeaveWhy();
            string key = show ? $"ttd:{v.Phase}:{d.Stage}:{(int)Math.Ceiling(v.PhaseLeft)}:{openWhy}:{godWhy == null}:{backWhy == null}:{leaveWhy == null}:{chest?.Id}:{v.CardsOpen}:{v.FreeLeft}:{v.PaidUsed}:{g.TtlHave()}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            dunBox.Add(Lbl(TtdTrackTitle(d), 18, "#ffe6a8", true));
            string txt = "";
            if (v.Phase == "prep")
            {
                bool hid = g.TtdHiddenNext;
                txt = (v.Fails > 0 ? $"Vượt ải thất bại {Fmt.Num(v.Fails)} lần, khiêu chiến lại không mất gì. " : "")
                    + (hid ? "Bộ đếm chắc ra đã đủ: Nhậm Doanh Doanh mở cửa ải che giấu, cả đội nhận Thiên thần hạ phàm." : $"Đội trưởng nói với Nhậm Doanh Doanh để mở ải. Gian lận tốn {Fmt.Num(ThongThien.GOD_TTL)} Thông Thiên Lệnh, cả đội nhận Thiên thần hạ phàm 5 phút.")
                    + $" Còn {Mmss(v.PhaseLeft)}, quá giờ thì phó bản đóng.";
                if (openWhy == null) row.Add(UiArt.Gold(hid ? "Mở cửa ải che giấu" : $"Mở ải thứ {d.Stage}", () => g.TtdOpen(false), 32, 14));
                if (!hid && godWhy == null) row.Add(UiArt.Gold("Mở ải (gian lận)", () => g.TtdOpen(true), 32, 14));
                if (openWhy != null) txt += " " + openWhy;
            }
            else if (v.Phase == "end") txt = $"Việc này đã kết thúc. Còn {Mmss(v.PhaseLeft)} trước khi cả đội được đưa về.";
            else if (death)
            {
                txt = $"Ngô Nhân Đạo: {g.TtdHint} Quay lại trận tốn {Fmt.Num(ThongThien.BACK_TTL)} Thông Thiên Lệnh (đang có {Fmt.Num(g.TtlHave())}), hoặc chờ đội qua ải. Ải còn {Mmss(v.PhaseLeft)}.";
                if (backWhy == null) row.Add(UiArt.Gold("Quay về chiến trường", () => g.TtdBack(), 32, 14));
                else txt += " " + backWhy;
            }
            if (chest != null)
            {
                var cw = g.TtdChestWhy();
                txt += $" {chest.Name}: một lá miễn phí, tối đa {ThongThien.PAID_MAX} lá trả phí ({Fmt.Num(ThongThien.PAID_TTL)} Thông Thiên Lệnh mỗi lá).";
                if (cw == null) row.Add(UiArt.Gold("Mở " + chest.Name, () => g.TtdChest(), 32, 14)); else txt += " " + cw;
            }
            if (v.CardsOpen && v.Phase != "fight")
            {
                txt += $" Lá miễn phí còn {Fmt.Num(v.FreeLeft)}, lá trả phí đã lật {Fmt.Num(v.PaidUsed)}/{Fmt.Num(ThongThien.PAID_MAX)} (đang có {Fmt.Num(g.TtlHave())} Thông Thiên Lệnh). Mở ải kế thì lá bài khép lại.";
                if (g.TtdFlipWhy(false) == null) row.Add(UiArt.Gold("Lật lá miễn phí", () => g.TtdFlip(false), 32, 14));
                if (g.TtdFlipWhy(true) == null) row.Add(UiArt.Gold("Lật lá trả phí", () => g.TtdFlip(true), 32, 14));
            }
            if (leaveWhy == null && (v.Phase != "fight" || death)) row.Add(UiArt.Gold("Rời ải", () => g.TtdLeave(), 32, 14));
            var tl = Lbl(txt.Trim(), 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            if (row.childCount > 0) dunBox.Add(row);
        }

        static string TtdTrackTitle(DungeonState d) => $"{ThongThien.NAME} · ải {Math.Min(d.Stage, ThongThien.LAST)} {ThongThien.STAGE_NAME[Math.Max(1, Math.Min(ThongThien.STAGE_NAME.Length - 1, d.Stage))]}";

        /// <summary>Chữ của dòng bảng theo dõi: mở ải, máu boss, sinh lực Nhậm Doanh Doanh, khu hồi sinh; cuối dòng là giờ còn lại của cả phó bản</summary>
        static string TtdTrackText(Game g, DungeonState d)
        {
            var v = d.Ttd; if (v == null) return "";
            string tail = $" · phó bản còn {Mmss(v.MissionLeft)}";
            if (v.Phase == "prep") return (v.ChestId != 0 ? "Mở Bảo Rương rồi nói" : "Nói") + $" với Nhậm Doanh Doanh để mở ải · còn {Mmss(v.PhaseLeft)}" + tail;
            if (v.Phase == "end") return $"Lật bài, rời ải ở Nhậm Doanh Doanh · còn {Mmss(v.PhaseLeft)}" + tail;
            if (v.InDeath) return $"Ở chỗ Ngô Nhân Đạo: quay lại trận tốn {Fmt.Num(ThongThien.BACK_TTL)} Thông Thiên Lệnh · ải còn {Mmss(v.PhaseLeft)}" + tail;
            var b = d.BossId == 0 ? null : g.Mobs.Find(x => x.Id == d.BossId && x.Hp > 0);
            string what = b != null ? $"{b.Name} còn {Fmt.Num(100 * b.Hp / b.St.HpMax)}% máu" : d.Stage == 1 ? "Hạ Thông Thiên Tử Vệ trước khi Tiêu Dương ra" : "Đang chiến đấu";
            if (v.NddHp > 0) what += $" · Nhậm Doanh Doanh {Fmt.Num(Math.Max(0, Math.Floor(100 * v.NddHp / ThongThien.NDD_HP)))}%";
            if (d.Stage == 5 && v.SwordIds != null) { int left = 0; foreach (var id in v.SwordIds) if (g.Mobs.Exists(x => x.Id == id && x.Hp > 0)) left++; what += $" · còn {left} Ma Kiếm"; }
            return what + $" · ải còn {Mmss(v.PhaseLeft)}" + tail;
        }
    }
}
