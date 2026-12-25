using Terraria;

namespace Stellamod.Core.ElementalEnchantmentSystem;

public static class ElementalEnchanterExtensions
{
    extension(Item item)
    {
        public ElementEnchantment ElementEnchantment
        {
            get
            {
                if(item.TryGetGlobalItem<ElementalEnchanterGlobalItem>(out var gItem))
                {
                    return gItem.elementEnchantment;
                }
                return ElementEnchantment.None;
            }
            set
            {
                if (item.TryGetGlobalItem<ElementalEnchanterGlobalItem>(out var gItem))
                {
                    gItem.elementEnchantment = value;
                }
            }
        }
    }
}
