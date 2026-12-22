using System.Linq;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.Atlassing;

[Autoload(Side = ModSide.Client)]
public class AtlasPacker : ModSystem
{
    AAtlas[] _atlasses;
    public override void PostAddRecipes()
    {
        base.PostAddRecipes();
        _atlasses = ModContent.GetContent<AAtlas>().ToArray();
        for (var i = 0; i < _atlasses.Length; i++)
        {
            var atlas = _atlasses[i];
            Main.QueueMainThreadAction(() => atlas.BuildAtlas());
        }
    }
    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();

    }
}
