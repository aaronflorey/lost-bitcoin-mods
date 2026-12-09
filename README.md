# Lost Bitcoin mods

BepInEx 6 (IL2CPP) plugins for **Lost Bitcoin** / Scrap Fortune.

| Mod | What it does |
| --- | --- |
| [Empty Backpack Key](mods/EmptyBackpackKey) | Moves "empty the backpack" off the double-tap onto its own key. |

## Install

1. Install **BepInEx 6 bleeding-edge, Unity.IL2CPP, win-x64**, build **be.793 or
   newer**, into the game folder. The game is Unity `6000.3.25f1` with IL2CPP
   metadata v39; older builds fail with
   `Unsupported metadata version found! We support 23-31, got 39`.
2. Run the game once so BepInEx generates its interop assemblies and config.
3. Download the mod's `.dll` from the repository's Releases page into
   `BepInEx/plugins/`.

## Development

Needs [mise](https://mise.jdx.dev/).

```sh
mise trust && mise install
mise run setup    # fetch BepInEx, restore packages, install Git hooks
mise run build
mise run check    # lint and format checks
mise run fix
```

Builds compile against BepInEx be.793, downloaded to `BepInEx/`. To use the
game's own install instead, set `BEPINEX_DIR=/path/to/GameFolder/BepInEx`.

Each mod's DLL lands in `mods/<Mod>/bin/Release/net6.0/`.

## Adding a mod

Shared build settings and the BepInEx references live in `Directory.Build.props`,
so a new mod only needs a folder and a one-line project file:

```sh
mkdir mods/MyMod
echo '<Project Sdk="Microsoft.NET.Sdk" />' > mods/MyMod/MyMod.csproj
dotnet sln add mods/MyMod/MyMod.csproj
```

Add the mod to `release-please-config.json` so it gets releases. The folder,
project and DLL names must match.

Commits follow [Conventional Commits](https://www.conventionalcommits.org/):
`fix:` and `feat:` changes to a mod open its release PR.

Don't commit game files (`dump.cs`, interop or game DLLs).

## License

[MIT](LICENSE)
