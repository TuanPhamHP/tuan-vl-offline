// Hoạt động thế lực ngoài thành (Data/BaPheHd.cs; docs/thiet-ke/the-luc-ba-phe.md mục 10): Trí Đoạt Kinh Thư ở ba bản đồ thế lực, độ cống hiến
// thế lực và thưởng tuần, tách trang bị Linh Đồ ra Linh Thiết. Mọi số ở c.Mats, không đổi hình dạng save. Ngẫu nhiên dùng BpRng (Game.BaPhe.cs)
// để không lệch chuỗi chiến đấu; quân sĩ hiện ra khi hỏi nhầm dựng bằng MkMob như quái thường.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Quân Đoàn của một ngày (không lưu): bản đồ (phe 0…2), mốc ra, mốc tan (ms UTC), trạng thái "live", "dead", "gone", máu còn lại, id thân trên bản đồ hiện tại (0 là chưa có)</summary>
    public sealed class QdState
    {
        public double Day, Start, End; public int F; public string Status = "live";
        public double LeadHp = BaPheHd.QD_HP, LeadId; public double[] AideHp = { BaPheHd.QD_AIDE_HP, BaPheHd.QD_AIDE_HP }, AideIds = new double[2];
    }

    public partial class Game
    {
        /* ---------------- Trao thưởng theo bảng server ---------------- */

        /// <summary>Trao một mức thưởng (custom award): kinh nghiệm JX2 quy theo cấp, danh vọng thế lực, độ cống hiến, Lôi Viêm Thạch, Hào Hiệp Lệnh, Tín Vật, Thiên Kiêu Lệnh không khóa</summary>
        void BpHdGive(BpHdAward a, string from)
        {
            var parts = new List<string>();
            void mat(string id, double n)
            {
                if (n <= 0) return; var k = Shops.MatKey(id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n;
                var look = ItemLooks.Goods(id); parts.Add(Js.Grp(n) + " " + (look?.Name ?? id));
                Emit(new LootEvent { Kind = "item", Text = look?.Name ?? id, N = n, Q = look?.Quality ?? 2 });
            }
            mat(BaPhe.LOI_VIEM, a.LoiViem); mat(VanSuc.HAO_HIEP, a.HaoHiep); mat(BaPhe.TIN_VAT, a.TinVat); mat(ThuongHai.TKL, a.Tkl);
            if (parts.Count > 0) Log($"{from}: nhận được {string.Join(", ", parts)}.", "good");
            foreach (var m in a.Missing) Log($"{from}: {m} (món này game chưa có).", "info");
            if (a.Gxd > 0) BpGxdAdd(a.Gxd);
            if (a.Dv > 0) BpAdd(a.Dv);
            if (a.Xp > 0) { double xp = WorldBoss.Xp(a.Xp, C.Lvl, C.Rebirth); GainXp(xp); Log($"{from}: nhận được {Js.Grp(xp)} kinh nghiệm.", "good"); }
            Rev++;
        }
        /// <summary>Phe (0 Đại Lý, 1 Thổ Phồn, 2 Tây Hạ) của bản đồ thế lực đang đứng; −1 khi không ở bản đồ thế lực</summary>
        public int BpHdMapCamp => BaPheHd.CampOfMap(Map?.Def?.Id);

        /* ---------------- Độ cống hiến thế lực ---------------- */

        double BpWeek => NangDong.WeekOf(Economy.DayOf(C.Epoch));
        /// <summary>Độ cống hiến tuần này (yp_clearPlayerData: sang tuần mới thì về 0)</summary>
        public double BpGxd => C.Mats[BaPheHd.K_GXD_WEEK] == BpWeek ? Math.Max(0, C.Mats[BaPheHd.K_GXD]) : 0;
        /// <summary>Cộng độ cống hiến (yp_setValue(1, n)): sang tuần mới thì tính lại từ 0</summary>
        void BpGxdAdd(double n)
        {
            if (n <= 0) return; double v = BpGxd + n; C.Mats[BaPheHd.K_GXD] = v; C.Mats[BaPheHd.K_GXD_WEEK] = BpWeek;
            Log($"Ngươi nhận được [Độ cống hiến thế lực] {Js.Grp(n)} điểm!", "good"); Rev++;
        }
        /// <summary>Tuần này đã nhận thưởng độ cống hiến chưa (TASK_FIELD_PVP_GXD_WARD, xóa mỗi tuần)</summary>
        public bool BpGxdGot => C.Mats[BaPheHd.K_GXD_GOT] == BpWeek;
        /// <summary>
        /// Vì sao chưa nhận được thưởng độ cống hiến tuần (dhf_talk_1); null là được: đang ở thế lực, đứng gần người phát thưởng ở bản đồ thế lực
        /// của mình, tuần này chưa nhận, độ cống hiến từ 900
        /// </summary>
        public string BpGxdAwardWhy()
        {
            int f = BpCamp - 1; if (f < 0) return BaPheHd.KT_OTHER;
            for (int k = 0; k < BaPheHd.MAPS.Length; k++) if (k != f && NearNpc(BaPheHd.GxId(k))) return BaPheHd.KT_OTHER;
            if (!NearNpc(BaPheHd.GxId(f))) return "Đứng gần " + BaPheHd.GX_NPC[f] + " ở " + BaPheHd.MAP_NAMES[f] + " mới nhận được.";
            if (BpGxdGot) return BaPheHd.GX_GOT;
            if (BaPheHd.GxTier(BpGxd) < 0) return BaPheHd.GX_LOW;
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Nhận thưởng tuần theo mức cao nhất đạt được (yp_aw_giveAward_18), đánh dấu đã nhận tuần này</summary>
        public bool BpGxdAward()
        {
            var why = BpGxdAwardWhy(); if (why != null) { Log(why, "bad"); return false; }
            int t = BaPheHd.GxTier(BpGxd); C.Mats[BaPheHd.K_GXD_GOT] = BpWeek;
            BpHdGive(BaPheHd.GX_AWARD[t], $"Thưởng độ cống hiến {Js.Grp(BaPheHd.GX_TIERS[t])}");
            return true;
        }

        /* ---------------- Trí Đoạt Kinh Thư ---------------- */

        /// <summary>Bản đồ đích của việc đang làm (chỉ số BaPheHd.MAPS); −1 khi chưa nhận</summary>
        public int KtTo { get { double v = C.Mats[BaPheHd.K_KT_MAP]; return v >= 1 && v <= BaPheHd.MAPS.Length ? (int)v - 1 : -1; } }
        /// <summary>Đang làm Trí Đoạt Kinh Thư (TASK_FIELD_PVP_STEAL_BOOK khác 0)</summary>
        public bool KtHeld => KtTo >= 0 && C.Mats[BaPheHd.K_KT_BOOK] > 0;
        /// <summary>Số lần hỏi nhầm của việc đang làm</summary>
        public double KtMiss => Math.Max(0, C.Mats[BaPheHd.K_KT_MISS]);
        /// <summary>Số Kim Cang Kinh đang có</summary>
        public double KtBooks => GoodsAll(BaPheHd.KIM_CANG);
        static bool KtBit(double mask, int i) => (((long)Math.Max(0, mask)) & (1L << i)) != 0;
        /// <summary>Người Truyền Đạo thứ i đã bị hỏi ở việc đang làm</summary>
        public bool KtAsked(int i) => KtBit(C.Mats[BaPheHd.K_KT_ASKED], i);
        void KtReset()
        {
            var m = C.Mats; m[BaPheHd.K_KT_MAP] = 0; m[BaPheHd.K_KT_BOOK] = 0; m[BaPheHd.K_KT_ASKED] = 0; m[BaPheHd.K_KT_MISS] = 0;
        }
        void KtDropBooks() { double n = KtBooks; if (n > 0) TakeGoods(BaPheHd.KIM_CANG, n); }
        /// <summary>Đứng gần người giao việc của thế lực mình ở bản đồ thế lực của mình (dqh_npc.lua main: khác thế lực thì chỉ chào)</summary>
        string KtGiverWhy()
        {
            int f = BpCamp - 1; if (f < 0) return BaPheHd.KT_OTHER;
            for (int k = 0; k < BaPheHd.MAPS.Length; k++) if (k != f && NearNpc(BaPheHd.KtGiverId(k))) return BaPheHd.KT_OTHER;
            if (!NearNpc(BaPheHd.KtGiverId(f))) return "Đứng gần " + BaPheHd.KT_GIVER[f] + " ở " + BaPheHd.MAP_NAMES[f] + " mới nhận, trả việc được.";
            return null;
        }
        /// <summary>Vì sao chưa nhận được Trí Đoạt Kinh Thư (dqh_talk_1_4); null là được: đang ở thế lực, đứng gần người giao việc, chưa làm việc nào, đủ 5 tinh lực</summary>
        public string KtTakeWhy()
        {
            var w = KtGiverWhy(); if (w != null) return w;
            if (KtHeld) return BaPheHd.KtAsk(KtTo);
            if (TinhLucNow < BaPheHd.KT_ENERGY) return BaPheHd.KT_NO_ENERGY;
            return null;
        }
        /// <summary>Nhận việc: trừ 5 tinh lực, chọn ba trong chín Người Truyền Đạo giữ sách (floyd_rm4n(9, 3)) và một trong hai bản đồ đích</summary>
        public bool KtTake()
        {
            var why = KtTakeWhy(); if (why != null) { Log(why, "bad"); return false; }
            int f = BpCamp - 1; TinhLucUse(BaPheHd.KT_ENERGY); KtReset();
            var pool = new List<int>(); for (int i = 1; i <= BaPheHd.KT_N; i++) pool.Add(i);
            long mask = 0; for (int k = 0; k < BaPheHd.KT_BOOKS; k++) { int j = (int)BpRng.Int(0, pool.Count - 1); mask |= 1L << pool[j]; pool.RemoveAt(j); }
            var tg = BaPheHd.KtTargets(f); int to = tg[(int)BpRng.Int(0, tg.Length - 1)];
            C.Mats[BaPheHd.K_KT_BOOK] = mask; C.Mats[BaPheHd.K_KT_MAP] = to + 1;
            Log($"{BaPheHd.KT_GIVER[f]}: {BaPheHd.KtGo(f, to)}", "quest"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Vì sao chưa trả được việc (dqh_talk_1: đủ 3 Kim Cang Kinh); null là được</summary>
        public string KtClaimWhy()
        {
            var w = KtGiverWhy(); if (w != null) return w;
            if (!KtHeld) return "Chưa nhận nhiệm vụ [Trí đoạt kinh thư].";
            if (KtBooks < BaPheHd.KT_BOOKS) return BaPheHd.KT_NOT_DONE;
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Trả việc: thu hết Kim Cang Kinh, thưởng theo số lần hỏi nhầm (StealingBooks_a…g), xóa việc</summary>
        public bool KtClaim()
        {
            var why = KtClaimWhy(); if (why != null) { Log(why, "bad"); return false; }
            int f = BpCamp - 1; var a = BaPheHd.KtAward(KtMiss);
            KtDropBooks(); KtReset();
            Log($"{BaPheHd.KT_GIVER[f]}: {BaPheHd.KT_THANKS}", "good");
            BpHdGive(a, "Trí Đoạt Kinh Thư"); Emit(new QuestEvent()); return true;
        }
        /// <summary>Vì sao chưa hủy được việc (dqh_talk_1_1); null là được</summary>
        public string KtCancelWhy() { var w = KtGiverWhy(); if (w != null) return w; return KtHeld ? null : "Chưa nhận nhiệm vụ [Trí đoạt kinh thư]."; }
        /// <summary>Hủy việc: xóa việc và Kim Cang Kinh đang có, không trả tinh lực</summary>
        public bool KtCancel()
        {
            var why = KtCancelWhy(); if (why != null) { Log(why, "bad"); return false; }
            KtReset(); KtDropBooks(); Log(BaPheHd.KT_CANCELED, "info"); Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>
        /// Vì sao chưa bỏ qua được (dqh_talk_1_3_1, chỉ khi chưa nhận việc); null là được: 3 Thiên Kiêu Lệnh, 5 tinh lực. Server còn đòi thẻ tháng mà game
        /// không có [Đ]
        /// </summary>
        public string KtSkipWhy()
        {
            var w = KtGiverWhy(); if (w != null) return w;
            if (KtHeld) return BaPheHd.KtAsk(KtTo);
            if (TklHave() < BaPheHd.KT_SKIP_TKL) return $"Số lượng Thiên Kiêu Lệnh trong túi không đủ {Js.Grp(BaPheHd.KT_SKIP_TKL)} cái";
            if (TinhLucNow < BaPheHd.KT_ENERGY) return BaPheHd.KT_NO_ENERGY;
            if (Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>Bỏ qua: trừ 3 Thiên Kiêu Lệnh, 5 tinh lực, nhận thưởng như hỏi nhầm 2 lần (StealingBooks_c)</summary>
        public bool KtSkip()
        {
            var why = KtSkipWhy(); if (why != null) { Log(why, "bad"); return false; }
            int f = BpCamp - 1; TklPay(BaPheHd.KT_SKIP_TKL); TinhLucUse(BaPheHd.KT_ENERGY);
            Log($"{BaPheHd.KT_GIVER[f]}: {BaPheHd.KT_THANKS}", "good");
            BpHdGive(BaPheHd.KtAward(BaPheHd.KT_SKIP_MISS), "Trí Đoạt Kinh Thư"); return true;
        }

        /// <summary>
        /// Lời Người Truyền Đạo khi mở hộp thoại (cdz_npc.lua main, chỉ đọc): chưa vào thế lực hay không làm việc ở bản đồ này thì câu chào; đứng ở
        /// bản đồ thế lực của mình thì nhắc sang phe địch; đủ 3 quyển, đã hỏi người này thì báo; null là hỏi được (nút Đoạt kinh thư)
        /// </summary>
        public string KtTdSay(string npcId)
        {
            var (f, i) = BaPheHd.TdOf(npcId); if (f < 0) return null;
            int camp = BpCamp - 1;
            if (camp < 0) return BaPheHd.KT_TD_HI[f];
            if (camp == f) return BaPheHd.KT_TD_OWN;
            if (!KtHeld || KtTo != f) return BaPheHd.KT_TD_HI[f];
            if (KtBooks >= BaPheHd.KT_BOOKS) return BaPheHd.KT_TD_FULL;
            if (KtAsked(i)) return BaPheHd.KT_TD_EMPTY;
            return null;
        }
        /// <summary>Vì sao chưa hỏi được Người Truyền Đạo npcId; null là được: đứng gần, lời mở hộp thoại cho phép (KtTdSay null)</summary>
        public string KtStealWhy(string npcId)
        {
            var (f, i) = BaPheHd.TdOf(npcId); if (f < 0) return "Không phải Người Truyền Đạo.";
            if (!NearNpc(npcId)) return "Đứng gần Người Truyền Đạo mới hỏi được.";
            var s = KtTdSay(npcId); if (s != null) return s;
            if (KtBooks <= 0 && KtBit(C.Mats[BaPheHd.K_KT_BOOK], i) && Chars.BagFull(C)) return "Hành trang đã đầy.";
            return null;
        }
        /// <summary>
        /// Hỏi Người Truyền Đạo npcId: người giữ sách trao 1 Kim Cang Kinh (1% thêm Kim Lăng Tửu); người không giữ sách gợi ý số sách của những người
        /// kề bên, người chơi mất nửa sinh lực đang có, hai quân sĩ của thế lực đó hiện ra đánh 5 phút, tính một lần hỏi nhầm. Trả lời của NPC; null khi không hỏi được
        /// </summary>
        public string KtSteal(string npcId)
        {
            var why = KtStealWhy(npcId); if (why != null) { Log(why, "bad"); return null; }
            var (f, i) = BaPheHd.TdOf(npcId); var m = C.Mats; double books = m[BaPheHd.K_KT_BOOK];
            m[BaPheHd.K_KT_ASKED] = (double)((long)Math.Max(0, m[BaPheHd.K_KT_ASKED]) | (1L << i));
            string say;
            if (KtBit(books, i))
            {
                var k = Shops.MatKey(BaPheHd.KIM_CANG, true); m[k] = Math.Max(0, m[k]) + 1;
                Emit(new LootEvent { Kind = "item", Text = ItemLooks.Goods(BaPheHd.KIM_CANG)?.Name, N = 1, Q = 2 });
                Log($"Nhận được Kim Cang Kinh ({Js.Grp(KtBooks)}/{Js.Grp(BaPheHd.KT_BOOKS)}).", "quest");
                if (BpRng.Chance(BaPheHd.KT_KLT_P)) Log("Trí Đoạt Kinh Thư: Kim Lăng Tửu (món này game chưa có).", "info");
                if (KtBooks >= BaPheHd.KT_BOOKS) Log($"Đã đủ: về gặp {BaPheHd.KT_GIVER[BpCamp - 1]} ở {BaPheHd.MAP_NAMES[BpCamp - 1]} trả việc.", "quest");
                say = BaPheHd.KT_TD_GIVE[f];
            }
            else
            {
                var near = BaPheHd.KtNear(i); int n = 0; var names = new List<string>();
                foreach (int j in near) { if (KtBit(books, j)) n++; names.Add(BaPheHd.KT_ORD[j - 1]); }
                m[BaPheHd.K_KT_MISS] = KtMiss + 1;
                var p = Player; p.Hp = Math.Max(1, Math.Floor(p.Hp / 2));
                KtGuards(f);
                say = BaPheHd.KtTdHint(string.Join(", ", names), n);
                Log(say, "bad");
            }
            Emit(new QuestEvent()); Rev++; return say;
        }

        /// <summary>Quân sĩ đang đứng do hỏi nhầm: id quái và giờ (C.Clock) biến mất</summary>
        readonly List<(double Id, double Until)> ktGuards = new List<(double, double)>();
        /// <summary>Hai quân sĩ của thế lực f hiện ra quanh người chơi (CreateNpc tại chỗ người chơi), chỉ số tuyệt đối của npcs.txt, đứng 5 phút</summary>
        void KtGuards(int f)
        {
            var p = Player;
            for (int k = 0; k < BaPheHd.KT_GUARDS; k++)
            {
                var at = PathFind.NearestFree(Map, new Pt(p.X + (k == 0 ? 0.8 : -0.8), p.Y + 0.4)) ?? new Pt(p.X, p.Y);
                var g = MkMob(BaPheHd.KT_GUARD[f], BaPheHd.KT_GUARD_LVL, at.X, at.Y, false, false);
                var st = g.St;
                st.HpMax = BaPheHd.KT_GUARD_HP; st.PatkMin = st.MatkMin = BaPheHd.KT_GUARD_MIN; st.PatkMax = st.MatkMax = BaPheHd.KT_GUARD_MAX; st.Patk = st.Matk = (BaPheHd.KT_GUARD_MIN + BaPheHd.KT_GUARD_MAX) / 2;
                st.Pdef = st.Mdef = BaPheHd.KT_GUARD_DEF; st.PdefP = st.MdefP = BaPheHd.KT_GUARD_DEF_P; st.AccR = BaPheHd.KT_GUARD_ACC; st.DodgeR = BaPheHd.KT_GUARD_DODGE;
                g.Hp = st.HpMax; if (!Dead) Aggro(g, p);
                ktGuards.Add((g.Id, C.Clock + BaPheHd.KT_GUARD_LIFE));
            }
        }
        /// <summary>Mỗi nhịp khi có quân sĩ: bỏ con hết 5 phút (SetNpcLifeTime), bỏ id của con đã gục hay đã mất theo bản đồ</summary>
        void TickKt()
        {
            for (int k = ktGuards.Count - 1; k >= 0; k--)
            {
                var (id, until) = ktGuards[k]; var g = Mobs.Find(x => x.Id == id);
                if (g == null || g.Hp <= 0) { ktGuards.RemoveAt(k); continue; }
                if (C.Clock >= until) { Mobs.Remove(g); if (Order != null && Order.Target == id) Order = null; ktGuards.RemoveAt(k); Rev++; }
            }
        }
        /// <summary>Hạ một quái (BpKill): quân sĩ Trí Đoạt Kinh Thư cho kinh nghiệm của mẫu (200.000 số JX2, quy theo cấp)</summary>
        void KtKill(Actor m)
        {
            if (ktGuards.Count == 0 || m?.Def == null) return;
            foreach (var g in BaPheHd.KT_GUARD) if (m.Def == g) { GainXp(WorldBoss.Xp(BaPheHd.KT_GUARD_XP, C.Lvl, C.Rebirth)); return; }
        }
        /// <summary>Dòng tiến độ (bảng theo dõi, hộp thoại)</summary>
        public string KtProgress() => KtHeld ? $"Kim Cang Kinh {Js.Grp(Math.Min(KtBooks, BaPheHd.KT_BOOKS))}/{Js.Grp(BaPheHd.KT_BOOKS)} ở {BaPheHd.MAP_NAMES[KtTo]}, hỏi nhầm {Js.Grp(KtMiss)} lần" : "";

        /* ---------------- Quân Đoàn ---------------- */

        /// <summary>Bật Quân Đoàn (Runtime/App bật; sim, test để tắt như boss Lan Hoa)</summary>
        public bool QdOn;
        /// <summary>Quân Đoàn của ngày (không lưu): null khi ngoài khung hay đã xong từ trước</summary>
        public QdState Qd;
        /// <summary>Giây còn lại khi Quân Đoàn còn đứng (0 khi không có)</summary>
        public double QdLeft => Qd == null || Qd.Status != "live" ? 0 : Math.Max(0, (Qd.End - C.Epoch) / 1000);
        /// <summary>Quân Đoàn có thân được không: người chơi có mặt ở bản đồ của nó, không ở phó bản, chiến trường, lôi đài, Thử võ công, không vắng mặt</summary>
        bool QdHere => Qd != null && !Away && Testing == null && Duel == null && Dungeon == null && Bf == null && Map.Def.Id == BaPheHd.MAPS[Qd.F];
        Actor QdBody(double id) { if (id == 0) return null; foreach (var m in Mobs) if (m.Id == id) return m; return null; }
        /// <summary>Chỗ Quân Đoàn đứng (chủ tướng còn sống, không thì chỗ ra) cho nút Tới nơi</summary>
        public Pt QdSpot()
        {
            if (Qd == null) return null; var b = QdBody(Qd.LeadId); if (b != null && b.Hp > 0) return new Pt(b.X, b.Y);
            return new Pt(BaPheHd.QD_POS[Qd.F * 2], BaPheHd.QD_POS[Qd.F * 2 + 1]);
        }

        /// <summary>
        /// Mỗi nhịp khi QdOn: mở Quân Đoàn đúng 21:15 ở bản đồ rút của ngày (callArmy), giữ thân chủ tướng và hai phó tướng theo bản đồ người chơi đứng
        /// (máu còn lại giữ khi rời bản đồ), tan sau 15 phút (onNpcRemove)
        /// </summary>
        void TickQd()
        {
            var c = C; double day = Economy.DayOf(c.Epoch);
            if (Qd != null && Qd.Day != day) { QdHideAll(); Qd = null; Rev++; }
            if (Qd == null)
            {
                double s = BaPheHd.QdStart(day);
                if (c.Epoch < s || c.Epoch >= BaPheHd.QdEnd(day) || c.Mats[BaPheHd.K_QD_DONE] == day || c.Epoch >= s + BaPheHd.QD_LIFE * 1000) return;
                int f = BaPheHd.QdCampOf(day);
                Qd = new QdState { Day = day, F = f, Start = s, End = s + BaPheHd.QD_LIFE * 1000 };
                if (!Away && BpCamp > 0) Log(BaPheHd.QD_SAY_COME[f], "ht");
                Rev++;
            }
            var q = Qd; if (q.Status != "live") return;
            if (c.Epoch >= q.End) { QdGone(); return; }
            bool here = QdHere;
            var lead = QdBody(q.LeadId);
            if (q.LeadId != 0 && lead == null) { q.LeadId = 0; for (int k = 0; k < 2; k++) q.AideIds[k] = 0; }   // đổi bản đồ: Mobs đã dựng lại
            if (!here) { if (lead != null) QdHideAll(); return; }
            if (lead == null) { QdSpawn(); return; }
            if (lead.Hp > 0) q.LeadHp = lead.Hp;
            for (int k = 0; k < 2; k++) { var a = QdBody(q.AideIds[k]); if (a != null && a.Hp > 0) q.AideHp[k] = a.Hp; }
        }
        /// <summary>Dựng chủ tướng và phó tướng còn sống ở chỗ ra với chỉ số tuyệt đối của npcs.txt, máu còn lại của ngày</summary>
        void QdSpawn()
        {
            var q = Qd; double x = BaPheHd.QD_POS[q.F * 2], y = BaPheHd.QD_POS[q.F * 2 + 1];
            Actor mk(MobDef d, double hp, double max, double min, double maxA, double acc, double dodge, double pdef, double pdefP, double mdef, double mdefP, double dx)
            {
                var at = PathFind.NearestFree(Map, new Pt(x + dx, y)) ?? new Pt(x, y);
                var m = MkMob(d, BaPheHd.QD_LVL, at.X, at.Y, false, false); var st = m.St;
                st.HpMax = max; st.PatkMin = st.MatkMin = min; st.PatkMax = st.MatkMax = maxA; st.Patk = st.Matk = (min + maxA) / 2;
                st.Pdef = pdef; st.PdefP = pdefP; st.Mdef = mdef; st.MdefP = mdefP; st.AccR = acc; st.DodgeR = dodge;
                m.Hp = Math.Max(1, Math.Min(hp, max)); return m;
            }
            q.LeadId = mk(BaPheHd.QD_LEAD[q.F], q.LeadHp, BaPheHd.QD_HP, BaPheHd.QD_ATK_MIN, BaPheHd.QD_ATK_MAX, BaPheHd.QD_ACC, BaPheHd.QD_DODGE,
                BaPheHd.QD_PDEF, BaPheHd.QD_PDEF_P, BaPheHd.QD_MDEF, BaPheHd.QD_MDEF_P, 0).Id;
            for (int k = 0; k < 2; k++)
            {
                if (q.AideHp[k] <= 0) { q.AideIds[k] = 0; continue; }
                q.AideIds[k] = mk(BaPheHd.QD_AIDE[q.F], q.AideHp[k], BaPheHd.QD_AIDE_HP, BaPheHd.QD_AIDE_MIN, BaPheHd.QD_AIDE_MAX, BaPheHd.QD_AIDE_ACC, BaPheHd.QD_AIDE_DODGE,
                    BaPheHd.QD_AIDE_DEF, BaPheHd.QD_AIDE_DEF_P, BaPheHd.QD_AIDE_DEF, BaPheHd.QD_AIDE_DEF_P, k == 0 ? BaPheHd.QD_AIDE_OFF : -BaPheHd.QD_AIDE_OFF).Id;
            }
            Rev++;
        }
        /// <summary>Bỏ thân chủ tướng, phó tướng khỏi bản đồ (giữ máu); lệnh đánh đang nhắm chúng thì thôi</summary>
        void QdHideAll()
        {
            var q = Qd; if (q == null) return;
            void hide(double id) { var b = QdBody(id); if (b == null) return; Mobs.Remove(b); if (Order != null && Order.Target == id) Order = null; }
            hide(q.LeadId); q.LeadId = 0;
            for (int k = 0; k < 2; k++) { hide(q.AideIds[k]); q.AideIds[k] = 0; }
            Rev++;
        }
        /// <summary>Người chơi là phe mấy so với Quân Đoàn: 1 cùng thế lực của bản đồ, −1 thế lực khác, 0 chưa vào thế lực</summary>
        int QdSide => BpCamp == 0 ? 0 : BpCamp == Qd.F + 1 ? 1 : -1;
        /// <summary>Nhặt một túi (stageFight:onTalk): mỗi ngày một túi (TASK_FIELD_PVP_PICKBOX), thế lực bị cấm nhặt thì thôi</summary>
        void QdPack(bool foePack)
        {
            var c = C; double day = Economy.DayOf(c.Epoch); if (c.Mats[BaPheHd.K_QD_PICK] == day) return;
            // Túi của chủ tướng bị hạ: thế lực của bản đồ không nhặt được; quà tặng khi tan: hai thế lực kia không nhặt được
            if (foePack ? QdSide == 1 : QdSide == -1) return;
            c.Mats[BaPheHd.K_QD_PICK] = day;
            BpHdGive(BaPheHd.QD_PACK, foePack ? BaPheHd.QD_PACK_FOE[Qd.F] : BaPheHd.QD_PACK_OWN[Qd.F]);
        }
        /// <summary>
        /// Chủ tướng gục (stageFight:onNpcDeath): người chơi thuộc hai thế lực kia nhận thưởng npc_legion_disappear; túi của chủ tướng rơi tại chỗ, người
        /// chơi không thuộc thế lực của bản đồ nhặt một túi [Đ: túi tự vào hành trang người có mặt thay vì nhặt một trong mười túi nằm 5 phút]
        /// </summary>
        void QdLeadDie()
        {
            var q = Qd; q.Status = "dead"; q.LeadHp = 0; C.Mats[BaPheHd.K_QD_DONE] = q.Day;
            Log(BaPheHd.QdSayKilled(q.F), "ht");
            if (QdSide == -1) BpHdGive(BaPheHd.QD_AWARD, "Quân Đoàn");
            QdPack(true); Emit(new QuestEvent()); Rev++;
        }
        /// <summary>
        /// Hết 15 phút mà chủ tướng chưa gục (onNpcRemove): người chơi thuộc thế lực của bản đồ đang có mặt ở bản đồ nhận thưởng và một túi quà tặng
        /// </summary>
        void QdGone()
        {
            var q = Qd; bool here = QdHere; q.Status = "gone"; C.Mats[BaPheHd.K_QD_DONE] = q.Day; QdHideAll();
            if (here && BpCamp > 0) Log(BaPheHd.QdSayGone(q.F), "ht");
            if (here && QdSide == 1) { BpHdGive(BaPheHd.QD_AWARD, "Quân Đoàn"); QdPack(false); }
            Emit(new QuestEvent()); Rev++;
        }
        /// <summary>Hạ một quái (BpKill): chủ tướng, phó tướng Quân Đoàn cho kinh nghiệm của mẫu (số JX2 quy theo cấp); chủ tướng gục thì chia thưởng</summary>
        void QdKill(Actor m)
        {
            var q = Qd; if (q == null || q.Status != "live" || m == null) return;
            if (m.Id == q.LeadId) { GainXp(WorldBoss.Xp(BaPheHd.QD_KILL_XP, C.Lvl, C.Rebirth)); QdLeadDie(); return; }
            for (int k = 0; k < 2; k++) if (m.Id == q.AideIds[k]) { q.AideHp[k] = 0; GainXp(WorldBoss.Xp(BaPheHd.QD_AIDE_XP, C.Lvl, C.Rebirth)); }
        }

        /* ---------------- Tách trang bị Linh Đồ ---------------- */

        /// <summary>
        /// Vì sao chưa tách được món it (equip_recycle.txt nhóm 1 tới 5); null là được: món Linh Đồ nằm trong hành trang (món đang mặc thì tháo ra trước),
        /// đứng gần Chủ tiệm vũ khí, hành trang có chỗ cho Linh Thiết
        /// </summary>
        public string LdRecycleWhy(Item it)
        {
            if (!BaPheHd.LdOk(it)) return "Chỉ tách được trang bị Linh Đồ.";
            if (!C.Bag.Contains(it)) return Items.ItemName(it) + " đang mặc hay không ở trong hành trang, tháo ra rồi mới tách được.";
            if (!Near(VanSuc.RECYCLE_ROLE)) return "Phải đứng gần Chủ tiệm vũ khí.";
            return null;
        }
        /// <summary>Tách món Linh Đồ: món bị tiêu hủy, nhận 1 Linh Thiết không khóa; không tốn tiền, không hỏi lại (NeedCfm 0)</summary>
        public bool LdRecycle(Item it)
        {
            var why = LdRecycleWhy(it); if (why != null) { Log(why, "bad"); return false; }
            string name = Items.ItemName(it); C.Bag.Remove(it);
            var k = Shops.MatKey(BaPhe.LINH_THIET, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + BaPheHd.LD_BACK;
            var look = ItemLooks.Goods(BaPhe.LINH_THIET);
            Emit(new LootEvent { Kind = "item", Text = look?.Name, N = BaPheHd.LD_BACK, Q = look?.Quality ?? 2 });
            Log($"{name} đã bị tách: nhận được {Js.Grp(BaPheHd.LD_BACK)} {look?.Name}.", "good"); Rev++; return true;
        }
    }
}
