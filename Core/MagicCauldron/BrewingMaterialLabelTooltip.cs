using Stellamod.Items;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.MagicCauldron
{
    public class BrewingMaterialLabelTooltip : GlobalItem
    {
        public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
        {
            base.ModifyTooltips(item, tooltips);
            Cauldron cauldron = ModContent.GetInstance<Cauldron>();
            if (cauldron.IsMaterial(item.type))
            {
                TooltipLine materialLine = new TooltipLine(Mod, "BrewingMaterialLabel", LangText.Common("CauldronMaterialLabel"));
                tooltips.Add(materialLine);
            }
        }
    }
}
