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
    /// Hộp Vạn Kiếm Trũng (Sim/Game.VanKiemTrung.cs) trong hộp phó bản chung: bước chuẩn bị (mở ải ở Giang Biệt Hạc, giờ còn lại), mật thất
    /// (quay lại trận ở Trận Linh), rương qua ải đứng gần (mở Rương Đồng, Rương Bạc, Kim Rương), lật bài sau Kim Rương, rời phó bản ở Nhậm
    /// Doanh Doanh. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        void VktFrame(Game g, DungeonState d)
        {
            var v = d.Vkt; if (v == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool death = v.Phase == "fight" && v.InDeath && !g.Dead;
            var chest = g.VktNearChest();
            bool show = v.Phase == "prep" || v.Phase == "end" || death || chest != null;
            string openWhy = v.Phase == "prep" ? g.VktOpenWhy() : null, backWhy = death ? g.VktBackWhy() : null;
            string key = show ? $"vkt:{v.Phase}:{d.Stage}:{(int)Math.Ceiling(v.PhaseLeft)}:{openWhy == null}:{backWhy == null}:{chest?.Id}:{v.KimOpened}:{v.FreeLeft}:{v.PaidUsed}:{g.TklHave()}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            if (chest != null)
            {
                // Rương đứng gần: một nút mở
                var cid = chest.Id; var cw = g.VktChestWhy(cid);
                bool yin = chest.Def.Id.StartsWith(VanKiemTrung.CHEST_YIN, StringComparison.Ordinal);
                dunBox.Add(Lbl(chest.Name, 16, "#ffe6a8", true));
                var t = Lbl(cid == v.KimId ? "Đội trưởng mở Kim Rương: mỗi người lật một lá miễn phí, thêm tối đa 8 lá trả phí (1 Thiên Kiêu Lệnh mỗi lá)."
                    : yin ? $"Mở rương tốn {Fmt.Num(VanKiemTrungCards.YIN_TKL)} Thiên Kiêu Lệnh (đang có {Fmt.Num(g.TklHave())})." : "Rương miễn phí, món ra cả đội gieo xúc xắc.", 13, "#efe6d4");
                t.style.whiteSpace = WhiteSpace.Normal; t.style.marginTop = 4; dunBox.Add(t);
                if (cw != null) { var wl = Lbl(cw, 12, "#ff9a7a"); wl.style.whiteSpace = WhiteSpace.Normal; dunBox.Add(wl); }
                row.Add(UiArt.Gold("Mở " + chest.Name, () => g.VktChest(cid), 32, 14));
                dunBox.Add(row); return;
            }
            dunBox.Add(Lbl($"{VanKiemTrung.NAME} · bản {VanKiemTrung.ModeName(v.Mode)} · ải {d.Stage} {VanKiemTrung.STAGE_NAME[d.Stage]}", 18, "#ffe6a8", true));
            string txt;
            if (v.Phase == "prep")
            {
                txt = (v.Fails > 0 ? $"Vượt ải thất bại {Fmt.Num(v.Fails)} lần, đánh lại không mất gì. " : "") + $"{VanKiemTrung.SAY_OPEN} Còn {Mmss(v.PhaseLeft)}, quá giờ thì phó bản đóng."
                    + (v.Chests.Count > 0 ? $" Còn {Fmt.Num(v.Chests.Count)} rương ải trước, mở ải thì rương biến mất." : "");
                if (openWhy == null) row.Add(UiArt.Gold($"Mở ải thứ {d.Stage}", () => g.VktOpen(), 32, 14));
                else txt += " " + openWhy;
            }
            else if (death)
            {
                txt = $"Đang ở mật thất. Quay lại trận tốn {Fmt.Num(VanKiemTrung.BACK_TKL)} Thiên Kiêu Lệnh (đang có {Fmt.Num(g.TklHave())}), hoặc chờ đội qua ải, thua ải thì được đưa về.";
                if (backWhy == null) row.Add(UiArt.Gold("Quay lại chiến trường", () => g.VktBack(), 32, 14));
                else txt += " " + backWhy;
            }
            else
            {
                // Sau ải 4: lật bài, rời phó bản
                txt = v.KimOpened ? $"Lá miễn phí còn {Fmt.Num(v.FreeLeft)}, lá trả phí đã lật {Fmt.Num(v.PaidUsed)}/{Fmt.Num(VanKiemTrungCards.CARDS)} (1 Thiên Kiêu Lệnh mỗi lá, đang có {Fmt.Num(g.TklHave())}). Còn {Mmss(v.PhaseLeft)} trước khi cả đội được đưa về."
                    : $"{VanKiemTrung.SAY_KIM} Còn {Mmss(v.PhaseLeft)}.";
                if (v.KimOpened)
                {
                    if (g.VktFlipWhy(false) == null) row.Add(UiArt.Gold("Lật lá miễn phí", () => g.VktFlip(false), 32, 14));
                    if (g.VktFlipWhy(true) == null) row.Add(UiArt.Gold("Lật lá trả phí", () => g.VktFlip(true), 32, 14));
                    if (g.VktLeaveWhy() == null) row.Add(UiArt.Gold("Rời Vạn Kiếm Trũng", () => g.VktLeave(), 32, 14));
                }
            }
            var tl = Lbl(txt, 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            if (row.childCount > 0) dunBox.Add(row);
        }

        static string VktTrackTitle(DungeonState d) => $"{VanKiemTrung.NAME} · {VanKiemTrung.ModeName(d.Vkt?.Mode ?? VanKiemTrung.NORMAL)} · ải {d.Stage} {VanKiemTrung.STAGE_NAME[d.Stage]}";

        /// <summary>Chữ của dòng bảng theo dõi: mở ải, đợt quái hay máu boss, mật thất, rương; cuối dòng là giờ còn lại của cả phó bản</summary>
        static string VktTrackText(Game g, DungeonState d)
        {
            var v = d.Vkt; if (v == null) return "";
            string tail = $" · phó bản còn {Mmss(v.MissionLeft)}";
            if (v.Phase == "prep") return $"Nói với {VanKiemTrung.N_GBH} để mở ải · còn {Mmss(v.PhaseLeft)}" + tail;
            if (v.Phase == "end") return (v.KimOpened ? $"Lật bài rồi rời ải ở {VanKiemTrung.N_NDD}" : "Mở Kim Rương mới rời ải được") + $" · còn {Mmss(v.PhaseLeft)}" + tail;
            if (v.InDeath) return $"Ở mật thất: quay lại trận tốn {Fmt.Num(VanKiemTrung.BACK_TKL)} Thiên Kiêu Lệnh · ải còn {Mmss(v.PhaseLeft)}" + tail;
            string what;
            var b = d.BossId == 0 ? null : g.Mobs.Find(x => x.Id == d.BossId && x.Hp > 0);
            if (!v.Sealed) what = $"Đang phá {VanKiemTrung.SEAL_NAME[d.Stage]}";
            else if (d.Stage == 3) what = $"Đã hạ {Fmt.Num(v.Kills)}/{Fmt.Num(VanKiemTrung.ST3_KILLS)}" + (b != null ? $" · {b.Name} {Fmt.Num(100 * b.Hp / b.St.HpMax)}%" : "");
            else if (b != null) what = $"{b.Name} còn {Fmt.Num(100 * b.Hp / b.St.HpMax)}% máu";
            else what = d.Stage == 4 ? "Chờ Ma Kiếm Nô hiện thân" : $"Đợt quái {Fmt.Num(v.Wave + 1)}/3";
            return what + $" · ải còn {Mmss(v.PhaseLeft)}" + tail;
        }
    }
}
