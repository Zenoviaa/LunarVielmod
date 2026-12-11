using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.BossTracking;

public class Flawless : ModBuff
{
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();
        BuffID.Sets.TimeLeftDoesNotDecrease[Type] = true;
    }
    public override void Update(Player player, ref int buffIndex)
    {
        base.Update(player, ref buffIndex);
        if (NPC.AnyDanger())
            return;
        player.DelBuff(buffIndex);
    }
}