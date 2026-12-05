using ReLogic.Content;
using Stellamod.Assets;
using Stellamod.Common.Shaders;
using Stellamod.Content.Biomes;
using Stellamod.Common.Rendering.RTs;
using Stellamod.Common.Utilities;
using Stellamod.Helpers;
using Terraria;
using Terraria.Graphics.Capture;
using Terraria.Graphics.Effects;
using Terraria.ID;
using Terraria.ModLoader;

namespace Stellamod.Content.Areas.TheFalling;

public class DarkCloudsShader : CrystalShader<DarkCloudsShader>
{
    public Texture2D NoiseTexture
    {
        set
        {
            Main.graphics.GraphicsDevice.Textures[1] = value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointClamp;
        }
    }
    public Color GoldColor
    {
        set
        {
            Effect.Parameters["goldColor"].SetValue(value.ToVector3());
        }
    }
    public Vector2 Parallax
    {
        set
        {
            Effect.Parameters["parallax"].SetValue(value);
        }
    }
    public Vector2 TexelSize
    {
        set
        {
            Effect.Parameters["texelSize"].SetValue(value);
        }
    }
    public float Time
    {
        set
        {
            Effect.Parameters["time"].SetValue(value);
        }
    }
    public float DistortionStrength
    {
        set
        {
            Effect.Parameters["distortionStrength"].SetValue(value);
        }
    }
}
public class CrystalMoonShader : CrystalShader<CrystalMoonShader>
{
    public Texture2D NoiseTexture
    {
        set
        {
            Main.graphics.GraphicsDevice.Textures[1] = value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointClamp;
        }
    }
    public float Time
    {
        set
        {
            Effect.Parameters["time"].SetValue(value);
        }
    }
}

public class GoldenSpiralCloudsShader : CrystalShader<GoldenSpiralCloudsShader>
{
    public Texture2D ColorationTexture
    {
        set
        {
            Main.graphics.GraphicsDevice.Textures[1] = value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointClamp;
        }
    }
    public Color GlowColor
    {
        set
        {
            Effect.Parameters["glowColor"].SetValue(value.ToVector4());
        }
    }

    public Vector2 TexelSize
    {
        set
        {
            Effect.Parameters["texelSize"].SetValue(value);
        }
    }
    public float Threshold
    {
        set
        {
            Effect.Parameters["threshold"].SetValue(value);
        }
    }
    public float Time
    {
        set
        {
            Effect.Parameters["time"].SetValue(value);
        }
    }
    public Vector2 Parallax
    {
        set
        {
            Effect.Parameters["parallax"].SetValue(value);
        }
    }
}
public class EdgeyCloudsShader : CrystalShader<EdgeyCloudsShader>
{
    public Texture2D NoiseTexture
    {
        set
        {
            Main.graphics.GraphicsDevice.Textures[1] = value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointClamp;
        }
    }
    public Vector2 Parallax
    {
        set
        {
            Effect.Parameters["parallax"].SetValue(value);
        }
    }
    public float Time
    {
        set
        {
            Effect.Parameters["time"].SetValue(value);
        }
    }
    public float DistortionStrength
    {
        set
        {
            Effect.Parameters["distortionStrength"].SetValue(value);
        }
    }
}
public class CrystalSkyMixShader :
    CrystalShader<CrystalSkyMixShader>
{
    public Texture2D MaskTexture
    {
        set
        {
            Main.graphics.GraphicsDevice.Textures[1] = value;
            Main.graphics.GraphicsDevice.SamplerStates[1] = SamplerState.PointClamp;
        }
    }

    public Texture2D CloudTexture
    {
        set
        {
            Main.graphics.GraphicsDevice.Textures[2] = value;
            Main.graphics.GraphicsDevice.SamplerStates[2] = SamplerState.PointClamp;
        }
    }

    public Texture2D NoiseTexture
    {
        set
        {
            Main.graphics.GraphicsDevice.Textures[3] = value;
            Main.graphics.GraphicsDevice.SamplerStates[3] = SamplerState.PointClamp;
        }
    }
    public Vector2 Parallax
    {
        set
        {
            Effect.Parameters["parallax"].SetValue(value);
        }
    }

    public float Time
    {
        set
        {
            Effect.Parameters["time"].SetValue(value);
        }
    }

    public float DistortionStrength
    {
        set
        {
            Effect.Parameters["distortionStrength"].SetValue(value);
        }
    }
}

[Autoload(Side = ModSide.Client)]
public class EdgeofTheMoonRenderer : ModSystem
{
    private float _alpha;
    public override void Load()
    {
        base.Load(); 
        On_OverlayManager.Draw += DrawBackgrounds;
    }

    private void PrepareRenderTargetContent(RenderTargetHandle cloudsRT, RenderTargetHandle maskRT)
    {
        Vector2 moonPosition = Main.screenPosition + new Vector2(maskRT.Width, maskRT.Height) * 0.5f + new Vector2(0, 0);


        int halfX = Main.maxTilesX / 2;
        Point halfPoint = new Point(halfX, 0);
        Vector2 halfWorld = halfPoint.ToWorldCoordinates();
        float diffX = Main.screenPosition.X - halfWorld.X;
        moonPosition.X += diffX * -0.004f;


        GraphicsDevice gDevice = Main.graphics.GraphicsDevice;
        SpriteBatch spriteBatch = Main.spriteBatch;
        spriteBatch.EndOut(out var oldParameters);
        using(RT.Clear(maskRT, Color.Transparent))
        {

            //First we draw the mask texture that the clouds are going to be scrolling over
            SpritebatchDrawer maskDrawer = SpritebatchDrawer.FromTextureGetLightingColor(ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/Clouds6"), Main.screenPosition);
            maskDrawer.color = Color.White;
            maskDrawer.color.A = 0;
            maskDrawer.CenterOrigin();


            //This shader distorts the mask a little bit
            EdgeyCloudsShader fadeShader = ShaderContent.GetInstance<EdgeyCloudsShader>();
            fadeShader.Time = Main.GlobalTimeWrappedHourly * 0.2f;
            fadeShader.NoiseTexture = AssetManager.Noise.Whirly.Value;
            fadeShader.DistortionStrength = 0.015f;
            fadeShader.Parallax = new Vector2(Main.screenPosition.X * 0.00005f, 0f);
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, fadeShader.Effect);

            maskDrawer.scale = Vector2.One * 2;
            maskDrawer.scale.X *= 2;
            maskDrawer.scale.Y *= 0.5f;
            maskDrawer.dstRect = new Rectangle(-215, 0, Main.screenWidth + 450, Main.screenHeight);
            maskDrawer.drawOrigin = Vector2.Zero;
            maskDrawer.worldPosition = Main.screenPosition + new Vector2(1250, 950);
            //Draw it twice since we're drawing additively
            spriteBatch.Draw(maskDrawer);
            spriteBatch.Draw(maskDrawer);

            spriteBatch.End();
        }

        using(RT.Clear(cloudsRT, Color.Transparent))
        {


            var mixShader = ShaderContent.GetInstance<CrystalSkyMixShader>();
            mixShader.MaskTexture = maskRT;
            mixShader.Time = Main.GlobalTimeWrappedHourly * 0.25f;
            mixShader.DistortionStrength = 0.05f;
            mixShader.NoiseTexture = AssetManager.Noise.PainterlyNoise.Value;
            mixShader.CloudTexture = TextureRegistry.CloudNoise2.Value;//AssetManager.Noise.PainterlyNoise.Value;
            mixShader.Parallax = Vector2.Zero;

            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, RasterizerState.CullNone,
                mixShader.Effect);


            SpritebatchDrawer cloudDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetManager.Noise.Clouds, Main.screenPosition);
            cloudDrawer.dstRect = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
            cloudDrawer.drawOrigin = Vector2.Zero;
            cloudDrawer.color = Color.Lerp(Color.White, Color.Black, 0f) * 0.9f;
            spriteBatch.Draw(cloudDrawer);
            spriteBatch.End();





        }

        using (RT.Clear(maskRT, Color.Transparent))
        {


            CrystalMoonShader crystalShader = ShaderContent.GetInstance<CrystalMoonShader>();
            crystalShader.NoiseTexture = AssetManager.Noise.PerlinBlurred.Value;
            crystalShader.Time = Main.GlobalTimeWrappedHourly;

            spriteBatch.Begin();

            SpritebatchDrawer lineDrawer = SpritebatchDrawer.FromTextureGetLightingColor(ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/BloomLine"), moonPosition);
            lineDrawer.color = Color.White * 0.05f * ExtraMath.Osc(0.5f, 1f, speed: 1f);
            lineDrawer.color.A = 0;
            lineDrawer.BottomCenterOrigin();
            lineDrawer.scale.X *= 0.5f;
            lineDrawer.scale.Y *= 1f;

            float numLines = 32;
            for (float i = 0; i < numLines; i++)
            {
                Vector2 offset = -Vector2.UnitY;
                offset = offset.RotatedBy(i / numLines * MathHelper.TwoPi + Main.GlobalTimeWrappedHourly * 0.025f);
                offset *= 384;
                float rot = offset.ToRotation();
                lineDrawer.rotation = rot + MathHelper.PiOver2;
                lineDrawer.worldPosition = moonPosition + offset;
                spriteBatch.Draw(lineDrawer);
            }

            spriteBatch.End();

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                crystalShader.Effect);

            Asset<Texture2D> moonTextureAsset = ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/Crystals");
            SpritebatchDrawer circleDrawer = SpritebatchDrawer.FromTextureGetLightingColor(moonTextureAsset, moonPosition);
            circleDrawer.color = Color.White;
            // circleDrawer.color.A = 0;
            //circleDrawer.scale *= 3;
            spriteBatch.Draw(circleDrawer);
            spriteBatch.End();

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
        null);
            ;
            SpritebatchDrawer glowDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetManager.GlowMask.SimpleGlowCircle, moonPosition);
            glowDrawer.color = Color.White * 0.3f;
            glowDrawer.color.A = 0;
            // circleDrawer.color.A = 0;
            glowDrawer.scale *= 3;
            spriteBatch.Draw(glowDrawer);
            spriteBatch.End();


            GoldenSpiralCloudsShader outlineShader = ShaderContent.GetInstance<GoldenSpiralCloudsShader>();
            outlineShader.GlowColor = Color.Orange * 0.4f;
            outlineShader.Threshold = 0.1f;
            outlineShader.ColorationTexture = ModContent.Request<Texture2D>("Stellamod/Assets/NoiseTextures/LavaDepths").Value;
            outlineShader.Time = Main.GlobalTimeWrappedHourly;
            outlineShader.Parallax = Main.screenPosition * 0.005f;
            outlineShader.TexelSize = Vector2.One / new Vector2(Main.screenWidth, Main.screenHeight);
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                outlineShader.Effect);

            spriteBatch.Draw(cloudsRT, Vector2.Zero, Color.White);

            //
            spriteBatch.End();

            //Draw darkened clouds over top of the bright clouds

            Asset<Texture2D> frontClouds = AssetManager.Noise.FrontClouds;
            int height = frontClouds.Height();
            var darkShader = ShaderContent.GetInstance<DarkCloudsShader>();
            darkShader.DistortionStrength = 0.03f;
            darkShader.Time = Main.GlobalTimeWrappedHourly * 0.3f;
            darkShader.NoiseTexture = AssetManager.Noise.PerlinBlurred.Value;
            darkShader.Parallax = new Vector2(Main.screenPosition.X * 0.0003f, 0f);
            darkShader.GoldColor = Color.Gold;
            darkShader.TexelSize = Vector2.One / new Vector2(Main.screenWidth, height);
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone,
                darkShader.Effect);


            var cloudDrawer = SpritebatchDrawer.FromTextureGetLightingColor(frontClouds, Main.screenPosition);

            cloudDrawer.dstRect = new Rectangle(0, Main.screenHeight / 2 + 120, Main.screenWidth, height);
            cloudDrawer.drawOrigin = Vector2.Zero;

            cloudDrawer.color = Color.White;
            // cloudDrawer.color = Color.Lerp(Color.White, Color.Black, 0f) * 0.9f;
            spriteBatch.Draw(cloudDrawer);
            spriteBatch.End();

            spriteBatch.Begin();

            circleDrawer = SpritebatchDrawer.FromTextureGetLightingColor(AssetManager.GlowMask.SimpleGlowCircle, moonPosition);
            circleDrawer.color = Color.White * 0.6f;
            circleDrawer.color.A = 0;
            circleDrawer.scale *= 3;
            spriteBatch.Draw(circleDrawer);


            spriteBatch.End();
        }

        spriteBatch.Begin(oldParameters);
    }
    private void DrawBackgrounds(On_OverlayManager.orig_Draw orig, OverlayManager self, SpriteBatch spriteBatch, RenderLayers layer, bool beginSpriteBatch)
    {
        if (layer == RenderLayers.Background)
        {
            float targetAlpha = 0;
            if (Main.LocalPlayer.GetModPlayer<BiomePlayer>().ZoneEdgeoftheMoon)
            {
                targetAlpha = 1f;
            }
            _alpha = MathHelper.Lerp(_alpha, targetAlpha, 0.1f);
            if (!Main.gameMenu && _alpha > 0.01f)
            {
                //   spriteBatch.Draw(MaskRT, Vector2.Zero, Color.DarkBlue);
                //       spriteBatch.Draw(MaskRT, Vector2.Zero, Color.Blue);
                using var maskRT = RT.Context(RenderTargets.ScreenTarget);
                using var cloudsRT = RT.Context(RenderTargets.ScreenTarget);
                PrepareRenderTargetContent(cloudsRT, maskRT);
                spriteBatch.Draw(maskRT, Vector2.Zero, Color.White * _alpha);
                //spriteBatch.Draw(MaskRT, Vector2.Zero, Color.White);
            }

        }
        orig(self, spriteBatch, layer, beginSpriteBatch);

    }


    public override void Unload()
    {
        base.Unload();
    }
}


public class EdgeofTheMoonBiome : ModBiome
{
    //   public override ModWaterStyle WaterStyle => nul
    public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle => ModContent.GetInstance<NoBackgroundStyle>();
    public override CaptureBiome.TileColorStyle TileColorStyle => CaptureBiome.TileColorStyle.Normal;

    // Select Music
    public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

    public override int Music
    {
        get
        {
            return MusicLoader.GetMusicSlot(Mod, "Assets/Music/MoonskapeReflection");
        }
    }


    public override string BestiaryIcon => base.BestiaryIcon;
    public override string BackgroundPath => base.BackgroundPath;
    public override Color? BackgroundColor => base.BackgroundColor;
    public override bool IsBiomeActive(Player player)
    {
        var pct = 0.14f;
        var y = (int)(pct * Main.maxTilesY);

        return player.Bottom.ToTileCoordinates().Y < y;
    }

    public override void OnEnter(Player player)
    {
        base.OnEnter(player);
        player.GetModPlayer<BiomePlayer>().ZoneEdgeoftheMoon = true;
        if (Main.netMode == NetmodeID.Server)
            return;

        SkyManager.Instance.Activate("Stellamod:EdgeofTheMoonSky", player.Center);
    }

    public override void OnLeave(Player player)
    {
        base.OnLeave(player);
        player.GetModPlayer<BiomePlayer>().ZoneEdgeoftheMoon = false;
        if (Main.netMode == NetmodeID.Server)
            return;

        SkyManager.Instance.Deactivate("Stellamod:EdgeofTheMoonSky", player.Center);
    }
}

public class EdgeofTheMoonSky :
    CustomSky
{
    private bool _isActive;
    private float _drawOpacity;
    public override void Update(GameTime gameTime)
    {

        if (_isActive && _drawOpacity < 1f)
        {
            _drawOpacity += 0.01f;
        }
        else if (!_isActive && _drawOpacity > 0f)
        {
            _drawOpacity -= 0.1f;
        }
        _drawOpacity = MathHelper.Clamp(_drawOpacity, 0f, 1f);
    }

    public override Color OnTileColor(Color inColor)
    {
        Color targetColor = inColor * 0.5f;
        Color inbetweenColor = Color.Lerp(inColor, targetColor, _drawOpacity);
        return inbetweenColor;
    }

    public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
    {
        if (maxDepth >= 3.40282347E+38f && minDepth < 3.40282347E+38f)
        {

            SkyGradientShader skyGradientShader = SkyGradientShader.Instance;
            skyGradientShader.H = 0.15f;
            skyGradientShader.Bend = -0.25f;
            skyGradientShader.StartColor = Color.Black;
            skyGradientShader.MidColor = Color.Lerp(Color.DarkBlue, Color.Black, 0.85f);
            skyGradientShader.EndColor = Color.Lerp(Color.White, Color.Black, 0.99f);
            spriteBatch.Restart(effect: skyGradientShader.Effect);
            Rectangle targetRectangle = new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
            spriteBatch.Draw(AssetManager.GlowMask.EmptyGradient.Value, targetRectangle, Color.White * _drawOpacity);
            spriteBatch.RestartDefaults();
        }
    }


    public override float GetCloudAlpha()
    {
        return (1f - _drawOpacity);
    }

    public override void Activate(Vector2 position, params object[] args)
    {
        _drawOpacity = 0.002f;
        _isActive = true;
    }


    public override void Deactivate(params object[] args)
    {
        _isActive = false;
    }

    public override void Reset()
    {
        _isActive = false;
    }

    public override bool IsActive()
    {
        return (_isActive || _drawOpacity > 0.001f) && !Main.gameMenu;
    }
}