using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Thẻ Thế Lực trong tab Hoạt động của bảng Thế Giới (chủ dự án 27/12/2026; docs/thiet-ke/the-luc-ba-phe.md mục 10; luật ở Sim/Game.BaPhe.cs,
    /// Sim/Game.BaPheHd.cs). Cùng khung với Boss sư môn: tranh đầu (tạm mượn tranh Chiến trường), lời dẫn tạm, các dòng thế lực đang ở, điều kiện
    /// gia nhập, Quân Đoàn, đường đi, Trí Đoạt Kinh Thư, hôm nay, độ cống hiến tuần đọc từ Data/BaPhe, Data/BaPheHd và Game; quà bằng hình đọc từ
    /// bảng thưởng server (BaPheHd.KT_AWARD, QD_AWARD, QD_PACK, GX_AWARD). Nút Tới nơi: Quân Đoàn đang ra thì tới chỗ chủ tướng (App.GoQuanDoan,
    /// Game.QdSpot); đang làm Trí Đoạt Kinh Thư thì tới Người Truyền Đạo chưa hỏi hay người giao việc; đủ mức cống hiến thì tới người phát thưởng;
    /// còn tinh lực thì tới người giao việc; chưa vào thế lực mà đủ điều kiện thì tới NPC gia nhập ở Đại Lý phủ. Tranh riêng, lời dẫn chờ agent
    /// thiết kế (giao-dien/the-gioi.md mục Chưa chốt)
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>Tab con thứ 15, đứng sau Hoàng Kim (QuestsPanel.HoangKim.cs)</summary>
        public const int H_TL = 14;
        const string TL_NAME = "Thế Lực", TL_ART = "chien_truong";
        const float TL_ANCHOR = 30;
        /// <summary>Lời dẫn tạm của agent code (giờ Quân Đoàn đọc từ dữ liệu)</summary>
        static string TlIntro => "Đại Lý, Thổ Phồn, Tây Hạ cùng đánh Thiên Âm Giáo, rảnh tay thì quay sang đánh nhau. Vào một phe rồi thì ngày nào cũng có việc: "
            + "sang đất phe kia hỏi Người Truyền Đạo để đoạt Kim Cang Kinh, tối " + Hm(BaPheHd.QD_FROM) + " kéo nhau đi đánh hay giữ Quân Đoàn. Làm nhiều thì "
            + "độ cống hiến lên, cuối tuần về lĩnh thưởng; danh vọng thế lực càng cao thì tiệm của phe càng bày nhiều hàng.";

        /// <summary>Trùng sinh, cấp của điều kiện gia nhập (BaPhe.JOIN_LVL là cấp quy đổi, 590 là trùng sinh 5 cấp 90 như KimXa.LvlOk)</summary>
        static double TlJoinReb => Math.Floor(BaPhe.JOIN_LVL / 100);
        static double TlJoinLvl => BaPhe.JOIN_LVL % 100;
        static bool TlJoinOk(Game g) => KimXa.LvlOk(BaPhe.JOIN_LVL, g.C.Lvl, g.C.Rebirth) && g.C.Sect != "tanthu";
        static bool TlQdLive(Game g) => g.Qd != null && g.Qd.Status == "live";
        /// <summary>Mức thưởng độ cống hiến nhận được tuần này (chỉ số BaPheHd.GX_TIERS); −1 khi chưa đủ hay đã nhận</summary>
        static int TlGxClaim(Game g) => g.BpCamp > 0 && !g.BpGxdGot ? BaPheHd.GxTier(g.BpGxd) : -1;
        /// <summary>Có chấm đỏ: đã vào thế lực mà Quân Đoàn đang ra, hay độ cống hiến tuần đủ mức mà chưa nhận</summary>
        static bool TlDot(Game g) => g.BpCamp > 0 && (TlQdLive(g) || TlGxClaim(g) >= 0);
        /// <summary>Mốc bắt đầu Quân Đoàn kế tiếp chưa diễn ra (khung hôm nay đã mở thì lấy ngày mai)</summary>
        static double TlNextQd(double now)
        {
            double day = Economy.DayOf(now), s = BaPheHd.QdStart(day);
            return now < s ? s : BaPheHd.QdStart(day + 1);
        }
        /// <summary>Người Truyền Đạo chưa hỏi đầu tiên ở bản đồ đích của việc đang làm (như dòng theo dõi HudBaPheHd); null khi đã hỏi hết</summary>
        static string TlTdNext(Game g)
        {
            if (!g.KtHeld) return null;
            for (int i = 1; i <= BaPheHd.KT_N; i++) if (!g.KtAsked(i)) return BaPheHd.TdId(g.KtTo, i);
            return null;
        }
        static string TlNpcMap(string npc) => MapName(World.Npc(npc)?.Map);

        HdSt TlSt(Game g)
        {
            var c = g.C; var s = new HdSt(); double now = c.Epoch, nx = TlNextQd(now), tl = Math.Floor(g.TinhLucNow);
            int f = g.BpCamp - 1; bool live = TlQdLive(g); string go = null; int gx = TlGxClaim(g);
            s.Tag = live ? "Quân Đoàn · còn " + Clock(g.QdLeft) : f < 0 ? "Chưa vào thế lực" : "Quân Đoàn " + HourMin(nx);
            if (f < 0)
            {
                if (!KimXa.LvlOk(BaPhe.JOIN_LVL, c.Lvl, c.Rebirth))
                {
                    s.Status = $"Cần trùng sinh {Fmt.Num(TlJoinReb)} cấp {Fmt.Num(TlJoinLvl)} và đã vào lưu phái, đang trùng sinh {Fmt.Num(c.Rebirth)} cấp {Fmt.Num(c.Lvl)}."; s.Tone = 2;
                }
                else if (c.Sect == "tanthu") { s.Status = "Đủ cấp rồi, chỉ thiếu lưu phái. Bái sư xong hãy tới Đại Lý phủ."; s.Tone = 2; }
                else
                {
                    var names = new List<string>(); foreach (var cp in BaPhe.CAMPS) names.Add(cp.NpcName);
                    go = BaPhe.CAMPS[0].Npc; s.Tone = 1;
                    s.Status = $"Đủ điều kiện. Tới {TlNpcMap(go)} chọn một thế lực: {string.Join(", ", names)}.";
                }
            }
            else if (live)
            {
                var q = g.Qd; s.Tone = 1;
                s.Status = (g.BpCamp == q.F + 1 ? $"Quân Đoàn đang ở {BaPheHd.MAP_NAMES[q.F]}, giữ {BaPheHd.QD_LEAD_NAME[q.F]} tới khi tan"
                    : $"Quân Đoàn đang ở {BaPheHd.MAP_NAMES[q.F]}, hạ {BaPheHd.QD_LEAD_NAME[q.F]} trước khi tan") + $", còn {Clock(g.QdLeft)}.";
            }
            else if (g.KtHeld && g.KtBooks >= BaPheHd.KT_BOOKS)
            {
                go = BaPheHd.KtGiverId(f); s.Tone = 1;
                s.Status = $"Đủ {Fmt.Num(BaPheHd.KT_BOOKS)} Kim Cang Kinh, về gặp {BaPheHd.KT_GIVER[f]} ở {BaPheHd.MAP_NAMES[f]}.";
            }
            else if (g.KtHeld) { go = TlTdNext(g); s.Tone = 1; s.Status = g.KtProgress() + "."; }
            else if (gx >= 0)
            {
                go = BaPheHd.GxId(f); s.Tone = 1;
                s.Status = $"Cống hiến tuần này {Fmt.Num(g.BpGxd)}, đủ mức {Fmt.Num(BaPheHd.GX_TIERS[gx])}. Tới {BaPheHd.GX_NPC[f]} ở {BaPheHd.MAP_NAMES[f]} lĩnh thưởng.";
            }
            else if (tl >= BaPheHd.KT_ENERGY)
            {
                go = BaPheHd.KtGiverId(f); s.Tone = 1;
                s.Status = $"Còn {Fmt.Num(tl)} tinh lực, đủ nhận Trí Đoạt Kinh Thư ở {BaPheHd.KT_GIVER[f]}, {BaPheHd.MAP_NAMES[f]}.";
            }
            else
            {
                s.Tone = 3;
                s.Status = $"Tinh lực còn {Fmt.Num(tl)}, cần {Fmt.Num(BaPheHd.KT_ENERGY)} mới nhận được Trí Đoạt Kinh Thư. Còn {Clock((nx - now) / 1000)} nữa tới Quân Đoàn.";
            }
            s.TagOn = f >= 0 && s.Tone == 1;
            if (live && f >= 0) { s.CanGo = true; s.Go = () => App.GoQuanDoan(); }
            else if (go != null && World.Npc(go) != null) { s.CanGo = true; var id = go; s.Go = () => App.GoNpcAt(id); }
            double day = Economy.DayOf(now);
            s.Key = $"tl{f}|{(live ? 1 : 0)}|{g.Qd?.F}|{(g.KtHeld ? 1 : 0)}|{Math.Min(g.KtBooks, BaPheHd.KT_BOOKS)}|{g.KtMiss}|{gx}|{(g.BpGxdGot ? 1 : 0)}|{Math.Floor(g.BpGxd)}"
                + $"|{Math.Floor(g.BpCampPoints)}|{tl}|{s.Tone}|{(s.CanGo ? 1 : 0)}|{c.Lvl}|{c.Rebirth}|{c.Sect}|{(c.Mats[BaPheHd.K_QD_PICK] == day ? 1 : 0)}|{(c.Mats[BaPheHd.K_QD_DONE] == day ? 1 : 0)}";
            return s;
        }

        static List<InfoRow> TlRows(Game g)
        {
            var c = g.C; var r = new List<InfoRow>(); int f = g.BpCamp - 1; bool live = TlQdLive(g); double day = Economy.DayOf(c.Epoch);
            if (f >= 0)
            {
                double pts = g.BpCampPoints, next = BaPhe.NextTier(pts), wait = g.BpLeaveWait;
                r.Add(new InfoRow { Label = "Thế lực", Value = $"{BaPhe.CAMPS[f].PopName} · danh vọng {Fmt.Num(pts)}, mức {BaPhe.TierName(pts)}",
                    Small = (double.IsNaN(next) ? "Đã tới mốc cao nhất. " : $"Mốc kế {Fmt.Num(next)}. ")
                        + (wait > 0 ? $"Ở đủ {Fmt.Num(BaPhe.LEAVE_DAYS)} ngày mới rời được, còn {Fmt.Num(Math.Ceiling(wait))} ngày." : "Muốn rời thì gặp lại người đã nhận mình.") });
            }
            else
            {
                var names = new List<string>(); foreach (var cp in BaPhe.CAMPS) names.Add($"{cp.NpcName} ({cp.Name})");
                r.Add(new InfoRow { Label = "Thế lực", Value = "Chưa vào thế lực nào",
                    Small = $"Gia nhập ở {TlNpcMap(BaPhe.CAMPS[0].Npc)}: {string.Join(", ", names)}. Mỗi lúc chỉ ở một thế lực, ở đủ {Fmt.Num(BaPhe.LEAVE_DAYS)} ngày mới rời được." });
            }
            r.Add(new InfoRow { Label = "Điều kiện", Value = $"Trùng sinh {Fmt.Num(TlJoinReb)} cấp {Fmt.Num(TlJoinLvl)}, đã vào lưu phái",
                Small = TlJoinOk(g) ? "Đã đủ điều kiện." : $"Đang trùng sinh {Fmt.Num(c.Rebirth)} cấp {Fmt.Num(c.Lvl)}" + (c.Sect == "tanthu" ? ", chưa vào phái." : ".") });
            string qdToday = live ? $"Đang ở {BaPheHd.MAP_NAMES[g.Qd.F]}, còn {Clock(g.QdLeft)}." : c.Mats[BaPheHd.K_QD_DONE] == day ? "Hôm nay đã xong." : "Hôm nay chưa tới giờ.";
            r.Add(new InfoRow { Label = "Quân Đoàn", Value = $"{Hm(BaPheHd.QD_FROM)} mỗi ngày ở một trong {Fmt.Num(BaPheHd.MAPS.Length)} bản đồ thế lực, đứng {Fmt.Num(BaPheHd.QD_LIFE / 60)} phút",
                Small = "Thế lực khác hạ được chủ tướng thì có thưởng; thế lực chủ nhà giữ chủ tướng tới khi tan, còn đứng trong bản đồ lúc tan thì có thưởng. Mỗi người một túi mỗi ngày. " + qdToday });
            r.Add(new InfoRow { Label = "Đường đi", Value = live ? $"Thần hành tới {BaPheHd.MAP_NAMES[g.Qd.F]}, chạy tới chỗ {BaPheHd.QD_LEAD_NAME[g.Qd.F]} đứng" : "Thần hành tới bản đồ có Quân Đoàn, chạy tới chỗ chủ tướng đứng",
                Small = "Khi Quân Đoàn đang ra, nút Tới nơi đưa thẳng tới chủ tướng: lần đầu Thần hành, bấm lần nữa thì chạy tới." });
            r.Add(new InfoRow { Label = "Trí Đoạt Kinh Thư",
                Value = (f >= 0 ? $"Nhận ở {BaPheHd.KT_GIVER[f]} ({BaPheHd.MAP_NAMES[f]})" : "Nhận ở người giao việc trên bản đồ thế lực của mình") + $", tốn {Fmt.Num(BaPheHd.KT_ENERGY)} tinh lực",
                Small = $"Sang bản đồ phe địch hỏi {Fmt.Num(BaPheHd.KT_N)} Người Truyền Đạo, {Fmt.Num(BaPheHd.KT_BOOKS)} người giữ Kim Cang Kinh. Hỏi nhầm mất nửa sinh lực và gọi {Fmt.Num(BaPheHd.KT_GUARDS)} quân sĩ ra đánh; nhầm càng ít thưởng càng nhiều. Không giới hạn lượt." });
            r.Add(new InfoRow { Label = "Hôm nay", Value = $"Tinh lực {Fmt.Num(Math.Floor(g.TinhLucNow))}/{Fmt.Num(g.TinhLucMax)}" + (g.KtHeld ? " · " + g.KtProgress() : ""),
                Small = c.Mats[BaPheHd.K_QD_PICK] == day ? "Đã nhận túi Quân Đoàn hôm nay." : "Chưa nhận túi Quân Đoàn hôm nay." });
            var tiers = new List<string>(); for (int k = BaPheHd.GX_TIERS.Length - 1; k >= 0; k--) tiers.Add(Fmt.Num(BaPheHd.GX_TIERS[k]));
            int t = BaPheHd.GxTier(g.BpGxd); double low = BaPheHd.GX_TIERS[BaPheHd.GX_TIERS.Length - 1];
            r.Add(new InfoRow { Label = "Tuần này",
                Value = $"Độ cống hiến {Fmt.Num(g.BpGxd)}" + (t >= 0 ? $", đủ mức {Fmt.Num(BaPheHd.GX_TIERS[t])}" : $", cần {Fmt.Num(low)} để lĩnh thưởng") + (g.BpGxdGot ? " · đã lĩnh thưởng" : ""),
                Small = (f >= 0 ? $"Lĩnh ở {BaPheHd.GX_NPC[f]} ({BaPheHd.MAP_NAMES[f]})" : "Lĩnh ở người phát thưởng của thế lực mình") + $" mỗi tuần một lần, theo mức cao nhất đạt được: {string.Join(", ", tiers)}. Sang thứ Hai tính lại từ 0." });
            return r;
        }

        /// <summary>Ô quà của một mức thưởng server: kinh nghiệm, danh vọng thế lực, độ cống hiến, Lôi Viêm Thạch, Hào Hiệp Lệnh, Tín Vật, Thiên Kiêu Lệnh</summary>
        static void TlAward(GiftGroup gr, BpHdAward a)
        {
            if (a.Xp > 0) gr.Gifts.Add(XpGift(0));
            if (a.Dv > 0) gr.Gifts.Add(Tinted(GiftOf(ItemArt.DanhVong(true), "Danh vọng thế lực", a.Dv, BD_FAME)));
            // Độ cống hiến chưa có tranh riêng: tạm mượn tranh Công trạng (giao-dien/the-gioi.md mục Chưa chốt)
            if (a.Gxd > 0) gr.Gifts.Add(Tinted(GiftOf(ItemArt.Get("cong_trang", true), "Độ cống hiến thế lực", a.Gxd, BD_PT)));
            if (a.LoiViem > 0) gr.Gifts.Add(GoodsGift(BaPhe.LOI_VIEM, a.LoiViem));
            if (a.HaoHiep > 0) gr.Gifts.Add(GoodsGift(VanSuc.HAO_HIEP, a.HaoHiep));
            if (a.TinVat > 0) gr.Gifts.Add(GoodsGift(BaPhe.TIN_VAT, a.TinVat));
            if (a.Tkl > 0) gr.Gifts.Add(GoodsGift(ThuongHai.TKL, a.Tkl));
        }

        /// <summary>
        /// DevShot (QuestsPanel.DevSeed "thegioi_tl…"): tl đã vào Đại Lý (danh vọng tối thiểu mốc đầu), độ cống hiến tuần này đủ mức thấp nhất mà
        /// chưa lĩnh; tl0 chưa vào thế lực; tlqd như tl, đồng hồ nhân vật đặt 5 phút sau giờ Quân Đoàn ra của hôm nay. Chỉ để chụp
        /// </summary>
        static void TlSeed(Game g, string k)
        {
            var c = g.C; var m = c.Mats; double day = Economy.DayOf(c.Epoch);
            if (k == "tl0") { m[BaPhe.K_CAMP] = 0; return; }
            if (g.BpCamp == 0) { m[BaPhe.K_CAMP] = 1; m[BaPhe.K_JOIN] = day; }
            int f = g.BpCamp - 1; m[BaPhe.Key(f)] = Math.Max(g.BpPoints(f), BaPhe.TIERS[1] + 400);
            m[BaPheHd.K_GXD] = BaPheHd.GX_TIERS[BaPheHd.GX_TIERS.Length - 2] + 40; m[BaPheHd.K_GXD_WEEK] = NangDong.WeekOf(day); m[BaPheHd.K_GXD_GOT] = 0;
            if (k == "tlqd")
            {
                m[BaPheHd.K_QD_DONE] = 0; if (g.Qd != null && g.Qd.Status != "live") g.Qd = null;
                c.Epoch = BaPheHd.QdStart(day) + 300e3;
            }
        }

        /// <summary>Quà đọc từ Data/BaPheHd: Trí Đoạt Kinh Thư không hỏi nhầm, Quân Đoàn phe thắng, túi Quân Đoàn, cống hiến tuần mức cao nhất</summary>
        static List<GiftGroup> TlGifts(Game g)
        {
            var r = new List<GiftGroup>();
            var kt = new GiftGroup { Title = "Trí Đoạt Kinh Thư", Note = "không hỏi nhầm" }; TlAward(kt, BaPheHd.KT_AWARD[0]); r.Add(kt);
            var qd = new GiftGroup { Title = "Quân Đoàn", Note = "phe thắng nhận" }; TlAward(qd, BaPheHd.QD_AWARD); r.Add(qd);
            var pack = new GiftGroup { Title = "Túi Quân Đoàn", Note = "mỗi ngày một túi" }; TlAward(pack, BaPheHd.QD_PACK); r.Add(pack);
            var gx = new GiftGroup { Title = "Cống hiến tuần", Note = $"mức {Fmt.Num(BaPheHd.GX_TIERS[0])}" }; TlAward(gx, BaPheHd.GX_AWARD[0]); r.Add(gx);
            return r;
        }
    }
}
