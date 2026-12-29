// Đồ nghề ngoài bộ chiêu của người chơi ảo đang PK (bộ não chung PkMind, docs/thiet-ke/pk-ai.md mục 2): dòng kích hoạt của đồ, tụ khí Võ Tông,
// cổ trùng Ngũ Độc, bẫy Đường Môn, mật tịch và yếu quyết khảm theo hạng (Data/FighterBuild.TIERS BookS, BookPg). Yếu quyết chọn trong các yếu
// quyết của nhánh có hiệu ứng sửa chiêu mà nhân vật đã học, không trùng chiêu loại trừ, như người chơi tự khảm; hiệu lực tính đúng công thức
// BuildJue của người chơi (trị số gốc × dòng hỗ trợ của cuốn + hỗ trợ mật tịch của đồ, chia 100). Trạng thái nằm trong PkMind của từng người.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Bộ não PK của từng người chơi ảo đang đánh (theo Actor.Id)</summary>
        readonly Dictionary<double, PkMind> pkMinds = new Dictionary<double, PkMind>();
        /// <summary>Cổ trùng của mọi người chơi ảo (Actor.Id), để Hit, ApplyDamage nhận ra nhanh</summary>
        readonly HashSet<double> pkPets = new HashSet<double>();
        /// <summary>Bộ não PK của a; null là a không phải người chơi ảo đang PK</summary>
        PkMind PkOf(Actor a) => a != null && pkMinds.Count > 0 && pkMinds.TryGetValue(a.Id, out var k) ? k : null;
        /// <summary>Gắn bộ não mới cho a (thay bộ cũ nếu có)</summary>
        // Dòng chỉnh chiêu của đồ đang mặc vào bảng chỉnh chiêu ngay từ đầu (Game.GearMods.cs), để đường dựng không gọi PkJue cũng có
        PkMind PkNew(Actor a, Char c)
        {
            var k = new PkMind { Id = a.Id, Char = c, Branch = c?.Branch, Plan = PkPlans.Of(c?.Branch), Rng = new Rng((uint)(a.Id * 7919 + 13)) };
            GearModsTo(k.JueMods, c); pkMinds[a.Id] = k; return k;
        }
        /// <summary>Bỏ bộ não của a (hết trận, bot rời đi): dọn cổ trùng, khúc đàn</summary>
        void PkDrop(Actor a) { var k = PkOf(a); if (k == null) return; PkPetsClear(k); PkSongStop(a, k); pkMinds.Remove(a.Id); }

        /// <summary>Dựng dòng kích hoạt từ nhân vật: dòng đồ, dòng cố định của mẫu, thưởng bộ đang bật, chiêu khai báo Procs</summary>
        void PkProcsBuild(PkMind k, Char c)
        {
            var duelProcs = k.Procs; duelProcs.Clear(); if (c == null) return;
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
                foreach (var kv in cnt) { int on = Jx2Attrs.SuitOn(kv.Key, kv.Value); for (int j = 0; j < on; j++) Jx2Attrs.AddProcs(Jx2Attrs.SuitLive(kv.Key, j), duelProcs); }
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

        /// <summary>Gieo dòng kích hoạt của người chơi ảo foe lúc on ("hit" nó đánh trúng other, "hurt" bị other đánh trúng) bằng RNG riêng</summary>
        void PkProcs(PkMind k, Actor foe, Actor other, string t, string on)
        {
            var rng = k.Rng;
            for (int i = 0; i < k.Procs.Count; i++)
            {
                var pr = k.Procs[i]; if (foe.Hp <= 0 || other.Hp <= 0) return;
                if ((pr.On ?? "hit") != on || !rng.Chance(pr.Chance)) continue;
                ApplyProc(pr, other, t, foe);
            }
        }

        /* ---------------- Tụ khí Võ Tông (luật như Game.Qi.cs của người chơi) ---------------- */

        /// <summary>Chiêu tụ khí (Thất Bảo Chiếu Pháp) trong bộ; null là nhánh không tụ khí</summary>
        static SkillDef PkGather(PcState s) { foreach (var k in s.Kit) if (k.Gather) return k; return null; }
        /// <summary>Ô tối đa: cấp Thất Bảo, không quá QI_CAP</summary>
        static double PkQiMax(PkMind k, PcState s) { var g = PkGather(s); return g == null ? 0 : Math.Min(Skills.QI_CAP, k.Lv.TryGetValue(g.Id, out var l) ? l : 1); }
        /// <summary>Chiêu nối được: không cần chiêu trước, hay vừa ra một chiêu trong After và cửa sổ còn mở (ChainOpen của người chơi)</summary>
        static bool PkChainOpen(PkMind k, SkillDef sd) => sd.After == null || (k.ChainT > 0 && k.LastLink != null && Array.IndexOf(sd.After, k.LastLink) >= 0);
        /// <summary>Chiêu dùng được về tụ khí: đủ ô, chuỗi mở (bot không có bộ não thì không xét)</summary>
        // Chiêu trấn phái (SkillDef.Sk) cần đủ sát khí của người chơi ảo (PkMind.Sk); không có bộ não thì không tung (Game.SatKhi.cs)
        static bool PkQiOk(PkMind k, SkillDef sd) => k == null ? !(sd.Sk > 0) : (!(sd.Qi > 0) || k.Qi >= sd.Qi) && PkChainOpen(k, sd) && (!(sd.Sk > 0) || k.Sk >= sd.Sk)
            // Luật chiêu theo ngựa như người chơi (Mounts.HorseRule): Dương Gia cưỡi chiến mã mới ra chiêu Horse 2, chiêu Horse 1 không ra khi cưỡi
            && (sd.Horse == null || Mounts.HorseRule(Mounts.RideOf(k.Char), sd) == null);

        static readonly string[] DQ_FIST = { "jx35", "jx38", "jx41" }, DQ_KICK = { "jx36", "jx39", "jx42" };
        /// <summary>
        /// Chọn chiêu cho đấu thủ tụ khí như Bot.FightQi: Huệ Nhãn khi đủ 4 ô, trong cửa sổ nối thì lên tầng kế (đường quyền, không được thì đường
        /// cước), không thì mở bằng tầng 1, thiếu ô thì vận; null là để cách chọn chung lo (đòn thường, chiêu khác)
        /// </summary>
        SkillDef PkQiPick(Actor m, PkMind km, PcState s, Actor t, double dist)
        {
            var g = PkGather(s); if (g == null || km == null) return null;
            SkillDef K(string id) { foreach (var k in s.Kit) if (k.Id == id && s.Cds[k.Id] <= 0 && m.Mp >= FoeMp(m, k) && PkQiOk(km, k)) return k; return null; }
            var hue = K("jx37"); if (hue != null && km.Qi >= 4 && !m.Buffs.Exists(b => b.Id == "jx37")) return hue;
            if (km.ChainT > 0 && km.ChainTier >= 1 && km.ChainTier < 3) { int i = (int)km.ChainTier; var n = K(DQ_FIST[i]) ?? K(DQ_KICK[i]); if (n != null) return n; }
            // Ngoài cửa sổ nối: đủ ô cho cả chuỗi (1 + 2 + 2) mới mở; thiếu thì vận trước khi đối thủ còn ở xa hay đang dính khống chế
            if (km.Qi < Math.Min(5, PkQiMax(km, s)) && (dist > 3.5 || HeldLeft(t) > 0.8) && s.Cds[g.Id] <= 0 && m.Mp >= FoeMp(m, g)) return g;
            var first = K(DQ_FIST[0]) ?? K(DQ_KICK[0]); if (first != null) return first;
            if (km.Qi < PkQiMax(km, s) && s.Cds[g.Id] <= 0 && m.Mp >= Skills.QiMp(km.Qi + 1)) return g;
            return null;
        }

        /// <summary>Ra đòn chiêu tụ khí (lúc bắt đầu): trừ ô, mở cửa sổ nối tính từ lúc dứt động tác (ChainStart của người chơi)</summary>
        static void PkQiCast(PkMind k, SkillDef sk, double castDur)
        {
            if (k == null) return;
            if (sk.Qi > 0) k.Qi = Math.Max(0, k.Qi - sk.Qi.Value);
            if (sk.Sk > 0) k.Sk = Math.Max(0, k.Sk - sk.Sk.Value);
            if (Tr(sk.Link)) { k.LastLink = sk.Id; k.ChainTier = sk.Chain ?? 0; k.ChainT = sk.Link.Value + castDur; }
        }

        /// <summary>Vận Thất Bảo tới mốc: thêm một ô, có xác suất thêm ô nữa theo cấp chiêu (Skills.QiExtraP), RNG riêng</summary>
        static void PkGatherHit(PkMind k, PcState s, SkillDef g)
        {
            double lv = k.Lv.TryGetValue(g.Id, out var l) ? l : 1;
            k.Qi = Math.Min(PkQiMax(k, s), k.Qi + 1 + (k.Rng.Chance(Skills.QiExtraP(lv)) ? 1 : 0));
        }

        /* ---------------- Cổ trùng của người chơi ảo Ngũ Độc (như cổ trùng của người chơi, nằm trong Mobs để đánh đối thủ) ---------------- */

        static readonly MobDef DUEL_PET = new MobDef { Id = "dauthu_cotrung", Name = "Cổ trùng", Elem = "vo", Hp = 1, Atk = 1, Spd = 5, Range = 1.2, AtkCd = 1, Xp = 0, Aggro = 14, Look = new Look { Body = "worm", C1 = "#7a4fb0", C2 = "#3a2460", C3 = "#d9c2ff", Scale = 1 } };
        /// <summary>Cổ trùng của người chơi ảo (chuột chọn, auto nhắm như quái; chết không cho kinh nghiệm, đồ)</summary>
        public bool IsPkPet(Actor a) => a != null && pkPets.Count > 0 && pkPets.Contains(a.Id);

        /// <summary>
        /// Gọi thú như chiêu gọi thú của người chơi (ResolveBeat "summon"): bỏ thú cũ, gọi Count con cạnh đấu thủ, công theo công của đấu thủ × hệ số
        /// chiêu × (1 + độc sát 60%), sinh lực 30% của đấu thủ, sống 25 giây
        /// </summary>
        void PkSummon(Actor m, PkMind k, SkillDef sd, double co, Actor t)
        {
            PkPetsClear(k);
            for (int i = 0; i < (int)(sd.Count ?? 1); i++)
            {
                double a = i * 2.1 + m.Dir; var at = PathFind.NearestFree(Map, new Pt(m.X + JsMath.Cos(a), m.Y + JsMath.Sin(a))); double sx = at?.X ?? m.X, sy = at?.Y ?? m.Y;
                var pet = MkMob(DUEL_PET, m.Lvl, sx, sy, false, false);
                double pa = Atk(m, DmgOf(sd)) * co * (1 + m.St.DotP * 0.6); var st = CloneStats(m.St);
                st.Patk = pa; st.Matk = pa; st.HpMax = m.St.HpMax * 0.3; st.Speed = 5; st.Leech = 0; st.Haste = 0; st.DodgeR = 300;
                pet.St = st; pet.Hp = st.HpMax; pet.R = 0.22; pet.Life = 25; pet.Name = "Cổ trùng";
                pet.Home = new Pt(t.X, t.Y); Mobs.Add(pet); k.Pets.Add(pet.Id); pkPets.Add(pet.Id); Aggro(pet, t);
            }
        }

        /// <summary>Mỗi nhịp: thú hết giờ, đã gục thì bỏ khỏi Mobs; thú còn sống luôn nhắm đối thủ t của chủ</summary>
        void PkPetsTick(PkMind k, Actor t, double dt)
        {
            if (k.Pets.Count == 0) return;
            for (int i = Mobs.Count - 1; i >= 0; i--)
            {
                var a = Mobs[i]; if (!k.Pets.Contains(a.Id)) continue;
                a.Life = (a.Life ?? 0) - dt; if (t != null) a.Home = new Pt(t.X, t.Y);
                if (a.Life <= 0 || a.Hp <= 0 || a.State == "dead") { k.Pets.Remove(a.Id); pkPets.Remove(a.Id); Mobs.RemoveAt(i); continue; }
                if (t != null && (!Tr(a.Target) || a.Returning == true)) { a.Returning = false; Aggro(a, t); }
            }
        }

        /// <summary>Bỏ mọi thú của k (gọi thú mới, hết trận)</summary>
        void PkPetsClear(PkMind k) { if (k.Pets.Count == 0) return; Mobs.RemoveAll(x => k.Pets.Contains(x.Id)); foreach (var id in k.Pets) pkPets.Remove(id); k.Pets.Clear(); }

        /* ---------------- Bẫy Đường Môn (PlaceTrap như người chơi, friendly false kích lên người chơi) ---------------- */

        /// <summary>Số bẫy của chiêu id m đang đặt</summary>
        int PkTraps(Actor m, string id) { int n = 0; foreach (var z in Zones) if (z.Trap && z.Owner == m.Id && z.Skill?.Id == id) n++; return n; }

        /// <summary>
        /// Mật tịch theo hạng: chọn tối đa BookPg yếu quyết của nhánh (điểm = số hiệu ứng sửa chiêu, tăng công lên chiêu đã học, chiêu chủ lực
        /// nặng gấp đôi), không trùng chiêu loại trừ (JueDef.Excl); áp phần sửa chiêu vào k.JueMods, phần tăng công, chỉ số thường trực vào st như
        /// BuildJue; trước đó cộng dòng chỉnh chiêu của đồ đang mặc (Game.GearMods.cs). Chưa nạp bảng mật tịch (Jx2Books) hay hạng không mang sách
        /// thì chỉ có phần của đồ
        /// </summary>
        void PkJue(PkMind k, Char c, Stats st, int tier)
        {
            var duelJueMods = k.JueMods; var DuelJues = k.Jues; duelJueMods.Clear(); DuelJues.Clear();
            // Dòng chỉnh chiêu của đồ đang mặc (dòng bộ, dòng cố định; Game.GearMods.cs) như BuildJue của người chơi, có cả khi không mang sách
            GearModsTo(duelJueMods, c);
            var t = FighterBuild.TIERS[Math.Max(0, Math.Min(FighterBuild.TIERS.Length - 1, tier))];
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
                        case "state_missle_damage_range_add": if (id != null) M().RadiusAdd += v * RANGE_JX; continue;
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
