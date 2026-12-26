// Đồ nghề của đấu thủ lôi đài ngoài bộ chiêu (docs/thiet-ke/loi-dai-ai.md mục 9): mật tịch và yếu quyết khảm theo hạng (Data/FighterBuild.TIERS
// BookS, BookPg). Yếu quyết chọn trong các yếu quyết của nhánh có hiệu ứng sửa chiêu mà đấu thủ đã học, không trùng chiêu loại trừ, như người
// chơi tự khảm; hiệu lực tính đúng công thức BuildJue của người chơi (trị số gốc × dòng hỗ trợ của cuốn + hỗ trợ mật tịch của đồ, chia 100).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Dòng kích hoạt của đồ đấu thủ mặc, thưởng bộ, chiêu có Procs của nhánh nó (như BuildProcs của người chơi)</summary>
        readonly List<ProcLine> duelProcs = new List<ProcLine>();

        /// <summary>Dựng dòng kích hoạt của đấu thủ từ nhân vật của nó: dòng đồ, dòng cố định của mẫu, thưởng bộ đang bật, chiêu khai báo Procs</summary>
        void FoeProcsBuild(Char c)
        {
            duelProcs.Clear(); if (c == null) return;
            foreach (var kv in c.Equip)
            {
                var it = kv.Value; if (!Chars.IsActive(c, it)) continue;
                Jx2Attrs.AddProcs(it.Affix, duelProcs);
                if (it.T != null) Jx2Attrs.AddProcs(Jx2Attrs.FixedLive(Jx2Items.Get(it.T)), duelProcs);
            }
            if (Jx2Attrs.SUITS.Count > 0)
            {
                var cnt = new Dictionary<SuitDef, int>();
                foreach (var kv in c.Equip)
                {
                    var it = kv.Value; if (it?.T == null || !Chars.IsActive(c, it)) continue;
                    var d = Jx2Attrs.SuitOf(Jx2Items.Get(it.T)); if (d != null) cnt[d] = cnt.TryGetValue(d, out var n0) ? n0 + 1 : 1;
                }
                foreach (var kv in cnt) { int on = Jx2Attrs.SuitOn(kv.Key, kv.Value); for (int k = 0; k < on; k++) Jx2Attrs.AddProcs(Jx2Attrs.SuitLive(kv.Key, k), duelProcs); }
            }
            foreach (var kv in c.Skills)
            {
                var sk = Skills.SKILL[kv.Key]; if (sk?.Procs == null || !Skills.InUse(sk, c.Sect, c.Branch)) continue;
                foreach (var pr in sk.Procs)
                {
                    if ((pr.VLv == null || pr.VLv.Length == 0) && pr.KLv == null) { duelProcs.Add(pr); continue; }
                    int lv = Math.Max(1, (int)kv.Value); var q = pr.Clone();
                    if (pr.VLv != null && pr.VLv.Length > 0) q.V = pr.VLv[Math.Min(pr.VLv.Length, lv) - 1];
                    if (pr.KLv != null) { q.K = new JsMap<double>(); foreach (var e in pr.KLv) if (e.Value.Length > 0) q.K[e.Key] = e.Value[Math.Min(e.Value.Length, lv) - 1]; }
                    duelProcs.Add(q);
                }
            }
        }

        /// <summary>Gieo dòng kích hoạt của đấu thủ lúc on ("hit" đấu thủ đánh trúng người chơi, "hurt" bị người chơi đánh trúng) bằng RNG riêng</summary>
        void FoeProcs(Actor foe, Actor other, string t, string on)
        {
            var rng = duelProcRng ?? (duelProcRng = new Rng(11));
            for (int i = 0; i < duelProcs.Count; i++)
            {
                var pr = duelProcs[i]; if (foe.Hp <= 0 || other.Hp <= 0) return;
                if ((pr.On ?? "hit") != on || !rng.Chance(pr.Chance)) continue;
                ApplyProc(pr, other, t, foe);
            }
        }

        /* ---------------- Tụ khí của đấu thủ Võ Tông (luật như Game.Qi.cs của người chơi) ---------------- */

        /// <summary>Ô tụ khí, giây còn lại của cửa sổ nối chiêu, tầng chuỗi và chiêu vừa mở cửa sổ của đấu thủ</summary>
        double duelQi, duelChainT, duelChainTier; string duelLastLink;
        /// <summary>Chiêu tụ khí (Thất Bảo Chiếu Pháp) trong bộ của đấu thủ; null là nhánh không tụ khí</summary>
        SkillDef DuelGather(PcState s) { foreach (var k in s.Kit) if (k.Gather) return k; return null; }
        /// <summary>Ô tối đa: cấp Thất Bảo của đấu thủ, không quá QI_CAP</summary>
        double DuelQiMax(PcState s) { var g = DuelGather(s); return g == null ? 0 : Math.Min(Skills.QI_CAP, duelLv.TryGetValue(g.Id, out var l) ? l : 1); }
        /// <summary>Chiêu nối được: không cần chiêu trước, hay vừa ra một chiêu trong After và cửa sổ còn mở (ChainOpen của người chơi)</summary>
        bool DuelChainOpen(SkillDef sd) => sd.After == null || (duelChainT > 0 && duelLastLink != null && Array.IndexOf(sd.After, duelLastLink) >= 0);
        /// <summary>Chiêu dùng được về tụ khí: đủ ô, chuỗi mở</summary>
        bool DuelQiOk(SkillDef sd) => (!(sd.Qi > 0) || duelQi >= sd.Qi) && DuelChainOpen(sd);

        static readonly string[] DQ_FIST = { "jx35", "jx38", "jx41" }, DQ_KICK = { "jx36", "jx39", "jx42" };
        /// <summary>
        /// Chọn chiêu cho đấu thủ tụ khí như Bot.FightQi: Huệ Nhãn khi đủ 4 ô, trong cửa sổ nối thì lên tầng kế (đường quyền, không được thì đường
        /// cước), không thì mở bằng tầng 1, thiếu ô thì vận; null là để cách chọn chung lo (đòn thường, chiêu khác)
        /// </summary>
        SkillDef DuelQiPick(Actor m, PcState s, double dist)
        {
            var g = DuelGather(s); if (g == null) return null;
            SkillDef K(string id) { foreach (var k in s.Kit) if (k.Id == id && s.Cds[k.Id] <= 0 && m.Mp >= FoeMp(m, k) && DuelQiOk(k)) return k; return null; }
            var hue = K("jx37"); if (hue != null && duelQi >= 4 && !m.Buffs.Exists(b => b.Id == "jx37")) return hue;
            if (duelChainT > 0 && duelChainTier >= 1 && duelChainTier < 3) { int i = (int)duelChainTier; var n = K(DQ_FIST[i]) ?? K(DQ_KICK[i]); if (n != null) return n; }
            // Ngoài cửa sổ nối: đủ ô cho cả chuỗi (1 + 2 + 2) mới mở; thiếu thì vận trước khi người chơi còn ở xa hay đang dính khống chế
            if (duelQi < Math.Min(5, DuelQiMax(s)) && (dist > 3.5 || HeldLeft(Player) > 0.8) && s.Cds[g.Id] <= 0 && m.Mp >= FoeMp(m, g)) return g;
            var first = K(DQ_FIST[0]) ?? K(DQ_KICK[0]); if (first != null) return first;
            if (duelQi < DuelQiMax(s) && s.Cds[g.Id] <= 0 && m.Mp >= Skills.QiMp(duelQi + 1)) return g;
            return null;
        }

        /// <summary>Ra đòn chiêu tụ khí (lúc bắt đầu): trừ ô, mở cửa sổ nối tính từ lúc dứt động tác (ChainStart của người chơi)</summary>
        void DuelQiCast(SkillDef sk, double castDur)
        {
            if (sk.Qi > 0) duelQi = Math.Max(0, duelQi - sk.Qi.Value);
            if (Tr(sk.Link)) { duelLastLink = sk.Id; duelChainTier = sk.Chain ?? 0; duelChainT = sk.Link.Value + castDur; }
        }

        /// <summary>Vận Thất Bảo tới mốc: thêm một ô, có xác suất thêm ô nữa theo cấp chiêu (Skills.QiExtraP), RNG riêng</summary>
        void DuelGatherHit(PcState s, SkillDef g)
        {
            var rng = duelProcRng ?? (duelProcRng = new Rng(11)); double lv = duelLv.TryGetValue(g.Id, out var l) ? l : 1;
            duelQi = Math.Min(DuelQiMax(s), duelQi + 1 + (rng.Chance(Skills.QiExtraP(lv)) ? 1 : 0));
        }

        /* ---------------- Thú gọi ra của đấu thủ Ngũ Độc (như cổ trùng của người chơi, nằm trong Mobs để đánh người chơi) ---------------- */

        /// <summary>Id cổ trùng đấu thủ đang gọi ra (nằm trong Mobs, TickMob đánh người chơi như quái; chết không cho kinh nghiệm, đồ)</summary>
        readonly HashSet<double> duelPets = new HashSet<double>();
        static readonly MobDef DUEL_PET = new MobDef { Id = "dauthu_cotrung", Name = "Cổ trùng", Elem = "vo", Hp = 1, Atk = 1, Spd = 5, Range = 1.2, AtkCd = 1, Xp = 0, Aggro = 14, Look = new Look { Body = "worm", C1 = "#7a4fb0", C2 = "#3a2460", C3 = "#d9c2ff", Scale = 1 } };
        /// <summary>Cổ trùng của đấu thủ (chuột chọn, auto nhắm như quái)</summary>
        public bool IsDuelPet(Actor a) => a != null && duelPets.Contains(a.Id);

        /// <summary>
        /// Gọi thú như chiêu gọi thú của người chơi (ResolveBeat "summon"): bỏ thú cũ, gọi Count con cạnh đấu thủ, công theo công của đấu thủ × hệ số
        /// chiêu × (1 + độc sát 60%), sinh lực 30% của đấu thủ, sống 25 giây
        /// </summary>
        void DuelSummon(Actor m, SkillDef sd, double co)
        {
            DuelPetsClear();
            for (int i = 0; i < (int)(sd.Count ?? 1); i++)
            {
                double a = i * 2.1 + m.Dir; var at = PathFind.NearestFree(Map, new Pt(m.X + JsMath.Cos(a), m.Y + JsMath.Sin(a))); double sx = at?.X ?? m.X, sy = at?.Y ?? m.Y;
                var pet = MkMob(DUEL_PET, m.Lvl, sx, sy, false, false);
                double pa = Atk(m, DmgOf(sd)) * co * (1 + m.St.DotP * 0.6); var st = CloneStats(m.St);
                st.Patk = pa; st.Matk = pa; st.HpMax = m.St.HpMax * 0.3; st.Speed = 5; st.Leech = 0; st.Haste = 0; st.DodgeR = 300;
                pet.St = st; pet.Hp = st.HpMax; pet.R = 0.22; pet.Life = 25; pet.Name = "Cổ trùng";
                pet.Home = new Pt(Player.X, Player.Y); Mobs.Add(pet); duelPets.Add(pet.Id); Aggro(pet, Player);
            }
        }

        /// <summary>Mỗi nhịp: thú hết giờ, đã gục thì bỏ khỏi Mobs; thú còn sống luôn nhắm người chơi</summary>
        void DuelPetsTick(double dt)
        {
            if (duelPets.Count == 0) return;
            for (int i = Mobs.Count - 1; i >= 0; i--)
            {
                var a = Mobs[i]; if (!duelPets.Contains(a.Id)) continue;
                a.Life = (a.Life ?? 0) - dt; a.Home = new Pt(Player.X, Player.Y);
                if (a.Life <= 0 || a.Hp <= 0 || a.State == "dead") { duelPets.Remove(a.Id); Mobs.RemoveAt(i); continue; }
                if (!Tr(a.Target) || a.Returning == true) { a.Returning = false; Aggro(a, Player); }
            }
        }

        /// <summary>Bỏ mọi thú của đấu thủ (gọi thú mới, hết trận)</summary>
        void DuelPetsClear() { if (duelPets.Count == 0) return; Mobs.RemoveAll(x => duelPets.Contains(x.Id)); duelPets.Clear(); }

        /* ---------------- Bẫy của đấu thủ Đường Môn (PlaceTrap như người chơi, kích lên người chơi) ---------------- */

        /// <summary>Số bẫy của chiêu id đấu thủ đang đặt</summary>
        int DuelTraps(Actor m, string id) { int n = 0; foreach (var z in Zones) if (z.Trap && z.Owner == m.Id && z.Skill?.Id == id) n++; return n; }

        /// <summary>
        /// Điểm chọn chiêu đặt bẫy: bẫy chưa đủ số, người chơi trong 2 tới 7 ô (đặt trên đường người chơi sẽ đi qua để áp sát hay đuổi theo),
        /// người chơi cận chiến hay đang lao vào thì cao hơn; âm là chưa nên đặt
        /// </summary>
        double DuelTrapScore(Actor m, PcState s, SkillDef sk, double dist)
        {
            int max = Math.Max(1, (int)Math.Round(sk.Count ?? 1)); if (DuelTraps(m, sk.Id) >= max) return -1;
            if (dist < 1.5 || dist > 7) return -1;
            int all = 0; foreach (var z in Zones) if (z.Trap && z.Owner == m.Id) all++;
            return (all == 0 ? 2.0 : 1.4) + (PlayerReach() < 3.5 ? 0.3 : 0) + (s.Run < -0.5 ? 0.3 : 0);
        }

        /// <summary>Số liệu chiêu của đấu thủ chỉnh theo yếu quyết (FoeSkills áp bằng JueApply như SkillAt của người chơi)</summary>
        readonly Dictionary<string, JueMod> duelJueMods = new Dictionary<string, JueMod>();
        /// <summary>Tên các yếu quyết đấu thủ đang khảm (đo, tài liệu)</summary>
        public readonly List<string> DuelJues = new List<string>();

        /// <summary>
        /// Mật tịch của đấu thủ theo hạng: chọn tối đa BookPg yếu quyết của nhánh (điểm = số hiệu ứng sửa chiêu, tăng công lên chiêu đã học, chiêu
        /// chủ lực nặng gấp đôi), không trùng chiêu loại trừ (JueDef.Excl); áp phần sửa chiêu vào duelJueMods, phần tăng công, chỉ số thường trực
        /// vào st như BuildJue. Chưa nạp bảng mật tịch (Jx2Books) hay hạng không mang sách thì thôi
        /// </summary>
        void FoeJue(Char c, Stats st)
        {
            duelJueMods.Clear(); DuelJues.Clear();
            var t = FighterBuild.TIERS[Math.Max(0, Math.Min(FighterBuild.TIERS.Length - 1, Duel?.Tier ?? 0))];
            if (!Jx2Books.Loaded || t.BookS <= 0 || t.BookPg <= 0 || string.IsNullOrEmpty(c.Branch)) return;
            double S(int type) => type >= 1 && type <= 4 ? t.BookS + st.BookAdd : -1;
            // Chiêu chủ lực: chiêu đánh có hồi chiêu cấp cao nhất (hệ số × cấp)
            var cand = new List<(JueDef j, double score)>();
            foreach (var j in Jx2Books.JUES)
            {
                if (j.Branch != c.Branch) continue; double sc = 0;
                foreach (var e in j.Fx)
                {
                    if (!JueLive(e)) continue; string id = JueSkill(e); if (id == null || !(c.Skills[id] > 0)) continue;
                    var sk = Skills.SKILL[id]; double w = sk != null && sk.Coef > 0 && sk.Kind != "passive" ? 2 : 1;
                    switch (e.Magic)
                    {
                        case "state_cast_interval_reduce": case "state_burst_enhance_rate": case "state_burst_enhance_rate2": case "state_burst_enhance_rate_spec_1":
                        case "state_missle_damage_range_add": case "state_skill_use_range_add": case "state_skill_persist_time_add": case "state_mana_cost_reduce":
                        case "state_sub1_rate_add": case "state_sub2_rate_add": case "imme_damage_life": case "state_p_attack_percent_add": case "state_m_attack_percent_add":
                            sc += w; break;
                    }
                }
                if (sc > 0) cand.Add((j, sc));
            }
            cand.Sort((a, b) => b.score.CompareTo(a.score));
            var chosen = new List<JueDef>();
            foreach (var (j, _) in cand) { if (chosen.Count >= t.BookPg) break; if (j.Excl > 0 && chosen.Exists(o => o.Excl == j.Excl)) continue; chosen.Add(j); }
            double atkP = 0; var seen = new HashSet<string>();
            foreach (var j in chosen)
            {
                DuelJues.Add(j.Name); double s = S(j.Type); if (s < 0) continue;
                foreach (var e in j.Fx)
                {
                    if (!JueLive(e)) continue; string id = JueSkill(e);
                    if (id != null && !(c.Skills[id] > 0)) continue;
                    if (!seen.Add(j.Id + "|" + id + "|" + e.Magic + "|" + e.When)) continue;
                    double v = JueV(e, s); bool self = e.Target == "bản thân";
                    JueMod M() { if (!duelJueMods.TryGetValue(id, out var m)) duelJueMods[id] = m = new JueMod(); return m; }
                    switch (e.Magic)
                    {
                        case "state_cast_interval_reduce": if (id != null) M().CdSub += v / 18; continue;
                        case "state_burst_enhance_rate": case "state_burst_enhance_rate2": case "state_burst_enhance_rate_spec_1":
                            if (id != null) M().CastK /= 1 + Math.Max(0, JueLow(e, s)) / 100.0; continue;
                        case "state_missle_damage_range_add": if (id != null) M().RadiusAdd += v * CELL_JX / 2; continue;
                        case "state_skill_use_range_add": if (id != null) M().RangeK *= 1 + v / 100.0; continue;
                        case "state_skill_persist_time_add": if (id != null) M().DurK *= 1 + v / 100.0; continue;
                        case "state_skill_persist_time_dec": if (id != null) M().DurK *= Math.Max(0.2, 1 - v / 100.0); continue;
                        case "state_mana_cost_reduce": if (id != null) M().MpK *= Math.Max(0, 1 - v / 100.0); continue;
                        case "state_sub1_rate_add": case "state_sub2_rate_add":
                            if (id == null) continue;
                            if (Skills.SKILL[id]?.Debuff?.Chance != null) M().ChanceAdd += v / 100.0; else M().CoefK *= 1 + v / 200.0;
                            continue;
                        case "state_deep_sleep": if (id != null) M().DurK *= 1 + v / 100.0; continue;
                        case "imme_damage_life": if (id != null) M().CoefAdd += v / DMG_REF; continue;
                    }
                    if ((e.Magic == "state_p_attack_percent_add" || e.Magic == "state_m_attack_percent_add") && (!self || e.When == 8))
                    {
                        var sk = id != null ? Skills.SKILL[id] : null;
                        if (sk != null && sk.Coef > 0) { M().CoefK *= 1 + v / 100.0; continue; }
                        if (e.When == 8) { atkP += v / 100.0; continue; }
                    }
                    if (self && e.When == 8)
                    {
                        switch (e.Magic)
                        {
                            case "state_accuracy_percent_adjust": st.AccR *= 1 + v / 100.0; break;
                            case "state_life_max_percent_add": st.HpMax *= 1 + v / 100.0; break;
                            case "state_receive_half_damage": st.HalfDmg = Math.Min(0.5, st.HalfDmg + v / 100.0); break;
                            default: if (e.Magic.EndsWith("_immune")) st.CcRes = Math.Min(Attrs.CAPS.CcRes, st.CcRes + v / 100.0); break;
                        }
                    }
                }
            }
            if (atkP > 0) { st.Patk *= 1 + atkP; st.Matk *= 1 + atkP; }
        }
    }
}
