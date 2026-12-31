using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.CutawayHoleSystem;

public abstract class ACutawayHoleItem : ModItem
{
    public abstract Asset<Texture2D> CutawayHoleTextureOutlinerAsset { get; }
    public abstract Asset<Texture2D> CutawayHoleTextureAsset { get; }
    public abstract int VariantCount { get; }
    public int FrameToPlace;
    public int CutawayType { get; set; }
    public int TypeToPlace
    {
        get
        {
            return CutawayHoleLoader.GetItemType(Name);
        }
    }
    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.useTurn = true;
        Item.autoReuse = true;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useAnimation = Item.useTime = 15;
    }


    public override bool AltFunctionUse(Player player)
    {
        return true;
    }

    public override bool? UseItem(Player player)
    {
        if(Main.myPlayer == player.whoAmI)
        {
            if (player.altFunctionUse == 2)
            {
                FrameToPlace++;
                FrameToPlace %= VariantCount;
            }
            else
            {
                float mouseX = Main.MouseWorld.X;
                float mouseY = Main.MouseWorld.Y;//(int)(Main.MouseWorld.Y / 16);

                Vector2 proposedPosition = new Vector2(mouseX, mouseY);
                CutawayHoleSystem.Instance.PlaceStamp(proposedPosition.ToTileCoordinates(), new CutawayHoleData(
                    proposedPosition.ToTileCoordinates(),
                    (byte)TypeToPlace,
                    (byte)FrameToPlace));
            }

        }

        return true;
    }
}
