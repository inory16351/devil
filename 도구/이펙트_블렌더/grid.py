# 블렌더 캐시(VDB)를 numpy 배열로 바꾼다: blender -b -P grid.py -- 이름
import sys,glob,os,numpy as np,openvdb as vdb
n=sys.argv[-1]; D=[];F=[]
fs=sorted(glob.glob(f'{n}_cache/noise/*.vdb')) or sorted(glob.glob(f'{n}_cache/data/*.vdb')); hi=0
G=[{q.name.split('_')[0]:q for q in vdb.readAll(f)[0]} for f in fs]
hi=np.max([np.array(q['density'].evalActiveVoxelBoundingBox()[1]) for q in G if q['density'].activeVoxelCount()],0)+2
for q in G:
    for k,L in(('density',D),('flame',F)):
        a=np.zeros(hi,'f4')
        if k in q: q[k].copyToArray(a,ijk=(0,0,0))
        L.append(a.astype('f2'))
np.savez(n+'_g.npz',d=np.stack(D),f=np.stack(F),vs=G[0]['density'].transform.voxelSize()[0]); print('GRID',hi,len(D))
