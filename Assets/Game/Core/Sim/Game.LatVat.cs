// Lặt vặt nhóm B (Data/LatVat.cs; docs/thiet-ke/mon-pho-ban.md mục 2): thuốc tăng tiềm năng có hạn (Ngũ Hoa, Thất Hoa Tụ Nguyên Tán, nhóm 196),
// ba bánh ít, ba món ăn cấp 6 (docs/thiet-ke/mon-chua-co.md lô 4), Quân Công Chương chọn trước ở NPC báo danh rồi hết trận tự trừ, đổi Vinh Dự từ hành trang, nâng thú cưỡi bằng Mảnh Thú Cưỡi.
// Hiệu lực tạm thời lưu giờ hết ở c.Mats theo c.Clock (giữ qua đổi map, nạp lại); Chars.CalcStats cộng chỉ số, HUD đọc Buff chỉ để xem dựng
// lại từ c.Mats mỗi nhịp. Auto không tự dùng các món này.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Mốc c.Clock hết hồi dùng Ngũ Hoa, Thất Hoa (36 khung của usable.txt); không lưu</summary>
        double lvTntCd;

        /* ---------- Dùng món ---------- */

        /// <summary>Vì sao chưa dùng được món id của nhóm này; null là dùng được (UseGoodsWhy gọi sau khi đã có món trong hành trang)</summary>
        string LvWhy(string id)
        {
            var c = C;
            if (id == LatVat.QC_VD) return "Chọn ở NPC báo danh chiến trường trước khi vào trận; hết trận tự trừ một cái.";
            if (id == LatVat.PHU) return "Kênh Thế giới của khung chat hiện không tốn Thiên Lý Truyền Âm Phù Chỉ.";
            // Linh Thạch Nguyên Thạch: cộng 1 lượt Linh thạch (Khảm) đúng cấp vào Tụ Linh Đỉnh (source_store.lua, Game.BatQuai.cs)
            if (LatVat.NtLv(id) > 0) return BqSourceWhy(id);
            if (!LatVat.Usable(id)) return ItemLooks.Goods(id)?.Name + " chưa có công dụng, sẽ mở ở bản sau.";
            if (Dead) return "Đang trọng thương.";
            if (Testing != null) return "Đang thử võ công.";
            if (LatVat.TntOf(id) >= 0) return c.Clock < lvTntCd ? "Vừa dùng thuốc, chờ một chút rồi dùng tiếp." : null;
            if ((id == LatVat.BANH_GA || id == LatVat.BANH_BB) && InArena) return LatVat.ARENA_SAY;
            if (id == LatVat.BANH_NGAI) return NgaiToday() >= LatVat.NGAI_DAY ? $"Bánh ít Ngãi hương mỗi ngày chỉ được ăn {Js.Grp(LatVat.NGAI_DAY)} cái!" : null;
            if (LatVat.QcOf(id) >= 1) return VinhDuWhy();
            if (id == LatVat.MANH_NGUA) return MountUpgradeWhy(c.Mount);
            return null;
        }
        /// <summary>Số Bánh ít Ngãi hương đã ăn hôm nay (Economy.DayOf theo c.Epoch)</summary>
        public double NgaiToday() => C.Mats[LatVat.K_NGAI_DAY] == Economy.DayOf(C.Epoch) ? Math.Max(0, C.Mats[LatVat.K_NGAI_N]) : 0;

        /// <summary>Dùng một món của nhóm này: tự trừ món (viên khóa trước), trả false khi chưa dùng được (lý do ở UseGoodsWhy)</summary>
        bool LvUse(string id)
        {
            if (UseGoodsWhy(id) != null) return false;
            if (LatVat.NtLv(id) > 0) return BqUseSource(id);
            var c = C; int t = LatVat.TntOf(id);
            if (t >= 0)
            {
                // Nhóm 196: món mới thay món đang có, tính lại 600 giây
                int old = (int)c.Mats[LatVat.K_TNT]; bool had = old >= 1 && c.Mats[LatVat.K_TNT_END] > c.Clock;
                TakeGoods(id, 1); c.Mats[LatVat.K_TNT] = t + 1; c.Mats[LatVat.K_TNT_END] = c.Clock + LatVat.TNT_DUR; lvTntCd = c.Clock + LatVat.TNT_CD;
                LvBuffSync(true); Refresh();
                Log($"Dùng {ItemLooks.Goods(id).Name}: {LvPotText(t)} +{Js.Grp(LatVat.TNT_V)} trong {Js.Grp(LatVat.TNT_DUR / 60)} phút"
                    + (had && old != t + 1 ? $", thay {ItemLooks.Goods(LatVat.TNT[old - 1]).Name}." : "."), "good");
                Rev++; return true;
            }
            if (id == LatVat.BANH_BB || id == LatVat.BANH_GA)
            {
                bool bb = id == LatVat.BANH_BB; TakeGoods(id, 1);
                c.Mats[bb ? LatVat.K_BB_END : LatVat.K_GA_END] = c.Clock + (bb ? LatVat.BB_DUR : LatVat.GA_DUR);
                LvBuffSync(true); Refresh();
                Log(bb ? $"Dùng Bánh ít Bát Bảo: cả năm tiềm năng +{Js.Grp(LatVat.BB_V)} trong {Js.Grp(LatVat.BB_DUR / 60)} phút."
                       : $"Dùng Bánh ít chân gà: sinh lực tối đa +{Js.Grp(LatVat.GA_P * 100)}% trong {Js.Grp(LatVat.GA_DUR / 60)} phút.", "good");
                Rev++; return true;
            }
            int fo = LatVat.FoodOf(id);
            if (fo >= 0)
            {
                // Món ăn cấp 6: mỗi món một mã dược hiệu, ăn lại món đang có thì tính lại 300 giây
                TakeGoods(id, 1); c.Mats[LatVat.K_FOOD_END[fo]] = c.Clock + LatVat.FOOD_DUR;
                LvBuffSync(true); Refresh();
                Log($"Dùng {ItemLooks.Goods(id).Name}: " + (fo == 0 ? "sức mạnh +90, mỗi 10 giây hồi 600 sinh lực" : fo == 1 ? "nội công +90, mỗi 10 giây hồi 6 nội lực" : "gân cốt +80, sinh lực tối đa +1.000")
                    + $" trong {Js.Grp(LatVat.FOOD_DUR / 60)} phút.", "good");
                Rev++; return true;
            }
            if (id == LatVat.BANH_NGAI)
            {
                double day = Economy.DayOf(c.Epoch), n = NgaiToday() + 1; TakeGoods(id, 1);
                c.Mats[LatVat.K_NGAI_DAY] = day; c.Mats[LatVat.K_NGAI_N] = n;
                double xp = WorldBoss.Xp(LatVat.NgaiJx2(c.Lvl), c.Lvl, c.Rebirth); GainXp(xp);
                Log($"Chúc mừng bạn nhận được {Js.Grp(xp)} điểm kinh nghiệm! Hôm nay đã dùng {Js.Grp(n)}/{Js.Grp(LatVat.NGAI_DAY)} Bánh ít Ngãi hương.", "good");
                Rev++; return true;
            }
            if (LatVat.QcOf(id) >= 1) return VinhDuExchange();
            if (id == LatVat.MANH_NGUA) return MountUpgrade(c.Mount);
            return false;
        }
        static string LvPotText(int t)
        {
            var ps = LatVat.TNT_POT[t]; string s = "";
            for (int i = 0; i < ps.Length; i++) s += (i > 0 ? ", " : "") + Attrs.ATTRS[LatVat.POT[ps[i]]].Name;
            return s;
        }

        /* ---------- Hiệu lực có hạn: hết giờ, trạng thái hiển thị ---------- */

        /// <summary>
        /// Mỗi nhịp (Game.Tick): hết giờ thì xóa khóa c.Mats và tính lại chỉ số; còn giờ thì giữ Buff chỉ để xem trên người chơi (HUD), T là giây
        /// còn lại. Buff bị xóa (chết, đổi map của bản cũ, nạp lại) thì dựng lại ở nhịp sau. Không có hiệu lực nào thì chỉ đọc ba khóa
        /// </summary>
        void LvTick()
        {
            var m = C.Mats; if (m == null) return;
            if (m[LatVat.K_TNT_END] > 0 || m[LatVat.K_BB_END] > 0 || m[LatVat.K_GA_END] > 0 || m[LatVat.K_FOOD_END[0]] > 0 || m[LatVat.K_FOOD_END[1]] > 0 || m[LatVat.K_FOOD_END[2]] > 0) LvBuffSync(false);
        }
        void LvBuffSync(bool force)
        {
            var c = C; var m = c.Mats; bool ended = false;
            int t = (int)m[LatVat.K_TNT];
            ended |= LvOne(t >= 1 && t <= LatVat.TNT.Length ? LatVat.TNT[t - 1] : null, LatVat.K_TNT_END, LatVat.TNT_DUR, LatVat.TNT, force);
            ended |= LvOne(LatVat.BANH_BB, LatVat.K_BB_END, LatVat.BB_DUR, null, force);
            ended |= LvOne(LatVat.BANH_GA, LatVat.K_GA_END, LatVat.GA_DUR, null, force);
            for (int i = 0; i < LatVat.FOOD.Length; i++) ended |= LvOne(LatVat.FOOD[i], LatVat.K_FOOD_END[i], LatVat.FOOD_DUR, null, force);
            if (ended) { if (m[LatVat.K_TNT_END] <= 0) m[LatVat.K_TNT] = 0; Refresh(); Rev++; }
        }
        /// <summary>Một nhóm hiệu lực: id món đang có (null là không), khóa giờ hết; group: các món cùng nhóm (bỏ Buff của món khác trong nhóm). Trả true khi vừa hết giờ</summary>
        bool LvOne(string id, string endKey, double dur, string[] group, bool force)
        {
            var c = C; double end = c.Mats[endKey]; var bs = Player.Buffs;
            if (end <= 0 && !force) return false;
            if (id == null || end <= c.Clock)
            {
                if (end > 0) c.Mats[endKey] = 0;
                for (int i = bs.Count - 1; i >= 0; i--) if (LvBuffOf(bs[i].Id, id, group)) bs.RemoveAt(i);
                return end > 0;
            }
            string bid = LatVat.BUFF_PREFIX + id; Buff b = null;
            for (int i = bs.Count - 1; i >= 0; i--)
            {
                if (bs[i].Id == bid) b = bs[i];
                else if (group != null && LvBuffOf(bs[i].Id, null, group)) bs.RemoveAt(i);
            }
            if (b == null) { b = new Buff { Id = bid, Name = ItemLooks.Goods(id)?.Name ?? id, Dur = dur, Good = true, Color = "#e6c46e" }; bs.Add(b); Rev++; }
            b.T = end - c.Clock;
            return false;
        }
        /// <summary>Buff bid là trạng thái hiển thị của món id, hay của một món trong group</summary>
        static bool LvBuffOf(string bid, string id, string[] group)
        {
            if (bid == null || !bid.StartsWith(LatVat.BUFF_PREFIX, StringComparison.Ordinal)) return false;
            string g = bid.Substring(LatVat.BUFF_PREFIX.Length);
            return g == id || (group != null && Array.IndexOf(group, g) >= 0);
        }

        /* ---------- Quân Công Chương (newbattles/sign_up_npc.lua, ksg_system_listener.lua) ---------- */

        /// <summary>Loại Quân Công đã chọn trước ở NPC báo danh (0 không dùng, 1..4)</summary>
        public int QcPick => (int)Math.Max(0, Math.Min(4, C.Mats[LatVat.K_QC_PICK]));
        /// <summary>Vì sao chưa chọn được loại type; null là được (không dùng thì luôn được)</summary>
        public string QcPickWhy(int type)
        {
            if (type < 0 || type > 4) return "Không có loại Quân Công này.";
            if (type == 0) return null;
            var id = LatVat.QC[type]; return GoodsAll(id) < 1 ? $"Ngươi không mang theo {ItemLooks.Goods(id).Name} thì phải!" : null;
        }
        /// <summary>Chọn loại Quân Công dùng khi nhận thưởng trận tới (giữ cho các trận sau tới khi hết món)</summary>
        public bool QcChoose(int type)
        {
            var why = QcPickWhy(type); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[LatVat.K_QC_PICK] = type;
            Log(type == 0 ? "Nhận thưởng chiến trường không dùng Quân Công Chương." : $"Hết trận sẽ dùng 1 {ItemLooks.Goods(LatVat.QC[type]).Name} khi nhận thưởng.", "info");
            Rev++; return true;
        }
        /// <summary>Hết trận (EndBattle): trừ một Quân Công đã chọn, viên khóa trước; hết món thì về không dùng và nhật ký báo. Trả loại thật đã dùng</summary>
        int QcSpend()
        {
            int t = QcPick; if (t == 0) return 0;
            var id = LatVat.QC[t]; var nm = ItemLooks.Goods(id).Name;
            if (GoodsAll(id) < 1) { C.Mats[LatVat.K_QC_PICK] = 0; Log($"Không còn {nm}, thưởng trận này không nhân.", "bad"); return 0; }
            TakeGoods(id, 1);
            if (GoodsAll(id) < 1) { C.Mats[LatVat.K_QC_PICK] = 0; Log($"Đã dùng {nm} cuối cùng; trận sau nhận thưởng không dùng Quân Công Chương.", "info"); }
            return t;
        }

        /// <summary>Vì sao chưa đổi Vinh Dự được (item_jungongzhang_exchg_imp.lua): mỗi loại Chương, Đại, Huy Hoàng một cái và 100 vàng</summary>
        public string VinhDuWhy()
        {
            for (int k = 1; k <= 3; k++) if (GoodsAll(LatVat.QC[k]) < 1) return $"{ItemLooks.Goods(LatVat.QC[k]).Name}x1 không đủ, không thể đổi!";
            return C.Money < TrangBiBo.Money(LatVat.VD_VANG) ? $"Không có {Js.Grp(LatVat.VD_VANG)} vàng, không thể đổi!" : null;
        }
        /// <summary>Đổi 1 Quân Công Chương, 1 Đại, 1 Huy Hoàng (viên khóa trước) và 100 vàng lấy 1 Quân Công Chương Vinh Dự không khóa như AddItem của server</summary>
        public bool VinhDuExchange()
        {
            var why = VinhDuWhy(); if (why != null) { Log(why, "bad"); return false; }
            for (int k = 1; k <= 3; k++) TakeGoods(LatVat.QC[k], 1);
            C.Money -= TrangBiBo.Money(LatVat.VD_VANG);
            var key = Shops.MatKey(LatVat.QC_VD, false); C.Mats[key] = Math.Max(0, C.Mats[key]) + 1;
            Log($"Đổi Quân Công Chương, Quân Công Đại, Quân Công Huy Hoàng và {Js.Grp(LatVat.VD_VANG)} vàng lấy 1 Quân Công Chương Vinh Dự.", "good");
            Rev++; return true;
        }

        /* ---------- Mảnh Thú Cưỡi: nâng ngựa 120% lên bản Đẹp 140% (collect/horse_upgrade.txt) ---------- */

        /// <summary>
        /// Vì sao chưa nâng được con id (con ở ô thú cưỡi, "ngựa đang dùng" của lời dẫn): đã có, có cặp trong Mounts.UPGRADE, vĩnh viễn, chưa có bản
        /// Đẹp, đủ Mounts.UPGRADE_COST mảnh; null là được
        /// </summary>
        public string MountUpgradeWhy(string id)
        {
            var d = Mounts.Get(id); if (d == null || !HasMount(id)) return "Chưa có thú cưỡi ở ô thú cưỡi.";
            var to = Mounts.Get(Mounts.UPGRADE[id]); if (to == null) return $"{d.Name} không nâng được bằng Mảnh Thú Cưỡi.";
            if (MountExpire(id) != null) return "Chỉ nâng được thú cưỡi vĩnh viễn.";
            if (HasMount(to.Id)) return $"Đã có {to.Name}.";
            if (Testing != null) return "Đang thử võ công.";
            double have = GoodsAll(LatVat.MANH_NGUA);
            return have < Mounts.UPGRADE_COST ? $"Cần {Js.Grp(Mounts.UPGRADE_COST)} Mảnh Thú Cưỡi (có {Js.Grp(have)})." : null;
        }
        /// <summary>Nâng con id lên bản Đẹp: trừ mảnh (viên khóa trước), đổi id trong danh sách và ô thú cưỡi, chuyển độ bền, dòng thêm sang con mới</summary>
        public bool MountUpgrade(string id)
        {
            var why = MountUpgradeWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var d = Mounts.Get(id); var to = Mounts.Get(Mounts.UPGRADE[id]);
            TakeGoods(LatVat.MANH_NGUA, Mounts.UPGRADE_COST);
            var l = MountList; l[l.IndexOf(id)] = to.Id;
            if (C.MountInfo?[id] is MountTag tag) { C.MountInfo.Delete(id); C.MountInfo[to.Id] = tag; }
            if (C.Mount == id) C.Mount = to.Id;
            Refresh();
            Log($"Dùng {Js.Grp(Mounts.UPGRADE_COST)} Mảnh Thú Cưỡi nâng {d.Name} thành {to.Name}: tốc chạy {Js.Grp(Math.Round(Mounts.SpeedOf(d) * 100))}% lên {Js.Grp(Math.Round(Mounts.SpeedOf(to) * 100))}%.", "good");
            Rev++; return true;
        }
    }
}
