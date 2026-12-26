using Stellamod.Core.Bases;
using Stellamod.Core.GunSystem;
using Stellamod.Core.IgnitersNPowders;
using Stellamod.Core.MeteorHammerSystem;
using Stellamod.Core.SwingSystem;
using Terraria;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public static partial class ElementalEnchanterHelper
{
    public delegate void ElementalEnchanterDrawTrail(ElementTrailParameters parameters);
    public static int EnchantmentCount => 8;
    public static readonly ElementalEnchanterDrawTrail[] TrailDrawFunctions = new ElementalEnchanterDrawTrail[]
    {
        null,
        DrawRadianceTrail,
        DrawUvilisTrail,
        DrawDeeyaTrail,
        null,
        DrawPhantasmalTrail
    };

    public static bool IsRanged(Item item)
    {
        if (item.IsGun)
            return true;
        if (item.IsBow)
            return true;
        if (item.IsMeteorHammer)
            return true;
        if (item.IsCard)
            return true;
        return false;
    }

    public static bool AppliesTo(ElementEnchantment elementalEnchant, Item item)
    {
        switch (item.MeleeWeaponType)
        {
            default:
                break;
            case MeleeWeaponType.Sword:
            case MeleeWeaponType.Greatsword:
            case MeleeWeaponType.Hammer:
            case MeleeWeaponType.Knives:
            case MeleeWeaponType.Scythe:
            case MeleeWeaponType.Chakrams:
                return true;
        }

        //Gun
        if (item.IsGun)
        {
            return true;
        }

        //Bow
        if (item.IsBow)
        {
            return true;
        }

        //Ball
        if (item.IsMeteorHammer)
        {
            return true;
        }

        //Cards
        if (item.IsCard)
        {
            return true;
        }

        return false;
    }

    public static void DrawTrail(ElementTrailParameters parameters, ElementEnchantment enchantment)
    {
        //I think the question is, should this be completely responsible for how it draws, based on the parameters
        //actually probably yeah, cause that means we can do more.
        if (enchantment == ElementEnchantment.None)
            return;

        var index = (int)enchantment;
        if (index >= TrailDrawFunctions.Length)
            return;

        var function = TrailDrawFunctions[index];
        if (function == null)
            return;

        function(parameters);
    }
}
