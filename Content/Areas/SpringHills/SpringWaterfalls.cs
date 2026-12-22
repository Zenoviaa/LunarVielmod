using Stellamod.Core.Pixelation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.SpringHills;

public readonly record struct SpringWaterfall(Point Start, float Height);
[Autoload(Side = ModSide.Client)]
public class SpringWaterfalls : ModSystem
{
    public static float waterfallAlpha;
    public static readonly List<SpringWaterfall> Waterfalls = new();
    public override void Load()
    {
        base.Load();
        On_Main.CheckMonoliths += RenderWaterfalls;
        On_Main.RenderTiles += FindWaterfallPoints;
    }

    private void FindWaterfallPoints(On_Main.orig_RenderTiles orig, Main self)
    {
        orig(self);
        Waterfalls.Clear();
        if (!Main.LocalPlayer.ZoneNormalUnderground)
            return;
        var rect = TileUtilities.CameraTileRectangle(768);
        foreach(Point point in rect.Points)
        {
            var tile = Main.tile[point];

            //Tile above needs to be air
            var tileAbove = Main.tile[point + new Point(0, -1)];
            if (tileAbove.HasTile || tileAbove.LiquidAmount > 0)
                continue;
            
            //Current tile needs to have a water
            if (tile.LiquidAmount <= 0)
                continue;

            var hash = point.GetHashCode();
            var osc = ExtraMath.Osc(0f, 1f, 0, hash);
            if (osc > 0.01f)
                continue;

            var goToCeiling = TileUtilities.FindCeiling(point.X, point.Y, 64);
            var top = goToCeiling.Item1.ToWorldCoordinates();
            var bottom = point.ToWorldCoordinates();
            var d = Vector2.Distance(top, bottom);
            Waterfalls.Add(new(goToCeiling.Item1, d + 4));
        }
    }

    private void RenderWaterfalls(On_Main.orig_CheckMonoliths orig)
    {
        orig();
        if (Main.gameMenu)
            return;
        if (Waterfalls.Count <= 0)
            return;
        PixelationManager.QueueSpritebatchDrawAction(DrawFalls, DrawLayer.BehindTiles);
    }

    public override void PostUpdateEverything()
    {
        base.PostUpdateEverything();
        var targetAlpha = 0f;
        if (Main.LocalPlayer.ZoneNormalUnderground)
        {
            targetAlpha = 0.2f;
        }
        waterfallAlpha = MathHelper.Lerp(waterfallAlpha, targetAlpha, 0.1f);
    }
    void DrawFalls(SpriteBatch sb, Vector2 sp)
    {
        var pass = AssetReferences.Assets.Effects.Generic.SpringWaterfall.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Apply();
        using(sb.Ctx(sb.Parameters with {  samplerState = SamplerState.PointWrap, effect = pass.Shader }))
        {
            foreach (var wf in Waterfalls)
            {
                var pos = wf.Start.ToWorldCoordinates();
                var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.Textures.SpringHills.Tiles.SpringWaterfall.Asset);
                drawer.TopCenterOrigin();
                drawer.worldPosition = pos;
                drawer.sourceRect = new Rectangle(0, 0, 22, (int)wf.Height);
                drawer.color = Color.White * waterfallAlpha;
                sb.Draw(drawer);
            }
        }
    }
}
