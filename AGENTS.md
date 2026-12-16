# AGENTS.md

tModLoader (Terraria) mod. Mod sources live in `EyeballBosses/`; pure boss, loot and pet
rules in `EyeballBosses/Common/` have no Terraria types so `tests/` can run without tModLoader.

## Commands

- Setup: .NET 8 SDK; tModLoader installed through Steam for the mod build (`TML_DIR` overrides its path).
- Gate: `scripts/gate.sh` (whitespace format check, `dotnet run --project tests`, mod build and package to `dist/`).
- Tests only: `dotnet run --project tests`.
- Release: none yet; the packaged mod is `dist/eyeball-bosses.tmod`.

## Conventions

- Keep Terraria-free rules in `EyeballBosses/Common/` and test them in `tests/Program.cs`.
- User-facing text lives in `EyeballBosses/Localization/*.hjson`.
- The mod build writes to the repo-local `.tml-save/`, never to your own tModLoader data.

## Standards

- `repo-standards`

## Waivers

- RS-14: no tagged releases yet; the mod ships through the tModLoader Mod Browser.
