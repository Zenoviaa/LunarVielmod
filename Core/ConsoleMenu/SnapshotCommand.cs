using Terraria;

namespace Stellamod.Core.ConsoleMenu;

public class SnapshotCommand : ConsoleCommand
{
    public override string GetCommandName()
    {
        return "snapshot";
    }
    public override Arguments GetArguments()
    {
        return null;
    }

    public override bool Invoke(params string[] args)
    {
        var topLeft = Main.LocalPlayer.position.ToTileCoordinates();
        if (args.Length >= 2)
        {
            if (int.TryParse(args[0], out int width) &&
                int.TryParse(args[1], out int height) && 
                width > 0 && 
                height > 0)
            {
                MapExport.TakeSnapshotOfMap(new Rectangle(topLeft.X, topLeft.Y, width, height));
            }
        }
        else
        {

            MapExport.TakeSnapshotOfMap(new Rectangle(topLeft.X, topLeft.Y, 3096, 2048));
        }


        return true;
    }
}
