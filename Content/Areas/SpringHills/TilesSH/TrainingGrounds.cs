using Stellamod.Tiles;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class TargetBoard1Item : DecorativeWallItem
{

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.createWall = ModContent.WallType<TargetBoard1>();
    }
}

public class TargetBoard1 : DecorativeWall
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.TargetBoard1_S.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        StructureColor = BackgroundColor;
    }
}

public class FrontTargetBoardItem : DecorativeWallItem
{
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.createWall = ModContent.WallType<FrontTargetBoard>();
    }
}

public class FrontTargetBoard : DecorativeWall
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.FrontTargetBoard_S.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        StructureColor = BackgroundColor;
    }
}

public class RedRoseItem : DecorativeWallItem
{
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.createWall = ModContent.WallType<RedRose>();
    }
}

public class RedRose : DecorativeWall
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.RedRose_S.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        StructureColor = BackgroundColor;
    }
}
