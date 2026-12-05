using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace Stellamod.Core.ArmorReforgeSystem;

public class ReforgeButton : UIPanel
{
    private ReforgeUISystem ReforgeSystem => ModContent.GetInstance<ReforgeUISystem>();
    public ReforgeButton()
    {
        Width.Set(48, 0f);
        Height.Set(32, 0f);
        OnLeftClick += OnButtonClick;
    }

    private void OnButtonClick(UIMouseEvent evt, UIElement listeningElement)
    {
        if (ReforgeSystem.CanReforge())
        {
            ReforgeSystem.Reforge();
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        this.QuickMouseInteraction();
        Color drawColor = Color.White;
        //Grey out when crafting won't make anything
        if (!ReforgeSystem.CanReforge())
            drawColor = drawColor.MultiplyRGB(Color.Gray);

        var btnAsset = AssetReferences.Assets.Textures.UI.Reforging.ReforgeButton.Asset;
        Rectangle frame = btnAsset.Value.GetFrame(IsMouseHovering ? 1 : 0, 2);
        Rectangle rect = GetDimensions().ToRectangle();
        rect.Location += new Point(0, (int)VectorHelper.Osc(-8f, 8f, 1f));
        float rotation = 0;
        spriteBatch.Draw(btnAsset.Value, rect, frame, drawColor, rotation, Vector2.Zero, SpriteEffects.None, 0);
    }
}