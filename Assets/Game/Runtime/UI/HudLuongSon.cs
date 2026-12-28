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
    /// Lương Sơn (Sim/Game.LuongSon*.cs): hộp thoại Đới Tông ở ba thành (vào hai bản, nhiệm vụ ngày), hộp phó bản (bắt đầu ải, trợ thủ, công tắc,
    /// Khí Ngưng Thần Công, oẳn tù tì, rương và lật bài, sang ải kế, về nhà), dòng bảng theo dõi. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Hộp thoại Thần Hành Thái Bảo Đới Tông</summary>
        void LsNpcBox(Game g, NpcDef n, VisualElement body, Action<string> Say)
        {
            var c = g.C;
            Say(LuongSon.SAY_DT);
            Say($"Đội từ {LuongSon.PARTY_MIN} người, ai cũng từ cấp {Fmt.Num(LuongSon.ENTER_LVL)} và đã gia nhập môn phái. Vé Thiên Kiêu bỏ qua ải 1 tới 4, sang thẳng Hắc Phong Trại với bốn vị hảo hán.");
            npcSheet.Task($"Hôm nay đã vào {Fmt.Num(g.LsToday)}/{Fmt.Num(LuongSon.DAY_MAX)} lượt. Đội có {Fmt.Num(g.Allies.Count + 1)} người, {Fmt.Num(g.YvRoutes())} lưu phái. Tinh lực {Fmt.Num(g.TinhLucNow)}/{Fmt.Num(g.TinhLucMax)}, Thiên Kiêu Lệnh {Fmt.Num(g.TklHave())}.")
                .Gold(g.Allies.Count == 0 ? "Gọi đội đủ lưu phái" : "Bổ sung đội đủ lưu phái", () => g.FormParty(Bots.PARTY_MAX - 1, LuongSon.ROLE));
            foreach (bool tk in new[] { false, true })
            {
                bool tkl = tk;
                npcSheet.Choice(tkl ? $"Vượt ải Thiên Kiêu (đội trưởng tốn {Fmt.Num(LuongSon.TKL)} Thiên Kiêu Lệnh)" : $"Vượt ải thường (tốn {Fmt.Num(LuongSon.ENERGY)} Tinh Lực)", () =>
                {
                    var why = g.LsWhy(tkl);
                    if (why != null) { Toast(why); return; }
                    CloseNpc(); g.EnterLs(tkl);
                }, icon: "pho_ban", enabled: c.Lvl >= LuongSon.ENTER_LVL);
            }
            // Nhiệm vụ ngày: nhận, trả
            for (int ti = 0; ti < 3; ti++)
            {
                int i = ti; string nm = LuongSon.TASK_NAME[i];
                if (g.LsTaskDone(i)) { Say($"{nm}: hôm nay đã trả."); continue; }
                if (!g.LsTaskHeld(i)) { if (g.LsTaskWhy(i) == null) npcSheet.Task($"{nm}: {LuongSon.TASK_SAY[i]}").Gold("Nhận việc", () => g.LsTaskTake(i)); continue; }
                if (g.LsTaskClaimWhy(i) == null) npcSheet.Task($"{nm}: đã xong.").Gold("Trả việc", () => g.LsTaskClaim(i));
                else Say($"{nm}: đang làm{(i == 2 ? $" (hạ {LuongSonGen.BOSS[g.LsTaskBoss]})" : "")}.");
            }
        }

        /// <summary>Hộp Lương Sơn trong hộp phó bản chung</summary>
        void LsFrame(Game g, DungeonState d)
        {
            var v = d.Ls; if (v == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool fight = v.Phase == "fight";
            var chest = g.LsNearChest(); var sw = fight ? g.LsNearSwitch() : null;
            bool helper = fight && d.Stage == 2 && g.LsHelperWhy(0) != "Đứng gần Lỗ Tuần Nghĩa mới gọi trợ thủ được.";
            bool qi = fight && v.Qi; bool rps = fight && d.Stage == LuongSon.HIDE_RPS;
            bool show = !fight || chest != null || sw != null || helper || qi || rps;
            string startWhy = v.Phase == "wait" ? g.LsStartWhy() : null, nextWhy = v.Phase == "pass" ? g.LsNextWhy() : null, leaveWhy = g.LsLeaveWhy();
            string key = show ? $"ls:{v.Phase}:{d.Stage}:{(int)Math.Ceiling(v.PhaseLeft)}:{startWhy == null}:{nextWhy == null}:{leaveWhy == null}:{chest?.Id}:{sw?.Id}:{v.SwitchUsed}:{Math.Ceiling(v.HelperCd)}:{Math.Ceiling(v.QiCd)}:{v.RpsWin}:{v.RpsLose}:{v.KimOpened}:{v.FreeLeft}:{v.PaidUsed}:{v.Score}:{v.Rival}:{v.Kills}:{g.TklHave()}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            dunBox.Add(Lbl(LsTrackTitle(d), 18, "#ffe6a8", true));
            string txt = "";
            if (v.Phase == "wait")
            {
                txt = d.Stage == 6 ? $"Đã khiêu chiến {Fmt.Num(v.Kills)}/{LuongSon.ST6_MAX} vị hảo hán; mỗi lần tốn {Fmt.Num(LuongSon.ST6_TKL)} Thiên Kiêu Lệnh (đang có {Fmt.Num(g.TklHave())})."
                    : d.Stage == 3 && !v.HuntDone ? "Nói với Trương Thanh hay Hoa Vinh để so tài săn bắn 180 giây."
                    : $"Đội trưởng nói với NPC của ải để bắt đầu.";
                txt += $" Còn {Mmss(v.PhaseLeft)}.";
                if (startWhy == null) row.Add(UiArt.Gold(d.Stage == 3 && !v.HuntDone ? "So tài săn bắn" : d.Stage == 6 ? "Tiếp nhận khiêu chiến" : "Ta chấp nhận khiêu chiến", () => g.LsStart(), 32, 14));
                else if (startWhy != "Đứng gần NPC của ải mới nói chuyện được.") txt += " " + startWhy;
            }
            else if (v.Phase == "hunt") txt = $"Săn bắn: đội {Fmt.Num(v.Score)} điểm, đối thủ {Fmt.Num(v.Rival)} điểm. Còn {Mmss(v.PhaseLeft)}.";
            else if (fight)
            {
                txt = $"Ải còn {Mmss(v.PhaseLeft)}.";
                if (helper) for (int i = 0; i < 4; i++) { int t = i; var b = UiArt.Gold(LuongSon.HELPER_NAME[t], () => g.LsHelper(t), 32, 14); b.SetEnabled(g.LsHelperWhy(t) == null); row.Add(b); }
                if (sw != null) { var b = UiArt.Gold("Bật " + sw.Name, () => g.LsSwitch(), 32, 14); b.SetEnabled(g.LsSwitchWhy() == null); row.Add(b); }
                if (qi) { var b = UiArt.Gold("Khí Ngưng Thần Công", () => g.LsQi(), 32, 14); b.SetEnabled(g.LsQiWhy() == null); row.Add(b); }
                if (rps) { txt = $"Oẳn tù tì với Nạp Na: thắng {Fmt.Num(v.RpsWin)}, thua {Fmt.Num(v.RpsLose)}. " + txt; if (g.LsRpsWhy() == null) for (int i = 0; i < 3; i++) { int t = i; row.Add(UiArt.Gold(LuongSon.RPS_NAME[t], () => g.LsRps(t), 32, 14)); } }
            }
            else txt = (d.Stage == 6 ? "Đã khiêu chiến đủ 4 vị hảo hán." : $"Nói với Đới Tông \"{LuongSon.SAY_NEXT}\"; mở rương trước khi đi.") + $" Còn {Mmss(v.PhaseLeft)}.";
            if (chest != null)
            {
                var cid = chest.Id; var cw = g.LsChestWhy(cid);
                txt += chest.Name == "Rương Bạc" ? $" Rương Bạc: mở tốn {Fmt.Num(LuongSon.YIN_TKL)} Thiên Kiêu Lệnh." : chest.Name == "Kim Rương" ? " Kim Rương: một lá miễn phí, tối đa 8 lá trả phí (1 Thiên Kiêu Lệnh mỗi lá)." : "";
                if (cw == null) row.Add(UiArt.Gold("Mở " + chest.Name, () => g.LsChestOpen(cid), 32, 14)); else txt += " " + cw;
            }
            if (v.KimOpened)
            {
                if (g.LsFlipWhy(false) == null) row.Add(UiArt.Gold("Lật lá miễn phí", () => g.LsFlip(false), 32, 14));
                if (g.LsFlipWhy(true) == null) row.Add(UiArt.Gold("Lật lá trả phí", () => g.LsFlip(true), 32, 14));
            }
            if (nextWhy == null) row.Add(UiArt.Gold(LuongSon.SAY_NEXT, () => g.LsNext(), 32, 14));
            if (leaveWhy == null) row.Add(UiArt.Gold("Không chơi nữa, ta muốn về nhà", () => g.LsLeave(), 32, 14));
            var tl = Lbl(txt, 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            if (row.childCount > 0) dunBox.Add(row);
        }

        static string LsTrackTitle(DungeonState d) => $"{LuongSon.NAME} · {LuongSon.ModeName(d.Ls?.Mode ?? LuongSon.NORMAL)} · {LuongSon.STAGE_NAME[Math.Max(0, Math.Min(LuongSon.STAGE_NAME.Length - 1, d.Stage))]}";

        static string LsTrackText(Game g, DungeonState d)
        {
            var v = d.Ls; if (v == null) return "";
            if (v.Phase == "wait") return $"Nói với NPC của ải để bắt đầu · còn {Mmss(v.PhaseLeft)}";
            if (v.Phase == "hunt") return $"Săn bắn {v.Score} : {v.Rival} · còn {Mmss(v.PhaseLeft)}";
            if (v.Phase == "pass") return $"Mở rương, nói với Đới Tông · còn {Mmss(v.PhaseLeft)}";
            var b = d.BossId == 0 ? null : g.Mobs.Find(x => x.Id == d.BossId && x.Hp > 0);
            return (b != null ? $"{b.Name} còn {Fmt.Num(100 * b.Hp / b.St.HpMax)}% máu" : "Đang khiêu chiến") + (d.Stage == 5 ? $" · đã hạ {v.Kills}/4" : "") + $" · còn {Mmss(v.PhaseLeft)}";
        }
    }
}
