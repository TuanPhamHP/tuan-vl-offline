import re,base64,sys,os
os.makedirs('src',exist_ok=True)
tpl=open(sys.argv[1],encoding='utf-8').read(); html=open(sys.argv[2],encoding='utf-8').read()
names=re.findall(r'\{\{([^}]+)\}\}',tpl)
uris=re.findall(r'data:[a-z/]+;base64,([A-Za-z0-9+/=]+)',html)
print(len(names),len(uris))
for n,u in zip(names,uris):
    open(os.path.join('src',n),'wb').write(base64.b64decode(u))
