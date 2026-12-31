using System;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using LacKiem.Runtime.UI;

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
    }
}
