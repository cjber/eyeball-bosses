using EyeballBosses.Content.Buffs;
using EyeballBosses.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

/// <summary>Summons an Eyeling Familiar, a minion that flies at enemies. Dropped by the Watchful Eye.</summary>
public class EyelingStaff : ModItem
{
    public override void SetStaticDefaults()
    {
        ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
        ItemID.Sets.LockOnIgnoresCollision[Type] = true;
    }

    public override void SetDefaults()
    {
        Item.damage = 14;
        Item.DamageType = DamageClass.Summon;
        Item.mana = 10;
        Item.width = 38;
        Item.height = 38;
        Item.useTime = 36;
        Item.useAnimation = 36;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.noMelee = true;
        Item.knockBack = 2f;
        Item.value = Item.sellPrice(gold: 1);
        Item.rare = ItemRarityID.Orange;
        Item.UseSound = SoundID.Item44;
        Item.buffType = ModContent.BuffType<EyelingFamiliarBuff>();
        Item.shoot = ModContent.ProjectileType<EyelingFamiliar>();
    }

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        position = player.Center - new Vector2(0f, 24f);
        velocity = Vector2.Zero;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        player.AddBuff(Item.buffType, 2);
        Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI).originalDamage = Item.damage;
        return false;
    }
}
