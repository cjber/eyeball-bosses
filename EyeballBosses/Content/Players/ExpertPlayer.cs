using EyeballBosses.Common;
using EyeballBosses.Content.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Players;

/// <summary>Tracks the Blink Charm and Tyrant's Gaze, the two Treasure Bag accessories. Tyrant's Gaze also Gazes nearby enemies.</summary>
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

    /// <summary>Marks every enemy in range as Gazed. The hit is local, so a client tells the server about each debuff.</summary>
    void GazeAtNearbyEnemies()
    {
        int gazed = ModContent.BuffType<GazedBuff>();
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.lifeMax <= 5) continue;
            if (!SummonRules.InRange(npc.Center.X - Player.Center.X, npc.Center.Y - Player.Center.Y, SummonRules.GazeRange)) continue;
            npc.AddBuff(gazed, SummonRules.GazedTicks);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                NetMessage.SendData(MessageID.AddNPCBuff, -1, -1, null, i, gazed, SummonRules.GazedTicks);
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
        {
            revealTicks = ExpertRules.TyrantsGazeRevealTicks;
            if (Player.whoAmI == Main.myPlayer)
                GazeAtNearbyEnemies();
        }
    }
}
