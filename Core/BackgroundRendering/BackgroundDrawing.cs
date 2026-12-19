namespace Stellamod.Core.BackgroundRendering;

public struct BackgroundDrawing
{
    public Rectangle areaRectangle;
    public Color lightColor;
    public Vector2 cameraMovement;
    public float opacity;
    public int CalculateXLoops(float width)
    {
        return (int)((areaRectangle.Width / width) + 1);
    }

    public int CalculateYLoops(float height)
    {
        return (int)((areaRectangle.Height / height) + 1);
    }
}
