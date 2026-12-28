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
    /// Mật thất sư môn, Sát Thủ Đường, truy nã sát thủ, Tàng Bảo Đồ (Sim/Game.MatThat.cs, Game.SatThu.cs, Game.SatThuDuong.cs): hộp thoại Tiếp dẫn sư
    /// môn, Nam nhân thần bí, Đường Minh Đức, phần sát thủ ở Bộ đầu, Trác Thiên Hành, Đặc sứ Võ Lâm; hộp phó bản; dòng bảng theo dõi. Chỉ đọc state,
    /// bấm nút là gọi lệnh của Game
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Tới chỗ (map, ô): khác map thì Thần hành trước, bấm lần nữa để chạy tới</summary>
        void GoPt(string map, double x, double y)
        {
            var g = app.G; if (g.Dead) return; app.B.Moved(6);
            if (g.Map.Def.Id != map) { g.Travel(map); return; }
            g.MoveTo(x, y);
        }
        void Act(Func<bool> fn, Func<string> why) { if (!fn()) { npcSay = why() ?? "Chưa làm được."; npcBad = true; } npcRev = -1; }

        /* ---------------- Tiếp dẫn sư môn ---------------- */

        void MtNpcBox(Game g, NpcDef n, Action<string> Say, Action<string> Why)
        {
            var c = g.C; var f = MatThat.FactionOfNpc(n.Id); if (f == null) return;
            if (f.Sect != c.Sect) { Say(f.Say); Why("Mật thất chỉ cho phép đệ tử bổn phái vào, ngươi không phải là đệ tử bổn phái, xin hãy quay về đi!"); return; }
            Say(f.Say);
            var sv = g.MtSaved;
            Say($"Tuần này ngươi đã vào ải {Fmt.Num(g.MtAttend)} lần, xóa tiến độ {Fmt.Num(g.MtFails)} lần. Xóa tiến độ từ {Fmt.Num(MatThat.FAIL_MAX)} lần thì không lấy được bảo rương trong mật thất. Đang có {Fmt.Num(g.MtCardHave())} lệnh bài sư môn, {Fmt.Num(g.MtLenhHave())} Sư môn mật thất lệnh.");
            if (sv.Diff > 0)
            {
                var lw = g.MtWhy(0, true);
                npcSheet.Task($"Tiến độ lần trước lưu ở {MatThat.DIFF_NAME[sv.Diff]} ải {sv.Stage}. Đọc tiến độ để vào ải đó, không tốn lệnh bài.")
                    .Gold("Bắt đầu khiêu chiến từ lần tạm dừng trước", () => { if (g.MtLoad()) CloseNpc(); else { npcSay = g.MtWhy(0, true); npcBad = true; npcRev = -1; } }, lw == null);
                if (lw != null) Why(lw);
                npcSheet.Choice("Ta muốn xóa tiến độ", () => Act(g.MtClear, () => "Không có tiến độ để xóa."), sub: "Tính một lần xóa trong tuần.", icon: "xoa");
            }
            else
            {
                int max = MatThat.StartMax(c.Lvl);
                if (max <= 0) Why($"Đẳng cấp của ngươi quá thấp, cần cấp {Fmt.Num(MatThat.ENTER_LVL)} mới vào được mật thất.");
                for (int d = 1; d <= Math.Max(1, max); d++)
                {
                    int dd = d; var w = g.MtWhy(dd);
                    npcSheet.Choice($"[{dd}] {MatThat.DIFF_NAME[dd]}", () => { if (g.EnterMatThat(dd)) CloseNpc(); else { npcSay = g.MtWhy(dd); npcBad = true; npcRev = -1; } },
                        sub: "Tốn một lệnh bài sư môn" + (g.MtStageWhy(dd) is string sw ? ". " + sw : "."), why: w, icon: "pho_ban", enabled: dd <= max);
                }
            }
            if (g.MtFails >= MatThat.FAIL_MAX)
                npcSheet.Choice($"Tăng số lần nhận phần thưởng ({Fmt.Num(MatThat.RESET_LENH)} Sư môn mật thất lệnh)", () => Act(g.MtReset, g.MtResetWhy), why: g.MtResetWhy());
            // Đổi phần thưởng: thuốc tiềm năng, tín vật cao đổi cấp 1, tàn quyển trấn phái; trang bị sư môn bộ 4, 5 ở cửa hàng (ShopOf)
            string t1 = MatThat.Totem(c.Sect, 1), t2 = MatThat.Totem(c.Sect, 2), t3 = MatThat.Totem(c.Sect, 3);
            Say($"Tín vật đang có: {ItemLooks.Goods(t1).Name} {Fmt.Num(GoodsN(g, t1))}, {ItemLooks.Goods(t2).Name} {Fmt.Num(GoodsN(g, t2))}, {ItemLooks.Goods(t3).Name} {Fmt.Num(GoodsN(g, t3))}.");
            for (int i = 0; i < LatVat.TNT.Length; i++)
            {
                int k = i; var pw = g.MtPotWhy(k); if (pw != null && GoodsN(g, t1) < MatThat.PotTotem(k)) continue;
                var look = ItemLooks.Goods(LatVat.TNT[k]);
                npcSheet.Choice($"Đổi {look.Name}", () => Act(() => g.MtPot(k), () => g.MtPotWhy(k)), sub: $"{Fmt.Num(MatThat.PotTotem(k))} {ItemLooks.Goods(t1).Name}" + (MatThat.PotVang(k) > 0 ? $" và {Fmt.Num(MatThat.PotVang(k))} vàng" : ""), why: pw, pic: ItemArt.Goods(LatVat.TNT[k], true), q: look.Quality);
            }
            foreach (int tier in new[] { 2, 3 })
            {
                int tt = tier; var tk = MatThat.Totem(c.Sect, tt); double have = GoodsN(g, tk); if (have < 1) continue;
                npcSheet.Choice($"Đổi hết {Fmt.Num(have)} {ItemLooks.Goods(tk).Name} lấy {Fmt.Num(have * MatThat.DownRate(tt))} {ItemLooks.Goods(t1).Name}", () => Act(() => g.MtDown(tt, GoodsN(g, tk)), () => g.MtDownWhy(tt, GoodsN(g, tk))), icon: "doi");
            }
            int route = ChanVoData.RouteOf(c.Branch);
            for (int pi = 0; pi < 3; pi++)
            {
                int p = pi; var key = BossSuMon.TanKey(route, p); if (key == null) break;
                npcSheet.Choice($"Đổi {ItemLooks.Goods(key)?.Name ?? key}", () => Act(() => g.MtTan(p), () => g.MtTanWhy(p)), sub: $"{Fmt.Num(MatThat.TAN_NEED[p])} {ItemLooks.Goods(t2).Name}", why: g.MtTanWhy(p), icon: "doi");
            }
            Say("Trang bị sư môn bộ 4 đổi bằng " + ItemLooks.Goods(t2).Name + ", bộ 5 đổi bằng " + ItemLooks.Goods(t3).Name + " ở mục đổi trang bị.");
            Say(f.Story);
        }
        static double GoodsN(Game g, string id) => id == null ? 0 : Math.Max(0, g.GoodsHave(id, false)) + Math.Max(0, g.GoodsHave(id, true));

        /* ---------------- Sát Thủ Đường: Nam nhân thần bí, Đường Minh Đức ---------------- */

        void StdNpcBox(Game g, NpcDef n, Action<string> Say, Action<string> Why)
        {
            Say(SatThu.SAY_STD);
            var slot = g.StdSlotNow(out var ph);
            Say(slot < 0 ? $"Sát Thủ Đường mở hai đợt mỗi ngày, lúc 12:30 và 21:00, mỗi đợt 60 phút; vào được từ 10 phút trước đó. Đợt tới bắt đầu lúc {(int)(g.StdNextStart() / 60):00}:{(int)(g.StdNextStart() % 60):00}."
                : ph == "ready" ? "Sát thủ sắp xuất hiện, vào chuẩn bị là vừa." : ph == "play" ? "Sát thủ đang ở trong đường." : "Đợt này sắp đóng.");
            var w = g.StdWhy();
            npcSheet.Task($"Cần cấp {Fmt.Num(SatThu.STD_LVL)}, luyện thành võ công cao cấp của hệ phái, mỗi lần vào {Fmt.Num(SatThu.STD_VANG)} vàng. Đội đi cùng.")
                .Gold("Vào Sát Thủ Đường", () => { if (g.EnterStd()) CloseNpc(); else { npcSay = g.StdWhy(); npcBad = true; npcRev = -1; } }, w == null);
            if (w != null) Why(w);
        }
        void DmdNpcBox(Game g, NpcDef n, Action<string> Say, Action<string> Why)
        {
            Say(SatThu.SAY_DMD);
            Say($"Mỗi đợt trả được {Fmt.Num(SatThu.DMD_MAX)} lần, đợt này đã trả {Fmt.Num(g.DmdDone)} lần. Đang có {Fmt.Num(GoodsN(g, SatThu.MAT_NA))} Mặt nạ Sát Thủ Đường.");
            if (g.DmdState < 1) { var aw = g.DmdAcceptWhy(); npcSheet.Choice("Ta đồng ý!", () => Act(g.DmdAccept, g.DmdAcceptWhy), why: aw, icon: "nhan"); }
            else if (g.DmdState < 2) Say("Mở một bảo rương trong đường rồi quay lại.");
            foreach (bool big in new[] { false, true })
            {
                bool b = big; var tw = g.DmdTurnInWhy(b); if (g.DmdState < 2) break;
                npcSheet.Choice(b ? "Dùng 3 mặt nạ Sát Thủ và 99 Xu vật phẩm để lãnh thưởng" : "Dùng mặt nạ Sát Thủ để lãnh thưởng", () => Act(() => g.DmdTurnIn(b), () => g.DmdTurnInWhy(b)), sub: b ? "Kinh nghiệm gấp đôi." : null, why: tw, icon: "tra");
            }
        }

        /* ---------------- Bộ đầu, Trác Thiên Hành, Đặc sứ Võ Lâm ---------------- */

        void StKillerBox(Game g, Action<string> Say, Action<string> Why)
        {
            var c = g.C; double st = g.StState;
            if (st == 2) { npcSheet.Task("Các hạ có phải đã giúp ta đánh bại " + g.StKillerName + "?").Gold("Trả truy nã sát thủ", () => Act(g.StTurnIn, () => "Chưa trả được.")); return; }
            if (st == 1)
            {
                var p = g.StPosNow;
                Say($"Đang truy nã {g.StKillerName} quanh {p?.MapName} ({p?.Mx}/{p?.My}), còn {Mmss(g.StLeft)}.");
                StAutoChoice();
                npcSheet.Choice("Ta không muốn giết", () => Act(g.StCancel, () => "Không có việc để bỏ."), sub: "5 phút sau mới nhận lại được.", icon: "bo");
                return;
            }
            var w = g.StWhy();
            if (w == null) { npcSheet.Task(SatThu.SAY_OFFER).Gold("Nhận truy nã sát thủ", () => Act(g.StAccept, g.StWhy)); StAutoChoice(); }
            else if (c.Lvl >= SatThu.LVL_MIN) Say(w);
        }
        /// <summary>
        /// Lựa chọn cho auto đi một lượt truy nã sát thủ (nhận nếu chưa nhận, hạ, về trả, rồi làm tiếp việc cũ; Bot.StartKiller). Cùng nút với hàng
        /// sát thủ ở tab Truy nã của bảng theo dõi; auto đang đi lượt thì không hiện
        /// </summary>
        void StAutoChoice()
        {
            if (app.B.KillerRun) return;
            npcSheet.Choice("Để auto đi một lượt", () => { CloseNpc(); app.ToggleKiller(); }, sub: "Auto nhận, đi hạ sát thủ, về trả rồi làm tiếp việc cũ.", icon: "auto");
        }
        void StLenhBox(Game g, Action<string> Say, Action<string> Why)
        {
            if (GoodsN(g, SatThu.LENH) < 1) return;
            var w = g.StLenhWhy();
            npcSheet.Task(SatThu.SAY_TTH).Gold("Được, lệnh bài này cho ngươi", () => Act(g.StLenh, g.StLenhWhy), w == null);
        }
        void StMaskBox(Game g, Action<string> Say, Action<string> Why)
        {
            Say(SatThu.SAY_DSVL);
            var w = g.StMaskWhy(false);
            npcSheet.Choice($"Dùng {Fmt.Num(SatThu.MASK_CARDS)} lệnh bài sư môn đổi mặt nạ Sát Thủ Đường", () => Act(() => g.StMask(false), () => g.StMaskWhy(false)), why: w, pic: ItemArt.Goods(SatThu.MAT_NA, true), q: 2);
            npcSheet.Choice($"Mua mặt nạ Sát Thủ Đường ({Fmt.Num(SatThu.MASK_VANG)} vàng)", () => Act(() => g.StMask(true), () => g.StMaskWhy(true)), why: g.StMaskWhy(true), pic: ItemArt.Goods(SatThu.MAT_NA, true), q: 2);
        }

        /* ---------------- Hộp phó bản ---------------- */

        void MtFrame(Game g, DungeonState d)
        {
            var t = d.Mt; if (t == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            bool show = t.Phase != "fight";
            string sw = t.Phase == "prep" || t.Phase == "short" ? g.MtStartWhy() : null, cw = t.Phase == "dead" ? g.MtContinueWhy() : null;
            string key = show ? $"mt:{t.Phase}:{t.Diff}:{t.Stage}:{(int)Math.Ceiling(t.Left)}:{sw}:{cw}:{g.MtLenhHave()}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            dunBox.Add(Lbl(MtTrackTitle(d), 18, "#ffe6a8", true));
            string txt;
            if (t.Phase == "prep" || t.Phase == "short")
            {
                txt = $"Sắp vào {MatThat.DIFF_NAME[t.Diff]} ải {t.Stage}. Còn {Mmss(t.Left)} thì tự bắt đầu.";
                if (sw == null) row.Add(UiArt.Gold("Bắt đầu vượt ải", () => g.MtStart(), 32, 14)); else txt += " " + sw;
            }
            else if (t.Phase == "dead")
            {
                txt = $"Bạn bị đánh ngã. Tiếp ải cần {Fmt.Num(MatThat.REVIVE_LENH)} Sư môn mật thất lệnh (đang có {Fmt.Num(g.MtLenhHave())}), còn {Mmss(t.Left)}.";
                if (cw == null) row.Add(UiArt.Gold("Tiếp ải", () => g.MtContinue(), 32, 14)); else txt += " " + cw;
                row.Add(UiArt.Gold("Bỏ cuộc", () => g.MtGiveUp(), 32, 14));
            }
            else txt = (t.Note ?? "") + $" Còn {Mmss(t.Left)} thì được đưa ra.";
            if (t.Phase != "dead") row.Add(UiArt.Gold("Rời mật thất", () => g.MtLeave(), 32, 14));
            var tl = Lbl(txt.Trim(), 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            dunBox.Add(row);
        }
        static string MtTrackTitle(DungeonState d) { var t = d.Mt; return t == null ? MatThat.NAME : $"{MatThat.FACTIONS[t.Fi].Room} · {MatThat.DIFF_NAME[t.Diff]} · ải {t.Stage}"; }
        static string MtTrackText(Game g, DungeonState d)
        {
            var t = d.Mt; if (t == null) return "";
            switch (t.Phase)
            {
                case "fight": return t.Stage >= MatThat.STAGES ? $"Hạ {MatThatGen.BOSS_NAME[t.Ri]} · còn {Mmss(t.Left)}" : $"Hạ thủ vệ: {Fmt.Num(t.Kills)}/{Fmt.Num(t.Need)} · còn {Mmss(t.Left)}";
                case "dead": return $"Bị đánh ngã, tiếp ải hay bỏ cuộc · {Mmss(t.Left)}";
                case "end": return (t.Note ?? "Kết thúc") + $" · {Mmss(t.Left)}";
                default: return $"Chuẩn bị ải {t.Stage} · {Mmss(t.Left)}";
            }
        }

        void StdFrame(Game g, DungeonState d)
        {
            var s = d.Std; if (s == null) { dunBox.style.display = DisplayStyle.None; dunKey = null; return; }
            var ch = g.StdNearChest();
            bool show = ch != null || s.Phase != "play";
            string key = show ? $"std:{s.Phase}:{ch?.Id}:{(ch != null ? g.StdOpenWhy(ch.Id) : null)}" : null;
            if (key == dunKey) return; dunKey = key;
            dunBox.style.display = key == null ? DisplayStyle.None : DisplayStyle.Flex;
            if (key == null) return;
            dunBox.Clear();
            var row = new VisualElement(); row.style.flexDirection = FlexDirection.Row; row.style.flexWrap = Wrap.Wrap; row.style.justifyContent = Justify.Center; row.style.marginTop = 8;
            dunBox.Add(Lbl(SatThu.STD_NAME, 18, "#ffe6a8", true));
            string txt;
            if (ch != null)
            {
                var cid = ch.Id; var cw = g.StdOpenWhy(cid);
                txt = ch.Name + " đang chờ người mở." + (cw != null ? " " + cw : "");
                if (cw == null) row.Add(UiArt.Gold("Mở " + ch.Name, () => g.StdOpen(cid), 32, 14));
            }
            else txt = s.Phase == "ready" ? "Sát thủ chưa xuất hiện, chờ một lát." : "Mặt nạ đã bị phát hiện, mau rời khỏi Sát Thủ Đường.";
            row.Add(UiArt.Gold("Rời Sát Thủ Đường", () => g.StdLeave(), 32, 14));
            var tl = Lbl(txt, 13, "#efe6d4"); tl.style.whiteSpace = WhiteSpace.Normal; tl.style.marginTop = 4; dunBox.Add(tl);
            dunBox.Add(row);
        }
        static string StdTrackText(Game g, DungeonState d)
        {
            var s = d.Std; if (s == null) return "";
            int boss = 0, kb = 0; foreach (var kv in s.Kind) { if (kv.Value == SatThu.KB) kb++; else boss++; }
            return s.Phase == "ready" ? "Chờ sát thủ xuất hiện" : s.Phase == "end" ? "Sắp bị đưa ra" : $"Boss {Fmt.Num(boss)} · Kim bài sát thủ {Fmt.Num(kb)} · rương {Fmt.Num(s.Chest.Count)} · đã mở {Fmt.Num(g.C.Mats[SatThu.K_STD_OPEN])}";
        }
        /// <summary>Dòng bảng theo dõi của truy nã sát thủ (null khi không truy): chữ và việc khi bấm (tới sát thủ hay về Bộ đầu)</summary>
        (string T, string D, bool Ok, Action Go)? StTrackRow(Game g)
        {
            double st = g.StState; if (st < 1) return null;
            if (st == 2) return ("Truy nã sát thủ", "Đã hạ " + g.StKillerName + ", về Bộ đầu trả", true, () => { var n = World.NpcOfRole(World.TownWith(g.Map.Def.Id, "bounty"), "bounty"); if (n != null) app.GoNpcAt(n.Id); });
            var p = g.StPosNow; var at = g.StGoal();
            return ("Truy nã sát thủ · " + Mmss(g.StLeft), $"{g.StKillerName} ở {p?.MapName} ({p?.Mx}/{p?.My})", false, () => { if (at != null) GoPt(at.Value.Map, at.Value.At.X, at.Value.At.Y); });
        }
    }
}
