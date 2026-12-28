using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Chuỗi nhiệm vụ Hỏa Phụng và Vạn Linh Đài (Sim/Game.HoaPhung.cs): phần nhận, trả việc trong hộp thoại Hỏa Phụng Tử, Đệ Tử Côn Lôn, Yêu Hồ; vào
    /// Vạn Linh Đài ở Yêu Hồ; dòng bảng theo dõi. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Phần chuỗi Hỏa Phụng trong hộp thoại NPC vai role: lời giao và nút nhận bước kế, tiến độ, lời trả và nút trả, nút bỏ qua bằng Thiên Kiêu Lệnh</summary>
        void HpChainBox(Game g, string role, Action<string> Say, Action<string> Why)
        {
            var held = HoaPhung.Step(g.HpHeld);
            if (held != null)
            {
                bool here = held.To == role;
                if (!here && held.Giver != role) return;
                if (here && g.HpClaimWhy(role) == null)
                {
                    foreach (var l in held.Done) Say(g.HpLine(l));
                    npcSheet.Task($"{held.Name}: đã xong.").Gold("Trả việc", () => g.HpClaim(role));
                }
                else
                {
                    Say($"{held.Name}: {held.Hint} ({g.HpProgress()}).");
                    if (here && held.Gold > 0 && g.HpMet()) Why(g.HpClaimWhy(role));
                }
                if (here && held.Skip > 0)
                {
                    var sw = g.HpSkipWhy();
                    if (sw == null) npcSheet.Task($"Nộp {Fmt.Num(held.Skip)} Thiên Kiêu Lệnh để coi như xong {held.Name}.").Gold("Bỏ qua", () => g.HpSkip());
                }
                return;
            }
            var next = HoaPhung.Step(g.HpNext);
            if (next == null || next.Giver != role) return;
            var why = g.HpTakeWhy(role);
            if (why != null) { if (next.Id == HoaPhung.FIRST) Why(why); return; }
            foreach (var l in next.Get) Say(g.HpLine(l));
            npcSheet.Task($"Nhiệm vụ Hỏa Phụng: {next.Name}. {next.Hint}.").Gold("Nhận việc", () => g.HpTake(role));
        }

        /// <summary>Yêu Hồ ở Côn Lôn: lời dẫn, vào Vạn Linh Đài (đội trưởng nộp 1 Thiên Kiêu Lệnh cho mỗi người)</summary>
        void HpYhBox(Game g, Action<string> Say, Action<string> Why)
        {
            Say(HoaPhung.SAY_YH);
            double need = HoaPhung.VLD_TKL * (g.Allies.Count + 1);
            npcSheet.Choice($"Vào Vạn Linh Đài (nộp {Fmt.Num(need)} Thiên Kiêu Lệnh, đang có {Fmt.Num(g.TklHave())})", () =>
            {
                var why = g.VldWhy();
                if (why != null) { Toast(why); return; }
                CloseNpc(); g.EnterVld();
            }, icon: "pho_ban", enabled: g.VldWhy() == null);
        }

        /// <summary>Dòng bảng theo dõi của bước đang làm; null khi không làm bước nào</summary>
        static string HpTrackTitle(Game g) { var s = HoaPhung.Step(g.HpHeld); return s == null ? null : $"Hỏa Phụng · {s.Name}"; }
        static string HpTrackText(Game g)
        {
            var s = HoaPhung.Step(g.HpHeld); if (s == null) return "";
            if (g.HpMet()) return $"Đã xong, về gặp {(s.To == HoaPhung.R_DTCL ? "Đệ Tử Côn Lôn" : s.To == HoaPhung.R_YH ? "Yêu Hồ ở Côn Lôn" : "Hỏa Phụng Tử ở Tuyền Châu")}";
            return $"{s.Hint} · {g.HpProgress()}";
        }
    }
}
