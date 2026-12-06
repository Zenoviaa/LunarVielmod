using Terraria.UI;

namespace Stellamod.Core.PowderSystem;

public class PowderUIState : UIState
{
    public PowderUI powderUI;
    public PowderUIState() : base()
    {

    }

    public override void OnInitialize()
    {
        powderUI = new PowderUI();
        Append(powderUI);
    }
}
