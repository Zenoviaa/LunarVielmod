using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace Stellamod.Content.Vanity;

[AutoloadEquip(EquipType.Head)]
public class IllurianWarriorHelm : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.IllurianWarriorHelm.KEY;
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
public class IllurianWarriorChestplate : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.IllurianWarriorChestplate.KEY;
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
public class IllurianWarriorGreaves : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.IllurianWarriorGreaves.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }
}