using System.Collections.Generic;
using EyeballBosses.Common;
using EyeballBosses.Content.NPCs;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Items;

/// <summary>Treasure Bag dropped in Expert and Master mode: the boss's normal loot, its mask and one expert accessory.</summary>
public abstract class EyeballBossBag : ModItem
{
    protected abstract int BossType { get; }
    protected abstract int ExpertItemType { get; }
    protected abstract int MaskType { get; }
    protected abstract IEnumerable<IItemDropRule> CoreDrops();
    protected virtual bool PreHardmodeLike => false;

    public override void SetStaticDefaults()
    {
        ItemID.Sets.BossBag[Type] = true;
        ItemID.Sets.PreHardmodeLikeBossBag[Type] = PreHardmodeLike;
        Item.ResearchUnlockCount = 3;
    }

    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 32;
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.expert = true;
        Item.rare = ItemRarityID.Expert;
    }

    public override bool CanRightClick() => true;

    public override void ModifyItemLoot(ItemLoot itemLoot)
    {
        itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
        itemLoot.Add(ItemDropRule.NotScalingWithLuck(MaskType, LootRules.MaskDropDenominator));
        itemLoot.Add(ItemDropRule.Common(ExpertItemType));
        foreach (IItemDropRule rule in CoreDrops())
            itemLoot.Add(rule);
    }
}

public class WatchfulEyeBag : EyeballBossBag
{
    protected override int BossType => ModContent.NPCType<WatchfulEye>();
    protected override int ExpertItemType => ModContent.ItemType<BlinkCharm>();
    protected override int MaskType => ModContent.ItemType<WatchfulEyeMask>();
    protected override bool PreHardmodeLike => true;
    protected override IEnumerable<IItemDropRule> CoreDrops() => BossDrops.WatchfulEye();
}

public class EyeTyrantBag : EyeballBossBag
{
    protected override int BossType => ModContent.NPCType<EyeTyrant>();
    protected override int ExpertItemType => ModContent.ItemType<TyrantsGaze>();
    protected override int MaskType => ModContent.ItemType<EyeTyrantMask>();
    protected override IEnumerable<IItemDropRule> CoreDrops() => BossDrops.EyeTyrant();
}
