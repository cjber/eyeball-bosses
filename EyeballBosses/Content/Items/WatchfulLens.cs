using EyeballBosses.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

public class WatchfulLens : ModItem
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
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(silver: 2);
    }

    public override bool CanUseItem(Player player) => !NPC.AnyNPCs(ModContent.NPCType<WatchfulEye>());

    public override bool? UseItem(Player player)
    {
        if (player.whoAmI == Main.myPlayer)
            NPC.SpawnOnPlayer(player.whoAmI, ModContent.NPCType<WatchfulEye>());
        return true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Lens, 6)
            .AddIngredient(ItemID.RottenChunk, 3)
            .AddTile(TileID.DemonAltar)
            .Register();
        CreateRecipe()
            .AddIngredient(ItemID.Lens, 6)
            .AddIngredient(ItemID.Vertebrae, 3)
            .AddTile(TileID.DemonAltar)
            .Register();
    }
}
