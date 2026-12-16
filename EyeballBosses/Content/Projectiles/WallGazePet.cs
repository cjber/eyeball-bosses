using EyeballBosses.Common;
using EyeballBosses.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Projectiles;

/// <summary>The Wall's Gaze pet: a little floating eyeball that follows behind the player and watches nearby enemies.</summary>
public class WallGazePet : ModProjectile
{
    public override void SetStaticDefaults()
    {
        Main.projPet[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 24;
        Projectile.height = 24;
        Projectile.aiStyle = -1;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.netImportant = true;
        Projectile.timeLeft = 2;
        Projectile.light = 0.3f;
    }

    public override bool MinionContactDamage() => false;

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || player.dead || !player.HasBuff(ModContent.BuffType<WallGazeBuff>()))
        {
            Projectile.Kill();
            return;
        }

        Projectile.timeLeft = 2;
        int tick = (int)++Projectile.localAI[0];

        Vector2 goal = player.Center + new Vector2(
            PetMath.FollowOffsetX(player.direction),
            -34f + PetMath.BobOffset(tick));
        Vector2 toGoal = goal - Projectile.Center;
        if (toGoal.Length() > 420f)
        {
            Projectile.Center = goal;
            Projectile.velocity = Vector2.Zero;
        }
        else
        {
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, toGoal * 0.14f, 0.25f);
            float speed = Projectile.velocity.Length();
            if (speed > 16f) Projectile.velocity *= 16f / speed;
        }

        // Look at the nearest enemy, or ahead of the player when nothing is around.
        Vector2 lookAt = player.Center + new Vector2(player.direction * 220f, -70f);
        float nearest = PetMath.MaxPupilRange;
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.lifeMax <= 5) continue;
            float distance = Vector2.Distance(npc.Center, Projectile.Center);
            if (distance < nearest)
            {
                nearest = distance;
                lookAt = npc.Center;
            }
        }
        Projectile.localAI[1] = lookAt.X - Projectile.Center.X;
        Projectile.localAI[2] = lookAt.Y - Projectile.Center.Y;

        if (!Main.dedServ && Main.rand.NextBool(18))
        {
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Blood, 0f, 0f, 120, default, 0.7f);
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        if (PetMath.IsBlinking((int)Projectile.localAI[0]))
        {
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Main.EntitySpriteDraw(
                texture, Projectile.Center - Main.screenPosition, null, lightColor,
                0f, texture.Size() / 2f, new Vector2(1f, 0.22f), SpriteEffects.None, 0f);
            return false;
        }
        return true;
    }

    public override void PostDraw(Color lightColor)
    {
        if (PetMath.IsBlinking((int)Projectile.localAI[0])) return;
        Texture2D pupil = ModContent.Request<Texture2D>(Texture + "Pupil", AssetRequestMode.ImmediateLoad).Value;
        var offset = PetMath.PupilOffset(Projectile.localAI[1], Projectile.localAI[2]);
        Vector2 position = Projectile.Center + new Vector2(offset.X, offset.Y) - Main.screenPosition;
        Main.EntitySpriteDraw(pupil, position, null, Color.White, 0f, pupil.Size() / 2f, 1f, SpriteEffects.None, 0f);
    }
}
