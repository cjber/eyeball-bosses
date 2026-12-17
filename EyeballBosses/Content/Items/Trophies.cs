using EyeballBosses.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

/// <summary>A boss trophy that hangs on the wall.</summary>
public abstract class EyeballTrophy : ModItem
{
    protected abstract int TileType { get; }

    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(TileType, 0);
        Item.width = 32;
        Item.height = 32;
        Item.maxStack = Item.CommonMaxStack;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.buyPrice(gold: 1);
    }
}

public class WatchfulEyeTrophy : EyeballTrophy
{
    protected override int TileType => ModContent.TileType<WatchfulEyeTrophyTile>();
}

public class EyeTyrantTrophy : EyeballTrophy
{
    protected override int TileType => ModContent.TileType<EyeTyrantTrophyTile>();
}
