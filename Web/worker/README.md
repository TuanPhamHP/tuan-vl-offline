# Worker `lackiem`: bản web và đồng bộ save

Worker phục vụ bản dựng web (`Build/web`) và API đồng bộ save giữa các máy ở `/api/*`. Chủ dự án duyệt kế hoạch ngày 23/12/2026
(trang duyệt https://claude.ai/artifact/C3GGiHhGk29U6gNRuGfHHZ). Chỉ `/api/*` chạy code Worker (`assets.run_worker_first`); tệp tĩnh,
cả `_headers` của bản dựng Unity, phục vụ thẳng như trước.

- `src/index.js`: các đường API. `src/pw.js`: băm mật khẩu PBKDF2, khóa phiên (dùng chung với lệnh quản lý tài khoản).
- `migrations/`: bảng D1 `lackiem-save` (`accounts`, `sessions`, `saves`, `save_history`).
- `scripts/tai-khoan.mjs`: tạo, đặt lại mật khẩu, xóa, liệt kê tài khoản. Game không có đăng ký.

## Tài khoản

```bash
node Tools/tai-khoan.mjs                    # menu chọn việc: tạo, đặt lại mật khẩu, xóa, danh sách
node Tools/tai-khoan.mjs tao <tên>          # hỏi mật khẩu hai lần, mỗi ký tự hiện một dấu *
node Tools/tai-khoan.mjs mat-khau <tên>     # đặt lại mật khẩu, đăng xuất mọi máy
node Tools/tai-khoan.mjs xoa <tên> --chac   # xóa tài khoản cùng mọi bản lưu, lịch sử
node Tools/tai-khoan.mjs ds                 # tài khoản, số phiên, ô lưu
```

`Tools/tai-khoan.mjs` là lối tắt tới `scripts/tai-khoan.mjs`. Mật khẩu đọc từng phím ở chế độ raw: readline ẩn chữ thì xóa luôn dòng hỏi,
người dùng tưởng lệnh treo.

Tên gồm chữ thường không dấu, số, `. _ -`, dài 2 đến 32 ký tự; mật khẩu ít nhất 6 ký tự. Chỉ bản băm được gửi lên D1. Thêm `--local`
để làm với database của `wrangler dev`.

## Dữ liệu

Mỗi ô lưu một dòng `saves`: cột `data` là save JSON nguyên vẹn máy gửi lên (không nén), `rev` tăng một mỗi lần ghi, `fmt` là số định
dạng save (`v`, `Chars.SAVE_V`). Cột `name`, `lvl`, `sect`, `branch`, `money` là generated column VIRTUAL lấy từ JSON; trường nào hay
truy vấn thì thêm một migration `ALTER TABLE saves ADD COLUMN <tên> GENERATED ALWAYS AS (json_extract(data, '$.<trường>')) VIRTUAL;`
(và cho `save_history`), không chuyển đổi dữ liệu cũ. Xem, sửa trực tiếp ở D1 console trên trang quản trị Cloudflare, ví dụ
`SELECT json_extract(data, '$.daily') FROM saves WHERE name = 'Thiếu hiệp'`. Worker không sửa nội dung save; nâng cấp save cũ nằm ở game
(`SaveFile.Parse`).

Lịch sử: mỗi ô giữ 20 bản (`HIST_KEEP`). Bản mới chỉ vào lịch sử khi bản gần nhất trong lịch sử cũ hơn 15 phút, khi đổi máy, hoặc khi
ghi đè có `force=1`. Lúc ghi đè có `force=1`, hay save mới đổi tên nhân vật hoặc tụt cấp (lỡ tạo nhân vật mới), bản sắp bị đè
cũng được chép vào trước. 20 bản phủ ít nhất 5 giờ chơi.

Giới hạn gói miễn phí D1 (tra ngày 23/12/2026): mỗi database 500 MB, mỗi dòng 2 MB (Worker từ chối save trên 1,9 MB), 100 nghìn dòng
ghi và 5 triệu dòng đọc mỗi ngày (đặt lại lúc 0 giờ UTC). Save 300 KB × 21 bản × 15 ô là khoảng 95 MB.

## API

Mọi đường trừ `/api/login` cần `Authorization: Bearer <token>`. Lỗi trả `{ "error": "<mã>" }`.

| Đường | Thân | Trả về |
| --- | --- | --- |
| `POST /api/login` | `{ name, password, device }` | `{ token, name, device }`; sai: 401 `sai_ten_hoac_mat_khau`; sai 5 lần liền: 429 `tam_khoa` kèm `retryAfter` giây (5 phút) |
| `GET /api/me` | | `{ name, device }` |
| `POST /api/device` | `{ device }` | đổi tên máy của phiên: `{ device }` |
| `POST /api/password` | `{ old, new }` | `{ ok }`, đăng xuất mọi máy khác; sai mật khẩu cũ: 401 `sai_mat_khau` |
| `POST /api/logout` | | `{ ok }` |
| `POST /api/logout-all` | | `{ ok }`, mọi phiên của tài khoản |
| `GET /api/saves` | | `{ saves: [{ slot, rev, fmt, savedAt, device, name, lvl, sect, branch, money }] }` |
| `GET /api/saves/<ô 0–9>` | | `{ slot, rev, fmt, savedAt, device, data }`, `data` là save JSON; ô trống: 404 `trong` |
| `PUT /api/saves/<ô>?base=<rev>[&force=1]` | save JSON | `{ rev, savedAt }`; rev trên server khác `base` (ô trống là 0): 409 `xung_dot` kèm `current` (meta bản trên server); save có `v` nhỏ hơn bản đang lưu: 409 `dinh_dang_cu` kèm `fmt`; save hỏng: 400 `save_hong`; quá lớn: 413 `save_qua_lon` |
| `DELETE /api/saves/<ô>?base=<rev>` | | xóa ô (bản đang lưu vào lịch sử trước): `{ ok }`; rev lệch: 409 `xung_dot` kèm `current` |

Phiên hết hạn sau 90 ngày không dùng. `savedAt` là mili giây Unix.

## Chạy thử ở máy, deploy

```bash
cd Web/worker
npx wrangler d1 migrations apply lackiem-save --local
npx wrangler dev --local --port 8799        # tệp tĩnh lấy từ ../../Build/web
```

Migration mới lên database thật: `npx wrangler d1 migrations apply lackiem-save --remote -c Web/worker/wrangler.jsonc`.
Deploy theo `docs/deploy-web.md` mục 3: luôn `npx wrangler versions upload -c Web/worker/wrangler.jsonc --assets <Build/web>`.
