using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace Stellamod.Content.Vanity;


[AutoloadEquip(EquipType.Head)]
public class WitchenHat : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.WitchenHat.KEY;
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

[AutoloadEquip(EquipType.Body)]
public class WitchenRobe : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.WitchenRobe.KEY;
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
public class WitchenPants : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.WitchenPants.KEY;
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