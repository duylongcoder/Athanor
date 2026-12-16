#!/bin/bash
# From the repo root: production/qa/evidence/r3-chance/harness/run.sh <mode> <A> <B> <descentCap> <L>
H=$(dirname "$0"); python3 "$H/patch.py" >/dev/null && dotnet build -c Release -o "$H/bin/out" "$H/proto.csproj" 2>&1 | grep -E " error |Build succeeded" ; dotnet "$H/bin/out/proto.dll" chance "$@"
