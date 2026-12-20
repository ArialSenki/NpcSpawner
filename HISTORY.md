# Release history

[Current guide](README.md) · [All projects](https://github.com/ArialSenki/ArialSenki/blob/main/HISTORY.md) · [GitHub Releases](https://github.com/ArialSenki/NpcSpawner/releases)

I’ve grouped each release with its original Nexus upload and the corresponding GitHub files. Dates are in UTC. A later GitHub date can mean I added a copy of an earlier release here.

## NPC Spawner

**[Download 1.2.2-beta](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.2.2-beta)** · [Controls and setup](mod/README.md)

[Nexus files](https://www.nexusmods.com/eldenring/mods/11612?tab=files) · [Original changelog](https://www.nexusmods.com/eldenring/mods/11612?tab=logs)

| Version | Nexus Mods | GitHub download | Source | Notes |
| --- | --- | --- | --- | --- |
| `1.2.2-beta` | [2026-11-24](https://www.nexusmods.com/eldenring/mods/11612?tab=files) | [2026-12-18](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.2.2-beta) | [Code](https://github.com/ArialSenki/NpcSpawner/tree/v1.2.2-beta) | Recommended. Fixes Radahn’s leap and the Tibia Mariner’s teleports. |
| `1.2.1-beta` | [2026-11-23 (archive)](https://www.nexusmods.com/eldenring/mods/11612?tab=files&category=archived) | [2026-12-20](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.2.1-beta) | [Code](https://github.com/ArialSenki/NpcSpawner/tree/v1.2.1-beta) | Shorter, localized names in F11. |
| `1.2.0-beta` | [2026-11-23 (archive)](https://www.nexusmods.com/eldenring/mods/11612?tab=files&category=archived) | [2026-12-20](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.2.0-beta) | [Code](https://github.com/ArialSenki/NpcSpawner/tree/v1.2.0-beta) | Area scaling, HP and translated menus. |
| `1.1.1-beta` | [2026-11-13 (archive)](https://www.nexusmods.com/eldenring/mods/11612?tab=files&category=archived) | [2026-12-20](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.1.1-beta) | [Code](https://github.com/ArialSenki/NpcSpawner/tree/v1.1.1-beta) | Fix for long lists. Optional persistent bodies. |
| `1.1.0-beta` | [2026-11-13 (archive)](https://www.nexusmods.com/eldenring/mods/11612?tab=files&category=archived) | [2026-12-20](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.1.0-beta) | [Code](https://github.com/ArialSenki/NpcSpawner/tree/v1.1.0-beta) | Side and equipment controls. Opening Bosses can hang the game. |
| `1.0.0-beta` | [2026-11-08 (archive)](https://www.nexusmods.com/eldenring/mods/11612?tab=files&category=archived) | [2026-11-08](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.0.0-beta) | [Code](https://github.com/ArialSenki/NpcSpawner/tree/v1.0.0-beta) | Additional game builds and Japanese executables. |
| `1.0.0` | [2026-11-08 (archive)](https://www.nexusmods.com/eldenring/mods/11612?tab=files&category=archived) | [2026-12-20](https://github.com/ArialSenki/NpcSpawner/releases/tag/v1.0.0) | [Code](https://github.com/ArialSenki/NpcSpawner/tree/v1.0.0) | First release for 1.17.2 worldwide. |

### Identifying an older copy

I kept the original ZIPs intact. The notices in the packages from `1.1.0-beta` through `1.2.2-beta` still say `1.0.0-beta` at the top. Check the version in the bundled README or the release name. I corrected that heading in the [source tree](mod/THIRD-PARTY-NOTICES.txt).

For the two `1.1` betas, the source archives include the matching fromsoftware-rs crates and their licenses. The public Cargo manifest points to the local `vendor/` directory. The game code is unchanged.
