using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;


namespace Stellamod.Content.Areas.Tundra.MoonspiralTower;

public class ShrineI : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.MoonspiralTower.Tiles.ShrineI.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }
    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Structures.Cathedral.VerliasShrine>());
    }


}