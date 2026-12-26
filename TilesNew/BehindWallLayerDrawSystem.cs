using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.TilesNew;

public interface IDrawBehindWall
{
    void DrawBehindWall(int i, int j, SpriteBatch spriteBatch);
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
    private int TileDrawWidth => Main.screenWidth * 2 / 16;
    private int TileDrawHeight => Main.screenHeight * 2 / 16;
    public override void Load()
    {
        base.Load();
        On_Main.DoDraw_WallsAndBlacks += DrawWalls;
    }


    private void DrawWalls(On_Main.orig_DoDraw_WallsAndBlacks orig, Main self)
    {
        //Draw Behind the walls
       
        DrawBehindWalls();
        orig(self);
        DrawDecorativeWalls();
    }

    private void DrawBehindWalls()
    {     
        //HOW TO OPTIMIZE THIS:

        Main.tileBatch.Begin();
        int width = TileDrawWidth;
        int height = TileDrawHeight;
        Point bottomLeft = Main.Camera.Center.ToTileCoordinates() - new Point(width / 2, height / 2);
        int left = bottomLeft.X;
        int right = left + width;
        int bottom = bottomLeft.Y;
        int top = bottom + height;
        for (int x = left; x < right; x++)
        {
            if (x < 0)
                continue;
            if (x >= Main.maxTilesX)
                continue;
            for (int y = bottom; y < top; y++)
            {
                if (y >= Main.maxTilesY)
                    continue;
                if (y < 0)
                    continue;

                Tile tile = Main.tile[x, y];
                if (tile.WallType == WallID.None)
                    continue;
      
                ModWall modWall = ModContent.GetModWall(tile.WallType);
                if (modWall == null)
                    continue;
                
                if (modWall is BehindDecorativeWall decorativeWall)
                {
                    decorativeWall.DrawDecor(x, y, Main.spriteBatch);
    
                   
                }
            }
        }
        Main.tileBatch.End();
    }

    private void DrawDecorativeWalls()
    {

  
        //Draw In Front Walls
        Main.tileBatch.Begin();
        int width = TileDrawWidth;
        int height = TileDrawHeight;
        Point bottomLeft = Main.Camera.Center.ToTileCoordinates() - new Point(width / 2, height / 2);
        int left = bottomLeft.X;
        int right = left + width;
        int bottom = bottomLeft.Y;
        int top = bottom + height;
        for (int x = left; x < right; x++)
        {
            if (x < 0)
                continue;
            if (x >= Main.maxTilesX)
                continue;
            for (int y = bottom; y < top; y++)
            {
                if (y >= Main.maxTilesY)
                    continue;
                if (y < 0)
                    continue;

                Tile tile = Main.tile[x, y];
                if (tile.WallType == WallID.None)
                    continue;
                ModWall modWall = ModContent.GetModWall(tile.WallType);
                if (modWall == null)
                    continue;
                if (modWall is DecorativeWall decorativeWall)
                {
                    decorativeWall.DrawDecor(x, y, Main.spriteBatch);

                }
            }
        }
        Main.tileBatch.End();
       
    }
}
