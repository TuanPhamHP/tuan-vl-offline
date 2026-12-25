using LacKiem.Data;
using LacKiem.Core;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hộp chọn trong phó bản Tàng Kiếm (nửa trên màn hình, không che chỗ đánh): ải 2 hỏi lời đáp Tổng quản nội viện (đánh ngay hoặc đi tìm
    /// kiếm); qua ải thì hỏi sang ải kế hay về thành, kèm giây còn lại. Chỉ đọc state, bấm nút là gọi lệnh của Game; chat "đánh", "tìm",
    /// "tiếp", "ra" làm cùng việc. Auto tự chọn thay sau vài giây (BotConfig.DUNGEON_WAIT).
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement dunBox; string dunKey;

        void DungeonFrame(Game g)
        {
            if (dunBox == null)
            {
                dunBox = Box(14, "#140f0c", 0.92f); Abs(dunBox, null, null);
                dunBox.style.left = Length.Percent(50); dunBox.style.top = Length.Percent(16); dunBox.style.width = 460;
                dunBox.style.translate = new Translate(Length.Percent(-50), 0); dunBox.style.display = DisplayStyle.None; dunBox.pickingMode = PickingMode.Position;
                hud.Add(dunBox);
            }
            var d = g?.Dungeon; string key = null; int near = -1; string kind = null;
            // Kiếm Đãng Yến Vân có hộp riêng (HudYenVan.cs), phần dưới là của Tàng Kiếm
            if (d != null && d.Id == YenVan.ID) { YvFrame(g, d); return; }
            if (d != null && d.Ask == "noiquan") key = "ask";
            else if (d != null && d.Done) key = "done" + d.Stage + ":" + (int)d.Left + ":" + g.PaidLeft + ":" + g.TklHave();
            else if (d != null && d.Stage == 5 && (near = g.TkNear(out kind)) >= 0) key = $"s5:{kind}:{near}:{d.Placed}:{d.Rule}:{d.PullOrder.Count}";
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            if (kind != null)
            {
                // Ải 5: đứng sát kiếm thì rút, sát kiếm đài thì cắm thanh kế tiếp
                if (kind == "sword")
                {
                    int el = d.SwordElem[near]; var who = g.TkPuller(near);
                    dunBox.Add(Lbl($"{TangKiem.ELEM_NAME[el]} kiếm", 18, "#ffe6a8", true));
                    var t = Lbl($"Cần {Attrs.ATTRS[TangKiem.PULL_ATTR[el]].Name} {Fmt.Num(TangKiem.PullNeed(d.Lvl))} để rút. " + (who != null ? $"{who.Name} đủ sức rút." : "Không ai trong đội đủ: cưỡng rút thì Bảo vệ ngũ hành nổi giận, máu gấp đôi."), 14, "#efe6d4");
                    t.style.whiteSpace = WhiteSpace.Normal; t.style.marginTop = 6; dunBox.Add(t);
                    int i = near; row.Add(UiArt.Gold(who != null ? $"Rút {TangKiem.ELEM_NAME[el]} kiếm" : "Cưỡng rút kiếm", () => g.TkPull(i), 32, 14));
                }
                else
                {
                    int sw = g.TkNextSword(), j = near;
                    dunBox.Add(Lbl($"Kiếm đài {TangKiem.ELEM_NAME[j]}", 18, "#ffe6a8", true));
                    var t = Lbl($"Thanh kế tiếp: {TangKiem.ELEM_NAME[sw]} kiếm (thứ {d.Placed + 1}/5, theo thứ tự đã rút). " + (d.Rule >= 0 ? TangKiem.RULE_WORD[d.Rule] : "Lần cắm đúng đầu tiên sẽ chốt một trong năm quy luật ngũ hành: Tương Thế, Tương Sinh, Tương Tử, Tương Trì, Tương Phá."), 14, "#efe6d4");
                    t.style.whiteSpace = WhiteSpace.Normal; t.style.marginTop = 6; dunBox.Add(t);
                    row.Add(UiArt.Gold($"Cắm {TangKiem.ELEM_NAME[sw]} kiếm vào đài", () => g.TkPlace(j), 32, 14));
                }
            }
            else if (d.Ask == "noiquan")
            {
                dunBox.Add(Lbl("Tổng quản nội viện", 18, "#ffe6a8", true));
                var say = Lbl(TangKiem.NOIQUAN_SAY, 14, "#efe6d4"); say.style.whiteSpace = WhiteSpace.Normal; say.style.marginTop = 6; dunBox.Add(say);
                row.Add(UiArt.Gold(TangKiem.OPT_FIGHT, () => g.DungeonChoose("fight"), 30, 13));
                row.Add(UiArt.Gold(TangKiem.OPT_SEARCH, () => g.DungeonChoose("search"), 30, 13));
            }
            else
            {
                bool more = g.CanNextStage; int left = Mathf.Max(0, Mathf.CeilToInt((float)d.Left));
                dunBox.Add(Lbl($"Qua ải {d.Stage} {TangKiem.STAGE_NAME[d.Stage]}!", 18, "#9ff0a8", true));
                var t = Lbl(more ? $"Sang ải {d.Stage + 1} {TangKiem.STAGE_NAME[d.Stage + 1]} hay về thành? Còn {left} giây, không chọn thì cả đội về thành."
                                 : $"Các ải sau chưa mở. Cả đội về thành sau {left} giây.", 14, "#efe6d4");
                t.style.whiteSpace = WhiteSpace.Normal; t.style.marginTop = 6; dunBox.Add(t);
                if (more) row.Add(UiArt.Gold($"Sang ải {d.Stage + 1}", () => g.NextStage(), 32, 14));
                row.Add(UiArt.Gold("Về thành", () => g.LeaveDungeon("Cả đội rời phó bản."), 30, 13));
                // Lật lá trả phí Thương Hải Châu (Thiên Kiêu Lệnh, Game.PearlCardPaid): chỉ khi đã mở Thương Hải Châu
                if (ThuongHai.Open(g.C))
                {
                    var tk = Lbl($"Lật thêm lá: {Fmt.Num(ThuongHai.TKL_COST)} Thiên Kiêu Lệnh một lá, còn {g.PaidLeft}/{ThuongHai.PAID_MAX} lá. Đang có {Fmt.Num(g.TklHave())} lệnh.", 13, "#cdbfa6");
                    tk.style.whiteSpace = WhiteSpace.Normal; tk.style.marginTop = 4; dunBox.Add(tk);
                    if (g.PaidLeft > 0) row.Add(UiArt.Gold("Lật bài", () => g.PearlCardPaid(), 30, 13));
                }
            }
            dunBox.Add(row);
        }
    }
}
