using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Stellamod.Helpers;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Stellamod.Core.MagicSystem.UI
{
    public class InventoryBackground : UIElement
    {
        private readonly float _scale;
        public InventoryBackground(float scale = 1f)
        {
            _scale = scale;

            Width.Set(428, 0f);
            Height.Set(236, 0f);
            drawColor = Color.White;
        }
        public Asset<Texture2D> BackgroundAsset => AssetReferences.Assets.Textures.UI.MagicSystem.InventoryPanel.Asset;
        public Color drawColor;
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            float oldScale = Main.inventoryScale;
            Main.inventoryScale = _scale;
            Rectangle rectangle = GetDimensions().ToRectangle();

            //Draw Backing
            Vector2 pos = rectangle.TopLeft();

            //Draw the background and then draw the item icon
            Texture2D value = BackgroundAsset.Value;
            spriteBatch.Draw(value, rectangle.TopLeft(), null, drawColor, 0f, default(Vector2), _scale, SpriteEffects.None, 0f);
            Main.inventoryScale = oldScale;
        }
    }
}
