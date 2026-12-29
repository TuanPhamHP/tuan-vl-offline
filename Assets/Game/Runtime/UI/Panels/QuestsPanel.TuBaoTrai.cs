using System;
using System.Collections.Generic;
using System.Linq;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Tab con Tụ Bảo Trai của tab Sự Kiện bảng Thế Giới (docs/thiet-ke/tu-bao-trai.md mục 6; chủ dự án chốt 29/12/2026) theo khuôn thẻ Sự kiện
    /// tháng: dải tên (chưa có tranh riêng), lời dẫn của Chủ thương hội (server), các dòng kỳ, lượt tích lũy, cách quay, nguồn Huyền Thạch, danh
    /// vọng, nhóm quà (bảng Thiên Kiêu Lệnh, bảng Huyền Thạch, mốc tích lũy), câu tình trạng và nút Tới nơi đi tới Chủ thương hội gần nhất. Mọi số đọc
    /// từ TuBaoTrai và Game
    /// </summary>
    public sealed partial class QuestsPanel
    {
        void TbtCard(Game g, VisualElement content)
        {
            var st = TbtSt(g); hdKey = HdKeyOf(g, st); hdSec = Math.Floor(g.C.Epoch / 1000);
            var rows = TbtRows(g); var groups = TbtGifts(g);
            var sc = ScrollBox(); detSc = sc;
            sc.Add(Banner(TuBaoTrai.NAME, null, 0, d.Banner, st));
            var body = GearUi.El(); body.style.paddingLeft = body.style.paddingRight = tall ? d.Pad : d.Pad + 14; body.style.paddingTop = sheet ? 8 : 14; body.style.paddingBottom = d.Pad;
            var intro = Lbl(TuBaoTrai.SAY, d.FText + (sheet ? 0 : 1), Theme.TX2); intro.style.whiteSpace = WhiteSpace.Normal; intro.style.marginBottom = sheet ? 4 : 8;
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

        /// <summary>Các dòng của thẻ: kỳ này, lượt tích lũy, cách quay, nguồn Huyền Thạch, danh vọng</summary>
        List<InfoRow> TbtRows(Game g)
        {
            var r = new List<InfoRow>(); var c = g.C; double n = g.TbtCount();
            r.Add(new InfoRow { Label = "Kỳ này", Value = "Tháng " + TuBaoTrai.PeriodName(g.TbtPeriodNow), Small = "Sang tháng thì lượt tích lũy và các mốc đã nhận đặt lại." });
            TbtMilestone next = null; foreach (var m in TuBaoTrai.MILESTONES) if (m.At > n) { next = m; break; }
            r.Add(new InfoRow
            {
                Label = "Lượt tích lũy", Value = $"{Fmt.Num(n)}/{Fmt.Num(TuBaoTrai.MAX)}",
                Small = g.TbtAnyReady() ? "Có mốc đã đạt chờ nhận ở Chủ thương hội." : next != null ? $"Còn {Fmt.Num(next.At - n)} lượt tới mốc {Fmt.Num(next.At)}: {next.Name}." : "Đủ 10.000 lượt, nhận mốc cuối để tích lũy lại.",
            });
            double ht = g.HuyenThachHave(), tk = g.TklHave();
            r.Add(new InfoRow
            {
                Label = "Cách quay", Value = $"1 Huyền Thạch hay {Fmt.Num(TuBaoTrai.COST_IB)} Thiên Kiêu Lệnh một lượt (đang có {Fmt.Num(ht)} Huyền Thạch, {Fmt.Num(tk)} Thiên Kiêu Lệnh)",
                Small = "Huyền Thạch quay bảng miễn phí, món ra khóa, không tính lượt. Thiên Kiêu Lệnh tính lượt, lệnh khóa dùng trước và món ra cũng khóa.",
            });
            // Nhãn nguồn Huyền Thạch: mỗi việc ngày một viên khóa
            var chips = GearUi.El(); chips.style.flexDirection = FlexDirection.Row; chips.style.flexWrap = Wrap.Wrap;
            foreach (var name in TuBaoTrai.SOURCES)
            {
                var chip = Row(); chip.style.marginRight = 6; chip.style.marginBottom = 4; chip.style.paddingLeft = chip.style.paddingRight = 6; chip.style.paddingTop = chip.style.paddingBottom = 2;
                chip.style.backgroundColor = Theme.Col(ROW_BG); GearUi.Bd(chip, Theme.Col(SUB_BD)); Radius(chip, 2);
                chip.Add(Lbl(name, d.FSmall + 1, Theme.TX2)); var nl = Lbl(Fmt.Num(TuBaoTrai.STONE_PER_TASK), d.FSmall + 1, "#ffe6a8", true); nl.style.marginLeft = 5; chip.Add(nl);
                chips.Add(chip);
            }
            r.Add(new InfoRow { Label = "Huyền Thạch", Extra = chips, Small = "Mỗi lần trả một việc ngày kể trên được 1 Huyền Thạch khóa." });
            bool open = g.DvOpen(TuBaoTrai.DV);
            r.Add(new InfoRow
            {
                Label = "Danh vọng", Value = $"Mỗi lượt +{Fmt.Num(TuBaoTrai.FAME_FREE)} (Huyền Thạch), +{Fmt.Num(TuBaoTrai.FAME_IB)} (Thiên Kiêu Lệnh) danh vọng {DanhVong.FACTIONS[TuBaoTrai.DV].Name}",
                Small = open ? $"Đang có {Fmt.Num(g.DvPoints(TuBaoTrai.DV))} ({DanhVong.TierName(g.DvPoints(TuBaoTrai.DV))})." : TuBaoTrai.SAY_DV_LOCKED,
            });
            return r;
        }

        /// <summary>Ô quà của một dòng bảng quay (món hàng hay bình thuốc)</summary>
        static Gift TbtGift(TbtAward a)
        {
            if (a.Id != null) return GoodsGift(a.Id, a.N);
            var kv = a.Pot.Split(',')[0].Split(':');
            return Tinted(GiftOf(ItemArt.Pot(kv[0], int.Parse(kv[1]), true), a.Name, a.N, BD_POT));
        }
        /// <summary>Một bảng quay: các dòng có trọng số ở cột đó, nặng (hay ra) trước, tối đa 12 ô</summary>
        static void TbtTable(GiftGroup gr, TbtAward[] t, bool ib)
        {
            foreach (var a in t.Where(x => x.W(ib) > 0).OrderByDescending(x => x.W(ib)).Take(12)) gr.Gifts.Add(TbtGift(a));
        }

        /// <summary>Nhóm quà: bảng Thiên Kiêu Lệnh, bảng Huyền Thạch (mỗi bảng 12 món hay ra nhất), mốc tích lũy (mốc đã nhận mờ viền)</summary>
        List<GiftGroup> TbtGifts(Game g)
        {
            var r = new List<GiftGroup>(); var t = g.TbtTable;
            var ib = new GiftGroup { Title = "Bảng Thiên Kiêu Lệnh", Note = "mỗi lượt một món" }; TbtTable(ib, t, true); r.Add(ib);
            var fr = new GiftGroup { Title = "Bảng Huyền Thạch", Note = "mỗi lượt một món, khóa" }; TbtTable(fr, t, false); r.Add(fr);
            var mile = new GiftGroup { Title = "Mốc tích lũy", Note = "lượt Thiên Kiêu Lệnh" };
            for (int i = 0; i < TuBaoTrai.MILESTONES.Length; i++)
            {
                var ms = TuBaoTrai.MILESTONES[i]; Gift gf;
                if (ms.Id != null) gf = GoodsGift(ms.Id, ms.N);
                else if (ms.Pearl > 0) gf = GoodsGift(ThuongHai.Unid(ms.Pearl, false), 1);
                else gf = Tinted(GiftOf(ItemArt.Goods(KimXa.BAG, true), ms.Name, 1, Theme.QHex(4)));
                gf.Note = $"Tích lũy {Fmt.Num(ms.At)} lượt: {ms.Name}" + (g.TbtClaimed(i) ? " (đã nhận)" : "");
                if (g.TbtClaimed(i)) { gf.Bd = WAIT; gf.Bw = 1; gf.Tint = false; }
                mile.Gifts.Add(gf);
            }
            r.Add(mile);
            return r;
        }

        /// <summary>Nhãn trên dải tên và câu tình trạng ở chân thẻ (chọn dòng đầu tiên đúng); Key đổi thì dựng lại</summary>
        HdSt TbtSt(Game g)
        {
            var s = new HdSt(); double n = g.TbtCount(), ht = g.HuyenThachHave(), tk = g.TklHave(); bool ready = g.TbtAnyReady();
            s.Tag = "Kỳ " + TuBaoTrai.PeriodName(g.TbtPeriodNow); s.TagOn = true;
            if (ready) { s.Status = "Có thưởng tích lũy chờ nhận. Tới Chủ thương hội để nhận."; s.Tone = 1; }
            else if (n >= TuBaoTrai.MAX) { s.Status = TuBaoTrai.SAY_MAX; s.Tone = 1; }
            else if (ht >= 1 || tk >= 1) s.Status = $"Đang có {Fmt.Num(ht)} Huyền Thạch, {Fmt.Num(tk)} Thiên Kiêu Lệnh. Tới Chủ thương hội để quay.";
            else { s.Status = "Chưa có Huyền Thạch hay Thiên Kiêu Lệnh. Trả việc ngày Lương Sơn, Vạn Kiếm Trũng, Địa Huyền Cung để nhận Huyền Thạch."; s.Tone = 3; }
            var npc = g.ThuongHoiNear(); s.CanGo = npc != null;
            if (npc != null) { string id = npc.Id; s.Go = () => App.GoNpcAt(id); }
            s.Key = $"tbt{g.TbtPeriodNow}:{n}:{ht}:{tk}:{(ready ? 1 : 0)}:{(g.DvOpen(TuBaoTrai.DV) ? 1 : 0)}";
            return s;
        }

        /// <summary>DevShot ("thegioi_tbt…"): mở tab Tụ Bảo Trai; đuôi "moc" đặt 520 lượt (mốc 100, 500 chờ nhận), không đuôi thì 37 lượt, 12 Huyền Thạch</summary>
        static void TbtSeed(Game g, string k)
        {
            var c = g.C; Tab = T_SK; SubOf[T_SK] = SK_TBT; DevTip = null;
            if (g.Testing != null) { devTesting = g.Testing; g.Testing = null; }
            c.Mats[TuBaoTrai.K_VER] = g.TbtPeriodNow; c.Mats[TuBaoTrai.K_N] = k.EndsWith("moc", StringComparison.Ordinal) ? 520 : 37; c.Mats.Delete(TuBaoTrai.K_GOT);
            c.Mats[Shops.MatKey(TuBaoTrai.HUYEN_THACH, true)] = 12;
            g.Rev++;
        }
    }
}
