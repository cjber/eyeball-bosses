using EyeballBosses.Common;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Projectiles;

/// <summary>Sentry from the Iris Sentry Staff: floats where it was placed and fires bolts at the nearest enemy in sight.</summary>
public class IrisSentry : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = 2;
    }

    public override void SetDefaults()
    {
        Projectile.width = 30;
        Projectile.height = 30;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.sentry = true;
        Projectile.DamageType = DamageClass.Summon;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.netImportant = true;
        Projectile.timeLeft = Projectile.SentryLifeTime;
        Projectile.light = 0.5f;
    }

    public override bool? CanDamage() => false;

    public override bool? CanCutTiles() => false;

    public override void AI()
    {
        if (Projectile.localAI[1] == 0f)
        {
            Projectile.localAI[1] = Projectile.Center.Y;
            Projectile.ai[1] = SummonRules.SentryShotTicks;
        }
        Projectile.ai[0]++;
        Projectile.ai[1]++;
        Projectile.Center = new Vector2(Projectile.Center.X, Projectile.localAI[1] + 3f * MathF.Sin(Projectile.ai[0] * 0.06f));
        Projectile.frame = SummonRules.SentryFrame((int)Projectile.ai[1]);

        if (Main.myPlayer != Projectile.owner || !SummonRules.SentryShouldFire((int)Projectile.ai[1]))
            return;
        NPC target = null;
        float best = SummonRules.SentrySight;
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.CanBeChasedBy(this)) continue;
            float distance = Vector2.Distance(npc.Center, Projectile.Center);
            if (distance < best && Collision.CanHitLine(Projectile.position, Projectile.width, Projectile.height, npc.position, npc.width, npc.height))
            {
                best = distance;
                target = npc;
            }
        }
        if (target == null)
            return;
        var aim = BossCombat.Aim(target.Center.X - Projectile.Center.X, target.Center.Y - Projectile.Center.Y, SummonRules.SentryBoltSpeed);
        Projectile.NewProjectile(
            Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(aim.X, aim.Y),
            ModContent.ProjectileType<IrisSentryBolt>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
        Projectile.ai[1] = 0f;
        Projectile.netUpdate = true;
    }
}
