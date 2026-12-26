using Stellamod.Core.Tooltips;
using Stellamod.Items;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.MagicCauldron
{
    public class BrewingMaterialExpandableTooltip : AbstractExpandingTooltip
    {
        public override void ModifyExpandableTooltips(Item item, List<TooltipLine> lines)
        {
            Cauldron cauldron = ModContent.GetInstance<Cauldron>();
            if (cauldron.IsMaterial(item.type))
            {
                TooltipLine materialLine = new TooltipLine(Mod, "BrewingMaterialHelpingText", LangText.Common("CauldronMaterialHelp"));
                lines.Add(materialLine);
            }
        }
    }
}
