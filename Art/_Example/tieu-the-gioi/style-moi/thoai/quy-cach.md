# Quy cách thoại Tiểu Thế Giới

Nguồn: `kho/*.txt`. Chạy `python3 -I kiem.py` để kiểm và sinh `thoai.json` (game đọc), `thoai.md` (người đọc). Trang nghe thử: `python3 lam-trang.py`.

## Cấu trúc

- 25 chủ đề, 400 đoạn. Mỗi đoạn 2 đến 6 câu, 2 đến 4 vai (một đoạn 5 vai), câu chốt ở cuối.
- `khi`: `dem` chỉ diễn ban đêm, `mua` chỉ diễn khi mưa. Không ghi thì lúc nào cũng được.
- Mỗi chủ đề có khu diễn (dòng "Diễn ở" trong `thoai.md`). Chủ đề `khach` chỉ diễn khi Khách Hư Không đang ở đảo.
- Cây trong ô (`sam`, `thao`, `sen`, `qua`, `kim`, `ngo`) chỉ nói khi ruộng đang có cây chín loại đó. Linh thú chỉ nói khi đang nuôi loài đó.

## Cách diễn

1. Chọn đoạn có đủ vai ở gần nhau. Cây, tòa đứng yên; người và thú đi tới đứng cạnh, trên đường hoặc bãi trống, không đè cây, nhà, ruộng.
2. Mọi vai quay mặt vào nhau rồi mới nói câu đầu.
3. Mỗi lúc một bong bóng rõ. Bong bóng cũ mờ đi trong 0,45 giây khi câu mới hiện.
4. Người đang nói nhún nhẹ hai nhịp.
5. Nói xong thì tản ra, đi tiếp việc cũ.

## Nhịp nói (anh chốt 28/12: nhanh 1,25 lần bản đầu)

- Câu hiện 0,96 giây cộng 0,048 giây mỗi chữ cái, ít nhất 1,44 giây, nhiều nhất 3,6 giây. Nghỉ 0,32 giây giữa hai câu.
- Giữ câu chốt thêm 1,52 giây.
- Trong tầm nhìn tối đa 2 đoạn diễn cùng lúc, đứng xa nhau. Zoom xa thì ẩn hết bong bóng.
- Không lặp lại đoạn đã diễn cho tới khi hết ít nhất nửa kho của chủ đề.
- Câu dài nhất 63 ký tự, bong bóng tối đa 2 dòng ở mức zoom thường.

## Giọng từng nhân vật

Ông Lão xưng "lão". Thư Sinh "tại hạ", thi trượt tám lần. Bác Thợ Rèn mỗi câu vài chữ. Mèo Canh Nửa Buổi "ta", lười có lý lẽ. Mèo Nhà "trẫm". Hổ "anh đây", nói bay nhưng toàn rơi. Gấu "tớ". Chuột "em". Rùa nói ngắt từng chữ. Cóc nói gì cũng ra tiền. Huyết Sâm lúc nào cũng sợ bị nhổ. Cây Hoa Đào hay buồn. Khóm Trúc nói thẳng.

## Chưa chốt

- Chủ đề Bệnh xá, Bãi luyện công, Khu văn phòng, Trường làng, Bãi Trẻ Trâu cần khu đó dựng xong mới diễn.
- Ruộng 60 ô mở dần theo mốc nào: chủ dự án và agent code định.
