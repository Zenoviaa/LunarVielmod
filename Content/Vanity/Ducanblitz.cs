using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Vanity;


[AutoloadEquip(EquipType.Head)]
public class DucanblitzCap : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.DucanblitzCap.KEY;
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
public class DucanblitzBreastplate : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.DucanblitzBreastplate.KEY;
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
public class DucanblitzThighs : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.DucanblitzThighs.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }

}