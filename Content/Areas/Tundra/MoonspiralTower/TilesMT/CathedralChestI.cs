using Stellamod.Tiles.Structures.Cathedral;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;


namespace Stellamod.Content.Areas.Tundra.MoonspiralTower;

public class CathedralChestI : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.MoonspiralTower.Tiles.CathedralChestI.KEY;
    public override void SetStaticDefaults()
    {
        // DisplayName.SetDefault("Cathedral Chest");
        // Tooltip.SetDefault("A chest dedicated to the empress of the moon Verlia");

        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<CathedralChest>());
        Item.placeStyle = 1; // Use this to place the chest in its locked style
    }

    // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.

}