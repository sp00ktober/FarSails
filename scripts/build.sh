#!/usr/bin/env bash
# Builds the mod (dist/FarSails) against mods/shaderloader's dist and runs the tests on the installed game's shader.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
source "$root/../../scripts/env.sh"
export GAME_DIR
dotnet build "$root/src/FarSails" -c Release -nologo -v q
dotnet test "$root/tests/FarSails.Tests" -c Release -nologo
