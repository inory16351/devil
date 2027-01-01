#!/bin/bash
# UNITY=유니티 실행 파일 bash 빌드.sh All|Linux|Windows   (리눅스만은 1분, 둘 다는 2분쯤 걸린다)
cd "$(dirname "$0")/../../유니티" || exit 1; G=${LOG:-/tmp/악마_빌드.log}
timeout 1500 "${UNITY:?UNITY에 유니티 실행 파일 경로를 넣어야 한다}" -batchmode -nographics -quit -projectPath "$PWD" -executeMethod Pact.EditorTools.ProjectBuilder.$1 -logFile "$G" >/dev/null 2>&1; echo "끝 $?"
grep -aE "error CS|[Ss]hader error|빌드 결과" "$G" | sort -u | head -20
git checkout -- Assets/Scenes/Main.unity   # 빌드할 때마다 장면 파일의 번호만 바뀌므로 되돌린다
