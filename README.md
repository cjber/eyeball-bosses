# Eyeball Bosses

A [tModLoader](https://tmodloader.net) mod for Terraria 1.4.4 that adds two eyeball bosses with the full set of boss loot: Treasure Bags, trophies, Master Mode relics, masks and two Expert accessories. In Master Mode the Wall of Flesh also drops a small eyeball pet in place of the Goat Skull.

[![CI](https://github.com/cjber/eyeball-bosses/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/eyeball-bosses/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/eyeball-bosses/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/eyeball-bosses/releases)

![The Watchful Eye above the player, firing eye bolts](docs/screenshots/watchful-eye.png)

The Watchful Eye hovers over the player and fires spreads of eye bolts before it charges.

![The enraged Eye Tyrant with two Eyelings and a ring of bolts](docs/screenshots/eye-tyrant.png)

The Eye Tyrant after it enrages, with the Eyelings it spawned.

![Items dropped from opened Watchful Eye and Eye Tyrant Treasure Bags](docs/screenshots/treasure-bags.png)

Items dropped by opening three Watchful Eye and three Eye Tyrant Treasure Bags.

![Both bosses' trophies and relics on the wall of a wooden room](docs/screenshots/trophies-and-relics.png)

Both trophies and both relics placed in a wooden room, with the player wearing the Watchful Eye Mask.

![The Wall's Gaze pet floating beside the player](docs/screenshots/wall-gaze-pet.png)

The Wall's Gaze pet beside the player.

![The Eyeball Bosses configuration screen](docs/screenshots/config.png)

The mod configuration screen.

## The bosses

### Watchful Eye

A pre-hardmode boss. Craft a Watchful Lens at a Demon or Crimson Altar from 6 Lens and either 3 Rotten Chunks or 3 Vertebrae, then use it. The boss hovers above you, fires spreads of eye bolts and charges. Below 55% health it fires wider spreads plus a ring of bolts and spawns two Eyelings.

In Normal mode it drops 1 to 2 Ocular Lens, 5 to 10 Lesser Healing Potions and a Tear Staff (1 in 3 by default). In Expert and Master mode those drops come from its Treasure Bag, which also holds the Blink Charm.

### Eye Tyrant

A hardmode boss. Craft a Prismatic Iris at a Mythril or Orichalcum Anvil from 1 Ocular Lens, 3 Souls of Sight and 5 Hallowed Bars, then use it. The boss fires aimed eye bolts and rings of homing bolts and charges. At low health it fires larger rings, spawns three Eyelings and, once, blinks in front of you before its first charge after it enrages.

In Normal mode it drops 2 to 3 Ocular Lens, 5 to 10 Greater Healing Potions and an Iris Staff (1 in 3 by default). In Expert and Master mode those drops come from its Treasure Bag, which also holds Tyrant's Gaze.

### Loot shared by both bosses

- Trophy: 1 in 10 in every mode.
- Mask: 1 in 7 in every mode, from the Treasure Bag in Expert and Master mode.
- Relic: always dropped in Master Mode.
- Treasure Bag: dropped in Expert and Master mode. Both bosses are also listed in the Bestiary, and Boss Checklist shows them if it is installed.

### Items

- Tear Staff: magic staff, 26 damage, 8 mana. Fires a Tear Bolt that pierces up to three enemies.
- Iris Staff: magic staff, 66 damage, 14 mana. Fires an Iris Orb that curves toward nearby enemies and pierces twice.
- Blink Charm: after you are hit you stay protected for one second. It recharges ten seconds after it triggers.
- Tyrant's Gaze: +4 defence. After you are hit, nearby enemies are revealed for six seconds.
- Wall's Gaze: in Master Mode the Wall of Flesh drops this pet item at the vanilla 1 in 4 chance per player instead of the Goat Skull. The pet hovers behind you, looks at nearby enemies and blinks.

## Install

Requires tModLoader for Terraria 1.4.4.

Download `eyeball-bosses.tmod` from the [latest release](https://github.com/cjber/eyeball-bosses/releases/latest), copy it into your tModLoader `Mods` folder and enable Eyeball Bosses under Workshop > Manage Mods. To build it yourself, clone this repo, install the .NET 8 SDK and run `scripts/gate.sh`, which packages `dist/eyeball-bosses.tmod`.

## Configuration

Settings > Mod Configuration > Eyeball Bosses sets the boss health and damage multipliers, the enrage threshold, the staff drop odds, whether Wall's Gaze replaces the Goat Skull, and whether bosses announce themselves in chat. Turning off the Goat Skull replacement keeps the vanilla Goat Skull and adds Wall's Gaze as a separate drop.

## Compatibility

Works in single player and multiplayer. In multiplayer the server owns the boss AI and config, Eyelings and projectiles sync to every player, and chat announcements go to everyone. The mod changes only the Wall of Flesh's Master Mode Goat Skull drop. Other Wall of Flesh drops are unaffected.

## Development

```bash
dotnet run --project tests   # pure boss, loot, config and pet rules, no tModLoader needed
scripts/gate.sh              # format check, tests, and the full mod build; fails without tModLoader
scripts/smoke.sh             # headless server load and registration checks; run after the gate
scripts/capture.sh           # rebuilds docs/screenshots in the real game on a headless display
scripts/make_sprites.py      # redraws the loot sprites from pixel grids
scripts/build_icon.py        # rebuilds the icons from the Watchful Eye sprite
```

The mod build needs a local tModLoader 1.4.4 install (`TML_DIR` overrides the Steam path). CI downloads the pinned tModLoader release recorded in `scripts/tml-version.txt`, builds the mod, runs the server load smoke and uploads `dist/eyeball-bosses.tmod`.

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md), [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md) and [CHANGELOG](CHANGELOG.md). Licensed under [MIT](LICENSE).
