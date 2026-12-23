// API đồng bộ save của Lạc Hà Kiếm Ký (chủ dự án duyệt 23/12/2026, Web/worker/README.md). Worker chỉ chạy cho /api/*
// (assets.run_worker_first trong wrangler.jsonc); mọi đường khác do tệp tĩnh của bản dựng web phục vụ như cũ.
// Save giữ nguyên chuỗi JSON máy gửi lên; Worker chỉ đọc số định dạng "v" để so, không sửa nội dung (nâng cấp save cũ ở game).
import { DUMMY_HASH, hashPw, randomToken, sha256hex, verifyPw } from "./pw.js";

/** Sai mật khẩu FAIL_MAX lần liền thì khóa tài khoản LOCK_MS */
const FAIL_MAX = 5, LOCK_MS = 5 * 60 * 1000;
/** Lịch sử: giữ HIST_KEEP bản mỗi ô; chỉ thêm bản mới khi bản gần nhất cũ hơn HIST_GAP_MS, khi đổi máy hoặc khi ghi đè lúc hai máy cùng sửa */
const HIST_KEEP = 20, HIST_GAP_MS = 15 * 60 * 1000;
/** Save dài hơn thì từ chối (mỗi dòng D1 tối đa 2 000 000 byte) */
const SAVE_MAX = 1900000;
const SLOT_MAX = 9;
/** Phiên chỉ ghi lại giờ dùng khi lần ghi trước cũ hơn SEEN_GAP_MS (đỡ một dòng ghi mỗi yêu cầu); bỏ không dùng quá SESSION_IDLE_MS thì hết hạn */
const SEEN_GAP_MS = 60 * 60 * 1000, SESSION_IDLE_MS = 90 * 24 * 3600 * 1000;
const NAME_RE = /^[a-z0-9_.-]{2,32}$/;
const PW_MIN = 6, PW_MAX = 128;

const JSON_HEADERS = { "Content-Type": "application/json; charset=utf-8", "Cache-Control": "no-store" };
const json = (o, status = 200) => new Response(JSON.stringify(o), { status, headers: JSON_HEADERS });

export default {
  async fetch(req, env) {
    const url = new URL(req.url);
    if (!url.pathname.startsWith("/api/")) return env.ASSETS.fetch(req);
    try { return await route(req, env, url); }
    catch (e) {
      console.error(JSON.stringify({ msg: "api lỗi", path: url.pathname, err: String((e && e.stack) || e) }));
      return json({ error: "loi_may_chu" }, 500);
    }
  },
};

async function route(req, env, url) {
  const p = url.pathname, m = req.method;
  if (p === "/api/login" && m === "POST") return login(req, env);
  const s = await session(req, env);
  if (!s) return json({ error: "chua_dang_nhap" }, 401);
  if (p === "/api/me" && m === "GET") return json({ name: s.name, device: s.device });
  if (p === "/api/logout" && m === "POST") {
    await env.DB.prepare("DELETE FROM sessions WHERE token_hash = ?").bind(s.th).run();
    return json({ ok: true });
  }
  if (p === "/api/logout-all" && m === "POST") {
    await env.DB.prepare("DELETE FROM sessions WHERE account_id = ?").bind(s.id).run();
    return json({ ok: true });
  }
  if (p === "/api/password" && m === "POST") return password(req, env, s);
  if (p === "/api/device" && m === "POST") return renameDevice(req, env, s);
  if (p === "/api/saves" && m === "GET") return listSaves(env, s);
  const sm = /^\/api\/saves\/(\d)$/.exec(p);
  if (sm) {
    const slot = Number(sm[1]);
    if (slot > SLOT_MAX) return json({ error: "o_luu_sai" }, 400);
    if (m === "GET") return getSave(env, s, slot);
    if (m === "PUT") return putSave(req, env, s, slot, url);
    if (m === "DELETE") return deleteSave(env, s, slot, url);
  }
  return json({ error: "khong_co" }, 404);
}

async function readBody(req) { try { return await req.json(); } catch { return null; } }

/** Tên máy hiện trong trạng thái đồng bộ và lịch sử (Điện thoại, Máy tính…), tối đa 32 ký tự, bỏ ký tự điều khiển */
function cleanDevice(d) {
  const t = String(d || "").replace(/[\u0000-\u001f\u007f]/g, "").trim().slice(0, 32);
  return t || "Máy không tên";
}

/** POST /api/login { name, password, device } → { token, name, device } */
async function login(req, env) {
  const b = await readBody(req);
  if (!b) return json({ error: "sai_du_lieu" }, 400);
  const name = String(b.name || "").trim().toLowerCase(), now = Date.now();
  const acc = NAME_RE.test(name)
    ? await env.DB.prepare("SELECT id, name, pw_hash, fail_count, locked_until FROM accounts WHERE name = ?").bind(name).first()
    : null;
  if (acc && acc.locked_until > now) return json({ error: "tam_khoa", retryAfter: Math.ceil((acc.locked_until - now) / 1000) }, 429);
  const ok = await verifyPw(String(b.password || ""), acc ? acc.pw_hash : DUMMY_HASH);
  if (!acc || !ok) {
    if (acc) {
      const f = acc.fail_count + 1, lock = f >= FAIL_MAX;
      await env.DB.prepare("UPDATE accounts SET fail_count = ?, locked_until = ? WHERE id = ?").bind(lock ? 0 : f, lock ? now + LOCK_MS : 0, acc.id).run();
    }
    return json({ error: "sai_ten_hoac_mat_khau" }, 401);
  }
  const token = randomToken(), th = await sha256hex(token), device = cleanDevice(b.device);
  await env.DB.batch([
    env.DB.prepare("UPDATE accounts SET fail_count = 0, locked_until = 0 WHERE id = ?").bind(acc.id),
    env.DB.prepare("DELETE FROM sessions WHERE account_id = ? AND seen_at < ?").bind(acc.id, now - SESSION_IDLE_MS),
    env.DB.prepare("INSERT INTO sessions (token_hash, account_id, device, created_at, seen_at) VALUES (?, ?, ?, ?, ?)").bind(th, acc.id, device, now, now),
  ]);
  return json({ token, name: acc.name, device });
}

/** Phiên từ "Authorization: Bearer <khóa>"; null nếu không có, sai hoặc đã hết hạn */
async function session(req, env) {
  const mt = /^Bearer ([A-Za-z0-9_-]{20,100})$/.exec(req.headers.get("Authorization") || "");
  if (!mt) return null;
  const th = await sha256hex(mt[1]);
  const r = await env.DB.prepare(
    "SELECT s.account_id AS id, s.device, s.seen_at, a.name FROM sessions s JOIN accounts a ON a.id = s.account_id WHERE s.token_hash = ?",
  ).bind(th).first();
  if (!r) return null;
  const now = Date.now();
  if (now - r.seen_at > SESSION_IDLE_MS) { await env.DB.prepare("DELETE FROM sessions WHERE token_hash = ?").bind(th).run(); return null; }
  if (now - r.seen_at > SEEN_GAP_MS) await env.DB.prepare("UPDATE sessions SET seen_at = ? WHERE token_hash = ?").bind(now, th).run();
  return { id: r.id, name: r.name, device: r.device, th };
}

/** POST /api/password { old, new }: đổi mật khẩu, đăng xuất mọi máy khác (giữ phiên đang dùng) */
async function password(req, env, s) {
  const b = await readBody(req);
  const np = String((b && b.new) || "");
  if (np.length < PW_MIN || np.length > PW_MAX) return json({ error: "mat_khau_moi_sai", min: PW_MIN, max: PW_MAX }, 400);
  const acc = await env.DB.prepare("SELECT pw_hash FROM accounts WHERE id = ?").bind(s.id).first();
  if (!acc || !(await verifyPw(String((b && b.old) || ""), acc.pw_hash))) return json({ error: "sai_mat_khau" }, 401);
  await env.DB.batch([
    env.DB.prepare("UPDATE accounts SET pw_hash = ? WHERE id = ?").bind(await hashPw(np), s.id),
    env.DB.prepare("DELETE FROM sessions WHERE account_id = ? AND token_hash != ?").bind(s.id, s.th),
  ]);
  return json({ ok: true });
}

/** POST /api/device { device }: đổi tên máy của phiên đang dùng */
async function renameDevice(req, env, s) {
  const b = await readBody(req), device = cleanDevice(b && b.device);
  await env.DB.prepare("UPDATE sessions SET device = ? WHERE token_hash = ?").bind(device, s.th).run();
  return json({ device });
}

const meta = (r) => ({ slot: r.slot, rev: r.rev, fmt: r.fmt, savedAt: r.saved_at, device: r.device, name: r.name, lvl: r.lvl, sect: r.sect, branch: r.branch, money: r.money });

/** GET /api/saves → { saves: [meta] }: mọi ô lưu của tài khoản, không kèm dữ liệu */
async function listSaves(env, s) {
  const r = await env.DB.prepare(
    "SELECT slot, rev, fmt, saved_at, device, name, lvl, sect, branch, money FROM saves WHERE account_id = ? ORDER BY slot",
  ).bind(s.id).all();
  return json({ saves: r.results.map(meta) });
}

/** GET /api/saves/<ô> → { slot, rev, fmt, savedAt, device, data: <save JSON nguyên vẹn> }; 404 nếu ô trống */
async function getSave(env, s, slot) {
  const r = await env.DB.prepare("SELECT slot, rev, fmt, saved_at, device, data FROM saves WHERE account_id = ? AND slot = ?").bind(s.id, slot).first();
  if (!r) return json({ error: "trong" }, 404);
  // Ghép chuỗi để trả save đúng từng byte đã lưu, không phân tích lại
  return new Response(
    `{"slot":${r.slot},"rev":${r.rev},"fmt":${r.fmt},"savedAt":${r.saved_at},"device":${JSON.stringify(r.device)},"data":${r.data}}`,
    { headers: JSON_HEADERS },
  );
}

/** Chép bản rev của ô vào lịch sử, trừ khi lịch sử đã có bản đó */
const copyToHist = (DB, acc, slot, rev) => DB.prepare(
  "INSERT INTO save_history (account_id, slot, rev, fmt, saved_at, device, data) SELECT account_id, slot, rev, fmt, saved_at, device, data FROM saves WHERE account_id = ? AND slot = ? AND rev = ? AND NOT EXISTS (SELECT 1 FROM save_history h WHERE h.account_id = ? AND h.slot = ? AND h.rev = ?)",
).bind(acc, slot, rev, acc, slot, rev);

const prune = (DB, acc, slot) => DB.prepare(
  "DELETE FROM save_history WHERE account_id = ? AND slot = ? AND id NOT IN (SELECT id FROM save_history WHERE account_id = ? AND slot = ? ORDER BY saved_at DESC, id DESC LIMIT ?)",
).bind(acc, slot, acc, slot, HIST_KEEP);

/**
 * DELETE /api/saves/<ô>?base=<rev đã đọc>: xóa ô lưu (người chơi xóa nhân vật ở màn chọn nhân vật). Bản đang lưu chép vào lịch sử
 * trước, nên vẫn khôi phục được. Lệch rev: 409 { error: "xung_dot", current }; ô trống: { ok: true }.
 */
async function deleteSave(env, s, slot, url) {
  const bs = url.searchParams.get("base");
  if (bs === null || !/^\d{1,15}$/.test(bs)) return json({ error: "thieu_base" }, 400);
  const DB = env.DB, base = Number(bs);
  const cur = await DB.prepare("SELECT slot, rev, fmt, saved_at, device, name, lvl, sect, branch, money FROM saves WHERE account_id = ? AND slot = ?").bind(s.id, slot).first();
  if (!cur) return json({ ok: true });
  if (cur.rev !== base) return json({ error: "xung_dot", current: meta(cur) }, 409);
  const res = await DB.batch([
    copyToHist(DB, s.id, slot, base),
    DB.prepare("DELETE FROM saves WHERE account_id = ? AND slot = ? AND rev = ?").bind(s.id, slot, base),
    prune(DB, s.id, slot),
  ]);
  if (!res[1].meta.changes) return json({ error: "xung_dot", current: null }, 409);
  return json({ ok: true });
}

/**
 * PUT /api/saves/<ô>?base=<rev đã đọc>[&force=1], thân là save JSON. Ghi được khi server còn đúng rev = base (ô trống là 0) và save
 * không có định dạng cũ hơn bản đang lưu; trả { rev, savedAt }. Lệch rev: 409 { error: "xung_dot", current }; định dạng cũ hơn:
 * 409 { error: "dinh_dang_cu", fmt }. force=1 (người chơi chọn giữ bản máy này), hay save mới đổi tên nhân vật, tụt cấp, thì bản
 * sắp bị đè được chép vào lịch sử trước.
 */
async function putSave(req, env, s, slot, url) {
  const bs = url.searchParams.get("base"), force = url.searchParams.get("force") === "1";
  if (bs === null || !/^\d{1,15}$/.test(bs)) return json({ error: "thieu_base" }, 400);
  const base = Number(bs);
  const text = await req.text();
  if (new TextEncoder().encode(text).length > SAVE_MAX) return json({ error: "save_qua_lon", max: SAVE_MAX }, 413);
  let d;
  try { d = JSON.parse(text); } catch { return json({ error: "save_hong" }, 400); }
  if (!d || typeof d !== "object" || Array.isArray(d) || typeof d.v !== "number") return json({ error: "save_hong" }, 400);
  const DB = env.DB, fmt = d.v, now = Date.now();
  const cur = await DB.prepare(
    "SELECT slot, rev, fmt, saved_at, device, name, lvl, sect, branch, money, (SELECT MAX(h.saved_at) FROM save_history h WHERE h.account_id = saves.account_id AND h.slot = saves.slot) AS hist_at FROM saves WHERE account_id = ? AND slot = ?",
  ).bind(s.id, slot).first();
  if ((cur ? cur.rev : 0) !== base) return json({ error: "xung_dot", current: cur ? meta(cur) : null }, 409);
  if (cur && fmt < cur.fmt) return json({ error: "dinh_dang_cu", fmt: cur.fmt }, 409);
  const next = base + 1;
  const keep = force || !cur || cur.device !== s.device || !cur.hist_at || now - cur.hist_at >= HIST_GAP_MS;
  // Save mới đổi tên nhân vật hoặc tụt cấp (lỡ tạo nhân vật mới, lấy nhầm bản cũ): giữ bản đang lưu trong lịch sử trước khi thay
  const replaced = cur && (d.name !== cur.name || (typeof d.lvl === "number" && typeof cur.lvl === "number" && d.lvl < cur.lvl));
  const st = [];
  if (cur && (force || replaced)) st.push(copyToHist(DB, s.id, slot, base));
  const wi = st.length;
  st.push(cur
    ? DB.prepare("UPDATE saves SET rev = ?, fmt = ?, saved_at = ?, device = ?, data = ? WHERE account_id = ? AND slot = ? AND rev = ? AND fmt <= ?")
      .bind(next, fmt, now, s.device, text, s.id, slot, base, fmt)
    : DB.prepare("INSERT INTO saves (account_id, slot, rev, fmt, saved_at, device, data) VALUES (?, ?, ?, ?, ?, ?, ?) ON CONFLICT DO NOTHING")
      .bind(s.id, slot, next, fmt, now, s.device, text));
  if (keep) st.push(copyToHist(DB, s.id, slot, next), prune(DB, s.id, slot));
  const res = await DB.batch(st);
  if (!res[wi].meta.changes) {
    // Máy khác ghi chen giữa lúc đọc và lúc ghi: các câu chép lịch sử cùng điều kiện rev nên cũng không chạy
    const now2 = await DB.prepare("SELECT slot, rev, fmt, saved_at, device, name, lvl, sect, branch, money FROM saves WHERE account_id = ? AND slot = ?").bind(s.id, slot).first();
    return json({ error: "xung_dot", current: now2 ? meta(now2) : null }, 409);
  }
  return json({ rev: next, savedAt: now });
}
