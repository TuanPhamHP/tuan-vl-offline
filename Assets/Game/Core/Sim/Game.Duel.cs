// Lôi đài tỉ thí: đấu 1 chọi 1 với một đấu thủ máy (Core/Data/Arena.cs) trên sân riêng. Trong sim đấu thủ là một quái mang chỉ số của
// người chơi nhân hệ số mức; hình là người chơi (DuelState.Char, Hero3D), bộ não PK ở Game.Duel.Brain.cs (docs/thiet-ke/loi-dai-ai.md).
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    /// <summary>Trận đang đấu (không lưu): mức, đấu thủ, giây còn lại; Over khác null là trận đã ngã ngũ, chờ kết toán ở đầu nhịp sau</summary>
    public class DuelState
    {
        public int Tier;
        public double MobId, T;
        /// <summary>Giây đếm ngược còn lại trước khi trận bắt đầu (Arena.READY); trong lúc này hai bên chưa đánh được nhau</summary>
        public double Wait;
        /// <summary>Phái, tên và biệt hiệu của đấu thủ (ArenaText.FIGHTERS)</summary>
        public string Sect, Name, Nick;
        /// <summary>Bộ chiêu của đấu thủ (đúng cấp chiêu), hồi chiêu từng chiêu, chiêu đang niệm và chỗ nhắm lúc bắt đầu niệm</summary>
        public List<SkillDef> Kit; public JsMap<double> Cds; public SkillDef Pend; public double PendX, PendY;
        /// <summary>null | "win" | "ko" (hết máu) | "time" (hết giờ) | "quit" (bỏ cuộc) | "left" (rời chỗ đấu)</summary>
        public string Over;
        /// <summary>Số bình sinh lực mỗi bên đã uống trong trận (tối đa Arena.POTS); bậc bình và hồi bình của đấu thủ (−1 là không có)</summary>
        public int Pots, FoePots; public int FoePotT = -1; public double FoePotCd;
        /// <summary>Nhánh của đấu thủ; nhân vật để vẽ như người chơi (phái, nhánh, giới tính, đồ, ngoại trang) bằng Hero3D</summary>
        public string Branch; public Char Char;
        /// <summary>Số lần ra đòn và chiêu vừa ra (renderer so số lần để phát động tác như bot giang hồ)</summary>
        public int CastN; public string CastId;
        /// <summary>Cú khinh công đang bay (null là không nhảy), giây giãn cách còn lại, thể lực khinh công (ArenaAi.STAMINA)</summary>
        public Game.LeapRun Leap; public double LeapCd, Stamina;
        /// <summary>Bậc bình nội lực (−1 là không có) và hồi bình nội lực của đấu thủ</summary>
        public int FoeMpT = -1; public double FoeMpCd;
        /// <summary>Câu vừa nói (bong bóng trên đầu), giây còn hiện; mọi câu đã nói trong trận</summary>
        public string Bubble; public double BubbleT; public List<DuelTalk> Talks = new List<DuelTalk>();
        /// <summary>Đếm cho đo đạc: số lần khinh công, số lần bắt đầu né</summary>
        public int Leaps, Dodges;
    }

    /// <summary>Kết quả trận vừa xong, để giao diện hiện bảng kết quả</summary>
    public class DuelResult
    {
        public bool Win, Counted;
        public string Why, Name, Nick, Sect;
        public int Tier;
        /// <summary>Chỉ số dòng lời kết quả trong ArenaText.RESULT[Why], gieo sẵn để bảng vẽ lại không đổi lời</summary>
        public int Line;
        /// <summary>Trận này là trận có thưởng cuối cùng trong ngày (được Arena.DAY_FAME danh vọng)</summary>
        public bool DayDone;
        public double Merit, Fame;
        /// <summary>Quân hàm mới đạt sau trận (tên), không lên bậc thì null</summary>
        public string Rank;
    }

    public partial class Game
    {
        public DuelState Duel;
        public DuelResult LastDuel;
        /// <summary>Đang đứng trên lôi đài (giữa các trận cũng vậy, tới khi LeaveArena)</summary>
        public bool InArena => Map.Def.Id == Arena.MAP;
        /// <summary>Phông của sân đấu đang dùng (chỉ số trong Arena.SCENES), theo mức của trận gần nhất</summary>
        public int ArenaScene { get; private set; }
        /// <summary>Chỗ đứng trước khi lên đài, để Rời đài trả về đúng chỗ (không lưu)</summary>
        string arenaFromMap; Pt arenaFromAt;

        /// <summary>Rời đài: về lại chỗ đứng trước khi lên đài (không nhớ thì về điểm tới của thành). Đang trong trận thì không rời được</summary>
        public bool LeaveArena()
        {
            if (!InArena || Duel != null) return false;
            string map = arenaFromMap ?? World.HOME; var at = arenaFromAt; arenaFromMap = null; arenaFromAt = null;
            Enter(map, at); Rev++; return true;
        }
        readonly Rng duelRng;

        /// <summary>Số trận tính thưởng còn lại hôm nay</summary>
        public double DuelLeft()
        {
            var m = C.Mats; double day = Economy.DayOf(C.Epoch);
            return Math.Max(0, Arena.DAY_FIGHTS - (m[Arena.K_DAY] == day ? m[Arena.K_N] : 0));
        }

        /// <summary>Chọn phe Tống hoặc Liêu, một lần duy nhất</summary>
        public bool ChooseSide(string side)
        {
            if (!string.IsNullOrEmpty(C.Side) || (side != Points.SIDE_TONG && side != Points.SIDE_LIEU)) return false;
            C.Side = side; Log("Đã gia nhập phe " + Points.SideName(side) + ".", "good"); Rev++; return true;
        }

        /// <summary>Vì sao chưa thách đấu được; null là được</summary>
        public string DuelWhy()
        {
            var c = C;
            if (Duel != null) return "Đang trong trận.";
            if (Testing != null) return "Đang thử võ công.";
            if (Dead) return "Đang trọng thương.";
            if (c.Lvl < Arena.MIN_LVL) return "Cần cấp " + Js.Num(Arena.MIN_LVL) + ".";
            if (c.Fame < Arena.MIN_FAME) return "Cần " + Js.Num(Arena.MIN_FAME) + " danh vọng.";
            if (string.IsNullOrEmpty(c.Side)) return "Chưa chọn phe.";
            if (!InArena && World.HubOf(Map.Def.Id) != Map.Def.Id) return "Chỉ thách đấu được khi đang ở trong thành.";
            return null;
        }

        /// <summary>
        /// Thách đấu mức tier (0..2): lên đài, hai bên đầy máu, đồng hồ Arena.TIME giây. foeSect để thử: ép phái của đấu thủ (một
        /// trong Arena.SECTS, kể cả phái chưa làm lại bộ chiêu); bỏ trống thì gieo trong các phái đã làm lại bộ chiêu. foeBranch để thử: ép
        /// nhánh của đấu thủ; bỏ trống thì gieo trong ArenaAi.Branches của phái.
        /// </summary>
        public bool StartDuel(int tier, string foeSect = null, string foeBranch = null)
        {
            if (tier < 0 || tier >= Arena.TIERS.Length || DuelWhy() != null) return false;
            if (foeSect != null && Array.IndexOf(Arena.SECTS, foeSect) < 0) return false;
            if (foeBranch != null && (foeSect == null || Skills.Branch(foeSect, foeBranch) == null)) return false;
            var t = Arena.TIERS[tier];
            // Lên đài: nhớ chỗ cũ rồi sang map lôi đài; đã ở trên đài (Đấu tiếp) thì chỉ dọn sàn. Người chơi đứng nửa tây, đấu thủ nửa đông
            if (!InArena) { arenaFromMap = Map.Def.Id; arenaFromAt = new Pt(Player.X, Player.Y); Enter(Arena.MAP); }
            else { Mobs = new List<Actor>(); Projs = new List<Projectile>(); Zones = new List<Zone>(); }
            ArenaScene = Math.Min(tier, Arena.SCENES.Length - 1);
            double mid = Arena.RIM + Arena.DECK / 2; var p = Player;
            var mine = PathFind.NearestFree(Map, new Pt(mid - Arena.START, mid + Arena.START)); if (mine != null) { p.X = p.Px = mine.X; p.Y = p.Py = mine.Y; }
            p.Path = new List<Pt>(); p.Dir = -Math.PI / 4;
            var sects = Arena.ReadySects();
            string sect = foeSect ?? sects[(int)Math.Min(sects.Count - 1, Math.Floor(duelRng.Next() * sects.Count))];
            var def = World.MOBS["dauthu_" + sect];
            var at = PathFind.NearestFree(Map, new Pt(mid + Arena.START, mid - Arena.START)); if (at == null) return false;
            Stop(); Refresh(); p.Hp = p.St.HpMax; p.Mp = p.St.MpMax;
            var m = MkMob(def, C.Lvl, at.X, at.Y, false);
            var who = ArenaText.FIGHTERS[sect]; var f = who[(int)Math.Min(who.Length - 1, Math.Floor(duelRng.Next() * who.Length))]; m.Name = f.Name;
            var brs = ArenaAi.Branches(sect); string branch = foeBranch ?? (brs.Count > 0 ? brs[(int)Math.Min(brs.Count - 1, Math.Floor(duelRng.Next() * brs.Count))] : "");
            // Chỉ số: bản sao đúng mọi chỉ số của người chơi (tốc đánh, chí mạng, kháng, giảm hồi chiêu…); công, thủ, máu, chính xác,
            // né nhân hệ số mức. Mức Kỳ Phùng Địch Thủ (hệ số 1) là đúng một bản sao của người chơi, không độn máu, không bớt công
            var st = CloneStats(p.St); double atk = Math.Max(st.Patk, st.Matk) * t.K;
            st.Patk = atk; st.Matk = atk; st.Pdef *= t.K; st.Mdef *= t.K; st.HpMax = Js.Round(st.HpMax * t.K); st.AccR *= t.K; st.DodgeR *= t.K;
            // Phần CloneStats không chép mà trận người với người cần (26/12/2026, trước đây đấu thủ thiếu nên đánh nhẹ hơn hẳn bản sao): công vũ
            // khí, hộ giáp, tốc ra chiêu, ngũ hành Văn Sức; tiềm năng cùng tổng điểm của người chơi chia lại theo nhánh của đấu thủ (Skills.AttrSplit)
            var ps = p.St; st.WpnPMin = ps.WpnPMin * t.K; st.WpnPMax = ps.WpnPMax * t.K; st.PArmor = ps.PArmor * t.K; st.MArmor = ps.MArmor * t.K; st.Burst = ps.Burst;
            st.EleAtk = ps.EleAtk; st.EleDef = ps.EleDef; st.Pot = ps.Pot; st.Pts = FoePts(ps, sect, branch, t.K);
            // Nội lực thật như người chơi (bản sao MpMax, hồi nội lực, tiêu hao theo chiêu; trước 26/12/2026 đấu thủ không tốn nội lực)
            st.Leech = 0; m.St = st;
            m.Hp = st.HpMax; m.Mp = st.MpMax; m.Home = new Pt(p.X, p.Y);
            Duel = new DuelState { Tier = tier, MobId = m.Id, T = Arena.TIME, Wait = Arena.READY, Sect = sect, Name = f.Name, Nick = f.Nick, Branch = branch };
            Duel.Char = FoeChar(sect, branch, ArenaAi.Female(sect, f.Name), f.Name, C.Lvl, tier); m.Look = Chars.LookOf(Duel.Char);
            // Nội lực: không thấp hơn nội lực của một người chơi nhánh đấu thủ cùng cấp (người chơi khác phái, nhất là Tân Thủ, có thể ít
            // nội lực hơn hẳn giá chiêu của nhánh đấu thủ)
            { var fs = Chars.CalcStats(Duel.Char); if (fs.MpMax > st.MpMax) { st.MpMax = fs.MpMax; m.Mp = st.MpMax; } st.MpRegen = Math.Max(st.MpRegen, fs.MpRegen); }
            LastDuel = null;
            // Khiên người chơi bật từ trước trận tính theo sát thương ngoài đài, bỏ đi cho công bằng; đấu thủ bật sẵn chiêu tăng sức
            // trong lúc đếm ngược như người chơi vẫn làm
            p.Buffs.RemoveAll(b => Tr(b.Shield));
            Duel.Cds = new JsMap<double>();
            // Bậc bình sinh lực tốt nhất người chơi đang mang; không mang bình thì đấu thủ cũng không có
            var hpRow = C.Pots["hp"]; if (hpRow != null) for (int i = 0; i < hpRow.Count; i++) if (hpRow[i] > 0) Duel.FoePotT = i;
            var mpRow = C.Pots["mp"]; if (mpRow != null) for (int i = 0; i < mpRow.Count; i++) if (mpRow[i] > 0) Duel.FoeMpT = i;
            // Buff giữ lâu bật trong lúc đếm ngược như người chơi; hộ thân (khiên, giảm sát thương) để dành cho lúc nguy (Game.Duel.Brain.cs)
            foreach (var bs in FoeSkills(m)) if (bs.Kind == "buff" && !DuelGuard(bs)) { FoeResolve(m, bs, m.X, m.Y); if (Tr(bs.Cd)) Duel.Cds[bs.Id] = bs.Cd * (1 - m.St.Cdr); }
            DuelBrainNew(m);
            Log("Lên đài: " + m.Name + " (mức " + t.Name + "). Hạ đối thủ trong " + Js.Num(Arena.TIME) + " giây.", "quest");
            NdAdd(NangDong.LOI_DAI);
            Emit(new QuestEvent()); Rev++; return true;
        }

        /// <summary>Bỏ cuộc: tính là thua</summary>
        public bool ForfeitDuel() { if (Duel == null || Duel.Over != null) return false; Duel.Over = "quit"; return true; }

        void TickDuel(double dt)
        {
            var d = Duel; var mob = Mobs.Find(x => x.Id == d.MobId);
            // Việc không tốn lượt của đấu thủ (hồi chiêu, bình, khinh công đang bay, quan sát, câu nói), chạy cả lúc nó bị choáng
            if (d.Over == null && mob != null && mob.Hp > 0) FoeAlways(mob, dt);
            if (d.Over == null && d.Wait > 0)
            {
                // Đếm ngược: đồng hồ trận chưa chạy, đấu thủ đứng yên (TickMob bỏ qua), đòn đánh vào đấu thủ không tính (ApplyDamage)
                d.Wait -= dt; if (mob == null) d.Over = "left"; else if (d.Wait <= 0) Aggro(mob, Player);
            }
            else if (d.Over == null)
            {
                d.T -= dt;
                if (mob == null) d.Over = "left";
                else if (d.T <= 0) d.Over = "time";
                // Đấu thủ không bỏ về chỗ sinh giữa trận
                else
                {
                    // Chỗ "nhà" của đấu thủ đi theo người chơi, để nó không bỏ về chỗ sinh khi bị kéo đi xa trên đài rộng
                    mob.Home = new Pt(Player.X, Player.Y);
                    if (mob.Returning == true || !Tr(mob.Target)) { mob.Returning = false; Aggro(mob, Player); }
                }
            }
            if (d.Over != null) EndDuel(mob);
        }

        /* ---------------- Bộ chiêu và hình của đấu thủ (bộ não ở Game.Duel.Brain.cs) ---------------- */

        /// <summary>Cấp chiêu của đấu thủ ở cấp nhân vật lvl: cao nhất mà cấp đó luyện được (như người chơi luyện đều tay)</summary>
        static double FoeSkillLv(SkillDef s, double lvl)
        {
            double max = Skills.MaxLv(s), k = 1; while (k < max && Skills.NeedLvl(s, k + 1) <= lvl) k++;
            return k;
        }

        /// <summary>
        /// Bộ chiêu của đấu thủ: chiêu chủ động của nhánh (DuelState.Branch) mà cấp của nó đã mở, lấy số liệu đúng cấp chiêu. Bỏ bị động, gọi
        /// thú, vận tụ khí, trận bật tắt, tường kiếm, bẫy (chưa có bản đánh người chơi); vũ đạo, cầm khúc như bot giang hồ: không ngồi giữ
        /// người, tối đa 8 nhịp
        /// </summary>
        List<SkillDef> FoeSkills(Actor m)
        {
            var d = Duel; if (d.Kit != null) return d.Kit;
            duelLv.Clear(); string branch = d.Branch; if (string.IsNullOrEmpty(branch)) { var bs = Skills.BranchesOf(d.Sect); branch = bs.Count > 0 ? bs[0].Id : null; }
            var kit = new List<SkillDef>();
            foreach (var s in Skills.Of(d.Sect, branch))
            {
                // Cùng nhánh với người chơi: người chơi có chiêu nào thì đấu thủ có chiêu đó, kể cả chiêu chưa tới cấp mở (nhân vật thử
                // nhanh có đủ mọi chiêu), để hai bên đúng là bản sao của nhau
                bool mine = C.Sect == d.Sect && C.Branch == branch && C.Skills[s.Id] > 0;
                if (s.Kind == "passive" || s.Kind == "summon" || (s.Unlock > m.Lvl && !mine)) continue;
                if (s.Gather || s.Toggle || s.Wall.HasValue || s.Trap) continue;
                // Cùng nhánh với người chơi thì chiêu không thấp hơn cấp người chơi đã luyện, để hai bên thật sự ngang nhau
                double lv = FoeSkillLv(s, m.Lvl); if (C.Sect == d.Sect && C.Branch == branch) lv = Math.Max(lv, C.Skills[s.Id]);
                var sd = Skills.At(s, lv); duelLv[s.Id] = lv;
                if (sd.Dance) { sd = sd.CloneDef(); sd.Dance = false; if (Tr(sd.Ticks)) sd.Ticks = Math.Min(sd.Ticks.Value, 8); }
                kit.Add(sd);
            }
            return d.Kit = kit;
        }

        /// <summary>Tiềm năng của đấu thủ: tổng điểm tiềm năng của người chơi (nhân hệ số mức) chia theo nhánh của đấu thủ như người chơi nhánh đó cộng điểm</summary>
        static double[] FoePts(Stats ps, string sect, string branch, double k)
        {
            if (ps.Pts == null) return null;
            double total = 0; foreach (var v in ps.Pts) total += v;
            var r = new double[ps.Pts.Length];
            foreach (var kv in Skills.AttrSplit(null, sect, branch, total)) { int i = Array.IndexOf(Attrs.ATTR_IDS, kv.Key); if (i >= 0 && i < r.Length) r[i] = kv.Value * k; }
            return r;
        }

        /// <summary>
        /// Nhân vật để vẽ đấu thủ như người chơi (chủ dự án 26/12/2026: "hình ảnh không giống người chơi gì cả"): phái, nhánh, giới tính, đồ JX2
        /// theo cấp, loại vũ khí của nhánh, phẩm chất và cường hóa theo hạng; hạng trên có ngoại trang, hạng cao nhất thêm trang sức. Chỉ để
        /// vẽ: chỉ số trận vẫn là bản sao của người chơi. RNG riêng theo tên và hạng nên cùng đấu thủ thì cùng hình
        /// </summary>
        Char FoeChar(string sect, string branch, bool female, string name, double lvl, int tier)
        {
            string gender = female ? "nu" : "nam";
            var c = Chars.NewChar(name, new NewLook { Gender = gender }, BotConfig.DefaultBot(), C.Epoch);
            c.Sect = sect; c.Branch = branch; c.Lvl = lvl;
            // Tiềm năng như người chơi nhánh đó cộng điểm (để tính nội lực của một người chơi nhánh này, Chars.CalcStats)
            c.Attr = Chars.EmptyAttr(); foreach (var kv in Skills.AttrSplit(null, sect, branch, Chars.TotalPotential(lvl, 0))) c.Attr[kv.Key] = kv.Value;
            var sk = new JsMap<double>(); foreach (var s in Skills.Of(sect, branch)) if (s.Unlock <= lvl) sk[s.Id] = FoeSkillLv(s, lvl); c.Skills = sk;
            var rng = new Rng(GiangHo.Mix(GiangHo.Hash(name), (uint)(lvl * 7 + tier)));
            var wts = Chars.WeaponTypesOf(c); double q = Math.Min(3, 1 + tier), plus = tier * 3;
            foreach (var sl in Items.SLOTS)
            {
                var it = Items.MakeItem(rng, c.NextId++, sect, lvl, q, sl, null, sl == "weapon" && wts.Count > 0 ? wts[0] : null);
                Items.ApplyJx2(it, gender, branch, true); it.Plus = plus; c.Equip[sl] = it;
            }
            // Ngoại trang (một bộ nón, áo, quần cùng nhóm) và trang sức: theo hạng, chỉ khi bảng món JX2 đã nạp
            int body = female ? 3 : 1;
            if (rng.Next() < (tier == 0 ? 0.15 : tier == 1 ? 0.55 : 0.9))
            {
                var groups = new List<string>(); foreach (var x in ThoiTrang.COATS) if (x.Body == body && !groups.Contains(x.Group)) groups.Add(x.Group);
                if (groups.Count > 0)
                {
                    string grp = groups[(int)Math.Min(groups.Count - 1, Math.Floor(rng.Next() * groups.Count))];
                    foreach (var x in ThoiTrang.COATS)
                    {
                        if (x.Body != body || x.Group != grp) continue; var tp = Jx2Items.Get(x.T); if (tp == null || !ThoiTrang.IsSlot(tp.Slot)) continue;
                        c.Equip[tp.Slot] = ThoiTrang.Preview(tp);
                    }
                }
            }
            if (tier >= 2 && rng.Next() < 0.6)
            {
                var orns = new List<CoatDef>(); foreach (var x in TrangSuc.ORNS) if (x.Body == body) orns.Add(x);
                if (orns.Count > 0)
                {
                    var o = orns[(int)Math.Min(orns.Count - 1, Math.Floor(rng.Next() * orns.Count))]; var tp = Jx2Items.Get(o.T);
                    if (tp != null && TrangSuc.IsSlot(tp.Slot)) c.Equip[tp.Slot] = ThoiTrang.Preview(tp);
                }
            }
            return c;
        }

        /// <summary>
        /// Phát chiêu của đấu thủ: bản đối xứng của Resolve (chiêu của người chơi), mục tiêu là người chơi, đạn và vùng mang
        /// Friendly = false nên TickProj, TickZones tự xét trúng người chơi và Hit tự áp hiệu ứng xấu của chiêu. (tx, ty) là chỗ người
        /// chơi đứng lúc bắt đầu niệm với chiêu vùng (né được bằng cách rời chỗ), còn đạn nhắm chỗ người chơi lúc phát. pk: bot giang hồ đánh
        /// người chơi (Game.GiangHo.PkAi.cs) thì chiêu lướt tới không quá tầm chiêu, xung kích đã lao trong lúc ra đòn, lướt chỉ có hiệu ứng
        /// xấu vẫn dính, đầu sói bay theo sau, đòn đẩy lùi, kéo về tác động lên người chơi (FoeShove); đấu thủ lôi đài giữ như cũ
        /// </summary>
        /// <remarks>
        /// tgt: người bị nhắm thay cho người chơi (bot chiến trường nhắm đồng đội). Ở chiến trường đòn trúng mọi người phe người chơi trong
        /// vùng (người chơi, đồng đội), đẩy lùi chỉ tác động lên người chơi
        /// </remarks>
        void FoeResolve(Actor m, SkillDef sd, double tx, double ty, bool pk = false, Actor tgt = null)
        {
            // Chiêu kiểu cũ (phái chưa làm lại): hệ số theo tầng chiêu như Resolve
            var p = tgt ?? Player; double co = Skills.IsNew(sd) ? sd.Coef : Skills.SkillCoef(sd, FoeSkillLv(sd, m.Lvl));
            // Đòn nhiều nhịp của Võ Tông: đấu thủ dồn cả chuỗi nhịp vào một đòn, và chưa theo luật tụ khí, chuỗi liên chiêu (làm ở đợt sau)
            if (sd.Beats != null) { double k = 0; foreach (var b in sd.Beats) k += b.K; co *= k; }
            // Id chiêu đi kèm (hiệu ứng trúng gốc JX2 ở Jx2FxView) và người tung (Director không coi là chiêu người chơi); chiến trường đông
            // người thì không kèm id để khỏi tràn hiệu ứng
            void fx(double x, double y, double r) => Emit(new FxEvent { Fx = sd.Fx, X = x, Y = y, Dir = m.Dir, R = r, Color = sd.Color, Skill = Bf == null ? sd.Id : null, Src = m.Id });
            bool near(double x, double y, double r) => p.Hp > 0 && JsMath.Hypot(p.X - x, p.Y - y) < r + p.R;
            // Đánh người trong vùng: ngoài chiến trường chỉ người bị nhắm; ở chiến trường mọi người phe người chơi trong vùng
            void strike(double x, double y, double r, double k)
            {
                // Boss thế giới: đòn vùng trúng mọi người phe đánh boss trong vùng (Sim/Game.WorldBoss.cs)
                if (Wb != null && IsWb(m)) { WbStrike(m, sd, x, y, r, k); return; }
                // Boss sư môn: trúng người chơi, đồng đội, thú gọi ra trong vùng (Sim/Game.BossSuMon.cs)
                if (Bsm != null && IsBsm(m)) { BsmStrike(m, sd, x, y, r, k, pk); return; }
                if (Bf == null) { if (near(x, y, r)) { Hit(m, p, k, sd); if (pk) FoeShove(m, sd); } return; }
                var pl = Player; if (pl.Hp > 0 && JsMath.Hypot(pl.X - x, pl.Y - y) < r + pl.R) { Hit(m, pl, k, sd); if (pk) FoeShove(m, sd); }
                foreach (var o in Allies.ToArray()) if (o.Hp > 0 && JsMath.Hypot(o.X - x, o.Y - y) < r + o.R) Hit(m, o, k, sd);
            }
            Zone zone(double x, double y, double r, double delay, double dur, double every) =>
                new Zone { Id = nid++, X = x, Y = y, R = r, T = -delay, Dur = dur, Every = every, Next = delay > 0 ? 0 : 0.1, Owner = m.Id, Skill = sd, Coef = co, Fx = sd.Fx, Color = sd.Color, Friendly = false };
            switch (sd.Kind)
            {
                case "strike":
                    fx(m.X, m.Y, sd.Radius + 0.9);
                    // Đòn đơn của bot chiến trường chỉ trúng người bị nhắm
                    if ((Bf != null || (Wb != null && IsWb(m)) || IsBsm(m)) && sd.Single) { if (near(m.X, m.Y, sd.Range + 0.4)) Hit(m, p, co, sd); }
                    else strike(m.X, m.Y, sd.Single ? sd.Range + 0.4 : sd.Radius + 0.7, co);
                    break;
                case "nova":
                    fx(m.X, m.Y, sd.Radius);
                    if (Tr(sd.Ticks)) Zones.Add(zone(m.X, m.Y, sd.Radius, 0, sd.Ticks.Value * sd.Every.Value, sd.Every.Value));
                    else strike(m.X, m.Y, sd.Radius, co);
                    break;
                case "bolt":
                    {
                        double n = sd.Count ?? 1, b = JsMath.Atan2(p.Y - m.Y, p.X - m.X); m.Dir = b;
                        double fly = sd.Fly.HasValue ? sd.Range * sd.Fly.Value : sd.Range + 1.2;
                        for (int i = 0; i < n; i++)
                        {
                            double a = b + (n > 1 ? (i / (n - 1) - 0.5) * (sd.Spread ?? 0) : 0), v = Skills.ProjV(sd);
                            Projs.Add(new Projectile { Id = nid++, X = m.X, Y = m.Y, Vx = JsMath.Cos(a) * v, Vy = JsMath.Sin(a) * v, Left = fly, Owner = m.Id, Skill = sd, Coef = co, Pierce = sd.Pierce == true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = Math.Max(0.35, sd.Radius) * Skills.PROJ_HIT_K, Delay = (sd.Gap ?? 0) * i });
                        }
                        if (sd.Finish.HasValue)
                            Projs.Add(new Projectile { Id = nid++, X = m.X, Y = m.Y, Vx = JsMath.Cos(b) * Skills.ProjV(sd), Vy = JsMath.Sin(b) * Skills.ProjV(sd), Left = fly, Owner = m.Id, Skill = sd, Coef = co * sd.Finish.Value, Pierce = true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = sd.Radius * 2 * Skills.PROJ_HIT_K, Delay = (sd.Gap ?? 0) * n });
                        break;
                    }
                case "blast":
                    fx(tx, ty, sd.Radius);
                    if (sd.Swords.HasValue)
                    {
                        // Triệu hồi kiếm: từng thanh bám theo người chơi (Follow), tới nơi lần lượt rồi đâm Ticks lần
                        int n = (int)sd.Swords.Value; double ev = sd.Every ?? 0.3;
                        for (int i = 0; i < n; i++) { var z = zone(p.X, p.Y, sd.Radius, Skills.SWORD_DELAY + i * Skills.SWORD_GAP, (sd.Ticks ?? 3) * ev, ev); z.Follow = p.Id; z.Next = 0.1; Zones.Add(z); }
                    }
                    else if (Tr(sd.Ticks)) Zones.Add(zone(tx, ty, sd.Radius, 0, sd.Ticks.Value * sd.Every.Value, sd.Every.Value));
                    else if (sd.Rays.HasValue)
                    {
                        // Nổ ở tâm rồi tỏa kiếm ra mọi hướng; đã ăn vụ nổ thì luồng kiếm đi qua không đánh lại
                        var hit = new List<double>(); if (near(tx, ty, sd.Radius)) { hit.Add(p.Id); Hit(m, p, co, sd); }
                        int n = (int)sd.Rays.Value;
                        for (int i = 0; i < n; i++)
                        {
                            double a = m.Dir + i * 2 * Math.PI / n;
                            Projs.Add(new Projectile { Id = nid++, X = tx, Y = ty, Vx = JsMath.Cos(a) * Skills.RAY_V, Vy = JsMath.Sin(a) * Skills.RAY_V, Left = sd.RayLen ?? 7, Owner = m.Id, Skill = sd, Coef = co, Pierce = true, Hit = new List<double>(hit), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = Skills.RAY_R });
                        }
                    }
                    else strike(tx, ty, sd.Radius, co);
                    break;
                case "dash":
                    {
                        // Lướt tới cách người chơi 1 ô (bot PK: không quá tầm chiêu; xung kích thì đã lao tới trong lúc ra đòn)
                        if (!(pk && sd.Rush))
                        {
                            double dx = p.X - m.X, dy = p.Y - m.Y, l = JsMath.Hypot(dx, dy), go = l > 1 ? l - 1 : 0;
                            if (pk) go = Math.Min(go, sd.Range);
                            double k = l > 1e-6 ? go / l : 0, nx = m.X + dx * k, ny = m.Y + dy * k;
                            if (!Blocked(nx, ny)) { m.X = nx; m.Y = ny; }
                        }
                        if (pk && Tr(sd.Shot))
                        {
                            // Đầu sói của Bôn Lang Thương: đạn bay thẳng phía trước từ chỗ tới
                            double a = m.Dir;
                            Projs.Add(new Projectile { Id = nid++, X = m.X, Y = m.Y, Vx = JsMath.Cos(a) * Skills.SHOT_V, Vy = JsMath.Sin(a) * Skills.SHOT_V, Left = sd.Shot.Value, Owner = m.Id, Skill = sd, Coef = co, Pierce = true, Hit = new List<double>(), Fx = sd.Fx, Color = sd.Color, Friendly = false, R = sd.Radius * Skills.PROJ_HIT_K });
                            break;
                        }
                        fx(p.X, p.Y, sd.Radius);
                        if ((co > 0 || (pk && sd.Debuff != null)) && near(m.X, m.Y, sd.Radius + 1)) { Hit(m, p, co, sd); if (pk && p == Player) FoeShove(m, sd); }
                        break;
                    }
                case "buff":
                    {
                        fx(m.X, m.Y, 1); var b = sd.Buff; if (b == null) break; var nb = b.Clone();
                        nb.Id = sd.Id; nb.Name = sd.Name; nb.T = b.Dur; nb.Color = sd.Color;
                        // Khiên trên đài nhỏ theo cùng hệ số với sát thương đối kháng, không thì nó chặn gấp nhiều lần
                        nb.Shield = Tr(b.Shield) ? b.Shield.Value * Atk(m, DmgOf(sd)) * Arena.PVP_DMG : (double?)null; BuffAttr(nb, sd, m);
                        AddBuff(m, nb);
                        break;
                    }
                case "heal":
                    {
                        fx(m.X, m.Y, sd.Radius); double h = Js.Round(Atk(m, DmgOf(sd)) * (sd.Heal ?? 0) + m.St.HpMax * 0.08);
                        m.Hp = Math.Min(m.St.HpMax, m.Hp + h); Emit(new HealEvent { X = m.X, Y = m.Y, V = h });
                        if (near(m.X, m.Y, sd.Radius)) Hit(m, p, co, sd);
                        break;
                    }
            }
        }

        void EndDuel(Actor mob)
        {
            var d = Duel; var c = C; var p = Player; var t = Arena.TIERS[d.Tier]; bool win = d.Over == "win";
            // Câu chốt trận của đấu thủ (người chơi thắng thì đấu thủ cay, thua thì đấu thủ khoe); bỏ cuộc cũng là đấu thủ thắng
            if (mob != null && d.Over != "left") FoeSay(win ? "thua" : "thang", null, true);
            Duel = null; duelBrain = null;
            if (mob != null) Mobs.Remove(mob);
            Projs = new List<Projectile>(); Zones = new List<Zone>();
            p.Buffs.RemoveAll(b => !b.Good); if (!Dead) { p.Hp = p.St.HpMax; p.Mp = p.St.MpMax; }
            // Bộ đếm ngày
            var m = c.Mats; double day = Economy.DayOf(c.Epoch); if (m[Arena.K_DAY] != day) { m[Arena.K_DAY] = day; m[Arena.K_N] = 0; }
            bool counted = m[Arena.K_N] < Arena.DAY_FIGHTS;
            var lines = ArenaText.RESULT[d.Over == "left" ? "quit" : d.Over];
            var r = new DuelResult { Win = win, Why = d.Over, Name = d.Name, Nick = d.Nick, Sect = d.Sect, Tier = d.Tier, Counted = counted, Line = (int)Math.Min(lines.Length - 1, Math.Floor(duelRng.Next() * lines.Length)) };
            int rank0 = Points.TierAt(Points.RANK_MARKS, c.Merit);
            if (counted)
            {
                m[Arena.K_N] = m[Arena.K_N] + 1; r.Merit = win ? t.Merit : Arena.LOSE_MERIT; GainMerit(r.Merit);
                if (m[Arena.K_N] >= Arena.DAY_FIGHTS) { r.DayDone = true; r.Fame += Arena.DAY_FAME; GainFame(Arena.DAY_FAME); }
            }
            // Thua trận tính thưởng thì mất danh vọng, không xuống dưới 0, chiêu đã học không mất. Hết lượt tính thưởng thì các trận
            // sau là đánh cho vui: không được, không mất gì (chủ dự án chốt 20/12/2026)
            if (!win && counted) { double lost = Math.Min(c.Fame, Arena.LOSE_FAME); c.Fame -= lost; r.Fame -= lost; }
            int rank1 = Points.TierAt(Points.RANK_MARKS, c.Merit); if (rank1 > rank0) r.Rank = Points.RANKS[rank1];
            LastDuel = r;
            string why = d.Over == "time" ? "hết giờ" : d.Over == "quit" ? "bỏ cuộc" : d.Over == "left" ? "rời đài" : "bị hạ";
            Log(win ? "Thắng " + d.Name + ": được " + Js.Num(r.Merit) + " công trạng." + (counted ? "" : " Hôm nay đã hết trận tính thưởng.")
                    : "Thua " + d.Name + " (" + why + "): " + (counted ? "được " + Js.Num(r.Merit) + " công trạng, mất " + Js.Num(-r.Fame > 0 ? -r.Fame : 0) + " danh vọng." : "trận đánh cho vui, không mất gì."), win ? "good" : "bad");
            if (r.Rank != null) Log("Thăng quân hàm " + r.Rank + ".", "good");
            Emit(new QuestEvent()); Rev++;
        }
    }
}
