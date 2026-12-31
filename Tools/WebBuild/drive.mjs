// Mở một trang trong Chrome headless rồi nhận lệnh qua HTTP ở 127.0.0.1:<cổng> để điều khiển từng bước:
//   /shot?n=<tên>            chụp <thư mục>/<tên>.png
//   /click?x=&y=             bấm chuột trái tại (x, y)
//   /tap?x=&y=[&hold=ms]     chạm (cần TOUCH=1 lúc chạy)
//   /drag?x=&y=&x2=&y2=[&steps=12&hold=ms]  bấm chuột trái tại (x, y), kéo qua steps bước tới (x2, y2) rồi nhả
//   /type?t=<chữ>            gõ chữ (insertText)
//   /wheel?x=&y=&dy=        lăn chuột
//   /key?k=<Enter|Tab|Escape|Backspace|o|b|...>
//   /eval?js=<biểu thức>     chạy JS trong trang, trả kết quả
//   /quit                    đóng Chrome
// Dùng: [TOUCH=1] [DPR=2] node drive.mjs <url> <thư mục> <cổng điều khiển> [RxC=1280x720] [thư mục hồ sơ]
import { spawn } from 'node:child_process';
import { mkdirSync, appendFileSync, writeFileSync } from 'node:fs';
import http from 'node:http';
const [url, out, ctlPort, size = '1280x720', profArg] = process.argv.slice(2);
const [w, h] = size.split('x').map(Number);
mkdirSync(out, { recursive: true });
const prof = profArg || out + '/profile', log = out + '/console.log';
const port = 9300 + Math.floor(Math.random() * 500);
const ch = spawn('/usr/bin/google-chrome', ['--headless=new', '--use-angle=gl', '--ignore-gpu-blocklist', '--no-first-run', '--no-default-browser-check',
  `--remote-debugging-port=${port}`, `--user-data-dir=${prof}`, `--window-size=${w},${h}`, 'about:blank'], { stdio: 'ignore' });
const sleep = ms => new Promise(r => setTimeout(r, ms));
let target;
for (let i = 0; i < 60 && !target; i++) {
  try { const l = await (await fetch(`http://127.0.0.1:${port}/json/list`)).json(); target = l.find(t => t.type === 'page'); } catch { }
  if (!target) await sleep(250);
}
const ws = new WebSocket(target.webSocketDebuggerUrl);
await new Promise(r => ws.addEventListener('open', r, { once: true }));
let id = 0; const wait = new Map();
const send = (method, params = {}) => new Promise(r => { const i = ++id; wait.set(i, r); ws.send(JSON.stringify({ id: i, method, params })); });
ws.addEventListener('message', e => {
  const m = JSON.parse(e.data);
  if (m.id && wait.has(m.id)) { wait.get(m.id)(m.result ?? m.error); wait.delete(m.id); return; }
  if (m.method === 'Runtime.consoleAPICalled') appendFileSync(log, `[${m.params.type}] ` + m.params.args.map(a => a.value ?? a.description ?? '').join(' ') + '\n');
  if (m.method === 'Runtime.exceptionThrown') appendFileSync(log, '[exception] ' + (m.params.exceptionDetails?.exception?.description ?? m.params.exceptionDetails?.text) + '\n');
  if (m.method === 'Log.entryAdded') appendFileSync(log, `[log ${m.params.entry.level}] ${m.params.entry.text} ${m.params.entry.url ?? ''}\n`);
});
await send('Runtime.enable'); await send('Log.enable'); await send('Page.enable');
const touch = !!process.env.TOUCH;
await send('Emulation.setDeviceMetricsOverride', { width: w, height: h, deviceScaleFactor: Number(process.env.DPR || 1), mobile: touch });
if (touch) await send('Emulation.setTouchEmulationEnabled', { enabled: true, maxTouchPoints: 5 });
await send('Page.navigate', { url });
const KC = { Enter: [13, 'Enter'], Tab: [9, 'Tab'], Escape: [27, 'Escape'], Backspace: [8, 'Backspace'] };
http.createServer(async (req, res) => {
  const u = new URL(req.url, 'http://x'); const q = Object.fromEntries(u.searchParams);
  try {
    if (u.pathname === '/shot') { const s = await send('Page.captureScreenshot', { format: 'png' }); writeFileSync(`${out}/${q.n}.png`, Buffer.from(s.data, 'base64')); res.end(`${out}/${q.n}.png`); return; }
    if (u.pathname === '/click') {
      const x = Number(q.x), y = Number(q.y);
      await send('Input.dispatchMouseEvent', { type: 'mouseMoved', x, y });
      await send('Input.dispatchMouseEvent', { type: 'mousePressed', x, y, button: 'left', clickCount: 1 }); await sleep(60);
      await send('Input.dispatchMouseEvent', { type: 'mouseReleased', x, y, button: 'left', clickCount: 1 }); res.end('ok'); return;
    }
    if (u.pathname === '/drag') {
      const x = Number(q.x), y = Number(q.y), x2 = Number(q.x2), y2 = Number(q.y2), n = Number(q.steps || 12);
      await send('Input.dispatchMouseEvent', { type: 'mouseMoved', x, y });
      await send('Input.dispatchMouseEvent', { type: 'mousePressed', x, y, button: 'left', buttons: 1, clickCount: 1 }); await sleep(Number(q.hold || 120));
      for (let i = 1; i <= n; i++) { await send('Input.dispatchMouseEvent', { type: 'mouseMoved', x: x + (x2 - x) * i / n, y: y + (y2 - y) * i / n, button: 'left', buttons: 1 }); await sleep(40); }
      await sleep(120);
      await send('Input.dispatchMouseEvent', { type: 'mouseReleased', x: x2, y: y2, button: 'left', buttons: 0, clickCount: 1 }); res.end('ok'); return;
    }
    if (u.pathname === '/tap') {
      const x = Number(q.x), y = Number(q.y), pts = [{ x, y, id: 1 }];
      await send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: pts }); await sleep(Number(q.hold || 80));
      await send('Input.dispatchTouchEvent', { type: 'touchEnd', touchPoints: [] }); res.end('ok'); return;
    }
    if (u.pathname === '/wheel') { await send('Input.dispatchMouseEvent', { type: 'mouseWheel', x: Number(q.x), y: Number(q.y), deltaX: 0, deltaY: Number(q.dy || 300) }); res.end('ok'); return; }
    if (u.pathname === '/type') { for (const c of q.t) { await send('Input.dispatchKeyEvent', { type: 'keyDown', key: c, text: c }); await send('Input.dispatchKeyEvent', { type: 'keyUp', key: c }); await sleep(25); } res.end('ok'); return; }
    if (u.pathname === '/key') {
      const k = q.k, [vk, code] = KC[k] ?? [k.toUpperCase().charCodeAt(0), 'Key' + k.toUpperCase()];
      await send('Input.dispatchKeyEvent', { type: 'keyDown', key: k, code, windowsVirtualKeyCode: vk, nativeVirtualKeyCode: vk, ...(k.length === 1 ? { text: k } : {}) }); await sleep(80);
      await send('Input.dispatchKeyEvent', { type: 'keyUp', key: k, code, windowsVirtualKeyCode: vk, nativeVirtualKeyCode: vk }); res.end('ok'); return;
    }
    if (u.pathname === '/eval') { const r = await send('Runtime.evaluate', { expression: q.js, returnByValue: true, awaitPromise: true }); res.end(JSON.stringify(r.result?.value ?? r)); return; }
    if (u.pathname === '/quit') { res.end('bye'); ws.close(); ch.kill(); setTimeout(() => process.exit(0), 300); return; }
    res.statusCode = 404; res.end('?');
  } catch (e) { res.statusCode = 500; res.end(String(e)); }
}).listen(Number(ctlPort), '127.0.0.1');
console.log('sẵn sàng');
