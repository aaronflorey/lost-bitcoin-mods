# Empty Backpack Key

BepInEx 6 (IL2CPP) plugin for **Lost Bitcoin** / Scrap Fortune.

Moves "empty the backpack" off the double-tap of the backpack key onto its own
key, so mashing the pickup key no longer tips your whole pack out.

- Default empty key: **F8** (configurable)
- Double-tap emptying: **disabled** by default (can be kept)

## Install

1. Install **BepInEx 6 bleeding-edge, Unity.IL2CPP, win-x64** into the game folder.
   This game is Unity `6000.3.25f1` with IL2CPP metadata v39, so you need a build
   that supports it: **be.793 or newer** (older builds fail with
   `Unsupported metadata version found! We support 23-31, got 39`, and some
   pre-fix builds crash on Unity 6000.3).
2. Run the game once so BepInEx generates its interop assemblies and config.
3. Download `EmptyBackpackKey.dll` from the repository's Releases page into `BepInEx/plugins/`.
4. Start the game.

## Config

`BepInEx/config/com.aaron.lostbitcoin.emptybackpack.cfg`

```ini
[Keys]
## Key that empties the backpack. ...
EmptyKey = F8

[Behaviour]
## Keep the vanilla double-tap of the backpack key to empty the backpack.
KeepDoubleTap = false
```

Accepted key names: `A`-`Z`, `0`-`9`, `F1`-`F12`, `Space`, `Enter`, `Tab`,
`Escape`, `Backspace`, `LeftShift`, `RightShift`, `LeftCtrl`, `RightCtrl`,
`LeftAlt`, `RightAlt`, `UpArrow`, `DownArrow`, `LeftArrow`, `RightArrow`,
`MouseLeft`, `MouseRight`, `MouseMiddle`.

The empty key is a BepInEx config entry, not an entry in the game's own
rebinding menu.

## Build

From the repo root:

```sh
mise run build
```

Output: `mods/EmptyBackpackKey/bin/Release/net6.0/EmptyBackpackKey.dll`.

## How it works

`Backpack.Update` is Harmony-patched (prefix + postfix), with the type resolved
at runtime from the loaded interop assemblies.

`Backpack.Activate` empties the pack when the backpack key is pressed twice
within `doubleTapSeconds` (0.4 s): it sets `unloading = true` and the next
frame's `Update` calls `Unload`. The postfix clears `unloading` again when the
double-tap set it (unless `KeepDoubleTap` is on), and the prefix sets the same
state when the configured empty key is pressed.

Native `Backpack` field offsets used (metadata v39 of this build):

| Field              | Offset |
| ------------------ | ------ |
| `unloading`        | `0x4C` |
| `tapTime`          | `0x50` |
| `waitingForSecond` | `0x54` |
| `sentToBelt`       | `0x5C` |

If the game updates and the offsets change, the mod may misbehave; re-check
`dump.cs` from a fresh Il2CppDumper run.

## Caveats

Written and compiled against the game's metadata, but not run in-game (the
game is a Windows build and could not be launched in the build environment).
The input key is read with `GetAsyncKeyState` (works on Windows and under
Proton/Wine).
