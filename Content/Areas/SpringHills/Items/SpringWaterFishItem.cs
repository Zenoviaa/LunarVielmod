using Stellamod.Core.FishingHarpoonSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;

namespace Stellamod.Content.Areas.SpringHills.Items;

public class SpringWaterFishItem : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.Items.SpringWaterFishItem.KEY;
    public override void SetDefaults()
    {
        Item.maxStack = Item.CommonMaxStack;
    }
}
