using EyeballBosses.Content.Buffs;
using EyeballBosses.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

public class WallGazeItem : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.DefaultToVanitypet(ModContent.ProjectileType<WallGazePet>(), ModContent.BuffType<WallGazeBuff>());
        Item.width = 28;
        Item.height = 28;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.rare = ItemRarityID.Master;
        Item.value = Item.sellPrice(gold: 5);
    }

    // Vanilla applies buffType itself only for its own pet items.
    public override bool? UseItem(Player player)
    {
        if (player.whoAmI == Main.myPlayer) player.AddBuff(Item.buffType, 3600);
        return true;
    }
}
