// Sinh dữ liệu đối chiếu cho Tools/JsCheck: node gen.mjs <thư mục ra> [hệ số số ca]
// Hàm toán: tệp nhị phân Float64 (đầu vào..., kết quả). Num/Fixed/Parse/Sort/Map: tệp văn bản.
import { writeFileSync, mkdirSync } from 'node:fs';
import { randomBytes } from 'node:crypto';

const OUT = process.argv[2] ?? './data';
const K = Number(process.argv[3] ?? 1);
mkdirSync(OUT, { recursive: true });

// ---- bộ sinh ngẫu nhiên có hạt giống (mulberry32), để chạy lại ra cùng dữ liệu ----
let seed = 0x2545F491;
const rnd = () => {
  seed |= 0; seed = (seed + 0x6D2B79F5) | 0;
  let t = Math.imul(seed ^ (seed >>> 15), 1 | seed);
  t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
  return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
};
const f64 = new Float64Array(1), u32 = new Uint32Array(f64.buffer), u64 = new BigUint64Array(f64.buffer);
const bitsRand = () => { u32[0] = (rnd() * 4294967296) >>> 0; u32[1] = (rnd() * 4294967296) >>> 0; return f64[0]; };
const uni = (a, b) => a + (b - a) * rnd();
const int = (a, b) => Math.floor(uni(a, b + 1));
const sign = () => (rnd() < 0.5 ? -1 : 1);
const logUni = (lo, hi) => Math.exp(uni(Math.log(lo), Math.log(hi)));
const nudge = (x, k) => { f64[0] = x; if (!isFinite(x) || x === 0) return x; u64[0] += BigInt(k); return f64[0]; };
const near = (x) => nudge(x, int(-3, 3));
const pick = (a) => a[Math.floor(rnd() * a.length)];
const hex = (x) => { f64[0] = x; return u64[0].toString(16).padStart(16, '0'); };

const SPECIAL = [0, -0, Infinity, -Infinity, NaN, Number.MIN_VALUE, -Number.MIN_VALUE, 2.2250738585072014e-308,
  -2.2250738585072014e-308, 2.225073858507201e-308, Number.MAX_VALUE, -Number.MAX_VALUE, 1, -1, 0.5, -0.5, 2, -2, 3, -3,
  Math.PI, -Math.PI, Math.PI / 2, Math.PI / 4, 1e-300, 1e300, 2 ** -27, 2 ** -28, 2 ** -54, 2 ** 52, 2 ** 53, 2 ** 63, 2 ** 64,
  2 ** -65, 2 ** 1023, 2 ** -1022, 0.1, 10, 100, 1e21, 1e-7];
const special = () => (rnd() < 0.5 ? pick(SPECIAL) : near(pick(SPECIAL)));

// Ghi tệp nhị phân: mỗi ca `arity` đầu vào + 1 kết quả
function emit(name, arity, n, gen, fn) {
  const buf = new Float64Array(n * (arity + 1));
  for (let i = 0; i < n; i++) {
    const a = gen(i);
    for (let j = 0; j < arity; j++) buf[i * (arity + 1) + j] = a[j];
    buf[i * (arity + 1) + arity] = fn(...a);
  }
  writeFileSync(`${OUT}/${name}.bin`, Buffer.from(buf.buffer));
  console.log(name, n);
}
// Chọn bộ sinh theo tỉ lệ: [[trọng số, hàm], ...]
const mix = (parts) => {
  const tot = parts.reduce((s, p) => s + p[0], 0);
  return () => { let r = rnd() * tot; for (const [w, g] of parts) { if ((r -= w) < 0) return g(); } return parts[0][1](); };
};

// ---- sin, cos ----
const trigGen = mix([
  [3, () => [bitsRand()]],
  [6, () => [uni(-10, 10)]],
  [2, () => [uni(-1000, 1000)]],
  [2, () => [sign() * logUni(1e-12, 1e5)]],
  [2, () => [sign() * logUni(1e5, 1e300)]],
  [1, () => [sign() * logUni(1e300, 1.7e308)]],
  [2, () => [near(int(-1e6, 1e6) * Math.PI / 2)]],
  [1, () => [near(int(-40, 40) * Math.PI / 4)]],
  [1, () => [near(sign() * pick([0.7853981633974483, 2.356194490192345, 823549.6, 2 ** -27, 0.3, 0.78125, 2 ** 19 * Math.PI / 2]))]],
  [2, () => [uni(-Math.PI, Math.PI)]],
  [1, () => [special()]],
]);
emit('sin', 1, 2_000_000 * K, trigGen, Math.sin);
emit('cos', 1, 2_000_000 * K, trigGen, Math.cos);

// ---- atan2 ----
const wide = () => sign() * logUni(1e-300, 1e300);
emit('atan2', 2, 2_000_000 * K, mix([
  [3, () => [bitsRand(), bitsRand()]],
  [8, () => [uni(-200, 200), uni(-200, 200)]],
  [2, () => [int(-200, 200), int(-200, 200)]],
  [3, () => [uni(-1, 1), uni(-1, 1)]],
  [2, () => [wide(), wide()]],
  [1, () => [special(), special()]],
  [1, () => [special(), uni(-10, 10)]],
  [1, () => [uni(-10, 10), special()]],
  [1, () => { const x = wide(); return [x * sign() * 2 ** int(55, 70), x]; }],
  [1, () => [uni(-10, 10), near(1)]],
]), Math.atan2);

// ---- exp ----
const LN2 = Math.LN2;
emit('exp', 1, 2_000_000 * K, mix([
  [3, () => [bitsRand()]],
  [8, () => [uni(-750, 750)]],
  [3, () => [uni(-20, 20)]],
  [2, () => [sign() * logUni(1e-20, 1)]],
  [2, () => [near(pick([0.5 * LN2, -0.5 * LN2, 1.5 * LN2, -1.5 * LN2, 709.782712893384, -745.1332191019411, -708.3964185322641, 2 ** -28, 1, -1, 709.7, -744]))]],
  [1, () => [int(-60, 60) * 0.05]],
  [1, () => [special()]],
]), Math.exp);

// ---- pow ----
emit('pow', 2, 2_000_000 * K, mix([
  [2, () => [bitsRand(), bitsRand()]],
  [3, () => [uni(0, 200), uni(-5, 5)]],
  [2, () => [int(1, 200), 2.45]],
  [2, () => [pick([1.35, 1.28, 2, 1.5, 1.1, 0.9, 10, 3, 0.5, 1.05]), int(-60, 220)]],
  [2, () => [uni(0, 2), uni(-1000, 1000)]],
  [2, () => [logUni(1e-300, 1e300), uni(-3, 3)]],
  [1, () => [-uni(0, 100), int(-30, 30)]],
  [1, () => [-uni(0, 100), uni(-30, 30)]],
  [2, () => { const x = uni(1.0001, 4); return [x, (1024 + uni(-1.5, 1.5)) / Math.log2(x)]; }],
  [2, () => { const x = uni(1.0001, 4); return [x, -(1022 + uni(-2, 56)) / Math.log2(x)]; }],
  [1, () => { const x = uni(1.0001, 4); return [-x, 2 * Math.round(-(1022 + uni(-2, 56)) / Math.log2(x) / 2) + 1]; }],
  [1, () => [special(), special()]],
  [1, () => [uni(-10, 10), special()]],
  [1, () => [special(), uni(-10, 10)]],
  [1, () => [nudge(1, int(-1000, 1000)), sign() * logUni(1, 1e18)]],
  [1, () => [sign() * logUni(4.9e-324, 2.2e-308), uni(-2, 2)]],
  [1, () => [uni(0, 100), sign() * logUni(1e-25, 1e-15)]],
]), Math.pow);

// ---- hypot ----
emit('hypot2', 2, 2_000_000 * K, mix([
  [3, () => [bitsRand(), bitsRand()]],
  [10, () => [uni(-200, 200), uni(-200, 200)]],
  [2, () => [int(-200, 200), int(-200, 200)]],
  [3, () => [wide(), wide()]],
  [1, () => [special(), special()]],
  [1, () => [special(), uni(-200, 200)]],
]), Math.hypot);
// nhiều đối số: [n, a0..a5, kết quả]
{
  const n = 400_000 * K, buf = new Float64Array(n * 8);
  const g = mix([[3, () => uni(-200, 200)], [1, () => bitsRand()], [1, () => wide()], [1, () => special()]]);
  for (let i = 0; i < n; i++) {
    const c = int(0, 6), a = [];
    for (let j = 0; j < c; j++) a.push(g());
    buf[i * 8] = c;
    for (let j = 0; j < 6; j++) buf[i * 8 + 1 + j] = j < c ? a[j] : 0;
    buf[i * 8 + 7] = Math.hypot(...a);
  }
  writeFileSync(`${OUT}/hypotn.bin`, Buffer.from(buf.buffer));
  console.log('hypotn', n);
}

// ---- Round, ToInt32, ToUint32 ----
emit('round', 1, 1_000_000 * K, mix([
  [3, () => [bitsRand()]],
  [3, () => [uni(-1e6, 1e6)]],
  [2, () => [int(-1e6, 1e6) + 0.5]],
  [2, () => [near(int(-100, 100) + 0.5)]],
  [1, () => [uni(-1, 1)]],
  [1, () => [sign() * near(pick([2 ** 52, 2 ** 52 - 0.5, 2 ** 53, 0.49999999999999994, 4503599627370495.5]))]],
  [1, () => [special()]],
]), Math.round);
const intGen = mix([
  [3, () => [bitsRand()]],
  [3, () => [uni(-1e10, 1e10)]],
  [2, () => [sign() * logUni(1, 1e20)]],
  [1, () => [sign() * near(pick([2 ** 31, 2 ** 32, 2 ** 31 - 1, 2 ** 52, 2 ** 53, 2 ** 64, 2 ** 31 + 0.5]))]],
  [1, () => [special()]],
]);
emit('toint32', 1, 1_000_000 * K, intGen, (x) => x | 0);
emit('touint32', 1, 1_000_000 * K, intGen, (x) => x >>> 0);
emit('imul', 2, 1_000_000 * K, () => [(rnd() * 4294967296) | 0, rnd() < 0.3 ? int(-1000, 1000) : (rnd() * 4294967296) | 0], Math.imul);

// ---- Num: hex \t String(x) ----
{
  const g = mix([
    [3, () => bitsRand()],
    [3, () => uni(-1000, 1000)],
    [2, () => int(-1e6, 1e6) / pick([10, 100, 1000, 3, 7])],
    [1, () => sign() * int(2 ** 53, 2 ** 70)],
    [2, () => sign() * logUni(1e-30, 1e30)],
    [1, () => sign() * logUni(4.9e-324, 1e-300)],
    [1, () => sign() * logUni(1e300, 1.79e308)],
    [2, () => near(sign() * pick([1e21, 1e-7, 1e-6, 1e20, 1e22, 1e-5, 1e15, 1e16, 1e17, 1, 0.1, 0.3, 2 ** 53, 2 ** 60, 2 ** -10]))],
    [1, () => near(10 ** int(-320, 308))],
    [1, () => near(2 ** int(-1074, 1023))],
    [1, () => uni(-1, 1) + uni(-1, 1)],
    [1, () => int(-100, 100) * 0.1 + int(-100, 100) * 0.01],
    [1, () => special()],
  ]);
  const n = 600_000 * K, lines = [];
  for (let i = 0; i < n; i++) { const x = g(); lines.push(hex(x) + '\t' + String(x)); }
  writeFileSync(`${OUT}/num.txt`, lines.join('\n') + '\n');
  console.log('num', n);
}

// ---- Fixed: hex \t d \t x.toFixed(d) ----
{
  const g = mix([
    [2, () => bitsRand()],
    [3, () => uni(-1000, 1000)],
    [2, () => int(-1e7, 1e7) / 1000],
    [2, () => near(int(-1e5, 1e5) / 1000 + 0.0005)],
    [2, () => int(-1e4, 1e4) + 0.5],
    [1, () => int(-1e5, 1e5) / 100 + 0.005],
    [1, () => sign() * logUni(1e15, 1e22)],
    [1, () => sign() * logUni(1e-10, 1e-3)],
    [1, () => near(sign() * pick([1e21, 0.5, 1.5, 2.5, 1.005, 1.045, 0.045, 8.345, 1.255, 1e-7]))],
    [1, () => special()],
  ]);
  const n = 600_000 * K, lines = [];
  for (let i = 0; i < n; i++) { const x = g(), d = int(0, 4); lines.push(hex(x) + '\t' + d + '\t' + x.toFixed(d)); }
  // vài ca d lớn
  for (let i = 0; i < 20_000; i++) { const x = g(), d = int(5, 100); lines.push(hex(x) + '\t' + d + '\t' + x.toFixed(d)); }
  writeFileSync(`${OUT}/fixed.txt`, lines.join('\n') + '\n');
  console.log('fixed', lines.length);
}

// ---- parseFloat, parseInt: JSON [chuỗi, hex parseFloat, hex parseInt] mỗi dòng ----
{
  const fixedCases = ['12', '  3.5abc', '', 'abc', '-0', '+0', '-', '+', '.', '.5', '5.', '-.5', '1e3', '1e', '1e+', '1e-2x', '1.5e+3.2',
    'Infinity', '-Infinity', '+Infinity', 'Infinityx', 'infinity', 'NaN', '0x1A', '0b11', '  \t\n12', '  7', '﻿8', ' 9',
    '1_000', '007', '-007.50', '12345678901234567890', '1.7976931348623157e308', '1e400', '-1e400', '4.9e-324', '1e-400', '0.1', '9007199254740993',
    '  -12.5px', '3,5', '١٢', 'e5', '-e5', '00.00', '.e1', '1..2', '+-1', '\u000b5', '\u00855'];
  const toks = [' ', '\t', '\n', '+', '-', '0', '1', '5', '9', '12', '.', 'e', 'E', 'e-', 'x', 'Infinity', 'abc', '0x', ' ', '　', '3.25', '1e5'];
  const all = [...fixedCases];
  for (let i = 0; i < 200_000 * K; i++) { let s = ''; const c = int(0, 7); for (let j = 0; j < c; j++) s += pick(toks); all.push(s); }
  writeFileSync(`${OUT}/parse.txt`, all.map((s) => JSON.stringify([s, hex(parseFloat(s)), hex(parseInt(s, 10))])).join('\n') + '\n');
  console.log('parse', all.length);
}

// ---- Sort ổn định: JSON [kiểu so sánh, mảng [k, v], thứ tự chỉ số sau khi sort] ----
{
  const lines = [];
  for (let i = 0; i < 30_000 * K; i++) {
    const n = int(0, 80), a = [];
    for (let j = 0; j < n; j++) a.push({ i: j, k: int(0, 6), v: rnd() < 0.2 ? NaN : int(-5, 5) / 2 });
    const mode = int(0, 2);
    const cmp = mode === 0 ? (x, y) => x.k - y.k : mode === 1 ? (x, y) => y.k - x.k || x.v - y.v : (x, y) => x.v - y.v;
    const b = a.slice().sort(cmp);
    lines.push(JSON.stringify([mode, a.map((o) => [o.k, Number.isNaN(o.v) ? 'NaN' : o.v]), b.map((o) => o.i)]));
  }
  writeFileSync(`${OUT}/sort.txt`, lines.join('\n') + '\n');
  console.log('sort', lines.length);
}

// ---- JsMap: JSON [các lệnh, Object.keys, Object.values] ----
{
  const pool = ['0', '1', '2', '10', '9', '01', '00', '-1', '-0', '1.5', '1e3', '4294967294', '4294967295', '4294967296', '99999999999',
    'a', 'b', 'abc', 'thieulam', 'q3b', '', ' 1', '1 ', '007', 'NaN', 'Infinity', 'toString', '__proto__x'];
  const lines = [];
  for (let i = 0; i < 30_000 * K; i++) {
    const o = {}, ops = [], n = int(0, 30);
    for (let j = 0; j < n; j++) {
      const k = rnd() < 0.7 ? pick(pool) : String(int(0, 5000000000));
      if (rnd() < 0.25) { ops.push(['d', k]); delete o[k]; } else { const v = int(0, 999); ops.push(['s', k, v]); o[k] = v; }
    }
    lines.push(JSON.stringify([ops, Object.keys(o), Object.values(o)]));
  }
  writeFileSync(`${OUT}/jsmap.txt`, lines.join('\n') + '\n');
  console.log('jsmap', lines.length);
}
