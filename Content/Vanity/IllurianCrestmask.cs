using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace Stellamod.Content.Vanity;

[AutoloadEquip(EquipType.Head)]
public class IllurianCrestmask : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.IllurianCrestmask.KEY;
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
public class IllurianCrestplate : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.IllurianCrestplate.KEY;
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
public class IllurianCrestpants : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.IllurianCrestpants.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }
}