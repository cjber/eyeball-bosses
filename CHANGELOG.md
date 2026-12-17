# Changelog

All notable changes to this project are documented here, in [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) form.

## [Unreleased]

### Added

- Treasure Bags for both bosses in Expert and Master mode. The Watchful Eye bag holds the new Blink Charm and the Eye Tyrant bag holds the new Tyrant's Gaze.
- Trophies, Master Mode relics and masks for both bosses, with hand-drawn sprites.
- Bestiary entries for both bosses and the Eyeling, and Boss Checklist support with downed tracking.
- Both bosses can be summoned in multiplayer.
- Screenshots are rebuilt by `scripts/capture.sh` from the real game, and the icon is a crop of the Watchful Eye sprite.

### Fixed

- Master Mode Wall of Flesh now drops Wall's Gaze instead of the Goat Skull. The Goat Skull rule was never matched, so both dropped.
- Boss loot drops from the NPC only in Normal mode and comes from the Treasure Bag in Expert and Master mode.

## [1.1.0] - 2026-12-17

### Added

- Server-side config for boss health and damage multipliers, the enrage threshold, staff drop odds, replacing the Wall of Flesh's Goat Skull with Wall's Gaze, and chat announcements.
- Chat messages when each boss arrives and when it enrages.
- Enraged Eye Tyrant blinks in front of its target once before charging.

### Fixed

- Bosses retarget another living player in multiplayer instead of despawning when their current target dies.
- Eyelings despawn when their boss is gone or no player is in range.

## [1.0.0] - 2026-12-16

### Added

- Watchful Eye boss: summoned with the craftable Watchful Lens, hovers above the player, fires eye bolts and charges. Below 55% health it enrages, widens its volleys, adds a ring of bolts and spawns two Eyelings.
- Eye Tyrant boss: hardmode boss summoned with the Prismatic Iris. Fires aimed eye bolts and homing rings, charges, and below 55% health fires larger rings and spawns three Eyelings.
- Loot: Ocular Lens material, Tear Staff (piercing Tear Bolt) from the Watchful Eye, and Iris Staff (homing Iris Orb) from the Eye Tyrant.
- Wall's Gaze eye pet: replaces the Wall of Flesh's Master Mode Goat Skull drop with a 1 in 4 chance per player. The pet follows behind the player, tracks nearby enemies with its pupil and blinks.
