using EyeballBosses.Common;
using EyeballBosses.Content.Buffs;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Projectiles;

/// <summary>Minion from the Eyeling Staff: hovers above the player and dashes at the nearest enemy.</summary>
public class EyelingFamiliar : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = 2;
        ProjectileID.Sets.MinionSacrificable[Type] = true;
        ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        ProjectileID.Sets.CultistIsResistantTo[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 22;
        Projectile.height = 22;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.minion = true;
        Projectile.minionSlots = 1f;
        Projectile.DamageType = DamageClass.Summon;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.netImportant = true;
        Projectile.timeLeft = 2;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 20;
        Projectile.light = 0.3f;
    }

    public override bool? CanCutTiles() => false;

    public override bool MinionContactDamage() => true;

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || player.dead || !player.HasBuff(ModContent.BuffType<EyelingFamiliarBuff>()))
        {
            Projectile.Kill();
            return;
        }
        Projectile.timeLeft = 2;
        int tick = (int)++Projectile.localAI[0];

        // Fan out with the other familiars the player owns.
        int index = 0;
        int count = 0;
        for (int i = 0; i < Main.maxProjectiles; i++)
        {
            Projectile other = Main.projectile[i];
            if (!other.active || other.owner != Projectile.owner || other.type != Type) continue;
            if (i == Projectile.whoAmI) index = count;
            count++;
        }

        NPC target = FindTarget(player);
        Vector2 goal;
        float speed;
        if (target != null)
        {
            goal = target.Center;
            speed = SummonRules.FamiliarDashSpeed;
        }
        else
        {
            var offset = SummonRules.FamiliarIdleOffset(index, count, tick);
            goal = player.Center + new Vector2(offset.X, offset.Y);
            speed = SummonRules.FamiliarIdleSpeed;
        }

        Vector2 toGoal = goal - Projectile.Center;
        if (target == null && toGoal.Length() > 1200f)
        {
            Projectile.Center = goal;
            Projectile.velocity = Vector2.Zero;
        }
        else
        {
            var aim = BossCombat.Aim(toGoal.X, toGoal.Y, target != null ? speed : MathHelper.Min(speed + toGoal.Length() * 0.03f, 16f));
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, new Vector2(aim.X, aim.Y), target != null ? 0.08f : 0.12f);
        }

        if (Projectile.velocity.X != 0f)
            Projectile.spriteDirection = Projectile.direction = Projectile.velocity.X > 0f ? 1 : -1;
        Projectile.rotation = Projectile.velocity.X * 0.04f;
        Projectile.frameCounter++;
        if (Projectile.frameCounter >= 6)
        {
            Projectile.frameCounter = 0;
            Projectile.frame = (Projectile.frame + 1) % 2;
        }
    }

    NPC FindTarget(Player player)
    {
        if (player.HasMinionAttackTargetNPC)
        {
            NPC forced = Main.npc[player.MinionAttackTargetNPC];
            if (forced.CanBeChasedBy(this) && SummonRules.InRange(forced.Center.X - Projectile.Center.X, forced.Center.Y - Projectile.Center.Y, 1400f))
                return forced;
        }
        NPC best = null;
        float bestDistance = SummonRules.FamiliarSight;
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.CanBeChasedBy(this)) continue;
            float distance = Vector2.Distance(npc.Center, player.Center);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = npc;
            }
        }
        return best;
    }
}
