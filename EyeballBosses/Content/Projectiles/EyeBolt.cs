using EyeballBosses.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Projectiles;

/// <summary>Hostile eye projectile fired by both eyeball bosses. ai[0] above 0.5 makes it home in on players.</summary>
public class EyeBolt : ModProjectile
{
    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Type] = 5;
        ProjectileID.Sets.TrailingMode[Type] = 0;
        // Both bosses already derive bolt damage from scaled NPC.damage, so do not scale it again.
        ProjectileID.Sets.PlayerHurtDamageIgnoresDifficultyScaling[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.aiStyle = -1;
        Projectile.hostile = true;
        Projectile.friendly = false;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 320;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.light = 0.6f;
        Projectile.extraUpdates = 1;
    }

    public override void AI()
    {
        if (Projectile.ai[0] > 0.5f)
        {
            Player target = null;
            float best = 900f;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                Player player = Main.player[i];
                if (!player.active || player.dead) continue;
                float distance = Vector2.Distance(player.Center, Projectile.Center);
                if (distance < best)
                {
                    best = distance;
                    target = player;
                }
            }
            if (target != null)
            {
                var turned = BossCombat.TurnToward(
                    Projectile.velocity.X, Projectile.velocity.Y,
                    target.Center.X - Projectile.Center.X, target.Center.Y - Projectile.Center.Y,
                    0.035f);
                Projectile.velocity = new Vector2(turned.X, turned.Y);
            }
        }

        Projectile.rotation = Projectile.velocity.ToRotation();
        if (!Main.dedServ && Main.rand.NextBool(3))
        {
            Dust.NewDust(
                Projectile.position, Projectile.width, Projectile.height, DustID.RedTorch,
                -Projectile.velocity.X * 0.1f, -Projectile.velocity.Y * 0.1f, 120, default, 0.8f);
        }
    }

    public override void OnKill(int timeLeft)
    {
        if (Main.dedServ) return;
        for (int i = 0; i < 6; i++)
        {
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0f, 0f, 100, default, 0.9f);
        }
    }
}
