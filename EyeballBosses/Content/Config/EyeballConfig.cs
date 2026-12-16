using System.ComponentModel;
using EyeballBosses.Common;
using Terraria.ModLoader.Config;

namespace EyeballBosses.Content.Config;

/// <summary>Server-side settings for boss difficulty, loot odds, the Wall's Gaze drop and announcements.</summary>
public class EyeballConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Range(ConfigRules.MinMultiplier, ConfigRules.MaxMultiplier)]
    [DefaultValue(ConfigRules.DefaultHealthMultiplier)]
    public float BossHealthMultiplier { get; set; } = ConfigRules.DefaultHealthMultiplier;

    [Range(ConfigRules.MinMultiplier, ConfigRules.MaxMultiplier)]
    [DefaultValue(ConfigRules.DefaultDamageMultiplier)]
    public float BossDamageMultiplier { get; set; } = ConfigRules.DefaultDamageMultiplier;

    [Range(ConfigRules.MinEnragePercent, ConfigRules.MaxEnragePercent)]
    [DefaultValue(ConfigRules.DefaultEnragePercent)]
    public int EnrageThresholdPercent { get; set; } = ConfigRules.DefaultEnragePercent;

    [Range(ConfigRules.MinStaffDropDenominator, ConfigRules.MaxStaffDropDenominator)]
    [DefaultValue(ConfigRules.DefaultStaffDropDenominator)]
    public int StaffDropDenominator { get; set; } = ConfigRules.DefaultStaffDropDenominator;

    [DefaultValue(true)]
    public bool ReplaceGoatMount { get; set; } = true;

    [DefaultValue(true)]
    public bool EnableAnnouncements { get; set; } = true;
}
