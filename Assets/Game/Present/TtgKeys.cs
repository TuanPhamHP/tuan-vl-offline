// Khóa tranh Tiểu Thế Giới bản 2 mà giao diện dùng (tên tệp trong Pack2, không đuôi), để test TtgPack2Tests soát đủ tệp. Khóa cố định
// liệt kê ở CO_DINH; khóa sinh từ dữ liệu luật (cây, đan, linh thú, kỹ năng, khoáng, sản vật, thần thông, cảnh) ở TuDuLieu. Giao diện
// thêm tranh cố định mới thì thêm tên vào CO_DINH cùng commit. Tranh luật đã cần mà agent thiết kế chưa vẽ nằm ở CHO_TRANH.
using System;
using System.Collections.Generic;
using LacKiem.Data;

namespace LacKiem.Present
{
    public static class TtgKeys
    {
        /// <summary>Tranh cố định: khung, nút, icon tiền, ô ruộng, cảnh trong của màn tính năng, hiệu ứng nhỏ</summary>
        public static readonly string[] CO_DINH =
        {
            // khung nút hình (mục 8), nút Tên khu trên map
            "khung_nut", "khung_nut_chinh", "nut_ten_khu",
            // nút hình trong màn tính năng
            "nut_ban", "nut_bon", "nut_cho_an", "nut_cong", "nut_dao", "nut_gieo", "nut_hoa", "nut_kho", "nut_lo", "nut_luyen", "nut_nang",
            "nut_ngo", "nut_nho", "nut_ren", "nut_thu", "nut_tu_cho_an", "nut_tui", "nut_uong",
            // tiền, vật liệu, thẻ Tiềm năng
            "tien_nguyen_khi", "tien_ban_nguyen", "tinh_thiet", "the_tiem_nang",
            // ruộng, máng, hiệu ứng nhỏ, mưa
            "o_ruong", "o_ruong_khoa", "cay_mam", "sau_benh", "mang_0", "mang_1", "zzz", "may_len_cap", "huy_hieu_cap", "an_luoi", "mua",
            // cảnh trong của 9 màn tính năng và màn Tiềm năng
            "trong_dien_loi", "trong_tiem_nang", "trong_dan_phong", "trong_linh_dien", "trong_to_linh_thu", "trong_linh_suc_vien", "trong_mo",
            "trong_kho", "trong_ben", "trong_khi_phuong",
        };

        /// <summary>
        /// Tranh mà luật đã cần nhưng agent thiết kế chưa vẽ: giao diện có đường lùi (không đòi tệp), test soát tệp bỏ qua. Có tệp trong Pack2
        /// thì xóa tên khỏi đây cùng commit thêm tranh (do_giao có từ 30/12/2026, PR #28)
        /// </summary>
        public static readonly string[] CHO_TRANH = { };
        public static bool ChoTranh(string key) => Array.IndexOf(CHO_TRANH, key) >= 0;

        /// <summary>Khung của linh thú: chân dung (không đuôi) và các khung động tác</summary>
        public static readonly string[] KHUNG_LINH_THU = { "", "_dung", "_di_0", "_di_1", "_lam", "_luoi" };

        /// <summary>Khóa sinh từ dữ liệu luật trong TheLuc</summary>
        public static IEnumerable<string> TuDuLieu()
        {
            foreach (var c in TheLuc.CROPS)
            {
                yield return "cay_" + c.Id + "_1"; yield return "cay_" + c.Id + "_2";
                yield return "duoc_" + c.Id; yield return TheLuc.SeedKey(c.Id);
            }
            foreach (var r in TheLuc.RECIPES) yield return "dan_" + r.Id;
            foreach (var k in TheLuc.KINDS) foreach (var s in KHUNG_LINH_THU) yield return "linhthu_" + k.Id + s;
            foreach (var p in TheLuc.PERKS) yield return $"kn_{p.Job}_{p.Lvl}";
            foreach (var j in TheLuc.JOBS) if (j.Id != TheLuc.JOB_NEW && !ChoTranh("do_" + j.Id)) yield return "do_" + j.Id;
            foreach (var o in TheLuc.ORES) yield return TheLuc.OreKey(o.Id);
            foreach (var g in TheLuc.GOODS) yield return TheLuc.GoodKey(g.Id);
            foreach (var b in TheLuc.BEASTS) { yield return "thu_" + b.Id + "_0"; yield return "thu_" + b.Id + "_1"; }
            foreach (var t in TheLuc.THAN) yield return "tt_" + t.Id;
            for (int i = 1; i <= TheLuc.REALMS.Length; i++) { yield return TtgBoTri.TenLoi(i); yield return "canh_" + i.ToString("00"); }
        }

        /// <summary>
        /// Tranh bật mipmap (cài đặt nhập ở Editor/BuildWeb.WebTextures, test TtgPack2Tests soát .meta): vật trong cảnh (neo đáy) mà map tổng
        /// vẽ thu nhỏ 0,12 tới 0,4 lần, không có mipmap thì viền vỡ, lấm tấm khi kéo, zoom. Không bật cho người, thú, đồ nghề, ô ruộng, cây ruộng:
        /// màn khu vẽ các tranh này 0,55 tới 0,7 lần, GPU (lọc song tuyến) lấy mức mip nửa cỡ nên tranh mờ đi. Nền, cảnh trong, icon không neo đáy
        /// </summary>
        public static bool CoMipmap(string name, bool neoDay)
        {
            // Tắt hẳn từ 30/12/2026: trên bản web, tranh có mipmap mà cỡ không phải lũy thừa của 2 không nén ASTC được (Unity để RGBA32), gói
            // tranh-ttg lên 32,5 MiB, quá trần 25 MiB của Cloudflare. Bật lại khi agent thiết kế xuất tranh cỡ lũy thừa của 2 (luật dưới giữ để dùng lại)
            if (!MIPMAP_WEB_OK) return false;
            if (!neoDay || name == null) return false;
            foreach (var p in KHONG_MIP) if (name.StartsWith(p, StringComparison.Ordinal)) return false;
            foreach (var c in TheLuc.CROPS) if (name.StartsWith("cay_" + c.Id + "_", StringComparison.Ordinal)) return false;
            return true;
        }
        /// <summary>Tranh Pack2 xuất cỡ lũy thừa của 2 chưa (mipmap nén ASTC được trên WebGL); false thì không tranh nào bật mipmap</summary>
        public const bool MIPMAP_WEB_OK = false;
        static readonly string[] KHONG_MIP = { "nen_", "map_", "trong_", "cudan_", "khach_", "thu_", "linhthu_", "do_", "mang_", "o_ruong", "cay_mam", "sau_benh" };

        /// <summary>Mọi khóa giao diện dùng</summary>
        public static IEnumerable<string> All()
        {
            foreach (var k in CO_DINH) yield return k;
            foreach (var k in TuDuLieu()) yield return k;
        }
    }
}
