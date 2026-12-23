#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."; bash build.sh
GAME="${GAME:?set GAME to the Slay the Spire 2 folder}"; BIN="$GAME/data_sts2_windows_x86_64"; O="$(mktemp -d)"
CSC="$(ls -d "/c/Program Files/dotnet/sdk/"*/Roslyn/bincore/csc.dll | tail -1)"
dotnet "$(cygpath -w "$CSC")" -noconfig -nologo -nullable:enable -nostdlib -target:exe "-out:$(cygpath -w "$O")\\Test.dll" "-r:$BIN/System.Runtime.dll" "-r:$BIN/System.Private.CoreLib.dll" "-r:$BIN/System.Runtime.Loader.dll" "-r:$BIN/System.Collections.dll" "-r:$BIN/System.Linq.dll" "-r:$BIN/System.Console.dll" "${TEST:-test/Test.cs}"
# The bundled Harmony rejects newer runtimes, so borrow the game's own .NET 9 files.
R="$O/root"; F="$R/shared/Microsoft.NETCore.App/9.0.0"; X="$(ls -d "/c/Program Files/dotnet/host/fxr/"* | sort -V | tail -1)"
mkdir -p "$F" "$R/host/fxr"; cp -r "$X" "$R/host/fxr/"; cp "/c/Program Files/dotnet/dotnet.exe" "$R/"
cp "$BIN"/{System*,Microsoft.*,netstandard,mscorlib,WindowsBase,coreclr,clrjit,clrgc*,hostpolicy,mscor*}.dll "$F/" 2>/dev/null || true
echo '{"runtimeOptions":{"tfm":"net9.0","framework":{"name":"Microsoft.NETCore.App","version":"9.0.0"}}}' > "$O/Test.runtimeconfig.json"
python - "$(cygpath -w "$F")" <<'P'
import json, os, sys
native = {"coreclr.dll", "clrjit.dll", "hostpolicy.dll"} | {n for n in os.listdir(sys.argv[1]) if n.startswith(("clrgc", "mscordac", "mscordbi", "mscorrc")) or "Native" in n}
names = set(os.listdir(sys.argv[1]))
rid = "Microsoft.NETCore.App.Runtime.win-x64/9.0.0"
json.dump({"runtimeTarget": {"name": ".NETCoreApp,Version=v9.0/win-x64"}, "targets": {".NETCoreApp,Version=v9.0": {}, ".NETCoreApp,Version=v9.0/win-x64": {rid: {
    "runtime": {n: {} for n in sorted(names - native)}, "native": {n: {} for n in sorted(names & native)}}}},
    "libraries": {rid: {"type": "package", "serviceable": True, "sha512": ""}}}, open(os.path.join(sys.argv[1], "Microsoft.NETCore.App.deps.json"), "w"))
P
code=0
DOTNET_MULTILEVEL_LOOKUP=0 "$R/dotnet.exe" "$(cygpath -w "$O")\\Test.dll" "$BIN" "$(cygpath -w "$GAME/../../workshop/content/2868840/3846750678/AlphaDefectAdvisor-0.115.0.dll")" "$(cygpath -w "$PWD/dist/AdvisorSkin/AdvisorSkin.dll")" "$(cygpath -w "$(ls "$GAME"/../../workshop/content/2868840/3737335127/{,BaseLib/}BaseLib.dll 2>/dev/null | head -1)")" || code=$?
rm -r "$O"; exit $code
