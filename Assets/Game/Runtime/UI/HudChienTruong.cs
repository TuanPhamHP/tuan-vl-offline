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

        void BattleFrame(Game g)
        {
            if (ctBox == null)
            {
                ctBox = Box(12, "#140f0c", 0.92f); Abs(ctBox, null, null);
                ctBox.style.width = 360; ctBox.style.display = DisplayStyle.None; ctBox.pickingMode = PickingMode.Ignore;
                HudAdd(ctBox);
            }
            var b = g?.Bf;
            if (b == null) { if (ctKey != null) { ctKey = null; ctBox.style.display = DisplayStyle.None; } return; }
            int left = (int)Math.Ceiling(g.BfLeft()), rank = g.BfRank(out int n), mid = g.BfMidState(out int ours, out int theirs);
            string key = $"{b.Phase}:{left}:{b.PubMine}:{b.PubTheirs}:{b.MyKills}:{b.MyDeaths}:{b.Pts}:{rank}/{n}:{mid}:{ours}:{theirs}";
            if (key == ctKey) return; ctKey = key;
            ctBox.style.display = DisplayStyle.Flex; ctBox.Clear();
            string clock = $"{left / 60}:{left % 60:00}";
            ctBox.Add(Lbl($"Nhạn Môn Quan · {(b.Phase == "ready" ? "Chuẩn bị" : "Giao chiến")} {clock}", 16, "#ffe6a8", true));
            Row($"Phe {Points.SideName(b.Side)} {Fmt.Num(b.PubMine)} : {Fmt.Num(b.PubTheirs)} phe {Points.SideName(b.Foe)}",
                b.PubMine > b.PubTheirs ? "#9ff0a8" : b.PubMine < b.PubTheirs ? "#ff9a7a" : "#efe6d4");
            Row($"Hạ {Fmt.Num(b.MyKills)} · Chết {Fmt.Num(b.MyDeaths)} · Điểm {Fmt.Num(b.Pts)} · Hạng {rank}/{n}", "#efe6d4");
            if (b.Phase == "fight")
                Row(mid == 1 ? $"Thôn giữa: phe ta giữ ({ours} người)" : mid == 2 ? $"Thôn giữa: phe địch giữ ({theirs} người)"
                    : mid == 3 ? $"Thôn giữa: đang tranh, ta {ours} : {theirs} địch" : "Thôn giữa: bỏ trống",
                    mid == 1 ? "#9ff0a8" : mid == 2 ? "#ff9a7a" : "#c8bda8");
            void Row(string s, string color) { var l = Lbl(s, 13, color); l.style.whiteSpace = WhiteSpace.Normal; l.style.marginTop = 3; ctBox.Add(l); }
        }
    }
}
