using Stellamod.Core.XixianFlaskSystem;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.Riverside;

public class InsourcedBrew : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.HarmonicCoralways.Items.InsourcedBrew.KEY;
    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
    }

    public override void SetDefaults()
    {
        Item.DefaultToAccessory();
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.MaxInsourceCount++;
    }
}
