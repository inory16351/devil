#!/bin/bash
# 획 이펙트를 굽고 한 장으로 모은다: bash 굽기.sh 이름... (이름이 없으면 전부)
cd "$(dirname "$0")"; declare -A F=([slash]=베기와물기 [claw]=베기와물기 [bite]=베기와물기 [split]=베기와물기 [heavy]=촛농과관 [pool]=촛농과관 [harden]=촛농과관 [crown]=촛농과관 [stab]=못과부딪힘 [nail]=못과부딪힘 [spikes]=못과부딪힘 [clash]=못과부딪힘 [noose]=실과고리 [coins]=실과고리 [dash]=실과고리 [ring]=실과고리)
O=${OUT:-/tmp/획}; N=("$@"); [ ${#N[@]} = 0 ] && N=("${!F[@]}")
for n in "${N[@]}"; do while [ "$(jobs -rp | wc -l)" -ge 3 ]; do wait -n; done; (blender -b --factory-startup -t 1 -P "${F[$n]}.py" -- "$n" "$O/$n" 384 >/dev/null 2>&1; ${PY:-python3} ../획_모으기.py "$n" "$O/$n" "../../../이미지/이펙트_연속그림/획_$n.webp") & done; wait
