using System;

namespace EyeballBosses.Common;

/// <summary>Pure boss state, timing and aiming rules, free of Terraria types so tests can run without tModLoader.</summary>
public static class BossCombat
{
    public const int HoverState = 0;
    public const int WindupState = 1;
    public const int ChargeState = 2;
    public const int RecoverState = 3;
    public const int BlinkState = 4;

    public const int BlinkTicks = 20;
    public const float MaxTargetDistance = 4500f;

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
        BlinkState => BlinkTicks,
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
            RecoverState => HoverState,
            BlinkState => WindupState,
            _ => HoverState
        };
    }

    /// <summary>True when a phase change should fire its one-time minion spawn.</summary>
    public static bool ShouldSpawnMinions(bool enraged, bool alreadySpawned) => enraged && !alreadySpawned;

    /// <summary>True when an enraged boss that can blink has not blinked yet.</summary>
    public static bool ShouldBlink(bool enraged, bool alreadyBlinked, bool canBlink) => canBlink && enraged && !alreadyBlinked;

    /// <summary>Where a blinking boss lands: in front of the player at hover height, on the side the player faces.</summary>
    public static (float X, float Y) BlinkPoint(float playerX, float playerY, int direction, float distance = 240f, float height = 130f)
    {
        float sign = direction < 0 ? -1f : 1f;
        return (playerX + sign * distance, playerY - height);
    }

    /// <summary>True when a player is alive and close enough to keep a boss or minion in the fight.</summary>
    public static bool IsTargetValid(bool active, bool dead, float distance, float maxDistance)
    {
        return active && !dead && distance <= maxDistance;
    }

    /// <summary>True when a minion should leave because its boss is gone or no valid player remains.</summary>
    public static bool MinionShouldDespawn(bool bossAlive, bool targetValid) => !bossAlive || !targetValid;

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
