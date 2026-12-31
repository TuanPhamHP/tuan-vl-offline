// Dòng hiệu quả của chiêu đọc từ số liệu (chủ dự án 23/12/2026: bảng Võ công không ghi tác dụng của Kim Chung Tráo, Vô Ngã…): mỗi trường
// có giá trị của Buff (tăng sức cho mình) hay Debuff (hiệu ứng lên kẻ địch) ra một vế chữ, kèm các tầng chiêu khi lên tầng. Bảng Võ công
// (Runtime/UI/Panels/SkillsPanel.cs) ghép các vế này; test ChieuThieuLamTests quét mọi chiêu để trường nào có số cũng có chữ.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class SkillText
    {
        static string Pct(double v) => Js.Num(Math.Round(Math.Abs(v) * 1000) / 10).Replace('.', ',') + "%";
        static string Num(double v) => Js.Num(Math.Round(v * 10) / 10).Replace('.', ',');
        static string Sign(double v) => v >= 0 ? "+" : "−";
        static bool T(double? x) => x.HasValue && x.Value != 0 && !double.IsNaN(x.Value);

        /// <summary>Mô tả JX2 của chiêu (null nếu client JX2 không có dòng mô tả)</summary>
        public static SkillDesc Jx2Desc(string id) => id != null && SkillDescJx2.ALL.TryGetValue(id, out var d) ? d : null;

        /// <summary>
        /// Các dòng mô tả JX2 ở cấp lv (chủ dự án 24/12/2026: bảng Võ công ghi đúng mô tả, số từng tầng như JX2): mỗi chỗ trống điền số của cấp
        /// đó, cộng phần theo tiềm năng bằng pts(khóa tiềm năng) của người xem (null là không cộng); phần trăm lực đánh ghi "x% lực đánh",
        /// có dmg thì kèm sát thương tính sẵn dmg(x, phần cộng thẳng) trong ngoặc
        /// </summary>
        public static List<string> Jx2Lines(SkillDesc d, double lv, Func<string, double> pts, Func<double, double, string> dmg = null)
        {
            var r = new List<string>(); if (d?.Lines == null) return r;
            int l = (int)Math.Max(1, Math.Round(lv));
            var vals = new string[d.Toks?.Length ?? 0];
            for (int i = 0; i < vals.Length; i++) vals[i] = TokText(d.Toks[i], l, pts, dmg);
            foreach (var ln in d.Lines)
            {
                string t = ln;
                for (int i = vals.Length - 1; i >= 0; i--)
                {
                    // Client ghi "mỗi tiễn [=…] điểm" cho cả chỗ chỉ có phần trăm lực đánh: bỏ chữ "điểm" thừa sau "x% lực đánh"
                    if (PureX(d.Toks[i], l, pts)) t = t.Replace("{" + i + "} điểm", "{" + i + "}");
                    t = t.Replace("{" + i + "}", vals[i]);
                }
                r.Add(t);
            }
            return r;
        }
        static double LvAt(double[] a, int l) => a == null || a.Length == 0 ? 0 : a[Math.Min(l, a.Length) - 1];
        /// <summary>Chỗ trống chỉ có phần trăm lực đánh ở cấp l (X khác 0, Z cộng phần theo tiềm năng bằng 0)</summary>
        static bool PureX(DescTok t, int l, Func<string, double> pts)
        {
            if (t == null || (t.T != null && t.T.Length > 0) || LvAt(t.X, l) == 0) return false;
            double z = LvAt(t.Z, l);
            if (t.K != null && pts != null) foreach (var kv in t.K) z += LvAt(kv.Value, l) * pts(kv.Key);
            return Math.Abs(z) < 1e-6;
        }
        /// <summary>
        /// Trị số một chỗ trống: Z + K·tiềm năng (bỏ phần lẻ như client, Dec thì giữ một chữ số lẻ), có X thì "x% lực đánh + …"; có dmg thì
        /// kèm sát thương tính sẵn của lực đánh người xem: "77% (159–175) lực đánh" (chủ dự án 25/12/2026), có phần cộng thẳng thì ghi
        /// tổng ở cuối "x% lực đánh + z (…)"
        /// </summary>
        public static string TokText(DescTok t, int l, Func<string, double> pts, Func<double, double, string> dmg = null)
        {
            if (t == null) return "?";
            if (t.T != null && t.T.Length > 0) return t.T[Math.Min(l, t.T.Length) - 1];
            double z = LvAt(t.Z, l), x = LvAt(t.X, l);
            if (t.K != null && pts != null) foreach (var kv in t.K) z += LvAt(kv.Value, l) * pts(kv.Key);
            string n = t.Dec ? Num(z) : Js.Num(Math.Truncate(z + (z >= 0 ? 1e-6 : -1e-6)));
            if (x == 0) return n;
            string xp = Js.Num(Math.Truncate(x + 1e-6)) + "%", dv = dmg?.Invoke(x / 100, z);
            if (Math.Abs(z) < 1e-6) return dv != null ? xp + " (" + dv + ") lực đánh" : xp + " lực đánh";
            return xp + " lực đánh + " + n + (dv != null ? " (" + dv + ")" : "");
        }

        /// <summary>Các vế hiệu quả của một tăng sức (Buff) lên bản thân</summary>
        public static List<string> BuffLines(Buff b)
        {
            var r = new List<string>(); if (b == null) return r;
            if (T(b.AtkP)) r.Add($"lực đánh {Sign(b.AtkP.Value)}{Pct(b.AtkP.Value)}");
            if (T(b.Dmg)) r.Add($"lực đánh {Sign(b.Dmg.Value)}{Num(Math.Abs(b.Dmg.Value))} điểm");
            if (T(b.DefP)) r.Add($"phòng thủ {Sign(b.DefP.Value)}{Pct(b.DefP.Value)}");
            if (T(b.Pdef)) r.Add($"ngoại phòng {Sign(b.Pdef.Value)}{Num(Math.Abs(b.Pdef.Value))} điểm");
            if (T(b.Mdef)) r.Add($"nội phòng {Sign(b.Mdef.Value)}{Num(Math.Abs(b.Mdef.Value))} điểm");
            if (T(b.PdefP)) r.Add($"phòng thủ ngoại công {Sign(b.PdefP.Value)}{Pct(b.PdefP.Value)}");
            if (T(b.MdefP)) r.Add($"phòng thủ nội công {Sign(b.MdefP.Value)}{Pct(b.MdefP.Value)}");
            if (T(b.PdefR)) r.Add($"tỉ lệ phòng ngoại công {Sign(b.PdefR.Value)}{Pct(b.PdefR.Value)}");
            if (T(b.MdefR)) r.Add($"tỉ lệ phòng nội công {Sign(b.MdefR.Value)}{Pct(b.MdefR.Value)}");
            if (T(b.ChargeP)) r.Add($"đòn xung kích kế tiếp mạnh thêm {Pct(b.ChargeP.Value)}");
            if (T(b.Dr)) r.Add(b.Dr.Value > 0 ? $"giảm {Pct(b.Dr.Value)} sát thương nhận vào" : $"nhận thêm {Pct(b.Dr.Value)} sát thương");
            if (T(b.HpMaxP)) r.Add($"giới hạn sinh lực +{Pct(b.HpMaxP.Value)}");
            if (T(b.Haste)) r.Add($"tốc đánh (đòn thường) {Sign(b.Haste.Value)}{Pct(b.Haste.Value)}");
            if (T(b.Burst)) r.Add($"tốc xuất chiêu {Sign(b.Burst.Value)}{Pct(b.Burst.Value)}");
            if (T(b.Crit)) r.Add($"chí mạng {Sign(b.Crit.Value)}{Pct(b.Crit.Value)}");
            if (T(b.Dodge)) r.Add($"né tránh {Sign(b.Dodge.Value)}{Pct(b.Dodge.Value)}");
            if (T(b.Speed)) r.Add($"tốc chạy {Sign(b.Speed.Value)}{Pct(b.Speed.Value)}");
            if (T(b.Acc)) r.Add($"chính xác {Sign(b.Acc.Value)}{Num(Math.Abs(b.Acc.Value))}");
            if (T(b.AccP)) r.Add($"chính xác {Sign(b.AccP.Value)}{Pct(b.AccP.Value)}");
            if (T(b.HpRegenP)) r.Add($"hồi {Pct(b.HpRegenP.Value)} sinh lực mỗi giây");
            if (T(b.MpRegenP)) r.Add($"hồi {Pct(b.MpRegenP.Value)} nội lực mỗi giây");
            if (T(b.Shield)) r.Add($"khiên đỡ sát thương bằng {Pct(b.Shield.Value)} lực đánh");
            if (T(b.PShield)) r.Add($"triệt tiêu {Num(b.PShield.Value)} điểm sát thương ngoại công (cộng thêm theo Dẻo Dai), trừ thẳng tới khi hết");
            if (T(b.MpGuard) && T(b.MpGuardK)) r.Add($"nội lực gánh {Pct(b.MpGuard.Value)} sát thương nhận vào, mỗi điểm nội lực chặn {Num(b.MpGuardK.Value)} sát thương");
            if (T(b.Thorns)) r.Add($"phản lại {Pct(b.Thorns.Value)} sát thương nhận vào");
            if (T(b.Pen)) r.Add($"{Pct(b.Pen.Value)} xác suất bỏ qua hoàn toàn phòng thủ đối phương");
            if (T(b.PtPen)) r.Add($"bỏ qua {Pct(b.PtPen.Value)} điểm phòng thủ đối phương");
            if (T(b.IgnDodge)) r.Add($"{Pct(b.IgnDodge.Value)} xác suất bỏ qua né tránh đối phương");
            if (T(b.HalfDmg)) r.Add($"{Pct(b.HalfDmg.Value)} giảm nửa sát thương nhận vào");
            if (T(b.ManaCost)) r.Add($"nội lực tiêu hao {Sign(-b.ManaCost.Value)}{Pct(b.ManaCost.Value)}");
            if (b.Block == true) r.Add("khiên chặn mọi đòn bay của địch");
            if (T(b.LowHp)) r.Add($"sinh lực dưới {Pct(b.LowHp.Value)} thì phòng thủ ngoại công +{Pct(b.LowDefP ?? 0)}, nội công +{Pct(b.LowMdefP ?? 0)}");
            if (T(b.HurtStun)) r.Add($"bị đánh trúng: {Pct(b.HurtStun.Value)} kẻ đánh ngủ {Num(b.HurtStunDur ?? 0)} giây");
            if (T(b.HurtSlow) || T(b.HurtDown)) r.Add($"bị đánh trúng: kẻ đánh chậm {Pct(b.HurtSlow ?? 0)}, giảm công và phòng {Pct(b.HurtDown ?? 0)} trong {Num(b.HurtDur ?? 0)} giây");
            if (T(b.HurtHeal)) r.Add($"bị đánh trúng: {Pct(b.HurtHeal.Value)} hồi sinh lực");
            if (T(b.HurtExtend)) r.Add($"bị đánh trúng: {Pct(b.HurtExtend.Value)} kéo dài hiệu quả");
            if (T(b.HurtAtkSlow)) r.Add($"bị đánh trúng: kẻ đánh giảm tốc ra đòn {Pct(b.HurtAtkSlow.Value)} trong {Num(b.HurtDur ?? 3)} giây");
            if (T(b.KnockHurt)) r.Add($"bị đánh trúng: {Pct(b.KnockHurt.Value)} đẩy lùi kẻ đánh");
            if (T(b.DodgePt)) r.Add($"né tránh +{Num(b.DodgePt.Value)} điểm");
            if (T(b.InCut)) r.Add($"độc và hiệu ứng xấu trên thân ngắn đi {Pct(b.InCut.Value)}");
            if (T(b.OutExt)) r.Add($"hiệu ứng mình gây dài thêm {Pct(b.OutExt.Value)}");
            if (T(b.AssistK)) r.Add($"hiệu quả tăng sức tự tung {Sign(b.AssistK.Value)}{Pct(b.AssistK.Value)}");
            if (T(b.RepairT)) r.Add($"ngồi vận công, mỗi {Num(b.RepairT.Value)} giây hồi 1 độ bền {(b.RepairSlot == "weapon" ? "vũ khí" : "món y phục thấp nhất")}, tốn 1 Tinh Thiết");
            if (T(b.Slow)) r.Add($"bản thân đi chậm {Pct(b.Slow.Value)}");
            if (T(b.Dps)) r.Add($"gây {Pct(b.Dps.Value)} lực đánh mỗi giây");
            if (!string.IsNullOrEmpty(b.Basic)) r.Add($"đòn thường thành {Skills.SKILL[b.Basic]?.Name ?? b.Basic}");
            if (T(b.Immune)) r.Add(b.Immune >= 1 ? "miễn dịch mọi trạng thái xấu" : $"{Pct(b.Immune.Value)} miễn dịch trạng thái xấu");
            if (T(b.CcStun)) r.Add($"kháng choáng {Pct(b.CcStun.Value)}");
            if (T(b.CcRoot)) r.Add($"kháng định thân {Pct(b.CcRoot.Value)}");
            if (T(b.CcKnock)) r.Add($"kháng đánh lui {Pct(b.CcKnock.Value)}");
            if (T(b.CcSlow)) r.Add($"giảm {Pct(b.CcSlow.Value)} ảnh hưởng của làm chậm");
            if (b.Procs != null) foreach (var pr in b.Procs) { var t = ProcText(pr); if (t != null) r.Add(t); }
            if (T(b.MShield)) r.Add($"triệt tiêu {Num(b.MShield.Value)} điểm sát thương nội công, trừ thẳng tới khi hết");
            if (b.Inv == true) r.Add("vô địch");
            if (b.Stealth == true) r.Add("tàng hình, quái không thấy");
            if (T(b.MaxDmgP)) r.Add($"tỉ lệ sát thương tối đa +{Pct(b.MaxDmgP.Value)}");
            if (T(b.RandElem)) r.Add("mỗi đòn mang ngũ hành ngẫu nhiên");
            if (T(b.AtkTrans)) r.Add($"{Pct(b.AtkTrans.Value)} sát thương ngoại công tính như nội công");
            if (T(b.YinP)) r.Add($"{Pct(b.YinP.Value)} lực đánh mang hiệu quả thuộc tính âm");
            if (T(b.InvEvery)) r.Add($"cứ {Num(b.InvEvery.Value)} giây bản thân và đồng đội gần vô địch {Num(b.InvDur ?? 1)} giây" + (T(b.InvMana) ? $", giảm {Pct(b.InvMana.Value)} nội lực tiêu hao" : ""));
            if (b.Aura != null) r.Add($"cứ {Num(b.AuraEvery ?? 3)} giây đánh kẻ địch quanh thân {Num(b.AuraR ?? 3)} ô");
            if (b.MoveDel == true) r.Add("bước đi thì mất");
            if (b.AtkDel == true) r.Add("ra đòn thì mất");
            else if (b.CastDel == true) r.Add("tung chiêu khác thì mất");
            return r;
        }

        /// <summary>Vế của một hiệu ứng kích hoạt gắn theo tăng sức (Buff.Procs); xác suất 0 ở cấp này thì không in</summary>
        static string ProcText(ProcLine pr)
        {
            if (!(pr.Chance > 0)) return null; string ch = pr.Chance >= 1 ? "" : $"{Pct(pr.Chance)} ";
            switch (pr.Kind)
            {
                case "atkslow": return $"đánh trúng {ch}làm chậm đòn đối phương {Pct(pr.V)} trong {Num(pr.Dur)} giây";
                case "slow": return $"đánh trúng {ch}làm chậm đối phương {Pct(pr.V)} trong {Num(pr.Dur)} giây";
                case "poison": return $"đánh trúng {ch}tẩm độc {Num(pr.Dur)} giây";
                case "push": return $"đánh trúng {ch}đánh lui đối phương";
                case "root": return $"đánh trúng {ch}định thân đối phương {Num(pr.V)} giây";
                case "stun": return $"đánh trúng {ch}choáng đối phương {Num(pr.V)} giây";
                default: return null;
            }
        }
        static readonly string[] K_WHAT = { "lực đánh", "ngoại phòng", "nội phòng", "chính xác", "tốc đánh (đòn thường)", "tỉ lệ sát thương tối đa", "lực đánh", "hồi nội lực mỗi giây", "tốc xuất chiêu" };
        /// <summary>Các vế trị số theo thuộc tính (SkillDef.PassiveK, BuffK): "ngoại phòng cộng thêm 70% Dẻo Dai"</summary>
        public static List<string> KLines(JsMap<double> k)
        {
            var r = new List<string>(); if (k == null) return r;
            foreach (var kv in k)
                if (kv.Value > 0 && Skills.SplitK(kv.Key, out int st, out int ai))
                    r.Add(st == Skills.K_HASTE || st == Skills.K_BURST || st == Skills.K_MAXDMG || st == Skills.K_ATKP || st == Skills.K_MPREGEN ? $"{K_WHAT[st]} cộng thêm {Js.Num(Math.Round(kv.Value * 10000) / 100).Replace('.', ',')}% mỗi điểm {Attrs.ATTRS[Attrs.ATTR_IDS[ai]].Name}"
                        : $"{K_WHAT[st]} cộng thêm {Pct(kv.Value)} {Attrs.ATTRS[Attrs.ATTR_IDS[ai]].Name}");
                else if (kv.Value > 0) { var t = KLine(k, kv.Key, kv.Value); if (t != null) r.Add(t); }
            return r;
        }
        /// <summary>Vế theo tiềm năng không thuộc K_STATS: phần thêm của hiệu ứng khi bị đánh (Phồn Hoa Mậu), phòng theo phần phòng của tiềm năng (Kim Cang Bất Hoại)</summary>
        static string KLine(JsMap<double> k, string key, double v)
        {
            int dot = key.IndexOf('.'); if (dot < 0) return null; string f = key.Substring(0, dot), a = key.Substring(dot + 1);
            if (a == "cap" || !Attrs.ATTRS.TryGet(a, out var ad)) return null;
            string per = Js.Num(Math.Round(v * 10000) / 100).Replace('.', ',') + "%", cap = k.TryGet(f + ".cap", out var c) ? $", tối đa {Pct(c)}" : "";
            switch (f)
            {
                case "hurtslow": return $"kẻ đánh trúng bị làm chậm thêm {per} mỗi điểm {ad.Name}{cap}";
                case "hurtatkslow": return $"kẻ đánh trúng giảm tốc ra đòn thêm {per} mỗi điểm {ad.Name}{cap}";
                case "dr": return $"giảm sát thương nhận vào {per} mỗi điểm {ad.Name}{cap}";
                case "speed": return $"tốc chạy cộng thêm {per} mỗi điểm {ad.Name}{cap}";
                case "hpmaxp": return $"giới hạn sinh lực cộng thêm {per} mỗi điểm {ad.Name}{cap}";
                case "ccroot": return $"kháng định thân thêm {per} mỗi điểm {ad.Name}{cap}";
                case "ccknock": return $"kháng đánh lui thêm {per} mỗi điểm {ad.Name}{cap}";
                case "ccstun": return $"kháng choáng thêm {per} mỗi điểm {ad.Name}{cap}";
                case "ccslow": return $"giảm ảnh hưởng làm chậm thêm {per} mỗi điểm {ad.Name}{cap}";
                case "mdefof": return $"nội phòng cộng thêm {Pct(v)} điểm phòng tính theo {ad.Name}";
                case "pdefof": return $"ngoại phòng cộng thêm {Pct(v)} phần ngoại phòng do {ad.Name} tạo ra";
                default: return null;
            }
        }

        /// <summary>Các vế lên tổ đội: tăng sức lên đồng đội gần (SkillDef.AllyR), liên kết sinh lực (LinkP)</summary>
        public static List<string> TeamLines(SkillDef s)
        {
            var r = new List<string>(); if (s == null) return r;
            if (T(s.AllyR)) r.Add($"tăng sức lên cả đồng đội trong {Num(s.AllyR.Value)} ô");
            if (T(s.LinkP)) r.Add($"liên kết sinh lực {Num(s.LinkDur ?? 10)} giây với đồng đội trong {Num(s.LinkR ?? 5)} ô: người mang bị đánh thì {Pct(s.LinkP.Value)} sát thương chia đều cho đồng đội gần đó");
            return r;
        }

        /// <summary>Các vế hiệu ứng lên kẻ địch (Debuff), kèm xác suất và thời gian</summary>
        public static List<string> DebuffLines(Buff b)
        {
            var r = new List<string>(); if (b == null) return r;
            if (b.Sleep == true) r.Add("ngủ (bị đánh thì tỉnh)");
            else if (b.Stun == true) r.Add("choáng");
            if (b.Bleed == true) r.Add("chảy máu");
            if (b.Silence == true) r.Add("phong chiêu (chỉ đánh thường được)");
            if (T(b.HitHpPct)) r.Add($"mất {Pct(b.HitHpPct.Value)} sinh lực tối đa");
            if (b.Root == true && T(b.Cage)) r.Add($"nhốt trong lưới bán kính {Num(b.Cage.Value)} ô, độ bền {Num(b.CageHp ?? 0)}" + (T(b.CageHpK) ? $" cộng {Num(b.CageHpK.Value)} mỗi điểm {Attrs.ATTRS["coluc"].Name} của người đặt bẫy" : "") + ", đánh rách lưới thì thoát");
            else if (b.Root == true) r.Add("định thân");
            if (b.NoQg == true) r.Add("phong tỏa khinh công");
            if (T(b.Slow)) r.Add($"làm chậm bước chạy {Pct(b.Slow.Value)}");
            if (T(b.AtkSlow)) r.Add(b.AtkSlow.Value > 0 ? $"giảm tốc ra đòn {Pct(b.AtkSlow.Value)}" : $"đối phương ra đòn nhanh hơn {Pct(b.AtkSlow.Value)}");
            if (T(b.Curse)) r.Add($"mỗi giây {Pct(b.Curse.Value)} rơi vào trạng thái ngẫu nhiên (choáng, ngủ, định thân, chảy máu) {Num(b.CurseDur ?? 2)} giây");
            if (T(b.CastHurt)) r.Add($"mỗi lần tự ra đòn mất {Pct(b.CastHurt.Value)} sinh lực tối đa" + (T(b.CastHurtAtk) ? $" cộng {Pct(b.CastHurtAtk.Value)} lực đánh người tung" : "") + (T(b.CastHurtFlat) ? $" cộng {Num(b.CastHurtFlat.Value)} điểm" : "") + " (không kết liễu, thủ lĩnh không bị)");
            if (T(b.DefP)) r.Add($"phòng thủ đối phương {Sign(b.DefP.Value)}{Pct(b.DefP.Value)}");
            if (T(b.PdefP)) r.Add($"phòng thủ ngoại công đối phương {Sign(b.PdefP.Value)}{Pct(b.PdefP.Value)}");
            if (T(b.MdefP)) r.Add($"phòng thủ nội công đối phương {Sign(b.MdefP.Value)}{Pct(b.MdefP.Value)}");
            if (T(b.Pdef)) r.Add($"điểm ngoại phòng đối phương {Sign(b.Pdef.Value)}{Num(Math.Abs(b.Pdef.Value))}");
            if (T(b.Mdef)) r.Add($"điểm nội phòng đối phương {Sign(b.Mdef.Value)}{Num(Math.Abs(b.Mdef.Value))}");
            if (T(b.PdefR)) r.Add($"tỉ lệ phòng ngoại công đối phương {Sign(b.PdefR.Value)}{Pct(b.PdefR.Value)}");
            if (T(b.MdefR)) r.Add($"tỉ lệ phòng nội công đối phương {Sign(b.MdefR.Value)}{Pct(b.MdefR.Value)}");
            if (T(b.ArmorDec)) r.Add($"xuyên hộ giáp {Num(b.ArmorDec.Value)} điểm (đòn giữa người với người)");
            if (T(b.AtkP)) r.Add($"lực đánh đối phương {Sign(b.AtkP.Value)}{Pct(b.AtkP.Value)}");
            if (T(b.Dr)) r.Add(b.Dr.Value < 0 ? $"đối phương nhận thêm {Pct(b.Dr.Value)} sát thương" : $"đối phương giảm {Pct(b.Dr.Value)} sát thương nhận vào");
            string dotWhen = (b.MoveOnly == true ? " khi di chuyển" : "") + (b.NeedBleed == true ? " khi đang chảy máu" : "");
            if (T(b.Dps)) r.Add($"mất máu {Pct(b.Dps.Value)} lực đánh mỗi giây" + dotWhen);
            if (T(b.DpsFlat)) r.Add($"mất {Num(b.DpsFlat.Value)} điểm sinh lực mỗi giây" + dotWhen);
            if (T(b.DpsHpP)) r.Add($"mất {Pct(b.DpsHpP.Value)} sinh lực tối đa mỗi giây" + dotWhen);
            if (b.NoKill == true && (T(b.Dps) || T(b.DpsFlat) || T(b.DpsHpP))) r.Add("không gây tử vong");
            if (b.NoElem == true) r.Add("phòng ngự ngũ hành của đối phương thành không thuộc tính (không tương khắc, không kháng)");
            if (T(b.Acc)) r.Add($"chính xác đối phương {Sign(b.Acc.Value)}{Num(Math.Abs(b.Acc.Value))}");
            if (T(b.AccP)) r.Add($"chính xác đối phương {Sign(b.AccP.Value)}{Pct(b.AccP.Value)}");
            // Ấn chờ (Buff.Wound): nằm trên đối phương trong thời gian của ấn, đối phương bị chảy máu thì ấn phát hiệu ứng của nó
            var wl = b.Wound != null ? DebuffLines(b.Wound) : null;
            string seal = wl != null && wl.Count > 0 ? $"ấn chờ {Num(b.Dur)} giây, đối phương bị chảy máu thì ấn phát: " + string.Join(", ", wl) : null;
            if (r.Count == 0) return seal != null ? new List<string> { seal } : r;
            string head = T(b.Chance) ? $"{Pct(b.Chance.Value)} " : "";
            string tail = b.Dur > 0 ? $" trong {Num(b.Dur)} giây" : "";
            var res = new List<string> { head + string.Join(", ", r) + tail };
            if (seal != null) res.Add(seal);
            return res;
        }

        /// <summary>Các vế hiệu quả riêng của một tầng chiêu (khối "Chiêu 1: tên" của bảng Võ công): lực đánh tăng, hiệu ứng xấu của tầng</summary>
        public static List<string> UpParts(SkillUp u)
        {
            var parts = new List<string>(); if (u == null) return parts;
            // Hệ số của chính đòn ở tầng này so với đòn gốc; tầng yếu hơn ghi rõ "so với đòn gốc" để khỏi đọc thành giảm công của địch
            // Tầng chỉ thay thức cuối của chiêu (JX2): K là hệ số của thức đó so với thức gốc
            if (Math.Abs(u.K - 1) > 1e-9) parts.Add(u.K >= 1 ? $"thức cuối lực tấn công tăng {Pct(u.K - 1)}" : $"thức cuối lực tấn công giảm {Pct(u.K - 1)} so với thức gốc");
            parts.AddRange(DebuffLines(u.Debuff));
            parts.AddRange(UpMore(u));
            if (parts.Count == 0) parts.Add("đòn mạnh hơn");
            return parts;
        }

        /// <summary>Các vế thêm của tầng: lực đánh tối đa, phần tiềm năng, phá phòng, đánh lan, tăng sức của tầng, hiệu ứng riêng của tầng</summary>
        static List<string> UpMore(SkillUp u)
        {
            var r = new List<string>();
            if (u.MaxAtk) r.Add("lực đánh lấy mức tối đa");
            if (u.AttrK != null) foreach (var kv in u.AttrK) if (kv.Value > 0 && Attrs.ATTRS.Has(kv.Key)) r.Add($"cộng thêm {Num(kv.Value)} mỗi điểm {Attrs.ATTRS[kv.Key].Name}");
            if (u.DefAdd > 0) r.Add($"phá phòng thêm {Num(u.DefAdd * 100)}");
            if (u.Flat > 0) r.Add($"cộng {Num(u.Flat)} điểm sát thương");
            if (u.WpnMul > 0 && Math.Abs(u.WpnMul - 1) > 1e-6) r.Add($"phần công vũ khí gấp {Num(u.WpnMul)}");
            if (u.SplashK > 0) r.Add($"đánh lan {Pct(u.SplashK)} lực đánh quanh mục tiêu" + (u.Push > 0 ? $", đẩy lùi {Num(u.Push)} ô" : ""));
            if (u.Buff != null) { r.AddRange(BuffLines(u.Buff)); if (u.Buff.Dur > 0) r.Add($"duy trì {Num(u.Buff.Dur)} giây"); }
            if (u.Extra != null) r.AddRange(DebuffLines(u.Extra));
            return r;
        }
        /// <summary>Dòng tầng chiêu: "lên tầng 2 (tên, 15% ở cấp này cộng May Mắn): lực đánh +25%, 50% choáng trong 2 giây"</summary>
        public static List<string> UpLines(SkillDef s, double lv = 0)
        {
            var r = new List<string>(); if (s?.Ups == null) return r;
            for (int i = 0; i < s.Ups.Length; i++)
            {
                var u = s.Ups[i]; var parts = new List<string>();
                if (Math.Abs(u.K - 1) > 1e-9) parts.Add($"lực đánh {Sign(u.K - 1)}{Pct(u.K - 1)}");
                parts.AddRange(DebuffLines(u.Debuff));
                parts.AddRange(UpMore(u));
                double pr = lv > 0 ? u.At(lv) : 0;
                string when = pr > 0 ? $"{Pct(pr)} ở cấp này, cộng May Mắn" : "theo May Mắn";
                r.Add($"lên tầng {i + 2} ({u.Name}, {when}): " + (parts.Count > 0 ? string.Join(", ", parts) : "đòn mạnh hơn"));
            }
            return r;
        }
    }
}
