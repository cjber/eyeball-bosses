using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

public class OcularLens : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 25;
    }

    public override void SetDefaults()
    {
        Item.width = 26;
        Item.height = 26;
        Item.maxStack = Item.CommonMaxStack;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(silver: 60);
    }
}
