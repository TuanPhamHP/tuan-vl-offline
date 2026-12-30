using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.UIElements;
using TL = LacKiem.Data.TheLuc;
using static LacKiem.Runtime.UI.TtgUi;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Màn Tổ Linh Thú (tieu-the-gioi-2.md mục 8, mẫu 2; giao-dien/linh-thu.md mục 7): thẻ Cả đàn (danh sách, con chăm chỉ thấp đứng
    /// trước), Một con (theo mẫu 2: cấp, loài, việc hợp, lời dẫn, kinh nghiệm, chăm chỉ, chỉ số, việc, kỹ năng, cho ăn, thưởng đan, tâm
    /// nguyện, tự cho ăn, cho rời), Hóa sinh (ba luồng linh khí, nội dung bảng cũ). Con đang chọn đứng trong cảnh trong kèm bong bóng thoại.
    /// </summary>
    public sealed partial class TheLucView
    {
        /// <summary>Phần đáy của thẻ Một con: null là Cho ăn, gift là Thưởng đan, wish là Tâm nguyện</summary>
        string toMode;
        /// <summary>Tên ngắn của việc trên ô việc (mẫu 2)</summary>
        static string JobShort(string job) => job switch
        {
            "trong" => "Trồng", "hai" => "Hái", "nuoi" => "Nuôi", "phu" => "Luyện đan", "gac" => "Gác", "khai" => "Đào mỏ", "giao" => "Giao hàng", "nghi" => "Nghỉ",
            _ => TL.Job(job)?.Name ?? job,
        };
        /// <summary>Màu thanh chăm chỉ: xanh từ AUTO_FEED_AT, vàng dưới mốc đó, đỏ dưới LOYAL_WARN</summary>
        static string DiligCol(double v) => v >= TL.AUTO_FEED_AT ? "#8cc460" : v >= TL.LOYAL_WARN ? CHON : O_SAU;
        static string KindOf(TlDisciple d) => d.Kind ?? TL.KindOf(d.Id);

        void ManTo(Game g, TlState t)
        {
            mTitle = "Tổ Linh Thú";
            var sd = TlDiscOf(t, selDisc); if (sd == null && t.Disciples.Count > 0) { sd = Herd(t)[0]; }
            var tb = ManTabs(("ds", "linhthu_meo", "Cả đàn", null), ("the", sd != null ? $"linhthu_{KindOf(sd)}" : "linhthu_trau", "Một con", sd == null ? "Tổ còn trống. Sang thẻ Hóa sinh để giữ lại một con." : null),
                ("hoa", "do_nuoi", "Hóa sinh", null), TheNang(g, "to"));
            ManCanh("trong_to_linh_thu");
            var lv = TL.Realm(t.Lvl);
            if (tb == "nang") { ManNangCap(g, t, "to"); return; }
            if (tb == "the") { selDisc = sd.Id; ToMot(g, t, sd); return; }
            if (tb == "hoa") { ManNhanCanh(null, $"Lượt mới sau {Fmt.Num(Math.Max(0, t.Refresh - t.Day))} ngày"); ToHoa(g, t, lv); return; }
            ToDan(g, t, lv);
        }

        /// <summary>Một con đứng trong cảnh: bóng, tranh (làm việc; nghỉ hay việc chưa có tranh đồ nghề thì đứng; lười nằm ngủ kèm zzz), bong bóng thoại phía trên</summary>
        void ToCanh(TlDisciple d, string say)
        {
            bool lazy = d.Loyal <= 0; string kind = KindOf(d);
            var sh = P(new VisualElement { pickingMode = PickingMode.Ignore }, 231, 691, 190, 42); Ui.Radius(sh, 95); sh.style.backgroundColor = C("#3a2418", 0.3f);
            P(Hinh(lazy ? $"linhthu_{kind}_luoi" : JobIcon(d.Job) == null ? $"linhthu_{kind}_dung" : $"linhthu_{kind}_lam", 320, 390), 170, 330);
            if (lazy) P(Hinh("zzz", 80, 80), 420, 330);
            if (say != null) P(Bong(say), 120, 236, 420);
        }

        /* ---------------- Cả đàn (chưa có mẫu: nội dung bảng cũ) ---------------- */

        void ToDan(Game g, TlState t, TlRealmDef lv)
        {
            int lazy = 0, warn = 0; foreach (var d in t.Disciples) { if (d.Loyal <= 0) lazy++; else if (d.Loyal < TL.LOYAL_WARN) warn++; }
            ManNhanCanh(null, $"{t.Disciples.Count}/{lv.Disciples} linh thú" + (lazy > 0 ? $", {lazy} con lười" : ""));
            var hr = B(Hang(16), 30, 16); hr.style.alignItems = Align.FlexEnd; HangAdd(hr, Ten($"{t.Disciples.Count}/{lv.Disciples} linh thú"), 16);
            if (lazy > 0) { var l = X($"{lazy} con lười, cần cho ăn", DO); l.style.marginBottom = 6; HangAdd(hr, l, 16); }
            if (warn > 0) { var l = X($"{warn} con sắp lười", "#b8741a"); l.style.marginBottom = 6; hr.Add(l); }
            if (t.Disciples.Count == 0) B(X("Tổ còn trống. Sang thẻ Hóa sinh để giữ lại một con."), 30, 90);
            var box = MScroll("ds", 28, 78, 852, 524); var grid = Luoi(848, 12);
            foreach (var d in Herd(t))
            {
                bool lz = d.Loyal <= 0, wn = !lz && d.Loyal < TL.LOYAL_WARN; var id = d.Id; string kind = KindOf(d);
                var c = Hop(false, lz); c.pickingMode = PickingMode.Position; c.style.width = 200; c.style.height = 236;
                if (lz) c.style.backgroundColor = C(NEN_THIEU); else if (wn) Ui.Border(c, VANH, 1, 4);
                var pic = At(Hinh(lz ? $"linhthu_{kind}_luoi" : $"linhthu_{kind}", 170, 126), 12, 8); if (lz) pic.style.opacity = 0.7f; c.Add(pic);
                if (lz) c.Add(At(Hinh("zzz", 46, 46), 8, 60));
                c.Add(At(LvBadge2(d.Lvl, 50), 2, 2));
                if (JobArt(d.Job) is string ic) c.Add(At(Hinh(ic, 38, 38), 152, 6));
                c.Add(At(Chu(d.Name, 22), 12, 138, 176));
                c.Add(At(Chu(lz ? "lười rồi" : wn ? "sắp lười" : TL.Job(d.Job)?.Name ?? "", 19, lz ? DO : wn ? "#b8741a" : CHU_X), 12, 170));
                c.Add(At(Thanh(d.Loyal / TL.LOYAL_MAX, DiligCol(d.Loyal), Fmt.Num(d.Loyal), 24), 12, 200, 170));
                c.RegisterCallback<ClickEvent>(_ => MPick(() => { selDisc = id; mTab = "the"; toMode = null; }));
                HangAdd(grid, c, 12);
            }
            box.Add(grid);
            B(X("Con chăm chỉ thấp đứng trước. Chạm một con để giao việc, cho ăn.", CHU_X, true), 30, 640, 560);
            B(FeedNut(g, t), 752, 628);
        }

        /// <summary>Nút Tự ăn: bật, tắt tự cho ăn cả đàn (con nào dưới AUTO_FEED_AT thì ăn món rẻ nhất trong kho mỗi ngày)</summary>
        VisualElement FeedNut(Game g, TlState t) =>
            Nut("nut_tu_cho_an", t.AutoFeed ? "Tự ăn: bật" : "Tự ăn: tắt", () => MDo(() => { g.TlSetAutoFeed(!t.AutoFeed); return null; },
                t.AutoFeed ? "Đã tắt tự cho ăn." : $"Đã bật tự cho ăn: con nào dưới {Fmt.Num(TL.AUTO_FEED_AT)} chăm chỉ thì ăn món rẻ nhất trong kho."), MSay, t.AutoFeed);

        /// <summary>Huy hiệu cấp: tranh huy_hieu_cap, số cấp giữa huy hiệu màu #ffe9a6</summary>
        static VisualElement LvBadge2(double lvl, float size)
        {
            var b = Hinh("huy_hieu_cap", size, size); b.style.alignItems = Align.Center; b.style.justifyContent = Justify.Center;
            var l = Chu(Fmt.Num(lvl), Math.Max(FS_MIN, (int)(size * 0.32f)), NEN_CHON); l.style.unityTextOutlineColor = C(VIEN); l.style.unityTextOutlineWidth = 0.25f; b.Add(l);
            return b;
        }

        /* ---------------- Một con (mẫu 2) ---------------- */

        /// <summary>Số ký tự công dụng kỹ năng còn vừa một dòng cỡ 22 trong ô kỹ năng (rộng 322)</summary>
        const int DESC_ONE_LINE = 33;

        void ToMot(Game g, TlState t, TlDisciple sd)
        {
            if (talkDisc != sd.Id) { talkDisc = -1; talkLine = null; }
            string kind = KindOf(sd); var kd = TL.Kind(kind); bool lazy = sd.Loyal <= 0;
            string say = lazy ? TL.TALK_LAZY[(int)(Math.Abs(t.Day + sd.Id) % TL.TALK_LAZY.Length)] : talkLine ?? TL.TalkWork(sd.Job, sd.Id, t.Day);
            ToCanh(sd, say);
            B(LvBadge2(sd.Lvl, 112), 30, 20);
            var hr = B(Hang(18), 162, 14); hr.style.alignItems = Align.FlexEnd; HangAdd(hr, Ten(sd.Name), 18);
            if (kd != null)
            {
                string fit = TL.FitNote(kd.Job) is string fn ? $" ({fn})" : "";
                var k = X($"{kd.Name} · hợp {TL.Job(kd.Job)?.Name ?? kd.Job}{fit}", Game.TlFit(sd) ? XANH : CHU_X); k.style.marginBottom = 6; hr.Add(k);
            }
            if (kd != null) B(Ld(kd.Lore), 162, 64, 710);
            B(X("Kinh nghiệm"), 30, 144);
            B(sd.Lvl >= TL.LV_MAX ? Thanh(1, CHON, "tối đa") : Thanh(Math.Floor(sd.LvExp) / TL.LvNeed(sd.Lvl), CHON, $"{Fmt.Num(Math.Floor(sd.LvExp))}/{Fmt.Num(TL.LvNeed(sd.Lvl))} ngày"), 162, 146, 300);
            B(X("Chăm chỉ"), 486, 144); B(Thanh(sd.Loyal / TL.LOYAL_MAX, DiligCol(sd.Loyal), $"{Fmt.Num(sd.Loyal)}/{Fmt.Num(TL.LOYAL_MAX)}"), 582, 146, 284);
            string state = (lazy ? "lăn ra ngủ, cho ăn hay thưởng đan để dậy" : "") + (sd.Hurt > 0 ? (lazy ? ", " : "") + $"bị thương {Fmt.Num(sd.Hurt)} ngày" : "") + (sd.Rest > 0 ? (lazy || sd.Hurt > 0 ? ", " : "") + $"nghỉ phép {Fmt.Num(sd.Rest)} ngày" : "");
            var sr = B(Hang(22), 30, 184);
            HangAdd(sr, X($"Linh căn {Fmt.Num(sd.Root)}"), 22); HangAdd(sr, X($"Ngộ tính {Fmt.Num(sd.Wit)}"), 22); HangAdd(sr, X($"Thể lực {Fmt.Num(sd.Body)}"), 22); HangAdd(sr, X($"Tiềm năng {Fmt.Num(sd.Pot)}"), 22);
            if (state.Length > 0) sr.Add(X(state, DO));
            // Việc: một ô mỗi việc (8 ô từ khi có Giao hàng, ô hẹp lại cho vừa bảng); việc mới có hiệu lực từ ngày sau thì ghi "Từ mai"
            B(H("Việc"), 30, 226);
            bool armed = mConfirm == "roi" + sd.Id;
            B(Loc("nut_nho", armed ? "Chắc chứ?" : "Cho rời", armed, () =>
            {
                if (!armed) { mConfirm = "roi" + sd.Id; MSay($"Bấm lần nữa: {sd.Name} rời Tiểu Thế Giới"); mRev = -1; }
                else MDo(() => g.TlDismiss(sd.Id));
            }, null, 44), 720, 220);
            int nj = TL.JOBS.Length; float jg = nj > 7 ? 8 : 12, jw = Math.Min(109, (float)Math.Floor((842 - jg * (nj - 1)) / nj));
            var jr = B(Hang(jg), 30, 262);
            foreach (var j in TL.JOBS)
            {
                var jid = j.Id; bool cur = (sd.NextJob ?? sd.Job) == jid; string khoa = jid == "khai" && t.Lvl < TL.MINE_LVL ? $"Mỏ linh khoáng mở khi Lõi tới {TL.CoreName(TL.MINE_LVL)}." : null;
                string jl = sd.NextJob == jid ? "Từ mai" : JobShort(jid);
                var cell = OChu(TtgArt.Tex(JobArt(jid) ?? "zzz"), jl, jw, 106, 56, cur, khoa != null);
                // Ô hẹp: chữ dài ("Luyện đan", "Giao hàng") hạ cỡ chữ nhỏ nhất cho vừa ô
                if (jw < 109 && jl.Length >= 8 && cell.Q<Label>() is Label jlb) jlb.style.fontSize = FS_MIN;
                cell.RegisterCallback<ClickEvent>(_ =>
                {
                    if (khoa != null) { MSay(khoa); return; }
                    if (cur) { MSay($"{j.Name}: {j.Desc}"); return; }
                    MDo(() => g.TlSetJob(sd.Id, jid), $"{sd.Name} sẽ {j.Name.ToLowerInvariant()} từ ngày mai.");
                });
                HangAdd(jr, cell, jg);
            }
            // Kỹ năng của việc đang giao (việc mới nếu vừa đổi): đã mở sáng kèm công dụng, chưa mở mờ kèm cấp mở; chạm đọc lời dẫn
            var pj = sd.NextJob ?? sd.Job; var perks = TL.PerksOf(pj);
            B(H($"Kỹ năng {TL.Job(pj)?.Name ?? pj}"), 30, 384);
            if (perks.Count == 0) B(X(pj == TL.JOB_NEW ? "Việc này không có kỹ năng." : "Việc này chưa có kỹ năng."), 30, 426);
            for (int i = 0; i < perks.Count && i < 4; i++)
            {
                var pk = perks[i]; bool open = sd.Lvl >= pk.Lvl;
                var box = B(Hop(), 30 + (i % 2) * 424, 422 + (i / 2) * 88, 412, 80); box.pickingMode = PickingMode.Position; if (!open) box.style.opacity = 0.55f;
                box.Add(At(Hinh($"kn_{pk.Job}_{pk.Lvl}", 62, 62), 8, 6)); box.Add(At(Chu(pk.Name, 23), 82, 4));
                // Công dụng dài (quá khoảng một dòng ở cỡ 22) thì hạ cỡ 17 và xuống hai dòng cho khỏi tràn ô (Giao hàng, Trồng trọt cấp 10)
                string ds = open ? pk.Desc : $"Mở ở cấp {pk.Lvl}"; bool longDs = ds.Length > DESC_ONE_LINE;
                box.Add(At(longDs ? Chu(ds, 17, CHU_X, true) : X(ds), 82, longDs ? 33 : 38, 322));
                box.RegisterCallback<ClickEvent>(_ => MSay($"{pk.Name}: {pk.Lore}"));
            }
            // Đáy: Cho ăn, Thưởng đan hay Tâm nguyện; nút Thưởng (đổi qua lại với Cho ăn), Tự ăn
            if (sd.Wish == null && toMode == "wish") toMode = null;
            if (sd.Wish != null) B(Loc("nut_tui", "Tâm nguyện", toMode == "wish", () => MPick(() => toMode = toMode == "wish" ? null : "wish"), "#ef9a86", 44), 30, 600);
            float hx = sd.Wish != null ? 230 : 30;
            if (toMode == "wish")
            {
                B(X(Game.TlWishText(sd) + $" (còn {Fmt.Num(Math.Max(0, sd.WishDue - t.Day))} ngày)", CHU_X, true), 30, 652, 340);
                var ww = g.TlWishWhy(sd.Id);
                B(Loc("nut_tui", "Đáp ứng", ww == null, () => { if (ww != null) MSay(ww); else MDo(() => g.TlWishDo(sd.Id), $"{sd.Name} vui tới mức vẫy cả đuôi."); }), 384, 652);
                bool wa = mConfirm == "tu" + sd.Id;
                B(Loc(null, wa ? "Chắc chứ?" : "Từ chối", wa, () => { if (!wa) { mConfirm = "tu" + sd.Id; MSay("Bấm lần nữa: từ chối tâm nguyện"); mRev = -1; } else MDo(() => g.TlWishDecline(sd.Id)); }), 384, 708);
            }
            else if (toMode == "gift")
            {
                B(H("Thưởng đan"), hx, 608);
                var gr = B(Hang(10), 30, 652); int n = 0;
                foreach (var r in TL.RECIPES)
                {
                    string key = null; for (int q = 0; q < TL.QUALS.Length && key == null; q++) if (g.TlCount(TL.PillKey(r.Id, q)) >= 1) key = TL.PillKey(r.Id, q);
                    if (key == null) continue; if (++n > 6) break; var k2 = key; var more = g.TlGiftMore(sd, r.Id, TL.Split(key).lvl, false);
                    var cell = O(TtgArt.Tex("dan_" + r.Id), $"+{Fmt.Num(r.Gift)}", false, false, false, 80, 80, 58);
                    cell.RegisterCallback<ClickEvent>(_ => MDo(() => g.TlGift(sd.Id, k2), $"Đã thưởng {r.Name}{more}.")); HangAdd(gr, cell, 10);
                }
                if (n == 0) gr.Add(X("Kho chưa có đan để thưởng."));
            }
            else
            {
                B(H("Cho ăn"), hx, 608);
                var fr = B(Hang(10), 30, 652); int n = 0;
                foreach (var f in TL.FEED)
                {
                    string key = null;
                    if (f.Good) { if (g.TlCount(TL.GoodKey(f.Id)) >= 1) key = TL.GoodKey(f.Id); }
                    else for (int q = 0; q < TL.GRADES.Length && key == null; q++) if (g.TlCount(TL.HerbKey(f.Id, q)) >= 1) key = TL.HerbKey(f.Id, q);
                    if (key == null) continue; if (++n > 6) break; var fk = key;
                    var cell = O(ArtOf(key), $"+{Fmt.Num(f.Val)}", false, false, false, 80, 80, 58);
                    cell.RegisterCallback<ClickEvent>(_ =>
                    {
                        var why = g.TlFeedWhy(sd.Id, fk); if (why != null) { MSay(why); return; }
                        talkDisc = sd.Id; talkLine = TL.TALK_FED[(int)(Math.Abs(t.Day + sd.Id) % TL.TALK_FED.Length)];
                        MDo(() => g.TlFeed(sd.Id, fk));
                    });
                    HangAdd(fr, cell, 10);
                }
                if (n == 0) fr.Add(X("Kho chưa có gì ăn được.", CHU_X));
            }
            B(Nut(toMode == "gift" ? "nut_cho_an" : "nut_uong", toMode == "gift" ? "Cho ăn" : "Thưởng", () => MPick(() => toMode = toMode == "gift" ? null : "gift"), MSay), 626, 628);
            B(FeedNut(g, t), 752, 628);
        }

        /* ---------------- Hóa sinh (chưa có mẫu: nội dung bảng cũ) ---------------- */

        void ToHoa(Game g, TlState t, TlRealmDef lv)
        {
            B(Chu("Ba luồng linh khí vừa mọc tai mọc đuôi, giữ lại một con", 28), 30, 14);
            if (candSel < 0 || !t.Candidates.Exists(x => x.Id == candSel)) candSel = t.Candidates.Count > 0 ? t.Candidates[0].Id : -1;
            for (int i = 0; i < t.Candidates.Count && i < 3; i++)
            {
                var d = t.Candidates[i]; var id = d.Id; var kd = TL.Kind(KindOf(d));
                var card = B(Hop(id == candSel), 28 + i * 290, 66, 272, 540); card.pickingMode = PickingMode.Position;
                card.Add(At(Hinh($"linhthu_{kd?.Id}", 150, 170), 61, 8));
                Label Mid(string s, int size, string col, float y) { var l = Chu(s, size, col, true); l.style.unityTextAlign = TextAnchor.UpperCenter; card.Add(At(l, 10, y, 246)); return l; }
                Mid(d.Name, 26, CHU, 180);
                if (kd != null) { Mid(kd.Name, 21, XANH, 216); Mid("hợp " + (TL.Job(kd.Job)?.Name ?? kd.Job).ToLowerInvariant() + (TL.FitNote(kd.Job) is string fn ? $", {fn}" : ""), 19, CHU_X, 246); Mid(kd.Lore, 18, CHU_LD, 274); }
                float y = 362;
                foreach (var (nm, v) in new[] { ("Linh căn", d.Root), ("Ngộ tính", d.Wit), ("Thể lực", d.Body) })
                {
                    card.Add(At(Chu(nm, 19, CHU_X), 14, y)); card.Add(At(Thanh(v / 100, "#8cc460", null, 18), 100, y + 5, 112)); card.Add(At(Chu(Fmt.Num(v), 19), 222, y)); y += 30;
                }
                card.Add(At(Chu($"Tiềm năng {Fmt.Num(d.Pot)}", 22), 14, y + 2));
                card.Add(At(Chu($"phí {Fmt.Num(TL.RecruitFee(d.Root, d.Wit, d.Body))} nguyên khí", 19, CHU_LD), 14, y + 36));
                card.RegisterCallback<ClickEvent>(_ => MPick(() => candSel = id));
            }
            if (t.Candidates.Count == 0) B(X("Lượt này không còn luồng linh khí nào chờ."), 30, 90);
            B(X($"Hai luồng không chọn tan về thức hải, lần sau lại mọc tai khác. Lượt mới tự ra sau {Fmt.Num(Math.Max(0, t.Refresh - t.Day))} ngày; hóa sinh lại ngay tốn {Fmt.Num(TL.RerollFee(t.Lvl))} nguyên khí.", CHU_X, true), 30, 630, 560);
            B(Nut("do_nuoi", "Lại", () => MDo(() => g.TlReroll(), "Ba luồng linh khí mới đang mọc tai."), MSay, false, g.TlRerollWhy()), 626, 628);
            bool full = t.Disciples.Count >= lv.Disciples; string pick = t.Candidates.Find(x => x.Id == candSel)?.Name;
            B(Nut("nut_hoa", "Giữ", () => MDo(() => g.TlRecruit(candSel), $"{pick} đã vào tổ, đang chọn chỗ nằm."), MSay, true,
                full ? $"Tổ ở cảnh {lv.Name} chỉ đủ chỗ nằm cho {lv.Disciples} linh thú." : candSel < 0 ? "Chọn một con." : null), 752, 628);
        }
    }
}
