// Dựng một nhân vật đầy đủ như người chơi thật cùng cấp (đấu thủ lôi đài; docs/thiet-ke/loi-dai-ai.md mục 9). Chủ dự án 26/12/2026: "bot phải có
// đồ bộ, học skill và cộng tiềm năng các kiểu chứ". Tiềm năng cộng theo build PK của nhánh (Data/FighterBuild.POT), chiêu học theo cấp mở,
// chiêu yêu cầu, trấn phái tự học tới 10 rồi cộng thành sách, mật tịch sư môn theo hạng; đồ là bộ sư môn của nhánh theo cấp và hạng (dòng cố
// định, dòng bộ đúng bảng server qua Items.FromTpl), cường hóa theo hạng, ô bộ không có lấp món JX2 thường, Kim Xà từ cấp 70, Văn Sức từ cấp 90.
// Chỉ số tính bằng Chars.CalcStats như người chơi. RNG riêng theo tên, cấp, hạng nên cùng đấu thủ thì cùng đồ.
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Đầu vào dựng nhân vật: tên, giới tính ("nam" | "nu"), phái, nhánh, cấp, trùng sinh, hạng (FighterBuild.TIERS), đồng hồ, hạt giống</summary>
    public sealed class FighterSpec
    {
        public string Name, Gender = "nam", Sect, Branch;
        public double Lvl, Rebirth, Epoch;
        public int Tier;
        public uint Seed;
        /// <summary>Dựng cho lôi đài (một chọi một, Quần Hùng): không thuốc, món ăn (BotFood)</summary>
        public bool Arena;
    }

    public static partial class Chars
    {
        /// <summary>Cấp chiêu cao nhất mà cấp nhân vật lvl luyện được (SkillDef.Lv của chiêu, NeedLvl); 0 là chưa mở</summary>
        public static double SkillLvAt(SkillDef s, double lvl)
        {
            double max = Skills.MaxLv(s), k = 0; while (k < max && Skills.NeedLvl(s, k + 1) <= lvl) k++;
            return k;
        }

        /// <summary>Sát thương một lần tung chia giây ra đòn gốc (để xếp chiêu chủ lực): hệ số × tổng nhịp × số mũi × tối đa 5 nhịp vùng</summary>
        static double SkillRate(SkillDef d)
        {
            double v = d.Coef; if (d.Beats != null) { double k = 0; foreach (var b in d.Beats) k += b.K; v *= k; }
            if (d.Kind == "bolt") v *= d.Count ?? 1;
            if (d.Ticks.HasValue && d.Ticks.Value > 0) v *= Math.Min(d.Ticks.Value, 5);
            return Math.Max(0, v) / Math.Max(0.4, d.Cast);
        }

        /// <summary>Nhân vật đầy đủ như người chơi thật theo spec (FighterSpec, FighterBuild); chỉ số lấy bằng CalcStats(kết quả)</summary>
        public static Char BuildFighter(FighterSpec s)
        {
            var t = FighterBuild.TIERS[Math.Max(0, Math.Min(FighterBuild.TIERS.Length - 1, s.Tier))];
            var c = NewChar(s.Name, new NewLook { Gender = s.Gender }, BotConfig.DefaultBot(), s.Epoch);
            c.Sect = s.Sect; c.Branch = s.Branch ?? ""; c.Lvl = s.Lvl; c.Rebirth = s.Rebirth;
            var rng = new Rng(s.Seed == 0 ? 7 : s.Seed);

            /* ---- Tiềm năng: tiềm năng chính tới đầy, (hạng trâu) Gân cốt, tiềm năng phụ, phần dư vào tiềm năng còn lại ---- */
            c.Attr = EmptyAttr(); double total = TotalPotential(s.Lvl, s.Rebirth) + Attrs.RebirthPts(s.Rebirth), cap = Attrs.AllocCap(s.Rebirth);
            // Thái Dịch (Data/ThaiDich.cs): mỗi lần luyện cộng ThaiDich.PTS điểm tiềm năng, từ cấp ThaiDich.LVL, theo hạng
            double td = s.Lvl >= ThaiDich.LVL || s.Rebirth >= 1 ? Math.Min(ThaiDich.MAX, t.TdN) : 0;
            if (td > 0) { total += td * ThaiDich.PTS; c.Mats[ThaiDich.K_N] = td; }
            if (!FighterBuild.POT.TryGetValue(c.Branch, out var pot))
                foreach (var kv in Skills.AttrSplit(c.Attr, c.Sect, c.Branch, total, s.Rebirth)) c.Attr[kv.Key] = kv.Value;
            else
            {
                void put(string k, double max) { double n = Math.Max(0, Math.Min(Math.Min(max, cap) - c.Attr[k], total)); c.Attr[k] = c.Attr[k] + n; total -= n; }
                put(pot.Main, cap);
                if (t.Tank && pot.Tank > 0 && pot.Main != "thechat" && pot.Sub != "thechat") put("thechat", Math.Min(pot.Tank, FighterBuild.TANK_MAX));
                // Bốn tiềm năng tự phân mới như auto (Skills.AttrSplit, 29/12/2026) [Đ]: khi tiềm năng chính đã tới Skills.COMBAT_FROM, tiềm năng phụ lên
                // trước tới hai phần ba tiềm năng chính (chỗ auto chia 3 : 2 vừa chạm trần mềm), rồi phần còn lại chia tham giữa tiềm năng phụ (trọng số
                // Skills.FIGHTER_SUB_W) và bốn tiềm năng mới (Skills.CombatRatio), mỗi điểm vào tiềm năng thiếu nhất so với trọng số
                if (c.Attr[pot.Main] >= Math.Min(Skills.COMBAT_FROM, cap))
                {
                    put(pot.Sub, Math.Floor(c.Attr[pot.Main] * 2 / 3));
                    var cw = Skills.CombatRatio(c.Sect, c.Branch);
                    while (total >= 1)
                    {
                        string best = null; double bq = 0;
                        double sv = c.Attr[pot.Sub]; if (sv < cap) { best = pot.Sub; bq = sv / Skills.FIGHTER_SUB_W; }
                        foreach (var kv in cw) { double v = c.Attr[kv.Key]; if (kv.Value > 0 && v < cap && (best == null || v / kv.Value < bq)) { best = kv.Key; bq = v / kv.Value; } }
                        if (best == null) break;
                        c.Attr[best] = c.Attr[best] + 1; total -= 1;
                    }
                }
                put(pot.Sub, cap);
                foreach (var k in Jx2Attrs.POT5) { if (total <= 0) break; put(k, cap); }
            }
            c.AttrPts = 0;

            /* ---- Chiêu ---- */
            var sk = new JsMap<double>(); var list = Skills.Of(c.Sect, c.Branch);
            foreach (var d in list)
            {
                double k = SkillLvAt(d, s.Lvl); if (k <= 0) continue;
                // Trấn phái tự học tối đa 10; thành sách trấn phái cộng thêm (Game.TranBonus của người chơi)
                if (TranPhai.IsTranSkill(d.Id)) k = Math.Min(Skills.MaxLv(d), Math.Min(k, TranPhai.ULT_LEARN) + t.Thanh);
                sk[d.Id] = k;
            }
            // Chiêu yêu cầu chiêu trước (SkillDef.Req): chưa đủ thì chưa học được, xét lặp vì chiêu sau cũng yêu cầu chiêu trước
            for (int pass = 0; pass < 4; pass++)
                foreach (var d in list)
                {
                    if (d.Req == null || d.Req.Count == 0 || !(sk[d.Id] > 0)) continue;
                    bool any = false, all = true; foreach (var kv in d.Req) { bool ok = sk[kv.Key] >= kv.Value; any |= ok; all &= ok; }
                    if (!(d.ReqAny ? any : all)) sk.Delete(d.Id);
                }
            // Chủ lực luyện tối đa trước: trấn phái, CORE_SKILLS chiêu đánh mạnh nhất, chiêu khống chế ra nhanh, tăng sức; chiêu khác luyện tới SideSkill
            var core = new HashSet<string>(); var dmg = new List<SkillDef>();
            foreach (var d in list)
            {
                if (!(sk[d.Id] > 0) || d.Kind == "passive") continue; var a = Skills.At(d, sk[d.Id]);
                if (a.Kind == "buff" || a.Kind == "heal") { core.Add(d.Id); continue; }
                if (a.Debuff != null && (a.Debuff.Stun == true || a.Debuff.Root == true || (a.Debuff.Slow ?? 0) > 0) && a.Cast <= 1.2) core.Add(d.Id);
                if (a.Coef > 0) dmg.Add(a);
            }
            // Trấn phái luôn luyện trước như người chơi thật (chiêu mạnh nhất phái, sách trấn phái cộng tiếp)
            foreach (var d in list) if (sk[d.Id] > 0 && TranPhai.IsTranSkill(d.Id)) core.Add(d.Id);
            dmg.Sort((x, y) => SkillRate(y).CompareTo(SkillRate(x)));
            for (int i = 0; i < dmg.Count && i < FighterBuild.CORE_SKILLS; i++) core.Add(dmg[i].Id);
            if (t.SideSkill < 1)
                foreach (var d in list) if (sk[d.Id] > 1 && !core.Contains(d.Id) && Skills.Basic(c.Sect, c.Branch)?.Id != d.Id) sk[d.Id] = Math.Max(1, Math.Floor(sk[d.Id] * t.SideSkill));
            // Mật tịch sư môn của nhánh: cấp chiêu theo thành của cuốn (Game.SyncBookSkills), chỉ khi tới cấp mở của chiêu
            // (tâm pháp [Siêu] Mật Tịch Siêu Cấp 99 của VNG thêm ở vòng M7 không vào bộ dựng sẵn, để lực chiến người chơi ảo cấp 99 giữ như cũ)
            if (t.Thanh > 0) foreach (var d in Skills.BookOf(c.Sect, c.Branch)) if (s.Lvl >= d.Unlock && !MatTich99.IsTamPhap(d.Id)) sk[d.Id] = Math.Min(Skills.MaxLv(d), t.Thanh);
            // Tâm pháp [Siêu] (Data/MatTich99.cs) từ cấp 99: thay tâm pháp Bí Điển cùng hệ, không cộng hai lần; mật tịch chung bị động (Sect "chung")
            if (t.SieuThanh > 0 && s.Lvl >= MatTich99.LVL)
                for (int i = 0; i < MatTich99.ROWS.Length; i++)
                {
                    var tp = Skills.SKILL[MatTich99.TpId(i)]; if (tp == null || tp.Branch != c.Branch) continue;
                    sk.Delete("jx" + MatTich99.ROWS[i].BdTp); sk[tp.Id] = Math.Min(Skills.MaxLv(tp), t.SieuThanh); break;
                }
            if (t.ChungThanh > 0)
                foreach (var id in CHUNG_PASSIVE) { var d = Skills.SKILL[id]; if (d != null && s.Lvl >= d.Unlock) sk[id] = Math.Min(Skills.MaxLv(d), t.ChungThanh); }
            c.Skills = sk;

            /* ---- Đồ ---- */
            int sex = s.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; var wts = WeaponTypesOf(c);
            bool fits(ItemTpl x) => (x.Sex == 0 || x.Sex == sex) && (x.Body == 0 || x.Body == body) && x.Lvl <= s.Lvl && (x.Slot != "weapon" || wts.Count == 0 || (x.WType != null && Contains(wts, x.WType)));
            int top = 0;
            if (Jx2Items.Loaded && !string.IsNullOrEmpty(c.Branch))
                for (int n = 5; n >= 1 && top == 0; n--)
                {
                    bool has = false, all = true;
                    foreach (var x in Jx2Items.ALL) if (x.Line == "sm" && x.LTier == n && x.Branch == c.Branch && (x.Sex == 0 || x.Sex == sex) && (x.Body == 0 || x.Body == body)) { has = true; if (x.Lvl > s.Lvl) all = false; }
                    if (has && all) top = n;
                }
            int set = top > 0 ? Math.Max(1, Math.Min(t.MaxSet, top + t.SetDown)) : 0;
            // Cấp cường hóa của hạng cho mọi món trừ trang sức (không cường hóa được, chủ dự án chốt 29/12/2026)
            double plus = Math.Min(Items.PLUS_MAX, t.Plus);
            if (set > 0)
            {
                var taken = new List<string>(); int rings = 0;
                foreach (var x in Jx2Items.ALL)
                {
                    if (x.Line != "sm" || x.LTier != set || x.Branch != c.Branch || !fits(x)) continue;
                    if (x.Slot == "ring") { if (rings >= 2) continue; rings++; } else if (taken.Contains(x.Slot)) continue; else taken.Add(x.Slot);
                    var it = Items.FromTpl(x, c.NextId++, c.Sect); it.Plus = Items.IsJewel(it) ? 0 : plus; c.Equip[Items.EquipSlot(c.Equip, it)] = it;
                }
            }
            // Ô bộ sư môn không có (bộ 1 thiếu nhẫn, bộ 2 thiếu một nhẫn): món JX2 thường hợp cấp, phẩm chất theo hạng, dòng hợp nhánh khi PK nhất
            // trong t.Hunt lần gieo (bộ não đồ)
            foreach (var sl in Items.SLOTS)
            {
                if (c.Equip[sl] != null) continue;
                var it = Items.MakeItem(rng, c.NextId++, c.Sect, s.Lvl, t.Q, sl, null, sl == "weapon" && wts.Count > 0 ? wts[0] : null);
                Items.ApplyJx2(it, s.Gender, c.Branch, true); GearBrain.Hunt(it, c.Branch, GearBrain.PVP, t.Hunt); it.Plus = Items.IsJewel(it) ? 0 : plus; c.Equip[sl] = it;
            }
            // Kim Xà (áo choàng, huy chương, giày) từ cấp 70: món nhiều sao nhất hạng này có, dưỡng thành tới KxFeed
            if (t.KxStar > 0)
                foreach (var sl in KimXa.SLOTS)
                {
                    KxPiece best = null;
                    foreach (var p in KimXa.PIECES) if (p.Slot == sl && p.Star <= t.KxStar && KimXa.LvlOk(p.Lvl, s.Lvl, s.Rebirth) && (best == null || p.Star > best.Star)) best = p;
                    if (best == null) continue;
                    var it = KimXa.Make(best, c.NextId++, rng); it.Fl = Math.Max(1, Math.Min(t.KxFeed, KimXa.MaxLv(best))); KimXa.Regrow(it);
                    it.Plus = Math.Min(Items.PlusMaxOf(it), t.KxPlus); c.Equip[sl] = it;
                }
            // Văn Sức từ cấp 90 + VsFrom: cấp món VsLv, thêm một mỗi 10 cấp; tới cấp có bộ năm món thì mặc đủ một bộ (thưởng bộ), chưa tới thì
            // món lẻ cùng một hệ
            if (t.VsQ >= 0 && s.Lvl >= VanSuc.REQ_LVL + t.VsFrom)
            {
                int lvMax = (int)Math.Max(1, Math.Min(6, t.VsLv + Math.Floor((s.Lvl - VanSuc.REQ_LVL - t.VsFrom) / 10)));
                var suits = new List<int>(); foreach (var p in VanSuc.PIECES) if (p.Suit != 0 && p.Lvl <= lvMax && !suits.Contains(p.Suit)) suits.Add(p.Suit);
                int suit = suits.Count > 0 ? suits[(int)Math.Min(suits.Count - 1, Math.Floor(rng.Next() * suits.Count))] : 0;
                string elem = Attrs.ELEMS[(int)Math.Min(Attrs.ELEMS.Length - 1, Math.Floor(rng.Next() * Attrs.ELEMS.Length))];
                foreach (var sl in new[] { VanSuc.MU, VanSuc.AO, VanSuc.QUAN, VanSuc.TSUC, VanSuc.TSUC })
                {
                    VsPiece best = null;
                    foreach (var p in VanSuc.PIECES)
                        if (p.Slot == sl && p.Lvl <= lvMax && (suit != 0 ? p.Suit == suit : p.Suit == 0 && p.Elem == elem) && (best == null || p.Lvl > best.Lvl)) best = p;
                    if (best == null) continue;
                    var it = VanSuc.Make(best, t.VsQ, c.NextId++, rng); it.Plus = Math.Min(VanSuc.PlusMax, t.VsPlus); c.Equip[Items.EquipSlot(c.Equip, it)] = it;
                }
            }
            BotKinhMach(c, t, s.Seed); BotGems(c, t); BotPearls(c, t, s.Seed);
            BotDungLuyen(c, t); BotFood(c, t, s.Arena);
            BotWarHorse(c, s.Tier);
            DanhHieu.GiveBot(c, s.Tier, s.Seed);
            return c;
        }

        /// <summary>Mật tịch chung bị động người chơi ảo mang (Ngũ Hành Tụ Thủ Tâm Pháp: năm tiềm năng; Bách Thảo Hoàn Thần Thuật: sinh lực, nội lực)</summary>
        static readonly string[] CHUNG_PASSIVE = { "jx495", "jx496" };

        /// <summary>
        /// Dung Luyện của người chơi ảo (Data/DungLuyen.cs) khi mở (đã vào phái, trùng sinh DungLuyen.OPEN_REBIRTH, cấp OPEN_LVL): bốn vị trí tới cấp
        /// t.DlCap, kẹp ở cấp tối đa của bậc DungLuyen.MAX_RANK, bậc theo cấp như người chơi lên từng bậc
        /// </summary>
        static void BotDungLuyen(Char c, FighterTier t)
        {
            if (t.DlCap <= 0 || c.Sect == "tanthu" || c.Rebirth < DungLuyen.OPEN_REBIRTH || c.Lvl < DungLuyen.OPEN_LVL) return;
            double lv = Math.Min(t.DlCap, DungLuyen.CapOf(0, DungLuyen.MAX_RANK));
            for (int p = 0; p < DungLuyen.SLOT.Length; p++) { c.Mats[DungLuyen.LvlKey(p)] = lv; c.Mats[DungLuyen.RankKey(p)] = Math.Max(0, Math.Min(DungLuyen.MAX_RANK, Math.Ceiling(lv / 10) - 1)); }
        }

        /// <summary>
        /// Thuốc, món ăn của người chơi ảo (Data/LatVat.cs) theo t.Food: giờ hết đặt xa vì đồng hồ c.Clock của bot không chạy (chỉ số dựng một lần
        /// lúc hiện thân), như người chơi chịu chơi luôn giữ thuốc khi đánh. 1: một món ăn hợp tiềm năng chính; 2: thêm hai món ăn kia, Thất Hoa hai
        /// tiềm năng (chính, phụ; không có thì Ngũ Hoa tiềm năng chính), Bánh ít Bát Bảo, chân gà. Lôi đài (một chọi một, Quần Hùng) bot không dùng
        /// thuốc, món ăn [Đ]: server chỉ cấm hai bánh, nhưng thêm cả Thất Hoa 50 điểm đã làm lệch kế đánh đã chỉnh theo số đo của đấu thủ lôi đài
        /// </summary>
        static void BotFood(Char c, FighterTier t, bool arena)
        {
            if (t.Food <= 0 || arena) return;
            const double END = 1e12;
            string main = "coluc", sub = null; if (FighterBuild.POT.TryGetValue(c.Branch ?? "", out var pot)) { main = pot.Main; sub = pot.Sub; }
            int mf = main == "noinang" ? 1 : main == "thechat" ? 2 : 0;
            for (int fi = 0; fi < LatVat.FOOD.Length; fi++) if (fi == mf || t.Food >= 2) c.Mats[LatVat.K_FOOD_END[fi]] = END;
            if (t.Food < 2) return;
            int a = Array.IndexOf(LatVat.POT, main), b = sub == null ? -1 : Array.IndexOf(LatVat.POT, sub), tnt = a;
            if (a >= 0 && b >= 0)
                for (int i = 5; i < LatVat.TNT_POT.Length; i++) { var q = LatVat.TNT_POT[i]; if (q.Length == 2 && (q[0] == a && q[1] == b || q[0] == b && q[1] == a)) { tnt = i; break; } }
            if (tnt >= 0) { c.Mats[LatVat.K_TNT] = tnt + 1; c.Mats[LatVat.K_TNT_END] = END; }
            c.Mats[LatVat.K_BB_END] = END; c.Mats[LatVat.K_GA_END] = END;
        }

        /// <summary>
        /// Kinh mạch của người chơi ảo (Data/KinhMach.cs): cảnh giới cao nhất cấp, trùng sinh đó lên được (KinhMach.UP_LVL, UP_REBIRTH), kẹp ở
        /// t.KmRealm; mọi huyệt tới tầng t.KmNode, không quá cảnh giới (cảnh giới L mở tầng L). Ba huyệt tương xung chỉ mở một, chọn theo hạt giống
        /// </summary>
        static void BotKinhMach(Char c, FighterTier t, uint seed)
        {
            int r = 0; for (int k = 1; k < KinhMach.REALM.Length && k <= t.KmRealm; k++) if (c.Rebirth >= KinhMach.UP_REBIRTH[k] && (c.Lvl >= KinhMach.UP_LVL[k] || k <= 3 && c.Rebirth >= 1)) r = k;
            if (r <= 0) return;
            int lv = Math.Min(r, Math.Min(KinhMach.MAX_LEVEL, t.KmNode)), clash = KinhMach.CLASH[(int)(seed % (uint)KinhMach.CLASH.Length)];
            c.Mats[KinhMach.K_REALM] = r;
            foreach (var nd in KinhMach.NODES)
            {
                if (Array.IndexOf(KinhMach.CLASH, nd.Id) >= 0 && nd.Id != clash) continue;
                c.Mats[KinhMach.NodeKey(nd.Id)] = lv;
            }
        }

        /// <summary>
        /// Đá quý của người chơi ảo (Data/Gem.cs): t.GemN viên trên mỗi món ở ô khảm được, từ cấp FighterTier.GEM_FROM, cấp đá theo cấp nhân vật kẹp
        /// ở t.GemLv [Đ]. Đồ sư môn của bot không có trong bảng đục
        /// lỗ (Gem.HOLES) nên khảm thẳng, coi như người chơi cùng hạng mặc đồ có lỗ. Mũ, trang sức Hổ Phách (sinh lực tối đa, sát thương chí mạng);
        /// vũ khí, áo, quần theo tiềm năng chính của nhánh: Sức mạnh Huyết Trích, Nội công Nguyệt Bạch, Thân pháp Hổ Phách, Linh hoạt Hắc Diệu
        /// </summary>
        static void BotGems(Char c, FighterTier t)
        {
            int lv = (int)Math.Min(t.GemLv, Math.Floor((c.Lvl - FighterTier.GEM_FROM) / FighterTier.GEM_STEP) + 1);
            if (c.Rebirth >= 1) lv = t.GemLv;
            if (lv <= 0 || t.GemN <= 0) return;
            string main = FighterBuild.POT.TryGetValue(c.Branch ?? "", out var pot) ? pot.Main : "coluc";
            int byMain = main == "noinang" ? 2 : main == "phanxa" || main == "thechat" ? 3 : main == "cambien" ? 4 : 1;
            int n = Math.Min(Gem.MAX_HOLE, t.GemN);
            foreach (var sl in Items.SLOTS)
            {
                var it = c.Equip[sl]; int part = it != null ? Gem.PartOf(it.Slot) : -1; if (part < 0) continue;
                int type = part == 0 || part == 2 ? 3 : byMain;
                var g = Gem.DefP(type * 100 + lv); if (g == null) continue;
                it.Gem = new List<double>(); for (int k = 0; k < n; k++) it.Gem.Add(g.P);
            }
        }

        /// <summary>
        /// Bộ Thương Hải Châu bảy viên cấp t.PearlLv của người chơi ảo (Data/ThuongHai.cs) khi tính năng mở (cấp ThuongHai.OPEN_LV hay đã trùng sinh):
        /// bộ đầu tiên đủ bảy loại theo thứ tự ô chọn theo hạt giống, mỗi ô một viên đúng loại, đúng cấp, dòng phụ gieo bằng RNG riêng để không lệch
        /// phần dựng đồ
        /// </summary>
        static void BotPearls(Char c, FighterTier t, uint seed)
        {
            if (t.PearlLv <= 0 || !ThuongHai.Open(c)) return;
            var suits = new List<LpSuit>(); foreach (var su in ThuongHai.SUITS) if (su.Lv == t.PearlLv && su.Perm.Length == ThuongHai.SLOTS) suits.Add(su);
            if (suits.Count == 0) return;
            var suit = suits[(int)(seed % (uint)suits.Count)]; var prng = new Rng(seed ^ 0x9ea71u);
            var pearls = new JsMap<Item>();
            for (int i = 0; i < ThuongHai.SLOTS; i++)
            {
                LpPearl p = null; foreach (var x in ThuongHai.PEARLS) if (x.Cat == suit.Perm[i] && x.Lv == t.PearlLv && ThuongHai.MainLive(x)) { p = x; break; }
                if (p == null) return;
                pearls[(i + 1).ToString()] = ThuongHai.Make(p, c.NextId++, prng, true);
            }
            c.Pearls = pearls;
        }

        /// <summary>
        /// Người chơi ảo Dương Gia đã bái sư (cấp từ Skills.SECT_JOIN_LVL) có chiến mã Dương Môn hợp hạng và đang cưỡi, như người chơi Dương Gia
        /// (ngựa phái tặng lúc bái sư, auto giữ trên ngựa): chiêu Horse 2 của Dương Gia chỉ ra được trên chiến mã, chỉ số ngựa (tốc chạy, Ngự Mã
        /// Thuật) vào CalcStats như người chơi. Gọi từ mọi đường dựng nhân vật bot (BuildFighter, Game.BotChar, Game.PcChar). tier: hạng đồ
        /// (FighterBuild.TIERS, 0..2)
        /// </summary>
        public static void BotWarHorse(Char c, int tier)
        {
            if (c == null || c.Sect != "duonggia" || c.Lvl < Skills.SECT_JOIN_LVL) return;
            int k = Math.Max(0, Math.Min(2, tier)); if (k == 2 && c.Lvl >= 80) k = 3;
            for (; k >= 0; k--)
            {
                var d = Mounts.Get(Mounts.BOT_WARHORSE[k]);
                if (d == null || !d.War || Mounts.UseWhy(d, c) != null) continue;
                c.Mounts = new List<string> { d.Id }; c.Mount = d.Id; c.Riding = true;
                return;
            }
        }

        static bool Contains(IReadOnlyList<string> l, string v) { for (int i = 0; i < l.Count; i++) if (l[i] == v) return true; return false; }
    }
}
