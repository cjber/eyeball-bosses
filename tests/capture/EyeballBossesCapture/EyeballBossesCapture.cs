using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;

namespace EyeballBossesCapture;

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. It stages the scenes in a fresh world,
/// drives the real game and saves the backbuffer as PNGs. It only runs when EYEBALL_BOSSES_CAPTURE=1
/// is set and is never part of the Eyeball Bosses package.
/// </summary>
public class EyeballBossesCapture : ModSystem
{
    const string Prefix = "EYEBALL_BOSSES_CAPTURE";
    const string CapturePlayerName = "Capture";

    static readonly string[] ShotFiles =
    {
        "watchful-eye.png",
        "eye-tyrant.png",
        "treasure-bags.png",
        "wall-gaze-pet.png",
        "eye-tyrant-night.png",
        "summoner.png",
        "trophies-and-relics.png",
    };

    // Share of the frame height above the ground line, which leaves only a few daylit tiles below it.
    const float GroundLine = 0.86f;
    const int ShotTimeout = 1500;
    const int BagLootTypes = 9;

    internal static bool Firing;
    internal static Vector2 AimPoint;

    bool active;
    bool done;
    string captureDir = "";
    int shotIndex = -1;
    bool night;
    bool campBuilt;
    int savedCount;
    int timer;
    bool waitingForSave;
    int baseX;
    int groundY;
    Vector2 cameraFocus;
    float zoom = 2f;
    double timeOfDay;
    NPC boss;
    int enragedAt;
    /// <summary>Why the current shot is not ready yet, reported if it times out.</summary>
    string why = "";
    int unclear;
    Mod eyeballBosses;

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("EYEBALL_BOSSES_CAPTURE") == "1";
        if (!active)
            return;
        captureDir = Environment.GetEnvironmentVariable("EYEBALL_BOSSES_CAPTURE_DIR");
        if (string.IsNullOrEmpty(captureDir))
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), "docs", "screenshots");
        Directory.CreateDirectory(captureDir);
        Main.OnPostDraw += OnPostDraw;
    }

    public override void Unload()
    {
        if (active)
            Main.OnPostDraw -= OnPostDraw;
    }

    public override void PostSetupContent()
    {
        if (!active || Main.dedServ)
            return;
        string players = Main.PlayerPath;
        if (string.IsNullOrEmpty(players))
            players = Path.Combine(Main.SavePath, "Players");
        string path = Path.Combine(players, CapturePlayerName + ".plr");
        if (File.Exists(path))
            return;
        Directory.CreateDirectory(players);
        var player = new Player { name = CapturePlayerName, difficulty = 0, statLifeMax = 400, statLife = 400, statManaMax = 200, statMana = 200 };
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    public override void OnWorldLoad()
    {
        if (!active || Main.dedServ)
            return;
        eyeballBosses = ModLoader.GetMod("EyeballBosses");
        FindForestSite();
        Mod.Logger.Info($"{Prefix} base=({baseX},{groundY})");
    }

    bool Staging => active && !done && !Main.dedServ && !Main.gameMenu && shotIndex >= 0;

    public override void ModifyScreenPosition()
    {
        // The game zooms about the screen centre, so the unzoomed view is centred on the focus.
        if (Staging)
            Main.screenPosition = (cameraFocus - new Vector2(Main.screenWidth, Main.screenHeight) / 2f).Floor();
    }

    public override void ModifyTransformMatrix(ref SpriteViewMatrix transform)
    {
        if (Staging)
            transform.Zoom = new Vector2(zoom);
    }

    public override void PostUpdateEverything()
    {
        if (!active || done || Main.dedServ || Main.gameMenu || waitingForSave)
            return;
        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return;
        if (shotIndex < 0)
        {
            StartShot(savedCount);
            return;
        }
        Ambient(player);
        NightLights(player);
        timer++;
        bool ready = shotIndex switch
        {
            0 => WatchfulEyeReady(player),
            1 => EyeTyrantReady(player),
            2 => LootReady(),
            3 => PetReady(player),
            4 => EnragedReady(player, 0.4f, 0, 40f, 240f, fight: true),
            5 => SummonerReady(player),
            _ => timer >= 90,
        };
        if (ready)
            waitingForSave = true;
        else if (timer > ShotTimeout)
        {
            // Keep the frame and the remaining shots for review, and fail the run at the end.
            Unclear($"{ShotFiles[shotIndex]} never reached a clean composition ({why})");
            waitingForSave = true;
        }
    }

    void StartShot(int index)
    {
        shotIndex = index;
        timer = 0;
        enragedAt = 0;
        why = "";
        Firing = false;
        boss = null;
        night = false;
        timeOfDay = 16200.0;
        Main.hideUI = true;
        Main.playerInventory = false;
        Player player = Main.LocalPlayer;
        for (int i = 0; i < player.inventory.Length; i++) player.inventory[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.armor.Length; i++) player.armor[i].SetDefaults(ItemID.None);
        player.selectedItem = 0;
        player.direction = 1;
        player.ClearBuff(eyeballBosses.Find<ModBuff>("WallGazeBuff").Type);
        ClearEntities();
        if (index > 2)
            ClearLootShelves();

        switch (index)
        {
            case 0:
                Wear(player, ItemID.GoldHelmet, ItemID.GoldChainmail, ItemID.GoldGreaves);
                player.inventory[0].SetDefaults(ModItem("TearStaff"));
                Frame(player, 2.4f, 60f);
                boss = SpawnBoss("WatchfulEye", 100, -190);
                break;
            case 1:
                timeOfDay = 49000.0;
                Wear(player, ItemID.HallowedHeadgear, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
                player.inventory[0].SetDefaults(ModItem("IrisStaff"));
                Frame(player, 1.9f, 60f);
                boss = SpawnBoss("EyeTyrant", 120, -220);
                break;
            case 2:
                night = true;
                timeOfDay = 2500.0;
                Wear(player, ItemID.GoldHelmet, ItemID.GoldChainmail, ItemID.GoldGreaves);
                Frame(player, 3f, 130f, 0.9f);
                LightCamp();
                BuildLootShelves();
                break;
            case 3:
                timeOfDay = 50800.0;
                Wear(player, ItemID.MoltenHelmet, ItemID.MoltenBreastplate, ItemID.MoltenGreaves);
                Frame(player, 3.4f, 20f);
                NPC.NewNPC(new EntitySource_Misc("capture"), (int)player.Center.X + 90, groundY * 16 - 20, NPCID.BlueSlime);
                break;
            case 4:
                StageTyrantNight(player);
                break;
            case 5:
                StageSummoner(player);
                break;
            default:
                BuildTrophyRoom();
                Wear(player, ItemID.None, ItemID.GoldChainmail, ItemID.GoldGreaves);
                player.armor[10].SetDefaults(ModItem("WatchfulEyeMask"));
                Frame(player, 3f, 0f);
                break;
        }
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[index]}");
    }

    /// <summary>Lead: the enraged Eye Tyrant and its Eyelings over a campfire under a full moon.</summary>
    void StageTyrantNight(Player player)
    {
        night = true;
        timeOfDay = 2500.0;
        Wear(player, ItemID.SilverHelmet, ItemID.SilverChainmail, ItemID.SilverGreaves);
        player.inventory[0].SetDefaults(ModItem("IrisStaff"));
        Frame(player, 2.6f, 110f, 0.9f);
        LightCamp();
        boss = SpawnBoss("EyeTyrant", 120, -220);
    }

    /// <summary>The summoner path at dusk: three Eyeling Familiars and an Iris Sentry fight the Eye Tyrant, which is Gazed.</summary>
    void StageSummoner(Player player)
    {
        timeOfDay = 50800.0;
        Wear(player, ItemID.HallowedHeadgear, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
        player.inventory[0].SetDefaults(ModItem("EyelingStaff"));
        player.inventory[1].SetDefaults(ModItem("IrisSentryStaff"));
        // Two accessories that each add a minion slot, so all three familiars stay.
        player.armor[3].SetDefaults(ItemID.PygmyNecklace);
        player.armor[4].SetDefaults(ItemID.PapyrusScarab);
        Frame(player, 2.1f, 70f);
        boss = SpawnBoss("EyeTyrant", 150, -200);
        familiarsMade = false;
    }

    bool familiarsMade;

    /// <summary>Waits for the familiars to be at the boss, the sentry to be firing and bolts to be in flight.</summary>
    bool SummonerReady(Player player)
    {
        int familiarType = eyeballBosses.Find<ModProjectile>("EyelingFamiliar").Type;
        int sentryType = eyeballBosses.Find<ModProjectile>("IrisSentry").Type;
        int boltType = eyeballBosses.Find<ModProjectile>("IrisSentryBolt").Type;
        player.AddBuff(eyeballBosses.Find<ModBuff>("EyelingFamiliarBuff").Type, 3600);
        boss.AddBuff(eyeballBosses.Find<ModBuff>("GazedBuff").Type, 3600);
        boss.life = boss.lifeMax;
        if (!familiarsMade)
        {
            familiarsMade = true;
            var source = new EntitySource_Misc("capture");
            for (int i = 0; i < 3; i++)
                Projectile.NewProjectile(source, player.Center + new Vector2(-30 + i * 30, -70f), Vector2.Zero, familiarType, 40, 2f, player.whoAmI);
            Projectile.NewProjectile(source, player.Center + new Vector2(-70f, -34f), Vector2.Zero, sentryType, 80, 3f, player.whoAmI);
        }
        int near = 0, bolts = 0;
        foreach (Projectile shot in Main.projectile)
        {
            if (!shot.active || shot.owner != player.whoAmI || !InFrame(shot.Center, 0f))
                continue;
            if (shot.type == familiarType && Vector2.Distance(shot.Center, boss.Center) < 280f && Vector2.Distance(shot.Center, boss.Center) > 60f)
                near++;
            else if (shot.type == boltType && Vector2.Distance(shot.Center, boss.Center) > 60f && Vector2.Distance(shot.Center, player.Center) > 40f)
                bolts++;
        }
        why = $"summoner: familiars near boss={near} bolts={bolts}";
        if (timer % 60 == 0)
        {
            int familiars = 0, sentries = 0;
            foreach (Projectile shot in Main.projectile)
            {
                if (shot.active && shot.type == familiarType) familiars++;
                if (shot.active && shot.type == sentryType) sentries++;
            }
            Mod.Logger.Info($"{Prefix} t{timer} familiars={familiars} sentries={sentries} bolts={bolts} boss={boss.Center} life={boss.life} player={player.Center} chase={boss.CanBeChasedBy()}");
        }
        return timer >= 120 && near >= 2 && bolts >= 1 && BossComposed(player, 90f, 230f, 90f);
    }

    /// <summary>Two wooden shelves beside the camp, so the loot stands in a stack instead of a line.</summary>
    void BuildLootShelves()
    {
        if (shelvesBuilt)
            return;
        shelvesBuilt = true;
        for (int x = baseX + 4; x <= baseX + 11; x++)
            WorldGen.PlaceTile(x, groundY - 4, TileID.Platforms, mute: true, forced: true);
        for (int x = baseX + 7; x <= baseX + 12; x++)
            WorldGen.PlaceTile(x, groundY - 8, TileID.Platforms, mute: true, forced: true);
        WorldGen.RangeFrame(baseX, groundY - 10, baseX + 16, groundY);
    }

    bool shelvesBuilt;

    /// <summary>Removes the loot shelves so later shots have an open sky and sentries a clear line of sight.</summary>
    void ClearLootShelves()
    {
        if (!shelvesBuilt)
            return;
        shelvesBuilt = false;
        for (int x = baseX + 4; x <= baseX + 12; x++)
            for (int y = groundY - 8; y <= groundY - 4; y += 4)
                WorldGen.KillTile(x, y, noItem: true);
        WorldGen.RangeFrame(baseX, groundY - 10, baseX + 16, groundY);
    }

    /// <summary>A campfire and a few ground torches beside the player, placed once per run.</summary>
    void LightCamp()
    {
        if (campBuilt)
            return;
        campBuilt = true;
        // Keep the sky behind the boss clear: no trunk or canopy through its outline.
        for (int x = baseX - 4; x <= baseX + 34; x++)
        {
            for (int y = groundY - 45; y < groundY - 1; y++)
            {
                Tile tile = Framing.GetTileSafely(x, y);
                if (tile.HasTile && (tile.TileType == TileID.Trees || tile.TileType == TileID.LeafBlock))
                    WorldGen.KillTile(x, y, noItem: true);
            }
        }
        for (int x = baseX - 8; x <= baseX - 4; x++)
        {
            for (int y = groundY - 3; y < groundY; y++)
                WorldGen.KillTile(x, y, noItem: true);
        }
        Place(TileID.Campfire, -7, groundY - 1);
        foreach (int offset in new[] { -12, -2, 9, 14 })
            Place(TileID.Torches, offset, groundY - 1);
    }

    /// <summary>At night the bosses, their servants and the bolts glow, so they read against the dark sky.</summary>
    void NightLights(Player player)
    {
        if (!night)
            return;
        if (boss != null && boss.active)
            Lighting.AddLight(boss.Center, 1.1f, 0.9f, 1.1f);
        foreach (NPC npc in Main.npc)
        {
            if (npc.active && npc.ModNPC?.Mod == eyeballBosses && npc != boss)
                Lighting.AddLight(npc.Center, 0.9f, 0.55f, 0.55f);
        }
        foreach (Projectile shot in Main.projectile)
        {
            if (shot.active && shot.ModProjectile?.Mod == eyeballBosses)
                Lighting.AddLight(shot.Center, 0.8f, 0.45f, 0.5f);
        }
        Lighting.AddLight(player.Center, 0.5f, 0.45f, 0.35f);
        foreach (Item item in Main.item)
        {
            if (item.active && item.ModItem?.Mod == eyeballBosses)
                Lighting.AddLight(item.Center, 0.55f, 0.5f, 0.5f);
        }
        // Bright moonlight: a cool wash over the view, so trees and sky read instead of sinking to black.
        int left = (int)(cameraFocus.X / 16f) - 24;
        int top = groundY - 30;
        for (int x = left; x <= left + 48; x += 2)
        {
            for (int y = top; y <= groundY - 1; y += 2)
                Lighting.AddLight(x, y, 0.6f, 0.68f, 0.95f);
        }
    }

    /// <summary>Stands the player on the site and frames the shot so the ground sits low in the picture.</summary>
    void Frame(Player player, float shotZoom, float focusOffsetX, float groundLine = GroundLine)
    {
        zoom = shotZoom;
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.velocity = Vector2.Zero;
        player.fallStart = player.fallStart2 = (int)(player.position.Y / 16f);
        cameraFocus = new Vector2(player.Center.X + focusOffsetX, groundY * 16f - (groundLine - 0.5f) * Main.screenHeight / zoom);
    }

    void Ambient(Player player)
    {
        if (night)
        {
            // Felling the trees behind the boss leaves gore and drops; keep them out of the sky.
            foreach (Gore gore in Main.gore)
                gore.active = false;
            if (shotIndex != 2)
            {
                foreach (Item item in Main.item)
                    item.active = false;
            }
        }
        Main.dayTime = !night;
        Main.time = timeOfDay;
        Main.moonPhase = 0;
        Main.moonType = 0;
        Main.bloodMoon = false;
        Main.eclipse = false;
        if (Main.raining)
            Main.StopRain();
        player.statLife = player.statLifeMax2;
        player.statMana = player.statManaMax2;
        player.immune = true;
        player.immuneNoBlink = true;
        player.immuneTime = 2;
    }

    bool WatchfulEyeReady(Player player)
    {
        boss.life = boss.lifeMax;
        Firing = true;
        AimPoint = boss.Center;
        return timer >= 60 && BossComposed(player, 80f, 150f) && ShotsClear(player, "EyeBolt", 3, 60f) && ShotsClear(player, "TearBolt", 1, 60f);
    }

    bool EyeTyrantReady(Player player) => EnragedReady(player, 0.4f, 2, 40f, 200f);

    /// <summary>Waits for a boss that just enraged, with its Eyelings and a volley of bolts in frame.</summary>
    bool EnragedReady(Player player, float lifeFraction, int servants, float minOffset, float maxOffset, bool fight = false)
    {
        int eyeling = eyeballBosses.Find<ModNPC>("Eyeling").Type;
        Firing = true;
        AimPoint = boss.Center;
        if (enragedAt == 0)
        {
            boss.life = boss.lifeMax;
            // Enrage at the start of a hover, with the next volley due as the Eyelings burst out.
            if (timer < 60 || boss.ai[0] != 0f || boss.ai[1] > 90f || !BossComposed(player, minOffset, maxOffset, fight ? 10f : 80f))
            {
                why = $"waiting to enrage ai0={boss.ai[0]} ai1={boss.ai[1]} dx={boss.Center.X - player.Center.X} dy={player.Bottom.Y - boss.Bottom.Y}";
                return false;
            }
            enragedAt = timer;
            boss.ai[2] = 50f;
        }
        else if (timer - enragedAt > 100)
        {
            enragedAt = 0;
            boss.ai[3] = 0f;
            foreach (NPC npc in Main.npc)
            {
                if (npc.type == eyeling)
                    npc.active = false;
            }
            return false;
        }
        boss.life = (int)(boss.lifeMax * lifeFraction);
        int shown = 0;
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.type != eyeling)
                continue;
            npc.life = npc.lifeMax;
            if (Vector2.Distance(npc.Center, player.Center) < (fight ? 30f : 44f) || (!fight && Vector2.Distance(npc.Center, boss.Center) < 70f))
            {
                why = "eyeling too close";
                return false;
            }
            if (InFrame(npc.Center, 16f))
                shown++;
        }
        if (fight)
        {
            bool composed = BossComposed(player, minOffset, maxOffset, 10f);
            why = $"enraged: eyelings in frame={shown} composed={composed}";
            return shown >= servants && composed && FightOn(player);
        }
        return shown >= servants && BossComposed(player, minOffset, maxOffset, 80f) && ShotsClear(player, "EyeBolt", 4, 60f);
    }

    /// <summary>True mid-fight: boss bolts crossing the gap towards the player while the player's own shots fly at the boss.</summary>
    bool FightOn(Player player)
    {
        int incoming = 0, outgoing = 0;
        foreach (Projectile shot in Main.projectile)
        {
            if (!shot.active || !InFrame(shot.Center, 0f))
                continue;
            if (shot.hostile && shot.Center.X > player.Center.X + 30f && shot.Center.X < boss.Center.X - 30f)
                incoming++;
            else if (shot.friendly && shot.owner == player.whoAmI)
                outgoing++;
        }
        why = $"fight: incoming={incoming} outgoing={outgoing}";
        return incoming >= 2 && outgoing >= 1;
    }

    /// <summary>True when the boss hovers to the right of the player, clear of the frame edge.</summary>
    bool BossComposed(Player player, float minOffset, float maxOffset, float minAbove = 80f)
    {
        float offset = boss.Center.X - player.Center.X;
        return offset >= minOffset && offset <= maxOffset && InFrame(boss.Center, boss.height * 0.62f)
            && player.Bottom.Y - boss.Bottom.Y > minAbove;
    }

    /// <summary>True when enough projectiles of one kind are in frame and none covers the boss or the player.</summary>
    bool ShotsClear(Player player, string name, int wanted, float bossRadius)
    {
        int type = eyeballBosses.Find<ModProjectile>(name).Type;
        int shown = 0;
        foreach (Projectile shot in Main.projectile)
        {
            if (!shot.active || shot.type != type || !InFrame(shot.Center, 0f))
                continue;
            if (Vector2.Distance(shot.Center, boss.Center) < bossRadius || Vector2.Distance(shot.Center, player.Center) < 32f)
                return false;
            shown++;
        }
        return shown >= wanted;
    }

    bool InFrame(Vector2 point, float margin)
    {
        Vector2 offset = point - cameraFocus;
        return Math.Abs(offset.X) <= Main.screenWidth / 2f / zoom - margin && Math.Abs(offset.Y) <= Main.screenHeight / 2f / zoom - margin;
    }

    bool LootReady()
    {
        if (timer == 5)
            LayOutLoot();
        foreach (Item item in Main.item)
        {
            if (item.active)
                item.noGrabDelay = 60;
        }
        if (timer >= 5 && timer <= 8 || timer == 20 || timer == 60 || timer == 140)
        {
            int shown = 0;
            foreach (Item item in Main.item)
                if (item.active && item.ModItem?.Mod == eyeballBosses)
                    shown++;
            Mod.Logger.Info($"{Prefix} t{timer} any active items: {Array.FindAll(Main.item, i => i.active).Length}");
            Mod.Logger.Info($"{Prefix} t{timer} loot items on the ground: {shown}, player at {Main.LocalPlayer.Center}, baseX {baseX} groundY {groundY}");
        }
        return timer >= 150;
    }

    /// <summary>Opens real bags until every mod item has dropped, then spreads one of each beside the two bags.</summary>
    void LayOutLoot()
    {
        Player player = Main.LocalPlayer;
        int[] bags = { ModItem("WatchfulEyeBag"), ModItem("EyeTyrantBag") };
        var kept = new List<Item>();
        foreach (int bag in bags)
            kept.Add(Main.item[Item.NewItem(new EntitySource_Misc("capture"), player.Center, bag)]);
        for (int i = 0; i < 400 && kept.Count < bags.Length + BagLootTypes; i++)
        {
            Main.ItemDropSolver.TryDropping(new DropAttemptInfo { player = player, IsExpertMode = true, rng = Main.rand, item = bags[i % 2] });
            foreach (Item item in Main.item)
            {
                if (!item.active || kept.Contains(item))
                    continue;
                if (item.ModItem?.Mod == eyeballBosses && !kept.Exists(other => other.type == item.type))
                    kept.Add(item);
                else
                    item.active = false;
            }
        }
        if (kept.Count < bags.Length + BagLootTypes)
            Unclear($"the bags dropped {kept.Count - bags.Length} of {BagLootTypes} mod items");
        // Bags on the ground beside the player, six items on the lower shelf and three on the upper one.
        float groundTop = groundY * 16f;
        float lowerTop = (groundY - 4) * 16f;
        float upperTop = (groundY - 8) * 16f;
        float left = baseX * 16f + 8f;
        for (int i = 0; i < kept.Count; i++)
        {
            float x;
            float top;
            if (i < bags.Length)
            {
                x = left + 56f + i * 44f;
                top = groundTop;
            }
            else if (i < bags.Length + 5)
            {
                x = left + 72f + (i - bags.Length) * 22f;
                top = lowerTop;
            }
            else
            {
                x = left + 126f + (i - bags.Length - 5) * 24f;
                top = upperTop;
            }
            kept[i].Bottom = new Vector2(x, top);
            kept[i].velocity = Vector2.Zero;
        }
        Mod.Logger.Info($"{Prefix} laid out {kept.Count} items, active {kept.FindAll(k => k.active).Count}, first at {kept[0].position} type {kept[0].type}");
    }

    bool PetReady(Player player)
    {
        player.AddBuff(eyeballBosses.Find<ModBuff>("WallGazeBuff").Type, 3600);
        bool petOut = player.ownedProjectileCounts[eyeballBosses.Find<ModProjectile>("WallGazePet").Type] > 0;
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.type != NPCID.BlueSlime)
                continue;
            // Hold the slime where it stands, so it cannot hop into the player.
            npc.Center = new Vector2(player.Center.X + 90f, npc.Center.Y);
            npc.ai[0] = -200f;
            return petOut && timer >= 150 && npc.velocity.Y == 0f;
        }
        return false;
    }

    void BuildTrophyRoom()
    {
        const int halfWidth = 24;
        const int height = 12;
        int ceiling = groundY - height;
        for (int x = baseX - halfWidth; x <= baseX + halfWidth; x++)
        {
            for (int y = ceiling - 8; y <= groundY + 8; y++)
            {
                Tile tile = Main.tile[x, y];
                bool solid = y <= ceiling || y >= groundY;
                tile.ClearEverything();
                tile.WallType = WallID.Wood;
                if (solid)
                {
                    tile.HasTile = true;
                    tile.TileType = y >= groundY ? TileID.GrayBrick : TileID.WoodBlock;
                }
            }
        }
        WorldGen.RangeFrame(baseX - halfWidth, ceiling - 8, baseX + halfWidth, groundY + 8);

        Place(eyeballBosses.Find<ModTile>("WatchfulEyeTrophyTile").Type, -6, groundY - 8);
        Place(eyeballBosses.Find<ModTile>("EyeTyrantTrophyTile").Type, 6, groundY - 8);
        Place(eyeballBosses.Find<ModTile>("WatchfulEyeRelicTile").Type, -6, groundY - 1);
        Place(eyeballBosses.Find<ModTile>("EyeTyrantRelicTile").Type, 6, groundY - 1);
        Place(TileID.Chandeliers, 0, ceiling + 1);
        foreach (int side in new[] { -1, 1 })
        {
            Place(TileID.Lamps, side * 10, groundY - 1);
            Place(TileID.Bookcases, side * 13, groundY - 1);
            Place(TileID.Torches, side * 3, groundY - 5);
            Place(TileID.Torches, side * 9, groundY - 8);
            Place(TileID.Torches, side * 13, groundY - 7);
            Place(TileID.Torches, side * 16, groundY - 5);
        }
    }

    void Place(int type, int offsetX, int y)
    {
        bool placed = type == TileID.Torches
            ? WorldGen.PlaceTile(baseX + offsetX, y, type, mute: true, forced: true)
            : WorldGen.PlaceObject(baseX + offsetX, y, type, mute: true);
        if (!placed)
            Unclear($"could not place tile {type} at offset {offsetX}");
    }

    void Unclear(string problem)
    {
        Mod.Logger.Error($"{Prefix} UNCLEAR {problem}");
        unclear++;
    }

    NPC SpawnBoss(string name, int dx, int dy)
    {
        Vector2 feet = Main.LocalPlayer.Bottom;
        int index = NPC.NewNPC(new EntitySource_Misc("capture"), (int)feet.X + dx, (int)feet.Y + dy, eyeballBosses.Find<ModNPC>(name).Type);
        return Main.npc[index];
    }

    int ModItem(string name) => eyeballBosses.Find<ModItem>(name).Type;

    static void Wear(Player player, int helmet, int body, int legs)
    {
        player.armor[0].SetDefaults(helmet);
        player.armor[1].SetDefaults(body);
        player.armor[2].SetDefaults(legs);
    }

    static void ClearEntities()
    {
        foreach (NPC npc in Main.npc) npc.active = false;
        foreach (Item item in Main.item) item.active = false;
        foreach (Projectile projectile in Main.projectile) projectile.active = false;
        foreach (Gore gore in Main.gore) gore.active = false;
        foreach (Dust dust in Main.dust) dust.active = false;
    }

    /// <summary>Picks the flattest stretch of natural, wooded grassland near spawn.</summary>
    void FindForestSite()
    {
        const int reach = 26;
        const int core = 14;
        int left = Math.Max(200, Main.spawnTileX - 800);
        int right = Math.Min(Main.maxTilesX - 200, Main.spawnTileX + 800);
        var surface = new int[right - left + 1];
        for (int x = left; x <= right; x++)
            surface[x - left] = GrassSurface(x);
        int best = int.MinValue;
        for (int x = left + reach; x <= right - reach; x++)
        {
            int trees = 0;
            int coreLow = int.MaxValue, coreHigh = 0, low = int.MaxValue, high = 0;
            bool grass = true;
            for (int dx = -reach; dx <= reach && grass; dx++)
            {
                int y = surface[x + dx - left];
                grass = y > 0;
                low = Math.Min(low, y);
                high = Math.Max(high, y);
                if (Math.Abs(dx) <= core)
                {
                    coreLow = Math.Min(coreLow, y);
                    coreHigh = Math.Max(coreHigh, y);
                }
                if (grass && Main.tile[x + dx, y - 1].HasTile && Main.tile[x + dx, y - 1].TileType == TileID.Trees)
                    trees++;
            }
            int score = trees * 2 - (coreHigh - coreLow) * 6 - (high - low);
            if (!grass || score <= best)
                continue;
            best = score;
            baseX = x;
            groundY = surface[x - left];
        }
        if (best == int.MinValue)
            Fail("no wooded grassland near spawn");
    }

    /// <summary>The y of open-air grass in a column, or 0 when the surface there is anything else.</summary>
    static int GrassSurface(int x)
    {
        for (int y = Main.spawnTileY - 60; y < Main.spawnTileY + 60; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.LiquidAmount > 0 || tile.WallType != WallID.None)
                return 0;
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                return tile.TileType == TileID.Grass ? y : 0;
        }
        return 0;
    }

    void OnPostDraw(GameTime gameTime)
    {
        if (!waitingForSave || done)
            return;
        string name = ShotFiles[shotIndex];
        try
        {
            SaveScreenshot(Path.Combine(captureDir, name));
        }
        catch (Exception exception)
        {
            Fail($"could not save {name}: {exception}");
            return;
        }
        Mod.Logger.Info($"{Prefix} SAVED {name}");
        waitingForSave = false;
        shotIndex = -1;
        if (++savedCount < ShotFiles.Length)
            return;
        if (unclear > 0)
        {
            Fail($"{unclear} shots need attention");
            return;
        }
        done = true;
        Mod.Logger.Info($"{Prefix} DONE");
        Main.instance.Exit();
    }

    void SaveScreenshot(string path)
    {
        GraphicsDevice graphics = Main.instance.GraphicsDevice;
        int width = graphics.PresentationParameters.BackBufferWidth;
        int height = graphics.PresentationParameters.BackBufferHeight;
        var data = new Color[width * height];
        graphics.GetBackBufferData(data);
        using var texture = new Texture2D(graphics, width, height);
        texture.SetData(data);
        using FileStream stream = File.Create(path);
        texture.SaveAsPng(stream, width, height);
    }

    void Fail(string message)
    {
        Mod.Logger.Error($"{Prefix} FAIL {message}");
        done = true;
        Main.instance.Exit();
    }
}

/// <summary>Holds down the use button with the cursor on the boss, as a player fighting it would.</summary>
public class CapturePlayer : ModPlayer
{
    public override void SetControls()
    {
        if (EyeballBossesCapture.Firing)
            Player.controlUseItem = true;
    }

    public override bool PreItemCheck()
    {
        if (EyeballBossesCapture.Firing)
        {
            Main.mouseX = (int)(EyeballBossesCapture.AimPoint.X - Main.screenPosition.X);
            Main.mouseY = (int)(EyeballBossesCapture.AimPoint.Y - Main.screenPosition.Y);
        }
        return true;
    }
}
