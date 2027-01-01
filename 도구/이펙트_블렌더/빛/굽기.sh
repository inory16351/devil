#!/bin/bash
# 이펙트를 굽고 유니티 시트로 모은다: bash 굽기.sh 이름... (이름이 없으면 전부). 블렌더 위치는 BLENDER, 파이썬은 PY로 바꿀 수 있다.
# 지금 블렌더 코드가 있는 것은 패링, 회피, 발톱 셋이다. 나머지 시트는 시안을 이어 붙인 임시 그림이라 차례로 바꾼다.
cd "$(dirname "$0")"; declare -A F=([clash]=fx_P [dash]=fx_P [claw]=fx_P)
O=${OUT:-/tmp/빛}; Z=${SIZE:-384}; N=("$@"); [ ${#N[@]} = 0 ] && N=("${!F[@]}"); mkdir -p "$O"
for n in "${N[@]}"; do while [ "$(jobs -rp | wc -l)" -ge 3 ]; do wait -n; done
  ("${BLENDER:-blender}" -b --factory-startup -t 1 -P "${F[$n]}.py" -- "$n" "$O" "$Z" >"$O/$n.log" 2>&1; "${PY:-python3}" ../획/유니티로.py "$n" "$O/$n") & done; wait
