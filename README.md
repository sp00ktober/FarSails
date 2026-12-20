# FarSails

Shows Dyson Sphere Program's solar sails from afar on a Mac.

On a Mac the sails in orbit are missing from a distance, in space as well as in the Dyson editor and the starmap. The game
draws them without a mesh, but their vertex program reads vertex data. Direct3D gives zero for it; Apple's D3DMetal refuses
the draw ("marking PSO(n) as no-op" in the Wine log). The mod writes that zero into the program. The value only feeds an
output the pixel program does not use, so the picture stays the same otherwise. Anywhere else than on a Mac the mod does
nothing.

Seen and fixed with Sikarugir (Wine with D3DMetal). CrossOver and the Game Porting Toolkit use the same layer, but are not
tested.

## Install
With a mod manager, or put `ShaderLoader` and `FarSails` into `BepInEx/plugins`. The edited shader is made on your machine from
your game's files; no game code is in this mod.

D3DMetal's shader cache keeps the result: once the mod ran, the sails also show without it, until that cache is made anew. It
is kept per program name in `d3dm/` of the user's cache folder; test the mod only with a clean one.

## Build
- Clone and build [ShaderLoader](https://github.com/sp00ktober/ShaderLoader) into `../shaderloader`, or pass
  `-p:ShaderLoaderDist=<folder of a release>` to the scripts.
- `scripts/build.sh` builds `dist/FarSails` and runs the tests on the shader of the installed game (`GAME_DIR`, skipped without
  it). One of them fails once the game no longer needs this mod.
- `scripts/lint.sh` runs the checks, `scripts/package.sh` packs the mod for Thunderstore.

Licence: GPL-3.0, as ShaderLoader.
