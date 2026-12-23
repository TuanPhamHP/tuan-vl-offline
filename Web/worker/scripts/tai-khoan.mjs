#!/usr/bin/env node
// Quản lý tài khoản đồng bộ save. Game không có đăng ký: chủ dự án tạo tài khoản bằng lệnh này (duyệt 23/12/2026). Mật khẩu
// nhập ẩn ở terminal, chỉ bản băm PBKDF2 được gửi lên D1 qua wrangler. Dùng (ở gốc repo; lối tắt ngắn: node Tools/tai-khoan.mjs):
//   node Web/worker/scripts/tai-khoan.mjs                    menu chọn việc, hỏi tên và mật khẩu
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

function fail(msg) { console.error(msg); process.exit(1); }

function sql(command) {
  const r = spawnSync("npx", ["wrangler", "d1", "execute", DB, local ? "--local" : "--remote", "-c", CONFIG, "--json", "--command", command],
    { encoding: "utf8", cwd: DIR });
  if (r.status !== 0) fail((r.stderr || "") + (r.stdout || ""));
  const out = JSON.parse(r.stdout);
  return out[out.length - 1].results || [];
}

/** Hỏi một dòng ở terminal; hidden thì không hiện chữ gõ mà hiện dấu * (mật khẩu) */
function ask(q, hidden = false) {
  if (hidden && process.env.LK_MAT_KHAU) return Promise.resolve(process.env.LK_MAT_KHAU);
  if (hidden && process.stdin.isTTY) return askHidden(q);
  return new Promise((res) => {
    const rl = readline.createInterface({ input: process.stdin, output: process.stdout, terminal: !!process.stdin.isTTY });
    let got = false;
    rl.question(q, (a) => { got = true; rl.close(); res(a); });
    rl.on("close", () => { if (!got) fail("\nĐã hủy."); });
  });
}

/**
 * Đọc mật khẩu từng phím ở chế độ raw: dòng hỏi giữ nguyên (readline ẩn chữ thì xóa luôn dòng hỏi, người dùng tưởng lệnh treo rồi bấm
 * Ctrl+C), mỗi ký tự hiện một dấu *, Backspace xóa lùi, Enter xong, Ctrl+C hoặc Ctrl+D hủy
 */
function askHidden(q) {
  return new Promise((res) => {
    const stdin = process.stdin; let s = "";
    process.stdout.write(q);
    stdin.setRawMode(true); stdin.setEncoding("utf8"); stdin.resume();
    const stop = () => { stdin.off("data", onData); stdin.setRawMode(false); stdin.pause(); process.stdout.write("\n"); };
    function onData(chunk) {
      for (const c of chunk) {
        if (c === "\r" || c === "\n") { stop(); res(s); return; }
        if (c === "\u0003" || c === "\u0004") { stop(); fail("Đã hủy."); }
        if (c === "\u007f" || c === "\b") { if (s.length) { s = [...s].slice(0, -1).join(""); process.stdout.write("\b \b"); } continue; }
        if (c >= " ") { s += c; process.stdout.write("*"); }
      }
    }
    stdin.on("data", onData);
  });
}

async function newPw() {
  const a = await ask("Mật khẩu: ", true);
  if (a.length < PW_MIN) fail(`Mật khẩu cần ít nhất ${PW_MIN} ký tự.`);
  const b = await ask("Nhập lại mật khẩu: ", true);
  if (a !== b) fail("Hai lần nhập không khớp.");
  return hashPw(a);
}

function checkName(name) {
  if (!NAME_RE.test(name)) fail("Tên tài khoản chỉ gồm chữ thường không dấu, số, dấu . _ -, dài 2 đến 32 ký tự.");
  return name;
}

const has = (name) => sql(`SELECT id FROM accounts WHERE name = '${name}'`).length > 0;
const fmtTime = (ms) => (ms ? new Date(ms).toLocaleString("vi-VN", { timeZone: "Asia/Ho_Chi_Minh" }) : "");

async function create(name) {
  if (has(name)) fail(`Đã có tài khoản ${name}.`);
  const h = await newPw();
  sql(`INSERT INTO accounts (name, pw_hash, created_at) VALUES ('${name}', '${h}', ${Date.now()})`);
  console.log(`Đã tạo tài khoản ${name}${local ? " (database chạy thử)" : ""}. Vào game, Cài đặt, tab Đồng bộ để đăng nhập.`);
}

async function resetPw(name) {
  if (!has(name)) fail(`Không có tài khoản ${name}.`);
  const h = await newPw();
  sql(`UPDATE accounts SET pw_hash = '${h}', fail_count = 0, locked_until = 0 WHERE name = '${name}'; DELETE FROM sessions WHERE account_id = (SELECT id FROM accounts WHERE name = '${name}')`);
  console.log(`Đã đặt lại mật khẩu ${name}, mọi máy phải đăng nhập lại.`);
}

function remove(name) {
  if (!has(name)) fail(`Không có tài khoản ${name}.`);
  sql(`DELETE FROM accounts WHERE name = '${name}'`);
  console.log(`Đã xóa tài khoản ${name}.`);
}

function list() {
  const rows = sql("SELECT a.name AS tk, (SELECT COUNT(*) FROM sessions WHERE account_id = a.id) AS phien, s.slot AS o, s.rev, s.name AS nhan_vat, s.lvl AS cap, s.sect AS phai, s.saved_at, s.device AS may FROM accounts a LEFT JOIN saves s ON s.account_id = a.id ORDER BY a.name, s.slot");
  if (!rows.length) { console.log("Chưa có tài khoản nào."); return; }
  console.table(rows.map((r) => ({ ...r, saved_at: fmtTime(r.saved_at) })));
}

/** Chạy không tham số: menu chọn việc, hỏi tên (và mật khẩu) như lệnh có tham số */
async function menu() {
  console.log(`Tài khoản đồng bộ save Lạc Hà Kiếm Ký${local ? " (database chạy thử)" : ""}
  1. Tạo tài khoản
  2. Đặt lại mật khẩu
  3. Xóa tài khoản
  4. Danh sách tài khoản`);
  const c = (await ask("Chọn 1–4: ")).trim();
  if (c === "4") return list();
  if (!["1", "2", "3"].includes(c)) fail("Không có lựa chọn đó.");
  const name = checkName((await ask("Tên tài khoản: ")).trim().toLowerCase());
  if (c === "1") return create(name);
  if (c === "2") return resetPw(name);
  const again = (await ask(`Xóa ${name} là mất mọi bản lưu và lịch sử trên server. Gõ lại tên để xác nhận: `)).trim().toLowerCase();
  if (again !== name) fail("Tên gõ lại không khớp, không xóa gì.");
  remove(name);
}

const name = String(rawName || "").toLowerCase();
if (!cmd) await menu();
else if (cmd === "tao") await create(checkName(name));
else if (cmd === "mat-khau") await resetPw(checkName(name));
else if (cmd === "xoa") {
  checkName(name);
  if (!sure) fail(`Xóa ${name} là mất mọi bản lưu và lịch sử trên server. Chạy lại kèm --chac nếu chắc chắn.`);
  remove(name);
} else if (cmd === "ds") list();
else fail("Dùng: node Tools/tai-khoan.mjs [tao|mat-khau|xoa|ds] [tên] [--local] [--chac]; không tham số thì hiện menu.");
