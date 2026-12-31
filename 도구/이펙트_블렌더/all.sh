# 이펙트를 굽는다. 블렌더 4.5와 numpy, scipy, pillow가 필요하다. 예: bash all.sh jet,128,24 burst,88,24 ring,96,24 debris,0,24,render
# 값은 이름, 격자 크기, 장수 순서다. 패링 불길과 회피 꼬리는 python3 silk.py plume, python3 silk.py wake 로 만든다.
export OMP_NUM_THREADS=1
r(){ blender -b -P fx.py -- $1 $2 224 24 1 $3 bake $4 > $1.log 2>&1; [ $1 = debris ] || { blender -b -P grid.py -- $1 | grep GRID; python3 march.py $1; }; python3 prev.py $1; }
for x in "$@"; do r $(echo $x | tr , ' ') & done; wait
