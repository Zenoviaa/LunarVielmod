
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;


namespace Stellamod.Content.Areas.Tundra.MoonspiralTower;

public class FlowerMultiI : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.MoonspiralTower.Tiles.FlowerMultiI.KEY;
    public override void SetStaticDefaults()
    {
        // Tooltip.SetDefault("Flowa");
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 400;
    }
    public override void SetDefaults()
    {
    
        Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Structures.Cathedral.FlowerMulti>());
    }
}