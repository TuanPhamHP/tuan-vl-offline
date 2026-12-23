#!/usr/bin/env node
// Lối tắt quản lý tài khoản đồng bộ save (mã ở Web/worker/scripts/tai-khoan.mjs, Web/worker/README.md). Ở gốc repo:
//   node Tools/tai-khoan.mjs                    menu chọn việc: tạo, đặt lại mật khẩu, xóa, danh sách
//   node Tools/tai-khoan.mjs tao <tên>          tạo tài khoản (hỏi mật khẩu, nhập ẩn)
//   node Tools/tai-khoan.mjs mat-khau <tên>     đặt lại mật khẩu, đăng xuất mọi máy
//   node Tools/tai-khoan.mjs xoa <tên> --chac   xóa tài khoản cùng mọi bản lưu
//   node Tools/tai-khoan.mjs ds                 danh sách tài khoản và ô lưu
import "../Web/worker/scripts/tai-khoan.mjs";
