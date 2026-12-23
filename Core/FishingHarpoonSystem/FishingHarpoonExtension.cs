using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.FishingHarpoonSystem;

public static class FishingHarpoonExtension
{

    extension(NPCID.Sets)
    {
        public static bool[] SwimmingFish => SwimmingFishSet.SwimmingFish;
    }

    extension(Item item)
    {
        public bool IsAHarpoon
        {
            get
            {
                if (item.TryGetGlobalItem<FishingHarpoonGlobalItem>(out var harpoon))
                {
                    return harpoon.isAHarpoon;
                }
                return false;
            }
            set
            {
                if (item.TryGetGlobalItem<FishingHarpoonGlobalItem>(out var harpoon))
                {
                    harpoon.isAHarpoon = value;
                }
            }
        }
    }

    public static void DefaultToFishingHarpoon(this Item item, int harpoonProjType, int reelTime, float throwDistance)
    {
        item.DamageType = DamageClass.Ranged;
        item.damage = 9;
        item.useStyle = ItemUseStyleID.Shoot;
        item.noUseGraphic = true;
        item.noMelee = true;

        item.shootSpeed = throwDistance;
        item.useTime = item.useAnimation = reelTime;
        item.channel = true;

        if (item.TryGetGlobalItem<FishingHarpoonGlobalItem>(out var fishingHarpoon))
        {
            fishingHarpoon.isAHarpoon = true;
        }
    }
}
