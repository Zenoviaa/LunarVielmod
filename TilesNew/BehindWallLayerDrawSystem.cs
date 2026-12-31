using Stellamod.Tiles;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.TilesNew;
public static class BehindWallDrawLayerExtensions
{
    extension(WallID.Sets)
    {
        public static bool[] DecorDraw
        {
            get => BehindWallLayerDrawSystem.DecorDraw;
            set => BehindWallLayerDrawSystem.DecorDraw = value;
        }
    }
}


[Autoload(Side = ModSide.Client)]
public class BehindWallLayerDrawSystem : ModSystem
{
    //TODO THISIS A PRETTY SIZEABLE PERF BOTTLENECK: (wasting 2ms in worst cases)
    //Fix:
    //1  Clamp the bounds before we loop
    //2  Queue the points that need to be drawn not every single frame, probably every 15 frames or something
    //3. Create an ID set for if it uses this special rendering, so we can skip some checks
    //4. Atlas them like the z TIles
    //5. Register the wall data as separate from the actual mod thing itself, so we can access the data without needing a reference to it or the need to call ModContent.GetModWall

    //Alternatively, we could port all of this to the optimized z tile system, but that would take a lot of effort as we have to update the structure files
    float _batchNow;
    bool _batching;
    List<WallDrawData> _drawPoints = new();
    public static bool[] DecorDraw;
    public override void ResizeArrays()
    {
        base.ResizeArrays();
        DecorDraw = WallID.Sets.Factory.CreateBoolSet();
    }

    public readonly record struct WallDrawData(Point TilePoint, int WallType);
    public override void Load()
    {
        base.Load();
        On_Main.DoDraw_WallsAndBlacks += DrawWalls;
    }


    private void DrawWalls(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
    {
        //Draw Behind the walls
        _batchNow--;
        if (_batchNow <= 0)
        {
            Batch();
            _batchNow = 18;
        }
        if (_drawPoints.Count >= 0)
            DrawBehindWalls();
        orig(self);
        if (_drawPoints.Count >= 0)
            DrawDecorativeWalls();
    }

    void Batch()
    {

       // _batching = true;
        _drawPoints.Clear();
        Rectangle operationRect = TileUtilities.CameraTileRectangle(196);
        foreach (Point tilePoint in operationRect.Points)
        {
            var wallType = Main.tile[tilePoint].WallType;
            if (!DecorDraw[wallType])
                continue;

            _drawPoints.Add(new(tilePoint, wallType));
        }
       
    }
    private void DrawBehindWalls()
    {
        Main.tileBatch.Begin();
        foreach (var data in _drawPoints)
        {
            var tilePoint = data.TilePoint;
            var wallType = data.WallType;
            var modWall = ModContent.GetModWall(wallType);
            if (modWall is BehindDecorativeWall decorativeWall)
            {
                decorativeWall.DrawDecor(tilePoint.X, tilePoint.Y, Main.spriteBatch);
            }
        }
        Main.tileBatch.End();
    }

    private void DrawDecorativeWalls()
    {
        //Draw In Front Walls
        Main.tileBatch.Begin();
        foreach (var data in _drawPoints)
        {
            var tilePoint = data.TilePoint;
            var wallType = data.WallType;
            var modWall = ModContent.GetModWall(wallType);
            if (modWall is DecorativeWall decorativeWall)
            {
                decorativeWall.DrawDecor(tilePoint.X, tilePoint.Y, Main.spriteBatch);
            }
        }
        Main.tileBatch.End();

    }
}
