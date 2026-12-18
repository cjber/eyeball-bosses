using EyeballBosses.Common;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Buffs;

/// <summary>Put on enemies by Tyrant's Gaze: minions and sentries hit them harder.</summary>
public class GazedBuff : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
    }

    public override LocalizedText Description => base.Description.WithFormatArgs(SummonRules.GazedBonusDamage);
}
