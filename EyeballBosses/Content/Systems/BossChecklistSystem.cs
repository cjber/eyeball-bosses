using System.Collections.Generic;
using EyeballBosses.Content.Items;
using EyeballBosses.Content.NPCs;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Systems;

/// <summary>Adds both bosses to the Boss Checklist mod when it is installed; nothing happens without it.</summary>
public class BossChecklistSystem : ModSystem
{
    // Boss Checklist progression values: 2 is the Eye of Cthulhu, so the Watchful Eye comes just after it,
    // and the Eye Tyrant, which needs Souls of Sight, sits after the mechanical bosses.
    const float WatchfulEyeProgression = 2.5f;
    const float EyeTyrantProgression = 11.5f;

    public override void PostSetupContent()
    {
        if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist))
            return;

        bossChecklist.Call("LogBoss", Mod, nameof(WatchfulEye), WatchfulEyeProgression,
            () => DownedBossSystem.downedWatchfulEye,
            ModContent.NPCType<WatchfulEye>(),
            new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<WatchfulLens>(),
                ["collectibles"] = new List<int>
                {
                    ModContent.ItemType<WatchfulEyeRelic>(),
                    ModContent.ItemType<WatchfulEyeTrophy>(),
                    ModContent.ItemType<WatchfulEyeMask>(),
                },
            });

        bossChecklist.Call("LogBoss", Mod, nameof(EyeTyrant), EyeTyrantProgression,
            () => DownedBossSystem.downedEyeTyrant,
            ModContent.NPCType<EyeTyrant>(),
            new Dictionary<string, object>
            {
                ["spawnItems"] = ModContent.ItemType<PrismaticIris>(),
                ["collectibles"] = new List<int>
                {
                    ModContent.ItemType<EyeTyrantRelic>(),
                    ModContent.ItemType<EyeTyrantTrophy>(),
                    ModContent.ItemType<EyeTyrantMask>(),
                },
            });
    }
}
