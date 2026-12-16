using EyeballBosses.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

public class IrisStaff : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.staff[Type] = true;
    }

    public override void SetDefaults()
    {
        Item.damage = 66;
        Item.DamageType = DamageClass.Magic;
        Item.mana = 14;
        Item.width = 44;
        Item.height = 44;
        Item.useTime = 22;
        Item.useAnimation = 22;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.noMelee = true;
        Item.knockBack = 3.5f;
        Item.value = Item.sellPrice(gold: 4);
        Item.rare = ItemRarityID.Pink;
        Item.UseSound = SoundID.Item43;
        Item.autoReuse = true;
        Item.shoot = ModContent.ProjectileType<IrisOrb>();
        Item.shootSpeed = 7.5f;
    }

    public override Vector2? HoldoutOffset() => new Vector2(-4f, 0f);
}
