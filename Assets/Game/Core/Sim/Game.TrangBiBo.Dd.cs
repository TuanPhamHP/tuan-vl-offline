// Nguồn nhận bộ Diệu Dương, Thiên Cung, Chiến Cuồng (docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 10.3; dữ liệu Data/TrangBiBoDdGen.cs, luật
// Data/TrangBiBoDd.cs). Ba cửa hàng equip_shop của server: tiệm 13 mở khi dùng Thiên Môn Kim Lệnh, tiệm 3027 mở khi dùng Ma Tinh, tiệm 3034 ở
// Thần Hành Thái Bảo Đới Tông ba thành. Quầy bày món ra; mỗi món có các cách đổi: đổi thẳng bằng nguyên liệu (dd0, cc0) hay nâng món gốc đang
// mặc qua khung nâng đồ chiến trường (Game.CtUp). Món ra luôn khóa.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        NpcShop ddShop; string ddShopKey;
        /// <summary>Tiệm npcId là một trong ba tiệm của bộ này: tiệm 13, tiệm 3027 (mở bằng món) hay Đới Tông (vai LuongSon.ROLE)</summary>
        public static bool DdShopNpc(string npcId) => TrangBiBoDd.ItemShop(npcId) || World.Npc(npcId)?.Role == LuongSon.ROLE;

        /// <summary>
        /// Quầy của tiệm npcId cho người chơi: mọi món ra của các cách đổi làm ở đó, hợp lưu phái, giới tính, dáng, có mẫu trong bảng đồ, xếp theo ô
        /// (nón, áo, quần, vũ khí, trang sức) rồi theo mã. Giá tiền là vàng của cách đổi thẳng (0 nếu món chỉ có khi nâng). Null khi chưa có nhánh
        /// </summary>
        NpcShop DdShop(string npcId)
        {
            var c = C; if (!Jx2Items.Loaded || string.IsNullOrEmpty(c.Branch)) return null;
            string kind = npcId == TrangBiBoDd.DD_SHOP ? "dd" : npcId == TrangBiBoDd.TC_SHOP ? "tc" : "cc";
            string key = kind + c.Branch + c.Gender;
            if (ddShop != null && ddShopKey == key) return ddShop;
            var seen = new HashSet<string>(); var list = new List<(int o, string t, double price)>();
            foreach (var p in DdAllPairs())
            {
                if (!TrangBiBoDd.At(p.Recipe, npcId, World.Npc(npcId)?.Role) || !DdFits(p)) continue;
                double price = TrangBiBoDd.IsBuy(p.Recipe) ? TrangBiBo.Money(TrangBiBoCt.CostOf(p).Vang) : 0;
                if (!seen.Add(p.To)) { if (price > 0) for (int i = 0; i < list.Count; i++) if (list[i].t == p.To) list[i] = (list[i].o, p.To, price); continue; }
                list.Add((TrangBiBoDd.GroupOrder(p.Group), p.To, price));
            }
            list.Sort((a, b) => a.o != b.o ? a.o.CompareTo(b.o) : string.CompareOrdinal(a.t, b.t));
            var w = new List<ShopWare>(); foreach (var x in list) w.Add(new ShopWare(x.t, x.price));
            string name = kind == "dd" ? "Đổi trang bị Thông Thiên Diệu Dương" : kind == "tc" ? "Cửa hàng Ma Tinh Giới Chỉ cấp 3" : "Tiệm Chiến Cuồng";
            ddShopKey = key; return ddShop = new NpcShop { Id = kind + ":" + c.Branch, Name = name, Wares = w.ToArray() };
        }
        /// <summary>Mọi cặp của ba tiệm (đổi thẳng lẫn nâng), một lần mỗi phiên</summary>
        List<CtUpPair> DdAllPairs()
        {
            if (ddAll != null) return ddAll;
            var r = new List<CtUpPair>(); var from = new HashSet<string>();
            foreach (var src in new[] { TrangBiBoDdGen.PAIRS, TrangBiBoDd.NHKT_PAIRS })
                foreach (var s in src)
                {
                    var f = s.Split('|'); string k = f[2] == "" ? "#" + f[0] : f[2];
                    if (!from.Add(k)) continue;
                    foreach (var p in TrangBiBoCt.PairsOf(k)) if (TrangBiBoDd.Is(p.Recipe)) r.Add(p);
                }
            return ddAll = r;
        }
        List<CtUpPair> ddAll;
        /// <summary>Cặp hợp người chơi: lưu phái của món ra, giới tính, dáng, món ra có mẫu</summary>
        bool DdFits(CtUpPair p) => (string.IsNullOrEmpty(p.Route) || TrangBiBoCt.BranchOfRoute(p.Route) == C.Branch) && CtFits(p);

        /// <summary>Các cách có món t ở tiệm npcId: đổi thẳng trước, rồi các cách nâng (mỗi món gốc, mỗi cách trả một dòng)</summary>
        public List<CtUpPair> DdWays(string npcId, string t)
        {
            var r = new List<CtUpPair>();
            foreach (var p in DdAllPairs())
                if (p.To == t && TrangBiBoDd.At(p.Recipe, npcId, World.Npc(npcId)?.Role) && DdFits(p)) r.Add(p);
            r.Sort((a, b) => (TrangBiBoDd.IsBuy(a.Recipe) ? 0 : 1).CompareTo(TrangBiBoDd.IsBuy(b.Recipe) ? 0 : 1));
            return r;
        }
        /// <summary>Món gốc của cách nâng p mà người chơi đang mặc; null nếu không mặc (hay p là đổi thẳng)</summary>
        public Item DdWorn(CtUpPair p)
        {
            if (p == null || string.IsNullOrEmpty(p.From)) return null;
            foreach (var kv in C.Equip) if (kv.Value?.T == p.From) return kv.Value;
            return null;
        }
        /// <summary>Dòng giá đọc được của cách p: nguyên liệu, vàng, cường hóa cần, luật cường hóa của món ra</summary>
        public string DdCostText(CtUpPair p)
        {
            var cost = TrangBiBoCt.CostOf(p); if (cost == null) return "";
            var parts = new List<string>();
            foreach (var (id, n) in TrangBiBoCt.Mats(cost)) parts.Add(Js.Grp(n) + " " + CtMatName(id));
            if (cost.Vang > 0) parts.Add(Js.Grp(cost.Vang) + " vàng");
            string s = string.Join(", ", parts);
            if (cost.NeedPlus > 0) s += ", món gốc từ +" + Js.Grp(cost.NeedPlus);
            var rt = TrangBiBoDd.RuleText(p.Recipe, p.Group); if (rt != "" && Jx2Items.Get(p.To)?.Slot != "ring") s += " (" + rt + ")";
            return s;
        }
        /// <summary>Vì sao chưa làm được cách p ở tiệm npcId; null là làm được (đổi thẳng xét như mua, nâng xét món gốc đang mặc rồi CtUpWhy)</summary>
        public string DdWhy(string npcId, CtUpPair p)
        {
            if (p == null) return "Không có cách đổi này.";
            if (TrangBiBoDd.IsBuy(p.Recipe)) return BuyWareWhy(npcId, p.To);
            var src = DdWorn(p);
            if (src == null) return "Phải đang mặc " + (Jx2Items.Get(p.From)?.Name ?? "món gốc") + " mới nâng được.";
            return CtUpWhy(src, npcId, p);
        }
        /// <summary>Làm cách p ở tiệm npcId: đổi thẳng thì món mới vào túi, nâng thì món gốc đang mặc thành món ra; trả món nhận được hay null</summary>
        public Item DdDo(string npcId, CtUpPair p)
        {
            if (DdWhy(npcId, p) != null) return null;
            return TrangBiBoDd.IsBuy(p.Recipe) ? BuyWare(npcId, p.To) : CtUp(DdWorn(p), npcId, p);
        }
        /// <summary>Cách đổi thẳng món t ở tiệm npcId (dd0, cc0); null nếu món chỉ có khi nâng</summary>
        CtUpPair DdBuyPair(string npcId, string t)
        {
            foreach (var p in DdWays(npcId, t)) if (TrangBiBoDd.IsBuy(p.Recipe)) return p;
            return null;
        }
    }
}
