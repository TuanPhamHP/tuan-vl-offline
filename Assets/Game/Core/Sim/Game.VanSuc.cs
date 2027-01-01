// Văn Sức vòng C (docs/thiet-ke/van-suc.md mục 4, 5): mở khắc bản ra món, lần nhận chỉ dẫn ở Võ Lâm Minh trưởng lão Bách Hiểu Sinh,
// cường hóa và nâng phẩm chất ở Thiên Công Xảo Thủ Lưu Thi Anh. Dữ liệu ở Data/VanSuc*.cs. Bảng Văn Sức (vòng D) chỉ gọi các lệnh công
// khai ở đây: mỗi lệnh có hàm ...Why trả lý do (null là làm được). Auto, người chơi ảo không gọi. Vòng E1: VsOpenPlate mở khắc bản Linh
// Hoạt, Hoàn Mỹ theo lựa chọn của người chơi (thẻ Mở khắc bản của bảng Văn Sức), không cần đứng gần NPC. Vòng E3: VsCut chế Khắc Bản Hoàn
// Mỹ cấp 3 từ bốn Văn Sức Hoàn Mỹ cấp 2 cùng ô ở Lưu Thi Anh (thẻ Chế khắc bản). Vòng F2: VsRecycle tách Văn Sức cấp 1, 2 ở Chủ tiệm vũ
// khí (thẻ Tách Văn Sức). Vòng F3: dòng kích hoạt 2.23, 2.24 (Game.Hit gọi VsTrigHit, VsEleAtk, VsEleDef). Vòng F5: cường hóa +11…+15 khi
// chưa đủ Thiên Văn Thạch (VsRisky).
using System;
using System.Collections.Generic;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        Rng vsRng;
        /// <summary>RNG riêng của Văn Sức (mở khắc bản, cường hóa, nâng phẩm chất), để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng VsRng => vsRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x56a5c0de);

        /* ---------- Khắc bản ---------- */

        /// <summary>
        /// Mở Khắc Bản Vỡ pl (UseGoods gọi sau khi đã trừ một khắc bản, UseGoodsWhy đã chừa ô trống): một món đúng ô, cấp, phẩm chất của khắc
        /// bản, hệ và dòng ngẫu nhiên (VanSuc.MakeFromPlate). Khắc bản khóa (mua bằng linh thạch khóa, nhận từ chỉ dẫn) thì món cũng khóa
        /// (armory_box.lua: nBind 4). Khắc bản Linh Hoạt, Hoàn Mỹ mở bằng VsOpenPlate có chọn
        /// </summary>
        void VsOpenRandom(VsPlate pl, bool locked)
        {
            var it = VanSuc.MakeFromPlate(pl, C.NextId++, VsRng); if (it == null) return;
            if (locked) it.Bind = true;
            C.Bag.Add(it);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Mở {ItemLooks.Goods(VanSuc.PlateId(pl))?.Name ?? pl.Name}: nhận được {Items.ItemName(it)} ({VanSuc.Q_NAME[(int)it.Q]}).", "good");
        }

        /* ---------- Mở khắc bản Linh Hoạt, Hoàn Mỹ có chọn (vòng E1) ---------- */

        /// <summary>Lời UseGoodsWhy cho khắc bản Linh Hoạt, Hoàn Mỹ: không mở ngẫu nhiên, phải chọn ở bảng Văn Sức (Túi đồ bắt chỗ này để mở bảng)</summary>
        public const string VS_PICK_HINT = "Khắc bản này cho tự chọn ngũ hành và từng dòng: mở ở bảng Văn Sức, thẻ Mở khắc bản.";

        /// <summary>Lần mở tới dùng khắc bản khóa không (bản khóa dùng trước như UseGoods); dùng bản khóa thì món ra bị khóa</summary>
        public bool VsPlateLocked(string plateId) => GoodsHave(plateId, true) >= 1;

        /// <summary>
        /// Vì sao chưa mở được khắc bản plateId ở thẻ Mở khắc bản, chưa xét lựa chọn; null là mở được. Khắc bản Linh Hoạt, Hoàn Mỹ (Khắc Bản
        /// Vỡ mở ngẫu nhiên bằng UseGoods), đang có trong hành trang, còn một ô trống (Award: gf_JudgeRoomWeight(1, 1)). Server mở khắc bản ở
        /// bất cứ đâu, không cần đứng gần NPC, không xét cấp
        /// </summary>
        public string VsPlateWhy(string plateId)
        {
            var pl = VanSuc.PlateOf(plateId); if (pl == null) return "Không phải khắc bản Văn Sức.";
            string name = ItemLooks.Goods(plateId)?.Name ?? pl.Name;
            if (!VanSuc.Choosable(pl)) return name + " mở ngẫu nhiên: bấm Dùng trong Túi đồ.";
            if (VsHave(plateId) < 1) return "Không có " + name + " trong hành trang.";
            if (Chars.BagFull(C)) return "Hành trang đã đầy, chừa một ô để nhận Văn Sức.";
            return null;
        }

        /// <summary>Vì sao chưa mở được khắc bản plateId với lựa chọn p (VsPlateWhy rồi VanSuc.PickWhy); null là mở được</summary>
        public string VsOpenPlateWhy(string plateId, VsPick p) => VsPlateWhy(plateId) ?? VanSuc.PickWhy(VanSuc.PlateOf(plateId), p);

        /// <summary>Món sẽ nhận khi mở khắc bản plateId với lựa chọn p, không ghi vào túi (bảng tóm tắt); khóa nếu lần mở tới dùng bản khóa. null khi lựa chọn không hợp</summary>
        public Item VsPlatePreview(string plateId, VsPick p)
        {
            var it = VanSuc.MakePicked(VanSuc.PlateOf(plateId), p, -1);
            if (it != null && VsPlateLocked(plateId)) it.Bind = true;
            return it;
        }

        /// <summary>
        /// Mở một khắc bản Linh Hoạt, Hoàn Mỹ với lựa chọn p (Award của armory_box_nb.lua, armory_box_nb_lv4.lua): trừ một khắc bản (bản khóa
        /// trước), thêm vào hành trang món đúng ô, cấp, bộ, hệ, ba dòng đã chọn, phẩm chất Hoàn Mỹ, +0; khắc bản khóa thì món khóa (nBind 4).
        /// Không có ngẫu nhiên. Trả món nhận được; null khi VsOpenPlateWhy không cho (không trừ gì)
        /// </summary>
        public Item VsOpenPlate(string plateId, VsPick p)
        {
            if (VsOpenPlateWhy(plateId, p) != null) return null;
            var pl = VanSuc.PlateOf(plateId);
            var it = VanSuc.MakePicked(pl, p, C.NextId++); if (it == null) return null;
            bool locked = VsTake(plateId, 1);
            if (locked) it.Bind = true;
            C.Bag.Add(it);
            var pc = VanSuc.Piece(it.T); var su = VanSuc.Suit(pc?.Suit ?? 0);
            Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
            Log($"Mở {ItemLooks.Goods(plateId)?.Name ?? pl.Name}: nhận được {Items.ItemName(it)} ({VanSuc.QName(it.Q)}, hệ {VanSuc.ElemName(pc)}"
                + (su != null ? ", bộ " + su.Name : "") + ")" + (locked ? ", món bị khóa vì dùng khắc bản khóa." : "."), "good");
            Rev++; return it;
        }

        /* ---------- Chỉ dẫn Văn Sức ở Bách Hiểu Sinh ---------- */

        /// <summary>Đã nhận chỉ dẫn Văn Sức chưa (cờ c.Mats[VanSuc.K_GUIDE])</summary>
        public bool VsGuideTaken => C.Mats != null && C.Mats[VanSuc.K_GUIDE] >= 1;

        /// <summary>Các món của lần nhận chỉ dẫn: năm Khắc Bản Vỡ cấp 1 (mỗi ô một) và GUIDE_LUU_KIM Lưu Kim, đều khóa</summary>
        static List<KeyValuePair<string, double>> VsGuideGifts()
        {
            var r = new List<KeyValuePair<string, double>>();
            foreach (var p in VanSuc.PLATES) if (p.Kind == "vo" && p.Lvl == 1) r.Add(new KeyValuePair<string, double>(VanSuc.PlateId(p), 1));
            r.Add(new KeyValuePair<string, double>(VanSuc.LUU_KIM, VanSuc.GUIDE_LUU_KIM));
            return r;
        }

        /// <summary>
        /// Vì sao chưa nhận được chỉ dẫn Văn Sức; null là nhận được. Phải đứng gần Bách Hiểu Sinh, đủ cấp VanSuc.REQ_LVL, chưa nhận lần nào,
        /// hành trang đủ ô cho các món hàng chưa có (mỗi loại một ô)
        /// </summary>
        public string VsGuideWhy()
        {
            if (VsGuideTaken) return "Thiếu hiệp đã nhận chỉ dẫn Văn Sức rồi.";
            if (C.Lvl < VanSuc.REQ_LVL) return "Tới cấp " + Js.Grp(VanSuc.REQ_LVL) + " mới nhận được chỉ dẫn Văn Sức.";
            if (!Near(VanSuc.GUIDE_ROLE)) return "Phải đứng gần Võ Lâm Minh trưởng lão Bách Hiểu Sinh.";
            int need = 0; foreach (var g in VsGuideGifts()) if (GoodsHave(g.Key, true) < 1 && GoodsHave(g.Key, false) < 1) need++;
            if (Chars.BagFree(C) < need) return "Hành trang cần " + Js.Grp(need) + " ô trống để nhận chỉ dẫn.";
            return null;
        }

        /// <summary>
        /// Nhận chỉ dẫn Văn Sức (rút gọn chuỗi nhiệm vụ 414–429 của server, tài liệu mục 5): năm Khắc Bản Vỡ cấp 1 khóa và 3 Lưu Kim khóa,
        /// đánh dấu một lần trong c.Mats. true là đã nhận
        /// </summary>
        public bool VsGuide()
        {
            if (VsGuideWhy() != null) return false;
            var m = C.Mats ??= new JsMap<double>(); string what = "";
            foreach (var g in VsGuideGifts())
            {
                string k = Shops.MatKey(g.Key, true); m[k] = m[k] + g.Value;
                what += (what.Length > 0 ? ", " : "") + Js.Num(g.Value) + " " + (ItemLooks.Goods(g.Key)?.Name ?? g.Key);
            }
            m[VanSuc.K_GUIDE] = 1;
            Log("Nhận chỉ dẫn Văn Sức của Bách Hiểu Sinh: " + what + " (đều khóa). Mở khắc bản trong hành trang, rồi tìm Thiên Công Xảo Thủ Lưu Thi Anh ở Đại Lý phủ để cường hóa.", "good");
            Rev++; return true;
        }

        /* ---------- Món đang có, nguyên liệu ---------- */

        /// <summary>Món it đang ở trên người (một trong năm ô Văn Sức) hoặc trong hành trang</summary>
        bool VsOwned(Item it)
        {
            if (it == null) return false;
            if (C.Bag.Contains(it)) return true;
            foreach (var s in VanSuc.SLOTS) if (C.Equip[s] == it) return true;
            return false;
        }
        bool VsWorn(Item it) { foreach (var s in VanSuc.SLOTS) if (it != null && C.Equip[s] == it) return true; return false; }

        /// <summary>Số món hàng id đang có (phần khóa cộng phần tự do)</summary>
        public double VsHave(string id) => GoodsHave(id, true) + GoodsHave(id, false);

        /// <summary>Trừ n món hàng id, phần khóa trước; true là có trừ phần khóa</summary>
        bool VsTake(string id, double n)
        {
            var m = C.Mats; string lk = Shops.MatKey(id, true), fk = Shops.MatKey(id, false);
            double a = Math.Min(n, Math.Max(0, m[lk])); m[lk] = m[lk] - a; m[fk] = m[fk] - (n - a);
            return a > 0;
        }

        /* ---------- Danh vọng Chiết Xung Xã (Kiếm Đãng Yến Vân vòng A14) ---------- */

        /// <summary>
        /// Danh vọng Chiết Xung Xã (danh vọng 6 của server) mở hàng tiệm Chiết Xung Xã: c.Mats[YenVan.K_FAME], tăng ở Kiếm Đãng Yến Vân. Đọc
        /// lần đầu thì chép danh vọng chung sang (CxxFameInit) nên người chơi cũ giữ mức tiệm đã mở
        /// </summary>
        public double CxxFame { get { CxxFameInit(); return C.Mats[YenVan.K_FAME]; } }

        /// <summary>
        /// Lần đầu đọc danh vọng Chiết Xung Xã (Game dựng từ save gọi ngay, CxxFame gọi lại cho chắc): save chưa có khóa riêng thì lấy
        /// min(c.Fame, 40.000) làm giá trị khởi đầu, lưu ở c.Mats (K_FAME_INIT đánh dấu đã chép), không tăng SAVE_V. Tiệm trước đây mở hàng theo
        /// danh vọng chung nên người chơi cũ giữ đúng mức đã mở; nhân vật mới chép lúc tạo nên bắt đầu từ 0, danh vọng chung tăng sau đó không
        /// mở thêm hàng
        /// </summary>
        public void CxxFameInit()
        {
            var m = C.Mats ??= new JsMap<double>();
            if (m[YenVan.K_FAME_INIT] >= 1) return;
            double f = C.Fame; f = double.IsNaN(f) ? 0 : Math.Max(0, Math.Min(f, VanSuc.FameStartMax));
            m[YenVan.K_FAME] = Math.Max(m[YenVan.K_FAME], f); m[YenVan.K_FAME_INIT] = 1;
        }

        /* ---------- Cường hóa (armory_level.txt) ---------- */

        /// <summary>Dòng cường hóa lên cấp kế của món it (VanSuc.ENHANCE[Plus + 1]); null khi đã +15</summary>
        public static VsEnhance VsNextEnhance(Item it) => it == null || it.Plus >= VanSuc.PlusMax ? null : VanSuc.ENHANCE[(int)Math.Max(0, it.Plus) + 1];
        /// <summary>
        /// Lần cường hóa này có dùng Thiên Văn Thạch không: theo stone ở các cấp bảng cho thêm đá (+4…+15), không cần thì không. Vòng F5 bỏ
        /// luật "từ +11 luôn dùng đá": server cho cường hóa +11…+15 khi chưa đủ đá, hỏi lại rồi hỏng thì mất món (VsRisky)
        /// </summary>
        public static bool VsStoneUsed(VsEnhance e, bool stone) => e != null && e.StoneNeed != 0 && e.Stone > 0 && stone;
        /// <summary>
        /// Lần cường hóa này hỏng là mất món (armory_level Fail_1_Item 0 ở +11…+15 khi không dùng đá) và bảng đòi xác nhận (NeedConfirm,
        /// LOC_IE2_AL_CONFIRM_INFO "chưa gia thêm đủ số Thiên Văn Thạch để cường hóa, cường hóa thất bại sẽ bị mất văn sức"). Giao diện phải hỏi
        /// lại trước khi gọi VsEnhance
        /// </summary>
        public static bool VsRisky(VsEnhance e, bool stone) => e != null && e.Confirm && !VsStoneUsed(e, stone) && !e.FailKeep && e.Rate < 100;
        /// <summary>Lời hỏi lại của server khi cường hóa không đủ Thiên Văn Thạch ở cấp hỏng là mất món (LOC_IE2_AL_CONFIRM_INFO)</summary>
        public const string VS_RISK_ASK = "Chưa thêm đủ Thiên Văn Thạch để cường hóa, cường hóa thất bại sẽ bị mất Văn Sức. Xác nhận thử cường hóa không?";

        /// <summary>
        /// Vì sao chưa cường hóa được Văn Sức it (đang mặc hoặc trong hành trang); null là được. stone: thêm Thiên Văn Thạch ở các cấp bảng
        /// cho thêm (+4…+15). Từ +11 không thêm đủ đá vẫn cường hóa được như server (VNG: "mất Văn Sức" khi hỏng ở +11…+15 không dùng đá),
        /// giao diện hỏi lại theo VsRisky
        /// </summary>
        public string VsEnhanceWhy(Item it, bool stone)
        {
            if (!VanSuc.Is(it)) return "Chỉ cường hóa được Văn Sức.";
            if (!VsOwned(it)) return "Món này không ở trên người hay trong hành trang.";
            if (!Near(VanSuc.ROLE)) return "Phải đứng gần Thiên Công Xảo Thủ Lưu Thi Anh.";
            var e = VsNextEnhance(it); if (e == null) return Items.ItemName(it) + " đã cường hóa tới +" + Js.Grp(VanSuc.PlusMax) + ".";
            double lk = VsHave(VanSuc.LUU_KIM);
            if (lk < e.LuuKim) return "Lên +" + Js.Grp(e.Lv) + " cần " + Js.Grp(e.LuuKim) + " Lưu Kim, đang có " + Js.Grp(lk) + ".";
            double tv = VsHave(VanSuc.THIEN_VAN);
            if (VsStoneUsed(e, stone) && tv < e.Stone) return "Cần " + Js.Grp(e.Stone) + " Thiên Văn Thạch, đang có " + Js.Grp(tv) + ".";
            return null;
        }

        /// <summary>
        /// Cường hóa Văn Sức it lên một cấp: trừ Lưu Kim (bản khóa trước) và Thiên Văn Thạch nếu dùng, thành công theo tỉ lệ của bảng; hỏng
        /// không đá thì về Fail_1_Level, có đá thì về Fail_2_Level (giữ cấp). Món không khóa thêm dù dùng nguyên liệu khóa. Món đang mặc thì
        /// tính lại chỉ số. Trả "ok" | "fail" | "no" như Enhance của thợ rèn
        /// </summary>
        public string VsEnhance(Item it, bool stone)
        {
            if (VsEnhanceWhy(it, stone) != null) return "no";
            var e = VsNextEnhance(it); bool useStone = VsStoneUsed(e, stone), worn = VsWorn(it);
            VsTake(VanSuc.LUU_KIM, e.LuuKim);
            if (useStone) VsTake(VanSuc.THIEN_VAN, e.Stone);
            bool ok = e.Rate >= 100 || VsRng.Next() * 100 < e.Rate;
            string name = Items.ItemName(it);
            if (ok) it.Plus = e.Lv;
            else if (useStone ? e.FailStoneKeep : e.FailKeep) it.Plus = useStone ? e.FailStoneLv : e.FailLv;
            else
            {
                // Hỏng không đá ở +11…+15 (Fail_1_Item 0): mất món (LOC_IE2_AL_DESTORY "Văn Sức biến mất"); giao diện đã hỏi lại (VsRisky)
                C.Bag.Remove(it); foreach (var s in VanSuc.SLOTS) if (C.Equip[s] == it) C.Equip.Delete(s);
                DhEnhFail(); Emit(new EnhanceEvent { Ok = false, Plus = it.Plus });
                Log("Cường hóa " + name + " lên +" + Js.Grp(e.Lv) + " thất bại khi không đủ Thiên Văn Thạch: Văn Sức biến mất.", "bad");
                if (worn) Refresh();
                Rev++; return "fail";
            }
            if (!ok) DhEnhFail();
            Emit(new EnhanceEvent { Ok = ok, Plus = it.Plus });
            Log(ok ? "Cường hóa " + name + " thành công: lên +" + Js.Grp(it.Plus) + "."
                : "Cường hóa " + name + " thất bại" + (useStone ? ", Thiên Văn Thạch giữ được +" : ", còn +") + Js.Grp(it.Plus) + ".", ok ? "good" : "bad");
            if (worn) Refresh();
            Rev++; return ok ? "ok" : "fail";
        }

        /* ---------- Nâng phẩm chất (armory_quality.txt) ---------- */

        /// <summary>Tỉ lệ thành công (%) khi nâng phẩm chất món phẩm chất q với n món nguyên liệu: n × ProbabilityAdd của phẩm chất đích, tối đa 100</summary>
        public static double VsQualityRate(double q, int n)
        {
            int t = (int)q + 1; if (t < 1 || t >= VanSuc.QUALITY_PROB.Length || n < 1) return 0;
            return Math.Min(100, n * VanSuc.QUALITY_PROB[t]);
        }

        /// <summary>
        /// Vì sao chưa nâng phẩm chất được món main bằng các nguyên liệu mats; null là được. Món chính đang mặc hoặc trong hành trang, chưa
        /// tới Hoàn Mỹ; 1 tới 3 nguyên liệu khác nhau trong hành trang, cùng cấp món, cùng loại ô (detail), cùng phẩm chất với món chính
        /// (lsy_tIntro[8])
        /// </summary>
        public string VsQualityWhy(Item main, IList<Item> mats)
        {
            if (!VanSuc.Is(main)) return "Chỉ nâng phẩm chất được Văn Sức.";
            if (!VsOwned(main)) return "Món này không ở trên người hay trong hành trang.";
            if (!Near(VanSuc.ROLE)) return "Phải đứng gần Thiên Công Xảo Thủ Lưu Thi Anh.";
            if (main.Q >= VanSuc.Q_NAME.Length - 1) return Items.ItemName(main) + " đã là " + VanSuc.Q_NAME[VanSuc.Q_NAME.Length - 1] + ".";
            if (mats == null || mats.Count == 0) return "Cần 1 tới 3 Văn Sức cùng cấp, cùng vị trí, cùng phẩm chất làm nguyên liệu.";
            if (mats.Count > 3) return "Nhiều nhất 3 món nguyên liệu.";
            var p = VanSuc.Piece(main.T);
            for (int i = 0; i < mats.Count; i++)
            {
                var x = mats[i]; var px = VanSuc.Piece(x?.T);
                if (x == null || x == main || px == null) return "Nguyên liệu phải là Văn Sức khác món chính.";
                for (int j = 0; j < i; j++) if (mats[j] == x) return "Một món chỉ góp một lần.";
                if (!C.Bag.Contains(x)) return Items.ItemName(x) + " phải nằm trong hành trang.";
                if (px.Lvl != p.Lvl || px.Detail != p.Detail || x.Q != main.Q)
                    return Items.ItemName(x) + " không cùng cấp, cùng vị trí, cùng phẩm chất với " + Items.ItemName(main) + ".";
            }
            return null;
        }

        /// <summary>
        /// Nâng phẩm chất Văn Sức main: mọi nguyên liệu mất dù thành hay hỏng; thành công theo VsQualityRate (ba món là chắc chắn) thì phẩm
        /// chất + 1 và mọi dòng lên theo AttributeLevelAdd (trị số tính lại từ mã dòng J của Affix), loại dòng giữ nguyên. Có nguyên liệu
        /// khóa thì món sau khi nâng cũng khóa (lsy_tIntro[8]). Trả "ok" | "fail" | "no"
        /// </summary>
        public string VsQuality(Item main, IList<Item> mats)
        {
            if (VsQualityWhy(main, mats) != null) return "no";
            double rate = VsQualityRate(main.Q, mats.Count); bool bind = false;
            foreach (var x in mats) { if (x.Bind == true) bind = true; C.Bag.Remove(x); }
            bool ok = rate >= 100 || VsRng.Next() * 100 < rate;
            string from = Items.ItemName(main);
            if (ok)
            {
                VsRaise(main);
                if (bind) main.Bind = true;
            }
            Log(ok ? "Nâng phẩm chất " + from + " thành công: lên " + VanSuc.Q_NAME[(int)main.Q] + "."
                : "Nâng phẩm chất " + from + " thất bại (" + Js.Grp(rate) + "%), mất " + Js.Grp(mats.Count) + " món nguyên liệu.", ok ? "good" : "bad");
            if (ok && VsWorn(main)) Refresh();
            Rev++; return ok ? "ok" : "fail";
        }

        /// <summary>Phẩm chất + 1, mỗi dòng (nhóm Affix cùng mã J) lên số cấp dòng chênh giữa hai phẩm chất (armory_quality.txt AttributeLevelAdd)</summary>
        static void VsRaise(Item it)
        {
            int q0 = (int)it.Q, q1 = q0 + 1; double dl = VanSuc.QUALITY_LV[q1] - VanSuc.QUALITY_LV[q0];
            var res = new List<Affix>(); var seen = new HashSet<string>();
            foreach (var f in it.Affix)
            {
                if (f.J == null) { res.Add(f); continue; }
                if (!seen.Add(f.J + "@" + f.L)) continue;
                res.AddRange(VanSuc.Effects(f.J, (int)(f.L ?? 1) + (int)dl));
            }
            it.Affix = res; it.Q = q1;
        }

        /* ---------- Chế khắc bản Hoàn Mỹ cấp 3 (vòng E3, enhance/cut_block_level.txt) ---------- */

        /// <summary>
        /// Nguyên liệu hợp lệ đi cùng món đầu first khi chế khắc bản: Văn Sức Hoàn Mỹ cấp 2 khác trong hành trang, cùng ô (detail) với first,
        /// theo thứ tự túi. Rỗng khi first không đặt được (VanSuc.CutOk)
        /// </summary>
        public List<Item> VsCutMats(Item first)
        {
            var r = new List<Item>(); var p = VanSuc.Piece(first?.T); if (p == null || !VanSuc.CutOk(first)) return r;
            foreach (var x in C.Bag) if (x != first && VanSuc.CutOk(x) && VanSuc.Piece(x.T).Detail == p.Detail) r.Add(x);
            return r;
        }

        /// <summary>
        /// Vì sao chưa chế được khắc bản từ bốn món four (món đầu là món chính, ba món sau là nguyên liệu); null là được. Đứng gần Lưu Thi Anh
        /// (bảng không có script mở trên server VN, game đặt ở NPC này); đủ CutNeed món khác nhau, đều nằm trong hành trang (không lấy món
        /// đang mặc), đều là Văn Sức Hoàn Mỹ cấp 2, cùng ô với món đầu (LOC_IE_CUT_BLOCK_NEED)
        /// </summary>
        public string VsCutWhy(IList<Item> four)
        {
            var first = four != null && four.Count > 0 ? four[0] : null; var p0 = VanSuc.Piece(first?.T);
            var cut = VanSuc.CutOf(p0?.Detail ?? 0); int need = cut != null ? VanSuc.CutNeed(cut) : VanSuc.CutNeed(VanSuc.CUTS[0]);
            if (!Near(VanSuc.ROLE)) return "Phải đứng gần Thiên Công Xảo Thủ Lưu Thi Anh.";
            if (four == null || four.Count != need) return "Cần " + Js.Grp(need) + " Văn Sức Hoàn Mỹ Cấp 2 cùng vị trí.";
            for (int i = 0; i < four.Count; i++)
            {
                var x = four[i]; var px = VanSuc.Piece(x?.T);
                if (px == null) return "Chỉ đặt vào được Văn Sức.";
                for (int j = 0; j < i; j++) if (four[j] == x) return "Một món chỉ đặt vào một lần.";
                if (!C.Bag.Contains(x)) return Items.ItemName(x) + " phải nằm trong hành trang (món đang mặc thì tháo ra trước).";
                if (!VanSuc.CutOk(x)) return Items.ItemName(x) + " không phải Văn Sức Hoàn Mỹ Cấp 2.";
                if (px.Detail != p0.Detail) return Items.ItemName(x) + " không cùng vị trí với " + Items.ItemName(first) + ".";
            }
            if (VanSuc.CutPlateId(cut) == null) return "Không có khắc bản cho vị trí này.";
            return null;
        }

        /// <summary>
        /// Chế khắc bản từ bốn món four (cut_block_level.txt): tỉ lệ SuccessProbability + ProbabilityAdd × số nguyên liệu (0 + 3 × 34, luôn thành
        /// công), thành công thì cả bốn món mất (kể cả cường hóa) và nhận AwardCount Khắc Bản Hoàn Mỹ cấp 3 đúng ô, bản khóa nếu có món khóa
        /// (như nâng phẩm chất). Không cần ô hành trang (bốn món rời túi). Trả "ok" | "fail" | "no"
        /// </summary>
        public string VsCut(IList<Item> four)
        {
            if (VsCutWhy(four) != null) return "no";
            var cut = VanSuc.CutOf(VanSuc.Piece(four[0].T).Detail); string id = VanSuc.CutPlateId(cut);
            double rate = VanSuc.CutRate(cut, four.Count - cut.Main);
            bool ok = rate >= 100 || VsRng.Next() * 100 < rate;
            if (!ok)
            {
                // Không xảy ra với bảng hiện có (102%); nếu bảng đổi: mất nguyên liệu, giữ món chính như nâng phẩm chất
                for (int i = cut.Main; i < four.Count; i++) C.Bag.Remove(four[i]);
                Log("Chế khắc bản thất bại (" + Js.Grp(rate) + "%), mất " + Js.Grp(four.Count - cut.Main) + " món nguyên liệu.", "bad");
                Rev++; return "fail";
            }
            bool bind = false;
            foreach (var x in four) { if (x.Bind == true) bind = true; C.Bag.Remove(x); }
            var m = C.Mats ??= new JsMap<double>(); string k = Shops.MatKey(id, bind); m[k] = m[k] + cut.Count;
            var look = ItemLooks.Goods(id); string name = look?.Name ?? id;
            Emit(new LootEvent { Kind = "item", Text = name, Q = look?.Quality ?? 3 });
            Log("Chế tạo khắc bản từ " + Js.Grp(four.Count) + " Văn Sức Hoàn Mỹ Cấp 2: nhận được " + Js.Grp(cut.Count) + " " + name + (bind ? " (khóa vì có món khóa)." : "."), "good");
            Rev++; return "ok";
        }

        /* ---------- Tách Văn Sức (vòng F2, equip_recycle.txt nhóm "Hoa văn", equip_recycle_enhance.txt) ---------- */

        /// <summary>Số ô hành trang mà lần tách món it cần: mỗi loại món hoàn trả chưa có trong hành trang một ô, trừ ô của chính món</summary>
        int VsRecycleRoom(Item it)
        {
            var b = VanSuc.RecycleBack(it.Plus); int need = 0;
            if (b.LuuKim > 0 && VsHave(VanSuc.LUU_KIM) < 1) need++;
            if (b.ThienVan > 0 && VsHave(VanSuc.THIEN_VAN) < 1) need++;
            return need;
        }

        /// <summary>
        /// Vì sao chưa tách được Văn Sức it; null là được. Món phải nằm trong hành trang (món đang mặc thì tháo ra trước, giao diện tách của
        /// server chỉ nhận món trong túi), là Văn Sức cấp 1, 2 (nhóm "Hoa văn" của equip_recycle.txt, mọi phẩm chất), người chơi đứng gần Chủ
        /// tiệm vũ khí (vai thợ rèn), hành trang đủ ô cho món hoàn trả (LOC_EQUIP_RECYCLE_MSG2). Tách ở +0 được nhưng không nhận gì
        /// </summary>
        public string VsRecycleWhy(Item it)
        {
            if (!VanSuc.Is(it)) return "Chỉ tách được Văn Sức.";
            if (VsWorn(it)) return Items.ItemName(it) + " đang mặc, tháo ra rồi mới tách được.";
            if (!C.Bag.Contains(it)) return "Món này không ở trong hành trang.";
            if (!VanSuc.RecycleOk(it)) return Items.ItemName(it) + " không thể bị tách: chỉ tách được Văn Sức cấp 1, cấp 2.";
            if (!Near(VanSuc.RECYCLE_ROLE)) return "Phải đứng gần Chủ tiệm vũ khí.";
            int need = VsRecycleRoom(it);
            if (Chars.BagFree(C) + 1 < need) return "Tách trang bị nhận vật phẩm cần " + Js.Grp(need) + " ô trống, túi không đủ chỗ.";
            return null;
        }

        /// <summary>
        /// Tách Văn Sức it (giao diện EquipRecycle của server): món bị tiêu hủy, nhận Lưu Kim, Thiên Văn Thạch bản khóa theo cấp cường hóa
        /// (VanSuc.RecycleBack: +1 được 1 Lưu Kim, +10 được 20, +15 được 95 cùng 50 Thiên Văn Thạch; +0 không nhận gì). Không tốn tiền, không
        /// ngẫu nhiên. Giao diện hỏi lại hai lần trước khi gọi (NeedCfm). true là đã tách
        /// </summary>
        public bool VsRecycle(Item it)
        {
            if (VsRecycleWhy(it) != null) return false;
            var b = VanSuc.RecycleBack(it.Plus); string name = Items.ItemName(it); var m = C.Mats ??= new JsMap<double>();
            C.Bag.Remove(it);
            string got = "";
            if (b.LuuKim > 0) { string k = Shops.MatKey(VanSuc.LUU_KIM, true); m[k] = m[k] + b.LuuKim; got += Js.Grp(b.LuuKim) + " " + (ItemLooks.Goods(VanSuc.LUU_KIM)?.Name ?? "Lưu Kim"); }
            if (b.ThienVan > 0) { string k = Shops.MatKey(VanSuc.THIEN_VAN, true); m[k] = m[k] + b.ThienVan; got += (got.Length > 0 ? ", " : "") + Js.Grp(b.ThienVan) + " " + (ItemLooks.Goods(VanSuc.THIEN_VAN)?.Name ?? "Thiên Văn Thạch"); }
            if (got.Length > 0) Emit(new LootEvent { Kind = "item", Text = got, Q = 2 });
            Log(name + " đã bị tách" + (got.Length > 0 ? ": nhận được " + got + " (khóa)." : ", cường hóa +0 nên không nhận được gì."), got.Length > 0 ? "good" : "info");
            Rev++; return true;
        }

        /* ---------- Dòng kích hoạt 2.23, 2.24 (vòng F3, special_state_config.txt) ---------- */

        Rng vsTrigRng;
        /// <summary>RNG riêng của dòng kích hoạt Văn Sức, tách khỏi Rng chiến đấu và attrRng của dòng đồ để không lệch chuỗi ngẫu nhiên cũ</summary>
        Rng VsTrigRng => vsTrigRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x3e9d5b17);
        /// <summary>Món và danh sách dòng của năm ô Văn Sức lúc dựng vsTrigs gần nhất (dựng lại khi đổi món hay dòng của món đổi)</summary>
        readonly Item[] vsTrigItem = new Item[5];
        readonly List<Affix>[] vsTrigAff = new List<Affix>[5];
        bool vsTrigBuilt;
        /// <summary>Dòng kích hoạt của các món Văn Sức đang mặc, còn hiệu lực</summary>
        readonly List<VsTrig> vsTrigs = new List<VsTrig>();
        /// <summary>Lúc (C.Clock) mỗi dòng trạng thái được kích lại (giãn cách imme_effect_interval)</summary>
        readonly Dictionary<int, double> vsTrigReady = new Dictionary<int, double>();
        /// <summary>Trị điểm của trạng thái đang có trên người chơi theo Id tăng sức hiển thị; vsTrigEnd là lúc trạng thái cuối cùng hết</summary>
        readonly Dictionary<string, double> vsTrigVal = new Dictionary<string, double>();
        double vsTrigEnd = -1;
        readonly double[] vsAtkBuf = new double[5], vsDefBuf = new double[5];

        /// <summary>Dựng lại vsTrigs khi món hay dòng ở năm ô Văn Sức đổi (so tham chiếu, không cấp phát khi không đổi)</summary>
        void VsTrigSync()
        {
            var eq = C.Equip; bool dirty = !vsTrigBuilt;
            for (int i = 0; i < VanSuc.SLOTS.Length && !dirty; i++) { var it = eq[VanSuc.SLOTS[i]]; if (it != vsTrigItem[i] || it?.Affix != vsTrigAff[i]) dirty = true; }
            if (!dirty) return;
            vsTrigBuilt = true; vsTrigs.Clear();
            for (int i = 0; i < VanSuc.SLOTS.Length; i++)
            {
                var it = eq[VanSuc.SLOTS[i]]; vsTrigItem[i] = it; vsTrigAff[i] = it?.Affix;
                if (!VanSuc.Is(it) || it.Affix == null || !Chars.IsActive(C, it)) continue;
                foreach (var f in it.Affix) if (f.K == VanSuc.TRIG_KEY && VanSuc.TrigOf(f.J) is VsTrig t) vsTrigs.Add(t);
            }
        }

        /// <summary>
        /// Gieo dòng kích hoạt của Văn Sức đang mặc sau một đòn trúng (Game.Hit, cùng luật đối thủ với dòng đồ kích hoạt: quái, đấu thủ lôi
        /// đài, bot giang hồ khi PK, người phe địch ở chiến trường, ProcFoe; chủ dự án chốt 25/12/2026): người chơi đánh trúng đối thủ thì gieo
        /// dòng "hit" (2.24, công mọi hệ), bị đối thủ đánh trúng thì gieo dòng "hurt" (2.23, thủ mọi hệ). Mỗi dòng trạng thái có
        /// giãn cách riêng (imme_effect_interval: 20 giây, 25 giây), đang giãn cách thì không gieo; trúng xác suất (20%) thì người chơi có trạng
        /// thái Time (5 giây) cộng V điểm vào năm hệ, hiện như một tăng sức. Gieo bằng VsTrigRng, chỉ khi có dòng
        /// </summary>
        void VsTrigHit(Actor src, Actor dst)
        {
            string on = src == Player && ProcFoe(dst) ? "hit" : dst == Player && ProcFoe(src) ? "hurt" : null;
            if (on == null || Player.Hp <= 0) return;
            VsTrigSync(); if (vsTrigs.Count == 0) return;
            for (int i = 0; i < vsTrigs.Count; i++)
            {
                var t = vsTrigs[i]; if (t.On != on) continue;
                if (vsTrigReady.TryGetValue(t.State, out double at) && C.Clock < at) continue;
                if (!VsTrigRng.Chance(t.Chance)) continue;
                vsTrigReady[t.State] = C.Clock + t.CdS;
                string id = t.BuffId; vsTrigVal[id] = t.V; vsTrigEnd = Math.Max(vsTrigEnd, C.Clock + t.Dur);
                AddBuff(Player, new Buff
                {
                    Id = id, Name = "Văn Sức: " + (t.Atk ? "công" : "thủ") + " ngũ hành +" + Js.Grp(t.V), T = t.Dur, Dur = t.Dur, Good = true, Src = Player.Id,
                    Color = t.Atk ? "#ff9a6a" : "#7fc8ff",
                });
            }
        }

        /// <summary>Tổng điểm công (atk) hay thủ mọi hệ của trạng thái kích hoạt đang có trên người chơi (theo tăng sức "vs:" còn trên người)</summary>
        double VsTrigAdd(bool atk)
        {
            if (!(C.Clock < vsTrigEnd)) return 0;
            // Tháo hay đổi áo thì trạng thái thôi tác dụng ngay (vsTrigs dựng lại theo món đang mặc)
            VsTrigSync();
            double add = 0; var bs = Player.Buffs;
            for (int i = 0; i < bs.Count; i++)
            {
                var b = bs[i]; if (b.Id == null || !b.Id.StartsWith("vs:", StringComparison.Ordinal) || !vsTrigVal.TryGetValue(b.Id, out double v)) continue;
                foreach (var t in vsTrigs) if (t.BuffId == b.Id) { if (t.Atk == atk) add += v; break; }
            }
            return add;
        }

        /// <summary>Điểm công năm hệ của a dùng trong công thức ngũ hành của Game.Hit: người chơi cộng trạng thái kích hoạt 2.24 đang có</summary>
        double[] VsEleAtk(Actor a)
        {
            var s = a.St.EleAtk; if (a != Player) return s;
            double add = VsTrigAdd(true); if (!(add > 0)) return s;
            for (int i = 0; i < vsAtkBuf.Length; i++) vsAtkBuf[i] = (s != null && i < s.Length ? s[i] : 0) + add;
            return vsAtkBuf;
        }
        /// <summary>Điểm thủ năm hệ của a dùng trong công thức ngũ hành của Game.Hit: người chơi cộng trạng thái kích hoạt 2.23 đang có</summary>
        double[] VsEleDef(Actor a)
        {
            var s = a.St.EleDef; if (a != Player) return s;
            double add = VsTrigAdd(false); if (!(add > 0)) return s;
            for (int i = 0; i < vsDefBuf.Length; i++) vsDefBuf[i] = (s != null && i < s.Length ? s[i] : 0) + add;
            return vsDefBuf;
        }
    }
}
