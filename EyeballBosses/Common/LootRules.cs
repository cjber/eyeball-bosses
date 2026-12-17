namespace EyeballBosses.Common;

/// <summary>Pure drop rules, free of Terraria types so tests can run without tModLoader.</summary>
public static class LootRules
{
    /// <summary>ItemID.WallOfFleshGoatMountItem (Goat Skull), the vanilla Master Mode mount drop.</summary>
    public const int GoatSkullItemId = 4795;

    /// <summary>Master Mode boss pets drop for each player at 1 in 4, matching the vanilla Goat Skull.</summary>
    public const int MasterPetDropDenominator = 4;

    /// <summary>Boss trophies drop at 1 in 10 in every mode, as every vanilla boss trophy does.</summary>
    public const int TrophyDropDenominator = 10;

    /// <summary>Boss masks drop at 1 in 7 in Normal mode and from the Treasure Bag in Expert, as vanilla masks do.</summary>
    public const int MaskDropDenominator = 7;

    public static bool IsGoatMountRule(int droppedItemId) => droppedItemId == GoatSkullItemId;
}
