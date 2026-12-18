# Dựng hud.html rồi chụp bằng trình duyệt (Playwright, 1600 px, deviceScaleFactor 2) ra ../hud-o-chuot.png
import base64, math, os
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, *['..']*6))
IC = os.path.join(ROOT, 'Assets/Game/Art/Icons/Resources/Icons/Skills') + '/'
def ic(i): return 'data:image/png;base64,'+base64.b64encode(open(IC+'dg_'+i+'.png','rb').read()).decode()
EL={'kim':'#e8eef5','moc':'#7fe08a','thuy':'#6cc4ff','hoa':'#ff8a4a','tho':'#e0b85a','vo':'#a9dbe8'}
SK=[('kiemphap','Võ Đang Kiếm Pháp','vo',0,0,10),('tichduong','Tích Dương Kiếm Khí','hoa',18,4,10),('trienmong','Triền Mộng Kiếm Ý','moc',20,15,15),
('vonga','Vô Ngã Tâm Pháp','vo',30,30,20),('thaithanh','Thái Thanh Kiếm Khí','kim',25,15,25),('lacsuong','Lạc Sương Kiếm Ý','thuy',20,15,30),
('huyenvu','Huyền Vũ Kiếm Trận','tho',40,60,40),('ngukiem','Ngự Kiếm Quyết','vo',20,30,45),('batquai','Bát Quái Kiếm Khí','tho',50,12,55),
('thaicuc','Vô Thượng Thái Cực Kiếm','vo',100,30,60),('tamthanh','Thái Ất Tam Thanh Kiếm','kim',40,6,70),('thanmon','Thần Môn Thập Tam Kiếm','moc',45,10,80),
('dianinh','Địa Ninh Huyền Âm Kiếm','thuy',45,8,90),('thienthanh','Thiên Thanh Thuần Dương Kiếm','hoa',50,8,95),('chanvu','Chân Vũ Thất Tiệt Kiếm','vo',120,30,110)]
D={s[0]:s for s in SK}
HN={'vo':'Vô','kim':'Kim','moc':'Mộc','thuy':'Thủy','hoa':'Hỏa','tho':'Thổ'}

def slot(sid=None, d=90, side='L', key=None, lv=None, cd=None, cdtxt=None, mp=False, lock=False, empty=False, flash=None, hold=None, label=True, extra=''):
    bw = 3 if side=='L' else 2
    col = '#dfe7ef' if side=='L' else (EL[D[sid][2]] if sid else '#dfe7ef')
    st=f'width:{d}px;height:{d}px;'
    h=f'<div class="slot {extra}" style="{st}--bc:{col};--bw:{bw}px">'
    if empty:
        h+='<div class="emp"><span>+</span></div>'
    else:
        sc = '' if flash is None else f'transform:scale({flash[0]});'
        h+=f'<div class="face" style="{sc}"><img src="{ic(sid)}" class="{"gray" if mp else ""} {"dim" if lock else ""}"></div>'
        if cd is not None:
            a=cd*360
            h+=f'<div class="cd" style="background:conic-gradient(rgba(6,10,14,.62) 0deg {a}deg, transparent {a}deg)"></div>'
            h+=f'<svg class="ring" viewBox="0 0 100 100"><circle cx="50" cy="50" r="47" pathLength="100" stroke-dasharray="{100-cd*100} 100" /></svg>'
            h+=f'<div class="cdt" style="font-size:{int(d*0.3)}px">{cdtxt}</div>'
        if mp: h+='<div class="mpx">💧</div>'
        if lock: h+='<div class="lk">🔒</div>'
        if lv: h+=f'<div class="lv">{lv}</div>'
    if flash is not None and flash[1]>0:
        h+=f'<div class="fl" style="transform:scale({flash[1]});opacity:{flash[2]}"></div>'
    if hold is not None:
        h+=f'<svg class="hold" viewBox="0 0 100 100"><circle cx="50" cy="50" r="48" pathLength="100" stroke-dasharray="{hold*100} 100"/></svg>'
    if label and side in 'LR' and not extra.startswith('touch'):
        h+=f'<div class="side">{"Trái" if side=="L" else "Phải"}</div>'
    if key: h+=f'<div class="key {"hot" if flash and flash[3] else ""}">{key}</div>'
    h+='</div>'
    return h

def place(x,y,inner): return f'<div class="abs" style="left:{x}px;top:{y}px">{inner}</div>'

# ---------- 1. cụm chiêu máy tính ----------
u=62; W1,H1=640,430
cx,cy=W1-40-u*0.725, H1-40-u*0.725
big=slot('thaicuc',int(1.45*u),'L','F',lv=20)
s1=place(cx,cy,big)
a=math.radians(158); r=1.38*u; s1+=place(cx+r*math.cos(a), cy-r*math.sin(a), slot('tamthanh',int(0.8*u),'R','2',lv=18,cd=0.45,cdtxt='2,7'))
arc=['tichduong','trienmong','lacsuong','batquai','ngukiem']
for i,sid in enumerate(arc):
    a=math.radians(185-25*i); r=2.45*u
    kw=dict(mp=True) if sid=='batquai' else {}
    if sid=='lacsuong': kw=dict(cd=0.8,cdtxt='12')
    s1+=place(cx+r*math.cos(a), cy-r*math.sin(a), slot(sid,int(0.8*u),'A',str(i+3),lv=20,label=False,**kw))
a=math.radians(112); r=1.38*u
s1+=place(cx+r*math.cos(a), cy-r*math.sin(a), '<div class="lockbtn">🔓</div>')
s1+=place(150, 24, '<div class="note">cung tối đa 5 chiêu, 185° → 85°, bán kính 2,45u</div>')

# ---------- 2. dãy trạng thái ----------
states=[('Bình thường',slot('tichduong',90,'L','1',lv=20)),
('Hồi chiêu 3,4 s',slot('tichduong',90,'L','1',lv=20,cd=0.7,cdtxt='3,4')),
('Hồi chiêu 0,6 s',slot('tichduong',90,'L','1',lv=20,cd=0.15,cdtxt='0,6')),
('Thiếu nội lực',slot('batquai',90,'L','5',lv=20,mp=True)),
('Chưa học',slot('chanvu',90,'L',None,lock=True)),
('Ô trống',slot(None,90,'L',empty=True)),
('Ô phải (viền hệ)',slot('lacsuong',90,'R','4',lv=20)),
]
flash=[('Nạp phím · 0 s',(0.8,1.0,0.9,True)),('0,1 s',(0.95,1.12,0.6,True)),('0,3 s',(1,1.25,0,True)),('0,6 s',(1,1.25,0,False))]
s2=''.join(f'<div class="st"><div class="sb">{h}</div><div class="cap">{t}</div></div>' for t,h in states)
s2b=''.join(f'<div class="st"><div class="sb">{slot("trienmong",90,"R","3",lv=20,flash=f)}</div><div class="cap">{t}</div></div>' for t,f in flash)

# ---------- 3. bảng chọn nhanh ----------
keys={'tichduong':('1','L'),'trienmong':('3','R'),'thaithanh':('2','R'),'lacsuong':('4','R'),'batquai':('5','L'),'vonga':('Q','dot'),'ngukiem':('E','R'),'thaicuc':('F','L')}
cells=''
for i,s in enumerate(SK[:13]):
    sid=s[0]; k=keys.get(sid); cur = sid=='lacsuong'; hov = sid=='thaicuc'
    c=f'<div class="pc {"cur" if cur else ""} {"hov" if hov else ""}" style="--ec:{EL[s[2]]}"><img src="{ic(sid)}">'
    if k:
        c+=f'<div class="pk {"new" if hov else ""}">{k[0]}</div>'
        c+=f'<div class="pa">{"◂" if k[1]=="L" else ("▸" if k[1]=="R" else "●")}</div>'
    if cur: c+='<div class="ok">✓</div>'
    c+='</div>'; cells+=c
for s in SK[13:]:
    cells+=f'<div class="pc locked"><img src="{ic(s[0])}"><div class="lk2">🔒</div><div class="plv">{s[5]}</div></div>'
t=D['thaicuc']
s3=f'''<div class="panel"><div class="ph"><span class="dia"></span>Chiêu cho chuột phải<span class="x">✕</span></div>
<div class="sub">Bấm vào chiêu để đặt vào ô. Trỏ vào chiêu rồi bấm phím để gán phím.</div>
<div class="grid">{cells}</div>
<div class="info"><b>{t[1]}</b><span class="tag" style="color:{EL['vo']}">◆ Vô (mang hệ khắc)</span><span>Nội lực {t[3]}</span><span>Hồi {t[4]} s</span></div>
<div class="hint lit">Bấm phím để gán · Delete để xóa · ◂ nạp ô trái · ▸ nạp ô phải · ● dùng ngay</div></div>'''

# ---------- 4. cảm ứng ----------
W4,H4=760,380; tu=72
tcx,tcy=W4-44-tu*0.75, H4-26-tu*0.75
s4=place(tcx,tcy,slot('kiemphap',int(1.5*tu),'L',None,lv=20,extra='touch',label=False))
tarc=['thaicuc','tichduong','trienmong','lacsuong','batquai','tamthanh']
for i,sid in enumerate(tarc):
    a=math.radians(185-22*i); r=2.35*tu
    kw={}
    if sid=='lacsuong': kw=dict(hold=0.62)
    if sid=='batquai': kw=dict(cd=0.5,cdtxt='6')
    s4+=place(tcx+r*math.cos(a), tcy-r*math.sin(a), slot(sid,int(0.82*tu),'A',None,lv=20,label=False,extra='touch',**kw))
a=math.radians(185-22*3); r=2.35*tu
s4+=place(tcx+r*math.cos(a)-190, tcy-r*math.sin(a)-10, '<div class="tip">Giữ 0,4 s: vòng chạy quanh ô,<br>đủ vòng thì mở bảng chọn cho ô này</div>')
s4+=place(110,H4-110,'<div class="joy"><div class="knob"></div></div>')
s4+=place(34,24,'<div class="menu">☰</div>')

css='''
*{box-sizing:border-box}body{margin:0;background:#0b1016;color:#dfe7ef;font:14px/1.45 "Noto Sans","DejaVu Sans",sans-serif;width:1600px;padding:28px 32px}
h1{font-size:26px;margin:0 0 4px}h2{font-size:18px;margin:0 0 10px;color:#dfe7ef}h2 i{font-style:normal;color:#7fb4e6;font-weight:400;font-size:13px;margin-left:8px}
.sub0{color:#8a9aab;margin-bottom:18px}
.row{display:flex;gap:28px;margin-bottom:26px;align-items:flex-start}
.box{background:#111922;border:1px solid #24313f;border-radius:12px;padding:16px 18px}
.scene{position:relative;border-radius:10px;overflow:hidden;background:radial-gradient(ellipse at 30% 30%,#5f8f3e,#3f6b2a 70%);}
.scene:before{content:"";position:absolute;inset:0;background:repeating-linear-gradient(26.57deg,rgba(0,0,0,.06) 0 1px,transparent 1px 44px),repeating-linear-gradient(-26.57deg,rgba(0,0,0,.06) 0 1px,transparent 1px 44px)}
.abs{position:absolute;transform:translate(-50%,-50%)}
.slot{position:relative;border-radius:50%;}
.slot .face{position:absolute;inset:0;border-radius:50%;overflow:hidden;background:#0e141b;border:var(--bw) solid var(--bc);box-shadow:0 0 0 1px #0b1016,0 0 10px rgba(127,180,230,.25),inset 0 0 8px rgba(0,0,0,.6)}
.slot .face img{width:118%;height:118%;margin:-9%;display:block}
img.gray{filter:grayscale(1) brightness(.75) sepia(.15)}img.dim{opacity:.38;filter:grayscale(.6)}
.cd{position:absolute;inset:0;border-radius:50%}
.ring{position:absolute;inset:-1px;transform:rotate(-90deg)}.ring circle{fill:none;stroke:#7fb4e6;stroke-width:3}
.cdt{position:absolute;inset:0;display:flex;align-items:center;justify-content:center;font-weight:800;color:#fff;text-shadow:0 0 3px #000,0 1px 2px #000}
.mpx{position:absolute;right:-2px;bottom:-2px;width:24px;height:24px;border-radius:50%;background:#0e141b;border:1px solid #7f8a93;font-size:12px;display:flex;align-items:center;justify-content:center}
.mpx:after{content:"";position:absolute;width:26px;height:2px;background:#ff5a5a;transform:rotate(-45deg)}
.lk{position:absolute;inset:0;display:flex;align-items:center;justify-content:center;font-size:22px}
.lv{position:absolute;right:2px;bottom:-4px;font-size:11px;font-weight:700;background:#0e141b;border:1px solid #3a5470;border-radius:8px;padding:0 5px}
.emp{position:absolute;inset:0;border-radius:50%;border:2px dashed rgba(223,231,239,.35);display:flex;align-items:center;justify-content:center;background:rgba(14,20,27,.55)}
.emp span{font-size:34px;color:rgba(223,231,239,.5);font-weight:300}
.fl{position:absolute;inset:0;border-radius:50%;border:3px solid #7fb4e6;box-shadow:0 0 14px #7fb4e6}
.side{position:absolute;left:-6px;top:-6px;font-size:10px;font-weight:700;letter-spacing:.3px;background:#0e141b;color:#dfe7ef;border:1px solid #3a5470;border-radius:6px;padding:0 5px;line-height:16px}
.key{position:absolute;right:-6px;top:-6px;min-width:18px;text-align:center;font-size:11px;font-weight:800;background:#0e141b;color:#ffd35a;border:1px solid #6b5a22;border-radius:6px;padding:0 4px;line-height:16px}
.key.hot{background:#ffd35a;color:#1a1406;box-shadow:0 0 10px #ffd35a}
.hold{position:absolute;inset:-7px;width:calc(100% + 14px);transform:rotate(-90deg)}.hold circle{fill:none;stroke:#ffd35a;stroke-width:4;stroke-linecap:round}
.lockbtn{width:30px;height:30px;border-radius:50%;background:#0e141b;border:1px solid #3a5470;display:flex;align-items:center;justify-content:center;font-size:14px}
.note{font-size:11px;color:#e8f3e0;background:rgba(0,0,0,.35);padding:2px 6px;border-radius:6px;white-space:nowrap}
.states{display:flex;gap:16px;flex-wrap:wrap}.st{width:118px;text-align:center}.sb{height:112px;display:flex;align-items:center;justify-content:center}
.cap{font-size:12px;color:#a9b7c6}
.panel{width:430px;background:linear-gradient(#141e29,#0f171f);border:1px solid #3a5470;border-radius:10px;padding:12px 14px;box-shadow:0 0 0 1px #0b1016,0 8px 30px rgba(0,0,0,.5);clip-path:polygon(12px 0,100% 0,100% calc(100% - 12px),calc(100% - 12px) 100%,0 100%,0 12px)}
.ph{font-weight:800;font-size:15px;display:flex;align-items:center;gap:8px}.ph .x{margin-left:auto;color:#7f8a93}
.dia{width:9px;height:9px;background:#7fb4e6;transform:rotate(45deg);display:inline-block}
.sub{font-size:12px;color:#8a9aab;margin:4px 0 10px}
.grid{display:grid;grid-template-columns:repeat(5,56px);gap:8px;justify-content:center}
.pc{position:relative;width:56px;height:56px;border-radius:8px;border:1px solid #2b3a4a;background:#0e141b;overflow:visible}
.pc img{width:100%;height:100%;border-radius:7px;display:block}
.pc.cur{border:2px solid #dfe7ef}.pc.hov{transform:scale(1.08);border:2px solid #7fb4e6;box-shadow:0 0 12px rgba(127,180,230,.6);z-index:2}
.pc.locked img{opacity:.3;filter:grayscale(.7)}.lk2{position:absolute;inset:0;display:flex;align-items:center;justify-content:center;font-size:16px}
.plv{position:absolute;right:2px;bottom:1px;font-size:10px;color:#8a9aab}
.pk{position:absolute;right:-5px;top:-5px;font-size:10px;font-weight:800;background:#0e141b;color:#ffd35a;border:1px solid #6b5a22;border-radius:5px;padding:0 4px;line-height:15px}
.pk.new{transform:scale(1.3);background:#ffd35a;color:#1a1406}
.pa{position:absolute;left:-4px;bottom:-4px;font-size:10px;background:#0e141b;color:#7fb4e6;border:1px solid #3a5470;border-radius:5px;padding:0 3px;line-height:14px}
.ok{position:absolute;left:-5px;top:-5px;width:16px;height:16px;border-radius:50%;background:#dfe7ef;color:#0e141b;font-size:11px;font-weight:900;display:flex;align-items:center;justify-content:center}
.info{margin-top:12px;padding:7px 9px;background:#0b1118;border:1px solid #24313f;border-radius:6px;display:flex;gap:12px;font-size:12px;flex-wrap:wrap}.info b{font-size:13px}
.hint{margin-top:6px;font-size:11px;color:#7f8a93}.hint.lit{color:#ffd35a}
.phone{position:relative;border-radius:30px;border:10px solid #1b232c;box-shadow:0 0 0 2px #2b3a4a}
.joy{width:120px;height:120px;border-radius:50%;border:2px solid rgba(223,231,239,.35);background:rgba(14,20,27,.35);position:relative}.knob{position:absolute;left:35px;top:35px;width:50px;height:50px;border-radius:50%;background:rgba(223,231,239,.5)}
.menu{width:40px;height:40px;border-radius:10px;background:#0e141b;border:1px solid #3a5470;display:flex;align-items:center;justify-content:center;font-size:20px}
.tip{font-size:12px;background:#0e141b;border:1px solid #ffd35a;color:#ffd35a;border-radius:8px;padding:4px 8px;white-space:nowrap}
.spec{font-size:12.5px;color:#c3cfdb}.spec li{margin:3px 0}.spec b{color:#fff}
code{color:#ffd35a;font-size:12px}
'''
html=f'''<!doctype html><html><head><meta charset="utf-8"><style>{css}</style></head><body>
<h1>Hai ô chuột, bảng chọn nhanh, cảm ứng · Võ Đang</h1>
<div class="sub0">Mockup thiết kế cho HUD Unity (Hud.cs, HudLayout.cs). Icon thật ở Assets/Game/Art/Icons/Resources/Icons/Skills. u = 62 px trên máy tính, 72 px trên cảm ứng.</div>
<div class="row">
 <div class="box"><h2>1. Cụm chiêu máy tính<i>ô trái to ở góc, ô phải ở 158°, cung 5 chiêu</i></h2><div class="scene" style="width:{W1}px;height:{H1}px">{s1}</div></div>
 <div class="box" style="flex:1"><h2>2. Bảng chọn nhanh<i>đang trỏ Vô Thượng Thái Cực Kiếm, vừa bấm F</i></h2>{s3}
 <ul class="spec"><li><b>Mở</b>: chuột phải vào ô (như hiện tại), neo phía trên ô vừa bấm, khung <code>.panel.v1</code> nhỏ.</li>
 <li><b>Lưới</b> 5 cột, ô 56 px (cảm ứng 64 px), cách 8 px, xếp theo cấp mở; chiêu chưa học mờ 30% + khóa + cấp mở.</li>
 <li><b>Chip phím</b> góc trên phải; <b>◂ ▸</b> góc dưới trái = phím đó nạp vào ô trái hay phải; <b>●</b> = chiêu quanh thân dùng ngay.</li>
 <li><b>Đang ở ô này</b>: viền <code>--ac</code> 2 px + ✓. <b>Trỏ</b>: nhô 1,08, viền <code>--ac2</code>, dòng thông tin ở đáy, dòng hướng dẫn sáng vàng.</li>
 <li><b>Vừa gán</b>: chip nảy 1,3 → 1 trong 0,2 s; phím đó ở chiêu khác thì chip cũ mờ đi.</li></ul></div>
</div>
<div class="box" style="margin-bottom:26px"><h2>3. Trạng thái một ô<i>cỡ 90 px; ô phải dùng cùng quy tắc, viền 2 px màu hệ</i></h2>
<div class="states">{s2}</div>
<h2 style="margin-top:14px">Vừa nạp chiêu bằng phím<i>icon 0,8 → 1 trong 0,15 s · vòng --ac2 nở 1,0 → 1,25 rồi tan trong 0,3 s · chip phím sáng 0,6 s</i></h2>
<div class="states">{s2b}</div></div>
<div class="row">
 <div class="box"><h2>4. Cảm ứng xoay ngang<i>1 ô to + 6 ô cung, chạm là tung, giữ 0,4 s để đổi</i></h2>
 <div class="phone"><div class="scene" style="width:{W4}px;height:{H4}px;border-radius:20px">{s4}</div></div></div>
 <div class="box" style="flex:1"><h2>Quy cách</h2><ul class="spec">
 <li><b>Ô trái</b>: đường kính 1,45u, viền 3 px <code>--ac</code> của phái. <b>Ô phải</b>: 0,8u ở 158°, bán kính 1,38u, viền 2 px màu thân hệ của chiêu.</li>
 <li><b>Nhãn Trái/Phải</b> góc trên trái, chỉ khi dùng chuột. <b>Chip phím</b> góc trên phải, nền <code>#0e141b</code>, chữ <code>--bon #ffd35a</code>. Cấp chiêu góc dưới phải.</li>
 <li><b>Hồi chiêu</b>: quạt tối 62% quét theo chiều kim đồng hồ từ 12 giờ, số giây ở giữa (dưới 1 s một chữ số lẻ), vòng mảnh <code>--ac2</code> ở mép chạy theo tiến độ. Hồi xong: viền chớp 0,25 s.</li>
 <li><b>Thiếu nội lực</b>: icon tint <code>#7f8a93</code>, giọt nội lực gạch chéo đỏ góc dưới phải. <b>Chưa học</b>: mờ 38% + khóa. <b>Ô trống</b>: vòng nét đứt <code>--ac</code> 35% + dấu cộng.</li>
 <li><b>Cảm ứng</b>: bỏ khái niệm chuột trái/phải và chip "Đổi". Ô to 1,5u ở góc (u = max(64, touchSize)); ô phải cũ thành ô đầu cung; cung 6 ô 0,82u, bán kính 2,35u, từ 185° bước −22°. Chạm là tung. Giữ 0,4 s: vòng vàng chạy quanh ô, đủ vòng thì rung nhẹ và mở bảng chọn (ô 64 px) cho đúng ô đó. Bộ chiêu cảm ứng lưu trong cài đặt, không đụng save.</li>
 <li>Khung tròn là một tranh vòng 9-slice thang xám, tô bằng <code>-unity-background-image-tint-color</code>; quạt hồi chiêu vẽ bằng <code>Painter2D</code> (Arc + Fill).</li></ul></div>
</div>
</body></html>'''
open(os.path.join(HERE, 'hud.html'),'w').write(html)
print('ok')
