using Stellamod.Core.Particles;
using Stellamod.Core.ZTileSystem;
using Terraria;
using Terraria.ID;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class WitchOutpost : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.WitchOutpost.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}
public class WoodenZui : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.WoodenZui.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 drawPosition, Vector2 screenPos, ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawPosition, screenPos, drawParams);

    }
}
public class QueenCalamitous : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.QueenCalamitous.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 drawPosition, Vector2 screenPos, ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawPosition, screenPos, drawParams);

    }
}
public class TheGreatDoor : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.TheGreatDoor.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 drawPosition, Vector2 screenPos, ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawPosition, screenPos, drawParams);

    }
}

public class StoneSword1 : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.StoneSword1.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }

    public override void PostDraw(SpriteBatch spriteBatch, Vector2 drawPosition, Vector2 screenPos, ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawPosition, screenPos, drawParams);

    }
}

public class StoneSword2 : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.StoneSword2.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }


    public override void PostDraw(SpriteBatch spriteBatch, Vector2 drawPosition, Vector2 screenPos, ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawPosition, screenPos, drawParams);

    }
}

public class StoneFurnace : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.StoneFurnace.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }

    public override void Update(int i, int j)
    {
        base.Update(i, j);
        Vector2 worldPosition = new Vector2(i, j).ToWorldCoordinates();
        Lighting.AddLight(worldPosition + new Vector2(0, -16), Color.OrangeRed.ToVector3() * 4);
        if (Main.GameUpdateCount % 2 == 0)
        {
            PS.RagingFlameDust.Spawn(RagingFlameDustData.Default with { position = worldPosition, timeleft = 70 });

        }
    }
}