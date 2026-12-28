// Ngôi Sao May Mắn, Nữ Oa Bảo Hạp, Võ Lâm Bảo Hạp (Data/NgoiSao.cs, docs/thiet-ke/ngoi-sao-bao-hap.md). Sao dùng ở bảy đại thành, chạy bộ đếm 60 giây
// theo đồng hồ game (NsTick, mỗi 15 giây một lần kinh nghiệm), rời thành thì tắt. Nữ Oa dùng ngay. Võ Lâm Bảo Hạp nhận khi online (BhOnline, Runtime
// gọi qua AddOnline), ở lệnh truy nã lớn đầu tiên trong ngày (BhBounty) và khi dùng bánh Sự kiện tháng thứ Năm tới Chủ nhật (BhFirework); đổi ở Lễ
// quan Tuyền Châu lấy chìa khóa hay Quân Công, mở chìa ra kinh nghiệm, quân công theo trần tuần. Mọi số ở c.Mats; không gieo ngẫu nhiên.
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Câu kết quả của lần dùng, đổi, mở gần nhất (hội thoại Lễ quan, Túi đồ hiện ở dòng báo)</summary>
        public string NsLastText { get; private set; }

        double NsMat(string k) { var m = C.Mats; if (m == null) return 0; double v = m[k]; return v > 0 ? v : 0; }
        double NsDay => Economy.DayOf(C.Epoch);
        /// <summary>Đang đứng ở một trong bảy đại thành</summary>
        public bool NsCityOk => Map?.Def != null && NgoiSao.IsCity(Map.Def.Id);
        /// <summary>Kỹ năng cấp 55 của lưu phái đủ cấp 7 (gf_Check55MaxSkill, cùng bảng BossSuMon.SKILL55)</summary>
        public bool NsSkill55 => BossSuMon.SKILL55.TryGetValue(BossSuMon.Route(C.Branch), out var sk) && C.Skills[sk] >= BossSuMon.SKILL55_LV;
        /// <summary>Kinh nghiệm JX2 quy về game như các hoạt động JX2 khác (WorldBoss.Xp: cùng phần trăm một cấp, mốc cấp 90) [Đ]</summary>
        public double NsXp(double jx2) => WorldBoss.Xp(jx2, C.Lvl, C.Rebirth);

        /* =================== Ngôi Sao May Mắn =================== */

        /// <summary>Số sao đã dùng hôm nay (ngày GMT+7 theo đồng hồ nhân vật)</summary>
        public double NsSaoToday() => C.Mats != null && C.Mats[NgoiSao.K_SAO_DAY] == NsDay ? NsMat(NgoiSao.K_SAO_N) : 0;
        /// <summary>Đang có một sao chạy bộ đếm</summary>
        public bool NsSaoRunning => NsMat(NgoiSao.K_SAO_RUN) >= 1;
        /// <summary>Giây còn lại của sao đang chạy (0 khi không có)</summary>
        public double NsSaoLeft => NsSaoRunning ? Math.Max(0, NgoiSao.SAO_TICK * NgoiSao.SAO_TICKS - NsMat(NgoiSao.K_SAO_T)) : 0;
        /// <summary>Kinh nghiệm game một lần (15 giây) của sao thứ i trong ngày (1..16) ở cấp hiện tại</summary>
        public double NsSaoTickXp(double i) => NsXp(NgoiSao.SAO_XP[(int)((Math.Max(1, i) - 1) % NgoiSao.SAO_XP.Length)]);

        /// <summary>Vì sao chưa dùng được Ngôi Sao May Mắn; null là được (OnUse của item_luckystar.lua)</summary>
        public string NsSaoWhy()
        {
            var c = C;
            if (Testing != null) return "Đang thử võ công.";
            if (Dead) return "Đang trọng thương.";
            if (GoodsAll(NgoiSao.SAO) < 1) return "Không có Ngôi Sao May Mắn trong hành trang.";
            if (c.Lvl < NgoiSao.SAO_LVL && c.Rebirth < 1) return $"Nhân vật phải có đẳng cấp {Js.Grp(NgoiSao.SAO_LVL)} trở lên mới có thể sử dụng Ngôi Sao May Mắn.";
            if (!NsCityOk) return "Ngôi Sao May Mắn chỉ có thể sử dụng ở 7 đại thành thị!";
            if (NsSaoToday() >= NgoiSao.SAO_MAX) return $"Mỗi ngày chỉ có thể sử dụng {Js.Grp(NgoiSao.SAO_MAX)} Ngôi Sao May Mắn.";
            if (NsSaoRunning) return "Bạn đang sử dụng 1 Ngôi Sao May Mắn khác rồi!";
            return null;
        }

        /// <summary>
        /// Dùng một Ngôi Sao May Mắn: trừ một sao, tăng số đã dùng hôm nay, bật bộ đếm 60 giây, nhận 20 chân khí, 50 công trạng; sao thứ 16 nhận
        /// thêm quà mốc; mốc 16, 32 của ksg_system nhận Túi Quà Võ Lâm và Hộp Quà Sự Kiện. Kinh nghiệm tới dần ở NsTick
        /// </summary>
        public bool NsSaoUse()
        {
            var why = NsSaoWhy(); if (why != null) { Log(why, "bad"); return false; }
            var c = C; var m = c.Mats;
            TakeGoods(NgoiSao.SAO, 1);
            double n = NsSaoToday() + 1; m[NgoiSao.K_SAO_DAY] = NsDay; m[NgoiSao.K_SAO_N] = n;
            m[NgoiSao.K_SAO_RUN] = 1; m[NgoiSao.K_SAO_T] = 0; m[NgoiSao.K_SAO_K] = 0; m[NgoiSao.K_SAO_XP] = 0;
            string got = "";
            double qi = KmGainQi(NgoiSao.SAO_QI, null); if (qi > 0) got += $", {Js.Grp(qi)} chân khí";
            if (!string.IsNullOrEmpty(c.Side)) { GainMerit(NgoiSao.SAO_MERIT); got += $", {Js.Grp(NgoiSao.SAO_MERIT)} công trạng"; }
            NsLastText = $"Dùng Ngôi Sao May Mắn thứ {Js.Grp(n)}/{Js.Grp(NgoiSao.SAO_MAX)} hôm nay{got}. Đứng trong thành {Js.Grp(NgoiSao.SAO_TICK * NgoiSao.SAO_TICKS)} giây, cứ {Js.Grp(NgoiSao.SAO_TICK)} giây nhận {Js.Grp(NsSaoTickXp(n))} kinh nghiệm.";
            Log(NsLastText, "good");
            if (n == NgoiSao.SAO_MAX)
            {
                double money = TrangBiBo.Money(NgoiSao.SAO16_VANG); c.Money += money;
                m[Economy.OFFLINE_S] = Math.Max(0, m[Economy.OFFLINE_S]) + NgoiSao.SAO16_BACH_CAU_MIN * 60;
                m[KinhMach.K_TU_LINH_S] = Math.Max(0, m[KinhMach.K_TU_LINH_S]) + NgoiSao.SAO16_TU_LINH_MIN * 60;
                m[UyThac.K_TT[0]] = Math.Max(0, m[UyThac.K_TT[0]]) + NgoiSao.SAO16_TAM_THANH_MIN * 60;
                m[UyThac.K_LT[0]] = Math.Max(0, m[UyThac.K_LT[0]]) + NgoiSao.SAO16_LUC_THAN_MIN * 60;
                Log($"Dùng đủ {Js.Grp(NgoiSao.SAO_MAX)} Ngôi Sao May Mắn: nhận {Economy.Money(money)}, {Js.Grp(NgoiSao.SAO16_BACH_CAU_MIN)} phút ủy thác Bạch Câu Hoàn, {Js.Grp(NgoiSao.SAO16_TU_LINH_MIN)} phút Tụ Linh, "
                    + $"{Js.Grp(NgoiSao.SAO16_TAM_THANH_MIN)} phút Tam Thanh Hoàn, {Js.Grp(NgoiSao.SAO16_LUC_THAN_MIN)} phút Lục Thần Hoàn.", "good");
            }
            foreach (var mk in NgoiSao.SAO_MARKS)
                if (n == mk) { TqGive(NgoiSao.MARK_TQ, $"Dùng {Js.Grp(mk)} Ngôi Sao May Mắn"); SktGive(NgoiSao.MARK_SKT, $"Dùng {Js.Grp(mk)} Ngôi Sao May Mắn"); }
            Rev++; return true;
        }

        /// <summary>
        /// Game.Tick gọi mỗi nhịp: sao đang chạy cộng dt giây; đủ 15, 30, 45, 60 giây thì nhận kinh nghiệm của sao thứ n trong ngày (OnTimer của
        /// time_trigger.lua); rời bảy đại thành thì tắt bộ đếm, mất các lần còn lại như server
        /// </summary>
        void NsTick(double dt)
        {
            var m = C.Mats; if (m == null || !(m[NgoiSao.K_SAO_RUN] >= 1)) return;
            if (!NsCityOk || Testing != null)
            {
                double k0 = NsMat(NgoiSao.K_SAO_K);
                NsSaoEnd($"Rời thành, Ngôi Sao May Mắn tắt sau {Js.Grp(k0)}/{Js.Grp(NgoiSao.SAO_TICKS)} lần", "info"); return;
            }
            double t = NsMat(NgoiSao.K_SAO_T) + dt, k = NsMat(NgoiSao.K_SAO_K); m[NgoiSao.K_SAO_T] = t;
            double n = Math.Max(1, NsMat(NgoiSao.K_SAO_N));
            while (k < NgoiSao.SAO_TICKS && t >= NgoiSao.SAO_TICK * (k + 1))
            {
                double xp = NsSaoTickXp(n); k++; m[NgoiSao.K_SAO_K] = k;
                if (xp > 0) { GainXp(xp); m[NgoiSao.K_SAO_XP] = NsMat(NgoiSao.K_SAO_XP) + xp; }
            }
            if (k >= NgoiSao.SAO_TICKS) NsSaoEnd("Ngôi Sao May Mắn đã cháy hết", "good");
        }
        /// <summary>Tắt bộ đếm của sao, ghi một dòng tổng kinh nghiệm đã nhận</summary>
        void NsSaoEnd(string head, string tone)
        {
            var m = C.Mats; double xp = NsMat(NgoiSao.K_SAO_XP);
            m.Delete(NgoiSao.K_SAO_RUN); m.Delete(NgoiSao.K_SAO_T); m.Delete(NgoiSao.K_SAO_K); m.Delete(NgoiSao.K_SAO_XP);
            Log(head + (xp > 0 ? $": nhận tổng {Js.Grp(xp)} kinh nghiệm." : "."), tone);
            Rev++;
        }

        /* =================== Nữ Oa Bảo Hạp =================== */

        /// <summary>Số Nữ Oa Bảo Hạp đã dùng hôm nay</summary>
        public double NsNuOaToday() => C.Mats != null && C.Mats[NgoiSao.K_NO_DAY] == NsDay ? NsMat(NgoiSao.K_NO_N) : 0;
        /// <summary>Vì sao chưa dùng được Nữ Oa Bảo Hạp; null là được (OnUse của item_nvwabaohe.lua)</summary>
        public string NsNuOaWhy()
        {
            var c = C;
            if (Testing != null) return "Đang thử võ công.";
            if (GoodsAll(NgoiSao.NU_OA) < 1) return "Không có Nữ Oa Bảo Hạp trong hành trang.";
            if (c.Lvl < NgoiSao.NU_OA_LVL && c.Rebirth < 1) return $"Đẳng cấp {Js.Grp(NgoiSao.NU_OA_LVL)} trở lên mới sử dụng được vật phẩm này.";
            if (string.IsNullOrEmpty(c.Sect) || c.Sect == "tanthu") return "Gia nhập môn phái mới sử dụng được vật phẩm này.";
            if (NsNuOaToday() >= NgoiSao.NU_OA_MAX) return "Bạn đã sử dụng tối đa số Nữ Oa Bảo Hạp trong ngày, không thể sử dụng thêm!";
            return null;
        }
        /// <summary>
        /// Dùng tối đa max Nữ Oa Bảo Hạp: mỗi hộp 1 triệu kinh nghiệm JX2 quy đổi, 2 chân khí, 2 công trạng (server cộng cả khi chưa vào phe); hộp thứ
        /// 100 nhận quà mốc; mốc 100, 200 của ksg_system nhận Túi Quà Võ Lâm và Hộp Quà Sự Kiện. Ghi một dòng gộp. Trả số hộp đã dùng
        /// </summary>
        public double NsNuOaUse(double max = 1)
        {
            var w0 = NsNuOaWhy(); if (w0 != null || !(max >= 1)) { if (w0 != null) Log(w0, "bad"); return 0; }
            var c = C; var m = c.Mats; double used = 0, xp = 0, qi = 0, merit = 0;
            while (used < max && NsNuOaWhy() == null)
            {
                TakeGoods(NgoiSao.NU_OA, 1); used++;
                double n = NsNuOaToday() + 1; m[NgoiSao.K_NO_DAY] = NsDay; m[NgoiSao.K_NO_N] = n;
                double x = NsXp(NgoiSao.NU_OA_XP); if (x > 0) { GainXp(x); xp += x; }
                qi += KmGainQi(NgoiSao.NU_OA_QI, null);
                GainMerit(NgoiSao.NU_OA_MERIT); merit += NgoiSao.NU_OA_MERIT;
                if (n == NgoiSao.NU_OA_MAX)
                {
                    var parts = new System.Collections.Generic.List<string>();
                    foreach (var (id, k) in NgoiSao.NU_OA_100) { var key = Shops.MatKey(id, false); m[key] = Math.Max(0, m[key]) + k; parts.Add($"{Js.Grp(k)} {ItemLooks.Goods(id)?.Name ?? id}"); }
                    double money = TrangBiBo.Money(NgoiSao.NU_OA_100_VANG); c.Money += money; parts.Add(Economy.Money(money));
                    Log($"Dùng đủ {Js.Grp(NgoiSao.NU_OA_MAX)} Nữ Oa Bảo Hạp: nhận {string.Join(", ", parts)}.", "good");
                }
                foreach (var mk in NgoiSao.NU_OA_MARKS)
                    if (n == mk) { TqGive(NgoiSao.MARK_TQ, $"Dùng {Js.Grp(mk)} Nữ Oa Bảo Hạp"); SktGive(NgoiSao.MARK_SKT, $"Dùng {Js.Grp(mk)} Nữ Oa Bảo Hạp"); }
            }
            string got = Js.Grp(xp) + " kinh nghiệm" + (qi > 0 ? $", {Js.Grp(qi)} chân khí" : "") + $", {Js.Grp(merit)} công trạng";
            NsLastText = $"Dùng {Js.Grp(used)} Nữ Oa Bảo Hạp (hôm nay {Js.Grp(NsNuOaToday())}/{Js.Grp(NgoiSao.NU_OA_MAX)}): được {got}.";
            Log(NsLastText, "good"); Rev++; return used;
        }

        /* =================== Võ Lâm Bảo Hạp =================== */

        /// <summary>Số hộp đã nhận khi online hôm nay; số giây online đã dồn tới hộp kế tiếp</summary>
        public double BhOnToday() => C.Mats != null && C.Mats[NgoiSao.K_ON_DAY] == NsDay ? NsMat(NgoiSao.K_ON_N) : 0;
        public double BhOnPool() => C.Mats != null && C.Mats[NgoiSao.K_ON_DAY] == NsDay ? NsMat(NgoiSao.K_ON_S) : 0;
        /// <summary>Vì sao chưa nhận hộp khi online; null là đang nhận (Rec_VLBH: cấp 80, kỹ năng 55 đủ cấp, chưa đủ 100 hộp hôm nay)</summary>
        public string BhOnWhy()
        {
            var c = C;
            if (c.Lvl < NgoiSao.RECV_LVL && c.Rebirth < 1) return $"Cấp {Js.Grp(NgoiSao.RECV_LVL)} trở lên mới nhận Võ Lâm Bảo Hạp khi online.";
            if (!NsSkill55) return "Kỹ năng cấp 55 của lưu phái phải đủ cấp 7 mới nhận Võ Lâm Bảo Hạp.";
            if (BhOnToday() >= NgoiSao.ON_MAX) return $"Hôm nay đã nhận đủ {Js.Grp(NgoiSao.ON_MAX)} Võ Lâm Bảo Hạp khi online.";
            return null;
        }
        /// <summary>
        /// AddOnline gọi với số giây game đang mở: đủ điều kiện thì dồn giây, mỗi ON_SEC giây nhận 1 hộp tới ON_MAX hộp mỗi ngày; qua ngày thì về 0.
        /// Không đủ điều kiện thì không dồn. Sim không gọi
        /// </summary>
        void BhOnline(double dt)
        {
            if (!(dt > 0) || Testing != null) return;
            var m = C.Mats; if (m == null) return;
            if (m[NgoiSao.K_ON_DAY] != NsDay) { m[NgoiSao.K_ON_DAY] = NsDay; m.Delete(NgoiSao.K_ON_N); m.Delete(NgoiSao.K_ON_S); }
            if (BhOnWhy() != null) return;
            double s = NsMat(NgoiSao.K_ON_S) + Math.Min(dt, 86400), got = 0;
            while (s >= NgoiSao.ON_SEC && BhOnToday() + got < NgoiSao.ON_MAX) { s -= NgoiSao.ON_SEC; got++; }
            m[NgoiSao.K_ON_S] = BhOnToday() + got >= NgoiSao.ON_MAX ? 0 : s;
            if (got > 0) { m[NgoiSao.K_ON_N] = BhOnToday() + got; BhGive(got, $"Online {Js.Grp(NgoiSao.ON_SEC / 60)} phút (hôm nay {Js.Grp(BhOnToday())}/{Js.Grp(NgoiSao.ON_MAX)})"); }
        }
        /// <summary>Nhận n Võ Lâm Bảo Hạp không khóa từ hoạt động; from null thì không ghi nhật ký riêng</summary>
        double BhGive(double n, string from)
        {
            if (!(n > 0) || Testing != null) return 0;
            var k = Shops.MatKey(NgoiSao.HOP, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
            var look = NgoiSao.LOOKS[NgoiSao.HOP];
            Emit(new LootEvent { Kind = "item", Text = look.Name, N = n, Q = look.Quality });
            if (from != null) Log($"{from}: nhận {Js.Grp(n)} {look.Name}.", "good");
            Rev++; return n;
        }
        /// <summary>TurnInBounty gọi khi trả lệnh lớn đầu tiên trong ngày: 100 hộp như nhiệm vụ diệt quái hằng tháng (mỗi ngày một lần)</summary>
        void BhBounty()
        {
            var m = C.Mats; if (m == null || m[NgoiSao.K_BT_DAY] == NsDay) return;
            m[NgoiSao.K_BT_DAY] = NsDay; BhGive(NgoiSao.BOUNTY_N, "Lệnh truy nã quái lớn đầu tiên trong ngày");
        }
        /// <summary>
        /// SktUse gọi sau khi dùng n bánh Sự kiện tháng: thứ Năm tới Chủ nhật, cấp 73 trở lên, đếm tối đa 60 lần mỗi ngày như đốt pháo hoa, lần thứ
        /// 2, 4, 6… được 1 hộp (firework_10: số lần trước đó lẻ thì tặng)
        /// </summary>
        void BhFirework(double n)
        {
            var c = C; var m = c.Mats; if (!(n >= 1) || m == null || Testing != null) return;
            if (c.Lvl < NgoiSao.FW_LVL && c.Rebirth < 1) return;
            int wd = GiangHo.WeekdayOf(c.Epoch); if (wd != 0 && wd != 4 && wd != 5 && wd != 6) return;
            if (m[NgoiSao.K_FW_DAY] != NsDay) { m[NgoiSao.K_FW_DAY] = NsDay; m.Delete(NgoiSao.K_FW_N); }
            double cnt = NsMat(NgoiSao.K_FW_N), boxes = 0;
            for (double i = 0; i < n && cnt < NgoiSao.FW_MAX; i++) { if (cnt % 2 == 1) boxes++; cnt++; }
            m[NgoiSao.K_FW_N] = cnt;
            if (boxes > 0) BhGive(boxes, "Đốt pháo hoa cuối tuần (bánh sự kiện)");
        }

        /// <summary>Tuần (thứ Hai GMT+7) đang chạy; qua tuần thì kinh nghiệm, quân công đã nhận từ chìa khóa về 0</summary>
        void BhWeek()
        {
            var m = C.Mats; double w = NangDong.WeekOf(NsDay);
            if (m[NgoiSao.K_WEEK] != w) { m[NgoiSao.K_WEEK] = w; m.Delete(NgoiSao.K_WEEK_XP); m.Delete(NgoiSao.K_WEEK_MERIT); }
        }
        /// <summary>Kinh nghiệm JX2, quân công đã nhận từ chìa khóa tuần này</summary>
        public double BhWeekXp() => C.Mats != null && C.Mats[NgoiSao.K_WEEK] == NangDong.WeekOf(NsDay) ? NsMat(NgoiSao.K_WEEK_XP) : 0;
        public double BhWeekMerit() => C.Mats != null && C.Mats[NgoiSao.K_WEEK] == NangDong.WeekOf(NsDay) ? NsMat(NgoiSao.K_WEEK_MERIT) : 0;

        /// <summary>Đủ cấp và kỹ năng để đổi hộp (vlbh_exchange_key_gold, _xu); null là được</summary>
        string BhLvlWhy(bool skill)
        {
            if (C.Lvl < NgoiSao.LVL && C.Rebirth < 1) return $"Đẳng cấp {Js.Grp(NgoiSao.LVL)} trở lên mới có thể sử dụng chức năng này!";
            if (skill && !NsSkill55) return "Kỹ năng cấp 55 của lưu phái phải đủ cấp 7 mới tham gia được.";
            return null;
        }
        /// <summary>Đủ cấp 79 và kỹ năng cấp 55 đủ cấp để đổi hộp; null là đủ (hội thoại Lễ quan hiện một dòng lý do thay cho các nút đổi)</summary>
        public string BhGateWhy() => BhLvlWhy(true);
        /// <summary>Vì sao chưa đổi được n lần theo cách i của NgoiSao.EXCHANGES; null là được: gần Lễ quan, đủ cấp, kỹ năng 55, hộp, vàng hay xu</summary>
        public string BhExWhy(int i, double n = 1)
        {
            if (i < 0 || i >= NgoiSao.EXCHANGES.Length) return "Không có cách đổi này.";
            if (Testing != null) return "Đang thử võ công.";
            if (!Near(NgoiSao.ROLE)) return "Phải đứng gần Lễ quan ở Tuyền Châu.";
            var lw = BhLvlWhy(true); if (lw != null) return lw;
            if (!(n >= 1 && n <= NgoiSao.EX_MAX)) return $"Số lượng chỉ cho phép từ 1 đến {Js.Grp(NgoiSao.EX_MAX)}.";
            var e = NgoiSao.EXCHANGES[i];
            if (GoodsAll(NgoiSao.HOP) < e.Boxes * n) return "Đại hiệp không mang đủ Võ Lâm Bảo Hạp để đổi!";
            if (e.Vang > 0 && C.Money < TrangBiBo.Money(e.Vang * n)) return "Đại hiệp không đủ vàng để đổi!";
            if (e.Xu > 0 && GoodsAll(TrangBiBoCt.XU) < e.Xu * n) return "Đại hiệp không đủ Vật phẩm Xu để đổi!";
            return null;
        }
        /// <summary>Số lần đổi theo cách i làm được lúc này (tối đa EX_MAX), 0 khi chưa đổi được lần nào</summary>
        public double BhExCan(int i)
        {
            if (i < 0 || i >= NgoiSao.EXCHANGES.Length) return 0;
            var e = NgoiSao.EXCHANGES[i]; double n = Math.Floor(GoodsAll(NgoiSao.HOP) / e.Boxes);
            if (e.Vang > 0) n = Math.Min(n, Math.Floor(C.Money / TrangBiBo.Money(e.Vang)));
            if (e.Xu > 0) n = Math.Min(n, Math.Floor(GoodsAll(TrangBiBoCt.XU) / e.Xu));
            return Math.Max(0, Math.Min(NgoiSao.EX_MAX, n));
        }
        /// <summary>Đổi n lần theo cách i: trừ hộp, vàng hay Vật phẩm Xu, nhận món không khóa (hạn 7 ngày của Quân Công bỏ như mọi món game)</summary>
        public bool BhEx(int i, double n = 1)
        {
            var why = BhExWhy(i, n); if (why != null) { Log(why, "bad"); return false; }
            var e = NgoiSao.EXCHANGES[i]; var m = C.Mats;
            TakeGoods(NgoiSao.HOP, e.Boxes * n);
            string pay;
            if (e.Vang > 0) { double cost = TrangBiBo.Money(e.Vang * n); C.Money -= cost; pay = Economy.Money(cost); }
            else { TakeGoods(TrangBiBoCt.XU, e.Xu * n); pay = $"{Js.Grp(e.Xu * n)} Vật phẩm Xu"; }
            var k = Shops.MatKey(e.Out, false); m[k] = Math.Max(0, m[k]) + n;
            NsLastText = $"Đổi {Js.Grp(e.Boxes * n)} Võ Lâm Bảo Hạp và {pay} lấy {Js.Grp(n)} {ItemLooks.Goods(e.Out)?.Name ?? e.Out}.";
            Log(NsLastText, "good"); Rev++; return true;
        }

        /// <summary>Vì sao chưa mở được chìa khóa loại k; null là được (receive_keyprize: cấp 79, có chìa, chưa chạm trần kinh nghiệm, quân công tuần)</summary>
        public string BhOpenWhy(int k)
        {
            if (k < 0 || k >= NgoiSao.KEYS.Length) return "Không có loại chìa khóa này.";
            if (Testing != null) return "Đang thử võ công.";
            var lw = BhLvlWhy(false); if (lw != null) return lw;
            var key = NgoiSao.KEYS[k];
            if (GoodsAll(key.Id) < 1) return $"Đại Hiệp không mang theo {ItemLooks.Goods(key.Id)?.Name} trong hành trang.";
            if (BhWeekXp() >= NgoiSao.WEEK_XP) return "Đã nhận được tối đa mức điểm kinh nghiệm trong tuần, không thể nhận thêm nữa!";
            if (BhWeekMerit() >= NgoiSao.WEEK_MERIT) return "Đã nhận được tối đa mức điểm công trạng trong tuần, không thể nhận thêm nữa!";
            return null;
        }
        /// <summary>
        /// Mở tối đa max chìa khóa loại k: mỗi chìa kinh nghiệm JX2 (kẹp phần còn lại của trần tuần) quy đổi, quân công khi đã vào phe; như server,
        /// phần quân công kẹp theo trần chỉ để đếm, còn lại cộng đủ số của chìa. Ghi một dòng gộp, trả số chìa đã mở
        /// </summary>
        public double BhOpen(int k, double max = 1)
        {
            var why = BhOpenWhy(k); if (why != null || !(max >= 1)) { if (why != null) Log(why, "bad"); return 0; }
            BhWeek();
            var c = C; var m = c.Mats; var key = NgoiSao.KEYS[k]; double used = 0, xp = 0, merit = 0;
            while (used < max && BhOpenWhy(k) == null)
            {
                double jx = Math.Min(NgoiSao.WEEK_XP - BhWeekXp(), key.Xp), qc = Math.Min(NgoiSao.WEEK_MERIT - BhWeekMerit(), key.Merit);
                TakeGoods(key.Id, 1); used++;
                double x = NsXp(jx); if (x > 0) { GainXp(x); xp += x; }
                m[NgoiSao.K_WEEK_XP] = BhWeekXp() + jx; m[NgoiSao.K_WEEK_MERIT] = BhWeekMerit() + qc;
                if (qc > 0 && !string.IsNullOrEmpty(c.Side)) { GainMerit(key.Merit); merit += key.Merit; }
            }
            NsLastText = $"Mở {Js.Grp(used)} {ItemLooks.Goods(key.Id)?.Name}: được {Js.Grp(xp)} kinh nghiệm" + (merit > 0 ? $", {Js.Grp(merit)} công trạng." : ".");
            Log(NsLastText, "good"); Rev++; return used;
        }

        /* =================== Túi đồ =================== */

        /// <summary>Vì sao chưa dùng được món id của khối này ở Túi đồ (UseGoodsWhy gọi); null là dùng được</summary>
        string NsUseGoodsWhy(string id)
        {
            if (id == NgoiSao.SAO) return NsSaoWhy();
            if (id == NgoiSao.NU_OA) return NsNuOaWhy();
            int k = NgoiSao.KeyOf(id); if (k >= 0) return BhOpenWhy(k);
            if (GoodsAll(id) < 1) return $"Không có {ItemLooks.Goods(id)?.Name} trong hành trang.";
            return "Mang tới Lễ quan ở Tuyền Châu để đổi chìa khóa, Quân Công.";
        }
        /// <summary>Dùng một món của khối này ở Túi đồ (UseGoods gọi)</summary>
        bool NsUseGoods(string id)
        {
            if (id == NgoiSao.SAO) return NsSaoUse();
            if (id == NgoiSao.NU_OA) return NsNuOaUse(1) > 0;
            int k = NgoiSao.KeyOf(id); return k >= 0 && BhOpen(k, 1) > 0;
        }
        /// <summary>Dùng nhiều món một lượt (UseGoodsN gọi): Nữ Oa, chìa khóa gộp một dòng; sao chỉ một vì bộ đếm chạy riêng từng sao. −1 khi không phải món của khối</summary>
        double NsUseGoodsN(string id, double n)
        {
            if (id == NgoiSao.NU_OA) return NsNuOaUse(n);
            int k = NgoiSao.KeyOf(id); if (k >= 0) return BhOpen(k, n);
            if (id == NgoiSao.SAO) return NsSaoUse() ? 1 : 0;
            return -1;
        }
    }
}
