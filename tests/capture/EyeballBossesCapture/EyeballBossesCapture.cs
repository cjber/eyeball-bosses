using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;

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
        "trophies-and-relics.png",
        "wall-gaze-pet.png",
        "config.png",
    };

    bool active;
    bool done;
    string captureDir = "";
    int shotIndex = -1;
    int savedCount;
    int timer;
    bool waitingForSave;
    int configFrames;
    const int ConfigShot = 5;
    string pendingFile = "";
    int baseX;
    int groundY;
    Vector2 cameraFocus;
    bool hasCameraFocus;
    Vector2 playerSpot;
    bool pinPlayer;
    float zoom = 2f;
    Mod eyeballBosses;

    struct SavedTile
    {
        public bool HasTile;
        public ushort Type;
        public short FrameX;
        public short FrameY;
        public ushort Wall;
        public int WallFrameX;
        public int WallFrameY;
        public byte BlockType;
    }

    readonly Dictionary<(int X, int Y), SavedTile> snapshot = new();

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
        done = false;
        savedCount = 0;
        shotIndex = -1;
        timer = 0;
        waitingForSave = false;
        hasCameraFocus = false;
        eyeballBosses = ModLoader.GetMod("EyeballBosses");
        baseX = Main.spawnTileX;
        groundY = FindGroundY(baseX);
        TakeSnapshot();
        Mod.Logger.Info($"{Prefix} base=({baseX},{groundY})");
    }

    public override void ModifyScreenPosition()
    {
        if (!active || done || Main.dedServ || Main.gameMenu || !hasCameraFocus)
            return;
        // The game zooms about the screen centre, so the unzoomed view is centred on the focus.
        Main.screenPosition = cameraFocus - new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
    }

    public override void PostUpdateEverything()
    {
        if (!active || done || Main.dedServ || Main.gameMenu)
            return;
        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return;
        if (shotIndex < 0)
        {
            if (savedCount < ShotFiles.Length)
                StartShot(savedCount);
            return;
        }
        Ambient(player);
        timer++;
        switch (shotIndex)
        {
            case 0:
                UpdateWatchfulShot();
                break;
            case 1:
                UpdateTyrantShot();
                break;
            case 2:
                UpdateBagShot(player);
                break;
            case 3:
                if (timer >= 60) RequestSave();
                break;
            case 4:
                UpdatePetShot(player);
                break;
            default:
                if (timer >= 40) RequestSave();
                break;
        }
    }

    void UpdateWatchfulShot()
    {
        int bolt = eyeballBosses.Find<ModProjectile>("EyeBolt").Type;
        int bolts = 0;
        foreach (Projectile projectile in Main.projectile)
        {
            if (projectile.active && projectile.type == bolt)
                bolts++;
        }
        if (timer >= 60 && bolts >= 4)
        {
            if (timer >= 90) RequestSave();
            return;
        }
        if (timer > 1800)
            Fail("the Watchful Eye never fired a spread of bolts");
    }

    void UpdateTyrantShot()
    {
        int eyeling = eyeballBosses.Find<ModNPC>("Eyeling").Type;
        if (timer >= 60 && NPC.CountNPCS(eyeling) >= 2)
        {
            if (timer >= 120) RequestSave();
            return;
        }
        if (timer > 1800)
            Fail("the Eye Tyrant never enraged and spawned Eyelings");
    }

    void UpdateBagShot(Player player)
    {
        if (timer == 5)
        {
            foreach (string bag in new[] { "WatchfulEyeBag", "WatchfulEyeBag", "WatchfulEyeBag", "EyeTyrantBag", "EyeTyrantBag", "EyeTyrantBag" })
                OpenBag(player, eyeballBosses.Find<ModItem>(bag).Type);
        }
        foreach (Item item in Main.item)
        {
            if (item.active)
                item.noGrabDelay = 60;
        }
        if (timer >= 150) RequestSave();
    }

    void UpdatePetShot(Player player)
    {
        int petType = eyeballBosses.Find<ModProjectile>("WallGazePet").Type;
        int petBuff = eyeballBosses.Find<ModBuff>("WallGazeBuff").Type;
        player.AddBuff(petBuff, 3600);
        if (timer >= 150)
        {
            if (player.ownedProjectileCounts[petType] < 1)
                Fail("Wall's Gaze pet did not spawn");
            else
                RequestSave();
        }
    }

    static void OpenBag(Player player, int bagType)
    {
        DropAttemptInfo info = default;
        info.player = player;
        info.IsExpertMode = true;
        info.IsMasterMode = false;
        info.IsInSimulation = false;
        info.rng = Main.rand;
        info.item = bagType;
        Main.ItemDropSolver.TryDropping(info);
    }

    void RequestSave()
    {
        waitingForSave = true;
        pendingFile = ShotFiles[shotIndex];
    }

    void OnPostDraw(GameTime gameTime)
    {
        if (!active || done || Main.dedServ)
            return;
        // The game is paused while the config screen is open, so updates stop and drawing alone counts the frames.
        if (shotIndex == ConfigShot && !waitingForSave && ++configFrames >= 90)
            RequestSave();
        if (!waitingForSave)
            return;
        waitingForSave = false;
        try
        {
            SaveScreenshot(Path.Combine(captureDir, pendingFile));
        }
        catch (Exception exception)
        {
            Fail($"could not save {pendingFile}: {exception}");
            return;
        }
        Mod.Logger.Info($"{Prefix} SAVED {pendingFile}");
        savedCount++;
        shotIndex = -1;
        timer = 0;
        if (savedCount >= ShotFiles.Length)
        {
            done = true;
            Mod.Logger.Info($"{Prefix} DONE");
            Main.instance.Exit();
        }
    }

    void StartShot(int index)
    {
        shotIndex = index;
        timer = 0;
        configFrames = 0;
        waitingForSave = false;
        pinPlayer = true;
        zoom = 2f;
        IngameFancyUI.Close();
        RestoreSnapshot();
        KillAllEntities();
        Main.chatMonitor.Clear();
        InGameNotificationsTracker.Clear();
        Main.playerInventory = false;
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;

        Player player = Main.LocalPlayer;
        ClearPlayer(player);
        BuildPad(baseX - 30, baseX + 30);
        playerSpot = new Vector2(baseX * 16f, groundY * 16f - player.height);
        player.position = playerSpot;
        cameraFocus = playerSpot + new Vector2(player.width / 2f, -60f);

        switch (index)
        {
            case 0:
                zoom = 1.5f;
                cameraFocus += new Vector2(0f, -70f);
                SpawnBoss("WatchfulEye", 0, -150);
                break;
            case 1:
                zoom = 1.2f;
                cameraFocus += new Vector2(0f, -110f);
                SpawnBoss("EyeTyrant", 0, -240, 0.4f);
                break;
            case 2:
                cameraFocus += new Vector2(0f, -60f);
                break;
            case 3:
                StageTrophies(player);
                break;
            case 4:
                zoom = 3f;
                cameraFocus += new Vector2(0f, -30f);
                player.direction = 1;
                break;
            default:
                Main.mouseX = 5;
                Main.mouseY = Main.screenHeight - 5;
                PlayerInput.MouseX = Main.mouseX;
                PlayerInput.MouseY = Main.mouseY;
                OpenConfig();
                break;
        }
        hasCameraFocus = true;
        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[index]}");
    }

    void SpawnBoss(string name, int dx, int dy, float lifeFraction = 1f)
    {
        int type = eyeballBosses.Find<ModNPC>(name).Type;
        int index = NPC.NewNPC(new EntitySource_Misc("capture"), (int)(playerSpot.X + dx), (int)(playerSpot.Y + dy), type);
        NPC npc = Main.npc[index];
        npc.life = (int)(npc.lifeMax * lifeFraction);
    }

    void StageTrophies(Player player)
    {
        int left = baseX - 10;
        int right = baseX + 10;
        for (int x = left; x <= right; x++)
        {
            for (int y = groundY - 11; y < groundY; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.WallType = WallID.Wood;
                WorldGen.SquareWallFrame(x, y);
            }
        }
        foreach (int x in new[] { left + 1, baseX, right - 1 })
            WorldGen.PlaceTile(x, groundY - 10, TileID.Torches, mute: true, forced: true);

        PlaceTrophy("WatchfulEyeTrophyTile", baseX - 5, groundY - 7);
        PlaceTrophy("EyeTyrantTrophyTile", baseX + 5, groundY - 7);
        PlaceTrophy("WatchfulEyeRelicTile", baseX - 5, groundY - 1);
        PlaceTrophy("EyeTyrantRelicTile", baseX + 5, groundY - 1);
        player.armor[10].SetDefaults(eyeballBosses.Find<ModItem>("WatchfulEyeMask").Type);
        zoom = 2f;
        cameraFocus = new Vector2(baseX * 16f + 8f, (groundY - 7) * 16f);
        player.position = new Vector2((baseX - 0.5f) * 16f, groundY * 16f - player.height);
        playerSpot = player.position;
    }

    void PlaceTrophy(string tileName, int x, int y)
    {
        int type = eyeballBosses.Find<ModTile>(tileName).Type;
        if (!WorldGen.PlaceObject(x, y, type, mute: true))
            Fail($"could not place {tileName} at {x},{y}");
    }

    void OpenConfig()
    {
        try
        {
            ModConfig config = eyeballBosses.GetConfig("EyeballConfig");
            Type uiInterface = typeof(Mod).Assembly.GetType("Terraria.ModLoader.UI.Interface");
            object modConfig = uiInterface.GetField("modConfig", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).GetValue(null);
            MethodInfo setMod = modConfig.GetType().GetMethod("SetMod", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var args = new object[setMod.GetParameters().Length];
            args[0] = eyeballBosses;
            args[1] = config;
            for (int i = 2; i < args.Length; i++)
                args[i] = setMod.GetParameters()[i].HasDefaultValue ? setMod.GetParameters()[i].DefaultValue : null;
            setMod.Invoke(modConfig, args);
            IngameFancyUI.OpenUIState((UIState)modConfig);
        }
        catch (Exception exception)
        {
            Fail($"could not open the config screen: {exception}");
        }
    }

    void Ambient(Player player)
    {
        Main.dayTime = true;
        Main.time = 16200.0;
        Main.dayRate = 0.0;
        Main.bloodMoon = false;
        Main.eclipse = false;
        if (Main.raining)
            Main.StopRain();
        Main.GameZoomTarget = zoom;
        if (shotIndex != 5)
        {
            Main.playerInventory = false;
            Main.mouseX = 5;
            Main.mouseY = Main.screenHeight - 5;
            PlayerInput.MouseX = Main.mouseX;
            PlayerInput.MouseY = Main.mouseY;
        }
        player.statLife = player.statLifeMax;
        player.immune = true;
        player.immuneTime = 2;
        if (pinPlayer && shotIndex != 4)
        {
            player.position = playerSpot;
            player.velocity = Vector2.Zero;
        }
        InGameNotificationsTracker.Clear();
        Main.chatMonitor.Clear();
        if (shotIndex != 2)
        {
            foreach (Item item in Main.item)
                item.active = false;
        }
        foreach (CombatText text in Main.combatText)
            text.active = false;
    }

    void KillAllEntities()
    {
        foreach (NPC npc in Main.npc) npc.active = false;
        foreach (Item item in Main.item) item.active = false;
        foreach (Projectile projectile in Main.projectile) projectile.active = false;
        foreach (PopupText text in Main.popupText) text.active = false;
    }

    void ClearPlayer(Player player)
    {
        for (int i = 0; i < player.inventory.Length; i++) player.inventory[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.armor.Length; i++) player.armor[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.dye.Length; i++) player.dye[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.miscEquips.Length; i++)
        {
            player.miscEquips[i].SetDefaults(ItemID.None);
            player.miscDyes[i].SetDefaults(ItemID.None);
        }
        player.ClearBuff(eyeballBosses.Find<ModBuff>("WallGazeBuff").Type);
        player.armor[0].SetDefaults(ItemID.SilverHelmet);
        player.armor[1].SetDefaults(ItemID.SilverChainmail);
        player.armor[2].SetDefaults(ItemID.SilverGreaves);
        player.selectedItem = 0;
        player.statLife = player.statLifeMax;
        player.statMana = player.statManaMax;
        player.velocity = Vector2.Zero;
        player.fallStart = (int)(player.position.Y / 16f);
        player.fallStart2 = player.fallStart;
        player.direction = 1;
    }

    void TakeSnapshot()
    {
        int left = Math.Max(1, baseX - 40);
        int right = Math.Min(Main.maxTilesX - 2, baseX + 40);
        int top = Math.Max(1, groundY - 30);
        int bottom = Math.Min(Main.maxTilesY - 2, groundY + 16);
        snapshot.Clear();
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
            {
                Tile tile = Main.tile[x, y];
                snapshot[(x, y)] = new SavedTile
                {
                    HasTile = tile.HasTile,
                    Type = tile.TileType,
                    FrameX = tile.TileFrameX,
                    FrameY = tile.TileFrameY,
                    Wall = tile.WallType,
                    WallFrameX = tile.WallFrameX,
                    WallFrameY = tile.WallFrameY,
                    BlockType = (byte)tile.BlockType,
                };
            }
        }
    }

    void RestoreSnapshot()
    {
        foreach (KeyValuePair<(int X, int Y), SavedTile> pair in snapshot)
        {
            Tile tile = Main.tile[pair.Key.X, pair.Key.Y];
            SavedTile saved = pair.Value;
            tile.HasTile = saved.HasTile;
            tile.TileType = saved.Type;
            tile.TileFrameX = saved.FrameX;
            tile.TileFrameY = saved.FrameY;
            tile.WallType = saved.Wall;
            tile.WallFrameX = saved.WallFrameX;
            tile.WallFrameY = saved.WallFrameY;
            tile.BlockType = (BlockType)saved.BlockType;
        }
    }

    static int FindGroundY(int x)
    {
        int start = Math.Clamp(Main.spawnTileY - 30, 20, Main.maxTilesY - 80);
        for (int y = start; y < Main.maxTilesY - 30; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
                return y;
        }
        return Math.Clamp(Main.spawnTileY, 60, Main.maxTilesY - 60);
    }

    void BuildPad(int left, int right)
    {
        for (int x = left; x <= right; x++)
        {
            for (int y = Math.Max(2, groundY - 40); y < groundY; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.HasTile = false;
                tile.WallType = WallID.None;
                tile.TileFrameX = 0;
                tile.TileFrameY = 0;
            }
            SetTile(x, groundY, TileID.Grass);
            for (int y = groundY + 1; y <= groundY + 3; y++)
                SetTile(x, y, TileID.Dirt);
            for (int y = groundY + 4; y <= groundY + 8; y++)
                SetTile(x, y, TileID.Stone);
        }
        for (int x = left; x <= right; x++)
        {
            for (int y = groundY; y <= groundY + 8; y++)
                WorldGen.SquareTileFrame(x, y, true);
        }
    }

    static void SetTile(int x, int y, int type)
    {
        Tile tile = Main.tile[x, y];
        tile.HasTile = true;
        tile.TileType = (ushort)type;
        tile.TileFrameX = 0;
        tile.TileFrameY = 0;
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
