using System.Collections.Generic;
using Terraria.ModLoader;

namespace Stellamod.Core;

public readonly record struct ConstellationData(Vector2[] Offsets);
public class ConstellationSystem : ModSystem
{
    public static readonly List<ConstellationData> Constellations = new();
    public override void SetupContent()
    {
        base.SetupContent();
        Constellations.Clear();
    }

    public override void SetStaticDefaults()
    {
        base.SetStaticDefaults();

        RegisterConstellation(new()
        {
            Offsets = new Vector2[]
            {
                new Vector2(4, 90),
                new Vector2(16, 169),
                new Vector2(75, 185),
                new Vector2(117, 103),
                new Vector2(194, 96),
                new Vector2(250 ,55),
                new Vector2(286, 4)
            }
        });
    }
    public static List<ConstellationData> NewConstellations(int num)
    {
        List<ConstellationData> constellations = new();
        for(var n = 0; n < num; n++)
        {
            constellations.Add(Constellations[MRand.Next(0, Constellations.Count)]);
        }
        return constellations;
    }
    public static void RegisterConstellation(ConstellationData data)
    {
        Constellations.Add(data);
    }
}
