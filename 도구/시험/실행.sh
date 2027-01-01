#!/bin/bash
# 리눅스 빌드를 가상 화면에서 돌린다 (xvfb 필요): bash 실행.sh 이름 인자...   기록과 화면은 $WORK에 남는다
#  전투 자동 진행: 실행.sh a -auto -demon 0 -region 0 -grown 1 -frames 1200 -every 60 -seed 3 -shots $WORK/a [-boss]
#  화면 훑기:      실행.sh t -tour $WORK/tour      아무 단추 누르기: 실행.sh m -monkey 400 -seed 5
R="$(cd "$(dirname "$0")/../.." && pwd)"; W=${WORK:-/tmp/악마_화면}; N=$1; shift; mkdir -p "$W/home_$N"
LIBGL_ALWAYS_SOFTWARE=1 HOME=$W/home_$N timeout ${TO:-100} xvfb-run -a -s "-screen 0 1280x720x24" "$R/유니티/Build/Linux/DevilPact" -force-glcore -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$W/$N.log" "$@" >/dev/null 2>&1; echo "$N 끝 $?"
grep -aE "자동 진행|화면 점검|훑기 끝|누르기 끝|막힌|범위|Exception|^  at Pact|그림 없음|[Ss]hader error" "$W/$N.log" | sort | uniq -c | sort -rn | cut -c1-420 | head -25
