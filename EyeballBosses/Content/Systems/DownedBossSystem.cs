using System.Collections.Generic;
using System.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EyeballBosses.Content.Systems;

/// <summary>Remembers, per world, which eyeball bosses have been defeated.</summary>
public class DownedBossSystem : ModSystem
{
    public static bool downedWatchfulEye;
    public static bool downedEyeTyrant;

    public override void ClearWorld()
    {
        downedWatchfulEye = false;
        downedEyeTyrant = false;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        var downed = new List<string>();
        if (downedWatchfulEye) downed.Add("watchfulEye");
        if (downedEyeTyrant) downed.Add("eyeTyrant");
        tag["downed"] = downed;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        IList<string> downed = tag.GetList<string>("downed");
        downedWatchfulEye = downed.Contains("watchfulEye");
        downedEyeTyrant = downed.Contains("eyeTyrant");
    }

    public override void NetSend(BinaryWriter writer)
    {
        writer.WriteFlags(downedWatchfulEye, downedEyeTyrant);
    }

    public override void NetReceive(BinaryReader reader)
    {
        reader.ReadFlags(out downedWatchfulEye, out downedEyeTyrant);
    }
}
