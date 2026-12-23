#!/usr/bin/env bash
# Builds with the installed Roslyn compiler against the game's own .NET 9 assemblies.
set -euo pipefail
cd "$(dirname "$0")"
GAME="${GAME:?set GAME to the Slay the Spire 2 folder}"; BIN="$GAME/data_sts2_windows_x86_64"
CSC="$(ls -d "/c/Program Files/dotnet/sdk/"*/Roslyn/bincore/csc.dll | tail -1)"
mkdir -p dist/AdvisorSkin
{ echo "-nologo -target:library -nullable:enable -optimize+ -deterministic -nostdlib -out:dist/AdvisorSkin/AdvisorSkin.dll"
  for f in "$BIN"/System*.dll "$BIN"/{netstandard,mscorlib,Microsoft.CSharp,sts2,GodotSharp,0Harmony}.dll; do
    [ -f "$f" ] && ! [[ "$f" == *Native* ]] && echo "-r:\"$f\""; done
  ls src/*.cs; } > build.rsp
dotnet "$(cygpath -w "$CSC")" -noconfig @build.rsp
rm build.rsp
cp AdvisorSkin.json dist/AdvisorSkin/
mkdir -p dist/AdvisorSkin/data; cp data/*.dat dist/AdvisorSkin/data/ 2>/dev/null || true
