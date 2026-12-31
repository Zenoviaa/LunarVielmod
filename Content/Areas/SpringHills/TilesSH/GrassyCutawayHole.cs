using ReLogic.Content;
using Stellamod.Core.CutawayHoleSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class GrassyCutawayHole : ACutawayHoleItem
{
    public override int VariantCount => 9;
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringHillsCutout.KEY;
    public override Asset<Texture2D> CutawayHoleTextureAsset => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutout.Asset;
    public override Asset<Texture2D> CutawayHoleTextureOutlinerAsset => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringCaveHoleWallCutoutOutliner.Asset;
}
