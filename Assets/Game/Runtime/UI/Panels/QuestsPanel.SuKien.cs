using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab lớn Sự Kiện của bảng Thế Giới (docs/thiet-ke/giao-dien/su-kien-thang.md mục 3; chủ dự án chốt đặt ở Thế Giới > Sự Kiện): một thẻ chiếm
    /// hết bề ngang (chưa có cột tab con vì mới có một sự kiện), tranh nền theo tháng, lời dẫn theo tháng, các dòng thông tin, nhóm quà, câu tình
    /// trạng và nút Tới nơi đi tới Liên Chi ở Biện Kinh. Mọi số đọc từ SuKienThang; chữ ở Data/SuKienThangTalk.cs
    /// </summary>
    public sealed partial class QuestsPanel
    {
        /// <summary>NPC Liên Chi (Biện Kinh)</summary>
        const string SK_NPC = "jx200_lienchi";
        /// <summary>Dải tranh của thẻ: máy tính 250, màn ngang 112 (thẻ rộng hơn tab Hoạt động); màn dọc như các thẻ khác</summary>
        float SkBannerH => !sheet ? 250 : tall ? d.Banner : 112;

        static (int Month, int Day, int Days) SkNow(Game g)
        {
            var t = DateTimeOffset.FromUnixTimeMilliseconds((long)g.C.Epoch).ToOffset(TimeSpan.FromHours(Economy.TZ_OFFSET_H));
            return (t.Month, t.Day, DateTime.DaysInMonth(t.Year, t.Month));
        }
        static bool SkLvlOk(Game g) => g.C.Rebirth * 100 + g.C.Lvl >= SuKienThang.LVL;
        static double SkHave(Game g, string id) => g.GoodsHave(id, true) + g.GoodsHave(id, false);

        void SuKien(Game g, VisualElement content)
        {
            var (m, _, _) = SkNow(g); var st = SkSt(g); hdKey = HdKeyOf(g, st); hdSec = Math.Floor(g.C.Epoch / 1000);
            var rows = SkRows(g); var groups = SkGifts(g);
            var sc = ScrollBox(); detSc = sc;
            sc.Add(Banner(string.Format(SuKienThangTalk.BANNER, m), "su_kien_" + m.ToString("00"), SuKienThangTalk.BannerAnchor(m) * 100, SkBannerH, st));
            var body = GearUi.El(); body.style.paddingLeft = body.style.paddingRight = tall ? d.Pad : d.Pad + 14; body.style.paddingTop = sheet ? 8 : 14; body.style.paddingBottom = d.Pad;
            var intro = Lbl(SuKienThangTalk.CARD[m] + " " + SuKienThangTalk.GUIDE, d.FText + (sheet ? 0 : 1), Theme.TX2); intro.style.whiteSpace = WhiteSpace.Normal; intro.style.marginBottom = sheet ? 4 : 8;
            if (tall)
            {
                body.Add(intro);
                for (int r = 0; r < rows.Count; r++) { if (r == 1) { var gb = GiftBox(groups); gb.style.marginTop = 6; gb.style.marginBottom = 6; body.Add(gb); } body.Add(RowEl(rows[r], true)); }
            }
            else
            {
                var two = GearUi.El(); two.style.flexDirection = FlexDirection.Row; two.style.alignItems = Align.FlexStart;
                var left = GearUi.El(); left.style.flexGrow = 1; left.style.flexShrink = 1; left.style.flexBasis = 0; left.style.minWidth = 0; left.style.marginRight = sheet ? 10 : 22;
                left.Add(intro);
                for (int r = 0; r < rows.Count; r++) left.Add(RowEl(rows[r], true));
                two.Add(left);
                var gb = GiftBox(groups); gb.style.width = d.GiftW; gb.style.flexShrink = 0; two.Add(gb);
                body.Add(two);
            }
            sc.Add(body);
            content.Add(sc);
            content.Add(FootEl(new Foot { Status = st.Status, Tone = st.Tone, CanGo = st.CanGo && !g.Dead, Go = st.Go }));
            UiB.Restore(sc, detKeep);
        }

        /// <summary>Các dòng của thẻ (mục 3): tháng này, thời gian, đã dùng, kiếm hộp, điều kiện</summary>
        List<InfoRow> SkRows(Game g)
        {
            var (m, _, days) = SkNow(g); var mo = g.SktNow; var r = new List<InfoRow>();
            r.Add(new InfoRow { Label = SuKienThangTalk.ROW_MONTH, Value = mo.Name, Small = SuKienThangTalk.CARD_SMALL[m] });
            r.Add(new InfoRow { Label = SuKienThangTalk.ROW_TIME, Value = string.Format(SuKienThangTalk.ROW_TIME_V, days, m), Small = SuKienThangTalk.ROW_TIME_S });
            var used = GearUi.El();
            for (int k = 0; k < 3; k++) used.Add(Lbl($"{mo.Items[3 + k].Name} {Fmt.Num(g.SktUsed(k))}/{Fmt.Num(SuKienThang.MaxUse(k))}", d.FText, "#e6eef0"));
            r.Add(new InfoRow { Label = SuKienThangTalk.ROW_USED, Extra = used, Small = Hud.SktNextLine(g, mo, SkLvlOk(g), false) });
            // Nhãn nguồn hộp: tên nguồn và số hộp mỗi lần (SRC_* nhân BOX_MUL)
            var chips = GearUi.El(); chips.style.flexDirection = FlexDirection.Row; chips.style.flexWrap = Wrap.Wrap;
            double mul = SuKienThang.BOX_MUL;
            foreach (var (name, n) in new (string, double)[]
            {
                (string.Format(SuKienThangTalk.SRC_ONLINE, Fmt.Num(TuiQua.ONLINE_MIN)), SuKienThang.SRC_ONLINE), (SuKienThangTalk.SRC_DUN, SuKienThang.SRC_DUN),
                (SuKienThangTalk.SRC_TNT, SuKienThang.SRC_TNT), (SuKienThangTalk.SRC_SECT, SuKienThang.SRC_SECT),
                // Thương Hội trao đúng ThuongHoi.SK_BOX hộp, không nhân BOX_MUL (chủ dự án chốt 29/12/2026): chia trước để nhãn hiện đúng số
                (SuKienThangTalk.SRC_TH, ThuongHoi.SK_BOX / mul), (SuKienThangTalk.SRC_CT, SuKienThang.SRC_CT * LatVat.KsgRate(0, false)),
                (SuKienThangTalk.SRC_CT_WIN, SuKienThang.SRC_CT * LatVat.KsgRate(0, true)),
 (SuKienThangTalk.SRC_WB_KILL, SuKienThang.SRC_WB_KILL), (SuKienThangTalk.SRC_WB_SMALL, SuKienThang.SRC_WB_SMALL),
                (SuKienThangTalk.SRC_WB_BIG, SuKienThang.SRC_WB_BIG), (SuKienThangTalk.SRC_PLANT, SuKienThang.SRC_PLANT_SMALL), (SuKienThangTalk.SRC_PLANT_BIG, SuKienThang.SRC_PLANT_BIG),
            })
            {
                var chip = Row(); chip.style.marginRight = 6; chip.style.marginBottom = 4; chip.style.paddingLeft = chip.style.paddingRight = 6; chip.style.paddingTop = chip.style.paddingBottom = 2;
                chip.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(chip, Theme.Col(SUB_BD)); Radius(chip, 2);
                chip.Add(Lbl(name, d.FSmall + 1, Theme.TX2)); var nl = Lbl(Fmt.Num(n * mul), d.FSmall + 1, "#ffe6a8", true); nl.style.marginLeft = 5; chip.Add(nl);
                chips.Add(chip);
            }
            r.Add(new InfoRow { Label = SuKienThangTalk.ROW_BOX, Extra = chips, Small = SuKienThangTalk.ROW_BOX_S });
            r.Add(new InfoRow { Label = SuKienThangTalk.ROW_COND, Value = string.Format(SuKienThangTalk.ROW_COND_V, Fmt.Num(SuKienThang.LVL)), Small = SuKienThangTalk.ROW_COND_S });
            return r;
        }

        /// <summary>
        /// Ô quà của một dòng thưởng (món, điểm Phong Hoa, danh vọng, điểm sư môn, công trạng, kinh nghiệm cộng thẳng Exp); bình thuốc, tiền, kinh
        /// nghiệm quy đổi Xp thì null
        /// </summary>
        static Gift SkAwardGift(SktAward a)
        {
            if (a.Id != null) return GoodsGift(a.Id, a.N);
            if (a.Exp > 0) return XpGift(a.Exp);
            if (a.Ph > 0) return Tinted(GiftOf(ItemArt.Get("diem_phong_hoa", true), "Điểm Phong Hoa", a.Ph, BD_FAME));
            if (a.Fame > 0) return Tinted(GiftOf(ItemArt.DanhVong(true), "Danh vọng", a.Fame, BD_FAME));
            if (a.Sumon > 0) return Tinted(GiftOf(ItemArt.SuMon(true), "Điểm sư môn", a.Sumon, BD_SUMON));
            if (a.Merit > 0) return Tinted(GiftOf(ItemArt.Get("cong_trang", true), "Công trạng", a.Merit, BD_PT));
            // Chân khí, lịch luyện, mật tịch siêu cấp lưu phái (mon-chua-co.md mục 3): mượn icon Tụ Linh Hoàn, Chân Võ Hồn Thạch, bìa mật tịch siêu cấp
            if (a.Qi > 0) return Tinted(GiftOf(ItemArt.Goods(KinhMach.TU_LINH_HOAN, true), "Chân khí", a.Qi, BD_PT));
            if (a.Ll > 0) return Tinted(GiftOf(ItemArt.Goods(ChanVoData.HON_THACH, true), "Lịch luyện", a.Ll, BD_PT));
            if (a.Book) return GiftOf(ItemArt.Get(ItemLooks.MatTichArt(3), true), "Mật tịch siêu cấp lưu phái", 1, Theme.QHex(3));
            return null;
        }
        /// <summary>Nhóm một bảng thưởng: kinh nghiệm gộp một ô không ghi số, món phẩm cao trước, bỏ bình thuốc, tối đa 12 ô (the-gioi.md mục 4)</summary>
        static void SkTable(GiftGroup gr, SktAward[] t)
        {
            bool xp = false; var items = new List<(int Q, Gift G)>();
            foreach (var a in t)
            {
                if (a.Xp > 0 || a.XpLv > 0) { xp = true; continue; }
                var gf = SkAwardGift(a); if (gf == null) continue;
                items.Add((a.Id != null ? ItemLooks.Goods(a.Id)?.Quality ?? 0 : 1, gf));
            }
            items.Sort((x, y) => y.Q.CompareTo(x.Q));
            if (xp) gr.Gifts.Add(XpGift(0));
            foreach (var x in items) { if (gr.Gifts.Count >= 12) break; gr.Gifts.Add(x.G); }
        }

        /// <summary>Nhóm quà (mục 3): Hộp, hai bánh thường (AWARD1), bánh C (AWARD2), mốc bánh C (MILESTONES), quà dùng đủ 1.200, 2.000, 5.000, 8.000 (GIFTS)</summary>
        List<GiftGroup> SkGifts(Game g)
        {
            var mo = g.SktNow; var r = new List<GiftGroup>();
            var box = new GiftGroup { Title = ItemLooks.Goods(SuKienThang.HOP)?.Name, Note = SuKienThangTalk.G_BOX_NOTE };
            for (int i = 1; i <= 4; i++) { var gf = GoodsGift(i < 4 ? mo.Mat(i) : SuKienThang.TDN, 1); gf.NoNum = true; box.Gifts.Add(gf); }
            r.Add(box);
            var ab = new GiftGroup { Title = SuKienThangTalk.G_AB, Note = SuKienThangTalk.G_EACH }; SkTable(ab, SuKienThang.AWARD1); r.Add(ab);
            var cc = new GiftGroup { Title = mo.Items[5].Name, Note = SuKienThangTalk.G_EACH }; SkTable(cc, SuKienThang.AWARD2); r.Add(cc);
            var mile = new GiftGroup { Title = string.Format(SuKienThangTalk.G_MILE, mo.Items[5].Name), Note = SuKienThangTalk.G_MILE_NOTE };
            double uC = g.SktUsed(2);
            foreach (var ms in SuKienThang.MILESTONES)
            {
                var gf = SkAwardGift(ms.A); if (gf == null) continue;
                gf.Note = string.Format(SuKienThangTalk.G_MILE_TIP, Fmt.Num(ms.At), mo.Items[5].Name, Hud.SktMilestoneText(ms.At));
                if (uC >= ms.At) { gf.Bd = WAIT; gf.Bw = 1; gf.Tint = false; }
                mile.Gifts.Add(gf);
            }
            r.Add(mile);
            // Mỗi mốc quà (2.000, 5.000) một nhóm gộp quà bánh A và bánh B; dòng giống hệt nhau (quà 5.000 hai loại như nhau) chỉ hiện một ô
            var ats = new List<double>(); foreach (var at in SuKienThang.GIFT_AT) if (!ats.Contains(at)) ats.Add(at);
            foreach (var at in ats)
            {
                var gift = new GiftGroup { Title = string.Format(SuKienThangTalk.G_GIFT, Fmt.Num(at)), Note = SuKienThangTalk.G_GIFT_NOTE }; var seen = new HashSet<string>();
                for (int i = 0; i < SuKienThang.GIFTS.Length; i++)
                    if (SuKienThang.GIFT_AT[i] == at)
                        foreach (var a in SuKienThang.GIFTS[i])
                        {
                            if (!seen.Add($"{a.Id}|{a.N}|{a.Exp}|{a.Fame}|{a.Sumon}|{a.Ph}|{a.Merit}|{a.Money}")) continue;
                            var gf = SkAwardGift(a); if (gf != null) gift.Gifts.Add(gf);
                        }
                r.Add(gift);
            }
            return r;
        }

        /// <summary>Có quà dùng đủ 2.000, 5.000 chờ nhận</summary>
        static bool SkGiftWaiting(Game g) => g.SktGiftNext() >= 0;
        /// <summary>Chấm đỏ ở tab Sự Kiện và nút Thế Giới trên HUD: có quà 2.000, 5.000 chờ nhận, hay có mốc Tụ Bảo Trai chờ nhận</summary>
        static bool SkDot(Game g) => SkGiftWaiting(g) || g.TbtAnyReady();
        /// <summary>Chấm đỏ của từng tab con Sự Kiện</summary>
        static bool SkSubDot(Game g, int i) => i == SK_TBT ? g.TbtAnyReady() : SkGiftWaiting(g);
        /// <summary>Trạng thái của tab con Sự Kiện đang xem (nhãn trên tranh, câu tình trạng, nút Tới nơi)</summary>
        HdSt SkCurSt(Game g) => SubOf[T_SK] == SK_TBT ? TbtSt(g) : SkSt(g);

        /// <summary>Nhãn trên tranh và câu tình trạng ở chân thẻ (chọn dòng đầu tiên đúng); Key đổi thì dựng lại</summary>
        HdSt SkSt(Game g)
        {
            var (m, day, days) = SkNow(g); var s = new HdSt(); bool lvl = SkLvlOk(g); double box = SkHave(g, SuKienThang.HOP); int left = days - day;
            s.Tag = !lvl ? string.Format(SuKienThangTalk.TAG_LVL, Fmt.Num(SuKienThang.LVL)) : left <= 0 ? SuKienThangTalk.TAG_LAST : string.Format(SuKienThangTalk.TAG_DAYS, left);
            s.TagOn = lvl;
            if (!lvl) { s.Status = string.Format(SuKienThangTalk.ST_LVL, Fmt.Num(SuKienThang.LVL), Fmt.Num(g.C.Lvl)); s.Tone = 2; }
            else if (SkGiftWaiting(g)) { s.Status = string.Format(SuKienThangTalk.ST_GIFT, Fmt.Num(SuKienThang.GIFT_AT[g.SktGiftNext()])); s.Tone = 1; }
            else if (box >= 1) s.Status = string.Format(SuKienThangTalk.ST_BOX, Fmt.Num(box));
            else s.Status = SuKienThangTalk.ST_IDLE;
            s.CanGo = lvl && World.Npc(SK_NPC) != null;
            if (s.CanGo) s.Go = () => App.GoNpcAt(SK_NPC);
            var taken = new System.Text.StringBuilder(); for (int i = 0; i < SuKienThang.GIFTS.Length; i++) taken.Append(g.SktGiftTaken(i) ? '1' : '0');
            s.Key = $"sk{m}:{day}:{box}:{g.SktUsed(0)}:{g.SktUsed(1)}:{g.SktUsed(2)}:{taken}";
            return s;
        }

        /// <summary>
        /// DevShot ("thegioi_sk…"): mở tab Sự Kiện với tiến độ dựng sẵn. Số sau "sk" là tháng (đặt đồng hồ nhân vật vào trưa ngày 15 tháng đó,
        /// không có thì tháng đang chạy); đuôi "qua" là đủ 2.000 bánh A chờ nhận quà, "lv" là nhân vật cấp 50, "het" là ngày cuối tháng, không hộp
        /// </summary>
        static void SkSeed(Game g, string k)
        {
            var c = g.C; Tab = T_SK; SubOf[T_SK] = SK_THANG; DevTip = null;
            if (g.Testing != null) { devTesting = g.Testing; g.Testing = null; }
            int n = 2; while (n < k.Length && char.IsDigit(k[n])) n++;
            int mo = n > 2 ? int.Parse(k.Substring(2, n - 2)) : 0; string tail = k.Substring(n);
            if (mo >= 1 && mo <= 12 || tail == "het")
            {
                if (mo < 1 || mo > 12) mo = g.SktMonthNow;
                int day = tail == "het" ? DateTime.DaysInMonth(2026, mo) : 15;
                c.Epoch = (new DateTime(2026, mo, day, 12, 0, 0, DateTimeKind.Utc).AddHours(-Economy.TZ_OFFSET_H) - DateTime.UnixEpoch).TotalMilliseconds;
            }
            g.SktExpire();
            if (devLvl > 0) { c.Lvl = devLvl; devLvl = 0; }
            // Cảnh "Cần cấp": dưới mốc tham gia 10 cấp, theo SuKienThang.LVL để đổi mốc không phải sửa lại
            if (tail == "lv") { devLvl = c.Lvl; c.Lvl = SuKienThang.LVL - 10; }
            else if (!SkLvlOk(g)) { devLvl = c.Lvl; c.Lvl = 90; }
            var m = c.Mats;
            m[SuKienThang.K_A] = tail == "qua" ? SuKienThang.GIFT_REQ : 1240; m[SuKienThang.K_B] = 860; m[SuKienThang.K_C] = 420; m[SuKienThang.K_GIFT] = 0;
            m[Shops.MatKey(SuKienThang.HOP, false)] = tail == "het" ? 0 : 37;
            g.Rev++;
        }
    }
}
