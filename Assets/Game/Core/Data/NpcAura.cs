// Vòng sáng 1336 "NPC vòng sáng duy trì" (script/skill/外传新增/NPC光环持续.lua) mà mẫu boss, quái của Thái Nhất Tháp và Kiếm Đãng mang ở cấp 12:
// miễn trạng thái khống chế, miễn đẩy lùi, tỏa chiêu 1425 "Boss tiêu phòng" (boss削防.lua) lên người chơi quanh mình. Chủ dự án chốt 25/12/2026
// làm đúng server cho cả hai phó bản. Luật ở Sim/Game.ThaiNhatThap.Stages.cs (BossAura).
namespace LacKiem.Data
{
    public static class NpcAura
    {
        public const string ID = "boss_tieu_phong", NAME = "Boss tiêu phòng";
        /// <summary>
        /// Cấp của 1336 chọn chiêu con lan ra (state_diffuse_skill_effect, id × 65536 + cấp): 12 Boss tiêu phòng 1425; 8 tới 11 vòng sáng trợ thủ
        /// Lương Sơn 1416 tới 1419; 13 Tuyền Cư Sát Thương 1513; 14, 15 vòng sáng hồi máu, phòng ngự 1526, 1527; 16 Hàn Băng Trận 1537; 17 Liệt Hỏa Trận 1538
        /// </summary>
        public const int BOSS_LV = 12, TUYEN_CU_LV = 13, HOI_MAU_LV = 14, PHONG_NGU_LV = 15, HAN_BANG_LV = 16, LIET_HOA_LV = 17;
        /// <summary>Boss tiêu phòng: −600 điểm phòng thủ ngoại (state_physical_def_point_dec), −600 nội (state_neili_defence_point_dec), −50% né</summary>
        public const double PDEF = 600, MDEF = 600, DODGE = 0.5;
        /// <summary>Tầm tỏa (engine quyết định qua state_diffuse_skill_effect, script không ghi) [chưa chắc]: 6 ô sim; giữ 1 giây sau khi ra khỏi tầm</summary>
        public const double R = 6, T = 1;
    }
}
