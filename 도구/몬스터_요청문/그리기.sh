#!/bin/bash
# 솔에게 몬스터 그림을 맡긴다: WORK=작업폴더 bash 그리기.sh pillow guillo ...   (네 마리씩 나란히, 한 마리에 10분쯤)
# 결과는 $WORK/이름/F_w F_p B_w B_p.png(앞뒤 통그림과 부위 시트). 눈으로 본 뒤 이미지/적/한글이름/앞|뒤/통그림.png, 부위_원본.png로 옮기고 도구/적_맞추기.py를 돌린다.
H="$(cd "$(dirname "$0")" && pwd)"; export H W=${WORK:-/tmp/몬스터} M=${MODEL:-gpt-6.2-sol}
one() { mkdir -p "$W/$1"; cd "$W/$1" && cp -r "$H/참고" . && I=(); for r in ref jFw jFp jBw jBp; do I+=(-i "참고/$r.jpg"); done
  nice timeout 2400 codex exec --skip-git-repo-check -m "$M" --sandbox workspace-write "${I[@]}" -- "$(cat "$H/$1.txt")" </dev/null >log 2>&1; echo "$1 끝, 그림 $(ls *.png 2>/dev/null | wc -l)장"; grep "usage limit" log | tail -1; }
export -f one; printf '%s\n' "$@" | xargs -P4 -I{} bash -c 'one {}'
