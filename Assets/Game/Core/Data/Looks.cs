// Port của src/data/looks.ts. Chỉ renderer, UI dùng (gfx/puppet.ts, ui/title.ts, showcase, skilllab); sim, bot, save không import.
// Port phần dữ liệu để lớp hiển thị Unity dùng lại.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public class ArmorLook
    {
        public string Name;
        public string C1, C2, C3;
    }

    /// <summary>Kiểu tai, đuôi, hoa văn của một loài; renderer 3D dựng thân chibi từ các tham số này</summary>
    public class SpeciesLook
    {
        public string Name;
        /// <summary>Lông chính, lông phụ (mõm, má, bụng, đầu đuôi)</summary>
        public string Fur, Fur2;
        /// <summary>'nhon' | 'tron' | 'dai' | 'cup'</summary>
        public string Ear;
        /// <summary>Cỡ tai (1 là vừa), độ dài mõm (0 mõm tịt, 1 mõm dài như cáo)</summary>
        public double EarK, Snout;
        /// <summary>'bong' | 'dai' | 'cut' | 'xoan' | 'manh'</summary>
        public string Tail;
        /// <summary>vang: vằn hổ; mang: mảng đen quanh mắt, tai, tay chân như gấu trúc</summary>
        public string Marks;
        /// <summary>Sừng ('trau' | 'de'), râu dê, má bầu</summary>
        public string Horns;
        public bool? Beard, Chubby;
        /// <summary>Người chơi chọn được lúc tạo nhân vật</summary>
        public bool? Playable;
    }

    public static class Looks
    {
        /// <summary>
        /// Ngoại hình người chơi đi theo đồ đang mặc, không theo phái: mặc cùng bộ đồ thì trông giống nhau.
        /// Phái chỉ thể hiện qua vũ khí (vũ khí sinh theo phái) và màu linh mạch (aura trong SECTS).
        /// Mỗi bậc áo (theo cấp đồ, xem gearTier trong sim/char.ts) có màu riêng; bậc 0 là chưa mặc áo.
        /// </summary>
        public static readonly List<ArmorLook> ARMOR_LOOK = new List<ArmorLook>
        {
            new ArmorLook { Name = "Áo vải thô", C1 = "#8a7a62", C2 = "#4a3e30", C3 = "#c9b48a" },
            new ArmorLook { Name = "Áo vải nhuộm chàm", C1 = "#4f6b7d", C2 = "#2a3540", C3 = "#c9b48a" },
            new ArmorLook { Name = "Áo chẽn da", C1 = "#7a5236", C2 = "#3a2a1e", C3 = "#d6b06a" },
            new ArmorLook { Name = "Áo lụa giang hồ", C1 = "#6a2f3a", C2 = "#2a1a20", C3 = "#e0b860" },
            new ArmorLook { Name = "Giáp vảy", C1 = "#46505a", C2 = "#20252b", C3 = "#c9a24a" },
            new ArmorLook { Name = "Giáp Thiên Cơ", C1 = "#2e2236", C2 = "#140e18", C3 = "#ffcf5c" },
        };

        /* ---------- Muông thú chibi (renderer 3D) ---------- */
        public static readonly JsMap<SpeciesLook> SPECIES = new JsMap<SpeciesLook>
        {
            ["cao"] = new SpeciesLook { Name = "Cáo", Fur = "#d9772e", Fur2 = "#f5ead8", Ear = "nhon", EarK = 1.25, Snout = 1, Tail = "bong", Playable = true },
            ["meo"] = new SpeciesLook { Name = "Mèo", Fur = "#9aa0a8", Fur2 = "#f2eee6", Ear = "nhon", EarK = 0.9, Snout = 0.25, Tail = "dai", Playable = true },
            ["gautruc"] = new SpeciesLook { Name = "Gấu trúc", Fur = "#f1ede4", Fur2 = "#26231f", Ear = "tron", EarK = 1, Snout = 0.35, Tail = "cut", Marks = "mang", Chubby = true, Playable = true },
            ["tho"] = new SpeciesLook { Name = "Thỏ", Fur = "#f2efe9", Fur2 = "#f6d9de", Ear = "dai", EarK = 1, Snout = 0.2, Tail = "cut", Playable = true },
            ["ho"] = new SpeciesLook { Name = "Hổ", Fur = "#e48a2c", Fur2 = "#f7f1e4", Ear = "tron", EarK = 0.85, Snout = 0.45, Tail = "dai", Marks = "vang", Playable = true },
            ["gau"] = new SpeciesLook { Name = "Gấu", Fur = "#7a5232", Fur2 = "#c49a6c", Ear = "tron", EarK = 0.9, Snout = 0.6, Tail = "cut", Chubby = true },
            ["trau"] = new SpeciesLook { Name = "Trâu", Fur = "#5b5450", Fur2 = "#a59b92", Ear = "cup", EarK = 1, Snout = 0.7, Tail = "manh", Horns = "trau", Chubby = true },
            ["cho"] = new SpeciesLook { Name = "Chó", Fur = "#c98d4e", Fur2 = "#f3e6d0", Ear = "cup", EarK = 1.1, Snout = 0.75, Tail = "xoan" },
            ["de"] = new SpeciesLook { Name = "Dê", Fur = "#ebe5d8", Fur2 = "#d4cbbb", Ear = "cup", EarK = 0.9, Snout = 0.6, Tail = "cut", Horns = "de", Beard = true },
            ["soi"] = new SpeciesLook { Name = "Sói", Fur = "#7d8288", Fur2 = "#dcd9d2", Ear = "nhon", EarK = 1.1, Snout = 0.9, Tail = "bong" },
            ["chuot"] = new SpeciesLook { Name = "Chuột", Fur = "#8a8178", Fur2 = "#dccfc0", Ear = "tron", EarK = 1.35, Snout = 0.7, Tail = "manh" },
            ["chon"] = new SpeciesLook { Name = "Chồn", Fur = "#8a5a36", Fur2 = "#ecd8b6", Ear = "tron", EarK = 0.75, Snout = 0.75, Tail = "bong" },
            ["khi"] = new SpeciesLook { Name = "Khỉ", Fur = "#8a6a4a", Fur2 = "#e6cda8", Ear = "tron", EarK = 0.8, Snout = 0.3, Tail = "dai" },
            ["doi"] = new SpeciesLook { Name = "Dơi", Fur = "#4a3a4e", Fur2 = "#8c7a90", Ear = "nhon", EarK = 1.45, Snout = 0.3, Tail = "cut" },
        };
        public static readonly List<string> PLAYABLE_SPECIES = SPECIES.Keys().FindAll(k => SPECIES[k].Playable == true);
    }
}
