// Vòng sáng 1336 "NPC vòng sáng duy trì" (script/skill/外传新增/NPC光环持续.lua) mà mẫu boss, quái của Thái Nhất Tháp và Kiếm Đãng mang ở cấp 12:
// miễn trạng thái khống chế, miễn đẩy lùi, tỏa chiêu 1425 "Boss tiêu phòng" (boss削防.lua) lên người chơi quanh mình. Chủ dự án chốt 25/12/2026
// làm đúng server cho cả hai phó bản. Luật ở Sim/Game.ThaiNhatThap.Stages.cs (BossAura).
namespace LacKiem.Data
{
    public static class NpcAura
    {
        public const string ID = "boss_tieu_phong", NAME = "Boss tiêu phòng";
        /// <summary>Boss tiêu phòng: −600 điểm phòng thủ ngoại (state_physical_def_point_dec), −600 nội (state_neili_defence_point_dec), −50% né</summary>
        public const double PDEF = 600, MDEF = 600, DODGE = 0.5;
        /// <summary>Tầm tỏa (engine quyết định qua state_diffuse_skill_effect, script không ghi) [chưa chắc]: 6 ô sim; giữ 1 giây sau khi ra khỏi tầm</summary>
        public const double R = 6, T = 1;
    }
}
