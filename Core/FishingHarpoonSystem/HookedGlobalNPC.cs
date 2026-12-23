using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.FishingHarpoonSystem;

public class HookedGlobalNPC : GlobalNPC
{
    public static int HookedBuffType
    {
        get
        {
            if (field == 0)
                field = ModContent.BuffType<Hooked>();
            return field;
        }
    }
    public override bool PreAI(NPC npc)
    {

        return base.PreAI(npc);
    }
}
