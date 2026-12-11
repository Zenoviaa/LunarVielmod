using ReLogic.Utilities;
using Stellamod.Content.Areas.SpringHills.TilesSH;
using Terraria;
using Terraria.ID;
using Terraria.WorldBuilding;

namespace Stellamod.WorldG;

public partial class VeilGen
{
    public static void PlaceSpike(Point tilePoint, int tileType)
    {
        Vector2 startPoint = new Vector2(tilePoint.X, tilePoint.Y);
        Vector2D endPoint = new Vector2D(WorldGen.genRand.Next(-10, 10), WorldGen.genRand.Next(-20, -8));
        WorldUtils.Gen(startPoint.ToPoint(), new Shapes.Tail(10, endPoint), Actions.Chain(new GenAction[]
        {
            new Actions.SetTile((ushort)tileType),
        }));
    }

    /// <summary>
    /// Clears regular trees in the specified area, we're skipping the grow trees pass, but I'm not sure how many are part of structures
    /// </summary>
    /// <param name="range"></param>
    public static void ClearRegularTreesInArea(Rectangle range)
    {
        foreach (Point point in range.Points)
        {
            var tile = Main.tile[point];
            if (tile.HasTile && tile.TileType == TileID.Trees)
            {
                tile.ClearTile();
            }
        }
    }


    /// <summary>
    /// Places the lush trees over the entire world
    /// </summary>
    public static void GrowNewTrees()
    {
        bool[] usedX = new bool[Main.maxTilesX];
        var numSmallTrees = 1000;
        var numBigTrees = 166;
        var rand = WorldGen.genRand;
        var attemptsLeft = 300_000;

        void Ban(int leftX, int rightX)
        {
            if (leftX <= 0)
                leftX = 0;
            if (rightX >= Main.maxTilesX)
                rightX = Main.maxTilesX - 1;
            for (var x = leftX; x <= rightX; x++)
            {
                usedX[x] = true;
            }
        }
        bool IsSuitableForGrowingTree(Tile t)
        {
            return t.HasTile && (t.TileType == TileID.Grass || t.TileType == TileID.Dirt);
        }
        for (var s = 0; s < numSmallTrees; s++)
        {
            attemptsLeft--;
            if (attemptsLeft <= 0)
                break;

            var randX = rand.Next(0, Main.maxTilesX);
            if (usedX[randX])
            {
                s--;
                continue;
            }

            var point = new Point(randX, (int)Main.worldSurface - 300);
            point = TileUtilities.FallToSolidTile(point);
            var tile = Main.tile[point];
            var tileAbove = Main.tile[point + new Point(0, -1)];
            if (tileAbove.HasTile)
            {
                s--;
                continue;
            }

            if (IsSuitableForGrowingTree(tile))
            {
                var height = rand.Next(6, 12);
                VeilGen.PlaceTrees<LushTree, LushTreeTop>(point.X, point.Y - 1, height);
                Ban(s - 1, s + 1);
            }
            else
            {
                s--;
                continue;
            }
        }


        for (var s = 0; s < numBigTrees; s++)
        {
            attemptsLeft--;
            if (attemptsLeft <= 0)
                break;

            var randX = rand.Next(0, Main.maxTilesX);
            if (usedX[randX])
            {
                s--;
                continue;
            }

            var point = new Point(randX, (int)Main.worldSurface - 300);
            point = TileUtilities.FallToSolidTile(point);
            var tile = Main.tile[point];
            var tileAbove = Main.tile[point + new Point(0, -1)];
            if (tileAbove.HasTile)
            {
                s--;
                continue;
            }


            if (IsSuitableForGrowingTree(tile))
            {
                var height = rand.Next(15, 20);
                VeilGen.PlaceTrees2x2<BigLushTree, BigLushTreeTop>(point.X, point.Y - 1, height);
                Ban(s - 2, s + 2);
            }
        }
    }
}
