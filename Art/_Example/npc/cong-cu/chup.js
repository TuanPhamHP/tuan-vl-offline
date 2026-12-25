// Chụp mọi mẫu: NODE_PATH=$(npm root -g) node chup.js   (cần Playwright; đơn vị màn = đơn vị tờ)
const { chromium } = require('playwright'), D = __dirname + '/../mockup/';
const S = [['ngang', 1195, 550, 2.4, ['sugia', 'nhieuviec', 'thoren', 'baisu', 'sugia&do=1', 'sumon&chon=1', 'thuoc&chon=4', 'taphoa&chon=1', 'sugia&fx=cahai&t=6.9', 'sumon&fx=cahai&t=3.6']], ['nho', 834, 469, 1.6, ['nhieuviec', 'thoren', 'sumon', 'thuoc&chon=4', 'taphoa&chon=1']], ['doc', 550, 1040, 1.6, ['nhieuviec', 'sumon', 'thuoc&chon=4', 'taphoa']], ['pc', 2000, 1125, 1.6, ['sugia', 'thoren', 'sumon', 'thuoc&chon=4', 'taphoa&chon=1']]];
(async () => {
  const b = await chromium.launch();
  for (const [m, w, h, d, ks] of S) for (const k of ks) {
    const p = await b.newPage({ viewport: { width: w, height: h }, deviceScaleFactor: d });
    p.on('pageerror', e => console.log('LỖI', m, k, e.message));
    await p.goto(`file://${D}hoi-thoai-npc.html?man=${m}&mau=${k}`);
    await p.evaluate(() => document.fonts.ready); await p.waitForTimeout(200);
    console.log(m, k, await p.title());
    await p.screenshot({ path: D + (k.includes('do=') ? 'giai-phau' : `${m}-${k.split('&')[0]}${k.includes('fx=') ? '-hieu-ung' : ''}`) + '.jpg', quality: 88, type: 'jpeg' });
    await p.close();
  }
  await b.close();
})();
