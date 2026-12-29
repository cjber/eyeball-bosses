# Eyeball Bosses

A [tModLoader](https://tmodloader.net) mod for Terraria 1.4.4 that adds two eyeball bosses with the full set of boss loot: Treasure Bags, trophies, Master Mode relics, masks, two Expert accessories and a summoner path. In Master Mode the Wall of Flesh also drops a small eyeball pet in place of the Goat Skull.

[![CI](https://github.com/cjber/eyeball-bosses/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/eyeball-bosses/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/eyeball-bosses/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/eyeball-bosses/releases)

![The enraged Eye Tyrant at night firing a ring of eye bolts, its Eyelings around it, while the player fights back beside a campfire](docs/screenshots/eye-tyrant-night.png)

The Eye Tyrant fires a ring of eyes into the night.

![The Watchful Eye hovering above a player who fires the Tear Staff](docs/screenshots/watchful-eye.png)

The Watchful Eye hovers above the player and fires a spread of eye bolts, while the player fights back with the Tear Staff it drops.

![The enraged Eye Tyrant with its Eyelings and a volley of eye bolts](docs/screenshots/eye-tyrant.png)

The hardmode Eye Tyrant after it enrages, with the Eyelings it has just spawned and a volley of eye bolts.

![Both Treasure Bags on the ground by a night campfire, with the staves, masks, lenses and Expert accessories that come out of them stacked on shelves above.](docs/screenshots/treasure-bags.png)

Both Treasure Bags on the ground by a night campfire, with the staves, masks, lenses and Expert accessories that come out of them stacked on shelves above.

![The Wall's Gaze pet hovering beside the player at dusk.](docs/screenshots/wall-gaze-pet.png)

The Wall's Gaze pet hovers by the player's shoulder at dusk and watches a nearby slime.

![The Eye Tyrant at night with three Eyeling Familiars diving at it and an Iris Sentry firing bolts, the boss marked by the Gazed eye](docs/screenshots/summoner.png)

Three Eyeling Familiars and an Iris Sentry attack an Eye Tyrant that Tyrant's Gaze has marked.

![Both bosses' trophies and relics in a furnished room](docs/screenshots/trophies-and-relics.png)

Both bosses' trophies and Master Mode relics in a furnished trophy room, with the player in the Watchful Eye Mask.

## The bosses

### Watchful Eye

A pre-hardmode boss. Craft a Watchful Lens at a Demon or Crimson Altar from 6 Lens and either 3 Rotten Chunks or 3 Vertebrae, then use it. The boss hovers above you, fires spreads of eye bolts and charges. Below 55% health it fires wider spreads plus a ring of bolts and spawns two Eyelings.

In every mode it drops 5 to 15 Lesser Healing Potions. In Normal mode it also drops 1 to 2 Ocular Lens and a Tear Staff (1 in 3 by default). The Eyeling Staff drops at the same odds. In Expert and Master mode the Ocular Lens and staves come from its Treasure Bag, which also holds the Blink Charm.

### Eye Tyrant

A hardmode boss. Craft a Prismatic Iris at a Mythril or Orichalcum Anvil from 1 Ocular Lens, 3 Souls of Sight and 5 Hallowed Bars, then use it. The boss fires aimed eye bolts and rings of homing bolts and charges. At low health it fires larger rings, spawns three Eyelings and, once, blinks in front of you before its first charge after it enrages.

In every mode it drops 5 to 15 Greater Healing Potions. In Normal mode it also drops 2 to 3 Ocular Lens and an Iris Staff (1 in 3 by default). The Iris Sentry Staff drops at the same odds. In Expert and Master mode the Ocular Lens and staves come from its Treasure Bag, which also holds Tyrant's Gaze.

### Loot shared by both bosses

- Trophy: 1 in 10 in every mode.
- Mask: 1 in 7 in every mode, from the Treasure Bag in Expert and Master mode.
- Relic: always dropped in Master Mode.
- Treasure Bag: dropped in Expert and Master mode. Both bosses are also listed in the Bestiary, and Boss Checklist shows them if it is installed.

### Items

- Tear Staff: magic staff, 26 damage, 8 mana. Fires a Tear Bolt that pierces up to three enemies.
- Iris Staff: magic staff, 66 damage, 14 mana. Fires an Iris Orb that curves toward nearby enemies and pierces twice.
- Blink Charm: after you are hit you stay protected for one second. It recharges ten seconds after it triggers.
- Tyrant's Gaze: +4 defence. After you are hit, nearby enemies are revealed for six seconds and take extra damage from your summons.
- Eyeling Staff: summon staff from the Watchful Eye, 14 damage, 10 mana. Summons an Eyeling Familiar that dives at the nearest enemy.
- Iris Sentry Staff: sentry staff from the Eye Tyrant, 48 damage, 14 mana. The Iris Sentry fires an eye bolt every 0.7 seconds at the nearest enemy in sight.
- Gazed: the debuff Tyrant's Gaze applies. Gazed enemies take 8 more damage from your minions and sentries.
- Wall's Gaze: in Master Mode the Wall of Flesh drops this pet item at the vanilla 1 in 4 chance per player instead of the Goat Skull. The pet hovers behind you, looks at nearby enemies and blinks.

## Install

Requires tModLoader for Terraria 1.4.4.

Download `eyeball-bosses.tmod` from the [latest release](https://github.com/cjber/eyeball-bosses/releases/latest), copy it into your tModLoader `Mods` folder and enable Eyeball Bosses under Workshop > Manage Mods. To build it yourself, clone this repo, install the .NET 8 SDK and run `scripts/gate.sh`, which packages `dist/eyeball-bosses.tmod`.

## Configuration

Settings > Mod Configuration > Eyeball Bosses sets the boss health and damage multipliers, the enrage threshold, the staff drop odds, whether Wall's Gaze replaces the Goat Skull, and whether bosses announce themselves in chat. Turning off the Goat Skull replacement keeps the vanilla Goat Skull and adds Wall's Gaze as a separate drop.

## Languages

The mod is available in English, French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish. All languages except English are machine translated. Corrections are welcome.

## Compatibility

Works in single player and multiplayer. In multiplayer the server owns the boss AI and config, Eyelings and projectiles sync to every player, and chat announcements go to everyone. The mod changes only the Wall of Flesh's Master Mode Goat Skull drop. Other Wall of Flesh drops are unaffected.

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/eyeball-bosses/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)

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
