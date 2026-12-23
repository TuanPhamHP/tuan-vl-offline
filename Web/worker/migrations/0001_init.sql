-- Đồng bộ save giữa các máy (chủ dự án duyệt 23/12/2026, Web/worker/README.md).
-- Save giữ nguyên JSON trong cột data, không nén, để xem, sửa bằng hàm JSON trong D1 console. Cột xem nhanh là generated column
-- VIRTUAL; trường nào sau này hay truy vấn thì thêm bằng
--   ALTER TABLE saves ADD COLUMN <tên> GENERATED ALWAYS AS (json_extract(data, '$.<trường>')) VIRTUAL;
-- (D1 chỉ cho thêm cột VIRTUAL vào bảng đã có), không chuyển đổi dữ liệu cũ. Nâng cấp save cũ nằm ở game (SaveFile.Parse).

-- Tài khoản do chủ dự án tạo bằng scripts/tai-khoan.mjs, không có đăng ký. pw_hash: "pbkdf2$<vòng>$<muối>$<băm>"
CREATE TABLE accounts (
  id INTEGER PRIMARY KEY,
  name TEXT NOT NULL UNIQUE COLLATE NOCASE,
  pw_hash TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  fail_count INTEGER NOT NULL DEFAULT 0,
  locked_until INTEGER NOT NULL DEFAULT 0
);

-- Phiên đăng nhập của từng máy; chỉ giữ SHA-256 của khóa phiên
CREATE TABLE sessions (
  token_hash TEXT PRIMARY KEY,
  account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
  device TEXT NOT NULL,
  created_at INTEGER NOT NULL,
  seen_at INTEGER NOT NULL
);
CREATE INDEX sessions_account ON sessions(account_id);

-- Mỗi ô lưu một dòng. rev tăng một mỗi lần ghi (máy chỉ ghi được khi còn đúng rev đã đọc); fmt là số định dạng save ("v");
-- lease_device, lease_until cho "máy khác đang chơi"
CREATE TABLE saves (
  account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
  slot INTEGER NOT NULL,
  rev INTEGER NOT NULL,
  fmt REAL NOT NULL,
  saved_at INTEGER NOT NULL,
  device TEXT NOT NULL,
  data TEXT NOT NULL CHECK (json_valid(data)),
  lease_device TEXT,
  lease_until INTEGER NOT NULL DEFAULT 0,
  name TEXT GENERATED ALWAYS AS (json_extract(data, '$.name')) VIRTUAL,
  lvl REAL GENERATED ALWAYS AS (json_extract(data, '$.lvl')) VIRTUAL,
  sect TEXT GENERATED ALWAYS AS (json_extract(data, '$.sect')) VIRTUAL,
  branch TEXT GENERATED ALWAYS AS (json_extract(data, '$.branch')) VIRTUAL,
  money REAL GENERATED ALWAYS AS (json_extract(data, '$.money')) VIRTUAL,
  PRIMARY KEY (account_id, slot)
);

-- 20 bản gần nhất mỗi ô (Worker tự tỉa), cùng cột với saves
CREATE TABLE save_history (
  id INTEGER PRIMARY KEY,
  account_id INTEGER NOT NULL REFERENCES accounts(id) ON DELETE CASCADE,
  slot INTEGER NOT NULL,
  rev INTEGER NOT NULL,
  fmt REAL NOT NULL,
  saved_at INTEGER NOT NULL,
  device TEXT NOT NULL,
  data TEXT NOT NULL CHECK (json_valid(data)),
  name TEXT GENERATED ALWAYS AS (json_extract(data, '$.name')) VIRTUAL,
  lvl REAL GENERATED ALWAYS AS (json_extract(data, '$.lvl')) VIRTUAL,
  sect TEXT GENERATED ALWAYS AS (json_extract(data, '$.sect')) VIRTUAL,
  branch TEXT GENERATED ALWAYS AS (json_extract(data, '$.branch')) VIRTUAL,
  money REAL GENERATED ALWAYS AS (json_extract(data, '$.money')) VIRTUAL
);
CREATE INDEX save_history_slot ON save_history(account_id, slot, saved_at);
