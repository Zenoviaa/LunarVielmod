namespace Stellamod.Core.Utilities;

public readonly partial record struct TriColorPalette(Color primaryColor, Color secondaryColor, Color accent)
{
    public static readonly TriColorPalette Icey = new TriColorPalette(Color.White, Color.SkyBlue, Color.Aqua);
    public static readonly TriColorPalette Fiery = new TriColorPalette(Color.Gold, Color.OrangeRed, Color.DarkRed);
    public static readonly TriColorPalette Bloody = new TriColorPalette(Color.DarkRed, Color.DarkBlue, Color.Black);
    public static readonly TriColorPalette Health = new TriColorPalette(Color.Red, Color.DarkRed, Color.Black);
    public static readonly TriColorPalette Silver = new TriColorPalette(Color.Silver, Color.DarkGray, Color.DarkBlue);
    public static readonly TriColorPalette Foresty = new TriColorPalette(Color.LightGreen, Color.DarkGreen, Color.RosyBrown);
    public static readonly TriColorPalette Moonly = new TriColorPalette(Color.SkyBlue, Color.Aqua, Color.Violet);
    public static readonly TriColorPalette Rosy = new TriColorPalette(Color.LightPink, Color.Coral, Color.DarkViolet);
    public static readonly TriColorPalette BlueBerry = new TriColorPalette(Color.Blue, Color.DarkBlue, Color.Violet);
}
