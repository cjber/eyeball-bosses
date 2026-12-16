using System;
using EyeballBosses.Common;
using EyeballBosses.Content.Config;
using EyeballBosses.Content.Items;
using EyeballBosses.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.NPCs;

[AutoloadBossHead]
public class WatchfulEye : EyeballBoss
{
    protected override float HoverHeight => 165f;
    protected override float HoverSway => 150f;
    protected override float HoverSpeedNormal => 8.5f;
    protected override float HoverSpeedEnraged => 12f;
    protected override float ChargeSpeedNormal => 15f;
    protected override float ChargeSpeedEnraged => 18f;
    protected override int EnrageMinionCount => 2;

    protected override void ConfigureStats()
    {
        NPC.width = 76;
        NPC.height = 76;
        NPC.lifeMax = 2400;
        NPC.damage = 22;
        NPC.defense = 8;
        NPC.value = Item.buyPrice(gold: 2);
        Music = MusicID.Boss1;
    }

    protected override void FireVolley(NPC npc, Player player, bool enraged)
    {
        int type = ModContent.ProjectileType<EyeBolt>();
        int damage = NPC.damage / 2;
        Vector2 origin = npc.Center;
        var aim = BossCombat.Aim(player.Center.X - origin.X, player.Center.Y - origin.Y, enraged ? 8f : 6.5f);
        float[] spreads = enraged
            ? new[] { -0.3f, -0.15f, 0f, 0.15f, 0.3f }
            : new[] { -0.18f, 0f, 0.18f };
        foreach (float spread in spreads)
        {
            var rotated = BossCombat.Spread(aim.X, aim.Y, spread);
            Shoot(npc, origin, new Vector2(rotated.X, rotated.Y), type, damage);
        }

        if (enraged && (int)(npc.localAI[0]++ % 3) == 2)
        {
            int ringSize = 8;
            for (int i = 0; i < ringSize; i++)
            {
                float angle = BossCombat.RingAngle(i, ringSize, npc.rotation);
                var velocity = BossCombat.Aim(MathF.Cos(angle), MathF.Sin(angle), 4.2f);
                Shoot(npc, origin, new Vector2(velocity.X, velocity.Y), type, damage);
            }
        }
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        EyeballConfig config = ModContent.GetInstance<EyeballConfig>();
        int staffChance = ConfigRules.ClampStaffDropDenominator(config?.StaffDropDenominator ?? ConfigRules.DefaultStaffDropDenominator);
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OcularLens>(), 1, 1, 2));
        npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<TearStaff>(), staffChance));
        npcLoot.Add(ItemDropRule.Common(ItemID.LesserHealingPotion, 1, 5, 10));
    }
}
