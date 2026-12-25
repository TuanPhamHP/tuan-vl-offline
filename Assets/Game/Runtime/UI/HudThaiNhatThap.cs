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
    /// Thái Nhất Tháp (Sim/Game.ThaiNhatThap*.cs): hộp thoại hai Tiên Phong ở bốn thành, hộp phó bản (mở ải, vật bấm trong trận, khu chết, rương
    /// và lật bài ở khu kết thúc, sang ải kế), dòng bảng theo dõi. Chỉ đọc state, bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Hộp thoại Tiên Phong Dương Tôn Bảo (bản Thường) hay Mộc Quế Anh (bản Anh Hùng)</summary>
        void TntNpcBox(Game g, NpcDef n, VisualElement body, Action<string> Say)
        {
            var c = g.C; int mode = ThaiNhatThap.IsHeroNpc(n.Id) ? ThaiNhatThap.HERO : ThaiNhatThap.NORMAL;
            Say(ThaiNhatThap.SAY_GUIDE);
            Say(mode == ThaiNhatThap.HERO
                ? $"Bản Anh Hùng: đội {ThaiNhatThap.HERO_MIN} tới {ThaiNhatThap.PARTY_MAX} người, từ {ThaiNhatThap.HERO_ROUTES} lưu phái, ai cũng từ cấp {Fmt.Num(ThaiNhatThap.ENTER_LVL)} và đã gia nhập môn phái; chỉ mở thứ Tư, thứ Bảy, Chủ nhật."
                : $"Bản Thường: đội 1 tới {ThaiNhatThap.PARTY_MAX} người, ai cũng từ cấp {Fmt.Num(ThaiNhatThap.ENTER_LVL)} và đã gia nhập môn phái.");
            Say($"Hôm nay đã vào {Fmt.Num(g.TntToday)}/{Fmt.Num(ThaiNhatThap.DAY_MAX)} lượt. Đội có {Fmt.Num(g.Allies.Count + 1)} người, {Fmt.Num(g.YvRoutes())} lưu phái. Tinh lực {Fmt.Num(g.TinhLucNow)}/{Fmt.Num(g.TinhLucMax)}, Thiên Kiêu Lệnh {Fmt.Num(g.TklHave())}.");
            body.Add(UiArt.Gold(g.Allies.Count == 0 ? "Gọi đội đủ lưu phái" : "Bổ sung đội đủ lưu phái", () => g.FormParty(Bots.PARTY_MAX - 1, ThaiNhatThap.ROLE), 30, 13));
            var modes = new VisualElement(); modes.style.flexDirection = FlexDirection.Row; modes.style.flexWrap = Wrap.Wrap; modes.style.marginTop = 4;
            foreach (bool tk in new[] { false, true })
            {
                bool tkl = tk; string mn = ThaiNhatThap.ModeName(mode);
                var mb = UiArt.Gold(tkl ? $"Phạn Thiên Lâm {mn} (đội trưởng tốn {Fmt.Num(ThaiNhatThap.TKL)} Thiên Kiêu Lệnh)" : $"Phạn Thiên Lâm {mn} (tốn {Fmt.Num(ThaiNhatThap.ENERGY)} Tinh Lực)", () =>
                {
                    var why = g.TntWhy(mode, tkl);
                    if (why != null) { Toast(why); return; }
                    CloseNpc(); g.EnterTnt(mode, tkl);
                }, 30, 13);
                mb.SetEnabled(c.Lvl >= ThaiNhatThap.ENTER_LVL); modes.Add(mb);
            }
            body.Add(modes);
        }

        /// <summary>Hộp Thái Nhất Tháp trong hộp phó bản chung</summary>
        void TntFrame(Game g, DungeonState d)
        {
            var v = d.Tnt; if (v == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool fight = v.Phase == "fight", death = fight && v.InDeath && !g.Dead;
            var chest = v.Phase == "end" ? g.TntNearChest() : null;
            var rod = fight ? g.TntNearRod() : null; var mush = fight ? g.TntNearMush() : null;
            bool nbq = fight && d.Stage == 5 && v.Nbq > 0;
            bool show = !fight || death || rod != null || mush != null || nbq;
            string openWhy = v.Phase == "prep" ? g.TntOpenWhy() : null, nextWhy = v.Phase == "end" ? g.TntNextWhy() : null, backWhy = death ? g.TntBackWhy() : null;
            string key = show ? $"tnt:{v.Phase}:{d.Stage}:{(int)Math.Ceiling(v.PhaseLeft)}:{openWhy == null}:{nextWhy == null}:{backWhy == null}:{g.TntLeaveWhy() == null}:{chest?.Id}:{rod?.Id}:{mush?.Id}:{v.Nbq}:{Math.Ceiling(v.NbqCd)}:{v.KimOpened}:{v.FreeLeft}:{v.PaidUsed}:{g.TklHave()}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            dunBox.Add(Lbl(TntTrackTitle(d), 18, "#ffe6a8", true));
            string txt;
            if (v.Phase == "prep")
            {
                txt = (v.Fails > 0 ? $"Vượt ải thất bại {Fmt.Num(v.Fails)} lần, đánh lại không mất lượt. " : "")
                    + (d.Stage == 0 ? "Đội trưởng nói với Mộc Quế Anh để vào Phạn Thiên Lâm." : ThaiNhatThap.SAY_OPEN) + $" Còn {Mmss(v.PhaseLeft)}, quá giờ thì phó bản đóng.";
                if (openWhy == null) row.Add(UiArt.Gold(d.Stage == 0 ? "Vào Phạn Thiên Lâm" : "Mở ải", () => g.TntOpen(), 32, 14));
                else txt += " " + openWhy;
            }
            else if (death)
            {
                txt = $"Đang ở khu chết. Quay lại trận tốn {Fmt.Num(ThaiNhatThap.BACK_TKL)} Thiên Kiêu Lệnh (đang có {Fmt.Num(g.TklHave())}); không thì chờ đội qua ải hay thua rồi cả đội về đầu ải.";
                if (backWhy == null) row.Add(UiArt.Gold("Quay lại chiến trường", () => g.TntBack(), 32, 14));
                else txt += " " + backWhy;
            }
            else if (fight)
            {
                txt = $"Ải còn {Mmss(v.PhaseLeft)}.";
                if (rod != null) { if (g.TntRodWhy() == null) row.Add(UiArt.Gold("Nhặt Cột Thu Lôi", () => g.TntRod(), 32, 14)); else txt += " " + g.TntRodWhy(); }
                if (mush != null) row.Add(UiArt.Gold("Ăn " + mush.Name, () => g.TntMush(), 32, 14));
                if (nbq)
                {
                    var b = UiArt.Gold(v.NbqCd > 0 ? $"Ngưng Băng Quyết ({Fmt.Num(Math.Ceiling(v.NbqCd))} giây)" : "Dùng Ngưng Băng Quyết", () => g.TntNbq(), 32, 14);
                    b.SetEnabled(g.TntNbqWhy() == null); row.Add(b);
                }
            }
            else
            {
                // Khu kết thúc: rương đứng gần, lật bài, sang ải kế
                txt = (d.Stage < 6 ? ThaiNhatThap.SAY_NEXT : $"Đã vượt qua {ThaiNhatThap.NAME}! Đội trưởng nói với Mộc Quế Anh để rời ải.") + $" Còn {Mmss(v.PhaseLeft)}.";
                if (chest != null)
                {
                    var cid = chest.Id; var cw = g.TntChestWhy(cid); bool yin = chest.Name == "Rương Bạc";
                    txt = cid == v.KimId ? "Kim Rương: mở rương để lật một lá miễn phí, thêm tối đa 8 lá trả phí (1 Thiên Kiêu Lệnh mỗi lá)."
                        : yin ? $"Rương Bạc: mở tốn 1 Thiên Kiêu Lệnh (đang có {Fmt.Num(g.TklHave())})." : "Rương Đồng: mở miễn phí.";
                    if (cw == null) row.Add(UiArt.Gold("Mở " + chest.Name, () => g.TntChest(cid), 32, 14)); else txt += " " + cw;
                }
                if (v.KimOpened)
                {
                    txt += $" Lá miễn phí còn {Fmt.Num(v.FreeLeft)}, lá trả phí đã lật {Fmt.Num(v.PaidUsed)}/8.";
                    if (g.TntFlipWhy(false) == null) row.Add(UiArt.Gold("Lật lá miễn phí", () => g.TntFlip(false), 32, 14));
                    if (g.TntFlipWhy(true) == null) row.Add(UiArt.Gold("Lật lá trả phí", () => g.TntFlip(true), 32, 14));
                }
                if (nextWhy == null) row.Add(UiArt.Gold(d.Stage >= 6 ? "Rời Thái Nhất Tháp" : d.Stage == 3 ? "Tham gia Thái Nhất Tháp" : "Sang ải kế", () => g.TntNext(), 32, 14));
            }
            // Thanh Thanh Cô Nương đứng gần: rời ải về thành bất cứ lúc nào
            if (g.TntLeaveWhy() == null) row.Add(UiArt.Gold("Rời ải", () => g.TntLeave(), 32, 14));
            var tl = Lbl(txt, 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            if (row.childCount > 0) dunBox.Add(row);
        }

        static string TntTrackTitle(DungeonState d) => $"{ThaiNhatThap.NAME} · {ThaiNhatThap.ModeName(d.Tnt?.Mode ?? ThaiNhatThap.NORMAL)} · " + (d.Stage == 0 ? ThaiNhatThap.STAGE_NAME[0] : $"ải {d.Stage} {ThaiNhatThap.STAGE_NAME[d.Stage]}");

        /// <summary>Chữ của dòng bảng theo dõi: mở ải, máu boss, khu chết, khu kết thúc; cuối dòng là giờ còn lại của cả phó bản</summary>
        static string TntTrackText(Game g, DungeonState d)
        {
            var v = d.Tnt; if (v == null) return "";
            string tail = $" · phó bản còn {Mmss(v.MissionLeft)}";
            if (v.Phase == "prep") return $"Nói với {ThaiNhatThap.N_MGY} để " + (d.Stage == 0 ? "vào Phạn Thiên Lâm" : "mở ải") + $" · còn {Mmss(v.PhaseLeft)}" + tail;
            if (v.Phase == "end") return (d.Stage >= 6 ? "Đã qua ải cuối, nói với Mộc Quế Anh để rời ải" : "Mở rương rồi nói với Mộc Quế Anh để sang ải kế") + $" · còn {Mmss(v.PhaseLeft)}" + tail;
            if (v.InDeath) return $"Ở khu chết: quay lại trận tốn {Fmt.Num(ThaiNhatThap.BACK_TKL)} Thiên Kiêu Lệnh · ải còn {Mmss(v.PhaseLeft)}" + tail;
            if (!v.Talked) return $"Thoại mở màn · ải còn {Mmss(v.PhaseLeft)}" + tail;
            var b = d.BossId == 0 ? null : g.Mobs.Find(x => x.Id == d.BossId && x.Hp > 0);
            string what = b != null ? $"{b.Name} còn {Fmt.Num(100 * b.Hp / b.St.HpMax)}% máu" + (v.Unkill.Contains(b.Id) ? " (ẩn thân)" : "") : v.OutroWait >= 0 ? "Boss đã gục" : "Chờ boss";
            return what + $" · ải còn {Mmss(v.PhaseLeft)}" + tail;
        }
    }
}
