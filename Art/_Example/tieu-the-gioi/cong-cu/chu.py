"""Chữ của Linh thú: nguồn duy nhất cho tài liệu và mockup"""
LOAI=[('chuot','Chuột Tha Lộc','Tầm Dược Thử','Hái thuốc','Đi hái một gùi, về còn nửa gùi. Nửa kia nó bảo gửi tiền trang, tiền trang là cái hang sau Kho.'),
('trau','Trâu Vác Mây','Thanh Vân Ngưu','Trồng trọt','Cày xong vắt mây lên cổ lau mồ hôi. Ruộng bên cạnh vì thế mưa mãi không tạnh.'),
('meo','Mèo Canh Nửa Buổi','Song Vĩ Miêu','Canh gác','Nhận gác cả đêm, gác thật nửa đêm. Nửa còn lại do cái đuôi thứ hai trực thay.'),
('rong','Rồng Thổi Bếp','Đan Hỏa Long','Phụ luyện đan','Tổ tiên hô mưa gọi gió, đến đời nó thì hô lửa nhỏ lại kẻo khê mẻ đan.'),
('ho','Hổ Mọc Cánh','Phi Dực Hổ','Canh gác','Người ta nói như hổ thêm cánh. Nó thêm rồi, giờ đang tìm người dạy bay.'),
('gau','Gấu Ôm Đá','Tinh Thạch Hùng','Khai khoáng','Ngủ đông trong mỏ, tỉnh dậy đá đã mọc đầy lưng. Từ đó nó coi đi làm là đi thăm họ hàng.'),
('soi','Sói Ru Gà','Khiếu Nguyệt Lang','Chăn nuôi','Đàn gà sợ nó đúng một ngày. Hôm sau chúng bắt nó thổi sáo ru ngủ, thiếu một bài là mổ.'),
('cao','Cáo Đếm Đuôi','Cửu Vĩ Hồ','Phụ luyện đan','Có chín đuôi, sáng nào đếm cũng ra tám. Cái thứ chín đang quạt lò nên không giơ lên.'),
('rua','Rùa Cõng Vườn','Huyền Sơn Quy','Trồng trọt','Trên lưng có sẵn một mảnh vườn, tưới ruộng nhà ngươi chỉ là làm thêm. Nó nói thế, rất chậm.'),
('coc','Cóc Ngậm Tiền','Tam Túc Kim Thiềm','Khai khoáng','Thấy gì sáng cũng ngậm thử. Muốn biết hôm nay đào được gì thì bảo nó há miệng.')]
TIEN='Tiểu,Lão,A,Bé,Út,Ba,Tư,Cậu,Đại,Cụ,Thím,Chú'.split(',')
HAU=dict(chuot='Gùi,Lủm,Tha,Hột,Nia,Cót,Râu,Tót',trau='Nghé,Mây,Cày,Rơm,Lì,Mõ,Ụt,Bừa',meo='Mướp,Vện,Rình,Ngáp,Khoang,Chuông,Vờn,Nhem',rong='Khè,Vảy,Than,Nhang,Uốn,Khói,Bễ,Sấm',ho='Vằn,Gầm,Cánh,Vuốt,Phành,Oai,Nhào,Lông',gau='Ú,Phệ,Đá,Mật,Nục,Khều,Đèn,Cục',soi='Hú,Trăng,Sáo,Bờm,Xám,Ngân,Tru,Gió',cao='Chín,Tám,Lửa,Ranh,Phẩy,Bông,Xòe,Liếc',rua='Rêu,Chậm,Thông,Mai,Rề,Đợi,Núi,Khề',coc='Xu,Cắc,Tía,Ngậm,Phình,Nhảy,Kẽm,Chum')
VIEC=[('trong','Trồng trọt'),('hai','Hái thuốc'),('nuoi','Chăn nuôi'),('phu','Phụ luyện đan'),('gac','Canh gác'),('khai','Khai khoáng')]
KN={'trong':[('Tiện Tay Cuốc Luôn','Chăm thêm 1 ô','Cuốc xong ô nhà mình, thấy ô bên cạnh ngứa mắt. Thế là cuốc luôn, không ai nhờ.'),
('Hát Cho Cây Nghe','Ô mình chăm có lúc lớn thêm 1 ngày','Hát dở tới mức cây phải lớn nhanh để được thu hoạch đi chỗ khác.'),
('Hai Tay Hai Cuốc','Chăm thêm 1 ô nữa','Tay trái cuốc ô này, tay phải cuốc ô kia. Hỏi cầm bát cơm bằng gì thì nó chưa nghĩ tới.'),
('Vét Tận Gốc','Mỗi lần thu chắc chắn thêm 1','Thu xong còn quay lại lật từng cục đất. Ruộng sạch tới mức giun cũng phải dọn nhà.')],
'hai':[('Ngã Có Bài Bản','Tỉ lệ bị thương giảm một nửa','Vẫn ngã đều như trước, chỉ khác là giờ biết chọn bụi mềm mà ngã.'),
('Đường Tắt Của Ông Nội','Chuyến hái 2 ngày thay vì 3','Ông nội dặn lối này đi nhanh hơn. Ông không dặn là phải bơi.'),
('Mũi Ngửi Ra Hoa','Tỉ lệ có Tụ Linh Hoa gấp đôi','Đứng ở cổng ngửi được hoa trên đỉnh núi. Mùi chân mình thì chưa bao giờ ngửi thấy.'),
('Nhổ Nhầm Ông Sâm','Có lúc mang về Huyết Sâm','Tưởng củ cải nên nhổ. Củ cải mở mắt hỏi nhổ xong có biết trồng lại không.')],
'nuoi':[('Kể Chuyện Trừ Cơm','Có ngày thú không tốn khẩu phần','Kể chuyện hay quá, đàn gà nghe quên cả ăn. Chuyện nào cũng kết thúc bằng nồi cháo.'),
('Nhặt Không Sót Quả Nào','Nhặt được thêm sản vật nhiều hơn','Gà vừa nhấc chân đã thấy quả trứng biến mất. Nó đang nghi ngờ chính mình.'),
('Chải Lông Có Nghề','Tỉ lệ ra da lông cao hơn','Chải tới đâu lông rụng tới đó. Con nai khen mát, rồi soi gương và im lặng.'),
('Cơm Nắm Thúc Lớn','Thú non lớn nhanh gấp đôi','Một nắm cơm, hai lời khen. Hôm trước còn là gà con, hôm sau đã đòi ra ở riêng.')],
'phu':[('Quạt Đều Tay','Tỉ lệ thành công thêm','Quạt ba canh giờ không lệch một nhịp. Ngủ rồi mà tay vẫn quạt.'),
('Lửa To Cho Nhanh','Mẻ luyện ngắn đi 1 ngày','Sách dạy lửa nhỏ ba ngày. Nó đọc sách bằng cách nhét sách vào lò.'),
('Nếm Thử Không Chết','Tỉ lệ thành công thêm nữa','Mẻ nào cũng nếm trước một miếng. Lưỡi đã đổi sang màu xanh, nó bảo hợp với lông.'),
('Vét Đáy Lò','Có lúc mẻ thành ra thêm 1 viên','Người ta đổ lò là xong. Nó thò cả nửa mình vào trong, chui ra kèm một viên và ít muội.')],
'gac':[('Ho Một Tiếng','Trộm vào ít hơn','Nửa đêm ho một tiếng thật to. Trộm sợ thì ít, sợ lây ho thì nhiều.'),
('Bắt Sâu Giờ Nghỉ','Ruộng ít sâu bệnh hơn','Đi tuần thấy con sâu nào cũng mời về đồn uống trà. Chưa con nào ra khỏi đồn.'),
('Thức Thật Cả Đêm','Trộm vào ít hơn nữa','Đêm đầu tiên nó thức thật, cả đảo lo lắng tới hỏi thăm.'),
('Khóa Cả Lối Mình Về','Trộm không vào được','Khóa kỹ tới mức trộm nản, chủ cũng nản. Chìa khóa nó cất ở bên trong.')],
'khai':[('Đội Nồi Vào Mỏ','Tỉ lệ bị thương giảm một nửa','Đá rơi xuống kêu keng một tiếng. Trưa về nồi vẫn nấu cơm được, hơi móp.'),
('Đào Từ Phía Kia','Chuyến đào 1 ngày thay vì 2','Ai cũng đào từ ngoài vào. Nó hỏi sao không đào từ trong ra, và nó làm thật.'),
('Giấu Một Cục Trong Má','Mỗi chuyến thêm 1 khoáng','Hỏi có giấu gì không thì nó lắc đầu, trong miệng kêu lạo xạo.'),
('Nhặt Của Trời Rơi','Có lúc kèm khoáng loại cao nhất đã mở','Đang ngồi nghỉ thì khoáng quý rơi trúng đầu. Nó xin nghỉ thêm để thử vận may.')]}
MOC=(5,10,15,20)
CAU=[('Đang làm việc (chọn câu theo việc)',['Trồng trọt: “Cây ơi lớn nhanh, ta còn đi ngủ.”','Hái thuốc: “Cây này hình như vừa nháy mắt với ta.”','Chăn nuôi: “Xếp hàng! Con nào chen thì ăn sau!”','Phụ luyện đan: “Lửa vừa rồi, đừng ai thở mạnh.”','Canh gác: “Ai đó? À, cái bóng của ta.”','Khai khoáng: “Hòn này kêu rỗng, y như bụng ta.”']),
('Lười biếng',['“Hôm nay ta bận nằm.”','“Đất chỗ này êm, dậy thì phí.”','“Nghe mùi lộc nhung thì ta mới mở mắt.”','“Ta đang tu luyện. Tu môn không động đậy.”','“Mai làm. Mai của ngày mai ấy.”','“Khò… năm phút nữa… khò…”']),
('Được cho ăn',['“Ngon! Ta suýt quên là mình đang dỗi.”','“Còn nữa không? Hỏi cho biết thôi.”','“Ăn của ngươi rồi, thôi thì làm vậy.”','“Miếng này đáng giá ba luống cuốc.”','“Lần sau nhớ hâm nóng nhé.”']),
('Lên cấp',['“Ta vừa mạnh lên, hay là cái quần chật đi nhỉ?”','“Thấy chưa, ngủ đủ giấc là lên cấp!”','“Xin một tràng vỗ tay. Vỗ nhỏ thôi, gà đang ngủ.”','“Từ nay gọi ta là tiền bối.”','“Cấp mới, cơm cũng phải bát mới.”']),
('Mở kỹ năng mới',['“Ta vừa nghĩ ra một trò!”','“Học lỏm được một chiêu, đừng hỏi lỏm của ai.”','“Tay ta tự biết làm, ta chỉ đi theo.”','“Nhìn đây, chiêu này ông tổ ta cũng chưa biết.”','“Nghề dạy ta, giờ ta dạy lại nghề.”'])]
