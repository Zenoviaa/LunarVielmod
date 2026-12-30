using Stellamod.Core.PlaceableForegroundSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stellamod.Content.Areas.Collosseum.TilesCL;

public class PlaceableDesertForeground1 : APlaceableForeground
{
    public override PlaceableForegroundDrawData GetDrawData()
    {
        return new()
        {
            TextureAsset = AssetReferences.Assets.Textures.Desert.Tiles.PlaceableDesertForeground1.Asset
        };
    }

}
