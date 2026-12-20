# NPC Spawner

**[Download 1.2.2-beta](https://github.com/ArialSenki/NpcSpawner/releases/download/v1.2.2-beta/NpcSpawner-1.2.2-beta.zip)** · [Player guide](mod/README.md) · [All 7 versions](HISTORY.md) · [Nexus Mods](https://www.nexusmods.com/eldenring/mods/11612?tab=files)

Test a build against an Elden Ring boss, enemy or NPC wherever you are. Press **F11** to choose a character by name, ID, type or area. With NativeTweaks r157 or later, choose **NPC Spawner** from the shared F11 menu.

**Offline only, with Easy Anti-Cheat disabled.** This is a beta for Elden Ring on PC. The in-game test was on 1.17.2 worldwide (`2.7.2.0`). The other supported executables (`2.7.0.0`, `2.7.1.0`, `2.7.1.1` and `2.7.2.1`) were checked without running the game.

If your ZIP’s notices say `1.0.0-beta`, check the heading in the bundled README. [How to identify each build](HISTORY.md#identifying-an-older-copy)

## First spawn

1. Back up your save and install the [mod ZIP](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.2.2-beta) using the [loader instructions](mod/README.md#installation). Keep `NpcSpawner.dll` and `NpcSpawner.ini` together.
2. With [NativeTweaks](https://github.com/ArialSenki/NativeTweaks), load `ERNativeUI.dll` → `NpcSpawner.dll` → `NativeTweaks.dll`. If the menu entry is missing, check this order first.
3. Start with one enemy in an open area. **Ctrl+F6** uses your current settings. **Ctrl+F10** removes the last spawn and **Ctrl+Shift+F10** removes all of them. See [all hotkeys](mod/README.md#hotkeys).
4. The mod reads `NpcSpawner.ini` on each spawn. Keep a copy of your favorites and presets before updating. Spawned characters disappear at the next loading screen. To uninstall, close the game and disable the mod or remove the files you added.

If something goes wrong, [open an issue](https://github.com/ArialSenki/NpcSpawner/issues) with the game build, mod version, loader and steps. Copy the relevant lines of `NpcSpawner.log` **before relaunching**. With MO2, check `overwrite\DLLs`. Remove personal data before posting.

## Building

Needs Windows, Python 3 and Rust (stable, MSVC toolchain, target `x86_64-pc-windows-msvc`).

```
python -I build.py            # the release DLL
python -I build.py test       # the unit tests
python -I package.py          # release\NpcSpawner-<version>-ER-1.17-1.17.1-1.17.2.zip
```

`build.py` runs `cargo build --release` in `mod/` and writes source paths without the folders of the machine that built it. `package.py` refuses a DLL that still holds them. The build goes to `%LOCALAPPDATA%\NPCTestArena-build`, or to `NPCSPAWNER_TARGET_DIR` if that variable is set. Extra arguments go to cargo, for example `python -I build.py build --offline`.

## Layout

- [`mod/`](mod) contains the [Rust source](mod/src), [embedded tables](mod/data), [default settings](mod/NpcSpawner.ini), player guides and [third-party notices](mod/THIRD-PARTY-NOTICES.txt). A test checks the default settings.
- [`vendor/fromsoftware-rs/`](vendor/fromsoftware-rs) contains the `eldenring` and `fromsoftware-shared` crates from fromsoftware-rs. The [vendor notes](vendor/fromsoftware-rs/VENDORED.md) cover the extra Elden Ring RVA bundles.
- [`tools/`](tools) contains [msbdump](tools/msbdump), a C# tool that reads the game maps with Smithbox’s libraries, and [zones.py](tools/zones.py) for rebuilding the zone data after an update. [notices.py](tools/notices.py) generates the third-party notices.

### Source files (`mod/src/`)

| File | What it does |
|---|---|
| `lib.rs` | DLL entry, the frame task, hotkeys and the INI |
| `arena.rs` | Spawned characters: spawn, side, AI, follow, reset, remove |
| `game.rs` | Raw game access: the debug creator, freeing slots, the game's limits |
| `catalog.rs` | Every NpcParam row with names, types and map zones; search and lists |
| `dialog.rs` | NPC Spawner's own talk menu (TalkScript) |
| `talk.rs` | The row in NativeTweaks' shared talk menu (ERNativeUI fork exports) |
| `menu.rs`, `erui.rs` | The System menu entry (ERNativeUI API 1.3) |
| `texts.rs` | Game texts, and NPC Spawner's texts in its own talk menu |
| `hotkeys.rs`, `config.rs`, `formation.rs` | Hotkeys, NpcSpawner.ini, spawn positions |

## License

NPC Spawner is licensed under either of [MIT](LICENSE-MIT) or [Apache-2.0](LICENSE-APACHE), at your option.

See [the full third-party notices](mod/THIRD-PARTY-NOTICES.txt) for each dependency’s license.
- fromsoftware-rs: MIT OR Apache-2.0.
- The NpcParam row names and map zone names from [Smithbox](https://github.com/vawser/Smithbox): MIT.

Elden Ring is a trademark of FromSoftware / Bandai Namco. This project is not affiliated with them.
