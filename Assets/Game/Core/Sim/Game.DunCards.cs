// Rút và trao một dòng thưởng (Data/DunCard.cs) của phó bản chuỗi Hỏa Phụng: Thái Nhất Tháp, Lương Sơn… Món chưa có trong game thì nhật ký ghi tên.
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>
        /// MobDef của mẫu t (bảng sinh của phó bản: LuongSonGen.MOBS…) mang tên name, id "idp_&lt;dòng npcs.txt&gt;"; prop là vật, NPC phe ta (không đánh,
        /// không đi); boss to hơn 1,2 lần; tốc chạy đổi như gen_npcs.py. cache giữ theo mẫu, tên
        /// </summary>
        MobDef DunDef(Dictionary<string, MobDef> cache, string idp, YvMob t, string name, bool prop)
        {
            string k = t.Key + "|" + name + (prop ? "#vat" : ""); if (cache.TryGetValue(k, out var def)) return def;
            bool beast = t.Res.Contains("兽") || t.Res.Contains("宝箱") || t.Res.Contains("箱子") || t.Res.StartsWith("小") || t.Res.Contains("道具") || t.Res.Contains("开关");
            def = new MobDef
            {
                Id = idp + "_" + t.Row + (prop ? "_vat" : ""), Name = name,
                Look = new Look { Body = beast ? "beast" : "human", Model = t.Model, Scale = Math.Min(1.8, t.Hk * (t.Boss == 2 && !prop ? 1.2 : 1)) },
                Hp = 1, Atk = prop ? 0 : 1, Spd = prop || t.Spd <= 0 ? 0 : Math.Min(4.5, 2.2 + 0.08 * t.Spd), Range = 1.3, AtkCd = prop ? 99 : 1.1, Xp = 0,
                Aggro = prop ? 0 : 14, Elem = t.AtkSeries >= 1 && t.AtkSeries <= 5 ? Attrs.ELEMS[t.AtkSeries - 1] : "vo", Boss = !prop && t.Boss == 2,
                EleAtk = t.EleAtk, EleDef = t.EleDef, CritPt = t.CritPt, CritDmg = t.CritDmg, AntiCrit = t.AntiCrit, AntiCritD = t.AntiCritD,
                PhaDich = t.PhaDich, VoCu = t.VoCu, Recover = t.Recover, FastRec = t.FastRec,
            };
            cache[k] = def; return def;
        }
        /// <summary>Dựng mẫu t ở (x, y) cho phó bản d: quái với chỉ số tuyệt đối của mẫu (thủ ngoại, thủ nội riêng; mang vòng sáng 1336 thì NpcAuraOn), hay vật</summary>
        Actor DunMob(DungeonState d, Dictionary<string, MobDef> cache, string idp, YvMob t, string name, double x, double y, bool prop)
        {
            var p = PathFind.NearestFree(Map, new Pt(x, y)) ?? new Pt(x, y);
            var m = MkMob(DunDef(cache, idp, t, name, prop), d.MobLvl, p.X, p.Y, false, false);
            if (prop) { m.Dir = 0.6; d.Props.Add(m.Id); d.Mine.Add(m.Id); return m; }
            var st = m.St;
            st.HpMax = Math.Max(1, t.Hp); st.PatkMin = st.MatkMin = t.AtkMin; st.PatkMax = st.MatkMax = t.AtkMax; st.Patk = st.Matk = (t.AtkMin + t.AtkMax) / 2;
            st.Pdef = t.Def; st.PdefP = Math.Min(0.99, t.DefP / 100); st.Mdef = t.MDef; st.MdefP = Math.Min(0.99, t.MDefP / 100); st.DodgeR = t.Dodge; st.AccR = t.Acc; m.Hp = st.HpMax;
            if (t.Aura > 0) NpcAuraOn(m, t.Aura);
            d.Mine.Add(m.Id); return m;
        }

        /// <summary>Rút một dòng của bảng t theo trọng số bằng rng</summary>
        static DunCard DunRoll(DunCard[] t, Rng rng)
        {
            double sum = 0; foreach (var c in t) sum += c.W;
            double x = rng.Next() * sum;
            foreach (var c in t) { if (x < c.W) return c; x -= c.W; }
            return t[t.Length - 1];
        }

        /// <summary>
        /// Trao dòng c cho người chơi (from là chỗ ra, dun là tên phó bản cho tin toàn server): nhóm con thì rút tiếp trong tables; món đồ items.tsv,
        /// mẫu Kim Xà vào hành trang; thú cưỡi có hạn theo Hours (không hạn là vĩnh viễn); tiền theo đồng JX2; món hàng vào kho (khóa như bảng)
        /// </summary>
        void DunGive(DunCard c, string from, string dun, Dictionary<string, DunCard[]> tables, Rng rng, int depth = 0)
        {
            if (c.Sub != null && depth < 3 && tables.TryGetValue(c.Sub, out var sub)) { DunGive(DunRoll(sub, rng), from, dun, tables, rng, depth + 1); return; }
            if (c.Tpl != null && Jx2Items.Get(c.Tpl) != null)
            {
                var it = Items.FromTpl(Jx2Items.Get(c.Tpl), C.NextId++, C.Sect); if (c.Bind) it.Bind = true; C.Bag.Add(it);
                Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"{from}: nhận được {Items.ItemName(it)}.", "good");
            }
            else if (c.Kx != null && KimXa.Piece(c.Kx) != null)
            {
                var it = KimXa.Make(KimXa.Piece(c.Kx), C.NextId++, rng); if (c.Bind) it.Bind = true; C.Bag.Add(it);
                Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q }); Log($"{from}: nhận được {Items.ItemName(it)}.", "good");
            }
            else if (c.Mount != null && Mounts.Get(c.Mount) != null)
            {
                var lines = new List<string>();
                GainMountTimed(c.Mount, c.Hours > 0 ? c.Hours * 3600 : 0, lines);
                Log($"{from}: nhận được thú cưỡi {Mounts.Get(c.Mount).Name}" + (c.Hours > 0 ? $" ({Js.Num(c.Hours / 24)} ngày)." : "."), "good");
                foreach (var l in lines) Log(l, "info");
            }
            else if (c.TuVi > 0)
            {
                double v = Math.Min(c.TuVi, Math.Max(0, TuViMax - C.TuVi)); C.TuVi += v;
                Log($"{from}: nhận được {Js.Num(v)} điểm tu luyện.", "good");
            }
            else if (c.Pot != null) GivePots(c.Pot, c.N, from);
            else if (c.Money > 0)
            {
                double m = TrangBiBo.Money(c.Money / 10000); C.Money += m;
                Log($"{from}: nhận được {Economy.Money(m)}.", "good");
            }
            else if (c.Id != null)
            {
                var k = Shops.MatKey(c.Id, c.Bind); C.Mats[k] = Math.Max(0, C.Mats[k]) + c.N;
                var look = ItemLooks.Goods(c.Id); string nm = look?.Name ?? c.Name;
                Emit(new LootEvent { Kind = "item", Text = nm, N = c.N, Q = look?.Quality ?? 2 });
                Log($"{from}: nhận được {Js.Num(c.N)} {nm}{(c.Bind ? " (khóa)" : "")}.", "good");
            }
            else Log($"{from}: {c.Name} ×{Js.Num(c.N)} (món này game chưa có).", "info");
            if (c.Global) Log($"Người chơi {C.Name} vượt ải {dun} nhận được {c.Name}!", "ht");
        }
    }
}
