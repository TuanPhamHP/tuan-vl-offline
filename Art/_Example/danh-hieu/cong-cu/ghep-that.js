// Ghép danh hiệu lên ảnh chụp trong game thật: NODE_PATH=$(npm root -g) node ghep-that.js <đứng.png> <ngồi.png> <ngựa.png> <thư mục ra>
// Tỉ lệ đo từ ảnh 2868×1320: thanh máu 66 điểm = 115,5 px, tên 17 điểm rộng 156 px, tức 1,75 px mỗi điểm. Danh hiệu cỡ 14 điểm.
const {chromium}=require('playwright'),fs=require('fs'),path=require('path'),[,,A,B,C,R]=process.argv,K=1.75;
const TT=[['dung',A,525,1,2],['ngoi',B,532,2,4],['ngua',C,483,4,5]],CX=1434; // tên, ảnh, đỉnh chữ tên (px), id danh hiệu, cấp
(async()=>{const b=await chromium.launch(),p=await b.newPage({viewport:{width:1639,height:755},deviceScaleFactor:K});
await p.goto('file://'+path.resolve(__dirname,'../mockup/khung.html'));await p.evaluate(()=>document.fonts.ready);
const u=TT.map(t=>'data:image/png;base64,'+fs.readFileSync(t[1]).toString('base64'));
await p.evaluate(()=>{window.lop=(src,dinh,id,cap,CX,K)=>{const d=DH.find(x=>x.id==id),day=id==3?177.5:172;return`<img src="${src}" style="position:absolute;left:0;top:0;width:${2868/K}px;height:${1320/K}px;max-width:none"><div style="position:absolute;left:${CX/K-d.w/8}px;top:${dinh/K-3-day/4}px">${ten(d,14,cap)}</div>`}});
const ve=async(h,w,H,f)=>{await p.setViewportSize({width:Math.ceil(w/K),height:Math.ceil(H/K)});await p.evaluate(h=>{document.body.style.cssText='margin:0;padding:0;background:#15120f;width:auto';document.body.innerHTML=h},h);await p.evaluate(()=>Promise.all([...document.images].map(i=>i.decode())));await p.screenshot({path:path.join(R,f),clip:{x:0,y:0,width:w/K,height:H/K},type:f.endsWith('jpg')?'jpeg':'png',...(f.endsWith('jpg')?{quality:92}:{})})};
for(const[i,t]of TT.entries())await ve(await p.evaluate(a=>lop(...a),[u[i],t[2],t[3],t[4],CX,K]),2868,1320,`that-${t[0]}.jpg`);
// tấm cận: 3 tư thế × 5 danh hiệu, đúng từng điểm ảnh của ảnh chụp
const W=480,H=400,Y=[375,395,375];let h='';
for(const[i,t]of TT.entries())for(let j=1;j<=5;j++){await p.evaluate(a=>{document.body.innerHTML=lop(...a)},[u[i],t[2],j,[2,4,3,5,1][j-1],CX,K]);await p.setViewportSize({width:1639,height:755});await p.evaluate(()=>Promise.all([...document.images].map(i=>i.decode())));
const o=await p.screenshot({clip:{x:(CX-W/2)/K,y:Y[i]/K,width:W/K,height:H/K}});h+=`<img style="position:absolute;left:${(j-1)*(W+8)/K}px;top:${i*(H+8)/K}px;width:${W/K}px;height:${H/K}px" src="data:image/png;base64,${o.toString('base64')}">`}
await ve(h,5*(W+8)-8,3*(H+8)-8,'that-can-canh.png');await b.close()})()
