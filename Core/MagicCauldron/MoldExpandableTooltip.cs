using Stellamod.Core.Tooltips;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.MagicCauldron;

public class MoldExpandableTooltip : AbstractExpandingTooltip
{
    public override void ModifyExpandableTooltips(Item item, List<TooltipLine> lines)
    {
        if (item.GetGlobalItem<MoldGlobalItem>().isMold)
        {
            TooltipLine moldLine = new TooltipLine(Mod, "MoldHelpingText", LangText.Common("CauldronMoldHelp"));
            lines.Add(moldLine);
        }
    }
}
