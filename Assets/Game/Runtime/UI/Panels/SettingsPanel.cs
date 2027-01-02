using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime.UI
{
    /// <summary>
    /// Cài đặt: Auto (các trường của BotCfg, p_auto của bản web), Hiển thị (cỡ giao diện, nấc zoom, tuyết rơi, phím tắt), Dữ liệu (lưu, đổi nhân vật),
    /// Đồng bộ (đăng nhập tài khoản đồng bộ save giữa các máy, App.Sync).
    /// Cấu hình auto ghi thẳng vào g.C.Bot: đó là dữ liệu của chính bot (ngoại lệ ở quy tắc 2 của claude.unity.md); bot đọc lại mỗi nhịp.
    /// </summary>
    public sealed class SettingsPanel : GamePanel
    {
        public override string Id => "settings";
        public override string Title => "Cài đặt";
        public override Key? Hotkey => Key.O;
        public override float Width => 640;
        public override bool RenderOnRev => false;

        static readonly string[] TABS = { "Auto", "Hiển thị", "Dữ liệu", "Đồng bộ" };
        int tab;
        /// <summary>Ô đăng nhập của tab Đồng bộ: giữ chữ đã gõ qua các lần dựng lại bảng; mật khẩu xóa sau mỗi lần thử</summary>
        string syncName = "", syncPw = "", syncDev, syncMsg; bool syncWait;
        Button botBtn; Label botState; bool botOn;
        readonly List<(Label l, Func<string> f)> stats = new List<(Label, Func<string>)>();
        float statT;


        public override void Render(Game g)
        {
            botBtn = null; botState = null; stats.Clear();
            Body.Add(UiB.Tabs(TABS, tab, i => { tab = i; Host.Refresh(); }));
            var s = Scroll(); Body.Add(s);
            if (tab == 0) AutoTab(g, s); else if (tab == 1) ViewTab(s); else if (tab == 2) DataTab(g, s); else SyncTab(s);
        }

        /* ---------- Auto ---------- */
        void AutoTab(Game g, ScrollView s)
        {
            var f = g.C.Bot; var bot = App.B;
            var head = Row(); head.style.justifyContent = Justify.SpaceBetween; head.style.marginBottom = 4;
            botState = Lbl("", 14, "#f6ead0"); botState.style.flexShrink = 1; head.Add(botState);
            botBtn = Btn("", () => { App.ToggleBot(); PaintBot(); }, "#5a3a18", 14); head.Add(botBtn);
            s.Add(head); PaintBot(); UiIcons.Dress(botBtn);
            s.Add(UiB.Note("Auto chỉ tự đánh quái quanh chỗ bật và nhặt đồ. Nhiệm vụ, mua thuốc, bán đồ, sửa đồ làm bằng tay. Ra bãi quái rồi bật auto. Rời game lúc auto đang bật thì khi quay lại game chạy bù thời gian vắng mặt và tiêu thời gian ủy thác; hết thời gian ủy thác thì auto không đánh thay. Mua Bạch Câu Hoàn ở Linh Phường rồi mở Túi đồ bấm Dùng để cộng thời gian. Phím Space để bật, tắt."));
            // Quỹ thời gian ủy thác còn lại (nạp bằng nút Dùng viên Bạch Câu Hoàn trong Túi đồ; Game.OfflineLeft)
            double offLeft = g.OfflineLeft(out double offDai);
            var off = UiB.Note($"Thời gian ủy thác còn: {(offLeft >= 1 ? Fmt.Dur(offLeft) : "hết")} (trong đó Đại Bạch Câu Hoàn: {(offDai >= 1 ? Fmt.Dur(offDai) : "không có")}).", 13, offLeft >= 1 ? UiB.Good : UiB.Bad);
            off.style.marginTop = 4; s.Add(off);

            s.Add(Head("Đánh"));
            s.Add(UiB.Range("Gom quái trước khi đánh", null, () => f.Pull, v => f.Pull = v, 1, 6, 1, v => v == 1 ? "từng con" : $"{Fmt.Num(v)} con"));
            s.Add(UiB.Switch("Săn boss", "Chỉ khi đủ cấp. Thua thì đợi mạnh hơn mới thử lại", () => f.Boss, v => f.Boss = v));
            s.Add(UiB.Switch("Đánh tinh anh", null, () => f.Elite, v => f.Elite = v));
            s.Add(UiB.Switch("Né vùng đỏ của boss", null, () => f.Dodge, v => f.Dodge = v));
            s.Add(UiB.Switch("Lùi lại khi bị áp sát", "Chỉ có tác dụng với phái tầm xa, lúc máu dưới 60%", () => f.Kite, v => f.Kite = v));
            // Sát khí (Sim/Game.SatKhi.cs): auto giữ ô cho boss, tinh anh, đông quái; Đấu hồn là hàng hiếm nên mặc định không dùng
            s.Add(UiB.Switch("Dùng Đấu hồn khi đánh boss", "Sát khí thiếu cho chiêu trấn phái thì dùng một Đấu hồn trong hành trang", () => f.DauHon, v => f.DauHon = v));

            s.Add(Head("Chiêu được dùng"));
            var list = g.MySkills; int shown = 0; int cap = Skills.BranchesOf(g.C.Sect).Count > 0 ? list.Count : 5;
            // Chiêu mật tịch của cuốn đang mang: auto dùng như chiêu sư phụ dạy (Bot.FightNew), tắt được từng chiêu
            if (cap == list.Count) { list.AddRange(g.BookSkills); cap = list.Count; }
            for (int i = 1; i < list.Count && i < cap; i++)
            {
                var sd = list[i]; if (sd.Kind == "passive") continue; var id = sd.Id; shown++;
                if (f.Skills == null) f.Skills = new LacKiem.Core.JsMap<bool>();
                s.Add(UiB.Switch(sd.Name, g.C.Skills[id] > 0 ? null : "Chưa học", () => !f.Skills.Has(id) || f.Skills[id], v => f.Skills[id] = v));
            }
            if (shown == 0) s.Add(UiB.Note("Phái này chưa có chiêu để chọn."));

            s.Add(Head("Hồi phục"));
            s.Add(UiB.Range("Uống thuốc sinh lực khi sinh lực dưới", null, () => f.HpAt, v => f.HpAt = v, 0, 0.9, 0.05, v => v > 0 ? UiB.Pct(v) : "không uống"));
            s.Add(UiB.Range("Uống thuốc nội lực khi nội lực dưới", null, () => f.MpAt, v => f.MpAt = v, 0, 0.9, 0.05, v => v > 0 ? UiB.Pct(v) : "không uống"));
            s.Add(UiB.Switch("Hồi sinh tại chỗ", "Tốn tiền; không đủ thì về thành rồi quay lại bãi", () => f.ReviveHere, v => f.ReviveHere = v));
            s.Add(UiB.Note("Chết " + Fmt.Num(LacKiem.Bot.BotConfig.ANCHOR_DEATHS) + " lần trong 7 phút thì auto tự tắt: bãi đó đang quá sức."));

            s.Add(Head("Đồ đạc"));
            var q = new (double, string)[Items.Q_NAME.Length];
            for (int i = 0; i < q.Length; i++) q[i] = (i, Items.Q_NAME[i]);
            s.Add(UiB.Choice("Nhặt đồ từ phẩm", null, q, () => f.PickQ, v => f.PickQ = v));
            s.Add(UiB.Switch("Nhặt tiền, linh thạch, thuốc, tinh thiết", null, () => f.PickGold, v => f.PickGold = v));
            // Auto chỉ nhặt, không mặc, không phân giải, không cường hóa đồ (chủ dự án chốt 22/12/2026)
            s.Add(UiB.Note("Auto chỉ nhặt đồ; mặc, phân giải, cường hóa đồ làm bằng tay ở Túi đồ và thợ rèn.", 12));

            // Đưa thư hằng ngày cho Dã Tẩu (Bot/Bot.DuaThu.cs, BotCfg.LetterJobs): công tắc riêng, chủ dự án 29/12/2026
            s.Add(Head("Việc hằng ngày"));
            s.Add(UiB.Switch("Đưa thư cho Dã Tẩu",
                g.DuaThuOpen() ? $"Rảnh tay thì nhận thư ở Dã Tẩu rồi mang tới người nhận, đủ {Fmt.Num(DuaThu.PER_DAY)} lá mỗi ngày thì quay lại chỗ đang đánh" : "Mở sau khi trả việc Đưa thư của Dã Tẩu",
                () => f.LetterJobs, v => f.LetterJobs = v));

            s.Add(Head("Phát triển"));
            s.Add(UiB.Switch("Tự cộng tiềm năng", $"Theo tỉ lệ gợi ý của {Skills.SECTS[g.C.Sect].Name}", () => f.Attr, v => f.Attr = v));
            s.Add(UiB.Switch("Tự học võ công", "Chiêu mới trước, rồi tâm pháp", () => f.SkillUp, v => f.SkillUp = v));

            s.Add(Head("Thống kê từ lần bật auto"));
            s.Add(UiB.Note("Tính theo giờ trong game.", 12));
            Stat(s, "Thời gian", () => Fmt.Dur(bot.Sess.T));
            Stat(s, "Quái đã hạ", () => Fmt.Num(bot.Sess.Kills));
            Stat(s, "Kinh nghiệm", () => $"{Fmt.Short(bot.Sess.Xp)}, mỗi giờ {Fmt.Short(bot.PerHour().Xp)}");
            Stat(s, "Tiền kiếm được", () => $"{Fmt.Money(bot.Sess.Money)}, mỗi giờ {Fmt.Money(bot.PerHour().Money)}");
            Stat(s, "Trọng thương", () => Fmt.Num(bot.Sess.Deaths));
            Stat(s, "Đồ nhặt được", () => Fmt.Num(bot.Sess.Items));
            var r = Row(); r.Add(Btn("Đếm lại từ đầu", () => { bot.ResetSession(); UpdateStats(); }, "#24201a", 13)); s.Add(r);
        }

        void Stat(VisualElement s, string k, Func<string> f)
        {
            var r = Row(); r.style.justifyContent = Justify.SpaceBetween; r.style.marginBottom = 2;
            r.Add(Lbl(k, 14, "#bfb4a0")); var v = Lbl(f(), 14, "#f6ead0"); r.Add(v);
            stats.Add((v, f)); s.Add(r);
        }

        void UpdateStats() { foreach (var (l, f) in stats) { var t = f(); if (l.text != t) l.text = t; } }

        void PaintBot()
        {
            if (botBtn == null) return; var b = App.B; botOn = b.On;
            UiIcons.Retext(botBtn, b.On ? "Tắt auto" : "Bật auto");
            botBtn.style.backgroundColor = C(b.On ? "#2f6a3a" : "#5a3a18", 0.95f);
            botState.text = b.On ? $"Auto đang bật: {b.Status}" : "Auto đang tắt.";
        }

        public override void Frame(Game g)
        {
            if (botBtn != null && App.B.On != botOn) PaintBot();
            if (stats.Count == 0) return;
            statT += Time.unscaledDeltaTime; if (statT < 0.5f) return; statT = 0;
            UpdateStats(); if (botBtn != null && App.B.On) botState.text = $"Auto đang bật: {App.B.Status}";
        }

        /* ---------- Hiển thị ---------- */
        void ViewTab(ScrollView s)
        {
            var v = App.View;
            s.Add(Head("Giao diện"));
            s.Add(UiB.Choice("Cỡ giao diện", "Cỡ chữ, nút, icon của HUD và các bảng; lưu riêng máy này. Máy tính mặc định 80%, điện thoại 100%",
                new (float, string)[] { (0.7f, "70%"), (0.8f, "80%"), (0.9f, "90%"), (1f, "100%"), (1.15f, "115%") },
                () => Quality.UiScale, k => { Quality.UiScale = k; App.Hud.ApplyUiScale(); }));

            s.Add(Head("Khung cảnh"));
            s.Add(UiB.Stepper("Tỉ lệ khung cảnh", "Lăn chuột trên bản đồ cũng đổi nấc", () =>
            {
                int i = v.ZoomIndex, n = v.ZoomLevels;
                return $"nấc {i + 1}/{n}" + (i == 0 ? ", gần nhất" : i == n - 1 ? ", xa nhất" : "");
            }, d => v.ZoomIndex += d));
            s.Add(UiB.Switch("Tuyết rơi", "Hạt tuyết nhỏ lác đác bay trên màn hình, cả ở màn chọn nhân vật. Mức hiệu ứng Thấp thì bớt một nửa số hạt; lưu riêng máy này",
                () => Snow.On, on => Snow.On = on));

            s.Add(Head("Hiệu ứng chiêu"));
            s.Add(UiB.Choice("Mức hiệu ứng", "Thấp ít lớp, ít hạt; Trung bình bớt hạt và chi tiết phụ; Cao đủ. Tự động: điện thoại Trung bình, máy tính Cao",
                new (double, string)[] { (-1, "Tự động"), (0, "Thấp"), (1, "Trung bình"), (2, "Cao") }, () => FxLevel.Pref, v => FxLevel.Pref = (int)v));

            s.Add(Head("Giang hồ"));
            s.Add(UiB.Choice("Chat của người chơi khác", "Kênh Thế giới, Rao bán, Lân cận. Tắt thì người chơi khác vẫn online, đi lại, đánh quái, chỉ không nói",
                new (double, string)[] { (0, "Tắt"), (0.35, "Ít"), (1, "Vừa") }, () => App.GhChat, v => App.GhChat = v));

            s.Add(Head("Điều khiển"));
            s.Add(UiB.Switch("Tự chọn mục tiêu trong tầm chiêu",
                "Bật: tung chiêu thì quay về mục tiêu đang khóa hay con gần nhất trong tầm chiêu. Tắt: chiêu tung theo hướng mặt, không nhắm ai, không chạy theo mục tiêu. Bấm thẳng lên quái thì vẫn đánh con đó; lưu riêng máy này",
                () => App.AutoAim, on => App.AutoAim = on));

            s.Add(Head("Phím tắt"));
            foreach (var (k, t) in KEYS) s.Add(KV(k, t));
        }

        static readonly (string, string)[] KEYS =
        {
            ("Phím mũi tên", "di chuyển"), ("Chuột trái", "đi, nói chuyện; bấm quái là đánh bằng chiêu ở ô chuột trái; giữ để đi theo con trỏ"),
            ("Chuột phải", "tung chiêu ở ô chuột phải lên quái dưới con trỏ"),
            ("Q W E R A S D F Z X C", "phím tắt chiêu: nạp chiêu vào ô chuột đã gán, chiêu quanh thân thì dùng luôn. Gán phím: bấm vào ô chuột, di chuột lên một chiêu rồi bấm phím"),
            ("1, 2", "uống thuốc sinh lực, nội lực"), ("Tab", "đổi mục tiêu"),
            ("Space", "bật, tắt auto"), ("Lăn chuột", "phóng to, thu nhỏ"), ("F3", "nhân vật"), ("B", "túi đồ"), ("K", "võ công"), ("M", "bản đồ, thần hành"),
            ("J", "nhiệm vụ"), ("O", "cài đặt"), ("Esc", "đóng bảng"),
        };

        /// <summary>Thử võ công: tắt auto trước (auto đánh sẽ lẫn với việc thử), đóng bảng để thấy hình nhân</summary>
        void StartTest(Game g, string sect, string branch)
        {
            if (App.B.On) App.ToggleBot();
            g.StartTest(sect, branch); Host.Close();
        }

        /* ---------- Dữ liệu ---------- */
        void DataTab(Game g, ScrollView s)
        {
            var c = g.C;
            s.Add(Head("Nhân vật"));
            s.Add(KV("Tên", c.Name));
            s.Add(KV("Phái", Skills.SECTS[c.Sect].Name));
            s.Add(KV("Cấp", Fmt.Num(c.Lvl) + (c.Rebirth > 0 ? $", trùng sinh {Fmt.Num(c.Rebirth)} lần" : "")));

            // Nút thử: lên cấp 60 và đủ danh vọng, lưu thật vào nhân vật (Game.TestBoost)
            if (g.Testing == null)
            {
                s.Add(Head("Thử nhanh"));
                s.Add(UiB.Note($"Đưa nhân vật lên cấp {Fmt.Num(Game.TEST_LVL)} , cho đủ {Fmt.Num(Points.FAME_ULT)} danh vọng và đưa mọi chiêu của phái hiện tại lên cấp cao nhất, để thử chiêu và lôi đài. Vào phái mới rồi bấm lại thì chiêu của phái đó cũng lên cao nhất. Thay đổi này được lưu, không hoàn lại."));
                s.Add(Btn($"Cấp {Fmt.Num(Game.TEST_LVL)}, đủ danh vọng, chiêu tối đa", () => { if (g.TestBoost()) { App.Save(); Host.Refresh(); } }, "#2d3a22", 14));
            }
            if (g.Testing == null)
            {
                // Vào thẳng một phái để thử (Game.TestBoost(phái, nhánh)): khỏi phải cày tới cấp bái sư
                s.Add(UiB.Note($"Hoặc vào thẳng một phái: nhân vật thành đệ tử phái đó ở cấp {Fmt.Num(Game.TEST_LVL)}, đủ danh vọng, mọi chiêu tối đa, tiềm năng dồn vào chỉ số chính và mặc sẵn một bộ đồ Cực phẩm cùng cấp, vũ khí đúng loại của phái. Đồ đang mặc được cất vào túi nếu còn chỗ. Thay đổi này được lưu."));
                var jr = Row(); jr.style.flexWrap = Wrap.Wrap;
                foreach (var id in Skills.JOINABLE)
                {
                    var sid = id; var bs = Skills.BranchesOf(sid);
                    if (bs.Count == 0) { jr.Add(Btn(Skills.SECTS[sid].Name, () => { if (g.TestBoost(sid)) { App.Save(); Host.Refresh(); } }, "#2d3a22", 13)); continue; }
                    foreach (var b in bs) { var bid = b.Id; jr.Add(Btn($"{Skills.SECTS[sid].Name} {b.Name}", () => { if (g.TestBoost(sid, bid)) { App.Save(); Host.Refresh(); } }, "#2d3a22", 13)); }
                }
                s.Add(jr);
            }
            s.Add(Head("Thử võ công"));
            if (g.Testing == null)
            {
                s.Add(UiB.Note("Nhân vật tạm thành đệ tử phái chọn, cấp ít nhất 60, mọi chiêu ở cấp tối đa, không tốn nội lực, không hồi chiêu, kèm 7 hình nhân gỗ trước mặt. Không lưu gì; thoát thử là nhân vật trở lại như cũ."));
                var tr = Row(); tr.style.flexWrap = Wrap.Wrap;
                foreach (var id in Skills.JOINABLE)
                {
                    var sid = id; var bs = Skills.BranchesOf(sid);
                    if (bs.Count == 0) { tr.Add(Btn(Skills.SECTS[sid].Name, () => StartTest(g, sid, null), "#24201a", 13)); continue; }
                    foreach (var b in bs) { var bid = b.Id; tr.Add(Btn($"{Skills.SECTS[sid].Name} {b.Name}", () => StartTest(g, sid, bid), "#1f3a4a", 13)); }
                }
                s.Add(tr);
            }
            else
            {
                var br = Skills.Branch(c.Sect, c.Branch);
                s.Add(UiB.Note($"Đang thử {Skills.SECTS[c.Sect].Name}{(br != null ? " " + br.Name : "")}. Mở bảng Võ công (K) để tung chiêu bất kỳ bằng nút Dùng."));
                var tr = Row();
                tr.Add(Btn("Gọi thêm hình nhân", () => g.CallDummies(), "#24201a", 13));
                tr.Add(Btn("Thoát thử", () => { g.EndTest(); Host.Refresh(); }, "#5a3a18", 13));
                s.Add(tr);
            }

            if (Hero3D.TrialHas)
            {
                s.Add(Head("Model nhân vật (thử nghiệm)"));
                s.Add(UiB.Note("Đổi thân nhân vật chính giữa model mới đang thử và model cũ. Chỉ đổi hình trên máy này, không đổi gì trong nhân vật."));
                bool on = Hero3D.TrialOn; var mr = Row();
                void Pick(bool v) { if (Hero3D.TrialOn == v) return; Hero3D.TrialOn = v; if (App.View != null) App.View.RebuildHero(); Host.Refresh(); }
                mr.Add(Btn(on ? "Model mới (đang dùng)" : "Model mới", () => Pick(true), on ? "#5a3a18" : "#24201a", 13));
                mr.Add(Btn(on ? "Model cũ" : "Model cũ (đang dùng)", () => Pick(false), on ? "#24201a" : "#5a3a18", 13));
                s.Add(mr);
            }

            s.Add(Head("Lưu"));
            s.Add(UiB.Note("Game tự lưu mỗi 30 giây và khi thoát. Đang thử võ công thì không lưu."));
            var r = Row(); r.Add(UiB.On(Btn("Lưu ngay", () => { App.Save(); App.Hud.Toast("Đã lưu."); }, "#5a3a18"), g.Testing == null)); s.Add(r);

            // Nhiều nhân vật (chủ dự án 23/12/2026): tạo, xóa nhân vật làm ở màn chọn nhân vật (CharSelect); ở đây chỉ quay về màn đó
            s.Add(Head("Nhân vật khác"));
            s.Add(UiB.Note($"Lưu {c.Name} rồi về màn chọn nhân vật để vào nhân vật khác, tạo nhân vật mới ở ô trống hay xóa nhân vật (tối đa {SaveStore.SLOTS} nhân vật). Đã đăng nhập đồng bộ thì đẩy lên server trước."));
            var r2 = Row(); var sw = Btn("Đổi nhân vật", () => { Host.Close(); App.SwitchCharacter(); }, "#4a2a1a"); UiIcons.Dress(sw, "doi"); r2.Add(UiB.On(sw, g.Testing == null)); s.Add(r2);
        }

        /* ---------- Đồng bộ ---------- */
        void SyncTab(ScrollView s)
        {
            var sy = App.Sync;
            s.Add(Head("Đồng bộ save"));
            s.Add(UiB.Note("Đăng nhập để chơi cùng một nhân vật trên điện thoại và máy tính. Tài khoản do chủ trò chơi cấp, không có đăng ký. Mọi thứ trong nhân vật (đồ, rương, nhiệm vụ, cấu hình auto…) đi theo; cài đặt hiển thị giữ riêng từng máy. Mở game thì tự lấy bản mới hơn trên server, đang chơi thì 2 phút đẩy lên một lần."));
            if (sy == null || !sy.On) { s.Add(UiB.Note("Đồng bộ tắt trong lần chạy này (soi tự động).", 13, UiB.Bad)); return; }
            if (!sy.Active)
            {
                syncDev ??= sy.Device ?? SaveSync.DefaultDevice;
                TextField F(string label, string v, Action<string> set, bool pw = false, int max = 32)
                {
                    var f = new TextField(label) { value = v, maxLength = max, isPasswordField = pw };
                    f.style.fontSize = 14; f.style.marginBottom = 6;
                    f.labelElement.style.minWidth = 140; f.labelElement.style.color = C("#bfb4a0");
                    // Theme rỗng: ô gõ không có khung, tô như UiArt.Field
                    var input = f.Q(className: TextField.inputUssClassName);
                    if (input != null) { input.style.backgroundColor = C(Theme.BG1); input.style.color = C(Theme.TX1); Border(input, "#c9a24a", 0.6f); Radius(input, 5); input.style.minHeight = 30; input.style.paddingLeft = 8; }
                    f.RegisterValueChangedCallback(e => set(e.newValue));
                    s.Add(f); return f;
                }
                F("Tên tài khoản", syncName, v => syncName = v);
                F("Mật khẩu", syncPw, v => syncPw = v, true, 128);
                F("Tên máy này", syncDev, v => syncDev = v);
                if (!string.IsNullOrEmpty(syncMsg)) s.Add(UiB.Note(syncMsg, 13, UiB.Bad));
                else if (sy.Status != "Chưa đăng nhập") s.Add(UiB.Note(sy.Status, 13, UiB.Bad));
                var r = Row();
                var login = Btn(syncWait ? "Đang đăng nhập…" : "Đăng nhập", () =>
                {
                    if (syncWait) return;
                    if (syncName.Trim().Length < 2 || syncPw.Length == 0) { syncMsg = "Nhập tên tài khoản và mật khẩu."; Host.Refresh(); return; }
                    syncWait = true; syncMsg = null; Host.Refresh();
                    sy.StartLogin(syncName.Trim().ToLowerInvariant(), syncPw, syncDev, m => { syncWait = false; syncMsg = m; syncPw = ""; Host.Refresh(); });
                }, "#2d3a22", 14);
                UiIcons.Dress(login, "vao"); r.Add(login); s.Add(r);
                return;
            }
            s.Add(KV("Tài khoản", sy.Account));
            s.Add(KV("Máy này", sy.Device));
            Stat(s, "Trạng thái", () => sy.Status);
            var r2 = Row();
            var now = Btn("Đồng bộ ngay", () => { App.Save(); sy.PushNow(); UpdateStats(); }, "#2d3a22", 14); UiIcons.Dress(now, "dong_bo"); r2.Add(UiB.On(now, App.G?.Testing == null));
            var outB = Btn("Đăng xuất", () => { sy.Logout(); syncMsg = null; Host.Refresh(); }, "#4a2a1a", 14); UiIcons.Dress(outB, "thoat"); r2.Add(outB);
            s.Add(r2);
        }
    }
}
