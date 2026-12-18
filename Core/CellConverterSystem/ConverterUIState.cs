using Terraria.UI;

namespace Stellamod.Core.CellConverterSystem
{
    public class ConverterUIState : UIState
    {
        public ConverterUI converterUI;
        public ConverterUIState() : base()
        {

        }

        public override void OnInitialize()
        {
            converterUI = new ConverterUI();
            Append(converterUI);
        }
    }
}
