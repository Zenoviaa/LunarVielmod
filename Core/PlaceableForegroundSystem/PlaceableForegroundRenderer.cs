using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core.PlaceableForegroundSystem;

[Autoload(Side = ModSide.Client)]
public class PlaceableForegroundRenderer : ModSystem
{
    public static readonly List<PlaceableForegroundData> ActiveForegrounds = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += PrepareForegrounds;
        On_Main.DrawInfernoRings += RenderOverWater;
    }

    private void RenderOverWater(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        orig(self);
        DrawForeground();
    }

    private void DrawForeground()
    {
        if (ActiveForegrounds.Count <= 0)
            return;
        var sb = Main.spriteBatch;
        using (sb.Ctx(sb.Parameters))
        {
            for (var i = 0; i < ActiveForegrounds.Count; i++)
            {
                var data = ActiveForegrounds[i];
                var drawData = ForegroundLoader.Foregrounds[data.Type].GetDrawData();
                var drawer = SpritebatchDrawer.FromTextureWhite(drawData.TextureAsset);
                drawer.worldPosition = data.Start.ToWorldCoordinates();

                var diff = drawer.worldPosition - Main.LocalPlayer.Center;
                drawer.worldPosition += diff * 0.2f;
                drawer.BottomCenterOrigin();
                sb.Draw(drawer);
            }
        }
    }

    private void PrepareForegrounds(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;

        if (Main.GameUpdateCount % 15 == 0)
        {
            Rebuild();
        }
    }

    public void Rebuild()
    {
        ActiveForegrounds.Clear();
        var rect = TileUtilities.CameraTileRectangle(666);
        for (var y = rect.Top; y < rect.Bottom; y++)
        {
            for (var x = rect.Left; x < rect.Right; x++)
            {
                QueueRender(x, y);
            }
        }
    }


    public void QueueRender(int i, int j)
    {
        Point tile = new(i, j);
        if (!PlaceableForegrounds.Instance.Data.ContainsKey(tile))
            return;

        ActiveForegrounds.Add(PlaceableForegrounds.Instance.Data[tile]);
    }
}
