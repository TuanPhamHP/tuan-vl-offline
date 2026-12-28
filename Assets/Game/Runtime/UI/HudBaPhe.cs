using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thế Lực Ba Phe (Sim/Game.BaPhe.cs, docs/thiet-ke/the-luc-ba-phe.md mục 6): hộp thoại Đoạn Hòa Huyền, Cát Khâm Xích Ba, Lý Kế Tinh ở Đại Lý phủ
    /// theo menu dhx_npc.lua (lời chào, gia nhập, rời, nhận thưởng danh vọng) cộng Tiệm Danh Vọng của thế lực đó; phần chuỗi gtask 313–317 ở Bách Hiểu
    /// Sinh và ba NPC chuỗi; dòng bảng theo dõi. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        void BpNpcBox(Game g, NpcDef n, Action<string> Say, Action<string> Why)
        {
            int f = BaPhe.CampOfNpc(n.Id); if (f < 0) return;
            var ca = BaPhe.CAMPS[f]; var sh = npcSheet; int camp = g.BpCamp;
            if (camp != 0 && camp != f + 1) { Say(BaPhe.SAY_OTHER); return; }
            Say(ca.Say);
            double v = g.BpPoints(f), nx = BaPhe.NextTier(v);
            Say($"Danh vọng thế lực {ca.PopName}: {BaPhe.TierName(v)}, {Fmt.Num(v)} điểm" + (double.IsNaN(nx) ? "." : $", mức sau từ {Fmt.Num(nx)}."));
            int ff = f;
            if (camp == 0)
            {
                var jw = g.BpJoinWhy(f);
                sh.Choice("Ta muốn gia nhập " + ca.Land, () => { if (!g.BpJoin(ff)) { npcSay = g.BpJoinWhy(ff); npcBad = true; npcRev = -1; } }, why: jw, icon: "theo");
            }
            else
            {
                // Nhận phần thưởng danh vọng: mỗi mốc một lần (shengwang_award.lua)
                Say(BaPhe.SAY_AWARD);
                for (int i = 0; i < BaPhe.AWARDS.Length; i++)
                {
                    if (g.BpAwarded(i)) continue; int ii = i; var aw = g.BpAwardWhy(i);
                    sh.Choice("Nhận thưởng " + BaPhe.TIER_NAMES[i + 1], () => { if (!g.BpAward(ii)) { npcSay = g.BpAwardWhy(ii); npcBad = true; npcRev = -1; } },
                        sub: $"Từ {Fmt.Num(BaPhe.TIERS[i + 1])} danh vọng thế lực.", why: aw);
                }
                double wait = g.BpLeaveWait;
                sh.Choice("Ta muốn rời khỏi " + ca.Land, () => { if (!g.BpLeave()) { npcSay = g.BpLeaveWhy(); npcBad = true; npcRev = -1; } },
                    sub: BaPhe.SAY_LEAVE, why: g.BpLeaveWhy(), icon: "thoat");
            }
            // Tiệm Danh Vọng của thế lực này: đổi được khi đủ danh vọng thế lực đó (LimitTaskValue), không cần đang ở thế lực
            Say(ca.ShopName + ":");
            var ws = BaPhe.Wares(f);
            for (int i = 0; i < ws.Length; i++)
            {
                var w = ws[i]; int ii = i; string name = w.Mount != null ? "Thú cưỡi " + Mounts.Get(w.Mount)?.Name : ItemLooks.Goods(w.Id)?.Name;
                string cost = string.Join(", ", Array.ConvertAll(w.Cost, x => Fmt.Num(x.N) + " " + (ItemLooks.Goods(x.Id)?.Name ?? x.Id)));
                var pic = w.Id != null ? ItemArt.Goods(w.Id, true) : null;
                sh.Choice("Đổi " + name, () => { if (!g.BpBuy(ff, ii, 1)) { npcSay = g.BpBuyWhy(ff, ii, 1); npcBad = true; npcRev = -1; } },
                    sub: $"{BaPhe.TierName(w.Pop)} có thể đổi. Trả {cost}.", why: g.BpBuyWhy(ff, ii, 1), pic: pic, icon: "doi");
                if (w.Id != null && g.BpBuyWhy(ff, ii, 10) == null)
                    sh.Choice("Đổi 10 " + name, () => { if (!g.BpBuy(ff, ii, 10)) { npcSay = g.BpBuyWhy(ff, ii, 10); npcBad = true; npcRev = -1; } }, pic: pic, icon: "doi");
            }
        }

        /// <summary>Phần chuỗi 313–317 trong hộp thoại NPC vai role: lời giao và nút nhận bước kế, tiến độ, lời trả và nút trả, nút bỏ qua bằng Thiên Môn Kim Lệnh</summary>
        void BpChainBox(Game g, string role, Action<string> Say, Action<string> Why)
        {
            var held = BaPhe.Step(g.BpHeld);
            if (held != null)
            {
                bool here = held.To == role;
                if (!here && held.Giver != role) return;
                if (here && g.BpClaimWhy(role) == null)
                {
                    foreach (var l in held.Done) Say(g.HpLine(l));
                    npcSheet.Task($"{held.Name}: đã xong.").Gold("Trả việc", () => g.BpClaim(role));
                }
                else Say($"{held.Name}: {held.Hint} ({g.BpProgress()}).");
                if (here && held.Skip > 0 && g.BpSkipWhy() == null)
                    npcSheet.Task($"Nộp {Fmt.Num(held.Skip)} Thiên Môn Kim Lệnh để coi như xong {held.Name}.").Gold("Bỏ qua", () => g.BpSkip());
                return;
            }
            var next = BaPhe.Step(g.BpNext);
            if (next == null || next.Giver != role) return;
            var why = g.BpTakeWhy(role);
            if (why != null) { if (next.Id == BaPhe.FIRST && g.C.Rebirth >= 5) Why(why); return; }
            foreach (var l in next.Get) Say(g.HpLine(l));
            npcSheet.Task($"Thế Lực Ba Phe: {next.Name}. {next.Hint}.").Gold("Nhận việc", () => g.BpTake(role));
        }

        /// <summary>Dòng bảng theo dõi của bước đang làm; null khi không làm bước nào</summary>
        static string BpTrackTitle(Game g) { var s = BaPhe.Step(g.BpHeld); return s == null ? null : $"Thế Lực Ba Phe · {s.Name}"; }
        static string BpTrackText(Game g)
        {
            var s = BaPhe.Step(g.BpHeld); if (s == null) return "";
            if (g.BpMet()) return $"Đã xong, về gặp {BaPhe.RoleName(s.To)} ở Đại Lý phủ";
            return $"{s.Hint} · {g.BpProgress()}";
        }
    }
}
