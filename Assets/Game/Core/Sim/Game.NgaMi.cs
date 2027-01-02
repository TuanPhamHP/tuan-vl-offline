// Nga Mi buff (chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md): nhân vật Nga Mi Phật gia đi kèm nhân vật chính, lưu ở Char.NgaMi,
// không hiện thân. Nó nhận đúng số kinh nghiệm nhân vật chính nhận từ mọi nguồn (chốt 31/12/2026), nâng chiêu bằng kinh nghiệm của nó và tiền
// của nhân vật chính, mặc đồ lấy từ Túi đồ nhân vật chính, đồ mua ở cửa hàng sư môn Nga Mi Phật gia của Sứ giả môn phái; nút Nga Mi Phật gia
// đặt các chiêu tăng sức đã học lên nhân vật chính, hiệu quả và thời gian tính theo đồ, tiềm năng, cấp chiêu của Nga Mi. Bảng số ở Data/NgaMi.cs.
using System;
using System.Collections.Generic;
using LacKiem.Bot;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>RNG riêng của Nga Mi (món rơi gieo theo Nga Mi, kiếm nhập môn), để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        readonly Rng nmRng;
        /// <summary>Chỉ số của Nga Mi tính bằng CalcStats, dựng lại khi nmDirty (đổi đồ, tiềm năng, chiêu, cấp, danh vọng của nhân vật chính)</summary>
        Stats nmSt; bool nmDirty = true; double nmFame = -1, nmSumon = -1, nmMerit = -1; string nmSide;

        /// <summary>Nhân vật Nga Mi; null là chưa tạo</summary>
        public Char NmChar => C.NgaMi;
        /// <summary>Tạo được Nga Mi chưa: nhân vật chính đã bái sư (không còn là Tân Thủ) và chưa có Nga Mi</summary>
        public bool NmCanCreate => C.NgaMi == null && C.Sect != "tanthu" && Testing == null;
        /// <summary>Tab Nga Mi, nút buff hiện khi nhân vật chính đã bái sư (chưa có Nga Mi thì bấm để đặt tên)</summary>
        public bool NmShown => C.Sect != "tanthu" && Testing == null;

        /// <summary>Lý do chưa tạo được Nga Mi với tên này (gộp khoảng trắng); null là tạo được</summary>
        public string NmCreateWhy(string name)
        {
            if (C.NgaMi != null) return "Đã có Nga Mi.";
            if (Testing != null) return "Đang thử võ công.";
            if (C.Sect == "tanthu") return "Cần bái sư trước.";
            string n = NmName(name);
            if (n.Length < NgaMi.NAME_MIN || n.Length > NgaMi.NAME_MAX) return "Tên cần từ " + NgaMi.NAME_MIN + " tới " + NgaMi.NAME_MAX + " ký tự.";
            if (string.Equals(n, C.Name?.Trim(), StringComparison.OrdinalIgnoreCase)) return "Tên Nga Mi không được trùng tên nhân vật chính.";
            return null;
        }
        static string NmName(string name) => string.Join(" ", (name ?? "").Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries));

        /// <summary>
        /// Tạo Nga Mi: cấp NgaMi.START_LVL, nữ, Phật gia, như vừa bái sư (gốc năm tiềm năng về 1, 15 điểm khởi đầu thành điểm tự do, mọi điểm
        /// chưa cộng), đòn thường cấp 1, kiếm nhập môn sư phụ trao đang cầm. Không mất phí. Trả lý do khi không tạo được, null là xong
        /// </summary>
        public string NmCreate(string name)
        {
            var why = NmCreateWhy(name); if (why != null) return why;
            var nm = Chars.NewChar(NmName(name), new NewLook { Gender = NgaMi.GENDER }, BotConfig.DefaultBot(), C.Epoch);
            nm.Sect = NgaMi.SECT; nm.Branch = NgaMi.BRANCH; nm.Lvl = NgaMi.START_LVL; nm.Xp = 0; nm.Money = 0;
            nm.Skills = new JsMap<double> { [Skills.Basic(NgaMi.SECT, NgaMi.BRANCH).Id] = 1 };
            // Nga Mi không có túi, rương, bình riêng: đồ lấy từ Túi đồ nhân vật chính, nên bỏ bình khởi đầu cho save gọn
            nm.Pots = Chars.PotMap(); nm.BoxPots = Chars.PotMap();
            nm.Mats[Chars.K_POT_JX2] = 1; nm.Mats[Chars.K_POT_B] = 1; nm.Mats[Chars.K_POT_C] = 1;
            nm.Attr = Chars.EmptyAttr(); Chars.SetGoc1(nm); nm.AttrPts = Chars.TotalPotential(nm.Lvl, 0) + Chars.FreeStart(nm);
            // Kiếm nhập môn như GiveSectWeapon: cùng cấp, phẩm NgaMi.WEAPON_Q, loại vũ khí của nhánh; id món theo dãy id của nhân vật chính để
            // món tháo về Túi đồ không trùng id
            var wt = Skills.Branch(NgaMi.SECT, NgaMi.BRANCH)?.WeaponTypes; string wtype = wt != null && wt.Count > 0 ? wt[0] : null;
            var it = Items.MakeItem(nmRng, C.NextId++, NgaMi.SECT, nm.Lvl, NgaMi.WEAPON_Q, "weapon", null, wtype);
            Items.ApplyJx2(it, NgaMi.GENDER, NgaMi.BRANCH, true);
            nm.Equip["weapon"] = it;
            C.NgaMi = nm; nmDirty = true; Rev++;
            Log("Nga Mi " + nm.Name + " bái sư Nga Mi, theo nhánh Phật Gia, cấp " + Js.Grp(nm.Lvl) + ". Sư phụ trao " + Items.ItemName(it) + ".", "good");
            return null;
        }

        /// <summary>
        /// Nạp save: Nga Mi thiếu trường (save sửa tay, bản dở) thì bù như nhân vật mới, để CalcStats, LookOf, EquipWhy chạy được; đồ không thuộc
        /// chín ô của Nga Mi (thú cưỡi, Văn Sức, ngoại trang) trả về Túi đồ nhân vật chính, đầy thì vẫn giữ trên Nga Mi
        /// </summary>
        void NmShape()
        {
            var nm = C.NgaMi; if (nm == null) return;
            if (nm.Attr == null) nm.Attr = Chars.EmptyAttr(); foreach (var k in Attrs.ATTR_IDS) if (!nm.Attr.Has(k)) nm.Attr[k] = 0;
            if (nm.Skills == null) nm.Skills = new JsMap<double>();
            if (nm.Equip == null) nm.Equip = new JsMap<Item>();
            if (nm.Mats == null) nm.Mats = new JsMap<double>();
            nm.Bag = new List<Item>(); nm.NgaMi = null;
            if (nm.Pots == null) nm.Pots = Chars.PotMap();
            if (nm.Stat == null) nm.Stat = new CharStat();
            if (nm.Daily == null) nm.Daily = new Daily();
            if (nm.Hotbar == null) nm.Hotbar = Chars.NewHotbar();
            if (string.IsNullOrEmpty(nm.HairColor)) nm.HairColor = Chars.HAIR_COLORS[0];
            if (nm.Pearls == null) nm.Pearls = new JsMap<Item>(); if (nm.PearlBag == null) nm.PearlBag = new List<Item>();
            if (nm.Box == null) nm.Box = new List<Item>(); if (nm.BoxMats == null) nm.BoxMats = new JsMap<double>();
            if (nm.Books == null) nm.Books = new List<Book>(); if (nm.Mounts == null) nm.Mounts = new List<string>();
            // Nga Mi không có thú cưỡi (chín ô không có ô thú cưỡi)
            nm.Mount = ""; nm.Riding = false;
            if (string.IsNullOrWhiteSpace(nm.Name)) nm.Name = "Nga Mi";
            nm.Sect = NgaMi.SECT; nm.Branch = NgaMi.BRANCH; nm.Gender = NgaMi.GENDER;
            foreach (var k in nm.Equip.Keys())
            {
                var it = nm.Equip[k]; if (it == null) { nm.Equip.Delete(k); continue; }
                if (Array.IndexOf(NgaMi.SLOTS, k) >= 0 || Chars.BagFull(C)) continue;
                nm.Equip.Delete(k); C.Bag.Add(it);
            }
            nmDirty = true;
        }

        /// <summary>
        /// Danh vọng, điểm sư môn, công trạng, phe của Nga Mi là của nhân vật chính (chủ dự án chốt 30/12/2026: thừa hưởng toàn bộ danh vọng):
        /// chép sang trước mỗi lần xét điều kiện mặc đồ, học chiêu, chỉ số. Đổi thì tính lại chỉ số
        /// </summary>
        void NmSync()
        {
            var nm = C.NgaMi; if (nm == null) return;
            double sp = C.Sumon?.Pts ?? 0;
            if (nmFame == C.Fame && nmSumon == sp && nmMerit == C.Merit && nmSide == C.Side) return;
            nm.Fame = nmFame = C.Fame; nm.Merit = nmMerit = C.Merit; nm.MeritSpend = C.MeritSpend; nm.Side = nmSide = C.Side; nmSumon = sp;
            nm.Sumon = C.Sumon == null ? Chars.NewSumon() : new SectWork { Pts = sp, Spend = C.Sumon.Spend, Task = Chars.NewSectTask() };
            nmDirty = true;
        }

        /// <summary>Chỉ số của Nga Mi (CalcStats với đồ, tiềm năng, chiêu của nó); null khi chưa có Nga Mi. Không cấp phát khi không đổi</summary>
        public Stats NmStats()
        {
            var nm = C.NgaMi; if (nm == null) return null;
            NmSync();
            if (nmDirty || nmSt == null) { nmSt = Chars.CalcStats(nm); nmDirty = false; }
            return nmSt;
        }
        /// <summary>Lực chiến của Nga Mi như của nhân vật chính (Chars.CharPower)</summary>
        public double NmPower() { var nm = C.NgaMi; if (nm == null) return 0; NmSync(); return Chars.CharPower(nm); }

        /* ---------- Kinh nghiệm, cấp ---------- */

        /// <summary>
        /// Nhân vật chính vừa nhận v kinh nghiệm (GainXp, sau mọi hệ số của nhân vật chính): Nga Mi nhận đúng số đó, từ mọi nguồn (hạ quái, nhiệm
        /// vụ, phó bản, vật phẩm, sự kiện, chạy bù; chủ dự án chốt 31/12/2026, thay cách tính như tự hạ quái của 30/12). Nhân vật chính không bị
        /// chia phần; đang thử võ công thì không cộng
        /// </summary>
        void NmShare(double v) { if (C.NgaMi != null && Testing == null) NmGainXp(v); }
        /// <summary>Trần cấp của Nga Mi: không vượt cấp nhân vật chính (chủ dự án chốt 30/12/2026), không quá World.LEVEL_MAX</summary>
        double NmCap() => Math.Min(World.LEVEL_MAX, C.Lvl);
        /// <summary>
        /// Cộng kinh nghiệm cho Nga Mi rồi lên cấp như người chơi (điểm tiềm năng theo bảng cấp JX2). Đã bằng cấp nhân vật chính thì kinh nghiệm
        /// tích tới đầy thanh cấp hiện tại rồi dừng (vẫn dùng nâng chiêu được); nhân vật chính lên cấp thì Nga Mi đầy thanh lên theo (NmCatchUp).
        /// Nguồn trong game chỉ là kinh nghiệm của nhân vật chính (NmShare); để công khai cho test như TestBoost, giao diện và auto không gọi
        /// </summary>
        public void NmGainXp(double v)
        {
            var nm = C.NgaMi; if (nm == null || !(v > 0)) return;
            if (nm.Lvl >= World.LEVEL_MAX) { nm.Xp = 0; return; }
            nm.Xp += v; NmLevelUp();
        }
        void NmLevelUp()
        {
            var nm = C.NgaMi; if (nm == null) return; double cap = NmCap(); bool up = false;
            while (nm.Lvl < cap && nm.Xp >= World.XpNeed(nm.Lvl, nm.Rebirth))
            {
                nm.Xp -= World.XpNeed(nm.Lvl, nm.Rebirth); nm.Lvl++; nm.AttrPts += Attrs.PotAt(nm.Lvl, nm.Rebirth); up = true;
                Log("Nga Mi " + nm.Name + " thăng cấp " + Js.Grp(nm.Lvl) + ".", "good");
                foreach (var s in Skills.Of(NgaMi.SECT, NgaMi.BRANCH)) if (s.Unlock == nm.Lvl) Log("Nga Mi " + nm.Name + " có thể học " + s.Name + ".", "good");
            }
            if (nm.Lvl >= World.LEVEL_MAX) nm.Xp = 0;
            else if (nm.Lvl >= cap) nm.Xp = Math.Min(nm.Xp, World.XpNeed(nm.Lvl, nm.Rebirth));
            if (up) { nmDirty = true; Rev++; }
        }
        /// <summary>Nhân vật chính vừa lên cấp: Nga Mi đã đầy thanh ở trần cấp thì lên theo</summary>
        void NmCatchUp() { if (C.NgaMi != null) NmLevelUp(); }

        /* ---------- Tiềm năng ---------- */

        /// <summary>Còn cộng được bao nhiêu điểm vào tiềm năng k của Nga Mi (trần theo trùng sinh, trừ gốc khởi đầu), như AllocRoom</summary>
        public double NmAllocRoom(string k)
        {
            var nm = C.NgaMi; if (nm == null) return 0; int j = Array.IndexOf(Jx2Combat.ATTR5, k);
            return Attrs.AllocCap(nm.Rebirth) - (j >= 0 ? Chars.StartOf(nm, j) : 0) - nm.Attr[k];
        }
        /// <summary>Cộng n điểm tiềm năng chưa phân của Nga Mi vào k (Attrs.Allocatable), như AddAttr</summary>
        public void NmAddAttr(string k, double n = 1)
        {
            var nm = C.NgaMi; if (nm == null || !Attrs.Allocatable(k)) return;
            n = Math.Min(Math.Min(n, nm.AttrPts), NmAllocRoom(k)); if (!(n > 0)) return;
            nm.Attr[k] += n; nm.AttrPts -= n; nmDirty = true; Rev++;
        }
        /// <summary>Tổng điểm đã cộng vào tiềm năng của Nga Mi</summary>
        public double NmAttrSpent() { var nm = C.NgaMi; double n = 0; if (nm != null) foreach (var k in Attrs.ATTR_IDS) n += nm.Attr[k]; return n; }
        /// <summary>Lý do chưa tẩy được tiềm năng Nga Mi; null là tẩy được. Tẩy luôn miễn phí, mọi cấp (chủ dự án chốt 30/12/2026)</summary>
        public string NmResetWhy() => C.NgaMi == null ? "Chưa có Nga Mi." : NmAttrSpent() > 0 ? null : "Chưa cộng điểm tiềm năng nào.";
        /// <summary>Tẩy tiềm năng Nga Mi: mọi điểm đã cộng trở về điểm chưa phân, miễn phí, không giới hạn số lần</summary>
        public bool NmResetAttrs()
        {
            if (NmResetWhy() != null) return false; var nm = C.NgaMi;
            double n = NmAttrSpent() + Chars.SetGoc1(nm); nm.Attr = Chars.EmptyAttr(); nm.AttrPts += n; nmDirty = true; Rev++;
            Log("Đã tẩy điểm tiềm năng của Nga Mi " + nm.Name + ", trả lại " + Js.Grp(n) + " điểm.", "good");
            return true;
        }

        /* ---------- Võ công ---------- */

        /// <summary>Bộ chiêu sư phụ Nga Mi Phật gia dạy (không gồm chiêu mật tịch), theo thứ tự cấp mở như bảng Võ công</summary>
        public List<SkillDef> NmSkillList() => Skills.Of(NgaMi.SECT, NgaMi.BRANCH);
        /// <summary>Kinh nghiệm (của Nga Mi) và tiền (của nhân vật chính) để học hoặc lên cấp kế tiếp của chiêu, như LearnCost</summary>
        public (double Xp, double Money) NmLearnCost(string id)
        {
            var nm = C.NgaMi; var sd = Skills.SKILL[id]; if (nm == null || sd == null) return (0, 0); double k = nm.Skills[id] + 1;
            double xpNeed = nm.Lvl >= World.LEVEL_MAX ? 0 : World.XpNeed(nm.Lvl, nm.Rebirth);
            return Economy.SkillUpCost(k, Skills.NeedLvl(sd, k), xpNeed);
        }
        /// <summary>Đã có các chiêu phải học trước (SkillDef.Req) ở Nga Mi, như ReqOk</summary>
        public bool NmReqOk(SkillDef sd)
        {
            var nm = C.NgaMi; if (nm == null) return false; if (sd.Req == null || sd.Req.Count == 0) return true;
            bool any = false, all = true;
            foreach (var kv in sd.Req) { bool ok = nm.Skills[kv.Key] >= kv.Value; any |= ok; all &= ok; }
            return sd.ReqAny ? any : all;
        }
        /// <summary>
        /// Vì sao Nga Mi chưa học hay lên cấp được chiêu, cùng mã với LearnWhy: null là được; "none" chưa có Nga Mi; 'book' | 'km' | 'max' |
        /// 'luyen' | 'tran' | 'branch' | 'lvl' (cấp của Nga Mi) | 'req' | 'fame' (danh vọng của nhân vật chính) | 'xp' (kinh nghiệm của Nga Mi)
        /// | 'money' (tiền của nhân vật chính)
        /// </summary>
        public string NmLearnWhy(string id)
        {
            var nm = C.NgaMi; if (nm == null) return "none";
            var sd = Skills.SKILL[id]; if (sd == null) return "branch"; double lv = nm.Skills[id];
            if (sd.Book) return "book";
            if (sd.Km) return "km";
            if (lv >= Skills.MaxLv(sd)) return "max";
            // Trấn phái cấp 6 tới 10 luyện bằng số lần tung, từ cấp 10 lên nhờ sách trấn phái: Nga Mi không ra trận nên dừng ở đó
            if (Tr(sd.Sk) && lv >= SatKhi.PRACTICE_FROM && lv < SatKhi.PRACTICE_TO) return "luyen";
            if (TranPhai.IsTranSkill(id) && lv >= TranPhai.ULT_LEARN) return "tran";
            if (sd.Sect != nm.Sect || sd.Branch != nm.Branch) return "branch";
            if (nm.Lvl < Skills.NeedLvl(sd, lv + 1)) return "lvl";
            if (lv == 0 && !NmReqOk(sd)) return "req";
            if (!FameOk(sd)) return "fame";
            var k = NmLearnCost(id); if (nm.Xp < k.Xp) return "xp"; if (C.Money < k.Money) return "money";
            return null;
        }
        /// <summary>Học hoặc lên một cấp chiêu cho Nga Mi: trừ kinh nghiệm của Nga Mi, tiền của nhân vật chính (chủ dự án chốt 30/12/2026: ví chung)</summary>
        public bool NmLearn(string id)
        {
            if (NmLearnWhy(id) != null) return false;
            var nm = C.NgaMi; var sd = Skills.SKILL[id]; var k = NmLearnCost(id); double lv = nm.Skills[id];
            nm.Xp -= k.Xp; C.Money -= k.Money; nm.Skills[id] = lv + 1; nmDirty = true; Rev++;
            Log("Nga Mi " + nm.Name + (lv > 0 ? " lên " : " học ") + sd.Name + " cấp " + Js.Grp(lv + 1) + ".", "good");
            return true;
        }

        /* ---------- Trang bị ---------- */

        /// <summary>
        /// Vì sao Nga Mi chưa mặc được món này (null là được): món phải nằm trong Túi đồ nhân vật chính, thuộc chín ô của Nga Mi (NgaMi.SLOTS),
        /// qua đúng luật mặc của mọi nhân vật (Chars.EquipWhy: loại vũ khí, cấp, giới tính, hệ phái của mẫu JX2, điểm sư môn, phe, quân hàm)
        /// </summary>
        public string NmEquipWhy(Item it)
        {
            var nm = C.NgaMi; if (nm == null) return "Chưa có Nga Mi.";
            if (it == null || C.Bag.IndexOf(it) < 0) return "Món không ở trong Túi đồ.";
            NmSync();
            if (Array.IndexOf(NgaMi.SLOTS, Items.EquipSlot(nm.Equip, it)) < 0) return "Nga Mi không mặc món ở ô này.";
            return Chars.EquipWhy(nm, it);
        }
        /// <summary>Nga Mi mặc được món này chưa (thẻ đồ ở Túi đồ hiện nút "Mặc cho Nga Mi")</summary>
        public bool NmCanEquip(Item it) => NmEquipWhy(it) == null;
        /// <summary>
        /// Mặc món trong Túi đồ nhân vật chính cho Nga Mi; món đang mặc ở ô đó về Túi đồ. Món khóa vẫn mặc được và vẫn khóa; món mà luật ghi khóa
        /// khi mặc (Kim Xà, BindOnEquip) thì khóa như khi nhân vật chính mặc. Trả lý do khi không mặc được, null là xong
        /// </summary>
        public string NmEquip(Item it)
        {
            var why = NmEquipWhy(it); if (why != null) return why;
            var nm = C.NgaMi; string s = Items.EquipSlot(nm.Equip, it);
            C.Bag.Remove(it); var old = nm.Equip[s]; if (old != null) C.Bag.Add(old); nm.Equip[s] = it;
            if (KimXa.Is(it) || TrangBiBo.BindOnEquip(Jx2Items.Get(it.T))) it.Bind = true;
            nmDirty = true; Rev++;
            return null;
        }
        /// <summary>Tháo món ở ô s của Nga Mi về Túi đồ nhân vật chính; Túi đồ đầy thì không tháo. Trả lý do, null là xong</summary>
        public string NmUnequip(string s)
        {
            var nm = C.NgaMi; if (nm == null) return "Chưa có Nga Mi.";
            var it = nm.Equip[s]; if (it == null) return "Ô này đang trống.";
            if (Chars.BagFull(C)) return "Túi đồ đã đầy.";
            nm.Equip.Delete(s); C.Bag.Add(it); nmDirty = true; Rev++;
            return null;
        }

        /* ---------- Đồ rơi ---------- */

        /// <summary>Món rơi này gieo theo Nga Mi (khoảng NgaMi.DROP_SHARE số món); chưa có Nga Mi thì không gọi RNG</summary>
        bool NmDropRoll() => C.NgaMi != null && nmRng.Chance(NgaMi.DROP_SHARE);
        /// <summary>
        /// Món rơi gieo theo Nga Mi Phật gia nữ (chủ dự án chốt 30/12/2026): cấp, phẩm như món của nhân vật chính (theo cấp quái), ô, dòng theo
        /// giới tính và hệ phái của Nga Mi, vũ khí là kiếm của nhánh; RNG riêng nmRng
        /// </summary>
        Item NmDropItem(double id, double lvl, double q)
        {
            var wt = Skills.Branch(NgaMi.SECT, NgaMi.BRANCH)?.WeaponTypes; string wtype = wt != null && wt.Count > 0 ? wt[0] : null;
            var it = Items.MakeItem(nmRng, id, NgaMi.SECT, lvl, q, null, null, wtype);
            Items.ApplyJx2(it, NgaMi.GENDER, NgaMi.BRANCH, true);
            return it;
        }

        /* ---------- Cửa hàng sư môn Nga Mi Phật gia ---------- */

        NpcShop nmShop;
        /// <summary>
        /// Cửa hàng sư môn Nga Mi Phật gia ở Sứ giả môn phái (chủ dự án chốt 31/12/2026): nhân vật chính phái nào cũng mua được để Nga Mi mặc.
        /// Null khi NPC không phải Sứ giả, chưa có Nga Mi, đang thử võ công, hay nhân vật chính đã là Nga Mi Phật gia (cửa hàng sư môn của mình đã
        /// bày đủ). Mua bằng tiền, Ma Tinh và điểm sư môn của nhân vật chính như cửa hàng sư môn của phái mình (BuyWhy)
        /// </summary>
        public NpcShop NmShopOf(string npcId)
        {
            if (C.NgaMi == null || Testing != null || (C.Sect == NgaMi.SECT && C.Branch == NgaMi.BRANCH) || !SectTasks.IsEnvoy(World.Npc(npcId))) return null;
            return NmShop();
        }
        /// <summary>
        /// Hàng của cửa hàng sư môn Nga Mi Phật gia: ba bậc của phái Nga Mi (Jx2Shops.SectShop) bỏ món nhánh Tục gia, cùng bộ 4, bộ 5 nữ của nhánh
        /// Phật gia đổi bằng Ma Tinh cộng vàng như SectShopFull. Id mở đầu "sect:" để BuyWhy, BuyFrom và quầy hàng xử như cửa hàng sư môn
        /// </summary>
        NpcShop NmShop()
        {
            if (nmShop != null) return nmShop;
            var bs = Jx2Shops.SectShop(NgaMi.SECT); if (bs == null || !Jx2Items.Loaded) return null;
            var w = new List<ShopWare>();
            foreach (var x in bs.Wares) { var t = Jx2Items.Get(x.T); if (t != null && (string.IsNullOrEmpty(t.Branch) || t.Branch == NgaMi.BRANCH)) w.Add(x); }
            foreach (var tier in new[] { 4.0, 5.0 })
                foreach (var t in Jx2Items.ALL)
                    if (t.Line == "sm" && t.LTier == tier && t.Branch == NgaMi.BRANCH && (t.Sex == 0 || t.Sex == 2) && (t.Body == 0 || t.Body == 3) && !w.Exists(x => x.T == t.Id))
                        w.Add(new ShopWare(t.Id, TrangBiBo.Money(TrangBiBo.VangOf(t))));
            return nmShop = new NpcShop { Id = "sect:" + NgaMi.SECT + "/" + NgaMi.BRANCH, Name = "Cửa hàng sư môn Nga Mi Phật gia", Wares = w.ToArray() };
        }
        /// <summary>Vì sao chưa mua được món t ở cửa hàng sư môn Nga Mi Phật gia của Sứ giả npcId; null là mua được</summary>
        public string NmBuyWhy(string npcId, string t)
        {
            var s = NmShopOf(npcId);
            if (s == null) return C.NgaMi == null ? "Chưa có Nga Mi." : "NPC này không bán đồ sư môn Nga Mi Phật gia.";
            return BuyWhy(s, npcId, t);
        }
        /// <summary>Mua món t ở cửa hàng sư môn Nga Mi Phật gia: món vào Túi đồ nhân vật chính, dựng theo phái Nga Mi; trả món đã mua hoặc null</summary>
        public Item NmBuy(string npcId, string t) => NmBuyWhy(npcId, t) != null ? null : BuyFrom(NmShopOf(npcId), npcId, t, NgaMi.SECT);
        /// <summary>
        /// Sứ giả môn phái để mở cửa hàng sư môn Nga Mi Phật gia từ tab Nga Mi: người gần nhất ở map đang đứng, không có thì người đầu tiên ở
        /// thành Thần hành tới được; null là không có
        /// </summary>
        public string NmEnvoy()
        {
            NpcDef best = null; double bd = double.MaxValue;
            foreach (var n in World.NPCS)
            {
                if (!SectTasks.IsEnvoy(n)) continue;
                bool here = n.Map == Map.Def.Id; if (!here && !CanTravel(n.Map)) continue;
                double d = here ? Dist(n.X, n.Y, Player.X, Player.Y) : 1e9;
                if (d < bd) { bd = d; best = n; }
            }
            return best?.Id;
        }

        /* ---------- Nút Nga Mi Phật gia ---------- */

        /// <summary>Các chiêu tăng sức Nga Mi đã học trong NgaMi.BUFFS, số liệu đúng cấp đã học (Skills.At)</summary>
        public List<SkillDef> NmBuffSkills()
        {
            var r = new List<SkillDef>(); var nm = C.NgaMi; if (nm == null) return r;
            foreach (var id in NgaMi.BUFFS)
            {
                var sd = Skills.SKILL[id]; double lv = nm.Skills[id]; if (sd == null || !(lv > 0)) continue;
                var at = Skills.At(sd, lv); if (at?.Buff != null) r.Add(at);
            }
            return r;
        }
        /// <summary>Lý do nút Nga Mi Phật gia chưa buff được; null là bấm được</summary>
        public string NmBuffWhy()
        {
            var nm = C.NgaMi;
            if (nm == null) return C.Sect == "tanthu" ? "Bái sư rồi mới có Nga Mi đi kèm." : "Chưa có Nga Mi. Mở bảng Nhân vật, tab Nga Mi để đặt tên.";
            if (Testing != null) return "Đang thử võ công.";
            // Lôi đài đấu một chọi một cho công bằng (chủ dự án chốt 30/12/2026)
            if (Duel != null) return "Đang đấu lôi đài, không gọi Nga Mi buff được.";
            if (Dead) return "Đang trọng thương.";
            NmSync();
            if (!Chars.Armed(nm)) return "Nga Mi chưa cầm kiếm dùng được, không thi triển được chiêu.";
            if (NmBuffSkills().Count == 0) return "Nga Mi chưa học chiêu tăng sức nào.";
            return null;
        }
        /// <summary>Người tung tạm cho các hàm tính buff theo người tung (BuffAttr, Atk): chỉ số của Nga Mi, không có buff</summary>
        Actor NmCaster(Stats st) => new Actor { Id = NgaMi.SRC, Kind = "ngami", Name = C.NgaMi.Name, Lvl = C.NgaMi.Lvl, St = st, Hp = st.HpMax, Mp = st.MpMax, Buffs = new List<Buff>(), Path = new List<Pt>(), State = "idle" };
        /// <summary>
        /// Một tăng sức Nga Mi đặt lên nhân vật chính, như người chơi tự tung chiêu đó: thời gian nhân dòng kéo dài hỗ trợ trên đồ của Nga Mi
        /// (ThuongHai.BuffTimeK), phần theo tiềm năng của Nga Mi (BuffAttr), khiên theo lực đánh của Nga Mi; nguồn srcId (NgaMi.SRC, bot chiến trường
        /// NgaMi.BOT_SRC)
        /// </summary>
        Buff NmMake(SkillDef sd, Stats st, Actor src, double srcId = NgaMi.SRC)
        {
            var b = sd.Buff; var nb = b.Clone();
            nb.Id = sd.Id; nb.Name = sd.Name; nb.Color = sd.Color; nb.Good = true; nb.Src = srcId;
            nb.T = b.Dur * ThuongHai.BuffTimeK(sd, st);
            nb.Shield = Tr(b.Shield) ? b.Shield.Value * Atk(src, sd.Dmg ?? Skills.DmgOf(NgaMi.SECT, NgaMi.BRANCH)) : (double?)null;
            if (Tr(b.PShield)) nb.PShield = b.PShield.Value + PtsOf(src, "thechat") * (b.PShieldK ?? Skills.PSHIELD_PER_THECHAT);
            BuffAttr(nb, sd, src);
            return nb;
        }
        /// <summary>Các buff nút Nga Mi Phật gia sẽ đặt lên nhân vật chính lúc này (chiêu, buff đã tính theo đồ, tiềm năng, cấp chiêu của Nga Mi), cho tab Buff</summary>
        public List<(SkillDef Sd, Buff B)> NmPreview()
        {
            var r = new List<(SkillDef, Buff)>(); var st = NmStats(); if (st == null) return r; var src = NmCaster(st);
            foreach (var sd in NmBuffSkills()) r.Add((sd, NmMake(sd, st, src)));
            return r;
        }
        /// <summary>
        /// Bấm nút Nga Mi Phật gia: nhận ngay mọi chiêu tăng sức Nga Mi đã học (chủ dự án chốt 30/12/2026), bấm lại thì làm mới. Buff cùng chiêu
        /// đang có từ người khác (bot Nga Mi kiếm) mạnh hơn thì giữ bản đó (AddBuff). auto: auto bấm (không ghi nhật ký, không dựng hiệu ứng mỗi
        /// lần làm mới). Trả lý do khi không buff được, null là xong
        /// </summary>
        public string NgaMiBuff(bool auto = false)
        {
            var why = NmBuffWhy(); if (why != null) return why;
            var st = NmStats(); var src = NmCaster(st); var p = Player; var names = new List<string>(); SkillDef top = null;
            foreach (var sd in NmBuffSkills()) { AddBuff(p, NmMake(sd, st, src)); names.Add(sd.Name); top = sd; }
            Rev++;
            if (!auto)
            {
                // Hình của chiêu buff cao nhất đã học trên người nhân vật chính, như khi tự tung (Jx2FxView dựng theo id chiêu)
                if (top != null) Emit(new FxEvent { Fx = top.Fx, X = p.X, Y = p.Y, Dir = p.Dir, R = 1, Color = top.Color, Skill = top.Id });
                Log("Nga Mi " + C.NgaMi.Name + " buff: " + string.Join(", ", names) + ".", "good");
            }
            return null;
        }
        /// <summary>
        /// Auto có nên bấm nút Nga Mi không: bấm được, và có chiêu tăng sức đã học mà trên người chưa có, của Nga Mi còn dưới NgaMi.REFRESH phần
        /// thời gian (ít nhất NgaMi.REFRESH_MIN giây), hay bản đang có của người khác yếu hơn bản Nga Mi. Buff mất khi di chuyển hay ra đòn (Độ
        /// Nguyên Quyết: Buff.MoveDel, AtkDel như JX2) không tính, để auto đang chạy, đánh không bấm lại mỗi giây; mỗi lần bấm vì buff khác nó
        /// vẫn được đặt lại [Đ]
        /// </summary>
        public bool NmNeedBuff()
        {
            if (C.NgaMi == null || NmBuffWhy() != null) return false;
            var st = NmStats(); Actor src = null; var p = Player;
            foreach (var sd in NmBuffSkills())
            {
                if (sd.Buff.MoveDel == true || sd.Buff.AtkDel == true) continue;
                var o = p.Buffs.Find(x => x.Id == sd.Id); if (o == null) return true;
                if (o.Src == NgaMi.SRC) { if ((o.T ?? 0) < Math.Max(NgaMi.REFRESH_MIN, sd.Buff.Dur * ThuongHai.BuffTimeK(sd, st) * NgaMi.REFRESH)) return true; continue; }
                if (src == null) src = NmCaster(st);
                if (BuffPow(NmMake(sd, st, src)) > BuffPow(o) + 1e-9) return true;
            }
            return false;
        }

        /// <summary>
        /// Độ mạnh của một tăng sức để so hai bản cùng chiêu (luật giữ bản mạnh hơn ở AddBuff): cộng các trường hiệu quả. Hai bản cùng chiêu có
        /// cùng các trường nên tổng tăng theo cấp chiêu, tiềm năng của người tung
        /// </summary>
        static double BuffPow(Buff b)
        {
            double s = 0;
            void A(double? v) { if (v.HasValue && !double.IsNaN(v.Value) && !double.IsInfinity(v.Value)) s += v.Value; }
            A(b.AtkP); A(b.DefP); A(b.Dr); A(b.Haste); A(b.Burst); A(b.Crit); A(b.Dodge); A(b.Speed); A(b.Pdef); A(b.Mdef); A(b.Dmg); A(b.MdefP);
            A(b.PdefR); A(b.MdefR); A(b.Acc); A(b.AccP); A(b.Shield); A(b.PShield); A(b.MShield); A(b.Thorns); A(b.Pen); A(b.PtPen); A(b.PdefP);
            A(b.HalfDmg); A(b.HpRegenP); A(b.MpRegenP); A(b.DodgePt); A(b.Immune); A(b.HpMaxP);
            return s;
        }
        /// <summary>
        /// Tăng sức b cùng chiêu với bản o đang có, của hai người tung khác nhau (nút Nga Mi buff, bot Nga Mi kiếm, người chơi tự tung): giữ o khi
        /// o mạnh hơn, hay bằng nhau mà o còn lâu hơn (chủ dự án chốt 30/12/2026). Cùng người tung thì như cũ, bản mới đè
        /// </summary>
        static bool KeepOldBuff(Buff o, Buff b)
        {
            if (o == null || !o.Good || !b.Good || o.Src == b.Src || !((o.T ?? 0) > 0)) return false;
            double po = BuffPow(o), pb = BuffPow(b);
            if (po > pb + 1e-9) return true;
            return Math.Abs(po - pb) <= 1e-9 && (o.T ?? 0) > (b.T ?? 0);
        }
        /// <summary>Vào lôi đài: bỏ mọi tăng sức từ nút Nga Mi (chủ dự án chốt 30/12/2026)</summary>
        void NmDuelStrip() { if (Player.Buffs.RemoveAll(b => b.Src == NgaMi.SRC) > 0) Rev++; }
    }
}
