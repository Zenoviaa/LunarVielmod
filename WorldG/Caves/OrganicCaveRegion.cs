using Stellamod.Content.Areas.SpringHills.TilesSH;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.WorldG.Caves;

/// <summary>
/// Creates the branch-like tree caves that rest at the top of the world and lead you down into the deeper dirt and cavern layers
/// </summary>
/// <param name="Density"></param>
public record class OrganicCaveRegion(float Density) : ICaveRegion
{
    public void Generate(CaveRegionParameters parameters)
    {
        //throw new NotImplementedException();f
        var random = WorldGen.genRand;
        var nearbyCaves = new List<Point>();
        bool CanPlaceCaveHere(int x, int y)
        {
            var tile = Main.tile[x, y];
            if (!tile.HasTile)
                return false;
            if (tile.TileType != TileID.Dirt)
                return false;
            var density = VeilGen.Density(x, y, 45);
            if (density <= 0.4f)
                return false;
            
            return true;
        }
        bool CanContinueCaveHere(int x, int y)
        {
            var density = VeilGen.Density(x, y, 45);
            if (density <= 0.4f)
                return false;

            return true;
        }


        var fnl = new FastNoiseLite();
        fnl.SetNoiseType(FastNoiseLite.NoiseType.Perlin);
        fnl.SetSeed(random.Next(0, 12312));

        void MakeBigCave(int startingX, int startingY)
        {
            var steps = random.Next(50, 100);
        //    Stellamod.Instance.Logger.Info($"New Big Cave {startingX} {startingY}");
            Vector2 inBetweenTile = new Vector2(startingX, startingY);
            var startingDirection = new Vector2(0, 1);
            startingDirection = startingDirection.RotatedBy((float)random.Next(-10, 10) * 0.3f);
            var size = random.Next(12, 25);
            var stepSize = 4f;
            var countDown = 6;
            for (var s = 0; s < steps; s++)
            {
                if (size <= 1)
                    break;
                //sample fnl for 
                var density = VeilGen.Density((int)inBetweenTile.X, (int)inBetweenTile.Y, 30);
                countDown--;

                VeilGen.Carve((int)inBetweenTile.X, (int)inBetweenTile.Y, 512, size);
                inBetweenTile += startingDirection * stepSize;
                float noise = fnl.GetNoise(inBetweenTile.X, inBetweenTile.Y);
                startingDirection = startingDirection.RotatedBy(noise * 0.05f);
                if (!CanContinueCaveHere((int)inBetweenTile.X, (int)inBetweenTile.Y))
                    break;
                if (s % 3 == 0)
                {
                     size -= 1;
                    nearbyCaves.Add(new Point((int)inBetweenTile.X, (int)inBetweenTile.Y));
                }
            }
        }

        void MakeConnection(int startingX, int startingY)
        {
            var random = Random.Shared;
            var steps = random.Next(30, 100);
            Vector2 inBetweenTile = new Vector2(startingX, startingY);
            var startingDirection = new Vector2(1, 0);
            if (random.Next(2) == 0)
                startingDirection = new Vector2(-1, 0);
            startingDirection = startingDirection.RotatedBy((float)random.Next(-10, 10) * 0.1f);
            if (startingDirection.Y < 0.2f)
                startingDirection.Y = 0.15f;
            var size = random.Next(2, 6);
            var stepSize = 4f;
            var countDown = 6;
            for (var s = 0; s < steps; s++)
            {
                //sample fnl for 
                var density = VeilGen.Density((int)inBetweenTile.X, (int)inBetweenTile.Y, 30);
                countDown--;

                VeilGen.Carve((int)inBetweenTile.X, (int)inBetweenTile.Y, 256, size);
                inBetweenTile += startingDirection * stepSize;
                float noise = fnl.GetNoise(inBetweenTile.X, inBetweenTile.Y);
                startingDirection = startingDirection.RotatedBy(noise * 0.05f);
                if (!CanContinueCaveHere((int)inBetweenTile.X, (int)inBetweenTile.Y))
                    break;
            }
        }

        void ConnectCave(Point start, Point end)
        {
            var random = Random.Shared;
            var stepSize = 4f;
            var steps = Vector2.Distance(start.ToVector2(), end.ToVector2()) / stepSize;
            var startingDirection = new Vector2(1, 0);
            if (random.Next(2) == 0)
                startingDirection = new Vector2(-1, 0);
            startingDirection = startingDirection.RotatedBy((float)random.Next(-10, 10) * 0.1f);
            if (startingDirection.Y < 0.2f)
                startingDirection.Y = 0.15f;
            var size = random.Next(2, 6);
            for (var s = 0; s < steps; s++)
            {
                //sample fnl for 
                var inBetweenTile = Vector2.Lerp(start.ToVector2(), end.ToVector2(), (float)s / (float)steps);
                var density = VeilGen.Density((int)inBetweenTile.X, (int)inBetweenTile.Y, 30);

                VeilGen.Carve((int)inBetweenTile.X, (int)inBetweenTile.Y, 256, size);
                if (s % 4 == 0)
                {
                    size -= 1;

                }

                if (size <= 0)
                    break;
            }
        }

        var attempts = 0;
        var numberOfCaves = parameters.GetNumberOfCaves(Density);
        var maxAttempts = numberOfCaves * 5;
        for (var i = 0; i < numberOfCaves; i++)
        {
            if (attempts >= maxAttempts)
                break;
            var randX = random.Next(parameters.Area.Left, parameters.Area.Right);
            var randY = random.Next(parameters.Area.Top, parameters.Area.Bottom);
            if (!CanPlaceCaveHere(randX, randY))
            {
                i--;
                attempts++;
                continue;
            }
            nearbyCaves.Add(new Point(randX, randY));
            MakeBigCave(randX, randY);
        }

        var numOfBranches = numberOfCaves / 2;
        attempts = 0;
        maxAttempts = numOfBranches * 5;
        for (var i = 0; i < numOfBranches; i++)
        {
            if (attempts >= maxAttempts)
                break;

            var rand = random.Next(0, nearbyCaves.Count);
            var point = nearbyCaves[rand];
            if (!CanPlaceCaveHere(point.X, point.Y))
            {
                i--;
                attempts++;
                continue;
            }
            MakeConnection(point.X, point.Y);
        }

        var numOfConnections = numberOfCaves / 8;
        attempts = 0;
        maxAttempts = numOfBranches * 5;
        var maxDistance = 512;
        for (var i = 0; i < numOfBranches; i++)
        {
            if (attempts >= maxAttempts)
                break;
            var rand = random.Next(0, nearbyCaves.Count);
            var point = nearbyCaves[rand];
            var rand2 = random.Next(0, nearbyCaves.Count);
            var point2 = nearbyCaves[rand2];
            var dist = Vector2.Distance(point.ToVector2(), point2.ToVector2());
            if (dist > maxDistance)
            {
                attempts++;
                i--;
                continue;

            }
            ConnectCave(point, point2);
        }

        CellularAutomataParams @params = new CellularAutomataParams() with { Steps = 7, RandomFill = 55, BirthLimit = 4, DeathLimit = 4 };
        VeilGen.AutomataSmoothErase(parameters.Area, in @params);


    }
}



