using EyeballBosses.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

public class PrismaticIris : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 3;
    }

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.useStyle = ItemUseStyleID.HoldUp;
        Item.useAnimation = 45;
        Item.useTime = 45;
        Item.UseSound = SoundID.Roar;
        Item.rare = ItemRarityID.Pink;
        Item.value = Item.sellPrice(gold: 2);
    }

    public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<EyeTyrant>());

    public override bool? UseItem(Player player)
    {
        if (player.whoAmI == Main.myPlayer)
            NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<EyeTyrant>());
        return true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<OcularLens>()
            .AddIngredient(ItemID.SoulofSight, 3)
            .AddIngredient(ItemID.HallowedBar, 5)
            .AddTile(TileID.MythrilAnvil)
            .Register();
    }
}
