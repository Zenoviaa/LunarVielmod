
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Tundra.MoonspiralTower;

public class GovheilCastleBlock : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.MoonspiralTower.Tiles.GovheilCastleBlock.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;
    }
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.GovheilCastleTile>());
    }

}