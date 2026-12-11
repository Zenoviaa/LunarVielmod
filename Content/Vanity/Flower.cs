using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace Stellamod.Content.Vanity.Flower;

[AutoloadEquip(EquipType.Head)]
public class FlowerHat : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.FlowerHat.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }
}

[AutoloadEquip(EquipType.Body)]
public class FlowerRobe : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.FlowerRobe.KEY;
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }

}

[AutoloadEquip(EquipType.Legs)]
public class FlowerPants : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.FlowerPants.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }
}