// Thuốc theo JX2 (chủ dự án chốt 29/12/2026, docs/thiet-ke/kinh-te.md mục 3.1): uống, chọn bình, giãn cách khi PK, bình của người chơi ảo và
// đồng đội. Bảng thuốc ở Economy.POTS; hồi dần chạy trong TickBuffs (Buff.HotHp, HotMp). Thế Lực Hồi Khí Đan giữ MpCd riêng (Game.TheLuc.cs).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Giãn cách còn lại và giãn cách lúc đặt (giây) theo dòng thuốc (Economy.PotKindIx); chỉ uống lúc PK mới đặt</summary>
        readonly double[] potCd = new double[4], potCdMax = new double[4];

        /// <summary>
        /// Đang ở trạng thái PK của thuốc: lôi đài, đang bật PK (chế độ khác Luyện công), chiến trường. Lúc này bình có bộ PK hồi theo phần
        /// trăm và chịu giãn cách dài; đánh quái thì hồi theo điểm, không giãn cách (chủ dự án chốt 29/12/2026)
        /// </summary>
        public bool PotPk => Duel != null || InArena || Bf != null || PkMode != "luyen";
        /// <summary>Hệ số thuốc nội lực của người chơi theo tâm pháp nền của nhánh (Economy.MpPotK)</summary>
        public double PotMpK => Economy.MpPotK(C.Branch);
        /// <summary>Giây giãn cách còn lại của dòng k (0 là uống được), và giãn cách lúc đặt (vẽ vòng trên nút)</summary>
        public double PotCdLeft(string k) { int i = Economy.PotKindIx(k); return i >= 0 ? potCd[i] : 0; }
        public double PotCdFull(string k) { int i = Economy.PotKindIx(k); return i >= 0 ? potCdMax[i] : 0; }

        /// <summary>
        /// Nội lực v hồi từ nguồn ngoài cho người a, nhân 1 + tăng hồi phục nội lực nhận được (Stats.MpHealIn của Khí Hải; chủ dự án chốt 29/12/2026).
        /// Áp như nhau cho người chơi, đồng đội, người chơi ảo, đấu thủ; quái để 0 nên giữ nguyên số. Nguồn ngoài: thuốc hồi dần (Buff.HotMp), Hồi Khí
        /// Đan Tiểu Thế Giới, bùa hồi nội lực mỗi giây của chiêu (Buff.MpRegenP: Độ Nguyên Quyết, Khất Thiên Thảo Địa), hút nội lực, hạ địch hồi nội lực,
        /// rương phó bản, vòng sáng trợ thủ Lương Sơn. Không nhân vào hồi nội lực tự nhiên (Stats.MpRegen, Khí Hải đã có phần cộng thẳng riêng), hồi
        /// khi nghỉ, hồi ngoài trận của bot (Bots.OUT_REGEN) và hồi ở doanh trại chiến trường (ChienTruong.CAMP_REGEN): đó là hồi theo chỗ đứng, trạng
        /// thái, không phải thuốc hay chiêu [Đ]; hồi đầy (Cửu Chuyển, hồi sinh, lên cấp, vào phó bản) cũng không cần nhân
        /// </summary>
        static double MpIn(Actor a, double v) => v * (1 + a.St.MpHealIn);
        /// <summary>Cộng nội lực hồi từ nguồn ngoài (MpIn) cho người a, kẹp ở nội lực tối đa</summary>
        static void GainMp(Actor a, double v) => a.Mp = Math.Min(a.St.MpMax, a.Mp + MpIn(a, v));

        void TickPotCds(double dt) { for (int i = 0; i < potCd.Length; i++) if (potCd[i] > 0) potCd[i] = Math.Max(0, potCd[i] - dt); }
        void ClearPotCds() { Array.Clear(potCd, 0, potCd.Length); }

        /// <summary>Hiệu ứng thuốc dòng k đang chạy trên người a (cùng nhóm hiệu lực 199, 198, 197 của server: uống bình mới là thay bình cũ)</summary>
        static Buff PotBuff(Actor a, string k)
        {
            string id = "thuoc-" + k; var bs = a.Buffs;
            for (int i = 0; i < bs.Count; i++) if (bs[i].Id == id && bs[i].T > 0) return bs[i];
            return null;
        }

        /// <summary>Vì sao chưa uống được bình dòng k cấp t + 1 lúc này; null là uống được</summary>
        public string PotWhy(string k, int t)
        {
            var d = Economy.Pot(k, t); if (d == null) return "Không có loại thuốc này.";
            if (Dead) return "Đang trọng thương.";
            var row = C.Pots?[k]; if (row == null || t >= row.Count || !(row[t] > 0)) return "Không còn " + d.Name + " trong hành trang.";
            int ix = Economy.PotKindIx(k);
            if (PotPk && potCd[ix] > 0) return $"{Economy.POT_KIND_NAME[k]} đang giãn cách khi PK, chờ {Js.Grp(Math.Ceiling(potCd[ix]))} giây.";
            // Lôi đài: mỗi bên uống tối đa Arena.POTS bình hồi sinh lực mỗi trận (đấu thủ uống như vậy ở PkPots)
            if (Duel != null && Economy.PotHealsHp(d) && Duel.Pots >= Arena.POTS) return $"Lôi đài mỗi trận chỉ uống tối đa {Js.Grp(Arena.POTS)} bình sinh lực.";
            var p = Player;
            bool hpLow = Economy.PotHealsHp(d) && p.Hp < p.St.HpMax, mpLow = Economy.PotHealsMp(d) && p.Mp < p.St.MpMax;
            if (!hpLow && !mpLow) return Economy.PotHealsHp(d) && Economy.PotHealsMp(d) ? "Sinh lực, nội lực đang đầy." : Economy.PotHealsHp(d) ? "Sinh lực đang đầy." : "Nội lực đang đầy.";
            return null;
        }

        /// <summary>
        /// Bình sẽ uống khi bấm nút thuốc nhanh need ("hp", "mp"): dòng đúng nhu cầu trước rồi dòng cả hai; bỏ dòng đang có hiệu ứng (uống
        /// đè là mất bình cũ) và dòng đang giãn cách. Trong dòng lấy bình nhỏ nhất mà tổng hồi đủ 80% lượng đang thiếu, không có thì bình lớn
        /// nhất đang có. Cửu Chuyển chỉ uống khi gọi đúng need "cc". Không có bình nào thì (null, −1)
        /// </summary>
        public (string K, int T) PotNext(string need)
        {
            var p = Player; var c = C; if (c.Pots == null || Dead) return (null, -1);
            bool pk = PotPk; double mpK = PotMpK;
            string k0 = need == "hp" || need == "mp" ? need : need == "hm" || need == "cc" ? need : null; if (k0 == null) return (null, -1);
            for (int pass = 0; pass < 2; pass++)
            {
                string k = pass == 0 ? k0 : (need == "hp" || need == "mp" ? "hm" : null); if (k == null) break;
                var row = c.Pots[k]; if (row == null) continue;
                int ix = Economy.PotKindIx(k);
                if (pk && potCd[ix] > 0) continue;
                if (!Economy.POTS[k][0].Full && PotBuff(p, k) != null) continue;
                bool wantHp = need != "mp";
                double miss = wantHp ? p.St.HpMax - p.Hp : p.St.MpMax - p.Mp;
                if (need == "hm" || need == "cc") miss = Math.Max(p.St.HpMax - p.Hp, p.St.MpMax - p.Mp);
                if (!(miss > 0)) continue;
                if (Duel != null && Duel.Pots >= Arena.POTS && Economy.PotHealsHp(Economy.POTS[k][0])) continue;
                int top = -1;
                for (int t = 0; t < row.Count && t < Economy.PotTiers(k); t++)
                {
                    if (!(row[t] > 0)) continue;
                    var tot = Economy.PotTotal(Economy.POTS[k][t], pk, p.St.HpMax, p.St.MpMax, mpK);
                    // Nội lực tính cả tăng hồi phục nội lực nhận được (MpIn) như lúc hồi thật
                    if ((wantHp ? tot.Hp : MpIn(p, tot.Mp)) >= miss * 0.8) return (k, t);
                    top = t;
                }
                if (top >= 0) return (k, top);
            }
            return (null, -1);
        }

        /**
         * Uống thuốc. Chỉ định cấp (tier) thì uống đúng bình dòng k đó (bấm ở Túi đồ, thanh kỹ năng). Không chỉ định thì k là nhu cầu "hp"
         * hay "mp" của nút thuốc nhanh, auto: chọn bình theo PotNext; hết bình nội lực thì dùng Hồi Khí Đan của Thế Lực trong túi.
         */
        public bool UsePot(string k, int? tier = null)
        {
            if (tier.HasValue)
            {
                if (PotWhy(k, tier.Value) != null) return false;
                Drink(k, tier.Value); return true;
            }
            var (pk, pt) = PotNext(k);
            if (pk == null || PotWhy(pk, pt) != null) return k == "mp" && Chars.PotQuick(C, "mp") <= 0 && !Dead && MpCd <= 0 && Player.Mp < Player.St.MpMax && TlUseBestMp();
            Drink(pk, pt); return true;
        }

        void Drink(string k, int t)
        {
            var d = Economy.POTS[k][t]; var row = C.Pots[k]; row[t]--; bool pk = PotPk;
            if (Duel != null && Economy.PotHealsHp(d)) Duel.Pots++;
            DrinkOn(Player, d, k, pk, PotMpK);
            if (pk && d.Cd > 0) { int ix = Economy.PotKindIx(k); potCd[ix] = potCdMax[ix] = d.Cd; }
            Rev++;
        }

        /// <summary>
        /// Tác dụng của một bình lên người a (người chơi, đấu thủ, đồng đội, người chơi ảo, cùng một luật): Cửu Chuyển hồi đầy ngay; bình khác
        /// đặt hiệu ứng hồi dần "thuoc-&lt;dòng&gt;" thay hiệu ứng cũ cùng dòng. Trả giây hiệu lực (0 với Cửu Chuyển)
        /// </summary>
        double DrinkOn(Actor a, PotDef d, string k, bool pk, double mpK)
        {
            if (d.Full)
            {
                if (a == Player) HealPlayer(a.St.HpMax - a.Hp);
                else { double h = a.St.HpMax - a.Hp; a.Hp = a.St.HpMax; if (h >= 1) Emit(new HealEvent { X = a.X, Y = a.Y, V = Js.Round(h) }); }
                a.Mp = a.St.MpMax; return 0;
            }
            var r = Economy.PotRates(d, pk, a.St.HpMax, a.St.MpMax, mpK);
            // Hiệu quả thương dược (Stats.PotDur, dòng đồ): kéo dài thời gian hồi dần, hồi mỗi giây giữ nguyên nên tổng hồi tăng theo
            double dur = r.Dur * (1 + a.St.PotDur);
            AddBuff(a, new Buff
            {
                Id = "thuoc-" + k, Name = d.Name, T = dur, Dur = dur, Good = true, HotHp = r.HpS > 0 ? r.HpS : (double?)null, HotMp = r.MpS > 0 ? r.MpS : (double?)null,
                Color = k == "mp" ? "#7ab8ff" : k == "hm" ? "#d8a8ff" : "#ff7a6a",
            });
            return dur;
        }

        /// <summary>Vì sao chưa mở được túi thuốc id (Data/PotBags.cs); null là mở được. Dòng, cấp chưa có trong hành trang cần một ô trống</summary>
        string PbUseWhy(string id)
        {
            if (!PotBags.BAGS.TryGetValue(id ?? "", out var b)) return "Không có món này.";
            double have = GoodsHave(id, false) + GoodsHave(id, true); if (have < 1) return "Không có " + ItemLooks.Goods(id).Name + " trong hành trang.";
            var row = C.Pots?[b.K]; bool hasRow = row != null && b.T < row.Count && row[b.T] > 0;
            if (!hasRow && Chars.BagFull(C) && have > 1) return "Hành trang đã đầy, chừa một ô để nhận thuốc.";
            return null;
        }
        /// <summary>Mở một túi thuốc: trừ túi (phần khóa trước), cộng N bình vào hành trang</summary>
        bool PbUse(string id)
        {
            if (PbUseWhy(id) != null) return false;
            var b = PotBags.BAGS[id]; var d = Economy.Pot(b.K, b.T);
            TakeGoods(id, 1); Chars.PotRowOf(C, b.K)[b.T] += b.N;
            Log($"Mở {ItemLooks.Goods(id).Name}: nhận được {Js.Grp(b.N)} bình {d.Name}.", "good");
            Rev++; return true;
        }

        /// <summary>
        /// Người chơi ảo, đồng đội dùng luật gọn (không có PkMind) uống một bình dòng k ("hp", "mp") theo cấp của mình (Economy.PotLvFor) như
        /// người chơi: hồi dần theo bảng, đang PK thì bộ PK. Trả giây phải chờ tới lần uống sau: hết hiệu ứng, cộng giãn cách khi PK
        /// </summary>
        double BotSip(Actor a, string k, bool pk, string branch)
        {
            var d = Economy.POTS[k][Economy.PotLvFor(a.Lvl)];
            double dur = DrinkOn(a, d, k, pk, Economy.MpPotK(branch));
            return pk ? Math.Max(d.Cd, dur) : dur;
        }
    }
}
