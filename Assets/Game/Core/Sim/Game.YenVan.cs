// Kiếm Đãng Yến Vân (Data/YenVan.cs, docs/thiet-ke/kiem-dang-yen-van.md) chạy trên khung phó bản chung (Sim/Game.Dungeon.cs) với
// DungeonState.Id = YenVan.ID. Vòng A2 tách phần chung khỏi phần gắn cứng Tàng Kiếm: map của ải (DunMap), ải cuối (DunLast), nhịp mỗi nhịp
// (TickYv), đích của auto (YvGoal); Tàng Kiếm chạy y như cũ. Vào phó bản (vòng A3) và nhịp ải chuẩn bị, chiến đấu, qua ải (vòng A4) làm sau.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>
    /// Phần riêng của Kiếm Đãng Yến Vân trong DungeonState: độ khó (YenVan.NORMAL, HERO), chế độ Sao chép, giây còn lại của cả phó bản
    /// (YenVan.MISSION), pha của ải ("prep" chuẩn bị, "fight" chiến đấu, "flip" qua ải và lật bài) và giây còn lại của pha, số lưu phái của
    /// đội lúc vào (hệ số kinh nghiệm)
    /// </summary>
    public sealed class YvState
    {
        public int Mode = YenVan.NORMAL; public bool Copy;
        public double MissionLeft = YenVan.MISSION;
        public string Phase = "prep"; public double PhaseLeft = YenVan.PREP;
        public int Routes;
    }

    public partial class Game
    {
        /// <summary>Đang ở trong Kiếm Đãng Yến Vân</summary>
        public bool InYenVan => Dungeon != null && Dungeon.Id == YenVan.ID;

        /// <summary>Map của ải đang đứng: Kiếm Đãng cả năm ải chung một map (mẫu 8013), Tàng Kiếm mỗi ải một map</summary>
        static string DunMap(DungeonState d) => d.Id == YenVan.ID ? YenVanGen.MAP : TangKiemGen.MAP[d.Stage];
        /// <summary>Ải cuối của phó bản (Kiếm Đãng: ải 5, Sao chép là ải riêng; Tàng Kiếm: ải cuối đang mở)</summary>
        static int DunLast(DungeonState d) => d.Id == YenVan.ID ? (d.Yv != null && d.Yv.Copy ? YenVan.COPY_STAGE : YenVan.LAST) : TangKiem.LAST_STAGE;

        /// <summary>
        /// Mỗi nhịp khi đang ở Kiếm Đãng (TickDungeon gọi sau khi xét đổi map): đếm 60 phút của cả phó bản, hết giờ thì cả đội về Thành Đô.
        /// Nhịp chuẩn bị, chiến đấu, qua ải thêm ở vòng A4
        /// </summary>
        void TickYv(DungeonState d, double dt)
        {
            var y = d.Yv ??= new YvState();
            y.MissionLeft -= dt;
            if (y.MissionLeft <= 0) { LeaveDungeon($"Hết {Js.Num(YenVan.MISSION / 60)} phút, {YenVan.NAME} đóng lại, cả đội được đưa về thành."); return; }
        }

        /// <summary>Đích của auto trong Kiếm Đãng: thêm ở vòng A4, A16; chưa có thì null (auto đánh quanh chỗ đứng)</summary>
        Pt YvGoal(DungeonState d) => null;
    }
}
