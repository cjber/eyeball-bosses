using EyeballBosses.Common;
using EyeballBosses.Content.Config;
using EyeballBosses.Content.Items;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.NPCs;

/// <summary>The loot both bosses drop in Normal mode and their Treasure Bags hold in Expert and Master mode.</summary>
public static class BossDrops
{
    static int StaffChance()
    {
        EyeballConfig config = ModContent.GetInstance<EyeballConfig>();
        return ConfigRules.ClampStaffDropDenominator(config?.StaffDropDenominator ?? ConfigRules.DefaultStaffDropDenominator);
    }

    public static IItemDropRule[] WatchfulEye() => new[]
    {
        ItemDropRule.Common(ModContent.ItemType<OcularLens>(), 1, 1, 2),
        ItemDropRule.Common(ModContent.ItemType<TearStaff>(), StaffChance()),
        ItemDropRule.Common(ModContent.ItemType<EyelingStaff>(), StaffChance()),
        ItemDropRule.Common(ItemID.LesserHealingPotion, 1, 5, 10),
    };

    public static IItemDropRule[] EyeTyrant() => new[]
    {
        ItemDropRule.Common(ModContent.ItemType<OcularLens>(), 1, 2, 3),
        ItemDropRule.Common(ModContent.ItemType<IrisStaff>(), StaffChance()),
        ItemDropRule.Common(ModContent.ItemType<IrisSentryStaff>(), StaffChance()),
        ItemDropRule.Common(ItemID.GreaterHealingPotion, 1, 5, 10),
    };
}
