// Nga Mi buff (chủ dự án chốt 30/12/2026, docs/thiet-ke/buff-nga-mi.md): nhân vật Nga Mi Phật gia đi kèm nhân vật chính, không hiện thân.
// Bảng số của tính năng; luật ở Sim/Game.NgaMi.cs.
namespace LacKiem.Data
{
    public static class NgaMi
    {
        /// <summary>Phái, nhánh (Phật gia, đánh bằng kiếm), giới tính của nhân vật Nga Mi; Nga My JX2 chỉ nhận nữ</summary>
        public const string SECT = "ngami", BRANCH = "jx8", GENDER = "nu";
        /// <summary>Ra đời ở cấp này, đã bái sư (Skills.SECT_JOIN_LVL)</summary>
        public const double START_LVL = 10;
        /// <summary>Tên đặt lúc tạo: gộp khoảng trắng, từ NAME_MIN tới NAME_MAX ký tự như màn tạo nhân vật</summary>
        public const int NAME_MIN = 2, NAME_MAX = 16;
        /// <summary>
        /// Chiêu nút buff đặt lên nhân vật chính, theo thứ tự đặt: Độ Nguyên Quyết, Liên Hoa Tâm Kinh, Lưu Thủy Quyết, Bất Diệt Tâm Pháp,
        /// Phật Quang Chiến Khí, Phật Âm Chiến Ý. Chỉ chiêu tăng sức; tạm không có Phật Quang Phổ Chiếu (bật tắt), Vạn Tướng Thần Công (trấn
        /// phái), hồi máu, hồi sinh, mật tịch (chủ dự án chốt 30/12/2026)
        /// </summary>
        public static readonly string[] BUFFS = { "jx79", "jx81", "jx83", "jx85", "jx86", "jx87" };
        /// <summary>Chín ô đồ: như nhân vật chính, bỏ thú cưỡi; không có Văn Sức, ngoại trang (chủ dự án chốt 30/12/2026)</summary>
        public static readonly string[] SLOTS = { "weapon", "helm", "armor", "pants", "foot", "ring", "pendant", "cape", "badge" };
        /// <summary>Phần món rơi khi hạ quái được gieo theo Nga Mi Phật gia nữ thay vì theo nhân vật chính (khoảng 1/5), cấp theo cấp quái</summary>
        public const double DROP_SHARE = 0.2;
        /// <summary>Nguồn (Buff.Src) đánh dấu tăng sức từ nút Nga Mi: id âm, không trùng id Actor nào (Actor đánh số từ 1)</summary>
        public const double SRC = -8;
        /// <summary>Nguồn của buff Nga Mi đặt cho bot chiến trường (Game.ChienTruong.NgaMi.cs, chủ dự án chốt 31/12/2026), khác SRC để nút Nga Mi, lôi đài không đụng tới</summary>
        public const double BOT_SRC = -9;
        /// <summary>
        /// Auto bấm lại nút khi một buff Nga Mi đã học còn thiếu, hay còn dưới REFRESH phần thời gian (ít nhất REFRESH_MIN giây), như Nga Mi
        /// kiếm đi theo làm mới buff (Bots.BUFF_REFRESH); xét mỗi AUTO_EVERY giây
        /// </summary>
        public const double REFRESH = 0.2, REFRESH_MIN = 3, AUTO_EVERY = 1;
        /// <summary>Phẩm của kiếm nhập môn sư phụ trao lúc Nga Mi ra đời (như vũ khí bái sư: Game.GiveSectWeapon)</summary>
        public const double WEAPON_Q = 1;
    }
}
