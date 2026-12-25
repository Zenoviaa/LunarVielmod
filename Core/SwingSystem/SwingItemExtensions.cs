using Stellamod.Core.Bases;
using Terraria;

namespace Stellamod.Core.SwingSystem
{
    public static class SwingItemExtensions
    {
        extension (Item item)
        {
            public MeleeWeaponType MeleeWeaponType
            {
                get
                {
                    if (item.ModItem is BaseSwingItemV2 swingItem)
                        return swingItem.meleeWeaponType;
                    return MeleeWeaponType.None;
                }
                set
                {
                    if (item.ModItem is BaseSwingItemV2 swingItem)
                    {
                        swingItem.meleeWeaponType = value;
                    }

                }
            }
        }
    }
}
