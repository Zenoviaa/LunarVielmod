using MonoMod.Cil;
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

public class CoolerStars : ParticleUpdater<CoolerStars.Data>
{
    public struct Data : IParticleData
    {
        public Vector2 position;
        public byte frame;
        public float rotationOffset;
        public float offset;
        public float timeLeft;
        public float timer;
        public bool IsActive => timeLeft > 0;
    }

    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 5, Texture = AssetReferences.Assets.Textures.Ambient.Stars.KEY } ;
    public override void OnSpawn(ref Data particle, in int index)
    {
        base.OnSpawn(ref particle, index);
        particle.frame = (byte)MRand.Next(0, 5);
        particle.rotationOffset = MRand.NextFloat(0, 65);
    }
    public override int GetPoolSize()
    {
        return 256;
    }

    protected override void UpdateParticles()
    {
        base.UpdateParticles();
        Vector2 parallaxDiff = Main.screenPosition - Main.screenLastPosition;
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            float px = -parallaxDiff.X;
            px *= 0.01f;
            particle.position.X += px;
            particle.timer++;
            if (Main.dayTime)
                particle.timeLeft--;
        }
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        using(spriteBatch.Ctx(spriteBatch.Parameters with { blendState = BlendState.Additive }))
        {
            for(var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];
                var framing = GetParticleFrame(particle.frame);
                var drawer = SpritebatchDrawer.FromTextureWhite(framing.texture);
                drawer.worldPosition = particle.position + Main.screenPosition;
                drawer.sourceRect = framing.frame;
                drawer.CenterOrigin();
                drawer.rotation = particle.rotationOffset + ExtraMath.Osc(-0.2f, 0.2f, speed: 1, particle.rotationOffset);
                drawer.color *= ExtraMath.Osc(0.5f, 1f, speed: 1, offset: particle.rotationOffset);
                float inEase = EasingFunction.InOutSine((float)particle.timeLeft / 60F);
                float outEase = EasingFunction.InOutSine(particle.timer / 60F);
                drawer.color *= inEase * outEase;
                drawer.scale = new Vector2(0.2F + ExtraMath.Osc(-0.05f, 0.05f, speed: 1, particle.rotationOffset));
                spriteBatch.Draw(drawer);
            }


            var glowDrawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.SimpleGlowCircle.Asset);
            glowDrawer.CenterOrigin();
            for (var i = 0; i < _length; i++)
            {
                ref var particle = ref _particles[i];
         
                glowDrawer.worldPosition = particle.position + Main.screenPosition;
                

                float inEase = EasingFunction.InOutSine((float)particle.timeLeft / 60F);
                float outEase = EasingFunction.InOutSine(particle.timer / 60F);
                glowDrawer.color = Color.White * 0.11f;
                glowDrawer.color *= ExtraMath.Osc(0.5f, 1f, speed: 1, offset: particle.rotationOffset);
                glowDrawer.color *= inEase * outEase;
                glowDrawer.scale = new Vector2(0.06F + ExtraMath.Osc(-0.05f, 0.05f, speed: 1, particle.rotationOffset));
                spriteBatch.Draw(glowDrawer);
            }
        }
        //base.Draw(spriteBatch, screenPos);
    }
}
public class CoolerCloudsSmall : ParticleUpdater<CoolerCloudsSmall.Data>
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
    public override ParticleFrameData FrameData => base.FrameData with { FrameCount = 4, Texture = AssetReferences.Assets.Textures.Ambient.CloudsSmall.KEY };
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
        for (var i = 0; i < _length; i++)
        {
            ref var particle = ref _particles[i];
            float targetXSpeed = MathHelper.Lerp(0.1f, 0.5f, particle.depth) * windSpeed;
            particle.xSpeed = MathHelper.Lerp(particle.xSpeed, targetXSpeed, 0.1f);
            particle.position.X += particle.xSpeed;
            float px = -parallaxDiff.X * (particle.depth);
            px *= 0.1f;
            particle.position.X += px;
            particle.timeLeft--;
            particle.alpha++;

        }
    }
    public override void Draw(SpriteBatch spriteBatch, Vector2 screenPos)
    {
        _drawBuffer ??= new Data[GetPoolSize()];
        for (var i = 0; i < _drawBuffer.Length; i++)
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
            Texture = AssetReferences.Assets.Textures.Ambient.CloudsSmall_Normal.Asset.Value,
            Sampler = SamplerState.PointClamp
        };

        pass.Parameters.sunStrength = _sunStrength;
        pass.Apply();
        using (spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, matrix = Main.GameViewMatrix.TransformationMatrix }))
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
                drawer.color = CloudOverhaul.ColorOfTheClouds;
                drawer.color *= particle.depth;
                drawer.color *= 0.6F;
                float easeOut = EasingFunction.InOutSine((float)particle.timeLeft / 120F);
                float easeIn = EasingFunction.InOutSine((float)particle.alpha / 120F);
                drawer.color *= easeOut * easeIn;
                spriteBatch.Draw(drawer);
            }
        }

        //base.Draw(spriteBatch, screenPos);
    }
}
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
        using(spriteBatch.Ctx(spriteBatch.Parameters with { effect = pass.Shader, matrix = Main.GameViewMatrix.TransformationMatrix }))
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
                drawer.color = CloudOverhaul.ColorOfTheClouds;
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
    CoolerCloudsSmall _coolerCloudsSmall = new();
    CoolerClouds _coolerClouds = new();
    CoolerStars _coolerStars = new();
    static short[] _gradientIndices = DrawUtilities.PrepareIndicesForDrawing(1);
    static VertexPositionColor[] _gradientVertices = new VertexPositionColor[4];

    public static Color ColorOfTheClouds { get; private set; }
    public static Color SkyTopColor
    {
        get
        {
            var topColor = new Color(104, 152, 205);
            topColor = Color.Lerp(topColor, Color.DeepSkyBlue, 0.06f);
            topColor = Color.Lerp(topColor, Color.White, 0.1F);
            topColor = Color.Lerp(topColor, Color.Green, 0.1F);
            //            topColor = Color.Lerp(topColor, Main.ColorOfTheSkies, 0.5f);
            return topColor;
        }
    }
    
    public static Color SkyBottomColor
    {
        get
        {
            var topColor = new Color(104, 152, 205);
            topColor = Color.Lerp(topColor, Color.DeepSkyBlue, 0.06f);
            topColor = Color.Lerp(topColor, Color.White, 0.1F);
            topColor = Color.Lerp(topColor, Color.DarkBlue, 0.4f);
            return topColor;
        }
    }

    public override void Load()
    {
        base.Load();
        On_Cloud.UpdateClouds += RemoveClouds;
        On_Main.DrawSurfaceBG += DrawNewClouds;
        On_Main.DrawStarsInBackground += RemoveStars;
     
        IL_Main.DoDraw += DrawSkyGradient;
        _coolerCloudsSmall.Load(Mod);
        _coolerClouds.Load(Mod);
        _coolerStars.Load(Mod);
    }

    private void RemoveStars(On_Main.orig_DrawStarsInBackground orig, Main self, Main.SceneArea sceneArea, bool artificial)
    {
        if (LunarVeilClientConfig.Instance.SkiesToggle)
        {
            //New Draw();

        }
        else
        {
            orig(self, sceneArea, artificial);
        }
     
    }

    private void DrawSkyGradient(ILContext il)
    {
        var cursor = new ILCursor(il);
        if(cursor.TryGotoNext(x => x.MatchLdstr("Sepia")))
        {
            if(cursor.TryGotoNext(x => x.MatchCall<Main>($"{nameof(Main.DrawStarsInBackground)}")))
            {
                if(cursor.TryGotoPrev(x => x.MatchCallvirt<SpriteBatch>($"{nameof(SpriteBatch.End)}") ))
                {
                    cursor.Index -= 2;
                    cursor.EmitDelegate(DrawNewSky);
                }
            }
        }
        //throw new NotImplementedException();
    }
    static void DrawNewSky()
    {
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;
        var gradient = LunarLightingRenderer.GetDayGradient();
        float dayGradienStrength = LunarLightingRenderer.GetDayGradientStrength();
        var betterYGradient = AssetReferences.Assets.Effects.CrystalShaders.YGradient.CreatePixelPass();
        betterYGradient.Parameters.startColor = gradient.TopColor.ToVector3();
        betterYGradient.Parameters.endColor = gradient.BottomColor.ToVector3();
        betterYGradient.Apply();
        var sb = Main.spriteBatch;
        using (sb.Ctx(sb.Parameters with { effect = betterYGradient.Shader}))
        {
            var drawer = SpritebatchDrawer.FromTextureWhite(AssetReferences.Assets.GlowMasks.WhiteSquare.Asset);
            drawer.dstRect = new Rectangle(0 , 0 , Main.screenWidth, Main.screenHeight);
            drawer.drawOrigin = Vector2.Zero;
            drawer.color = Color.White * dayGradienStrength;
            sb.Draw(drawer);
        }
    }

    public override void Unload()
    {
        base.Unload();
        _coolerCloudsSmall.Unload();
        _coolerClouds.Unload();
        _coolerStars.Unload();
    }
    static void PrepareGradientNoScreenPosition(Color top, Color bottom)
    {
        var start = Vector2.Zero;
        _gradientVertices[0] = new(new Vector3(start, 0), top);
        _gradientVertices[1] = new(new Vector3(start.X + Main.screenWidth, start.Y, 0), top);
        _gradientVertices[2] = new(new Vector3(start.X, start.Y + Main.screenHeight, 0), bottom);
        _gradientVertices[3] = new(new Vector3(start.X + Main.screenWidth, start.Y + Main.screenHeight, 0), bottom);
    }
    static void PrepareGradient(Color top, Color bottom)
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
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        if (Main.GameUpdateCount % 24 == 0)
        {
            _coolerClouds.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 1200,
                depth = MRand.NextFloat(0.1f, 1f)
            });
        }
        if (Main.GameUpdateCount % 8 == 0)
        {
            _coolerCloudsSmall.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 1200,
                depth = MRand.NextFloat(0.05f, 0.1f)
            });
        }
        if(!Main.dayTime && Main.GameUpdateCount % 8 == 0)
        {
            _coolerStars.Spawn(new()
            {
                position = NextCloudSpawnPosition(),
                timeLeft = 200,
            });
        }
        _coolerClouds.Update();
        _coolerCloudsSmall.Update();
        _coolerStars.Update();
        var targetCloudColor = Main.ColorOfTheSkies;
        if (!Main.dayTime)
            targetCloudColor = Color.Lerp(targetCloudColor, Color.White, 0.1f);
        ColorOfTheClouds = Color.Lerp(ColorOfTheClouds, targetCloudColor, 0.1f);
    }

    void DisableClouds()
    {
        if (!LunarVeilClientConfig.Instance.SkiesToggle)
            return;

        Main.cloudBGActive = 0;
        Main.cloudBGAlpha = 0;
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
            _coolerCloudsSmall.Draw(Main.spriteBatch, Main.screenPosition);
            _coolerClouds.Draw(Main.spriteBatch, Main.screenPosition);
            if (_coolerStars.Length > 0)
                _coolerStars.Draw(Main.spriteBatch, Main.screenPosition);
            PrepareGradient(Main.ColorOfTheSkies * 0f, Color.White * 0.25f * LunarLightingRenderer.GetDayGradientStrength());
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
