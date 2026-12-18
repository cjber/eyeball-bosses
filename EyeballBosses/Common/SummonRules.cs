using System;

namespace EyeballBosses.Common;

/// <summary>Pure numbers and aiming for the Eyeling Staff, the Iris Sentry Staff and the Gazed debuff.</summary>
public static class SummonRules
{
    /// <summary>Gazed lasts as long as the reveal it comes with.</summary>
    public const int GazedTicks = ExpertRules.TyrantsGazeRevealTicks;

    /// <summary>Enemies within this many pixels of the wearer are Gazed when Tyrant's Gaze triggers.</summary>
    public const float GazeRange = 700f;

    /// <summary>Flat damage added to every minion and sentry hit on a Gazed enemy.</summary>
    public const int GazedBonusDamage = 8;

    public const float FamiliarSight = 640f;
    public const float FamiliarDashSpeed = 9f;
    public const float FamiliarIdleSpeed = 6f;

    public const float SentrySight = 560f;
    public const int SentryShotTicks = 42;
    public const float SentryBoltSpeed = 12f;

    public static bool InRange(float dx, float dy, float range) => dx * dx + dy * dy <= range * range;

    /// <summary>The bonus a hit gains: only summon hits on a Gazed enemy, and never below zero.</summary>
    public static int GazedBonus(bool gazed, bool summonHit) => gazed && summonHit ? GazedBonusDamage : 0;

    /// <summary>Where each Eyeling Familiar hovers while it has no target: fanned out above the player.</summary>
    public static (float X, float Y) FamiliarIdleOffset(int index, int count, int tick)
    {
        if (count < 1) count = 1;
        float slot = count == 1 ? 0f : (index - (count - 1) / 2f) / ((count - 1) / 2f);
        float x = slot * Math.Min(40f + 10f * count, 110f);
        float y = -54f - Math.Abs(slot) * 12f + 5f * MathF.Sin((tick + index * 17) * 0.05f);
        return (x, y);
    }

    /// <summary>The sentry fires again once its shot timer reaches the interval.</summary>
    public static bool SentryShouldFire(int ticksSinceShot) => ticksSinceShot >= SentryShotTicks;

    /// <summary>Which of two frames the Iris Sentry shows: the lid drops for a few ticks after each shot.</summary>
    public static int SentryFrame(int ticksSinceShot) => ticksSinceShot < 8 ? 1 : 0;
}
