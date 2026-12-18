using ReLogic.Content;
using Stellamod.Content.CommonMaterials;
using Stellamod.Helpers;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.TilesSH;

public class SpringTree : ModTree
{

    public override TreePaintingSettings TreeShaderSettings => new TreePaintingSettings
    {
        UseSpecialGroups = true,
        SpecialGroupMinimalHueValue = 11f / 72f,
        SpecialGroupMaximumHueValue = 0.25f,
        SpecialGroupMinimumSaturationValue = 0.88f,
        SpecialGroupMaximumSaturationValue = 1f
    };

    public override void SetStaticDefaults() => GrowsOnTileId = new int[] { ModContent.TileType<SpringGrass>() };
    public override int CreateDust() => 22;
    public override int DropWood() => ModContent.ItemType<Ivythorn>();
    public override Asset<Texture2D> GetTexture() => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringTree.Asset;//ModContent.Request<Texture2D>(this.GetType().DirectoryHere() + "/SpringTree");
    public override Asset<Texture2D> GetTopTextures() => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringTree_Top.Asset;
    public override Asset<Texture2D> GetBranchTextures() => AssetReferences.Assets.Textures.SpringHills.Tiles.SpringTree_Branches.Asset;

    public override int SaplingGrowthType(ref int style)
    {
        style = 0;
        return ModContent.TileType<SpringTreeSapling>();
    }

    public override void SetTreeFoliageSettings(int i, int j, Tile tile, int xoffset, ref int treeFrame, int floorY, ref int topTextureFrameWidth, ref int topTextureFrameHeight)
    {
        base.SetTreeFoliageSettings(i, j, tile, xoffset, ref treeFrame, floorY, ref topTextureFrameWidth, ref topTextureFrameHeight);
        topTextureFrameWidth = 142;
        topTextureFrameHeight = 114;
    
        floorY = 2;
    }
}