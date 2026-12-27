// Chụp mẫu: NODE_PATH=$(npm root -g) node chup.js [lọc tên] (ảnh ra ../mockup)
const { chromium } = require('playwright'), D = require('path').resolve(__dirname, '../mockup'), T = process.argv[2];
const B = ['nst', 'nst-sach', 'nst-thieu', 'nst-mua', 'dv', 'cv', 'cv-luyen', 'cv-tam', 'cv-moi', 'cv-ky', 'cv-tach', 'cv-tiem', 'the-lh', 'the-bsm'];
const S = [['ngang', 1195, 550, 2], ['nho', 834, 469, 2], ['doc', 550, 1040, 2], ['pc', 2000, 1125, 1]];
(async () => { const b = await chromium.launch(); for (const [m, w, h, d] of S) for (const c of B) { const ten = `${m}-${c}`; if (T && !ten.match(T)) continue;
  const p = await b.newPage({ viewport: { width: w, height: h }, deviceScaleFactor: d }); p.on('pageerror', e => console.log('LỖI', e.message)); await p.goto(`file://${D}/mat-tich.html?man=${m}&canh=${c}`); await p.evaluate(() => document.fonts.ready);
  console.log(ten, JSON.stringify(await p.evaluate(() => kiem()))); await p.screenshot({ path: `${D}/${ten}.jpg`, quality: 86, type: 'jpeg' }); await p.close(); } await b.close(); })();
