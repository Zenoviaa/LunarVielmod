using Stellamod.WorldG;
using System;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;

namespace Stellamod.Core.Utilities;

public static class TileUtilities
{
    /// <summary>
    /// Returns the area that tiles are drawing in
    /// </summary>
    /// <returns></returns>
    public static Rectangle GetScreenDrawArea()
    {
        //This is copied directly from vanilla's code
        //Just edited to return a rectangle so it's easier to work with
        Vector2 unscaledPosition = Main.Camera.UnscaledPosition;
        Vector2 vector = new Vector2(Main.offScreenRange, Main.offScreenRange);
        if (Main.drawToScreen)
        {
            vector = Vector2.Zero;
        }

        Main.instance.TilesRenderer.GetScreenDrawArea(
            unscaledPosition,
            vector + (Main.Camera.UnscaledPosition - Main.Camera.ScaledPosition),
            out var firstTileX,
            out var lastTileX,
            out var firstTileY, 
            out var lastTileY);
        return new Rectangle(firstTileX, firstTileY, lastTileX - firstTileX, lastTileY - firstTileY);
    }

    /// <summary>
    /// Returns the corrected world coordinates for a sprite being rendered during the tile rendering loop (they have a weird offset)
    /// </summary>
    /// <param name="i"></param>
    /// <param name="j"></param>
    /// <returns></returns>
    public static Vector2 ToWorldCoordinatesFromTileRendering(in int i, in int j)
    {
        Vector2 pos2 = (new Vector2(i, j) + VeilGen.TileAdj) * 16;
        return pos2;
    }

    /// <summary>
    /// Sets the alpha value for a section of the minimap
    /// </summary>
    /// <param name="tileBounds">The bounds to update</param>
    /// <param name="alpha">The alpha value to use</param>
    public static void UpdateMap(in Rectangle tileBounds, in byte alpha)
    {
        for (int i = tileBounds.Left; i < tileBounds.Right; i++)
        {
            for (int j = tileBounds.Top; j < tileBounds.Bottom; j++)
            {
                if (Main.sectionManager.TileLoaded(i, j))
                    Main.Map.Update(i, j, alpha);
            }
        }
        Main.refreshMap = true;
    }

    /// <summary>
    /// Attempts to find the center of a closed spaced by averaging the nearest tiles on the left, right, top and bottom. Not guaranteed to work with complex shapes
    /// </summary>
    /// <param name="centerOfClosedSpace"></param>
    /// <returns></returns>
    public static Vector2 GuessArenaCenter(Vector2 centerOfClosedSpace)
    {
        Point playerPoint = centerOfClosedSpace.ToTileCoordinates();
        Point right = playerPoint;
        Point left = playerPoint;
        for (int x = 0; x < 100; x++)
        {
            right = playerPoint + new Point(x, 0);
            if (!WorldGen.InWorld(right.X, right.Y))
                break;
            Tile tile = Main.tile[right];
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                break;
        }

        for (int x = 0; x < 100; x++)
        {
            left = playerPoint - new Point(x, 0);
            if (!WorldGen.InWorld(left.X, left.Y))
                break;
            Tile tile = Main.tile[left];
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                break;
        }
        Point up = playerPoint;
        Point down = playerPoint;
        for (int y = 0; y < 100; y++)
        {
            down = playerPoint + new Point(0, y);
            if (!WorldGen.InWorld(down.X, down.Y))
                break;
            Tile tile = Main.tile[down];
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                break;
        }
        for (int x = 0; x < 100; x++)
        {
            up = playerPoint - new Point(0, x);
            if (!WorldGen.InWorld(up.X, up.Y))
                break;
            Tile tile = Main.tile[up];
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                break;
        }


        Point midHorizontal = left + right;
        midHorizontal.X /= 2;

        Point midVertical = up + down;
        midVertical.Y /= 2;

        return new Point(midHorizontal.X, midVertical.Y).ToWorldCoordinates();

    }
    public static void FastPlaceTile(int x, int y, ushort tileType)
    {
        Tile tile = Main.tile[x, y];
        tile.ClearTile();
        tile.TileType = tileType;
        tile.HasTile = true;

        //-1 means it'll get framed later I think.
        tile.TileFrameX = -1;
        tile.TileFrameY = -1;

        //Unsure if this is needed?
        //WorldGen.SquareTileFrame(x, y);
    }
    public static Point FallToSolidTile(Point tile)
    {
        return FallToSolidTile(tile.X, tile.Y);
    }
    public static Vector2 FallToSolidTile(Vector2 worldCoordinate)
    {
        return FallToSolidTile(worldCoordinate.ToTileCoordinates()).ToWorldCoordinates();
    }
    public static Vector2 FallToSolidTile(Vector2 worldCoordinate, int direction = 1)
    {
        var p = worldCoordinate.ToTileCoordinates();
        return FallToSolidTile(p.X, p.Y, direction).ToWorldCoordinates();
    }
    public static Vector2 FallThenRise(Vector2 worldCoordinate)
    {
        var startTile = worldCoordinate.ToTileCoordinates();
        var currentTile = startTile;

        bool IsSolid(Point p)
        {
            var t = Main.tile[p];
            return t.HasTile && (Main.tileSolid[t.TileType] || Main.tileSolidTop[t.TileType]);
        }
        for(var x = 0; x < 100; x++)
        {
            if (IsSolid(currentTile))
                break;
            else
                currentTile.Y++;
        }


        for (var x = 0; x < 100; x++)
        {
            var pointAbove = currentTile + new Point(0, -1);
            if (!IsSolid(pointAbove))
                break;
            else
                currentTile.Y--;
        }


        return currentTile.ToWorldCoordinates();
    }
    public static Vector2 FallToSolidTileOrPlatform(Vector2 worldCoordinate)
    {
        return FallToSolidTileOrPlatform(worldCoordinate.ToTileCoordinates()).ToWorldCoordinates();
    }
    public static Vector2 FallToSolidTileOrPlatformOrWater(Vector2 worldCoordinate)
    {
        return FallToSolidTileOrPlatformOrWater(worldCoordinate.ToTileCoordinates()).ToWorldCoordinates();
    }
    public static Point FallToSolidTileOrPlatformOrWater(Point tile)
    {
        Point start = tile;
        Point current = start;
        for (int i = 0; i < Main.maxTilesY; i++)
        {
            if (WorldGen.InWorld(current.X, current.Y) && (WorldGen.SolidOrSlopedTile(current.X, current.Y)) || Main.tileSolidTop[
                Main.tile[current].type] || Main.tile[current].LiquidAmount > 0)
                return current;
            current.Y += 1;
        }
        return Point.Zero;
    }
    public static Point FallToSolidTileOrPlatform(Point tile)
    {
        Point start = tile;
        Point current = start;
        for (int i = 0; i < Main.maxTilesY; i++)
        {
            if (WorldGen.InWorld(current.X, current.Y) && (WorldGen.SolidOrSlopedTile(current.X, current.Y)) || Main.tileSolidTop[
                Main.tile[current].type])
                return current;
            current.Y += 1;
        }
        return Point.Zero;
    }
    public static bool TooCloseToTilePoint(Point tilePoint, Point referencePoint, int proximity)
    {
        int dx = Math.Abs(referencePoint.X - tilePoint.X);
        int dy = Math.Abs(referencePoint.Y - tilePoint.Y);
        int d = dx + dy;
        if (d < proximity)
            return true;
        return false;
    }
    public static (Point, int takenSteps) FindCeiling(int x, int y, int maxSteps)
    {
        Point start = new Point(x, y);
        Point current = start;
        for (int i = 0; i < maxSteps; i++)
        {
            if (WorldGen.SolidTile(current.X, current.Y))
                return (current, i);
            current.Y-=1;
        }
        return (new Point(x, y), -1);
    }
    public static Point FallToSolidTile(int x, int y, int direction = 1)
    {
        Point start = new Point(x, y);
        Point current = start;
        for (int i = 0; i < Main.maxTilesY; i++)
        {
            if (WorldGen.InWorld(current.X, current.Y) && WorldGen.SolidTile(current.X, current.Y))
                return current;
            current.Y += direction;
        }
        return Point.Zero;
    }
    public static int FallToSolidOrWaterTile(int x, int y, int maxSteps = 255)
    {
        Point start = new Point(x, y);
        Point current = start;
        for (int i = 0; i < maxSteps; i++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.LiquidAmount > 0 || (tile.HasTile && Main.tileSolid[tile.TileType]))
                return y;
            y++;
        }
        return y;
    }
    public static int FallForWaterfallTile(int x, int y, int maxSteps = 255)
    {
        Point start = new Point(x, y);
        Point current = start;
        for (int i = 0; i < maxSteps; i++)
        {
            Tile tile = Main.tile[x, y];
            if (!TileID.Sets.IgnoredByWaterfalls[tile.type])
            {
                if (tile.LiquidAmount > 0 || (tile.HasTile && Main.tileSolid[tile.TileType]))
                    return y;
            }

            y++;
        }
        return y;
    }
    public static int FallToWaterTile(int x, int y, int maxSteps = 255)
    {
        Point start = new Point(x, y);
        Point current = start;
        for (int i = 0; i < maxSteps; i++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.LiquidAmount > 0)
                return y;
            y++;
        }
        return y;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rectangle Clamp(Rectangle rectangle)
    {
        rectangle.X = (int)MathHelper.Clamp(rectangle.X, 0, Main.maxTilesX - 1);
        rectangle.Y = (int)MathHelper.Clamp(rectangle.Y, 0, Main.maxTilesY - 1);

        int maxRight = (int)MathHelper.Clamp(rectangle.X + rectangle.Width, 0, Main.maxTilesX - 1);
        int maxWidth = maxRight - rectangle.Left;
        rectangle.Width = (int)MathHelper.Min(rectangle.Width, maxWidth);

        int maxBottom = (int)MathHelper.Clamp(rectangle.Y + rectangle.Height, 0, Main.maxTilesY - 1);
        int maxHeight = maxBottom - rectangle.Top;
        rectangle.Height = (int)MathHelper.Min(rectangle.Height, maxHeight);
        return rectangle;
    }

    public static Point Clamp(Point tilePoint)
    {
        if (tilePoint.X < 0)
            tilePoint.X = 0;
        if (tilePoint.Y < 0)
            tilePoint.Y = 0;
        if (tilePoint.X >= Main.maxTilesX)
            tilePoint.X = Main.maxTilesX - 1;
        if (tilePoint.Y >= Main.maxTilesY)
            tilePoint.Y = Main.maxTilesY - 1;
        return tilePoint;
    }
    public static Point Clamp(Point tilePoint, int fluff)
    {
        if (tilePoint.X < fluff)
            tilePoint.X = fluff;
        if (tilePoint.Y < fluff)
            tilePoint.Y = fluff;
        if (tilePoint.X >= Main.maxTilesX - fluff)
            tilePoint.X = Main.maxTilesX - 1 - fluff;
        if (tilePoint.Y >= Main.maxTilesY - fluff)
            tilePoint.Y = Main.maxTilesY - 1 - fluff;
        return tilePoint;
    }

    public static (Point topLeft, Point bottomRight) CameraTileBounds(float fluff)
    {
        Vector2 cameraCenterWorld = Main.Camera.Center;
        Vector2 cameraTopLeft = cameraCenterWorld - new Vector2(Main.screenWidth, Main.screenHeight) / 2;
        Vector2 cameraBottomRight = cameraCenterWorld + new Vector2(Main.screenWidth, Main.screenHeight) / 2;

        cameraTopLeft -= new Vector2(fluff);
        cameraBottomRight += new Vector2(fluff);

        Point topLeftTile = cameraTopLeft.ToTileCoordinates();
        Point bottomRightTile = cameraBottomRight.ToTileCoordinates();

        topLeftTile = Clamp(topLeftTile);
        bottomRightTile = Clamp(bottomRightTile);
        return (topLeftTile, bottomRightTile);
    }

    public static (Point topLeft, Point bottomRight) CameraTileBounds(float fluff, int inside)
    {
        Vector2 cameraCenterWorld = Main.Camera.Center;
        Vector2 cameraTopLeft = cameraCenterWorld - new Vector2(Main.screenWidth, Main.screenHeight) / 2;
        Vector2 cameraBottomRight = cameraCenterWorld + new Vector2(Main.screenWidth, Main.screenHeight) / 2;

        cameraTopLeft -= new Vector2(fluff);
        cameraBottomRight += new Vector2(fluff);

        Point topLeftTile = cameraTopLeft.ToTileCoordinates();
        Point bottomRightTile = cameraBottomRight.ToTileCoordinates();

        topLeftTile = Clamp(topLeftTile, inside);
        bottomRightTile = Clamp(bottomRightTile, inside);
        return (topLeftTile, bottomRightTile);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rectangle CameraTileRectangle(float fluff)
    {
        var points = CameraTileBounds(fluff);
        Rectangle rect = new Rectangle(points.topLeft.X, points.topLeft.Y, points.bottomRight.X - points.topLeft.X, points.bottomRight.Y - points.topLeft.Y);
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rectangle CenterTileRectangle(Point16 tilePoint, int width, int height)
    {
        int leftX = tilePoint.X - width / 2;
        int topY = tilePoint.Y - height / 2;
        int rightX = tilePoint.X + width / 2;
        int bottomY = tilePoint.Y + height / 2;

        Rectangle rect = new Rectangle(leftX, topY, rightX - leftX, bottomY - topY);
        rect = TileUtilities.Clamp(rect);
        return rect;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Rectangle CenterTileRectangle(Point tilePoint, int width, int height)
    {
        int leftX = tilePoint.X - width / 2;
        int topY = tilePoint.Y - height / 2;
        int rightX = tilePoint.X + width / 2;
        int bottomY = tilePoint.Y + height / 2;

        Rectangle rect = new Rectangle(leftX, topY, rightX - leftX, bottomY - topY);
        rect = TileUtilities.Clamp(rect);
        return rect;
    }
    public static (Point topLeft, Point bottomRight) CenterTileBounds(Vector2 centerWorld, int width, int height)
    {
        Vector2 cameraTopLeft = centerWorld - new Vector2(width, height) / 2;
        Vector2 cameraBottomRight = centerWorld + new Vector2(width, height) / 2;

        
        Point topLeftTile = cameraTopLeft.ToTileCoordinates();
        Point bottomRightTile = cameraBottomRight.ToTileCoordinates();

        topLeftTile = Clamp(topLeftTile);
        bottomRightTile = Clamp(bottomRightTile);
        return (topLeftTile, bottomRightTile);
    }
    public static (Point topLeft, Point bottomRight) CenterTileBoundsTileSpace(Vector2 centerWorld, int width, int height)
    {
        Point p = centerWorld.ToTileCoordinates();
        Point topLeftTile = p - new Point(width / 2, height/ 2);
        Point bottomRightTile = p + new Point(width / 2, height / 2);

        topLeftTile = Clamp(topLeftTile);
        bottomRightTile = Clamp(bottomRightTile);
        return (topLeftTile, bottomRightTile);
    }
}
