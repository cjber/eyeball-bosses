using EyeballBosses.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

/// <summary>A Master Mode boss relic.</summary>
public abstract class EyeballRelic : ModItem
{
    protected abstract int TileType { get; }

    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(TileType, 0);
        Item.width = 30;
        Item.height = 40;
        Item.maxStack = Item.CommonMaxStack;
        Item.rare = ItemRarityID.Master;
        Item.master = true;
        Item.value = Item.buyPrice(gold: 5);
    }
}

public class WatchfulEyeRelic : EyeballRelic
{
    protected override int TileType => ModContent.TileType<WatchfulEyeRelicTile>();
}

public class EyeTyrantRelic : EyeballRelic
{
    protected override int TileType => ModContent.TileType<EyeTyrantRelicTile>();
}
