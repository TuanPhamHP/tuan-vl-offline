// Thế Lực Ba Phe (Data/BaPhe.cs; docs/thiet-ke/the-luc-ba-phe.md): gia nhập, rời thế lực; danh vọng thế lực; vật phẩm cộng danh vọng; Tiệm Danh Vọng
// 3064–3066; phần thưởng mốc danh vọng; chuỗi gtask 313–317 (nhận, trả từng bước như chuỗi Hỏa Phụng, Bích Ngọc Linh Lung rơi từ Nhân Kiếm Diệp
// Mộng). Mọi số ở c.Mats, không đổi hình dạng save.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng bpRng;
        /// <summary>RNG riêng của Thế Lực Ba Phe (rơi Bích Ngọc Linh Lung, thưởng mốc), để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng BpRng => bpRng ?? (bpRng = new Rng(0x6250 + nid));
        static readonly Dictionary<string, DunCard[]> BP_NO_SUB = new Dictionary<string, DunCard[]>();

        /* ---------------- Thế lực, danh vọng ---------------- */

        /// <summary>Thế lực đang ở: 1 Đại Lý, 2 Thổ Phồn, 3 Tây Hạ (số phe của server), 0 là chưa vào</summary>
        public int BpCamp { get { double v = C.Mats?[BaPhe.K_CAMP] ?? 0; return v >= 1 && v <= 3 ? (int)v : 0; } }
        /// <summary>Danh vọng thế lực f (0 Đại Lý, 1 Thổ Phồn, 2 Tây Hạ); hỏng là 0</summary>
        public double BpPoints(int f) { double v = C.Mats?[BaPhe.Key(f)] ?? 0; return double.IsNaN(v) ? 0 : Math.Max(0, Math.Min(BaPhe.CAP, v)); }
        /// <summary>Danh vọng của thế lực đang ở (yp_get_camp_pop); chưa vào là 0</summary>
        public double BpCampPoints => BpCamp > 0 ? BpPoints(BpCamp - 1) : 0;
        /// <summary>Cộng n danh vọng vào thế lực đang ở (AddPop(phe − 1, n)), kẹp trần, báo khi lên mức</summary>
        void BpAdd(double n)
        {
            int f = BpCamp - 1; if (f < 0 || n <= 0) return;
            double v0 = BpPoints(f), v1 = Math.Min(BaPhe.CAP, v0 + n); C.Mats[BaPhe.Key(f)] = v1;
            Log($"Nhận được {Js.Grp(v1 - v0)} danh vọng thế lực {BaPhe.CAMPS[f].PopName} (đang có {Js.Grp(v1)}).", "good");
            if (BaPhe.TierOf(v1) > BaPhe.TierOf(v0)) Log($"Danh vọng thế lực {BaPhe.CAMPS[f].PopName} lên mức {BaPhe.TierName(v1)}.", "good");
            Rev++;
        }
        double BpDay => Economy.DayOf(C.Epoch);

        /// <summary>
        /// Vì sao chưa gia nhập được thế lực f ở NPC của nó (dhx_talk_1); null là được: đứng gần, chưa vào thế lực khác, trùng sinh 5 cấp 90 và đã vào
        /// lưu phái. Server còn đòi xong gtask 294 "Lực chọn cuối cùng" mà game chưa có chuỗi 285–294 nên không đòi [Đ]
        /// </summary>
        public string BpJoinWhy(int f)
        {
            if (f < 0 || f >= BaPhe.CAMPS.Length) return "Không có thế lực này.";
            if (!NearNpc(BaPhe.CAMPS[f].Npc)) return "Đứng gần " + BaPhe.CAMPS[f].NpcName + " mới gia nhập được.";
            if (BpCamp == f + 1) return "Ngươi đã gia nhập thế lực của ta, hãy tiếp tục cố gắng nào!";
            if (BpCamp != 0) return BaPhe.SAY_OTHER;
            if (!KimXa.LvlOk(BaPhe.JOIN_LVL, C.Lvl, C.Rebirth) || C.Sect == "tanthu") return BaPhe.SAY_LVL;
            return null;
        }
        /// <summary>Gia nhập thế lực f (dhx_talk_1_2): ghi phe, ngày vào, mở danh vọng của phe đó</summary>
        public bool BpJoin(int f)
        {
            var why = BpJoinWhy(f); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[BaPhe.K_CAMP] = f + 1; C.Mats[BaPhe.K_JOIN] = BpDay;
            if (!(C.Mats[BaPhe.Key(f)] > 0)) C.Mats[BaPhe.Key(f)] = 0;
            Log($"Đã thành công đại diện cho Võ Lâm Minh gia nhập thế lực {BaPhe.CAMPS[f].Land} chống lại Thiên Âm Giáo.", "good");
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Số ngày còn phải chờ mới rời được thế lực (0 là rời được)</summary>
        public double BpLeaveWait => BpCamp == 0 ? 0 : Math.Max(0, BaPhe.LEAVE_DAYS - (BpDay - C.Mats[BaPhe.K_JOIN]));
        /// <summary>Vì sao chưa rời được thế lực (dhx_talk_2_confirm); null là được: đang ở, đứng gần NPC của thế lực mình, đã ở đủ 7 ngày</summary>
        public string BpLeaveWhy()
        {
            int f = BpCamp - 1; if (f < 0) return BaPhe.SAY_NO_CAMP;
            if (!NearNpc(BaPhe.CAMPS[f].Npc)) return "Đứng gần " + BaPhe.CAMPS[f].NpcName + " mới rời được.";
            double w = BpLeaveWait;
            if (w > 0) return $"Hành vi làm việc của đại hiệp khiến cho nhiều người cảm thấy khó chịu, hãy đợi {Js.Grp(Math.Ceiling(w))} ngày sau rồi quay lại! Để tránh việc mọi người nổi giận.";
            return null;
        }
        /// <summary>Rời thế lực: về chưa vào; danh vọng đã có giữ nguyên nhưng không tăng nữa (ClosePop) [Đ]</summary>
        public bool BpLeave()
        {
            var why = BpLeaveWhy(); if (why != null) { Log(why, "bad"); return false; }
            var c = BaPhe.CAMPS[BpCamp - 1]; C.Mats[BaPhe.K_CAMP] = 0; C.Mats[BaPhe.K_JOIN] = 0;
            // Server xóa độ cống hiến và việc Trí Đoạt Kinh Thư đang làm (TASK_FIELD_PVP_GXD, STEAL_*) khi rời; Kim Cang Kinh đang có giữ nguyên
            C.Mats[BaPheHd.K_GXD] = 0; KtReset();
            Log($"Đã rời thế lực {c.Land}.", "info"); Emit(new QuestEvent()); Rev++; return true;
        }

        /* ---------------- Vật phẩm danh vọng ---------------- */

        string BpUseWhy(string id)
        {
            if (GoodsAll(id) < 1) return "Không có " + ItemLooks.Goods(id)?.Name + " trong hành trang.";
            return BpCamp == 0 ? BaPhe.SAY_NO_CAMP : null;
        }
        /// <summary>Dùng một Võ Lâm Minh Tín Vật (+5) hay Thư Biểu Dương (+10): cộng danh vọng thế lực đang ở (wlm_xinwu.lua, wlm_biaozhang.lua)</summary>
        bool BpUse(string id)
        {
            if (BpUseWhy(id) != null) return false;
            TakeGoods(id, 1); BpAdd(BaPhe.ItemGain(id)); return true;
        }

        /* ---------------- Tiệm Danh Vọng 3064–3066 ---------------- */

        /// <summary>
        /// Vì sao chưa đổi được n lần hàng thứ i của tiệm thế lực f; null là được: đứng gần NPC của thế lực đó, danh vọng thế lực f đạt mốc của hàng
        /// (LimitTaskValue, không xét đang ở thế lực nào như server), đủ món trả; thú cưỡi một lần, chưa có
        /// </summary>
        public string BpBuyWhy(int f, int i, double n = 1)
        {
            if (f < 0 || f >= BaPhe.CAMPS.Length) return "Không có tiệm này.";
            var ws = BaPhe.Wares(f); if (i < 0 || i >= ws.Length) return "Không có hàng này.";
            var w = ws[i]; var c = BaPhe.CAMPS[f];
            if (!NearNpc(c.Npc)) return "Đứng gần " + c.NpcName + " mới mở được " + c.ShopName + ".";
            n = Math.Floor(n); if (!(n >= 1) || n > (w.Mount != null ? 1 : BaPhe.BATCH)) return "Số lượng không hợp lệ.";
            if (BpPoints(f) < w.Pop) return $"{BaPhe.TierName(w.Pop)} có thể đổi (cần {Js.Grp(w.Pop)} danh vọng thế lực {c.PopName}, đang có {Js.Grp(BpPoints(f))}).";
            if (w.Mount != null && HasMount(w.Mount)) return "Đã có thú cưỡi này.";
            foreach (var (id, k) in w.Cost) if (GoodsAll(id) < k * n) return $"Cần {Js.Grp(k * n)} {ItemLooks.Goods(id)?.Name ?? id}.";
            if (w.Id != null && GoodsAll(w.Id) <= 0 && Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Đổi n lần hàng thứ i: trừ món trả, nhận món (khóa theo BangdingFlag) hay thú cưỡi vĩnh viễn</summary>
        public bool BpBuy(int f, int i, double n = 1)
        {
            var why = BpBuyWhy(f, i, n); if (why != null) { Log(why, "bad"); return false; }
            n = Math.Floor(n); var w = BaPhe.Wares(f)[i]; var c = BaPhe.CAMPS[f];
            foreach (var (id, k) in w.Cost) TakeGoods(id, k * n);
            string got;
            if (w.Mount != null) { GainMountTimed(w.Mount, 0); got = "thú cưỡi " + Mounts.Get(w.Mount)?.Name; }
            else
            {
                var key = Shops.MatKey(w.Id, w.Bind); C.Mats[key] = Math.Max(0, C.Mats[key]) + w.N * n;
                got = Js.Grp(w.N * n) + " " + ItemLooks.Goods(w.Id)?.Name + (w.Bind ? " (khóa)" : "");
            }
            Log($"{c.ShopName}: đổi được {got}.", "good"); Rev++; return true;
        }

        /* ---------------- Phần thưởng mốc danh vọng ---------------- */

        /// <summary>Mốc thứ i (0 tới 4: 2.000 tới 80.000) đã nhận chưa (bit i + 1 như SafeGetBit của server)</summary>
        public bool BpAwarded(int i) => ((long)Math.Max(0, C.Mats[BaPhe.K_AWARD]) & (1L << (i + 1))) != 0;
        /// <summary>Vì sao chưa nhận được thưởng mốc i (_check_can_award); null là được: đang ở thế lực, đứng gần NPC của thế lực đó, chưa nhận, danh vọng đủ</summary>
        public string BpAwardWhy(int i)
        {
            if (i < 0 || i >= BaPhe.AWARDS.Length) return "Không có mốc này.";
            int f = BpCamp - 1; if (f < 0) return BaPhe.SAY_NO_CAMP;
            if (!NearNpc(BaPhe.CAMPS[f].Npc)) return "Đứng gần " + BaPhe.CAMPS[f].NpcName + " mới nhận được.";
            if (BpAwarded(i)) return "Đã nhận phần thưởng mốc này.";
            if (BpPoints(f) < BaPhe.TIERS[i + 1]) return $"Cần {Js.Grp(BaPhe.TIERS[i + 1])} danh vọng thế lực ({BaPhe.TIER_NAMES[i + 1]}).";
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Nhận thưởng mốc i (_do_award): đánh dấu rồi trao mọi món của nhóm thưởng (custom award 165–169); món game chưa có thì báo trong nhật ký</summary>
        public bool BpAward(int i)
        {
            var why = BpAwardWhy(i); if (why != null) { Log(why, "bad"); return false; }
            C.Mats[BaPhe.K_AWARD] = (double)((long)Math.Max(0, C.Mats[BaPhe.K_AWARD]) | (1L << (i + 1)));
            string from = "Thưởng danh vọng " + BaPhe.TIER_NAMES[i + 1];
            foreach (var card in BaPhe.AWARDS[i]) DunGive(card, from, null, BP_NO_SUB, BpRng);
            Rev++; return true;
        }

        /* ---------------- Chuỗi gtask 313–317 ---------------- */

        /// <summary>Bước đang làm (0 là không), bước cuối đã trả (312 là chưa trả bước nào)</summary>
        public int BpHeld => (int)Math.Max(0, C.Mats[BaPhe.K_HELD]);
        public int BpDone => (int)Math.Max(BaPhe.FIRST - 1, C.Mats[BaPhe.K_DONE]);
        public bool BpFinished => BpDone >= BaPhe.LAST;
        /// <summary>Bước kế có thể nhận (0 khi đang làm hay đã xong chuỗi)</summary>
        public int BpNext => BpHeld != 0 || BpFinished ? 0 : BpDone + 1;
        public double BpN => Math.Max(0, C.Mats[BaPhe.K_N]);

        /// <summary>Việc của bước đang làm đã đạt chưa</summary>
        public bool BpMet()
        {
            var s = BaPhe.Step(BpHeld); if (s == null) return false;
            switch (s.Kind)
            {
                case "kill": return BpN >= s.Need;
                case "item": return GoodsAll(s.Item) >= s.Need;
                default: return true;
            }
        }
        /// <summary>Dòng tiến độ của bước đang làm (theo dõi, hộp thoại): lời gtask_condition "Đánh bại %d/100", "Thu thập %d/10"</summary>
        public string BpProgress()
        {
            var s = BaPhe.Step(BpHeld); if (s == null) return "";
            switch (s.Kind)
            {
                case "kill": return $"Đánh bại {Js.Grp(Math.Min(BpN, s.Need))}/{Js.Grp(s.Need)} Bộ Tộc Phản Loạn";
                case "item": return $"Thu thập {Js.Grp(Math.Min(GoodsAll(s.Item), s.Need))}/{Js.Grp(s.Need)} {ItemLooks.Goods(s.Item)?.Name}";
                default: return "đã xong";
            }
        }
        /// <summary>Vì sao chưa nhận được bước kế ở NPC vai role; null là được (bước 313 đòi trùng sinh 7 cấp 90, gtask_condition 30386)</summary>
        public string BpTakeWhy(string role)
        {
            int id = BpNext; var s = BaPhe.Step(id);
            if (s == null) return BpFinished ? "Đã xong chuỗi nhiệm vụ Thế Lực Ba Phe." : "Đang làm " + BaPhe.Step(BpHeld)?.Name + ".";
            if (s.Giver != role) return $"Bước kế ({s.Name}) do {BaPhe.RoleName(s.Giver)} giao.";
            if (HpNear(role) == null) return "Đứng gần người giao việc mới nhận được.";
            if (id == BaPhe.FIRST && !KimXa.LvlOk(BaPhe.CHAIN_LVL, C.Lvl, C.Rebirth)) return KimXa.LvlWhy(BaPhe.CHAIN_LVL);
            return null;
        }
        public bool BpTake(string role)
        {
            var why = BpTakeWhy(role); if (why != null) { Log(why, "bad"); return false; }
            var s = BaPhe.Step(BpNext); C.Mats[BaPhe.K_HELD] = s.Id; C.Mats[BaPhe.K_N] = 0;
            Log($"Nhận nhiệm vụ {s.Name}: {s.Hint}.", "quest"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Vì sao chưa trả được bước đang làm ở NPC vai role; null là được</summary>
        public string BpClaimWhy(string role)
        {
            var s = BaPhe.Step(BpHeld); if (s == null) return "Chưa nhận nhiệm vụ Thế Lực Ba Phe.";
            if (s.To != role) return "Trả việc này ở " + BaPhe.RoleName(s.To) + ".";
            if (HpNear(role) == null) return "Đứng gần người nhận mới trả được.";
            if (!BpMet()) return "Chưa xong việc: " + BpProgress() + ".";
            return null;
        }
        public bool BpClaim(string role) => BpFinish(role, false);
        /// <summary>Vì sao chưa bỏ qua được bước đang làm bằng Thiên Môn Kim Lệnh (Skip_Task: 314 cần 1, 315 cần 2, 316 cần 4); null là được</summary>
        public string BpSkipWhy()
        {
            var s = BaPhe.Step(BpHeld); if (s == null || s.Skip <= 0) return "Việc này không bỏ qua được.";
            if (HpNear(s.To) == null) return "Đứng gần người nhận mới bỏ qua được.";
            return GoodsAll(TrangBiBo.KIM) < s.Skip ? $"Cần {Js.Grp(s.Skip)} Thiên Môn Kim Lệnh." : null;
        }
        public bool BpSkip()
        {
            var why = BpSkipWhy(); if (why != null) { Log(why, "bad"); return false; }
            var s = BaPhe.Step(BpHeld); TakeGoods(TrangBiBo.KIM, s.Skip);
            Log($"Nộp {Js.Grp(s.Skip)} Thiên Môn Kim Lệnh để coi như xong {s.Name}.", "info");
            return BpFinish(s.To, true);
        }
        bool BpFinish(string role, bool skip)
        {
            if (!skip) { var why = BpClaimWhy(role); if (why != null) { Log(why, "bad"); return false; } }
            var s = BaPhe.Step(BpHeld);
            // Điều kiện "Item" của gtask thu món khi trả (tGtCondition:check_del_item); bỏ qua bằng Thiên Môn Kim Lệnh thì không thu
            if (!skip && s.Kind == "item") TakeGoods(s.Item, s.Need);
            C.Mats[BaPhe.K_DONE] = s.Id; C.Mats[BaPhe.K_HELD] = 0; C.Mats[BaPhe.K_N] = 0;
            double xp = WorldBoss.Xp(s.Xp, C.Lvl, C.Rebirth); GainXp(xp);
            Log($"Hoàn thành {s.Name}: {Js.Grp(xp)} kinh nghiệm.", "good");
            if (s.Id == BaPhe.LAST) Log("Đã xong đoạn chuỗi Thế Lực Ba Phe của Tán Phổ Kham Bố Quốc Vương.", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Hạ một quái (KillMob): đếm Bộ tộc phản loạn (trigger 1387); rơi Bích Ngọc Linh Lung 50% khi đang làm bước 315 và chưa đủ (DoTSDLTask, RNG riêng)</summary>
        void BpKill(Actor m)
        {
            // Quân sĩ hiện ra khi hỏi nhầm Người Truyền Đạo, chủ tướng và phó tướng Quân Đoàn (Game.BaPheHd.cs)
            KtKill(m); QdKill(m);
            var id = m.Def?.Id; var s = BaPhe.Step(BpHeld); if (id == null || s == null) return;
            if (s.Kind == "kill" && id == s.Mob && BpN < s.Need)
            {
                C.Mats[BaPhe.K_N] = BpN + 1;
                if (BpN >= s.Need) Log($"Đã đủ: về gặp {BaPhe.RoleName(s.To)} trả việc {s.Name}.", "quest");
                Emit(new QuestEvent());
            }
            else if (s.Kind == "item" && s.Src != null && id == s.Src && GoodsAll(s.Item) < s.Need && BpRng.Chance(s.Rate))
            {
                var k = Shops.MatKey(s.Item, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
                Log($"Nhận được {ItemLooks.Goods(s.Item)?.Name} ({Js.Grp(GoodsAll(s.Item))}/{Js.Grp(s.Need)}).", "quest"); Emit(new QuestEvent()); Rev++;
            }
        }
        /// <summary>Đích của auto khi người chơi bấm theo dõi bước đang làm: NPC nhận trả khi việc đã đạt</summary>
        public NpcDef BpGoalNpc()
        {
            var s = BaPhe.Step(BpHeld); if (s == null || !BpMet()) return null;
            return World.Npc(BaPhe.NpcOfRole(s.To));
        }
    }
}
