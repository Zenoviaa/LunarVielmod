using Stellamod.Assets;
using Stellamod.Content.Areas.SpecialTiles;
using Stellamod.WorldG;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class GlowingMossBerryPlayer : ModPlayer
{
    public override void PostUpdateMiscEffects()
    {
        base.PostUpdateMiscEffects();
    }
}

public class GlowingMossed : ModBuff
{
    public override string Texture => AssetReferences.Assets.Textures.Buffs.GlowingMossed.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.debuff[Type] = true;
        BuffID.Sets.TimeLeftDoesNotDecrease[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        base.Update(player, ref buffIndex);
    }
}

public class GlowingMossBerry : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.GlowingMossBerry.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        Main.tileFrameImportant[Type] = true;
        Main.tileNoFail[Type] = true;
        Main.tileObsidianKill[Type] = true;
        Main.tileLighted[Type] = true;

        DustType = DustID.Grass;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
        TileObjectData.newTile.Height = 4;
        TileObjectData.newTile.Width = 5;
        TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 16, 16 };
        TileObjectData.newTile.StyleWrapLimit = 2; //not really necessary but allows me to add more subtypes of chairs below the example chair texture
        TileObjectData.newTile.StyleMultiplier = 2; //same as above
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newAlternate.CopyFrom(TileObjectData.newTile);
        TileObjectData.addTile(Type);

        AddMapEntry(new Color(148, 18, 26));
    }
    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        base.ModifyLight(i, j, ref r, ref g, ref b);
        r += 0.1f;
        g += 0.1f;
        b += 0.3f;
    }

    public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
    {

        // Since this tile does not have the hovering part on its sheet, we have to animate it ourselves
        // Therefore we register the top-left of the tile as a "special point"
        // This allows us to draw things in SpecialDraw
        int frameWidth = 16 * 5;
        int frameHeight = 16 * 4;
        if (drawData.tileFrameX % frameWidth == 0 && drawData.tileFrameY % frameHeight == 0)
        {
            Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
        }
    }

    public virtual Vector2 DrawOffset()
    {
        return Vector2.Zero;
    }

    public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
    {
        var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.SpringHills.Tiles.GlowingMossBerry_Bulb.Asset);
        drawer.color = Lighting.GetColor(i, j);
        drawer.TopCenterOrigin();
        drawer.rotation = ExtraMath.Osc(-0.05f, 0.05f, offset: i);
        drawer.worldPosition = Vector2.TileToWorldOffscreenFix(i, j);
        spriteBatch.Draw(drawer);
    }
}
