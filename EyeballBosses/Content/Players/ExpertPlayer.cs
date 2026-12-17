using EyeballBosses.Common;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Players;

/// <summary>Tracks the Blink Charm and Tyrant's Gaze, the two Treasure Bag accessories.</summary>
public class ExpertPlayer : ModPlayer
{
    public bool blinkCharm;
    public bool tyrantsGaze;
    int blinkCooldown;
    int revealTicks;

    public override void ResetEffects()
    {
        blinkCharm = false;
        tyrantsGaze = false;
    }

    public override void UpdateDead()
    {
        blinkCooldown = 0;
        revealTicks = 0;
    }

    public override void PostUpdateEquips()
    {
        blinkCooldown = ExpertRules.CountDown(blinkCooldown);
        if (tyrantsGaze)
            Player.statDefense += ExpertRules.TyrantsGazeDefence;
        if (ExpertRules.RevealActive(revealTicks))
        {
            revealTicks = ExpertRules.CountDown(revealTicks);
            Player.detectCreature = true;
        }
    }

    public override void OnHurt(Player.HurtInfo info)
    {
        if (blinkCharm && ExpertRules.BlinkCharmReady(blinkCooldown))
        {
            Player.SetImmuneTimeForAllTypes(ExpertRules.BlinkCharmImmuneTime(Player.immuneTime));
            blinkCooldown = ExpertRules.BlinkCharmCooldownTicks;
            if (!Main.dedServ)
            {
                for (int i = 0; i < 12; i++)
                    Dust.NewDust(Player.position, Player.width, Player.height, DustID.Blood, 0f, -1f, 100, default, 0.9f);
            }
        }
        if (tyrantsGaze)
            revealTicks = ExpertRules.TyrantsGazeRevealTicks;
    }
}
