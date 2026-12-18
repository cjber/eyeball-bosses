using EyeballBosses.Common;
using EyeballBosses.Content.Buffs;
using Terraria;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Global;

/// <summary>Adds the Gazed bonus to minion and sentry hits.</summary>
public class GazedGlobalNPC : GlobalNPC
{
    public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
    {
        bool summon = projectile.DamageType.CountsAsClass(DamageClass.Summon);
        modifiers.FlatBonusDamage += SummonRules.GazedBonus(npc.HasBuff(ModContent.BuffType<GazedBuff>()), summon);
    }
}
