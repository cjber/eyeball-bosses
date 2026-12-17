using System;

namespace EyeballBosses.Common;

/// <summary>Pure cosmetic rules for the eye pet, free of Terraria types so tests can run without tModLoader.</summary>
public static class PetMath
{
    public const int BlinkDurationTicks = 9;
    public const int BlinkPeriodTicks = 190;
    public const float MaxPupilOffset = 4.5f;
    public const float MaxPupilRange = 720f;
    public const float FullGazeDistance = 120f;

    public static bool IsBlinking(int tick)
    {
        if (tick < 0) return false;
        return tick % BlinkPeriodTicks < BlinkDurationTicks;
    }

    /// <summary>Vertical bob offset in pixels for the pet's hover.</summary>
    public static float BobOffset(int tick, float amplitude = 5f)
    {
        return MathF.Sin(tick * 0.06f) * amplitude;
    }

    /// <summary>Pupil offset from the eye center toward a look target, clamped to the iris radius.</summary>
    public static (float X, float Y) PupilOffset(float dx, float dy, float maxOffset = MaxPupilOffset, float range = FullGazeDistance)
    {
        float distance = MathF.Sqrt(dx * dx + dy * dy);
        if (distance < 0.001f || maxOffset <= 0f || range <= 0f) return (0f, 0f);
        float scale = maxOffset * MathF.Min(1f, distance / range);
        return (dx / distance * scale, dy / distance * scale);
    }

    /// <summary>Horizontal follow offset behind the player, in pixels, given the player's facing direction.</summary>
    public static float FollowOffsetX(int direction, float distance = 44f) => -Math.Sign(direction == 0 ? 1 : direction) * distance;
}
