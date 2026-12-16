using System;

namespace EyeballBosses.Common;

/// <summary>Pure boss state, timing and aiming rules, free of Terraria types so tests can run without tModLoader.</summary>
public static class BossCombat
{
    public const int HoverState = 0;
    public const int WindupState = 1;
    public const int ChargeState = 2;
    public const int RecoverState = 3;

    public const int DefaultShotInterval = 80;
    public const int EnragedShotInterval = 52;
    public const int HoverTicks = 250;
    public const int EnragedHoverTicks = 190;
    public const int WindupTicks = 26;
    public const int ChargeTicks = 46;
    public const int RecoverTicks = 34;

    public const int EnragePercent = 55;

    public static bool IsEnraged(int life, int lifeMax, int percent = EnragePercent)
    {
        if (lifeMax <= 0) return false;
        return (long)Math.Max(life, 0) * 100 <= (long)lifeMax * percent;
    }

    public static int HoverDuration(bool enraged) => enraged ? EnragedHoverTicks : HoverTicks;

    public static int ShotInterval(bool enraged) => enraged ? EnragedShotInterval : DefaultShotInterval;

    public static int StateDuration(int state, bool enraged) => state switch
    {
        HoverState => HoverDuration(enraged),
        WindupState => WindupTicks,
        ChargeState => ChargeTicks,
        RecoverState => RecoverTicks,
        _ => HoverDuration(enraged)
    };

    /// <summary>State to enter once the current state's timer reaches its duration.</summary>
    public static int NextState(int state, int stateTimer, bool enraged)
    {
        if (stateTimer < StateDuration(state, enraged)) return state;
        return state switch
        {
            HoverState => WindupState,
            WindupState => ChargeState,
            ChargeState => RecoverState,
            _ => HoverState
        };
    }

    /// <summary>True when a phase change should fire its one-time minion spawn.</summary>
    public static bool ShouldSpawnMinions(bool enraged, bool alreadySpawned) => enraged && !alreadySpawned;

    public static (float X, float Y) Aim(float dx, float dy, float speed)
    {
        float length = MathF.Sqrt(dx * dx + dy * dy);
        if (length < 0.0001f) return (0f, -speed);
        return (dx / length * speed, dy / length * speed);
    }

    public static (float X, float Y) Rotate(float x, float y, float radians)
    {
        float cos = MathF.Cos(radians);
        float sin = MathF.Sin(radians);
        return (x * cos - y * sin, x * sin + y * cos);
    }

    /// <summary>Aim helper returning an offset angle in radians around a base velocity.</summary>
    public static (float X, float Y) Spread(float vx, float vy, float radians) => Rotate(vx, vy, radians);

    /// <summary>Rotate a velocity toward a target direction by at most maxTurn radians, keeping its speed.</summary>
    public static (float X, float Y) TurnToward(float vx, float vy, float targetDx, float targetDy, float maxTurn)
    {
        float speed = MathF.Sqrt(vx * vx + vy * vy);
        if (speed < 0.0001f || maxTurn <= 0f) return (vx, vy);
        float current = MathF.Atan2(vy, vx);
        float wanted = MathF.Atan2(targetDy, targetDx);
        float delta = wanted - current;
        while (delta > MathF.PI) delta -= 2f * MathF.PI;
        while (delta < -MathF.PI) delta += 2f * MathF.PI;
        float next = current + Math.Clamp(delta, -maxTurn, maxTurn);
        return (MathF.Cos(next) * speed, MathF.Sin(next) * speed);
    }

    /// <summary>Number of projectiles in a radial ring; the final piece is skipped when the ring is empty.</summary>
    public static int RingCount(int ringSize) => Math.Max(ringSize, 0);

    public static float RingAngle(int index, int ringSize, float startAngle = 0f)
    {
        if (ringSize <= 0) return startAngle;
        return startAngle + index * (2f * MathF.PI / ringSize);
    }
}
