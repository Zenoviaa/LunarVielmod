using Terraria.ModLoader;

namespace Stellamod.Content.Vanity;

[AutoloadEquip(EquipType.Head)]
public class GnomeHat : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.GnomeHat.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.vanity = true;
    }
}
[AutoloadEquip(EquipType.Body)]
public class GnomeCoat : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.GnomeCoat.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.vanity = true;
    }
}
[AutoloadEquip(EquipType.Legs)]
public class GnomeLegs : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.Vanity.GnomeLegs.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.vanity = true;
    }
}
