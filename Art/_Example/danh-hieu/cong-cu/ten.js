// Tên trên nền khung: V[id] từ khung.json (cỡ ×4): w, h cỡ tranh, cx tâm ngang của chữ, chan chân chữ
// fs cỡ chữ, cap cấp (đổi màu, quầng), mo chưa có
const ten=(d,fs,cap,mo)=>{const k=fs/56,c=cap?Q[cap-1]:'#93a3ab',o=`-1px -1px 0 #000,1px -1px 0 #000,-1px 1px 0 #000,1px 1px 0 #000,0 0 2px #000`,x=cap==3?`,0 ${2*k+1}px ${3*k}px #000`:cap==4?`,0 0 ${14*k}px #ffb52e`:cap==5?`,0 0 ${10*k}px #ff4a1a,0 0 ${20*k}px #ff4a1a`:'';
const v=V[d.id];
return`<span class="dh" style="width:${v.w*k}px;height:${v.h*k}px;${mo?'filter:grayscale(1) brightness(.62);':''}"><img class="kh" src="${K[d.id]}" width="${v.w*k}" height="${v.h*k}"><b style="left:0;right:auto;width:${2*v.cx*k}px;font-size:${fs}px;line-height:${fs*1.362}px;top:${v.chan*k-fs*1.133}px;color:${c};text-shadow:${o}${x}">${d.ten}</b></span>`};
