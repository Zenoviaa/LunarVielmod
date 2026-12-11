using Stellamod.Buffs;
using Stellamod.Helpers;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Vanity;

[AutoloadEquip(EquipType.Head)]
public class EldritchianHood : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.EldritchianHood.KEY;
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
public class EldritchianCloak : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.EldritchianCloak.KEY;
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
public class EldritchianLegs : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.EldritchianLegs.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.vanity = true;
    }

}