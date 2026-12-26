// Chụp mẫu: NODE_PATH=$(npm root -g) node chup.js (ảnh ra ../mockup)
const { chromium } = require('playwright'), D = require('path').resolve(__dirname, '../mockup');
const S = [['ngang', 1195, 550, 2, ['kham', 'duc', 'thieu', 'thay&hoi=1', 'trong', 'ghep', 'ruong']], ['nho', 834, 469, 2, ['kham', 'duc', 'ghep', 'ruong']], ['doc', 550, 1040, 2, ['kham', 'thay', 'ghep', 'ruong']], ['pc', 2000, 1125, 1, ['kham', 'thay', 'ghep']]];
(async () => { const b = await chromium.launch(); const chup = async (url, w, h, d, ten, full) => { const p = await b.newPage({ viewport: { width: w, height: h }, deviceScaleFactor: d }); p.on('pageerror', e => console.log('LỖI', e.message)); await p.goto(`file://${D}/${url}`); await p.evaluate(() => document.fonts.ready); if (!full) console.log(ten, JSON.stringify(await p.evaluate(() => kiem()))); await p.screenshot({ path: `${D}/${ten}.jpg`, quality: 88, type: 'jpeg', fullPage: !!full }); await p.close(); };
  for (const [m, w, h, d, k] of S) for (const c of k) await chup(`hoi-thoai-hoan-nhan.html?man=${m}&canh=${c}`, w, h, d, `${m}-${c.split('&')[0]}`);
  await chup('the-do.html', 1360, 700, 2, 'the-do', 1); await b.close(); })();
