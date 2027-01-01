#!/bin/bash
# 유니티를 켜지 않고 전투 규칙을 시험한다: bash 시험.sh web | map | hub | talk | play 악마 판수 | boss 지역 판수
# .NET 10이 필요하다. 유니티에 들어 있는 것을 쓰려면 DOTNET_ROOT=유니티폴더/Editor/Data/DotNetSdk로 준다.
export DEVIL="$(cd "$(dirname "$0")/../.." && pwd)"; W=${WORK:-/tmp/악마_시험}; mkdir -p "$W"; cp "$DEVIL"/도구/시험/*.{cs,csproj} "$W/"
D=${DOTNET_ROOT:+$DOTNET_ROOT/}dotnet
# 자동 조작은 게임 코드의 Pilot을 그대로 떼어 쓴다
python3 - "$DEVIL" "$W" <<'P'
import sys
s=open(sys.argv[1]+'/유니티/Assets/Scripts/View/Game.cs').read(); i=s.index('    public sealed class Pilot')
open(sys.argv[2]+'/Pilot.cs','w').write('using System; using System.Linq; using System.Collections.Generic;\nnamespace Pact {\n'+s[i:s.rindex('}')]+'\n}\n')
P
cd "$W" && "$D" build 시험.csproj -c Release -o out -v q --nologo 2>&1 | grep -E "error|오류" | sort -u | head; cd "$DEVIL" && "$W/out/ct" "$@"
