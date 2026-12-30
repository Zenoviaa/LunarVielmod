using Stellamod.Content.Areas.SpringHills.TilesSH;
using Stellamod.WorldG.Caves;
using System;
using Terraria;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Stellamod.WorldG;

public class SurfacePlantsPass : GenPass
{
    public SurfacePlantsPass() : base("SurfacePlants", 449.3721923828125) { }
    protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
    {

        var top = (int)GenVars.worldSurfaceLow - 25;
        var bottom = (int)GenVars.rockLayerHigh;

        int worldsEndEdge = 3300;
        int maxX = (int)(Main.maxTilesX * 0.8f);
        var operationRect = new Rectangle(worldsEndEdge, top, maxX - worldsEndEdge, bottom - top);
        var parameters = new CaveRegionParameters(operationRect, CaveType.Organic);
        var random = WorldGen.genRand;


        bool TooCloseToDesert(int x, int y)
        {
            int desertCenterX = (GenVars.desertHiveLeft + GenVars.desertHiveRight) / 2;
            int diffX = Math.Abs(x - desertCenterX);
            if (diffX < 1400)
                return true;
            return false;
        }




        var area = parameters.Area;
        area = area.CenterPad(128);
        area = TileUtilities.Clamp(area);
        for (int x = area.Left; x < area.Right; x++)
        {
            for (int y = area.Top; y < area.Bottom; y++)
            {
                Tile tile = Main.tile[x, y];
                if (!tile.HasTile)
                    continue;
                if (!VeilGen.IsTileExposedToAirCardinal(x, y))
                    continue;
                if (TooCloseToDesert(x, y))
                    continue;

                if ((tile.TileType == TileID.Dirt || tile.TileType == TileID.Stone || tile.TileType == TileID.Grass))
                {
                    tile.TileType = TileID.Grass;
                    VeilGen.WallWalker(x, y, random.Next(6, 18), WallID.FlowerUnsafe, 3);
                    if (random.NextBool(2))
                        VeilGen.WallWalker(x, y, random.Next(6, 18), WallID.LivingLeaf, 3);
                }
            }
        }

        void GrowShroomsHere(Rectangle area, int centerX, int centerY)
        {
            var maxDist = Vector2.Distance(new Vector2(centerX, centerY), area.BottomRight());
            for (int x = area.Left; x < area.Right; x++)
            {
                for (int y = area.Top; y < area.Bottom; y++)
                {
                    if (TooCloseToDesert(x, y))
                        continue;

                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile)
                        continue;
                    Tile tileBelow = Main.tile[x, y + 1];
                    if (!tileBelow.HasTile || tileBelow.TileType != TileID.Grass)
                        continue;
                    var dist = Vector2.Distance(new Vector2(centerX, centerY), new Vector2(x, y));
                    var denom = (int)MathHelper.Lerp(32, 256, dist / maxDist);
                    if (!random.NextBool(denom))
                        continue;

                    WorldGen.GrowShroom(x, y);
                }
            }
        }

        var berryType = ModContent.TileType<IvythornBerryPlant>();
        var springShroomType = ModContent.TileType<SpringShroom>();
        void GrowSpringShroomsHere(Rectangle area, int centerX, int centerY)
        {
            var maxDist = Vector2.Distance(new Vector2(centerX, centerY), area.BottomRight());
            for (int x = area.Left; x < area.Right; x++)
            {
                for (int y = area.Top; y < area.Bottom; y++)
                {
                    if (TooCloseToDesert(x, y))
                        continue;

                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile)
                        continue;
                    Tile tileBelow = Main.tile[x, y + 1];
                    if (!tileBelow.HasTile || tileBelow.TileType != TileID.Grass)
                        continue;
                    if (tileBelow.Slope != SlopeType.Solid)
                        continue;
                    if (tileBelow.IsHalfBlock)
                        continue;

                    var dist = Vector2.Distance(new Vector2(centerX, centerY), new Vector2(x, y));
                    var denom = (int)MathHelper.Lerp(32, 256, dist / maxDist);
                    if (!random.NextBool(denom))
                        continue;
                    PlaceSpringShroom(x, y);
                }
            }
        }
        void GrowIvythornBerriesHere(Rectangle area, int centerX, int centerY)
        {
            var maxDist = Vector2.Distance(new Vector2(centerX, centerY), area.BottomRight());
            for (int x = area.Left; x < area.Right; x++)
            {
                for (int y = area.Top; y < area.Bottom; y++)
                {
                    if (TooCloseToDesert(x, y))
                        continue;

                    Tile tile = Main.tile[x, y];
                    if (tile.HasTile)
                        continue;
                    Tile tileBelow = Main.tile[x, y + 1];
                    if (!tileBelow.HasTile || tileBelow.TileType != TileID.Grass)
                        continue;
                    if (tileBelow.Slope != SlopeType.Solid)
                        continue;
                    if (tileBelow.IsHalfBlock)
                        continue;

                    var dist = Vector2.Distance(new Vector2(centerX, centerY), new Vector2(x, y));
                    var denom = (int)MathHelper.Lerp(32, 256, dist / maxDist);
                    if (!random.NextBool(denom))
                        continue;
                    PlaceBerry(x, y);
                }
            }
        }

        void PlaceSpringShroom(int x, int y)
        {
            var tile = Main.tile[x, y];
            tile.HasTile = true;
            tile.TileFrameX = -1;
            tile.TileFrameY = -1;
            tile.TileType = (ushort)springShroomType;
            WorldGen.TileFrame(x, y);
        }
        void PlaceBerry(int x, int y)
        {
            var tile = Main.tile[x, y];
            tile.HasTile = true;
            tile.TileFrameX = -1;
            tile.TileFrameY = -1;
            tile.TileType = (ushort)berryType;
            WorldGen.TileFrame(x, y);
        }
        //Just grow some little vanilla shrooms

        for (int x = area.Left; x < area.Right; x++)
        {
            for (int y = area.Top; y < area.Bottom; y++)
            {
                if (TooCloseToDesert(x, y))
                    continue;

                Tile tile = Main.tile[x, y];
                if (tile.HasTile)
                    continue;
                Tile tileBelow = Main.tile[x, y + 1];
                if (tileBelow.HasTile && tileBelow.TileType == TileID.Grass)
                    continue;
                if (!random.NextBool(80))
                    continue;

                var subArea = VeilGen.GetCenteredArea(x, y, 32, 32);
                GrowIvythornBerriesHere(subArea, x, y);
            }
        }


        for (int x = area.Left; x < area.Right; x++)
        {
            for (int y = area.Top; y < area.Bottom; y++)
            {
                if (TooCloseToDesert(x, y))
                    continue;

                Tile tile = Main.tile[x, y];
                if (tile.HasTile)
                    continue;
                Tile tileBelow = Main.tile[x, y + 1];
                if (tileBelow.HasTile && tileBelow.TileType == TileID.Grass)
                    continue;
                if (!random.NextBool(256))
                    continue;

                var subArea = VeilGen.GetCenteredArea(x, y, 32, 32);
                GrowShroomsHere(subArea, x, y);
            }
        }

        //Place the spring shrooms
        for (int x = area.Left; x < area.Right; x++)
        {
            for (int y = area.Top; y < area.Bottom; y++)
            {
                if (TooCloseToDesert(x, y))
                    continue;

                Tile tile = Main.tile[x, y];
                if (tile.HasTile)
                    continue;
                Tile tileBelow = Main.tile[x, y + 1];
                if (tileBelow.HasTile)
                    continue;
                if (!random.NextBool(80))
                    continue;

                var subArea = VeilGen.GetCenteredArea(x, y, 32, 32);
                GrowSpringShroomsHere(subArea, x, y);
            }
        }

        //Place Vines
        bool NearGrass(int tileX, int tileY)
        {
            for (var i = -1; i <= 1; i++)
            {
                for (var j = -1; j <= 1; j++)
                {

                    var tile = Main.tile[tileX + i, tileY + j];
                    if (tile.HasTile && tile.TileType == TileID.Grass)
                        return true;
                }
            }
            return false;
        }
        var range = 25;
        Point GetVineEndingPoint(int startVineX, int startVineY)
        {
            var startingVinePoint = new Point(startVineX, startVineY);
            var endingVinePoint = startingVinePoint;
            var pos = endingVinePoint.ToWorldCoordinates();
            var direction = Vector2.UnitY.RotatedByRandom(6.28f);
            for (var i = 0; i < 1000; i++)
            {
                pos += direction * 4;
                endingVinePoint = pos.ToTileCoordinates();
                if (i > 32 && Main.tile[endingVinePoint].HasTile)
                    break;
            }

            return endingVinePoint;
        }

        for (int x = area.Left; x < area.Right; x++)
        {
            for (int y = area.Top; y < area.Bottom; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile.HasTile)
                    continue;
                if (!random.NextBool(12))
                    continue;

                var isNearGrass = NearGrass(x, y);
                if (!isNearGrass)
                    continue;

                var startingVinePoint = new Point(x, y);
                startingVinePoint.X += random.Next(-range, range);
                startingVinePoint.Y += random.Next(-range, range);
                var startingTile = Main.tile[startingVinePoint];
                if (!startingTile.HasTile)
                    continue;

                var endingVinePoint = GetVineEndingPoint(startingVinePoint.X, startingVinePoint.Y);
                var endtingTile = Main.tile[endingVinePoint];
                if (!endtingTile.HasTile)
                    continue;

                var dist = Vector2.Distance(startingVinePoint.ToWorldCoordinates(), endingVinePoint.ToWorldCoordinates());
                if (dist > 800 || dist < 256)
                    continue;

         

                SpringVines.Instance.PlaceStamp(startingVinePoint, new(startingVinePoint, endingVinePoint));
            }
        }

        void PlaceObjects(int numToPlace, int maxAttempts, int tileType)
        {
            int numGlowingBerriesToPlace = numToPlace;
            int a = 0;
            int max = maxAttempts;
            for (var n = 0; n < numGlowingBerriesToPlace; n++)
            {
                a++;
                if (a >= max)
                    break;

                var randPoint = new Point(random.Next(area.Left, area.Right), random.Next(area.Top, area.Bottom));
                randPoint = TileUtilities.FallToSolidTile(randPoint);
                randPoint.Y -= 2;
                for (var k = 0; k < 100; k++)
                {
                    var t = Main.tile[randPoint];
                    if (!t.HasTile)
                        break;
                    else
                        randPoint.Y--;
                }

                if (randPoint.Y < GenVars.worldSurfaceLow + 125)
                {
                    n--;
                    continue;
                }

                var success = WorldGen.PlaceObject(randPoint.X, randPoint.Y, tileType);
                if (success)
                {

                }
                else
                {
                    n--;
                    continue;
                }
            }
        }

        PlaceObjects(numToPlace: 128, maxAttempts: 2_000_000, ModContent.TileType<GlowingMossBerry>());
        PlaceObjects(numToPlace: 128, maxAttempts: 2_000_000, ModContent.TileType<TreasurePile>());
    }
}
