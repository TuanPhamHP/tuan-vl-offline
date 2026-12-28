import subprocess,os,sys
from concurrent.futures import ThreadPoolExecutor
G='/mnt/project-files/tieu-the-gioi/style-moi/'
K=dict(mo=(11,9,37,33),khi=(75,8,101,32),kho=(139,9,165,34),dan=(8,72,33,93),loi=(72,72,101,101),suc=(142,76,167,106),ben=(5,139,33,172),to=(74,141,101,167),ruong=(120,119,154,152),
 cu=(30,91,85,145),an=(46,42,81,72),benh=(31,61,47.6,81),vo=(90,31,115,54),phong=(119,31,145,54),vuon=(118,60,145,84),truong=(117,89,131,114),trau=(130,89,146,115))
def lam(k):
    a,b,c,d=K[k]; s=c-a+d-b; z=round(min(2682*.93/(32*s),1320*.84/(16*s),1.3),3); W,H=2688,1328; m=(a+c)/2; n=(b+d)/2; off=60/(32*z) # day khu xuong mot chut chua cho mai nha
    subprocess.run(['python3','/tmp/w/k/dao_qh.py',str(z),str(W),str(H),str(m-off),str(n-off),'_x_'+k],env=dict(os.environ,CANH='12',XUAT=f'/tmp/w/xuat/{k}.json',KHU=f'{a},{b},{c},{d}'),check=True,stdout=subprocess.DEVNULL); return k,z
def tong(c): subprocess.run(['python3','/tmp/w/k/dao_qh.py','.208','2688','1328','90','90',f'_x_map{c}'],env=dict(os.environ,CANH=str(c),XUAT=f'/tmp/w/xuat/map{c}.json'),check=True,stdout=subprocess.DEVNULL)
if __name__=='__main__':
    A=sys.argv[1:]
    with ThreadPoolExecutor(4) as p: a=[p.submit(tong,int(x[3:])) if x.startswith('map') else p.submit(lam,x) for x in A or [*K,'map1','map6','map12']]; [q.result() for q in a]
