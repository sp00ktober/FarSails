#!/usr/bin/env bash
# Builds the mod and packs it for Thunderstore into dist/package. The version is the plugin project's.
set -euo pipefail
cd "$(dirname "$0")/.."
rm -rf dist/FarSails
dotnet build src/FarSails -c Release -nologo -v q "$@"
dotnet tool restore
dotnet tool run tcli build --package-version "$(dotnet msbuild src/FarSails -getProperty:Version)"
