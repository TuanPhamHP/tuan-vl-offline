// Kinh mạch vòng 3b (docs/thiet-ke/kinh-mach.md mục 5.2; research/kinh-mach/kinh-mach-bo-sung.md mục 2): hiệu ứng "tấn công có tỷ lệ" của
// huyệt Bách Hội, Thân Trụ, Phong Phủ, Thiên Tông, Thương Khúc (special_state_config.txt dòng 37–44). Người chơi đánh trúng đối thủ (cùng
// luật đối thủ với dòng kích hoạt Văn Sức) thì duyệt các huyệt đang mở; gieo bằng RNG riêng và chỉ gieo khi có huyệt. Hậu Đỉnh "kèm độc sát"
// chưa có cơ chế nên chưa gieo
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng kmTrigRng;
        /// <summary>RNG riêng của hiệu ứng huyệt khi đánh trúng, tách khỏi chuỗi chiến đấu và RNG đả thông</summary>
        Rng KmTrigRng => kmTrigRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x51ed270b);
        /// <summary>Lúc (C.Clock) mỗi huyệt được gieo lại (imme_effect_interval 36 khung = 2 giây)</summary>
        readonly Dictionary<int, double> kmTrigReady = new Dictionary<int, double>();

        /// <summary>
        /// Gieo hiệu ứng huyệt sau một đòn người chơi đánh trúng đối thủ dst (Game.Hit): Bách Hội, Thiên Tông, Thương Khúc 10% cho tăng sức 10 giây
        /// (giãn cách 2 giây, cùng huyệt làm mới, không cộng dồn); Thân Trụ gắn cổ độc 10 giây lên dst mỗi đòn; Phong Phủ 10% cho lớp "đòn kèm cổ
        /// độc" 10 giây, trong lớp mỗi đòn gắn cổ độc như Thân Trụ. Thiên Tông chỉ cho nhân vật đánh ngoại công, Thương Khúc chỉ cho nội công
        /// </summary>
        void KmTrigHit(Actor src, Actor dst, string t)
        {
            if (src != Player || !ProcFoe(dst) || Player.Hp <= 0 || KmRealm < 1 || C.Mats == null) return;
            bool noi = Skills.DmgOf(C.Sect, C.Branch) == "noi";
            foreach (var tr in KinhMach.TRIGS)
            {
                int l = KmLevel(tr.Node); if (l <= 0) continue;
                var nd = KinhMach.Node(tr.Node); double v = nd.Attrs[0].V[Math.Min(l, nd.Attrs[0].V.Length) - 1]; if (!(v > 0)) continue;
                if (tr.Kind == KinhMach.TRIG_GU) { KmGu(dst, t, tr.Node, v); continue; }
                if (tr.Kind == KinhMach.TRIG_PATK && noi || tr.Kind == KinhMach.TRIG_MATK && !noi) continue;
                if (kmTrigReady.TryGetValue(tr.Node, out double at) && C.Clock < at) continue;
                if (!KmTrigRng.Chance(tr.Chance)) continue;
                kmTrigReady[tr.Node] = C.Clock + tr.Cd;
                var b = new Buff { Id = "km:" + tr.Node, Name = nd.Name, T = tr.Dur, Dur = tr.Dur, Good = true, Src = Player.Id, Color = "#8fe39b" };
                switch (tr.Kind)
                {
                    case KinhMach.TRIG_DMG: b.Dmg = v; break;
                    case KinhMach.TRIG_PATK: case KinhMach.TRIG_MATK: b.AtkP = v / 100.0; break;
                    case KinhMach.TRIG_GU_LAYER: b.Name = nd.Name + ": đòn kèm cổ độc"; break;
                }
                AddBuff(Player, b);
            }
            // Phong Phủ: đang có lớp "đòn kèm cổ độc" thì đòn này gắn cổ độc
            int pl = KmLevel(KinhMach.PHONG_PHU);
            if (pl > 0 && HasBuff(Player, "km:" + KinhMach.PHONG_PHU)) { var pn = KinhMach.Node(KinhMach.PHONG_PHU); KmGu(dst, t, KinhMach.PHONG_PHU, pn.Attrs[0].V[pl - 1]); }
        }
        /// <summary>Cổ độc 10 giây lên dst theo đường độc của yếu quyết (state_gu_poison_damage → poison, trị / Jue DOT_REF); cùng huyệt thì làm mới</summary>
        void KmGu(Actor dst, string t, int node, double v)
        {
            ApplyProc(new ProcLine { Kind = "poison", Id = "km" + node, V = v / DOT_REF, Dur = KinhMach.TRIG_DUR, Chance = 1 }, dst, t);
        }
        static bool HasBuff(Actor a, string id) { var bs = a.Buffs; for (int i = 0; i < bs.Count; i++) if (bs[i].Id == id) return true; return false; }
    }
}
