using Stellamod.Content.Areas.SpringHills.Items;
using Stellamod.Core.FishingHarpoonSystem;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills.NPCsSH;

public class SpringWaterFish : ASimpleFish
{
    public override string Texture => AssetReferences.Assets.Textures.SpringHills.NPCs.SpringWaterFish.KEY;
    public override IEnumerable<Item> GetFishingLoot()
    {
        yield return new Item(ModContent.ItemType<SpringWaterFishItem>(), 1);
    }
}
