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
            if (from != null) Log($"{from}: nhận {Js.Grp(add)} chân khí" + (add < n ? $" (đã đầy, mất {Js.Grp(n - add)})." : "."), "good");
            Rev++; return add;
        }

        /// <summary>Vì sao chưa dùng được món kinh mạch id ở Túi đồ (UseGoodsWhy gọi); null là được: đan dược, đã có cảnh giới, còn sức chứa</summary>
        string KmUseGoodsWhy(string id)
        {
            var nm = ItemLooks.Goods(id)?.Name;
            if (id == KinhMach.DICH_CAN) return "Dùng ở bảng Kinh mạch: bấm Tẩy mạch ở mạch muốn tẩy.";
            if (KinhMach.TuLinhKey(id) != null) return GoodsAll(id) < 1 ? $"Không có {nm} trong hành trang." : null;
            if (KinhMach.QiOf(id) <= 0) return "Mang tới Nhạc Bất Quần ở Hoa Sơn để đột phá cảnh giới, đả thông huyệt.";
            if (GoodsAll(id) < 1) return $"Không có {nm} trong hành trang.";
            if (KmRealm < 1) return "Chưa có cảnh giới Kinh mạch, gặp Nhạc Bất Quần ở Hoa Sơn để đột phá.";
            if (KmRoom <= 0) return $"Chân khí đã đầy trần {Js.Grp(KmCap)} của cảnh giới {KinhMach.REALM[KmRealm]}.";
            if (id == KinhMach.TAY_TRAN && KmQi + KmDanTian() >= KinhMach.TAY_TRAN_LIMIT) return $"{nm} chỉ dùng được khi Khí Hải cộng Đan Điền dưới {Js.Grp(KinhMach.TAY_TRAN_LIMIT)}.";
            return null;
        }
        /// <summary>Dùng một đan dược kinh mạch: trừ một viên, cộng chân khí</summary>
        bool KmUseGoods(string id)
        {
            if (KmUseGoodsWhy(id) != null) return false;
            TakeGoods(id, 1);
            // Tụ Linh Hoàn, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn: mỗi loại một quỹ phút (AddJuLingWanTime của item_julingwan.lua)
            var tk = KinhMach.TuLinhKey(id);
            if (tk != null)
            {
                C.Mats[tk] = Math.Max(0, C.Mats[tk]) + KinhMach.TU_LINH_MIN * 60;
                Log($"Dùng {ItemLooks.Goods(id)?.Name}: còn {Js.Grp(Math.Floor(Math.Max(0, C.Mats[tk]) / 60))} phút {ItemLooks.Goods(id)?.Name}, ủy thác rời mạng mỗi phút được {Js.Grp(KinhMach.TU_LINH_QI_MIN * KinhMach.TuLinhK(id))} chân khí.", "good");
                Rev++; return true;
            }
            KmGainQi(KinhMach.QiOf(id), "Dùng " + ItemLooks.Goods(id)?.Name); return true;
        }
        Rng kmDropRng;
        /// <summary>RNG riêng của món Kinh mạch rơi thêm (Tẩy Trần Đan ở rương boss Lương Sơn)</summary>
        Rng KmDropRng => kmDropRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x0b4d7c29);
        /// <summary>Rương boss Lương Sơn nhóm grp (box.lua tClause4, tClause5): gieo Tẩy Trần Đan 4%, 5%, khóa, ngoài bảng thẻ</summary>
        void KmLsRoll(int grp)
        {
            double p = KinhMach.LsTayTranP(grp); if (!(p > 0) || !(KmDropRng.Next() < p)) return;
            var k = Shops.MatKey(KinhMach.TAY_TRAN, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Log($"Rương Lương Sơn: nhận 1 {ItemLooks.Goods(KinhMach.TAY_TRAN)?.Name}.", "good"); Rev++;
        }
        /// <summary>Phút Tụ Linh còn lại, cộng cả ba quỹ Tụ Linh Hoàn, Đại Tụ Linh Hoàn, Tụ Linh Tiên Đơn</summary>
        public double KmTuLinhMin
        {
            get { if (C.Mats == null) return 0; double s = 0; foreach (var p in KinhMach.TU_LINH_POOLS) s += Math.Max(0, C.Mats[p.Key]); return s / 60; }
        }
        /// <summary>
        /// SpendOffline gọi mỗi nhịp ủy thác rời mạng có thật: trừ dt giây Tụ Linh, cộng 1 chân khí mỗi phút (gom phần lẻ, chỉ cộng số tròn).
        /// Không cấp phát
        /// </summary>
        void KmOfflineTick(double dt)
        {
            // Tiêu quỹ Tiên Đơn trước, rồi Đại, rồi Tụ Linh Hoàn; nhịp nào một quỹ hết giữa chừng thì phần còn lại lấy ở quỹ sau [Đ]
            var m = C.Mats; double left = dt, qi = 0;
            foreach (var p in KinhMach.TU_LINH_POOLS)
            {
                if (!(left > 0)) break;
                double pool = m[p.Key]; if (!(pool > 0)) continue;
                double t = Math.Min(left, pool); m[p.Key] = pool - t > 1e-6 ? pool - t : 0; left -= t; qi += t / 60 * KinhMach.TU_LINH_QI_MIN * p.K;
            }
            if (!(qi > 0)) return;
            double du = Math.Max(0, m[KinhMach.K_TU_LINH_DU]) + qi, whole = Math.Floor(du);
            m[KinhMach.K_TU_LINH_DU] = du - whole;
            if (whole > 0) KmGainQi(whole, null);
        }

        /// <summary>Câu kết quả của lần đột phá, đả thông, ghép, tẩy gần nhất (hội thoại và bảng hiện ở dòng kết quả); KmLastMiss là lần đả thông vừa hụt</summary>
        public string KmLastText { get; private set; }
        public bool KmLastMiss { get; private set; }

        /// <summary>Đủ điều kiện cấp của cảnh giới r: cấp ≥ UP_LVL, đã trùng sinh thì luôn đạt</summary>
        bool KmLvlOk(int r) => KinhMach.UP_REBIRTH[r] > 0 ? C.Rebirth >= KinhMach.UP_REBIRTH[r] && C.Lvl >= KinhMach.UP_LVL[r] : C.Rebirth >= 1 || C.Lvl >= KinhMach.UP_LVL[r];
        /// <summary>Vì sao chưa lên được cảnh giới kế tiếp; null là được: gần Nhạc Bất Quần, cảnh giới mở ở vòng này, đủ cấp, kinh nghiệm, vật phẩm</summary>
        public string KmUpWhy()
        {
            if (!Near(KinhMach.ROLE)) return "Phải đứng gần Nhạc Bất Quần ở Hoa Sơn.";
            int r = KmRealm + 1;
            if (r > KinhMach.UpMax) return r > KinhMach.REALM.Length - 1 ? "Đã ở cảnh giới cao nhất." : $"Cảnh giới {KinhMach.REALM[r]} chưa mở.";
            if (!KmLvlOk(r)) return KinhMach.UP_REBIRTH[r] > 0 ? $"Cần trùng sinh {Js.Grp(KinhMach.UP_REBIRTH[r])} lần và cấp {Js.Grp(KinhMach.UP_LVL[r])} mới lên được {KinhMach.REALM[r]}." : $"Cần cấp {Js.Grp(KinhMach.UP_LVL[r])} mới lên được {KinhMach.REALM[r]}.";
            if (r == KinhMach.REALM.Length - 1)
                foreach (var last in KinhMach.LAST) if (KmLevel(last) < KinhMach.SAINT_LAST) return $"Cần {KinhMach.Node(last).Name} đạt tầng {KinhMach.SAINT_LAST} (đủ bốn huyệt cuối mạch) mới lên được {KinhMach.REALM[r]}.";
            double xp = KinhMach.UpXp(r, C.Lvl); if (C.Xp < xp) return $"Cần {Js.Grp(xp)} kinh nghiệm (đang có {Js.Grp(C.Xp)}).";
            foreach (var (id, n) in KinhMach.UP_ITEMS[r]) if (GoodsAll(id) < n) return $"Cần {Js.Grp(n)} {ItemLooks.Goods(id)?.Name ?? id}.";
            return null;
        }
        /// <summary>
        /// Câu Nhạc Bất Quần cho lý do chưa đột phá (giao-dien/kinh-mach.md mục 1.2): thiếu cấp, thiếu trùng sinh, bốn huyệt cuối chưa đủ tầng, thiếu
        /// kinh nghiệm hay vật phẩm, đã hết bậc; lý do khác (đứng xa) thì null để giao diện in nguyên văn
        /// </summary>
        public string KmUpSay()
        {
            if (!Near(KinhMach.ROLE)) return null;
            int r = KmRealm + 1; if (r > KinhMach.REALM.Length - 1) return KinhMachTalk.SAY_TOP;
            if (r > KinhMach.UpMax) return null;
            if (KinhMach.UP_REBIRTH[r] > 0 ? C.Rebirth < KinhMach.UP_REBIRTH[r] : false) return KinhMachTalk.SAY_REBIRTH;
            if (!KmLvlOk(r)) return KinhMachTalk.SAY_LVL;
            if (r == KinhMach.REALM.Length - 1) foreach (var last in KinhMach.LAST) if (KmLevel(last) < KinhMach.SAINT_LAST) return KinhMachTalk.SAY_SAINT;
            return KmUpWhy() != null ? KinhMachTalk.SAY_GIFT : null;
        }
        /// <summary>Câu Nhạc Bất Quần khi chưa ghép được n Ngân Nhân: thiếu Đồng Nhân, thiếu vàng; lý do khác null</summary>
        public string KmCraftSay(double n = 1)
        {
            if (!Near(KinhMach.ROLE) || !(n >= 1)) return null;
            if (GoodsAll(KinhMach.DONG_NHAN) < KinhMach.CRAFT_DONG * n) return KinhMachTalk.SAY_CRAFT_DONG;
            if (C.Money < TrangBiBo.Money(KinhMach.CRAFT_VANG * n)) return KinhMachTalk.SAY_CRAFT_VANG;
            return null;
        }

        /// <summary>Lên cảnh giới kế tiếp: trừ kinh nghiệm, vật phẩm; mở trần tiềm năng và tầng huyệt mới</summary>
        public bool KmUp()
        {
            var why = KmUpWhy(); if (why != null) { Log(why, "bad"); return false; }
            int r = KmRealm + 1; C.Xp -= KinhMach.UpXp(r, C.Lvl);
            foreach (var (id, n) in KinhMach.UP_ITEMS[r]) TakeGoods(id, n);
            C.Mats[KinhMach.K_REALM] = r; Refresh(); KmLastText = string.Format(KinhMachTalk.SAY_UP, KinhMach.REALM[r]); KmLastMiss = false;
            Log($"Kinh mạch đột phá, lên cảnh giới {KinhMach.REALM[r]}: trần chân khí {Js.Grp(KinhMach.MAX_QI[r])}, trần mỗi tiềm năng {Js.Grp(KinhMach.ATTR_CAP[r])}, mở huyệt tầng {r}.", "good");
            if (KinhMach.UpNews(r)) Log(string.Format(r >= KinhMach.REALM.Length - 1 ? KinhMachTalk.NEWS_THANH : KinhMachTalk.NEWS_HOANG, C.Name), "ht");
            Rev++; return true;
        }

        /// <summary>
        /// Vì sao chưa đả thông được tầng kế tiếp của huyệt id; null là được (KMeridian::CanNodeLevelUp): chưa tới tầng tối đa; có một huyệt nối vào
        /// đạt tầng đó (huyệt gốc thì huyệt cuối của mạch đạt tầng trước); cảnh giới ≥ tầng; ba huyệt tương xung; đủ chân khí trong Khí Hải và
        /// Đan Điền cộng chân khí cần không vượt trần. Bách Li tầng 1 của server còn đòi Lăng Ba Vi Bộ cấp 8, game chưa có chiêu này nên bỏ [Đ]
        /// </summary>
        public string KmNodeWhy(int id) => KmWhyText(KmNodeWhyOf(id));

        /// <summary>
        /// Loại lý do chưa đả thông (KmNodeWhyOf): bảng Kinh mạch cần tên huyệt bấm được (Nodes) và số (N, Item) để tô đỏ ô thiếu; KmNodeWhy dựng câu
        /// từ đây (giao-dien/kinh-mach.md mục 2.5) nên luật chỉ ở một chỗ
        /// </summary>
        public enum KmWhyKind { None, NoNode, NoRealm, Full, Realm, Root, Pre, Clash, Qi, DanTian, Mat }
        public sealed class KmWhy { public KmWhyKind Kind; public int Node, Level; public int[] Nodes; public double N; public string Item; }
        public KmWhy KmNodeWhyOf(int id)
        {
            var n = KinhMach.Node(id); var w = new KmWhy { Node = id };
            if (n == null) { w.Kind = KmWhyKind.NoNode; return w; }
            if (KmRealm < 1) { w.Kind = KmWhyKind.NoRealm; return w; }
            int l = KmLevel(id) + 1; w.Level = l;
            if (l > KinhMach.MAX_LEVEL) { w.Kind = KmWhyKind.Full; return w; }
            if (KmRealm < l) { w.Kind = KmWhyKind.Realm; return w; }
            if (KinhMach.IsRoot(id))
            {
                int last = KinhMach.LAST[n.Mach]; if (l > 1 && KmLevel(last) < l - 1) { w.Kind = KmWhyKind.Root; w.Nodes = new[] { last }; return w; }
            }
            else
            {
                bool pre = false; foreach (var p in n.Pre) if (KmLevel(p) >= l) { pre = true; break; }
                if (!pre) { w.Kind = KmWhyKind.Pre; w.Nodes = n.Pre; return w; }
            }
            if (Array.IndexOf(KinhMach.CLASH, id) >= 0)
                foreach (var o in KinhMach.CLASH) if (o != id && KmLevel(o) > 0) { w.Kind = KmWhyKind.Clash; w.Nodes = new[] { o }; return w; }
            double q = n.Qi[l - 1];
            if (KmQi < q) { w.Kind = KmWhyKind.Qi; w.N = q - KmQi; return w; }
            if (KmDanTian() + q > KmCap) { w.Kind = KmWhyKind.DanTian; w.N = KmCap; return w; }
            var (mid, mn) = KinhMach.MAT[l]; if (mid != null && GoodsAll(mid) < mn) { w.Kind = KmWhyKind.Mat; w.N = mn - GoodsAll(mid); w.Item = mid; return w; }
            w.Kind = KmWhyKind.None; return w;
        }
        /// <summary>Câu lý do của w (null khi đả thông được)</summary>
        public string KmWhyText(KmWhy w)
        {
            string N(int id) => KinhMach.Node(id)?.Name;
            switch (w.Kind)
            {
                case KmWhyKind.None: return null;
                case KmWhyKind.NoNode: return "Không có huyệt này.";
                case KmWhyKind.NoRealm: return KinhMachTalk.WHY_NONE;
                case KmWhyKind.Full: return KinhMachTalk.NODE_FULL;
                case KmWhyKind.Realm: return string.Format(KinhMachTalk.WHY_REALM, KinhMach.REALM[w.Level], w.Level);
                case KmWhyKind.Root: return string.Format(KinhMachTalk.WHY_ROOT, w.Level - 1, N(w.Nodes[0]));
                case KmWhyKind.Pre:
                    if (w.Nodes.Length == 1) return string.Format(KinhMachTalk.WHY_PRE, w.Level, N(w.Nodes[0]));
                    var names = new List<string>(); foreach (var p in w.Nodes) names.Add(N(p));
                    return string.Format(KinhMachTalk.WHY_PRE_MANY, w.Level, string.Join(KinhMachTalk.OR, names));
                case KmWhyKind.Clash: return string.Format(KinhMachTalk.WHY_CLASH, N(w.Node), N(w.Nodes[0]));
                case KmWhyKind.Qi: return string.Format(KinhMachTalk.WHY_QI, Js.Num(w.N));
                case KmWhyKind.DanTian: return string.Format(KinhMachTalk.WHY_FULL, Js.Num(w.N), KinhMach.REALM[KmRealm]);
                case KmWhyKind.Mat: return string.Format(KinhMachTalk.WHY_MAT, Js.Num(w.N), ItemLooks.Goods(w.Item)?.Name ?? w.Item);
            }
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
                KmLastText = mid != null ? string.Format(KinhMachTalk.NODE_MISS, Js.Num(q), Js.Num(mn), ItemLooks.Goods(mid)?.Name) : string.Format(KinhMachTalk.NODE_MISS_QI, Js.Num(q));
                KmLastMiss = true; Log(KmLastText, "bad");
                Rev++; return false;
            }
            C.Mats[KinhMach.NodeKey(id)] = l; Refresh();
            KmLastText = string.Format(KinhMachTalk.NODE_OK, n.Name, l); KmLastMiss = false; Log(KmLastText, "good");
            Rev++; return true;
        }
        /// <summary>Tỉ lệ thành công (phần trăm) của lần đả thông tầng kế tiếp của huyệt id</summary>
        public double KmNodeRate(int id) { int l = KmLevel(id) + 1; return l > KinhMach.MAX_LEVEL ? 0 : KinhMach.RATE[l] / 100; }

        /// <summary>Vì sao chưa ghép được n Ngân Nhân; null là được: gần Nhạc Bất Quần, đủ Đồng Nhân và vàng</summary>
        public string KmCraftWhy(double n = 1)
        {
            if (!Near(KinhMach.ROLE)) return "Phải đứng gần Nhạc Bất Quần ở Hoa Sơn.";
            if (!(n >= 1)) return "Số lượng không hợp lệ.";
            if (GoodsAll(KinhMach.DONG_NHAN) < KinhMach.CRAFT_DONG * n) return $"Cần {Js.Grp(KinhMach.CRAFT_DONG * n)} {ItemLooks.Goods(KinhMach.DONG_NHAN)?.Name}.";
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
            Log($"Ghép được {Js.Grp(n)} {ItemLooks.Goods(KinhMach.NGAN_NHAN)?.Name}.", "good"); KmLastText = KinhMachTalk.SAY_CRAFT; KmLastMiss = false; Rev++; return true;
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
            KmLastText = string.Format(KinhMachTalk.RESET_OK, Js.Num(back)); KmLastMiss = false; Log(KmLastText, "good");
            Rev++; return true;
        }
    }
}
