#!/bin/bash
# 획 이펙트를 굽고 한 장으로 모은다: bash 굽기.sh 이름... (이름이 없으면 전부)
cd "$(dirname "$0")"; declare -A F=([slash]=베기 [claw]=베기 [bite]=물기 [split]=물기 [harden]=굳기 [stab]=찌르기 [nail]=찌르기 [spikes]=찌르기 [clash]=찌르기 [noose]=던지기 [coins]=던지기 [dash]=던지기 [heavy]=촛농 [pool]=촛농 [crown]=그림자 [ring]=그림자)
O=${OUT:-/tmp/획}; N=("$@"); [ ${#N[@]} = 0 ] && N=("${!F[@]}")
for n in "${N[@]}"; do while [ "$(jobs -rp | wc -l)" -ge 3 ]; do wait -n; done; (blender -b --factory-startup -P "${F[$n]}.py" -- "$n" "$O/$n" 384 >/dev/null 2>&1; ${PY:-python3} ../획_모으기.py "$n" "$O/$n" "../../../이미지/이펙트_연속그림/획_$n.webp") & done; wait
