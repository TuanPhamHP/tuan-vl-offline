// Port của src/sim/game.ts, phần lệnh công khai (người chơi và bot dùng chung) và thử võ công.
using System;
using System.Collections.Generic;
using System.Reflection;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /* ================= Lệnh: người chơi và bot dùng chung ================= */
        public bool MoveTo(double x, double y)
        {
            if (Dead) return false; Order = null; Channel = null; NpcGoal = null; Gathering = false; trapGo = null;
            var path = PathFind.FindPath(Map, new Pt(Player.X, Player.Y), new Pt(x, y)); Player.Path = path; return path.Count > 0;
        }
        static readonly double[] NUDGE_K = { 0.9, 0.5 };
        static double JsSign(double x) => double.IsNaN(x) ? double.NaN : x > 0 ? 1 : x < 0 ? -1 : x;
        /** Đi thẳng theo hướng (WASD) */
        public void Nudge(double dx, double dy)
        {
            var p = Player; if (Dead) return; Order = null; Channel = null; NpcGoal = null; Gathering = false; trapGo = null; double l = JsMath.Hypot(dx, dy); if (!Tr(l)) return;
            foreach (var k in NUDGE_K) { var t = new Pt(p.X + dx / l * k, p.Y + dy / l * k); if (!Blocked(t.X, t.Y)) { p.Path = new List<Pt> { t }; return; } }
            var tx = new Pt(p.X + JsSign(dx) * 0.4, p.Y); var ty = new Pt(p.X, p.Y + JsSign(dy) * 0.4);
            if (Tr(dx) && !Blocked(tx.X, tx.Y)) p.Path = new List<Pt> { tx }; else if (Tr(dy) && !Blocked(ty.X, ty.Y)) p.Path = new List<Pt> { ty };
        }
        /** Tung chiêu quanh thân (nova, buff, hồi máu, triệu hồi). Đang dở đòn thì xếp hàng. */
        public void Use(string id)
        {
            // Kỹ năng huyệt Kinh mạch đặt trên thanh phím: dùng thẳng, không qua hàng chờ ra chiêu
            int kn = KinhMach.SkillNodeOf(id); if (kn > 0) { if (!Dead) KmSkillUse(kn); return; }
            if (Dead || CanCast(id) != "ok") return;
            // Chiêu vận tụ khí đi qua Gather (đứng yên vận tới đầy)
            if (Skills.SKILL[id]?.Gather == true) { Gather(); return; }
            // Đang tấu cầm khúc (cả lúc ngồi xuống): Đoạn Thủy dừng khúc ngay rồi tung; chiêu khác xếp hàng chờ hết khúc (Game.Song.cs)
            Channel = null; Gathering = false;
            if (Playing != null) { if (id == Skills.SONG_CUT) { StopSong(); Cast(id); } else Queued = id; return; }
            if (Player.State == "cast" || Player.State == "leap") { Queued = id; atQ = null; } else Cast(id);
        }
        public void Stop() { Player.Path = new List<Pt>(); Order = null; Queued = null; atQ = null; NpcGoal = null; Gathering = false; trapGo = null; leapQ = null; }
        /// <summary>Đánh một mục tiêu bằng chiêu skill (mặc định đòn thường); lặp lại thì sau đó đánh bằng main (mặc định đòn thường)</summary>
        public void Attack(double target, string skill = null, bool repeat = true, string main = null) { if (Dead) return; skill = skill ?? main ?? BasicId; if (skill == null) return; Channel = null; NpcGoal = null; Gathering = false; trapGo = null; atQ = null; Order = new Order { Target = target, Skill = skill, Repeat = repeat, Main = main }; }
        /// <summary>Đòn thường của bộ chiêu đang dùng; null khi phái có nhánh mà chưa chọn nhánh</summary>
        public string BasicId => Skills.Basic(C.Sect, C.Branch)?.Id;
        /// <summary>
        /// Sinh một món (rơi, thưởng, quà bái sư, đồ thử): chỉ số theo đường cong của game (Items.MakeItem), rồi gắn mẫu JX2 hợp giới
        /// tính và hệ phái của nhân vật nếu đã nạp bảng mẫu (Items.ApplyJx2). Chọn mẫu theo id món nên không tốn thêm RNG chiến đấu
        /// </summary>
        Item NewItem(Rng rng, double id, string sect, double lvl, double q, string slot = null, Rng wrng = null, string weaponType = null)
        {
            var it = Items.MakeItem(rng, id, sect, lvl, q, slot, wrng, weaponType);
            Items.ApplyJx2(it, C.Gender, C.Branch, true);
            return it;
        }
        /// <summary>
        /// Đồ cũ trong save chưa có mẫu JX2 (save trước đợt đồ JX2): thu mua hết, kể cả món đang mặc, trả tiền theo giá thương nhân
        /// (Items.SellPrice) vào hành trang (chủ dự án chọn ở trang "Duyệt đồ JX2" 22/12/2026). Trả số món đã thu
        /// </summary>
        int ToJx2Items()
        {
            if (!Jx2Items.Loaded) return 0; var c = C; int n = 0; double money = 0;
            for (int i = c.Bag.Count - 1; i >= 0; i--) if (c.Bag[i].T == null) { money += Items.SellPrice(c.Bag[i]); c.Bag.RemoveAt(i); n++; }
            foreach (var k in c.Equip.Keys()) { var it = c.Equip[k]; if (it != null && it.T == null) { money += Items.SellPrice(it); c.Equip.Delete(k); n++; } }
            if (n > 0) { c.Money += money; Log("Đồ cũ đã đổi sang hệ đồ JX2: thu mua " + Js.Grp(n) + " món đồ cũ, được " + Economy.Money(money) + ".", "good"); }
            return n;
        }
        /// <summary>
        /// Save trước bản 22 (nền chiến đấu JX2): món JX2 chưa có chỉ số gốc riêng thì gieo theo mẫu, cùng RNG theo id món như lúc sinh
        /// (Items.RollJx2Base); món JX2 bỏ chỉ số đường cong cũ (Atk, Def, Hp). Cần bảng mẫu đã nạp
        /// </summary>
        void ToJx2Base()
        {
            if (!Jx2Items.Loaded) return; var c = C;
            // Đổi dòng ngẫu nhiên cũ (đường cong của game) sang trị bảng server một lần cho mỗi save (trang-bi-su-mon-chien-truong.md mục 8)
            bool toRaw = Jx2Attrs.Loaded && c.Mats[K_DONG_RAW] != 1;
            // Đổi lần hai (28/12/2026 tối): dòng ngẫu nhiên ngoài bể server của loại món thay bằng dòng hợp lệ (Jx2Attrs.FixPoolLines)
            bool fixPool = Jx2Attrs.Loaded && c.Mats[K_DONG_RAW2] != 1;
            void Fix(Item it)
            {
                if (it?.T == null) return; var t = Jx2Items.Get(it.T); if (t == null) return;
                if (!Items.HasJx2Base(it)) Items.RollJx2Base(it, t);
                it.Atk = 0; it.Def = 0; it.Hp = 0;
                // Món theo bộ sinh trước 26/12/2026 ra phẩm Thường: đổi sang màu của bộ
                if (t.Line != null) it.Q = TrangBiBo.SetQ(t);
                // Món có mã bộ (đồ vàng: Cửu Châu, Thái Hư, Tàng Kiếm, món theo bộ khác) mua ở sạp, đấu giá hay rơi ngẫu nhiên trước 28/12/2026 mang
                // dòng ngẫu nhiên theo phẩm: server không có dòng đó, bỏ đi, giữ dòng cố định của mẫu, cường hóa, khóa (mục 6 tới 8 của tài liệu
                // trang-bi-su-mon-chien-truong.md). Món của hệ riêng ghi dòng vào Affix (Bát Quái, Thương Hải Châu, Kim Xà, Văn Sức, ngoại trang) thì để nguyên
                bool gear = Items.JxGear(it);
                if (gear && t.Set != 0 && it.Affix != null && it.Affix.Count > 0) it.Affix.Clear();
                else if (gear && it.Affix != null)
                {
                    if (toRaw) Jx2Attrs.ToServerLines(it.Affix, it.Lvl);
                    if (fixPool) Jx2Attrs.FixPoolLines(it, t);
                }
                // Món theo bộ mà server khóa giao dịch (TrangBiBo.Locked): món đã có trong save cũng khóa, như nhận về từ server
                if (TrangBiBo.Locked(t)) it.Bind = true;
            }
            foreach (var it in c.Bag) Fix(it);
            foreach (var k in c.Equip.Keys()) Fix(c.Equip[k]);
            if (c.Box != null) foreach (var it in c.Box) Fix(it);
            if (Jx2Attrs.Loaded) { c.Mats[K_DONG_RAW] = 1; c.Mats[K_DONG_RAW2] = 1; }
            // Dòng kích hoạt giảm phòng lưu khóa gộp proc_defdown (trước 29/12/2026) đổi sang khóa theo loại hiệu ứng một lần (Jx2Attrs.ToProcKinds):
            // đồ mặc, hành trang, rương, hòm đấu giá; món Bát Quái quy theo cấp phôi Bát Quái như lúc khảm
            if (Jx2Attrs.Loaded && c.Mats[K_DONG_PROC] != 1)
            {
                void P(Item it) { if (it?.Affix != null) Jx2Attrs.ToProcKinds(it.Affix, BatQuai.Is(it) ? BatQuai.LK_LVL : it.Lvl); }
                foreach (var it in c.Bag) P(it);
                foreach (var k in c.Equip.Keys()) P(c.Equip[k]);
                if (c.Box != null) foreach (var it in c.Box) P(it);
                if (c.Gh?.AucBoxes != null) foreach (var b in c.Gh.AucBoxes) P(b?.It);
                c.Mats[K_DONG_PROC] = 1;
            }
            // Viên Linh thạch (Khảm) giảm phòng, giảm công đối phương khảm trước 02/01/2027 lưu trị quy theo đường cong dòng đồ cấp 70, trừ điểm phòng
            // trước 03/01/2027 theo cấp tương đối: tính lại một lần theo trị số của viên (BatQuai.FixProcRaw; khóa đổi tên để save đã chạy bản 02/01 chạy lại)
            if (Jx2Attrs.Loaded && c.Mats[K_DONG_HT] != 1)
            {
                foreach (var it in c.Bag) BatQuai.FixProcRaw(it);
                foreach (var k in c.Equip.Keys()) BatQuai.FixProcRaw(c.Equip[k]);
                if (c.Box != null) foreach (var it in c.Box) BatQuai.FixProcRaw(it);
                if (c.Gh?.AucBoxes != null) foreach (var b in c.Gh.AucBoxes) BatQuai.FixProcRaw(b?.It);
                c.Mats[K_DONG_HT] = 1;
            }
        }
        /// <summary>
        /// Khóa c.Mats: save đã đổi dòng ngẫu nhiên sang trị bảng server (ToJx2Base, 28/12/2026), đã thay dòng ngoài bể server (lần hai), đã đổi
        /// dòng kích hoạt giảm phòng sang khóa theo loại (29/12/2026)
        /// </summary>
        public const string K_DONG_RAW = "dong_raw", K_DONG_RAW2 = "dong_raw2", K_DONG_PROC = "dong_proc", K_DONG_HT = "dong_ht_proc2";
        /// <summary>
        /// Bộ đồ khởi đầu JX2 cho nhân vật mới (nền chiến đấu JX2: lực đánh là sát thương vũ khí cộng thuộc tính, tay không gần như không
        /// đánh được): vũ khí, mão, áo, hạ y cấp 1 phẩm thường, mặc luôn. Chỉ nhân vật cấp 1 chưa chơi giây nào, chưa có món nào; RNG riêng
        /// </summary>
        void StarterKit()
        {
            var c = C; if (!Jx2Items.Loaded || c.Stat.Time > 0 || c.Lvl > 1 || c.Equip.Count > 0 || c.Bag.Count > 0) return;
            var r = new Rng(0x5747 + c.NextId);
            foreach (var slot in new[] { "weapon", "helm", "armor", "pants" })
            {
                var it = NewItem(r, c.NextId++, c.Sect, 1, 0, slot, wpnRng, slot == "weapon" ? BranchWeapon : null);
                if (it.T != null && Chars.CanEquip(c, it)) c.Equip[slot] = it;
            }
        }
        /// <summary>
        /// Save đã vào phái mà vũ khí đang cầm không hợp phái (trước khi bật luật vũ khí 24/12/2026, hay tay không): trong hành trang có vũ khí
        /// hợp thì cầm lên, không có thì sư môn gửi một vũ khí của nhánh (GiveSectWeapon, RNG riêng). Gọi lúc nạp save
        /// </summary>
        void SectWeaponFix()
        {
            var c = C; if (c.Sect == "tanthu" || !Jx2Items.Loaded) return;
            // Vũ khí hợp loại mà mẫu lệch giới tính, hệ phái (Chars.InactiveWhy) cũng không thi triển được chiêu, nên đổi như vũ khí không hợp phái
            var cur = c.Equip["weapon"]; if (cur != null && Chars.WeaponFits(c, cur) && Chars.TplWhy(c, cur) == null) return;
            var fit = c.Bag.Find(x => x.Slot == "weapon" && !string.IsNullOrEmpty(x.WeaponType) && Chars.WeaponFits(c, x) && Chars.CanEquip(c, x));
            // Chưa vào map (Player chưa dựng) nên đổi thẳng trong Char, không qua lệnh Equip
            if (fit != null) { c.Bag.Remove(fit); if (cur != null) c.Bag.Add(cur); c.Equip["weapon"] = fit; Log("Vũ khí đang cầm không hợp phái, đã cầm " + Items.ItemName(fit) + " trong hành trang.", "info"); return; }
            var r = new Rng(0x7e4f + c.NextId); GiveSectWeapon(r, r);
        }
        /// <summary>Loại vũ khí của nhánh đang theo, cho đồ sinh ra (rơi, thưởng, tặng lúc bái sư); null là theo vũ khí nhập môn của phái</summary>
        string BranchWeapon { get { var b = Skills.Branch(C.Sect, C.Branch); return b?.WeaponTypes != null && b.WeaponTypes.Count > 0 ? b.WeaponTypes[0] : null; } }
        /// <summary>Học luôn chiêu vận tụ khí của nhánh (Võ Tông không có nó thì không ra được chiêu nào)</summary>
        void LearnGather() { var gs = GatherSkill; if (gs != null && !Tr(C.Skills[gs.Id])) C.Skills[gs.Id] = 1; }
        /// <summary>Bộ chiêu đang dùng (theo nhánh, hoặc bộ cũ của phái chưa làm lại); phần tử đầu là đòn thường</summary>
        public List<SkillDef> MySkills => Skills.Of(C.Sect, C.Branch);
        /// <summary>Chạy tới một NPC của thành đang đứng; NPC ở thành khác thì không làm gì (phải Thần hành tới thành đó trước)</summary>
        public void GoNpc(string id) { var n = NpcHere(id); if (n == null || Dead) return; MoveTo(n.X, n.Y); NpcGoal = id; }
        /// <summary>role: NpcDef.Role</summary>
        public bool Near(string role)
        {
            foreach (var n in World.NpcsOf(Map.Def.Id)) if (n.Role == role && Dist(n.X, n.Y, Player.X, Player.Y) < 2.6) return true;
            return false;
        }
        public Actor NearestMob(double max = 9)
        {
            double b = max; Actor r = null;
            foreach (var m in Mobs) if (m.Hp > 0 && m.Returning != true) { double d = Dist(m.X, m.Y, Player.X, Player.Y) - (Tr(m.Target) ? 2 : 0); if (d < b) { b = d; r = m; } }
            return r;
        }

        /** Thần hành tới mọi map đang mở (World.Open: chỉ map JX2), không giới hạn cấp (chủ dự án bỏ ngày 18/12/2026; bản web chỉ cho tới map có Min − 2 ≤ cấp). Bot vẫn tự chọn bãi theo cấp quái. */
        public bool CanTravel(string id) => id != null && World.MAP.Has(id) && World.Open(id);
        /** Phí thần hành: chỉ tính khi nhảy thẳng từ bãi này sang bãi khác */
        public double TravelFee(string id) => Town || World.IsTown(id) ? 0 : Economy.TRAVEL_FEE;
        public bool Travel(string id)
        {
            if (Dead || id == Map.Def.Id || !CanTravel(id) || PkTownBlocked(id)) return false;
            double fee = TravelFee(id); if (C.Money < fee) return false;
            C.Money -= fee; Stop(); Channel = new TravelChannel { Map = id, T = 2.2 }; Rev++; return true;
        }
        public void Revive(bool here)
        {
            // Chiến trường: tự dậy ở hậu doanh sau ChienTruong.REVIVE giây (Game.TickBattle)
            if (!Dead || Bf != null) return; var c = C; double cost = ReviveCost();
            // Kiếm Đãng Yến Vân: gục trong trận thì hồi sinh ở khu chết (Game.YenVan.cs), không về thành
            if (InYenVan) { YvRevive(); return; }
            if (InVkt) { VktRevive(); return; }
            if (InTnt) { TntRevive(); return; }
            // Mật thất sư môn: đứng dậy ở điểm vào, đang chờ tiếp ải thì tính thua; Sát Thủ Đường: về Đường Môn (Game.MatThat.cs, Game.SatThuDuong.cs)
            if (InMatThat) { MtRevive(); return; }
            if (InStd) { StdRevive(); return; }
            if (InTtd) { TtdRevive(); return; }
            if (InThu) { ThuRevive(); return; }
            if (here && c.Money >= cost) { c.Money -= cost; var p = Player; p.State = "idle"; p.Hp = p.St.HpMax * 0.6; p.Mp = p.St.MpMax * 0.6; Rev++; return; }
            // Về thành gần nhất của map đang đứng (MapDef.Hub); đang ở thành thì hồi sinh ngay tại thành đó
            Player.Hp = 0; Enter(World.HubOf(Map.Def.Id)); Player.Hp = Player.St.HpMax;
        }
        /** Giá cố định, gấp đôi theo số lần chết trong ngày (GMT+7) */
        public double ReviveCost() => Dungeon != null ? 0 : Economy.ReviveCost(C.Daily.Deaths); // trong phó bản hồi sinh tại chỗ miễn phí

        /** Đủ điều kiện trùng sinh: cấp, tiền, linh thạch thường, Lõi Luân Hồi. Xem docs/thiet-ke/vo-cong.md mục 3 */
        public bool CanRebirth() { var c = C; var k = Economy.RebirthCost(c.Rebirth); return c.Lvl >= Economy.RebirthLevel(c.Rebirth) && c.Money >= k.Money && c.LsT >= k.LsT && c.Mats["loiLuanHoi"] >= k.Core; }
        /** Trùng sinh: về cấp 10, tiềm năng trả lại theo công thức mới, nhận một Tu Luyện Châu khóa; giữ võ công, đồ, tiền, nhiệm vụ */
        public bool Rebirth()
        {
            var c = C; if (Dead || !Near("rebirth") || !CanRebirth()) return false;
            var k = Economy.RebirthCost(c.Rebirth); c.Money -= k.Money; c.LsT -= k.LsT; c.Mats["loiLuanHoi"] = c.Mats["loiLuanHoi"] - k.Core;
            c.Rebirth++; c.Lvl = Economy.REBIRTH_START; c.Xp = 0; c.Attr = Chars.EmptyAttr(); Chars.SetGoc1(c); c.AttrPts = PotTotal();
            GrantMounts(false); Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax;
            // Ngựa chuyển sinh (define_reborn.lua, 30 ngày): Niên thú, Bạch Hổ, Hắc Hổ, phi kiếm, Long Mã, Cửu Vĩ Tuyết Hồ theo lần trùng sinh
            var rh = MountRules.RebirthHorse(c.Rebirth);
            if (rh != null && GainMountTimed(rh, MountRules.REBIRTH_HORSE_DAYS * 86400)) Log("Nhận thú cưỡi " + Mounts.Get(rh).Name + " (" + Js.Grp(MountRules.REBIRTH_HORSE_DAYS) + " ngày).", "good");
            // Ngoại trang chuyển sinh (define_reborn.lua g_tbRebornCoats): bộ của tầng min(n, 10) theo hướng đã chọn (Game.ChuyenSinhTrang.cs)
            CsOnRebirth();
            // Mỗi lần trùng sinh tặng một Tu Luyện Châu khóa để chuyển môn phái (chủ dự án chốt 02/01/2027)
            var tk = Shops.MatKey(ChuyenPhai.TLC, true); c.Mats[tk] = Math.Max(0, c.Mats[tk]) + 1;
            Log("Nhận 1 " + ItemLooks.Goods(ChuyenPhai.TLC).Name + ", dùng trong Túi đồ để chuyển môn phái.", "good");
            Emit(new RebirthEvent { N = c.Rebirth }); Log("Trùng sinh lần " + Js.Grp(c.Rebirth) + ". Về cấp " + Js.Grp(Economy.REBIRTH_START) + ", có " + Js.Grp(c.AttrPts) + " điểm tiềm năng; lên cấp nhận điểm theo bảng chuyển sinh " + Js.Grp(Math.Min(5, c.Rebirth)) + " của JX2.", "good");
            Rev++; return true;
        }
        /** Bái sư được không: đang là Tân Thủ, đủ cấp, đúng giới tính phái nhận */
        public bool CanJoin(string id) { var c = C; var sd = Skills.SECTS[id]; return id != "tanthu" && !Skills.Closed(id) && c.Sect == "tanthu" && c.Lvl >= Skills.SECT_JOIN_LVL && (string.IsNullOrEmpty(sd.Gender) || sd.Gender == c.Gender); }
        /**
         * Bái sư nhập môn ở Sứ giả các phái: đổi phái (và chọn nhánh nếu phái có nhánh), bỏ chiêu Tân Thủ và hoàn điểm võ công,
         * học đòn thường, tẩy tiềm năng miễn phí một lần, nhận một vũ khí của phái. Phái có nhánh mà không nêu nhánh thì vào nhánh đầu.
         */
        public bool JoinSect(string id, string branch = null) => JoinSect(id, branch, false);
        /// <summary>test: lối tắt của nút thử (TestBoost), bỏ qua điều kiện đứng cạnh Sứ giả, đang là Tân Thủ, đủ cấp, giới tính</summary>
        bool JoinSect(string id, string branch, bool test)
        {
            var c = C; if (Dead || (!test && (!Near("sect") || !CanJoin(id)))) return false;
            if (test && (id == "tanthu" || Skills.SECTS[id] == null)) return false;
            // Nhánh tạm đóng (Skills.CLOSED_BRANCHES) không bái sư được; không nêu nhánh thì vào nhánh đầu còn mở
            var bs = test ? Skills.BranchesOf(id) : Skills.OpenBranchesOf(id); if (bs.Count > 0) { branch = branch ?? bs[0].Id; if (Skills.Branch(id, branch) == null || !test && Skills.Closed(id, branch)) return false; } else branch = "";
            double spent = 0; foreach (var kv in c.Skills) spent += Skills.SKILL[kv.Key]?.Sect == "tanthu" ? kv.Value : 0;
            c.Sect = id; c.Branch = branch; c.Skills = new JsMap<double> { [Skills.Basic(id, branch).Id] = 1 }; c.SkillPts += Math.Max(0, spent - 1); var oldHb = c.Hotbar; c.Hotbar = Chars.NewHotbar(); KeepBarItems(oldHb); LearnGather(); ResetQi();
            c.Attr = Chars.EmptyAttr(); Chars.SetGoc1(c); c.AttrPts = PotTotal();
            // Nút thử (test) tự mặc bộ đồ thử cùng cấp nên giữ vũ khí bái sư như cũ, không tặng bộ sư môn 1
            if (test || !GiveSectSet()) GiveSectWeapon(Rng, wpnRng);
            // Ngoại trang phái (faction_main_*.lua): mặc thẳng vào ô ngoại trang còn trống, không chiếm túi, id riêng (sim không đổi)
            if (!test) TtSectGift(id);
            foreach (var qid in c.Quests.Keys()) if (Qstep(qid)?.Kind == "sect") Advance(qid);
            // Phái có ngựa tặng (Dương Gia, server phát Chiến mã sơ cấp lúc nhập hệ phái): nhận ngựa và ngồi sẵn trên ngựa, vì chiêu của
            // phái chỉ đánh được khi cưỡi
            GrantMounts(true); if (Mounts.LadderOf(id) != null) RideNow();
            Player.Look = Chars.LookOf(c); Order = null; Queued = null; Refresh();
            var bn = Skills.Branch(id, branch)?.Name;
            Emit(new SectEvent { Id = id }); Log("Bái sư nhập môn " + Skills.SECTS[id].Name + (bn != null ? ", theo nhánh " + bn : "") + ". Tiềm năng được trả lại để cộng theo đường của phái.", "good");
            return true;
        }
        /// <summary>
        /// Sư phụ trao vũ khí của nhánh (bái sư, chọn nhánh): vũ khí đang cầm không hợp phái hay tay không thì cầm luôn món mới, món cũ vào
        /// hành trang (đầy thì bán lấy tiền), vì không có vũ khí hợp phái thì không thi triển được chiêu (Chars.WeaponFits). Vũ khí đang cầm
        /// đã hợp thì món mới vào hành trang, đầy thì thôi (không gọi RNG, giữ chuỗi ngẫu nhiên như trước)
        /// </summary>
        void GiveSectWeapon(Rng rng, Rng wrng)
        {
            var c = C; var cur = c.Equip["weapon"]; bool wear = cur == null || !Chars.WeaponFits(c, cur) || Chars.TplWhy(c, cur) != null;
            if (!wear && Chars.BagFull(c)) return;
            var it = NewItem(rng, c.NextId++, c.Sect, c.Lvl, 1, "weapon", wrng, BranchWeapon);
            if (wear)
            {
                c.Equip["weapon"] = it;
                if (cur != null) { if (!Chars.BagFull(c)) c.Bag.Add(cur); else { c.Money += Items.SellPrice(cur); Log("Hành trang đầy, " + Items.ItemName(cur) + " đã bán lấy " + Economy.Money(Items.SellPrice(cur)) + ".", "info"); } }
                Log("Sư phụ trao " + Items.ItemName(it) + " (" + Chars.WeaponTypeNames(c) + "), đã cầm lên tay.", "good");
            }
            else c.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
        }
        /// <summary>
        /// Vào hệ phái được tặng nguyên bộ sư môn 1 của hệ phái, đúng giới tính, dáng (server faction_master_main.lua join_route_main →
        /// Add_Faction_Equipment: nón, áo, quần, vũ khí; docs/thiet-ke/trang-bi-su-mon-chien-truong.md mục 2.3). Món mặc được mà ô đang trống
        /// (vũ khí: tay không hay vũ khí không hợp phái) thì mặc luôn, còn lại vào hành trang (áo cần 200 điểm sư môn nên thường vào hành
        /// trang); hành trang đầy thì món đó thôi. False khi nhánh không có dữ liệu bộ 1 (người gọi trao vũ khí như cũ). Không gọi RNG
        /// </summary>
        bool GiveSectSet()
        {
            var c = C; if (!Jx2Items.Loaded || string.IsNullOrEmpty(c.Branch)) return false;
            int sex = c.Gender == "nu" ? 2 : 1, body = sex == 2 ? 3 : 1; bool any = false; string wt = BranchWeapon;
            var set = new List<ItemTpl>();
            foreach (var t in Jx2Items.ALL)
                if (t.Line == "sm" && t.LTier == 1 && t.Branch == c.Branch && (t.Sex == 0 || t.Sex == sex) && (t.Body == 0 || t.Body == body)
                    && !set.Exists(x => x.Slot == t.Slot) && (t.Slot != "weapon" || wt == null || t.WType == wt)) set.Add(t);
            foreach (var t in set)
            {
                var it = Items.FromTpl(t, c.NextId++, c.Sect); var cur = c.Equip[t.Slot];
                bool wear = Chars.CanEquip(c, it) && (cur == null || (t.Slot == "weapon" && !Chars.WeaponFits(c, cur)));
                if (wear) { if (cur != null && !Chars.BagFull(c)) c.Bag.Add(cur); c.Equip[t.Slot] = it; }
                else if (!Chars.BagFull(c)) c.Bag.Add(it); else continue;
                any = true; Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            }
            if (any) Log("Sư phụ trao bộ " + (Jx2Attrs.SuitOf(set[0])?.Name ?? "sư môn") + " của hệ phái (" + set.Count + " món).", "good");
            return any;
        }
        /**
         * Chọn nhánh miễn phí khi đã ở phái có nhánh mà nhánh còn trống (save cũ của phái đã làm lại theo nhánh).
         * Làm được ở bất cứ đâu; học đòn thường của nhánh. Đổi nhánh khi đã có nhánh thì làm sau (gặp sứ giả, tốn bạc).
         */
        public bool ChooseBranch(string branch)
        {
            var c = C; if (Dead || !Skills.NeedBranch(c.Sect, c.Branch) || Skills.Branch(c.Sect, branch) == null) return false;
            c.Branch = branch; var b = Skills.Basic(c.Sect, branch); if (!Tr(c.Skills[b.Id])) c.Skills[b.Id] = 1; var oldHb = c.Hotbar; c.Hotbar = Chars.NewHotbar(); KeepBarItems(oldHb); LearnGather(); ResetQi();
            if (!GiveSectSet() && !Chars.WeaponFits(c, c.Equip["weapon"])) GiveSectWeapon(Rng, wpnRng);
            Player.Look = Chars.LookOf(c); Order = null; Queued = null; Cds = new JsMap<double>(); Refresh();
            Emit(new SectEvent { Id = c.Sect }); Log("Theo nhánh " + Skills.Branch(c.Sect, branch).Name + " của " + Skills.SECTS[c.Sect].Name + ".", "good");
            return true;
        }
        /* ---------- Hai ô chuột và phím tắt (vo-cong.md mục 7) ---------- */
        /// <summary>Phím gán được cho chiêu, theo VL2; tránh các phím mở bảng (F3, K, M, B, J, O)</summary>
        public static readonly string[] HOTKEYS = { "Q", "W", "E", "R", "A", "S", "D", "F", "Z", "X", "C" };
        Hotbar Hb => C.Hotbar ?? (C.Hotbar = Chars.NewHotbar());

        /* ---------- Bộ chiêu (cụm chiêu trên màn hình): BAR_SETS bộ, mỗi bộ BAR_SLOTS ô ---------- */
        /// <summary>Các bộ chiêu, sửa cho đủ hình dạng (save cũ, dữ liệu thiếu)</summary>
        List<List<string>> Bar
        {
            get
            {
                var h = Hb; if (h.Sets == null) h.Sets = Chars.NewSets();
                while (h.Sets.Count < Chars.BAR_SETS) h.Sets.Add(new List<string>());
                foreach (var l in h.Sets) { if (l == null) continue; while (l.Count < Chars.BAR_SLOTS) l.Add(""); }
                for (int i = 0; i < h.Sets.Count; i++) if (h.Sets[i] == null) { var l = new List<string>(); for (int j = 0; j < Chars.BAR_SLOTS; j++) l.Add(""); h.Sets[i] = l; }
                return h.Sets;
            }
        }
        /// <summary>Bộ chiêu đang dùng (0 là bộ đầu)</summary>
        public int BarSet { get { double v = Hb.Set; return Tr(v) && v >= 0 && v < Chars.BAR_SETS ? (int)v : 0; } }
        /// <summary>Đổi bộ chiêu đang dùng</summary>
        public void SetBar(int set) { if (set < 0 || set >= Chars.BAR_SETS || set == BarSet) return; Hb.Set = set; Rev++; }
        /// <summary>Chiêu ở một ô của bộ (mặc định bộ đang dùng); null là ô trống, chiêu không còn dùng được hay ô giữ vật phẩm (BarItem)</summary>
        public string BarSkill(int slot, int set = -1)
        {
            if (set < 0) set = BarSet; if (set >= Chars.BAR_SETS || slot < 0 || slot >= Chars.BAR_SLOTS) return null;
            var id = Bar[set][slot]; return !string.IsNullOrEmpty(id) && BarOk(id) && id != BasicId ? id : null;
        }
        /// <summary>Đặt chiêu vào một ô (id null là bỏ trống, cả ô đang giữ vật phẩm, trang bị). Trong một bộ mỗi chiêu chỉ ở một ô: ô cũ của chiêu đó thành trống</summary>
        public void SetBarSlot(int set, int slot, string id)
        {
            if (set < 0 || set >= Chars.BAR_SETS || slot < 0 || slot >= Chars.BAR_SLOTS) return;
            if (id != null && (!BarOk(id) || id == BasicId)) return;
            var l = Bar[set];
            if (id != null) for (int i = 0; i < l.Count; i++) if (l[i] == id) l[i] = "";
            l[slot] = id ?? ""; Rev++;
        }
        /// <summary>
        /// Xếp các chiêu chủ động đã học mà chưa nằm ở ô nào vào ô trống đầu tiên, từ bộ đầu (vừa học chiêu mới, vào Thử võ công, đổi
        /// nhánh). Đòn thường không xếp: nó ở nút đánh chính. Ô đang giữ vật phẩm, trang bị không bị chiếm.
        /// </summary>
        public void BarFill()
        {
            var bar = Bar; var basic = BasicId; bool any = false;
            foreach (var s in MySkills)
            {
                if (s.Kind == "passive" || s.Id == basic || !Slottable(s.Id)) continue;
                bool has = false; foreach (var l in bar) if (l.Contains(s.Id)) { has = true; break; }
                if (has) continue;
                for (int i = 0; i < Chars.BAR_SETS && !has; i++)
                    for (int j = 0; j < Chars.BAR_SLOTS; j++)
                        if (BarEmpty(j, i)) { bar[i][j] = s.Id; has = true; any = true; break; }
            }
            if (any) Rev++;
        }
        /// <summary>
        /// Đặt được vào ô bộ chiêu: như Slottable, thêm Khinh công (võ công căn bản ai cũng có, không nằm trong bảng chiêu; chủ dự án 02/01/2027:
        /// điện thoại bỏ nút khinh công riêng, khinh công tự cài vào ô như chiêu khác). Ô chuột, phím tắt vẫn theo Slottable
        /// </summary>
        public bool BarOk(string id) => id == Skills.QG_ID || Slottable(id);
        /// <summary>Khóa c.Mats đánh dấu đã tự xếp Khinh công vào bộ chiêu một lần (LeapBarOnce)</summary>
        public const string K_QG_BAR = "qg_bar";
        /// <summary>
        /// Xếp Khinh công vào ô trống đầu tiên của bộ chiêu một lần (Hud màn cảm ứng gọi khi dựng cụm chiêu, thay nút khinh công riêng đã bỏ): đã có
        /// ở ô nào hay đã xếp lần trước thì thôi, người chơi gỡ ra thì không tự xếp lại; hết ô trống thì để người chơi tự cài ở bảng Bộ chiêu
        /// </summary>
        public void LeapBarOnce()
        {
            var c = C; if (c.Mats == null || c.Mats[K_QG_BAR] >= 1) return;
            var bar = Bar; bool has = false; foreach (var l in bar) if (l.Contains(Skills.QG_ID)) { has = true; break; }
            for (int i = 0; i < Chars.BAR_SETS && !has; i++)
                for (int j = 0; j < Chars.BAR_SLOTS; j++)
                    if (BarEmpty(j, i)) { bar[i][j] = Skills.QG_ID; has = true; break; }
            c.Mats[K_QG_BAR] = 1; Rev++;
        }
        /// <summary>Chiêu đặt được vào ô chuột, gán được phím: chiêu chủ động đã học của bộ chiêu đang dùng</summary>
        public bool Slottable(string id) { var s = id == null ? null : Skills.SKILL[id]; return s != null && s.Kind != "passive" && Tr(SkillLv(id)) && Skills.InUse(s, C.Sect, C.Branch); }
        /// <summary>Chiêu đang ở ô chuột ('L' | 'R'); ô trái trống thì là đòn thường, ô phải trống là null</summary>
        public string SlotSkill(string m) { var id = m == "L" ? Hb.L : Hb.R; return Slottable(id) ? id : m == "L" ? BasicId : null; }
        public void SetSlot(string m, string id) { if (id != null && !Slottable(id)) return; if (m == "L") Hb.L = id ?? ""; else Hb.R = id ?? ""; Rev++; }
        /// <summary>Gán phím cho chiêu, nạp vào ô m khi bấm. Mỗi chiêu một phím, mỗi phím một chiêu</summary>
        public void BindKey(string key, string id, string m)
        {
            if (Array.IndexOf(HOTKEYS, key) < 0 || !Slottable(id) || (m != "L" && m != "R")) return;
            foreach (var k in Hb.Keys.Keys()) if (Hb.Keys[k]?.S == id) Hb.Keys.Delete(k);
            Hb.Keys[key] = new HotKey { S = id, M = m }; Rev++;
        }
        public void UnbindKey(string key) { if (Hb.Keys.Has(key)) { Hb.Keys.Delete(key); Rev++; } }
        /// <summary>Phím đang gán cho chiêu (null nếu chưa gán)</summary>
        public string KeyFor(string id) { foreach (var kv in Hb.Keys) if (kv.Value?.S == id) return kv.Key; return null; }
        /// <summary>Chiêu và ô của một phím tắt; null nếu phím trống hoặc chiêu không còn dùng được</summary>
        public HotKey HotKeyOf(string key) { var h = Hb.Keys.TryGet(key, out var v) ? v : null; return h != null && Slottable(h.S) ? h : null; }

        /// <summary>k: AttrId. Trần so với gốc gồm cả điểm khởi đầu như engine (VA 0x5a95d8): sau bái sư mỗi tiềm năng nhận tối đa AllocCap − 1 điểm</summary>
        public void AddAttr(string k, double n = 1) { var c = C; n = Math.Min(Math.Min(n, c.AttrPts), AllocRoom(k)); if (n <= 0 || !Attrs.Allocatable(k)) return; c.Attr[k] += n; c.AttrPts -= n; Refresh(); }
        /// <summary>Số điểm còn phân được vào tiềm năng k trước khi chạm trần phân điểm</summary>
        public double AllocRoom(string k) { var c = C; int j = Array.IndexOf(Jx2Combat.ATTR5, k); return Attrs.AllocCap(c.Rebirth) - (j >= 0 ? Chars.StartOf(c, j) : 0) - c.Attr[k]; }
        /// <summary>
        /// Tổng điểm tiềm năng tự phân được: bảng cấp JX2, điểm thưởng vĩnh viễn (BonusPts: Lõi, Ngộ Đạo Đan, Tiên Thiên Thái Dịch Hỗn Nguyên Công),
        /// 15 điểm khởi đầu khi gốc đã về 1
        /// </summary>
        public double PotTotal() { var c = C; return Chars.TotalPotential(c.Lvl, c.Rebirth) + Attrs.RebirthPts(c.Rebirth) + BonusPts() + Chars.FreeStart(c); }
        /// <summary>Điểm tiềm năng thưởng vĩnh viễn: Lõi và Ngộ Đạo Đan của Tiểu Thế Giới (TlAttrBonus), Thái Dịch (TdPts); tẩy điểm, trùng sinh, bái sư giữ nguyên</summary>
        public double BonusPts() => TlAttrBonus() + TdPts();
        /// <summary>Tổng điểm tiềm năng đã cộng vào tám tiềm năng</summary>
        /// <summary>
        /// Save trước luật tiềm năng JX2 (25/12/2026, docs/thiet-ke/van-suc.md mục 7): trả lại mọi điểm đã phân, kể cả điểm ở Khí Hải, Ý Chí,
        /// May Mắn, rồi đặt điểm chưa phân bằng tổng theo bảng JX2 cộng điểm thưởng Tiểu Thế Giới, như khi tẩy điểm. Chạy một lần (Chars.K_POT_JX2)
        /// </summary>
        void ToJx2Pot()
        {
            var c = C; if (c.Mats[Chars.K_POT_JX2] >= 1) return;
            c.Mats[Chars.K_POT_JX2] = 1;
            double spent = AttrSpent(), total = PotTotal();
            if (spent <= 0 && c.AttrPts == total) return;
            c.Attr = Chars.EmptyAttr(); c.AttrPts = total;
            var names = new List<string>(); foreach (var k in Jx2Attrs.POT5) names.Add(Attrs.ATTRS[k].Name);
            Log("Điểm tiềm năng đổi theo luật JX2: mỗi cấp nhận 3 tới 12 điểm tùy cấp, chỉ " + string.Join(", ", names) + " nhận điểm. Đã trả lại toàn bộ, có " + Js.Grp(total) + " điểm để phân lại.", "info");
        }
        /// <summary>
        /// Save trước luật tiềm năng 27/12/2026 (docs/thiet-ke/tiem-nang.md): nhân vật đã bái sư có gốc năm thuộc tính về 1 và 15 điểm khởi đầu
        /// thành điểm tự do. Trả hết điểm đã phân rồi đặt điểm chưa phân bằng tổng mới, như engine kiểm lại lúc đăng nhập. Tổng mới đã tính điểm các
        /// cấp theo luật trùng sinh vô hạn 02/01/2027 nên đánh dấu luôn Chars.K_POT_C. Chạy một lần (Chars.K_POT_B)
        /// </summary>
        void ToJx2PotB()
        {
            var c = C; if (c.Mats[Chars.K_POT_B] >= 1) return;
            c.Mats[Chars.K_POT_B] = 1; c.Mats[Chars.K_POT_C] = 1;
            if (c.Sect != "tanthu") Chars.SetGoc1(c);
            double spent = AttrSpent(), total = PotTotal();
            if (spent <= 0 && c.AttrPts == total) return;
            c.Attr = Chars.EmptyAttr(); c.AttrPts = total;
            Log("Điểm tiềm năng chỉnh theo server JX2: đã bái sư thì năm tiềm năng gốc về 1 và 15 điểm khởi đầu thành điểm tự do. Đã trả lại toàn bộ, có " + Js.Grp(total) + " điểm để phân lại.", "info");
        }
        /// <summary>
        /// Save trước luật 02/01/2027 (docs/thiet-ke/tiem-nang.md mục 3): điểm mỗi cấp theo cột chưa chuyển sinh cộng ⌊0,5 × số lần trùng sinh⌋, cấp
        /// trên 99 bằng cấp 99, thưởng 10 điểm mỗi lần trùng sinh. Tổng mới thấp hơn điểm đang có (đã phân cộng chưa phân) thì tẩy lại một lần: trả
        /// hết điểm đã phân, điểm chưa phân bằng tổng mới; cao hơn thì cộng phần thiếu vào điểm chưa phân. Nga Mi đi kèm cũng vậy. Chạy một lần mỗi
        /// nhân vật (Chars.K_POT_C); gọi sau NmShape
        /// </summary>
        void ToPotTs()
        {
            var c = C;
            if (c.Mats[Chars.K_POT_C] < 1)
            {
                c.Mats[Chars.K_POT_C] = 1;
                double have = AttrSpent() + c.AttrPts, total = PotTotal();
                if (total < have - 1e-9) { c.Attr = Chars.EmptyAttr(); c.AttrPts = total; Log("Điểm tiềm năng đổi theo luật trùng sinh vô hạn: mỗi cấp thêm nửa điểm mỗi lần trùng sinh (làm tròn xuống), mỗi lần trùng sinh thưởng " + Js.Grp(Attrs.REBIRTH_PTS) + " điểm. Đã trả lại toàn bộ, có " + Js.Grp(total) + " điểm để phân lại.", "info"); }
                else if (total > have + 1e-9) { c.AttrPts += total - have; Log("Điểm tiềm năng đổi theo luật trùng sinh vô hạn: nhận thêm " + Js.Grp(total - have) + " điểm chưa phân.", "info"); }
            }
            var nm = c.NgaMi;
            if (nm != null && nm.Mats[Chars.K_POT_C] < 1)
            {
                nm.Mats[Chars.K_POT_C] = 1;
                double have = NmAttrSpent() + nm.AttrPts, total = Chars.TotalPotential(nm.Lvl, nm.Rebirth) + Attrs.RebirthPts(nm.Rebirth) + Chars.FreeStart(nm);
                if (total < have - 1e-9) { nm.Attr = Chars.EmptyAttr(); nm.AttrPts = total; } else if (total > have + 1e-9) nm.AttrPts += total - have;
            }
        }
        public double AttrSpent() { double n = 0; var c = C; foreach (var k in Attrs.ATTR_IDS) n += c.Attr[k]; return n; }
        /// <summary>Lý do chưa tẩy điểm tiềm năng miễn phí được; null là tẩy được. Dưới cấp Attrs.FREE_RESET_LVL thì tẩy được, không tính lúc Thử võ công</summary>
        public string ResetAttrsWhy()
        {
            if (Testing != null) return "Đang thử võ công, không tẩy điểm được.";
            if (C.Lvl >= Attrs.FREE_RESET_LVL) return "Từ cấp " + Js.Grp(Attrs.FREE_RESET_LVL) + " không còn tẩy điểm miễn phí.";
            return AttrSpent() > 0 ? null : "Chưa cộng điểm tiềm năng nào.";
        }
        /// <summary>
        /// Tẩy điểm tiềm năng miễn phí, không giới hạn số lần, khi dưới cấp Attrs.FREE_RESET_LVL (chủ dự án 24/12/2026; trước đó chỉ Tân Thủ,
        /// chốt 19/12/2026): mọi điểm đã cộng trở về số điểm chưa cộng, chỉ số tính lại. Không dùng RNG, không đổi cấu trúc save; auto không
        /// gọi lệnh này.
        /// </summary>
        public bool ResetAttrs()
        {
            if (ResetAttrsWhy() != null) return false;
            // Tẩy như ResetProperty: gốc về 1, lần đầu thì 15 điểm khởi đầu cũng thành điểm tự do
            var c = C; double n = AttrSpent() + Chars.SetGoc1(c); c.Attr = Chars.EmptyAttr(); c.AttrPts += n; Refresh();
            Log("Đã tẩy điểm tiềm năng, trả lại " + Js.Grp(n) + " điểm để cộng lại.", "good");
            return true;
        }
        public bool Learn(string id)
        {
            var c = C; var sd = Skills.SKILL[id]; if (sd == null) return false; double lv = c.Skills[id];
            if (Skills.IsNew(sd))
            {
                if (LearnWhy(id) != null) return false; var k = LearnCost(id);
                c.Xp -= k.Xp; c.Money -= k.Money; c.Skills[id] = lv + 1; Refresh(); if (!Tr(lv)) BarFill();
                // Học cấp 1 chiêu trấn phái: sư phụ cho 10 điểm sát khí (Game.SatKhi.cs)
                if (!Tr(lv) && Tr(sd.Sk)) SkLearnGift(sd);
                return true;
            }
            if (!Tr(c.SkillPts) || lv >= Skills.SKILL_MAX || c.Lvl < sd.Unlock + lv * 2 - (Tr(lv) ? 1 : 0) || !FameOk(sd)) return false;
            c.Skills[id] = lv + 1; c.SkillPts--; Refresh(); if (!Tr(lv)) BarFill(); return true;
        }
        /// <summary>Đủ danh vọng để học và lên cấp chiêu này chưa (Points.FameNeed); đang Thử võ công thì luôn đủ</summary>
        public bool FameOk(SkillDef sd) => Testing != null || C.Fame >= Points.FameNeed(sd);
        /// <summary>
        /// Lý do thiếu danh vọng của một chiêu (LearnWhy trả "fame"): "Cần 3.000 danh vọng, đang có 455."; null khi đủ. Danh vọng chỉ so, không
        /// trừ khi học (như canlearnskill của server); chiêu đã học trong save cũ giữ nguyên, chỉ lên cấp tiếp mới cần đủ
        /// </summary>
        public string FameWhy(SkillDef sd) => sd == null || FameOk(sd) ? null : "Cần " + Js.Grp(Points.FameNeed(sd)) + " danh vọng, đang có " + Js.Grp(Math.Floor(C.Fame)) + ".";
        /// <summary>Cộng danh vọng (chỉ tăng); qua bậc mới thì báo nhật ký</summary>
        void GainFame(double n)
        {
            if (!(n > 0)) return; var c = C; int t0 = Points.FameTier(c.Fame); c.Fame += n; int t1 = Points.FameTier(c.Fame);
            if (t1 > t0) Log("Danh vọng đạt bậc " + Points.FAME_TIERS[t1].Name + ".", "good");
            Rev++;
        }
        /// <summary>Cộng điểm sư môn: điểm tích lũy và điểm tiêu được cùng tăng; qua danh hiệu mới thì báo nhật ký</summary>
        void GainSumon(double n)
        {
            if (!(n > 0)) return; var c = C; var s = Sumon; string a = Points.SumonTitle(c.Sect, s.Pts); s.Pts += n; s.Spend += n; string b = Points.SumonTitle(c.Sect, s.Pts);
            if (b != null && b != a) Log("Sư môn phong danh hiệu " + b + ".", "good");
            // Lệnh bài sư môn theo điểm cống hiến (Game.HanhCuoc.cs)
            SumonCard();
            Rev++;
        }
        /// <summary>Cộng công trạng tích lũy (lôi đài, cây phe). Điểm tích lũy chiến trường (MeritSpend) chỉ có từ trận chiến trường như server</summary>
        void GainMerit(double n) { if (!(n > 0)) return; C.Merit += n; Rev++; }
        public bool CanLearn(string id)
        {
            var sd = Skills.SKILL[id]; if (sd == null) return false; if (Skills.IsNew(sd)) return LearnWhy(id) == null;
            var c = C; double lv = c.Skills[id]; return c.SkillPts > 0 && lv < Skills.SKILL_MAX && c.Lvl >= sd.Unlock + lv * 2 - (Tr(lv) ? 1 : 0) && FameOk(sd);
        }
        /// <summary>Kinh nghiệm và tiền để học hoặc lên cấp kế tiếp của chiêu kiểu mới (học là miễn phí)</summary>
        public (double Xp, double Money) LearnCost(string id)
        {
            var c = C; var sd = Skills.SKILL[id]; double k = c.Skills[id] + 1;
            return Economy.SkillUpCost(k, Skills.NeedLvl(sd, k), c.Lvl >= World.LEVEL_MAX);
        }
        /// <summary>Đã có các chiêu phải học trước (SkillDef.Req, theo script sư phụ JX2): đủ mọi chiêu, hoặc một trong số đó khi ReqAny</summary>
        public bool ReqOk(SkillDef sd)
        {
            if (sd.Req == null || sd.Req.Count == 0) return true;
            bool any = false, all = true;
            foreach (var kv in sd.Req) { bool ok = C.Skills[kv.Key] >= kv.Value; any |= ok; all &= ok; }
            return sd.ReqAny ? any : all;
        }
        /// <summary>
        /// Vì sao chưa học hoặc lên cấp được chiêu kiểu mới: null là được; 'book' | 'max' | 'luyen' (trấn phái cấp 6–10 luyện bằng số lần tung)
        /// | 'branch' | 'lvl' | 'req' | 'fame' (thiếu danh vọng: võ công cấp 55 cần 3.000, cấp 80 cần 10.000 ở thế giới JX2; câu đầy đủ ở FameWhy)
        /// | 'xp' | 'money'
        /// </summary>
        public string LearnWhy(string id)
        {
            var c = C; var sd = Skills.SKILL[id]; double lv = c.Skills[id];
            // Chiêu mật tịch: có theo số thành của cuốn đang mang, không học ở sư phụ (Game.SyncBookSkills)
            if (sd.Book) return "book";
            // Kỹ năng huyệt Kinh mạch: cấp bằng tầng huyệt, đả thông ở bảng Kinh mạch
            if (sd.Km) return "km";
            if (lv >= Skills.MaxLv(sd)) return "max";
            // Chiêu trấn phái cấp 6–10 lên bằng số lần tung, không học ở sư phụ (Game.SatKhi.cs, SatKhi.PRACTICE)
            if (Tr(sd.Sk) && lv >= SatKhi.PRACTICE_FROM && lv < SatKhi.PRACTICE_TO) return "luyen";
            // Chiêu trấn phái: từ cấp TranPhai.ULT_LEARN chỉ lên nhờ thành của sách trấn phái ở ô phụ (Game.TranBonus)
            if (TranPhai.IsTranSkill(id) && lv >= TranPhai.ULT_LEARN) return "tran";
            if (sd.Sect != c.Sect || sd.Branch != c.Branch) return "branch";
            if (c.Lvl < Skills.NeedLvl(sd, lv + 1)) return "lvl";
            if (lv == 0 && Testing == null && !ReqOk(sd)) return "req";
            if (!FameOk(sd)) return "fame";
            var k = LearnCost(id); if (c.Xp < k.Xp) return "xp"; if (c.Money < k.Money) return "money";
            return null;
        }

        public void Equip(Item it)
        {
            var c = C; int i = c.Bag.IndexOf(it); if (i < 0 || !Chars.CanEquip(c, it)) return;
            // Trang sức vào một trong hai ô trang sức (Items.EquipSlot)
            string s = Items.EquipSlot(c.Equip, it);
            c.Bag.RemoveAt(i); var old = c.Equip[s]; if (old != null) c.Bag.Add(old); c.Equip[s] = it;
            // Kim Xà khóa khi mặc (JX2); ngoại trang luôn khóa (docs/thiet-ke/thoi-trang.md mục 2); món mà bảng đồ server ghi khóa khi mặc (cột
            // giao dịch 4, 5: TrangBiBo.BindOnEquip)
            if (KimXa.Is(it) || ThoiTrang.Is(it) || TrangBiBo.BindOnEquip(Jx2Items.Get(it.T))) it.Bind = true;
            Refresh(); Player.Look = Chars.LookOf(c);
        }
        /// <summary>s: Slot</summary>
        public void Unequip(string s) { var c = C; var it = c.Equip[s]; if (it == null || Chars.BagFull(c)) return; c.Equip.Delete(s); c.Bag.Add(it); Refresh(); Player.Look = Chars.LookOf(c); }
        /** Sửa đầy độ bền ở thợ rèn */
        public bool Repair(Item it)
        {
            var c = C; double k = Items.RepairCost(it); if (!Near("smith") || !Tr(k) || c.Money < k) return false;
            bool broken = it.Dur <= 0; c.Money -= k; it.Dur = it.DurMax; if (broken) Refresh(); Rev++; return true;
        }
        public double RepairAll() { double n = 0; foreach (var it in C.Equip.Values()) if (it != null && Tr(Items.RepairCost(it)) && Repair(it)) n++; return n + FeedAll(); }
        /** Bán ở mọi nơi (chủ dự án 23/12/2026: bán hàng loạt ngay trong Túi đồ); bot vẫn chỉ bán khi tới chỗ thương nhân. Ngoại trang không bán được (thoi-trang.md mục 2) */
        public bool Sell(Item it) { int i = C.Bag.IndexOf(it); if (i < 0 || ThoiTrang.Is(it) || BatQuai.InSuit(it)) return false; C.Bag.RemoveAt(i); C.Money += Items.SellPrice(it); Rev++; return true; }
        /** Phân giải làm được ở mọi nơi để bot không phải chạy về quá nhiều */
        public bool Dismantle(Item it) { int i = C.Bag.IndexOf(it); if (i < 0 || !Items.CanDismantle(it)) return false; C.Bag.RemoveAt(i); C.Iron += Items.IronYield(it); NdAdd(NangDong.PHAN_GIAI); Rev++; return true; }
        /// <summary>
        /// 'ok' | 'fail' | 'no'. Luật VNG (docs/thiet-ke/gia-cho-cuong-hoa.md): thất bại từ +1 tới +15 thì món về +0, hay về +7, +10 nếu đã định
        /// hồn (Items.FailTo, lệnh Soul); safe: cường hóa an toàn bằng Cường Hóa Quyển của cấp đích +12..+15 (Game.ChiaVang.cs), mỗi lần thử tốn
        /// 1 quyển, thất bại giữ nguyên cấp (EnhanceItem(3) của JX2). +16..+20 chỉ nón, áo, quần, vũ khí: thất bại giữ cấp và cộng 1 điểm, đủ
        /// điểm (Items.ENH_PITY) thì lần kế chắc chắn thành công. Lý do của 'no' ở EnhanceWhy (trang sức: "Trang sức không cường hóa được.")
        /// </summary>
        public string Enhance(Item it, bool safe = false)
        {
            // Kim Xà cường hóa bằng bảng riêng ở vòng sau (docs/thiet-ke/kim-xa.md mục 5); Văn Sức cường hóa ở Lưu Thi Anh (van-suc.md mục 4); món đã
            // hợp bộ Bát Quái không cường hóa được tới khi tách (LOC_G_UI_DEPOSE_PUTIN_BAGUA_ERR2); trang sức không cường hóa được (chủ dự án chốt
            // 29/12/2026, Items.IsJewel). Mọi điều kiện ở Game.CuongHoa.cs (EnhanceWhy)
            var c = C; if (EnhanceWhy(it, safe) != null) return "no"; var e = Items.EnhanceCost(it);
            c.Money -= e.Money; c.Iron -= e.Iron; if (safe) TakeGoods(SafeQuyen(it), 1);
            double from = it.Plus, target = it.Plus + 1; bool hi = from >= Items.PLUS_HI;
            // +16..+20: đủ điểm thất bại thì chắc chắn thành công, không gieo
            bool ok = hi && EnhPts(it) >= Items.PityMax(from) || Rng.Chance(e.Rate);
            if (ok) { it.Plus++; EnhPtsSet(it, 0); }
            else if (hi) EnhPtsSet(it, EnhPts(it) + 1);
            else if (!safe) it.Plus = Items.FailTo(it, from);
            if (!ok) DhEnhFail();
            Emit(new EnhanceEvent { Ok = ok, Plus = it.Plus });
            string tail = it.Plus == from ? "vẫn giữ +" + Js.Grp(it.Plus) + (hi ? $", điểm cường hóa {Js.Grp(EnhPts(it))}/{Js.Grp(Items.PityMax(from))}" : "") : "rớt về +" + Js.Grp(it.Plus);
            Log(ok ? Items.ItemName(it) + " lên +" + Js.Grp(it.Plus) + "." : (safe ? "Cường hóa an toàn " : "Cường hóa ") + Items.ItemName(it) + " lên +" + Js.Grp(target) + " thất bại, " + tail + ".", ok ? "good" : "bad");
            if (GhOn) GhReact(ok ? "enh_ok" : "enh_fail", Items.ItemName(it), ok ? it.Plus : target, it.Plus);
            Refresh(); return ok ? "ok" : "fail";
        }
        /** Mua n bình dòng k cấp t + 1 ở Dược sư (Cửu Chuyển không bán); trả về số bình mua được. Dòng, cấp chưa có trong hành trang cần một ô trống */
        public double BuyPot(string k, double n, int t)
        {
            var c = C; var d = Economy.Pot(k, t); if (d == null || !(d.Price > 0) || !Near("doctor")) return 0; n = Math.Min(Math.Min(n, Math.Floor(c.Money / d.Price)), 999); if (n <= 0) return 0;
            var row = Chars.PotRowOf(c, k); if (!(row[t] > 0) && Chars.BagFull(c)) return 0;
            c.Money -= n * d.Price; row[t] += n; Rev++; return n;
        }
        /// <summary>Vì sao chưa bán được n bình dòng k cấp t + 1 cho tiệm; null là bán được. Bình không bán ở Dược sư (Cửu Chuyển) thì không bán</summary>
        public string SellPotWhy(string k, double n, int t)
        {
            var d = Economy.Pot(k, t); if (d == null || !(Economy.PotSellPrice(k, t) > 0)) return "Thuốc này không bán cho tiệm.";
            if (!(n >= 1) || n != Math.Floor(n)) return "Số lượng không hợp lệ.";
            if (Chars.PotRowOf(C, k)[t] < n) return "Không đủ " + d.Name + " để bán.";
            return null;
        }
        /// <summary>
        /// Bán n bình dòng k cấp t + 1 trong hành trang cho tiệm (chủ dự án chốt 31/12/2026): Economy.PotSellPrice mỗi bình, bán được ở mọi nơi như
        /// trang bị (Sell) và món hàng (SellGoods); trả số tiền nhận được, không bán được thì 0
        /// </summary>
        public double SellPot(string k, double n, int t)
        {
            if (SellPotWhy(k, n, t) != null) return 0;
            var row = Chars.PotRowOf(C, k); row[t] -= n; double v = n * Economy.PotSellPrice(k, t); C.Money += v;
            Log("Bán " + Js.Grp(n) + " " + Economy.Pot(k, t).Name + ", được " + Economy.Money(v) + ".", "good");
            Rev++; return v;
        }

        /* ---------------- Lấy đồ để thử giao diện (nút "Lấy đồ" ở Túi đồ) ---------------- */
        /// <summary>
        /// Cho vào túi mỗi món lớp nền đã có tranh một chiếc (phẩm chất xoay vòng để thấy đủ màu) và 5 bình mỗi loại thuốc có tranh.
        /// Chỉ để thử giao diện, bot và sim không gọi. RNG riêng theo c.NextId để không lệch chuỗi ngẫu nhiên của chiến đấu.
        /// Chỉ lấy khóa mặc được (loại vũ khí hoặc ô có trong Items.SLOTS, kể cả quần) và mỗi dòng dùng chung
        /// một lần. Từ khi đủ tranh 7 bậc thì số món nhiều hơn sức chứa của túi, nên lệnh dừng khi túi đầy; muốn soi bậc cao thì
        /// dùng TestKitTiers. Trả số món đã cho.
        /// </summary>
        public int TestKit()
        {
            var c = C; var rng = new Rng((int)(c.NextId * 7919 + 17)); int n = 0, q = 0; var seen = new HashSet<ItemLook>();
            foreach (var kv in ItemLooks.BASE_LOOKS)
            {
                if (string.IsNullOrEmpty(kv.Value?.Art)) continue;
                // Khóa dạng t<bậc>_<loại vũ khí hoặc ô>; bậc n ứng với cấp (n − 1) × 10, thấp nhất cấp 1
                var key = kv.Key; int us = key.IndexOf('_');
                double tier = double.Parse(key.Substring(1, us - 1), System.Globalization.CultureInfo.InvariantCulture);
                string rest = key.Substring(us + 1);
                bool weapon = Equipment.WEAPON_TYPES.Has(rest);
                if (!weapon && Array.IndexOf(Items.SLOTS, rest) < 0) continue;
                if (!seen.Add(kv.Value)) continue;
                if (Chars.BagFull(c)) { Log("Túi đầy, không nhận thêm được đồ thử.", "bad"); break; }
                c.Bag.Add(TestItem(rng, tier, rest, q % 5)); n++; q++;
            }
            foreach (var kv in Economy.POTS)
                for (int t = 0; t < kv.Value.Length; t++)
                    if (!string.IsNullOrEmpty(kv.Value[t].Art)) Chars.PotRowOf(c, kv.Key)[t] += 5;
            Log("Nhận đồ thử: " + Js.Grp(n) + " món đã có tranh, mỗi loại thuốc có tranh 5 bình.", "good");
            Rev++; return n;
        }

        /// <summary>Một món thử của bậc tranh `tier` (1 đến 7): `kind` là loại vũ khí hoặc ô. Chỉ các lệnh thử gọi, với RNG riêng của chúng.</summary>
        Item TestItem(Rng rng, double tier, string kind, double q)
        {
            var c = C; bool weapon = Equipment.WEAPON_TYPES.Has(kind);
            return NewItem(rng, c.NextId++, c.Sect, Math.Max(1, (tier - 1) * 10), q, weapon ? "weapon" : kind, null, weapon ? kind : null);
        }

        /// <summary>Loại vũ khí lấy làm mẫu cho từng bậc tranh trong các lệnh thử, để mỗi bậc thấy một loại khác nhau</summary>
        static readonly string[] TEST_WEAPON = { "short_staff", "saber", "sword", "bow", "staff", "crossbow", "claw" };
        static readonly string[] TEST_SLOTS = { "helm", "armor", "pants", "boots", "pendant", "ring" };

        /// <summary>
        /// Lệnh thử, chỉ để chụp ảnh soi tranh (DevShot `-lk-kit 3,7`): cho vào túi một vũ khí, nón, áo, quần, giày, ngọc bội, nhẫn của
        /// từng bậc tranh trong `tiers` (1 đến 7), phẩm chất xoay vòng. Bot, sim và giao diện phát hành không gọi; RNG riêng như TestKit.
        /// Trả số món đã cho.
        /// </summary>
        public int TestKitTiers(params int[] tiers)
        {
            var c = C; var rng = new Rng((int)(c.NextId * 7919 + 29)); int n = 0, q = 0;
            foreach (int t in tiers)
            {
                if (t < 1 || t > 7) continue;
                for (int i = 0; i <= TEST_SLOTS.Length; i++)
                {
                    if (Chars.BagFull(c)) { Log("Túi đầy, không nhận thêm được đồ thử.", "bad"); Rev++; return n; }
                    c.Bag.Add(TestItem(rng, t, i == 0 ? (t >= 2 ? BranchWeapon : null) ?? TEST_WEAPON[t - 1] : TEST_SLOTS[i - 1], q % 5)); n++; q++;
                }
            }
            Log("Nhận đồ thử: " + Js.Grp(n) + " món.", "good");
            Rev++; return n;
        }

        /// <summary>
        /// Lệnh thử, chỉ để chụp ảnh soi hình đồ rơi (DevShot `-lk-drops`): rải quanh người chơi một loạt đồ rơi đủ năm phẩm chất,
        /// có vũ khí và áo của bậc tranh 3 và 7, tiền, linh thạch khóa, linh thạch, thuốc, tinh thiết, Lõi Luân Hồi. Đồ nằm ngoài tầm
        /// tự nhặt (0,75 ô) và tồn tại 10 phút. Bot, sim và giao diện phát hành không gọi; RNG riêng, không đụng RNG của chiến đấu.
        /// Trả số món đã rải.
        /// </summary>
        public int TestDrops()
        {
            var c = C; var p = Player; var rng = new Rng((int)(c.NextId * 7919 + 43)); var list = new List<Drop>();
            void item(double tier, string kind, double q) => list.Add(new Drop { Item = TestItem(rng, tier, kind, q) });
            item(3, "sword", 0); item(3, "armor", 1); item(7, "saber", 2); item(7, "armor", 3); item(7, "helm", 4);
            item(3, "boots", 3); item(3, "pendant", 2); item(7, "ring", 4); item(5, "claw", 1); item(1, "short_staff", 0); item(3, "pants", 1); item(7, "pants", 3);
            list.Add(new Drop { Money = 1234 }); list.Add(new Drop { LsK = 3 }); list.Add(new Drop { LsT = 2 });
            list.Add(new Drop { HpPot = 1, PotT = 0 }); list.Add(new Drop { MpPot = 1, PotT = 3 }); list.Add(new Drop { Iron = 5 }); list.Add(new Drop { Mat = "loiLuanHoi" });
            // Xếp hai hàng ngang trên màn hình, một hàng phía sau và một hàng phía trước người chơi (màn hình: ngang theo x − y, dọc theo x + y)
            int per = (list.Count + 1) / 2;
            for (int i = 0; i < list.Count; i++)
            {
                int row = i / per, col = i % per, cnt = row == 0 ? per : list.Count - per;
                double h = (col - (cnt - 1) / 2.0) * 0.8, v = row == 0 ? -1.5 : 1.5;
                var at = PathFind.NearestFree(Map, new Pt(p.X + v + h, p.Y + v - h));
                var d = list[i]; d.Id = nid++; d.X = at?.X ?? p.X + v + h; d.Y = at?.Y ?? p.Y + v - h; d.T = 600; Drops.Add(d);
            }
            Rev++; return list.Count;
        }

        /// <summary>
        /// Chỉ để thử (nút ở Cài đặt, chủ dự án yêu cầu 20/12/2026): đưa nhân vật lên ít nhất cấp TEST_LVL qua đường lên cấp thường
        /// (đủ điểm tiềm năng, điểm võ công của từng cấp), cho đủ danh vọng học mọi chiêu kể cả chiêu cuối, và đưa mọi chiêu của phái,
        /// nhánh hiện tại lên cấp cao nhất. Khác Thử võ công ở chỗ
        /// thay đổi này là thật và được lưu. Auto, sim không gọi. Đang thử võ công, đang trong trận lôi đài hoặc trọng thương thì không làm.
        /// </summary>
        public const double TEST_LVL = 60;
        /// <summary>Phẩm chất của bộ đồ nút thử mặc cho nhân vật (3 là Cực phẩm)</summary>
        public const double TEST_GEAR_Q = 3;
        /// <summary>
        /// Như TestBoost nhưng vào thẳng một phái và nhánh trước (không cần gặp Sứ giả, không cần làm nhiệm vụ; đang ở phái khác thì đổi
        /// sang phái này), rồi cộng hết tiềm năng vào tiềm năng chính của phái và mặc một bộ đồ cùng cấp phẩm TEST_GEAR_Q (vũ khí đúng loại của phái), để vào
        /// lôi đài thử ngay.
        /// </summary>
        public bool TestBoost(string sect, string branch = null)
        {
            var c = C; if (Testing != null || Duel != null || Dead || sect == null || sect == "tanthu" || Skills.SECTS[sect] == null) return false;
            var bs = Skills.BranchesOf(sect); if (bs.Count > 0 && branch != null && Skills.Branch(sect, branch) == null) return false;
            if (!TestBoost()) return false;
            if (c.Sect != sect || (bs.Count > 0 && c.Branch != (branch ?? bs[0].Id))) { if (!JoinSect(sect, branch, true)) return false; }
            TestBoost();
            // Tiềm năng: tẩy rồi chia theo tiềm năng chính và phụ của nhánh như auto (Skills.AttrSplit)
            c.Attr = Chars.EmptyAttr(); Chars.SetGoc1(c); c.AttrPts = PotTotal();
            foreach (var kv in Skills.AttrSplit(c.Attr, c.Sect, c.Branch, c.AttrPts, c.Rebirth, 1)) AddAttr(kv.Key, kv.Value);
            // Đồ: mỗi ô một món cùng cấp, phẩm TEST_GEAR_Q; vũ khí đúng loại của phái, nhánh (kiếm cho Võ Đang Đạo Gia…). RNG riêng để
            // không lệch chuỗi ngẫu nhiên chiến đấu. Món đang mặc về túi nếu còn chỗ, không thì bị thay
            var grng = new Rng(0x7e57 + c.NextId); var wts = Chars.WeaponTypesOf(c);
            foreach (var sl in Items.SLOTS)
            {
                var it = NewItem(grng, c.NextId++, c.Sect, c.Lvl, TEST_GEAR_Q, sl, null, sl == "weapon" && wts.Count > 0 ? wts[0] : null);
                var old = c.Equip[sl]; if (old != null && !Chars.BagFull(c)) c.Bag.Add(old);
                c.Equip[sl] = it;
            }
            Player.Look = Chars.LookOf(c);
            Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax; Rev++; return true;
        }
        public bool TestBoost()
        {
            var c = C; if (Testing != null || Duel != null || Dead) return false;
            double mul = XpMul; SetXpMul(1);
            for (int i = 0; i < 200 && c.Lvl < TEST_LVL; i++) GainXp(World.XpNeed(c.Lvl, c.Rebirth) - c.Xp);
            SetXpMul(mul);
            if (c.Fame < Points.FAME_ULT) GainFame(Points.FAME_ULT - c.Fame);
            // Mọi chiêu của phái và nhánh hiện tại lên cấp cao nhất, xếp vào bộ chiêu
            foreach (var s in MySkills) c.Skills[s.Id] = Skills.MaxLv(s);
            // Chiêu trấn phái lên thẳng cấp cao nhất không qua sư phụ: nhận 10 điểm sát khí như quà học cấp 1 (Game.SatKhi.cs)
            SkInit();
            BarFill();
            Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax;
            Log("Thử: nhân vật ở cấp " + Js.Grp(c.Lvl) + ", danh vọng " + Js.Grp(c.Fame) + ", mọi chiêu ở cấp cao nhất.", "good"); Rev++; return true;
        }

        /* ---------------- Thử võ công (mở từ Cài đặt, không lưu) ---------------- */
        /** Bản chụp nhân vật lúc bắt đầu thử; null khi không thử. App không ghi save khi đang thử */
        // Bản web giữ chuỗi JSON.stringify(c); ở đây giữ bản sao sâu (Json.DeepClone), cùng ý nghĩa
        public Char Testing = null;
        /// <summary>
        /// Thử mọi chiêu của một phái (và nhánh, nếu phái có nhánh; bỏ trống là nhánh đầu): cấp ít nhất 60, mọi chiêu ở cấp tối đa,
        /// không tốn nội lực, không hồi chiêu; gọi hình nhân nếu chưa có
        /// </summary>
        public void StartTest(string sect, string branch = null)
        {
            var c = C; if (Dead) return;
            var bs = Skills.BranchesOf(sect); branch = bs.Count == 0 ? "" : Skills.Branch(sect, branch) != null ? branch : bs[0].Id;
            if (Testing == null) Testing = global::LacKiem.Save.Json.DeepClone(c);
            c.Sect = sect; c.Branch = branch; c.Lvl = Math.Max(Testing.Lvl, 60);
            var sk = new JsMap<double>(); foreach (var s in Skills.Of(sect, branch)) sk[s.Id] = Skills.MaxLv(s); c.Skills = sk; c.Hotbar = Chars.NewHotbar();
            // Vũ khí đúng loại của nhánh đang thử (chủ dự án 19/12/2026): đang cầm sai loại hoặc tay không thì cầm tạm một món phẩm Tốt
            // cùng cấp; món cũ nằm trong bản chụp, thoát thử là trả lại. RNG riêng để không làm lệch chuỗi ngẫu nhiên của chiến đấu
            var wts = Chars.WeaponTypesOf(c); var cur = c.Equip["weapon"]; bool fit = false;
            if (cur != null) for (int i = 0; i < wts.Count; i++) if (wts[i] == cur.WeaponType) { fit = true; break; }
            // Vũ khí đúng loại nhưng của hệ phái khác (hay lệch giới tính) mất hiệu lực khi thử nhánh này (Chars.InactiveWhy): cũng cầm tạm món mới
            if (fit && !Chars.IsActive(c, cur)) fit = false;
            if (wts.Count > 0 && !fit) c.Equip["weapon"] = NewItem(new Rng(0x7e57), c.NextId++, sect, c.Lvl, 2, "weapon", null, wts[0]);
            // Thử nhánh có chiêu chỉ đánh khi cưỡi (Dương Gia): nhận tạm ngựa thưởng của phái và lên ngựa; thoát thử là trả lại như cũ
            GrantMounts(false); if (HorseSkills) RideNow(); else ForceDismount();
            Cds = new JsMap<double>(); Order = null; Queued = null; Player.Look = Chars.LookOf(c); Refresh(); Player.Hp = Player.St.HpMax; Player.Mp = Player.St.MpMax;
            if (!Mobs.Exists(m => m.Def?.Id == "honhan" && m.Hp > 0)) CallDummies();
            BarFill();
            var bn = Skills.Branch(sect, branch)?.Name;
            Log("Thử võ công " + Skills.SECTS[sect].Name + (bn != null ? " " + bn : "") + ": mọi chiêu ở cấp tối đa, không tốn nội lực, không hồi chiêu. Không lưu gì.", "good");
            Emit(new SectEvent { Id = sect }); Rev++;
        }
        /** Bảy hình nhân trước mặt: một ở giữa, sáu xếp vòng quanh, để chiêu đánh lan trúng nhiều con */
        public void CallDummies()
        {
            if (Testing == null) return; var p = Player; double cx = p.X + JsMath.Cos(p.Dir) * 4, cy = p.Y + JsMath.Sin(p.Dir) * 4;
            for (int i = 0; i < 7; i++)
            {
                double a = ((double)i / 6) * Math.PI * 2, r = i != 0 ? 1.8 : 0; var q = PathFind.NearestFree(Map, new Pt(cx + JsMath.Cos(a) * r, cy + JsMath.Sin(a) * r)); if (q == null) continue;
                MkMob(World.MOBS["honhan"], C.Lvl, q.X, q.Y, false);
            }
            Rev++;
        }
        /** Thoát thử: nhân vật trở lại đúng như lúc bắt đầu, về chỗ cũ */
        public void EndTest()
        {
            if (Testing == null) return; var c0 = Testing; var c = C; Testing = null;
            // for (const k of Object.keys(c)) delete c[k]; Object.assign(c, c0): chép mọi trường của bản chụp vào chính đối tượng c
            AssignAll(c, c0);
            Cds = new JsMap<double>(); Enter(c0.Map, new Pt(c0.X, c0.Y)); Refresh();
            Log("Thoát thử võ công, nhân vật trở lại như cũ.", "info"); Emit(new SectEvent { Id = c0.Sect }); Rev++;
        }
        static void AssignAll(Char dst, Char src)
        {
            var t = typeof(Char);
            foreach (var f in t.GetFields(BindingFlags.Public | BindingFlags.Instance)) if (!f.IsInitOnly) f.SetValue(dst, f.GetValue(src));
            foreach (var pr in t.GetProperties(BindingFlags.Public | BindingFlags.Instance)) if (pr.CanRead && pr.CanWrite && pr.GetIndexParameters().Length == 0) pr.SetValue(dst, pr.GetValue(src));
        }
    }
}
