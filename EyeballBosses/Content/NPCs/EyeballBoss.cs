using System;
using EyeballBosses.Common;
using EyeballBosses.Content.Config;
using EyeballBosses.Content.Projectiles;
using EyeballBosses.Content.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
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
    protected abstract int BagType { get; }
    protected abstract int TrophyType { get; }
    protected abstract int RelicType { get; }
    protected abstract int MaskType { get; }
    protected abstract ref bool DownedFlag { get; }
    protected abstract IItemDropRule[] CoreDrops();
    protected virtual bool CanBlink => false;
    protected abstract void ConfigureStats();
    protected abstract void FireVolley(NPC npc, Player player, bool enraged);

    public override void SetStaticDefaults()
    {
        // Without this the boss cannot be summoned by an item in multiplayer.
        NPCID.Sets.MPAllowedEnemies[Type] = true;
        NPCID.Sets.BossBestiaryPriority.Add(Type);
        NPCID.Sets.NPCBestiaryDrawOffset[Type] = new NPCID.Sets.NPCBestiaryDrawModifiers { Velocity = 1f };
    }

    public override void SetDefaults()
    {
        NPC.aiStyle = -1;
        NPC.npcSlots = 10f;
        NPC.boss = true;
        NPC.noGravity = true;
        NPC.noTileCollide = true;
        NPC.knockBackResist = 0f;
        NPC.HitSound = SoundID.NPCHit1;
        NPC.DeathSound = SoundID.NPCDeath1;
        ConfigureStats();
        NPC.SpawnWithHigherTime(30);
    }

    /// <summary>Spawns a boss on a player from a summon item, asking the server to when called on a client.</summary>
    public static void Summon(Player player, int bossType)
    {
        if (player.whoAmI != Main.myPlayer)
            return;
        if (Main.netMode != NetmodeID.MultiplayerClient)
            NPC.SpawnOnPlayer(player.whoAmI, bossType);
        else
            NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: bossType);
    }

    public override void ModifyNPCLoot(NPCLoot npcLoot)
    {
        npcLoot.Add(ItemDropRule.Common(TrophyType, LootRules.TrophyDropDenominator));

        var notExpert = new LeadingConditionRule(new Conditions.NotExpert());
        notExpert.OnSuccess(ItemDropRule.Common(MaskType, LootRules.MaskDropDenominator));
        foreach (IItemDropRule rule in CoreDrops())
            notExpert.OnSuccess(rule);
        npcLoot.Add(notExpert);

        npcLoot.Add(ItemDropRule.BossBag(BagType));
        npcLoot.Add(ItemDropRule.MasterModeCommonDrop(RelicType));
    }

    public override bool PreKill()
    {
        static bool Blocked(Vector2 center) => Collision.SolidCollision(center - new Vector2(10f), 20, 20);

        if (!Blocked(NPC.Center))
            return true;

        Player closest = null;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < Main.maxPlayers; i++)
        {
            Player player = Main.player[i];
            if (!NPC.playerInteraction[i] || !player.active || player.dead || player.ghost) continue;
            if (Blocked(player.Center)) continue;
            float distance = Vector2.DistanceSquared(player.Center, NPC.Center);
            if (distance >= bestDistance) continue;
            bestDistance = distance;
            closest = player;
        }
        // Both the loot table and the boss potion roll use the NPC position.
        if (closest != null)
        {
            NPC.Center = closest.Center;
            return true;
        }

        // A lingering attack can finish the fight after the last player dies.
        Vector2 drop = NPC.Center;
        while (drop.Y > 16f)
        {
            drop.Y -= 16f;
            if (Blocked(drop)) continue;
            NPC.Center = drop;
            break;
        }
        return true;
    }

    public override void OnKill()
    {
        int eyeBolt = ModContent.ProjectileType<EyeBolt>();
        foreach (Projectile projectile in Main.ActiveProjectiles)
        {
            if (projectile.type == eyeBolt && projectile.ai[1] == NPC.whoAmI + 1)
                projectile.Kill();
        }
        NPC.SetEventFlagCleared(ref DownedFlag, -1);
    }

    public override void OnSpawn(IEntitySource source)
    {
        if (Main.netMode != NetmodeID.MultiplayerClient)
        {
            EyeballConfig config = ModContent.GetInstance<EyeballConfig>();
            float health = config?.BossHealthMultiplier ?? ConfigRules.DefaultHealthMultiplier;
            float damage = config?.BossDamageMultiplier ?? ConfigRules.DefaultDamageMultiplier;
            NPC.lifeMax = ConfigRules.ScaleLife(NPC.lifeMax, health);
            NPC.life = NPC.lifeMax;
            NPC.damage = ConfigRules.ScaleDamage(NPC.damage, damage);
        }
        Announce("Spawn");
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
        int target = FindTarget(npc, BossCombat.MaxTargetDistance);
        if (target < 0)
        {
            npc.velocity.Y -= 0.35f;
            npc.EncourageDespawn(10);
            return;
        }
        npc.target = target;
        Player player = Main.player[target];

        bool enraged = BossCombat.IsEnraged(npc.life, npc.lifeMax, EnrageThreshold());
        int state = (int)npc.ai[0];
        float timer = npc.ai[1] + 1f;
        float shotTimer = npc.ai[2];
        int flags = (int)npc.ai[3];
        bool minionsSpawned = (flags & 1) != 0;
        bool blinked = (flags & 2) != 0;

        Vector2 look = player.Center - npc.Center;
        if (look.LengthSquared() > 1f) npc.rotation = look.ToRotation();

        if (BossCombat.ShouldSpawnMinions(enraged, minionsSpawned))
        {
            minionsSpawned = true;
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                SpawnEnrageMinions();
                Announce("Enrage");
            }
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
            case BossCombat.BlinkState:
                npc.velocity *= 0.8f;
                break;
            default:
                npc.velocity *= 0.94f;
                break;
        }

        int next = BossCombat.NextState(state, (int)timer, enraged);
        if (state == BossCombat.RecoverState && next == BossCombat.HoverState
            && BossCombat.ShouldBlink(enraged, blinked, CanBlink))
        {
            next = BossCombat.BlinkState;
        }
        if (next != state)
        {
            if (state == BossCombat.BlinkState)
            {
                BlinkTo(npc, player);
                blinked = true;
            }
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
        npc.ai[3] = (minionsSpawned ? 1f : 0f) + (blinked ? 2f : 0f);
    }

    /// <summary>Index of the nearest living player within maxDistance, or -1 when none is in range.</summary>
    public static int FindTarget(NPC npc, float maxDistance)
    {
        int best = -1;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < Main.maxPlayers; i++)
        {
            Player candidate = Main.player[i];
            float distance = Vector2.Distance(candidate.Center, npc.Center);
            if (!BossCombat.IsTargetValid(candidate.active, candidate.dead, distance, maxDistance)) continue;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }
        return best;
    }

    static int EnrageThreshold()
    {
        EyeballConfig config = ModContent.GetInstance<EyeballConfig>();
        return ConfigRules.ClampEnragePercent(config?.EnrageThresholdPercent ?? ConfigRules.DefaultEnragePercent);
    }

    void Announce(string suffix)
    {
        EyeballConfig config = ModContent.GetInstance<EyeballConfig>();
        if (!(config?.EnableAnnouncements ?? true)) return;
        if (Main.netMode == NetmodeID.MultiplayerClient) return;
        string key = this.GetLocalizationKey(suffix);
        var color = new Color(230, 90, 90);
        if (Main.netMode == NetmodeID.Server)
            ChatHelper.BroadcastChatMessage(NetworkText.FromKey(key), color);
        else
            Main.NewText(Language.GetTextValue(key), color);
    }

    void BlinkTo(NPC npc, Player player)
    {
        var point = BossCombat.BlinkPoint(player.Center.X, player.Center.Y, player.direction);
        npc.position = new Vector2(point.X - npc.width / 2f, point.Y - npc.height / 2f);
        npc.velocity = Vector2.Zero;
        npc.netUpdate = true;
        if (!Main.dedServ)
        {
            for (int i = 0; i < 24; i++)
            {
                Dust.NewDust(npc.position, npc.width, npc.height, DustID.PurpleTorch, 0f, 0f, 100, default, 1.4f);
            }
            SoundEngine.PlaySound(SoundID.Item8, npc.Center);
        }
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
        // Reserve zero for unowned bolts. ai[0] controls homing.
        Projectile.NewProjectile(npc.GetSource_FromAI(), origin, velocity, type, damage, 1f, Main.myPlayer, ai0, npc.whoAmI + 1);
    }
}
