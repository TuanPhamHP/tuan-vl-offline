using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;
using UnityEngine.UIElements;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Hội thoại Bát Quái (Sim/Game.BatQuai*.cs; luật docs/thiet-ke/bat-quai.md): Công Dã (Tương Dương, Dương Châu, Đại Lý) tặng Tụ Linh Đỉnh, Bảo
    /// Điển, hợp bộ, tách bộ với vật thêm vào; Thần Du Chân Nhân (Biện Kinh, Thành Đô, Tuyền Châu) kích hoạt món Bát Quái đang mặc theo bảng vật tiêu
    /// của server.
    /// Chỉ đọc state, bấm là gọi lệnh của Game; kết quả hiện ở dòng đầu (npcSay)
    /// </summary>
    public sealed partial class Hud
    {
        /// <summary>Bấm một lệnh Bát Quái: thành công thì câu kết quả của lõi lên dòng đầu, không thì lý do đỏ</summary>
        void BqDo(Func<bool> act, Func<string> why, Game g)
        {
            if (act()) { npcSay = g.BqLastText; npcBad = false; } else { npcSay = why(); npcBad = true; }
            npcRev = -1;
        }

        /// <summary>Vật thêm vào đang đặt ở hội thoại Công Dã (id món hàng → số món; trạng thái giao diện, không vào save)</summary>
        readonly JsMap<double> bqAdd = new JsMap<double>();
        /// <summary>Hợp bộ, tách bộ và rút Linh thạch (Khảm) dùng chung một bộ vật thêm vào (kẹp theo số đang có mỗi lần dựng)</summary>
        JsMap<double> BqAdd(Game g)
        {
            foreach (var v in BatQuai.VALUE_ITEMS) bqAdd[v.Id] = Math.Max(0, Math.Min(bqAdd[v.Id], g.GoodsHave(v.Id, true) + g.GoodsHave(v.Id, false)));
            return bqAdd;
        }

        void BqCongDaBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet;
            Say(BatQuaiTalk.CD_SAY);
            if (!g.BqHasDinh)
            {
                var w = g.BqDinhGiveWhy();
                if (w == null) sh.Task(BatQuaiTalk.CD_DINH).Gold("Nhận Tụ Linh Đỉnh", () => BqDo(g.BqDinhGive, g.BqDinhGiveWhy, g));
                else Why(w);
            }
            else
            {
                var parts = new System.Collections.Generic.List<string>();
                for (int lv = 1; lv <= 7; lv++) if (g.BqLuot(lv) > 0) parts.Add($"cấp {lv}: {Fmt.Num(g.BqLuot(lv))}");
                Say("Tụ Linh Đỉnh của ngươi đang giữ lượt Linh thạch (Khảm) " + (parts.Count > 0 ? string.Join(", ", parts) : "trống") + ". Mở Tụ Linh Đỉnh ở Túi đồ để lấy viên.");
            }
            if (!g.BqHasBaoDien) sh.Choice("Lãnh Bát Quái Bảo Điển", () => BqDo(g.BqBaoDienGive, g.BqBaoDienWhy, g), sub: BatQuaiTalk.CD_BAO_DIEN, why: g.BqBaoDienWhy(), pic: ItemArt.Goods(BatQuai.BAO_DIEN, true), q: 2);
            var add = BqAdd(g);
            BqAddBox(g, add, Say);
            BqComposeBox(g, add, Say);
            BqDeposeBox(g, add, Say);
            BqRound4Box(g, add, Say, Why);
        }

        /// <summary>Vật thêm vào: giá trị hiện tại, mỗi loại đang có một nút thêm, một nút bỏ hết (itemvalue.txt, engine 0x9fafe2)</summary>
        void BqAddBox(Game g, JsMap<double> add, Action<string> Say)
        {
            var sh = npcSheet; var have = new System.Collections.Generic.List<string>(); var put = new System.Collections.Generic.List<string>();
            foreach (var v in BatQuai.VALUE_ITEMS)
            {
                double own = g.GoodsHave(v.Id, true) + g.GoodsHave(v.Id, false); if (own <= 0) continue;
                string name = ItemLooks.Goods(v.Id).Name; have.Add(name);
                if (add[v.Id] > 0) put.Add($"{Fmt.Num(add[v.Id])} {name}");
                var id = v.Id;
                if (add[v.Id] < own) sh.Choice($"Thêm 1 {name} ({Fmt.Num(add[v.Id])}/{Fmt.Num(own)})", () => { bqAdd[id] = bqAdd[id] + 1; npcRev = -1; }, sub: $"Giá trị {Fmt.Num(v.Value)} mỗi món, tổng không quá {Fmt.Num(v.Max)}.", pic: ItemArt.Goods(v.Id, true), q: 2);
            }
            if (have.Count == 0) { Say(BatQuaiTalk.CD_ADD_NONE); return; }
            Say($"Vật thêm vào: {(put.Count > 0 ? string.Join(", ", put) : "chưa đặt")}, giá trị {Fmt.Num(BatQuai.Value(add))}. " + BatQuaiTalk.CD_ADD);
            if (put.Count > 0) sh.Choice("Bỏ hết vật thêm vào", () => { foreach (var v in BatQuai.VALUE_ITEMS) bqAdd[v.Id] = 0; npcRev = -1; });
        }

        /// <summary>Hợp bộ: mỗi bộ đã đủ bốn món một nút, dòng phụ ghi bốn món, trung bình cấp quẻ và khoảng cấp dòng bộ theo giá trị đang đặt</summary>
        void BqComposeBox(Game g, JsMap<double> add, Action<string> Say)
        {
            var sh = npcSheet; int shown = 0; double v = BatQuai.Value(add);
            foreach (var s in BatQuai.SUITS)
            {
                var pick = g.BqSuitPick(s); bool full = true; foreach (var it in pick) if (it == null) full = false;
                if (!full) continue;
                shown++; int sid = s.Id; int avg = BatQuai.SuitAvg(pick); var (lo, hi) = BatQuai.SuitSpan(v, avg, 1);
                var names = new System.Collections.Generic.List<string>(); foreach (var it in pick) names.Add(Items.ItemName(it));
                string sub = string.Join(", ", names) + $". Trung bình cấp quẻ {avg}" + (lo > 0 ? $", mỗi dòng bộ cấp {lo} tới {hi}." : ".");
                sh.Choice($"Hợp thành {s.Name}", () => BqDo(() => g.BqCompose(sid, bqAdd), () => g.BqComposeWhy(sid, bqAdd), g), sub: sub, why: g.BqComposeWhy(sid, add), pic: ItemArt.Of(pick[1], true), q: 4);
            }
            if (shown == 0) Say(BatQuaiTalk.CD_SUIT_NONE);
        }

        /// <summary>Tách bộ: mỗi nhóm bộ đang mặc hay trong hành trang một nút, dòng phụ ghi tỉ lệ mất món theo giá trị đang đặt</summary>
        void BqDeposeBox(Game g, JsMap<double> add, Action<string> Say)
        {
            var sh = npcSheet; var seen = new System.Collections.Generic.List<double>(); var c = g.C; double v = BatQuai.Value(add); var p = BatQuai.ScatterP(v);
            var all = new System.Collections.Generic.List<Item>(); foreach (var sl in BatQuai.PART_SLOT) if (c.Equip[sl]?.Bs != null) all.Add(c.Equip[sl]); foreach (var it in c.Bag) if (it.Bs != null) all.Add(it);
            foreach (var it in all)
            {
                if (seen.Contains(it.Bs.G)) continue; seen.Add(it.Bs.G); var x = it; var s = BatQuai.Suit(it.Bs.S);
                string sub = p == null ? "" : $"Giá trị {Fmt.Num(v)}: mất 1 món {Fmt.Num(p[0])}%, 2 món {Fmt.Num(p[1])}%, 3 món {Fmt.Num(p[2])}%, không mất {Fmt.Num(Math.Max(0, 100 - p[0] - p[1] - p[2]))}%.";
                sh.Choice($"Tách {s?.Name ?? "bộ Bát Quái"} ({Fmt.Num(g.BqSuitGroup(it).Count)} món)", () => BqDo(() => g.BqDepose(x, bqAdd), () => g.BqDeposeWhy(x, bqAdd), g), sub: sub, why: g.BqDeposeWhy(x, add), pic: ItemArt.Of(x, true), q: x.Q);
            }
            if (seen.Count > 0) Say(BatQuaiTalk.CD_DEPOSE);
        }

        /// <summary>Phần vòng 4 (rút Linh thạch (Khảm), Thiên Cơ Toàn, hợp thành) dựng ở HudBatQuai.Rut.cs; vòng 3 để trống</summary>
        partial void BqRound4Box(Game g, JsMap<double> add, Action<string> Say, Action<string> Why);

        void BqThanDuBox(Game g, Action<string> Say, Action<string> Why)
        {
            var sh = npcSheet; var c = g.C;
            Say(BatQuaiTalk.TD_SAY);
            if (!KimXa.LvlOk(BatQuai.ACT_LVL, c.Lvl, c.Rebirth)) { Why($"Cấp {Fmt.Num(BatQuai.ACT_LVL)} trở lên mới kích hoạt được lực bát quái của trang bị."); return; }
            int shown = 0;
            foreach (var slot in BatQuai.PART_SLOT)
            {
                var it = c.Equip[slot]; if (!BatQuai.Is(it)) continue;
                shown++; string s0 = slot; int gua = BatQuai.Gua(it); string part = BatQuai.PART_NAME[BatQuai.PartOf(slot)];
                if (BatQuai.IsVo(it)) { BqVoRow(g, s0, it, part); continue; }
                string sub;
                if (it.Kh == true) sub = $"Quẻ {BatQuai.GuaText(gua)} cấp {BatQuai.GuaLv(it)}, đã kích hoạt.";
                else if (gua < 0) sub = $"Chưa thành trang bị Bát Quái: linh khí {Fmt.Num(BatQuai.LkSum(it))}/{Fmt.Num(it.Lk ?? 0)}, {BatQuai.HaoN(it)}/{BatQuai.HAO} hào.";
                else
                {
                    var (n, extra, en) = BatQuai.ActCost(it.Lk ?? 0, gua);
                    sub = $"Quẻ {BatQuai.GuaText(gua)} cấp {BatQuai.GuaLv(it)}, linh khí {Fmt.Num(it.Lk ?? 0)}. Tốn " + (n <= 0 && extra == null ? "không gì (miễn phí)" : $"{Fmt.Num(n)} {ItemLooks.Goods(BatQuai.VONG[gua]).Name}" + (extra != null ? $" và {Fmt.Num(en)} {ItemLooks.Goods(extra).Name}" : "")) + ".";
                }
                sh.Choice($"Kích hoạt {part}: {Items.ItemName(it)}", () => BqDo(() => g.BqAct(s0), () => g.BqActWhy(s0), g), sub: sub, why: it.Kh == true ? null : g.BqActWhy(s0),
                    pic: ItemArt.Of(it, true), q: it.Q, enabled: it.Kh != true);
            }
            if (shown == 0) Say(BatQuaiTalk.TD_NONE);
        }

        /* ---------- Đồ [Vô]: chọn quẻ và ba dòng quẻ kép cấp 8 (chủ dự án chốt 02/01/2027) ---------- */
        /// <summary>Ô đồ [Vô] đang mở bộ chọn (null là đóng), quẻ đang chọn, nhóm dòng đang xem (quẻ món nhận), các dòng đã chọn (trạng thái giao diện, không vào save)</summary>
        string bqVoSlot; int bqVoGua = -1, bqVoGrp; readonly List<int> bqVoSel = new List<int>();
        /// <summary>DevShot: ô đồ [Vô] mở sẵn bộ chọn (quẻ Ly, hai dòng đã chọn) ở lần dựng hội thoại Thần Du kế tiếp</summary>
        public static string DevBqVo;

        /// <summary>
        /// Một dòng đồ [Vô] ở hội thoại Thần Du: chưa đủ bốn viên thì ghi còn thiếu gì; đủ thì nút Kích hoạt (đã kích hoạt là Chọn lại) mở, đóng bộ chọn
        /// ngay dưới, nạp sẵn quẻ và dòng đang có
        /// </summary>
        void BqVoRow(Game g, string slot, Item it, string part)
        {
            var sh = npcSheet; string name = Items.ItemName(it);
            if (!BatQuai.VoFull(it))
            {
                sh.Choice($"Kích hoạt {part}: {name}", () => { }, sub: $"Chưa đủ: linh khí {Fmt.Num(BatQuai.LkSum(it))}/{Fmt.Num(BatQuai.LK_VO)}, {BatQuai.HaoN(it)}/{BatQuai.HAO_VO} hào. Khảm đủ bốn Linh thạch (Khảm), tổng linh khí {Fmt.Num(BatQuai.LK_VO)} thì chọn quẻ được.",
                    pic: ItemArt.Of(it, true), q: it.Q, enabled: false);
                return;
            }
            bool on = it.Kh == true; var cur = Game.BqVoLines(it);
            if (DevBqVo == slot)
            {
                DevBqVo = null; bqVoSlot = slot; bqVoGua = bqVoGrp = BatQuai.LI; bqVoSel.Clear();
                for (int h = 0; h < 8 && bqVoSel.Count < 2; h++) if (BatQuai.TwinOk(BatQuai.TwinCode(BatQuai.LI, h))) bqVoSel.Add(BatQuai.TwinCode(BatQuai.LI, h));
            }
            var texts = new List<string>(); foreach (var d in cur) texts.Add(BqVoText(d));
            string sub = on ? $"Quẻ {BatQuai.GuaText(BatQuai.Gua(it))}, cấp quẻ {BatQuai.GuaLv(it)}. Ba dòng cấp 8: {string.Join("; ", texts)}."
                : $"Cấp quẻ {BatQuai.GuaLv(it)}. Chọn quẻ và ba dòng quẻ kép cấp 8; lần đầu tốn {Fmt.Num(BatQuai.VO_ACT_VONG)} Vòng Thái Hư của quẻ chọn, {Fmt.Num(BatQuai.VO_ACT_MK)} Thần Mộc, {Fmt.Num(BatQuai.VO_ACT_MK)} Tử Kim Bát Quái.";
            sh.Choice((on ? "Chọn lại quẻ, dòng " : "Kích hoạt ") + $"{part}: {name}", () =>
            {
                if (bqVoSlot == slot) bqVoSlot = null;
                else { bqVoSlot = slot; bqVoGua = on ? BatQuai.Gua(it) : -1; bqVoGrp = Math.Max(0, bqVoGua); bqVoSel.Clear(); bqVoSel.AddRange(cur); }
                npcRev = -1;
            }, sub: sub, pic: ItemArt.Of(it, true), q: it.Q);
            if (bqVoSlot == slot) sh.Add(BqVoPicker(g, slot, it));
        }

        /// <summary>Chữ một dòng quẻ kép mã code ở cấp 8 ("Ly × Ly: Sinh lực +520")</summary>
        static string BqVoText(int code)
        {
            var r = Jx2Attrs.Get(Js.Num(BatQuai.TWIN[code / 8, code % 8]));
            return $"{BatQuai.GUA_NAME[code / 8]} × {BatQuai.GUA_NAME[code % 8]}: {BatQuai.Text(r, BatQuai.LV8, null, r != null && !BatQuai.Alive(r, BatQuai.LV8))}";
        }

        /// <summary>
        /// Bộ chọn của đồ [Vô]: hàng tám quẻ của món, hàng tám nhóm dòng (quẻ món nhận trong bảng quẻ kép) và các dòng có tác dụng của nhóm đang xem
        /// (chạm để chọn, bỏ; tối đa ba), các dòng đã chọn, vật tiêu và nút Kích hoạt gọi Game.BqVoAct
        /// </summary>
        VisualElement BqVoPicker(Game g, string slot, Item it)
        {
            var box = new VisualElement(); box.style.flexDirection = FlexDirection.Column; box.style.marginBottom = 8;
            box.style.paddingLeft = box.style.paddingRight = 8; box.style.paddingTop = box.style.paddingBottom = 6;
            GearUi.Bg(box, Theme.BG2, 0.6f); GearUi.Bd(box, Theme.Col(Theme.LINE));
            Label Head(string t) { var l = Ui.Lbl(t, 13, Theme.TX2, true); l.style.marginTop = 4; l.style.whiteSpace = WhiteSpace.Normal; return l; }
            VisualElement Tabs(int sel, Action<int> pick)
            {
                var r = Ui.Row(true);
                for (int q = 0; q < 8; q++) { int q0 = q; var b = GearUi.Tab(BatQuai.GuaText(q), q == sel, () => { pick(q0); npcRev = -1; }); b.style.marginRight = 4; b.style.marginBottom = 4; r.Add(b); }
                return r;
            }
            box.Add(Head("Quẻ của món"));
            box.Add(Tabs(bqVoGua, q => bqVoGua = q));
            box.Add(Head($"Ba dòng quẻ kép cấp 8, đã chọn {bqVoSel.Count}/{BatQuai.VO_LINES}. Nhóm dòng:"));
            box.Add(Tabs(bqVoGrp, q => bqVoGrp = q));
            for (int h = 0; h < 8; h++)
            {
                int code = BatQuai.TwinCode(bqVoGrp, h); if (!BatQuai.TwinOk(code)) continue;
                bool picked = bqVoSel.Contains(code), full = !picked && bqVoSel.Count >= BatQuai.VO_LINES;
                var b = Ui.Btn((picked ? "✓ " : "") + BqVoText(code), () => { if (bqVoSel.Contains(code)) bqVoSel.Remove(code); else if (bqVoSel.Count < BatQuai.VO_LINES) bqVoSel.Add(code); npcRev = -1; },
                    picked ? "#4a3a12" : "#1e2a2e", 13);
                b.style.whiteSpace = WhiteSpace.Normal; b.style.unityTextAlign = UnityEngine.TextAnchor.MiddleLeft; b.style.marginTop = 2; b.style.marginLeft = b.style.marginRight = 0;
                if (full) b.style.opacity = 0.5f;
                box.Add(b);
            }
            if (bqVoSel.Count > 0)
            {
                var t = new List<string>(); foreach (var d in bqVoSel) t.Add(BqVoText(d));
                var l = Ui.Lbl("Đã chọn: " + string.Join("; ", t) + ".", 12, Theme.TX1); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 4; box.Add(l);
            }
            var (n, mk) = Game.BqVoCost(it);
            string cost = bqVoGua < 0 ? "Chọn quẻ để xem vật tiêu." : $"Tốn {Fmt.Num(n)} {ItemLooks.Goods(BatQuai.VONG[bqVoGua]).Name}" + (mk > 0 ? $", {Fmt.Num(mk)} {ItemLooks.Goods(BatQuai.THAN_MOC).Name}, {Fmt.Num(mk)} {ItemLooks.Goods(BatQuai.TU_KIM).Name}." : ".");
            var cl = Ui.Lbl(cost, 12, Theme.TX3); cl.style.whiteSpace = WhiteSpace.Normal; cl.style.marginTop = 4; box.Add(cl);
            string why = g.BqVoActWhy(slot, bqVoGua, bqVoSel);
            var go = Ui.Btn(it.Kh == true ? "Chọn lại" : "Kích hoạt", () =>
            {
                var sel = new List<int>(bqVoSel);
                BqDo(() => g.BqVoAct(slot, bqVoGua, sel), () => g.BqVoActWhy(slot, bqVoGua, sel), g);
                if (!npcBad) bqVoSlot = null;
            }, "#5a3d10", 14);
            go.style.marginTop = 6; go.style.alignSelf = Align.FlexStart;
            if (why != null) { go.SetEnabled(false); go.style.opacity = 0.5f; var wl = Ui.Lbl(why, 12, "#ff8a7a"); wl.style.whiteSpace = WhiteSpace.Normal; box.Add(wl); }
            box.Add(go);
            return box;
        }
    }
}
