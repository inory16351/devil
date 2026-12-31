#!/bin/bash
# 이펙트를 굽고 유니티 시트로 모은다: bash 굽기.sh 이름... (이름이 없으면 전부). 블렌더 위치는 BLENDER, 파이썬은 PY로 바꿀 수 있다.
cd "$(dirname "$0")"; declare -A F=([flow]=fx_A [claw]=fx_B [coins]=fx_C [noose]=fx_C [crown]=fx_C [split]=fx_D [ring]=fx_D [dust]=fx_D [clash]=fx_G [dash]=fx_G [bite]=fx_H [hit]=fx_H [heavy]=fx4_K [burst]=fx4_K [stab]=fx2_C [spikes]=fx2_B [harden]=fx2_D)
O=${OUT:-/tmp/형상}; Z=${SIZE:-384}; N=("$@"); [ ${#N[@]} = 0 ] && N=("${!F[@]}"); mkdir -p "$O"
for n in "${N[@]}"; do while [ "$(jobs -rp | wc -l)" -ge 3 ]; do wait -n; done
  D="$O"; case ${F[$n]} in fx2_*|fx4_*) D="$O/$n"; mkdir -p "$D";; esac # 이 둘은 받은 폴더에 바로 쓴다
  ("${BLENDER:-blender}" -b --factory-startup -t 1 -P "${F[$n]}.py" -- "$n" "$D" "$Z" $FRAMES >"$O/$n.log" 2>&1; [ -z "$FRAMES" ] && "${PY:-python3}" ../획/유니티로.py "$n" "$O/$n") & done; wait
