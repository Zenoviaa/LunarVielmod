using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.Items;

public class SpringWaterFishItem : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.SpringWaterFishItem.KEY;
    public override void SetDefaults()
    {
        Item.maxStack = Item.CommonMaxStack;
    }
}
public class GreenFinItem : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.GreenFinItem.KEY;
    public override void SetDefaults()
    {
        Item.maxStack = Item.CommonMaxStack;
    }
}
public class ScaredyBlueFishItem : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.ScaredyBlueFishItem.KEY;
    public override void SetDefaults()
    {
        Item.maxStack = Item.CommonMaxStack;
    }
}
