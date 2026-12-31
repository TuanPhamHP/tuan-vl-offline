// Truy nã sát thủ ở Bộ đầu, Sát Thủ Lệnh ở Trác Thiên Hành, Tàng Bảo Đồ, Pháo hoa đưa tin, Mảnh mật tịch thất lạc, Mặt nạ Sát Thủ Đường ở Đặc sứ
// Võ Lâm (Data/SatThu.cs; docs/thiet-ke/mat-that-sat-thu.md). Tiến độ việc nằm trong c.Mats (không đổi cấu trúc Char); sát thủ, đồng hành, yêu
// quái kho báu, sát thủ đầu mục là quái dựng theo mẫu server (StSpawn), chỉ có mặt khi người chơi ở đúng map, không rơi đồ thường của quái,
// thưởng theo script. RNG riêng (StRngX) để không lệch chuỗi chiến đấu.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng stRng;
        Rng StRngX => stRng ?? (stRng = new Rng(0x5a77 + nid));
        /// <summary>Quái dựng theo mẫu server của mật thất, Sát Thủ Đường, sát thủ: gục thì không có kinh nghiệm, đồ rơi thường (thưởng theo script)</summary>
        readonly HashSet<double> stMobs = new HashSet<double>();
        /// <summary>Quái có hạn sống ngoài phó bản (đồng hành báo thù, yêu quái kho báu, sát thủ đầu mục): id → mốc đồng hồ c.Clock hết hạn; loại</summary>
        readonly Dictionary<double, double> stLife = new Dictionary<double, double>();
        readonly Dictionary<double, string> stKind = new Dictionary<double, string>();
        /// <summary>Sát thủ truy nã đang đứng trên map (0 là chưa dựng hay đã đổi map)</summary>
        double stKillerId;
        /// <summary>Map lúc ghi các bảng trên: đổi map là Mobs dựng lại từ đầu, bảng cũ bỏ hết (StSync)</summary>
        object stMapRef;
        void StSync() { if (ReferenceEquals(stMapRef, Map)) return; stMapRef = Map; stMobs.Clear(); stLife.Clear(); stKind.Clear(); stKillerId = 0; }

        /// <summary>Quái này do StSpawn dựng (gục thì Combat gọi StMobDie thay KillMob)</summary>
        bool IsSt(Actor a) => a != null && stMobs.Contains(a.Id);
        /// <summary>Gục: chỉ đổ xác, kinh nghiệm và đồ theo script ở nhịp sau (TickSatThu, TickMt, TickStd)</summary>
        void StMobDie(Actor m)
        {
            m.State = "dead"; m.StateT = 0; m.Buffs = new List<Buff>(); m.Path = new List<Pt>();
            Emit(new KillEvent { Mob = m.Def.Id, Name = m.Name, Boss = m.Def.Boss == true, X = m.X, Y = m.Y, Xp = 0, Lvl = m.Lvl });
        }

        /* ---------------- Truy nã sát thủ (Bộ đầu) ---------------- */

        public double StState => C.Mats[SatThu.K_ST];
        /// <summary>Giây còn lại để hạ sát thủ đang truy (0 khi không truy)</summary>
        public double StLeft => StState == 1 ? Math.Max(0, SatThu.LIMIT - (C.Epoch - C.Mats[SatThu.K_AT]) / 1000) : 0;
        public StPos StPosNow => StState >= 1 ? SatThu.KillerPos((int)C.Mats[SatThu.K_POS]) : null;
        /// <summary>Mẫu (Def.Id) của sát thủ truy nã đang đứng trên map, để auto chỉ nhắm hắn; null khi chưa dựng</summary>
        public string StKillerMob => stKillerId != 0 ? MobAlive(stKillerId)?.Def.Id : null;
        public string StKillerName => SatThu.KillerName((int)C.Mats[SatThu.K_SUR], (int)C.Mats[SatThu.K_FIR]);
        /// <summary>Lý do Bộ đầu chưa giao việc truy nã sát thủ; null là giao được: đứng gần Bộ đầu, cấp 20, thứ Hai tới thứ Năm 20 tới 24 giờ, chưa có việc, đã qua 5 phút kể từ lần nhận trước</summary>
        public string StWhy() => !Near("bounty") ? "Phải đứng gần Bộ đầu." : StOfferWhy();
        /// <summary>Như StWhy nhưng không xét chỗ đứng: nút tự làm truy nã sát thủ của auto (Bot.MatThat.cs) hỏi trước khi về Bộ đầu; null là tới Bộ đầu thì nhận được</summary>
        public string StOfferWhy()
        {
            var c = C;
            if (StState >= 1) return "Các hạ đang truy nã " + StKillerName + ", hạ xong hãy quay lại.";
            if (c.Lvl < SatThu.LVL_MIN) return $"Kinh nghiệm các hạ còn kém, đạt cấp {Js.Grp(SatThu.LVL_MIN)} hãy đến tìm ta.";
            if (!SatThu.KillerOpen(c.Epoch)) return SatThu.SAY_CLOSED;
            double cd = SatThu.COOLDOWN - (c.Epoch - c.Mats[SatThu.K_AT]) / 1000;
            if (c.Mats[SatThu.K_AT] > 0 && cd > 0) return $"Đừng nôn nóng, còn {Js.Grp(Math.Ceiling(cd / 60))} phút mới nhận được việc kế tiếp.";
            return null;
        }
        /// <summary>Nhận việc truy nã sát thủ (Task_Confirm): mẫu theo khu cấp, chỗ theo killer_pos.txt (khu cấp không quá của người chơi), tên ngẫu nhiên</summary>
        public bool StAccept()
        {
            if (StWhy() != null) return false;
            var c = C; var r = StRngX; int area = SatThu.Area(c.Lvl);
            var modes = MatThatGen.KILLER.TryGetValue(area, out var mm) ? mm : MatThatGen.KILLER[10];
            var cand = new List<StPos>(); foreach (var p in MatThatGen.KILLER_POS) if (p.Lvl <= Math.Min(area, 70) && World.MAP.Has(p.Map)) cand.Add(p);
            if (cand.Count == 0) return false;
            var pos = cand[(int)r.Int(0, cand.Count - 1)];
            c.Mats[SatThu.K_ST] = 1; c.Mats[SatThu.K_POS] = pos.Id; c.Mats[SatThu.K_AREA] = area; c.Mats[SatThu.K_MODE] = r.Int(0, modes.Length - 1);
            c.Mats[SatThu.K_SUR] = r.Int(0, MatThatGen.SURNAME.Length - 1); c.Mats[SatThu.K_FIR] = r.Int(0, MatThatGen.FIRSTNAME.Length - 1);
            c.Mats[SatThu.K_AT] = c.Epoch; c.Mats[SatThu.K_LVL] = c.Lvl; stKillerId = 0;
            Log($"Bộ đầu: theo tin thám báo, {StKillerName} gần đây hay xuất hiện tại {pos.MapName} ({pos.Mx}/{pos.My}). Hãy đi diệt trừ hắn trong 30 phút.", "quest");
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Trả việc ở Bộ đầu (Task_Finish): kinh nghiệm, tiền, danh vọng</summary>
        public bool StTurnIn()
        {
            if (StState != 2 || !Near("bounty")) return false;
            var c = C; double lv = Math.Max(1, c.Mats[SatThu.K_LVL]);
            double xp = MatThat.Xp(SatThu.PayXp(lv), c.Lvl, c.Rebirth); RewardXp(xp);
            double money = Js.Round(SatThu.PayMoney(lv) * HanhCuoc.JX); c.Money += money;
            double fame = StRngX.Int((int)SatThu.FAME_MIN, (int)SatThu.FAME_MAX); GainFame(fame);
            c.Mats[SatThu.K_ST] = 0; c.Mats[SatThu.K_DONE] = c.Mats[SatThu.K_DONE] + 1;
            Log($"Bộ đầu: thay mặt quan phủ cám ơn các hạ. Nhận {Js.Grp(xp)} kinh nghiệm, {Economy.Money(money)}, {Js.Grp(fame)} danh vọng.", "good");
            Emit(new QuestEvent()); Rev++; return true;
        }
        /// <summary>Bỏ việc (Task_CancelConfirm): bỏ sát thủ, 5 phút sau mới nhận lại (danh vọng của game chỉ tăng nên không trừ [Đ])</summary>
        public bool StCancel()
        {
            if (StState < 1) return false;
            C.Mats[SatThu.K_ST] = 0; StRemove(stKillerId); stKillerId = 0;
            Log("Bộ đầu: Hừ! Đồ vô dụng!", "bad"); Emit(new QuestEvent()); Rev++; return true;
        }
        void StRemove(double id) { if (id == 0) return; Mobs.RemoveAll(m => m.Id == id); stMobs.Remove(id); stLife.Remove(id); stKind.Remove(id); }

        /// <summary>Đích của việc truy nã cho auto và nút Tới nơi: map và ô của sát thủ; null khi không truy</summary>
        public (string Map, Pt At)? StGoal()
        {
            if (StState != 1) return null; var p = StPosNow; if (p == null) return null;
            var k = stKillerId != 0 ? MobAlive(stKillerId) : null;
            return (p.Map, k != null ? new Pt(k.X, k.Y) : new Pt(p.X, p.Y));
        }

        /// <summary>Nhịp ngoài phó bản: hết hạn việc truy nã, dựng sát thủ khi tới đúng map, đếm sát thủ, đồng hành, yêu quái, đầu mục gục; quái hết hạn sống</summary>
        void TickSatThu(double dt)
        {
            var c = C; StSync();
            if (StState == 1)
            {
                if (StLeft <= 0)
                {
                    c.Mats[SatThu.K_ST] = 0; StRemove(stKillerId); stKillerId = 0;
                    Log("Bạn chưa hoàn thành nhiệm vụ trong thời gian quy định, nhiệm vụ truy nã sát thủ thất bại.", "bad"); Emit(new QuestEvent()); Rev++;
                }
                else
                {
                    var p = StPosNow;
                    if (p != null && p.Map == Map.Def.Id && stKillerId == 0 && Dungeon == null && !Away)
                    {
                        var modes = MatThatGen.KILLER.TryGetValue((int)c.Mats[SatThu.K_AREA], out var mm) ? mm : MatThatGen.KILLER[10];
                        string key = modes[Math.Min(modes.Length - 1, (int)c.Mats[SatThu.K_MODE])];
                        var m = StSpawn(null, key, p.X, p.Y, StKillerName); m.Def = StPassive(m.Def); stMobs.Add(m.Id); stKillerId = m.Id;
                    }
                }
            }
            if (stMobs.Count == 0) return;
            for (int i = 0, n = Mobs.Count; i < n; i++)
            {
                var m = Mobs[i]; if (m.Hp > 0 || !stMobs.Contains(m.Id) || (Dungeon != null && Dungeon.Mine.Contains(m.Id))) continue;
                stMobs.Remove(m.Id); stKind.TryGetValue(m.Id, out var kind); stLife.Remove(m.Id); stKind.Remove(m.Id);
                if (m.Id == stKillerId) { stKillerId = 0; StKillerDown(m); }
                else if (kind == "par") { if (StRngX.Chance(SatThu.PAR_LENH_P)) StGive(SatThu.LENH, 1, m.Name + " rơi"); }
                else if (kind == "tbd") StTreasureMobDown(m);
                else if (kind == "top") { Log("Đã hạ " + m.Name + ".", "good"); if (StRngX.Chance(SatThu.TOP_STONE_P)) StStone(); }
            }
            if (stLife.Count > 0)
            {
                List<double> gone = null;
                foreach (var kv in stLife) if (kv.Value <= c.Clock || MobAlive(kv.Key) == null) (gone ??= new List<double>()).Add(kv.Key);
                if (gone != null) foreach (var id in gone) StRemove(id);
            }
        }
        /// <summary>Bản bị động của mẫu (không chủ động đánh, bị đánh thì đánh lại): sát thủ truy nã đứng chờ như NPC trò chuyện của server</summary>
        MobDef StPassive(MobDef d) => new MobDef { Id = d.Id + "_bd", Name = d.Name, Look = d.Look, Hp = d.Hp, Atk = d.Atk, Spd = d.Spd, Range = d.Range, AtkCd = d.AtkCd, Xp = 0, Aggro = 0, Elem = d.Elem, Boss = d.Boss, EleAtk = d.EleAtk, EleDef = d.EleDef, CritPt = d.CritPt, CritDmg = d.CritDmg, AntiCrit = d.AntiCrit, AntiCritD = d.AntiCritD, PhaDich = d.PhaDich, VoCu = d.VoCu, Recover = d.Recover, FastRec = d.FastRec };

        /// <summary>Hạ sát thủ truy nã (killer_fight.lua): kinh nghiệm cấp² × 12, việc chờ trả; 30% có chuyện: 80% đồng hành báo thù, 20% Sát Thủ Lệnh</summary>
        void StKillerDown(Actor m)
        {
            var c = C; c.Mats[SatThu.K_ST] = 2;
            double xp = MatThat.Xp(SatThu.KillXp(c.Lvl), c.Lvl, c.Rebirth); GainXp(xp);
            Log($"Đã hạ {m.Name}, nhận {Js.Grp(xp)} kinh nghiệm. Nhiệm vụ hoàn thành, xin đến gặp Bộ đầu lãnh thưởng.", "quest");
            var r = StRngX;
            if (r.Chance(SatThu.STONE_P)) StStone();
            if (r.Chance(SatThu.EVENT_P))
            {
                if (r.Chance(SatThu.PAR_P))
                {
                    Log(m.Name + ": Đồng hành của ta sẽ không tha cho ngươi!", "bad");
                    var modes = MatThatGen.KILLER_PAR.TryGetValue((int)c.Mats[SatThu.K_AREA], out var mm) ? mm : MatThatGen.KILLER_PAR[10];
                    int n = (int)r.Int(SatThu.PAR_MIN, SatThu.PAR_MAX);
                    for (int i = 0; i < n; i++) StTimed(modes[0], m.X + r.Range(-1.5, 1.5), m.Y + r.Range(-1.5, 1.5), m.Name + " đồng hành", "par", SatThu.PAR_LIFE);
                }
                else { Log(m.Name + ": Ta có làm ma cũng sẽ không tha cho ngươi.", "info"); StGive(SatThu.LENH, 1, "Đánh bại " + m.Name + ", lấy được"); }
            }
            Emit(new QuestEvent()); Rev++;
        }
        /// <summary>Một lượt Linh thạch (Khảm) cấp ngẫu nhiên theo cấp người chơi vào Tụ Linh Đỉnh (Game.BatQuai.cs); trên cấp 100 không có</summary>
        void StStone()
        {
            var (lo, hi) = SatThu.LsRange(C.Lvl); if (lo <= 0) return;
            int lv = (int)StRngX.Int(lo, hi); BqAddLuot(lv, 1);
            Log($"Bạn nhận được 1 viên cấp {lv} Linh thạch (Khảm), đã cho vào Tụ Linh Đỉnh.", "good"); Rev++;
        }
        Actor StTimed(string key, double x, double y, string name, string kind, double life)
        {
            var m = StSpawn(null, key, x, y, name); stMobs.Add(m.Id); stLife[m.Id] = C.Clock + life; stKind[m.Id] = kind; return m;
        }
        /// <summary>Cộng n món hàng id (không khóa), báo nhật ký "from n tên"</summary>
        void StGive(string id, double n, string from)
        {
            var k = Shops.MatKey(id, false); C.Mats[k] = Math.Max(0, C.Mats[k]) + n; var look = ItemLooks.Goods(id);
            Emit(new LootEvent { Kind = "item", Text = look?.Name ?? id, N = n, Q = look?.Quality ?? 2 }); Log($"{from} {Js.Grp(n)} {look?.Name ?? id}.", "good"); Rev++;
        }

        /* ---------------- Trác Thiên Hành: giải Sát Thủ Lệnh ---------------- */

        public string StLenhWhy()
        {
            if (!Near(ChanVoData.ROLE)) return "Phải đứng gần Trác Thiên Hành ở Tương Dương.";
            if (GoodsAll(SatThu.LENH) < 1) return "Lệnh bài của ngươi đâu?";
            return null;
        }
        /// <summary>Giao Sát Thủ Lệnh cho Trác Thiên Hành: 67% Tàng Bảo Đồ một chỗ chôn ngẫu nhiên (trên map có trong game), còn lại Pháo hoa đưa tin</summary>
        public bool StLenh()
        {
            if (StLenhWhy() != null) return false;
            TakeGoods(SatThu.LENH, 1); var r = StRngX;
            if (r.Chance(SatThu.TBD_P))
            {
                var all = MatThatGen.TREASURE_POS; var p = all[(int)r.Int(0, all.Length - 1)];
                Log("Trác Thiên Hành: Bên dưới lệnh bài có ẩn chứa một bản vẽ. Tàng Bảo Đồ ngươi mang đến thì trả lại cho ngươi, ta già rồi, không đi nổi quãng đường dài như vậy.", "quest");
                StGive(SatThu.TBD + p.Id, 1, "Nhận");
            }
            else
            {
                Log("Trác Thiên Hành: Ở đây còn có Pháo hoa đưa tin. Ra ngoài thành đốt lên thì Sát thủ đầu mục sẽ đến tiếp ứng, ngươi nhân cơ hội trừ hại cho Đại Tống.", "quest");
                StGive(SatThu.PHAO_HOA, 1, "Nhận");
            }
            Rev++; return true;
        }

        /* ---------------- Dùng món: Tàng Bảo Đồ, Pháo hoa, Mảnh mật tịch ---------------- */

        public string StUseWhy(string id)
        {
            var look = ItemLooks.Goods(id); if (look == null) return "Không có món này.";
            if (GoodsAll(id) < 1) return "Không có " + look.Name + " trong hành trang.";
            if (id == SatThu.MAT_NA) return "Mặt nạ đưa cho Đường Minh Đức trong Sát Thủ Đường khi trả nhiệm vụ mở rương.";
            if (id == SatThu.LENH) return "Đem Sát Thủ Lệnh tới Trác Thiên Hành ở Tương Dương để giải huyền cơ.";
            if (Dungeon != null || Testing != null || Duel != null || Bf != null) return "Lúc này không dùng được.";
            if (Dead) return "Đang trọng thương.";
            if (SatThu.IsTbd(id))
            {
                var p = SatThu.TbdPos(id); if (p == null) return "Bản đồ đã mờ, không đọc được chỗ chôn.";
                if (Map.Def.Id != p.Map || Dist(Player.X, Player.Y, p.X, p.Y) > SatThu.DIG_R) return $"Kho báu chôn ở {p.MapName} ({p.Mx}/{p.My}).";
                return null;
            }
            if (id == SatThu.PHAO_HOA)
            {
                if (Town) return "Bạn chỉ có thể sử dụng vật phẩm này ở ngoài thành!";
                double cd = SatThu.PHAO_CD - (C.Epoch - C.Mats[SatThu.K_PHAO]) / 1000;
                if (C.Mats[SatThu.K_PHAO] > 0 && cd > 0) return $"Không thể liên tục sử dụng trong 15 phút (còn {Js.Grp(Math.Ceiling(cd / 60))} phút).";
                return null;
            }
            if (id == SatThu.MANH)
            {
                if (GoodsAll(id) < SatThu.MANH_NEED) return $"Những trang rời này có thể sắp xếp lại thành một quyển, ít nhất cũng cần {Js.Grp(SatThu.MANH_NEED)} trang.";
                if (!Jx2Books.Loaded) return "Chưa nạp bảng mật tịch.";
                return null;
            }
            return look.Name + " chưa dùng được.";
        }
        public bool StUse(string id)
        {
            if (StUseWhy(id) != null) return false;
            var r = StRngX; var c = C;
            if (SatThu.IsTbd(id))
            {
                TakeGoods(id, 1); double u = r.Next(); int area = SatThu.Area(c.Lvl);
                if (u < SatThu.DIG_GOLD) { double v = TrangBiBo.Money(SatThu.DIG_VANG); c.Money += v; Log("Đào được " + Economy.Money(v) + ".", "good"); }
                else if (u < SatThu.DIG_MOB)
                {
                    Log("Bảo tàng xuất hiện yêu quái, hãy cẩn thận!", "bad");
                    var modes = MatThatGen.TREASURE_MOB.TryGetValue(area, out var mm) ? mm : MatThatGen.TREASURE_MOB[10];
                    int n = (int)r.Int(SatThu.MOB_MIN, SatThu.MOB_MAX);
                    for (int i = 0; i < n; i++) StTimed(modes[0], Player.X + r.Range(-2, 2), Player.Y + r.Range(-2, 2), "Bảo tàng quái", "tbd", SatThu.MOB_LIFE);
                }
                else if (u < SatThu.DIG_GAS)
                {
                    var p = Player; double lost = Math.Floor(p.Hp / 2); p.Hp = Math.Max(1, p.Hp - lost);
                    Log("Bảo tàng xuất hiện độc khí, mất " + Js.Grp(lost) + " sinh lực.", "bad");
                }
                // Đồ thần bí (Long cốt, Thi Vương Lặc Cốt…) và mũ lễ lao động game chưa có công dụng: phần đó trống [Đ]
                else Log("Đào được mấy món đồ thần bí đã mục nát, chẳng còn dùng được gì.", "info");
                Rev++; return true;
            }
            if (id == SatThu.PHAO_HOA)
            {
                TakeGoods(id, 1); c.Mats[SatThu.K_PHAO] = c.Epoch; int area = Math.Max(40, SatThu.Area(c.Lvl));
                var modes = MatThatGen.KILLER_TOP.TryGetValue(area, out var mm) ? mm : MatThatGen.KILLER_TOP[40];
                string name = "Sát thủ đầu mục " + MatThatGen.SURNAME[(int)r.Int(0, MatThatGen.SURNAME.Length - 1)] + MatThatGen.FIRSTNAME[(int)r.Int(0, MatThatGen.FIRSTNAME.Length - 1)];
                var m = StTimed(modes[(int)r.Int(0, modes.Length - 1)], Player.X + 1.5, Player.Y, name, "top", SatThu.TOP_LIFE); m.Def = StPassive(m.Def);
                Log("Phải hạ gục " + name + " trong vòng 60 phút!", "quest"); Rev++; return true;
            }
            if (id == SatThu.MANH)
            {
                TakeGoods(id, SatThu.MANH_NEED);
                var pool = r.Chance(SatThu.MANH_SPECIAL) ? SatThu.BOOK_SPECIAL : SatThu.BOOK_NORMAL; int b = pool[(int)r.Int(0, pool.Length - 1)];
                var bk = MtGain(b, "Sắp xếp lại những trang rời, nhận");
                if (bk == null) Log("Sắp xếp lại những trang rời nhưng không ra được quyển nào.", "info");
                Rev++; return true;
            }
            return false;
        }
        /// <summary>Yêu quái kho báu gục (monster_fight.lua PayEquip(1)): rơi một món trang bị chưa giám định của cangbaotu_equip.txt (mẫu game có)</summary>
        void StTreasureMobDown(Actor m)
        {
            if (!Jx2Items.Loaded) return; var r = StRngX; var ids = MatThatGen.TREASURE_EQUIP;
            for (int k = 0; k < 8; k++)
            {
                var t = Jx2Items.Get(ids[(int)r.Int(0, ids.Length - 1)]); if (t == null) continue;
                if (Chars.BagFull(C)) { Log("Hành trang đã đầy, không nhặt được món yêu quái rơi.", "bad"); return; }
                var it = Items.FromTpl(t, C.NextId++, C.Sect); C.Bag.Add(it);
                Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log(m.Name + " rơi " + Items.ItemName(it) + ".", "good"); Rev++; return;
            }
        }

        /* ---------------- Mặt nạ Sát Thủ Đường ở Đặc sứ Võ Lâm ---------------- */

        public string StMaskWhy(bool buy)
        {
            var c = C;
            if (!NearNpc(BossSuMon.NPC)) return "Phải đứng gần Đặc sứ Võ Lâm ở Dương Châu.";
            if (buy) return c.Money < TrangBiBo.Money(SatThu.MASK_VANG) ? "Ngươi không có đủ tiền mà muốn mua à!" : null;
            if (string.IsNullOrEmpty(c.Sect) || c.Sect == "tanthu") return "Chưa gia nhập môn phái, tốt hơn đừng bước chân vào Sát Thủ Đường!";
            var (sk, lv) = SatThu.TopSkill(ChanVoData.RouteOf(c.Branch)); if (sk != null && SkillLv(sk) < lv) return "Cần phải học thành thục võ công cao cấp rồi mới đến gặp ta.";
            if (c.Mats[SatThu.K_MASK_DAY] == Economy.DayOf(c.Epoch)) return "Mặt nạ Sát Thủ Đường chế tạo không phải dễ, ngày mai hãy quay lại.";
            if (MtCardHave() < SatThu.MASK_CARDS) return "Cần phải có đủ 2 lệnh bài sư môn để chứng minh năng lực!";
            return null;
        }
        /// <summary>Lấy một Mặt nạ Sát Thủ Đường: hai lệnh bài sư môn mỗi ngày một tấm, hoặc mua 60 vàng</summary>
        public bool StMask(bool buy)
        {
            if (StMaskWhy(buy) != null) return false; var c = C;
            if (buy) c.Money -= TrangBiBo.Money(SatThu.MASK_VANG);
            else { TakeGoods(HanhCuoc.CARD[c.Sect].Key, SatThu.MASK_CARDS); c.Mats[SatThu.K_MASK_DAY] = Economy.DayOf(c.Epoch); }
            StGive(SatThu.MAT_NA, 1, "Nhận được"); return true;
        }
    }
}
