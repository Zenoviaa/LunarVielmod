using Stellamod.Core.Grass;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.WaterSide.TilesWS;

public class DeepSeaTile : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Tiles.DeepSeaTile.KEY;
    public override void SetStaticDefaults()
    {
        GrassTileSystem.RegisterGrassyTile<CoralwayGrass>(Type);

        TileID.Sets.CanBeClearedDuringOreRunner[Type] = true;
        Main.tileSolid[Type] = true;
        Main.tileMerge[Type][Type] = true;
        Main.tileBlockLight[Type] = true;
        Main.tileBlendAll[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileBlockLight[Type] = true;
        AddMapEntry(Color.LightSeaGreen);

    }
}

public class PinkSandTile : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Tiles.PinkSandTile.KEY;
    public override void SetStaticDefaults()
    {

        Main.tileSolid[Type] = true;
        Main.tileMerge[Type][Type] = true;
        Main.tileBlockLight[Type] = true;
        Main.tileBlendAll[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileBlockLight[Type] = true;
        AddMapEntry(Color.LightPink);
    }
}

public class ReefTile : ModTile
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Tiles.ReefTile.KEY;
    public override void SetStaticDefaults()
    {

        Main.tileSolid[Type] = true;
        Main.tileMerge[Type][Type] = true;
        Main.tileBlockLight[Type] = true;
        Main.tileBlendAll[Type] = true;
        Main.tileLighted[Type] = true;
        Main.tileBlockLight[Type] = true;
        AddMapEntry(Color.LightSkyBlue);
    }
}
