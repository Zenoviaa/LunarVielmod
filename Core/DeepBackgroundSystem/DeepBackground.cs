using Stellamod.Content.Areas.SpringHills.TilesSH;
using Stellamod.Core.BackgroundRendering;
using Stellamod.Core.Pixelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.DeepBackgroundSystem;

[Autoload(Side = ModSide.Client)]
public class DeepBackgroundRenderer : ModSystem
{
    public static readonly List<DeepBackgroundData> DeepBackgroundsToRnder = new();
    public static APlaceableDeepCaveBackground[] PlaceableBackgrounds;
    public static int[] TypeToBackground;
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += PrepareCaveBackgrounds;
    }

    public override void PostAddRecipes()
    {
        base.PostAddRecipes();
        var backgrounds = ModContent.GetContent<ABackground>().ToArray();
        var placeableBackgrounds = new List<APlaceableDeepCaveBackground>();
        foreach(var bg in backgrounds)
        {
            if(bg is APlaceableDeepCaveBackground deepCaveBG)
            {
                placeableBackgrounds.Add(deepCaveBG);
            }
        }
        PlaceableBackgrounds = placeableBackgrounds.ToArray();
    }

    private void PrepareCaveBackgrounds(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
        if (Main.GameUpdateCount % 6 == 0)
        {
            DeepBackgroundsToRnder.Clear();
            var rect = TileUtilities.CameraTileRectangle(666);
            for (var y = rect.Top; y < rect.Bottom; y++)
            {
                for (var x = rect.Left; x < rect.Right; x++)
                {
                    QueueRender(x, y);
                }
            }

            for (var i = 0; i < PlaceableBackgrounds.Length; i++)
            {
                var bg = PlaceableBackgrounds[i];
                bg.SetTileMask(DeepBackgroundsToRnder);
            }
        }
    }

    public void QueueRender(int i, int j)
    {
        Point tile = new(i, j);
        if (!DeepBackgrounds.Instance.Data.ContainsKey(tile))
            return;

        var data = DeepBackgrounds.Instance.Data[tile];
        DeepBackgroundsToRnder.Add(data);
        //SpringVinesToRender.Add(SpringVines.Instance.Data[tile]);
    }
}
