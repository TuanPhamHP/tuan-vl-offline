// Chữ của mẫu; bản chuẩn ở docs/thiet-ke/giao-dien/kinh-mach.md
const CG=['','Võ Hiền','Võ Tướng','Võ Vương','Võ Tôn','Võ Hoàng','Võ Thánh'],CGM=['#93a3ab','#6fd84a','#3fcdb4','#4f9dff','#ff6a5e','#ffcf3f','#c77dff'];
const MACH=['Nhậm Mạch','Đốc Mạch','Đới Mạch','Xung Mạch'],MM=['#8fe39b','#f0d264','#ff8f86','#7db8ff'];
const MON={dong:'Đồng Cảnh Ngộ',ngan:'Bạc Phận',boi:'Bồi Hồi Đơn',quy:'Tứ Linh Tinh',tulinh:'Hoàn Toàn Nghỉ',dichcan:'Cân Nhắc Lại',sam:'Đại Nhân Sâm',manh:'Bí Kíp Gói Xôi',bccau:'Bạch Câu Hoàn',bctien:'Bạch Câu Tiên Đơn',cang:'Thiên Cang Lệnh',kim:'Thiên Môn Kim Lệnh'};
const LOI={
 chua:'Ta là Quân Tử Kiếm Nhạc Bất Quần, xưa nay không giấu ai điều gì. Quyển trong tay áo là sách nấu ăn.',
 mo:'Kinh mạch cũng như đường phố: thông thì chạy, tắc thì ngồi chửi. Ngươi tới để thông hay tới để chửi?',
 cap:'Chưa đủ cấp mà đòi đột phá thì chỉ có đột tử. Về luyện thêm đi, ta quân tử nên mới nói thật.',
 chuyen:'Cảnh giới này dành cho người chết đi sống lại nhiều lần. Trông ngươi còn tươi quá.',
 thieu:'Lòng thành thì ta thấy rồi. Còn lễ thì ta chưa thấy.',
 huyet:'Bốn huyệt cuối chưa thông mà đòi làm Thánh. Thánh kiểu đó người ta gọi là thánh nói.',
 het:'Đã là Võ Thánh rồi còn tìm ta làm gì? Trên đó hết bậc, ngươi ngồi xuống uống trà đi.',
 xong:c=>`Thông rồi! Từ nay ngươi là ${c}. Thấy người nhẹ hẳn là phải, hành trang cũng vừa nhẹ đi.`,
 ghepxong:'Bạc đấy, bạc thật. Khắp giang hồ chỉ có ta là không bạc với ai.',
 ghepthieu:'Chưa đủ ba người đồng thì ghép kiểu gì? Ta là quân tử, không phải ảo thuật.',
 ghepvang:'Người đồng đủ rồi, vàng thì chưa. Quân tử không bàn chuyện tiền, chỉ chìa tay.'};
const HUT=['Huyệt này khó tính, để hôm khác nó vui.','Châm lệch một ly, chân khí đi một dặm.','Huyệt có nhúc nhích. Nhúc nhích thôi.'];
