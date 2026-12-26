// Một dòng thưởng của phó bản chuỗi Hỏa Phụng (rương, lá bài, nhóm con, nhiệm vụ ngày); các bảng sinh bởi Tools/Jx2Gen/gen_dun_cards.py
// (ThaiNhatThapCardsGen.cs, LuongSonCardsGen.cs…), trao bằng Game.DunGive (Sim/Game.DunCards.cs).
namespace LacKiem.Data
{
    /// <summary>
    /// Tên server, vật phẩm g, d, p, số lượng, trọng số (trên tổng của bảng), hạn dùng (giờ), khóa, báo toàn server; trao: Id là món hàng của game
    /// (c.Mats), Tpl mẫu đồ items.tsv, Kx mẫu Kim Xà, Mount thú cưỡi (có hạn theo Hours), Money tiền (đồng JX2), TuVi điểm tu luyện (MA_GivePopur),
    /// Pot bình thuốc của game ("hp:3,mp:3", MonPhoBan.POTS), Sub nhóm con (rút tiếp trong bảng đó); không có gì là game chưa có món này
    /// </summary>
    public sealed class DunCard { public string Name; public int G, D, P; public double N, W, Hours, Money, TuVi; public bool Bind, Global; public string Id, Tpl, Kx, Mount, Sub, Pot; }
}
