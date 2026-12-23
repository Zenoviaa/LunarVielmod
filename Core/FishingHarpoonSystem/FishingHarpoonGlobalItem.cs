using Stellamod.Core.NPCHelpers;
using Stellamod.Core.Rendering.RTs;
using Stellamod.Core.ZTileSystem;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Stellamod.Core.FishingHarpoonSystem;

public class FishingHarpoonGlobalItem : GlobalItem
{
    public override bool InstancePerEntity => true;
    public bool isAHarpoon;
    public override bool CanShoot(Item item, Player player)
    {
        if (isAHarpoon && player.wet)
            return false;
        return base.CanShoot(item, player);
    }

    public override bool Shoot(Item item,
        Player player,
        EntitySource_ItemUse_WithAmmo source,
        Vector2 position,
        Vector2 velocity,
        int type,
        int damage,
        float knockback)
    {
        if (isAHarpoon)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }
        return base.Shoot(item, player, source, position, velocity, type, damage, knockback);
    }
}
