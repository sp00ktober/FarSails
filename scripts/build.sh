#!/usr/bin/env bash
# Builds the mod (dist/FarSails) and runs the tests, which need GAME_DIR, the folder of an installed game.
# ShaderLoader must be built in ../shaderloader, or pass its build with -p:ShaderLoaderDist=<folder>.
set -euo pipefail
cd "$(dirname "$0")/.."
dotnet build src/FarSails -c Release -nologo -v q "$@"
dotnet test tests/FarSails.Tests -c Release -nologo "$@"
