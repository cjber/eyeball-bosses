# Eyeball Bosses

tModLoader (Terraria 1.4.4) mod that adds two eyeball bosses, their loot, and the Wall's Gaze pet.
Mod sources live in `EyeballBosses/`; pure boss, loot, config and pet rules in `EyeballBosses/Common/`
have no Terraria types so `tests/` can run without tModLoader.

## Commands

- Setup: .NET 8 SDK and tModLoader 1.4.4 (`TML_DIR` overrides the Steam path).
- Gate: `scripts/gate.sh` (whitespace format check, `dotnet run --project tests`, mod build into `.tml-save/`, package to `dist/eyeball-bosses.tmod`). Fails when tModLoader is missing.
- Tests only: `dotnet run --project tests`.
- Load smoke: `scripts/smoke.sh` after the gate (headless server on a small world running the `EYEBALL_BOSSES_TEST=1` checks in `Content/Global/EyeballBossTestSystem`).
- Release: push a signed `vX.Y.Z` tag on `main` matching `EyeballBosses/build.txt`; `release.yml` builds with the pinned tModLoader and attaches `dist/eyeball-bosses.tmod` and the CHANGELOG notes to the GitHub release. Publish to the Steam Workshop from tModLoader's Mod Sources menu.

## Conventions

- No em or en dashes in written files.
- Keep Terraria-free rules in `EyeballBosses/Common/` and test them in `tests/Program.cs`.
- User-facing text lives in `EyeballBosses/Localization/en-US_Mods.EyeballBosses.hjson` with keys from `Items:` down at the root (do not nest `Mods.EyeballBosses`).
- The mod build writes to the repo-local `.tml-save/`, never to your own tModLoader data.

## Standards

- `repo-standards`
- `game-mod`
- `terraria-mod`

## Waivers

- MOD-11: the screenshots are existing captures of the mod; there is no `scripts/capture.*` script in the repo.
