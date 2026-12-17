using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

/// <summary>A vanity boss mask worn on the head.</summary>
public abstract class EyeballMask : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 22;
        Item.maxStack = 1;
        Item.rare = ItemRarityID.Blue;
        Item.vanity = true;
        Item.value = Item.sellPrice(silver: 75);
    }
}

[AutoloadEquip(EquipType.Head)]
public class WatchfulEyeMask : EyeballMask
{
}

[AutoloadEquip(EquipType.Head)]
public class EyeTyrantMask : EyeballMask
{
}
