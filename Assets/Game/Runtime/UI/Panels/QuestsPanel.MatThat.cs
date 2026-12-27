using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab Hoạt động của bảng Thế Giới: thẻ Mật thất sư môn và Sát Thủ Đường (quy tắc 8 của CLAUDE.md; docs/thiet-ke/mat-that-sat-thu.md), cùng khung
    /// Boss sư môn: tranh đầu, lời dẫn, các dòng (đường đi, điều kiện, vé vào, tuần này hay hôm nay), quà đọc từ dữ liệu, nút Tới nơi tới NPC báo
    /// danh. Tranh đầu, lời dẫn là bản tạm, chờ agent thiết kế (giao-dien/the-gioi.md mục Chưa chốt)
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Mật thất sư môn, Sát Thủ Đường (chủ dự án 27/12/2026), đứng sau Ngôi Sao, Bảo Hạp</summary>
        public const int H_MT = 11, H_STD = 12;
        const string MT_NAME = MatThat.NAME, MT_ART = "tang_kiem", STD_ART = "boss";
        const string MT_INTRO = "Mỗi phái giấu một mật thất cho đệ tử tự rèn: La Hán Đường, Huyền Vũ Phong, Vô Tướng Gian và bốn chỗ nữa, chỗ nào cũng toàn tiền bối rảnh tay. Chín độ khó, mỗi độ khó chín ải, hạ đủ thủ vệ trước khi hết nhang. Qua ải 4, 8, 9 thì có rương tín vật, gom đủ đổi được trang bị sư môn bộ 4, bộ 5. Mỗi tuần chỉ một vòng có rương, xóa tiến độ là mất phần.";
        const string STD_INTRO = "Mỗi ngày hai bận, Lý Đại Chủy mở cửa Sát Thủ Đường dưới Trúc Ty động đón sát thủ từ bên ngoài về. Đeo mặt nạ trà trộn vào, hạ Hương chủ, Phó Đường chủ, có khi gặp cả Lý Đại Chủy: hạ ai thì có rương của người đó, kèm một bầy Kim bài sát thủ xông ra đòi lại. Đường Minh Đức trong đường mua lại rương bằng kinh nghiệm, miễn có mặt nạ.";

        /* =================== Mật thất sư môn =================== */

        HdSt MtSt(Game g)
        {
            var c = g.C; var s = new HdSt(); var f = MatThat.Faction(c.Sect); var npc = f == null ? null : World.Npc(f.Npc); var sv = g.MtSaved;
            bool box = g.MtBoxOk;
            if (g.Dungeon != null) { s.Tag = "Đang trong phó bản"; s.Status = "Đang ở trong phó bản."; s.Tone = 2; }
            else if (string.IsNullOrEmpty(c.Sect) || c.Sect == "tanthu") { s.Tag = "Cần vào phái"; s.Status = "Chưa vào phái. Mật thất chỉ nhận đệ tử bổn phái."; s.Tone = 2; }
            else if (f == null) { s.Tag = "Phái không có"; s.Status = "Phái của ngươi không có sư môn mật thất. Bảy phái cổ điển mới có."; s.Tone = 3; }
            else if (MatThat.RouteIdx(c.Branch) < 0) { s.Tag = "Cần chọn nhánh"; s.Status = "Chưa chọn nhánh võ công. Chọn nhánh rồi hãy tới."; s.Tone = 2; }
            else if (c.Lvl < MatThat.ENTER_LVL) { s.Tag = $"Cần cấp {Fmt.Num(MatThat.ENTER_LVL)}"; s.Status = $"Cần cấp {Fmt.Num(MatThat.ENTER_LVL)}, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else if (sv.Diff <= 0 && g.MtCardHave() < 1) { s.Tag = "Thiếu lệnh bài"; s.Status = $"Cần một {HanhCuoc.CARD[c.Sect].Name}, cứ {Fmt.Num(HanhCuoc.CARD_PTS)} điểm cống hiến sư môn được một tấm."; s.Tone = 2; }
            else
            {
                s.Tag = box ? "Còn rương tuần này" : "Hết rương tuần này"; s.TagOn = box;
                s.Status = (sv.Diff > 0 ? $"Đang lưu ở {MatThat.DIFF_NAME[sv.Diff]} ải {sv.Stage}. " : "") + $"{f.NpcName} đứng ở {MapName(npc?.Map)}.";
                s.Tone = box ? 1 : 3; s.CanGo = npc != null;
                if (s.CanGo) { var nid = npc.Id; s.Go = () => App.GoNpcAt(nid); }
            }
            s.Key = $"mt{c.Sect}{c.Branch}{c.Lvl}|{sv.Diff}.{sv.Stage}|{g.MtFails}|{g.MtCardHave()}|{s.Tone}{(s.CanGo ? 1 : 0)}|{(g.Dungeon != null ? 1 : 0)}";
            return s;
        }

        static List<InfoRow> MtRows(Game g)
        {
            var c = g.C; var r = new List<InfoRow>(); var f = MatThat.Faction(c.Sect);
            var rooms = new List<string>(); foreach (var x in MatThat.FACTIONS) rooms.Add($"{x.Room} ({Skills.SECTS[x.Sect]?.Name})");
            r.Add(new InfoRow { Label = "Đường đi", Value = string.Join(", ", rooms), Small = $"Mỗi độ khó {Fmt.Num(MatThat.STAGES)} ải: ải 1 tới 8 hạ đủ thủ vệ trong giờ của ải (10 phút giảm dần), ải 9 hạ cao thủ; qua ải 4, 8, 9 có bảo rương và lưu tiến độ." });
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Một mình, đệ tử bổn phái từ cấp {Fmt.Num(MatThat.ENTER_LVL)}, trị PK dưới {Fmt.Num(MatThat.PK_MAX)}",
                Small = "Cấp 50 tới 69 bắt đầu từ độ khó 1, cấp 70 tới 79 tới độ khó 2, cấp 80 tới 89 tới độ khó 3, từ cấp 90 tới độ khó 4. Độ khó 6, 7 cần mặc trang bị sư môn bộ 3 trở lên; độ khó 8, 9 cần cấp 85 và đủ 6 món bộ 4." });
            string card = f != null && HanhCuoc.CARD.TryGetValue(c.Sect, out var cd) ? cd.Name : "lệnh bài sư môn";
            r.Add(new InfoRow { Label = "Vé vào", Value = $"Một {card} mỗi lần vào mới; đọc tiến độ không tốn",
                Small = $"Gục thì tiếp ải bằng {Fmt.Num(MatThat.REVIVE_LENH)} Sư môn mật thất lệnh, đang có {Fmt.Num(g.MtLenhHave())}. Đang có {Fmt.Num(g.MtCardHave())} lệnh bài sư môn." });
            var sv = g.MtSaved;
            r.Add(new InfoRow { Label = "Tuần này", Value = $"Đã vào {Fmt.Num(g.MtAttend)} lần, xóa tiến độ {Fmt.Num(g.MtFails)} lần" + (sv.Diff > 0 ? $", đang lưu ở {MatThat.DIFF_NAME[sv.Diff]} ải {sv.Stage}" : ""),
                Small = $"Xóa tiến độ (cả khi qua hết độ khó 9) từ {Fmt.Num(MatThat.FAIL_MAX)} lần thì rương không mở được nữa; {Fmt.Num(MatThat.RESET_LENH)} Sư môn mật thất lệnh đổi thêm một lần." });
            return r;
        }

        /// <summary>Quà: tín vật ba cấp của phái người chơi (phái khác thì Thiếu Lâm làm mẫu), kinh nghiệm; đổi ra thuốc tiềm năng, tàn quyển, trang bị sư môn bộ 4, 5</summary>
        List<GiftGroup> MtGifts(Game g)
        {
            var c = g.C; var r = new List<GiftGroup>(); var f = MatThat.Faction(c.Sect) ?? MatThat.FACTIONS[0];
            var box = new GiftGroup { Title = "Bảo rương ải 4, 8, 9", Note = "theo độ khó" };
            foreach (var k in f.Totem) box.Gifts.Add(GoodsGift(k, 1));
            box.Gifts.Add(XpGift(0)); r.Add(box);
            var swap = new GiftGroup { Title = "Đổi ở Tiếp dẫn", Note = "bằng tín vật" };
            swap.Gifts.Add(GoodsGift(LatVat.TNT[0], 1)); swap.Gifts.Add(GoodsGift(LatVat.TNT[5], 1));
            int route = ChanVoData.RouteOf(c.Branch); for (int n = 0; n < 3; n++) { var tk = BossSuMon.TanKey(route, n); if (tk != null) swap.Gifts.Add(GoodsGift(tk, 1)); }
            int sex = c.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1;
            if (Jx2Items.Loaded && !string.IsNullOrEmpty(c.Branch))
                foreach (var gen in new[] { 4.0, 5.0 })
                    foreach (var t in Jx2Items.ALL)
                        if (t.Line == "sm" && t.LTier == gen && t.Branch == c.Branch && t.Slot == "weapon" && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body)) { swap.Gifts.Add(GearGift(g, t, TrangBiBo.SetQ(t), "Đổi ở Tiếp dẫn")); break; }
            r.Add(swap);
            return r;
        }

        /* =================== Sát Thủ Đường =================== */

        HdSt StdSt(Game g)
        {
            var c = g.C; var s = new HdSt(); var npc = World.Npc(SatThu.NPC_STD); double slot = g.StdSlotNow(out var ph);
            s.Tag = slot >= 0 && ph != "end" ? (ph == "play" ? "Đang mở" : "Sắp mở") : "Đợt sau " + Hm(g.StdNextStart());
            s.TagOn = slot >= 0 && ph != "end";
            var (sk, lv) = SatThu.TopSkill(ChanVoData.RouteOf(c.Branch));
            if (g.Dungeon != null) { s.Status = "Đang ở trong phó bản."; s.Tone = 2; }
            else if (c.Lvl < SatThu.STD_LVL) { s.Status = $"Cần cấp {Fmt.Num(SatThu.STD_LVL)}, đang cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2; }
            else if (sk != null && g.SkillLv(sk) < lv) { s.Status = $"Cần luyện {Skills.SKILL[sk]?.Name ?? "võ công cao cấp"} tới cấp {Fmt.Num(lv)}."; s.Tone = 2; }
            else if (!s.TagOn) { s.Status = $"Đóng cửa. Đợt sau bắt đầu lúc {Hm(g.StdNextStart())}, vào được từ 10 phút trước đó."; s.Tone = 3; }
            else { s.Status = $"{npc?.Name ?? "Nam nhân thần bí"} đứng ở {MapName(npc?.Map)}."; s.Tone = 1; s.CanGo = npc != null; if (s.CanGo) s.Go = () => App.GoNpcAt(SatThu.NPC_STD); }
            s.Key = $"std{(int)slot}{ph}|{c.Lvl}|{s.Tone}{(s.CanGo ? 1 : 0)}|{(g.Dungeon != null ? 1 : 0)}";
            return s;
        }

        static List<InfoRow> StdRows(Game g)
        {
            var c = g.C; var r = new List<InfoRow>(); var times = new List<string>(); foreach (var m in SatThu.STD_START) times.Add($"{Hm(m)} tới {Hm(m + SatThu.STD_PLAY)}");
            r.Add(new InfoRow { Label = "Giờ mở", Value = string.Join(" và ", times) + " mỗi ngày", Small = $"Vào được từ {Fmt.Num(SatThu.STD_READY)} phút trước giờ mở. Hương chủ, Phó Đường chủ ra mỗi {Fmt.Num(SatThu.BOSS_GAP[SatThu.HC])} phút, Lý Đại Chủy mỗi {Fmt.Num(SatThu.BOSS_GAP[SatThu.LDC])} phút." });
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Cấp {Fmt.Num(SatThu.STD_LVL)}, luyện thành võ công cao cấp của hệ phái tới cấp 7", Small = "Đội đi cùng. Gục trong đường thì hồi sinh ở Đường Môn." });
            r.Add(new InfoRow { Label = "Vé vào", Value = $"{Fmt.Num(SatThu.STD_VANG)} vàng mỗi lần vào", Small = $"Mặt nạ Sát Thủ Đường đổi ở Đặc sứ Võ Lâm (Dương Châu) bằng {Fmt.Num(SatThu.MASK_CARDS)} lệnh bài sư môn mỗi ngày, hoặc mua {Fmt.Num(SatThu.MASK_VANG)} vàng; dùng để trả nhiệm vụ của Đường Minh Đức." });
            r.Add(new InfoRow { Label = "Đợt này", Value = $"Đã mở {Fmt.Num(c.Mats[SatThu.K_STD_OPEN])} rương, trả {Fmt.Num(g.DmdDone)}/{Fmt.Num(SatThu.DMD_MAX)} việc mở rương", Small = "Từ rương thứ 8 kinh nghiệm còn 2/3, từ rương thứ 13 còn 1/2, từ rương thứ 19 còn 1/4." });
            return r;
        }

        List<GiftGroup> StdGifts(Game g)
        {
            var r = new List<GiftGroup>();
            var box = new GiftGroup { Title = "Bảo rương", Note = "nhận hết" }; box.Gifts.Add(XpGift(0)); box.Gifts.Add(GoodsGift(SatThu.MANH, 1)); r.Add(box);
            var dmd = new GiftGroup { Title = "Đường Minh Đức", Note = "trả bằng mặt nạ" }; dmd.Gifts.Add(GoodsGift(SatThu.MAT_NA, 1)); dmd.Gifts.Add(XpGift(0)); r.Add(dmd);
            var tbd = new GiftGroup { Title = "Truy nã sát thủ", Note = "có khi rơi" }; tbd.Gifts.Add(GoodsGift(SatThu.LENH, 1)); tbd.Gifts.Add(GoodsGift(SatThu.TBD + MatThatGen.TREASURE_POS[0].Id, 1)); tbd.Gifts.Add(GoodsGift(SatThu.PHAO_HOA, 1)); r.Add(tbd);
            return r;
        }
    }
}
