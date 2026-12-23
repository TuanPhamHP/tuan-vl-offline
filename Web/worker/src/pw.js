// Băm, kiểm mật khẩu và sinh phiên đăng nhập bằng WebCrypto (chạy được cả trên Workers lẫn Node 22 cho lệnh tai-khoan.mjs).
// Mật khẩu lưu dạng "pbkdf2$<vòng>$<muối base64>$<băm base64>"; phiên đăng nhập là 32 byte ngẫu nhiên, D1 chỉ giữ SHA-256 của nó.

/** Vòng PBKDF2-SHA256: trần của WebCrypto trên Workers là 100 000 */
export const PBKDF2_ITER = 100000;

const enc = new TextEncoder();

function b64(u8) { let s = ""; for (const x of u8) s += String.fromCharCode(x); return btoa(s); }
function unb64(s) { const t = atob(s), u = new Uint8Array(t.length); for (let i = 0; i < t.length; i++) u[i] = t.charCodeAt(i); return u; }

async function derive(pw, salt, iter) {
  const k = await crypto.subtle.importKey("raw", enc.encode(pw), "PBKDF2", false, ["deriveBits"]);
  return new Uint8Array(await crypto.subtle.deriveBits({ name: "PBKDF2", hash: "SHA-256", salt, iterations: iter }, k, 256));
}

export async function hashPw(pw) {
  const salt = crypto.getRandomValues(new Uint8Array(16));
  return `pbkdf2$${PBKDF2_ITER}$${b64(salt)}$${b64(await derive(pw, salt, PBKDF2_ITER))}`;
}

/** Băm giả cho tên không có: vẫn chạy đủ PBKDF2 để thời gian trả lời không lộ tên nào tồn tại */
export const DUMMY_HASH = `pbkdf2$${PBKDF2_ITER}$${b64(new Uint8Array(16))}$${b64(new Uint8Array(32))}`;

export async function verifyPw(pw, stored) {
  const [kind, it, salt, hash] = String(stored).split("$");
  if (kind !== "pbkdf2" || !salt || !hash) return false;
  const want = unb64(hash), got = await derive(String(pw), unb64(salt), Number(it));
  if (want.length !== got.length) return false;
  let diff = 0; for (let i = 0; i < got.length; i++) diff |= got[i] ^ want[i];
  return diff === 0;
}

export function randomToken() {
  return b64(crypto.getRandomValues(new Uint8Array(32))).replace(/\+/g, "-").replace(/\//g, "_").replace(/=+$/, "");
}

export async function sha256hex(s) {
  const d = new Uint8Array(await crypto.subtle.digest("SHA-256", enc.encode(s)));
  let h = ""; for (const x of d) h += x.toString(16).padStart(2, "0");
  return h;
}
