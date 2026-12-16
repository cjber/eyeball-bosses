using System;
using EyeballBosses.Common;
using EyeballBosses.Content.Buffs;
using EyeballBosses.Content.Config;
using EyeballBosses.Content.Items;
using EyeballBosses.Content.NPCs;
using EyeballBosses.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace EyeballBosses.Content.Global;

/// <summary>
/// Server-side checks run by scripts/smoke.sh when EYEBALL_BOSSES_TEST=1. They log PASS/FAIL
/// lines that the smoke script reads; the normal game never sets the variable.
/// </summary>
public class EyeballBossTestSystem : ModSystem
{
    const string Prefix = "EYEBALL_BOSSES_TEST";

    public override void OnWorldLoad()
    {
        if (Environment.GetEnvironmentVariable("EYEBALL_BOSSES_TEST") != "1")
            return;
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;

        int passed = 0;
        int failed = 0;

        void Check(string name, bool ok)
        {
            if (ok)
                passed++;
            else
                failed++;
            Mod.Logger.Info($"{Prefix} {(ok ? "PASS" : "FAIL")} {name}");
        }

        int watchfulLens = ModContent.ItemType<WatchfulLens>();
        int prismaticIris = ModContent.ItemType<PrismaticIris>();
        int ocularLens = ModContent.ItemType<OcularLens>();
        int tearStaff = ModContent.ItemType<TearStaff>();
        int irisStaff = ModContent.ItemType<IrisStaff>();
        int wallGaze = ModContent.ItemType<WallGazeItem>();
        int watchfulEye = ModContent.NPCType<WatchfulEye>();
        int eyeTyrant = ModContent.NPCType<EyeTyrant>();
        int eyeling = ModContent.NPCType<Eyeling>();
        int tearBolt = ModContent.ProjectileType<TearBolt>();
        int irisOrb = ModContent.ProjectileType<IrisOrb>();
        int eyeBolt = ModContent.ProjectileType<EyeBolt>();
        int wallGazePet = ModContent.ProjectileType<WallGazePet>();
        int wallGazeBuff = ModContent.BuffType<WallGazeBuff>();

        Check("all items are registered",
            watchfulLens > 0 && prismaticIris > 0 && ocularLens > 0
            && tearStaff > 0 && irisStaff > 0 && wallGaze > 0);
        Check("all NPCs are registered", watchfulEye > 0 && eyeTyrant > 0 && eyeling > 0);
        Check("all projectiles are registered",
            eyeBolt > 0 && tearBolt > 0 && irisOrb > 0 && wallGazePet > 0);
        Check("Wall's Gaze buff is registered", wallGazeBuff > 0);

        Item tear = ContentSamples.ItemsByType[tearStaff];
        Item iris = ContentSamples.ItemsByType[irisStaff];
        Check("Tear Staff deals 26 magic damage for 8 mana and fires Tear Bolt",
            tear.damage == 26 && tear.mana == 8 && tear.DamageType == DamageClass.Magic
            && tear.shoot == tearBolt && tear.autoReuse);
        Check("Iris Staff deals 66 magic damage for 14 mana and fires Iris Orb",
            iris.damage == 66 && iris.mana == 14 && iris.DamageType == DamageClass.Magic
            && iris.shoot == irisOrb && iris.autoReuse);

        Projectile tearProjectile = ContentSamples.ProjectilesByType[tearBolt];
        Projectile irisProjectile = ContentSamples.ProjectilesByType[irisOrb];
        Projectile hostileBolt = ContentSamples.ProjectilesByType[eyeBolt];
        Check("Tear Bolt is friendly, magic and pierces up to three enemies",
            tearProjectile.friendly && !tearProjectile.hostile
            && tearProjectile.DamageType == DamageClass.Magic && tearProjectile.penetrate == 3);
        Check("Iris Orb is friendly, magic and pierces twice",
            irisProjectile.friendly && !irisProjectile.hostile
            && irisProjectile.DamageType == DamageClass.Magic && irisProjectile.penetrate == 2);
        Check("Eye Bolt is hostile", hostileBolt.hostile && !hostileBolt.friendly);

        NPC watchNpc = ContentSamples.NpcsByNetId[watchfulEye];
        NPC tyrantNpc = ContentSamples.NpcsByNetId[eyeTyrant];
        NPC eyelingNpc = ContentSamples.NpcsByNetId[eyeling];
        Check("Watchful Eye is a 2400 health boss",
            watchNpc.boss && watchNpc.lifeMax == 2400 && watchNpc.damage == 22 && watchNpc.noGravity);
        Check("Eye Tyrant is an 18000 health boss",
            tyrantNpc.boss && tyrantNpc.lifeMax == 18000 && tyrantNpc.damage == 58 && tyrantNpc.noGravity);
        Check("Eyeling is a 90 health minion", !eyelingNpc.boss && eyelingNpc.lifeMax == 90);

        int watchSlot = ModContent.GetModBossHeadSlot(ModContent.GetModNPC(watchfulEye).BossHeadTexture);
        int tyrantSlot = ModContent.GetModBossHeadSlot(ModContent.GetModNPC(eyeTyrant).BossHeadTexture);
        Check("both bosses have a health bar icon", watchSlot > 0 && tyrantSlot > 0 && watchSlot != tyrantSlot);

        Item gaze = ContentSamples.ItemsByType[wallGaze];
        Check("Wall's Gaze item summons the pet",
            gaze.buffType == wallGazeBuff && gaze.shoot == wallGazePet);
        Check("Wall's Gaze buff and projectile act as a vanity pet",
            Main.projPet[wallGazePet] && Main.vanityPet[wallGazeBuff] && Main.buffNoTimeDisplay[wallGazeBuff]);

        bool watchChunks = false;
        bool watchVertebrae = false;
        int watchRecipes = 0;
        bool prismaticRecipe = false;
        for (int i = 0; i < Recipe.numRecipes; i++)
        {
            Recipe recipe = Main.recipe[i];
            if (recipe == null || recipe.Disabled)
                continue;
            if (recipe.createItem.type == watchfulLens)
            {
                watchRecipes++;
                bool atAltar = recipe.requiredTile.Contains(TileID.DemonAltar);
                bool lens = HasIngredient(recipe, ItemID.Lens, 6);
                if (atAltar && lens && HasIngredient(recipe, ItemID.RottenChunk, 3))
                    watchChunks = true;
                if (atAltar && lens && HasIngredient(recipe, ItemID.Vertebrae, 3))
                    watchVertebrae = true;
            }
            if (recipe.createItem.type == prismaticIris
                && recipe.requiredTile.Contains(TileID.MythrilAnvil)
                && HasIngredient(recipe, ocularLens, 1)
                && HasIngredient(recipe, ItemID.SoulofSight, 3)
                && HasIngredient(recipe, ItemID.HallowedBar, 5))
            {
                prismaticRecipe = true;
            }
        }
        Check("Watchful Lens has Rotten Chunk and Vertebrae altar recipes",
            watchRecipes == 2 && watchChunks && watchVertebrae);
        Check("Prismatic Iris has its Mythril or Orichalcum Anvil recipe", prismaticRecipe);

        string[] itemKeys =
        {
            "Mods.EyeballBosses.Items.WatchfulLens.DisplayName",
            "Mods.EyeballBosses.Items.WatchfulLens.Tooltip",
            "Mods.EyeballBosses.Items.PrismaticIris.DisplayName",
            "Mods.EyeballBosses.Items.PrismaticIris.Tooltip",
            "Mods.EyeballBosses.Items.OcularLens.DisplayName",
            "Mods.EyeballBosses.Items.OcularLens.Tooltip",
            "Mods.EyeballBosses.Items.TearStaff.DisplayName",
            "Mods.EyeballBosses.Items.TearStaff.Tooltip",
            "Mods.EyeballBosses.Items.IrisStaff.DisplayName",
            "Mods.EyeballBosses.Items.IrisStaff.Tooltip",
            "Mods.EyeballBosses.Items.WallGazeItem.DisplayName",
            "Mods.EyeballBosses.Items.WallGazeItem.Tooltip",
            "Mods.EyeballBosses.NPCs.WatchfulEye.DisplayName",
            "Mods.EyeballBosses.NPCs.WatchfulEye.Bestiary",
            "Mods.EyeballBosses.NPCs.WatchfulEye.Spawn",
            "Mods.EyeballBosses.NPCs.WatchfulEye.Enrage",
            "Mods.EyeballBosses.NPCs.EyeTyrant.DisplayName",
            "Mods.EyeballBosses.NPCs.EyeTyrant.Bestiary",
            "Mods.EyeballBosses.NPCs.EyeTyrant.Spawn",
            "Mods.EyeballBosses.NPCs.EyeTyrant.Enrage",
            "Mods.EyeballBosses.NPCs.Eyeling.DisplayName",
            "Mods.EyeballBosses.Projectiles.EyeBolt.DisplayName",
            "Mods.EyeballBosses.Projectiles.TearBolt.DisplayName",
            "Mods.EyeballBosses.Projectiles.IrisOrb.DisplayName",
            "Mods.EyeballBosses.Projectiles.WallGazePet.DisplayName",
            "Mods.EyeballBosses.Buffs.WallGazeBuff.DisplayName",
            "Mods.EyeballBosses.Buffs.WallGazeBuff.Description",
        };
        Check("item, NPC, projectile and buff text is localised", AllLocalised(itemKeys));

        string[] configKeys =
        {
            "Mods.EyeballBosses.Configs.EyeballConfig.DisplayName",
            "Mods.EyeballBosses.Configs.EyeballConfig.BossHealthMultiplier.Label",
            "Mods.EyeballBosses.Configs.EyeballConfig.BossHealthMultiplier.Tooltip",
            "Mods.EyeballBosses.Configs.EyeballConfig.BossDamageMultiplier.Label",
            "Mods.EyeballBosses.Configs.EyeballConfig.BossDamageMultiplier.Tooltip",
            "Mods.EyeballBosses.Configs.EyeballConfig.EnrageThresholdPercent.Label",
            "Mods.EyeballBosses.Configs.EyeballConfig.EnrageThresholdPercent.Tooltip",
            "Mods.EyeballBosses.Configs.EyeballConfig.StaffDropDenominator.Label",
            "Mods.EyeballBosses.Configs.EyeballConfig.StaffDropDenominator.Tooltip",
            "Mods.EyeballBosses.Configs.EyeballConfig.ReplaceGoatMount.Label",
            "Mods.EyeballBosses.Configs.EyeballConfig.ReplaceGoatMount.Tooltip",
            "Mods.EyeballBosses.Configs.EyeballConfig.EnableAnnouncements.Label",
            "Mods.EyeballBosses.Configs.EyeballConfig.EnableAnnouncements.Tooltip",
        };
        Check("config labels and tooltips are localised", AllLocalised(configKeys));

        EyeballConfig config = ModContent.GetInstance<EyeballConfig>();
        Check("config is registered as server side", config != null && config.Mode == ConfigScope.ServerSide);
        Check("config defaults match the rules",
            config != null
            && MathF.Abs(config.BossHealthMultiplier - ConfigRules.DefaultHealthMultiplier) < 0.001f
            && MathF.Abs(config.BossDamageMultiplier - ConfigRules.DefaultDamageMultiplier) < 0.001f
            && config.EnrageThresholdPercent == ConfigRules.DefaultEnragePercent
            && config.StaffDropDenominator == ConfigRules.DefaultStaffDropDenominator
            && config.ReplaceGoatMount
            && config.EnableAnnouncements);

        Mod.Logger.Info($"{Prefix} DONE pass={passed} fail={failed}");
    }

    static bool HasIngredient(Recipe recipe, int itemType, int stack)
    {
        foreach (Item ingredient in recipe.requiredItem)
        {
            if (ingredient != null && ingredient.type == itemType && ingredient.stack == stack)
                return true;
        }
        return false;
    }

    // Language.Exists is true for a key with an empty value, so a missing translation that tModLoader filled in
    // with "" would pass; compare the text instead.
    static bool IsLocalised(string key)
    {
        string text = Language.GetTextValue(key);
        return !string.IsNullOrWhiteSpace(text) && text != key;
    }

    bool AllLocalised(string[] keys)
    {
        foreach (string key in keys)
        {
            if (!IsLocalised(key))
            {
                Mod.Logger.Info($"{Prefix} missing localisation key: {key}");
                return false;
            }
        }
        return true;
    }
}
