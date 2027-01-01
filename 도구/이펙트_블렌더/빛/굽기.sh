#!/bin/bash
# 이펙트를 굽고 유니티 시트로 모은다: bash 굽기.sh 이름... (이름이 없으면 전부). 블렌더 위치는 BLENDER, 파이썬은 PY로 바꿀 수 있다.
# 블렌더 코드(fx_*.py)가 아직 없는 이펙트는 건너뛴다. 그 시트는 시안을 이어 붙인 임시 그림이 그대로 남는다.
# 36장이 모두 나온 것만 시트를 바꾸므로, 굽다가 실패해도 게임의 그림은 망가지지 않는다. 끝나면 $O/모음.jpg에 한데 모아 보여 준다.
cd "$(dirname "$0")"; declare -A F; add(){ for n in $2; do F[$n]=$1; done; }
add fx_P "clash dash claw"; add fx_A "bite maw tongue ribs hit"; add fx_B "coins rain wheel wing flow"; add fx_C "heavy harden pool hand wick"
add fx_D "stab spikes nail hammer maiden"; add fx_E "noose strings hug seam curse lull"; add fx_F "crown split ring burst dust"
add fx_G "eslam ebite eink ebolt"; add fx_H "edash ethrust ecut eblade"; add fx_I "ewave esand eblink eshot ehurt"
add fx_J "grasp rake scream stalk gloom"; add fx_K "beam mirror prism shine facet"; add fx_L "tear puddle geyser wave weep"; add fx_M "vine coil rose thorns gaze"; add fx_N "mask decoy feint parade tails"
O=${OUT:-/tmp/빛}; Z=${SIZE:-384}; J=${JOBS:-3}; P=${PY:-python3}; N=("$@"); [ ${#N[@]} = 0 ] && N=("${!F[@]}"); mkdir -p "$O"
for n in "${N[@]}"; do f=${F[$n]}.py; [ -f "$f" ] || { echo "$n 건너뜀: $f 없음"; continue; }
  while [ "$(jobs -rp | wc -l)" -ge "$J" ]; do wait -n; done
  (rm -f "$O/$n"/[0-9][0-9].png; "${BLENDER:-blender}" -b --factory-startup -t 1 -P "$f" -- "$n" "$O" "$Z" >"$O/$n.log" 2>&1
   if [ "$(ls "$O/$n"/[0-9][0-9].png 2>/dev/null | wc -l)" = 36 ]; then [ -n "$DRY" ] || "$P" ../획/유니티로.py "$n" "$O/$n"; echo "$n 완료"; else echo "$n 실패: $O/$n.log"; fi) & done; wait
"$P" 모음.py "$O" "${N[@]}"
