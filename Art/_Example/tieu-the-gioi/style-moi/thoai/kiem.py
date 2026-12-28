# Kiem kho thoai, xuat thoai.json + thoai.md. python3 -I kiem.py
import glob,json,os,re,collections as C
D=os.path.dirname(os.path.abspath(__file__))
TEN=dict(x.split('=') for x in "ol=Ông Lão Câu Mây|ts=Thư Sinh|gh=Anh Gánh Hàng|cd=Cô Che Dù|bt=Bé Trai|be=Bé Gái|bc=Bà Chủ Quán Trà|tr=Bác Thợ Rèn|ly=Lang Y|tn=Cô Hái Hoa|db=Đầu Bếp|kh=Khách Hư Không|chuot=Chuột Tha Lộc|trau=Trâu Vác Mây|meo=Mèo Canh Nửa Buổi|rong=Rồng Thổi Bếp|ho=Hổ Mọc Cánh|gau=Gấu Ôm Đá|soi=Sói Ru Gà|cao=Cáo Đếm Đuôi|rua=Rùa Cõng Vườn|coc=Cóc Ngậm Tiền|ga=Linh Kê|nai=Bạch Lộc|mn=Mèo Nhà|cho=Chó Cún|tho=Thỏ|hac=Hạc|sam=Huyết Sâm|thao=Thanh Linh Thảo|sen=Tụ Linh Hoa|qua=Trúc Cơ Quả|kim=Kim Cốt Thảo|ngo=Ngộ Đạo Quả|dao=Cây Hoa Đào|truc=Khóm Trúc|cot=Cổ Thụ|bui=Bụi Hoa".split('|'))
KHU=dict(an='Phố ẩm thực',lam='Tổ Linh Thú, chỗ đang làm việc',ruong='Linh điền',cau='Bến Hư Không, mép đảo',hoc='Vườn dạo, hồ',tre='Khu dân cư, sân Điện Lõi',thu='Tổ Linh Thú',nha='Linh súc viên',cay='Ven đường, rừng (cây đứng yên nói)',sam='Linh điền (cây trong ô nói)',dan='Đan phòng',xom='Khu dân cư',benh='Bệnh xá',vo='Bãi luyện công',phong='Khu văn phòng',truong='Trường làng',trau='Bãi Trẻ Trâu',bien='Cạnh biển quảng cáo',cho='Chợ trong Phố ẩm thực',troi='Mọi nơi',dem='Mọi nơi, chỉ ban đêm',khach='Bến Hư Không, chỉ khi có khách',chu='Mọi nơi',don='Khu dân cư, giếng làng',ren='Khí Phường')
MUA={'Trời mưa','Đứng tránh mưa','Mưa'}; loi=[]; T=[]
for f in sorted(glob.glob(D+'/kho/*.txt')):
    for n,l in enumerate(open(f,encoding='utf8'),1):
        l=l.rstrip('\n'); w=f'{os.path.basename(f)}:{n}'
        if not l: continue
        if l[:3]=='== ': k,t=l[3:].split(' | '); T.append(dict(id=k,ten=t,khu=KHU[k],doan=[]))
        elif l[:2]=='# ': T[-1]['doan'].append(dict(id=f"{T[-1]['id']}_{len(T[-1]['doan'])+1:02d}",ten=l[2:],**({'khi':'dem'} if T[-1]['id']=='dem' else {'khi':'mua'} if l[2:] in MUA else {}),loi=[]))
        else:
            m=re.match(r'(\w+): (.+)$',l)
            if not m or m[1] not in TEN: loi.append(w+' sai người nói: '+l); continue
            if len(m[2])>78: loi.append(f'{w} dài {len(m[2])}: {m[2]}')
            if re.search('[—–;]',m[2]): loi.append(w+' dấu: '+l)
            T[-1]['doan'][-1]['loi'].append([m[1],m[2]])
A=[d for t in T for d in t['doan']]; N=C.Counter(a for d in A for a in {x[0] for x in d['loi']})
for d in A:
    if not 2<=len(d['loi'])<=6: loi.append(f"{d['id']} có {len(d['loi'])} câu")
    v=[x[0] for x in d['loi']]
    if len(set(v))<2 or len(set(v))>4: loi.append(f"{d['id']} {len(set(v))} vai")
    if any(a==b for a,b in zip(v,v[1:])): loi.append(f"{d['id']} một người nói hai câu liền")
S=C.Counter(x[1].lower() for d in A for x in d['loi'])
loi+=[f'trùng {v} lần: {k}' for k,v in S.items() if v>1 and len(k)>14]+[f'trùng tên {k}' for k,v in C.Counter((t['id'],d['ten']) for t in T for d in t['doan']).items() if v>1]
L=[len(x[1]) for d in A for x in d['loi']]
print(len(T),'chủ đề',len(A),'đoạn',len(L),'câu, dài TB',round(sum(L)/len(L),1),'max',max(L)); print(N.most_common()); print('\n'.join(loi) or 'không lỗi')
# 'o': id khu trong bo-tri.json được phép diễn, rỗng là mọi khu
O={'Bãi Trẻ Trâu':'trau','Bãi luyện công':'vo','Bến Hư Không':'ben','Bệnh xá':'benh','Phố ẩm thực':'an','Cạnh biển quảng cáo':'an','Khu dân cư':'cu','Điện Lõi':'loi','Khu văn phòng':'phong','Khí Phường':'khi','Linh súc viên':'suc','Linh điền':'ruong','Trường làng':'truong','Tổ Linh Thú':'to','Vườn dạo':'vuon','Ven đường':'vuon','Đan phòng':'dan'}
for t in T:
    t['o']=[v for k,v in O.items() if k in t['khu']]
    if 'chỗ đang làm việc' in t['khu']: t['o']+=['ruong','suc','mo','dan','kho']
    if 'Ven đường' in t['khu']: t['o']+=['cu','an']
    assert t['o'] or t['khu'].startswith('Mọi nơi'),t['khu']
json.dump(dict(vai=TEN,chude=T),open(D+'/thoai.json','w',encoding='utf8'),ensure_ascii=False,indent=1)
with open(D+'/thoai.md','w',encoding='utf8') as o:
    o.write(f'# Kho thoại Tiểu Thế Giới\n\n{len(T)} chủ đề, {len(A)} đoạn, {len(L)} câu. Sửa ở `kho/*.txt` rồi chạy `python3 -I kiem.py`.\n')
    for t in T:
        o.write(f"\n## {t['ten']} (`{t['id']}`)\n\nDiễn ở: {t['khu']}\n")
        for d in t['doan']: o.write(f"\n**{d['ten']}** `{d['id']}`{' · khi mưa' if d.get('khi')=='mua' else ''}\n\n"+''.join(f'- {TEN[a]}: {b}\n' for a,b in d['loi']))
