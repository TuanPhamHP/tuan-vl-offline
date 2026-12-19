// Sinh bởi scripts/thanh-2d.py (bố cục ở cuối script), đừng sửa tay. Thành thị kiểu Bắc Tống (the-gioi-v2.md mục 3).
// Chỉ dữ liệu; không tham chiếu World hay Quests. Kind của Bld, TownProp là tên tranh trong Runtime/World/TownAtlas.cs
// ('cay' là cây của Nature2D). Tường vành đai và bốn cổng do TownView tự dựng theo Size, Wall, Gates.
using System;
using System.Collections.Generic;
using LacKiem.Core;

namespace LacKiem.Data
{
    public static class TownsV2
    {
        static double[] R(double x0, double y0, double x1, double y1) => new[] { x0, y0, x1, y1 };
        static Bld B(string id, string kind, double x0, double y0, double x1, double y1, double h, string face, List<double[]> open = null) =>
            new Bld { Id = id, Kind = kind, R = R(x0, y0, x1, y1), H = h, Face = face, Open = open };
        static TownProp P(string kind, double x, double y, double b = 0.5) => new TownProp { Kind = kind, X = x, Y = y, B = b };
        static TownGate G(double x, double y, double ry) => new TownGate { X = x, Y = y, Ry = ry };

        /// <summary>Biện Kinh: kinh đô. Ngự đạo bắc nam rộng, nha môn lớn phía bắc quảng trường, tửu lầu hai tầng, nhiều cờ đỏ, bài phường</summary>
        static TownDef Bienkinh()
        {
            var t = new TownDef { Id = "bienkinh", Size = 72, Style = "tong", Entry = new Pt(36.5, 36.5), Wall = 2 };
            t.Blds.AddRange(new[]
            {
                B("nhamon_0", "nhamon", 25, 21, 33, 27, 4.8, "s"),
                B("tuulau_1", "tuulau", 39, 22, 45, 27, 5.9, "s"),
                B("mieu_2", "mieu", 60, 18, 66, 23, 5.4, "s"),
                B("day_a_3", "day_a", 17, 30, 23, 33, 3.4, "s"),
                B("nha_a_4", "nha_a", 23, 30, 27, 33, 3.3, "s"),
                B("nha_c_5", "nha_c", 5, 30, 9, 33, 3.3, "s"),
                B("nha_b_6", "nha_b", 9, 30, 13, 33, 3.3, "s"),
                B("day_b_7", "day_b", 45, 30, 51, 33, 3.4, "s"),
                B("nha_c_8", "nha_c", 59, 30, 63, 33, 3.3, "s"),
                B("kho_9", "kho", 17, 45, 22, 49, 3.7, "s"),
                B("kho_10", "kho", 48, 45, 53, 49, 3.7, "s"),
                B("dinh_11", "dinh", 28, 40, 31, 43, 3.6, "s"),
                B("paifang_12", "paifang", 33, 19, 39, 20, 3.6, "s", new List<double[]> { R(34, 19, 38, 20) }),
                B("nha_c_13", "nha_c", 5, 5, 9, 8, 3.3, "n"),
                B("nha_a_14", "nha_a", 9, 5, 13, 8, 3.3, "n"),
                B("nha_c_15", "nha_c", 17, 5, 21, 8, 3.3, "n"),
                B("nha_b_16", "nha_b", 21, 5, 25, 8, 3.3, "n"),
                B("nha_a_17", "nha_a", 25, 5, 29, 8, 3.3, "n"),
                B("nha_c_18", "nha_c", 29, 5, 33, 8, 3.3, "n"),
                B("nha_c_19", "nha_c", 39, 5, 43, 8, 3.3, "n"),
                B("day_b_20", "day_b", 43, 5, 49, 8, 3.4, "n"),
                B("nha_a_21", "nha_a", 49, 5, 53, 8, 3.3, "n"),
                B("nha_b_22", "nha_b", 59, 5, 63, 8, 3.3, "n"),
                B("nha_b_23", "nha_b", 63, 5, 67, 8, 3.3, "n"),
                B("nha_a_24", "nha_a", 5, 11, 9, 14, 3.3, "s"),
                B("nha_b_25", "nha_b", 9, 11, 13, 14, 3.3, "s"),
                B("day_a_26", "day_a", 17, 11, 23, 14, 3.4, "s"),
                B("day_b_27", "day_b", 23, 11, 29, 14, 3.4, "s"),
                B("nha_a_28", "nha_a", 29, 11, 33, 14, 3.3, "s"),
                B("nha_b_29", "nha_b", 39, 11, 43, 14, 3.3, "s"),
                B("day_b_30", "day_b", 43, 11, 49, 14, 3.4, "s"),
                B("day_a_31", "day_a", 49, 11, 55, 14, 3.4, "s"),
                B("nha_b_32", "nha_b", 59, 11, 63, 14, 3.3, "s"),
                B("nha_b_33", "nha_b", 63, 11, 67, 14, 3.3, "s"),
                B("nha_b_34", "nha_b", 5, 17, 9, 20, 3.3, "n"),
                B("nha_a_35", "nha_a", 9, 17, 13, 20, 3.3, "n"),
                B("nha_a_36", "nha_a", 17, 17, 21, 20, 3.3, "n"),
                B("nha_c_37", "nha_c", 21, 17, 25, 20, 3.3, "n"),
                B("nha_c_38", "nha_c", 45, 17, 49, 20, 3.3, "n"),
                B("day_b_39", "day_b", 49, 17, 55, 20, 3.4, "n"),
                B("nha_b_40", "nha_b", 5, 24, 9, 27, 3.3, "n"),
                B("nha_b_41", "nha_b", 9, 24, 13, 27, 3.3, "n"),
                B("nha_a_42", "nha_a", 17, 24, 21, 27, 3.3, "n"),
                B("nha_b_43", "nha_b", 21, 24, 25, 27, 3.3, "n"),
                B("day_b_44", "day_b", 45, 24, 51, 27, 3.4, "n"),
                B("nha_a_45", "nha_a", 51, 24, 55, 27, 3.3, "n"),
                B("nha_b_46", "nha_b", 51, 30, 55, 33, 3.3, "s"),
                B("nha_a_47", "nha_a", 63, 30, 67, 33, 3.3, "s"),
                B("nha_c_48", "nha_c", 5, 39, 9, 42, 3.3, "n"),
                B("nha_a_49", "nha_a", 9, 39, 13, 42, 3.3, "n"),
                B("day_a_50", "day_a", 17, 39, 23, 42, 3.4, "n"),
                B("nha_b_51", "nha_b", 23, 39, 27, 42, 3.3, "n"),
                B("nha_a_52", "nha_a", 45, 39, 49, 42, 3.3, "n"),
                B("day_a_53", "day_a", 49, 39, 55, 42, 3.4, "n"),
                B("nha_a_54", "nha_a", 59, 39, 63, 42, 3.3, "n"),
                B("nha_b_55", "nha_b", 63, 39, 67, 42, 3.3, "n"),
                B("nha_a_56", "nha_a", 5, 45, 9, 48, 3.3, "n"),
                B("nha_b_57", "nha_b", 9, 45, 13, 48, 3.3, "n"),
                B("nha_a_58", "nha_a", 22, 45, 26, 48, 3.3, "n"),
                B("nha_a_59", "nha_a", 26, 45, 30, 48, 3.3, "n"),
                B("nha_b_60", "nha_b", 39, 45, 43, 48, 3.3, "n"),
                B("nha_c_61", "nha_c", 43, 45, 47, 48, 3.3, "n"),
                B("nha_c_62", "nha_c", 59, 45, 63, 48, 3.3, "n"),
                B("nha_b_63", "nha_b", 63, 45, 67, 48, 3.3, "n"),
                B("nha_c_64", "nha_c", 5, 52, 9, 55, 3.3, "s"),
                B("nha_c_65", "nha_c", 9, 52, 13, 55, 3.3, "s"),
                B("nha_b_66", "nha_b", 17, 52, 21, 55, 3.3, "s"),
                B("nha_c_67", "nha_c", 21, 52, 25, 55, 3.3, "s"),
                B("nha_b_68", "nha_b", 25, 52, 29, 55, 3.3, "s"),
                B("nha_a_69", "nha_a", 29, 52, 33, 55, 3.3, "s"),
                B("nha_c_70", "nha_c", 39, 52, 43, 55, 3.3, "s"),
                B("nha_a_71", "nha_a", 43, 52, 47, 55, 3.3, "s"),
                B("nha_a_72", "nha_a", 47, 52, 51, 55, 3.3, "s"),
                B("nha_a_73", "nha_a", 51, 52, 55, 55, 3.3, "s"),
                B("nha_c_74", "nha_c", 59, 52, 63, 55, 3.3, "s"),
                B("nha_b_75", "nha_b", 63, 52, 67, 55, 3.3, "s"),
                B("nha_c_76", "nha_c", 5, 58, 9, 61, 3.3, "n"),
                B("nha_c_77", "nha_c", 9, 58, 13, 61, 3.3, "n"),
                B("nha_a_78", "nha_a", 17, 58, 21, 61, 3.3, "n"),
                B("nha_c_79", "nha_c", 21, 58, 25, 61, 3.3, "n"),
                B("nha_c_80", "nha_c", 25, 58, 29, 61, 3.3, "n"),
                B("nha_b_81", "nha_b", 29, 58, 33, 61, 3.3, "n"),
                B("nha_a_82", "nha_a", 39, 58, 43, 61, 3.3, "n"),
                B("nha_a_83", "nha_a", 43, 58, 47, 61, 3.3, "n"),
                B("nha_c_84", "nha_c", 47, 58, 51, 61, 3.3, "n"),
                B("nha_c_85", "nha_c", 51, 58, 55, 61, 3.3, "n"),
                B("nha_b_86", "nha_b", 59, 58, 63, 61, 3.3, "n"),
                B("nha_a_87", "nha_a", 63, 58, 67, 61, 3.3, "n"),
                B("nha_a_88", "nha_a", 5, 64, 9, 67, 3.3, "s"),
                B("nha_a_89", "nha_a", 9, 64, 13, 67, 3.3, "s"),
                B("nha_b_90", "nha_b", 17, 64, 21, 67, 3.3, "s"),
                B("day_a_91", "day_a", 21, 64, 27, 67, 3.4, "s"),
                B("nha_c_92", "nha_c", 27, 64, 31, 67, 3.3, "s"),
                B("nha_b_93", "nha_b", 39, 64, 43, 67, 3.3, "s"),
                B("day_b_94", "day_b", 43, 64, 49, 67, 3.4, "s"),
                B("nha_b_95", "nha_b", 49, 64, 53, 67, 3.3, "s"),
                B("nha_a_96", "nha_a", 59, 64, 63, 67, 3.3, "s"),
                B("nha_b_97", "nha_b", 63, 64, 67, 67, 3.3, "s"),
            });
            t.Props.AddRange(new[]
            {
                P("cay", 26.5, 18.5), P("cay", 30.5, 18.5), P("cay", 40.5, 18.5), P("cay", 43.5, 18.5), P("sutu_s", 26.5, 27.5),
                P("sutu_s", 31.5, 27.5), P("lu", 61.5, 24.5), P("chau_a", 60.5, 25.5), P("chau_a", 65.5, 25.5), P("thung", 22.5, 33.5),
                P("tu", 27.5, 33.5), P("gia", 9.5, 33.5), P("gia", 63.5, 33.5), P("co_xanh", 21.5, 49.5), P("thung", 52.5, 49.5),
                P("bang", 40.5, 28.5), P("hac", 34.5, 34.5), P("gieng", 42.5, 42.5), P("co_do", 32.5, 8.5, 0), P("co_do", 39.5, 8.5, 0),
                P("co_do", 32.5, 12.5, 0), P("co_do", 39.5, 12.5, 0), P("co_do", 32.5, 22.5, 0), P("co_do", 39.5, 22.5, 0), P("co_do", 32.5, 26.5, 0),
                P("co_do", 39.5, 26.5, 0), P("co_do", 32.5, 46.5, 0), P("co_do", 39.5, 46.5, 0), P("co_do", 32.5, 50.5, 0), P("co_do", 39.5, 50.5, 0),
                P("co_do", 32.5, 54.5, 0), P("co_do", 39.5, 54.5, 0), P("co_do", 32.5, 60.5, 0), P("co_do", 39.5, 60.5, 0), P("co_do", 27.5, 44.5, 0),
                P("co_do", 44.5, 27.5, 0), P("co_do", 44.5, 44.5, 0), P("co_do", 27.5, 36.5, 0), P("co_do", 44.5, 35.5, 0), P("chau_b", 28.5, 33.5),
                P("chau_b", 43.5, 38.5), P("sap_a", 30.5, 36.5), P("sap_a", 41.5, 35.5), P("den", 33.5, 6.5), P("den", 38.5, 6.5),
                P("den", 6.5, 38.5), P("den", 33.5, 12.5), P("den", 38.5, 12.5), P("den", 12.5, 38.5), P("den", 33.5, 18.5),
                P("den", 38.5, 18.5), P("den", 18.5, 33.5), P("den", 18.5, 38.5), P("den", 33.5, 24.5), P("den", 38.5, 24.5),
                P("den", 24.5, 38.5), P("den", 33.5, 48.5), P("den", 38.5, 48.5), P("den", 48.5, 38.5), P("den", 33.5, 54.5),
                P("den", 38.5, 54.5), P("den", 54.5, 33.5), P("den", 54.5, 38.5), P("den", 33.5, 60.5), P("den", 38.5, 60.5),
                P("den", 60.5, 38.5), P("den", 33.5, 66.5), P("den", 38.5, 66.5), P("den", 66.5, 33.5), P("den", 66.5, 38.5),
                P("xe", 37.5, 62.5), P("chau_b", 53.5, 5.5), P("chau_a", 53.5, 6.5), P("chau_b", 53.5, 7.5), P("chau_b", 54.5, 5.5),
                P("chau_a", 54.5, 6.5), P("chau_b", 54.5, 7.5), P("chau_b", 47.5, 45.5), P("chau_a", 47.5, 46.5), P("chau_b", 47.5, 47.5),
                P("chau_b", 53.5, 45.5), P("chau_a", 53.5, 46.5), P("chau_b", 53.5, 47.5), P("chau_b", 54.5, 45.5), P("chau_a", 54.5, 46.5),
                P("chau_b", 54.5, 47.5), P("chau_b", 31.5, 64.5), P("chau_a", 31.5, 65.5), P("chau_b", 31.5, 66.5), P("chau_b", 32.5, 64.5),
                P("chau_a", 32.5, 65.5), P("chau_b", 32.5, 66.5), P("chau_b", 53.5, 64.5), P("chau_a", 53.5, 65.5), P("chau_b", 53.5, 66.5),
                P("chau_b", 54.5, 64.5), P("chau_a", 54.5, 65.5), P("chau_b", 54.5, 66.5),
            });
            t.Roads.AddRange(new[] { R(33, 2, 39, 70), R(2, 33, 70, 39), R(13, 2, 17, 70), R(55, 2, 59, 70), R(2, 14, 70, 17), R(2, 55, 70, 58), R(2, 2, 70, 5), R(2, 67, 70, 70), R(2, 2, 5, 70), R(67, 2, 70, 70), R(27, 27, 45, 45), R(59, 17, 67, 27) });
            t.Plazas.AddRange(new[] { R(27, 27, 45, 45), R(59, 17, 67, 27) });
            t.Gates.AddRange(new[] { G(36, 1, 0), G(36, 71, Math.PI), G(1, 36, Math.PI / 2), G(71, 36, -Math.PI / 2) });
            t.Spots["duoc_diem"] = new Pt(25.5, 33.5); t.Spots["binh_khi"] = new Pt(7.5, 33.5); t.Spots["tap_hoa"] = new Pt(20.5, 33.5); t.Spots["y_phuc"] = new Pt(11.5, 33.5);
            t.Spots["trang_suc"] = new Pt(48.5, 33.5); t.Spots["tuu_lau"] = new Pt(42.5, 27.5); t.Spots["tieu_cuc"] = new Pt(19.5, 49.5); t.Spots["thu_kho"] = new Pt(50.5, 49.5);
            t.Spots["vo_su"] = new Pt(61.5, 33.5); t.Spots["nha_mon"] = new Pt(29.5, 28.5); t.Spots["bang_cao_thi"] = new Pt(40.5, 29.5); t.Spots["xa_phu"] = new Pt(36.5, 62.5);
            t.Spots["su_gia"] = new Pt(31.5, 39.5); t.Spots["cong_bac"] = new Pt(36.5, 6.5); t.Spots["cong_nam"] = new Pt(36.5, 64.5); t.Spots["cong_dong"] = new Pt(64.5, 36.5);
            t.Spots["cong_tay"] = new Pt(6.5, 36.5); t.Spots["quang_truong_1"] = new Pt(30.5, 32.5); t.Spots["quang_truong_2"] = new Pt(36.5, 29.5); t.Spots["quang_truong_3"] = new Pt(42.5, 32.5);
            t.Spots["quang_truong_4"] = new Pt(33.5, 41.5); t.Spots["quang_truong_5"] = new Pt(36.5, 43.5); t.Spots["quang_truong_6"] = new Pt(41.5, 40.5); t.Spots["mieu"] = new Pt(63.5, 23.5);
            t.Spots["hem_1"] = new Pt(9.5, 9.5); t.Spots["hem_2"] = new Pt(48.5, 22.5); t.Spots["hem_3"] = new Pt(22.5, 50.5); t.Spots["hem_4"] = new Pt(62.5, 62.5);
            return t;
        }

        /// <summary>Thành Đô: đất Thục. Nhiều cây và trúc, miếu và tháp ở phía đông, quảng trường có đình, giếng</summary>
        static TownDef Thanhdo()
        {
            var t = new TownDef { Id = "thanhdo", Size = 72, Style = "tong", Entry = new Pt(36.5, 36.5), Wall = 2 };
            t.Blds.AddRange(new[]
            {
                B("tuulau_0", "tuulau", 27, 22, 33, 27, 5.9, "s"),
                B("nhamon_1", "nhamon", 39, 21, 47, 27, 4.8, "s"),
                B("mieu_2", "mieu", 60, 24, 66, 29, 5.4, "s"),
                B("thap_3", "thap", 61, 18, 64, 21, 8.3, "s"),
                B("nha_a_4", "nha_a", 17, 30, 21, 33, 3.3, "s"),
                B("day_b_5", "day_b", 21, 30, 27, 33, 3.4, "s"),
                B("nha_b_6", "nha_b", 5, 30, 9, 33, 3.3, "s"),
                B("nha_a_7", "nha_a", 9, 30, 13, 33, 3.3, "s"),
                B("nha_c_8", "nha_c", 45, 30, 49, 33, 3.3, "s"),
                B("day_a_9", "day_a", 49, 30, 55, 33, 3.4, "s"),
                B("kho_10", "kho", 45, 45, 50, 49, 3.7, "s"),
                B("kho_11", "kho", 22, 45, 27, 49, 3.7, "s"),
                B("dinh_12", "dinh", 40, 40, 43, 43, 3.6, "s"),
                B("nha_b_13", "nha_b", 5, 5, 9, 8, 3.3, "n"),
                B("nha_c_14", "nha_c", 9, 5, 13, 8, 3.3, "n"),
                B("nha_a_15", "nha_a", 17, 5, 21, 8, 3.3, "n"),
                B("day_b_16", "day_b", 21, 5, 27, 8, 3.4, "n"),
                B("nha_b_17", "nha_b", 27, 5, 31, 8, 3.3, "n"),
                B("day_b_18", "day_b", 39, 5, 45, 8, 3.4, "n"),
                B("day_b_19", "day_b", 45, 5, 51, 8, 3.4, "n"),
                B("nha_a_20", "nha_a", 51, 5, 55, 8, 3.3, "n"),
                B("nha_a_21", "nha_a", 59, 5, 63, 8, 3.3, "n"),
                B("nha_b_22", "nha_b", 63, 5, 67, 8, 3.3, "n"),
                B("nha_c_23", "nha_c", 5, 11, 9, 14, 3.3, "s"),
                B("nha_c_24", "nha_c", 9, 11, 13, 14, 3.3, "s"),
                B("nha_c_25", "nha_c", 17, 11, 21, 14, 3.3, "s"),
                B("nha_b_26", "nha_b", 21, 11, 25, 14, 3.3, "s"),
                B("nha_b_27", "nha_b", 25, 11, 29, 14, 3.3, "s"),
                B("nha_b_28", "nha_b", 29, 11, 33, 14, 3.3, "s"),
                B("day_b_29", "day_b", 39, 11, 45, 14, 3.4, "s"),
                B("nha_c_30", "nha_c", 45, 11, 49, 14, 3.3, "s"),
                B("nha_c_31", "nha_c", 49, 11, 53, 14, 3.3, "s"),
                B("nha_a_32", "nha_a", 59, 11, 63, 14, 3.3, "s"),
                B("nha_b_33", "nha_b", 63, 11, 67, 14, 3.3, "s"),
                B("nha_b_34", "nha_b", 5, 17, 9, 20, 3.3, "n"),
                B("nha_b_35", "nha_b", 9, 17, 13, 20, 3.3, "n"),
                B("nha_b_36", "nha_b", 17, 17, 21, 20, 3.3, "n"),
                B("day_a_37", "day_a", 21, 17, 27, 20, 3.4, "n"),
                B("nha_a_38", "nha_a", 47, 17, 51, 20, 3.3, "n"),
                B("nha_c_39", "nha_c", 51, 17, 55, 20, 3.3, "n"),
                B("nha_a_40", "nha_a", 5, 24, 9, 27, 3.3, "n"),
                B("nha_a_41", "nha_a", 9, 24, 13, 27, 3.3, "n"),
                B("day_a_42", "day_a", 17, 24, 23, 27, 3.4, "n"),
                B("nha_a_43", "nha_a", 23, 24, 27, 27, 3.3, "n"),
                B("nha_a_44", "nha_a", 47, 24, 51, 27, 3.3, "n"),
                B("nha_a_45", "nha_a", 51, 24, 55, 27, 3.3, "n"),
                B("nha_a_46", "nha_a", 5, 39, 9, 42, 3.3, "n"),
                B("nha_b_47", "nha_b", 9, 39, 13, 42, 3.3, "n"),
                B("day_a_48", "day_a", 17, 39, 23, 42, 3.4, "n"),
                B("nha_c_49", "nha_c", 23, 39, 27, 42, 3.3, "n"),
                B("nha_a_50", "nha_a", 45, 39, 49, 42, 3.3, "n"),
                B("day_a_51", "day_a", 49, 39, 55, 42, 3.4, "n"),
                B("nha_b_52", "nha_b", 59, 39, 63, 42, 3.3, "n"),
                B("nha_c_53", "nha_c", 63, 39, 67, 42, 3.3, "n"),
                B("nha_b_54", "nha_b", 5, 45, 9, 48, 3.3, "n"),
                B("nha_a_55", "nha_a", 9, 45, 13, 48, 3.3, "n"),
                B("nha_b_56", "nha_b", 17, 45, 21, 48, 3.3, "n"),
                B("day_b_57", "day_b", 27, 45, 33, 48, 3.4, "n"),
                B("nha_a_58", "nha_a", 39, 45, 43, 48, 3.3, "n"),
                B("nha_b_59", "nha_b", 50, 45, 54, 48, 3.3, "n"),
                B("nha_a_60", "nha_a", 59, 45, 63, 48, 3.3, "n"),
                B("nha_c_61", "nha_c", 63, 45, 67, 48, 3.3, "n"),
                B("nha_a_62", "nha_a", 5, 52, 9, 55, 3.3, "s"),
                B("nha_b_63", "nha_b", 9, 52, 13, 55, 3.3, "s"),
                B("day_b_64", "day_b", 17, 52, 23, 55, 3.4, "s"),
                B("day_a_65", "day_a", 23, 52, 29, 55, 3.4, "s"),
                B("nha_a_66", "nha_a", 29, 52, 33, 55, 3.3, "s"),
                B("nha_b_67", "nha_b", 39, 52, 43, 55, 3.3, "s"),
                B("nha_a_68", "nha_a", 43, 52, 47, 55, 3.3, "s"),
                B("nha_a_69", "nha_a", 47, 52, 51, 55, 3.3, "s"),
                B("nha_c_70", "nha_c", 51, 52, 55, 55, 3.3, "s"),
                B("nha_b_71", "nha_b", 59, 52, 63, 55, 3.3, "s"),
                B("nha_a_72", "nha_a", 63, 52, 67, 55, 3.3, "s"),
                B("nha_a_73", "nha_a", 5, 58, 9, 61, 3.3, "n"),
                B("nha_c_74", "nha_c", 9, 58, 13, 61, 3.3, "n"),
                B("nha_b_75", "nha_b", 17, 58, 21, 61, 3.3, "n"),
                B("nha_b_76", "nha_b", 21, 58, 25, 61, 3.3, "n"),
                B("nha_a_77", "nha_a", 25, 58, 29, 61, 3.3, "n"),
                B("nha_b_78", "nha_b", 29, 58, 33, 61, 3.3, "n"),
                B("nha_a_79", "nha_a", 39, 58, 43, 61, 3.3, "n"),
                B("day_b_80", "day_b", 43, 58, 49, 61, 3.4, "n"),
                B("nha_b_81", "nha_b", 49, 58, 53, 61, 3.3, "n"),
                B("nha_c_82", "nha_c", 59, 58, 63, 61, 3.3, "n"),
                B("nha_c_83", "nha_c", 63, 58, 67, 61, 3.3, "n"),
                B("nha_a_84", "nha_a", 5, 64, 9, 67, 3.3, "s"),
                B("nha_c_85", "nha_c", 9, 64, 13, 67, 3.3, "s"),
                B("day_b_86", "day_b", 17, 64, 23, 67, 3.4, "s"),
                B("day_a_87", "day_a", 23, 64, 29, 67, 3.4, "s"),
                B("nha_a_88", "nha_a", 29, 64, 33, 67, 3.3, "s"),
                B("day_b_89", "day_b", 39, 64, 45, 67, 3.4, "s"),
                B("nha_c_90", "nha_c", 45, 64, 49, 67, 3.3, "s"),
                B("day_b_91", "day_b", 49, 64, 55, 67, 3.4, "s"),
                B("nha_a_92", "nha_a", 59, 64, 63, 67, 3.3, "s"),
                B("nha_a_93", "nha_a", 63, 64, 67, 67, 3.3, "s"),
            });
            t.Props.AddRange(new[]
            {
                P("truc", 28.5, 18.5), P("truc", 31.5, 18.5), P("truc", 40.5, 18.5), P("truc", 45.5, 18.5), P("sutu_s", 40.5, 27.5),
                P("sutu_s", 45.5, 27.5), P("lu", 61.5, 30.5), P("truc", 59.5, 17.5), P("truc", 65.5, 17.5), P("truc", 59.5, 22.5),
                P("truc", 66.5, 22.5), P("truc", 59.5, 31.5), P("truc", 66.5, 31.5), P("tu", 21.5, 33.5), P("thung", 26.5, 33.5),
                P("gia", 49.5, 33.5), P("co_xanh", 49.5, 49.5), P("thung", 26.5, 49.5), P("bang", 31.5, 28.5), P("gieng", 30.5, 41.5),
                P("hac", 38.5, 34.5), P("truc", 27.5, 27.5), P("truc", 44.5, 44.5), P("cay", 27.5, 44.5), P("cay", 44.5, 31.5),
                P("truc", 27.5, 31.5), P("cay", 27.5, 40.5), P("truc", 44.5, 40.5), P("cay", 35.5, 44.5), P("truc", 32.5, 8.5),
                P("cay", 39.5, 8.5), P("cay", 8.5, 32.5), P("truc", 8.5, 39.5), P("truc", 32.5, 20.5), P("cay", 39.5, 20.5),
                P("cay", 20.5, 32.5), P("truc", 20.5, 39.5), P("truc", 32.5, 26.5), P("cay", 39.5, 26.5), P("cay", 26.5, 32.5),
                P("truc", 26.5, 39.5), P("truc", 32.5, 46.5), P("cay", 39.5, 46.5), P("cay", 46.5, 32.5), P("truc", 46.5, 39.5),
                P("truc", 32.5, 52.5), P("cay", 39.5, 52.5), P("cay", 52.5, 32.5), P("truc", 52.5, 39.5), P("truc", 32.5, 62.5),
                P("cay", 39.5, 62.5), P("cay", 62.5, 32.5), P("truc", 62.5, 39.5), P("chau_b", 29.5, 35.5), P("chau_b", 42.5, 37.5),
                P("sap_b", 33.5, 31.5), P("den", 33.5, 6.5), P("den", 38.5, 6.5), P("den", 6.5, 38.5), P("den", 33.5, 12.5),
                P("den", 38.5, 12.5), P("den", 12.5, 38.5), P("den", 33.5, 18.5), P("den", 38.5, 18.5), P("den", 18.5, 38.5),
                P("den", 33.5, 24.5), P("den", 38.5, 24.5), P("den", 24.5, 38.5), P("den", 33.5, 48.5), P("den", 38.5, 48.5),
                P("den", 48.5, 38.5), P("den", 33.5, 54.5), P("den", 38.5, 54.5), P("den", 54.5, 33.5), P("den", 54.5, 38.5),
                P("den", 33.5, 60.5), P("den", 38.5, 60.5), P("den", 60.5, 33.5), P("den", 60.5, 38.5), P("den", 33.5, 66.5),
                P("den", 38.5, 66.5), P("den", 66.5, 33.5), P("den", 66.5, 38.5), P("xe", 37.5, 62.5), P("chau_a", 31.5, 5.5),
                P("truc", 31.5, 6.5), P("chau_a", 31.5, 7.5), P("chau_a", 32.5, 5.5), P("truc", 32.5, 6.5), P("chau_a", 32.5, 7.5),
                P("chau_a", 53.5, 11.5), P("truc", 53.5, 12.5), P("chau_a", 53.5, 13.5), P("chau_a", 54.5, 11.5), P("truc", 54.5, 12.5),
                P("chau_a", 54.5, 13.5), P("chau_a", 21.5, 45.5), P("truc", 21.5, 46.5), P("chau_a", 21.5, 47.5), P("chau_a", 43.5, 45.5),
                P("truc", 43.5, 46.5), P("chau_a", 43.5, 47.5), P("chau_a", 44.5, 45.5), P("truc", 44.5, 46.5), P("chau_a", 44.5, 47.5),
                P("chau_a", 54.5, 45.5), P("truc", 54.5, 46.5), P("chau_a", 54.5, 47.5), P("chau_a", 53.5, 58.5), P("truc", 53.5, 59.5),
                P("chau_a", 53.5, 60.5), P("chau_a", 54.5, 58.5), P("truc", 54.5, 59.5), P("chau_a", 54.5, 60.5),
            });
            t.Roads.AddRange(new[] { R(33, 2, 39, 70), R(2, 33, 70, 39), R(13, 2, 17, 70), R(55, 2, 59, 70), R(2, 14, 70, 17), R(2, 55, 70, 58), R(2, 2, 70, 5), R(2, 67, 70, 70), R(2, 2, 5, 70), R(67, 2, 70, 70), R(27, 27, 45, 45), R(59, 17, 67, 33) });
            t.Plazas.AddRange(new[] { R(27, 27, 45, 45), R(59, 17, 67, 33) });
            t.Gates.AddRange(new[] { G(36, 1, 0), G(36, 71, Math.PI), G(1, 36, Math.PI / 2), G(71, 36, -Math.PI / 2) });
            t.Spots["duoc_diem"] = new Pt(19.5, 33.5); t.Spots["binh_khi"] = new Pt(47.5, 33.5); t.Spots["tap_hoa"] = new Pt(24.5, 33.5); t.Spots["y_phuc"] = new Pt(7.5, 33.5);
            t.Spots["trang_suc"] = new Pt(11.5, 33.5); t.Spots["tuu_lau"] = new Pt(30.5, 27.5); t.Spots["tieu_cuc"] = new Pt(47.5, 49.5); t.Spots["thu_kho"] = new Pt(24.5, 49.5);
            t.Spots["vo_su"] = new Pt(52.5, 33.5); t.Spots["nha_mon"] = new Pt(43.5, 28.5); t.Spots["bang_cao_thi"] = new Pt(31.5, 29.5); t.Spots["xa_phu"] = new Pt(36.5, 62.5);
            t.Spots["su_gia"] = new Pt(39.5, 39.5); t.Spots["cong_bac"] = new Pt(36.5, 6.5); t.Spots["cong_nam"] = new Pt(36.5, 64.5); t.Spots["cong_dong"] = new Pt(64.5, 36.5);
            t.Spots["cong_tay"] = new Pt(6.5, 36.5); t.Spots["quang_truong_1"] = new Pt(30.5, 32.5); t.Spots["quang_truong_2"] = new Pt(36.5, 29.5); t.Spots["quang_truong_3"] = new Pt(42.5, 32.5);
            t.Spots["quang_truong_4"] = new Pt(33.5, 41.5); t.Spots["quang_truong_5"] = new Pt(36.5, 43.5); t.Spots["quang_truong_6"] = new Pt(37.5, 41.5); t.Spots["mieu"] = new Pt(63.5, 29.5);
            t.Spots["hem_1"] = new Pt(9.5, 9.5); t.Spots["hem_2"] = new Pt(48.5, 22.5); t.Spots["hem_3"] = new Pt(22.5, 50.5); t.Spots["hem_4"] = new Pt(62.5, 62.5);
            return t;
        }

        /// <summary>Tuyền Châu: thương cảng. Bến thuyền và kho hàng góc đông nam, chợ sạp ở quảng trường, tháp đá</summary>
        static TownDef Tuyenchau()
        {
            var t = new TownDef { Id = "tuyenchau", Size = 72, Style = "tong", Entry = new Pt(36.5, 36.5), Wall = 2 };
            t.Blds.AddRange(new[]
            {
                B("nuoc_0", "nuoc", 58, 58, 64, 64, 0.2, "s"),
                B("nuoc_1", "nuoc", 64, 58, 70, 64, 0.2, "s"),
                B("nuoc_2", "nuoc", 58, 64, 64, 70, 0.2, "s"),
                B("nuoc_3", "nuoc", 64, 64, 70, 70, 0.2, "s"),
                B("kho_4", "kho", 40, 58, 45, 62, 3.7, "s"),
                B("kho_5", "kho", 46, 58, 51, 62, 3.7, "s"),
                B("kho_6", "kho", 59, 50, 64, 54, 3.7, "s"),
                B("nhamon_7", "nhamon", 25, 21, 33, 27, 4.8, "s"),
                B("tuulau_8", "tuulau", 45, 28, 51, 33, 5.9, "s"),
                B("thap_9", "thap", 40, 28, 43, 31, 8.3, "s"),
                B("mieu_10", "mieu", 6, 18, 12, 23, 5.4, "s"),
                B("nha_a_11", "nha_a", 17, 30, 21, 33, 3.3, "s"),
                B("day_a_12", "day_a", 21, 30, 27, 33, 3.4, "s"),
                B("nha_c_13", "nha_c", 5, 30, 9, 33, 3.3, "s"),
                B("nha_b_14", "nha_b", 9, 30, 13, 33, 3.3, "s"),
                B("day_b_15", "day_b", 59, 30, 65, 33, 3.4, "s"),
                B("nha_c_16", "nha_c", 17, 45, 21, 48, 3.3, "s"),
                B("dinh_17", "dinh", 28, 40, 31, 43, 3.6, "s"),
                B("nha_a_18", "nha_a", 5, 5, 9, 8, 3.3, "n"),
                B("nha_a_19", "nha_a", 9, 5, 13, 8, 3.3, "n"),
                B("nha_a_20", "nha_a", 17, 5, 21, 8, 3.3, "n"),
                B("day_b_21", "day_b", 21, 5, 27, 8, 3.4, "n"),
                B("nha_b_22", "nha_b", 27, 5, 31, 8, 3.3, "n"),
                B("day_b_23", "day_b", 39, 5, 45, 8, 3.4, "n"),
                B("nha_a_24", "nha_a", 45, 5, 49, 8, 3.3, "n"),
                B("day_a_25", "day_a", 49, 5, 55, 8, 3.4, "n"),
                B("nha_c_26", "nha_c", 59, 5, 63, 8, 3.3, "n"),
                B("nha_a_27", "nha_a", 63, 5, 67, 8, 3.3, "n"),
                B("nha_c_28", "nha_c", 5, 11, 9, 14, 3.3, "s"),
                B("nha_b_29", "nha_b", 9, 11, 13, 14, 3.3, "s"),
                B("day_b_30", "day_b", 17, 11, 23, 14, 3.4, "s"),
                B("nha_c_31", "nha_c", 23, 11, 27, 14, 3.3, "s"),
                B("nha_b_32", "nha_b", 27, 11, 31, 14, 3.3, "s"),
                B("nha_a_33", "nha_a", 39, 11, 43, 14, 3.3, "s"),
                B("day_b_34", "day_b", 43, 11, 49, 14, 3.4, "s"),
                B("day_a_35", "day_a", 49, 11, 55, 14, 3.4, "s"),
                B("nha_c_36", "nha_c", 59, 11, 63, 14, 3.3, "s"),
                B("nha_b_37", "nha_b", 63, 11, 67, 14, 3.3, "s"),
                B("nha_a_38", "nha_a", 17, 17, 21, 20, 3.3, "n"),
                B("nha_c_39", "nha_c", 21, 17, 25, 20, 3.3, "n"),
                B("day_b_40", "day_b", 39, 17, 45, 20, 3.4, "n"),
                B("nha_a_41", "nha_a", 45, 17, 49, 20, 3.3, "n"),
                B("nha_c_42", "nha_c", 49, 17, 53, 20, 3.3, "n"),
                B("nha_a_43", "nha_a", 59, 17, 63, 20, 3.3, "n"),
                B("nha_b_44", "nha_b", 63, 17, 67, 20, 3.3, "n"),
                B("nha_b_45", "nha_b", 17, 24, 21, 27, 3.3, "n"),
                B("nha_c_46", "nha_c", 21, 24, 25, 27, 3.3, "n"),
                B("nha_c_47", "nha_c", 39, 24, 43, 27, 3.3, "n"),
                B("nha_b_48", "nha_b", 59, 24, 63, 27, 3.3, "n"),
                B("nha_a_49", "nha_a", 63, 24, 67, 27, 3.3, "n"),
                B("nha_c_50", "nha_c", 5, 39, 9, 42, 3.3, "n"),
                B("nha_b_51", "nha_b", 9, 39, 13, 42, 3.3, "n"),
                B("day_a_52", "day_a", 17, 39, 23, 42, 3.4, "n"),
                B("nha_a_53", "nha_a", 23, 39, 27, 42, 3.3, "n"),
                B("nha_c_54", "nha_c", 45, 39, 49, 42, 3.3, "n"),
                B("nha_a_55", "nha_a", 49, 39, 53, 42, 3.3, "n"),
                B("nha_b_56", "nha_b", 59, 39, 63, 42, 3.3, "n"),
                B("nha_a_57", "nha_a", 63, 39, 67, 42, 3.3, "n"),
                B("nha_a_58", "nha_a", 5, 45, 9, 48, 3.3, "n"),
                B("nha_b_59", "nha_b", 9, 45, 13, 48, 3.3, "n"),
                B("day_a_60", "day_a", 21, 45, 27, 48, 3.4, "n"),
                B("nha_c_61", "nha_c", 27, 45, 31, 48, 3.3, "n"),
                B("nha_c_62", "nha_c", 39, 45, 43, 48, 3.3, "n"),
                B("day_a_63", "day_a", 43, 45, 49, 48, 3.4, "n"),
                B("day_a_64", "day_a", 49, 45, 55, 48, 3.4, "n"),
                B("nha_b_65", "nha_b", 5, 52, 9, 55, 3.3, "s"),
                B("nha_a_66", "nha_a", 9, 52, 13, 55, 3.3, "s"),
                B("nha_a_67", "nha_a", 17, 52, 21, 55, 3.3, "s"),
                B("nha_c_68", "nha_c", 21, 52, 25, 55, 3.3, "s"),
                B("nha_c_69", "nha_c", 25, 52, 29, 55, 3.3, "s"),
                B("nha_a_70", "nha_a", 29, 52, 33, 55, 3.3, "s"),
                B("day_a_71", "day_a", 39, 52, 45, 55, 3.4, "s"),
                B("day_b_72", "day_b", 45, 52, 51, 55, 3.4, "s"),
                B("nha_a_73", "nha_a", 51, 52, 55, 55, 3.3, "s"),
                B("nha_c_74", "nha_c", 5, 58, 9, 61, 3.3, "n"),
                B("nha_c_75", "nha_c", 9, 58, 13, 61, 3.3, "n"),
                B("nha_c_76", "nha_c", 17, 58, 21, 61, 3.3, "n"),
                B("day_b_77", "day_b", 21, 58, 27, 61, 3.4, "n"),
                B("nha_a_78", "nha_a", 27, 58, 31, 61, 3.3, "n"),
                B("nha_c_79", "nha_c", 5, 64, 9, 67, 3.3, "s"),
                B("nha_a_80", "nha_a", 9, 64, 13, 67, 3.3, "s"),
                B("nha_a_81", "nha_a", 17, 64, 21, 67, 3.3, "s"),
                B("day_b_82", "day_b", 21, 64, 27, 67, 3.4, "s"),
                B("day_b_83", "day_b", 27, 64, 33, 67, 3.4, "s"),
            });
            t.Props.AddRange(new[]
            {
                P("thuyen", 61.5, 62, 0), P("thuyen", 66, 66.5, 0), P("thuyen", 60, 67.5, 0), P("thung", 44.5, 62.5), P("co_xanh", 50.5, 62.5),
                P("thung", 41.5, 64.5), P("thung", 45.5, 65.5), P("thung", 52.5, 63.5), P("thung", 56.5, 60.5), P("thung", 56.5, 64.5),
                P("sap_a", 49.5, 65.5), P("sap_b", 53.5, 59.5), P("sutu_s", 26.5, 27.5), P("sutu_s", 31.5, 27.5), P("lu", 7.5, 24.5),
                P("tu", 21.5, 33.5), P("gia", 9.5, 33.5), P("gia", 21.5, 48.5), P("bang", 36.5, 27.5), P("sap_a", 39.5, 40.5),
                P("sap_b", 43.5, 40.5), P("sap_a", 39.5, 43.5), P("sap_b", 43.5, 43.5), P("sap_a", 30.5, 30.5), P("sap_b", 30.5, 34.5),
                P("sap_a", 28.5, 37.5), P("sap_b", 43.5, 34.5), P("gieng", 34.5, 42.5), P("co_xanh", 39.5, 27.5, 0), P("co_xanh", 44.5, 44.5, 0),
                P("den", 33.5, 6.5), P("den", 38.5, 6.5), P("den", 6.5, 38.5), P("den", 33.5, 12.5), P("den", 38.5, 12.5),
                P("den", 12.5, 38.5), P("den", 33.5, 18.5), P("den", 38.5, 18.5), P("den", 18.5, 38.5), P("den", 33.5, 24.5),
                P("den", 38.5, 24.5), P("den", 24.5, 38.5), P("den", 33.5, 48.5), P("den", 38.5, 48.5), P("den", 48.5, 38.5),
                P("den", 33.5, 54.5), P("den", 38.5, 54.5), P("den", 54.5, 33.5), P("den", 54.5, 38.5), P("den", 33.5, 60.5),
                P("den", 38.5, 60.5), P("den", 60.5, 33.5), P("den", 60.5, 38.5), P("den", 33.5, 66.5), P("den", 38.5, 66.5),
                P("den", 66.5, 33.5), P("den", 66.5, 38.5), P("xe", 37.5, 62.5), P("chau_b", 31.5, 5.5), P("thung", 31.5, 6.5),
                P("chau_b", 31.5, 7.5), P("chau_b", 32.5, 5.5), P("thung", 32.5, 6.5), P("chau_b", 32.5, 7.5), P("chau_b", 31.5, 11.5),
                P("thung", 31.5, 12.5), P("chau_b", 31.5, 13.5), P("chau_b", 32.5, 11.5), P("thung", 32.5, 12.5), P("chau_b", 32.5, 13.5),
                P("chau_b", 53.5, 17.5), P("thung", 53.5, 18.5), P("chau_b", 53.5, 19.5), P("chau_b", 54.5, 17.5), P("thung", 54.5, 18.5),
                P("chau_b", 54.5, 19.5), P("chau_b", 43.5, 24.5), P("thung", 43.5, 25.5), P("chau_b", 43.5, 26.5), P("chau_b", 44.5, 24.5),
                P("thung", 44.5, 25.5), P("chau_b", 44.5, 26.5), P("chau_b", 65.5, 30.5), P("thung", 65.5, 31.5), P("chau_b", 65.5, 32.5),
                P("chau_b", 66.5, 30.5), P("thung", 66.5, 31.5), P("chau_b", 66.5, 32.5), P("chau_b", 53.5, 39.5), P("thung", 53.5, 40.5),
                P("chau_b", 53.5, 41.5), P("chau_b", 54.5, 39.5), P("thung", 54.5, 40.5), P("chau_b", 54.5, 41.5), P("chau_b", 31.5, 45.5),
                P("thung", 31.5, 46.5), P("chau_b", 31.5, 47.5), P("chau_b", 32.5, 45.5), P("thung", 32.5, 46.5), P("chau_b", 32.5, 47.5),
                P("chau_b", 31.5, 58.5), P("thung", 31.5, 59.5), P("chau_b", 31.5, 60.5), P("chau_b", 32.5, 58.5), P("thung", 32.5, 59.5),
                P("chau_b", 32.5, 60.5),
            });
            t.Roads.AddRange(new[] { R(33, 2, 39, 70), R(2, 33, 70, 39), R(13, 2, 17, 70), R(55, 2, 59, 70), R(2, 14, 70, 17), R(2, 55, 70, 58), R(2, 2, 70, 5), R(2, 67, 70, 70), R(2, 2, 5, 70), R(67, 2, 70, 70), R(27, 27, 45, 45), R(39, 58, 55, 67), R(5, 17, 13, 27) });
            t.Plazas.AddRange(new[] { R(27, 27, 45, 45), R(39, 58, 55, 67), R(5, 17, 13, 27) });
            t.Gates.AddRange(new[] { G(36, 1, 0), G(36, 71, Math.PI), G(1, 36, Math.PI / 2), G(71, 36, -Math.PI / 2) });
            t.Spots["duoc_diem"] = new Pt(19.5, 33.5); t.Spots["binh_khi"] = new Pt(7.5, 33.5); t.Spots["tap_hoa"] = new Pt(62.5, 33.5); t.Spots["y_phuc"] = new Pt(11.5, 33.5);
            t.Spots["trang_suc"] = new Pt(24.5, 33.5); t.Spots["tuu_lau"] = new Pt(48.5, 33.5); t.Spots["tieu_cuc"] = new Pt(48.5, 62.5); t.Spots["thu_kho"] = new Pt(42.5, 62.5);
            t.Spots["vo_su"] = new Pt(19.5, 48.5); t.Spots["nha_mon"] = new Pt(29.5, 28.5); t.Spots["bang_cao_thi"] = new Pt(36.5, 28.5); t.Spots["xa_phu"] = new Pt(36.5, 62.5);
            t.Spots["su_gia"] = new Pt(31.5, 39.5); t.Spots["cong_bac"] = new Pt(36.5, 6.5); t.Spots["cong_nam"] = new Pt(36.5, 64.5); t.Spots["cong_dong"] = new Pt(64.5, 36.5);
            t.Spots["cong_tay"] = new Pt(6.5, 36.5); t.Spots["quang_truong_1"] = new Pt(30.5, 32.5); t.Spots["quang_truong_2"] = new Pt(36.5, 29.5); t.Spots["quang_truong_3"] = new Pt(42.5, 32.5);
            t.Spots["quang_truong_4"] = new Pt(33.5, 41.5); t.Spots["quang_truong_5"] = new Pt(36.5, 43.5); t.Spots["quang_truong_6"] = new Pt(41.5, 38.5); t.Spots["mieu"] = new Pt(9.5, 23.5);
            t.Spots["hem_1"] = new Pt(9.5, 9.5); t.Spots["hem_2"] = new Pt(48.5, 22.5); t.Spots["hem_3"] = new Pt(22.5, 50.5); t.Spots["hem_4"] = new Pt(62.5, 48.5);
            return t;
        }

        public static readonly List<TownDef> ALL = new List<TownDef> { Bienkinh(), Thanhdo(), Tuyenchau() };
    }
}
