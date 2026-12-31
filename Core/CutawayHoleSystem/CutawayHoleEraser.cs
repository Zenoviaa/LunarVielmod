using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.CutawayHoleSystem;

public class CutawayHoleEraser : ModItem
{
    public override string Texture => AssetReferences.Assets.Textures.UI.DevTools.HoleEraser.KEY;
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.useTurn = true;
        Item.autoReuse = true;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useAnimation = Item.useTime = 32;
    }

    public override bool? UseItem(Player player)
    {
        if (Main.myPlayer == player.whoAmI)
        {
            float mouseX = Main.MouseWorld.X;
            float mouseY = Main.MouseWorld.Y;//(int)(Main.MouseWorld.Y / 16);

            Vector2 proposedPosition = new Vector2(mouseX, mouseY);
            CutawayHoleSystem.Instance.KillStamp(proposedPosition.ToTileCoordinates());
        }
        return true;
    }
}
