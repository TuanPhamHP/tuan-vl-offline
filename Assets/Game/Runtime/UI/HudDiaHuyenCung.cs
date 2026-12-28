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
    /// Địa Huyền Cung (Sim/Game.DiaHuyenCung.cs): hộp thoại Vân Hi Hòa ở Phượng Tường (vào hai bản, nhiệm vụ ngày), hộp phó bản (nói với NPC của
    /// pha, rương và lật bài, về), dòng bảng theo dõi. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Hộp thoại Côn Lôn Phái Vân Hi Hòa</summary>
        void DhcNpcBox(Game g, NpcDef n, VisualElement body, Action<string> Say)
        {
            var c = g.C;
            Say(DiaHuyenCung.SAY_NPC);
            Say($"Đội từ {DiaHuyenCung.PARTY_MIN} người thuộc {DiaHuyenCung.ROUTES} lưu phái trở lên, ai cũng cấp {Fmt.Num(DiaHuyenCung.LVL_MIN)} tới {Fmt.Num(DiaHuyenCung.LVL_MAX)} và đã gia nhập môn phái. Vé Thiên Kiêu bỏ ba điện, đánh năm kẻ địch cùng lúc.");
            npcSheet.Task($"Đội có {Fmt.Num(g.Allies.Count + 1)} người, {Fmt.Num(g.YvRoutes())} lưu phái. Tinh lực {Fmt.Num(g.TinhLucNow)}/{Fmt.Num(g.TinhLucMax)}, Thiên Kiêu Lệnh {Fmt.Num(g.TklHave())}.")
                .Gold(g.Allies.Count == 0 ? "Gọi đội đủ lưu phái" : "Bổ sung đội đủ lưu phái", () => g.FormParty(Bots.PARTY_MAX - 1, DiaHuyenCung.ROLE));
            bool lvOk = c.Lvl >= DiaHuyenCung.LVL_MIN && c.Lvl <= DiaHuyenCung.LVL_MAX;
            foreach (bool tk in new[] { false, true })
            {
                bool tkl = tk;
                npcSheet.Choice(tkl ? $"Vượt ải Thiên Kiêu (đội trưởng tốn {Fmt.Num(DiaHuyenCung.TKL)} Thiên Kiêu Lệnh)" : $"Vượt ải thường (tốn {Fmt.Num(DiaHuyenCung.ENERGY)} Tinh Lực)", () =>
                {
                    var why = g.DhcWhy(tkl);
                    if (why != null) { Toast(why); return; }
                    CloseNpc(); g.EnterDhc(tkl);
                }, icon: "pho_ban", enabled: lvOk);
            }
            // Nhiệm vụ ngày: nhận, trả
            for (int ti = 0; ti < 3; ti++)
            {
                int i = ti; string nm = DiaHuyenCung.TASK_NAME[i];
                if (g.DhcTaskDone(i)) { Say($"{nm}: hôm nay đã trả."); continue; }
                if (!g.DhcTaskHeld(i)) { if (g.DhcTaskWhy(i) == null) npcSheet.Task($"{nm}: {DiaHuyenCung.TASK_SAY[i]}").Gold("Nhận việc", () => g.DhcTaskTake(i)); continue; }
                if (g.DhcTaskClaimWhy(i) == null) npcSheet.Task($"{nm}: đã xong.").Gold("Trả việc", () => g.DhcTaskClaim(i));
                else Say($"{nm}: đang làm{(i == 2 ? $" (hạ {DiaHuyenCung.Shown(DiaHuyenCung.TASK_BOSS[g.DhcTaskBoss])})" : "")}.");
            }
        }

        /// <summary>Hộp Địa Huyền Cung trong hộp phó bản chung</summary>
        void DhcFrame(Game g, DungeonState d)
        {
            var v = d.Dhc; if (v == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool fight = v.Phase == "fight" || v.Phase == "open" || v.Phase == "run";
            var chest = g.DhcNearChest();
            bool show = !fight || chest != null || v.KimOpened;
            string talkWhy = fight ? null : g.DhcTalkWhy(), leaveWhy = g.DhcLeaveWhy();
            string key = show ? $"dhc:{v.Phase}:{d.Stage}:{(int)Math.Ceiling(v.PhaseLeft)}:{talkWhy}:{leaveWhy == null}:{chest?.Id}:{v.KimOpened}:{v.FreeLeft}:{v.PaidUsed}:{v.Kills}:{v.Saved}:{g.TklHave()}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            dunBox.Add(Lbl(DhcTrackTitle(d), 18, "#ffe6a8", true));
            string txt = fight ? $"Ải còn {Mmss(v.PhaseLeft)}." : "";
            if (!fight)
            {
                string say = null;
                switch (v.Phase)
                {
                    case "prep": txt = "Đội trưởng nói với Lâu La Thám Tử để vào Tiền Điện."; say = DiaHuyenCung.SAY_S0; break;
                    case "after":
                        txt = d.Stage == 1 ? "Nói với Nga My Liễu Hiên để vào Trung Điện; mở rương trước khi đi." : $"Đã cứu {Fmt.Num(v.Saved)} nhân sĩ. Nói với Liễu Hiên hay đi qua lối bẫy để vào Hậu Điện.";
                        say = d.Stage == 1 ? DiaHuyenCung.SAY_S1 : "Đi thôi"; break;
                    case "talk": txt = "Cung Chủ Địa Huyền Cung đang nói chuyện."; say = DiaHuyenCung.SAY_S3; break;
                    case "wait":
                        txt = $"Đã truy {Fmt.Num(v.Kills)}/{DiaHuyenCung.XX_MAX} kẻ chủ mưu; mỗi lần tốn {Fmt.Num(DiaHuyenCung.XX_TKL)} Thiên Kiêu Lệnh (đang có {Fmt.Num(g.TklHave())}).";
                        say = DiaHuyenCung.SAY_XX; break;
                    case "end": txt = "Đã truy đủ bốn kẻ chủ mưu."; break;
                }
                txt += $" Còn {Mmss(v.PhaseLeft)}.";
                if (say != null && talkWhy == null) row.Add(UiArt.Gold(say, () => g.DhcTalk(), 32, 14));
                else if (say != null && talkWhy != "Đứng gần NPC mới nói chuyện được.") txt += " " + talkWhy;
            }
            if (chest != null)
            {
                var cid = chest.Id; var cw = g.DhcChestWhy(cid);
                txt += chest.Name == "Rương Bạc" ? $" Rương Bạc: mở tốn {Fmt.Num(DiaHuyenCung.YIN_TKL)} Thiên Kiêu Lệnh." : chest.Name == "Kim Rương" ? $" Kim Rương: một lá miễn phí, tối đa 8 lá trả phí ({Fmt.Num(DiaHuyenCung.PAID_TKL)} Thiên Kiêu Lệnh mỗi lá)."
                    : chest.Name == DiaHuyenCung.JINGLI_NAME ? $" {DiaHuyenCung.JINGLI_NAME}: mở tốn {Fmt.Num(DiaHuyenCung.JINGLI_ENERGY)} Tinh Lực (đang có {Fmt.Num(g.TinhLucNow)})." : "";

                if (cw == null) row.Add(UiArt.Gold("Mở " + chest.Name, () => g.DhcChestOpen(cid), 32, 14)); else txt += " " + cw;
            }
            if (v.KimOpened)
            {
                if (g.DhcFlipWhy(false) == null) row.Add(UiArt.Gold("Lật lá miễn phí", () => g.DhcFlip(false), 32, 14));
                if (g.DhcFlipWhy(true) == null) row.Add(UiArt.Gold("Lật lá trả phí", () => g.DhcFlip(true), 32, 14));
            }
            if (leaveWhy == null) row.Add(UiArt.Gold("Hôm nay đến đây", () => g.DhcLeave(), 32, 14));
            var tl = Lbl(txt, 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            if (row.childCount > 0) dunBox.Add(row);
        }

        static string DhcTrackTitle(DungeonState d) => $"{DiaHuyenCung.NAME} · {DiaHuyenCung.ModeName(d.Dhc?.Mode ?? DiaHuyenCung.NORMAL)} · {DiaHuyenCung.STAGE_NAME[Math.Max(0, Math.Min(DiaHuyenCung.STAGE_NAME.Length - 1, d.Stage))]}";

        static string DhcTrackText(Game g, DungeonState d)
        {
            var v = d.Dhc; if (v == null) return "";
            switch (v.Phase)
            {
                case "prep": return $"Nói với Lâu La Thám Tử · còn {Mmss(v.PhaseLeft)}";
                case "run": return "Lâu La Thám Tử bỏ chạy…";
                case "open": return "Thiên Âm Thầy Mo sắp xuất hiện";
                case "after": return $"Mở rương, nói với Liễu Hiên · còn {Mmss(v.PhaseLeft)}";
                case "talk": return $"Cung Chủ đang nói chuyện · còn {Mmss(v.PhaseLeft)}";
                case "wait": return $"Truy kẻ chủ mưu {v.Kills}/{DiaHuyenCung.XX_MAX} · còn {Mmss(v.PhaseLeft)}";
                case "end": return $"Rời phó bản sau {Mmss(v.PhaseLeft)}";
            }
            var b = d.BossId == 0 ? null : g.Mobs.Find(x => x.Id == d.BossId && x.Hp > 0);
            string extra = d.Stage == 2 ? $" · cứu {v.Saved}, chết {v.Died}" : d.Stage == DiaHuyenCung.ST_X ? $" · đã hạ {v.Kills}/5" : "";
            return (b != null ? $"{b.Name} còn {Fmt.Num(100 * b.Hp / b.St.HpMax)}% máu" : "Đang chiến đấu") + extra + $" · còn {Mmss(v.PhaseLeft)}";
        }
    }
}
