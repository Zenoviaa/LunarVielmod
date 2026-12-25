namespace Stellamod.Core.ElementalEnchantmentSystem;

public static partial class ElementalEnchanterHelper
{
    public delegate void ElementalEnchanterDrawTrail(ElementTrailParameters parameters);
    public static int EnchantmentCount => 8;
    public static readonly ElementalEnchanterDrawTrail[] TrailDrawFunctions = new ElementalEnchanterDrawTrail[]
    {
        null,
        DrawRadianceTrail,
        DrawUvilisTrail,
        DrawDeeyaTrail
    };
    public static void DrawTrail(ElementTrailParameters parameters, ElementEnchantment enchantment)
    {
        //I think the question is, should this be completely responsible for how it draws, based on the parameters
        //actually probably yeah, cause that means we can do more.
        if (enchantment == ElementEnchantment.None)
            return;
        
        var index = (int)enchantment;
        if (index >= TrailDrawFunctions.Length)
            return;

        var function = TrailDrawFunctions[index];
        if (function == null)
            return;

        function(parameters);
    }
}
