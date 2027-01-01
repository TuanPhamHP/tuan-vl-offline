// Tự trồng và thu ba loại cây (nút Auto ở dòng Trồng cây, mục Hằng ngày của bảng Thế Giới; chủ dự án 01/01/2027, thay dòng "Auto không trồng
// và không thu" của docs/thiet-ke/trong-cay.md): auto đứng quanh chỗ bấm trong thành, mỗi loại cây gieo được (Plants.ALL: đủ cấp, có phái, còn
// hạt, còn lượt trong ngày) gieo một cây ở một ô trống quanh đó; trái rơi thì nhặt, kẻ hôi ôm trái thì đuổi, cây chín thì tới thu, rồi gieo tiếp.
// Cây trồng từ trước ở thành khác thì chín rồi mới thần hành tới thu. Hết hạt, đủ số cây trong ngày mà không còn cây nào đang lớn thì dừng hẳn auto
// kèm một dòng nhật ký. Người chơi tự di chuyển thì dừng như tự làm việc sư môn; không chạy cùng truy nã quái, việc sư môn. Không lưu: tải lại
// game là tắt. Chỉ gọi lệnh công khai của Game (Plant, Harvest, MoveTo, Travel; Game.Plant.cs).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;
using LacKiem.Sim;

namespace LacKiem.Bot
{
    public partial class Bot
    {
        /// <summary>Đang tự trồng và thu cây (Bot.TrongCay.cs); không bật cùng lúc với Hunt, SectRun</summary>
        public bool PlantRun { get; private set; }
        /// <summary>Chỗ bấm bắt đầu (gốc các ô gieo) và map của nó</summary>
        Pt plantAt; string plantMap;
        /// <summary>Ô gieo đang đi tới (chỉ số PLANT_SPOT) và giây đã đi; ô đi mãi không tới, hay tới rồi vẫn không gieo được, thì bỏ trong lượt này</summary>
        int plantSpot = -1; double plantWalk; readonly HashSet<int> plantBad = new HashSet<int>();
        /// <summary>Cây chín đang đi tới thu và giây đã đi</summary>
        PlantT plantGo; double plantGoT;
        /// <summary>Ô gieo quanh chỗ bấm, tính theo ô: cách nhau hơn 2 ô để không sát cây khác (Game.PlantWhy)</summary>
        static readonly double[,] PLANT_SPOT = { { 0, 0 }, { 2.6, 0 }, { 0, 2.6 }, { -2.6, 0 }, { 0, -2.6 }, { 2.6, 2.6 }, { -2.6, 2.6 }, { 2.6, -2.6 }, { -2.6, -2.6 }, { 5.2, 0 }, { 0, 5.2 }, { -5.2, 0 }, { 0, -5.2 } };
        /// <summary>Giây đi tới một ô gieo hay một cây chín mà chưa tới thì thôi</summary>
        const double PLANT_WALK = 12;

        const string PLANT_MOVED = "Tự di chuyển nên dừng tự trồng cây.";
        const string PLANT_DONE = "Hết hạt hay đã trồng đủ số cây hôm nay, không còn cây nào đang lớn, dừng tự trồng cây.";

        /// <summary>Loại cây d đủ điều kiện gieo (đủ cấp, có phái, còn hạt, còn lượt hôm nay) và không có cây loại đó đang lớn; cây đã thu còn đứng thì vẫn tính (tàn rồi gieo tiếp)</summary>
        bool PlantSoon(PlantDef d)
        {
            var g = G; var c = g.C;
            return c.Lvl >= d.MinLvl && !(d.NeedSect && c.Sect == "tanthu") && g.SeedHave(d.Seed) >= 1 && g.PlantLeft(d.Id) >= 1 && !c.Plants.Exists(x => x.Kind == d.Id && x.Done <= 0);
        }
        /// <summary>Gieo được ngay (không còn cây nào loại đó đứng trên đất, kể cả cây đã thu chưa tàn); không xét chỗ đứng</summary>
        bool PlantNow(PlantDef d) => PlantSoon(d) && !G.C.Plants.Exists(x => x.Kind == d.Id);
        /// <summary>Còn việc: có loại sắp gieo được, hay còn cây của mình chưa thu (kể cả ở thành khác)</summary>
        bool PlantWork()
        {
            foreach (var d in Plants.ALL) if (PlantSoon(d)) return true;
            foreach (var x in G.C.Plants) if (x.Done <= 0) return true;
            return false;
        }

        /// <summary>Bắt đầu tự trồng và thu cây (bật auto nếu đang tắt, tắt truy nã quái, việc sư môn); trả lý do không bắt đầu được, null là đã bắt đầu</summary>
        public string StartPlant()
        {
            var g = G; if (g.Testing != null) return "Đang thử võ công.";
            if (!g.Town || g.Duel != null || g.InArena || g.Dungeon != null) return "Vào thành rồi mới bật tự trồng cây.";
            if (!PlantWork()) return "Không còn cây nào trồng được hôm nay: hết hạt, chưa đủ cấp hay đã trồng đủ số cây.";
            if (!On) Start();
            Hunt = false; SectRun = false; PlantRun = true; stWasOff = false; Paused = 0;
            plantAt = new Pt(g.Player.X, g.Player.Y); plantMap = g.Map.Def.Id; plantSpot = -1; plantBad.Clear(); plantGo = null;
            Set("Trồng cây"); g.Log("Bắt đầu tự trồng và thu cây.", "bot"); return null;
        }
        /// <summary>Dừng tự trồng cây và tắt auto; why là dòng nhật ký nói lý do</summary>
        public void StopPlant(string why = null) { if (!PlantRun) return; if (why != null) G.Log(why, "bot"); Stop(); }

        /// <summary>
        /// Một nhịp: nhặt trái, đồ rơi quanh người; đuổi kẻ hôi đang ôm trái; tới thu cây chín ở map này; gieo loại gieo được ở ô trống quanh chỗ
        /// bấm; cây chín ở thành khác thì thần hành tới; không thì về chỗ bấm và chờ cây chín. Hết việc thì dừng
        /// </summary>
        void ThinkPlant(double dt)
        {
            var g = G; var c = g.C; var p = g.Player; string here = g.Map.Def.Id;
            if (!PlantWork()) { StopPlant(PLANT_DONE); return; }
            // Trái Bồ Đề Rụng Vàng rơi lúc chín, lúc thu: nhặt trước khi kẻ hôi tới
            if (Loot(dt, 0)) return;
            foreach (var r in g.Robbers)
                if (r.State == 2 && r.Carry != null && Dist(r.X, r.Y, p.X, p.Y) < 12) { Set("Đuổi kẻ hôi trái"); g.MoveTo(r.X, r.Y); return; }
            // Cây chín ở map này: tới trong tầm rồi thu
            PlantT ripe = null; double best = double.MaxValue;
            foreach (var x in c.Plants) { if (x.Map != here || g.PlantStage(x) != 3) continue; double k = Dist(x.X, x.Y, p.X, p.Y); if (k < best) { best = k; ripe = x; } }
            if (ripe != null)
            {
                string nm = ItemLooks.Goods(Plants.Of(ripe.Kind)?.Seed)?.Name ?? "cây";
                if (best <= Plants.REACH - 0.4) { plantGo = null; if (g.Harvest() != null) Set("Thu " + nm); return; }
                if (plantGo != ripe) { plantGo = ripe; plantGoT = 0; }
                else if ((plantGoT += dt) > PLANT_WALK) { StopPlant("Không tới được cây " + nm + " đã chín, dừng tự trồng cây."); return; }
                Set("Tới thu " + nm); if (p.Path.Count == 0 || g.Order != null) g.MoveTo(ripe.X, ripe.Y); return;
            }
            // Ở map chỗ bấm: gieo loại gieo được, ngay chỗ đang đứng nếu được, không thì ở ô trống quanh chỗ bấm
            if (here == plantMap && g.Town)
                foreach (var d in Plants.ALL)
                {
                    if (!PlantNow(d)) continue;
                    if (g.PlantWhy(d.Id) == null) { g.Plant(d.Id); plantSpot = -1; Set("Gieo " + (ItemLooks.Goods(d.Seed)?.Name ?? "cây")); return; }
                    int s = PlantFree(); if (s < 0) { StopPlant("Quanh chỗ bấm không còn ô trống để gieo, dừng tự trồng cây."); return; }
                    double sx = plantAt.X + PLANT_SPOT[s, 0], sy = plantAt.Y + PLANT_SPOT[s, 1];
                    if (plantSpot != s) { plantSpot = s; plantWalk = 0; }
                    else if ((plantWalk += dt) > PLANT_WALK) { plantBad.Add(s); plantSpot = -1; return; }
                    if (Dist(p.X, p.Y, sx, sy) > 0.35) { Set("Tới chỗ gieo"); if (p.Path.Count == 0 || g.Order != null) g.MoveTo(sx, sy); return; }
                    // Tới ô rồi mà vẫn không gieo được (PlantWhy báo sát người, sát cây): bỏ ô này
                    plantBad.Add(s); plantSpot = -1; return;
                }
            // Cây chín ở thành khác: thần hành tới thu
            foreach (var x in c.Plants)
                if (x.Map != here && x.Done <= 0 && g.PlantStage(x) == 3)
                {
                    Set("Lên đường thu cây ở " + (World.MAP[x.Map]?.Name ?? x.Map)); if (!g.Travel(x.Map)) StopPlant("Không thần hành được tới chỗ cây đã chín, dừng tự trồng cây.");
                    return;
                }
            if (here != plantMap) { Set("Về chỗ trồng cây"); if (!g.Travel(plantMap)) StopPlant("Không thần hành được về chỗ trồng cây, dừng tự trồng cây."); return; }
            double wait = double.MaxValue; foreach (var x in c.Plants) if (x.Done <= 0) wait = Math.Min(wait, g.PlantLeftSec(x));
            Set(wait < double.MaxValue ? "Chờ cây chín: " + Js.Grp(Math.Ceiling(wait)) + " giây" : "Chờ cây đã thu tàn để gieo tiếp");
        }

        /// <summary>Ô gieo còn trống quanh chỗ bấm (đi được, cách cây của mình trên map hơn 2 ô, cách NPC hơn 1,6 ô, chưa bị bỏ); không còn thì −1</summary>
        int PlantFree()
        {
            var g = G; var map = g.Map; string id = map.Def.Id;
            for (int i = 0; i < PLANT_SPOT.GetLength(0); i++)
            {
                if (plantBad.Contains(i)) continue;
                double x = plantAt.X + PLANT_SPOT[i, 0], y = plantAt.Y + PLANT_SPOT[i, 1];
                if (PathFind.Blocked(map, x, y)) continue;
                bool ok = true;
                foreach (var t in g.C.Plants) if (t.Map == id && Dist(t.X, t.Y, x, y) < 2.05) { ok = false; break; }
                if (ok) foreach (var n in World.NpcsOf(id)) if (Dist(n.X, n.Y, x, y) < 1.7) { ok = false; break; }
                if (ok) return i;
            }
            return -1;
        }
    }
}
