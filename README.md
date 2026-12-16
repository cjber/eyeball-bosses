# Eyeball Bosses

A [tModLoader](https://tmodloader.net) mod for Terraria that adds two new eyeball-themed bosses and makes the Wall of Flesh drop a watchful eye pet in Master Mode instead of the Goat mount.

## Install

Requires tModLoader for Terraria 1.4.4.

- **From source:** clone this repo, install the .NET 8 SDK, then run `scripts/gate.sh`. It packages `dist/eyeball-bosses.tmod`; copy that file into your tModLoader `Mods` folder and enable **Eyeball Bosses** in Workshop > Manage Mods.

## Development

```bash
dotnet run --project tests   # pure boss, loot and pet rules, no tModLoader needed
scripts/gate.sh              # format check, tests, and the full mod build when tModLoader is installed
```

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md). Licensed under [MIT](LICENSE).
