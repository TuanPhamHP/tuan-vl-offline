# Bỏ quầng trắng mờ quanh vật: kéo alpha thấp về 0 (a-150)*255/105
import sys, numpy as np
from PIL import Image
a=np.array(Image.open(sys.argv[1]).convert('RGBA')).astype(np.int32)
a[:,:,3]=np.clip((a[:,:,3]-int(sys.argv[3] if len(sys.argv)>3 else 150))*255//(255-int(sys.argv[3] if len(sys.argv)>3 else 150)),0,255)
Image.fromarray(a.astype(np.uint8)).save(sys.argv[2])
