using System.Collections.Generic;
using Terraria;

namespace Stellamod.Core.Effects
{
    public abstract class Trailer : ITrailer
    {
        public static Matrix WorldViewPoint2
        {
            get
            {
                Vector3 screenPosition = new Vector3(Main.screenPosition.X, Main.screenPosition.Y, 0);
                Matrix world = Matrix.CreateTranslation(-screenPosition);
                Matrix view = Main.GameViewMatrix.TransformationMatrix;
                Matrix projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);
                return world * view * projection;
            }
        }

        public Vector2 TrailOrigin { get; set; }

        /// <summary>
        /// Value that tells how much progress has been made on whatever is using this trail.
        /// Useful for it the trail is supposed to gradually change over time.
        /// </summary>
        public float Interpolant { get; set; }
        public IShader Shader { get; set; }
        public ITrailer.GetTrailWidth TrailWidthFunction { get; set; }
        public ITrailer.GetTrailColor TrailColorFunction { get; set; }

        public void SetTrailingValues(float interpolant)
        {
            Interpolant = interpolant;
        }

        private void CalculateVerticesTris(Vector2[] trailingPoints, List<VertexPositionColorTexture> vertices)
        {
            Vector2 center = TrailOrigin;

            for (int i = 0; i < trailingPoints.Length - 1; i++)
            {
                float currentUv = i / (float)trailingPoints.Length;
                float nextUv = (i + 1) / (float)trailingPoints.Length;
                Vector2 width = TrailWidthFunction(currentUv) * Vector2.One;
                Vector2 width2 = TrailWidthFunction(nextUv) * Vector2.One;
                Vector2 pos1 = trailingPoints[i];
                Vector2 pos2 = trailingPoints[i + 1];

                Vector2 off1 = ExtraMath.GetRotation(trailingPoints, i) * width;
                Vector2 off2 = ExtraMath.GetRotation(trailingPoints, i + 1) * width2;

                Color col1 = TrailColorFunction(currentUv);
                Color col2 = TrailColorFunction(nextUv);

                float top = 0;
                float bottom = 1;


                Vector2 nextTop = pos2 + off2;
                Vector2 nextBottom = pos2 - off2;
                Vector2 currentTop = pos1 + off1;
                Vector2 currentBottom = pos1 - off1;

                var bottomDist = Vector2.DistanceSquared(currentBottom, center);
                var topDist = Vector2.DistanceSquared(currentTop, center);
                var needsInvert = topDist < bottomDist;
                if (needsInvert)
                {
                    top = 1;
                    bottom = 0;
                }
                vertices.Add(new VertexPositionColorTexture(new Vector3(currentTop, 0f), col1, new Vector2(currentUv, top)));
                vertices.Add(new VertexPositionColorTexture(new Vector3(currentBottom, 0f), col1, new Vector2(currentUv, bottom)));
                vertices.Add(new VertexPositionColorTexture(new Vector3(nextTop, 0f), col2, new Vector2(nextUv, top)));
                vertices.Add(new VertexPositionColorTexture(new Vector3(nextTop, 0f), col2, new Vector2(nextUv, top)));
                vertices.Add(new VertexPositionColorTexture(new Vector3(nextBottom, 0f), col2, new Vector2(nextUv, bottom)));
                vertices.Add(new VertexPositionColorTexture(new Vector3(currentBottom, 0f), col1, new Vector2(currentUv, bottom)));
            }
        }

        private List<VertexPositionColorTexture> CalculateVertices(Vector2[] oldPos, Vector2? offset = null)
        {
            Vector2 o = offset == null ? Vector2.Zero : (Vector2)offset;
            var vertices = new List<VertexPositionColorTexture>();
            oldPos = ExtraMath.RemoveZeros(oldPos, o);
            ExtraMath.LerpTrailPoints(oldPos, out Vector2[] trailingPoints);
            CalculateVerticesTris(trailingPoints, vertices);
            return vertices;
        }

        private void DrawPrimsTriangles(List<VertexPositionColorTexture> vertices, IShader shader)
        {
            //TODO: Edit this for optimization purposes, we should create buffers
            if (vertices.Count % 6 != 0 || vertices.Count <= 3)
                return;

            GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
            BlendState originalBlendState = graphicsDevice.BlendState;
            CullMode oldCullMode = graphicsDevice.RasterizerState.CullMode;
            SamplerState originalSamplerState = graphicsDevice.SamplerStates[0];

            graphicsDevice.RasterizerState.CullMode = CullMode.None;


            shader?.ModifyGraphicsDevice(graphicsDevice);
            shader?.ApplyPasses();
            graphicsDevice.DrawUserPrimitives(
              PrimitiveType.TriangleList, vertices.ToArray(), 0, vertices.Count / 3);

            graphicsDevice.RasterizerState.CullMode = oldCullMode;
            graphicsDevice.BlendState = originalBlendState;
            graphicsDevice.SamplerStates[0] = originalSamplerState;
        }

        public void DrawTrail(ref Color lightColor, Vector2[] trailCache)
        {
            SpriteBatch spriteBatch = Main.spriteBatch;
            Shader.SetLightColor(lightColor);
            Shader.ApplyToEffect();
            var vertices = CalculateVertices(trailCache);
            DrawPrimsTriangles(vertices, Shader);
        }
    }
}
