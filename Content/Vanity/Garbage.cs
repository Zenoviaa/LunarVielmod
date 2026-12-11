using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Vanity;

[AutoloadEquip(EquipType.Head)]
public class GarbageMask : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.GarbageMask.KEY;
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
public class GarbageChestplate : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.GarbageChestplate.KEY;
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
public class GarbagePants : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.GarbagePants.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }
}