// Thành thị dạng dữ liệu (the-gioi-v2.md mục 3): mỗi thành một TownDef; sim và renderer cùng đọc.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    /// <summary>
    /// Bố cục một thành thị: công trình, vật trang trí, mặt đường, cổng, điểm tới và các "chỗ đứng" có tên cho NPC.
    /// Tọa độ theo ô, gốc ở góc trên trái, y hướng xuống (nam), như Lạc Hà Trấn (Town.cs).
    /// </summary>
    public sealed class TownDef
    {
        public string Id;
        /// <summary>Cạnh map, ô (phải khớp MapDef.Size của map cùng id)</summary>
        public double Size;
        /// <summary>Bộ tranh: 'linhthach' (Lạc Hà Trấn cũ) | 'tong' (thành thị kiểu Bắc Tống)</summary>
        public string Style = "tong";
        public List<Bld> Blds = new List<Bld>();
        public List<TownProp> Props = new List<TownProp>();
        /// <summary>Mặt đường lát (chỉ để vẽ nền, không ảnh hưởng chỗ đi được); mỗi phần tử là Rect [x0, y0, x1, y1)</summary>
        public List<double[]> Roads = new List<double[]>();
        /// <summary>Sân, quảng trường lát đá (vẽ nền)</summary>
        public List<double[]> Plazas = new List<double[]>();
        public List<TownGate> Gates = new List<TownGate>();
        /// <summary>Cầu cạn (chỉ Lạc Hà Trấn có); null là không có</summary>
        public RailDef Rail;
        /// <summary>Điểm tới khi Thần hành vào thành, hồi sinh</summary>
        public Pt Entry;
        /// <summary>Bề dày tường vành đai, ô</summary>
        public double Wall = 2;
        /// <summary>Chỗ đứng có tên cho NPC (khóa ở Towns.SPOT_KEYS); ô đó phải đi tới được từ Entry</summary>
        public Dictionary<string, Pt> Spots = new Dictionary<string, Pt>();

        /// <summary>Ô thuộc tường vành đai</summary>
        public bool IsWall(double x, double y) => Math.Min(Math.Min(x, y), Math.Min(Size - 1 - x, Size - 1 - y)) < Wall;

        /// <summary>Chỗ đứng theo khóa; thiếu khóa thì trả null</summary>
        public Pt Spot(string key) => key != null && Spots.TryGetValue(key, out var p) ? p : null;
    }

    /// <summary>Sổ đăng ký thành thị theo id map. Thành mới khai ở TownsV2.ALL (Towns2.cs).</summary>
    public static class Towns
    {
        /// <summary>
        /// Khóa chỗ đứng mà thành nào cũng phải có: dược điếm, tiệm binh khí (thợ rèn), tạp hóa, tiệm y phục, tiệm trang sức, tửu lầu,
        /// tiêu cục, thủ khố, võ sư, nha môn (quan phủ), bảng cáo thị, xa phu, sứ giả môn phái, bốn cổng, sáu chỗ ở quảng trường,
        /// miếu, bốn chỗ trong hẻm.
        /// </summary>
        public static readonly string[] SPOT_KEYS =
        {
            "duoc_diem", "binh_khi", "tap_hoa", "y_phuc", "trang_suc", "tuu_lau", "tieu_cuc", "thu_kho", "vo_su", "nha_mon",
            "bang_cao_thi", "xa_phu", "su_gia", "cong_bac", "cong_nam", "cong_dong", "cong_tay",
            "quang_truong_1", "quang_truong_2", "quang_truong_3", "quang_truong_4", "quang_truong_5", "quang_truong_6",
            "mieu", "hem_1", "hem_2", "hem_3", "hem_4",
        };

        static Dictionary<string, TownDef> all;

        static Dictionary<string, TownDef> All()
        {
            if (all != null) return all;
            var d = new Dictionary<string, TownDef> { ["lacha"] = Lacha() };
            foreach (var t in TownsV2.ALL) d[t.Id] = t;
            return all = d;
        }

        /// <summary>Thành thị của map; map không phải thành thì trả null</summary>
        public static TownDef Of(string mapId) => mapId != null && All().TryGetValue(mapId, out var t) ? t : null;

        public static IEnumerable<TownDef> Each() => All().Values;

        /// <summary>Lạc Hà Trấn: bọc dữ liệu sẵn có ở Town.cs</summary>
        static TownDef Lacha()
        {
            var t = new TownDef
            {
                Id = "lacha", Size = 72, Style = "linhthach", Blds = Town.BLDS, Props = Town.TPROPS, Roads = Town.ROADS,
                Plazas = new List<double[]> { Town.SQUARE }, Gates = Town.GATES, Rail = Town.RAIL, Entry = Town.TOWN_ENTRY, Wall = Town.WALL,
            };
            return t;
        }
    }
}
