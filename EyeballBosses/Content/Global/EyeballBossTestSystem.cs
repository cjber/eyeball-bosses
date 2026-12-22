using System;
using System.Collections.Generic;
using System.Linq;
using EyeballBosses.Common;
using EyeballBosses.Content.Buffs;
using EyeballBosses.Content.Config;
using EyeballBosses.Content.Items;
using EyeballBosses.Content.NPCs;
using EyeballBosses.Content.Players;
using EyeballBosses.Content.Projectiles;
using EyeballBosses.Content.Tiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ObjectData;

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
        Check("Eye Bolt ignores difficulty damage scaling",
            ProjectileID.Sets.PlayerHurtDamageIgnoresDifficultyScaling[eyeBolt]);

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

        int watchfulBag = ModContent.ItemType<WatchfulEyeBag>();
        int tyrantBag = ModContent.ItemType<EyeTyrantBag>();
        int blinkCharm = ModContent.ItemType<BlinkCharm>();
        int tyrantsGaze = ModContent.ItemType<TyrantsGaze>();
        int watchfulTrophy = ModContent.ItemType<WatchfulEyeTrophy>();
        int tyrantTrophy = ModContent.ItemType<EyeTyrantTrophy>();
        int watchfulRelic = ModContent.ItemType<WatchfulEyeRelic>();
        int tyrantRelic = ModContent.ItemType<EyeTyrantRelic>();
        int watchfulMask = ModContent.ItemType<WatchfulEyeMask>();
        int tyrantMask = ModContent.ItemType<EyeTyrantMask>();

        Check("loot items are registered",
            watchfulBag > 0 && tyrantBag > 0 && blinkCharm > 0 && tyrantsGaze > 0 && watchfulTrophy > 0
            && tyrantTrophy > 0 && watchfulRelic > 0 && tyrantRelic > 0 && watchfulMask > 0 && tyrantMask > 0);
        Check("Treasure Bags are boss bags and only the Watchful Eye's is pre-Hardmode",
            ItemID.Sets.BossBag[watchfulBag] && ItemID.Sets.BossBag[tyrantBag]
            && ItemID.Sets.PreHardmodeLikeBossBag[watchfulBag] && !ItemID.Sets.PreHardmodeLikeBossBag[tyrantBag]
            && ContentSamples.ItemsByType[watchfulBag].expert && ContentSamples.ItemsByType[tyrantBag].expert);
        Check("bosses can be summoned in multiplayer",
            NPCID.Sets.MPAllowedEnemies[watchfulEye] && NPCID.Sets.MPAllowedEnemies[eyeTyrant]);
        Check("Blink Charm and Tyrant's Gaze are expert accessories",
            ContentSamples.ItemsByType[blinkCharm].accessory && ContentSamples.ItemsByType[blinkCharm].expert
            && ContentSamples.ItemsByType[tyrantsGaze].accessory && ContentSamples.ItemsByType[tyrantsGaze].expert);
        var wearer = new Player();
        ContentSamples.ItemsByType[blinkCharm].ModItem.UpdateAccessory(wearer, false);
        ContentSamples.ItemsByType[tyrantsGaze].ModItem.UpdateAccessory(wearer, false);
        Check("wearing the accessories switches on their effects",
            wearer.GetModPlayer<ExpertPlayer>().blinkCharm && wearer.GetModPlayer<ExpertPlayer>().tyrantsGaze);
        Check("relics are Master Mode items and trophies are not",
            ContentSamples.ItemsByType[watchfulRelic].master && ContentSamples.ItemsByType[tyrantRelic].master
            && !ContentSamples.ItemsByType[watchfulTrophy].master && !ContentSamples.ItemsByType[tyrantTrophy].master);
        Check("masks are vanity head items",
            ContentSamples.ItemsByType[watchfulMask].vanity && ContentSamples.ItemsByType[watchfulMask].headSlot > 0
            && ContentSamples.ItemsByType[tyrantMask].vanity && ContentSamples.ItemsByType[tyrantMask].headSlot > 0);
        Check("trophies place 3x3 wall tiles",
            PlacesTile(watchfulTrophy, 3, 3) && PlacesTile(tyrantTrophy, 3, 3));
        Check("relics place 3x4 tiles", PlacesTile(watchfulRelic, 3, 4) && PlacesTile(tyrantRelic, 3, 4));

        HashSet<int> watchfulDrops = NpcDrops(watchfulEye);
        HashSet<int> tyrantDrops = NpcDrops(eyeTyrant);
        Check("Watchful Eye drops its bag, trophy, relic, mask and normal loot",
            watchfulDrops.IsSupersetOf(new[] { watchfulBag, watchfulTrophy, watchfulRelic, watchfulMask, ocularLens, tearStaff }));
        Check("Eye Tyrant drops its bag, trophy, relic, mask and normal loot",
            tyrantDrops.IsSupersetOf(new[] { tyrantBag, tyrantTrophy, tyrantRelic, tyrantMask, ocularLens, irisStaff }));
        Check("the expert accessories only come from the bags",
            !watchfulDrops.Contains(blinkCharm) && !tyrantDrops.Contains(tyrantsGaze));
        HashSet<int> watchfulBagLoot = DroppedItems(Main.ItemDropsDB.GetRulesForItemID(watchfulBag));
        HashSet<int> tyrantBagLoot = DroppedItems(Main.ItemDropsDB.GetRulesForItemID(tyrantBag));
        Check("Watchful Eye bag holds the Blink Charm, mask and normal loot",
            watchfulBagLoot.IsSupersetOf(new[] { blinkCharm, watchfulMask, ocularLens, tearStaff }));
        Check("Eye Tyrant bag holds Tyrant's Gaze, mask and normal loot",
            tyrantBagLoot.IsSupersetOf(new[] { tyrantsGaze, tyrantMask, ocularLens, irisStaff }));
        int[] potions = { ItemID.LesserHealingPotion, ItemID.GreaterHealingPotion };
        Check("boss loot rules do not duplicate the potion drop",
            !watchfulDrops.Overlaps(potions) && !tyrantDrops.Overlaps(potions));
        Check("Treasure Bags do not duplicate the potion drop",
            !watchfulBagLoot.Overlaps(potions) && !tyrantBagLoot.Overlaps(potions));
        int watchfulPotion = ItemID.LesserHealingPotion;
        ModContent.GetModNPC(watchfulEye).BossLoot(ref watchfulPotion);
        Check("Watchful Eye keeps the default Lesser Healing Potion boss drop",
            watchfulPotion == ItemID.LesserHealingPotion);
        int tyrantPotion = ItemID.LesserHealingPotion;
        ModContent.GetModNPC(eyeTyrant).BossLoot(ref tyrantPotion);
        Check("Eye Tyrant overrides the boss drop to Greater Healing Potion",
            tyrantPotion == ItemID.GreaterHealingPotion);

        Check("the Goat Skull matcher recognises the vanilla Master Mode per-player drop",
            EyeDropGlobalNPC.IsGoatMountRule(ItemDropRule.MasterModeDropOnAllPlayers(LootRules.GoatSkullItemId, 4))
            && !EyeDropGlobalNPC.IsGoatMountRule(ItemDropRule.MasterModeDropOnAllPlayers(wallGaze, 4)));
        HashSet<int> wallDrops = NpcDrops(NPCID.WallofFlesh);
        Check("Wall of Flesh drops Wall's Gaze and no Goat Skull", wallDrops.Contains(wallGaze) && !wallDrops.Contains(LootRules.GoatSkullItemId));

        Check("every boss and the Eyeling have a bestiary entry",
            HasBestiaryInfo(watchfulEye) && HasBestiaryInfo(eyeTyrant) && HasBestiaryInfo(eyeling));

        string[] itemKeys =
        {
            "Mods.EyeballBosses.Items.WatchfulEyeBag.DisplayName",
            "Mods.EyeballBosses.Items.EyeTyrantBag.DisplayName",
            "Mods.EyeballBosses.Items.BlinkCharm.DisplayName",
            "Mods.EyeballBosses.Items.BlinkCharm.Tooltip",
            "Mods.EyeballBosses.Items.TyrantsGaze.DisplayName",
            "Mods.EyeballBosses.Items.TyrantsGaze.Tooltip",
            "Mods.EyeballBosses.Items.WatchfulEyeTrophy.DisplayName",
            "Mods.EyeballBosses.Items.EyeTyrantTrophy.DisplayName",
            "Mods.EyeballBosses.Items.WatchfulEyeRelic.DisplayName",
            "Mods.EyeballBosses.Items.EyeTyrantRelic.DisplayName",
            "Mods.EyeballBosses.Items.WatchfulEyeMask.DisplayName",
            "Mods.EyeballBosses.Items.EyeTyrantMask.DisplayName",
            "Mods.EyeballBosses.NPCs.WatchfulEye.BossChecklistIntegration.SpawnInfo",
            "Mods.EyeballBosses.NPCs.WatchfulEye.BossChecklistIntegration.DespawnMessage",
            "Mods.EyeballBosses.NPCs.EyeTyrant.BossChecklistIntegration.SpawnInfo",
            "Mods.EyeballBosses.NPCs.EyeTyrant.BossChecklistIntegration.DespawnMessage",
            "Mods.EyeballBosses.NPCs.Eyeling.Bestiary",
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
            "Mods.EyeballBosses.Items.EyelingStaff.DisplayName",
            "Mods.EyeballBosses.Items.EyelingStaff.Tooltip",
            "Mods.EyeballBosses.Items.IrisSentryStaff.DisplayName",
            "Mods.EyeballBosses.Items.IrisSentryStaff.Tooltip",
            "Mods.EyeballBosses.Projectiles.EyelingFamiliar.DisplayName",
            "Mods.EyeballBosses.Projectiles.IrisSentry.DisplayName",
            "Mods.EyeballBosses.Projectiles.IrisSentryBolt.DisplayName",
            "Mods.EyeballBosses.Buffs.EyelingFamiliarBuff.DisplayName",
            "Mods.EyeballBosses.Buffs.EyelingFamiliarBuff.Description",
            "Mods.EyeballBosses.Buffs.GazedBuff.DisplayName",
            "Mods.EyeballBosses.Buffs.GazedBuff.Description",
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

        CheckSummoner(Check, watchfulEye, eyeTyrant, watchfulBag, tyrantBag);
        CheckBossDeath(Check);
        CheckWallGazeUse(Check);

        Mod.Logger.Info($"{Prefix} DONE pass={passed} fail={failed}");
    }

    void CheckSummoner(Action<string, bool> check, int watchfulEye, int eyeTyrant, int watchfulBag, int tyrantBag)
    {
        int eyelingStaff = ModContent.ItemType<EyelingStaff>();
        int sentryStaff = ModContent.ItemType<IrisSentryStaff>();
        int familiar = ModContent.ProjectileType<EyelingFamiliar>();
        int sentry = ModContent.ProjectileType<IrisSentry>();
        int sentryBolt = ModContent.ProjectileType<IrisSentryBolt>();
        int familiarBuff = ModContent.BuffType<EyelingFamiliarBuff>();
        int gazed = ModContent.BuffType<GazedBuff>();

        check("summoner content is registered",
            eyelingStaff > 0 && sentryStaff > 0 && familiar > 0 && sentry > 0 && sentryBolt > 0 && familiarBuff > 0 && gazed > 0);

        Item staff = ContentSamples.ItemsByType[eyelingStaff];
        check("Eyeling Staff is a 14 damage summon weapon that makes a Familiar and its buff",
            staff.damage == 14 && staff.DamageType == DamageClass.Summon && staff.shoot == familiar
            && staff.buffType == familiarBuff && !staff.sentry);
        Item sentryItem = ContentSamples.ItemsByType[sentryStaff];
        check("Iris Sentry Staff is a 48 damage sentry weapon that places the Iris Sentry",
            sentryItem.damage == 48 && sentryItem.DamageType == DamageClass.Summon && sentryItem.sentry
            && sentryItem.shoot == sentry);

        Projectile familiarProjectile = ContentSamples.ProjectilesByType[familiar];
        check("Eyeling Familiar is a one slot minion",
            familiarProjectile.minion && familiarProjectile.minionSlots == 1f && familiarProjectile.friendly
            && familiarProjectile.DamageType == DamageClass.Summon && Main.projFrames[familiar] == 2);
        Projectile sentryProjectile = ContentSamples.ProjectilesByType[sentry];
        check("Iris Sentry is a sentry that deals no contact damage",
            sentryProjectile.sentry && sentryProjectile.friendly && sentryProjectile.DamageType == DamageClass.Summon
            && !sentryProjectile.ModProjectile.CanDamage().GetValueOrDefault(true));
        Projectile boltProjectile = ContentSamples.ProjectilesByType[sentryBolt];
        check("Iris Sentry Bolt is a friendly summon shot",
            boltProjectile.friendly && !boltProjectile.hostile && boltProjectile.DamageType == DamageClass.Summon
            && ProjectileID.Sets.SentryShot[sentryBolt]);
        check("Gazed is a debuff and the Familiar buff is not",
            Main.debuff[gazed] && !Main.debuff[familiarBuff]);

        HashSet<int> watchfulDrops = NpcDrops(watchfulEye);
        HashSet<int> tyrantDrops = NpcDrops(eyeTyrant);
        check("the Eyeling Staff drops from the Watchful Eye and its bag, the Iris Sentry Staff from the Eye Tyrant and its bag",
            watchfulDrops.Contains(eyelingStaff) && tyrantDrops.Contains(sentryStaff)
            && DroppedItems(Main.ItemDropsDB.GetRulesForItemID(watchfulBag)).Contains(eyelingStaff)
            && DroppedItems(Main.ItemDropsDB.GetRulesForItemID(tyrantBag)).Contains(sentryStaff));

        // A Gazed enemy takes the flat bonus from a minion hit and nothing from a magic hit.
        var gazedNpc = new NPC();
        gazedNpc.SetDefaults(NPCID.BlueSlime);
        gazedNpc.buffType[0] = gazed;
        gazedNpc.buffTime[0] = 60;
        var cleanNpc = new NPC();
        cleanNpc.SetDefaults(NPCID.BlueSlime);
        var minionHit = new Projectile();
        minionHit.SetDefaults(familiar);
        var magicHit = new Projectile();
        magicHit.SetDefaults(ModContent.ProjectileType<TearBolt>());
        var global = ModContent.GetInstance<GazedGlobalNPC>();
        NPC.HitModifiers Modifiers() => new NPC.HitModifiers();
        var gazedMinion = Modifiers();
        global.ModifyHitByProjectile(gazedNpc, minionHit, ref gazedMinion);
        var gazedMagic = Modifiers();
        global.ModifyHitByProjectile(gazedNpc, magicHit, ref gazedMagic);
        var cleanMinion = Modifiers();
        global.ModifyHitByProjectile(cleanNpc, minionHit, ref cleanMinion);
        check("Gazed adds the bonus to minion hits on Gazed enemies only",
            gazedMinion.FlatBonusDamage.Value == SummonRules.GazedBonusDamage
            && gazedMagic.FlatBonusDamage.Value == 0f && cleanMinion.FlatBonusDamage.Value == 0f);

        // The Tyrant's Gaze tooltip states the flat bonus Gazed grants.
        check("Tyrant's Gaze tooltip names the Gazed bonus",
            ModContent.GetInstance<TyrantsGaze>().Tooltip.Value.Contains(SummonRules.GazedBonusDamage + " more damage"));
    }

    static void CheckWallGazeUse(Action<string, bool> check)
    {
        Player player = Main.player[Main.myPlayer];
        int whoAmI = player.whoAmI;
        player.whoAmI = Main.myPlayer;
        var item = new Item(ModContent.ItemType<WallGazeItem>());
        item.ModItem.UseItem(player);
        check("using Wall's Gaze applies its pet buff", player.HasBuff(item.buffType));
        player.ClearBuff(item.buffType);
        player.whoAmI = whoAmI;
    }

    static void CheckBossDeath(Action<string, bool> check)
    {
        Player player = Main.player[0];
        bool active = player.active;
        bool dead = player.dead;
        bool ghost = player.ghost;
        Vector2 position = player.position;
        var spawned = new List<NPC>();
        int boltType = ModContent.ProjectileType<EyeBolt>();
        var source = new EntitySource_Misc("boss death check");
        try
        {
            player.active = true;
            player.dead = false;
            player.ghost = false;
            Vector2 spawn = new Vector2(Main.spawnTileX * 16f, (Main.spawnTileY - 12) * 16f);
            player.Center = spawn;
            Vector2 open = spawn + new Vector2(150f, -105f);
            Vector2 solid = spawn;
            for (int i = 1; i < 100; i++)
            {
                solid.Y += 16f;
                if (Collision.SolidCollision(solid - new Vector2(10f), 20, 20))
                    break;
            }

            NPC SpawnBoss(int npcType, Vector2 at)
            {
                NPC npc = Main.npc[NPC.NewNPC(source, (int)at.X, (int)at.Y, npcType)];
                spawned.Add(npc);
                npc.Center = at;
                npc.playerInteraction[0] = true;
                npc.ai[2] = 300f;
                npc.life = npc.lifeMax / 3;
                npc.ModNPC.AI();
                return npc;
            }

            IEnumerable<Projectile> EyeBolts() => Main.projectile.Where(p => p.active && p.type == boltType);

            NPC tyrant = SpawnBoss(ModContent.NPCType<EyeTyrant>(), solid);
            var first = EyeBolts().ToList();
            NPC eye = SpawnBoss(ModContent.NPCType<WatchfulEye>(), open);
            var second = EyeBolts().Except(first).ToList();

            check("both bosses fire nonempty enraged eye bolt volleys for half their damage",
                first.Count > 0 && second.Count > 0
                && first.All(p => p.damage == tyrant.damage / 2)
                && second.All(p => p.damage == eye.damage / 2));
            check("the Eye Tyrant's opening volley includes homing bolts",
                first.Any(p => p.ai[0] > 0.5f));

            player.dead = true;
            check("a posthumous kill lifts buried loot into clear space",
                tyrant.ModNPC.PreKill() && tyrant.Center.Y < solid.Y
                && !Collision.SolidCollision(tyrant.Center - new Vector2(10f), 20, 20));
            player.dead = false;
            tyrant.Center = solid;

            tyrant.life = 0;
            tyrant.NPCLoot();
            check("the buried Tyrant drops its potions at the participant",
                Main.item.Any(item => item.active && item.type == ItemID.GreaterHealingPotion && item.Center == player.Center));
            check("only the defeated Tyrant's bolts disappear",
                first.All(p => !p.active) && second.All(p => p.active));

            eye.life = 0;
            eye.NPCLoot();
            check("the Watchful Eye keeps its open drop point and clears its bolts",
                eye.Center == open && second.All(p => !p.active));
        }
        finally
        {
            player.active = active;
            player.dead = dead;
            player.ghost = ghost;
            player.position = position;
            foreach (NPC npc in spawned)
                npc.active = false;
        }
    }

    static bool PlacesTile(int itemType, int width, int height)
    {
        int tile = ContentSamples.ItemsByType[itemType].createTile;
        TileObjectData data = tile > 0 ? TileObjectData.GetTileData(tile, 0) : null;
        return data != null && data.Width == width && data.Height == height;
    }

    static HashSet<int> NpcDrops(int npcType) => DroppedItems(Main.ItemDropsDB.GetRulesForNPCID(npcType, false));

    static HashSet<int> DroppedItems(List<IItemDropRule> rules)
    {
        var infos = new List<DropRateInfo>();
        foreach (IItemDropRule rule in rules)
            rule.ReportDroprates(infos, new DropRateInfoChainFeed(1f));
        var items = new HashSet<int>();
        foreach (DropRateInfo info in infos)
            items.Add(info.itemId);
        return items;
    }

    static bool HasBestiaryInfo(int npcType)
    {
        var entry = Main.BestiaryDB.FindEntryByNPCID(npcType);
        return entry != null && entry.Info.Count > 0;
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
