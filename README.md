# Terraria Vanilla QoL Mod

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Terraria](https://img.shields.io/badge/Terraria-1.4.6.2-green.svg)](https://terraria.org)
[![Platform](https://img.shields.io/badge/Platform-Windows-blue.svg)](https://www.microsoft.com/windows)

**Run quality-of-life mods and a creation wand on *vanilla* Terraria — no tModLoader, no game files replaced.**

[简体中文](README.zh-CN.md) · [English](README.md)

---

## What is this?

This is a **runtime injection patch set** for **vanilla Terraria 1.4.6.2**. It adds a creation wand (blueprint / bulk building) and a bundle of QoL (quality-of-life) features to the **original, unmodified game** — using [Harmony](https://github.com/pardeike/Harmony) patches injected into the running process.

Unlike **tModLoader**, you do **not** install a separate game client, replace `Terraria.exe`, or lose your vanilla saves. Launch normal Terraria, run the injector, and the patches live in memory only. Close the game and everything is back to stock vanilla.

> **Keywords:** Terraria vanilla mod, Terraria QoL, Terraria plugin, no tModLoader, Terraria injector, Harmony patch, Terraria 1.4.6 mod, create wand, building wand, vanilla multiplayer mod, Terraria utility mod.

## Features

### Creation wand (`CreateWandPatch`)
- **Blueprint placement** from PNG color maps or precise `.cwmap` / `qotstruct` data (1:1 tile/wall/style)
- Built-in presets, adjustable stagger speed, repeat placement (anti-rollback), material consumption toggle
- Area clear, box-select PNG export, wiring & paint support
- **Multiplayer-aware**: places tiles via vanilla network messages (`msg17 TileManipulation`) so the server sees them

### QoL bundle (`ImproveGamePatch`)
Toggle each feature on/off in the in-game panel (**`~`** key):

| Feature | Description |
|---|---|
| Vein mining | BFS chain-mining of connected ores |
| Banner buffs | Banners in inventory grant their buffs |
| Fast extractor | Instant silt / slush processing |
| Portable stations | Crafting stations & buffs work from your bag |
| Infinite buffs | Carry 1 potion = permanent buff |
| Home teleport | **`H`** to teleport home |
| Max stack 9999 | Raise item stack limit to 9999 |
| No tombstone | Don't drop a tombstone on death (coins still drop) |
| Infinite ammo | Ranged weapons don't consume ammo |
| Travel shop refresh | **`T`** to reroll the Traveling Merchant stock (singleplayer) |
| Auto piggy bank | Coins auto-deposit into your piggy bank |
| **Auto fishing** | Casts & reels automatically while holding a rod + bait |
| **Auto heal** | Drinks a healing potion when below 45% HP |
| **Auto buff** | Re-applies buff potions automatically |
| **Auto open bags** | Auto-opens boss bags / crates / goodie bags |
| **Bigger pickup range** | Pickup radius +26 tiles |
| **Auto trash** | Drops junk (gel, dirt...) when a stack reaches 500 |
| **Tree chop** | One chop fells the whole tree |
| **Map click teleport** | Click anywhere on the fullscreen map to teleport (MP-safe) |
| **Coord teleport** | Type `/tp X Y` in chat |
| **Teammate teleport** | **`G`** cycles through teammates and teleports to them |
| **Death point teleport** | **`V`** returns to your last death point |
| **Waypoints** | **`F6`** save, **`J`** teleport back |
| **Build platform** | **`F1`** lays 60-tile platform row in facing direction (+ torches) |
| **Hellevator** | **`F2`** digs a 2×120 shaft down |
| **Clear box** | **`F3`** clears a 21×13 box at the cursor |
| **Wall fill** | **`F4`** fills a 21×13 box at the cursor with stone walls |
| **Auto torches** | **`F5`** places torches along ground in facing direction |
| **Teammate HUD** | Teammate HP / direction / distance at top-left |
| **Boss pointer** | Boss HP / direction / distance at top center |
| **Mob health bars** | HP bars above nearby enemies |

All panels and feature names are in **Simplified Chinese**. Teleport & build features use vanilla network messages (`msg13`/`msg17`), so they work on vanilla servers and in Steam multiplayer; visual features are client-side only.

## Install & use

### Requirements
- A **legal copy of Terraria 1.4.6.2** (Steam / GOG). This project does **not** redistribute game files.
- Windows 10/11.

### Recommended: Steam launch options (earliest, most reliable)
In Steam, right-click Terraria → Properties → Launch Options and set:

```
"<path to TerrariaLoader.exe>" --steam %command%
```

From then on, clicking Play in Steam **injects at game startup**, so UI features (wand panel, display tweaks) attach correctly. See [Steam启动项设置.md](Steam启动项设置.md).

> Alternative: `auto-inject/INSTALL.vbs` is a watcher-based approach (injects after detecting the game, later timing). Use one or the other, not both.

### Manual steps
1. Launch Terraria 1.4.6.2.
2. Run `TerrariaLoader.exe` as **Administrator** (allow EasyHook through your antivirus). A desktop file `TerrariaPatchInjector-ok.txt` means injection succeeded.
3. About 1 second after entering a world, the creation wand is **added to your inventory automatically** (no key needed); press **`P`** to re-issue if lost. Hold it and:
   - **Right click** — wand settings panel (blueprint / presets)
   - **Left click** — place
4. Press **`~`** to open the QoL panel and toggle features.

> **Injection timing matters.** Inject **before** entering the world (launch game → run injector → then enter world / join server). Re-inject after every game restart.

See [USAGE.md](USAGE.md) for the full hotkey table and [MULTIPLAYER.md](MULTIPLAYER.md) for online play.

## Multiplayer (Steam Host & Play / dedicated server)

- Works with **vanilla** servers. **TShock 6.2.1 only supports Terraria 1.4.5.8**, so for 1.4.6 use a Vanilla server or Steam "Host & Play".
- **Host & Play**: the host injects the patch; friends join with a stock client and see what you build. **Friends must also inject the same patch if they want to use the wand** (it is a custom item, ID 6196, not present in vanilla).
- Dedicated server: every player who wants the wand injects locally; tiles are synced via standard network messages.

See [MULTIPLAYER.md](MULTIPLAYER.md) for details and diagnostics.

## Build from source

```powershell
# Requires .NET SDK 8+ and a local Terraria 1.4.6.2 install
# CreateWandPatch/Directory.Build.props -> point TerrariaSteam at your Terraria folder
dotnet build CreateWandPatch/CreateWandPatch.csproj -c Release
dotnet build ImproveGamePatch/ImproveGamePatch.csproj -c Release
dotnet build TerrariaPatchLoader/TerrariaLoader/TerrariaLoader.csproj -c Release
```

The build references `Terraria.exe` / `ReLogic.dll` from your own install. Game binaries and decompiled code are **never** committed.

## Diagnostics

Logs are written to your Desktop:
- `QoL-trigger.log` — **one line each time a feature actually fires**; passive features also show a one-time `[改善体验] ... 已生效` in-game toast
- `CreateWandPatch-harmony.txt` / `ImproveGamePatch-harmony.txt` — every patch's load status (look for `FAIL`)
- `CreateWandPatch-mp.log` — multiplayer rollback detection
- `CreateWandPatch-outgoing-net.log` / `incoming-net.log` — network packets (toggle with **`F9`**)

> Most QoL features are passive (stack limit, banner buffs, infinite buffs, auto bank) and fire silently — check `QoL-trigger.log` to confirm. Vein mining needs actual mining, infinite ammo needs shooting, no-tombstone needs a death.

## Disclaimer

This project was developed with AI-assisted ("vibe coding") iteration and is **not professionally audited**. Injection and memory patching carry risks: crashes, save corruption, or multiplayer kicks may occur. **Back up your characters and worlds before use.** Use at your own risk.

Terraria is © Re-Logic. This is an unofficial fan project and is not affiliated with or endorsed by Re-Logic.

## Credits

Forked from [CreateWand Patch](https://github.com/luruizhe953-netizen/tr-createwand) (MIT) with 1.4.6.2 adaptation, Chinese localization, and extra QoL features. See [CREDITS.md](CREDITS.md).

## License

MIT — see [LICENSE](LICENSE).
