using Stellamod.Core.FishingHarpoonSystem;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.Items;

public class IronHarpoon : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.IronHarpoon.KEY;
    public override void SetDefaults()
    {
        Item.DefaultToFishingHarpoon(ModContent.ProjectileType<IronHarpoonHook>(), 60, 16 * 24);
        Item.shoot = ModContent.ProjectileType<IronHarpoonHook>();
        Item.autoReuse = false;
    }
}

public class IronHarpoonHook : AHarpoonProjectile
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.IronHarpoon.KEY;
}