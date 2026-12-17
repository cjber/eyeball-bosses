using EyeballBosses.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.NPCs;

/// <summary>Small flying eye spawned by an eyeball boss at half health.</summary>
public class Eyeling : ModNPC
{
    public override void SetStaticDefaults()
    {
        Main.npcFrameCount[Type] = 1;
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
            new FlavorTextBestiaryInfoElement(this.GetLocalizationKey("Bestiary")),
        });
    }

    public override void SetDefaults()
    {
        NPC.width = 24;
        NPC.height = 24;
        NPC.aiStyle = -1;
        NPC.lifeMax = 90;
        NPC.damage = 16;
        NPC.defense = 4;
        NPC.knockBackResist = 0.3f;
        NPC.noGravity = true;
        NPC.noTileCollide = true;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        NPC.npcSlots = 0f;
        NPC.value = 0f;
    }

    public override void AI()
    {
        NPC npc = NPC;
        bool bossAlive = NPC.AnyNPCs(ModContent.NPCType<WatchfulEye>()) || NPC.AnyNPCs(ModContent.NPCType<EyeTyrant>());
        int target = EyeballBoss.FindTarget(npc, 3600f);
        if (BossCombat.MinionShouldDespawn(bossAlive, target >= 0))
        {
            npc.velocity.Y -= 0.2f;
            npc.EncourageDespawn(10);
            return;
        }
        npc.target = target;
        Player player = Main.player[target];

        var velocity = BossCombat.Aim(player.Center.X - npc.Center.X, player.Center.Y - npc.Center.Y, 5.2f);
        npc.velocity = Vector2.Lerp(npc.velocity, new Vector2(velocity.X, velocity.Y), 0.045f);
        npc.rotation = npc.velocity.ToRotation();

        if (!Main.dedServ && Main.rand.NextBool(10))
        {
            Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood, 0f, 0f, 100, default, 0.8f);
        }
    }

    public override void OnKill()
    {
        if (Main.dedServ) return;
        for (int i = 0; i < 8; i++)
        {
            Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Blood, 0f, 0f, 100, default, 0.9f);
        }
    }
}
