// Bảng quản lý Danh hiệu (mẫu). ?man=ngang|nho|doc|pc &chon=1..5 &loc=tat|co|chua
const u=new URLSearchParams(location.search),man=u.get('man')||'ngang',f=n=>n.toLocaleString('vi');
const MAN={ngang:{w:1195,h:550,den:77.5},nho:{w:834,h:469,den:0},doc:{w:550,h:1040,den:0},pc:{w:2000,h:1125,den:0}};
let chon=+(u.get('chon')||1),loc=u.get('loc')||'tat';
// cấp đang có, số đang đếm, đang đeo
const ST=u.get('st')=='max'?{1:{c:5,n:3412,deo:1},2:{c:4,n:866},3:{c:5,n:1204300},4:{c:2,n:4},5:{c:3,n:702}}:{1:{c:2,n:412,deo:1},2:{c:1,n:212},3:{c:3,n:418200},4:{c:0,n:0},5:{c:0,n:64}};
const $=(s)=>document.querySelector(s),s=i=>ST[i],so=(d,a,c)=>d.kieu+a[c-1];
const tt=d=>s(d.id).deo?'<em class="tt deo">Đang đeo</em>':s(d.id).c?'<em class="tt co">Đã có</em>':'<em class="tt">Chưa có</em>';
const pct=d=>{const x=s(d.id);return x.c==5?1:Math.min(1,x.n/d.moc[x.c])};
const phu=d=>{const x=s(d.id);return x.c==5?'Đã tối đa':`Cấp ${x.c+1}: ${f(x.n)} / ${f(d.moc[x.c])}`};
const co=DH.filter(d=>s(d.id).c),cong=co.filter(d=>!s(d.id).deo);
const thu=[...DH].sort((a,b)=>(s(b.id).deo||0)-(s(a.id).deo||0)||s(b.id).c-s(a.id).c||pct(b)-pct(a));
function ve(){const fs=man=='pc'?18:man=='ngang'?15:man=='nho'?12.5:17,fl=man=='pc'?33:man=='ngang'?31:man=='nho'?25:31;
const L=thu.filter(d=>loc=='tat'||(loc=='co')==!!s(d.id).c),d=DH.find(x=>x.id==chon),x=s(chon),c=x.c,ke=c<5?c+1:0,c1=Math.max(1,c);
const hang=e=>`<div class="hg ${e.id==chon?'on':''}" data-i="${e.id}"><div class="n">${ten(e,fs,s(e.id).c,!s(e.id).c)}</div><div class="r">${tt(e)}<span>${s(e.id).c?`Cấp ${s(e.id).c}/5`:''}</span></div><div class="th"><i style="width:${pct(e)*100}%"></i></div><small>${phu(e)}</small></div>`;
const dong=(nh,a,bat)=>`<div class="hq ${bat?'bat':''}"><h5>${nh}<u>${bat?'Đang có tác dụng':c?'Đang nghỉ':'Chưa có'}</u></h5><p>${so(d,a,c1)}</p>${ke&&c?`<small>Cấp ${ke}: <b>${a[ke-1]}</b></small>`:c?'<small>Đã tối đa</small>':'<small>Số của cấp 1</small>'}</div>`;
const moc=`<div class="moc">${d.moc.map((m,i)=>`<div class="${i<c?'dat':''}" style="--c:${Q[i]}"><i>${i+1}</i><span>${f(m)}</span></div>`).join('')}</div>`;
const nut=(ic,t,mo)=>`<div class="anb ${mo?'mo':''}"><i style="background-image:url(${I[ic]})"></i>${t}</div>`;
const B=`<div class="trai"><div class="loc">${[['tat','Tất cả',5],['co','Đã có',co.length],['chua','Chưa có',5-co.length]].map(l=>`<a class="${loc==l[0]?'on':''}" data-l="${l[0]}">${l[1]} ${l[2]}</a>`).join('')}</div><div class="ds">${L.map(hang).join('')}</div></div>
<div class="phai"><div class="ct"><div class="dau">${ten(d,fl,c,!c)}<div class="cap">${tt(d)}<b>${c?`Cấp ${c}/5`:'Cấp 0/5'}</b></div></div><p class="loi">${d.loi}</p>
<div class="ck"><h5>Cách kiếm<u>${c==5?'Đã tối đa':`Cấp ${ke}: ${f(x.n)} / ${f(d.moc[c])} ${d.dv}`}</u></h5><p>${d.cach}</p>${moc}</div><div class="hai">${dong('Khi đeo',d.deo,x.deo)}${dong('Khi không đeo',d.ko,c&&!x.deo)}</div></div>
<div class="duoi"><p>${x.deo?'Tháo ra thì dòng khi không đeo có tác dụng.':c?'Đeo cái này thì danh hiệu đang đeo về dòng khi không đeo.':d.id==4?'Nhà còn thì danh hiệu chưa có.':'Chưa đủ mốc. Cứ từ từ, rồi sẽ tới.'}</p>${!c&&d.id==4?nut('ngu_cac','Tới Ngự Các'):x.deo?nut('bo','Tháo'):nut('mac','Đeo',!c)}</div></div>`;
const tong=`<div class="tong"><b>Cộng dồn khi không đeo</b>${cong.map(e=>`<span>${e.gon} <i>+${e.ko[s(e.id).c-1]}</i></span>`).join('')}</div>`;
const m=MAN[man],W=m.w-2*m.den,pc=man=='pc',bw=pc?1200:W-(man=='ngang'?0:16),bh=pc?660:m.h-(man=='ngang'?0:16);
document.body.className=man;document.body.innerHTML=`<div class="man" style="width:${m.w}px;height:${m.h}px"><div class="canh" style="background-image:url(${I.canh})"></div><div class="bang" style="width:${bw}px;height:${bh}px;left:${(m.w-bw)/2}px;top:${(m.h-bh)/2}px"><span class="gc a"></span><span class="gc c"></span><span class="gc e"></span><div class="hd"><h3>Danh hiệu</h3><span class="vi">Đã có <b>${co.length}/5</b></span><div class="an"><i style="background-image:url(${I.dong})"></i>${pc?'Đóng [Esc]':''}</div></div>${tong}<div class="in">${B}</div></div></div>`;
document.querySelectorAll('[data-i]').forEach(e=>e.onclick=()=>{chon=+e.dataset.i;ve()});document.querySelectorAll('[data-l]').forEach(e=>e.onclick=()=>{loc=e.dataset.l;ve()})}
ve();
