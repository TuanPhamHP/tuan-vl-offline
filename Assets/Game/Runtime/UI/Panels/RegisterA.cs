namespace LacKiem.Runtime.UI
{
    public static partial class PanelRegistry
    {
        /// <summary>Nhóm A: Túi đồ, Nhân vật (trên thanh menu); Thợ rèn (mở từ bảng NPC); cửa hàng linh thạch (icon Linh Phường trên HUD); Phúc Lợi (icon Phúc Lợi trên HUD).</summary>
        static partial void RegisterA(PanelHost h)
        {
            h.Add(new BagPanel());
            h.Add(new CharPanel());
            // Nga Mi buff: tab thứ ba cạnh Nhân vật, Túi đồ (docs/thiet-ke/buff-nga-mi.md)
            h.Add(new NgaMiPanel());
            // Dược sư, Thương nhân, cửa hàng trang bị NPC là quầy hàng trong tấm hội thoại NPC (NpcSheet.Shop.cs): Hud nhận lời mở qua PanelHost.Redirect
            h.Add(new BoxPanel());
            // Thương Hải Châu (mở từ nút trong bảng Nhân vật như btnLeftPearl của JX2)
            h.Add(new PearlPanel());
            h.Add(new SmithPanel());
            // Văn Sức: cường hóa, nâng phẩm chất ở Thiên Công Xảo Thủ Lưu Thi Anh (mở từ hộp thoại NPC)
            h.Add(new VanSucPanel());
            // Kinh mạch: bảng huyệt (mở từ hội thoại Nhạc Bất Quần ở Hoa Sơn)
            h.Add(new KinhMachPanel());
            h.Add(new DanhHieuPanel());
            h.Add(new DungLuyenPanel());
            h.Add(new ShopPanel());
            h.Add(new WelfarePanel());
            h.Add(new ArenaPanel());
            // Tụ Bảo Trai: quay số theo tháng (mở từ hội thoại Chủ thương hội)
            h.Add(new TuBaoTraiPanel());
        }
    }
}
