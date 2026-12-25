using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Kiếm Đãng Yến Vân trên HUD (vòng A4, docs/thiet-ke/kiem-dang-yen-van.md): hộp chọn nửa trên màn hình (dùng chung hộp của Tàng Kiếm,
    /// HudDungeon.cs) lúc chuẩn bị (nút Mở ải khi đứng gần NPC dẫn đường), lúc đứng ở khu chết (nút Quay lại trận, 2 Thiên Kiêu Lệnh), lúc qua ải
    /// (giây tới ải kế); lúc đang chiến đấu thì chỉ hiện hộp khi có vật bấm cần thiết ở gần (Hắc Quan, Bát Vân Kiếm, Kim Bài, hoa hồng: vòng
    /// A6 tới A10) hay đang nối Hắc Quan, dòng bảng theo dõi ghi máu boss và giờ còn lại. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        static string Mmss(double s) { int t = Math.Max(0, (int)Math.Ceiling(s)); return $"{t / 60}:{t % 60:00}"; }

        void YvFrame(Game g, DungeonState d)
        {
            var y = d.Yv; if (y == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool death = y.Phase == "fight" && y.InDeath && !g.Dead;
            // Vật bấm cần thiết ở gần (YvWantProp chọn theo thứ tự Kim Bài, Hắc Quan, kiếm, hoa)
            var prop = y.Phase == "fight" && !death ? g.YvWantProp() : null; bool chan = y.Phase == "fight" && g.YvChanneling;
            if (prop != null && g.YvUseWhy(prop.Id) != null) prop = null;
            bool show = y.Phase == "prep" || y.Phase == "flip" || death || prop != null || chan;
            string openWhy = y.Phase == "prep" ? g.YvOpenWhy() : null, backWhy = death ? g.YvBackWhy() : null;
            string key = show ? (prop != null || chan ? $"yv:vat:{prop?.Id}:{chan}" : $"yv:{y.Phase}:{d.Stage}:{(int)Math.Ceiling(y.PhaseLeft)}:{openWhy == null}:{backWhy == null}:{g.TklHave()}") : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            if (prop != null || chan)
            {
                // Hộp nhỏ giữa trận: một nút bấm vật, hay dòng đang nối Hắc Quan
                if (chan) { dunBox.Add(Lbl("Đang nối Hắc Quan, đứng yên…", 15, "#9ad0ff", true)); return; }
                var pid = prop.Id; var prow = new VisualElement(); prow.style.flexDirection = FlexDirection.Row; prow.style.justifyContent = Justify.Center;
                prow.Add(UiArt.Gold(g.YvPropKind(pid) == "hacquan" ? "Nối Hắc Quan" : $"Lấy {prop.Name}", () => g.YvUse(pid), 32, 14));
                dunBox.Add(prow); return;
            }
            dunBox.Add(Lbl($"{YenVan.NAME} · bản {YenVan.ModeName(y.Mode, y.Copy)} · ải {d.Stage} {YenVan.STAGE_NAME[d.Stage]}", 18, "#ffe6a8", true));
            string txt;
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            if (y.Phase == "prep")
            {
                string guide = YenVan.NPC[YenVan.GUIDE[d.Stage]];
                txt = (y.Fails > 0 ? $"Vượt ải thất bại {Fmt.Num(y.Fails)} lần, đánh lại không mất lượt. " : "") + $"Đội trưởng nói chuyện với {guide} để mở ải. Còn {Mmss(y.PhaseLeft)}, quá giờ thì phó bản đóng lại.";
                if (openWhy == null) row.Add(UiArt.Gold($"Mở ải {d.Stage}", () => g.YvOpen(), 32, 14));
                else txt += " " + openWhy;
            }
            else if (death)
            {
                txt = $"Đang ở khu chết. Quay lại trận tốn {Fmt.Num(YenVan.BACK_COST)} Thiên Kiêu Lệnh (đang có {Fmt.Num(g.TklHave())}); không thì chờ đội vượt ải hay thua rồi cả đội về khu ải. Ải còn {Mmss(y.PhaseLeft)}.";
                if (backWhy == null) row.Add(UiArt.Gold("Quay lại trận", () => g.YvBack(), 32, 14));
                else txt += " " + backWhy;
            }
            else
            {
                bool last = d.Stage >= YenVan.LAST || y.Copy;
                txt = last ? $"Vượt qua ải cuối! Cả đội về thành sau {Mmss(y.PhaseLeft)}." : $"Vượt ải thành công! Cả đội sang ải {d.Stage + 1} {YenVan.STAGE_NAME[d.Stage + 1]} sau {Fmt.Num(Math.Ceiling(y.PhaseLeft))} giây.";
            }
            var t = Lbl(txt, 14, "#efe6d4"); t.style.whiteSpace = WhiteSpace.Normal; t.style.marginTop = 6; dunBox.Add(t);
            row.Add(UiArt.Gold("Rời phó bản", () => g.LeaveDungeon("Cả đội rời phó bản."), 30, 13));
            dunBox.Add(row);
        }

        /// <summary>Dòng bảng theo dõi của Kiếm Đãng: tên, độ khó, ải</summary>
        static string YvTrackTitle(Game g, DungeonState d) => $"{YenVan.NAME} · {YenVan.ModeName(d.Yv?.Mode ?? YenVan.NORMAL, d.Yv?.Copy == true)} · ải {d.Stage} {YenVan.STAGE_NAME[d.Stage]}";

        /// <summary>Chữ của dòng bảng theo dõi theo pha: mở ải, máu boss và giờ còn lại, khu chết, qua ải; cuối dòng là giờ còn lại của cả phó bản</summary>
        static string YvTrackText(Game g, DungeonState d)
        {
            var y = d.Yv; if (y == null) return "";
            string tail = $" · phó bản còn {Mmss(y.MissionLeft)}";
            if (y.Phase == "prep") return $"Nói với {YenVan.NPC[YenVan.GUIDE[d.Stage]]} để mở ải · còn {Mmss(y.PhaseLeft)}" + tail;
            if (y.Phase == "flip") return (d.Stage >= 5 || y.Copy ? "Đã qua ải cuối, sắp về thành" : $"Đã qua ải, sang ải {d.Stage + 1} sau {Fmt.Num(Math.Ceiling(y.PhaseLeft))} giây") + tail;
            if (y.InDeath) return $"Ở khu chết: quay lại trận tốn {Fmt.Num(YenVan.BACK_COST)} Thiên Kiêu Lệnh · ải còn {Mmss(y.PhaseLeft)}" + tail;
            var b = g.Mobs.Find(m => m.Id == d.BossId && m.Hp > 0);
            return (b == null ? "Hạ boss của ải" : $"Hạ {b.Name}: còn {Fmt.Num(Math.Ceiling(b.Hp / b.St.HpMax * 100))}% máu") + $" · còn {Mmss(y.PhaseLeft)}" + tail;
        }
    }
}
