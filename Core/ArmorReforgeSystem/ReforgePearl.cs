using ReLogic.Content;
using Stellamod.Content.CommonMaterials;
using Stellamod.Core.Utilities;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Stellamod.Core.ArmorReforgeSystem;

public class ReforgePearl : UIPanel
{
    int _glisteningPearlType;
    public ReforgePearl()
    {
        Width.Set(96, 0f);
        Height.Set(96, 0f);
    }

    public override void OnInitialize()
    {
        base.OnInitialize();
        _glisteningPearlType = ModContent.ItemType<GlisteningPearl>();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {

        this.QuickMouseInteraction();
        Player player = Main.LocalPlayer;
        int count = player.CountItem(_glisteningPearlType);
        Rectangle rect = GetDimensions().ToRectangle();

        var pearlTextureAsset = AssetReferences.Assets.Textures.UI.Reforging.Pearl.Asset;
        var pearlSlotTextureAsset = AssetReferences.Assets.Textures.UI.Reforging.GlisteningPearlSlot.Asset;

        spriteBatch.Draw(pearlSlotTextureAsset.Value, rect, null, Color.White, 0, Vector2.Zero, SpriteEffects.None, 0);
        spriteBatch.Draw(pearlTextureAsset.Value, rect.TopLeft() + new Vector2(48), null, Color.White, 0,
            pearlTextureAsset.Value.Size() * 0.5f, 1f, SpriteEffects.None, 0);

        ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value, count.ToString(),
            rect.TopLeft() + new Vector2(48), Color.White, 0f, Vector2.Zero, new Vector2(1f), -1f, 1f);

    }
}