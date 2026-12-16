using EyeballBosses.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

public class TearStaff : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.staff[Type] = true;
    }

    public override void SetDefaults()
    {
        Item.damage = 26;
        Item.DamageType = DamageClass.Magic;
        Item.mana = 8;
        Item.width = 42;
        Item.height = 42;
        Item.useTime = 18;
        Item.useAnimation = 18;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.noMelee = true;
        Item.knockBack = 2f;
        Item.value = Item.sellPrice(gold: 1);
        Item.rare = ItemRarityID.Orange;
        Item.UseSound = SoundID.Item43;
        Item.autoReuse = true;
        Item.shoot = ModContent.ProjectileType<TearBolt>();
        Item.shootSpeed = 11f;
    }

    public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);
}
