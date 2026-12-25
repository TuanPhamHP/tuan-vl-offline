import sys,json;sys.path.insert(0,'.')
from chu import *
L={x[0]:x for x in LOAI}
UV="unicode-range:U+0102-0103,U+0110-0111,U+0128-0129,U+0168-0169,U+01A0-01A1,U+01AF-01B0,U+0300-0301,U+0303-0304,U+0308-0309,U+0323,U+0329,U+1EA0-1EF9,U+20AB"
CSS=''.join(f"@font-face{{font-family:O;font-weight:{w};src:url(oswald-{s}-{w}-normal.woff2);{UV if s=='vietnamese' else 'unicode-range:U+0000-00FF,U+2000-206F,U+2212'}}}" for s in('vietnamese','latin') for w in(600,700))+'''
*{box-sizing:border-box;margin:0}body{width:1710px;height:842px;overflow:hidden;background:#0d0b22;font:600 19px/1.3 O;color:#f2ead8;position:relative}
.room{position:absolute;left:0;top:0;width:700px;height:842px;background:url(p/trong_to_linh_thu.png) 50% 60%/cover}
.top{position:absolute;left:0;right:0;top:0;height:62px;display:flex;align-items:center;gap:12px;padding:0 16px;background:linear-gradient(#0d0a20f5,#0d0a20c8 70%,#0d0a2000);z-index:5}
.chip{display:flex;align-items:center;gap:7px;background:#17132fd9;border:1.5px solid #5a4b86;border-radius:20px;padding:0 14px 0 6px;height:40px}.chip img{width:30px}
.cap{position:absolute;left:0;width:700px;text-align:center;top:88px;text-shadow:0 2px 8px #000}.cap h1{font:700 38px O;color:#ffe3a0}
.pn{position:absolute;right:0;top:62px;bottom:0;width:1010px;background:#120f28;border-left:2.5px solid #c99a3e;padding:12px 20px;display:flex;flex-direction:column;gap:10px}
.r{display:flex;align-items:center;gap:10px}.sp{flex:1}.b{background:#1b1738;border:1.5px solid #40356b;border-radius:12px;padding:9px 14px}
h2{font:700 24px/1.2 O;color:#ffe3a0}h3{font:700 20px/1.2 O;color:#ffe3a0}.mu{color:#b9b0d4}.cy{color:#8fe6ff}.ok{color:#6fe0a0}.ng{color:#ff8a7a}.vg{color:#ffc94d}.s{font-size:17px}
.tab{flex:1;display:flex;align-items:center;justify-content:center;gap:8px;height:62px;border-radius:12px;background:#1b1738;border:1.5px solid #40356b;font-size:21px;opacity:.75}.tab img{height:50px}.tab.on{opacity:1;background:#1d5870;border-color:#73e2ff}
.ib{display:flex;flex-direction:column;align-items:center;justify-content:center;width:92px;height:92px;border-radius:14px;background:radial-gradient(circle at 50% 30%,#3a3068,#1a1536);border:2px solid #6c5aa3;font:700 17px/1 O;gap:3px;flex:none;position:relative}.ib img{width:62px;height:62px;object-fit:contain}.ib.g{border-color:#ffd97a;background:radial-gradient(circle at 50% 30%,#b0742a,#4a2410)}.ib.n{width:82px;height:82px}.ib.n img{width:50px;height:50px}.ib.on{border-color:#73e2ff;background:#1d5870}
.bar{height:22px;border-radius:11px;background:#090717;border:1.5px solid #5a4b86;overflow:hidden;position:relative}.bar i{position:absolute;left:0;top:0;bottom:0;border-radius:11px;background:linear-gradient(90deg,#3e6cf0,#7ff0ff)}.bar.x i{background:linear-gradient(90deg,#c98a2c,#ffd97a)}.bar.hi i{background:linear-gradient(90deg,#2e9a62,#7df0b0)}.bar.mi i{background:linear-gradient(90deg,#c98a2c,#ffd35a)}.bar.lo i{background:linear-gradient(90deg,#a8262a,#ff7a62)}.bar span{position:absolute;inset:0;text-align:center;font:700 17px/19px O;text-shadow:0 1px 3px #000,0 0 3px #000}
.grid{display:grid;grid-template-columns:repeat(4,1fr);gap:10px;flex:1}
.c{position:relative;background:#1b1738;border:2px solid #40356b;border-radius:13px;padding:6px 10px 8px;display:flex;flex-direction:column;justify-content:flex-end;gap:4px}.c .pt{flex:1;display:grid;place-items:end center;min-height:0;background:radial-gradient(ellipse at 50% 75%,#4aa8e055,#0000 65%)}.c .pt img{height:116px;max-width:170px;object-fit:contain}
.c.lo{border-color:#ffb13d}.c.la{border-color:#ff6a5a;background:#2b1530}.c.la .pt{background:none}.c.la .pt img{filter:saturate(.45) brightness(.72)}.c .seal{position:absolute;right:8px;top:44px;width:62px;transform:rotate(-10deg)}.c .zz{position:absolute;left:14px;top:46px;width:64px}
.lv{position:absolute;left:4px;top:4px;width:44px;height:48px;background:url(p/huy_hieu_cap.png) center/contain no-repeat;display:grid;place-items:center;font:700 18px/1 O;color:#ffe3a0;padding-bottom:4px}
.jb{position:absolute;right:7px;top:6px;width:36px;height:36px;border-radius:9px;background:#120f28;border:1.5px solid #6c5aa3;padding:2px;object-fit:contain}
.mn{position:relative;width:75px;height:84px;border-radius:10px;border:2px solid #40356b;background:#1b1738;display:grid;place-items:end center;overflow:hidden;flex:none;padding-bottom:9px}.mn img.p{height:66px;max-width:70px;object-fit:contain}.mn u{position:absolute;left:4px;right:4px;bottom:3px;height:5px;border-radius:3px;background:#090717;overflow:hidden}.mn u:after{content:'';display:block;height:100%;width:var(--v);background:var(--k)}.mn.on{box-shadow:0 0 0 3px #73e2ff}.mn.la{border-color:#ff6a5a;background:#2b1530}.mn.la .p{filter:saturate(.45) brightness(.7)}.mn .seal{position:absolute;right:1px;top:1px;width:30px}.mn.lo{border-color:#ffb13d}
.kn{display:grid;grid-template-columns:repeat(4,1fr);gap:9px}.k{display:flex;gap:9px;align-items:center;line-height:1.18}.k img{width:62px;height:62px;border-radius:12px;border:2px solid #c99a3e;background:radial-gradient(circle at 50% 35%,#3a3068,#120f28);padding:3px;flex:none}.k.no{opacity:.5}.k.no img{filter:grayscale(1);border-color:#40356b}
.sl{width:98px;height:98px;border-radius:10px;background:#0b0920;border:2px solid #53e08c;position:relative;display:grid;place-items:center;flex:none}.sl img{width:78px}.sl em{position:absolute;right:4px;bottom:-1px;font:700 18px O;color:#7df0b0;text-shadow:0 0 4px #000,0 0 4px #000}.sl.w{border-color:#6c5aa3}
.sw{display:flex;align-items:center;gap:9px;height:62px;padding:0 14px 0 8px;border-radius:12px;background:#1b1738;border:1.5px solid #40356b}.sw img{height:48px}.sw .t{width:58px;height:30px;border-radius:15px;background:#2e9a62;position:relative}.sw .t{background:#40356b!important}.sw .t:after{content:'';position:absolute;left:3px;top:3px;width:24px;height:24px;border-radius:50%;background:#fff}
.say{position:absolute;transform:translate(-50%,-100%);background:#fff7e2;color:#33241a;border-radius:12px;padding:4px 12px;font:600 19px O;white-space:nowrap}.say:after{content:'';position:absolute;left:50%;bottom:-8px;border:8px solid transparent;border-bottom:0;border-top-color:#fff7e2;margin-left:-8px}
.lb{position:absolute;transform:translateX(-50%);background:#120f28e0;border:1.5px solid #c99a3e;border-radius:8px;padding:0 11px;font:700 19px/29px O;color:#ffeec4;white-space:nowrap}
'''
im=lambda n,c='':f'<img src="p/{n}.png" class="{c}">'
JN=dict(VIEC);kc=lambda v:'lo' if v<30 else 'mi' if v<50 else 'hi'
top=lambda bk='':f'<div class="top"><h2 style="font-size:27px">Tổ Linh Thú</h2><div class="chip" style="padding-left:14px">Ngày 214</div><div class="chip">{im("tien_nguyen_khi")}12.480</div><div class="chip">{im("tien_ban_nguyen")}6.120</div><div class="sp"></div>{bk}<div class="chip" style="padding-left:14px">Về đảo</div></div>'
room=lambda s:f'<div class="room"></div><div class="cap"><h1>Tổ Linh Thú</h1><div>{s}</div></div>'
tabs=lambda a:f'<div class="r"><div class="tab {"on" if a==0 else ""}" style="flex:0 0 235px">{im("nut_hoa")}Hóa sinh</div><div class="tab {"on" if a==1 else ""}" style="flex:0 0 235px">{im("linhthu_meo")}Linh thú</div><div class="sp"></div>'
sw=f'<div class="sw">{im("nut_tu_cho_an")}<div style="line-height:1.15">Tự cho ăn<br><span class="s mu">đang tắt · dưới 50</span></div><div class="t"></div></div>'
D=[('gau','Cụ Phệ',7,0,'khai'),('meo','Lão Ngáp',4,0,'gac'),('coc','Tiểu Xu',9,18,'khai'),('rua','Lão Chậm',12,27,'trong'),('cao','A Tám',6,44,'phu'),('chuot','Bé Lủm',5,52,'hai'),('soi','Tư Hú',8,63,'nuoi'),('ho','Đại Vằn',3,70,'gac'),('trau','Tiểu Nghé',11,86,'trong'),('rong','Cậu Khè',10,91,'phu'),('chuot','Út Râu',2,94,'hai'),('trau','Chú Ụt',1,98,'trong')]
def the(d):
    k,n,l,v,j=d;c='la' if v==0 else 'lo' if v<30 else ''
    return f'<div class="c {c}"><div class="pt">{im("linhthu_"+k+("_luoi" if v==0 else ""))}</div><div class="lv">{l}</div>{im("do_"+j,"jb")}'+(im('zzz','zz')+im('an_luoi','seal') if v==0 else '')+f'<div class="r" style="gap:6px"><b style="font-size:20px">{n}</b><div class="sp"></div><span class="s {"ng" if v==0 else "vg" if v<30 else "mu"}">{"lười rồi" if v==0 else "sắp lười" if v<30 else JN[j]}</span></div><div class="bar {kc(v)}"><i style="width:{v}%"></i><span>{v}</span></div></div>'
def mini(d,on):
    k,n,l,v,j=d;c='la' if v==0 else 'lo' if v<30 else ''
    return f'<div class="mn {c} {"on" if on else ""}" style="--v:{v}%;--k:{"#ff7a62" if v<30 else "#ffd35a" if v<50 else "#7df0b0"}">{im("linhthu_"+k,"p")}{im("an_luoi","seal") if v==0 else ""}<u></u></div>'
def ct(i,st,xp,food,wish,saycau):
    d=D[i];k,n,l,v,j=d;_,ten,_,hop,lore=L[k];need=10*l
    s=top('<div class="chip" style="padding-left:14px;border-color:#73e2ff">Cả đàn</div>')+room(f'12/12 linh thú · <span class="ng">2 con đang lười</span>')
    s+=f'<img src="p/linhthu_{k}{"_luoi" if v==0 else ""}.png" style="position:absolute;left:350px;top:{610 if v else 640}px;transform:translate(-50%,-50%);height:{230 if v==0 else 260}px;filter:drop-shadow(0 12px 12px #000a)">'
    if v==0:s+='<img src="p/zzz.png" style="position:absolute;left:470px;top:470px;width:110px">'
    s+=f'<div class="say" style="left:350px;top:{470 if v else 495}px">{saycau}</div>'
    s+=f'<div class="pn"><div class="r" style="gap:6px">{"".join(mini(x,x is d) for x in D)}</div>'
    s+=f'<div class="b r" style="gap:16px;align-items:stretch"><div style="width:150px;position:relative;display:grid;place-items:end center;background:radial-gradient(ellipse at 50% 70%,#4aa8e066,#0000 68%)">{im("linhthu_"+k).replace(">",""" style="max-width:150px;height:158px;object-fit:contain">""")}<div class="lv" style="width:54px;height:59px;left:-6px;top:-6px;font-size:22px">{l}</div></div><div style="flex:1;display:flex;flex-direction:column;gap:6px"><div class="r"><h2>{n}</h2><span class="cy">{ten}</span><span class="s mu">hợp {hop}</span><div class="sp"></div>{"<b class=ng>Lười biếng</b>" if v==0 else ""}</div><div class="s mu" style="line-height:1.25">{lore}</div>'
    s+=f'<div class="r"><span style="width:92px">Cấp {l}</span><div class="bar x" style="flex:1"><i style="width:{xp*100//need}%"></i><span>{xp}/{need} ngày</span></div></div><div class="r"><span style="width:92px">Chăm chỉ</span><div class="bar {kc(v)}" style="flex:1"><i style="width:{v}%"></i><span>{v}/100</span></div></div>'
    s+='<div class="r" style="gap:26px">'+''.join(f'<span class="mu">{a} <b style="color:#f2ead8;font-size:21px">{b}</b></span>' for a,b in zip(('Linh căn','Ngộ tính','Thể lực'),st))+f'</div></div></div>'
    s+='<div class="r" style="gap:8px"><h3 style="width:62px">Việc</h3>'+''.join(f'<div class="ib n {"on" if a==j else ""}" style="width:118px">{im("do_"+a)}<span>{b}</span></div>' for a,b in VIEC)+f'<div class="ib n" style="width:92px">{im("zzz")}<span>Nghỉ</span></div></div>'
    s+=f'<div class="b"><div class="r" style="margin-bottom:7px"><h3>Kỹ năng {JN[j]}</h3><span class="s mu">đổi việc thì đổi bộ kỹ năng</span></div><div class="kn">'+''.join(f'<div class="k {"" if l>=m else "no"}">{im(f"kn_{j}_{m}")}<div><b>{KN[j][q][0]}</b><br><span class="s {"mu" if l>=m else "vg"}">{KN[j][q][1] if l>=m else f"mở ở cấp {m}"}</span></div></div>' for q,m in enumerate(MOC))+'</div></div>'
    s+=f'<div class="r" style="align-items:stretch;flex:1"><div class="b" style="flex:1.45"><div class="r" style="margin-bottom:7px">{im("nut_cho_an").replace(">",""" style="height:34px">""")}<h3>Cho ăn</h3><span class="s mu">chạm một món là ăn ngay</span></div><div class="r" style="gap:8px">'+''.join(f'<div class="sl">{im(a)}<em>+{b}</em></div>' for a,b in food)+f'</div><div class="r s" style="margin-top:14px"><img src="p/nut_tu_cho_an.png" style="height:30px"><span>Tự cho ăn cả đàn, con nào dưới 50 thì ăn món rẻ nhất</span><div class="sp"></div><div class="sw" style="height:30px;border:0;padding:0;background:none"><div class="t"></div></div></div></div><div class="b" style="flex:1;display:flex;flex-direction:column;gap:7px"><div class="r"><h3>Thưởng đan</h3><div class="sp"></div>{"".join(f'<div class="sl w" style="width:62px;height:62px"><img src="p/{a}.png" style="width:50px"></div>' for a in("dan_tu_linh_dan","dan_huyet_khi_dan","dan_nguyen_khi_dan"))}</div><h3>Tâm nguyện</h3>{wish}</div></div></div>'
    return s
def hoa():
    C=[('chuot','Bé Hột',(62,41,55)),('rong','Cậu Nhang',(38,77,30)),('coc','Lão Phình',(29,35,79))]
    s=top()+room('11/12 linh thú')+f'<div class="pn">{tabs(0)}<span class="mu">Còn 1 chỗ trong tổ</span></div><h2>Ba luồng linh khí vừa mọc tai mọc đuôi, giữ lại một con</h2><div style="display:grid;grid-template-columns:repeat(3,1fr);gap:12px;flex:1">'
    for i,(k,n,st) in enumerate(C):
        _,ten,_,hop,lore=L[k]
        s+=f'<div class="b" style="display:flex;flex-direction:column;align-items:center;gap:6px;{"border-color:#ffd35a;background:#2b2342" if i==1 else ""}"><div style="height:205px;width:100%;display:grid;place-items:end center;background:radial-gradient(circle at 50% 60%,#4aa8e066,#0000 65%)">{im("linhthu_"+k).replace(">",""" style="height:198px">""")}</div><h2>{n}</h2><div class="r" style="gap:8px"><span class="cy">{ten}</span><span class="s mu">hợp {hop}</span></div><div class="s mu" style="text-align:center;min-height:68px">{lore}</div><div style="width:100%;display:grid;grid-template-columns:auto 1fr auto;gap:3px 10px;align-items:center">'+''.join(f'<span class="mu">{a}</span><div class="bar" style="height:12px"><i style="width:{b}%"></i></div><b>{b}</b>' for a,b in zip(('Linh căn','Ngộ tính','Thể lực'),st))+'</div></div>'
    return s+f'</div><div class="r"><span class="mu">Hai luồng không chọn tan về thức hải, lần sau lại mọc tai khác.</span><div class="sp"></div><div class="ib">{im("nut_hoa")}<span>Lại</span></div><div class="ib g">{im("nut_hoa")}<span>Giữ</span></div></div></div>'
def dao():
    J=json.load(open('/tmp/m/dao.json'));P=[x for x in J['labels']];z=1710/J['W'];s=f'<img src="dao.jpg" style="position:absolute;width:1710px;left:0;top:0">';v=[x for x in P if x['k']=='viec']
    cau=[None,'“Cây ơi lớn nhanh, ta còn đi ngủ.”','“Lửa vừa rồi, đừng ai thở mạnh.”',None,'“Ai đó? À, cái bóng của ta.”','“Xếp hàng! Con nào chen thì ăn sau!”',None,None,'','']
    for i,x in enumerate(v):
        X,Y=x['x']*z,x['y']*z
        if i in(1,2,5):s+=f'<div class="say" style="left:{X}px;top:{Y-8}px">{cau[i]}</div>'
        if i==9:s+=f'<img src="p/zzz.png" style="position:absolute;left:{X+4}px;top:{Y-40}px;width:62px">'
        if i==6:s+=f'<img src="p/may_len_cap.png" style="position:absolute;left:{X}px;top:{Y+34}px;width:120px;transform:translate(-50%,-50%)"><div class="lb" style="left:{X}px;top:{Y-40}px;border-color:#ffd97a">Bé Lủm lên cấp 6</div>'
    for x in P:
        if x['n'] in('Tổ Linh Thú','Đan phòng','Linh súc viên','Linh Điền'):
            yy=max(8,x['y']*z);s+=f'<div class="lb" style="left:{x["x"]*z}px;top:{yy}px">{x["n"]}</div>'
    return s
W1='<span class="s">Muốn nghỉ phép 2 ngày (còn 6 ngày)</span><div class="r"><div class="tab on s" style="height:40px;font-size:18px">Đáp ứng</div><div class="tab s" style="height:40px;font-size:18px">Từ chối</div></div>'
F=[('duoc_thanh_linh_thao',5),('duoc_tu_linh_hoa',12),('sv_ke_noan',15),('duoc_huyet_sam',20),('sv_loc_nhung',40)]
PG={'linhthu-ds':top()+room('12/12 linh thú · <span class="ng">2 con đang lười</span>')+f'<div class="pn">{tabs(1)}{sw}</div><div class="r"><h2>12/12</h2><span class="ng">2 con lười, cần cho ăn</span><span class="mu">·</span><span class="vg">2 con sắp lười</span><div class="sp"></div><span class="s mu">Con chăm chỉ thấp đứng trước</span></div><div class="grid">{"".join(map(the,D))}</div></div>',
'linhthu-the':ct(8,(71,38,64),64,F,W1,'“Miếng này đáng giá ba luống cuốc.”'),
'linhthu-luoi':ct(0,(22,31,88),41,F[:3],'<span class="s mu">Chưa có. Nó đang bận nằm.</span>','“Nghe mùi lộc nhung thì ta mới mở mắt.”'),
'linhthu-hoasinh':hoa(),'linhthu-dao':dao()}
for k,v in PG.items():open(f'/tmp/m/{k}.html','w').write(f'<!DOCTYPE html><meta charset=utf-8><style>{CSS}</style><body>{v}')
