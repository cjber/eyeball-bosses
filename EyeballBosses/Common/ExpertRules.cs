using System;

namespace EyeballBosses.Common;

/// <summary>Pure timing and strength rules for the two Treasure Bag accessories.</summary>
public static class ExpertRules
{
    public const int TicksPerSecond = 60;

    /// <summary>Blink Charm: protection after a hit lasts one second.</summary>
    public const int BlinkCharmImmuneTicks = 60;

    /// <summary>Blink Charm: it recharges ten seconds after it triggers.</summary>
    public const int BlinkCharmCooldownTicks = 600;

    /// <summary>Tyrant's Gaze: nearby enemies stay revealed for six seconds after a hit.</summary>
    public const int TyrantsGazeRevealTicks = 360;

    public const int TyrantsGazeDefence = 4;

    public static bool BlinkCharmReady(int cooldownTicks) => cooldownTicks <= 0;

    /// <summary>The Blink Charm only ever lengthens the protection a hit already gave.</summary>
    public static int BlinkCharmImmuneTime(int currentImmuneTicks) => Math.Max(currentImmuneTicks, BlinkCharmImmuneTicks);

    public static int CountDown(int ticks) => Math.Max(ticks - 1, 0);

    public static bool RevealActive(int revealTicks) => revealTicks > 0;
}
