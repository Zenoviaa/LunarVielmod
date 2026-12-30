using System.IO;
using Terraria;
using Terraria.ModLoader.IO;

namespace Stellamod.WorldG;

public static class SavedGenerationParameters
{
    public static int SnowLeft;
    public static int SnowRight;
    public static int SnowTop;
    public static int SnowBottom;
    public static int DarkspaceTop;
    public static double RockLayerHigh;
    public static Rectangle AbyssTempleRectangle;
    public static Rectangle StarrHouseRectangle;
    public static Point IlluriaTreeLocation;
    public static Point DarkspaceBottomLeftCenter;
    public static Point DarkspaceTopRightCenter;
    public static Point[] GenerationPoints = new Point[32];
    public static ref Point MoonspiralTowerLocation => ref GenerationPoints[0];
    public static ref Point FableFarEdgeLocation => ref GenerationPoints[1];
    public static ref Point FableLocation => ref GenerationPoints[2];
    public static ref Point FableHillStartLocation => ref GenerationPoints[3];
    public static ref Point FableHillEndLocation => ref GenerationPoints[4];
    public static Rectangle FableTileRectangle
    {
        get
        {
            return new Rectangle(FableLocation.X - 32, FableLocation.Y - 150, 384, 272);
        }
    }
    public static Point GetDarkspaceCenterTile(float ratio)
    {
        return Vector2.Lerp(DarkspaceBottomLeftCenter.ToVector2(), DarkspaceTopRightCenter.ToVector2(), ratio).ToPoint();
    }

    public static void SaveWorldData(TagCompound tag)
    {
        tag["SnowLeft"] = SnowLeft;
        tag["SnowRight"] = SnowRight;
        tag["SnowTop"] = SnowTop;
        tag["SnowBottom"] = SnowBottom;
        tag["RockLayerHigh"] = RockLayerHigh;
        tag["AbyssTemple"] = AbyssTempleRectangle;
        tag["StarrHouse"] = StarrHouseRectangle;
        tag["DarkspaceTop"] = DarkspaceTop;
        tag["IlluriaTree"] = IlluriaTreeLocation;
        tag["DarkspaceBottomLeftCenter"] = DarkspaceBottomLeftCenter;
        tag["DarkspaceTopRightCenter"] = DarkspaceTopRightCenter;
        tag["GenerationPoints"] = GenerationPoints;
    }

    public static void LoadWorldData(TagCompound tag)
    {
        SnowLeft = tag.Get<int>("SnowLeft");
        SnowRight = tag.Get<int>("SnowRight");
        SnowTop = tag.Get<int>("SnowTop");
        SnowBottom = tag.Get<int>("SnowBottom");
        RockLayerHigh = tag.Get<double>("RockLayerHigh");
        AbyssTempleRectangle = tag.Get<Rectangle>("AbyssTemple");
        StarrHouseRectangle = tag.Get<Rectangle>("StarrHouse");
        DarkspaceTop = tag.Get<int>("DarkspaceTop");
        IlluriaTreeLocation = tag.Get<Point>("IlluriaTree");
        DarkspaceBottomLeftCenter = tag.Get<Point>("DarkspaceBottomLeftCenter");
        DarkspaceTopRightCenter = tag.Get<Point>("DarkspaceTopRightCenter");
        var saved = tag.Get<Point[]>("GenerationPoints");
        if (saved.Length != GenerationPoints.Length)
        {
            return;
        }
        GenerationPoints = saved;
    }

    public static void NetSend(BinaryWriter writer)
    {
        writer.Write(SnowLeft);
        writer.Write(SnowRight);
        writer.Write(SnowTop);
        writer.Write(SnowBottom);

        writer.Write(DarkspaceTop);
        writer.Write(RockLayerHigh);
        writer.Write(AbyssTempleRectangle);

        writer.Write(StarrHouseRectangle);
        writer.Write(IlluriaTreeLocation.X);
        writer.Write(IlluriaTreeLocation.Y);

        writer.Write(DarkspaceBottomLeftCenter.X);
        writer.Write(DarkspaceBottomLeftCenter.Y);
        writer.Write(DarkspaceTopRightCenter.X);
        writer.Write(DarkspaceTopRightCenter.Y);


        writer.Write(GenerationPoints.Length);
        for (var i = 0; i < GenerationPoints.Length; i++)
        {
            writer.Write(GenerationPoints[i]);
        }
    }
    public static void NetReceive(BinaryReader reader)
    {
        SnowLeft = reader.ReadInt32();
        SnowRight = reader.ReadInt32();
        SnowTop = reader.ReadInt32();
        SnowBottom = reader.ReadInt32();

        DarkspaceTop = reader.ReadInt32();
        RockLayerHigh = reader.ReadDouble();
        AbyssTempleRectangle = reader.ReadRectangle();

        StarrHouseRectangle = reader.ReadRectangle();
        IlluriaTreeLocation.X = reader.ReadInt32();
        IlluriaTreeLocation.Y = reader.ReadInt32();

        DarkspaceBottomLeftCenter.X = reader.ReadInt32();
        DarkspaceBottomLeftCenter.Y = reader.ReadInt32();
        DarkspaceTopRightCenter.X = reader.ReadInt32();
        DarkspaceTopRightCenter.Y = reader.ReadInt32();
        var length = reader.ReadInt32();
        for (var i = 0; i < length; i++)
        {
            GenerationPoints[i] = reader.ReadPoint();
        }
    }
    public static float GetXRatio(float x)
    {
        var size = DarkspaceTopRightCenter.X * 16 - DarkspaceBottomLeftCenter.X * 16;
        var left = DarkspaceBottomLeftCenter.ToWorldCoordinates();
        var localX = x - left.X;
        var ratio = localX / size;
        return ratio;
    }
    public static Point GetDarkspaceTop(float x)
    {
        var ratio = GetXRatio(x);
        var p = Vector2.Lerp(DarkspaceBottomLeftCenter.ToVector2(), DarkspaceTopRightCenter.ToVector2(), ratio).ToPoint();
        p.Y -= 75;
        return p;
    }
    public static Point GetDarkspaceBottom(float x)
    {
        var ratio = GetXRatio(x);
        var p = Vector2.Lerp(DarkspaceBottomLeftCenter.ToVector2(), DarkspaceTopRightCenter.ToVector2(), ratio).ToPoint();
        p.Y += 150;
        return p;
    }
}
