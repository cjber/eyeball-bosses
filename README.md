# Eyeball Bosses

A [tModLoader](https://tmodloader.net) mod for Terraria that adds two new eyeball-themed bosses, their loot, and a watchful eye pet that replaces the Wall of Flesh's Master Mode Goat mount.

[![CI](https://github.com/cjber/eyeball-bosses/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/eyeball-bosses/actions/workflows/ci.yml)

| The Watchful Eye | The Eye Tyrant |
| --- | --- |
| ![Watchful Eye boss hovering above the player and firing eye bolts](docs/screenshots/watchful-eye.png) | ![Enraged Eye Tyrant surrounded by eye bolts, with an Eyeling below](docs/screenshots/eye-tyrant.png) |

![Wall's Gaze pet following the player](docs/screenshots/wall-gaze-pet.png)

## Features

| | |
| --- | --- |
| Watchful Eye | Pre-hardmode boss summoned with the Watchful Lens. It hovers, fires spread eye bolts and charges. Below 55% health it enrages, fires wider spreads plus a ring, and spawns two Eyelings. |
| Eye Tyrant | Hardmode boss summoned with the Prismatic Iris. It fires aimed eye bolts and rings of homing bolts, charges, and at low health fires larger rings and spawns three Eyelings. |
| Watchful Lens | Crafted at a Demon or Crimson Altar from 6 Lens and 3 Rotten Chunks, or 6 Lens and 3 Vertebrae. Stackable and reusable recipes; cannot summon a second Watchful Eye while one is alive. |
| Prismatic Iris | Crafted at a Mythril or Orichalcum Anvil from 1 Ocular Lens, 3 Souls of Sight and 5 Hallowed Bars. |
| Loot | Watchful Eye drops 1 to 2 Ocular Lens, a 1 in 3 Tear Staff and healing potions. Eye Tyrant drops 2 to 3 Ocular Lens, a 1 in 3 Iris Staff and greater healing potions. Loot drops directly in every difficulty. |
| Tear Staff | Magic staff, 26 damage, 8 mana. Fires a Tear Bolt that pierces up to three enemies. |
| Iris Staff | Magic staff, 66 damage, 14 mana. Fires an Iris Orb that curves toward nearby enemies and pierces twice. |
| Wall's Gaze | In Master Mode, the Wall of Flesh drops the Wall's Gaze pet item at the vanilla 1 in 4 chance per player instead of the Goat Skull mount. Use it to summon a small eyeball that hovers behind you, looks at nearby enemies and blinks. |
| Boss bars | Both bosses use their own health bar icon and vanilla boss music. |

## Install

Requires tModLoader for Terraria 1.4.4.

- **From source:** clone this repo, install the .NET 8 SDK, then run `scripts/gate.sh`. It packages `dist/eyeball-bosses.tmod`; copy that file into your tModLoader `Mods` folder and enable **Eyeball Bosses** in Workshop > Manage Mods.

## Quickstart

1. Enable **Eyeball Bosses** and load a world.
2. Craft a **Watchful Lens** at a Demon or Crimson Altar (6 Lens and 3 Rotten Chunks or Vertebrae) and use it. Fight the Watchful Eye and pick up its Ocular Lens and Tear Staff.
3. In hardmode, craft a **Prismatic Iris** at a Mythril or Orichalcum Anvil and use it to summon the Eye Tyrant for the Iris Staff.
4. In a Master Mode world, defeat the Wall of Flesh: it now drops the **Wall's Gaze** pet item instead of the Goat Skull. Use it to bring out the pet.

## Development

```bash
dotnet run --project tests   # pure boss, loot and pet rules, no tModLoader needed
scripts/gate.sh              # format check, tests, and the full mod build when tModLoader is installed
```

The mod build needs a local tModLoader install (`TML_DIR` overrides the Steam path). CI runs the format check and tests, since tModLoader is not available on GitHub runners.

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md). Licensed under [MIT](LICENSE).
