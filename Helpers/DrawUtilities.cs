using ReLogic.Content;
using Stellamod.Core.Shaders;
using Stellamod.Core.Effects;
using Stellamod.Core.ZTileSystem;
using Stellamod.Content.Gores;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.GameContent;
using Stellamod.Core.LunarLightingSystem;

namespace Stellamod.Helpers;


public static class GraphicsDeviceExtensions
{
    extension(GraphicsDevice gDevice)
    {
        public void Register(int index, Texture2D texture, SamplerState sampler)
        {
        
            gDevice.Textures[index] = texture;
            gDevice.SamplerStates[index] = sampler;
        }
    }
}
public static class TextureExtensions
{
    public static Vector2 GetTexelSize(this Asset<Texture2D> textureAsset) => GetTexelSize(textureAsset.Value);
    public static Vector2 GetTexelSize(this Texture2D texture) => Vector2.One / texture.Size();
}

public static class ColorExtensions
{
    public static Vector3 ToHSV(this Color color) => DrawUtilities.RgbToHsv(color);
    public static void ScrollHue(this ref Color color, float degrees)
    {
        DrawUtilities.IncreaseHueBy(ref color, degrees);
    }
    public static Color Towards(this Color color, Color target, float lerp)
    {
        return Color.Lerp(color, target, lerp);
    }
}

/// <summary>
/// The section of the background to draw and the offset with it, make sure to use with a wrapping mode
/// </summary>
/// <param name="SourceRectangle"></param>
/// <param name="DrawOffset"></param>
public record struct BackgroundDrawParameters(Rectangle SourceRectangle, Vector2 DrawOffset);

public readonly record struct TrailPreparation(
    Vector2[] Points,
    Func<float, Color> ColorFunction, 
    Func<float, float> WidthFunction, 
    Vector2? Offset = null,
    bool SkipPruneFar = false);
public static class Vector2Extensions
{
    extension(Vector2)
    {
        public static ReadOnlySpan<Vector2> CardinalOffsets => new Vector2[4]
        {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1)
        };

        public static ReadOnlySpan<Vector2> OctagonalOffsets => new Vector2[8]
        {
            new Vector2(-1, 0),
            new Vector2(1, 0),
            new Vector2(0, -1),
            new Vector2(0, 1),
            new Vector2(-1, -1),
            new Vector2(1, 1),
            new Vector2(-1, -1),
            new Vector2(-1, 1)
        };

    }
}
/// <summary>
/// A collection of utility functions for drawing simple visual effects
/// </summary>
public static class DrawUtilities
{
    extension(List<VertexPositionColorTexture> vertices)
    {
        public int PrimitiveCount2PerVertex => vertices.Count / 2;
    }
    public static readonly short[] Indices = PrepareIndicesForDrawing(12288 / 4); 
    public delegate Color GetTrailColor(float completionRatio);
    public delegate float GetTrailWidth(float completionRatio);

    public static DepthStencilState WriteToStencil
    {
        get
        {
            field = new DepthStencilState
            {
                StencilEnable = true,
                StencilFunction = CompareFunction.Always,
                StencilPass = StencilOperation.Replace,
                ReferenceStencil = 0,
                DepthBufferEnable = false,
            };
            return field;
        }
    }

    public static DepthStencilState RenderOnlyInStencil
    {
        get
        {
            field = new DepthStencilState
            {
                StencilEnable = true,
                StencilFunction = CompareFunction.LessEqual,
                StencilPass = StencilOperation.Keep,
                ReferenceStencil = 0,
                DepthBufferEnable = false,
            };
            return field;
        }
    }
    public static Color Prismatic
    {
        get
        {
            Color red = Color.Red;
            red.ScrollHue(Main.rand.NextFloat(0, 360f));
            return red;
        }
    }


    public static void DrawWithBasicEffect(VertexPositionColorTexture[] batch, Asset<Texture2D> texture)
    {
        var primCount = batch.Length / 2;
        var stemTex = AssetReferences.Assets.Textures.Darkspace.Tiles.DarkspaceShroomStem.Asset;
        var pass = AssetReferences.Assets.Effects.CrystalShaders.SpriteDrawing.CreatePrimitivesPass();
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;//TrailDrawer.SpritebatchTransformMatrix(Main.spriteBatch, Main.GameViewMatrix.TransformationMatrix);
        pass.Parameters.spriteTexture = texture.Value;
        pass.Parameters.spriteTex = new()
        {
            Texture = texture.Value,
            Sampler = SamplerState.PointWrap
        };
        pass.Apply();
        DrawUtilities.DrawUserIndexedPrimitivesWithEffect(batch, DrawUtilities.Indices, primCount, pass.Shader);
    }
    public static short[] PrepareIndicesForDrawingAnchors(int length)
    {
        int connectIndex = 0;
        var indicesSpan = new short[length * 6];
        for (int i = 0; i < indicesSpan.Length; i += 6)
        {
            indicesSpan[i] = (short)(connectIndex + 0);
            indicesSpan[i + 1] = (short)(connectIndex + 2);
            indicesSpan[i + 2] = (short)(connectIndex + 1);
            indicesSpan[i + 3] = (short)(connectIndex + 1);
            indicesSpan[i + 4] = (short)(connectIndex + 2);
            indicesSpan[i + 5] = (short)(connectIndex + 3);
            connectIndex += 4;
        }
        return indicesSpan;
    }

    public static VertexPositionColorTexture[] FillVertexArray(int numPoints,
        Func<float, Color> colorFunc,
        Vector2 topLeftAnchor,
        Vector2 topRightAnchor,
        Vector2 bottomLeftAnchor, 
        Vector2 bottomRightAnchor)
    {


        int numVertices = (numPoints - 1) * 4;
        int index = 0;
        //  VertexPositionColorTexture[] vertices = new VertexPositionColorTexture[numVertices];
        var vertices = new VertexPositionColorTexture[numVertices];
        for (int i = 0; i < numPoints - 1; i++)
        {

            float uv = (float)i / (float)numPoints;
            float uv2 = (float)(i + 1) / (float)numPoints;


            Vector2 top1 = Vector2.Lerp(topLeftAnchor, bottomRightAnchor, uv);
            Vector2 bottom1 = Vector2.Lerp(topRightAnchor, bottomLeftAnchor, uv);

            Vector2 top2 = Vector2.Lerp(topLeftAnchor, bottomRightAnchor, uv2);
            Vector2 bottom2 = Vector2.Lerp(topRightAnchor, bottomLeftAnchor, uv2);
            Color col1 = colorFunc(uv);
            Color col2 = colorFunc(uv2);

            VertexPositionColorTexture topLeft = new VertexPositionColorTexture(new Vector3(top1, 0f), col1, new Vector2(uv, 0));
            VertexPositionColorTexture bottomLeft = new VertexPositionColorTexture(new Vector3(bottom1, 0f), col1, new Vector2(uv, 1));

            VertexPositionColorTexture topRight = new VertexPositionColorTexture(new Vector3(top2, 0f), col2, new Vector2(uv2, 0));
            VertexPositionColorTexture bottomRight = new VertexPositionColorTexture(new Vector3(bottom2, 0f), col2, new Vector2(uv2, 1));

            //0
            vertices[index++] = topLeft;
            //1
            vertices[index++] = bottomLeft;

            //2
            vertices[index++] = topRight;

    
     
            //3
            vertices[index++] = bottomRight;


        }

        return vertices;
    }

    public static void FillSwingTrailPoints(ref Vector2[] arr, Func<float, Vector2> pointFunction, float startingRatio, float distBack)
    {
        for(var i = 0; i < arr.Length; i++)
        {
            var ratio = startingRatio + distBack * i;
            ref var point = ref arr[i];
            point = pointFunction(ratio);
        }
    }

    public static void DrawCoolSlashEffectTrail(
        Vector2[] points, 
        Color topColor, 
        Color bottomColor,
        Func<float, float> getTrailWidth, 
        Func<float, Color> getTrailColor)
    {
        var pass = AssetReferences.Assets.Effects.Generic.CoolSlashTrail.CreatePrimitivesPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly;
        pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
        pass.Parameters.spriteSampler = new()
        {
            Texture = AssetReferences.Assets.LaserTextures.CoolSlashEffect.Asset.Value,
            Sampler = SamplerState.AnisotropicWrap
        };
        pass.Parameters.noiseSampler = new()
        {
            Texture = AssetReferences.Assets.NoiseTextures.PerlinNoise.Asset.Value,
            Sampler = SamplerState.AnisotropicWrap
        };
        pass.Parameters.topColor = topColor.ToVector4();
        pass.Parameters.bottomColor = bottomColor.ToVector4();
        pass.Apply();
        var gDevice = Main.graphics.GraphicsDevice;
        TrailDrawer.Draw(points, getTrailColor, getTrailWidth, pass.Shader);
    }
    public static Vector2[] GetBezierApproximation(Vector2[] controlPoints, int outputSegmentCount)
    {
        Vector2[] points = new Vector2[outputSegmentCount + 1];
        for (int i = 0; i <= outputSegmentCount; i++)
        {
            float t = (float)i / outputSegmentCount;
            points[i] = GetBezierPoint(t, controlPoints, 0, controlPoints.Length);
        }
        return points;
    }

    public static Vector2 GetBezierPoint(float t, Vector2[] controlPoints, int index, int count)
    {
        if (count == 1)
            return controlPoints[index];
        var P0 = GetBezierPoint(t, controlPoints, index, count - 1);
        var P1 = GetBezierPoint(t, controlPoints, index + 1, count - 1);
        return new Vector2((1 - t) * P0.X + t * P1.X, (1 - t) * P0.Y + t * P1.Y);
    }
    public static Vector2[] CalculateMeteorHammerChainPositions(Vector2 start, Vector2 end, float height)
    {
        Vector2 ownerPos = start;
        List<Vector2> controlPoints = new List<Vector2>();
        controlPoints.Add(start);

        Vector2 controlPoint1 = Vector2.Lerp(start, end, 0.25f);
     //   controlPoint1.Y += MathHelper.Lerp(64, 0, Easing.SpikeInOutBounce(unEasedLerpValue));
        controlPoints.Add(controlPoint1);
        controlPoints.Add(end);

        int numPoints = (int)(Vector2.Distance(start, end) / height);
        numPoints *= 2;
        Vector2[] chainPositions = GetBezierApproximation(controlPoints.ToArray(), numPoints);
        return chainPositions;
    }


    public static void DrawChain(SpriteBatch spriteBatch, ref Vector2[] chainPositions, SpritebatchDrawer drawer)
    {
        var hSquared = (float)(drawer.Height * drawer.Height);
        for (int i = 1; i < chainPositions.Length; i++)
        {
            Vector2 position = chainPositions[i];

            float rotation = (chainPositions[i] - chainPositions[i - 1]).ToRotation() - MathHelper.PiOver2; //Calculate rotation based on direction from last point
            float yScale = Vector2.DistanceSquared(chainPositions[i], chainPositions[i - 1]) / hSquared; //Calculate how much to squash/stretch for smooth chain based on distance between points

            Vector2 scale = new Vector2(1, yScale); // Stretch/Squash chain segment
            Color chainLightColor = Lighting.GetColor((int)position.X / 16, (int)position.Y / 16); //Lighting of the position of the chain segment
                                                                                                   //   Vector2 origin = new Vector2(chainTexture.Width / 2, chainTexture.Height); //Draw from center bottom of texture
            drawer.worldPosition = position;
            drawer.color = chainLightColor;
            drawer.rotation = rotation;
            //drawer.scale = scale;
            spriteBatch.Draw(drawer);
            //spriteBatch.Draw(chainTexture, position - Main.screenPosition, null, chainLightColor, rotation, origin, scale, SpriteEffects.None, 0);
        }
    }

    /// <summary>
    /// Draws an after image trail that is additively drawn, using the A = 0 method.
    /// </summary>
    /// <param name="projectile"></param>
    /// <param name="startColor"></param>
    /// <param name="endColor"></param>
    /// <param name="alpha"></param>
    public static void DrawAdditiveFadingTrail(Projectile projectile, Color startColor, Color endColor, float alpha)
    {
        foreach (OldPosition oldPos in projectile.IterateOldPosBackwards())
        {
            var afDrawer = projectile.Drawer;
            afDrawer.color = Color.Lerp(startColor, endColor, oldPos.progress) * alpha;
            afDrawer.color.A = 0;
            afDrawer.rotation = projectile.oldRot[oldPos.index];
            afDrawer.worldPosition = oldPos.position + projectile.Size * 0.5f;
            Main.spriteBatch.Draw(afDrawer);
        }
    }

    public static short[] PrepareIndicesForDrawingWrappedAround(int length)
    {
        int connectIndex = 0;
        short[] indicesSpan = new short[length * 6];
        int vertexCount = length * 4;
        for (int i = 0; i < indicesSpan.Length; i += 6)
        {
            indicesSpan[i] = (short)(connectIndex + 0);
            indicesSpan[i + 1] = (short)(connectIndex + 1);
            indicesSpan[i + 2] = (short)(connectIndex + 2);
            indicesSpan[i + 3] = (short)(connectIndex + 2);
            indicesSpan[i + 4] = (short)(connectIndex + 3);
            indicesSpan[i + 5] = (short)(connectIndex + 1);
            connectIndex += 4;
        }


        return indicesSpan;
    }

    /// <summary>
    /// Prepares indices for a set of quads
    /// </summary>
    /// <param name="length"></param>
    /// <returns></returns>
    public static short[] PrepareIndicesForDrawing(int length)
    {
        int connectIndex = 0;
        Span<short> indicesSpan = stackalloc short[length * 6];
        for (int i = 0; i < indicesSpan.Length; i += 6)
        {
            indicesSpan[i] = (short)(connectIndex + 0);
            indicesSpan[i + 1] = (short)(connectIndex + 1);
            indicesSpan[i + 2] = (short)(connectIndex + 2);
            indicesSpan[i + 3] = (short)(connectIndex + 2);
            indicesSpan[i + 4] = (short)(connectIndex + 3);
            indicesSpan[i + 5] = (short)(connectIndex + 1);
            connectIndex += 4;
        }
        return indicesSpan.ToArray();
    }

    public static void DrawOutlinedRectangle(SpriteBatch spriteBatch, in Rectangle rectangle, in Color color, in int outlineSize)
    {
        var top = new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, outlineSize);
        var bottom = new Rectangle(rectangle.Left, rectangle.Bottom - outlineSize, rectangle.Width, outlineSize);
        var left = new Rectangle(rectangle.Left, rectangle.Top, outlineSize, rectangle.Height);
        var right = new Rectangle(rectangle.Right - outlineSize, rectangle.Top, outlineSize, rectangle.Height);

        var square = AssetReferences.Assets.GlowMasks.WhiteSquare.Asset.Value;
        spriteBatch.Draw(square, top, color);
        spriteBatch.Draw(square, bottom, color);
        spriteBatch.Draw(square, left, color);
        spriteBatch.Draw(square, right, color);

    }

    /// <summary>
    /// Draws indexed primitives with an effect then reverts back to the previous graphics device state afterward
    /// </summary>
    /// <typeparam name="VertexType"></typeparam>
    /// <param name="arr"></param>
    /// <param name="indices"></param>
    /// <param name="effect"></param>
    public static void DrawUserIndexedPrimitivesWithEffect<VertexType>(VertexType[] arr, short[] indices, Effect effect)
        where VertexType : struct, IVertexType
    {
        GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
        foreach (var pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
        }
        graphicsDevice.RasterizerState = RasterizerState.CullNone;
        graphicsDevice.DrawUserIndexedPrimitives<VertexType>(
          PrimitiveType.TriangleList, arr, 0, arr.Length, indices, 0, indices.Length / 3);
    }
    public static void DrawUserIndexedPrimitivesWithEffect<VertexType>(VertexType[] arr, short[] indices, int primitiveCount, Effect effect)
        where VertexType : struct, IVertexType
    {
        GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
        foreach (var pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
        }
        graphicsDevice.RasterizerState = RasterizerState.CullNone;
        graphicsDevice.DrawUserIndexedPrimitives<VertexType>(
          PrimitiveType.TriangleList, arr, 0, arr.Length, indices, 0, primitiveCount);
    }
    public static void DrawUserIndexedPrimitivesWithEffect<VertexType>(VertexType[] arr, int[] indices, Effect effect)
        where VertexType : struct, IVertexType
    {
        GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
        foreach (var pass in effect.CurrentTechnique.Passes)
        {
            pass.Apply();
        }
        graphicsDevice.DrawUserIndexedPrimitives<VertexType>(
          PrimitiveType.TriangleList, arr, 0, arr.Length, indices, 0, arr.Length / 2);
    }

    /// <summary>
    /// Prepares vertices for a basic trail
    /// </summary>
    /// <param name="oldPos"></param>
    /// <param name="colorFunc"></param>
    /// <param name="widthFunc"></param>
    /// <param name="offset"></param>
    /// <returns></returns>
    public static VertexPositionColorTexture[] PrepareSimpleTrailing(
        Vector2[] oldPos,
        Func<float, Color> colorFunc,
        Func<float, float> widthFunc,
        Vector2? offset = null)
    {


        Vector2 trailOffset = offset == null ? Vector2.Zero : (Vector2)offset;
        float numPoints = oldPos.Length * 2;

        oldPos = DrawUtilities.PruneFarPoints(oldPos);

        if (oldPos.Length <= 2)
            return new VertexPositionColorTexture[4];

        numPoints = oldPos.Length * 2;
        Vector2[] trailingPoints = CommonDrawing.CatmullRomSplineInterpolation(oldPos, numPoints);
        return TrailVertexHelper.FillVertexArray(trailingPoints, colorFunc, widthFunc, trailOffset);
    }
    public static VertexPositionColorTexture[] PrepareSimpleTrailingNoSmoothing(
        Vector2[] oldPos,
        Func<float, Color> colorFunc,
        Func<float, float> widthFunc,
        Vector2? offset = null,
        bool skipPrune = false)
    {


        Vector2 trailOffset = offset == null ? Vector2.Zero : (Vector2)offset;
        float numPoints = oldPos.Length * 2;
        if(!skipPrune)
            oldPos = DrawUtilities.PruneFarPoints(oldPos);

        if (oldPos.Length <= 2)
            return new VertexPositionColorTexture[4];


        //        Vector2[] trailingPoints = CommonDrawing.CatmullRomSplineInterpolation(oldPos, numPoints);
        return TrailVertexHelper.FillVertexArray(oldPos, colorFunc, widthFunc, trailOffset);
    }
    public static VertexPositionColorTexture[] FillTrailVertices(TrailPreparation trailPreparation)
    {
        Vector2 trailOffset = trailPreparation.Offset == null ? Vector2.Zero : (Vector2)trailPreparation.Offset;
        float numPoints = trailPreparation.Points.Length * 2;
        if (!trailPreparation.SkipPruneFar)
        {
            var oldPos = DrawUtilities.PruneFarPoints(trailPreparation.Points);

            if (oldPos.Length <= 2)
                return new VertexPositionColorTexture[4];
            return TrailVertexHelper.FillVertexArray(oldPos, trailPreparation.ColorFunction, trailPreparation.WidthFunction, trailOffset);
        }


        if (trailPreparation.Points.Length <= 2)
            return new VertexPositionColorTexture[4];

        return TrailVertexHelper.FillVertexArray(trailPreparation.Points, trailPreparation.ColorFunction, trailPreparation.WidthFunction, trailOffset);
    }
    public static VertexPositionColorTexture[] PreparedWrappedTrailing(
        Vector2[] oldPos,
        Func<float, Color> colorFunc,
        Func<float, float> widthFunc,
        Vector2? offset = null)
    {


        Vector2 trailOffset = offset == null ? Vector2.Zero : (Vector2)offset;


        oldPos = DrawUtilities.PruneFarPoints(oldPos);

        if (oldPos.Length <= 2)
            return new VertexPositionColorTexture[4];


        //        Vector2[] trailingPoints = CommonDrawing.CatmullRomSplineInterpolation(oldPos, numPoints);
        return TrailVertexHelper.FillVertexArrayWrapped(oldPos, colorFunc, widthFunc, trailOffset);
    }
    public static BackgroundDrawParameters CalculateScaledBackgroundDraw(Vector2 textureSize)
    {
        Vector2 drawOrigin = textureSize * 0.5f;
        int sw = Main.screenWidth;
        int sh = Main.screenHeight;
        Rectangle drawRectangle = new Rectangle(0, 0, sw * 2, sh * 2);
        return new BackgroundDrawParameters(drawRectangle, -new Vector2(sw / 2, sh / 2));
    }

    public static Vector2 RandomScreenPositionForForegroundParticles()
    {
        float xPosition = Main.rand.Next(-(int)(Main.screenWidth * 0.52f), (int)(Main.screenWidth * 0.52f));
        float yPosition = Main.rand.NextFloat(-Main.screenHeight * 0.52f, 0);
        Vector2 pos = Main.LocalPlayer.Center + new Vector2(xPosition, yPosition);
        return pos;
    }

    public static Vector2 RandomPositionForParticlesAroundPlayer()
    {
        float wRange = Main.screenWidth * 0.5F;
        float hRange = Main.screenHeight * 0.5F;
        float xPosition = Main.rand.NextFloat(-wRange, wRange);
        float yPosition = Main.rand.NextFloat(-hRange, hRange);
        Vector2 pos = Main.LocalPlayer.Center + new Vector2(xPosition, yPosition);
        return pos;
    }
    public static Vector2 RandomPositionForParticlesAroundPlayerWide()
    {
        float wRange = Main.screenWidth ;
        float hRange = Main.screenHeight ;
        float xPosition = Main.rand.NextFloat(-wRange, wRange);
        float yPosition = Main.rand.NextFloat(-hRange, hRange);
        Vector2 pos = Main.LocalPlayer.Center + new Vector2(xPosition, yPosition);
        return pos;
    }

    public static Vector2 TryFindRandomWetPositionAroundPlayer(int maxAttempts)
    {
        for(var x = 0; x < maxAttempts; x++)
        {
            var pos = RandomPositionForParticlesAroundPlayer();
            var tc = pos.ToTileCoordinates();
            tc = TileUtilities.Clamp(tc);
            var tile = Main.tile[tc];
            if (tile.LiquidAmount > 0)
                return pos;
        }
        return new Vector2(9999);
    }


    public static Vector2 CalculateScreenOffset(Rectangle drawLocation, float scale = 1f)
    {
        Vector2 texelSize = Vector2.One / new Vector2(drawLocation.Width, drawLocation.Height);
        Vector2 screenoffset = Main.screenPosition * texelSize;
        screenoffset *= (1f / scale);
        return screenoffset;
    }
    public static Vector2[] PruneFarPoints(Vector2[] oldPos)
    {
        float tooFar = 1000 * 1000;
        List<Vector2> prunedPoints = new List<Vector2>();
        Vector2 prevAddedPoint = oldPos[0];
        for (int i = 0; i < oldPos.Length - 1; i++)
        {
            Vector2 cur = oldPos[i];
            Vector2 next = oldPos[i + 1];
            float d = Vector2.DistanceSquared(cur, next);
            if (cur == Vector2.Zero || d > tooFar)
            {
                break;
            }
            else
            {
                float d2 = Vector2.DistanceSquared(cur, prevAddedPoint);
                if (d2 < 4)
                    continue;

                prevAddedPoint = cur;

                prunedPoints.Add(cur);
            }

        }
        return prunedPoints.ToArray();

    }
    public static Vector2[] PruneFarPointsAddStartPoint(Vector2[] oldPos)
    {
        float tooFar = 1000 * 1000;
        List<Vector2> prunedPoints = new List<Vector2>();
        Vector2 prevAddedPoint = oldPos[0];
        for (int i = 0; i < oldPos.Length - 1; i++)
        {
            Vector2 cur = oldPos[i];
            Vector2 next = oldPos[i + 1];
            float d = Vector2.DistanceSquared(cur, next);
            if (cur == Vector2.Zero || d > tooFar)
            {
                break;
            }
            else
            {
                float d2 = Vector2.DistanceSquared(cur, prevAddedPoint);
                if (d2 < 4)
                    continue;

                prevAddedPoint = cur;

                prunedPoints.Add(cur);
            }

        }
        if (prunedPoints.Count > 0)
            prunedPoints.Add(prunedPoints[0]);
        return prunedPoints.ToArray();

    }
    /// <summary>
    /// Takes in a value between 0-1 and interpolates between colors throughout the input array
    /// </summary>
    /// <param name="lerpValue"></param>
    /// <param name="colors"></param>
    /// <returns></returns>
    public static Color InterpolateColorArray(float lerpValue, params Color[] colors)
    {
        int currentIndex = (int)MathF.Floor(lerpValue * colors.Length) % colors.Length;
        int nextIndex = (currentIndex + 1) % colors.Length;
        float stepSize = 1f / colors.Length;

        Color currentColor = colors[currentIndex];
        Color nextColor = colors[nextIndex];

        float localProgress = (lerpValue - (stepSize * currentIndex)) / stepSize;
        Color interpolatedColor = Color.Lerp(currentColor, nextColor, localProgress);
        return interpolatedColor;
    }
    public static Gradient InterpolateGradientArray(float lerpValue, params Gradient[] colors)
    {
        int currentIndex = (int)MathF.Floor(lerpValue * colors.Length) % colors.Length;
        int nextIndex = (currentIndex + 1) % colors.Length;
        float stepSize = 1f / colors.Length;

        Gradient currentColor = colors[currentIndex];
        Gradient nextColor = colors[nextIndex];

        float localProgress = (lerpValue - (stepSize * currentIndex)) / stepSize;
        Gradient interpolatedColor = Gradient.Lerp(currentColor, nextColor, localProgress);
        return interpolatedColor;
    }



    /// <summary>
    /// This was used for the tornado line streaks, which creates 2 vertices for every point
    /// </summary>
    /// <param name="vertexCount"></param>
    /// <returns></returns>
    public static short[] TexturedQuadUpDownPattern(int vertexCount)
    {
        int connectIndex = 0;
        var indices = new short[vertexCount * 6];
        for (short i = 0; i < indices.Length; i += 6)
        {
            indices[i] = (short)(connectIndex + 0);
            indices[i + 1] = (short)(connectIndex + 1);
            indices[i + 2] = (short)(connectIndex + 3);
            indices[i + 3] = (short)(connectIndex + 0);
            indices[i + 4] = (short)(connectIndex + 2);
            indices[i + 5] = (short)(connectIndex + 3);
            connectIndex += 2;
        }
        return indices;
    }

    public static int[] TexturedQuadIndices(int vertexCount)
    {
        int connectIndex = 0;
        int[] indices = new int[vertexCount * 6];
        for (int i = 0; i < indices.Length; i += 6)
        {
            indices[i] = connectIndex + 0;
            indices[i + 1] = connectIndex + 2;
            indices[i + 2] = connectIndex + 3;
            indices[i + 3] = connectIndex + 0;
            indices[i + 4] = connectIndex + 1;
            indices[i + 5] = connectIndex + 3;
            connectIndex += 4;
        }
        return indices;
    }

    public static int[] QuadIndices(int vertexCount)
    {
        int connectIndex = 0;
        int[] indices = new int[vertexCount * 6];
        for (int i = 0; i < indices.Length; i += 6)
        {
            indices[i] = connectIndex + 0;
            indices[i + 1] = connectIndex + 1;
            indices[i + 2] = connectIndex + 2;
            indices[i + 3] = connectIndex + 2;
            indices[i + 4] = connectIndex + 3;
            indices[i + 5] = connectIndex + 1;
            connectIndex += 4;
        }
        return indices;
    }

    public static void IncreaseHueBy(ref Color color, float value)
    {
        Vector3 hsv = RgbToHsv(color.R, color.G, color.B);
        hsv.X += value;

        Vector3 rgb = HsvToRgb(hsv);


        color.R = (byte)(rgb.X);
        color.G = (byte)(rgb.Y);
        color.B = (byte)(rgb.Z);
    }

    //Reference: https://www.geeksforgeeks.org/dsa/program-change-rgb-color-model-hsv-color-model/

    public static Vector3 RgbToHsv(Color color) => RgbToHsv(color.ToVector3());
    public static Vector3 RgbToHsv(Vector3 rgb) => RgbToHsv(rgb.X, rgb.Y, rgb.Z);
    public static Vector3 RgbToHsv(float r, float g, float b)
    {
        Vector3 hsv;
        float min, max, delta;
        min = Math.Min(Math.Min(r, g), b);
        max = Math.Max(Math.Max(r, g), b);
        hsv.Z = max;
        delta = max - min;
        if (max != 0)
        {
            hsv.Y = delta / max;

            if (r == max)
                hsv.X = (g - b) / delta;
            else if (g == max)
                hsv.X = 2 + (b - r) / delta;
            else
                hsv.X = 4 + (r - g) / delta;
            hsv.X *= 60;
            if (hsv.X < 0)
                hsv.X += 360;
        }
        else
        {
            hsv.Y = 0;
            hsv.X = -1;
        }
        return hsv;

    }
    public static Vector3 HsvToRgb(Vector3 hsv)
    {
        float h = hsv.X;
        float s = hsv.Y;
        float v = hsv.Z;

        float r, g, b;


        h = h - ((int)(h / 360) * 360);

        int i;
        float f, p, q, t;
        if (s == 0)
        {
            r = g = b = v;
            return new Vector3(r, g, b);
        }
        h /= 60;

        i = (int)h;
        f = h - i;
        p = v * (1 - s);
        q = v * (1 - s * f);
        t = v * (1 - s * (1 - f));
        switch (i)
        {
            case 0:
                r = v;
                g = t;
                b = p;
                break;
            case 1:
                r = q;
                g = v;
                b = p;
                break;
            case 2:
                r = p;
                g = v;
                b = t;
                break;
            case 3:
                r = p;
                g = q;
                b = v;
                break;
            case 4:
                r = t;
                g = p;
                b = v;
                break;
            default:
                r = v;
                g = p;
                b = q;
                break;
        }
        return new Vector3(r, g, b);
    }

    public static Vector2[] InterpolateBetweenPoints(Vector2 start, Vector2 end, float numPoints)
    {
        Vector2[] points = new Vector2[(int)numPoints];
        for (int i = 0; i < points.Length; i++)
        {
            ref Vector2 p = ref points[i];
            p = Vector2.Lerp(start, end, i / (float)(points.Length-1));
        }
        return points;
    }
    public static void InterpolateBetweenPointsNonAlloc(ref Vector2[] points, Vector2 start, Vector2 end)
    {
        for (int i = 0; i < points.Length; i++)
        {
            ref Vector2 p = ref points[i];
            p = Vector2.Lerp(start, end, i / (float)points.Length);
        }
    }
    public static void DrawSpriteAfterImage(SpriteBatch spriteBatch, Projectile projectile, Color startColor, Color endColor, float alpha)
    {
        SpritebatchDrawer spriteDrawer = SpritebatchDrawer.FromProjectile(projectile);
        DrawSpriteAfterImage(spriteBatch, spriteDrawer, projectile.oldPos, projectile.oldRot, startColor, endColor, alpha, projectile.Size * 0.5f);
    }

    public static void DrawSpriteAfterImage(SpriteBatch spriteBatch, SpritebatchDrawer spriteDrawer, Vector2[] oldPos, float[] oldRot, Color startColor, Color endColor, float alpha, Vector2? offset = null)
    {
        Vector2 o = offset.HasValue ? offset.Value : Vector2.Zero;
        for (int i = 0; i < oldPos.Length; i++)
        {
            Vector2 pos = oldPos[i] + o;
            spriteDrawer.rotation = oldRot[i];
            spriteDrawer.worldPosition = pos;
            float ratio = i / (float)oldPos.Length;
            spriteDrawer.color = Color.Lerp(startColor, endColor, ratio) * alpha;
            spriteBatch.Draw(spriteDrawer);
        }
    }

    public static Vector2[] TrailLocalRectanglePoints(in Vector2[] oldPos, in Vector2 center, Rectangle worldRectangle)
    {

        Vector2[] particles = new Vector2[oldPos.Length];
        for (int i = 0; i < particles.Length; i++)
        {
            ref Vector2 particle = ref particles[i];
            particle = oldPos[i];
            particle = DrawUtilities.WorldToScreenCoordinates(particle, worldRectangle);
        }
        ;
        return (particles);
    }


    public static Vector2[] TrailLocalRectanglePoints(in Vector2[] oldPos, in Vector2 center, Rectangle worldRectangle, Vector2 offset)
    {

        Vector2[] particles = new Vector2[oldPos.Length];
        for (int i = 0; i < particles.Length; i++)
        {
            ref Vector2 particle = ref particles[i];
            particle = oldPos[i] + offset;
            particle = DrawUtilities.WorldToScreenCoordinates(particle, worldRectangle);
        }
        ;
        return (particles);
    }

    /// <summary>
    /// Returns normalized trail coordinates between 0-1 within the rectangle boundaries of the projectile
    /// This allow for rendering a trail in a single quad with some shaders, no vertices required!
    /// </summary>
    /// <param name="projectile"></param>
    /// <param name="padding"></param>
    /// <returns></returns>
    public static (Vector2[], Rectangle) TrailLocalRectanglePoints(Projectile projectile, float padding = 32)
    {
        return TrailLocalRectanglePoints(projectile.oldPos, projectile.Center, padding);
    }

    /// <summary>
    /// Returns normalized trail coordinates between 0-1 within the rectangle boundaries of the projectile
    /// This allow for rendering a trail in a single quad with some shaders, no vertices required!
    /// </summary>
    /// <param name="projectile"></param>
    /// <param name="padding"></param>
    /// <returns></returns>
    public static (Vector2[], Rectangle) TrailLocalRectanglePoints(in Vector2[] oldPos, in Vector2 center, in float padding = 32)
    {
        Vector2 min = center;
        Vector2 max = center;
        for (int i = 0; i < oldPos.Length; i++)
        {
            min = Vector2.Min(min, oldPos[i]);
            max = Vector2.Max(max, oldPos[i]);
        }
        min -= new Vector2(padding);
        max += new Vector2(padding);

        int sizeX = (int)(max.X - min.X);
        int sizeY = (int)(max.Y - min.Y);
        int size = Math.Max(sizeX, sizeY);

        Rectangle worldRectangle = new Rectangle(
            (int)min.X, (int)min.Y, size, size);

        Vector2[] particles = new Vector2[oldPos.Length];
        for (int i = 0; i < particles.Length; i++)
        {
            ref Vector2 particle = ref particles[i];
            particle = oldPos[i];
            particle = DrawUtilities.WorldToScreenCoordinates(particle, worldRectangle);
        }
        Rectangle screenRectangle = worldRectangle;
        screenRectangle.X -= (int)Main.screenPosition.X;
        screenRectangle.Y -= (int)Main.screenPosition.Y;
        return (particles, screenRectangle);
    }
    public static Vector2 RandomPositionInNPCRect(this NPC npc)
    {
        Vector2 pos = new Vector2();
        pos.X = Main.rand.Next(0, npc.width);
        pos.Y = Main.rand.Next(0, npc.height);
        pos += npc.position;
        return pos;
    }

    public static Vector2 TexelSize => Vector2.One / new Vector2(Main.screenWidth, Main.screenHeight);
    public static Vector2 WorldToScreenCoordinates(Vector2 worldPos)
    {
        Vector2 screenPos = new Vector2();
        screenPos.X = (worldPos.X - Main.screenPosition.X) / Main.screenWidth;
        screenPos.Y = (worldPos.Y - Main.screenPosition.Y) / Main.screenHeight;
        return screenPos;
    }
    public static Vector2 WorldToScreenCoordinates(Vector2 worldPos, Rectangle worldDrawRect)
    {
        Vector2 screenPos = new Vector2();
        screenPos.X = (worldPos.X - worldDrawRect.X) / worldDrawRect.Width;
        screenPos.Y = (worldPos.Y - worldDrawRect.Y) / worldDrawRect.Height;
        return screenPos;
    }
    public static void DrawScreenRectangle(this SpriteBatch sb, Color? overrideColor = null)
    {
        Color drawColor = overrideColor.HasValue ? overrideColor.Value : Color.White;
        Rectangle drawRect = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
        sb.Draw(TextureAssets.BlackTile.Value, drawRect, drawColor);
    }

    public static Rectangle CenterRectangle(Rectangle rectangle, int newWidth, int newHeight)
    {
        Vector2 center = rectangle.Center();
        return CenterRectangle(center, newWidth, newHeight);
    }
    public static Rectangle CenterRectangle(Vector2 worldPosition, int width, int height)
    {
        int top = (int)worldPosition.Y - height / 2;
        int left = (int)worldPosition.X - width / 2;
        return new Rectangle(left, top, width, height);
    }

    public static void DrawScreenRectangle(this SpriteBatch sb, Rectangle screenRect, Color? overrideColor = null)
    {
        Color drawColor = overrideColor.HasValue ? overrideColor.Value : Color.White;
        sb.Draw(TextureAssets.BlackTile.Value, screenRect, drawColor);
    }

    public static SpritebatchDrawer GetDrawer(this Asset<Texture2D> textureAsset, Vector2 worldPosition)
    {
        return SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, worldPosition);
    }

    public static void Draw(this SpriteBatch spriteBatch, SpritebatchDrawer drawer)
    {
        if (drawer.dstRect.HasValue)
        {
            spriteBatch.Draw(drawer.texture, drawer.dstRect.Value, drawer.sourceRect, drawer.color, drawer.rotation, drawer.drawOrigin, drawer.spriteEffects, 0);
            return;
        }
        spriteBatch.Draw(drawer.texture, drawer.worldPosition - Main.screenPosition, drawer.sourceRect, drawer.color, drawer.rotation, drawer.drawOrigin, drawer.scale, drawer.spriteEffects, 0);
    }

    public static void DrawBasicGlow(SpriteBatch spriteBatch, Vector2 position, float scale, Color color)
    {
        SpritebatchDrawer glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset, position);
        glowDrawer.color = color;
        glowDrawer.color.A = 0;
        glowDrawer.scale *= scale;
        spriteBatch.Draw(glowDrawer);
    }
}

public static class SpriteBatchExtensions
{
    /// <summary>
    /// Ends the spritebatch and spits out the parameters it was using to draw
    /// </summary>
    /// <param name="spriteBatch"></param>
    /// <param name="parameters"></param>
    public static void EndOut(this SpriteBatch spriteBatch, out SpritebatchParams parameters)
    {
        parameters = spriteBatch.Parameters;
        if (spriteBatch.beginCalled)
        {
            spriteBatch.End();
        }
        

    }

    extension(SpriteBatch spriteBatch)
    {
        /// <summary>
        /// Retrieves the parameters from the sprite batch
        /// </summary>
        public SpritebatchParams Parameters => SpritebatchParams.FromSpritebatch(spriteBatch);
    }
}

/// <summary>
/// A collection of helper function for the sprite batch
/// </summary>
public static class SB
{
    public static SpritebatchParams InWorldScaled
    {
        get
        {
            SpritebatchParams starter = new SpritebatchParams();
            starter.blendState = BlendState.AlphaBlend;
            starter.samplerState = SamplerState.PointClamp;
            starter.sortMode = SpriteSortMode.Deferred;
            starter.depthStencilState = DepthStencilState.None;
            starter.effect = null!;
            starter.matrix = Main.GameViewMatrix.TransformationMatrix;
            starter.rasterizerState = Main.Rasterizer;
            return starter;
        }
    }
    public static SpritebatchParams InWorldUnscaled
    {
        get
        {
            SpritebatchParams starter = new SpritebatchParams();
            starter.blendState = BlendState.AlphaBlend;
            starter.samplerState = SamplerState.PointClamp;
            starter.sortMode = SpriteSortMode.Deferred;
            starter.depthStencilState = DepthStencilState.None;
            starter.effect = null!;
            starter.matrix = Matrix.identity;
            starter.rasterizerState = Main.Rasterizer;
            return starter;
        }
    }
}
/// <summary>
/// Accesses the current parameters of the spritebatch
/// </summary>
public struct SpritebatchParams
{
    public BlendState blendState;
    public SamplerState samplerState;
    public RasterizerState rasterizerState;
    public DepthStencilState depthStencilState;
    public Effect effect;
    public SpriteSortMode sortMode;
    public Matrix matrix;
    public static SpritebatchParams FromSpritebatch(SpriteBatch spriteBatch)
    {
        SpritebatchParams starter = new SpritebatchParams();
        starter.blendState = spriteBatch.blendState;
        starter.samplerState = spriteBatch.samplerState;
        starter.sortMode = spriteBatch.sortMode;
        starter.depthStencilState = spriteBatch.depthStencilState;
        starter.effect = spriteBatch.customEffect;
        starter.matrix = spriteBatch.transformMatrix;
        starter.rasterizerState = spriteBatch.rasterizerState;
        return starter;
    }


    public void Begin(SpriteBatch spriteBatch)
    {
        spriteBatch.Begin(
            sortMode,
            blendState,
            samplerState,
            depthStencilState,
            rasterizerState,
            effect,
            matrix);
    }



    public static SpritebatchParams InWorldAndZoomed()
    {
        SpritebatchParams starter = new SpritebatchParams();
        starter.blendState = BlendState.AlphaBlend;
        starter.samplerState = SamplerState.PointClamp;
        starter.sortMode = SpriteSortMode.Deferred;
        starter.depthStencilState = DepthStencilState.None;
        starter.effect = null!;
        starter.matrix = Main.GameViewMatrix.TransformationMatrix;
        starter.rasterizerState = Main.Rasterizer;
        return starter;
    }
    public static SpritebatchParams UI
    {
        get
        {
            SpritebatchParams starter = new SpritebatchParams();
            starter.blendState = BlendState.AlphaBlend;
            starter.samplerState = SamplerState.LinearClamp;
            starter.sortMode = SpriteSortMode.Deferred;
            starter.depthStencilState = DepthStencilState.None;
            starter.effect = null!;
            starter.matrix = Main.UIScaleMatrix;
            starter.rasterizerState = Main.Rasterizer;
            return starter;
        }
    }

}

public static class SpritebatchDrawExtensions
{
    public static void Begin(this SpriteBatch spriteBatch, SpritebatchParams spritebatchParams) => spritebatchParams.Begin(spriteBatch);
    public static SpritebatchContext Ctx(this SpriteBatch spriteBatch, SpritebatchParams requiredParameters) => new SpritebatchContext(spriteBatch, requiredParameters);

    extension(Projectile projectile)
    {
        public SpritebatchDrawer Drawer => SpritebatchDrawer.FromProjectile(projectile);
    }
}
#nullable enable
public struct SpritebatchContext : IDisposable
{
    private SpritebatchParams? _oldParameters;
    private SpriteBatch? _spriteBatch;

    public SpritebatchParams spriteBatchParameters;
    public SpritebatchContext(SpriteBatch spriteBatch, SpritebatchParams requiredParameters)
    {
        spriteBatchParameters = requiredParameters;
        _spriteBatch = spriteBatch;
        bool beginCalled = spriteBatch.beginCalled;
        if (beginCalled)
        {
            _oldParameters = SpritebatchParams.FromSpritebatch(spriteBatch);
            spriteBatch.End();
        }
        spriteBatch.Begin(spriteBatchParameters);
    }


    public void EndAndTryResume(SpriteBatch spriteBatch)
    {
        //This should only be used with a using statement, which means this will always be called immediately after it exits scope
        //So begin can be assumed to have been called here
        spriteBatch.End();

        //If there's old parameters that means a batch is being interuppted, so we shouldresume it right after
        //It remembers the old parameters so it doesn't matter where this is being called!
        if (_oldParameters.HasValue)
        {
            spriteBatch.Begin(_oldParameters.Value);
            _oldParameters = null;
        }
    }

    public void Dispose()
    {
        EndAndTryResume(_spriteBatch!);
    }
}

/// <summary>
/// Encapsulates parameters for starting a spritebatch so we don't have to call begin and end everytime
/// This should only be used with a using statement after using one of the static .Begin() functions
/// </summary>
public struct SpritebatchStarter :
    IDisposable
{
    private SpritebatchParams? _oldParameters;
    private SpriteBatch? _spriteBatch;

    public required SpritebatchParams spriteBatchParameters;

    //TODO: check if parameters match and do not restart the spritebatch if they do

    /// <summary>
    /// Begins a spritebatch with these parameters, if begin has already been called it will be ended
    /// </summary>
    /// <param name="spriteBatch"></param>
    public void Begin(SpriteBatch spriteBatch)
    {
        _spriteBatch = spriteBatch;
        bool beginCalled = spriteBatch.beginCalled;
        if (beginCalled)
        {
            _oldParameters = SpritebatchParams.FromSpritebatch(spriteBatch);
            spriteBatch.End();
        }
        spriteBatch.Begin(spriteBatchParameters);
    }

    public void EndAndTryResume(SpriteBatch spriteBatch)
    {
        //This should only be used with a using statement, which means this will always be called immediately after it exits scope
        //So begin can be assumed to have been called here
        spriteBatch.End();

        //If there's old parameters that means a batch is being interuppted, so we shouldresume it right after
        //It remembers the old parameters so it doesn't matter where this is being called!
        if (_oldParameters.HasValue)
        {
            spriteBatch.Begin(_oldParameters.Value);
            _oldParameters = null;
        }
    }

    public static SpritebatchStarter Begin(SpriteBatch spriteBatch, SpritebatchParams spritebatchParams)
    {
        SpritebatchStarter starter = new SpritebatchStarter()
        {
            spriteBatchParameters = spritebatchParams
        };
        starter._oldParameters = null;
        starter.Begin(spriteBatch);
        return starter;
    }

    public void Dispose()
    {
        EndAndTryResume(_spriteBatch!);
    }
}
#nullable disable
/// <summary>  
/// Helper struct for using the spritebatch to draw things
/// </summary>
public struct SpritebatchDrawer
{
    public Texture2D texture;
    public Vector2 worldPosition;
    public Rectangle? dstRect;
    public Rectangle? sourceRect;
    public Color color;
    public float rotation;
    public Vector2 drawOrigin;
    public SpriteEffects spriteEffects;
    public Vector2 scale;
    public int Height => sourceRect.HasValue ? sourceRect.Value.Height : texture.Height;
    public int Width => sourceRect.HasValue ? sourceRect.Value.Width : texture.Width;
    public Vector2 Size => new Vector2(Width, Height);

    public (float left, float right, float top, float bottom) GetTexCoords()
    {
        (float left, float right, float top, float bottom) coords;
        coords.left = sourceRect.Value.Left / (float)texture.Width;
        coords.right = sourceRect.Value.Right / (float)texture.Width;
        coords.top = sourceRect.Value.Top / (float)texture.Height;
        coords.bottom = sourceRect.Value.Bottom / (float)texture.Height;
        return coords;
    }
    public (float left, float right, float top, float bottom) GetTexCoordsInterpolate(Vector2 start, Vector2 end)
    {
        (float left, float right, float top, float bottom) coords = GetTexCoords();


        (float left, float right, float top, float bottom) newCoords;
        newCoords.left = MathHelper.Lerp(coords.left, coords.right, start.X);
        newCoords.right = MathHelper.Lerp(coords.left, coords.right, end.Y);
        newCoords.top = MathHelper.Lerp(coords.top, coords.bottom, start.Y);
        newCoords.bottom = MathHelper.Lerp(coords.top, coords.bottom, end.Y);
        return newCoords;
    }

    public (float left, float right, float top, float bottom) GetTexCoords(Vector2 topLeft, Vector2 size)
    {
        (float left, float right, float top, float bottom) coords;
        coords.left = topLeft.X / (float)texture.Width;
        coords.right = (topLeft.Y + size.X) / (float)texture.Width;
        coords.top = topLeft.Y / (float)texture.Height;
        coords.bottom = (topLeft.Y + size.Y) / (float)texture.Height;
        return coords;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Apply(Projectile projectile, OldPosition oldPosition)
    {
        rotation = projectile.oldRot[oldPosition.index];
        worldPosition = oldPosition.position + projectile.Size * 0.5f;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Flip(ref float xPosition)
    {
        xPosition = sourceRect.Value.Width - xPosition;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void GridFrame(int frameIndex, int framesX, int framesY)
    {
        sourceRect = texture.GetFrame(frameIndex, framesX, framesY);
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void FlipVertically()
    {
        drawOrigin.Y = Size.Y - drawOrigin.Y;
        spriteEffects = SpriteEffects.FlipVertically;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void FlipHorizontally()
    {
        drawOrigin.X = Size.X - drawOrigin.X;
        spriteEffects = SpriteEffects.FlipHorizontally;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void VerticalFrame(int frameIndex, int frameCount)
    {
        sourceRect = texture.GetFrame(frameIndex, frameCount);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void LeftCenterOrigin()
    {
        Vector2 normalizedOrigin = new Vector2(0f, 0.5f);
        if (sourceRect.HasValue)
        {
            Rectangle rectangle = sourceRect.Value;
            drawOrigin = new Vector2(rectangle.Width, rectangle.Height) * normalizedOrigin;
        }
        else
        {
            drawOrigin = new Vector2(texture.Width, texture.Height) * normalizedOrigin;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void BottomLeftOrigin()
    {
        Vector2 normalizedOrigin = new Vector2(0f, 1f);
        if (sourceRect.HasValue)
        {
            Rectangle rectangle = sourceRect.Value;
            drawOrigin = new Vector2(rectangle.Width, rectangle.Height) * normalizedOrigin;
        }
        else
        {
            drawOrigin = new Vector2(texture.Width, texture.Height) * normalizedOrigin;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void RightCenterOrigin()
    {
        Vector2 normalizedOrigin = new Vector2(1f, 0.5f);
        if (sourceRect.HasValue)
        {
            Rectangle rectangle = sourceRect.Value;
            drawOrigin = new Vector2(rectangle.Width, rectangle.Height) * normalizedOrigin;
        }
        else
        {
            drawOrigin = new Vector2(texture.Width, texture.Height) * normalizedOrigin;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void BottomCenterOrigin()
    {
        if (sourceRect.HasValue)
        {
            Rectangle rectangle = sourceRect.Value;
            drawOrigin = new Vector2(rectangle.Width * 0.5f, rectangle.Height);
        }
        else
        {
            drawOrigin = new Vector2(texture.Width * 0.5f, texture.Height);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Origin(float xPct, float yPct)
    {
        if (sourceRect.HasValue)
        {
            Rectangle rectangle = sourceRect.Value;
            drawOrigin = new Vector2(rectangle.Width * xPct, rectangle.Height * yPct);
        }
        else
        {
            drawOrigin = new Vector2(texture.Width * xPct, texture.Height * yPct);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void TopCenterOrigin()
    {
        if (sourceRect.HasValue)
        {
            Rectangle rectangle = sourceRect.Value;
            drawOrigin = new Vector2(rectangle.Width * 0.5f, 0);
        }
        else
        {
            drawOrigin = new Vector2(texture.Width * 0.5f, 0);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CenterOrigin()
    {
        if (sourceRect.HasValue)
        {
            Rectangle rectangle = sourceRect.Value;
            drawOrigin = new Vector2(rectangle.Width * 0.5f, rectangle.Height * 0.5f);
        }
        else
        {
            drawOrigin = new Vector2(texture.Width * 0.5f, texture.Height * 0.5f);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromZTileDraw(Texture2D textureAsset, ZTileDrawData drawData)
    {

        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, drawData.drawPosition + Main.screenPosition);
        drawer.sourceRect = drawData.frame;
        drawer.color = drawData.drawColor;
        drawer.rotation = drawData.drawRotation;
        drawer.drawOrigin = drawData.drawOrigin;
        drawer.scale = drawData.drawScale;
        drawer.spriteEffects = drawData.spriteEffects;
        return drawer;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromZTileDraw(Asset<Texture2D> textureAsset, ZTileDrawData drawData)
    {
 
        SpritebatchDrawer drawer = SpritebatchDrawer.FromTextureGetLightingColor(textureAsset, drawData.drawPosition + Main.screenPosition);
        drawer.sourceRect = drawData.frame;
        drawer.color = drawData.drawColor;
        drawer.rotation = drawData.drawRotation;
        drawer.drawOrigin = drawData.drawOrigin;
        drawer.scale = drawData.drawScale;
        drawer.spriteEffects = drawData.spriteEffects;
        return drawer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromTextureGetLightingColor(Asset<Texture2D> textureAsset, Vector2 worldPosition)
    {
        SpritebatchDrawer spritebatchDrawer = new SpritebatchDrawer();
        spritebatchDrawer.texture = textureAsset.Value;
        spritebatchDrawer.worldPosition = worldPosition;
        spritebatchDrawer.sourceRect = null;
        spritebatchDrawer.color = Color.White.MultiplyRGB(Lighting.GetColor(worldPosition.ToTileCoordinates()));
        spritebatchDrawer.rotation = 0;
        spritebatchDrawer.drawOrigin = textureAsset.Size() * 0.5f;
        spritebatchDrawer.spriteEffects = SpriteEffects.None;
        spritebatchDrawer.scale = Vector2.One;
        return spritebatchDrawer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromTextureGetLightingColor(Texture2D textureAsset, Vector2 worldPosition)
    {
        var spritebatchDrawer = new SpritebatchDrawer();
        spritebatchDrawer.texture = textureAsset;
        spritebatchDrawer.worldPosition = worldPosition;
        spritebatchDrawer.sourceRect = null;
        spritebatchDrawer.color = Color.White.MultiplyRGB(Lighting.GetColor(worldPosition.ToTileCoordinates()));
        spritebatchDrawer.rotation = 0;
        spritebatchDrawer.drawOrigin = textureAsset.Size() * 0.5f;
        spritebatchDrawer.spriteEffects = SpriteEffects.None;
        spritebatchDrawer.scale = Vector2.One;
        return spritebatchDrawer;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromTextureWhite(Asset<Texture2D> textureAsset)
    {
        var spritebatchDrawer = new SpritebatchDrawer();
        spritebatchDrawer.texture = textureAsset.Value;
        spritebatchDrawer.sourceRect = null;
        spritebatchDrawer.color = Color.White;
        spritebatchDrawer.rotation = 0;
        spritebatchDrawer.drawOrigin = textureAsset.Size() * 0.5f;
        spritebatchDrawer.spriteEffects = SpriteEffects.None;
        spritebatchDrawer.scale = Vector2.One;
        return spritebatchDrawer;
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromTextureWhite(Texture2D textureAsset)
    {
        var spritebatchDrawer = new SpritebatchDrawer();
        spritebatchDrawer.texture = textureAsset;
        spritebatchDrawer.sourceRect = null;
        spritebatchDrawer.color = Color.White;
        spritebatchDrawer.rotation = 0;
        spritebatchDrawer.drawOrigin = textureAsset.Size() * 0.5f;
        spritebatchDrawer.spriteEffects = SpriteEffects.None;
        spritebatchDrawer.scale = Vector2.One;
        return spritebatchDrawer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromProjectile(Projectile projectile)
    {
        SpritebatchDrawer spritebatchDrawer = new SpritebatchDrawer();
        spritebatchDrawer.texture = TextureAssets.Projectile[projectile.type].Value;
        spritebatchDrawer.worldPosition = projectile.Center;
        spritebatchDrawer.sourceRect = projectile.Frame();
        spritebatchDrawer.color = Color.White.MultiplyRGB(Lighting.GetColor(projectile.position.ToTileCoordinates()));
        spritebatchDrawer.rotation = projectile.rotation;
        spritebatchDrawer.drawOrigin = spritebatchDrawer.sourceRect.Value.Size() * 0.5f;
        spritebatchDrawer.spriteEffects = projectile.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        spritebatchDrawer.scale = Vector2.One * projectile.scale;
        return spritebatchDrawer;
    }


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromNPC(NPC npc)
    {
        SpritebatchDrawer spritebatchDrawer = new SpritebatchDrawer();
        spritebatchDrawer.texture = TextureAssets.Npc[npc.type].Value;
        spritebatchDrawer.worldPosition = npc.Center;
        spritebatchDrawer.sourceRect = npc.frame;
        spritebatchDrawer.color = Color.White.MultiplyRGB(Lighting.GetColor(npc.position.ToTileCoordinates()));
        spritebatchDrawer.rotation = npc.rotation;
        spritebatchDrawer.drawOrigin = spritebatchDrawer.sourceRect.Value.Size() * 0.5f;
        spritebatchDrawer.spriteEffects = npc.spriteDirection == -1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        spritebatchDrawer.scale = Vector2.One * npc.scale;
        return spritebatchDrawer;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static SpritebatchDrawer FromItemInUI(Item item)
    {
        SpritebatchDrawer spritebatchDrawer = new SpritebatchDrawer();
        spritebatchDrawer.texture = TextureAssets.Item[item.type].Value;
        spritebatchDrawer.sourceRect = null;
        spritebatchDrawer.color = Color.White;
        spritebatchDrawer.rotation = 0;
        spritebatchDrawer.CenterOrigin();
        spritebatchDrawer.scale = Vector2.One;
        return spritebatchDrawer;
    }
}