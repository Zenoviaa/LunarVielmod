using Microsoft.Xna.Framework;
using Stellamod.UI;
using Terraria;
using Terraria.GameContent.UI.Elements;

namespace Stellamod.Common.StructureSelector
{
    public class SaveStructureUI : UIPanel
    {
        private SaveStructureButton _saveStructureButton;
        private UIInputTextField _textBox;

        public const int width = 480;
        public const int height = 155;

        public int RelativeLeft => Main.screenWidth / 2 - width / 2;
        public int RelativeTop => Main.screenHeight / 2 - height / 2;
        public string FileName => _textBox.Text;
        public UIInputTextField Textbox => _textBox;
        public SaveStructureUI() : base()
        {
            _saveStructureButton = new SaveStructureButton();
            _textBox = new UIInputTextField("SavedStruct");
        }

        public override void OnInitialize()
        {
            base.OnInitialize();
            Width.Pixels = 420;
            Height.Pixels = 48 * 16;
            Left.Pixels = RelativeLeft;
            Top.Pixels = RelativeTop;
            BackgroundColor = Color.Transparent;
            BorderColor = Color.Transparent;

            _saveStructureButton.Width.Pixels = 16;
            _saveStructureButton.Height.Pixels = 16;
            _saveStructureButton.Left.Pixels = 320;
            _saveStructureButton.Top.Pixels = 8;
            Append(_textBox);
            Append(_saveStructureButton);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            //Constantly lock the UI in the position regardless of resolution changes
            Left.Pixels = RelativeLeft;
            Top.Pixels = RelativeTop;
            _textBox.Width.Pixels = Width.Pixels;
            _textBox.Height.Pixels = 32;

        }

    }
}
