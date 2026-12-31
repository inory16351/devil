import sys,numpy as np
from PIL import Image
n=sys.argv[1]; A=np.load(n+'.npy').astype('f4'); print(n,A.shape,'fire max/frame',np.round(A[...,0].max((1,2)),1)[::3],'smoke',np.round(A[...,1].max((1,2)),2)[::3]); o=[]
for i in np.linspace(0,len(A)-1,10).astype(int):
    a=A[i]; al=np.clip(a[...,3:],0,1)
    if n=='debris': c=a[...,:3]+.1*(1-al)
    else: x=a[...,0]; c=.1*(1-al)+a[...,1:2]*np.array([.9,.85,.8])+np.dstack([1-np.exp(-x*2.2),np.clip(1-np.exp(-x*.8),0,1)*.85,1-np.exp(-x*.16)])
    o.append(np.clip(c,0,1))
s=np.vstack([np.hstack(o[:5]),np.hstack(o[5:])]) if o[0].shape[1]==224 else np.vstack([np.hstack(o[k:k+2]) for k in range(0,8,2)]); Image.fromarray((s*255).astype('uint8')).save(f'p_{n}.png')
