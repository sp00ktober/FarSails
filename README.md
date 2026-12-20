# FarSails

Shows Dyson Sphere Program's solar sails from afar on a Mac.

When the game runs on a Mac through Wine with Apple's D3DMetal (seen with Sikarugir), sails in orbit are missing from a
distance, in space as well as in the Dyson editor. The game draws them without a mesh, but their vertex
program reads vertex data. Direct3D gives zero for it; D3DMetal refuses the draw ("marking PSO(n) as no-op" in the Wine log).

The mod writes that zero into the program. The value only feeds an output the pixel program does not use, so no
pixel changes by it. Elsewhere than under Wine on a Mac the mod does nothing.

D3DMetal's shader cache keeps the result: once the mod ran, the sails also show without it, until that cache is made anew (it
is kept per program name, in `d3dm/` of the user's cache folder). Test the mod only with a clean cache.

## Install
Put `ShaderLoader` and `FarSails` into `BepInEx/plugins`. The edited shader is made on your machine from your game's files.

## Build
`scripts/build.sh`, with `mods/shaderloader` built next to it. The tests run the edit on the installed game's shader; one of
them fails once the game no longer needs this mod.

Licence: GPL-3.0, as ShaderLoader. No game code in this repository.
