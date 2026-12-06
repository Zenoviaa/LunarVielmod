using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI;

namespace Stellamod.Core.CellConverterSystem
{
    public class ConverterCrystal : UIPanel
    {
        public ConverterCrystal()
        {
            Width.Set(62, 0f);
            Height.Set(70, 0f);
            OnLeftClick += OnButtonClick;
        }

        private void OnButtonClick(UIMouseEvent evt, UIElement listeningElement)
        {
            CellConverterUISystem uiSystem = ModContent.GetInstance<CellConverterUISystem>();
            if (uiSystem.CanSwap())
            {
                uiSystem.CellConvert();
            }
            // We can do stuff in here!
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();
            Point point = new Point((int)dimensions.X, (int)dimensions.Y);
            Texture2D textureToDraw;
            if (IsMouseHovering)
            {
                textureToDraw = AssetReferences.Assets.Textures.UI.CellConverter.CrystalSelected.Asset.Value;
            }
            else
            {
                textureToDraw = AssetReferences.Assets.Textures.UI.CellConverter.Crystal.Asset.Value;// ModContent.Request<Texture2D>($"{CellConverterUISystem.RootTexturePath}Crystal").Value;
            }
            bool contains = ContainsPoint(Main.MouseScreen);
            if (contains && !PlayerInput.IgnoreMouseInterface)
            {
                Main.LocalPlayer.mouseInterface = true;
            }
            Color drawColor = Color.White;
            CellConverterUISystem uiSystem = ModContent.GetInstance<CellConverterUISystem>();

            //Grey out when crafting won't make anything
            if (!uiSystem.CanSwap())
                drawColor = drawColor.MultiplyRGB(Color.Gray);

            Rectangle rect = new Rectangle(point.X, point.Y, textureToDraw.Width, textureToDraw.Height);
            rect.Location += new Point(0, (int)VectorHelper.Osc(-8f, 8f, 1f));
            float rotation = 0;


            spriteBatch.Draw(textureToDraw, rect, null, drawColor, rotation, Vector2.Zero, SpriteEffects.None, 0);
        }
    }
}
