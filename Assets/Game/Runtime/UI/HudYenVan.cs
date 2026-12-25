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
            // Sao chép (vòng A15): bước chuẩn bị ải 1 bản Thường, đứng gần Thanh Diên
            bool copyShow = y.Phase == "prep" && d.Stage == 1 && !y.Copy && y.Mode == YenVan.NORMAL && openWhy == null; string copyWhy = copyShow ? g.YvCopyWhy() : null;
            string key = show ? (prop != null || chan ? $"yv:vat:{prop?.Id}:{chan}" : $"yv:{y.Phase}:{d.Stage}:{(int)Math.Ceiling(y.PhaseLeft)}:{openWhy == null}:{backWhy == null}:{g.TklHave()}:{FlipKey(y.Flip)}:{g.PaidLeft}:{copyShow}:{copyWhy}") : null;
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
            dunBox.Add(Lbl($"{YenVan.NAME} · bản {YenVan.ModeName(y.Mode, y.Copy)} · {(y.Copy ? YenVan.STAGE_NAME[d.Stage] : $"ải {d.Stage} {YenVan.STAGE_NAME[d.Stage]}")}", 18, "#ffe6a8", true));
            string txt;
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            if (y.Phase == "prep")
            {
                string guide = YenVan.NPC[YenVan.GUIDE[d.Stage]];
                txt = (y.Fails > 0 ? $"Vượt ải thất bại {Fmt.Num(y.Fails)} lần, đánh lại không mất lượt. " : "") + $"Đội trưởng nói chuyện với {guide} để mở ải. Còn {Mmss(y.PhaseLeft)}, quá giờ thì phó bản đóng lại.";
                if (openWhy == null) row.Add(UiArt.Gold(y.Copy ? "Mở hình thức Sao chép" : $"Mở ải {d.Stage}", () => g.YvOpen(), 32, 14));
                else txt += " " + openWhy;
                // Sao chép: đội trưởng trả 10 Thiên Kiêu Lệnh, năm boss cùng lúc, cả đội mang Chân Thiên Thần hạ phàm; nhận 10 bảo rương, không lật bài
                if (copyShow)
                {
                    if (copyWhy == null) row.Add(UiArt.Gold($"Sao chép ({Fmt.Num(YenVan.COPY_COST)} Thiên Kiêu Lệnh)", () => g.YvCopy(), 32, 14));
                    txt += $" Hình thức Sao chép: năm boss cùng ra, cả đội mang {YenVan.GOD_NAME} 5 phút; đội trưởng nhận {Fmt.Num(YenVan.COPY_CHEST_IB)} Bảo rương IB và {Fmt.Num(YenVan.COPY_CHEST)} Bảo rương thường, không lật bài." + (copyWhy != null ? " " + copyWhy : "");
                }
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
            // Lật bài (vòng A13): hàng 8 lá miễn phí, hàng 8 lá trả phí như giao diện MA_Mission_OpenUI của server
            if (y.Phase == "flip" && y.Flip != null) YvCards(g, y.Flip);
            row.Add(UiArt.Gold("Rời phó bản", () => g.LeaveDungeon("Cả đội rời phó bản."), 30, 13));
            dunBox.Add(row);
        }

        /// <summary>Khóa vẽ lại của giao diện lật bài: đổi khi có lá vừa lật</summary>
        static string FlipKey(YvFlip f)
        {
            if (f == null) return "";
            int n = 0; for (int i = 0; i < YenVan.CARDS; i++) { if (f.Free[i] != null) n++; if (f.Paid[i] != null) n += 100; }
            return n + ":" + f.FreeSlot;
        }

        /// <summary>
        /// Hai hàng lá: 8 lá miễn phí (người chơi chọn một lá; đồng đội lật các lá còn lại ngay sau đó, lá của họ chỉ để xem) và 8 lá trả phí
        /// (mỗi lá Thiên Kiêu Lệnh, Game.YvPaidCard). Lá úp bấm được có viền vàng; lá đã lật ghi món ra và người lật
        /// </summary>
        void YvCards(Game g, YvFlip f)
        {
            VisualElement Row(string title)
            {
                var h = Lbl(title, 13, "#ffe6a8", true); h.style.marginTop = 8; dunBox.Add(h);
                var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.justifyContent = Justify.Center; r.style.marginTop = 4; dunBox.Add(r);
                return r;
            }
            VisualElement Card(string face, string sub, bool can, string col, Action act)
            {
                var c = new VisualElement { pickingMode = can ? PickingMode.Position : PickingMode.Ignore };
                c.style.width = 50; c.style.height = 66; c.style.marginLeft = c.style.marginRight = 1.5f;
                c.style.backgroundColor = C(face == null ? "#2a1f18" : "#3a2b1c", 0.95f); Radius(c, 5); Border(c, can ? "#ffd75a" : "#6b5638", can ? 1 : 0.6f);
                c.style.justifyContent = Justify.Center; c.style.alignItems = Align.Center; c.style.paddingLeft = c.style.paddingRight = 2;
                var l = Lbl(face ?? "?", face == null ? 22 : 9, face == null ? (can ? "#ffd75a" : "#7a6a52") : col, face == null); l.style.unityTextAlign = TextAnchor.MiddleCenter; c.Add(l);
                if (sub != null) { var w = Lbl(sub, 8, "#b9a98a"); w.style.unityTextAlign = TextAnchor.MiddleCenter; w.style.marginTop = 2; c.Add(w); }
                if (can) c.RegisterCallback<ClickEvent>(_ => act());
                return c;
            }
            string freeHead = f.FreeSlot >= 0 ? "Lá miễn phí: đã lật" : !f.FreeOk ? $"Lá miễn phí: hôm nay đã lật hết {YenVan.HERO_FREE_DAY} lá của boss này" : "Lá miễn phí: chọn một lá";
            var fr = Row(freeHead + (f.Hero && f.FreeOk ? $" (còn {Fmt.Num(g.YvHeroFreeLeft(f.Stage))} lá hôm nay)" : ""));
            for (int i = 0; i < YenVan.CARDS; i++)
            {
                int k = i; bool mine = f.FreeSlot == k;
                fr.Add(Card(f.Free[k], f.Free[k] == null ? null : mine ? "Bạn" : Short(f.FreeWho[k]), g.YvFreeWhy(k) == null, mine ? "#ffe08a" : "#d8ccb4", () => g.YvFreeCard(k)));
            }
            var pr = Row($"Lá trả phí: {Fmt.Num(ThuongHai.TKL_COST)} Thiên Kiêu Lệnh một lá · còn {g.PaidLeft}/{ThuongHai.PAID_MAX} lá · đang có {Fmt.Num(g.TklHave())} lệnh");
            for (int i = 0; i < YenVan.CARDS; i++)
            {
                int k = i;
                pr.Add(Card(f.Paid[k], f.Paid[k] == null ? null : "Bạn", g.YvPaidWhy(k) == null, "#9ad0ff", () => g.YvPaidCard(k)));
            }
        }
        /// <summary>Tên ngắn trên lá (chữ đầu của tên đồng đội)</summary>
        static string Short(string name) { if (string.IsNullOrEmpty(name)) return ""; int sp = name.IndexOf(' '); return sp > 0 ? name.Substring(0, sp) : name; }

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
            // Sao chép: năm boss cùng lúc, ghi số con còn sống và phần trăm máu gộp so với máu đủ của cả năm (boss chết đã rời y.Bosses)
            if (y.Copy)
            {
                var all = YenVanScript.STAGES[YenVan.COPY_STAGE][0].Bosses; int n = 0; double hp = 0, max = 0;
                foreach (var npc in all) max += YenVanGen.MOBS[YenVan.MobKey(npc, YenVan.NORMAL, true)].Hp * YenVan.HP_K;
                foreach (var id in y.Bosses) { var m = g.Mobs.Find(x => x.Id == id && x.Hp > 0); if (m != null) { n++; hp += m.Hp; } }
                return $"Còn {Fmt.Num(n)}/{Fmt.Num(all.Length)} boss, {Fmt.Num(Math.Ceiling(hp / Math.Max(1, max) * 100))}% máu · còn {Mmss(y.PhaseLeft)}" + tail;
            }
            var b = g.Mobs.Find(m => m.Id == d.BossId && m.Hp > 0);
            return (b == null ? "Hạ boss của ải" : $"Hạ {b.Name}: còn {Fmt.Num(Math.Ceiling(b.Hp / b.St.HpMax * 100))}% máu") + $" · còn {Mmss(y.PhaseLeft)}" + tail;
        }
    }
}
