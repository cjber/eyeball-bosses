using EyeballBosses.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Projectiles;

/// <summary>Friendly iris orb from the Iris Staff. Curves toward nearby enemies and pierces twice.</summary>
public class IrisOrb : ModProjectile
{
    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Type] = 6;
        ProjectileID.Sets.TrailingMode[Type] = 0;
    }

    public override void SetDefaults()
    {
        Projectile.width = 18;
        Projectile.height = 18;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = 2;
        Projectile.timeLeft = 240;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.light = 0.7f;
        Projectile.DamageType = DamageClass.Magic;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 14;
        Projectile.extraUpdates = 1;
    }

    public override void AI()
    {
        NPC target = null;
        float best = 720f;
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.lifeMax <= 5) continue;
            float distance = Vector2.Distance(npc.Center, Projectile.Center);
            if (distance < best)
            {
                best = distance;
                target = npc;
            }
        }
        if (target != null)
        {
            var turned = BossCombat.TurnToward(
                Projectile.velocity.X, Projectile.velocity.Y,
                target.Center.X - Projectile.Center.X, target.Center.Y - Projectile.Center.Y,
                0.07f);
            Projectile.velocity = new Vector2(turned.X, turned.Y);
        }

        Projectile.rotation = Projectile.velocity.ToRotation();
        if (!Main.dedServ && Main.rand.NextBool(2))
        {
            Dust.NewDust(
                Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch,
                -Projectile.velocity.X * 0.1f, -Projectile.velocity.Y * 0.1f, 100, default, 0.9f);
        }
    }

    public override void OnKill(int timeLeft)
    {
        if (Main.dedServ) return;
        for (int i = 0; i < 10; i++)
        {
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleTorch, 0f, 0f, 100, default, 1f);
        }
    }
}
