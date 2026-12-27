using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hoạt động thế lực ngoài thành (Sim/Game.BaPheHd.cs, docs/thiet-ke/the-luc-ba-phe.md mục 10): hộp thoại người giao Trí Đoạt Kinh Thư, Người
    /// Truyền Đạo, người phát thưởng độ cống hiến ở ba bản đồ thế lực; nút tách Linh Đồ ở Chủ tiệm vũ khí; dòng bảng theo dõi. Chỉ đọc state, bấm
    /// nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Người giao Trí Đoạt Kinh Thư (dqh_npc.lua): khác thế lực thì chỉ chào; nhận, trả, hủy, bỏ qua bằng Thiên Kiêu Lệnh, giới thiệu</summary>
        void BpKtBox(Game g, NpcDef n, Action<string> Say, Action<string> Why)
        {
            int f = BaPheHd.CampOfMap(n.Map); var sh = npcSheet;
            if (f < 0 || g.BpCamp != f + 1) { Say(BaPheHd.KT_OTHER); return; }
            Say(BaPheHd.KT_INTRO[f]);
            if (g.KtHeld)
            {
                Say(BaPheHd.KtAsk(g.KtTo) + " (" + g.KtProgress() + ")");
                sh.Choice("Hoàn thành nhiệm vụ [Trí đoạt kinh thư]", () => { if (!g.KtClaim()) { npcSay = g.KtClaimWhy(); npcBad = true; npcRev = -1; } }, why: g.KtClaimWhy(), icon: "doi");
                sh.Choice("Hủy bỏ nhiệm vụ [Trí đoạt kinh thư]", () => { if (!g.KtCancel()) { npcSay = g.KtCancelWhy(); npcBad = true; npcRev = -1; } else { npcSay = BaPheHd.KT_CANCELED; npcBad = false; npcRev = -1; } },
                    sub: "Kim Cang Kinh đang có bị thu lại, tinh lực đã tiêu không hoàn lại.", why: g.KtCancelWhy());
            }
            else
            {
                sh.Choice($"Nhận nhiệm vụ [Trí đoạt kinh thư] (tiêu hao {Fmt.Num(BaPheHd.KT_ENERGY)} điểm tinh lực)", () => { if (!g.KtTake()) { npcSay = g.KtTakeWhy(); npcBad = true; npcRev = -1; } },
                    sub: $"Tinh lực {Fmt.Num(g.TinhLucNow)}/{Fmt.Num(g.TinhLucMax)}.", why: g.KtTakeWhy(), icon: "vao");
                sh.Choice($"Bỏ qua nhiệm vụ [Trí đoạt kinh thư] ({Fmt.Num(BaPheHd.KT_SKIP_TKL)} Thiên Kiêu Lệnh, {Fmt.Num(BaPheHd.KT_ENERGY)} tinh lực)", () => { if (!g.KtSkip()) { npcSay = g.KtSkipWhy(); npcBad = true; npcRev = -1; } },
                    sub: "Hoàn thành ngay và nhận thưởng như khi hỏi nhầm hai lần.", why: g.KtSkipWhy(), pic: ItemArt.Goods(ThuongHai.TKL, true));
            }
            Say(BaPheHd.KT_HELP);
        }

        /// <summary>Người Truyền Đạo (cdz_npc.lua): lời chào hay lời nhắc; được hỏi thì có nút đoạt kinh thư, trả lời của NPC hiện ở dòng kết quả</summary>
        void BpTdBox(Game g, NpcDef n, Action<string> Say, Action<string> Why)
        {
            var say = g.KtTdSay(n.Id);
            if (say != null) { Say(say); return; }
            var id = n.Id;
            npcSheet.Task("Trong chín Người Truyền Đạo có ba người giữ Kim Cang Kinh. Hỏi nhầm người thì mất nửa sinh lực và quân sĩ kéo tới.")
                .Gold("Đoạt kinh thư", () => { var r = g.KtSteal(id); npcSay = r ?? g.KtStealWhy(id); npcBad = r == null; npcRev = -1; });
            Say(g.KtProgress() + ".");
        }

        /// <summary>Người phát thưởng độ cống hiến (dhf_npc.lua): khác thế lực thì chỉ chào; độ cống hiến tuần này, nút nhận thưởng tuần, giới thiệu</summary>
        void BpGxBox(Game g, NpcDef n, Action<string> Say, Action<string> Why)
        {
            int f = BaPheHd.CampOfMap(n.Map);
            if (f < 0 || g.BpCamp != f + 1) { Say(BaPheHd.KT_OTHER); return; }
            Say(BaPheHd.GX_SAY[f] + " Độ cống hiến hiện tại: " + Fmt.Num(g.BpGxd) + ".");
            var t = new List<string>();
            for (int i = 0; i < BaPheHd.GX_TIERS.Length; i++) t.Add(Fmt.Num(BaPheHd.GX_TIERS[i]));
            npcSheet.Choice("Nhận phần thưởng độ cống hiến (mỗi tuần chỉ được nhận 1 lần)", () => { if (!g.BpGxdAward()) { npcSay = g.BpGxdAwardWhy(); npcBad = true; npcRev = -1; } },
                sub: "Thưởng theo mức cao nhất đạt được: " + string.Join(", ", t) + " điểm.", why: g.BpGxdAwardWhy(), icon: "doi");
            Say(BaPheHd.GX_HELP);
        }

        /// <summary>Chủ tiệm vũ khí: mỗi món Linh Đồ trong hành trang một nút tách lấy Linh Thiết (equip_recycle.txt, không hỏi lại)</summary>
        void LdSmithBox(Game g)
        {
            foreach (var it in new List<Item>(g.C.Bag))
            {
                if (!BaPheHd.LdOk(it)) continue; var item = it;
                npcSheet.Choice($"Tách {Items.ItemName(it)} lấy {Fmt.Num(BaPheHd.LD_BACK)} Linh Thiết", () => { if (!g.LdRecycle(item)) { npcSay = g.LdRecycleWhy(item); npcBad = true; npcRev = -1; } },
                    sub: "Trang bị bị tiêu hủy, không tốn tiền.", why: g.LdRecycleWhy(it), pic: ItemArt.Of(it, true), q: it.Q);
            }
        }

        /// <summary>NPC mà dòng theo dõi Trí Đoạt Kinh Thư dẫn tới: đủ sách thì người giao việc, chưa đủ thì Người Truyền Đạo chưa hỏi đầu tiên ở bản đồ đích</summary>
        static string KtTrackNpc(Game g)
        {
            if (!g.KtHeld) return null; int f = g.BpCamp - 1;
            if (g.KtBooks >= BaPheHd.KT_BOOKS) return f >= 0 ? BaPheHd.KtGiverId(f) : null;
            for (int i = 1; i <= BaPheHd.KT_N; i++) if (!g.KtAsked(i)) return BaPheHd.TdId(g.KtTo, i);
            return null;
        }
        /// <summary>Dòng bảng theo dõi của Quân Đoàn khi đang đứng; null khi không có hay chưa vào thế lực</summary>
        static string QdTrackTitle(Game g) => g.Qd != null && g.Qd.Status == "live" && g.BpCamp > 0 ? "Thế Lực Ba Phe · Quân Đoàn ở " + BaPheHd.MAP_NAMES[g.Qd.F] : null;
        static string QdTrackText(Game g)
        {
            var q = g.Qd; double left = g.QdLeft; string t = $"{(int)left / 60}:{(int)left % 60:00}";
            return g.BpCamp == q.F + 1 ? $"Giữ {BaPheHd.QD_LEAD_NAME[q.F]} tới khi tan để nhận thưởng · còn {t}" : $"Hạ {BaPheHd.QD_LEAD_NAME[q.F]} để nhận thưởng · còn {t}";
        }
        /// <summary>Dòng bảng theo dõi của Trí Đoạt Kinh Thư; null khi không làm</summary>
        static string KtTrackTitle(Game g) => g.KtHeld ? "Thế Lực Ba Phe · Trí Đoạt Kinh Thư" : null;
        static string KtTrackText(Game g)
        {
            if (!g.KtHeld) return "";
            int f = g.BpCamp - 1;
            if (g.KtBooks >= BaPheHd.KT_BOOKS && f >= 0) return $"Đã đủ, về gặp {BaPheHd.KT_GIVER[f]} ở {BaPheHd.MAP_NAMES[f]}";
            return g.KtProgress();
        }
    }
}
