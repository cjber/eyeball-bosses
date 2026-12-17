using EyeballBosses.Common;
using EyeballBosses.Content.Players;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

/// <summary>Expert accessory from the Watchful Eye's Treasure Bag.</summary>
public class BlinkCharm : ModItem
{
    public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(
        ExpertRules.BlinkCharmImmuneTicks / ExpertRules.TicksPerSecond,
        ExpertRules.BlinkCharmCooldownTicks / ExpertRules.TicksPerSecond);

    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.accessory = true;
        Item.expert = true;
        Item.rare = ItemRarityID.Expert;
        Item.value = Item.sellPrice(gold: 2);
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.GetModPlayer<ExpertPlayer>().blinkCharm = true;
    }
}
