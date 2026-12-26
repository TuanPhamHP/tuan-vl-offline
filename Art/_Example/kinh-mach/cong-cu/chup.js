// Chụp mẫu: NODE_PATH=$(npm root -g) node chup.js (ảnh ra ../mockup)
const { chromium } = require('playwright'), D = require('path').resolve(__dirname, '../mockup'), T = process.argv[2];
const B = ['xem', 'thieu', 'xung', 'tang4', 'hut', 'tay', 'canh', 'chua', 'hoang', 'npdu', 'npcap', 'npthieu', 'npthanh', 'nphet'], C = ['xem', 'tang4', 'hut', 'tay', 'canh', 'npdu', 'npthanh'];
const S = [['ngang', 1195, 550, 2, B], ['nho', 834, 469, 2, [...C, 'xem&ca=1']], ['doc', 550, 1040, 2, [...C, 'xem&ca=1']], ['pc', 2000, 1125, 1, ['xem', 'tang4', 'hoang', 'npdu', 'npthanh']]];
(async () => { const b = await chromium.launch(); for (const [m, w, h, d, k] of S) for (const c of k) { const ten = `${m}-${c.replace('&ca=1', '-toan-do')}`; if (T && !ten.match(T)) continue;
  const p = await b.newPage({ viewport: { width: w, height: h }, deviceScaleFactor: d }); p.on('pageerror', e => console.log('LỖI', e.message)); await p.goto(`file://${D}/kinh-mach.html?man=${m}&canh=${c}`); await p.evaluate(() => document.fonts.ready);
  console.log(ten, JSON.stringify(await p.evaluate(() => kiem()))); await p.screenshot({ path: `${D}/${ten}.jpg`, quality: 86, type: 'jpeg' }); await p.close(); } await b.close(); })();
