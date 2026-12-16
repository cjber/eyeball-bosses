using System;
using EyeballBosses.Common;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;

namespace EyeballBosses.Content.NPCs;

/// <summary>Shared hover, windup, charge and recover state machine for the eyeball bosses.</summary>
public abstract class EyeballBoss : ModNPC
{
    protected abstract float HoverHeight { get; }
    protected abstract float HoverSway { get; }
    protected abstract float HoverSpeedNormal { get; }
    protected abstract float HoverSpeedEnraged { get; }
    protected abstract float ChargeSpeedNormal { get; }
    protected abstract float ChargeSpeedEnraged { get; }
    protected abstract int EnrageMinionCount { get; }
    protected abstract void ConfigureStats();
    protected abstract void FireVolley(NPC npc, Player player, bool enraged);

    public override void SetDefaults()
    {
        NPC.aiStyle = -1;
        NPC.boss = true;
        NPC.noGravity = true;
        NPC.noTileCollide = true;
        NPC.knockBackResist = 0f;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        ConfigureStats();
    }

    public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
    {
        bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
        {
            BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
            new FlavorTextBestiaryInfoElement(this.GetLocalizationKey("Bestiary")),
        });
    }

    public override void AI()
    {
        NPC npc = NPC;
        npc.TargetClosest(true);
        Player player = Main.player[npc.target];
        if (!player.active || player.dead || Vector2.Distance(player.Center, npc.Center) > 4500f)
        {
            npc.velocity.Y -= 0.35f;
            npc.EncourageDespawn(10);
            return;
        }

        bool enraged = BossCombat.IsEnraged(npc.life, npc.lifeMax);
        int state = (int)npc.ai[0];
        float timer = npc.ai[1] + 1f;
        float shotTimer = npc.ai[2];
        bool minionsSpawned = npc.ai[3] > 0.5f;

        Vector2 look = player.Center - npc.Center;
        if (look.LengthSquared() > 1f) npc.rotation = look.ToRotation();

        if (BossCombat.ShouldSpawnMinions(enraged, minionsSpawned))
        {
            minionsSpawned = true;
            if (Main.netMode != NetmodeID.MultiplayerClient) SpawnEnrageMinions();
        }

        switch (state)
        {
            case BossCombat.HoverState:
                Hover(npc, player, enraged, timer);
                shotTimer++;
                if (shotTimer >= BossCombat.ShotInterval(enraged))
                {
                    shotTimer = 0f;
                    if (Main.netMode != NetmodeID.MultiplayerClient) FireVolley(npc, player, enraged);
                }
                break;
            case BossCombat.WindupState:
                npc.velocity *= 0.86f;
                if (!Main.dedServ && Main.rand.NextBool(4))
                {
                    Dust.NewDust(npc.position, npc.width, npc.height, DustID.RedTorch, 0f, 0f, 100, default, 1.1f);
                }
                break;
            case BossCombat.ChargeState:
                if (!Main.dedServ && Main.rand.NextBool(2))
                {
                    Dust.NewDust(npc.position, npc.width, npc.height, DustID.Blood, 0f, 0f, 100, default, 1.2f);
                }
                break;
            default:
                npc.velocity *= 0.94f;
                break;
        }

        int next = BossCombat.NextState(state, (int)timer, enraged);
        if (next != state)
        {
            state = next;
            timer = 0f;
            if (state == BossCombat.ChargeState)
            {
                float chargeSpeed = enraged ? ChargeSpeedEnraged : ChargeSpeedNormal;
                var direction = BossCombat.Aim(
                    player.Center.X - npc.Center.X,
                    player.Center.Y - npc.Center.Y,
                    chargeSpeed);
                npc.velocity = new Vector2(direction.X, direction.Y);
            }
            else if (state == BossCombat.RecoverState)
            {
                npc.velocity *= 0.3f;
            }
            else if (state == BossCombat.HoverState)
            {
                shotTimer = 0f;
            }
        }

        float maxSpeed = MathF.Max(
            enraged ? ChargeSpeedEnraged : ChargeSpeedNormal,
            enraged ? HoverSpeedEnraged : HoverSpeedNormal) + 1f;
        float speed = npc.velocity.Length();
        if (speed > maxSpeed) npc.velocity *= maxSpeed / speed;

        npc.position.X = MathHelper.Clamp(npc.position.X, 32f, Main.maxTilesX * 16f - npc.width - 32f);
        npc.position.Y = MathHelper.Clamp(npc.position.Y, 32f, Main.maxTilesY * 16f - npc.height - 32f);

        npc.ai[0] = state;
        npc.ai[1] = timer;
        npc.ai[2] = shotTimer;
        npc.ai[3] = minionsSpawned ? 1f : 0f;
    }

    void Hover(NPC npc, Player player, bool enraged, float timer)
    {
        float phase = (timer + npc.whoAmI * 37f) * 0.018f;
        Vector2 target = player.Center + new Vector2(MathF.Sin(phase) * HoverSway, -HoverHeight);
        Vector2 desired = (target - npc.Center) * 0.045f;
        float maxSpeed = enraged ? HoverSpeedEnraged : HoverSpeedNormal;
        if (desired.Length() > maxSpeed) desired = Vector2.Normalize(desired) * maxSpeed;
        npc.velocity = Vector2.Lerp(npc.velocity, desired, 0.08f);
    }

    void SpawnEnrageMinions()
    {
        int type = ModContent.NPCType<Eyeling>();
        for (int i = 0; i < EnrageMinionCount; i++)
        {
            float angle = 2f * MathF.PI * i / EnrageMinionCount;
            Vector2 offset = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * 110f;
            var velocity = BossCombat.Aim(offset.X, offset.Y, 4f);
            int index = NPC.NewNPC(
                NPC.GetSource_FromAI(),
                (int)(NPC.Center.X + offset.X),
                (int)(NPC.Center.Y + offset.Y),
                type);
            if (index < Main.maxNPCs)
            {
                Main.npc[index].velocity = new Vector2(velocity.X, velocity.Y);
            }
        }
    }

    protected static void Shoot(NPC npc, Vector2 origin, Vector2 velocity, int type, int damage, float ai0 = 0f)
    {
        Projectile.NewProjectile(npc.GetSource_FromAI(), origin, velocity, type, damage, 1f, Main.myPlayer, ai0);
    }
}
