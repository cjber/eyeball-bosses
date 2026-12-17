using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace EyeballBosses.Content.Tiles;

/// <summary>
/// A Master Mode boss relic: the vanilla relic pedestal with the boss's own 50x50 relic floating above it.
/// The floating image is the tile's own texture file; the pedestal comes from the game.
/// </summary>
public abstract class EyeballRelicTile : ModTile
{
    const int FrameWidth = 18 * 3;
    const int FrameHeight = 18 * 4;

    Asset<Texture2D> relicTexture;

    protected abstract string RelicTextureName { get; }

    public override string Texture => "Terraria/Images/Tiles_617";

    public override void Load()
    {
        relicTexture = ModContent.Request<Texture2D>(RelicTextureName);
    }

    public override void SetStaticDefaults()
    {
        Main.tileShine[Type] = 400;
        Main.tileFrameImportant[Type] = true;
        TileID.Sets.InteractibleByNPCs[Type] = true;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x4);
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.newTile.DrawYOffset = 2;
        TileObjectData.newTile.Direction = TileObjectDirection.PlaceLeft;
        TileObjectData.newTile.StyleHorizontal = false;
        TileObjectData.newTile.StyleWrapLimitVisualOverride = 2;
        TileObjectData.newTile.StyleMultiplier = 2;
        TileObjectData.newTile.StyleWrapLimit = 2;
        TileObjectData.newTile.styleLineSkipVisualOverride = 0;

        TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
        TileObjectData.newAlternate.Direction = TileObjectDirection.PlaceRight;
        TileObjectData.addAlternate(1);
        TileObjectData.addTile(Type);

        AddMapEntry(new Color(233, 207, 94), Language.GetText("MapObject.Relic"));
    }

    public override bool CreateDust(int i, int j, ref int type) => false;

    public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
    {
        tileFrameX %= FrameWidth;
        tileFrameY %= FrameHeight * 2;
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {
        if (drawData.tileFrameX % FrameWidth == 0 && drawData.tileFrameY % FrameHeight == 0)
            Main.instance.TilesRenderer.AddSpecialPoint(i, j, TileDrawing.TileCounterType.CustomNonSolid);
    }

    public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
    {
        var p = new Point(i, j);
        Tile tile = Main.tile[p.X, p.Y];
        if (!tile.HasTile)
            return;

        Texture2D texture = relicTexture.Value;
        Rectangle frame = texture.Frame(1, 1, 0, 0);
        Vector2 origin = frame.Size() / 2f;
        Vector2 worldPos = p.ToWorldCoordinates(24f, 64f);
        Color color = Lighting.GetColor(p.X, p.Y);

        bool facingRight = tile.TileFrameY / FrameHeight != 0;
        SpriteEffects effects = facingRight ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

        const float TwoPi = (float)Math.PI * 2f;
        float offset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 5f);
        Vector2 drawPos = worldPos - Main.screenPosition + new Vector2(0f, -40f) + new Vector2(0f, offset * 4f);
        spriteBatch.Draw(texture, drawPos, frame, color, 0f, origin, 1f, effects, 0f);

        float scale = (float)Math.Sin(Main.GlobalTimeWrappedHourly * TwoPi / 2f) * 0.3f + 0.7f;
        Color effectColor = color;
        effectColor.A = 0;
        effectColor = effectColor * 0.1f * scale;
        for (float step = 0f; step < 1f; step += 355f / (678f * (float)Math.PI))
            spriteBatch.Draw(texture, drawPos + (TwoPi * step).ToRotationVector2() * (6f + offset * 2f), frame, effectColor, 0f, origin, 1f, effects, 0f);
    }

    public override void PostDrawPlacementPreview(int i, int j, SpriteBatch spriteBatch, Rectangle frame, Vector2 position, Color color, bool validPlacement, SpriteEffects spriteEffects)
    {
        bool facingRight = frame.Y / FrameHeight != 0;
        spriteEffects = facingRight ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        frame.Y %= FrameHeight;
        frame.X = frame.X / 18 * 16;
        frame.Y = frame.Y / 18 * 16;
        if (facingRight && frame.X != 16)
            frame.X = frame.X == 0 ? 32 : 0;
        spriteBatch.Draw(relicTexture.Value, position, frame, color, 0f, Vector2.Zero, 1f, spriteEffects, 0f);
    }
}

public class WatchfulEyeRelicTile : EyeballRelicTile
{
    protected override string RelicTextureName => "EyeballBosses/Content/Tiles/WatchfulEyeRelicTile";
}

public class EyeTyrantRelicTile : EyeballRelicTile
{
    protected override string RelicTextureName => "EyeballBosses/Content/Tiles/EyeTyrantRelicTile";
}
