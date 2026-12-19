namespace Stellamod.WorldG.Caves;

public readonly record struct CaveRegionParameters(Rectangle Area, CaveType CaveType)
{
    public int GetNumberOfCaves(float density) => (int)((float)(Area.Width * Area.Height) * density * 0.00005f);
}



