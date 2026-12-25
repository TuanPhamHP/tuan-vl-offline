// Chuỗi nhiệm vụ Hỏa Phụng (gtask 258 tới 270) và Vạn Linh Đài (Data/HoaPhung.cs; docs/thiet-ke/hoa-phung.md): nhận, trả từng bước ở Hỏa Phụng
// Tử, Đệ Tử Côn Lôn, Yêu Hồ; đếm quái, rơi vật nhiệm vụ khi đang làm bước (gtask_tsdl), Đông Trấn mộ Tướng quân ở Hoàng Lăng mộ thất tầng 2,
// vào và rời Vạn Linh Đài, gọi boss Hoang Hỏa Lưu Kim (Chân thân).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng hpRng;
        Rng HpRng => hpRng ?? (hpRng = new Rng(0x7a1f + nid));
        readonly Dictionary<string, MobDef> hpDefs = new Dictionary<string, MobDef>();
        /// <summary>Đông Trấn mộ Tướng quân, boss Hoang Hỏa Lưu Kim (Chân thân) đang đứng trên map (0 là không có), giây sống còn của boss</summary>
        double hpDtmtqId, hpBossId, hpBossLeft;

        /* ---------------- Trạng thái ---------------- */

        /// <summary>Bước đang làm (0 là không), bước cuối đã trả (257 là chưa trả bước nào)</summary>
        public int HpHeld => (int)Math.Max(0, C.Mats[HoaPhung.K_HELD]);
        public int HpDone => (int)Math.Max(HoaPhung.FIRST - 1, C.Mats[HoaPhung.K_DONE]);
        public bool HpFinished => HoaPhung.Finished(HpDone);
        /// <summary>Bước kế có thể nhận (0 khi đang làm hay đã xong chuỗi)</summary>
        public int HpNext => HpHeld != 0 || HpFinished ? 0 : HpDone + 1;
        public double HpN => Math.Max(0, C.Mats[HoaPhung.K_N]);
        public double HpN2 => Math.Max(0, C.Mats[HoaPhung.K_N2]);
        public string HpSex(bool cap) => HoaPhung.Sex(C.Gender == "nu", cap);
        /// <summary>Lời thoại của bước với cách gọi người chơi</summary>
        public string HpLine(string s) => s.Replace("{Sex}", HpSex(true)).Replace("{sex}", HpSex(false));

        /// <summary>Việc của bước đang làm đã đạt chưa</summary>
        public bool HpMet()
        {
            var s = HoaPhung.Step(HpHeld); if (s == null) return false;
            switch (s.Kind)
            {
                case "kill": return HpN >= s.Need && (s.Mob2 == null || HpN2 >= s.Need2);
                case "item": return GoodsAll(s.Item) >= s.Need;
                case "talk": return true;
                case "chau": foreach (var k in HoaPhung.CHAU) if (GoodsAll(k) < 1) return false; return true;
                case "chien": return HpN >= s.Need;
                default: return C.Mats[HoaPhung.K_MET] == 1;
            }
        }
        /// <summary>Dòng tiến độ của bước đang làm (bảng theo dõi, hộp thoại)</summary>
        public string HpProgress()
        {
            var s = HoaPhung.Step(HpHeld); if (s == null) return "";
            switch (s.Kind)
            {
                case "kill": return s.Mob2 == null ? $"{Js.Num(Math.Min(HpN, s.Need))}/{Js.Num(s.Need)}" : $"Cầm Tiên Tử {Js.Num(Math.Min(HpN, s.Need))}/{Js.Num(s.Need)}, Kiếm tiên Tử {Js.Num(Math.Min(HpN2, s.Need2))}/{Js.Num(s.Need2)}";
                case "item": return $"{Js.Num(Math.Min(GoodsAll(s.Item), s.Need))}/{Js.Num(s.Need)} {ItemLooks.Goods(s.Item)?.Name}" + (s.Gold > 0 ? $", {Js.Num(s.Gold)} vàng" : "");
                case "chau": { int n = 0; foreach (var k in HoaPhung.CHAU) if (GoodsAll(k) >= 1) n++; return $"{n}/4 Linh Châu"; }
                case "chien": return $"{Js.Num(Math.Min(HpN, s.Need))}/{Js.Num(s.Need)} người phe địch";
                default: return HpMet() ? "đã xong" : "chưa xong";
            }
        }

        /* ---------------- Nhận, trả ---------------- */

        /// <summary>NPC giữ vai role đứng gần người chơi trên map hiện tại (Đệ Tử Côn Lôn có ba bản cùng vai)</summary>
        public NpcDef HpNear(string role)
        {
            foreach (var n in World.NpcsOf(Map.Def.Id)) if (n.Role == role && Dist(n.X, n.Y, Player.X, Player.Y) < 2.6) return n;
            return null;
        }
        /// <summary>Vì sao chưa nhận được bước kế ở NPC vai role; null là nhận được (gtask_condition.txt: bước 258 đòi cấp 90 trùng sinh 7, công trạng, Hoang Hỏa Lưu Kim)</summary>
        public string HpTakeWhy(string role)
        {
            int id = HpNext; var s = HoaPhung.Step(id);
            if (s == null) return HpFinished ? "Đã xong chuỗi nhiệm vụ Hỏa Phụng." : "Đang làm " + HoaPhung.Step(HpHeld)?.Name + ".";
            if (s.Giver != role) return $"Bước kế ({s.Name}) do {(s.Giver == HoaPhung.R_DTCL ? "Đệ Tử Côn Lôn" : "Hỏa Phụng Tử")} giao.";
            if (HpNear(role) == null) return "Đứng gần người giao việc mới nhận được.";
            if (id == HoaPhung.FIRST)
            {
                if (C.Rebirth * 100 + C.Lvl < HoaPhung.REBIRTH * 100 + HoaPhung.LVL) return $"Cần trùng sinh {Js.Num(HoaPhung.REBIRTH)} cấp {Js.Num(HoaPhung.LVL)} trở lên.";
                if (C.Merit < HoaPhung.MERIT) return $"Cần công trạng {Js.Num(HoaPhung.MERIT)} trở lên.";
                if (GoodsAll(ThaiNhatThap.HHLJ) < 1) return "Phải mang theo 1 Hoang Hỏa Lưu Kim (qua ải 5 Thái Nhất Tháp).";
            }
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        public bool HpTake(string role)
        {
            var why = HpTakeWhy(role); if (why != null) { Log(why, "bad"); return false; }
            var s = HoaPhung.Step(HpNext);
            C.Mats[HoaPhung.K_HELD] = s.Id; C.Mats[HoaPhung.K_N] = 0; C.Mats[HoaPhung.K_N2] = 0; C.Mats[HoaPhung.K_MET] = 0;
            // Bước 264: Đệ Tử Côn Lôn cho 1 Hỏa Diệm Thạch (phần thưởng 30440)
            if (s.Id == 264) { var k = Shops.MatKey(HoaPhung.HDT, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1; Log("Nhận 1 Hỏa Diệm Thạch.", "good"); }
            Log($"Nhận nhiệm vụ {s.Name}: {s.Hint}.", "quest"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Vì sao chưa trả được bước đang làm ở NPC vai role; null là trả được</summary>
        public string HpClaimWhy(string role)
        {
            var s = HoaPhung.Step(HpHeld); if (s == null) return "Chưa nhận nhiệm vụ Hỏa Phụng.";
            if (s.To != role) return "Trả việc này ở người khác.";
            if (HpNear(role) == null) return "Đứng gần người nhận mới trả được.";
            if (!HpMet()) return "Chưa xong việc: " + HpProgress() + ".";
            if (s.Gold > 0 && C.Money < TrangBiBo.Money(s.Gold)) return $"Cần {Js.Num(s.Gold)} vàng.";
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        public bool HpClaim(string role) => HpFinish(role, false);
        /// <summary>Vì sao chưa bỏ qua được bước đang làm bằng Thiên Kiêu Lệnh (Skip_Task: 265 cần 100, 269 cần 250); null là được</summary>
        public string HpSkipWhy()
        {
            var s = HoaPhung.Step(HpHeld); if (s == null || s.Skip <= 0) return "Việc này không bỏ qua được.";
            if (HpNear(s.To) == null) return "Đứng gần người nhận mới bỏ qua được.";
            return TklHave() < s.Skip ? $"Cần {Js.Num(s.Skip)} Thiên Kiêu Lệnh." : null;
        }
        public bool HpSkip()
        {
            var why = HpSkipWhy(); if (why != null) { Log(why, "bad"); return false; }
            var s = HoaPhung.Step(HpHeld); TklPay(s.Skip); Log($"Nộp {Js.Num(s.Skip)} Thiên Kiêu Lệnh để coi như xong {s.Name}.", "info");
            return HpFinish(s.To, true);
        }
        bool HpFinish(string role, bool skip)
        {
            if (!skip) { var why = HpClaimWhy(role); if (why != null) { Log(why, "bad"); return false; } }
            var s = HoaPhung.Step(HpHeld);
            // Món nhiệm vụ bị thu khi trả (259, 261 được trả lại); 263 trừ thêm vàng; 270 thu bốn Linh Châu
            if (s.Kind == "item" && !s.Back) TakeGoods(s.Item, s.Need);
            if (s.Kind == "chau") foreach (var k in HoaPhung.CHAU) TakeGoods(k, 1);
            if (s.Gold > 0) C.Money -= TrangBiBo.Money(s.Gold);
            C.Mats[HoaPhung.K_DONE] = s.Id; C.Mats[HoaPhung.K_HELD] = 0; C.Mats[HoaPhung.K_N] = 0; C.Mats[HoaPhung.K_N2] = 0; C.Mats[HoaPhung.K_MET] = 0;
            double xp = WorldBoss.Xp(s.Xp, C.Lvl, C.Rebirth); GainXp(xp);
            Log($"Hoàn thành {s.Name}: {Js.Num(xp)} kinh nghiệm.", "good");
            if (s.Id == HoaPhung.LAST) Log("Đã xong chuỗi nhiệm vụ Hỏa Phụng: vào Vạn Linh Đài qua Yêu Hồ để nâng vũ khí và gọi Hoang Hỏa Lưu Kim (Chân thân).", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }

        /* ---------------- Móc vào các hệ khác ---------------- */

        /// <summary>Hạ một quái (KillMob): đếm cho bước hạ quái; rơi vật nhiệm vụ của bước thu vật khi chưa đủ (gtask_tsdl, RNG riêng); boss Vạn Linh Đài</summary>
        void HpKill(Actor m)
        {
            var id = m.Def?.Id; if (id == null) return;
            if (m.Id == hpDtmtqId) { hpDtmtqId = 0; C.Mats[HoaPhung.K_DTMTQ_AT] = C.Clock + HoaPhung.DTMTQ_RESPAWN; }
            if (m.Id == hpBossId) HpBossDie();
            var s = HoaPhung.Step(HpHeld); if (s == null) return;
            // Quái phó bản mang id "tiền tố_dòng" (vật thêm "_vat"); so cả phần đầu để bản đổi tên cùng dòng vẫn tính
            if (s.Kind == "kill")
            {
                if (id == s.Mob && HpN < s.Need) { C.Mats[HoaPhung.K_N] = HpN + 1; if (HpN >= s.Need && (s.Mob2 == null || HpN2 >= s.Need2)) Log($"Đã đủ: về gặp {HpToName(s)} trả việc {s.Name}.", "quest"); Emit(new QuestEvent()); }
                else if (s.Mob2 != null && id == s.Mob2 && HpN2 < s.Need2) { C.Mats[HoaPhung.K_N2] = HpN2 + 1; if (HpMet()) Log($"Đã đủ: về gặp {HpToName(s)} trả việc {s.Name}.", "quest"); Emit(new QuestEvent()); }
            }
            else if (s.Kind == "item" && id == s.Src && GoodsAll(s.Item) < s.Need && HpRng.Chance(s.Rate)) HpGive(s.Item, s.Need);
        }
        /// <summary>Boss thế giới gục do đội người chơi (Game.WbFinish): đang làm bước 270 thì rơi Linh Châu của boss đó (100%, một viên mỗi loại)</summary>
        void HpWorldBoss(string bossId)
        {
            var s = HoaPhung.Step(HpHeld); if (s == null || s.Kind != "chau") return;
            int i = Array.IndexOf(HoaPhung.CHAU_BOSS, bossId); if (i < 0 || GoodsAll(HoaPhung.CHAU[i]) >= 1) return;
            HpGive(HoaPhung.CHAU[i], 1);
        }
        void HpGive(string item, double need)
        {
            var k = Shops.MatKey(item, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Log($"Nhận được {ItemLooks.Goods(item)?.Name} ({Js.Num(GoodsAll(item))}/{Js.Num(need)}).", "quest"); Emit(new QuestEvent()); Rev++;
        }
        /// <summary>Người chơi hạ một người phe địch ở chiến trường (Game.BfDown): đếm cho bước Huyết tế</summary>
        void HpBattleKill()
        {
            var s = HoaPhung.Step(HpHeld); if (s == null || s.Kind != "chien" || HpN >= s.Need) return;
            C.Mats[HoaPhung.K_N] = HpN + 1; if (HpN >= s.Need) Log($"Đã hạ đủ {Js.Num(s.Need)} người phe địch: về gặp Hỏa Phụng Tử trả việc {s.Name}.", "quest");
        }
        /// <summary>Hạ Hoang Hỏa Lưu Kim ở ải 5 Thái Nhất Tháp (kill_fenghuoliujin_call_back): chỉ tính bản Anh Hùng khi đang làm bước 268</summary>
        void HpTntBoss(int mode)
        {
            if (HpHeld != 268 || mode != ThaiNhatThap.HERO || C.Mats[HoaPhung.K_MET] == 1) return;
            C.Mats[HoaPhung.K_MET] = 1; Log("Đã hạ Hoang Hỏa Lưu Kim bản Anh Hùng: về gặp Hỏa Phụng Tử trả việc.", "quest");
        }
        /// <summary>
        /// Công thức nâng vũ khí Hỏa Phụng theo chuỗi (equip_shop_call_back.lua): 39b ở Hỏa Long Đỉnh cần bước 264 đang làm (và Hỏa Diệm Thạch) hay
        /// đã trả; 39, 40 ở Hỏa Phụng Tử Vạn Linh Đài cần xong chuỗi. null là được
        /// </summary>
        string HpCtWhy(string recipe)
        {
            if (recipe == "39b")
            {
                if (HpHeld != 264 && HpDone < 264) return "Phải nhận nhiệm vụ Thăng cấp vũ khí của Đệ Tử Côn Lôn trước.";
                if (HpHeld == 264 && GoodsAll(HoaPhung.HDT) < 1) return "Cần Hỏa Diệm Thạch để nhóm Hỏa Long Đỉnh.";
            }
            if ((recipe == "39" || recipe == "40") && !HpFinished) return "Phải hoàn thành chuỗi nhiệm vụ Hỏa Phụng.";
            return null;
        }
        /// <summary>Nâng thành công: 39b, 39 thu hết Hỏa Diệm Thạch; đang làm bước 264 thì việc đạt</summary>
        void HpCtDone(string recipe)
        {
            if (recipe != "39b" && recipe != "39") return;
            double h = GoodsAll(HoaPhung.HDT); if (h > 0) TakeGoods(HoaPhung.HDT, h);
            if (HpHeld == 264 && C.Mats[HoaPhung.K_MET] != 1) { C.Mats[HoaPhung.K_MET] = 1; Log("Đã nâng vũ khí Hỏa Phụng lên cấp 2: hồi báo với Hỏa Phụng Tử.", "quest"); }
        }
        string HpToName(HpStep s) => s.To == HoaPhung.R_DTCL ? "Đệ Tử Côn Lôn" : s.To == HoaPhung.R_YH ? "Yêu Hồ" : "Hỏa Phụng Tử";

        /* ---------------- Đông Trấn mộ Tướng quân, boss Vạn Linh Đài ---------------- */

        /// <summary>Dựng mẫu t (id "hp_&lt;dòng&gt;") cấp lvl ở (x, y) với chỉ số tuyệt đối của mẫu như quái phó bản</summary>
        Actor HpMob(YvMob t, string name, double lvl, double x, double y)
        {
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(DunDef(hpDefs, "hp", t, name, false), lvl, p.X, p.Y, false, false); var st = m.St;
            st.HpMax = Math.Max(1, t.Hp); st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = t.AtkMax; st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
            st.Pdef = t.Def; st.PdefP = Math.Min(0.99, t.DefP / 100); st.Mdef = t.MDef; st.MdefP = Math.Min(0.99, t.MDefP / 100); st.DodgeR = t.Dodge; st.AccR = t.Acc; m.Hp = st.HpMax;
            if (t.Aura > 0) NpcAuraOn(m, t.Aura);
            return m;
        }
        /// <summary>Mỗi nhịp: Đông Trấn mộ Tướng quân đứng ở Hoàng Lăng mộ thất tầng 2 (hồi sinh 30 phút); boss Vạn Linh Đài hết 5 phút thì biến mất</summary>
        void TickHp(double dt)
        {
            string here = Map.Def.Id;
            if (here == HoaPhungGen.DTMTQ_MAP && Dungeon == null)
            {
                if ((hpDtmtqId == 0 || !Mobs.Exists(m => m.Id == hpDtmtqId)) && C.Clock >= C.Mats[HoaPhung.K_DTMTQ_AT])
                    hpDtmtqId = HpMob(HoaPhungGen.MOBS["Trấn mộ lãnh quân"], HoaPhung.DTMTQ_NAME, HoaPhung.DTMTQ_LVL, HoaPhungGen.DTMTQ[0], HoaPhungGen.DTMTQ[1]).Id;
            }
            else hpDtmtqId = 0;
            if (hpBossId != 0)
            {
                var b = Mobs.Find(m => m.Id == hpBossId);
                if (b == null || here != HoaPhungGen.VLD_MAP) { hpBossId = 0; return; }
                if ((hpBossLeft -= dt) <= 0 && b.Hp > 0) { Mobs.Remove(b); hpBossId = 0; Log($"{HoaPhung.BOSS_NAME} đã biến mất.", "bad"); Rev++; }
            }
        }

        /// <summary>Vì sao chưa gọi được boss (item_huanghuoliujin.lua dòng 15 tới 44); null là gọi được: xong chuỗi, ở Vạn Linh Đài, tuần này chưa hạ, có món, chưa có con nào đang đứng</summary>
        public string HpSummonWhy()
        {
            if (!HpFinished) return "Phải hoàn thành chuỗi nhiệm vụ Hỏa Phụng.";
            if (Map.Def.Id != HoaPhungGen.VLD_MAP) return "Chỉ dùng được ở Vạn Linh Đài.";
            if (HpWeekN() >= HoaPhung.BOSS_WEEKLY) return "Tuần này đã hạ Hoang Hỏa Lưu Kim (Chân thân).";
            if (hpBossId != 0) return "Hoang Hỏa Lưu Kim (Chân thân) đang ở trên đài.";
            if (GoodsAll(ThaiNhatThap.HHLJ) < 1) return "Không có Hoang Hỏa Lưu Kim.";
            return null;
        }
        double HpWeekN() => C.Mats[HoaPhung.K_WEEK] == NangDong.WeekOf(Economy.DayOf(C.Epoch)) ? Math.Max(0, C.Mats[HoaPhung.K_WEEK_N]) : 0;
        /// <summary>Dùng Hoang Hỏa Lưu Kim: trừ 1 món, gọi boss ±5 ô thế giới quanh người chơi, sống 5 phút. Lượt tuần chỉ tính khi boss chết như server</summary>
        public bool HpSummon()
        {
            var why = HpSummonWhy(); if (why != null) { Log(why, "bad"); return false; }
            TakeGoods(ThaiNhatThap.HHLJ, 1);
            double o = HoaPhung.BOSS_OFF; var b = HpMob(ThaiNhatThapGen.MOBS[HoaPhung.BOSS_KEY], HoaPhung.BOSS_NAME, HoaPhung.BOSS_LVL, Player.X + HpRng.Range(-o, o), Player.Y + HpRng.Range(-o, o));
            // InitScript tzwj_boss.lua: điểm công thêm 100, hộ giáp 200, phòng ngũ hành mỗi hệ +150
            AddBuff(b, new Buff { Id = "hp_tzwj", Name = "Thiên Tử Uy", T = 99999, Dur = 99999, Good = true, Dmg = 100, Pdef = 200, Mdef = 200, Src = b.Id });
            hpBossId = b.Id; hpBossLeft = HoaPhung.BOSS_LIFE;
            Log($"{HoaPhung.BOSS_NAME} xuất hiện! Hạ trong {Js.Num(HoaPhung.BOSS_LIFE / 60)} phút.", "bad"); Rev++; return true;
        }
        /// <summary>Boss chết (npc_huanghuoliujin_death.lua): người gọi còn ở Vạn Linh Đài thì tăng lượt tuần, nhận 1 Hoang Hỏa Chi Tâm</summary>
        void HpBossDie()
        {
            hpBossId = 0; if (Map.Def.Id != HoaPhungGen.VLD_MAP) return;
            double wk = NangDong.WeekOf(Economy.DayOf(C.Epoch)); C.Mats[HoaPhung.K_WEEK_N] = HpWeekN() + 1; C.Mats[HoaPhung.K_WEEK] = wk;
            var k = Shops.MatKey(HoaPhung.HHCT, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + HoaPhung.BOSS_HHCT;
            Log($"Hạ {HoaPhung.BOSS_NAME}: nhận {Js.Num(HoaPhung.BOSS_HHCT)} Hoang Hỏa Chi Tâm.", "good"); Rev++;
        }

        /* ---------------- Vào, rời Vạn Linh Đài ---------------- */

        /// <summary>Vì sao chưa vào được Vạn Linh Đài ở Yêu Hồ (npc_enter_wanlingtai.lua dòng 26 tới 56, không kiểm nhiệm vụ); null là được</summary>
        public string VldWhy()
        {
            if (HpNear(HoaPhung.R_YH) == null) return "Phải đứng gần Yêu Hồ.";
            if (Dungeon != null || Bf != null || Testing != null || Duel != null) return "Đang bận việc khác.";
            if (Dead) return "Đang trọng thương.";
            double need = HoaPhung.VLD_TKL * (Allies.Count + 1);
            return TklHave() < need ? $"Cần {Js.Num(need)} Thiên Kiêu Lệnh (mỗi người trong đội 1 lệnh)." : null;
        }
        public bool EnterVld()
        {
            var why = VldWhy(); if (why != null) { Log(why, "bad"); return false; }
            TklPay(HoaPhung.VLD_TKL * (Allies.Count + 1)); Stop(); Channel = null;
            Enter(HoaPhungGen.VLD_MAP, new Pt(HoaPhungGen.VLD_ENTRY[0], HoaPhungGen.VLD_ENTRY[1]));
            Log("Vào Vạn Linh Đài.", "quest"); return true;
        }
        /// <summary>"Rời khỏi Vạn Linh Đài" ở Hỏa Phụng Tử: cả đội về Côn Lôn</summary>
        public bool LeaveVld()
        {
            if (Map.Def.Id != HoaPhungGen.VLD_MAP || HpNear(HoaPhung.R_VLD) == null) { Log("Đứng gần Hỏa Phụng Tử ở Vạn Linh Đài mới rời được.", "bad"); return false; }
            Stop(); Enter(HoaPhungGen.KL_MAP, new Pt(HoaPhungGen.VLD_BACK[0], HoaPhungGen.VLD_BACK[1])); Log("Rời Vạn Linh Đài, về Côn Lôn.", "info"); return true;
        }

        /// <summary>Đích của auto khi người chơi bấm theo dõi bước đang làm: NPC nhận trả khi việc đã đạt</summary>
        public NpcDef HpGoalNpc()
        {
            var s = HoaPhung.Step(HpHeld); if (s == null || !HpMet()) return null;
            return World.Npc(s.To == HoaPhung.R_DTCL ? HoaPhung.DTCL : s.To == HoaPhung.R_YH ? HoaPhung.YH : HoaPhung.HPT);
        }
    }
}
