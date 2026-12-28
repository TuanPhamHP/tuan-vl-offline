using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Thái Hư Huyễn Cảnh, trang sức Thái Hư (Sim/Game.ThaiHu.cs): các dòng của Thần Du Chân Nhân (vào cảnh, đổi Bát Quái bài, đổi bộ tám bài, thưởng
    /// 6 lượt, nhận việc trang sức), của Mạc Tam (luyện tinh kim, Thiết chùy, nâng trang sức), hộp phó bản và dòng bảng theo dõi. Chỉ đọc state, bấm
    /// nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Các dòng Thái Hư trong hộp thoại Thần Du Chân Nhân (gọi từ hộp thoại của hệ Bát Quái)</summary>
        void ThuNpcRows(Game g, NpcDef n, Action<string> Say)
        {
            var c = g.C;
            Say("Bần đạo phụng mệnh Cửu Thiên Huyền Nữ đến nhân gian độ hóa mọi người đến Thái Hư Huyễn Cảnh.");
            if (n.Id == ThaiHu.NPC_IN)
            {
                string fee = g.ThuNextIsFirst ? $"{Fmt.Num(ThaiHu.FIRST_VANG)} vàng" : $"{Fmt.Num(ThaiHu.NEXT_LST)} linh thạch";
                Say($"Ai trong đội cũng từ cấp {Fmt.Num(ThaiHu.LVL)}. Hôm nay đã vào {Fmt.Num(g.ThuToday)}/{ThaiHu.DAY_MAX} lần; lượt đầu {Fmt.Num(ThaiHu.FIRST_VANG)} vàng, lượt sau {Fmt.Num(ThaiHu.NEXT_LST)} linh thạch. Đội có {Fmt.Num(g.YvRoutes())} lưu phái thì thấy chừng ấy ảo giác.");
                npcSheet.Choice($"Xin chân nhân đưa vào Thái Hư Huyễn Cảnh ({fee})", () =>
                {
                    var why = g.ThuWhy();
                    if (why != null) { Toast(why); return; }
                    CloseNpc(); g.EnterThu();
                }, icon: "pho_ban", enabled: c.Lvl >= ThaiHu.LVL);
            }
            else Say("Các hạ chỉ có thể vào Thái Hư Huyễn Cảnh từ Tuyền Châu.");
            if (g.ThuMaxWhy() == null) npcSheet.Task(null).Gold($"Nhận thưởng hoàn thành {ThaiHu.DAY_MAX} lần Thái Hư Huyễn Cảnh", () => { g.ThuMax(); npcRev = -1; });
            // Đổi từng Bát Quái bài (tPai): chỉ hiện bài đang có
            foreach (var x in ThaiHu.PAI)
            {
                int p = x.P; if (g.ThuVongHave(p) < 1) continue;
                npcSheet.Choice($"Dùng 1 Bát Quái bài - {ThaiHu.GuaName(p)} {x.Say} ({Fmt.Num(g.ThuPaiUsed(p))}/{x.Max} hôm nay)", () => { if (!g.ThuPai(p)) Toast(g.ThuPaiWhy(p) ?? "Chưa đổi được."); npcRev = -1; },
                    why: g.ThuPaiWhy(p), pic: ItemArt.Goods(ThaiHu.VongOfP(p), true), q: 3);
            }
            if (g.ThuHasSet())
            {
                Say("Ngươi đã có một bộ Thái Hư Bát Quái bài, có thể đổi một món trang sức Thái Hư hoặc đổi phần thưởng, mỗi loại một lần mỗi ngày.");
                for (int k = 0; k < ThaiHu.JWL.Length; k++)
                {
                    int i = k; var t = Jx2Items.Get(ThaiHu.JWL[i]); if (t == null) continue;
                    npcSheet.Choice($"Đổi {t.Name} ({ThaiHu.JWL_NOTE[i]})", () => { if (!g.ThuSetJewel(i)) Toast(g.ThuSetWhy(true) ?? "Chưa đổi được."); npcRev = -1; }, why: g.ThuSetWhy(true));
                }
                npcSheet.Choice("Dùng một bộ Thái Hư Bát Quái bài đổi phần thưởng", () => { if (!g.ThuSetReward()) Toast(g.ThuSetWhy(false) ?? "Chưa đổi được."); npcRev = -1; }, why: g.ThuSetWhy(false));
            }
            if (g.ThuJwlStartWhy() == null) npcSheet.Task("Trang sức Thái Hư mà ngươi mang đến công hiệu chưa cao.").Gold("Ta muốn tăng cấp Trang sức Thái Hư", () => { g.ThuJwlStart(); npcRev = -1; });
            else if (g.ThuTsk != 0) Say("Về Trang sức Thái Hư, nên đến Tương Dương tìm Mạc Tam hỏi.");
        }

        /// <summary>Các dòng trang sức Thái Hư trong hộp thoại Mạc Tam (Tương Dương)</summary>
        void ThuMoRows(Game g, Action<string> Say)
        {
            int st = g.ThuTsk; if (st == 0) return;
            if (st == 1) { npcSheet.Task("Muốn tăng cấp Trang sức Thái Hư ư? Để ta xem.").Gold("Ta cần tăng cấp trang sức Thái Hư", () => { g.ThuMoTalk(); npcRev = -1; }); return; }
            bool tk3 = g.ThuHaveGoods(ThaiHu.TK3), ky = g.ThuHaveGoods(ThaiHu.KY_KIM);
            if (!tk3)
            {
                Say($"Luyện Cường hóa tinh kim một lần (thành công 100%): 1 Tinh luyện Băng Thạch, {Fmt.Num(ThaiHu.ONE_VANG)} vàng, {Fmt.Num(ThaiHu.ONE_TT)} Thiên thạch nộp dần (đã nộp {Fmt.Num(g.ThuTtNop)}). Hoặc ba lần, mỗi lần {Fmt.Num(ThaiHu.STEP_VANG)} vàng và {Fmt.Num(ThaiHu.STEP_TT)} Thiên thạch, có thể thất bại.");
                if (g.ThuNopWhy() == null) npcSheet.Task(null).Gold("Ta có mang theo Thiên thạch đây!", () => { g.ThuNop(); npcRev = -1; });
                string[] nm = { "Ta muốn luyện Cường hóa tinh kim một lần (thành công 100%)", "Ta muốn dùng Tinh luyện Băng Thạch luyện thành Cường hóa tinh kim sơ cấp (50%)", "Ta muốn dùng Cường hóa tinh kim sơ cấp luyện thành trung cấp (30%)", "Ta muốn dùng Cường hóa tinh kim trung cấp luyện thành Cường hóa tinh kim (20%)" };
                for (int k = 0; k < 4; k++) { int s = k; npcSheet.Choice(nm[s], () => { if (!g.ThuRefine(s)) Toast(g.ThuRefineWhy(s) ?? "Chưa luyện được."); npcRev = -1; }, why: g.ThuRefineWhy(s)); }
                var bw = g.ThuBangWhy();
                npcSheet.Choice($"Đổi Tinh luyện Băng Thạch ({Fmt.Num(ThaiHu.BANG_CL)} Cổ Linh Thạch)", () => { if (!g.ThuBang()) Toast(g.ThuBangWhy() ?? "Chưa đổi được."); npcRev = -1; }, why: bw, pic: ItemArt.Goods(ThaiHu.BANG, true), q: 2);
                return;
            }
            if (!ky)
            {
                Say($"Mỗi tối từ {ThaiHu.LUU_HOUR} giờ Thợ rèn Lưu đều đi qua Linh Bảo Sơn. Dùng Thiết chùy ở đó trước {ThaiHu.LUU_HOUR} giờ để dụ lão, đoạt Kỳ Kim mang về đây.");
                if (g.ThuChuyWhy() == null) npcSheet.Task(null).Gold("Ta muốn nhận Thiết chùy", () => { g.ThuChuy(); npcRev = -1; });
                return;
            }
            Say("Kỳ Kim đã mang đến rồi, bắt đầu luyện thôi. Ngươi chọn loại Trang sức Thái Hư nào?");
            for (int k = 0; k < ThaiHu.JWL.Length; k++)
            {
                int i = k; var t = Jx2Items.Get(ThaiHu.JWL[i]); if (t == null) continue;
                var w = g.ThuUpWhy(i); if (w != null && w.StartsWith("Ngươi không mang theo", StringComparison.Ordinal)) continue;
                npcSheet.Choice($"Ta muốn thí luyện {t.Name}", () => { if (!g.ThuUp(i)) Toast(g.ThuUpWhy(i) ?? "Chưa luyện được."); npcRev = -1; }, why: w);
            }
        }

        /// <summary>Hộp Thái Hư trong hộp phó bản chung: chờ ảo giác kế, đã xong; nút rời cảnh</summary>
        void ThuFrame(Game g, DungeonState d)
        {
            var v = d.Thu; if (v == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool show = !v.Up;
            int left = (int)Math.Ceiling((v.Done ? v.EndStep : v.NextStep) * ThaiHu.STEP - v.Steps * ThaiHu.STEP - v.StepT);
            string key = show ? $"thu:{v.Ring}:{v.Done}:{left}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            dunBox.Add(Lbl(ThuTrackTitle(d), 18, "#ffe6a8", true));
            string txt = v.Done ? $"Đội ngũ đã trải qua ảo giác thành công! Về thành sau {Mmss(Math.Max(0, left))}." : $"Ảo giác thứ {v.Ring + 1}/{v.Rings} xuất hiện sau {Mmss(Math.Max(0, left))}, xin chuẩn bị thật tốt!";
            var tl = Lbl(txt, 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            row.Add(UiArt.Gold("Rời Thái Hư Huyễn Cảnh", () => g.ThuLeave(), 32, 14)); dunBox.Add(row);
        }

        static string ThuTrackTitle(DungeonState d) => $"{ThaiHu.NAME} · {ThaiHu.ZONE[Math.Max(0, Math.Min(3, d.Thu?.Zone ?? 0))]}";

        static string ThuTrackText(Game g, DungeonState d)
        {
            var v = d.Thu; if (v == null) return "";
            string tail = $" · Đa Mật quả còn {Mmss(Math.Max(0, (ThaiHu.MAX_STEPS - v.Steps) * ThaiHu.STEP - v.StepT))}";
            if (v.Done) return "Đã trải qua mọi ảo giác" + tail;
            if (v.Up) return $"Ảo giác {v.Ring}/{v.Rings}: còn {Fmt.Num(v.Ids.FindAll(id => g.Mobs.Exists(m => m.Id == id && m.Hp > 0)).Count)} quái{(v.Type == 2 ? " (đợt tu vi)" : "")}" + tail;
            return $"Chờ ảo giác {v.Ring + 1}/{v.Rings}" + tail;
        }
    }
}
