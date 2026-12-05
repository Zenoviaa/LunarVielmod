using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Stellamod.Common.Shaders;
using Stellamod.Helpers;
using System;
using System.Runtime.CompilerServices;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;
using static System.Collections.Specialized.BitVector32;

namespace Stellamod.Common.Utilities
{
    public struct VertexSection
    {
        public VertexSection(int startIndex, int vertexCount, int primitiveCount)
        {
            this.startIndex = startIndex;
            this.vertexCount = vertexCount;
            this.primitiveCount = primitiveCount;
        }
        public int startIndex;
        public int vertexCount;
        public int primitiveCount;
    }

    /// <summary>
    /// Creates a pool of vertex data so we are not constantly allocating new arrays to render trails
    /// </summary>
    [Autoload(Side = ModSide.Client)]
    public class TrailVertexHelper : ModSystem
    {
        int _primitives;
        private int _index;

        private int[] _trailIndexBuffer;
        private VertexPositionColorTexture[] _trailVertexBuffer;
        public override void OnModLoad()
        {
            base.OnModLoad();
            _trailVertexBuffer = new VertexPositionColorTexture[6 * 2000];
            _trailIndexBuffer = new int[6 * 2000];
            int connectIndex = 0;
            for (int i = 0; i < _trailIndexBuffer.Length; i += 6)
            {
                _trailIndexBuffer[i] = connectIndex + 0;
                _trailIndexBuffer[i + 1] = connectIndex + 1;
                _trailIndexBuffer[i + 2] = connectIndex + 2;
                _trailIndexBuffer[i + 3] = connectIndex + 2;
                _trailIndexBuffer[i + 4] = connectIndex + 3;
                _trailIndexBuffer[i + 5] = connectIndex + 1;
                connectIndex += 4;
            }
        }

        public void Clear()
        {
            _primitives = 0;
            _index = 0;
        }

        public Vector2 GetTrailRotation(Vector2[] oldPos, int index)
        {
            if (oldPos.Length == 1)
                return oldPos[0];

            if (index == 0)
                return Vector2.Normalize(oldPos[1] - oldPos[0]).RotatedBy(MathHelper.PiOver2);

            return (index == oldPos.Length - 1
                ? Vector2.Normalize(oldPos[index] - oldPos[index - 1])
                : Vector2.Normalize(oldPos[index + 1] - oldPos[index - 1])).RotatedBy(MathHelper.PiOver2);
        }

        private void Add(VertexPositionColorTexture vertex)
        {
            if (_index >= _trailVertexBuffer.Length)
                return;
            _trailVertexBuffer[_index++] = vertex;
        }

        public VertexSection FillVertexArrayNonAlloc(Vector2[] trailingPoints, Func<float, Color> colorFunc, Func<float, float> widthFunc, Vector2 offset)
        {
            const float coord1 = 0;
            const float coord2 = 1;

            int numVertices = (trailingPoints.Length - 1) * 4;
            int startIndex = _index;
            int vertexCount = 0;
            int primitiveCount = 0;


            //Keep track of what we calculated for the trail so we don't have to calculate the same point multiple times
            //Decent optimization
            Vector2 lastWidth = widthFunc(0) * Vector2.One;
            Vector2 lastOffset = GetTrailRotation(trailingPoints, 0) * lastWidth;
            Color lastColor = colorFunc(0);

            float pointCount = (float)trailingPoints.Length;
            for (int i = 0; i < trailingPoints.Length - 1; i++)
            {
                Vector2 pos1 = trailingPoints[i];
                Vector2 pos2 = trailingPoints[i + 1];

                float uv = i / pointCount;
                float uv2 = (i + 1) / pointCount;

                Vector2 width = lastWidth;
                lastWidth = widthFunc(uv2) * Vector2.One;

                //Apply global trail offset
                pos2 += offset;
                pos1 += offset;

                Vector2 off1 = lastOffset;
                lastOffset = GetTrailRotation(trailingPoints, i + 1) * lastWidth;
          

                Color col1 = lastColor;
                lastColor = colorFunc(uv2);

                VertexPositionColorTexture topLeft = new VertexPositionColorTexture(new Vector3(pos1 + off1, 0f), col1, new Vector2(uv, coord1));
                VertexPositionColorTexture bottomRight = new VertexPositionColorTexture(new Vector3(pos1 - off1, 0f), col1, new Vector2(uv, coord2));
                VertexPositionColorTexture topRight = new VertexPositionColorTexture(new Vector3(pos2 + lastOffset, 0f), lastColor, new Vector2(uv2, coord1));
                VertexPositionColorTexture bottomLeft = new VertexPositionColorTexture(new Vector3(pos2 - lastOffset, 0f), lastColor, new Vector2(uv2, coord2));

                //0
                Add(topLeft);

                //1
                Add(bottomRight);

                //2
                Add(topRight);

                //3
                Add(bottomLeft);

                //Because of the if statement above, we can't calculate these at the end, so just do some simple math if the addition is successful
                vertexCount += 4;
                _primitives += 2;
                primitiveCount += 2;
            }

            VertexSection section = new VertexSection(startIndex, vertexCount, primitiveCount);
            return section;
        }


        /// <summary>
        /// Creates a new array and fills it with the vertices for the trail
        /// </summary>
        /// <param name="trailingPoints"></param>
        /// <param name="colorFunc"></param>
        /// <param name="widthFunc"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static VertexPositionColorTexture[] FillVertexArray(Vector2[] trailingPoints, Func<float, Color> colorFunc, Func<float, float> widthFunc, Vector2 offset)
        {
            const float coord1 = 0;
            const float coord2 = 1;

            int numVertices = (trailingPoints.Length - 1) * 4;
            int index = 0;
          //  VertexPositionColorTexture[] vertices = new VertexPositionColorTexture[numVertices];
            Span<VertexPositionColorTexture> vertices = stackalloc VertexPositionColorTexture[numVertices];
            for (int i = 0; i < trailingPoints.Length - 1; i++)
            {

                Vector2 pos1 = trailingPoints[i];
                Vector2 pos2 = trailingPoints[i + 1];

                float uv = i / (float)trailingPoints.Length;
                float uv2 = (i + 1) / (float)trailingPoints.Length;

                Vector2 width = widthFunc(uv) * Vector2.One;
                Vector2 width2 = widthFunc(uv2) * Vector2.One;

                pos2 += offset;
                pos1 += offset;


                Vector2 off1 = MathUtil.GetRotation(trailingPoints, i) * width;
                Vector2 off2 = MathUtil.GetRotation(trailingPoints, i + 1) * width2;

                Color col1 = colorFunc(uv);
                Color col2 = colorFunc(uv2);

                VertexPositionColorTexture topLeft = new VertexPositionColorTexture(new Vector3(pos1 + off1, 0f), col1, new Vector2(uv, coord1));
                VertexPositionColorTexture bottomRight = new VertexPositionColorTexture(new Vector3(pos1 - off1, 0f), col1, new Vector2(uv, coord2));
                VertexPositionColorTexture topRight = new VertexPositionColorTexture(new Vector3(pos2 + off2, 0f), col2, new Vector2(uv2, coord1));
                VertexPositionColorTexture bottomLeft = new VertexPositionColorTexture(new Vector3(pos2 - off2, 0f), col2, new Vector2(uv2, coord2));

                //0
                vertices[index++] = topLeft;

                //1
                vertices[index++] = bottomRight;

                //2
                vertices[index++] = topRight;

                //3
                vertices[index++] = bottomLeft;

            }

            return vertices.ToArray();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static VertexPositionColorTexture[] FillVertexArrayWrapped(Vector2[] trailingPoints, Func<float, Color> colorFunc, Func<float, float> widthFunc, Vector2 offset)
        {
            const float coord1 = 0;
            const float coord2 = 1;

            int numVertices = (trailingPoints.Length - 1) * 4;
            int index = 0;
            //  VertexPositionColorTexture[] vertices = new VertexPositionColorTexture[numVertices];
            var vertices = new VertexPositionColorTexture[numVertices];
            for (int i = 0; i < trailingPoints.Length - 1; i++)
            {

                Vector2 pos1 = trailingPoints[i];
                Vector2 pos2 = trailingPoints[i + 1];

                float uv = i / (float)trailingPoints.Length;
                float uv2 = (i + 1) / (float)trailingPoints.Length;

                Vector2 width = widthFunc(uv) * Vector2.One;
                Vector2 width2 = widthFunc(uv2) * Vector2.One;

                pos2 += offset;
                pos1 += offset;


                Vector2 off1 = MathUtil.GetRotation(trailingPoints, i) * width;
                Vector2 off2 = MathUtil.GetRotation(trailingPoints, i + 1) * width2;

                Color col1 = colorFunc(uv);
                Color col2 = colorFunc(uv2);

                VertexPositionColorTexture topLeft = new VertexPositionColorTexture(new Vector3(pos1 + off1, 0f), col1, new Vector2(uv, coord1));
                VertexPositionColorTexture bottomRight = new VertexPositionColorTexture(new Vector3(pos1 - off1, 0f), col1, new Vector2(uv, coord2));
                VertexPositionColorTexture topRight = new VertexPositionColorTexture(new Vector3(pos2 + off2, 0f), col2, new Vector2(uv2, coord1));
                VertexPositionColorTexture bottomLeft = new VertexPositionColorTexture(new Vector3(pos2 - off2, 0f), col2, new Vector2(uv2, coord2));

                //0
                vertices[index++] = topLeft;

                //1
                vertices[index++] = bottomRight;

                //2
                vertices[index++] = topRight;

                //3
                vertices[index++] = bottomLeft;

            }

            vertices[index - 2].Position = vertices[0].Position;
            vertices[1].Position = vertices[index - 1].Position;
            return vertices;
        }

        /// <summary>
        /// Draws primitives to the screen
        /// </summary>
        /// <param name="vertices"></param>
        /// <param name="shader"></param>
        public void DrawPrimitives(VertexPositionColorTexture[] vertices, BaseShader shader)
        {
            if (vertices.Length <= 0)
                return;

      
            GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
            BlendState originalBlendState = graphicsDevice.BlendState;
            CullMode oldCullMode = graphicsDevice.RasterizerState.CullMode;
            SamplerState originalSamplerState = graphicsDevice.SamplerStates[0];

            graphicsDevice.RasterizerState.CullMode = CullMode.None;

            if (shader != null)
            {
                graphicsDevice.BlendState = shader.BlendState;
                graphicsDevice.SamplerStates[0] = shader.SamplerState;
            }


            graphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>(
              PrimitiveType.TriangleList, vertices, 0, vertices.Length, _trailIndexBuffer, 0, vertices.Length / 3);

            graphicsDevice.RasterizerState.CullMode = oldCullMode;
            graphicsDevice.BlendState = originalBlendState;
            graphicsDevice.SamplerStates[0] = originalSamplerState;
        }
        public void DrawPrimitives(VertexPositionColorTexture[] vertices)
        {
            if (vertices.Length <= 0)
                return;


            GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
            BlendState originalBlendState = graphicsDevice.BlendState;
            RasterizerState oldCullMode = graphicsDevice.RasterizerState;
            SamplerState originalSamplerState = graphicsDevice.SamplerStates[0];

            graphicsDevice.RasterizerState = RasterizerState.CullNone;

            graphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>(
              PrimitiveType.TriangleList, vertices, 0, vertices.Length, _trailIndexBuffer, 0, vertices.Length / 3);

            graphicsDevice.RasterizerState = oldCullMode;
            graphicsDevice.BlendState = originalBlendState;
            graphicsDevice.SamplerStates[0] = originalSamplerState;
        }

        public void DrawPrimitives(VertexSection section)
        {
            if (section.primitiveCount <= 0)
                return;


            GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
            BlendState originalBlendState = graphicsDevice.BlendState;
            RasterizerState oldCullMode = graphicsDevice.RasterizerState;
            SamplerState originalSamplerState = graphicsDevice.SamplerStates[0];

            graphicsDevice.RasterizerState = RasterizerState.CullNone;


            graphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>(
              PrimitiveType.TriangleList, _trailVertexBuffer, 0, section.vertexCount, _trailIndexBuffer, 0, section.primitiveCount);

            graphicsDevice.RasterizerState = oldCullMode;
            graphicsDevice.BlendState = originalBlendState;
            graphicsDevice.SamplerStates[0] = originalSamplerState;
        }

        public void DrawPrimitives(VertexSection section, BaseShader shader)
        {
            if (section.primitiveCount <= 0)
                return;


            GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
            BlendState originalBlendState = graphicsDevice.BlendState;
            CullMode oldCullMode = graphicsDevice.RasterizerState.CullMode;
            SamplerState originalSamplerState = graphicsDevice.SamplerStates[0];

            graphicsDevice.RasterizerState.CullMode = CullMode.None;

            if (shader != null)
            {
                graphicsDevice.BlendState = shader.BlendState;
                graphicsDevice.SamplerStates[0] = shader.SamplerState;
            }

            
            graphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>(
              PrimitiveType.TriangleList, _trailVertexBuffer, 0, section.vertexCount, _trailIndexBuffer, 0, section.primitiveCount);

            graphicsDevice.RasterizerState.CullMode = oldCullMode;
            graphicsDevice.BlendState = originalBlendState;
            graphicsDevice.SamplerStates[0] = originalSamplerState;
        }
        public void DrawPrimitives(VertexSection section, MiscShaderData shader)
        {
            if (section.primitiveCount <= 0)
                return;


            GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
            BlendState originalBlendState = graphicsDevice.BlendState;
            CullMode oldCullMode = graphicsDevice.RasterizerState.CullMode;
            SamplerState originalSamplerState = graphicsDevice.SamplerStates[0];

            graphicsDevice.RasterizerState.CullMode = CullMode.None;
            graphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>(
              PrimitiveType.TriangleList, _trailVertexBuffer, 0, section.vertexCount, _trailIndexBuffer, 0, section.primitiveCount);

            graphicsDevice.RasterizerState.CullMode = oldCullMode;
            graphicsDevice.BlendState = originalBlendState;
            graphicsDevice.SamplerStates[0] = originalSamplerState;
        }

        public void DrawCachedPrimitives()
        {

            GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
            graphicsDevice.RasterizerState = RasterizerState.CullNone;
            graphicsDevice.DrawUserIndexedPrimitives<VertexPositionColorTexture>(
              PrimitiveType.TriangleList, _trailVertexBuffer, 0, _index, _trailIndexBuffer, 0, _primitives);

        }
    }
}
