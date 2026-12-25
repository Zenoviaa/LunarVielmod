using Stellamod.Core.ElementalEnchantmentSystem;
using Terraria;

namespace Stellamod.Core.ConsoleMenu;

public class EnchantCommand : ConsoleCommand
{
    public override string GetCommandName()
    {
        return "enchant";
    }
    public override Arguments GetArguments()
    {
        Arguments args = new Arguments();
        args.potentialArguments.Add("radiance");
        args.potentialArguments.Add("none");
        args.potentialArguments.Add("uvilis");
        args.potentialArguments.Add("deeya");
        args.potentialArguments.Add("phantasmal");
        return args;
    }

    public override bool Invoke(params string[] args)
    {
        var type = args[1];
        var player = Main.LocalPlayer;
        switch (type)
        {
            case "none":
                player.HeldItem.ElementEnchantment = ElementEnchantment.None;
                break;
            case "radiance":
                player.HeldItem.ElementEnchantment = ElementEnchantment.Radiance;
                break;
            case "uvilis":
                player.HeldItem.ElementEnchantment = ElementEnchantment.Uvilis;
                break;
            case "deeya":
                player.HeldItem.ElementEnchantment = ElementEnchantment.Deeya;
                break;
            case "phantasmal":
                player.HeldItem.ElementEnchantment = ElementEnchantment.Phantasmal;
                break;
        }

        return true;
    }
}
