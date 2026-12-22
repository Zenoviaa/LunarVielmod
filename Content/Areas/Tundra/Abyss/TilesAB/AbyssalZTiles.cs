using Stellamod.Content.Areas.Cinderspark.BossesCS.Rek;
using Stellamod.Content.Areas.Tundra.Abyss.EnemiesAB;
using Stellamod.Core.Atlassing;
using Stellamod.Core.ZTileSystem;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Tundra.Abyss.TilesAB;

file static class AbyssalZTileUtilties
{
    public static void SetAbyssFlowerWindDefaults(ZTile zTile)
    {
        zTile.waterSilhouette = true;

        //idk
        zTile.windSwayOffset = 0f;

        //The max it can sway
        zTile.windSwayMagnitude = 0.05f;

        //How fast it sways
        zTile.windSwaySpeed = 0.02f;
    }
    public static void AddAbyssFlowerLighting(int i, int j)
    {
        Color color = Color.SkyBlue;
        Lighting.AddLight(new Vector2(i, j).ToWorldCoordinates(), color.ToVector3());
    }
    public static void DrawAbyssFlowerGlow(SpriteBatch spriteBatch,
        in ZTileDrawData drawData, in ZTileDrawParams drawParams, SubAtlas subAtlas)
    {
        DrawAbyssFlowerGlow(spriteBatch, drawData, drawParams, subAtlas.Atlas.AtlasTexture, subAtlas.ExtraAtlasSourceRectangles[drawParams.tileData.frameNumber]);
    }

    public static void DrawAbyssFlowerGlow(SpriteBatch spriteBatch,
        in ZTileDrawData drawData, in ZTileDrawParams drawParams, Texture2D atlasTexture, Rectangle glowFrame)
    {
        SpritebatchDrawer drawer = SpritebatchDrawer.FromZTileDraw(atlasTexture, drawData);
        drawer.color = DrawUtilities.InterpolateColorArray(ExtraMath.Osc(0f, 1f, speed: 3, offset: drawParams.tilePosition.x * drawParams.tilePosition.y), Color.White, Color.SkyBlue, Color.Pink);
        drawer.color *= 0.4f;
        drawer.color.A = 0;
        drawer.sourceRect = glowFrame;
        spriteBatch.Draw(drawer);
    }

    public static void FadeOutDuringWhispering(ref ZTileDrawData drawData)
    {
        drawData.drawColor *= MathHelper.Lerp(1f, 0f, BellFlowerSystem.WhisperingAlpha);
    }
}


public class AbyssalArchPillar : ZTile
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 1;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}

public class AbyssalPillar : ZTile
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 5;
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}

public class AbyssalFlower : ZTile,
    IAtlassed
{
    public IEnumerable<ExtraTexture> GetTexturesForAtlas()
    {
        yield return new(Texture + "_Glow", frameCount);
    }

    SubAtlas SubAtlas => field ??= new SubAtlas(Atlas, $"{Texture}_Glow", frameCount);


    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 8;
        drawOrigin = TileDrawOrigin.BottomUp;
        AbyssalZTileUtilties.SetAbyssFlowerWindDefaults(this);
    }

    public override void Update(int i, int j)
    {
        base.Update(i, j);
        AbyssalZTileUtilties.AddAbyssFlowerLighting(i, j);
    }

    public override void PostDraw(SpriteBatch spriteBatch, in ZTileDrawData drawData, in ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawData, drawParams);
        AbyssalZTileUtilties.DrawAbyssFlowerGlow(spriteBatch, drawData, drawParams, SubAtlas);
    }

    public override void ModifyDraw(ref ZTileDrawData drawData)
    {
        base.ModifyDraw(ref drawData);
        AbyssalZTileUtilties.FadeOutDuringWhispering(ref drawData);
    }


}

public class AbyssalReed : ZTile,
    IAtlassed
{
    public IEnumerable<ExtraTexture> GetTexturesForAtlas()
    {
        yield return new(Texture + "_Glow", frameCount);
    }
    SubAtlas SubAtlas => field ??= new SubAtlas(Atlas, $"{Texture}_Glow", frameCount);

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 3;
        drawOrigin = TileDrawOrigin.BottomUp;

        AbyssalZTileUtilties.SetAbyssFlowerWindDefaults(this);
    }


    public override void Update(int i, int j)
    {
        base.Update(i, j);
        AbyssalZTileUtilties.AddAbyssFlowerLighting(i, j - 4);
    }


    public override void PostDraw(SpriteBatch spriteBatch, in ZTileDrawData drawData, in ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawData, drawParams);
        AbyssalZTileUtilties.DrawAbyssFlowerGlow(spriteBatch, drawData, drawParams, SubAtlas);
    }
    public override void ModifyDraw(ref ZTileDrawData drawData)
    {
        base.ModifyDraw(ref drawData);
        AbyssalZTileUtilties.FadeOutDuringWhispering(ref drawData);
    }
}
public class AbyssalOrbFlower : ZTile,
    IAtlassed
{
    public IEnumerable<ExtraTexture> GetTexturesForAtlas()
    {
        yield return new(Texture + "_Glow", frameCount);
    }
    SubAtlas SubAtlas => field ??= new SubAtlas(Atlas, $"{Texture}_Glow", frameCount);

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 2;
        drawOrigin = TileDrawOrigin.BottomUp;
        AbyssalZTileUtilties.SetAbyssFlowerWindDefaults(this);
    }


    public override void Update(int i, int j)
    {
        base.Update(i, j);
        AbyssalZTileUtilties.AddAbyssFlowerLighting(i, j);
    }

    public override void PostDraw(SpriteBatch spriteBatch, in ZTileDrawData drawData, in ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawData, drawParams);
        AbyssalZTileUtilties.DrawAbyssFlowerGlow(spriteBatch, drawData, drawParams, SubAtlas);
    }

    public override void ModifyDraw(ref ZTileDrawData drawData)
    {
        base.ModifyDraw(ref drawData);
        AbyssalZTileUtilties.FadeOutDuringWhispering(ref drawData);
    }
}

public class AbyssalWhiteFlower : ZTile
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        frameCount = 6;
        drawOrigin = TileDrawOrigin.BottomUp;
        AbyssalZTileUtilties.SetAbyssFlowerWindDefaults(this);
    }

    public override void Update(int i, int j)
    {
        base.Update(i, j);
        AbyssalZTileUtilties.AddAbyssFlowerLighting(i, j);
    }

    public override void PostDraw(SpriteBatch spriteBatch, in ZTileDrawData drawData, in ZTileDrawParams drawParams)
    {
        base.PostDraw(spriteBatch, drawData, drawParams);
        //  AbyssalZTileUtilties.DrawAbyssFlowerGlow(this, spriteBatch, drawData, drawParams);
    }
    public override void ModifyDraw(ref ZTileDrawData drawData)
    {
        base.ModifyDraw(ref drawData);
        AbyssalZTileUtilties.FadeOutDuringWhispering(ref drawData);
    }
}
