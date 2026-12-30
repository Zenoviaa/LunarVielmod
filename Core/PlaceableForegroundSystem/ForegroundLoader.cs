using System.Linq;
using Terraria.ModLoader;

namespace Stellamod.Core.PlaceableForegroundSystem;

public class ForegroundLoader : ModSystem
{
    public static APlaceableForeground[] Foregrounds;
    public override void PostAddRecipes()
    {
        base.PostAddRecipes();
        Foregrounds = ModContent.GetContent<APlaceableForeground>().ToArray();
        for (var i = 0; i < Foregrounds.Length; i++)
        {
            Foregrounds[i].Type = i;
        }
    }
    public static int GetForegroundType(string name) => Find(name).Type;
    public static string GetForegroundName(int type) => Foregrounds[type].Name;
    public static int ForegroundType<T>() where T : APlaceableForeground
    {
        return ModContent.GetInstance<T>().Type;
    }

    public static APlaceableForeground Find(string name)
    {
        foreach (var foreground in Foregrounds)
        {
            if (foreground.Name == name)
                return foreground;
        }
        return null;
    }
}
