// Kinh mạch (Data/KinhMach.cs; bản tra cứu research/kinh-mach/kinh-mach.md): lên cảnh giới ở Nhạc Bất Quần (Hoa Sơn), nhận chân khí, đả thông huyệt
// theo KMeridian::CanNodeLevelUp, NodeLevelUp của engine; tầng 4–6 có tỉ lệ, thất bại mất cả chân khí lẫn vật liệu. Ghép Ngân Nhân, tẩy mạch bằng
// Dịch Cân Đan, Tụ Linh Hoàn khi ủy thác rời mạng. Mọi số ở c.Mats; tỉ lệ đả thông gieo bằng RNG riêng để không lệch chuỗi chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng kmRng;
        /// <summary>RNG riêng của Kinh mạch (tỉ lệ đả thông tầng 4..6)</summary>
        Rng KmRng => kmRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x6c8e9cf5);
        /// <summary>Cảnh giới hiện tại (0 là chưa có), Khí Hải (chân khí chưa dùng), tầng của huyệt id</summary>
        public int KmRealm => C.Mats == null ? 0 : (int)Math.Max(0, C.Mats[KinhMach.K_REALM]);
        public double KmQi => C.Mats == null ? 0 : Math.Max(0, C.Mats[KinhMach.K_QI]);
        public int KmLevel(int id) => C.Mats == null ? 0 : (int)Math.Max(0, C.Mats[KinhMach.NodeKey(id)]);
        /// <summary>Đan Điền: chân khí đã đổ vào các huyệt (mạch mach, −1 là cả bốn mạch), tính lại từ tầng huyệt</summary>
        public double KmDanTian(int mach = -1)
        {
            double s = 0;
            foreach (var n in KinhMach.NODES) { if (mach >= 0 && n.Mach != mach) continue; int l = KmLevel(n.Id); for (int k = 0; k < l && k < n.Qi.Length; k++) s += n.Qi[k]; }
            return s;
        }
        /// <summary>Trần chân khí của cảnh giới hiện tại; sức chứa còn lại (trần − Đan Điền − Khí Hải)</summary>
        public double KmCap => KinhMach.MAX_QI[Math.Min(KmRealm, KinhMach.MAX_QI.Length - 1)];
        public double KmRoom => Math.Max(0, KmCap - KmDanTian() - KmQi);

        /// <summary>Nhận chân khí (AwardGenuineQi): cộng vào Khí Hải, kẹp ở trần cảnh giới trừ Đan Điền, phần thừa mất; chưa có cảnh giới thì không nhận. Trả số thực nhận</summary>
        public double KmGainQi(double n, string from)
        {
            if (!(n > 0) || KmRealm < 1 || Testing != null) return 0;
            double add = Math.Min(n, KmRoom); if (add <= 0) return 0;
            C.Mats[KinhMach.K_QI] = KmQi + add;
            if (from != null) Log($"{from}: nhận {Js.Num(add)} chân khí" + (add < n ? $" (đã đầy, mất {Js.Num(n - add)})." : "."), "good");
            Rev++; return add;
        }

        /// <summary>Vì sao chưa dùng được món kinh mạch id ở Túi đồ (UseGoodsWhy gọi); null là được: đan dược, đã có cảnh giới, còn sức chứa</summary>
        string KmUseGoodsWhy(string id)
        {
            var nm = ItemLooks.Goods(id)?.Name;
            if (id == KinhMach.DICH_CAN) return "Dùng ở bảng Kinh mạch: bấm Tẩy mạch ở mạch muốn tẩy.";
            if (id == KinhMach.TU_LINH_HOAN) return GoodsAll(id) < 1 ? $"Không có {nm} trong hành trang." : null;
            if (KinhMach.QiOf(id) <= 0) return "Mang tới Nhạc Bất Quần ở Hoa Sơn để đột phá cảnh giới, đả thông huyệt.";
            if (GoodsAll(id) < 1) return $"Không có {nm} trong hành trang.";
            if (KmRealm < 1) return "Chưa có cảnh giới Kinh mạch, gặp Nhạc Bất Quần ở Hoa Sơn để đột phá.";
            if (KmRoom <= 0) return $"Chân khí đã đầy trần {Js.Num(KmCap)} của cảnh giới {KinhMach.REALM[KmRealm]}.";
            return null;
        }
        /// <summary>Dùng một đan dược kinh mạch: trừ một viên, cộng chân khí</summary>
        bool KmUseGoods(string id)
        {
            if (KmUseGoodsWhy(id) != null) return false;
            TakeGoods(id, 1);
            if (id == KinhMach.TU_LINH_HOAN)
            {
                C.Mats[KinhMach.K_TU_LINH_S] = Math.Max(0, C.Mats[KinhMach.K_TU_LINH_S]) + KinhMach.TU_LINH_MIN * 60;
                Log($"Dùng {ItemLooks.Goods(id)?.Name}: còn {Js.Num(Math.Floor(KmTuLinhMin))} phút Tụ Linh, ủy thác rời mạng mỗi phút được {Js.Num(KinhMach.TU_LINH_QI_MIN)} chân khí.", "good");
                Rev++; return true;
            }
            KmGainQi(KinhMach.QiOf(id), "Dùng " + ItemLooks.Goods(id)?.Name); return true;
        }
        /// <summary>Phút Tụ Linh còn lại</summary>
        public double KmTuLinhMin => C.Mats == null ? 0 : Math.Max(0, C.Mats[KinhMach.K_TU_LINH_S]) / 60;
        /// <summary>
        /// SpendOffline gọi mỗi nhịp ủy thác rời mạng có thật: trừ dt giây Tụ Linh, cộng 1 chân khí mỗi phút (gom phần lẻ, chỉ cộng số tròn).
        /// Không cấp phát
        /// </summary>
        void KmOfflineTick(double dt)
        {
            var m = C.Mats; double pool = m[KinhMach.K_TU_LINH_S]; if (!(pool > 0)) return;
            double t = Math.Min(dt, pool); m[KinhMach.K_TU_LINH_S] = pool - t > 1e-6 ? pool - t : 0;
            double du = Math.Max(0, m[KinhMach.K_TU_LINH_DU]) + t / 60 * KinhMach.TU_LINH_QI_MIN, whole = Math.Floor(du);
            m[KinhMach.K_TU_LINH_DU] = du - whole;
            if (whole > 0) KmGainQi(whole, null);
        }

        /// <summary>Đủ điều kiện cấp của cảnh giới r: cấp ≥ UP_LVL, đã trùng sinh thì luôn đạt</summary>
        bool KmLvlOk(int r) => KinhMach.UP_REBIRTH[r] > 0 ? C.Rebirth >= KinhMach.UP_REBIRTH[r] && C.Lvl >= KinhMach.UP_LVL[r] : C.Rebirth >= 1 || C.Lvl >= KinhMach.UP_LVL[r];
        /// <summary>Vì sao chưa lên được cảnh giới kế tiếp; null là được: gần Nhạc Bất Quần, cảnh giới mở ở vòng này, đủ cấp, kinh nghiệm, vật phẩm</summary>
        public string KmUpWhy()
        {
            if (!Near(KinhMach.ROLE)) return "Phải đứng gần Nhạc Bất Quần ở Hoa Sơn.";
            int r = KmRealm + 1;
            if (r > KinhMach.UpMax) return r > KinhMach.REALM.Length - 1 ? "Đã ở cảnh giới cao nhất." : $"Cảnh giới {KinhMach.REALM[r]} chưa mở.";
            if (!KmLvlOk(r)) return KinhMach.UP_REBIRTH[r] > 0 ? $"Cần trùng sinh {Js.Num(KinhMach.UP_REBIRTH[r])} lần và cấp {Js.Num(KinhMach.UP_LVL[r])} mới lên được {KinhMach.REALM[r]}." : $"Cần cấp {Js.Num(KinhMach.UP_LVL[r])} mới lên được {KinhMach.REALM[r]}.";
            if (r == KinhMach.REALM.Length - 1)
                foreach (var last in KinhMach.LAST) if (KmLevel(last) < KinhMach.SAINT_LAST) return $"Cần {KinhMach.Node(last).Name} đạt tầng {KinhMach.SAINT_LAST} (đủ bốn huyệt cuối mạch) mới lên được {KinhMach.REALM[r]}.";
            double xp = KinhMach.UpXp(r, C.Lvl); if (C.Xp < xp) return $"Cần {Js.Num(xp)} kinh nghiệm (đang có {Js.Num(C.Xp)}).";
            foreach (var (id, n) in KinhMach.UP_ITEMS[r]) if (GoodsAll(id) < n) return $"Cần {Js.Num(n)} {ItemLooks.Goods(id)?.Name ?? id}.";
            return null;
        }
        /// <summary>Lên cảnh giới kế tiếp: trừ kinh nghiệm, vật phẩm; mở trần tiềm năng và tầng huyệt mới</summary>
        public bool KmUp()
        {
            var why = KmUpWhy(); if (why != null) { Log(why, "bad"); return false; }
            int r = KmRealm + 1; C.Xp -= KinhMach.UpXp(r, C.Lvl);
            foreach (var (id, n) in KinhMach.UP_ITEMS[r]) TakeGoods(id, n);
            C.Mats[KinhMach.K_REALM] = r; Refresh();
            Log($"Kinh mạch đột phá, lên cảnh giới {KinhMach.REALM[r]}: trần chân khí {Js.Num(KinhMach.MAX_QI[r])}, trần mỗi tiềm năng {Js.Num(KinhMach.ATTR_CAP[r])}, mở huyệt tầng {r}.", "good");
            if (KinhMach.UpNews(r)) Log($"Chúc mừng {C.Name} kinh mạch đột phá, đạt cảnh giới {KinhMach.REALM[r]}!", "ht");
            Rev++; return true;
        }

        /// <summary>
        /// Vì sao chưa đả thông được tầng kế tiếp của huyệt id; null là được (KMeridian::CanNodeLevelUp): chưa tới tầng tối đa; có một huyệt nối vào
        /// đạt tầng đó (huyệt gốc thì huyệt cuối của mạch đạt tầng trước); cảnh giới ≥ tầng; ba huyệt tương xung; đủ chân khí trong Khí Hải và
        /// Đan Điền cộng chân khí cần không vượt trần. Bách Li tầng 1 của server còn đòi Lăng Ba Vi Bộ cấp 8, game chưa có chiêu này nên bỏ [Đ]
        /// </summary>
        public string KmNodeWhy(int id)
        {
            var n = KinhMach.Node(id); if (n == null) return "Không có huyệt này.";
            if (KmRealm < 1) return "Chưa có cảnh giới, gặp Nhạc Bất Quần ở Hoa Sơn để đột phá.";
            int l = KmLevel(id) + 1; if (l > KinhMach.MAX_LEVEL) return $"{n.Name} đã đả thông hết {KinhMach.MAX_LEVEL} tầng.";
            if (KmRealm < l) return $"Cần cảnh giới {KinhMach.REALM[l]} mới đả thông tầng {l}.";
            if (KinhMach.IsRoot(id))
            {
                int last = KinhMach.LAST[n.Mach]; if (l > 1 && KmLevel(last) < l - 1) return $"{KinhMach.Node(last).Name} phải đạt tầng {l - 1} trước.";
            }
            else
            {
                bool pre = false; foreach (var p in n.Pre) if (KmLevel(p) >= l) { pre = true; break; }
                if (!pre) { var names = new List<string>(); foreach (var p in n.Pre) names.Add(KinhMach.Node(p)?.Name); return $"Cần {string.Join(" hay ", names)} đạt tầng {l} trước."; }
            }
            if (Array.IndexOf(KinhMach.CLASH, id) >= 0)
                foreach (var o in KinhMach.CLASH) if (o != id && KmLevel(o) > 0) return $"{n.Name} tương xung với {KinhMach.Node(o).Name} đã mở.";
            double q = n.Qi[l - 1];
            if (KmQi < q) return $"Cần {Js.Num(q)} chân khí trong Khí Hải (đang có {Js.Num(KmQi)}).";
            if (KmDanTian() + q > KmCap) return $"Đan Điền đã gần đầy trần {Js.Num(KmCap)} của cảnh giới {KinhMach.REALM[KmRealm]}.";
            var (mid, mn) = KinhMach.MAT[l]; if (mid != null && GoodsAll(mid) < mn) return $"Mỗi lần thử tầng {l} cần {Js.Num(mn)} {ItemLooks.Goods(mid)?.Name}.";
            return null;
        }
        /// <summary>Đả thông tầng kế tiếp của huyệt id (KMeridian::NodeLevelUp): trừ chân khí ở Khí Hải, tăng tầng, gắn thuộc tính mới</summary>
        public bool KmNodeUp(int id)
        {
            var why = KmNodeWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var n = KinhMach.Node(id); int l = KmLevel(id) + 1; double q = n.Qi[l - 1];
            C.Mats[KinhMach.K_QI] = KmQi - q;
            var (mid, mn) = KinhMach.MAT[l]; if (mid != null) TakeGoods(mid, mn);
            // Tầng có tỉ lệ: gieo random(10000) + 1 như engine, lớn hơn tỉ lệ là thất bại, không trả chân khí và vật liệu
            if (KinhMach.RATE[l] < 10000 && Math.Floor(KmRng.Next() * 10000) + 1 > KinhMach.RATE[l])
            {
                Log($"Đả thông {n.Name} tầng {l} thất bại: mất {Js.Num(q)} chân khí" + (mid != null ? $" và {Js.Num(mn)} {ItemLooks.Goods(mid)?.Name}." : "."), "bad");
                Rev++; return false;
            }
            C.Mats[KinhMach.NodeKey(id)] = l; Refresh();
            Log($"Đả thông {n.Name} tầng {l}" + (q > 0 ? $", tốn {Js.Num(q)} chân khí." : "."), "good");
            Rev++; return true;
        }
        /// <summary>Tỉ lệ thành công (phần trăm) của lần đả thông tầng kế tiếp của huyệt id</summary>
        public double KmNodeRate(int id) { int l = KmLevel(id) + 1; return l > KinhMach.MAX_LEVEL ? 0 : KinhMach.RATE[l] / 100; }

        /// <summary>Vì sao chưa ghép được n Ngân Nhân; null là được: gần Nhạc Bất Quần, đủ Đồng Nhân và vàng</summary>
        public string KmCraftWhy(double n = 1)
        {
            if (!Near(KinhMach.ROLE)) return "Phải đứng gần Nhạc Bất Quần ở Hoa Sơn.";
            if (!(n >= 1)) return "Số lượng không hợp lệ.";
            if (GoodsAll(KinhMach.DONG_NHAN) < KinhMach.CRAFT_DONG * n) return $"Cần {Js.Num(KinhMach.CRAFT_DONG * n)} {ItemLooks.Goods(KinhMach.DONG_NHAN)?.Name}.";
            if (C.Money < TrangBiBo.Money(KinhMach.CRAFT_VANG * n)) return $"Cần {Economy.Money(TrangBiBo.Money(KinhMach.CRAFT_VANG * n))}.";
            return null;
        }
        /// <summary>Số Ngân Nhân ghép được ngay</summary>
        public double KmCraftMax() => Math.Floor(Math.Min(GoodsAll(KinhMach.DONG_NHAN) / KinhMach.CRAFT_DONG, C.Money / TrangBiBo.Money(KinhMach.CRAFT_VANG)));
        /// <summary>Ghép n Ngân Nhân: 3 Đồng Nhân + 100 vàng mỗi cái, chắc chắn thành</summary>
        public bool KmCraft(double n = 1)
        {
            var why = KmCraftWhy(n); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(KinhMach.DONG_NHAN, KinhMach.CRAFT_DONG * n); C.Money -= TrangBiBo.Money(KinhMach.CRAFT_VANG * n);
            var k = Shops.MatKey(KinhMach.NGAN_NHAN, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            Log($"Ghép được {Js.Num(n)} {ItemLooks.Goods(KinhMach.NGAN_NHAN)?.Name}.", "good"); Rev++; return true;
        }

        /// <summary>Vì sao chưa tẩy được mạch mach; null là được: có Dịch Cân Đan, mạch đang có chân khí trong huyệt</summary>
        public string KmResetWhy(int mach)
        {
            if (mach < 0 || mach > 3) return "Không có mạch này.";
            if (GoodsAll(KinhMach.DICH_CAN) < 1) return $"Cần 1 {ItemLooks.Goods(KinhMach.DICH_CAN)?.Name} (Ngự Các).";
            bool any = false; foreach (var n in KinhMach.NODES) if (n.Mach == mach && KmLevel(n.Id) > 0) { any = true; break; }
            return any ? null : $"{KinhMach.MACH[mach]} chưa đả thông huyệt nào.";
        }
        /// <summary>Tẩy mạch (KMeridian::Restore): mọi huyệt của mạch về tầng 0, chân khí đã đổ vào mạch trả về Khí Hải (không bị trần), tốn 1 Dịch Cân Đan</summary>
        public bool KmReset(int mach)
        {
            var why = KmResetWhy(mach); if (why != null) { Log(why, "bad"); return false; }
            double back = KmDanTian(mach); TakeGoods(KinhMach.DICH_CAN, 1);
            foreach (var n in KinhMach.NODES) if (n.Mach == mach) C.Mats.Delete(KinhMach.NodeKey(n.Id));
            C.Mats[KinhMach.K_QI] = KmQi + back; Refresh();
            Log($"Tẩy {KinhMach.MACH[mach]}: mọi huyệt về tầng 0, trả {Js.Num(back)} chân khí về Khí Hải.", "good");
            Rev++; return true;
        }
    }
}
