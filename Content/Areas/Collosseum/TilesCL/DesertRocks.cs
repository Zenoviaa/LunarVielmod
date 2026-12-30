using Stellamod.Core.ZTileSystem;

namespace Stellamod.Content.Areas.Collosseum.TilesCL;

public class DesertSandBiggestRock : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.DesertSandBiggestRock.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
    }
}

public class DesertSandMediumRock : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.DesertSandMediumRock.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 3;
    }
}
public class DesertSandBigRock : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.DesertSandBigRock.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 1;
    }
}
public class DesertSandSpikeRock : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.DesertSandSpikeRock.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 1;
    }
}

public class SandCastleBig : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.SandCastleBig.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 2;
    }
}


public class SandCastleSmall : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.SandCastleSmall.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 5;
    }
}

public class SandPillar : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.SandPillar.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 2;
    }
}


public class SandRock : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.SandRock.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 5;
    }
}



public class SmallSandHouse : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.SmallSandHouse.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 2;
    }
}


public class BigSandHouse : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.BigSandHouse.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 1;
    }
}



public class PottedFern : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.PottedFern.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 1;
    }
}

public class DesertTent : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.DesertTent.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 1;
    }
}
public class DesertBone : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.DesertBone.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 6;
    }
}
public class SandSpike : ZTile
{
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.SandSpike.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        drawOrigin = TileDrawOrigin.BottomUp;
        frameCount = 2;
    }
}