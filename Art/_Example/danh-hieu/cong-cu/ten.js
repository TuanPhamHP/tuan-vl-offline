// Tên trên nền khung: tranh cao 136 (cỡ ×4), dòng giữa của chữ ở y = GIUA
const GIUA={1:90,2:90,3:87,4:90,5:90};
// tên trên nền: fs cỡ chữ, c màu, cap để thêm quầng
const ten=(d,fs,cap,mo)=>{const k=fs/56,c=cap?Q[cap-1]:'#93a3ab',o=`-1px -1px 0 #000,1px -1px 0 #000,-1px 1px 0 #000,1px 1px 0 #000,0 0 2px #000`,x=cap==3?`,0 ${2*k+1}px ${3*k}px #000`:cap==4?`,0 0 ${14*k}px #ffb52e`:cap==5?`,0 0 ${10*k}px #ff4a1a,0 0 ${20*k}px #ff4a1a`:'';
return`<span class="dh" style="width:${d.w*k}px;height:${136*k}px;${mo?'filter:grayscale(1) brightness(.62);':''}"><img class="kh" src="${K[d.id]}" width="${d.w*k}" height="${136*k}"><b style="font-size:${fs}px;line-height:${fs*1.362}px;top:${GIUA[d.id]*k-fs*.681}px;color:${c};text-shadow:${o}${x}">${d.ten}</b></span>`};
