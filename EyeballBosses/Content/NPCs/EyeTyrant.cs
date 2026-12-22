using System;
using EyeballBosses.Common;
using EyeballBosses.Content.Config;
using EyeballBosses.Content.Items;
using EyeballBosses.Content.Projectiles;
using EyeballBosses.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.NPCs;

[AutoloadBossHead]
public class EyeTyrant : EyeballBoss
{
    protected override float HoverHeight => 195f;
    protected override float HoverSway => 200f;
    protected override float HoverSpeedNormal => 10.5f;
    protected override float HoverSpeedEnraged => 14f;
    protected override float ChargeSpeedNormal => 18f;
    protected override float ChargeSpeedEnraged => 22f;
    protected override int EnrageMinionCount => 3;
    protected override bool CanBlink => true;

    protected override void ConfigureStats()
    {
        NPC.width = 124;
        NPC.height = 124;
        NPC.lifeMax = 18000;
        NPC.damage = 58;
        NPC.defense = 28;
        NPC.value = Item.buyPrice(gold: 8);
        Music = MusicID.Boss2;
    }

    public override void BossLoot(ref int potionType)
    {
        potionType = ItemID.GreaterHealingPotion;
    }

    protected override void FireVolley(NPC npc, Player player, bool enraged)
    {
        int type = ModContent.ProjectileType<EyeBolt>();
        int damage = NPC.damage / 2;
        Vector2 origin = npc.Center;
        var aim = BossCombat.Aim(player.Center.X - origin.X, player.Center.Y - origin.Y, enraged ? 9f : 7.5f);
        int shots = enraged ? 5 : 3;
        float step = enraged ? 0.16f : 0.2f;
        for (int i = 0; i < shots; i++)
        {
            float spread = (i - (shots - 1) / 2f) * step;
            var rotated = BossCombat.Spread(aim.X, aim.Y, spread);
            Shoot(npc, origin, new Vector2(rotated.X, rotated.Y), type, damage);
        }

        if (!enraged && (int)(npc.localAI[0]++ % 2) == 0) return;

        int ringSize = enraged ? 12 : 8;
        for (int i = 0; i < ringSize; i++)
        {
            float angle = BossCombat.RingAngle(i, ringSize, npc.rotation);
            var velocity = BossCombat.Aim(MathF.Cos(angle), MathF.Sin(angle), enraged ? 5f : 4.2f);
            Shoot(npc, origin, new Vector2(velocity.X, velocity.Y), type, damage, ai0: 1f);
        }
    }

    protected override int BagType => ModContent.ItemType<EyeTyrantBag>();
    protected override int TrophyType => ModContent.ItemType<EyeTyrantTrophy>();
    protected override int RelicType => ModContent.ItemType<EyeTyrantRelic>();
    protected override int MaskType => ModContent.ItemType<EyeTyrantMask>();
    protected override ref bool DownedFlag => ref DownedBossSystem.downedEyeTyrant;
    protected override IItemDropRule[] CoreDrops() => BossDrops.EyeTyrant();
}
