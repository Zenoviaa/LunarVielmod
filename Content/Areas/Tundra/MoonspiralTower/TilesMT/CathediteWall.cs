
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Tundra.MoonspiralTower;

public class CathediteWall : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.MoonspiralTower.Tiles.CathediteWall.KEY;
    public override void SetStaticDefaults()
    {
        // Tooltip.SetDefault("cathedite Wall");
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 400;
    }
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableWall(ModContent.WallType<Tiles.CathediteWallTile>());
    }
}