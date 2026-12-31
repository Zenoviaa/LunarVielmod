using ReLogic.Content;
using Stellamod.Core.DeepBackgroundSystem;
using Stellamod.Core.PlaceableForegroundSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class DeepCaveSpringBackground : APlaceableDeepCaveBackground
{
    public override Asset<Texture2D> BackgroundTextureAsset => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWall.Asset;
  //  public override Asset<Texture2D> BackgroundHoleTextureAsset => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
   // public override Asset<Texture2D> BackgroundHoleOutlinerTextureAsset => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutoutOutliner.Asset;
    public override Asset<Texture2D> TileMaskTextureAsset => AssetReferences.Assets.Textures.Desert.Tiles.DesertRockTileMask.Asset;
    public override int VariantCount => 9;
    public override BackgroundType Type => BackgroundType.SpringCaves;
}
