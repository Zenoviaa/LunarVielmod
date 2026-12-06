using Terraria.UI;

namespace Stellamod.Core.ItemBrowser;

public class ItemBrowserUIState : UIState
{
    public ItemBrowserWindow browser;
    public ItemBrowserUIState() : base() { }
    public override void OnInitialize()
    {
        browser = new ItemBrowserWindow();
        Append(browser);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Recalculate();
    }
}
