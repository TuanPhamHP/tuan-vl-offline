using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Danh vọng ba phe (Sim/Game.DanhVong.cs, docs/thiet-ke/danh-vong.md mục 4): hộp thoại Thiên Khải-Tiêu Đầu, Đạp vân-Lục Phiến Môn, Lâm Gia
    /// Thành-người giàu ở Đại Lý phủ theo menu pop_npc_talk của server (lời chào, mức hiện tại, giới thiệu, tình trạng việc ngày và việc tuần,
    /// cửa hàng). Nhận, trả việc đi qua hàng việc chung của tấm NPC (Game.Offers, Given). Chỉ đọc state, bấm nút là gọi lệnh hay mở bảng
    /// </summary>
    public sealed partial class Hud
    {
        void DvNpcBox(Game g, NpcDef n, Action<string> Say)
        {
            int f = DanhVong.FactionOfNpc(n.Id); if (f < 0) return;
            var fa = DanhVong.FACTIONS[f]; var sh = npcSheet;
            if (!g.DvOpen(f)) { Say(fa.Say); Say(DanhVong.SAY_LOCKED); }
            else
            {
                double v = g.DvPoints(f), nx = DanhVong.NextTier(v);
                Say($"{fa.Say} (Hiện tại Danh vọng {fa.Name} là {DanhVong.TierName(v)} cấp, {Fmt.Num(v)} điểm" + (double.IsNaN(nx) ? ")" : $", mức sau từ {Fmt.Num(nx)})"));
                // Tình trạng từng việc lặp như pop_get_state của server: (Được nhận), (chưa hoàn thành), (Được giao), (Ngày mai quay lại), (n/10)
                foreach (var q in DanhVong.Repeats(f))
                {
                    var m = DanhVong.Meta(q.Id); bool held = g.C.Quests.Has(q.Id), ready = held && g.QuestReady(q.Id);
                    string state = held ? (ready ? "(Được giao)" : "(chưa hoàn thành)") : null;
                    if (m.Kind == DanhVong.K_DAY) Say("Nhiệm vụ hằng ngày: " + q.Name + " " + (state ?? (g.DvDoneToday(q.Id) ? "(Ngày mai quay lại)" : "(Được nhận)")));
                    else
                    {
                        double k = g.DvWeekN(q.Id);
                        Say("Nhiệm vụ tuần hoàn hằng tuần: " + q.Name + " " + $"({Fmt.Num(Math.Min(k, DanhVong.WEEK_MAX))}/{DanhVong.WEEK_MAX})" + (state ?? (k >= DanhVong.WEEK_MAX ? "(Tuần sau quay lại)" : "(Được nhận)")));
                    }
                }
            }
            sh.Svc($"Danh vọng {fa.Name} giới thiệu", () => { npcSay = fa.Info; npcBad = false; npcRev = -1; }, "nhiem_vu");
            sh.Svc($"Cửa Hàng Danh vọng {fa.Name}", () =>
            {
                CloseNpc(); TuAoPanel.Want = TuAoPanel.T_UL; TuAoPanel.WantSec = TuAoPanel.S_DV; TuAoPanel.WantLv = -1; Panels?.Open(ThoiTrang.PANEL);
            });
            // Mật tịch vòng M3: nâng Chân Quyển lên cao cấp, siêu cấp như tiệm danh vọng 3064–3066 của server (Data/MatTichNguon.cs)
            int ff = f; sh.Svc("Nâng cấp mật tịch", () => { CloseNpc(); MatTichPanel.Scope = MatTichNguon.ScopeDv(ff); Panels?.Open(MatTichNguon.ROLE); }, "doi");
        }
    }
}
