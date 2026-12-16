using EyeballBosses.Common;
using EyeballBosses.Content.Config;
using EyeballBosses.Content.Items;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Global;

/// <summary>Replaces the Wall of Flesh's Master Mode Goat mount drop with the Wall's Gaze eye pet.</summary>
public class EyeDropGlobalNPC : GlobalNPC
{
    public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
    {
        if (npc.type != NPCID.WallofFlesh) return;
        EyeballConfig config = ModContent.GetInstance<EyeballConfig>();
        bool replaceGoat = LootRules.ShouldRemoveGoatMount(config?.ReplaceGoatMount ?? true);
        if (replaceGoat) npcLoot.RemoveWhere(IsGoatMountRule);
        npcLoot.Add(ItemDropRule.MasterModeDropOnAllPlayers(
            ModContent.ItemType<WallGazeItem>(),
            LootRules.MasterPetDropDenominator));
    }

    static bool IsGoatMountRule(IItemDropRule rule) => rule switch
    {
        DropBasedOnMasterMode master => IsGoatMountRule(master.ruleForMasterMode),
        CommonDrop drop => LootRules.IsGoatMountRule(drop.itemId),
        _ => false
    };
}
