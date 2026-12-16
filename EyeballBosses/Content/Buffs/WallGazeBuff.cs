using EyeballBosses.Content.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace EyeballBosses.Content.Buffs;

public class WallGazeBuff : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.buffNoTimeDisplay[Type] = true;
        Main.vanityPet[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        bool petActive = false;
        player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref petActive, ModContent.ProjectileType<WallGazePet>());
    }
}
