#!/usr/bin/env node
// Quản lý tài khoản đồng bộ save. Game không có đăng ký: chủ dự án tạo tài khoản bằng lệnh này (duyệt 23/12/2026). Mật khẩu
// nhập ẩn ở terminal, chỉ bản băm PBKDF2 được gửi lên D1 qua wrangler. Dùng (ở gốc repo):
//   node Web/worker/scripts/tai-khoan.mjs tao <tên>          tạo tài khoản
//   node Web/worker/scripts/tai-khoan.mjs mat-khau <tên>     đặt lại mật khẩu, đăng xuất mọi máy
//   node Web/worker/scripts/tai-khoan.mjs xoa <tên> --chac   xóa tài khoản cùng mọi bản lưu, lịch sử
//   node Web/worker/scripts/tai-khoan.mjs ds                 danh sách tài khoản và ô lưu
// Thêm --local để làm với database của wrangler dev. Biến môi trường LK_MAT_KHAU (chỉ cho test tự động) thay cho nhập ẩn.
import { spawnSync } from "node:child_process";
import path from "node:path";
import readline from "node:readline";
import { fileURLToPath } from "node:url";
import { hashPw } from "../src/pw.js";

const DIR = path.dirname(path.dirname(fileURLToPath(import.meta.url)));
const CONFIG = path.join(DIR, "wrangler.jsonc");
const DB = "lackiem-save";
const NAME_RE = /^[a-z0-9_.-]{2,32}$/;
const PW_MIN = 6;

const argv = process.argv.slice(2);
const local = argv.includes("--local"), sure = argv.includes("--chac");
const [cmd, rawName] = argv.filter((a) => !a.startsWith("--"));
const name = String(rawName || "").toLowerCase();

function sql(command) {
  const r = spawnSync("npx", ["wrangler", "d1", "execute", DB, local ? "--local" : "--remote", "-c", CONFIG, "--json", "--command", command],
    { encoding: "utf8", cwd: DIR });
  if (r.status !== 0) { console.error((r.stderr || "") + (r.stdout || "")); process.exit(1); }
  const out = JSON.parse(r.stdout);
  return out[out.length - 1].results || [];
}

function ask(q) {
  if (process.env.LK_MAT_KHAU) return Promise.resolve(process.env.LK_MAT_KHAU);
  return new Promise((res) => {
    const rl = readline.createInterface({ input: process.stdin, output: process.stdout, terminal: true });
    process.stdout.write(q);
    rl._writeToOutput = () => {};
    rl.question("", (a) => { rl.close(); process.stdout.write("\n"); res(a); });
  });
}

async function newPw() {
  const a = await ask("Mật khẩu: ");
  if (a.length < PW_MIN) { console.error(`Mật khẩu cần ít nhất ${PW_MIN} ký tự.`); process.exit(1); }
  const b = await ask("Nhập lại mật khẩu: ");
  if (a !== b) { console.error("Hai lần nhập không khớp."); process.exit(1); }
  return hashPw(a);
}

function needName() {
  if (!NAME_RE.test(name)) { console.error("Tên tài khoản chỉ gồm chữ thường không dấu, số, dấu . _ -, dài 2 đến 32 ký tự."); process.exit(1); }
}

const fmtTime = (ms) => (ms ? new Date(ms).toLocaleString("vi-VN", { timeZone: "Asia/Ho_Chi_Minh" }) : "");

if (cmd === "tao") {
  needName();
  if (sql(`SELECT id FROM accounts WHERE name = '${name}'`).length) { console.error(`Đã có tài khoản ${name}.`); process.exit(1); }
  const h = await newPw();
  sql(`INSERT INTO accounts (name, pw_hash, created_at) VALUES ('${name}', '${h}', ${Date.now()})`);
  console.log(`Đã tạo tài khoản ${name}${local ? " (database chạy thử)" : ""}.`);
} else if (cmd === "mat-khau") {
  needName();
  if (!sql(`SELECT id FROM accounts WHERE name = '${name}'`).length) { console.error(`Không có tài khoản ${name}.`); process.exit(1); }
  const h = await newPw();
  sql(`UPDATE accounts SET pw_hash = '${h}', fail_count = 0, locked_until = 0 WHERE name = '${name}'; DELETE FROM sessions WHERE account_id = (SELECT id FROM accounts WHERE name = '${name}')`);
  console.log(`Đã đặt lại mật khẩu ${name}, mọi máy phải đăng nhập lại.`);
} else if (cmd === "xoa") {
  needName();
  if (!sure) { console.error(`Xóa ${name} là mất mọi bản lưu và lịch sử trên server. Chạy lại kèm --chac nếu chắc chắn.`); process.exit(1); }
  sql(`DELETE FROM accounts WHERE name = '${name}'`);
  console.log(`Đã xóa tài khoản ${name}.`);
} else if (cmd === "ds") {
  const rows = sql("SELECT a.name AS tk, (SELECT COUNT(*) FROM sessions WHERE account_id = a.id) AS phien, s.slot AS o, s.rev, s.name AS nhan_vat, s.lvl AS cap, s.sect AS phai, s.saved_at, s.device AS may FROM accounts a LEFT JOIN saves s ON s.account_id = a.id ORDER BY a.name, s.slot");
  console.table(rows.map((r) => ({ ...r, saved_at: fmtTime(r.saved_at) })));
} else {
  console.log("Dùng: node Web/worker/scripts/tai-khoan.mjs tao|mat-khau|xoa|ds [tên] [--local] [--chac]");
  process.exit(cmd ? 1 : 0);
}
