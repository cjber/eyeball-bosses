# Changelog

All notable changes to this project are documented here, in [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) form.

## [Unreleased]

## [1.4.0] - 2026-12-30

### Added

- Machine translations for French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish.

## [1.3.1] - 2026-12-23

### Fixed

- Using Wall's Gaze now summons the pet.
- Eye bolts now disappear when the boss that fired them dies.
- Buried boss rewards now drop at the nearest living participant with room to collect them, or in clear space above the boss if nobody qualifies.
- Bosses now drop Terraria's default 5 to 15 healing potions when killed instead of adding extra potions to their loot tables and Treasure Bags. The Eye Tyrant drops Greater Healing Potions.
- Eye bolts no longer have their damage scaled a second time in Expert and Master Mode.
- Renamed the config menu entry to Difficulty and loot so it does not repeat the mod name.

## [1.3.0] - 2026-12-18

### Added

- Eyeling Staff from the Watchful Eye: summons an Eyeling Familiar minion that dashes at enemies.
- Iris Sentry Staff from the Eye Tyrant: places an Iris Sentry that fires violet bolts at enemies in sight.
- Gazed: Tyrant's Gaze now marks the enemies it reveals, and minions and sentries deal 8 more damage to them.

### Fixed

- The Wall's Gaze pet's pupil now sits in the middle of its eye, and turns clearly towards nearby enemies.

## [1.2.0] - 2026-12-17

### Added

- Treasure Bags for both bosses in Expert and Master mode, with the Blink Charm and Tyrant's Gaze.
- Trophies, Master Mode relics and masks. The mask drops 1 in 7 in every mode, and from bags in Expert and Master.
- Bestiary entries, Boss Checklist support and downed-boss tracking.
- New icon.

### Fixed

- Fixed summoning the bosses in multiplayer.
- Fixed the Goat Skull replacement: Master Mode Wall of Flesh now drops Wall's Gaze.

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
