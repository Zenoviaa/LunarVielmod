using Stellamod.Content.Biomes;
using Stellamod.Core.DeepBackgroundSystem;
using Stellamod.WorldG;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Core.ConsoleMenu;

public class WorldGenCommand : ConsoleCommand
{
    public override string GetCommandName()
    {
        return "worldgen";
    }

    public override Arguments GetArguments()
    {
        Arguments arguments0 = new Arguments();
        arguments0.potentialArguments = new()
        {
            "abyss",
            "square",
            "darkspace",
            "desert",
            "platforms"
        };

        return arguments0;
    }

    public override bool Invoke(params string[] args)
    {
        if (args.Length <= 0)
            return false;
        switch (args[1])
        {
            case "platforms":
                {
                    var point = Main.LocalPlayer.Center.ToTileCoordinates();
                    point.Y += 2;
                    var tile = Main.tile[point];
                    //  WorldGen.PlaceTile(point.X, point.Y, TileID.Platforms, true, style: 42);
                    //tile.TileType = TileID.Platforms;
                    //tile.HasTile = true;
                    //  tile.TileFrameNumber = 42;
                    //tile.TileFrameY = 18 * 42;
                    WorldGen.PlaceTile(point.X - 1, point.Y, TileID.Platforms, true, true, style: 42);
                    WorldGen.PlaceTile(point.X, point.Y, TileID.Platforms, true, true, style: 42);
                    WorldGen.PlaceTile(point.X + 1, point.Y, TileID.Platforms, true, true, style: 42);
                }
                return true;
            case "desert":
                {
                    GenerationPrefab prefab = ModContent.GetInstance<GenerationTextureManager>().GetPrefab("DesertSurface");
                    void SetTile(int x, int y, Color c)
                    {
                        var tile = Main.tile[x, y];
                        bool IsCloseEnough(int r, int g, int b, int marginOfError)
                        {
                            int diffR = Math.Abs(r - c.R);
                            int diffG = Math.Abs(g - c.G);
                            int diffB = Math.Abs(b - c.B);
                            int totalDiff = diffR + diffG + diffB;
                            return totalDiff <= marginOfError;
                        }
                        var marginOfError = 5;
                        if (IsCloseEnough(191, 167, 111, marginOfError))
                        {
                            //Place Sand
                            tile.ClearTile();
                            tile.HasTile = true;
                            tile.TileType = TileID.Sand;
                            tile.TileFrameX = -1;
                            tile.TileFrameY = -1;
                        }
                        else if (IsCloseEnough(155, 88, 52, marginOfError))
                        {
                            //Place Sandstone
                            tile.ClearTile();
                            tile.HasTile = true;
                            tile.HasTile = true;
                            tile.TileType = TileID.Sandstone;
                            tile.TileFrameX = -1;
                            tile.TileFrameY = -1;
                        }
                        else if (IsCloseEnough(66, 123, 36, marginOfError))
                        {
                            //Place Grass
                            tile.ClearTile();
                            tile.HasTile = true;
                            tile.TileFrameX = -1;
                            tile.TileFrameY = -1;
                            tile.TileType = TileID.Dirt;
                            if (WorldGen.TileIsExposedToAir(x, y))
                            {
                                tile.TileType = TileID.Grass;
                            }
                        }
                        else if (IsCloseEnough(79, 140, 219, marginOfError))
                        {
                            //Place water
                            tile.ClearTile();
                            tile.LiquidAmount = 255;
                            tile.LiquidType = LiquidID.Water;
                        }
                        else if (IsCloseEnough(105, 50, 21, marginOfError))
                        {
                            //Place the wall thingy
                            tile.ClearTile();
                            tile.DeepCaveWallType = BackgroundType.SandyDesert;
                            //DeepBackgrounds.Instance.PlaceStamp(new Point(x, y), new(BackgroundType.SandyDesert));
                        }
                        else if (IsCloseEnough(146, 137, 133, marginOfError))
                        {
                            //Place bridge
                            tile.ClearTile();
                            tile.TileType = TileID.Sandstone;
                            tile.HasTile = true;
                            tile.TileFrameX = -1;
                            tile.TileFrameY = -1;
                        }
                    }

                    var t = Main.LocalPlayer.Center.ToTileCoordinates();
                    t.Y -= 1000;
                    prefab.PasteErase(t.X, t.Y, PrefabPlacementType.FromTopCenter, SetTile);
                }
                return true;
            case "darkspace":

                {
                 //   int padding = 2600;
                    var DarkspaceStart = ModContent.GetInstance<StellaWorld>().DarkspaceStart;
                    var DarkspaceEnd = ModContent.GetInstance<StellaWorld>().DarkspaceEnd;
                    int darkspaceLeft = 3000;
                    int darkspaceRight = Main.maxTilesX - 1800;
                    int crystalLakeCenter = Main.maxTilesX / 2;
                    int crystalLakeLeft = crystalLakeCenter - 600;
                    int crystalLakeRight = crystalLakeCenter + 900;
                    var rectangle = new Rectangle(darkspaceLeft, DarkspaceStart, darkspaceRight - darkspaceLeft, DarkspaceEnd - DarkspaceStart);
                    for(var x = rectangle.Left; x< rectangle.Right; x++)
                    {
                        for(var y = rectangle.Top; y < rectangle.Bottom; y++)
                        {
                            var tile = Main.tile[x, y];
                            tile.ClearEverything();
                            tile.HasTile = true;// 
                            tile.TileType = TileID.Stone;
                        }
                    }


                    VeilGen.CreateDarkspaceNLake(
                        DarkspaceStart,
                        DarkspaceEnd,
                        darkspaceLeft,
                        darkspaceRight,
                        crystalLakeLeft,
                        crystalLakeRight);

                    VeilGen.CreateDarkspaceWalls(DarkspaceStart, DarkspaceEnd);
                }
                return true;
            case "abyss":
                VeilGen.GenerateAbyss();

                return true;
            case "square":
                Point center = Main.LocalPlayer.Center.ToTileCoordinates();
                int width = 170;
                int height = 300;
                Rectangle rect = new Rectangle(center.X - width / 2, center.Y - height / 2, width, height);
                for(int x = rect.Left; x < rect.Right; x++)
                {
                    for(int y = rect.Top; y < rect.Bottom; y++)
                    {
                        Tile tile = Main.tile[x, y];
                        tile.ClearEverything();
                    }
                }
                TileUtilities.UpdateMap(rect, 255);
                return true;
        }

        return false;
    }
}
