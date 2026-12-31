using ReLogic.Content;
using Stellamod.Core.CutawayHoleSystem;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Collosseum.TilesCL;

public class DesertCutawayHole : ACutawayHoleItem
{
    public override int VariantCount => 8;
    public override string Texture => AssetReferences.Assets.Textures.Desert.Tiles.DesertCutout.KEY;
    public override Asset<Texture2D> CutawayHoleTextureAsset =>
        AssetReferences.Assets.Textures.Desert.Tiles.DesertSandCaveWallCutout.Asset;
    public override Asset<Texture2D> CutawayHoleTextureOutlinerAsset =>
        AssetReferences.Assets.Textures.Desert.Tiles.DesertSandCaveWallCutoutOutliner.Asset;
}

