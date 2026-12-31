using ReLogic.Content;
using Stellamod.Core.DeepBackgroundSystem;

namespace Stellamod.Content.Areas.Collosseum.TilesCL;

public class DesertSandyCaveWall : APlaceableDeepCaveBackground
{
    public override Asset<Texture2D> BackgroundTextureAsset => AssetReferences.Assets.Textures.Desert.Tiles.DesertSandCaveWall.Asset;
   // public override Asset<Texture2D> BackgroundHoleTextureAsset => AssetReferences.Assets.Textures.Desert.Tiles.DesertSandCaveWallCutout.Asset;
   // public override Asset<Texture2D> BackgroundHoleOutlinerTextureAsset => AssetReferences.Assets.Textures.Desert.Tiles.DesertSandCaveWallCutoutOutliner.Asset;
    public override Asset<Texture2D> TileMaskTextureAsset => AssetReferences.Assets.Textures.Desert.Tiles.DesertRockTileMask.Asset;
    public override int VariantCount => 9;
    public override BackgroundType Type => BackgroundType.SandyDesert;
}
