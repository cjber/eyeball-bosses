using EyeballBosses.Common;
using EyeballBosses.Content.Buffs;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Global;

/// <summary>Adds the Gazed bonus to minion and sentry hits, and draws a sighting mark over Gazed enemies.</summary>
public class GazedGlobalNPC : GlobalNPC
{
    public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
    {
        bool summon = projectile.DamageType.CountsAsClass(DamageClass.Summon);
        modifiers.FlatBonusDamage += SummonRules.GazedBonus(npc.HasBuff(ModContent.BuffType<GazedBuff>()), summon);
    }

    public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (!npc.HasBuff(ModContent.BuffType<GazedBuff>()))
            return;
        Texture2D mark = ModContent.Request<Texture2D>("EyeballBosses/Content/Buffs/GazedBuff").Value;
        Vector2 position = new Vector2(npc.Center.X, npc.Top.Y - 18f) - screenPos;
        spriteBatch.Draw(mark, position, null, Color.White, 0f, mark.Size() / 2f, 1f, SpriteEffects.None, 0f);
    }
}
