using System;

namespace EyeballBosses.Common;

/// <summary>Pure bounds and maths for the server config options, free of Terraria types so tests can run without tModLoader.</summary>
public static class ConfigRules
{
    public const float DefaultHealthMultiplier = 1f;
    public const float DefaultDamageMultiplier = 1f;
    public const float MinMultiplier = 0.5f;
    public const float MaxMultiplier = 3f;

    public const int DefaultEnragePercent = 55;
    public const int MinEnragePercent = 10;
    public const int MaxEnragePercent = 90;

    public const int DefaultStaffDropDenominator = 3;
    public const int MinStaffDropDenominator = 1;
    public const int MaxStaffDropDenominator = 10;

    public static float ClampMultiplier(float value) => Math.Clamp(value, MinMultiplier, MaxMultiplier);

    public static int ScaleLife(int lifeMax, float multiplier)
    {
        if (lifeMax <= 0) return 0;
        double scaled = Math.Round(lifeMax * (double)ClampMultiplier(multiplier), MidpointRounding.AwayFromZero);
        if (scaled < 1) return 1;
        if (scaled > int.MaxValue) return int.MaxValue;
        return (int)scaled;
    }

    public static int ScaleDamage(int damage, float multiplier)
    {
        if (damage <= 0) return 0;
        return ScaleLife(damage, multiplier);
    }

    public static int ClampEnragePercent(int percent) => Math.Clamp(percent, MinEnragePercent, MaxEnragePercent);

    public static int ClampStaffDropDenominator(int denominator) => Math.Clamp(denominator, MinStaffDropDenominator, MaxStaffDropDenominator);
}
