using System;
using System.Collections.Generic;

namespace Stellamod.Core.Utilities;

/// <summary>
/// Simulates very basic verlet integration for a set of points, it resolves from back to front
/// </summary>
public class Chain
{
    public Chain(Vector2 initialPosition, float pointLength, int numPoints)
    {
        this.segmentLength = pointLength;
        this.points = new Vector2[numPoints];
        for (int i = 0; i < this.points.Length; i++)
        {
            this.points[i] = initialPosition + Vector2.UnitX * i * 5;
        }
        this.pinned = new bool[numPoints];
    }
    public Chain(Vector2 startPosition, Vector2 endPosition, float pointLength)
    {
        List<Vector2> points = new List<Vector2>();
        float distance = Vector2.Distance(startPosition, endPosition);
        int numPoints = (int)MathF.Floor(distance / pointLength / 2f) * 2;


        for (int i = 0; i < numPoints; i++)
        {
  
            float completionRatio = (float)i / (float)numPoints;

            points.Add(Vector2.Lerp(startPosition, endPosition, completionRatio));
        }
        segmentLength = pointLength;
        this.points = points.ToArray();
        this.pinned = new bool[this.points.Length];
    }
    public float segmentLength;
    public Vector2[] points;
    public bool[] pinned;
    public void FillArr(Vector2[] linePoints)
    {
        for (int i = 0; i < linePoints.Length; i++)
        {
            linePoints[i] = points[i];
        }
    }
    private void ResolveInner(int index)
    {
        if (pinned[index])
            return;

        ref Vector2 p2 = ref points[index - 1];
        ref Vector2 p1 = ref points[index];
        float dx = p2.X - p1.X;
        float dy = p2.Y - p1.Y;
        float distance = MathF.Sqrt(dx * dx + dy * dy);

        //Calculating one direction is one way to get around the bounciness the other verlet integration implementation has
        //This looks a lot cleaner and way less stiff
        if (distance > segmentLength)
        {
            float difference = segmentLength - distance;
            float percent = difference / distance;
            float offsetX = dx * percent;
            float offsetY = dy * percent;
            p1.X -= offsetX;
            p1.Y -= offsetY;
        }
    }

    public void ResolveBackToRoot()
    {
        for (int i = points.Length - 1; i >= 1; i--)
        {
            ResolveInner(i);
        }
    }

    public void ResolveRootToBack()
    {
        for (int i = 1; i < points.Length; i++)
        {
            ResolveInner(i);
        }
    }
}


public class ChainWithLengths
{
    public ChainWithLengths(Vector2 initialPosition, float pointLength, int numPoints)
    {
        this.lengths = new float[numPoints];
        this.points = new Vector2[numPoints];
        for (int i = 0; i < this.points.Length; i++)
        {
            this.lengths[i] = pointLength;
            this.points[i] = initialPosition + Vector2.UnitX * i * 5;
        }
        this.pinned = new bool[numPoints];
    }
    public float[] lengths;
    public Vector2[] points;
    public bool[] pinned;

    private void ResolveInner(int index)
    {
        if (pinned[index])
            return;

        ref Vector2 p2 = ref points[index - 1];
        ref Vector2 p1 = ref points[index];
        float dx = p2.X - p1.X;
        float dy = p2.Y - p1.Y;
        float distance = MathF.Sqrt(dx * dx + dy * dy);

        //Calculating one direction is one way to get around the bounciness the other verlet integration implementation has
        //This looks a lot cleaner and way less stiff
        float segmentLength = lengths[index];
        if (distance > segmentLength)
        {
            float difference = segmentLength - distance;
            float percent = difference / distance;
            float offsetX = dx * percent;
            float offsetY = dy * percent;
            p1.X -= offsetX;
            p1.Y -= offsetY;
        }
    }

    public void ResolveBackToRoot()
    {
        for (int i = points.Length - 1; i >= 1; i--)
        {
            ResolveInner(i);
        }
    }

    public void ResolveRootToBack()
    {
        for (int i = 1; i < points.Length; i++)
        {
            ResolveInner(i);
        }
    }
}
