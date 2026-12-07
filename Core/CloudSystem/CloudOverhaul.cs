using Stellamod.Core.LunarLightingSystem;
using Stellamod.Core.Particles;
using Stellamod.Core.Shaders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Stellamod.Core;

public class CoolerClouds : ParticleUpdater<CoolerClouds.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public float xSpeed;
        public byte frame;
        public float depth;
        public float alpha;
        public float timeLeft;
        public bool IsActive => timeLeft > 0;
    }

    float _sunStrength;
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 4, Texture = AssetReferences.Assets.Textures.Ambient.Clouds.KEY };
    Data[] _drawBuffer;
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)MRand.Next(0, 4);
    }
    public override int GetPoolSize()
    {
        return 256;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        float windSpeed = Main.windSpeedCurrent;
        Vector2 parallaxDiff = Main.screenPosition - Main.screenLastPosition;

        _sunStrength = MathHelper.Lerp(_sunStrength, Main.dayTime ? 1f : 0.2f, 0.03f);
        for(var i = 0; i <  _length; i++)
        {
            ref var particle = ref _particles[i];
            float targetXSpeed = MathHelper.Lerp(0.1f, 0.5f, particle.depth) * windSpeed;
            particle.xSpeed = MathHelper.Lerp(particle.xSpeed, targetXSpeed, 0.1f);
            particle.position.X += particle.xSpeed;
            float px = -parallaxDiff.X * ( particle.depth);
            px *= 0.1f;
            particle.position.X += px;
            particle.timeLeft--;
            particle.alpha++;

        }
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        _drawBuffer ??= new Data[GetPoolSize()];
        for(var i = 0; i < _drawBuffer.Length; i++)
        {
            _drawBuffer[i] = _particles[i];
        }

        Array.Sort(_drawBuffer, (x, y) => x.depth.CompareTo(y.depth));


        var pass = AssetReferences.Assets.Effects.Generic.CloudyDistortion.CreatePixelPass();
        pass.Parameters.time = Main.GlobalTimeWrappedHourly * 0.01f;
        pass.Parameters.texelSize = GetParticleFrame(0).texture.GetTexelSize();
        pass.Parameters.cloudNoiseSampler = new HlslSampler2D()
        {
            Texture = AssetReferences.Assets.NoiseTextures.PerlinNoise.Asset.Value,
            Sampler = SamplerState.LinearWrap
        };
        pass.Parameters.sunScreenPosition = LightingHelper.GetSunPosition();
        pass.Parameters.lightDir = new Vector3(LightingGlobals.ShadowDirection, 0);
        pass.Parameters.cloudNormalSampler = new HlslSampler2D()
        {
            Texture = AssetReferences.Assets.Textures.Ambient.Clouds_Normal.Asset.Value,
            Sampler = SamplerState.PointClamp
        };
        pass.Parameters.sunStrength = _sunStrength;
        pass.Apply();
        using(spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader }))
        {
            var framing2 = GetParticleFrame(0);
            var drawer = SpritebatchDrawer.FromTextureWhite(framing2.texture);
            for (var i = 0; i < _drawBuffer.Length; i++)
            {
                ref var particle = ref _drawBuffer[i];
                if (particle.timeLeft <= 0)
                    continue;

                var framing = GetParticleFrame(particle.frame);
                drawer.sourceRect = framing.frame;
                drawer.CenterOrigin();
                drawer.worldPosition = particle.position + Main.screenPosition;
                drawer.color = Main.ColorOfTheSkies;
                drawer.color *= particle.depth;
                drawer.color *= 0.47F;
                float easeOut = EasingFunction.InOutSine((float)particle.timeLeft / 120F);
                float easeIn = EasingFunction.InOutSine((float)particle.alpha / 120F);
                drawer.color *= easeOut * easeIn;
                spriteBatch.Draw(drawer);
            }
        }
     
        //base.Draw(spriteBatch, screenPos);
    }
}
[Autoload(Side = ModSide.Client)]
public class CloudOverhaul : ModSystem
{
    CoolerClouds _coolerClouds = new();
    short[] _gradientIndices = DrawUtilities.PrepareIndicesForDrawing(1);
    VertexPositionColor[] _gradientVertices = new VertexPositionColor[4];
    public override void Load()
    {
        base.Load();
        On_Cloud.UpdateClouds += RemoveClouds;
        On_Main.DrawSurfaceBG += DrawNewClouds;
        On_Main.SetBackColor += DrawBackColor;

        _coolerClouds.Load(Mod);
    }

    private void DrawBackColor(On_Main.orig_SetBackColor orig, Main.InfoToSetBackColor info, out Color sunColor, out Color moonColor)
    {
        orig(info, out sunColor, out moonColor);
    }

    public override void Unload()
    {
        base.Unload();
        _coolerClouds.Unload();
    }

    void PrepareGradient(Color top, Color bottom)
    {
        var start = Main.screenPosition;
        _gradientVertices[0] = new(new Vector3(start, 0), top);
        _gradientVertices[1] = new(new Vector3(start.X + Main.screenWidth, start.Y, 0), top);
        _gradientVertices[2] = new(new Vector3(start.X, start.Y + Main.screenHeight, 0), bottom);
        _gradientVertices[3] = new(new Vector3(start.X + Main.screenWidth, start.Y + Main.screenHeight, 0), bottom);
    }

    Vector2 NextCloudSpawnPosition()
    {
        var pos = Vector2.Zero;
        pos.X = MRand.NextFloat(0f, Main.screenWidth);
        pos.Y = MRand.NextFloat(0f, Main.screenHeight);
        return pos;
    }

    public override void PostUpdateDusts()
    {
        base.PostUpdateDusts();
        DisableClouds();
        if (Main.GameUpdateCount % 24 == 0)
        {
            _coolerClouds.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 1200,
                depth = MRand.NextFloat(0f, 1f)
            });
        }

        _coolerClouds.Update();
    }

    void DisableClouds()
    {
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        Main.cloudBGActive = 0;
        Main.cloudBGAlpha = 0;
        Main.cloudAlpha = 0;
        for (var i = 0; i < Main.maxClouds; i++)
        {
            Main.cloud[i].active = false;
        }
    }

    private void DrawNewClouds(On_Main.orig_DrawSurfaceBG orig, Main self)
    {
        //All clouds should draw behind here
        //Keep in mind the sprite batch has started tho we can just use sb context to get a new one if we need

        if (!Main.gameMenu && LunarVeilClientConfig.Instance.SkiesToggle)
        {
            _coolerClouds.Draw(Main.spriteBatch, Main.screenPosition);
            PrepareGradient(Main.ColorOfTheSkies * 0f, Color.White * 0.25f);
            var gDevice = Main.spriteBatch.GraphicsDevice;
            gDevice.RasterizerState = RasterizerState.CullNone;
            var pass = AssetReferences.Assets.Effects.Generic.VertexGradient.CreatePrimitivesPass();
            pass.Parameters.transformMatrix = TrailDrawer.WorldViewPoint2;
            pass.Apply();
            gDevice.DrawUserIndexedPrimitives(PrimitiveType.TriangleList, _gradientVertices, 0, 4, _gradientIndices, 0, 2);
        }

        orig(self);
    }

    private void RemoveClouds(On_Cloud.orig_UpdateClouds orig)
    {
        if (LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        orig();
        //throw new NotImplementedException();
    }
}
