namespace EyeballBosses.Common;

/// <summary>Pure Wall of Flesh drop rules, free of Terraria types so tests can run without tModLoader.</summary>
public static class LootRules
{
    /// <summary>ItemID.WallOfFleshGoatMountItem (Goat Skull), the vanilla Master Mode mount drop.</summary>
    public const int GoatSkullItemId = 4795;

    /// <summary>Master Mode boss pets drop for each player at 1 in 4, matching the vanilla Goat Skull.</summary>
    public const int MasterPetDropDenominator = 4;

    public static bool IsGoatMountRule(int droppedItemId) => droppedItemId == GoatSkullItemId;

    public static bool ShouldRemoveGoatMount(bool replaceGoatMount) => replaceGoatMount;

    public static int MasterPetDropChancePercent() => 100 / MasterPetDropDenominator;
}
