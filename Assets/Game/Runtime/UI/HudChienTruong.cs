using System;
using LacKiem.Data;
using LacKiem.Sim;
using UnityEngine.UIElements;
using LacKiem.Runtime.UI;
using static LacKiem.Runtime.UI.Ui;

namespace LacKiem.Runtime
{
    /// <summary>
    /// Bảng theo dõi chiến trường (chủ dự án giao 27/12/2026): giai đoạn và giờ còn lại, điểm hai phe, số hạ, số chết, điểm cá nhân và hạng điểm
    /// cá nhân trong trận của người chơi, ai đang giữ thôn giữa. Client JX2 offline không có bảng HUD này (battlestatistic.lua chỉ là hội thoại
    /// NPC) nên theo khuôn hộp phó bản: chỗ đặt do PlaceBoxes lo (màn dọc xếp dưới bảng theo dõi, màn ngang giữa trên). Chỉ đọc state
    /// </summary>
    public sealed partial class Hud
    {
        VisualElement ctBox; string ctKey;

        /// <summary>
        /// Bảng chiến trường mở đủ hay thu về một dòng (chủ dự án báo 28/12/2026: trên điện thoại bảng che phần lớn khung nhìn). Chạm tiêu đề có
        /// mũi tên như bảng theo dõi nhiệm vụ để thu, mở; nhớ lựa chọn trong PlayerPrefs; màn cảm ứng mặc định thu gọn [Đ]. Mọi bảng dùng ctBox
        /// (Nhạn Môn Quan, Thiên Môn Trận, lôi đài nhiều người) theo cùng nút này
        /// </summary>
        bool? ctOpen;
        const string PREF_CT = "lk_ct_open";
        bool CtOpen
        {
            get
            {
                if (ctOpen == null) { try { ctOpen = UnityEngine.PlayerPrefs.GetInt(PREF_CT, Quality.Touch ? 0 : 1) != 0; } catch (Exception) { ctOpen = !Quality.Touch; } }
                return ctOpen.Value;
            }
        }
        void CtToggle()
        {
            ctOpen = !CtOpen; ctKey = null;
            try { UnityEngine.PlayerPrefs.SetInt(PREF_CT, ctOpen.Value ? 1 : 0); UnityEngine.PlayerPrefs.Save(); } catch (Exception) { }
        }

        /// <summary>
        /// Dựng lại bảng: tiêu đề chạm được (mở: tên trận đủ, mũi tên lên; thu: dòng ngắn, mũi tên xuống). Trả true khi bảng đang mở, người gọi
        /// thêm các dòng chi tiết
        /// </summary>
        bool CtHead(string title, string shortLine)
        {
            bool open = CtOpen;
            ctBox.style.display = DisplayStyle.Flex; ctBox.Clear();
            ctBox.style.width = open ? new StyleLength(360) : new StyleLength(StyleKeyword.Auto);
            var head = El(true); head.style.flexDirection = FlexDirection.Row; head.style.alignItems = Align.Center;
            var t = Lbl(open ? title : shortLine, open ? 16 : 14, "#ffe6a8", true); t.style.flexGrow = 1; t.style.flexShrink = 1; t.style.whiteSpace = WhiteSpace.NoWrap;
            head.Add(t);
            var arrow = new HudIcon(open ? "up" : "down"); arrow.style.width = 14; arrow.style.height = 14; arrow.style.flexShrink = 0; arrow.style.marginLeft = 6;
            arrow.Paint(C("#ffd75a"), C("#ffd75a")); head.Add(arrow);
            head.AddManipulator(new Clickable(CtToggle));
            ctBox.Add(head);
            return open;
        }

        void BattleFrame(Game g)
        {
            if (ctBox == null)
            {
                ctBox = Box(12, "#140f0c", 0.92f); Abs(ctBox, null, null);
                // Thân bảng không nhận chạm (khung chơi vẫn chạm xuyên được), chỉ tiêu đề (CtHead) nhận chạm để thu, mở
                ctBox.style.width = 360; ctBox.style.display = DisplayStyle.None; ctBox.pickingMode = PickingMode.Ignore;
                HudAdd(ctBox);
            }
            var b = g?.Bf;
            if (b == null) { if (ctKey != null) { ctKey = null; ctBox.style.display = DisplayStyle.None; } return; }
            if (b.Tmt != null) { TmtFrame(g, b); return; }
            if (b.Qhc != null) { QhcFrame(g, b); return; }
            int left = (int)Math.Ceiling(g.BfLeft()), rank = g.BfRank(out int n), mid = g.BfMidState(out int ours, out int theirs);
            // Mục tiêu trận (Game.ChienTruong.Npc.cs): tướng hai phe (máu theo phần trăm), sĩ quan còn đứng, chủ ba hỏa pháo, ngự đạo
            var mg = g.BfGeneralOf(b.Side); var fg = g.BfGeneralOf(b.Foe);
            string Gen(LacKiem.Core.Actor x, string side) => x != null ? $"{x.Name} {Math.Ceiling(x.Hp / Math.Max(1, x.St.HpMax) * 100)}%"
                : $"chưa ra, còn {g.BfNpcCount(side, ChienTruongMuc.LOOEY)} Hiệu úy, {g.BfNpcCount(side, ChienTruongMuc.CAPTAIN)} Đô thống";
            string Can(int i) { var s0 = g.BfCannonSide(i); return s0 == null ? "trống" : s0 == b.Side ? "ta" : "địch"; }
            string gm = Gen(mg, b.Side), gf = Gen(fg, b.Foe), cans = $"giữa {Can(0)} · Tống {Can(1)} · Liêu {Can(2)}";
            string roads = $"{(g.BfRoadOpen(b.Side) ? "mở" : "chặn")}:{(g.BfRoadOpen(b.Foe) ? "mở" : "chặn")}";
            string key = $"{(CtOpen ? 1 : 0)}:{b.Phase}:{left}:{b.PubMine}:{b.PubTheirs}:{b.MyKills}:{b.MyDeaths}:{b.Pts}:{rank}/{n}:{mid}:{ours}:{theirs}:{gm}:{gf}:{cans}:{roads}";
            if (key == ctKey) return; ctKey = key;
            string clock = $"{left / 60}:{left % 60:00}";
            if (!CtHead($"Nhạn Môn Quan · {(b.Phase == "ready" ? "Chuẩn bị" : "Giao chiến")} {clock}", $"Nhạn Môn {clock} · {Fmt.Num(b.PubMine)}:{Fmt.Num(b.PubTheirs)}")) return;
            Row($"Phe {Points.SideName(b.Side)} {Fmt.Num(b.PubMine)} : {Fmt.Num(b.PubTheirs)} phe {Points.SideName(b.Foe)}",
                b.PubMine > b.PubTheirs ? "#9ff0a8" : b.PubMine < b.PubTheirs ? "#ff9a7a" : "#efe6d4");
            Row($"Hạ {Fmt.Num(b.MyKills)} · Chết {Fmt.Num(b.MyDeaths)} · Điểm {Fmt.Num(b.Pts)} · Hạng {rank}/{n}", "#efe6d4");
            if (b.Phase == "fight")
                Row(mid == 1 ? $"Thôn giữa: phe ta giữ ({ours} người)" : mid == 2 ? $"Thôn giữa: phe địch giữ ({theirs} người)"
                    : mid == 3 ? $"Thôn giữa: đang tranh, ta {ours} : {theirs} địch" : "Thôn giữa: bỏ trống",
                    mid == 1 ? "#9ff0a8" : mid == 2 ? "#ff9a7a" : "#c8bda8");
            if (b.Phase == "fight")
            {
                Row($"Tướng địch: {gf}", fg != null ? "#ffd27a" : "#c8bda8");
                Row($"Tướng ta: {gm}", mg != null ? "#9ff0a8" : "#c8bda8");
                Row($"Hỏa pháo: {cans}", "#efe6d4");
                if (g.BfRoadOpen(b.Side) || g.BfRoadOpen(b.Foe))
                    Row($"Ngự đạo: phe ta {(g.BfRoadOpen(b.Side) ? "đã mở" : "còn chặn")}, phe địch {(g.BfRoadOpen(b.Foe) ? "đã mở" : "còn chặn")}", "#ffd27a");
            }
            void Row(string s, string color) { var l = Lbl(s, 13, color); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 3; ctBox.Add(l); }
        }

        /// <summary>
        /// Bảng theo dõi lôi đài nhiều người (Game.QuanHung.cs): giai đoạn và giờ còn lại, số đấu thủ (đội) còn đứng, số người đã hạ của người chơi (đội
        /// người chơi), người hạ nhiều nhất. Server báo các số này mỗi 20 giây bằng tin trong trận (ReportBattleState), ở đây theo khuôn bảng chiến trường
        /// </summary>
        void QhcFrame(Game g, Game.BattleState b)
        {
            var q = b.Qhc; int left = (int)Math.Ceiling(g.BfLeft()), alive = g.QhcLeft(out int sides); string top = g.QhcTop(out int topK);
            string key = $"qhc:{(CtOpen ? 1 : 0)}:{b.Phase}:{left}:{alive}:{sides}:{b.MyKills}:{g.QhcTeamKills}:{top}:{topK}:{(g.Dead ? 1 : 0)}";
            if (key == ctKey) return; ctKey = key;
            string qclock = $"{left / 60}:{left % 60:00}";
            if (!CtHead($"{QuanHung.Name(q.Team)} trận {q.Round} · {(b.Phase == "ready" ? "Chuẩn bị" : "Giao chiến")} {qclock}",
                q.Team ? $"{QuanHung.Name(q.Team)} {qclock} · còn {sides} đội" : $"{QuanHung.Name(q.Team)} {qclock} · còn {alive} người")) return;
            Row(q.Team ? $"Còn {sides}/{q.Teams} đội, {alive} người đứng trên đài" : $"Còn {alive}/{q.Total} đấu thủ đứng trên đài", "#efe6d4");
            Row(q.Team ? $"Bạn hạ {Fmt.Num(b.MyKills)} · đội hạ {Fmt.Num(g.QhcTeamKills)}" + (g.Dead ? " · bạn đã gục" : "") : $"Bạn hạ {Fmt.Num(b.MyKills)} người", "#9ff0a8");
            if (top != null && topK > 0) Row($"Hạ nhiều nhất: {top} ({Fmt.Num(topK)} người)", "#ffd27a");
            Row(q.Team ? "Đội cuối cùng còn người đứng thắng; hết giờ đội hạ nhiều nhất thắng." : "Người cuối cùng còn đứng thắng; hết giờ người hạ nhiều nhất thắng.", "#c8bda8");
            void Row(string s, string color) { var l = Lbl(s, 13, color); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 3; ctBox.Add(l); }
        }

        /// <summary>
        /// Bảng theo dõi Thiên Môn Trận (Game.ThienMonTran.cs): giai đoạn và giờ còn lại, điểm hai phe trên 1.000, ai giữ bốn trận nhãn, Đại trận kỳ
        /// khi đã hiện, số hạ, số gục, số trận nhãn người chơi đã phá. Server hiện điểm chiếm trận ở bảng TopScore (TMZ_ShowData), ở đây theo khuôn
        /// bảng chiến trường Nhạn Môn
        /// </summary>
        void TmtFrame(Game g, Game.BattleState b)
        {
            var t = b.Tmt; int left = (int)Math.Ceiling(g.BfLeft());
            string eyes = ""; for (int i = 0; i < 4; i++) eyes += (t.Eye[i] == null ? "0" : t.Eye[i] == b.Side ? "1" : "2") + (t.EyeBy[i] == null ? "" : Math.Floor(t.EyeT[i]).ToString());
            string key = $"tmt:{(CtOpen ? 1 : 0)}:{b.Phase}:{left}:{b.PubMine}:{b.PubTheirs}:{b.MyKills}:{b.MyDeaths}:{t.MyEyes}:{eyes}:{t.Flags}:{t.FlagDown[0]}{t.FlagDown[1]}";
            if (key == ctKey) return; ctKey = key;
            string tclock = $"{left / 60}:{left % 60:00}";
            if (!CtHead($"Thiên Môn Trận · {(b.Phase == "ready" ? "Chuẩn bị" : "Giao chiến")} {tclock}", $"Thiên Môn {tclock} · {Fmt.Num(b.PubMine)}:{Fmt.Num(b.PubTheirs)}")) return;
            Row($"Quân {Points.SideName(b.Side)} {Fmt.Num(b.PubMine)} : {Fmt.Num(b.PubTheirs)} Quân {Points.SideName(b.Foe)} · đủ {Fmt.Num(ThienMonTran.WIN_PT)} thì thắng",
                b.PubMine > b.PubTheirs ? "#9ff0a8" : b.PubMine < b.PubTheirs ? "#ff9a7a" : "#efe6d4");
            var sb = new System.Text.StringBuilder("Trận nhãn: ");
            for (int i = 0; i < 4; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(ThienMonTran.EYE_NAME[i]).Append(' ').Append(t.Eye[i] == null ? "trống" : t.Eye[i] == b.Side ? "ta" : "địch");
                if (t.EyeBy[i] != null) sb.Append($" (đang phá {Math.Floor(t.EyeT[i] / ThienMonTran.EYE_T * 100)}%)");
            }
            Row(sb.ToString(), "#efe6d4");
            if (t.Flags)
            {
                int me = b.Side == Points.SIDE_LIEU ? 1 : 0;
                Row($"Đại trận kỳ: kỳ ta {(t.FlagDown[me] ? "đã mất" : "còn")}, kỳ địch {(t.FlagDown[1 - me] ? "đã đoạt" : "còn")}", "#ffd27a");
            }
            Row($"Hạ {Fmt.Num(b.MyKills)} · Chết {Fmt.Num(b.MyDeaths)} · Phá {Fmt.Num(t.MyEyes)} trận nhãn", "#efe6d4");
            void Row(string s, string color) { var l = Lbl(s, 13, color); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 3; ctBox.Add(l); }
        }
    }
}
