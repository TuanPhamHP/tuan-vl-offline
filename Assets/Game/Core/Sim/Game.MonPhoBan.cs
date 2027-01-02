// Món của bảng thưởng phó bản dùng được với hệ game đã có (Data/MonPhoBan.cs; docs/thiet-ke/mon-pho-ban.md): tu vi, điểm sư môn, quỹ ủy thác
// Bạch Câu Tiên Đơn, ghép mảnh Thiên Môn, Thiên Cang, Túi tiền, Nhân Sâm Vạn Năm, Bao Thiên Thạch, Hòa Thị Bích, Tẩy Tủy linh đơn, Thiên Thạch
// linh thạch ở Thợ rèn Lưu. Hạt giống của bảng thưởng là hạt cây Bồ Đề (MonPhoBan.SEED_OF).
using System;
using LacKiem.Core;
using LacKiem.Data;

namespace LacKiem.Sim
{
    public partial class Game
    {
        /// <summary>Tháng dương lịch GMT+7 (năm × 12 + tháng) cho trần Nhân Sâm Vạn Năm mỗi tháng</summary>
        double MonthOf(double epochMs) { var t = DateTime.UnixEpoch.AddMilliseconds(epochMs + Economy.TZ_OFFSET_H * 3600e3); return t.Year * 12 + t.Month; }

        /// <summary>Vì sao chưa dùng được món id của nhóm này; null là dùng được (UseGoodsWhy gọi khi id thuộc MonPhoBan)</summary>
        string MpbWhy(string id)
        {
            var c = C;
            switch (id)
            {
                case MonPhoBan.MANH_TU_CHAN: return c.TuVi >= TuViMax ? "Tu vi đã đầy, không nhận thêm điểm tu luyện được." : null;
                case MonPhoBan.THANH_VAT: return c.Sumon == null ? "Phải gia nhập môn phái mới nhận được điểm sư môn." : null;
                case MonPhoBan.MANH_HC6: case MonPhoBan.MANH_HC7: case MonPhoBan.MANH_GIAY6: case MonPhoBan.MANH_GIAY7: case MonPhoBan.MANH_PP6: case MonPhoBan.MANH_PP7: return GhepManhWhy(id);
                // Rương Trấn Phái (item_ruongtranphai.lua): chừa một ô hành trang, đã gia nhập môn phái
                case MonPhoBan.RUONG_TRAN_PHAI:
                    if (c.Sect == "tanthu") return "Chưa gia nhập môn phái, không thể mở rương này!";
                    if (!Jx2Books.Loaded) return "Chưa nạp bảng mật tịch.";
                    return Chars.BagFull(c) ? "Hành trang đã đầy." : null;
                case MonPhoBan.MANH_THIEN_MON: return GoodsAll(id) < MonPhoBan.THIEN_MON_GHEP ? $"Cần {Js.Grp(MonPhoBan.THIEN_MON_GHEP)} Mảnh Thiên Môn để ghép 1 Thiên Môn Kim Lệnh." : null;
                case MonPhoBan.NHAN_SAM_VN:
                    if (c.Lvl < MonPhoBan.NHAN_SAM_LVL) return $"Cấp {Js.Grp(MonPhoBan.NHAN_SAM_LVL)} trở lên mới dùng được Nhân Sâm Vạn Năm.";
                    return NhanSamMonth() >= MonPhoBan.NHAN_SAM_MONTH ? $"Tháng này đã dùng {Js.Grp(MonPhoBan.NHAN_SAM_MONTH)} Nhân Sâm Vạn Năm." : null;
                case MonPhoBan.NHAN_SAM_VO: return c.Lvl >= World.LEVEL_MAX ? "Đã đạt cấp tối đa, không nhận thêm kinh nghiệm." : null;
                case MonPhoBan.HOA_THI_BICH:
                    if (c.Lvl < MonPhoBan.HTB_LVL_MIN) return $"Cấp {Js.Grp(MonPhoBan.HTB_LVL_MIN)} trở lên mới dùng được Hòa Thị Bích.";
                    return c.Lvl < MonPhoBan.HTB_LVL_FREE && c.Mats[MonPhoBan.K_HTB_DAY] == Economy.DayOf(c.Epoch) ? "Dưới cấp 76 mỗi ngày chỉ dùng được một Hòa Thị Bích." : null;
                case MonPhoBan.TT_LINH_THACH: return "Mang tới Thợ rèn Lưu ở Tương Dương để nâng vũ khí, nón, áo, hạ y hay Kim Xà lên thẳng +7.";
                case MonPhoBan.TAY_TUY_LINH: return "Chọn tiềm năng muốn khôi phục ở Túi đồ.";
                case MonPhoBan.BAT_BAO_TAY_TUY:
                    if (Testing != null) return "Đang thử võ công.";
                    return AttrSpent() <= 0 && Chars.Goc1(c) ? "Hiện bạn không cần dùng Bát Bảo Tẩy Tủy Tiên Đơn!" : null;
                case MonPhoBan.MANH_THIEN_CANG: return c.Lvl >= World.LEVEL_MAX && c.Xp >= World.XpNeed(c.Lvl, c.Rebirth) - 1 ? "Kinh nghiệm đã đầy." : null;
                // Kim Xà vòng 3 (Sim/Game.KimXa.cs): khoáng mở bằng Bí Ngân; đá, dụng cụ, Băng Tinh Thạch dùng ở Ngũ Hành Tôn Giả
                case MonPhoBan.KHOANG_TTT: case MonPhoBan.KHOANG_LLT: return KxOreWhy(id);
                case MonPhoBan.BI_NGAN_TOAN: return "Bí Ngân Toản tự dùng khi mở Tẩy Tâm Thạch Khoáng.";
                case MonPhoBan.BI_NGAN_CHUY: return "Bí Ngân Chùy tự dùng khi mở Luyện Lô Thiết Khoáng.";
                case MonPhoBan.BANG_TINH: return "Mang tới Ngũ Hành Tôn Giả ở Thành Đô để ghép Luyện Lô Thiết, Tẩy Tâm Thạch cấp cao.";
                case MonPhoBan.MANH_TT: return "Mang tới Thợ rèn Lưu ở Tương Dương để cường hóa trang bị dưỡng thành lên +1 tới +4.";
                case MonPhoBan.DAI_DINH_HON: return "Mang tới Thợ rèn Lưu ở Tương Dương để định hồn trang bị dưỡng thành (+10).";
            }
            // Ma Đao Thạch: nút Dùng không trừ viên nào, mài ở thẻ đá trong Túi đồ (Knife); chuỗi LOC_KNIFE_STONE_NOTICE của client
            if (MonPhoBan.MdtLv(id) > 0) return KNIFE_PUT;
            if (MonPhoBan.LltLv(id) > 0) return $"Mang tới Ngũ Hành Tôn Giả ở Thành Đô để tinh luyện trang bị dưỡng thành {Js.Grp(MonPhoBan.LltLv(id))} sao.";
            if (MonPhoBan.TttLv(id) > 0) return "Trùng luyện trang bị dưỡng thành tạm đóng (theo server), Tẩy Tâm Thạch chỉ ghép được bằng Băng Tinh Thạch.";
            return null;
        }
        double NhanSamMonth() => C.Mats[MonPhoBan.K_NHAN_SAM_THANG] == MonthOf(C.Epoch) ? Math.Max(0, C.Mats[MonPhoBan.K_NHAN_SAM_N]) : 0;

        /// <summary>Dùng một món của nhóm này (UseGoods đã trừ một viên, trừ Mảnh Thiên Môn ghép theo bộ)</summary>
        void MpbUse(string id)
        {
            var c = C;
            if (KimXa.OreOf(id) >= 0) { KxOpenOre(id); return; }
            // Hộp Mảnh Thiên Thạch (Nhỏ) ra 10 mảnh, Bao mảnh Thiên Thạch ra 100 mảnh (other.txt)
            if (id == MonPhoBan.HOP_MANH_TT || id == MonPhoBan.BAO_MANH_TT)
            {
                double nm = id == MonPhoBan.HOP_MANH_TT ? MonPhoBan.HOP_MANH_N : MonPhoBan.BAO_MANH_N; var mk = Shops.MatKey(MonPhoBan.MANH_TT, false);
                c.Mats[mk] = Math.Max(0, c.Mats[mk]) + nm; Log($"Mở {ItemLooks.Goods(id)?.Name}: nhận {Js.Grp(nm)} Mảnh Thiên thạch.", "good"); return;
            }
            switch (id)
            {
                // Rương Trấn Phái: một trong 14 sách trấn phái game có, bốc đều không theo phái mình như KsgLib:RandomTableValue(g_tbFactionBook_Master); tám
                // sách của Côn Lôn, Minh Giáo, Thúy Yên, Đường Môn Nhậm Hiệp game chưa có nên bỏ khỏi bảng [Đ]; mật tịch của game không có cờ khóa
                case MonPhoBan.RUONG_TRAN_PHAI:
                {
                    var ms = TranPhai.MASTERS; var tm = ms[(int)MpbRng.Int(0, ms.Length - 1)];
                    if (GainBook(tm.Book, false) == null) break;
                    Emit(new LootEvent { Kind = "item", Text = Jx2Books.Book(tm.Book).Name, Q = 4 });
                    Log($"Mở Rương Trấn Phái: nhận được mật tịch {Jx2Books.Book(tm.Book).Name}.", "good"); break;
                }
                // Bát Bảo Tẩy Tủy Tiên Đơn: cả năm tiềm năng về gốc 1 (babaoxisuixiandan.lua), lần đầu 15 điểm khởi đầu cũng thành điểm tự do
                case MonPhoBan.BAT_BAO_TAY_TUY:
                {
                    double n = AttrSpent() + Chars.SetGoc1(c); c.Attr = Chars.EmptyAttr(); c.AttrPts += n; Refresh();
                    Log($"Đã tẩy lại toàn bộ điểm tiềm năng, nhận {Js.Grp(n)} điểm để phân lại.", "good"); break;
                }
                case MonPhoBan.MANH_TU_CHAN:
                {
                    double v = Math.Min(MonPhoBan.TU_CHAN_MANH, TuViMax - c.TuVi); c.TuVi += v;
                    Log($"Nhận được {Js.Grp(v)} điểm tu luyện.", "good"); break;
                }
                case MonPhoBan.THANH_VAT:
                    c.Sumon.Pts += MonPhoBan.THANH_VAT_PTS; c.Sumon.Spend += MonPhoBan.THANH_VAT_PTS;
                    Log($"Nhận được {Js.Grp(MonPhoBan.THANH_VAT_PTS)} điểm cống hiến sư môn.", "good"); break;
                case MonPhoBan.BACH_CAU_TIEN:
                    c.Mats[Economy.OFFLINE_TIEN_S] = Math.Max(0, c.Mats[Economy.OFFLINE_TIEN_S]) + Economy.OFFLINE_PILL_SECONDS;
                    Log($"Đã dùng Bạch Câu Tiên Đơn: cộng {Js.Grp(Economy.OFFLINE_PILL_SECONDS / 3600)} giờ ủy thác, kinh nghiệm nhân {Js.Grp(MonPhoBan.TIEN_XP)}.", "good"); break;
                case MonPhoBan.TUI_TIEN:
                {
                    double m = TrangBiBo.Money(MonPhoBan.TUI_TIEN_VANG); c.Money += m; Log($"Mở Túi tiền: nhận {Economy.Money(m)}.", "good"); break;
                }
                case MonPhoBan.NHAN_SAM_VN:
                {
                    double mo = MonthOf(c.Epoch); if (c.Mats[MonPhoBan.K_NHAN_SAM_THANG] != mo) { c.Mats[MonPhoBan.K_NHAN_SAM_THANG] = mo; c.Mats[MonPhoBan.K_NHAN_SAM_N] = 0; }
                    c.Mats[MonPhoBan.K_NHAN_SAM_N] = c.Mats[MonPhoBan.K_NHAN_SAM_N] + 1;
                    double xp = WorldBoss.Xp(MonPhoBan.NHAN_SAM_XP, c.Lvl, c.Rebirth); GainXp(xp); Log($"Dùng Nhân Sâm Vạn Năm: nhận {Js.Grp(xp)} kinh nghiệm.", "good"); break;
                }
                case MonPhoBan.NHAN_SAM_VO:
                {
                    double xp = RewardXp(MonPhoBan.NHAN_SAM_VO_XP); Log($"Dùng {MonPhoBan.LOOKS[id].Name}: nhận {Js.Grp(xp)} kinh nghiệm.", "good"); break;
                }
                case MonPhoBan.MANH_THIEN_CANG:
                {
                    double xp = WorldBoss.Xp(MonPhoBan.THIEN_CANG_XP, c.Lvl, c.Rebirth); GainXp(xp); Log($"Đổi 1 Mảnh Thiên Cang: nhận {Js.Grp(xp)} kinh nghiệm.", "good"); break;
                }
                case MonPhoBan.BAO_THIEN_THACH:
                {
                    var k = Shops.MatKey(WeaponKf.THIEN_THACH, true); c.Mats[k] = Math.Max(0, c.Mats[k]) + MonPhoBan.BAO_THIEN_THACH_N;
                    Log($"Mở Bao Thiên Thạch: nhận {Js.Grp(MonPhoBan.BAO_THIEN_THACH_N)} Thiên thạch.", "good"); break;
                }
                case MonPhoBan.HOA_THI_BICH:
                {
                    c.Mats[MonPhoBan.K_HTB_DAY] = Economy.DayOf(c.Epoch);
                    double m = TrangBiBo.Money(MonPhoBan.HTB_VANG); c.Money += m; Log($"Đổi Hòa Thị Bích: nhận {Js.Grp(MonPhoBan.HTB_VANG)} vàng ({Economy.Money(m)}).", "good"); break;
                }
            }
        }

        Rng mpbRng;
        /// <summary>RNG riêng của món bảng thưởng mở ra món ngẫu nhiên (Rương Trấn Phái), để không lệch chuỗi ngẫu nhiên của chiến đấu</summary>
        Rng MpbRng => mpbRng ??= new Rng(Js.ToInt32(C.Clock * 1000) ^ 0x2c1b3c6d);

        /// <summary>Ghép Mảnh Thiên Môn (200 thành 1 Thiên Môn Kim Lệnh) hay Mảnh Thiên Cang (999 thành 1 Thiên Cang Lệnh, báo toàn server); null là ghép được</summary>
        public string GhepManhWhy(string id)
        {
            bool hc = MonPhoBan.KxSet(id) != null;
            double need = id == MonPhoBan.MANH_THIEN_MON ? MonPhoBan.THIEN_MON_GHEP : id == MonPhoBan.MANH_THIEN_CANG ? MonPhoBan.THIEN_CANG_GHEP : hc ? MonPhoBan.HC_GHEP : 0;
            if (need <= 0) return "Món này không ghép được.";
            if (GoodsAll(id) < need) return $"Cần {Js.Grp(need)} {ItemLooks.Goods(id).Name}.";
            return hc && Chars.BagFull(C) ? "Hành trang đã đầy." : null;
        }
        public bool GhepManh(string id)
        {
            var why = GhepManhWhy(id); if (why != null) { Log(why, "bad"); return false; }
            var set = MonPhoBan.KxSet(id);
            if (set != null)
            {
                // Huy chương, giày, phi phong Kim Xà 6, 7 sao: bốc đều một trong ba của bậc (KxRng)
                TakeGoods(id, MonPhoBan.HC_GHEP);
                var it = KimXa.Make(KimXa.Piece(set[(int)KxRng.Int(0, set.Length - 1)]), C.NextId++, KxRng); it.Bind = true; C.Bag.Add(it);
                Emit(new LootEvent { Kind = "item", Text = Items.ItemName(it), Q = it.Q });
                Log($"Trùng luyện {Js.Grp(MonPhoBan.HC_GHEP)} {ItemLooks.Goods(id).Name} thành {Items.ItemName(it)}.", "good"); Rev++; return true;
            }
            bool mon = id == MonPhoBan.MANH_THIEN_MON; double need = mon ? MonPhoBan.THIEN_MON_GHEP : MonPhoBan.THIEN_CANG_GHEP;
            TakeGoods(id, need); string to = mon ? TrangBiBo.KIM : TrangBiBo.CANG;
            var k = Shops.MatKey(to, true); C.Mats[k] = Math.Max(0, C.Mats[k]) + 1;
            Log($"Ghép {Js.Grp(need)} {ItemLooks.Goods(id).Name} thành 1 {ItemLooks.Goods(to)?.Name}.", "good");
            if (!mon) Log($"Người chơi {C.Name} ghép được 1 Thiên Cang Lệnh!", "ht");
            Rev++; return true;
        }

        /// <summary>Vì sao chưa dùng Tẩy Tủy linh đơn khôi phục tiềm năng k được (xisuilingdan.lua); null là được</summary>
        public string TayTuyLinhWhy(string k)
        {
            if (GoodsAll(MonPhoBan.TAY_TUY_LINH) < 1) return "Bạn không mang theo Tẩy Tủy Linh Đơn!";
            if (!Attrs.Allocatable(k)) return "Chỉ khôi phục được tiềm năng tự phân.";
            if (Testing != null) return "Đang thử võ công.";
            if (C.Attr[k] < 1) return "Hiện bạn không cần dùng Tẩy Tủy Linh Đơn!";
            return null;
        }
        /// <summary>Dùng Tẩy Tủy linh đơn: trả toàn bộ điểm đã cộng vào tiềm năng k về điểm chưa cộng (SetStrength(1 − hiện có)…)</summary>
        public bool TayTuyLinh(string k)
        {
            var why = TayTuyLinhWhy(k); if (why != null) { Log(why, "bad"); return false; }
            var c = C; double n = c.Attr[k];
            TakeGoods(MonPhoBan.TAY_TUY_LINH, 1); c.Attr[k] = 0; c.AttrPts += n; Refresh();
            Log("Bạn đã thành công khôi phục " + Attrs.ATTRS[k].Name + " (" + Js.Grp(n) + " điểm)!", "good");
            Rev++; return true;
        }

        /// <summary>
        /// Vì sao chưa dùng Thiên Thạch linh thạch cho món it được (it null là vũ khí đang cầm); null là được: đứng gần Thợ rèn Lưu, món đang mặc
        /// hay trong túi, thuộc ô có bảng cường hóa (MonPhoBan.TT_LINH_SLOTS), không phải Văn Sức, ngoại trang, món trong bộ Bát Quái, dưới +7
        /// </summary>
        public string TtLinhWhy(Item it = null)
        {
            if (GoodsAll(MonPhoBan.TT_LINH_THACH) < 1) return "Không có Thiên Thạch linh thạch.";
            if (!NearNpc(SMITH_LUU)) return "Phải đứng gần Thợ rèn Lưu.";
            it ??= C.Equip["weapon"]; if (it == null) return "Phải đang cầm vũ khí.";
            if (!IsWorn(it) && !C.Bag.Contains(it)) return "Món phải đang mặc hay nằm trong túi.";
            if (Array.IndexOf(MonPhoBan.TT_LINH_SLOTS, it.Slot) < 0 || VanSuc.Is(it) || ThoiTrang.Is(it) || BatQuai.InSuitLock(it)) return "Món này không dùng Thiên Thạch linh thạch được.";
            return it.Plus >= MonPhoBan.TT_LINH_PLUS ? $"{Items.ItemName(it)} đã +{Js.Grp(MonPhoBan.TT_LINH_PLUS)} trở lên." : null;
        }
        /// <summary>Dùng Thiên Thạch linh thạch: món it (null là vũ khí đang cầm) lên thẳng +7</summary>
        public bool TtLinh(Item it = null)
        {
            var why = TtLinhWhy(it); if (why != null) { Log(why, "bad"); return false; }
            it ??= C.Equip["weapon"]; TakeGoods(MonPhoBan.TT_LINH_THACH, 1); it.Plus = MonPhoBan.TT_LINH_PLUS; Refresh();
            Log($"Thợ rèn Lưu dùng Thiên Thạch linh thạch nâng {Items.ItemName(it)} lên +{Js.Grp(MonPhoBan.TT_LINH_PLUS)}.", "good");
            Rev++; return true;
        }

        /* ---------- Ma Đao Thạch: mài vũ khí (docs/thiet-ke/mon-pho-ban.md mục 2) ---------- */
        /// <summary>Chuỗi client LOC_KNIFE_STONE_NOTICE: chưa đặt vũ khí vào</summary>
        public const string KNIFE_PUT = "Hãy đặt vũ khí vào để tiến hành mài.";
        /// <summary>
        /// Vì sao chưa mài được vũ khí w (KItemKnife của engine, item_knife_stone.lua); null là được. Món phải là vũ khí đang cầm hay nằm trong
        /// hành trang, có mẫu JX2 và lực công gốc; cường hóa +0 tới +15; không trong trạng thái chiến đấu (GetFightState của server: chưa quá
        /// Jx2Combat.STAMINA_FIGHT_T giây từ đòn cuối, không bắt buộc ở thành); đủ đá đúng loại, số viên và vàng của bảng item_knife_stone.txt
        /// </summary>
        public string KnifeWhy(Item w)
        {
            var c = C; if (w == null || (w != c.Equip["weapon"] && !c.Bag.Contains(w))) return KNIFE_PUT;
            var t = Jx2Items.Get(w.T);
            if (w.Slot != "weapon" || t == null || !Items.HasJx2Base(w) || !(t.PMax > 0 || t.MMax > 0)) return "Chỉ mài được vũ khí có lực công gốc.";
            if (!MonPhoBan.KnifeCost(w.Plus, out string stone, out double n, out double vang)) return $"Vũ khí cường hóa từ +{Js.Grp(MonPhoBan.KNIFE_PLUS_MAX + 1)} trở lên không mài được.";
            if (Testing != null) return "Đang thử võ công.";
            if (Dead) return "Đang trọng thương.";
            if (CombatT <= Jx2Combat.STAMINA_FIGHT_T) return "Hiện tại không thể sử dụng đạo cụ này.";
            double have = GoodsAll(stone); if (have < n) return $"Cần {Js.Grp(n)} {ItemLooks.Goods(stone).Name} (có {Js.Grp(have)}).";
            double m = TrangBiBo.Money(vang); if (c.Money < m) return "Không đủ tiền (cần " + Economy.Money(m) + ").";
            return null;
        }
        /// <summary>
        /// Mài vũ khí w: trừ đá (viên khóa trước) và vàng, rồi gieo lại bốn đầu lực công gốc theo năm dải của engine (Items.KnifeReroll) bằng RNG
        /// riêng theo id món và số lần đã mài (c.Mats[K_KNIFE_N]); giữ cường hóa, dòng thuộc tính, khóa, lỗ đá quý
        /// </summary>
        public bool Knife(Item w)
        {
            var why = KnifeWhy(w); if (why != null) { Log(why, "bad"); return false; }
            var c = C; var t = Jx2Items.Get(w.T); MonPhoBan.KnifeCost(w.Plus, out string stone, out double n, out double vang);
            TakeGoods(stone, n); c.Money -= TrangBiBo.Money(vang);
            double k = Math.Max(0, c.Mats[MonPhoBan.K_KNIFE_N]); c.Mats[MonPhoBan.K_KNIFE_N] = k + 1;
            var a = Items.Jx2Of(w);
            Items.KnifeReroll(w, t, new Rng(w.Id * 7919 + 31 + MonPhoBan.KNIFE_SEED_K * (k + 1)));
            var b = Items.Jx2Of(w); Refresh();
            string Span(double lo, double hi) => Js.Grp(lo) + "-" + Js.Grp(hi);
            Log($"Mài {Items.ItemName(w)}: ngoại công {Span(a.PMin, a.PMax)} thành {Span(b.PMin, b.PMax)}" + (b.MMax > 0 || a.MMax > 0 ? $", nội công {Span(a.MMin, a.MMax)} thành {Span(b.MMin, b.MMax)}." : "."), "good");
            Rev++; return true;
        }
        /// <summary>
        /// Lực công (đã cường hóa, như Items.Jx2Of) thấp nhất và cao nhất mà lần mài tới có thể ra cho vũ khí w, theo bảng mẫu; null khi không phải
        /// vũ khí có mẫu JX2; đồ [Vô] tính theo mẫu nhân VO_K như lần mài (Items.KnifeBase). Cao nhất là chuỗi LOC_KNIFE_STONE_WEAPON_ATK của client
        /// </summary>
        public static (Items.Jx2Stat Lo, Items.Jx2Stat Hi)? KnifeRange(Item w)
        {
            var t = w == null ? null : Jx2Items.Get(w.T); if (t == null || w.Slot != "weapon") return null;
            Items.Jx2Stat At(bool hi)
            {
                double S(double v, double cur) { if (!(v > 0)) return cur; var sp = Items.KnifeSpan(Items.KnifeBase(w, v)); return hi ? sp.Hi : sp.Lo; }
                var x = new Item { Slot = "weapon", Plus = w.Plus, PMin = S(t.PMin, w.PMin), PMax = S(t.PMax, w.PMax), MMin = S(t.MMin, w.MMin), MMax = S(t.MMax, w.MMax) };
                if (x.PMax > 0 && x.PMin > x.PMax) x.PMin = x.PMax;
                if (x.MMax > 0 && x.MMin > x.MMax) x.MMin = x.MMax;
                return Items.Jx2Of(x);
            }
            return (At(false), At(true));
        }

        /// <summary>Bình thuốc của bảng thưởng ("hm:4": dòng, cấp − 1 của Economy.POTS; nhiều phần cách nhau bằng dấu phẩy) cộng n bình mỗi phần</summary>
        void GivePots(string spec, double n, string from)
        {
            foreach (var part in spec.Split(','))
            {
                var kv = part.Split(':'); string k = kv[0]; int t = int.Parse(kv[1]); var d = Economy.Pot(k, t); if (d == null) continue;
                Chars.PotRowOf(C, k)[t] += n;
                Log($"{from}: nhận được {Js.Grp(n)} {d.Name}.", "good");
            }
        }
    }
}
