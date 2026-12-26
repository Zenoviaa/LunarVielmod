using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.MagicCauldron;

public class MoldGlobalItem : GlobalItem
{
    public override bool InstancePerEntity => true;
    public bool isMold;
}
