// Chữ dùng chung của hai mẫu; bản chuẩn ở docs/thiet-ke/giao-dien/da-quy.md
const TEN=['','Huyết Trích','Nguyệt Bạch','Hổ Phách','Hắc Diệu'],MAU=['','#ff86a6','#cfe4ff','#ffb347','#b9a4ff'],O=['Mũ','Áo quần','Trang sức','Vũ khí'];
// Tên chỉ số theo Jx2Attrs (loại đá × ô); % là khóa phần trăm
const CS=[,['Tốc độ xuất chiêu%','Cơ Lực','Phòng thủ bạo kích%','Sát thương'],['Xác suất giảm nửa thọ thương%','Nội Năng','Giảm sát thương bạo kích%','Sát thương'],['Sinh lực','Phản Xạ','Sát thương chí mạng%','Sát thương'],['Chính xác','Cảm Biến','Chí mạng%','Độc sát']];
const DAN=['','Truyền rằng thấm một giọt máu anh hùng nên mới đỏ. Anh hùng đó đứt tay lúc gọt xoài.','Trắng đúng màu trăng, đêm rằm đánh rơi là khỏi tìm. Người bán toàn hẹn giao hàng đêm rằm.','Hồn cọp nhập vào đá, đêm nào cũng nghe gầm gừ. Áp tai vào kỹ thì ra là ngáy.','Mài bóng làm gương, soi vào tối om. Chủ cũ khen gương này chưa chê ai bao giờ.'];
const f=n=>n.toLocaleString('vi'),ten=(t,l)=>`${TEN[t]} Thạch Cấp ${l}`;
const hu=(t,l,o)=>{const s=CS[t][o],v=DATA.G[t+''+l][o];return t==4&&o==3?`Độc sát ${f(v)} mỗi lần trúng (chưa có tác dụng)`:s.endsWith('%')?`${s.slice(0,-1)} +${f(v)}%`:`${s} +${f(v)}`};
